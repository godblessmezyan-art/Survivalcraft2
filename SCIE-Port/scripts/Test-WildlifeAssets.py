"""Validate exported rest geometry independently of Blender and the C# runtime."""
from pathlib import Path
import math, xml.etree.ElementTree as E
ROOT=Path(__file__).resolve().parents[1]/'src/SCIEPort/Assets/Models'
ns={'c':'http://www.collada.org/2005/11/COLLADASchema'}
checks=0
for name in ['Fox','Rabbit','Chicken','Cat','SandScorpion','FiddlerCrab','MossbackTurtle','CloudwingRay','RoyalGuard','CastleGuard','RoyalArcher','Yeti','Anubis','AnubisHeart','Ammit']:
    r=E.parse(ROOT/(name+'.dae')).getroot()
    assert r.find('c:asset/c:up_axis',ns).text=='Y_UP'
    for mesh in r.findall('.//c:geometry/c:mesh',ns):
        sources={s.get('id'):[float(v) for v in s.find('c:float_array',ns).text.split()] for s in mesh.findall('c:source',ns)}
        tri=mesh.find('c:triangles',ns)
        vertices=mesh.find('c:vertices/c:input',ns).get('source')[1:]
        normal=next(x for x in tri.findall('c:input',ns) if x.get('semantic')=='NORMAL').get('source')[1:]
        uv=next(x for x in tri.findall('c:input',ns) if x.get('semantic')=='TEXCOORD').get('source')[1:]
        pos=sources[vertices];norm=sources[normal];tex=sources[uv]
        assert all(math.isfinite(v) for values in sources.values() for v in values)
        assert all(0<=v<=1 for v in tex)
        indices=[int(x) for x in tri.find('c:p',ns).text.split()]
        assert len(indices)==int(tri.get('count'))*9
        if name in ('Fox','Rabbit','Chicken') and vertices.startswith(name+'_Head'):
            # The dark eye polygons share their whole boundary with the eyelids.
            dark=set(); skin=set()
            for j in range(0,len(indices),3):
                x=indices[j]*3
                color=int(tex[indices[j+2]*2]*16)
                assert color!=14, 'detached white glint'
                (dark if color==2 else skin).add(tuple(pos[x:x+3]))
            rim=dark & skin
            assert len(rim)==16 and all((-x,y,z) in rim for x,y,z in rim), name
        for offset in range(0,len(indices),9):
            p=[pos[indices[offset+j]*3:indices[offset+j]*3+3] for j in [0,3,6]]
            u=[p[1][k]-p[0][k] for k in range(3)];v=[p[2][k]-p[0][k] for k in range(3)]
            cross=[u[1]*v[2]-u[2]*v[1],u[2]*v[0]-u[0]*v[2],u[0]*v[1]-u[1]*v[0]]
            assert sum(c*c for c in cross)>1e-18
            n=norm[indices[offset+1]*3:indices[offset+1]*3+3]
            assert abs(sum(x*x for x in n)-1)<1e-5
            assert sum(a*b for a,b in zip(cross,n))>0
            checks+=1
    print(name,'finite UV/normal/winding/nondegenerate geometry passed')
def dimensions(name):
    r = E.parse(ROOT / (name + '.dae')).getroot()
    meshes = {g.get('id'): g.find('c:mesh', ns) for g in r.findall('.//c:geometry', ns)}
    points = []

    def visit(node, origin):
        transform = list(map(float, node.find('c:matrix', ns).text.split()))
        position = [origin[i] + transform[4 * i + 3] for i in range(3)]
        mesh_ref = node.find('c:instance_geometry', ns)
        if mesh_ref is not None:
            mesh = meshes[mesh_ref.get('url')[1:]]
            source_id = mesh.find('c:vertices/c:input', ns).get('source')[1:]
            source = next(s for s in mesh.findall('c:source', ns) if s.get('id') == source_id)
            xyz = list(map(float, source.find('c:float_array', ns).text.split()))
            points.extend([xyz[j + i] + position[i] for i in range(3)] for j in range(0, len(xyz), 3))
        for child in node.findall('c:node', ns):
            visit(child, position)

    for node in r.findall('.//c:visual_scene/c:node', ns):
        visit(node, (0, 0, 0))
    if name in ('Yeti', 'Anubis'):
        root = r.find('.//c:visual_scene/c:node/c:matrix', ns)
        assert list(map(float, root.text.split())) == [1,0,0,0, 0,0,1,0, 0,-1,0,0, 0,0,0,1]
        points = [(x, z, -y) for x, y, z in points]
    minimum = min(p[1] for p in points)
    if name == 'CloudwingRay':
        assert .10 <= minimum < .27, name + ' belly stays above ground at rest'
    else:
        assert 0 <= minimum < .018, name + ' feet nearly touch the ground'
    return tuple(max(p[i] for p in points) - min(p[i] for p in points) for i in range(3))

sx, sy, sz = dimensions('SandScorpion')
cx, cy, cz = dimensions('FiddlerCrab')
assert .78 <= sx <= .91 and .43 <= sy <= .53 and .90 <= sz <= 1.04, 'scorpion body envelope'
assert .44 <= cx <= .55 and .20 <= cy <= .28 and .35 <= cz <= .47, 'crab body envelope'
assert cy < .55 * sy and cx < .65 * sx, 'crab reads as the smaller creature'
yx, yy, yz = dimensions('Yeti')
assert 2.20 < yx < 2.38 and 2.7 < yy < 2.9 and 1.35 < yz < 1.55, 'yeti silhouette after native root rotation'
ax, ay, az = dimensions('Anubis')
assert 1.19 < ax < 1.26 and 2.96 < ay < 3.01 and .90 < az < .98
mx, my, mz = dimensions('Ammit')
assert 1.3 < mx <= 1.4 and 1.7 < my < 1.8 and 3 < mz < 3.1, 'Ammit jaw and shoulder envelope'
tx, ty, tz = dimensions('MossbackTurtle')
rx, ry, rz = dimensions('CloudwingRay')
assert 2.4 <= tx <= 2.7 and 1.68 <= ty <= 1.86 and 3.82 <= tz <= 4.12, 'turtle envelope'
assert 6.85 <= rx <= 7.15 and .55 <= ry <= .82 and 4.60 <= rz <= 5.10, 'ray envelope'
assert rx > tz * 1.65, 'the spread wings read substantially wider than the turtle'
print(f'Turtle rest bounds {tx:.3f} x {ty:.3f} x {tz:.3f}; ray {rx:.3f} x {ry:.3f} x {rz:.3f}')
print('Wildlife triangle checks:', checks)
print(f'Scorpion rest bounds {sx:.3f} x {sy:.3f} x {sz:.3f}; crab {cx:.3f} x {cy:.3f} x {cz:.3f}')
gx, gy, gz = dimensions('RoyalGuard')
assert .90 <= gx <= 1.05 and 2.2 <= gy <= 2.35 and .55 <= gz <= .75, 'standing royal guard envelope'
print(f'Royal guard rest bounds {gx:.3f} x {gy:.3f} x {gz:.3f}')
gx, gy, gz = dimensions('CastleGuard')
assert 1.15 <= gx <= 1.40 and 2.8 <= gy <= 3.0 and .70 <= gz <= .90, 'castle guard and equipment envelope'
print(f'Castle guard rest bounds {gx:.3f} x {gy:.3f} x {gz:.3f}')
gx, gy, gz = dimensions('RoyalArcher')
assert .90 <= gx <= 1.05 and 2.2 <= gy <= 2.35 and .60 <= gz <= .78, 'archer and bow rest envelope'
print(f'Royal archer rest bounds {gx:.3f} x {gy:.3f} x {gz:.3f}')
