# 게임과 같은 식으로 미리보기: python view.py 출력.png 이름=폴더 ...   윗줄 시안, 아랫줄 장면 0 1 3 8 18 29, 오른쪽은 실제 크기
import sys,os,numpy as np
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__)); hx=lambda s:np.array([int(s[i:i+2],16)/255 for i in (0,2,4)])
P={'seam':('7a30ff','c0a0ff','50ffd8'),'hug':('7a30ff','c0a0ff','50ffd8'),'strings':('7a30ff','c0a0ff','50ffd8'),'curse':('ff3a10','ffa070','40e0ff'),'maiden':('ff3a10','ffa070','40e0ff'),'hammer':('ff3a10','ffa070','40e0ff'),'lull':('ff8010','ffd080','fff0c0'),'wick':('ff8010','ffd080','fff0c0'),'hand':('ff8010','ffd080','fff0c0'),'wing':('ff9a00','ffe070','ff2a7a'),'wheel':('ff9a00','ffe070','ff2a7a'),'rain':('ff9a00','ffe070','ff2a7a'),'dash':('1f5cff','7fd0ff','9a4dff'),'bite':('ff1226','ff8a70','ffb040'),'claw':('ff9a00','ffe070','ff2a7a'),'coins':('ff9a00','ffe070','ff2a7a'),'heavy':('ff8010','ffd080','fff0c0'),'harden':('ff8010','ffd080','fff0c0'),'pool':('ff8010','ffd080','fff0c0'),'stab':('ff3a10','ffa070','40e0ff'),'spikes':('ff3a10','ffa070','40e0ff'),'nail':('ff3a10','ffa070','40e0ff'),'noose':('7a30ff','c0a0ff','50ffd8'),'ring':('ff5a1a','ffb080','ffe0b0'),'burst':('e0146a','ff90c0','ffc850'),'dust':('5a6c9a','a8b8dc','c8d4f0')}
def col(f,n):
    b,t,a=[hx(c) for c in P.get(n,('ff1230','ff90a0','ffc850'))]; E=f[...,0:1]**2*4; A=f[...,1:2]**2*4; h=f[...,2:3]**2
    c=b*E+t*E*E*.5+np.maximum(E-1,0)+a*A+np.maximum(A-1,0)+b*h*.6; bg=np.array([.15,.13,.17])*(1-np.clip(E*.6,0,.7)); c=c+bg
    return np.where(c>.72,.72+.28*(1-np.exp(-(c-.72)*1.6)),c)
if __name__=='__main__':
    rows=[]
    for s in sys.argv[2:]:
        n,d=s.split('='); o=Image.new('RGB',(7*256,512),(38,33,43)); p0=f'{H}/concept/{n}.png'
        if os.path.exists(p0):
            c=Image.open(p0).convert('RGB'); w,h=c.size
            for i in range(6): p=c.crop((i%3*w//3,i//3*h//2,(i%3+1)*w//3,(i//3+1)*h//2)); p.thumbnail((256,256)); o.paste(p,(i*256,0))
        for i,f in enumerate((0,1,3,8,18,29)):
            im=Image.fromarray((col(np.asarray(Image.open(f'{d}/{f:02d}.png').convert('RGB')).astype(float)/255,n)*255).astype('uint8')); o.paste(im.resize((256,256),3),(i*256,256))
            if f==3: o.paste(im.resize((240,240),3),(6*256+8,8)); o.paste(im.resize((90,90),3),(6*256+80,330))
        rows.append(o)
    o=Image.new('RGB',(7*256,512*len(rows)))
    for i,r in enumerate(rows): o.paste(r,(0,512*i))
    o.save(sys.argv[1])
