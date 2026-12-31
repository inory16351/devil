# python check.py 이름 폴더 : 완결된 형태의 합격 기준을 잰다
import sys,numpy as np
from PIL import Image,ImageFilter
from scipy.ndimage import label
n,d=sys.argv[1:3];G=[np.asarray(Image.open(f'{d}/{i:02d}.png').convert('RGB').resize((384,384)))[...,1]/255. for i in range(36)];a=np.array([g.mean() for g in G]);m=a.max();a=a/m;p=int(a.argmax());K=dict(claw=6,noose=6,coins=14).get(n,3);H=n=='harden'
def parts(g):
    b=np.asarray(Image.fromarray(((g>.12)*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)))>0;l,c=label(b,np.ones((3,3)));w=np.sort(np.bincount(l.ravel(),g.ravel())[1:])[::-1];t=w.sum() or 1;return int((w>t*.012).sum()),w[:K].sum()/t
P=[parts(g) for g in G];drop=max(a[i]-a[i+1] for i in range(4,35));cnt=max(P[i][0] for i in range(1,25));whole=min(P[i][1] for i in range(1,21));e=max(max(g[[0,-1]].max(),g[:,[0,-1]].max()) for g in G)
r=dict(peak=(p,2<=p<=(16 if H else 5)),f1=(round(a[1],2),H or a[1]>.4),f12=(round(a[12],2),H or .35<=a[12]<=.75),f24=(round(a[24],2),H or .05<=a[24]<=.3),last=(round(a[35],3),a[35]<.005),drop=(round(drop,2),drop<.12),pieces=(cnt,cnt<=K),whole=(round(float(whole),2),whole>.9),edge=(round(float(e),2),e<.25))
print(n,'PASS' if all(v[1] for v in r.values()) else 'FAIL',' '.join(f"{k}={v[0]}{'' if v[1] else '(X)'}" for k,v in r.items()))
