# 전투 시험판이 쓰는 그림과 뼈대 자료를 유니티 프로젝트로 옮긴다. 그림이 바뀌면 이 파일을 다시 실행한다
import os,io,json,base64,sys
H=os.path.dirname(os.path.abspath(__file__)); U=os.path.join(H,'../유니티/Assets/Resources/Art'); os.makedirs(U,exist_ok=True)
P=os.path.join(H,'전투_시험/pack.py'); src=open(P).read().split("h=R('game.html')")[0]; g={'__file__':P,'__name__':'pack'}; exec(compile(src,P,'exec'),g)
from PIL import Image
meta=[]; keep=set()
def save(n,uri):
    im=Image.open(io.BytesIO(base64.b64decode(uri.split(',')[1]))); im=im.convert('RGB' if n.startswith('fw_') else 'RGBA'); f=n+'.png'; keep.add(f); im.save(os.path.join(U,f),optimize=False,compress_level=7); return im.size
for n,v in g['o'].items():
    if n[:3]=='bk_' or n in('words','wool','chip','scrap') or n[:3]=='rab' or n[0] in 'A' and n[1:].isdigit() or n[0]=='G' and n!='G1' : continue
    w,h=save(n,v['src']); meta.append(dict(n=n,k=v['k'],w=w,h=h,st=min(v['st'],4096)))
for n,u in g['BG'].items(): save('bg_'+n,u)
J=json.load(open(H+'/전투_시험/joints.json')); flat=lambda q:[float(x) for p in q for x in p] if isinstance(q[0],list) else [float(x) for x in q]
hero=[dict(d=d,j=[dict(n=k,p=flat(v)) for k,v in q.items()]) for d,q in J.items()]
foe=[dict(d=d,z=q['z'],j=[dict(n=k,p=flat(v)) for k,v in q['j'].items()]) for d,q in g['E'].items() if d[:3]!='rab']
fw=[dict(n=n,f=v['n'],b=v['b'],m=v['m']) for n,v in g['FW'].items()]
json.dump(dict(img=meta,hero=hero,foe=foe,fw=fw,eye=[float(x) for d in g["EYE"] for q in d for x in q]),open(os.path.join(U,'meta.json'),'w'),ensure_ascii=False)
for f in os.listdir(U):   # 이제 쓰지 않는 그림은 지운다
    if f.endswith('.png') and f not in keep: os.remove(os.path.join(U,f)); os.path.exists(os.path.join(U,f+'.meta')) and os.remove(os.path.join(U,f+'.meta'))
print(len(keep),'장')
