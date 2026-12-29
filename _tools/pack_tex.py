import os,sys,glob
import numpy as np
from PIL import Image,ImageDraw
from concurrent.futures import ThreadPoolExecutor
S='C:/Users/addu3/Desktop/wizworld/_downloads/polyhaven/textures/'; O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Tex/'
ids=sorted(os.listdir(S))
def f(i,k):
    g=[x for x in glob.glob(S+i+'/*') if '_'+k in os.path.basename(x).lower()]; return g[0] if g else None
def one(i):
    c=Image.open(f(i,'diff') or f(i,'col') or f(i,'albedo')).convert('RGB'); c.save(O+i+'_c.jpg',quality=93); th=c.resize((300,300))
    Image.open(f(i,'nor')).convert('RGB').save(O+i+'_nor.jpg',quality=95)
    a=np.asarray(Image.open(f(i,'arm')).convert('RGB')); d=f(i,'disp'); h=np.asarray(Image.open(d) if d else c.convert('L'))
    h=h.astype(np.float32); h=h[...,0] if h.ndim==3 else h; lo,hi=np.percentile(h,[1,99]); h=np.clip((h-lo)/max(hi-lo,1e-3),0,1)*255
    if h.shape!=a.shape[:2]: h=np.asarray(Image.fromarray(h.astype(np.uint8)).resize((a.shape[1],a.shape[0])))
    Image.fromarray(np.dstack([a[...,0],a[...,1],h.astype(np.uint8)])).save(O+i+'_arm.jpg',quality=93); return i,th
with ThreadPoolExecutor(6) as ex: r=list(ex.map(one,ids))
W=Image.new('RGB',(8*240,-(-len(r)//8)*258)); d=ImageDraw.Draw(W)
for k,(i,t) in enumerate(r): W.paste(t.resize((240,240)),(k%8*240,k//8*258)); d.text((k%8*240+4,k//8*258+242),i,fill=(255,255,255))
W.save('out/texs.jpg',quality=85); print(len(r))
