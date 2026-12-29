using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Remembers which kinds of light and shadow the game really uses, so that the Windows app does not prepare the thousands it never shows.</summary>
    public class Variants : IPreprocessShaders
    {
        const string File_ = "C:/Users/addu3/Desktop/wizworld/_tools/variants.txt", Temp = "Assets/Academy/Editor/used.shadervariants";
        static readonly string[] Words = { "_MAIN_LIGHT_SHADOWS", "_MAIN_LIGHT_SHADOWS_CASCADE", "_ADDITIONAL_LIGHTS", "_ADDITIONAL_LIGHT_SHADOWS", "_REFLECTION_PROBE_BLENDING", "_REFLECTION_PROBE_BOX_PROJECTION", "_REFLECTION_PROBE_ATLAS", "_SCREEN_SPACE_REFLECTION", "_SCREEN_SPACE_OCCLUSION", "_LIGHT_COOKIES", "_VOLUMETRIC_FOG", "_FOG_ANALYTIC", "_FOG_VOLUMETRIC", "_CLUSTER_LIGHT_LOOP" };
        static HashSet<string> keep; public int callbackOrder => 100;
        static string Key(IEnumerable<string> k) => string.Join(" ", Words.Where(w => k.Contains(w)));
        /// <summary>Adds what was drawn since Unity started to the list.</summary>
        public static string Save()
        {
            var m = typeof(ShaderUtil).GetMethod("SaveCurrentShaderVariantCollection", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public); if (m == null) return "no method"; m.Invoke(null, new object[] { Temp }); AssetDatabase.ImportAsset(Temp);
            var c = AssetDatabase.LoadAssetAtPath<ShaderVariantCollection>(Temp); var set = new HashSet<string>(File.Exists(File_) ? File.ReadAllLines(File_) : new string[0]); var all = new SerializedObject(c).FindProperty("m_Shaders"); var n = 0;
            for (var i = 0; i < all.arraySize; i++) { var e = all.GetArrayElementAtIndex(i); var s = e.FindPropertyRelative("first").objectReferenceValue; if (!s || !s.name.StartsWith("Academy/")) continue; var v = e.FindPropertyRelative("second.variants"); for (var j = 0; j < v.arraySize; j++) { var w = v.GetArrayElementAtIndex(j).FindPropertyRelative("keywords").stringValue.Split(' '); if (!w.Contains("_FOG_ANALYTIC") && !w.Contains("_FOG_VOLUMETRIC") && !w.Contains("_CLUSTER_LIGHT_LOOP")) continue; n++; set.Add(Key(w)); } }
            AssetDatabase.DeleteAsset(Temp); File.WriteAllLines(File_, set); return n + " used, " + set.Count + " kinds:\n" + string.Join("\n", set);
        }
        public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
        {
            if (!shader.name.StartsWith("Academy/")) return; var web = EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL;
            if (web) for (var i = data.Count - 1; i >= 0; i--) if (data[i].shaderKeywordSet.GetShaderKeywords().Any(k => k.name == "_VOLUMETRIC_FOG" || k.name == "_FOG_VOLUMETRIC")) data.RemoveAt(i);      // browsers cannot draw that fog
            if (snippet.passName != "ForwardLit" || (!web && snippet.shaderType != ShaderType.Fragment) || !File.Exists(File_)) return; if (keep == null) keep = new HashSet<string>(File.ReadAllLines(File_).Select(l => web ? Key(l.Split(' ').Where(w => w != "_VOLUMETRIC_FOG" && w != "_FOG_VOLUMETRIC").Append("_FOG_ANALYTIC")) : l));
            var ok = data.Select(d => keep.Contains(Key(d.shaderKeywordSet.GetShaderKeywords().Select(k => k.name)))).ToArray(); var n = ok.Count(x => x); File.AppendAllText(File_ + ".log", shader.name + ": " + n + " of " + data.Count + (n == 0 && data.Count > 0 ? "  e.g. " + Key(data[0].shaderKeywordSet.GetShaderKeywords().Select(k => k.name)) : "") + "\n"); if (n == 0) return;
            for (var i = data.Count - 1; i >= 0; i--) if (!ok[i]) data.RemoveAt(i);
        }
    }
}
