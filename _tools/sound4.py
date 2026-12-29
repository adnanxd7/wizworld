"""Sounds of the flight, the dragon and the crash, made by calculation. Run on its own; does not touch the other sounds."""
import re,numpy as np
src=open('C:/Users/addu3/Desktop/wizworld/_tools/sound3.py',encoding='utf8').read(); exec(src[:src.index('# ---- growl: low')]); rng=np.random.default_rng(925)
def norm(x): return x/np.abs(x).max()
def mono(x): return x if x.ndim==1 else x.mean(1)
# ---- air rushing past: a broad roar whose colour drifts, whistling round edges now and then
d=16.0; t=T(d); y=np.zeros((len(t),2))
for c in (0,1):
    a=lp(noise(d),420,2); a=norm(a); b=bp(noise(d),380,1500); b=norm(b); g=1+.45*norm(lp(noise(d),.7)); g2=np.clip(.5+.8*norm(lp(noise(d),1.1)),0,2); w=bp(noise(d),1500,3800); w=norm(w); g3=np.clip(norm(lp(noise(d),.9)),0,1)**2; y[:,c]=a*.85*g+b*.42*g2+w*.16*g3
f=int(1.5*sr); z=y[:-f].copy(); u=np.linspace(0,1,f)[:,None]; z[:f]=z[:f]*np.sqrt(u)+y[-f:]*np.sqrt(1-u); save('loop_flight',z,.75,0)
# ---- the carriage itself: planks that work against each other, a chain, leather
d=13.0; b=buf(d); 
for i in range(30):
    at=rng.uniform(0,d-1.1); q=rng.uniform(.18,.7); tt=T(q); f=rng.uniform(150,420)*(1+rng.uniform(-.25,.4)*tt/q); pulse=(np.sin(2*np.pi*np.cumsum(np.full(len(tt),rng.uniform(34,75))*(1+.4*np.sin(2*np.pi*rng.uniform(1,3)*tt)))/sr)>.93)*1.0; cr=norm(bp(pulse+.02*noise(q),max(f.min()*.8,60),f.max()*3.2)+1e-9)*np.hanning(len(tt)); put(b,cr,at,rng.uniform(.10,.42))
for i in range(38): at=rng.uniform(0,d-.5); f=rng.uniform(1900,4600); v=T(.16); put(b,np.sin(2*np.pi*f*v)*np.exp(-v/.03)+.5*np.sin(2*np.pi*f*1.51*v)*np.exp(-v/.02),at,rng.uniform(.015,.06))
for i in range(18): at=i*.70+rng.uniform(-.05,.05); put(b,mono(whoosh(.62,160,420,1.0,(.45,1.3))),max(at,0),.30)
save('loop_coach',room(b,.35,.16,3000),.7,0)
# ---- a dragon's wing: a wall of air pushed down, with leather snapping tight in it
for i in range(3):
    b=buf(2.0); t1=T(1.05); put(b,norm(lp(noise(1.05),130+15*i,3))*np.sin(np.pi*np.clip(t1/1.05,0,1))**1.6,0,1.0); put(b,mono(whoosh(1.0,150,760,.9,(.55,1.4))),.05,.75); v=T(.12); put(b,norm(bp(noise(.12),300,2400))*np.exp(-v/.022),.46+.03*i,.30); u=T(.5); put(b,np.sin(2*np.pi*np.cumsum(38*(1+.8*np.exp(-u/.07)))/sr)*np.exp(-u/.16),.42,.7); save('dragon_wing_%d'%(i+1),room(b,1.5,.18,3500),.85,.3)
# ---- its voice: larger than the thing below, with a scream on top
for i,(f,d) in enumerate([([78,150,196,188,150,92,64],3.1),([90,170,214,176,190,120,70],3.4)]):
    b=buf(d+3.0); put(b,throat(d,f,[0,.8,1,1,.9,.45,0],rough=.85,forms=((260,1),(640,1.0),(1400,.85),(2700,.5),(4200,.22)),breath=.6,drive=3.8,shake=36+5*i),0,1); put(b,throat(d*.98,[x*.5 for x in f],[0,.9,1,.9,.6,.2,0],rough=.8,forms=((110,1),(240,.8)),breath=.12,drive=2.2,shake=19),.01,.85)
    s=T(d*.8); g=curve(d*.8,[620,1150,1320,1180,760]); sc=np.sin(2*np.pi*np.cumsum(g*(1+.05*lp(noise(d*.8),60)*6))/sr)*(.6+.4*np.sin(2*np.pi*41*s)); put(b,norm(sc)*curve(d*.8,[0,.7,1,.6,0]),.12,.20); save('dragon_roar_%d'%(i+1),room(b,4.2,.36,4600),.95,1.0)
d=3.6; b=buf(d+4.5); put(b,throat(d,[60,104,132,118,84,56],[0,.6,1,.8,.4,0],rough=.6,forms=((180,1),(420,.7),(820,.3)),breath=.3,drive=2.0,shake=27),0,1); q=room(b,5.5,.62,1500); save('dragon_far',lp(q,900),.8,1.5)
# ---- timber gives way
b=buf(3.2); u=T(.5); put(b,np.sin(2*np.pi*np.cumsum(52*(1+2*np.exp(-u/.03)))/sr)*np.exp(-u/.13),0,1); put(b,norm(bp(noise(.3),200,3200))*np.exp(-T(.3)/.035),0,.8)
for i in range(46): at=abs(rng.normal(0,.33)); q=rng.uniform(.03,.12); v=T(q); f=rng.uniform(260,1500); put(b,(norm(bp(noise(q),f*.7,f*2.2))+.6*np.sin(2*np.pi*f*v))*np.exp(-v/rng.uniform(.006,.030)),at,rng.uniform(.12,.65)*np.exp(-at/.7))
for i in range(12): f=rng.uniform(1300,3800); v=T(.5); put(b,np.sin(2*np.pi*f*v)*np.exp(-v/.11),rng.uniform(.02,.7),.07)
save('coach_break',room(b,1.0,.18,5200),.95,.4)
# ---- the mountainside: impact, wood and stone, then a long slide
d=6.4; b=buf(d); u=T(1.6); put(b,np.sin(2*np.pi*np.cumsum(33*(1+2.6*np.exp(-u/.045)))/sr)*np.exp(-u/.42),0,1.25); put(b,norm(lp(noise(1.1),700))*np.exp(-T(1.1)/.16),0,1.0); put(b,norm(bp(noise(.4),700,5000))*np.exp(-T(.4)/.05),0,.6)
for i in range(110): at=abs(rng.normal(0,.9)); q=rng.uniform(.03,.14); v=T(q); f=rng.uniform(180,1500); put(b,(norm(bp(noise(q),f*.7,f*2.4))+.5*np.sin(2*np.pi*f*v))*np.exp(-v/rng.uniform(.006,.035)),at,rng.uniform(.08,.5)*np.exp(-at/1.3))
g=norm(lp(noise(5),260))*curve(5,[0,1,.8,.5,.3,.12,0]); put(b,g,.25,.75); stones(b,.2,5.2,150,.22,180,2200); save('crash',room(b,2.8,.24,4200),.97,1.2)
# ---- afterwards: wind far above, small stones that still fall, a wheel that turns slower and slower
d=9.0; b=buf(d); w=norm(bp(noise(d),160,620))*(.5+.5*norm(lp(noise(d),.5)))*curve(d,[0,.7,1,.9,.8,.6,0]); put(b,w,0,.34); stones(b,.2,7.5,30,.36,300,2600); at=.4; gap=.16
while at<6.5: v=T(.09); put(b,norm(bp(noise(.09),500,1900))*np.exp(-v/.012),at,.20*np.exp(-at/5)); at+=gap; gap*=1.13
save('wreck_settle',room(b,2.6,.34,3600),.75,1.5)
# ---- a few large birds, far enough away to be lonely
b=buf(5.5)
for k,at in enumerate((.1,.75,1.9,2.5,3.6)):
    q=rng.uniform(.34,.5); v=T(q); f=curve(q,[1250,1720,1560,1120])*rng.uniform(.9,1.1); ph=2*np.pi*np.cumsum(f*(1+.012*np.sin(2*np.pi*29*v)))/sr; put(b,(np.sin(ph)+.45*np.sin(2*ph)+.25*np.sin(3*ph)+.12*noise(q))*np.sin(np.pi*v/q)**.7,at,rng.uniform(.25,1))
save('birds',room(b,3.4,.5,4200),.5,1.0)
