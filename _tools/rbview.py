import bpy,sys,math,os
from mathutils import Vector
a=sys.argv[sys.argv.index('--')+1:]
out=a[0]; names=a[1:]
R='C:/Users/addu3/Desktop/wizworld/_downloads/rocketbox/'
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
def mat_setup(m,folder):
    n=m.name.split('.')[0]; m.use_nodes=True; nt=m.node_tree; nt.nodes.clear()
    o=nt.nodes.new('ShaderNodeOutputMaterial'); b=nt.nodes.new('ShaderNodeBsdfPrincipled'); nt.links.new(b.outputs[0],o.inputs[0])
    def tex(suf,cs):
        p=R+folder+'/'+n+'_'+suf+'.tga'
        if not os.path.exists(p): return None
        t=nt.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(p,check_existing=True); t.image.colorspace_settings.name=cs; return t
    c=tex('color','sRGB')
    if c:
        nt.links.new(c.outputs[0],b.inputs['Base Color'])
        if 'opacity' in n: nt.links.new(c.outputs[1],b.inputs['Alpha'])
    nm=tex('normal','Non-Color')
    if nm:
        k=nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(nm.outputs[0],k.inputs['Color']); nt.links.new(k.outputs[0],b.inputs['Normal'])
    b.inputs['Roughness'].default_value=.55 if 'head' in n else .75
x=0
for nme in names:
    before=set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=R+nme+'/'+nme+'_facial.fbx')
    new=[o for o in bpy.data.objects if o not in before]
    for o in new:
        if o.type=='MESH':
            for m in o.data.materials: mat_setup(m,nme)
            for p in o.data.polygons: p.use_smooth=True
        if o.type=='ARMATURE':
            o.animation_data_clear()
        if o.parent is None: o.location.x=x
    x+=1.5
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.35,.4,.5,1); w.node_tree.nodes['Background'].inputs[1].default_value=.6
def light(loc,e,s,col=(1,1,1)):
    l=bpy.data.lights.new('l','AREA'); l.energy=e; l.size=s; l.color=col; o=bpy.data.objects.new('l',l); sc.collection.objects.link(o); o.location=loc; o.rotation_euler=(Vector(((len(names)-1)/2,0,1.2))-Vector(loc)).to_track_quat('-Z','Y').to_euler()
light((-2.5,-3,3.5),350,1.5,(1,.93,.82)); light((3.5,2.5,2.5),300,1.5,(.75,.85,1))
cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); sc.collection.objects.link(co); sc.camera=co
sc.render.engine='BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform='AgX'
def shot(name,loc,tgt,lens,rx,ry):
    co.location=loc; co.rotation_euler=(Vector(tgt)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens
    sc.render.resolution_x=rx; sc.render.resolution_y=ry; sc.render.filepath=out+'_'+name+'.png'; bpy.ops.render.render(write_still=True)
mid=(len(names)-1)/2*1.5
shot('full',(mid,-4.6,1.3),(mid,0,.95),50,1500,1000)
for i,n in enumerate(names): shot('face%d'%i,(i*1.5+.25,-1.1,1.72),(i*1.5,0,1.63),60,700,800)
shot('back',(mid,4.6,1.3),(mid,0,.95),50,1500,1000)
