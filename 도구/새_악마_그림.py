"""새 악마 다섯(공포 5, 허영 6, 슬픔 7, 질투 8, 거짓 9)의 그림을 유니티 자리에 넣는다: python 새_악마_그림.py
형상_틀.png를 여덟 자세로 나누고, 진화_3.png로 현신 자세를 만들고, 은신처 그림과 인장을 줄여 넣은 뒤 Art/meta.json에 적는다."""
import os,json,numpy as np
from PIL import Image
from 형상_단순하게 import simple
H=os.path.dirname(os.path.abspath(__file__)); I=H+'/../이미지/'; U=H+'/../유니티/Assets/Resources/'
m=json.load(open(U+'Art/meta.json')); m['img']=[q for q in m['img'] if not(q['n'].startswith('st_') and q['n'][3] in '56789')]; m['eye']=m['eye'][:80]
def hub(n,p,size):
    im=Image.open(I+p).convert('RGBA'); im=im.crop(im.getbbox()); im.thumbnail(size,Image.LANCZOS); im.resize([max(4,round(v/4)*4) for v in im.size],Image.LANCZOS).save(f'{U}Hub/{n}.png')
for i,n in enumerate(['공포','허영','슬픔','질투','거짓'],5):
    T=Image.open(f'{I}악마/{n}/형상_틀.png')
    for p in range(8): T.crop((p%4*522,p//4*383,p%4*522+522,p//4*383+383)).save(f'{U}Art/st_{i}_{p+1}.png',optimize=True); m['img'].append(dict(n=f'st_{i}_{p+1}',k=1.15,w=522,h=383,st=48))
    a=Image.open(f'{I}악마/{n}/진화_3.png').convert('RGBA'); a=a.crop(a.getbbox()); k=min(1,620/a.height,760/a.width); a=a.resize((round(a.width*k),round(a.height*k)),Image.LANCZOS); z=Image.new('RGBA',(round(a.width*1.34),a.height)); z.paste(a,(round(z.width*.62-a.width*.5),0))
    Image.fromarray(simple(np.asarray(z),True),'RGBA').save(f'{U}Art/st_{i}_0.png',optimize=True); m['img'].append(dict(n=f"st_{i}_0",k=1.35,w=z.width,h=z.height,st=48)); m['eye']+=[9.]*16
    hub(f'demon_{i}_0',f'악마/{n}/정면.png',(640,640)); [hub(f'demon_{i}_{s}',f'악마/{n}/진화_{s}.png',(800,800)) for s in(1,2,3)]; hub(f'seal_{i}',f'화면/인장_{n}.png',(420,420))
json.dump(m,open(U+'Art/meta.json','w'),ensure_ascii=False); print(len(m['img']),len(m['eye']))
