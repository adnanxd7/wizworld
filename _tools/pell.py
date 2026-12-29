# Mr. Pell, the third traveller
import sys; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
from chars import *
bpy.ops.wm.read_factory_settings(use_empty=True)
arm,body=load('Gardener_Male_01'); cut(body,lambda m,b:False); rig(arm,body,'Pell_Body')
mB=mat('Pell_Body','Pell_Body_Color.png','Pell_Body_Normal.png','Pell_Body_Mask.png'); mH=mat('Pell_Head','Pell_Head_Color.png','Pell_Head_Normal.png','Pell_Head_Mask.png'); mO=mat('Pell_Hair','Pell_Hair_Color.png',alpha=True)
rename_mats(body,{'m106_body':mB,'m106_head':mH,'m106_opacity':mO}); sel(body); bpy.ops.object.material_slot_remove_unused(); bm=bmesh.new(); bm.from_mesh(body.data); hi=[f for f in bm.faces if body.data.materials[f.material_index].name=='Pell_Hair']; zs=sorted(f.calc_center_median().z for f in hi); print('hair faces',len(hi),'z',zs[0],zs[len(zs)//2],zs[-1]); eye=arm.data.bones['Bip01 LEye'].head_local.z if 'Bip01 LEye' in arm.data.bones else 1.66
bmesh.ops.delete(bm,geom=[f for f in hi if f.calc_center_median().z>eye+.035],context='FACES'); bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS'); bm.to_mesh(body.data); bm.free(); body.data.update()   # the hair painted on the head is enough; keeps the lashes
print([m.name for m in body.data.materials],len(body.data.polygons),'shapes',len(body.data.shape_keys.key_blocks))
# ---- real hands instead of the painted gloves: the professor's, set on Mr. Pell's own bones, below longer sleeves
def handfaces(me,top):
    names=[g.name for g in me.vertex_groups]; uv=me.data.uv_layers.active.data; lead=[max(((names[g.group],g.weight) for g in v.groups),key=lambda e:e[1],default=('',0))[0] for v in me.data.vertices]
    return [p.index for p in me.data.polygons if all(any(k in lead[v] for k in ('Hand','Finger','Forearm','ForeTwist')) for v in p.vertices) and all(1-uv[l].uv.y>top for l in p.loop_indices)]
a2,b2=load('Male_Adult_03'); rig(a2,b2,'Hands_Source'); keep=set(handfaces(b2,.831)); print('hand faces',len(keep))
b2.shape_key_clear() if b2.data.shape_keys else None
names=[g.name for g in b2.vertex_groups]; turn={n:arm.data.bones[n].matrix_local@a2.data.bones[n].matrix_local.inverted() for n in names if n in arm.data.bones and n in a2.data.bones}
for v in b2.data.vertices:
    g=[(names[x.group],x.weight) for x in v.groups if names[x.group] in turn]; z=sum(w for _,w in g)
    if z>0: c=v.co.copy(); v.co=sum(((turn[n]@c)*(w/z) for n,w in g),Vector((0,0,0)))
mP=mat('Professor_Body','Professor_Body_Color.png','Professor_Body_Normal.png','Professor_Body_Mask.png'); b2.data.materials.clear(); b2.data.materials.append(mP)
bm=bmesh.new(); bm.from_mesh(b2.data); bm.faces.ensure_lookup_table(); bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.index not in keep],context='FACES'); bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS')
for f in bm.faces: f.material_index=0; f.smooth=True
bm.to_mesh(b2.data); bm.free(); b2.data.update(); b2.modifiers.clear(); b2.parent=None; b2.name=b2.data.name='Pell_Hands'
def along(p,s):          # 0 at the elbow, 1 at the wrist, and how far from the bone
    e=arm.data.bones['Bip01 %s Forearm'%s].head_local; w=arm.data.bones['Bip01 %s Hand'%s].head_local; d=w-e; t=(p-e).dot(d)/d.length_squared; return t,(p-e-d*t).length
side=lambda p:'L' if (p-arm.data.bones['Bip01 L Hand'].head_local).length<(p-arm.data.bones['Bip01 R Hand'].head_local).length else 'R'
cuff={s:min(along(v.co,s)[0] for v in b2.data.vertices if side(v.co)==s) for s in 'LR'}; print('shirt cuff starts',cuff)
def spoke(p,s): e=arm.data.bones['Bip01 %s Forearm'%s].head_local; d=arm.data.bones['Bip01 %s Hand'%s].head_local-e; return (p-e-d*((p-e).dot(d)/d.length_squared))
shirt={s:[spoke(v.co,s) for v in b2.data.vertices if side(v.co)==s and along(v.co,s)[0]<cuff[s]+.09] for s in 'LR'}
def under(s,o): return max([q.dot(o.normalized()) for q in shirt[s] if q.normalized().dot(o.normalized())>.8] or [0])      # how far the shirt cuff reaches in this direction
gone=set(handfaces(body,.800)); print('glove faces',len(gone)); bm=bmesh.new(); bm.from_mesh(body.data); bm.faces.ensure_lookup_table(); bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.index in gone],context='FACES'); bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS')
rim=[e for e in bm.edges if e.is_boundary and all(along(v.co,side(v.co))[0]>.3 and along(v.co,side(v.co))[1]<.14 for v in e.verts)]; print('sleeve rim',len(rim),sorted({round(along(v.co,side(v.co))[0],2) for e in rim for v in e.verts})[:12])
shapes=list(bm.verts.layers.shape.values())
def grow(edges,want,rad):          # a new ring of cloth: moved along the arm to `want`, at radius `rad`
    r=bmesh.ops.extrude_edge_only(bm,edges=edges)['geom']; vs=[g for g in r if isinstance(g,bmesh.types.BMVert)]
    for v in vs:
        s=side(v.co); e=arm.data.bones['Bip01 %s Forearm'%s].head_local; d=arm.data.bones['Bip01 %s Hand'%s].head_local-e; t=(v.co-e).dot(d)/d.length_squared; o=v.co-e-d*t; v.co=e+d*want(s,t)+o.normalized()*rad(s,o)
        for l in shapes: v[l]=v.co
    for f in {f for g in r if isinstance(g,bmesh.types.BMEdge) for f in g.link_faces}: f.smooth=True
    return [g for g in r if isinstance(g,bmesh.types.BMEdge)]
uvl=bm.loops.layers.uv.active; seen=set(bm.faces); fit=lambda s,o,k,m:max(o.length*k,under(s,o)+m)
rim=grow(rim,lambda s,t:cuff[s]+.012,lambda s,o:fit(s,o,1.015,.0025)); rim=grow(rim,lambda s,t:cuff[s]+.048,lambda s,o:fit(s,o,1.0,.0025)); rim=grow(rim,lambda s,t:t+.003,lambda s,o:o.length-.0022); rim=grow(rim,lambda s,t:t-.05,lambda s,o:o.length-.0012)
for f in bm.faces:
    if f not in seen:
        for l in f.loops: l[uvl].uv.y+=.016          # the cloth of the sleeve, not its dark hem
bm.normal_update(); bm.to_mesh(body.data); bm.free(); body.data.update(); bind(b2,arm); bpy.data.objects.remove(a2)
for o in (b2,):
    sel(o); bpy.ops.object.shade_smooth()
mW=mat('Pell_Scarf',None,rough=.95,col=(.11,.020,.022,1))
body.data.calc_loop_triangles(); bvh=BVHTree.FromPolygons([v.co.copy() for v in body.data.vertices],[tuple(t.vertices) for t in body.data.loop_triangles])
def tube(path,wid,thk,mt,name,seg=22,wr=.0,closed=False,fold=6,seed=0):
    """a soft, folded band of cloth swept along a path; path items are (point, outward normal)"""
    rng=np.random.default_rng(seed); n=len(path); V=[];F=[];U=[]; ph=rng.uniform(0,6.28,8); L=0
    for i,(p,nn) in enumerate(path):
        a=path[(i-1)%n if closed else max(i-1,0)][0]; c=path[(i+1)%n if closed else min(i+1,n-1)][0]; t=(c-a).normalized(); o=(nn-t*t.dot(nn)).normalized(); s=t.cross(o)
        w=wid(i/(n-1)) if callable(wid) else wid; h=thk(i/(n-1)) if callable(thk) else thk
        if i: L+=(p-path[i-1][0]).length
        for j in range(seg):
            b=2*math.pi*j/seg; x=math.cos(b); y=math.sin(b); sx=abs(x)**.75*math.copysign(1,x); sy=abs(y)**.8*math.copysign(1,y)
            r=1+wr*(math.sin(fold*sx*2.2+ph[0]+3.1*math.sin(i/n*6.28*2+ph[1]))*.5+.5*math.sin(fold*1.7*sx+ph[2]-i/n*19))*(1 if y>0 else .3)
            V.append(p+s*(sx*w/2)+o*(sy*h/2*r)); U.append((j/seg*2,L*8))
    m=n if closed else n-1
    for i in range(m):
        for j in range(seg): F.append((i*seg+j,i*seg+(j+1)%seg,((i+1)%n)*seg+(j+1)%seg,((i+1)%n)*seg+j))
    if not closed: F.append(tuple(range(seg-1,-1,-1))); F.append(tuple((n-1)*seg+j for j in range(seg)))
    o=newobj(name,V,F,U,mt); sel(o); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT'); return o
# scarf: two loose loops round the neck and two ends hanging down the chest
def loop(rad,z0,tilt,phase,n=54,squash=(1,1)):
    P=[]
    for i in range(n):
        a=2*math.pi*i/n; z=z0+tilt*math.cos(a+phase)+.004*math.sin(a*3+phase); d=Vector((math.sin(a),math.cos(a),0)); rs=[]
        for dz in (-.028,-.014,0,.014,.028):
            h=bvh.ray_cast(Vector((0,.018,z+dz))+d*.17,-d,.17); rs.append(.17-(h[3] if h[0] else .09))
        P.append([d,z,max(rs+[.070])])
    r=np.array([p[2] for p in P])
    for _ in range(3): r=np.maximum(r,(np.roll(r,1)+np.roll(r,-1))/2)
    for _ in range(4): r=(np.roll(r,1)+r*2+np.roll(r,-1))/4+.0006
    return [(Vector((0,.018,p[1]))+p[0]*(min(q,.128)+rad),(p[0]+Vector((0,0,.35))).normalized()) for p,q in zip(P,r)]
sc=[tube(loop(.012,1.500,.020,0),.062,.034,mW,'s1',wr=.22,closed=True,seed=3),tube(loop(.016,1.472,.026,.4),.058,.034,mW,'s2',wr=.25,closed=True,seed=7)]
sel(*sc); bpy.ops.object.join(); scarf=bpy.context.object; scarf.name=scarf.data.name='Pell_Scarf'; weight_from(scarf,body,arm)
# keep the scarf steady: chest bones only, no jaw or collar-bone pull
def only(o,allow,fallback):
    names=[g.name for g in o.vertex_groups]
    for v in o.data.vertices:
        g=[(names[x.group],x.weight) for x in v.groups]; keep={n:w for n,w in g if n in allow}; s=sum(keep.values())
        for n,w in g: o.vertex_groups[n].remove([v.index])
        if s<.15: keep={fallback:1}; s=1
        for n,w in keep.items(): (o.vertex_groups.get(n) or o.vertex_groups.new(name=n)).add([v.index],w/s,'REPLACE')
only(scarf,('Bip01 Spine1','Bip01 Spine2','Bip01 Neck','Bip01 Spine'),'Bip01 Spine2')
for v in scarf.data.vertices:
    if v.co.z>1.47:
        k=min(1,(v.co.z-1.47)/.07)*.6
        for g in scarf.vertex_groups: g.remove([v.index])
        scarf.vertex_groups['Bip01 Spine2'].add([v.index],1-k,'REPLACE'); (scarf.vertex_groups.get('Bip01 Neck') or scarf.vertex_groups.new(name='Bip01 Neck')).add([v.index],k,'REPLACE')
bind(scarf,arm)
export((sys.argv[sys.argv.index('--')+1] if '--' in sys.argv and len(sys.argv)>sys.argv.index('--')+1 else OUT)+'Pell.fbx',[arm,body,b2,scarf])
preview('C:/Users/addu3/Desktop/wizworld/_tools/out/pl',[((1.0,-3.0,1.45),(0,0,.95),52)]+[(tuple(arm.data.bones['Bip01 %s Hand'%s].head_local+Vector(o)),tuple(arm.data.bones['Bip01 %s Hand'%s].head_local),60) for s,o in (('L',(.25,-.55,.25)),('L',(.1,.5,.3)),('R',(-.25,-.55,.25)))],560,560)
