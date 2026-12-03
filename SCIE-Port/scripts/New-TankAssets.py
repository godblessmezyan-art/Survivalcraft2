"""Generate the original T34Tank game mesh and its pixel atlas, in SCNET Y-up units."""
import argparse
import math
import random
import xml.etree.ElementTree as ET
from pathlib import Path

from PIL import Image, ImageDraw

# All rigid details are batched by their existing animated parent.
PIVOTS = {"TankHull": (0, 0, 0), "TankTurret": (0, 1.242, 0), "TankGun": (0, .324, -.7425)}
TILE = 32
PAINT, TRIM, STEEL, RUBBER, TREAD, WHEEL, GRILLE, STOWAGE, LAMP, BORE, STRIPE, SEAT = range(12)
PALETTE = [(90, 105, 66), (114, 125, 86), (73, 79, 70), (39, 43, 39),
           (71, 71, 59), (97, 111, 76), (50, 58, 48), (119, 113, 79),
           (217, 192, 121), (30, 34, 31), (97, 110, 71), (84, 68, 51)]


def make_atlas(path):
    atlas = Image.new("RGB", (128, 128), PALETTE[BORE])
    rng = random.Random(3401)
    for index, color in enumerate(PALETTE):
        tile = Image.new("RGB", (TILE, TILE), color)
        pen = ImageDraw.Draw(tile)
        for _ in range(65):
            x, y = rng.randrange(TILE), rng.randrange(TILE)
            value = rng.choice([-6, -3, 3, 5])
            pen.line((x, y, x + rng.randrange(1, 4), y), tuple(c + value for c in color))
        if index == WHEEL:
            for radius, rim in [(14, (56, 65, 50)), (12, (127, 135, 94)), (8, (77, 89, 61))]:
                pen.ellipse((15.5-radius, 15.5-radius, 15.5+radius, 15.5+radius), outline=rim)
            for n in range(6):
                angle = math.tau * n / 6
                x, y = 15 + 10*math.cos(angle), 15 + 10*math.sin(angle)
                pen.rectangle((x, y, x+1, y+1), fill=(146, 148, 113))
        if index == TREAD:
            for y in (6, 16, 26):
                pen.line([(2,y+2),(15,y-2),(29,y+2)], fill=(51, 53, 46), width=2)
        if index == GRILLE:
            for y in range(4,29,4):
                pen.line((3,y,28,y),fill=(26,33,29),width=2)
                pen.line((3,y+2,28,y+2),fill=(108,115,90))
        if index == STOWAGE:
            for x in (6,24):
                pen.rectangle((x,0,x+2,31),fill=(71,66,51))
                pen.line((x,0,x,31),fill=(146,137,101))
        if index == STRIPE:
            for x in (5, 13):
                pen.polygon([(x+4,6),(x+8,6),(x,25),(x-3,25)],fill=(202,198,154))
        if index == LAMP:
            pen.ellipse((6,6,25,25),fill=(239,217,160))
            pen.line((10,12,18,9),fill=(250,239,196),width=2)
        atlas.paste(tile, (index % 4*TILE, index // 4*TILE))
    atlas.save(path)


def difference(a, b):
    return tuple(x-y for x,y in zip(a,b))


def normal(points):
    a = difference(points[1], points[0])
    b = difference(points[2], points[0])
    cross = (a[1]*b[2]-a[2]*b[1], a[2]*b[0]-a[0]*b[2], a[0]*b[1]-a[1]*b[0])
    length = math.hypot(*cross)
    return tuple(n / length for n in cross)


class Mesh:
    def __init__(self, name):
        self.name = name
        self.positions = {}
        self.normals = {}
        self.uvs = {}
        self.indices = []

    def face(self, points, tile, coords=None):
        if coords is None and len(points) > 4 and all(p[1] == points[0][1] for p in points):
            # Planar decks need a rectangular projection to keep vent slots and
            # cargo straps straight across chamfered corners.
            xs = [p[0] for p in points]
            zs = [p[2] for p in points]
            coords = [((x-min(xs))/(max(xs)-min(xs)), (z-min(zs))/(max(zs)-min(zs))) for x,_,z in points]
        if coords is None:
            if len(points) == 4:
                coords = [(0,0),(0,1),(1,1),(1,0)]
            else:
                coords = [(.5+.5*math.cos(i*math.tau/len(points)), .5+.5*math.sin(i*math.tau/len(points))) for i in range(len(points))]
        indices = []
        for p, (s,t) in zip(points, coords):
            # One texel of padding per tile also keeps linear sampling off neighbours.
            uv = ((tile%4*TILE+1.5+29*s)/128, 1-(tile//4*TILE+1.5+29*t)/128)
            indices.append((self.positions.setdefault(p, len(self.positions)), self.uvs.setdefault(uv,len(self.uvs))))
        for i in range(1,len(points)-1):
            corners = (0,i,i+1)
            n = normal([points[c] for c in corners])
            ni = self.normals.setdefault(tuple(round(x,6) for x in n),len(self.normals))
            for c in corners:
                pi, ui = indices[c]
                self.indices.extend((pi,ni,ui))

    def skin(self, a, b, material):
        for i in range(len(a)):
            j = (i+1)%len(a)
            self.face([a[i], b[i], b[j], a[j]], material(i) if callable(material) else material)

    def loft(self, rings, materials, first=None, last=None):
        if first is not None:
            self.face(rings[0], first)
        for i, material in enumerate(materials):
            self.skin(rings[i], rings[i+1], material)
        if last is not None:
            self.face(rings[-1][::-1], last)

    def write(self, library):
        mesh = ET.SubElement(ET.SubElement(library,"geometry",id=self.name+"-mesh",name=self.name),"mesh")
        for suffix, data, params in [("positions",self.positions,"XYZ"),("normals",self.normals,"XYZ"),("uv",self.uvs,"ST")]:
            source_id = self.name+"-"+suffix
            source = ET.SubElement(mesh,"source",id=source_id)
            array = ET.SubElement(source,"float_array",id=source_id+"-array",count=str(len(data)*len(params)))
            array.text = " ".join(format_number(v) for point in data for v in point)
            accessor = ET.SubElement(ET.SubElement(source,"technique_common"),"accessor",source="#"+source_id+"-array",count=str(len(data)),stride=str(len(params)))
            for p in params:
                ET.SubElement(accessor,"param",name=p,type="float")
        vertices = ET.SubElement(mesh,"vertices",id=self.name+"-vertices")
        ET.SubElement(vertices,"input",semantic="POSITION",source="#"+self.name+"-positions")
        triangles = ET.SubElement(mesh,"triangles",count=str(len(self.indices)//9))
        for offset, (semantic, suffix) in enumerate([("VERTEX","vertices"),("NORMAL","normals"),("TEXCOORD","uv")]):
            ET.SubElement(triangles,"input",semantic=semantic,source="#"+self.name+"-"+suffix,offset=str(offset),**({"set":"0"} if offset==2 else {}))
        ET.SubElement(triangles,"p").text = " ".join(map(str,self.indices))


def format_number(x):
    return f"{x:.6f}".rstrip("0").rstrip(".") if abs(x) > .0000005 else "0"


def deck(y, width, front, rear, cut, cx=0):
    return [(cx+x,y,z) for x,z in [(width,front+cut),(width,rear-cut),(width-cut,rear),(-width+cut,rear),
                                     (-width,rear-cut),(-width,front+cut),(-width+cut,front),(width-cut,front)]]


def circle(axis, center, radius, n):
    ring = []
    for i in range(n):
        a, b = radius*math.cos(math.tau*i/n), radius*math.sin(math.tau*i/n)
        offset = {"x":(0,b,a), "y":(a,0,b), "-z":(a,b,0)}[axis]
        ring.append(tuple(c+d for c,d in zip(center,offset)))
    return ring


def cylinder(mesh, axis, start, end, radius, side, cap, n=12):
    mesh.loft([circle(axis,p,radius,n) for p in (start,end)], [side],side,cap)


def make_track(mesh, cx):
    # The entire belt is hollow. Both the return run and the inner wall have faces.
    profile = [(1.68+.38*math.cos(a),.49+.46*math.sin(a)) for a in [(-3+i)*math.pi/6 for i in range(7)]]
    profile += [(-1.68+.38*math.cos(a),.49+.46*math.sin(a)) for a in [(3+i)*math.pi/6 for i in range(7)]]
    outer = profile
    inner = [(z*.96,.49+(y-.49)*.71) for z,y in profile]
    left, right = cx-.22, cx+.22
    def loop(x, outline):
        return [(x,y,z) for z,y in outline]
    mesh.loft([loop(left,outer),loop(right,outer),loop(right,inner),loop(left,inner),loop(left,outer)],
              [TREAD,STEEL,RUBBER,STEEL])
    for i,(za,ya) in enumerate(outer):
        zb,yb = outer[(i+1)%len(outer)]
        dz,dy = zb-za,yb-ya
        length = math.hypot(dz,dy)
        count = max(1,round(length/.26))
        for j in range(count):
            t = (j+.5)/count
            z, y = za+t*dz, ya+t*dy
            # Raised transverse shoes follow the bevel at both ends.
            tz,ty = dz/length*.043,dy/length*.043
            nz,ny = dy/length*.028,-dz/length*.028
            edge = [(z-tz,y-ty),(z-tz+nz,y-ty+ny),(z+tz+nz,y+ty+ny),(z+tz,y+ty)]
            mesh.loft([loop(left-.008,edge),loop(right+.008,edge)], [STEEL],STEEL,STEEL)
    for z in (-1.62,-.81,0,.81,1.62):
        base = (left+.012,.49,z)
        top = (right-.012,.49,z)
        cylinder(mesh,"x",base,top,.373,RUBBER,RUBBER)
        sign = 1 if cx>0 else -1
        at_face = right-.013 if sign==1 else left+.013
        rim = sorted([at_face,at_face+sign*.039])
        mesh.loft([circle("x",(x,.49,z),.304,12) for x in rim],[TRIM],WHEEL,WHEEL)
        hub = sorted([at_face+sign*.035,at_face+sign*.066])
        mesh.loft([circle("x",(x,.49,z),.09,8) for x in hub],[STEEL],TRIM,TRIM)


def make_hull():
    hull = Mesh("TankHull")
    for sign in (-1,1):
        make_track(hull,sign*1.38)
    hull.loft([deck(.28,.96,-1.70,1.72,.22),deck(.74,1.25,-2.30,2.20,.22),
               deck(.91,1.37,-2.41,2.30,.24),deck(1.27,1.04,-1.64,1.81,.23)],
              [STEEL,PAINT,PAINT],STEEL,PAINT)
    for sign in (-1,1):
        x = sign*1.39
        hull.loft([deck(.974,.30,-2.13,2.14,.14,x),deck(1.04,.29,-2.09,2.10,.13,x)],
                  [TRIM],STEEL,PAINT)
        # Lidded bins are visible outside the turret's swept volume.
        hull.loft([deck(1.035,.22,.21,1.37,.045,x),deck(1.215,.20,.24,1.34,.045,x)],
                  [PAINT],None,STOWAGE)
        lx = sign*.98
        cylinder(hull,"-z",(lx,1.08,-1.98),(lx,1.08,-2.13),.115,STEEL,LAMP,8)
        # Rear deck louvers retain their front-to-back orientation.
        hull.loft([deck(1.268,.36,1.04,1.70,.045,sign*.54),deck(1.30,.34,1.06,1.68,.04,sign*.54)],
                  [STEEL],None,GRILLE)

    # The driver's inspection flap and visor sit parallel to the sloping glacis.
    # Tilt the complete panels together so their edges stay above the hull.
    def glacis_ring(elevation, width, front, rear, cut):
        return [(x, .91 + (z + 2.41) * (.36 / .77) + elevation, z)
                for x,_,z in deck(0,width,front,rear,cut,-.38)]
    hull.loft([glacis_ring(.006,.35,-2.22,-1.68,.07),
               glacis_ring(.030,.32,-2.19,-1.71,.06)], [STEEL],None,PAINT)
    hull.loft([glacis_ring(.030,.23,-1.93,-1.79,.025),
               glacis_ring(.095,.20,-1.90,-1.81,.02)],
              [lambda side: BORE if side == 6 else TRIM],None,TRIM)
    return hull


def make_turret():
    turret = Mesh("TankTurret")
    cylinder(turret,"y",(0,.018,0),(0,.10,0),.77,STEEL,PAINT,12)
    low = deck(.07,.88,-.76,.92,.28)
    widest = deck(.24,1.02,-.81,1.00,.34)
    roof = deck(.665,.76,-.65,.84,.22)
    # The hatch is an open well centered near the rider. Match the eight corners
    # to the roof ring so the surrounding deck has no triangulated cap over it.
    hatch = [(x*.67,.69,z*.63+.09) for x,_,z in roof]
    lip = [(x*.88,.69,(z-.16)*.88+.16) for x,_,z in hatch]
    well = [(x*.9,.21,(z-.16)*.9+.16) for x,_,z in lip]
    turret.loft([low,widest,roof,hatch,lip,well],
                [PAINT,lambda i: STRIPE if i in (0,4) else PAINT,TRIM,STEEL,BORE],PAINT,SEAT)
    return turret


def make_gun():
    gun = Mesh("TankGun")
    sections = [(.14,.25),(-.19,.28),(-.30,.19),(-.42,.14),(-1.84,.094),
                (-1.88,.124),(-2.11,.122),(-2.133,.106),(-2.133,.072),(-2.02,.072)]
    rings = [circle("-z",(0,0,z),r,12) for z,r in sections]
    gun.loft(rings,[PAINT,PAINT,STEEL,PAINT,STEEL,TRIM,STEEL,STEEL,BORE],STEEL,BORE)
    return gun


def write_model(path):
    root = ET.Element("COLLADA",xmlns="http://www.collada.org/2005/11/COLLADASchema",version="1.4.1")
    asset = ET.SubElement(root,"asset")
    ET.SubElement(asset,"unit",name="meter",meter="1")
    ET.SubElement(asset,"up_axis").text = "Y_UP"
    library = ET.SubElement(root,"library_geometries")
    scene = ET.SubElement(ET.SubElement(root,"library_visual_scenes"),"visual_scene",id="Scene",name="Scene")
    for mesh in (make_hull(),make_turret(),make_gun()):
        mesh.write(library)
        scene = ET.SubElement(scene,"node",id=mesh.name,name=mesh.name,type="NODE")
        if mesh.name=="TankHull":
            ET.SubElement(scene,"matrix",sid="transform").text = "1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1"
        else:
            ET.SubElement(scene,"translate").text = " ".join(format_number(v) for v in PIVOTS[mesh.name])
        ET.SubElement(scene,"instance_geometry",url="#"+mesh.name+"-mesh",name=mesh.name)
    ET.SubElement(ET.SubElement(root,"scene"),"instance_visual_scene",url="#Scene")
    ET.indent(root,space="  ")
    path.write_bytes(ET.tostring(root, encoding="utf-8", xml_declaration=True))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("project_root",type=Path)
    assets = parser.parse_args().project_root/"src/SCIEPort/Assets"
    write_model(assets/"Models/T34Tank.dae")
    make_atlas(assets/"Textures/T34Tank.png")
