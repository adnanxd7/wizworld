"""The room behind the great door: a tall vaulted nave with niches, and stairs that lead down into glowing water. Blender, Unity closed.
x across, y up from the hall floor, z inwards from the front of the hall."""
import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
from peek import peek
LOOK='look' in sys.argv; t0=time.time(); seed(57)
W=5.8; SP=6.2; A=Arch(W,SP,.85); Z0=1.40; BAY=3.72; ZR=[Z0+BAY*i for i in range(4)]; ZE=ZR[3]; DOOR=Arch(4.4,3.8,.9); GATE=Arch(3.5,2.7,.85); NICHE=Arch(1.75,2.75,.85,BAY/2); b=Build()
def rolls(a,z,legs=True):
    for s in archpath(a,z,legs=legs): sweep(b,ROLL,s,joint=.6)
FOOT=[(0,-.2),(-.10,-.2),(-.10,.02),(-.05,.07),(0,.09)]
# ---------------- side walls: a plain bay where the door leaves stand open, then two bays with deep niches
for s in (-1,1):
    for i in range(3):
        k=b.mark(); bl=courses(BAY,SP,(.38,.54),(.6,1.25)); bl=fit(bl,[NICHE.grow(.30)],tuck=.05) if i else bl; wall(b,thin(bl,.014),0,.32,chips=1.1)
        if i:
            ring(b,NICHE,.30,-.05,.95,.36,legs=True,chips=1); rolls(NICHE,-.05); wall(b,fit(courses(BAY,NICHE.top,(.34,.46),(.45,.8)),within=NICHE,tuck=.1),.86,.3); b.quad((BAY/2-.9,0,0),(BAY/2-.9,0,.95),(BAY/2+.9,0,.95),(BAY/2+.9,0,0),'Stone/Mortar')
            for w,h,y,d in ((1.36,.22,0,.86),(1.16,.40,.20,.72),(1.30,.16,.58,.80)): b.block(BAY/2-w/2,BAY/2+w/2,y,y+h,.86-d,.88,back=True,bev=.03,chips=1.5,cell=.3)          # what the statue stands on
            for p in archpath(NICHE.grow(.32),0,legs=False): sweep(b,[(.0,-.02),(.0,-.14),(.06,-.20),(.14,-.20),(.18,-.14),(.20,-.02)],p,joint=.6)
        (onleft(b,k,-W/2,ZR[i]) if s<0 else onright(b,k,W/2,ZR[i+1]))
    for y,prof in ((SP-.06,None),(.16,FOOT)): k=b.mark(); string(b,0,ZE-Z0,y,0,prof=prof); (onleft(b,k,-W/2,Z0) if s<0 else onright(b,k,W/2,ZE))
for i in range(3): vault(b,A,ZR[i],ZR[i+1],step=.5,ln=(.7,1.4),cell=.34)
ridge(b,A,Z0,ZE,.15)
for i,z in enumerate((Z0+.22,ZR[1],ZR[2],ZE-.22)):
    rib(b,A,z,.40,.32,boss=i in (1,2))
    for s in (-1,1): column(b,s*(W/2-.03),z,SP-.16,.16,rings=0); column(b,s*(W/2-.05),z-.21,SP-.16,.09,rings=0); column(b,s*(W/2-.05),z+.21,SP-.16,.09,rings=0)
# ---------------- the wall round the door, seen from inside, and the end wall with the way down
V2=Arch(W,SP,.85,W/2); d=DOOR.grow(.42); d.cx=W/2; k=b.mark(); wall(b,fit(courses(W,A.top,(.38,.54),(.6,1.25)),[d],within=V2,tuck=.1),0,.3,chips=1); onback(b,k,W/2,Z0)
for s in (-1,1): b.block(s*2.58-.40,s*2.58+.40,-.18,0,Z0-.02,Z0+.20,'Stone/Floor',back=True)
g=GATE.grow(.40); g.cx=W/2; k=b.mark(); wall(b,fit(courses(W,A.top,(.38,.54),(.6,1.25)),[g],within=V2,tuck=.1),0,.3,chips=1); b.move(k,None,(-W/2,0,ZE)); ring(b,GATE,.40,ZE-.12,.80,.42,legs=True,chips=1); rolls(GATE,ZE-.12)
for p in archpath(GATE.grow(.44),ZE,legs=False): sweep(b,[(.0,-.02),(.0,-.16),(.06,-.24),(.16,-.24),(.20,-.18),(.22,-.02)],p,joint=.6)
for s in (-1,1): column(b,s*2.42,ZE-.20,3.0,.16,rings=0)
panel(b,-1.45,1.45,6.35,8.15,ZE-.07,'Carve/mural_winged')
# ---------------- floor: big slabs with a darker band of long stones down the middle
# (a square is left free in the middle for the old ward, see ward.py)
SQ=1.95; SZ=8.84; ZF0=Z0+.19; ZF1=ZF0+ZE-Z0+.75
for z0,z1 in ((ZF0,SZ-SQ),(SZ+SQ,ZF1)):
    slabs(b,1.75,z1-z0,-W/2-.1,z0,0,size=(.8,1.5)); slabs(b,1.75,z1-z0,W/2+.1-1.75,z0,0,size=(.8,1.5)); slabs(b,W+.2-3.5-.02,z1-z0,-W/2-.1+1.76,z0,.012,size=(1.1,2.0),tilt=.4); b.quad((-3.1,-.10,z0-.3),(-3.1,-.10,z1-(.0 if z1<SZ else -.3)),(3.1,-.10,z1-(.0 if z1<SZ else -.3)),(3.1,-.10,z0-.3 if z0<SZ-SQ else z0))
for s in (-1,1): x0=-W/2-.1 if s<0 else SQ; slabs(b,W/2+.1-SQ,2*SQ,x0,SZ-SQ,0,size=(.8,1.3)); b.quad((x0-.05,-.10,SZ-SQ),(x0-.05,-.10,SZ+SQ),(x0+W/2+.15-SQ,-.10,SZ+SQ),(x0+W/2+.15-SQ,-.10,SZ-SQ))
# ---------------- the stairs, under a vault that steps down with them
SW=3.5; STEP=.165; RUN=.40; NS=20; Z1=ZE+.95; Z2=Z1+NS*RUN; Z3=Z2+3.4; H=NS*STEP; CUT=[0,4,9,14,20]; SPR=2.7
seg=[(ZE+.34 if j==0 else Z1+RUN*CUT[j],Z1+RUN*CUT[j+1] if j<4 else Z3,CUT[j]*STEP,(CUT[j+1]*STEP if j<4 else H)) for j in range(5)]
for j,(a,c,d0,d1) in enumerate(seg):
    T=Arch(SW,SPR-d0,.85); base=-d1-.35
    for s in (-1,1): k=b.mark(); wall(b,[(q[0],q[1],q[2]+base,q[3]+base) for q in thin(courses(c-a,SPR-d0-base,(.36,.50),(.5,1.1)),.012)],0,.3); (onright(b,k,SW/2,c) if s>0 else onleft(b,k,-SW/2,a))
    vault(b,T,a,c,step=.46); rib(b,T,a+.20,boss=False); ridge(b,T,a,c,.10)
    if j:
        up=d0-seg[j-1][2]; k=b.mark(); wall(b,[(q[0]-SW/2,q[1]-SW/2,q[2]+SPR-d0,q[3]+SPR-d0) for q in fit(courses(SW,4.5),[Arch(SW,0,.85,SW/2)],within=Arch(SW,up,.85,SW/2),tuck=.1)],0,.3); b.move(k,None,(0,0,a)); ring(b,T,.30,a-.05,.34,.42)
        for p in archpath(T,a-.05,legs=False): sweep(b,ROLL,p,joint=.6)
for i in range(NS):
    x=-SW/2; y=-(i+1)*STEP
    while x<SW/2-.02: l=U(.8,1.5); q=min(x+l,SW/2); q=SW/2 if SW/2-q<.35 else q; b.block(x,q,y-STEP-.04,y,Z1+i*RUN-.05,Z1+(i+1)*RUN,'Stone/Floor',back=True,gap=.004,bev=.022,out=.008,wob=.25,chips=2.4,chip=.07,cell=.3); x=q
x=-SW/2
while x<SW/2-.02: l=U(.8,1.5); q=min(x+l,SW/2); q=SW/2 if SW/2-q<.35 else q; b.block(x,q,-STEP-.04,0,Z1-.42,Z1,'Stone/Floor',back=True,gap=.004,bev=.024,out=.006,wob=.2,chips=2,chip=.07,cell=.3); x=q
b.quad((-1.8,-.12,Z1-.1),(-1.8,-H-.12,Z2),(1.8,-H-.12,Z2),(1.8,-.12,Z1-.1)); slabs(b,SW+.2,Z3-Z2+.2,-SW/2-.1,Z2-.02,-H); b.quad((-1.9,-H-.1,Z2),(-1.9,-H-.1,Z3+.1),(1.9,-H-.1,Z3+.1),(1.9,-H-.1,Z2))
# the far end under water: a dark archway
T=Arch(SW,SPR-H,.85,SW/2); k=b.mark(); wall(b,[(q[0]-SW/2,q[1]-SW/2,q[2]-H,q[3]-H) for q in fit(courses(SW,SPR+3),[],within=Arch(SW,SPR,.85,SW/2),tuck=.1)],0,.3); b.move(k,None,(0,0,Z3))
# ---------------- plain backing behind everything, so that no chink shows the sky
def back(k,a,w,top,z,within=None):
    """a sheet behind a wall, with the opening a left free"""
    n=int(w/.12); 
    for i in range(n):
        x0,x1=w*i/n,w*(i+1)/n; xm=(x0+x1)/2; y=0
        for q in np.linspace(a.top+.02,0,60):
            if a.half(q)>abs(xm-a.cx): y=q; break
        t=top if within is None else max([q for q in np.linspace(0,top,120) if within.half(q)>=abs(xm-within.cx)] or [0])
        if t>y: b.quad((x0,y,z),(x0,t,z),(x1,t,z),(x1,y,z))
for s in (-1,1):
    for i in (1,2):
        k=b.mark(); back(k,NICHE.grow(.16),BAY,SP,.20); b.quad((BAY/2-1.25,-.1,.95),(BAY/2-1.25,5.3,.95),(BAY/2+1.25,5.3,.95),(BAY/2+1.25,-.1,.95)); (onleft(b,k,-W/2,ZR[i]) if s<0 else onright(b,k,W/2,ZR[i+1]))
k=b.mark(); g=GATE.grow(.22); g.cx=W/2; back(k,g,W,A.top,.22,V2); b.move(k,None,(-W/2,0,ZE)); k=b.mark(); g=DOOR.grow(.2); g.cx=W/2; back(k,g,W,A.top,.22,V2); onback(b,k,W/2,Z0)
def hull(b,x,y0,y1,z0,z1,end=True):
    b.quad((-x,y0,z0),(-x,y1,z0),(-x,y1,z1),(-x,y0,z1)); b.quad((x,y0,z1),(x,y1,z1),(x,y1,z0),(x,y0,z0)); b.quad((-x,y1,z0),(x,y1,z0),(x,y1,z1),(-x,y1,z1)); 
    if end: b.quad((-x,y0,z1),(-x,y1,z1),(x,y1,z1),(x,y0,z1))
hull(b,W/2+1.02,-.4,11.4,Z0-.05,ZE+.36,False); hull(b,SW/2+.42,-H-.6,SPR+3.4,ZE+.30,Z3+.45)
print('nave z %.2f stairs %.2f..%.2f down %.2f end %.2f tris %d %.0fs'%(ZE,Z1,Z2,H,Z3,sum(len(q) for q in b.T),time.time()-t0))
if LOOK:
    peek([(np.concatenate(b.V),np.concatenate(b.T))],[((0,1.7,-3.0),(0,2.6,8),62),((0,1.7,3.2),(0,2.2,14),70),((.6,1.7,11.6),(-.2,-1.0,18),66),((-.4,-1.6,20.5),(.2,1.0,13),70)],'C:/Users/addu3/Desktop/wizworld/_tools/out/nv',samples=14,sun=(20,0,0),lamps=[((0,4.5,6.5),260),((0,3.2,14.5),160),((0,.6,20.5),260)]); print('looked %.0fs'%(time.time()-t0)); sys.exit()
b.bake('nave',ao=1.4,rays=14,moss=.36,split=7.5,ground=None)
# daylight only comes in through the door: the further in, the less of it
for p in b.pieces:
    P=p.V if hasattr(p,'V') else None
    if P is None: print([q for q in dir(p) if q[0]!='_']); break
    z=np.maximum(P[:,2]-1.0,0); hgt=np.abs(P[:,1]-2.6); day=1/(1+(z/3.4)**2+(hgt/9)**2); p.C=p.C.copy(); p.C[:,0]=np.clip(p.C[:,0]*(.24+.50*day),0,1)
q=Build(); hull(q,3.95,-1,11.5,.35,ZE+.5); hull(q,2.25,-H-1,SPR+3.5,ZE+.3,Z3+.5); q.bake('shade',ao=.1,rays=1); save('nave',b.pieces+q.pieces); print('all %.0fs'%(time.time()-t0))
