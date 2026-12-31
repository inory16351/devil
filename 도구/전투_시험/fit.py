# 부위 시트를 통그림에 맞춰 위치와 크기를 찾을 때 쓴 코드. 작업 폴더 경로를 쓰므로 그대로 실행되지는 않는다. 결과는 이미지/주인공_부위/사선 폴더와 joints.json에 있다.
# 방향별 부위 시트를 통그림에 맞추고 관절 위치를 계산한다
import os,json,sys,numpy as np
from PIL import Image
from scipy import ndimage as nd
from scipy.optimize import minimize
from scipy.signal import fftconvolve as fc
from concurrent.futures import ProcessPoolExecutor
os.chdir(os.path.dirname(os.path.abspath(__file__))); A='../art/tv/'; R3='../rig3/'; GR=(0,255,0)
def key(p):
    a=np.asarray(Image.open(p).convert('RGB')).astype(float); b=(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20); return a,b
def parts(p,n):
    a,b=key(p); lab,_=nd.label(~b); sz=np.bincount(lab.ravel()); sz[0]=0; o=[]
    for k in sz.argsort()[-n:]:
        s=nd.find_objects((lab==k).astype(int))[0]; o.append((s[1].start,np.where((lab[s]==k)[...,None],a[s],0),lab[s]==k))
    return [x[1:] for x in sorted(o,key=lambda x:x[0])]
def layer(p):
    a=np.asarray(Image.open(p)); m=a[...,3]>127; s=nd.find_objects(m.astype(int))[0]; return a[s][...,:3].astype(float),m[s]
ORD=dict(FL=['armL','armE','leg1','leg2'],BR=['armE','armL','leg1','leg2'],BL=['armE','armL','leg1','leg2'])
Z=dict(FR=['armE','leg2','leg1','head','dress','lamp','armL','cord'],FL=['leg1','leg2','head','lamp','armL','cord','dress','armE'],BR=['leg2','leg1','lamp','armL','cord','head','dress','armE'],BL=['armE','leg1','leg2','head','dress','lamp','armL','cord'])
HINT={('FL','armE'):(644,824),('BR','armL'):(687,739),('FL','armL'):(234,774),('BR','armE'):(225,801),('FL','cord'):(144,924),('BR','cord'):(777,846),('BL','cord'):(714,975)}  # 옷과 색이 비슷해 헷갈리는 부위는 위치를 알려 준다
def fit(z):
    d,n,c,m,rng=z; K,kb=key(f'{A}{d}/{d}.png'); K[kb]=GR; H,W=kb.shape; h,w=m.shape
    ix=nd.distance_transform_edt(~m,return_distances=False,return_indices=True); c=c[tuple(ix)]; vis=np.ones_like(m)
    if n.startswith('leg'): vis[:int(h*.62)]=0
    f=8; Ks=np.asarray(Image.fromarray(K.astype('uint8')).resize((W//f,H//f),Image.BOX)).astype(float); cand=[]
    for s in np.linspace(*rng,7):  # 대략의 위치는 전체를 훑어서 찾는다
        z2=(max(4,round(w*s/f)),max(4,round(h*s/f))); cs=np.asarray(Image.fromarray(c.astype('uint8')).resize(z2,Image.BOX)).astype(float); pad=2; ms=np.asarray(Image.fromarray(((m&vis)*255).astype('uint8')).resize(z2,Image.BOX))>127
        if ms.sum()<6: continue
        r=(slice(None,None,-1),)*2; e=0; mf=ms.astype(float)
        for i in range(3): e=e+fc(Ks[...,i]**2,mf[r],'same')-2*fc(Ks[...,i],(mf*cs[...,i])[r],'same')+(mf*cs[...,i]**2).sum()
        e=e/ms.sum(); e+=(np.hypot(*np.mgrid[-1:1:e.shape[0]*1j,-1:1:e.shape[1]*1j]))*200
        for _ in range(2):
            y,x=np.unravel_index(e.argmin(),e.shape); cand.append((e[y,x],s,x*f+f/2,y*f+f/2)); e[max(0,y-6):y+7,max(0,x-6):x+7]=1e9
    if (d,n) in HINT: cand=[(0,s,HINT[d,n][0]+a,HINT[d,n][1]+b) for s in np.linspace(*rng,3) for a,b in((0,0),(18,0),(0,18))]
    Kb=nd.gaussian_filter(K,(3,3,0)); cb=nd.gaussian_filter(c,(2,2,0)); st=max(3,int(((m&vis).sum()/4000)**.5)); yy,xx=np.nonzero((m&vis)[::st,::st]); yy*=st; xx*=st; col=cb[yy,xx]
    P=np.pad(m,12); e=nd.binary_dilation(P,iterations=9)&~nd.binary_dilation(P,iterations=6); ey,ex=np.nonzero(e); ey=ey[::5]-12; ex=ex[::5]-12; k=ey>(h*.62 if n.startswith('leg') else -99); ey=ey[k]; ex=ex[k]
    def xf(p,x,y): X=(x-w/2)*p[0]; Y=(y-h/2)*p[0]; C,S=np.cos(p[1]),np.sin(p[1]); return X*C-Y*S+p[2]*100,X*S+Y*C+p[3]*100
    def loss(p):
        X,Y=xf(p,xx,yy); v=np.stack([nd.map_coordinates(Kb[...,i],[Y,X],order=1,cval=GR[i]) for i in range(3)],1); X,Y=xf(p,ex,ey)
        return np.minimum(np.linalg.norm(v-col,axis=1),80).mean()+18*(1-nd.map_coordinates(kb.astype(float),[Y,X],order=1,cval=1)).mean()+300*max(0,rng[0]-p[0],p[0]-rng[1])+60*max(0,abs(p[1])-.2)
    best=None
    for _,s,x,y in sorted(cand)[:9 if (d,n) in HINT else 5]:
        p0=[s,0,x/100,y/100]; r=minimize(loss,p0,method='Nelder-Mead',options=dict(maxiter=170,initial_simplex=[p0]+[[p0[j]+(.04,.05,.15,.15)[j]*(i==j) for j in range(4)] for i in range(4)]))
        if best is None or r.fun<best.fun: best=r
    p=best.x; Y,X=np.mgrid[:H,:W]; C,S=np.cos(p[1]),np.sin(p[1]); dx=X-p[2]*100; dy=Y-p[3]*100; sx=(dx*C+dy*S)/p[0]+w/2; sy=(-dx*S+dy*C)/p[0]+h/2
    c=np.dstack([nd.median_filter(c[...,i],7) for i in range(3)]) if n!='head' else c
    o=np.dstack([nd.map_coordinates(c[...,i],[sy,sx],order=1,mode='nearest') for i in range(3)]+[nd.map_coordinates(nd.gaussian_filter(m.astype(float),.7),[sy,sx],order=1)*255])
    Image.fromarray(o.clip(0,255).astype('uint8'),'RGBA').save(f'{d}_{n}.png'); return d,n,round(best.fun,1),[round(float(v),3) for v in p]
def joints(d):
    M={n:np.asarray(Image.open(f'{d}_{n}.png'))[...,3]>127 for n in Z[d]}; J={}
    cen=lambda m:[round(float(v)) for v in np.argwhere(m).mean(0)[::-1]]
    for n in('armL','armE','leg1','leg2'):
        m=M[n]; pts=np.argwhere(m)[:,::-1].astype(float); y0=pts[:,1].min(); top=pts[pts[:,1]<y0+(56 if n[0]=='a' else 70)].mean(0); far=pts[np.linalg.norm(pts-top,axis=1).argmax()]; ax=far-top; L=np.linalg.norm(ax); t=((pts-top)@ax)/L**2
        at=lambda a:[round(float(v)) for v in pts[abs(t-a)<.03].mean(0)]; J[n]=[at(.04),at(.46 if n[0]=='a' else .42),at(.76)]
    h=np.argwhere(M['head']); b=h[h[:,0]>h[:,0].max()-40]; J['neck']=[round(float(b[:,1].mean())),int(h[:,0].max()-10)]; s=nd.find_objects(M['head'].astype(int))[0]; J['hair']=[(s[1].start+s[1].stop)//2,(s[0].start+s[0].stop)//2+20]
    s=nd.find_objects(M['lamp'].astype(int))[0]; J['piv']=[(s[1].start+s[1].stop)//2,s[0].start+22]; J['lampC']=[J['piv'][0],int(s[0].start+(s[0].stop-s[0].start)*.62)]
    a=[np.argwhere(M[k])[:,0].max() for k in('leg1','leg2')]; J['root']=[round((cen(M['leg1'])[0]+cen(M['leg2'])[0])/2),int(sum(a)/2)]; return J
def comp(d):
    K,_=key(f'{A}{d}/{d}.png'); o=Image.new('RGBA',(K.shape[1],K.shape[0]),GR+(255,))
    for n in Z[d]: o.alpha_composite(Image.open(f'{d}_{n}.png'))
    Q=np.asarray(o.convert('RGB')).astype(float); D=np.linalg.norm(Q-K,axis=-1); fg=(np.linalg.norm(K-GR,axis=-1)>90)|(np.linalg.norm(Q-GR,axis=-1)>90); bad=(D>55)&fg; print(d,'윤곽선을 뺀 차이 %.1f%%'%(100*nd.binary_opening(bad,iterations=3).sum()/fg.sum()))
    return np.hstack([K,Q,np.where(bad[...,None],(255,0,160),K*.4+130)]).clip(0,255).astype('uint8')
if __name__=='__main__':
    os.makedirs(A+'FR',exist_ok=True); Image.open(A+'FR.png').save(A+'FR/FR.png'); h=Image.open(R3+'handN.png'); h.alpha_composite(Image.open(R3+'armN.png')); h.save('FR_armL.png')
    for a,b in dict(armF='armE',legF='leg2',legN='leg1',head='head',dress='dress',lamp='lamp',cord='cord').items(): Image.open(f'{R3}{a}.png').save(f'FR_{b}.png')
    J=[]
    for d in sys.argv[1:] or ('FL','BR','BL'):
        for n,(c,m) in zip(ORD[d],parts(f'{A}{d}1/{d}1.png',4)): J.append((d,n,c,m,(.62,1.0)))
        for n,(c,m) in zip(('dress','head'),parts(f'{A}{d}2/{d}2.png',2)): J.append((d,n,c,m,(.75,1.25)))
        for n in('lamp','cord'): J.append((d,n,*layer(f'FR_{n}.png'),(.93,1.07) if n=='lamp' else (.85,1.1)))
    with ProcessPoolExecutor(4) as ex:
        for r in ex.map(fit,J): print(*r)
    json.dump({d:joints(d) for d in Z},open('joints.json','w')); print(open('joints.json').read())
    Image.fromarray(np.vstack([np.hstack([comp('FL'),comp('BR')]),np.hstack([comp('BL'),comp('FR')])])).resize((1856,1130)).save('fit.png')
