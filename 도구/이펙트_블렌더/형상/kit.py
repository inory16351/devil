import bpy, sys, os
from math import *
from mathutils import Vector

def sat(x): return max(0,min(1,x))
def smooth(a,b,x):
    t=sat((x-a)/(b-a))
    return t*t*(3-2*t)

def phase(f):
    t=sat((f-3)/32)
    return t, (.54 if f==0 else .9 if f==1 else 1-.69*t), 1-smooth(16,35,f)

def node(tree,kind,*args):
    n=tree.nodes.new(kind)
    for i,v in enumerate(args):
        if isinstance(v,bpy.types.NodeSocket): tree.links.new(v,n.inputs[i])
        elif v is not None: n.inputs[i].default_value=v
    return n

class Paint:
    def __init__(self):
        self.mat=bpy.data.materials.new('Flow')
        self.mat.use_nodes=True
        self.tree=self.mat.node_tree
        self.tree.nodes.clear()
    def n(self,k,*args): return node(self.tree,'ShaderNode'+k,*args)
    def op(self,k,*args,clip=False):
        n=self.n('Math',*args)
        n.operation=k
        n.use_clamp=clip
        return n.outputs[0]
    def mad(self,x,a,b,clip=False): return self.op('MULTIPLY_ADD',x,a,b,clip=clip)
    def mul(self,x,y): return self.op('MULTIPLY',x,y)
    def ramp(self,x,a,b): return self.mad(x,1/(b-a),-a/(b-a),True)
    def finish(self,h,a):
        # 투명 광선에 남은 빛만 통과시킨다
        rgb=self.n('CombineColor',self.mul(h,a),a,self.mul(a,self.ramp(h,.71,1))).outputs[0]
        light=self.n('Emission',rgb).outputs[0]
        trans=self.n('BsdfTransparent',self.mad(a,-1,1)).outputs[0]
        self.n('OutputMaterial',self.n('AddShader',light,trans).outputs[0])
        return self.mat

def brush(f,start=0,end=1,alpha=1,heat=1,shell=False,flash=0,fray=.025,fade=.055,seed=0,focus=None,bias=0):
    p=Paint()
    u,v,_=p.n('SeparateXYZ',p.n('TexCoord').outputs['UV']).outputs
    def grain(freq):
        xyz=p.n('CombineXYZ',p.mad(u,freq/25,-f*.046),p.mul(v,freq),seed+2.3).outputs[0]
        return p.n('TexNoise',xyz,None,1,.82,.38).outputs[0]
    v=p.mad(grain(4),.085,p.mad(v,1,-.0425))
    g=grain(12 if not shell else 8)
    fine=grain(29)
    stripe=p.mad(g,.62,p.mul(fine,.38))
    edge=p.mad(v,1,p.mad(g,.13,-.065))
    rim=.135 if shell else .048
    mask=p.mul(p.ramp(edge,0,rim),p.ramp(edge,1,1-rim))
    head=p.mad(stripe,fray*4,p.mad(v,bias,end-fray*2-max(0,bias)))
    m=p.mul(p.ramp(u,start,start+fade),p.ramp(p.op('SUBTRACT',head,u),0,fade*.42))
    ink=p.ramp(stripe,.41,.59)
    dry=smooth(4,25,f)
    opacity=p.mad(ink,.21+.54*dry,.79-.54*dry)
    blade=p.mul(p.ramp(edge,.76,.816),p.ramp(edge,.947,.90))
    h=p.mad(ink,.47,p.mad(v,.61,-.24))
    h=p.mad(p.ramp(stripe,.525,.593),.29,h)
    h=p.op('MAXIMUM',h,blade,clip=True)
    if focus is not None:
        spot=p.ramp(p.op("ABSOLUTE",p.mad(u,1,-focus)),.17,.01)
        h=p.mad(spot,p.mad(v,.62,.34),h,True)
    h=p.mad(h,heat*(1-flash),heat*flash,True)
    if shell:
        opacity=p.mul(opacity,p.mad(ink,.74,.26))
        blade=p.mul(blade,.4)
    a=p.mul(p.mul(mask,m),p.mul(alpha,p.op('MAXIMUM',blade,opacity)))
    return p.finish(h,a)

def mesh(name,verts,faces,mat,uv=None):
    me=bpy.data.meshes.new(name)
    me.from_pydata(verts,[],faces)
    if uv:
        layer=me.uv_layers.new()
        layer.data.foreach_set('uv',[x for face in faces for i in face for x in uv[i]])
    obj=bpy.data.objects.new(name,me)
    bpy.context.collection.objects.link(obj)
    me.materials.append(mat)
    return obj

def at(fn,u): return fn(u) if callable(fn) else fn

def sweep(f,spine,width,*,twist=0,cup=.15,n=180,k=14,wind=.32,**paint):
    # 곡선의 접선과 법선으로 단면을 회전한다
    rows=[]
    for i in range(n+1):
        u=i/n
        c=Vector(spine(u)).to_3d()
        t=(Vector(spine(min(1,u+.0001))).to_3d()-Vector(spine(max(0,u-.0001))).to_3d()).normalized()
        side=Vector((-t.y,t.x,0)).normalized()
        up=t.cross(side)
        a=at(twist,u)
        rows.append((u,c,at(width,u)*(cos(a)*side+sin(a)*up),at(width,u)*at(cup,u)*(cos(a)*up-sin(a)*side)))
    faces=[(i,i+k+1,i+k+2,i+1) for i in range(n*(k+1)) if i%(k+1)!=k]
    def layer(scale,z,style):
        verts=[]; uv=[]
        for u,c,w,b in rows:
            for j in range(k+1):
                q=j/k-.5
                verts.append(tuple(c+w*(scale*q)+b*(1-4*q*q)+Vector((0,0,z))))
                uv.append((u,j/k))
        return mesh('Sweep',verts,faces,brush(f,**style),uv)
    if wind:
        s=paint.copy()
        s.update(shell=True,alpha=wind*s.get('alpha',1),heat=.68*s.get('heat',1),seed=7)
        layer(1.59,-.45,s)
    return layer(1,0,paint)

def shade(obj,heat=1,alpha=1,bevel=.045):
    if bevel:
        b=obj.modifiers.new('Round','BEVEL')
        b.width=bevel; b.segments=4
        obj.modifiers.new('Normals','WEIGHTED_NORMAL')
    p=Paint()
    dot=p.n('VectorMath',p.n('NewGeometry').outputs['Normal'],(-.44,.76,.48))
    dot.operation='DOT_PRODUCT'
    x=dot.outputs['Value']
    h=p.mad(p.ramp(x,.61,.82),.44,p.mad(p.ramp(x,.03,.47),.5,.055))
    obj.data.materials.append(p.finish(p.mul(h,heat),alpha))
    return obj

def solid(kind,loc,scale,rotation=(0,0,0),**style):
    fn=dict(coin='cylinder',nail='cone',wax='uv_sphere',block='cube')[kind]
    getattr(bpy.ops.mesh,'primitive_'+fn+'_add')(location=loc)
    o=bpy.context.object
    o.scale=scale
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    o.rotation_euler=rotation
    return shade(o,**style)

def horn(path,radius,n=48,k=20,**style):
    verts=[]; faces=[]
    for i in range(n+1):
        u=i/n
        t=Vector(path(min(1,u+.001)))-Vector(path(max(0,u-.001)))
        a=Vector((-t.y,t.x,0)).normalized()
        b=t.normalized().cross(a)
        for j in range(k):
            angle=tau*j/k
            verts.append(tuple(Vector(path(u))+max(.001,at(radius,u))*(cos(angle)*a+sin(angle)*b)))
            if i<n:
                l=i*k+j; r=i*k+(j+1)%k
                faces.append((l,r,r+k,l+k))
    faces.extend([tuple(reversed(range(k))),tuple(range(n*k,n*k+k))])
    o=mesh('Horn',verts,faces,None)
    o.data.materials.clear()
    return shade(o,**style)

def setup(size):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s=bpy.context.scene
    s.render.engine='CYCLES'
    s.cycles.samples=12 if size>=384 else 8
    s.cycles.use_denoising=False
    s.cycles.transparent_max_bounces=24
    s.cycles.transparent_min_bounces=16
    s.render.resolution_x=s.render.resolution_y=size
    s.render.resolution_percentage=100
    s.render.image_settings.color_mode='RGB'
    s.view_settings.view_transform='Raw'
    s.render.dither_intensity=0
    bpy.ops.object.camera_add(location=(0,0,15))
    s.camera=bpy.context.object
    s.camera.data.type='ORTHO'; s.camera.data.ortho_scale=8
    # 심지에서 두 크기의 번짐을 만든다
    s.use_nodes=True
    tree=s.node_tree; tree.nodes.clear()
    def comp(kind,*args): return node(tree,'CompositorNode'+kind,*args)
    r,g,b,_=comp('SepRGBA',comp('RLayers').outputs[0]).outputs
    def blur(radius):
        n=comp('Blur',b)
        n.filter_type='GAUSS'
        n.size_x=n.size_y=max(2,round(size*radius))
        return n.outputs[0]
    glow=comp('Math',blur(.018),blur(.073))
    glow.operation='ADD'
    gain=comp('Math',glow.outputs[0],.48); gain.operation='MULTIPLY'
    comp('Composite',comp('CombRGBA',r,g,gain.outputs[0],1).outputs[0])
    return s

def run(effects):
    name,out,*args=sys.argv[sys.argv.index('--')+1:]
    s=setup(int(args[0]) if args else 384)
    for f in (map(int,args[1].split(',')) if len(args)>1 else range(36)):
        for o in list(s.objects):
            if o!=s.camera: bpy.data.objects.remove(o,do_unlink=True)
        bpy.data.orphans_purge(do_recursive=True)
        s.frame_set(f+1)
        effects[name](f)
        s.render.filepath=os.path.abspath(os.path.join(out,name,f'{f:02}.png'))
        bpy.ops.render.render(write_still=True)
