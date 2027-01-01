import sys,os,json,struct,time; t0=time.time(); sys.path.insert(0,'/tmp/w/work'); import hp; from hp import *; import trimesh
from scipy.spatial import cKDTree
W=WHO; hp.traveller((0,0,0),0,STAND,height=W.get('height',1.)); V,T,by,K,made=hp.INFO; print('built',round(time.time()-t0,1))
SLOT=['skin','eye','iris','pupil','hair','brow','tunic','cape','trousers','boot','cuff','belt','wrap','bag','apron','wraphead','beard','glasses']; AL={'flap':'bag','belt2':'belt'}
q=W.get('q',1.); BUD=dict(skin=7000,trousers=1700,tunic=3800,boot=1500,cape=2300,wrap=700,hair=5200,wraphead=2600,bag=900,apron=700,beard=2600)
cv=lambda P:np.stack([P[:,0],P[:,2],-P[:,1]],1)
mapb={}
def gb(n):
    s='L' if n.endswith('_l') else 'R' if n.endswith('_r') else ''
    for k,v in (('pelvis','hips'),('spine_01','spine'),('spine','chest'),('clavicle','chest'),('neck','neck'),('head','head'),('upperarm','arm'),('lowerarm','fore'),('hand','hand'),('thumb','hand'),('index','hand'),('middle','hand'),('ring','hand'),('pinky','hand'),('thigh','leg'),('calf','shin'),('foot','foot'),('ball','foot'),('breast','chest')):
        if n.startswith(k): return v+(s if v in('arm','fore','hand','leg','shin','foot') else '')
    return 'hips'
BN=['hips','spine','chest','head','armL','foreL','handL','armR','foreR','handR','legL','shinL','footL','legR','shinR','footR','bag']
BW=np.zeros((len(V0),17))
for b,ws in WT.items():
    g=gb(b)
    for i,w in ws:
        i=int(i)
        if i<len(V0):
            if g=='neck': BW[i,2]+=w*.5; BW[i,3]+=w*.5
            else: BW[i,BN.index(g)]+=w
has=BW.sum(1)>1e-6; ref=[np.array([i for i in G_i(n) if has[i]],int) for n in ('body','helper-tights','helper-skirt')]
trees=[cKDTree(V[r]) for r in ref]
def jt(b): R,t=T[b]; return ((R@HEAD[b]+t)-np.array([0,by,0]))*K
J=dict(hips=jt('pelvis'),spine=jt('spine_01'),chest=jt('spine_02'),head=jt('head'))
for a,s in (('l','L'),('r','R')):
    for g,b in (('arm','upperarm'),('fore','lowerarm'),('hand','hand'),('leg','thigh'),('shin','calf'),('foot','foot')): J[g+s]=jt(b+'_'+a)
mats_={}
for o in made:
    m=o.data.materials[0].name.split('.')[0]; m=AL.get(m,m); mats_.setdefault(m,[]).append(o)
P_,N_,S_,B_,U_,I_=[],[],[],[],[],[]; base=0; bagp=[]; sh=J['armL'][1]
for m,obs in mats_.items():
    parts=[]
    for o in obs:
        st=o.get('strand'); nn=o.get('norm')
        if o.modifiers: apply(o)
        if o.matrix_world!=Matrix.Identity(4) or o.rotation_euler[:]!=(0,0,0) or o.location[:]!=(0,0,0): bpy.context.view_layer.update()
        me=o.data; mw=np.array(o.matrix_world); n=len(me.vertices); co=np.zeros(n*3,'f4'); no=co.copy(); me.vertices.foreach_get('co',co); me.vertices.foreach_get('normal',no); co=co.reshape(-1,3)@mw[:3,:3].T+mw[:3,3]; no=no.reshape(-1,3)@np.linalg.inv(mw[:3,:3]); no/=np.linalg.norm(no,axis=1)[:,None]+1e-9
        if nn is not None: no=np.array(nn).reshape(-1,3)
        parts.append([o,co,no,None if st is None else np.array(st)])
    soft=[p for p in parts if p[3] is None]; tot=sum(sum(len(f.vertices)-2 for f in p[0].data.polygons) for p in soft); card=sum(sum(len(f.vertices)-2 for f in p[0].data.polygons) for p in parts if p[3] is not None); bud=(BUD.get(m,1e9)*(q if m!='skin' else max(q,.9))-card*min(1,q+.15))
    for o,co,no,st in parts:
        if st is None:
            r=max(.03,min(1,bud/max(tot,1)))
            if r<.97:
                d=o.modifiers.new('d','DECIMATE'); d.ratio=r
                if m=='skin':     # the face keeps its points, hands and neck give theirs
                    vg=o.vertex_groups.new(name='f'); zc=J['head'][1]+.02
                    for i,c in enumerate(co): vg.add([i],.12 if c[2]>zc and c[1]<.0 else 1.,'REPLACE')
                    d.vertex_group='f'; d.vertex_group_factor=3.
                apply(o)
            me=o.data; mw=np.array(o.matrix_world); n=len(me.vertices); c2=np.zeros(n*3,'f4'); me.vertices.foreach_get('co',c2); c2=c2.reshape(-1,3)@mw[:3,:3].T+mw[:3,3]; k=cKDTree(co).query(c2)[1]; c,nv=c2,no[k]; u=np.zeros(n)
            if m=='hair':
                e=c-c.mean(0); u=np.full(n,.5)
            me.calc_loop_triangles(); tr=np.array([t.vertices for t in me.loop_triangles])
        else:
            me=o.data; me.calc_loop_triangles(); tr=np.array([t.vertices for t in me.loop_triangles]); c,nv,u=co,no,st
            if q<.95 and m!='beard':
                L=len(c); per=next(i for i in range(1,L) if st[i]!=st[0]) if (st!=st[0]).any() else L; keep=(np.arange(L//per)%20)<20*(q+.15); kv=np.repeat(keep,per); tr=tr[kv[tr].all(1)]; mp=np.cumsum(kv)-1; c,nv,u=c[kv],nv[kv],u[kv]; tr=mp[tr]
        n=len(c); w=np.zeros((n,17))
        if m=='bag' or (m=='belt' and o.name.startswith('Cube')): w[:,16]=1; bagp.append(cv(c))
        elif m in('skin','boot','trousers','tunic','wrap','cuff','belt','apron'):
            key='helper-skirt' if o.name.startswith('skirt') else None; t=2 if key else (0 if m=='skin' else 1); d,i=trees[t].query(c,k=5); ww=1/(d+.006)**2; w=(BW[ref[t][i]]*ww[...,None]).sum(1)
            if o.name.startswith('skirt') or m in('belt','apron','trousers','boot','cuff'): w[:,4:10]=0; w[:,0]+=1e-3
            if m=='tunic': w[:,[6,9]]=0
            if m in('boot','cuff','trousers'): x=c[:,0]; w[x>.02,13:16]=0; w[x<-.02,10:13]=0
        elif m=='cape':
            y=c[:,2]; t=np.clip((sh+.06-y)/.45,0,1); x=c[:,0]; a=np.clip((np.abs(x)-.06)/.16,0,1)*np.clip(t*1.6,0,1)*.38; w[:,2]=1-a-t*.25; w[:,1]=t*.25; w[x>0,4]=a[x>0]; w[x<=0,7]=a[x<=0]
            if o.name.startswith('scarf'): w[:]=0; h_=np.clip((y-J['head'][1]+.03)/.10,0,.45); w[:,2]=1-h_; w[:,3]=h_
        else: w[:,3]=1
        if o.name.startswith('scarf'): w[:]=0; w[:,2]=.8; w[:,3]=.2
        P_.append(cv(c)); N_.append(cv(nv)); S_.append(np.full(n,SLOT.index(m))); B_.append(w); U_.append(u); I_.append(tr+base); base+=n
P,Nn,S_,B,U,I=np.concatenate(P_),np.concatenate(N_),np.concatenate(S_),np.concatenate(B_),np.concatenate(U_),np.concatenate(I_)
# face the triangles the way their normals point
fn=np.cross(P[I[:,1]]-P[I[:,0]],P[I[:,2]]-P[I[:,0]]); fl=(fn*(Nn[I].sum(1))).sum(1)<0; I[fl]=I[fl][:,[0,2,1]]
# baked shade
mesh=trimesh.Trimesh(P,I,process=False); rs=np.random.default_rng(1); R=40; ao=np.zeros(len(P))
for r in range(R):
    d=rs.normal(0,1,P.shape); d/=np.linalg.norm(d,axis=1)[:,None]; d=d+Nn*1.02; d/=np.linalg.norm(d,axis=1)[:,None]; o=P+Nn*.006+d*.004; loc,ir,_=mesh.ray.intersects_location(o,d,multiple_hits=False); dist=np.linalg.norm(loc-o[ir],axis=1); ao[ir]+=np.clip(1-dist/.45,0,1)
ao=1-ao/R; 
if bagp: b=np.concatenate(bagp); J['bag']=np.array([b[:,0].min(),b[:,1].max(),b[:,2].mean()])
else: J['bag']=J['hips']+[.19,.1,0]
bi=np.argsort(-B,1)[:,:4]; bw=np.take_along_axis(B,bi,1); bw/=bw.sum(1)[:,None]; bq=np.round(bw*255).astype(int); bq[:,0]+=255-bq.sum(1)
oct_=Nn/np.abs(Nn).sum(1)[:,None]; z=oct_[:,2]; xy=oct_[:,:2].copy(); neg=z<0; xy[neg]=(1-np.abs(oct_[neg][:,[1,0]]))*np.where(oct_[neg][:,:2]>=0,1,-1)
n=len(P); assert n<65536; head=json.dumps(dict(n=n,i=I.size,j={k:[round(float(x),4) for x in v] for k,v in J.items()},slots=SLOT,lo=-1.3,hi=2.3)).encode(); head+=b' '*(-(len(head)+4)%4)
q16=np.round((P+1.3)/3.6*65535).astype('<u2')
body=q16.tobytes(); body+=b'\0'*(-len(body)%4); body+=np.round(np.clip(xy,-1,1)*127).astype('i1').tobytes()+np.stack([S_,np.round(ao*255)],1).astype('u1').tobytes(); body+=b'\0'*(-len(body)%4)
body+=bi.astype('u1').tobytes()+bq.astype('u1').tobytes()+np.round(U*255).astype('u1').tobytes(); body+=b'\0'*(-len(body)%4); body+=I.astype('<u2').tobytes()
import base64; open(f'/home/user/wizworld/KananDesert/game/real/{W["id"]}.json','w').write(json.dumps([base64.b64encode(struct.pack('<I',len(head))+head+body).decode()])); print(W['id'],n,'verts',len(I),'tris',{SLOT[s]:int((S_[I[:,0]]==s).sum()) for s in np.unique(S_)},round(time.time()-t0,1),'s',{k:np.round(v,2).tolist() for k,v in J.items()} if W['id']=='dune' else '')
