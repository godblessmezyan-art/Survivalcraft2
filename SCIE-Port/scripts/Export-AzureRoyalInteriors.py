"""Add palace dressing to R8, retaining every old cell and the shared placement anchor.

Default: R9 whole blueprint and one R8 addition-only update. --room exports only
that room's additions, so later room work does not require rebuilding the palace.
"""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[1]
BASE = ROOT/'blueprints/azure-palace/azure-fairy-palace-r8.json'
DETAIL = 'detail'


def build():
    source = runpy.run_path(str(ROOT/'scripts/New-AzurePalaceInterior.py'))
    interior = source['compose']()
    baseline = {tuple(c[a] for a in 'xyz'): {k:v for k,v in c.items() if k not in 'xyz'}
                for c in json.loads(BASE.read_bytes())['cells']}
    if baseline != {p:c for p,(_,c) in interior.palace.cells.items()}:
        raise ValueError('R8 differs from the actual composed baseline')
    occupied = set(interior.display_cells())
    occupied.update((x,y+1,z) for (x,y,z),c in baseline.items() if c.get('f')=='door')
    additions = {}
    labels = {}

    def put(p,key,form,room,label,r=0,mirror=False):
        if p in occupied or p in additions:
            raise ValueError(f'{room}: {label} would overwrite existing content at {p}')
        c = source['detail'](key,form,r,mirror)
        interior.edit(p,c,room,label)
        additions[p] = (room,c)
        labels[p] = label

    # Curated freestanding additions. Avoid the manually placed storage roots.
    for room,x,y,z in (('H1',31,4,19),('K1',30,4,35),('R2',13,11,36),
                        ('R3',13,18,36),('K3',38,18,35),('R4',12,25,35),('B',22,15,27)):
        put((x,y,z),'AzureSalonBlock',13,room,'蔷薇花束与雕花边几')
    for room,x,y,z,r in (('H1',31,4,16,1),('K1',29,4,34,3),('K2',29,11,27,3),
                         ('K2',29,11,28,3),('K2',39,11,27,1),('K2',39,11,28,1),
                         ('K4',29,25,33,3),('R2',1,11,32,3)):
        put((x,y,z),'AzureCabinetryBlock',8,room,'皇家藏书柜下段',r)
        put((x,y+1,z),'AzureCabinetryBlock',9,room,'皇家藏书柜冠',r)
    for x in (12,13):
        put((x,4,14),'AzureCabinetryBlock',15,'H1','面包与果盘备餐岛台')

    # Surface pieces occupy ONLY vacant interior cells adjacent to an existing
    # full-height enclosure. They never replace wall/window/column cells.
    rooms = {'H1':(8,32,10,22,3), 'H2':(9,31,8,20,10), 'B':(17,27,26,32,14)}
    for prefix,x0,x1 in (('K',28,40),('R',0,16)):
        for level,floor in ((1,3),(2,10),(3,17),(4,24)):
            rooms[prefix+str(level)] = (x0,x1,24,38,floor)
    walls = {'MarbleBlock','PlanksBlock','AzureStoneworkBlock'}
    dirs = ((0,1,0),(1,0,1),(0,-1,2),(-1,0,3))  # local back +Z points into supporting wall

    for room,(x0,x1,z0,z1,floor) in rooms.items():
        # Upper walls and windows retain visual rhythm without occupying the
        # two-cell walking headroom. Top rooms stop below their actual ceiling.
        pink = room.startswith('R')
        for x in range(x0+1,x1):
            for z in range(z0+1,z1):
                if (baseline.get((x,floor,z)) or {}).get('key') not in source['FLOORS']:
                    continue
                for dx,dz,r in dirs:
                    wallpos=(x+dx,floor+3,z+dz)
                    backing=baseline.get(wallpos,{})
                    p=(x,floor+3,z)
                    if p in occupied or p in additions:
                        continue
                    if backing.get('key') in walls:
                        # Only structural stone forms, never a railing or open column.
                        if backing['key']=='AzureStoneworkBlock' and backing.get('d',0)//8 not in (7,8,9,10,11):
                            continue
                        if (x+z)%3!=0:
                            continue
                        # Wall relief keeps the frame at its wall plane, not mid-cell.
                        put(p,'AzureCabinetryBlock',11 if pink else 10,room,'立体护墙装饰',r)
                    elif backing.get('key')=='AzureGlazingBlock' and room not in ('H2','R1'):
                        # One pair for each contiguous horizontal window run;
                        # middle panes stay clear instead of repeating a curtain per pane.
                        tx,tz=(1,0) if dz else (0,1)
                        left=baseline.get((wallpos[0]-tx,wallpos[1],wallpos[2]-tz),{})
                        right=baseline.get((wallpos[0]+tx,wallpos[1],wallpos[2]+tz),{})
                        at_left=left.get('key')!='AzureGlazingBlock'
                        at_right=right.get('key')!='AzureGlazingBlock'
                        # Pair both ends of multi-pane runs; don't place a half curtain on a one-pane opening.
                        if at_left != at_right:
                            upper=(x,floor+3,z); lower=(x,floor+1,z); middle=(x,floor+2,z)
                            if all(q not in occupied and q not in additions for q in (lower,middle)):
                                # World tangent reversed by rotations 1 and 2.
                                mirror=at_right ^ (r in (1,2))
                                put(upper,'AzureCanopyBlock',7 if pink else 5,room,'垂褶窗帘上段',r,mirror)
                                put(lower,'AzureCanopyBlock',8 if pink else 6,room,'垂褶窗帘下段',r,mirror)
                                put(middle,'AzureCanopyBlock',12 if pink else 11,room,'连续垂褶窗帘中段',r,mirror)
                        top=(x,floor+4,z)
                        if top not in occupied and top not in additions and room[-1:]!='4':
                            # Existing wall/window above is a real attachment, never a floating valance.
                            if (baseline.get((x+dx,floor+4,z+dz)) or {}).get('key') in walls|{'AzureGlazingBlock'}:
                                put(top,'AzureCanopyBlock',10 if pink else 9,room,'描金垂花窗楣',r)

    # Three-piece focal art above the existing fireplace; high enough to keep
    # the mantel and native light source unchanged.
    for x in (28,29,30):
        put((x,7,21),'AzureCabinetryBlock',14 if x==29 else 12,'H1','炉上星月与花冠挂屏')
    # Real shelves and porcelain above the kitchen's working counter.
    for z in (16,17):
        p=(9,6,z)
        backing = baseline.get((8,6,z),{})
        if backing.get('key')!='AzureStoneworkBlock' or backing.get('d',0)//8 not in (7,8,9,10,11):
            raise ValueError(f'Kitchen cabinet has no solid backing: {p}')
        if p in additions:  # replace only this generator's own generic wall panel
            interior.palace.cells.pop(p); additions.pop(p); labels.pop(p)
        put(p,'AzureCabinetryBlock',13,'H1','皇家餐具吊柜',3)

    # Same conservative navigation/enclosure checks as the established generator.
    # Curtains have no collision and are omitted ONLY from this grid navigation
    # approximation; their original wall/window remains present.
    curtains={p:interior.palace.cells.pop(p) for p,(_,c) in additions.items()
              if c['key']=='AzureCanopyBlock'}
    try:
        interior.verify()
    finally:
        interior.palace.cells.update(curtains)
    for p,c in baseline.items():
        if interior.cell(p)!=c:
            raise ValueError(f'R8 content changed at {p}')
    if set(additions)&occupied:
        raise ValueError('An addition overlaps a reserved or derived R8 cell')
    return interior,additions,labels


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output',type=Path,default=ROOT/'blueprints/azure-palace/royal-interiors')
    parser.add_argument('--room',help='H1/H2/B/K1..K4/R1..R4; exports only this room, not the whole building')
    parser.add_argument('--preview-meshes',type=Path)
    parser.add_argument('--preview-dir',type=Path)
    args=parser.parse_args()
    interior,additions,labels=build()
    if args.room and args.room not in {r for r,_ in additions.values()}:
        parser.error('Room has no changes: '+args.room)
    selected={p:c for p,c in additions.items() if not args.room or c[0]==args.room}
    args.output.mkdir(parents=True,exist_ok=True)
    name='azure-palace-r8-royal-additions'+('-'+args.room.lower() if args.room else '')+'.json'
    title='蔚蓝童话宫殿 · R8 精装增量'+(' · '+args.room if args.room else '')+'（需 1.15.1）'
    make=interior.geometry['make_file']
    delta=make(args.output/name,title,selected)
    whole=None
    if not args.room:
        whole=make(args.output/'azure-fairy-palace-r9.json','蔚蓝童话宫殿 · R9 皇家陈设（需 1.15.1）',interior.palace.cells)
    manifest=dict(requires='荒野探险家 1.15.1',baseline='R8',
        baselineSha256=hashlib.sha256(BASE.read_bytes()).hexdigest(),placementAnchor=[20,0,-2],
        clearObstructions=False,changesExistingCells=False,retainsManualFurniture=True,
        additions=delta,whole=whole,rooms=dict(Counter(room for room,_ in selected.values())),
        operations=[dict(xyz=p,room=room,value=c,label=labels[p]) for p,(room,c) in sorted(selected.items())],
        evidence='生成时坐标/派生格/保守动线检查；Android 美术与交互待用户实测')
    (args.output/('manifest'+('-'+args.room.lower() if args.room else '')+'.json')).write_text(
        json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({k:manifest[k] for k in ('rooms','additions','whole')},ensure_ascii=False))
    if args.preview_meshes:
        module=runpy.run_path(str(ROOT/'scripts/New-AzurePalaceInterior.py'))
        directory=args.preview_dir or ROOT/'artifacts/azure-royal-1.15.1/preview'
        module['preview'](interior,args.preview_meshes,directory)
        index=directory/'index.html'
        content=index.read_text(encoding='utf-8').replace('步骤 4 的全宫殿布局','R9 皇家陈设布局').replace('荒野探险家 1.15.0','荒野探险家 1.15.1')
        index.write_text(content,encoding='utf-8')


if __name__=='__main__':
    main()
