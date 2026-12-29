import sys,time; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools/toon')
from people import *; import beast,coach as CO,sky
wipe(); t=time.time(); M=look(); setup(1280,720,40); world(); sun((.55,.70,-.45),(1,.80,.55),4.6); sun((-.7,-.6,-.15),(.50,.55,1),1.3); sky.stage()
c=CO.coach(); a=person(M,'A'); b=person(M,'B'); 
for r,x in((a,.70),(b,-.70)): r['root'].parent=c['root']; r['root'].location=(x,.20,.52); r['root'].scale=(.98,)*3
arm(a,-1,(-.80,-.3,-.62),(-.35,-.95,-.42)); arm(a,1,(.72,-.3,-.62),(.35,-.95,-.42)); feel(a,1.1,1,.0,.0,(0,.05),.06,-.35); arm(b,-1,(-.85,-.2,-.5),(-.55,-.75,-.05),wand=1); arm(b,1,(.72,-.05,-.72),(.45,-.75,-.60)); feel(b,.45,.9,.12,.12,(0,0),-.04,.34)
d=beast.dragon(); d['root'].location=(-3.4,13,3.4); d['root'].rotation_euler=(.05,.15,.18); d['root'].scale=(1.5,)*3; beast.fly(d,.55,(-.25,.1),(.3,.4),.65,claws=.9)
k=camera(); k.data.dof.use_dof=True; k.data.dof.focus_distance=7; k.data.dof.aperture_fstop=2.4; print('BUILD',round(time.time()-t,1)); k.data.lens=34; aim(k,(1.6,-7.4,.6),(-.35,0,1.0)); t=time.time(); shot('t1.jpg'); print('TIME',round(time.time()-t,1))
k.data.dof.focus_distance=9; d['root'].location=(0,0,0); d['root'].rotation_euler=(0,0,0); d['root'].scale=(1,)*3; c['root'].location=(0,0,-500); aim(k,(5.5,-9.5,1.5),(0,-.3,.6)); shot('t2.jpg')
