"""The old ward in the floor behind the great door: a square frame with a round pit, and two rings and a hub of carved stones that lie in it (and turn above it once mended).
Blender, Unity closed. y up, middle of the ward at the origin, floor at y=0."""
import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
import masonry
from peek import peek
LOOK='look' in sys.argv; t0=time.time(); seed(77); PI2=2*math.pi; SQ=1.95; RI=1.62; MAT='Carve/ward'; b=Build()
def uvof(P): return np.stack([P[:,0]/(2*SQ)+.5,P[:,2]/(2*SQ)+.5],1)
def seg(a0,a1,r0,r1,y0,y1,part,joint=.007,outer=None,**k):
    """one stone of a ring, between two angles (from +z towards +x), two radii and two heights"""
    k={**dict(bev=.016,cell=.075,chips=2.2,chip=.045,rough=.004),**k}; rm=(r0+r1)/2; L=rm*(a1-a0); P,T=stone(L-2*joint,y1-y0,r1-r0-2*joint,back=True,**k); u=P[:,0]/L+.5; v=P[:,2]/(r1-r0)+.5; an=a0+(a1-a0)*u; an=(a0+a1)/2+(an-(a0+a1)/2)
    R1=np.full(len(P),r1) if outer is None else outer(an); r=r0+(R1-r0)*v; r=np.where(outer is None,r,np.minimum(r,R1-.006)) if outer is not None else r; Q=np.stack([np.sin(an)*r,P[:,1]+(y0+y1)/2,np.cos(an)*r],1); b.part=part; b.add(Q,T,MAT,None,uvof(Q)); return Q
sq=lambda an: SQ/np.maximum(np.abs(np.sin(an)),np.abs(np.cos(an)))-.004
for i in range(16): seg(PI2*i/16,PI2*(i+1)/16,RI,2.2,-.27,U(.004,.014),0,outer=sq,cell=.12,chips=1.0,chip=.028)
turn(b,[(0,-.20),(.6,-.20),(1.2,-.20),(RI+.02,-.20)],(0,0,0),'Stone/Mortar',40)
names={0:'ward_frame'}; n=1
for i in range(12): seg(PI2*i/12,PI2*(i+1)/12,1.15,1.60,-.15,.010+U(-.004,.004),n); names[n]='ward_a%d'%i; n+=1
for i in range(8): seg(PI2*i/8,PI2*(i+1)/8,.66,1.13,-.15,.010+U(-.004,.004),n); names[n]='ward_b%d'%i; n+=1
for i in range(4): seg(PI2*i/4,PI2*(i+1)/4,.17,.64,-.15,.012,n); names[n]='ward_c%d'%i; n+=1
print('stones',n,'tris',sum(len(q) for q in b.T),'%.0fs'%(time.time()-t0))
if LOOK: peek([(np.concatenate(b.V),np.concatenate(b.T))],[((0,1.9,-6.2),(0,.4,0),50),((2.2,2.6,-2.6),(0,0,0),50)],'C:/Users/addu3/Desktop/wizworld/_tools/out/ward',samples=12); sys.exit()
ps=b.bake('ward',ao=.35,rays=20,moss=.22,centre=True); cen={}
for p in ps:
    k=int(p.name.split('_')[-1]); cen[names[k]]=b.centres[p.name]; p.name=names[k]
save('ward',ps,cen); print('all %.0fs'%(time.time()-t0))
