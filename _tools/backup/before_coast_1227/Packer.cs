using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Makes the Windows app: full screen, one level, no Unity needed to play it.</summary>
    public static class Packer
    {
        const string Out = "C:/Users/addu3/Desktop/wizworld/Build/WizWorld/WizWorld.exe";
        [MenuItem("Academy/Make the Windows app")] public static void Menu() => Debug.Log(Now());
        /// <summary>Starts a moment later, so that the caller gets its answer first.</summary>
        public static string Soon() { if (EditorApplication.isPlaying) return "playing"; EditorApplication.delayCall += () => Debug.Log("PACK " + Now()); return "started"; }
        public static string Now()
        {
            if (EditorApplication.isPlaying) return "playing"; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.defaultIsNativeResolution = true; PlayerSettings.runInBackground = true;
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Academy/Scenes/ForgottenPassage.unity" }, locationPathName = Out, target = BuildTarget.StandaloneWindows64, options = BuildOptions.CompressWithLz4HC });
            var s = r.summary; var o = $"{s.result}, {s.totalSize / 1048576f:F0} MB, {s.totalTime.TotalMinutes:F1} min, {s.totalErrors} errors"; foreach (var m in r.steps.SelectMany(x => x.messages).Where(x => x.type == LogType.Error || x.type == LogType.Exception).Take(12)) o += "\n" + m.content; System.IO.File.WriteAllText("C:/Users/addu3/Desktop/wizworld/_tools/out/pack.txt", o); return o;
        }
        const string MacOut = "C:/Users/addu3/Desktop/wizworld/Build/Mac/WizWorld.app";
        /// <summary>Makes the app for Macs with an Apple chip. Needs Unity's Mac module; Windows cannot keep the "may run" marks of the files, so _tools/maczip.py sets them in the ZIP.</summary>
        public static string Mac()
        {
            const string log = "C:/Users/addu3/Desktop/wizworld/_tools/out/packmac.txt"; string Done(string t) { System.IO.File.WriteAllText(log, t); return t; }
            if (EditorApplication.isPlaying) return Done("playing"); if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX)) return Done("the Mac module is not installed");
            var id = PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone);
            try
            {
                PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.wizworld.chapterone"); PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.defaultIsNativeResolution = true; PlayerSettings.runInBackground = true; EditorUserBuildSettings.SetPlatformSettings("Standalone", "OSXUniversal", "Architecture", "ARM64");
                var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Academy/Scenes/ForgottenPassage.unity" }, locationPathName = MacOut, target = BuildTarget.StandaloneOSX, options = BuildOptions.CompressWithLz4HC });
                var s = r.summary; var o = $"{s.result}, {s.totalSize / 1048576f:F0} MB, {s.totalTime.TotalMinutes:F1} min, {s.totalErrors} errors"; foreach (var m in r.steps.SelectMany(x => x.messages).Where(x => x.type == LogType.Error || x.type == LogType.Exception).Take(12)) o += "\n" + m.content; return Done(o);
            }
            catch (System.Exception e) { return Done("failed: " + e.Message); }
            finally { PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, id); }
        }
        const string WebOut = "C:/Users/addu3/Desktop/wizworld/Build/Web";
        /// <summary>Makes the browser version. It needs WebGPU, because our light and air need more than the older WebGL can do. Pictures are at most 1024 wide here. All project settings are put back afterwards.</summary>
        public static string Web()
        {
            const string log = "C:/Users/addu3/Desktop/wizworld/_tools/out/packweb.txt"; string Done(string t) { System.IO.File.WriteAllText(log, t); return t; }
            if (EditorApplication.isPlaying) return Done("playing"); if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL)) return Done("the web module is not installed");
            var files = new[] { "ProjectSettings/QualitySettings.asset", "ProjectSettings/ProjectSettings.asset" }; AssetDatabase.SaveAssets(); var kept = files.Select(System.IO.File.ReadAllBytes).ToArray(); var size = EditorUserBuildSettings.overrideMaxTextureSize;
            var q = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath(files[0])[0]); var oldApis = PlayerSettings.GetGraphicsAPIs(BuildTarget.WebGL); var oldAuto = PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.WebGL); var oldMax = PlayerSettings.WebGL.maximumMemorySize; var oldBack = PlayerSettings.WebGL.decompressionFallback; var oldExc = PlayerSettings.WebGL.exceptionSupport; var oldWeb = 0; SerializedProperty web = null;
            try
            {
                var per = q.FindProperty("m_PerPlatformDefaultQuality"); for (var i = 0; i < per.arraySize; i++) { var x = per.GetArrayElementAtIndex(i); if (x.FindPropertyRelative("first").stringValue == "WebGL") web = x.FindPropertyRelative("second"); }
                if (web != null) { oldWeb = web.intValue; web.intValue = 1; q.ApplyModifiedPropertiesWithoutUndo(); } QualitySettings.TryIncludePlatformAt("WebGL", 1, out _);
                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { UnityEngine.Rendering.GraphicsDeviceType.WebGPU });
                PlayerSettings.WebGL.maximumMemorySize = 4096; PlayerSettings.WebGL.decompressionFallback = true; PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly; EditorUserBuildSettings.overrideMaxTextureSize = 1024;
                var pipe = new SerializedObject(AssetDatabase.LoadMainAssetAtPath("Assets/Academy/Settings/Academy_RPAsset.asset")); pipe.FindProperty("m_ShEvalMode").intValue = 3; pipe.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssets();      // soft light per pixel only; webbuild.sh puts the file back
                var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Academy/Scenes/ForgottenPassage.unity" }, locationPathName = WebOut, target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL, options = BuildOptions.None });
                var s = r.summary; var o = $"{s.result}, {s.totalSize / 1048576f:F0} MB, {s.totalTime.TotalMinutes:F1} min, {s.totalErrors} errors"; foreach (var m in r.steps.SelectMany(x => x.messages).Where(x => x.type == LogType.Error || x.type == LogType.Exception).Take(12)) o += "\n" + m.content;
                var all = r.packedAssets.SelectMany(x => x.contents).ToArray(); foreach (var g in all.GroupBy(x => x.type.Name).OrderByDescending(g => g.Sum(x => (long)x.packedSize)).Take(8)) o += $"\n{g.Key}: {g.Sum(x => (long)x.packedSize) / 1048576f:F0} MB in {g.Count()}";
                foreach (var g in all.GroupBy(x => x.sourceAssetPath).OrderByDescending(g => g.Sum(x => (long)x.packedSize)).Take(30)) o += $"\n  {g.Sum(x => (long)x.packedSize) / 1048576f:F1} {g.Key}"; return Done(o);
            }
            catch (System.Exception e) { return Done("failed: " + e); }
            finally
            {
                EditorUserBuildSettings.overrideMaxTextureSize = size; PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, oldApis); PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, oldAuto); PlayerSettings.WebGL.maximumMemorySize = oldMax; PlayerSettings.WebGL.decompressionFallback = oldBack; PlayerSettings.WebGL.exceptionSupport = oldExc;
                QualitySettings.TryExcludePlatformAt("WebGL", 1, out _); q.Update(); if (web != null) { web.intValue = oldWeb; q.ApplyModifiedPropertiesWithoutUndo(); } AssetDatabase.SaveAssets(); for (var i = 0; i < files.Length; i++) if (!System.IO.File.ReadAllBytes(files[i]).SequenceEqual(kept[i])) System.IO.File.AppendAllText(log, "\nchanged: " + files[i]);
            }
        }
    }
}
