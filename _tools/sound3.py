"""Sounds of the thing in the dark, the shield and the old ward, made by calculation. Run on its own; does not touch the other sounds."""
import re,numpy as np
src=open('C:/Users/addu3/Desktop/wizworld/_tools/sound.py',encoding='utf8').read(); exec(src[:src.index('# ---- drops of water')]); rng=np.random.default_rng(417)
def curve(d,v): return np.interp(T(d),np.linspace(0,d,len(v)),v)
def throat(d,f,amps,rough=.35,forms=((180,1),(420,.8),(900,.45),(1700,.18)),breath=.3,drive=2.2,shake=24):
    """a big animal's voice: pulses of the vocal folds, uneven on purpose, through the hollows of throat and mouth"""
    t=T(d); w=curve(d,f)*(1+rough*.10*lp(noise(d),18)*sr**.5/90+rough*.06*np.sin(2*np.pi*shake*t+3*lp(noise(d),4)*40)); ph=np.cumsum(w)/sr; y=0
    saw=2*(ph%1)-1; sub=2*((ph*.5+.13)%1)-1; y=saw*.8+sub*.7*rough*2; y*=1+rough*.9*np.sin(2*np.pi*shake*t+2*np.sin(2*np.pi*3.1*t)); y+=breath*noise(d)*(.5+.5*np.abs(saw)); o=np.zeros_like(y)
    for fc,g in forms: k=curve(d,[.8,1.12,1.05,.86]); o+=g*bp(y,fc*.72,fc*1.35,2)
    o=o/np.abs(o).max(); o=np.tanh(o*drive)*curve(d,amps); return o/np.abs(o).max()
def stones(b,a,z,n,g,lo=250,hi=1800):
    for i in range(n): q=noise(.35); put(b,bp(q,rng.uniform(lo,lo*1.6),rng.uniform(hi*.7,hi*1.4))*np.exp(-T(.35)/rng.uniform(.012,.05)),rng.uniform(a,z),rng.uniform(.3,1)*g)
def buf(d): return np.zeros(int(d*sr))
# ---- growl: low, rolling, close to the ground
for i,(f,d) in enumerate([([46,52,50,42,38],2.2),([40,47,55,48,36],2.7),([52,58,49,44,40],1.9)]):
    b=buf(d+.8); put(b,throat(d,f,[0,.6,1,.8,.35,0],rough=.75,forms=((120,1),(260,.9),(560,.42),(1100,.12)),breath=.22,drive=1.8,shake=21+i*2),0,1); r=lp(noise(d),70,3); put(b,r/np.abs(r).max()*curve(d,[0,1,.7,0]),0,.5); save(f'beast_growl_{i+1}',room(b,1.6,.18,3200),.85,.4)
# ---- roar: rises, tears, falls away, with stone grinding in it
for i,(f,d) in enumerate([([62,104,128,122,96,58],2.5),([70,118,136,110,84,50],2.8)]):
    b=buf(d+2.2); put(b,throat(d,f,[0,.75,1,1,.8,.4,0],rough=.95,forms=((210,1),(480,1.0),(1050,.75),(2100,.38),(3300,.14)),breath=.55,drive=3.4,shake=31+4*i),0,1); put(b,throat(d*.96,[x*.5 for x in f],[0,.8,1,.9,.5,0],rough=.7,forms=((95,1),(210,.8)),breath=.1,drive=2,shake=17),.02,.75)
    g=bp(noise(d),300,2400)*(.5+.5*np.abs(lp(noise(d),14)*30)); put(b,g/np.abs(g).max()*curve(d,[0,.6,1,.6,0]),0,.30); stones(b,.3,d,16,.10); save(f'beast_roar_{i+1}',room(b,3.2,.34,4200),.95,1.0)
# ---- step: half a ton of stone set down with care
for i in range(4):
    b=buf(1.1); u=T(.6); f0=rng.uniform(46,58); put(b,np.sin(2*np.pi*np.cumsum(f0*(1+1.3*np.exp(-u/.022)))/sr)*np.exp(-u/.13),0,1); q=noise(.30); put(b,lp(q,420)*np.exp(-T(.30)/.030)*2.2,0,.55); stones(b,.0,.05,3,.32,300,1500); stones(b,.06,.42,7,.10,700,3800); save(f'beast_step_{i+1}',room(b,1.1,.14,3000),.85,.2)
# ---- the shield rises: a warm chord that opens like glass being rubbed
d=2.6; b=buf(d+1.6); t=T(d)
for k,(f0,g) in enumerate([(146.8,1),(220.0,.8),(293.7,.75),(370.0,.5),(440.0,.45),(587.3,.32),(880.0,.18)]):
    on=.05+.07*k; e=np.clip((t-on)/.35,0,1)**1.5*np.exp(-np.clip(t-on-.4,0,9)/(.9-.05*k)); vib=1+.0025*np.sin(2*np.pi*(4.6+.2*k)*t); ph=2*np.pi*np.cumsum(f0*vib*(1-.10*np.exp(-t/.10)))/sr; put(b,(np.sin(ph)+.35*np.sin(2.004*ph)+.12*np.sin(3.01*ph))*e,0,g*.32)
w=whoosh(.9,300,2400); w=w if w.ndim==1 else w.mean(1); put(b,w/np.abs(w).max(),0,.35); u=T(.8); put(b,np.sin(2*np.pi*np.cumsum(70*(1+1.6*np.exp(-u/.05)))/sr)*np.exp(-u/.22),.10,.55); save('shield_up',room(b,2.4,.32,6000),.85,.8)
# ---- a blow on the shield: a deep drum with the same chord shaken out of it
for i in range(3):
    b=buf(3.0); u=T(1.2); put(b,np.sin(2*np.pi*np.cumsum((44+4*i)*(1+2.4*np.exp(-u/.030)))/sr)*np.exp(-u/.26),0,1); q=noise(.25); put(b,bp(q,180,2600)*np.exp(-T(.25)/.022),0,.55)
    for k,f0 in enumerate([293.7,370.0,440.0,587.3,740.0,1174.7,1480]): v=T(2.2); fm=f0*(1+rng.uniform(-.006,.006)); put(b,np.sin(2*np.pi*np.cumsum(fm*(1+.012*np.exp(-v/.08)*np.sin(2*np.pi*27*v)))/sr)*np.exp(-v/(.75-.07*k)),.004*k,.17/(1+.3*k))
    save(f'shield_hit_{i+1}',room(b,2.6,.30,5200),.92,.6)
# ---- the rings of the ward start to turn: stone on stone, gathering speed, and a tone that climbs out of it
d=4.6; b=buf(d+1.8); t=T(d); g=bp(noise(d),70,520,2)*(.55+.45*np.sin(2*np.pi*np.cumsum(curve(d,[2.2,4,7,10,11]))/sr))*curve(d,[0,1,.9,.7,.35,0]); put(b,g/np.abs(g).max(),0,.75); g2=bp(noise(d),700,3000)*(np.maximum(0,np.sin(2*np.pi*np.cumsum(curve(d,[4.4,8,14,20,22]))/sr))**3)*curve(d,[0,.8,1,.5,0]); put(b,g2/np.abs(g2).max(),0,.16)
for k,(f0,g) in enumerate([(73.4,1),(110,.9),(146.8,.85),(220,.7),(293.7,.6),(440,.4),(587.3,.28)]): on=.35+.33*k; e=np.clip((t-on)/.9,0,1)**2*np.clip((d-t)/1.6,0,1); ph=2*np.pi*f0*t; put(b,(np.sin(ph+.3*np.sin(2*np.pi*5*t))+.3*np.sin(2.003*ph))*e,0,g*.20)
stones(b,.05,1.6,14,.14); save('ward_turn',room(b,2.8,.30,5000),.9,1.2)
# ---- the barrier stands: a soft steady hum that never repeats audibly (the ends are joined by the sound importer)
d=14.0; t=T(d); y=0
for k,(f0,g) in enumerate([(73.4,.9),(110.0,.8),(146.8,.6),(220.2,.45),(293.4,.30),(440.6,.16)]): y=y+g*np.sin(2*np.pi*f0*t+k)*(.72+.28*np.sin(2*np.pi*(.11+.037*k)*t+k*1.7))
a=bp(noise(d),500,2600)*(.5+.5*np.sin(2*np.pi*.21*t)); y=y+a/np.abs(a).max()*.10; save('loop_ward',room(y,1.8,.25,4000)[:int(d*sr)],.7,.02)
