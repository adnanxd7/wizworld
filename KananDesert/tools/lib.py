import bpy, json, math, os, sys, numpy as np
from mathutils import Vector, Matrix
W='/tmp/w/work/'
META=json.load(open(W+'meta.json'))
bpy.ops.wm.read_factory_settings(use_empty=True)
S=bpy.context.scene
def lin(c):
    c=np.asarray(c,float); return np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
def hexl(h): return tuple(lin([(h>>16&255)/255,(h>>8&255)/255,(h&255)/255]))
def conv(p): return np.stack([p[:,0],-p[:,2],p[:,1]],1)
# ---------- node helper ----------
class N:
    def __init__(s,name):
        s.m=bpy.data.materials.new(name); s.m.use_nodes=True; s.t=s.m.node_tree; s.t.nodes.clear()
        s.out=s.t.nodes.new('ShaderNodeOutputMaterial')
    def n(s,ty,ins=None,**kw):
        x=s.t.nodes.new('ShaderNode'+ty)
        for k,v in kw.items(): setattr(x,k,v)
        for k,v in (ins or {}).items(): s.set(x.inputs[k],v)
        return x
    def set(s,sock,v):
        if isinstance(v,bpy.types.NodeSocket): s.t.links.new(v,sock)
        else:
            if hasattr(sock,'default_value'):
                if sock.type=='RGBA' and len(v)==3: v=(*v,1)
                sock.default_value=v
    def math(s,op,a,b=0.,c=None,clamp=False):
        x=s.n('Math',operation=op,use_clamp=clamp); s.set(x.inputs[0],a); s.set(x.inputs[1],b)
        if c is not None: s.set(x.inputs[2],c)
        return x.outputs[0]
    def mul(s,a,b): return s.math('MULTIPLY',a,b)
    def add(s,a,b): return s.math('ADD',a,b)
    def sub(s,a,b): return s.math('SUBTRACT',a,b)
    def vec(s,op,a,b=(0,0,0)):
        x=s.n('VectorMath',operation=op); s.set(x.inputs[0],a); s.set(x.inputs[1],b); return x.outputs[0]
    def scale(s,a,v): return s.vec('MULTIPLY',a,v)
    def noise(s,v,sc,det=4,rough=.55,dist=0.,col=False):
        x=s.n('TexNoise',{'Vector':v,'Scale':sc,'Detail':det,'Roughness':rough,'Distortion':dist}); return x.outputs[1 if col else 0]
    def vor(s,v,sc,feature='F1',out='Distance',rand=1.):
        x=s.n('TexVoronoi',{'Vector':v,'Scale':sc,'Randomness':rand},feature=feature); return x.outputs[out]
    def rng(s,v,a,b,c=0.,d=1.,smooth=True):
        x=s.n('MapRange',{'Value':v,'From Min':a,'From Max':b,'To Min':c,'To Max':d},interpolation_type='SMOOTHSTEP' if smooth else 'LINEAR'); return x.outputs[0]
    def mix(s,f,a,b,mode='MIX'):
        x=s.n('Mix',data_type='RGBA',blend_type=mode); s.set(x.inputs[0],f); s.set(x.inputs[6],a); s.set(x.inputs[7],b); return x.outputs[2]
    def ramp(s,f,stops):
        x=s.n('ValToRGB',{'Fac':f}); e=x.color_ramp.elements
        while len(e)<len(stops): e.new(.5)
        for q,(p,c) in zip(e,stops): q.position=p; q.color=(*c,1)
        return x.outputs[0]
    def sep(s,v): x=s.n('SeparateXYZ',{'Vector':v}); return x.outputs
    def comb(s,a,b,c): return s.n('CombineXYZ',{'X':a,'Y':b,'Z':c}).outputs[0]
    def pos(s): return s.n('NewGeometry').outputs['Position']
    def nrm(s): return s.n('NewGeometry').outputs['Normal']
    def col(s): return s.n('VertexColor',layer_name='Col').outputs[0]
    def rid(s): return s.n('Attribute',attribute_name='rid').outputs['Fac']
    def bump(s,h,dist,strength=1.,normal=None):
        i={'Height':h,'Distance':dist,'Strength':strength}
        if normal is not None: i['Normal']=normal
        return s.n('Bump',i).outputs[0]
    def bsdf(s,**k):
        x=s.n('BsdfPrincipled'); 
        for a,v in k.items(): s.set(x.inputs[a.replace('_',' ')],v)
        return x.outputs[0]
    def finish(s,sh,disp=None,haze=True,mid=0.,scale=1.,true_disp=True):
        H=HAZE
        if haze and H:
            cam=s.n('CameraData').outputs['View Distance']; lp=s.n('LightPath').outputs['Is Camera Ray']
            z=s.sep(s.pos())[2]; 
            dens=s.rng(z,H['z0'],H['z1'],1.,H.get('thin',.55))
            f=s.sub(1.,s.math('POWER',2.718,s.mul(s.mul(cam,dens),-1./H['d']))); f=s.mul(s.math('MINIMUM',f,H.get('max',.9)),lp)
            e=s.n('Emission',{'Color':H['c'],'Strength':H.get('s',1.)}).outputs[0]
            x=s.n('MixShader'); s.set(x.inputs[0],f); s.set(x.inputs[1],sh); s.set(x.inputs[2],e); sh=x.outputs[0]
        s.set(s.out.inputs[0],sh)
        if disp is not None:
            d=s.n('Displacement',{'Height':disp,'Midlevel':mid,'Scale':scale}); s.set(s.out.inputs[2],d.outputs[0]); s.m.displacement_method='BOTH' if true_disp else 'BUMP'
        return s.m
HAZE=None
def sethaze(h):
    global HAZE; HAZE=h
# ---------- meshes ----------
def mesh(name,P,F=None,colr=None,uv=None,rid=None,weld=True,angle=38):
    """P blender coords, triangles F (or soup)."""
    n=len(P)
    if F is None: F=np.arange(n).reshape(-1,3)
    me=bpy.data.meshes.new(name); me.vertices.add(n); me.vertices.foreach_set('co',P.astype('f4').ravel())
    me.loops.add(F.size); me.loops.foreach_set('vertex_index',F.astype('i4').ravel())
    me.polygons.add(len(F)); me.polygons.foreach_set('loop_start',np.arange(0,F.size,F.shape[1],dtype='i4'))
    me.update(calc_edges=True); me.validate()
    nl=len(me.loops)
    if nl!=F.size: # validate dropped faces
        vi=np.zeros(nl,'i4'); me.loops.foreach_get('vertex_index',vi)
    else: vi=F.ravel()
    if colr is not None:
        a=me.color_attributes.new('Col','FLOAT_COLOR','CORNER'); c=np.ones((nl,4),'f4'); c[:,:3]=lin(colr)[vi]; a.data.foreach_set('color',c.ravel())
    if uv is not None:
        u=me.uv_layers.new(name='uv'); u.data.foreach_set('uv',uv[vi].astype('f4').ravel())
    if rid is not None:
        a=me.attributes.new('rid','FLOAT','CORNER'); a.data.foreach_set('value',rid[vi].astype('f4').ravel())
    o=bpy.data.objects.new(name,me); S.collection.objects.link(o)
    if weld:
        import bmesh; b=bmesh.new(); b.from_mesh(me); bmesh.ops.remove_doubles(b,verts=b.verts,dist=1e-4); b.to_mesh(me); b.free()
    me.shade_smooth()
    if angle and angle<180: me.set_sharp_from_angle(angle=math.radians(angle))
    return o
def load(q):
    a=np.fromfile(W+f"m{q['id']}.bin",'f4').reshape(-1,10); P=conv(a[:,:3])
    F=np.fromfile(W+f"m{q['id']}.idx",'u4').reshape(-1,3) if q['idx'] else None
    return P,F,a[:,3:6],a[:,6:8],a[:,8]
def split(P,C=None):
    """connected pieces of a soup, by id column"""
def subd(o,mat,rate=1.,lv=0):
    m=o.modifiers.new('s','SUBSURF'); m.subdivision_type='SIMPLE'; m.levels=0; m.render_levels=lv
    try: m.use_adaptive_subdivision=True; m.adaptive_pixel_size=rate
    except Exception as e:
        o.cycles.use_adaptive_subdivision=True; o.cycles.dicing_rate=rate
def camera(pos,look,fov_v,res,dof=None,f=2.8):
    c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); S.collection.objects.link(o); S.camera=o
    p=Vector((pos[0],-pos[2],pos[1])); l=Vector((look[0],-look[2],look[1])); o.location=p; o.rotation_euler=(l-p).to_track_quat('-Z','Y').to_euler()
    c.sensor_fit='VERTICAL'; c.sensor_height=24; c.angle=math.radians(fov_v); c.clip_end=3000; c.clip_start=.05
    if dof: c.dof.use_dof=True; c.dof.focus_distance=dof; c.dof.aperture_fstop=f
    S.render.resolution_x,S.render.resolution_y=res
    return o
def render(path,spp,exposure=0.,look='AgX - Medium High Contrast'):
    S.render.engine='CYCLES'; c=S.cycles; c.device='CPU'; c.samples=spp; c.use_adaptive_sampling=True; c.adaptive_threshold=.02
    c.use_denoising=True
    try: c.denoiser='OPENIMAGEDENOISE'
    except Exception as e: print('den',e)
    c.max_bounces=7; c.diffuse_bounces=3; c.glossy_bounces=3; c.transmission_bounces=4; c.volume_bounces=0; c.transparent_max_bounces=12; c.sample_clamp_indirect=6; c.caustics_reflective=False; c.caustics_refractive=False
    c.dicing_rate=1.; c.offscreen_dicing_scale=16
    try: c.texture_limit_render='2048'
    except Exception: pass
    S.render.threads_mode='AUTO'; S.view_settings.view_transform='AgX'; S.view_settings.look=look; S.view_settings.exposure=exposure
    S.render.image_settings.file_format='PNG'; S.render.filepath=path; bpy.ops.render.render(write_still=True)
