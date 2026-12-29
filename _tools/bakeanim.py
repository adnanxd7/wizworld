# Re-bakes the mocap clips onto the same bone tree as the student and the professor (thighs under the pelvis)
import bpy,glob,os,sys,math
import numpy as np
from mathutils import Matrix,Quaternion
part,parts=[int(x) for x in sys.argv[sys.argv.index('--')+1:][:2]]
S='C:/Users/addu3/Desktop/wizworld/_downloads/rocketbox/anim/'; OUT='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Characters/Anim/'
skip={'m_idle_dust_02','m_gestic_listen_nervous_01','m_gestic_talk_left_01','m_gestic_talk_right_01','m_gestic_talk_neutral_02','m_sit_chair_idle_nervous_01','m_gestic_presentation_left_02'}
files=[f for f in sorted(glob.glob(S+'*.fbx')) if os.path.basename(f)[:-4] not in skip][part::parts]
CUT=620; mapax=Matrix.Rotation(0,4,'X')
for f in files:
    n=os.path.basename(f)[:-4]; bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Characters/Student.fbx'); T=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]
    for o in [o for o in bpy.data.objects if o.type=='MESH']: bpy.data.objects.remove(o)
    before=set(bpy.data.objects); acts=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=f); A=[o for o in bpy.data.objects if o not in before and o.type=='ARMATURE'][0]
    r=[x.frame_range for x in bpy.data.actions if x not in acts]; r0=int(min(x[0] for x in r)); r1=int(max(x[1] for x in r)); r1=min(r1,r0+CUT); sc=bpy.context.scene; sc.render.fps=30
    TW=T.matrix_world.copy(); names=[]
    def walk(b):
        names.append(b.name); [walk(c) for c in b.children]
    [walk(b) for b in T.data.bones if b.parent is None]
    names=[x for x in names if any(k in x for k in ('Pelvis','Spine','Neck','Head','Clavicle','Arm','arm','Hand','Finger','Thigh','Calf','Foot','Toe'))]
    N=r1-r0+1; R=np.zeros((len(names),N,3,3)); P=np.zeros((N,3)); hidx=[A.pose.bones.get(x) for x in names]
    miss=[x for x,b in zip(names,hidx) if b is None]
    if miss: print(n,'missing',miss[:5])
    for k in range(N):
        sc.frame_set(r0+k); W=A.matrix_world
        for i,b in enumerate(hidx): R[i,k]=np.array((W@b.matrix).to_3x3().normalized())
        P[k]=(W@hidx[0].matrix).translation
    # loops run on the spot: the forward travel is taken out and written to a table for the game
    drift=P[-1]-P[0]; info=''
    if n.startswith(('m_walk','m_run')) and not any(q in n for q in ('start','stop','_to_')):
        t=np.linspace(0,1,N)[:,None]; d=np.array([drift[0],drift[1],0]); P=P-d*t; info='speed %.3f'%(abs(drift[1])/((N-1)/30)); 
    P[:,0]-=P[0,0]*0
    TR=np.array(TW.to_3x3().normalized()); ts=TW.to_scale().x; TI=np.array(TW.inverted())
    Rl=np.einsum('ij,akjl->akil',TR.T,R); Pl=(np.c_[P,np.ones(N)]@TI.T)[:,:3]
    act=bpy.data.actions.new(n); T.animation_data_clear(); ad=T.animation_data_create(); slot=act.slots.new('OBJECT','Rig'); ad.action=act; ad.action_slot=slot
    cb=act.layers.new('L').strips.new(type='KEYFRAME').channelbag(slot,ensure=True); fr=np.arange(1,N+1,dtype=np.float32)
    def curve(path,idx,v):
        c=cb.fcurves.new(path,index=idx); c.keyframe_points.add(N); co=np.empty(N*2,np.float32); co[0::2]=fr; co[1::2]=v; c.keyframe_points.foreach_set('co',co); c.keyframe_points.foreach_set('interpolation',np.ones(N,np.int32)); c.update()
    pi={x:i for i,x in enumerate(names)}
    for i,x in enumerate(names):
        b=T.data.bones[x]; T.pose.bones[x].rotation_mode='QUATERNION'; par=b.parent; rest=np.array(b.matrix_local.to_3x3())
        if par and par.name in pi: pr=np.array(par.matrix_local.to_3x3()); L=pr.T@rest; B=np.einsum('ij,kjl->kil',L.T,np.einsum('kji,kjl->kil',Rl[pi[par.name]],Rl[i]))
        else: B=np.einsum('ij,kjl->kil',rest.T,Rl[i])
        q=np.array([Matrix(m).to_quaternion() for m in B])
        for k in range(1,N):
            if q[k]@q[k-1]<0: q[k]=-q[k]
        for c in range(4): curve('pose.bones["%s"].rotation_quaternion'%x,c,q[:,c])
        if i==0:
            off=(Pl-np.array(b.matrix_local.translation))@rest
            for c in range(3): curve('pose.bones["%s"].location'%x,c,off[:,c])
    sc.frame_start=1; sc.frame_end=N
    bpy.ops.object.select_all(action='DESELECT'); 
    for o in list(bpy.data.objects):
        if o is not T: bpy.data.objects.remove(o)
    T.select_set(True); bpy.context.view_layer.objects.active=T
    bpy.ops.export_scene.fbx(filepath=OUT+n+'.fbx',use_selection=True,apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim=True,bake_anim_use_all_bones=False,bake_anim_use_nla_strips=False,bake_anim_use_all_actions=False,bake_anim_force_startend_keying=True,bake_anim_simplify_factor=.2,object_types={'ARMATURE'},path_mode='STRIP')
    print('CLIP',n,N,info)
