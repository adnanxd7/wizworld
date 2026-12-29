import sys
src=open('C:/Users/addu3/Desktop/wizworld/_tools/toon/film.py',encoding='utf8').read(); src=src[:src.index("t0=time.time(); bpy.context.pref")]
exec(src)
for f in range(27,31): pose(f/FPS); key(f)
c=s.cycles
def go(n,w,h,sp,blur,pers=True,lod=False):
    s.render.resolution_x=w; s.render.resolution_y=h; c.samples=sp; s.render.use_motion_blur=blur; s.render.use_persistent_data=pers
    for f in(28,29): s.frame_set(f); t=time.time(); s.render.filepath=OUT+'speed.jpg'; bpy.ops.render.render(write_still=True); print('T',n,f,round(time.time()-t,1),flush=True)

P=D.materials['cloudp'].node_tree.nodes['Principled BSDF']; P.inputs['Subsurface Weight'].default_value=0
go('720/24 no cloud sss',1280,720,24,True)
c.max_bounces=3; c.diffuse_bounces=1; c.glossy_bounces=1; c.adaptive_threshold=.06; c.adaptive_min_samples=8; go('720/24 less bounces',1280,720,24,True); go('1080/20',1920,1080,20,True); go('900/20',1600,900,20,True)
