import sys, os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from vfx import *
from math import sqrt
from mathutils.geometry import tessellate_polygon

# 결을 따라 작은 구멍이 열리고 심지만 빛난다
def paint(h,a=1,grain=True):
    key=h,a,grain
    if key in cache:return cache[key]
    s=Shader('밀랍')
    if grain:
        uv=s.node('TexCoord').outputs['UV']
        m=s.node('Mapping',uv,(0,-f*.024,0),(0,0,0),(4,1.3,1))
        n=s.node('TexNoise',m.outputs[0])
        n.inputs['Scale'].default_value=1.7
        n.inputs['Detail'].default_value=2
        cut=.16+.18*ease((f-7)/9)+.23*loss**2
        a=s.math('MULTIPLY',a,s.math('GREATER_THAN',n.outputs[0],cut))
    heat=h*(1-.65*ease((f-20)/14))
    if h>.9:heat*=1-.47*ease((f-7)/7)
    cache[key]=s.finish(heat,a,.68*max(0,(heat-.81)/.19))
    return cache[key]

def poly(points,h,z,a=1,grain=True):
    mesh([(x,y,z) for x,y in points],[tuple(range(len(points)))],paint(h,a,grain),points)

def clip(p,x,y,c):
    out=[]
    for i,b in enumerate(p):
        a=p[i-1]
        da,db=[x*u+y*v-c for u,v in (a,b)]
        if (da>0)!=(db>0):
            t=da/(da-db)
            out.append(tuple(u+t*(v-u) for u,v in zip(a,b)))
        if db<=0:out.append(b)
    return out

# 같은 절단면으로 모든 색면을 잘라 함께 회전시킨다
def plates(layers,stone):
    rng=random.Random(42)
    seeds=[((i+rng.random()-3)*1.1,(j+rng.random()-3)*1.1) for i in range(6) for j in range(6)]
    tris=[]
    for k,(p,h) in enumerate(layers):
        v=[Vector((x,y,0)) for x,y in p]
        for tri in tessellate_polygon([v]):
            tris.append(([p[i] for i in tri],h,k))
    groups={}
    for idx,(x,y) in enumerate(seeds):
        t=clamp((f-11-rng.uniform(0,3))/18)
        fade=clamp((f-25)/10)
        scale=sqrt(max(0,1-.94*t))*(1-fade)
        turn=rng.uniform(-1,1)*t*t*(1.6 if stone else .65)
        dx=(x*(.19 if stone else .075)+rng.uniform(-.34,.34))*t
        dy=(rng.uniform(.4,1.4)*t-(1.83+.48*y)*t*t if stone else -.26*t*t)-.42*fade
        def move(u,v):
            X=x+dx+scale*((u-x)*cos(turn)-(v-y)*sin(turn))
            Y=y+dy+scale*((u-x)*sin(turn)+(v-y)*cos(turn))
            if stone:return X*(.35+.65*burst),-2.15+(Y+2.15)*(.05+.95*burst)
            return X*(.52+.48*burst),Y*(.19+.81*burst)+1.95*(1-burst)-.23*burst
        cuts=[(u-x,v-y,(u*u+v*v-x*x-y*y)/2) for u,v in seeds if (u,v)!=(x,y)]
        cuts.sort(key=lambda q:q[0]**2+q[1]**2)
        for p,h,k in tris:
            for line in cuts:
                p=clip(p,*line)
                if len(p)<3:break
            if len(p)<3:continue
            verts,faces,uv=groups.setdefault(h,([],[],[]))
            faces.append(tuple(range(len(verts),len(verts)+len(p))))
            verts.extend((*move(*pt),k*.01+idx*.00015) for pt in p)
            uv.extend(p)
    for h,(v,faces,uv) in groups.items():mesh(v,faces,paint(h),uv)

def drop(x,y,w,l,z):
    poly([(x-w*.28,y),(x+w*.28,y),(x+w,y-l),(x+w*.6,y-l-w),(x,y-l-1.3*w),(x-w*.8,y-l-w),(x-w,y-l)],.51,z)
    poly([(x+w*.14,y),(x+w*.68,y-l),(x+w*.22,y-l-.58*w)],.98,z+.01)

def heavy():
    L=[([(-1.23,2.68),(.62,2.85),(1.4,1.65),(1.52,.23),(1.08,-.54),(-.83,-.69),(-1.53,-.12),(-1.72,1.12)],.31)]
    for x,y,d,w in [(-1.34,-1.27,-.52,.32),(-.69,-1.91,-.21,.39),(.04,-2.22,.16,.42),(.84,-1.83,.66,.37),(1.22,-.5,1.3,.43)]:
        X=x+d
        Y=1.45 if x>1 else .27
        L.append(([(x-w,Y),(x+w,Y-.16),(X+w,y+.34),(X+.68*w,y+.06),(X,y),(X-.75*w,y+.09),(X-w,y+.34)],.5))
        L.append(([(x-w,Y),(x-.45*w,Y-.36),(X-.32*w,y+.23),(X+.68*w,y+.06),(X,y),(X-.75*w,y+.09),(X-w,y+.34)],.22))
        L.append(([(X+w,y+.34),(x+w,Y-.16),(X+.43*w,y+.3),(X-.32*w,y+.23),(X+.62*w,y+.15)],1))
        if 6<=f<33:
            a=ease((f-6-abs(x)*2)/12)*(.74+.29*cos(5*x))
            drop(X,y-.05-.43*loss,.15*(1-loss)*(.4+a),(.07+.63*a)*(1-loss*.5),.6)
    L.extend([([(-1.61,1.52),(-1.08,2.65),(.57,2.81),(1.24,1.48),(.97,.68),(.17,1.17),(-.99,.91)],.51),
              ([(-1.55,1.57),(-1.12,2.66),(.42,2.78),(-.86,2.39)],.77),
              ([(-1.38,.35),(-.49,.81),(.45,.7),(-.42,.59)],.76)])
    L.extend([([(-.94,2.43),(-.29,2.21),(.37,2.47),(.83,1.69),(.04,2.01),(-.26,1.55)],.32),
              ([(-1.25,2.49),(-1.61,3.26),(-1.16,2.94),(-1.12,3.51),(-.68,3.17),(-.39,3.44),(.15,2.99),(.12,3.31),(.64,2.71),(.31,2.51)],.5)])
    plates(L,False)

def harden():
    L=[([(-2.14,-2.06),(-1.57,-1.53),(-1.26,1.95),(-.81,2.6),(.52,2.83),(1.22,2.17),(1.54,-1.33),(2.21,-1.99),(.55,-2.37),(-1,-2.3)],.19),
       ([(-1.57,-1.53),(-1.26,1.95),(-.81,2.6),(-.55,1.71),(-.71,-1.9),(-1.91,-2.07)],.49),
       ([(-.55,1.71),(1.22,2.17),(.91,1.31),(.71,-1.74),(-.71,-2.28)],.36),
       ([(-1.26,1.95),(-.81,2.6),(.52,2.83),(1.22,2.17),(.48,1.7),(-.55,1.71)],.76),
       ([(-1.26,1.95),(-.55,1.71),(.48,1.7),(1.22,2.17),(.38,1.53),(-.61,1.48),(-.83,-1.59),(-.98,1.56)],1),
       ([(1.22,2.17),(1.54,-1.33),(2.21,-1.99),(1.18,-1.43)],.54),
       ([(-.7,-2.27),(-.25,-.67),(-.21,-1.78),(.71,-1.74)],.5)]
    L.extend([([(-1.25,1.96),(-.87,2.21),(-.36,1.78),(-.48,.28),(-.61,.1),(-.75,.27),(-.84,1.24)],.74),
              ([(.22,1.85),(.91,2.12),(.74,.93),(.58,.72),(.47,.94),(.46,1.48)],.51),
              ([(-1.02,2.22),(-.75,2.53),(.44,2.68),(.76,2.36),(-.37,2.11)],.49)])
    plates(L,True)
    r=(.6+.4*burst)*(1-loss)**1.6
    poly([(r*(2.45+.14*sin(7*t))*cos(t),-2.08+.45*r*sin(t)) for t in [j*pi/48 for j in range(96)]],.37,-.03)
    band(lambda u:(2.34*r*cos(pi*u),-2.08-.44*r*sin(pi*u),0),lambda u:.078*r*sin(pi*u),.77,-.02)

def band(path,width,h,z,a=1):
    ribbon(path,width,paint(h,a),depth=z,steps=96)

def pool():
    r=(.19+.81*burst)*sqrt(1-.96*loss)*(1-clamp((f-24)/11))
    def ring(u,q=1):
        t=u*2*pi
        k=r*q*(1+.12*loss*sin(13*t+.13*f)+.065*sin(5*t+f*.08)+.042*cos(8*t))
        return (3.12*k*cos(t),1.76*k*sin(t),0)
    for i,(q,h) in enumerate([(1,.53),(.93,.29),(.74,.4),(.61,.22)]):
        poly([ring(j/128,q)[:2] for j in range(128)],h,.02*i)
    for i in range(2):
        q=.94-i*.4+.08*sin(f*.25+i)
        for j in range(2):
            band(lambda u:ring(.07+.5*j+.38*u+f*.003,q),lambda u:r*(.085+.11*i)*sin(pi*u)**.65,1 if j==1 else .74,.12+i*.02)
    # 가장자리에서 마른 뒤 마지막 밀랍 덩이가 가라앉는다
    if f>=25:
        t=(f-25)/10
        for i in range(3):
            x=(i-1)*(.36-.21*t)
            y=.09*sin(3*i)-.47*t*t
            w=.17*(1-t**(3-i*.75))
            poly([(x-w,y),(x-.5*w,y+.49*w),(x+.84*w,y+.35*w),(x+w,y-.12*w),(x,y-.59*w)],.22,.17,1,False)
    if f<7:drop(0,3.2-.44*f,.19*(1-burst),.51*(1-burst),.4)
    for j in range(3):
        band(lambda u:ring(.14+j*.33+.18*u,1.08),lambda u:.052*r*sin(pi*u),.68,-.05,.42)

def crown():
    for j,s in enumerate([-1,1]):
        for i in range(3):
            height=[4.82,3.59,2.51][i]
            t=clamp((f-10-i*.75)/19)
            length=(.09+.91*burst)*(1-.93*t)
            def horn(u):
                v=u*length
                return (s*(.42+i*.73+(.51+i*.47)*v+(.94-.18*i)*sin(v*pi)-.41*v**3), -1.93+height*v-.48*loss+.18*sin(v*pi)*s,0)
            def w(u):return (.97-.17*i)*(1-u)**.69*(.19+.81*burst)*(1-.88*loss**2)
            z=.11*i
            band(horn,w,.046,z)
            ribbon(horn,lambda u:w(u)*.26,paint(.48),offset=1.4*s,depth=z+.01)
            ribbon(horn,lambda u:w(u)*.062,paint(.97),offset=7*s,depth=z+.02)
    y=-1.74-.45*loss
    k=(.21+.79*burst)*(1-loss**1.35)
    for j,(w,h) in enumerate([(.62,.08),(.38,.51),(.17,1)]):
        poly([(0,y+2.1*w*k),(w*k,y),(0,y-w*k),(-w*k,y)],h,.55+j*.02)
    band(lambda u:((u-.5)*5.14,-1.7-.45*sin(pi*u)-loss*.45,0),lambda u:1.21*sin(pi*u)**.55*(.22+.78*burst)*(1-loss**1.35),.07,.4)
    band(lambda u:((u-.5)*4.96,-1.48-.35*sin(pi*u)-loss*.45,0),lambda u:.23*sin(pi*u)*(1-loss),.49,.43)

def draw(frame):
    global f,burst,loss,cache
    f=frame
    cache={}
    burst=.14*ease(f/4)+.86*ease((f-3)/4,1.45)
    loss=clamp((f-12)/21)
    bpy.context.scene.render.threads=1
    bpy.context.scene.cycles.samples=6 if bpy.context.scene.render.resolution_x>=384 else 3
    if f==35:return
    globals()[name]()
    for obj in bpy.context.scene.objects:
        if obj.type!='MESH':continue
        # 누르는 순간 손바닥이 옆으로 퍼진다
        if name=='heavy':
            obj.scale.x=1+.052*burst*(1-ease((f-7)/6))
        if len(obj.data.polygons)==96:
            for pt in obj.data.uv_layers.active.data:
                u,v=pt.uv
                pt.uv=(v*1.6,u*7+v*.17)
    if name!='pool':
        y=-2.14
        impact((-3.64,y,.8),(3.64,y,.8),f-3)
    rng=random.Random(48)
    for i in range(10):
        t=clamp((f-(12 if name=='harden' else 5)-rng.random()*6)/rng.uniform(13,19))
        d=(-1)**i
        x=d*(rng.uniform(1.36,2.29)+1.09*ease(t))
        y=-1.92+rng.uniform(1,3.6)*sin(t*pi)-.68*t
        if name=='pool':y*=.51
        w=(.19 if name=='harden' else .095)*sin(t*pi)**.65
        if w>0:shard((x,y,.8),(x+d*w*1.65,y+w*2,.8),w,paint(.76 if i%3 else .31,1,False))

args=sys.argv[sys.argv.index('--')+1:]
name=args[0]
if len(args)==2:sys.argv.append('384')
if len(args)<=3:sys.argv.append(','.join(map(str,range(36))))
render({name:draw})
