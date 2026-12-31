# 면으로 끊어 그리는 액션 이펙트. 입체 칼날과 파편을 게임 카메라 각도에서 렌더링해 연속 그림을 만든다
# blender -b -P cel.py -- 이름 출력폴더 [크기]
# 색 채널: G=전체 모양(검은 몸통), R=색면, B=흰 심지(1)와 달아오른 색(.5). 실제 색은 게임에서 악마마다 다르게 입힌다
import bpy,sys,math,os
import numpy as np
from mathutils import noise,Vector
A=sys.argv[sys.argv.index('--')+1:]; NAME,OUT=A[0],A[1]; PX=int(A[2]) if len(A)>2 else 384; F=24
R=np.random.default_rng(dict(star=5,slash=11,dash=3,shatter=8,rise=21,ring=14)[NAME]); T=.86; DV=np.array([0,-math.cos(T),math.sin(T)])
EXT,TG=dict(star=(9.6,(0,0,.7)),slash=(8,(0,0,.4)),dash=(7.8,(2.6,0,.5)),shatter=(10,(0,0,1.1)),rise=(8,(0,0,1.6)),ring=(8,(0,0,0)))[NAME]
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
def mat(n,c):
    m=bpy.data.materials.new(n); m.use_nodes=True; t=m.node_tree; t.nodes.clear(); e=t.nodes.new('ShaderNodeEmission'); e.inputs[0].default_value=(*c,1); o=t.nodes.new('ShaderNodeOutputMaterial'); t.links.new(e.outputs[0],o.inputs[0]); return m
M=[mat('b',(0,1,0)),mat('c',(1,1,0)),mat('w',(1,1,1)),mat('h',(1,1,.5))]
c=bpy.data.cameras.new('c'); c.type='ORTHO'; c.ortho_scale=EXT; c.clip_end=200; cam=bpy.data.objects.new('c',c); sc.collection.objects.link(cam); cam.location=Vector(TG)+Vector(DV)*60; cam.rotation_euler=(math.pi/2-T,0,0); sc.camera=cam
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[1].default_value=0
sc.render.engine='CYCLES'; sc.cycles.device='CPU'; sc.cycles.samples=12; sc.cycles.use_denoising=False; sc.cycles.max_bounces=0; sc.render.threads_mode='FIXED'; sc.render.threads=1; sc.render.resolution_x=sc.render.resolution_y=PX; sc.view_settings.view_transform='Raw'; sc.render.image_settings.file_format='PNG'; sc.render.image_settings.color_mode='RGB'
V=[];Q=[];K=[]
def face(p,l): b=len(V); V.extend(p); Q.append(tuple(range(b,b+len(p)))); K.append(l)
cl=lambda x,a=0.,b=1.: max(a,min(b,x)); out=lambda t,p=3: 1-(1-cl(t))**p; inn=lambda t,p=2: cl(t)**p
def ribbon(P,wd,l,side=0.,off=None,flat=False):
    # P를 따라가는 띠. side가 1이면 진행 방향의 왼쪽으로만, -1이면 오른쪽으로만 두꺼워진다
    P=np.asarray(P,float); wd=np.asarray(wd,float); t=np.gradient(P,axis=0); up=np.array([0,0,1.]) if flat else DV; n=np.cross(up,t); n/=np.linalg.norm(n,axis=1)[:,None]+1e-9; o=DV*(5*l if off is None else off)
    a=P+n*(wd*(.5+.5*side))[:,None]+o; b=P-n*(wd*(.5-.5*side))[:,None]+o
    for i in range(len(P)-1):
        if wd[i]+wd[i+1]>.004: face([a[i],a[i+1],b[i+1],b[i]],l)
LENS=lambda u,at=.35: np.where(u<at,(u/at)**.8,((1-u)/(1-at))**1.15)
def spike(a,b,wd,l,at=.3,off=None,flat=False,bow=None):
    u=np.linspace(0,1,13); a=np.asarray(a,float); b=np.asarray(b,float); P=a+(b-a)*u[:,None]
    if bow is not None: P=P+np.asarray(bow)*(u*(1-u)*4)[:,None]
    ribbon(P,LENS(u,at)*wd,l,0,off,flat)
def flame(P0,d,L,wd,l0=0,bow=None):   # 검은 몸통, 색면, 흰 심지를 겹친 불꽃 모양 조각 하나
    P0=np.asarray(P0);d=np.asarray(d)
    if l0<1: spike(P0,P0+d*L,wd,0,.3,None,False,bow)
    spike(P0+d*L*.10,P0+d*L*.93,wd*.58,1,.28,None,False,bow)
def shard(p,rot,s,l,off=None):
    e=np.array([[0,1.5,0],[.55,0,0],[0,-.9,0],[-.45,.1,0]])*s; ca,sa,cb,sb=math.cos(rot[0]),math.sin(rot[0]),math.cos(rot[1]),math.sin(rot[1]); m=np.array([[ca,-sa*cb,sa*sb],[sa,ca*cb,-ca*sb],[0,sb,cb]]); face(list(e@m.T+np.asarray(p)+DV*(5*l if off is None else off)),l)
def fly(n,sp,up,t0,size,mid=.45,z0=.4,fl=0.,cone=None):
    # 튕겨 나가는 조각. 처음에 빠르고 금방 느려지며, 진행 방향으로 길게 늘어난다
    for i in range(n):
        a=RS[i,0]*6.283 if cone is None else cone[0]+(RS[i,0]-.5)*cone[1]; s=sp*(.35+.9*RS[i,1]); k=cl((T_-t0)/(1-t0)/(.55+.45*RS[i,2]))
        if T_<t0 or k>=1: continue
        r=.3+s*out(k,3.2); z=z0+up*RS[i,3]*k*2.2-3.2*k*k*up*.55; d=np.array([math.cos(a),math.sin(a),0]); p=d*r+[0,0,max(.04,z)]; v=s*3.2*(1-k)**2.2; L=(.10+.17*v)*(.6+RS[i,4]); wd=size*(1-k)**.7*(.5+RS[i,5]); dr=d+np.array([0,0,(up*RS[i,3]*2.2-3.5*k*up)*.10*(v+.3)/max(v,.6)]); dr/=np.linalg.norm(dr); l=1 if RS[i,6]<mid else 0
        spike(p-dr*L*.7,p+dr*L*.5,wd*(1.3 if l==0 else 1),l,.62)
        if l==0: spike(p-dr*L*.5,p+dr*L*.36,wd*.45,1,.62)
RS=R.random((200,8)); RT=R.random((200,8))
ang=lambda a,z=0.: np.array([math.cos(a),math.sin(a),z])
def star():
    t=T_
    for i in range(26):
        a=i*2.39996+RT[i,0]*.5; el=max(0,RT[i,1]*1.25-.25); d=np.array([math.cos(a)*math.cos(el),math.sin(a)*math.cos(el),math.sin(el)]); L=(1.0+2.7*RT[i,2]**1.7)*(1.25 if i%5==0 else 1); lf=.42+.5*RT[i,3]; k=t/lf
        if k>=1: continue
        r1=L*out(t/.13,2.4)*(1+.18*k); r0=L*1.12*inn((k-.10)/.9,1.5); wd=(.34+.42*RT[i,4])*(1-k)**.9
        if r1-r0<.05: continue
        c0=np.array([0,0,.55]); a_,b_=c0+d*r0,c0+d*r1; spike(a_,b_,wd*1.55,0,.22); spike(a_+(b_-a_)*.02,a_+(b_-a_)*.90,wd*.95,1,.2)
        if i%4!=3: spike(a_,a_+(b_-a_)*.74,wd*.62*(1-k)**.5,3,.18,7)
        if i%3==0: spike(a_,a_+(b_-a_)*.45,wd*.32*(1-k),2,.16)
    k=cl(t/.36)
    if k<1:      # 부딪친 순간의 네 갈래 섬광
        for a,L in((.35,3.6),(.35+math.pi,3.6),(1.95,1.9),(1.95+math.pi,1.9)):
            v=np.cross(DV,[1,0,0]); d=np.array([1,0,0])*math.cos(a)+v*math.sin(a); L2=L*out(t/.10,2)*(1-.35*k); q=np.array([0,0,.55]); spike(q-d*.25,q+d*L2,.55*(1-k)**1.3,2,.12); spike(q-d*.25,q+d*L2*1.08,.95*(1-k),3,.12,9)
    fly(60,3.9,1.5,.02,.17); crack(.05,3.0)
def crack(t0,L0):   # 바닥에 눌린 뾰족한 금
    k=cl((T_-t0)/(.95-t0))
    if T_<t0 or k>=1: return
    for i in range(15):
        a=i*6.283/15+RT[i+60,0]*.35; L=L0*(.5+.6*RT[i+60,1]); r1=.35+L*out(k/.18,3); r0=.35+L*1.02*inn((k-.35)/.65,1.4)
        if r1-r0<.06: continue
        P=[ang(a+.10*math.sin(j*2.1+i)*(j/6))*(r0+(r1-r0)*j/6)+[0,0,.01] for j in range(7)]; u=np.linspace(0,1,7); ribbon(P,(1-u)**.8*(.34*(1-k)**.5)*(.5+RT[i+60,2]),0,0,-3,True); ribbon(P[:6],(1-u[:6]*1.2)**1*.13*(1-k)*(.4+RT[i+60,2]),1,0,-2,True)
def ringw(R0,t0,wd,t1=1.,gaps=5,seed=0):
    k=cl((T_-t0)/(t1-t0))
    if T_<t0 or k>=1: return
    r=.4+R0*out(k,3.4); N=34; g=np.random.default_rng(seed+40).random((N,6))
    for i in range(N):
        a=(i+.6*g[i,0])*6.2832/N; lf=.45+.55*g[i,1]; q=k/lf
        if q>=1: continue
        ha=(.13+.16*g[i,2])*(1+.5*k); rr=r*(.94+.14*g[i,3]); W=wd*(.5+.8*g[i,4])*(1-q)**.8; th=np.linspace(-ha,ha,9); P=[ang(a+x)*(rr+(.16*(1 if i%2 else -1))*r*.4*(x/ha)*(.4+k)) for x in th]; e=LENS(np.linspace(0,1,9),.5)
        ribbon(P,e*W*.85,0,.4,-1,True); ribbon(P,e*W*.42,1,.1,0,True)
        if i%2==0: ribbon(P,e*W*.17,3,0,1,True)
        L=(.35+1.25*g[i,5]**2)*(1-q)*(.6+R0*.22); d=ang(a+.12*(g[i,0]-.5)); spike(d*rr*.93,d*(rr+L),W*.62,0,.2,-1,True); spike(d*rr*.95,d*(rr+L*.85),W*.36,1 if i%3 else 3,.2,1.5,True)
def ring(): ringw(2.9,0,.66,.92,seed=2)
def arcs(path,span,N,blades,flip=1,bk=3.0,rough=1.):
    # 칼날: 머리는 순식간에 끝까지 가고 꼬리가 뒤따라가며 사라진다
    t=T_
    for j,(ro,w0,dl) in enumerate(blades):
        h=out((t-dl)/.20,2.6); e=inn((t-dl-.10)/.52,1.7)
        if t<dl or h-e<.01: continue
        u=np.linspace(0,1,64); s=e+(h-e)*u; P=np.array([path(x,ro) for x in s]); fat=(1-.55*cl((t-dl-.12)/.5)); prof=1.25*u**.9*np.clip((1-u)/.26,0,1)**.7
        jag=np.array([1+.42*noise.noise(Vector((x*13,j*3.1,1.7+ro))) for x in s]); ribbon(P,prof*w0*bk*fat*(1+(jag-1)*rough),0,flip*(.35 if bk<3 else 1)); ribbon(P,prof*w0*.78*fat*(.30+.85*jag*jag),1,flip); ribbon(P,prof*w0*.34*fat*(.4+.6*jag),3,flip,7); ribbon(P,prof*.15*(w0/.5)**.6*(1-.7*cl((t-.3)/.4)),2,flip*.3)
    for i in range(N):   # 날에서 뜯겨 나오는 불꽃 조각
        s0=RS[i,0]; tb=.20*(1-(1-s0)**.38)+.01+.05*RS[i,6]; k=cl((t-tb)/(.30+.5*RS[i,1]))
        if t<tb or k>=1: continue
        ro=blades[i%len(blades)][0]; dr=.10+.26*k; s1=s0+dr*(.4+RS[i,2])*.45; L=(.05+.13*RS[i,3])*(1-k)**.6; sd=(RS[i,4]-.72)*(.45+1.1*out(k,2)); u=np.linspace(0,1,11); P=np.array([path(s1+(x-.5)*L*1.6,ro+sd*(1+.25*(x-.5))) for x in u]); wd=(.13+.24*RS[i,5])*(1-k)**.8; l=0 if i%3==0 else 1
        if l==0: ribbon(P,LENS(u,.6)*wd*1.8,0)
        ribbon(P,LENS(u,.6)*wd*(1 if l else .7),1)
def slash():
    def path(s,ro): a=math.radians(172)+s*math.radians(222); r=2.65+ro; return np.array([math.cos(a)*r*1.12,math.sin(a)*r*.92+.55,.55+.75*s*s])
    arcs(path,1,78,[(.25,.62,0),(-.42,.50,.025),(-1.02,.40,.05)],1)
def dash():
    def path(s,ro): return np.array([-.35+s*5.6,.55*math.sin(s*3.1416)*-1+ro*.35*(1-.3*s),.45+ro*.62])
    arcs(path,1,74,[(.0,.60,0),(.62,.22,.03),(-.5,.26,.02)],1,1.9,.5)
    for i in range(9):   # 땅을 박찬 자리
        a=math.pi+(RT[i,0]-.5)*2.4; k=cl(T_/(.35+.25*RT[i,1]))
        if k<1: d=ang(a,.25*RT[i,2]); L=(.5+1.0*RT[i,3])*out(k,3); flame(np.array([-.2,0,.15])+d*L*inn(k),d,L*(1-k)+.02,.28*(1-k))
def shatter():
    t=T_; bz=.17
    if NAME_ico[0] is None:
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1); o=bpy.context.object; me=o.data; vv=[np.array(v.co)+.16*np.array(noise.noise_vector(v.co*2.1)) for v in me.vertices]; NAME_ico[0]=[[vv[i] for i in p.vertices] for p in me.polygons]; bpy.data.objects.remove(o)
    C=np.array([0,0,1.25]); g=out(t/.10,2); r=1.45*g*(1+.05*math.sin(t*60))*(1-.10*inn(t/bz)); sw=1-.35*inn(t/bz)*0
    for i,f in enumerate(NAME_ico[0]):
        q=np.array(f); m=q.mean(0); n=m/np.linalg.norm(m); a,b=RS[i%200],RT[i%200]; gap=.98-.40*cl((t-.03)/.10)*(.35+.9*a[0])
        if t<bz: face(list(C+(m+(q-m)*gap)*r),0)
        else:
            k=cl((t-bz)/(1-bz)/(.5+.5*a[1]))
            if k>=1: continue
            v=n*np.array([1,1,.8])+[0,0,.25]; d=2.9*(.35+a[2])*out(k,3.4); th=k*7*(a[3]-.5); ca,sa=math.cos(th),math.sin(th); w=(q-m)*(.95-.55*a[0]*k)*(1-k)**.5*2.1; w=np.stack([w[:,0]*ca-w[:,2]*sa,w[:,1],w[:,0]*sa+w[:,2]*ca],1); p=C+m*1.45+v*d-[0,0,2.6*k*k]; p[2]=max(.05,p[2]); st=1+1.8*(1-k)**4; w=w+np.outer(w@n,n)*(st-1); l=0 if a[4]<.74 else 1; face(list(p+w+DV*l),l)
            if l==0 and a[5]<.5: face(list(p+w*.45+DV*2),1)
    if t<bz+.02:   # 금 사이로 새는 빛
        u=np.linspace(0,6.283,33)[:-1]; e1=np.array([1,0,0]); e2=np.cross(DV,e1); rr=r*1.0*cl((t-.03)/.08); face([C+(e1*math.cos(x)+e2*math.sin(x))*rr*.97-DV*3 for x in u],1); face([C+(e1*math.cos(x)+e2*math.sin(x))*rr*.6-DV*2.5 for x in u],3)
    v=np.cross(DV,[1,0,0])
    for a,t0,L in((.62,.05,3.7),(2.45,.10,3.4)):   # 엇갈린 두 번의 베기
        k=cl((t-t0)/.34)
        if t>t0 and k<1: d=np.array([math.cos(a),0,0])+v*math.sin(a); h=-L+2*L*out(k/.3,2); e=-L+2*L*inn((k-.35)/.65,1.6); p=C+DV*6; spike(p+d*e,p+d*h,.42*(1-k)**.7,1,.5,9); spike(p+d*e,p+d*h,.20*(1-k)**.6,2,.5,14)
    if t>bz: fly(46,4.2,1.7,bz,.16,.7,1.2); ringw(2.9,bz,.5,1,seed=4)
    k=cl((t-bz)/.2)
    if t>bz and k<1:
        for i in range(14): a=i*.4488+.2; d=np.array([math.cos(a),0,0])+v*math.sin(a); L=(1.2+2.2*RT[i,1])*out(k/.4); spike(C+d*L*.9*k,C+d*L,.36*(1-k),2 if i%2 else 1,.2)
NAME_ico=[None]
def rise():
    # 바닥의 어둠에서 솟았다가 휘어 돌아가는 검은 칼날들
    t=T_
    for i in range(17):
        a=i*2.39996; rb=.25+1.15*math.sqrt(RT[i,0]); t0=.10*RT[i,1]; k=cl((t-t0)/(.62+.3*RT[i,2]))
        if t<t0 or k>=1: continue
        H=(1.5+2.2*(1-rb/1.5)+.6*RT[i,3])*out(k/.24,3)*(1-inn((k-.45)/.55,2)); b=ang(a)*rb; ln=ang(a)*(.35+.9*k)*(1+RT[i,4]); u=np.linspace(0,1,18); sw=.28*np.sin(u*4-k*7+i)*u; P=b+np.outer(u,[0,0,H])+np.outer(u**2.2,ln)+np.outer(sw,[1,0,0]); w=(1-u)**.75*(.46+.3*RT[i,5])*(1-.5*k); sd=1 if math.cos(a)>0 else -1; o=-rb*math.sin(a)*2; ribbon(P,w,0,0,o); ribbon(P,w*.34*(u<.96),1,-sd*2.2,o+.3)
        if i%3==0: ribbon(P[2:],w[2:]*.10,2,-sd*8,o+.5)
    k=cl(t/.9); th=np.linspace(0,6.2832,60); r=1.75*out(t/.12,2)*(1-inn((k-.5)/.5,2)); 
    if r>.03: face([np.array([math.cos(x),math.sin(x),0])*r*(1+.16*noise.noise(Vector((math.cos(x)*2.6,math.sin(x)*2.6,t*3)))+.10*math.sin(x*9))-DV*4 for x in th[:-1]],0)
    fly(34,2.6,1.9,.03,.13,.5)
os.makedirs(OUT,exist_ok=True); ob=None
for f in range(F):
    T_=(f+.6)/F; V.clear();Q.clear();K.clear(); globals()[NAME]()
    if ob: me=ob.data; bpy.data.objects.remove(ob); bpy.data.meshes.remove(me)
    me=bpy.data.meshes.new('m'); me.from_pydata([tuple(v) for v in V],[],Q); [me.materials.append(m) for m in M]; me.polygons.foreach_set('material_index',K); me.update(); ob=bpy.data.objects.new('m',me); sc.collection.objects.link(ob)
    sc.render.filepath=f'{OUT}/{f:02d}.png'; bpy.ops.render.render(write_still=True)
print('DONE',NAME)
