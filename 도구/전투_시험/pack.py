# 부위, 적, 사역마, 소품을 압축해서 시험판 HTML 하나로 묶는다
import os,io,json,base64,numpy as np
from PIL import Image,ImageDraw,ImageFont
from scipy import ndimage as nd
os.chdir(os.path.dirname(os.path.abspath(__file__))); I='../../이미지/'; o={}
DN=dict(FR='앞오른쪽',FL='앞왼쪽',BR='뒤오른쪽',BL='뒤왼쪽'); HN=dict(armL='램프팔',armE='빈팔',leg1='다리1',leg2='다리2',head='머리',dress='원피스',lamp='램프',cord='끈'); hero=lambda d,n:f'{I}주인공_부위/사선/{DN[d]}/{HN[n]}.png'
NM={'sheep': '졸음 양', 'owl': '자장가 부엉이', 'judge': '망치 판사', 'crow': '저울 까마귀', 'tailor': '가위 마네킹', 'spider': '바늘 거미', 'ink': '먹물 서기', 'book': '무는 책'}
PN={'body': '몸', 'head': '머리', 'leg1': '다리1', 'leg2': '다리2', 'leg3': '다리3', 'leg4': '다리4', 'wingA': '날개1', 'wingB': '날개2', 'armA': '팔1', 'armB': '팔2', 'panA': '접시1', 'panB': '접시2', 'up': '위표지', 'low': '아래표지', 'tongue': '혀', 'earA': '귀1', 'earB': '귀2'}
def part(k,n): e,s=k.split('_'); s=dict(F='앞',B='뒤')[s]; return I+(f'악마/허기/사역마/{s}/' if e=='rab' else f'적/{NM[e]}/{s}/')+PN[n]+'.png'
def add(n,i,k,st=16):
    i=i.resize((round(i.width/k),round(i.height/k)),Image.LANCZOS); b=io.BytesIO(); i.save(b,'WEBP',quality=86,exact=False); o[n]=dict(k=k,st=st,src='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode())
def cut(p):
    a=np.asarray(Image.open(p).convert('RGB')).astype(float); b=(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20); f=~b; ix=nd.distance_transform_edt(~nd.binary_erosion(f,iterations=2),return_distances=False,return_indices=True)
    return np.dstack([a[tuple(ix)],nd.gaussian_filter(nd.binary_erosion(f).astype(float),.8)*255]).astype('uint8'),f
for d in('FR','FL','BR','BL'):
    for n in('armL','armE','leg1','leg2','head','dress','lamp','cord'): add(f'{d}_{n}',Image.open(hero(d,n)),2.5)
# 왼쪽 앞을 볼 때 앞팔 소매가 옷에 묻히지 않게 조금 어둡게 한다
J=json.load(open('joints.json'))['FL']['armE']; a=np.asarray(Image.open(hero('FL','armE'))).astype(float); Y,X=np.mgrid[:a.shape[0],:a.shape[1]]; ax=np.array(J[2])-J[0]; t=((X-J[0][0])*ax[0]+(Y-J[0][1])*ax[1])/(ax@ax); a[...,:3]*=np.where(t<.93,.91,1)[...,None]; add('FL_armE',Image.fromarray(a.astype('uint8'),'RGBA'),2.5)
# 적과 사역마
E=json.load(open('ejoints.json')); FIX={'book_F':dict(up=[770,430],tongue=[430,512]),'book_B':dict(up=[840,330],tongue=[255,325])}
for k,q in E.items():
    q['j'].update(FIX.get(k,{})); L={n:np.asarray(Image.open(part(k,n))).copy() for n in q['z']}
    if k=='book_F':  # 입 안쪽에 생기는 틈을 어두운색으로 메운다
        full=max(L.values(),key=lambda m:0) if 0 else np.maximum.reduce([m[...,3] for m in L.values()]); hole=nd.binary_closing(np.pad(full>127,60),iterations=45)[60:-60,60:-60]&(full<200); hole[:, :150]=0; m=L['low']; h=nd.binary_dilation(hole,iterations=2)&(m[...,3]<128); m[h]=(36,28,28,255)
    for n,m in L.items(): add(f'{k}_{n}',Image.fromarray(m,'RGBA'),2.4,20)
# 악마의 진짜 모습(G)과 그림자에서 솟는 팔(A). 3칸 2줄 시트를 칸마다 나눈다
def beast(p,c):
    a,f=cut(p); a[...,1]=np.minimum(a[...,1],np.maximum(a[...,0],a[...,2])); r,g,b=a[...,0],a[...,1],a[...,2]; k=(r<120)&(r-b<60)&(g>30); l=(r+g+b)/3; a[k,0]=l[k]*.80; a[k,1]=l[k]*.76; a[k,2]=l[k]*.98  # 누더기는 차가운 먹색
    H,W=f.shape; lab,n=nd.label(nd.binary_dilation(f,iterations=9)); G=[np.zeros_like(f) for _ in range(6)]
    for i in range(1,n+1):
        m=(lab==i)&f
        if m.sum()<60: continue
        y,x=np.argwhere(m).mean(0); G[min(2,int(x/W*3))+3*int(y>H/2)]|=m
    for i,m in enumerate(G):
        x0,y0=(i%3)*W//3-40,(i//3)*H//2-40; w,h=W//3+80,H//2+80; b=np.dstack([a[...,:3],np.where(m,a[...,3],0)]); im=Image.new('RGBA',(w,h)); im.paste(Image.fromarray(b.astype('uint8'),'RGBA').crop((x0,y0,x0+w,y0+h))); add(f'{c}{i}',im,1.25,22)
beast(I+'악마/허기/진짜_모습_스프라이트.png','G'); beast(I+'악마/허기/그림자_팔_스프라이트.png','A')
# 날아가는 것
def shape(n,w,h,L,k=2):
    i=Image.new('RGBA',(w*4,h*4),(0,0,0,0)); d=ImageDraw.Draw(i)
    for c,p in L: d.polygon([(x*4,y*4) for x,y in p],fill=c)
    add(n,i.resize((w,h),Image.LANCZOS),1,400)
shape('feather',120,44,[((238,232,226,255),[(4,24),(24,8),(60,3),(92,8),(78,14),(104,18),(118,23),(100,29),(84,28),(90,36),(56,41),(24,38)]),((150,158,180,255),[(2,23),(100,22),(100,25),(2,26)])])
shape('needle',130,20,[((170,166,168,255),[(2,10),(34,5),(112,3),(126,10),(112,17),(34,15)]),((60,50,54,255),[(100,8),(116,8),(116,12),(100,12)])])
shape('wool',64,56,[((226,222,214,255),[(10,30),(6,18),(18,6),(32,10),(44,4),(58,16),(56,32),(60,44),(44,52),(30,48),(16,52)]),((176,170,176,255),[(16,52),(30,48),(44,52),(60,44),(50,42),(30,42),(12,38)])])
shape('chip',52,20,[((112,78,56,255),[(2,10),(16,3),(46,6),(50,12),(30,17),(10,15)]),((62,42,34,255),[(10,15),(30,17),(50,12),(28,13)])])
shape('scrap',60,52,[((120,58,70,255),[(6,8),(40,2),(56,20),(48,46),(28,38),(8,48),(14,28)]),((76,36,48,255),[(48,46),(28,38),(8,48),(12,36),(30,30),(52,36)])])
shape('blob',90,90,[((26,20,24,255),[(45,4),(66,10),(84,30),(80,54),(86,72),(62,84),(40,80),(16,84),(8,58),(4,34),(22,12)]),((92,78,84,255),[(28,24),(42,16),(40,28),(30,36)])])
# 블렌더에서 구운 이펙트. 불 온도, 연기, 불투명도를 위에서 아래로 쌓은 흑백 그림으로 저장한다
for n in('jet','burst','ring','debris','plume','wake'):
    o['bk_'+n]=dict(k=1,st=9999,src='data:image/webp;base64,'+base64.b64encode(open(f'{I}이펙트_연속그림/{n}.webp','rb').read()).decode())
# 블렌더에서 구운 획. 이름은 악마.js 의 FXS 와 같다
# 사그라지는 구간은 남은 넓이가 고르게 줄도록 장면 순서를 다시 매긴다. b=절정이 끝나는 장면, m=그 뒤 17지점의 장면
import glob
FW={}
def fade(f,b=0):
    a=np.asarray(Image.open(f).convert('RGB'))[...,1].astype(float); c=a.shape[1]//6; n=a.shape[0]//c*6; v=np.array([a[k//6*c:(k//6+1)*c,k%6*c:(k%6+1)*c].sum() for k in range(n)]); v/=v.max()
    b=b or int(np.argwhere(v>.9).max()); w=np.maximum.accumulate(v[b:][::-1])[::-1]; w=w-np.arange(len(w))*1e-6; e=int(np.argmax(w<.004)) or len(w)-1; w=w[:e+1]
    return dict(n=n,b=b,m=[round(float(b+np.interp(-w[0]*(1-u/16)**1.6,-w,np.arange(e+1))),2) for u in range(17)])
for f in sorted(glob.glob(I+'이펙트_연속그림/획_*.webp')): FW[os.path.basename(f)[2:-5]]=fade(f,16 if '_nail' in f else 0); o['fw_'+os.path.basename(f)[2:-5]]=dict(k=1,st=9999,src='data:image/webp;base64,'+base64.b64encode(open(f,'rb').read()).decode())
# 외로움이 보내는 인형. 1 엿보기 2 달리기 3 뛰어오르기 4 매달리기
a,f=cut(I+'악마/외로움/인형.png')
for q in range(4):
    w=f.shape[1]//4; s=nd.find_objects(f[:,q*w:(q+1)*w].astype(int))[0]; add(f'doll_{q+1}',Image.fromarray(a[:,q*w:(q+1)*w][s],'RGBA'),2.2,400)
# 텍스처를 쓰지 않는 빛에 물리는 빈 그림
i=Image.new('RGBA',(4,4),(255,255,255,0)); b=io.BytesIO(); i.save(b,'PNG'); o['words']=dict(k=1,st=999,src='data:image/png;base64,'+base64.b64encode(b.getvalue()).decode())
a,f=cut(I+'소품/묘지_소품_원본.png'); lab,_=nd.label(nd.binary_dilation(f,iterations=5)); sz=np.bincount(lab.ravel()); sz[0]=0; L=[(nd.find_objects((lab==k).astype(int))[0],k) for k in sz.argsort()[-8:]]
L.sort(key=lambda t:(t[0][0].start>540,t[0][1].start))
for n,(s,k) in zip(('grave1','grave2','tree','column','candle','grass','thistle','fence'),L): b=a[s].copy(); b[lab[s]!=k]=0; add(n,Image.fromarray(b,'RGBA'),1.4,400)
# 지역마다 다른 소품. 1은 문, 2~6은 가장자리에 놓는 것
for i,rn in enumerate(['안식','심판','수명','기록']):
    for q in '123456':
        f=f'{I}배경/소품/{rn}_{q}.png'
        if os.path.exists(f): add(f'r{i}_{q}',Image.open(f),1.35,400)
add('altar',Image.open(I+'화면/맵_제단.png'),1.35,400)
R=lambda p:open(p).read()
def calm(m):   # 노란 부위가 형광처럼 뜨지 않게 채도와 밝기를 누른다
    a=np.asarray(m).astype(float); r,g,b=a[...,0],a[...,1],a[...,2]; y=np.clip((np.minimum(r,g)-b)/90,0,1)[...,None]*(np.abs(r-g)<70)[...,None]; l=(r*.3+g*.59+b*.11)[...,None]; a[...,:3]=a[...,:3]*(1-y)+(l+(a[...,:3]-l)*.55)*np.array([1.02,.95,.92])*.88*y; return Image.fromarray(a.clip(0,255).astype('uint8'),'RGBA')
# 악마 동작 시트: 여덟 장을 같은 크기의 틀에 발밑을 맞춰 자른다. 왼쪽에는 뒤로 번질 자리를 비워 둔다
# 1 솟음 2 일어섬 3 웅크림 4 뻗음 5 닿음 6 지나감 7 돌아봄 8 흩어짐. EYE는 틀 안에서 눈이 있는 자리(비율), 9는 감은 눈
SEE=dict(허기=[(154,203),(328,148),(520,110),(732,99),(158,339),(340,355),(520,367),0],탐욕=[(115,203),(307,125),(519,88),(727,122),(122,347),(317,347),(504,350),0],게으름=[0]*8,원한=[(110,187),(305,140),(492,112),(693,128),(106,340),(303,345),(497,347),(682,407)],외로움=[(110,210),(302,122),(500,102),(707,143),(112,370),(342,368),(500,335),(687,452)])
CW,CH,CL,EYE=600,440,140,[]
for n in SEE:
    m=Image.open(f'{I}악마/{n}/동작_시트.png').convert('RGB'); a=np.asarray(m).astype(float); ex=a[...,1]-np.maximum(a[...,0],a[...,2]); al=np.clip(1-(ex-20)/90,0,1); ix=nd.distance_transform_edt(al<.98,return_distances=False,return_indices=True); a=np.dstack([a[tuple(ix)],al*255]); H,W=al.shape; w,h=W//4,H//2
    lab,c=nd.label(nd.binary_dilation(al>.4,iterations=2)); at=nd.center_of_mass(al>.4,lab,range(1,c+1)); ey=[]
    for r in range(2):
        own=[np.isin(lab,[k+1 for k,(y,x) in enumerate(at) if int(y//h)==r and int(x//w)==q]) for q in range(4)]; foot=max(np.argwhere(o.any(1)).max() for o in own)
        for q in range(4):
            t=np.zeros((CH,CW,4)); t[...,:3]=(12,9,16); y0=foot+9-CH; x0=q*w+w//2-CL-(CW-CL)//2; Y,X=np.nonzero(own[q]); y,x=Y-y0,X-x0; k=(y>=0)&(y<CH)&(x>=0)&(x<CW); t[y[k],x[k]]=a[Y[k],X[k]]; assert k.mean()>.999,(n,r,q,k.mean())
            add(f'st_{list(SEE).index(n)}_{r*4+q+1}',calm(Image.fromarray(t.astype('uint8'),'RGBA')),1.15,48); e=SEE[n][r*4+q]; ey.append([round((e[0]*2-x0)/CW,3),round((e[1]*2-y0)/CH,3)] if e else [9,9])
    EYE.append(ey)
# 현신 때 온몸을 드러내는 그림과 회피 전신 그림
for n in SEE:
    f=f'{I}악마/{n}/진화_3.png'
    if os.path.exists(f): m=calm(Image.open(f)); w=round(m.width*1.32); b=Image.new('RGBA',(w,m.height+24),(12,9,16,0)); b.paste(m,(w-m.width-12,24)); add(f'st_{["허기","탐욕","게으름","원한","외로움"].index(n)}_0',b,1.35,48)
for d in DN:
    for q in '12345':
        f=f'{I}주인공_부위/회피/{DN[d]}_{q}.png'
        if os.path.exists(f): add(f'ds_{d}_{q}',Image.open(f),1.8)
# 배경 그림: 이미지/배경/<지역>_<가운데|가까운>.png. 먼 겹은 가운데 겹을 작게 줄여 한 색으로 누른다. 거리만큼 하늘색을 섞고 아래는 안개에 잠근다
SKY=dict(안식=(.25,.31,.47),심판=(.32,.25,.13),수명=(.29,.10,.10),기록=(.27,.23,.16)); BG={}
def band(f,far,z,mixv,fog,blur,seed):
    m=Image.open(f).convert('RGBA'); c=Image.new('RGBA',(2048,512)); w=round(900*z); m=m.resize((w,round(m.height*w/m.width)),Image.LANCZOS); n=round(2048/(w*1.12)); st=2048/n
    for i in range(n):
        q=m.transpose(Image.FLIP_LEFT_RIGHT) if (i+seed)%2 else m; x=round(i*st+(st-w)/2+((i*37+seed*19)%41-20)); y=512-m.height+(i*53+seed*29)%26
        for o in(-2048,0,2048): c.alpha_composite(q,(max(0,x+o),max(0,y)),(max(0,-x-o),max(0,-y))) if -w<x+o<2048 else None
    a=np.asarray(c).astype(float); far=np.array(far)*255; lu=a[...,:3]@[.3,.59,.11]; a[...,:3]=lu[...,None]+(a[...,:3]-lu[...,None])*.45; a[...,:3]=a[...,:3]*(1-mixv)*.85+far*mixv*.62
    a[-18:,:,3]=np.maximum(a[-18:,:,3],255*np.linspace(0,1,18)[:,None]); g=np.clip((np.arange(512)-262)/250,0,1)[:,None,None]; a[...,:3]=a[...,:3]*(1-g*.9)+far*fog*g*.9
    if blur: a[...,:3]*=a[...,3:]/255; a=np.dstack([nd.gaussian_filter(a[...,k],blur,mode=('nearest','wrap')) for k in range(4)]); a[...,:3]/=np.maximum(a[...,3:],1)/255
    return Image.fromarray(a.clip(0,255).astype('uint8'),'RGBA')
for i,rn in enumerate(SKY):
    A,B=f'{I}배경/{rn}_가운데.png',f'{I}배경/{rn}_가까운.png'
    for j,(f,z,mv,fog,bl) in enumerate([(A,.52,.72,.82,2.2),(A,.95,.42,.59,.9),(B,.80,.16,.35,0)]):
        if os.path.exists(f): b=io.BytesIO(); band(f,SKY[rn],z,mv,fog,bl,j).save(b,'WEBP',quality=82); BG[f'{i}_{j}']='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
h=R('game.html').replace('/*GFX*/',R('gfx.js')+R('방.js').split('if(typeof module')[0]+R('layers.js').replace('/*BGI*/{}',json.dumps(BG))+R('fluid.js')).replace('/*GAME*/',R('강화.js').split('if(typeof module')[0]+R('game.js').replace('/*DEMON*/',R('악마.js'))).replace('/*IMG*/{}',json.dumps(o)).replace('/*FW*/{}',json.dumps(FW)).replace('/*EYE*/[]',json.dumps(EYE)).replace('/*JOINT*/{}',R('joints.json')).replace('/*EJ*/{}',json.dumps(E)); open('../../전투_손맛_시험.html','w').write(h); print(len(h)//1024,'KB')
