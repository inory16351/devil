import os,sys
from math import *
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from fx_B import curve, k, smooth, phase

def draw(f,pts,seed,h=1,spot=None,wind=.21,a=1,rev=False,start=0):
    path=curve(pts)
    k.sweep(f,lambda u:path(u)[:3],lambda u:max(.001,path(u)[3]),
            twist=lambda u:.28*sin(6*u+seed),cup=.18,n=72,k=12,
            wind=wind,alpha=a*phase(f)[2],heat=h*(1-.54*smooth(5,25,f)),
            seed=seed,focus=spot,reverse=rev,start=start)

def bite(f):
    t,w,a=phase(f)
    openjaw=[1,1,.12][f] if f<3 else 0
    sink=smooth(12,36,f)
    grind=smooth(4,13,f)
    s=[.4,.87][f] if f<2 else 1-.045*(f==2)-.23*grind-.63*sink
    dx=[-1.55,-.31][f] if f<2 else .58*grind-2.12*sink
    dy=[-1,-.12][f] if f<2 else -.16*grind-2.43*sink
    def p(x,y,z,b):return dx+s*x,dy+s*y,z,b*s
    def stroke(points,i,h=1,**kw):draw(f,points,i,h,rev=True,**kw)
    neck=[]
    for j in range(9):
        u=j/8
        bulge=exp(-((u-.95+(f-7)*.104)/.23)**2)
        b=(1.28+1.24*bulge)*sin(pi*u)**.6*(1-.58*sink)
        neck.append((-1.14+(dx-1.57*s+1.14)*u-1.03*sin(pi*u)*(1-.73*sink),
                     -2.96+(dy+3.55)*u,-.7,b))
    stroke(neck,3,.74,start=.22*t)
    def seam(x):return .12*x-.19*cos(x*1.65)
    if f>=2:
        stroke([p(x,seam(x),-.4,b) for x,b in [(-2.8,0),(-1.91,2.1),(0,2.45),(2,1.85),(3.12,0)]],9,.23,wind=0)
    for j,d in enumerate([1,-1]):
        def gum(x):return seam(x)+d*((.74+.23*cos(x*1.3))*(1-.91*smooth(2.28,3.14,x))+openjaw*(1.1+.38*x))
        jaw=[p(x,gum(x),.05,b*(1-.27*openjaw)) for x,b in [(-2.72,.01),(-2,1.26),(-.88,1.86),(.55,1.78),(2,1.43),(3.14,.01)]]
        if j:jaw.reverse()
        stroke(jaw,4+j,.94,spot=.77 if not j else .23)
        for i,(x,l,b) in enumerate([(-1.38,1.27,.62),(-.48,1.72,.8),(.47,1.31,.66),(1.5,1.83,.88),(2.49,1.32,.61)]):
            x-=.46*j+.105*d*sin(pi*grind)
            y=gum(x)
            vis=1-smooth(14+i,24+i,f)
            length=l*(1-.12*j)
            if 2<=f<28 and vis:
                tooth=k.horn(lambda u:p(x-.36*u*u,y-d*length*u,.46,0)[:3],
                       lambda u:s*b*.48*(1-u)**.91,n=24,k=12,
                       heat=1.15-.63*smooth(5,23,f),alpha=a*vis,bevel=0)
                # Light both rows from the compression seam.
                for node in tooth.active_material.node_tree.nodes:
                    if node.type=='VECT_MATH':
                        node.inputs[1].default_value=(-.53,-d*.68,.51)
            stroke([p(x,y,.52,b*1.28),p(x-.018,y-d*length*.49,.65,b*.94),p(x-.34,y-d*length,.81,.001)],6+i,1.19,spot=.54,wind=0,a=vis*(1 if f<2 else .48))
    if f>=2:
        stroke([p(x,seam(x),1,.165*sin(i*pi/12)) for i,x in enumerate([-2.26+.44*i for i in range(13)])],8,4.2,spot=.5,a=1-smooth(5,15,f))

def hit(f):
    t,w,a=phase(f)
    roll=smooth(5,21,f)
    fall=smooth(16,36,f)
    snap=smooth(5,14,f)
    s=[.34,.82][f] if f<2 else 1-.11*snap
    def pt(x,y,z,b,X,Y):
        x=-1.2+s*(x+1.2)
        return (x+(X-x)*roll,y*s+(Y-y*s)*roll-2*fall,z,b*w*(1-.05*snap))
    root=1-smooth(5,13,f)
    for i,(x,y) in enumerate([(-2.14,.87),(-2.77,-1.19),(-1.34,-2.03)]):
        if root:
            draw(f,[pt(-.44,0,.1,.11,0,0),pt(-1.23,-.23,.2,.83,-.4,.4),pt(x+.43,y*.38,.2,.68,-.7,.1),pt(x,y,.1,0,-.7,0)],i,.74,a=root)
    body=[(-2.19,-1.59,.01,-.8,-.65),(-1.28,-.39,1.63,-.67,.55),(-.65,.06,1.69,.47,1.27),(.23,-.12,1.24,1.73,1.19),(1.17,.31,1.65,2.47,.3),(1.93,.79,1.97,2.24,-.83),(2.67,1.24,.01,1.28,-1.31)]
    draw(f,[pt(x,y,.3,b,X,Y) for x,y,b,X,Y in body],3,.94,.41,start=.72*t**1.85)
    # Turn all three barbs around the same moving shoulder.
    cx,cy,_,_=pt(1.93,.79,0,0,2.24,-.83)
    angle=-2.79*roll
    def barb(x,y,b):
        x*=s*(1-.08*roll-.12*sin(pi*roll))
        y*=s*(1-.74*roll)
        return cx+x*cos(angle)-y*sin(angle),cy+x*sin(angle)+y*cos(angle),.76,b*w*(1-.41*roll)
    for i,(x,y) in enumerate([(.87,2.04),(1.69,.98),(1.47,-.88)]):
        d=1-i
        draw(f,[barb(-.91,-.42,.04),barb(-.22,.42*d,.92),barb(.39,.23+.81*d,.73),barb(.74-.18*d,.22+1.03*d,.46),barb(x,y,0)],5+i,1,.56,a=1-smooth(12,25,f) if d else 1,start=.47*t**2)

if __name__=='__main__':k.run(globals())
