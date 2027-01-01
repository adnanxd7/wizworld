import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as gf
z=np.load('/tmp/w/land/vol.npz');O='/home/user/wizworld/KananDesert/game/real/'
def at(v): # z slices laid out 16 wide
    n,h,w,c=v.shape;R=(n+15)//16;A=np.zeros((R*h,16*w,c),'u1')
    for i in range(n): A[i//16*h:i//16*h+h,i%16*w:i%16*w+w]=v[i]
    return A
q=lambda v:np.clip(np.round(v*255),0,255).astype('u1')
s=z['sky'];s=gf(s,(.45,.45,.45,0));A=at(q(np.concatenate([s[...,1:]*2+.5],-1)));B=at(q(s[...,:1]))[...,0]
Image.fromarray(A).save(O+'light_dir.png',optimize=True);Image.fromarray(B).save(O+'light_sky.png',optimize=True)
for n in('day','sunset'): v=gf(z[n],(.5,.5,.5,0));Image.fromarray(at(q(np.sqrt(v/3)))).save(O+f'light_{n}.png',optimize=True)
print(A.shape)
