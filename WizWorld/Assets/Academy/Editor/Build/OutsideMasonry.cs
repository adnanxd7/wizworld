using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    public static partial class OutsideBuild
    {
        // Bake the masonry by material, so a whole arcade or stretch of the path
        // costs one renderer. All of this geometry sits over the existing collision.
        sealed class Masonry
        {
            readonly List<Vector3> verts = new();
            readonly List<Color> colours = new();
            readonly List<int> tris = new();
            readonly System.Random random;
            public Masonry(int seed) { random = new System.Random(seed); }
            public float R(float a, float b) => Mathf.Lerp(a,b,(float)random.NextDouble());
            float variation;

            void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float shade, float edge)
            {
                int i = verts.Count;
                verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
                var tint = C(shade, edge, .27f + .26f * variation, variation);
                for (int j=0; j<4; ++j) colours.Add(tint);
                tris.Add(i); tris.Add(i+1); tris.Add(i+2);
                tris.Add(i); tris.Add(i+2); tris.Add(i+3);
            }

            // Bevel the arrises of a cut block, or cut successive uneven beds of rock.
            public void Block(Vector3 p, Vector3 size, Quaternion rot, float bevel=.035f, bool natural=false)
            {
                variation = R(0,1);
                var h = size * .5f;
                float b = Mathf.Min(bevel, Mathf.Min(h.x, Mathf.Min(h.y,h.z))*.69f);
                float cut = natural ? .46f : Mathf.Clamp(b / Mathf.Min(h.x,h.z), .025f, .68f);
                var rim = new Vector2[] {
                    new(-1+cut,-1), new(1-cut,-1), new(1,-1+cut), new(1,1-cut),
                    new(1-cut,1), new(-1+cut,1), new(-1,1-cut), new(-1,-1+cut)
                };
                var loop = new Vector3[4,8];
                for (int j=0;j<8;j++)
                {
                    float radius = natural ? R(.73f,1.25f) : 1;
                    float slope = natural ? R(-.19f,.17f) : 0;
                    for(int k=0;k<4;k++)
                    {
                        bool cap = k==0 || k==3;
                        float y = (k<2 ? -1:1)*(h.y-(cap?0:b)) + h.y*slope;
                        float scale = radius * (natural ? (cap ? R(.49f,.85f) : R(.86f,1.05f)) : 1);
                        float bevelInset = cap && !natural ? b : 0;
                        var pt = X(rim[j].x*(h.x-bevelInset)*scale,y,rim[j].y*(h.z-bevelInset)*scale);
                        loop[k,j] = p + rot * pt;
                    }
                }
                for(int j=0;j<8;j++)
                {
                    int n = (j+1)%8;
                    for(int k=0;k<3;k++)
                        Face(loop[k,j],loop[k+1,j],loop[k+1,n],loop[k,n], k==0?.48f:k==1?.88f:1, k==1?0:.69f);
                }
                for(int j=1;j<7;j+=2)
                {
                    Face(loop[3,0],loop[3,j+2],loop[3,j+1],loop[3,j],1,0);
                    Face(loop[0,0],loop[0,j],loop[0,j+1],loop[0,j+2],.46f,0);
                }
            }

            public void Block(float x,float y,float z,float w,float h,float d,float bevel=.025f) =>
                Block(X(x,y,z), X(w,h,d), Quaternion.identity, bevel);

            // A closed section of a moulding. The sides and both ends are visible
            // on broken arches. u and v span its plane, and their cross is its depth.
            public void Arc(Vector3 p, Vector3 u, Vector3 v, float radius, float width,
                            float depth, float from=0, float to=360, int steps=48)
            {
                var n = Vector3.Cross(u,v).normalized * (depth*.5f);
                Vector3 At(float a) => u*Mathf.Cos(a*Mathf.Deg2Rad) + v*Mathf.Sin(a*Mathf.Deg2Rad);
                var a = At(from);
                variation = R(.3f,1);
                for(int j=1;j<=steps;j++)
                {
                    var b = At(Mathf.Lerp(from,to,(float)j/steps));
                    Vector3 ri=p+a*(radius-width*.5f), ro=p+a*(radius+width*.5f);
                    Vector3 si=p+b*(radius-width*.5f), so=p+b*(radius+width*.5f);
                    Face(ri-n,si-n,so-n,ro-n,1,.34f);
                    Face(ri+n,ro+n,so+n,si+n,.94f,.3f);
                    Face(ri-n,ri+n,si+n,si-n,.75f,.15f);
                    Face(ro-n,so-n,so+n,ro+n,.92f,.4f);
                    if(to-from<359.99f)
                    {
                        if(j==1) Face(ri-n,ro-n,ro+n,ri+n,.76f,0);
                        if(j==steps) Face(si-n,si+n,so+n,so-n,.76f,0);
                    }
                    a=b;
                }
            }

            public GameObject Save(Transform root,string name,string material,bool shadows=true,Vector3 pivot=default)
            {
                if (verts.Count==0) return null;
                var m = new Mesh { name="outside_"+name, indexFormat=IndexFormat.UInt32 };
                m.SetVertices(pivot==default ? verts : verts.ConvertAll(p=>p-pivot)); m.SetTriangles(tris,0); m.SetColors(colours);
                m.SetUVs(0,verts.ConvertAll(p=>new Vector2(p.x+.41f*p.z,p.y+.67f*p.z)));
                m.SetUVs(1,verts.ConvertAll(p=>new Vector4(p.x,p.y,p.z,0)));
                m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
                var go = Garden.Show(name,root,TreeMaker.Save(m,m.name),Setup.Get(material),false);
                go.transform.localPosition=pivot; if(!shadows) go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off; return go;
            }
        }
    }
}
