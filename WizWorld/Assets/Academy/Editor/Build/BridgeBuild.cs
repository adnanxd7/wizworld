using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>What lies beyond the garden: the broken bridge over the mist, the rock on the far side, and the old hall with its sealed door.</summary>
    public static class BridgeBuild
    {
        static Color C(float r, float g, float b) => new Color(r, g, b);
        public static float X => Garden.PathX(120); public const float Y = 3.30f, Z = 113, Len = 25.6f, Front = 154.5f, Up = 3.89f, Tablets = Front - 7.4f;
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        static float N(float x, float z, float f) => Mathf.PerlinNoise(x * f + 71.3f, z * f + 23.9f) - .5f;
        // ---- the long cliff: where its upper edge runs, so that the grass ends just behind it
        const string LONG = "coastal_cliff_01"; static float[] rim; const float CX = 12.6f, CZ = 112.6f, FZ = 139.6f;
        static float Rim(float x)
        {
            if (rim == null) { rim = Enumerable.Repeat(9f, 95).ToArray(); var v = Kit.Set(LONG).pieces.First(q => !q.name.Contains("@")).mesh.vertices; foreach (var p in v) if (p.y > 8.2f) { var i = Mathf.Clamp(Mathf.FloorToInt(p.x) + 46, 0, 94); rim[i] = Mathf.Min(rim[i], p.z); } for (var i = 0; i < 95; i++) if (rim[i] > 8) rim[i] = 0; }
            var f = Mathf.Clamp(x + 45.5f, 0, 93.99f); var k = (int)f; var a = 0f; var w = 0f; for (var j = -1; j <= 2; j++) { var q = Mathf.Clamp(k + j, 0, 94); var g = Mathf.Max(0, 1.6f - Mathf.Abs(f - q)); a += rim[q] * g; w += g; } return a / w;
        }
        public static float RimGarden(float x) => CZ - Rim(CX - x);
        static float RimFar(float x) => FZ + Rim(x - X + 19);
        /// <summary>Height of the ground on the far side.</summary>
        public static float H(float x, float z)
        {
            var a = Mathf.Abs(x - X); var off = S(1.7f, 5, a); var calm = S(9, 5.5f, a) * S(Front - 9.5f, Front - 7, z); var h = Y - .05f + (N(x, z, .22f) * .8f + N(x, z, .7f) * .22f) * off * (1 - calm) + S(7, 11, a) * S(16, 12.5f, a) * S(140, 145, z) * (.8f + N(x, z, .13f) * 2.0f);
            var lip = RimFar(x); h -= S(lip + .95f, lip - 3.2f, z) * 40; h -= S(16.2f, 20.4f, a) * 40; return h;
        }
        static bool Clear(float x, float z, float path) => Mathf.Abs(x - X) > path && !(z > Front - 5.9f && Mathf.Abs(x - X) < 6.8f) && z < Front - .3f && !Slab(x, z);
        static bool Slab(float x, float z) => Mathf.Abs(z - Tablets) < .75f && (Mathf.Abs(x - X) < 1.5f || Mathf.Abs(Mathf.Abs(x - X) - 3.5f) < 1.5f);

        public static void Mats()
        {
            void Like(string n, string from, params object[] change) { var m = Setup.Mat(n, Setup.Get(from).shader.name); m.CopyPropertiesFromMaterial(Setup.Get(from)); Setup.Mat(n, m.shader.name, change); }
            Like("Prop/DoorOak", "Prop/Wood", "_ATint", C(1.37f, 1.29f, 1.09f), "_EdgeTint", C(.42f, .34f, .25f), "_Rough", 1.05f, "_Upright", 1f, "_Sat", .16f); Like("Prop/OldBronze", "Prop/Brass", "_ATint", C(1.9f, 1.45f, .82f), "_Rough", .85f, "_EdgeTint", C(.95f, .74f, .42f));
            Like("Fx/CrystalDeep", "Fx/Crystal"); { var m = Setup.Get("Fx/CrystalDeep"); foreach (var k in new[] { "_GlowA", "_GlowB" }) { var c = Setup.Get("Fx/Crystal").GetColor(k); m.SetColor(k, new Color(c.r * .22f, c.g * .34f, c.b * .36f, c.a)); } }
            Like("Fx/DeepWater", "Fx/PoolWater", "_Clear", 3.2f, "_Bump", .13f, "_Deep", C(.004f, .05f, .065f), "_Shallow", C(.03f, .22f, .26f), "_GlowIn", C(.004f, .10f, .135f), "_Current", new Vector4(0, 0, 0, 0), "_Mirror", 1f);
            Setup.Mat("Fx/Glass", "Academy/Glass", "_Power", 5.5f, "_Dim", .05f, "_Lit", 1f, "_Mid", new Vector4(0, 12, 0, 2.1f)); foreach (var c in "abc") Setup.Mat("Fx/Words_" + c, "Academy/Glow", "_BaseMap", Setup.Tex("Assets/Academy/Art/Fx/words_" + c + ".png"), "_BaseColor", C(.5f, 1.25f, 1.55f), "_Shape", 0f, "_Soft", 0f);
        }
        public static (Mend bridge, Riddle riddle, Riddle door, Transform nave) Shell(Transform garden)
        {
            Mats(); var root = Kit.Group("Beyond the garden", garden); var bridge = Bridge(root); Rock(root); var door = Hall(root); var riddle = Question(root, bridge); return (bridge, riddle, door, Nave());
        }
        // ---- the room behind the door (measured from the front of the hall): the top step, the size of the steps, the water
        public const float Top = 13.51f, Step = .165f, Run = .40f, Pool = -2.15f; public static readonly Vector3 PoolAt = new Vector3(0, Pool, 21.6f);
        public static Grade.G NaveLook() => new Grade.G { exposure = 1.68f, contrast = 13, saturation = 5, bloom = .50f, bloomAt = 1f, vignette = .32f, density = .030f, height = true, baseH = Up - 3, maxH = Up + 16, albedo = C(.80f, .86f, .90f), aniso = .55f, far = 60, analytic = .003f, farColor = C(.09f, .10f, .11f), analyticHeight = false, maxDist = 70, shadows = C(.95f, 1f, 1.06f), highs = C(1.02f, 1f, .97f) };
        static Transform Nave()
        {
            var n = Kit.Group("Nave", null, new Vector3(X, Up, Front)); foreach (var p in Kit.Set("nave").pieces) if (p.name != "shade") Kit.Piece(p, n, false); var teal = C(.24f, .84f, 1f); var gem = Setup.Get("Fx/CrystalDeep");
            void Gem(string c, Vector3 p, Vector3 e, float s) { var o = Kit.Piece("crystals", c, n, p, Quaternion.Euler(e), s, false); o.GetComponent<Renderer>().sharedMaterial = gem; }
            foreach (var s in new[] { -1, 1 }) for (var i = 1; i < 3; i++) { var z = 1.4f + 3.72f * (i + .5f); Kit.Scan("gothic_statue", n, new Vector3(s * 3.16f, .74f, z), new Vector3(0, -90 * s, 0), .86f, null, false); Gem("c5", new Vector3(s * 3.12f, .72f, z + .62f * (i == 1 ? 1 : -1)), new Vector3(0, i * 70 + s * 30, s * 12), .85f); Kit.Lamp("Niche light", n, new Vector3(s * 2.75f, 1.15f, z + .62f * (i == 1 ? 1 : -1)), teal, 4.5f, 4.2f, false, .3f); }
            Gem("c1", new Vector3(1.52f, -2.75f, 20.3f), new Vector3(0, 40, 24), .82f); Gem("c2", new Vector3(-1.58f, -2.35f, 19.2f), new Vector3(0, 160, -28), .85f); Gem("c3", new Vector3(1.66f, -1.62f, 17.4f), new Vector3(0, 20, 50), .9f); Gem("c1", new Vector3(-1.35f, -3.2f, 22.6f), new Vector3(0, 250, -16), .9f);
            var w = GameObject.CreatePrimitive(PrimitiveType.Plane); w.name = "Deep water"; Object.DestroyImmediate(w.GetComponent<Collider>()); w.transform.SetParent(n, false); w.transform.localPosition = PoolAt; w.transform.localScale = new Vector3(.37f, 1, .69f); var wr = w.GetComponent<Renderer>(); wr.sharedMaterial = Setup.Get("Fx/DeepWater"); wr.shadowCastingMode = ShadowCastingMode.Off; w.layer = 4;
            var bn = n.gameObject.AddComponent<Beneath>(); bn.water = wr; bn.deep = Kit.Spot("Depth light", n, new Vector3(0, -2.6f, 22.0f), new Vector3(0, 3.0f, 10.5f), teal, 150, 30, 100, .5f, true, .8f); bn.near = Kit.Lamp("Water glow", n, new Vector3(0, -.6f, 20.2f), teal, 11, 12, false, .3f); Kit.Lamp("Nave air", n, new Vector3(0, 5.6f, 6.6f), C(.66f, .77f, .88f), 34, 14, false, .2f); bn.shape = Shape(n); bn.dust = new[] { new Vector3(.8f, 3.2f, 16), new Vector3(-1.1f, 4.4f, 14), new Vector3(.4f, 2.6f, 18), new Vector3(-.6f, 8.2f, 10.6f) };
            BoxCollider B(string name, Vector3 c, Vector3 s, int layer = 0) { var b = new GameObject(name).AddComponent<BoxCollider>(); b.gameObject.layer = layer; b.transform.SetParent(n, false); b.transform.localPosition = c; b.size = s; return b; }
            const float P0 = WatchBuild.At - 1.95f, P1 = WatchBuild.At + 1.95f; B("nave floor", new Vector3(0, -.5f, (1.3f + P0) / 2), new Vector3(6.6f, 1, P0 - 1.3f)); B("nave floor", new Vector3(0, -.5f, (P1 + Top) / 2), new Vector3(6.6f, 1, Top - P1)); foreach (var s in new[] { -1, 1 }) B("nave floor", new Vector3(s * 2.625f, -.5f, WatchBuild.At), new Vector3(1.35f, 1, 3.9f)); B("ward bed", new Vector3(0, -.70f, WatchBuild.At), new Vector3(3.9f, 1, 3.9f)); B("nave wall", new Vector3(0, 7.4f, 12.95f), new Vector3(6.6f, 3.6f, .9f)); for (var i = 0; i < 20; i++) B("nave step", new Vector3(0, -(i + 1) * Step - .5f, Top + (i + .5f) * Run), new Vector3(3.7f, 1, Run));
            foreach (var s in new[] { -1, 1 }) { B("nave wall", new Vector3(s * 3.25f, 4, 7.2f), new Vector3(1.05f, 9, 12.4f)); B("nave wall", new Vector3(s * 2.48f, 3, 12.86f), new Vector3(1.40f, 6, 1.0f)); B("nave wall", new Vector3(s * 2.22f, 0, 19.1f), new Vector3(1, 12, 11.9f)); } B("Edge", new Vector3(0, 0, 20.4f), new Vector3(4, 9, .8f), 9);
            var pr = new GameObject("Nave reflections").AddComponent<ReflectionProbe>(); pr.transform.SetParent(n, false); pr.transform.localPosition = new Vector3(0, 2.6f, 8.5f); pr.center = new Vector3(0, 1.6f, 4.2f); pr.size = new Vector3(8.4f, 14, 25); pr.resolution = 128; pr.boxProjection = true; pr.hdr = true; pr.nearClipPlane = .2f; pr.farClipPlane = 60; pr.importance = 5; pr.blendDistance = 1; pr.clearFlags = ReflectionProbeClearFlags.SolidColor; pr.backgroundColor = Color.black; WatchBuild.Put(n, bn); return n;
        }
        /// <summary>A long ridged back, drawn only into the shadows.</summary>
        static Transform Shape(Transform n)
        {
            var v = new List<Vector3>(); var t = new List<int>(); const int L = 44, R = 12; float Half(float u) => 1.05f * Mathf.Pow(Mathf.Sin(Mathf.Pow(u, .62f) * Mathf.PI), .8f) + .04f;
            for (var i = 0; i <= L; i++) { var u = i / (float)L; var h = Half(u); for (var j = 0; j <= R; j++) { var a = j / (float)R * Mathf.PI * 2; v.Add(new Vector3(4.4f - u * 9.4f, Mathf.Sin(a) * h * (Mathf.Sin(a) > 0 ? 1 : .7f) + .35f * Mathf.Sin(u * 5), Mathf.Cos(a) * h * .75f)); if (i < L && j < R) { var k = i * (R + 1) + j; t.AddRange(new[] { k, k + 1, k + R + 2, k, k + R + 2, k + R + 1, k, k + R + 2, k + 1, k, k + R + 1, k + R + 2 }); } } }
            for (var i = 3; i < L - 3; i += 3) { var u = i / (float)L; var h = Half(u); var x = 4.4f - u * 9.4f; var y = h + .35f * Mathf.Sin(u * 5) - .08f; var k = v.Count; v.Add(new Vector3(x + .20f, y, 0)); v.Add(new Vector3(x - .22f, y, 0)); v.Add(new Vector3(x - .42f, y + .22f + .34f * h, 0)); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 1 }); }
            var m = new Mesh { name = "beneath" }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); var g = Garden.Show("Shape", n, TreeMaker.Save(m, "beneath"), Setup.Get("Stone/Mortar"), false); g.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly; return g.transform;
        }
        internal static Mend Bridge(Transform root)
        {
            var g = Kit.Group("Bridge", root, new Vector3(X, Y, Z)); var whole = Kit.Group("Mended", g); GameObject walk = null;
            foreach (var p in Kit.Set("bridge").pieces) { if (p.name.StartsWith("fix")) Kit.Piece(p, g, true); else if (p.name.StartsWith("done")) Kit.Piece(p, whole, false); else if (p.name == "walk") { walk = Kit.Piece(p, g, true); Object.DestroyImmediate(walk.GetComponent<MeshRenderer>()); } }
            var kind = new Dictionary<string, string>(); foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText("Assets/Academy/Art/Models/bridge_kinds.json"), "\"(b_\\d+)\": \"(\\w+)\"")) kind[m.Groups[1].Value] = m.Groups[2].Value;
            var loose = Kit.Group("Fallen stones", g); var c = CaveBuild.JsonCentres("bridge_move"); var ps = Kit.Set("bridge_move").pieces.ToArray(); var n = ps.Length; var t = loose.gameObject.AddComponent<SpellTarget>(); t.spell = Spell.Restora; t.label = "Broken bridge"; t.centre = new Vector3(0, -1.2f, 12.8f); t.size = 3.6f; t.reach = 32; t.ready = false; var md = loose.gameObject.AddComponent<Mend>(); md.stones = new Transform[n]; md.home = new Vector3[n]; md.heapPos = new Vector3[n]; md.heapRot = new Quaternion[n]; md.when = new float[n]; md.fromBelow = true; md.each = 2.5f; md.total = 11.8f; md.whole = whole.gameObject;
            var r = new System.Random(19); float R(float a, float b) => a + (float)r.NextDouble() * (b - a);
            for (var i = 0; i < n; i++)
            {
                var o = Kit.Piece(ps[i], loose, false); var h = c[ps[i].name]; o.transform.localPosition = h; o.GetComponent<Renderer>().enabled = false; md.stones[i] = o.transform; md.home[i] = h; md.heapPos[i] = h + new Vector3(R(-5, 5), -R(24, 33), R(-4, 4)); md.heapRot[i] = Quaternion.Euler(R(0, 360), R(0, 360), R(0, 360));
                var crown = h.z < 12.8f ? 6.5f : 19.1f; var k = Mathf.Clamp01(Mathf.Abs(h.z - crown) / 4.2f); var along = Mathf.Clamp01(h.z / Len);
                md.when[i] = Mathf.Clamp01(kind[ps[i].name] switch { "arch" => Mathf.Lerp(.40f, 0, k) + R(0, .04f), "key" => .46f + R(0, .02f), "side" => Mathf.Lerp(.60f, .30f, k) + Mathf.Clamp(h.y + 3, 0, 3) * .02f + R(0, .03f), "deck" => .50f + .25f * along + R(0, .025f), "edge" => .48f + .25f * along + R(0, .025f), "wall" => .66f + .24f * along + R(0, .03f), _ => .74f + .23f * along + R(0, .03f) });
            }
            whole.gameObject.SetActive(false);
            BoxCollider Wall(string name, Vector3 p, Vector3 s) { var b = new GameObject(name).AddComponent<BoxCollider>(); b.gameObject.layer = 9; b.transform.SetParent(g, false); b.transform.localPosition = p; b.size = s; return b; }
            md.block = Wall("Closed way", new Vector3(0, 3, 1.75f), new Vector3(4.4f, 9, .6f)); foreach (var s in new[] { -1, 1 }) { Wall("Edge", new Vector3(s * 2.0f, 3, Len / 2 + .2f), new Vector3(.55f, 9, Len + 1.2f)); Wall("Edge", new Vector3(s * 17.1f, 4, -.4f), new Vector3(30, 20, 1)); } md.solid = new Collider[] { walk.GetComponent<Collider>() }; walk.GetComponent<Collider>().enabled = false; return md;
        }
        /// <summary>The rock on the far side, with the ground on top and cliffs falling away into the mist.</summary>
        static void Rock(Transform root)
        {
            var x = X; var g = Kit.Group("Far side", root); Garden.Show("Ground far", g, Garden.Sheet("far_ground", x - 21, x + 21, 131.5f, 165, .42f, H, (a, b) => H(a, b) > Y - 1.7f, (a, b) => .4f), Setup.Get("Stone/GardenGround"), true);
            float Edge(float a, float b) => (1 - S(1.15f, 1.72f, Mathf.Abs(a - x) + N(a, b, 1.3f) * .5f)); Garden.Show("Cobbled path far", g, Garden.Sheet("far_path", x - 2.2f, x + 2.2f, 138.6f, Front - 5.1f, .055f, (a, b) => H(a, b) + Mathf.Lerp(-.14f, .055f, Edge(a, b)), (a, b) => Edge(a, b) > .02f, Edge), Setup.Get("Stone/Cobbles"), false);
            foreach (var q in Cliffs) Kit.Scan(q.id, g, new Vector3(x + q.x, q.y, q.z), new Vector3(q.pitch, q.yaw, q.roll), q.s, null, false, .004f);
            // the long cliff, in two steps, under both edges and round the sides of the far rock
            const string L = LONG; Kit.Scan(L, g, new Vector3(CX, -6.3f, CZ), new Vector3(0, 180, 0), 1, null, false, .004f); Kit.Scan(L, g, new Vector3(-14, -15.6f, 114.2f), new Vector3(0, 180, 0), 1.1f, null, false, .004f);
            foreach (var (px, py, pz, yaw, sc, a, b) in new[] { (0f, -6.3f, FZ, 0f, 1f, 1f, 37f), (0f, -15.6f, 138.2f, 0f, 1.12f, -36f, 2f), (-16.8f, -6.2f, 154f, 90f, 1f, -46f, -13f), (16.8f, -6.2f, 154f, 270f, 1f, 13f, 46f), (-17.8f, -15.6f, 154f, 90f, 1.1f, 6f, 38f), (17.8f, -15.6f, 154f, 270f, 1.1f, -38f, -6f) }) Length(L, g, new Vector3(x + px, py, pz), new Vector3(0, yaw, 0), sc, a, b);
            Garden.Blades(g, new System.Random(31), "far_blades_", x - 18, x + 18, 135, 153, H, (a, b, w) => Clear(a, b, w)); Plants(g);
            // two trees beside the hall
            var mats = new[] { Setup.Get("Tree/Bark"), Setup.Get("Tree/Amber") }; var i = 0; foreach (var (a, z, k, s) in new[] { (-9.6f, 146.6f, 2, .95f), (11.2f, 145.0f, 0, .85f) }) { var o = Garden.Show("Tree far " + i++, g, Garden.Trees[k], mats[0], false); o.GetComponent<MeshRenderer>().sharedMaterials = mats; o.transform.localPosition = new Vector3(x + a, H(x + a, z) - .05f, z); o.transform.localRotation = Quaternion.Euler(0, a * 77, 0); o.transform.localScale = Vector3.one * s; var cc = o.AddComponent<CapsuleCollider>(); cc.radius = .34f; cc.height = 5; cc.center = new Vector3(0, 2.2f, 0); }
            void Stop(Vector3 p, Vector3 s) { var b = new GameObject("Edge").AddComponent<BoxCollider>(); b.gameObject.layer = 9; b.transform.SetParent(g, false); b.transform.localPosition = p; b.size = s; }
            Stop(new Vector3(x - 13.2f, 8, 148), new Vector3(1, 20, 22)); Stop(new Vector3(x + 13.2f, 8, 148), new Vector3(1, 20, 22)); foreach (var s in new[] { -1, 1 }) Stop(new Vector3(x + s * 9.2f, 8, 139.5f), new Vector3(14, 20, 1));
        }
        /// <summary>A length of the long cliff, cut out between two places along it.</summary>
        static GameObject Length(string id, Transform parent, Vector3 pos, Vector3 euler, float scale, float x0, float x1)
        {
            var p = Kit.Set(id).pieces.First(q => !q.name.Contains("@")); var name = "cut_" + id + "_" + Mathf.RoundToInt(x0) + "_" + Mathf.RoundToInt(x1); var v = p.mesh.vertices; var mid = (x0 + x1) / 2; var map = new int[v.Length]; var keep = new List<int>(); for (var i = 0; i < v.Length; i++) { map[i] = -1; if (v[i].x > x0 && v[i].x < x1) { map[i] = keep.Count; keep.Add(i); } }
            T[] Pick<T>(T[] a) => a.Length == 0 ? a : keep.Select(i => a[i]).ToArray(); var m = new Mesh { name = name, indexFormat = IndexFormat.UInt32 }; m.vertices = keep.Select(i => v[i] - Vector3.right * mid).ToArray(); m.normals = Pick(p.mesh.normals); m.tangents = Pick(p.mesh.tangents); m.colors = Pick(p.mesh.colors); m.uv = Pick(p.mesh.uv); var rest = new List<Vector4>(); p.mesh.GetUVs(1, rest); if (rest.Count > 0) m.SetUVs(1, keep.Select(i => rest[i]).ToList()); m.subMeshCount = p.mesh.subMeshCount;
            for (var s = 0; s < p.mesh.subMeshCount; s++) { var t = p.mesh.GetTriangles(s); var o = new List<int>(); for (var i = 0; i < t.Length; i += 3) if (map[t[i]] >= 0 && map[t[i + 1]] >= 0 && map[t[i + 2]] >= 0) { o.Add(map[t[i]]); o.Add(map[t[i + 1]]); o.Add(map[t[i + 2]]); } m.SetTriangles(o, s); }
            m.RecalculateBounds(); var g = Garden.Show(name, parent, TreeMaker.Save(m, name), null, false); g.GetComponent<MeshRenderer>().sharedMaterials = Kit.Mats(p); g.transform.localPosition = pos; g.transform.localEulerAngles = euler; g.transform.localScale = Vector3.one * scale; return g;
        }
        /// <summary>For trying out rocks in the open scene, without saving: "id,x,y,z,pitch,yaw,roll,scale[,from,to];..."</summary>
        public static string Try(string list)
        {
            var old = GameObject.Find("Trying"); if (old) Object.DestroyImmediate(old); var g = new GameObject("Trying").transform; foreach (var l in list.Split(';')) { if (l.Length < 3) continue; var q = l.Split(','); float F(int i) => float.Parse(q[i], System.Globalization.CultureInfo.InvariantCulture); if (q.Length > 9) Length(q[0], g, new Vector3(F(1), F(2), F(3)), new Vector3(F(4), F(5), F(6)), F(7), F(8), F(9)); else Kit.Scan(q[0], g, new Vector3(F(1), F(2), F(3)), new Vector3(F(4), F(5), F(6)), F(7), null, false, .004f); } return "tried " + g.childCount;
        }
        static void Plants(Transform root)
        {
            Garden.Plants(root, new System.Random(8), "far_", .42f, X - 15, X + 15, 139.5f, Front - .6f, H, (a, b, w) => Clear(a, b, w));
            foreach (var (a, z, s, k) in new[] { (-5.6f, 141.8f, .9f, 1), (6.4f, 143.6f, 1.2f, 3), (-10.6f, 150.2f, 1.3f, 4), (9.4f, 151.0f, 1.1f, 5), (-8.2f, 140.4f, .8f, 6) }) Kit.Scan("rock_moss_set_01", root, new Vector3(X + a, H(X + a, z) - .22f * s, z), new Vector3(0, a * 91 + (k == 1 || k == 3 ? 150 : 0), 0), s, "rock_moss_set_01_rock0" + k, true, .004f);
        }
        struct Cl { public string id; public float x, y, z, yaw, s, pitch, roll; } static Cl K(string id, float x, float y, float z, float yaw, float s, float pitch = 0, float roll = 0) => new Cl { id = id, x = x, y = y, z = z, yaw = yaw + 180, s = s, pitch = pitch, roll = roll };
        static Cl[] Cliffs => new[]
        {
            // behind the hall
            K("mountainside", -14.4f, 7, 163, 180, 1.9f), K("mountainside", 1.5f, 10.6f, 177, 180, 2.1f), K("namaqualand_cliff_02", -19, 1.6f, 155, 215, 1.5f), K("namaqualand_cliff_02", 20, 1.2f, 159, 150, 1.4f),
        };
        /// <summary>Shows the finished bridge in the editor, for pictures: 1 or 0.</summary>
        public static string Show(string on) { var m = Object.FindObjectsByType<Mend>(FindObjectsInactive.Include).First(q => q.fromBelow); m.whole.SetActive(on == "1"); return on; }
        static Riddle Hall(Transform root)
        {
            var g = Kit.Group("Old hall", root, new Vector3(X, Up, Front)); var rd = g.gameObject.AddComponent<Riddle>(); rd.right = 0; AMeshSet.Piece P(string n) => Kit.Set("front").Find(n);
            foreach (var p in Kit.Set("front").pieces) if (p.name.StartsWith("front")) Kit.Piece(p, g, true); var gl = Kit.Piece(P("glass"), g, false, ShadowCastingMode.Off); rd.glass = gl.GetComponent<Renderer>();
            Transform Leaf(string n, float x) { var h = Kit.Group(n, g, new Vector3(x, 0, 1.02f)); var o = Kit.Piece(P(n), h, true).GetComponent<Renderer>(); o.sharedMaterials = o.sharedMaterials.Select(m => m.name == "Wood" ? Setup.Get("Prop/DoorOak") : m.name == "Brass" ? Setup.Get("Prop/OldBronze") : m).ToArray(); return h; } rd.leafL = Leaf("leaf_l", -2.19f); rd.leafR = Leaf("leaf_r", 2.19f);
            { var o = Kit.Group("Seal", g, new Vector3(0, 0, .6f)); var t = o.gameObject.AddComponent<SpellTarget>(); t.spell = Spell.Restora; t.label = "Sealed door"; t.centre = new Vector3(0, 3.4f, 0); t.size = 2.6f; t.reach = 22; rd.slabs = new[] { new Riddle.Slab { target = t, why = "" } }; }
            // light that comes on behind the round window; soft light thrown back by the mist; and two boxes that keep the sun out of the room behind
            rd.lights = new[] { Kit.Lamp("Window light", g, new Vector3(0, 12, -2.6f), C(.35f, .75f, 1f), 26, 14, false, .5f) }; Kit.Lamp("Mist light", g, new Vector3(-3, 7.5f, -17), C(1f, .94f, .84f), 130, 34, false, 0);
            foreach (var (c, s) in new[] { (new Vector3(0, 5.2f, 6.7f), new Vector3(9.4f, 13.2f, 12.7f)), (new Vector3(0, .9f, 19.2f), new Vector3(6.4f, 11.4f, 13.2f)) }) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); q.name = "Shade"; Object.DestroyImmediate(q.GetComponent<Collider>()); q.transform.SetParent(g, false); q.transform.localPosition = c; q.transform.localScale = s; var qr = q.GetComponent<Renderer>(); qr.sharedMaterial = Setup.Get("Stone/Mortar"); qr.shadowCastingMode = ShadowCastingMode.ShadowsOnly; } return rd;
        }
        /// <summary>Three stones before the broken bridge carry three answers; the right one wakes the bridge.</summary>
        static Riddle Question(Transform root, Mend bridge)
        {
            var at = new Vector3(Garden.PathX(109), Y, 109f); var g = Kit.Group("Question", root, at); var rd = g.gameObject.AddComponent<Riddle>(); rd.question = "Which sentence is grammatically correct?"; rd.aloud = "The ruins were abandoned."; rd.right = 1; rd.then = bridge; rd.gift = (int)Spell.Restora; rd.byHand = true; AMeshSet.Piece P(string n) => Kit.Set("front").Find(n);
            var why = new[] { "\"Ruins\" means more than one, so \"was\" cannot follow it. Look for \"were\".", "", "\"Is\" goes with one thing, and with now. The ruins are many, and it happened long ago: \"were\"." }; rd.slabs = new Riddle.Slab[3];
            for (var i = 0; i < 3; i++)
            {
                var x = (i - 1) * 3.3f; var z = i == 1 ? .35f : 0; var s = Kit.Group("Tablet " + "ABC"[i], g, new Vector3(x, Garden.H(at.x + x, at.z + z) - at.y - .05f, z)); s.localRotation = Quaternion.Euler(0, (i - 1) * 13, 0); Kit.Piece(P("tablet"), s, false); var bx = s.gameObject.AddComponent<BoxCollider>(); bx.center = new Vector3(0, .92f, 0); bx.size = new Vector3(2.1f, 1.9f, .6f);
                var w = GameObject.CreatePrimitive(PrimitiveType.Quad); w.name = "Words"; Object.DestroyImmediate(w.GetComponent<Collider>()); w.transform.SetParent(s, false); w.transform.localPosition = new Vector3(0, .92f, -.176f); w.transform.localScale = new Vector3(1.64f, .846f, 1); var wr = w.GetComponent<Renderer>(); wr.sharedMaterial = Setup.Get("Fx/Words_" + "abc"[i]); wr.shadowCastingMode = ShadowCastingMode.Off;
                var t = s.gameObject.AddComponent<SpellTarget>(); t.spell = Spell.Restora; t.label = "Answer " + "ABC"[i]; t.centre = new Vector3(0, .92f, -.2f); t.size = .95f; t.reach = 18; rd.slabs[i] = new Riddle.Slab { target = t, words = wr, why = why[i] };
            }
            return rd;
        }
    }
}
