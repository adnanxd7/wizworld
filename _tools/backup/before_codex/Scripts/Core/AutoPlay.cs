using System;
using System.IO;
using UnityEngine;

namespace Academy
{
    /// <summary>For testing the finished app: "WizWorld.exe -autoplay folder" plays the chapter by itself, saves a picture every few seconds and a log, then closes. Does nothing without that option.</summary>
    public class AutoPlay : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin() { if (Application.isEditor) return; var a = Environment.GetCommandLineArgs(); var i = Array.IndexOf(a, "-autoplay"); if (i < 0 || i + 1 >= a.Length) return; var g = new GameObject("Auto play").AddComponent<AutoPlay>(); g.folder = a[i + 1]; g.skip = Array.IndexOf(a, "-film") < 0; g.miss = Array.IndexOf(a, "-miss") >= 0; DontDestroyOnLoad(g.gameObject); }
        string folder, log = ""; bool skip, miss; int gone; float t, castT, stuckT, waitT, next = 2, sum; int shot, step = -1, frames, slow; Vector3 stuckAt; float endT;
        void Say(string s) { log += $"{t:F1}s {s}\n"; File.WriteAllText(Path.Combine(folder, "autoplay.txt"), log); }
        void Start() { Directory.CreateDirectory(folder); Controls.Fake = new Controls.Pad(); Say("start " + SystemInfo.graphicsDeviceName + " " + Screen.width + "x" + Screen.height); }
        void Update()
        {
            t += Time.unscaledDeltaTime; frames++; sum += Time.unscaledDeltaTime; if (Time.unscaledDeltaTime > .025f) slow++; var p = Controls.Fake ??= new Controls.Pad(); p.skip = skip && t < 6; p.cast = p.interact = p.jump = false;
            if (t >= next) { next += 6; var at0 = Player.I ? Player.I.transform.position : Vector3.zero; Say($"picture {shot} at {at0:F1}, {frames / sum:F0} fps, {slow} slow frames"); frames = slow = 0; sum = 0; ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"p{shot++:00}.png")); }
            if (Level.I && Player.I && CamRig.I) Drive(p); if (Level.I && Level.I.Step > 14 && (endT += Time.unscaledDeltaTime) > 14 || t > 600) { Say(t > 600 ? "TIME OVER" : "finished"); Application.Quit(); enabled = false; }
        }
        void Drive(Controls.Pad p)
        {
            var l = Level.I; var me = Player.I; var rig = CamRig.I; var dt = Time.deltaTime; var at = me.transform.position; var gd = l.guide; castT -= dt; p.run = false; if (l.Step != step) { step = l.Step; Say("step " + step + " at " + at.ToString("F1")); } if (rig.InShot || !me.control) { p.move = Vector2.zero; p.aim = false; stuckT = 0; return; }
            void Go(Vector3 to, float near, bool run = false) { p.aim = false; var d = to - at; d.y = 0; if (d.magnitude < near) { p.move = Vector2.zero; stuckT = 0; stuckAt = at; return; } rig.yaw = Mathf.MoveTowardsAngle(rig.yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 170 * dt); rig.pitch = Mathf.MoveTowards(rig.pitch, 6, 30 * dt); p.move = new Vector2(0, 1); p.run = run; if ((at - stuckAt).magnitude > .5f) { stuckAt = at; stuckT = 0; } else if ((stuckT += dt) > 3) { Say("STUCK at " + at.ToString("F2") + " going to " + to.ToString("F1")); stuckT = -4; p.jump = true; } }
            void Shoot(SpellTarget s) { p.move = Vector2.zero; p.aim = true; stuckT = 0; var c = rig.cam.transform; var want = Quaternion.LookRotation(s.Point - c.position).eulerAngles; var ey = Mathf.DeltaAngle(c.eulerAngles.y, want.y); var ex = Mathf.DeltaAngle(c.eulerAngles.x, want.x); rig.yaw += ey * Mathf.Min(1, 5 * dt); rig.pitch += ex * Mathf.Min(1, 5 * dt); if (Mathf.Abs(ey) < 1.2f && Mathf.Abs(ex) < 1.5f && castT <= 0) { p.cast = true; castT = 2.2f; Say("cast at " + s.label); } }
            void Follow() { if (!gd) return; var d = gd.transform.position - at; d.y = 0; Go(gd.transform.position, p.move.y > 0 ? 2.6f : 4.0f, d.magnitude > 9); }
            if (!l.lantern.taken) { Go(l.lantern.transform.position, 1.1f); if (p.move == Vector2.zero && castT <= 0) { p.interact = true; castT = 1; } }
            else if (l.gate.busy || l.bridge.busy || l.riddle.busy || l.door.busy) { p.move = Vector2.zero; p.aim = false; }
            else if (!l.gate.done && l.Step == 4) Shoot(l.gate.GetComponent<SpellTarget>());
            else if (!l.door.done && l.Step == 12) Shoot(l.door.slabs[0].target);
            else if (!l.riddle.done && l.Step == 8) { var s = l.riddle.slabs[l.riddle.right].target; if (s.ready) Shoot(s); else p.aim = false; }
            else if (l.Step == 14 && l.watcher && l.watcher.stage == 2) { waitT += dt; if (l.watcher.broken != gone) { gone = l.watcher.broken; Say("shield broken, try " + (gone + 1)); waitT = 0; } if (miss && gone == 0) { p.move = Vector2.zero; p.aim = false; rig.yaw = l.watcher.transform.eulerAngles.y - 100; rig.pitch = 0; if (waitT > 4) { waitT = 0; p.cast = true; Say("missed on purpose"); } return; } if (waitT > 9 && !l.watcher.seal.busy && !l.watcher.seal.done) Shoot(l.watcher.seal.GetComponent<SpellTarget>()); else { p.move = Vector2.zero; p.aim = false; } }
            else if (l.Step == 14 && l.watcher && l.watcher.stage < 4) Go(new Vector3(l.beneath.transform.position.x + .6f, 0, l.doorAt + (l.watcher.stage == 0 ? 4.4f : 5.6f)), .4f);
            else if (l.Step >= 14) Go(l.Step > 14 ? at : new Vector3(l.beneath.transform.position.x, 0, l.endAt + 1), .4f); else Follow();
        }
    }
}
