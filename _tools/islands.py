import bpy,sys,bmesh
from mathutils import Vector
R='C:/Users/addu3/Desktop/wizworld/_downloads/rocketbox/'
for n in ['Medical_Male_03','Male_Adult_03','Male_Adult_02']:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=R+n+'/'+n+'_facial.fbx')
    me=[o for o in bpy.data.objects if o.type=='MESH'][0]; arm=me.parent; arm.animation_data_clear()
    for pb in arm.pose.bones: pb.matrix_basis.identity()
    bpy.context.view_layer.update(); M=me.matrix_world.copy()
    bm=bmesh.new(); bm.from_mesh(me.data); uv=bm.loops.layers.uv.active; seen=set(); print('==',n)
    for f in bm.faces:
        if f.index in seen: continue
        st=[f]; seen.add(f.index); isl=[]
        while st:
            x=st.pop(); isl.append(x)
            for v in x.verts:
                for g in v.link_faces:
                    if g.index not in seen: seen.add(g.index); st.append(g)
        us=[l[uv].uv for x in isl for l in x.loops]; ps=[M@v.co for x in isl for v in x.verts]
        print(' faces %4d mat %s uv x %.3f-%.3f y %.3f-%.3f  pos x %.3f..%.3f y %.3f..%.3f z %.3f..%.3f'%(len(isl),me.data.materials[isl[0].material_index].name[5:],min(u.x for u in us),max(u.x for u in us),1-max(u.y for u in us),1-min(u.y for u in us),min(p.x for p in ps),max(p.x for p in ps),min(p.y for p in ps),max(p.y for p in ps),min(p.z for p in ps),max(p.z for p in ps)))
