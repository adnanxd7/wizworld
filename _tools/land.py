"""The mountains of the opening flight: ranges lifted up and cut by running water (a stream-power model), then rock detail, sunlight, sky light and snow baked into the points.
python land.py [look]   writes Art/Models/land.amesh, a height file for the builder, and with 'look' a shaded picture"""
import sys,time,numpy as np
from scipy import ndimage as nd
sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools'); import amesh
H0='C:/Users/addu3/Desktop/wizworld/'; OUT=H0+'WizWorld/Assets/Academy/Art/Models/'; t0=time.time(); rng=np.random.default_rng(23)
X0,Z0,D,N=-2048.0,-800.0,4.0,1024; say=lambda *a: print('%5.1fs'%(time.time()-t0),*a,flush=True)
def perlin(x,z,seed):
    r=np.random.default_rng(seed); p=r.permutation(256); a=r.uniform(0,2*np.pi,256); gx,gz=np.cos(a),np.sin(a); xi=np.floor(x).astype(int); zi=np.floor(z).astype(int); fx=x-xi; fz=z-zi; f=lambda t:t*t*t*(t*(t*6-15)+10)
    def g(i,j,dx,dz): h=p[(p[(xi+i)&255]+zi+j)&255]; return gx[h]*dx+gz[h]*dz
    u,v=f(fx),f(fz); return ((g(0,0,fx,fz)*(1-u)+g(1,0,fx-1,fz)*u)*(1-v)+(g(0,1,fx,fz-1)*(1-u)+g(1,1,fx-1,fz-1)*u)*v)*1.5
def fbm(x,z,f,o,seed,g=.5):
    s=0;a=1.;t=0
    for k in range(o): s=s+a*perlin(x*f+k*7.3,z*f-k*3.1,seed+k); t+=a; a*=g; f*=2.03
    return s/t
def ridge(x,z,f,o,seed,g=.5):
    s=0;a=1.;t=0;w=1
    for k in range(o): n=(1-np.abs(perlin(x*f+k*5.7,z*f+k*2.9,seed+k))*1.5).clip(0,1)**2; s=s+a*n*w; w=(n*1.7).clip(0,1); t+=a; a*=g; f*=2.07
    return s/t
S=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def path(z): return 26*np.sin(z*.0042)
# side valleys: each a bent line with the height of its floor at both ends; the ranges between them are cut from all sides
VAL=[([(0,60),(-420,230),(-900,150),(-1500,420),(-2048,380)],0,70),([(0,430),(380,520),(900,380),(1450,560),(2048,430)],0,70),([(0,960),(-380,1080),(-900,980),(-1400,1240),(-2048,1150)],0,80),([(10,1180),(420,1130),(900,1290),(1500,1180),(2048,1400)],0,80),([(-900,150),(-860,560),(-900,980),(-820,1500),(-960,2100),(-880,3296)],30,110),([(900,380),(980,800),(900,1290),(1020,1800),(880,2400),(960,3296)],30,110),([(-820,1500),(-420,1890),(60,2010),(420,1930),(1020,1800)],50,60),([(60,2010),(90,2600),(20,3296)],55,120),([(-900,150),(-960,-300),(-900,-800)],30,30),([(900,380),(980,-200),(900,-800)],30,30),([(-1500,420),(-1440,900),(-1400,1240),(-1500,1900),(-1440,2600)],60,110),([(1450,560),(1500,900),(1500,1180),(1420,1800),(1500,2600)],60,110)]
def valleys(GX,GZ,d):
    m=np.zeros(GX.shape,bool); fl=np.zeros(GX.shape)
    for pts,a,b in VAL:
        P=np.array(pts,float); L=np.r_[0,np.cumsum(np.hypot(*np.diff(P,axis=0).T))]; t=np.arange(0,L[-1],d*.4); x=np.interp(t,L,P[:,0]); z=np.interp(t,L,P[:,1]); wob=34*fbm(x,z,1/240,2,301); i=np.clip(np.round((z+wob-GZ[0,0])/d).astype(int),0,GX.shape[0]-1); j=np.clip(np.round((x+wob-GX[0,0])/d).astype(int),0,GX.shape[1]-1); h=a+(b-a)*t/L[-1]
        for u in (0,1):
            for v in (0,1): ii=np.minimum(i+u,GX.shape[0]-1); jj=np.minimum(j+v,GX.shape[1]-1); m[ii,jj]=True; fl[ii,jj]=h
    return m,fl
# ---- large shape: 256 x 256 points, lifted and eaten by rivers
n=257; d=16.0;  gx=X0+np.arange(n)*d; gz=Z0+np.arange(n)*d; GX,GZ=np.meshgrid(gx,gz); off=np.abs(GX-path(GZ)+60*fbm(GX,GZ,1/520,3,5))
up=(.45+.75*S(70,420,off))*(.65+.8*(fbm(GX,GZ,1/900,3,11)*.5+.5)); peak=lambda x,z,r,a:a*np.exp(-((GX-x)**2+(GZ-z)**2)/(2*r*r))
up+=peak(-330,640,170,.75)+peak(430,260,150,.35)+peak(20,1560,190,1.25)+peak(520,2320,190,.75)+peak(-480,1500,170,.5)+peak(-1180,760,220,.6)+peak(1250,820,240,.5)+peak(400,820,130,.3)
wall=S(1330,1480,GZ); up*=1+.25*wall*S(420,60,np.abs(GX)); base=(off<26)&(GZ<1330); base|=(GX==gx[0])|(GX==gx[-1])|(GZ==gz[0])|(GZ==gz[-1]); vm,vf=valleys(GX,GZ,d); vm&=~base; base|=vm; h=(up*40+fbm(GX,GZ,1/160,4,31)*30); h[base]=0; h[vm]=vf[vm]
sh=[(-1,-1),(-1,0),(-1,1),(0,-1),(0,1),(1,-1),(1,0),(1,1)]
def rivers(h,up,base,d,steps,dt,K,m=.46,soft=.10):
    n=len(h); w=n*n; idx=np.arange(w).reshape(n,n); isb=base.ravel().tolist()
    for it in range(steps):
        h=h+up*dt*(~base); best=np.zeros((n,n)); rec=idx.copy(); P=np.pad(h,1,constant_values=1e9); I=np.pad(idx,1,constant_values=0)
        for a,b in sh: sl=(h-P[1+a:n+1+a,1+b:n+1+b])/(d*(2**.5 if a and b else 1)); k=sl>best; best=np.where(k,sl,best); rec=np.where(k,I[1+a:n+1+a,1+b:n+1+b],rec)
        order=np.argsort(h.ravel(),kind='stable').tolist(); R=rec.ravel().tolist(); A=[d*d]*w; hh=h.ravel().tolist()
        for i in reversed(order):
            r=R[i]
            if r!=i: A[r]+=A[i]
        Fm=(K*dt*(np.array(A)**m)/d).tolist()
        for i in order:
            if isb[i]: continue
            r=R[i]
            if r!=i: f=Fm[i]; hh[i]=(hh[i]+f*hh[r])/(1+f)
        h=np.array(hh).reshape(n,n); h=np.where(base,h,h+soft*(nd.uniform_filter(h,3)-h))
    return h
h=rivers(h,up,base,d,105,2.6,1.05e-2); say('large rivers: %.0f to %.0f m'%(h.min(),h.max()))
n2=2*n-1; c=np.meshgrid(np.arange(n2)/2,np.arange(n2)/2,indexing='ij'); up2=nd.map_coordinates(up,c,order=1); h=nd.map_coordinates(h,c,order=3,mode='nearest'); gx=X0+np.arange(n2)*8.; gz=Z0+np.arange(n2)*8.; GX,GZ=np.meshgrid(gx,gz); off=np.abs(GX-path(GZ)+60*fbm(GX,GZ,1/520,3,5)); base=(off<26)&(GZ<1330); base|=(GX==gx[0])|(GX==gx[-1])|(GZ==gz[0])|(GZ==gz[-1]); vm,vf=valleys(GX,GZ,8.); vm&=~base; h0=h.copy(); h[base]=0; base|=vm; h=np.maximum(h,0)+(ridge(GX+20*fbm(GX,GZ,1/90,2,171),GZ+20*fbm(GX,GZ,1/90,2,177),1/105,4,151)-.4)*34*S(8,120,h); h=np.where(base,np.where(vm,vf,0),h)
h=rivers(h,up2,base,8.,26,1.6,1.25e-2,.46,.05)
say('rivers done: %.0f to %.0f m'%(h.min(),h.max()))
# ---- fine shape: 1025 x 1025 points
M=N+1; fx=X0+np.arange(M)*D; fz=Z0+np.arange(M)*D; FX,FZ=np.meshgrid(fx,fz); c=np.meshgrid(np.arange(M)/2,np.arange(M)/2,indexing='ij'); big=nd.map_coordinates(h,c,order=3,mode='nearest'); high=S(20,190,big); rock=ridge(FX+9*fbm(FX,FZ,1/40,2,71),FZ+9*fbm(FX,FZ,1/40,2,77),1/44,4,51)
gy,gxx=np.gradient(big,D); steep=np.hypot(gy,gxx); layer=big+16*fbm(FX,FZ,1/140,3,41)+.18*FX; q=layer/19.; led=(np.floor(q)+S(.55,.95,q-np.floor(q)))*19.-layer      # beds of harder rock make ledges
f=big+led*.42*S(.55,1.1,steep)*high+(rock-.45)*(3+13*high)+fbm(FX,FZ,1/15,3,61)*(1.0+2.4*high)
f=np.where(f<-6,-6,f)
site=S(118,62,np.hypot(FX-440,FZ-1690)); f=f*(1-site)+(318+168)*site
for k in range(8):      # loose rock slides until it rests
    gy,gxx=np.gradient(f,D); L=nd.uniform_filter(f,3)-f; steep=np.hypot(gy,gxx); f=f+L*.22*S(1.9,3.0,steep)
f=f*1.0-318+0.0; say('fine: %.0f to %.0f m'%(f.min(),f.max()))
z0i=int((0-Z0)/D); prof=[(int(q),round(float(f[int((q-Z0)/D),int((path(q)-X0)/D)]))) for q in range(-200,1700,100)]; print('ground under the way:',prof)
# ---- light: the sun over the ranges, and how much sky each place sees
el=np.deg2rad(21); az=np.deg2rad(60); sx,sz=np.sin(az),np.cos(az); lit=np.full((M,M),9.); r=6.0
while r<1300: hgt=nd.map_coordinates(f,[(FZ+sz*r-Z0)/D,(FX+sx*r-X0)/D],order=1,mode='nearest'); lit=np.minimum(lit,(f+r*np.tan(el)-hgt)/(r*.045+1.2)); r*=1.045; r+=1.5
sun=S(-1,1,lit); sky=0
for a in np.arange(0,2*np.pi,2*np.pi/12):
    ho=0; r=5.
    while r<420: hgt=nd.map_coordinates(f,[(FZ+np.cos(a)*r-Z0)/D,(FX+np.sin(a)*r-X0)/D],order=1,mode='nearest'); ho=np.maximum(ho,(hgt-f)/r); r*=1.42
    sky=sky+1-ho/np.sqrt(1+ho*ho)
sky=(sky/12).clip(0,1); say('light done')
gz_,gx_=np.gradient(f,D); nrm=np.stack([-gx_,np.ones_like(f),-gz_],-1); nrm/=np.linalg.norm(nrm,axis=-1,keepdims=True); flat=nrm[...,1]
snow=S(-80,40,f+60*fbm(FX,FZ,1/210,4,81)+26*(sky-.6))*S(.50-.24*S(0,280,f),.70-.24*S(0,280,f),flat+.10*fbm(FX,FZ,1/30,3,85)); wood=S(-70,-150,f+60*fbm(FX,FZ,1/170,3,91))*S(.58,.76,flat)
np.save(H0+'_tools/tmp/land_h.npy',f.astype(np.float32)); f.astype('<f4').tofile(H0+'WizWorld/Assets/Academy/Art/Models/land_height.bytes')
# ---- pieces: fine near the way, coarse far off, with skirts so that no gap shows
P=[]; CH=64; tot=0; near=np.hypot(np.maximum(np.abs(FX-path(FZ))-0,0),np.maximum(np.maximum(-FZ,FZ-1560),0))
for cz in range(N//CH):
    for cx in range(N//CH):
        a=slice(cz*CH,cz*CH+CH+1); b=slice(cx*CH,cx*CH+CH+1); dist=near[a,b].min(); top=f[a,b].max(); st=1 if dist<330 else 2 if dist<900 else 4
        if top<-300: st=8
        i=np.arange(cz*CH,cz*CH+CH+1,st); j=np.arange(cx*CH,cx*CH+CH+1,st); I,J=np.meshgrid(i,j,indexing='ij'); k=len(i); V=np.stack([FX[I,J],f[I,J],FZ[I,J]],-1).reshape(-1,3); Nn=nrm[I,J].reshape(-1,3); C=np.stack([sky[I,J],sun[I,J],snow[I,J],wood[I,J]],-1).reshape(-1,4); q=np.arange(k*k).reshape(k,k); T=np.concatenate([np.stack([q[:-1,:-1],q[1:,:-1],q[:-1,1:]],-1).reshape(-1,3),np.stack([q[:-1,1:],q[1:,:-1],q[1:,1:]],-1).reshape(-1,3)])
        ring=np.concatenate([q[0,:],q[1:,-1],q[-1,-2::-1],q[-2:0:-1,0]]); m0=len(V); V=np.concatenate([V,V[ring]-[0,6+5*st,0]]); Nn=np.concatenate([Nn,Nn[ring]]); C=np.concatenate([C,C[ring]]); L=len(ring); r0=ring; r1=np.roll(ring,-1); s0=m0+np.arange(L); s1=np.roll(s0,-1); T=np.concatenate([T,np.stack([r0,r1,s0],-1),np.stack([r1,s1,s0],-1)])
        P.append(amesh.Piece('land_%d_%d'%(cx,cz),V,{'Far/Land':T},N=Nn,C=C,uv=V[:,[0,2]]*.01)); tot+=len(T)
amesh.write(OUT+'land.amesh',P); say('%d pieces, %d triangles'%(len(P),tot))
if 'look' in sys.argv:
    from PIL import Image
    s=np.array([sx*np.cos(el),np.sin(el),sz*np.cos(el)]); L=(nrm@s).clip(0,1)*sun; col=np.array([.42,.38,.34])*(1-wood[...,None])+np.array([.16,.22,.10])*wood[...,None]; col=col*(1-snow[...,None])+snow[...,None]*np.array([.92,.94,1.]); im=col*(L[...,None]*np.array([1.5,1.25,.95])+sky[...,None]*np.array([.30,.38,.52])); haze=S(-150,-290,f)[...,None]*.75; im=im*(1-haze)+haze*np.array([.85,.84,.88]); im=(im/(1+im*.35))**(1/2.2); Image.fromarray((im[::-1].clip(0,1)*255).astype(np.uint8)).save(H0+'_tools/out/land_top.png')
    # a simple view along the way
    def view(px,py,pz,tx,ty,tz,W,Hh,fov,name):
        o=np.array([px,py,pz]); fw=np.array([tx,ty,tz])-o; fw=fw/np.linalg.norm(fw); rt=np.cross([0,1,0],fw); rt/=np.linalg.norm(rt); u=np.cross(fw,rt); a=np.tan(np.deg2rad(fov)/2); yy,xx=np.mgrid[0:Hh,0:W]; dr=fw+rt*(((xx+.5)/W*2-1)*a*W/Hh)[...,None]+u*((1-(yy+.5)/Hh*2)*a)[...,None]; dr/=np.linalg.norm(dr,axis=-1,keepdims=True); t=np.full((Hh,W),8.); hit=np.zeros((Hh,W),bool)
        for k in range(420):
            p=o+dr*t[...,None]; g=nd.map_coordinates(f,[(p[...,2]-Z0)/D,(p[...,0]-X0)/D],order=1,mode='constant',cval=-318); gap=p[...,1]-g; hit|=(gap<t*.0012)&(t<3400); t=np.where(hit,t,np.minimum(t+np.maximum(gap*.42,t*.0015+.3),4200))
        p=o+dr*t[...,None]; c=[(p[...,2]-Z0)/D,(p[...,0]-X0)/D]; q=np.stack([nd.map_coordinates(im[...,z],c,order=1,mode='nearest') for z in range(3)],-1); sk=np.array([.62,.70,.82])*(1-.5*dr[...,1:2].clip(0,1))+np.array([.5,.35,.2])*((dr@s).clip(0,1)**8)[...,None]; hz=1-np.exp(-t*.00075); q=q*(1-hz[...,None])+sk*hz[...,None]; q=np.where(hit[...,None],q,sk); Image.fromarray((q.clip(0,1)*255).astype(np.uint8)).save(H0+'_tools/out/'+name)
    view(10,60,-260,-10,-20,600,640,360,55,'land_a.png'); view(60,18,420,-300,20,660,640,360,55,'land_b.png'); view(20,150,1000,300,20,2100,640,360,55,'land_c.png'); say('pictures done')
