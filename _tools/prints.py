"""The mark of a heavy paw in old dust: .5 changes nothing, darker is bare damp stone, lighter is dust pushed up at the edge. Toes point up."""
import math
import numpy as np
from PIL import Image,ImageDraw
from scipy.ndimage import gaussian_filter
N=512; S=3; M=N*S; im=Image.new('L',(M,M),0); D=ImageDraw.Draw(im)
def P(u,v): return (M/2+u*M*.40,M/2-v*M*.40)
def blob(cu,cv,ru,rv,a=0,p=2.2,v=255):
    q=[]
    for i in range(64):
        t=2*math.pi*i/64; c,s=math.cos(t),math.sin(t); x=ru*math.copysign(abs(c)**(2/p),c); y=rv*math.copysign(abs(s)**(2/p),s); q.append(P(cu+x*math.cos(a)-y*math.sin(a),cv+x*math.sin(a)+y*math.cos(a)))
    D.polygon(q,fill=v)
# the heel: three lobes run together, flat in front
blob(0,-.28,.46,.30,0,2.6); blob(-.30,-.47,.20,.20); blob(.30,-.47,.20,.20); blob(0,-.52,.21,.19); blob(0,-.05,.26,.17)
# four toes and their claws
for u,v,a,k in ((-.62,.10,.50,.92),(-.235,.42,.14,1.04),(.235,.42,-.14,1.04),(.62,.10,-.50,.92)):
    blob(u,v,.145*k,.225*k,a,2.3); d=(-math.sin(a),math.cos(a)); n=(math.cos(a),math.sin(a)); b=(u+d[0]*.29*k,v+d[1]*.29*k); t=(u+d[0]*.50*k,v+d[1]*.50*k); D.polygon([P(b[0]-n[0]*.045,b[1]-n[1]*.045),P(b[0]+n[0]*.045,b[1]+n[1]*.045),P(*t)],fill=255)
a=np.asarray(im.resize((N,N),Image.LANCZOS),np.float32)/255; r=np.random.default_rng(3); n=lambda s: (lambda x:(x-x.mean())/x.std())(gaussian_filter(r.standard_normal((N,N)),s,mode='wrap'))
soft=gaussian_filter(a,3.2); inside=np.clip((soft+n(5)*.07+n(2)*.035-.42)*5,0,1); wide=gaussian_filter(inside,9); rim=np.clip(wide*2.1,0,1)*(1-inside); rim=rim*np.clip(.62+n(7)*.42,0,1)
grit=np.clip((n(1.6)-1.9)*.9,0,1)*np.clip(gaussian_filter(inside,26)*3,0,1)*(1-inside)            # crumbs thrown around it
v=.5-inside*(.375+.045*n(11).clip(-1,1)+.025*n(3).clip(-1,1))+rim*.19+grit*.09; y,x=np.mgrid[0:N,0:N]; edge=np.clip(np.minimum(np.minimum(x,y),np.minimum(N-1-x,N-1-y))/22,0,1); v=.5+(v-.5)*edge
Image.fromarray((np.clip(v,0,1)*255).round().astype(np.uint8)).save('C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Fx/print_data.png'); Image.fromarray((np.clip(v,0,1)*255).round().astype(np.uint8)).save('C:/Users/addu3/Desktop/wizworld/_tools/out/print.png'); print('print',v.min().round(2),v.max().round(2))
