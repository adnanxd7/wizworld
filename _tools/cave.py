import sys,time; import numpy as np
from field import *; import amesh
ART='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
t0=time.time(); H=float(sys.argv[1]) if len(sys.argv)>1 else .34
F=Field((-38,-8,-40),(42,33,33),H,3); X,Y,Z=F.X,F.Y,F.Z
# ---- the empty space
wx=F.noise(14,1)*1.6; wz=F.noise(14,2)*1.6
G=type('G',(),{})(); G.X=X+wx; G.Y=Y; G.Z=Z+wz
a=ell(G,(0,5,-6),(24,17,25)); a=smin(a,ell(G,(20,3,3),(17,14,21)),5); a=smin(a,ell(G,(-9,9,-15),(14,15,13)),5); a=smin(a,ell(G,(-20,3.2,9),(8.5,6.5,7)),2.5); a=smin(a,ell(G,(0,6,17),(12,10,12)),4)
q=np.maximum(np.maximum(np.abs(X)-8.2,np.abs(Y-5)-7),np.abs(Z-24)-5.5); a=smin(a,q,1.5)                      # the niche that holds the ancient gateway
a=smin(a,capsule(F,(-7,13,-12),(-8.4,35,-13.2),4.6,3.1),3.0)                                                        # the hole the carriage fell through
# ---- rock texture in the shape itself
near=np.abs(a)<6
r1=F.noise(10,5); r2=F.noise(5,6); r3=F.noise(2.6,7); r4=F.noise(1.3,8)
rough=1.9*r1+.95*r2-.55*np.abs(r2)+.15*r3+.05*r4; led=(Y/2.6+.35*r2+.9*r1); led=np.abs(led-np.floor(led)-.5)*2; rough+=.40*(ss(.25,.75,led)-.5)
fa=F.facets(near,4.6,1,1.0)*1.9+F.facets(near,2.3,2,1.0)*.62+F.facets(near,1.0,3,1)*.14
tun=ss(3.5,1.0,np.maximum(np.abs(X)-4.0,np.abs(Y-3.8)-4.6))*ss(23,25.5,Z)                                              # keep the doorway itself clean
air=a+(rough*.9+fa)*(1-tun*.9)
for (x,z,r,s) in ((13.5,15.5,1.5,1),(-15.5,-20,1.3,2),(22,-11,1.7,3),(-27,-6,1.6,4)):                             # pillars from floor to roof
    d=np.sqrt((X-x-.5*r1)**2+(Z-z-.5*r2)**2); wst=r*(1+1.5*ss(6,-3,Y)*.7+1.6*ss(8,20,Y)); air=smax(air,(wst+.35*r3+.18*r4-d),1.6)
rng=np.random.default_rng(11)
def path_d(px,pz):
    P=np.array([(-3,-17),(1.5,-9),(-1,-3),(-8,-5),(-1,4),(0,14),(0,28)],float); d=np.full(np.broadcast(px,pz).shape,1e9)
    for A,B in zip(P,P[1:]): e=B-A; t=np.clip(((px-A[0])*e[0]+(pz-A[1])*e[1])/(e@e),0,1); d=np.minimum(d,np.hypot(px-A[0]-t*e[0],pz-A[1]-t*e[1]))
    return d
# ---- the ground
gx,gz=X[:,:,:],Z[:,:,:]; n5=F.noise(6,20)[:,F.n[1]//3:F.n[1]//3+1,:]; n2=F.noise(2.2,21)[:,F.n[1]//3:F.n[1]//3+1,:]; n1=F.noise(.9,22)[:,F.n[1]//3:F.n[1]//3+1,:]
pd=path_d(gx[:,:,0:1].repeat(1,2)+0*gz,gz+0*gx)[:, :1, :]; calm=ss(1.6,5.5,pd); shore=ss(7.5,17,gx+1.6*n5+.05*(gz-0)); 
fl=.10+.42*n5*(.18+.82*calm)+.16*n2*(.25+.75*calm)+.05*n1*calm-4.6*shore+1.15*ss(-13,-22,gx+.8*n5)*ss(-4,6,gz)+1.6*ss(15,30,np.hypot(gx+3,gz+8))*ss(2,-6,gz-18)*(1-ss(6,9,gx))
cr=np.hypot(gx+7,gz+11.5); fl+=-.42*ss(5.2,1.5,cr)+.38*np.exp(-((cr-5.6)/1.1)**2)*calm                       # where the carriage hit
fl=fl*(1-ss(18,24,gz)*ss(7,5,np.abs(gx)))+0.0
isl=2.9*np.exp(-(((gx-19)/3.6)**2+((gz-3)/2.8)**2))+3.4*np.exp(-(((gx-27)/3.5)**2+((gz-12)/4)**2))+2.6*np.exp(-(((gx-17)/2.6)**2+((gz+12)/3)**2)); fl+=isl*(1+.3*n2)
air=smax(air,fl-Y,.7)
# ---- stone teeth from roof and floor, away from the walking path
for k in range(170):
    x,z=rng.uniform(-32,36),rng.uniform(-34,24); ix,iz=int((x-F.lo[0])/H),int((z-F.lo[2])/H); col=air[ix,:,iz]; op=np.nonzero(col<0)[0]
    if len(op)<8: continue
    y0,y1=F.y[op[0]],F.y[op[-1]]; p=path_d(np.array(x),np.array(z)); up=rng.random()<.42 and p>3.4; hole=np.hypot(x+7.5,z+12)<6
    if (not up) and hole: continue
    L=rng.uniform(.9,3.8 if up else 6.0)*(1 if y1-y0>7 else .4); R=L*rng.uniform(.10,.17)+.12; A=(x,y0-.5,z) if up else (x+rng.normal()*.1,y1+.8,z); B=(x+rng.normal()*.08*L,y0+L,z+rng.normal()*.08*L) if up else (x,y1-L,z)
    m=2.2+R; i0,i1=[int(np.clip((v-F.lo[0])/H,0,F.n[0])) for v in (x-m,x+m)]; k0,k1=[int(np.clip((v-F.lo[2])/H,0,F.n[2])) for v in (z-m,z+m)]; sub=type('S',(),{})(); sub.X=F.X[i0:i1]; sub.Y=F.Y; sub.Z=F.Z[:,:,k0:k1]
    c=capsule(sub,A,B,R*1.9,.045)-(.10*r4[i0:i1,:,k0:k1]+.10*r3[i0:i1,:,k0:k1])*R*1.6; air[i0:i1,:,k0:k1]=smax(air[i0:i1,:,k0:k1],-c,.45)
# keep clear headroom over the path, and the doorway
clear=np.maximum(pd-2.0,np.abs(Y-1.9-0*pd)-1.55); air=np.where(Y>fl+.05,smin(air,clear,.5),air)
tnl=np.maximum(np.maximum(np.abs(X)-3.35,np.abs(Y-3.9)-4.3),27.0-Z); air=smin(air,tnl,.35)   # the passage behind the gateway
f=nd.gaussian_filter(air.astype(np.float32),.62); f[:2]=9; f[-2:]=9; f[:,:2]=9; f[:,:,:2]=9;  f[:,-2:]=np.maximum(f[:,-2:],-9)
P,T=nets(f,F); g=grad(f,F,P); fn=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); s=np.einsum('ij,ij->i',fn,g[T[:,0]]); print('facing air %.2f'%(s>0).mean()); 
if (s>0).mean()<.5: T=T[:,[0,2,1]]
# drop bits nobody can reach (closed bubbles)
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
_,lab=connected_components(coo_matrix((np.ones(len(T)*2),(np.r_[T[:,0],T[:,1]],np.r_[T[:,1],T[:,2]])),(len(P),len(P))),False); big=np.bincount(lab).argmax(); T=T[lab[T[:,0]]==big]
N=fnormals(P,T); A=occl(f,F,P,N); K=curve(P,T,N); C=np.ones((len(P),4),np.float32); C[:,0]=np.clip(.12+.88*A,0,1); C[:,1]=np.clip(K*1.9-.05,0,1); dl=ss(24,4,np.hypot(P[:,0]+7.5,P[:,2]+12)); C[:,2]=np.clip(.30+.55*dl*ss(-.2,.8,N[:,1])+.25*sample(r2,F,P),0,1); C[:,3]=.5
ps=[]; ck=np.floor((P[T].mean(1)-F.lo)/np.array([13,50,13])).astype(int); key=ck[:,0]*100+ck[:,2]
for k in np.unique(key):
    t=T[key==k]; u,inv=np.unique(t,return_inverse=True); ps.append(amesh.Piece('cave_%d'%k,P[u],{'Stone/Cave':inv.reshape(-1,3)},N=N[u],C=C[u]))
amesh.write(ART+'cave.amesh',ps); np.savez_compressed('out/cave_floor.npz',x=F.x,z=F.z,y=fl[:,0,:].astype(np.float32)); np.save('out/cave_f.npy',f.astype(np.float16)); print('cave',len(ps),'parts',len(T),'tris %.0fs'%(time.time()-t0))
