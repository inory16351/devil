# 부위별로 원본 색을 기준 팔레트로 옮긴다: recolor.py 원본시트 정리시트 출력폴더 피부부위번호들
import sys,os,numpy as np
from PIL import Image
from scipy import ndimage as nd
raw=np.asarray(Image.open(sys.argv[1]).convert('RGB')).astype(float); cl=np.asarray(Image.open(sys.argv[2]))
out=sys.argv[3]; skin=set(map(int,sys.argv[4].split(',')))
T=[((251,233,211),(239,226,206)),((232,213,190),(211,194,174)),((214,190,162),(174,150,122)),((193,167,133),(138,115,92)),((42,36,35),(38,37,35)),((70,66,67),(70,66,67)),((151,33,29),(150,34,32)),((254,231,145),(255,231,143))]
R=np.array([a for a,_ in T],float); G=np.array([b for _,b in T],'uint8')
lab,_=nd.label(nd.binary_dilation(cl[...,3]>0,iterations=3)); b=nd.find_objects(lab); H=cl.shape[0]
it=[(i+1,s) for i,s in enumerate(b) if (cl[s][...,3]>0).sum()>60]
for j,(i,s) in enumerate(sorted(it,key=lambda x:(round((x[1][0].start+x[1][0].stop)/2/(H*.24)),x[1][1].start))):
    m=(cl[s][...,3]>0)&(lab[s]==i); m2=nd.binary_erosion(m,iterations=2)
    L=((raw[s][:,:,None]-R)**2).sum(-1).argmin(-1)
    core=m2 if m2.sum()>200 else m
    cnt=np.bincount(L[core],minlength=len(R)); keep=cnt>max(40,.02*cnt.sum()); L2=((raw[s][:,:,None]-R)**2).sum(-1); L2[:,:,~keep]=1e12; L=L2.argmin(-1)
    if m2.sum()>200:
        ix=nd.distance_transform_edt(~m2,return_distances=False,return_indices=True); L=L[tuple(ix)]
    L=np.stack([nd.uniform_filter((L==k).astype(float),9) for k in range(len(R))]).argmax(0)
    c=G[L]; 
    if j in skin: c=np.broadcast_to(np.array((250,230,210),'uint8'),c.shape)
    Image.fromarray(np.dstack([c,np.where(m,255,0)]).astype('uint8'),'RGBA').save(f'{out}/{j:02d}.png')
