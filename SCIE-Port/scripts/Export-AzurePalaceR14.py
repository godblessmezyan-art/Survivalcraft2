"""Build the Azure Palace front garden as a disjoint module at the R13 datum."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[1]
PALACE = ROOT / 'blueprints/azure-palace/r13/azure-fairy-palace-r13.json'
DATUM = (20, 0, -2)
MARBLE = 'MarbleBlock'
PAVING = 'StoneBrickBlock'
DARK = 'BasaltBlock'
SOIL = 'DirtBlock'
FLOWERS = 'AzureBotanicalBlock'
LIGHT = 'AzureLightingBlock'
STAIR = 'AzureStairBlock'
PATH_FLOORS = {MARBLE, PAVING, DARK}


def garden():
    plan = {}

    def put(x, y, z, key, data=None, role='terrace'):
        p = (x, y, z)
        if p in plan:
            raise ValueError(f'Conflicting garden placements at {p}')
        cell = dict(key=key)
        if data is not None:
            cell.update(f='detail', d=data)
        plan[p] = (role, cell)

    # The axis passes between the two door cells. The last four rows spread out
    # towards both existing stair throats, where R13's foundation is already y=0.
    for z in range(-20, 0):
        width = {-7: 8, -6: 10, -5: 14, -4: 18, -3: 18, -2: 18, -1: 18}.get(z, 6)
        xmin, xmax = 20 - width // 2, 19 + width // 2
        for x in range(xmin, xmax + 1):
            if z == -20:
                put(x, 0, z, STAIR, 8, 'approachStair')
            elif x in (xmin, xmax) or z == -1 and x in (13, 14, 25, 26):
                put(x, 0, z, MARBLE)
            elif z in (-17, -13, -9, -5, -2) and (x in (18, 21) or z in (-5, -2) and x % 3 == 0):
                put(x, 0, z, DARK)
            else:
                put(x, 0, z, PAVING)

    # Two clipped-corner flower beds. The porcelain troughs run lengthwise;
    # the pink and cream blooms surround smaller blue and green accents.
    for z in range(-17, -7):
        lo, hi = (11, 15) if z in (-17, -8) else (10, 16)
        for x in range(lo, hi + 1):
            border = x in (lo, hi) or z in (-17, -8)
            key = MARBLE if border else SOIL
            for side in (x, 39 - x):
                put(side, 0, z, key, role='plantingBorder' if border else 'plantingSoil')
    planted = (
        (12,-16,0), (13,-16,4), (14,-16,1),
        (11,-15,6), (12,-15,0), (14,-15,0), (15,-15,4),
        (12,-14,1), (13,-14,0), (14,-14,1),
        (11,-13,4), (12,-13,0), (14,-13,0), (15,-13,1),
        (12,-12,1), (13,-12,4), (14,-12,1),
        (11,-11,6), (12,-11,0), (14,-11,0), (15,-11,4),
        (12,-10,0), (13,-10,1), (14,-10,1),
        (12,-9,4), (13,-9,0), (14,-9,1),
    )
    for x, z, form in planted:
        put(x, 1, z, FLOWERS, form * 8 + 1, 'flower')
        put(39 - x, 1, z, FLOWERS, form * 8 + 7, 'flower')

    # Low existing lantern models echo the lamps beside the palace staircases.
    for x, z in ((17, -18), (16, -15), (16, -9), (11, -3)):
        for side in (x, 39 - x):
            put(side, 1, z, LIGHT, 56, 'lantern')
    return plan


def verify(plan, palace, helpers):
    source = runpy.run_path(str(ROOT / 'scripts/New-AzurePalaceInterior.py'))
    original = {tuple(c[axis] for axis in 'xyz'): {k: v for k, v in c.items() if k not in 'xyz'} for c in palace['cells']}
    reserved = set(original)
    reserved.update((x, y + 1, z) for (x, y, z), c in original.items() if c.get('f') == 'door')
    if plan.keys() & reserved or any(z >= 0 or y < 0 for x, y, z in plan):
        raise ValueError('The garden must write only into the space in front of the base palace')
    for (x, y, z), (role, cell) in plan.items():
        if y == 1:
            below = plan.get((x, y - 1, z), ('', {}))[1].get('key')
            if below not in PATH_FLOORS | {SOIL}:
                raise ValueError(f'Unsupported {role} at {(x, y, z)}')
        mirror = plan.get((39 - x, y, z))
        expected = cell
        if cell['key'] == FLOWERS:
            data = cell['d']
            expected = {**cell, 'd': ((data & ~3) | ((-data) & 3)) ^ 4}
        if mirror != (role, expected):
            raise ValueError(f'Incorrect paired cell at {(x, y, z)}')
    # A flat original ground strip outside the approach is assumed for this
    # walking fixture. Do not put it into the blueprint itself.
    walk = dict(original)
    walk.update({p: dict(key=MARBLE) if cell['key'] in PATH_FLOORS else cell for p, (_, cell) in plan.items()})
    for x in range(17, 23):
        walk[(x, -1, -21)] = dict(key=MARBLE)
    reach = source['reachable'](walk, (20, -1, -21), helpers['DIRECTIONS'])
    route = [(x, 0, z) for z in range(-19, 0) for x in range(18, 22)]
    route += [(x, 0, 0) for x in (14, 15, 25, 26)]
    route += [(x, 1, 1) for x in (14, 15, 25, 26)]
    route += [(19, 3, 7), (20, 3, 7)]
    if set(route) - reach:
        raise ValueError(f'Unreachable approach points: {sorted(set(route) - reach)}')
    return original, dict(clearRoutePoints=len(route), reachedDoorThresholds=2, joinedStairFeet=2)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=ROOT / 'blueprints/azure-palace/r14')
    parser.add_argument('--combined-review', type=Path, help='Optional offline-only palace and garden geometry')
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    helpers = runpy.run_path(str(ROOT/'scripts/New-AzurePalace.py'))
    palace = json.loads(PALACE.read_bytes())
    if tuple(palace['placementAnchor'][axis] for axis in 'xyz') != DATUM or helpers['DATUM'] != DATUM:
        raise ValueError('R13 and the module must share the same anchor')
    plan = garden()
    original, checks = verify(plan, palace, helpers)
    module = helpers['make_file'](args.output/'azure-palace-r14-front-garden.json',
                                  '蔚蓝童话宫殿 · R14 正门花庭（需 1.15.8）', plan)
    manifest = dict(requires='荒野探险家 1.15.8', compatiblePalace='R13',
                    palaceSha256=hashlib.sha256(PALACE.read_bytes()).hexdigest(),
                    placementAnchor=DATUM, facing='-Z', clearObstructions=False,
                    module=module, checks=checks,
                    components=dict(flowers=sum(role=='flower' for role,_ in plan.values()),
                                    lanterns=sum(role=='lantern' for role,_ in plan.values())))
    (args.output/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n', encoding='utf-8', newline='\n')
    if args.combined_review:
        args.combined_review.parent.mkdir(parents=True, exist_ok=True)
        combined = {p: ('palace', c) for p, c in original.items()}
        combined.update(plan)
        helpers['make_file'](args.combined_review, '蔚蓝童话宫殿与正门花庭 · 离线校验', combined)
    print(json.dumps(manifest,ensure_ascii=False))


if __name__ == '__main__':
    main()
