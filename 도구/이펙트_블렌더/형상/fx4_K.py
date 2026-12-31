import os,sys,random,bpy,bmesh
from math import *
from mathutils import Vector as V, Matrix as M
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import vfx as v
args=sys.argv[sys.argv.index('--')+1:]
name=args[0]
hand=name=='heavy'
if len(args)==2:sys.argv.append('384')
if len(args)<4:sys.argv.append(','.join(map(str,range(36))))
C=v.clamp
R=random.Random(87)
U=R.uniform
parts=[]
def center(b):
    return sum((p.co for p in b.verts),V())/len(b.verts)
# 절단면을 메우고 안쪽 면을 표시한다
def cut(b,o,n):
    result=[]
    for side in (True,False):
        a=b.copy()
        op=bmesh.ops.bisect_plane(a,geom=list(a.verts)+list(a.edges)+list(a.faces),plane_co=o,plane_no=n,dist=.00001,clear_outer=side,clear_inner=not side)
        edges=[e for e in a.edges if e.is_boundary]
        if edges:
            for face in bmesh.ops.holes_fill(a,edges=edges,sides=0)['faces']:face.material_index=1
        if len(a.faces)>3:
            bmesh.ops.recalc_face_normals(a,faces=list(a.faces))
            result.append(a)
    return result
def register(b,rim=False):
    o=center(b)
    size=max((p.co-o).length for p in b.verts)
    if size<.03:return
    n=V((U(-1,1),U(-1,1),U(-.6,.6))).normalized()
    children=cut(b,o,n) if size>.43 and not rim else [b]
    group=[]
    for a in children:
        if not hand:
            bmesh.ops.triangulate(a,faces=list(a.faces))
            bmesh.ops.subdivide_edges(a,edges=list(a.edges),cuts=2,use_grid_fill=True)
            for p in a.verts:
                x,y,z=p.co
                p.co+=V((.095*sin(5*y+3*z),.12*sin(4*x-4*z),.09*cos(5*x+3*y)))
        bmesh.ops.triangulate(a,faces=list(a.faces))
        a.verts.index_update()
        group.append((center(a),[p.co.copy() for p in a.verts],[([p.index for p in f.verts],f.material_index) for f in a.faces],V((U(-1,1),U(-1,1),U(-1,1)))))
    parts.append((o,size,group,rim,U(-1,1),U(-1,1),U(0,1)))
# 둥근 모서리를 가진 단면을 연결한다
def loft(rows,angle=0,origin=(0,0),splits=()):
    b=bmesh.new()
    rings=[]
    for y,w,h,z in rows:
        ring=[]
        for i in range(12):
            a=tau*(i+.5)/12
            x=w*copysign(abs(cos(a))**.61,cos(a))
            ring.append(b.verts.new((origin[0]+x*cos(angle)-y*sin(angle),origin[1]+x*sin(angle)+y*cos(angle),z+h*copysign(abs(sin(a))**.7,sin(a)))))
        rings.append(ring)
    b.faces.new(rings[0])
    for l,r in zip(rings,rings[1:]):
        for i in range(12):b.faces.new([l[i-1],l[i],r[i],r[i-1]])
    b.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(b,faces=list(b.faces))
    pieces=[b]
    for o,n in splits:pieces=[a for p in pieces for a in cut(p,o,n)]
    for p in pieces:register(p)
def heavy():
    loft([(-.33,1.02,.22,.34),(-.11,1.31,.39,.41),(.63,1.39,.49,.49),(1.6,1.23,.59,.59),(2.12,.96,.61,.68),(2.52,.83,.58,.81),(2.64,.68,.43,.82)],splits=[((.18,1,.4),(1,.31,.23)),((0,1.1,.4),(-.34,1,.42)),((0,2,.55),(.12,1,-.32))])
    for x,y,l,w,a in [(-.98,.18,2.83,.343,-.34),(-.33,.08,3.23,.36,-.08),(.34,.11,2.94,.338,.19),(.99,.26,2.38,.297,.46),(-1,1.64,2.43,.44,-.96)]:
        loft([(-l*t,w*r,w*h,w*h+.04) for t,r,h in [(0,.87,1),(.12,1.1,1.17),(.32,.93,.92),(.43,1,.99),(.5,.91,.83),(.69,.83,.74),(.73,.88,.81),(.89,.83,.68),(.96,.68,.56),(1,.32,.32)]],a,(x,y),[((x+l*.46*sin(a),y-l*.46*cos(a),.25),(-sin(a)+.22,cos(a),-.35))])
    for x,y,z,l,w in [(-.74,2,.99,1.65,.13),(.38,2.51,1.23,1.24,.17),(.67,2.42,1.15,.69,.09),(-1.18,1.56,.67,.75,.12)]:
        loft([(y-l*t,w*r,w*r,z-.27*t) for t,r in [(0,1.1),(.71,.65),(.89,1.22),(1,.36)]],origin=(x,0))
    for j in range(16):
        b=bmesh.new()
        for k in range(7):
            a=tau*(j*6+k)/96
            r=1+.043*sin(9*a)+.026*cos(17*a)
            ring=[b.verts.new(((3.05*r+d)*cos(a),(3.23*r+d)*sin(a)-.16,h)) for d,h in [(-.74-.24*cos(7*a),.01),(.09,.012),(.17,.11+.29*max(0,sin(13*a))**6),(-.02,.13)]]
            if not k:b.faces.new(ring)
            else:
                for i in range(4):b.faces.new([last[i-1],last[i],ring[i],ring[i-1]])
            last=ring
        b.faces.new(last)
        bmesh.ops.recalc_face_normals(b,faces=list(b.faces))
        register(b,True)
def burst():
    b=bmesh.new()
    for i in range(39):
        a=i*2.4
        z=U(-1,1)
        r=sqrt(1-z*z)*U(.83,1.15)
        b.verts.new((2.53*r*cos(a)-.47*z,1.91*r*sin(a)+.49*cos(a),1.66*z))
    result=bmesh.ops.convex_hull(b,input=list(b.verts))
    bmesh.ops.delete(b,geom=[p for p in b.verts if not p.link_faces],context='VERTS')
    pieces=[b]
    for o,n in [((-.55,0,0),(1,.29,-.57)),((0,.64,0),(-.31,1,.46)),((1,0,0),(1,-.36,.21)),((0,-1,0),(.18,1,-.39))]:
        pieces=[a for p in pieces for a in cut(p,o,n)]
    for p in pieces:register(p)
(heavy if hand else burst)()
view=M.Rotation(radians(-37),3,'X')@M.Rotation(.12,3,'Z')
light=V((-.73,.58,.36)).normalized()
def draw(f):
    batch={}
    t=max(0,f-4)
    if hand:t-=min(t*.18,1.1)*C((26-t)/15)

    peak={0:.68,1:.91,2:.96,4:.99}.get(f,1)
    if f==35:return
    for o,size,group,rim,u,w,k in parts:
        s=(1-.49*v.ease(t/(14 if hand else 11),1.4)-.51*C((t-7)/27))*(1-.25*C(t/(11 if hand else 7))*(1-k))
        if not hand:s*=1-.13*C((t-10)/10)
        if rim:
            s*=C((18-f)/14)
            if f<2 or s<=0:continue
        fly=v.ease(t/15)
        spin=V((u,w,k-.5))
        if hand:
            dest=V((3.13*tanh(.64*o.x+u*.55),3.94*tanh(.45*o.y+w*.52),0))
            pos=o.lerp(dest,fly)
            pos.z=o.z*s+max(0,t*(.27+.12*k)-.033*t*t)
            if rim:pos=o*(1+.078*fly)
            rot=M.Rotation(fly*2.3,3,spin)
        else:
            quick=min(1,1.1/size)
            pos=o.copy()
            pos.x+=fly*(2.77*tanh(.66*o.x+u*.92)-o.x)
            pos.y+=min(2.52-o.y,t*(.29+.21*k)*quick)-.013*t*t
            pos.y=max(-2.58+.47*w,pos.y)
            pos.z+=fly*u
            pos+=o.normalized()*min(.16,.045*f)
            rot=M.Rotation(fly*3.4*quick,3,spin)
        for c,verts,faces,axis in group:
            split=v.ease((t-3-3*k)/11)
            base=pos+rot@(c-o)*s+axis*(.48 if hand else .83)*split
            mat=rot@M.Rotation(split*2,3,axis)
            if hand:
                base=view@base+V((0,-.26,0))
                mat=view@mat
            pts=[base+mat@(p-c)*s for p in verts]
            for p in pts:
                p*=peak
                if hand and f<2:p.y=p.y*1.06+[1.16,.51][f]
            for ids,inside in faces:
                a,b,d=[pts[i] for i in ids]
                normal=(b-a).cross(d-a).normalized()
                if normal.z<0:continue
                lam=normal.dot(light)
                if hand:
                    h=(.14 if lam<-.15 else .37 if lam<.27 else .64 if lam<.82 else .93)
                    if inside:h=.99 if lam>0 else .32
                    if rim:h*=.71
                    elif not inside and lam>.54:h+=.12
                    h*=1-.67*v.ease(t/17)
                else:
                    h=(.055 if lam<.14 else .135 if lam<.68 else .215)
                    if inside:h=(.84+.16*lam)*(1-.87*v.ease(t/13))
                vs,fs=batch.setdefault(round(h,2),([],[]))
                i=len(vs)
                vs.extend([a,b,d])
                fs.append((i,i+1,i+2))
    for h,(vs,fs) in batch.items():
        v.mesh(vs,fs,v.solid(h))
    if hand and f<2:
        rng=random.Random(3)
        for j in range(34):
            x=rng.uniform(-1.24,1.17)*peak
            y=[1.28,.68][f]+rng.uniform(-1,.8)
            z=min(3.68,y+rng.uniform(1.1,3.1))
            w=rng.uniform(.018,.135)
            v.mesh([(x-w,y,-5),(x+w,y,-5),(x+.016,z,-5)],[(0,1,2)],v.solid(.68,.36))
    # 균열에서 튀는 작은 돌 부스러기
    if not hand and t>1:
        rng=random.Random(104)
        for i in range(19):
            x=rng.uniform(-1.25,1.25)
            y=rng.uniform(-.85,.44)
            dx=rng.uniform(-3.32,3.32)
            q=t-rng.uniform(1,5)
            speed=rng.uniform(.34,.66)
            r=rng.uniform(.045,.159)*C(q/3)*C((24-t)/9)
            if r<=0:continue
            y=min(3.39,y+speed*q-.029*q*q)
            x+=(dx-x)*v.ease(q/17)
            a=V((x,max(-3.24,y),.3))
            m=M.Rotation(q*.33,3,V((1,i%3,2)))
            pts=[a+m@V(p)*r for p in [(1,0,0),(-.5,-1,0),(-.3,1.65,.2),(0,.1,1)]]
            for j,tri in enumerate([(0,1,2),(3,0,1),(3,1,2),(3,2,0)]):
                v.mesh(pts,[tri],v.solid([.07,.18,.36,.09][j]))
v.render({name:draw})
