from mats import *
import gzip
D='/tmp/w/anny/x/anny/data/mpfb2/'
V0=[];G={};g=None
for l in open(D+'3dobjs/base.obj'):
    s=l.split()
    if not s: continue
    if s[0]=='v': V0.append(list(map(float,s[1:4])))
    elif s[0]=='g': g=s[1]; G.setdefault(g,[])
    elif s[0]=='f': G[g].append([int(a.split('/')[0])-1 for a in s[1:]])
V0=np.array(V0)
def tgt(p,w):
    for l in gzip.open(D+'targets/'+p+'.target.gz','rt'):
        s=l.split()
        if len(s)==4 and s[0][0]!='#': V0[int(s[0])]+=w*np.array(list(map(float,s[1:])))
import os
WHO=json.loads(os.environ['WHO']); m='macrodetails/'; sx=WHO.get('sex','male'); ag=WHO.get('age','young')
for r,w in zip(('african','asian','caucasian'),WHO.get('mix',(.45,.2,.35))): tgt(m+f'{r}-{sx}-{ag}',w)
tgt(m+f'universal-{sx}-{ag}-averagemuscle-averageweight',.75); tgt(m+f'universal-{sx}-{ag}-averagemuscle-minweight',.25)
if ag=='young': tgt(m+f'proportions/{sx}-{ag}-averagemuscle-averageweight-idealproportions',.6)
RIG=json.load(open(D+'rigs/standard/rig.game_engine.json')); RIG=RIG.get('bones',RIG); WT=json.load(open(D+'rigs/standard/weights.game_engine.json'))['weights']
def cube(n): return V0[np.unique(np.concatenate(G[n]))].mean(0)
def jp(e): 
    if 'cube_name' in e and e['cube_name']: return cube(e['cube_name'])
    return V0[e.get('vertex_index',0)] if 'vertex_index' in e else V0[e['vertex_indices']].mean(0)
HEAD={b:jp(RIG[b]['head']) for b in RIG}
def rot(ax,a):
    return np.array(Matrix.Rotation(a,3,Vector(ax)))
def posed(pose):
    """pose: bone -> list of (axis, angle) in game axes (x right-hand side of the body, y up, z ahead)."""
    T={}
    def tr(b):
        if b in T: return T[b]
        p=RIG[b].get('parent') or ''; A=tr(p) if p in RIG else (np.eye(3),np.zeros(3)); R=np.eye(3)
        for ax,a in pose.get(b,[]): R=rot(ax,a)@R
        h=HEAD[b]; T[b]=(A[0]@R, A[0]@(h-R@h)+A[1]); return T[b]
    out=np.zeros_like(V0); W_=np.zeros(len(V0))
    for b,ws in WT.items():
        R,t=tr(b); i=np.array([w[0] for w in ws]); w=np.array([w[1] for w in ws]); ok=i<len(V0); i,w=i[ok].astype(int),w[ok]
        out[i]+=w[:,None]*(V0[i]@R.T+t); W_[i]+=w
    miss=W_<1e-6; W_[miss]=1; out/=W_[:,None]; out[miss]=V0[miss]; return out,{b:tr(b) for b in RIG}
def faces(g,keep=None,V=None):
    F=G[g]; 
    if keep is not None: F=[f for f in F if keep(V0[f].mean(0))]
    return F
def obj(name,V,F,mat,offset=0.,sub=2,fuse=None):
    i=np.unique(np.concatenate(F)); mp={a:k for k,a in enumerate(i)}; me=bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in V[i]],[],[[mp[a] for a in f] for f in F]); me.validate(); me.update()
    o=bpy.data.objects.new(name,me); S.collection.objects.link(o); me.shade_smooth(); o['idx']=[int(a) for a in i]
    if offset is not None and (callable(offset) or offset):
        n=np.zeros(len(i)*3,'f4'); me.vertices.foreach_get('normal',n); n=n.reshape(-1,3); off=np.array([offset(V0[a]) for a in i]) if callable(offset) else offset; co=V[i]+n*(off[:,None] if callable(offset) else off); me.vertices.foreach_set('co',co.astype('f4').ravel())
    if sub: s=o.modifiers.new('s','SUBSURF'); s.levels=sub; s.render_levels=sub
    me.materials.append(mat); return o
def apply(o):
    dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data=me; me.shade_smooth(); return o
# ---- cloth, leather, skin, hair surfaces ----
def fabric(name,c1,c2,wrinkle=.02,weave=260.,dirt=hexl(0x8a6440),dirtz=.5,rough=.92,stretch=(1,1,1),wsc=7.):
    s=N(name); p=s.n('TexCoord').outputs['Object']; z=s.sep(p); n=s.noise(p,4.,6,.65); c=s.mix(s.rng(n,.35,.68),c1,c2)
    wv=s.math('MULTIPLY',s.n('TexWave',{'Vector':p,'Scale':weave},bands_direction='Z').outputs[1],s.n('TexWave',{'Vector':p,'Scale':weave},bands_direction='X').outputs[1]); c=s.mix(s.mul(s.sub(1.,wv),.22),c,(.02,.015,.01)); c=s.mix(s.mul(s.rng(s.add(z[2],s.mul(s.sub(n,.5),.7)),dirtz,0.),.75),c,dirt)
    fo=s.n('TexNoise',{'Vector':s.scale(p,stretch),'Scale':wsc,'Detail':3.,'Roughness':.45,'Distortion':.8}).outputs[0]; fo=s.math('SMOOTH_MIN',s.math('ABSOLUTE',s.mul(s.sub(fo,.5),4.)),1.,.3)
    b=s.bump(wv,.0006,.6,s.bump(s.add(fo,s.mul(s.noise(p,25.,3),.10)),wrinkle,1.)); return s.finish(s.bsdf(Base_Color=c,Roughness=rough,Sheen_Weight=.35,Sheen_Roughness=.4,Specular_IOR_Level=.2,Normal=b))
def leather(name,c):
    s=N(name); p=s.n('TexCoord').outputs['Object']; n=s.noise(p,9.,6,.7); k=s.vor(p,140.); c2=s.mix(s.rng(n,.4,.7),c,tuple(min(1,a*2.3+.01) for a in c)); return s.finish(s.bsdf(Base_Color=c2,Roughness=s.rng(n,.3,.7,.42,.72),Normal=s.bump(s.add(s.mul(k,.25),s.noise(p,16.,4,.6)),.006,.6)))
def skin(c=0x8a5436):
    s=N('skin'); p=s.n('TexCoord').outputs['Object']; n=s.noise(p,14.,5,.65); c_=s.mix(s.rng(n,.35,.7),hexl(c),hexl(0x6f3d27)); po=s.vor(p,420.); return s.finish(s.bsdf(Base_Color=c_,Roughness=s.rng(n,.3,.7,.42,.58),Subsurface_Weight=.18,Subsurface_Radius=(.012,.004,.002),Subsurface_Scale=1.,Specular_IOR_Level=.45,Normal=s.bump(s.add(s.mul(po,.5),s.noise(p,60.,3)),.0012,.5)))
def hairm(c=0x17100d):
    s=N('hair'); x=s.n('BsdfHairPrincipled',parametrization='MELANIN'); 
    for k,v in (('Melanin',.96),('Roughness',.36),('Radial Roughness',.45)):
        if k in x.inputs: x.inputs[k].default_value=v
    return s.finish(x.outputs[0],haze=False)
X,Y,Z=(1,0,0),(0,1,0),(0,0,1); SC=.1
STAND=dict(upperarm_l=[(Z,-.66),(X,.06)],upperarm_r=[(Z,.66),(X,.10)],lowerarm_l=[(X,-.22)],lowerarm_r=[(X,-.20)],thigh_l=[(X,-.06),(Z,.03)],thigh_r=[(X,.05),(Z,-.05)],calf_r=[(X,.06)],head=[(X,-.06)],spine_02=[(X,.02)])
WALK=dict(upperarm_l=[(Z,-.68),(X,.42)],upperarm_r=[(Z,.68),(X,-.34)],lowerarm_l=[(X,-.25)],lowerarm_r=[(X,-.34)],thigh_l=[(X,-.40)],calf_l=[(X,.12)],thigh_r=[(X,.26)],calf_r=[(X,.42)],foot_l=[(X,-.06)],foot_r=[(X,.38)],head=[(X,-.05)],spine_02=[(X,.05)],spine_01=[(Y,-.06)],spine_03=[(Y,.10)])
for q in (STAND,WALK):
    for s_ in 'lr': 
        for f,a in (('index',.25),('middle',.32),('ring',.38),('pinky',.42)):
            for k in (1,2,3): q[f'{f}_0{k}_{s_}']=[(Z,-a if s_=='l' else a)]
STAND.update(thigh_l=[(Z,-.085)],thigh_r=[(Z,.085)],calf_r=[],head=[],spine_02=[],upperarm_l=[(Z,-.62)],upperarm_r=[(Z,.62)],lowerarm_l=[(X,.50)],lowerarm_r=[(X,.50)])
def traveller(pos,ry,pose=STAND,tunic=(0x17203f,0x26335f),cape=(0xa48d6b,0xbda684),legs=(0x6e5a41,0x87704f),bag=(.04,.036,.017),hairs=26000,skinc=0x8a5436,cloth=True,wind=(0,0,0),seed=1,height=1.):
    V,T=posed(pose); by=V[G_i('body')][:,1].min(); V=(V-np.array([0,by,0]))*SC*height; V=conv(V)         # metres, blender axes, feet on 0, facing -y
    K=SC*height; made=[]; H0=V0[:,1]; yk=lambda n:cube(n)[1]
    ank,knee,hip,sh=yk('joint-l-ankle'),yk('joint-l-knee'),yk('joint-l-upper-leg'),yk('joint-l-shoulder'); elb=cube('joint-l-elbow'); wr=cube('joint-l-hand'); shp=cube('joint-l-shoulder'); neck=yk('joint-neck') if 'joint-neck' in G else sh+.5
    def along(v): # 0 shoulder, 1 elbow, 2 wrist
        v=np.array([abs(v[0]),v[1],v[2]]); a=(v-shp)@(elb-shp)/((elb-shp)@(elb-shp)); 
        return a if a<1 else 1+(v-elb)@(wr-elb)/((wr-elb)@(wr-elb))
    isarm=lambda v:abs(v[0])>shp[0]*.95 and v[1]>hip+.4
    sk=skin(skinc)
    made.append(obj('body',V,faces('body',lambda c:(c[1]>neck-1.1 and abs(c[0])<2.0) or (isarm(c) and along(c)>.55)),sk,sub=0))
    for e in 'lr':
        F=faces(f'helper-{e}-eye'); es=N('eye'); ob=obj('eye',V,F,es.finish(es.bsdf(Base_Color=(.75,.70,.66),Roughness=.08,Coat_Weight=1.)),sub=0); made.append(ob)
        ii=np.unique(np.concatenate(F)); c=V[ii].mean(0); r=np.linalg.norm(V[ii]-c,axis=1).max()
        R=T['head'][0]; f=conv((R@np.array([0,0,1.]))[None])[0]
        for rr,cc,k in ((.46,hexl(0x2a150b),1.01),(.2,(.002,.002,.002),1.025)):
            bpy.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=6,radius=r*rr*1.0,location=c+f*r*(math.sqrt(1-rr*rr))*k); q=bpy.context.object; q.rotation_euler=Vector(f).to_track_quat('Z','Y').to_euler(); q.scale=(1,1,.16); z=N('iris' if rr>.3 else 'pupil'); q.data.materials.append(z.finish(z.bsdf(Base_Color=cc,Roughness=.06,Coat_Weight=1.))); q.data.shade_smooth(); made.append(q)
    # trousers: loose, gathered into the boots
    bt=ank+(knee-ank)*.52
    tr=fabric('trousers',hexl(legs[0]),hexl(legs[1]),.009,stretch=(1,1,.8),wsc=9.)
    def loose(v):
        k=(v[1]-bt)/(hip-bt); return K*(.10+.13*max(0,math.sin(min(1,max(0,k))*3.1))**.7*min(1,max(0,(1-k)*3))+(.24*math.exp(-((v[1]-bt-.40)/.5)**2)))
    o=obj('trousers',V,faces('helper-tights',lambda c:c[1]>bt-.25 and c[1]<hip+.1 and abs(c[0])<2.6),tr,offset=loose,sub=3); made.append(o); wrinkle(o,.02*height,9.,seed)
    # boots
    bo=obj('boots',V,faces('helper-tights',lambda c:c[1]<bt+.3),leather('boot',(.028,.014,.008)),offset=lambda v:K*(.13 if v[1]>ank else .11),sub=2); apply(bo); closeholes(bo); r=bo.modifiers.new('r','REMESH'); r.mode='VOXEL'; r.voxel_size=.007; sm=bo.modifiers.new('c','SMOOTH'); sm.iterations=7; sm.factor=.6; apply(bo); wrinkle(bo,.006,22.,seed+1); made.append(bo)
    for e in 'lr':
        fi=np.unique(np.concatenate(faces('helper-tights',lambda c:c[1]<ank-.1 and (c[0]>0)==(e=='l')))); P=V[fi]; 
        # a cuff at the top of each boot
        ring=[i for i in np.unique(np.concatenate(faces('helper-tights',lambda c:abs(c[1]-bt-.1)<.28 and (c[0]>0)==(e=='l'))))]; Q=V[ring]; c=Q.mean(0); rr=np.linalg.norm(Q-c,axis=1).mean()+.016; a=T['calf_'+e][0]; ax=conv((a@np.array([0,1.,0]))[None])[0]
        bpy.ops.mesh.primitive_torus_add(major_radius=rr,minor_radius=.0105,location=c,major_segments=20,minor_segments=6); q=bpy.context.object; q.rotation_euler=Vector(ax).to_track_quat('Z','Y').to_euler(); q.scale=(1,1,2.4); q.data.shade_smooth(); q.data.materials.append(leather('cuff',(.09,.045,.022))); made.append(q)
    # tunic: shirt to the elbow, with a skirt over the trousers
    tu=fabric('tunic',hexl(tunic[0]),hexl(tunic[1]),.007,stretch=(1,1,.6),wsc=8.,dirtz=.2)
    o=obj('shirt',V,faces('helper-tights',lambda c:(c[1]>hip+.9 and not isarm(c)) or (isarm(c) and along(c)<1.0)),tu,offset=lambda v:K*((.16+.26*max(0,min(1,along(v)))) if isarm(v) else .17),sub=3); made.append(o); wrinkle(o,.016*height,10.,seed+2)
    top=V0[np.unique(np.concatenate(G['helper-skirt']))][:,1].max(); hem=(ank+.5) if WHO.get('robe') else hip-(hip-knee)*.62
    o=obj('skirt',V,faces('helper-skirt',lambda c:c[1]>hem),tu,offset=lambda v:K*(.27+.30*max(0,(top-v[1])/(top-hem))),sub=3); made.append(o); wrinkle(o,.03*height,6.,seed+3,(1,1,.25))
    # belt at the waist, and wrapped forearms
    wy=hip+1.25; W_=np.unique(np.concatenate(faces('helper-tights',lambda c:abs(c[1]-wy)<.35 and not isarm(c)))); Q=V[W_]; c=Q.mean(0); rx=(Q[:,0].max()-Q[:,0].min())/2+.034; ryy=(Q[:,1].max()-Q[:,1].min())/2+.034
    c=(Q.max(0)+Q.min(0))/2; bpy.ops.mesh.primitive_cylinder_add(vertices=36,radius=1,depth=.055,end_fill_type='NOTHING',location=c); q=bpy.context.object; q.scale=(rx,ryy,1); q.data.shade_smooth(); q.data.materials.append(leather('belt',(.03,.014,.007))); made.append(q)
    wm=fabric('wrap',hexl(0x6f5f48),hexl(0x8a7859),.012,stretch=(1,1,3.),wsc=14.,dirtz=-1)
    o=obj('wraps',V,faces('helper-tights',lambda c:isarm(c) and 1.35<along(c)<1.98),wm,offset=K*.07,sub=3); made.append(o); wrinkle(o,.006,40.,seed+4)
    # hair: short tight curls grown from the scalp
    hi=np.unique(np.concatenate(faces('body',lambda c:c[1]>neck))); ey=cube('joint-l-eye') if 'joint-l-eye' in G else np.array([.3,7.28,1.2]); tp=V0[hi][:,1].max()
    def scalp(c):
        if c[1]<neck+.9: return False
        line=ey[1]+.62+ (0 if c[2]>.9 else -.0); 
        if c[2]>.75: return c[1]>line+.03
        if c[2]>.15: return c[1]>ey[1]+.12+(c[2]-.15)*.75
        return c[1]>ey[1]-.75+max(0,c[2]+.4)*1.1
    F=faces('body',scalp); rs=np.random.default_rng(seed); tri=np.array([t for f in F for t in ((f[0],f[1],f[2]),(f[0],f[2],f[-1]))]); A,B,C=V[tri[:,0]],V[tri[:,1]],V[tri[:,2]]; nn=np.cross(B-A,C-A); ar=np.linalg.norm(nn,axis=1); nn/=ar[:,None]+1e-12
    hc=V[hi].mean(0); flip=np.sign(((A-hc)*nn).sum(1)); nn*=flip[:,None]; t=rs.choice(len(tri),hairs,p=ar/ar.sum()); u,v=rs.random((2,hairs)); k=u+v>1; u[k],v[k]=1-u[k],1-v[k]; P0=A[t]+(B[t]-A[t])*u[:,None]+(C[t]-A[t])*v[:,None]; N0=nn[t]
    hp0=P0[:,2]; ln=rs.uniform(.022,.036,hairs)*np.clip((hp0-np.percentile(hp0,1))/.07,.3,1.)*height; sd=rs.normal(0,1,(hairs,3)); u1=np.cross(N0,sd); u1/=np.linalg.norm(u1,axis=1)[:,None]; u2=np.cross(N0,u1); cl=np.floor(P0/.011); ph=(np.sin((cl*[127.1,311.7,74.7]).sum(1))*43758.5)%6.283; L=9; pts=np.zeros((hairs,L,3)); gx=np.cross(N0,np.tile([.3,.5,.8],(hairs,1))); gx/=np.linalg.norm(gx,axis=1)[:,None]; gy=np.cross(N0,gx)
    for j in range(L):
        w=j/(L-1); a=ph+w*8.5; r_=.0055*w**.5; pts[:,j]=P0-N0*.002+N0*(ln*w*.85)[:,None]+gx*(np.cos(a)*r_)[:,None]+gy*(np.sin(a)*r_)[:,None]+u1*(w*.003)
    import hair; made+=hair.make(WHO.get('hair','short'),V,V0,F,hi,ey,neck,K,K*10*height,pts,N0,T,by,obj,N,hairm,wrinkle,fabric,conv,cube,faces)
    # eyebrows
    nb=170; w=rs.random(nb); sgn=rs.choice([-1,1],nb); bx=.17+.42*w; by_=ey[1]+.165+.06*np.sin(w*2.4)+rs.normal(0,.016,nb); bodyi=hi[V0[hi][:,2]>.6]; tg=np.stack([sgn*bx,by_,np.full(nb,9.)],1); near=np.array([bodyi[np.argmin(((V0[bodyi][:,:2]-q[:2])**2).sum(1)-V0[bodyi][:,2]*.02)] for q in tg]); P1=V[near]+conv(np.stack([tg[:,0]-V0[near][:,0],tg[:,1]-V0[near][:,1],np.full(nb,.01)],1))*K
    R=T['head'][0]; dr=conv((np.stack([sgn*.9,np.full(nb,.25),np.full(nb,.25)],1))@R.T); pb=np.stack([P1,P1+dr*.0025,P1+dr*.005],1); made.append(hair.ribbons('brow',np.stack([P1,P1+dr*.0035,P1+dr*.007],1)+conv(np.array([[0,0,1.]])@R.T)*.0012,.0009,conv(np.array([[0,0,1.]])@R.T)))
    # cape and wrapped scarf
    R,tt=T['spine_03']; nc=conv(((R@cube_p('joint-neck',sh+.6)+tt-np.array([0,by,0]))*K)[None])[0]; cm=fabric('cape',hexl(cape[0]),hexl(cape[1]),.006,stretch=(1,1,.3),wsc=5.,dirtz=.1)
    px=obj('proxy',V,faces('helper-tights',lambda c:c[1]>hip-1),cm,offset=lambda v:K*(.42 if isarm(v) else .24),sub=0); px2=obj('proxy',V,faces('helper-skirt',lambda c:c[1]>hem),cm,offset=K*.3,sub=0); col=[px,px2]
    
    if WHO.get('cape',1): made.append(capeobj(nc,cm,col,height,wind,cloth,V,G_i('helper-tights')))
    else:
        for c_ in col: bpy.data.objects.remove(c_)
    if WHO.get('neck',1): made.append(scarf(nc,cm,height))
    if WHO.get('apron'):
        am=fabric('apron',(.1,.1,.1),(.1,.1,.1)); made.append(obj('apron',V,faces('helper-tights',lambda c:c[2]>.35 and abs(c[0])<.95 and top-.1<c[1]<sh-.9),am,offset=K*.30,sub=2)); made.append(obj('apron',V,faces('helper-skirt',lambda c:c[2]>.35 and abs(c[0])<1.25 and c[1]>hem+.6),am,offset=lambda v:K*(.40+.34*max(0,(top-v[1])/(top-hem))),sub=2))
    # satchel on the left hip
    bx=V[W_][:,0].max()
    if not WHO.get('bag',1): globals()['INFO']=(V,T,by,K,made); return
    bm=leather('bag',bag); by2=c[1]+.05; bz=c[2]-.20
    def rb(sz,loc,mat,bev=.02,rotz=.0):
        bpy.ops.mesh.primitive_cube_add(size=1,location=loc); q=bpy.context.object; q.scale=sz; bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); m_=q.modifiers.new('b','BEVEL'); m_.width=bev; m_.segments=2; q.data.shade_smooth(); q.data.materials.append(mat); q.rotation_euler=(0,.08,rotz); made.append(q); return q
    rb((.085,.26,.20),(bx+.095,by2,bz),bm); rb((.10,.275,.115),(bx+.097,by2,bz+.055),leather('flap',tuple(a*1.25 for a in bag)),.02); rb((.012,.03,.06),(bx+.150,by2,bz+.0),leather('belt2',(.03,.014,.007)),.004); rb((.10,.02,.024),(bx+.03,by2+.12,bz+.13),bm,.006); rb((.10,.02,.024),(bx+.03,by2-.12,bz+.13),bm,.006)
    globals()['INFO']=(V,T,by,K,made); return
    e=bpy.data.objects.new('who',None); S.collection.objects.link(e)
    for q in made: q.parent=e
    e.location=(pos[0],-pos[2],pos[1]); e.rotation_euler=(0,0,ry); return e
def closeholes(o):
    import bmesh; b=bmesh.new(); b.from_mesh(o.data); bmesh.ops.remove_doubles(b,verts=b.verts,dist=1e-5); bmesh.ops.holes_fill(b,edges=[e for e in b.edges if e.is_boundary],sides=0); b.to_mesh(o.data); b.free()
def cube_p(n,y): return cube(n) if n in G else np.array([0,y,0.])
def G_i(n): return np.unique(np.concatenate(G[n]))
def wrinkle(o,amt,sc,seed,st=(1,1,1)):
    """Real folds: moves the cloth along its normals with stretched, creased noise."""
    from mathutils import noise as mn
    apply(o); me=o.data; n=len(me.vertices); co=np.zeros(n*3,'f4'); no=co.copy(); me.vertices.foreach_get('co',co); me.vertices.foreach_get('normal',no); co=co.reshape(-1,3); no=no.reshape(-1,3); h=np.zeros(n)
    for i in range(n):
        p=Vector((co[i][0]*sc*st[0]+seed*3.1,co[i][1]*sc*st[1],co[i][2]*sc*st[2])); w=mn.noise_vector(p*.6)*.9; a=mn.noise(p+w); h[i]=(1-abs(a)*2.6)*.6+mn.noise(p*.5)*.7
    me.vertices.foreach_set('co',(co+no*(h*amt*.55)[:,None]).ravel()); me.update()
def capeobj(nc,mat,coll,h,wind,sim,V,ti):
    nu,nv=72,34; P=[];F=[]
    for j in range(nv):
        t=j/(nv-1)
        for i in range(nu):
            a=(i/(nu-1)-.5)*2*math.pi*.86; r=(.080+WHO.get('capelen',.50)*.84*t)*h; P.append((nc[0]+math.sin(a)*r*1.12,nc[1]+.0+math.cos(a)*r,nc[2]+.045-.60*WHO.get('capelen',.50)*t*h))      # open at the front (-y)
    for j in range(nv-1):
        for i in range(nu-1): a=j*nu+i; F.append((a,a+1,a+nu+1,a+nu))
    me=bpy.data.meshes.new('cape'); me.from_pydata(P,[],F); me.update(); o=bpy.data.objects.new('cape',me); S.collection.objects.link(o); me.materials.append(mat); me.shade_smooth()
    if sim:
        vg=o.vertex_groups.new(name='pin'); vg.add(list(range(nu*2)),1.,'REPLACE')
        for c in coll: c.modifiers.new('col','COLLISION'); c.collision.thickness_outer=.012; c.collision.cloth_friction=12
        m=o.modifiers.new('cloth','CLOTH'); k=m.settings; k.vertex_group_mass='pin'; k.quality=4; k.mass=.35; k.tension_stiffness=18; k.compression_stiffness=18; k.shear_stiffness=6; k.bending_stiffness=.25; k.air_damping=2.; m.collision_settings.use_self_collision=False; m.collision_settings.distance_min=.008; m.collision_settings.collision_quality=2
        fl=None
        if any(wind):
            bpy.ops.object.effector_add(type='WIND',location=(0,0,0)); fl=bpy.context.object; v=Vector(wind); fl.field.strength=v.length; fl.field.noise=2.; fl.rotation_euler=v.to_track_quat('Z','Y').to_euler()
        S.frame_start=1; S.frame_end=46
        for f in range(1,47): S.frame_set(f); bpy.context.view_layer.update()
        apply(o)
        if fl: bpy.data.objects.remove(fl)
    # comb out the knots: smooth the grid, and keep it off the body
    from mathutils.bvhtree import BVHTree
    trs=[]
    for c in coll: c.modifiers.clear(); me=c.data; trs.append(BVHTree.FromPolygons([v.co[:] for v in me.vertices],[f.vertices[:] for f in me.polygons]))
    me=o.data; G=np.array([v.co[:] for v in me.vertices]).reshape(nv,nu,3); a0=np.arctan2(np.array(P).reshape(nv,nu,3)[:,:,0]-nc[0],np.array(P).reshape(nv,nu,3)[:,:,1]-nc[1])
    for it in range(26):
        H=G.copy(); H[2:-1]=(G[1:-2]+G[3:])*.25+G[2:-1]*.5; H2=H.copy(); H2[:,1:-1]=(H[:,:-2]+H[:,2:])*.25+H[:,1:-1]*.5; G=H2*.9+G*.1; G[-1,:,2]-=.0016
        if it%3==2:
            for j in range(2,nv):
                for i in range(nu):
                    for tr in trs:
                        l,n_,_,d=tr.find_nearest(Vector(G[j,i]),.12)
                        if l is not None:
                            out=(Vector(G[j,i])-l).dot(n_); c_=Vector((G[j,i,0]-nc[0],G[j,i,1]-nc[1],0))
                            if n_.dot(Vector((math.sin(a0[j,i]),math.cos(a0[j,i]),.25)))>-.1 and out<.014: G[j,i]+=np.array(n_)*min(.03,(.014-out))
    tt=np.linspace(0,1,nv)[:,None]; am_=tt**1.3*(.017*np.sin(a0*10+1.6*np.sin(a0*2+1))+.008*np.sin(a0*19+2)); G[:,:,0]+=np.sin(a0)*am_; G[:,:,1]+=np.cos(a0)*am_
    me.vertices.foreach_set('co',G.astype('f4').ravel()); me.update()
    for c in coll: bpy.data.objects.remove(c)
    s=o.modifiers.new('s','SUBSURF'); s.levels=s.render_levels=2; return o
def scarf(nc,mat,h):
    from mathutils import noise as mn
    P=[];F=[];nu,nv=110,26
    for j in range(nu):
        a=j/nu*2*math.pi
        for i in range(nv):
            b=i/nv*2*math.pi; r=.088+.0*math.sin(a); w=.036+.008*math.sin(3*a+1); f=1+.20*math.sin(b*3+a*2.0)+.12*math.sin(b*5-a*3); x=math.cos(b)*w*f; z=math.sin(b)*w*1.25*f
            P.append((nc[0]+math.sin(a)*(r+x),nc[1]-.008-math.cos(a)*(r+x)*1.05,nc[2]+.012+z+.012*math.cos(a+math.pi)-.0))
    for j in range(nu):
        for i in range(nv): F.append((j*nv+i,((j+1)%nu)*nv+i,((j+1)%nu)*nv+(i+1)%nv,j*nv+(i+1)%nv))
    me=bpy.data.meshes.new('scarf'); me.from_pydata(P,[],F); me.update(); o=bpy.data.objects.new('scarf',me); S.collection.objects.link(o); me.materials.append(mat); me.shade_smooth(); s=o.modifiers.new('s','SUBSURF'); s.levels=s.render_levels=2; wrinkle(o,.012*h,14.,5); return o
