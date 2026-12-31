import os,sys
sys.path.insert(0,os.path.dirname(__file__))
from vfx import *
from mathutils import Matrix
V=Vector
tau=2*pi

def flash(t):
    if not 0<=t<5:return
    r=[.43,1,.64,.32,.12][t]
    for i in range(8):
        a=i*pi/4
        d=V((cos(a),sin(a),0))
        n=V((-d.y,d.x,0))
        p=V((0,0,4))
        mesh([p-n*r*.13,p+d*r*(.49 if i%2 else 1.16),p+n*r*.13],[(0,1,2)],solid())

def noose(f):
    k=ease((f-3)/4,1.45)
    if f<=7:
        for i in range(3):
            def loop(u):
                a=2.6-tau*u
                b=a*3+i*tau/3
                r=(1-k)*3+.22+.29*sin(b)*(1-.7*k)
                return V((r*cos(a),r*(.51+.32*k)*sin(a)+.09*sin(b)*(1-k)+.23*r*cos(a),.2*cos(b)))
            w=[.145,.088,.058][i]
            stroke(loop,w,min(f,4),12+i,speed=3)
            ribbon(loop,lambda u:w*.55*clamp((ease((f+.35)/3,1.65)-u)*35),solid([1,.74,.51][i]),depth=.03)
    if 4<=f<16:
        for s in (-1,1):
            def whip(u):
                x=u*3.48
                return V((s*x,s*(.31*x+.65*sin(u*6-f*.77)*u),.6))
            stroke(whip,lambda u:.22-.15*u,(f-4)*1.55,8+s,speed=3)
            sparks(whip,f-4,4,16+s,3)
    flash(f-6)
    impact((-3.7,-.56,5),(3.7,.56,5),f-4)
    if 8<=f<21:
        rng=random.Random(45)
        for i in range(12):
            a=i*tau/12+.21
            t=clamp((f-7)/rng.uniform(8,14))
            if t==1:continue
            r=rng.uniform(1.65,3)*ease(t)
            h=rng.uniform(.24,.54)*(1-t*t)
            path=arc(h,h*.72,a+1.3+t*3,3.9*(-1)**i,0,(r*cos(a),r*sin(a)*.76-.42*t*t,0))
            ribbon(path,lambda u:.088*sin(pi*u)**.6*(1-t),solid(.52+.23*(i%3),1-t*t))

# 양면 사각 구멍과 굴곡 없는 금속 단면
def coin(p,r,m,mats):
    verts=[]
    for z in (-.13,.13):
        for j in range(3):
            for i in range(40):
                a=i*tau/40
                x,y=cos(a),sin(a)
                q=[.41/max(abs(x),abs(y)),.80,1][j]
                verts.append(p+m@V((x*q,y*q,z))*r)
    faces=[]
    colors=[]
    for j,k in [(0,1),(1,2),(3,4),(4,5),(0,3),(2,5)]:
        for i in range(40):
            l=(i+1)%40
            faces.append((40*j+i,40*j+l,40*k+l,40*k+i))
            b=m@V((cos(i*tau/40),sin(i*tau/40),0))
            colors.append((2 if b.y-b.x>-.12 else 1) if k-j==1 and j in (1,4) else
                          int(b.y-.55*b.x>.27) if k-j==1 else (2 if j==2 and b.y>.1 else 0))
    o=mesh(verts,faces,mats[0])
    for mat in mats[1:]:o.data.materials.append(mat)
    for face,c in zip(o.data.polygons,colors):face.material_index=c

def coins(f):
    flash(f)
    impact((-2.65,0,5),(2.65,0,5),f+1)
    rng=random.Random(24)
    mats=[solid(.39),solid(.69),solid()]
    for i in range(16):
        s=(-1)**i
        j=i//2
        t=f+.6-rng.uniform(0,1.6)
        peak=[9,6.6,8.6,5.5,7.6,4,6.4,3][j]+rng.uniform(-.39,.39)
        dx=(.32+j*.42)*s
        a=rng.random()*tau
        b=rng.random()*tau+t*rng.uniform(.37,.69)
        r=rng.uniform(.27,.377)*ease(t/3)*(1-ease((t-peak-5)/6,1.3))
        if r<.032:continue
        def pos(t):
            return V((dx*ease(t/(peak+5)),.039*t*(2*peak-t),i*.21))
        p=pos(t)
        if p.y<-3.37:continue
        m=Matrix.Rotation(a+t*.12,3,'Z')@Matrix.Rotation(b,3,'X')@Matrix.Rotation(t*.16,3,'Z')
        coin(p,r,m,mats)
        def trail(u):
            return pos(max(0,t-(1-u)*(2.1-.95*ease((t-peak)/5))))+V((0,0,-.45))
        ribbon(trail,lambda u:r*.72*sin(pi*u)**.7,brush(3+max(0,t-9),i+5),steps=24)
        if i%4==0:sparks(lambda u:pos(u*peak),f,2,36+i,6)

def dash(f):
    t=ease(f/3)
    def hook(u):
        a=-.1+u*4.8
        return V((-2.14+1.02*cos(a),.24+1.08*sin(a),0))
    stroke(hook,lambda u:.085+.43*u,f*1.55,6,speed=3)
    sparks(hook,f,5,38,3)
    for i in (-2,2,-1,1,0):
        def path(u):
            return V((-2.47+u*(5.96-.44*abs(i)),i*(.39-.25*u)+.12*sin(6*u+i)+.28*u**7,.2*i))
        age=(f-.35*abs(i))*1.14
        w=lambda u:(1.12 if not i else .34)*sin(pi*u)**.68*(1-.55*ease((f-3)/6))
        stroke(path,w,age,16+i,speed=3.8)
        if not i and 0<=age<20:
            ribbon(path,lambda u:w(u)*.37,brush(age,3,'edge',3.8),depth=.6)
            sparks(path,f,9,23,3)
    impact((-3.7,0,2),(3.88,0,2),f)


if __name__=='__main__':
    render(dict(noose=noose,coins=coins,dash=dash))
