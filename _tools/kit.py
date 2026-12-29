"""Shared modelling helpers (runs inside Blender). Models are built in Blender axes: x right, y forward, z up; amesh turns them into Unity axes."""
import bpy,bmesh,math,random,sys
import numpy as np
sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
from mathutils import Vector,Matrix,Euler,noise
from mathutils.bvhtree import BVHTree
import amesh
ART='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
MATS={}
def slot(n):
    m=bpy.data.materials.get(n) or bpy.data.materials.new(n); return m
def clean(): bpy.ops.wm.read_factory_settings(use_empty=True)
def obj(name,bm,mat=None):
    m=bpy.data.meshes.new(name); bm.to_mesh(m); bm.free(); o=bpy.data.objects.new(name,m); bpy.context.scene.collection.objects.link(o)
    if mat: m.materials.append(slot(mat))
    return o
def lathe(profile,seg=24,mat=None,name='lathe',twist=0,bend=None,flute=0,flutes=0,fz=(0,1)):
    """profile: list of (radius, z). flutes: carved grooves between heights fz"""
    bm=bmesh.new(); rows=[]
    for r,z in profile:
        row=[]
        for i in range(seg):
            a=2*math.pi*i/seg+twist*z; rr=r
            if flutes and fz[0]<z<fz[1]: rr=r*(1-flute*(.5+.5*math.cos(a*flutes)))
            p=Vector((rr*math.cos(a),rr*math.sin(a),z)); row.append(bm.verts.new(bend(p) if bend else p))
        rows.append(row)
    for a,b in zip(rows,rows[1:]):
        for i in range(seg):
            try: bm.faces.new((a[i],a[(i+1)%seg],b[(i+1)%seg],b[i]))
            except ValueError: pass
    for row,rev in ((rows[0],True),(rows[-1],False)):
        try: bm.faces.new(row[::-1] if rev else row)
        except ValueError: pass
    bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=1e-5); bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
    return obj(name,bm,mat)
def box(sx,sy,sz,loc=(0,0,0),rot=None,mat=None,name='box',bev=0,seg=2):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1); 
    for v in bm.verts: v.co=Vector((v.co.x*sx,v.co.y*sy,v.co.z*sz))
    if bev: bmesh.ops.bevel(bm,geom=bm.edges[:],offset=bev,segments=seg,profile=.6,affect='EDGES')
    M=Matrix.Translation(loc)@(rot.to_matrix().to_4x4() if rot else Matrix()); bm.transform(M); return obj(name,bm,mat)
def tube(pts,r,seg=8,mat=None,closed=False,name='tube',rf=None):
    """a round bar through points"""
    pts=[Vector(p) for p in pts]; n=len(pts); bm=bmesh.new(); rows=[]; up=None
    for i,p in enumerate(pts):
        t=((pts[(i+1)%n] if closed or i<n-1 else p)-(pts[i-1] if closed or i>0 else p)).normalized()
        if up is None: up=t.orthogonal().normalized()
        up=(up-t*up.dot(t)).normalized(); s=t.cross(up); R=r*(rf(i/(n-1)) if rf else 1); rows.append([bm.verts.new(p+(up*math.cos(2*math.pi*k/seg)+s*math.sin(2*math.pi*k/seg))*R) for k in range(seg)])
    for i in range(n if closed else n-1):
        a,b=rows[i],rows[(i+1)%n]
        for k in range(seg): bm.faces.new((a[k],a[(k+1)%seg],b[(k+1)%seg],b[k]))
    if not closed: bm.faces.new(rows[0][::-1]); bm.faces.new(rows[-1])
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces); return obj(name,bm,mat)
def ringpts(c,r,n=20,axis='y',a0=0,a1=2*math.pi):
    o=[]
    for i in range(n):
        a=a0+(a1-a0)*i/(n if abs(a1-a0-2*math.pi)<1e-6 else n-1); u,v=r*math.cos(a),r*math.sin(a); o.append(Vector(c)+(Vector((u,0,v)) if axis=='y' else Vector((0,u,v)) if axis=='x' else Vector((u,v,0))))
    return o
def join(objs,name=None):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active=objs[0]; bpy.ops.object.join(); o=bpy.context.object
    if name: o.name=name; o.data.name=name
    return o
def mod(o,kind,**k):
    m=o.modifiers.new(kind,kind)
    for a,b in k.items(): setattr(m,a,b)
    return m
def apply(o):
    dg=bpy.context.evaluated_depsgraph_get(); m=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); old=o.data; o.data=m; return o
def smooth(o,angle=40):
    for p in o.data.polygons: p.use_smooth=True
    o.data.set_sharp_from_angle(angle=math.radians(angle)); return o
HEMI=None
def hemi(n=28):
    global HEMI
    if HEMI is None or len(HEMI)!=n:
        HEMI=[]
        for i in range(n):
            z=math.sqrt(1-(i+.5)/n); a=i*2.39996; r=math.sqrt(1-z*z); HEMI.append(Vector((r*math.cos(a),r*math.sin(a),z)))
    return HEMI
def piece(o,name=None,ao=.6,rays=28,edge=1.0,uv=False,moss=None,seed=0,extra=None,rest=True,ground=False,colour=True):
    """turns a Blender object into a game piece with shading data in the vertex colours: R shade, G worn edges, B moss likelihood, A per-block random"""
    o=apply(o); m=o.data; m.transform(o.matrix_world); o.matrix_world=Matrix(); m.calc_loop_triangles(); nv=len(m.vertices); nl=len(m.loops)
    co=np.empty(nv*3,np.float32); m.vertices.foreach_get('co',co); co=co.reshape(-1,3); vi=np.empty(nl,np.int32); m.loops.foreach_get('vertex_index',vi); cn=np.empty(nl*3,np.float32); m.corner_normals.foreach_get('vector',cn); cn=cn.reshape(-1,3)
    nt=len(m.loop_triangles); tl=np.empty(nt*3,np.int32); m.loop_triangles.foreach_get('loops',tl); tm=np.empty(nt,np.int32); m.loop_triangles.foreach_get('material_index',tm)
    C=np.ones((nv,4),np.float32)*np.array([1,0,.5,.5],np.float32)
    if colour:
        # islands
        par=np.arange(nv)
        def f(a):
            while par[a]!=a: par[a]=par[par[a]]; a=par[a]
            return a
        ed=np.empty(len(m.edges)*2,np.int32); m.edges.foreach_get('vertices',ed); ed=ed.reshape(-1,2)
        for a,b in ed.tolist():
            a,b=f(a),f(b)
            if a!=b: par[a]=b
        roots=np.array([f(i) for i in range(nv)]); u,inv=np.unique(roots,return_inverse=True); C[:,3]=np.random.default_rng(seed+7).random(len(u))[inv]
        # worn edges: how sharply the surface turns outward
        vn=np.empty(nv*3,np.float32); m.vertex_normals.foreach_get('vector',vn); vn=vn.reshape(-1,3); d=co[ed[:,1]]-co[ed[:,0]]; L=np.maximum(np.linalg.norm(d,axis=1),1e-6); k=-(np.einsum('ij,ij->i',d,vn[ed[:,0]])/L); k2=(np.einsum('ij,ij->i',d,vn[ed[:,1]])/L); s=np.zeros(nv); w=np.zeros(nv)
        for idx,val in ((ed[:,0],k),(ed[:,1],k2)): s+=np.bincount(idx,np.clip(val,-1,1),nv); w+=np.bincount(idx,minlength=nv)
        C[:,1]=np.clip(s/np.maximum(w,1)*2.6*edge,0,1)
        if ao>0:
            bvh=BVHTree.FromPolygons([tuple(v) for v in co],[tuple(vi[tl[i*3:i*3+3]]) for i in range(nt)]); H=hemi(rays); A=np.ones(nv)
            for i in range(nv):
                n=Vector(vn[i]); q=n.to_track_quat('Z','Y'); p=Vector(co[i])+n*.004; h=0
                for r in H:
                    dr=q@r; hit=bvh.ray_cast(p,dr,ao)
                    if hit[0] is not None: h+=1-hit[3]/ao*.7
                    elif ground and dr.z<0 and p.z+dr.z*ao<0: h+=1-min(1,-p.z/dr.z/ao)*.7
                A[i]=1-h/len(H)
            C[:,0]=np.clip(A,0,1)
        if moss is not None: C[:,2]=[moss(Vector(p),Vector(n)) for p,n in zip(co,vn)]
        if extra: extra(co,vn,C)
    U=None
    if uv: U=np.empty(nl*2,np.float32); m.uv_layers.active.data.foreach_get('uv',U); U=U.reshape(-1,2)
    key=np.c_[vi.astype(np.float32),np.round(cn,2)]; key=np.c_[key,np.round(U,5)] if uv else key; key=np.ascontiguousarray(key.astype(np.float32)); _,ix,inv=np.unique(key.view([('',np.float32)]*key.shape[1]),return_index=True,return_inverse=True); inv=inv.reshape(-1)
    T=inv[tl].reshape(-1,3); tris={}; names=[x.name for x in m.materials] or ['Stone/Block']
    for k in range(len(names)):
        q=T[tm==k]
        if len(q): tris[names[k]]=np.concatenate([tris[names[k]],q]) if names[k] in tris else q
    P=co[vi][ix]; pc=amesh.Piece(name or o.name,P,tris,N=cn[ix],C=C[vi][ix],uv=None if U is None else U[ix],rest=P[:,[0,2,1]] if rest else None); pc.src=vi[ix]; return pc
def save(path,pieces): amesh.write(path,pieces,blender=True); print('SAVED',path.split('/')[-1],len(pieces),'pieces',sum(sum(len(t) for t in p.tris.values()) for p in pieces),'tris')
def shot(path,objs=None,dirn=(.7,-1,.5),res=900,dist=3.0,lens=60,flat=False):
    sc=bpy.context.scene; lo=Vector((1e9,)*3); hi=-lo
    for o in (objs or [o for o in bpy.data.objects if o.type=='MESH']):
        for c in o.bound_box:
            w=o.matrix_world@Vector(c); lo=Vector(map(min,lo,w)); hi=Vector(map(max,hi,w))
    c=(lo+hi)/2; r=(hi-lo).length/2; cam=bpy.data.objects.get('cam') or bpy.data.objects.new('cam',bpy.data.cameras.new('cam')); 
    if cam.name not in sc.collection.objects: sc.collection.objects.link(cam)
    sc.camera=cam; cam.data.lens=lens; cam.data.clip_end=5000; d=Vector(dirn).normalized(); cam.location=c+d*r*dist; cam.rotation_euler=(c-cam.location).to_track_quat('-Z','Y').to_euler()
    if not bpy.data.objects.get('sun'):
        l=bpy.data.objects.new('sun',bpy.data.lights.new('sun','SUN')); l.data.energy=4; l.rotation_euler=(.8,.35,.5); sc.collection.objects.link(l); w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.45,.5,.58,1)
    sc.render.engine='BLENDER_EEVEE'; sc.render.resolution_x=sc.render.resolution_y=res; sc.eevee.taa_render_samples=16; sc.view_settings.view_transform='AgX'; sc.render.filepath=path; bpy.ops.render.render(write_still=True)
