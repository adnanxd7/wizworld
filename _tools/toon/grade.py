"""grade.py IN OUTDIR files... : richer colour, soft glow round bright parts, darker corners"""
import sys,numpy as np
from PIL import Image,ImageFilter
from concurrent.futures import ThreadPoolExecutor as T
vg=None
def do(a):
    global vg
    f,o=a; im=Image.open(f).convert('RGB'); w,h=im.size; x=np.asarray(im,np.float32)/255; g=x@np.array([.3,.59,.11],np.float32); x=g[...,None]+(x-g[...,None])*1.30; x=np.clip(x,0,1); x=x*x*(3-2*x)*.32+x*.68; x*=np.array([1.03,1.0,.985],np.float32); x*=1.06
    s=Image.fromarray((np.clip((x-.74)/.26,0,1)*255).astype('uint8')).resize((w//4,h//4)); b=np.asarray(s.filter(ImageFilter.GaussianBlur(w/220)).resize((w,h),Image.BICUBIC),np.float32)/255; b2=np.asarray(s.filter(ImageFilter.GaussianBlur(w/60)).resize((w,h),Image.BICUBIC),np.float32)/255; x=1-(1-np.clip(x,0,1))*(1-b*.10)*(1-b2*.12)
    if vg is None or vg.shape[:2]!=(h,w): Y,X=np.mgrid[-1:1:h*1j,-1:1:w*1j]; vg=(1-.20*np.clip((X*X+Y*Y)/2,0,1)**1.4)[...,None].astype(np.float32)
    Image.fromarray((np.clip(x*vg,0,1)*255+.5).astype('uint8')).save(o,quality=95,subsampling=0)
if __name__=='__main__':
    import os; O=sys.argv[1]; os.makedirs(O,exist_ok=True)
    with T(4) as p: list(p.map(do,[(f,O+'/'+os.path.basename(f)) for f in sys.argv[2:] if not os.path.exists(O+'/'+os.path.basename(f))]))
