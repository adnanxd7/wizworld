# Draws a sheet of 8 hair locks (colour, alpha, and a strand map) used by the hair cards
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Characters/Textures/'
rng=np.random.default_rng(11); SS=2; W=1024*SS; H=1024*SS; cw=W//8
col=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(col)
for k in range(8):
    cx=(k+.5)*cw; n=[230,210,190,170,150,120,60,34][k]; spread=[.40,.40,.38,.38,.36,.34,.40,.42][k]
    ph=rng.uniform(0,6.28); amp=rng.uniform(.05,.10); fr=rng.uniform(1.2,2.1)
    order=np.arange(n)
    for j in order:
        u=rng.normal(0,.42); u=np.clip(u,-1,1); depth=j/n
        L=H*rng.uniform(.70,.99)*(1-.16*abs(u)) if k<6 else H*rng.uniform(.55,.99)
        y0=H*rng.uniform(0,.015); t=np.linspace(0,1,54)
        taper=(1-.62*t**1.6)*(1+.25*np.sin(np.pi*np.minimum(t*1.4,1)))
        w=amp*(.35+t)*np.sin(ph+fr*6.28*t+u*.5+rng.normal(0,.22))
        own=rng.normal(0,.018+.028*(k>=6))*np.sin(rng.uniform(1,3)*3.14*t+rng.uniform(0,6))*t
        tipcurl=rng.normal(0,.07)*np.maximum(t-.72,0)*3.2
        x=cx+cw*(u*spread*taper+w+own+tipcurl); y=y0+t*L
        b=.42+.58*depth; b*=rng.uniform(.72,1.18); g=int(np.clip(b*170,20,255))
        wd=rng.choice([2,2,3,3,4]) if k<6 else 2
        pts=list(zip(x,y)); m=int(len(pts)*.86)
        d.line(pts[:m],fill=(g,int(rng.uniform(0,255)),0,255),width=int(wd)); d.line(pts[m-1:],fill=(g,128,0,215),width=max(1,int(wd)-1))
im=col.resize((1024,1024),Image.LANCZOS); a=np.asarray(im).astype(np.float32)/255
A=a[...,3]; from scipy import ndimage as nd
m=A>.3; idx=nd.distance_transform_edt(~m,return_distances=False,return_indices=True); v=a[...,0][idx[0],idx[1]]; r=a[...,1][idx[0],idx[1]]
# root-to-tip: darker roots, slightly lighter tips; brown
t=np.linspace(0,1,1024)[:,None]; base=np.array([.150,.092,.060])*(1-t[...,None])+np.array([.265,.168,.105])*t[...,None]
c=base*(.35+1.35*v[...,None])*(1+.10*(r[...,None]-.5))
Image.fromarray((np.dstack([np.clip(c,0,1),np.clip(A*1.25,0,1)])*255).astype(np.uint8)).save(O+'Student_Locks_Color.png')
# normal from strand height
h=nd.gaussian_filter(v*A,1.0); gy,gx=np.gradient(h); nx=-gx*3.0; ny=gy*1.0; l=np.sqrt(nx*nx+ny*ny+1); N=np.dstack([nx/l,ny/l,1/l])*.5+.5
Image.fromarray((N*255).astype(np.uint8)).save(O+'Student_Locks_Normal.png')
bg=Image.new('RGBA',(1024,1024),(150,160,175,255)); bg.alpha_composite(Image.open(O+'Student_Locks_Color.png')); bg.convert('RGB').save('out/locks.jpg',quality=88)
