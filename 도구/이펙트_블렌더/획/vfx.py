"""별도 파일에서 from vfx import * 후 draw(frame)에서 stroke(path, width, frame)를 호출한다.
마지막에 render({'name': draw})를 호출한다. path(u)는 0~1에서 XYZ 좌표를 반환한다.
blender -b --factory-startup -P make_name.py -- name out/name 384 2,5,11
"""
import os, sys, random
from math import sin, cos, pi
import bpy
from mathutils import Vector


def clamp(x):
    return min(1, max(0, x))


def ease(x, power=2):
    return 1-(1-clamp(x))**power


def arc(rx, ry, start, sweep, tilt=0, center=(0,0,0)):
    def path(u):
        a = start+sweep*u
        return Vector(center)+Vector((rx*cos(a), ry*sin(a)*cos(tilt), ry*sin(a)*sin(tilt)))
    return path


def mesh(vertices, faces, mat, uv=None):
    data = bpy.data.meshes.new(mat.name)
    data.from_pydata(vertices, [], faces)
    if uv:
        layer = data.uv_layers.new()
        for loop in data.loops:
            layer.data[loop.index].uv = uv[loop.vertex_index]
    data.materials.append(mat)
    obj = bpy.data.objects.new(mat.name, data)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def ribbon(path, width, mat, offset=0, depth=0, steps=128, side=1):
    # 경로의 화면 법선을 따라 양쪽 꼭짓점을 만들고 UV를 펼친다
    vertices, faces, uv = [], [], []
    for i in range(steps+1):
        u = i/steps
        p = Vector(path(u))
        d = Vector(path(min(1,u+.001)))-Vector(path(max(0,u-.001)))
        normal = Vector((-d.y,d.x,0)).normalized()*side
        w = width(u) if callable(width) else width
        for v in (0,1):
            vertices.append(p+normal*(w*(v-.5+offset))+Vector((0,0,depth)))
            uv.append((u,v))
        if i:
            j = 2*i
            faces.append((j-2,j,j+1,j-1))
    return mesh(vertices, faces, mat, uv)


def disc(center, radius, mat, steps=48):
    return mesh([Vector(center)+Vector((cos(i*2*pi/steps),sin(i*2*pi/steps),0))*radius
                 for i in range(steps)], [tuple(range(steps))], mat)


def shard(a, b, width, mat):
    a,b = Vector(a),Vector(b)
    d = b-a
    n = Vector((-d.y,d.x,0)).normalized()*width
    return mesh([a,a+d*.64+n*.55,b,a+d*.74-n*.45], [(0,1,2,3)], mat)


class Shader:
    def __init__(self, name):
        self.mat = bpy.data.materials.new(name)
        self.mat.use_nodes = True
        self.tree = self.mat.node_tree
        self.tree.nodes.clear()

    def node(self, kind, *args, **options):
        n = self.tree.nodes.new('ShaderNode'+kind)
        for k,v in options.items():
            setattr(n,k,v)
        for socket,value in zip(n.inputs,args):
            if isinstance(value, bpy.types.NodeSocket):
                self.tree.links.new(value,socket)
            else:
                socket.default_value = value
        return n

    def math(self, op, *args):
        return self.node('Math',*args,operation=op).outputs[0]

    def finish(self, heat, alpha, light):
        # 투과율과 자체 발광을 더해 낮은 샘플에서도 바람의 농도를 유지한다
        mul = lambda x,y:self.math('MULTIPLY',x,y)
        rgb = self.node('CombineColor',mul(heat,alpha),alpha,mul(light,alpha))
        emit = self.node('Emission',rgb.outputs[0])
        trans = self.node('BsdfTransparent',self.math('SUBTRACT',1,alpha))
        self.node('OutputMaterial',self.node('AddShader',emit.outputs[0],trans.outputs[0]).outputs[0])
        return self.mat


def solid(heat=1, alpha=1):
    return Shader('파편').finish(heat,alpha,heat**4)


def brush(frame, seed, layer='body', speed=5):
    s = Shader(layer)
    add = lambda x,y:s.math('ADD',x,y)
    mul = lambda x,y:s.math('MULTIPLY',x,y)
    gt = lambda x,y:s.math('GREATER_THAN',x,y)
    u,v,_ = s.node('SeparateXYZ',s.node('TexCoord').outputs['UV']).outputs
    travel = ease(frame/20)
    head = .06+ease(frame/speed,1.65)*.902
    erosion = ease((frame-3)/17,1.23)
    def noise(x,y,z):
        mapping = s.node('Mapping',s.node('CombineXYZ',u,v,seed).outputs[0],
                         (z-travel*.6,seed*3,0),(0,0,0),(x,y,1))
        n = s.node('TexNoise',mapping.outputs[0])
        n.inputs['Scale'].default_value = 1
        n.inputs['Detail'].default_value = 2
        return add(n.outputs[0],-.5)
    # 큰 결은 붓끝을 찢고 가는 결은 진행 방향으로 길게 남긴다
    coarse = noise(3,5,2)
    fine = noise(6,17,7)
    grain = add(mul(coarse,.75),mul(fine,.66))
    distance = s.math('ABSOLUTE',add(v,-.5))
    end = gt(add(head,mul(noise(3,12,11),.56)),u)
    tail = gt(add(u,mul(coarse,.42)),.015+.23*erosion**2)
    wind_layer = layer=='wind'
    edge = layer=='edge'
    field = add(add(grain,mul(u,.15)),mul(distance,-.32))
    cut = (-.073+.366*erosion if wind_layer else
           -.146+.455*erosion if edge else -.087+.414*erosion)
    alive = mul(mul(end,tail),gt(field,cut))
    if wind_layer:
        return s.finish(.55,mul(alive,.34),.02)
    if edge:
        return s.finish(1,alive,1)
    value = add(add(mul(v,-.23),mul(u,.24)),mul(grain,.52))
    heat = add(.49,add(mul(.26,gt(value,-.012)),mul(.25,gt(value,.12))))
    return s.finish(heat,alive,add(.06,mul(.66,gt(value,-.012))))


def wind(path,width,frame,seed,side=1,speed=5):
    if not 0 <= frame < 20:
        return
    ribbon(path,lambda u:width(u)*1.88,brush(frame,seed+4,'wind',speed),
           depth=-.06,side=side)


def stroke(path,width,frame,seed=1,side=1,speed=5,breeze=True):
    if not 0<=frame<20:
        return
    swell = (.24+.76*ease(frame/3))*(1-.09*ease((frame-6)/13))
    w = lambda u:swell*(width(u) if callable(width) else width)
    if breeze:
        wind(path,w,frame,seed,side,speed)
    ribbon(path,w,brush(frame,seed,'body',speed),side=side)
    ribbon(path,lambda u:w(u)*.16,brush(frame,seed+.23,'edge',speed),
           offset=-2.45,depth=.06,side=side)


def sparks(path,frame,count=8,seed=1,speed=5):
    rng = random.Random(seed)
    for i in range(count):
        u = rng.uniform(.11,.88)
        age = frame-speed*(1-(1-u)**(1/1.65))-rng.uniform(0,2)
        t = age/rng.uniform(9,16)
        length = rng.uniform(.28,.65)
        reach = rng.uniform(1.6,2.65)
        if 0<t<1:
            d = (Vector(path(u+.001))-Vector(path(u))).normalized()
            b = Vector(path(u))+Vector((-d.y,d.x,0))*(.44*(-1)**i)+d*reach*ease(t)+Vector((0,0,.14))
            a = b-d*length*(1-ease(t,1.4))
            if max(abs(b.x),abs(b.y))<3.76:
                shard(a,b,.067*(1-t*t),solid(1,1-t*t))


def impact(a,b,frame):
    if 2<=frame<=5:
        ribbon(lambda u:Vector(a).lerp(Vector(b),u),
               lambda u:.067*sin(pi*u)**.8*(1-.19*(frame-2)),solid(1),steps=32)


def compositor(scene,size):
    scene.use_nodes = True
    tree = scene.node_tree
    tree.nodes.clear()
    def node(kind,*inputs,**options):
        n = tree.nodes.new('CompositorNode'+kind)
        for k,v in options.items():
            setattr(n,k,v)
        for socket,value in zip(n.inputs,inputs):
            tree.links.new(value,socket)
        return n
    r,g,hot,_ = node('SeparateColor',node('RLayers').outputs[0]).outputs
    # 푸른 채널에 좁은 빛과 넓은 잔광을 합친다
    glow = []
    for scale,gain in ((.026,.89),(.10,1.37)):
        radius = round(size*scale)
        blur = node('Blur',hot,filter_type='FAST_GAUSS',size_x=radius,size_y=radius)
        weight = node('Math',blur.outputs[0],operation='MULTIPLY')
        weight.inputs[1].default_value = gain
        glow.append(weight.outputs[0])
    blue = node('Math',*glow,operation='ADD',use_clamp=True)
    node('Composite',node('CombineColor',r,g,blue.outputs[0]).outputs[0])


def render(effects):
    args = sys.argv[sys.argv.index('--')+1:]
    draw,folder = effects[args[0]],os.path.abspath(args[1])
    size = int(args[2]) if len(args)>2 else 384
    frames = map(int,args[3].split(',')) if len(args)>3 else range(24)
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
    scene.cycles.samples = 12 if size>=384 else 4
    scene.cycles.use_denoising = False
    scene.cycles.max_bounces = 0
    scene.cycles.transparent_max_bounces = 24
    r.threads_mode,r.threads = 'FIXED',2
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
