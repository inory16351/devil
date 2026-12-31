from pathlib import Path
import sys
from PIL import Image
import numpy as np
from 미리보기 import preview

test=len(sys.argv)>1
root=Path(sys.argv[1] if test else 'out')
frames=[2,5,7,11,15,19,23,27,32] if test else [1,3,5,7,10,12,15,18,21,24,28,32]
size=160 if test else 200
sheet=Image.new('RGB',(size*len(frames),4*size))
ok=True
for row,name in enumerate(('slash','claw','bite','split')):
    paths=[root/name/f'{i:02}.png' for i in range(36)]
    for col,i in enumerate(frames):
        sheet.paste(preview(paths[i]).resize((size,size)),(col*size,row*size))
    if test: continue
    g=np.array([np.array(Image.open(p))[:,:,1] for p in paths])
    assert g.shape==(36,384,384)
    area=g.mean((1,2))/255
    peak=area.argmax()
    rel=area/area.max()*100
    loss=max(-np.diff(rel[peak:]),default=100)
    low=1+np.where(rel>=10)[0][-1]
    zero=1+np.where(rel>0)[0][-1]
    _,y,x=np.where(g)
    margin=min(x.min(),y.min(),383-x.max(),383-y.max())
    print(name, 'peak %d %.3f%% drop %.3f%% tail %d-%d final %.4f%% margin %dpx'%(peak,100*area.max(),loss,low,zero,rel[-1],margin))
    print(rel.round(1))
    ok &= peak<=7 and loss<=12 and zero-low>=6 and rel[-1]<.5 and margin>=10
sheet.save('preview.png' if test else 'final.png')
assert ok
