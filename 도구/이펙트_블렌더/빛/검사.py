# 구운 장면 검사: python 검사.py 폴더 이름...  36장, 가장자리와 마지막 두 장이 검은지, 갑자기 꺼지는 장면이 없는지 본다
import sys
import numpy as np
from PIL import Image
bad=0
for n in sys.argv[2:]:
    L=[]; say=[]
    for f in range(36):
        try: im=Image.open(f'{sys.argv[1]}/{n}/{f:02}.png')
        except OSError: say.append(f'{f} missing'); L.append(0); continue
        a=np.asarray(im.convert('RGB'),dtype='f')/255
        if a[[0,-1]].any() or a[:,[0,-1]].any(): say.append(f'{f} touches border')
        if f>=34 and a.any(): say.append(f'{f} not black')
        L.append(float((a**2*[4,4,1]).sum()))
    v=np.array(L); m=v.max() or 1; d=-np.diff(v[4:])/m
    if d.max()>.14: say.append(f'drops {d.max():.0%} after frame {4+int(d.argmax())}')
    if not 1<=v.argmax()<=8: say.append(f'brightest at frame {v.argmax()}')
    print(n,'OK' if not say else 'CHECK: '+'; '.join(say)); bad+=bool(say)
sys.exit(bad>0)
