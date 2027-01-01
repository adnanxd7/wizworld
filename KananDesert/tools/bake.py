import numpy as np, json, sys, time
from multiprocessing import Pool
O='/tmp/w/land/'; M=json.load(open(O+'meta.json'))['m']
V=[];F=[];C=[];n=0
for m in M:
    if m['kind'] in (9,11,12,13,14): continue
    a=np.fromfile(O+f"b{m['i']}.bin",'f4').reshape(-1,6); f=np.fromfile(O+f"b{m['i']}.idx",'u4').reshape(-1,3) if m['idx'] else np.arange(len(a)).reshape(-1,3)
    if m['kind']==7: f=f[::3]   # leaves let some light through
    c=np.clip(a[:,3:],0,1)**2.2*.82
    if m['kind']==1: c=c*0+np.array([.40,.21,.13])
    if m['kind']==2: c=c*0+np.array([.50,.29,.15])
    V.append(a[:,:3]);F.append(f+n);C.append(c[f[:,0]]);n+=len(a)
V=np.concatenate(V).astype('f4');F=np.concatenate(F).astype('i4');C=np.concatenate(C)
e1=V[F[:,1]]-V[F[:,0]];e2=V[F[:,2]]-V[F[:,0]];N=np.cross(e1,e2);N/=np.linalg.norm(N,axis=1)[:,None]+1e-12
LO=np.array([-34,-1,-38.]);ST=.8;DIM=(113,33,191)
import embreex.rtcore_scene as rs; from embreex.mesh_construction import TriangleMesh
def scene():
    s=rs.EmbreeScene(); TriangleMesh(s,V[F].astype('f4')); return s
T={'day':dict(d=(.66,.56,.46),s=(3.5,2.95,2.3),k=(.34,.47,.70)),'sunset':dict(d=(-.80,.36,.36),s=(3.2,1.55,.62),k=(.34,.33,.46))}
for t in T.values(): d=np.array(t['d']);t['d']=d/np.linalg.norm(d)
def fib(n,r=0): i=np.arange(n)+.5;y=1-2*i/n;p=np.pi*(1+5**.5)*i+r;q=np.sqrt(1-y*y);return np.stack([np.cos(p)*q,y,np.sin(p)*q],1)
S=None
def grid(iz): x=LO[0]+ST*np.arange(DIM[0]);y=LO[1]+ST*np.arange(DIM[1]);X,Y=np.meshgrid(x,y,indexing='ij');return np.stack([X.T.ravel(),Y.T.ravel(),np.full(X.size,LO[2]+ST*iz)],1)
NR=72
def work(a):
    global S
    iz,vol=a
    if S is None: S=scene()
    P=grid(iz);D=fib(NR,iz*.7);m=len(P);o=np.repeat(P,NR,0).astype('f4');d=np.tile(D,(m,1)).astype('f4')
    h=S.run(o,d,output=True);tid=h['primID'];t=h['tfar'];hit=tid>=0;k=np.where(hit)[0];g=tid[k];nn=N[g];back=(nn*d[k]).sum(1)>0;nn=np.where(back[:,None],-nn,nn)
    vis=(~hit).astype(float);vis[d[:,1]<-.02]=0
    R=vis.reshape(m,NR);sky=np.concatenate([R.mean(1)[:,None],np.stack([(R*D[:,q]).mean(1) for q in range(3)],1)],1)
    bk=np.zeros(m*NR);bk[k]=back;bad=bk.reshape(m,NR).mean(1)
    hp=(o[k]+d[k]*t[k,None]+nn*.02).astype('f4');out=[]
    gi=(hp+nn*.5-LO)/ST
    for ti,(nm,q) in enumerate(T.items()):
        nl=(nn*q['d']).sum(1);l=np.zeros(len(k));w=np.where(nl>0)[0]
        if len(w): sh=S.run(hp[w],np.tile(q['d'],(len(w),1)).astype('f4'),query='OCCLUDED' if 0 else 'INTERSECT');l[w]=nl[w]*(sh<0)
        E=l[:,None]*np.array(q['s'])
        if vol is not None:
            sk=vol[0];b=vol[1+ti];ix=np.clip(np.round(gi).astype(int),0,np.array(DIM)-1);s_=sk[ix[:,2],ix[:,1],ix[:,0]];E=E+np.clip(s_[:,:1]+2*(s_[:,1:]*nn).sum(1)[:,None],0,1)*np.array(q['k'])+b[ix[:,2],ix[:,1],ix[:,0]]
        L=np.zeros((m*NR,3));L[k]=E*C[g]*(~back)[:,None]
        out.append(L.reshape(m,NR,3).mean(1))
    return iz,sky,bad,out
def dilate(A,ok):
    A=A.copy();ok=ok.copy()
    for _ in range(4):
        s=np.zeros_like(A);w=np.zeros(ok.shape)
        for ax in range(3):
            for sh in (1,-1): r=np.roll(ok,sh,ax);s+=np.roll(A,sh,ax)*r[...,None];w+=r
        n=(~ok)&(w>0);A[n]=s[n]/w[n][:,None];ok|=n
    return A
if __name__=='__main__':
    t0=time.time();vol=None
    for it in range(3):
        with Pool(4) as p: R=sorted(p.map(work,[(z,vol) for z in range(DIM[2])],chunksize=6),key=lambda r:r[0])
        sh=(DIM[2],DIM[1],DIM[0]);ok=(np.stack([r[2] for r in R]).reshape(sh)<.22);sky=dilate(np.stack([r[1] for r in R]).reshape(*sh,4),ok);b=[dilate(np.stack([r[3][i] for r in R]).reshape(*sh,3),ok) for i in range(2)];vol=[sky,*b];print(it,time.time()-t0,ok.mean(),sky[...,0].mean(),b[0].mean((0,1,2)),b[0].max(),flush=True)
    np.savez(O+'vol.npz',sky=sky,day=b[0],sunset=b[1])
