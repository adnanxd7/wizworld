import bpy,glob,os
from mathutils import Vector
for f in sorted(glob.glob('C:/Users/addu3/Desktop/wizworld/_downloads/rocketbox/anim/*.fbx')):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f)
    a=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; r=[x.frame_range for x in bpy.data.actions]; r0=min(x[0] for x in r); r1=max(x[1] for x in r); sc=bpy.context.scene
    def p(fr): sc.frame_set(int(fr)); return a.matrix_world@a.pose.bones['Bip01 Pelvis'].matrix.translation
    A=p(r0); B=p(r1); print('%-46s %5.0f-%5.0f fps %d  pelvis %.2f %.2f %.2f -> %.2f %.2f %.2f'%(os.path.basename(f)[:-4],r0,r1,sc.render.fps,*A,*B))
