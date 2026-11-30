"""Compose four R7 interior design samples and render their review sheets."""

import argparse
from collections import deque
import csv
import hashlib
from html import escape
import json
from pathlib import Path
import re
import xml.etree.ElementTree as ET

import numpy as np
from PIL import Image


ROOT = Path(__file__).resolve().parents[1]
BLUEPRINT = ROOT / 'blueprints/azure-palace/azure-fairy-palace.json'
TARGETS = ROOT / 'docs/AZURE-PALACE-INTERIOR-R7-TARGETS.csv'
R7_SHA = '2640f1e86b1f19ade36696971fa72e00afb96858abb27fcacb9dee003a65071b'
BED, STONE, GLASS, SOFA, PLANT, LAMP, CABINET, CANOPY, STAIR = (
    'Azure' + name + 'Block' for name in (
        'Bed', 'Stonework', 'Glazing', 'Salon', 'Botanical', 'Lighting', 'Cabinetry', 'Canopy', 'Stair'))
SINK, DOOR, CARPET = 'HomeSinkBlock', 'WoodenDoorBlock', 'CarpetBlock'
FLOORS = {'PlanksBlock', 'MarbleBlock'}
FURNITURE = {BED, SOFA, PLANT, LAMP, CABINET, CANOPY, SINK}


def point(cell):
    return tuple(cell[a] for a in 'xyz')


def state(cell):
    return (cell['key'], cell.get('d', 0)) if cell else None


def material(key, data=0):
    return {'key': key, 'f': 'home' if key == SINK else 'detail', 'd': data}


def buffer(x0, x1, z0, z1):
    return {(x, z) for x in range(x0, x1+1) for z in range(z0, z1+1)}


def baseline():
    raw = BLUEPRINT.read_bytes()
    if hashlib.sha256(raw).hexdigest() != R7_SHA:
        raise ValueError('Sample coordinates are pinned to the R7 integrated baseline')
    return {point(c): {k: v for k, v in c.items() if k not in 'xyz'} for c in json.loads(raw)['cells']}


def sample_layout(code):
    if code in ('K3', 'R3'):
        name, cx, x0, x1, back_door, wardrobe = (
            ('蓝金卧室', 34, 28, 40, 36, 37) if code == 'K3' else ('蔷薇卧室', 8, 0, 16, 11, 12))
        reserved = {(cx-1, 34)} | buffer(cx-1, cx, 35, 35) | buffer(back_door, back_door, 35, 39)
        return dict(name=name, y=17, bounds=(x0, x1, 27, 39, 24), start=(cx, 28), reserve=reserved,
                    goals=[(cx-1, 34), (cx-1, 35), (cx, 35), (back_door, 38), (back_door, 39)],
                    focus=(cx-4, cx+4, 33, 39), camera=(.66, 1.55, -1.7),
                    caption='双人床与床幔保留蓝色或蔷薇粉。床头收纳与灯集成到后侧柱脚，床尾两格留给进出，衣柜与后阳台分开。',
                    cx=cx, back_door=back_door, wardrobe=wardrobe)
    if code == 'H1':
        return dict(name='皇家厨房与双人餐厅', y=3, bounds=(8, 16, 9, 22, 10),
                    start=(16, 19), reserve=buffer(10, 10, 14, 20) | buffer(13, 14, 18, 18) | buffer(10, 12, 20, 22),
                    goals=[(10, 15), (10, 17), (13, 18), (14, 18), (11, 22), (12, 9)],
                    focus=(8, 16, 13, 22), camera=(1.10, 1.84, 1.28),
                    caption='五格台面沿墙排列，水槽、备餐、灶台依次连接。厨房面向 +X，餐椅面向桌子，通塔路线经后侧绕开餐区。')
    return dict(name='空中观景客厅', y=14, bounds=(17, 27, 26, 32, 20),
                start=(17, 29), reserve=buffer(17, 18, 29, 30) | buffer(19, 25, 28, 29) | buffer(26, 27, 29, 30),
                goals=[(27, 29), (21, 30), (23, 30), (19, 28), (25, 28)],
                focus=(17, 27, 26, 32), camera=(.60, 1.56, -1.92),
                caption='玻璃墙和两端短梯沿用 R7，花盆与座席左右成对。茶桌移至 X22 / Z30，空出 Z29 贯通带。')


def add_requirement(items, name, cells, size, fit, stands=()):
    items.append(dict(name=name, cells=cells, envelopeXYZ=size, fit=fit, stands=stands))


def compose(code, original, rows):
    layout = sample_layout(code)
    x0, x1, z0, z1, top = layout['bounds']
    floor = layout['y']
    feet = floor+1

    def in_sample(p):
        x, y, z = p
        return x0 <= x <= x1 and floor <= y <= top and z0 <= z <= z1

    before = {p: c for p, c in original.items() if in_sample(p)}
    after = before.copy()
    stance = {}
    requirements = []
    mockups = {}
    labels = {}
    for row in rows:
        p = tuple(int(row[k]) for k in 'XYZ')
        if row['区域'] != code or not in_sample(p):
            continue
        action = row['计划动作']
        if row['R7 原 Key']:
            expected = (row['R7 原 Key'], int(row['R7 原 DATA']))
        else:
            expected = None
        if state(before.get(p)) != expected:
            raise ValueError(f'R7 differs at {p}, {row["条目"]}')
        labels[p] = row['目标构件']
        if action == '仅拆除':
            after.pop(p)
        elif not action.startswith('预留'):
            after[p] = dict(key=row['目标材料 Key / 开发项'], f=row['家族'], d=int(row['DATA']))
            stance[p] = [tuple(map(int, coords)) for coords in re.findall(r'\((\d+),(\d+),(\d+)\)', row['可用站位 XYZ'])]

    if code in ('K3', 'R3'):
        cx, cab = layout['cx'], layout['wardrobe']
        if code == 'K3':
            # Keep the walk up to the far bedside opening clear of the desk.
            after.pop((31, feet, 36), None)
            stance.pop((31, feet, 36), None)
            after[30, feet, 35] = material(SOFA, 43)
            labels[30, feet, 35] = '蓝金书桌，正面 +X'
            stance[30, feet, 35] = [(31, feet, 35)]
        for x, facing in ((cx-2, 1), (cx+1, 3)):
            after.pop((x, feet, 35), None)
            p = (x, feet, 37)
            side = -1 if facing == 1 else 1
            add_requirement(requirements, '床头柜、柱脚与独立灯组合', [p], (.83, 1, .86),
                            '沿用立柱中心线。柜面朝床外侧，灯罩置于柜顶，高位立柱仍由组合根格承接。',
                            [(x+side, feet, 37)])
            mockups[p] = ('nightstand', facing)
            for z in (36, 37):
                q = x, 21, z
                add_requirement(requirements, '床幔侧梁接头', [q], (1, .88, .30),
                                '由格底接住下层立杆，横梁在本格沿 X 接入顶幔，外侧封边留在格内。')
                mockups[q] = ('beam', facing)
        cab_top = [(cab, feet, 36), (cab, feet+1, 36)]
        for p in cab_top:
            after[p] = material(CABINET, 56)
            labels[p] = '衣柜外观样件（当前装饰款）'
        add_requirement(requirements, '皇家储物衣柜', cab_top, (.90, 1.96, .88),
                        '柜门面向 −Z，采用横移或受限开启。储物、上部占位及拆除随根格管理。',
                        [(cab, feet, 35)])
    elif code == 'H1':
        after[9, feet, 15] = material(SINK, 3)
        labels[9, feet, 15] = '可开关水槽，正面 +X'
        after[9, feet, 17] = material(CABINET, 43)
        labels[9, feet, 17] = '皇家灶台外观样件'
        add_requirement(requirements, '皇家功能灶台', [(9, feet, 17)], (.96, .94, .93),
                        '面向 +X，台面高度与两侧橱柜齐平，后续接通烹饪与库存生命周期。', [(10, feet, 17)])
        for z in (14, 16, 18):
            add_requirement(requirements, '皇家储物台柜', [(9, feet, z)], (.96, .86, .93),
                            '沿用本格台柜造型并接入库存。门或抽屉的动作保持在柜体范围内。', [(10, feet, z)])
        add_requirement(requirements, '双人餐具与整面桌板', [(13, feet, 17), (14, feet, 17)], (1.90, .96, .90),
                        '沿用两格餐桌根格，接合台面边界，餐具固定在桌面模型。', [(13, feet, 18), (14, feet, 18)])
        mockups[13, feet, 17] = ('dinnerware', 0)
    else:
        for x in (21, 23):
            after[x, feet, 31] = material(SOFA, 0)
            labels[x, feet, 31] = '现有天蓝座椅（尺寸样件）'
        add_requirement(requirements, '三格宽蓝金双人沙发', [(x, feet, 31) for x in (21, 22, 23)], (2.88, .98, .86),
                        '中心对准 X22.5，正面 −Z。只保留两个座位，中央件接通两半座的坐垫、靠背和金线。',
                        [(21, feet, 30), (23, feet, 30)])
        mockups[21, feet, 31] = ('sofa', 0)

    for item in requirements:
        stance[tuple(item['cells'][0])] = list(dict.fromkeys(stance.get(tuple(item['cells'][0]), []) + list(item['stands'])))
    operations = []
    for p in sorted(set(before) | set(after), key=lambda p: (p[1], p[2], p[0])):
        a, b = before.get(p), after.get(p)
        if a == b:
            continue
        if a and a['key'] not in FURNITURE | {CARPET}:
            raise ValueError(f'Sample would overwrite R7 structure at {p}')
        if b and b['key'] not in FURNITURE | {CARPET}:
            raise ValueError(f'Unsupported sample edit at {p}')
        operations.append(dict(xyz=p, original=a, sample=b, label=labels.get(p, '腾退 R7 旧陈设'),
                               stageOnly=(b and labels.get(p, '').endswith(('外观样件', '（当前装饰款）', '（尺寸样件）'))) or False))

    occupied = {tuple(p) for item in requirements for p in item['cells']}
    path = find_routes(after, occupied, layout, stance)
    return dict(code=code, layout=layout, before=before, after=after, requirements=requirements,
                operations=operations, labels=labels, stances=stance, path=path, mockups=mockups)


def find_routes(cells, occupied, layout, stance):
    """Compare level grid clearance with the maximum proposed root footprint."""
    y = layout['y']
    keys = lambda p: cells.get(p, {}).get('key', '')

    def clear(x, z):
        return keys((x, y, z)) in FLOORS and all(
            (x, h, z) not in occupied and keys((x, h, z)) in ('', DOOR, CARPET) for h in (y+1, y+2))

    start = layout['start']
    required = layout['reserve'] | set(layout['goals']) | {(p[0], p[2]) for points in stance.values() for p in points}
    blocked = sorted(p for p in required | {start} if not clear(*p))
    if blocked:
        raise ValueError(f'{layout["name"]} obstructed feet/head space: {blocked}')
    links = {start: None}
    queue = deque([start])
    while queue:
        x, z = queue.popleft()
        for q in ((x+1,z), (x-1,z), (x,z+1), (x,z-1)):
            if q not in links and clear(*q):
                links[q] = (x,z)
                queue.append(q)
    missing = sorted(required - links.keys())
    if missing:
        raise ValueError(f'{layout["name"]} disconnected approach cells: {missing}')
    path = set(layout['reserve'])
    for end in layout['goals']:
        while end is not None:
            path.add(end)
            end = links[end]
    return path


BOX_POINTS = np.asarray(((0,0,0),(1,0,0),(1,1,0),(0,1,0),(0,0,1),(1,0,1),(1,1,1),(0,1,1)), dtype=float)
BOX_TRIANGLES = np.asarray(((0,2,1),(0,3,2),(4,5,6),(4,6,7),(0,4,7),(0,7,3),
                            (1,2,6),(1,6,5),(0,1,5),(0,5,4),(3,7,6),(3,6,2)))


def box(x, y, z, w, h, d, color):
    return ((BOX_POINTS*np.asarray((w,h,d))+np.asarray((x,y,z)))[BOX_TRIANGLES],
            np.repeat(np.asarray([color]), len(BOX_TRIANGLES), axis=0))


def mesh_library(path):
    payload = json.loads(path.read_text('utf-8-sig'))
    catalog = json.loads((ROOT/'docs/azure-blueprint-capabilities.json').read_bytes())
    ids = {row['id']: row['key'] for row in catalog['blocks'] + catalog.get('manualOnly', [])}
    ids.update({973: 'BookshelfBlock', 976: 'BookPileBlock', 1020: 'AncientTelescopeBlock'})
    lib = {}
    for sample in payload['samples']:
        triangles, colors = [], []
        for part in sample['parts']:
            if not part['indices']:
                continue
            source = np.asarray(part['vertices'])[np.asarray(part['indices']).reshape(-1, 3)]
            triangles.append(source[:, :, :3])
            rgb = source[:, :, 3:6].mean(axis=1)
            if part is sample['parts'][1]:
                # Offline tint only. SCNET uses its own transparent terrain shader.
                rgb = rgb*.68 + np.asarray((190, 223, 242))*.32
            colors.append(rgb)
        lib[ids[sample['id']], sample['data']//8] = (np.concatenate(triangles), np.concatenate(colors))
    lib[SINK,0] = sink_mesh()
    return lib, payload['assemblySha256']


def sink_mesh():
    path = ROOT/'src/SCIEPort/Assets/Models/HomeSink.dae'
    ns = {'c': 'http://www.collada.org/2005/11/COLLADASchema'}
    verts, colors = [], []
    for obj in ET.parse(path).findall('.//c:geometry', ns):
        model = obj.find('c:mesh', ns)
        positions = model.find(f'c:source[@id="{obj.attrib["id"]}p"]/c:float_array', ns)
        xyz = np.fromstring(positions.text, sep=' ').reshape(-1, 3) + np.asarray((.5,0,.5))
        indices = np.fromstring(model.find('c:triangles/c:p', ns).text, sep=' ', dtype=int).reshape(-1,3)[:,0]
        tris = xyz[indices].reshape(-1,3,3)
        name = obj.attrib['name']
        match = next((c for pattern,c in (('door',(133,172,194)),('counter',(220,218,211)),('basin',(127,151,166)),
                                          ('mixer',(183,193,198)),('drain',(107,117,127))) if pattern in name), (75,91,101))
        verts.append(tris)
        colors.append(np.repeat(np.asarray([match]),len(tris),axis=0))
    return np.concatenate(verts), np.concatenate(colors)


def oriented(tris, facing, mirror=False):
    copy = tris.copy()
    if mirror:
        copy[:, :, 0] = 1-copy[:, :, 0]
    for _ in range(facing):
        copy[:, :, [0,2]] = np.stack((copy[:,:,2], 1-copy[:,:,0]), axis=2)
    return copy


def primitive(cell, x, y, z):
    key = cell['key']
    if key == CARPET:
        color = {3:(60,108,175),5:(187,149,77),10:(208,130,167)}[cell['d']]
        yield box(x+.012,y+.008,z+.012,.976,.035,.976,color)
    elif key == DOOR:
        leaves = (box(.035,0,.85,.93,1.97,.10,(113,77,53)),
                  box(.14,.92,.836,.72,.76,.03,(176,150,114)),
                  box(.74,.80,.812,.10,.08,.035,(210,173,99)))
        for shape, pigment in leaves:
            yield oriented(shape,cell.get('d',0)&3) + (x,y,z), pigment
    elif key in FLOORS:
        if key == 'PlanksBlock':
            for strip in range(4):
                t = (x*17 + z*11 + strip*7)%15
                yield box(x+.005,y,z+strip*.25+.004,.99,1,.246,(151+t,112+t,81+t))
        else:
            t=(x*11+z*13)%8
            yield box(x+.004,y,z+.004,.992,1,.992,(220+t,213+t,200+t))
    else:
        raise ValueError(f'Review mesh missing for {key}')


def concept_geometry(kind, p, facing, rose):
    x,y,z = p
    ivory, gold = (231,221,207), (210,165,85)
    if kind == 'nightstand':
        wood = (214,163,177) if rose else (122,103,84)
        parts = [(.08,0,.10,.84,.62,.79,wood),(.07,.54,.08,.86,.08,.83,ivory),
                 (.19,.31,.082,.62,.035,.025,gold),(.43,.62,.42,.14,.10,.15,gold),
                 (.33,.72,.30,.34,.20,.34,(250,221,157)),(.455,.62,.455,.09,.38,.09,gold)]
    elif kind == 'beam':
        dx = .5 if facing == 1 else 0
        for shape in (box(x+.46,y,z+.46,.08,.82,.08,gold),
                      box(x+dx,y+.74,z+.38,.50,.11,.24,ivory),
                      box(x+dx,y+.84,z+.41,.50,.035,.18,gold)):
            yield shape
        return
    elif kind == 'sofa':
        blue, light = (65,100,164), (112,159,219)
        parts = [(.06,.12,.06,2.88,.15,.86,gold),(.10,.23,.10,2.80,.23,.76,blue),
                 (.23,.45,.11,1.25,.11,.67,light),(1.52,.45,.11,1.25,.11,.67,light),
                 (.10,.52,.72,2.80,.42,.14,blue),(.10,.94,.73,2.80,.035,.12,gold),
                 (.10,.49,.10,.16,.19,.64,blue),(2.74,.49,.10,.16,.19,.64,blue)]
        parts += [(i,.035,j,.12,.16,.12,gold) for i in (.15,2.73) for j in (.16,.72)]
    else:
        parts = [(.047,.83,.077,1.906,.065,.846,(156,112,72)),
                 (.36,.895,.39,.27,.031,.28,ivory),(1.36,.895,.39,.27,.031,.28,ivory),
                 (.41,.925,.49,.15,.045,.08,gold),(1.41,.925,.49,.15,.045,.08,gold)]
    for a,b,c,w,h,d,color in parts:
        tris, pigment = box(a,b,c,w,h,d,color)
        yield oriented(tris,facing) + (x,y,z), pigment


def render(room, mode, library, output):
    layout = room['layout']
    floor = layout['y']
    x0,x1,z0,z1 = layout['focus']
    source = room['before'] if mode == 'r7' else room['after']
    mockups = room['mockups'] if mode == 'concept' else {}
    grouped_sofa = {(x,15,31) for x in (21,22,23)} if mode=='concept' and room['code']=='B' else set()
    pieces = []
    bottom = layout.get('bottom', 0)
    for p, cell in sorted(source.items()):
        x,y,z = p
        if not (x0<=x<=x1 and z0<=z<=z1 and bottom<=y<layout['bounds'][-1]) or p in grouped_sofa:
            continue
        key = cell['key']
        data = cell.get('d',0)
        # A cutaway removes the facing wall and its attached dressing together.
        # Keeping only the curtain/panel would falsely show a floating object.
        attached = (key == 'AzureCanopyBlock' and data//8 >= 5) or (key == 'AzureCabinetryBlock' and data//8 >= 10)
        if attached and y > floor:
            back_z = (1,0,-1,0)[data&3]
            if (room['code']=='H1' and back_z==1 and z+back_z==z1) or (room['code']=='B' and back_z==-1 and z+back_z==z0):
                continue
        if p in mockups and mockups[p][0]=='nightstand':
            continue
        if key == STONE and z == z0 and y > floor+1 and room['code'] == 'B':
            continue
        if key == GLASS and z == z0 and room['code'] == 'B':
            continue
        if room['code'] == 'H1' and z == z1 and y > floor and key in (STONE, GLASS):
            continue
        if key == 'PlanksBlock' and room['code'] in ('K3','R3') and y>floor and z==34:
            if y == floor+1:
                pieces.append(box(x+.01,y,z+.01,.98,.15,.98,(179,138,104)))
            continue
        if (key,data//8) in library:
            tris, color = library[key,data//8]
            pieces.append((oriented(tris,data&3,bool(data&4))+(x,y,z),color))
        else:
            pieces.extend(primitive(cell,x,y,z))
    for p, (kind,facing) in mockups.items():
        pieces.extend(concept_geometry(kind,p,facing,room['code']=='R3'))

    vertices = np.concatenate([p[0] for p in pieces])
    colors = np.concatenate([p[1] for p in pieces])
    eye = np.asarray(layout['camera'])
    eye /= np.linalg.norm(eye)
    # Game front is −Z. An external observer looking inside sees greater X on the left.
    right = np.cross(np.asarray((0.,1.,0.)), eye)
    right /= np.linalg.norm(right)
    up = np.cross(eye,right)
    coords = vertices @ np.stack((right, -up, eye)).T
    lo = coords[:,:,:2].min(axis=(0,1))
    hi = coords[:,:,:2].max(axis=(0,1))
    width, height = 1120, 760
    scale = min((width-94)/(hi[0]-lo[0]),(height-86)/(hi[1]-lo[1]))
    pixels = coords[:,:,:2]*scale - (lo+hi)*scale/2 + np.asarray((width/2,height/2))
    cross = np.cross(vertices[:,1]-vertices[:,0],vertices[:,2]-vertices[:,0])
    length = np.linalg.norm(cross,axis=1)
    direction = np.asarray((.12,.93,-.32))
    diffuse = np.abs(cross@direction)/np.maximum(length,1e-9)
    rgb = np.clip(colors*(.67+.33*diffuse[:,None]),0,255).astype(np.uint8)
    image = np.full((height, width, 3), (243,239,230), dtype=np.uint8)
    depth = np.full((height, width), -np.inf)
    for points, zs, color in zip(pixels, coords[:,:,2], rgb):
        a, b, c = points
        ab, ac = b-a, c-a
        denominator = ab[0]*ac[1] - ab[1]*ac[0]
        if abs(denominator)<1e-7:
            continue
        lx, ly = np.floor(points.min(axis=0)).astype(int).clip((0,0),(width,height))
        hx, hy = (np.ceil(points.max(axis=0)).astype(int)+1).clip((0,0),(width,height))
        dx = np.arange(lx,hx)+.5-a[0]
        dy = np.arange(ly,hy)[:,None]+.5-a[1]
        u = (ac[1]*dx-ac[0]*dy)/denominator
        v = (ab[0]*dy-ab[1]*dx)/denominator
        z = zs[0]+u*(zs[1]-zs[0])+v*(zs[2]-zs[0])
        pane = depth[ly:hy,lx:hx]
        visible = (u>=-1e-8)&(v>=-1e-8)&(u+v<=1+1e-8)&(z>=pane)
        pane[visible]=z[visible]
        image[ly:hy,lx:hx][visible]=color
    Image.fromarray(image).save(output,optimize=True)


def render_grid(room):
    layout = room['layout']
    x0,x1,z0,z1,_ = layout['bounds']
    y = layout['y']
    stance = {(p[0],p[2]) for points in room['stances'].values() for p in points}
    required = {tuple(p) for req in room['requirements'] for p in req['cells']}
    output = [f'<div class="grid" style="--columns:{x1-x0+1}"><span>Z/X</span>']
    output.extend(f'<span>{x}</span>' for x in range(x1,x0-1,-1))
    for z in range(z0,z1+1):
        output.append(f'<span>{z}</span>')
        for x in range(x1,x0-1,-1):
            p=(x,y+1,z)
            previous = room['before'].get(p,{}).get('key','空')
            key = room['after'].get(p,{}).get('key','空')
            support = room['after'].get((x,y,z),{}).get('key','空')
            role = 'space'
            if key == DOOR: role = 'door'
            elif key in (STONE, GLASS, STAIR, *FLOORS) or support == STAIR: role='structure'
            elif p in required: role = 'future'
            elif key in FURNITURE: role='placed'
            elif (x,z) in room['path']: role='path'
            elif support == '空': role='void'
            symbol = '•' if (x,z) in stance else '门' if key==DOOR else ''
            title=f'({x},{y+1},{z}) · {previous} → {key} · 承托 {support}'
            output.append(f'<span class="{role}" title="{escape(title,quote=True)}">{symbol}</span>')
    output.append('</div>')
    return ''.join(output)


def report(samples, output):
    css='''
:root{--navy:#223c60;--paper:#f6f2e8;--border:#dfd5c2;--gold:#b49352}*{box-sizing:border-box}
body{margin:0;background:var(--paper);color:#253143;font:16px/1.6 system-ui,"Microsoft YaHei",sans-serif}
header{background:var(--navy);color:#fff7e5;padding:32px max(20px,calc((100vw - 1120px)/2));border-bottom:4px solid #c8a664}
h1{margin:0;font:600 clamp(27px,4.3vw,43px)/1.25 Georgia,"Microsoft YaHei",serif}h2{color:var(--navy);margin:.25em 0}
p{margin:.55em 0}main{max-width:1160px;margin:auto;padding:20px}nav{display:flex;flex-wrap:wrap;gap:8px}
a{color:#235a8d}nav a,button{border:1px solid var(--border);background:white;border-radius:5px;padding:5px 11px;text-decoration:none;color:var(--navy)}
button{cursor:pointer;font:inherit}button[aria-pressed="true"]{background:#28496e;color:white;border-color:#28496e}
section{margin:24px 0;padding:19px;background:#fffdf8;border:1px solid var(--border);border-radius:9px}
.views{display:flex;flex-wrap:wrap;gap:6px;margin:.6em 0}.shot{width:100%;display:block;border:1px solid var(--border);border-radius:5px}
.maps{overflow:auto;margin:10px 0}.grid{display:inline-grid;grid-template-columns:repeat(calc(var(--columns) + 1),26px);gap:1px}
.grid span{text-align:center;height:25px;border-radius:3px;font:12px/25px Consolas,monospace;color:#344e68}
.grid .space{background:#f0e8d8}.grid .future{background:#d6b6dc}.grid .placed{background:#d1bd85}.grid .path{background:#a3c8e5}
.grid .structure{background:#8996a7;color:white}.grid .door{background:#f1cd83;color:#624823}.grid .void{background:#f5f1ea}
details{padding:7px 0}summary{cursor:pointer;color:var(--navy);font-weight:600}table{width:100%;border-collapse:collapse;font-size:14px}
th,td{text-align:left;vertical-align:top;padding:7px 9px;border-bottom:1px solid var(--border)}th{background:#f2eee4}code{overflow-wrap:anywhere}
'''
    body=['<!doctype html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">',
          '<title>蔚蓝童话宫殿 · 室内样板</title>', f'<style>{css}</style>',
          '<header><h1>蔚蓝童话宫殿 · 四处室内样板</h1><p>R7 空间基线　·　原布局 / 可用构件排布 / 待开发尺寸</p></header><main>',
          '<nav>'+''.join(f'<a href="#{r["code"]}">{r["layout"]["name"]}</a>' for r in samples)+'</nav>',
          '<p>切换剖视图比较方案。预览取自 1.14.9 宫殿构件网格和水槽模型。剖面省去部分墙、楼板或顶封以展示内部。地面、木门和玻璃色调采用离线示意。带尺寸样件的画面用于确认未来构件空间。</p>',
          '<p><a href="interior-samples.v1.json">查看样板坐标数据</a> · <a href="sample-cells.csv">下载改动方块表</a></p>']
    for room in samples:
        code = room['code']
        caption = room['layout']['caption']
        name = room['layout']['name']
        controls = ''.join(f'<button type="button" data-src="{code}-{mode}.png" aria-pressed="{str(mode=="concept").lower()}">{title}</button>'
                           for mode,title in (('r7','R7 原布局'),('sample','可用构件'),('concept','含尺寸样件')))
        body.extend((f'<section id="{code}"><h2>{name}</h2><p>{caption}</p>',f'<div class="views">{controls}</div>',
                     f'<img class="shot" src="{code}-concept.png" alt="{name}三维剖视">',
                     f'<details open><summary>通行和操作位</summary><div class="maps">{render_grid(room)}</div>',
                     '<p>蓝色为保留动线，紫色为待开发占位，金色为家具，圆点为操作站位。X 从左向右递减。</p></details>',
                     '<details open><summary>待开发构件与尺寸</summary><table><thead><tr><th>构件</th><th>格坐标</th><th>包络 X×Y×Z（格）</th><th>配合要求</th></tr></thead><tbody>'))
        for req in room['requirements']:
            xyz = ' / '.join(str(tuple(p)) for p in req['cells'])
            size = ' × '.join(str(d) for d in req['envelopeXYZ'])
            body.append(f'<tr><td>{req["name"]}</td><td><code>{xyz}</code></td><td>{size}</td><td>{req["fit"]}</td></tr>')
        body.append('</tbody></table></details></section>')
    body.append('''</main><script>
for(const section of document.querySelectorAll('section')){
  const buttons = section.querySelectorAll('button[data-src]');
  for(const button of buttons) button.addEventListener('click', () => {
    section.querySelector('.shot').src = button.dataset.src;
    for(const item of buttons) item.setAttribute('aria-pressed', String(item===button));
  });
}
</script></html>''')
    (output/'index.html').write_text('\n'.join(body),encoding='utf-8')


def write_data(samples, assembly_hash, output, manifest):
    data = dict(kind='scieport.azureInteriorReview', stage=2, baselineSha256=R7_SHA,
                phase1TargetsSha256=hashlib.sha256(TARGETS.read_bytes()).hexdigest(),
                meshAssemblySha256=assembly_hash, samples=[])
    for room in samples:
        code = room['code']
        layout = room['layout']
        bounds = dict(zip(('minX','maxX','minZ','maxZ','topY'), layout['bounds']))
        data['samples'].append(dict(id=code, name=layout['name'], floorY=layout['y'], bounds=bounds,
                                    operations=room['operations'], requirements=room['requirements'],
                                    protectedXZ=sorted(room['path']), interactionStands=[dict(target=p, stands=points)
                                        for p,points in room['stances'].items() if points]))
    text = json.dumps(data,ensure_ascii=False,indent=2)+'\n'
    (output/'interior-samples.v1.json').write_text(text,encoding='utf-8')
    if manifest:
        manifest.parent.mkdir(parents=True,exist_ok=True)
        manifest.write_text(text,encoding='utf-8')
    with (output/'sample-cells.csv').open('w',newline='',encoding='utf-8-sig') as stream:
        writer = csv.writer(stream)
        writer.writerow(('区域','X','Y','Z','R7 Key','R7 DATA','样板 Key','族','样板 DATA','用途','仅样件'))
        for room in samples:
            for op in room['operations']:
                old, new = op['original'] or {}, op['sample'] or {}
                writer.writerow((room['code'],*op['xyz'],old.get('key',''),old.get('d',''),new.get('key',''),
                                 new.get('f',''),new.get('d',''),op['label'],'是' if op['stageOnly'] else ''))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--meshes', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--manifest', type=Path)
    args = parser.parse_args()
    r7 = baseline()
    with TARGETS.open(encoding='utf-8-sig',newline='') as stream:
        rows = list(csv.DictReader(stream))
    samples = [compose(code,r7,rows) for code in ('K3','R3','H1','B')]
    library, assembly_hash = mesh_library(args.meshes)
    args.output.mkdir(parents=True,exist_ok=True)
    for room in samples:
        for mode in ('r7','sample','concept'):
            render(room,mode,library,args.output/f'{room["code"]}-{mode}.png')
        print(f'{room["code"]}: {len(room["operations"])} changed cells, {len(room["path"])} clearance cells')
    report(samples,args.output)
    write_data(samples,assembly_hash,args.output,args.manifest)


if __name__ == '__main__':
    main()
