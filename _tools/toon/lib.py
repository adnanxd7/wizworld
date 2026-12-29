"""lib.py : soft chunky shapes, paint, light and camera for the cartoon film. Blender in the background."""
import bpy,bmesh,math,random,os,sys
from mathutils import Vector as V,Matrix,Euler,Quaternion,noise
OUT='C:/Users/addu3/Desktop/wizworld/_tools/out/toon/'
D=bpy.data; pi=math.pi
def wipe():
    for o in list(D.objects): D.objects.remove(o)
    for b in(D.meshes,D.materials,D.lights,D.cameras):
        for x in list(b): b.remove(x)
def lerp(a,b,t): return a+(b-a)*t
def sm(a,b,x): t=max(0,min(1,(x-a)/(b-a))) if a!=b else float(x>=b); return t*t*(3-2*t)
def link(o,par=None): bpy.context.scene.collection.objects.link(o); o.parent=par; return o
def empty(name,par=None,loc=(0,0,0),rot=(0,0,0)): o=D.objects.new(name,None); o.location=loc; o.rotation_euler=rot; o.empty_display_size=.1; return link(o,par)
_ico={}
def ico(k):
    if k not in _ico:
        b=bmesh.new(); bmesh.ops.create_icosphere(b,subdivisions=k,radius=1); b.verts.ensure_lookup_table(); _ico[k]=([v.co.normalized() for v in b.verts],[[v.index for v in f.verts] for f in b.faces]); b.free()
    return _ico[k]
def mesh(name,vs,fs,mat=None,par=None,loc=(0,0,0),rot=(0,0,0),smooth=True,sub=0,bevel=0):
    m=D.meshes.new(name); m.from_pydata([tuple(v) for v in vs],[],fs); m.validate(); m.update()
    if smooth: m.polygons.foreach_set('use_smooth',[True]*len(m.polygons))
    if mat: m.materials.append(mat)
    o=D.objects.new(name,m); o.location=loc; o.rotation_euler=rot; link(o,par)
    if bevel: b=o.modifiers.new('b','BEVEL'); b.width=bevel; b.segments=3; b.limit_method='ANGLE'; b.harden_normals=False
    if sub: s=o.modifiers.new('s','SUBSURF'); s.levels=s.render_levels=sub
    return o
def blob(size,mat,par=None,loc=(0,0,0),rot=(0,0,0),n=2.4,f=None,k=4,name='blob'):
    """a ball pressed towards a box (n=2 ball, 5 box); f(v) in -1..1 space bends it"""
    vs,fs=ico(k); o=[]
    for p in vs:
        q=p/((abs(p.x)**n+abs(p.y)**n+abs(p.z)**n)**(1/n)); q=f(q.copy()) if f else q; o.append((q.x*size[0],q.y*size[1],q.z*size[2]))
    return mesh(name,o,fs,mat,par,loc,rot)
def tube(pts,rad,mat,par=None,seg=14,name='tube',caps=True,flat=1,loc=(0,0,0),rot=(0,0,0)):
    """a fat tube through points; rad number or list; round ends"""
    P=[V(p) for p in pts]; n=len(P); R=[rad]*n if isinstance(rad,(int,float)) else list(rad); vs=[]; fs=[]; up=None
    if caps:
        t0=(P[0]-P[1]).normalized(); t1=(P[-1]-P[-2]).normalized(); a=[(P[0]+t0*R[0]*math.sin(x),R[0]*math.cos(x)) for x in(1.5,1.1,.7,.35)]; b=[(P[-1]+t1*R[-1]*math.sin(x),R[-1]*math.cos(x)) for x in(.35,.7,1.1,1.5)]
        P=[x[0] for x in a]+P+[x[0] for x in b]; R=[x[1] for x in a]+R+[x[1] for x in b]; n=len(P)
    for i in range(n):
        t=(P[min(i+1,n-1)]-P[max(i-1,0)]).normalized()
        if up is None: up=V((0,0,1)) if abs(t.z)<.9 else V((0,1,0))
        s=t.cross(up).normalized(); up=s.cross(t).normalized()
        for j in range(seg): a=2*pi*j/seg; vs.append(P[i]+(s*math.cos(a)+up*math.sin(a)*flat)*R[i])
    for i in range(n-1):
        for j in range(seg): fs.append((i*seg+j,i*seg+(j+1)%seg,(i+1)*seg+(j+1)%seg,(i+1)*seg+j))
    fs+=[tuple(range(seg))[::-1],tuple((n-1)*seg+j for j in range(seg))]; return mesh(name,vs,fs,mat,par,loc,rot)
def bez(a,b,c,d,n=12): a,b,c,d=map(V,(a,b,c,d)); return [a*(1-t)**3+b*3*t*(1-t)**2+c*3*t*t*(1-t)+d*t**3 for t in[i/(n-1) for i in range(n)]]
def torus(R,r,mat,par=None,loc=(0,0,0),rot=(0,0,0),f=None,seg=48,ring=16,name='ring'):
    vs=[];fs=[]
    for i in range(seg):
        a=2*pi*i/seg
        for j in range(ring):
            b=2*pi*j/ring; p=V(((R+r*math.cos(b))*math.cos(a),(R+r*math.cos(b))*math.sin(a),r*math.sin(b))); vs.append(f(p,a,b) if f else p)
    for i in range(seg):
        for j in range(ring): fs.append((i*ring+j,((i+1)%seg)*ring+j,((i+1)%seg)*ring+(j+1)%ring,i*ring+(j+1)%ring))
    return mesh(name,vs,fs,mat,par,loc,rot)
def box(size,mat,par=None,loc=(0,0,0),rot=(0,0,0),bevel=.03,name='box',f=None):
    x,y,z=size; c=[V((sx*x/2,sy*y/2,sz*z/2)) for sx in(-1,1) for sy in(-1,1) for sz in(-1,1)]; c=[f(p) for p in c] if f else c
    return mesh(name,c,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)],mat,par,loc,rot,bevel=bevel)
def fuse(objs,size,mat,name='fused',par=None,smooth=6):
    """melts shapes into one soft body"""
    dg=bpy.context.evaluated_depsgraph_get(); b=bmesh.new()
    for o in objs: m=D.meshes.new_from_object(o.evaluated_get(dg)); m.transform(o.matrix_world); b.from_mesh(m); D.meshes.remove(m)
    m=D.meshes.new(name); b.to_mesh(m); b.free(); o=link(D.objects.new(name,m)); r=o.modifiers.new('r','REMESH'); r.mode='VOXEL'; r.voxel_size=size; r.use_smooth_shade=True; s=o.modifiers.new('s','SMOOTH'); s.iterations=smooth; s.factor=.5
    dg.update(); bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); m2=D.meshes.new_from_object(o.evaluated_get(dg)); D.objects.remove(o); m2.materials.clear(); m2.materials.append(mat); m2.polygons.foreach_set('use_smooth',[True]*len(m2.polygons)); o=D.objects.new(name,m2)
    for q in objs: D.objects.remove(q)
    return link(o,par)
# ---- paint
def paint(name,col,rough=.55,sss=0,metal=0,emit=0,emitcol=None,bump=0,bscale=30,top=None,under=None,coat=0,spots=0,sheen=0,alpha=1):
    """one clean colour with a soft painted change: lighter on top, darker below"""
    m=D.materials.new(name); m.use_nodes=True; n=m.node_tree.nodes; l=m.node_tree.links; p=n['Principled BSDF']; c=(*col,1); p.inputs['Roughness'].default_value=rough; p.inputs['Metallic'].default_value=metal
    g=n.new('ShaderNodeNewGeometry'); s=n.new('ShaderNodeSeparateXYZ'); l.new(g.outputs['Normal'],s.inputs[0]); r=n.new('ShaderNodeMapRange'); r.inputs[1].default_value=-1; l.new(s.outputs['Z'],r.inputs[0]); mix=n.new('ShaderNodeValToRGB'); l.new(r.outputs[0],mix.inputs[0]); e=mix.color_ramp.elements
    e[0].color=(*(under or [x*.55 for x in col]),1); e[1].color=(*(top or [min(1,x*1.18+.01) for x in col]),1); e.new(.5).color=c; out=mix.outputs[0]
    if spots:
        t=n.new('ShaderNodeTexNoise'); t.inputs['Scale'].default_value=spots; t.inputs['Detail'].default_value=3; h=n.new('ShaderNodeHueSaturation'); a=n.new('ShaderNodeMapRange'); a.inputs[1].default_value=.3; a.inputs[2].default_value=.7; a.inputs[3].default_value=.78; a.inputs[4].default_value=1.2; tc=n.new('ShaderNodeTexCoord'); l.new(tc.outputs['Object'],t.inputs['Vector']); l.new(t.outputs[0],a.inputs[0]); l.new(a.outputs[0],h.inputs['Value']); l.new(out,h.inputs['Color']); out=h.outputs[0]
    l.new(out,p.inputs['Base Color'])
    if sss: p.inputs['Subsurface Weight'].default_value=sss; p.inputs['Subsurface Radius'].default_value=(1,.35,.2); p.inputs['Subsurface Scale'].default_value=.08
    if emit: p.inputs['Emission Color'].default_value=(*(emitcol or col),1); p.inputs['Emission Strength'].default_value=emit
    if coat: p.inputs['Coat Weight'].default_value=coat; p.inputs['Coat Roughness'].default_value=.15
    if sheen: p.inputs['Sheen Weight'].default_value=sheen; p.inputs['Sheen Roughness'].default_value=.4
    if alpha<1: p.inputs['Alpha'].default_value=alpha
    if bump:
        t=n.new('ShaderNodeTexNoise'); t.inputs['Scale'].default_value=bscale; t.inputs['Detail'].default_value=4; tc=n.new('ShaderNodeTexCoord'); l.new(tc.outputs['Object'],t.inputs['Vector']); b=n.new('ShaderNodeBump'); b.inputs['Strength'].default_value=bump; b.inputs['Distance'].default_value=.02; l.new(t.outputs[0],b.inputs['Height']); l.new(b.outputs[0],p.inputs['Normal'])
    return m
def glow(name,col,power=5,edge=None,alpha=False):
    """light by itself; with edge the rim has another colour; with alpha the middle is see-through"""
    m=D.materials.new(name); m.use_nodes=True; n=m.node_tree.nodes; l=m.node_tree.links; n.clear(); o=n.new('ShaderNodeOutputMaterial'); e=n.new('ShaderNodeEmission'); e.inputs[1].default_value=power; e.inputs[0].default_value=(*col,1); w=n.new('ShaderNodeLayerWeight'); w.inputs[0].default_value=.35
    if edge: r=n.new('ShaderNodeMix'); r.data_type='RGBA'; r.inputs[6].default_value=(*col,1); r.inputs[7].default_value=(*edge,1); l.new(w.outputs['Facing'],r.inputs[0]); l.new(r.outputs[2],e.inputs[0])
    if alpha:
        t=n.new('ShaderNodeBsdfTransparent'); x=n.new('ShaderNodeMixShader'); f=n.new('ShaderNodeMath'); f.operation='POWER'; f.inputs[1].default_value=1.6; l.new(w.outputs['Facing'],f.inputs[0]); 
        l.new((f if alpha=='rim' else f).outputs[0],x.inputs[0]); l.new((t if alpha=='rim' else e).outputs[0],x.inputs[1]); l.new((e if alpha=='rim' else t).outputs[0],x.inputs[2]); l.new(x.outputs[0],o.inputs[0])
    else: l.new(e.outputs[0],o.inputs[0])
    return m
def striped(name,a,b,scale=9,rot=.6,rough=.6):
    m=paint(name,a,rough); n=m.node_tree.nodes; l=m.node_tree.links; p=n['Principled BSDF']; t=n.new('ShaderNodeTexWave'); t.inputs['Scale'].default_value=scale; tc=n.new('ShaderNodeTexCoord'); mp=n.new('ShaderNodeMapping'); mp.inputs['Rotation'].default_value=(0,rot,0); l.new(tc.outputs['Object'],mp.inputs[0]); l.new(mp.outputs[0],t.inputs[0]); r=n.new('ShaderNodeValToRGB'); r.color_ramp.interpolation='CONSTANT'; r.color_ramp.elements[0].color=(*a,1); r.color_ramp.elements[1].color=(*b,1); r.color_ramp.elements[1].position=.72; l.new(t.outputs[0],r.inputs[0]); l.new(r.outputs[0],p.inputs['Base Color']); return m
def eyepaint(name,iris):
    """white, a coloured ring and a big pupil, looking along -Y of the object"""
    m=paint(name,(.95,.94,.9),.08,coat=1); n=m.node_tree.nodes; l=m.node_tree.links; p=n['Principled BSDF']; tc=n.new('ShaderNodeTexCoord'); nn=n.new('ShaderNodeVectorMath'); nn.operation='NORMALIZE'; l.new(tc.outputs['Object'],nn.inputs[0]); d=n.new('ShaderNodeVectorMath'); d.operation='DOT_PRODUCT'; d.inputs[1].default_value=(0,-1,0); l.new(nn.outputs[0],d.inputs[0]); r=n.new('ShaderNodeValToRGB'); l.new(d.outputs['Value'],r.inputs[0]); e=r.color_ramp.elements
    e[0].position=.0; e[0].color=(.93,.92,.88,1); e[1].position=.985; e[1].color=(.004,.004,.006,1)
    for q,c in((.868,(.93,.92,.88)),(.874,[x*.25 for x in iris]),(.90,iris),(.955,[min(1,x*1.5) for x in iris]),(.962,(.004,.004,.006))): e.new(q).color=(*c,1)
    l.new(r.outputs[0],p.inputs['Base Color']); return m
# ---- light, camera, picture
def world(top=(.10,.30,.78),mid=(.45,.68,.95),low=(1,.72,.45),power=.9):
    w=D.worlds.new('w'); bpy.context.scene.world=w; w.use_nodes=True; n=w.node_tree.nodes; l=w.node_tree.links; b=n['Background']; b.inputs[1].default_value=power; tc=n.new('ShaderNodeTexCoord'); s=n.new('ShaderNodeSeparateXYZ'); r=n.new('ShaderNodeValToRGB'); l.new(tc.outputs['Generated'],s.inputs[0]); l.new(s.outputs[2],r.inputs[0]); l.new(r.outputs[0],b.inputs[0]); e=r.color_ramp.elements; e[0].position=0; e[0].color=(*low,1); e[1].position=.7; e[1].color=(*top,1); e.new(.18).color=(*mid,1); return w
def sun(d,col,power,ang=.05): a=D.lights.new('sun','SUN'); a.color=col; a.energy=power; a.angle=ang; o=link(D.objects.new('sun',a)); o.rotation_euler=(-V(d)).to_track_quat('Z','Y').to_euler() if 0 else V(d).to_track_quat('-Z','Y').to_euler(); return o
def lamp(loc,col,power,size=1,par=None): a=D.lights.new('lamp','POINT'); a.color=col; a.energy=power; a.shadow_soft_size=size; o=link(D.objects.new('lamp',a),par); o.location=loc; return o
def camera(): c=D.cameras.new('cam'); o=link(D.objects.new('cam',c)); bpy.context.scene.camera=o; o.rotation_mode='QUATERNION'; c.clip_end=3000; return o
def aim(o,at,to,roll=0): o.location=at; q=(V(to)-V(at)).to_track_quat('-Z','Y'); o.rotation_quaternion=q@Quaternion((0,0,1),roll)
def setup(w=1280,h=720,samples=48,blur=False):
    s=bpy.context.scene; s.render.engine='CYCLES'; p=bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type='OPTIX'; p.get_devices(); [setattr(d,'use',d.type=='OPTIX') for d in p.devices]; s.cycles.device='GPU'
    c=s.cycles; c.samples=samples; c.use_adaptive_sampling=True; c.adaptive_threshold=.03; c.use_denoising=True; c.denoiser='OPTIX'; c.max_bounces=5; c.diffuse_bounces=2; c.glossy_bounces=2; c.transmission_bounces=2; c.transparent_max_bounces=12; c.caustics_reflective=c.caustics_refractive=False; c.sample_clamp_indirect=4
    s.render.resolution_x=w; s.render.resolution_y=h; s.render.fps=24; s.render.use_persistent_data=True; s.render.use_motion_blur=blur; s.render.motion_blur_shutter=.45; s.view_settings.view_transform='AgX'; s.view_settings.look='AgX - Punchy'; s.render.image_settings.file_format='JPEG'; s.render.image_settings.quality=94; return s
def shot(name): s=bpy.context.scene; s.render.filepath=OUT+name; bpy.ops.render.render(write_still=True)
