"""Run with blender -b --factory-startup -P Render-SantaSuit.py. No game assets required."""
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
scene.render.resolution_x, scene.render.resolution_y = 1440, 960
scene.render.resolution_percentage = 100
scene.render.filepath = str(root / "docs/assets/SantaSuit.png")
scene.world = bpy.data.worlds.new("Winter daylight")
scene.world.color = (.52,.64,.81)
scene.view_settings.view_transform = "AgX"
scene.view_settings.look = "AgX - Medium High Contrast"


def material(name, color):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*color, 1)
    return mat


suit = material("Woven cloth", (.5,.01,.01))
tex = suit.node_tree.nodes.new('ShaderNodeTexImage')
tex.image = bpy.data.images.load(str(assets / "Textures/SantaSuit.png"))
tex.interpolation = "Closest"
suit.node_tree.links.new(tex.outputs["Color"], suit.node_tree.nodes["Principled BSDF"].inputs["Base Color"])
skin = material("Mannequin", (.76,.39,.24))
eyes = material("Eyes", (.023,.015,.012))
brows = material("Eyebrows", (.88,.82,.71))
ice = material("Snow", (.64,.8,.86))
floor_mat = material("Glacier", (.053,.138,.19))
tree = ET.parse(assets / "Models/SantaSuit.dae")
for el in tree.iter():
    el.tag = el.tag.split("}")[-1]


def box(name, center, size, mat, parent, bevel=.006):
    bpy.ops.mesh.primitive_cube_add(size=1)
    cube = bpy.context.object
    cube.name = "GEO-" + name
    cube.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    cube.parent, cube.location = parent, center
    cube.data.materials.append(mat)
    mod = cube.modifiers.new("Edge", "BEVEL")
    mod.width, mod.segments = bevel, 1


def look(label, offset, yaw):
    pose = bpy.data.objects.new("GEO-" + label, None)
    scene.collection.objects.link(pose)
    pose.location = (offset,0,0)
    pose.rotation_euler.z = radians(yaw)
    # An original neutral head to mark the eye line, independent of the game skin.
    box(label+"-head", (0,-.005,1.51), (.294,.29,.36), skin, pose, .043)
    for x in (-.064,.064):
        box(label+"-eye",(x,-.155,1.509),(.022,.018,.032),eyes,pose,.004)
        box(label+"-brow",(x,-.158,1.549),(.062,.017,.015),brows,pose,.004)
    box(label+"-nose",(0,-.17,1.469),(.052,.059,.045),skin,pose,.012)
    for node in tree.findall(".//visual_scene//node"):
        name = node.get("name")
        def read(suffix):
            return list(map(float,tree.find(f".//source[@id='SantaSuit_{name}_{suffix}']/float_array").text.split()))
        m = list(map(float,node.find("matrix").text.split()))
        p, uv = read("pos"), read("uv")
        coords = [(-x-m[3],z+m[11],y+m[7]) for x,y,z in zip(p[::3],p[1::3],p[2::3])]
        mesh = bpy.data.meshes.new(name)
        mesh.from_pydata(coords, [], [(i,i+1,i+2) for i in range(0,len(coords),3)])
        mesh.uv_layers.new().data.foreach_set("uv",uv)
        obj = bpy.data.objects.new("GEO-"+label+"-"+name,mesh)
        scene.collection.objects.link(obj)
        obj.parent = pose
        mesh.materials.append(suit)
    bpy.ops.mesh.primitive_cylinder_add(vertices=64,radius=.495,depth=.05,location=(offset,0,-.03))
    base = bpy.context.object
    base.name = "GEO-"+label+"-stand"
    base.data.materials.append(ice)


look("Front", -1.04, 0)
look("Quarter", 0, -35)
look("Back", 1.04, 162)
box("Floor",(0,0,-.11),(100,100,.1),floor_mat,None)
for pos, power, size in (((-3,-4,5),315,3), ((3,-2,3),130,2.5), ((1,2,4),410,2)):
    bpy.ops.object.light_add(type="AREA", location=pos)
    lamp = bpy.context.object
    lamp.rotation_euler = (Vector((0,0,1))-lamp.location).to_track_quat("-Z","Y").to_euler()
    lamp.data.energy, lamp.data.shape, lamp.data.size = power, "DISK", size
bpy.ops.object.camera_add(location=(0,-8,1.98))
camera = scene.camera = bpy.context.object
camera.data.type, camera.data.ortho_scale = "ORTHO", 3.35
camera.rotation_euler = (Vector((0,0,.94))-camera.location).to_track_quat("-Z","Y").to_euler()
bpy.ops.render.render(write_still=True)
