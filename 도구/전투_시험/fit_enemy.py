# 적과 사역마의 부위 시트를 통그림에 맞추고 관절 위치를 계산한다
import os,sys,json,numpy as np
from PIL import Image
from scipy import ndimage as nd
from scipy.optimize import minimize
from scipy.signal import fftconvolve as fc
from concurrent.futures import ProcessPoolExecutor
os.environ['OMP_NUM_THREADS']='1'
D=os.path.dirname(os.path.abspath(__file__))+'/'; A=D+'../art/en/'; GR=np.array((0,255,0.)); SZ=1000
N=dict(sheep='body head leg1 leg2 leg3 leg4',owl='body head wingA wingB',judge='body head armA armB leg1 leg2',crow='body head wingA wingB panA panB',tailor='body head armA armB',spider='body leg1 leg2 leg3 leg4',ink='body head armA armB leg1 leg2',book='up low tongue leg1 leg2',rab='body head earA earB armA armB')
# (양수면 너비, 음수면 배율), 가운데 x, y
HINT={('rab','F','armA'):(-1.,200,650),('rab','B','head'):(-1.,440,480),('sheep','F','body'):(640,645,435),('sheep','F','leg3'):(-.6,690,760),('owl','F','wingA'):(330,187,337),('sheep','F','leg1'):(-.55,250,790),('sheep','F','leg2'):(-.55,462,810),('sheep','F','leg4'):(-.55,855,650),('crow','F','body'):(400,460,640),('crow','F','wingA'):(-1.15,215,430),('crow','F','wingB'):(-1.15,770,430),('crow','F','panA'):(215,133,545),('crow','F','panB'):(215,868,545),('ink','F','leg1'):(-.85,268,895),('book','F','leg1'):(-.78,290,790),('spider','F','leg4'):(-.75,860,510),('sheep','B','head'):(500,270,270),('sheep','B','body'):(757,584,492),('sheep','B','leg1'):(-.62,150,585),('sheep','B','leg2'):(-.62,288,810),('sheep','B','leg3'):(-.62,654,830),('sheep','B','leg4'):(-.62,893,790),('crow','B','panA'):(215,130,547),('judge','B','leg1'):(-.95,247,903),('judge','B','leg2'):(-.95,417,903),('ink','B','armB'):(-.95,865,648),('ink','B','leg1'):(-.9,275,895),('book','B','up'):(672,451,267),('book','B','low'):(860,517,508),('book','B','leg1'):(-.8,350,812),('book','B','leg2'):(-.8,650,730),('spider','B','leg1'):(-.8,197,467)}  # 색이 비슷해 헷갈리는 부위
def key(p):
    im=Image.open(p).convert('RGB'); a=np.asarray(im).astype(float); return a,(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20)
def whole(k):
    n,v=k; p=A+(f'RAB_{v}_ref.png' if n=='rab' else f'{n}_{v}/{n}_{v}.png'); a,b=key(p); a=np.asarray(Image.fromarray(a.astype('uint8')).resize((SZ,SZ),Image.LANCZOS)).astype(float); b=(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20); return a,b
def parts(n,v):
    a,b=key(A+f'{n}_{v}P/{n}_{v}P.png'); names=N[n].split(); lab,_=nd.label(nd.binary_dilation(~b,iterations=3)); sz=np.bincount(lab.ravel(),weights=(~b).ravel()); sz[0]=0; ks=[k for k in sz.argsort()[::-1][:len(names)] if sz[k]>400]; o=[]
    for k in ks:
        m=(lab==k)&~b; s=nd.find_objects(m.astype(int))[0]; o.append(((s[0].start+s[0].stop)/2,(s[1].start+s[1].stop)/2,a[s],m[s]))
    H=a.shape[0]
    if len(names)>=5 and max(x[0] for x in o)-min(x[0] for x in o)>H*.28:
        ys=sorted(x[0] for x in o); g=max(range(len(ys)-1),key=lambda i:ys[i+1]-ys[i]); c=(ys[g]+ys[g+1])/2; o.sort(key=lambda x:(x[0]>c,x[1]))
    else: o.sort(key=lambda x:x[1])
    return names,o,len(ks)
BASE=dict(spider='body',book='up',crow='wingB')
def fit(z):
    n,v,name,c,m,b0=z; lo,hi=(.6,1.6) if b0 is None else (b0*.74,b0*1.34); H_=(n,v,name) in HINT; K,kb=whole((n,v)); K[kb]=GR; h,w=m.shape
    ix=nd.distance_transform_edt(~nd.binary_erosion(m,iterations=2),return_distances=False,return_indices=True); c=c[tuple(ix)]; f=8; Ks=np.asarray(Image.fromarray(K.astype('uint8')).resize((SZ//f,)*2,Image.BOX)).astype(float); cand=[]
    for s in np.linspace(lo,hi,15):
        z2=(max(3,round(w*s/f)),max(3,round(h*s/f)))
        if max(z2)>SZ//f*1.15: continue
        cs=np.asarray(Image.fromarray(c.astype('uint8')).resize(z2,Image.BOX)).astype(float); mf=(np.asarray(Image.fromarray((m*255).astype('uint8')).resize(z2,Image.BOX))>127).astype(float)
        if mf.sum()<5: continue
        r=(slice(None,None,-1),)*2; e=0
        P=np.pad(Ks,((20,20),(20,20),(0,0)),constant_values=0); P[...,1][:20]=255;P[...,1][-20:]=255;P[...,1][:,:20]=255;P[...,1][:,-20:]=255
        for i in range(3): e=e+fc(P[...,i]**2,mf[r],'same')-2*fc(P[...,i],(mf*cs[...,i])[r],'same')+(mf*cs[...,i]**2).sum()
        e=np.sqrt(np.maximum(e/mf.sum(),0))-14*np.log(s)  # 같은 조건이면 큰 쪽을 고른다
        for _ in range(2):
            y,x=np.unravel_index(e.argmin(),e.shape); cand.append((e[y,x],s,(x-20)*f+4,(y-20)*f+4)); e[max(0,y-5):y+6,max(0,x-5):x+6]=1e9
    if (n,v,name) in HINT: s0,x0,y0=HINT[n,v,name]; s0=-s0 if s0<0 else s0/w; lo,hi=s0*.72,s0*1.38; cand=[(0,s0*a,x0+b,y0+c2) for a,b,c2 in((1,0,0),(.85,0,0),(1.12,0,0),(1,25,0),(1,0,25),(1,-25,-20))]
    Kb=nd.gaussian_filter(K,(3,3,0)); st=max(2,int((m.sum()/3500)**.5)); yy,xx=np.nonzero(m[::st,::st]); yy*=st; xx*=st; col=nd.gaussian_filter(c,(2,2,0))[yy,xx]
    P=np.pad(m,12); e=nd.binary_dilation(P,iterations=9)&~nd.binary_dilation(P,iterations=6); ey,ex=np.nonzero(e); ey=ey[::5]-12; ex=ex[::5]-12
    def xf(p,x,y): X=(x-w/2)*p[0]; Y=(y-h/2)*p[0]; C,S=np.cos(p[1]),np.sin(p[1]); return X*C-Y*S+p[2]*100,X*S+Y*C+p[3]*100
    def loss(p):
        X,Y=xf(p,xx,yy); q=np.stack([nd.map_coordinates(Kb[...,i],[Y,X],order=1,cval=GR[i]) for i in range(3)],1); X,Y=xf(p,ex,ey)
        return np.minimum(np.linalg.norm(q-col,axis=1),110).mean()+22*(1-nd.map_coordinates(kb.astype(float),[Y,X],order=1,cval=1)).mean()+60*max(0,abs(p[1])-.35)+400*max(0,lo-p[0],p[0]-hi)
    best=None
    for _,s,x,y in sorted(cand)[:4]:
        for a0 in(0,.18,-.18):
            p0=[s,a0,x/100,y/100]; r=minimize(loss,p0,method='Nelder-Mead',options=dict(maxiter=130,initial_simplex=[p0]+[[p0[j]+(.05,.08,.18,.18)[j]*(i==j) for j in range(4)] for i in range(4)]))
            if best is None or r.fun<best.fun: best=r
    r=minimize(loss,best.x,method='Nelder-Mead',options=dict(maxiter=160)); p=r.x
    Y,X=np.mgrid[:SZ,:SZ]; C,S=np.cos(p[1]),np.sin(p[1]); dx=X-p[2]*100; dy=Y-p[3]*100; sx=(dx*C+dy*S)/p[0]+w/2; sy=(-dx*S+dy*C)/p[0]+h/2
    o=np.dstack([nd.map_coordinates(c[...,i],[sy,sx],order=1,mode='nearest') for i in range(3)]+[nd.map_coordinates(nd.gaussian_filter(m.astype(float),.7),[sy,sx],order=1)*255])
    Image.fromarray(o.clip(0,255).astype('uint8'),'RGBA').save(D+f'E/{n}_{v}_{name}.png'); return n,v,name,round(float(r.fun),1),[round(float(q),2) for q in p]
if __name__=='__main__':
    os.makedirs(D+'E',exist_ok=True); J=[]
    for k in sys.argv[1:]:
        k,*only=k.split(':'); only=only[0].split(',') if only else []; n,v=k.split('_'); names,o,c=parts(n,v); print(k,len(names),c)
        J+=[[n,v,a,q[2],q[3],None] for a,q in zip(names,o) if not only or a in only]
    with ProcessPoolExecutor(4) as x:
        base=[j for j in J if j[2]==BASE.get(j[0],'head')]; S={}
        for r in x.map(fit,base): print(*r,flush=True); S[r[:2]]=r[4][0]
        rest=[j for j in J if j[2]!=BASE.get(j[0],'head')]
        for j in rest: j[5]=S.get((j[0],j[1]))
        for r in x.map(fit,rest): print(*r,flush=True)
