using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Academy.EditorTools
{
    /// <summary>Puts the first level together: the cave, the gateway to mend, the buried passage, the hall, the stairs and the cliff garden.</summary>
    public static class Chapter
    {
        public const string Scene = "Assets/Academy/Scenes/ForgottenPassage.unity"; const string CV = "Assets/Academy/Art/Tex/carve/";
        static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);

        public static void Mats()
        {
            Setup.StoneMats(); Setup.ScanMats(); Setup.CharacterMats(); var slab = Setup.Get("Stone/Slab");
            foreach (var n in new[] { "wall_1", "wall_2", "mural_builders", "mural_guardian", "mural_winged", "riddle_3" })
            {
                var m = Setup.Mat("Carve/" + n, "Academy/Stone"); m.CopyPropertiesFromMaterial(slab); Setup.Mat("Carve/" + n, "Academy/Stone", "_Carve", Setup.Tex(CV + n + "_data.png"), "_Carved", 1, "_CARVED", true, "_CarveStr", 1.7f, "_CarveGlow", C(2.6f, 1.35f, .42f, 1), "_ATint", C(.78f, .74f, .68f), "_Moss", .10f, "_WorldGrain", 1, "ACADEMY_REST_WS", true, "_Var", .1f);
            }
            Setup.Mat("Prop/Paint", "Academy/Prop", "_A", Setup.Tex("Assets/Academy/Art/Tex/dark_wood_c.jpg"), "_AN", Setup.Tex("Assets/Academy/Art/Tex/dark_wood_nor.jpg"), "_AM", Setup.Tex("Assets/Academy/Art/Tex/dark_wood_arm.jpg"), "_AScale", 1.1f, "_ATint", C(.95f, .34f, .62f), "_ANormal", .8f, "_Rough", .62f, "_Edge", 1.25f, "_EdgeTint", C(.42f, .27f, .16f), "_Var", .45f);
            Setup.Mat("Tree/Bark", "Academy/Prop", "_A", Setup.Tex("Assets/Academy/Art/Tex/m/dead_tree_trunk_02_c.jpg"), "_AN", Setup.Tex("Assets/Academy/Art/Tex/m/dead_tree_trunk_02_nor.jpg"), "_AM", Setup.Tex("Assets/Academy/Art/Tex/m/dead_tree_trunk_02_arm.jpg"), "_AScale", .55f, "_ATint", C(.78f, .72f, .68f), "_ANormal", 1.6f, "_Edge", .3f, "_Rough", 1.1f);
            Setup.Mat("Tree/Amber", "Academy/Foliage", "_BaseMap", Setup.Tex(CV + "amber_leaf_c.png"), "_BumpMap", Setup.Tex(CV + "amber_nor.png"), "_Cut", .42f, "_Through", 1.1f, "_Wind", .30f, "_Stiff", 7f, "_Up", .15f, "_ANormal", .7f, "_BaseColor", C(1f, .92f, .85f));
            object[] G(string a, string ground) => new object[] { "_A", Setup.Tex("Assets/Academy/Art/Tex/" + a + "_c.jpg"), "_AN", Setup.Tex("Assets/Academy/Art/Tex/" + a + "_nor.jpg"), "_AM", Setup.Tex("Assets/Academy/Art/Tex/" + a + "_arm.jpg"), "_WorldGrain", 1, "ACADEMY_REST_WS", true, "_Var", 0f, "_Edge", 0f, "_M", Setup.Tex("Assets/Academy/Art/Tex/coast_sand_rocks_02_c.jpg"), "_MTint", C(.36f, .44f, .20f) };
            Setup.Mat("Stone/GardenGround", "Academy/Stone", Setup.J(G("forrest_ground_01", null), new object[] { "_AScale", .34f, "_Macro", 1, "_MACRO", true, "_MossOn", 1, "_MOSS", true, "_Moss", .42f, "_ATint", C(.62f, .60f, .46f) }));
            Setup.Mat("Stone/Cobbles", "Academy/StoneDeep", Setup.J(G("mossy_cobblestone", null), new object[] { "_AScale", .42f, "_MossOn", 0, "_MOSS", false, "_Disp", .13f, "_ATint", C(.95f, .93f, .9f), "_ANormal", 1.2f }));
            var water = Setup.Mat("Fx/PoolWater", "Academy/Water"); water.CopyPropertiesFromMaterial(Setup.Get("Fx/LakeWater")); Setup.Mat("Fx/PoolWater", "Academy/Water", "_Clear", 4.5f, "_Bump", .16f, "_Shallow", C(.05f, .20f, .19f), "_Deep", C(.01f, .05f, .06f), "_GlowIn", C(0, 0, 0), "_Current", new Vector4(.2f, .8f, .22f, .9f), "_Mirror", 1f);
            Setup.Mat("Fx/LakeWater", "Academy/Water", "_Current", new Vector4(.3f, .6f, .14f, .8f)); AssetDatabase.SaveAssets();
        }

        /// <summary>Ground-truth ambient occlusion, the lighter renderer for mirror images, and shadow settings.</summary>
        public static string Pipe()
        {
            const string S = "Assets/Academy/Settings/"; var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(S + "Academy_RPAsset.asset"); var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(S + "Academy_Renderer.asset");
            foreach (var f in rd.rendererFeatures.OfType<ScreenSpaceAmbientOcclusion>()) { var so = new SerializedObject(f); void P(string n, float v) { var p = so.FindProperty("m_Settings." + n); if (p == null) { Debug.LogWarning("no " + n); return; } if (p.propertyType == SerializedPropertyType.Float) p.floatValue = v; else if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = v > 0; else p.intValue = (int)v; } P("Mode", 1); P("Downsample", 1); P("Intensity", 1.5f); P("Radius", .9f); P("GTAODirectionCount", 2); P("GTAOStepCount", 4); P("DirectLightingStrength", .25f); so.ApplyModifiedPropertiesWithoutUndo(); }
            rd.depthPrimingMode = DepthPrimingMode.Auto;      // nothing is shaded twice
            var mp = S + "Academy_Mirror.asset"; if (!System.IO.File.Exists(mp)) { AssetDatabase.CopyAsset("Assets/Settings/PC_Renderer.asset", mp); }
            var mr = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(mp); { var so = new SerializedObject(mr); so.FindProperty("m_RendererFeatures").ClearArray(); so.FindProperty("m_RendererFeatureMap").ClearArray(); so.ApplyModifiedPropertiesWithoutUndo(); }
            var o = new SerializedObject(rp); var l = o.FindProperty("m_RendererDataList"); l.arraySize = 2; l.GetArrayElementAtIndex(1).objectReferenceValue = mr; o.FindProperty("m_ShadowDistance").floatValue = 46; o.FindProperty("m_ShadowCascadeCount").intValue = 3; o.FindProperty("m_Cascade3Split").vector2Value = new Vector2(.12f, .40f); o.FindProperty("m_RenderScale").floatValue = 1; o.FindProperty("m_UpscalingFilter").intValue = 0; o.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rp); EditorUtility.SetDirty(rd); EditorUtility.SetDirty(mr); AssetDatabase.SaveAssets(); return "pipeline ready";
        }

        public static string Build()
        {
            Mats(); Pipe(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); CaveBuild.Ambient();
            var cave = CaveBuild.Shell(null); var pass = PassageBuild.Shell(null); Physics.SyncTransforms(); Backing(pass); Fill(pass); Physics.SyncTransforms(); Dress.Cave(cave); Dress.Passage(pass); Physics.SyncTransforms(); var garden = Garden.Shell(null); Physics.SyncTransforms(); Dress.Cliffs(garden); Physics.SyncTransforms(); var beyond = BridgeBuild.Shell(garden); Physics.SyncTransforms(); Dress.Nave(beyond.nave, BridgeBuild.Front, BridgeBuild.Up); Physics.SyncTransforms();
            foreach (var r in cave.GetComponentsInChildren<Renderer>().Concat(pass.GetComponentsInChildren<Renderer>())) if (r.shadowCastingMode == ShadowCastingMode.On && !r.GetComponentInParent<LODGroup>() && !r.name.StartsWith("coach")) r.shadowCastingMode = ShadowCastingMode.TwoSided;
            // the student wakes beside the crash
            var st = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/Student.prefab")); var at = new Vector3(-4.6f, 0, -14.2f); at.y = Kit.Ground(at.x, at.z) + .05f; st.transform.SetPositionAndRotation(at, Quaternion.Euler(0, 22, 0)); st.GetComponentInChildren<Lantern>(true).bright = 5.5f;
            var pr = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/Professor.prefab")); var pp = new Vector3(-3.5f, 0, 22.6f); pp.y = Kit.Ground(pp.x, pp.z); pr.transform.SetPositionAndRotation(pp, Quaternion.Euler(0, 165, 0));
            var cam = Gym.Camera(); cam.GetComponent<CamRig>().target = st.transform; var lens = cam.GetComponentInChildren<Camera>(); lens.farClipPlane = 1500; cam.transform.SetPositionAndRotation(st.transform.TransformPoint(.42f, 1.72f, -3.1f), Quaternion.Euler(5, 22, 0)); lens.GetUniversalAdditionalCameraData().taaSettings.contrastAdaptiveSharpening = .35f;
            var lantern = Crash(cave); var gate = Gate(cave);
            var lv = new GameObject("Level").AddComponent<Level>(); lv.lantern = lantern; lv.gate = gate; lv.hints = Words(); lv.bridge = beyond.bridge; lv.riddle = beyond.riddle; lv.door = beyond.door; lv.bridgeEnd = BridgeBuild.Z + BridgeBuild.Len + .6f; lv.doorAt = BridgeBuild.Front; lv.endAt = BridgeBuild.Front + BridgeBuild.Top + 1.3f; lv.beneath = beyond.nave.GetComponent<Beneath>(); lv.watcher = beyond.nave.GetComponent<Watcher>(); lv.guide = Guiding(pr, lv); lv.flight = FlightBuild.Put(); lv.depths = DepthsBuild.Put(lv, beyond.nave, cave, out var hall2, out var cavern2); lv.deep = DepthsBuild.Border; Physics.SyncTransforms();
            var lc = Grade.Put("Cave", CaveBuild.Look(), lv.transform); var lp = Grade.Put("Passage", PassageBuild.Look(), lv.transform, true, 0, 1); var lg = Grade.Put("Garden", Garden.Look(), lv.transform, true, 0, 2); var ln = Grade.Put("Nave", BridgeBuild.NaveLook(), lv.transform, true, 0, 3); var lf = Grade.Put("Flight", FlightBuild.Look(), lv.transform, true, 0, 4); var lh = Grade.Put("Sunken hall", DepthsBuild.HallLook(), lv.transform, true, 0, 5); var ld = Grade.Put("Deep cavern", DepthsBuild.CavernLook(), lv.transform, true, 0, 6); var bd = DepthsBuild.Border; var cf = DepthsBuild.CaveFrom;
            lv.zones = new[]
            {
                new Level.Zone { name = "Cave", root = cave, look = lc, from = -200, to = 29.5f, blend = 5, seeFrom = -200, seeTo = 71, sky = C(.44f, .58f, .70f), mid = C(.30f, .38f, .45f), ground = C(.20f, .185f, .165f), reflection = .5f, skyBoost = 4.5f, heroA = C(.50f, 1.5f, 2.0f), heroB = C(1.7f, 1.0f, .52f), heroF = C(.38f, .38f, .38f) },
                new Level.Zone { name = "Passage", root = pass, look = lp, from = 29.5f, to = 80f, blend = 5, seeFrom = -200, seeTo = bd, sky = C(.32f, .36f, .43f), mid = C(.27f, .28f, .30f), ground = C(.21f, .18f, .15f), reflection = .55f, skyBoost = 1.7f, heroA = C(.70f, 1.15f, 2.0f), heroB = C(2.0f, 1.12f, .52f), heroF = C(.42f, .38f, .34f) },
                new Level.Zone { name = "Nave", root = beyond.nave, look = ln, from = BridgeBuild.Front + 2, to = bd, blend = 4, seeFrom = 84, seeTo = bd, when = lv.door, sky = C(.62f, .70f, .80f), mid = C(.48f, .54f, .61f), ground = C(.35f, .35f, .36f), reflection = .6f, skyBoost = 1.5f, heroA = C(.35f, .95f, 1.25f), heroB = C(1.0f, .75f, .50f), heroF = C(.30f, .31f, .32f) },
                new Level.Zone { name = "Garden", root = garden, look = lg, from = 80f, to = BridgeBuild.Front + 2, blend = 5, seeFrom = 24, seeTo = bd, sky = Garden.Sky, mid = Garden.Mid, ground = Garden.Low, reflection = .9f, heroA = C(2.6f, 1.75f, 1.0f), heroB = C(.70f, .90f, 1.2f), heroF = C(.46f, .43f, .40f) },
                new Level.Zone { name = "Sunken hall", root = hall2, look = lh, from = bd, to = cf, blend = 5, seeFrom = bd, seeTo = cf + 34, when = lv.watcher.seal, sky = C(.42f, .56f, .66f), mid = C(.32f, .41f, .47f), ground = C(.22f, .26f, .28f), reflection = .7f, skyBoost = 1.5f, heroA = C(.40f, 1.15f, 1.55f), heroB = C(1.1f, .78f, .48f), heroF = C(.34f, .36f, .38f) },
                new Level.Zone { name = "Deep cavern", root = cavern2, look = ld, from = cf, to = 1500, blend = 5, seeFrom = cf - 18, seeTo = 1500, when = lv.depths.door, sky = C(.34f, .46f, .58f), mid = C(.24f, .32f, .39f), ground = C(.17f, .17f, .17f), reflection = .5f, skyBoost = 2.6f, haze = .45f, heroA = C(.42f, 1.3f, 1.8f), heroB = C(1.5f, .85f, .45f), heroF = C(.36f, .37f, .38f) },
                new Level.Zone { name = "Flight", root = lv.flight.transform, look = lf, from = 2000, to = 9000, blend = 5, seeFrom = 1500, seeTo = 9000, sky = C(.56f, .70f, 1.04f), mid = C(.78f, .64f, .60f), ground = C(.74f, .60f, .56f), reflection = .8f, heroA = C(.6f, .5f, .4f), heroB = C(.75f, .50f, .32f) },
            };
            lv.sun = Garden.Sun(); lv.veils = Veils(pass, garden); Casters(lv.sun, pass, garden, st.transform, pr.transform);
            var rip = new GameObject("Water light").AddComponent<Ripples>(); rip.transform.SetParent(lv.transform); rip.pools = new[] { new Ripples.Pool { centre = new Vector3(20, -1.05f, 0), half = new Vector2(17, 28), light = C(.16f, .72f, .95f), strength = 4.2f, reach = 4.5f, scale = 1.15f }, new Ripples.Pool { centre = Garden.Pool, half = new Vector2(Garden.PoolR.x, Garden.PoolR.y), light = C(1f, .93f, .80f), strength = 3.4f, reach = 2.2f, scale = 2.0f }, new Ripples.Pool { centre = beyond.nave.TransformPoint(BridgeBuild.PoolAt), half = new Vector2(1.8f, 3.4f), light = C(.20f, .80f, 1f), strength = 3.6f, reach = 3.6f, scale = 1.9f }, new Ripples.Pool { centre = lv.depths.transform.TransformPoint(0, DepthsBuild.Water, 15), half = new Vector2(9.4f, 10), light = C(.20f, .80f, 1f), strength = 4.0f, reach = 5.5f, scale = 1.5f }, new Ripples.Pool { centre = lv.depths.transform.TransformPoint(20, -1.05f, DepthsBuild.Cave), half = new Vector2(17, 28), light = C(.16f, .72f, .95f), strength = 3.6f, reach = 4.5f, scale = 1.15f } };
            foreach (var w in new[] { cave.Find("Lake"), garden.Find("Pool") }) if (w) w.gameObject.AddComponent<PlanarMirror>();
            Sounds(lv, cave, st, pr);
            lv.gameObject.AddComponent<SunSoft>(); Probe(lv, cave.Find("Cave reflections"), "CaveReflections"); Probe(lv, pass.Find("Hall reflections"), "HallReflections"); Probe(lv, garden.Find("Garden reflections"), "GardenReflections"); { var mist = garden.GetComponentsInChildren<Light>(true).Where(l => l.name == "Mist light").ToArray(); foreach (var l in mist) l.enabled = false; Probe(lv, beyond.nave.Find("Nave reflections"), "NaveReflections"); Probe(lv, hall2.Find("Hall reflections 2"), "SunkenReflections"); Probe(lv, cavern2.Find("Cavern reflections"), "CavernReflections"); foreach (var l in mist) l.enabled = true; } { var fr = lv.flight.transform; var hide = new[] { lv.flight.coach.gameObject, lv.flight.drake.gameObject, lv.flight.shieldBall.gameObject }; foreach (var o in hide) o.SetActive(false); var was = RenderSettings.skybox; RenderSettings.skybox = lv.flight.sky; FlightBuild.Stage(1); Probe(lv, fr.Find("Flight reflections"), "FlightReflections"); FlightBuild.Stage(0); RenderSettings.skybox = was; foreach (var o in hide) o.SetActive(true); } lv.Preview(st.transform.position.z); EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Scene); First(); return "level saved, renderers " + Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include).Length;
        }
        /// <summary>What can never be seen from the garden (the hall and passage below) and what can never be seen from the hall (everything low in the garden).</summary>
        static Level.Veil[] Veils(Transform pass, Transform garden)
        {
            bool Low(Renderer r) { var n = r.name; return n.StartsWith("Grass") || n.StartsWith("Ground") || n.StartsWith("Cobbled") || n.StartsWith("Fallen") || n.StartsWith("Pool") || n.StartsWith("fern") || n.StartsWith("celandine") || r.bounds.max.y < Garden.Y + .5f; }
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Dark below"; Object.DestroyImmediate(q.GetComponent<Collider>()); q.transform.SetParent(pass, false); q.transform.localPosition = new Vector3(0, 2.6f, PassageBuild.HE + .9f); q.transform.localRotation = Quaternion.Euler(0, 180, 0); q.transform.localScale = new Vector3(6.1f, 9, 1); var dark = q.GetComponent<Renderer>(); dark.sharedMaterial = Setup.Mat("Stone/Dark", "Universal Render Pipeline/Unlit", "_BaseColor", C(.012f, .008f, .005f)); dark.shadowCastingMode = ShadowCastingMode.Off;
            var q2 = Object.Instantiate(q, pass); q2.name = "Dark cave"; q2.transform.localPosition = new Vector3(0, 3, 25.4f); q2.transform.localScale = new Vector3(16, 14, 1); var cave = q2.GetComponent<Renderer>();      // the cave is not drawn any more from the stairs on: without this the sky would shine through the gateway
            return new[]
            {
                new Level.Veil { name = "Below", from = -200, to = 92, parts = pass.GetComponentsInChildren<Renderer>(true).Where(r => r.bounds.max.z < 65.5f && r.name != "earth" && r.name != "Dark below" && r.name != "Dark cave").ToArray(), lights = pass.GetComponentsInChildren<Light>(true).Where(l => l.transform.position.z < 65.5f).ToArray() },
                new Level.Veil { name = "Mist light", from = 60, to = BridgeBuild.Front + 3, parts = new Renderer[0], lights = garden.GetComponentsInChildren<Light>(true).Where(l => l.name == "Mist light").ToArray() },
                new Level.Veil { name = "Dark below", from = 92, to = DepthsBuild.Border, parts = new[] { dark }, lights = new Light[0] },
                new Level.Veil { name = "Dark cave", from = 71, to = 92, parts = new[] { cave }, lights = new Light[0] },
                new Level.Veil { name = "Garden floor", from = 60, to = DepthsBuild.Border, parts = garden.GetComponentsInChildren<Renderer>(true).Where(Low).ToArray(), lights = new Light[0] },
            };
        }
        /// <summary>Only things that can really stand in the sunlight are drawn into the sun's shadows.</summary>
        static void Casters(Light sun, Transform pass, Transform garden, params Transform[] people)
        {
            const uint Sunlit = 1u << 1; var d = sun.GetComponent<UniversalAdditionalLightData>(); d.customShadowLayers = true; d.shadowRenderingLayers = Sunlit; void Add(Renderer r) { r.renderingLayerMask |= Sunlit; }
            foreach (var r in garden.GetComponentsInChildren<Renderer>(true)) if (!r.name.StartsWith("Ground") && !r.name.StartsWith("Pool")) Add(r); foreach (var r in pass.GetComponentsInChildren<Renderer>(true)) if (r.name == "earth" || r.bounds.max.z > 65.5f) Add(r); foreach (var t in people) foreach (var r in t.GetComponentsInChildren<Renderer>(true)) Add(r);
        }
        /// <summary>Air, water, echo, music and footsteps.</summary>
        static void Sounds(Level lv, Transform cave, GameObject student, GameObject professor)
        {
            var am = lv.gameObject.AddComponent<Ambience>(); am.works = new Work[] { lv.gate, lv.bridge, lv.door, lv.watcher.seal, lv.depths.way, lv.depths.seal }; am.waters = new[] { new Ambience.Water { centre = new Vector3(22, -1.05f, 0), half = new Vector2(15, 26) }, new Ambience.Water { centre = Garden.Pool, half = Garden.PoolR * .86f }, new Ambience.Water { centre = lv.beneath.transform.TransformPoint(BridgeBuild.PoolAt), half = new Vector2(1.8f, 3.4f) }, new Ambience.Water { centre = lv.depths.transform.TransformPoint(0, DepthsBuild.Water, 15), half = new Vector2(9, 9.6f) }, new Ambience.Water { centre = lv.depths.transform.TransformPoint(22, -1.05f, DepthsBuild.Cave), half = new Vector2(15, 26) } }; am.cavern = DepthsBuild.CaveFrom; am.indoors = BridgeBuild.Front + 1.5f;
            am.crystals = cave.GetComponentsInChildren<Light>(true).Where(l => l.name == "Mineral light").Select(l => l.transform.position).ToArray(); am.path = Enumerable.Range(0, 38).Select(i => new Vector3(Garden.PathX(80.7f + i * 2), 1.4f, 80.7f + i * 2)).ToArray(); student.AddComponent<Footfalls>(); professor.AddComponent<Footfalls>().volume = .7f;
        }
        /// <summary>Pictures of the level, each with the light and air of its place: "px,py,pz,tx,ty,tz,fov;..."</summary>
        public static string See(string file, int w, int h, int cols, int frames, string views)
        {
            var lv = Object.FindFirstObjectByType<Level>(); var vs = views.Split(';'); var rows = (vs.Length + cols - 1) / cols; var big = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false);
            for (var i = 0; i < vs.Length; i++)
            {
                var f = System.Array.ConvertAll(vs[i].Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); lv.Preview(f[1] > 1000 ? 5000 : f[2]); var air = lv.flight.gameObject; var was = air.activeSelf; /* the game puts the flight away as well once it is over */ air.SetActive(f[1] > 1000); var tmp = file + ".tmp.png"; Shot.Look(tmp, f[0], f[1], f[2], f[3], f[4], f[5], f.Length > 6 ? f[6] : 60, w, h, frames); var t = new Texture2D(2, 2); t.LoadImage(System.IO.File.ReadAllBytes(tmp)); System.IO.File.Delete(tmp); air.SetActive(was); big.SetPixels(i % cols * w, (rows - 1 - i / cols) * h, w, h, t.GetPixels()); Object.DestroyImmediate(t);
            }
            big.Apply(); System.IO.File.WriteAllBytes(file, big.EncodeToJPG(90)); Object.DestroyImmediate(big); return file;
        }
        static void First() { var l = EditorBuildSettings.scenes.Where(s => s.path != Scene).ToList(); l.Insert(0, new EditorBuildSettingsScene(Scene, true)); EditorBuildSettings.scenes = l.ToArray(); }

        /// <summary>One picture of the surroundings for soft reflections, saved with the project.</summary>
        static void Probe(Level lv, Transform t, string name)
        {
            var p = t ? t.GetComponent<ReflectionProbe>() : null; if (!p) return; var f = "Assets/Academy/Settings/" + name + ".exr"; lv.Preview(t.position.y > 1000 ? 5000 : t.position.z); p.mode = ReflectionProbeMode.Baked; if (Lightmapping.BakeReflectionProbe(p, f)) { AssetDatabase.ImportAsset(f); p.mode = ReflectionProbeMode.Custom; p.customBakedTexture = AssetDatabase.LoadAssetAtPath<Texture>(f); } else { p.mode = ReflectionProbeMode.Custom; Debug.LogWarning("reflection picture not made: " + name); }
        }

        /// <summary>Solid earth behind the walls, so a missing stone shows a rough core and never the outside.</summary>
        static void Backing(Transform pass)
        {
            var g = Kit.Group("Behind the walls", pass); var m = Setup.Get("Stone/Mortar"); void Box(float x0, float x1, float y0, float y1, float z0, float z1) { var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = "core"; b.transform.SetParent(g, false); b.transform.localPosition = new Vector3((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2); b.transform.localScale = new Vector3(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0), Mathf.Abs(z1 - z0)); b.GetComponent<Renderer>().sharedMaterial = m; }
            float Z = 28.95f, BAY = 4.1f, HZ = PassageBuild.HZ, HE = PassageBuild.HE;
            for (var i = 0; i < 4; i++) { if (i != 2) { Box(-3.3f, -2.86f, -.3f, 3.5f, Z + BAY * i, Z + BAY * (i + 1)); Box(2.86f, 3.3f, -.3f, 3.5f, Z + BAY * i, Z + BAY * (i + 1)); } else Box(-4.2f, -3.72f, -.3f, 3.5f, Z + BAY * i, Z + BAY * (i + 1)); }
            Box(-8.6f, -8.05f, -.3f, 7.6f, HZ, HE); Box(8.05f, 8.6f, -.3f, 7.6f, HZ, HZ + 4.5f * 2); Box(8.05f, 8.6f, -.3f, 7.6f, HZ + 4.5f * 3, HE); Box(7.3f, 8.6f, 4.4f, 7.6f, HZ + 9, HZ + 13.5f);
float SZ = HE + .62f, z1 = SZ + 3.4f, run = .42f, z2 = z1 + 20 * run, z3 = z2 + 4.6f; for (var s = -1; s <= 1; s += 2) { Box(s * 2.44f, s * 2.9f, -1.5f, 6.2f, SZ - .3f, z3 - .4f); Box(s * 3.42f, s * 3.48f, 6.9f, 8.6f, HZ, HE); Box(s * 3.46f, s * 7.3f, 7.48f, 7.9f, HZ, HE); }
            Box(6.9f + .45f, 13.4f, 5.6f, 6f, HZ + 8, HZ + 15); Box(12.9f, 13.4f, -.3f, 6, HZ + 8, HZ + 15); Box(2.5f, 7, -.5f, -.14f, Z + BAY * 2, Z + BAY * 3 + .4f); Box(2.9f, 7.2f, 3.38f, 3.7f, Z + BAY * 2, Z + BAY * 3 + .4f); Box(6.8f, 7.2f, -.3f, 3.6f, Z + BAY * 2, Z + BAY * 3 + .4f); Box(-4.2f, -2.75f, 3.3f, 3.7f, Z + BAY * 2, Z + BAY * 3);
            // dark earth all round: only the hole over the hall and the top of the stairs are open
            var v = new List<Vector3>(); var t = new List<int>(); void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { var k = v.Count; v.AddRange(new[] { a, b, c, d }); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
            void Tunnel(float X, float Y0, float Y1, float A, float B, float open0, float gap0, float open1, float gap1, float h0, float h1)
            {
                Q(new Vector3(-X, Y0, A), new Vector3(-X, Y1, A), new Vector3(-X, Y1, B), new Vector3(-X, Y0, B)); Q(new Vector3(X, Y0, B), new Vector3(X, Y1, B), new Vector3(X, Y1, A), new Vector3(X, Y0, A)); Q(new Vector3(-X, Y0, A), new Vector3(-X, Y0, B), new Vector3(X, Y0, B), new Vector3(X, Y0, A));
                void Top(float x0, float x1, float za, float zb) => Q(new Vector3(x0, Y1, za), new Vector3(x1, Y1, za), new Vector3(x1, Y1, zb), new Vector3(x0, Y1, zb)); if (h1 > h0) { Top(-X, X, A, h0); Top(-X, X, h1, B); Top(-X, -4, h0, h1); Top(4, X, h0, h1); } else Top(-X, X, A, B);
                void End(float z, float o, float g, bool far) { if (o >= X) return; void W(float x0, float x1, float y0, float y1) { if (far) Q(new Vector3(x0, y0, z), new Vector3(x0, y1, z), new Vector3(x1, y1, z), new Vector3(x1, y0, z)); else Q(new Vector3(x1, y0, z), new Vector3(x1, y1, z), new Vector3(x0, y1, z), new Vector3(x0, y0, z)); } W(-X, -o, Y0, Y1); W(o, X, Y0, Y1); W(-o, o, g, Y1); } End(A, open0, gap0, false); End(B, open1, gap1, true);
            }
            Tunnel(14, -1.6f, 12.6f, 29.3f, HE + .62f, 2.7f, 7.0f, 2.35f, 6.3f, HZ + 5.5f, HZ + 14.5f); Tunnel(3.1f, -1.6f, 10.3f, HE + .60f, z3 - 2.7f, 9, 0, 9, 0, 1, 0);
            var me = new Mesh { name = "earth" }; me.SetVertices(v); me.SetTriangles(t, 0); me.RecalculateNormals(); me.SetUVs(1, v.ConvertAll(q => new Vector4(q.x, q.y, q.z, 0))); me.SetColors(v.ConvertAll(q => new Color(.25f, 0, 0, .5f))); me.RecalculateTangents(); me.RecalculateBounds(); var e = new GameObject("earth"); e.transform.SetParent(g, false); e.AddComponent<MeshFilter>().sharedMesh = TreeMaker.Save(me, "passage_earth"); var er = e.AddComponent<MeshRenderer>(); er.sharedMaterial = m; er.shadowCastingMode = ShadowCastingMode.TwoSided;
        }
        static void Glow(Transform g, Vector3 p, Color c, float power, float range, float fog = .3f) => Kit.Lamp("Lamp", g, p, c, power, range, false, fog);
        internal static void Candles(Transform g, Vector3 p, string piece, float power, float s = 1)
        {
            var o = Kit.Piece("brass_candleholders", piece, g, p, Quaternion.Euler(0, p.z * 40, 0), s, false); if (!o) return; var b = o.GetComponent<MeshFilter>().sharedMesh.bounds; var f = new GameObject("Flame"); f.transform.SetParent(o.transform, false); f.transform.localPosition = new Vector3(b.center.x, b.max.y - .015f, b.center.z); f.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Academy/Art/Fx/FlameCards.asset"); var r = f.AddComponent<MeshRenderer>(); r.sharedMaterial = Setup.Get("Fx/Flame"); r.shadowCastingMode = ShadowCastingMode.Off; var mp = new MaterialPropertyBlock();
            var l = Kit.Lamp("Candle light", o.transform, new Vector3(b.center.x, b.max.y + .12f, b.center.z), C(1f, .73f, .46f), power, 7.5f, false, .5f); l.gameObject.AddComponent<Flicker>().power = power;
        }
        /// <summary>Things left behind in the passage: candles that someone lit lately, books, a statue, a chest.</summary>
        static void Fill(Transform pass)
        {
            var g = Kit.Group("Left behind", pass); float HZ = PassageBuild.HZ, HB = 4.5f, HE = PassageBuild.HE; var warm = C(1f, .76f, .50f);
            foreach (var (x, z) in new[] { (-1.9f, 30.2f), (1.95f, 34.6f), (-1.95f, 34.9f), (1.95f, 43.6f), (-1.95f, 43.9f) }) Candles(g, new Vector3(x, .01f, z), "brass_candleholder_03", 2.6f);
            foreach (var s in new[] { -1, 1 }) { Candles(g, new Vector3(s * 1.55f, .41f, HZ + 9 + 1.0f), "brass_candleholder_02", .95f); Candles(g, new Vector3(s * 6.2f, .01f, HZ + HB * .5f), "brass_candleholder_03", 2.8f); Candles(g, new Vector3(s * 6.2f, .01f, HZ + HB * 3.5f), "brass_candleholder_03", 2.8f); Candles(g, new Vector3(s * 2.2f, .01f, HE - .7f), "brass_candleholder_03", 2.4f); }
            { var sm = Setup.Get("Scan/gothic_statue"); if (sm) { sm.SetColor("_BaseColor", C(.50f, .475f, .43f)); EditorUtility.SetDirty(sm); } } Kit.Scan("gothic_statue", g, new Vector3(0, .85f, HZ + 9), new Vector3(0, 180, 0), 1.25f); Kit.Lamp("Statue light", g, new Vector3(0, 3.4f, HZ + 6.8f), C(.8f, .88f, 1f), 1.6f, 6, false, .1f);
            var ch = Kit.Group("Chest", g, new Vector3(-6.0f, 0, HZ + HB * 2.5f)); ch.localRotation = Quaternion.Euler(0, 90, 0); Kit.All("treasure_chest", ch);
            for (var i = 1; i <= 9; i++) Kit.Piece("book_encyclopedia_set_01", "book_encyclopedia_set_01_book0" + i, g, new Vector3(5.75f + (i % 3) * .05f, .03f + i * .035f, HZ + HB * 1.5f + (i % 2) * .05f), Quaternion.Euler(0, i * 23, 90), 1, false);
            // cold light through cracks in the roof, against the warm candles; fallen stones along the walls; ferns where daylight reaches
            foreach (var (x, z) in new[] { (.7f, 32.6f), (-.6f, 39.4f), (-5.6f, HZ + 3.4f), (5.4f, HZ + 14.2f) }) { var top = Physics.Raycast(new Vector3(x, 1.2f, z), Vector3.up, out var up, 16) ? up.point.y - .12f : 4; Kit.Spot("Roof crack", g, new Vector3(x, top, z), new Vector3(x + .5f, 0, z + .5f), C(.50f, .74f, 1f), top > 6 ? 330 : 120, top + 3, 30, .35f, false, 13f); }
            { var rr = new System.Random(8); float R(float a, float b) => a + (float)rr.NextDouble() * (b - a); var fg = Kit.Group("Fallen stones", g); for (var i = 0; i < 330; i++) { var z = R(29.5f, HE + 5); var from = new Vector3(z > HZ && z < HE ? R(-6, 6) : 0, .35f, z); var dir = z > HZ && z < HE && i % 3 == 0 ? new Vector3(0, 0, i % 2 == 0 ? 1 : -1) : new Vector3(i % 2 == 0 ? 1 : -1, 0, 0); if (!Physics.Raycast(from, dir, out var w, 12, ~(1 << 2 | 1 << 8))) continue; var p = w.point - dir * (.04f + .55f * R(0, 1) * R(0, 1)); if (!Physics.Raycast(p + Vector3.up * .3f, Vector3.down, out var f, 1.2f, ~(1 << 2 | 1 << 8)) || f.normal.y < .9f) continue; var q = CaveBuild.Small[rr.Next(CaveBuild.Small.Length)].Split('/'); Kit.Scan(q[0], fg, f.point - Vector3.up * .01f, new Vector3(R(-20, 20), R(0, 360), R(-20, 20)), R(.16f, .62f), q[1], false, .02f, false); }
              foreach (var (cx, cz, n, sp) in new[] { (-3.4f, HZ + 10.5f, 7, 1.5f), (3.3f, HZ + 11.5f, 6, 1.4f), (-1.75f, HE + 5.4f, 5, .45f), (1.75f, HE + 5.6f, 5, .45f), (-5.6f, HZ + 3.4f, 5, 1.0f), (5.4f, HZ + 14.2f, 6, 1.1f) }) for (var i = 0; i < n; i++) CaveBuild.Fern(fg, new Vector3(cx + R(-sp, sp), 1.2f, cz + R(-sp, sp)), R(.45f, .95f), rr, ~(1 << 2 | 1 << 8)); }
            Kit.Lamp("Stair fill", g, new Vector3(0, 3.2f, HE + 7), C(.75f, .82f, 1f), 3.2f, 11, false, .15f); Kit.Lamp("Room glow", g, new Vector3(9.6f, 2.2f, HZ + HB * 2.5f), warm, 5, 7, false, .4f);
            var hp = new GameObject("Hall reflections").AddComponent<ReflectionProbe>(); hp.transform.SetParent(pass, false); hp.transform.localPosition = new Vector3(0, 2.6f, HZ + 4.5f); hp.center = new Vector3(0, 1.2f, 4.5f); hp.size = new Vector3(17, 9, 20); hp.resolution = 128; hp.boxProjection = true; hp.hdr = true; hp.nearClipPlane = .2f; hp.farClipPlane = 60; hp.clearFlags = ReflectionProbeClearFlags.SolidColor; hp.backgroundColor = Color.black; hp.importance = 2;
            var dust = FxMaker.Sys("Dust in the light", g, Setup.Get("Fx/Mote"), true, 8, FxMaker.R(6, 12), FxMaker.R(.01f, .06f), FxMaker.R(.006f, .018f), 0, 260); dust.transform.localPosition = new Vector3(0, 3, HZ + 8.5f); FxMaker.Emit(dust, 26); FxMaker.Shape(dust, ParticleSystemShapeType.Box, 1, 0, new Vector3(6, 6, 7)); FxMaker.Curl(dust, .05f, .3f); FxMaker.Fade(dust, Color.white, Color.white, (0, 0), (.2f, 1), (.8f, 1), (1, 0));
        }
        static PickUp Crash(Transform cave)
        {
            var g = Kit.Group("Crash", cave); float Y(float x, float z) => Kit.Ground(x, z); Quaternion Tilt(float a, float b, float c) => Quaternion.Euler(a, b, c);
            void Crate(float x, float z, float yaw, float s, float tip) { var o = Kit.Group("Crate", g, new Vector3(x, Y(x, z) - .04f, z)); o.localRotation = Tilt(tip, yaw, tip * .6f); o.localScale = Vector3.one * s; Kit.Piece("wooden_crate_02", "wooden_crate_02_crate", o, Vector3.zero, Quaternion.identity); if (tip < 10) Kit.Piece("wooden_crate_02", "wooden_crate_02_lid", o, new Vector3(.1f, .45f, .05f), Tilt(0, 9, 4)); else Kit.Piece("wooden_crate_02", "wooden_crate_02_lid", o, new Vector3(.9f, .05f, .6f), Tilt(-tip, 30, 0)); }
            Wreck(g); Crate(-5.6f, -8.9f, 24, 1.1f, 4); Crate(-10.6f, -9.0f, 110, 1f, 26); Crate(-5.2f, -10.6f, -35, .85f, -14);
            foreach (var (x, z, n, a) in new[] { (-5.4f, -12.6f, 1, 20f), (-6.6f, -8.6f, 2, 200f) }) { var o = Kit.Group("Suitcase", g, new Vector3(x, Y(x, z) + .06f, z)); o.localRotation = Tilt(84, a, 0); foreach (var p in new[] { "bottom", "clasp", "handle", "top" }) Kit.Piece("vintage_suitcase", "vintage_suitcase_0" + n + "_" + p, o, Vector3.zero, Quaternion.identity); }
            var at = new Vector3(-3.6f, 0, -10.4f); at.y = Y(at.x, at.z); var l = new GameObject("Lantern to find").AddComponent<PickUp>(); l.transform.SetParent(g, false); l.transform.localPosition = at; var h = new GameObject("model").transform; h.SetParent(l.transform, false); h.localPosition = new Vector3(0, .27f, 0); h.localRotation = Tilt(0, 30, 0); People.LanternModel(h, out var lamp, out _); lamp.shadows = LightShadows.None; lamp.range = 7; lamp.intensity = 5.5f; l.lamp = lamp; return l;
        }
        public static Vector3 WreckAt = new Vector3(-8.3f, -.12f, -12.0f), WreckTurn = new Vector3(6, 138, -21);
        /// <summary>The carriage as it came to rest under the hole in the roof, and the parts that flew off.</summary>
        static void Wreck(Transform g)
        {
            float Y(float x, float z) => Kit.Ground(x, z); var w = Kit.Group("Wreck", g); var at = WreckAt; at.y += Y(at.x, at.z); var c = Kit.Piece("wreck", "coach", w, at, Quaternion.Euler(WreckTurn)); Physics.SyncTransforms(); var see = new GameObject("Look at the carriage").AddComponent<Inspect>(); see.transform.SetParent(w, false); see.transform.localPosition = at + Vector3.up * .9f; see.reach = 3.3f; see.prompt = "Look at the carriage"; see.words = new[] { "The wheel is split and the sails are torn. It won't fly again.", "Deep claw marks run along its side.", };
            void Lie(string n, float x, float z, Vector3 turn, float up, float s = 1) { if (!Physics.Raycast(new Vector3(x, 4, z), Vector3.down, out var h, 20, 1 << 10)) return; Kit.Piece("wreck", n, w, h.point + h.normal * up, Quaternion.FromToRotation(Vector3.up, h.normal) * Quaternion.Euler(turn), s, n[0] == 'd' || n[0] == 'w'); }
            Lie("door", -5.9f, -11.6f, new Vector3(-84, 40, 0), .05f); Lie("wheel", -6.0f, -14.6f, new Vector3(0, 25, 82), .10f); Lie("felloe", -4.6f, -11.7f, new Vector3(90, 70, 0), .03f); Lie("felloe", -10.8f, -10.2f, new Vector3(90, 200, 0), .03f);
            var r = new System.Random(3); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); for (var i = 0; i < 26; i++) { var a = R(0, 6.283f); var d = R(1.3f, 4.4f); var x = at.x + 1.0f + Mathf.Cos(a) * d; var z = at.z + .6f + Mathf.Sin(a) * d; if ((new Vector2(x, z) - new Vector2(-4.6f, -14.2f)).magnitude < 1.9f) { for (var q = 0; q < 5; q++) R(0, 1); continue; } Lie("plank" + i % 6, x, z, new Vector3(R(-8, 8), R(0, 360), R(-9, 9)), .02f + R(0, .05f), R(.6f, 1.05f)); }
        }
        /// <summary>The gateway stones lie in a heap until Restora lifts them back.</summary>
        static Mend Gate(Transform cave)
        {
            var g = cave.Find("Gateway/Fallen stones"); var n = g.childCount; var t = g.gameObject.AddComponent<SpellTarget>(); t.spell = Spell.Restora; t.label = "Fallen gateway"; t.centre = new Vector3(0, 1.1f, .4f); t.size = 2.4f; t.reach = 16; var m = g.gameObject.AddComponent<Mend>(); m.stones = new Transform[n]; m.home = new Vector3[n]; m.heapPos = new Vector3[n]; m.heapRot = new Quaternion[n]; var r = new System.Random(7); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var top = new Dictionary<int, float>();
            for (var i = 0; i < n; i++)
            {
                var c = g.GetChild(i); m.stones[i] = c; m.home[i] = c.localPosition; var u = (i + .5f) / n; var layer = 1 - Mathf.Sqrt(1 - u); var wide = Mathf.Lerp(2.5f, .5f, layer); var x = R(-wide, wide); var z = R(-1.5f, 1.7f) * Mathf.Lerp(1, .35f, layer) + .1f; var key = Mathf.RoundToInt(x / .7f) * 100 + Mathf.RoundToInt(z / .6f); top.TryGetValue(key, out var y); var b = c.GetComponent<MeshFilter>().sharedMesh.bounds.size; var lie = r.Next(3) == 0; var hgt = Mathf.Min(b.x, Mathf.Min(b.y, b.z)) * .92f; if (y == 0) y = Kit.Ground(g.position.x + x, g.position.z + z, 1.2f) - g.position.y - .05f; m.heapPos[i] = new Vector3(x, y + hgt * .5f, z); m.heapRot[i] = Quaternion.Euler(R(-16, 16) + (lie ? 90 : 0), R(0, 360), R(-16, 16)); top[key] = y + hgt * .86f;
            }
            for (var i = 0; i < n; i++) { m.stones[i].localPosition = m.heapPos[i]; m.stones[i].localRotation = m.heapRot[i]; }
            var bl = new GameObject("Closed way").AddComponent<BoxCollider>(); bl.gameObject.layer = 9; bl.transform.SetParent(g.parent, false); bl.transform.localPosition = new Vector3(0, 3, -.45f); bl.size = new Vector3(6, 8, 3.7f); m.block = bl; return m;
        }
        /// <summary>The professor's lantern, words and way through the level.</summary>
        static Guide Guiding(GameObject who, Level lv)
        {
            var body = who.GetComponentInChildren<Actor>(); var lg = new GameObject("LanternGrip").transform; lg.SetParent(body.transform.Deep("Bip01 L Hand"), false); var lan = new GameObject("Lantern"); lan.transform.SetParent(who.transform, false); var model = People.LanternModel(lan.transform, out var lamp, out var fl); lamp.shadows = LightShadows.None; lamp.range = 10; var sw = lan.AddComponent<Swing>(); sw.anchor = lg; sw.length = .22f; sw.damping = 1.6f; sw.maxAngle = 38; sw.yawFrom = body.transform; var la = lan.AddComponent<Lantern>(); la.lamp = lamp; la.flame = fl; la.holder = body; la.model = model; la.bright = 5; foreach (var t in lan.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = who.layer;
            var g = who.AddComponent<Guide>(); g.lantern = la; g.comfort = new[]
            {
                new Guide.Line { words = "Easy now. Breathe. You're safe.", time = 1.5f, mood = Face.Mood.Warm }, Guide.Reply("Professor? I... I thought we were going to die.", 1.5f),
                new Guide.Line { words = "So did I, for a moment. Are you hurt?", time = 1.5f, mood = Face.Mood.Worried }, Guide.Reply("No. I don't think so. But your arm...", 1.5f),
                new Guide.Line { words = "It will mend. Old bones are stubborn.", time = 1.5f, mood = Face.Mood.Pain }, Guide.Reply("That dragon. Is it still out there?", 1.5f),
                new Guide.Line { words = "Not down here. I won't let anything happen to you. I promise.", time = 1.5f, mood = Face.Mood.Warm }, Guide.Reply("All right. I'm all right.", 1.5f),
                new Guide.Line { words = "Good. Find your lantern, and we'll look for a way out together.", time = 1.5f, mood = Face.Mood.Warm, move = "m_gestic_talk_relaxed_01" },
            }; g.lines = new[]
            {
                new Guide.Line { words = "This isn't an ordinary cave. These structures are older than the academy itself.", move = "m_gestic_presentation_right_01", time = 5.6f, mood = Face.Mood.Wonder, look = new Vector3(0, 5.5f, 27) }, Guide.Reply("Older than the academy? Then who built them?", 3.1f),
                new Guide.Line { words = "Well, this is inconvenient. Let's see whether you remember your restoration lessons.", move = "m_gestic_talk_relaxed_01", time = 5.8f, mood = Face.Mood.Warm, look = new Vector3(0, .9f, 26.6f) }, Guide.Reply("I remember. Restora.", 2.2f),
            };
            Guide.Stop S(float x, float z, bool wait = false, float lx = 0, float ly = 0, float lz = 0) => new Guide.Stop { at = new Vector3(x, 0, z), wait = wait, look = new Vector3(lx, ly, lz) }; float P(float z) => Garden.PathX(z);
            g.way = new[] { S(-1.4f, 25.0f), S(0, 27.6f), S(0, 29.4f), S(-.9f, 31.4f), S(-.9f, 34.4f, true, -2.5f, 1.8f, 35.1f), S(-.9f, 42.6f, true, 2.5f, 1.8f, 43.3f), S(-.9f, 46.6f), S(-2.35f, 51.0f, true, 0, 2.2f, 54.65f), S(-2.45f, 58.4f), S(-.7f, 61.6f), S(-.7f, 64.6f), S(-.8f, 67.4f, true, 0, 5, 80), S(-.8f, 76.4f), S(-.8f, 81.2f), S(P(85) - .5f, 85), S(P(89) - .5f, 89, true, 8.4f, 3.2f, 98), S(P(94) - .5f, 94), S(P(99) - .5f, 99), S(P(101) - .6f, 101), S(P(103) - .8f, 102.8f), S(P(105) - 2.9f, 105.0f), S(P(120) - .8f, 114.6f), S(P(120) - .8f, 126), S(P(120) - .8f, 139.6f, true, P(120), 14, BridgeBuild.Front), S(P(120) - 2.0f, 143.4f), S(P(120) - .9f, BridgeBuild.Front - 9.6f), S(P(120) - .9f, BridgeBuild.Front - 3.2f, true, P(120), 5, BridgeBuild.Front + 8), S(P(120) - .9f, BridgeBuild.Front + 2.6f), S(P(120) - .8f, BridgeBuild.Front + 5.2f, true, P(120), 0, BridgeBuild.Front + 8.8f), S(P(120) - 1.9f, BridgeBuild.Front + 6.3f, true, P(120), 1.6f, BridgeBuild.Front + 12.9f) };
            g.way[4].say = new[] { new Guide.Line { words = "This place was abandoned centuries ago.", move = "m_gestic_presentation_right_01", time = 3.6f, mood = Face.Mood.Wonder, look = new Vector3(-2.5f, 1.8f, 35.1f) }, Guide.Reply("Then who lit the candles?", 1.9f) };
            g.way[7].say = new[] { new Guide.Line { words = "But these footprints are fresh. Someone, or something, has been here.", move = "m_gestic_talk_relaxed_01", time = 5.0f, mood = Face.Mood.Alert, look = new Vector3(-.5f, 0, 49.35f), show = true }, Guide.Reply("Those aren't human.", 1.8f) }; g.way[7].look = new Vector3(-.5f, 0, 49.35f);
            lv.bridgeStop = 20; g.way[20].until = lv.bridge; g.way[20].look = new Vector3(P(120), 2, 126); g.way[20].say = new[] { new Guide.Line { words = "There was a bridge here once. The stones still remember it.", move = "m_gestic_presentation_right_01", time = 4.6f, mood = Face.Mood.Wonder, look = new Vector3(P(120), 1, 127) }, Guide.Reply("Then let's remind them.", 1.7f), new Guide.Line { words = "You've learnt the spell. Now let's see whether you understand when to use it.", move = "m_gestic_talk_relaxed_01", time = 5.4f, mood = Face.Mood.Warm, look = new Vector3(P(109), 4.3f, 109) } };
            lv.doorStop = 25; g.way[25].until = lv.door; g.way[25].look = new Vector3(P(120), 5, BridgeBuild.Front); return g;
        }
        static Hints Words()
        {
            var g = new GameObject("Words"); var cv = g.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; var sc = g.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 1; var h = g.AddComponent<Hints>(); Font F(string n) => AssetDatabase.LoadAssetAtPath<Font>("Assets/Academy/Art/UI/" + n + ".ttf");
            Text T(string n, Font f, int size, Vector2 anchor, float y, Color c) { var t = new GameObject(n).AddComponent<Text>(); t.transform.SetParent(g.transform, false); t.font = f; t.fontSize = size; t.alignment = TextAnchor.MiddleCenter; t.color = c; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; var r = t.rectTransform; r.anchorMin = r.anchorMax = anchor; r.anchoredPosition = new Vector2(0, y); r.sizeDelta = new Vector2(1300, 90); var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = new Color(0, 0, 0, .75f); s.effectDistance = new Vector2(2, -2); return t; }
            h.title = T("Place", F("Cinzel"), 64, new Vector2(.5f, .78f), 0, C(.98f, .93f, .82f)); h.say = T("Hint", F("AlegreyaSans-Medium"), 34, new Vector2(.5f, 0), 96, C(.96f, .95f, .92f)); h.near = T("Near", F("AlegreyaSans-Medium"), 36, new Vector2(.5f, .5f), -170, C(1f, .88f, .66f));
            h.talk = T("Speech", F("AlegreyaSans-Medium"), 36, new Vector2(.5f, 0), 168, C(.98f, .97f, .94f)); h.talk.supportRichText = true; var bk = new GameObject("Dark").AddComponent<Image>(); bk.transform.SetParent(g.transform, false); bk.transform.SetAsFirstSibling(); bk.raycastTarget = false; bk.color = new Color(0, 0, 0, 0); bk.enabled = false; var br = bk.rectTransform; br.anchorMin = Vector2.zero; br.anchorMax = Vector2.one; br.offsetMin = br.offsetMax = Vector2.zero; h.black = bk;
            var d = new GameObject("Aim").AddComponent<Image>(); d.transform.SetParent(g.transform, false); d.rectTransform.sizeDelta = new Vector2(9, 9); d.raycastTarget = false; d.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"); d.color = new Color(1, 1, 1, 0); h.dot = d; return h;
        }
    }
}
