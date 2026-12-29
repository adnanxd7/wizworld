"""spells.py OUT : every magic sound without a single bell or chord: air, low weight, grit and stone. Replaces the older tuned ones."""
import sys,numpy as np
src=open('C:/Users/addu3/Desktop/wizworld/_tools/sound.py',encoding='utf8').read(); exec(src[:src.index('# ---- drops of water')]); O=sys.argv[1].rstrip('/')+'/'; rng=np.random.default_rng(2512)
s3=open('C:/Users/addu3/Desktop/wizworld/_tools/sound3.py',encoding='utf8').read()
def N(x): return x/np.abs(x).max()
def env(d,pts): t=np.linspace(0,1,int(d*sr)); return np.interp(t,[p[0] for p in pts],[p[1] for p in pts])
def thump(d,f,drop=2.0,fast=.03,die=.12): u=T(d); return np.sin(2*np.pi*np.cumsum(f*(1+drop*np.exp(-u/fast)))/sr)*np.exp(-u/die)*np.minimum(u/.002,1)
def grit(b,a,z,n,g,lo=900,hi=6000):
    for _ in range(n): q=rng.uniform(.004,.02); v=T(q); put(b,N(bp(noise(q+.004),lo,hi)[:len(v)])*np.exp(-v/(q*.3)),rng.uniform(a,z),g*rng.uniform(.2,1))
def swish(d,lo,peak,hi,at=.42,q=1.0):      # air cut by something fast: the colour rises to the moment it passes and falls behind it
    n=int(d*sr); k=int(n*at); x=noise(d); from scipy import signal as sg; f,t,Z=sg.stft(x,sr,nperseg=1024,noverlap=768); u=np.linspace(0,1,Z.shape[1]); c=np.where(u<at,lo*(peak/lo)**(u/at),peak*(hi/peak)**((u-at)/(1-at))); Z*=np.exp(-((np.log2(np.maximum(f,20))[:,None]-np.log2(c)[None])**2)*q*2); _,y=sg.istft(Z,sr,nperseg=1024,noverlap=768); y=np.resize(y,n); w=np.linspace(0,1,n); return N(y)*np.where(w<at,(w/at)**2.4,(1-(w-at)/(1-at))**1.9)
# the cast: a hard swoosh with weight under it
b=np.zeros(int(1.5*sr)); put(b,swish(.62,260,2600,420,.36,.8),0,1.0); put(b,swish(.50,900,6200,1400,.40,1.1),.02,.42); put(b,thump(.6,58,1.8,.05,.16),.17,.75); put(b,N(lp(noise(.7),240,3))*env(.7,[(0,0),(.25,1),(1,0)]),.10,.55); grit(b,.2,.6,26,.10); save('restora_cast',room(b,1.2,.16,4200),.9,.3)
b=np.zeros(int(1.2*sr)); put(b,swish(.44,420,3600,700,.34,.8),0,1.0); put(b,swish(.34,1500,7600,2400,.40,1.2),.02,.40); put(b,thump(.4,74,1.6,.04,.09),.11,.50); save('aperis_cast',room(b,1.0,.14,4800),.88,.25)
# where it lands: a dull crack in stone
for i in range(3):
    b=np.zeros(int(1.6*sr)); put(b,thump(.7,50+6*i,2.6,.025,.17),0,1); put(b,N(bp(noise(.30),160,2400))*np.exp(-T(.30)/.030),0,.75); put(b,N(bp(noise(.9),500,3800))*np.exp(-T(.9)/.20)*.5,.01,.30); grit(b,.03,.55,46,.28,500,4500); save('spell_hit_%d'%(i+1),room(b,1.3,.20,4200),.92,.3)
# choosing a spell: a flick of cloth
b=np.zeros(int(.35*sr)); put(b,swish(.18,900,3200,1200,.4,1.0),0,1); save('ui_spell',b,.4,.05)
# the lantern: a small flame catches; a small flame is put out
b=np.zeros(int(.8*sr)); put(b,N(bp(noise(.05),1200,5200))*np.exp(-T(.05)/.007),0,.5); put(b,N(lp(noise(.6),650))*env(.6,[(0,0),(.12,1),(.35,.5),(1,0)]),.04,.9); put(b,N(bp(noise(.5),1400,4200))*env(.5,[(0,0),(.1,1),(1,0)]),.04,.18); save('lantern_on',b,.6,.05)
b=np.zeros(int(.5*sr)); put(b,N(lp(noise(.3),900))*np.exp(-T(.3)/.05),.02,1); save('lantern_off',b,.5,.05)
# the shield rises: air drawn in, a heavy push outwards, a low electric tremble
d=2.4; b=np.zeros(int((d+1)*sr)); put(b,swish(.95,140,1500,260,.55,.7),0,.95); put(b,thump(1.2,42,2.2,.06,.34),.42,1.0); r=N(bp(noise(d),90,420))*(.55+.45*np.sin(2*np.pi*31*T(d)))*env(d,[(0,0),(.22,1),(.5,.45),(1,0)]); put(b,r,.2,.55); a=N(bp(noise(d),1800,5200))*env(d,[(0,0),(.2,1),(.45,.3),(1,0)]); put(b,a,.2,.12); save('shield_up',room(b,2.0,.24,3600),.88,.6)
# a blow on it
for i in range(3):
    b=np.zeros(int(2.4*sr)); put(b,thump(1.3,40+4*i,2.8,.03,.30),0,1.1); put(b,N(bp(noise(.35),120,1900))*np.exp(-T(.35)/.035),0,.8); r=N(bp(noise(1.4),140,760))*(.5+.5*np.sin(2*np.pi*(27+4*i)*T(1.4)))*np.exp(-T(1.4)/.36); put(b,r,.02,.55); grit(b,.02,.7,40,.16,1200,6500); save('shield_hit_%d'%(i+1),room(b,2.2,.26,3800),.94,.5)
# the crystals: only a breath of air
d=10.0; y=np.stack([lp(bp(noise(d+2),240,900),900)*(1+.4*np.sin(2*np.pi*.1*T(d+2)+c)) for c in (0,1)],1); f=int(2*sr); z=y[:-f].copy(); u=np.linspace(0,1,f)[:,None]; z[:f]=z[:f]*np.sqrt(u)+y[-f:]*np.sqrt(1-u); save('crystal_hum',z,.4,0)
# the ward's rings: stone on stone
def curve(d,p): return np.interp(np.linspace(0,1,int(d*sr)),np.linspace(0,1,len(p)),p)
d=4.6; b=np.zeros(int((d+1.8)*sr)); g=bp(noise(d),60,480,2)*(.55+.45*np.sin(2*np.pi*np.cumsum(curve(d,[2.2,4,7,10,11]))/sr))*curve(d,[0,1,.95,.75,.4,0]); put(b,N(g),0,.95); g2=bp(noise(d),600,2600)*(np.maximum(0,np.sin(2*np.pi*np.cumsum(curve(d,[4.4,8,14,20,22]))/sr))**3)*curve(d,[0,.8,1,.5,0]); put(b,N(g2),0,.22); grit(b,.1,4.2,120,.16,300,2600); put(b,thump(1.4,38,1.2,.08,.4),3.6,.7); save('ward_turn',room(b,2.6,.26,3600),.9,1.0)
# the barrier stands: a low pressure in the air
d=16.0; y=N(bp(noise(d),50,170))*(.8+.2*np.sin(2*np.pi*.13*T(d)))+N(bp(noise(d),400,1500))*.10*(.5+.5*np.sin(2*np.pi*.21*T(d))); f=int(2*sr); z=y[:-f].copy(); u=np.linspace(0,1,f); z[:f]=z[:f]*np.sqrt(u)+y[-f:]*np.sqrt(1-u); save('loop_ward',z,.7,0)
# the shield cracks, and the shield breaks: ice, not bells
for i in range(3):
    b=np.zeros(int(1.4*sr)); put(b,N(bp(noise(.10),700,5200))*np.exp(-T(.10)/.010),0,1); put(b,thump(.5,66,2.0,.02,.08),0,.55); grit(b,.02,.75,70,.42,1100,7000); save('shield_crack_%d'%(i+1),room(b,1.4,.2,5200),.9,.3)
b=np.zeros(int(3.0*sr)); put(b,thump(1.8,36,3.2,.05,.42),0,1.2); put(b,N(bp(noise(.6),160,4200))*np.exp(-T(.6)/.09),0,1.0); put(b,swish(1.3,2600,900,120,.06,.7),.02,.6); grit(b,.01,.5,220,.55,900,7000); grit(b,.4,2.2,180,.20,1500,8000); save('shield_break',room(b,2.4,.26,4600),.95,.8)
