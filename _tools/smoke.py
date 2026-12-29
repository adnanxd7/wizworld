# Bakes 16 puffs of smoke, each lit from six directions, so dust and clouds react to real light
import numpy as np, scipy.ndimage as nd
from PIL import Image
from concurrent.futures import ProcessPoolExecutor
N=128; O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Fx/'
def noise(rng,n,s):
    g=rng.standard_normal((n//s+3,)*3).astype(np.float32); z=nd.zoom(g,s,order=3 if s>8 else 1)[:n,:n,:n]; return z/z.std()
def puff(k):
    rng=np.random.default_rng(100+k); c=np.linspace(-1,1,N,dtype=np.float32); z,y,x=np.meshgrid(c,c,c,indexing='ij')
    n=noise(rng,N,32)*.42+noise(rng,N,16)*.36+noise(rng,N,8)*.27+noise(rng,N,4)*.19+rng.standard_normal((N,N,N)).astype(np.float32)*.05
    s=1 if k<8 else .8; r=np.sqrt((x/(s*1.0))**2+(y/(.86 if k<8 else .62))**2+(z/.9)**2); b=np.zeros_like(r)
    for _ in range(5):          # a few smaller balls give a billowy outline
        p=rng.uniform(-.44,.44,3); q=rng.uniform(.34,.62); b=np.maximum(b,1-np.sqrt((x-p[0])**2+(y-p[1]*.7)**2+(z-p[2])**2)/q)
    d=np.clip((b*1.05+n*.46-.20-np.clip(r-.74,0,1)*4),0,1)*np.clip((1-r)*4,0,1); d=nd.gaussian_filter(d,.6)
    e=d*.075
    def T(ax,rev):
        q=np.flip(e,ax) if rev else e; t=np.cumsum(q,axis=ax); t=np.flip(t,ax) if rev else t; return np.exp(-t*.55)*.82+.18*np.exp(-t*.12)
    # view looks along +z from z=-1: image x = x, image up = -y index
    tv=np.exp(-np.cumsum(e*1.5,axis=0)); a=1-tv[-1]; w=e*1.5*tv; W=w.sum(0)+1e-5
    def im(L): return ((w*L).sum(0)/W)
    right=im(T(2,True)); left=im(T(2,False)); top=im(T(1,False)); bottom=im(T(1,True)); back=im(T(0,True)); front=im(T(0,False))
    return [np.clip(q,0,1) for q in (right,top,back,a,left,bottom,front)]
if __name__=='__main__':
    with ProcessPoolExecutor(5) as ex: R=list(ex.map(puff,range(16)))
    A=np.zeros((N*4,N*4,4),np.float32); B=np.zeros((N*4,N*4,4),np.float32)
    for k,(r,t,b,a,l,o,f) in enumerate(R):
        y,x=(k//4)*N,(k%4)*N; A[y:y+N,x:x+N]=np.dstack([r,t,b,a]); B[y:y+N,x:x+N]=np.dstack([l,o,f,a])
    for q,n in ((A,'smoke_a_data'),(B,'smoke_b_data')): Image.fromarray((np.clip(q,0,1)*255).astype(np.uint8)).resize((1024,1024),Image.LANCZOS).save(O+n+'.png')
    # preview: light from upper right
    d=np.array([.55,.65,-.52]); im=lambda k:(A[...,0]*d[0]**2+A[...,1]*d[1]**2+B[...,2]*d[2]**2); s=im(0); a=A[...,3]; Image.fromarray((np.clip(s*a+.25*(1-a),0,1)**.6*255).astype(np.uint8)).resize((900,900)).save('out/smoke.jpg')
    # small tiling noise for flowing magic
    rng=np.random.default_rng(3); M=256
    def tn(f): 
        g=rng.standard_normal((M,M)); F=np.fft.fft2(g); k=np.hypot(np.fft.fftfreq(M)[:,None]*M,np.fft.fftfreq(M)[None]*M); q=np.real(np.fft.ifft2(F*np.exp(-((k-f)/(f*.55))**2))); q-=q.min(); return q/q.max()
    Image.fromarray((np.dstack([tn(5),tn(11),tn(24),tn(48)])*255).astype(np.uint8)).save(O+'flow_data.png'); print('ok')
