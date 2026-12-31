# 플랫 시트 정리: 색을 정해진 팔레트로 맞추고 작은 얼룩을 지운다
import sys, numpy as np
from PIL import Image
from scipy import ndimage as nd
src,dst,bg=sys.argv[1],sys.argv[2],sys.argv[3]
PAL=dict(hair=(38,37,35),ribbon=(70,66,67),skin=(250,230,210),ivory=(239,226,206),ivory2=(211,194,174),mud=(174,150,122),red=(150,34,32),pane=(255,231,143),eye=(24,24,28))
bgc={'grey':(131,131,131),'green':(0,255,0)}[bg]
cols=np.array([bgc]+list(PAL.values()),float)
a=np.asarray(Image.open(src).convert('RGB')).astype(float)
if bg=='green':
    gmask=(a[...,1]>a[...,0]*1.25+15)&(a[...,1]>a[...,2]*1.25+15)
d=((a[:,:,None]-cols)**2).sum(-1); L=d.argmin(-1)
if bg=='green': L[gmask]=0
MIN=60
for it in range(2):
    bad=np.zeros(L.shape,bool)
    for k in range(len(cols)):
        lab,n=nd.label(L==k)
        sz=np.bincount(lab.ravel()); sm=sz<MIN; sm[0]=False; bad|=sm[lab]
    idx=nd.distance_transform_edt(bad,return_distances=False,return_indices=True); L=L[tuple(idx)]
# 다수결로 외곽 톱니 제거
votes=np.stack([nd.uniform_filter((L==k).astype(float),5) for k in range(len(cols))]); L=votes.argmax(0)
out=np.dstack([cols[L],np.where(L==0,0,255)]).astype('uint8')
Image.fromarray(out,'RGBA').save(dst); print(dst,out.shape,(L>0).mean())
