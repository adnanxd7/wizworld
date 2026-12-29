import sys; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
from chars import *
random.seed(5); np.random.seed(5)
bpy.ops.wm.read_factory_settings(use_empty=True)
arm,body=load('Medical_Male_03'); arm2,head=load('Male_Adult_02')
cut(body,lambda m,b:'head' in m or 'stetoskop' in m or b[4] in (70,24,28)); cut(head,lambda m,b:'body' in m or 'opacity' in m)
bpy.context.view_layer.update(); sel(body,head); bpy.ops.object.join(); bpy.data.objects.remove(arm2)
rig(arm,body,'Student_Body')
mB=mat('Student_Body','Student_Body_Color.png','Student_Body_Normal.png','Student_Body_Mask.png'); mH=mat('Student_Head','Student_Head_Color.png','Student_Head_Normal.png','Student_Head_Mask.png')
rename_mats(body,{'m153_body':mB,'m003_head':mH}); 
used=sorted({p.material_index for p in body.data.polygons}); print('slots',[ (i,body.data.materials[i].name) for i in used])
sel(body); bpy.ops.object.material_slot_remove_unused()
# ---------------- hair
im=img(T+'Student_Head_Color.png','sRGB'); W,H=im.size; px=np.empty(W*H*4,np.float32); im.pixels.foreach_get(px); px=px.reshape(H,W,4)
me=body.data; me.calc_loop_triangles(); uvl=me.uv_layers.active.data; hi=[i for i,m in enumerate(me.materials) if m.name=='Student_Head'][0]
tris=[t for t in me.loop_triangles if t.material_index==hi]; V=[v.co.copy() for v in me.vertices]
skull=BVHTree.FromPolygons(V,[tuple(t.vertices) for t in tris if min(V[i].z for i in t.vertices)>1.50])
C=Vector((0,.012,1.705))
pts=[]
for t in tris:
    a,b,c=[V[i] for i in t.vertices]; ar=(b-a).cross(c-a).length/2; u=[uvl[l].uv for l in t.loops]
    if min(a.z,b.z,c.z)<1.56 or a.y<-.112: continue
    n=ar*42000; n=int(n)+(random.random()<n-int(n))
    for _ in range(n):
        r1,r2=random.random()**.5,random.random(); w=(1-r1,r1*(1-r2),r1*r2); p=a*w[0]+b*w[1]+c*w[2]; q=u[0]*w[0]+u[1]*w[1]+u[2]*w[2]
        col=px[int(q.y*(H-1))%H,int(q.x*(W-1))%W,:3]
        yt=1-q.y
        if (.335<q.x<.665 and yt>.118) or yt>.50 and .30<q.x<.70 or yt>.57 or yt<0: continue
        if p.y<-.045 and p.z<1.742: continue
        if col.mean()<.26 and col[0]<.36: pts.append(p)
# thin out so cards are evenly spread
random.shuffle(pts); keep=[]
def layer(p): return (p-C).normalized()
for p in pts:
    d=.0082 if p.z>1.70 else .0072
    if p.y<.03 and p.z>1.735 and .015<p.x<.075: d=.0052
    if all((p-k).length>d for k in keep): keep.append(p)
print('hair roots',len(keep))
crown=Vector((.012,.062,1.80)); HV=[];HF=[];HU=[];HN=[]
def flow(p):
    r=layer(p); t=(p-crown); f=(t-r*t.dot(r))
    if f.length<1e-4: f=Vector((0,1,0))
    f.normalize()
    if p.y<.01 and p.z>1.735:   # top and fringe: swept across from a parting on the left, forward and down
        k=min(1,(p.z-1.735)/.04)*min(1,(.03-p.y)/.05); u=max(0,min(1,(p.x-.028)/.030)); u=u*u*(3-2*u); sw=Vector((-.85,-.75,-.15)).lerp(Vector((.62,-.72,-.42)),u); sw=sw-r*sw.dot(r); f=(f*(1-k*.8)+sw.normalized()*k*.8)
    g=Vector((0,.12,-1)); g=g-r*g.dot(r); f=f+g*(.35+.9*max(0,1.74-p.z)/.1)
    return (f-r*f.dot(r)).normalized()
keep.sort(key=lambda p:p.z)      # low hair first, higher hair lies over it
for ci,p in enumerate(keep):
    r=layer(p); top=max(0,min(1,(p.z-1.66)/.12)); front=p.y<-.035 and p.z>1.75
    L=random.uniform(.025,.034)+.050*top; 
    if front: L*=.92
    if p.z<1.62: L*=.72
    lift=random.uniform(.001,.0035)+.0125*top*random.uniform(.5,1.25); w=random.uniform(.015,.022)*(1+.45*top); k=random.choice([0,1,2,3,4,5,0,1,2,3,4,5,6,7]); N=7
    if k>=6: lift+=.006; L*=1.08
    q=p-r*.004; d=(flow(p)+r*(.10+.80*top)).normalized(); tw=random.uniform(-.35,.35); cur=random.uniform(-1,1); base=len(HV); st=L/(N-1)
    for i in range(N):
        s=i/(N-1); rr=layer(q); f=flow(q) if i else flow(p)
        side=f.cross(rr).normalized(); side=(side*math.cos(tw)+rr*math.sin(tw)*(.4+.6*s)).normalized(); ww=w*(1-.42*s)
        bow=rr*(.0035*(1-s*.5))
        for j,x in enumerate((-.5,0,.5)):
            HV.append(q+side*(x*ww)+(bow if j==1 else Vector())); HU.append(((k+.06+.88*(x+.5))/8,1-(.01+.97*s))); HN.append((rr*.8+side*x*1.2+Vector((0,0,.15))).normalized())
        want=(f*(.62+.4*s)+f.cross(rr)*cur*.42*s*s+Vector((0,0,-.30*s))+rr*((.12+.18*top)*(1-s)-(.36-.18*top)*s)).normalized(); d=(d*.45+want*.55).normalized(); q=q+d*st
        h=skull.find_nearest(q)
        if h[0]:
            o=(q-h[0]); gap=o.dot(h[1]); need=.002+lift*math.sin(math.pi*min(1,.18+s*.72))
            if gap<need: q=q+h[1]*(need-gap)
            elif gap>need+.012 and s>.35: q=q-h[1]*(gap-need-.012)*.5
    for i in range(N-1):
        for j in range(2): a=base+i*3+j; HF.append((a,a+1,a+4,a+3))
mL=mat('Student_Hair','Student_Locks_Color.png','Student_Locks_Normal.png',alpha=True,rough=.45)
hair=newobj('Student_Hair',HV,HF,HU,mL); hair.data.normals_split_custom_set_from_vertices([tuple(n) for n in HN]); g=hair.vertex_groups.new(name='Bip01 Head'); g.add(list(range(len(HV))),1,'REPLACE'); bind(hair,arm); print('hair tris',len(HF)*2)
# ---------------- satchel strap, across the chest from the right shoulder to the left hip
mS=mat('Satchel',None,rough=.55,col=(.10,.045,.02,1))
P1=Vector((-.118,.015,1.50)); P2=Vector((.185,.012,.985)); u=(P2-P1).normalized(); v=Vector((0,1,0)); n=u.cross(v).normalized()
strap=band(body,(P1+P2)/2,u,v,n,.040,.007,mt=mS,name='Student_Strap'); weight_from(strap,body,arm,only='torso',smooth=14); bind(strap,arm)
export(OUT+'Student.fbx',[arm,body,hair,strap])
# ---------------- the satchel itself, a separate piece that swings from the hip
mBr=mat('Brass',None,rough=.35,col=(.62,.42,.16,1)); mBr.node_tree.nodes['Principled BSDF'].inputs['Metallic'].default_value=1
mP=mat('Parchment',None,rough=.9,col=(.62,.50,.33,1))
parts=[]
b=bevelbox('b',(.078,.275,.205),(0,0,-.11),.024,5,mS)
for vv in b.data.vertices:
    c=vv.co; k=(1-(c.y/.1375)**2)*(1-((c.z+.11)/.1025)**2); c.x*=1+.30*max(0,k); c.y*=1+.05*(-(c.z+.11)/.1)
parts.append(b)
path=[(-.042,-.060),(-.043,-.020),(-.034,.001),(-.012,.008),(.012,.008),(.034,.001),(.046,-.018),(.053,-.045),(.0565,-.075),(.0575,-.105),(.056,-.135),(.0535,-.158)]
def sheet(y0,y1,path,off,mt,ny=18,roundc=0.0,th=.004):
    Vv=[];Ff=[]; n=len(path)
    for i,(x,z) in enumerate(path):
        a=Vector(path[max(i-1,0)]); c=Vector(path[min(i+1,n-1)]); t=(c-a).normalized(); nn=Vector((-t.y,t.x)); nn=nn if nn.x*(1 if i>4 else -1)>0 or 2<i<6 else nn
        nn=Vector((-t.y,t.x)); 
        for j in range(ny+1):
            f=j/ny; y=y0+(y1-y0)*f; e=0
            if roundc and i>=n-4: q=(i-(n-4))/3; m=min(f,1-f)*(y1-y0); yy=(y0+y1)/2+(y-(y0+y1)/2)*(1-.16*q**2.5*roundc)
            else: yy=y
            Vv.append((x+nn.x*off,yy,z+nn.y*off))
    for i in range(n-1):
        for j in range(ny): a=i*(ny+1)+j; Ff.append((a,a+1,a+ny+2,a+ny+1))
    o=newobj('sh',Vv,Ff,None,mt); md=o.modifiers.new('s','SOLIDIFY'); md.thickness=th; md.offset=0; bv=o.modifiers.new('b','BEVEL'); bv.width=.0014; bv.segments=2; sel(o)
    for m in ('s','b'): bpy.ops.object.modifier_apply(modifier=m)
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT'); return o
parts.append(sheet(-.143,.143,path,.002,mS,roundc=1))
def ring(loc,r,t,mt,rot=(0,0,0),sq=False,seg=20):
    bpy.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=t,major_segments=4 if sq else seg,minor_segments=8,location=(0,0,0)); o=bpy.context.object
    M=Matrix.Translation(loc)@Matrix.Rotation(rot[2],4,'Z')@Matrix.Rotation(rot[1],4,'Y')@Matrix.Rotation(rot[0],4,'X')@(Matrix.Rotation(math.pi/4,4,'Z') if sq else Matrix()); o.data.transform(M); o.data.materials.append(mt)
    for p in o.data.polygons: p.use_smooth=True
    return o
for y in (-.075,.075):
    parts.append(sheet(y-.0125,y+.0125,path[3:]+[(.052,-.180)],.0068,mS,ny=3,th=.0035)); parts.append(ring((.0665,y,-.132),.017,.0022,mBr,rot=(0,math.pi/2,0),sq=True))
    pin=bevelbox('pin',(.003,.003,.026),(.069,y,-.134),.001,2,mBr); parts.append(pin)
for y in (-.150,.150):
    parts.append(ring((0,y,-.012),.013,.0024,mBr,rot=(math.pi/2,0,0))); parts.append(bevelbox('lug',(.022,.010,.05),(0,y*.955,-.045),.004,2,mS))
bpy.ops.mesh.primitive_cylinder_add(radius=.014,depth=.20,vertices=20,location=(-.012,-.05,.012),rotation=(math.pi/2+.25,0,.1)); cy=bpy.context.object; sel(cy); bpy.ops.object.transform_apply(); cy.data.materials.append(mP); parts.append(cy)
sel(*parts); bpy.ops.object.join(); bag=bpy.context.object; bag.name=bag.data.name='Satchel'
for p in bag.data.polygons: p.use_smooth=True
bag.data.set_sharp_from_angle(angle=math.radians(50)); print('bag tris',sum(len(p.vertices)-2 for p in bag.data.polygons))
export(OUT+'Satchel.fbx',[bag])
bag.matrix_world=Matrix.Translation((.222,.010,.985))@Matrix.Rotation(math.radians(-6),4,'Y')@Matrix.Rotation(math.radians(-6),4,'Z')
preview('C:/Users/addu3/Desktop/wizworld/_tools/out/st',[((1.0,-3.0,1.45),(0,0,.95),52),((-1.3,3.0,1.55),(0,0,.95),52),((.42,-.95,1.74),(0,-.02,1.66),55),((-.45,.95,1.78),(0,0,1.66),55),((1.6,-.9,1.2),(.15,0,.95),70)])
