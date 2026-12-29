# The academy's own crest on hanging cloth: a bridge arch being mended, a rising star over it, and a ring of nine stones
import numpy as np, math, random
from PIL import Image, ImageDraw, ImageFilter
R='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Tex/'; W,H=1024,2048; S=2
cloth=np.asarray(Image.open(R+'quatrefoil_jacquard_fabric_c.jpg').convert('L').resize((512,512))).astype(np.float32); cloth/=cloth.mean(); cloth=np.tile(cloth,(4,2))
def art(base,gold,name):
    g=Image.new('L',(W*S,H*S),0); d=ImageDraw.Draw(g); s=S; cx=W*s//2; cy=int(780*s)
    for k,w in ((46,14),(76,4)): d.rectangle([k*s,-50,(W-k)*s,(H-250-k)*s],outline=255,width=w*s)
    for i in range(9):
        a0=i*40-90+4; d.arc([cx-300*s,cy-300*s,cx+300*s,cy+300*s],a0,a0+32,fill=255,width=44*s)
    d.arc([cx-240*s,cy-240*s,cx+240*s,cy+240*s],0,360,fill=255,width=5*s)
    # the arch: wedge stones, one still floating above its gap
    for i in range(7):
        a=math.radians(180+i*180/7+3); b=math.radians(180+(i+1)*180/7-3); lift=34*s if i==3 else 0; r0,r1=110*s,176*s; y=cy+120*s-lift
        d.polygon([(cx+r0*math.cos(a),y+r0*math.sin(a)),(cx+r1*math.cos(a),y+r1*math.sin(a)),(cx+r1*math.cos(b),y+r1*math.sin(b)),(cx+r0*math.cos(b),y+r0*math.sin(b))],fill=255)
    d.rectangle([cx-196*s,cy+128*s,cx+196*s,cy+142*s],fill=255)
    pts=[]; 
    for i in range(16): r=(74 if i%4==0 else 38 if i%2==0 else 13)*s; a=math.radians(i*22.5-90); pts.append((cx+r*math.cos(a),cy-146*s+r*math.sin(a)))
    d.polygon(pts,fill=255)
    for j,y in enumerate((1260,1330,1400)):
        for x in range(-3+j,4-j): q=26*s; X=cx+x*96*s; Y=y*s; d.polygon([(X,Y-q),(X+q*.6,Y),(X,Y+q),(X-q*.6,Y)],fill=255)
    m=np.asarray(g.resize((W,H),Image.LANCZOS)).astype(np.float32)/255
    rnd=np.random.default_rng(4); n=np.asarray(Image.fromarray((rnd.random((64,32))*255).astype(np.uint8)).resize((W,H),Image.BICUBIC)).astype(np.float32)/255; f=np.asarray(Image.fromarray((rnd.random((512,256))*255).astype(np.uint8)).resize((W,H),Image.BICUBIC)).astype(np.float32)/255
    m*=np.clip((n*.6+f*.6-.22)*4,0,1); yy=np.linspace(0,1,H)[:,None]; wear=(1-.30*yy)*(.82+.30*n); c=(np.array(base)[None,None]*(1-m[...,None])+np.array(gold)[None,None]*m[...,None])*(wear*(.62+.38*cloth))[...,None]
    # swallow-tail end, frayed
    x=np.abs(np.linspace(-1,1,W)); end=(H-30)-(1-x)*230; fr=np.repeat(rnd.random(W//5+1)*46,5)[:W]; al=(np.arange(H)[:,None]<(end-fr)[None]).astype(np.float32); edge=(np.arange(W)>4)&(np.arange(W)<W-5); al*=edge[None]
    Image.fromarray(np.dstack([np.clip(c,0,255),al*255]).astype(np.uint8)).save(R+'carve/'+name+'_leaf_c.png'); print(name)
art((14,66,78),(214,164,72),'banner_teal'); art((112,26,34),(222,176,86),'banner_red')
a,b=[Image.open(R+'carve/banner_%s_leaf_c.png'%n) for n in('teal','red')]; o=Image.new('RGB',(720,720),(90,90,90))
for k,i in enumerate((a,b)): i=i.resize((360,720)); o.paste(i,(k*360,0),i)
o.save('C:/Users/addu3/Desktop/wizworld/_tools/out/banner.jpg')
