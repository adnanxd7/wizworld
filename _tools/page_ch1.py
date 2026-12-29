# Tomorrow's front page (Art/Tex/tomorrow_c.jpg), the seal on the hall's door and its three signs (Art/Fx/seal.png, signs.png)
import sys, numpy as np; from PIL import Image, ImageDraw, ImageFont, ImageFilter
R='C:/Users/addu3/Desktop/wizworld/'; A=R+'WizWorld/Assets/Academy/Art/'; W,H=1536,2150; INK=(38,32,28)
def fo(n,s,w=None):
    f=ImageFont.truetype(R+'_downloads/fonts/'+n+'.ttf',s)
    if w: f.set_variation_by_axes([w])
    return f
def Y(z): return (.21-z)/.42*H          # the page is .30 x .42 m, z upwards from its middle
def X(x): return (x+.15)/.30*W
rng=np.random.default_rng(7); n=np.asarray(Image.fromarray((rng.random((54,38))*255).astype(np.uint8)).resize((W,H),Image.BICUBIC)).astype(float)/255
im=Image.fromarray(np.clip(np.array([214,200,170])[None,None]*(.95+.05*n+.05*rng.random((H,W)))[...,None],0,255).astype(np.uint8)); d=ImageDraw.Draw(im)
def fit(t,font,w,wide,z0,z1):          # one line, as large as the space allows, its middle between two heights
    s=200
    while True:
        f=fo(font,s,w); b=d.textbbox((0,0),t,font=f)
        if b[2]-b[0]<=wide/.30*W and b[3]-b[1]<=(z0-z1)/.42*H: break
        s-=2
    d.text((W/2-(b[0]+b[2])/2,(Y(z0)+Y(z1))/2-(b[1]+b[3])/2),t,font=f,fill=INK)
fit('The Morning Lantern','Cinzel',800,.255,.200,.170)
for z,k in ((.163,6),(.1385,4)): d.line((X(-.138),Y(z),X(.138),Y(z)),fill=INK,width=k)
f=fo('AlegreyaSans-Medium',38); y=Y(.1508)-24; d.text((X(-.137),y),'No. 4,219',font=f,fill=INK); d.text((X(.137)-d.textlength('Two pence',font=f),y),'Two pence',font=f,fill=INK)
fit('FRIDAY, 13TH JANUARY','Cinzel',800,.125,.1555,.146)
fit('ONLY ONE RETURNS','Cinzel',900,.274,.130,.101); fit('FROM THE GOLDEN HALL','Cinzel',900,.274,.094,.070)
fit('Two went in. One set of footprints leads out.','AlegreyaSans-Italic',None,.262,.060,.049)
# the engraving: a picture of the game's own hall, cut into lines
src=sys.argv[1] if len(sys.argv)>1 else 'out/new/hall0.jpg'; x0,x1,y0,y1=int(X(-.137)),int(X(.137)),int(Y(.040)),int(Y(-.128)); w,h=x1-x0,y1-y0; s=Image.open(src).convert('L'); r=w/h; sw,sh=s.size
if sw/sh>r: q=int(sh*r); s=s.crop(((sw-q)//2,0,(sw+q)//2,sh))
else: q=int(sw/r); s=s.crop((0,(sh-q)//2,sw,(sh+q)//2))
g=np.asarray(s.resize((w,h),Image.LANCZOS)).astype(float); lo,hi=np.percentile(g,2),np.percentile(g,98); g=np.clip((g-lo)/(hi-lo),0,1)**.8; yy,xx=np.mgrid[0:h,0:w]
ln=.5+.5*np.sin((yy+.25*xx+20*g)*2*np.pi/8.5); a=np.clip((g*1.15+.02-ln*.75)*3+.35,0,1)[...,None]; b=np.asarray(im).astype(float).copy(); b[y0:y1,x0:x1]=b[y0:y1,x0:x1]*a+np.array(INK)*(1-a); im=Image.fromarray(b.astype(np.uint8)); d=ImageDraw.Draw(im); d.rectangle((x0,y0,x1,y1),outline=INK,width=4)
fit('The hall as it was found. The door was sealed again.','AlegreyaSans-Italic',None,.20,-.132,-.140)
T="Nobody in the village can say how the two came to the headland, or where the headland came from. Fishermen who sail that coast each morning swear there was only water there on Wednesday. The searchers followed the path as far as the bridge. It was whole, and the stones were still warm. Inside they found scorched walls, a broken guardian, and a table laid for a guest. The one who returned has been asked many times what happened behind the door. The answer is always the same. "
f=fo('AlegreyaSans-Medium',27); ws=T.split(); i=0; k=3; g0=26; cw=(w-g0*(k-1))/k
for c in range(k):
    x=x0+c*(cw+g0); y=Y(-.147)
    if c: d.line((x-g0/2,y,x-g0/2,Y(-.203)),fill=(110,98,84),width=2)
    while y<Y(-.203)-24:
        l=[]
        while d.textlength(' '.join(l+[ws[i%len(ws)]]),font=f)<cw: l.append(ws[i%len(ws)]); i+=1
        e=(cw-sum(d.textlength(q,font=f) for q in l))/max(len(l)-1,1); xx=x
        for q in l: d.text((xx,y),q,font=f,fill=INK); xx+=d.textlength(q,font=f)+e
        y+=30
im=im.filter(ImageFilter.GaussianBlur(.6)); im.save(A+'Tex/tomorrow_c.jpg',quality=93); im.resize((768,1075)).save('out/new/tomorrow.jpg',quality=88)
# ---- the seal: rings that turn, drawn large and made smaller for smooth lines
S=2048; m=Image.new('L',(S,S),0); q=ImageDraw.Draw(m); c=S/2
def ring(r,wd,v=255): r*=c; q.ellipse((c-r,c-r,c+r,c+r),outline=v,width=int(wd*c))
for r,wd,v in ((.965,.012,255),(.93,.006,160),(.76,.010,220),(.735,.005,140)): ring(r,wd,v)
for i in range(48):
    a=i*np.pi/24; r0,r1=(.79,.90) if i%4==0 else (.86,.90); q.line((c+np.cos(a)*r0*c,c+np.sin(a)*r0*c,c+np.cos(a)*r1*c,c+np.sin(a)*r1*c),fill=230 if i%4==0 else 150,width=9 if i%4==0 else 5)
for i in range(12):          # overlapping small arches between the rings, like the ones in the floor
    a=(i+.5)*np.pi/6; x,y=c+np.cos(a)*.845*c,c+np.sin(a)*.845*c; e=.052*c; q.ellipse((x-e,y-e,x+e,y+e),outline=235,width=7); e*=.35; q.ellipse((x-e,y-e,x+e,y+e),fill=255)
m=m.resize((1024,1024),Image.LANCZOS); gl=m.filter(ImageFilter.GaussianBlur(9)); o=np.clip(np.asarray(m).astype(float)+.55*np.asarray(gl).astype(float),0,255).astype(np.uint8); Image.merge('RGB',[Image.fromarray(o)]*3).save(A+'Fx/seal.png')
# ---- three signs side by side: the opening, the bud, the cup
S=1024; m=Image.new('L',(3*S,S),0); q=ImageDraw.Draw(m); P=lambda k,x,y:(k*S+S/2+x*S/2,S/2-y*S/2); w=22
for k in range(3): a,b=P(k,-.92,.92),P(k,.92,-.92); q.ellipse(a+b,outline=255,width=w)
for i in range(6):          # blades round an opening
    t=np.linspace(0,1,24); a0=i*np.pi/3; r=.80-.46*t; th=a0+1.35*t; q.line([P(0,u*np.cos(v),u*np.sin(v)) for u,v in zip(r,th)],fill=255,width=w,joint='curve')
a,b=P(0,-.33,.33),P(0,.33,-.33); q.ellipse(a+b,outline=255,width=w)
for s in (-1,1):          # a bud on its stem with two leaves
    t=np.linspace(0,1,30); q.line([P(1,s*.30*np.sin(np.pi*u**.75),-.02+.70*u) for u in t],fill=255,width=w,joint='curve'); q.line([P(1,s*(.50*np.sin(u*1.7)),-.60+.42*u+.10*np.sin(np.pi*u)) for u in t],fill=255,width=w,joint='curve')
q.line([P(1,0,-.70),P(1,0,-.02)],fill=255,width=w); q.line([P(1,0,.06),P(1,0,.60)],fill=255,width=w-8)
t=np.linspace(0,np.pi,40); q.line([P(2,-.42*np.cos(u),.46-.62*np.sin(u)) for u in t],fill=255,width=w,joint='curve'); q.line([P(2,-.42,.46),P(2,.42,.46)],fill=255,width=w); q.line([P(2,0,-.16),P(2,0,-.54)],fill=255,width=w); q.line([P(2,-.26,-.56),P(2,.26,-.56)],fill=255,width=w)
q.line([P(2,-.36+.036*i,.27+.03*np.sin(i*1.25)) for i in range(21)],fill=255,width=w-8,joint='curve')
m=m.resize((768,256),Image.LANCZOS); gl=m.filter(ImageFilter.GaussianBlur(4)); o=np.clip(np.asarray(m).astype(float)+.5*np.asarray(gl).astype(float),0,255).astype(np.uint8); Image.merge('RGB',[Image.fromarray(o)]*3).save(A+'Fx/signs.png')
a=Image.new('RGB',(1100,1075)); a.paste(Image.open('out/new/tomorrow.jpg'),(0,0)); a.paste(Image.open(A+'Fx/seal.png').resize((330,330)),(770,0)); a.paste(Image.open(A+'Fx/signs.png').resize((330,110)),(770,340)); a.save('out/new/page_seal.jpg',quality=90)
