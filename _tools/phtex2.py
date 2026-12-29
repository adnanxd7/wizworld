# Second round: colour, normal and roughness/metal pictures for the new models; opens EXR too (run with bl.sh)
import bpy,os,sys,re
import numpy as np
sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
S='C:/Users/addu3/Desktop/wizworld/_downloads/polyhaven/'; O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Tex/m/'
src=open('C:/Users/addu3/Desktop/wizworld/_tools/ph2amesh.py',encoding='utf8').read(); N=re.findall(r"'(\w+)':\(",src[src.index('N={'):src.index('B.update')])
def px(p,linear):
    im=bpy.data.images.load(p); im.colorspace_settings.name='Non-Color'; w,h=im.size; a=np.empty(w*h*4,np.float32); im.pixels.foreach_get(a); bpy.data.images.remove(im); return a.reshape(h,w,4)
def fit(a,shape):
    if a.shape[:2]==shape: return a
    y=(np.arange(shape[0])*a.shape[0]/shape[0]).astype(int); x=(np.arange(shape[1])*a.shape[1]/shape[1]).astype(int); return a[y][:,x]
def save(a,p,alpha=False):
    h,w=a.shape[:2]; im=bpy.data.images.new('o',w,h,alpha=alpha); im.colorspace_settings.name='Non-Color'; im.pixels.foreach_set(np.ascontiguousarray(np.clip(a,0,1),dtype=np.float32).ravel()); im.filepath_raw=p; im.file_format='PNG' if p.endswith('png') else 'JPEG'; bpy.context.scene.render.image_settings.quality=94; im.save(quality=94) if not alpha else im.save(); bpy.data.images.remove(im)
ALIAS={'Chandelier_01':[('Chandelier_01','basecolor_classic_chandelier_1')],'brass_vase_01':[('brass_vase_01','brass_vase_001')]}
for i in N:
    fs=os.listdir(S+i); pre=ALIAS.get(i) or [(f[:f.lower().index('_diff')],)*2 for f in fs if '_diff' in f.lower()]
    for a,m in pre:
        def g(*k):
            for q in k:
                for f in fs:
                    if f.lower().startswith((a+'_'+q).lower()): return S+i+'/'+f
        c=px(g('diff'),0); al=g('alpha'); c[...,3]=1
        for e in ('_c.jpg','_leaf_c.png','_nor.jpg','_arm.jpg'):
            if os.path.exists(O+m+e): os.remove(O+m+e)
        if al: c[...,3]=fit(px(al,1),c.shape[:2])[...,0]; save(c,O+m+'_leaf_c.png',True)
        else: save(c,O+m+'_c.jpg')
        n=g('nor_gl','nor'); r=g('rough'); mt=g('metal'); sh=c.shape[:2]
        if n: x=px(n,1); x[...,3]=1; save(x,O+m+'_nor.jpg')
        arm=np.ones(sh+(4,),np.float32); arm[...,1]=fit(px(r,1),sh)[...,0] if r else .7; arm[...,2]=fit(px(mt,1),sh)[...,0] if mt else 0; save(arm,O+m+'_arm.jpg'); print('TEX',m,'leaf' if al else '',c.shape[:2],'nor' if n else 'NO NORMAL','rough' if r else 'NO ROUGH','metal' if mt else '')
