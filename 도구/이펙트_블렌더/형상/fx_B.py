import sys,os
from math import *
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import kit as k
from kit import phase,smooth,sat

# 결 사이에 검은 살을 남기고 날과 힘이 모이는 자리만 밝힌다
def ink(f,alpha,heat,seed,focus=None,shell=False,start=0,end=1,reverse=False):
    p=k.Paint()
    u,v,_=p.n('SeparateXYZ',p.n('TexCoord').outputs['UV']).outputs
    def noise(q):
        xyz=p.n('CombineXYZ',p.mad(u,q/24,f*(.055 if reverse else -.055)),p.mul(v,q),seed).outputs[0]
        return p.n('TexNoise',xyz,None,1,.7,.36).outputs[0]
    g=noise(9)
    grain=p.mad(g,.6,p.mul(noise(24),.4))
    edge=p.mad(g,.1,p.mad(v,1,-.05))
    mask=p.mul(p.ramp(edge,0,.04),p.ramp(edge,1,.96))
    mask=p.mul(mask,p.mul(p.ramp(u,start,start+.055),p.ramp(u,end,end-.024)))
    def band(x,a,b,d):
        return p.mul(p.ramp(x,a-d,a),p.ramp(x,b+d,b))
    rim=band(edge,.843,.91,.027)
    lines=p.ramp(grain,.535,.58)
    h=p.mad(lines,.38,p.mad(p.ramp(edge,.55,.76),.23,.025))
    h=p.op('MAXIMUM',h,p.mul(.91,rim))
    h=p.op('MAXIMUM',h,p.mul(.49,band(edge,.066,.087,.022)))
    if focus!=None:
        spot=band(u,focus-.052,focus+.06,.16)
        h=p.mad(spot,p.mad(edge,.76,.16),h,True)
    h=p.mad(h,heat*(.10 if f==1 else 1),.90 if f==1 else 0,True)
    dry=smooth(6,28,f)
    a=p.mad(p.ramp(grain,.42,.56),.13+.63*dry,.87-.63*dry)
    if shell: a=p.mul(a,p.mad(lines,.7,.3))
    return p.finish(h,p.mul(p.mul(mask,alpha),a))
k.brush=ink

# 접선을 맞춘 마디 사이를 부드럽게 잇는다
def curve(points):
    def sample(u):
        x=u*(len(points)-1)
        i=min(int(x),len(points)-2)
        d=x-i
        return tuple(b+.5*d*((c-a)+d*((2*a-5*b+4*c-e)+d*(3*(b-c)+e-a))) for a,b,c,e in zip(points[max(0,i-1)],points[i],points[i+1],points[min(len(points)-1,i+2)]))
    return sample

def stroke(f,pts,seed,focus=None,start=0,end=1,wind=.28,rev=False,solid=False,opacity=1):
    path=curve(pts)
    t,w,a=phase(f)
    # 이빨과 관절의 속살은 닫힌 곡면으로 만든다
    if f>=2 and f<16 and solid:
        k.horn(lambda u:(*path(u)[:2],path(u)[2]-.32),
               lambda u:path(u)[3]*.33*w*smooth(start,start+.09,u),
               n=30,k=12,heat=.16,alpha=.68*opacity*(1-smooth(6,16,f)),bevel=0)
    def span(u):
        taper=1 if f<2 else 1-.89*smooth(3,19,f)*(1-smooth(start,start+.16,u)*smooth(end,end-.14,u))
        return max(.002,path(u)[3])*w*taper
    k.sweep(f,lambda u:path(u)[:3],span,
        twist=lambda u:.38*sin(5*u+seed),cup=.19,n=84,k=10,wind=wind,
        alpha=a*opacity,heat=(1-.55*smooth(4,24,f)),seed=seed,
        focus=focus,start=start,end=end,reverse=rev)

def bite(f):
    t,w,a=phase(f)
    gulp=exp(-((f-23)/3)**2)
    s=1-.59*t+.065*gulp
    gape=1-.91*smooth(2,17,f)+.04*(f==2)
    def pt(x,y,z,b):
        return (x*s+.34*t-.13*(f==2),y*s-.49*t-.3*gulp,z,b*s**.5)
    if f==0:
        stroke(f,[pt(-2,-2,0,.04),pt(-2.5,-1,0,1),pt(-2.35,0,0,.2)],2)
        return
    stroke(f,[pt(-1.2,-2.99,-.6,.01),pt(-2.38,-1.63,-.5,.88),pt(-2.43,-.27,-.4,1.46),pt(-1.82,.87,-.3,.1)],3,start=t*.43,opacity=1-smooth(20,29,f))
    for j,sign in enumerate([1,-1]):
        def gum(x):
            return sign*gape*(1.74-.158*(x-.3)**2)+.13*x
        xs=[-2.61,-1.88,-.66,.72,2.02,3.1-.27*j]
        jaw=[pt(x,gum(x),.1*j,b) for x,b in zip(xs,[.16,1.29,1.44,.94,.83,.015])]
        stroke(f,jaw,4+j,.82,end=(.79 if f==1 else 1)-.6*t**2,rev=True)
        for i,(x,l,b) in enumerate([(-1.32,.85,.56),(-.45,1.43,.79),(.43,.8,.62),(1.42,1.69,.87),(2.26,.91,.5)]):
            x=x*(1-.52*smooth(14,27,f))-.39*j
            y=gum(x)
            length=l*(1-.28*j*(i==3))*(.48+.52*gape)
            vis=1-smooth(10+i,22+i,f)
            if vis<=0 or (f==1 and i==4):continue
            stroke(f,[pt(x,y,.31,b*vis),pt(x-.035,y-sign*length*.46,.44,.66*b*vis),pt(x-.36,y-sign*length,.54,.001)],6+i,.68,solid=True,wind=0,opacity=vis,rev=True)

def claw(f):
    t,w,a=phase(f)
    dx=.35*t+.07*(min(f,3)-3)
    def pt(x,y,z,b):return x+dx,y-.88*t,z,b
    stroke(f,[pt(-3.45,-1.84,0,.01),pt(-2.79,-.46,0,.71),pt(-1.8,.16,.1,.52),pt(-1,.18,.2,1.03),pt(-.22,.1,.26,2.15),pt(.68,-.13,.3,.18)],2,start=1.42*t,opacity=1-smooth(13,19,f),end=[.32,1][min(f,1)])
    if not f:return
    for i,(y,x) in enumerate([(2.18,2.27),(.82,3.18),(-.38,2.94),(-1.57,2.19)]):
        lift=.24*(1-smooth(1,7,f))
        pts=[pt(-1.04,y*.16,.4,.19),pt(-.02,y*.39,.44,.81),pt(.77,y*.86+lift,.5,.34),pt(x-.94,y+lift,.55,.81),pt(x-.31,y-.21,.63,.41),pt(x,y-(.79 if i==0 else 1.05),.7,.002)]
        # 손등이 손끝을 따라가며 오므라든다
        fold=smooth(10,29,f)
        pts=[(x+fold*d,y*(1-fold*r)+.54*fold*r,z,b) for (x,y,z,b),d,r in zip(pts,[2.56,1.85,1.04,.49,.17,0],[1,1,.86,.68,.58,.49])]
        stroke(f,pts,3+i,.79,solid=True,start=.71*t**4,end=.73 if f==1 else 1,opacity=1-smooth(21,31,f) if i!=1 else 1)

def hit(f):
    t,w,a=phase(f)
    roll=smooth(4,32,f)
    def pt(x,y,z,b):
        q=max(0,x/3.54)
        return (x+.18*t-.18*(f==2)-.35*roll*q**3,
                y*(1-.67*roll)-roll*(.25+3.25*q*q)+.12*(f==2),z,b)
    pts=[pt(-1.36,-1.29,0,.01),pt(-.83,-.24,.1,.72),pt(-.24,.04,.21,1.28),
         pt(.61,-.26,.31,.46),pt(1.42,-.12,.47,1.08),pt(2.2,.53,.56,1.68),
         pt(2.81,1.49,.61,.82),pt(3.54,2.07,.74,.005)]
    stroke(f,pts,3,.31,solid=True,start=.74*t**1.24,end=[.27,.77][f] if f<2 else 1)

if __name__=='__main__': k.run(globals())
