"""The great front on the far side of the bridge: a deep doorway between two towers with a round window above, its two door leaves, and the three standing tablets. Blender, Unity closed.
x across, y up from the top step, the front faces -z."""
import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
from peek import peek
LOOK='look' in sys.argv; t0=time.time(); seed(33); W=25.0; H=18.0; LOW=-1.3
class Round:
    """a round window, in the form that fit() understands"""
    def __init__(a,cx,cy,r): a.cx=cx; a.cy=cy; a.r=r; a.s=-1e9; a.top=cy+r
    def half(a,y): d=a.r**2-(y-a.cy)**2; return math.sqrt(d) if d>0 else 0
P0=Arch(4.4,3.8,.9); RY,RR=12.0,2.05
def edge(x):
    """where the wall ends at the top"""
    a=abs(x)
    if a<5.4: return 17.7-1.15*a+.10*math.sin(x*5)
    return 10.6-.42*(a-5.4)+.75*math.sin(x*1.15+.6)+.35*math.sin(x*3.3)-(1.6 if x>8.6 else 0)
b=Build(); g=P0.grow(1.25); g.cx=W/2; ro=Round(W/2,RY,RR+.40); keep=[]
for x0,x1,y0,y1 in fit(courses(W,H-LOW,(.42,.62),(.65,1.40)),[]): keep.append((x0,x1,y0+LOW,y1+LOW))
bl=[]
for q in keep:
    r=[q]
    if q[3]>0: r=fit(r,[g],tuck=.10)
    if q[3]>RY-RR-.6: r=[w for u in r for w in fit([u],[ro],tuck=0)]
    bl+=r
keep=[]
for x0,x1,y0,y1 in bl:
    x=(x0+x1)/2-W/2; e=edge(x)
    if 5.55<min(abs(x0-W/2),abs(x1-W/2)) and max(abs(x0-W/2),abs(x1-W/2))<7.55 and y1<11: continue                    # behind the towers
    if y1<e or (y0<e-.1 and U(0,1)<(.5 if abs(x)>5.4 else 1)): keep.append((x0,x1,y0,min(y1,e+.05) if abs(x)<5.4 else y1))
wall(b,keep,0,.62,ox=-W/2,chips=1.5,back=True,cell=.42)
# ---------------- the doorway: three stepped arches with rolls and slim columns
for gr,z in ((.84,-.10),(.42,.32),(.0,.74)):
    a=P0.grow(gr); ring(b,a,.44,z,.62,.44,legs=True,chips=1.0)
    for side in archpath(a,z-.02,legs=True): sweep(b,ROLL,side,joint=.7)
    for s in (-1,1): column(b,s*(a.w/2+.10),z-.19,a.s+.05,.105,rings=0)
HOOD=[(.0,-.02),(.0,-.16),(.06,-.24),(.16,-.24),(.20,-.18),(.22,-.02)]
for side in archpath(P0.grow(1.30),0,legs=False): sweep(b,HOOD,side,joint=.55)
# a steep gable over the doorway
for s in (-1,1):
    p0,p1=np.array([s*3.55,5.2]),np.array([0,9.55]); d=p1-p0; L=np.linalg.norm(d); d/=L; n=np.array([-d[1],d[0]])*(1 if s>0 else -1); n=n if n[1]>0 else -n
    sweep(b,[(-.05,-.02),(-.05,-.22),(.03,-.32),(.14,-.32),(.20,-.24),(.24,-.02)],[((p0[0],p0[1],0),(n[0],n[1],0),(0,0,1)),((p1[0],p1[1],0),(n[0],n[1],0),(0,0,1))],joint=.7)
    for i in range(6):          # small leaves climbing it
        c=p0+d*L*(i+.6)/6.4+n*.30; P,T=stone(.20,.26,.22,bev=.07,cell=.1,chips=0); an=math.degrees(math.atan2(d[1],d[0])); b.add(P@rotm(0,0,an+s*20).T+np.array([c[0],c[1],-.16]),T)
turn(b,[(.10,0),(.12,.05),(.09,.12),(.17,.22),(.20,.32),(.14,.44),(.06,.52),(.08,.58),(.05,.66),(.0,.70)],(0,9.62,-.16),'Stone/Wall',16)
# ---------------- the round window
def circle(r,z,n=48,y=RY,x=0,a0=0,a1=360): return [((x+r*math.cos(math.radians(a)),y+r*math.sin(math.radians(a)),z),(math.cos(math.radians(a)),math.sin(math.radians(a)),0),(0,0,1)) for a in np.linspace(a0,a1,n+1)]
for i in range(20):
    P,T=stone((RR+.22)*2*math.pi/20-.014,.44,.66,bev=.022,cell=.22,chips=1.1,chip=.05); an=(i+.5+P[:,0]/((RR+.22)*2*math.pi/20))/20*2*math.pi; r=RR+.22+P[:,1]; b.add(np.stack([np.cos(an)*r,RY+np.sin(an)*r,P[:,2]+.24+U(-.006,.006)],1),T[:,[0,2,1]])
sweep(b,ROLL,circle(RR,-.08),joint=.6); sweep(b,HOOD,circle(RR+.46,0),joint=.6)
tube=lambda r: [(r*math.cos(a),r*math.sin(a)) for a in np.linspace(0,2*math.pi,9)[:-1]]
sweep(b,tube(.085),circle(.46,.30,20),joint=.4,closed=True); sweep(b,tube(.05),circle(.20,.30,12),joint=.4,closed=True)
for i in range(8):
    a=math.radians(i*45+22.5); c,s=math.cos(a),math.sin(a); sweep(b,tube(.062),[((c*.50,RY+s*.50,.30),(-s,c,0),(0,0,1)),((c*1.38,RY+s*1.38,.30),(-s,c,0),(0,0,1))],joint=1.2,closed=True); m=math.radians(i*45); x,y=1.40*math.cos(m)*.985,RY+1.40*math.sin(m)*.985; r=1.40*math.sin(math.radians(22.5)); sweep(b,tube(.062),circle(r,.30,12,y,x,i*45-90,i*45+90),joint=.5,closed=True)
    for q in (-1,1): e=math.radians(i*45+q*11); f=math.radians(i*45+q*4); sweep(b,tube(.045),[((1.93*math.cos(f),RY+1.93*math.sin(f),.30),(math.cos(f),math.sin(f),0),(0,0,1)),((2.10*math.cos(e),RY+2.10*math.sin(e),.30),(math.cos(e),math.sin(e),0),(0,0,1))],joint=1,closed=True)
# ---------------- ledges
for y,out,x0,x1 in ((8.35,.16,-12.3,-7.9),(8.35,.16,7.9,12.0),(9.95,.14,-5.2,-2.75),(9.95,.14,2.75,5.2),(.62,.14,-12.4,-7.9),(.62,.14,7.9,12.4),(.62,.14,-5.25,-3.5),(.62,.14,3.5,5.25)):
    x=x0
    while x<x1-.1:
        l=min(U(.9,1.5),x1-x)
        if y+.45<min(edge(x+.1),edge(x+l/2),edge(x+l-.1)): b.block(x,x+l,y,y+.24,-out,.3,back=True,bev=.035,chips=2,chip=.08)
        x+=l
# coping on the gable
for s in (-1,1):
    for i in range(6):
        x0,x1=.02+i*.88,.02+(i+1)*.88; xm=(x0+x1)/2; P,T=stone(1.32,.24,.86,bev=.04,cell=.3,chips=2,chip=.09); b.add(P@rotm(0,0,-s*49).T+np.array([s*xm,17.75-1.15*xm,.26]),T)
# ---------------- two towers; the right one has fallen in
def tower(x,h,w=2.7,p=1.35,spire=False):
    y=LOW; lev=0; stage=((2.2,0),(6.4,.14),(10.4,.26),(99,.36))
    while y<h-.05:
        while y>=stage[lev][0]-.01:
            k=stage[lev][1]; c=.30; q=k; b.block(x-w/2+q-.10,x+w/2-q+.10,y-.02,y+.20,-p+q-.10,.2,back=True,bev=.045,chips=2.4,chip=.09,cell=.4); lev+=1; y+=.18
        e=min(U(.42,.60),h-y); k=stage[lev-1][1] if lev else 0; k=k if lev else 0; k={0:0,1:.07,2:.18,3:.30}[lev]; x0,x1,z0=x-w/2+k,x+w/2-k,-p+k; n=int(y*7)%2; rag=(lambda: U(0,1)<.55) if y>h-1.3 and not spire else (lambda: False)
        slit=(2.9<y+e/2<4.5 or 7.3<y+e/2<9.2 or 11.4<y+e/2<13.0)
        for a,c in ([(x0,x-.17),(x+.17,x1)] if slit else [(x0,x+(-.35 if n else .4)),(x+(-.35 if n else .4),x1)]):
            if not rag(): b.block(a,c,y,y+e,z0,z0+.5,back=True,gap=.006,chips=1.7,chip=.08,cell=.42)
        for sd in (-1,1):
            xs=(x0,x0+.5) if sd<0 else (x1-.5,x1); zm=z0+(.5 if n else .5)+(.42 if n else .0)
            for c,d in (((z0+.5,zm+.02),(zm+.02,.12)) if n else ((z0+.5,.12),)):
                if not rag() and d-c>.1: b.block(xs[0],xs[1],y,y+e,c,d,back=True,gap=.006,chips=1.7,chip=.08,cell=.42)
        if slit: b.quad((x-.2,y,z0+.42),(x-.2,y+e,z0+.42),(x+.2,y+e,z0+.42),(x+.2,y,z0+.42),'Stone/BlockDark')
        b.quad((x0+.1,y,z0+.10),(x0+.1,y+e,z0+.10),(x-.17,y+e,z0+.10),(x-.17,y,z0+.10)); b.quad((x+.17,y,z0+.10),(x+.17,y+e,z0+.10),(x1-.1,y+e,z0+.10),(x1-.1,y,z0+.10)); b.quad((x0+.1,y,.1),(x0+.1,y+e,.1),(x0+.1,y+e,z0+.1),(x0+.1,y,z0+.1)); b.quad((x1-.1,y,z0+.1),(x1-.1,y+e,z0+.1),(x1-.1,y+e,.1),(x1-.1,y,.1)); y+=e
    if spire:
        k=.30; b.block(x-w/2+k-.16,x+w/2-k+.16,y-.02,y+.26,-p+k-.16,.62,back=True,bev=.05,chips=2,chip=.08,cell=.4); y+=.24; hw=w/2-k+.02; zc=-p+k+hw; hs=5.4; n=11
        for i in range(n):
            a,c=hw*(1-i/n),hw*(1-(i+1)/n); y0,y1=y+hs*i/n,y+hs*(i+1)/n; m=(a+c)/2; P,T=stone(2*m,(y1-y0)-.012,2*m,back=True,bev=.03,cell=.34,chips=2.0 if m>.3 else 0,chip=.08); f=1+(a-c)/(2*m)*-(P[:,1]/((y1-y0)/2)); P[:,0]*=f; P[:,2]*=f; b.add(P@rotm(0,U(-.4,.4),0).T+np.array([x,(y0+y1)/2,zc]),T)
            if m>.45:
                for u in (-1,1): b.add(*(lambda Q: (Q[0]+np.array([x+u*(m+.06),(y0+y1)/2,zc-m-.06]),Q[1]))(stone(.16,.24,.16,bev=.05,cell=.1,chips=0)))
        turn(b,[(.10,0),(.13,.05),(.09,.12),(.16,.24),(.18,.34),(.10,.48),(.04,.60),(.0,.62)],(x,y+hs-.12,zc),'Stone/Wall',14)
tower(-6.55,13.7,spire=True); tower(6.55,11.6)
# ---------------- blind arches along the wings
for s in (-1,1):
    for i in range(2):
        a=Arch(1.45,2.5,.95,s*(9.0+i*1.95)); k=b.mark(); ring(b,a,.24,-.13,.30,.40,legs=False,chips=.8); b.move(k,None,(0,1.05,0));
    for i in range(3): column(b,s*(8.02+i*1.95),-.12,2.52,.12,y=.92)
# ---------------- steps and the platform before the door
for i in range(4): slabs(b,9.6+i*.8,.62,-(9.6+i*.8)/2,-3.3-i*.46-.16,-(i+1)*.16,thick=.30,size=(1.0,1.7),chips=1.6)
slabs(b,9.6,3.2,-4.8,-3.3,0,thick=.26,size=(.9,1.5)); slabs(b,4.4,1.7,-2.2,-.12,.0,thick=.26,size=(.9,1.4)); b.quad((-4.7,-.10,-3.2),(-4.7,-.10,1.5),(4.7,-.10,1.5),(4.7,-.10,-3.2))
for s in (-1,1): b.quad(*[(s*4.75,-1.0,-3.3),(s*4.75,-.1,-3.3),(s*4.75,-.1,.0),(s*4.75,-1.0,.0)][::(1 if s>0 else -1)])
print('front %.0fs'%(time.time()-t0))
def outward(b):
    base=0; n=0
    for i in range(len(b.V)):
        V,t=b.V[i],b.T[i]-base; base+=len(V)
        if len(t)<8: continue
        a=V-V.mean(0)
        if np.einsum('ij,ij->i',a[t[:,0]],np.cross(a[t[:,1]],a[t[:,2]])).sum()<0: b.T[i]=b.T[i][:,[0,2,1]]; n+=1
    return n
print('turned round',outward(b))
# ---------------- two door leaves of old oak with iron, each around its hinge
def curve(x): return P0.s+math.sqrt(max((P0.r-.02)**2-(abs(x)+P0.c)**2,0))
def leaf(s):
    """s -1 left, 1 right; built closed, in place"""
    d=Build(); n=6; w=2.17/n; z=1.02
    for i in range(n):
        a,c=.012+i*w,.012+(i+1)*w; P,T=stone(w-.010,1.0,.13,back=True,bev=.012,cell=.36,chips=0,rough=.004); u=P[:,1]+.5; x=(a+c)/2+P[:,0]; top=np.array([curve(q) for q in x])-.03; yy=np.linspace(0,1,2); d.add(np.stack([s*x,.03+u*(top-.03),P[:,2]+z+U(-.006,.006)],1),T if s>0 else T[:,[0,2,1]],'Prop/Wood')
    if s<0: P,T=stone(.085,curve(0)-.10,.05,back=True,bev=.012,cell=.5,chips=0,rough=.003); d.add(P+np.array([.01,(curve(0)-.10)/2+.04,z-.082]),T,'Prop/Wood')
    for k,(y,L) in enumerate(((.62,2.02),(2.35,2.02),(4.15,1.72),(5.55,.95))):          # straps that end in a curl
        P,T=stone(L,.15,.035,back=True,bev=.010,cell=.2,chips=0,rough=.003); P[:,1]*=1-.35*np.clip((L/2-P[:,0])/L,0,1); d.add(np.stack([s*(2.19-L/2+P[:,0]),y+P[:,1],P[:,2]+z-.082],1),T if s>0 else T[:,[0,2,1]],'Prop/Iron')
        for q in np.arange(.16,L,.36):
            x=2.19-q; m=[(.034,0),(.032,.012),(.02,.024),(.0,.028)]; an=np.arange(8)*math.pi/4; V=np.concatenate([np.stack([s*x+r*np.cos(an),y+r*np.sin(an),np.full(8,z-.10-o)],1) for r,o in m]); T=np.array([t for i in range(3) for j in range(8) for t in ([i*8+j,i*8+8+(j+1)%8,i*8+8+j],[i*8+j,i*8+(j+1)%8,i*8+8+(j+1)%8])]); d.add(V,T,'Prop/Iron')
        e=2.19-L; c=[((s*(e-.10*math.sin(t)*.9),y+.10-.10*math.cos(t),z-.082),(0,0,-1),(s*math.cos(t),math.sin(t),0)) for t in np.linspace(0,4.4,14)]
    # half of the round seal
    an=np.linspace(-90,90,17); rr=(.0,.18,.20,.26,.28,.52,.55,.62,.64); zz=(.05,.05,.02,.02,.055,.055,.085,.085,.0); V=[]; T=[]
    for r,o in zip(rr,zz): V+=[(s*(r*math.cos(math.radians(a))+.012),2.35+r*math.sin(math.radians(a))+1.05,z-.066-o) for a in an]
    for i in range(len(rr)-1):
        for j in range(16): a=i*17+j; T+=[[a,a+17,a+18],[a,a+18,a+1]]
    T=np.array(T); V=np.array(V); f=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]])[:,2].sum(); d.add(V,T if f<0 else T[:,[0,2,1]],'Prop/Brass')
    for i in range(3): a=math.radians(-60+i*60); P,T=stone(.22,.055,.05,back=True,bev=.02,cell=.1,chips=0,rough=0); P=P@rotm(0,0,-60+i*60).T; d.add(np.stack([s*(P[:,0]+.40*math.cos(a)+.012),P[:,1]+3.40+.40*math.sin(a),P[:,2]+z-.13],1),T,'Prop/Brass')
    outward(d); d.move(0,None,(-s*2.19,0,-z)); return d
L,R_=leaf(-1),leaf(1)
# ---------------- a standing tablet with a smooth face for words
t=Build(); w,h=1.95,1.12
P,T=stone(w+.36,.36,.72,back=True,bev=.045,cell=.22,chips=3,chip=.08); t.add(P+np.array([0,.02,0]),T,'Stone/Block'); P,T=stone(w+.18,.16,.54,back=True,bev=.035,cell=.22,chips=2,chip=.05); t.add(P+np.array([0,.28,0]),T,'Stone/Block')
P,T=stone(w,h,.30,back=True,bev=.028,cell=.18,chips=2.5,chip=.06); t.add(P+np.array([0,.36+h/2,0]),T,'Stone/Block'); P,T=stone(w+.10,.10,.40,back=True,bev=.03,cell=.22,chips=1.5,chip=.05); t.add(P+np.array([0,.36+h+.05,0]),T,'Stone/Block'); P,T=stone(w+.26,.15,.54,back=True,bev=.05,cell=.22,chips=3,chip=.07); t.add(P+np.array([0,.36+h+.17,0]),T,'Stone/Block')
P,T=stone(w-.30,h-.26,.03,back=True,bev=.012,cell=.25,chips=0,rough=0); t.add(P+np.array([0,.36+h/2,-.155]),T,'Stone/Slab')
e=[(.0,.050),(-.024,.044),(-.034,.022),(-.024,.0),(.0,-.005)]; X,Y0,Y1=(w-.30)/2,.36+.13,.36+h-.13
for a,c,o in (((-X,Y0),(X,Y0),(0,-1)),((X,Y0),(X,Y1),(1,0)),((X,Y1),(-X,Y1),(0,1)),((-X,Y1),(-X,Y0),(-1,0))): sweep(t,e,[((a[0],a[1],-.15),(0,0,1),(o[0],o[1],0)),((c[0],c[1],-.15),(0,0,1),(o[0],o[1],0))],'Stone/Block',joint=3)
outward(t)
# ---------------- coloured glass behind the stone ribs: one flat piece for every field
G=Build(); JEWEL=dict(a=(.05,.30,.62),b=(.02,.46,.46),c=(.78,.40,.06),d=(.55,.07,.10),e=(.10,.14,.50)); glass=[]
def pane(r0,r1,a0,a1,key,n=5):
    A=np.radians(np.linspace(a0,a1,n+1)); V=[]; T=[]
    for q in A: V+=[(r0*math.cos(q),RY+r0*math.sin(q),.42),(r1*math.cos(q),RY+r1*math.sin(q),.42)]
    for i in range(n): k=i*2; T+=[[k,k+2,k+3],[k,k+3,k+1]]
    V=np.array(V); T=np.array(T); f=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]])[:,2].sum(); G.add(V,T if f<0 else T[:,[0,2,1]],'Fx/Glass',U(0,1)); glass.append((len(V),JEWEL[key]))
pane(.0,.20,0,360,'c',16)
for i in range(6): pane(.215,.45,i*60+1.5,i*60+58.5,'d' if i%2 else 'c')
for i in range(16): pane(.475,.93,i*22.5+.8,i*22.5+21.7,'a' if i%2 else 'e'); pane(.95,1.42,i*22.5+.6,i*22.5+21.9,'b' if (i//2+i)%2 else 'a')
for i in range(24): pane(1.44,1.76,i*15+.5,i*15+14.5,'e' if i%3 else 'c'); pane(1.78,2.10,i*15+.4,i*15+14.6,'a' if i%2 else 'b')
if LOOK:
    f=lambda b,o=(0,0,0): (np.concatenate(b.V)+np.array(o),np.concatenate(b.T)); wood=(.22,.14,.08); peek([f(b),(*f(L,(-2.19,0,1.02)),wood),(*f(R_,(2.19,0,1.02)),wood),f(t,(-3.2,0,-1.6)),f(t,(3.2,0,-1.6))],[((-3,3.0,-27),(0,7.4,0),44),((2.2,1.6,-7.5),(0,3.4,0),62),((-9,5,-12),(-3,8,0),60),((0,1.7,-4.2),(0,2.6,1),62)],'C:/Users/addu3/Desktop/wizworld/_tools/out/fr',samples=10,sun=(48,0,-40)); print('tris',sum(len(q) for q in b.T),'looked %.0fs'%(time.time()-t0)); sys.exit()
b.bake('front',ao=1.4,rays=16,moss=.42,split=7.5,ground=-.64); PP=list(b.pieces); print('front baked %.0fs'%(time.time()-t0))
for q,n in ((L,'leaf_l'),(R_,'leaf_r'),(t,'tablet')): q.bake(n,ao=.5,rays=16,moss=.40 if n=='tablet' else .1); PP+=q.pieces
G.bake('glass',ao=.1,rays=2); g=G.pieces[0]; col=np.concatenate([np.tile([*c,1.],(n,1)) for n,c in glass]).astype(np.float32); col[:,:3]*=np.repeat([.72+.5*float(q) for q in R.random(len(glass))],[n for n,_ in glass])[:,None]; g.C=np.clip(col,0,1); PP.append(g); save('front',PP); print('all %.0fs'%(time.time()-t0))
