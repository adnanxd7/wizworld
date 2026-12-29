"""sky.py : puffy clouds, toy mountains, the ruins"""
from lib import *
def cloudmesh(seed,flat=.55,vox=.10):
    random.seed(seed); L=[]
    for i in range(15): a=random.random()*6.28; r=random.random()**.6; s=lerp(.62,.26,r)*random.uniform(.8,1.2); L.append(blob((s,s,s*.95),None,loc=(math.cos(a)*r*1.25,math.sin(a)*r*.75,s*.55+random.uniform(0,.25)*(1-r)),n=2,k=3))
    bpy.context.view_layer.update(); o=fuse(L,vox,cloudpaint(),'cloud',smooth=3); 
    for v in o.data.vertices:
        if v.co.z<0: v.co.z*=.3
    return o
_c=[None]
def cloudpaint():
    if not _c[0]: _c[0]=paint('cloudp',(.93,.93,.97),.9,top=(1,.97,.93),under=(.62,.62,.86)); _c[0].node_tree.nodes['Principled BSDF'].inputs['Subsurface Scale'].default_value=.5
    return _c[0]
def copy(o,loc,sc,rot=0): c=D.objects.new(o.name,o.data); c.location=loc; c.scale=sc if hasattr(sc,'__len__') else (sc,)*3; c.rotation_euler=(0,0,rot); return link(c)
def mountain(seed,snow=True):
    random.seed(seed); vs,fs=ico(6); off=V((seed*7.3,seed*3.1,0)); o=[]
    for p in vs:
        z=max(p.z,-.1); r=1-.0*z; h=max(0,1-math.hypot(p.x,p.y))**.85 if p.z>0 else 0; q=V((p.x,p.y,h*1.35)); n=noise.fractal(V((p.x*1.6,p.y*1.6,h))+off,1,2,4); rid=1-abs(noise.noise(V((p.x*2.3,p.y*2.3,h*.7))+off))*2; q+=V((p.x,p.y,.7))*(.20*n+.16*rid*(1-h*.4)); q.z=lerp(q.z,round(q.z*7)/7,.35); o.append(q)
    m=D.materials.get('rock') or rock(); return mesh('mount',o,fs,m)
def rock(name='rock',a=(.17,.13,.24),snowline=.42):
    m=paint(name,a,.8,top=(.33,.27,.36),under=(.08,.05,.15)); n=m.node_tree.nodes; l=m.node_tree.links; p=n['Principled BSDF']; src=p.inputs['Base Color'].links[0].from_socket; g=n.new('ShaderNodeNewGeometry'); s=n.new('ShaderNodeSeparateXYZ'); l.new(g.outputs['Normal'],s.inputs[0]); tc=n.new('ShaderNodeTexCoord'); o=n.new('ShaderNodeSeparateXYZ'); l.new(tc.outputs['Object'],o.inputs[0]); a1=n.new('ShaderNodeMapRange'); a1.inputs[1].default_value=.52; a1.inputs[2].default_value=.60; l.new(s.outputs[2],a1.inputs[0]); a2=n.new('ShaderNodeMapRange'); a2.inputs[1].default_value=snowline; a2.inputs[2].default_value=snowline+.10; l.new(o.outputs[2],a2.inputs[0]); mu=n.new('ShaderNodeMath'); mu.operation='MULTIPLY'; l.new(a1.outputs[0],mu.inputs[0]); l.new(a2.outputs[0],mu.inputs[1]); x=n.new('ShaderNodeMix'); x.data_type='RGBA'; x.inputs[7].default_value=(.92,.95,1,1); l.new(mu.outputs[0],x.inputs[0]); l.new(src,x.inputs[6]); l.new(x.outputs[2],p.inputs['Base Color']); return m
def stage(seed=1):
    """a cloud sea with mountains; +Y is where they come from"""
    random.seed(seed); C=[cloudmesh(i) for i in range(4)]
    for c in C: c.location=(0,0,-900)
    st=random.getstate()
    for y in range(-130,330,13):
        for x in range(-150,151,19): copy(random.choice(C),(x+random.uniform(-7,7),y+random.uniform(-5,5),-17+random.uniform(-2,2)+abs(x)*.012),V((13,12,random.uniform(5,9))),random.random()*6.28)
    M=[mountain(i) for i in range(3)]
    for m in M: m.location=(0,0,-900)
    for i,(x,y,s,h) in enumerate(((-75,120,46,44),(85,170,58,58),(-120,240,70,74),(30,330,75,66),(125,60,44,40),(-105,20,42,46),(160,280,80,85),(-45,420,90,90))): copy(M[i%3],(x,y,-22),(s,s,h),i*1.7)
    for i in range(9): copy(C[i%4],(random.uniform(-90,90),random.uniform(-40,260),random.uniform(9,30)),random.uniform(3,7),random.random()*6)
    return C
