import os,sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from vfx import *
from math import tau
from functools import lru_cache

@lru_cache(None)
def ink(level):
    s=Shader(str(level))
    h=[.29,.51,.76,1][level]*cool
    if level==3:
        h-=.23*ease((f-7)/6)
    return s.finish(h,1,.42*h**6 if level==3 else 0)

def poly(points,z,c):
    mesh([(x,y,z) for x,y in points],[tuple(range(len(points)))],ink(c))

def band(path,w,c,z,n=32):
    ribbon(lambda u:(*path(u),z),w,ink(c),steps=n)

def gem(x,y,r,z,c,ratio=1):
    poly([(x+r*cos(i*pi/4)*(1 if i%2==0 else .32),y+r*ratio*sin(i*pi/4)*(1 if i%2==0 else .32)) for i in range(8)],z,c)

def fray(u,k):
    return 1+(.035+.095*ease((f-7)/8))*(sin(31*u+k)+.65*sin(71*u-2*k)+.55*sin(112*u+k))

def ring():
    radius=(.29+.71*reach)*(1+.055*split)
    for i in range(20):
        a=i*tau/20
        life=clamp((34-i*7%10-f)/13)
        if not life: continue
        gap=.006+.39*split*(.6+.4*sin(i*17)**2)+.49*(1-life)
        def p(t,r):
            b=a+t*tau/20+.09*split*sin(i*9)
            return (radius*r*cos(b),radius*r*.59*sin(b)-sink*(.65+.3*sin(i)))
        w=power*life*(.31-.09*sin(a))
        for j,(r,d,c) in enumerate([(3,.62,0),(3.08,.36,1),(3.19,.12,2),(3.14,.045,3),(2.54,.045,2)]):
            band(lambda u:p((u-.5)*(1-gap),r),lambda u:d*w/.31*fray(u,i+j),c,j*.02,14)
        l=(.64 if i%5==0 else .35 if i%2==0 else .2)*power*life
        poly([p(-.14*life,2.8),p(0,3),p(.14*life,2.8),p(0,2.75-l)],.13,2)
        if i%5==0:
            gem(*p(0,2.55),.24*power*life,.15,3,1.25)

def dash():
    for i in range(3):
        for j in range(4):
            k=i*4+j
            life=clamp((34-k*5%9-f)/15)
            if not life: continue
            start=[.08,.01,.065,.135][j]+.07*(i!=1)+.48*split+.28*(1-life)
            def path(u):
                t=start+(1-start)*u
                x=3.36-6.68*(1-t)*reach-.32*(i!=1)*t-.42*split
                y=(1-t)**.62*((1-i)*1.46+.72*sin(t*6+i*.55)+.16*sin(t*11+i))+.92*t**5
                y+=(j-1.5)*(.17+.31*split)*(1-t)**.48-.9*sink
                return x,y
            def width(u):
                return (.27+.09*(i==1))*power*life*fray(u,k)*(1-u)**.45*(.07+1.16*sin(pi*u)**.56)
            band(path,width,[0,1,2,1][j],k*.04,90)
            if j==2:
                band(lambda u:path(.18+.8*u),lambda u:width(.18+.8*u)*.39*sin(pi*u)**.45,3,k*.04+.02,64)

def noose():
    for i in range(3):
        t=clamp((f-12-3*i)/14)
        for j in range(6):
            k=i*6+j
            life=clamp((34-k*7%10-f)/14)
            if not life: continue
            def path(u):
                a=((j+.5+(u-.5)*(1-.55*t-.39*(1-life)))/6)*tau*reach
                r=(2.94+(i-1)*.32*cos(3*a+.3)+.08*sin(5*a+i))*(1-.22*split)
                curl=-.48*t*(u-.5)
                r*=1-.5*t*u**2
                curl-=.35*t*sin(5*u)
                x=r*cos(a+.45*t+curl)*(1-.36*t*u)
                y=.63*r*sin(a+.45*t+curl)+.29*x-sink*(.8+.2*sin(k))
                return x,y
            w=.255*power*life
            band(path,lambda u:w*fray(u,k),i%2+1,k*.05)
            band(path,lambda u:w*.32*fray(u,k+2),3,k*.05+.02)
        l=power*clamp((26-i*2-f)/15)
        if l:
            band(lambda u:((u-.5)*5.8*reach,(u-.5)*(2.2-i*2)+.24*sin(tau*u+i)-sink),lambda u:.14*l*sin(pi*u)**.5,2,1+i*.02)
    l=power*clamp((27-f)/14)
    if l:
        gem(0,0,.68*l,1.2,1,1.24)
        for side in (-1,1):
            band(lambda u:(side*.55*l*sin(pi*u),l*(.24*sin(tau*u)+side*.14*sin(pi*u))),.102*l,2,1.25)
        gem(0,0,.4*l,1.3,3,1.55)

def coins():
    for i,(x,y,r) in enumerate([(0,2.32,.69),(-1.32,1.36,.61),(1.39,1.21,.56),(-2.18,.03,.52),(2.19,-.14,.59),(.22,.84,.71),(-.98,-.05,.76),(1,-.32,.72),(-1.64,-1.28,.59),(1.65,-1.51,.55),(-.37,-1.25,.83),(.41,-2.12,.57)]):
        life=clamp((34-i*7%10-f)/15)
        if not life:continue
        x*=.81*reach+.46*split
        y=-2.35+(y*.85+2.35)*reach+.48*split-sink*(1.1+.4*sin(i))
        if i<6:
            band(lambda u:(x*(.63+.37*u),y-(1-u)*(1.45+.43*sin(i))),lambda u:.19*power*life*(1-split)*u*fray(u,i),1,-.3)
        r*=power*life
        q=.28+.72*abs(cos(.64*sin(i*7)+split*(1.6+i%4)+sink*3))
        a=i*4.1+split*(i%4+1)
        z=i*.1
        def p(t,s):
            X,Y=r*s*q*cos(t),r*s*sin(t)
            return x+X*cos(a)-Y*sin(a),y+X*sin(a)+Y*cos(a)
        for j,(s,c) in enumerate([(1,0),(.91,2),(.73,1),(.61,0)]):
            poly([p(t*tau/24,s) for t in range(24)],z+j*.01,c)
        poly([p(t*pi/4,.58 if t%2==0 else .21) for t in range(8)],z+.05,2)
        band(lambda u:p(-a+.31+2.3*u,.89),lambda u:r*.19*sin(pi*u)**.45,3,z+.06)

def draw(frame):
    global f,power,reach,split,sink,cool
    f=frame
    ink.cache_clear()
    power=[.08,.14,.21,.29,.52,.76,.92,1][min(f,7)]*(1-.09*ease((f-7)/8))
    reach=.2+.8*ease(f/7,1.6)
    split=ease((f-12)/17,1.35)
    sink=1.45*clamp((f-22)/13)**2
    cool=(.76+.24*power)*(1-.62*clamp((f-13)/20))
    effects[name]()
    # 주된 흐름의 접선에 떨어지는 얇은 조각
    for i in range(6):
        t=clamp((f-3-i%3)/17)
        if not 0<t<1:continue
        a=[.5,1.32,2.65,3.48,4.39,5.85][i]+.36*t
        x,y=3.48*cos(a),2.21*sin(a)
        dx,dy=-sin(a),.6*cos(a)
        if name=='noose':
            y+=.27*x
            dy+=.27*dx
        if name=='dash':
            x=-1.7+i*.72-.87*t
            y=(1 if i%2 else -1)*(1.7-.16*i+.49*t)
            dx,dy=-1,.1*sin(i)
        if name=='coins':
            x=(-1)**i*(1.18+.58*(i%3)+.51*t)
            y=2.61-.65*(i%3)+.35*sin(t*pi)-t*t
            dx,dy=.32*(-1)**i,.82-t
        d=(.16+.09*(i%3))*sin(pi*t)
        shard((x-d*dx,y-d*dy,2),(x+d*dx,y+d*dy,2),d*.32,ink(2+i%2))

effects=dict(noose=noose,coins=coins,dash=dash,ring=ring)
idx=sys.argv.index('--')+1
name=sys.argv[idx]
if len(sys.argv)==idx+2:sys.argv.append('384')
if len(sys.argv)==idx+3:sys.argv.append(','.join(map(str,range(36))))
def setup(scene,size):
    scene.render.threads=1
    scene.cycles.samples=5 if size>=384 else 2
    compositor(scene,size)
import vfx
vfx.compositor=setup
render({name:draw})
