using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Trims, levels and mixes down the free recordings, and puts every sound into one bank by name.</summary>
    public static class SoundMaker
    {
        const string Raw = "Assets/Academy/Art/SoundRaw", Done = "Assets/Academy/Art/Sound";
        public static void Write(string path, float[] d, int ch, int hz)
        {
            using var w = new BinaryWriter(File.Create(path)); w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + d.Length * 2); w.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)ch); w.Write(hz); w.Write(hz * ch * 2); w.Write((short)(ch * 2)); w.Write((short)16); w.Write(Encoding.ASCII.GetBytes("data")); w.Write(d.Length * 2); foreach (var x in d) w.Write((short)(Mathf.Clamp(x, -1, 1) * 32767));
        }
        /// <summary>Works through the raw recordings and reports length, loudness and brightness of each.</summary>
        public static string Cook()
        {
            AssetDatabase.Refresh(); var o = new StringBuilder();
            foreach (var p in Directory.GetFiles(Raw).Where(x => !x.EndsWith(".meta")).Select(x => x.Replace('\\', '/')).OrderBy(x => x))
            {
                if (File.Exists(Done + "/" + Path.GetFileNameWithoutExtension(p) + ".wav")) continue; AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate); var c = AssetDatabase.LoadAssetAtPath<AudioClip>(p); if (!c) { o.AppendLine("no clip " + p); continue; } c.LoadAudioData(); for (var w = 0; w < 200 && c.loadState != AudioDataLoadState.Loaded; w++) System.Threading.Thread.Sleep(20); var d = new float[c.samples * c.channels]; var ok = true; for (var at = 0; at < c.samples && ok; at += 1 << 19) { var part = new float[Mathf.Min(1 << 19, c.samples - at) * c.channels]; ok = c.GetData(part, at); System.Array.Copy(part, 0, d, at * c.channels, part.Length); } if (!ok) { o.AppendLine("no data " + p + " " + c.loadState + " " + c.samples + "x" + c.channels + " " + c.loadType + " " + ((AudioImporter)AssetImporter.GetAtPath(p)).defaultSampleSettings.loadType + " " + ((AudioImporter)AssetImporter.GetAtPath(p)).defaultSampleSettings.compressionFormat); continue; }
                var n = Path.GetFileNameWithoutExtension(p); var loop = n.StartsWith("loop_"); int ch = c.channels, hz = c.frequency; float[] q;
                if (!loop)
                {
                    var m = new float[c.samples]; for (var i = 0; i < m.Length; i++) for (var k = 0; k < ch; k++) m[i] += d[i * ch + k] / ch; var top = m.Max(Mathf.Abs); int a = 0, b = m.Length - 1; while (a < b && Mathf.Abs(m[a]) < top * .012f) a++; while (b > a && Mathf.Abs(m[b]) < top * .006f) b--; a = Mathf.Max(0, a - hz / 500); b = Mathf.Min(m.Length - 1, b + hz / 50); q = new float[b - a + 1]; var fade = Mathf.Min(hz / 60, q.Length / 4); for (var i = 0; i < q.Length; i++) q[i] = m[a + i] / Mathf.Max(top, 1e-4f) * .8f * Mathf.Clamp01((q.Length - i) / (float)fade); ch = 1;
                }
                else
                {
                    var f = Mathf.Min(c.samples / 5, hz * 2); var len = c.samples - f; q = new float[len * ch]; for (var i = 0; i < len; i++) for (var k = 0; k < ch; k++) { var x = d[i * ch + k]; if (i < f) { var u = i / (float)f; x = x * Mathf.Sqrt(u) + d[(len + i) * ch + k] * Mathf.Sqrt(1 - u); } q[i * ch + k] = x; }
                    var r = Mathf.Sqrt(q.Select(x => x * x).Average()); var pk = q.Max(Mathf.Abs); var g = Mathf.Min(.10f / Mathf.Max(r, 1e-5f), .92f / Mathf.Max(pk, 1e-5f)); for (var i = 0; i < q.Length; i++) q[i] *= g;
                }
                float rms = Mathf.Sqrt(q.Select(x => x * x).Average()), zero = 0; for (var i = ch; i < q.Length; i += ch) if (q[i] * q[i - ch] < 0) zero++; o.AppendLine($"{n,-16} {q.Length / (float)ch / hz:F2}s  ch{ch}  rms {rms:F3}  bright {zero / (q.Length / (float)ch / hz) / 2:F0} Hz"); Write(Done + "/" + n + ".wav", q, ch, hz);
            }
            AssetDatabase.Refresh(); return o.ToString();
        }
        // name -> volume, how far it carries, how much the pitch varies
        static readonly Dictionary<string, (float v, float near, float far, float pitch)> How = new()
        {
            ["step_stone"] = (.42f, 1.6f, 26, .07f), ["step_gravel"] = (.38f, 1.6f, 24, .08f), ["step_grass"] = (.42f, 1.5f, 18, .10f), ["step_water"] = (.30f, 1.6f, 24, .10f), ["cloth_step"] = (.20f, 1.2f, 12, .1f), ["cloth_roll"] = (.5f, 1.5f, 14, .06f), ["land"] = (.6f, 2, 24, .06f), ["wand_swish"] = (.28f, 1.5f, 16, .08f), ["pickup"] = (.38f, 2, 16, .04f),
            ["stone_set"] = (.7f, 5, 60, .14f), ["stone_fall"] = (.55f, 5, 60, .1f), ["drip"] = (.55f, 3.5f, 45, .22f), ["restora_cast"] = (.62f, 4, 50, .015f), ["aperis_cast"] = (.55f, 4, 45, .015f), ["bolt_fly"] = (.42f, 3, 40, .06f), ["spell_hit"] = (.7f, 5, 60, .05f), ["fizzle"] = (.4f, 2.5f, 30, .08f), ["mend_rumble"] = (.95f, 8, 80, 0), ["deep_move"] = (1f, 12, 90, 0), ["crystal_hum"] = (.20f, 1.4f, 11, .02f), ["beast_growl"] = (.85f, 5, 60, .05f), ["beast_roar"] = (1f, 8, 90, .03f), ["beast_step"] = (.62f, 3, 40, .08f), ["shield_up"] = (.62f, 5, 60, 0), ["shield_crack"] = (.85f, 6, 70, .05f), ["shield_break"] = (1f, 10, 90, 0), ["shield_hit"] = (.90f, 6, 70, .04f), ["ward_turn"] = (.75f, 5, 60, 0), ["lantern_on"] = (.5f, 1.5f, 14, .04f), ["lantern_off"] = (.45f, 1.5f, 14, .04f), ["ui_spell"] = (.4f, 1, 10, 0),
            ["loop_flight"] = (.62f, 1, 10, 0), ["loop_coach"] = (.55f, 1, 10, 0), ["birds"] = (.60f, 14, 160, .05f), ["dragon_far"] = (.85f, 60, 500, .02f), ["dragon_roar"] = (1f, 30, 400, .03f), ["dragon_fire"] = (1f, 30, 400, .03f), ["dragon_inhale"] = (.9f, 30, 400, .03f), ["dragon_wing"] = (.80f, 14, 170, .06f), ["coach_break"] = (1f, 12, 120, .02f), ["crash"] = (1f, 12, 120, 0), ["wreck_settle"] = (.75f, 12, 120, 0),
            ["loop_lake"] = (.5f, 6, 40, 0), ["loop_surf"] = (.6f, 1, 10, 0), ["loop_fall"] = (.7f, 9, 90, 0), ["loop_ward"] = (.45f, 2.5f, 26, 0), ["loop_cave"] = (.6f, 1, 10, 0), ["loop_passage"] = (.5f, 1, 10, 0), ["loop_garden"] = (.55f, 1, 10, 0), ["loop_wind"] = (.5f, 1, 10, 0),
        };
        static readonly string[] Older = { "music_cave", "music_cavern", "music_passage", "loop_cave", "loop_lake", "loop_flight", "loop_coach", "coach_break", "crash", "wreck_settle" };      // only in the opening film and the older chapters
        public static string Bank(string only = "")
        {
            AssetDatabase.Refresh(); Directory.CreateDirectory("Assets/Academy/Resources"); const string P = "Assets/Academy/Resources/SfxBank.asset"; var b = AssetDatabase.LoadAssetAtPath<SfxBank>(P); if (!b) { b = ScriptableObject.CreateInstance<SfxBank>(); AssetDatabase.CreateAsset(b, P); } b.entries.Clear();
            var g = new SortedDictionary<string, List<AudioClip>>(StringComparer.Ordinal); foreach (var p in Directory.GetFiles(Done, "*.wav").Select(x => x.Replace('\\', '/')).OrderBy(x => x)) { var n = Path.GetFileNameWithoutExtension(p); var m = Regex.Match(n, @"^(.*?)(_\d+)?$"); var k = m.Groups[1].Value; if (only != "" && Array.IndexOf(Older, k) >= 0) continue; if (!g.TryGetValue(k, out var l)) g[k] = l = new List<AudioClip>(); l.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(p)); }
            foreach (var (k, l) in g) { var h = How.TryGetValue(k, out var v) ? v : (.5f, 2.5f, 30f, .03f); b.entries.Add(new SfxBank.Entry { name = k, clips = l.ToArray(), volume = h.Item1, near = h.Item2, far = h.Item3, pitchSpread = h.Item4 }); }
            EditorUtility.SetDirty(b); AssetDatabase.SaveAssets(); return "sounds: " + string.Join(", ", b.entries.Select(e => e.name + " x" + e.clips.Length));
        }
    }
}
