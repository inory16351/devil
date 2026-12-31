# 격자를 게임 카메라 각도로 훑어 불, 연기, 불투명도 세 채널로 그린다
import sys,numpy as np
from scipy.ndimage import map_coordinates as mc,gaussian_filter as gf
from concurrent.futures import ProcessPoolExecutor
n=sys.argv[1]; PX=224; Z=np.load(n+'_g.npz'); d,f,vs=Z['d'],Z['f'],float(Z['vs']); C=dict(burst=(6.4,(0,0,1.1),(-2.8,-2.8)),jet=(8.2,(3.1,0,.8),(-1.8,-1.9)),ring=(6.4,(0,0,.3),(-3,-3)))[n]; ext,tg,org=C; Kd,Ks,Ke=dict(burst=(3.2,2.2,2.6),jet=(3.2,2.2,2.6),ring=(3.0,1.6,0))[n]
T=.86; S,Co=np.sin(T),np.cos(T); u=(np.arange(PX)+.5)/PX-.5; X=u*ext; U=-u*ext; ds=.055; dd=np.arange(-3.4,3.4,ds)
def one(i):
    a=d[i].astype('f4'); q=f[i].astype('f4'); sh=np.exp(-Ks*vs*np.cumsum(a[:,:,::-1],2)[:,:,::-1])*.62+np.exp(-Ks*vs*np.cumsum(a,0))*.5
    e=np.clip((q-.12)/.3,0,1); e=e*e*(1-.82*np.clip((q-.42)/.3,0,1)); e=e
    w=np.ones(a.shape,'f4')
    for ax in (0,1):
        L=a.shape[ax]; t=np.minimum(np.arange(L),L-1-np.arange(L))/(L*.10); t=np.clip(t,0,1); w=w*t.reshape([-1 if k==ax else 1 for k in range(3)])
    a=a*w; e=e*w; sh=sh*np.minimum(1,w*2)
    sx,su,dp=np.meshgrid(X,U,dd,indexing='xy'); x=sx+tg[0]; y=su*S+dp*Co+tg[1]; z=su*Co-dp*S+tg[2]; c=np.array([(x-org[0])/vs,(y-org[1])/vs,z/vs-.0]); g=lambda A:mc(A,c,order=1,mode='constant',cval=0,prefilter=False)
    A=g(a); s=1-np.exp(-A*Kd*ds*3); Tr=np.cumprod(1-s,2)/np.maximum(1-s,1e-4); return np.dstack([(g(e)*Tr).sum(2)*ds*Ke*2.2,(g(sh)*s*Tr).sum(2),1-Tr[...,-1]*(1-s[...,-1])]).astype('f4')
if __name__=='__main__':
    with ProcessPoolExecutor(3) as p: R=np.stack(list(p.map(one,range(len(d)))))
    R=np.dstack([R.reshape(-1,PX,3)]).reshape(-1,PX,PX,3); R=np.concatenate([R[...,:2],np.zeros_like(R[...,:1]),R[...,2:]],-1); np.save(n+'.npy',R.astype('f2'))
