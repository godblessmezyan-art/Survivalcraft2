"""Original SCNET sky creatures and tiles. Rebuild with Python 3 and Pillow."""
import importlib.util
import math
import random
import uuid
import xml.etree.ElementTree as ET
from pathlib import Path
from PIL import Image, ImageDraw

spec = importlib.util.spec_from_file_location("geometry", Path(__file__).with_name("New-WildArthropodAssets.py"))
g = importlib.util.module_from_spec(spec)
spec.loader.exec_module(g)
palette = [(25,30,57),(46,62,98),(63,98,158),(120,158,208),(239,178,59),(255,232,137),
           (244,245,226),(40,103,117),(47,168,166),(106,218,207),(199,253,239),(96,68,148),
           (169,123,210),(228,186,250),(82,75,94),(12,19,36)]


def atlas():
    img = Image.new("RGBA", (512,512))
    rng = random.Random(835)
    for i in range(8):
        tile = Image.new("RGBA",(32,32))
        pen = ImageDraw.Draw(tile)
        if i < 5:
            for x in range(0,32,2):
                edge = rng.randint(6,10)
                for y in range(0,32,2):
                    if i == 0 or (i == 1 and y < edge):
                        rgb = (99,191,158) if y < edge-2 or i == 0 else (199,236,213)
                    elif i < 3:
                        rgb = (144,111,96)
                    else:
                        rgb = [(130,151,175),(166,184,196),(150,166,181),(104,133,158)][int((y+2*math.sin(x*math.pi/16))%16//4)]
                    n = rng.randint(-13,13)
                    pen.rectangle((x,y,x+1,y+1),tuple(c+n for c in rgb))
        if i == 0:
            for j in range(17):
                x,y=rng.randrange(31),rng.randrange(31)
                pen.line((x-1,y,x,y+1,x+1,y-1),"#cbebce" if j%2 else "#459d89")
        if i == 4:
            for x,y,h in [(6,10,5),(17,19,8),(26,7,4),(25,24,5),(5,27,3)]:
                pen.polygon([(x-h//2,y),(x+1,y-h),(x+h//2,y),(x-1,y+h)],"#525092")
                pen.polygon([(x-h//2+1,y),(x+1,y-h+1),(x,y+h-2)],"#70edfa")
                pen.line((x+1,y-h+2,x+2,y),"#ecfff5")
        if i == 5:
            for x,y in [(7,13),(22,10),(14,5)]:
                pen.line([(16,31),(x-3,y+5),(x-1,y),(x+1,y)],"#307777",2)
                pen.polygon([(x-1,y),(x+2,y),(x+5,y+6),(x-3,y+6)],"#6095d8")
                pen.rectangle((x,y+1,x+2,y+5),"#9de7fc")
                pen.line((x-3,y+6,x+5,y+6),"#e4fff7",2)
                pen.rectangle((x,y+7,x+1,y+8),"#ffda81")
            pen.polygon([(16,31),(4,26),(3,22),(10,24)],"#74bc88")
        if i == 6:
            for s,h in [(-1,17),(1,19),(-1,25),(1,29)]:
                for j in range(1,h):
                    x,y=16+s*int(j*(.2 if h>20 else .64)),31-j
                    if j%3 == 0:
                        pen.line((x,y,x+5*s,y-4),"#7bd5af",2)
                        pen.line((x,y,x-3*s,y-4),"#488f88",2)
                    pen.point((x,y),"#ddf5b7")
        if i == 7:
            for x,y,w in [(19,14,10),(8,23,6),(25,26,5)]:
                pen.rectangle((x-1,y,x+1,31),"#b8c5fd")
                pen.polygon([(x-w,y),(x-w+3,y-5),(x,y-w),(x+w-2,y-4),(x+w,y)],"#8856c9")
                pen.line((x-w,y,x+w,y),"#75ece7",2)
                for dx in [-3,0,3]:
                    pen.rectangle((x+dx,y-3-abs(dx)//2,x+dx+1,y-2-abs(dx)//2),"#faf2fc")
        img.paste(tile,(32*i,0))
    img.save(g.ASSETS/"Textures/SkyIsland.png")
    g.make_atlas(g.ASSETS/"Textures/SkyFauna.png",palette)


def bird(hawk):
    b = g.Creature("ThunderHawk" if hawk else "Starfinch")
    base,mid,tip,light = (0,2,4,5) if hawk else (7,8,12,10)
    b.shell("Body",(0,.34,0),(.26,.25,.49),base)
    b.shell("Body",(0,.285,-.12),(.232,.215,.37),mid)
    b.shell("Body",(0,.52,-.38),(.21,.209,.23),6 if hawk else mid)
    b.limb("Body",[(0,.49,-.51),(0,.47,-.7),(0,.39,-.72)],[.10,.061,.012],4)
    for s,label in [(-1,"L"),(1,"R")]:
        b.shell("Body",(.176*s,.535,-.485),(.05,.054,.051),15,6)
        b.shell("Body",(.206*s,.55,-.51),(.023,.024,.023),light,6)
        b.limb("Body",[(.16*s,.594,-.54),(.19*s,.64,-.36),(.16*s,.75,-.14)],[.025,.052,.006],tip)
        b.limb("Body",[(.1*s,.19,0),(.11*s,.075,.1),(.13*s,.045,-.058)],[.042,.029,.016],4)
        wing,end="Wing"+label,"Tip"+label
        b.bone(wing,"Body",(.17*s,.41,-.14))
        b.bone(end,wing,(.87*s,.432,-.1))
        b.shell(wing,(.55*s,.42,-.03),(.46,.092,.345),mid)
        for j in range(5):
            x=.27+j*.14
            b.limb(wing,[(x*s,.42,.04),((x+.09)*s,.387,.36),((x+.16)*s,.35,.53-j*.038)],
                   [.095,.075,.009],base if j%2 else mid)
            b.shell(wing,(x*s,.491,-.12+j*.012),(.065,.021,.112),light if j==2 else tip,6)
        for j in range(6):
            z=-.238+j*.092
            b.limb(end,[(.79*s,.428,z),((1.34-.052*j)*s,.43,z+.092),
                        ((1.56-.069*j)*s,.48,z+.19)],[.091,.063,.008],tip if j in (1,4) else base)
        b.limb("Body",[(0,.34,.32),(.105*s,.37,.7),(.19*s,.43,1.03)],[.125,.092,.014],mid)
        b.shell("Body",(.153*s,.415,.91),(.059,.041,.145),light,6)
    if not hawk:
        for bone,(parent,pivot,parts) in b.bones.items():
            b.bones[bone]=(parent,pivot*.49, [([g.Vector(v)*.49 for v in verts],faces,c) for verts,faces,c in parts])
    g.export(b)


def beast():
    b=g.Creature("Prismback")
    b.shell("Body",(0,.44,0),(.48,.35,.69),1)
    b.bone("Head","Body",(0,.43,-.46))
    b.shell("Head",(0,.43,-.642),(.29,.23,.31),7)
    b.shell("Head",(0,.376,-.867),(.216,.119,.14),0)
    b.bone("Tail","Body",(0,.43,.49))
    b.limb("Tail",[(0,.43,.49),(0,.35,.85),(0,.28,1.04)],[.156,.115,.02],8)
    for s,label in [(-1,"L"),(1,"R")]:
        b.shell("Head",(.23*s,.49,-.80),(.046,.055,.051),5,6)
        b.limb("Head",[(.17*s,.55,-.63),(.259*s,.79,-.53)],[.082,.006],9,5)
        for j,z in enumerate([-.38,.37]):
            leg="Leg"+label+str(j+1)
            b.bone(leg,"Body",(.307*s,.42,z))
            b.limb(leg,[(.307*s,.42,z),(.37*s,.19,z),(.367*s,.064,z-.08)],[.143,.102,.086],7)
            b.shell(leg,(.367*s,.072,z-.08),(.125,.07,.162),1,6)
        for j in range(4):
            z=-.42+j*.274
            b.shell("Body",(.332*s,.53,z),(.175,.18,.197),8+j%2,6)
            b.limb("Body",[(.276*s,.6,z),(.421*s,.832,z+.107)],[.099,.008],12)
    for i in range(5):
        z=-.43+i*.218
        b.limb("Body",[(0,.55,z),(0,.807,z+.034),(0,1.15-.12*abs(i-2),z+.147)],
               [.169,.112,.004],9 if i%2 else 11)
    g.export(b)


def database():
    folder=ET.parse(g.ASSETS/"Database/LargeWildlife.xdb").find("Folder")
    root=ET.Element("SCIEPortSkyIsland")
    entities=ET.SubElement(root,"Folder",folder.attrib)
    for i,(name,cn,box,mass,hp,fly) in enumerate([
        ("Starfinch","星羽鸟",".32,.36,.56",2,6,5),
        ("Prismback","晶甲兽",".94,1.05,1.32",65,55,0),
        ("ThunderHawk","雷羽鹰",".65,.76,1.08",12,24,12)]):
        entity=ET.fromstring(ET.tostring(folder[0 if i==1 else 1]))
        entity.set("Name","SCIEPort"+name)
        for node in entity.iter():
            node.set("Guid",str(uuid.uuid5(uuid.NAMESPACE_URL,"SCIEPort/Sky/"+name+"/"+node.get("Guid"))))
        model=entity.find("*[@Name='LargeWildlifeModel']")
        model.set("Name","IslandModel")
        model.find("*[@Name='Class']").set("Value","SCIEPort.Features.Creatures.ComponentLargeWildlifeModel" if i==1 else "SCIEPort.Features.Scenery.ComponentIslandBirdModel")
        ai=entity.find("*[@Name='LargeWildlife']")
        ai.set("Name","IslandAnimal")
        ai.find("*[@Name='Class']").set("Value","SCIEPort.Features.Scenery.ComponentIslandAnimal")
        for key,val in dict(DisplayName=cn,BoxSize=box,Mass=mass,AttackResilience=hp,
                            FlySpeed=fly,ModelName="Models/"+name,TextureOverride="Textures/SkyFauna",
                            BoundingSphereRadius=2 if i else 1,CastsShadow="True",AutoDespawn="True").items():
            entity.find(".//Parameter[@Name='"+key+"']").set("Value",str(val))
        entities.append(entity)
    behaviors=ET.SubElement(root,"Folder",Name="BlockBehaviors",Guid="00c97f0f-731e-481c-9909-eae9cc5ee940")
    behavior=ET.SubElement(behaviors,"SubsystemTemplate",Name="SCIEPortIslandPlants",Guid="604e38db-1097-4aca-8edf-7e7d6b61118d",
                           InheritanceParent="fefb9590-4972-4893-b02a-76063611b745")
    ET.SubElement(behavior,"Parameter",Name="Class",Guid="46d92ff1-73cb-406a-8a77-f978eb6ac950",
                  Type="string",Value="SCIEPort.Features.Scenery.SubsystemIslandPlants")
    project=ET.SubElement(root,"ProjectTemplate",Name="Project",Guid="85023bf8-1c90-4dd1-9442-e6c13691d078")
    ET.SubElement(project,"MemberSubsystemTemplate",Name="SCIEPortIslandPlants",Guid="04ba8b81-15dc-412a-88fd-b681c1fa0e86",
                  InheritanceParent=behavior.get("Guid"))
    ET.indent(root)
    ET.ElementTree(root).write(g.ASSETS/"Database/SkyIsland.xdb",encoding="utf-8",xml_declaration=True)


if __name__ == "__main__":
    atlas()
    bird(True)
    bird(False)
    beast()
    database()
