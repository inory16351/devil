# 솔이 그린 UI 시트를 조각으로 자른다. 초록 배경을 지우고 이미지/화면/UI/<이름>.png 로 저장한다
import numpy as np,scipy.ndimage as nd,os
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__)); R=H+'/../이미지/화면/'; os.makedirs(R+'UI',exist_ok=True)
a=np.asarray(Image.open(R+'UI_시트.png').convert('RGB')).astype(float); ex=a[...,1]-np.maximum(a[...,0],a[...,2]); al=np.clip(1-(ex-20)/90,0,1)
ix=nd.distance_transform_edt(al<.98,return_distances=False,return_indices=True); a=np.dstack([a[tuple(ix)],al*255]).astype('uint8')
L,n=nd.label(al>.4); O=[o for i,o in enumerate(nd.find_objects(L)) if (L[o]==i+1).sum()>2500]; O.sort(key=lambda o:(o[0].start>680,o[1].start>780 if o[0].start<=680 else 0,o[1].start if o[0].start>680 and o[1].start<800 else 9999,o[0].start))
N=['종이','버튼','버튼_위','버튼_막힘','버튼_둘째','마디','마디_핵심','마디_잠김','매듭','게이지']; assert len(O)==len(N),len(O)
for k,o in zip(N,O):
    m=Image.fromarray(a[o]); m.save(R+f'UI/{k}.png'); print(k,m.size)
