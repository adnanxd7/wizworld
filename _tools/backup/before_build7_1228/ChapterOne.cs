using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    /// <summary>Puts Chapter One together: the headland, the golden hall and the study behind the sealed door. The opening is a film that the start page shows.</summary>
    public static class ChapterOne
    {
        public const string Scene = "Assets/Academy/Scenes/ChapterOne.unity"; static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);
        public static string Build()
        {
            Chapter.Mats(); Chapter.Pipe(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); CaveBuild.Ambient(); var lv = new GameObject("Level").AddComponent<Level>(); var o = lv.outside = OutsideBuild.Put(out var land, out var hall); var root = o.transform;
            {   // the round spell display, the spell menu, and loose stones that a spell can break
                Font F(string n) => AssetDatabase.LoadAssetAtPath<Font>("Assets/Academy/Art/UI/" + n + ".ttf"); var sp = new GameObject("Spells"); var bar = sp.AddComponent<SpellBar>(); bar.title = F("Cinzel"); bar.text = F("AlegreyaSans-Medium"); var book = sp.AddComponent<SpellBook>(); book.title = bar.title; book.text = bar.text;
                foreach (var q in land.GetComponentsInChildren<MeshFilter>(true)) if (q.name.StartsWith("block") && q.sharedMesh && q.GetComponent<MeshCollider>()) { var b = q.gameObject.AddComponent<Breakable>(); b.mesh = q.sharedMesh; b.size = Vector3.Scale(q.sharedMesh.bounds.size, q.transform.lossyScale).magnitude * .5f; }
            }
            GameObject Person(string n, Vector3 at, float yaw) { var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/" + n + ".prefab")); g.transform.SetPositionAndRotation(root.TransformPoint(at), Quaternion.Euler(0, yaw, 0)); return g; }
            var st = Person("Student", o.start, o.startYaw); var pr = Person("Professor", o.start + new Vector3(.7f, 0, 2), o.startYaw + 180); var gd = pr.AddComponent<Guide>(); lv.guide = gd;
            var cam = Gym.Camera(); var crig = cam.GetComponent<CamRig>(); crig.target = st.transform; crig.lens = Grade.Lens(cam.transform); var lens = cam.GetComponentInChildren<Camera>(); lens.farClipPlane = 1500; cam.transform.SetPositionAndRotation(st.transform.TransformPoint(.42f, 1.72f, -3.1f), Quaternion.Euler(5, o.startYaw, 0)); lens.GetUniversalAdditionalCameraData().taaSettings.contrastAdaptiveSharpening = .35f; lv.hints = Chapter.Words();
            // ---- three places, each with its own light. The air comes from Air, not from Unity's fog
            Grade.G Bare(Grade.G g) { g.fog = false; return g; } var study = Bare(OutsideBuild.HallLook()); study.exposure = 1.15f; study.temp = -6; study.vignette = .36f; study.shadows = C(.94f, .98f, 1.08f);
            var lo = Grade.Put("Headland", Bare(OutsideBuild.Look()), lv.transform, true, 0, 1); var lw = Grade.Put("Hall of gold", Bare(OutsideBuild.HallLook()), lv.transform, true, 0, 2); var ls = Grade.Put("Study", study, lv.transform, true, 0, 3); var end = OutsideBuild.B + OutsideBuild.End + .4f;
            lv.zones = new[]
            {
                new Level.Zone { name = "Hillside", root = land, look = lo, from = Outside.From, to = Outside.Door, blend = 5, seeFrom = -9999, seeTo = Outside.Door + 4, sky = Garden.Sky * 1.4f, mid = Garden.Mid * 1.4f, ground = Garden.Low * 1.4f, reflection = .9f, heroA = C(2.6f, 1.75f, 1.0f), heroB = C(.30f, .36f, .44f), heroF = C(.46f, .43f, .40f) },
                new Level.Zone { name = "Golden hall", root = hall, look = lw, from = Outside.Door, to = end, blend = 4, seeFrom = Outside.Door - 32, seeTo = Outside.To, sky = C(.62f, .50f, .34f), mid = C(.50f, .38f, .24f), ground = C(.36f, .26f, .15f), reflection = .8f, skyBoost = 1.4f, heroA = C(1.9f, 1.25f, .55f), heroB = C(.70f, .85f, 1.2f), heroF = C(.44f, .37f, .28f) },
                new Level.Zone { name = "Study", root = root.Find("Study room"), look = ls, from = end, to = Outside.To, blend = .8f, seeFrom = Outside.Door, seeTo = Outside.To, sky = C(.10f, .12f, .19f), mid = C(.095f, .085f, .095f), ground = C(.080f, .060f, .045f), reflection = .35f, skyBoost = 1, heroA = C(1.6f, .85f, .36f), heroB = C(.40f, .62f, 1.1f), heroF = C(.16f, .13f, .12f) },
            };
            lv.sun = OutsideBuild.Sun(); { const uint Sunlit = 1u << 1; var d = lv.sun.GetComponent<UniversalAdditionalLightData>(); d.customShadowLayers = true; d.shadowRenderingLayers = Sunlit; foreach (var r in root.GetComponentsInChildren<Renderer>(true).Concat(st.GetComponentsInChildren<Renderer>(true)).Concat(pr.GetComponentsInChildren<Renderer>(true))) { if (r.name.StartsWith("Ground") || r.name.StartsWith("Sea") || r is ParticleSystemRenderer) continue; r.renderingLayerMask |= Sunlit; if (r.transform.IsChildOf(hall) && r.shadowCastingMode == ShadowCastingMode.On) r.shadowCastingMode = ShadowCastingMode.TwoSided; } }
            {   // wind, surf, echo, music and footsteps
                var am = lv.gameObject.AddComponent<Ambience>(); am.surf = root.TransformPoint(22, OutsideBuild.Sea, 40); am.works = new Work[] { o.bridge, o.arch, o.pieces }; am.indoors = 2000; am.cavern = 5000; st.AddComponent<Footfalls>(); pr.AddComponent<Footfalls>().volume = .7f;
            }
            lv.gameObject.AddComponent<SunSoft>(); Chapter.Probe(lv, land.Find("Slope reflections"), "HeadlandReflections"); Chapter.Probe(lv, hall.Find("Golden reflections"), "HallOfGoldReflections"); Chapter.Probe(lv, root.Find("Study room/Study reflections"), "StudyReflections"); o.drake.gameObject.SetActive(false); o.frontBroken.SetActive(false); o.guardian.gameObject.SetActive(false); foreach (var f in o.flying) f.gameObject.SetActive(false);
            lv.Preview(st.transform.position.z); Debug.Log(Simpler.Make(1500, "tree_", "april_petals")); EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Scene); Chapter.First(Scene); return "chapter one saved, renderers " + Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include).Length + ", lamps " + Object.FindObjectsByType<Light>(FindObjectsInactive.Include).Length;
        }
        [MenuItem("Academy/Build/Chapter One")] static void Menu() => Debug.Log(Build());
    }
}
