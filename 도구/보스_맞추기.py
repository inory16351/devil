"""보스의 부위 시트를 통그림에 맞추고 유니티 그림과 관절(Resources/Boss)을 만든다.
python 보스_맞추기.py [보스 번호...]   numpy, scipy, pillow가 필요하다. 맞춘 결과는 이미지/보스/이름/맞춤.png에서 통그림과 나란히 확인한다."""
import os,sys,json,importlib.util,numpy as np
from PIL import Image
from concurrent.futures import ProcessPoolExecutor
H=os.path.dirname(os.path.abspath(__file__)); I=H+'/../이미지/보스/'; U=H+'/../유니티/Assets/Resources/Boss/'
q=importlib.util.spec_from_file_location('fe',H+'/전투_시험/fit_enemy.py'); fe=importlib.util.module_from_spec(q); q.loader.exec_module(fe)
# fix는 통그림과 비율이 달라 직접 정한 자리(가운데 x, y, 너비, 높이).
# 시트에서 왼쪽부터 나오는 부위, 그리는 순서, 관절(통그림을 1000으로 본 자리. root는 발밑)
B=[dict(n='안식의 유모',s='body head armB armA',z='body armB armA head',j=dict(root=(479,968),head=(404,298),armA=(540,316),armB=(380,350))),
   dict(n='심판의 저울',s='body head armB armA',z='body armB armA head',j=dict(root=(479,975),head=(450,470),armA=(514,600),armB=(284,430)),fix=dict(body=(488,722,655,548))),
   dict(n='수명의 산파',s='armB body head armA',z='armA body armB head',j=dict(root=(485,965),head=(510,310),armA=(590,384),armB=(425,394))),
   dict(n='기록의 사서',s='body head armB armA',z='armB body armA head',j=dict(root=(470,950),head=(372,330),armA=(630,290),armB=(300,470)))]
W={}
def whole(k):
    if k not in W:
        a,_=fe.key(I+B[int(k[0])]['n']+'/통그림.png'); a=np.asarray(Image.fromarray(a.astype('uint8')).resize((1000,1000),Image.LANCZOS)).astype(float); W[k]=a,(a[...,1]>a[...,0]*1.25+20)&(a[...,1]>a[...,2]*1.25+20)
    return W[k]
fe.whole=whole; T=os.environ.get('TMP','/tmp')+'/보스맞춤/'; fe.D=T; os.makedirs(T+'E',exist_ok=True)
def parts(i):
    a,b=fe.key(I+B[i]['n']+'/부위_원본.png'); nd=fe.nd; lab,_=nd.label(nd.binary_dilation(~b,iterations=3)); sz=np.bincount(lab.ravel(),weights=(~b).ravel()); sz[0]=0; o=[]
    for k in sz.argsort()[::-1][:4]: m=(lab==k)&~b; s=nd.find_objects(m.astype(int))[0]; o.append(((s[1].start+s[1].stop)/2,a[s],m[s]))
    return sorted(o,key=lambda x:x[0])
def run(z): return fe.fit(z)
if __name__=='__main__':
    R=[int(x) for x in sys.argv[1:]] or range(4); J=[(str(i),'F',n,o[1],o[2],None) for i in R for n,o in zip(B[i]['s'].split(),parts(i))]
    for i,_,n,c,m,_ in J:
        if n in B[int(i)].get('fix',{}):
            x,y,w,h=B[int(i)]['fix'][n]; ix=fe.nd.distance_transform_edt(~fe.nd.binary_erosion(m,iterations=2),return_distances=False,return_indices=True); p=Image.new('RGBA',(1000,1000)); p.paste(Image.fromarray(np.dstack([c[tuple(ix)],m*255.]).astype('uint8'),'RGBA').resize((w,h),Image.LANCZOS),(x-w//2,y-h//2)); p.save(f'{T}E/{i}_F_{n}.png')
    J=[j for j in J if j[2] not in B[int(j[0])].get('fix',{})]
    with ProcessPoolExecutor(3) as x:
        for r in x.map(run,J): print(*r,flush=True)
    for i in R:
        o=Image.new('RGBA',(1000,1000),(70,66,80,255))
        for n in B[i]['z'].split(): p=Image.open(f'{T}E/{i}_F_{n}.png'); o.alpha_composite(p); p.resize((500,500),Image.LANCZOS).save(f'{U}boss{i}_{n}.png',optimize=True)
        a,b=whole((str(i),'F')); k=np.dstack([a,(~b)*255.]).astype('uint8'); w=Image.new('RGBA',(1000,1000),(70,66,80,255)); w.alpha_composite(Image.fromarray(k,'RGBA')); c=Image.new('RGB',(2000,1000)); c.paste(w.convert('RGB'),(0,0)); c.paste(o.convert('RGB'),(1000,0)); c.resize((1000,500),Image.LANCZOS).save(I+B[i]['n']+'/맞춤.png')
    json.dump(dict(foe=[dict(d=f'boss{i}',z=b['z'].split(),j=[dict(n=k,p=list(v)) for k,v in b['j'].items()]) for i,b in enumerate(B)]),open(U+'meta.json','w'),ensure_ascii=False)
