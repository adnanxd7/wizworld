using System.Text;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Turns the view through a whole grid while the creature attacks, and notes from where the broken seal can be aimed at.</summary>
    public static class SealTest
    {
        static bool fail; static int casts; static float castT; static string last = ""; static int i; static float next; static StringBuilder o = new StringBuilder(); static bool on; static readonly int[] Yaw = { -60, -45, -30, -20, -10, 0, 10, 20, 30, 45, 60 }, Pitch = { -20, -10, 0, 10, 20, 30, 40 };
        public static string Begin() { if (!EditorApplication.isPlaying) return "not playing"; fail = false; i = -2; o.Clear(); Controls.Fake = new Controls.Pad(); Time.captureDeltaTime = 1 / 30f; Application.runInBackground = true; if (!on) { EditorApplication.update += Tick; on = true; } return "started"; }
        /// <summary>Casts at the wall until the shield breaks, then at the seal; arg "wrong" uses the wrong spell, "wait" never casts.</summary>
        public static string Fail(string how) { var r = Begin(); fail = true; mode = how; casts = 0; castT = 0; last = ""; return r; } static string mode = "";
        static void Failing(Watcher w)
        {
            var c = Player.I.caster; var f = Controls.Fake; var r = CamRig.I; var now = $"stage {w.stage} broken {w.broken} control {Player.I.control} spell {c.spell} say '{Level.I.hints.say.text}' talk '{Level.I.hints.talk.text}'"; if (now != last) { last = now; o.Append($"{Time.time:F1} crack {w.Crack:F2} blows {w.blows} {now}\n"); }
            if (w.stage >= 4) { fail = false; End(); return; } if (w.stage != 2 || !Player.I.control || r.InShot) return; castT += Time.deltaTime; var first = w.broken == 0; r.yaw = w.transform.eulerAngles.y + (first && mode != "wrong" ? -100 : 0); r.pitch = first && mode != "wrong" ? -15 : 14; if (first && mode == "wrong" && c.spell == Spell.Restora) f.spell1 = true;
            if (castT > 3.5f && !(first && mode == "wait")) { castT = 0; casts++; f.cast = true; o.Append($"{Time.time:F1} cast {casts} target {(c.target ? c.target.label : "none")}\n"); }
        }
        public static string Report() => o.ToString() + (on ? "running " + i + " stage " + Level.I.watcher.stage : "finished");
        static void Tick()
        {
            if (!EditorApplication.isPlaying || Level.I == null) { End(); return; } var w = Level.I.watcher; if (i == -2) { if (Flight.On || !Player.I.control) { Controls.Fake.skip = Time.frameCount % 20 < 10; return; } Controls.Fake.skip = false; Jump(); i = -1; return; } if (fail) { Failing(w); return; } if (w.stage != 2 || CamRig.I.InShot) return; if (i < 0) { i = 0; next = Time.time + 1; Set(); return; } if (Time.time < next) { Set(); return; }
            var c = Player.I.caster; if (i % 11 == 0) o.Append(i % 77 == 0 ? (i < 77 ? "\nwithout the aim button\n" : "\nwith the aim button\n") : "\n").Append($"pitch {Pitch[i / 11 % 7],4} "); o.Append(c.target ? " seal" : "  -  "); if (++i >= 154) { o.Append("\n"); End(); return; } next = Time.time + .5f; Set();
        }
        static void Jump() { Level.AtEnd(); var l = Level.I; Player.I.Teleport(new Vector3(l.beneath.transform.position.x + .6f, Player.I.transform.position.y + 1, l.doorAt + 4.4f), 0); }
        static void Set() { var r = CamRig.I; r.yaw = Level.I.watcher.transform.eulerAngles.y + Yaw[i % 11]; r.pitch = Pitch[i / 11 % 7]; Controls.Fake.aim = i >= 77; }
        static void End() { EditorApplication.update -= Tick; on = false; Time.captureDeltaTime = 0; Controls.Fake = null; }
    }
}
