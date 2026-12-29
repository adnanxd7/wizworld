"""python phget.py [--go] : the second round of free CC0 models from polyhaven.com. Writes the job list, and the list of sources with licences."""
import json,urllib.request,os,sys
from concurrent.futures import ThreadPoolExecutor
def g(u): return json.load(urllib.request.urlopen(urllib.request.Request(u,headers={'User-Agent':'asset-lookup'}),timeout=60))
R={'2k':'pine_roots root_cluster_02 dead_quiver_trunk quiver_tree_02 GothicCabinet_01 wooden_bookshelf_worn Chandelier_01 stone_fire_pit wooden_table_02'.split(),
 '1k':'flower_gazania flower_empodium flower_ursinia dandelion_01 periwinkle_plant anthurium_botany_01 calathea_orbifolia_01 pachira_aquatica_01 shrub_02 shrub_04 tree_stump_01 ornate_mirror_01 vintage_grandfather_clock_01 ornate_war_hammer antique_estoc wooden_candlestick wooden_barrels_01 wine_barrel_01 wooden_lantern_01 Lantern_01 brass_diya_lantern street_lamp_01 hanging_picture_frame_01 horse_head brass_vase_01 brass_vase_03 GothicCommode_01 gothic_coffee_table wooden_display_shelves_01 mantel_clock_01'.split()}
info=g('https://api.polyhaven.com/assets?t=models'); D='C:/Users/addu3/Desktop/wizworld/_downloads/polyhaven/'
def one(a):
    r,i=a; f=g('https://api.polyhaven.com/files/'+i)['fbx']; r=r if r in f else sorted(f)[0]; e=f[r]['fbx']; J=[dict(url=e['url'],dest=D+i+'/'+i+'.fbx',size=e['size'])]
    for p,x in e.get('include',{}).items(): J.append(dict(url=x['url'],dest=D+i+'/'+os.path.basename(p),size=x['size']))
    return i,r,J
with ThreadPoolExecutor(6) as ex: L=list(ex.map(one,[(r,i) for r in R for i in R[r]]))
J=[]
for i,r,j in L: J+=j; print('%-30s %s %6.1f MB  polys %s'%(i,r,sum(x['size'] for x in j)/1e6,info[i].get('polycount')))
print('total MB',sum(x['size'] for x in J)/1e6); json.dump(J,open('C:/Users/addu3/Desktop/wizworld/_tools/tmp/ph2.json','w'))
have=sorted(x for x in os.listdir(D) if x in info); new=[i for i,_,_ in L]
open('C:/Users/addu3/Desktop/wizworld/_tools/sources.md','w',encoding='utf8').write('# Where the game\'s free material comes from\n\n## Models and textures: Poly Haven, licence CC0 (free for any use, no credit needed)\n\nhttps://polyhaven.com/license\n\n'+'\n'.join('- https://polyhaven.com/a/'+i for i in sorted(set(have+new)))+'\n\n## Bodies and animations: Microsoft Rocketbox, licence MIT (see _downloads/rocketbox/LICENSE.md)\n\n## Other folders in _downloads (quaternius, vsco, sfx, kokoro, rhubarb, fonts): see the licence files inside them\n')
