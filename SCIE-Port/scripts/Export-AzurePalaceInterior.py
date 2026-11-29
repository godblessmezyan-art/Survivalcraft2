"""Export the R8 palace and an addition-only upgrade for an existing R7 palace."""

import argparse
import json
from pathlib import Path
import runpy


HERE = Path(__file__).resolve().parent


def read_positions(path, origin, datum):
    """Compare exported coordinates in R7 palace space, after normalization."""
    payload = json.loads(path.read_bytes())
    if tuple(payload['placementAnchor'][a] + n for a, n in zip('xyz', origin)) != tuple(datum):
        raise ValueError(f'Placement anchor changed in {path.name}')
    positions = {}
    for cell in payload['cells']:
        p = tuple(cell[a] + n for a, n in zip('xyz', origin))
        if p in positions:
            raise ValueError(f'Duplicate position {p} in {path.name}')
        positions[p] = {k: v for k, v in cell.items() if k not in 'xyz'}
    return positions


def cell_label(cell):
    if cell is None:
        return '留空'
    return f"`{cell['key']}` DATA {cell.get('d', 0)}"


def write_upgrade_table(path, plan, existing):
    lines = [
        '# 蔚蓝童话宫殿 · R7 旧格处理表',
        '',
        '适用于已经建好的 R7。按场地原落点、旋转、镜像和高度换算坐标。'
        '表中坐标为 R7 默认朝向下的宫殿坐标。先核对旧方块及朝向，玩家自行改过的位置逐格判断。',
        '',
        '先根据表格腾退或替换旧格，再以原落点载入空格增量。施工预览关闭「清障」。'
        '清障会处理整段蓝图包围盒内的旧建筑。',
        '',
        '最后正常摆放需要库存实体的家具。衣柜上格由摆放操作派生。'
        '已手动摆过的家具先核对位置和朝向。',
        '',
        '| 房间 | 坐标 XYZ | R7 旧格 | R8 目标 | 用途 |',
        '| --- | --- | --- | --- | --- |',
    ]
    for row in sorted(existing, key=lambda r: (r['room'], r['xyz'][1], r['xyz'][2], r['xyz'][0])):
        coordinate = ','.join(map(str, row['xyz']))
        lines.append(f"| {row['room']} | `({coordinate})` | {cell_label(row['baseline'])} | "
                     f"{cell_label(row['value'])} | {row['label']} |")
    lines.extend(('', '## 功能家具', '',
                  '| 房间 | 根格 XYZ | 方块与 DATA | 预留上格 XYZ |',
                  '| --- | --- | --- | --- |'))
    for row in plan['manualRoots']:
        point = ','.join(map(str, row['xyz']))
        upper = '`(' + ','.join(map(str, row['derived'])) + ')`' if 'derived' in row else '—'
        lines.append(f"| {row['room']} | `({point})` | {cell_label(row)} | {upper} |")
    path.write_bytes(('\n'.join(lines) + '\n').encode('utf-8'))


def export(output):
    source = runpy.run_path(str(HERE / 'New-AzurePalaceInterior.py'))
    design = json.loads(source['DEFAULT_OUTPUT'].read_bytes())
    palace = source['compose']()
    if json.loads(json.dumps(palace.result())) != design:
        raise ValueError('Step 4 coordinate file differs from the composed palace')

    cells = palace.palace.cells
    additions = {}
    existing = []
    for row in design['operations']:
        p = tuple(row['xyz'])
        if row['baseline'] is None:
            additions[p] = cells[p]
        else:
            existing.append(row)

    before = palace.original
    native_upper_halves = {(x, y+1, z) for (x,y,z), cell in before.items() if cell.get('f') == 'door'}
    if set(additions) & (before.keys() | native_upper_halves):
        raise ValueError('The addition-only blueprint targets an occupied R7 cell')

    output.mkdir(parents=True, exist_ok=True)
    make_file = palace.geometry['make_file']
    whole = make_file(output/'azure-fairy-palace-r8.json', '蔚蓝童话宫殿 · R8 完整室内（荒野探险家 1.15.0）', cells)
    delta = make_file(output/'azure-palace-r7-interior-additions.json', '蔚蓝童话宫殿 · R7 室内空格增量', additions)
    datum = design['placementAnchor']
    whole_cells = read_positions(output/whole['file'], whole['origin'], datum)
    delta_cells = read_positions(output/delta['file'], delta['origin'], datum)
    if whole_cells != {p: cell for p, (_, cell) in cells.items()}:
        raise ValueError('Integrated blueprint differs from the composed palace')
    if delta_cells != {p: cell for p, (_, cell) in additions.items()}:
        raise ValueError('Addition-only blueprint differs from the R7 vacant cells')

    upgraded = dict(before)
    upgraded.update(delta_cells)
    for row in existing:
        p = tuple(row['xyz'])
        if upgraded.get(p) != row['baseline']:
            raise ValueError(f'Unexpected R7 cell at {p}')
        if row['value'] is None:
            del upgraded[p]
        else:
            upgraded[p] = row['value']
    if upgraded != whole_cells:
        raise ValueError('The vacant-cell blueprint and old-cell instructions do not reconstruct R8')
    for row in design['manualRoots']:
        if tuple(row['xyz']) in whole_cells or ('derived' in row and tuple(row['derived']) in whole_cells):
            raise ValueError('An inventory furniture position is occupied by the integrated blueprint')

    removed = sum(row['value'] is None for row in existing)
    manifest = {
        'revision': 'R8', 'requires': '荒野探险家 1.15.0',
        'r7Sha256': design['inputs'][source['R7'].name], 'facing': '-Z', 'datum': datum,
        'whole': whole, 'vacantCellAdditions': delta,
        'oldCells': {'remove': removed, 'replace': len(existing) - removed, 'guide': 'upgrade-r7-to-r8.md'},
        'manualRoots': len(design['manualRoots']),
    }
    (output/'interior-r8-manifest.json').write_bytes((json.dumps(manifest, ensure_ascii=False, indent=2)+'\n').encode('utf-8'))
    write_upgrade_table(output/'upgrade-r7-to-r8.md', design, existing)
    print(f"R8: {whole['cells']} roots. R7 upgrade: {delta['cells']} additions, "
          f"{removed} removals, {len(existing)-removed} replacements.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=HERE.parent/'blueprints'/'azure-palace')
    export(parser.parse_args().output)


if __name__ == '__main__':
    main()
