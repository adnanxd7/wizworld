"""scream.py : the student's scream before the crash. The young voice, stretched, bent up and driven hard, in three versions to choose from by measuring"""
import sys; src=open('C:/Users/addu3/Desktop/wizworld/_tools/voice.py',encoding='utf8').read(); exec(src[:src.index("if __name__=='__main__':")])
from scipy import signal
sr=24000
def psola(x,ratio,stretch):      # pitch and length apart from each other, by moving single periods of the voice
    n=len(x); hop=int(.01*sr); f0=[]; 
    for i in range(0,n-960,hop):
        w=x[i:i+960]*np.hanning(960); a=np.correlate(w,w,'full')[959:]; lo,hi=int(sr/330),int(sr/85); k=lo+int(np.argmax(a[lo:hi])); f0.append(sr/k if a[0]>1e-3 and a[k]>.35*a[0] else 0)
    f0=np.array(f0); marks=[0]; 
    while marks[-1]<n-600:
        i=min(marks[-1]//hop,len(f0)-1); p=int(sr/f0[i]) if f0[i] else 160; m=marks[-1]+p; lo=max(m-p//4,0); hi=min(m+p//4,n); m=lo+int(np.argmax(np.abs(x[lo:hi]))) if f0[i] and hi>lo else m; marks.append(max(m,marks[-1]+40))
    marks=np.array(marks); total=int(sum(stretch(i/n)*1 for i in range(0,n,24))*24); y=np.zeros(total+2000); grid=np.cumsum([stretch(i/n)*24 for i in range(0,n,24)]); t=0.0
    while t<total-600:
        at=np.searchsorted(grid,t)*24; k=int(np.argmin(np.abs(marks-at))); p=marks[min(k+1,len(marks)-1)]-marks[max(k-1,0)]; p=max(int(p/2),50); c=marks[k]; a=max(c-p,0); g=x[a:c+p]; g=g*np.hanning(len(g)); s=int(t)-(c-a); q=max(s,0); y[q:q+len(g)-(q-s)]+=g[q-s:]; i=min(c//hop,len(f0)-1); t+=p/(ratio(at/n) if f0[i] else 1)
    return y[:total]
if __name__=='__main__':
    a=mk('pɹəfˈɛsə@1.0@.05|vˈɑːɹɛn!@.82',YOUNG,1); i=np.flatnonzero(abs(a)>.012); a=a[max(0,i[0]-500):i[-1]+1500]; print('spoken %.2fs'%(len(a)/sr))
    y=psola(a,lambda u:1.30+.42*np.sin(np.pi*min(u*1.15,1))**1.2,lambda u:.85 if u<.5 else 1.35)
    b,c=signal.butter(2,[900/(sr/2),4200/(sr/2)],'band'); y=y/abs(y).max(); y=y+1.3*signal.lfilter(b,c,y); y/=abs(y).max(); rough=1+.16*np.sin(2*np.pi*np.cumsum(62+10*np.random.default_rng(2).standard_normal(len(y)).cumsum()*.01)/sr); y=np.tanh(3.2*y*rough); y=sosfiltfilt(butter(2,140,'hp',fs=sr,output='sos'),y); y[-2400:]*=np.linspace(1,0,2400); y*=.86/abs(y).max()
    w.write(O+'s_scream.wav',sr,(y*32767).astype(np.int16)); open(O+'s_scream.txt','w').write('Professor Varen!'); print('scream %.2fs rms %.3f'%(len(y)/sr,np.sqrt((y*y).mean())))
