# 얇은 불줄기: 입자를 소용돌이 흐름에 실어 보내고 쌓인 밀도를 그린다. python silk.py plume|wake
import sys,numpy as np
from scipy.ndimage import gaussian_filter as gf,map_coordinates as mc
n=sys.argv[1]; R=np.random.default_rng(7 if n=='plume' else 23); W,H,F,SUB=384,192,24,5
G=256
def curl(sc,k):
    a=R.normal(size=(G,G)); a=gf(a,sc,mode='wrap'); a/=a.std(); gy,gx=np.gradient(a); s=np.hypot(gx,gy).std()+1e-9; return gy/s*k,-gx/s*k
OC=dict(plume=[(24,.013,.6),(9,.013,1.4),(3.4,.0060,2.5)],wake=[(26,.013,.6),(11,.010,1.2),(4,.0035,2)])[n]
CU=[curl(s,k)+(d,R.uniform(0,G,2)) for s,k,d in OC]
def field(x,y,f):
    u=np.zeros_like(x);v=np.zeros_like(x)
    for cu,cv,d,o in CU:
        c=[(y*G+o[0]+f*d)%G,(x*G*.62+o[1]-f*d*.7)%G]; u+=mc(cu,c,order=1,mode='wrap',prefilter=False); v+=mc(cv,c,order=1,mode='wrap',prefilter=False)
    return u,v
# 좌표: x 0~2(가로), y 0~1(위가 1)
if n=='plume':
    NS=44; NP=17000; ang=np.linspace(-.40,.52,NS)+R.uniform(-.03,.03,NS); sp=R.uniform(.15,.36,NS)*(1-.55*np.abs(ang-.06)/.46); T0=R.uniform(0,2.5,NS); TL=R.uniform(4,10,NS); wd=R.uniform(.003,.013,NS); br=R.uniform(.12,1.0,NS)**1.4*1.3
    s=np.repeat(np.arange(NS),NP); q=R.random(NS*NP); born=T0[s]+TL[s]*R.random(NS*NP)**1.3; e=R.random(NS*NP)**2.2*R.choice([-1,1],NS)[s]
    X=.10+np.zeros(NS*NP); Y=.40+e*wd[s]+ang[s]*.05; a=ang[s]+e*.035+np.sin(born*.9+s)*.035; k=1-.45*((born-T0[s])/TL[s]); U=np.cos(a)*sp[s]*k; V=np.sin(a)*sp[s]*k; wgt=br[s]*(1-.5*np.abs(e)); drag=.865; life=R.uniform(8,17,NS)[s]*(.7+.6*R.random(NS*NP)); lift=.0009
else:
    NS=26; NP=22000; s=np.repeat(np.arange(NS),NP); D=9.; born=R.random(NS*NP)*D; px=.25+1.38*(1-(1-born/D)**1.7); off=np.where(R.random(NS)<.5,R.uniform(.05,.13,NS),R.uniform(-.11,-.05,NS)); off[:5]=R.uniform(-.04,.05,5); e=R.random(NS*NP)**2.4*R.choice([-1,1],NS)[s]; wd=R.uniform(.006,.024,NS)
    X=px-1.5*np.abs(off[s])-.05*R.random(NS*NP); Y=.42+off[s]*(.75+.35*np.sin(px*4+s))+e*wd[s]; U=.034*(1-born/D*.5)+e*.004; V=off[s]*.10+e*.01; br=R.uniform(.35,1.4,NS); wgt=br[s]*(1-.4*np.abs(e))*np.clip((born+1.5)/3,0,1)*np.clip((D-born)/3.5,0,1); drag=.90; life=R.uniform(9,18,NS)[s]*(.7+.6*R.random(NS*NP)); lift=.0007
# 큰 소용돌이
VX=dict(plume=[(1.15,.62,.12,.010),(.8,.25,.10,-.008)],wake=[(.36,.60,.13,.030),(.60,.72,.10,-.020),(.22,.30,.09,-.020),(1.0,.62,.09,.012)])[n]
OUT=[]
for f in range(F):
    A=np.zeros((H,W));S=np.zeros((H,W))
    for b in range(SUB):
        t=f+b/SUB; on=born<=t; i=np.flatnonzero(on); x,y=X[i],Y[i]; u,v=field(x*.5,y,t); g=np.clip((t-born[i])/3,.1,1); u*=g;v*=g
        for cx,cy,r,k in VX:
            dx,dy=x-cx,y-cy; w=k*np.exp(-(dx*dx+dy*dy)/(2*r*r))*np.clip(t/4,0,1)/r; u-=dy*w; v+=dx*w
        g0=np.clip(np.hypot(U[i],V[i])*14,.35,1.) if n=='plume' else 1; X[i]=x+(U[i]+u*g0)/SUB; Y[i]=y+(V[i]+v*g0)/SUB; dt=np.minimum(t-born[i],1/SUB); X[i]=x+(U[i]+u*g0)*dt; Y[i]=y+(V[i]+v*g0)*dt; d=drag**(1/SUB); U[i]*=d; V[i]=V[i]*d+lift/SUB
        ag=(t-born[i])/life[i]; h=wgt[i]*np.clip(1-ag,0,1)**1.4; gx=X[i]/2*W; gy=(1-Y[i])*H; A+=np.histogram2d(gy,gx,bins=(H,W),range=((0,H),(0,W)),weights=h)[0]; m=wgt[i]*np.clip(ag*1.6,0,1)*np.clip(1.9-ag,0,1); S+=np.histogram2d(gy,gx,bins=(H,W),range=((0,H),(0,W)),weights=m)[0]
    A=gf(A/SUB,.55); S=gf(S/SUB,2.2)*.8+gf(S/SUB,6)*.5; k=9e-4*NP/1000*1.0; fire=2.2*(1-np.exp(-A/(k*NP/(11 if n=='plume' else 20))))
    al=1-np.exp(-S/(k*NP/9)); OUT.append(np.dstack([fire,al*.55,al*0,al]))
E=np.array(OUT); yy=np.clip(np.minimum(np.arange(H),H-1-np.arange(H))/12,0,1)[:,None]; xx=np.clip(np.minimum(np.arange(W),W-1-np.arange(W))/14,0,1)[None]; E*=(yy*xx)[None,...,None]
np.save(n+'.npy',E.astype('f2')); print(n,'fire',np.round(E[...,0].max((1,2)),2)[::3],'mean',np.round(E[...,0].mean((1,2)),3)[::3])
