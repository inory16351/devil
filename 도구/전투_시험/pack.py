# 부위, 적, 소품을 압축해서 시험판 HTML 하나로 묶는다
import os,io,json,base64,numpy as np
from PIL import Image
from scipy import ndimage as nd
os.chdir(os.path.dirname(os.path.abspath(__file__))); I='../../이미지/'; DN=dict(FR='앞오른쪽',FL='앞왼쪽',BR='뒤오른쪽',BL='뒤왼쪽'); PN=dict(armL='램프팔',armE='빈팔',leg1='다리1',leg2='다리2',head='머리',dress='원피스',lamp='램프',cord='끈'); part=lambda d,n:f'{I}주인공_부위/사선/{DN[d]}/{PN[n]}.png'; o={}
def add(n,i,k,st=16):
    i=i.resize((round(i.width/k),round(i.height/k)),Image.LANCZOS); b=io.BytesIO(); i.save(b,'WEBP',quality=88,exact=False); o[n]=dict(k=k,st=st,src='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode())
def cut(p):
    a=np.asarray(Image.open(p).convert('RGB')).astype(float); b=(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20); f=~b; ix=nd.distance_transform_edt(~nd.binary_erosion(f,iterations=2),return_distances=False,return_indices=True)
    return np.dstack([a[tuple(ix)],nd.gaussian_filter(nd.binary_erosion(f).astype(float),.8)*255]).astype('uint8'),f
for d in('FR','FL','BR','BL'):
    for n in('armL','armE','leg1','leg2','head','dress','lamp','cord'): add(f'{d}_{n}',Image.open(part(d,n)),2.5)
# 왼쪽 앞을 볼 때 앞팔 소매가 옷에 묻히지 않게 조금 어둡게 한다
J=json.load(open('joints.json'))['FL']['armE']; a=np.asarray(Image.open(part('FL','armE'))).astype(float); Y,X=np.mgrid[:a.shape[0],:a.shape[1]]; ax=np.array(J[2])-J[0]; t=((X-J[0][0])*ax[0]+(Y-J[0][1])*ax[1])/(ax@ax); a[...,:3]*=np.where(t<.93,.91,1)[...,None]; add('FL_armE',Image.fromarray(a.astype('uint8'),'RGBA'),2.5)
for n in('HF','HB'):
    a,f=cut(I+'악마/허기/'+dict(HF='사선_앞_원본',HB='사선_뒤_원본')[n]+'.png'); s=nd.find_objects(f.astype(int))[0]; add(n,Image.fromarray(a[s],'RGBA'),2.2,22)
a,f=cut(I+'소품/묘지_소품_원본.png'); lab,_=nd.label(nd.binary_dilation(f,iterations=5)); sz=np.bincount(lab.ravel()); sz[0]=0; L=[(nd.find_objects((lab==k).astype(int))[0],k) for k in sz.argsort()[-8:]]
L.sort(key=lambda t:(t[0][0].start>540,t[0][1].start))
for n,(s,k) in zip(('grave1','grave2','tree','column','candle','grass','thistle','fence'),L): b=a[s].copy(); b[lab[s]!=k]=0; add(n,Image.fromarray(b,'RGBA'),1.4,400)
h=open('game.html').read().replace('/*GFX*/',open('gfx.js').read()).replace('/*GAME*/',open('game.js').read()).replace('/*IMG*/{}',json.dumps(o)).replace('/*JOINT*/{}',open('joints.json').read()); open('../../전투_손맛_시험.html','w').write(h); print(len(h)//1024,'KB')
