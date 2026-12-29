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
        static Actor Person(string prefab, string name, Transform coach, Vector3 at, float yaw, bool wand)
        {
            var g = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/" + prefab + ".prefab")); g.name = name; foreach (var n in new[] { "Lantern", "BagSwing" }) { var t = g.transform.Find(n); if (t) Object.DestroyImmediate(t.gameObject); }
            foreach (var n in new[] { typeof(Footfalls), typeof(Guide), typeof(Player), typeof(Caster), typeof(CharacterController) }) foreach (var c in g.GetComponentsInChildren(n, true)) Object.DestroyImmediate(c); foreach (var c in g.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c); var a = g.GetComponentInChildren<Actor>(); a.feet = false; if (!wand) foreach (var w in g.GetComponentsInChildren<Wand>(true)) Object.DestroyImmediate(w.gameObject);
            g.transform.SetParent(coach, false); g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(0, yaw, 0); return a;
        }
        static Mesh Bird(bool wing)
        {
            var v = new List<Vector3>(); var t = new List<int>(); void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { foreach (var o in new[] { new[] { a, b, c, d }, new[] { d, c, b, a } }) { var i = v.Count; v.AddRange(o); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); } }
            if (wing) { Vector3 a = new Vector3(0, 0, .10f), b = new Vector3(0, 0, -.12f), c = new Vector3(.42f, .05f, .16f), d = new Vector3(.40f, .04f, -.09f), e = new Vector3(.98f, -.02f, -.10f), f = new Vector3(.90f, -.02f, -.17f); Q(b, a, c, d); Q(d, c, e, f); }
            else { var n = 7; var r = new[] { .01f, .05f, .075f, .075f, .055f, .035f, .11f }; var z = new[] { .36f, .30f, .18f, 0, -.16f, -.28f, -.46f }; for (var i = 0; i + 1 < n; i++) for (var k = 0; k < 6; k++) { Vector3 P(int j, int m) { var a = m * Mathf.PI / 3; return new Vector3(Mathf.Cos(a) * r[j], Mathf.Sin(a) * r[j] * (j == n - 1 ? .12f : .85f), z[j]); } Q(P(i, k), P(i, k + 1), P(i + 1, k + 1), P(i + 1, k)); } }
            var me = new Mesh { name = wing ? "bird wing" : "bird body" }; me.SetVertices(v); me.SetTriangles(t, 0); me.RecalculateNormals(); me.SetColors(Enumerable.Repeat(new Color(1, 0, 0, .5f), v.Count).ToList()); me.SetUVs(1, v.Select(x => new Vector4(x.x, x.y, x.z, 0)).ToList()); me.RecalculateBounds(); return me;
        }
        static GameObject Show(string n, Mesh m, Material mat, Transform parent) { var g = new GameObject(n); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g; }
        /// <summary>The same stone, but grey like these mountains.</summary>
        static Material Ledge(Material m) { var n = "Far/Ledge_" + m.name; Like(n, AssetDatabase.GetAssetPath(m).Replace("Assets/Academy/Materials/", "").Replace(".mat", ""), "Academy/Scan", "_Sat", .30f, "_BaseColor", C(.66f, .62f, .60f)); return Setup.Get(n); }
        /// <summary>The whole stage with everything that moves on it, wired to its script.</summary>
        public static Flight Put()
        {
            var root = Shell(null); var fl = root.gameObject.AddComponent<Flight>(); fl.land = root.Find("Land").gameObject; fl.clouds = root.Find("Sea of clouds"); fl.sky = Setup.Get("Fx/FlightSky"); fl.mid = Kit.Group("Beside the carriage", root); var coach = fl.coach = Kit.Group("Carriage", root);
            Kit.Piece("coach", "body", coach, Vector3.zero, Quaternion.identity, 1, false); GameObject P(string n, Vector3 at, float s = 1) => Kit.Piece("coach", n, coach, at, Quaternion.identity, s, false);
            fl.wheels = new[] { P("wheel_back", new Vector3(-.90f, .62f, -1.14f)).transform, P("wheel_back", new Vector3(.90f, .62f, -1.14f)).transform, P("wheel_front", new Vector3(-.86f, .47f, 1.20f)).transform, P("wheel_front", new Vector3(.86f, .47f, 1.20f)).transform };
            fl.sails = new Transform[4]; for (var i = 0; i < 4; i++) { var left = i % 2 == 1; var back = i > 1; var h = Kit.Group("Sail " + i, coach, new Vector3(left ? -.76f : .76f, back ? 1.10f : 1.0f, back ? -.95f : .55f)); h.localScale = new Vector3(left ? -1 : 1, 1, 1) * (back ? .80f : 1); var j = Kit.Group("Joint", h); Kit.Piece("coach", "fin", j, Vector3.zero, Quaternion.identity, 1, false); fl.sails[i] = j; }
            foreach (var z in new[] { -.62f, .62f }) { var c = Kit.Piece("crystals", "c5", coach, new Vector3(0, .13f, z), Quaternion.Euler(0, z * 90, 0), 1.0f, false); c.GetComponent<Renderer>().sharedMaterial = Setup.Get("Fx/CrystalBlue"); var l = Kit.Lamp("Crystal light", coach, new Vector3(0, .05f, z), C(.35f, .8f, 1f), 2.2f, 4, false, 0); }
            Kit.Lamp("Front lamp", coach, new Vector3(0, 1.58f, 2.62f), C(1, .70f, .38f), 2.6f, 5, false, 0); foreach (var x in new[] { -.80f, .80f }) Kit.Lamp("Side lamp", coach, new Vector3(x, 1.56f, 1.02f), C(1, .70f, .38f), 1.6f, 4, false, 0); fl.inside = Kit.Lamp("Light inside", coach, new Vector3(0, 2.18f, 0), C(1, .80f, .58f), 2.0f, 3.2f, false, 0);
            fl.student = Person("Student", "Student on the way", coach, new Vector3(.02f, .735f, -.51f), 0, false); fl.teacher = Person("Professor", "Professor on the way", coach, new Vector3(-.02f, .735f, .51f), 180, true);
            Setup.BeastMats(); var d = Creatures.Dragon(root); d.name = "Dragon"; fl.drake = d.AddComponent<Drake>(); d.transform.localPosition = new Vector3(-400, 228, 432);
            var bird = Setup.Get("Far/Bird"); Mesh bb = Bird(false), bw = Bird(true); fl.birds = new Transform[22]; for (var i = 0; i < fl.birds.Length; i++) { var b = Kit.Group("Bird", root); var r = Show("wing", bw, bird, b); var l = Show("wing", bw, bird, b); l.transform.localScale = new Vector3(-1, 1, 1); Show("body", bb, bird, b); b.localScale = Vector3.one * 1.15f; fl.birds[i] = b; }
            fl.planks = new Transform[14]; for (var i = 0; i < 14; i++) { var p = Kit.Piece("wreck", "plank" + i % 6, root, Vector3.zero, Quaternion.identity, .55f + .05f * (i % 5), false); p.SetActive(false); fl.planks[i] = p.transform; }
            var ledge = Kit.Group("Ledge", root, new Vector3(-7.9f, -32.5f, 1388.5f)); foreach (var (id, x, y, z, yaw, s) in new[] { ("boulder_01", -2.0f, -1.9f, -3.6f, 25f, 1.5f), ("boulder_01", 2.5f, -2.3f, -4.4f, 110f, 1.9f), ("namaqualand_boulder_02", .3f, -2.8f, -5.6f, 12f, 1.8f), ("rock_face_02", 6.4f, -4.4f, -6.8f, 190f, 1.1f), ("rock_face_02", -6.6f, -5.0f, -6.0f, 160f, 1.2f) }) foreach (var r in Kit.Scan(id, ledge, new Vector3(x, y, z), new Vector3(0, yaw, 0), s, null, false, .004f).GetComponentsInChildren<Renderer>()) r.sharedMaterial = Ledge(r.sharedMaterial);
            var sb = GameObject.CreatePrimitive(PrimitiveType.Sphere); sb.name = "Shield"; Object.DestroyImmediate(sb.GetComponent<Collider>()); sb.transform.SetParent(root, false); sb.transform.localScale = new Vector3(6.4f, 5.6f, 8.6f); fl.shield = sb.GetComponent<Renderer>(); fl.shield.sharedMaterial = Setup.Get("Fx/Shield"); fl.shield.shadowCastingMode = ShadowCastingMode.Off; fl.shieldBall = sb.transform; fl.shieldLight = Kit.Lamp("Shield light", sb.transform, new Vector3(0, .30f, 0), C(.34f, .72f, 1f), 9, 9, false, 0);
            fl.fire = Fire(root); fl.puffs = Puffs(root); fl.sunTurn = SunTurn;
            var rp = new GameObject("Flight reflections").AddComponent<ReflectionProbe>(); rp.transform.SetParent(root, false); rp.transform.localPosition = new Vector3(20, 8, 340); rp.size = new Vector3(5000, 900, 5000); rp.resolution = 256; rp.hdr = true; rp.nearClipPlane = 5; rp.farClipPlane = 4200; rp.importance = 3; rp.shadowDistance = 0;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true)) if (!r.transform.IsChildOf(fl.land.transform) && r.transform != fl.clouds) r.renderingLayerMask |= 1u << 1; return fl;
        }
        static DragonFire Fire(Transform root)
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
            var s = FxMaker.Sys("Near clouds", root, Setup.Get("Fx/Veil"), false, 5, 9999, 0, 40, 0, 160); FxMaker.Emit(s, 0); var sh = s.shape; sh.enabled = false; var m = s.main; m.playOnAwake = false; s.GetComponent<ParticleSystemRenderer>().maxParticleSize = 4; return s;
        }
        /// <summary>An empty scene with only this stage in it, for looking at.</summary>
        public static string Try() { UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single); Shell(null); var sun = Garden.Sun(); RenderSettings.skybox = Setup.Get("Fx/FlightSky"); RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Garden.Sky; RenderSettings.ambientEquatorColor = Garden.Mid; RenderSettings.ambientGroundColor = C(.55f, .56f, .60f); Grade.Put("Flight", Look()); Stage(1); return "stage up"; }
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
