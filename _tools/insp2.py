import bpy,sys
a=sys.argv[sys.argv.index('--')+1:]
for f in a:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    if f.endswith('.glb'): bpy.ops.import_scene.gltf(filepath=f)
    else: bpy.ops.import_scene.fbx(filepath=f)
    print('=====',f)
    for o in bpy.data.objects:
        print(o.type,o.name,'dims',[round(x,3) for x in o.dimensions])
        if o.type=='ARMATURE': print('  bones',len(o.data.bones),[b.name for b in o.data.bones])
    print('ACTIONS',[(x.name,round(x.frame_range[0],1),round(x.frame_range[1],1)) for x in bpy.data.actions]); print('fps',bpy.context.scene.render.fps)
