"""Run with blender -b --factory-startup -P Render-Christmas.py. No game assets required."""
from math import radians
from pathlib import Path
import xml.etree.ElementTree as ET

import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[1]
assets = root / "src/SCIEPort/Assets"
scene = bpy.context.scene
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.engine = "CYCLES"
scene.cycles.samples = 16
scene.cycles.use_denoising = True
scene.render.resolution_x, scene.render.resolution_y = 1616, 666
scene.render.resolution_percentage = 100
scene.render.filepath = str(root / "docs/assets/Christmas.png")
scene.world = bpy.data.worlds.new("Winter daylight")
scene.world.color = (.52,.64,.81)
scene.view_settings.view_transform = "AgX"
scene.view_settings.look = "AgX - Medium High Contrast"


def material(name, color):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*color, 1)
    return mat


suit = material("Christmas", (.5,.01,.01))
tex = suit.node_tree.nodes.new('ShaderNodeTexImage')
tex.image = bpy.data.images.load(str(assets / "Textures/Christmas.png"))
tex.interpolation = "Closest"
suit.node_tree.links.new(tex.outputs["Color"], suit.node_tree.nodes["Principled BSDF"].inputs["Base Color"])
ice = material("Snow", (.74,.87,.89))
floor_mat = material("Evergreen", (.018,.076,.077))


def look(label, offset, yaw, depth):
    tree = ET.parse(assets / f"Models/{label}.dae")
    for el in tree.iter():
        el.tag = el.tag.split("}")[-1]
    def read(suffix):
        return list(map(float,tree.find(f".//source[@id='{label}_Body_{suffix}']/float_array").text.split()))
    p, uv = read("pos"), read("uv")
    coords = [(-x,z-depth,y) for x,y,z in zip(p[::3],p[1::3],p[2::3])]
    mesh = bpy.data.meshes.new(label)
    mesh.from_pydata(coords, [], [(i,i+1,i+2) for i in range(0,len(coords),3)])
    mesh.uv_layers.new().data.foreach_set("uv",uv)
    obj = bpy.data.objects.new("GEO-"+label,mesh)
    scene.collection.objects.link(obj)
    obj.location = (offset,0,0)
    obj.rotation_euler.z = radians(yaw)
    mesh.materials.append(suit)
    bpy.ops.mesh.primitive_cylinder_add(vertices=64,radius=.457,depth=.06,location=(offset,0,-.031))
    base = bpy.context.object
    base.name = "GEO-"+label+"-stand"
    base.data.materials.append(ice)


look("ChristmasPresent", -1.44, 26, 0)
look("CandyCane", -.48, -12, 0)
look("ChristmasStocking", .48, -12, .39)
look("ChristmasStockingFull", 1.44, -12, .39)
bpy.ops.mesh.primitive_plane_add(size=100,location=(0,0,-.062))
bpy.context.object.name = "GEO-Floor"
bpy.context.object.data.materials.append(floor_mat)
for pos, power, size in (((-3,-4,5),360,3), ((3,-2,3),130,2.5), ((1,2,4),410,2)):
    bpy.ops.object.light_add(type="AREA", location=pos)
    lamp = bpy.context.object
    lamp.rotation_euler = (Vector((0,0,1))-lamp.location).to_track_quat("-Z","Y").to_euler()
    lamp.data.energy, lamp.data.shape, lamp.data.size = power, "DISK", size
bpy.ops.object.camera_add(location=(0,-8,2.15))
camera = scene.camera = bpy.context.object
camera.data.type, camera.data.ortho_scale = "ORTHO", 4.12
camera.rotation_euler = (Vector((0,0,.458))-camera.location).to_track_quat("-Z","Y").to_euler()
bpy.ops.render.render(write_still=True)
