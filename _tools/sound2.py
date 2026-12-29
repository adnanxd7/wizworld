"""Later sounds of the first chapter, made by calculation: the thing below the water. Run on its own; does not touch the other sounds."""
import re,numpy as np
src=open('C:/Users/addu3/Desktop/wizworld/_tools/sound.py',encoding='utf8').read(); exec(src[:src.index('# ---- drops of water')]); rng=np.random.default_rng(91)
def groan(d,f,amps,t0=.25,breath=.25):
    """a huge slow voice: a low tone whose pitch and colour wander"""
    t=T(d); w=np.interp(t,np.linspace(0,d,len(f)),f)*(1+.012*lp(noise(d),6)*30/6); ph=2*np.pi*np.cumsum(w)/sr; y=0
    for k in range(1,15): y=y+np.sin(k*ph+rng.uniform(0,6))*(1/k**.75)*(1+.6*lp(noise(d),3)*30/3*.3)
    e=np.interp(t,np.linspace(0,d,len(amps)),amps); y=np.tanh(y*.9); y=bp(y,40,620)+.8*bp(y,150,330,2)+.35*bp(y,520,900,2); return (y/np.abs(y).max()+breath*bp(noise(d),120,900)*np.abs(lp(noise(d),9))*6)*e
d=8.0; b=np.zeros(int(d*sr)); t=T(d)
n=noise(d); r=lp(n,120,3)*3+bp(noise(d),90,420)*.35; env=np.clip(t/1.6,0,1)*np.clip((d-t)/3.0,0,1)*(.65+.35*np.sin(2*np.pi*t*.42)); put(b,r/np.abs(r).max()*env,0,.9)
put(b,groan(4.6,[44,58,66,54,43,38],[0,.7,1,.8,.5,0]),1.1,.75); put(b,groan(2.6,[70,92,84,60],[0,.6,.8,0],breath=.1),3.4,.28)
for i in range(9): x=rng.uniform(1.2,5.8); q=noise(.5); put(b,bp(q,200,1300)*np.exp(-T(.5)/.07),x,rng.uniform(.10,.35))      # stones that shift
for i in range(14): x=rng.uniform(1.5,6.5); f0=rng.uniform(260,620); u=T(.12); put(b,np.sin(2*np.pi*np.cumsum(f0*(1+u*5))/sr)*np.exp(-u/.03),x,rng.uniform(.03,.09))      # bubbles
save('deep_move',room(b,3.0,.30,2600),.9,1.2)
