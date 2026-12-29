// Build helper used while making the level: runs editor methods named in a local text file under Temp/.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace Academy.EditorTools
{
    [InitializeOnLoad]
    public static class Bridge
    {
        static readonly string Dir = Path.GetFullPath("Temp/bridge");
        static double next;
        static readonly List<string> logs = new List<string>();

        static Bridge()
        { EditorApplication.playModeStateChanged += m => { if (m == PlayModeStateChange.EnteredEditMode) EditorUtility.audioMasterMute = false; };
            Directory.CreateDirectory(Dir);
            EditorApplication.update += Tick;
            CompilationPipeline.compilationStarted += _ => { File.WriteAllText(Dir + "/compile.txt", ""); };
            CompilationPipeline.assemblyCompilationFinished += (asm, msgs) =>
            {
                var sb = new StringBuilder();
                foreach (var m in msgs.Where(m => m.type == CompilerMessageType.Error)) sb.AppendLine(m.message);
                if (sb.Length > 0) File.AppendAllText(Dir + "/compile.txt", sb.ToString());
            };
            Application.logMessageReceivedThreaded += (c, s, t) =>
            {
                lock (logs)
                {
                    if (logs.Count > 400) logs.RemoveAt(0);
                    logs.Add(t + ": " + c + ((t == LogType.Exception || t == LogType.Error) ? "\n" + s : ""));
                }
            };
            File.WriteAllText(Dir + "/alive.txt", DateTime.Now.ToString("HH:mm:ss.fff"));
        }

        static void Tick()
        {
            if (EditorApplication.timeSinceStartup < next) return;
            next = EditorApplication.timeSinceStartup + 0.05;
            var f = Dir + "/cmd.txt";
            if (!File.Exists(f)) return;
            string[] lines;
            try { lines = File.ReadAllLines(f); File.Delete(f); } catch { return; }
            if (lines.Length < 2) return;
            var id = lines[0].Trim();
            var o = new StringBuilder();
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                try { o.AppendLine(Run(line)); }
                catch (Exception e) { o.AppendLine("EXCEPTION " + (e is TargetInvocationException ? e.InnerException : e)); }
            }
            File.WriteAllText(Dir + "/out_" + id + ".tmp", o.ToString());
            File.Move(Dir + "/out_" + id + ".tmp", Dir + "/out_" + id + ".txt");
        }

        static string Run(string line)
        {
            var p = line.Split('|').Select(x => x.Trim()).ToArray();
            switch (p[0])
            {
                case "ping": return "pong playing=" + EditorApplication.isPlaying + " compiling=" + EditorApplication.isCompiling + " updating=" + EditorApplication.isUpdating + " target=" + EditorUserBuildSettings.activeBuildTarget + " scene=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().path + " dirty=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty;
                case "refresh": AssetDatabase.Refresh(); return "refreshed";
                case "import": AssetDatabase.ImportAsset(p[1], ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive); return "imported " + p[1];
                case "play": EditorUtility.audioMasterMute = true; EditorApplication.EnterPlaymode(); return "entering play";      // tests are silent; the speakers come back when play ends
                case "stop": EditorApplication.ExitPlaymode(); return "leaving play";
                case "logs":
                    lock (logs) { var n = p.Length > 1 ? int.Parse(p[1]) : 60; var r = string.Join("\n", logs.Skip(Math.Max(0, logs.Count - n))); if (p.Length > 2) logs.Clear(); return r; }
                case "clearlogs": lock (logs) logs.Clear(); return "cleared";
                case "call": return Call(p[1], p.Skip(2).ToArray());
                case "menu": return EditorApplication.ExecuteMenuItem(p[1]).ToString();
            }
            return "unknown " + p[0];
        }

        static string Call(string name, string[] args)
        {
            var i = name.LastIndexOf('.');
            var tn = name.Substring(0, i); var mn = name.Substring(i + 1);
            Type t = null;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { t = a.GetType(tn); if (t != null) break; }
            if (t == null) return "no type " + tn;
            var ms = t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Where(m => m.Name == mn).ToArray();
            var me = ms.FirstOrDefault(m => m.GetParameters().Length == args.Length) ?? ms.FirstOrDefault(m => m.GetParameters().Length > args.Length && m.GetParameters().Skip(args.Length).All(q => q.HasDefaultValue));
            if (me == null) return "no method " + name + " with " + args.Length + " args";
            var ps = me.GetParameters();
            var vals = ps.Select((q, k) => k < args.Length ? Convert.ChangeType(args[k], q.ParameterType, System.Globalization.CultureInfo.InvariantCulture) : q.DefaultValue).ToArray();
            var r = me.Invoke(null, vals);
            return r == null ? "ok" : r.ToString();
        }
    }
}
