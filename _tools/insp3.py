import bpy,sys
from mathutils import Vector
R='C:/Users/addu3/Desktop/wizworld/_downloads/rocketbox/'
for n in ['Medical_Male_03','Male_Adult_02','Male_Adult_03']:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=R+n+'/'+n+'_facial.fbx')
    arm=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; me=[o for o in bpy.data.objects if o.type=='MESH'][0]
    arm.animation_data_clear(); 
    for pb in arm.pose.bones: pb.matrix_basis.identity()
    bpy.context.view_layer.update()
    print('==',n,'arm rest?')
    for b in ['Bip01 Pelvis','Bip01 Spine','Bip01 Spine2','Bip01 Neck','Bip01 Head','Bip01 LEye','Bip01 L Clavicle','Bip01 L UpperArm','Bip01 L Forearm','Bip01 L Hand','Bip01 L Thigh','Bip01 L Calf','Bip01 L Foot']:
        bb=arm.data.bones[b]; print('  ',b,[round(x,3) for x in (arm.matrix_world@bb.head_local)],'parent',bb.parent.name if bb.parent else None)
    m=me.data; M=me.matrix_world
    import collections
    for i,mt in enumerate(m.materials):
        fs=[p for p in m.polygons if p.material_index==i]; vs=set(v for p in fs for v in p.vertices)
        zs=[(M@m.vertices[v].co).z for v in vs]; print('  ',mt.name,'faces',len(fs),'z %.3f..%.3f'%(min(zs),max(zs)))
    g=collections.Counter()
    head=[p for p in m.polygons if m.materials[p.material_index].name.endswith('head')]
    for v in set(v for p in head for v in p.vertices):
        for e in m.vertices[v].groups: g[me.vertex_groups[e.group].name]+=e.weight
    print('   head weights',[(k,round(x,1)) for k,x in g.most_common(14)])
    print('   custom normals',m.has_custom_normals,'modifiers',[x.type for x in me.modifiers])
