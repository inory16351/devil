import sys,os,random
from math import *
import bpy
from mathutils import Vector as V
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from vfx import mesh,solid,compositor,ribbon,brush

def sat(t): return max(0,min(1,t))
def ease(t): return 1-exp(-max(0,t))
def unit(a): return V((cos(a),sin(a)))
def perp(v): return V((-v.y,v.x))
def poly(h,pts,alpha=1):
    global z
    z+=.0006
    if alpha<=0 or all(p==pts[0] for p in pts): return
    vs,fs=batches.setdefault((round(h*cool,2),alpha),([],[]))
    fs.append(tuple(range(len(vs),len(vs)+len(pts))))
    vs.extend((x,y,z) for x,y in pts)

def chip(c,d,l,w,h):
    n=perp(d)*w
    a,b=c-d*l*.62,c+d*l*.38
    k=c+d*l*.11
    poly(h*.32,[a,k-n*.54,b])
    poly(h,[a,k+n*.46,b])

def fade(t,end=32):
    return exp(-.055*max(0,t))*sat((end-t)/8)**.65

def room(c,r):
    return sat((3.75-max(map(abs,c)))/r)

def spray(origin,angle,spread,count,reach,width,seed):
    rng=random.Random(seed)
    for i in range(count):
        u=rng.uniform
        d=unit(angle+u(-spread,spread))
        speed=u(.48,1)
        t=max(0,F-u(1,4))
        r=reach*speed*(.22+.78*ease(t/5))
        g=u(.0018,.004)
        c=V(origin)+d*r-V((0,g*t*t))
        s=fade(t,u(20,33))*sat((3.78-max(map(abs,c)))/.38)
        vel=(d*speed*exp(-t/5)-V((0,g*t*3))).normalized()
        chip(c,vel,min(.98,width*u(2,6))*s*(.5+exp(-t/6)),width*u(.46,1)*s,u(.55,1))

def bite():
    # 잇몸이 양옆으로 찢어지고 송곳니가 위아래로 튄다
    t=max(0,F-3)
    poly(.01,[(-2.43,-.32),(-.43,1.21),(2.35,.22),(.5,-1.04)],exp(-t*.54))
    for sign in [-1,1]:
        for side in [-1,1]:
            q=ease(t/6)
            def jaw(x,y):
                return V((side*(x*(1-.42*q)+1.78*q),sign*(y*(1-.8*q)+.44*q)+.12*side*x))
            poly(.035,[jaw(0,1.45),jaw(1.14,1.26),jaw(2.66,.16),jaw(1.7,.29),jaw(0,.54)],sat((12-t)/5))
            poly(.5,[jaw(0,1.33),jaw(1.14,1.16),jaw(2.86,.04),jaw(1.37,.73),jaw(0,.94)],sat((12-t)/5))
        for j in range(3):
            d=unit((0 if sign>0 else pi)+[.13,-.18,.46][j])
            c=V((sign*1.81,.15*sign))+d*(.56+ease(t/5)*1.08)
            chip(c,d,[2.95,1.87,.93][j]*exp(-t*.14),(.43-.08*j)*exp(-t*.11),.57)
        spray((1.86*sign,.18*sign),0 if sign>0 else pi,.56,10,1.96,.27,34+sign)
    rng=random.Random(21)
    for i in range(9):
        x=(i-4)*.495
        sign=(-1)**i
        a=max(0,t-rng.uniform(0,3))
        q=ease(a/7)
        y=1.14-.177*x*x
        c=V((x+.12*q+x*.32*q,sign*(y*.46+rng.uniform(1.36,2.47)*q)+x*.11-.00165*a*a))
        d=unit(-sign*pi/2-.16+rng.uniform(-2,2)*q)
        s=fade(a,27+i%6)*room(c,1.27)
        l=(y*1.38+rng.uniform(.08,.48))*s
        n=perp(d)*(.4*s)
        b=c-d*l*.45
        p=c+d*l*.55
        poly(.16,[b-n,b+n,p])
        poly(.99,[b-n,b+n*.53,p])
        poly(.7,[b-n,b-n*.46,p])
    spray((0,0),0,pi,12,3.52,.26,88)
    if t<3:
        chip(V((.69,.1)),unit(.08),7.28,.064*(1-t*.33),1)

def claw():
    # 손톱마다 다른 곡률과 속도로 꼬리를 걷는다
    for i,(x,y,X,Y,w) in enumerate([(-1.95,3.1,3.13,.06,.46),(-3.38,2.68,2.67,-1.46,.77),(-3.11,1.43,1.56,-2.77,.61),(-2.81,.14,.13,-3.12,.38)]):
        t=max(0,F-3)
        def path(u): return V((x+(X-x)*(1.35*u-.35*u*u),y+(Y-y)*(.52*u+.48*u*u)))
        # 칼끝을 따라 흩어지는 반투명 붓결
        if t<9:
            def grain(u):
                p=path(.16+.81*u+.72*ease(t/5)*(1-u))
                return V((p.x,p.y,1))
            ribbon(grain,lambda u:.115*w*(.2+u)*exp(-t*.19),brush(5+t*1.6,i+1.57,'edge',4),offset=-4,steps=48)
            for k in range(24):
                u=.12+.64*ease(t/5)+k*.76/24*exp(-t/6)
                def fringe(v,b):
                    return path(v)+perp((path(v+.01)-path(v)).normalized())*w*v*b
                a=u+.033*exp(-t/6)
                poly(.47,[fringe(u,.69),fringe(a,.69),fringe(a,1.19),fringe(u,1.19)],round(.32*(1-t/9),2))
        for j,(lo,hi) in enumerate([(0,.38),(.38,.69),(.69,.89),(.89,1)]):
            a=max(0,t-j*.6)
            q=ease(a/5)
            def pos(u,v):
                u+=v*(.046*sin(14*u+i)+.035*u)*(.15+q) if u<.999 else -.054*abs(v+.16)
                u=u+(1-u)*q*.76
                p=path(u)
                n=perp((path(u+.01)-p).normalized())
                taper=1-q*.87*abs((u-.76*q)/(1-.76*q)-lo)/(hi-lo)
                return p+n*(v*w*(abs(u)**.75)*fade(t,26+i)*max(.04,taper)+q*sin(i*13+j*7)*.41)+V((q*.11,-.00054*a*a))
            for v,b,h in [(-.88,.56,.025),(-.44,.66,.52),(-.11,.49,1),(.51,.59,.81),(-.62,-.54,.7)]:
                for k in range(5):
                    L=lo+(hi-lo)*k/5
                    R=L+(hi-lo)/5
                    if k==4: R-=q*.012
                    if R>L:
                        poly(h,[pos(L,v),pos(L,b),pos(R,b),pos(R,v)])
        for m in range(4):
            d=(path(1)-path(.94)).normalized()
            c=path(.91)+perp(d)*w*(m-1.5)*(.25+.48*ease(t/6))+d*(.14*m+.48*ease(t/5))
            s=fade(t,24+m)*room(c,.76)
            chip(c,d,(1.15-.14*m)*s,.29*s,.52 if m%2 else .92)
        spray(path(.85),-.94,.64,7,1.68,w*.44,112+i)

def coins():
    t=max(0,F-3)
    # 섬광 뒤로 회전축이 다른 열세 개의 금화
    root=V((-.94,-.86))
    for i in range(8):
        d=unit(-.6+i*.41)
        l=[2.1,3.7,2.6,4.2,2.4,3.24,1.84,2.55][i]
        s=exp(-t*.144)
        chip(root+d*l*(.45+.47*(1-s)),d,l*s,1.02*s,1)
    chip(root+V((.42,.32)),unit(.61),3.6*exp(-t*.18),1.48*exp(-t*.18),1)
    chip(root+V((.24,.12)),unit(.61),2.46*exp(-t*.21),.84*exp(-t*.21),1)
    spray(root,.78,1.68,22,4.18,.21,433)
    for i,(x,y,r) in enumerate([(-2.23,1,.34),(-1.26,2.18,.49),(.19,2.58,.32),(1.52,1.86,.58),(2.46,.84,.41),(2.69,-.38,.49),(1.86,-1.58,.36),(-1.82,.08,.46),(-.28,1.1,.59),(.98,.45,.36),(.89,-.98,.64),(-.43,-.17,.45),(-.48,-1.87,.34)]):
        q=ease(t/8)
        c=V((x+q*(x+.98)*.177,y+q*(3.23-y)*(.35+.14*(i%4))-(.0038+.001*(i%5))*t*t))
        r*=fade(t,26+i%8)*exp(.018*t)*room(c,r*1.34)
        d=unit(.9+i*2.39+t*.057)
        n=perp(d)
        f=abs(cos(i*1.83+t*(.16+.031*(i%6))))
        def disk(scale,h,offset=0):
            poly(h,[c+r*(d*cos(a)*scale+n*(offset+sin(a)*scale*f)) for a in [j*pi/9 for j in range(18)]])
        disk(1.09,.02,-.32)
        disk(1,.53,-.13)
        disk(1,.88)
        disk(.78,.44)
        poly(1,[c+(d*cos(j*pi/4)+n*f*sin(j*pi/4))*r*(.67 if j%2==0 else .21) for j in range(8)])

def spikes():
    t=max(0,F-3)
    for i,(x,X,Y,w) in enumerate([(-1.46,-3.34,-.84,.4),(-.85,-2.45,1.45,.61),(-.55,-.94,.53,.42),(-.24,.46,3.39,.93),(.54,2.54,2.05,.68),(.95,3.42,-.26,.48),(1.42,3.05,-1.61,.31)]):
        base=V((x,-2.72))
        vec=V((X,Y))-base
        for j,(lo,hi) in enumerate([(0,.26),(.26,.56),(.56,1)]):
            a=max(0,t-j*1.21-i%3*.36)
            q=ease(a/6)
            side=1 if X>0 else -1
            mid=(lo+hi)/2
            c=base+vec*mid+V((side*q*(.64+.26*sin(i+j*4)),q*(1.73-mid*2.4)-.004*a*a))
            d=unit(atan2(vec.y,vec.x)-side*q*(1.32+.47*sin(i*7+j)))
            s=fade(a,26+(i+j)%7)*exp(-.015*a)*room(c,1.1)
            def pt(u,v):
                cut=(.75 if u==.26 else -.56 if u==.56 else 0)
                return c+d*(((u-mid)*vec.length+v*w*cut)*s)+perp(d)*(v*w*s*min(1,(1-u)*1.83)*(1-q*.54*abs(u-mid)*5))
            for l,r,h in [(-.78,.5,.03),(-.18,.52,.52),(.12,.44,1),(-.34,-.26,.76)]:
                poly(h,[pt(lo,l),pt(lo,r),pt(hi,r),pt(hi,l)])
    for side in [-1,1]:
        for j in range(4):
            q=ease(t/(4+j))
            c=V((side*(.78+.49*j+.85*q),-2.77+(.29+.24*(j%3))*q-.003*t*t))
            s=fade(t,19+j)*room(c,.96)
            chip(c,unit(.24*side+q*j),s*(1.26-.21*j),.43*s,.48)
        spray((side*.46,-2.72),pi/2-side*.87,.85,16,3.05,.43,56+side)
    chip(V((0,-2.72)),unit(0),5.4*exp(-t*.15),.44*exp(-t*.16),1)

def smear():
    # 한 장에만 보이는 압축된 동작선
    a,b,w={
        'bite':((-3.44,-.36),(3.61,.38),1.64),
        'claw':((-3.28,2.92),(2.94,-2.39),1.67),
        'coins':((-1.97,-1.68),(2.86,2.54),2.02),
        'spikes':((-.27,-2.76),(.38,3.24),2.44)
    }[name]
    a,b=V(a),V(b)
    n=perp((b-a).normalized())*w
    def stroke(h,pts):
        poly(h,[a.lerp(b,x)+n*y for x,y in pts])
    stroke(.04,[(0,0),(.66,-.54),(.89,-.32),(1,0),(.68,.32)])
    stroke(.54,[(0,0),(.55,-.44),(.82,-.31),(1,0),(.61,.56),(.67,.33)])
    stroke(.84,[(.04,0),(.68,-.32),(.56,-.16),(1,0),(.73,.19),(.83,.2),(.62,.39)])
    stroke(.97,[(.16,0),(.68,-.11),(.96,0),(.63,.13)])
    stroke(.93,[(.17,.18),(.62,.49),(.78,.32),(.61,.38)])
    if name=="claw":
        stroke(.92,[(.14,.22),(.58,.63),(.84,.27),(.56,.51)])
    elif name=="spikes":
        stroke(.81,[(0,-.24),(.61,-.18),(.38,.21),(0,.12)])
    elif name=="coins":
        stroke(.86,[(.18,0),(.64,.66),(.4,.15)])
    stroke(.79,[(.33,-.36),(.77,-.54),(.65,-.44)])

def draw(f):
    global batches,F,cool,z
    F,z,batches=f,0,{}
    cool=1-.34*ease((f-4)/4)-.57*sat((f-14)/20)
    if f==0:
        c,d={'bite':((-.8,0),0),'claw':((-2,2),-.68),'coins':((-.92,-.86),.65),'spikes':((0,-2.72),0)}[name]
        chip(V(c),unit(d),1.95,.36,.8)
    elif f==1: smear()
    elif f<35:
        globals()[name]()
    for (h,alpha),(vs,fs) in batches.items():
        if f==2:
            ang={'claw':-.71,'bite':.11,'coins':.68,'spikes':pi/2}[name]
            d=unit(ang)
            n=perp(d)
            origin=V((0,-2.72 if name=='spikes' else 0))
            def squeeze(x,y,z):
                p=V((x,y))-origin
                return (*(origin+d*p.dot(d)*.94+n*p.dot(n)*.93),z)
            vs=[squeeze(*v) for v in vs]
        mesh(vs,fs,solid(h,alpha))
def render(effects):
    args = sys.argv[sys.argv.index('--')+1:]
    draw,folder = effects[args[0]],os.path.abspath(args[1])
    size = int(args[2]) if len(args)>2 else 384
    frames = map(int,args[3].split(',')) if len(args)>3 else range(36)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    cam = bpy.data.cameras.new('정사영')
    cam.type,cam.ortho_scale = 'ORTHO',8
    scene.camera = bpy.data.objects.new('카메라',cam)
    scene.collection.objects.link(scene.camera)
    scene.camera.location.z = 20
    r = scene.render
    r.engine = 'CYCLES'
    scene.cycles.device = 'CPU'
    scene.cycles.samples = 6 if size>=384 else 3
    scene.cycles.use_denoising = False
    scene.cycles.max_bounces = 0
    scene.cycles.transparent_max_bounces = 24
    r.threads_mode,r.threads = 'FIXED',1
    r.resolution_x = r.resolution_y = size
    r.image_settings.file_format,r.image_settings.color_mode,r.image_settings.color_depth = 'PNG','RGB','8'
    r.dither_intensity = 0
    scene.view_settings.view_transform = 'Raw'
    compositor(scene,size)
    for f in frames:
        for obj in list(scene.objects):
            if obj.type=='MESH':
                bpy.data.objects.remove(obj,do_unlink=True)
        bpy.data.orphans_purge(do_recursive=True)
        draw(f)
        r.filepath = os.path.join(folder,f'{f:02}.png')
        bpy.ops.render.render(write_still=True)
name=sys.argv[sys.argv.index('--')+1]
render({name:draw})
