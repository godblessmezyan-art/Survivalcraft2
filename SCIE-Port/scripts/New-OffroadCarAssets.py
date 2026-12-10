"""Model the original two-seat 4x4 in Blender and bake a single SCNET render mesh."""

import argparse
import importlib
import math
import random
import xml.etree.ElementTree as ET
from pathlib import Path

import bpy
import bmesh
from mathutils import Vector
from PIL import Image, ImageDraw

# Share the tank's COLLADA writer, ring conventions and padded 32 px tile mapping.
tank = importlib.import_module("New-TankAssets")

PAINT, EDGE, STEEL, RUBBER, TREAD, RIM, VENT, CARGO, LAMP, TAIL, MARK, SEAT = range(12)
COLORS = (
    (89, 105, 67), (120, 130, 87), (58, 68, 64), (39, 43, 41),
    (56, 61, 55), (114, 122, 95), (47, 55, 48), (118, 108, 71),
    (236, 212, 150), (156, 53, 40), (90, 105, 69), (76, 78, 64),
)


def make_atlas(path):
    atlas = Image.new("RGB", (128, 128), COLORS[STEEL])
    rng = random.Random(925)
    for material, color in enumerate(COLORS):
        tile = Image.new("RGB", (32, 32), color)
        pen = ImageDraw.Draw(tile)
        for _ in range(90):
            x, y = rng.randrange(32), rng.randrange(32)
            shade = rng.choice((-8, -4, 3, 6))
            pen.line((x, y, x + rng.randrange(1, 5), y), tuple(c + shade for c in color))
        if material == TREAD:
            for y in (0, 11, 22, 33):
                for x in (1, 18):
                    pen.polygon([(x, y), (x + 12, y + 4), (x + 12, y + 9), (x, y + 5)],
                                fill=(31, 37, 33))
        if material == RIM:
            pen.ellipse((2, 2, 29, 29), outline=(69, 77, 66), width=2)
            for i in range(6):
                angle = math.tau * i / 6
                x = 15.5 + 9 * math.cos(angle)
                y = 15.5 + 9 * math.sin(angle)
                pen.rectangle((x-1, y-1, x+1, y+1), fill=(61, 68, 59))
                pen.point((x, y-1), fill=(172, 177, 142))
        if material in (VENT, SEAT):
            dark = (25, 32, 29) if material == VENT else (56, 61, 49)
            light = (99, 111, 89) if material == VENT else (93, 98, 78)
            for y in range(4, 29, 5):
                pen.line((3, y, 28, y), fill=dark, width=2)
                pen.line((3, y + 2, 28, y + 2), fill=light)
        if material == CARGO:
            for x in (7, 23):
                pen.rectangle((x, 0, x + 3, 31), fill=(58, 60, 46))
                pen.line((x, 0, x, 31), fill=(158, 147, 104))
        if material in (LAMP, TAIL):
            shine = (252, 232, 177) if material == LAMP else (209, 78, 52)
            for y in range(3, 31, 5):
                pen.line((1, y, 30, y), fill=shine)
        if material == MARK:
            for x in (7, 16):
                pen.polygon([(x + 6, 5), (x + 11, 5), (x + 4, 26), (x - 1, 26)],
                            fill=(204, 195, 143))
        atlas.paste(tile, (material % 4 * 32, material // 4 * 32))
    atlas.save(path)


QUAD_UV = ((0, 1), (0, 0), (1, 0), (1, 1))


def planar_uv(points, u, v):
    def normalize(axis):
        coords = [p[abs(axis)] * (-1 if axis < 0 else 1) for p in points]
        low, high = min(coords), max(coords)
        return [(a - low) / (high - low) for a in coords]

    return list(zip(normalize(u), normalize(v)))


class Part:
    def __init__(self, name):
        self.name = name
        self.positions = {}
        self.faces = []
        self.materials = []
        self.coords = []

    def face(self, points, material, uv=None):
        self.faces.append([self.positions.setdefault(p, len(self.positions)) for p in points])
        self.materials.append(material)
        self.coords.append(uv or (QUAD_UV if len(points) == 4 else [
            (.5 + .5 * math.cos(math.tau * i / len(points)),
             .5 + .5 * math.sin(math.tau * i / len(points))) for i in range(len(points))
        ]))

    def loft(self, rings, sides, bottom, top, end_uv=None):
        self.face(rings[0], bottom, end_uv(rings[0]) if end_uv else None)
        for lower, upper, material in zip(rings[:-1], rings[1:], sides, strict=True):
            self.skin(lower, upper, material)
        cap = rings[-1][::-1]
        self.face(cap, top, end_uv(cap) if end_uv else None)

    def skin(self, lower, upper, material):
        for i in range(len(lower)):
            j = (i + 1) % len(lower)
            self.face([lower[i], upper[i], upper[j], lower[j]], material)

    def box(self, x, y, z, width, height, depth, cut, sides, top):
        half_width, half_depth = width / 2, depth / 2
        section = lambda h: tank.deck(h, half_width, z - half_depth, z + half_depth, cut, x)
        self.loft([section(y), section(y + height)], [sides], sides, top,
                  end_uv=lambda points: planar_uv(points, 0, 2))

    def blender_object(self, material):
        mesh = bpy.data.meshes.new(self.name)
        mesh.from_pydata([(x, -z, y) for x, y, z in self.positions], [], self.faces)
        if mesh.validate():
            raise ValueError(f"Invalid topology in {self.name}")
        topology = bmesh.new()
        try:
            topology.from_mesh(mesh)
            if any(not edge.is_manifold or not edge.is_contiguous for edge in topology.edges):
                raise ValueError(f"Open or inconsistently wound shell in {self.name}")
        finally:
            topology.free()
        mesh.materials.append(material)
        uv_layer = mesh.uv_layers.new(name="Atlas")
        for face, tile, coords in zip(mesh.polygons, self.materials, self.coords, strict=True):
            for loop, (s, t) in zip(face.loop_indices, coords, strict=True):
                uv_layer.data[loop].uv = ((tile % 4 * 32 + 1.5 + 29*s)/128,
                                          1 - (tile // 4 * 32 + 1.5 + 29*t)/128)
        mesh.update()
        obj = bpy.data.objects.new("GEO-" + self.name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        return obj


def body():
    p = Part("ArmoredBody")
    p.loft([tank.deck(.29, .61, -1.50, 1.48, .18),
            tank.deck(.53, .83, -1.75, 1.69, .23),
            tank.deck(.68, .88, -1.63, 1.61, .17),
            tank.deck(.75, .79, -1.46, 1.49, .12)], [STEEL, PAINT, EDGE], STEEL, STEEL)
    # Three integral nose sections form a raked glacis and tapered armored shoulders.
    hood = [
        tank.deck(.62, .78, -1.65, -.48, .19),
        tank.deck(.78, .80, -1.67, -.45, .18),
        [(x, .91 + (z + 1.30) * .18, z) for x, _, z in tank.deck(0, .71, -1.40, -.43, .13)],
    ]
    p.loft(hood, [STEEL, PAINT], STEEL, PAINT)
    vent = [tank.deck(0, .34, -1.28, -.66, .085),
            tank.deck(0, .30, -1.24, -.70, .07)]
    p.loft([[(x, .91 + (z+1.30)*.18 + h, z) for x, _, z in ring]
            for ring, h in zip(vent, (-.012, .023))], [STEEL], STEEL, VENT,
           end_uv=lambda points: planar_uv(points, 0, 2))
    p.loft([tank.deck(.66, .86, .61, 1.67, .16),
            tank.deck(.89, .84, .64, 1.60, .15),
            tank.deck(.98, .75, .68, 1.46, .12)], [PAINT, EDGE], STEEL, PAINT)
    for z in (-1.72, 1.65):
        p.box(0, .37, z, 1.80, .18, .24, .075, STEEL, EDGE)
        for x in (-.57, .57):
            p.box(x, .46, z, .15, .13, .24, .04, STEEL, EDGE)
    for sign in (-1, 1):
        x = sign * .91
        p.loft([tank.deck(.48, .18, -.73, .69, .13, x),
                tank.deck(.62, .22, -.66, .62, .12, x),
                tank.deck(.81, .125, -.61, .57, .09, x - sign*.05)],
               [STEEL, PAINT], STEEL, EDGE)
        outer_x = sign * 1.141
        badge = [(outer_x, .629, -.44), (outer_x, .724, -.36),
                 (outer_x, .724, -.03), (outer_x, .629, .04)]
        # Lay the markings on a real slanted panel that follows the side armor.
        badge = [(x - sign*(y-.62)*.763, y, z) for x, y, z in badge]
        inset = [(x-sign*.018, y, z) for x, y, z in badge]
        if sign > 0:
            badge.reverse()
            inset.reverse()
        p.loft([inset, badge], [EDGE], PAINT, MARK, end_uv=lambda pts: planar_uv(pts, -2, -1))
    return p


def wheels():
    parts = []
    axle_y = .43
    for row, z in (("Front", -1.19), ("Rear", 1.17)):
        for side, sign in (("Left", -1), ("Right", 1)):
            p = Part(row + side + "Wheel")
            tire = [(.79, .32), (.82, .39), (.87, .41),
                    (1.09, .41), (1.15, .36), (1.16, .30)]
            tire = sorted((sign*x, radius) for x, radius in tire)
            rings = [tank.circle("x", (x, axle_y, z), radius, 12) for x, radius in tire]
            p.loft(rings, [RUBBER, RUBBER, TREAD, RUBBER, RUBBER], RUBBER, RUBBER)
            rim = sorted((sign*x, radius) for x, radius in ((1.13, .255), (1.167, .243), (1.177, .195)))
            p.loft([tank.circle("x", (x, axle_y, z), radius, 10) for x, radius in rim],
                   [STEEL, EDGE], RIM, RIM, end_uv=lambda pts: planar_uv(pts, 2, -1))
            p.loft([tank.circle("x", (x, axle_y, z), .086, 8)
                    for x in sorted([sign*1.151, sign*1.191])], [STEEL], STEEL, STEEL)
            parts.append(p)
    return parts


def fenders():
    p = Part("AngularFenders")
    # Two runs around each arch give the guards a real beveled edge and tire clearance.
    profile = [(-.52, .59), (-.36, .88), (-.22, .95), (.24, .95), (.39, .86), (.51, .59)]
    for sign in (-1, 1):
        for z in (-1.19, 1.17):
            for (za, ya), (zb, yb) in zip(profile, profile[1:]):
                def edge(x, height):
                    return [(sign*x, ya+height, z+za), (sign*x, yb+height, z+zb)]
                a, b = edge(.72, .014), edge(1.15, .004)
                c, d = edge(1.18, -.037), edge(.73, -.060)
                points = [a, b, c, d]
                for i, tile in enumerate((PAINT, EDGE, STEEL, STEEL)):
                    first, second = points[i], points[(i + 1) % 4]
                    face = [first[0], first[1], second[1], second[0]]
                    p.face(face if sign > 0 else face[::-1], tile)
                if za == profile[0][0]:
                    cap = [e[0] for e in points]
                    p.face(cap if sign > 0 else cap[::-1], STEEL)
                if zb == profile[-1][0]:
                    cap = [e[1] for e in reversed(points)]
                    p.face(cap if sign > 0 else cap[::-1], STEEL)
    return p


def bar(part, start, end, radius, tile, sides=8):
    axis = (Vector(end) - Vector(start)).normalized()
    right = axis.orthogonal().normalized()
    up = right.cross(axis).normalized()
    rings = [[tuple(Vector(center) + radius * (math.cos(angle) * right + math.sin(angle) * up))
              for angle in (math.tau * i / sides for i in range(sides))] for center in (start, end)]
    part.loft(rings, [tile], tile, tile)


def cockpit():
    p = Part("OpenCockpit")
    for x in (-.45, .45):
        p.box(x, .744, .17, .63, .112, .61, .065, STEEL, SEAT)
        seatback = [tank.deck(.80, .31, .40, .57, .04, x),
                    tank.deck(1.16, .30, .47, .61, .035, x),
                    tank.deck(1.23, .24, .49, .59, .03, x)]
        p.loft(seatback, [SEAT, STEEL], STEEL, STEEL)
        p.box(x, .96, -.474, .59, .127, .113, .048, STEEL, EDGE)
        # Low dash and split instrument hoods leave both head/shoulder volumes open.
        p.box(x, 1.064, -.48, .36, .033, .092, .029, STEEL, VENT)
    for sign in (-1, 1):
        bar(p, (sign*.79, .81, .64), (sign*.74, 1.36, .73), .065, STEEL)
        bar(p, (sign*.74, 1.36, .73), (sign*.63, 1.47, .74), .065, STEEL)
        bar(p, (sign*.75, 1.35, .74), (sign*.72, .95, 1.35), .044, STEEL)
    bar(p, (-.65, 1.47, .74), (.65, 1.47, .74), .062, STEEL)
    bar(p, (-.45, .98, -.50), (-.45, 1.11, -.325), .035, STEEL)
    center = Vector((-.45, 1.11, -.325))
    normal = Vector((0, .08, .124)).normalized()
    steering = []
    for i in range(10):
        angle = math.tau * i / 10
        radial = Vector((.154*math.cos(angle), .124*math.sin(angle), -.08*math.sin(angle)))
        section = []
        for j in range(4):
            turn = math.tau * j / 4
            section.append(tuple(center + radial + .025*(math.cos(turn)*radial.normalized() + math.sin(turn)*normal)))
        steering.append(section)
    for i, section in enumerate(steering):
        p.skin(section, steering[(i+1) % len(steering)], RUBBER)
    bar(p, (-.54, 1.11, -.325), (-.36, 1.11, -.325), .026, STEEL, 6)
    return p


def fittings():
    p = Part("LightsAndStowage")
    for x in (-.63, .63):
        p.loft([tank.circle("-z", (x, .757, -1.59), .130, 8),
                tank.circle("-z", (x, .757, -1.688), .111, 8),
                tank.circle("-z", (x, .757, -1.702), .086, 8)],
               [STEEL, EDGE], STEEL, LAMP, end_uv=lambda pts: planar_uv(pts, 0, -1))
        p.box(x, .62, 1.675, .23, .13, .12, .025, STEEL, STEEL)
        p.box(x, .65, 1.737, .16, .076, .018, .014, TAIL, TAIL)
    p.box(.30, .962, 1.16, .53, .21, .47, .055, PAINT, CARGO)
    p.box(-.32, .966, 1.16, .51, .043, .43, .045, STEEL, VENT)
    p.box(0, .48, 1.78, .20, .09, .085, .028, STEEL, EDGE)
    return p


def save_dae(path, objects, parts):
    mesh = tank.Mesh("OffroadCar")
    for obj, part in zip(objects, parts, strict=True):
        data = obj.data
        data.calc_loop_triangles()
        for triangle in data.loop_triangles:
            polygon = data.polygons[triangle.polygon_index]
            coords = dict(zip(polygon.loop_indices, part.coords[polygon.index], strict=True))
            points = [(x, z, -y) for x, y, z in [data.vertices[i].co for i in triangle.vertices]]
            mesh.face(points, part.materials[polygon.index], [coords[i] for i in triangle.loops])
    root = ET.Element("COLLADA", xmlns="http://www.collada.org/2005/11/COLLADASchema", version="1.4.1")
    asset = ET.SubElement(root, "asset")
    ET.SubElement(asset, "unit", name="meter", meter="1")
    ET.SubElement(asset, "up_axis").text = "Y_UP"
    mesh.write(ET.SubElement(root, "library_geometries"))
    scene = ET.SubElement(ET.SubElement(root, "library_visual_scenes"), "visual_scene", id="Scene")
    node = ET.SubElement(scene, "node", id="OffroadCar", name="OffroadCar", type="NODE")
    ET.SubElement(node, "matrix", sid="transform").text = "1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1"
    ET.SubElement(node, "instance_geometry", url="#OffroadCar-mesh", name="OffroadCar")
    ET.SubElement(ET.SubElement(root, "scene"), "instance_visual_scene", url="#Scene")
    ET.indent(root, space="  ")
    path.write_bytes(ET.tostring(root, encoding="utf-8", xml_declaration=True))
    print(f"OffroadCar: {len(mesh.indices)//9} triangles")


def preview(directory):
    directory.mkdir(parents=True, exist_ok=True)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 18
    scene.cycles.use_denoising = True
    scene.world = bpy.data.worlds.new("Studio world")
    scene.world.color = (.28, .28, .28)
    scene.render.resolution_x = 980
    scene.render.resolution_y = 730
    scene.render.resolution_percentage = 100
    scene.view_settings.view_transform = "AgX"
    bpy.ops.mesh.primitive_plane_add(size=200)
    floor = bpy.context.object
    floor.name = "GEO-StudioFloor"
    material = bpy.data.materials.new("Studio floor")
    material.diffuse_color = (.21, .24, .24, 1)
    floor.data.materials.append(material)
    for label, position, power, radius in (
        ("Key", (-3, 4, 6), 900, 5), ("Fill", (5, 2, 3), 460, 4), ("Rim", (0, -5, 5), 1100, 4)
    ):
        lamp = bpy.data.lights.new(label, "AREA")
        lamp.energy, lamp.shape, lamp.size = power, "DISK", radius
        obj = bpy.data.objects.new(label, lamp)
        scene.collection.objects.link(obj)
        obj.location = position
        obj.rotation_euler = (-obj.location).to_track_quat("-Z", "Y").to_euler()
    camera = bpy.data.cameras.new("Vehicle preview")
    camera.type, camera.ortho_scale = "ORTHO", 5.3
    scene.camera = bpy.data.objects.new("Vehicle preview", camera)
    scene.collection.objects.link(scene.camera)
    for name, position in (("front", (-4.5, 6.4, 3.5)), ("rear", (4.4, -5.8, 4.0))):
        scene.camera.location = position
        scene.camera.rotation_euler = (Vector((0, 0, .68)) - scene.camera.location).to_track_quat("-Z", "Y").to_euler()
        scene.render.filepath = str(directory / f"OffroadCar-{name}.png")
        bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("project_root", type=Path)
    parser.add_argument("--preview", type=Path)
    args = parser.parse_args()
    assets = args.project_root / "src/SCIEPort/Assets"
    texture = assets / "Textures/OffroadCar.png"
    make_atlas(texture)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    material = bpy.data.materials.new("Offroad car atlas")
    material.use_nodes = True
    nodes = material.node_tree.nodes
    atlas = nodes.new("ShaderNodeTexImage")
    atlas.image = bpy.data.images.load(str(texture.resolve()))
    atlas.interpolation = "Closest"
    surface = nodes.get("Principled BSDF")
    surface.inputs["Roughness"].default_value = .78
    material.node_tree.links.new(atlas.outputs["Color"], surface.inputs["Base Color"])
    parts = [body(), fenders(), *wheels(), cockpit(), fittings()]
    objects = [part.blender_object(material) for part in parts]
    save_dae(assets / "Models/OffroadCar.dae", objects, parts)
    if args.preview:
        preview(args.preview.resolve())
        atlas.image.pack()
        bpy.ops.wm.save_as_mainfile(filepath=str(args.preview.resolve() / "OffroadCar.blend"))
