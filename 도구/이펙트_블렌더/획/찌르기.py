import sys, os
sys.path.insert(0,os.path.dirname(__file__))
from vfx import *


def vec(x,y,z=0):
    return Vector((x,y,z))


def ray(a):
    return vec(cos(a),sin(a))


def flash(p,x,y,w):
    # 네 갈래로 급격히 가늘어지는 섬광
    for d,r in ((vec(x,0),x),(vec(0,y),y)):
        ribbon(lambda u:p+d*(2*u-1),
               lambda u:w*(1-abs(2*u-1))**6+.05*sin(pi*u),solid(),steps=48)


def spray(p,angles,f,seed,reach,length,life):
    rng = random.Random(seed)
    for i,a in enumerate(angles):
        t = (f+rng.uniform(.3,1.2))/(life*rng.uniform(.65,1))
        r = reach*rng.uniform(.64,1)
        size = length*rng.uniform(.48,1)
        if 0<t<1:
            d = ray(a)
            b = p+d*(.12+r*ease(t,3.8))+vec(0,0,i*.003)
            shard(b-d*min(size*(1-t)**1.4,(b-p).length*.83),b,
                  (.075+.046*(i%3==0))*(1-t*t),solid(1 if i%3 else .79,1-t*t))


def stab(f):
    for i,a in enumerate((.55,-.72,.07)):
        t = f-1.5*i
        if not 0<=t<17:
            continue
        d = ray(a)
        tip = -3.37+6.99*ease((t+.54)/2.55,1.55)
        p = vec(0,0,i*.21)
        path = lambda u:p+d*(-3.37+(tip+3.37)*u)
        stroke(path,lambda u:.035+.215*sin(pi*u)**.72,t*1.09+2,11+i,speed=2)
        if t<6:
            shard(path(.41)+vec(0,0,.08),path(1)+vec(0,0,.08),.104*(1-t/7),solid())
        impact(p-d*3.74+vec(0,0,1),p+d*3.79+vec(0,0,1),t+1)
        if t>=.7:
            spray(p+d*1.28+vec(0,0,2),[a-.26,a+.15,a+.31],t-.7,34+i,2.33,.9,12)
    if 1<=f<9:
        k = (1-.1*(f-1))*(1 if f in (1,3,4) else .73)
        flash(vec(0,0,3),.83*k,1.21*k,.47*k)


def iron(seed,cut):
    # 뿌리부터 파먹는 결에 맞춰 검은 면과 달아오른 날을 나눈다
    s = Shader('가시')
    add = lambda a,b:s.math('ADD',a,b)
    mul = lambda a,b:s.math('MULTIPLY',a,b)
    gt = lambda a,b:s.math('GREATER_THAN',a,b)
    u,v,_ = s.node('SeparateXYZ',s.node('TexCoord').outputs['UV']).outputs
    coord = s.node('CombineXYZ',mul(u,4),mul(v,12),seed).outputs[0]
    n = add(s.node('TexNoise',coord,1,2).outputs[0],-.5)
    edge = add(v,mul(n,.71))
    heat = add(.115,add(mul(.14,gt(edge,.57)),mul(.25,gt(edge,.72))))
    heat = add(heat,add(mul(.26,gt(edge,.84)),mul(.235,gt(edge,.93))))
    alive = gt(add(u,mul(n,1.65)),cut)
    return s.finish(heat,alive,s.math('POWER',heat,4))


def nail(f):
    p = vec(0,-1.9)
    drop = (2.04,1.38)[f] if f<2 else 0
    d = ray(pi/2+pi/15*ease(f/3))
    def path(u):
        return p+vec(0,drop)+d*(3.4*u)+vec(.135*sin(pi*u)-.096*abs(sin(2*pi*u)),0)
    cut = -.7 if f<=15 else -.16+1.72*ease((f-15)/8,1.15)
    if f<23:
        ribbon(path,lambda u:(.025+.51*ease(u,1.25)+.35*ease((u-.87)/.04))*(.78 if f<2 else 1),
               iron(7,cut),steps=64)
    if f<7:
        stroke(lambda u:vec(-.48*(1-u),3.66-(5.56-drop)*u,.2),
               lambda u:.15+.38*u,2+3.4*f,4,speed=2)
    if 2<=f<13:
        t = f-2
        r = .48+.94*ease((t+.4)/8)
        stroke(arc(r,.25*r,0,2*pi,center=(0,-1.9,.35)),.135,4+t*1.54,8,speed=2)
        spray(p+vec(0,0,.6),[.21,.86,1.3,2.39,2.97],t,5,2.46,1.11,11)
        impact((-.71,3.77,-.2),(0,-2.34,-.2),f)
        if t<3:
            flash(p+vec(0,0,.8),1.34,.55,.33*(1-t/3))


def spikes(f):
    rng = random.Random(32)
    for i,L in enumerate((3.61,2.46,3.93,2.2,4.86,2.22,3.39,1.76,3.65,2.79,1.86,4.74,2.62,3.91,2.08)):
        a = (i+rng.uniform(-.18,.18))*2*pi/15
        bend = rng.uniform(-.24,.24)+.14
        t = f-rng.uniform(0,1.35)
        if t<0 or t>=20:
            continue
        d = vec(cos(a),.65*sin(a))
        n = vec(-sin(a),.65*cos(a))
        drift = ease((t-5)/14)
        end = L*.87*ease((t+.25)/3)+.51*drift
        root = .97*drift
        def path(u):
            return d*(root+(end-root)*u)+n*(bend*u*u)+vec(0,0,i*.1)
        w = (.32+.066*L)*ease((t+.6)/2)
        cut = -.49+2.09*ease((t-5)/15,1.25)
        ribbon(path,lambda u:w*(1-u)**.84,iron(i+1,cut),steps=32)
        stroke(lambda u:path(u)+n*(.38*w*(1-u))+vec(0,0,.02),
               lambda u:w*.46*(1-u)**.66,2+1.04*t,i+1,speed=2)
        # 양쪽으로 갈라지는 파편
        if 6<t<19:
            progress = ease((t-6)/13)
            for j in (-1,1):
                b = path(.54+.32*progress)+n*j*(.12+.42*progress)+vec(0,0,.045)
                shard(b-d*(.83-.76*progress)-n*bend*.18,b,.117*(1-progress*.83),
                      solid(.79 if j==1 else .16,1-progress**3))
    if f<7:
        flash(vec(0,0,3),1.85,.74,.58*(1-f/7))


def clash(f):
    if f<=1:
        flash(vec(0,0,4),3.84,2.38,.96-.24*f)
    if 1<=f<=9:
        t = f-1
        r = .54+2.74*ease((t+.6)/9)
        stroke(arc(r,r,0,2*pi,center=(0,0,-1)),.10,3+t*2+max(0,t-4)*4,17,speed=2)
        x = .34+.34*ease(t/5)
        for i in (-1,1):
            path = arc(2.14,2.59,0,i*1.19,center=(x-2.14,0,0))
            stroke(path,lambda u:.82*(1-u**1.6),2.9+1.33*t+max(0,t-4)*2.6,3+i,side=-i,speed=3)
            stroke(arc(2.51,2.84,0,i*1.09,center=(x-1.94,0,.3)),
                   lambda u:.23*(1-u),2+1.72*t+max(0,t-4)*2,9+i,side=-i,speed=3)
    spray(vec(.35,0,2),[-.46,-.16,.13,.21,.39,.57,.64,.85,1.03,1.14,1.33,1.54,1.86],
          f-.8,73,3.42,3.12,19)
    impact((-.63,0,3),(3.94,0,3),f+1)


if __name__=='__main__':
    render(dict(stab=stab,nail=nail,spikes=spikes,clash=clash))
