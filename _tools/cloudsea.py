"""The upper side of a sea of clouds, as one tile of 2400 m: R height, G how much sun reaches it, B how much sky it sees, A fine wisps. Round lobes on round lobes, the way real clouds pile up."""
import numpy as np,time
from scipy import ndimage as nd
from scipy.spatial import cKDTree
from PIL import Image
t0=time.time(); N=2048; L=2400.; d=L/N; rng=np.random.default_rng(5); g=(np.arange(N)+.5)*d; X,Z=np.meshgrid(g,g)
def soft(lo,hi,seed):
    r=np.random.default_rng(seed); f=np.fft.fftfreq(N,d); F=np.hypot(*np.meshgrid(f,f)); F[0,0]=1; a=np.where((F>1/hi)&(F<1/lo),F**-1.6,0); q=np.fft.ifft2(np.fft.fft2(r.standard_normal((N,N)))*a).real; o=np.argsort(np.argsort(q.ravel())).reshape(N,N)/(N*N-1.); return o*o*(3-2*o)*.6+o*.4
wx=(soft(200,900,1)-.5)*60+(soft(40,140,2)-.5)*5; wz=(soft(200,900,3)-.5)*60+(soft(40,140,4)-.5)*5
def lobes(s,seed,warp=1):
    r=np.random.default_rng(seed); n=int(round(L/s)); c=L/n; i,j=np.meshgrid(np.arange(n),np.arange(n)); P=np.stack([(i+r.uniform(.05,.95,(n,n)))*c,(j+r.uniform(.05,.95,(n,n)))*c],-1).reshape(-1,2)%L; R=r.uniform(.62,1.0,len(P))*c; Q=np.stack([(X+wx*warp)%L,(Z+wz*warp)%L],-1).reshape(-1,2); D,I=cKDTree(P,boxsize=L).query(Q,k=5); h=np.sqrt(np.clip(1-(D/R[I])**2,0,None))*R[I]/c; return np.minimum(h.max(1),1).reshape(N,N)
sw=soft(700,2400,7); b1=lobes(330,11,1); b2=lobes(150,12,.8); b3=lobes(66,13,.5); b4=lobes(30,14,.3); b5=lobes(14,15,.2); b6=lobes(7,16,.1)
h=.30*sw+.54*b1*(.30+.70*sw)+.25*b2*(.25+.75*b1)+.115*b3*(.3+.7*b2)+.050*b4*(.4+.6*b3)+.026*b5*(.4+.6*b4)+.010*b6; h=nd.gaussian_filter(h,.8,mode='wrap'); h=(h-h.min())/(np.percentile(h,99.8)-h.min()); h=np.clip(h,0,1); H=166.
el=np.deg2rad(21); az=np.deg2rad(60); sx,sz=np.sin(az),np.cos(az); y=h*H; at=lambda dx,dz: nd.map_coordinates(y,[((Z+dz)/d-.5)%N,((X+dx)/d-.5)%N],order=1,mode='grid-wrap'); lit=np.full((N,N),9.); r=3.
while r<520: lit=np.minimum(lit,(y+r*np.tan(el)-at(sx*r,sz*r))/(r*.16+4)); r*=1.09; r+=.8
sun=np.clip(lit*.5+.5,0,1); sun=sun*sun*(3-2*sun); gz=(np.roll(y,-1,0)-np.roll(y,1,0))/(2*d); gx=(np.roll(y,-1,1)-np.roll(y,1,1))/(2*d); nl=(-gx*sx*np.cos(el)+np.sin(el)-gz*sz*np.cos(el))/np.sqrt(1+gx*gx+gz*gz); sun=nd.gaussian_filter(sun*np.clip(nl*.62+.42,0,1),.8,mode='wrap'); sky=0
for a in np.arange(12)*np.pi/6:
    ho=0; r=3.
    while r<240: ho=np.maximum(ho,(at(np.sin(a)*r,np.cos(a)*r)-y)/r); r*=1.5
    sky=sky+1-ho/np.sqrt(1+ho*ho)
sky=np.clip(sky/12,0,1); w=soft(6,60,21)
print('sun',np.percentile(sun,[5,50,95]).round(2),'sky',np.percentile(sky,[5,50,95]).round(2),'height',np.percentile(h,[5,50,95]).round(2)); O='C:/Users/addu3/Desktop/wizworld/'
Image.fromarray((np.stack([h,sun,sky,w],-1)*255+.5).astype(np.uint8),'RGBA').save(O+'WizWorld/Assets/Academy/Art/Fx/cloudsea_data.png'); im=sun[...,None]*np.array([1.5,1.28,1.0])+sky[...,None]*np.array([.30,.37,.50]); Image.fromarray(((im/(1+im*.4)).clip(0,1)**(1/2.2)*255).astype(np.uint8)).save(O+'_tools/out/cloudsea.jpg'); print('%.1fs'%(time.time()-t0))
