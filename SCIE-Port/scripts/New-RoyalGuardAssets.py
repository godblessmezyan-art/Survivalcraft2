"""Generate the original Royal Guard mesh and atlas. --preview uses Blender."""
import importlib.util
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

source = Path(__file__).with_name("New-WildArthropodAssets.py")
spec = importlib.util.spec_from_file_location("wildlife_geometry", source)
geometry = importlib.util.module_from_spec(spec)
spec.loader.exec_module(geometry)

BLACK, DARK, EDGE, STEEL, LIGHT, WHITE, NAVY, BLUE, AZURE, GOLD, GILT, SHADOW, SKIN, SKIN_LIGHT, HAIR, LINING = range(16)
PALETTE = (
    (24, 31, 44), (49, 66, 88), (105, 131, 158), (151, 178, 201),
    (202, 221, 232), (232, 235, 226), (19, 40, 85), (22, 64, 139),
    (32, 102, 181), (178, 120, 48), (245, 197, 94), (96, 62, 34),
    (179, 124, 98), (220, 163, 129), (52, 40, 43), (35, 77, 115),
)


def armor(guard, bone, rings, colors):
    """Build octagonal armor sections from height, center, half-width, depth and chamfer."""
    vertices = []
    for y, x, z, w, d, bevel in rings:
        c = min(w, d) * bevel
        corners = ((-w+c, -d), (w-c, -d), (w, -d+c), (w, d-c),
                   (w-c, d), (-w+c, d), (-w, d-c), (-w, -d+c))
        vertices.extend((x + a, y, z + b) for a, b in corners)
    guard.mesh(bone, vertices, [tuple(range(8))], colors[0])
    for ring in range(len(rings) - 1):
        for i in range(8):
            a, b = 8 * ring + i, 8 * ring + (i + 1) % 8
            guard.mesh(bone, vertices, [(b, a, a+8, b+8)], colors[1 + i % (len(colors) - 1)])
    guard.mesh(bone, vertices, [tuple(reversed(range(len(vertices)-8, len(vertices))))], colors[-1])


def plate(guard, bone, contour, color, depth=.012):
    """Extrude a convex front-facing plate along Z."""
    count = len(contour)
    front = tuple(range(count))
    if sum(contour[i][0] * contour[(i+1) % count][1]
           - contour[(i+1) % count][0] * contour[i][1] for i in front) > 0:
        front = front[::-1]
    vertices = contour + [(x, y, z + depth) for x, y, z in contour]
    back = tuple(i + count for i in front[::-1])
    sides = [(j, i, i + count, j + count) for i, j in zip(front, front[1:] + front[:1])]
    faces = [front, back, *sides]
    guard.mesh(bone, vertices, faces if depth > 0 else [face[::-1] for face in faces], color)


def diamond(guard, bone, x, y, z, w, h, color, back=False):
    side = -1 if back else 1
    plate(guard, bone, [(x, y+h, z), (x+w, y, z+.006*side),
                        (x, y-h, z), (x-w, y, z+.006*side)], color, .016*side)


def crest(guard, bone, x, y, z, size):
    diamond(guard, bone, x, y, z, .32*size, size, GILT)
    diamond(guard, bone, x, y, z-.003, .76*size, .25*size, GOLD)
    for side in (-1, 1):
        plate(guard, bone, [(x+side*.18*size, y+.15*size, z-.007),
                           (x+side*.54*size, y+.55*size, z+.004),
                           (x+side*.37*size, y+.04*size, z-.007)], GILT)
    diamond(guard, bone, x, y, z-.018, .18*size, .27*size, WHITE)


def build(castle_guard=False):
    guard = geometry.Creature("RoyalGuard")
    guard.bone("Torso", "Body", (0, 1.045, 0))
    guard.bone("Head", "Torso", (0, 1.745, -.006))
    guard.bone("Cape", "Torso", (0, 1.632, .155))
    guard.bone("ArmL", "Torso", (-.327, 1.605, 0))
    guard.bone("ArmR", "Torso", (.327, 1.605, 0))
    guard.bone("ForearmR", "ArmR", (.327, 1.322, 0))

    for side, shoulder, lower in ((-1, "ArmL", "ArmL"), (1, "ArmR", "ForearmR")):
        x = side*.126
        leg = "LegL" if side < 0 else "LegR"
        guard.bone(leg, "Body", (x, 1.045, 0))
        armor(guard, leg, [(.12, x, .008, .080, .085, .65), (.56, x, .015, .087, .086, .7),
                              (1.055, x*.98, .012, .101, .114, .7)], (BLACK, NAVY, DARK))
        armor(guard, leg, [(.012, x, -.060, .085, .153, .45), (.055, x, -.061, .090, .154, .55),
                              (.127, x, -.052, .082, .135, .6), (.172, x, .008, .075, .090, .65)],
              (BLACK, DARK, EDGE, BLACK))
        armor(guard, leg, [(.123, x, -.007, .074, .085, .75), (.182, x, -.008, .080, .095, .72),
                              (.496, x, .007, .093, .099, .65), (.536, x, -.008, .073, .088, .67)],
              (DARK, STEEL, EDGE, DARK))
        diamond(guard, leg, x, .443, -.108, .049, .111, LIGHT)
        guard.shell(leg, (x, .550, -.077), (.090, .102, .059), EDGE, 6)
        diamond(guard, leg, x, .562, -.134, .067, .071, STEEL)
        armor(guard, leg, [(.611, x, .005, .066, .081, .72), (.653, x, .009, .090, .096, .72),
                              (.905, x, .011, .103, .119, .72), (.977, x, .011, .086, .100, .72)],
              (DARK, EDGE, DARK, NAVY))
        plate(guard, leg, [(x-.088,.962,-.124),(x+.081,.962,-.124),
                             (x+.070,.753,-.104),(x,.692,-.113),(x-.076,.749,-.106)], STEEL)
        plate(guard, leg, [(side*.171,.989,-.153),(side*.010,.994,-.155),
                             (side*.029,.780,-.128),(side*.112,.730,-.134),(side*.179,.805,-.124)], BLUE)

        a = side*.327
        armor(guard, shoulder, [(1.275,a,0,.060,.068,.72),(1.354,a,0,.065,.075,.65),
                                (1.561,a,0,.084,.089,.65),(1.637,a,0,.075,.080,.68)],
              (BLACK, DARK, EDGE))
        for i, (y, w, d) in enumerate(((1.474,.111,.115), (1.513,.130,.125), (1.567,.136,.133))):
            armor(guard, shoulder, [(y, a+side*.024, .003, w*.91,d*.88,.68),
                                    (y+.035, a+side*.023,.006,w,d,.65),
                                    (y+.091, a+side*.011,.005,w*.74,d*.83,.65)],
                  (DARK, (EDGE, STEEL, LIGHT)[i], EDGE, GOLD if i==2 else DARK))
        diamond(guard, shoulder, a+side*.016, 1.580, -.123, .057, .042, GILT)
        armor(guard, lower, [(1.051,a,-.002,.050,.062,.60),(1.091,a,0,.075,.071,.65),
                            (1.236,a,0,.076,.084,.73),(1.306,a,0,.061,.068,.71)],
              (EDGE, STEEL, EDGE, DARK))
        armor(guard, lower, [(1.067,a,0,.065,.071,.60),(1.096,a,0,.071,.075,.65)], (SHADOW, GOLD))
        armor(guard, lower, [(.953,a,-.008,.042,.053,.60),(.975,a,-.008,.056,.062,.60),
                            (1.032,a,-.004,.058,.063,.60),(1.070,a,0,.048,.055,.60)],
              (BLACK, DARK, EDGE, DARK))
        diamond(guard, lower, a, 1.213, -.088, .039, .084, LIGHT)

    armor(guard, "Body", [(.930,0,0,.172,.105,.7),(1.071,0,0,.186,.125,.7)], (BLACK,NAVY,DARK))
    armor(guard, "Torso", [(1.021,0,0,.185,.126,.66),(1.111,0,0,.195,.147,.65),
                          (1.352,0,-.011,.236,.165,.66),(1.554,0,.003,.282,.158,.69),
                          (1.646,0,.021,.234,.133,.75),(1.721,0,.007,.095,.090,.70)],
          (NAVY, STEEL, EDGE, DARK, EDGE))
    for y, w, d in [(1.061, .192, .137), (1.170, .209, .151), (1.233, .222, .168)]:
        armor(guard, "Torso", [(y,0,-.002,w*.96,d*.96,.80),(y+.037,0,0,w,d,.75)],
              (DARK, GOLD if y<1.1 else EDGE, DARK, EDGE))
    diamond(guard, "Torso", 0, 1.085, -.151, .052, .046, GILT)
    diamond(guard, "Torso", 0, 1.085, -.167, .026, .023, AZURE)
    for side in (-1, 1):
        outline = [(0,1.589,-.177), (side*.160,1.607,-.161), (side*.248,1.514,-.133),
                   (side*.186,1.348,-.169),(0,1.289,-.207)]
        plate(guard, "Torso", outline, EDGE, .03)
        plate(guard, "Torso", [(x*.93,1.455+(y-1.455)*.92,z-.009) for x,y,z in outline], LIGHT)
        plate(guard, "Torso", [(side*.170,1.570,-.181),(side*.235,1.516,-.145),
                             (side*.178,1.394,-.184),(side*.102,1.365,-.206)], STEEL)
        diamond(guard, "Torso", side*.202, 1.617, -.139, .038, .034, GILT)
    plate(guard, "Torso", [(0,1.606,-.195),(.113,1.545,-.209),(.103,1.417,-.215), (0,1.344,-.223),
                         (-.103,1.417,-.215),(-.113,1.545,-.209)], GOLD)
    plate(guard, "Torso", [(0,1.586,-.216),(.098,1.536,-.228),(.088,1.430,-.235), (0,1.370,-.242),
                         (-.088,1.430,-.235),(-.098,1.536,-.228)], BLUE)
    if not castle_guard:
        crest(guard, "Torso", 0, 1.474, -.246, .082)

    armor(guard, "Head", [(1.709,0,.001,.060,.062,.65),(1.797,0,-.006,.067,.069,.70)], (DARK,NAVY,EDGE))
    armor(guard, "Head", [(1.764,0,-.032,.061,.066,.80),(1.800,0,-.033,.095,.088,.80),
                         (1.869,0,-.034,.115,.098,.80),(1.966,0,-.017,.117,.102,.74),
                         (2.022,0,-.008,.083,.076,.70)], (SKIN,SKIN_LIGHT,SKIN,HAIR))
    armor(guard, "Head", [(1.931,0,.003,.124,.128,.75),(1.985,0,.008,.143,.139,.83),
                         (2.055,0,.010,.124,.125,.79),(2.111,0,.015,.071,.085,.78)],
          (DARK, STEEL, EDGE, DARK, LIGHT))
    armor(guard, "Head", [(1.947,0,.004,.133,.137,.79),(1.962,0,.003,.142,.141,.80)], (GOLD,GILT,EDGE))
    for side in (-1, 1):
        plate(guard, "Head", [(side*.073,1.948,-.135),(side*.127,1.955,-.121),
                             (side*.132,1.852,-.076),(side*.085,1.792,-.089),
                             (side*.073,1.838,-.128)], STEEL, .022)
        plate(guard, "Head", [(side*.071,1.959,-.144),(side*.137,1.971,-.125),
                             (side*.136,1.947,-.133),(side*.076,1.928,-.146)], LIGHT)
        plate(guard, "Head", [(side*.020,1.911,-.138),(side*.074,1.914,-.136),
                             (side*.071,1.893,-.137),(side*.022,1.895,-.139)], HAIR)
        plate(guard, "Head", [(side*.024,1.904,-.142),(side*.064,1.905,-.140),
                             (side*.062,1.895,-.142),(side*.025,1.896,-.143)], WHITE)
        diamond(guard, "Head", side*.043, 1.900, -.146, .010, .008, DARK)
        plate(guard, "Head", [(side*.027,1.829,-.128),(side*.088,1.848,-.127),
                             (side*.073,1.804,-.110),(side*.029,1.806,-.117)], HAIR)
    diamond(guard, "Head", 0, 1.875, -.147, .017, .031, SKIN_LIGHT)
    plate(guard, "Head", [(-.028,1.833,-.133),(.028,1.833,-.133),
                         (.022,1.824,-.133),(-.022,1.824,-.133)], HAIR)
    diamond(guard, "Head", 0, 1.986, -.146, .047, .072, GILT)
    guard.limb("Head", [(0,2.089,-.048),(0,2.169,-.034),(0,2.235,.032),
                       (0,2.202,.136),(0,2.132,.222),(0,2.068,.255)],
              [.029,.058,.065,.069,.051,0], BLUE, 7)
    guard.limb("Head", [(0,2.137,-.043),(0,2.211,-.021),(0,2.252,.040),(0,2.220,.142),(0,2.154,.202)],
              [.018,.024,.025,.026,0], AZURE, 6)

    # Five pleats form a closed, two-sided cape. The last ring leaves boot clearance.
    xs = [-1, -.68, -.33, 0, .33, .68, 1]
    rows = [(1.633,.200,.120),(1.439,.261,.217),(1.044,.288,.288),(.525,.302,.319),(.344,.312,.350)]
    for i in range(len(xs)-1):
        for row in range(len(rows)-1):
            def vertex(column, level, lining):
                y, w, z = rows[level]
                y += .083 * abs(xs[column]) ** 3 * level / 4
                return (xs[column]*w, y, z+.023*(column % 2) - (.016 if lining else 0))
            vertices = [vertex(c,r,lining) for lining in (False,True)
                        for c,r in ((i,row),(i+1,row),(i+1,row+1),(i,row+1))]
            color = GOLD if row == 3 and i in (0,5) else (BLUE if i%2==0 else AZURE)
            guard.mesh("Cape", vertices, [(3,2,1,0)], color)
            guard.mesh("Cape", vertices, [(4,5,6,7)], LINING)
            if i == 0:
                guard.mesh("Cape", vertices, [(0,4,7,3)], GOLD)
            if i == len(xs)-2:
                guard.mesh("Cape", vertices, [(2,6,5,1)], GOLD)
            if row == 0:
                guard.mesh("Cape", vertices, [(1,5,4,0)], NAVY)
            if row == len(rows)-2:
                guard.mesh("Cape", vertices, [(3,7,6,2)], GILT)
    if not castle_guard:
        diamond(guard, "Cape", 0, .971, .328, .130, .242, GOLD)
        diamond(guard, "Cape", 0, .969, .339, .100, .190, NAVY)
        diamond(guard, "Cape", 0, .968, .351, .052, .104, GILT)
    return guard


def preview(output, name="RoyalGuard"):
    import bpy
    import math
    from mathutils import Euler, Matrix, Vector

    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    output.mkdir(parents=True, exist_ok=True)
    model = ET.parse(geometry.ASSETS / f"Models/{name}.dae").getroot()
    ns = geometry.NS
    meshes = {g.get("id"): g.find(ns+"mesh") for g in model.find(ns+"library_geometries")}
    visual = model.find(f"{ns}library_visual_scenes/{ns}visual_scene/{ns}node")
    atlas = bpy.data.images.load(str(geometry.ASSETS / f"Textures/{name}.png"))
    atlas.pack()
    material = bpy.data.materials.new("MAT-Silver armor and blue silk")
    material.use_nodes = True
    surface = material.node_tree.nodes.get("Principled BSDF")
    surface.inputs["Roughness"].default_value = .47
    image = material.node_tree.nodes.new("ShaderNodeTexImage")
    image.image = atlas
    image.interpolation = "Closest"
    material.node_tree.links.new(image.outputs["Color"], surface.inputs["Base Color"])

    def load(node, parent, center, pose, parts=None):
        name = node.get("name")
        vertices, _, uv = [list(map(float, part.findtext(ns+"float_array").split()))
                           for part in meshes[node.find(ns+"instance_geometry").get("url")[1:]].findall(ns+"source")]
        vertices = [geometry.blender(vertices[i:i+3]) for i in range(0,len(vertices),3)]
        mesh = bpy.data.meshes.new(name)
        mesh.from_pydata(vertices, [], [tuple(range(i,i+3)) for i in range(0,len(vertices),3)])
        layer = mesh.uv_layers.new(name="Atlas")
        for loop in mesh.loops:
            u,v = uv[2*loop.vertex_index:2*loop.vertex_index+2]
            layer.data[loop.index].uv = (u,1-v)
        mesh.materials.append(material)
        obj = bpy.data.objects.new("GEO-"+name, mesh)
        scene.collection.objects.link(obj)
        obj.parent = parent
        t = list(map(float,node.findtext(ns+"matrix").split()))
        obj.location = geometry.blender((t[3]+center,t[7],t[11]))
        obj.rotation_euler = pose.get(name, Euler((0,0,0)))
        if name.startswith("String") and name in pose:
            obj.scale.z = (1 + (.28/.53)**2)**.5
        if parts is not None:
            parts[name] = obj
        for child in node.findall(ns+"node"):
            load(child, obj, 0, pose, parts)

    load(visual, None, -1.40, {})
    bow = {
        "Torso": Euler((-.61,0,0)), "Head": Euler((-.14,0,0)),
        "ArmL": Euler((-.18,0,0)), "ArmR": Euler((.96,0,0)),
        "ForearmR": (Matrix.Rotation(-1.56, 3, "X") @ Matrix.Rotation(1.98, 3, "Y")).to_euler(),
        "Cape": Euler((.48,0,0)),
    }
    thrust = {
        "Torso": Euler((-.17,.23,0)), "ArmL": Euler((.36,0,0)),
        "ArmR": Euler((.82,0,0)), "ForearmR": Euler((-.30,0,0)),
        "Spear": Euler((-1.86,0,0)),
    }
    aim_pose = {
        "ArmL": (Matrix.Rotation(1.31, 3, "X") @ Matrix.Rotation(-.62, 3, "Y")).to_euler(),
        "ArmR": Matrix.Rotation(2.2636, 3, Vector((.5147025,.8573688,0))).to_euler(),
        "ForearmR": Matrix.Rotation(1.6631, 3, Vector((-.5487389,-.8359938,0))).to_euler(),
        "Bow": (Matrix.Rotation(.62, 3, "Y") @ Matrix.Rotation(-1.31, 3, "X")).to_euler(),
        "StringUpper": Euler((-.486,0,0)), "StringLower": Euler((.486,0,0)),
    }
    action_pose = bow if name == "RoyalGuard" else aim_pose if name == "RoyalArcher" else thrust
    aiming_parts = {}
    load(visual, None, 0, action_pose, aiming_parts)
    if name == "RoyalArcher":
        bpy.context.view_layer.update()
        upper = aiming_parts["StringUpper"].matrix_world @ Vector((0,0,-.53))
        lower = aiming_parts["StringLower"].matrix_world @ Vector((0,0,.53))
        glove = aiming_parts["ForearmR"].matrix_world @ Vector((-.001,.008,-.305))
        if (upper - lower).length > .003 or (glove - upper).length > .04:
            raise ValueError(f"Bow draw alignment failed: string {(upper-lower).length:.4f}, glove {(glove-upper).length:.4f}")
        print(f"Bow draw: string join {(upper-lower).length:.4f}, glove to nock {(glove-upper).length:.4f}")
    walking = {
        "LegL": Euler((.38,0,0)), "LegR": Euler((-.38,0,0)),
        "ArmL": Euler((-.25,0,0)), "ArmR": Euler((.25,0,0)), "Cape": Euler((-.20,0,0)),
    }
    if name == "RoyalArcher":
        walking["Body"] = Euler((0,0,math.pi))
    load(visual, None, 1.44, walking)
    for area in bpy.context.screen.areas:
        if area.type == "VIEW_3D":
            area.spaces.active.shading.type = "MATERIAL"

    floor_material = bpy.data.materials.new("MAT-Blue slate")
    floor_material.diffuse_color = (.058,.081,.123,1)
    bpy.ops.mesh.primitive_plane_add(size=200)
    bpy.context.object.name = "GEO-Studio floor"
    bpy.context.object.data.materials.append(floor_material)

    scene.world = bpy.data.worlds.new("Studio")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes["Background"]
    bg.inputs["Color"].default_value = (.29,.38,.57,1)
    bg.inputs["Strength"].default_value = .34
    target = Vector((0,.04,1.43 if name == "CastleGuard" else 1.14))
    def aim(obj, focal_point):
        obj.rotation_euler = (focal_point-obj.location).to_track_quat("-Z","Y").to_euler()

    for light_name, at, power, size, color in (
        ("Key", (2.0,4.2,5.4), 510, 4.0, (1,.89,.75)),
        ("Fill", (-3.0,3.0,2.2), 245, 3.5, (.61,.79,1)),
        ("Rim", (-.3,-3.2,4.3), 640, 2.5, (.54,.73,1)),
    ):
        lamp = bpy.data.lights.new("LGT-"+light_name, "AREA")
        lamp.energy, lamp.size, lamp.color = power, size, color
        obj = bpy.data.objects.new(lamp.name,lamp)
        obj.location = at
        scene.collection.objects.link(obj)
        aim(obj,target)

    camera = bpy.data.cameras.new("CAM-RoyalGuard")
    obj = bpy.data.objects.new(camera.name,camera)
    scene.collection.objects.link(obj)
    obj.location = (2.08,7.2,2.69)
    aim(obj,target)
    camera.type = "ORTHO"
    camera.ortho_scale = 5.35 if name == "CastleGuard" else 4.85
    scene.camera = obj
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 16
    scene.cycles.use_denoising = True
    scene.render.resolution_x,scene.render.resolution_y = 1440,940
    scene.render.resolution_percentage = 100
    scene.view_settings.view_transform = "AgX"
    stem = {"RoyalGuard": "royal-guard", "CastleGuard": "castle-guard", "RoyalArcher": "royal-archer"}[name]
    scene.render.filepath = str(output/f"{stem}.png")
    bpy.ops.wm.save_as_mainfile(filepath=str(output/f"{stem}.blend"))
    bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    if "--preview" in sys.argv:
        preview(Path(sys.argv[sys.argv.index("--preview")+1]).resolve())
    else:
        geometry.make_atlas(geometry.ASSETS / "Textures/RoyalGuard.png", PALETTE)
    geometry.export(build())
