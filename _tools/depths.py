"""Chapter 2: the sunken hall below the stairs. Columns and arches stand in dark water, a broken stone path leads across to a closed door. Blender, Unity closed.
x across, y up from the path, z away from the foot of the stairs."""
import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
from peek import peek
LOOK='look' in sys.argv; t0=time.time(); seed(91)
W=9.0; SP=6.6; LOW=-1.4; BAY=5.0; N=6; L=BAY*N; A=Arch(W,SP,.85); GATE=Arch(3.5,2.7,.85); DOOR=Arch(4.4,3.8,.9); OPEN=Arch(3.3,3.0-LOW,.85,BAY/2); V2=Arch(W,SP,.85,W/2); b=Build()
BIG=dict(cell=.55,chips=.8,chip=.06)
def rolls(a,z,legs=True):
    for s in archpath(a,z,legs=legs): sweep(b,ROLL,s,joint=1.0)
# ---------------- the rows of arches on both sides; the first and the last bay are closed and carry pictures
for s in (-1,1):
    for i in range(N):
        k=b.mark(); shut=i in (0,N-1); bl=courses(BAY,SP-LOW,(.42,.60),(.8,1.5)); wall(b,thin(bl if shut else fit(bl,[OPEN.grow(.30)],tuck=.05),.012),0,.34,**BIG)
        if shut: pic={(-1,0):'mural_builders',(1,0):'mural_guardian',(-1,N-1):'wall_1',(1,N-1):'wall_2'}[(s,i)]; panel(b,BAY/2-1.45,BAY/2+1.45,1.0-LOW,2.8-LOW,-.05,'Carve/'+pic)
        else: ring(b,OPEN,.32,-.05,.95,.52,legs=True,chips=.8,cell=.34); rolls(OPEN,-.05)
        b.move(k,None,(0,LOW,0)); onleft(b,k,-W/2,BAY*i) if s<0 else onright(b,k,W/2,BAY*(i+1))
    k=b.mark(); string(b,0,L,SP-.08,0,joint=1.4); onleft(b,k,-W/2,0) if s<0 else onright(b,k,W/2,L)
    for i in range(N+1): z=min(max(BAY*i,.24),L-.24); column(b,s*(W/2-.04),z,SP-LOW-.14,.21,y=LOW)
    # the side aisle: rough and plain, it is only seen through the arches
    k=b.mark(); wall(b,thin(courses(L-2*BAY,7.6,(.6,.85),(1.2,2.2)),.02),0,.3,cell=.9,chips=.8); b.move(k,None,(0,LOW-.1,0)); onleft(b,k,-9.5,BAY) if s<0 else onright(b,k,9.5,L-BAY)
    vault(b,Arch(4.3,3.6,.85,s*7.42),BAY,L-BAY,step=.85,ln=(1.3,2.3),cell=.9)
    for z,f in ((BAY,1),(L-BAY,-1)): b.quad(*[(x,y,z) for x,y in ((s*5.2,LOW-.1),(s*5.2,7),(s*9.6,7),(s*9.6,LOW-.1))][::(1 if f*s<0 else -1)])
# ---------------- the great vault
vault(b,A,0,L,step=.72,ln=(1.0,1.9),cell=.55); ridge(b,A,0,L,.16)
for i in range(N+1): z=min(max(BAY*i,.26),L-.26); rib(b,A,z,.46,.36,boss=0<i<N)
# ---------------- the wall at the stairs and the wall with the door
g=GATE.grow(.40); g.cx=W/2; k=b.mark(); wall(b,fit(courses(W,A.top,(.42,.6),(.7,1.4)),[g],within=V2,tuck=.1),0,.3,**BIG); onback(b,k,W/2,.02); ring(b,GATE,.40,-.36,.46,.46,legs=True,chips=.9)
d=DOOR.grow(.42); d.cx=W/2; k=b.mark(); wall(b,fit(courses(W,A.top,(.42,.6),(.7,1.4)),[d],within=V2,tuck=.1),0,.3,**BIG); b.move(k,None,(-W/2,0,L)); ring(b,DOOR,.42,L-.14,.80,.46,legs=True,chips=1); rolls(DOOR,L-.14)
for p in archpath(DOOR.grow(.46),L,legs=False): sweep(b,[(.0,-.02),(.0,-.16),(.06,-.24),(.16,-.24),(.20,-.18),(.22,-.02)],p,joint=.8)
panel(b,-1.45,1.45,8.6,10.4,L-.07,'Carve/mural_winged')
# a short passage behind the door
T=Arch(4.7,3.8,.9); Z4=L+3.2
for s in (-1,1): k=b.mark(); wall(b,courses(Z4-L-.6,3.8),0,.3,**BIG); onleft(b,k,-T.w/2,L+.6) if s<0 else onright(b,k,T.w/2,Z4)
vault(b,T,L+.6,Z4,step=.6,cell=.5); slabs(b,4.9,Z4-L+.1,-2.45,L-.1,0); b.quad((-2.5,-.12,L),(-2.5,-.12,Z4+.2),(2.5,-.12,Z4+.2),(2.5,-.12,L))
# ---------------- floors: a landing at each end, the path between them, broken in the middle
G0,G1=11.5,18.5; PW=3.4
for z0,z1 in ((-.05,BAY),(L-BAY,L)):
    slabs(b,W+.2,z1-z0,-W/2-.1,z0,0,size=(.9,1.7)); b.quad((-W/2,-.12,z0),(-W/2,-.12,z1-.02),(W/2,-.12,z1-.02),(W/2,-.12,z0))
def edge(z,back):
    """the side of a landing that looks onto the water, left and right of the path"""
    for x0 in (-W/2,PW/2):
        k=b.mark(); w=W/2-PW/2; wall(b,courses(w,-LOW-.06,(.4,.55),(.7,1.3)),0,.3,**BIG); b.move(k,None,(0,LOW-.06,0)); onback(b,k,x0+w,z) if back else b.move(k,None,(x0,0,z))
edge(BAY,True); edge(L-BAY,False)
for z0,z1 in ((BAY,G0),(G1,L-BAY)):
    slabs(b,PW-.5,z1-z0,-PW/2+.25,z0,.0,size=(.9,1.6)); b.quad((-PW/2,-.13,z0),(-PW/2,-.13,z1),(PW/2,-.13,z1),(PW/2,-.13,z0))
    for s in (-1,1):
        k=b.mark(); wall(b,courses(z1-z0,-LOW-.1,(.42,.6),(.8,1.5)),0,.3,**BIG); b.move(k,None,(0,LOW-.05,0)); onright(b,k,-PW/2,z1) if s<0 else onleft(b,k,PW/2,z0)
        z=z0
        while z<z1-.05: l=min(U(.9,1.6),z1-z); l=z1-z if z1-z-l<.4 else l; x=s*(PW/2-.13); b.block(x-.16,x+.16,-.12,.20+U(-.02,.02),z,z+l,'Stone/Wall',back=True,bev=.035,chips=2.4,chip=.08,cell=.35); z+=l
    # the broken end
    e=z1 if z1==G0 else z0; f=1 if z1==G0 else -1; k=b.mark(); wall(b,courses(PW,-LOW-.1,(.4,.55),(.6,1.1)),0,.3,**BIG); b.move(k,None,(-PW/2,LOW-.05,0)); (b.move(k,rotm(0,180,0),(0,0,e)) if f>0 else b.move(k,None,(0,0,e)))
    for i in range(5): x=-1.35+i*.68; b.block(x-.3,x+.3,-.34,-.02+U(-.03,.0),min(e,e+f*U(.15,.75)),max(e,e+f*.02),'Stone/Floor',back=True,chips=5,chip=.12,cell=.2,wob=2)
b.quad((-9.7,LOW-.1,-.2),(-9.7,LOW-.1,L+.2),(9.7,LOW-.1,L+.2),(9.7,LOW-.1,-.2))
# ---------------- a plain hull behind everything
def hull(x,y0,y1,z0,z1,ends):
    b.quad((-x,y0,z0),(-x,y1,z0),(-x,y1,z1),(-x,y0,z1)); b.quad((x,y0,z1),(x,y1,z1),(x,y1,z0),(x,y0,z0)); b.quad((-x,y1,z0),(x,y1,z0),(x,y1,z1),(-x,y1,z1))
def back(k,a,w,top,z,within):
    n=int(w/.15)
    for i in range(n):
        x0,x1=w*i/n,w*(i+1)/n; xm=(x0+x1)/2; y=0
        for q in np.linspace(a.top+.02,0,60):
            if a.half(q)>abs(xm-a.cx): y=q; break
        t=max([q for q in np.linspace(0,top,120) if within.half(q)>=abs(xm-within.cx)] or [0])
        if t>y: b.quad((x0,y,z),(x0,t,z),(x1,t,z),(x1,y,z))
k=b.mark(); g=GATE.grow(.2); g.cx=W/2; back(k,g,W,A.top,.24,V2); onback(b,k,W/2,.02); k=b.mark(); g=DOOR.grow(.2); g.cx=W/2; back(k,g,W,A.top,.24,V2); b.move(k,None,(-W/2,0,L)); hull(10,LOW-.2,14.6,-.3,L+.3,False)
print('hall tris %d top %.1f %.0fs'%(sum(len(q) for q in b.T),A.top,time.time()-t0))
# ================ the stones of the path that Restora lifts out of the water
q=Build(); n=0; when=[]
def put(kind,*a,**k):
    global n
    q.part=n; q.block(*a,back=True,**k); n+=1; when.append(kind)
z=G0
for i in range(5):
    l=(G1-G0)/5
    for s in (-1,1): put('side',*sorted((s*(PW/2-.42),s*PW/2)),LOW+.1,-.14,z,z+l,'Stone/Wall',bev=.04,chips=2.5,chip=.08,cell=.35,gap=.006); 
    for s in (-1,1): put('kerb',*sorted((s*(PW/2-.29),s*(PW/2+.03))),-.12,.20,z,z+l,'Stone/Wall',bev=.035,chips=2.4,chip=.08,cell=.35)
    z+=l
z=G0
for i in range(7):
    l=(G1-G0)/7; c=sorted((-PW/2+.27,U(-.7,-.2),U(.35,.8),PW/2-.27))
    for x0,x1 in zip(c,c[1:]): put('deck',x0,x1,-.22,.0,z,z+l,'Stone/Floor',bev=.024,chips=1.8,chip=.07,cell=.35,gap=.006,wob=.4,out=.004)
    z+=l
print('loose stones',n)
if LOOK:
    V=np.concatenate(b.V+q.V); o=0; T=np.concatenate(b.T); T=np.concatenate([T]+[t+len(np.concatenate(b.V)) for t in [np.concatenate(q.T)]])
    peek([(V,T)],[((0,1.7,.4),(0,2.6,20),66),((1.2,1.7,9.0),(-2,2.2,20),70),((0,1.7,26.0),(0,3.4,8),66),((-3.2,1.7,27.2),(2.0,2.2,31),70)],'C:/Users/addu3/Desktop/wizworld/_tools/out/dp',samples=12,sun=(20,0,0),lamps=[((0,5.5,3),260),((-7.5,1.5,12.5),160),((7.5,1.5,17.5),160),((0,5.5,26),260)]); print('looked %.0fs'%(time.time()-t0)); sys.exit()
b.bake('depths',ao=1.6,rays=12,moss=.44,split=10,ground=None)
for p in b.pieces: p.C=p.C.copy(); p.C[:,0]=np.clip(p.C[:,0]*.72,0,1)
save('depths',b.pieces); q.bake('path',ao=.5,rays=12,moss=.5,centre=True); save('depths_move',q.pieces,q.centres); json.dump(when,open(ART+'depths_kinds.json','w')); print('all %.0fs'%(time.time()-t0))
