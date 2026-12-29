using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>The old ward in the floor of the hall, the creature that waits below, the professor's shield and the barrier of light. Measured in the hall's frame.</summary>
    public static class WatchBuild
    {
        static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);
        public const float At = 8.84f, Sheet = 12.9f; const string CV = "Assets/Academy/Art/Tex/carve/";

        public static void Mats()
        {
            var m = Setup.Mat("Carve/ward", "Academy/Stone"); m.CopyPropertiesFromMaterial(Setup.Get("Stone/Slab")); Setup.Mat("Carve/ward", "Academy/Stone", "_Carve", Setup.Tex(CV + "ward_data.png"), "_Carved", 1, "_CARVED", true, "_CarveStr", 1.7f, "_CarveGlow", C(0, 0, 0, 1), "_ATint", C(.50f, .485f, .455f), "_Moss", .12f, "_WorldGrain", 0, "ACADEMY_REST_WS", false, "_Var", .12f);
            Setup.Mat("Fx/Dust", "Academy/Smoke", "_BaseColor", C(.46f, .41f, .345f, .40f)); Setup.Mat("Fx/Barrier", "Academy/Barrier", "_Flow", Setup.Tex("Assets/Academy/Art/Fx/flow_data.png"), "_Signs", Setup.Tex(CV + "ward_data.png"), "_BaseColor", C(.30f, 1.00f, 1.45f), "_Edge", C(1.1f, 2.9f, 3.5f), "_Top", 5.45f, "_Middle", new Vector4(0, 2.35f, 3.1f, 0));
            var g = Setup.Mat("Fx/Heart", "Academy/Crystal"); g.CopyPropertiesFromMaterial(Setup.Get("Fx/Crystal")); foreach (var k in new[] { "_GlowA", "_GlowB" }) { var c = Setup.Get("Fx/Crystal").GetColor(k); g.SetColor(k, new Color(c.r * .62f, c.g * .75f, c.b * .75f, c.a)); }
        }
        /// <summary>A pointed arch filled with a fine net; the colour's red says how far each point is from the edge, in metres.</summary>
        static Mesh Sheet3(float w, float spring, float k)
        {
            float r = w * k, c = r - w / 2, top = spring + Mathf.Sqrt(r * r - c * c); float Half(float y) { if (y <= spring) return w / 2; var d = r * r - (y - spring) * (y - spring); return d > 0 ? Mathf.Max(0, Mathf.Sqrt(d) - c) : 0; }
            var edge = new List<Vector2>(); for (var i = 0; i <= 60; i++) { var y = top * i / 60f; edge.Add(new Vector2(Half(y), y)); } float Far(Vector2 p) { p.x = Mathf.Abs(p.x); var best = p.y; for (var i = 0; i + 1 < edge.Count; i++) { var a = edge[i]; var e = edge[i + 1] - a; best = Mathf.Min(best, (p - a - e * Mathf.Clamp01(Vector2.Dot(p - a, e) / e.sqrMagnitude)).magnitude); } return best; }
            const int NX = 24, NY = 56; var v = new List<Vector3>(); var u = new List<Vector2>(); var col = new List<Color>(); var t = new List<int>(); for (var j = 0; j <= NY; j++) { var y = top * Mathf.Sin(j / (float)NY * Mathf.PI * .5f); var h = Half(y); for (var i = 0; i <= NX; i++) { var s = i / (float)NX * 2 - 1; s = Mathf.Sin(s * Mathf.PI * .5f); var p = new Vector2(s * h, y); v.Add(p); u.Add(p); col.Add(new Color(j == NY ? 0 : Far(p), 0, 0, 1)); } }
            for (var j = 0; j < NY; j++) for (var i = 0; i < NX; i++) { var q = j * (NX + 1) + i; t.AddRange(new[] { q, q + NX + 1, q + 1, q + 1, q + NX + 1, q + NX + 2 }); } var m = new Mesh { name = "barrier" }; m.SetVertices(v); m.SetUVs(0, u); m.SetColors(col); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); return TreeMaker.Save(m, "barrier");
        }
        /// <summary>The rough bed under the stones, a little uneven.</summary>
        static Mesh Disc(float r)
        {
            var v = new List<Vector3>(); var t = new List<int>(); const int N = 40, M = 14; for (var j = 0; j <= M; j++) for (var i = 0; i < N; i++) { var a = i * Mathf.PI * 2 / N; var q = r * j / M; var x = Mathf.Cos(a) * q; var z = Mathf.Sin(a) * q; v.Add(new Vector3(x, (Mathf.PerlinNoise(x * 2.7f + 9, z * 2.7f + 4) - .6f) * .05f + (Mathf.PerlinNoise(x * 9 + 3, z * 9 + 7) - .5f) * .022f, z)); }
            for (var j = 0; j < M; j++) for (var i = 0; i < N; i++) { int a = j * N + i, b = j * N + (i + 1) % N, c = a + N, d = b + N; t.AddRange(new[] { a, b, c, b, d, c }); } var m = new Mesh { name = "ward_bed" }; m.SetVertices(v); m.SetTriangles(t, 0); m.SetColors(v.ConvertAll(q => new Color(.62f, .1f, .2f, .5f))); m.SetUVs(0, v.ConvertAll(q => new Vector2(q.x, q.z))); m.SetUVs(1, v.ConvertAll(q => new Vector4(q.x, q.y, q.z, 0))); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); return TreeMaker.Save(m, "ward_bed");
        }
        /// <summary>A long six-sided crystal, pointed at both ends.</summary>
        static Mesh Heart()
        {
            var v = new List<Vector3>(); var t = new List<int>(); var col = new List<Color>(); Vector3 P(int i, float y, float r) => new Vector3(Mathf.Cos(i * Mathf.PI / 3) * r, y, Mathf.Sin(i * Mathf.PI / 3) * r); void Tri(Vector3 a, Vector3 b, Vector3 c) { var k = v.Count; v.AddRange(new[] { a, b, c }); t.AddRange(new[] { k, k + 1, k + 2 }); foreach (var q in new[] { a, b, c }) col.Add(new Color(.9f, 1, 0, Mathf.InverseLerp(-.34f, .34f, q.y))); }
            for (var i = 0; i < 6; i++) { Vector3 a = P(i, -.12f, .105f), b = P(i + 1, -.12f, .105f), c = P(i, .10f, .125f), d = P(i + 1, .10f, .125f); Tri(new Vector3(0, -.36f, 0), a, b); Tri(a, c, b); Tri(b, c, d); Tri(c, new Vector3(0, .34f, 0), d); } var m = new Mesh { name = "heart" }; m.SetVertices(v); m.SetTriangles(t, 0); m.SetColors(col); m.SetUVs(0, v.ConvertAll(q => new Vector2(q.x + q.z, q.y))); m.SetUVs(1, v.ConvertAll(q => new Vector4(q.x, q.y, q.z, 0))); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); return TreeMaker.Save(m, "ward_heart");
        }

        public static Watcher Put(Transform n, Beneath bn)
        {
            Mats(); Setup.BeastMats(); var w = n.gameObject.AddComponent<Watcher>(); w.beneath = bn; w.sheet = Sheet;
            // ---- the ward: two rings and a hub, shaken out of their bed
            var g = Kit.Group("Old ward", n, new Vector3(0, 0, At)); var set = Kit.Set("ward"); var c = CaveBuild.JsonCentres("ward"); var frame = Kit.Piece("ward", "ward_frame", g, c["ward_frame"], Quaternion.identity); { var bed = Kit.Group("Bed", g, new Vector3(0, -.198f, 0)); bed.gameObject.AddComponent<MeshFilter>().sharedMesh = Disc(1.66f); bed.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Setup.Get("Stone/Mortar"); } var loose = Kit.Group("Broken seal", g); Transform outer = Kit.Group("Outer ring", g), inner = Kit.Group("Inner ring", g), hub = Kit.Group("Hub", g);
            var st = new List<Transform>(); foreach (var p in set.pieces) if (p.name != "ward_frame") { var o = Kit.Piece(p, loose, true); o.transform.localPosition = c[p.name]; o.GetComponent<MeshCollider>().convex = true; st.Add(o.transform); }
            var t = loose.gameObject.AddComponent<SpellTarget>(); t.spell = Spell.Restora; t.label = "Broken seal"; t.centre = new Vector3(0, .22f, 0); t.size = 1.7f; t.reach = 14; t.wide = 24; t.ready = false; var m = loose.gameObject.AddComponent<Mend>(); m.each = 1.15f; m.total = 3.3f; m.back = 0; m.lastStep = new Vector3(0, .9f, 0); m.done1 = new Vector3(0, .7f, 0); var N = st.Count; m.stones = st.ToArray(); m.home = st.Select(s => s.localPosition).ToArray(); m.heapPos = new Vector3[N]; m.heapRot = new Quaternion[N];
            var r = new System.Random(11); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var used = new List<(Vector2 p, float r, float y)>();
            for (var i = 0; i < N; i++)
            {
                var b = st[i].GetComponent<MeshFilter>().sharedMesh.bounds; var big = Mathf.Max(b.size.x, b.size.z) * .5f; var h = b.size.y * .5f; var home = m.home[i]; var stay = i % 5 == 1 || i % 7 == 3; Vector3 pos = home; Quaternion rot = Quaternion.identity;
                if (stay) { pos = home + new Vector3(R(-.07f, .07f), -.035f, R(-.07f, .07f)); rot = Quaternion.Euler(R(-6, 6), R(-10, 10), R(-6, 6)); }
                else for (var k = 0; k < 60; k++)
                {
                    var side = r.Next(2) * 2 - 1; var zone = r.Next(10); Vector2 p = zone < 6 ? new Vector2(side * R(1.95f, 2.5f), R(-3.0f, 3.1f)) : zone < 8 ? new Vector2(R(-1.4f, 1.4f), R(-1.3f, 1.3f)) : new Vector2(side * R(.95f, 2.3f), R(2.15f, 3.2f)); var pit = p.magnitude < 1.25f; var y = pit ? -.20f : 0f; var free = true; foreach (var q in used) { var d = (q.p - p).magnitude; if (d < (q.r + big) * .80f) { free = false; if (k > 40 && d < q.r * .9f) y = Mathf.Max(y, q.y); } } if (!free && k <= 40) continue;
                    var lean = Mathf.Abs(p.x) > 2.42f && r.Next(3) == 0; pos = new Vector3(p.x, y + h + .012f, p.y); rot = Quaternion.Euler(R(-4, 4), R(0, 360), R(-4, 4)); if (lean) { pos.y = big * .80f; pos.x = side * 2.50f; rot = Quaternion.Euler(0, 0, side * 66) * Quaternion.Euler(0, R(0, 360), 0); } used.Add((p, big, y + h * 2)); break;
                }
                m.heapPos[i] = pos; m.heapRot[i] = rot; st[i].localPosition = pos; st[i].localRotation = rot;
            }
            Transform[] Of(string s) => st.Where(x => x.name.StartsWith(s)).ToArray(); var wd = g.gameObject.AddComponent<Ward>(); wd.outer = outer; wd.inner = inner; wd.hub = hub; wd.outerStones = Of("ward_a"); wd.innerStones = Of("ward_b"); wd.hubStones = Of("ward_c"); wd.glow = Kit.Lamp("Ward light", g, new Vector3(0, 1.9f, 0), C(.36f, .86f, 1f), 1, 9, false, .5f);
            var gem = Kit.Group("Heart", g, new Vector3(0, -.02f, 0)); gem.gameObject.AddComponent<MeshFilter>().sharedMesh = Heart(); gem.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Setup.Get("Fx/Heart"); wd.gem = gem; var gd = new GameObject("Guard").AddComponent<CapsuleCollider>(); gd.gameObject.layer = 9; gd.transform.SetParent(g, false); gd.transform.localPosition = new Vector3(0, 1.5f, 0); gd.radius = 1.72f; gd.height = 6.5f; gd.enabled = false; wd.guard = gd; w.seal = m; w.ward = wd;
            // ---- the shield over the two, and the walls that keep you under it
            BoxCollider Wall(string name, Transform on, Vector3 p, float yaw, Vector3 size) { var b = new GameObject(name).AddComponent<BoxCollider>(); b.gameObject.layer = 9; b.transform.SetParent(on, false); b.transform.localPosition = p; b.transform.localRotation = Quaternion.Euler(0, yaw, 0); b.size = size; return b; }
            var s0 = GameObject.CreatePrimitive(PrimitiveType.Sphere); s0.name = "Shield"; Object.DestroyImmediate(s0.GetComponent<Collider>()); s0.transform.SetParent(n, false); s0.transform.localPosition = w.dome; s0.transform.localScale = Vector3.one * (w.radius * 2); var sr = s0.GetComponent<Renderer>(); sr.sharedMaterial = Setup.Mat("Fx/Shield", "Academy/Shield", "_BaseColor", C(.27f, .66f, 1.45f), "_Edge", C(2.6f, 1.8f, .75f)); sr.shadowCastingMode = ShadowCastingMode.Off; sr.receiveShadows = false; sr.enabled = false; w.shield = sr; w.shieldLight = Kit.Lamp("Shield light", n, w.dome + new Vector3(0, 1.85f, .9f), C(.42f, .72f, 1f), 9, 9, false, .4f);
            w.line = Wall("Stay behind", n, new Vector3(0, 2.5f, 6.95f), 0, new Vector3(6.6f, 5, .3f)); w.ring = Enumerable.Range(0, 10).Select(i => (Collider)Wall("Under the shield", n, w.dome + Quaternion.Euler(0, i * 36, 0) * new Vector3(0, 1.5f, 1.92f), i * 36, new Vector3(1.32f, 3, .3f))).ToArray();
            // ---- the barrier in the archway
            var bo = Kit.Group("Barrier", n, new Vector3(0, 0, Sheet)); bo.gameObject.AddComponent<MeshFilter>().sharedMesh = Sheet3(3.52f, 2.7f, .85f); var br = bo.gameObject.AddComponent<MeshRenderer>(); br.sharedMaterial = Setup.Get("Fx/Barrier"); br.shadowCastingMode = ShadowCastingMode.Off; br.receiveShadows = false; br.enabled = false; w.barrier = br; w.barrierLight = Kit.Lamp("Barrier light", n, new Vector3(0, 2.3f, Sheet - .45f), C(.30f, .86f, 1f), 9, 8, false, .4f); w.way = Wall("Closed by light", n, new Vector3(0, 2.7f, Sheet), 0, new Vector3(3.9f, 5.6f, .22f));
            // ---- what waits below
            var gu = Creatures.Guardian(n); gu.name = "The watcher"; gu.transform.localScale = Vector3.one * 1.15f; gu.transform.localPosition = new Vector3(0, -3.3f, 21.6f); gu.transform.localRotation = Quaternion.Euler(0, 180, 0); var pr = gu.AddComponent<Prowler>(); pr.frame = n; pr.top = BridgeBuild.Top; pr.run = BridgeBuild.Run; pr.rise = BridgeBuild.Step; pr.steps = 20; pr.skin = gu.GetComponentInChildren<SkinnedMeshRenderer>(); pr.glowing = Mathf.Max(0, System.Array.FindIndex(pr.skin.sharedMaterials, x => x && x.name.EndsWith("Guardian"))); pr.eyes = new[] { gu.transform.Deep("EyeL"), gu.transform.Deep("EyeR") }; var hd = gu.transform.Deep("head"); pr.fire = Kit.Lamp("Fire within", hd, new Vector3(0, -.10f, .62f), C(1f, .50f, .16f), 6, 6.5f, false, .5f); w.beast = pr; gu.SetActive(false); return w;
        }
    }
}
