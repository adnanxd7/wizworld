import sys; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
from chars import *
random.seed(9); np.random.seed(9)
bpy.ops.wm.read_factory_settings(use_empty=True)
arm,body=load('Male_Adult_03'); cut(body,lambda m,b:False); rig(arm,body,'Professor_Body')
mB=mat('Professor_Body','Professor_Body_Color.png','Professor_Body_Normal.png','Professor_Body_Mask.png'); mH=mat('Professor_Head','Professor_Head_Color.png','Professor_Head_Normal.png','Professor_Head_Mask.png'); mO=mat('Professor_Hair','Professor_Hair_Color.png',alpha=True)
rename_mats(body,{'m004_body':mB,'m004_head':mH,'m004_opacity':mO}); sel(body); bpy.ops.object.material_slot_remove_unused(); print([m.name for m in body.data.materials])
mW=mat('Scarf',None,rough=.95,col=(.055,.10,.085,1)); mBd=mat('Bandage',None,rough=.95,col=(.55,.47,.36,1))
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
sc=[tube(loop(.014,1.524,.022,0),.070,.040,mW,'s1',wr=.22,closed=True,seed=1),tube(loop(.019,1.492,.028,.25),.066,.038,mW,'s2',wr=.25,closed=True,seed=2)]
def hang(x0,x1,z0,z1,off,seed,n=30):
    P=[]
    for i in range(n):
        t=i/(n-1); z=z0+(z1-z0)*t; x=x0+(x1-x0)*t+.006*math.sin(t*7+seed); h=bvh.ray_cast(Vector((x,-.6,z)),Vector((0,1,0)),.8); y=(h[0].y if h[0] else -.1)-off-.004*math.sin(t*9+seed); P.append((Vector((x,y,z)),Vector((x*.8,-1,.05)).normalized()))
    ys=[p[0].y for p in P]
    for _ in range(6): ys=[min((ys[max(i-1,0)]+ys[i]+ys[min(i+1,n-1)])/3,ys[i]+.002) for i in range(n)]
    for i,p in enumerate(P): p[0].y=ys[i]
    return P
sc.append(tube(hang(.045,.066,1.475,1.10,.016,1),lambda t:.060+.052*min(1,t*2.2),lambda t:.028-.014*min(1,t*2),mW,'e1',wr=.30,seed=4)); sc.append(tube(hang(.004,.022,1.470,1.20,.028,2),lambda t:.056+.050*min(1,t*2.2),lambda t:.028-.014*min(1,t*2),mW,'e2',wr=.30,seed=5))
# fringe
FV=[];FF=[];FU=[]
for o,z,x0,w in ((sc[2],1.10,.066,.112),(sc[3],1.20,.022,.106)):
    y=sum(v.co.y for v in o.data.vertices if v.co.z<z+.01)/max(1,len([1 for v in o.data.vertices if v.co.z<z+.01]))
    for k in range(22):
        x=x0-w/2+w*(k+.5)/22; b=len(FV); L=random.uniform(.030,.042); dx=random.uniform(-.004,.004)
        for q in range(4): t=q/3; FV+= [Vector((x-.0016+dx*t*t,y+random.uniform(-.001,.001),z+.004-L*t)),Vector((x+.0016+dx*t*t,y-.002,z+.004-L*t))]; FU+=[(0,t),(.1,t)]
        for q in range(3): FF.append((b+q*2,b+q*2+1,b+q*2+3,b+q*2+2))
fr=newobj('fr',FV,FF,FU,mW); sc.append(fr); sel(*sc); bpy.ops.object.join(); scarf=bpy.context.object; scarf.name=scarf.data.name='Professor_Scarf'
weight_from(scarf,body,arm)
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
# cloth wrapped round the injured left forearm
A=arm.data.bones['Bip01 L Forearm'].head_local; B=arm.data.bones['Bip01 L Hand'].head_local; ax=(B-A).normalized(); u=ax.cross(Vector((0,0,1))).normalized(); w=ax.cross(u).normalized(); bs=[]
for k in range(6):
    t=.40+.085*k; bs.append(band(body,A+(B-A)*t,u,w,(ax+u*(.22*(-1)**k)+w*random.uniform(-.1,.1)).normalized(),.036,.0025+.0012*(k%2),n=40,name='b',mt=mBd,thick=.003,rmax=.14))
sel(*bs); bpy.ops.object.join(); wrap=bpy.context.object; wrap.name=wrap.data.name='Professor_Wrap'; weight_from(wrap,body,arm); bind(wrap,arm)
export(OUT+'Professor.fbx',[arm,body,scarf,wrap]); print('scarf',len(scarf.data.polygons),'wrap',len(wrap.data.polygons))
preview('C:/Users/addu3/Desktop/wizworld/_tools/out/pr',[((1.0,-3.0,1.45),(0,0,.95),52),((-1.3,3.0,1.55),(0,0,.95),52),((.42,-1.25,1.62),(0,-.02,1.50),50),((1.3,-.9,1.5),(.5,-.03,1.14),70),((-.5,-1.0,1.7),(0,0,1.64),70)])
