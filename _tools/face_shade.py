# Shade inside the mouth and under the eyelids: without it the wet mouth mirrors the blue sky and the eyes seem to glow.
# Reads the untouched pictures in backup/before_build7_1228, so it can be run again and again: python3 face_shade.py
import numpy as np
from PIL import Image
R='/mnt/c/Users/addu3/Desktop/wizworld/'; B=R+'_tools/backup/before_build7_1228/'; O=R+'WizWorld/Assets/Academy/Characters/Textures/'
def step(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def mix(a,b,t): return a+(b-a)*t
lin=lambda x: np.where(x<=.04045,x/12.92,((x+.055)/1.055)**2.4)
srgb=lambda x: np.where(x<=.0031308,x*12.92,1.055*np.maximum(x,1e-9)**(1/2.4)-.055)
I=.0165                                                      # the iris in the picture
for w in ('Professor','Student','Pell'):
    c=np.asarray(Image.open(B+w+'_Head_Color.png').convert('RGB')).astype(np.float32)/255; m=np.asarray(Image.open(B+w+'_Head_Mask.png').convert('RGBA')).astype(np.float32)/255
    assert c.shape[:2]==m.shape[:2]; h,wd=m.shape[:2]; y,x=np.mgrid[0:h,0:wd]/float(h)
    r=np.hypot(x-.2636,y-.932)/I; dy=(y-.932)/I; eye=1-step(3.3,3.6,r); lid=step(-1.15,.2,dy); mouth=(y>.58)&(x<.21); l=c.mean(2); teeth=step(.34,.55,l)
    m[...,1]=np.where(mouth,.13+.22*teeth,mix(m[...,1],mix(.85,.40,step(.8,3,r))*mix(.42,1,lid),eye)); m[...,3]=np.where(mouth,.42,mix(m[...,3],mix(.92,.58,step(1.05,1.4,r)),eye))
    k=mix(1,mix(1,.60,step(1,1.5,r))*mix(.55,1,lid),eye); c=srgb(lin(c)*k[...,None])
    Image.fromarray((np.clip(c,0,1)*255+.5).astype(np.uint8)).save(O+w+'_Head_Color.png',compress_level=4); Image.fromarray((np.clip(m,0,1)*255+.5).astype(np.uint8)).save(O+w+'_Head_Mask.png',compress_level=4)
    s=lambda u,v:(m[int(v*h),int(u*h)]*255).astype(int).tolist(); assert s(.6,.36)[1]>250 and s(.05,.8)[1]<100; print(w,'mouth',s(.05,.8),'pupil',s(.2636,.932),'white of the eye',s(.2636+I*2,.932),'under the lid',s(.2636+I*2,.932-I))
