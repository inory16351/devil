import os,sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from kit import *

def bez(u,a,b,c,d):
    v=1-u
    return v**3*a+3*u*v*(v*b+u*c)+u**3*d

# 그림자 속으로 식는 날
def stroke(f,path,width,seed,hot,**kw):
    t,w,a=phase(f)
    sweep(f,path,width,seed=seed,heat=(1 if f==1 else hot*(1-.52*smooth(4,26,f))),
          alpha=a,flash=.83 if f==1 else 0,twist=lambda u:.4*sin(5*u+seed+t*3),
          n=90,k=10,**kw)

def coins(f):
    t,w,a=phase(f)
    s=[.21,.77][f] if f<2 else 1
    dx=.32*t+.04*min(f-3,3)
    def palm(u):
        return (-3.45+dx+4.24*s*u,(-.75+1.05*sin(2.8*u)-.36*sin(5*u))*s-.45*t*u,.2*u)
    stroke(f,palm,lambda u:w*(.22+2.56*sin(pi*u**1.85)**.65),1,.6,start=1.14*t,fade=.15,wind=.19)
    if not f:return
    for i,(x,y,r) in enumerate([(1.02,2.27,.46),(2.43,1.26,.42),(2.96,.22,.49),(2.58,-.86,.43),(1.83,-1.74,.36)]):
        b=.86-i*.41
        def digit(u):
            return (-3.45+dx+s*bez(u,(1.77+.75*smooth(8,18,f) if i==0 else 2.52)+1.34*t,(2.71 if i==0 else 3.95)+.43*t,3.6+x*.68,3.45+x),
                    s*bez(u,b*.16*(1-t)-.31*t,b*1.37,y+(.23 if i==0 else .84),y)-t*t*u*u*(1.41+.13*i),.35+.16*u)
        stroke(f,digit,lambda u:w*(.39+.54*(1-u)**2+.17*sin(7*u)),i+2,1.02,
               start=-.04,end=1.04-1.09*smooth(11,31,f),focus=.88-.96*smooth(11,31,f),wind=.24)
        if f>=2:
            rot=(.28*cos(i+f*.22),.59*sin(i+f*.36)*(1-smooth(12,29,f))+1.55*smooth(12,31,f),.24*sin(i))
            p=Vector(digit(1))
            from mathutils import Euler
            axis=Euler(rot).to_matrix()@Vector((0,0,1))
            R=r*w**.55
            for j,(size,h) in enumerate([(1,1.1),(.77,.76),(.46,1.9)]):
                thick=.105*w if not j else .026*w
                solid('block' if j==2 else 'coin',p+axis*([0,.115,.157][j]*w),(size*R*(.42 if j==2 else 1),size*R,thick),rot[:2]+(rot[2]+(.55 if j==2 else 0),),
                      heat=h*(1-.61*t),alpha=a,bevel=.038*w)
            
def noose(f):
    t,w,a=phase(f)
    span=[.036,.36][f] if f<2 else .566-.49*t
    for i in range(3):
        def cord(u):
            q=(u-.5)*tau
            r=2.31-.35*smooth(2,9,f)+.29*cos(3*q+i*2.1+4*t)
            return (-.39-r*cos(q)+.42*t+max(0,abs(q)-pi)*2,
                    r*.78*sin(q)+.32*sin(2*q+i*.6)+.25*cos(q)+.27*(i-1)*cos(q*2.5),
                    .33*cos(4*q+2*i))
        stroke(f,cord,lambda u:w*(.32+.41*sin(7*u+i)**2),i+2,1 if i==1 else .61,
               start=.5-span,end=.5+span,focus=.94,wind=.36)
    if f>=2 and f<10:
        g=1-smooth(4,10,f)
        def knot(u):
            q=u*8.6+8*t+.18*(f-3)
            return (1.98-.35*smooth(2,9,f)+.42*g*cos(q)+.17*g*sin(q),-.24+.54*g*sin(2*q),1.1+.4*u)
        stroke(f,knot,.37*g,5,1,focus=.65,wind=.16)

def crown(f):
    t,w,a=phase(f)
    w*=1-.28*t
    s=[.09,.65][f] if f<2 else 1+.022*min(3,f-3)-.99*t
    def brow(u):
        return ((u-.5)*5.65*w**.5,-2.64+.85*s*sin(pi*u)**2,.32*sin(pi*u))
    stroke(f,brow,lambda u:1.8*w*sin(pi*u)**.65,3,.52,wind=.23)
    if not f:return
    for side in [-1,1]:
        for i,(base,b,c,d,h,r) in enumerate([(.4,2.32,1.14,.17,5.32,.84),(1.38,2.85,1.85,2.53,4,.57),(2,2.68,3.08,3.29,2.12,.38)]):
            def path(u):
                return (side*(bez(u,base,b,c,d)*(1-.42*t)+1.33*t*u**2)+.14*u+.21*t*u,
                       -2.48+s*(h*bez(u,0,.21,.85,1)+side*.29*u),.32*u+.28*sin(5*u))
            def rad(u):return (.16+.84*smooth(-.09,.135,u))*w*r*(1-u)**.8*(1+.09*sin(24*u+4*t))
            horn(path,rad,heat=.17,alpha=a,bevel=0)
            stroke(f,lambda u:Vector(path(u))+Vector((0,0,rad(u))),lambda u:1.92*rad(u),
                   4+i,.96-i*.12,focus=.71,wind=.27,start=.49*t)
    # 이마를 가로질러 뿔뿌리를 잇는 그림자
    stroke(f,lambda u:((u-.5)*4.64*w**.5,-2.24-.54*w*sin(pi*u)**3,1.25),
           lambda u:.92*w*sin(pi*u)**.65,2,.39,wind=0)
if __name__=='__main__':run(globals())
