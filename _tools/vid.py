# pictures from a recording: vid.py FILE OUTSTEM EVERY [FROM TO COLS WIDTH] -> contact sheets with times
import sys,os; sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'pylib'))
import av; from PIL import Image,ImageDraw
f,out,ev=sys.argv[1],sys.argv[2],float(sys.argv[3]); a=float(sys.argv[4]) if len(sys.argv)>4 else 0; b=float(sys.argv[5]) if len(sys.argv)>5 else 1e9; cols=int(sys.argv[6]) if len(sys.argv)>6 else 5; W=int(sys.argv[7]) if len(sys.argv)>7 else 400
c=av.open(f); s=c.streams.video[0]; s.thread_type='AUTO'; d=float(c.duration or 0)/1e6; print('length %.1f s, %dx%d, %.1f a second, sound %d'%(d,s.width,s.height,float(s.average_rate or 0),len(c.streams.audio)))
ims=[]; nx=a
if a>0: c.seek(int(a*1e6))
for fr in c.decode(s):
    t=fr.time
    if t is None or t<nx-.01: continue
    if t>b: break
    im=fr.to_image(); im=im.resize((W,int(im.height*W/im.width))); ImageDraw.Draw(im).text((5,3),'%d:%04.1f'%(t//60,t%60),fill=(255,255,0)); ims.append(im); nx=t+ev
n=cols*6
for k in range(0,len(ims),n):
    g=ims[k:k+n]; h=g[0].height; S=Image.new('RGB',(cols*W,((len(g)+cols-1)//cols)*h)); [S.paste(i,((j%cols)*W,(j//cols)*h)) for j,i in enumerate(g)]; S.save('%s_%d.jpg'%(out,k//n),quality=86); print('%s_%d.jpg'%(out,k//n),len(g))
