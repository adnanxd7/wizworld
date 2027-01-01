import numpy as np, bpy, math
def ribbons(name,P,w,side_hint,u=None):
    """flat tapered strips along each row of P [n,L,3]; faces the hint direction"""
    n,L=P.shape[:2]; d=np.gradient(P,axis=1); hint=np.broadcast_to(np.asarray(side_hint).reshape(-1,1,3) if np.asarray(side_hint).ndim==2 else side_hint,P.shape); s=np.cross(d,hint); s/=np.linalg.norm(s,axis=2)[...,None]+1e-9
    tp=np.minimum(1,np.linspace(1.9,.25,L))[None,:,None]*w*.5; A,B=P-s*tp,P+s*tp; V=np.stack([A,B],2).reshape(-1,3); F=[]
    for i in range(n):
        for j in range(L-1): k=(i*L+j)*2; F.append((k,k+1,k+3,k+2))
    me=bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in V],[],F); me.shade_smooth(); o=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(o)
    o['strand']=np.repeat((np.arange(n)*.61803)%1.,L*2).tolist(); o['norm']=[float(x) for x in np.repeat((hint/np.linalg.norm(hint,axis=2)[...,None]).reshape(-1,3),2,0).ravel()]; m=bpy.data.materials.get(name) or bpy.data.materials.new(name); me.materials.append(m); return o
def make(style,V,V0,F,hi,ey,neck,K,h,pts,N0,T,by,obj,N,hairm,wrinkle,fabric,conv,cube,faces):
    hm=bpy.data.materials.get('hair') or bpy.data.materials.new('hair'); out=[]; hv=V[hi]; hc0=V0[hi]; top=hc0[:,1].max(); mid=np.array([0,ey[1]+.25,hc0[:,2].mean()]); M=V[hi][np.argsort(((hc0-mid)**2).sum(1))[:1]]; C=(hv.max(0)+hv.min(0))/2; rs=np.random.default_rng(3)
    Rh=T['head'][0]; f=conv((Rh@np.array([0,0,1.]))[None])[0]; up=np.array([0,0,1.])
    sc=[q for q in F]; roots=pts[:,0]
    if style in('short','bob','bun'):
        off={'short':.17,'bob':.13,'bun':.10}[style]; o=obj('hair',V,sc,hm,offset=K*off,sub=2); wrinkle(o,{'short':.020,'bob':.006,'bun':.004}[style],{'short':55.,'bob':14.,'bun':18.}[style],4); out.append(o)
    if style=='short':
        k=rs.choice(len(pts),900,False); P=pts[k][:,[0,2,4,6]]; P=P[:,:1]+(P-P[:,:1])*.62+N0[k][:,None]*.011; out.append(ribbons('hair',P,.0085,N0[k]+rs.normal(0,.35,(len(k),3))))
    if style=='bob':
        k=rs.choice(len(pts),760,False); R0=pts[k][:,0]; n=N0[k]; L=9; P=np.zeros((len(k),L,3)); c=np.array([C[0],C[1]+.008,0]); jaw=V[hi][:,2].min()+.0; chin=conv(((Rh@np.array([0,ey[1]-1.05,0]))[None]))[0][2]*K
        zend=(V[hi][np.argmin(np.abs(hc0[:,1]-(ey[1]-1.25)))][2])
        side=np.sign(R0[:,0]-c[0]+rs.normal(0,.004,len(k))+.012); rad=np.zeros(len(k))
        for i in range(len(k)):
            p=R0[i]+n[i]*.010; P[i,0]=p; fr=(p-C)@f; z1=zend+rs.normal(0,.007)+.02*max(0,fr/.1); tl=max(.02,p[2]-z1)
            for j in range(1,L):
                t=j/(L-1); z=p[2]-tl*t**1.25; e=np.array([p[0]-c[0],p[1]-c[1]]); 
                az=math.atan2(e[0],-e[1]); lim=1.28+.1*side[i]*0; sg=side[i] if abs(az)<.9 else math.copysign(1,az); g=min(1,t/.34); g=g*g*(3-2*g); az=sg*max(abs(az)*(1 if sg*az>0 else -1),-9) if abs(az)>=lim else az+(sg*(lim+rs.uniform(0,.02))-az)*g      # the front falls to the sides
                e=np.array([math.sin(az),-math.cos(az)]); 
                zz=(z-C[2])/.125; r0=math.sqrt(max(.05,1-min(1,max(zz,0))**2)) ; rx,ry=.090*r0+.004*t,.108*r0+.004*t; r=1/math.sqrt((e[0]/rx)**2+(e[1]/ry)**2)+.014+rs.normal(0,.0022)-.012*max(0,t-.8)
                P[i,j]=(c[0]+e[0]*r,c[1]+e[1]*r,z)
        H=P-np.array([c[0],c[1],0]); H[:,:,2]=(P[:,:,2]-C[2])*.45; H/=np.linalg.norm(H,axis=2)[...,None]; out.append(ribbons('hair',P,.017,H))
    if style=='bun':
        b=C-f*.118+up*.055; bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=14,radius=.040*h,location=b); q=bpy.context.object; q.scale=(1.05,1.,.92); bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); q.data.materials.append(hm); q.data.shade_smooth(); wrinkle(q,.012,26.,7); out.append(q)
        th=rs.random(160)*6.283; ph=rs.random(160)*6.283; L=6; P=np.zeros((160,L,3))
        for j in range(L): a=th+j*.34; P[:,j]=b+np.stack([np.cos(a)*np.cos(ph),np.sin(a)*np.cos(ph),np.sin(ph)+.25*np.sin(a*2)],1)*.0425*h
        H=P-b; H/=np.linalg.norm(H,axis=2)[...,None]; out.append(ribbons('hair',P,.009,H))
        k=rs.choice(len(pts),420,False); R0=pts[k][:,0]; L=6; P=np.zeros((len(k),L,3)); 
        for j in range(L):
            t=j/(L-1); q=R0+(b-R0)*t*.8; d=q-C; l=np.linalg.norm(d,axis=1); r0=np.linalg.norm(R0-C,axis=1)*(1-t)+.118*t; P[:,j]=C+d/l[:,None]*(np.maximum(l,r0)+.0115)[:,None]
        H=P-C; H/=np.linalg.norm(H,axis=2)[...,None]; out.append(ribbons('hair',P,.011,H))
    if style in('wrap','wrapneck'):
        cm=bpy.data.materials.get('wraphead') or bpy.data.materials.new('wraphead')
        lo=ey[1]-.55; G_=faces('body',lambda c:c[1]>ey[1]+.42+max(0,-c[2]+.5)*-.35 and c[1]>lo)
        o=obj('wraphead',V,G_,cm,offset=K*.24,sub=2); wrinkle(o,.022,16.,9,(1,1,2.6)); out.append(o)
        from mathutils import noise as mn
        for q,(dz,tilt,rr,ph) in enumerate(((.050,.30,.020,0.),(.074,-.22,.019,2.),(.040,-.10,.017,4.))):   # twisted rolls of cloth round the brow
            P=[];Fq=[];nu,nv=64,14; c=np.array([C[0],C[1]+.006,0]); ez=V[hi][np.argmin(np.abs(hc0-np.array([.3,ey[1],ey[2]])).sum(1))][2]
            for j in range(nu):
                a=j/nu*2*math.pi; x,y=math.sin(a),math.cos(a)
                for i in range(nv):
                    bb=i/nv*2*math.pi; fo=1+.22*math.sin(bb*3+a*5+ph)+.10*math.sin(bb*6-a*3); ox,oz=math.cos(bb)*rr*fo*.75,math.sin(bb)*rr*fo*1.15
                    P.append((c[0]+x*(.083*h+ox),c[1]+y*(.104*h+ox),ez+dz+tilt*.06*y+.008*math.sin(a+ph)+oz))
            for j in range(nu):
                for i in range(nv): Fq.append((j*nv+i,((j+1)%nu)*nv+i,((j+1)%nu)*nv+(i+1)%nv,j*nv+(i+1)%nv))
            me=bpy.data.meshes.new('roll'); me.from_pydata(P,[],Fq); me.shade_smooth(); ob=bpy.data.objects.new('roll',me); bpy.context.scene.collection.objects.link(ob); me.materials.append(cm); out.append(ob)
        # a little hair at the temples and neck
        o=obj('hair',V,sc,hm,offset=K*.05,sub=0); out.append(o)
    import os,json; W=json.loads(os.environ['WHO'])
    if W.get('beard'):
        g=lambda c:c[2]>.25 and ey[1]-1.45<c[1]<ey[1]-.50-max(0,c[2]-1.15)*.35 and not(abs(c[0])<.24 and ey[1]-.93<c[1]<ey[1]-.72)
        Fb=faces('body',g); bm=bpy.data.materials.get('beard') or bpy.data.materials.new('beard'); o=obj('beard',V,Fb,bm,offset=K*.16,sub=2); wrinkle(o,.012,60.,6); out.append(o)
        tri=np.array([t for q in Fb for t in ((q[0],q[1],q[2]),(q[0],q[2],q[-1]))]); A,B,C2=V[tri[:,0]],V[tri[:,1]],V[tri[:,2]]; nn=np.cross(B-A,C2-A); ar=np.linalg.norm(nn,axis=1); nn/=ar[:,None]+1e-12; nn*=np.sign(((A-C)*nn).sum(1))[:,None]; t=rs.choice(len(tri),700,p=ar/ar.sum()); u,v=rs.random((2,700)); k=u+v>1; u[k],v[k]=1-u[k],1-v[k]; p=A[t]+(B[t]-A[t])*u[:,None]+(C2[t]-A[t])*v[:,None]; l=rs.uniform(.016,.026,700)[:,None]
        P=np.stack([p+nn[t]*.003,p+nn[t]*l*.5-up*l*.4,p+nn[t]*l*.62-up*l*1.0],1); out.append(ribbons('beard',P,.0045,nn[t]))
    if W.get('glasses'):
        gm=bpy.data.materials.get('glasses') or bpy.data.materials.new('glasses')
        for s_ in(-1,1):
            e=V[hi][np.argmin(((hc0-np.array([s_*.33,ey[1],ey[2]+.4]))**2).sum(1))]+f*.020; bpy.ops.mesh.primitive_torus_add(major_radius=.0235,minor_radius=.0013,major_segments=22,minor_segments=5,location=e); q=bpy.context.object; q.rotation_euler=(math.pi/2,0,0); q.data.materials.append(gm); out.append(q)
            a=e+np.array([s_*.0235,0,.004]); b=a+np.array([s_*.014,.095,.004]); out.append(ribbons('glasses',np.linspace(a,b,3)[None],.003,np.array([[s_*1.,0,0]])))
    return out
