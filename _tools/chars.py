# Builds the student and the professor from the MIT-licensed Rocketbox bodies
import bpy,sys,bmesh,math,os,random
import numpy as np
from mathutils import Vector,Matrix
from mathutils.bvhtree import BVHTree
R='C:/Users/addu3/Desktop/wizworld/_downloads/rocketbox/'
OUT='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Characters/'; T=OUT+'Textures/'
KEEP=['AA_VI_%02d'%i for i in range(15)]+['AK_01','AK_02','AK_03','AK_04','AK_05','AK_07','AK_08','AK_09','AK_10','AK_11','AK_12','AK_13','AK_14','AK_15','AK_16','AK_17','AK_18','AK_19','AK_20','AK_21','AK_22','AK_25','AK_30','AK_31','AK_36','AK_37','AK_44','AK_45','AK_46','AK_47','AK_50','AK_51']
def load(n):
    before=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=R+n+'/'+n+'_facial.fbx')
    new=[o for o in bpy.data.objects if o not in before]; arm=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]
    arm.animation_data_clear(); me.animation_data_clear()
    if me.data.shape_keys: me.data.shape_keys.animation_data_clear()
    for pb in arm.pose.bones: pb.matrix_basis.identity()
    for k in list(me.data.shape_keys.key_blocks)[1:]:
        if not any(k.name.startswith(x) for x in KEEP): me.shape_key_remove(k)
    for k in me.data.shape_keys.key_blocks: k.value=0
    me.active_shape_key_index=0; me.show_only_shape_key=False
    return arm,me
def sel(*o):
    bpy.ops.object.select_all(action='DESELECT')
    for x in o: x.select_set(True)
    bpy.context.view_layer.objects.active=o[0]
def cut(me,drop):
    """delete faces for which drop(face, material name, island uv box, seen centres) is true"""
    bm=bmesh.new(); bm.from_mesh(me.data); uv=bm.loops.layers.uv.active; bm.faces.ensure_lookup_table(); isl={}; seen=set()
    for f in bm.faces:
        if f.index in seen: continue
        st=[f]; seen.add(f.index); L=[]
        while st:
            x=st.pop(); L.append(x)
            for v in x.verts:
                for g in v.link_faces:
                    if g.index not in seen: seen.add(g.index); st.append(g)
        us=[l[uv].uv for x in L for l in x.loops]; box=(min(u.x for u in us),max(u.x for u in us),1-max(u.y for u in us),1-min(u.y for u in us),len(L))
        for x in L: isl[x.index]=box
    dup=set(); dead=[]
    for f in bm.faces:
        mn=me.data.materials[f.material_index].name; c=f.calc_center_median(); key=(mn,round(c.x,2),round(c.y,2),round(c.z,2),round(f.calc_area(),2))
        if drop(mn,isl[f.index]): dead.append(f)
        elif 'opacity' in mn:
            if key in dup: dead.append(f)
            dup.add(key)
    bmesh.ops.delete(bm,geom=dead,context='FACES'); 
    loose=[v for v in bm.verts if not v.link_faces]; bmesh.ops.delete(bm,geom=loose,context='VERTS'); bm.to_mesh(me.data); bm.free(); me.data.update()
def rig(arm,me,name):
    # thighs under the pelvis and collar bones under the chest, as Unity's human rig expects
    sel(arm); bpy.ops.object.mode_set(mode='EDIT'); eb=arm.data.edit_bones
    for s in 'LR':
        eb['Bip01 %s Thigh'%s].use_connect=False; eb['Bip01 %s Thigh'%s].parent=eb['Bip01 Pelvis']; eb['Bip01 %s Clavicle'%s].use_connect=False; eb['Bip01 %s Clavicle'%s].parent=eb['Bip01 Spine2']
    bpy.ops.object.mode_set(mode='OBJECT')
    mw=me.matrix_world.copy(); me.parent=None; me.matrix_world=mw; me.modifiers.clear()
    sel(arm); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); sel(me); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    arm.name=arm.data.name='Rig'; me.name=me.data.name=name; bind(me,arm)
def bind(o,arm):
    m=o.modifiers.new('Armature','ARMATURE'); m.object=arm; o.parent=arm
def img(p,cs): i=bpy.data.images.load(p,check_existing=True); i.colorspace_settings.name=cs; return i
def mat(name,color,normal=None,mask=None,alpha=False,rough=.7,col=(1,1,1,1)):
    m=bpy.data.materials.get(name) or bpy.data.materials.new(name); m.use_nodes=True; nt=m.node_tree; nt.nodes.clear()
    o=nt.nodes.new('ShaderNodeOutputMaterial'); b=nt.nodes.new('ShaderNodeBsdfPrincipled'); nt.links.new(b.outputs[0],o.inputs[0]); b.inputs['Roughness'].default_value=rough; b.inputs['Base Color'].default_value=col
    def tx(p,cs): t=nt.nodes.new('ShaderNodeTexImage'); t.image=img(p,cs); return t
    if color:
        c=tx(T+color,'sRGB'); nt.links.new(c.outputs[0],b.inputs['Base Color'])
        if alpha: nt.links.new(c.outputs[1],b.inputs['Alpha'])
    if normal: k=nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(tx(T+normal,'Non-Color').outputs[0],k.inputs['Color']); nt.links.new(k.outputs[0],b.inputs['Normal'])
    if mask:
        s=tx(T+mask,'Non-Color'); iv=nt.nodes.new('ShaderNodeMath'); iv.operation='SUBTRACT'; iv.inputs[0].default_value=1; nt.links.new(s.outputs[1],iv.inputs[1]); nt.links.new(iv.outputs[0],b.inputs['Roughness'])
        sp=nt.nodes.new('ShaderNodeSeparateColor'); nt.links.new(s.outputs[0],sp.inputs[0]); nt.links.new(sp.outputs[0],b.inputs['Metallic'])
    return m
def rename_mats(me,mp):
    for i,m in enumerate(me.data.materials):
        for k,v in mp.items():
            if k in m.name: me.data.materials[i]=v
def weight_from(o,src,arm,only=None,smooth=0):
    """copy skin weights from the nearest point of the body. only='torso' ignores arms, hands and legs"""
    vs=[v.co.copy() for v in src.data.vertices]; src.data.calc_loop_triangles(); names=[g.name for g in src.vertex_groups]
    limb=lambda n: any(k in n for k in ('UpperArm','Forearm','Hand','Finger','Thigh','Calf','Foot','Toe','Twist'))
    W=[{names[g.group]:g.weight for g in v.groups} for v in src.data.vertices]
    tris=[tuple(t.vertices) for t in src.data.loop_triangles]
    if only=='torso': tris=[t for t in tris if max(sum(q for k,q in W[i].items() if limb(k)) for i in t)<.45]
    bvh=BVHTree.FromPolygons(vs,tris)
    from mathutils.interpolate import poly_3d_calc
    R=[]
    for v in o.data.vertices:
        p,n,i,d=bvh.find_nearest(v.co); t=tris[i]; w=poly_3d_calc([vs[k] for k in t],p); acc={}
        for k,q in zip(t,w):
            for g,x in W[k].items():
                if not(only=='torso' and limb(g)): acc[g]=acc.get(g,0)+x*q
        z=sum(acc.values()) or 1; R.append({k:x/z for k,x in acc.items()})
    if smooth:
        nb=[[] for _ in R]
        for e in o.data.edges: a,b=e.vertices; nb[a].append(b); nb[b].append(a)
        for _ in range(smooth):
            N=[]
            for i,r in enumerate(R):
                acc={k:x*.5 for k,x in r.items()}
                for j in nb[i]:
                    for k,x in R[j].items(): acc[k]=acc.get(k,0)+x*.5/max(len(nb[i]),1)
                N.append(acc)
            R=N
    for i,acc in enumerate(R):
        top=sorted(acc.items(),key=lambda e:-e[1])[:4]; z=sum(q for _,q in top) or 1
        for k,q in top:
            if q>.01: (o.vertex_groups.get(k) or o.vertex_groups.new(name=k)).add([i],q/z,'REPLACE')
def newobj(name,verts,faces,uvs=None,mat=None,smooth=True):
    m=bpy.data.meshes.new(name); m.from_pydata([tuple(v) for v in verts],[],faces); 
    if uvs is not None:
        l=m.uv_layers.new(name='UVMap')
        for p in m.polygons:
            for li,vi in zip(p.loop_indices,p.vertices): l.data[li].uv=uvs[vi]
    for p in m.polygons: p.use_smooth=smooth
    o=bpy.data.objects.new(name,m); bpy.context.scene.collection.objects.link(o)
    if mat: m.materials.append(mat)
    m.update(); return o
def band(body,o0,axis_u,axis_v,nrm,width,off,n=96,name='Strap',mt=None,smooth=3,thick=.0035,rmax=.6):
    """a strap that hugs the body: casts rays inwards in the plane (u,v), at both strap edges"""
    body.data.calc_loop_triangles(); bvh=BVHTree.FromPolygons([v.co.copy() for v in body.data.vertices],[tuple(t.vertices) for t in body.data.loop_triangles])
    rows=[]
    ks=(-.5,-.17,.17,.5)
    for s in ks:
        rr=[]
        for i in range(n):
            a=2*math.pi*i/n; d=axis_u*math.cos(a)+axis_v*math.sin(a); o=o0+nrm*(s*width)+d*rmax; h=bvh.ray_cast(o,-d,rmax); rr.append((h[0]-(o0+nrm*(s*width))).length if h[0] else None)
        ok=[r for r in rr if r]; rr=[r if r else sum(ok)/len(ok) for r in rr]; rows.append(np.array(rr))
    rows=np.array(rows); 
    m=rows.max(0); k=np.ones(5)/5
    for _ in range(smooth):
        e=np.concatenate([m[-4:],m,m[:4]]); mx=np.array([e[i+2:i+7].max() for i in range(n)]); e=np.concatenate([mx[-2:],mx,mx[:2]]); m=np.convolve(e,k,'valid')
    rows=np.maximum(rows*.25+m*.75,rows+.001)
    V=[];F=[];U=[]; nk=len(ks); per=0
    P=[[o0+nrm*(s*width)+(axis_u*math.cos(2*math.pi*i/n)+axis_v*math.sin(2*math.pi*i/n))*(rows[j][i]+off) for j,s in enumerate(ks)] for i in range(n)]
    acc=0
    for i in range(n+1):
        for j in range(nk): V.append(P[i%n][j]); U.append(((ks[j]+.5),acc))
        if i<n: acc+=(P[(i+1)%n][1]-P[i][1]).length/width
    for i in range(n):
        for j in range(nk-1): a=i*nk+j; F.append((a,a+1,a+1+nk,a+nk))
    o=newobj(name,V,F,U,mt); md=o.modifiers.new('s','SOLIDIFY'); md.thickness=thick; md.offset=1; sel(o); bpy.ops.object.modifier_apply(modifier='s'); 
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT')
    return o
def bevelbox(name,size,loc,bev,seg,mt,rot=None):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1); 
    for v in bm.verts: v.co=Vector((v.co.x*size[0],v.co.y*size[1],v.co.z*size[2]))
    bmesh.ops.bevel(bm,geom=bm.edges[:],offset=bev,segments=seg,affect='EDGES',profile=.6); m=bpy.data.meshes.new(name); bm.to_mesh(m); bm.free(); o=bpy.data.objects.new(name,m); bpy.context.scene.collection.objects.link(o); m.materials.append(mt)
    for p in m.polygons: p.use_smooth=True
    if rot: m.transform(rot)
    m.transform(Matrix.Translation(loc)); return o
def preview(path,shots,rx=760,ry=1000):
    sc=bpy.context.scene; w=bpy.data.worlds.get('w') or bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.35,.4,.5,1); w.node_tree.nodes['Background'].inputs[1].default_value=.7
    for loc,e,c in [((-2.5,-3,3.2),320,(1,.93,.82)),((2.5,3,2.8),320,(.8,.88,1)),((-2,3.2,2.4),200,(1,.9,.8))]:
        l=bpy.data.lights.new('l','AREA'); l.energy=e; l.size=1.4; l.color=c; o=bpy.data.objects.new('l',l); sc.collection.objects.link(o); o.location=loc; o.rotation_euler=(Vector((0,0,1.2))-Vector(loc)).to_track_quat('-Z','Y').to_euler()
    cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); sc.collection.objects.link(co); sc.camera=co; sc.render.engine='BLENDER_EEVEE'; sc.view_settings.view_transform='AgX'; sc.render.resolution_x=rx; sc.render.resolution_y=ry
    for i,(loc,tgt,lens) in enumerate(shots):
        co.location=loc; co.rotation_euler=(Vector(tgt)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens; sc.render.filepath=path+'_%d.png'%i; bpy.ops.render.render(write_still=True)
def export(path,objs):
    sel(*objs); bpy.ops.export_scene.fbx(filepath=path,use_selection=True,apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim=False,mesh_smooth_type='OFF',use_tspace=False,armature_nodetype='NULL',use_mesh_modifiers=False,path_mode='STRIP',colors_type='LINEAR')
