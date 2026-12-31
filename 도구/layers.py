import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd
import os; os.chdir(os.path.dirname(os.path.abspath(__file__)))
a=np.asarray(Image.open('주인공_정면_원본.png')).copy(); H,W=a.shape[:2]
C=dict(hair=(38,37,35),ribbon=(70,66,67),skin=(250,230,210),ivory=(239,226,206),tan=(211,194,174),mud=(174,150,122),red=(150,34,32),pane=(255,231,143),eye=(24,24,28))
L=np.full((H,W),-1); names=list(C)
for i,n in enumerate(names): L[(a[...,:3]==C[n]).all(-1)&(a[...,3]>0)]=i
is_=lambda *n: np.isin(L,[names.index(x) for x in n])
Y,X=np.mgrid[:H,:W]; z=lambda pts:[(x/2+40,y/2+290) for x,y in pts]
def poly(pts):
    im=Image.new('L',(W*4,H*4)); ImageDraw.Draw(im).polygon([(x*4,y*4) for x,y in z(pts)],fill=255); return np.asarray(im.resize((W,H),Image.BOX))>127
def save(n,m,col):
    col=col.astype(float); ix=nd.distance_transform_edt(~m,return_distances=False,return_indices=True); c=col[tuple(ix)]
    al=nd.gaussian_filter(m.astype(float),.8)
    os.makedirs('리깅_부위',exist_ok=True); Image.fromarray(np.dstack([c,al*255]).astype('uint8'),'RGBA').save('리깅_부위/'+n+'.png')
rgb=a[...,:3]; dark=is_('hair','ribbon','eye')
# 손, 끈, 등불, 소맷단
zx,zy=(X-40)*2,(Y-290)*2
handL=is_('skin')&(zx<215)&(zy>520); handR=is_('skin')&(zx>810)&(zy>520)
cordL=is_('red')&(zx<240)&(zy>485); cuffL=is_('ivory')&(zx<292)&(zy>455)&(zy<565)
cuffR=is_('ivory')&(zx>776)&(zy>465)&(zy<575)
lamp=(zx<215)&(zy>615)&is_('hair','ribbon','eye','pane')
ring=(np.hypot(zx-131,zy-662)<53)&(np.hypot(zx-131,zy-662)>36)
fill=lambda m,k:np.where(m[...,None],np.array(C[k]),0)
def close(m,r=2): return nd.binary_closing(m,iterations=r)
lc=rgb.copy(); lc[ring&~lamp]=C['hair']; save('lamp',lamp|ring,lc)
hL=nd.binary_dilation(handL,iterations=1)|(poly([(150,540),(215,520),(225,490),(180,490)])); save('handL',hL,fill(hL,'skin'))
save('cordL',cordL,rgb)
hR=nd.binary_dilation(handR,iterations=1)|poly([(815,570),(880,570),(870,520),(825,520)]); save('handR',hR,fill(hR,'skin'))
for n,c in(('cuffL',cuffL|(poly([(178,490),(225,465),(262,480),(280,520),(250,540),(190,530)]))),('cuffR',cuffR)):
    c=close(c); e=c&~nd.binary_erosion(c,iterations=1); col=fill(c,'ivory'); col[e]=(150,130,108); save(n,c,col)
def sleeve(n,pts):
    m=poly(pts); m=nd.gaussian_filter(m.astype(float),4)>.5; col=fill(m,'tan'); e=m&~nd.binary_erosion(m,iterations=2); col[e]=(142,122,100); save(n,m,col)
sleeve('armL',[(405,165),(345,255),(280,318),(222,385),(206,440),(222,488),(268,500),(300,462),(345,385),(400,285),(438,200),(442,160)])
sleeve('armR',[(735,165),(778,255),(828,318),(862,385),(870,440),(852,488),(806,500),(784,462),(752,385),(718,285),(698,200),(696,160)])
# 몸통: 팔이 있던 자리를 치마 선으로 정리
dress=is_('ivory','tan','mud','red')|(is_('hair')&(zy>150)&(zy<260)&(zx>540)&(zx<640))
dress&=~(cuffL|cuffR|cordL)&(zy>40)
arm=(zy>110)&(zy<530)
cutL=arm&~poly([(450,40),(450,110),(392,150),(388,180),(400,215),(385,300),(352,410),(310,530),(1000,530),(1000,40)])
cutR=arm&~poly([(690,40),(690,110),(742,150),(740,190),(728,215),(732,300),(745,410),(764,530),(0,530),(0,40)])
dress&=~cutL&~cutR; lab,n=nd.label(dress); dress=lab==np.bincount(lab.ravel())[1:].argmax()+1
save('dress',dress,rgb)
# 다리
leg=dark&(zy>1020)|((zy>1100)&is_('ivory','tan','mud')&(Y>860)); leg|=(Y>868)&(L>=0)
for n,s in(('legL',X<306),('legR',X>=306)):
    m=leg&s; up=poly([(385,860),(482,860),(480,1165),(392,1165)] if n=='legL' else [(578,860),(675,860),(665,1165),(578,1165)])
    col=np.where((m&~up)[...,None],rgb,np.array(C['hair'])); m=close(m|up); bad=(col.sum(-1)==0); col[bad]=C['hair']; lb,_=nd.label(m); m=lb==np.bincount(lb.ravel())[1:].argmax()+1; save(n,m,col)
# 머리
head=(Y<345)&is_('hair','ribbon','eye','skin')&~dress; 
nk=(abs(X-326)<17)&(Y>300)&(Y<338); col=rgb.copy(); col[nk]=C['skin']; head|=nk
hf=nd.binary_fill_holes(head)&(Y<235); ix=nd.distance_transform_edt(~head,return_distances=False,return_indices=True); col=np.where((hf&~head)[...,None],np.array(C['skin']),col); head|=hf; col=col.astype('uint8'); d=np.hypot((X-328)/1.0,(Y-288)/1.0); mo=(abs(d-9)<1.4)&(Y<284); col[mo]=C['hair']; save('head',head,col)
bl=col.copy(); e=(X>250)&(X<402)&(Y>232)&(Y<258)&is_('eye'); bl[e]=C['skin']; save('head_blink',head,bl)
