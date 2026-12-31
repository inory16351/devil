import os,sys,random
from math import *
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import vfx as v
import bpy
from cmath import exp

def c(x): return min(1,max(0,x))
def ease(t): return 1-exp(-max(t,0)/5).real
def unit(a): return exp(1j*a)
def poly(p,h,a=1):
    global z
    if a<.01:return
    key=round(h,2),round(a,2)
    if key not in mats:mats[key]=v.solid(*key)
    z+=.002
    v.mesh([(x.real,x.imag,z) for x in p],[list(range(len(p)))],mats[key])

def blade(p,q,w,h,a=1):
    d=q-p
    if abs(d)*w<.0002:return
    n=d/abs(d)*1j*w
    poly([p,p+.32*d+n*.6,q,p+.23*d-n*.4],h,a)

# 속도에 맞춰 늘어나는 두 면의 파편
def chip(p,d,l,w,h,t,life=32,spin=0):
    s=c((life-t)/(life-8))**.78
    if s<=0:return
    u=unit(spin*t)*d/max(.001,abs(d))
    x=u*l*s*(.58+.7*(1-ease(t)))
    y=u*1j*w*s
    p+=d*ease(t)-.0019j*max(0,t-8)**2
    A,B,C,D=p-x*.63,p+x*.19+y*.54,p+x*.42,p-x*.12-y*.46
    poly([A,B,C,D],.035)
    poly([A,B,C,p-x*.08],h*c((31-t)/22))

def spray(kind,count,scale):
    r=random.Random(47)
    for i in range(count):
        side=(-1)**i
        k=r.uniform(-1,1)
        if kind=='heavy':
            p=side*r.uniform(.5,1.65)-.35j
            d=side*r.uniform(.8,1.47)+1j*r.uniform(-1.55,2.4)
        elif kind=='stab':
            p=unit(-.69)*r.uniform(-1.17,.53)
            d=unit(-.69+k*.74)*r.uniform(2.27,3.12)
        elif kind=='split':
            p=unit(.58)*k*2.3
            d=side*unit(.58)*(r.uniform(.32,1.28)+1j*r.uniform(.55,2))
        else:
            p=unit(.52*side)*k*1.6
            d=unit(.52*side+r.uniform(-.53,.53))*copysign(r.uniform(1,2.1),k)
        t=f-2-r.random()*3
        b=scale*(1.24 if i<6 else .78 if i<16 else .39)*r.uniform(.78,1.18)
        life=r.uniform(23,32)
        spin=r.uniform(-.11,.11)
        if t>0:chip(p,d,b*c(t/2.4),b*r.uniform(.23,.52)*c(t/2),.76 if i%3 else .46,t,life,spin)
        else:r.random()

def heavy():
    if f==0:return blade(-.6+3j,.2+.7j,.6,.89)
    if f==1:
        poly([-1.87+3.14j,-.62+1.36j,-.37+3.66j,1.13-.21j,.76-1.62j,-.76-1.16j],.48)
        blade(-2.27+2.09j,-.85-1.52j,.36,.83)
        return blade(-.73+3.7j,.2-1.8j,1.86,1)
    t=max(0,f-3)
    r=random.Random(12)
    def plate(p,h):
        center=sum(p)/len(p)
        u=max(0,t-r.random()*2)
        d=center*.56+complex(r.uniform(-.42,.42),r.uniform(-.6,.65))
        s=c(1-u/20)**1.25
        if not s:return
        q=center+d*ease(u)-.003j*u*u
        a=unit(r.uniform(-.11,.11)*u)*s
        pts=[q+(x-center)*a for x in p]
        poly(pts,.055)
        poly([q+(x-q)*.93+.035j*a for x in pts],h*cool)
    # 손바닥과 벌어진 다섯 손가락
    rim=[-1.62+.3j,-1+1.21j,.36+1.38j,1.31+.65j,1.55-.14j,.71-.58j,-.65-.6j,-1.36-.25j]
    A,B,C,D,E,F,G,H=rim
    m,n=-.57+.54j,.43+.18j
    plate([A,B,m,G,H],.42)
    plate([B,C,n,m],.81)
    plate([C,D,E,n],.51)
    plate([m,n,E,F,G],.19)
    blade(-1.37+.16j,.94+.78j,.31*c(1-t/5),cool)
    for p,q,w in [(-1.23,-2.48-.76j,.66),(-.83-.26j,-1.54-1.59j,.7),(-.18-.33j,-.26-1.94j,.76),(.56-.26j,.97-1.71j,.67),(1.11-.05j,1.94-1.18j,.51)]:
        d=q-p
        n=d/abs(d)*1j*w/2
        plate([p-n,p+n,q+n*.92,q+.14*d,q-n*.86],1)
    for side in [-1,1]:
        for i in range(3):
            p=side*(1.23+.29*i)-.49j
            q=side*(1.99+.61*i+.18*ease(t))+1j*([1.24,.47,-.11][i]+.35*ease(t)+side*.44)
            blade(p,q,.64*c(1-t/8),.97*cool)
            chip(q,(side*.21+.54j),.36,.23,.85,t,21,.1)
    blade(-3.65-.55j,3.66-.54j,.12*c(1-t/4),1)
    spray('heavy',28,1.11)

def stab():
    a=unit(-.69)
    if not f:return blade(-4*a,-1.5*a,.32,1)
    t=max(0,f-3)
    x=[0,-4.1,-3.55,-3.12][min(f,3)]+3.85*ease(t)
    end=min(4.55,x+6.65)
    if f==1:
        blade(a*(x-.13j),a*(end-.31j),1.71,.46)
        return blade(x*a,end*a,1.24,1)
    for i in range(9):
        ang=[-.94,-.56,-.28,.18,.34,.67,1.15,2.52,-2.12][i]
        d=a*unit(ang)
        L=[1.51,2.78,1.95,3.5,1.72,2.44,.88,.96,.67][i]
        p=d*(.03+1.55*ease(t))
        q=d*(L+.34*ease(t))
        w=(.55 if i%2 else .32)*c(1-t/9)
        blade(p,q,w*1.53,.045)
        blade(p,q,w,cool*(1 if i%2 else .67))
    s=c(1-t/9)
    if s:
        p=x*a
        n=a*1j*s
        poly([p+n*.53,p-n*.59,end*a],.045)
        poly([p+n*.39,p-n*.22,end*a],.6*cool)
        blade(p+.23*n,end*a,.33*s,cool)
        if t<6:
            b=n*.86*c(1-t/6)
            poly([p-b,p+b,p+b+.46*a,p-b+.46*a],.16)
            blade(p-b,p+b,.6*s,cool)
    for i in [-1,1]:
        blade(a*(-3.69+2.75*ease(t)+i*.78j),a*(.7+2*ease(t)+i*.32j),.09*s,cool)
    spray('stab' ,31,.96)

def noose():
    if f==1:
        blade(-2.89+2.03j,1.53-.87j,.67,.8)
        return blade(-3.39-1.76j,3.38+1.71j,1.01,1)
    if not f:return blade(-3+1.8j,-.77+.5j,.29,1)
    for i,ang in enumerate([.49,-.61,.17]):
        for side in [1,-1]:
            t=max(0,f-3-i*.68)
            u=ease(t)
            d=unit(ang)*side
            L=[3.61,3.62,3.24][i]-(.38 if side==1 and i else 0)
            w=[.425,.32,.18][i]*c(1-t/17)**1.4
            if not w:continue
            def path(x):
                return d*(L*(x+(1-x)*u*.72)-.34*u*u*sin(2*pi*x)+1j*([.28,-.13,-.32][i]+u*1.11)*sin(pi*x+u*3))
            for h,offset,width in [(.035,-.42,1.54),(.53,0,1.13),(cool,.2,.59)]:
                pts=[]
                for j in range(29):
                    x=j/28
                    p=path(x)
                    b=d*1j*w*(1-x**2)*(.68+.44*sin(x*4+i))
                    pts.append((p+b*(offset+width*.5),p+b*(offset-width*.5)))
                strip=[point for pair in pts for point in pair]
                global z
                z+=.002
                key=round(h,2),1
                if key not in mats:mats[key]=v.solid(*key)
                v.mesh([(p.real,p.imag,z) for p in strip],[(j,j+1,j+3,j+2) for j in range(0,56,2)],mats[key])
    s=c((9-f)/6)
    blade(-.98j*s,1.21j*s,.75*s,cool)
    blade(-1.4*s,1.42*s,.22*s,cool)
    spray('noose',26,.87)

def split():
    a=unit(.58)
    if not f:return blade(-3.2*a,-.48*a,.24,.92)
    if f==1:
        blade(-4*a,4*a,1.35,.48)
        blade(-3.95*a,4.2*a,.96,1)
        return blade(-3*a,2.6*a,.27,.1)
    t=max(0,f-3)
    s=c(1-t/10)
    if s:
        for side in [1,-1]:
            d=a*side
            def pt(x,y):return d*(x*(.39+.61*s)+1.29*ease(t)+1j*y*s)
            ridge=[(-2.76,0),(-1.83,.22),(-2.15,.44),(-.41,.72),(-.58,.91),(1.12,.63),(1.77,.31),(3.16,0)]
            for h,k in [(.51,1.42),(cool,1),(.012,.72)]:
                poly([pt(x,y*k) for x,y in ridge]+[pt(0,-.025)],h)
            blade(pt(.84,.66),pt(4.37,0),.18*s,cool)
    spray('split',34,1.16)

def draw(frame):
    global f,z,mats,cool
    bpy.context.scene.render.threads=1
    f,z,mats=frame,0,{}
    cool=1-.59*c((f-4)/5)
    globals()[args[0]]()
    if f==2:
        for obj in bpy.context.scene.objects:
            if obj.type=='MESH':
                obj.scale.x=.94
                obj.scale.y=1.035 if args[0]=='heavy' else .97
                obj.location.y=.14 if args[0]=='heavy' else .035

args=sys.argv[sys.argv.index('--')+1:]
if len(args)==2:sys.argv.append('384')
if len(args)<4:sys.argv.append(','.join(map(str,range(36))))
v.render(dict.fromkeys(['heavy','stab','noose','split'],draw))
