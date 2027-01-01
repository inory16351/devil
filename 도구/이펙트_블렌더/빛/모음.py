# 구운 이펙트를 한 줄에 하나씩 여덟 단계로 늘어놓는다: python 모음.py 폴더 이름... 시트의 R은 본 빛, G는 포인트 빛, B는 번짐
import sys,os
import numpy as np
from PIL import Image,ImageDraw
d=sys.argv[1]; N=[n for n in sys.argv[2:] if os.path.exists(f'{d}/{n}/35.png')]; T=(1,3,5,8,12,16,22,29); Z=170
if N:
    o=Image.new('RGB',(Z*8,Z*len(N)))
    for y,n in enumerate(N):
        for x,t in enumerate(T):
            a=(np.asarray(Image.open(f'{d}/{n}/{t:02d}.png').convert('RGB').resize((Z,Z)),float)/255)**2
            c=a[...,:1]*4*np.array([1,.25,.3])+a[...,1:2]*4*np.array([1,.8,.45])+a[...,2:]*np.array([.9,.1,.2])+np.array([.05,.06,.11]); o.paste(Image.fromarray((255*(1-np.exp(-c*1.3))).astype('uint8')),(x*Z,y*Z))
        ImageDraw.Draw(o).text((6,y*Z+5),n,fill='white')
    o.save(f'{d}/모음.jpg',quality=92); print('모음',len(N),f'{d}/모음.jpg')
