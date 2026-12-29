using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    public static partial class OutsideBuild
    {
        // A continuous, fractured core with longer splinters growing out from the banks.
        // Every piece is a closed solid with its own pivot, including the chips at the foot.
        static void GlassWall(Transform g, Outside o)
        {
            var at = X(0, 14.95f, Glass);
            var h = Kit.Group("Black glass", g, at);
            var r = new System.Random(508);
            float R(float lo, float hi) => lo + (float)r.NextDouble() * (hi - lo);
            const float W = 4.6f;
            var mat = Setup.Get("Fx/BlackGlass");
            var pieces = new List<Transform>();

            // Clockwise outline, looking uphill. The lip and the fracture bed are separate
            // bands so a glint on the bevel needn't turn into a glowing polygon outline.
            void Flake(List<Vector2> p, float z, float thick, bool blade)
            {
                var c = Vector2.zero;
                foreach (var q in p) c += q;
                c /= p.Count;
                var slope = new Vector2(R(-.43f,.43f), R(-.26f,.26f));
                float seed = R(0,1), cut = R(.023f,.084f), lift = R(.045f,.17f);
                var pivot = X(c.x,c.y,z + thick * .46f);
                var v = new List<Vector3>(); var t = new List<int>();
                var colors = new List<Color>(); var uv = new List<Vector2>(); var rest = new List<Vector4>();
                var rings = new Vector3[5,p.Count];
                var mask = new[] { C(1,0,0,seed), C(.36f,.77f,.02f,seed), C(.10f,.14f,.18f,seed),
                                   C(0,0,1,seed), C(.8f,0,0,seed) };
                for (int j = 0; j < p.Count; j++)
                {
                    var q = p[j]; var delta = q - c;
                    float d = Mathf.Clamp(Vector2.Dot(delta,slope), -thick*.34f, thick*.34f);
                    var width = cut * R(.42f,1.6f);
                    Vector3 Pt(float scale, float depth) => X(c.x + delta.x * scale,c.y + delta.y * scale,z + d * scale + depth);
                    rings[0,j] = Pt(1 - width - .019f, 0);
                    rings[1,j] = Pt(1 - width, .014f);
                    rings[2,j] = Pt(.989f, lift * R(.45f,1));
                    rings[3,j] = Pt(blade ? 1 : 1.035f, thick * .43f);
                    rings[4,j] = Pt(blade ? .73f : 1.022f, thick);
                }
                void Vertex(int row,int j)
                {
                    var q = rings[row,j];
                    v.Add(q - pivot); uv.Add(new Vector2(q.x,q.y)); colors.Add(mask[row]);
                    rest.Add(new Vector4(q.x,q.y,q.z,blade ? 1 : 0));
                }
                void Tri(int a, int b, int c0) { t.Add(a); t.Add(b); t.Add(c0); }
                for (int j = 1; j < p.Count-1; j++)
                {
                    int k = v.Count;
                    Vertex(0,0); Vertex(0,j); Vertex(0,j+1); Tri(k,k+1,k+2);
                    Vertex(4,0); Vertex(4,j+1); Vertex(4,j); Tri(k+3,k+4,k+5);
                }
                for (int j = 0; j < p.Count; j++)
                for (int row = 0; row < 4; row++)
                {
                    int k = v.Count, next = (j+1)%p.Count;
                    Vertex(row,j); Vertex(row+1,j); Vertex(row+1,next); Vertex(row,next);
                    Tri(k,k+1,k+2); Tri(k,k+2,k+3);
                }
                string name = "outside_shard_" + pieces.Count;
                var m = new Mesh { name = name };
                m.SetVertices(v); m.SetTriangles(t,0); m.SetColors(colors); m.SetUVs(0,uv); m.SetUVs(1,rest);
                m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
                var obj = Garden.Show("Shard",h,TreeMaker.Save(m,name),mat,false);
                obj.transform.localPosition = pivot;
                pieces.Add(obj.transform);
            }

            // Clip in a compressed, sheared plane. Adjacent cells meet behind the
            // bevels, and the skew produces long diagonal breaks across the face.
            var sites = new List<Vector2>();
            for (int i = 0; i < 44; i++)
            {
                Vector2 q; int tries = 0;
                do { q = new Vector2(R(-5.35f,5.35f), R(-.26f,2.59f)); }
                while (++tries < 10 && sites.Exists(s => (s-q).sqrMagnitude < .20f));
                sites.Add(q);
            }
            foreach (var site in sites)
            {
                var p = new List<Vector2> { new(-4.15f,-.35f), new(-5.45f,2.55f), new(4.15f,2.55f), new(5.45f,-.35f) };
                foreach (var other in sites)
                {
                    if (site == other || p.Count == 0) continue;
                    var n = other - site; var mid = (site + other)*.5f;
                    var clipped = new List<Vector2>();
                    var a0 = p[p.Count - 1]; float da = Vector2.Dot(a0-mid,n);
                    foreach (var q in p)
                    {
                        float db = Vector2.Dot(q-mid,n);
                        if ((da < 0) != (db < 0)) clipped.Add(Vector2.Lerp(a0,q,da/(da-db)));
                        if (db < 0) clipped.Add(q);
                        a0 = q; da = db;
                    }
                    p = clipped;
                }
                if (p.Count < 3) continue;
                for (int j=0; j<p.Count; j++)
                {
                    var q=p[j]; float x=q.x + .45f*q.y - .5f;
                    p[j] = new Vector2(x,q.y*1.57f + (q.y > 2.54f ? .3f*Mathf.Sin(x*2.6f)+R(-.12f,.16f) : 0));
                }
                Flake(p,R(-.39f,-.10f),R(.75f,1.04f),false);
            }

            void Blade(float x,float y,float dx,float dy,float w,float z)
            {
                var foot = new Vector2(x,y); var axis = new Vector2(dx,dy);
                var right = new Vector2(dy,-dx).normalized*w;
                Vector2 Q(float along,float across) => foot+axis*along+right*across;
                Flake(new List<Vector2> { Q(-.1f,-.29f),Q(.30f,-.54f),Q(R(.63f,.92f),-.38f),
                    Q(1,R(-.22f,.26f)),Q(R(.70f,.96f),.34f),Q(.16f,.51f),Q(-.04f,.33f) },z, Mathf.Clamp(w*.96f,.34f,.95f),true);
            }
            for (int j=0;j<17;j++)
            {
                float x = -4.3f + j*.515f + R(-.2f,.2f), y = R(1.28f,2.55f);
                float high = 4.35f + R(-.18f,.74f) + .84f*Mathf.Exp(-Mathf.Pow((x+1.8f)*.9f,2));
                Blade(x,y,R(.12f,1.18f)-.21f*x,high-y,R(.42f,1.14f),R(-.59f,-.15f));
            }
            foreach (int sign in new[]{-1,1})
            {
                for (int j=0;j<11;j++)
                {
                    float x = R(1.45f,4.1f), y=R(-.46f,1.2f);
                    Blade(sign*x,y,-sign*R(.5f,1.94f),R(1.16f,3.60f),R(.26f,.88f),R(-.82f,-.32f));
                }
                for (int j=0;j<11;j++)
                    Blade(sign*R(.22f,3.65f),-.14f,R(-.63f,.63f),R(.30f,1.27f),R(.12f,.57f),R(-1.13f,-.48f));
            }

            o.shards = pieces.ToArray();
            var bc = new GameObject("Glass block").AddComponent<BoxCollider>();
            bc.transform.SetParent(h,false); bc.transform.localPosition = X(0,3,.1f);
            bc.size = X(2*W+1,7,.7f); o.glassBlock = bc; o.glassAt = at;
            o.glassGlow = Kit.Lamp("Glass glow",h,X(0,1.9f,-1.5f),C(.48f,.76f,1f),.64f,6,false,.2f);
            // Join the blocker to the existing level edges even above the banks.
            foreach (int sign in new[]{-1,1})
            {
                var end = new GameObject("Glass bank").AddComponent<BoxCollider>();
                end.gameObject.layer = 9; end.transform.SetParent(h,false);
                end.transform.localPosition = X(sign*12.55f,3,.1f); end.size = X(15,34,.7f);
            }
        }
    }
}
