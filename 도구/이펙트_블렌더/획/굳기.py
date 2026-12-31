import os, sys
sys.path.insert(0,os.path.dirname(__file__))
from vfx import *
from math import exp, sqrt

def oval(x,y,z,w,h,mat):
    mesh([(x+w*cos(i*pi/32),y+h*sin(i*pi/32),z) for i in range(64)],
         [tuple(range(64))],mat)

def harden(f):
    if f>=23:return
    rng=random.Random(45)
    fade=1-clamp((f-16)/7)**2
    base=1-ease((f-14)/4)
    if base:
        oval(0,-1.91,-1,2.58*ease((f+1)/4),.39*base,solid(.26,base))
    impact((-3.71,-1.91,1),(3.71,-1.91,1),f)
    for i,(x,dx,h,w) in enumerate([(-1.83,-1.01,1.88,.84),(1.7,1.13,2.32,1),(-.95,-.89,3.76,1.39),(.99,.76,3.55,1.28),(-.06,.29,4.5,1.54),(-1.17,-.21,2.19,1.13),(.52,.34,2.68,1.28)]):
        k=ease((f+1-(i+2)%3)/4,2.5)
        def point(a,b):
            return Vector((x+k*(dx*b+w*a),-1.9+h*b*k-.19*(i>=5),.12*i))
        A,B,C,D,E,F=[point(*p) for p in [(-.42,0),(-.5,.51+.14*sin(i*2)),(0,1),(.45,.68+.13*cos(i)),(.4,0),(-.13,.58)]]
        G=point(.06,0)
        for tri,heat in zip([(A,B,F),(A,F,G),(F,C,B),(F,D,C),(G,F,D),(G,D,E)],(.21,.21,.62,.94,.46,.46)):
            c=sum(tri,Vector())/3
            t=clamp((f-14)/9)
            a=rng.random()*6*t
            shift=Vector((rng.uniform(-1,1)*1.45,rng.uniform(.45,2),0))*ease(t)-Vector((0,2.35*t*t,0))
            verts=[]
            for p in tri:
                q=(p-c)*(1-.86*ease(t))
                verts.append(c+shift+Vector((q.x*cos(a)-q.y*sin(a),q.x*sin(a)+q.y*cos(a),0)))
            if k and max(abs(v[j]) for v in verts for j in (0,1))<3.78:
                mesh(verts,[(0,1,2)],solid(heat*(1-.55*t),fade))
    # 파열 순간에만 작은 빛 조각이 튄다
    if 14<f<21:
        t=(f-14)/7
        for i in range(17):
            a=i*2.4
            d=Vector((cos(a),sin(a),0))
            p=Vector((0,-.34,2))+d*(1.24+rng.uniform(.8,2.04)*ease(t))
            shard(p-d*.44*(1-t),p,.071*(1-t),solid(1,1-t*t))
    if f==14:
        pts=[(-2.6,-1),(-1.54,-.57),(-1.81,-.28),(-.11,.26),(-.45,.56),(1.34,.02),(1.16,-.23),(2.54,-.83)]
        for a,b in zip(pts,pts[1:]):
            ribbon(lambda u:Vector((*a,2)).lerp(Vector((*b,2)),u),.084,solid(),steps=2)

if __name__=='__main__':
    render(dict(harden=harden))
