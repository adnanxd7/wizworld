# The Morning Lantern: page picture and the folded-open sheet -> Art/Tex/newspaper_c.jpg, Art/Models/paper.amesh
import os; import numpy as np; from PIL import Image,ImageDraw,ImageFont,ImageFilter; import amesh
R='C:/Users/addu3/Desktop/wizworld/'; A=os.environ.get('OUT') or R+'WizWorld/Assets/Academy/Art/'; P,Q=1024,1448; INK=(38,32,28)
def fo(n,s,w=None):
    f=ImageFont.truetype(R+'_downloads/fonts/'+n+'.ttf',s)
    if w: f.set_variation_by_axes([w])
    return f
rng=np.random.default_rng(4); n=np.asarray(Image.fromarray((rng.random((46,64))*255).astype(np.uint8)).resize((2*P,Q),Image.BICUBIC)).astype(float)/255; fine=rng.random((Q,2*P))
im=Image.fromarray(np.clip(np.array([214,200,170])[None,None]*(.95+.05*n+.05*fine)[...,None],0,255).astype(np.uint8)); d=ImageDraw.Draw(im)
def mid(x,y,t,f): d.text((x-d.textlength(t,font=f)/2,y),t,font=f,fill=INK)
def cols(x0,y,w,h,k,text,size=21,head=None):
    f=fo('AlegreyaSans-Medium',size); g=20; cw=(w-g*(k-1))/k; ws=text.split(); i=0
    for c in range(k):
        x=x0+c*(cw+g); yy=y
        if c: d.line((x-g/2,y,x-g/2,y+h),fill=(110,98,84),width=1)
        while yy<y+h-size:
            l=[]
            while d.textlength(' '.join(l+[ws[i%len(ws)]]),font=f)<cw: l.append(ws[i%len(ws)]); i+=1
            e=(cw-sum(d.textlength(q,font=f) for q in l))/max(len(l)-1,1); xx=x
            for q in l: d.text((xx,yy),q,font=f,fill=INK); xx+=d.textlength(q,font=f)+e
            yy+=size*1.12
NEWS="Shepherds from three villages below the North Pass say a great winged shadow crossed the moon on Tuesday night. All three accounts agree on the size, the hour and the sound. Windows shook in Harrow Fell. Sheep would not leave the barns. The council has asked travellers to stay calm and has called the matter a story for children. Mrs. Orla Finch, who keeps the inn at the pass, does not agree. It was not hunting, she said. It went back and forth along the ridge, slowly, like somebody who has lost a key. No one was hurt. Carriages to the academy will fly as usual this week, weather permitting. Readers who saw anything are asked to write to this paper before Friday. "
MORE="The winter market opens on Saturday beside the clock tower. Lamp oil is dearer again. The river ferry will not run while the ice holds. Found near the old mill, one brown glove, left hand. A reading of the northern poems will be held at the library, and hot cider will be served. The bridge at Low Arden is mended at last, and the mayor crossed it first, twice. Lessons in lettering for all ages. The bakery thanks its patient customers and promises that the ovens are warm again. "
x=P                                                                          # right half: the front page
mid(x+P/2,40,'The Morning Lantern',fo('Cinzel',72,800)); d.line((x+50,150,x+P-50,150),fill=INK,width=4); f=fo('AlegreyaSans-Medium',23); d.text((x+54,158),'No. 4,218',font=f,fill=INK); mid(x+P/2,153,'THURSDAY, 12TH JANUARY',fo('Cinzel',27,800)); d.text((x+P-54-d.textlength('Two pence',font=f),158),'Two pence',font=f,fill=INK); d.line((x+50,192,x+P-50,192),fill=INK,width=2)
mid(x+P/2,208,'DRAGON OVER',fo('Cinzel',104,900)); mid(x+P/2,314,'THE NORTH PASS',fo('Cinzel',94,900)); mid(x+P/2,432,'Three villages saw it. Council: "A story for children."',fo('AlegreyaSans-Italic',36))
s=Image.open(R+'_tools/web/page/paper_engraving.jpg').convert('L'); W,H=s.size; z=np.asarray(s).astype(float).copy(); X0,X1,Y0,Y1=int(W*.44),int(W*.575),int(H*.455),int(H*.60); t=np.linspace(0,1,X1-X0)[None]; e0=z[Y0:Y1,X0-9:X0].mean(1,keepdims=True); e1=z[Y0:Y1,X1:X1+9].mean(1,keepdims=True); z[Y0:Y1,X0:X1]=e0*(1-t)+e1*t; s=Image.fromarray(z.astype(np.uint8)); c=s.crop((int(W*.40),int(H*.20),int(W*.78),int(H*.62))).resize((P-100,560),Image.LANCZOS); g=np.asarray(c).astype(float)/255; g=np.clip((g-np.percentile(g,2))/(np.percentile(g,98)-np.percentile(g,2)),0,1)
yy,xx=np.mgrid[0:560,0:P-100]; ln=.5+.5*np.sin((yy+.25*xx+14*g)*2*np.pi/6.5); a=np.clip((g*1.15+.02-ln*.75)*3+.35,0,1); b=np.asarray(im).astype(float).copy(); k=b[490:1050,x+50:x+P-50]; b[490:1050,x+50:x+P-50]=k*a[...,None]+np.array(INK)*(1-a[...,None]); im=Image.fromarray(b.astype(np.uint8)); d=ImageDraw.Draw(im); d.rectangle((x+50,490,x+P-50,1050),outline=INK,width=3)
mid(x+P/2,1056,'Drawn from the account of a witness at Harrow Fell',fo('AlegreyaSans-Italic',23)); cols(x+50,1096,P-100,310,3,NEWS)
mid(P/2,44,'Town and Country',fo('Cinzel',50,700)); d.line((50,116,P-50,116),fill=INK,width=3); cols(50,130,P-100,520,3,MORE); d.line((50,668,P-50,668),fill=INK,width=2); mid(P/2,684,'Is the old magic truly gone?',fo('Cinzel',42,700)); cols(50,748,P-100,390,3,"Nobody living has seen it. Our grandparents spoke of a light in the stones that only a few could see, and of halls that opened for them alone. Scholars say it faded long ago. Others say it is only waiting for someone who can look. "+MORE); d.rectangle((50,1160,P-50,1406),outline=INK,width=4); mid(P/2,1180,"Finch's Inn",fo('Cinzel',56,800)); mid(P/2,1256,'Warm beds, thick walls, soup at every hour',fo('AlegreyaSans-Italic',36)); mid(P/2,1312,'at the foot of the North Pass',fo('AlegreyaSans-Regular',32))
im=im.filter(ImageFilter.GaussianBlur(.5)); im.save(A+'Tex/newspaper_c.jpg',quality=93); im.resize((1024,724)).save('out/paper.jpg',quality=88)
# the sheet: held open towards the reader at +z; the front page is on the far side (seen from outside), the inner pages face the reader
wd,ht,NX,NY=.60,.425,28,12; V=[];U=[];F=[]
def grid(side):
    b=len(V)
    for j in range(NY+1):
        for i in range(NX+1):
            u=i/NX; v=j/NY; x=(u-.5)*wd; q=abs(u-.5)*2; z=.085*q**1.35-.010*np.sin(q*9+v*3)*q-.028*(1-v)**2*(1-q)+.010*np.sin(v*5+u*4)*v; V.append((x*(1-.06*q),(v-.5)*ht+.008*np.sin(u*11)*v,z)); U.append((1-u if side else u,v))
    for j in range(NY):
        for i in range(NX): a=b+j*(NX+1)+i; q=[(a,a+NX+1,a+NX+2),(a,a+NX+2,a+1)]; F.extend(t if not side else t[::-1] for t in q)
grid(0); grid(1); V=np.array(V); F=np.array(F); N=amesh.vnormals(V,F); U=np.array(U); C=np.tile([1,.05,0,.5],(len(V),1)).astype(np.float32)
print('front normals z',N[:len(N)//2,2].mean().round(2),'back',N[len(N)//2:,2].mean().round(2)); amesh.write(A+'Models/paper.amesh',[amesh.Piece('Paper',V,{'Paper':F},N=N,uv=U,C=C,rest=V)])
