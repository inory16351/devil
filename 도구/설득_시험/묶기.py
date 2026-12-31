import json,base64,io,re
from PIL import Image
D=json.load(open('대사.json')); I={}
# 상황.txt 를 읽어 악마마다 상황 질문을 붙인다. 선택지 = [말, 종류, 효과, 약속 이름, 거짓말 주제=주장]
SIT=json.load(open('상황_설명.json')); X={}; cur=None
for ln in [*open('상황.txt'),*open('유혹.txt')]:
    ln=ln.strip()
    if not ln or ln[0]=='#': continue
    if ln[0]=='[': cur=X.setdefault(ln[1:-1],[]); continue
    a,b=[v.strip() for v in ln.split('|',1)]
    if a[0]=='@': cur.append({'s':a[1:],'t':b,'o':[]}); continue
    v,ty=a.split(); pm=re.search(r'\{약속:(.+?)\}',b); cl=re.search(r'\{말:(.+?)\}',b); assert (ty=='약속')==bool(pm) and (not cl or ty=='기만'),ln
    cur[-1]['o'].append([re.sub(r'\s*\{.+?\}','',b),ty,int(v),pm[1] if pm else '',cl[1] if cl else '']); assert not pm or pm[1] in SIT['약속']
for d in D: d['x']=X[d['n']]; assert sorted({q['s'] for q in d['x']})==sorted(SIT['상황']) and sum(q['s']=='유혹' for q in d['x'])==3,d['n']
for d in D:
    o=[x for q in d['q'] for x in q['o']]; assert len(d['q'])>=3 and all(sorted(x[2] for x in q['o'])==[0,1,1,2] for q in d['q']+d['x'])
    im=Image.open(f"../../이미지/악마/{d['n']}/정면.png").convert('RGBA'); im=im.crop(im.getbbox()); im.thumbnail((560,560)); b=io.BytesIO(); im.save(b,'WEBP',quality=88)
    I[d['n']]='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
RU=open('../전투_시험/강화.js').read(); MI=re.search(r'const MIND=.*?;\n',RU)[0]
h=open('틀.html').read().replace('/*MIND*/',MI).replace('/*DATA*/',json.dumps(D,ensure_ascii=False)).replace('/*SIT*/',json.dumps(SIT,ensure_ascii=False)).replace('/*IMG*/',json.dumps(I,ensure_ascii=False))
import sys; sys.path.insert(0,'..'); from UI_넣기 import css; h=h.replace('/*UICSS*/',css())
open('../../악마_설득_시험.html','w').write(h); print(len(h)//1024,'KB')
