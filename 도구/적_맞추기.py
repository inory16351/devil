"""새로 더한 적의 부위 시트를 통그림에 맞추고 유니티 그림과 관절(Resources/Foe)을 만든다.
python 적_맞추기.py [이름...]   이미지/적/<한글 이름>/<앞|뒤>/ 안의 통그림.png와 부위_원본.png를 읽는다. numpy, scipy, pillow가 필요하다.
관절은 부위가 몸통과 겹치는 자리에서 스스로 찾고, 어긋나면 FIX와 JOINT에 직접 적는다. 맞춘 결과는 같은 폴더의 맞춤.png에서 통그림과 나란히 확인한다."""
import os,sys,json,importlib.util,numpy as np
from PIL import Image,ImageDraw
from concurrent.futures import ProcessPoolExecutor
H=os.path.dirname(os.path.abspath(__file__)); I=H+'/../이미지/적/'; U=H+'/../유니티/Assets/Resources/Foe/'
q=importlib.util.spec_from_file_location('fe',H+'/전투_시험/fit_enemy.py'); fe=importlib.util.module_from_spec(q); q.loader.exec_module(fe); nd=fe.nd
A4='body head armA armB'; L6=A4+' leg1 leg2'
# 이름: (한글 이름, 시트에서 왼쪽부터 나오는 부위, 그리는 순서)
E=dict(cradle=('흔들 요람',A4,'body armB armA head'),quilt=('이불 유령',A4,'armB armA body head'),pillow=('베개 아이',L6,'leg2 leg1 armB body head armA'),
  guillo=('걷는 단두대','body head armA leg1 leg2','leg2 leg1 head body armA'),jury=('배심원 토템','body head1 head2 head3','body head1 head2 head3'),hound=('족쇄 사냥개','body head leg1 leg2 leg3 leg4','leg3 leg4 leg1 leg2 body head'),
  dancer=('실패 무희',A4,'armB body armA head'),thimble=('골무 기사',L6,'leg2 leg1 armB body head armA'),hour=('모래시계 노파',L6,'leg2 leg1 armB body head armA'),
  eraser=('지우개 골렘',L6,'leg2 leg1 armB body head armA'),type=('활자 병정',L6,'leg2 leg1 armB body head armA'),stamp=('도장 집사',A4,'armB body head armA'))
SEQ={}   # 시트의 순서가 다를 때: (이름, 앞뒤): '왼쪽부터 나오는 부위'
ORDER={('hound','F'):'leg1 leg3 body leg2 leg4 head',('hound','B'):'leg2 leg4 body leg1 leg3 head',('eraser','F'):'leg2 leg1 armA body head armB',('stamp','F'):'armB armA body head',('stamp','B'):'armB armA body head'} # 앞뒤에 따라 그리는 순서가 다를 때
FIX={('cradle','F','armB'):(657,490,215,227),('cradle','B','armB'):(365,487,240,225),
  ('hound','F','body'):(609,420,680,650),
  ('hound','F','head'):(250,341,398,406),
  ('hound','F','leg1'):(233,670,267,495),
  ('hound','F','leg2'):(471,686,218,525),
  ('hound','F','leg3'):(656,608,206,488),
  ('hound','F','leg4'):(851,612,180,552),
  ('hound','B','body'):(532,372,730,440),
  ('hound','B','head'):(277,200,395,308),
  ('hound','B','leg1'):(262,642,226,469),
  ('hound','B','leg2'):(419,608,150,394),
  ('hound','B','leg3'):(609,701,191,535),
  ('hound','B','leg4'):(792,665,205,490)}   # 통그림과 비율이 달라 직접 정한 자리: (이름, 앞뒤, 부위): (가운데 x, y, 너비, 높이)
JOINT={('hound','F','root'):(520,930),('hound','B','root'):(523,950),('eraser','F','root'):(430,915),('eraser','B','root'):(500,920),('thimble','F','root'):(500,975),('thimble','B','root'):(475,965),('hour','F','root'):(480,965),('hour','B','root'):(460,965),('pillow','F','root'):(320,930),('pillow','B','root'):(565,925),('cradle','F','armB'):(595,423),('cradle','B','armB'):(436,423)} # 직접 정한 관절: (이름, 앞뒤, 부위): (x, y)
KO=dict(F='앞',B='뒤'); T=os.environ.get('TMP','/tmp')+'/적맞춤/'; fe.D=T; os.makedirs(T+'E',exist_ok=True); W={}
def whole(k):
    if k not in W: a,_=fe.key(f'{I}{E[k[0]][0]}/{KO[k[1]]}/통그림.png'); a=np.asarray(Image.fromarray(a.astype('uint8')).resize((1000,1000),Image.LANCZOS)).astype(float); W[k]=a,(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20)
    return W[k]
fe.whole=whole
def parts(n,v,c):
    a,b=fe.key(f'{I}{E[n][0]}/{KO[v]}/부위_원본.png'); lab,_=nd.label(nd.binary_dilation(~b,iterations=3)); sz=np.bincount(lab.ravel(),weights=(~b).ravel()); sz[0]=0; o=[]
    for k in sz.argsort()[::-1][:c]: m=(lab==k)&~b; s=nd.find_objects(m.astype(int))[0]; o.append(((s[1].start+s[1].stop)/2,a[s],m[s]))
    return sorted(o,key=lambda x:x[0])
def run(G):   # 한 몸을 몸통, 머리, 팔다리 차례로 맞춘다. 팔다리를 찾을 때는 이미 맞춘 부위가 덮은 자리를 지워 두어 같은 색의 엉뚱한 곳에 붙지 않게 한다
    G=sorted(G,key=lambda j:(j[2]!='body',not j[2].startswith('head'),j[2].startswith('leg'),-j[4].sum())); R=[]; b0=None
    for j in G:
        k=j[:2]
        if j[:3] not in FIX:
            if j[2]!='body' and not j[2].startswith('head'):
                a,b=whole(k); O=W.setdefault(k+('원래',),a.copy()); a=O.copy()
                for p in [x[2] for x in G[:G.index(j)]]: c=np.asarray(Image.open(f'{T}E/{k[0]}_{k[1]}_{p}.png')).astype(float); a[nd.binary_erosion((c[...,3]>200)&(np.abs(c[...,:3]-O[...,:3]).max(2)<48),iterations=3)]=(255,0,255)
                W[k]=a,b
            r=fe.fit((*j[:5],b0)); R.append(r); b0=r[4][0] if j[2]=='body' else b0
    return R
def joint(n,v,p,al):
    if (n,v,p) in JOINT: return JOINT[n,v,p]
    a=al[p]>120; b=al['body']>120; y,x=np.nonzero(a); by,bx=np.nonzero(b); top,bot=by.min(),by.max(); cx=bx.mean()
    if p.startswith('head'): o=a&nd.binary_dilation(b,iterations=6); yy,xx=np.nonzero(o if o.sum()>50 else a); return float(xx.mean()),float(np.percentile(yy,60))
    if p.startswith('leg'): t=y<y.min()+.22*(y.max()-y.min()); return float(x[t].mean()),float(y[t].mean())
    d=np.hypot(x-cx,(y-(top+.3*(bot-top)))*1.3)+.35*(y-y.min()); k=d.argmin(); t=np.hypot(x-x[k],y-y[k])<46; return float(x[t].mean()),float(y[t].mean())
if __name__=='__main__':
    os.makedirs(U,exist_ok=True); ok=[n for n in E if all(os.path.exists(f'{I}{E[n][0]}/{d}/부위_원본.png') for d in KO.values())]; N=[n for n in(sys.argv[1:] or ok) if n in ok]; J=[]
    for n in N:
        for v in 'FB':
            s=SEQ.get((n,v),E[n][1]).split(); o=parts(n,v,len(s)); assert len(o)==len(s),(n,v,len(o)); J+=[(n,v,p,x[1],x[2],None) for p,x in zip(s,o)]
    for n,v,p,c,m,_ in J:
        if (n,v,p) in FIX: x,y,w,h=FIX[n,v,p]; ix=nd.distance_transform_edt(~nd.binary_erosion(m,iterations=2),return_distances=False,return_indices=True); i=Image.new('RGBA',(1000,1000)); i.paste(Image.fromarray(np.dstack([c[tuple(ix)],m*255.]).astype('uint8'),'RGBA').resize((w,h),Image.LANCZOS),(x-w//2,y-h//2)); i.save(f'{T}E/{n}_{v}_{p}.png')
    with ProcessPoolExecutor(int(os.environ.get('JOBS',4))) as x:
        for R in x.map(run,[[j for j in J if j[:2]==k] for k in dict.fromkeys(j[:2] for j in J)]):
            for r in R: print(*r,flush=True)
    old={f['d']:f for f in json.load(open(U+'meta.json'))['foe']} if os.path.exists(U+'meta.json') else {}
    for n in N:
        for v in 'FB':
            z=ORDER.get((n,v),E[n][2]).split(); im={p:Image.open(f'{T}E/{n}_{v}_{p}.png') for p in z}; al={p:np.asarray(i)[...,3] for p,i in im.items()}; a,b=whole((n,v)); yy,xx=np.nonzero(~b); low=yy>yy.max()-90
            j=dict(root=JOINT.get((n,v,'root'),((xx[low].min()+xx[low].max())/2,yy.max()-12)),**{p:joint(n,v,p,al) for p in z if p!='body'})
            o=Image.new('RGBA',(1000,1000),(70,66,80,255))
            for p in z: o.alpha_composite(im[p]); im[p].resize((500,500),Image.LANCZOS).save(f'{U}{n}_{v}_{p}.png',optimize=True)
            d=ImageDraw.Draw(o)
            for p,(x,y) in j.items(): d.ellipse((x-9,y-9,x+9,y+9),fill=(255,255,0,255) if p!='root' else (0,255,255,255)); d.text((x+12,y-6),p,fill='white',font_size=26)
            w=Image.new('RGBA',(1000,1000),(70,66,80,255)); w.alpha_composite(Image.fromarray(np.dstack([a,(~b)*255.]).astype('uint8'),'RGBA')); c=Image.new('RGB',(2000,1000)); c.paste(w.convert('RGB'),(0,0)); c.paste(o.convert('RGB'),(1000,0)); c.resize((1000,500),Image.LANCZOS).save(f'{I}{E[n][0]}/{KO[v]}/맞춤.png')
            old[f'{n}_{v}']=dict(d=f'{n}_{v}',z=z,j=[dict(n=k,p=[round(float(a),1) for a in p]) for k,p in j.items()])
    json.dump(dict(foe=list(old.values())),open(U+'meta.json','w'),ensure_ascii=False)
