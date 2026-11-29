"""Compose the full palace interior from the R7 baseline and the three design handoffs."""

import argparse
from collections import deque
import csv
import hashlib
from html import escape
import json
from pathlib import Path
import re
import runpy


ROOT = Path(__file__).resolve().parents[1]
DESIGN = ROOT / 'design/azure-palace'
R7 = ROOT / 'blueprints/azure-palace/azure-fairy-palace.json'
PHASE1 = ROOT / 'docs/AZURE-PALACE-INTERIOR-R7-TARGETS.csv'
PHASE2 = DESIGN / 'interior-samples.v1.json'
PHASE3 = DESIGN / 'interior-components.v1.json'
DEFAULT_OUTPUT = DESIGN / 'interior-layout.v1.json'

ROOMS = {
    'H1': '皇家共享大厅、壁炉客厅及厨房餐厅', 'H2': '皇家二层环廊', 'B': '空中观景客厅',
    'K1': '知识之塔 · 壁炉茶室', 'K2': '知识之塔 · 云天藏书室',
    'K3': '知识之塔 · 蓝金卧室', 'K4': '知识之塔 · 星空观测室',
    'R1': '蔷薇之塔 · 室内花房', 'R2': '蔷薇之塔 · 午后休闲室',
    'R3': '蔷薇之塔 · 蔷薇卧室', 'R4': '蔷薇之塔 · 花冠观景室',
}
FURNITURE = {
    'AzureSalonBlock', 'AzureCabinetryBlock', 'AzureLightingBlock', 'AzureBotanicalBlock',
    'AzureCanopyBlock', 'AzureBedBlock', 'AzureLightingControllerBlock', 'AzureFinialBlock',
    'HomeSinkBlock', 'BookshelfBlock', 'BookPileBlock', 'AncientTelescopeBlock', 'CarpetBlock',
}
FLOORS = {'MarbleBlock', 'PlanksBlock'}
STAIR, STONE, LIGHT = 'AzureStairBlock', 'AzureStoneworkBlock', 'AzureLightingBlock'


def pos(cell):
    return tuple(cell[k] for k in 'xyz')


def sha(path):
    raw = path.read_bytes()
    # The R7 import stays bound to exact bytes. Design handoffs are text files
    # and can be checked out with either Git line-ending convention.
    return hashlib.sha256(raw if path == R7 else raw.replace(b'\r\n', b'\n')).hexdigest()


def detail(key, form, rotation=0, mirror=False):
    return dict(key=key, f='detail', d=form * 8 + rotation + (4 if mirror else 0))


def signature(cell):
    return (cell['key'], cell.get('d', 0)) if cell else None


def r7_palace():
    """Reuse R7's structural metadata and bind it to the checked-in integrated bytes."""
    geometry = runpy.run_path(str(ROOT/'scripts/New-AzurePalace.py'))
    palace = geometry['Palace']()
    for name, args in (('foundations', ()), ('hall', ()), ('tower', (True,)), ('tower', (False,)),
                       ('bridge', ()), ('enclose_hall_links', ())):
        geometry[name](palace, *args)
    source = {pos(c): {k: v for k,v in c.items() if k not in 'xyz'} for c in json.loads(R7.read_bytes())['cells']}
    if {p: c for p, (_, c) in palace.cells.items()} != source:
        raise ValueError('R7 integration data and geometry source differ')
    return palace, geometry, source


def room_for(p):
    x,y,z = p
    if 17 <= x <= 27 and y >= 14 and 26 <= z <= 32:
        return 'B'
    if z <= 23:
        return 'H2' if y >= 10 else 'H1'
    tower = 'K' if x >= 27 else 'R'
    floor = 4 if y >= 24 else 3 if y >= 17 else 2 if y >= 10 else 1
    return tower + str(floor)


def room_module(code, old):
    if old:
        return old[0]
    return {'H1':'10', 'H2':'04', 'B':'05'}.get(code, '08' if code.startswith('K') else '09')


def readable_stands(text):
    for x, y, z in re.findall(r'\((\d+),(\d+),(\d+)\)', text):
        yield int(x), int(y)-1, int(z)


class Interior:
    def __init__(self):
        self.palace, self.geometry, self.original = r7_palace()
        self.explicit_structure = set()
        self.claims = {}
        self.stands = {}
        self.manual = []
        self.verify_result = {}

    def cell(self, p):
        entry = self.palace.cells.get(p)
        return entry[1] if entry else None

    def edit(self, p, new, room, label, structural=False):
        old = self.palace.cells.get(p)
        if old and old[1] == new:
            return
        if old and not structural and old[1]['key'] not in FURNITURE:
            raise ValueError(f'{label} would overwrite R7 structure at {p}: {old}')
        if new and not structural and new['key'] not in FURNITURE:
            raise ValueError(f'{label} is not an interior resource')
        if structural:
            self.explicit_structure.add(p)
        self.claims[p] = (room, label)
        if new is None:
            self.palace.cells.pop(p, None)
        else:
            self.palace.cells[p] = (room_module(room, old), new)

    def apply_planning(self):
        with PHASE1.open(encoding='utf-8-sig', newline='') as stream:
            for r in csv.DictReader(stream):
                action = r['计划动作']
                if action.startswith('预留'):
                    continue
                p = tuple(int(r[k]) for k in 'XYZ')
                expected = (r['R7 原 Key'], int(r['R7 原 DATA'])) if r['R7 原 Key'] else None
                if signature(self.original.get(p)) != expected:
                    raise ValueError(f'Step 1 baseline drift at {p}')
                if action == '仅拆除':
                    # This full stone tile was the old hearth backing, inside the hall.
                    self.edit(p, None, r['区域'], r['目标构件'], structural=p == (31,7,11))
                    continue
                c = dict(key=r['目标材料 Key / 开发项'], f=r['家族'], d=int(r['DATA']))
                self.edit(p, c, r['区域'], r['目标构件'])
                self.stands[p] = set(readable_stands(r['可用站位 XYZ']))

    def apply_samples(self):
        sample = json.loads(PHASE2.read_bytes())
        target_hashes = {sha(PHASE1)}
        rows_lf = PHASE1.read_bytes().replace(b'\r\n', b'\n')
        # Step 2 recorded the original Windows working-copy fingerprint.
        target_hashes.add(hashlib.sha256(rows_lf.replace(b'\n', b'\r\n')).hexdigest())
        if sample['baselineSha256'] != sha(R7) or sample['phase1TargetsSha256'] not in target_hashes:
            raise ValueError('Step 2 was prepared against a different planning baseline')
        for room in sample['samples']:
            for op in room['operations']:
                p = tuple(op['xyz'])
                if signature(self.original.get(p)) != signature(op['original']):
                    raise ValueError(f'Step 2 baseline drift at {p}')
                if op['stageOnly']:
                    continue
                self.edit(p, op['sample'], room['id'], op['label'], structural=p == (31,7,11))
                self.stands.pop(p, None)
            for row in room['interactionStands']:
                self.stands[tuple(row['target'])] = {(x,y-1,z) for x,y,z in row['stands']}
        # Two bedside paths were relocated in step 2. Their former model and lamp
        # sites must not reappear when composing the full-room target table.
        self.edit((31,18,36), None, 'K3', '腾出书桌后方的床侧路线')

    def apply_components(self):
        handoff = json.loads(PHASE3.read_bytes())
        for c in handoff['detailCells']:
            p = tuple(c['xyz'])
            self.edit(p, {k:v for k,v in c.items() if k != 'xyz'}, room_for(p), '1.15.0 宫殿构件')
        self.manual = list(handoff['manualRoots'])
        self.manual.append(dict(xyz=[12,11,35], key='AzureStorageBlock', d=33))
        for c in self.manual:
            p = tuple(c['xyz'])
            self.edit(p, None, room_for(p), '腾出功能家具根格')
            c['room'] = room_for(p)
            if 'derived' in c:
                self.edit(tuple(c['derived']), None, c['room'], '腾出衣柜派生上格')
        self.stands[(12,11,35)] = {(11,10,35)}
        self.stands[(17,5,8)] = {(17,3,9)}
        self.stands[(21,15,31)] = {(21,14,30)}
        self.stands[(23,15,31)] = {(23,14,30)}

    def join_front_gallery(self):
        # Two corners turn inside the hall. R7's exterior return piers stay in
        # place, and the added underside remains above the stair headroom.
        for mirror in (False, True):
            sx = lambda x: 40-x if mirror else x
            for x in (12,13,14):
                for z in (10,11,12):
                    self.edit((sx(x),10,z), dict(key='MarbleBlock'), 'H2', '室内转角平台', structural=True)
            for x,z in ((12,9),(13,9),(11,10),(11,11)):
                p = (sx(x),11,z)
                if signature(self.cell(p)) not in tuple((STONE,40+i) for i in (1,2,3)):
                    raise ValueError(f'Expected interior railing at {p}')
                self.edit(p, None, 'H2', '移开原转角内侧栏杆', structural=True)
            for x,z,form,r in ((14,10,5,3),(14,11,5,3),(14,12,12,2),(13,12,5,2),(12,12,5,2)):
                # Straight rails are symmetric. The two-legged corner also mirrors its leg.
                self.edit((sx(x),11,z), detail(STONE,form,(-r)&3 if mirror else r, mirror and form==12),
                          'H2', '格边护栏', structural=True)

    def finish_decoration(self):
        for room, p in (('H1',(29,4,19)),('K1',(34,4,35)),('R2',(8,11,35)),('R4',(8,25,35))):
            self.edit(p, detail('AzureSalonBlock',12), room, '带描金茶具的茶桌')
        for x, z, color in ((27,18,5),(28,18,3),(29,18,3),(30,18,5),
                            (28,19,3),(30,19,5),(28,20,5),(29,20,3),(30,20,5)):
            p = (x,4,z)
            if self.cell(p) or (self.cell((x,3,z)) or {}).get('key') not in FLOORS:
                raise ValueError(f'Invalid lounge carpet position at {p}')
            self.edit(p, dict(key='CarpetBlock',f='carpet',d=color),'H1','壁炉客厅蓝金地毯')
        # The garden basin's visible face is local -Z, just like the kitchen one.
        self.edit((2,4,27),dict(key='HomeSinkBlock',f='home',d=3),'R1','水槽正面朝操作带')
        # The original book adornments have full-height supporting bookcases.
        self.edit((31,13,37),detail(LIGHT,4),'K2','书架与后墙间的壁灯')

    def display_cells(self):
        """Render the completed layout including the furniture that players place manually."""
        display = {p:c for p,(_,c) in self.palace.cells.items()}
        for r in self.manual:
            p = tuple(r['xyz'])
            display[p] = dict(key=r['key'], d=r['d'])
            if 'derived' in r:
                display[tuple(r['derived'])] = dict(key='AzureWardrobeUpperBlock', d=r['d']&7)
        return display

    def verify(self):
        self.geometry['verify'](self.palace)
        display = self.display_cells()
        goals = {(20,3,10), (20,10,18), (20,10,8), (22,14,29)}
        goals.update((x,y-1,z) for x,y,z in self.palace.room_entries.values())
        goals.update(self.palace.balcony_goals)
        goals.update({p for target, positions in self.stands.items() if display.get(target) for p in positions})
        for cx in (8,34):
            goals.update(((cx-1,17,35), (cx+2,17,39)))
        for root in self.manual:
            x, y, z = root['xyz']
            spots = [tuple(root['xyz'])]
            if 'derived' in root:
                spots.append(tuple(root['derived']))
            support = self.cell((x,y-1,z)) or {}
            if any(self.cell(p) for p in spots) or support.get('key') not in FLOORS:
                raise ValueError(f'Invalid manual furniture envelope at {(x,y,z)}')
        # Check room entrances, usable faces, navigation around the hall and both bridge portals.
        start = (14,0,0)
        reached = reachable(display, start, self.geometry['DIRECTIONS'])
        missing = goals - reached
        if missing:
            raise ValueError(f'Blocked room or furniture approach: {sorted(missing)}')
        self.verify_result = dict(walkingGoals=len(goals), reachedSurfaces=len(reached),
                                  doorRoots=sum(c.get('f')=='door' for c in display.values()))

    def result(self):
        operations = []
        for p in sorted(self.claims,key=lambda q:(q[1],q[2],q[0])):
            new = self.cell(p)
            old = self.original.get(p)
            if new == old:
                continue
            room,label = self.claims[p]
            operations.append(dict(xyz=p, room=room, label=label, baseline=old, value=new,
                                   module=self.palace.cells[p][0] if new else None,
                                   structural=p in self.explicit_structure))
        display = self.display_cells()
        stands = [dict(target=p, feet=[(x,y+1,z) for x,y,z in sorted(points)])
                  for p, points in sorted(self.stands.items()) if points and p in display]
        return dict(kind='scieport.azureInteriorLayout', stage=4, requires='1.15.0',
                    coordinateBaseline='R7', bounds=[41,45,41], placementAnchor=[20,0,-2],
                    inputs={p.name:sha(p) for p in (R7,PHASE1,PHASE2,PHASE3)},
                    rooms=ROOMS, operations=operations, manualRoots=self.manual, interactionStands=stands,
                    compilerChecks=self.verify_result, composedRootCells=len(self.palace.cells))


def reachable(cells, start, directions):
    def walkable(p):
        x,y,z = p
        cell = cells.get(p, {})
        key = cell.get('key')
        return (key in FLOORS or key==STAIR and cell['d']//8 in (0,1,3,4,6)) and all(
            not (c := cells.get((x,y+h,z))) or c.get('f') in ('door','carpet') for h in (1,2))

    if not walkable(start):
        raise ValueError('Main entrance cannot be approached')
    reached = {start}
    queue = deque([start])
    while queue:
        x,y,z = queue.popleft()
        for (dx,dz), facing in directions.items():
            for dy in (0,1,-1):
                nxt = (x+dx,y+dy,z+dz)
                if nxt in reached or not walkable(nxt):
                    continue
                if dy:
                    tread = cells[nxt if dy>0 else (x,y,z)]
                    if tread['key']!=STAIR or tread['d']//8 not in (0,1,6) or tread['d']%4!=(facing if dy>0 else (facing+2)%4):
                        continue
                reached.add(nxt)
                queue.append(nxt)
    return reached


def compose():
    interior = Interior()
    interior.apply_planning()
    interior.apply_samples()
    interior.apply_components()
    interior.join_front_gallery()
    interior.finish_decoration()
    interior.verify()
    return interior


def write_layout(plan, output):
    # Keep each coordinate record searchable in the checked-in design.
    arrays = ('operations', 'manualRoots', 'interactionStands')
    metadata = json.dumps({k:v for k,v in plan.items() if k not in arrays}, ensure_ascii=False, indent=2)
    fields = [metadata[:-2]]
    for field in arrays:
        rows = [json.dumps(row, ensure_ascii=False) for row in plan[field]]
        fields.append(f'  "{field}": [\n    ' + ',\n    '.join(rows) + '\n  ]')
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_bytes((',\n'.join(fields) + '\n}\n').encode('utf-8'))


def preview(interior, meshes, directory):
    samples = runpy.run_path(str(ROOT/'scripts/New-AzureInteriorSamples.py'))
    library, assembly = samples['mesh_library'](meshes)
    directory.mkdir(parents=True, exist_ok=True)
    display = interior.display_cells()
    views = {code: samples['sample_layout'](code) for code in ('H1','B','K3','R3')}
    views['H1'] = dict(views['H1'], name='皇家厨房与双人餐厅')
    views['H1-lounge'] = dict(name='皇家壁炉客厅', y=3, focus=(25,32,17,22),
                              bounds=(25,32,17,22,10), camera=(-.85,1.9,-1.48))
    views['H2'] = dict(name=ROOMS['H2'], y=10, bottom=8, focus=(9,31,8,20),
                       bounds=(9,31,8,20,15), camera=(.07,2.6,-1.1))
    for tower, cx in (('K',34), ('R',8)):
        for level, floor, top in ((1,3,10), (2,10,17), (4,24,28)):
            code = f'{tower}{level}'
            focus = (cx-5,cx+5,33,38)
            if code == 'R1':
                focus = (2,13,26,38)
            views[code] = dict(name=ROOMS[code], y=floor, focus=focus, bounds=(*focus,top),
                               camera=(.18,1.8,-1.65))
    order = ('H1','H1-lounge','H2','B','K1','K2','K3','K4','R1','R2','R3','R4')
    cards = []
    for code in order:
        view = views[code]
        name = escape(view['name'])
        room = dict(code=code, layout={'bottom': view['y'], **view}, after=display)
        filename = f'{code}.png'
        samples['render'](room, 'sample', library, directory/filename)
        cards.append(f'<figure><a href="{filename}"><img src="{filename}" alt="{name}"></a>'
                     f'<figcaption>{name}</figcaption></figure>')
        print(f'Rendered {code}')
    (directory/'index.html').write_text(f"""<!doctype html>
<html lang="zh-Hans">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>蔚蓝童话宫殿 · 全室内剖视</title>
<style>
  * {{ box-sizing:border-box }}
  body {{ margin:0; background:#f4efe6; color:#253d58; font:16px/1.6 system-ui,sans-serif }}
  header,main,footer {{ width:min(1240px,calc(100% - 36px)); margin:auto }}
  header {{ padding:38px 0 12px; border-bottom:2px solid #c5a465 }}
  h1 {{ margin:0; letter-spacing:.04em; font-size:clamp(24px,4vw,40px) }}
  header p {{ max-width:52em; margin:8px 0 }}
  main {{ display:grid; grid-template-columns:repeat(auto-fit,minmax(min(100%,340px),1fr)); gap:18px; padding:22px 0 }}
  figure {{ overflow:hidden; margin:0; border:1px solid #d9ccb8; border-radius:10px; background:#fffaf0 }}
  img {{ display:block; width:100%; height:auto }}
  a:focus-visible {{ outline:3px solid #426aa5; outline-offset:-4px }}
  figcaption {{ padding:10px 15px; font-weight:650 }}
  footer {{ padding:10px 0 30px; overflow-wrap:anywhere; font-size:13px }}
</style>
<header>
<h1>蔚蓝童话宫殿 · 全室内剖视</h1>
<p>步骤 4 的全宫殿布局。画面包含为手动摆放预留的收纳柜、床头柜灯和灶台。剖切省略了观察侧的部分构件，透明及光照为离线示意。</p>
</header>
<main>{''.join(cards)}</main>
<footer>荒野探险家 1.15.0 · SCIEPort.dll SHA-256 <code>{assembly}</code></footer>
</html>
""", encoding='utf-8')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=DEFAULT_OUTPUT)
    parser.add_argument('--preview-meshes', type=Path)
    parser.add_argument('--preview-dir', type=Path)
    args = parser.parse_args()
    if bool(args.preview_meshes) != bool(args.preview_dir):
        parser.error('--preview-meshes and --preview-dir must be supplied together')
    interior = compose()
    plan = interior.result()
    write_layout(plan, args.output)
    print(f'{len(plan["rooms"])} room sets, {len(plan["operations"])} edits, '
          f'{plan["composedRootCells"]} roots, {len(plan["manualRoots"])} manual roots')
    print(json.dumps(plan['compilerChecks']))
    if args.preview_meshes:
        preview(interior, args.preview_meshes, args.preview_dir)


if __name__=='__main__':
    main()
