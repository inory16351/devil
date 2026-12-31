# 솔이 그린 UI 조각을 두 화면(은신처, 대화)의 CSS 변수로 만든다
import base64,io,os
from PIL import Image
R=os.path.dirname(os.path.abspath(__file__))+'/../이미지/화면/UI/'; W=dict(종이=460,버튼=440,버튼_위=440,버튼_막힘=440,버튼_둘째=440,마디=200,마디_핵심=200,마디_잠김=200,매듭=420,게이지=430)
def css():
    o=''
    for k,w in W.items():
        m=Image.open(R+k+'.png'); m=m.resize((w,round(m.height*w/m.width)),Image.LANCZOS); b=io.BytesIO(); m.save(b,'WEBP',quality=90); o+=f"--u{k}:url(data:image/webp;base64,{base64.b64encode(b.getvalue()).decode()});"
    return ':root{'+o+'}'
