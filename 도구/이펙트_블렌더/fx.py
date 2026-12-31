# 블렌더로 불길, 연기, 돌조각을 시뮬레이션하고 게임 카메라 각도로 렌더링한다
# blender -b -P fx.py -- 이름 해상도 화면크기 샘플 시작 끝
import bpy,sys,math,random,os
from mathutils import Vector
a=sys.argv[sys.argv.index('--')+1:]; NAME=a[0]; RES=int(a[1]); PX=int(a[2]); SM=int(a[3]); F0,F1=int(a[4]),int(a[5]); BAKE='bake' in a; REN='render' in a
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)),NAME); random.seed(4)
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; sc.frame_start=1; sc.frame_end=F1
def fcs(o): return o.animation_data.action.fcurves
def dom(size,loc):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc); d=bpy.context.object; d.scale=size; bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    m=d.modifiers.new('f','FLUID'); m.fluid_type='DOMAIN'; s=m.domain_settings; s.domain_type='GAS'; s.resolution_max=RES; s.cache_directory=OUT+'_cache'; s.cache_type='ALL'; s.cache_frame_start=1; s.cache_frame_end=F1
    s.use_adaptive_domain=False; s.vorticity=.12; s.use_dissolve_smoke=True; s.dissolve_speed=36; s.use_noise=False; s.noise_scale=2; s.noise_strength=1.4; s.noise_pos_scale=1.6; s.alpha=.6; s.beta=.7; s.burning_rate=.26; s.flame_smoke=1.0; s.flame_vorticity=.25; s.flame_max_temp=1.7; s.flame_ignition=1.4; s.timesteps_max=6; s.cfl_condition=3; s.time_scale=1.0
    for b in('front','back','left','right','top'): setattr(s,'use_collision_border_'+b,False)
    s.use_collision_border_bottom=True; return d
def flow(loc,scale,vel,t0,t1,kind='BOTH',fuel=1.3,dens=.7,rad=0,shape='ico',temp=1.6):
    if shape=='ico': bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1,location=loc)
    else: bpy.ops.mesh.primitive_torus_add(major_radius=1,minor_radius=.18,location=loc)
    o=bpy.context.object; o.scale=scale; m=o.modifiers.new('f','FLUID'); m.fluid_type='FLOW'; s=m.flow_settings; s.flow_type=kind; s.flow_behavior='INFLOW'; s.fuel_amount=fuel; s.density=dens; s.temperature=temp; s.surface_distance=.6; s.use_initial_velocity=True; s.velocity_coord=vel; s.velocity_normal=rad; s.velocity_factor=0
    for f,v in((1,t0<=1),(t0,True),(t1,False)): s.use_inflow=v; s.keyframe_insert('use_inflow',frame=f)
    for c in fcs(o):
        for k in c.keyframe_points: k.interpolation='CONSTANT'
    o.hide_render=True; return o
W=4.0
def tongue(p0,v,grav,r0,n,drag=.80,fuel=1.5,kind='BOTH',t0=1,curl=0,dens=.8):
    # 빠르게 날아가며 불꼬리를 남기는 점
    o=flow(p0,(r0,)*3,(0,0,0),t0,t0+n,kind,fuel=fuel,dens=dens); q=o.modifiers['f'].flow_settings; q.subframes=6; q.use_initial_velocity=True; p=Vector(p0); v=Vector(v); ph=random.uniform(0,6)
    for f in range(t0,t0+n+1):
        o.location=p; o.keyframe_insert('location',frame=f); k=(f-t0)/n; q_=r0*(1-.72*k); o.scale=(q_,)*3; o.keyframe_insert('scale',frame=f)
        w=v+Vector((0,math.sin(ph+f*.9)*curl,math.cos(ph+f*.7)*curl)); q.velocity_coord=w*.9; q.keyframe_insert('velocity_coord',frame=f); p=p+w/24; v=v*drag+Vector((0,0,grav)); p.z=max(p.z,.12)
    for c in fcs(o):
        if 'use_inflow' not in c.data_path:
            for k in c.keyframe_points: k.interpolation='LINEAR'
if NAME=='burst':
    D=dom((5.6,5.6,4.2),(0,0,2.02))
    for i in range(13):
        t=i*2.4+random.uniform(-.5,.5); e=random.uniform(.25,1.25); sp=random.uniform(7,18); tongue((math.cos(t)*.1,math.sin(t)*.1,.35),(math.cos(t)*math.cos(e)*sp,math.sin(t)*math.cos(e)*sp,math.sin(e)*sp),-.35,random.uniform(.10,.2),random.randint(5,10),drag=.84,curl=5)
    tongue((0,0,.35),(0,0,2),0,.42,4)
elif NAME=='jet':
    D=dom((9.0,3.8,3.0),(2.7,0,1.42))
    for i in range(11):
        a=(i-5)*.085+random.uniform(-.05,.05); e=random.uniform(.0,.34); sp=random.uniform(16,40); tongue((-.4,random.uniform(-.08,.08),.45+random.uniform(-.1,.12)),(math.cos(a)*math.cos(e)*sp,math.sin(a)*sp,math.sin(e)*sp),.1,random.uniform(.10,.20),random.randint(6,12),drag=.82,curl=random.uniform(2,7),t0=1+(i%3))
elif NAME=='ring':
    D=dom((6,6,1.7),(0,0,.8))
    for i in range(34):
        t=i*2.39996+random.uniform(-.25,.25); sp=random.uniform(5,24); r=random.uniform(.15,.75); tongue((math.cos(t)*r,math.sin(t)*r,.12),(math.cos(t)*sp,math.sin(t)*sp,random.uniform(.2,3)),-.25,random.uniform(.09,.22),random.randint(4,9),drag=.85,kind='SMOKE',t0=1+i%2,curl=3,dens=random.uniform(.5,1.1))
elif NAME=='wisp':
    D=dom((5.2,2.6,3),(0,0,1.42)); o=flow((0,0,.8),(.22,.3,.62),(1.5,0,.2),1,13,'SMOKE',dens=1.0,temp=.25)
    for f in range(1,14): k=1-(1-min(1,f/12))**2.2; o.location=(1.9-3.7*k,.18*math.sin(f*.9),.8+.12*math.sin(f*.7)); o.keyframe_insert('location',frame=f)
    s=D.modifiers['f'].domain_settings; s.vorticity=1.1; s.dissolve_speed=34
if NAME=='debris':
    sc.gravity=(0,0,-16); bpy.ops.mesh.primitive_plane_add(size=30); g=bpy.context.object; bpy.ops.rigidbody.world_add(); bpy.ops.rigidbody.object_add(type='PASSIVE'); g.rigid_body.friction=.8; g.rigid_body.restitution=.25; g.is_holdout=True
    sc.rigidbody_world.time_scale=1.35; mt=bpy.data.materials.new('s'); mt.use_nodes=True; mt.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.34,.29,.26,1); mt.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value=.95
    for i in range(70):
        t=random.uniform(0,6.283); r=random.uniform(.15,.8); z=random.uniform(.05,.13) if i>14 else random.uniform(.16,.30); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=z,location=(math.cos(t)*r,math.sin(t)*r,random.uniform(.1,.35))); o=bpy.context.object; o.scale=(random.uniform(.7,1.5),random.uniform(.6,1.2),random.uniform(.3,.7)); o.rotation_euler=[random.uniform(0,3) for _ in 'xyz']
        for v in o.data.vertices: v.co*=random.uniform(.7,1.2)
        o.data.materials.append(mt); bpy.ops.rigidbody.object_add(type='ACTIVE'); b=o.rigid_body; b.friction=.75; b.restitution=.3; b.kinematic=True; b.keyframe_insert('kinematic',frame=1); sp=random.uniform(1.2,4.6); L=o.location.copy(); o.keyframe_insert('location',frame=1); o.keyframe_insert('rotation_euler',frame=1); o.location=L+Vector((math.cos(t)*sp,math.sin(t)*sp,random.uniform(3.2,8.5)))*(2/24/1.0)*.9; o.rotation_euler=[e+random.uniform(-1.2,1.2) for e in o.rotation_euler]; o.keyframe_insert('location',frame=3); o.keyframe_insert('rotation_euler',frame=3); b.kinematic=False; b.keyframe_insert('kinematic',frame=4)
        for c in fcs(o):
            for k in c.keyframe_points: k.interpolation='LINEAR' if 'kin' not in c.data_path else 'CONSTANT'
    if REN:
        sc.rigidbody_world.point_cache.frame_end=F1; bpy.ops.ptcache.bake_all(bake=True)
elif BAKE:
    bpy.context.view_layer.objects.active=D
    with bpy.context.temp_override(object=D,active_object=D,scene=sc): bpy.ops.fluid.bake_all()
    print('BAKED',os.listdir(OUT+'_cache'))
if REN:
    # 게임 카메라와 같은 기울기(바닥에서 약 49도)
    T=.86; ext=dict(burst=6.0,jet=8.2,ring=6.4,wisp=5.6,debris=6.4)[NAME]; tgt=Vector(dict(burst=(0,0,1.35),jet=(3.1,0,.8),ring=(0,0,.3),wisp=(0,0,1.0),debris=(0,0,.6))[NAME])
    c=bpy.data.cameras.new('c'); c.type='ORTHO'; c.ortho_scale=ext; o=bpy.data.objects.new('c',c); sc.collection.objects.link(o); dv=Vector((0,-math.cos(T),math.sin(T))); o.location=tgt+dv*20; o.rotation_euler=(math.pi/2-T,0,0); sc.camera=o
    def lamp(loc,e,sz,tp='AREA'): l=bpy.data.lights.new('l',tp); l.energy=e; q=bpy.data.objects.new('l',l); q.location=loc; q.rotation_euler=(tgt-Vector(loc)).to_track_quat('-Z','Y').to_euler(); sc.collection.objects.link(q); setattr(l,'size',sz) if tp=='AREA' else None
    K=.33 if NAME=='debris' else 1; lamp((-5,-1.5,6),900*K,2.5); lamp((4,4,3),130*K,4)
    w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1); w.node_tree.nodes['Background'].inputs[1].default_value=.06
    if NAME!='debris':
        m=bpy.data.materials.new('v'); m.use_nodes=True; n=m.node_tree; n.nodes.clear(); ou=n.nodes.new('ShaderNodeOutputMaterial'); add=n.nodes.new('ShaderNodeAddShader'); sc_=n.nodes.new('ShaderNodeVolumePrincipled'); sc_.inputs['Color'].default_value=(.55,.55,.55,1); sc_.inputs['Density Attribute'].default_value=''; at=n.nodes.new('ShaderNodeAttribute'); at.attribute_name='density'; mu=n.nodes.new('ShaderNodeMath'); mu.operation='MULTIPLY'; mu.inputs[1].default_value=dict(burst=5,jet=5,ring=7,wisp=5)[NAME]; n.links.new(at.outputs['Fac'],mu.inputs[0]); n.links.new(mu.outputs[0],sc_.inputs['Density'])
        em=n.nodes.new('ShaderNodeEmission'); em.inputs['Color'].default_value=(1,0,0,1); fl=n.nodes.new('ShaderNodeAttribute'); fl.attribute_name='flame'; pw=n.nodes.new('ShaderNodeMath'); pw.operation='POWER'; pw.inputs[1].default_value=1.7; mf=n.nodes.new('ShaderNodeMath'); mf.operation='MULTIPLY'; mf.inputs[1].default_value=3.5; n.links.new(fl.outputs['Fac'],pw.inputs[0]); n.links.new(pw.outputs[0],mf.inputs[0]); n.links.new(mf.outputs[0],em.inputs['Strength']); n.links.new(sc_.outputs[0],add.inputs[0]); n.links.new(em.outputs[0],add.inputs[1]); n.links.new(add.outputs[0],ou.inputs['Volume']); D.data.materials.clear(); D.data.materials.append(m)
        for l in [x for x in bpy.data.lights]: l.color=(0,1,1)
        w.node_tree.nodes['Background'].inputs[0].default_value=(0,1,1,1)
    sc.render.engine='CYCLES'; cy=sc.cycles; cy.device='CPU'; cy.samples=SM; cy.use_denoising=False; cy.volume_step_rate=2; cy.volume_max_steps=128; cy.max_bounces=2; cy.volume_bounces=0; sc.render.film_transparent=True; sc.render.resolution_x=sc.render.resolution_y=PX; sc.render.image_settings.file_format='OPEN_EXR'; sc.render.image_settings.color_depth='32'; sc.render.image_settings.color_mode='RGBA'; sc.view_settings.view_transform='Standard'; sc.render.threads_mode='FIXED'; sc.render.threads=2
    for f in range(1,F1+1):
        sc.frame_set(f)
        if f<F0: continue
        sc.render.filepath=f'{OUT}/{f:03d}.exr'; bpy.ops.render.render(write_still=True)
    import numpy as np
    L=[]
    for f in range(F0,F1+1): i=bpy.data.images.load(f'{OUT}/{f:03d}.exr'); i.colorspace_settings.name='Non-Color'; q=np.empty(PX*PX*4,'f4'); i.pixels.foreach_get(q); L.append(q.reshape(PX,PX,4)[::-1])
    np.save(OUT+'.npy',np.stack(L).astype('f2')); print('SAVED')
