"""Stonework that joins the parts: the wall above the passage behind the gateway, the doorway at the top of the stairs, a threshold, and low broken walls in the garden. Blender, Unity closed."""
import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
t0=time.time(); seed(77); ART2=ART
def sw(b,a,z,prof=ROLL,joint=.6,legs=True):
    for s in archpath(a,z,legs=legs): sweep(b,prof,s,joint=joint)
# ---- 1. behind the gateway: wall round the mouth of the corridor
A=Arch(5.0,3.2,.8); b=Build(); W=8.4; k=Arch(5.0,3.2,.8,W/2)
wall(b,thin(fit(courses(W,9.6,(.38,.56),(.55,1.2)),[k.grow(.30)],tuck=.06),.012),28.70,.3,ox=-W/2,chips=1.1); ring(b,A,.36,28.60,.42,.42,legs=True,chips=1); sw(b,A,28.58)
# ---- 2. the threshold of the barred store room
zc=28.95+4.1*2+2.05; slabs(b,.85,2.1,2.55,zc-1.05,0,chips=1.2); b.quad((2.5,-.12,zc-1.2),(2.5,-.12,zc+1.2),(6.9,-.12,zc+1.2),(6.9,-.12,zc-1.2))
b.bake('extra',ao=1.2,rays=14,moss=.32,split=8); P=list(b.pieces); print('inside %.0fs'%(time.time()-t0))
# ---- 3. the doorway where the stairs come out, seen from the garden; built facing -z, then turned to look at the garden
H=3.3; Z3=45.65+18+.62+3.4+20*.42+4.6; D=Arch(4.2,2.9,.85); b=Build(); W=11.4; c=W/2; g=D.grow(.80); g.cx=c; keep=[]
lim=lambda x: 7.9+.55*math.sin(x*1.3+.6)+.35*math.sin(x*3.1)-.62*max(0,abs(x)-1.9)
for x0,x1,y0,y1 in fit(courses(W,9.4,(.38,.58),(.55,1.25)),[g],tuck=.10):
    x=(x0+x1)/2-c
    if y1<lim(x) or (y0<lim(x)-.1 and U(0,1)<.45): keep.append((x0,x1,y0,y1))
wall(b,keep,0,.75,ox=-c,chips=1.8,back=True)
for gr,z in ((.40,-.06),(.0,.32)):
    a=D.grow(gr); ring(b,a,.42,z,.62,.44,legs=True,chips=1.5); sw(b,a,z-.02,joint=.7)
    for s in (-1,1): column(b,s*(a.w/2+.10),z-.17,a.s+.05,.10,rings=0)
o=D.grow(.84); HOOD=[(.0,-.02),(.0,-.14),(.06,-.21),(.15,-.21),(.19,-.15),(.21,-.02)]
for s in archpath(o,0,legs=False): sweep(b,HOOD,s,joint=.55)
for s in (-1,1):          # a stepped buttress each side
    x=s*4.15
    for (y0,y1,p,w) in ((0,2.3,.95,1.2),(2.3,4.6,.62,1.0)):
        m=b.mark(); wall(b,courses(w,y1-y0,(.38,.56),(.5,.9)),0,.4); b.move(m,None,(x-w/2,y0,-p))
        m=b.mark(); wall(b,courses(p,y1-y0,(.38,.56),(.5,.9)),0,.35); b.move(m,rotm(0,-90,0),(x+w/2,y0,-p)); m=b.mark(); wall(b,courses(p,y1-y0,(.38,.56),(.5,.9)),0,.35); b.move(m,rotm(0,90,0),(x-w/2,y0,0))
        q,T=stone(w+.14,.18,p*.6+.2,bev=.03,chips=2,chip=.09); b.add(q@rotm(-36,0,0).T+np.array([x,y1+.04,-p+.17]),T)
P_,T=stone(2.6,.52,.24,bev=.03,cell=.4,chips=0,rough=0); uv=np.stack([P_[:,0]/2.6+.5,P_[:,1]/.52+.5],1); 
for x in np.arange(-1.9,1.9,.62): b.block(x,x+.62,-.02,.0+.02,-.35,.75,'Stone/Floor',back=True) if False else None
b.move(0,rotm(0,180,0),(0,H-.05,Z3-.10)); b.bake('door',ao=1.4,rays=16,moss=.46,split=8,ground=H); P+=b.pieces; print('doorway %.0fs'%(time.time()-t0))
save('pass_extra',P)
# ---- 4. pieces of low broken wall for the garden, each around its own foot
P=[]
for n,(L,h,s) in enumerate(((3.4,1.25,1),(2.4,.85,2),(4.2,1.7,3))):
    b=Build(); q=[]; f=lambda x: h*(.55+.45*math.sin(x*1.7+s*2)*math.cos(x*.6+s))*(1-.55*(x/L))+.18
    for x0,x1,y0,y1 in courses(L,h+.4,(.26,.40),(.40,.85)):
        if y1<f((x0+x1)/2)+.12 or y0<.05: q.append((x0,x1,y0,y1))
    for x0,x1,y0,y1 in q: b.block(x0-L/2,x1-L/2,y0-.06,y1-.06,-.30,.02,back=True,chips=2.4,chip=.09,bev=.03,wob=1.0,out=.02,cell=.22)
    for x0,x1,y0,y1 in fit([(a+.17,c+.17,d,e) for a,c,d,e in q]): b.block(x0-L/2,min(x1,L)-L/2,y0-.06,y1-.06,.02,.32,back=True,chips=2.4,chip=.09,bev=.03,wob=1.0,out=.02,cell=.22)
    b.bake('ruin%d'%n,ao=.8,rays=16,moss=.62,ground=0); P+=b.pieces
# loose blocks
for n in range(5):
    b=Build(); q,T=stone(U(.45,.9),U(.28,.42),U(.30,.5),bev=.035,cell=.14,chips=5,chip=.11,rough=.012); b.add(q,T,'Stone/Block'); b.bake('block%d'%n,ao=.2,rays=8,moss=.6); P+=b.pieces
save('garden_ruins',P); print('all %.0fs'%(time.time()-t0))
