"""진화 시트(왼쪽부터 1~3단계, 초록 배경)를 단계별 투명 그림으로 나눈다. python 진화_자르기.py <악마> <시트.png>"""
import sys,numpy as np,scipy.ndimage as nd
from PIL import Image
def key(im):
    a=np.asarray(im.convert('RGB')).astype(float); ex=a[...,1]-np.maximum(a[...,0],a[...,2]); al=np.clip(1-(ex-24)/90,0,1)
    a[...,1]=np.minimum(a[...,1],np.maximum(a[...,0],a[...,2])+3); return np.dstack([a,al*255]).astype('uint8')
def split(a,n):
    L,m=nd.label(nd.binary_dilation(a[...,3]>60,iterations=3)); sz=nd.sum(a[...,3]>60,L,range(1,m+1)); big=sorted(np.argsort(-sz)[:n]+1); ob=nd.find_objects(L); big.sort(key=lambda i:ob[i-1][1].start); out=[]
    for i in big:   # 본체에서 떨어진 작은 조각은 가장 가까운 단계에 붙인다
        keep=L==i; o=ob[i-1]
        for j in range(1,m+1):
            if j in big or sz[j-1]<20: continue
            c=(ob[j-1][1].start+ob[j-1][1].stop)/2
            if min(big,key=lambda b:max(ob[b-1][1].start-c,c-ob[b-1][1].stop,0))==i: keep|=L==j
        b=a.copy(); b[...,3]=np.where(keep,b[...,3],0); im=Image.fromarray(b,'RGBA'); out.append(im.crop(im.getbbox()))
    return out
if __name__=='__main__':
    k,p=sys.argv[1:]; im=Image.open(p); im.convert('RGB').save(f'../../이미지/악마/{k}/진화_시트.png')
    for i,o in enumerate(split(key(im),3)): o.save(f'../../이미지/악마/{k}/진화_{i+1}.png'); print(k,i+1,o.size)
