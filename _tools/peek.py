"""Quick clay pictures of stonework, made on the processor inside Blender."""
import math
import numpy as np
def peek(meshes,cams,file,w=960,h=540,samples=10,sun=(50,0,-35),lamps=()):
    """meshes: list of (V,T[,grey]) in Unity axes; cams: list of (eye,look,fov)"""
    import bpy
    from mathutils import Vector
    bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
    for n,m in enumerate(meshes):
        V,T=np.asarray(m[0],float)[:,[0,2,1]],np.asarray(m[1])[:,[0,2,1]]; me=bpy.data.meshes.new('m%d'%n); me.from_pydata(V.tolist(),[],T.tolist()); me.update(); o=bpy.data.objects.new('m%d'%n,me); sc.collection.objects.link(o); g=m[2] if len(m)>2 else (.55,.53,.50); ma=bpy.data.materials.new('c%d'%n); ma.use_nodes=True; ma.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*g,1); ma.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value=.9; me.materials.append(ma)
    l=bpy.data.lights.new('s','SUN'); l.energy=3.2; l.angle=.03; lo=bpy.data.objects.new('s',l); lo.rotation_euler=[math.radians(a) for a in sun]; sc.collection.objects.link(lo); wd=bpy.data.worlds.new('w'); sc.world=wd; wd.use_nodes=True; wd.node_tree.nodes['Background'].inputs[0].default_value=(.45,.55,.7,1); wd.node_tree.nodes['Background'].inputs[1].default_value=.55
    c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); sc.collection.objects.link(co); sc.camera=co; c.clip_end=2000; r=sc.render; r.engine='CYCLES'; sc.cycles.device='CPU'; sc.cycles.samples=samples; sc.cycles.max_bounces=2; sc.cycles.use_denoising=False; r.resolution_x=w; r.resolution_y=h; r.image_settings.file_format='JPEG'; r.image_settings.quality=88; out=[]
    for (x,y,z),pw in lamps: q=bpy.data.lights.new('p','POINT'); q.energy=pw; q.shadow_soft_size=.25; qo=bpy.data.objects.new('p',q); qo.location=(x,z,y); sc.collection.objects.link(qo)
    for i,(e,t,f) in enumerate(cams):
        e=Vector((e[0],e[2],e[1])); t=Vector((t[0],t[2],t[1])); co.location=e; co.rotation_euler=(t-e).to_track_quat('-Z','Y').to_euler(); c.sensor_fit='VERTICAL'; c.angle=math.radians(f); r.filepath='%s_%d.jpg'%(file,i); bpy.ops.render.render(write_still=True); out.append(r.filepath)
    return out
