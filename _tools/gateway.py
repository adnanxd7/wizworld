import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
t0=time.time(); seed(4)
A0=Arch(5.4,4.2,.85); A1=Arch(2.7,2.6,1.0)
# ---------------- the standing front
b=Build(); W,H=18.0,13.2; g=A0.grow(1.25); g.cx=W/2
bl=fit(courses(W,H,(.38,.60),(.6,1.35)),[g],tuck=.10); keep=[]
for x0,x1,y0,y1 in bl:                      # the top has crumbled
    lim=11.2+1.4*math.sin((x0+x1)*.55+1)+.8*math.sin((x0+x1)*1.7)
    if y1<lim or U(0,1)<.15*(y1<lim+.5): keep.append((x0,x1,y0,y1))
wall(b,keep,0,.62,ox=-W/2,chips=1.4,back=True)
# three stepped arches, each a little further in, with rounded mouldings and slim columns
for i,(gr,z) in enumerate(((.84,-.10),(.42,.32),(.0,.74))):
    a=A0.grow(gr); ring(b,a,.44,z,.62,.44,legs=True,chips=1.0); 
    for side in archpath(a,z-.02,legs=True): sweep(b,ROLL,side,joint=.7)
    for s in (-1,1): column(b,s*(a.w/2+.10),z-.19,a.s+.05,.105,rings=0)
a=A0.grow(1.30); HOOD=[(.0,-.02),(.0,-.16),(.06,-.24),(.16,-.24),(.20,-.18),(.22,-.02)]
for side in archpath(a,0,legs=False): sweep(b,HOOD,side,joint=.55)
# buttresses with sloping weather-stones
for s in (-1,1):
    x=s*6.05
    for (y0,y1,p,w) in ((0,3.6,1.15,1.5),(3.6,7.4,.85,1.3),(7.4,10.2,.55,1.1)):
        k=b.mark(); wall(b,courses(w,y1-y0,(.40,.60),(.5,1.0)),0,.4,mortar=True); b.move(k,None,(x-w/2,y0,-p)); 
        for f in (-1,1): k=b.mark(); wall(b,courses(p,y1-y0,(.40,.60),(.5,1.0)),0,.35,mortar=True); b.move(k,rotm(0,90*f,0),(x+f*w/2,y0,-p if f<0 else 0)) if f<0 else b.move(k,rotm(0,-90,0),(x+w/2,y0,-p))
        P,T=stone(w+.16,.20,p*.55+.2,bev=.03,chips=2,chip=.09); P=P@rotm(-38,0,0).T+np.array([x,y1+.04,-p+.16]); b.add(P,T)
# ledges
for y,out in ((.0,.18),(9.72,.16),(10.62,.12)):
    x=-8.9
    while x<8.8:
        l=U(.9,1.6); 
        if not (y==0 and abs(x+l/2)<3.9) and not (y>10 and U(0,1)<.2): b.block(x,min(x+l,8.95),y,y+(.42 if y==0 else .24),-out,.3,back=True,bev=.035,chips=2,chip=.09)
        x+=l
# writing band and the round seal are separate so they can carry carvings
P,T=stone(7.4,.66,.24,bev=.03,cell=.5,chips=0,rough=0); P+=np.array([0,10.23,-.10]); b.add(P,T,'Stone/Slab')
b.bake('gateway',ao=1.3,rays=20,moss=.40,split=7,ground=0); save('gateway',b.pieces); print('%.0fs'%(time.time()-t0))
# ---------------- the fallen part, every stone separate
c=Build(); g1=A1.grow(.40); g1.cx=A0.w/2; w0=Arch(5.4,4.2,.85,2.7); n=0; Z=1.12
for q in fit(courses(5.4,A0.top-.05,(.44,.62),(.62,1.15)),[g1],within=w0,tuck=-.03):
    if q[1]-q[0]<.2: continue
    c.part=n; n+=1; c.block(q[0]-2.7,q[1]-2.7,q[2],q[3],Z,Z+.50,'Stone/Block',back=True,gap=.004,out=.004,wob=.15,bev=.022,chips=1.6,chip=.06)
m=n
def num(i): return m+i
ring(c,A1,.40,Z-.07,.62,.44,'Stone/Block',legs=True,part=num,chips=1.2)
c.bake('gate',ao=.8,rays=16,moss=.35,centre=True); save('gateway_move',c.pieces,c.centres); print('%.0fs'%(time.time()-t0))
