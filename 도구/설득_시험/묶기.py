import json,base64,io
from PIL import Image
D=json.load(open('대사.json')); I={}
for d in D:
    o=[x for q in d['q'] for x in q['o']]; assert len(d['q'])==3 and all(sorted(x[2] for x in q['o'])==[0,1,1,2] for q in d['q'])
    im=Image.open(f"../../이미지/악마/{d['n']}/정면.png").convert('RGBA'); im=im.crop(im.getbbox()); im.thumbnail((560,560)); b=io.BytesIO(); im.save(b,'WEBP',quality=88)
    I[d['n']]='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
h=open('틀.html').read().replace('/*DATA*/',json.dumps(D,ensure_ascii=False)).replace('/*IMG*/',json.dumps(I,ensure_ascii=False))
open('../../악마_설득_시험.html','w').write(h); print(len(h)//1024,'KB')
