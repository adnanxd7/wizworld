"""The bridge at the end of the garden: what still stands, every fallen stone, and the whole of it once mended. Blender, Unity closed.
Built with x along the bridge, y up (0 = the path in the garden) and z across; turned at the end so that it runs along +z."""
import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
from peek import peek
LOOK='look' in sys.argv; t0=time.time(); seed(21)
HW=2.10; MID=12.8; RISE=.90; TH=.52; X0,X1=-.6,26.2
def D(x): u=(np.asarray(x,float)-MID)/MID; return RISE*(1-np.clip(np.abs(u),0,1)**2)
ARC=[Arch(9.8,-5.77,.58,6.5),Arch(9.8,-5.77,.58,19.1)]; S=ARC[0].s
def ext(x):
    """height of the back of the arch ring above x"""
    for a in ARC:
        h=abs(x-a.cx); R=a.r+TH
        if h<R-a.c: return a.s+math.sqrt(max(R*R-(h+a.c)**2,0))
    return -99.
def reach(v,s): return .55+.95*min(max(-v/3.2,0),1)+.30*math.sin(v*2.3+s*1.7)          # how far the broken ends still stand out over the gap
def stays(x,v):
    if x<1.6+reach(v,0) or x>24.0-reach(v,3): return True
    return 11.4-reach(v,1)<x<14.2+reach(v,2) and v<-1.45+.45*math.sin(x*2.1)
F=Build(); C=Build(); count=[0]; kinds={}; Q=[]
def to(keep,kind):
    if keep: return F,'Stone/Wall'
    C.part=count[0]; kinds['b_%d'%count[0]]=kind; count[0]+=1; return C,'Stone/Block'
def brick(b,mat,x0,x1,v0,v1,z0,z1,bend=True,gap=.006,wob=.25,**k):
    k={**dict(bev=.026,cell=.36,chips=1.5,chip=.07),**k}; P,T=stone(max(x1-x0-2*gap,.05),max(v1-v0-2*gap,.05),max(z1-z0-2*gap,.05),back=True,**k); P=P@rotm(U(-wob,wob),U(-wob,wob),U(-wob,wob)).T+np.array([(x0+x1)/2,(v0+v1)/2,(z0+z1)/2])
    if bend: P[:,1]+=D(P[:,0])
    b.add(P,T,mat)
def lay(x0,x1,ln,shift=0):
    """cuts a run into stones"""
    o=[]; x=x0; l=U(*ln)*(.55 if shift else 1)
    while x<x1-.02:
        e=x+l; e=x1 if x1-e<ln[0]*.55 else e; o.append((x,e)); x=e; l=U(*ln)
    return o
# ------------------------------------------------ the two arches
for a in ARC:
    m=12; TT=1-.30/(a.r*a.ang)
    for side in (-1,1):
        for i in range(m):
            q,r=i/m*TT,(i+1)/m*TT; pt=a.at(side,(q+r)/2,TH/2)[0]; j=lambda c: c+U(-.13,.13); cuts=[-HW-.05,j(-.72),j(.72),HW+.05] if i%2 else [-HW-.05,j(-1.25),j(0),j(1.25),HW+.05]; v=pt[1]-float(D(pt[0]))
            for c,d in zip(cuts,cuts[1:]):
                b,mat=to(stays(pt[0]+U(-.30,.30),v),'arch'); arcstone(b,a,side,q,r,TH,c,d,mat,back=True,bev=.026,cell=.34,chips=1.6,chip=.07)
        for i in range(20): A,B=a.at(side,i/20,.06)[0],a.at(side,(i+1)/20,.06)[0]; q=[(A[0],A[1],-HW+.1),(B[0],B[1],-HW+.1),(B[0],B[1],HW-.1),(A[0],A[1],HW-.1)]; Q.append((stays((A[0]+B[0])/2,(A[1]+B[1])/2-float(D(A[0]))),q if side<0 else q[::-1]))
    for c,d in ((-HW-.12,-.70),(-.70,.72),(.72,HW+.12)): b,mat=to(False,'key'); keystone(b,a,TT,TH,c,d-c,mat,dict(chips=1.2,chip=.06),up=.0)
print('arches',count[0])
# ------------------------------------------------ side walls between arch and deck, and their rough core
rows=[]; v=-.36
while v>-9.5: h=(.47 if v>-6.6 else .60)*U(.93,1.07); rows.append((v-h,v)); v-=h
xs=np.arange(X0,X1+.001,.02)
for n,(v0,v1) in enumerate(rows):
    ok=[]
    for x in xs:
        top=v1+float(D(x)); e=ext(x); g=top>=e+.07 if top>S else not any(abs(x-a.cx)<a.w/2 for a in ARC); ok.append(g)
    runs=[]; i=0
    while i<len(xs):
        if ok[i]:
            j=i
            while j+1<len(xs) and ok[j+1]: j+=1
            if xs[j]-xs[i]>.10: runs.append((float(xs[i]),float(xs[j])))
            i=j+1
        else: i+=1
    for r0,r1 in runs:
        for zz in (-1,1):
            for x0,x1 in lay(r0,r1,(.95,1.45),n%2):
                xc,vc=(x0+x1)/2,(v0+v1)/2
                if vc<-6.9 and 11<xc<14.6: continue
                b,mat=to(stays(xc+U(-.12,.12),vc),'side'); z=(-HW,-HW+.5) if zz<0 else (HW-.5,HW); brick(b,mat,x0,x1,v0,v1,z[0]+U(-.01,.01),z[1]+U(-.01,.01)); zq=zz*(HW-.05); y=lambda x,q: q+float(D(x)); p=[(x0,y(x0,v0),zq),(x0,y(x0,v1),zq),(x1,y(x1,v1),zq),(x1,y(x1,v0),zq)]; Q.append((b is F,p if zz<0 else p[::-1]))
        # rough stones inside, where the break shows them
        for x0,x1 in lay(r0,r1,(.6,1.0),n%2):
            xc,vc=(x0+x1)/2,(v0+v1)/2
            if not stays(xc,vc) or vc<-6.2: continue
            if stays(xc-1.1,vc) and stays(xc+1.1,vc) and stays(xc,vc+.95): continue
            for z0,z1 in ((-HW+.5,-.55),(-.55,.5),(.5,HW-.5)): brick(F,'Stone/Block',x0,x1,v0+U(-.06,.02),v1+U(-.12,.0),z0,z1,chips=5,chip=.14,wob=2.5,bev=.04)
print('sides',count[0])
# ------------------------------------------------ ends of the pier and of the banks below the arches
for n,(v0,v1) in enumerate(rows):
    for x0,x1 in ((1.1,1.6),(11.4,11.9),(13.7,14.2),(24.0,24.5)):
        top=S-float(D((x0+x1)/2))+.01
        if v0>top-.14: continue
        for c,d in lay(-HW,HW,(.85,1.4),n%2): brick(F,'Stone/Wall',x0,x1,v0,min(v1,top),c,d)
# the pier goes on down into the mist
y=rows[-1][0]+float(D(MID)); n=0
while y>-21:
    h=U(.62,.78); n+=1
    for x0,x1 in ((11.4,11.95),(13.65,14.2)):
        for c,d in lay(-HW,HW,(1.0,1.5),n%2): brick(F,'Stone/Wall',x0,x1,y-h,y,c,d,bend=False,cell=.6)
    y-=h
# pointed breakwaters on both sides, with a sloping top
def nose(y0,y1,k):
    """one course of the pointed end: k shrinks it"""
    for zz in (-1,1):
        L=1.75*k; hb=1.42*k; ln=math.hypot(L,hb); an=math.degrees(math.atan2(L,hb))
        for s in (-1,1):
            cut=[0,ln*(.42 if n%2 else .58),ln+(.16 if (n+s)%2 else -.10)] if ln>.9 else [0,ln]
            for p,q in zip(cut,cut[1:]):
                P,T=stone(q-p-.012,y1-y0-.012,.5,back=True,bev=.028,cell=.6,chips=1.4,chip=.08); P[:,0]+=(p+q)/2; P[:,2]+=.25; P=P@rotm(0,0,0).T
                X=np.stack([MID+s*(hb-P[:,0]*math.cos(math.radians(an))-P[:,2]*math.sin(math.radians(an))),P[:,1]+(y0+y1)/2,zz*(HW-.03+P[:,0]*math.sin(math.radians(an))-P[:,2]*math.cos(math.radians(an)))],1); F.add(X,T if s*zz<0 else T[:,[0,2,1]],'Stone/Wall')
y=-4.9
for k in (.86,.66,.46,.26): nose(y,y+.42,k); y+=.42; n+=1
y=-4.9
while y>-21: h=U(.56,.74); nose(y-h,y,1.0); y-=h; n+=1
print('pier %.0fs'%(time.time()-t0))
# ------------------------------------------------ the way across: slabs, edge stones, low walls with coping
x=X0
while x<X1-.05:
    d=U(.92,1.18); d=X1-x if X1-x-d<.5 else d; j=U(-.55,.55)
    for c,e in ((-1.57,j),(j,1.57)): b,mat=to(stays(x+d/2+U(-.2,.2),-.1),'deck'); brick(b,'Stone/Slab',x,x+d,-.22,U(-.012,.008),c,e,cell=.45,chips=1.2,wob=.35)
    p=[(x,-.05+float(D(x)),-1.6),(x,-.05+float(D(x)),1.6),(x+d,-.05+float(D(x+d)),1.6),(x+d,-.05+float(D(x+d)),-1.6)]; Q.append((stays(x+d/2,-.1),p)); x+=d
for zz in (-1,1):
    z=lambda a,c: (a,c) if zz>0 else (-c,-a)
    for x0,x1 in lay(X0,X1,(1.05,1.45)): b,mat=to(stays((x0+x1)/2+.15,-.2),'edge'); q=z(1.57,HW+.14); brick(b,mat,x0,x1,-.36,.0,*q,bev=.04)
    for x0,x1 in lay(.12,25.48,(1.30,1.75)): c=(x0+x1)/2; b,mat=to(c<1.5 or c>24.2,'wall'); q=z(HW-.42,HW-.04); brick(b,mat,x0,x1,.0,.60,*q)
    for x0,x1 in lay(.12,25.48,(1.35,1.80),1): c=(x0+x1)/2; b,mat=to(c<.8 or c>24.8,'cope'); q=z(HW-.47,HW+.02); brick(b,mat,x0,x1,.60,.80,*q,bev=.065)
    # a square post at each end; one has lost its top
    for xp,h in ((-.26,1.75),(25.86,1.75 if zz>0 else 1.15)):
        zc=zz*(HW-.23); y=-.05
        while y<h-.05: e=min(U(.50,.66),h-y) if h-y>.8 else h-y; brick(F,'Stone/Wall',xp-.33,xp+.33,y,y+e,zc-.33,zc+.33,bend=False,chips=2.5); y+=e
        if h>1.5: brick(F,'Stone/Wall',xp-.42,xp+.42,h,h+.16,zc-.42,zc+.42,bend=False,bev=.04); turn(F,[(.36,h+.15),(.35,h+.20),(.30,h+.26),(.12,h+.52),(.05,h+.58),(.0,h+.585)],(xp,0,zc),'Stone/Wall',24,sq=1)
print('all stones, moving',count[0],{k:list(kinds.values()).count(k) for k in set(kinds.values())})
def outward(b):
    """every stone must face outwards"""
    base=0; n=0
    for i in range(len(b.V)):
        V,t=b.V[i],b.T[i]-base; base+=len(V)
        if len(t)<8: continue
        a=V-V.mean(0)
        if np.einsum('ij,ij->i',a[t[:,0]],np.cross(a[t[:,1]],a[t[:,2]])).sum()<0: b.T[i]=b.T[i][:,[0,2,1]]; n+=1
    return n
print('turned round',outward(F),outward(C)); TURN=rotm(0,-90,0)
FV,FT=np.concatenate(F.V),np.concatenate(F.T)
if LOOK:
    cv,ct=np.concatenate(C.V),np.concatenate(C.T); g=(.42,.50,.62); cams=[((MID-2,3.5,-24),(MID,-4,0),42),((-6,3.4,1.2),(12,0,0),55),((MID+9,-3,-9),(MID-3,-3,0),62)]; peek([(FV,FT)],cams,'C:/Users/addu3/Desktop/wizworld/_tools/out/br_a',samples=8); peek([(FV,FT),(cv,ct,g)],cams,'C:/Users/addu3/Desktop/wizworld/_tools/out/br_b',samples=8); print('looked %.0fs'%(time.time()-t0)); sys.exit()
for on,q in Q:
    if on: F.quad(*q)
F.move(0,TURN); C.move(0,TURN); F.bake('fix',ao=1.3,rays=14,moss=.46,split=9.5); print('fixed %.0fs'%(time.time()-t0)); C.bake('b',ao=.9,rays=14,moss=.42,centre=True,extra=[(FV@TURN.T,FT)]); print('moving %.0fs'%(time.time()-t0)); json.dump(kinds,open(ART+'bridge_kinds.json','w')); save('bridge_move',C.pieces,C.centres)
# ------------------------------------------------ the whole bridge as a few larger pieces, shown once every stone has landed
G=Build(); G.n=0
for on,q in Q:
    if not on: G.quad(*q)
G.move(0,TURN); G.bake('mortar',ao=.5,rays=4,moss=.3); P=list(F.pieces); P+=[amesh.Piece('done_mortar',G.pieces[0].V,G.pieces[0].tris,N=G.pieces[0].N,C=G.pieces[0].C,uv=G.pieces[0].uv,rest=G.pieces[0].rest)]; groups={}
for p in C.pieces: groups.setdefault(int(np.asarray(p.rest)[:,2].mean()//6.5),[]).append(p)
for k,g in sorted(groups.items()):
    o=0; tr={}
    for p in g:
        for m,t in p.tris.items(): tr.setdefault(m,[]).append(np.asarray(t)+o)
        o+=len(p.V)
    c=lambda f: np.concatenate([np.asarray(getattr(p,f)) for p in g]); P.append(amesh.Piece('done_%d'%k,c('rest'),{m:np.concatenate(t) for m,t in tr.items()},N=c('N'),C=c('C'),uv=c('uv'),rest=c('rest')))
# what you walk on
X=np.linspace(X0-.4,X1+.4,41); V=[]; T=[]
for i,x in enumerate(X): V+=[(-1.70,float(D(x))+.004,x),(1.70,float(D(x))+.004,x)]
for i in range(len(X)-1): a=i*2; T+=[[a,a+2,a+3],[a,a+3,a+1]]
P.append(amesh.Piece('walk',np.array(V),{'Stone/Floor':np.array(T)},N=np.tile([0,1,0],(len(V),1)).astype(np.float32),C=np.full((len(V),4),.5,np.float32),uv=np.zeros((len(V),2)),rest=np.array(V)))
save('bridge',P); print('bridge done %.0fs'%(time.time()-t0))
