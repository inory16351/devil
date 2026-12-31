# 연속 그림 24장을 6x4 한 장으로 모은다: python 모으기.py 이름 폴더 출력.webp [미리보기.png]
import sys,numpy as np
from PIL import Image,ImageFilter
n,d,o=sys.argv[1:4]; L=[Image.open(f'{d}/{i:02d}.png').convert('RGB') for i in range(24)]; s=L[0].width; W=Image.new('RGB',(s*6,s*4))
for i,m in enumerate(L): W.paste(m.filter(ImageFilter.GaussianBlur(.7)),(i%6*s,i//6*s))
a=(np.asarray(W).astype(int)+8)//17*17; e=[max(np.asarray(m)[[0,-1]].max(),np.asarray(m)[:,[0,-1]].max()) for m in L]; Image.fromarray(a.astype('uint8')).save(o,lossless=True,quality=100,method=6); print(n,W.size,'테두리에 닿은 장면',[i for i,v in enumerate(e) if v>60])
if len(sys.argv)>4:
    c=np.array([.93,.05,.13]); b=np.array([.27,.24,.26]); x=np.asarray(W)/255.; r=b*(1-x[...,1:2])+np.array([.02,.01,.025])*x[...,1:2]; r=r*(1-x[...,:1])+c*x[...,:1]; h=np.array([1.,.62,.16]); q=np.clip((x[...,2:]-.2)*6,0,1); r=r*(1-q)+h*q; q=np.clip((x[...,2:]-.7)*6,0,1); r=r*(1-q)+q; Image.fromarray((r.clip(0,1)*255).astype('uint8')).resize((s*3,s*2)).save(sys.argv[4])
