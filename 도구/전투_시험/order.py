# 그리는 순서를 통그림과 가장 비슷해지도록 찾고 비교 그림을 만든다
import itertools,sys,json,numpy as np
from PIL import Image,ImageDraw
from fitE import *
def go(k):
    n,v=k.split('_'); K,kb=whole((n,v)); K=np.where(kb[...,None],GR,K); L={a:np.asarray(Image.open(D+f'E/{n}_{v}_{a}.png').resize((200,200),Image.BOX)).astype(float) for a in N[n].split()}; Ks=np.asarray(Image.fromarray(K.astype('uint8')).resize((200,200),Image.BOX)).astype(float); best=None
    for z in itertools.permutations(L):
        o=np.broadcast_to(GR,(200,200,3))
        for a in z: al=L[a][...,3:]/255; o=o*(1-al)+L[a][...,:3]*al
        e=np.minimum(np.linalg.norm(o-Ks,axis=-1),120).sum()
        if best is None or e<best[0]-1: best=(e,z)
    z=best[1]; o=Image.new('RGBA',(SZ,SZ),(0,255,0,255))
    for a in z:o.alpha_composite(Image.open(D+f'E/{n}_{v}_{a}.png'))
    Q=np.asarray(o.convert('RGB')).astype(float); fg=~kb|(np.linalg.norm(Q-GR,axis=-1)>90); bad=nd.binary_opening((np.linalg.norm(Q-K,axis=-1)>60)&fg,iterations=3)
    M={a:np.asarray(Image.open(D+f'E/{n}_{v}_{a}.png'))[...,3]>127 for a in z}; J={}; par={'panA':'wingA','panB':'wingB','earA':'head','earB':'head'}
    root='low' if n=='book' else 'body'; ys,xs=np.nonzero(M[root]); fy=max(np.nonzero(m)[0].max() for m in M.values()); J['root']=[int(xs.mean()),int(fy)]
    for a in z:
        if a==root: continue
        b=M[par.get(a,root)]; d1=nd.distance_transform_edt(~b); d2=d1[M[a]]; ov=M[a]&(d1<=max(d2.min()+6,0)); yx=np.argwhere(ov)
        if a.startswith(('leg','arm','wing','ear','pan')) and len(yx)>0:
            p=np.argwhere(M[a]); far=p[np.linalg.norm(p-np.argwhere(b).mean(0),axis=1).argmax()]; dd=np.linalg.norm(yx-far,axis=1); yx=yx[dd>=np.quantile(dd,.6)]
        elif a=='head': yx=yx[yx[:,0]>=np.quantile(yx[:,0],.6)]
        J[a]=[int(yx[:,1].mean()),int(yx[:,0].mean())]
    im=Image.fromarray(np.hstack([K,Q]).clip(0,255).astype('uint8')); d=ImageDraw.Draw(im)
    for a,(x,y) in J.items(): d.ellipse([x+SZ-9,y-9,x+SZ+9,y+9],fill=(255,0,200)); d.text((x+SZ+12,y-6),a,fill=(255,0,200),font_size=26)
    t=100*bad.sum()/fg.sum(); d.text((10,10),f'{k} {t:.1f}%',fill=(255,0,0),font_size=40); print(k,'%.1f%%'%t,z); return k,z,J,im.resize((800,400))
if __name__=='__main__':
    ks=sys.argv[1:]
    with ProcessPoolExecutor(4) as x: R=list(x.map(go,ks))
    try: q=json.load(open(D+'ejoints.json'))
    except Exception: q={}
    o=Image.new('RGB',(1600,400*((len(R)+1)//2)))
    for i,(k,z,J,im) in enumerate(R): q[k]=dict(z=z,j=J); o.paste(im,(i%2*800,i//2*400))
    json.dump(q,open(D+'ejoints.json','w')); o.save(D+'fitE.png')
