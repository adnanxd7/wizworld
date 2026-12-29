using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    /// <summary>A plain test yard for trying movement and spells.</summary>
    public static class Gym
    {
        public static string Build()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 2; sun.color = new Color(1, .93f, .82f); sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(38, 145, 0); sun.gameObject.AddComponent<UniversalAdditionalLightData>();
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(.42f, .5f, .6f); RenderSettings.ambientEquatorColor = new Color(.32f, .34f, .36f); RenderSettings.ambientGroundColor = new Color(.16f, .15f, .13f);
            var floor = Setup.Mat("Stone/TestFloor", "Academy/Stone", Setup.J(new object[] { "_A", Setup.Tex("Assets/Academy/Art/Tex/monastery_stone_floor_c.jpg"), "_AN", Setup.Tex("Assets/Academy/Art/Tex/monastery_stone_floor_nor.jpg"), "_AM", Setup.Tex("Assets/Academy/Art/Tex/monastery_stone_floor_arm.jpg"), "_AScale", .4f, "_MossOn", 0, "_MOSS", false, "_WorldGrain", 1, "ACADEMY_REST_WS", true, "_Var", 0f }));
            void Box(Vector3 p, Vector3 s, float pitch = 0) { var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.transform.SetPositionAndRotation(p, Quaternion.Euler(pitch, 0, 0)); b.transform.localScale = s; b.GetComponent<Renderer>().sharedMaterial = floor; }
            Box(new Vector3(0, -.5f, 0), new Vector3(60, 1, 60)); Box(new Vector3(-5, .4f, 8), new Vector3(3, 1, 7), -14); for (var i = 0; i < 9; i++) Box(new Vector3(4, .09f + i * .18f, 6 + i * .32f), new Vector3(3, .18f, .32f + (8 - i) * .32f * 0 + .02f)); Box(new Vector3(4, .8f, 11), new Vector3(3, 1.62f, 4)); Box(new Vector3(0, 1.5f, 16), new Vector3(8, 3, .5f)); Box(new Vector3(9, .15f, 2), new Vector3(2, .3f, 2));
            var st = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/Student.prefab")); var pr = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Prefabs/Professor.prefab")); pr.transform.SetPositionAndRotation(new Vector3(1.6f, 0, 2.6f), Quaternion.Euler(0, 200, 0));
            Grade.Put("Gym", new Grade.G { density = .004f, analytic = .0008f, farColor = new Color(.5f, .6f, .72f) }); var cam = Camera(); var rig = cam.GetComponent<CamRig>(); rig.target = st.transform; var tg = new GameObject("Target"); tg.transform.position = new Vector3(0, 1.6f, 15.6f); var t = tg.AddComponent<SpellTarget>(); t.label = "Test wall"; t.reach = 30; new GameObject("GymLogic").AddComponent<GymLogic>();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Academy/Scenes/Gym.unity"); return "gym ready";
        }
        public static GameObject Camera()
        {
            var g = new GameObject("PlayerCamera"); g.tag = "MainCamera"; var c = new GameObject("Lens").AddComponent<Camera>(); c.transform.SetParent(g.transform, false); c.tag = "MainCamera"; g.tag = "Untagged"; c.nearClipPlane = .08f; c.farClipPlane = 9000; c.gameObject.AddComponent<AudioListener>(); var d = c.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.TemporalAntiAliasing; d.antialiasingQuality = AntialiasingQuality.High; var rig = g.AddComponent<CamRig>(); rig.cam = c; rig.solid = ~(1 << People.Body | 1 << 2 | 1 << 9 | 1 << 4); return g;
        }
    }
}
