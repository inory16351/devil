# 부위 시트를 투명 배경의 부위별 이미지로 자른다: slice.py 시트.png 출력폴더
import sys,os,json,numpy as np
from PIL import Image
from scipy import ndimage as nd
im=Image.open(sys.argv[1]).convert('RGBA'); out=sys.argv[2]; os.makedirs(out,exist_ok=True)
a=np.asarray(im); lab,n=nd.label(nd.binary_dilation(a[...,3]>0,iterations=3))
b=nd.find_objects(lab); H=a.shape[0]
items=[(i+1,s) for i,s in enumerate(b) if (a[s][...,3]>0).sum()>60]
info=[]
for j,(i,s) in enumerate(sorted(items,key=lambda x:(round((x[1][0].start+x[1][0].stop)/2/(H*.24)),x[1][1].start))):
    p=a[s].copy(); p[lab[s]!=i]=0
    Image.fromarray(p).save(f'{out}/{j:02d}.png'); info.append((j,s[1].start,s[0].start,p.shape[1],p.shape[0]))
for x in info: print(*x)
