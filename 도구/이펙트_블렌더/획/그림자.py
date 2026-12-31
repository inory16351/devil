import os,sys
sys.path.insert(0,os.path.dirname(__file__))
from vfx import *
V=Vector


def ring(f):
    if f>=17:return
    r=.6+3.1*ease(f/10,3)
    fade=ease((f-5)/12,1.4)
    # 앞서 퍼지는 가는 선은 네 군데가 끊어지고 굵기가 고르지 않다
    for i,(a,b,w) in enumerate([(.02,.27,.15),(.30,.49,.10),(.53,.80,.17),(.835,.985,.11)]):
        def path(u):
            q=(a+(b-a)*(u*(1-.5*fade)+.25*fade))*2*pi+.12*i
            return V((r*cos(q),r*.6*sin(q),0))
        ribbon(path,lambda u:w*(.35+.65*ease(f/2))*(1-.75*fade)*sin(pi*u)**.45,solid(1 if f<5 else .78 if f<10 else .55,1),steps=64)
    # 안쪽으로 뒤처지는 성긴 바람결
    rng=random.Random(7)
    for i in range(15):
        q0=rng.random()*2*pi; L=rng.uniform(.18,.5); d=rng.uniform(.12,.55); w=rng.uniform(.05,.12); lag=rng.uniform(1.2,3)
        R=.6+3.1*ease((f-lag)/10,3)-d*ease(f/6)
        if f<lag or R<.3:continue
        ribbon(lambda u:V((R*cos(q0+L*(u-.5)),R*.6*sin(q0+L*(u-.5)),-.1)),
               lambda u:w*sin(pi*u)*(1-ease((f-4)/11)),solid(.5,.55),steps=24)


# 바닥에서 솟아 안쪽으로 굽는 그림자 손가락: 밑동 x, 끝 x, 높이, 굵기, 늦게 나오는 정도, 깊이
CLAWS=[(-2.55,-1.15,2.7,.62,.5,.2),(-1.65,-.42,4.1,.70,.0,-.2),(-.25,.55,5.1,.74,.3,-.4),(1.25,.30,4.5,.72,.1,-.3),(2.60,1.35,3.0,.64,.6,.1)]
def erode(f,i,heat=0):
    s=Shader('그림자'); k=ease((f-10)/11,1.3)
    uv=s.node('TexCoord').outputs['UV']; u,v,_=s.node('SeparateXYZ',uv).outputs
    n=s.node('TexNoise',s.node('Mapping',uv,(k*.4,i*3.1,0),(0,0,0),(1.6,11,1)).outputs[0]); n.inputs['Scale'].default_value=1; n.inputs['Detail'].default_value=2
    add=lambda a,b:s.math('ADD',a,b); mul=lambda a,b:s.math('MULTIPLY',a,b)
    # 밑동은 붓털처럼 갈라지고, 사라질 때는 아래에서 위로 결을 따라 뜯긴다
    base=s.math('GREATER_THAN',add(u,mul(add(n.outputs[0],-.5),.30)),.035+.95*k)
    keep=s.math('GREATER_THAN',add(n.outputs[0],mul(u,.18*k)),.05+.62*k)
    return s.finish(heat,mul(base,keep),heat**4)


def crown(f):
    if f>=22:return
    k=ease((f-10)/11,1.3)
    # 바닥에 번진 그림자
    if f<18:
        g=ease((f+1)/3)*(1-ease((f-11)/7)); rng=random.Random(3); P=[]
        for i in range(72):
            a=i*2*pi/72; q=1+rng.uniform(-.10,.07); P.append((3.1*g*q*cos(a),-2.5+.52*g*q*sin(a),-1))
        if g>.03:mesh(P,[tuple(range(72))],solid(0,.92))
    for i,(x0,x1,h,w,lag,z) in enumerate(CLAWS):
        t=ease((f+.7-lag)/3.2,1.9)
        if t<=0:continue
        s=1 if x1>x0 else -1
        def path(u):
            q=u*t; bow=-s*.62*sin(pi*q**.85)
            return V((x0+(x1-x0)*q**2.6+bow+s*.55*max(0,q-.72)**1.5*3,-2.55+h*(q**.86)-.9*max(0,q-.70)**1.6*3+.55*k,z))
        def width(u):
            j=1+.20*sin(pi*clamp((u-.36)/.16))+.14*sin(pi*clamp((u-.64)/.12))   # 마디
            return w*t*(1-u)**.62*j*(1.15-.35*u)*(1-.3*k)
        ribbon(path,width,erode(f,i),side=1)
        o=-s
        ribbon(path,lambda u:width(u)*.13*sin(pi*clamp((u-.12)/.86))**.6,brush(3+max(0,f-6)*1.2,9+i,'body',3),offset=o*3.1,depth=.05)
        ribbon(path,lambda u:width(u)*.05*clamp((u-.45)*3),brush(3+max(0,f-6)*1.3,13+i,'edge',3),offset=o*8.6,depth=.07)
        if 2<=f<=7:
            p=path(.985); r=.30*(1-abs(f-4)/4)
            shard(p+V((-r,0,1)),p+V((r,0,1)),r*.22,solid()); shard(p+V((0,-r*1.3,1)),p+V((0,r*1.3,1)),r*.22,solid())


if __name__=='__main__':
    render(dict(crown=crown,ring=ring))
