using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    /// <summary>The opening of the story, set two kilometres above the level: mountains, a sea of clouds, the academy far off, the flying carriage and the dragon.</summary>
    public static class FlightBuild
    {
        public const float Up = 2000; public static readonly Quaternion SunTurn = Quaternion.Euler(21, 240, 0); static Vector4 SunDir { get { var d = -(SunTurn * Vector3.forward); return new Vector4(d.x, d.y, d.z, 0); } } public static readonly Vector3 AcademyAt = new Vector3(440, 168, 1690); static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);
        public static Grade.G Look() { var g = Garden.Look(); g.fog = false; g.exposure = .34f; g.bloom = .34f; g.bloomAt = 1.15f; g.contrast = 20; g.saturation = 9; g.vignette = .26f; g.shadeSize = .9f; return g; }
        static void Like(string n, string from, string shader, params object[] v) { var m = Setup.Mat(n, shader); m.CopyPropertiesFromMaterial(Setup.Get(from)); Setup.Mat(n, shader, v); }
        public static void Mats()
        {
            const string T = "Assets/Academy/Art/Tex/"; Import("Assets/Academy/Art/Fx/cloudsea_data.png"); var cl = Setup.Tex("Assets/Academy/Art/Fx/cloudsea_data.png");
            Setup.Mat("Far/Land", "Academy/Land", "_A", Setup.Tex(T + "marble_cliff_05_c.jpg"), "_AN", Setup.Tex(T + "marble_cliff_05_nor.jpg"), "_AM", Setup.Tex(T + "marble_cliff_05_arm.jpg"), "_W", Setup.Tex(T + "forrest_ground_01_c.jpg"), "_AScale", .060f, "_ATint", C(1.02f, .97f, .95f), "_WTint", C(.40f, .47f, .33f), "_Snow", C(.90f, .93f, 1f), "_ANormal", 2.5f);
            Setup.Mat("Far/Stone", "Academy/Far", "_A", Setup.Tex(T + "medieval_wood_c.jpg"), "_ATint", C(1f, 1f, 1f)); Setup.Mat("Far/Stone", "Academy/Far", "_A", Setup.Tex(T + "monastery_stone_floor_c.jpg"), "_AScale", .10f, "_ATint", C(1.15f, 1.05f, .94f)); Setup.Mat("Far/Roof", "Academy/Far", "_A", Setup.Tex(T + "castle_wall_slates_c.jpg"), "_AScale", .16f, "_ATint", C(.42f, .55f, .66f)); Setup.Mat("Far/Window", "Academy/Far", "_A", Setup.Tex(T + "dark_rock_02_c.jpg"), "_ATint", C(.2f, .2f, .2f), "_Lit", C(3.2f, 1.9f, .75f)); Setup.Mat("Far/Bird", "Academy/Far", "_A", Setup.Tex(T + "worn_cracked_plaster_c.jpg"), "_AScale", .4f, "_ATint", C(.20f, .19f, .19f));
            Setup.Mat("Prop/Sail", "Academy/Sail", "_A", Setup.Tex(T + "poly_wool_herringbone_c.jpg"), "_AN", Setup.Tex(T + "poly_wool_herringbone_nor.jpg"), "_AScale", 2.2f, "_ATint", C(1.35f, 1.22f, 1.02f), "_Through", C(.85f, .60f, .40f));
            Setup.Mat("Fx/CloudSea", "Academy/CloudSea", "_Clouds", cl, "_Low", -200f, "_High", -34f, "_Thick", .15f, "_Wind", new Vector4(.0011f, .0006f, 0, 0)); Setup.Mat("Fx/CloudMotion", "Academy/CloudMotion", "_Clouds", cl, "_Low", -200f, "_High", -34f, "_Wind", new Vector4(.0011f, .0006f, 0, 0)); { const string F = "Assets/Academy/Art/Fx/"; Setup.Mat("Fx/Fire", "Academy/Fire", "_SA", Setup.Tex(F + "smoke_a_data.png"), "_Flow", Setup.Tex(F + "flow_data.png"), "_Hot", C(4.4f, 1.95f, .42f), "_Mid", C(2.7f, .46f, .025f), "_Cool", C(.55f, .035f, .003f)); Setup.Mat("Fx/Veil", "Academy/Veil", "_Flow", Setup.Tex(F + "flow_data.png"), "_Sunny", C(3.6f, 2.9f, 2.4f), "_Shade", C(1.15f, 1.15f, 1.45f), "_Share", .6f); FxMaker.Glow("FireSpark", 1, C(14, 5, 1.2f), .05f); } Like("Fx/FlightSky", "Fx/GardenSky", "Academy/Sky", "_Cover", .50f, "_Size", .115f, "_Dome", .55f, "_Top", C(.24f, .35f, .52f), "_Mid", C(.40f, .52f, .76f), "_Low", C(1.10f, .74f, .48f), "_Below", C(.86f, .74f, .70f), "_SunCol", C(1.5f, .92f, .46f), "_Bright", C(1.6f, 1.14f, .84f), "_Dark", C(.47f, .42f, .56f), "_SunDir", SunDir); AssetDatabase.SaveAssets();
        }
        static void Import(string f) { var im = (TextureImporter)AssetImporter.GetAtPath(f); if (!im || (!im.sRGBTexture && im.maxTextureSize == 2048)) return; im.sRGBTexture = false; im.wrapMode = TextureWrapMode.Repeat; im.alphaIsTransparency = false; im.maxTextureSize = 2048; im.SaveAndReimport(); }
        public static string Bones(string set) { var p = Kit.Set(set).pieces.First(q => q.bones != null && q.bones.Length > 0); var o = new StringBuilder(); for (var i = 0; i < p.bones.Length; i++) { var v = (Vector3)p.rest[i].GetColumn(3); o.Append(p.bones[i] + (p.parents[i] < 0 ? "" : "<" + p.bones[p.parents[i]]) + " " + v.x.ToString("F2") + "," + v.y.ToString("F2") + "," + v.z.ToString("F2") + "; "); } return o.ToString(); }
        /// <summary>Mountains, clouds and the academy.</summary>
        public static Transform Shell(Transform parent)
        {
            Mats(); var root = Kit.Group("Flight", parent, new Vector3(0, Up, 0)); var land = Kit.All("land", root, false, ShadowCastingMode.Off); land.name = "Land"; foreach (var r in land.GetComponentsInChildren<MeshRenderer>()) { r.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; }
            var ac = Kit.All("academy", root, false, ShadowCastingMode.On); ac.name = "Academy"; ac.transform.localPosition = AcademyAt; ac.transform.localRotation = Quaternion.Euler(0, 196, 0); foreach (var r in ac.GetComponentsInChildren<MeshRenderer>()) { r.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; r.reflectionProbeUsage = ReflectionProbeUsage.Off; }
            var cl = GameObject.CreatePrimitive(PrimitiveType.Cube); cl.name = "Sea of clouds"; Object.DestroyImmediate(cl.GetComponent<Collider>()); cl.transform.SetParent(root, false); cl.transform.localScale = Vector3.one * 9000; var cr = cl.GetComponent<MeshRenderer>(); cr.sharedMaterial = Setup.Get("Fx/CloudSea"); cr.shadowCastingMode = ShadowCastingMode.Off; cr.receiveShadows = false; cr.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; { var cm = Object.Instantiate(cl, cl.transform); cm.name = "Cloud motion"; cm.transform.localPosition = Vector3.zero; cm.transform.localScale = Vector3.one; var mr = cm.GetComponent<MeshRenderer>(); mr.sharedMaterial = Setup.Get("Fx/CloudMotion"); mr.motionVectorGenerationMode = MotionVectorGenerationMode.Object; } return root;
        }
        // ---------------------------------------------------------------- what moves
        internal static Actor Person(string prefab, string name, Transform coach, Vector3 at, float yaw, bool wand)
        {
            var g = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/" + prefab + ".prefab")); g.name = name; foreach (var n in new[] { "Lantern", "BagSwing" }) { var t = g.transform.Find(n); if (t) Object.DestroyImmediate(t.gameObject); }
            foreach (var n in new[] { typeof(Footfalls), typeof(Guide), typeof(Player), typeof(Caster), typeof(CharacterController) }) foreach (var c in g.GetComponentsInChildren(n, true)) Object.DestroyImmediate(c); foreach (var c in g.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c); var a = g.GetComponentInChildren<Actor>(); a.feet = false; if (!wand) foreach (var w in g.GetComponentsInChildren<Wand>(true)) Object.DestroyImmediate(w.gameObject);
            g.transform.SetParent(coach, false); g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(0, yaw, 0); return a;
        }
        internal static Mesh Bird(bool wing)
        {
            var v = new List<Vector3>(); var t = new List<int>(); void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { foreach (var o in new[] { new[] { a, b, c, d }, new[] { d, c, b, a } }) { var i = v.Count; v.AddRange(o); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); } }
            if (wing) { Vector3 a = new Vector3(0, 0, .10f), b = new Vector3(0, 0, -.12f), c = new Vector3(.42f, .05f, .16f), d = new Vector3(.40f, .04f, -.09f), e = new Vector3(.98f, -.02f, -.10f), f = new Vector3(.90f, -.02f, -.17f); Q(b, a, c, d); Q(d, c, e, f); }
            else { var n = 7; var r = new[] { .01f, .05f, .075f, .075f, .055f, .035f, .11f }; var z = new[] { .36f, .30f, .18f, 0, -.16f, -.28f, -.46f }; for (var i = 0; i + 1 < n; i++) for (var k = 0; k < 6; k++) { Vector3 P(int j, int m) { var a = m * Mathf.PI / 3; return new Vector3(Mathf.Cos(a) * r[j], Mathf.Sin(a) * r[j] * (j == n - 1 ? .12f : .85f), z[j]); } Q(P(i, k), P(i, k + 1), P(i + 1, k + 1), P(i + 1, k)); } }
            var me = new Mesh { name = wing ? "bird wing" : "bird body" }; me.SetVertices(v); me.SetTriangles(t, 0); me.RecalculateNormals(); me.SetColors(Enumerable.Repeat(new Color(1, 0, 0, .5f), v.Count).ToList()); me.SetUVs(1, v.Select(x => new Vector4(x.x, x.y, x.z, 0)).ToList()); me.RecalculateBounds(); return me;
        }
        /// <summary>One half of the carriage, with a ragged edge where it breaks between the benches.</summary>
        static Mesh Half(Mesh m, bool ahead)
        {
            var v = m.vertices; var use = new int[v.Length]; for (var i = 0; i < use.Length; i++) use[i] = -1; var keep = new List<int>(); var subs = new List<List<int>>();
            for (var s = 0; s < m.subMeshCount; s++) { var t = m.GetTriangles(s); var o = new List<int>(); for (var i = 0; i < t.Length; i += 3) { var c = (v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3; var cut = .10f + .09f * Mathf.Sin(c.x * 9) + .07f * Mathf.Sin(c.y * 13 + 1) + .05f * Mathf.Sin(c.x * 31 + c.y * 23); if (c.z > cut != ahead) continue; for (var k = 0; k < 3; k++) { var q = t[i + k]; if (use[q] < 0) { use[q] = keep.Count; keep.Add(q); } o.Add(use[q]); } } subs.Add(o); }
            var n = new Mesh { name = ahead ? "coach front" : "coach back", indexFormat = keep.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; T[] G<T>(T[] a) => a == null || a.Length == 0 ? null : keep.Select(i => a[i]).ToArray(); n.vertices = G(v); if (m.normals.Length > 0) n.normals = G(m.normals); if (m.tangents.Length > 0) n.tangents = G(m.tangents); if (m.colors.Length > 0) n.colors = G(m.colors); for (var ch = 0; ch < 4; ch++) { var u = new List<Vector4>(); m.GetUVs(ch, u); if (u.Count > 0) n.SetUVs(ch, keep.Select(i => u[i]).ToList()); }
            n.subMeshCount = subs.Count; for (var s = 0; s < subs.Count; s++) n.SetTriangles(subs[s], s); n.RecalculateBounds(); var p = "Assets/Academy/Art/Fx/" + (ahead ? "CoachFront" : "CoachBack") + ".asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(p); if (old) { EditorUtility.CopySerialized(n, old); return old; } AssetDatabase.CreateAsset(n, p); return n;
        }
        static GameObject Show(string n, Mesh m, Material mat, Transform parent) { var g = new GameObject(n); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g; }
        /// <summary>The same stone, but grey like these mountains.</summary>
        static Material Ledge(Material m) { var n = "Far/Ledge_" + m.name; Like(n, AssetDatabase.GetAssetPath(m).Replace("Assets/Academy/Materials/", "").Replace(".mat", ""), "Academy/Scan", "_Sat", .30f, "_BaseColor", C(.66f, .62f, .60f)); return Setup.Get(n); }
        /// <summary>The whole stage with everything that moves on it, wired to its script.</summary>
        public static Flight Put()
        {
            var root = Shell(null); var fl = root.gameObject.AddComponent<Flight>(); fl.land = root.Find("Land").gameObject; fl.clouds = root.Find("Sea of clouds"); fl.sky = Setup.Get("Fx/FlightSky"); fl.mid = Kit.Group("Beside the carriage", root); var coach = fl.coach = Kit.Group("Carriage", root);
            var front = fl.front = Kit.Group("Front half", coach); { var b = Kit.Piece("coach", "body", coach, Vector3.zero, Quaternion.identity, 1, false); var m = b.GetComponent<MeshFilter>(); var whole = m.sharedMesh; m.sharedMesh = Half(whole, false); var g = Object.Instantiate(b, front); g.name = "body front"; g.GetComponent<MeshFilter>().sharedMesh = Half(whole, true); }
            GameObject P(string n, Vector3 at, float s = 1) => Kit.Piece("coach", n, at.z > .3f ? front : coach, at, Quaternion.identity, s, false);
            fl.wheels = new[] { P("wheel_back", new Vector3(-.90f, .62f, -1.14f)).transform, P("wheel_back", new Vector3(.90f, .62f, -1.14f)).transform, P("wheel_front", new Vector3(-.86f, .47f, 1.20f)).transform, P("wheel_front", new Vector3(.86f, .47f, 1.20f)).transform };
            fl.sails = new Transform[4]; for (var i = 0; i < 4; i++) { var left = i % 2 == 1; var back = i > 1; var h = Kit.Group("Sail " + i, back ? coach : front, new Vector3(left ? -.76f : .76f, back ? 1.10f : 1.0f, back ? -.95f : .55f)); h.localScale = new Vector3(left ? -1 : 1, 1, 1) * (back ? .80f : 1); var j = Kit.Group("Joint", h); Kit.Piece("coach", "fin", j, Vector3.zero, Quaternion.identity, 1, false); fl.sails[i] = j; }
            foreach (var z in new[] { -.62f, .62f }) { var c = Kit.Piece("crystals", "c5", z > 0 ? front : coach, new Vector3(0, .13f, z), Quaternion.Euler(0, z * 90, 0), 1.0f, false); c.GetComponent<Renderer>().sharedMaterial = Setup.Get("Fx/CrystalBlue"); var l = Kit.Lamp("Crystal light", z > 0 ? front : coach, new Vector3(0, .05f, z), C(.35f, .8f, 1f), 2.2f, 4, false, 0); }
            Kit.Lamp("Front lamp", front, new Vector3(0, 1.58f, 2.62f), C(1, .70f, .38f), 2.6f, 5, false, 0); foreach (var x in new[] { -.80f, .80f }) Kit.Lamp("Side lamp", front, new Vector3(x, 1.56f, 1.02f), C(1, .70f, .38f), 1.6f, 4, false, 0); fl.inside = Kit.Lamp("Light inside", coach, new Vector3(0, 2.18f, 0), C(1, .80f, .58f), 2.0f, 3.2f, false, 0);
            fl.student = Person("Student", "Student on the way", coach, new Vector3(.10f, .735f, -.51f), 0, false); fl.teacher = Person("Professor", "Professor on the way", coach, new Vector3(-.30f, .735f, .51f), 180, true); { var wr = fl.teacher.transform.Deep("Professor_Wrap"); if (wr) Object.DestroyImmediate(wr.gameObject); }      // he is not hurt yet
            fl.pell = Person("Pell", "Mr. Pell on the way", front, new Vector3(.30f, .735f, .51f), 180, false);
            {   // the newspaper with places for two hands, and the light in the clouds
                Setup.Mat("Prop/Paper", "Academy/Scan", "_BaseMap", Setup.Tex("Assets/Academy/Art/Tex/newspaper_c.jpg"), "_BaseColor", C(.92f, .90f, .86f), "_ANormal", 0f, "_Metal", 0f, "_Rough", .9f); var pa = fl.paper = Kit.Group("Newspaper", fl.pell.transform); Kit.Piece("paper", "Paper", pa, Vector3.zero, Quaternion.identity, 1, false).GetComponent<Renderer>().sharedMaterial = Setup.Get("Prop/Paper"); Transform H(string n, float side) { var t = Kit.Group(n, pa, new Vector3(side * .315f, -.085f, .055f)); t.localRotation = Quaternion.LookRotation(new Vector3(-side * .90f, .32f, .18f), Vector3.up); return t; }
                fl.holdL = H("Left hand", 1); fl.holdR = H("Right hand", -1); fl.light = Old(root, 5, 60);      // the paper faces him, so his left is on its other side
            }
            Setup.BeastMats(); var d = Creatures.Dragon(root); d.name = "Dragon"; fl.drake = d.AddComponent<Drake>(); d.transform.localPosition = new Vector3(-400, 228, 432);
            var bird = Setup.Get("Far/Bird"); Mesh bb = Bird(false), bw = Bird(true); fl.birds = new Transform[22]; for (var i = 0; i < fl.birds.Length; i++) { var b = Kit.Group("Bird", root); var r = Show("wing", bw, bird, b); var l = Show("wing", bw, bird, b); l.transform.localScale = new Vector3(-1, 1, 1); Show("body", bb, bird, b); b.localScale = Vector3.one * 1.15f; fl.birds[i] = b; }
            fl.planks = new Transform[14]; for (var i = 0; i < 14; i++) { var p = Kit.Piece("wreck", "plank" + i % 6, root, Vector3.zero, Quaternion.identity, .55f + .05f * (i % 5), false); p.SetActive(false); fl.planks[i] = p.transform; }
            var ledge = Kit.Group("Ledge", root, new Vector3(-7.9f, -32.5f, 1388.5f)); foreach (var (id, x, y, z, yaw, s) in new[] { ("boulder_01", -2.0f, -1.9f, -3.6f, 25f, 1.5f), ("boulder_01", 2.5f, -2.3f, -4.4f, 110f, 1.9f), ("namaqualand_boulder_02", .3f, -2.8f, -5.6f, 12f, 1.8f), ("rock_face_02", 6.4f, -4.4f, -6.8f, 190f, 1.1f), ("rock_face_02", -6.6f, -5.0f, -6.0f, 160f, 1.2f) }) foreach (var r in Kit.Scan(id, ledge, new Vector3(x, y, z), new Vector3(0, yaw, 0), s, null, false, .004f).GetComponentsInChildren<Renderer>()) r.sharedMaterial = Ledge(r.sharedMaterial);
            var sb = GameObject.CreatePrimitive(PrimitiveType.Sphere); sb.name = "Shield"; Object.DestroyImmediate(sb.GetComponent<Collider>()); sb.transform.SetParent(root, false); sb.transform.localScale = new Vector3(6.4f, 5.6f, 8.6f); fl.shield = sb.GetComponent<Renderer>(); fl.shield.sharedMaterial = Setup.Get("Fx/Shield"); fl.shield.shadowCastingMode = ShadowCastingMode.Off; fl.shieldBall = sb.transform; fl.shieldLight = Kit.Lamp("Shield light", sb.transform, new Vector3(0, .30f, 0), C(.34f, .72f, 1f), 9, 9, false, 0);
            {   // worn metal names in the clouds; the camera flies towards -z here
                Like("Prop/NameMetal", "Prop/Brass", "Academy/Prop", "_AScale", .05f, "_ANormal", 0f, "_Var", 0f, "_Sat", 0f, "_ATint", C(2.6f, 2.68f, 2.81f), "_Metal", .75f, "_Rough", .28f, "_Emit", C(.065f, .069f, .077f), "_EdgeTint", C(1f, 1f, 1f)); var ti = fl.titles = Kit.Group("Names", root); void N(string n, float y, float z) { var o = Kit.Piece("letters", n, ti, new Vector3(0, 420 + y, -3000 + z), Quaternion.Euler(0, 180, 0), 1, false); o.GetComponent<Renderer>().sharedMaterial = Setup.Get("Prop/NameMetal"); }
                N("KananWord", 0, 114); N("KananMark", 12.4f, 113); N("WizWorld", 0, 46);
            }
            Ledge(fl.land.transform); fl.fire = Fire(root); fl.puffs = Puffs(root); fl.sunTurn = SunTurn;
            var rp = new GameObject("Flight reflections").AddComponent<ReflectionProbe>(); rp.transform.SetParent(root, false); rp.transform.localPosition = new Vector3(20, 8, 340); rp.size = new Vector3(5000, 1800, 9000); rp.resolution = 256; rp.hdr = true; rp.nearClipPlane = 5; rp.farClipPlane = 4200; rp.importance = 3; rp.shadowDistance = 0;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true)) if (!r.transform.IsChildOf(fl.land.transform) && r.transform != fl.clouds) r.renderingLayerMask |= 1u << 1; return fl;
        }
        /// <summary>A swirl of ancient magic, half its size in metres.</summary>
        public static OldMagic Old(Transform parent, float size, float power)
        {
            var m = FxMaker.Glow("OldThread", 2, C(1.5f, 4.2f, 9f), .3f, 1.6f); var g = Kit.Group("Ancient magic", parent).gameObject.AddComponent<OldMagic>(); g.size = size; g.power = power; g.threads = new TrailRenderer[11];
            for (var i = 0; i < g.threads.Length; i++) { var t = g.threads[i] = Kit.Group("Thread", g.transform).gameObject.AddComponent<TrailRenderer>(); t.time = 1.25f + .1f * (i % 4); t.widthCurve = new AnimationCurve(new Keyframe(0, .35f), new Keyframe(.2f, 1), new Keyframe(1, .05f)); t.minVertexDistance = size * .02f; t.sharedMaterial = m; t.shadowCastingMode = ShadowCastingMode.Off; t.numCapVertices = 2; t.alignment = LineAlignment.View; t.emitting = false; var q = new Gradient(); q.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(C(.45f, .75f, 1), 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.6f, .5f), new GradientAlphaKey(0, 1) }); t.colorGradient = q; }
            var h = GameObject.CreatePrimitive(PrimitiveType.Quad); h.name = "Heart"; Object.DestroyImmediate(h.GetComponent<Collider>()); h.transform.SetParent(g.transform, false); var hr = h.GetComponent<MeshRenderer>(); hr.sharedMaterial = FxMaker.Glow("OldHeart", 1, C(.9f, 2.2f, 4.6f), .5f); hr.shadowCastingMode = ShadowCastingMode.Off; g.heart = h.transform; h.SetActive(false);
            g.glow = Kit.Lamp("Ancient light", g.transform, Vector3.zero, C(.45f, .75f, 1f), 0, size * 6, false, 0); var s = g.motes = FxMaker.Sys("Motes", g.transform, FxMaker.Glow("OldMote", 1, C(2, 5, 10), .05f), true, 5, FxMaker.R(.8f, 2.2f), FxMaker.R(.1f, size * .12f), FxMaker.R(size * .006f, size * .02f), 0, 160); FxMaker.Emit(s, 0); FxMaker.Shape(s, ParticleSystemShapeType.Sphere, size * .7f); FxMaker.Size(s, (0, 0), (.2f, 1), (1, 0)); FxMaker.Curl(s, size * .16f, .5f / size); return g;
        }
        public static DragonFire Fire(Transform root)
        {
            var g = Kit.Group("Dragon fire", root).gameObject.AddComponent<DragonFire>(); var fire = Setup.Get("Fx/Fire"); ParticleSystem P(string n, Material m, int max) { var s = FxMaker.Sys(n, g.transform, m, true, 5, 1, 0, 1, 0, max); FxMaker.Emit(s, 0); var sh = s.shape; sh.enabled = false; return s; }
            void Drag(ParticleSystem s, float d) { FxMaker.Slow(s, d); var l = s.limitVelocityOverLifetime; l.limit = 1000; l.multiplyDragByParticleVelocity = false; } void Age(ParticleSystem s, float heat, params (float, float)[] al) { var c = s.colorOverLifetime; c.enabled = true; var q = new Gradient(); q.SetKeys(new[] { new GradientColorKey(new Color(0, 0, heat), 0), new GradientColorKey(new Color(1, 0, heat), 1) }, System.Array.ConvertAll(al, k => new GradientAlphaKey(k.Item2, k.Item1))); c.color = q; }
            g.flames = P("flames", fire, 700); FxMaker.Sheet(g.flames); FxMaker.Spin(g.flames, 1.6f); FxMaker.Size(g.flames, (0, .55f), (.25f, 3.0f), (1, 7.0f)); Age(g.flames, 1, (0, .55f), (.08f, .85f), (.8f, .8f), (1, 0)); Drag(g.flames, .45f); FxMaker.Curl(g.flames, 3.2f, .16f, .8f);
            g.core = P("core", fire, 200); FxMaker.Sheet(g.core); FxMaker.Size(g.core, (0, .5f), (1, 2.6f)); Age(g.core, 1.35f, (0, .9f), (.7f, .7f), (1, 0));
            g.sparks = P("sparks", Setup.Get("Fx/FireSpark"), 300); FxMaker.Size(g.sparks, (0, 1), (.7f, .8f), (1, 0)); Drag(g.sparks, .6f); FxMaker.Curl(g.sparks, 7, .22f, .6f); var r = g.sparks.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = .012f; r.lengthScale = 1.2f;
            g.lamps = new[] { Kit.Lamp("Fire light", g.transform, Vector3.zero, C(1, .48f, .14f), 0, 34, false, 0), Kit.Lamp("Fire light", g.transform, Vector3.zero, C(1, .42f, .11f), 0, 60, false, 0) }; return g;
        }
        /// <summary>Loose clouds beside, below and in the way, that rush past the camera.</summary>
        static ParticleSystem Puffs(Transform root)
        {
            var s = FxMaker.Sys("Near clouds", root, Setup.Get("Fx/Veil"), false, 5, 9999, 0, 40, 0, 260); FxMaker.Emit(s, 0); var sh = s.shape; sh.enabled = false; var m = s.main; m.playOnAwake = false; s.GetComponent<ParticleSystemRenderer>().maxParticleSize = 4; return s;
        }
        /// <summary>An empty scene with only this stage in it, for looking at.</summary>
        public static string Try() { UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single); Shell(null); var sun = Garden.Sun(); RenderSettings.skybox = Setup.Get("Fx/FlightSky"); RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Garden.Sky; RenderSettings.ambientEquatorColor = Garden.Mid; RenderSettings.ambientGroundColor = C(.55f, .56f, .60f); Grade.Put("Flight", Look()); Stage(1); return "stage up"; }
        /// <summary>Pictures of the moments before the journey, in the open level: "0,4,8,..."</summary>
        public static string Before(string file, int w, int h, int cols, string moments)
        {
            var f = Object.FindAnyObjectByType<Flight>(FindObjectsInactive.Include); var ts = System.Array.ConvertAll(moments.Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); var b = new StringBuilder(); var sky = RenderSettings.skybox; RenderSettings.skybox = f.sky; var sun = Object.FindAnyObjectByType<Level>().sun; var tr = sun.transform.rotation; var sc = sun.color; var si = sun.intensity; sun.transform.rotation = SunTurn; sun.color = new Color(1, .79f, .55f); sun.intensity = 5.6f; f.gameObject.SetActive(true); f.Pose(0); f.puffs.Play(); f.Scatter();
            Stage(1); var rows = (ts.Length + cols - 1) / cols; var big = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false); try
            {
                for (var i = 0; i < ts.Length; i++) { var (e, l) = f.Pose(ts[i]); f.clouds.position = e; f.clouds.localScale = Vector3.one * 60; var tmp = file + ".tmp.png"; Shot.Look(tmp, e.x, e.y, e.z, l.x, l.y, l.z, ts[i] > Flight.Meet + .85f ? 36 : 48, w, h, 10); var t = new Texture2D(2, 2); t.LoadImage(System.IO.File.ReadAllBytes(tmp)); System.IO.File.Delete(tmp); big.SetPixels(i % cols * w, (rows - 1 - i / cols) * h, w, h, t.GetPixels()); Object.DestroyImmediate(t); }
                big.Apply(); System.IO.File.WriteAllBytes(file, big.EncodeToJPG(88)); b.Append(file);
            }
            finally { Object.DestroyImmediate(big); RenderSettings.skybox = sky; sun.transform.rotation = tr; sun.color = sc; sun.intensity = si; f.puffs.Clear(); f.clouds.localPosition = Vector3.zero; f.clouds.localScale = Vector3.one * 9000; f.land.SetActive(true); }
            return b.ToString();
        }
        /// <summary>The ledge the student is laid down on: a flat rock that grows out of the mountain.</summary>
        static void Ledge(Transform land)
        {
            var g = Kit.Scan("boulder_01", land, Flight.Rest0 + new Vector3(0, -6, .8f), new Vector3(0, 35, 0), 1, null, false, .004f); g.name = "Ledge"; foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterial = Ledge(r.sharedMaterial); Bounds B() { var rs = g.GetComponentsInChildren<Renderer>(); var x = rs[0].bounds; foreach (var r in rs) x.Encapsulate(r.bounds); return x; }
            var b = B(); g.transform.localScale = new Vector3(10 / b.size.x, 1.7f / b.size.y, 9 / b.size.z); b = B(); var want = land.TransformPoint(Flight.Rest0 + new Vector3(-.65f, 0, .7f)); g.transform.position += new Vector3(want.x - .3f - b.center.x, 0, want.z + .9f - b.center.z);      // under the middle of his body
            var made = new List<MeshCollider>(); foreach (var m in g.GetComponentsInChildren<MeshFilter>()) { var c = m.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = m.sharedMesh; made.Add(c); } Physics.SyncTransforms();
            var top = -999f; foreach (var c in made) for (var x = -1.2f; x < 1.3f; x += .4f) for (var z = -1.2f; z < 1.3f; z += .4f) if (c.Raycast(new Ray(want + new Vector3(x, 40, z), Vector3.down), out var h, 90)) top = Mathf.Max(top, h.point.y); foreach (var c in made) Object.DestroyImmediate(c); Debug.Log("ledge top " + top); if (top > -900) g.transform.position += Vector3.up * (want.y + .12f - top);
        }
        /// <summary>The names in other silvers, for choosing: "metal,rough,emit,tint;..."</summary>
        public static string Silver(string file, string kinds)
        {
            var m = Setup.Get("Prop/NameMetal"); var keep = new Material(m); var ri = RenderSettings.reflectionIntensity; try { var n = 0; foreach (var k in kinds.Split(';')) { var v = System.Array.ConvertAll(k.Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); m.SetFloat("_Metal", v[0]); m.SetFloat("_Rough", v[1]); m.SetColor("_Emit", C(v[2], v[2] * 1.06f, v[2] * 1.18f)); m.SetColor("_ATint", C(v[3], v[3] * 1.03f, v[3] * 1.08f)); RenderSettings.reflectionIntensity = v.Length > 4 ? v[4] : ri; Before(file + n++ + ".jpg", 800, 450, 2, "3,11.5"); } }
            finally { RenderSettings.reflectionIntensity = ri; m.CopyPropertiesFromMaterial(keep); Object.DestroyImmediate(keep); } return "ok";
        }
        /// <summary>How high the rocks are round the place where the student is laid down, measured from it.</summary>
        public static string Rocks(float x, float y, float z, float reach, float step)
        {
            var f = Object.FindAnyObjectByType<Flight>(FindObjectsInactive.Include); var on = f.gameObject.activeSelf; f.gameObject.SetActive(true); var land = f.land.activeSelf; f.land.SetActive(true); var made = new List<MeshCollider>(); var b = new StringBuilder(); try
            {
                foreach (var r in f.land.GetComponentsInChildren<MeshFilter>()) if (r.sharedMesh && r.GetComponent<Renderer>() && r.GetComponent<Renderer>().bounds.SqrDistance(f.transform.TransformPoint(x, y, z)) < 900) { var c = r.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = r.sharedMesh; made.Add(c); } Physics.SyncTransforms(); b.Append(made.Count + " meshes\n");
                for (var dz = -reach; dz <= reach; dz += step) { b.Append($"z{dz,5:F1}: "); for (var dx = -reach; dx <= reach; dx += step) { var o = f.transform.TransformPoint(x + dx, y + 60, z + dz); var best = 999f; foreach (var c in made) if (c.Raycast(new Ray(o, Vector3.down), out var h, 120)) best = Mathf.Min(best, h.distance); b.Append(best > 900 ? "   -- " : $"{60 - best,6:F1}"); } b.Append("\n"); }
            }
            finally { foreach (var c in made) Object.DestroyImmediate(c); f.land.SetActive(land); f.gameObject.SetActive(on); }
            return b.ToString();
        }
        /// <summary>Pictures of the fall at some moments, without playing.</summary>
        public static string Falls(string file, int w, int h, int cols, string moments)
        {
            var f = Object.FindAnyObjectByType<Flight>(FindObjectsInactive.Include); var ts = System.Array.ConvertAll(moments.Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); var sky = RenderSettings.skybox; RenderSettings.skybox = f.sky; var sun = Object.FindAnyObjectByType<Level>().sun; var tr = sun.transform.rotation; var sc = sun.color; var si = sun.intensity; sun.transform.rotation = SunTurn; sun.color = new Color(1, .79f, .55f); sun.intensity = 5.6f; f.gameObject.SetActive(true); f.puffs.Play(); f.Scatter();
            Stage(1); var parent = f.student.transform.parent; var tpar = f.teacher.transform.parent; var tpos = f.teacher.transform.localPosition; var trot = f.teacher.transform.localRotation; var p = f.student.transform.localPosition; var q = f.student.transform.localRotation; var rows = (ts.Length + cols - 1) / cols; var big = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false); try
            {
                for (var i = 0; i < ts.Length; i++)
                {
                    var (e, l) = f.PoseFall(ts[i]); f.clouds.position = e; f.clouds.localScale = Vector3.one * 60; var an = f.student.GetComponentInChildren<Animator>(); var lp = an.transform.localPosition; var lr = an.transform.localRotation; ClipBank.Get["q_Jump_Loop"].clip.SampleAnimation(an.gameObject, .4f); an.transform.localPosition = lp; an.transform.localRotation = lr; { var a2 = f.teacher.GetComponentInChildren<Animator>(); var l2 = a2.transform.localPosition; var r2 = a2.transform.localRotation; ClipBank.Get["q_Jump_Loop"].clip.SampleAnimation(a2.gameObject, .75f); a2.transform.localPosition = l2; a2.transform.localRotation = r2; }
                    var tmp = file + ".tmp.png"; Shot.Look(tmp, e.x, e.y, e.z, l.x, l.y, l.z, ts[i] < 12.4f ? 54 : 47, w, h, 10); var t = new Texture2D(2, 2); t.LoadImage(System.IO.File.ReadAllBytes(tmp)); System.IO.File.Delete(tmp); big.SetPixels(i % cols * w, (rows - 1 - i / cols) * h, w, h, t.GetPixels()); Object.DestroyImmediate(t); var g = f.transform.Find("Glow"); if (g) Object.DestroyImmediate(g.gameObject);
                }
                big.Apply(); System.IO.File.WriteAllBytes(file, big.EncodeToJPG(88));
            }
            finally { Object.DestroyImmediate(big); f.front.gameObject.SetActive(true); f.front.localPosition = Vector3.zero; f.front.localRotation = Quaternion.identity; f.student.spineAdd = Vector3.zero; f.teacher.spineAdd = Vector3.zero; f.teacher.aimPoint = null; f.teacher.wandWant = 0; f.teacher.transform.SetParent(tpar, false); f.teacher.transform.localPosition = tpos; f.teacher.transform.localRotation = trot; f.student.transform.SetParent(parent, false); f.student.transform.localPosition = p; f.student.transform.localRotation = q; RenderSettings.skybox = sky; sun.transform.rotation = tr; sun.color = sc; sun.intensity = si; f.puffs.Clear(); f.clouds.localPosition = Vector3.zero; f.clouds.localScale = Vector3.one * 9000; }
            return file;
        }
        /// <summary>Pictures of the talk in the carriage, with everyone posed: "moment,px,py,pz,tx,ty,tz,fov;..." measured in the carriage; a target x of 99 means the light.</summary>
        public static string Inside(string file, int w, int h, int cols, string views)
        {
            var f = Object.FindAnyObjectByType<Flight>(FindObjectsInactive.Include); var vs = views.Split(';'); var sky = RenderSettings.skybox; RenderSettings.skybox = f.sky; var sun = Object.FindAnyObjectByType<Level>().sun; var tr = sun.transform.rotation; var sc = sun.color; var si = sun.intensity; sun.transform.rotation = SunTurn; sun.color = new Color(1, .79f, .55f); sun.intensity = 5.6f; f.gameObject.SetActive(true); f.puffs.Play(); f.Scatter();
            Stage(1); var rows = (vs.Length + cols - 1) / cols; var big = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false); try
            {
                for (var i = 0; i < vs.Length; i++)
                {
                    var k = System.Array.ConvertAll(vs[i].Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); f.PoseCabin(k[0]); f.clouds.position = f.coach.TransformPoint(k[1], k[2], k[3]); f.clouds.localScale = Vector3.one * 60; var n = 0;
                    foreach (var a in new[] { f.student, f.teacher, f.pell }) { var an = a.GetComponentInChildren<Animator>(); var c = ClipBank.Get["q_Sitting_Idle_Loop"].clip; var lp = an.transform.localPosition; var lr = an.transform.localRotation; var bs = new[] { HumanBodyBones.Jaw, HumanBodyBones.LeftEye, HumanBodyBones.RightEye }; var br = System.Array.ConvertAll(bs, b => ((GameObject)AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/" + (n == 0 ? "Student" : n == 1 ? "Professor" : "Pell") + ".prefab")).GetComponentInChildren<Animator>().transform.Deep(an.GetBoneTransform(b).name).localRotation); c.SampleAnimation(an.gameObject, 1.1f * n++); for (var b = 0; b < 3; b++) an.GetBoneTransform(bs[b]).localRotation = br[b]; an.transform.localPosition = lp; an.transform.localRotation = lr; foreach (var (ua, la) in new[] { (HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm), (HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm) }) { Transform A = an.GetBoneTransform(ua), B = an.GetBoneTransform(la); var keep = B.rotation; A.rotation = Quaternion.AngleAxis(-16, a.transform.right) * A.rotation; B.rotation = Quaternion.AngleAxis(4, a.transform.right) * keep; } if (a == f.pell) { Actor.Grab(an, f.holdL, f.holdR, 1, a.transform.right); Vector3 I(Transform t) => a.transform.InverseTransformPoint(t.position); Debug.Log($"hands {I(an.GetBoneTransform(HumanBodyBones.LeftHand)):F2} want {I(f.holdL):F2}, {I(an.GetBoneTransform(HumanBodyBones.RightHand)):F2} want {I(f.holdR):F2}, shoulder {I(an.GetBoneTransform(HumanBodyBones.LeftUpperArm)):F2} finger {I(an.GetBoneTransform(HumanBodyBones.LeftMiddleProximal)):F2} paper {I(f.paper):F2}"); } }
                    var e = f.coach.TransformPoint(k[1], k[2], k[3]); var l = k[4] > 98 ? f.light.transform.position : f.coach.TransformPoint(k[4], k[5], k[6]); var tmp = file + ".tmp.png"; Shot.Look(tmp, e.x, e.y, e.z, l.x, l.y, l.z, k[7], w, h, 10); var t = new Texture2D(2, 2); t.LoadImage(System.IO.File.ReadAllBytes(tmp)); System.IO.File.Delete(tmp); big.SetPixels(i % cols * w, (rows - 1 - i / cols) * h, w, h, t.GetPixels()); Object.DestroyImmediate(t);
                }
                big.Apply(); System.IO.File.WriteAllBytes(file, big.EncodeToJPG(88));
            }
            finally { Object.DestroyImmediate(big); RenderSettings.skybox = sky; sun.transform.rotation = tr; sun.color = sc; sun.intensity = si; f.puffs.Clear(); f.clouds.localPosition = Vector3.zero; f.clouds.localScale = Vector3.one * 9000; }
            return file;
        }
        public static void Stage(float air) { Shader.SetGlobalVector("_AStage", new Vector4(0, Up, 0, air)); Shader.SetGlobalFloat("_ASkyBoost", 1); }
        /// <summary>Pictures of the stage; places are given without its height: "px,py,pz,tx,ty,tz,fov;..."</summary>
        public static string See(string file, int w, int h, int cols, string views)
        {
            Stage(1); var vs = views.Split(';'); var rows = (vs.Length + cols - 1) / cols; var big = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false);
            for (var i = 0; i < vs.Length; i++) { var f = System.Array.ConvertAll(vs[i].Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); var tmp = file + ".tmp.png"; Shot.Look(tmp, f[0], f[1] + Up, f[2], f[3], f[4] + Up, f[5], f.Length > 6 ? f[6] : 60, w, h, 10); var t = new Texture2D(2, 2); t.LoadImage(System.IO.File.ReadAllBytes(tmp)); System.IO.File.Delete(tmp); big.SetPixels(i % cols * w, (rows - 1 - i / cols) * h, w, h, t.GetPixels()); Object.DestroyImmediate(t); }
            big.Apply(); System.IO.File.WriteAllBytes(file, big.EncodeToJPG(90)); Object.DestroyImmediate(big); return file;
        }
    }
}
