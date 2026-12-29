"""join.py : graded pictures + sound -> mp4 (run in Blender)"""
import bpy,glob,os
O='C:/Users/addu3/Desktop/wizworld/_tools/out/toon/'; F=sorted(glob.glob(O+'g/s*.jpg')); s=bpy.context.scene; q=s.sequence_editor_create(); st=q.strips
a=st.new_image('pic',F[0],1,1); [a.elements.append(os.path.basename(f)) for f in F[1:]]; N=len(F); a.frame_final_duration=N; a.transform.scale_x=a.transform.scale_y=1.2; a.transform.filter='CUBIC_MITCHELL'; st.new_sound('snd',O+'film.wav',2,1)
s.frame_start=1; s.frame_end=N; r=s.render; r.fps=24; r.resolution_x,r.resolution_y=1920,1080; r.resolution_percentage=100; r.use_sequencer=True; s.view_settings.view_transform='Standard'
i=r.image_settings
if hasattr(i,'media_type'): i.media_type='VIDEO'
i.file_format='FFMPEG'; f=r.ffmpeg; f.format='MPEG4'; f.codec='H264'; f.constant_rate_factor='MEDIUM'; f.ffmpeg_preset='GOOD'; f.gopsize=24; f.audio_codec='AAC'; f.audio_bitrate=256; f.audio_channels='STEREO'; s.render.ffmpeg.audio_mixrate=48000
r.filepath='C:/Users/addu3/Desktop/wizworld/_tools/out/toon/send/WizWorld_Carriage_Crash.mp4'; r.use_file_extension=False; bpy.ops.render.render(animation=True); print('FILM',N,'pictures',round(os.path.getsize(r.filepath)/1e6,1),'MB')
