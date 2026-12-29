"""Draws the carved wall pictures and the leaf cards. Original designs. Output: normal xy, depth, light mask (Academy/Stone _Carve)."""
import math,random,os
import numpy as np
from PIL import Image,ImageDraw,ImageFilter
from scipy.ndimage import gaussian_filter
O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Tex/carve/'; os.makedirs(O,exist_ok=True)
S=2
class Pic:
    def __init__(s,w,h): s.w,s.h=w*S,h*S; s.d=Image.new('L',(s.w,s.h),0); s.g=Image.new('L',(s.w,s.h),0); s.D=ImageDraw.Draw(s.d); s.G=ImageDraw.Draw(s.g)
    def line(s,p,w=9,glow=False,v=255):
        q=[(x*S,y*S) for x,y in p]
        for D in ((s.D,s.G) if glow else (s.D,)):
            D.line(q,fill=v,width=int(w*S),joint='curve')
            for x,y in (q[0],q[-1]): r=w*S/2; D.ellipse((x-r,y-r,x+r,y+r),fill=v)
    def ring(s,x,y,r,w=8,glow=False,a0=0,a1=360): n=72; s.line([(x+r*math.cos(math.radians(a0+(a1-a0)*i/n)),y+r*math.sin(math.radians(a0+(a1-a0)*i/n))) for i in range(n+1)],w,glow)
    def dot(s,x,y,r,glow=False):
        for D in ((s.D,s.G) if glow else (s.D,)): D.ellipse(((x-r)*S,(y-r)*S,(x+r)*S,(y+r)*S),fill=255)
    def poly(s,p,v=150): s.D.polygon([(x*S,y*S) for x,y in p],fill=v)
    def save(s,name,seed=0):
        a=np.asarray(s.d,np.float32)/255; h,w=a.shape; r=np.random.default_rng(seed)
        worn=gaussian_filter(r.standard_normal((h,w)),26); worn=(worn-worn.min())/(worn.max()-worn.min()); a=a*np.clip(.55+worn*.9,0,1); chip=gaussian_filter(r.standard_normal((h,w)),5); a=np.maximum(a,np.clip((chip/chip.std()-2.5)*.5,0,.7))
        z=gaussian_filter(a,2.6)*.75+gaussian_filter(a,1.1)*.25; gy,gx=np.gradient(-z); k=9.0; nx=np.clip(-gx*k,-1,1); ny=np.clip(gy*k,-1,1); g=gaussian_filter(np.asarray(s.g,np.float32)/255,1.6)*np.clip(.3+worn*1.1,0,1)
        im=np.stack([nx*.5+.5,ny*.5+.5,z,g],2); z2=(1024,int(round(1024*h/w/4))*4); Image.merge('RGBA',[Image.fromarray((np.clip(im[...,k],0,1)*255).astype(np.uint8)).resize(z2,Image.LANCZOS) for k in range(4)]).save(O+name+'_data.png'); print(name)
def glyph(p,x,y,s,r,glow=False,w=5):
    """one letter of the old builders' script: a stem, arcs and dots"""
    pts=[(0,0),(1,0),(0,.5),(1,.5),(0,1),(1,1),(.5,0),(.5,1),(.5,.5)]; T=lambda q:(x+q[0]*s*.7,y+q[1]*s); stem=r.choice([(6,7),(0,4),(1,5),(2,3)]); p.line([T(pts[stem[0]]),T(pts[stem[1]])],w,glow)
    for _ in range(r.randint(1,2)): a,b=r.sample(range(9),2); p.line([T(pts[a]),T(pts[b])],w,glow)
    if r.random()<.5: q=T(pts[r.randrange(9)]); p.ring(q[0],q[1],s*.16,w*.8,glow)
    elif r.random()<.5: q=T(pts[r.randrange(9)]); p.dot(q[0],q[1],w*.9,glow)
def band(p,x0,x1,y,s,r,glow=False,w=5):
    x=x0
    while x+s*.7<=x1: glyph(p,x,y,s,r,glow,w); x+=s*1.12
def frame(p,w,h,m=26): p.line([(m,m),(w-m,m),(w-m,h-m),(m,h-m),(m,m)],6); p.line([(m+14,m+14),(w-m-14,m+14),(w-m-14,h-m-14),(m+14,h-m-14),(m+14,m+14)],3)
def person(p,x,y,s,arms,lean=0):
    """a plain long-coated figure seen from the side; arms: end points of the hands relative to the shoulder"""
    sh=(x+lean*s,y-s*.74); p.poly([(x-.17*s,y),(x+.17*s,y),(sh[0]+.12*s,sh[1]),(sh[0]-.12*s,sh[1])],190); p.dot(sh[0]+lean*s*.2,sh[1]-.15*s,.095*s)
    for a in arms: e=(sh[0]+a[0]*s*.5,sh[1]+a[1]*s*.5+.05*s); p.line([sh,e,(sh[0]+a[0]*s,sh[1]+a[1]*s)],.055*s)
W,H=1024,612
# 1: the builders' wheel
r=random.Random(3); p=Pic(W,H); frame(p,W,H); cx,cy=W/2,H/2
for R,w,g in ((222,7,False),(206,3,False),(150,6,True),(70,7,True)): p.ring(cx,cy,R,w,g)
for i in range(24):
    a=i*math.pi/12; p.line([(cx+math.cos(a)*(150),cy+math.sin(a)*150),(cx+math.cos(a)*(206 if i%3 else 222),cy+math.sin(a)*(206 if i%3 else 222))],4)
for i in range(6):
    a=i*math.pi/3+.26; p.line([(cx+math.cos(a)*70,cy+math.sin(a)*70),(cx+math.cos(a+.42)*112,cy+math.sin(a+.42)*112),(cx+math.cos(a+.2)*150,cy+math.sin(a+.2)*150)],7,True)
p.dot(cx,cy,20,True)
for sx in (70,W-70-190):
    for k in range(5): band(p,sx,sx+190,92+k*90,46,r)
p.save('wall_1',1)
# 2: people raising a bridge from floating stones
r=random.Random(8); p=Pic(W,H); frame(p,W,H); base=470
p.poly([(50,base),(300,base),(265,540),(50,560)],170); p.poly([(974,base),(724,base),(760,540),(974,560)],170)
n=11
for i in range(n):
    a=math.pi*(1-(i+.5)/n); x=512+230*math.cos(a); y=base+25-150*math.sin(a); lift=(0 if i<5 else (i-4)*17); ang=a-math.pi/2; c,s_=math.cos(-ang),math.sin(-ang); q=[(-27,-22),(27,-22),(23,22),(-23,22)]; q=[(x+u*c-v*s_,y-lift+u*s_+v*c) for u,v in q]; p.line(q+[q[0]],6,i>=5)
person(p,150,base,170,[(.62,-.30)],.10); person(p,238,base,150,[(.60,-.42)],.08); person(p,860,base,165,[(-.6,-.34)],-.10); person(p,925,base,120,[(-.3,.3)],0)
for k in range(4): y=530+k*14; p.line([(300+k*8+j*12,y+5*math.sin(j*.9+k)) for j in range(36-k)],3)
for i in range(7): p.line([(238+90+i*22,base-160-i*9),(238+100+i*22,base-166-i*9)],5,True)
band(p,90,940,62,44,r); p.save('mural_builders',2)
# 3: the stone guardian at its gate
r=random.Random(5); p=Pic(W,H); frame(p,W,H); cx=512
for k,rr in enumerate((250,226)): p.line([(cx-rr,540),(cx-rr,300)]+[(cx-rr*math.cos(i*math.pi/40),300-rr*.92*math.sin(i*math.pi/40)) for i in range(41)]+[(cx+rr,540)],8-3*k)
p.poly([(cx-120,250),(cx+120,250),(cx+84,420),(cx+100,540),(cx+34,540),(cx,440),(cx-34,540),(cx-100,540),(cx-84,420)],175); p.poly([(cx-40,170),(cx+40,170),(cx+50,232),(cx,256),(cx-50,232)],215)
for s_ in (-1,1):
    p.poly([(cx+s_*112,250),(cx+s_*165,275),(cx+s_*172,400),(cx+s_*140,470),(cx+s_*112,400)],185); p.line([(cx+s_*34,176),(cx+s_*74,150),(cx+s_*92,104),(cx+s_*80,80)],14); p.dot(cx+s_*18,208,7,True)
for q in ([(cx,270),(cx-20,320),(cx+16,360),(cx-6,412)],[(cx-70,280),(cx-50,330),(cx-66,380)],[(cx+70,290),(cx+44,340),(cx+58,392)]): p.line(q,5,True)
for sx in (62,W-62-170):
    for k in range(5): band(p,sx,sx+170,96+k*92,42,r)
p.save('mural_guardian',3)
# 4: the winged one over the mountains
r=random.Random(9); p=Pic(W,H); frame(p,W,H)
pts=[(60,540),(170,430),(250,490),(380,360),(470,470),(600,400),(700,480),(830,370),(965,520),(965,548),(60,548)]; p.poly(pts,130); p.line(pts[:-2],6)
body=[(512+x,250+y) for x,y in ((-250,70),(-190,96),(-110,70),(-30,34),(50,24),(120,-10),(165,-52),(205,-66))]; p.line(body,24); p.line([(262,320),(226,300),(214,262)],9); p.poly([(705,170),(790,186),(720,214),(690,200)],230); p.line([(712,172),(676,140)],8); p.line([(724,170),(700,132)],8); p.dot(733,188,5,True)
for s_,sh in ((1,(560,268)),(-1,(520,276))):
    tip=[(sh[0]-40,82),(sh[0]-170,92),(sh[0]-250,150),(sh[0]-262,220)] if s_<0 else [(sh[0]-6,66),(sh[0]+72,48),(sh[0]+128,80),(sh[0]+140,128)]; el=tip[0]; p.poly([sh,el]+tip[1:]+[(sh[0]+s_*(90 if s_<0 else 60),250)],120); p.line([sh,el],13)
    for t in tip[1:]: p.line([el,t],7)
p.ring(150,130,44,6,True); p.dot(150,130,20,True)
for i in range(12): a=i*math.pi/6; p.line([(150+math.cos(a)*54,130+math.sin(a)*54),(150+math.cos(a)*70,130+math.sin(a)*70)],4,True)
p.save('mural_winged',4)
# 5: the long inscription
r=random.Random(11); p=Pic(W,H); frame(p,W,H)
for k in range(7): band(p,80,950,74+k*68,50,r,k==3)
p.save('wall_2',5)
# 6: the riddle in the locked room
W,H=1024,574; r=random.Random(17); p=Pic(W,H); frame(p,W,H); p.ring(512,150,70,7,True); p.line([(512,80),(512,220)],6,True); p.line([(442,150),(582,150)],6,True)
for k in range(4): band(p,130,900,262+k*68,50,r,k==0)
p.save('riddle_3',6)
# ---------------- leaf card for the fractal trees: a twig that splits the way the tree does, with small pointed leaves
random.seed(4); N=1024; im=Image.new('RGBA',(N,N),(120,84,30,0)); D=ImageDraw.Draw(im); leaves=[]
def twig(x,y,a,l,w,d):
    x1,y1=x+math.sin(a)*l,y-math.cos(a)*l; D.line([(x,y),(x1,y1)],fill=(74,52,36,255),width=max(2,int(w)))
    for t in (.35,.7,1.0):
        for s_ in (-1,1): leaves.append((x+(x1-x)*t,y+(y1-y)*t,a+s_*random.uniform(.5,1.1),random.uniform(50,78)*(1-.05*d)))
    if d<3:
        for s_ in (-1,0,1): twig(x1,y1,a+s_*random.uniform(.45,.7)+random.uniform(-.1,.1),l*random.uniform(.66,.78),w*.65,d+1)
twig(N/2,N-8,0,330,14,0); random.shuffle(leaves)
for x,y,a,l in leaves:
    pts=[];
    for i in range(13): t=i/12; w=l*.27*math.sin(math.pi*t**.75); pts.append((t*l,w))
    pts+= [(q[0],-q[1]) for q in pts[::-1]]; c,s_=math.sin(a),-math.cos(a); P=[(x+u*c-v*s_,y+u*s_+v*c) for u,v in pts]; b=random.uniform(.72,1.12); h=random.random(); col=(int((196+40*h)*b),int((128+36*h)*b),int((44+10*h)*b)); D.polygon(P,fill=tuple(min(255,q) for q in col)+(255,)); D.line([(x,y),(x+c*l*.92,y+s_*l*.92)],fill=tuple(int(q*.7) for q in col)+(255,),width=2)
a=np.asarray(im).astype(np.float32); al=a[...,3:]/255; rgb=a[...,:3]*al; bl=np.stack([gaussian_filter(rgb[...,k],14) for k in range(3)],2)/np.maximum(gaussian_filter(al[...,0],14)[...,None],.004); a[...,:3]=np.where(al>.5,a[...,:3],np.clip(bl,0,255)); Image.fromarray(a.astype(np.uint8),'RGBA').save(O+'amber_leaf_c.png')
lum=gaussian_filter(a[...,:3].mean(2)/255*al[...,0],1.5); gy,gx=np.gradient(lum); n=np.stack([-gx*3,gy*3,np.ones_like(gx)],2); n/=np.linalg.norm(n,axis=2,keepdims=True); Image.fromarray(((n*.5+.5)*255).astype(np.uint8)).save(O+'amber_nor.png'); print('leaf')
