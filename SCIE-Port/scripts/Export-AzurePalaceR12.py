"""Arrange dense flower beds in the R11 greenhouse without changing its structure."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT / 'blueprints/azure-palace/r11/azure-fairy-palace-r11.json'
PLANT = 'AzureBotanicalBlock'


def build():
    r11 = runpy.run_path(str(ROOT / 'scripts/Export-AzurePalaceR11.py'))
    interior, _, _ = r11['build']()
    raw = BASE.read_bytes()
    baseline = {tuple(c[axis] for axis in 'xyz'): {k: v for k, v in c.items() if k not in 'xyz'}
                for c in json.loads(raw)['cells']}
    if baseline != {p: c for p, (_, c) in interior.palace.cells.items()}:
        raise ValueError('The generated baseline differs from the published R11')
    original = interior.display_cells()
    changes = {}

    def edit(p, variant, purpose, old_data=None, rotation=0):
        old = original.get(p)
        expected = None if old_data is None else dict(key=PLANT, f='detail', d=old_data)
        if old != expected or p in changes:
            raise ValueError(f'Unexpected greenhouse furnishing at {p}: {old}')
        if interior.cell((p[0], p[1] - 1, p[2])) != dict(key='MarbleBlock'):
            raise ValueError(f'Missing greenhouse floor below {p}')
        new = None if variant is None else dict(key=PLANT, f='detail', d=variant * 8 + rotation)
        interior.edit(p, new, 'R1', purpose)
        changes[p] = dict(xyz=p, purpose=purpose, old=old, new=new)

    for old, data, dest, variant in (
        ((6, 4, 37), 8, (5, 4, 35), 1),
        ((10, 4, 37), 8, (10, 4, 35), 0),
        ((12, 4, 37), 0, (10, 4, 36), 1),
    ):
        edit(old, None, '挪入连续花床', data)
        edit(dest, variant, '沿花床长边接入成簇花槽', rotation=1)
    edit((6, 4, 35), 4, '左花床蓝紫绣球', 48)
    edit((11, 4, 34), None, '把绣球移到右侧花床入口', 48)
    edit((10, 4, 33), 4, '右花床入口蓝紫绣球')
    for point, data in (((3, 6, 36), 88), ((5, 6, 37), 88), ((11, 6, 37), 88)):
        old = original[point]
        if old != dict(key='AzureCabinetryBlock', f='detail', d=data):
            raise ValueError(f'Unexpected trim value at {point}: {old}')
        interior.edit(point, None, 'R1', '将墙面饰件的格数移给花床')
        changes[point] = dict(xyz=point, purpose='清出墙面浮雕', old=old, new=None)
    for point, variant in (((5, 4, 32), 1), ((5, 4, 33), 0), ((10, 4, 32), 0)):
        edit(point, variant, '向楼梯前延长连排花槽', rotation=1)
    edit((8, 4, 37), 1, '窗下奶油玫瑰', 0)
    edit((5, 4, 36), 0, '花槽长轴与花床对齐', 0, rotation=1)
    edit((10, 4, 34), 1, '花槽长轴与花床对齐', 8, rotation=1)

    cloth = {p: item for p, item in interior.palace.cells.items()
             if item[1]['key'] == 'AzureCanopyBlock' and item[1]['d'] >> 3 >= 5}
    for p in cloth:
        del interior.palace.cells[p]
    try:
        interior.verify()
        display = interior.display_cells()
        reachable = runpy.run_path(str(ROOT / 'scripts/New-AzurePalaceInterior.py'))['reachable'](
            display, (14, 0, 0), interior.geometry['DIRECTIONS'])
        r11['audit_shelves'](display, reachable)
        for stand in ((3, 3, 27), (3, 3, 28), (8, 3, 34), (8, 3, 35), (8, 3, 36), (9, 3, 37)):
            if stand not in reachable:
                raise ValueError(f'New flower beds block route at {stand}')
    finally:
        interior.palace.cells.update(cloth)
    if len(interior.palace.cells) != len(baseline) or len(baseline) > 10000:
        raise ValueError('Expected equal-size whole blueprint within the digital catalog limit')
    return interior, changes


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=ROOT / 'blueprints/azure-palace/r12')
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    interior, changes = build()
    make = interior.geometry['make_file']
    new = {p: interior.palace.cells[p] for p, operation in changes.items() if operation['old'] is None}
    whole = make(args.output / 'azure-fairy-palace-r12.json',
                 '蔚蓝童话宫殿 · R12 盛花暖房（需 1.15.8）', interior.palace.cells)
    delta = make(args.output / 'azure-palace-r11-to-r12-additions.json',
                 '蔚蓝童话宫殿 · R11 至 R12 花房空格增量（需 1.15.8）', new)
    manifest = dict(baseline='R11', baselineSha256=hashlib.sha256(BASE.read_bytes()).hexdigest(),
                    requires='荒野探险家 1.15.8', placementAnchor=[20, 0, -2], clearObstructions=False,
                    whole=whole, additions=delta, operations=list(changes.values()), checks=interior.verify_result)
    (args.output / 'manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + '\n',
                                               encoding='utf-8', newline='\n')
    print(json.dumps(dict(whole=whole, delta=delta), ensure_ascii=False))


if __name__ == '__main__':
    main()
