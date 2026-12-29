import bpy,sys,os,glob,math
from mathutils import Vector
part,parts=[int(x) for x in sys.argv[sys.argv.index('--')+1:][:2]]
S='C:/Users/addu3/Desktop/wizworld/_downloads/polyhaven/'; ids=[i for i in sorted(os.listdir(S)) if os.path.exists(S+i+'/'+i+'.fbx')][part::parts]
for i in ids:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=S+i+'/'+i+'.fbx'); sc=bpy.context.scene; bpy.context.view_layer.update()
    ms=[o for o in bpy.data.objects if o.type=='MESH']; lo=Vector((1e9,)*3); hi=-lo; tr=0; info=[]
    for o in ms:
        t=sum(len(p.vertices)-2 for p in o.data.polygons); tr+=t; a=Vector((1e9,)*3); b=-a
        for c in o.bound_box:
            w=o.matrix_world@Vector(c); a=Vector(map(min,a,w)); b=Vector(map(max,b,w))
        lo=Vector(map(min,lo,a)); hi=Vector(map(max,hi,b)); info.append('%s[%d t, %.2fx%.2fx%.2f, mats %s]'%(o.name,t,*(b-a),','.join(m.name for m in o.data.materials if m)))
    print('PH',i,'size %.2f x %.2f x %.2f'%tuple(hi-lo),'tris',tr,'parts',len(ms),'; '.join(info[:14]))
    tex=glob.glob(S+i+'/**/*.*',recursive=True)
    for m in bpy.data.materials:
        m.use_nodes=True; nt=m.node_tree; nt.nodes.clear(); o=nt.nodes.new('ShaderNodeOutputMaterial'); b=nt.nodes.new('ShaderNodeBsdfPrincipled'); nt.links.new(b.outputs[0],o.inputs[0]); b.inputs['Roughness'].default_value=.8
        d=[x for x in tex if 'diff' in x.lower()]; best=[x for x in d if any(k and k in os.path.basename(x).lower() for k in [m.name.split('.')[0].lower().replace(i,'').strip('_')])] or d
        if best:
            t=nt.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(best[0]); nt.links.new(t.outputs[0],b.inputs['Base Color']); al=[x for x in tex if 'alpha' in x.lower()]; al=[x for x in al if os.path.basename(best[0]).split('_diff')[0] in x] or al
            if al: q=nt.nodes.new('ShaderNodeTexImage'); q.image=bpy.data.images.load(al[0]); q.image.colorspace_settings.name='Non-Color'; nt.links.new(q.outputs[0],b.inputs['Alpha'])
    c=(lo+hi)/2; r=(hi-lo).length/2; cam=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera=cam; cam.data.lens=60; cam.data.clip_end=5000; d=Vector((.6,-1,.42)).normalized(); cam.location=c+d*r*3.5; cam.rotation_euler=(c-cam.location).to_track_quat('-Z','Y').to_euler()
    l=bpy.data.objects.new('s',bpy.data.lights.new('s','SUN')); l.data.energy=4; l.rotation_euler=(.7,.3,.4); sc.collection.objects.link(l); w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.5,.55,.62,1)
    sc.render.engine='BLENDER_EEVEE'; sc.render.resolution_x=sc.render.resolution_y=300; sc.eevee.taa_render_samples=8; sc.view_settings.view_transform='AgX'; sc.render.filepath='C:/Users/addu3/Desktop/wizworld/_tools/out/ph/'+i+'.png'; bpy.ops.render.render(write_still=True)
