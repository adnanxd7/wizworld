import sys; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools/toon')
from people import *
wipe(); M=look(); setup(1280,720,48); world(); sun((.6,.75,-.55),(1,.86,.66),4.2); sun((-.8,-.5,-.1),(.45,.55,1),1.6); lamp((.5,-3.2,1.2),(1,.93,.85),70,1.2)
a=person(M,'A'); a['root'].location=(-.72,0,0); arm(a,-1,(-.86,-.1,-.62),(-.62,-.60,-.30),fist=0); arm(a,1,(.80,-.1,-.62),(.55,-.58,-.32),fist=0); feel(a,1.0,1,.0,.0,(0,.05),.05,-.30); a['head'].rotation_euler=(0,.05,-.1)
b=person(M,'B'); b['root'].location=(.80,0,0); arm(b,-1,(-1.0,-.2,-.62),(-.72,-.72,-.15),wand=1); arm(b,1,(1.0,-.05,-.72),(.72,-.45,-.86)); feel(b,.35,.85,.30,.15,(0,0),-.03,.32); b['head'].rotation_euler=(0,0,.12)
c=camera(); aim(c,(0,-5.4,.55),(0,0,.12)); c.data.lens=58; import time; t=time.time(); shot('people.jpg'); print('TIME',round(time.time()-t,1)); t=time.time(); shot('people.jpg'); print('AGAIN',round(time.time()-t,1))
