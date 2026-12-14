"""Build the original toys in Blender. Coordinates here are X right, Y up, Z back.
Run from the repo root with blender -b -t 6 -P Art/sculpt.py
"""
import bpy, bmesh, hashlib
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
from math import sin, cos, pi, sqrt, exp, radians, copysign
import os, sys, struct, random, array, time

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
sys.path.insert(0, os.path.join(ROOT, 'Art'))
TAU=2*pi
V=Vector
FELT,THREAD,SHELL,CHROME,BULB,VELOUR,GLASS=range(7)
MILK='fff0d2'; INK='44232b'; CHOC='633427'; ROSE='fb8782'; MINT='56c9b6'
GOLD='ffb729'; PEACH='f98659'; RED='ee5046'; LEAF='84bd54'; SKY='67c5ea'
HONEY='cf8743'; SAND='ffd590'; TEAL='188986'; BERRY='ed4e67'; INDIGO='494989'
WHT='fffaf1'; LAV='bb9ee9'; PINK='ffa5be'; DARK='224855'
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
assets={}
materials={}
active=None
def rgb(c):return tuple(int(c[i:i+2],16) for i in (0,2,4))
def linear(v):return ((v/255+.055)/1.055)**2.4 if v>10 else v/3294.6
def mat(c,k,mask):
    key=c,k,mask
    if key in materials:return materials[key]
    m=bpy.data.materials.new(['Fleece','Stitch','Glaze','Chrome','Light','Velour','Glass'][k]+' '+c+' '+str(mask))
    m.diffuse_color=(*[linear(v) for v in rgb(c)],1)
    m['finish']=k;m['mask']=mask;m['albedo']=c
    m.use_nodes=True
    shader=m.node_tree.nodes.get('Principled BSDF')
    shader.inputs['Base Color'].default_value=m.diffuse_color
    shader.inputs['Roughness'].default_value=[.94,.78,.23,.17,.52,.99,.12][k]
    if k in (FELT,VELOUR):shader.inputs['Sheen Weight'].default_value=.34
    if k==CHROME:shader.inputs['Metallic'].default_value=.65
    if k==BULB:
        shader.inputs['Emission Color'].default_value=m.diffuse_color
        shader.inputs['Emission Strength'].default_value=1.5
    materials[key]=m
    return m
def b(p):return V((p[0],p[2],p[1]))
def start(name):
    global active
    active=bpy.data.collections.new(name)
    scene.collection.children.link(active)
    assets[name]=active
def mesh(name,verts,faces,c,k=FELT,mask=0,origin=(0,0,0),rot=(0,0,0),smooth=True):
    data=bpy.data.meshes.new(name)
    data.from_pydata([b(p) for p in verts],[],[tuple(reversed(f)) for f in faces]);data.update()
    ob=bpy.data.objects.new(name,data);active.objects.link(ob)
    data.materials.append(mat(c,k,mask))
    ob.location=b(origin)
    ob.rotation_euler=tuple(-radians(v) for v in b(rot))
    if smooth:
        for p in data.polygons:p.use_smooth=True
    return ob
def sp(v,p):return copysign(abs(v)**p,v)
def ball(p,r,c,k=FELT,mask=0,rot=(0,0,0),n=16,e=1,taper=0,name='Stuffing'):
    if type(r) in (float,int):r=(r,r,r)
    h=max(5,n//2)
    vs=[(0,-r[1],0)]
    for j in range(1,h):
        a=pi*j/h-pi/2
        y=sp(sin(a),e);s=sp(cos(a),e)*(1+taper*y)
        for i in range(n):
            u=TAU*i/n
            vs.append((r[0]*s*sp(sin(u),e),y*r[1],r[2]*s*sp(cos(u),e)))
    vs.append((0,r[1],0))
    fs=[]
    for i in range(n):
        a=i+1;d=(i+1)%n+1
        fs.extend([(0,d,a),(len(vs)-1,a+n*(h-2),d+n*(h-2))])
        for j in range(h-2):
            x=a+j*n;y=d+j*n
            fs.append((x,y,y+n,x+n))
    return mesh(name,vs,fs,c,k,mask,p,rot)
def cube(p,size,bevel,c,k=SHELL,mask=0,rot=(0,0,0),name='Enamel',segments=4):
    w,h,d=[i*.5 for i in size]
    vs=[(i*w,j*h,l*d) for i in (-1,1) for j in (-1,1) for l in (-1,1)]
    fs=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
    ob=mesh(name,vs,fs,c,k,mask,p,rot)
    if bevel:
        mod=ob.modifiers.new('Soft edge','BEVEL');mod.width=bevel;mod.segments=segments;mod.harden_normals=True
        norm=ob.modifiers.new('Panel planes','WEIGHTED_NORMAL');norm.keep_sharp=True;norm.weight=70
    return ob
def tube(points,r,c,k=THREAD,mask=0,n=8,closed=False,caps=True,name='Piping'):
    ps=list(map(V,points));rads=r if isinstance(r,(tuple,list)) else [r]*len(ps)
    vs=[];fs=[];up=None
    for i,p in enumerate(ps):
        fwd=(ps[(i+1)%len(ps)] if closed or i<len(ps)-1 else p) - (ps[i-1] if closed or i else p)
        fwd.normalize()
        if up is None:up=V((0,0,1)) if abs(fwd.z)<.85 else V((0,1,0))
        side=up.cross(fwd).normalized();up=fwd.cross(side).normalized()
        for j in range(n):
            a=TAU*j/n
            vs.append(p+(side*cos(a)+up*sin(a))*rads[i])
    for i in range(len(ps) if closed else len(ps)-1):
        a=i*n;d=((i+1)%len(ps))*n
        for j in range(n):
            q=(j+1)%n
            fs.append((a+j,a+q,d+q,d+j))
    if not closed:
        fs.extend([list(reversed(range(n))), list(range(len(vs)-n,len(vs)))])
        if caps:
            for i in (0,-1):ball(ps[i],rads[i],c,k,mask,n=8,name='Knot')
    return mesh(name,vs,fs,c,k,mask)
def curve(a,b,d,r,c=INK,k=THREAD,mask=0,steps=9,n=7):
    pts=[]
    for j in range(steps):
        t=j/(steps-1)
        pts.append(V(a)*((1-t)**2)+V(b)*(2*t*(1-t))+V(d)*(t*t))
    tube(pts,r,c,k,mask,n=n)
def hoop(p,r,thick,c,k=THREAD,mask=0,plane='xy',n=36):
    a,d=(r,r) if type(r) in (float,int) else r
    def v(i):
        x=a*cos(TAU*i/n);y=d*sin(TAU*i/n)
        return V(p)+V((x,y,0) if plane=='xy' else (x,0,y) if plane=='xz' else (0,y,x))
    tube([v(i) for i in range(n)],thick,c,k,mask,n=9,closed=True)
def lathe(p,rings,c,k=SHELL,mask=0,n=40,rot=(0,0,0),name='Turned'):
    vs=[];fs=[]
    for y,r in rings:
        for i in range(n):vs.append((sin(TAU*i/n)*r,y,cos(TAU*i/n)*r))
    for i in range(len(rings)-1):
        for j in range(n):
            a=i*n+j;d=i*n+(j+1)%n
            fs.append((a,d,d+n,a+n))
    fs.extend([list(reversed(range(n))),list(range(len(vs)-n,len(vs)))])
    return mesh(name,vs,fs,c,k,mask,p,rot)
def star(p,r,c=GOLD,k=FELT,mask=0,points=5,deep=.47,turn=0,depth=.4):
    vs=[];fs=[];n=points*6
    outline=[]
    for i in range(points*2):
        a=-TAU*i/(points*2)+turn
        f=(deep if i%2 else 1)
        outline.append(V((sin(a)*f,cos(a)*f)))
    for z,s in [(-depth,.05),(-depth*.98,.56),(-depth*.74,.88),(0,1),(depth*.74,.88),(depth*.98,.56),(depth,.05)]:
        for i,point in enumerate(outline):
            for q in (point.lerp(outline[i-1],.26),point,point.lerp(outline[(i+1)%len(outline)],.26)):
                vs.append((q.x*s*r*1.13,q.y*s*r*1.13,z*r))
    for i in range(6):
        for j in range(n):
            a=i*n+j;d=i*n+(j+1)%n
            fs.append((a,d,d+n,a+n))
    fs.extend([list(reversed(range(n))),list(range(len(vs)-n,len(vs)))])
    ob=mesh('Star',vs,fs,c,k,mask,p)
    mod=ob.modifiers.new('Puffed tips','SUBSURF');mod.levels=1;mod.render_levels=1
    return ob
def smile(p,s=1,cat=False,c=INK):
    x,y,z=p
    if cat:
        for t in (-1,1):curve(p,(x+.043*s*t,y-.076*s,z),(x+.091*s*t,y-.012*s,z+.005*s),.013*s,c)
    else:curve((x-.056*s,y,z),(x,y-.082*s,z-.014*s),(x+.056*s,y,z),.014*s,c)
def face(p,sep=.168,s=1,mood='happy',blush=True,offset=.025,eyes=True,eyeZ=None):
    x,y,z=p
    for t in (-1,1):
        ex=x+sep*t;ez=z+offset if eyeZ is None else eyeZ
        if mood in ('sleep','joy','wink') and (mood!='wink' or t<0):
            d=(.061 if mood!='sleep' else -.05)*s
            curve((ex-.047*s,y,ez-.004),(ex,y+d,ez-.018),(ex+.047*s,y,ez-.004),.014*s)
        elif eyes:
            ball((ex,y,ez),(.035*s,.047*s,.026*s),INK,SHELL,n=12,name='Bead')
            ball((ex-.009*s,y+.018*s,ez-.023*s),.009*s,WHT,BULB,n=8)
        if blush:
            ball((x+t*(sep+.037*s),y-.067*s,z+offset+.022*s),(.052*s,.028*s,.018*s),ROSE,FELT,rot=(0,-t*20,0),n=12,name='Rouge')
    if mood=='cat':
        ball((x,y-.024*s,z-.008*s),(.029*s,.018*s,.015*s),CHOC,THREAD,n=10)
        smile((x,y-.045*s,z-.012*s),.81*s,True)
    elif mood=='open':
        ball((x,y-.08*s,z-.008*s),(.048*s,.06*s,.014*s),INK,THREAD,n=12)
        ball((x,y-.106*s,z-.018*s),(.035*s,.025*s,.009*s),ROSE,THREAD,n=10)
    elif mood!='none':smile((x,y-.044*s,z-.008*s),s)
def feet(c=HONEY,y=-.30,x=.22,z=-.18,size=.114,mask=1):
    for t in (-1,1):ball((t*x,y,z),(size,size*.96,size*1.32),c,FELT,mask,rot=(12,t*10,t*13),n=14)
def roundears(y=.33,x=.28,z=0,size=.119,c=HONEY,inside=ROSE,mask=1):
    for t in (-1,1):
        ball((t*x,y,z),(size,size,.74*size),c,FELT,mask,n=16)
        ball((t*x,y,z-.62*size),(.61*size,.65*size,.22*size),inside,n=12)
def crown(x,y,z,s):
    lathe((x,y,z),[(-.04*s,.135*s),(-.03*s,.16*s),(.056*s,.17*s)],GOLD,SHELL,n=24)
    for i in range(5):
        a=TAU*i/5
        xx=x+sin(a)*.14*s;zz=z+cos(a)*.14*s
        lathe((xx,y,zz),[(.015*s,.094*s),(.152*s,.009*s)],GOLD,SHELL,n=8)
        ball((xx,y+.15*s,zz),.027*s,WHT,SHELL,n=10)
    ball((x,y+.013*s,z-.159*s),(.041*s,.046*s,.023*s),BERRY,SHELL,n=12)

def collider(verts):
    # A support map retains the outline of a snout or handle. Most hulls need
    # fewer than 50 vertices, even for models with hundreds of sewn details.
    dirs=[V(d) for d in ((1,0,0),(0,1,0),(0,0,1),(-1,0,0),(0,-1,0),(0,0,-1))]
    for j in range(56):
        z=(j+.5)/28-1
        r=sqrt(1-z*z);a=j*2.39996323
        dirs.append(V((cos(a)*r,sin(a)*r,z)))
    support=set(tuple(max(verts,key=d.dot)) for d in dirs)
    bm=bmesh.new()
    for p in sorted(support):bm.verts.new(p)
    bmesh.ops.convex_hull(bm,input=list(bm.verts),use_existing_faces=False)
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.verts.index_update()
    vs=[b(v.co)*.957 for v in bm.verts]
    indices=[v.index for f in bm.faces for v in reversed(list(f.verts))]
    bm.free()
    return vs,indices

def export():
    # Keep a native, editable Blender source. The small interleaved mesh pack avoids
    # loading extra rigs, textures, or per-piece materials on mobile/WebGL.
    deps=bpy.context.evaluated_depsgraph_get()
    outdir=os.path.join(ROOT,'Assets','Resources','Models')
    os.makedirs(outdir,exist_ok=True)
    os.makedirs(os.path.join(ROOT,'Logs'),exist_ok=True)
    temporary=os.path.join(ROOT,'Logs','Arcade.bytes.new')
    out=open(temporary,'wb')
    out.write(struct.pack('<4sI',b'CLW3',len(assets)))
    rng=random.Random(135)
    dirs=[]
    for i in range(20):
        phi=i*2.39996323;w=(i+.5)/20;u=sqrt(1-w*w)
        dirs.append(V((u*sin(phi),u*cos(phi),w)))
    total=0;tris=0; fingerprints={}
    for index,(name,coll) in enumerate(assets.items()):
        vs=[];ns=[];cs=[];ids=[];fs=[]
        for ob in coll.objects:
            obj=ob.evaluated_get(deps)
            data=obj.to_mesh()
            m=ob.data.materials[0]
            offset=len(vs)
            world=obj.matrix_world
            norm=world.to_3x3().inverted().transposed()
            for vt in data.vertices:
                vs.append(world@vt.co)
                ns.append((norm@vt.normal).normalized())
                cs.append((*rgb(m['albedo']),m['finish'],m['mask']))
            data.calc_loop_triangles()
            for tri in data.loop_triangles:
                a,b0,d=[x+offset for x in tri.vertices]
                # Reflecting Blender Y/Z flips the face normal. Restore its winding.
                fs.append((a,b0,d))
                ids.extend((a,d,b0))
            obj.to_mesh_clear()
        # AO is baked into the model, never into the dynamic cabinet light.
        tree=BVHTree.FromPolygons(vs,fs,all_triangles=True)
        out.write(struct.pack('<H',len(name)))
        out.write(name.encode('ascii'));out.write(struct.pack('<II',len(vs),len(ids)))
        assert len(vs)<65535
        shape=hashlib.sha256()
        for p,n,c in zip(vs,ns,cs):
            rot=n.to_track_quat('Z','Y')
            point=p+n*.0022
            maxd=.22 if not name.startswith('rig_') else .29
            weight=0
            for direction in dirs:
                hit=tree.ray_cast(point,rot@direction,maxd)[3]
                if hit is not None:weight+=1-hit/maxd
            occ=max(.43,1.-weight*.045)
            xyz=struct.pack('<3h',*[round(v*8192) for v in b(p)])
            shape.update(xyz)
            out.write(xyz)
            out.write(struct.pack('<3b7B',*[round(v*127) for v in b(n)],*c,round(occ*255),0))
        key=shape.hexdigest()
        if name in order:
            assert key not in fingerprints,(name,fingerprints.get(key))
            fingerprints[key]=name
        array.array('H',ids).tofile(out)
        points,faces=collider(vs) if name in order else ([],[])
        out.write(struct.pack('<HH',len(points),len(faces)))
        for point in points:out.write(struct.pack('<3f',*point))
        array.array('H',faces).tofile(out)
        total+=len(vs);tris+=len(ids)//3
        print(name,len(vs),len(ids)//3,flush=True)
        x=index%10*1.75;d=(index//10)*1.65+(index//50)*1.44
        for ob in coll.objects:ob.location+=V((x,d,0))
    size=out.tell();out.close()
    os.replace(temporary,os.path.join(outdir,'Arcade.bytes'))
    write_catalog(signatures,ROOT)
    print(len(fingerprints),'distinct toy geometries')
    print(len(assets),'models,',total,'vertices,',tris,'triangles,',round(size/1048576,2),'MiB')
    scene.unit_settings.system='METRIC'
    scene.view_settings.view_transform='AgX'
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,'Art','PlushPanic.blend'),compress=True)

def duck(p=(0,0,0),s=1,mask=1,body='ffcf35'):
    def q(x,y,z):return V(p)+V((x,y,z))*s
    def egg(x,y,z,a,d,f,c,k=FELT,m=0,rot=(0,0,0),n=18):
        ball(q(x,y,z),(a*s,d*s,f*s),c,k,m,rot=rot,n=n)
    egg(0,-.14,.03,.433,.296,.468,body,FELT,mask,n=28)
    egg(0,.145,-.146,.312,.302,.298,body,FELT,mask,n=28)
    egg(0,-.046,.37,.201,.128,.197,body,FELT,mask,(28,0,0))
    for t in (-1,1):
        egg(.357*t,-.14,.042,.112,.151,.24,'ffb821',FELT,2,(16,0,-t*10))
        egg(.15*t,.17,-.407,.038,.045,.032,INK,SHELL,n=12)
        egg(.15*t-.008,.188,-.436,.009,.011,.008,WHT,BULB,n=8)
        egg(.192*t,.103,-.376,.046,.025,.021,'ff8880',FELT,0,(0,-t*30,0),12)
    egg(0,.07,-.452,.157,.05,.112,'eb6b1d',SHELL)
    egg(0,.101,-.467,.17,.056,.13,'ff8623',SHELL)
    egg(-.022,.426,-.115,.065,.092,.055,body,FELT,mask,(10,0,-27))
    egg(.052,.42,-.117,.05,.065,.052,body,FELT,mask,(5,0,31))

def toy_capy(royal=False):
    ball((0,-.026,0),(.495,.41,.411),'d19251',FELT,1,n=36,e=.88,taper=-.055)
    roundears(.314,.287,-.01,.086,'b77444','7a442d')
    feet('91552f',-.352,.234,-.18,.093,2)
    feet('995633',-.339,.23,.23,.078,2)
    for t in (-1,1):
        curve((t*.168,.098,-.394),(t*.239,.03,-.39),(t*.294,.103,-.344),.018,CHOC)
        ball((t*.313,.008,-.342),(.042,.022,.012),'ed956f',rot=(0,-t*32,0),n=12)
    ball((0,.048,-.381),(.157,.155,.081),'965a36',FELT,2,n=22,e=.82)
    ball((0,.135,-.453),(.056,.034,.021),INK,THREAD,n=16,e=.83,taper=.35)
    tube([(0,.125,-.464),(0,.038,-.468)],.011,INK)
    for t in (-1,1):curve((0,.04,-.465),(.015*t,.016,-.47),(.049*t,-.007,-.463),.011)
    for i in range(9):
        a=.27+i*.127
        def stitch(w):return (.0015*sin(w*8),-.026-.411*sp(sin(w),.88),-.412*sp(cos(w),.88))
        tube([stitch(a),stitch(a+.07)],.0059,'ac693d',n=5,caps=False)
    if royal:crown(.04,.45,-.01,1.17)
    else:duck((.10,.43,-.012),.26,0)

def toy_bunny():
    body='ffb1be'
    ball((0,-.129,.06),(.427,.315,.368),body,FELT,1,n=30)
    ball((0,.128,-.024),(.384,.33,.335),body,FELT,1,n=32,e=.86)
    ball((0,-.14,-.26),(.213,.191,.073),MILK,n=20)
    for t in (-1,1):
        ball((t*.351,.214,.001),(.137,.342,.147),body,FELT,1,rot=(9,0,t*26),n=22)
        ball((t*.425,.139,-.091),(.064,.19,.045),'ed8296',FELT,2,rot=(5,0,t*17),n=16)
        ball((t*.322,-.108,-.218),(.111,.158,.108),body,FELT,1,rot=(0,0,-t*28))
        ball((t*.237,-.331,-.198),(.166,.175,.152),body,FELT,1,n=20)
        ball((t*.237,-.371,-.332),(.077,.062,.025),'ec8097',n=14)
        for i in (-1,0,1):
            ball((t*.237+.064*i,-.282+.015*(1-abs(i)),-.329),(.027,.035,.017),'ec8097',n=10)
        curve((t*.102,.161,-.36),(t*.164,.094,-.351),(t*.227,.165,-.314),.014,'7f4146')
        ball((t*.213,.071,-.319),(.056,.03,.014),'f78388',rot=(0,-t*22,0),n=12)
    ball((0,.13,-.361),(.041,.029,.021),'bb5266',THREAD,n=12,taper=.3)
    smile((0,.102,-.363),.79,True,'984347')
    star((-.29,.302,-.203),.11,GOLD,SHELL,turn=.29,depth=.32)
    ball((.14,-.18,.39),.13,MILK)

def cabinet_one():
    start('duck');duck()
    start('cloud')
    for x,y,z,r in [(-.306,-.02,.01,.21),(.31,-.03,0,.203),(0,.073,0,.301),(0,-.069,-.012,.25),(.183,.101,.003,.165)]:
        ball((x,y,z),(r,r,r*.94),WHT,FELT,1,n=22)
    face((0,.0,-.285),.139,.93,'joy',offset=.019)
    star((.256,.194,-.14),.119,GOLD,FELT,2,turn=-.29)
    for t in (-1,1):ball((.133*t,-.313,0),(.051,.089,.054),'80c8f0',SHELL,2,taper=-.35,n=14)
    start('carrot')
    ball((0,-.067,0),(.254,.44,.237),'ff9034',FELT,1,n=28,taper=.49)
    for i in range(3):
        x=(i-1)*.127
        ball((x,.387,-.02),(.102,.193-.034*abs(i-1),.072),['8ec641','5db553','9fd557'][i],FELT,2,rot=(0,0,-(i-1)*42))
    face((0,.112,-.265),.124,.82,'wink',offset=.025)
    for i in range(3):
        y=-.078-i*.104;x=(-1 if i%2 else 1)*(.07-i*.01)
        curve((x-.049,y,-.231+.039*i),(x,y-.013,-.235+.039*i),(x+.052,y-.001,-.22+.039*i),.012,'d45c30')
    start('frog')
    ball((0,-.112,0),(.438,.327,.355),'a7d75a',FELT,1,n=28,e=.88)
    ball((0,-.239,-.257),(.206,.17,.099),'fff3c1',n=22)
    feet('84be42',-.324,.294,-.175,.116,1)
    ball((0,.174,.034),(.424,.29,.363),'f84e55',FELT,2,n=28,taper=-.18)
    for t in (-1,1):
        ball((t*.185,.063,-.246),(.132,.128,.115),'b3d95b',FELT,1,n=18)
        ball((t*.18,.074,-.35),(.032,.044,.025),INK,SHELL,n=14)
        ball((t*.18-.008,.087,-.372),.01,WHT,BULB,n=8)
        ball((t*.262,-.039,-.296),(.054,.029,.015),ROSE,rot=(0,-t*22,0),n=12)
    smile((0,-.031,-.357),1.08)
    for i in range(6):
        a=TAU*i/6
        ball((sin(a)*.126,.447,cos(a)*.10),(.101,.041,.143),'75ae31',FELT,rot=(12,i*60,0),n=12)
    ball((0,.486,0),(.045,.072,.043),'6d9b32',rot=(0,0,-16),n=12)
    for row in range(2):
        for i in range(12):
            a=TAU*(i+row*.5)/12;r=.412-.084*row
            ball((sin(a)*r,.201+row*.116,cos(a)*r*.86+.034),(.016,.031,.016),'fff39a',THREAD,n=8)
    start('capy');toy_capy()
    start('bunny');toy_bunny()

def machine():
    start('rig_crown')
    # Suspended head, winged badge, turquoise rubber pivot caps.
    lathe((0,0,0),[(-.18,.16),(-.164,.237),(-.14,.247),(-.093,.262),(.075,.263),(.128,.25),(.171,.198),(.2,.112),(.204,.04)],'fff4e5',n=48)
    lathe((0,0,0),[(-.114,.23),(-.111,.258),(-.10,.268),(-.082,.271),(-.02,.272),(-.006,.267),(.003,.253)],'ff6455',mask=1,n=48)
    lathe((0,0,0),[(.19,.107),(.194,.133),(.21,.133),(.264,.131),(.274,.117)],'807883',CHROME,n=36)
    lathe((0,0,0),[(.264,.09),(.272,.103),(.297,.104),(.302,.09)],DARK,n=36)
    for i in range(3):
        a=TAU*i/3+pi*.5
        x,z=cos(a),sin(a)
        ball((x*.227,-.136,z*.227),(.109,.106,.106),'45b8b2',SHELL,2,n=22)
        ball((x*.227,-.138,z*.227-.082),(.068,.068,.039),'adcbd0',CHROME,n=18)
        ball((x*.227,-.138,z*.227-.105),(.05,.05,.02),'fff3da',SHELL,n=16)
    for t in (-1,1):
        for j in range(3):
            ball(((.122-.018*j)*t,.054-.039*j,-.252),(.076-.011*j,.023,.023),'fff9e9',SHELL,rot=(0,-t*13,t*(16-5*j)),n=14)
    star((0,.024,-.282),.126,'ec8a2a',CHROME,depth=.28)
    star((0,.026,-.298),.111,'ffcd31',SHELL,depth=.28)
    start('rig_toe')
    pts=[]
    for i in range(20):
        t=i/19
        pts.append((.244*t+.176*sin(t*pi*.95),-.696*t,0))
    tube(pts,[.049+.012*sin(i*pi/19) for i in range(20)],'fff1d8',SHELL,n=16,caps=False)
    ball((.254,-.681,0),(.073,.134,.083),'ff8363',SHELL,1,rot=(0,0,-25),n=20,e=.78)
    for i in range(3):
        ball((.173+i*.014,-.69+i*.03,0),(.011,.012,.062),'e46044',SHELL,1,rot=(0,0,-25),n=10)
    start('rig_stem')
    lathe((0,0,0),[(0,.066),(1,.066)],'403f51',CHROME,n=18)
    tube([(.067*cos(u*.5),u/120,.067*sin(u*.5)) for u in range(121)],.025,'5e5964',SHELL,n=8,caps=False)
    start('capsule')
    for t,co in [(-1,'ffb738'),(1,'adf5ee')]:
        rings=[(sin(a*pi/22)*.43*t,cos(a*pi/22)*.43) for a in range(12)]
        lathe((0,0,0),rings if t>0 else rings[::-1],co,SHELL if t<0 else GLASS,1 if t<0 else 0,n=28)
    hoop((0,0,0),.425,.028,'fff5d8',SHELL,plane='xz')
    star((0,.035,-.424),.169,'fff1c5',SHELL)
    start('coin')
    lathe((0,0,0),[(-.077,.412),(-.056,.469),(.052,.469),(.077,.421)],'ffa129',CHROME,rot=(-90,0,0))
    hoop((0,0,-.076),.378,.036,'ffda43',SHELL)
    star((0,0,-.096),.316,'ffdd4a',SHELL,depth=.25)
    start('badge')
    star((0,0,0),.58,'ffcf46',SHELL,depth=.31)
    start('cloudsign')
    for x,y,r in [(-.305,0,.176),(-.115,.087,.224),(.142,.048,.188),(.303,-.028,.139)]:
        ball((x,y,0),(r,r,.076),WHT,SHELL,n=20)
    cube((-.02,-.084,.019),(.723,.186,.103),.063,WHT)
    start('bulb')
    lathe((0,0,0),[(-.18,.446),(-.08,.51),(.10,.5),(.141,.462)],'db742c',CHROME,rot=(-90,0,0),n=20)
    ball((0,0,-.14),(.424,.424,.3),'fff3bf',BULB,n=16)
    start('casecube')
    cube((0,0,0),(1,1,1),.086,WHT,SHELL)
    start('bigbutton')
    cube((0,0,0),(1,1,1),.226,WHT,SHELL,segments=7)
    start('sphere')
    ball((0,0,0),.5,WHT,SHELL,n=24)
    start('barrel')
    lathe((0,0,0),[(-.5,.44),(-.486,.49),(-.45,.5),(.45,.5),(.486,.49),(.5,.44)],WHT,CHROME,n=32)

if __name__=='__main__':
    cabinet_one()
    exec(compile(open(os.path.join(ROOT,"Art","families.py")).read(),"families.py","exec"),globals())
    sweet_street();tide_pool();hollow();stars();parade();accessories()
    machine()
    exec(compile(open(os.path.join(ROOT,"Art","toys","catalog.py")).read(),"catalog.py","exec"),globals())
    order=assemble()
    exec(compile(open(os.path.join(ROOT,"Art","decor.py")).read(),"decor.py","exec"),globals())
    exec(compile(open(os.path.join(ROOT,"Art","interface.py")).read(),"interface.py","exec"),globals())
    assets={key:assets[key] for key in order+[k for k in assets if k not in order]}
    export()
