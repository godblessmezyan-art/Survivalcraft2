"""Build the R17 grounds and an add-on for the published R16, using the same datum."""
import argparse
import hashlib
import json
from collections import Counter
from pathlib import Path
import runpy


ROOT = Path(__file__).resolve().parents[1]
PALACE = ROOT / "blueprints/azure-palace"
R16 = PALACE / "r16/azure-fairy-palace-r16.json"
R16_SHA = "d58441fdaa2cd5fdd482e1a8ab4f298b01698dc19ab7d62d9542332fb7632f38"
GEOMETRY = runpy.run_path(str(ROOT / "scripts/New-AzurePalace.py"))
DATUM = GEOMETRY["DATUM"]
rect, octagon, outline = (GEOMETRY[key] for key in ("rect", "octagon", "outline"))
MARBLE, STONE, GLASS, FINIAL, STAIR, PLANT, LIGHT, SALON = (
    GEOMETRY[key] for key in ("MARBLE", "STONE", "GLASS", "FINIAL", "STAIR", "PLANT", "LIGHT", "SALON")
)
PAVING = "StoneBrickBlock"
LEAVES = "SpruceLeavesBlock"
GATE_Z = -34
BRIDGE_Z = -10


class Grounds(GEOMETRY["Palace"]):
    def __init__(self, baseline):
        super().__init__()
        self.baseline = baseline

    def place(self, module, x, y, z, key, family=None, data=0):
        pos = (x, y, z)
        if pos in self.baseline or pos in self.cells:
            raise ValueError(f"{module} overlaps an existing cell at {pos}")
        cell = {"key": key}
        if family:
            cell.update(f=family, d=data)
        self.cells[pos] = (module, cell)

    def pave(self, points, coping=False):
        for x, z in points:
            p = x, 0, z
            if p in self.baseline:
                continue
            if p in self.cells:
                module, cell = self.cells[p]
                if module not in ("lawn", "walk"):
                    raise ValueError(f"Path crosses {cell['key']} at {p}")
                del self.cells[p]
            self.place("walk", x, 0, z, MARBLE if coping else PAVING)

    def plinth(self, x, z):
        self.detail("lamps", x, 1, z, LIGHT, 7)


def read_baseline(path):
    raw = path.read_bytes()
    if hashlib.sha256(raw).hexdigest() != R16_SHA:
        raise ValueError("The R16 input must match Digital Study revision 16 byte for byte")
    blueprint = json.loads(raw)
    assert not blueprint.get("furniturePlacements")
    offset = [v - blueprint["placementAnchor"][a] for a, v in zip("xyz", DATUM)]
    base = {}
    for cell in blueprint["cells"]:
        pos = tuple(cell[a] + v for a, v in zip("xyz", offset))
        base[pos] = {k: v for k, v in cell.items() if k not in ("x", "y", "z")}
    assert len(base) == len(blueprint["cells"])
    # Native doors take a second cell even though the JSON only contains their roots.
    door_halves = {(x, y + 1, z) for (x, y, z), c in base.items() if c.get("f") == "door"}
    assert not door_halves & base.keys()
    return base, door_halves


def layout(g):
    for x, z in rect(-22, 48, GATE_Z, 44):
        if (x, 0, z) not in g.baseline:
            if x in (-22, 48) and z in (GATE_Z, 44):
                continue
            g.place("lawn", x, 0, z, "GrassBlock", "grass")

    # The same level carries the gate, R16 fountain walks and the castle stair feet.
    g.pave(rect(15, 24, -36, -30))
    g.pave(rect(-17, 43, -31, -26))
    g.pave(rect(35, 45, -16, -13))
    g.pave(rect(34, 45, -5, -2))
    g.pave(rect(8, 44, -3, 0))
    g.pave(rect(-4, 12, -4, -1))
    g.pave(rect(-19, -17, -28, 41))
    g.pave(rect(-4, -2, -28, 41))
    g.pave(rect(43, 45, -28, 41))
    g.pave(rect(-18, 44, 40, 41))
    g.pave(rect(-18, -3, -27, -25))
    g.pave(rect(-18, -3, -3, -1))
    g.pave(rect(-18, -3, 24, 26))
    g.pave(rect(-18, -3, 37, 39))
    g.pave(rect(-13, -7, -1, 5))
    g.pave(rect(-13, -7, 17, 25))


def pavilion(g):
    cx, cz = -10, 11
    base = octagon(cx, cz, 5, 5, 2)
    garden_ring = octagon(cx, cz, 8, 9, 5)
    g.pave(garden_ring - octagon(cx, cz, 6, 7, 3))
    g.pave(outline(garden_ring), coping=True)
    g.pave(base, coping=True)
    for y in (1, 2):
        g.floor("pavilion", base, y)

    # Two flights in line with the garden walk. The eight slender columns frame open bays.
    for z, offset, direction in ((4, 1, 0), (18, -1, 2)):
        for x in range(-12, -7):
            g.detail("pavilion", x, 1, z, STAIR, 1, direction)
            g.place("pavilion", x, 1, z + offset, MARBLE)
            g.detail("pavilion", x, 2, z + offset, STAIR, 1, direction)
    for dx, dz in ((-4, -2), (-4, 2), (4, -2), (4, 2), (-3, -4), (3, -4), (-3, 4), (3, 4)):
        g.detail("pavilion", cx + dx, 3, cz + dz, STONE, 3)
        for y in (4, 5, 6):
            g.detail("pavilion", cx + dx, y, cz + dz, STONE, 1)
        g.detail("pavilion", cx + dx, 7, cz + dz, STONE, 2)
    rim = octagon(cx, cz, 5, 5, 3)
    edge = outline(rim)
    for x, z in rim:
        rotation = 1 if abs(x - cx) >= abs(z - cz) and x < cx else (
            3 if abs(x - cx) >= abs(z - cz) else 0 if z < cz else 2)
        g.detail("pavilion", x, 8, z, STONE, 11 if (x, z) in edge else 8, rotation)
    courses = [rim, *({(x, z) for x, z in rim if (x - cx) ** 2 + (z - cz) ** 2 <= radius_sq}
                      for radius_sq in (22, 14, 5, 0)), set()]
    for y, (course, above) in enumerate(zip(courses, courses[1:]), 9):
        assert above <= course
        GEOMETRY["roof_course"](g, course, above, y, curved=True)
    g.detail("pavilion", cx, 14, cz, FINIAL, 0)
    g.detail("pavilion", cx, 15, cz, FINIAL, 2)
    g.detail("pavilion", cx, 7, cz, LIGHT, 4)
    for x, rotation in ((-13, 3), (-7, 1)):
        g.detail("pavilion", x, 3, 11, SALON, 0, rotation)


def pond_and_bridge(g):
    pond = {(x, z) for x, z in rect(-17, -5, -24, -4)
            if (x + 11) ** 2 * 100 + (z + 14) ** 2 * 36 <= 36 * 100}
    bank = outline(pond)
    water = pond - bank
    g.pave(bank, coping=True)
    for x, z in water:
        del g.cells[x, 0, z]
        g.detail("pond", x, 0, z, PLANT, 9)
    for x, z in sorted(bank):
        if abs(z - BRIDGE_Z) > 3:
            if (x * 31 + z * 17) % 9 == 0:
                g.detail("shore", x, 1, z, STONE, 3)
            elif z < -16 and (x + z * 7) % 11 == 0:
                g.detail("shore", x, 1, z, PLANT, 4)
    for x, z in ((-10, -20), (-12, -16)):
        g.detail("pond", x, 1, z, STONE, 3)

    bridge_width = range(BRIDGE_Z - 2, BRIDGE_Z + 3)
    for x in range(-18, -3):
        rise = abs(x + 11)
        y = 1 if rise >= 6 else 2
        slope = rise in (5, 7)
        direction = 1 if x < -11 else 3
        for z in bridge_width:
            if slope:
                g.detail("bridge", x, y, z, STAIR, 1, direction)
            else:
                g.place("bridge", x, y, z, MARBLE)
            if z not in (bridge_width.start, bridge_width.stop - 1):
                continue
            front = z == bridge_width.start
            if slope:
                g.detail("bridge", x, y + 1, z, STAIR, 2, direction)
            else:
                g.detail("bridge", x, y + 1, z, STONE, 5, 0 if front else 2)
            if rise in (3, 4):
                # Shaped voussoirs leave the middle of the span open above the pond.
                g.detail("bridge", x, 1, z, STONE, 14 if rise == 4 else 15,
                         0 if front else 2, (x > -11) == front)
        if rise == 5:
            for z in bridge_width:
                g.place("bridge", x, 1, z, MARBLE)
    return water


def wall_tower(g, cx, cz):
    base = octagon(cx, cz, 2, 2, 1)
    rim = outline(base)
    g.pave(base, coping=True)
    for y in (1, 5, 9):
        g.floor("corner towers", base, y)
    for y in (2, 3, 4, 6, 7, 8):
        for x, z in rim:
            side = GEOMETRY["inward"](x, z, cx, cz, 2, 2)
            if y in (6, 7) and (x == cx or z == cz):
                g.detail("corner towers", x, y, z, GLASS, 5 if y == 6 else 4, side)
            else:
                g.detail("corner towers", x, y, z, STONE, 11 if y in (4, 8) else 9, side)
    for y, (a, b) in enumerate(zip((base, octagon(cx, cz, 1, 1, 1), {(cx, cz)}),
                                   (octagon(cx, cz, 1, 1, 1), {(cx, cz)}, set())), 10):
        GEOMETRY["roof_course"](g, a, b, y)
    g.detail("corner towers", cx, 13, cz, FINIAL, 0)
    g.detail("corner towers", cx, 14, cz, FINIAL, 2)


def enclosure(g):
    for x in (-20, 46):
        wall_tower(g, x, -32)
        wall_tower(g, x, 42)
    front = [(x, GATE_Z, 0, x) for x in range(-18, 45) if not 13 <= x <= 26]
    back = [(x, 44, 2, x) for x in range(-18, 45)]
    sides = [(x, z, face, z) for x, face in ((-22, 1), (48, 3)) for z in range(-30, 41)]
    for y in range(1, 6):
        for x, z, face, axis in front + back + sides:
            pier = axis % 8 == 0
            variant = (3 if pier else 5) if y == 5 else 11 if y == 4 else 9 if pier else 8
            g.detail("wall", x, y, z, STONE, variant, face)
            if pier and y == 5 and axis % 16 == 0:
                g.detail("wall", x, 6, z, LIGHT, 7)

    # Open ceremonial arch, with gold reliefs on the entrance piers.
    for x in (13, 14, 25, 26):
        for dy in range(1, 8):
            g.detail("gate", x, dy, GATE_Z, STONE, 11 if dy == 7 else 9)
        g.detail("gate", x, 8, GATE_Z, STONE, 3)
    for a, b, y, form in ((15, 24, 5, 14), (16, 23, 6, 14), (17, 22, 7, 15)):
        g.detail("gate", a, y, GATE_Z, STONE, form)
        g.detail("gate", b, y, GATE_Z, STONE, form, mirror=True)
    for x in range(15, 25):
        g.detail("gate", x, 8, GATE_Z, STONE, 11)
        for y in range(6 + min(x - 15, 24 - x, 3), 8):
            g.detail("gate", x, y, GATE_Z, STONE, 8)
    for x, z in ((14, -35), (25, -35)):
        g.place("gate", x, 0, z, MARBLE)
        g.detail("gate", x, 3, z, FINIAL, 7)
        for y in (1, 2):
            g.detail("gate", x, y, z, STONE, 9)
        g.detail("gate", x, 4, z, LIGHT, 7)
    for x in (19, 20):
        g.detail("gate", x, 9, GATE_Z, FINIAL, 6)
    for x in range(15, 25):
        g.detail("gate", x, 0, -37, STAIR, 1)


def planting(g):
    # Clipped rose beds border the west walk and the turnout beyond the pavilion.
    for a, b, c, d in ((35, 41, -24, -19), (35, 41, -11, -7),
                       (36, 41, 1, 6), (36, 41, 17, 21),
                       (-16, -11, 28, 34), (-9, -5, 28, 34)):
        bed = set(rect(a, b, c, d))
        edge = outline(bed)
        g.pave(edge, coping=True)
        for x, z in sorted(edge):
            if z in (c, d) or (z - c) % 2 == 0:
                g.place("parterre", x, 1, z, LEAVES)
        for x in range(a + 1, b, 2):
            for z in range(c + 1, d, 2):
                g.detail("parterre", x, 1, z, PLANT, (0, 1, 4)[(x + z) % 3])

    # Pruned evergreens echo R16's avenue, leaving the paved lanes clear at eye height.
    trees = [(-20, z) for z in (-23, -5, 4, 14, 23, 33)]
    trees += [(46, z) for z in (-23, -16, -9, 1, 9, 17, 25, 33)]
    trees += [(x, 42) for x in (-13, -4, 5, 14, 23, 32, 39)]
    trees += [(x, -32) for x in (-12, -3, 6, 34, 41)]
    for index, (x, z) in enumerate(trees):
        top = 4 + index % 2
        for y in range(1, top + 1):
            g.place("trees", x, y, z, "SpruceWoodBlock", "log")
        for y, radius in ((top, 2), (top + 1, 2), (top + 2, 1)):
            for dx, dz in octagon(0, 0, radius, radius, 1):
                if not (dx == dz == 0 and y == top):
                    # Keep crowns off the perimeter masonry rather than embedding the rail in leaves.
                    tx, tz = x + dx, z + dz
                    if -22 < tx < 48 and GATE_Z < tz < 44:
                        g.place("trees", tx, y, tz, LEAVES)

    for x, z in ((-13, -27), (-5, -27), (5, -27), (33, -28), (42, -28),
                 (-19, -20), (-3, -18), (-3, -8), (-18, -4), (-13, 2), (-7, 2),
                 (-18, 6), (-3, 6), (-18, 16), (-3, 16), (-13, 22), (-7, 22), (-10, 30),
                 (-3, 30), (-18, 31), (-3, 39), (16, 42), (26, 42), (42, -17),
                 (42, -6), (42, 2), (42, 13), (42, 24), (42, 38)):
        g.plinth(x, z)


def verify(g, door_halves, water):
    added = {pos: cell for pos, (_, cell) in g.cells.items()}
    assert not added.keys() & (g.baseline.keys() | door_halves)
    for x, y, z in added:
        if y == 1 and added[x, y, z].get("f") in ("plant", "log"):
            assert (x, 0, z) in added or (x, 0, z) in g.baseline
    floor_audit = runpy.run_path(str(ROOT / "scripts/New-AzurePalaceInterior.py"))["reachable"]
    floor_audit.__globals__["FLOORS"].add(PAVING)
    original = floor_audit(g.baseline, (20, 0, -30), GEOMETRY["DIRECTIONS"])
    reached = floor_audit(g.baseline | added, (20, 0, -37), GEOMETRY["DIRECTIONS"])
    landmarks = {
        "gate passage": {(x, 0, GATE_Z) for x in range(16, 24)},
        "bridge approaches and clear three-cell deck": {
            (x, 0, BRIDGE_Z) for x in (-19, -3)
        } | {(x, 2, BRIDGE_Z + dz) for x in range(-15, -6) for dz in (-1, 0, 1)},
        "pavilion stair flights and seating": {(x, 2, z) for x in (-12, -10, -8) for z in (6, 11, 16)},
        "pond overlooks and side paths": {(-18, 0, -18), (-3, 0, -19), (-17, 0, 28), (-2, 0, 27)},
        "parterre and rear walk": {(41, 0, -14), (44, 0, 19), (20, 0, 41), (-16, 0, 41)},
        "all R16 routes": original,
    }
    for label, points in landmarks.items():
        if missing := points - reached:
            raise ValueError(f"Blocked {label}: {sorted(missing)[:12]} ({len(missing)} cells)")
    assert all((x, 1, BRIDGE_Z) not in added for x in range(-15, -6))
    assert {(-11, z) for z in range(-22, -5)} <= water
    return {"preserved": len(g.baseline), "derivedDoors": len(door_halves),
            "oldReachableFloorCells": len(original), "newReachableFloorCells": len(reached),
            "pondSurfaceCells": len(water), "placementsByGroup": dict(sorted(Counter(m for m, _ in g.cells.values()).items()))}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, default=R16)
    parser.add_argument("--output", type=Path, default=PALACE / "r17")
    args = parser.parse_args()
    baseline, door_halves = read_baseline(args.base)
    g = Grounds(baseline)
    layout(g)
    pavilion(g)
    water = pond_and_bridge(g)
    enclosure(g)
    planting(g)
    report = verify(g, door_halves, water)
    args.output.mkdir(parents=True, exist_ok=True)
    make_file = GEOMETRY["make_file"]
    full = make_file(args.output / "azure-fairy-palace-r17.json", "蔚蓝童话宫殿 · R17 湖畔庭园（需 1.16.0）",
                     {pos: ("R16", cell) for pos, cell in baseline.items()} | g.cells)
    delta = make_file(args.output / "azure-palace-r17-grounds.json", "蔚蓝童话宫殿 · R17 湖畔庭园增量（R16 补建）", g.cells)
    for result in (full, delta):
        assert result["cells"] <= 32768 and max(result["size"]) <= 128
        assert (args.output / result["file"]).stat().st_size <= 2 * 1024 * 1024
    print(json.dumps({"full": full, "delta": delta, "checks": report}, ensure_ascii=False))


if __name__ == "__main__":
    main()
