"""The academy as it is seen from far away: terraces, halls and towers on a mountain, and the great stone ring that stands above them. Blender, Unity closed. y up, metres."""
import sys; sys.path.insert(0,"C:/Users/addu3/Desktop/wizworld/_tools")
from masonry import *
from peek import peek
LOOK='look' in sys.argv; t0=time.time(); seed(9); S_,R_,W_='Far/Stone','Far/Roof','Far/Window'; b=Build()
def win(c,n,w,h):
    n=np.array(n,float); r=np.cross([0,1,0],n); c=np.array(c,float)+n*.06; b.quad(c-r*w-np.array([0,h,0]),c-r*w+np.array([0,h,0]),c+r*w+np.array([0,h,0]),c+r*w-np.array([0,h,0]),W_)
def tower(x,z,y,r,h,seg=14,roof=1.0,lit=.55):
    turn(b,[(r*1.25,-6),(r*1.22,0),(r*1.08,h*.05),(r,h*.07),(r,h*.52),(r*1.05,h*.53),(r*1.05,h*.55),(r*.97,h*.56),(r*.97,h*.86),(r*1.16,h*.90),(r*1.16,h*.96),(r*.9,h*.96),(r*.9,h*.93),(0,h*.93)],(x,y,z),S_,seg)
    if roof: turn(b,[(r*1.12,h*.95),(r*.70,h*.95+r*1.5*roof),(r*.30,h*.95+r*3.2*roof),(r*.05,h*.95+r*4.9*roof),(0,h*.95+r*5.0*roof)],(x,y,z),R_,seg)
    for lv in np.arange(.16,.86,max(.085,4.2/h)):
        for k in range(6):
            if U(0,1)<lit: a=k*PI/3+lv*5; win((x+math.cos(a)*r*1.0,y+h*lv,z+math.sin(a)*r*1.0),(math.cos(a),0,math.sin(a)),.24+.02*r,.75)
PI=math.pi
def hall(x,z,y,w,l,h,ang=0,lit=.8):
    k=b.mark(); n=max(3,int(l/4.5)); b.block(-w/2,w/2,-8,h,-l/2,l/2,S_,back=True,bev=.12,chips=0,cell=3,wob=0,out=0); rh=w*.72
    for s in (-1,1):
        e=.5; q=[(s*(w/2+e),h-.35,-l/2-e),(0,h+rh,-l/2-e),(0,h+rh,l/2+e),(s*(w/2+e),h-.35,l/2+e)]; b.quad(*(q if s<0 else q[::-1]),R_)
        for i in range(n+1): zz=-l/2+l*i/n; b.block(s*(w/2+.7)-.7,s*(w/2+.7)+.7,-8,h*.80,zz-.45,zz+.45,S_,back=True,bev=.1,chips=0,cell=3,wob=0,out=0)
        for i in range(n):
            zz=-l/2+l*(i+.5)/n
            if U(0,1)<lit: win((s*w/2,h*.52,zz),(s,0,0),.62,h*.24)
        ez=s*l/2; tri_=[(-w/2,h,ez),(0,h+rh-.1,ez),(w/2,h,ez)]; b.add(tri_,[[0,1,2]] if s<0 else [[0,2,1]],S_); win((0,h*.62,ez),(0,0,s),1.0,h*.26)
    b.move(k,rotm(0,ang,0),(x,y,z))
def torus(c,R,r,seg=48,m=10,blocks=16):
    """the great ring, cut into stones"""
    V=[];T=[]
    for i in range(seg+1):
        a=2*PI*i/seg; f=(i*blocks/seg)%1; g=.95 if min(f,1-f)<.02 else 1
        for j in range(m): t=2*PI*j/m; sq=1/max(abs(math.cos(t)),abs(math.sin(t)))**.55; q=R+r*g*math.cos(t)*sq; V.append((c[0]+q*math.cos(a),c[1]+q*math.sin(a),c[2]+r*g*math.sin(t)*sq*.8))
    for i in range(seg):
        for j in range(m): p,q=i*m+j,i*m+(j+1)%m; T+=[[p,q,q+m],[p,q+m,p+m]]
    b.add(V,np.array(T)[:,[0,2,1]],S_)
# ------- terraces
for x0,x1,y,z0,z1 in ((-62,62,0,-34,30),(-44,46,9,-26,30),(-26,28,20,-16,28)):
    b.block(x0,x1,y-26,y,z0,z1,S_,back=True,bev=.4,chips=0,cell=6,wob=0,out=0)
    for x in np.arange(x0+2,x1,6.2): b.block(x-.8,x+.8,y-26,y-.8,z0-1.6,z0+.4,S_,back=True,bev=.15,chips=0,cell=6,wob=0,out=0)
    for x in np.arange(x0+1,x1,2.4): b.block(x-.7,x+.7,y,y+1.3,z0,z0+.8,S_,back=True,bev=.08,chips=0,cell=3,wob=0,out=0)
hall(0,6,20,17,40,17); hall(-31,2,9,12,34,12,8); hall(33,4,9,13,30,13,-7); hall(-8,-20,9,9,24,9,90); hall(44,-16,0,9,26,9,90); hall(-48,-12,0,10,30,9,4)
for x,z,y,r,h in ((-13,-12,20,3.6,46),(13,-12,20,3.6,46),(-22,24,20,4.6,38),(23,24,20,4.2,33),(-42,-22,9,3.4,27),(43,-22,9,3.8,31),(-60,-32,0,3.6,20),(60,-32,0,3.6,22),(-20,-30,0,2.6,24),(16,-30,0,2.6,21),(-60,26,0,4.2,30),(60,24,0,4.4,34),(30,-24,9,2.4,22),(-30,-24,9,2.2,17)): tower(x,z,y,r,h)
torus((0,82,-12),14.5,2.1); torus((0,82,-12),10.4,.55,40,8,8)
for s in (-1,1): b.block(s*13-1.4,s*13+1.4,60,76,-13.6,-10.4,S_,back=True,bev=.2,chips=0,cell=4,wob=0,out=0)
V=np.concatenate(b.V); print('academy tris',sum(len(q) for q in b.T),V.min(0),V.max(0),'%.0fs'%(time.time()-t0))
if LOOK: peek([(V,np.concatenate(b.T))],[((-120,60,-260),(0,38,0),34),((10,26,-150),(0,44,0),50)],'C:/Users/addu3/Desktop/wizworld/_tools/out/acad',samples=12); sys.exit()
b.bake('academy',ao=14,rays=14,moss=.3,ground=None); save('academy',b.pieces); print('all %.0fs'%(time.time()-t0))
