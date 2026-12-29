"""Draws the tiling cloud picture for the sky: R big shapes, G detail, B thin streaks, A slow cover."""
import numpy as np
from PIL import Image
N=1024; r=np.random.default_rng(8)
fx=np.fft.fftfreq(N)[None,:]*N; fy=np.fft.fftfreq(N)[:,None]*N
def field(pow_,lo,hi,sx=1,sy=1):
    f=np.sqrt((fx*sx)**2+(fy*sy)**2)+1e-6; a=np.where((f>=lo)&(f<=hi),f**-pow_,0); z=np.fft.fft2(r.standard_normal((N,N)))*a; o=np.real(np.fft.ifft2(z)); return (o-o.mean())/o.std()
def u(x,k=.21): return np.clip(.5+x*k,0,1)
def rank(x): s=np.argsort(np.argsort(x.ravel())); return (s/(x.size-1)).reshape(x.shape)
big=field(1.55,2,60); puff=1-np.abs(field(1.4,5,90))*.75; puff=(puff-puff.mean())/puff.std()
R=rank(big*.72+puff*.5); G=rank(field(1.25,14,300)*.7+(-np.abs(field(1.2,20,260)))*.6); B=rank(field(1.5,3,240,1,.16)+field(1.3,8,200,1,.3)*.4); A=rank(field(2.2,1,8))
im=np.stack([R,G,B,A],-1); Image.fromarray((im*255+.5).astype(np.uint8),'RGBA').save('C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Fx/cloud_data.png'); print('ok')
