"""coach.py : our flying carriage as a fat toy: dark red, gold edges, four wheels, cloth fins, blue crystals; drives towards -Y; the two sit side by side"""
from lib import *
def wheel(M,par,loc,r,name):
    g=empty(name,par,loc); sp=empty('spin',g); torus(r,.115,M['dark'],sp,rot=(0,pi/2,0),f=lambda p,a,b:V((p.x,p.y,p.z*1.25))); torus(r+.075,.055,M['gold'],sp,rot=(0,pi/2,0),f=lambda p,a,b:V((p.x,p.y,p.z*1.9)))
    for i in range(8): a=2*pi*i/8; tube([(0,math.cos(a)*.12,math.sin(a)*.12),(0,math.cos(a)*r,math.sin(a)*r)],[.075,.055],M['red'],sp,10)
    blob((.20,.20,.20),M['gold'],sp,n=2.6); return g,sp
def coach():
    M=dict(red=paint('cred',(.33,.022,.020),.38,coat=.5,bump=.12,bscale=6),dark=paint('cdark',(.10,.032,.016),.5,coat=.2,bump=.25,bscale=8),gold=paint('cgold',(.95,.55,.14),.24,metal=1),seat=paint('cseat',(.02,.045,.14),.8,sheen=.5),cloth=paint('ccloth',(.78,.60,.36),.8,sss=.2,bump=.2,bscale=5),cry=glow('ccry',(.10,.55,1),5,(.5,.95,1)),lamp=glow('clamp',(1,.55,.15),14),inside=paint('cin',(.20,.055,.02),.6,bump=.2,bscale=6))
    root=empty('coach'); tub=empty('tub',root); R=dict(root=root,tub=tub,M=M)
    # tub: open at the top, higher at the back
    N=64; prof=[(-1.0,.62),(-.96,.86),(-.70,1.0),(-.30,1.06),(.10,1.08)]; inner=[(.10,.97),(-.30,.95),(-.72,.86)]
    def rg(z,k,i): a=2*pi*i/N; c,s=math.cos(a),math.sin(a); n=4; q=(abs(c)**n+abs(s)**n)**(-1/n); y=s*q*1.28*k; x=c*q*1.52*k; zz=z+(.32*sm(.2,1.2,y)+.10*sm(-.6,-1.3,y))*sm(-.4,.1,z); return V((x,y-.10*sm(-.6,.1,z)*(y<0),zz))
    def rings(P,mat,close=True):
        vs=[rg(z,k,i) for z,k in P for i in range(N)]; fs=[(a*N+i,a*N+(i+1)%N,(a+1)*N+(i+1)%N,(a+1)*N+i) for a in range(len(P)-1) for i in range(N)]
        if close: fs.append(tuple(range(N))[::-1])
        return mesh('tub',vs,fs,mat,tub,sub=1)
    rings(prof,M['red']); o=rings(inner,M['inside'],False); mesh('floor',[rg(-.72,.88,i) for i in range(N)],[tuple(range(N))],M['dark'],tub)
    for z,k,r in((.12,1.035,.075),(-.52,1.06,.05),(-.93,.90,.06)): L=[rg(z,k,i) for i in range(N)]; tube(L+[L[0],L[1]],r,M['gold'],tub,12,caps=False)
    for s in(-1,1):   # panels and door
        for y,w in((-.72,.34),(.02,.44),(.76,.34)):
            P=[V((s*1.615,y+w*math.cos(a)*(abs(math.cos(a))**4+abs(math.sin(a))**4)**(-.25),-.20+.20*math.sin(a)*(abs(math.cos(a))**4+abs(math.sin(a))**4)**(-.25))) for a in[2*pi*i/32 for i in range(34)]]; tube(P,.022,M['gold'],tub,8,caps=False)
        blob((.045,.10,.045),M['gold'],tub,(s*1.66,.30,-.20),n=2.3)
    blob((1.22,.20,.62),M['seat'],tub,(0,.86,.02),(-.12,0,0),n=4); blob((1.22,.48,.16),M['seat'],tub,(0,.50,-.42),n=3.6)
    # canopy on four posts
    can=empty('canopy',root); R['canopy']=can
    for x in(-1,1):
        for y in(-1.18,1.12): tube(bez((x*1.42,y,.12+(.2 if y>0 else .08)),(x*1.42,y,.8),(x*1.40,y*.97,1.3),(x*1.36,y*.97,1.86),8),.060,M['gold'],can,12); blob((.10,.10,.10),M['gold'],can,(x*1.42,y,.30),n=2.2)
    def roof(v): v.z=(v.z if v.z>0 else v.z*.12)+.0; v.z-=.12*(abs(v.x)**2.5+abs(v.y)**2.5); return v
    blob((1.72,1.55,.46),M['red'],can,(0,-.03,1.92),n=3.6,f=roof,k=5)
    L=[V((math.cos(a)*q*1.70,math.sin(a)*q*1.53-.03,1.80)) for a in[2*pi*i/48 for i in range(50)] for q in[(abs(math.cos(a))**3.6+abs(math.sin(a))**3.6)**(-1/3.6)]]; tube(L,.075,M['gold'],can,12,caps=False)
    for i in range(24): p=L[i*2+1]; tube([p+V((0,0,-.02)),p+V((0,0,-.17))],[.085,.05],M['cloth'],can,8)
    blob((.13,.13,.13),M['gold'],can,(0,0,2.36),n=2); tube([(0,0,2.42),(0,0,2.72)],[.05,.012],M['gold'],can,10)
    # curled prow with the lantern
    P=[(0,-1.20,-.75),(0,-1.75,-.80),(0,-2.25,-.45),(0,-2.36,-.10),(0,-2.20,.25),(0,-1.86,.28),(0,-1.76,.02)]; tube(sum([bez(P[0],P[1],P[2],P[3],10),bez(P[3],(0,-2.46,.16),(0,-1.95,.55),P[6],9)[1:]],[]),[.13-.004*i for i in range(18)],M['dark'],root,14)
    ln=empty('lantern',root,(0,-1.76,.0)); R['lantern']=ln; tube([(0,0,0),(0,0,-.12)],.02,M['gold'],ln,8); blob((.14,.14,.05),M['gold'],ln,(0,0,-.15),n=3); blob((.10,.10,.13),M['lamp'],ln,(0,0,-.31),n=2.6); blob((.13,.13,.04),M['gold'],ln,(0,0,-.47),n=3)
    for i in range(4): a=pi/4+pi/2*i; tube([(math.cos(a)*.12,math.sin(a)*.12,-.15),(math.cos(a)*.12,math.sin(a)*.12,-.46)],.014,M['gold'],ln,6)
    R['wheels']=[wheel(M,root,(s*1.86,y,z),r,n) for s,y,z,r,n in((-1,-.95,-1.02,.50,'wfl'),(1,-.95,-1.02,.50,'wfr'),(-1,.98,-.90,.66,'wbl'),(1,.98,-.90,.66,'wbr'))]
    for y,z in((-.95,-1.02),(.98,-.90)): tube([(-1.8,y,z),(1.8,y,z)],.075,M['dark'],root,12)
    for x,y,h in((-.55,-.5,.55),(.55,-.5,.55),(0,.1,.85),(-.6,.7,.5),(.6,.7,.5)): mesh('cry',[(0,0,-h)]+[(.17*math.cos(a),.17*math.sin(a),-.12) for a in[2*pi*i/6 for i in range(6)]]+[(0,0,.12)],[(0,1+(i+1)%6,1+i) for i in range(6)]+[(7,1+i,1+(i+1)%6) for i in range(6)],M['cry'],root,(x,y,-1.02),(0,x*.3,0),smooth=False)
    # cloth fins
    R['fins']=[]
    for s in(-1,1):
        for y0,z0,l in((-.15,-.30,2.0),(1.15,-.15,1.5)):
            g=empty('fin',root,(s*1.62,y0,z0)); A=[-.30,.10,.52,.95]; ribs=[[V((s*math.cos(a)*l*q*(1-.10*i),math.sin(a)*l*q*(1-.10*i),.25*q*q)) for q in(0,.33,.66,1)] for i,a in enumerate(A)]
            for r in ribs: tube(r,[.06,.05,.04,.02],M['dark'],g,8)
            for a,b in zip(ribs,ribs[1:]):
                vs=[];K=8
                for i in range(K+1):
                    for j in range(K+1): u,v=i/K,j/K*(1-.16*math.sin(i/K*pi)); q=v*3; n=min(2,int(q)); p=a[n].lerp(a[n+1],q-n).lerp(b[n].lerp(b[n+1],q-n),u); p.z-=.12*math.sin(u*pi)*v; vs.append(p)
                mesh('cloth',vs,[(i*(K+1)+j,i*(K+1)+j+1,(i+1)*(K+1)+j+1,(i+1)*(K+1)+j) for i in range(K) for j in range(K)],M['cloth'],g).modifiers.new('t','SOLIDIFY').thickness=.025
            R['fins'].append((g,s))
    return R
