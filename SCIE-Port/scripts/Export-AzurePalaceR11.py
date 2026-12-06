"""Refine R10 room details and require every palace bookshelf to face an accessible aisle."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT / 'blueprints/azure-palace/r10/azure-fairy-palace-r10.json'
FRONT = ((0, -1), (-1, 0), (0, 1), (1, 0))


def is_shelf(cell):
    return cell['key'] == 'BookshelfBlock' or cell['key'] == 'AzureCabinetryBlock' and cell['d'] >> 3 in (8, 9)


def expected_front(x, y, z):
    if x < 16:
        return (1, 0)  # Rose Tower tea room.
    if z <= 22:
        return (-1, 0)  # East wall of the shared hall.
    if z == 37 and y in (11, 12):
        return (0, -1)  # Bookshelves against the library's rear wall.
    return (1, 0) if x < 34 else (-1, 0)


def audit_shelves(cells, reachable):
    shelves = {p: c for p, c in cells.items() if is_shelf(c)}
    audited = []
    for (x, y, z), cell in sorted(shelves.items()):
        facing = FRONT[cell['d'] & 3]
        if facing != expected_front(x, y, z):
            raise ValueError(f'Spines at {(x, y, z)} face {facing}, away from the intended aisle')
        dx, dz = facing
        foot = y
        while (x, foot - 1, z) in shelves:
            foot -= 1
        stand = (x + dx, foot - 1, z + dz)
        if stand not in reachable or (x + dx, y, z + dz) in shelves:
            raise ValueError(f'Bookshelf face at {(x, y, z)} is blocked from the aisle')
        audited.append(dict(xyz=(x, y, z), key=cell['key'], data=cell['d'], frontXZ=facing, aisleFloor=stand))
    return audited


def build():
    r10 = runpy.run_path(str(ROOT / 'scripts/Export-AzurePalaceR10.py'))
    interior, _ = r10['build']()
    baseline = {tuple(c[axis] for axis in 'xyz'): {k: v for k, v in c.items() if k not in 'xyz'}
                for c in json.loads(BASE.read_bytes())['cells']}
    if baseline != {p: c for p, (_, c) in interior.palace.cells.items()}:
        raise ValueError('The generated baseline differs from the published R10')
    reserved = interior.display_cells().keys() - baseline.keys()
    reserved |= {(x, y + 1, z) for (x, y, z), c in baseline.items() if c.get('f') == 'door'}
    changes = {}

    def edit(point, value, room, purpose, old_key=None):
        current = interior.cell(point)
        if point in changes or point in reserved or (current or {}).get('key') != old_key:
            raise ValueError(f'{room}: unexpected old value at {point}: {current}')
        interior.edit(point, value, room, purpose)
        changes[point] = dict(xyz=point, room=room, purpose=purpose, old=current, new=value)

    def move(old, new, key, room, purpose, data=None):
        value = dict(baseline[old])
        if data is not None:
            value['d'] = data
        edit(old, None, room, purpose, key)
        edit(new, value, room, purpose)

    def carpet(x, y, z, color, room, purpose):
        edit((x, y, z), dict(key='CarpetBlock', f='carpet', d=color), room, purpose)

    # This short shelf stood directly in front of the lower half of the royal cabinet.
    move((30, 4, 34), (29, 4, 33), 'BookshelfBlock', 'K1', '矮书架移到同侧实墙')

    # Use the free feet cells beside the reading chair and desk.
    for x in (33, 35):
        carpet(x, 11, 35, 3, 'K2', '阅读席蓝金毯')
        carpet(x, 11, 36, 5, 'K2', '阅读席蓝金毯')

    # The central step-in and the desk access stay walkable on the low carpet.
    for x, z, color in ((34, 34, 5), (33, 35, 5), (34, 35, 3), (35, 35, 5)):
        carpet(x, 25, z, color, 'K4', '望远镜前的蓝金定位毯')

    for old, new, data in (
        ((3, 4, 33), (5, 4, 34), 32),
        ((3, 4, 34), (6, 4, 34), 0),
        ((4, 4, 35), (6, 4, 35), 48),
        ((13, 4, 33), (10, 4, 34), 8),
        ((13, 4, 34), (11, 4, 34), 48),
        ((12, 4, 35), (11, 4, 35), 32),
    ):
        move(old, new, 'AzureBotanicalBlock', 'R1', '沿中间通道重组花钵与花槽', data)
    for old_x, new_x in ((4, 6), (12, 10)):
        if baseline.get((new_x, 10, 34), {}).get('key') != 'PlanksBlock':
            raise ValueError(f'Missing solid ceiling above basket at {new_x},34')
        move((old_x, 7, 35), (new_x, 7, 34), 'AzureBotanicalBlock', 'R1', '吊篮移至花槽上方')
        for y in (8, 9):
            move((old_x, y, 35), (new_x, y, 34), 'AzureLightingBlock', 'R1', '沿顶板重接两节吊链')
    edit((2, 4, 29), dict(key='AzureBotanicalBlock', f='detail', d=48), 'R1', '水槽与花艺台旁的暖房蕨')
    # Ease the wall pattern near the entrance and side work area while keeping the rear window accents.
    for p in ((8, 6, 25), (13, 6, 26), (1, 6, 29), (1, 6, 32), (15, 6, 33)):
        old = baseline[p]
        if old['d'] // 8 != 11:
            raise ValueError(f'Expected rose trim at {p}')
        edit(p, None, 'R1', '腾退入口与两侧重复护墙浮雕', 'AzureCabinetryBlock')

    source = runpy.run_path(str(ROOT / 'scripts/New-AzurePalaceInterior.py'))
    cloth = {p: item for p, item in interior.palace.cells.items()
             if item[1]['key'] == 'AzureCanopyBlock' and item[1]['d'] >> 3 >= 5}
    for p in cloth:
        del interior.palace.cells[p]
    try:
        interior.verify()
        display = interior.display_cells()
        reachable = source['reachable'](display, (14, 0, 0), interior.geometry['DIRECTIONS'])
        shelf_audit = audit_shelves(display, reachable)
        detail_stands = ((3, 3, 28), (3, 3, 29), (8, 3, 34), (8, 3, 36),
                         (34, 10, 34), (33, 10, 35), (35, 10, 35),
                         (34, 24, 35), (35, 24, 35), (36, 24, 34))
        if set(detail_stands) - reachable:
            raise ValueError(f'New furnishings block the room route: {set(detail_stands) - reachable}')
    finally:
        interior.palace.cells.update(cloth)
    actual = {p for p in baseline.keys() | interior.palace.cells.keys() if interior.cell(p) != baseline.get(p)}
    if actual != changes.keys() or len(interior.palace.cells) > 10000:
        raise ValueError('The revision differs from the operation list or is too large for the catalog')
    return interior, changes, shelf_audit


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=ROOT / 'blueprints/azure-palace/r11')
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    interior, changes, audit = build()
    make = interior.geometry['make_file']
    new_cells = {p: interior.palace.cells[p] for p, op in changes.items() if op['old'] is None}
    whole = make(args.output / 'azure-fairy-palace-r11.json',
                 '蔚蓝童话宫殿 · R11 藏书室与花房（需 1.15.7）', interior.palace.cells)
    delta = make(args.output / 'azure-palace-r10-to-r11-additions.json',
                 '蔚蓝童话宫殿 · R10 至 R11 空格增量（需 1.15.7）', new_cells)
    manifest = dict(baseline='R10', baselineSha256=hashlib.sha256(BASE.read_bytes()).hexdigest(),
                    requires='荒野探险家 1.15.7', placementAnchor=[20, 0, -2], clearObstructions=False,
                    whole=whole, additions=delta, operations=list(changes.values()),
                    shelves=audit, checks=interior.verify_result)
    (args.output / 'manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + '\n',
                                               encoding='utf-8', newline='\n')
    print(json.dumps(dict(whole=whole, delta=delta, remove=len(changes) - len(new_cells),
                          shelves=len(audit)), ensure_ascii=False))


if __name__ == '__main__':
    main()
