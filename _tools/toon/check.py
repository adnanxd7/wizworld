import bpy,aud,numpy as np
P='C:/Users/addu3/Desktop/wizworld/Carriage_Crash_Film.mp4'; O='C:/Users/addu3/Desktop/wizworld/_tools/out/toon/'
s=bpy.context.scene; st=s.sequence_editor_create().strips; m=st.new_movie('m',P,1,1); print('VIDEO',m.frame_duration,'pictures',m.fps if hasattr(m,'fps') else '',m.elements[0].orig_width,m.elements[0].orig_height)
r=s.render; r.resolution_x,r.resolution_y=1920,1080; r.image_settings.file_format='JPEG'; s.view_settings.view_transform='Standard'
for f in(1,130,300,395,500): s.frame_set(f); r.filepath=O+f'chk_{f:03d}.jpg'; bpy.ops.render.render(write_still=True)
d=aud.Sound(P).data(); a=np.asarray(d); print('SOUND',a.shape,round(len(a)/48000,2),'s peak',round(float(np.abs(a).max()),2)); e=np.abs(a).max(1); print('loudest at',round(float(e.argmax())/48000,2))
import wave; w=wave.open(O+'film.wav'); b=np.frombuffer(w.readframes(w.getnframes()),'<i2').reshape(-1,2)[:,0]/32768; n=48000*20; k=np.fft.irfft(np.fft.rfft(a[:n,0])*np.conj(np.fft.rfft(b[:n]))); i=int(k.argmax()); i=i-n if i>n/2 else i; print('SOUND SHIFT ms',round(i/48,1))
