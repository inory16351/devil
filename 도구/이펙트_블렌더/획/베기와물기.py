import os,sys,random
from math import sin,cos,pi
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import bpy
from vfx import render,mesh,Shader,clamp

def ramp(a,b):
    return clamp((f-a)/(b-a))

def poly(points,h,z=0,a=1):
    k=h,a
    verts,faces=batch.setdefault(k,([],[]))
    faces.append(tuple(range(len(verts),len(verts)+len(points))))
    verts.extend((x,y,z) for x,y in points)

def chip(x,y,dx,dy,r,z=.5):
    def p(u,v):
        return x+r*(dx*u-dy*v),y+r*(dy*u+dx*v)
    poly([p(-1,0),p(.2,.46),p(1,0),p(0,-.35)],.22,z)
    poly([p(-1,0),p(.2,.46),p(1,0)],.72,z+.001)

# 결마다 서로 다른 위치에서 끊어지는 붓털
def paint(path,seed,start,kind):
    rng=random.Random(seed)
    slash=kind=='slash'
    edges=[-1,-.83,-.71,-.38,-.31,.05,.26,.49,.72,.8,1]
    for i,h in enumerate([.33,.74,.51,.33,.51,.74,1,.74,.51,.33,.51]):
        wind=i==10
        lo,hi=(1.13,1.26) if wind else edges[i:i+2]
        if wind and not slash: continue
        end=1-rng.random()**2*(.115 if slash else .006)
        head=min(end,.12+.88*ramp(0,7)+.06*sin(i*7)* (1-ramp(5,7)))
        cold=ramp(7,12)
        if h==1: h=1-.26*cold
        if kind=='gum': head=1
        n=(3+i%5) if slash else 4
        left=0
        for j in range(n):
            right=(j+1+rng.uniform(-.32,.32))/n if j<n-1 else 1
            t=ramp(start+rng.uniform(-3,4),rng.uniform(25,35))
            u0=left+(right-left)*.46*t**1.35
            u1=min(head,right-(right-left)*.54*t**1.35)
            left=right
            drop=ramp(24,35)**2*rng.uniform(.24,.85)
            if u1<=u0 or t>=1: continue
            def sample(u,s):
                rough=(.075+.26*ramp(7,13))*(sin(123*u+3*i+s*8+f*.21)+.52*sin(247*u+i*7+s))
                v=(lo+hi)/2+(hi-lo)*s*.5*(1-t**1.3+rough)*(1-t*.13)
                if slash:
                    v+=.068*sin(14*u+v*2)+.031*sin(36*u+v*4)
                    u-=.022*s*(u/head)**12
                return path(clamp(u+.074*t*(1-u)),v,drop)
            m=50 if slash else 11
            for k in range(m):
                u=u0+(u1-u0)*k/m
                v=u0+(u1-u0)*(k+1)/m
                poly([sample(u,-1),sample(v,-1),sample(v,1),sample(u,1)],h,.01*i,.32 if wind else 1)

def slash():
    def path(u,v,d):
        a=3.89-4.42*u
        w=(.054+.74*u**1.6+.165*sin(pi*u)+.055*sin(15*u))*(.12+.88*burst)
        return (2.72+w*v)*cos(a),-.52+(2.35+w*v)*sin(a)-d
    paint(path,51,10,'slash')
    for i,u in enumerate([.18,.36,.61,.68,.84,.91]):
        q=ramp(5+i,19+2*i)
        a=3.89-4.42*u
        x,y=path(u,1.29 if i%2 else -1.28,0)
        chip(x+.55*q*sin(a),y-.55*q*cos(a)-.28*q*q,sin(a),-cos(a),.126*sin(pi*q))
    if 5<=f<=8:
        poly([(-.68,2.14),(1,2.165),(3.68,2.14),(1,2.115)],1,.4)

def claw():
    for i,(x,y,X,Y,w) in enumerate([(-2,2.83,3.28,-.42,.205),(-3.4,2.57,2.65,-2.64,.32),(-3.26,1.42,1.36,-3.03,.266),(-2.91,.03,-.12,-2.87,.176)]):
        def path(u,v,d):
            r=w*(.1+.9*burst)*sin(pi*u)**.58*(.8+.55*u)*v
            return x+(X-x)*u+.61*sin(pi*u)+r*.77,y+(Y-y)*u+.57*sin(pi*u)+r*.85-d*.66
        paint(path,21+i,[8,13,12,9][i],'claw')

        # 긁힌 끝에서 회전하는 금화
        for j in range(1+i%2):
            q=ramp(6+i+j*3,28+i+j*4)
            cx=X+.32*sin(pi*q)-.45*j
            cy=Y+(.66+j*.48)*sin(pi*q)-.55*q*q
            r=(.115+.038*j)*sin(pi*q)**.62
            def coin(scale,heat,z):
                pts=[]
                for k in range(10):
                    a=k*pi/5
                    u=r*scale*cos(a)*(.24+.76*abs(cos(8*q+i)))
                    v=r*scale*sin(a)
                    pts.append((cx+.8*u-.6*v,cy+.6*u+.8*v))
                poly(pts,heat,z)
            coin(1,.75,.31)
            coin(.66,.42,.32)
            coin(.28,.74,.33)

# 이빨의 앞면과 옆면을 따로 떼어낸다
def bite():
    for sign in (1,-1):
        gap=(1.17+.24*(1-ramp(0,3)))*(1-burst)
        def jaw(u,v,d):
            x=6.44*u-3.22
            b=sin(pi*u)**.75
            return x,sign*(gap+b*(1.16+v*.42*(.035+.095*ramp(0,3)+.87*burst)))-d
        paint(jaw,76+sign,8,'gum')
        for i in range(7 if sign==1 else 6):
            x=(i-(3 if sign==1 else 2.5))*.86
            b=(1-(x/3.22)**2)**1.22
            y=sign*(gap+b*1.04)
            height=sign*(.07+.16*ramp(0,3)+.77*burst)*b*[1.58,1.97,1.39,1.82,1.53,1.95,1.49][i]
            w=.424*(.08+.12*ramp(0,3)+.8*burst)
            delay=(i*5+sign*3)%13
            t=ramp(12+delay*.60,25+delay*.83)
            for j,(L,R,h) in enumerate([(-1,.37,1-.26*ramp(7,12)),(.37,1,.5)]):
                def p(u,v):
                    return (x+(w*u-x*.072*v)*(1-t**1.5)+t*(j-.6)*.32,
                            y-height*(.42+(v-.42)*(1-t**1.5))-sign*.28*t-ramp(24,35)**2*(.6+.09*i))
                poly([p(L,-.07),p(R,-.07),p(0,1)],h,.25)

def split():
    t=ramp(12,35)**.82
    length=3.97*(1-.94*t**1.13)
    rng=random.Random(720)
    for s in (-1,1):
        def pos(u,v):
            l=(2*u-1)*length
            return .81*l-.586*v,.586*l+.81*v-.54*ramp(25,35)**2
        us=[0,.09,.19,.17,.33,.39,.37,.52,.58,.56,.74,.83,.81,.94,1]
        widths=[sin(pi*u)**.77*rng.uniform(.57,.95) for u in us]
        for k,h in enumerate([.018,.48,1-.29*ramp(7,12),.52,.28]):
            for j in range(len(us)-1):
                def p(i,m):
                    u=us[i]
                    w=widths[i]*s*(.012+.033*ramp(0,3)+.955*burst)*(1-t**1.17-.018*ramp(7,12)*(1-t))
                    w*=1-.62*t*t
                    if m>=3: w*=1+.084*sin(i*3.7+s)*ramp(7,12)
                    return pos(u,w*[0,.62,.75,.87,1,1.18][m])
                poly([p(j,k),p(j+1,k),p(j+1,k+1),p(j,k+1)],h,.01*k)
        for i in range(8):
            u=rng.uniform(.16,.84)
            q=ramp(12+i,28+i)
            x,y=pos(u,s*(.56+q*1.16))
            chip(x,y,.86,s*.53,.26*sin(pi*q),.4+.004*i)

def draw(frame):
    global f,burst,batch
    scene=bpy.context.scene
    scene.render.threads=1
    scene.cycles.samples=6 if scene.render.resolution_x>=384 else 3
    f=frame
    burst=ramp(3,7)
    batch={}
    globals()[name]()
    for (h,a),(verts,faces) in batch.items():
        heat=h*(1-.64*ramp(19,35))
        mesh(verts,faces,Shader('면').finish(heat,a,.24*max(0,(heat-.8)*5)))

args=sys.argv[sys.argv.index('--')+1:]
name=args[0]
if len(args)==2: sys.argv.append('384')
if len(args)<4: sys.argv.append(','.join(map(str,range(36))))
render({name:draw})
