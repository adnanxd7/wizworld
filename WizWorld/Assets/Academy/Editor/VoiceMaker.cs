using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Puts the recordings in Art/Voice (sound, words, mouth shapes) into the voice bank.</summary>
    public static class VoiceMaker
    {
        public static string Bank(string only = "")
        {      // "chapter": only what Chapter One speaks, for a smaller download; the opening film needs the older lines too
            var script = only == "" ? null : string.Join("\n", new[] { "Outside", "OutsideHall" }.Select(n => File.ReadAllText("Assets/Academy/Scripts/World/" + n + ".cs"))).Replace("\\\"", "\"");
            const string D = "Assets/Academy/Art/Voice", P = "Assets/Academy/Resources/VoiceBank.asset"; AssetDatabase.Refresh(); var b = AssetDatabase.LoadAssetAtPath<VoiceBank>(P); if (!b) { b = ScriptableObject.CreateInstance<VoiceBank>(); AssetDatabase.CreateAsset(b, P); } b.lines.Clear();
            foreach (var f in Directory.GetFiles(D, "*.wav").Select(x => x.Replace('\\', '/')).OrderBy(x => Path.GetFileName(x).Replace("s_", "").Replace("p_", "").StartsWith("n_") ? 0 : 1).ThenBy(x => x))     // newer recordings first: the first one with the same words is used
            {
                var s = Path.ChangeExtension(f, null); if (script != null && File.ReadAllText(s + ".txt").Trim() is var said && !script.Contains(said + "\"") && !said.Contains("! (")) continue; var c = AssetDatabase.LoadAssetAtPath<AudioClip>(f); var t = new List<float>(); var k = new List<byte>(); if (File.Exists(s + ".tsv")) foreach (var r in File.ReadAllLines(s + ".tsv")) { var a = r.Split('\t'); if (a.Length < 2) continue; t.Add(float.Parse(a[0], CultureInfo.InvariantCulture)); k.Add((byte)(a[1][0] == 'X' ? 8 : a[1][0] - 'A')); }
                b.lines.Add(new VoiceBank.Line { id = Path.GetFileName(s), who = Path.GetFileName(s).StartsWith("s_") ? "Student" : Path.GetFileName(s).StartsWith("p_n_") ? "Pell" : Path.GetFileName(s).StartsWith("o_") ? "Hall" : "Professor", text = File.ReadAllText(s + ".txt").Trim(), clip = c, length = c ? c.length : 0, times = t.ToArray(), shapes = k.ToArray() });
            }
            EditorUtility.SetDirty(b); AssetDatabase.SaveAssets(); return b.lines.Count + " lines: " + string.Join(", ", b.lines.Select(l => $"{l.id} {(l.clip ? l.length : -1):F1}s {l.times.Length}"));
        }
    }
}
