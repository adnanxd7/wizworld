using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>The buried passage: a vaulted corridor, the pillared hall with the locked rooms, and the stairs up to the cliffs.</summary>
    public static class PassageBuild
    {
        static Color C(float r, float g, float b) => new Color(r, g, b);
        public static Grade.G Look() => new Grade.G { exposure = 1.60f, contrast = 13, saturation = 4, temp = -8, bloom = .48f, bloomAt = 1f, vignette = .30f, density = .030f, height = true, baseH = -1, maxH = 16, albedo = C(.86f, .82f, .74f), aniso = .6f, far = 60, analytic = .003f, farColor = C(.09f, .085f, .075f), analyticHeight = false, maxDist = 70, shadows = C(.86f, .98f, 1.18f), highs = C(1.05f, 1f, .94f) };
        public static string Preview()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Setup.StoneMats(); RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = C(.16f, .16f, .17f); RenderSettings.ambientEquatorColor = C(.13f, .125f, .12f); RenderSettings.ambientGroundColor = C(.09f, .08f, .07f); RenderSettings.reflectionIntensity = .3f; Grade.Put("Passage", Look()); Shell(null); return "passage preview";
        }
        public const float HZ = 45.65f, HB = 4.5f, HE = HZ + 18;
        public static Transform Shell(Transform parent)
        {
            var root = Kit.Group("Passage", parent); foreach (var s in new[] { "corridor", "hall", "side", "stairs", "extra" }) Kit.All("pass_" + s, root); Physics.SyncTransforms(); Prints.Put("Fresh footprints", root, new[] { new Vector3(6.4f, 0, 47.6f), new Vector3(3.4f, 0, 47.9f), new Vector3(.6f, 0, 48.9f), new Vector3(-1.4f, 0, 50.9f), new Vector3(-2.5f, 0, 54.2f), new Vector3(-2.7f, 0, 57.2f), new Vector3(-1.9f, 0, 59.8f), new Vector3(-.2f, 0, 62.6f), new Vector3(.4f, 0, 66.4f) }); Lights(root); return root;
        }
        static void Lights(Transform root)
        {
            var g = Kit.Group("Light", root); Kit.Spot("Hall daylight", g, new Vector3(-2.4f, 26, HZ + 6.5f), new Vector3(.2f, 0, HZ + 9.6f), C(.80f, .90f, 1f), 4200, 40, 17, .6f, true, 9f); Kit.Lamp("Hall bounce", g, new Vector3(0, 2.2f, HZ + 9), C(1f, .88f, .70f), 16, 16, false, .2f); Kit.Lamp("Hall top", g, new Vector3(-.5f, 9.5f, HZ + 9), C(.8f, .85f, .95f), 14, 14, false, .3f);
            Kit.Spot("Stair daylight", g, new Vector3(.4f, 9.2f, HE + 24.4f), new Vector3(0, 1.0f, HE + 6.4f), C(.95f, .95f, 1f), 700, 40, 25, .4f, true, 3f);      // straight through the doorway, not onto the stones above it
        }
    }
}
