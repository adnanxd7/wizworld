# Turns the scanned models into game pieces: two detail levels, sensible triangle counts, one file each
import bpy,sys,os,glob,shutil
import numpy as np
sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
import amesh
from mathutils import Vector
part,parts=[int(x) for x in sys.argv[sys.argv.index('--')+1:][:2]]
S='C:/Users/addu3/Desktop/wizworld/_downloads/polyhaven/'; O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
B={'mountainside':(46000,9000),'namaqualand_cliff_01':(32000,7000),'namaqualand_cliff_02':(52000,10000),'coastal_cliff_01':(57000,14000),'rock_face_01':(20000,5000),'rock_face_02':(24000,5000),'rock_moss_set_01':(7000,1400),'rock_moss_set_02':(6000,1200),'boulder_01':(9000,2000),'namaqualand_boulder_02':(14000,2600),'namaqualand_boulders_01':(4000,700),'namaqualand_rocks_01':(1600,260),'stone_01':(1200,200),'rock_07':(1800,320),'rock_09':(1500,250),
 'root_cluster_01':(36000,6000),'single_root':(7600,1500),'dead_tree_trunk_02':(12000,2500),'gothic_statue':(27700,6000),'lion_head':(14000,2500),'marble_bust_01':(9000,2000),'bull_head':(8500,1800),'horse_statue_01':(10000,2000),'bronze_ray_statue':(1844,600),'bronze_whale_statue':(3816,900),'concrete_cat_statue':(6000,1200),
 'treasure_chest':(16000,2500),'large_castle_door':(6400,1600),'large_iron_gate':(12000,3000),'lantern_chandelier_01':(5971,1500),'vintage_oil_lamp':(5856,1200),'vintage_suitcase':(3864,700),'wooden_crate_02':(4492,900),'kite_shield':(4000,900),'brass_candleholders':(7000,1400),'brass_goblets':(2400,500),'antique_ceramic_vase_01':(3200,600),'ceramic_vase_01':(2600,500),'ceramic_vase_03':(800,200),'seadogs_compass':(6928,900),'book_encyclopedia_set_01':(900,120),'dry_branches_medium_01':(2800,700),
 'fern_02':(2400,900),'grass_medium_01':(2600,500),'grass_medium_02':(1300,300),'grass_bermuda_01':(60,20),'shrub_01':(3400,800),'shrub_03':(2300,600),'shrub_sorrel_01':(700,150),'weed_plant_02':(1500,300),'nettle_plant':(3000,600),'celandine_01':(1200,300),'moss_01':(24,12),'fancy_picture_frame_01':(936,300),'fancy_picture_frame_02':(6000,1000)}
N={'modular_fort_01':(99999,700),'pine_roots':(30000,6000),'root_cluster_02':(30000,5000),'dead_quiver_trunk':(9000,2000),'GothicCabinet_01':(12200,3000),'wooden_bookshelf_worn':(10100,2500),'Chandelier_01':(16000,4000),'stone_fire_pit':(3900,900),'wooden_table_02':(200,200),
 'flower_gazania':(2600,600),'flower_empodium':(2400,600),'flower_ursinia':(2600,600),'dandelion_01':(2400,500),'periwinkle_plant':(3600,900),'anthurium_botany_01':(4100,1000),'calathea_orbifolia_01':(5000,1200),'shrub_02':(3400,800),'shrub_04':(3400,800),'tree_stump_01':(7000,1500),
 'ornate_mirror_01':(8000,1800),'vintage_grandfather_clock_01':(9000,2000),'ornate_war_hammer':(5200,1000),'antique_estoc':(5000,1000),'wooden_candlestick':(3300,700),'wooden_barrels_01':(9000,2000),'wine_barrel_01':(6000,1200),'wooden_lantern_01':(6000,1300),'Lantern_01':(9000,1800),'brass_diya_lantern':(7000,1400),'street_lamp_01':(12000,2600),'hanging_picture_frame_01':(2600,600),'horse_head':(9000,1900),'brass_vase_01':(5000,1000),'brass_vase_03':(2600,600),'GothicCommode_01':(3900,900),'gothic_coffee_table':(9000,2000),'wooden_display_shelves_01':(3200,800),'mantel_clock_01':(8000,1600)}
B.update(N)
plants={'fern_02','grass_medium_01','grass_medium_02','grass_bermuda_01','shrub_01','shrub_03','shrub_sorrel_01','weed_plant_02','nettle_plant','celandine_01','moss_01'}
def data(o,ratio):
    m=o.data
    if ratio<.98:
        d=o.modifiers.new('d','DECIMATE'); d.ratio=ratio; dg=bpy.context.evaluated_depsgraph_get(); m=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.remove(d)
    m.calc_loop_triangles(); nl=len(m.loops); vi=np.empty(nl,np.int32); m.loops.foreach_get('vertex_index',vi); co=np.empty(len(m.vertices)*3,np.float32); m.vertices.foreach_get('co',co); co=co.reshape(-1,3)
    no=np.empty(nl*3,np.float32); m.corner_normals.foreach_get('vector',no); no=no.reshape(-1,3); uv=np.empty(nl*2,np.float32); m.uv_layers.active.data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
    nt=len(m.loop_triangles); tl=np.empty(nt*3,np.int32); m.loop_triangles.foreach_get('loops',tl); tm=np.empty(nt,np.int32); m.loop_triangles.foreach_get('material_index',tm)
    W=np.array(o.matrix_world); co=co@W[:3,:3].T+W[:3,3]; NM=np.linalg.inv(W[:3,:3]).T; no=no@NM.T; no/=np.maximum(np.linalg.norm(no,axis=1,keepdims=True),1e-9)
    key=np.c_[co[vi],np.round(no,2),np.round(uv,5)]; _,ix,inv=np.unique(key.astype(np.float32).view([('',np.float32)]*8),return_index=True,return_inverse=True); inv=inv.reshape(-1)
    t=inv[tl].reshape(-1,3); names=[(x.name.split('.')[0] if x else 'm') for x in m.materials] or ['m']; tris={}
    for k in range(len(names)):
        q=t[tm==k]
        if len(q): tris.setdefault(names[k],[]).append(q)
    return co[vi][ix],no[ix],uv[ix],{k:np.concatenate(v) for k,v in tris.items()}
ids=[i for i in sorted(B) if os.path.exists(S+i+'/'+i+'.fbx') and not os.path.exists(O+i+'.amesh')][part::parts]
for i in ids:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=S+i+'/'+i+'.fbx'); bpy.context.view_layer.update(); ms=[o for o in bpy.data.objects if o.type=='MESH']; b0,b1=B[i]; groups={}
    for o in ms: n=o.name.split('_LOD')[0]; groups.setdefault(n,[]).append(o)
    P=[]
    for n,L in groups.items():
        L.sort(key=lambda o:-len(o.data.polygons)); cnt=lambda o: sum(len(p.vertices)-2 for p in o.data.polygons)
        c=np.array([list(o.matrix_world@Vector(q)) for o in L[:1] for q in o.bound_box]); mid=np.array([(c[:,0].min()+c[:,0].max())/2,(c[:,1].min()+c[:,1].max())/2,c[:,2].min()])
        if i in ('treasure_chest','large_castle_door','large_iron_gate','kite_shield','vintage_oil_lamp','seadogs_compass','coastal_cliff_01','GothicCabinet_01','GothicCommode_01','Lantern_01','brass_diya_lantern','mantel_clock_01','vintage_grandfather_clock_01','wine_barrel_01','wooden_display_shelves_01','wooden_lantern_01'): mid=np.array([0,0,0])
        for lv,b in ((0,b0),(1,b1)):
            src=[o for o in L if cnt(o)>=b*.8] or L[:1]; o=src[-1]; V,N,U,T=data(o,min(1,b/max(cnt(o),1))); P.append(amesh.Piece(n+('' if lv==0 else '@1'),V-mid,T,N=N,uv=U))
    amesh.write(O+i+'.amesh',P,blender=True); print('DONE',i,[(p.name,sum(len(t) for t in p.tris.values()),list(p.tris)) for p in P][:6])
