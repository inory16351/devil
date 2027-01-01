# 은신처와 대화 화면의 그림, 글을 유니티 프로젝트로 옮긴다. 웹 시험판(화면_시험, 설득_시험)을 먼저 묶은 뒤에 실행한다
import os,json,subprocess,numpy as np,scipy.ndimage as nd
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__)); R=H+'/../이미지/'; U=H+'/../유니티/Assets/Resources/Hub/'; os.makedirs(U,exist_ok=True); keep=set()
def key(im):   # 초록 배경을 지우고 가장자리에 번진 초록을 뺀다
    a=np.asarray(im.convert('RGB')).astype(float); m=np.maximum(a[...,0],a[...,2]); al=np.clip(1-(a[...,1]-m-30)/110,0,1); a[...,1]=np.minimum(a[...,1],m+4); return Image.fromarray(np.dstack([a,al*255]).astype('uint8'),'RGBA')
def save(n,im,size,cut=False):
    if cut: im=im.crop(im.getbbox())
    im=im.convert('RGBA' if im.mode in('RGBA','LA','P') else 'RGB'); im.thumbnail(size,Image.LANCZOS); im=im.resize([max(4,round(v/4)*4) for v in im.size],Image.LANCZOS)   # 압축하려면 가로세로가 4의 배수여야 한다
    f=n+('.png' if im.mode=='RGBA' else '.jpg'); keep.add(f); im.save(U+f,**({} if im.mode=='RGBA' else dict(quality=91)))
D=['허기','탐욕','게으름','원한','외로움','공포','허영','슬픔','질투','거짓']; G=['안식','심판','수명','기록']
for i,n in enumerate(D):
    save(f'demon_{i}_0',Image.open(R+f'악마/{n}/정면.png'),(640,640),True)
    for s in(1,2,3): save(f'demon_{i}_{s}',Image.open(R+f'악마/{n}/진화_{s}.png'),(800,800),True)
    save(f'seal_{i}',Image.open(R+f'화면/인장_{n}.png'),(420,420))
for i,n in enumerate(G): save(f'region_{i}',Image.open(R+f'화면/지역_{n}.png'),(560,840))
for k,n in dict(title='타이틀_배경',over='게임오버_배경',back='귀환_배경',altar='제단_배경',table='식탁_배경').items(): save('bg_'+k,Image.open(R+f'화면/{n}.png'),(1536,1024))
for k,n in dict(far0='배경1_허공',far1='배경2_먼폐허',far2='배경3_떠있는바위',near='앞_실루엣',ground='맵_바닥').items(): save('map_'+k,Image.open(R+f'화면/{n}.png'),(2048,2048))
for k,n in dict(altar='맵_제단',pond='맵_못',bed='맵_침대',bench='맵_작업대',table='맵_식탁',door='맵_문',post='맵_봉인기둥',plate='맵_봉인판').items(): save('map_'+k,Image.open(R+f'화면/{n}.png'),(960,960),True)
g=Image.open(R+'소품/묘지_소품_원본.png').convert('RGB'); a=np.asarray(g).astype(int); L,_=nd.label(nd.binary_dilation(a[...,1]-np.maximum(a[...,0],a[...,2])<80,iterations=6))
O=sorted((o for o in nd.find_objects(L) if (o[0].stop-o[0].start)*(o[1].stop-o[1].start)>9000),key=lambda o:(o[0].stop>560,o[1].start)); assert len(O)==8
for n,o in zip(['stone1','stone2','tree','pillar','candle','grass','flower','fence'],O):
    if n not in('flower','fence'): save('map_'+n,key(g.crop((o[1].start,o[0].start,o[1].stop,o[0].stop))),(420,420),True)
save('hero',key(Image.open(R+'주인공_부위/사선_원본/앞왼쪽_통그림.png')),(700,700),True)
for k,n in dict(paper='종이',button='버튼',button_on='버튼_위',button_off='버튼_막힘',button_alt='버튼_둘째',node='마디',node_on='마디_핵심',node_lock='마디_잠김',knot='매듭',gauge='게이지').items(): save('ui_'+k,Image.open(R+f'화면/UI/{n}.png'),(708,708))
for f in os.listdir(U):   # 이제 쓰지 않는 그림은 지운다
    if f.endswith(('.png','.jpg')) and f not in keep:
        for q in(f,f+'.meta'): os.path.exists(U+q) and os.remove(U+q)
subprocess.run(['node',H+'/유니티_글_내보내기.js'],check=True); print(len(keep),'장')
