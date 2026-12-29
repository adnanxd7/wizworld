import sys; sys.argv=['x','none']
exec(open('_tools/music.py',encoding='utf-8').read())
def peak(x,g,a,d=.9):
    m=x[int(a*sr):int((a+d)*sr)].mean(1); 
    if len(m)<int(.5*sr): return 0
    F=np.abs(np.fft.rfft(m*np.hanning(len(m)),1<<18)); f=np.fft.rfftfreq(1<<18,1/sr); r=[]
    for h in (1,2,3):
        k=(f>g*h*.94)&(f<g*h*1.06); r.append((f[k][np.argmax(F[k])]/h,F[k].max()))
    return r
for n,i in (('viola',viola),('violin',vln),('cello',cello),('bass',bass)):
    for f,x,nm,k in i.n:
        g=hz(midi(nm)+12*k); print(n,nm,'used %+.0fc'%(1200*np.log2(f/g)),' | '.join(' '.join('%+.0fc'%(1200*np.log2(q[0]/g)) for q in (peak(x,g,a) or [])) for a in (.3,1.5,3.5)))
