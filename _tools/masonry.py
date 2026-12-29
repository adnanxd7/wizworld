"""Cut-stone building tools. Unity axes: x right, y up, z forward. A wall's visible face looks towards -z. Runs inside Blender (uses its fast ray casting for shade)."""
import sys,math,json,time; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
import amesh
ART='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
R=np.random.default_rng(1)
def seed(s): 
    global R; R=np.random.default_rng(s)
def U(a,b): return float(R.uniform(a,b))
def _h(i,j,k,s): 
    n=(i*374761393+j*668265263+k*2147483647+s*974634777)&0xffffffff; n=((n^(n>>13))*1274126177)&0xffffffff; return ((n^(n>>16))&0xffff)/65535.
def vn(P,size,s=0):
    """smooth noise -1..1"""
    p=np.asarray(P,float)/size; i=np.floor(p).astype(np.int64); f=p-i; f=f*f*(3-2*f); o=0
    for a in (0,1):
        for b in (0,1):
            for c in (0,1): o=o+_h(i[:,0]+a,i[:,1]+b,i[:,2]+c,s)*(f[:,0] if a else 1-f[:,0])*(f[:,1] if b else 1-f[:,1])*(f[:,2] if c else 1-f[:,2])
    return o*2-1
def lines(h,b,n): 
    b=min(b,h*.45); return np.r_[-h,np.linspace(-h+b,h-b,n+1),h]
_cache={}
def boxgrid(nx,ny,nz):
    """index grid of a box surface: cells per axis (including the two edge cells)"""
    k=(nx,ny,nz)
    if k in _cache: return _cache[k]
    F=[];
    for ax,(a,b,c) in enumerate(((nx,ny,nz),(ny,nz,nx),(nz,nx,ny))):
        for s in (0,a):
            for u in range(b):
                for v in range(c):
                    q=[(s,u,v),(s,u+1,v),(s,u+1,v+1),(s,u,v+1)]; q=q if s else q[::-1]
                    F.append([tuple(np.roll(np.array(w),ax)) for w in q])
    A=np.array(F).reshape(-1,3); u,inv=np.unique(A,axis=0,return_inverse=True); _cache[k]=(u,inv.reshape(-1,4)); return _cache[k]
def tri(Q): return np.concatenate([Q[:,[0,1,2]],Q[:,[0,2,3]]])
def stone(sx,sy,sz,bev=.02,cell=.24,chips=2,chip=.06,rough=.007,s=None,back=True):
    """one block, centred on the origin"""
    s=int(R.integers(1<<30)) if s is None else s; r=np.random.default_rng(s); h=np.array([sx,sy,sz])/2; n=[max(1,int(round((2*h[i]-2*bev)/cell))) for i in range(3)]; n[2]=n[2] if back else 1; I,Q=boxgrid(n[0]+2,n[1]+2,n[2]+2); L=[lines(h[i],bev,n[i]) for i in range(3)]
    if not back: L[2][2]=min(-h[2]+max(.08,bev*2.4),h[2]*.9)
    P=np.stack([L[i][I[:,i]] for i in range(3)],1)
    b=np.minimum(bev,h*.45); q=np.clip(P,-(h-b),h-b); d=P-q; l=np.linalg.norm(d,axis=1); m=l>1e-9; P=q+np.where(m[:,None],d/np.maximum(l,1e-9)[:,None]*b.min(),0)
    if rough>0: N=q*0+np.where(m[:,None],d/np.maximum(l,1e-9)[:,None],0); P=P+N*(vn(P+s%97,.33,s%1000)*rough*1.6+vn(P+s%89,.11,s%999)*rough)[:,None]
    for _ in range(r.poisson(chips)):
        c=r.uniform(-1,1,3); a=r.integers(3); c[(a+1)%3]=np.sign(c[(a+1)%3]) or 1; c[(a+2)%3]=np.sign(c[(a+2)%3]) or 1; c=c*h; nn=np.sign(c)*r.uniform(.25,1,3); nn[a]*=r.uniform(0,.7); nn/=np.linalg.norm(nn); t=r.uniform(.25,1.2)*chip; k=(P@nn)-(np.abs(nn)@h*0+c@nn-t); w=k>0; P[w]-=nn*(k[w]*(1+.0*k[w]))[:,None]; P[w]+=(r.random((w.sum(),3))-.5)*.006
    if not back: Q=Q[I[Q][:,:,2].max(1)<3]; u,iv=np.unique(Q,return_inverse=True); P=P[u]; Q=iv.reshape(-1,4)
    return P,tri(Q)
def rotm(rx=0,ry=0,rz=0):
    a,b,c=[math.radians(v) for v in (rx,ry,rz)]; X=np.array([[1,0,0],[0,math.cos(a),-math.sin(a)],[0,math.sin(a),math.cos(a)]]); Y=np.array([[math.cos(b),0,math.sin(b)],[0,1,0],[-math.sin(b),0,math.cos(b)]]); Z=np.array([[math.cos(c),-math.sin(c),0],[math.sin(c),math.cos(c),0],[0,0,1]]); return Y@X@Z
class Build:
    """collects parts, then bakes shade and writes them"""
    def __init__(s): s.V=[];s.T=[];s.M=[];s.A=[];s.O=[];s.UV=[];s.n=0;s.part=0;s.smooth=[]
    def add(s,V,T,mat='Stone/Wall',rand=None,uv=None,part=None):
        V=np.asarray(V,float); s.V.append(V); s.T.append(np.asarray(T)+s.n); s.M+= [mat]*len(T); s.A.append(np.full(len(V),U(0,1) if rand is None else rand)); s.O+= [s.part if part is None else part]*len(T); s.UV.append(np.zeros((len(V),2)) if uv is None else np.asarray(uv,float)); s.n+=len(V)
    def block(s,x0,x1,y0,y1,z0,z1,mat='Stone/Wall',gap=.008,wob=.5,out=.010,back=False,**k):
        g=gap; P,T=stone(max(x1-x0-g*2,.03),max(y1-y0-g*2,.03),z1-z0,back=back,**k); M=rotm(U(-wob,wob)*.6,U(-wob,wob)*.6,U(-wob,wob)*.35); P=P@M.T+np.array([(x0+x1)/2,(y0+y1)/2,(z0+z1)/2+U(-out,out)]); s.add(P,T,mat); return P
    def quad(s,a,b,c,d,mat='Stone/Mortar',rand=.3,uv=None): s.add([a,b,c,d],[[0,1,2],[0,2,3]],mat,rand,uv)
    def move(s,k,M=None,t=(0,0,0)):
        """moves everything added since index k (from mark())"""
        for i in range(k,len(s.V)): s.V[i]=(s.V[i]@(M.T if M is not None else np.eye(3)))+np.array(t)
    def mark(s): return len(s.V)
    def copy(s,k0,k1,M=None,t=(0,0,0),flip=False):
        for i in range(k0,k1):
            base=sum(len(v) for v in s.V[:i]); tt=s.T[i]-base; V=s.V[i]*np.array([-1,1,1]) if flip else s.V[i]; V=V@(M.T if M is not None else np.eye(3))+np.array(t); o=len(np.concatenate(s.T[:i])) if i else 0
            s.add(V,tt[:,[0,2,1]] if flip else tt,s.M[o],None,s.UV[i])
    def bake(s,name,ao=.9,rays=22,moss=.45,split=None,ground=None,wear=1.0,extra=None,centre=False,amin=.0):
        """extra: list of (V,T) that only cast shade. split: size of chunks in metres. centre: write every part around its own middle and return the middles"""
        V=np.concatenate(s.V).astype(np.float32); T=np.concatenate(s.T); A=np.concatenate(s.A); UV=np.concatenate(s.UV); n=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]]); N=np.zeros_like(V); ar=np.linalg.norm(n,axis=1); n2=n*np.minimum(ar,.05)[:,None]
        for k in range(3):
            for c in range(3): N[:,c]+=np.bincount(T[:,k],n2[:,c],len(V))
        N/=np.maximum(np.linalg.norm(N,axis=1),1e-12)[:,None]
        e=np.concatenate([T[:,[0,1]],T[:,[1,2]],T[:,[2,0]]]); d=V[e[:,1]]-V[e[:,0]]; L=np.maximum(np.linalg.norm(d,axis=1),1e-6); k=-np.einsum('ij,ij->i',d,N[e[:,0]])/L; cv=np.bincount(e[:,0],np.clip(k,-1,1),len(V))/np.maximum(np.bincount(e[:,0],minlength=len(V)),1)
        BV,BT=[V],[T]
        for (v,t) in (extra or []): BT.append(np.asarray(t)+sum(len(q) for q in BV)); BV.append(np.asarray(v,np.float32))
        bvh=BVHTree.FromPolygons(np.concatenate(BV).tolist(),np.concatenate(BT).tolist()); H=[]
        for i in range(rays): z=math.sqrt(1-(i+.5)/rays); a=i*2.39996; q=math.sqrt(1-z*z); H.append((q*math.cos(a),q*math.sin(a),z))
        H=np.array(H); up=np.where(np.abs(N[:,1:2])<.9,np.array([[0,1,0]]),np.array([[1,0,0]])); X=np.cross(up,N); X/=np.maximum(np.linalg.norm(X,axis=1),1e-9)[:,None]; Y=np.cross(N,X); O=(V+N*.006).tolist(); occ=np.zeros(len(V)); cast=bvh.ray_cast
        for h in H:
            D=(X*h[0]+Y*h[1]+N*h[2]).tolist()
            for i in range(len(O)):
                r=cast(O[i],D[i],ao)[3]
                if r is not None: occ[i]+=1-.65*r/ao
        a=np.clip(1-occ/rays,0,1); 
        if ground is not None: a*=np.clip(.45+.55*(V[:,1]-ground)/.5,.45,1)
        C=np.stack([np.clip(a,amin,1),np.clip(cv*2.3*wear,0,1),np.clip(moss+.28*vn(V,1.7,5)+.10*N[:,1],0,1),A],1).astype(np.float32); O=np.array(s.O); out=[]; M=np.array(s.M); cen={}
        if split: c=np.floor(V[T].mean(1)/split).astype(int); O=c[:,0]*10007+c[:,1]*101+c[:,2]
        for o in np.unique(O):
            w=O==o; used=np.unique(T[w]); remap=np.full(len(V),-1); remap[used]=np.arange(len(used)); P=V[used]; q=P.mean(0) if not centre else (P.min(0)+P.max(0))/2; tr={m:remap[T[w&(M==m)]] for m in np.unique(M[w])}; nm=name if len(np.unique(O))==1 else '%s_%s'%(name,o); cen[nm]=[float(v) for v in q]
            out.append(amesh.Piece(nm,P-q if centre else P,tr,N=N[used],C=C[used],uv=UV[used],rest=P))
        s.pieces=out; s.centres=cen; return out
def save(file,pieces,centres=None):
    amesh.write(ART+file+'.amesh',pieces); print('SAVED',file,len(pieces),'pieces',sum(sum(len(t) for t in p.tris.values()) for p in pieces),'tris')
    if centres is not None: json.dump(centres,open(ART+file+'.json','w'))
# ------------------------------------------------------------------ pointed arches
class Arch:
    """a two-centred pointed arch: opening w wide, straight up to height s, then curves to the point"""
    def __init__(a,w,s,k=1.0,cx=0): a.w=w;a.s=s;a.r=w*k;a.cx=cx;a.c=a.r-w/2;a.top=s+math.sqrt(a.r**2-a.c**2);a.ang=math.acos(a.c/a.r)
    def half(a,y): 
        if y<=a.s: return a.w/2
        d=a.r**2-(y-a.s)**2; return max(0,math.sqrt(d)-a.c) if d>0 else 0
    def grow(a,t): b=Arch(a.w+2*t,a.s,1,a.cx); b.r=a.r+t; b.c=a.c; b.top=b.s+math.sqrt(b.r**2-b.c**2); b.ang=math.acos(b.c/b.r); return b
    def at(a,side,t,off=0):
        """point on the curve, t 0 at the spring, 1 at the point; side +1 right, -1 left; and the outward direction"""
        g=t*a.ang; d=np.array([math.cos(g)*side,math.sin(g)]); return np.array([a.cx-side*a.c,a.s])+d*(a.r+off),d
def courses(w,h,ch=(.36,.54),bl=(.55,1.2),y0=0):
    y=y0; o=[]; last=[]
    while y<h-.05:
        c=U(*ch); c=h-y if h-y-c<.22 else c; x=-U(0,bl[1]*.8); row=[]
        while x<w:
            l=U(*bl)
            for _ in range(4):
                if any(abs(x+l-j)<.13 for j in last): l+=.11
            row.append((max(x,0),min(x+l,w),y,y+c)); x+=l
        last=[r[1] for r in row]; o+=[r for r in row if r[1]-r[0]>.10]; y+=c
    return o
def fit(blocks,inside=(),within=None,tuck=.12):
    """cuts blocks to stay outside the arches in inside, and inside the arch within"""
    out=[]
    for r in blocks:
        x0,x1,y0,y1=r[:4]; seg=[(x0,x1)]
        for a in inside:
            hw=a.half((y0+y1)/2)
            if hw<=0 or y0>=a.top-.02: continue
            hw+=tuck if (y0+y1)/2>a.s else 0; l,r=a.cx-hw,a.cx+hw; q=[]
            for s,e in seg:
                if e<=l or s>=r: q.append((s,e))
                else:
                    if s<l: q.append((s,l))
                    if e>r: q.append((r,e))
            seg=q
        if within is not None: hw=within.half((y0+y1)/2)+(tuck if (y0+y1)/2>within.s else 0); seg=[(max(s,within.cx-hw),min(e,within.cx+hw)) for s,e in seg] if hw>.02 and y0<within.top else []
        out+=[(s,e,y0,y1) for s,e in seg if e-s>.09]
    return out
def wall(b,blocks,z=0,depth=.42,mat='Stone/Wall',mortar=True,back=False,ox=0,**k):
    for r in blocks:
        x0,x1,y0,y1=r[:4]; gone=len(r)>4
        if not gone: b.block(ox+x0,ox+x1,y0,y1,z,z+depth,mat,back=back,**k)
        if mortar or gone: q=z+(.14 if gone else .036); e=.03; b.quad((ox+x0-e,y0-e,q),(ox+x0-e,y1+e,q),(ox+x1+e,y1+e,q),(ox+x1+e,y0-e,q))
def keystone(b,a,T,thick,z,depth,mat,k,up=.0):
    """the wedge that closes a pointed arch"""
    P,F=stone(1,thick+up,depth,back=True,bev=.02,cell=.16,chips=k.get('chips',1.2),chip=k.get('chip',.05)); u=P[:,0]+.5; v=(P[:,1]+(thick+up)/2); L0,dl=a.at(-1,T); L=np.array([a.at(-1,T,o)[0] for o in v]); Rr=np.array([a.at(1,T,o)[0] for o in v]); w=np.maximum(Rr[:,0]-L[:,0],.02); m=.006/w; uu=m+(1-2*m)*u
    q=L*(1-uu[:,None])+Rr*uu[:,None]; rise=np.array([a.s+math.sqrt(max((a.r+o)**2-a.c**2,0)) for o in v])-q[:,1]; q[:,1]+=np.maximum(rise,0)*(1-np.abs(2*uu-1)); b.add(np.stack([q[:,0],q[:,1],P[:,2]+z+depth/2-.012],1),F[:,[0,2,1]] if False else F,mat)
def ring(b,a,thick=.40,z=0,depth=.55,step=.40,mat='Stone/Wall',legs=False,part=None,joint=.006,round_=0,**k):
    """wedge stones around an arch; part: callback(index) to number them"""
    n=max(3,int(round(a.r*a.ang/step))); o=[]; TT=1-step*.42/(a.r*a.ang)
    for side in (-1,1):
        for i in range(n):
            t0,t1=i/n*TT,(i+1)/n*TT; L=(a.r+thick/2)*a.ang/n*TT; P,T=stone(L-joint*2,thick,depth,back=True,bev=k.get('bev',.02),cell=k.get('cell',.2),chips=k.get('chips',1.2),chip=k.get('chip',.05)); u=(P[:,0]/L+.5); g=(t0+(t1-t0)*u)*a.ang; rr=a.r+thick/2+P[:,1]
            if round_: rr=rr-round_*np.clip(-P[:,1]/(thick/2),0,1)*np.clip(np.abs(P[:,2])/(depth/2),0,1)**2*-1
            X=a.cx-side*a.c+np.cos(g)*side*rr; Y=a.s+np.sin(g)*rr; Q=np.stack([X,Y,P[:,2]+z+depth/2+U(-.006,.006)],1); T2=T if side<0 else T[:,[0,2,1]]
            if part: b.part=part(len(o))
            b.add(Q,T2,mat); o.append(((t0+t1)/2,side))
    if part: b.part=part(len(o))
    keystone(b,a,TT,thick,z,depth,mat,k); o.append((1.0,0))
    if legs:
        for side in (-1,1):
            y=0
            while y<a.s-.05:
                c=U(.42,.68); c=a.s-y if a.s-y-c<.25 else c; x=a.cx+side*(a.w/2+thick/2)
                if part: b.part=part(len(o))
                b.block(x-thick/2,x+thick/2,y,y+c,z,z+depth,mat,back=True,gap=joint,out=.005,wob=.3,**{q:v for q,v in k.items() if q in('bev','cell','chips','chip')}); o.append((y/a.s-1,side)); y+=c
    return o
def sweep(b,prof,path,mat='Stone/Wall',joint=.62,closed=False,normal=None,rand=None):
    """runs a moulding (list of (out,side) points) along a path of (point, out direction, side direction); cuts it into stones with fine joints"""
    prof=np.array(prof,float); n=len(prof); D=[0]
    for p,q in zip(path,path[1:]): D.append(D[-1]+np.linalg.norm(np.array(q[0])-np.array(p[0])))
    tot=D[-1]; k=max(1,int(round(tot/joint))); cut=[tot*i/k for i in range(k+1)]
    def at(d):
        i=min(max(int(np.searchsorted(D,d,'right'))-1,0),len(path)-2); f=(d-D[i])/max(D[i+1]-D[i],1e-9); a,c=path[i],path[i+1]; m=lambda j: np.array(a[j])*(1-f)+np.array(c[j])*f; o=m(1); s=m(2); return m(0),o/np.linalg.norm(o),s/np.linalg.norm(s)
    for i in range(k):
        s0,s1=cut[i],cut[i+1]; mid=[d for d in D if s0+.03<d<s1-.03]; ds=[(s0+.004,.985),(s0+.016,1)]+[(d,1) for d in mid]+[(s1-.016,1),(s1-.004,.985)]; V=[]; sc=prof.mean(0)
        for d,g in ds: p,o,sd=at(d); q=sc+(prof-sc)*g; V.append(p+q[:,0:1]*o+q[:,1:2]*sd)
        V=np.concatenate(V); T=[]
        for r in range(len(ds)-1):
            for j in range(n-1 if not closed else n): a0=r*n+j; a1=r*n+(j+1)%n; T+=[[a0,a1,a1+n],[a0,a1+n,a0+n]]
        T=np.array(T); c=V.mean(0); f=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]]); pin=np.concatenate([[at(d)[0]]*n for d,_ in ds]); cc=(np.repeat([at(d)[0]+at(d)[1]*sc[0]*.2+at(d)[2]*sc[1] for d,_ in ds],n,0)); sg=np.einsum('ij,ij->i',f,(V[T].mean(1)-cc[T].mean(1))).sum()
        if sg<0: T=T[:,[0,2,1]]
        V=V+(vn(V,.3,i)*.003)[:,None]; b.add(V,T,mat,rand)
def archpath(a,z,legs=True,n=16,y0=0):
    P=[]
    if legs:
        for y in np.linspace(y0,a.s,5)[:-1]: P.append(((a.cx-a.w/2,y,z),(-1,0,0),(0,0,1)))
    for i in range(n+1): p,d=a.at(-1,i/n); P.append(((p[0],p[1],z),(d[0],d[1],0),(0,0,1)))
    Q=[]
    for i in range(n,-1,-1): p,d=a.at(1,i/n); Q.append(((p[0],p[1],z),(d[0],d[1],0),(0,0,1)))
    if legs:
        for y in np.linspace(y0,a.s,5)[:-1][::-1]: Q.append(((a.cx+a.w/2,y,z),(1,0,0),(0,0,1)))
    return P,Q
ROLL=[(-.02,.0),(-.02,.03),(-.055,.05),(-.09,.09),(-.10,.14),(-.09,.19),(-.055,.23),(-.02,.25),(-.02,.29)]      # a rounded roll moulding, out is away from the opening
def turn(b,prof,c,mat='Stone/Wall',seg=20,rand=None,a0=0,a1=2*math.pi,sq=0):
    """a turned piece (column, base, capital): prof is (radius, y); sq>0 squares the plan"""
    prof=np.array(prof,float); full=abs(a1-a0-2*math.pi)<1e-6; n=seg if full else seg+1; an=a0+(a1-a0)*np.arange(n)/seg; k=1 if not sq else (1/np.maximum(np.abs(np.cos(an)),np.abs(np.sin(an))))**sq; V=np.concatenate([np.stack([r*k*np.cos(an)+c[0],np.full(n,y+c[1]),r*k*np.sin(an)+c[2]],1) for r,y in prof]); T=[]
    for i in range(len(prof)-1):
        for j in range(n if full else n-1): a=i*n+j; d=i*n+(j+1)%n; T+=[[a,a+n,d+n],[a,d+n,d]]
    b.add(V+(vn(V,.35,3)*.003)[:,None]*np.array([1,.3,1]),T,mat,rand)
def column(b,x,z,h,r=.30,mat='Stone/Wall',y=0,drums=True,rings=1,shafts=0,cap=True):
    base=[(r*1.72,0),(r*1.72,.12),(r*1.66,.14),(r*1.66,.26),(r*1.58,.29),(r*1.45,.30),(r*1.50,.34),(r*1.45,.385),(r*1.28,.40),(r*1.18,.43),(r*1.22,.47),(r*1.16,.505),(r*1.02,.52)]
    turn(b,[(p*1.02 if q<.27 else p,q) for p,q in base],(x,y,z),mat,24,sq=0); y0=y+.52; top=y+h-(.62 if cap else 0); q=y0
    while q<top-.02:
        d=U(.62,.95) if drums else top-y0; d=top-q if top-q-d<.3 else d; turn(b,[(r*.985,q+.004),(r,q+.018),(r,q+d/2),(r,q+d-.018),(r*.985,q+d-.004)],(x,0,z),mat,24)
        for i in range(shafts): a=2*math.pi*(i+.5)/shafts; turn(b,[(r*.30,q+.004),(r*.31,q+.018),(r*.31,q+d-.018),(r*.30,q+d-.004)],(x+math.cos(a)*r*1.08,0,z+math.sin(a)*r*1.08),mat,10)
        q+=d
    if cap: turn(b,[(r*1.02,0),(r*1.14,.02),(r*1.17,.05),(r*1.12,.08),(r*1.02,.09),(r*1.05,.18),(r*1.16,.29),(r*1.38,.39),(r*1.62,.43),(r*1.66,.45),(r*1.66,.50),(r*1.72,.52),(r*1.72,.60),(r*1.66,.62),(.0,.62)],(x,top,z),mat,24)
def slabs(b,w,l,x0=0,z0=0,y=0,mat='Stone/Floor',size=(.7,1.35),thick=.16,tilt=.8,gone=0,**k):
    z=0; 
    while z<l-.02:
        d=U(*size)*.8; d=l-z if l-z-d<.4 else d; x=-U(0,.8)
        while x<w:
            s=U(*size); a,c=max(x,0),min(x+s,w); x+=s
            if c-a<.14 or U(0,1)<gone: continue
            P,T=stone(c-a-.018,thick,d-.018,bev=.022,cell=.3,chips=k.get('chips',1.6),chip=.07,rough=.006); P=P@rotm(U(-tilt,tilt),0,U(-tilt,tilt)).T+np.array([x0+(a+c)/2,y-thick/2+U(-.012,.006),z0+z+d/2]); b.add(P,T,mat)
        z+=d

def arcstone(b,a,side,t0,t1,thick,z0,z1,mat='Stone/Wall',joint=.007,back=False,**k):
    """one stone lying on the arch between t0 and t1, running from z0 to z1; its visible face looks to the inside of the arch"""
    L=a.r*a.ang*(t1-t0); P,T=stone(L-joint*2,z1-z0-joint*2,thick,back=back,**k); g=(t0+(t1-t0)*(P[:,0]/L+.5))*a.ang; rr=a.r+thick/2+P[:,2]+U(-.012,.012); X=a.cx-side*a.c+np.cos(g)*side*rr; Y=a.s+np.sin(g)*rr; b.add(np.stack([X,Y,(z0+z1)/2+P[:,1]],1),T if side>0 else T[:,[0,2,1]],mat)
def vault(b,a,z0,z1,step=.44,ln=(.6,1.25),thick=.30,mat='Stone/Wall',hole=None,**k):
    """a pointed barrel vault made of courses of stones"""
    n=max(2,int(round(a.r*a.ang/step))); m=10
    for side in (-1,1):
        for i in range(n):
            z=z0-U(0,.7)
            while z<z1-.03:
                l=U(*ln); p,q=max(z,z0),min(z+l,z1); z+=l
                if q-p<.10: continue
                if hole and hole(a.at(side,(i+.5)/n)[0][0],(p+q)/2): continue
                arcstone(b,a,side,i/n,(i+1)/n,thick,p,q,mat,chips=k.get('chips',1.0),chip=.05,cell=k.get('cell',.27))
        for i in range(m):
            for z in np.arange(z0,z1-.01,1.0):
                w=min(z+1.0,z1); A,B=a.at(side,i/m,.05)[0],a.at(side,(i+1)/m,.05)[0]
                if hole and hole((A[0]+B[0])/2,(z+w)/2): continue
                q=[(A[0],A[1],z),(B[0],B[1],z),(B[0],B[1],w),(A[0],A[1],w)]; b.quad(*(q if side<0 else q[::-1]))
def rib(b,a,z,w=.36,d=.30,mat='Stone/Wall',boss=True):
    """a moulded rib crossing the vault at z"""
    i=a.grow(-d*.62); ring(b,i,d,z-w/2,w,.42,mat,chips=.7); P=[(.02,-.02),(-.03,.0),(-.075,.035),(-.10,.09),(-.075,.145),(-.03,.18),(.02,.20)]
    for s in archpath(i,z-.09,legs=False): sweep(b,P,s,mat,joint=.62)
    if boss: turn(b,[(.0,-.34),(.10,-.33),(.16,-.28),(.21,-.20),(.24,-.10),(.24,.0),(.20,.05)],(a.cx,i.top+.10,z),mat,18)
def onleft(b,k,x,z0): b.move(k,rotm(0,-90,0),(x,0,z0))      # a wall built facing -z is turned to look towards +x, its left end at z0
def onright(b,k,x,z1): b.move(k,rotm(0,90,0),(x,0,z1))      # ... turned to look towards -x, its left end at z1
def onback(b,k,x1,z): b.move(k,rotm(0,180,0),(x1,0,z))      # ... turned to look towards +z, its left end at x1
def panel(b,x0,x1,y0,y1,z,mat,depth=.08,frame=True,fmat='Stone/Wall',cell=.4):
    """a smooth slab with a picture or words on it, in a moulded frame"""
    w,h=x1-x0,y1-y0; P,T=stone(w,h,depth,bev=.012,cell=cell,chips=0,rough=0); uv=np.stack([P[:,0]/w+.5,P[:,1]/h+.5],1); b.add(P+np.array([(x0+x1)/2,(y0+y1)/2,z+depth/2]),T,mat,.5,uv)
    if frame:
        R=[(-.0,.10),(-.05,.10),(-.09,.07),(-.09,.03),(-.05,.0),(-.03,-.05),(.0,-.06)]; f=.0
        for (a,c,o,s) in (((x0,y0),(x1,y0),(0,-1),0),((x1,y0),(x1,y1),(1,0),0),((x1,y1),(x0,y1),(0,1),0),((x0,y1),(x0,y0),(-1,0),0)):
            d=np.array(c)-np.array(a); d=d/np.linalg.norm(d); e=.10; A=np.array(a)-d*e; C=np.array(c)+d*e; pr=[(-q[0],q[1]) for q in R]; sweep(b,[(q[0],q[1]) for q in R],[((A[0],A[1],z),(0,0,1),(o[0],o[1],0)),((C[0],C[1],z),(0,0,1),(o[0],o[1],0))],fmat,joint=.8)
def string(b,x0,x1,y,z,mat='Stone/Wall',prof=None,joint=.95):
    """a moulding that runs along a wall"""
    prof=prof or [(.0,-.10),(-.03,-.09),(-.05,-.04),(-.10,.0),(-.13,.05),(-.12,.10),(-.06,.13),(.0,.14)]; sweep(b,prof,[((x0,y,z),(0,0,1),(0,1,0)),((x1,y,z),(0,0,1),(0,1,0))],mat,joint)
def thin(blocks,p,keep=None):
    """some stones have fallen out; the rough core of the wall shows there"""
    return [q if U(0,1)>p or (keep and keep(q)) else q+('gone',) for q in blocks]
def ridge(b,a,z0,z1,w=.13,mat='Stone/Wall'):
    """a rounded rib along the top of a vault"""
    sweep(b,[(-.03,-w*1.5),(.05,-w*1.35),(.09,-w*.9),(.17,-w*.45),(.19,0),(.17,w*.45),(.09,w*.9),(.05,w*1.35),(-.03,w*1.5)],[((a.cx,a.top,z0),(0,-1,0),(1,0,0)),((a.cx,a.top,z1),(0,-1,0),(1,0,0))],mat,.8)
