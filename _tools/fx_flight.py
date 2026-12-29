"""Sounds of the dragon's fire. Does not touch the other sounds."""
src=open('C:/Users/addu3/Desktop/wizworld/_tools/sound4.py',encoding='utf8').read(); exec(src[:src.index('# ---- air rushing past')]); rng=np.random.default_rng(1225)
for i in range(3):      # a burning jet: deep roar, tearing middle, crackle; swells and dies
    d=3.0; b=buf(d+.8); e=curve(d,[0,.95,1,.96,.9,.55,0]); a=norm(lp(noise(d),150+20*i,3)); m=norm(bp(noise(d),220,900)); h=norm(bp(noise(d),1100,5200)); fl=1+.5*norm(lp(noise(d),11)); fl2=np.clip(.6+.8*norm(lp(noise(d),23)),0,2); put(b,a*e*fl,0,1.1); put(b,m*e*fl2,0,.75); put(b,h*e**1.5*fl2,0,.20); u=T(.6); put(b,np.sin(2*np.pi*np.cumsum(44*(1+1.4*np.exp(-u/.06)))/sr)*np.exp(-u/.18),.03,.9)
    for k in range(60): v=T(.03); put(b,norm(bp(noise(.03),900,6000))*np.exp(-v/.005),abs(rng.uniform(.1,d)),rng.uniform(.04,.22))
    save('dragon_fire_%d'%(i+1),room(b,1.8,.20,4200),.95,.6)
d=1.2; b=buf(d); put(b,norm(bp(noise(d),180,1100))*curve(d,[0,.2,.5,1,0]),0,.8); put(b,norm(lp(noise(d),120))*curve(d,[0,.3,.7,1,0]),0,.7); save('dragon_inhale',room(b,1.2,.2,3500),.8,.2)
