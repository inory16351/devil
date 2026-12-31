# 녹색 배경 플랫 시트를 색 수를 줄여 정리하고 정면, 옆면, 뒷면으로 자른다: flatten.py 원본.png 출력폴더 [밝은밀랍색:바꿀색]
import sys,os,numpy as np
from PIL import Image
from scipy import ndimage as nd
from scipy.cluster.vq import kmeans2
TH=float(os.environ.get('MERGE','14')); src,out=sys.argv[1:3]; os.makedirs(out,exist_ok=True)
a=np.asarray(Image.open(src).convert('RGB')).astype(float)
bg=(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20); fg=nd.binary_erosion(~bg,iterations=1)
px=a[fg]; rng=np.random.default_rng(1)
q,cn=np.unique((px//12).astype(int),axis=0,return_counts=True); q=q[cn>.0008*len(px)]*12+6.
C,_=kmeans2(px[rng.choice(len(px),60000)],q,minit='matrix',iter=12); C=C[~np.isnan(C).any(1)]
w=np.bincount(((px[::7,None]-C)**2).sum(-1).argmin(1),minlength=len(C)).astype(float)
while True:
    d=np.linalg.norm(C[:,None]-C,axis=-1)+np.eye(len(C))*1e9; i,j=np.unravel_index(d.argmin(),d.shape)
    if d[i,j]>=TH: break
    C[i]=(C[i]*w[i]+C[j]*w[j])/(w[i]+w[j]); w[i]+=w[j]; C=np.delete(C,j,0); w=np.delete(w,j)
L=np.stack([((a-c)**2).sum(-1) for c in C]).argmin(0)
L=np.where(fg,L,-1); ix=nd.distance_transform_edt(~fg,return_distances=False,return_indices=True); L=L[tuple(ix)]
S=a.shape[1]/1536
for big in (60,400,3000):
    bad=np.zeros(bg.shape,bool)
    for k in range(len(C)):
        lab,n=nd.label((L==k)&~bg); 
        for i,s in enumerate(nd.find_objects(lab),1):
            sl=tuple(slice(max(0,x.start-2),x.stop+2) for x in s); m=lab[sl]==i; z=m.sum()
            if z>big*S*S: continue
            r=nd.binary_dilation(m,iterations=2)&~m&~bg[sl]
            ring=nd.binary_dilation(m,iterations=2)&~m
            if r.sum()<.5*ring.sum(): continue  # 끈처럼 배경에 둘러싸인 가는 조각은 그대로 둔다
            nb=np.bincount(L[sl][r],minlength=len(C)).argmax(); dist=np.linalg.norm(C[k]-C[nb])
            solid=nd.binary_erosion(m,iterations=5).any()
            if z<40*S*S or (dist<75 and not (solid and z>1500*S*S)): bad[sl]|=m
    ix=nd.distance_transform_edt(bad|bg,return_distances=False,return_indices=True); L=np.where(bad,L[tuple(ix)],L)
L=np.stack([nd.uniform_filter((L==k).astype(np.float32),5) for k in range(len(C))]).argmax(0)
P=C.copy()
for z in sys.argv[3:]:
    f,t=[tuple(int(x[i:i+2],16) for i in (0,2,4)) for x in z.split(':')]; P[np.linalg.norm(C-np.array(f),axis=1).argmin()]=t
al=nd.gaussian_filter((~bg).astype(float),.8)*255
o=np.dstack([P[L],al]).round().astype('uint8'); lab,n=nd.label(nd.binary_dilation(~bg,iterations=8))
sz=np.bincount(lab.ravel()); sz[0]=0; keep=sorted(sz.argsort()[-3:],key=lambda k:nd.find_objects((lab==k).astype(int))[0][1].start)
Image.fromarray(o,'RGBA').save(out+'/시트.png')
for k,nm in zip(keep,('정면','옆면','뒷면')):
    s=nd.find_objects((lab==k).astype(int))[0]; v=o[s].copy(); v[lab[s]!=k]=0; Image.fromarray(v,'RGBA').save(f'{out}/{nm}.png')
print(out,len(C),['%02x%02x%02x'%tuple(int(v) for v in c) for c in C])
