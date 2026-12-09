"""Generate the R13 palace with a single integrated fountain forecourt."""
import json
import runpy
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
source = ROOT / 'blueprints/azure-palace/r13/azure-fairy-palace-r13.json'
helpers = runpy.run_path(str(ROOT / 'scripts/New-AzurePalace.py'))
palace = json.loads(source.read_text(encoding='utf-8'))
scene = {tuple(c[a] for a in 'xyz'): ('palace', {k: v for k, v in c.items() if k not in 'xyz'})
         for c in palace['cells']}
baseline = dict(scene)

def put(x, y, z, key, family=None, data=0):
    pos = (x, y, z)
    if pos in scene:
        raise ValueError('Conflicting placement: ' + repr(pos))
    cell = {'key': key}
    if family:
        cell.update(f=family, d=data)
    scene[pos] = ('forecourt', cell)

# A symmetrical walk extends from the two palace staircase feet.
for z in range(-30, 0):
    width = {-7: 8, -6: 10, -5: 14, -4: 18, -3: 18, -2: 18, -1: 18}.get(z, 6)
    for x in range(20-width//2, 20+width//2):
        # Space around the fountain connects both sides of the central walk.
        if -23 <= z <= -11:
            continue
        put(x, 0, z, 'MarbleBlock' if x in (20-width//2, 19+width//2) else 'StoneBrickBlock')

# Ring around a 10x10 fountain, with a broad walking route on each side.
for z in range(-23, -10):
    for x in range(11, 29):
        if 15 <= x <= 24 and -22 <= z <= -13:
            edge = x in (15, 24) or z in (-22, -13)
            if edge:
                put(x, 0, z, 'MarbleBlock')
            else:
                put(x, 0, z, 'AzureBotanicalBlock', 'detail', 72)
        else:
            put(x, 0, z, 'StoneBrickBlock')

# Four bounded animated nozzles on a low plinth. They do not emit real fluid.
for x in (19, 20):
    for z in (-18, -17):
        put(x, 1, z, 'MarbleBlock')
        put(x, 2, z, 'AzureBotanicalBlock', 'detail', 64)

# Four pairs of evenly spaced, identical trees, outside the walking area.
for x in (8, 31):
    for z in (-27, -20, -13, -6):
        for y in range(0, 5):
            put(x, y, z, 'SpruceWoodBlock', 'log', 0)
        for y, radius in ((4,2),(5,2),(6,1)):
            for dx in range(-radius, radius+1):
                for dz in range(-radius, radius+1):
                    if abs(dx) + abs(dz) > radius+1 or (dx == dz == 0 and y == 4):
                        continue
                    put(x+dx, y, z+dz, 'SpruceLeavesBlock')

for z in (-28, -24, -10, -4):
    for x in (15, 24):
        if (x, 1, z) not in scene:
            if (x, 0, z) not in scene:
                put(x, 0, z, 'MarbleBlock')
            put(x, 1, z, 'AzureLightingBlock', 'detail', 56)

assert all(scene[p] == c for p, c in baseline.items())
interior = runpy.run_path(str(ROOT / 'scripts/New-AzurePalaceInterior.py'))
interior['reachable'].__globals__['FLOORS'].add('StoneBrickBlock')
reachable = interior['reachable']({p: c for p, (_, c) in scene.items()},
                                   (20, 0, -30), helpers['DIRECTIONS'])
assert {(12, 0, -18), (27, 0, -18), (14, 0, 0), (15, 0, 0),
        (25, 0, 0), (26, 0, 0), (19, 3, 7), (20, 3, 7)} <= reachable
out = ROOT / 'blueprints/azure-palace/r15'
out.mkdir(parents=True, exist_ok=True)
result = helpers['make_file'](out / 'azure-fairy-palace-r15.json',
    '蔚蓝童话宫殿 · R15 皇家喷泉花园（需 1.16.0）', scene)
print(json.dumps(result, ensure_ascii=False))
