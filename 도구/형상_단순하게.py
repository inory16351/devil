"""공격할 때 나오는 악마의 형상을 이펙트용 틀로 바꾼다: python 형상_단순하게.py [미리보기.jpg]
가는 가닥과 장식을 지워 큰 덩어리만 남기고, 앞으로 나온 얼굴과 발톱만 빛날 자리로 남긴다. 색은 쓰지 않는다. R=빛날 자리, A=몸.
원본은 이미지/악마/이름/동작_시트.png이고 결과는 유니티 Art/st_악마_0~8.png에 덮어쓴다(0은 몸을 다 드러내는 자세). 이미 바꾼 그림은 건너뛴다. 아직 게임에 없는 악마는: python 형상_단순하게.py 새로 -> 이미지/악마/이름/형상_틀.png (4x2칸, 칸마다 522x383)와 미리보기 이미지/악마/새_악마_형상.jpg
눈의 자리가 어긋나지 않도록 그림의 틀(600x440, 발은 바닥)은 pack.py와 같게 맞춘다."""
import sys,os,json,numpy as np
from PIL import Image
from scipy import ndimage as nd
H=os.path.dirname(os.path.abspath(__file__)); U=H+'/../유니티/Assets/Resources/Art/'
def disk(r): y,x=np.mgrid[-r:r+1,-r:r+1]; return x*x+y*y<=r*r
def big(m,n,least):   # 큰 덩어리만 n개까지 남긴다
    l,k=nd.label(m); z=np.bincount(l.ravel()); z[0]=0; return np.isin(l,[i for i in z.argsort()[::-1][:n] if z[i]>=least])
def smooth(m,s): return nd.gaussian_filter(m.astype(float),s)
def simple(a,full=False,low=1.):   # full: 정면을 보고 솟는 모습이라 앞뒤를 가리지 않고 빛날 자리를 고른다
    a=a.astype(float); al=a[...,3]/255; h,w=al.shape; m=np.pad(al>.5,20,mode='constant'); m[-20:]=m[-21]                 # 바닥은 잘린 면이므로 이어 준다
    c=nd.binary_closing(m,disk(7)); o=nd.binary_opening(c,disk(6)); tip=big(nd.binary_opening(c,disk(3))&~nd.binary_dilation(o,disk(2)),3,160)   # 손끝과 뿔처럼 큰 끝은 남긴다
    b=big(nd.binary_closing(o|tip,disk(6)),2,900); b=np.clip((smooth(b,3.2)-.5)*2.6+.5,0,1)[20:-20,20:-20]
    lum=(a[...,:3]@[.3,.55,.15])/255; xs=np.nonzero(b.max(0)>.5)[0]; x0,x1=xs.min(),xs.max(); f=np.clip((np.arange(w)-(x0+.48*(x1-x0)))/max(1,.2*(x1-x0)),0,1)[None]
    if full: f=np.ones_like(f)
    t=np.percentile(lum[al>.5],88 if full else 82); mx=a[...,:3].max(2); sat=(mx-a[...,:3].min(2))/np.maximum(mx,1); top=np.nonzero(b.max(1)>.5)[0]; yy=(np.arange(h)[:,None]-top.min())/max(1,np.ptp(top))
    if full: f=(np.abs(np.arange(w)-(x0+x1)/2)<.27*(x1-x0))[None]*1.; low=.56
    gold=(sat>.52)&(a[...,1]>a[...,2]*1.35)&(a[...,1]>.5*a[...,0])&(yy>.3)   # 금빛 옷 장식은 빛내지 않는다
    q=nd.binary_opening(nd.binary_closing((lum>max(t,.16))&(al>.5)&(f>.3)&~gold&(yy<low),disk(2 if full else 4)),disk(2 if full else 3)); l,k=nd.label(q); best=sorted(range(1,k+1),key=lambda i:-((l==i)*(.25+f)).sum())[:3 if full else 2]   # low: 이보다 아래는 빛내지 않는다(탐욕의 옷). 앞으로 나온 큰 덩어리 둘이면 충분하다
    q=np.isin(l,[i for i in best if (l==i).sum()>110]); q=nd.binary_fill_holes(nd.binary_closing(q,disk(2))) if not full else q; q=np.clip((smooth(q,2)-.42)*2.6+.5,0,1)*(smooth(q,2)>.05)*b
    return np.dstack([q*255,q*255,q*255,b*255]).clip(0,255).astype('uint8')
def fresh():   # 새 악마 다섯
    from 그림_자르기 import grid,key,key_m
    C={'공포':(150,90,255),'허영':(255,90,210),'슬픔':(70,215,255),'질투':(150,255,80),'거짓':(255,110,50)}; I=H+'/../이미지/악마/'; S=Image.new('RGB',(8*240,5*190),(44,52,84))
    for i,(n,c) in enumerate(C.items()):
        p=f'{I}{n}/동작_시트.png'; mg=np.asarray(Image.open(p).convert('RGB'))[5,5,0]>128; P=grid(p,4,2,8,key_m if mg else key); k=min(376/max(m.height for m in P),512/max(m.width for m in P)); T=Image.new('RGBA',(4*522,2*383))
        for j,m in enumerate(P):
            m=m.resize((int(m.width*k),int(m.height*k)),Image.LANCZOS); z=Image.new('RGBA',(522,383)); z.paste(m,((522-m.width)//2,383-m.height)); q=simple(np.asarray(z),low=.45 if n=='허영' else 1.); T.paste(Image.fromarray(q,'RGBA'),(j%4*522,j//4*383))
            b=q[...,3]/255; g=q[...,0]/255; xs=np.linspace(0,1,522)[None]; rim=b*(1-np.roll(np.roll(b,5,0),-5,1))*np.clip(xs*2.4-.6,0,1); glow=nd.gaussian_filter(np.maximum(rim,g),9); C0=np.array(c)/255.
            v=np.array([44,52,84])/255.*(1-b[...,None]*.95)+C0*(rim+glow*.9)[...,None]+(C0*.45+.55)*(g*.9+rim*.5)[...,None]; S.paste(Image.fromarray((v.clip(0,1)*255).astype('uint8')).resize((240,176)),(j*240,i*190+7))
        T.save(f'{I}{n}/형상_틀.png',optimize=True)
    S.save(I+'새_악마_형상.jpg',quality=93)
if __name__=='__main__':
    if sys.argv[1:]==['새로']: fresh(); sys.exit()
    dry=len(sys.argv)>1; S=Image.new('RGB',(9*190,5*150),(60,70,110))
    for i in range(5):
        for p in range(9):
            n=f'{U}st_{i}_{p}.png'; a=np.asarray(Image.open(n).convert('RGBA')); done=bool((a[...,0]==a[...,2]).all()); r=Image.fromarray(a if done else simple(a,p==0,.36 if i==1 else 1.),'RGBA')
            if dry: t=r.copy(); t.thumbnail((190,150)); S.paste(t.convert('RGB'),(p*190,i*150+150-t.height),t.getchannel('A'))
            elif not done: r.save(n,optimize=True)
    if dry: S.save(sys.argv[1],quality=92)
