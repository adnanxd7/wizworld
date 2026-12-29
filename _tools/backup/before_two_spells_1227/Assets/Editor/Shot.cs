using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    /// <summary>Takes pictures of the open scene from any point, so the look can be checked without playing.</summary>
    public static class Shot
    {
        static Camera cam;
        public static string Look(string file, float px, float py, float pz, float tx, float ty, float tz, float fov = 50, int w = 1280, int h = 720, int frames = 6)
        {
            if (!cam)
            {
                var g = GameObject.Find("__shotcam"); if (!g) { g = new GameObject("__shotcam") { hideFlags = HideFlags.DontSave }; g.AddComponent<Camera>(); }
                cam = g.GetComponent<Camera>(); cam.enabled = false; var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.TemporalAntiAliasing; d.renderShadows = true; cam.allowHDR = true;
            }
            cam.transform.position = new Vector3(px, py, pz); cam.transform.LookAt(new Vector3(tx, ty, tz)); cam.fieldOfView = fov; cam.nearClipPlane = .05f; cam.farClipPlane = 12000;
            return Render(cam, file, w, h, frames);
        }
        public static string Render(Camera c, string file, int w, int h, int frames)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var old = c.targetTexture; c.targetTexture = rt;
            for (var i = 0; i < frames; i++) { Shader.SetGlobalFloat("_AFrame", i); c.Render(); }
            var a = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = a;
            c.targetTexture = old; File.WriteAllBytes(file, file.EndsWith("jpg") ? t.EncodeToJPG(92) : t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); return file;
        }

        /// <summary>Turns a costly part on or off while measuring: fog, ssao, shadows, taa, post.</summary>
        public static string Turn(string what, int on)
        {
            var b = on > 0; var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Academy/Settings/Academy_Renderer.asset");
            switch (what) { case "fog": foreach (var f in rd.rendererFeatures) if (f.name.Contains("Fog")) f.SetActive(b); break; case "ssao": foreach (var f in rd.rendererFeatures) if (f.name.Contains("Occlusion")) f.SetActive(b); break; case "shadows": foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) l.shadows = b ? LightShadows.Soft : LightShadows.None; break; case "taa": cam.GetUniversalAdditionalCameraData().antialiasing = b ? AntialiasingMode.TemporalAntiAliasing : AntialiasingMode.None; break; case "post": cam.GetUniversalAdditionalCameraData().renderPostProcessing = b; break; case "lights": foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) l.enabled = b; break; }
            return what + " " + b + " [" + string.Join(",", rd.rendererFeatures.ConvertAll(f => f.name)) + "]";
        }
        /// <summary>How long one frame takes from a viewpoint, waiting for the graphics card each time.</summary>
        /// <summary>Which things put the most triangles into the sun's shadows near one place, and into the picture.</summary>
        public static string Casters(float x, float y, float z, float reach = 60)
        {
            var d = new Dictionary<string, (long cast, long all, int n)>(); var at = new Vector3(x, y, z);
            foreach (var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (!r.enabled || Mathf.Sqrt(r.bounds.SqrDistance(at)) > reach) continue; var lod = r.GetComponentInParent<LODGroup>(); if (lod && r.name == "far") continue; var m = r is SkinnedMeshRenderer sk ? sk.sharedMesh : r.GetComponent<MeshFilter>() ? r.GetComponent<MeshFilter>().sharedMesh : null; if (!m) continue; long t = 0; for (var i = 0; i < m.subMeshCount; i++) t += m.GetIndexCount(i) / 3;
                var root = r.transform; while (root.parent && root.parent.parent) root = root.parent; var key = root.root.name + "/" + (lod ? lod.name : r.name).Split('(')[0].Split('@')[0].TrimEnd(' ', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '_', '-'); d.TryGetValue(key, out var v); var c = r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.Off ? 0 : r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.TwoSided ? t : t; d[key] = (v.cast + c, v.all + t, v.n + 1);
            }
            var l = d.OrderByDescending(k => k.Value.cast).Take(26).Select(k => $"{k.Value.cast / 1000}k cast, {k.Value.all / 1000}k drawn, x{k.Value.n}  {k.Key}"); return "total cast " + d.Values.Sum(v => v.cast) / 1000 + "k, drawn " + d.Values.Sum(v => v.all) / 1000 + "k\n" + string.Join("\n", l);
        }
        public static string Cost(float px, float py, float pz, float tx, float ty, float tz, int w = 960, int h = 540, int n = 8)
        {
            Look(Path.GetTempPath() + "/cost.jpg", px, py, pz, tx, ty, tz, 60, 64, 36, 1); var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; var t = new Texture2D(1, 1, TextureFormat.RGB24, false); var o = ""; var a = RenderTexture.active;
            for (var i = 0; i < n; i++) { var sw = System.Diagnostics.Stopwatch.StartNew(); cam.Render(); RenderTexture.active = rt; t.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = a; o += sw.ElapsedMilliseconds + " "; }
            cam.targetTexture = null; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(t); return "ms per frame: " + o;
        }
        /// <summary>Plain bright light without fog, to judge shapes. Call again with 0 to go back.</summary>
        public static string Work(int on)
        {
            var g = GameObject.Find("__work"); if (g) UnityEngine.Object.DestroyImmediate(g); foreach (var v in UnityEngine.Object.FindObjectsByType<Volume>(FindObjectsInactive.Include)) v.enabled = on == 0; foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) l.enabled = on == 0; if (on == 0) return "back";
            g = new GameObject("__work") { hideFlags = HideFlags.DontSave }; var a = new GameObject("a") { hideFlags = HideFlags.DontSave }.AddComponent<Light>(); a.transform.SetParent(g.transform); a.type = LightType.Directional; a.intensity = 1.1f; a.transform.rotation = Quaternion.Euler(35, 30, 0); a.shadows = LightShadows.None; var b = new GameObject("b") { hideFlags = HideFlags.DontSave }.AddComponent<Light>(); b.transform.SetParent(g.transform); b.type = LightType.Directional; b.intensity = .5f; b.color = new Color(.7f, .8f, 1); b.transform.rotation = Quaternion.Euler(-20, 200, 0); b.shadows = LightShadows.None;
            return "work light";
        }
        /// <summary>A small stage for judging skin, cloth and stone under soft daylight.</summary>
        public static string Studio()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Setup.CharacterMats();
            var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 2.4f; sun.color = new Color(1, .93f, .82f); sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(38, 145, 0); sun.gameObject.AddComponent<UniversalAdditionalLightData>();
            var rim = new GameObject("Rim").AddComponent<Light>(); rim.type = LightType.Spot; rim.intensity = 30; rim.range = 12; rim.spotAngle = 70; rim.color = new Color(.6f, .8f, 1); rim.transform.position = new Vector3(2, 3, -3); rim.transform.LookAt(new Vector3(0, 1.2f, 0)); rim.gameObject.AddComponent<UniversalAdditionalLightData>();
            RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(.42f, .5f, .6f); RenderSettings.ambientEquatorColor = new Color(.32f, .34f, .36f); RenderSettings.ambientGroundColor = new Color(.16f, .15f, .13f);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.transform.localScale = Vector3.one * 3;
            Put("Student", new Vector3(-.55f, 0, 0), 180); Put("Professor", new Vector3(.55f, 0, 0), 180);
            var v = new GameObject("Volume").AddComponent<Volume>(); v.isGlobal = true; var pr = ScriptableObject.CreateInstance<VolumeProfile>(); v.sharedProfile = pr;
            var tm = pr.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.ACES); var bl = pr.Add<Bloom>(true); bl.intensity.Override(.25f); bl.threshold.Override(1f);
            return "studio ready";
        }
        /// <summary>Several views in one picture: each view is "px,py,pz,tx,ty,tz,fov".</summary>
        public static string Sheet(string file, int w, int h, int cols, int frames, string views)
        {
            var vs = views.Split(';'); var rows = (vs.Length + cols - 1) / cols; var big = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false);
            for (var i = 0; i < vs.Length; i++)
            {
                var f = Array.ConvertAll(vs[i].Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); var tmp = file + ".tmp.png"; Look(tmp, f[0], f[1], f[2], f[3], f[4], f[5], f.Length > 6 ? f[6] : 50, w, h, frames);
                var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(tmp)); File.Delete(tmp); big.SetPixels(i % cols * w, (rows - 1 - i / cols) * h, w, h, t.GetPixels()); UnityEngine.Object.DestroyImmediate(t);
            }
            big.Apply(); File.WriteAllBytes(file, big.EncodeToJPG(92)); UnityEngine.Object.DestroyImmediate(big); return file;
        }
        /// <summary>A row of frames from one clip, to judge movement.</summary>
        public static string Strip(string file, string who, string clips, int n, float yaw, float dist = 3.2f, float ty = .95f, int w = 260, int h = 420, float fov = 40)
        {
            var g = GameObject.Find(who); foreach (var k in g.GetComponentsInChildren<SkinnedMeshRenderer>()) k.forceMatrixRecalculationPerRender = true; var cl = clips.Split(','); var big = new Texture2D(w * n, h * cl.Length, TextureFormat.RGB24, false); var log = "";
            for (var r = 0; r < cl.Length; r++) for (var i = 0; i < n; i++)
            {
                log = Pose(who, cl[r], (i + .5f) / n) + "  "; Look(file, 0, 1, 0, 0, 1, 1, fov, 8, 8, 1); cam.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                var a = yaw * Mathf.Deg2Rad; var c = g.transform.position + Vector3.up * ty; cam.transform.position = c + new Vector3(Mathf.Sin(a), .12f, Mathf.Cos(a)) * dist; cam.transform.LookAt(c); Render(cam, file + ".t.png", w, h, 1);
                var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(file + ".t.png")); big.SetPixels(i * w, (cl.Length - 1 - r) * h, w, h, t.GetPixels()); UnityEngine.Object.DestroyImmediate(t);
            }
            cam.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.TemporalAntiAliasing; File.Delete(file + ".t.png"); big.Apply(); File.WriteAllBytes(file, big.EncodeToJPG(90)); UnityEngine.Object.DestroyImmediate(big); return file + " " + log;
        }
        /// <summary>Finds places where you could see out of the level: looks all round from each point "x,y,z;..." against a loud colour. Gives the worst ones and a sheet of them.</summary>
        public static string Holes(string file, string points, int top = 12)
        {
            Look(Path.GetTempPath() + "/hole.jpg", 0, 1, 0, 0, 1, 1, 60, 16, 16, 1); var d = cam.GetUniversalAdditionalCameraData(); var flags = cam.clearFlags; var bg = cam.backgroundColor; d.renderPostProcessing = false; d.antialiasing = AntialiasingMode.None; d.SetRenderer(1); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(1, 0, 1, 1); cam.fieldOfView = 92; const int N = 320; var rt = new RenderTexture(N, N, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; var t = new Texture2D(N, N, TextureFormat.RGB24, false); var act = RenderTexture.active; var found = new System.Collections.Generic.List<(int n, string say, Color[] pic)>();
            foreach (var q in points.Split(';'))
            {
                var f = Array.ConvertAll(q.Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); cam.transform.position = new Vector3(f[0], f[1], f[2]);
                foreach (var (n, e) in new[] { ("north", new Vector3(0, 0, 0)), ("east", new Vector3(0, 90, 0)), ("south", new Vector3(0, 180, 0)), ("west", new Vector3(0, 270, 0)), ("up", new Vector3(-90, 0, 0)), ("down", new Vector3(90, 0, 0)) })
                {
                    cam.transform.eulerAngles = e; cam.Render(); RenderTexture.active = rt; t.ReadPixels(new Rect(0, 0, N, N), 0, 0); RenderTexture.active = act; var px = t.GetPixels(); var c = 0; Vector2 mid = Vector2.zero; for (var i = 0; i < px.Length; i++) if (px[i].r > .93f && px[i].g < .06f && px[i].b > .93f) { c++; mid += new Vector2(i % N, i / N); }
                    if (c == 0) continue; mid = (mid / c / N - Vector2.one * .5f) * 2 * Mathf.Tan(46 * Mathf.Deg2Rad); var dir = cam.transform.TransformDirection(new Vector3(mid.x, mid.y, 1)).normalized; found.Add((c, c + " px from " + q + " " + n + " towards " + dir.ToString("F2"), px));
                }
            }
            cam.targetTexture = null; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); cam.clearFlags = flags; cam.backgroundColor = bg; d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.TemporalAntiAliasing; d.SetRenderer(0); found.Sort((x, y) => y.n.CompareTo(x.n)); var k = Mathf.Min(top, found.Count); if (k == 0) return "no holes"; var big = new Texture2D(N * 4, N * ((k + 3) / 4), TextureFormat.RGB24, false); for (var i = 0; i < k; i++) big.SetPixels(i % 4 * N, ((k + 3) / 4 - 1 - i / 4) * N, N, N, found[i].pic); big.Apply(); File.WriteAllBytes(file, big.EncodeToJPG(90)); return found.Count + " views with holes\n" + string.Join("\n", found.GetRange(0, Mathf.Min(40, found.Count)).ConvertAll(x => x.say));
        }
        public static string Sun(float pitch, float yaw, float inten) { var l = GameObject.Find("Sun").GetComponent<Light>(); l.transform.rotation = Quaternion.Euler(pitch, yaw, 0); l.intensity = inten; return "ok"; }

        public static GameObject Put(string who, Vector3 p, float yaw)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Characters/" + who + ".fbx")); g.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0));
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                var ms = r.sharedMaterials; for (var i = 0; i < ms.Length; i++) { var n = ms[i] ? ms[i].name : ""; var m = Setup.Get("Char/" + n) ?? Setup.Get("Prop/" + n); if (m) ms[i] = m; else Debug.Log("no material for " + who + "/" + r.name + "/" + n); }
                r.sharedMaterials = ms;
            }
            return g;
        }
        public static AnimationClip Clip(string clip)
        {
            var done = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Academy/Characters/Clips/" + clip + ".anim"); if (done) return done;
            foreach (var p in new[] { "Assets/Academy/Characters/Anim/" + clip + ".fbx", "Assets/Academy/Characters/Anim/Q1.fbx", "Assets/Academy/Characters/Anim/Q2.fbx" }) { if (!File.Exists(p)) continue; foreach (var a in AssetDatabase.LoadAllAssetsAtPath(p)) if (a is AnimationClip k && k.name == clip) return k; }
            return null;
        }
        public static string Rig(string who)
        {
            var g = GameObject.Find(who); var o = ""; foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { o += r.name + " bones " + r.bones.Length + " mats " + string.Join(",", Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "null")) + "\n"; for (var i = 0; i < r.sharedMesh.blendShapeCount; i++) o += r.sharedMesh.GetBlendShapeName(i) + (i % 10 == 9 ? "\n" : ", "); }
            void W(Transform t, int d) { if (t.name.Contains("Finger") && !t.name.EndsWith("Finger1")) return; o += new string(' ', d) + t.name + " " + t.localPosition.ToString("F3") + " " + t.localEulerAngles.ToString("F0") + "\n"; foreach (Transform c in t) W(c, d + 1); }
            W(g.transform, 0); return o;
        }
        public static string Hands(string who, string clips)
        {
            var g = GameObject.Find(who); var a = g.GetComponent<Animator>(); var o = "";
            foreach (var c in clips.Split(',')) { o += c; foreach (var t in new[] { .1f, .5f, .9f }) { Pose(who, c, t); Vector3 L = g.transform.InverseTransformPoint(a.GetBoneTransform(HumanBodyBones.LeftHand).position), R = g.transform.InverseTransformPoint(a.GetBoneTransform(HumanBodyBones.RightHand).position), H = g.transform.InverseTransformPoint(a.GetBoneTransform(HumanBodyBones.Hips).position), E = a.GetBoneTransform(HumanBodyBones.Head).forward; o += "  t" + t + " L" + L.ToString("F2") + " R" + R.ToString("F2") + " hips" + H.ToString("F2"); } o += "\n"; }
            return o;
        }
        public static string Curves(string clip, string like)
        {
            var c = Clip(clip); if (!c) return "no clip " + clip; var o = clip + " human=" + c.isHumanMotion + " len=" + c.length + "\n";
            foreach (var b in AnimationUtility.GetCurveBindings(c)) if (b.propertyName.Contains(like)) { var k = AnimationUtility.GetEditorCurve(c, b); float lo = 9, hi = -9; for (var i = 0; i <= 20; i++) { var v = k.Evaluate(i / 20f * c.length); lo = Mathf.Min(lo, v); hi = Mathf.Max(hi, v); } o += b.path + "/" + b.propertyName + " " + lo.ToString("F2") + ".." + hi.ToString("F2") + "\n"; }
            return o;
        }
        public static string Pose(string who, string clip, float t)
        {
            var g = GameObject.Find(who); var c = Clip(clip);
            if (!c) return "no clip"; var pos = g.transform.position; var rot = g.transform.rotation; c.SampleAnimation(g, t * c.length); g.transform.SetPositionAndRotation(pos, rot); return clip + " " + c.length;
        }
    }
}
