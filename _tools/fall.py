"""The voice of the waterfall: falling water made from filtered noise (our own), as a loop without a seam."""
import sys, numpy as np, wave
HZ=32000; L=14*HZ; F=2*HZ; rng=np.random.default_rng(8); n=L+F; f=np.fft.rfftfreq(n,1/HZ)
def noise(shape): return np.fft.irfft(np.fft.rfft(rng.standard_normal(n))*shape(np.maximum(f,.04)),n)
norm=lambda a:a/np.sqrt((a**2).mean()); slow=lambda w,k:1+k*norm(noise(lambda x:(x<w)*1.0)).clip(-2.2,2.2)/2.2
low=norm(noise(lambda x:np.exp(-(np.log2(x/140)/1.3)**2)/np.sqrt(x)))*slow(.7,.25)      # the weight of the water on the sea
mid=norm(noise(lambda x:np.exp(-(np.log2(x/750)/1.6)**2)/np.sqrt(x)))*slow(1.3,.18)
high=norm(noise(lambda x:np.exp(-(np.log2(x/3800)/1.1)**2)/np.sqrt(x)))*slow(5,.22)       # spray
a=low*.62+mid*.85+high*.42; u=np.linspace(0,1,F); a[:F]=a[:F]*np.sqrt(u)+a[L:]*np.sqrt(1-u); a=a[:L]; a=np.tanh(a/np.sqrt((a**2).mean())*.10*1.1)/1.1; out=sys.argv[1]
with wave.open(out,'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(HZ); w.writeframes((np.clip(a,-1,1)*32767).astype('<i2').tobytes())
assert np.isfinite(a).all() and .05<np.sqrt((a**2).mean())<.2
print('seconds',L/HZ,'level %.3f'%np.sqrt((a**2).mean()),'peak %.2f'%abs(a).max(),'seam %.4f'%abs(a[0]-a[-1]),'usual step %.4f'%abs(np.diff(a)).mean())
