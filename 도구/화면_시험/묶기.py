"""이미지/화면/<이름>.png 가 있으면 넣고, 없으면 빈자리로 둔다."""
import scipy.ndimage as nd,numpy as np,json,base64,io,os,re
from PIL import Image
R='../../이미지/'
def uri(p,m,cut=True,key=False,box=None):
    im=Image.open(p); im=im.crop(box) if box else im; im=im.convert('RGBA') if im.mode in('RGBA','LA','P') else im.convert('RGB')
    if key:   # 초록 배경을 지우고 가장자리에 번진 초록을 뺀다
        a=np.asarray(im.convert('RGB')).astype(float); ex=a[...,1]-np.maximum(a[...,0],a[...,2]); al=np.clip(1-(ex-30)/110,0,1)
        a[...,1]=np.minimum(a[...,1],np.maximum(a[...,0],a[...,2])+4); im=Image.fromarray(np.dstack([a,al*255]).astype('uint8'),'RGBA')
    if cut and im.mode=='RGBA': im=im.crop(im.getbbox())
    im.thumbnail(m); b=io.BytesIO(); im.save(b,'WEBP',quality=84); return 'data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
SL=json.load(open('그림_목록.json')); I={k:uri(R+f'악마/{k}/정면.png',(520,520)) for k in ['허기','탐욕','게으름','원한','외로움']}
for k in list(I):   # 진화 그림: 이미지/악마/<이름>/진화_1~3.png
    for s in '123':
        p=R+f'악마/{k}/진화_{s}.png'
        if os.path.exists(p): I[f'진화_{k}_{s}']=uri(p,(560,560))
I['주인공']=uri(R+'주인공_부위/사선_원본/앞왼쪽_통그림.png',(700,700),key=True)
P={k:uri(R+f'화면/{k}.png',tuple(map(int,v[0].split('x'))),False) for k,v in SL.items() if os.path.exists(R+f'화면/{k}.png')}
j=lambda x:json.dumps(x,ensure_ascii=False).replace('</','<\\/')
for d in ['앞오른쪽','뒤오른쪽','뒤왼쪽','앞왼쪽']: I[d]=uri(R+f'주인공_부위/사선_원본/{d}_통그림.png',(260,260),key=True)
L,_=nd.label(nd.binary_dilation((lambda a:a[...,1]-np.maximum(a[...,0],a[...,2])<80)(np.asarray(Image.open(R+'소품/묘지_소품_원본.png').convert('RGB')).astype(int)),iterations=6))
O=sorted((o for o in nd.find_objects(L) if (o[0].stop-o[0].start)*(o[1].stop-o[1].start)>9000),key=lambda o:(o[0].stop>560,o[1].start)); assert len(O)==8,len(O)
for n,o in zip(['비석','비석2','나무','기둥','초','풀','꽃','울'],O): I[n]=uri(R+'소품/묘지_소품_원본.png',(300,300),key=True,box=(o[1].start,o[0].start,o[1].stop,o[0].stop))
h=open('틀.html').read()
# 뼈대: 전투 시험판의 관절과 변형 코드를 가져온다
Z='../전투_시험/'
gj=open(Z+'game.js').read(); cutg=lambda a,b:gj[gj.index(a):gj.index(b,gj.index(a))]
shared=cutg('const rot=','const E3=')+cutg('const DIR=','let shade=')+cutg('const put=','function keys(')+cutg('const PAR=','function foe(')
JT=json.load(open(Z+'joints.json')); EJ={k:v for k,v in json.load(open(Z+'ejoints.json')).items() if k[:4]=='rab_'}; PT={}
def part(n,p,k):
    im=Image.open(p).convert('RGBA'); w,h=im.size; im=im.resize((round(w/k),round(h/k)),Image.LANCZOS); b=io.BytesIO(); im.save(b,'WEBP',quality=84); PT[n]=['data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode(),w,h]
for d,f in dict(FR='앞오른쪽',FL='앞왼쪽',BR='뒤오른쪽',BL='뒤왼쪽').items():
    for n,q in dict(armL='램프팔',armE='빈팔',leg1='다리1',leg2='다리2',head='머리',dress='원피스',lamp='램프',cord='끈').items(): part(f'{d}_{n}',R+f'주인공_부위/사선/{f}/{q}.png',4)
for s,f in dict(F='앞',B='뒤').items():
    for n,q in dict(body='몸',head='머리',armA='팔1',armB='팔2',earA='귀1',earB='귀2').items(): part(f'rab_{s}_{n}',R+f'악마/허기/사역마/{f}/{q}.png',3)
rg=open('뼈대.js').read().replace('/*PART*/{}',json.dumps(PT)).replace('/*JOINT*/{}',json.dumps(JT)).replace('/*EJ*/{}',json.dumps(EJ)).replace('/*SHARED*/',shared)
import sys; sys.path.insert(0,'..'); from UI_넣기 import css; h=h.replace('/*UICSS*/',css())
h=h.replace('/*RULES*/',open(Z+'강화.js').read().split('if(typeof module')[0])
h=h.replace('/*MIND*/',open('정신력.js').read())
h=h.replace('/*PMT*/',json.dumps(json.load(open('../설득_시험/상황_설명.json'))['약속'],ensure_ascii=False))
h=h.replace('/*MAP*/',rg+open('맵.js').read()+open('구속구.js').read().replace('/*SAY*/{}',json.dumps(json.load(open('악마_말.json')),ensure_ascii=False)))
for k,v in [('IMG',I),('PIC',P),('SLOT',SL),('TALK',open('../../악마_설득_시험.html').read()),('FIGHT',open('../../전투_손맛_시험.html').read())]: h=h.replace(f'/*{k}*/',j(v),1)
open('../../게임_화면_시험.html','w').write(h); print(len(h)//1024,'KB','그림',len(P),'/',len(SL))
