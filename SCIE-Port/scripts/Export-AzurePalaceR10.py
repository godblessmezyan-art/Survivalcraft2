"""Refine R9's reception, dining area and curtain runs using the existing palace datum."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT / 'blueprints/azure-palace/royal-interiors/azure-fairy-palace-r9.json'
CURTAIN = 'AzureCanopyBlock'


def build():
    previous = runpy.run_path(str(ROOT / 'scripts/Export-AzureRoyalInteriors.py'))
    interior, _, _ = previous['build']()
    baseline = {tuple(c[axis] for axis in 'xyz'): {k: v for k, v in c.items() if k not in 'xyz'}
                for c in json.loads(BASE.read_bytes())['cells']}
    if baseline != {p: c for p, (_, c) in interior.palace.cells.items()}:
        raise ValueError('The existing generator differs from the published R9')
    original = dict(interior.display_cells())
    reserved = original.keys() - baseline.keys()
    reserved |= {(x, y + 1, z) for (x, y, z), c in baseline.items() if c.get('f') == 'door'}
    changes = {}

    def edit(p, value, room, purpose, old_key=None):
        current = interior.cell(p)
        if p in changes or p in reserved or (current or {}).get('key') != old_key:
            raise ValueError(f'{room}: unexpected value at {p}: {current}')
        interior.edit(p, value, room, purpose)
        changes[p] = dict(xyz=p, room=room, purpose=purpose, old=current, new=value)

    def detail(key, data):
        return dict(key=key, f='detail', d=data)

    def panel(room, top, orientation, pink=False, lower=True, top_over=None):
        x, y, z = top
        rotation = orientation & 3
        dx, dz = ((0, 1), (1, 0), (0, -1), (-1, 0))[rotation]
        if baseline.get((x + dx, y, z + dz), {}).get('key') != 'AzureGlazingBlock':
            raise ValueError(f'{room}: expected window behind curtain {top}')
        edit(top, detail(CURTAIN, (56 if pink else 40) | orientation), room, '窗帘上段', top_over)
        edit((x, y - 1, z), detail(CURTAIN, (96 if pink else 88) | orientation), room, '窗帘中段')
        if lower:
            edit((x, y - 2, z), detail(CURTAIN, (64 if pink else 48) | orientation), room, '窗帘下段')

    # Keep the standing gap between the kitchen counter and the dining group open.
    for z in range(16, 20):
        for x in range(12, 16):
            p = (x, 4, z)
            if p not in original:
                color = 5 if x in (12, 15) or z in (16, 19) else 3
                edit(p, dict(key='CarpetBlock', f='carpet', d=color), 'H1', '蓝金餐区毯边')

    panel('H1', (9, 6, 10), 3)
    panel('H1', (9, 6, 18), 3, lower=False)  # Manual counter occupies the sill row.
    panel('H1', (31, 6, 10), 5)
    panel('H1', (31, 6, 14), 5, lower=False)  # Existing bookcase.
    panel('H1', (31, 6, 19), 1, lower=False)  # Existing floral end table.

    for x, orientation, lamp_rotation in ((18, 6, 3), (26, 2, 1)):
        # Shift the two existing wall lights onto the side piers above the new panels.
        edit((x, 18, 28), detail('AzureLightingBlock', 32 | lamp_rotation), 'B', '观景厅壁灯移至侧柱')
        panel('B', (x, 17, 27), orientation, top_over='AzureLightingBlock')
    panel('B', (19, 17, 31), 4, lower=False)
    panel('B', (25, 17, 31), 0, lower=False)
    panel('B', (22, 17, 27), 2, lower=False)  # Centre pane above the floral table.

    panel('K3', (34, 20, 25), 2)
    panel('R2', (8, 13, 25), 2, pink=True, top_over='AzureCabinetryBlock')
    panel('R4', (8, 27, 37), 4, pink=True, lower=False)

    # The window fabric has no walking collision. Verify the structure and all existing
    # manual furniture envelopes and navigation goals with the cloth cells omitted.
    curtains = {p: entry for p, entry in interior.palace.cells.items()
                if entry[1]['key'] == CURTAIN and entry[1]['d'] >> 3 in (5, 6, 7, 8, 9, 10, 11, 12)}
    for p in curtains:
        del interior.palace.cells[p]
    interior.verify()
    interior.palace.cells.update(curtains)
    if not baseline.keys() <= interior.palace.cells.keys() or len(interior.palace.cells) > 10000:
        raise ValueError('The integral release must preserve the shell and stay within the digital catalog limit')
    if {p for p in interior.palace.cells if interior.cell(p) != baseline.get(p)} != changes.keys():
        raise ValueError('The revision contains unexpected changes')
    return interior, changes


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=ROOT / 'blueprints/azure-palace/r10')
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    interior, changes = build()
    make = interior.geometry['make_file']
    additions = {p: interior.palace.cells[p] for p, op in changes.items() if op['old'] is None}
    whole = make(args.output / 'azure-fairy-palace-r10.json',
                 '蔚蓝童话宫殿 · R10 开合窗帘（需 1.15.7）', interior.palace.cells)
    delta = make(args.output / 'azure-palace-r9-to-r10-additions.json',
                 '蔚蓝童话宫殿 · R9 至 R10 空格增量（需 1.15.7）', additions)
    manifest = dict(baseline='R9', baselineSha256=hashlib.sha256(BASE.read_bytes()).hexdigest(),
                    requires='荒野探险家 1.15.7', placementAnchor=[20, 0, -2], clearObstructions=False,
                    whole=whole, additions=delta, manualReplacements=[op for op in changes.values() if op['old']],
                    checks=interior.verify_result)
    (args.output / 'manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + '\n',
                                               encoding='utf-8', newline='\n')
    print(json.dumps(dict(whole=whole, delta=delta, replacements=len(manifest['manualReplacements'])),
                     ensure_ascii=False))


if __name__ == '__main__':
    main()
