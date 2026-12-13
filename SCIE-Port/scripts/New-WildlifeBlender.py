"""Original mobile wildlife. Execute build/export/render in the official Blender MCP.

Game Y-up -> Blender Z-up: (x,-z,y), a rotation with determinant +1.
Rigid per-bone meshes use native procedural animation, no skinning addon.
"""
from pathlib import Path
import math, json, hashlib, xml.etree.ElementTree as ET
import bpy, bmesh
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'artifacts/wildlife-blender'
ASSETS = ROOT / 'src/SCIEPort/Assets'
SCENE = 'Wildlife-0.91'
PALETTE = [(196,83,32),(243,220,184),(32,28,28),(83,48,32),
           (166,145,119),(222,201,171),(228,150,150),(252,242,221),
           (194,47,38),(233,166,48),(109,126,65),(210,143,66),
           (144,91,45),(79,126,100),(255,255,255),(94,83,73)]
BONES = {
 'Fox': {'Body':(None,(0,0,0)),'Head':('Body',(0,.62,-.52)),
         'Leg1':('Body',(-.21,.43,-.34)),'Leg2':('Body',(.21,.43,-.34)),
         'Leg3':('Body',(-.21,.43,.34)),'Leg4':('Body',(.21,.43,.34))},
 'Rabbit': {'Body':(None,(0,0,0)),'Head':('Body',(0,.54,-.4)),
            'Leg1':('Body',(-.16,.34,-.3)),'Leg2':('Body',(.16,.34,-.3)),
            'Leg3':('Body',(-.16,.34,.28)),'Leg4':('Body',(.16,.34,.28))},
 'Chicken': {'Body':(None,(0,0,0)),'Neck':('Body',(0,.43,-.16)),
             'Head':('Neck',(0,.18,-.08)), 'Leg1':('Body',(-.09,.23,0)),
             'Leg2':('Body',(.09,.23,0)), 'Wing1':('Body',(-.17,.43,.02)),
             'Wing2':('Body',(.17,.43,.02))},
 'Cat': {'Body':(None,(0,0,0)),'Head':('Body',(0,.45,-.33)),
         'Leg1':('Body',(-.12,.30,-.22)),'Leg2':('Body',(.12,.30,-.22)),
         'Leg3':('Body',(-.12,.30,.22)),'Leg4':('Body',(.12,.30,.22))}}

def coord(p): return (p[0],-p[2],p[1])
def game(p): return (p[0],p[2],-p[1])
def pivot(species,bone):
    parent,p = BONES[species][bone]
    return Vector(p)+(pivot(species,parent) if parent else Vector((0,0,0)))

def shape(species,bone,name,verts,faces,color):
    scene=bpy.data.scenes[SCENE]
    p=pivot(species,bone)
    mesh=bpy.data.meshes.new('MESH-'+species+'-'+name)
    mesh.from_pydata([coord(Vector(v)-p) for v in verts],[],faces)
    bm=bmesh.new(); bm.from_mesh(mesh); bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces)); bm.to_mesh(mesh); bm.free()
    mesh.materials.append(bpy.data.materials['MAT-wildlife'])
    uv=mesh.uv_layers.new(name='Atlas')
    for poly in mesh.polygons:
        # Every closed surface gets an explicit UV island inside its padded swatch.
        for j,li in enumerate(poly.loop_indices):
            swatch=color[poly.index] if isinstance(color,list) else color
            uv.data[li].uv=((swatch+(0.30 if j%2 else .70))/16, .30 if j<2 else .70)
    obj=bpy.data.objects.new('GEO-'+species+'-'+bone+'-'+name,mesh)
    scene.collection.objects.link(obj)
    obj.parent=bpy.data.objects['ARM-'+species+'-'+bone]
    return obj

def ell(s,b,n,c,r,m,segments=8,rings=4):
    vs=[(c[0],c[1]-r[1],c[2])]
    for j in range(1,rings):
        a=-math.pi/2+math.pi*j/rings
        for k in range(segments):
            t=math.tau*k/segments
            vs.append((c[0]+r[0]*math.cos(a)*math.cos(t),c[1]+r[1]*math.sin(a),c[2]+r[2]*math.cos(a)*math.sin(t)))
    vs.append((c[0],c[1]+r[1],c[2])); top=len(vs)-1
    fs=[]
    for k in range(segments):
        fs.append((0,1+k,1+(k+1)%segments))
        fs.append((top,1+(rings-2)*segments+(k+1)%segments,1+(rings-2)*segments+k))
    for j in range(rings-2):
        for k in range(segments):
            a=1+j*segments+k; d=1+j*segments+(k+1)%segments
            fs.append((a,d,d+segments,a+segments))
    return shape(s,b,n,vs,fs,m)

def sweep(s,b,n,points,radii,m,sides=6):
    vs=[]
    for i,p in enumerate(points):
        tangent=(Vector(points[min(i+1,len(points)-1)])-Vector(points[max(0,i-1)])).normalized()
        u=tangent.cross(Vector((0,1,0)) if abs(tangent.y)<.9 else Vector((1,0,0))).normalized(); v=tangent.cross(u)
        for k in range(sides):
            t=math.tau*k/sides; vs.append(Vector(p)+radii[i]*(u*math.cos(t)+v*math.sin(t)))
    fs=[tuple(range(sides-1,-1,-1)),tuple(range(len(vs)-sides,len(vs)))]
    for i in range(len(points)-1):
        for k in range(sides):
            a=i*sides+k; d=i*sides+(k+1)%sides; fs.append((a,d,d+sides,a+sides))
    return shape(s,b,n,vs,fs,m)

def ear(s,n,x,y,z,w,h,m):
    shape(s,'Head',n,[(x-w,y,z-.045),(x+w,y,z-.045),(x,y+h,z+.01),
                     (x-w,y,z+.06),(x+w,y,z+.06),(x,y+h,z+.06)],
          [(0,1,2),(5,4,3),(0,3,4,1),(1,4,5,2),(2,5,3,0)],m)
    shape(s,'Head',n+'Inner',[(x-w*.55,y+.035,z-.047),(x+w*.55,y+.035,z-.047),
                           (x,y+h*.77,z-.005)],[(0,1,2)],6)

def face(s,center,radii,fur,chin,angle,width,height,tilt):
    # Continuous skull. Two flat temple facets contain recessed eyes and a narrow lid.
    vs=[]; fs=[]; colors=[]
    def add(indices,m):
        fs.append(indices); colors.append(m)
    angles=[0,angle-26,angle+26,115,150,180,210,245,360-angle-26,360-angle+26]
    for y,scale in [(-.95,.45),(-.305,1),(.36,.969),(.819,.671),(.994,.28)]:
        for a in map(math.radians,angles):
            vs.append(Vector((scale*math.sin(a),y,-scale*math.cos(a)+y*.17)))
    add(tuple(range(10)),chin)
    add(tuple(range(40,50)),fur)
    for j in range(4):
        for k in range(10):
            a=j*10+k; b=j*10+(k+1)%10
            quad=(a,b,b+10,a+10)
            if j!=1 or k not in (1,8):
                add(quad,chin if j==0 and k in (0,1,8,9) else fur)
                continue
            mid=(vs[a]+vs[b])*.199+(vs[a+10]+vs[b+10])*.301
            tangent=(vs[b]-vs[a]).normalized()
            inward=Vector((-mid.x,0,-mid.z)).normalized()
            start=len(vs)
            for scale,depth in [(1.13,0),(1,.013)]:
                for i in range(8):
                    u=math.cos(math.radians(202.5+45*i))
                    v=math.sin(math.radians(202.5+45*i))
                    dy=v*height+u*tilt*(1 if k==1 else -1)
                    vs.append(mid+tangent*(scale*u*width)+Vector((0,scale*dy,0))+depth*inward)
            for i,q in enumerate(quad):
                v=start+2*i
                add((q,v,v+1),fur)
                add((q,quad[(i+1)%4],start+(2*i+2)%8,v+1),fur)
            for i in range(8):
                v=start+i; w=start+(i+1)%8
                add((v,w,w+8,v+8),3 if i in (4,5,6) else 12 if s=="Fox" else fur)
            add(tuple(range(start+8,start+16)),2)
    shape(s,'Head','FacetedSkull',[Vector(center)+Vector(radii)*v for v in vs],fs,colors)

def contour(s,b,n,rows,m,vertical=False,count=8):
    """Loft elliptical cross sections along the spine or up a limb."""
    vs=[]; fs=[]; colors=[]
    for x,y,z,w,h in rows:
        for k in range(count):
            a=math.tau*k/count
            dx=w*math.sin(a); dy=h*math.cos(a)
            vs.append((x+dx,y,z-dy) if vertical else (x+dx,y+dy,z))
    for i in range(len(rows)-1):
        for k in range(count):
            a=i*count+k; d=i*count+(k+1)%count
            fs.append((a,d,d+count,a+count))
            colors.append(m(i,k) if callable(m) else m)
    fs.extend([tuple(range(count)),tuple(range(len(vs)-count,len(vs)))])
    colors.extend([colors[0],colors[-1]])
    shape(s,b,n,vs,fs,colors)

def fox():
    s='Fox'
    contour(s,'Body','Mantle',[(0,.66,-.56,.12,.14),(0,.566,-.395,.221,.283),(0,.525,-.18,.245,.246),(0,.544,.135,.199,.193),(0,.531,.362,.232,.229),(0,.525,.515,.15,.155)],lambda i,k: 1 if i<2 and k in (4,5) else 0,False,10)
    contour(s,'Body','Bib',[(0,.265,-.392,.024,.02),(0,.418,-.436,.166,.109),(0,.605,-.47,.187,.137),(0,.719,-.478,.141,.119)],1,True,6)
    contour(s,'Body','Plume',[(0,.537,.412,.124,.12),(.044,.484,.72,.172,.18),(.132,.35,.973,.208,.222),(.224,.295,1.20,.153,.167),(.31,.329,1.395,.098,.098),(.408,.406,1.522,.009,.012)],lambda i,k:1 if i>=3 else 0,False,7)
    face(s,(0,.763,-.597),(.218,.182,.228),0,1,39,.171,.119,.017)
    contour(s,'Head','Snout',[(0,.671,-.99,.041,.031),(0,.672,-.919,.081,.064),(0,.686,-.792,.112,.085),(0,.697,-.678,.159,.125)],lambda i,k:0 if k in (0,7) else 1)
    ell(s,'Head','Nose',(0,.688,-.986),(.052,.038,.039),2,7,3)
    for d in (-1,1):
        contour(s,'Head','Ear',[(d*.118,.835,-.548,.105,.075),(d*.15,.945,-.525,.076,.05),(d*.182,1.084,-.498,.012,.012)],lambda i,k:3 if k in (2,3,4) else 0,True,6)
        contour(s,'Head','EarTuft',[(d*.125,.888,-.61,.053,.009),(d*.164,1.03,-.546,.007,.008)],1,True,5)
        contour(s,'Head','WhiskerPad',[(d*.083,.672,-.866,.037,.029),(d*.128,.66,-.725,.069,.068),(d*.16,.665,-.597,.073,.077),(d*.227,.693,-.487,.009,.015)],1,False,6)
    for i in range(1,5):
        b='Leg'+str(i); x,_,z=pivot(s,b)
        hind=i>2
        contour(s,b,'Leg',[(x*.82,.053,z,.04,.047),(x*.85,.185,z+.061 if hind else z+.016,.039,.045),(x*.83,.265,z+.05 if hind else z+.026,.052,.059),(x*.77,.376,z-.032 if hind else z,.091,.121 if hind else .088),(x*.64,.558,z,.11,.155 if hind else .1),(x*.59,.649,z,.071,.08)],lambda j,k:3 if j<2 else 0,True,5)
        ell(s,b,'Paw',(x*.82,.045,z-.044),(.061,.046,.096),3,5,3)

def rabbit():
    s='Rabbit'
    contour(s,'Body','Coat',[(0,.409,-.372,.124,.146),(0,.372,-.247,.191,.212),(0,.343,-.062,.211,.227),(0,.357,.156,.263,.296),(0,.349,.34,.223,.248),(0,.353,.449,.133,.128)],lambda i,k:7 if k in (4,5) else (5 if i<2 else 4),False,10)
    ell(s,'Body','Cotton',(0,.434,.478),(.112,.112,.11),7,8,4)
    face(s,(0,.555,-.411),(.193,.181,.211),5,7,52,.147,.155,.016)
    for d in (-1,1):
        ell(s,'Head','Cheek',(d*.05,.481,-.553),(.078,.064,.09),7,8,4)
        contour(s,'Head','Ear',[(d*.064,.663,-.378,.048,.042),(d*.099,.789,-.322,.062,.043),(d*.147,1.005,-.236,.073,.046),(d*.166,1.108,-.19,.051,.033),(d*.172,1.146,-.166,.013,.011)],lambda i,k:6 if k in (0,7) and i in (1,2) else 4,True)
    ell(s,'Head','Nose',(0,.51,-.634),(.029,.021,.016),6,5,3)
    for i in range(1,5):
        b='Leg'+str(i); x,_,z=pivot(s,b)
        if i>2:
            ell(s,b,'Haunch',(x,.268,.203),(.135,.236,.201),4,8,5)
        else:
            contour(s,b,'Foreleg',[(x*.79,.051,z-.034,.038,.039),(x*.84,.165,z+.013,.046,.062),(x*.74,.29,z+.052,.083,.08),(x*.63,.422,z+.061,.074,.084)],5,True,6)
        ell(s,b,'Foot',(x if i>2 else x*.79,.046,z-.121 if i>2 else z-.079),(.08 if i>2 else .058,.052,.19 if i>2 else .102),5 if i>2 else 7,7,3)

def chicken():
    s='Chicken'
    contour(s,'Body','Breast',[(0,.421,-.254,.093,.144),(0,.378,-.163,.183,.22),(0,.364,.009,.237,.24),(0,.397,.193,.209,.195),(0,.478,.309,.104,.098)],7,False,8)
    contour(s,'Neck','Cape',[(0,.393,-.121,.169,.138),(0,.49,-.157,.156,.14),(0,.601,-.202,.116,.105),(0,.699,-.245,.094,.097)],lambda i,k:5 if i==0 and k in (2,5) else 7,True,6)
    face(s,(0,.699,-.254),(.111,.113,.135),7,7,60,.133,.133,0)
    contour(s,'Head','Bill',[(0,.646,-.473,.007,.006),(0,.672,-.408,.046,.033),(0,.68,-.353,.062,.046)],9,False,6)
    for i,(h,z) in enumerate([(.049,-.332),(.082,-.272),(.07,-.212),(.042,-.168)]):
        contour(s,'Head','Crest',[(0,.766,z,.022,.044),(0,.806,z+.008,.029,.043),(0,.801+h,z+.038,.009,.012)],8,True,5)
    for d in (-1,1):
        ell(s,'Head','Wattle',(d*.017,.606,-.355),(.024,.053,.026),8,5,3)
        b='Wing1' if d<0 else 'Wing2'
        contour(s,b,'Wing',[(d*.161,.426,-.119,.036,.063),(d*.201,.401,.002,.074,.133),(d*.206,.405,.144,.063,.115),(d*.133,.455,.309,.014,.023)],lambda i,k:5 if i==2 or k in (3,4) else 7)
        for j in range(2):
            contour(s,b,'Coverts',[(d*.247,.438-j*.059,.026,.017,.046),(d*.258,.445-j*.061,.121,.025,.047),(d*.205,.474-j*.054,.253,.008,.014)],7 if j==0 else 5,False,4)
        for i in range(3):
            contour(s,'Body','Flight',[(d*.034,.474,.222,.047,.047),(d*(.046+i*.024),.607-i*.043,.363,.064,.082),(d*(.036+i*.03),.699-i*.06,.462+i*.025,.039,.047),(d*(.025+i*.031),.708-i*.071,.524+i*.021,.008,.009)],(3,12,5)[i],False,4)
    for i in [1,2]:
        b='Leg'+str(i); x,_,_=pivot(s,b)
        contour(s,b,'Leg',[(x,.036,-.021,.018,.017),(x,.136,.008,.022,.024),(x,.197,.021,.061,.064),(x,.274,.012,.069,.073)],lambda i,k:9 if i==0 else 7,True,6)
        for d in (-1,0,1): sweep(s,b,'Toe',[(x,.032,-.008),(x+d*.053,.018,-.128)],[.015,.006],9,4)

def cat():
    s='Cat'
    ell(s,'Body','SlenderTorso',(0,.34,.015),(.16,.17,.37),11)
    ell(s,'Body','Bib',(0,.33,-.24),(.14,.16,.13),7)
    sweep(s,'Body','UprightTail',[(0,.36,.32),(.03,.43,.53),(.09,.66,.64),(.12,.85,.62),(.12,.94,.53)],[.046,.045,.04,.035,.025],11)
    for j in range(3): ell(s,'Body','TailBand'+str(j),(.09+j*.014,.65+j*.09,.64),(.042,.035,.042),12,6,3)
    ell(s,'Head','Skull',(0,.51,-.35),(.16,.14,.145),11)
    for side in [-1,1]:
        ear(s,'PointedEar'+str(side),side*.10,.59,-.33,.065,.17,11)
        ell(s,'Head','Muzzle'+str(side),(side*.045,.46,-.47),(.06,.045,.05),7,6,3)
        ell(s,'Head','GreenEye'+str(side),(side*.107,.535,-.46),(.034,.033,.016),13,8,3)
        ell(s,'Head','Pupil'+str(side),(side*.107,.535,-.476),(.009,.027,.005),2,6,3)
        for j in range(2): sweep(s,'Head','Whisker'+str(side)+str(j),[(side*.065,.46-j*.015,-.49),(side*.21,.47-j*.028,-.50)],[.003,.001],7,3)
    ell(s,'Head','PinkNose',(0,.48,-.508),(.025,.018,.015),6,4,3)
    for j in range(3): ell(s,'Head','ForeheadStripe'+str(j),((j-1)*.045,.615,-.405),(.012,.026,.027),12,4,3)
    for i in range(1,5):
        b='Leg'+str(i); x,y,z=pivot(s,b)
        sweep(s,b,'Leg',[(x,.30,z),(x,.075,z)],[.045,.028],11)
        ell(s,b,'WhitePaw',(x,.045,z-.035),(.05,.043,.075),7,6,3)

def build():
    if bpy.data.scenes.get(SCENE): raise RuntimeError('Wildlife scene already exists; inspect before rebuilding')
    OUT.mkdir(parents=True,exist_ok=True)
    scene=bpy.data.scenes.new(SCENE); bpy.context.window.scene=scene
    scene.world=bpy.data.worlds.new('WORLD-wildlife'); scene.world.use_nodes=True
    scene.world.node_tree.nodes['Background'].inputs['Color'].default_value=(.16,.18,.21,1)
    scene.world.node_tree.nodes['Background'].inputs['Strength'].default_value=.65
    image=bpy.data.images.new('WildlifePalette',width=128,height=8)
    pixels=[]
    for y in range(8):
        for x in range(128):
            rgb=PALETTE[x//8]; noise=((x*17+y*31)%7-3)*.004
            pixels.extend([max(0,min(1,c/255+noise)) for c in rgb]+[1])
    image.pixels=pixels; image.filepath_raw=str(ASSETS/'Textures/WildlifePalette.png'); image.file_format='PNG'; image.save()
    mat=bpy.data.materials.new('MAT-wildlife'); mat.use_nodes=True
    tex=mat.node_tree.nodes.new('ShaderNodeTexImage'); tex.image=image; tex.interpolation='Closest'
    bsdf=mat.node_tree.nodes.get('Principled BSDF'); bsdf.inputs['Roughness'].default_value=.87
    mat.node_tree.links.new(tex.outputs['Color'],bsdf.inputs['Base Color'])
    for index,(s,bones) in enumerate(BONES.items()):
        for b,(parent,p) in bones.items():
            obj=bpy.data.objects.new('ARM-'+s+'-'+b,None); scene.collection.objects.link(obj)
            if parent: obj.parent=bpy.data.objects['ARM-'+s+'-'+parent]; obj.location=coord(p)
            else: obj.location=(index*1.75,0,0)
    fox(); rabbit(); chicken(); cat()
    for s in BONES:
        # Export one native mesh per bone, including all disconnected decorative shells.
        for b in BONES[s]:
            objs=[o for o in scene.objects if o.type=='MESH' and o.parent==bpy.data.objects['ARM-'+s+'-'+b]]
            bpy.ops.object.select_all(action='DESELECT')
            for o in objs: o.select_set(True)
            bpy.context.view_layer.objects.active=objs[0]
            if len(objs)>1: bpy.ops.object.join()
            objs[0].name='GEO-'+s+'-'+b
    scene.render.engine='CYCLES'; scene.cycles.samples=24; scene.cycles.use_denoising=True
    scene.render.resolution_x=1600; scene.render.resolution_y=800; scene.render.resolution_percentage=100
    scene.view_settings.view_transform='AgX'
    cam=bpy.data.objects.new('CAM-wildlife',bpy.data.cameras.new('CAM-wildlife')); scene.collection.objects.link(cam)
    cam.data.type='ORTHO'; cam.data.ortho_scale=7.6; cam.location=(4.6,8,4)
    cam.rotation_euler=(Vector((2.6,0,.5))-cam.location).to_track_quat('-Z','Y').to_euler(); scene.camera=cam
    for name,pos,power,size in [('Key',(1,4,6),500,5),('Fill',(6,-2,4),350,4),('Rim',(-2,-3,4),400,3)]:
        light=bpy.data.lights.new('LGT-'+name,'AREA'); light.energy=power; light.shape='DISK'; light.size=size
        obj=bpy.data.objects.new('LGT-'+name,light); scene.collection.objects.link(obj); obj.location=pos
        obj.rotation_euler=(Vector((2.5,0,.3))-obj.location).to_track_quat('-Z','Y').to_euler()
    scene.render.image_settings.file_format='PNG'; scene.render.film_transparent=True
    bpy.ops.wm.save_as_mainfile(filepath=str(OUT/'wildlife.blend'))
    return {'scene':SCENE,'version':bpy.app.version_string,'species':list(BONES),'objects':len(scene.objects)}

def export():
    ns='http://www.collada.org/2005/11/COLLADASchema'; ET.register_namespace('',ns)
    reports={}
    for s,bones in BONES.items():
        def e(p,t,a=None,text=None):
            child=ET.SubElement(p,'{'+ns+'}'+t,a or {}); child.text=text; return child
        root=ET.Element('{'+ns+'}COLLADA',version='1.4.1')
        asset=e(root,'asset'); e(asset,'unit',{'name':'meter','meter':'1'}); e(asset,'up_axis',text='Y_UP')
        lib=e(root,'library_geometries'); count=0
        for b in bones:
            mesh=bpy.data.objects['GEO-'+s+'-'+b].data; mesh.calc_loop_triangles()
            pos=[]; normals=[]; uv=[]
            for tri in mesh.loop_triangles:
                ps=[Vector(game(mesh.vertices[i].co)) for i in tri.vertices]
                n=(ps[1]-ps[0]).cross(ps[2]-ps[0])
                if n.length<1e-9: raise RuntimeError('Degenerate triangle '+s+b)
                n.normalize()
                for p,li in zip(ps,tri.loops): pos.extend(p); normals.extend(n); uv.extend((mesh.uv_layers.active.data[li].uv.x,1-mesh.uv_layers.active.data[li].uv.y))
            mid=s+'_'+b; gm=e(e(lib,'geometry',{'id':mid,'name':b}),'mesh')
            for suffix,values,stride,fields in [('pos',pos,3,'XYZ'),('normal',normals,3,'XYZ'),('uv',uv,2,'ST')]:
                sid=mid+'_'+suffix; src=e(gm,'source',{'id':sid})
                e(src,'float_array',{'id':sid+'_array','count':str(len(values))},' '.join(f'{v:.7g}' for v in values))
                acc=e(e(src,'technique_common'),'accessor',{'source':'#'+sid+'_array','count':str(len(values)//stride),'stride':str(stride)})
                for f in fields: e(acc,'param',{'name':f,'type':'float'})
            e(e(gm,'vertices',{'id':mid+'_vertices'}),'input',{'semantic':'POSITION','source':'#'+mid+'_pos'})
            tri=e(gm,'triangles',{'count':str(len(pos)//9)})
            for i,(semantic,suffix) in enumerate([('VERTEX','vertices'),('NORMAL','normal'),('TEXCOORD','uv')]):
                a={'semantic':semantic,'source':'#'+mid+'_'+suffix,'offset':str(i)}
                if i==2:a['set']='0'
                e(tri,'input',a)
            e(tri,'p',text=' '.join(str(i) for i in range(len(pos)//3) for j in range(3))); count+=len(pos)//9
        visual=e(e(root,'library_visual_scenes'),'visual_scene',{'id':'Scene'}); nodes={}
        for b,(parent,p) in bones.items():
            node=e(nodes[parent] if parent else visual,'node',{'id':b,'name':b,'type':'NODE'}); nodes[b]=node
            e(node,'matrix',{'sid':'transform'},f'1 0 0 {p[0]} 0 1 0 {p[1]} 0 0 1 {p[2]} 0 0 0 1')
            e(node,'instance_geometry',{'url':'#'+s+'_'+b})
        e(e(root,'scene'),'instance_visual_scene',{'url':'#Scene'})
        path=ASSETS/'Models'/f'{s}.dae'; ET.indent(root); ET.ElementTree(root).write(path,encoding='utf-8',xml_declaration=True)
        reports[s]={'triangles':count,'bones':len(bones),'sha256':hashlib.sha256(path.read_bytes()).hexdigest()}
    (OUT/'manifest.json').write_text(json.dumps(reports,indent=2)+'\n')
    return reports

def render(view='overview'):
    scene=bpy.data.scenes[SCENE]; bpy.context.window.scene=scene
    cam=scene.camera
    for i,s in enumerate(BONES): bpy.data.objects['ARM-'+s+'-Body'].location=(0,i*1.75,0) if view=='side' else (i*1.75,0,0)
    pos={'overview':(4.6,8,4),'side':(9,2.6,2.6),'back':(2.6,-9,2.4)}[view]
    target=(0,2.15,.5) if view=='side' else (2.6,0,.5)
    cam.data.ortho_scale=8.6 if view=='side' else 7.6
    cam.location=pos; cam.rotation_euler=(Vector(target)-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(OUT/(view+'.png')); bpy.ops.render.render(write_still=True)
    return {'path':scene.render.filepath}

def portraits():
    scene=bpy.data.scenes[SCENE]
    cam=scene.camera
    scene.cycles.samples=16
    scene.render.resolution_x=1740
    scene.render.resolution_y=630
    for i,(s,scale,z) in enumerate([('Chicken',1.38,.03),('Rabbit',1,.04),('Fox',.99,.02)]):
        obj=bpy.data.objects['ARM-'+s+'-Body']
        obj.location=((4.17,2.99,1.075)[i],0,z)
        obj.scale=(scale,)*3
        obj.rotation_euler.z=.82 if s=="Fox" else .65
    bpy.data.objects['ARM-Cat-Body'].hide_render=True
    for obj in scene.objects:
        if obj.name.startswith('GEO-Cat'): obj.hide_render=True
    cam.data.ortho_scale=4.61
    cam.location=(2.5,8,2.35)
    cam.rotation_euler=(Vector((2.5,0,.62))-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(OUT/'faces.png')
    bpy.ops.render.render(write_still=True)

if __name__=='__main__':
    build()
    print(export())
    scene=bpy.data.scenes[SCENE]
    scene.cycles.samples=6

    for view in ('overview','back','side'): render(view)
    portraits()
