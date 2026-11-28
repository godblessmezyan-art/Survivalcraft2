"""Generate the Azure Fairy Palace and disjoint Tiangong modules from one cell scene."""
import argparse
import hashlib
import json
from collections import Counter, deque
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATUM = (20, 0, -2)
ROOM_HEIGHTS = (3, 10, 17, 24)
DIRECTIONS = {(0, 1): 0, (1, 0): 1, (0, -1): 2, (-1, 0): 3}
HALL_LINKS = ((9, 13), (30, 34))
MODULES = {
    "01": "地基与建筑主体", "02": "知识之塔", "03": "蔷薇之塔", "04": "皇家共享殿堂",
    "05": "空中观景客厅", "06": "屋顶及尖塔", "07": "外立面艺术构件",
    "08": "知识之塔室内", "09": "蔷薇之塔室内", "10": "共享殿堂室内", "11": "艺术家具与灯光",
}
STONE, ROOF, GLASS, FINIAL, STAIR = ("Azure" + name + "Block" for name in
                                      ("Stonework", "Roof", "Glazing", "Finial", "Stair"))
SALON, LIGHT, PLANT, CABINET, BED, CANOPY = ("Azure" + name + "Block" for name in
                                           ("Salon", "Lighting", "Botanical", "Cabinetry", "Bed", "Canopy"))
MARBLE, WOOD = "MarbleBlock", "PlanksBlock"


class Palace:
    def __init__(self):
        self.cells = {}
        self.stair_routes = []
        self.room_entries = {}
        self.balcony_goals = set()
        self.balcony_doors = []

    def place(self, module, x, y, z, key, family=None, data=0):
        assert 0 <= x <= 40 and 0 <= y <= 44 and 0 <= z <= 40, (x, y, z, key)
        cell = {"key": key}
        if family:
            cell.update(f=family, d=data)
        self.cells[x, y, z] = (module, cell)

    def detail(self, module, x, y, z, key, variant, rotation=0, mirror=False):
        self.place(module, x, y, z, key, "detail", variant * 8 + rotation + 4 * mirror)

    def clear(self, x, y, z):
        self.cells.pop((x, y, z), None)

    def floor(self, module, points, y, key=MARBLE):
        for x, z in points:
            self.place(module, x, y, z, key)

    def window(self, module, x, y, z, dx, dz, floors=2, rotation=0, stained=False):
        # A quarter turn or reflection transforms both the window positions and its half-arch DATA.
        for side in range(2):
            a, c = x + side * dx, z + side * dz
            for dy in range(floors):
                variant = 7 if stained and dy == 1 else 6 if dy == 0 else 0
                self.detail(module, a, y + dy, c, GLASS, variant, rotation)
            self.detail(module, a, y + floors, c, GLASS, 2, rotation, bool(side))
            self.detail(module, a, y + floors + 1, c, GLASS, 1, rotation, bool(side))

    def steps(self, module, start, direction, count, width=1, variant=0):
        x, y, z = start
        dx, dz = direction
        rotation = DIRECTIONS[direction]
        for rise in range(1, count + 1):
            for lane in range(width):
                a, c = x + dx * rise + dz * lane, z + dz * rise - dx * lane
                self.detail(module, a, y + rise, c, STAIR, variant, rotation)
        self.stair_routes.append((start, direction, count, width, module))

    def portal(self, x, y, z, xs, zs, height):
        for i in range(xs):
            for j in range(zs):
                for h in range(height):
                    self.clear(x + i, y + h, z + j)


def rect(x1, x2, z1, z2):
    return [(x, z) for x in range(x1, x2 + 1) for z in range(z1, z2 + 1)]


def octagon(cx, cz, rx, rz, cut):
    return {(x, z) for x, z in rect(cx - rx, cx + rx, cz - rz, cz + rz)
            if abs(x - cx) + abs(z - cz) <= rx + rz - cut}


def outline(points):
    return {(x, z) for x, z in points
            if any((x + dx, z + dz) not in points for dx, dz in DIRECTIONS)}


def inward(x, z, cx, cz, rx, rz):
    if abs(x - cx) / max(1, rx) > abs(z - cz) / max(1, rz):
        return 3 if x > cx else 1
    return 2 if z > cz else 0


def boundary_faces(x, z, points):
    return [r for (dx, dz), r in DIRECTIONS.items() if (x-dx, z-dz) not in points]


def corner_facing(faces):
    for r in range(4):
        if r in faces and (r+1) % 4 in faces:
            return r
    return None


def hall_footprint():
    return set(rect(8,32,9,22) + rect(13,27,7,8) + rect(12,28,8,8))


def balcony(p, module, footprint, cx, fy, knowledge):
    # Two tiles deep toward the courtyard, with solid building walls taking
    # over the railing at each abutment. Keep an unoccupied walking lane.
    inward_x = -1 if knowledge else 1
    skirt = {(x+dx,z+dz) for x,z in footprint
             for dx in (0,inward_x,2*inward_x) for dz in range(-2,3)
             if 0 <= x+dx <= 40 and 22 <= z+dz <= 40}
    abutments = hall_footprint() if fy == 10 else set()
    if fy == 10:
        for left,right in HALL_LINKS:
            abutments.update(rect(left,right,22,25))
    elif fy == 17:
        abutments.update(rect(16,28,25,33))
    deck = skirt - footprint - abutments
    p.floor("07",deck,fy)
    for x,z in outline(skirt | abutments) & deck:
        faces = boundary_faces(x,z,skirt | abutments)
        turn = corner_facing(faces)
        variant = 12 if turn is not None else 5 if knowledge else 13
        r = turn if turn is not None else faces[0]
        p.detail("07",x,fy+1,z,STONE,variant,r)
        if not knowledge and variant == 13 and (x+z) % 4 == 0:
            p.detail("11",x,fy-1,z,PLANT,3,r)

    front_door, rear_door = (cx+2,cx+2) if knowledge else (cx-3,cx+3)
    for x,z,direction in ((front_door,24,2),(rear_door,38,0)):
        p.portal(x,fy+1,z,1,1,2)
        p.place(module,x,fy+1,z,"WoodenDoorBlock","door",direction)
        p.floor(module,[(x,z)],fy)
        facing = (direction+2) % 4
        for dx in (-1,1):
            p.detail("07",x+dx,fy+1,z,STONE,9,facing)
            p.detail("07",x+dx,fy+2,z,STONE,10,facing)
        p.detail("07",x,fy+3,z,STONE,11,facing)
        p.balcony_doors.append((x,fy+1,z))
        p.balcony_goals.add((x,fy,23 if z == 24 else 39))
    if fy != 17:
        p.balcony_goals.add((cx + (7 if knowledge else 9)*inward_x,fy,31))


def roof_course(p, current, above, y, curved=False, backed=()):
    # Close horizontal setbacks as well as the outside faces of each course.
    cells = (current - above) | outline(current) | outline(above) | set(backed)
    for x,z in sorted(cells):
        if (x,z) in above:
            p.detail("06",x,y,z,ROOF,8)
            continue
        faces = boundary_faces(x,z,current)
        r = corner_facing(faces)
        if r is not None and len(faces) == 2:
            p.detail("06",x,y,z,ROOF,10,r)
        elif len(faces) == 1:
            r = faces[0]
            rib = (x if r in (0,2) else z) % 3 == 1
            p.detail("06",x,y,z,ROOF,(12 if rib else 11) if curved else 9,r)
        else:
            p.detail("06",x,y,z,ROOF,8)


def carpet(p, module, x1, x2, y, z1, z2, center, border):
    for x, z in rect(x1, x2, z1, z2):
        p.place(module, x, y, z, "CarpetBlock", "carpet",
                border if x in (x1, x2) or z in (z1, z2) else center)


def foundations(p):
    hall = hall_footprint()
    towers = octagon(34, 31, 6, 7, 3) | octagon(8, 31, 8, 7, 4)
    portico = {(x, z) for x, z in rect(10, 30, 0, 7) if abs(x - 20) <= 7 + z // 2}
    apron = {(x, z) for x, z in rect(0, 40, 6, 40)
             if any((x + dx, z + dz) in hall | towers for dx, dz in ((0,0),(1,0),(-1,0),(0,1),(0,-1)))}
    p.floor("01", apron | portico, 0)
    p.floor("01", hall | towers | set(rect(11, 12, 22, 24)) | set(rect(31, 32, 22, 24)), 3)
    for y in (1, 2):
        p.floor("01", outline(hall | towers), y)
    for x, z in rect(16, 24, 4, 7):
        p.detail("01", x, 3, z, STAIR, 3)
    # Native doors require an opaque floor. Keep both thresholds in the foundation module.
    p.floor("01", [(19, 7), (20, 7)], 3)
    for x, z in ((13, 0), (27, 0)):
        p.detail("07", x, 1, z, STONE, 3)
        p.detail("11", x, 2, z, LIGHT, 7)
    p.steps("01", (13, 0, 0), (0, 1), 3, 3, 6)
    p.steps("01", (25, 0, 0), (0, 1), 3, 3, 6)
    for x in (*range(13,16), *range(25,28)):
        for z in range(2,5):
            for y in range(1,min(z,3)):
                p.place("01",x,y,z,MARBLE)
    p.floor("01", rect(13, 27, 4, 4), 3)
    p.floor("01", rect(13, 27, 5, 6), 3)
    for a in (12, 16, 24, 28):
        for rise in range(1,4):
            p.detail("01",a,rise,rise,STAIR,1)
            for y in range(1,rise):
                p.place("01",a,y,rise,MARBLE)
            p.detail("07",a,rise+1,rise,STAIR,2)
        p.floor("01",[(a,4)],3)
        p.detail("07",a,4,4,STAIR,5)
    for x in range(17,24):
        p.detail("07",x,4,4,STONE,5)
    for x in (15,18,22,25):
        for y in (1,2):
            p.detail("07",x,y,4,STONE,3 if y == 1 else 2)


def tower_stairs(p, module, cx, cz):
    # A five-cell square stairwell with alternating two-flight half turns.
    for floor_index, floor_y in enumerate(ROOM_HEIGHTS[:-1]):
        sense = 1 if floor_index % 2 == 0 else -1
        a = (cx - 2 * sense, cz - 2 * sense)
        b = (cx + 2 * sense, cz - 2 * sense)
        p.steps(module, (a[0], floor_y, a[1]), (sense, 0), 3, variant=1)
        p.detail(module, b[0], floor_y + 3, b[1], STAIR, 3)
        p.steps(module, (b[0], floor_y + 3, b[1]), (0, sense), 4, variant=1)
        for d in range(4):
            for y in range(max(floor_y + 6, floor_y + 4 + d), floor_y + 8):
                p.clear(b[0], y, b[1] + d * sense)
        # Keep a column under the inside of the landing, out of the tread route.
        for y in range(floor_y + 1, floor_y + 4):
            p.detail(module, cx + sense, y, cz - sense, STONE, 1)


def tower(p, knowledge):
    cx, cz, rx, rz, cut = (34, 31, 6, 7, 3) if knowledge else (8, 31, 8, 7, 4)
    module, interior = ("02", "08") if knowledge else ("03", "09")
    footprint = octagon(cx, cz, rx, rz, cut)
    walls = outline(footprint)
    for y in ROOM_HEIGHTS[1:]:
        p.floor(module, footprint, y, WOOD if y != 24 else MARBLE)
    for x, z in walls:
        r = inward(x, z, cx, cz, rx, rz)
        face_coordinate = x - cx if r in (0, 2) else z - cz
        diagonal = abs(x-cx) + abs(z-cz) == rx+rz-cut
        for y in range(4, 29):
            if y in (9, 16, 23, 28):
                p.detail("07", x, y, z, STONE, 11, r)
            elif y in (10, 17, 24):
                p.place(module, x, y, z, MARBLE)
            elif face_coordinate in (-3, 3) or (diagonal and (x+z) % 3 == 0):
                p.detail("07", x, y, z, STONE, 10 if y in (8,15,22,27) else 9, r)
            else:
                p.detail(module,x,y,z,STONE,8)
    for floor_y in ROOM_HEIGHTS:
        h = 1 if floor_y == 24 else 2
        for tx, tz, dx, dz, r in (
            (cx-1,cz-rz,1,0,0), (cx,cz+rz,-1,0,2),
            (cx-rx,cz,0,-1,1), (cx+rx,cz-1,0,1,3),
        ):
            p.window("07", tx, floor_y + 1, tz, dx, dz, h, r, stained=knowledge)
    if not knowledge:
        # A full glass wall bay lights the ground-floor greenhouse.
        for x in (cx-3,cx+2,cx+3):
            for y in (5,6,7):
                p.detail("07",x,y,cz-rz,GLASS,5)
    for fy in (10, 17, 24) if not knowledge else (10, 17):
        balcony(p,module,footprint,cx,fy,knowledge)
    tx = 31 if knowledge else 11
    for fy in (3, 10):
        p.portal(tx, fy+1, 22, 2, 3, 3)
        p.floor(module, rect(tx, tx+1, 22, 24), fy)
    tower_stairs(p, interior, cx, cz)
    side = cx - rx if knowledge else cx + rx
    p.portal(side, 15, 29, 1, 3, 5)
    p.floor(module,rect(side,side,29,31),14)
    p.steps(interior, (side+5 if knowledge else side-5, 10, 29 if knowledge else 31),
            (-1,0) if knowledge else (1,0), 4,3,1)
    tower_roof(p, knowledge, cx, cz, rx, rz, cut)
    decorate_tower(p, knowledge, cx, cz)
    for i, y in enumerate(ROOM_HEIGHTS):
        p.room_entries[module, i + 1] = [cx, y + 1, cz - 3]


def tower_roof(p, knowledge, cx, cz, rx, rz, cut):
    footprint = octagon(cx,cz,rx,rz,cut)
    p.floor("06",footprint-outline(footprint),28)
    if knowledge:
        profile = [(6,7,3),(5,6,2),(5,5,2),(4,5,2),(4,4,2),(3,4,2),
                   (3,3,2),(2,3,1),(2,2,1),(1,2,1),(1,1,1),(0,0,0)]
    else:
        profile = [(8,7,4),(7,6,4),(5,5,3),(3,3,2),(1,1,1)]
    courses = [octagon(cx,cz,a,c,d) for a,c,d in profile] + [set()]
    for layer, (current, above) in enumerate(zip(courses,courses[1:])):
        assert above <= current
        roof_course(p,current,above,29+layer,curved=not knowledge and layer < 4)
    if knowledge:
        for y, v in enumerate((0, 3, 1, 2), 41):
            p.detail("06", cx, y, cz, FINIAL, v)
        for dx,dz in ((-4,-4),(4,-4),(-4,4),(4,4)):
            p.detail("06",cx+dx,30,cz+dz,ROOF,8)
            p.detail("06",cx+dx,31,cz+dz,FINIAL,6)
            p.detail("06",cx+dx,32,cz+dz,FINIAL,2)
    else:
        for dx,dz in ((-6,0),(6,0),(0,-6),(0,6),(-4,-4),(4,-4),(-4,4),(4,4)):
            x,z = cx+dx,cz+dz
            r = inward(x,z,cx,cz,7,6)
            p.detail("06",x,30,z,ROOF,8)
            p.detail("06",x,31,z,FINIAL,6 if dx and dz else 4,r)
            p.detail("11",x,32,z,LIGHT,7,r)
        p.detail("06",cx,33,cz,ROOF,8)
        p.detail("06", cx, 34, cz, FINIAL, 2)


def hall(p):
    footprint = hall_footprint()
    for y in range(4, 17):
        for x,z in outline(footprint):
            r = boundary_faces(x,z,footprint)[0]
            if y in (9,16):
                p.detail("07",x,y,z,STONE,11,r)
            elif (x in (8,13,17,22,27,32) and z <= 9) or (x in (8,32) and z in (11,17)):
                p.detail("07",x,y,z,STONE,10 if y in (8,15) else 9,r)
            else:
                p.detail("04",x,y,z,STONE,8)
    gallery = set(rect(8,11,9,22) + rect(29,32,9,22) + rect(8,32,7,9) + rect(8,32,17,22)) & footprint
    p.floor("04", gallery, 10)
    for x,z in rect(12,28,9,9) + rect(12,28,17,17):
        if not (z == 17 and (12 <= x <= 14 or 26 <= x <= 28)):
            p.detail("04",x,11,z,STONE,5,2 if z == 9 else 0)
    for z in range(10,17):
        for x,r in ((11,3),(29,1)):
            p.detail("04",x,11,z,STONE,5,r)
    for x in (12, 26):
        p.steps("04", (x,3,9), (0,1), 7, 3, 6)
        for rail in (x-1, x+3):
            for j in range(1,8):
                if (rail,3+j,9+j) not in p.cells and (rail,4+j,9+j) not in p.cells:
                    p.detail("04",rail,3+j,9+j,STAIR,1)
                    p.detail("04",rail,4+j,9+j,STAIR,2)
    for h in (5,11):
        for x,z in ((9,9),(14,7),(25,7),(30,9)):
            p.window("07",x,h,z,1,0,3 if h == 5 else 2,0)
        for x in (14,18,22,26):
            p.window("07",x+1,h,22,-1,0,3 if h == 5 else 2,2)
        for z in (10,14,18):
            p.window("07",8,h,z+1,0,-1,3 if h == 5 else 2,1,True)
            p.window("07",32,h,z,0,1,3 if h == 5 else 2,3,True)
    # Frame the native doors and the transom in one symmetric masonry bay.
    p.portal(19,4,7,2,1,2)
    p.place("04",19,4,7,"WoodenDoorBlock","door",0)
    p.place("04",20,4,7,"WoodenDoorBlock","door",4)
    p.window("07",19,6,7,1,0,2,0,True)
    for x in (18,21):
        for y in range(4,8):
            p.detail("07",x,y,6,STONE,3 if y == 4 else 10 if y == 7 else 1)
        p.detail("07",x,8,6,STONE,9)
        p.detail("11",x,6,5,LIGHT,4)
    for x,mirror in ((19,False),(20,True)):
        p.detail("07",x,8,6,STONE,14,mirror=mirror)
        p.detail("07",x,9,6,STONE,15,mirror=mirror)
        p.detail("07",x,10,6,STONE,11)
    p.detail("07",19,11,7,GLASS,3)
    p.detail("07",20,11,7,GLASS,3)
    for x in (11,31):
        for y in (4,11):
            p.portal(x,y,22,2,1,3)
    inset = set(rect(10,30,10,21))
    ridge = set(rect(15,25,13,18))
    roof_course(p, footprint, inset, 16, backed=[(20,13)])
    roof_course(p, inset, ridge, 17)
    roof_course(p, ridge, set(), 18)
    for x,z in ((20,13),(19,13),(21,13),(20,12),(20,14)):
        p.detail("11",x,13,z,LIGHT,1 if x == 20 and z == 13 else 2)
        p.detail("11",x,14,z,LIGHT,3)
    p.detail("11",20,12,13,LIGHT,0)
    p.detail("11",20,15,13,LIGHT,3)
    decorate_hall(p)


def bridge(p):
    # The glazed salon rises over the lower hall roof. A short stair on each tower's
    # second level approaches the higher deck while preserving the tower's main stair.
    rise = 4
    for x in (17,27):
        for z in (27,31):
            p.detail("05",x,13,z,STONE,2)
    for x in range(18,27):
        for z,r in ((26,0),(32,2)):
            p.detail("05",x,13,z,STONE,4,r)
    p.floor("05",rect(17,27,26,32),10+rise)
    for y in range(11+rise,16+rise):
        for z,r in ((26,0),(32,2)):
            for x in range(17,28):
                if x in (17,20,24,27):
                    p.detail("05",x,y,z,STONE,10 if y == 15+rise else 9,r)
                elif y == 11+rise:
                    p.detail("05",x,y,z,STONE,11,r)
                else:
                    p.detail("05",x,y,z,GLASS,7 if y == 15+rise else 4,r)
        for x,r in ((17,1),(27,3)):
            for z in (27,28):
                p.detail("05",x,y,z,STONE,9,r)
    for z,r in ((26,0),(32,2)):
        # The 11-wide bridge has its axis through X=22. A three-cell arch
        # gives both elevations the same centre, returns and flanking bays.
        for x in (21,23):
            mirror = (x == 23) != (r == 2)
            p.detail("05",x,17,z,GLASS,8,r,mirror)
            p.detail("05",x,18,z,GLASS,9,r,mirror)
            p.detail("05",x,19,z,STONE,8)
        p.detail("05",22,19,z,GLASS,10,r)
    p.floor("05",rect(17,27,26,32),16+rise)
    eaves, upper = set(rect(17,27,25,33)), set(rect(17,27,27,31))
    roof_course(p,eaves,upper,20)
    roof_course(p,upper,set(rect(17,27,29,29)),21)
    for x in range(17,28):
        p.detail("06",x,22,29,ROOF,4)
    carpet(p,"05",19,25,11+rise,29,31,3,5)
    for x,r in ((21,3),(23,1)):
        p.detail("05",x,11+rise,31,SALON,0,r)
    p.detail("05",22,11+rise,29,SALON,2)
    for x in (18,26):
        p.detail("11",x,11+rise,28,PLANT,4)
        p.detail("11",x,13+rise,27,LIGHT,4,2)
    p.detail("11",22,15+rise,30,LIGHT,2)


def enclose_hall_links(p):
    # The old one-course inset left a visible slit at the junction. Build each
    # junction as a three-wide interior bay, with returns bonded into both walls.
    for left,right in HALL_LINKS:
        shell = set(rect(left,right,22,25))
        for y in (0,1,2,3,10):
            p.floor("01" if y <= 3 else "04",shell,y)
        for y in (9,16):
            p.floor("04",shell,y)
        for y in (*range(4,9),*range(11,16)):
            for z in range(22,26):
                for x,r in ((left,1),(right,3)):
                    if z == 23 and y in (6,7,13,14):
                        p.detail("07",x,y,z,GLASS,4,r)
                    else:
                        p.detail("04",x,y,z,STONE,10 if y in (8,15) else 9,r)
            for z in (22,24):
                for x in range(left+1,right):
                    if y in (4,5,6,11,12,13) and (z != 22 or x <= 32):
                        p.clear(x,y,z)
                    else:
                        p.detail("04",x,y,z,STONE,8)
        for x,z in shell:
            if z == 23 or x in (left,right):
                p.detail("06",x,17,z,ROOF,8)


def fireplace(p, module, x, y, z, r):
    sideways = (1,0) if r in (0,2) else (0,1)
    dx,dz = sideways
    p.detail(module,x,y,z,CABINET,0,r)
    for s in (-1,1):
        p.detail(module,x+s*dx,y,z+s*dz,CABINET,2,r)
    for s in (-1,0,1):
        p.detail(module,x+s*dx,y+1,z+s*dz,CABINET,1,r)
    p.detail(module,x,y+2,z,CABINET,1,r)


def bedroom(p,module,cx,cz,rose):
    y = 18
    bx,bz = cx - 1,cz + 5
    carpet(p,module,cx-2,cx+2,y,cz+3,cz+6,10 if rose else 3,5)
    for x in (bx,bx+1):
        for z,v in ((bz,1),(bz+1,0)):
            p.detail(module,x,y,z,BED,v+(2 if rose else 0))
        for z in range(bz,bz+2):
            p.detail(module,x,y+3,z,CANOPY,2 if rose else 1)
    for x in (bx-1,bx+2):
        for z in (bz,bz+1):
            for level in (y,y+1,y+2):
                p.detail(module,x,level,z,CANOPY,0)
        p.detail("11",x,y,cz+4,LIGHT,5)
    p.detail(module,cx-3,y,cz+2,CABINET,3,1)
    for y2 in (y,y+1):
        p.detail(module,cx+3,y2,cz+5,CABINET,7)
    for x in (cx-3,cx-2,cx,cx+1,cx+2,cx+3):
        for y2 in (y,y+1,y+2):
            p.place(module,x,y2,cz+3,WOOD)
    p.place(module,cx-1,y,cz+3,"WoodenDoorBlock","door",0)
    p.detail("11",cx,y+4,cz+5,LIGHT,2)


def decorate_tower(p, knowledge, cx, cz):
    m = "08" if knowledge else "09"
    if knowledge:
        fireplace(p,m,cx,4,cz+6,0)
        carpet(p,m,cx-2,cx+2,4,cz+3,cz+5,3,5)
        p.detail(m,cx,4,cz+4,SALON,2)
        for x in (cx-2,cx+2):
            p.detail(m,x,4,cz+4,SALON,0,1 if x < cx else 3)
        for x,z in ((cx-4,cz+5),(cx-3,cz+6),(cx+3,cz+6),(cx+4,cz+5)):
            for y in (11,12):
                p.place(m,x,y,z,"BookshelfBlock","home",8*((x+y)%3))
        for z in (cz+3,cz+4,cz+5):
            p.place(m,cx-4,11,z,"BookshelfBlock","home",3+8*(z%3))
        p.detail(m,cx,11,cz+4,SALON,5)
        p.detail(m,cx,11,cz+5,SALON,4,2)
        p.place(m,cx+3,13,cz+6,"BookPileBlock","home",16)
        for y in (15,16):
            p.detail("11",cx,y,cz+5,LIGHT,3)
        p.detail("11",cx,14,cz+5,LIGHT,2)
        p.detail(m,cx,25,cz+5,"AncientTelescopeBlock",0,2)
        p.detail(m,cx+2,25,cz+5,SALON,5)
        for x in range(cx-3,cx+4,2):
            p.detail("11",x,26,cz+6,FINIAL,7,2)
            p.detail("11",x,25,cz+6,LIGHT,6)
    else:
        for x,z in rect(cx-4,cx+4,cz+4,cz+6):
            if (x-cx) % 2 == 0 and z in (cz+4,cz+6):
                p.detail(m,x,4,z,PLANT,(x+z)%7)
        for x in (cx-4,cx+4):
            p.detail("11",x,7,cz+4,PLANT,2)
            for y in (8,9):
                p.detail("11",x,y,cz+4,LIGHT,3)
            p.detail("11",x,6,cz+6,LIGHT,4)
        carpet(p,m,cx-3,cx+3,11,cz+3,cz+6,10,5)
        for x in (cx-2,cx+2):
            p.detail(m,x,11,cz+4,SALON,1,1 if x<cx else 3)
            p.detail(m,x,11,cz+5,SALON,7)
        p.detail(m,cx,11,cz+4,SALON,2)
        for x in (cx-3,cx,cx+3):
            p.detail("11",x,14,cz+5,LIGHT,2)
        for x in range(cx-4,cx+5):
            if x % 2 == 0:
                p.detail(m,x,25,cz+6,PLANT,0)
        p.detail(m,cx,25,cz+4,SALON,2)
        p.detail(m,cx+2,25,cz+4,SALON,1)
    bedroom(p,m,cx,cz,not knowledge)
    for y in (6,13,20,26):
        p.detail("11",cx+3,y,cz-5,LIGHT,4,2)
        p.detail("11",cx-3,y,cz-5,LIGHT,4,2)


def decorate_hall(p):
    carpet(p,"10",17,23,4,8,20,3,5)
    fireplace(p,"10",31,4,11,3)
    p.place("10",31,7,11,MARBLE)
    p.detail("10",30,4,10,SALON,8,1,True)
    p.detail("10",30,4,11,SALON,8,1)
    p.detail("10",27,4,9,SALON,2)
    for z,v in ((10,5),(12,4),(13,4)):
        p.detail("10",9,4,z,CABINET,v,1)
    p.place("10",9,4,11,"HomeSinkBlock","home",1)
    for z in (10,11):
        p.detail("10",10,4,z,SALON,3)
    p.detail("10",11,4,10,SALON,4,1)
    p.detail("10",10,4,12,SALON,4,2)
    for x in (10,30):
        for z in (16,20):
            p.detail("11",x,6,z,LIGHT,4,1 if x == 10 else 3)
    for x in (14,26):
        p.detail("11",x,11,20,PLANT,7)
        p.detail("11",x,14,21,LIGHT,4,2)


def verify(p):
    axes = list(zip(*p.cells))
    assert tuple((min(a),max(a)) for a in axes) == ((0,40),(0,44),(0,40))
    for (x,y,z), direction, count, width, owner in p.stair_routes:
        if owner == "07":  # Decorative outside rails have no tread surface.
            continue
        dx,dz = direction
        for i in range(1,count+1):
            for lane in range(width):
                a,c = x+dx*i+dz*lane,z+dz*i-dx*lane
                assert p.cells[a,y+i,c][1]["key"] == STAIR, (a,y+i,c,owner)
                for h in (1,2):
                    assert (a,y+i+h,c) not in p.cells, ("stair headroom",a,y+i+h,c,owner)
    for pos in p.room_entries.values():
        assert tuple(pos) not in p.cells, ("room entrance",pos)
    for x in range(16,29):
        for z in (29,30,31):
            if x in (16,17,27,28):
                for y in (15,16,17,18,19):
                    assert (x,y,z) not in p.cells, ("bridge approach",x,y,z)
    for (x,y,z), (_,cell) in p.cells.items():
        if cell.get("f") == "door":
            assert (x,y+1,z) not in p.cells, ("door upper half", x,y,z)
            support_module, support = p.cells.get((x,y-1,z), ("99", {}))
            assert support.get("key") in (MARBLE, WOOD), ("door support", x,y,z)
            assert support_module <= p.cells[x,y,z][0], ("door support module order", x,y,z)
    for x,y,z in p.balcony_doors:
        for edge in (x-1,x+1):
            for h in (0,1):
                jamb = p.cells[edge,y+h,z][1]
                assert jamb["key"] == STONE and jamb["d"]//8 in (9,10), ("balcony door jamb",x,y,z)
    verify_bridge(p)
    verify_circulation(p)
    verify_enclosure(p)


def verify_bridge(p):
    def form(x,y,z):
        cell = p.cells[x,y,z][1]
        return cell["key"],cell.get("d",0)//8

    for y in range(14,20):
        for x in range(17,28):
            assert form(x,y,26) == form(44-x,y,26) == form(x,y,32), ("bridge façade symmetry",x,y)
    for z in (26,32):
        assert form(22,19,z) == (GLASS,10), ("bridge axis",z)
        for y in (17,18):
            left,right = (p.cells[x,y,z][1]["d"] for x in (21,23))
            assert left ^ right == 4, ("bridge arch shoulder handedness",y,z)
    for y in (20,21,22):
        for x in range(17,28):
            for z in range(25,34):
                left = p.cells.get((x,y,z))
                right = p.cells.get((44-x,y,z))
                if (left and left[0] == "06") or (right and right[0] == "06"):
                    assert form(x,y,z) == form(44-x,y,z), ("bridge roof symmetry",x,y,z)


def verify_circulation(p):
    # Verify authored walk surfaces and stair transitions with doors open. Physics is checked in game.
    def cell_at(point):
        return p.cells.get(point, (None, {}))[1]

    def walkable(point):
        x,y,z = point
        cell = cell_at(point)
        supported = cell.get("key") in (MARBLE,WOOD) or (
            cell.get("key") == STAIR and cell["d"]//8 in (0,1,3,4,6))
        return supported and all(not above or above.get("f") in ("door","carpet")
                                 for above in (cell_at((x,y+1,z)),cell_at((x,y+2,z))))

    start = (14,0,0)
    queue, found = deque([start]), {start}
    assert walkable(start)
    while queue:
        x,y,z = queue.popleft()
        here = cell_at((x,y,z))
        for (dx,dz), facing in DIRECTIONS.items():
            for dy in (-1,0,1):
                other = (x+dx,y+dy,z+dz)
                if other in found or not walkable(other):
                    continue
                tread = cell_at(other) if dy > 0 else here
                if dy and (tread["key"] != STAIR or tread["d"]//8 not in (0,1,6)
                           or tread["d"]%4 != (facing if dy > 0 else (facing+2)%4)):
                    continue
                found.add(other)
                queue.append(other)
    goals = {(20,3,10), (20,10,18), (20,14,30)}
    goals.update((x,y-1,z) for x,y,z in p.room_entries.values())
    goals.update(p.balcony_goals)
    for cx in (8,34):
        goals.update(((cx-1,17,35), (cx+2,17,39)))
    assert not goals - found, ("Disconnected circulation", sorted(goals-found))


def verify_enclosure(p):
    # Check the final merged scene after furniture and module abutments have
    # written their cells. Closed doors occupy the native root and upper half.
    solid = set()
    for (x,y,z), (_,cell) in p.cells.items():
        key, form = cell["key"], cell.get("d",0)//8
        if cell.get("f") == "door":
            solid.update(((x,y,z),(x,y+1,z)))
        elif key in (MARBLE,WOOD,ROOF,GLASS) or key == STONE and 8 <= form <= 11 or key == STAIR and form in (3,4):
            solid.add((x,y,z))
    outside = {(-1,0,-1)}
    queue = deque(outside)
    neighbors = [(dx,0,dz) for dx,dz in DIRECTIONS] + [(0,-1,0),(0,1,0)]
    while queue:
        x,y,z = queue.popleft()
        for dx,dy,dz in neighbors:
            a,b,c = other = (x+dx,y+dy,z+dz)
            if -1 <= a <= 41 and 0 <= b <= 45 and -1 <= c <= 41 and other not in solid and other not in outside:
                outside.add(other)
                queue.append(other)
    rooms = {(20,5,10),(20,12,18),(20,16,30)}
    rooms.update(tuple(point) for point in p.room_entries.values())
    rooms.update((left+2,y,23) for left,_ in HALL_LINKS for y in (5,12))
    assert not rooms & solid, ("Obstructed room probes", sorted(rooms & solid))
    assert not rooms & outside, ("Unintended route to the exterior with doors closed", sorted(rooms & outside))


def make_file(path, title, entries):
    bounds = tuple(zip(*entries))
    minimum = tuple(min(axis) for axis in bounds)
    dimensions = tuple(max(axis)-low+1 for axis,low in zip(bounds,minimum))
    out = {
        "schemaVersion": 3, "kind": "builderassistant.blueprint", "name": title,
        "size": dict(zip("xyz",dimensions)),
        "placementAnchor": dict(zip("xyz", (a-b for a,b in zip(DATUM,minimum)))),
        "cells": [
            {**dict(zip("xyz",(a-b for a,b in zip(pos,minimum)))),**entries[pos][1]}
            for pos in sorted(entries, key=lambda q:(q[1],q[2],q[0]))
        ],
    }
    raw = (json.dumps(out,ensure_ascii=False,separators=(",",":"))+"\n").encode("utf-8")
    path.write_bytes(raw)
    return {"file": path.name, "origin": minimum, "size": dimensions, "cells": len(entries),
            "sha256": hashlib.sha256(raw).hexdigest()}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=ROOT/"blueprints"/"azure-palace")
    args = parser.parse_args()
    args.output.mkdir(parents=True,exist_ok=True)
    p = Palace()
    foundations(p)
    hall(p)
    tower(p,True)
    tower(p,False)
    bridge(p)
    enclose_hall_links(p)
    verify(p)
    total = make_file(args.output/"azure-fairy-palace.json", "蔚蓝童话宫殿 · R7",p.cells)
    assert total["cells"] <= 32768
    layers = []
    for module, title in MODULES.items():
        name = f"azure-palace-m{module}.json"
        report = make_file(args.output/name, f"蔚蓝童话宫殿 M{module} {title}",
                           {pos:cell for pos,cell in p.cells.items() if cell[0] == module})
        assert report["cells"] <= 10000
        layers.append(report)
    assert sum(layer["cells"] for layer in layers) == total["cells"]
    counts = Counter(entry["key"] for _,entry in p.cells.values())
    manifest = {"datum":DATUM,"facing":"-Z","whole":total,"modules":layers,"materials":dict(sorted(counts.items()))}
    (args.output/"manifest.json").write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    print(f"{total['cells']} cells; {total['size']}; {len(layers)} disjoint modules")


if __name__ == "__main__":
    main()
