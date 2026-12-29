import bpy,sys
a=sys.argv[sys.argv.index('--')+1:]
for f in a:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=f)
    print('=====',f)
    for o in bpy.data.objects:
        print(o.type,o.name,'loc',[round(x,3) for x in o.location],'rot',[round(x,3) for x in o.rotation_euler],'scale',[round(x,4) for x in o.scale],'parent',o.parent.name if o.parent else None)
        if o.type=='MESH':
            m=o.data; print('  verts',len(m.vertices),'polys',len(m.polygons),'mats',[x.name for x in m.materials],'uv',[u.name for u in m.uv_layers],'dims',[round(x,3) for x in o.dimensions])
            if m.shape_keys: print('  keys',len(m.shape_keys.key_blocks),[k.name for k in m.shape_keys.key_blocks][:400])
        if o.type=='ARMATURE': print('  bones',len(o.data.bones),[b.name for b in o.data.bones])
    for m in bpy.data.materials: print('  MAT',m.name)
