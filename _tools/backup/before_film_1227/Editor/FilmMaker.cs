using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    /// <summary>Renders the opening as a film, picture by picture and as slowly as it needs. Every picture is the mean of several moments while the shutter is open (half the time), each seen from a slightly different place inside the pixel: true motion blur and clean edges. The sound is rendered in step with it. While it runs, _tools/film.py turns the pictures into the film and adds the words.</summary>
    public static class FilmMaker
    {
        const int Rate = 30; static RenderTexture src, sum, done; static Texture2D cpu; static Material mix; static int moments, now, shot, last, late; static string dir; static FileStream sound; static StreamWriter words; static Camera cam; static Hints h; static bool began, async0; static float limit, brief, wait; static byte[] pcm = new byte[0]; static DepthOfField focus; static GameObject look; static double t0;
        /// <summary>folder: where the pictures wait for film.py. parts: moments in one picture (8 for the film, 1 for a look). from: a second of the flight, or 0 for the beginning. talk 1: begin with the talk in the carriage. length: stop after so many seconds. fire 1: the film's own fire.</summary>
        public static string Shoot(string folder, int width = 1920, int height = 960, int parts = 8, float from = 0, int talk = 0, float length = 999, int fire = 1)
        {
            if (!EditorApplication.isPlaying) return "not playing"; if (!Flight.I) return "no flight in this level"; Stop();
            dir = folder; Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir, "f*.raw")) File.Delete(f); foreach (var n in new[] { "done.txt", "sound.f32", "words.tsv", "meta.txt" }) File.Delete(Path.Combine(dir, n));
            moments = parts; now = shot = late = 0; last = -1; began = false; limit = length; Controls.Fake = new Controls.Pad(); async0 = ShaderUtil.allowAsyncCompilation; ShaderUtil.allowAsyncCompilation = false; Application.runInBackground = true; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
            cam = CamRig.I.cam; src = new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear); cam.targetTexture = src; sum = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear); done = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cpu = new Texture2D(width, height, TextureFormat.RGB24, false); mix = new Material(Shader.Find("Hidden/Academy/Film"));
            h = Level.I.hints; foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include)) if (c.isRootCanvas && c.renderMode != RenderMode.WorldSpace) c.enabled = false;      // the words are added later, sharp
            look = new GameObject("Film look"); var v = look.AddComponent<Volume>(); v.isGlobal = true; v.priority = 1000; v.profile = ScriptableObject.CreateInstance<VolumeProfile>(); focus = v.profile.Add<DepthOfField>(false); focus.mode.Override(DepthOfFieldMode.Off);
            if (fire > 0) FilmFire.On(); var pf = Flight.I.puffs ? Flight.I.puffs.GetComponent<Renderer>() : null; if (pf) { pf.material.SetColor("_Sunny", new Color(2.2f, 1.62f, 1.22f)); pf.material.SetColor("_Shade", new Color(.60f, .64f, .92f)); }      // clouds with a shape, not a white screen
            if (Level.I.guide) Level.I.guide.title = "Professor Varen"; brief = 1f / (Rate * 2 * moments); wait = 1f / Rate - (moments - 1) * brief; Time.captureDeltaTime = wait;
            words = new StreamWriter(Path.Combine(dir, "words.tsv")); sound = new FileStream(Path.Combine(dir, "sound.f32"), FileMode.Create); File.WriteAllText(Path.Combine(dir, "meta.txt"), $"{width} {height} {Rate} {AudioSettings.outputSampleRate} {Channels}");
            if (talk > 0) Flight.I.titles = null; Flight.At(from.ToString(CultureInfo.InvariantCulture)); if (from <= 0) { h.Black(1, 0); h.Black(0, 1.8f); } AudioRenderer.Start(); EditorUtility.audioMasterMute = false; t0 = EditorApplication.timeSinceStartup; RenderPipelineManager.beginContextRendering += Aim; RenderPipelineManager.endContextRendering += Grab; EditorApplication.playModeStateChanged += Left; return "filming";
        }
        /// <summary>Opens the old level, where the carriage flies, and gives Mr. Pell his new body there. The level itself is not saved.</summary>
        public static string Stage()
        {
            People.Pell(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Academy/Scenes/ForgottenPassage.unity"); var fl = Object.FindAnyObjectByType<Flight>(FindObjectsInactive.Include); var old = fl.pell.transform; while (old.parent != fl.front) old = old.parent;
            var a = FlightBuild.Person("Pell", "Mr. Pell on the way", fl.front, new Vector3(.30f, .735f, .51f), 180, false); fl.paper.SetParent(a.transform, false); fl.pell = a; foreach (var r in a.GetComponentsInChildren<Renderer>(true)) r.renderingLayerMask |= 1u << 1; Object.DestroyImmediate(old.gameObject); EditorUtility.SetDirty(fl); return "stage ready: " + string.Join(", ", System.Array.ConvertAll(a.GetComponentsInChildren<SkinnedMeshRenderer>(true), r => r.name + " " + string.Join("+", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "none"))));
        }
        static int Channels => AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
        static void Left(PlayModeStateChange s) => Stop();
        static float Halton(int i, int b) { float f = 1, r = 0; for (i++; i > 0; i /= b) { f /= b; r += f * (i % b); } return r - .5f; }
        /// <summary>Before each moment: a place inside the pixel, and what the lens is focused on.</summary>
        static void Aim(ScriptableRenderContext c, List<Camera> all)
        {
            if (!all.Contains(cam)) return; cam.ResetProjectionMatrix(); var m = cam.projectionMatrix; if (moments > 1) { m[0, 2] += Halton(now, 2) * 2 / src.width; m[1, 2] += Halton(now, 3) * 2 / src.height; cam.projectionMatrix = m; }
            var s = CamRig.I.Current; var near = s != null && cam.nearClipPlane < .11f; focus.mode.value = near ? DepthOfFieldMode.Bokeh : DepthOfFieldMode.Off; if (!near) return; var u = Mathf.Clamp01(CamRig.I.ShotTime / Mathf.Max(s.time, .01f)); var l = s.path != null ? s.path(u).look : Vector3.Lerp(s.lookFrom, s.lookTo, u); if (s.path == null) { if (s.lookOn) l = s.lookOn.TransformPoint(l); else if (s.on) l = s.on.TransformPoint(l); }
            focus.focusDistance.Override(Mathf.Max(Vector3.Distance(l, cam.transform.position), .2f)); focus.focalLength.Override(12 / Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) * 1.15f); focus.aperture.Override(s.aperture < 5 ? s.aperture : 1.6f); focus.bladeCount.Override(7);
        }
        static void Grab(ScriptableRenderContext c, List<Camera> all)
        {
            if (!all.Contains(cam) || Time.frameCount == last) return; if (last >= 0 && Time.frameCount != last + 1) late++; last = Time.frameCount;
            var n = AudioRenderer.GetSampleCountForCaptureFrame(); var buf = new NativeArray<float>(n * Channels, Allocator.Temp); AudioRenderer.Render(buf); if (!Flight.On) { buf.Dispose(); if (began) Stop(); return; } began = true;
            { var raw = buf.Reinterpret<byte>(4); if (pcm.Length != raw.Length) pcm = new byte[raw.Length]; raw.CopyTo(pcm); sound.Write(pcm, 0, pcm.Length); buf.Dispose(); }
            var act = RenderTexture.active; if (now == 0) { RenderTexture.active = sum; GL.Clear(false, true, Color.clear); } mix.SetFloat("_K", 1f / moments); mix.SetFloat("_Turn", shot % 64); Graphics.Blit(src, sum, mix, 0); now++; Time.captureDeltaTime = now == moments ? wait : brief;
            if (now == moments)
            {
                now = 0; Graphics.Blit(sum, done, mix, 1); RenderTexture.active = done; cpu.ReadPixels(new Rect(0, 0, cpu.width, cpu.height), 0, 0, false); var p = Path.Combine(dir, "f" + shot.ToString("D5")); File.WriteAllBytes(p + ".tmp", cpu.GetRawTextureData()); File.Move(p + ".tmp", p + ".raw"); string One(string s) => s.Replace("\n", "|").Replace("\t", " "); string F(float f) => f.ToString("F3", CultureInfo.InvariantCulture);
                words.WriteLine(string.Join("\t", shot, F(h.black.color.a), h.talk.enabled ? F(h.talk.canvasRenderer.GetAlpha()) : "0", One(h.talk.text), F(h.title.color.a), One(h.title.text))); words.Flush(); shot++;
                for (var k = 0; k < 3000 && Directory.GetFiles(dir, "f*.raw").Length > 60; k++) System.Threading.Thread.Sleep(20);      // film.py has to keep up: the disk is small
                if (shot >= limit * Rate) { RenderTexture.active = act; Stop(); return; }
            }
            RenderTexture.active = act;
        }
        public static string Stop()
        {
            RenderPipelineManager.beginContextRendering -= Aim; RenderPipelineManager.endContextRendering -= Grab; EditorApplication.playModeStateChanged -= Left; if (sound == null) return "not filming"; AudioRenderer.Stop(); EditorUtility.audioMasterMute = true; sound.Dispose(); sound = null; words.Dispose(); Time.captureDeltaTime = 0; ShaderUtil.allowAsyncCompilation = async0; FilmFire.Off(); if (look) Object.DestroyImmediate(look); if (cam) { cam.ResetProjectionMatrix(); cam.targetTexture = null; } foreach (var r in new[] { src, sum, done }) if (r) r.Release(); if (cpu) Object.DestroyImmediate(cpu); File.WriteAllText(Path.Combine(dir, "done.txt"), shot + " pictures, " + late + " moments missed"); return shot + " pictures";
        }
        public static string State() => $"{shot} pictures ({shot / (float)Rate:F1} s of film) in {EditorApplication.timeSinceStartup - t0:F0} s, {late} missed, T {(Flight.I ? Flight.I.T : 0):F1}, on {Flight.On}, waiting {(dir != null && Directory.Exists(dir) ? Directory.GetFiles(dir, "f*.raw").Length : 0)}, fire {FilmFire.State()}";
    }
}
