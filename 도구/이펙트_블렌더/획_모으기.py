# 구운 장면을 한 줄에 여섯 장씩 한 장으로 모은다: python 획_모으기.py 이름 폴더 출력.webp
import sys,os,numpy as np
from PIL import Image
n,d,o=sys.argv[1:4]; L=[Image.open(f'{d}/{i:02d}.png').convert('RGB') for i in range(len(os.listdir(d)))]; s=L[0].width; W=Image.new('RGB',(s*6,-(-len(L)//6)*s))
for i,m in enumerate(L): W.paste(m,(i%6*s,i//6*s))
W.save(o,quality=88,method=6); e=[max(np.asarray(m)[[0,-1],:,1].max(),np.asarray(m)[:,[0,-1],1].max()) for m in L]; print(n,W.size,os.path.getsize(o)//1024,'KB 테두리에 닿은 장면',[i for i,v in enumerate(e) if v>60])
