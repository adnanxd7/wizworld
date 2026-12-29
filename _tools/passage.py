import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
t0=time.time(); seed(21); part=sys.argv[sys.argv.index('--')+1] if '--' in sys.argv else 'all'
A=Arch(5.0,3.2,.8); Z0=28.75; BAY=4.1; ZR=[Z0+.2+BAY*i for i in range(5)]
def corridor():
    b=Build(); L=ZR[4]-Z0+.1
    # side walls: each bay is its own panel of masonry with an opening for whatever it holds
    def bay(side,i,arch=None,rect=None):
        k=b.mark(); bl=courses(BAY,3.2,(.36,.50),(.5,1.1))
        if arch: bl=fit(bl,[arch],tuck=.02)
        if rect: x0,x1,y0,y1=rect; bl=[r for r in sum([cut(q,rect) for q in bl],[])]
        wall(b,thin(bl,.012),0,.4,chips=1.1); 
        if side<0: onleft(b,k,-2.5,ZR[i])
        else: onright(b,k,2.5,ZR[i+1])
    def cut(q,r):
        x0,x1,y0,y1=q; a0,a1,c0,c1=r
        if x1<=a0 or x0>=a1 or y1<=c0+.03 or y0>=c1-.03: return [q]
        o=[]; 
        if x0<a0-.1: o.append((x0,a0,y0,y1))
        if x1>a1+.1: o.append((a1,x1,y0,y1))
        ym0,ym1=max(y0,c0),min(y1,c1); s0,s1=max(x0,a0),min(x1,a1)
        if y0<c0-.05: o.append((s0,s1,y0,c0))
        if y1>c1+.05: o.append((s0,s1,c1,y1))
        return o
    R=(.55,3.55,.75,2.65); m=lambda n:'Carve/'+n
    def pic(side,i,name):
        bay(side,i,rect=R); k=b.mark(); panel(b,R[0]+.10,R[1]-.10,R[2]+.10,R[3]-.10,.05,m(name)); (onleft(b,k,-2.5,ZR[i]) if side<0 else onright(b,k,2.5,ZR[i+1]))
    pic(-1,0,'wall_1'); pic(1,1,'mural_builders'); pic(-1,1,'mural_guardian'); pic(1,3,'mural_winged'); pic(-1,3,'wall_2')
    # an alcove with a statue, a barred store room, and a plain bay
    N=Arch(1.7,1.75,.85,BAY/2); bay(-1,2,arch=N.grow(.26)); k=b.mark(); ring(b,N,.26,-.03,.8,.34,legs=True,chips=1); wall(b,fit(courses(BAY,3,(.34,.46),(.45,.8)),within=N,tuck=.1),.78,.3); [b.quad((BAY/2-.9,0,.0),(BAY/2-.9,0,.9),(BAY/2+.9,0,.9),(BAY/2+.9,0,0),'Stone/Mortar')]; onleft(b,k,-2.5,ZR[2])
    G=Arch(1.9,1.9,.85,BAY/2); bay(1,2,arch=G.grow(.30)); k=b.mark(); ring(b,G,.30,-.05,1.0,.36,legs=True,chips=1); sweepa(b,G,-.05); onright(b,k,2.5,ZR[3])
    k=b.mark(); wall(b,courses(3.0,3.0),0,.3); onright(b,k,6.4,ZR[2]+3.55); k=b.mark(); wall(b,courses(3.4,3.0),0,.3); b.move(k,None,(3.4,0,ZR[2]+3.55)); k=b.mark(); wall(b,courses(3.4,3.0),0,.3); onback(b,k,6.6,ZR[2]+.55); slabs(b,3.4,3.2,3.3,ZR[2]+.4,.0); slabs(b,3.4,3.2,3.3,ZR[2]+.4,3.2)
    bay(1,0)
    # vault, ribs, wall shafts, string course
    for i in range(4): vault(b,A,ZR[i],ZR[i+1])
    ridge(b,A,ZR[0],ZR[4])
    for i,z in enumerate(ZR):
        rib(b,A,z)
        for s in (-1,1): column(b,s*2.46,z,3.02,.15,rings=0); column(b,s*2.44,z-.20,3.02,.085,rings=0); column(b,s*2.44,z+.20,3.02,.085,rings=0)
    k=b.mark(); string(b,0,L,3.14,0); onleft(b,k,-2.5,Z0); k=b.mark(); string(b,0,L,3.14,0); onright(b,k,2.5,Z0+L)
    k=b.mark(); string(b,0,L,.16,0,prof=[(0,-.2),(-.10,-.2),(-.10,.02),(-.05,.07),(0,.09)]); onleft(b,k,-2.5,Z0); k=b.mark(); string(b,0,L,.16,0,prof=[(0,-.2),(-.10,-.2),(-.10,.02),(-.05,.07),(0,.09)]); onright(b,k,2.5,Z0+L)
    slabs(b,5.3,L+1.2,-2.65,Z0-1.0,0,gone=.015); b.quad((-2.8,-.10,Z0-1.0),(-2.8,-.10,Z0+L+.3),(2.8,-.10,Z0+L+.3),(2.8,-.10,Z0-1.0),'Stone/Mortar')
    return b
def sweepa(b,a,z,prof=ROLL,joint=.6):
    for s in archpath(a,z): sweep(b,prof,s,joint=joint)
# ----------------------------------------------------------------- the pillared hall
HZ=45.65; HB=4.5; HL=HB*4; HE=HZ+HL; CX=3.45; WX=6.9; NV=Arch(6.2,7.6,.85); ARC=lambda i: Arch(3.72,4.2,.85,HB*(i+.5)); MAIN=Arch(3.2,2.7,.9); SIDE=Arch(2.0,2.1,.85)
def hall():
    b=Build(); hole=lambda x,z: (x+.9)**2/1.6**2+(z-(HZ+HB*2.2))**2/2.3**2<1+.25*math.sin(z*5+x*3)
    top=8.05
    # arcades: seen from the middle and from the aisles
    for s in (-1,1):
        bl=courses(HL,top,(.38,.52),(.6,1.2)); ar=[ARC(i).grow(.34) for i in range(4)]; bl=[q for q in fit(bl,ar,tuck=.06) if q[3]>4.0]
        for side in (0,1):
            k=b.mark(); wall(b,thin(bl if side==0 else [(HL-x1,HL-x0,y0,y1) for x0,x1,y0,y1 in fit(courses(HL,7.4,(.38,.52),(.6,1.2)),ar,tuck=.06) if y1>4.0],.012),0,.3,chips=.9)
            inn=(side==0)==(s>0)
            if inn: onright(b,k,s*CX-(.35 if s>0 else -.35),HE)
            else: onleft(b,k,s*CX+(.35 if s>0 else -.35),HZ)
        for i in range(4):
            k=b.mark(); a=Arch(3.72,4.2,.85); ring(b,a,.34,0,.72,.42,chips=.9); sweepa2(b,a,.02); sweepa2(b,a,.42); b.move(k,rotm(0,90,0),(s*CX-.36,0,HZ+HB*(i+.5)))
        for i in range(5):
            z=HZ+HB*i; column(b,s*CX,z,4.22,.32,shafts=0)
            for q in range(4): an=math.pi/4+q*math.pi/2; column(b,s*CX+math.cos(an)*.36,z+math.sin(an)*.36,4.16,.10)
            x=s*(CX-.36); turn(b,[(.0,4.05),(.10,4.1),(.17,4.22),(.20,4.32),(.13,4.36),(.12,4.40),(.12,7.2),(.15,7.24),(.17,7.32),(.24,7.46),(.26,7.52),(.26,7.6),(.0,7.6)],(x,0,z),'Stone/Wall',16)
        k=b.mark(); string(b,0,HL,7.55,0); (onright(b,k,3.1,HE) if s>0 else onleft(b,k,-3.1,HZ))
        # outer walls
        ow=courses(HL,7.3,(.38,.52),(.6,1.2)); op=[]
        if s>0: op=[Arch(2.0,2.1,.85,HL-HB*2.5).grow(.34)]                       # the locked side room
        al=[HL-HB*(i+.5) if s>0 else HB*(i+.5) for i in ((0,3) if s>0 else (0,1,2,3))]; nic=[Arch(1.9,2.0,.85,c) for c in al]; op+= [n.grow(.28) for n in nic]
        k=b.mark(); wall(b,thin(fit(ow,op,tuck=.05),.015),0,.3,chips=1.0)
        for j,n in enumerate(nic):
            ring(b,n,.28,-.04,.85,.36,legs=True,chips=1); sweepa(b,n,-.04); wall(b,fit(courses(HL,4.2,(.34,.46),(.45,.8)),within=n,tuck=.1),.8,.3); b.quad((n.cx-1,.0,0),(n.cx-1,.0,.9),(n.cx+1,.0,.9),(n.cx+1,.0,0),'Stone/Mortar')
        if s>0: ring(b,Arch(2.0,2.1,.85,HL-HB*2.5),.34,-.06,.62,.38,legs=True,chips=1); sweepa(b,Arch(2.0,2.1,.85,HL-HB*2.5),-.06)
        string(b,0,HL,.16,0,prof=[(0,-.2),(-.10,-.2),(-.10,.02),(-.05,.07),(0,.09)]); (onright(b,k,WX,HE) if s>0 else onleft(b,k,-WX,HZ))
        # aisle ceiling and the small arches across it
        slabs(b,3.4,HL,(3.6 if s>0 else -7.0),HZ,7.3+.16,cell=.4,chips=.5)
        for i in range(0,5):
            a=Arch(2.75,4.3,.78); z=HZ+HB*i; c=s*5.32
            for f in (0,1):
                if (i==0 and f==0) or (i==4 and f==1): continue
                k=b.mark(); wall(b,[(x0-1.55,x1-1.55,y0,y1) for x0,x1,y0,y1 in fit(courses(3.1,7.3,(.38,.5),(.5,1)),[Arch(2.75+.5,4.3,.78,1.55)],tuck=.0) if y0>4.1],0,.2,chips=.6); b.move(k,None if f==0 else rotm(0,180,0),(c,0,z-.21 if f==0 else z+.21))
            k=b.mark(); ring(b,a,.26,-.24,.48,.4,chips=.6); b.move(k,None,(c,0,z)); column(b,s*(WX-.03),z,4.32,.17)
    # end walls
    def end(z,door,face):
        k=b.mark(); nv=Arch(6.2,7.6,.85,WX); bl=courses(WX*2,12.4,(.38,.54),(.6,1.25)); d=door.grow(.40); d.cx=WX; q=[]
        for r in fit(bl,[d],tuck=.08):
            if r[2]<7.3 or abs((r[0]+r[1])/2-WX)<nv.half((r[2]+r[3])/2)+.3: q.append(r)
        wall(b,thin(q,.01),0,.3,chips=1.0); (b.move(k,None,(-WX,0,z)) if face<0 else onback(b,k,WX,z))
    end(HE,MAIN,-1); ring(b,MAIN,.40,HE-.10,.75,.42,legs=True,chips=1); sweepa(b,MAIN,HE-.10); o=MAIN.grow(.44); 
    for p in archpath(o,HE,legs=False): sweep(b,[(.0,-.02),(.0,-.14),(.06,-.20),(.14,-.20),(.18,-.14),(.20,-.02)],p,joint=.6)
    end(HZ,A,1); ring(b,A,.40,HZ-.45,.55,.42,legs=False,chips=1)
    # high vault with a hole where daylight falls in
    for i in range(4): vault(b,NV,HZ+HB*i,HZ+HB*(i+1),step=.5,ln=(.7,1.4),hole=hole if i in (1,2) else None,cell=.34)
    ridge(b,NV,HZ,HZ+HB*1.62,.16); ridge(b,NV,HZ+HB*2.78,HE,.16)
    for i in range(5): rib(b,NV,HZ+HB*i,.40,.32,boss=i not in (2,))
    slabs(b,WX*2+.4,HL+.8,-WX-.2,HZ-.35,0,gone=.012,size=(.8,1.5)); b.quad((-7.4,-.10,HZ-.4),(-7.4,-.10,HE+.5),(7.4,-.10,HE+.5),(7.4,-.10,HZ-.4),'Stone/Mortar')
    # stepped base for the statue in the middle
    for i,(r,h) in enumerate(((1.75,.20),(1.35,.20),(.95,.45))): turn(b,[(r-.02,i*.2),(r,i*.2+.02),(r,i*.2+h-.03),(r-.03,i*.2+h),(0,i*.2+h)],(0,0,HZ+HB*2),'Stone/Floor',8 if i<2 else 8)
    return b
def sweepa2(b,a,z):
    for s in archpath(a,z,legs=False): sweep(b,ROLL,s,joint=.62)
# ----------------------------------------------------------------- the locked side room
def side():
    b=Build(); zc=HZ+HB*2.5; x0=WX+.45; w=4.8; d=5.2; k=b.mark(); a=Arch(w,2.1,.75)          # built along z, then turned to run along x
    k1=b.mark(); wall(b,thin(courses(d,2.1),.01),0,.3); onleft(b,k1,-w/2,0); k1=b.mark(); wall(b,thin(courses(d,2.1),.01),0,.3); onright(b,k1,w/2,d); vault(b,a,0,d); ridge(b,a,0,d,.10); rib(b,a,.16,boss=False); rib(b,a,d/2); rib(b,a,d-.16,boss=False)
    k1=b.mark(); wall(b,[(q[0]-w/2,q[1]-w/2,q[2],q[3]) for q in fit(courses(w,5.7),within=Arch(w,2.1,.75,w/2),tuck=.15)],0,.3); b.move(k1,None,(0,0,d)); 
    k1=b.mark(); wall(b,[(q[0]-w/2,q[1]-w/2,q[2],q[3]) for q in fit(fit(courses(w,5.7),within=Arch(w,2.1,.75,w/2),tuck=.15),[Arch(2.0,2.1,.85,w/2).grow(.3)],tuck=.05)],0,.3); b.move(k1,rotm(0,180,0),(0,0,0)); ring(b,Arch(2.0,2.1,.85),.3,-.35,.4,.38,legs=True)
    slabs(b,w+.3,d+.9,-w/2-.15,-.75,0); b.quad((-w/2-.2,-.1,-.8),(-w/2-.2,-.1,d+.2),(w/2+.2,-.1,d+.2),(w/2+.2,-.1,-.8)); 
    k1=b.mark(); panel(b,-1.25,1.25,.95,2.35,d-.06,'Carve/riddle_3'); b.move(k,rotm(0,90,0),(x0,0,zc)); return b
# ----------------------------------------------------------------- the stairs up to daylight
SZ=HE+.62; CW=4.2; CB=lambda y: Arch(CW,2.9+y,.85); STEP=.165; NS=20
def stairs():
    b=Build(); z1=SZ+3.4; run=.42; z2=z1+NS*run; z3=z2+4.6; H=NS*STEP; yb=[0,H*.25,H*.5,H*.75,H]
    segs=[(SZ,z1+run*2.5,0),(z1+run*2.5,z1+run*7.5,yb[1]),(z1+run*7.5,z1+run*12.5,yb[2]),(z1+run*12.5,z1+run*17.5,yb[3]),(z1+run*17.5,z3,H)]
    for (a,c,y) in segs:
        for s in (-1,1):
            k=b.mark(); wall(b,[(q[0],q[1],q[2]+y-1.3,q[3]+y-1.3) for q in thin(courses(c-a,4.2),.015)],0,.3); (onright(b,k,CW/2,c) if s>0 else onleft(b,k,-CW/2,a))
        last=c>=z3-.01; vault(b,CB(y),a,c,hole=(lambda x,z: z>z3-2.6+x*.5+.5*math.sin(x*4)) if last else None); rib(b,CB(y),a+.18,boss=False); ridge(b,CB(y),a,c if not last else c-2.9,.10)
        if y<H: ring(b,CB(y+H*.25),.30,c-.02,.3,.42); k=b.mark(); wall(b,[(q[0]-CW/2,q[1]-CW/2,q[2]+y+2.9,q[3]+y+2.9) for q in fit(courses(CW,5),[Arch(CW,0,.85,CW/2)],within=Arch(CW,H*.25,.85,CW/2),tuck=.1)],0,.3); b.move(k,rotm(0,180,0),(0,0,c+.04)); ring(b,CB(y),.30,c-.26,.32,.42)
    for i in range(NS):
        x=-CW/2
        while x<CW/2-.02:
            l=U(.8,1.5); q=min(x+l,CW/2); q=CW/2 if CW/2-q<.35 else q; b.block(x,q,i*STEP-.05,(i+1)*STEP,z1+i*run,z1+(i+1)*run+.06,'Stone/Floor',back=True,gap=.004,bev=.022,out=.008,wob=.25,chips=2.2,chip=.07,cell=.3); x=q
    b.quad((-2.2,-.09,z1-.05),(-2.2,H-.09,z2+.02),(2.2,H-.09,z2+.02),(2.2,-.09,z1-.05))
    slabs(b,CW+.2,z1-SZ+.5,-CW/2-.1,SZ-.45,0); slabs(b,CW+.2,z3-z2+.4,-CW/2-.1,z2-.02,H); b.quad((-2.2,-.1,SZ-.5),(-2.2,-.1,z1+.2),(2.2,-.1,z1+.2),(2.2,-.1,SZ-.5)); b.quad((-2.2,H-.1,z2),(-2.2,H-.1,z3+.3),(2.2,H-.1,z3+.3),(2.2,H-.1,z2)); print('stairs end at z %.2f y %.2f'%(z3,H)); return b
P=[]
for n,f in (('corridor',corridor),('hall',hall),('side',side),('stairs',stairs)):
    if part in ('all',n): b=f(); b.bake(n,ao=1.4,rays=12,moss=.34,split=8,ground=None); save('pass_'+n,b.pieces); print(n,'%.0fs'%(time.time()-t0))
