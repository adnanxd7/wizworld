"""The broken carriage and the pieces that came off it. Runs inside Blender (Unity closed). Blender axes: x right, y forward, z up."""
import sys; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
from kit import *
import kit
clean(); random.seed(11); RG=np.random.default_rng(11); PID=[0]
def V3(*a): return Vector(a)
def tag(o,lwt,off=True):
    """remembers where every point lies along, across and through its own plank, so the grain always runs lengthways"""
    m=o.data; a=m.attributes.new('lwt','FLOAT_VECTOR','POINT'); f=RG.random(3)*7 if off else np.zeros(3); a.data.foreach_set('vector',(np.asarray(lwt,np.float32)+f.astype(np.float32)).ravel()); p=m.attributes.new('pid','INT','POINT'); PID[0]+=1; p.data.foreach_set('value',np.full(len(m.vertices),PID[0],np.int32)); return o
def bar(pts,w,t,up=(0,0,1),mat='Prop/Wood',nw=1,jag=(0,0),closed=False,taper=None,bev=.006,warp=0,name='bar',ups=None):
    """a squared timber or plank through points; w across, t thick (towards up); jag: how far the ends are splintered"""
    P=[Vector(p) for p in pts]; up=Vector(up); n=len(P)
    if not closed and (jag[0] or jag[1]):
        L=sum((P[i+1]-P[i]).length for i in range(n-1)); Q=[P[0]]
        if jag[0]: Q.append(P[0].lerp(P[1],min(.9,jag[0]*1.25/max((P[1]-P[0]).length,1e-6))))
        Q+=P[1:-1]
        if jag[1]: Q.append(P[-1].lerp(P[-2],min(.9,jag[1]*1.25/max((P[-1]-P[-2]).length,1e-6))))
        Q.append(P[-1]); P=Q; n=len(P)
    bw=min(bev/w*2,.4); bt=min(bev/t*2,.4); A=[-1,-1+bw]+[-1+2*k/nw for k in range(1,nw)]+[1-bw,1]; A=sorted(set(A)); B=[1-bt if abs(a)>=1 else 1 for a in A]; m=len(A); ring=[(A[k],B[k]) for k in range(m)]+[(A[k],-B[k]) for k in range(m-1,-1,-1)]
    J=[None,None]
    for e in (0,1):
        if jag[e]: j=RG.random(m); j=np.where(RG.random(m)<.4,j*.25,j)*jag[e]; J[e]=j
    bm=bmesh.new(); rows=[]; lwt=[]; acc=0; wv=RG.random(3)*9
    for i,p in enumerate(P):
        a=P[i-1] if (closed or i>0) else p; b=P[(i+1)%n] if (closed or i<n-1) else p; tg=(b-a).normalized(); u=(ups[i] if ups else up); u=(u-tg*u.dot(tg)).normalized(); s=tg.cross(u); k=taper(i/(n-1)) if taper else 1; row=[]
        if i: acc+=(p-P[i-1]).length
        for q,(x,y) in enumerate(ring):
            d=0; c=q if q<m else 2*m-1-q
            if i==0 and J[0] is not None: d=J[0][c]+RG.random()*.01
            if i==n-1 and J[1] is not None: d=-J[1][c]-RG.random()*.01
            z=warp*noise.noise(Vector((acc*1.3+wv[0],x*w*2+wv[1],wv[2]))) if warp else 0
            row.append(bm.verts.new(p+s*(x*w/2*k)+u*(y*t/2*k+z)+tg*d)); lwt.append((acc+d,x*w/2,y*t/2+(.11 if q>=m else 0)))
        rows.append(row)
    N=2*m
    for i in range(n if closed else n-1):
        a,b=rows[i],rows[(i+1)%n]
        for k in range(N): bm.faces.new((a[k],a[(k+1)%N],b[(k+1)%N],b[k]))
    if not closed:
        for row,rev in ((rows[0],False),(rows[-1],True)):
            for k in range(m-1): f=(row[k],row[k+1],row[N-2-k],row[N-1-k]); bm.faces.new(f if rev else f[::-1])
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.verts.ensure_lookup_table(); return tag(obj(name,bm,mat),lwt)
def plain(o):
    v=np.array([p.co for p in o.data.vertices]); return tag(o,v[:,[0,2,1]],False)
def arc(c,r,a0,a1,n,ax='x'): return [Vector(c)+(Vector((0,r*math.cos(a),r*math.sin(a))) if ax=='x' else Vector((r*math.cos(a),r*math.sin(a),0)) if ax=='z' else Vector((r*math.cos(a),0,r*math.sin(a)))) for a in np.linspace(a0,a1,n)]
PAINT='Prop/Paint'; WOOD='Prop/Wood'; OLD='Prop/WoodLight'; IRON='Prop/Iron'; BRASS='Prop/Brass'; VEL='Prop/Velvet'
def place(objs,M):
    for o in objs: o.data.transform(M)
    return objs
# ------------------------------------------------------------------ a wheel in the y-z plane, hub at the origin
def wheel(R,spokes,gone=(),rim=None):
    o=[]; h=R*.115; seg=spokes//2; rim=rim if rim is not None else range(seg)
    hub=lathe([(0,-.13),(.030,-.13),(.036,-.12),(.036,-.10),(h*.72,-.095),(h*.80,-.07),(h,-.035),(h*1.04,0),(h,.035),(h*.80,.07),(h*.72,.095),(.036,.10),(.036,.12),(.030,.13),(0,.13)],22,WOOD); hub.data.transform(Matrix.Rotation(math.pi/2,4,'Y')); o.append(plain(smooth(hub,40)))
    for x in (-.058,.058): c=lathe([(h*.70,x-.011),(h*.93,x-.011),(h*.96,x-.007),(h*.96,x+.007),(h*.93,x+.011),(h*.70,x+.011)],22,IRON); c.data.transform(Matrix.Rotation(math.pi/2,4,'Y')); o.append(plain(smooth(c,40)))
    for i in range(spokes):
        a=2*math.pi*(i+.5)/spokes; d=Vector((0,math.cos(a),math.sin(a))); full=i not in gone; e=R-.055 if full else h+(R-h)*random.uniform(.25,.7); q=[d*(h*.8),d*(h*.8+(e-h*.8)*.35),d*(h*.8+(e-h*.8)*.7),d*e]; o.append(bar(q,.036,.030,up=(1,0,0),mat=PAINT,taper=lambda u:1.18-.32*math.sin(u*math.pi*.9),jag=(0,0 if full else .09),nw=1 if full else 3,bev=.009))
    for i in rim: a0=2*math.pi*i/seg+.006; a1=2*math.pi*(i+1)/seg-.006; pts=arc((0,0,0),R-.034,a0,a1,7); o.append(bar(pts,.052,.062,ups=[p.normalized() for p in pts],mat=PAINT,bev=.010))
    r=list(rim)
    if len(r)==seg: pts=arc((0,0,0),R+.002,0,2*math.pi,49)[:-1]; o.append(bar(pts,.058,.012,ups=[p.normalized() for p in pts],mat=IRON,closed=True,bev=.003))
    else: pts=arc((0,0,0),R+.002,2*math.pi*r[0]/seg-.10,2*math.pi*(r[-1]+1)/seg+.42,40); pts=[p*(1+.10*max(0,(k-34)/5)**1.5) for k,p in enumerate(pts)]; o.append(bar(pts,.058,.012,ups=[p.normalized() for p in pts],mat=IRON,bev=.003))
    return o
# ------------------------------------------------------------------ the body
YL=.98
def half(z): return .50+.17*math.sin(min(1,(z-.70)/.65)*math.pi/2) if z<1.35 else .67-.045*(z-1.35)/.7
def low(y): return .72+.20*(abs(y)/YL)**3
def side(s,door,broken):
    """one long side: planks below, posts and windows above"""
    o=[]; rows=6
    for k in range(rows):
        z0=.73+k*.105; zc=z0+.052; x=half(zc); nrm=Vector((s,0,-(half(zc+.03)-half(zc-.03))/.06*1.0)).normalized()
        def run(a,b,ja=0,jb=0):
            ys=np.linspace(a,b,max(3,int((b-a)/.16)+1)); return bar([(s*(x-.035*(abs(y)/YL)**2),y,zc+(low(y)-.72)*(1-k/rows)*.75) for y in ys],.103,.020,up=nrm,mat=PAINT,nw=6,jag=(ja,jb),bev=.004,warp=.006)
        spans=[(-YL,-.36),(.36,YL)] if door else [(-YL,YL)]
        for a,b in spans:
            hit=[q for q in broken if a<q[0]<b and q[2]<=k<=q[3]]
            if hit:
                c,r=hit[0][0],hit[0][1]*random.uniform(.6,1.15)
                if c-r-a>.12: o.append(run(a,c-r,0,.10))
                if b-c-r>.12: o.append(run(c+r,b,.10,0))
            else: o.append(run(a,b))
    # sill, belt and posts
    ys=np.linspace(-YL-.02,YL+.02,13); o.append(bar([(s*(half(.72)+.004),y,low(y)-.015) for y in ys],.075,.075,up=(s,0,0),mat=WOOD,bev=.010));
    for a,b in ([(-YL,-.36),(.36,YL)] if door else [(-YL,YL)]): q=np.linspace(a,b,7); o.append(bar([(s*(half(1.36)+.016-.035*(abs(y)/YL)**2),y,1.372) for y in q],.050,.034,up=(s,0,0),mat=BRASS,bev=.008))
    for y in (-YL,-.36,.36,YL): zs=np.linspace(low(y)-.02,2.05,9); o.append(bar([(s*(half(z)-.012-(.035 if abs(y)>.9 else 0)),y,z) for z in zs],.062,.060,up=(s,0,0),mat=WOOD,bev=.010))
    q=np.linspace(-YL-.05,YL+.05,9); o.append(bar([(s*.640,y,2.055) for y in q],.075,.070,up=(s,0,0),mat=WOOD,bev=.012)); o.append(bar([(s*.690,y,2.075) for y in q],.034,.030,up=(s,0,0),mat=BRASS,bev=.008))
    # window frames and quarter panels
    for a,b in ((-YL+.03,-.39),(.39,YL-.03)):
        for z in (1.42,1.98): o.append(bar([(s*(half(z)-.02),a,z),(s*(half(z)-.02),(a+b)/2,z),(s*(half(z)-.02),b,z)],.035,.030,up=(s,0,0),mat=WOOD))
        c=.17 if a<0 else -.17; e=a if a<0 else b
        for i in range(2): y=e+c*(i+.5)*.56; o.append(bar([(s*(half(z)-.02),y,z) for z in (1.40,1.6,1.8,2.0)],.093,.018,up=(s,0,0),mat=PAINT,nw=3,bev=.004))
    return o
def cloth(x,y0,y1,z0,z1,s,seed):
    """what is left of a window curtain"""
    bm=bmesh.new(); nx,nz=22,16; g=[]; r=np.random.default_rng(seed); cut=r.random(nx+1); lw=[]
    for i in range(nx+1):
        u=i/nx; e=z0+(z1-z0)*(.05+.55*cut[i]*(.4+.6*abs(math.sin(u*5+seed)))); col=[]
        for k in range(nz+1): v=k/nz; z=z1+(e-z1)*v; w=.028*math.sin(u*26+seed)*(.4+v)+.02*math.sin(u*9+v*3); col.append(bm.verts.new((x-s*(.03+w),y0+(y1-y0)*(u*(1-.18*v)+.06*v),z))); lw.append((v,u,0))
        g.append(col)
    for i in range(nx):
        for k in range(nz): bm.faces.new((g[i][k],g[i+1][k],g[i+1][k+1],g[i][k+1]))
    o=obj('cloth',bm,VEL); mod(o,'SOLIDIFY',thickness=.004); o=apply(o); v=np.array([p.co for p in o.data.vertices]); return tag(smooth(o,80),v[:,[1,2,0]])
def cushion(c,sx,sy,sz):
    bm=bmesh.new(); bmesh.ops.create_grid(bm,x_segments=16,y_segments=10,size=.5); top=bm.verts[:]
    o=box(sx,sy,sz,c,None,VEL,bev=.03,seg=3); bm.free(); b=box(sx,sy,.06,(c[0],c[1],c[2]-sz/2-.03),None,WOOD,bev=.006); return [plain(smooth(o,60)),plain(b)]
def coach():
    o=[]; o+=side(1,True,[(.70,.16,3,5)]); o+=side(-1,True,[(-.66,.22,1,4),(.72,.13,0,2)])
    # ends
    for e in (-1,1):
        for k in range(12):
            z=.80+k*.105
            if e>0 and 1.42<z<1.95: continue
            if e<0 and k in (7,8): pass
            x=half(z)-.05; y=e*(YL-.005); ja=.16 if (e<0 and k in (5,6,7)) else 0
            if ja: o.append(bar([(-x,y,z),(-x*.3,y,z)],.103,.020,up=(0,e,0),mat=PAINT,nw=6,jag=(0,ja),bev=.004)); o.append(bar([(x*.45,y,z),(x,y,z)],.103,.020,up=(0,e,0),mat=PAINT,nw=6,jag=(ja,0),bev=.004))
            else: o.append(bar([(-x,y,z),(0,y,z),(x,y,z)],.103,.020,up=(0,e,0),mat=PAINT,nw=4,bev=.004,warp=.005))
        o.append(bar([(-.62,e*(YL+.01),1.372),(0,e*(YL+.01),1.372),(.62,e*(YL+.01),1.372)],.050,.034,up=(0,e,0),mat=BRASS,bev=.008)); o.append(bar([(-.64,e*YL,2.055),(0,e*YL,2.10),(.64,e*YL,2.055)],.075,.070,up=(0,e,0),mat=WOOD,bev=.012))
    # roof slats bent over the bows
    n=11; hole={2:(.34,.40),3:(.30,.46),4:(.42,.34),7:(-.55,.16)}
    for k in range(n):
        x=-.64+1.28*(k+.5)/n; z=2.09+.13*(1-(x/.64)**2); nn=Vector((x*.60,0,1)).normalized(); f=lambda a,b,j=(0,0): bar([(x,y,z) for y in np.linspace(a,b,6)],1.28/n-.004,.022,up=nn,mat=PAINT,nw=5,jag=j,bev=.004,warp=.007)
        if k in hole: c,r=hole[k]; (o.append(f(-1.07,c-r,(0,.22))) if c-r+1.07>.2 else 0); (o.append(f(c+r,1.07,(.22,0))) if 1.07-c-r>.2 else 0)
        else: o.append(f(-1.07,1.07))
    for y in (-.6,-.1,.45): o.append(bar([(x,y,2.065+.13*(1-(x/.64)**2)) for x in np.linspace(-.62,.62,9)],.040,.034,up=(0,0,1),mat=WOOD))
    # brass rail for luggage, one side bent
    P=[(-.46,-.92),(-.46,.10),(.46,.10),(.46,-.92)]; rl=[]
    for i,(x,y) in enumerate(P):
        a=Vector((x,y,0)); b=Vector((*P[(i+1)%4],0))
        for u in np.linspace(0,1,7)[:-1]: q=a.lerp(b,u); q.z=2.36-(.09*math.exp(-((q.x-.46)**2+(q.y+.3)**2)*9)); rl.append(q)
    o.append(plain(smooth(tube(rl,.011,8,BRASS,closed=True),60)))
    for q in rl[::3]: o.append(plain(smooth(tube([(q.x,q.y,2.10+.12*(1-(q.x/.64)**2)),(q.x,q.y,q.z)],.009,7,BRASS),60)))
    # floor and seats
    for k in range(9): x=-.48+.96*(k+.5)/9; o.append(bar([(x,-.94,.735),(x,0,.735),(x,.94,.735)],.103,.022,mat=WOOD,nw=2,bev=.004))
    for e in (-1,1): o+=cushion((0,e*.70,1.14),1.08,.44,.13); o.append(bar([(-.54,e*.49,.92),(0,e*.49,.92),(.54,e*.49,.92)],.36,.020,up=(0,1,0),mat=WOOD,nw=3)); o+=cushion((0,e*.90,1.55),1.06,.09,.58)[:1]
    for s,a,b,k in ((1,-.92,-.56,1),(-1,.45,.86,2),(-1,-.90,-.50,4)): o.append(cloth(s*.60,a,b,1.44,1.99,s,k))
    # driver's bench, foot board, lamps
    o+=cushion((0,1.24,1.42),1.0,.40,.09); o.append(bar([(-.50,1.08,1.36),(0,1.08,1.36),(.50,1.08,1.36)],.34,.022,up=(0,1,0),mat=PAINT,nw=2));
    for x in (-.44,.44): o.append(bar([(x,1.0,.95),(x,1.25,1.02),(x,1.55,.98),(x,1.86,1.22)],.034,.030,mat=IRON));
    for k in range(4): y=1.56+k*.085; z=.99+max(0,k-.3)*.068; o.append(bar([(-.50,y,z),(0,y,z),(.50,y,z)],.082,.020,up=(0,-.6 if k else 0,1),mat=WOOD,nw=3,jag=(0,.18 if k==2 else 0)))
    for s in (-1,1):
        L=[lathe([(0,0),(.030,.0),(.046,.018),(.050,.03),(.050,.042),(.044,.046),(.044,.052),(0,.052)],18,BRASS),lathe([(0,.235),(.044,.235),(.052,.243),(.052,.256),(.036,.285),(.020,.300),(.020,.318),(.030,.324),(.030,.334),(.012,.345),(0,.350)],18,BRASS)]
        for i in range(4): a=math.pi/4+i*math.pi/2; L.append(tube([(.043*math.cos(a),.043*math.sin(a),.05),(.043*math.cos(a),.043*math.sin(a),.24)],.004,6,BRASS))
        L.append(tube([(-s*.02,0,.10),(-s*.10,-.02,.10),(-s*.13,-.04,.14)],.008,7,IRON)); [plain(smooth(q,45)) for q in L]; M=Matrix.Translation((s*.76,YL+.04,1.42))@Euler((.0,.32 if s>0 else 0,0)).to_matrix().to_4x4(); o+=place(L,M)
    # perch, axles, springs and straps
    o.append(bar([(0,-1.42,.50),(0,-.5,.46),(0,.5,.46),(0,1.46,.52)],.085,.080,mat=WOOD,bev=.012))
    for y,z,w in ((-1.14,.62,.80),(1.20,.47,.76)): o.append(bar([(-w,y,z),(-w*.4,y,z),(w*.4,y,z),(w,y,z)],.075,.085,mat=WOOD,bev=.012)); o.append(plain(smooth(tube([(-w-.16,y,z),(w+.16,y,z)],.026,10,IRON),50)))
    for sx in (-1,1):
        for e,y,z in ((-1,-1.14,.62),(1,1.20,.52)):
            pts=[Vector((sx*.42,y+e*(.02+.26*math.cos(a)),z+.38+.34*math.sin(a))) for a in np.linspace(-1.5,2.2,16)]; c=Vector((sx*.42,y,z+.38)); o.append(bar(pts,.055,.026,ups=[(p-c).normalized() for p in pts],mat=IRON,bev=.005)); t=pts[-1]; o.append(bar([t,t.lerp(Vector((sx*.46,e*.93,.86)),.5)+Vector((0,0,-.03)),(sx*.46,e*.93,.86)],.045,.010,up=(0,e,.4),mat='Prop/Satchel',bev=.002))
    # wheels: the back left one is smashed, the front right one is gone
    o+=place(wheel(.62,12),Matrix.Translation((.90,-1.14,.62))); o+=place(wheel(.62,12,gone=(3,4,5,6,7),rim=(4,5,6,7,8)[:4]),Matrix.Translation((-.90,-1.14,.62))@Matrix.Rotation(.5,4,'X')@Matrix.Rotation(.10,4,'Z')); o+=place(wheel(.46,10),Matrix.Translation((-.86,1.20,.47))@Matrix.Rotation(-.16,4,'Z'))
    # the pole the horses pulled, snapped off
    o.append(bar([(0,1.2,.52),(.02,1.9,.56),(.05,2.6,.62),(.06,3.05,.66)],.082,.074,mat=WOOD,nw=4,jag=(0,.42),bev=.014,taper=lambda u:1-.18*u)); o.append(bar([(-.55,1.72,.60),(0,1.70,.60),(.55,1.72,.60)],.060,.055,mat=WOOD,bev=.010))
    return o
def door():
    o=[]
    for k in range(6): z=-.60+k*.105; o.append(bar([(-.33,0,z),(0,-.004,z),(.33,0,z)],.103,.020,up=(0,1,0),mat=PAINT,nw=4,bev=.004,warp=.004))
    for x in (-.33,.33): o.append(bar([(x,0,-.66),(x,0,0),(x,0,.66)],.060,.036,up=(0,1,0),mat=WOOD,bev=.008))
    for z in (-.66,.03,.66): o.append(bar([(-.36,0,z),(0,0,z),(.36,0,z)],.060,.036,up=(0,1,0),mat=WOOD,bev=.008))
    o.append(plain(smooth(tube(ringpts((0,.022,-.30),.115,28,'y'),.007,7,BRASS,closed=True),60)))
    for i in range(8): a=i*math.pi/4; r=.10 if i%2==0 else .060; o.append(bar([(0,.020,-.30),(math.cos(a)*r*.5,.022,-.30+math.sin(a)*r*.5),(math.cos(a)*r,.020,-.30+math.sin(a)*r)],.018,.006,up=(0,1,0),mat=BRASS,bev=.002,taper=lambda u:1.1-u*.9))
    o.append(plain(smooth(tube([(.26,.02,-.02),(.26,.05,-.02),(.26,.055,-.05),(.26,.05,-.11),(.26,.02,-.11)],.008,7,BRASS),60))); return o
def out(objs,name,ao):
    o=join(objs,name); m=o.data; n=len(m.vertices); L=np.empty(n*3,np.float32); m.attributes['lwt'].data.foreach_get('vector',L); L=L.reshape(-1,3); pid=np.empty(n,np.int32); m.attributes['pid'].data.foreach_get('value',pid)
    # which way each plank faces most, in the game's axes, decides how its grain is laid
    A=np.zeros((pid.max()+1,3))
    for f in m.polygons: q=f.normal; A[pid[f.vertices[0]]]+=np.array([abs(q.x),abs(q.z),abs(q.y)])*f.area
    ax=A.argmax(1)[pid]; l,w,t=L[:,0],L[:,1],L[:,2]; R=np.where((ax==0)[:,None],np.stack([t,w,l],1),np.where((ax==1)[:,None],np.stack([l,t,w],1),np.stack([l,w,t],1)))
    p=piece(o,name,ao=ao,rays=18,edge=.8,ground=False); p.rest=R[p.src].astype(np.float32); return p
def scrap(i):
    """a splintered length of plank"""
    r=np.random.default_rng(40+i); L=float(r.uniform(.45,1.35)); w=[.103,.103,.12,.075,.103,.06][i%6]; return [bar([(-L/2,0,.0),(-L/6,0,.004),(L/6,0,.006),(L/2,0,0)],w,.021 if i%6!=5 else .05,mat=[PAINT,PAINT,WOOD,WOOD,PAINT,WOOD][i%6],nw=6,jag=(.06+.16*float(r.random()),.05+.2*float(r.random())),bev=.004,warp=.008)]
def felloe():
    pts=arc((0,0,0),.586,-.25,.25,7,'z'); return [bar(pts,.052,.062,ups=[p.normalized() for p in pts],mat=PAINT,bev=.010),bar([Vector((.28,.0,0)),Vector((.42,0,0)),Vector((.565,0,0))],.036,.030,mat=PAINT,jag=(.09,0),nw=3)]
COL={PAINT:(.16,.02,.03,1),WOOD:(.10,.05,.03,1),OLD:(.3,.2,.1,1),IRON:(.12,.12,.13,1),BRASS:(.75,.5,.18,1),VEL:(.03,.12,.12,1),'Prop/Satchel':(.2,.1,.05,1)}
P=[]; OUT='C:/Users/addu3/Desktop/wizworld/_tools/out/'
def show(name):
    for n,c in COL.items():
        m=slot(n); m.use_nodes=True; b=m.node_tree.nodes.get('Principled BSDF'); b.inputs['Base Color'].default_value=c; b.inputs['Roughness'].default_value=.35 if n in (BRASS,PAINT) else .6; b.inputs['Metallic'].default_value=1 if n in (BRASS,IRON) else 0
P.append(out(coach(),'coach',.45)); show('coach'); shot(OUT+'wreck1.png',res=900,dist=2.7,dirn=(.9,1,.45)); shot(OUT+'wreck2.png',res=900,dist=2.7,dirn=(-1,-.7,.35))
def clear():
    for o in [o for o in bpy.data.objects if o.type=='MESH']: bpy.data.objects.remove(o,do_unlink=True)
clear(); P.append(out(door(),'door',.25)); shot(OUT+'wreck3.png',res=500,dist=2.8,dirn=(.3,1,.3)); clear(); P.append(out(wheel(.46,10),'wheel',.2)); shot(OUT+'wreck4.png',res=500,dist=2.8,dirn=(1,.4,.3)); clear()
for i in range(6): P.append(out(scrap(i),'plank%d'%i,.05)); clear()
P.append(out(felloe(),'felloe',.05)); clear(); save(ART+'wreck.amesh',P)
