# Kanan.co in worn metal: solid letters and the mark, from the logo files  (bl.sh _tools/letters.py [look])
import bpy,sys,os,math; import numpy as np
R='C:/Users/addu3/Desktop/wizworld/'; sys.path.insert(0,R+'_tools'); import amesh
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
try: bpy.ops.import_curve.svg.poll()
except Exception: pass
import addon_utils
print('svg addon',[m.__name__ for m in addon_utils.modules() if 'svg' in m.__name__.lower()])
for n in ('io_curve_svg','bl_ext.blender_org.io_curve_svg'):
    try: addon_utils.enable(n); break
    except Exception as e: print(n,e)
def load(f):
    b=set(bpy.data.objects); bpy.ops.import_curve.svg(filepath=R+'_tools/brand/'+f); return [o for o in bpy.data.objects if o not in b]

def solid(objs,width,deep,bevel,res=5):
    """one mesh: V,N,F,UV in Unity's directions, centred on x and y, front towards -z"""
    k=1/1; lo=np.full(3,1e9); hi=-lo; out=[]
    dg=None
    for o in objs:
        o.data.resolution_u=res
        for sp in o.data.splines:
            for q in sp.bezier_points: c=np.array(q.co[:]); lo=np.minimum(lo,c); hi=np.maximum(hi,c)
    k=width/(hi[0]-lo[0]); mid=(lo+hi)/2; Vs=[];Ns=[];Us=[];Fs=[];n=0
    for o in objs:
        c=o.data; o.scale=(1,1,1)
        rings=[]
        for sp in c.splines:
            B=[[(np.array(getattr(q,a)[:])-mid)*k for a in ('handle_left','co','handle_right')] for q in sp.bezier_points]; pts=[]
            for u,v in zip(B,B[1:]+B[:1]):
                a0,a1,a2,a3=u[1],u[2],v[0],v[1]; d=np.linalg.norm(a3-a0)
                if d<1e-3: continue
                bend=max(np.linalg.norm(np.cross(a1-a0,a3-a0)),np.linalg.norm(np.cross(a2-a0,a3-a0)))/d; st=1 if bend<.01 else int(np.clip(d/.35,3,14))
                for t in np.arange(st)/st: pts.append((1-t)**3*a0+3*(1-t)**2*t*a1+3*(1-t)*t*t*a2+t**3*a3)
            out=[]
            for q in pts:
                if not out or np.linalg.norm(q-out[-1])>.04: out.append(q)
            while len(out)>3 and np.linalg.norm(out[0]-out[-1])<.04: out.pop()
            if len(out)>2: rings.append(out)
        c.splines.clear()
        for q in rings:
            sp=c.splines.new('POLY'); sp.points.add(len(q)-1); sp.use_cyclic_u=True
            for a,b_ in zip(sp.points,q): a.co=(*b_,1)
        c.dimensions='2D'; c.fill_mode='BOTH'; c.extrude=deep/2-bevel; c.bevel_depth=bevel; c.bevel_resolution=1; c.offset=-bevel if bevel>.1 else 0
        bpy.context.view_layer.update(); m=bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
        m.calc_loop_triangles(); P=np.array([v.co[:] for v in m.vertices]); T=np.array([t.vertices[:] for t in m.loop_triangles])
        # split by angle: flat front, crisp bevels
        fn=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); ar=np.linalg.norm(fn,axis=1); g=ar>1e-9; T,fn,ar=T[g],fn[g],ar[g]; un=fn/ar[:,None]
        key=np.round(P,4); _,idx=np.unique(key,axis=0,return_inverse=True); idx=idx.reshape(-1); by={}
        for t in range(len(T)):
            for v in T[t]: by.setdefault(idx[v],[]).append(t)
        V=P[T].reshape(-1,3); N=np.zeros_like(V)
        for t in range(len(T)):
            for j in range(3):
                near=[q for q in by[idx[T[t,j]]] if un[q]@un[t]>.80]; s_=fn[near].sum(0); N[3*t+j]=s_/max(np.linalg.norm(s_),1e-12)
        a=np.abs(np.repeat(un,3,0)); ax=a.argmax(1); uv=np.where((ax==2)[:,None],V[:,[0,1]],np.where((ax==0)[:,None],V[:,[2,1]],V[:,[0,2]]))/6
        Vs.append(V);Ns.append(N);Us.append(uv);Fs.append(np.arange(len(V)).reshape(-1,3)+n); n+=len(V)
    V=np.concatenate(Vs);N=np.concatenate(Ns); f=np.array([1,1,-1.]); return V*f,N*f,np.concatenate(Fs),np.concatenate(Us)
def weld(V,N,F,U):
    K=np.round(np.c_[V,N*20,U],3); _,a,b=np.unique(K,axis=0,return_index=True,return_inverse=True); return V[a],N[a],b.reshape(-1)[F],U[a]
word=[o for o in load('kanan-wordmark.svg') if o.dimensions.x>.002]; mark=load('kanan-mark.svg')
def words(t,font):
    c=bpy.data.curves.new(t,'FONT'); c.body=t; c.font=bpy.data.fonts.load(R+font); o=bpy.data.objects.new(t,c); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active=o
    for q in bpy.data.objects: q.select_set(q==o)
    bpy.ops.object.convert(target='CURVE'); return [bpy.context.view_layer.objects.active]
ps=[]
for n,ob,w,d,b in (('WizWorld',words('WIZWORLD','_tools/web/page/Cinzel.ttf'),58,3.0,.08),('KananWord',word,46,3.4,.22),('KananMark',mark,24,2.4,.05)):
    V,N,F,U=weld(*solid(ob,w,d,b)); print(n,len(V),'points',len(F),'triangles',V.min(0).round(2),V.max(0).round(2)); flat=np.abs(N).max(1); C=np.c_[np.ones(len(V)),np.where(flat<.97,.9,.12),np.zeros(len(V)),np.full(len(V),.5)].astype(np.float32); ps.append(amesh.Piece(n,V,{'Brass':F},N=N,uv=U,C=C,rest=V))
amesh.write(R+'WizWorld/Assets/Academy/Art/Models/letters.amesh',ps)
if 'look' in sys.argv:
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for i,p in enumerate(ps):
        m=bpy.data.meshes.new(p.name); F=list(p.tris.values())[0]; m.from_pydata([(v[0],v[2],v[1]+(-13,0,17)[i]) for v in p.V.tolist()],[],[tuple(t) for t in F[:,[0,1,2]].tolist()]); o=bpy.data.objects.new(p.name,m); bpy.context.collection.objects.link(o); mt=bpy.data.materials.new('b'); q=mt.node_tree.nodes['Principled BSDF']; q.inputs['Base Color'].default_value=(.45,.34,.2,1); q.inputs['Metallic'].default_value=1; q.inputs['Roughness'].default_value=.38; m.materials.append(mt)
    s=bpy.context.scene; c=bpy.data.cameras.new('c'); c.lens=35; co=bpy.data.objects.new('c',c); co.location=(-16,-74,0); co.rotation_euler=(math.radians(90),0,math.radians(-13)); s.collection.objects.link(co); s.camera=co; w=bpy.data.worlds.new('w'); s.world=w; w.node_tree.nodes['Background'].inputs[0].default_value=(.5,.55,.6,1)
    l=bpy.data.lights.new('l','SUN'); l.energy=4; lo=bpy.data.objects.new('l',l); lo.rotation_euler=(.9,.3,.5); s.collection.objects.link(lo); s.render.engine='CYCLES'; s.cycles.samples=10; s.cycles.device='CPU'; s.render.resolution_x,s.render.resolution_y=1000,520; s.render.filepath=R+'_tools/out/letters.png'; bpy.ops.render.render(write_still=True)
