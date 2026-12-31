import os, sys
sys.path.insert(0,os.path.dirname(__file__))
from vfx import *


def fragments(f, starts, direction, seed):
    if f >= 18.4:
        return
    # 균열의 양쪽으로 튀어나온 조각은 공중에서 천천히 회전한다
    rng = random.Random(seed)
    rand = rng.uniform
    n = Vector((-direction.y,direction.x,0))
    for i,p in enumerate(starts):
        t = (f-rand(0,2))/rand(9,18)
        sign = (-1)**i
        drift = direction*rand(-.55,.55)+n*sign*rand(.25,1.85)
        angle = rand(0,6.28)+sign*ease(t)*2
        size = rand(.11,.61)*(1 if i%3==0 else .48)
        aspect = rand(.23,.83) if i%5 else rand(.07,.14)
        if not 0<t<1:
            continue
        c = p+drift*ease(t*2.4,3)+Vector((0,-.34*t*t,1+i*.005))
        if i%5==0:
            size *= 1.38
        size *= ease(t*7)*(1-ease((t-.41)/.59,1.25))
        if max(abs(c.x),abs(c.y))+size>3.79:
            continue
        a = Vector((cos(angle),sin(angle),0))*size
        b = Vector((-a.y,a.x,0))*aspect
        verts = [c-a,c+b,c+a*.68,c+a*.32-b,c-a*.13-b*.05]
        alpha = 1-t**4
        obj = mesh(verts,[(0,1,4),(1,2,4),(2,3,4),(3,0,4)],solid(0,alpha))
        for heat in (.32,.57+.43*(1-ease(t*3))):
            obj.data.materials.append(solid(heat,alpha))
        for face,k in zip(obj.data.polygons,(0,2,1,0)):
            face.material_index = k


def fang(x,y,s,w,h,z,lean):
    # 송곳니의 안쪽 날을 흰 삼각면으로 깎는다
    def point(dx,dy):
        return (x+w*dx,y-s*h*dy,z)
    verts = [point(-.55,0),point(.55,0),point(.32+lean*.28,.48),
             point(lean,1),point(-.25+lean*.28,.46),point(.27,0),point(.074+lean*.28,.49)]
    obj = mesh(verts,[(0,5,6,4),(4,6,3),(5,1,2,6),(6,2,3)],solid(.52))
    obj.data.materials.append(solid(1))
    for face in obj.data.polygons[2:]:
        face.material_index = 1


def bite(f):
    gap = 1.65*(1-ease(f/3,1.16))
    rng = random.Random(123)
    starts = []
    for s in (1,-1):
        def jaw(x):
            return s*(gap+.12+1.04*(1-(x/3)**2))
        def path(u):
            x = 6*u-3
            return Vector((x,jaw(x),.2*s))
        stroke(path,lambda u:.15+.69*sin(pi*u)**.64,f+.72,seed=12+s,side=s,speed=1)
        sparks(path,f,6,44+s,3)
        for i in range(7 if s==1 else 6):
            x = (i-(3 if s==1 else 2.5))*.76
            h = abs(jaw(x))-gap+rng.uniform(.24,.53)+.23*(1-abs(x)/2.3)
            w = rng.uniform(.75,.91)
            age = f-rng.uniform(5,6.5)
            if age<2:
                fang(x,jaw(x),s,w,h*ease((f+.56)/3)*(1-ease(age/2)),.2*s-.1,-x*.12+.17)
            for j in range(4):
                starts.append(Vector((x+rng.uniform(-.23,.23),jaw(x)-s*h*rng.random(),0)))
    impact((-3.94,0,3),(3.94,0,3),f-1)
    fragments(f-4,starts,Vector((1,0,0)),25)


def split(f):
    d = Vector((.81,.586,0))
    n = Vector((-d.y,d.x,0))
    if f<2:
        ribbon(lambda u:d*(u-.5)*7.45,lambda u:(.045+.035*f)*sin(pi*u)**.55,solid())
        return
    rng = random.Random(83)
    opening = ease((f-1)/3)*(1-ease((f-6)/5))
    jag = [rng.uniform(-.16,.16) for _ in range(29)]
    def rim(u,s):
        k = min(int(u*28),27)
        j = jag[k]+(jag[k+1]-jag[k])*(28*u-k)
        fault = .27*sin(14*u)+.21*(1-4*abs((5*u)%1-.5))+j
        return d*(u-.5)*7.15+n*(fault+s*opening*(.9+.21*sin(19*u+s)))*sin(pi*u)**.83
    if f<11:
        verts = [rim(i/112,s) for i in range(113) for s in (-1,1)]
        mesh(verts,[(i,i+1,i+3,i+2) for i in range(0,224,2)],solid(0))
    for s in (-1,1):
        def path(u):
            return rim(u if s==1 else 1-u,s)+Vector((0,0,.2))
        stroke(path,lambda u:.045+.46*sin(pi*u)**.61,f+1,seed=18+s,speed=3)
        sparks(path,f-1,8,76+s,3)
    fragments(f-4.6,[d*rng.uniform(-3.14,3.14) for i in range(119)],d,12)


if __name__=='__main__':
    render({'bite':bite,'split':split})
