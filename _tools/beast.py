"""Models the dragon and the stone guardian: bodies from smooth number fields, wings, horns, teeth, claws, stone plates, bones and skin weights. Unity axes (x right, y up, z forward)."""
import sys,time,json; import numpy as np
from field import *; import amesh
from scipy.spatial import ConvexHull
ART='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'; V3=lambda *a: np.array(a,float)
class Sculpt:
    def __init__(s,lo,hi,h,seed=1): s.F=Field(lo,hi,h,seed); s.d=np.full(s.F.n,3.0,np.float32)
    def sub(s,lo,hi):
        F=s.F; a=[int(np.clip(np.floor((lo[i]-F.lo[i])/F.h),0,F.n[i]-1)) for i in range(3)]; b=[int(np.clip(np.ceil((hi[i]-F.lo[i])/F.h)+1,1,F.n[i])) for i in range(3)]; q=type('S',(),{})(); q.X=F.X[a[0]:b[0]]; q.Y=F.Y[:,a[1]:b[1]]; q.Z=F.Z[:,:,a[2]:b[2]]; return q,(slice(a[0],b[0]),slice(a[1],b[1]),slice(a[2],b[2]))
    def _put(s,f,lo,hi,k,cut=False):
        q,i=s.sub(lo-k*1.3-.06,hi+k*1.3+.06)
        if min(s.d[i].shape)==0: return
        v=f(q); s.d[i]=smax(s.d[i],-v,k) if cut else smin(s.d[i],v,k)
    def ell(s,c,r,k=.2,rot=None,cut=False,mirror=False):
        for m in ((1,-1) if mirror else (1,)):
            c2=V3(*c)*V3(m,1,1); r2=V3(*r); M=np.eye(3) if rot is None else euler(*(V3(*rot)*V3(1,m,m))); e=np.abs(M)@r2
            def f(q,c2=c2,M=M,r2=r2):
                x,y,z=q.X-c2[0],q.Y-c2[1],q.Z-c2[2]; a=[(x*M[0,j]+y*M[1,j]+z*M[2,j])/r2[j] for j in range(3)]; n=np.sqrt(a[0]**2+a[1]**2+a[2]**2); return (n-1)*r2.min()*.9+ (n-1)*(r2.mean()-r2.min())*.35
            s._put(f,c2-e,c2+e,k,cut)
    def cone(s,a,b,ra,rb,k=.2,cut=False,mirror=False,flat=(1,1,1)):
        for m in ((1,-1) if mirror else (1,)):
            A=V3(*a)*V3(m,1,1); B=V3(*b)*V3(m,1,1); R=max(ra,rb); s._put(lambda q,A=A,B=B: capsule(q,A,B,ra,rb),np.minimum(A,B)-R,np.maximum(A,B)+R,k,cut)
    def chain(s,pts,rs,k=.2,mirror=False):
        if len(pts)>2: pts,rs=smoothline(pts,rs)
        for i in range(len(pts)-1): s.cone(pts[i],pts[i+1],rs[i],rs[i+1],k,mirror=mirror)
def smoothline(pts,rs,n=4):
    p=np.array(pts,float); r=np.array(rs,float); q=[];w=[]
    for i in range(len(p)-1):
        a,b,c,d=p[max(i-1,0)],p[i],p[i+1],p[min(i+2,len(p)-1)]; ra,rb,rc,rd=r[max(i-1,0)],r[i],r[i+1],r[min(i+2,len(r)-1)]
        for k in range(n): f=k/n; cr=lambda a,b,c,d: .5*(2*b+(c-a)*f+(2*a-5*b+4*c-d)*f*f+(3*b-a-3*c+d)*f**3); q.append(cr(a,b,c,d)); w.append(cr(ra,rb,rc,rd))
    q.append(p[-1]); w.append(r[-1]); return [tuple(x) for x in q],w
def euler(x,y,z):
    a,b,c=np.radians([x,y,z]); X=np.array([[1,0,0],[0,np.cos(a),-np.sin(a)],[0,np.sin(a),np.cos(a)]]); Y=np.array([[np.cos(b),0,np.sin(b)],[0,1,0],[-np.sin(b),0,np.cos(b)]]); Z=np.array([[np.cos(c),-np.sin(c),0],[np.sin(c),np.cos(c),0],[0,0,1]]); return Y@X@Z
def octa(N):
    n=N/np.maximum(np.abs(N).sum(1),1e-9)[:,None]; u=n[:,:2].copy(); w=n[:,2]<0; q=(1-np.abs(n[:,[1,0]]))*np.where(n[:,:2]>=0,1,-1); u[w]=q[w]; return u.astype(np.float32)
class Rig:
    def __init__(s): s.n=[];s.p=[];s.a=[];s.b=[];s.r=[]
    def add(s,name,parent,a,b,r=.3): s.n.append(name); s.p.append(s.n.index(parent) if parent else -1); s.a.append(V3(*a)); s.b.append(V3(*b)); s.r.append(r)
    def pair(s,name,parent,a,b,r=.3):
        for m,c in ((-1,'L'),(1,'R')): s.add(name+c,parent+c if parent+c in s.n else parent,V3(*a)*V3(m,1,1),V3(*b)*V3(m,1,1),r)
    def mats(s):
        o=[]
        for a in s.a: m=np.eye(4); m[:3,3]=a; o.append(m)
        return o
    def weights(s,P,only=None,sig=.16):
        """soft weights from the distance to each bone; a point only listens to its nearest bone and that bone's neighbours"""
        nb=len(s.n); D=np.full((len(P),nb),1e3)
        for i in range(nb):
            if only and not only(s.n[i]): continue
            a,b=s.a[i],s.b[i]; d=b-a; t=np.clip(((P-a)@d)/max(d@d,1e-6),0,1); D[:,i]=np.linalg.norm(P-a-t[:,None]*d,axis=1)/s.r[i]
        near=D.argmin(1); adj=np.eye(nb,dtype=bool)
        for i,p in enumerate(s.p):
            if p>=0: adj[i,p]=adj[p,i]=True
        W=np.exp(-np.square(np.maximum(D-D.min(1)[:,None],0))/(2*sig*sig*6))*adj[near]; return s.top(W)
    def top(s,W):
        i=np.argsort(-W,1)[:,:4]; w=np.take_along_axis(W,i,1); w[w<.01]=0; w/=np.maximum(w.sum(1),1e-9)[:,None]; return w.astype(np.float32),i.astype(np.int32)
    def rigid(s,n,name): w=np.zeros((n,4),np.float32); w[:,0]=1; i=np.zeros((n,4),np.int32); i[:,0]=s.n.index(name); return w,i
class Parts:
    def __init__(s,rig): s.rig=rig; s.V=[];s.N=[];s.C=[];s.T=[];s.M=[];s.W=[];s.I=[];s.n=0
    def add(s,P,T,N,C,mat,wi): s.V.append(np.asarray(P,np.float32)); s.N.append(np.asarray(N,np.float32)); s.C.append(np.asarray(C,np.float32)); s.T.append(np.asarray(T)+s.n); s.M+=[mat]*len(T); s.W.append(wi[0]); s.I.append(wi[1]); s.n+=len(P)
    def piece(s,name):
        V,N,C,T,W,I=[np.concatenate(x) for x in (s.V,s.N,s.C,s.T,s.W,s.I)]; M=np.array(s.M); r=s.rig; return amesh.Piece(name,V,{m:T[M==m] for m in dict.fromkeys(s.M)},N=N,C=C,uv=octa(N),rest=V,skin=(r.n,r.p,r.mats(),W,I))
def mesh(sc,smooth=.55,facet=None,normals='field'):
    F=sc.F; d=nd.gaussian_filter(sc.d,smooth) if smooth else sc.d; f=-d
    if facet is not None: f=f+facet
    P,T=nets(f,F); g=grad(f,F,P); fn=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); 
    if (np.einsum('ij,ij->i',fn,g[T[:,0]])>0).mean()<.5: T=T[:,[0,2,1]]
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
    _,lab=connected_components(coo_matrix((np.ones(len(T)*2),(np.r_[T[:,0],T[:,1]],np.r_[T[:,1],T[:,2]])),(len(P),len(P))),False); big=np.bincount(lab).argmax(); T=T[lab[T[:,0]]==big]; u,iv=np.unique(T,return_inverse=True); P=P[u]; T=iv.reshape(-1,3)
    N=fnormals(P,T) if normals=='face' else g[u]; A=occl(f,F,P,N,(.05,.12,.25,.5),(.25,.25,.25,.25)); K=curve(P,T,fnormals(P,T)); C=np.ones((len(P),4),np.float32); C[:,0]=np.clip(.15+.85*A,0,1); C[:,1]=np.clip(K*3,0,1); C[:,2]=0; C[:,3]=np.clip(-K*5-.55,0,1); return P,T,N,C
def spike(a,b,r,seg=7,rings=5,bend=(0,0,0),flat=1.0,tip=.0):
    """a curved horn, tooth or claw"""
    a,b,bend=V3(*a),V3(*b),V3(*bend); d=b-a; t=np.linspace(0,1,rings+1); up=np.cross(d,[.31,.2,.93]); up/=np.linalg.norm(up); sd=np.cross(d/np.linalg.norm(d),up); V=[]; 
    for k in t:
        c=a+d*k+bend*np.sin(np.pi*k)*1.0; q=r*((1-k)**.75*(1-tip)+tip) if k<1 else r*tip*.5; an=np.arange(seg)/seg*2*np.pi; V.append(c+(up*np.cos(an)[:,None]+sd*np.sin(an)[:,None]*flat)*q)
    V=np.concatenate(V); T=[]
    for i in range(rings):
        for j in range(seg): p=i*seg+j; q=i*seg+(j+1)%seg; T+=[[p,q+seg,q],[p,p+seg,q+seg]]
    T=np.array(T); N=fnormals(V,T); c=np.repeat([a+d*k+bend*np.sin(np.pi*k) for k in t],seg,0)
    if np.einsum('ij,ij->i',N,V-c).sum()<0: T=T[:,[0,2,1]]; N=-N
    C=np.ones((len(V),4)); C[:,0]=np.clip(.35+np.repeat(t,seg)*1.2,0,1); C[:,1]=np.repeat(t,seg)*.6; C[:,2]=0; C[:,3]=0; return V,T,N,C
def shard(r,size,seed):
    """a broken slab of stone with bevelled edges"""
    q=r.standard_normal((16,3)); q/=np.linalg.norm(q,axis=1)[:,None]; q=q*np.array(size)*r.uniform(.82,1.1,(16,1)); h=ConvexHull(q); pts=[]
    for f,e in zip(h.simplices,h.equations): c=q[f].mean(0); pts+= [q[i]*.9+c*.1 for i in f]
    pts=np.array(pts); h=ConvexHull(pts); V=[];N=[];T=[];C=[]
    for f,e in zip(h.simplices,h.equations):
        t=pts[f]; n=np.cross(t[1]-t[0],t[2]-t[0]); f2=t if n@e[:3]>0 else t[::-1]; ar=np.linalg.norm(n); o=len(V); V+=list(f2); N+=[e[:3]]*3; T.append([o,o+1,o+2]); C+=[[1,.75 if ar<np.prod(size)**(2/3)*.12 else .12,0,0]]*3
    return np.array(V),np.array(T),np.array(N),np.array(C,float)
def grid(fn,nu,nv,w,mat,parts,thin=1.0,edge=None):
    """a two-sided skin from a function of (u,v) with weights from another function"""
    u,v=np.meshgrid(np.linspace(0,1,nu+1),np.linspace(0,1,nv+1),indexing='ij'); P=fn(u.ravel(),v.ravel()); q=np.arange((nu+1)*(nv+1)).reshape(nu+1,nv+1); a,b,c,d=q[:-1,:-1].ravel(),q[1:,:-1].ravel(),q[1:,1:].ravel(),q[:-1,1:].ravel(); T=np.r_[np.c_[a,b,c],np.c_[a,c,d]]; A=np.linalg.norm(np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]),axis=1); T=T[A>1e-7]; N=fnormals(P,T); 
    flip=N[:,1].sum()<0; T=T[:,[0,2,1]] if flip else T; N=-N if flip else N; C=np.ones((len(P),4)); C[:,0]=.95; C[:,1]=0; C[:,2]=thin; C[:,3]=0; W=parts.rig.top(w(u.ravel(),v.ravel(),P)); parts.add(P,T,N,C,mat,W); parts.add(P-N*.012,T[:,[0,2,1]],-N,C,mat,W)
# =================================================================== the dragon
def dragon():
    t0=time.time(); r=np.random.default_rng(3); g=Rig()
    spine=[(0,.05,-.9),(0,.0,.35),(0,.12,1.6),(0,.42,2.9)]; neck=[(0,.42,2.9),(0,.78,3.9),(0,1.16,4.85),(0,1.48,5.75),(0,1.68,6.6),(0,1.74,7.4),(0,1.70,8.15)]; tail=[(0,.05,-.9),(0,.0,-1.9),(0,-.08,-2.95),(0,-.18,-4.0),(0,-.27,-5.1),(0,-.33,-6.2),(0,-.35,-7.3),(0,-.33,-8.4),(0,-.28,-9.5),(0,-.2,-10.6)]
    g.add('root',None,spine[1],spine[0],.8); g.add('spine1','root',spine[1],spine[2],.95); g.add('chest','spine1',spine[2],spine[3],1.0)
    for i in range(6): g.add('neck%d'%i,'chest' if i==0 else 'neck%d'%(i-1),neck[i],neck[i+1],.55-.04*i)
    H=V3(0,1.70,8.15); HS=1.32; g.add('head','neck5',H,H+V3(0,0,1.8)*HS,.4); g.add('jaw','head',H+V3(0,-.10,.30)*HS,H+V3(0,-.24,1.7)*HS,.2)
    for i in range(9): g.add('tail%d'%i,'root' if i==0 else 'tail%d'%(i-1),tail[i],tail[i+1],max(.12,.55-.055*i))
    S,E,Wr=(.72,.72,2.55),(2.75,1.02,1.75),(5.7,1.30,2.95); F=[[(5.7,1.3,2.95),(8.3,1.42,3.45),(10.7,1.38,3.35),(12.9,1.22,2.75)],[(5.7,1.3,2.95),(7.9,1.36,2.1),(9.9,1.26,.75),(11.5,1.05,-.95)],[(5.7,1.3,2.95),(7.1,1.3,1.3),(8.3,1.16,-.7),(9.1,.95,-2.7)],[(5.7,1.3,2.95),(6.1,1.24,.9),(6.25,1.05,-1.3),(6.1,.85,-3.4)]]; Rb=(2.65,.62,-3.1); Hp=(.52,.12,-1.5)
    g.pair('arm','chest',S,E,.32); g.pair('fore','arm',E,Wr,.28); g.pair('trail','arm',E,Rb,.2)
    for k in range(4):
        for j in range(3): g.pair('f%d%d'%(k,j),'fore' if j==0 else 'f%d%d'%(k,j-1),F[k][j],F[k][j+1],.12)
    hp,kn,an,ft=(.55,-.10,-.35),(.98,-1.15,.40),(.92,-2.10,-.62),(.92,-2.75,-.05); g.pair('thigh','root',hp,kn,.5); g.pair('shin','thigh',kn,an,.3); g.pair('foot','shin',an,ft,.2)
    pa=Parts(g)
    # ---- body
    s=Sculpt((-1.75,-3.25,-11.0),(1.75,3.0,8.9),.045)
    s.ell((0,.05,-.35),(.72,.66,1.15),.4); s.ell((0,.02,1.0),(.86,.84,1.55),.5); s.ell((0,.24,2.35),(.98,1.04,1.20),.45); s.ell((0,-.42,2.35),(.52,.62,1.15),.35); s.ell((0,.95,2.4),(.55,.36,1.1),.3)
    s.ell((.78,.62,2.45),(.40,.46,.72),.3,rot=(0,20,10),mirror=True); s.ell((.55,-.12,2.95),(.42,.52,.55),.3,mirror=True)          # shoulders and breast
    s.chain(neck,[.78,.68,.60,.54,.49,.46,.44],.24); s.chain(tail,[.60,.50,.42,.35,.285,.225,.17,.125,.085,.045],.2)
    s.chain([(.26,p[1]+.16,p[2]) for p in neck],[.30,.27,.24,.21,.19,.18,.17],.18,mirror=True); s.chain([(0,p[1]-.30+.03*i,p[2]) for i,p in enumerate(neck)],[.46,.40,.34,.30,.27,.25,.24],.16)
    s.ell((.64,-.44,-.20),(.50,.92,.74),.3,rot=(-28,0,14),mirror=True); s.chain([(.80,-.75,.05),kn],[.46,.32],.2,mirror=True); s.chain([kn,(.96,-1.50,-.02),an],[.30,.29,.165],.14,mirror=True); s.chain([an,ft],[.14,.135],.1,mirror=True)
    for tx,tz in ((-.26,.42),(0,.52),(.26,.42)): s.cone(ft,(ft[0]+tx,-2.93,ft[2]+tz),.12,.075,.07,mirror=True)
    s.cone(ft,(ft[0]-.02,-2.86,ft[2]-.42),.10,.06,.06,mirror=True)
    s.chain([S,(1.75,.92,2.12),E],[.40,.31,.23],.25,mirror=True)
    n1=s.F.noise(.55,3); n2=s.F.noise(.16,4); P,T,N,C=mesh(s,.6,facet=.018*n1+.008*n2); w=g.weights(P,only=lambda n: not n.startswith(('head','jaw','f0','f1','f2','f3','fore','trail'))); pa.add(P,T,N,C,'Beast/DragonHide',w); print('body',len(T),'%.0fs'%(time.time()-t0))
    # ---- arms beyond the elbow, wing fingers
    for m,c in ((-1,'L'),(1,'R')):
        mm=V3(m,1,1)
        def bar(pts,rs,bones,seg=8,mat='Beast/DragonHide'):
            pts=[V3(*p)*mm for p in pts]; n=len(pts); q=[]; tt=np.linspace(0,n-1,(n-1)*6+1)
            for t in tt: i=min(int(t),n-2); f=t-i; a,b,cc,d=pts[max(i-1,0)],pts[i],pts[i+1],pts[min(i+2,n-1)]; q.append(.5*(2*b+(cc-a)*f+(2*a-5*b+4*cc-d)*f*f+(3*b-a-3*cc+d)*f**3))
            q=np.array(q); rr=np.interp(tt,range(n),rs); d=np.gradient(q,axis=0); d/=np.linalg.norm(d,axis=1)[:,None]; up=np.cross(d,np.cross([0,1,0],d)); up/=np.linalg.norm(up,axis=1)[:,None]; sd=np.cross(d,up); an=np.arange(seg)/seg*2*np.pi; V=(q[:,None]+(up[:,None]*np.cos(an)[None,:,None]+sd[:,None]*np.sin(an)[None,:,None])*rr[:,None,None]).reshape(-1,3); T=[]
            for i in range(len(q)-1):
                for j in range(seg): a=i*seg+j; b=i*seg+(j+1)%seg; T+=[[a,b,b+seg],[a,b+seg,a+seg]]
            T=np.array(T); N=fnormals(V,T); cen=np.repeat(q,seg,0)
            if np.einsum('ij,ij->i',N,V-cen).sum()<0: T=T[:,[0,2,1]]; N=-N
            C=np.ones((len(V),4)); C[:,1]=.25; C[:,2]=0; C[:,3]=0; pa.add(V,T,N,C,mat,g.weights(V,only=lambda n: n in bones,sig=.4))
        bar([(1.30,.84,2.30),(2.0,.95,2.02),E,(4.2,1.22,2.45),Wr],[.36,.30,.235,.20,.17],['chest','arm'+c,'fore'+c],12)
        for k in range(4): bar(F[k],[.135,.095,.065,.025],['fore'+c]+['f%d%d'%(k,j)+c for j in range(3)],7)
        V,T,N,C=spike(V3(*Wr)*mm+V3(0,.05,.05),V3(6.1*m,1.55,3.75),.11,bend=(0,.12,0)); pa.add(V,T,N,C,'Beast/Horn',g.rigid(len(V),'fore'+c))
        # ---- wing skin
        ix=g.n.index; nb=len(g.n)
        def curve_(k,u):
            q=np.array([V3(*p)*mm for p in F[k]]); t=np.clip(u,0,1)*3; i=np.minimum(t.astype(int),2); f=(t-i)[:,None]; return q[i]*(1-f)+q[i+1]*f
        def fw(k,u,W,s_): t=np.clip(u,0,.999)*3; i=t.astype(int); W[np.arange(len(u)),[ix('f%d%d'%(k,j)+c) for j in i]]+=s_
        for k in range(3):
            def P_(u,v,k=k):
                e=1-.17*np.sin(np.pi*v)**.8; uu=u*e; a,b=curve_(k,uu),curve_(k+1,uu); p=a*(1-v)[:,None]+b*v[:,None]; p[:,1]-=.34*np.sin(np.pi*v)*np.sin(np.pi*np.clip(uu,0,1))**.7*(1+.3*np.sin(u*9+k)); return p
            def W_(u,v,P,k=k): W=np.zeros((len(u),nb)); fw(k,u,W,1-v); fw(k+1,u,W,v); return W
            grid(P_,22,12,W_,'Beast/DragonWing',pa)
        def P4(u,v):      # last finger to the elbow
            st=V3(*Wr)*mm*(1-v)[:,None]+V3(*E)*mm*v[:,None]; tip=V3(*F[3][3])*mm; en=tip*(1-v)[:,None]+V3(*Rb)*mm*v[:,None]; uu=u*(1-.15*np.sin(np.pi*v)); a=curve_(3,uu)-V3(*Wr)*mm; lin=(tip-V3(*Wr)*mm)*uu[:,None]; p=st+(en-st)*uu[:,None]+(a-lin)*(1-v)[:,None]; p[:,1]-=.40*np.sin(np.pi*v)*np.sin(np.pi*uu)**.7; return p
        def W4(u,v,P): W=np.zeros((len(u),nb)); fw(3,u,W,(1-v)*np.clip(u*4,0,1)); W[:,ix('fore'+c)]+=(1-v)*(1-np.clip(u*4,0,1))+v*(1-v)*(1-u); W[:,ix('trail'+c)]+=v*np.clip(u*3,0,1); W[:,ix('arm'+c)]+=v*(1-np.clip(u*3,0,1)); return W
        grid(P4,22,12,W4,'Beast/DragonWing',pa)
        def P5(u,v):      # elbow to the side of the body
            st=V3(*E)*mm*(1-v)[:,None]+V3(.55*m,.55,2.1)*v[:,None]; en=V3(*Rb)*mm*(1-v)[:,None]+V3(*Hp)*mm*v[:,None]; uu=u*(1-.12*np.sin(np.pi*v)); p=st+(en-st)*uu[:,None]; p[:,1]-=.26*np.sin(np.pi*v)*np.sin(np.pi*uu)**.7; return p
        def W5(u,v,P): W=np.zeros((len(u),nb)); W[:,ix('trail'+c)]+=(1-v)*np.clip(u*3,0,1); W[:,ix('arm'+c)]+=(1-v)*(1-np.clip(u*3,0,1)); W[:,ix('chest')]+=v*(1-u)**2; W[:,ix('spine1')]+=v*2*u*(1-u); W[:,ix('root')]+=v*u*u; return W
        grid(P5,18,12,W5,'Beast/DragonWing',pa)
        def P6(u,v):      # small skin in front of the arm
            a=np.where((u<.5)[:,None],V3(*S)*mm*(1-2*u)[:,None]+V3(*E)*mm*(2*u)[:,None],V3(*E)*mm*(2-2*u)[:,None]+V3(*Wr)*mm*(2*u-1)[:,None]); st=V3(.7*m,.75,3.0)*(1-u)[:,None]+V3(*Wr)*mm*u[:,None]; st[:,2]-=.5*np.sin(np.pi*u); return a*(1-v)[:,None]+st*v[:,None]
        def W6(u,v,P): W=np.zeros((len(u),nb)); W[:,ix('fore'+c)]+=np.clip(u*1.6-.4,0,1); W[:,ix('arm'+c)]+=np.clip(1.4-u*1.6,0,1)*(1-.5*v*(1-u)); W[:,ix('chest')]+=.6*v*(1-u)**2; return W
        grid(P6,18,6,W6,'Beast/DragonWing',pa,.8)
    # ---- head
    s=Sculpt((-.75,-.55,-.65),(.75,.75,2.15),.021); 
    s.ell((0,.06,.05),(.33,.36,.55),.12); s.ell((0,.10,.42),(.35,.30,.46),.10); s.ell((0,.05,.90),(.27,.22,.50),.10); s.ell((0,.0,1.32),(.215,.165,.42),.08); s.ell((0,-.02,1.66),(.185,.135,.26),.06); s.ell((0,.21,1.0),(.09,.07,.62),.06,rot=(6,0,0))
    s.ell((.255,.265,.62),(.085,.075,.34),.05,rot=(8,-10,0),mirror=True); s.ell((.285,-.10,.36),(.13,.20,.32),.08,mirror=True); s.ell((.105,.085,1.70),(.062,.052,.11),.035,mirror=True); s.ell((.20,-.05,1.0),(.07,.09,.40),.05,mirror=True)
    s.ell((.305,.150,.70),(.080,.060,.115),.025,cut=True,mirror=True); s.ell((.262,.232,.68),(.07,.035,.20),.02,rot=(10,-8,-10),mirror=True); s.ell((.265,.075,.70),(.05,.028,.15),.02,mirror=True); s.ell((.125,.085,1.80),(.026,.022,.05),.015,cut=True,mirror=True); F_=s.F; ym=-.125-.03*np.sin(np.clip((F_.Z-.6)/1.2,0,1)*np.pi)-1.2*ss(.50,.30,F_.Z); s.d=smax(s.d,(ym-F_.Y)*np.ones_like(s.d),.025); n1=F_.noise(.12,5); n2=F_.noise(.05,6)
    P,T,N,C=mesh(s,.5,facet=.006*n1+.003*n2); pa.add(P*HS+H,T,N,C,'Beast/DragonHide',g.rigid(len(P),'head')); print('head',len(T))
    s=Sculpt((-.6,-.6,.0),(.6,.15,2.0),.021); s.ell((0,-.20,.42),(.27,.14,.36),.08); s.ell((0,-.245,.88),(.215,.105,.46),.08); s.ell((0,-.24,1.30),(.175,.085,.40),.06); s.ell((0,-.215,1.58),(.14,.07,.18),.05); s.ell((.20,-.21,.75),(.05,.07,.5),.04,mirror=True); F_=s.F; s.d=smax(s.d,F_.Y-(-.165-.03*np.sin(np.clip((F_.Z-.6)/1.2,0,1)*np.pi))*np.ones_like(s.d),.02); P,T,N,C=mesh(s,.5,facet=.005*F_.noise(.1,8)); pa.add(P*HS+H,T,N,C,'Beast/DragonHide',g.rigid(len(P),'jaw'))
    def add(q,mat,bone,off=None): V,T,N,C=q; pa.add(V*HS+H if off is None else V+off,T,N,C,mat,g.rigid(len(V),bone))
    for m in (-1,1):
        for (a,b,rr,bd) in (((.19,.30,.10),(.62,.98,-1.55),.115,(0,-.16,-.10)),((.30,.12,.0),(.72,.34,-1.0),.08,(.05,-.05,0)),((.34,-.12,.12),(.66,-.10,-.62),.06,(.05,0,0)),((.33,-.24,.30),(.52,-.42,-.22),.045,(.03,0,0)),((.27,.34,.60),(.36,.52,.36),.045,(0,.02,0))): add(spike(V3(*a)*V3(m,1,1),V3(*b)*V3(m,1,1),rr,9,9,V3(*bd)*V3(m,1,1)),'Beast/Horn','head')
        for i,z in enumerate(np.linspace(.62,1.78,13)):
            x=np.interp(z,[.6,1.0,1.4,1.7,1.82],[.24,.225,.185,.15,.09])*m; L=(.07,.12,.08,.17 if 8<i<11 else .10)[i%4]; add(spike((x,-.12,z),(x*1.02,-.14-L,z+.03),.022+.03*L*2,6,3,(0,0,.012)),'Beast/Tooth','head'); add(spike((x*.88,-.17,z+.045),(x*.92,-.15+L*.72,z+.06),.018+.03*L,6,3),'Beast/Tooth','jaw')
        for sx,sz in ((-.26,.42),(0,.52),(.26,.42)): 
            q=V3(ft[0]*m+sx,-2.93,ft[2]+sz); add(spike(q,q+V3(sx*.5,-.30,.24),.065,7,5,(0,.10,.03)),'Beast/Horn','foot'+('L' if m<0 else 'R'),V3(0,0,0))
        q=V3(ft[0]*m,-2.86,ft[2]-.42); add(spike(q,q+V3(0,-.28,-.16),.05,7,4,(0,.07,0)),'Beast/Horn','foot'+('L' if m<0 else 'R'),V3(0,0,0))
    # ---- spines down the back
    line=[V3(*p) for p in tail[::-1]]+[V3(*p) for p in spine[1:]]+[V3(*p) for p in neck[1:]]; line=np.array(line); L=np.r_[0,np.cumsum(np.linalg.norm(np.diff(line,axis=0),axis=1))]; rad=np.interp(L,L,[.045,.085,.125,.17,.225,.285,.35,.42,.50,.60]+[.80,1.0,1.12]+[.68,.60,.54,.49,.46,.44]) if len(L)==19 else None
    x=.4
    while x<L[-1]-.2:
        c=np.array([np.interp(x,L,line[:,k]) for k in range(3)]); rr=np.interp(x,L,rad); big=.16+.42*np.exp(-((x-L[11])/3.6)**2)+.16*np.exp(-((x-L[-1])/1.6)**2); base=c+V3(0,rr*.90,0); w=g.weights(c[None],only=lambda n: n.startswith(('tail','root','spine','chest','neck'))); V,T,N,C=spike(base-V3(0,.05,0),base+V3(0,big*.85,-big*.75),big*.26,7,5,(0,.02,big*.10),flat=.45); pa.add(V,T,N,C,'Beast/Horn',(np.repeat(w[0],len(V),0),np.repeat(w[1],len(V),0))); x+=.30+big*.45
    p=pa.piece('dragon'); amesh.write(ART+'dragon.amesh',[p]); json.dump({'eyes':[(H+V3(m*.250,.150,.700)*HS).tolist() for m in (-1,1)],'eye_r':.092},open(ART+'dragon.json','w')); print('dragon',len(p.V),'verts',sum(len(t) for t in p.tris.values()),'tris','%.0fs'%(time.time()-t0))
# =================================================================== the guardian of the ruins
def guardian():
    t0=time.time(); r=np.random.default_rng(8); g=Rig(); sp=[(0,1.42,-1.0),(0,1.58,-.25),(0,1.74,.45),(0,1.84,1.0)]; nk=[(0,1.84,1.0),(0,2.02,1.42),(0,2.08,1.80)]
    g.add('root',None,sp[0],sp[1],.5); g.add('spine1','root',sp[1],sp[2],.55); g.add('chest','spine1',sp[2],sp[3],.6); g.add('neck0','chest',nk[0],nk[1],.4); g.add('neck1','neck0',nk[1],nk[2],.38); H=V3(*nk[2]); g.add('head','neck1',H,H+V3(0,-.12,.8),.3); g.add('jaw','head',H+V3(0,-.16,.12),H+V3(0,-.34,.72),.14)
    tl=[(0,1.42,-1.25),(0,1.30,-1.70),(0,1.10,-2.12),(0,.90,-2.55),(0,.76,-3.0),(0,.70,-3.45)]
    for i in range(5): g.add('tail%d'%i,'root' if i==0 else 'tail%d'%(i-1),tl[i],tl[i+1],.2-.025*i)
    sh,el,wr,pw=(.44,1.62,.88),(.60,.98,.58),(.54,.36,.92),(.54,.09,1.10); hp,kn,hk,ph=(.34,1.36,-1.08),(.50,.86,-.62),(.44,.46,-1.36),(.44,.09,-1.14)
    g.pair('arm','chest',sh,el,.32); g.pair('fore','arm',el,wr,.22); g.pair('hand','fore',wr,pw,.18); g.pair('thigh','root',hp,kn,.32); g.pair('shin','thigh',kn,hk,.18); g.pair('foot','shin',hk,ph,.16); pa=Parts(g)
    s=Sculpt((-1.25,-.05,-3.75),(1.25,2.85,3.0),.0235)
    s.ell((0,1.38,-1.0),(.40,.40,.55),.14); s.ell((0,1.46,-.35),(.40,.42,.75),.16); s.ell((0,1.62,.45),(.56,.60,.72),.16); s.ell((0,1.30,.75),(.36,.42,.55),.12); s.ell((0,1.98,.75),(.36,.26,.55),.12); s.chain(nk,[.44,.36,.30],.12); s.ell((0,1.72,1.35),(.26,.36,.36),.1)
    s.ell((.50,1.62,.80),(.27,.44,.36),.10,rot=(12,0,8),mirror=True); s.chain([(.56,1.40,.72),el],[.25,.185],.07,mirror=True); s.chain([el,(.60,.70,.72),wr],[.19,.185,.125],.05,mirror=True); s.chain([wr,pw],[.13,.13],.05,mirror=True)
    s.ell((.36,1.22,-.98),(.24,.44,.38),.10,rot=(-24,0,8),mirror=True); s.chain([(.44,1.02,-.80),kn],[.22,.165],.07,mirror=True); s.chain([kn,(.50,.68,-.98),hk],[.165,.14,.095],.05,mirror=True); s.chain([hk,ph],[.10,.11],.05,mirror=True)
    for c,z0 in ((pw,.22),(ph,.18)):
        for tx,tz in ((-.15,z0*.8),(-.05,z0*1.15),(.06,z0*1.15),(.16,z0*.8)): s.cone(c,(c[0]+tx,.075,c[2]+tz),.10,.065,.035,mirror=True)
    s.chain(tl,[.20,.155,.12,.095,.07,.05],.06)
    for i in range(1,6): s.ell(tl[i],(.13-.012*i,.12-.012*i,.12),.02)
    # head: a broad carved mask with a heavy brow
    def h(c): return tuple(H+V3(*c))
    s.ell(h((0,.02,.12)),(.30,.29,.34),.08); s.ell(h((0,-.04,.38)),(.19,.17,.30),.05); s.ell(h((0,-.085,.58)),(.145,.115,.17),.03); s.ell(h((.150,.120,.35)),(.150,.060,.20),.025,rot=(16,-26,-18),mirror=True); s.ell(h((.22,-.02,.30)),(.07,.05,.16),.03,rot=(-10,-20,0),mirror=True); s.ell(h((.24,-.10,.16)),(.11,.17,.22),.05,mirror=True); s.ell(h((0,.10,.50)),(.05,.05,.26),.03,rot=(16,0,0)); s.ell(h((.158,.045,.43)),(.066,.034,.080),.015,cut=True,mirror=True); s.ell(h((.05,-.02,.73)),(.024,.018,.04),.01,cut=True,mirror=True)
    s.ell(h((0,-.27,.32)),(.155,.075,.34),.04); s.ell(h((0,-.265,.55)),(.115,.055,.13),.03); F_=s.F; Hz=F_.Z-H[2]; Hy=F_.Y-H[1]; slot=np.maximum(np.maximum(np.abs(Hy+.185+.03*np.sin(np.clip((Hz-.2)/.6,0,1)*3.1))-.022,.24-Hz),-(.95-Hz)*0-1); s.d=smax(s.d,-np.where(np.abs(F_.X)<.4,slot,1.0)*np.ones_like(s.d),.012)
    near=np.abs(s.d)<.14; hd=np.exp(-(((F_.X)/.42)**2+((F_.Y-H[1])/.42)**2+((F_.Z-H[2]-.4)/.6)**2)); big=Chunks(F_,s.d,.17,4,.9,.55); small=Chunks(F_,s.d,.075,5); f1,g1=big.grid(F_,near); f2,g2=small.grid(F_,near); wob=F_.noise(.09,12)*.010
    fc=(f1*.036*(1-.55*hd)+f2*.010-.030*ss(.034,.004,g1+wob)*(1-.35*hd)-.006*ss(.012,.0,g2)); fc=np.where(near,fc,0)
    P,T,N,C=mesh(s,.45,facet=fc+.005*F_.noise(.08,9)*near,normals='face'); C[:,3]=np.clip((big.at(P)[1]+sample(wob,F_,P))/.06,0,1); w=g.weights(P,sig=.13); jw=(P[:,2]-H[2]>.24)&(P[:,1]-H[1]<-.185)&(np.abs(P[:,0])<.36)&(P[:,1]-H[1]>-.42); hd=(P[:,2]-H[2]>.02)&(P[:,1]>H[1]-.5)
    ww,ii=w; ih,ij=g.n.index('head'),g.n.index('jaw')
    for m_,k in ((hd,ih),(jw,ij)): ww[m_]=0; ww[m_,0]=1; ii[m_]=0; ii[m_,0]=k
    pa.add(P,T,N,C,'Beast/Guardian',(ww,ii)); print('body',len(T),'%.0fs'%(time.time()-t0))
    def add(q,mat,bone,off=(0,0,0)): V,T,N,C=q; pa.add(V+V3(*off),T,N,C,mat,g.rigid(len(V),bone))
    # plates of broken stone
    for (c,size,rot,bone) in (((0,2.32,.55),(.24,.30,.34),(-24,0,0),'chest'),((0,2.34,.95),(.21,.28,.28),(-30,0,4),'chest'),((0,2.14,.05),(.25,.24,.33),(-18,0,-4),'spine1'),((0,1.98,-.45),(.23,.21,.30),(-14,0,5),'spine1'),((0,1.84,-.90),(.20,.18,.27),(-8,0,-3),'root'),((0,1.70,-1.28),(.16,.14,.22),(12,0,2),'root'),((0,2.42,1.32),(.17,.24,.22),(-34,0,0),'neck0')):
        q=shard(r,size,0); M=euler(*rot); add((q[0]@M.T,q[1],q[2]@M.T,q[3]),'Beast/GuardianStone',bone,c)
    for m,cc in ((-1,'L'),(1,'R')):
        for (c,size,rot,bone) in (((.70,1.90,.78),(.15,.32,.34),(-10,0,24),'arm'),((.68,2.06,.44),(.12,.24,.26),(-18,0,30),'chest'),((.78,1.52,.72),(.10,.24,.24),(4,0,8),'arm'),((.74,.88,.62),(.075,.22,.16),(18,0,4),'fore'),((.62,1.42,-1.00),(.10,.28,.26),(-16,0,14),'thigh'),((.42,1.78,-.10),(.12,.17,.28),(-8,0,34),'spine1')):
            q=shard(r,size,0); M=euler(rot[0],rot[1]*m,-rot[2]*m); add((q[0]@M.T,q[1],q[2]@M.T,q[3]),'Beast/GuardianStone',bone+(cc if bone in('arm','fore','thigh') else ''),V3(*c)*V3(m,1,1))
        # horns, teeth and claws
        for (a,b,rr,bd) in (((.17,.20,.10),(.46,.62,-.62),.085,(.06,.02,.10)),((.25,.08,.02),(.56,.12,-.42),.055,(.06,-.02,0)),((.26,-.12,.05),(.44,-.24,-.26),.042,(.03,0,0))): add(spike(H+V3(*a)*V3(m,1,1),H+V3(*b)*V3(m,1,1),rr,8,8,V3(*bd)*V3(m,1,1)),'Beast/GuardianHorn','head')
        for i,z in enumerate((.38,.455,.53,.60,.665)): x=(.150,.142,.130,.108,.07)[i]*m; L=(.05,.06,.05,.10,.06)[i]; add(spike(H+V3(x,-.165,z),H+V3(x,-.175-L,z+.012),.017+L*.10,6,3),'Beast/GuardianHorn','head'); add(spike(H+V3(x*.88,-.215,z+.035),H+V3(x*.9,-.20+L*.7,z+.04),.016,6,3),'Beast/GuardianHorn','jaw')
        for c,z0,bn in ((pw,.22,'hand'),(ph,.18,'foot')):
            for tx,tz in ((-.15,z0*.8),(-.05,z0*1.15),(.06,z0*1.15),(.16,z0*.8)): q=V3((c[0]+tx)*m,.085,c[2]+tz+.04); add(spike(q,q+V3(0,-.07,.13),.034,7,4,(0,.035,0)),'Beast/GuardianHorn',bn+cc)
    p=pa.piece('guardian'); amesh.write(ART+'guardian.amesh',[p]); json.dump({'eyes':[(H+V3(m*.138,.045,.415)).tolist() for m in (-1,1)],'eye_r':.036},open(ART+'guardian.json','w')); print('guardian',len(p.V),'verts',sum(len(t) for t in p.tris.values()),'tris','%.0fs'%(time.time()-t0))
class Chunks:
    """breaks a surface into chunks of rock: seeds lie on the surface, so the joints between them cut straight in"""
    def __init__(s,F,d,size,seed,tilt=1.0,jump=.3):
        r=np.random.default_rng(seed); ix=np.nonzero(np.abs(d)<F.h*.8); P=np.c_[F.x[ix[0]],F.y[ix[1]],F.z[ix[2]]]; P=P[r.permutation(len(P))]; keep=[]; cell={}
        for p in P[:60000]:
            k=tuple((p//size).astype(int)); ok=True
            for a in (-1,0,1):
                for b in (-1,0,1):
                    for c in (-1,0,1):
                        for q in cell.get((k[0]+a,k[1]+b,k[2]+c),()):
                            if ((p-q)**2).sum()<size*size: ok=False
            if ok: keep.append(p); cell.setdefault(k,[]).append(p)
        s.c=np.array(keep); s.tr=cKDTree(s.c); s.size=size; n=len(s.c); s.d=r.standard_normal((n,3)); s.d/=np.linalg.norm(s.d,axis=1)[:,None]; s.off=(r.random(n)-.5)*jump; s.tilt=tilt
    def at(s,P):
        """(height of the broken face, distance to the nearest joint in metres)"""
        D,k=s.tr.query(P,k=2,workers=6); f=np.einsum('ij,ij->i',P-s.c[k[:,0]],s.d[k[:,0]])/s.size*s.tilt+s.off[k[:,0]]; L=np.linalg.norm(s.c[k[:,0]]-s.c[k[:,1]],axis=1); return f,(D[:,1]**2-D[:,0]**2)/np.maximum(2*L,1e-6)
    def grid(s,F,mask):
        ix=np.nonzero(mask); f,g=s.at(np.c_[F.x[ix[0]],F.y[ix[1]],F.z[ix[2]]]); a=np.zeros(mask.shape,np.float32); b=np.ones(mask.shape,np.float32); a[ix]=f; b[ix]=g; return a,b
if __name__=='__main__': {'dragon':dragon,'guardian':guardian}[sys.argv[1]]()
