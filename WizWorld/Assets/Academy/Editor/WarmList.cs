using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Makes the list of graphics programs that the game prepares behind the black screen at the start, so that nothing has to wait for them later. Does not play the game: it draws every material of the level once in every part of it.</summary>
    public static class WarmList
    {
        const string Out = "Assets/Academy/Resources/Warm.shadervariants";
        public static string Make()
        {
            if (EditorApplication.isPlaying) return "playing"; var lv = Object.FindFirstObjectByType<Level>(FindObjectsInactive.Include); if (!lv) return "no level"; if (EditorSceneManager.GetActiveScene().isDirty) return "the level has unsaved changes";
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static; var clear = typeof(ShaderUtil).GetMethod("ClearCurrentShaderVariantCollection", F); if (clear == null) return "no method"; var wait = ShaderUtil.allowAsyncCompilation;
            // Unity only notes programs when they are loaded, so everything is unloaded first
            var path = EditorSceneManager.GetActiveScene().path; EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorUtility.UnloadUnusedAssetsImmediate(true); clear.Invoke(null, null); EditorSceneManager.OpenScene(path); lv = Object.FindFirstObjectByType<Level>(FindObjectsInactive.Include);
            var mats = new Dictionary<Material, bool>(); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) foreach (var m in r.sharedMaterials) if (m && m.shader) { mats.TryGetValue(m, out var c); mats[m] = c || r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off; }
            var fx = Fx.Get; if (fx) { foreach (var m in new[] { fx.ribbon, fx.glow, fx.spark, fx.dust, fx.smoke, fx.ring, fx.shield, fx.rune, fx.mote }) if (m && !mats.ContainsKey(m)) mats[m] = false; foreach (var p in new[] { fx.burst, fx.fizzle, fx.dustPuff, fx.sparksUp, fx.debris, fx.embers }) if (p) foreach (var r in p.GetComponentsInChildren<Renderer>(true)) foreach (var m in r.sharedMaterials) if (m && !mats.ContainsKey(m)) mats[m] = false; }
            var shaders = new HashSet<Shader>(mats.Keys.Select(m => m.shader)); var box = new GameObject("__warm") { hideFlags = HideFlags.DontSave }; var quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx"); var i = 0;
            try
            {
                ShaderUtil.allowAsyncCompilation = false;
                foreach (var k in mats) { var q = new GameObject("q") { hideFlags = HideFlags.DontSave }; q.transform.SetParent(box.transform, false); q.transform.localPosition = new Vector3(-1.2f + .1f * (i % 25), -.8f + .1f * (i / 25), 3); q.transform.localScale = Vector3.one * .08f; q.AddComponent<MeshFilter>().sharedMesh = quad; var r = q.AddComponent<MeshRenderer>(); r.sharedMaterial = k.Key; r.shadowCastingMode = k.Value ? UnityEngine.Rendering.ShadowCastingMode.TwoSided : UnityEngine.Rendering.ShadowCastingMode.Off; i++; }
                var looks = lv.zones.Where(z => z.look).Select(z => z.look).ToArray(); var root = lv.flight ? lv.flight.gameObject : null; var rootOn = root && root.activeSelf; var on = looks.Select(v => (v.enabled, v.weight, v.gameObject.activeSelf)).ToArray(); var sunOn = lv.sun && lv.sun.enabled;
                foreach (var z in lv.zones)
                {
                    var fly = z.name == "Flight"; if (root) root.SetActive(fly || rootOn); foreach (var v in looks) { v.enabled = v == z.look; v.weight = v == z.look ? 1 : 0; } var at = fly && root ? root.transform.position : Middle(z);
                    foreach (var turn in new[] { 0, 180 }) { if (lv.sun) lv.sun.enabled = fly || turn == 0; box.transform.SetPositionAndRotation(at, Quaternion.Euler(0, turn, 0)); var to = at + Quaternion.Euler(0, turn, 0) * Vector3.forward * 10; Shot.Look("C:/Users/addu3/Desktop/wizworld/_tools/out/warm_" + z.name + turn + ".png", at.x, at.y, at.z, to.x, to.y, to.z, 60, 960, 540, 2); }
                }
                for (var j = 0; j < looks.Length; j++) { looks[j].enabled = on[j].enabled; looks[j].weight = on[j].weight; } if (root) root.SetActive(rootOn); if (lv.sun) lv.sun.enabled = sunOn;
            }
            finally { ShaderUtil.allowAsyncCompilation = wait; Object.DestroyImmediate(box); }
            EditorSceneManager.OpenScene(path); return "drawn " + mats.Count + " materials; now call Keep";
        }
        static Vector3 Middle(Level.Zone z) { var b = new Bounds(); foreach (var r in z.root.GetComponentsInChildren<Renderer>()) if (r.bounds.center.z > z.from && r.bounds.center.z < z.to) { if (b.size == Vector3.zero) b = r.bounds; else b.Encapsulate(r.bounds); } return new Vector3(b.center.x, b.center.y, (z.from + z.to) / 2); }
        /// <summary>Would these shaders compile for a browser? Half a minute instead of a whole build.</summary>
        public static string Web(string names = "AirLight,Stained,Polish,Sea,Stone,Scan,Print,Fire,Shield")
        {
            var o = ""; foreach (var n in names.Split(',')) { var s = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Academy/Shaders/" + n + ".shader"); if (!s) { o += n + " missing\n"; continue; } var sub = ShaderUtil.GetShaderData(s).GetSubshader(0); for (var i = 0; i < sub.PassCount; i++) { var p = sub.GetPass(i); foreach (var t in new[] { UnityEditor.Rendering.ShaderType.Vertex, UnityEditor.Rendering.ShaderType.Fragment }) foreach (var k in new[] { new string[0], new[] { "_CLUSTER_LIGHT_LOOP", "_MAIN_LIGHT_SHADOWS_CASCADE", "_ADDITIONAL_LIGHTS", "_ADDITIONAL_LIGHT_SHADOWS", "_SHADOWS_SOFT", "_SCREEN_SPACE_OCCLUSION" } }) { var r = p.CompileVariant(t, k, UnityEditor.Rendering.ShaderCompilerPlatform.WebGPU, BuildTarget.WebGL); if (!r.Success || r.Messages.Any(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)) o += $"{n}/{p.Name} {t} {k.Length}: FAILED {string.Join(" | ", r.Messages.Select(m => m.message + " line " + m.line))}\n"; } } o += n + " done, " + sub.PassCount + " passes\n"; } return o;
        }
        /// <summary>The second step: Unity counts what was drawn only a moment later.</summary>
        public static string Keep()
        {
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static; var o = ""; var shaders = new HashSet<Shader>(Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).SelectMany(r => r.sharedMaterials).Where(m => m && m.shader).Select(m => m.shader)); var fx = Fx.Get; if (fx) foreach (var m in new[] { fx.ribbon, fx.glow, fx.spark, fx.dust, fx.smoke, fx.ring, fx.shield, fx.rune, fx.mote }.Concat(new[] { fx.burst, fx.fizzle, fx.dustPuff, fx.sparksUp, fx.debris, fx.embers }.Where(p => p).SelectMany(p => p.GetComponentsInChildren<Renderer>(true)).SelectMany(r => r.sharedMaterials))) if (m && m.shader) shaders.Add(m.shader);
            AssetDatabase.DeleteAsset(Out); typeof(ShaderUtil).GetMethod("SaveCurrentShaderVariantCollection", F).Invoke(null, new object[] { Out }); AssetDatabase.ImportAsset(Out);
            var list = AssetDatabase.LoadAssetAtPath<ShaderVariantCollection>(Out); var so = new SerializedObject(list); var all = so.FindProperty("m_Shaders"); o += list.shaderCount + " shaders, " + list.variantCount + " programs seen; ";
            for (var j = all.arraySize - 1; j >= 0; j--) { var s = all.GetArrayElementAtIndex(j).FindPropertyRelative("first").objectReferenceValue as Shader; if (!s || !shaders.Contains(s)) all.DeleteArrayElementAtIndex(j); } so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(list); AssetDatabase.SaveAssets();
            o += "kept " + list.shaderCount + " shaders, " + list.variantCount + " programs\n"; for (var j = 0; j < all.arraySize; j++) o += all.GetArrayElementAtIndex(j).FindPropertyRelative("first").objectReferenceValue.name + " " + all.GetArrayElementAtIndex(j).FindPropertyRelative("second.variants").arraySize + "\n";
            return o;
        }
        public static string Count()
        {
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static; var o = string.Join(", ", typeof(ShaderUtil).GetMethods(F).Where(m => m.Name.Contains("Collection") || m.Name.Contains("Track")).Select(m => m.Name + "(" + m.GetParameters().Length + ")").Distinct()) + "\n";
            foreach (var n in new[] { "GetCurrentShaderVariantCollectionShaderCount", "GetCurrentShaderVariantCollectionVariantCount" }) { var m = typeof(ShaderUtil).GetMethod(n, F); if (m != null) o += n + " " + m.Invoke(null, null) + "\n"; }
            return o + typeof(EditorSettings).GetProperties(F | BindingFlags.Instance).Where(q => q.Name.ToLower().Contains("shader")).Select(q => q.Name).DefaultIfEmpty("-").Aggregate((x, y) => x + " " + y);
        }
        /// <summary>A picture of the open level as a strong (0) or a weak computer (1) gets it, without playing. Everything is put back afterwards.</summary>
        public static string Weak(string file, int weak, float x, float y, float z, float tx, float ty, float tz)
        {
            if (z > 80) { Physics.SyncTransforms(); if (Physics.Raycast(new Vector3(x, 60, z), Vector3.down, out var h, 200)) { y += h.point.y; ty += h.point.y; } }      // in the garden the heights are above the ground
            var rp = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset; var old = (rp.shadowDistance, rp.shadowCascadeCount, rp.mainLightShadowmapResolution, rp.additionalLightsShadowmapResolution, rp.renderScale, rp.upscalingFilter);
            try { rp.upscalingFilter = UnityEngine.Rendering.Universal.UpscalingFilterSelection.STP; rp.renderScale = weak > 0 ? .62f : .82f; if (weak > 0) { rp.shadowDistance = 32; rp.shadowCascadeCount = 2; rp.mainLightShadowmapResolution = 2048; rp.additionalLightsShadowmapResolution = 2048; } return Shot.Look(file, x, y, z, tx, ty, tz, 55, 1920, 1080, 16); }
            finally { (rp.shadowDistance, rp.shadowCascadeCount, rp.mainLightShadowmapResolution, rp.additionalLightsShadowmapResolution, rp.renderScale, rp.upscalingFilter) = old; }
        }
        /// <summary>How long one picture of the garden and the cave takes at 1920 x 1080: as a built-in chip got it before (sharpest) and gets it now. The graphics chip is made to finish before the clock is read.</summary>
        public static string Load()
        {
            var rp = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset; var old = (rp.shadowDistance, rp.shadowCascadeCount, rp.mainLightShadowmapResolution, rp.additionalLightsShadowmapResolution, rp.renderScale, rp.upscalingFilter); var o = ""; Shot.Look("C:/Users/addu3/Desktop/wizworld/_tools/out/wk_warm.png", 0, 2, 0, 0, 2, 10, 55, 1920, 1080, 4);
            var cam = GameObject.Find("__shotcam").GetComponent<Camera>(); var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var one = new Texture2D(1, 1, TextureFormat.RGB24, false); void Finish() { var a = RenderTexture.active; RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = a; }
            try
            {
                cam.targetTexture = rt; foreach (var place in new[] { ("cave", new Vector3(-1, 1.8f, -9), new Vector3(0, 2.2f, 15)), ("garden", new Vector3(-2, 2.2f, 92), new Vector3(1, 1.6f, 125)) })
                {
                    var (name, at, to) = place; if (at.z > 80 && Physics.Raycast(new Vector3(at.x, 60, at.z), Vector3.down, out var h, 200)) { at.y += h.point.y; to.y += h.point.y; } cam.transform.position = at; cam.transform.LookAt(to); var ms = new double[2];
                    for (var round = 0; round < 3; round++) for (var weak = 0; weak < 2; weak++)
                        {
                            rp.upscalingFilter = UnityEngine.Rendering.Universal.UpscalingFilterSelection.STP; rp.renderScale = weak > 0 ? .62f : 1; rp.shadowDistance = weak > 0 ? 32 : old.shadowDistance; rp.shadowCascadeCount = weak > 0 ? 2 : old.shadowCascadeCount; rp.mainLightShadowmapResolution = weak > 0 ? 2048 : old.mainLightShadowmapResolution; rp.additionalLightsShadowmapResolution = weak > 0 ? 2048 : old.additionalLightsShadowmapResolution;
                            for (var i = 0; i < 6; i++) cam.Render(); Finish(); var t = System.Diagnostics.Stopwatch.StartNew(); for (var i = 0; i < 40; i++) cam.Render(); Finish(); var v = t.Elapsed.TotalMilliseconds / 40; if (round == 0 || v < ms[weak]) ms[weak] = v; o += $"{name} {(weak > 0 ? "now" : "before")} {v:F1} ms\n";
                        }
                    o += $"{name}: best {ms[0]:F1} -> {ms[1]:F1} ms, {100 * (1 - ms[1] / ms[0]):F0}% less\n";
                }
            }
            finally { (rp.shadowDistance, rp.shadowCascadeCount, rp.mainLightShadowmapResolution, rp.additionalLightsShadowmapResolution, rp.renderScale, rp.upscalingFilter) = old; cam.targetTexture = null; rt.Release(); }
            return SystemInfo.graphicsDeviceName + "\n" + o;
        }
        /// <summary>Checks that chips are judged correctly by their names.</summary>
        public static string Judge()
        {
            var t = new (string n, int m, int want)[] { ("AMD Radeon 740M Graphics", 7814, 0), ("AMD Radeon(TM) Graphics", 8100, 0), ("AMD Radeon(TM) RX Vega 10 Graphics", 9000, 0), ("Intel(R) UHD Graphics 620", 8115, 0), ("Intel(R) Iris(R) Xe Graphics", 8000, 0), ("Intel(R) Arc(TM) Graphics", 9000, 0), ("Intel(R) Arc(TM) 140V GPU (16GB)", 16000, 0), ("Intel(R) Arc(TM) A370M Graphics", 4000, 1), ("Intel(R) Arc(TM) B580 Graphics", 12000, 3), ("NVIDIA GeForce RTX 3050 Laptop GPU", 3964, 1), ("NVIDIA GeForce GTX 1650", 3900, 1), ("NVIDIA GeForce RTX 4060 Laptop GPU", 7900, 3), ("NVIDIA GeForce MX130", 1800, 0), ("AMD Radeon RX 6600", 8100, 3), ("AMD Radeon RX 6500M", 4000, 1), ("Apple M4", 10922, 1), ("Apple M5", 10922, 1), ("Apple M4 Pro", 18000, 2), ("Apple M4 Max", 27000, 3), ("Microsoft Basic Render Driver", 0, 0) };
            var bad = t.Where(x => Level.Strength(x.n, x.m) != x.want).Select(x => x.n + " gives " + Level.Strength(x.n, x.m) + ", should be " + x.want).ToArray(); return t.Length - bad.Length + " of " + t.Length + " right\n" + string.Join("\n", bad);
        }
    }
}
