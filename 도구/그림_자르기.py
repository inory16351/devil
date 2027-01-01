"""초록 배경 시트를 잘라 투명 PNG로 저장한다.
python 그림_자르기.py 공격 <악마> <시트>      -> 이미지/악마/<악마>/공격_1~4.png
python 그림_자르기.py 회피 <FR|FL|BR|BL> <시트> -> 이미지/주인공_부위/회피/<방향>_1~5.png
python 그림_자르기.py 소품 <지역> <시트>      -> 이미지/배경/소품/<지역>_1~6.png (자홍 배경 시트)
python 그림_자르기.py 악마 <악마> <폴더>      -> 정면, 진화_1~3, 동작_시트, 인장 (폴더에 evolution, poses, seal.png. 배경은 초록이나 자홍)
python 그림_자르기.py 화면 <시트가 든 폴더>   -> 이미지/화면, 이미지/배경"""
import sys,os
import numpy as np,scipy.ndimage as nd
from PIL import Image
I=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../이미지/')
def key_m(p):   # 자홍 배경을 지운다
    a=np.asarray(Image.open(p).convert('RGB')).astype(float); ex=np.minimum(a[...,0],a[...,2])-a[...,1]; al=np.clip(1-(ex-60)/110,0,1)
    f=nd.binary_erosion(al>.98,iterations=2); ix=nd.distance_transform_edt(~f,return_distances=False,return_indices=True); a[~f]=a[tuple(ix)][~f]; return np.dstack([a,al*255]).astype('uint8')
def key(p):   # 초록을 지우고 가장자리에 번진 초록을 뺀다
    a=np.asarray(Image.open(p).convert('RGB')).astype(float); ex=a[...,1]-np.maximum(a[...,0],a[...,2]); al=np.clip(1-(ex-24)/70,0,1)
    f=al>.98; ix=nd.distance_transform_edt(~nd.binary_erosion(f,iterations=1),return_distances=False,return_indices=True); e=(al<.98)|~nd.binary_erosion(f,iterations=1)
    a[e]=a[tuple(ix)][e]; return np.dstack([a,al*255]).astype('uint8')
def grid(p,cols,rows,n,key=key):
    a=key(p); H,W=a.shape[:2]; lab,k=nd.label(nd.binary_dilation(a[...,3]>60,iterations=5)); cells=[np.zeros((H,W),bool) for _ in range(n)]
    for i,o in enumerate(nd.find_objects(lab),1):
        m=lab==i
        if m.sum()<300: continue
        y,x=nd.center_of_mass(m); c=int(y*rows/H)*cols+int(x*cols/W)
        if c<n: cells[c]|=m
    out=[]
    for m in cells: b=a.copy(); b[...,3]=np.where(m,b[...,3],0); im=Image.fromarray(b,'RGBA'); out.append(im.crop(im.getbbox()))
    return out
def seals(p):   # 위 셋, 아래 둘
    a=key(p); lab,_=nd.label(a[...,3]>60); o=sorted(nd.find_objects(lab),key=lambda o:-(o[0].stop-o[0].start))[:5]; o.sort(key=lambda o:(o[0].start>a.shape[0]*.4,o[1].start)); return [Image.fromarray(a[q],'RGBA') for q in o]
def save(im,p): os.makedirs(os.path.dirname(p),exist_ok=True); im.save(p,optimize=True); print(os.path.relpath(p,I),im.size)
if __name__=='__main__':
    k=sys.argv[1]
    if k=='공격':
        for i,m in enumerate(grid(sys.argv[3],2,2,4),1): save(m,I+f'악마/{sys.argv[2]}/공격_{i}.png')
    elif k=='악마':
        n,d=sys.argv[2],sys.argv[3]+'/'; kk=key_m if np.asarray(Image.open(d+'evolution.png').convert('RGB'))[5,5,0]>128 else key
        a=kk(d+'evolution.png'); H,W=a.shape[:2]; lab,_=nd.label(nd.binary_dilation(a[...,3]>60,iterations=4)); col=np.nonzero(np.diff(np.r_[0,(a[...,3]>60).sum(0)>0,0]))[0].reshape(-1,2); col=[list(c) for c in col if c[1]-c[0]>3]
        while len(col)>4: g=min(range(len(col)-1),key=lambda i:col[i+1][0]-col[i][1]); col[g][1]=col.pop(g+1)[1]   # 가까운 조각끼리 묶어 네 단계로 만든다
        for i,c in enumerate(col): m=Image.fromarray(a[:,c[0]:c[1]],'RGBA'); save(m.crop(m.getbbox()),I+f'악마/{n}/'+('정면' if i==0 else f'진화_{i}')+'.png')
        for p,q in(('evolution','진화_시트'),('poses','동작_시트')): save(Image.open(d+p+'.png').convert('RGB'),I+f'악마/{n}/{q}.png')
        m=Image.fromarray(kk(d+'seal.png'),'RGBA'); m=m.crop(m.getbbox()); m.thumbnail((460,460),Image.LANCZOS); save(m,I+f'화면/인장_{n}.png')
    elif k=='소품':
        for i,m in enumerate(grid(sys.argv[3],3,2,6,key_m),1): save(m,I+f'배경/소품/{sys.argv[2]}_{i}.png')
    elif k=='회피':
        D=dict(FR='앞오른쪽',FL='앞왼쪽',BR='뒤오른쪽',BL='뒤왼쪽')[sys.argv[2]]
        for i,m in enumerate(grid(sys.argv[3],3,2,5),1): save(m,I+f'주인공_부위/회피/{D}_{i}.png')
    else:
        d=sys.argv[2]+'/'; has=lambda n:os.path.exists(d+n+'.png')
        if has('소품'):
            for n,m in zip(['맵_제단','맵_침대','맵_작업대','맵_식탁','맵_문','맵_못'],grid(d+'소품.png',3,2,6)): save(m,I+f'화면/{n}.png')
        if has('인장'):
            for n,m in zip(['허기','탐욕','게으름','원한','외로움'],seals(d+'인장.png')): save(m,I+f'화면/인장_{n}.png')
        for n in ['맵_바닥','배경2_먼폐허','배경3_떠있는바위','앞_실루엣']:
            if has(n): save(Image.fromarray(key(d+n+'.png'),'RGBA'),I+f'화면/{n}.png')
        for n in ['배경1_허공','타이틀_배경','귀환_배경','게임오버_배경','제단_배경','식탁_배경','지역_안식','지역_심판','지역_수명','지역_기록']:
            if has(n): save(Image.open(d+n+'.png').convert('RGB'),I+f'화면/{n}.png')
        for r in ['안식','심판','수명','기록']:
            for l in ['가운데','가까운']:
                if has(f'{r}_{l}'): save(Image.fromarray(key(d+f'{r}_{l}.png'),'RGBA'),I+f'배경/{r}_{l}.png')
