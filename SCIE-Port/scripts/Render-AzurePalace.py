"""Render an offline review of the authored cells and exported runtime architecture meshes."""
import argparse
from collections import defaultdict
import json
import math
from pathlib import Path
import sys

import bpy
from mathutils import Vector


def location(x, y, z):
    return x, -z, y


def point_camera(obj, point):
    obj.rotation_euler = (Vector(point) - obj.location).to_track_quat("-Z", "Y").to_euler()


def material(name, color=None, pane=False):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Roughness"].default_value = .51 if pane else .72
    if color:
        shader.inputs["Base Color"].default_value = (*color, 1)
    else:
        attribute = mat.node_tree.nodes.new("ShaderNodeVertexColor")
        attribute.layer_name = "SCNETColor"
        mat.node_tree.links.new(attribute.outputs["Color"], shader.inputs["Base Color"])
        if pane:
            mat.surface_render_method = "DITHERED"
            mat.node_tree.links.new(attribute.outputs["Alpha"], shader.inputs["Alpha"])
    return mat


def make_part(key, data, sample, mat):
    vertices = []
    for x, y, z, *_ in sample["vertices"]:
        if data & 4:
            x = 1 - x
        for _ in range(data & 3):
            x, z = z, 1 - x
        vertices.append(location(x, y, z))
    indices = sample["indices"]
    faces = []
    for i in range(0, len(indices), 3):
        a, b, c = indices[i:i + 3]
        faces.append((a, b, c) if data & 4 else (a, c, b))
    mesh = bpy.data.meshes.new(f"{key}_{data}_{mat.name}")
    mesh.from_pydata(vertices, [], faces)
    colors = mesh.color_attributes.new(name="SCNETColor", type="BYTE_COLOR", domain="POINT")
    for index, value in enumerate(sample["vertices"]):
        colors.data[index].color_srgb = tuple(v / 255 for v in value[3:7])
    mesh.materials.append(mat)
    return mesh


def add_cube(bucket, cell, cells, height=1.0):
    x, y, z = (cell[k] for k in "xyz")
    vertices, faces = bucket
    points = [(0, 0, 0), (1, 0, 0), (1, height, 0), (0, height, 0),
              (0, 0, 1), (1, 0, 1), (1, height, 1), (0, height, 1)]
    directions = ((-1, 0, 0), (1, 0, 0), (0, -1, 0), (0, 1, 0), (0, 0, -1), (0, 0, 1))
    quads = ((0, 4, 7, 3), (1, 2, 6, 5), (0, 1, 5, 4), (3, 7, 6, 2), (0, 3, 2, 1), (4, 5, 6, 7))
    for (dx, dy, dz), face in zip(directions, quads):
        if height == 1 and (x + dx, y + dy, z + dz) in cells:
            continue
        start = len(vertices)
        vertices.extend(location(x + points[i][0], y + points[i][1], z + points[i][2]) for i in face)
        faces.append(tuple(range(start, start + 4)))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("blueprint", type=Path)
    parser.add_argument("parts", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--book-meshes", type=Path)
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    args.output.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    scene = bpy.context.scene
    cells = json.loads(args.blueprint.read_text(encoding="utf-8"))["cells"]
    parts = json.loads(args.parts.read_text(encoding="utf-8-sig"))
    if args.book_meshes:
        parts.extend(json.loads(args.book_meshes.read_text(encoding="utf-8-sig")))
    by_part = {(p["id"], p["data"] >> 3): p["parts"] for p in parts}
    ids = {f"Azure{name}Block": 869+i for i, name in enumerate(
        ("Bed", "Roof", "Finial", "Stonework", "Glazing", "Salon", "Botanical", "Lighting", "Cabinetry", "Canopy", "Stair"))}
    ids.update({"BookshelfBlock": 973, "BookPileBlock": 976, "AncientTelescopeBlock": 1020})
    opaque, glass = material("Terrain vertex colour"), material("Terrain translucent glass", pane=True)
    fallback = {
        "MarbleBlock": (.78, .73, .65), "PlanksBlock": (.35, .19, .10),
        "WoodenDoorBlock": (.35, .22, .1), "HomeSofaBlock": (.11, .23, .48),
        "HomeSinkBlock": (.59, .60, .59)
    }
    carpet = {3: (.13, .26, .57), 5: (.63, .47, .20), 10: (.63, .28, .39)}
    cubes = defaultdict(lambda: ([], []))
    solids = {tuple(c[k] for k in "xyz") for c in cells if c.get("f", "cube") == "cube"}
    meshes = {}
    for c in cells:
        key, data = c["key"], c.get("d", 0)
        if key not in ids:
            height = {"door": 1.92, "carpet": .065, "home": .65}.get(c.get("f"), 1)
            bucket = (key, data if key == "CarpetBlock" else 0)
            add_cube(cubes[bucket], c, solids, height)
            continue
        for i, part in enumerate(by_part[ids[key], data >> 3]):
            if not part["vertices"]:
                continue
            tag = key, data, i
            if tag not in meshes:
                meshes[tag] = make_part(key, data, part, glass if i else opaque)
            obj = bpy.data.objects.new(key, meshes[tag])
            scene.collection.objects.link(obj)
            obj.location = location(*(c[k] for k in "xyz"))
    for (key, data), (verts, faces) in cubes.items():
        mesh = bpy.data.meshes.new(key)
        mesh.from_pydata(verts, [], faces)
        tone = carpet[data] if key == "CarpetBlock" else fallback[key]
        mesh.materials.append(material(key, tone))
        scene.collection.objects.link(bpy.data.objects.new(key, mesh))
    bpy.ops.mesh.primitive_plane_add(size=180, location=(20, -20, -.04))
    bpy.context.object.data.materials.append(material("Review ground", (.12, .17, .24)))
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    bg.inputs[0].default_value = (.24, .34, .53, 1)
    bg.inputs[1].default_value = .55
    for name, at, strength, tint in (
        ("Warm key", (7, 58, -38), 2.4, (1, .86, .70)),
        ("Cool fill", (55, 42, 41), .8, (.72, .84, 1)),
    ):
        light = bpy.data.lights.new(name, "SUN")
        light.energy, light.color, light.angle = strength, tint, math.radians(8)
        obj = bpy.data.objects.new(name, light)
        scene.collection.objects.link(obj)
        obj.location = location(*at)
        point_camera(obj, location(20, 15, 20))
    cam = bpy.data.objects.new("Palace review camera", bpy.data.cameras.new("Palace review camera"))
    scene.collection.objects.link(cam)
    scene.camera = cam
    cam.data.type, cam.data.ortho_scale = "ORTHO", 63
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x, scene.render.resolution_y = 1280, 1110
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.view_settings.view_transform = "AgX"
    shots = {
        "palace-front": ((15, 42, -71), (20, 20, 19), 65),
        "palace-rear": ((-43, 59, 97), (20, 21, 21), 65),
        "palace-overhead": ((22, 119, 21), (20, 0, 20), 53),
        "palace-gallery": ((20, 7, 9), (20, 9, 21), 0),
    }
    for name, (eye, target, scale) in shots.items():
        cam.location = location(*eye)
        point_camera(cam, location(*target))
        cam.data.type = "ORTHO" if scale else "PERSP"
        if scale:
            cam.data.ortho_scale = scale
        else:
            cam.data.lens = 22
        scene.render.filepath = str((args.output / (name + ".png")).resolve())
        bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    main()
