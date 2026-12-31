import os, sys
sys.path.insert(0,os.path.dirname(__file__))
from vfx import *
from math import exp, sqrt

def oval(x,y,z,w,h,mat):
    mesh([(x+w*cos(i*pi/32),y+h*sin(i*pi/32),z) for i in range(64)],
         [tuple(range(64))],mat)


def wax(f,i):
    s=Shader('밀랍 결')
    u,v,_=s.node('SeparateXYZ',s.node('TexCoord').outputs['UV']).outputs
    add=lambda a,b:s.math('ADD',a,b)
    mul=lambda a,b:s.math('MULTIPLY',a,b)
    gt=lambda a,b:s.math('GREATER_THAN',a,b)
    def grain(x,y):
        vec=s.node('CombineXYZ',mul(u,x),mul(v,y),i+.012*f).outputs[0]
        n=s.node('TexNoise',vec)
        n.inputs['Scale'].default_value=1
        return add(n.outputs[0],-.5)
    g=add(grain(2,4),mul(grain(4,13),.63))
    d=s.math('ABSOLUTE',add(v,-.5))
    loss=ease((f-8)/14,1.45)
    field=add(add(g,mul(d,-.36)),mul(u,.24))
    alive=mul(gt(add(u,mul(g,.72)),.105+.34*loss),gt(field,-.235+.76*loss))
    light=add(add(mul(v,.55),g),mul(u,-.15))
    gold=gt(light,.31)
    white=gt(light,.48)
    return s.finish(add(.435,add(mul(.27,gold),mul(.29,white))),alive,
                    add(.035,add(mul(.32,gold),mul(.63,white))))

def heavy(f):
    if f>=22:return
    # 손가락마다 출발점과 끝 높이를 달리한다
    for i,(x,y,dx,end,w) in enumerate([(-3.35,2.25,2.48,-1.44,.64),
            (-2.54,3.32,2.94,-2.08,.98),(-1.36,3.57,3.03,-1.69,.84),
            (-.21,3.04,3.23,-.92,.58)]):
        h=.18+.82*ease(f/6,1.48)
        def path(u):
            t=u*h
            return Vector((x+dx*(.42*t+.58*t*t),y+(end-y)*t,.1*i))
        def width(u):
            cap=clamp((1-u)*2*h*(y-end)/w)
            return w*(.8+.25*u)*sqrt(cap*(2-cap))*(.5+.5*ease(f/2))
        ribbon(path,width,wax(f,i))
        wind(path,lambda u:.69*width(u),max(0,f-2),i+7,speed=1)
        sparks(path,f,2,i+14,6)
        age=f-6
        if 0<=age<10:
            r=.19*w*(1-ease((age-5)/5))
            px=x+dx-.31*w
            py=end+.22*w
            t=clamp((age+.25)/(6+i%2))
            bottom=py+(-3.18-py)*t**1.58
            ribbon(lambda u:(px,py+(bottom-py)*u,-.2),
                   lambda u:r*(1.09+3*(1-u)**4+.88*u**8),solid(.435),steps=36)
            oval(px,bottom,-.15,r,1.26*r,solid(.47))
            oval(px+.36*r,bottom-.18*r,.6,.21*r,.44*r,solid(.91))
    age=f-11
    if 0<=age<12:
        k=ease((age+.3)/4)
        fade=1-ease((age-4)/8)
        oval(.23,-3.17,.2,2.96*k,.23*fade,solid(.41,fade))
        impact((-3.65,-3.14,1),(3.73,-3.14,1),age+1)
        for sign in [-1,1]:
            for j in range(4):
                x=.23+sign*k*(1.4+.5*j)
                y=-3.13+(.21+.44*(j%2))*sin(pi*clamp((age+.4)/(6+j)))
                if j%2:
                    oval(x,y,.28,.087*fade,.105*fade,solid(.82,fade))
                else:
                    ribbon(lambda u:(x-sign*(1-u)*k*1.41,-3.16+(y+3.16)*u**3,.24),
                           lambda u:.21*fade*sin(pi*u),solid(.75,fade),steps=24)


# 닫힌 곡선 위에 넓은 턱과 짧은 반사광을 얹는다
points=[(2.94,.16),(2.44,.77),(1.35,.89),(.68,1.46),(-.43,1.52),
        (-1.18,1.17),(-1.48,.77),(-2.53,.53),(-2.88,-.12),(-2.39,-.64),
        (-1.62,-.76),(-1.06,-1.36),(.04,-1.53),(.92,-1.13),(1.99,-1.18),
        (2.56,-.84),(2.52,-.39)]

def edge(t):
    j=int(t)
    a,b,c,d=[Vector(points[k%len(points)]) for k in range(j-1,j+3)]
    u=t-j
    return b+.5*u*((c-a)+u*((2*a-5*b+4*c-d)+u*(3*(b-c)+d-a)))

def pool(f):
    if f<2:
        y=2.26-1.74*f
        oval(0,y,0,.23,.32,solid(.57))
        shard((0,y+1,.1),(0,y-.15,.1),.22,solid(.87))
        return
    if f>=23:return
    k=.14+.86*ease((f-2)/4,2.4)
    fade=1-ease((f-17)/6,1.6)
    def point(t,r,z):
        x,y=edge(t)
        return Vector((x*r*k,y*r*k,z))
    for j,(r,heat) in enumerate([(1,.45),(.925,.345),(.75,.235)]):
        verts=[point(i/12,r+.024*j*sin(i*pi/51),.03*j) for i in range(204)]
        mesh(verts,[tuple(range(204))],solid(heat,fade))
    for a,b,w in [(2.7,4.6,.09),(7.3,8.6,.12),(10.6,12.95,.22),(14.25,15.4,.14)]:
        for j in range(2):
            ribbon(lambda u:point(a+(b-a)*u,.985,.12+.02*j),
                   lambda u:k*w*(1-.73*j)*sin(pi*u)**(1+j*2),
                   solid(.73+.27*j,fade),steps=48)
    if f<19:
        for i,(x,y,w) in enumerate([(-.94,.64,.86),(.99,-.57,.67),(-1.48,.37,.32)]):
            ribbon(lambda u:((x+.13*sin(.17*f+i)+w*(2*u-1))*k,(y+(.29 if i==1 else -.24)*(u-.5)**2)*k,.1),
                   lambda u:(.091+.021*sin(i*3+.24*f))*k*sin(pi*u),solid(.82,.88*(1-ease((f-16)/3))),steps=32)

if __name__=='__main__':render(dict(heavy=heavy,pool=pool))
