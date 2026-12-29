"""The sentences on the three stones, as soft glowing letters."""
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
B='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/'; W,H=1024,528
def font(s,w=620):
    f=ImageFont.truetype(B+'UI/Cinzel.ttf',s)
    try: f.set_variation_by_axes([w])
    except Exception as e: print('one weight only',e)
    return f
def spaced(d,x,y,t,f,gap):
    """centred line with a little air between the letters"""
    w=sum(d.textlength(c,font=f)+gap for c in t)-gap; x-=w/2
    for c in t: d.text((x,y),c,font=f,fill=255,anchor='ls'); x+=d.textlength(c,font=f)+gap
    return w
def make(name,mark,lines):
    m=Image.new('L',(W*2,H*2),0); d=ImageDraw.Draw(m); s=168
    while max(sum(d.textlength(c,font=font(s))+8 for c in l) for l in lines)>W*2*.86: s-=4
    f=font(s); y0=H*2*(.52 if len(lines)==2 else .62); 
    for i,l in enumerate(lines): w=spaced(d,W,y0+i*s*1.28,l,f,8)
    spaced(d,W,H*2*.24,mark,font(112,500),0); 
    for x in (-1,1): d.line([(W+x*90,H*2*.205),(W+x*330,H*2*.205)],fill=255,width=5); d.ellipse([W+x*352-9,H*2*.205-9,W+x*352+9,H*2*.205+9],fill=255)
    a=np.asarray(m.resize((W,H),Image.LANCZOS),np.float32)/255; g=np.asarray(m.resize((W,H),Image.LANCZOS).filter(ImageFilter.GaussianBlur(9)),np.float32)/255; g2=np.asarray(m.resize((W,H),Image.LANCZOS).filter(ImageFilter.GaussianBlur(26)),np.float32)/255
    r=np.random.default_rng(len(mark)*7+len(lines[0])); n=np.asarray(Image.fromarray((r.random((H//6,W//6))*255).astype(np.uint8)).resize((W,H),Image.BICUBIC),np.float32)/255          # old letters: not evenly filled
    v=np.clip(a*(.72+.28*n)+g*.30+g2*.22,0,1); v[:4]=v[-4:]=0; v[:,:4]=v[:,-4:]=0; o=np.full((H,W,4),255,np.uint8); o[...,3]=(v*255).astype(np.uint8); Image.fromarray(o).save(B+'Fx/'+name+'.png'); print(name,s)
make('words_a','A',('The ruins','was abandoned.')); make('words_b','B',('The ruins','were abandoned.')); make('words_c','C',('The ruins','is abandoned.'))
make('words_d','A',('the light','will fail')); make('words_e','B',('the light','fail')); make('words_f','C',('the light','fails'))
q=[Image.open(B+'Fx/words_%s.png'%c) for c in 'abcdef']; s=Image.new('RGB',(W*6,H),(70,66,60))
for i,p in enumerate(q): s.paste((130,235,255),(i*W,0),p.split()[3])
s.resize((W*2,H//3)).save('C:/Users/addu3/Desktop/wizworld/_tools/out/words.png')
