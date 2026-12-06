"""Refine the R12 gallery and sky lounge at the shared palace anchor."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT / 'blueprints/azure-palace/r12/azure-fairy-palace-r12.json'
LAMP = 'AzureLightingBlock'
STONE = 'AzureStoneworkBlock'
CARPET = 'CarpetBlock'
SALON = 'AzureSalonBlock'
WALL_BACK = ((0, 1), (1, 0), (0, -1), (-1, 0))
GALLERY_LIGHTS = (
    (13, 13, 8, 2), (27, 13, 8, 2),
    (9, 13, 13, 3), (31, 13, 13, 1),
    (20, 13, 21, 0),
    (12, 13, 24, 1), (31, 13, 24, 3),
)
# HomeSeatRules.Position gives the two mirrored end seats X=21.66 and X=23.34.
# The eye height is the review camera's seated offset above the .56 seat surface.
VIEWS = dict(knowledgeEntry=(27.5, 16.62, 29.5), roseEntry=(17.5, 16.62, 29.5),
             roseSideSeat=(21.66, 16.54, 28.58), knowledgeSideSeat=(23.34, 16.54, 28.58),
             curtainStand=(22.5, 16.62, 29.5))


def detail(key, data):
    return dict(key=key, f='detail', d=data)


def build():
    r12 = runpy.run_path(str(ROOT / 'scripts/Export-AzurePalaceR12.py'))
    r11 = runpy.run_path(str(ROOT / 'scripts/Export-AzurePalaceR11.py'))
    source = runpy.run_path(str(ROOT / 'scripts/New-AzurePalaceInterior.py'))
    interior, _ = r12['build']()
    baseline = {tuple(c[axis] for axis in 'xyz'): {k: v for k, v in c.items() if k not in 'xyz'}
                for c in json.loads(BASE.read_bytes())['cells']}
    if baseline != {p: c for p, (_, c) in interior.palace.cells.items()}:
        raise ValueError('The generated baseline differs from the published R12')

    reserved = interior.display_cells().keys() - baseline.keys()
    reserved |= {(x, y + 1, z) for (x, y, z), c in baseline.items() if c.get('f') == 'door'}
    changes = {}

    def edit(p, value, room, purpose, old_key=None, old_data=None):
        old = baseline.get(p)
        if p in reserved or p in changes or (old or {}).get('key') != old_key or (old or {}).get('d') != old_data:
            raise ValueError(f'{room}: unexpected original content at {p}: {old}')
        interior.edit(p, value, room, purpose)
        changes[p] = dict(xyz=p, room=room, purpose=purpose, old=old, new=value)

    def wall_lamp(x, y, z, rotation, room, old_key=None, old_data=None):
        dx, dz = WALL_BACK[rotation]
        backing = baseline.get((x + dx, y, z + dz), {})
        if backing.get('key') not in ('MarbleBlock', 'PlanksBlock') and not (
            backing.get('key') == STONE and backing.get('d', 0) >> 3 in (7, 8, 9, 10, 11)
        ):
            raise ValueError(f'Missing full wall behind lamp at {(x, y, z)}')
        edit((x, y, z), detail(LAMP, 32 | rotation), room, '皇家壁灯贴实墙', old_key, old_data)

    old_rug_edges = [(x, 15, 29) for x in (19, 20, 21, 23, 24, 25)]
    old_rug_edges += [(x, 15, 30) for x in (19, 25)] + [(x, 15, 31) for x in (19, 20, 24, 25)]
    for point in old_rug_edges:
        edit(point, None, 'B', '腾出两塔通带并收齐观景毯轮廓', CARPET, 5)
    for x, former in ((21, 72), (22, 80), (23, 76)):
        edit((x, 15, 31), dict(key=CARPET, f='carpet', d=3), 'B', '旧沙发位接入观景毯', SALON, former)
        # A half turn swaps the world-space ends, including the mirrored armrest.
        edit((44 - x, 15, 28), detail(SALON, former | 2), 'B', '三格沙发转向无帘的背面主窗')
    for x in (20, 24):
        edit((x, 15, 30), dict(key=CARPET, f='carpet', d=5), 'B', '蓝毯两侧描金', CARPET, 3)
    edit((22, 15, 30), dict(key=CARPET, f='carpet', d=3), 'B', '拼合正对主窗的蓝毯', SALON, 96)
    edit((24, 15, 28), detail(SALON, 96), 'B', '茶桌移到沙发侧手边')
    edit((22, 15, 27), None, 'B', '疏开前窗的开帘视线', SALON, 104)
    edit((20, 15, 27), detail(SALON, 104), 'B', '花几移到两窗之间的窗垛')
    for x in (20, 25):
        edit((x, 15, 28), detail(LAMP, 48), 'B', '茶座旁的蓝晶低灯')

    edit((18, 18, 28), None, 'B', '腾退旧高位壁灯', LAMP, 35)
    edit((26, 18, 28), None, 'B', '腾退旧高位壁灯', LAMP, 33)
    wall_lamp(18, 17, 28, 3, 'B')
    wall_lamp(26, 17, 28, 1, 'B', 'AzureCabinetryBlock', 81)
    for x, y, z, rotation in GALLERY_LIGHTS:
        wall_lamp(x, y, z, rotation, 'H2')

    # Old interaction coordinates are replaced with standing points for the new layout.
    interior.stands.pop((22, 15, 30), None)
    for x in (21, 23):
        interior.stands.pop((x, 15, 31), None)
        interior.stands[(x, 15, 28)] = {(x, 14, 29)}
    interior.stands[(24, 15, 28)] = {(24, 14, 29)}
    cloth = {p: entry for p, entry in interior.palace.cells.items()
             if entry[1]['key'] == 'AzureCanopyBlock' and entry[1]['d'] >> 3 >= 5}
    for p in cloth:
        del interior.palace.cells[p]
    try:
        interior.verify()
        display = interior.display_cells()
        reached = source['reachable'](display, (22, 14, 29), interior.geometry['DIRECTIONS'])
        r11['audit_shelves'](display, reached)
        crossing = [(x, 14, 29) for x in range(16, 29)]
        stands = [(22, 14, 29), (24, 14, 29), (21, 14, 29), (23, 14, 29), (22, 14, 31)]
        exits = [(8, 10, 28), (34, 10, 28), (20, 10, 8), (20, 10, 18)]
        gallery = [(x, y - 3, z) for x, y, z, _ in GALLERY_LIGHTS]
        required = set(crossing + stands + exits + gallery)
        if required - reached:
            raise ValueError(f'Missing lounge or gallery route: {sorted(required - reached)}')
        for x, y, z in crossing:
            if (x, y + 1, z) in display or (x, y + 2, z) in display:
                raise ValueError(f'Crossing at Z29 needs two clear blocks: {(x, y, z)}')
        interior.verify_result.update(clearCrossing=crossing, viewStands=stands, exits=exits, galleryLightStands=gallery)
    finally:
        interior.palace.cells.update(cloth)
    actual = {p for p in baseline.keys() | interior.palace.cells.keys() if interior.cell(p) != baseline.get(p)}
    if actual != changes.keys() or len(interior.palace.cells) != len(baseline) or len(baseline) > 10000:
        raise ValueError('The layout must match the operation list and the catalog limit')
    return interior, changes


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=ROOT / 'blueprints/azure-palace/r13')
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    interior, changes = build()
    make = interior.geometry['make_file']
    additions = {p: interior.palace.cells[p] for p, change in changes.items() if change['old'] is None}
    whole = make(args.output / 'azure-fairy-palace-r13.json',
                 '蔚蓝童话宫殿 · R13 环廊与空中客厅（需 1.15.8）', interior.palace.cells)
    delta = make(args.output / 'azure-palace-r12-to-r13-additions.json',
                 '蔚蓝童话宫殿 · R12 至 R13 空格增量（需 1.15.8）', additions)
    manifest = dict(baseline='R12', baselineSha256=hashlib.sha256(BASE.read_bytes()).hexdigest(),
                    requires='荒野探险家 1.15.8', placementAnchor=[20, 0, -2], clearObstructions=False,
                    whole=whole, additions=delta, operations=list(changes.values()),
                    views=VIEWS, checks=interior.verify_result)
    (args.output / 'manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + '\n',
                                               encoding='utf-8', newline='\n')
    print(json.dumps(dict(whole=whole, delta=delta, operations=len(changes)), ensure_ascii=False))


if __name__ == '__main__':
    main()
