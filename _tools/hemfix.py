# the coat's hem touched the tie on the texture sheet and picked up a thin teal line; mirror coat cloth into that gap (run after tex_chars.py)
import numpy as np
from PIL import Image
O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Characters/Textures/'
for n in ('Color','Mask','Normal'):
    p=O+'Student_Body_%s.png'%n; a=np.asarray(Image.open(p)).copy(); y0,y1,x0,x1=1776,1812,int(.352*2048),int(.668*2048)
    for y in range(y0,y1): a[y,x0:x1]=a[2*y0-y-1,x0:x1]
    Image.fromarray(a).save(p,compress_level=4); print(n,a.shape)
