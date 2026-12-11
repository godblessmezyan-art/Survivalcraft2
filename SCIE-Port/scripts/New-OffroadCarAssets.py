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

PAINT, EDGE, STEEL, RUBBER, TREAD, RIM, VENT, ACCENT, LAMP, TAIL, MARK, SEAT = range(12)
COLORS = (
    (24, 91, 198), (53, 135, 230), (34, 47, 65), (28, 33, 42),
    (44, 53, 66), (112, 134, 157), (39, 51, 67), (211, 117, 33),
    (183, 222, 249), (178, 38, 50), (24, 91, 198), (49, 62, 81),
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
                                fill=(25, 31, 42))
        if material == RIM:
            pen.ellipse((2, 2, 29, 29), outline=(47, 78, 117), width=2)
            for i in range(6):
                angle = math.tau * i / 6
                x = 15.5 + 9 * math.cos(angle)
                y = 15.5 + 9 * math.sin(angle)
                pen.rectangle((x-1, y-1, x+1, y+1), fill=(52, 66, 84))
                pen.point((x, y-1), fill=(185, 207, 226))
        if material in (VENT, SEAT):
            dark = (21, 28, 39) if material == VENT else (35, 47, 67)
            light = (89, 112, 140) if material == VENT else (70, 95, 129)
            for y in range(4, 29, 5):
                pen.line((3, y, 28, y), fill=dark, width=2)
                pen.line((3, y + 2, 28, y + 2), fill=light)
        if material in (LAMP, TAIL):
            shine = (233, 251, 255) if material == LAMP else (234, 71, 76)
            for y in range(3, 31, 5):
                pen.line((1, y, 30, y), fill=shine)
        if material == MARK:
            pen.polygon([(11, 29), (20, 2), (23, 2), (14, 29)], fill=(179, 225, 255))
            pen.polygon([(16, 29), (25, 2), (27, 2), (18, 29)], fill=(72, 157, 235))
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
            self.face([lower[i], upper[i], upper[j], lower[j]], material(i) if callable(material) else material)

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
    p = Part("BlueBodywork")
    p.loft([tank.deck(.26, .58, -1.35, 1.40, .16),
            tank.deck(.48, .70, -1.64, 1.61, .20),
            tank.deck(.71, .84, -1.55, 1.56, .17),
            tank.deck(.75, .78, -1.42, 1.48, .13)], [STEEL, PAINT, STEEL], STEEL, STEEL)

    # Broad upright nose topped by a short, beveled hood with a raised center ridge.
    p.loft([tank.deck(.64, .75, -1.65, -.47, .18),
            tank.deck(.90, .85, -1.72, -.43, .17),
            tank.deck(1.01, .76, -1.62, -.46, .14)], [PAINT, EDGE], STEEL, PAINT)
    p.loft([tank.deck(.988, .39, -1.56, -.62, .13),
            tank.deck(1.064, .28, -1.38, -.64, .105)], [PAINT], PAINT, EDGE)
    p.box(0, 1.056, -.86, .41, .022, .27, .044, STEEL, VENT)

    # Flared rear quarters frame a low cargo deck with a visible blue tailgate.
    p.loft([tank.deck(.65, .84, .59, 1.64, .21),
            tank.deck(.84, .89, .59, 1.71, .20),
            tank.deck(.94, .76, .62, 1.59, .13)], [PAINT, EDGE], STEEL, PAINT)
    p.box(0, .39, -1.72, 1.71, .18, .30, .10, STEEL, STEEL)
    p.box(0, .31, -1.59, .91, .13, .37, .075, RIM, RIM)
    p.box(0, .43, 1.64, 1.58, .15, .27, .090, STEEL, EDGE)
    for sign in (-1, 1):
        x = sign * .89
        p.loft([tank.deck(.49, .10, -.83, .80, .080, x),
                tank.deck(.60, .205, -.80, .76, .11, x),
                tank.deck(.82, .14, -.72, .75, .10, x - sign*.03)],
               [STEEL, lambda i: MARK if i == (0 if sign > 0 else 4) else PAINT], STEEL, EDGE)
    return p


def wheels():
    parts = []
    axle_y = .458
    for row, z in (("Front", -1.16), ("Rear", 1.16)):
        for side, sign in (("Left", -1), ("Right", 1)):
            p = Part(row + side + "Wheel")
            tire = [(.77, .33), (.81, .417), (.87, .44),
                    (1.095, .44), (1.149, .407), (1.16, .315)]
            tire = sorted((sign*x, radius) for x, radius in tire)
            rings = [tank.circle("x", (x, axle_y, z), radius, 12) for x, radius in tire]
            p.loft(rings, [RUBBER, RUBBER, TREAD, RUBBER, RUBBER], RUBBER, RUBBER)
            rim = sorted((sign*x, radius) for x, radius in ((1.13, .273), (1.167, .251), (1.176, .214)))
            p.loft([tank.circle("x", (x, axle_y, z), radius, 10) for x, radius in rim],
                   [RIM, PAINT] if sign > 0 else [PAINT, RIM], RIM, RIM,
                   end_uv=lambda pts: planar_uv(pts, 2, -1))
            p.loft([tank.circle("x", (x, axle_y, z), .086, 8)
                    for x in sorted([sign*1.151, sign*1.191])], [STEEL], STEEL, STEEL)
            parts.append(p)
    return parts


def fenders():
    p = Part("FlaredWheelArches")
    profile = [(-.53, .64), (-.43, .87), (-.26, 1.005), (.23, 1.005), (.43, .86), (.53, .63)]
    for sign in (-1, 1):
        for z in (-1.16, 1.16):
            for (za, ya), (zb, yb) in zip(profile, profile[1:]):
                def edge(x, height):
                    return [(sign*x, ya+height, z+za), (sign*x, yb+height, z+zb)]
                a, b = edge(.70, .027), edge(1.12, .001)
                c, d = edge(1.193, -.066), edge(.716, -.064)
                points = [a, b, c, d]
                for i, tile in enumerate((EDGE, STEEL, STEEL, PAINT)):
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
    p = Part("BucketSeatsAndRollHoop")
    for x in (-.45, .45):
        p.box(x, .744, .19, .63, .112, .58, .08, STEEL, SEAT)
        seatback = [tank.deck(.81, .30, .43, .60, .06, x),
                    tank.deck(1.09, .285, .45, .65, .06, x),
                    tank.deck(1.265, .18, .51, .68, .048, x)]
        p.loft(seatback, [lambda i: SEAT if i == 6 else STEEL, STEEL], STEEL, PAINT)
    p.box(0, .937, -.44, 1.33, .10, .17, .049, STEEL, STEEL)
    p.box(-.45, 1.02, -.457, .35, .047, .115, .033, STEEL, VENT)
    for sign in (-1, 1):
        bar(p, (sign*.82, .84, .64), (sign*.76, 1.34, .74), .068, STEEL, 6)
        bar(p, (sign*.76, 1.34, .74), (sign*.58, 1.455, .75), .068, STEEL, 6)
        bar(p, (sign*.76, 1.32, .75), (sign*.675, .92, 1.52), .047, STEEL, 6)
    bar(p, (-.60, 1.455, .75), (.60, 1.455, .75), .063, STEEL)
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
    p = Part("FasciaAndSpareWheel")

    def panel(x, y, z, width, height, cut, direction, cap):
        inner = tank.deck(0, width/2, -height/2, height/2, cut)
        outer = tank.deck(0, width/2-.014, -height/2+.012, height/2-.012, cut*.85)
        p.loft([[(x+a, y-direction*b, z+direction*depth) for a, _, b in ring]
                for ring, depth in ((inner, -.076), (outer, 0))],
               [STEEL], STEEL, cap, end_uv=lambda points: planar_uv(points, 0, -1))

    panel(0, .786, -1.756, .73, .216, .051, -1, VENT)
    for x in (-.555, .555):
        panel(x, .823, -1.747, .34, .129, .046, -1, LAMP)
        panel(x, .782, 1.736, .39, .115, .041, 1, TAIL)
        p.box(x, .48, -1.845, .113, .065, .121, .022, ACCENT, ACCENT)
    p.box(-.38, .928, 1.105, .43, .047, .43, .042, STEEL, VENT)
    spare = [(.928, .255), (.966, .328), (1.067, .328), (1.108, .257)]
    p.loft([tank.circle("y", (.265, y, 1.235), radius, 10) for y, radius in spare],
           [RUBBER, TREAD, RUBBER], RUBBER, RUBBER)
    p.loft([tank.circle("y", (.265, y, 1.235), radius, 10) for y, radius in ((1.102, .18), (1.125, .161))],
           [EDGE], RIM, RIM, end_uv=lambda points: planar_uv(points, 0, 2))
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
    scene.view_settings.look = "AgX - Medium High Contrast"
    bpy.ops.mesh.primitive_plane_add(size=200)
    floor = bpy.context.object
    floor.name = "GEO-StudioFloor"
    material = bpy.data.materials.new("Studio floor")
    material.diffuse_color = (.24, .23, .21, 1)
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
    surface.inputs["Roughness"].default_value = .66
    material.node_tree.links.new(atlas.outputs["Color"], surface.inputs["Base Color"])
    parts = [body(), fenders(), *wheels(), cockpit(), fittings()]
    objects = [part.blender_object(material) for part in parts]
    save_dae(assets / "Models/OffroadCar.dae", objects, parts)
    if args.preview:
        preview(args.preview.resolve())
        atlas.image.pack()
        bpy.ops.wm.save_as_mainfile(filepath=str(args.preview.resolve() / "OffroadCar.blend"))
