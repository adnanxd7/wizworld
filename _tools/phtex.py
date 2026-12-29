# Copies the pictures of each scanned model next to the game's other textures, one clean name per material
import os,shutil,struct
from PIL import Image
S='C:/Users/addu3/Desktop/wizworld/_downloads/polyhaven/'; M='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'; O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Tex/m/'
os.makedirs(O,exist_ok=True)
def slots(p):
    b=open(p,'rb').read(); o=4; out=set()
    def I():
        nonlocal o; v=struct.unpack_from('<i',b,o)[0]; o+=4; return v
    def St():
        nonlocal o; n=I(); s=b[o:o+n].decode(); o+=n; return s
    for _ in range(I()):
        St(); nv=I(); f=I(); o+=nv*(12+12*(f&1)+4*bool(f&2)+8*bool(f&4)+16*bool(f&8))
        for _ in range(I()): out.add(St()); n=I(); o+=n*4
    return out
FIX={'brass_goblets_01':'brass_goblet_01','brass_goblets_02':'brass_goblet_02','brass_goblets_03':'brass_goblet_03','kite_shield_clamps_and_trim':'kite_shield_clamps_trim','horse_statue_01_base':'horse_statue_01','lantern_chandelier_01_lamp':'lantern_chandelier_01'}
rows=[]
for a in sorted(os.listdir(M)):
    if not a.endswith('.amesh'): continue
    i=a[:-6]
    if not os.path.isdir(S+i): continue
    fs=os.listdir(S+i)
    for m in sorted(slots(M+a)):
        pre=FIX.get(m,m); g=lambda k:next((f for f in fs if f.lower().startswith((pre+'_'+k).lower())),None); d=g('diff'); al=g('alpha'); n=g('nor'); r=g('arm'); 
        if any(os.path.exists(O+m+e) for e in ('_c.jpg','_leaf_c.png')): continue
        if not d: rows.append((i,m,'NO COLOUR')); continue
        if al:
            c=Image.open(S+i+'/'+d).convert('RGB'); x=Image.open(S+i+'/'+al).convert('L').resize(c.size); c.putalpha(x); c.save(O+m+'_leaf_c.png')
        else: shutil.copyfile(S+i+'/'+d,O+m+'_c.jpg')
        if n: shutil.copyfile(S+i+'/'+n,O+m+'_nor.jpg')
        if r: shutil.copyfile(S+i+'/'+r,O+m+'_arm.jpg')
        rows.append((i,m,'alpha' if al else '','' if n else 'no normal','' if r else 'no arm'))
for r in rows: print(*r)
