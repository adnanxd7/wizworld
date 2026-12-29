using System.Collections.Generic;
using UnityEngine;

namespace Academy.EditorTools
{
    public static partial class OutsideBuild
    {
        // Reuse the low-detail scans already in the project. Group copies by
        // material and switchback, preserving normal maps and the source UVs.
        sealed class BankScans
        {
            readonly Dictionary<Material,List<CombineInstance>> groups=new();
            readonly AMeshSet.Piece[] shapes;
            readonly System.Random rng;
            public BankScans(int seed,string set,params string[] names)
            {
                rng=new System.Random(seed);
                var source=Kit.Set(set);
                shapes=System.Array.ConvertAll(names,n=>source.Find(set+"_"+n+"@1")??source.Find(set+"_"+n));
            }

            public void Put(Vector3 centre,Vector3 size,Quaternion turn,bool atBase=false)
            {
                var piece=shapes[rng.Next(shapes.Length)];
                var mesh=piece.mesh;
                var box=mesh.bounds;
                var scale=X(size.x/box.size.x,size.y/box.size.y,size.z/box.size.z);
                var offset=box.center;
                if(atBase) offset.y=box.min.y+.12f*box.size.y;
                var matrix=Matrix4x4.TRS(centre-turn*Vector3.Scale(offset,scale),turn,scale);
                var mats=Kit.Mats(piece);
                for(int j=0;j<mesh.subMeshCount;j++)
                {
                    var mat=mats[Mathf.Min(mats.Length-1,j)];
                    if(!groups.TryGetValue(mat,out var list)) groups[mat]=list=new List<CombineInstance>();
                    list.Add(new CombineInstance{mesh=mesh,subMeshIndex=j,transform=matrix});
                }
            }

            public void Save(Transform root,string name,bool shadows=true)
            {
                int index=0;
                foreach(var group in groups)
                {
                    string key=name+(index==0?"":"_"+index);
                    var m=new Mesh { name="outside_"+key, indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
                    m.CombineMeshes(group.Value.ToArray(),true,true);
                    var o=Garden.Show(key,root,TreeMaker.Save(m,m.name),group.Key,false);
                    if(!shadows) o.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    // Drop whole banks only once their bend is behind the next ridge.
                    if(name.StartsWith("schist_") || name=="glass_abutments")
                    {
                        var r=o.GetComponent<Renderer>();
                        var lod=o.AddComponent<LODGroup>();
                        lod.SetLODs(new[]{new LOD(.25f,new[]{r})});
                        lod.localReferencePoint=r.localBounds.center;
                        lod.size=9;
                    }
                    index++;
                }
            }
        }

        static void Banks(Transform root)
        {
            // Follow each switchback with fractured shelves. Keep the toe back from
            // the centre line of both the current bend and any neighbouring one.
            for(int section=0;section<4;section++)
            {
                var stream=new Masonry(205+section);
                var bed=new BankScans(435+section,"rock_moss_set_01","rock01","rock02","rock03","rock04","rock05","rock06");
                var foliage=new Masonry(681+section);
                var ferns=new BankScans(93+section,"fern_02","a","b","c");
                var shrubs=new BankScans(213+section,"shrub_02","a","b","c");
                var stone=new Masonry(98+section);
                var chip=new Masonry(744+section);
                float R(float a,float b)=>stream.R(a,b);
                for(int j=section*5;j<Mathf.Min(18,section*5+5);j++)
                {
                    var a=P[j]; var delta=P[j+1]-a;
                    float length=U.Flat(delta).magnitude;
                    if(length<1) continue;
                    var tangent=U.Flat(delta).normalized;
                    var side=Vector3.Cross(Vector3.up,tangent);
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var outwards=side*sign;
                        var turn=Quaternion.LookRotation(outwards);
                        for(float along=R(.1f,.9f);along<length;along+=R(1.4f,2.7f))
                        {
                            var at=a+delta*(along/length);
                            var bank=at+outwards*R(3.08f,3.58f);
                            Near(bank.x,bank.z,out var y,out var dist,out _);
                            if(dist<2.85f || bank.z>84.5f || bank.z<4) continue;
                            float rise=H(bank.x,bank.z)-y;
                            if(rise>1 && R(0,1)<.83f)
                            {
                                float dip=R(-21,18), lift=R(0,1.2f);
                                float top=Mathf.Min(4.8f,rise+lift);
                                for(float level=-.28f;level<top;)
                                {
                                    float h=R(.36f,1.18f);
                                    var p=bank+outwards*(level*.30f+R(-.09f,.18f));
                                    p.y=y+level+h*.40f;
                                    bed.Put(p,X(R(2.05f,3.32f),h*1.79f,R(1.67f,2.10f)),
                                        turn*Quaternion.Euler(R(-17,11),R(-12,12),dip+R(-5,5)));
                                    level+=h*.86f;
                                }
                            }
                            else if(rise<.65f && Mathf.Abs(bank.x)>12 && j<16)
                            {
                                // Fallen guard wall at the open edge, with broken stretches.
                                for(int i=0;i<2;i++)
                                {
                                    var p=at+outwards*2.38f+tangent*(i*.88f);
                                    p.y=H(p.x,p.z);
                                    for(int k=0;k<(i==0?2:1);k++)
                                        stone.Block(p+Vector3.up*(.08f+k*.34f),X(.86f,.37f,.66f),
                                            turn*Quaternion.Euler(0,R(-6,6),R(-7,7)),.055f);
                                }
                            }
                            // Ferns in the scree, taller shrubs above the toe.
                            for(int n=1;n<3;n++)
                            {
                                bool bush=n==2;
                                if(bush && foliage.R(0,1)<.52f) continue;
                                var p=at+outwards*(bush?foliage.R(2.38f,3.45f):foliage.R(1.54f,2.38f))
                                    +tangent*foliage.R(-1.3f,1.3f);
                                Near(p.x,p.z,out var floor,out var clearance,out _);
                                if(clearance<1.44f || p.z>82.9f) continue;
                                p.y=H(p.x,p.z);
                                if(p.y<floor-.4f) continue;
                                float w=foliage.R(.45f,1.12f)*(bush?1.45f:1);
                                var rot=Quaternion.Euler(0,foliage.R(-180,180),0);
                                (bush?shrubs:ferns).Put(p,X(w,w*(bush?.88f:.57f),w),rot,true);
                            }
                            for(int n=0;n<9;n++)
                            {
                                float size=R(.08f,.48f);
                                var p=at+outwards*R(1.18f,2.52f)+tangent*R(-1,1);
                                Near(p.x,p.z,out _,out var d,out _);
                                if(d<1.13f || Mathf.Abs(p.z-32.6f)<.75f || Mathf.Abs(p.z-52.6f)<.75f) continue;
                                p.y=H(p.x,p.z)+size*.08f;
                                chip.Block(p,X(size,size*R(.37f,.75f),size*R(.5f,1.3f)),
                                    Quaternion.Euler(R(-23,23),R(-90,90),R(-15,15)),.038f,true);
                            }
                        }
                    }
                }
                bed.Save(root,"schist_"+section);
                ferns.Save(root,"trail_ferns_"+section,false);
                shrubs.Save(root,"trail_shrubs_"+section,false);
                chip.Save(root,"scree_"+section,"Stone/Block",false);
                stone.Save(root,"parapets_"+section,"Stone/Wall");
            }

            var buttress=new Masonry(311);
            var ridges=new BankScans(88,"rock_moss_set_01","rock01","rock02","rock03","rock04","rock05","rock06");
            // Retaining walls, notched by collapse, appear above successive bends.
            void Rampart(float x,float z,float yaw,int length,int rows)
            {
                var rot=Quaternion.Euler(0,yaw,0);
                float y=H(x,z);
                for(int i=0;i<length;i++)
                {
                    var foot=X(x,y,z)+rot*X((i-(length-1)*.5f)*1.07f,0,0);
                    int high=Mathf.Max(1,rows-(int)(i*.59f+buttress.R(0,2.8f)));
                    float ground=H(foot.x,foot.z);
                    for(int row=-4;row<high;row++)
                    {
                        float dy=row*.5f;
                        var p=foot+rot*X((row&1)*.51f,dy,buttress.R(-.06f,.06f));
                        if(p.y<ground-.65f) continue;
                        Near(p.x,p.z,out _,out var distance,out _);
                        if(distance<3.3f) continue;
                        buttress.Block(p,X(1.062f,.497f,row==high-1?1.15f:1),
                            rot*Quaternion.Euler(0,buttress.R(-2,2),buttress.R(-1,1)),.048f);
                    }
                }
            }
            Rampart(1,17,22,10,11);
            Rampart(7,25,-48,6,8);
            Rampart(-4,31,-14,8,9);
            Rampart(-7,44,82,6,11);
            Rampart(5,51,19,9,9);
            Rampart(4,64,-27,6,7);
            Rampart(-5,79,52,8,11);
            Rampart(10,81,-43,7,8);
            // A broken round watchtower, with a dark slit and a projecting string course.
            void Tower(float x,float z,float baseY,int rows,float radius)
            {
                for(int j=0;j<rows;j++)
                for(int k=0;k<16;k++)
                {
                    float a=(k+.5f*(j%2))*22.5f;
                    if(j>rows-5+2.5f*Mathf.Sin(a*Mathf.Deg2Rad+.34f)+buttress.R(0,2.5f)) continue;
                    if(j>rows-10 && j<rows-5 && (k==8 || k==4 || k==12)) continue;
                    var rot=Quaternion.Euler(0,a,0);
                    bool band=j==rows-11||j==rows-4;
                    var p=X(x,baseY+j*.58f,z)+rot*X(0,0,radius);
                    buttress.Block(p,X(radius*.411f,.576f,band?1.05f:.74f),rot,.04f);
                }
            }
            Tower(-5.6f,19,5,21,2.15f);
            Tower(6.7f,43.7f,9,17,1.83f);
            Tower(-9.2f,78.6f,13.6f,23,2.42f);
            Tower(-10.25f,104.7f,17.1f,30,2.06f);
            Tower(10.7f,103.6f,17.3f,24,2.43f);

            // Exposed rock above the blind arches breaks the horizontal edge of
            // the terrain cap. Keep its back in front of the hall's barrel vault.
            var faceSet=Kit.Set("rock_moss_set_01");
            var crag=faceSet.Find("rock_moss_set_01_rock04@1") ?? faceSet.Find("rock_moss_set_01_rock04");
            if(crag!=null)
            {
                var b=crag.mesh.bounds;
                for(int k=-3;k<=3;k++)
                {
                    var f=Kit.Piece(crag,root,false);
                    float peak=31.7f+1.6f*Mathf.Cos(1.25f*k+2.1f)+.69f*Mathf.Sin(7*k);
                    float floor=24.52f+.78f*Mathf.Cos(k);
                    float width=7.8f+.86f*Mathf.Sin(3*k+1);
                    var scale=X(width/b.size.x,(peak-floor)/b.size.y,1.6f/b.size.z);
                    var rot=Quaternion.Euler(0,(k&1)*180,15*Mathf.Sin(3*k+2));
                    f.transform.localScale=scale;
                    f.transform.localRotation=rot;
                    f.transform.localPosition=X(k*4.2f,(peak+floor)*.5f,Wall+.48f)
                        - rot*Vector3.Scale(b.center,scale);
                }
            }
            // Close the exposed underside of the cut at the arch and tie the
            // glass visually into both banks without touching the breakable pieces.
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<11;i++)
            {
                float z=79.3f+i*1.05f;
                float x=s*(i<7?4.26f:6.8f);
                if(i<4 && s>0) continue;
                if(i>=7 && s>0) x+=1;
                for(int row=0;row<4;row++)
                {
                    var p=X(x+s*row*.38f,13.6f+row*1.35f,z);
                    ridges.Put(p,X(3.61f,3.11f,3.2f),Quaternion.Euler(9*i%23,7*i,-s*14));
                }
            }
            buttress.Save(root,"watchwalls","Stone/Block");
            ridges.Save(root,"glass_abutments");

            // The distant grass alone was costing more than the hall. Use the
            // existing six-metre cells, so the closest bends keep all their blades.
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            {
                if(r.name!="Grass" || r.transform.parent!=root) continue;
                var lod=r.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(.32f,new Renderer[]{r})});
                lod.localReferencePoint=r.localBounds.center;
                lod.size=6;
            }
        }
    }
}
