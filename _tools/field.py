"""Rock from a field of numbers: air chambers, noise and flat broken facets, turned into a mesh with shading baked from the same field."""
import numpy as np
from scipy import ndimage as nd
from scipy.spatial import cKDTree
class Field:
    def __init__(s,lo,hi,h,seed=1):
        s.lo=np.array(lo,float); s.h=h; s.n=np.ceil((np.array(hi)-s.lo)/h).astype(int)+1; s.rng=np.random.default_rng(seed)
        s.x,s.y,s.z=[(s.lo[i]+np.arange(s.n[i])*h).astype(np.float32) for i in range(3)]; s.X=s.x[:,None,None]; s.Y=s.y[None,:,None]; s.Z=s.z[None,None,:]
    def noise(s,size,seed=0,stretch=(1,1,1)):
        """smooth random field with features about size metres wide"""
        r=np.random.default_rng(seed+1000); dims=[int(np.ceil((s.n[i]-1)*s.h/(size*stretch[i])))+4 for i in range(3)]; g=r.standard_normal(dims).astype(np.float32); o=g
        for ax in range(3):
            t=(np.arange(s.n[ax])*s.h/(size*stretch[ax])+1); i=t.astype(int); f=(t-i).astype(np.float32); sh=[1,1,1]; sh[ax]=-1; f=f.reshape(sh)
            a,b,c,d=[np.take(o,np.clip(i+k,0,dims[ax]-1),axis=ax) for k in (-1,0,1,2)]; o=b+.5*f*(c-a+f*(2*a-5*b+4*c-d+f*(3*(b-c)+d-a)))
        return o
    def facets(s,mask,size,seed,tilt=1.0,jump=.3):
        """flat broken faces: every lump of rock gets its own plane"""
        r=np.random.default_rng(seed+77); lo=s.lo; hi=s.lo+(s.n-1)*s.h; n=int(np.prod((hi-lo)/size)*1.0); c=lo+r.random((n,3))*(hi-lo); d=r.standard_normal((n,3)); d/=np.linalg.norm(d,axis=1)[:,None]; off=r.random(n)-.5
        ix=np.nonzero(mask); P=np.c_[s.x[ix[0]],s.y[ix[1]],s.z[ix[2]]]; w=r.standard_normal(3); _,k=cKDTree(c).query(P,workers=6); o=np.zeros(mask.shape,np.float32); o[ix]=(np.einsum('ij,ij->i',P-c[k],d[k])/size*tilt+off[k]*jump); return o
def smin(a,b,k): h=np.clip(.5+.5*(b-a)/k,0,1); return b+(a-b)*h-k*h*(1-h)
def smax(a,b,k): return -smin(-a,-b,k)
def ss(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def ell(F,c,r): return (np.sqrt(((F.X-c[0])/r[0])**2+((F.Y-c[1])/r[1])**2+((F.Z-c[2])/r[2])**2)-1)*min(r)
def capsule(F,a,b,ra,rb=None):
    rb=ra if rb is None else rb; a=np.array(a,float); d=np.array(b,float)-a; L=d@d; t=np.clip(((F.X-a[0])*d[0]+(F.Y-a[1])*d[1]+(F.Z-a[2])*d[2])/L,0,1); return np.sqrt((F.X-a[0]-t*d[0])**2+(F.Y-a[1]-t*d[1])**2+(F.Z-a[2]-t*d[2])**2)-(ra+(rb-ra)*t)
def nets(f,F):
    """surface where f crosses 0; solid is f>0. Returns points, triangles (front faces look into the air)"""
    s=f>0; nx,ny,nz=f.shape; c=np.zeros((nx-1,ny-1,nz-1),np.uint8)
    for i in (0,1):
        for j in (0,1):
            for k in (0,1): c+=s[i:nx-1+i,j:ny-1+j,k:nz-1+k]
    act=(c>0)&(c<8); I=np.argwhere(act); idx=-np.ones(act.shape,np.int32); idx[act]=np.arange(len(I)); S=np.zeros((len(I),3)); W=np.zeros(len(I))
    for ax in range(3):
        e=np.eye(3,dtype=int)[ax]; o1,o2=[np.eye(3,dtype=int)[q] for q in range(3) if q!=ax]
        for u in (0,1):
            for v in (0,1):
                p=I+u*o1+v*o2; q=p+e; a=f[p[:,0],p[:,1],p[:,2]]; b=f[q[:,0],q[:,1],q[:,2]]; m=(a>0)!=(b>0); t=np.where(m,a/np.where(m,a-b,1),0); S+=(p+t[:,None]*e-I)*m[:,None]; W+=m
    P=(I+S/W[:,None])*F.h+F.lo; T=[]
    for ax in range(3):
        e=np.eye(3,dtype=int)[ax]; o1,o2=np.eye(3,dtype=int)[(ax+1)%3],np.eye(3,dtype=int)[(ax+2)%3]; A=s; sl=[slice(None)]*3; sl2=[slice(None)]*3; sl[ax]=slice(0,-1); sl2[ax]=slice(1,None); m=A[tuple(sl)]!=A[tuple(sl2)]; Q=np.argwhere(m); ok=np.ones(len(Q),bool)
        for q in range(3):
            if q!=ax: ok&=(Q[:,q]>0)&(Q[:,q]<f.shape[q]-1)
        Q=Q[ok]; g=lambda d: idx[(Q-d)[:,0],(Q-d)[:,1],(Q-d)[:,2]]; a,b,c2,d=g(0*e),g(o1),g(o1+o2),g(o2); fl=A[Q[:,0],Q[:,1],Q[:,2]]
        q=np.c_[a,b,c2,d]; q[fl]=q[fl][:,::-1]; d1=np.linalg.norm(P[q[:,0]]-P[q[:,2]],axis=1); d2=np.linalg.norm(P[q[:,1]]-P[q[:,3]],axis=1); k=d1<=d2; T+= [q[k][:,[0,1,2]],q[k][:,[0,2,3]],q[~k][:,[0,1,3]],q[~k][:,[1,2,3]]]
    return P.astype(np.float32),np.concatenate(T).astype(np.int32)
def sample(f,F,P): return nd.map_coordinates(f,((P-F.lo)/F.h).T,order=1,mode='nearest')
def grad(f,F,P,e=None):
    e=e or F.h; g=np.stack([sample(f,F,P+np.eye(3)[i]*e)-sample(f,F,P-np.eye(3)[i]*e) for i in range(3)],1); return -g/np.maximum(np.linalg.norm(g,axis=1),1e-6)[:,None]    # points into the air
def fnormals(P,T,power=1.0):
    n=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); N=np.zeros_like(P)
    for k in range(3):
        for a in range(3): N[:,a]+=np.bincount(T[:,k],n[:,a],len(P))
    return N/np.maximum(np.linalg.norm(N,axis=1),1e-9)[:,None]
def occl(f,F,P,N,reach=(.4,.9,1.8,3.5),w=(.3,.3,.25,.15)):
    a=np.zeros(len(P))
    for d,k in zip(reach,w): a+=k*np.clip(-sample(f,F,P+N*d)/(d*.75),0,1)
    return a
def curve(P,T,N):
    e=np.concatenate([T[:,[0,1]],T[:,[1,2]],T[:,[2,0]]]); d=P[e[:,1]]-P[e[:,0]]; L=np.maximum(np.linalg.norm(d,axis=1),1e-6); k=-np.einsum('ij,ij->i',d,N[e[:,0]])/L; s=np.bincount(e[:,0],k,len(P)); w=np.bincount(e[:,0],minlength=len(P)); return s/np.maximum(w,1)
