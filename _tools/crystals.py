import numpy as np, amesh
ART='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
def crystal(r,L,rad,d,base):
    """one six-sided crystal, base point, direction"""
    d=np.array(d,float); d/=np.linalg.norm(d); a=np.cross(d,[.3,.1,.9]); a/=np.linalg.norm(a); b=np.cross(d,a); an=np.arange(6)*np.pi/3+r.uniform(-.16,.16,6); rr=rad*r.uniform(.78,1.18,6); h1=L*r.uniform(.70,.84); tip=np.array([r.uniform(-.25,.25)*rad,r.uniform(-.25,.25)*rad]); V=[];N=[];C=[];U=[];T=[]
    P=lambda i,h,k: base+d*h+(a*np.cos(an[i%6])+b*np.sin(an[i%6]))*rr[i%6]*k; ap=base+d*L+a*tip[0]+b*tip[1]; rnd=r.random(); hs=h1+rad*r.uniform(-.55,.55,6)
    def face(q,uv,hh):
        n=np.cross(q[1]-q[0],q[2]-q[0]); n/=np.linalg.norm(n)+1e-9; m=np.mean(q,0)-(base+d*np.dot(np.mean(q,0)-base,d)); q2=list(q)
        if np.dot(n,m)+np.dot(n,d)*.2*(len(q)==3)<0: q2=q2[::-1]; uv=uv[::-1]; hh=hh[::-1]; n=-n
        o=len(V); V.extend(q2); N.extend([n]*len(q2)); C.extend([[x,0,0,rnd] for x in hh]); U.extend(uv); T.append([o,o+1,o+2]); 
        if len(q2)==4: T.append([o,o+2,o+3])
    for i in range(6): face([P(i,-.25*rad*2,1.12),P(i+1,-.25*rad*2,1.12),P(i+1,hs[(i+1)%6],.94),P(i,hs[i],.94)],[(0,0),(1,0),(1,.8),(0,.8)],[0,0,hs[(i+1)%6]/L,hs[i]/L]); face([P(i,hs[i],.94),P(i+1,hs[(i+1)%6],.94),ap],[(0,.8),(1,.8),(.5,1)],[hs[i]/L,hs[(i+1)%6]/L,1])
    return np.array(V),np.array(N),np.array(C),np.array(U,float),np.array(T)
ps=[]
for k,(n,L,sp) in enumerate(((15,2.3,.62),(12,1.6,.55),(9,1.0,.40),(7,.62,.26),(22,1.2,1.0),(5,.38,.12))):
    r=np.random.default_rng(40+k); A=[[],[],[],[],[]]; o=0
    for i in range(n):
        q=(i+.5)/n; an=i*2.39996+r.uniform(-.3,.3); R=sp*np.sqrt(q)*(.9 if k!=4 else 1.3); t=r.uniform(.25,1.0)*(.35+q*.95); l=L*(1-.72*q**.7)*r.uniform(.75,1.15); c=crystal(r,l,l*r.uniform(.085,.14)+.012,(np.cos(an)*t,1,np.sin(an)*t),np.array([np.cos(an)*R,-.05*L,np.sin(an)*R]))
        for z in range(4): A[z].append(c[z])
        A[4].append(c[4]+o); o+=len(c[0])
    V,N,C,U,T=[np.concatenate(z) for z in A]; f=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]]); w=np.einsum('ij,ij->i',f,N[T[:,0]])<0; T[w]=T[w][:,[0,2,1]]; ps.append(amesh.Piece('c%d'%k,V,{'Fx/Crystal':T},N=N,C=C,uv=U,rest=V))
amesh.write(ART+'crystals.amesh',ps); print('crystals',[len(p.V) for p in ps])
