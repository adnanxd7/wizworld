using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Plays the game by itself: presses buttons on a timetable and saves pictures from the player's camera.</summary>
    public static class PlayTest
    {
        static List<(float t, string k, string v)> plan; static RenderTexture rt; static Texture2D sheet; static int n, cols, w, h, taken; static float every, start, next; static string file; static bool on, follow; static float warm;
        static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

        /// <summary>plan: "0 move 0,1; 1.5 run 1; 2 look 60,0; 3 cast". Takes count pictures over the given seconds.</summary>
        public static string Run(string script, string outFile, float seconds, int count, int width = 640, int height = 360, int columns = 4, float wait = 0)
        {
            if (!EditorApplication.isPlaying) return "not playing"; plan = new List<(float, string, string)>(); foreach (var s in script.Split(';')) { var a = s.Trim().Split(new[] { ' ' }, 3); if (a.Length < 2) continue; plan.Add((F(a[0]), a[1], a.Length > 2 ? a[2] : "1")); }
            Controls.Fake = new Controls.Pad(); follow = false; auto = false; live = false; paceN = 0; paceSlow.Clear(); paceAll.Clear(); file = outFile; if (File.Exists(file)) File.Delete(file); n = count; w = width; h = height; cols = columns; every = seconds / count; taken = 0; warm = wait; var cam = Cam(); if (!cam) return "no camera"; if (rt) rt.Release(); rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include)) if (c.isRootCanvas && c.renderMode != RenderMode.WorldSpace) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = .2f; words = c; }
            sheet = new Texture2D(w * cols, h * ((n + cols - 1) / cols), TextureFormat.RGB24, false); start = Time.time + warm; next = script.Contains(" snap") ? float.MaxValue : start; Time.captureDeltaTime = 1 / 30f; Application.runInBackground = true; if (!on) { EditorApplication.update += Tick; on = true; } return "running";
        }
        /// <summary>The same timetable in real time, without pictures (for sound and speed).</summary>
        public static string Live(string script) { var r = Run(script, "Temp/none.jpg", 1, 1, 320, 180, 1, 0); taken = n; Time.captureDeltaTime = 0; next = float.MaxValue; live = true; return r; }
        static bool live;
        /// <summary>Chapter One played by itself from a part of the story on (0 the cliffs ... 8 the study), with pictures over the given game seconds.</summary>
        public static string Story(int from, string outFile, float seconds, int count, int width = 640, int height = 360, int columns = 4, float patience = 0)
        {
            var r = Run("", outFile, seconds, count, width, height, columns, 0); if (r != "running") return r; At(from); Level.I.gameObject.AddComponent<Understudy>().patience = patience; return "story from part " + from;
        }
        /// <summary>Runs the preparation pictures of the story once, as the browser does, and then writes to the log what was left different by them.</summary>
        public static string Dress()
        {
            var o = Level.I.outside; Level.I.StopAllCoroutines(); if (!o.on) o.Ready(Player.I); Player.I.enabled = false; Level.I.StartCoroutine(Go()); return "dressing";
            System.Collections.Generic.Dictionary<string, string> Look()
            {
                var d = new System.Collections.Generic.Dictionary<string, string>(); foreach (var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include)) { var n = t.name; for (var q = t.parent; q; q = q.parent) n = q.name + "/" + n; if (n.Contains("Mist") || n.Contains("Gull") || n.Contains("Fx")) continue; var l = t.GetComponent<Light>(); var r = t.GetComponent<Renderer>(); var c = t.GetComponent<Collider>(); d[n + "#" + t.GetSiblingIndex()] = $"{t.gameObject.activeSelf} {(l ? $"lamp {l.enabled} {l.intensity:F0} {l.shadows}" : "")} {(r ? "drawn " + r.enabled : "")} {(c ? "solid " + c.enabled : "")}"; } return d;
            }
            System.Collections.IEnumerator Go() { yield return null; var was = Look(); var t0 = Time.realtimeSinceStartup; yield return o.Dress(CamRig.I, z => { }); yield return null; var now = Look(); var bad = new System.Collections.Generic.List<string>(); foreach (var k in now) if (!was.TryGetValue(k.Key, out var w)) bad.Add("new " + k.Key); else if (w != k.Value) bad.Add(k.Key + ": " + w + " -> " + k.Value); Debug.Log($"DRESSED in {Time.realtimeSinceStartup - t0:F1} s, different afterwards: {bad.Count}\n" + string.Join("\n", bad.GetRange(0, Mathf.Min(bad.Count, 25)))); }
        }
        /// <summary>Goes to a part of the story and leaves the student to the player, or to Run.</summary>
        public static string At(int from)
        {
            foreach (var u in UnityEngine.Object.FindObjectsByType<Understudy>(FindObjectsInactive.Include)) UnityEngine.Object.DestroyImmediate(u); var o = Level.I.outside; Level.I.StopAllCoroutines(); Level.I.hints.Black(0, .1f); if (!o.on) o.Ready(Player.I); var a = Player.I.actor; a.full.Stop(.01f); a.lay = a.headRest = 0; a.spineAdd = Vector3.zero; Level.I.Skipped(); o.Skip(from); return "part " + from;
        }
        /// <summary>After At: the story stops where it is, and the student is free, for looking at every corner with Run ("0 tp x,y,z,yaw;1 snap").</summary>
        public static string Still() { Level.I.outside.StopAllCoroutines(); Level.I.hints.Black(0, .1f); Level.I.hints.Say("", 0); CamRig.I.Release(0); Player.I.control = true; return "still"; }
        static Canvas words;
        static Camera Cam() => CamRig.I ? CamRig.I.cam : Camera.main;
        static void Tick()
        {
            if (!EditorApplication.isPlaying) { Stop(); return; } var t = Time.time - start; var p = Controls.Fake; if (p == null) { Stop(); return; }
            if (words && Cam()) words.planeDistance = Mathf.Max(.2f, Cam().nearClipPlane * 1.02f);
            while (plan.Count > 0 && plan[0].t <= t)
            {
                var (_, k, v) = plan[0]; plan.RemoveAt(0); Vector2 V() { var a = v.Split(','); return new Vector2(F(a[0]), F(a[1])); } var b = v != "0";
                switch (k) { case "move": p.move = V(); break; case "look": p.look = V(); break; case "run": p.run = b; break; case "aim": p.aim = b; break; case "cast": p.cast = true; break; case "interact": p.interact = true; break; case "jump": p.jump = true; break; case "dodge": p.dodge = true; break; case "lantern": p.lantern = true; break; case "spell1": p.spell1 = true; break; case "spell2": p.spell2 = true; break; case "confirm": p.confirm = true; break; case "skip": p.skip = b; break; case "pause": p.pause = true; break; case "snap": next = Time.time; break; case "yaw": CamRig.I.yaw = F(v); break; case "pitch": CamRig.I.pitch = F(v); break; case "tp": { var a = v.Split(','); Player.I.Teleport(new Vector3(F(a[0]), F(a[1]), F(a[2])), F(a[3])); CamRig.I.Behind(Player.I.transform); break; } case "call": Call(v); break; case "spy": { if (v == "0") { CamRig.I.spy = null; break; } var a = v.Split(','); CamRig.I.spy = new Vector3(F(a[0]), F(a[1]), F(a[2])); CamRig.I.spyLook = new Vector3(F(a[3]), F(a[4]), F(a[5])); CamRig.I.spyFov = a.Length > 6 ? F(a[6]) : 40; CamRig.I.spyOn = a.Length > 7 && a[7] == "w" ? null : a.Length > 7 && a[7] == "p" ? GameObject.Find("Professor").transform : Player.I.transform; break; } case "time": Time.timeScale = F(v); break; case "try": foreach (var q in v.Split('+')) Try(q); break; case "follow": follow = b; if (!b) p.move = Vector2.zero; break; case "auto": auto = b; wrong = b && v == "wrong" ? 1 : 0; bold = b && v == "bold"; pilotAt = 0; pilotLog = ""; pilotStep = -1; pilotStage = 0; stuckT = 0; waitT = 0; break; }
            }
            if (auto) Pilot(p);
            if (follow && Player.I && UnityEngine.Object.FindAnyObjectByType<Guide>() is Guide gd && gd)
            {
                var d = gd.transform.position - Player.I.transform.position; d.y = 0; var a = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; CamRig.I.yaw = Mathf.MoveTowardsAngle(CamRig.I.yaw, a, 160 * Time.deltaTime); CamRig.I.pitch = 5; p.move = d.magnitude > (p.move.y > 0 ? 2.6f : 4.2f) ? new Vector2(0, 1) : Vector2.zero;
            }
            if (live) { Pace(); if (plan.Count == 0 && !follow && !auto && t > 90) { live = false; Stop(); } return; } if (Time.time >= next && taken < n)
            {
                next += every; var act = RenderTexture.active; RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, w, h), taken % cols * w, sheet.height - (taken / cols + 1) * h); RenderTexture.active = act; taken++; if (taken == n) { sheet.Apply(); File.WriteAllBytes(file, sheet.EncodeToJPG(90)); UnityEngine.Object.DestroyImmediate(sheet); Stop(); }
            }
        }
        // ---- plays the whole chapter by itself, the way the hints ask for it: "0.5 auto 1", or "auto wrong" to give one wrong answer first
        static bool auto, bold; static int wrong, pilotStep, pilotStage, pilotAt; static string pilotLog = ""; static float castT, stuckT, waitT; static Vector3 stuckAt;
        static void Pilot(Controls.Pad p)
        {
            var l = Level.I; var me = Player.I; var rig = CamRig.I; if (!l || !me || !rig) return; var dt = Time.deltaTime; var at = me.transform.position; var gd = l.guide; castT -= dt; p.run = false;
            if (l.watcher && l.watcher.stage != pilotStage) { pilotStage = l.watcher.stage; pilotLog += $"{Time.time - start:F1}s creature stage {pilotStage}, blows on the shield {l.watcher.blows}\n"; } if (l.Step != pilotStep) { pilotStep = l.Step; pilotLog += $"{Time.time - start:F1}s step {l.Step} at {at:F1}\n"; } if (rig.InShot || !me.control) { p.move = Vector2.zero; p.aim = false; stuckT = 0; return; }
            void Go(Vector3 to, float near, bool run = false) { p.aim = false; var d = to - at; d.y = 0; if (d.magnitude < near) { p.move = Vector2.zero; stuckT = 0; stuckAt = at; return; } rig.yaw = Mathf.MoveTowardsAngle(rig.yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 170 * dt); rig.pitch = Mathf.MoveTowards(rig.pitch, 6, 30 * dt); p.move = new Vector2(0, 1); p.run = run; if ((at - stuckAt).magnitude > .5f) { stuckAt = at; stuckT = 0; } else if ((stuckT += dt) > 3) { pilotLog += $"{Time.time - start:F1}s STUCK at {at:F2} going to {to:F1}\n"; stuckT = -4; p.jump = true; } }
            void Follow() { if (!gd) return; var d = gd.transform.position - at; d.y = 0; Go(gd.transform.position, p.move.y > 0 ? 2.6f : 4.0f, d.magnitude > 9); }
            void Shoot(SpellTarget t) { p.move = Vector2.zero; p.aim = true; stuckT = 0; var c = rig.cam.transform; var want = Quaternion.LookRotation(t.Point - c.position).eulerAngles; var ey = Mathf.DeltaAngle(c.eulerAngles.y, want.y); var ex = Mathf.DeltaAngle(c.eulerAngles.x, want.x); rig.yaw += ey * Mathf.Min(1, 5 * dt); rig.pitch += ex * Mathf.Min(1, 5 * dt); if (Mathf.Abs(ey) < 1.2f && Mathf.Abs(ex) < 1.5f && castT <= 0) { p.cast = true; castT = 2.2f; pilotLog += $"{Time.time - start:F1}s cast at {t.label}, aimed {(me.caster.target ? me.caster.target.label : "nothing")}\n"; } }
            if (!l.lantern.taken && !bold) { Go(l.lantern.transform.position, 1.1f); if (p.move == Vector2.zero && castT <= 0) { p.interact = true; castT = 1; } }
            else if (l.gate.busy || l.bridge.busy || l.riddle.busy || l.door.busy) { p.move = Vector2.zero; p.aim = false; }
            else if (bold && !l.door.done) { if (!l.gate.done) { if ((gd.transform.position - at).magnitude > 7) Go(gd.transform.position, 3, true); else Shoot(l.gate.GetComponent<SpellTarget>()); } else { var last = l.bridge.done ? l.doorStop : l.bridgeStop; while (pilotAt < last && at.z > gd.way[pilotAt].at.z - 1.2f) pilotAt++; if (pilotAt < last || at.z < gd.way[last].at.z - 4) Go(gd.way[pilotAt].at, 1, true); else if (l.Step == 8 || l.Step == 12) { var s = l.Step == 8 ? l.riddle.slabs[l.riddle.right].target : l.door.slabs[0].target; if (s.ready) Shoot(s); else p.aim = false; } else { p.move = Vector2.zero; p.aim = false; } } }
            else if (!l.gate.done && l.Step == 4) Shoot(l.gate.GetComponent<SpellTarget>());
            else if (!l.door.done && l.Step == 12) Shoot(l.door.slabs[0].target);
            else if (!l.riddle.done && l.Step == 8) { var s = l.riddle.slabs[wrong > l.riddle.tries ? 0 : l.riddle.right].target; if (s.ready) Shoot(s); else p.aim = false; }
            else if (l.Step == 14 && l.watcher && l.watcher.stage == 2) { waitT += dt; if (waitT > 9 && !l.watcher.seal.busy && !l.watcher.seal.done) Shoot(l.watcher.seal.GetComponent<SpellTarget>()); else { p.move = Vector2.zero; p.aim = false; } }
            else if (l.Step == 14 && l.watcher) Go(new Vector3(l.beneath.transform.position.x + .6f, 0, l.doorAt + (l.watcher.stage == 0 ? 4.4f : 5.6f)), .4f);
            else if (l.Step >= 14) Go(l.Step > 14 ? at : new Vector3(l.beneath.transform.position.x, 0, l.endAt + 1), .4f); else Follow();
        }
        public static string PilotReport() => pilotLog + PaceReport();
        // ---- how smooth it runs on the way (only in real time)
        static int paceN; static readonly List<float> paceAll = new(); static readonly List<string> paceSlow = new();
        static void Pace() { var d = Time.unscaledDeltaTime * 1000; if (++paceN < 30) return; paceAll.Add(d); if (d > 34) paceSlow.Add($"{Time.time - start:F1}s {d:F0} ms at z {Player.I.transform.position.z:F0} step {(Level.I ? Level.I.Step : 0)}"); }
        static string PaceReport() { if (paceAll.Count < 10) return ""; var a = new List<float>(paceAll); a.Sort(); return $"frames {a.Count}, middle {a[a.Count / 2]:F1} ms, slowest 1% above {a[(int)(a.Count * .99f)]:F1} ms, worst {a[a.Count - 1]:F0} ms\n" + string.Join("\n", paceSlow.GetRange(0, Mathf.Min(paceSlow.Count, 40))) + "\n"; }
        // ---- the same way a player does it: key and mouse events through Unity's own input devices, in real time
        static List<(float t, string k, string v)> taps; static readonly HashSet<UnityEngine.InputSystem.Key> held = new(); static float tap0; static string tapLog = ""; static bool rmb, lmb; static Vector2 drag; static int tapF; static UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode oldWay;
        /// <summary>script: "1 down W;3 up W;3.5 tap E;4 right 1;5 left 1;5.1 left 0;6 say end". Nothing is faked inside the game.</summary>
        public static string Keys(string script)
        {
            if (!EditorApplication.isPlaying) return "not playing"; Controls.Fake = null; taps = new(); foreach (var s in script.Split(';')) { var a = s.Trim().Split(new[] { ' ' }, 3); if (a.Length > 1) taps.Add((F(a[0]), a[1], a.Length > 2 ? a[2] : "")); }
            held.Clear(); rmb = lmb = false; drag = Vector2.zero; tapLog = ""; tap0 = Time.realtimeSinceStartup; Application.runInBackground = true; var st = UnityEngine.InputSystem.InputSystem.settings; oldWay = st.editorInputBehaviorInPlayMode; st.editorInputBehaviorInPlayMode = UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView; EditorApplication.update -= Press; EditorApplication.update += Press; return "pressing";
        }
        static void Press()
        {
            if (!EditorApplication.isPlaying || taps.Count == 0) { EditorApplication.update -= Press; held.Clear(); UnityEngine.InputSystem.InputSystem.settings.editorInputBehaviorInPlayMode = oldWay; tapLog += "done"; return; }
            var t = Time.realtimeSinceStartup - tap0; if (Time.unscaledDeltaTime > .045f && Time.frameCount != tapF) { tapF = Time.frameCount; tapLog += $"   {t:F1}s: one picture took {Time.unscaledDeltaTime * 1000:F0} ms at {(Player.I ? Player.I.transform.position.z : 0):F0}\n"; } var change = false; while (taps.Count > 0 && taps[0].t <= t)
            {
                var (_, k, v) = taps[0]; taps.RemoveAt(0); UnityEngine.InputSystem.Key K() => (UnityEngine.InputSystem.Key)Enum.Parse(typeof(UnityEngine.InputSystem.Key), v, true); change = true;
                switch (k) { case "down": held.Add(K()); break; case "up": held.Remove(K()); break; case "tap": held.Add(K()); taps.Insert(0, (t + .12f, "up", v)); break; case "right": rmb = v != "0"; break; case "left": lmb = v != "0"; break; case "mouse": { var a = v.Split(','); drag = new Vector2(F(a[0]), F(a[1])); break; } case "yaw": CamRig.I.yaw = F(v); break; case "tp": { var a = v.Split(','); Player.I.Teleport(new Vector3(F(a[0]), F(a[1]), F(a[2])), F(a[3])); CamRig.I.Behind(Player.I.transform); break; } case "fps": Application.targetFrameRate = int.Parse(v); QualitySettings.vSyncCount = 0; break; case "call": Call(v); break; }
                var p = Player.I; tapLog += $"{t:F1}s {k} {v}: at {p.transform.position:F2} speed {p.Speed:F1} grounded {p.Grounded} lantern {(p.lantern ? p.lantern.name : "-")} control {p.control} fps {1 / Mathf.Max(Time.smoothDeltaTime, 1e-4f):F0} aim {Controls.Aim} yaw {CamRig.I.yaw:F1} pitch {CamRig.I.pitch:F1} focus {Application.isFocused} mouse {Cursor.lockState} gate {(Level.I && Level.I.gate ? (Level.I.gate.busy ? "moving" : Level.I.gate.done ? "mended" : "broken") : "-")}\n";
            }
            if (!change && drag == Vector2.zero) return; var kb = UnityEngine.InputSystem.Keyboard.current ?? UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>(); var ms = UnityEngine.InputSystem.Mouse.current ?? UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Mouse>(); var keys = new UnityEngine.InputSystem.Key[held.Count]; held.CopyTo(keys); UnityEngine.InputSystem.InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState(keys)); UnityEngine.InputSystem.InputSystem.QueueStateEvent(ms, new UnityEngine.InputSystem.LowLevel.MouseState { position = new Vector2(400, 300), delta = drag }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Right, rmb).WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left, lmb));
        }
        public static string KeysReport() => tapLog;
        /// <summary>Heights of the ground on a grid (world coordinates), to see where one can walk, fall and get stuck.</summary>
        public static string Ground(float x0, float x1, float dx, float z0, float z1, float dz, float top) { var o = new System.Text.StringBuilder("z / x"); for (var x = x0; x <= x1; x += dx) o.Append('\t').Append(x.ToString("0.#")); for (var z = z0; z <= z1; z += dz) { o.Append('\n').Append(z.ToString("0.#")); for (var x = x0; x <= x1; x += dx) o.Append('\t').Append(Physics.Raycast(new Vector3(x, top, z), Vector3.down, out var h, 60, ~(1 << 2 | 1 << 4 | 1 << 8 | 1 << 9), QueryTriggerInteraction.Ignore) ? h.point.y.ToString("0.0") + (h.normal.y < .7f ? "*" : "") : "-"); } return o.ToString(); }
        /// <summary>What lies at a place, top down (world coordinates): every drawn shape under a thin upright line, with its height there.</summary>
        public static string Under(float x, float z)
        {
            var l = new List<(float y, string n)>(); foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>()) { var b = r.bounds; if (x < b.min.x || x > b.max.x || z < b.min.z || z > b.max.z || !r.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh) continue; var go = new GameObject("probe") { layer = 31 }; go.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); go.transform.localScale = r.transform.lossyScale; var c = go.AddComponent<MeshCollider>(); c.sharedMesh = f.sharedMesh; Physics.SyncTransforms(); if (Physics.Raycast(new Vector3(x, b.max.y + 1, z), Vector3.down, out var h, b.size.y + 2, 1 << 31)) l.Add((h.point.y, r.name + " (" + (r.sharedMaterial ? r.sharedMaterial.name : "-") + ")")); UnityEngine.Object.DestroyImmediate(go); }
            l.Sort((p, q) => q.y.CompareTo(p.y)); return string.Join("\n", l.ConvertAll(q => q.y.ToString("0.000") + " " + q.n));
        }
        /// <summary>Tries other numbers for the haze over the sea, only while playing: thickness, how much shines forward, light of the sun in it, haze of the sea per metre, how far it is worked out.</summary>
        public static string Haze(float thick, float forward, float sun, float sea, float reach) { var p = Air.I.places[0]; p.thick = thick; p.reach = reach; p.forward = forward; p.sun = new Color(1, .86f, .66f) * sun; foreach (var r in UnityEngine.Object.FindObjectsByType<Renderer>()) if (r.sharedMaterial && r.sharedMaterial.HasFloat("_Air")) r.material.SetFloat("_Air", sea); return "haze " + thick + " " + forward + " " + sun + " " + sea + " " + reach; }
        /// <summary>Tries more light from the sky outdoors, and another strength of the shade where things meet, only while playing.</summary>
        public static string Shade(float more, float ao) { var z = Level.I.zones[0]; z.sky = Garden.Sky * more; z.mid = Garden.Mid * more; z.ground = Garden.Low * more; if (z.look.profile.TryGet<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusionVolumeOverride>(out var o)) o.intensity = ao; return "sky " + more + ", shade " + ao; }
        /// <summary>What the game window shows now, for looking while Keys presses real keys.</summary>
        public static string Shot(string f) { if (File.Exists(f)) File.Delete(f); ScreenCapture.CaptureScreenshot(f); return f; }
        // ---- real speed at full size, spot by spot
        static List<Vector4> spots; static List<string> trys; static int spot; static float t0, secs; static int f0; static bool counting; static float slow; static double gpu, cpu; static int gn; static string report = ""; static RenderTexture big; static readonly FrameTiming[] ft = new FrameTiming[1];
        /// <summary>Measures real frame times while playing: "x,y,z,yaw;..." at w x h.</summary>
        public static string Speed(string at, int width = 1920, int height = 1080, float seconds = 1.5f)
        {
            if (!EditorApplication.isPlaying) return "not playing"; spots = new List<Vector4>(); trys = new List<string>(); foreach (var s in at.Split(';')) { var a = s.Split(','); spots.Add(new Vector4(F(a[0]), F(a[1]), F(a[2]), F(a[3]))); trys.Add(a.Length > 4 ? a[4] : ""); }
            Controls.Fake = new Controls.Pad { skip = true }; Time.captureDeltaTime = 0; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; Application.runInBackground = true; if (big) big.Release(); big = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Cam().targetTexture = big; spot = -1; counting = false; t0 = -9; secs = seconds; report = ""; EditorApplication.update -= Measure; EditorApplication.update += Measure; return "measuring";
        }
        static void Measure()
        {
            if (!EditorApplication.isPlaying) { EditorApplication.update -= Measure; return; } var now = Time.realtimeSinceStartup; FrameTimingManager.CaptureFrameTimings();
            if (counting) { slow = Mathf.Max(slow, Time.unscaledDeltaTime); if (FrameTimingManager.GetLatestTimings(1, ft) > 0) { gpu += ft[0].gpuFrameTime; cpu += ft[0].cpuMainThreadFrameTime; gn++; } if (now - t0 >= secs) { var n = Time.frameCount - f0; report += $"{trys[spot],-22} {spots[spot].x:F0},{spots[spot].z:F0}: {(now - t0) * 1000 / n:F1} ms ({n / (now - t0):F0} fps), worst {slow * 1000:F0}, gpu {gpu / Mathf.Max(gn, 1):F1}, cpu {cpu / Mathf.Max(gn, 1):F1}\n"; counting = false; t0 = -9; } return; }
            if (t0 < 0) { spot++; if (spot >= spots.Count) { report += "done"; EditorApplication.update -= Measure; Cam().targetTexture = null; Application.targetFrameRate = 60; return; } if (trys[spot] != "") foreach (var q in trys[spot].Split('+')) Try(q); var p = spots[spot]; Player.I.Teleport(new Vector3(p.x, p.y, p.z), p.w); CamRig.I.Behind(Player.I.transform); t0 = now; return; }
            if (now - t0 > (spot == 0 ? 2.2f : .7f)) { Controls.Fake.skip = false; counting = true; t0 = now; f0 = Time.frameCount; slow = 0; gpu = cpu = 0; gn = 0; }
        }
        static float filmTo, mark; static int filmN; static double filmG, filmC;
        /// <summary>Real frame times of the opening film, second by second, at full size.</summary>
        public static string Film(float from = 0, float to = 64, int width = 1920, int height = 1080, string with = "")
        {
            if (!EditorApplication.isPlaying) return "not playing"; Controls.Fake = new Controls.Pad(); Time.captureDeltaTime = 0; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; Application.runInBackground = true; if (with != "") foreach (var q in with.Split('+')) Try(q); if (big) big.Release(); big = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Cam().targetTexture = big; Flight.At(from.ToString(System.Globalization.CultureInfo.InvariantCulture)); filmTo = to; mark = from; filmN = 0; filmG = filmC = 0; slow = 0; t0 = Time.realtimeSinceStartup; report = ""; EditorApplication.update -= FilmTick; EditorApplication.update += FilmTick; return "filming";
        }
        static void FilmTick()
        {
            if (!EditorApplication.isPlaying) { EditorApplication.update -= FilmTick; return; } if (!Flight.On) return; FrameTimingManager.CaptureFrameTimings(); var t = Flight.I.T; filmN++; slow = Mathf.Max(slow, Time.unscaledDeltaTime); if (FrameTimingManager.GetLatestTimings(1, ft) > 0) { filmG += ft[0].gpuFrameTime; filmC += ft[0].cpuMainThreadFrameTime; }
            if (t >= mark + 2 || t >= filmTo) { var now = Time.realtimeSinceStartup; report += $"{mark:F0}-{t:F0}s: {filmN / (now - t0):F0} fps, worst {slow * 1000:F0} ms, gpu {filmG / filmN:F1}, cpu {filmC / filmN:F1}\n"; mark = t; filmN = 0; filmG = filmC = 0; slow = 0; t0 = now; if (t >= filmTo) { report += "done"; EditorApplication.update -= FilmTick; Cam().targetTexture = null; Application.targetFrameRate = 60; } }
        }
        public static string FilmReport() => report;
        /// <summary>What the mirror camera sees, as a picture.</summary>
        public static string Mirrored(string file) { foreach (var c in Resources.FindObjectsOfTypeAll<Camera>()) if (c.name == "Mirror camera" && c.targetTexture) { var r = c.targetTexture; var t = RenderTexture.GetTemporary(r.width, r.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(r, t); var o = RenderTexture.active; RenderTexture.active = t; var p = new Texture2D(r.width, r.height, TextureFormat.RGB24, false); p.ReadPixels(new Rect(0, 0, r.width, r.height), 0, 0); RenderTexture.active = o; RenderTexture.ReleaseTemporary(t); System.IO.File.WriteAllBytes(file, p.EncodeToJPG(88)); return $"{r.width}x{r.height} mask {c.cullingMask:X} far {c.farClipPlane} at {c.transform.position}"; } return "no mirror"; }
        /// <summary>For pictures: takes something away.</summary>
        public static string Hide(string name) { var g = GameObject.Find(name); if (g) g.SetActive(false); return g ? "gone" : "not found"; }
        /// <summary>Switches one part of the picture on or off for speed tests: "ao=0", "fog=0", "post=0", "scale=.77", "stp=1", "lampshadow=0", "sun=0", "mirror=0", "hide=Grass".</summary>
        static void Try(string q)
        {
            var k = q.Split('='); var on = k.Length < 2 || k[1] != "0"; var rp = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset; var rd = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>("Assets/Academy/Settings/Academy_Renderer.asset"); void Feature(string n) { foreach (var f in rd.rendererFeatures) if (f.name.Contains(n)) f.SetActive(on); }
            switch (k[0])
            {
                case "ao": Feature("Occlusion"); break; case "aoi": foreach (var v in UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsInactive.Include)) if (v.profile.TryGet<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusionVolumeOverride>(out var ov)) ov.intensity = F(k[1]); break; case "fog": Feature("Fog"); break; case "post": UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(Cam()).renderPostProcessing = on; break; case "scale": rp.renderScale = F(k[1]); break;
                case "stp": rp.upscalingFilter = on ? UnityEngine.Rendering.Universal.UpscalingFilterSelection.STP : UnityEngine.Rendering.Universal.UpscalingFilterSelection.Auto; break; case "lampshadow": foreach (var l in Resources.FindObjectsOfTypeAll<Light>()) if (l.type != LightType.Directional && l.gameObject.scene.IsValid()) { if (!on) { if (l.shadows != LightShadows.None) { l.shadows = LightShadows.None; l.name += "~"; } } else if (l.name.EndsWith("~")) { l.shadows = LightShadows.Soft; l.name = l.name.TrimEnd('~'); } } break;
                case "sun": Level.I.sun.shadows = on ? LightShadows.Soft : LightShadows.None; break; case "mirror": foreach (var m in UnityEngine.Object.FindObjectsByType<PlanarMirror>(FindObjectsInactive.Include)) m.enabled = on; break;
                case "hide": foreach (var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include)) if (r.name.StartsWith(k[1])) r.enabled = false; break; case "show": foreach (var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include)) if (r.name.StartsWith(k[1])) r.enabled = true; break;
            }
        }
        // ---- what each step of drawing costs on the graphics card
        static List<(string n, UnityEngine.Profiling.Recorder r, double ns, int k)> steps; static int sf; static string stepsOut = "";
        /// <summary>Times every drawing step at one spot: x,y,z,yaw. Read with StepReport.</summary>
        public static string Steps(string at, int width = 1920, int height = 1080)
        {
            if (!EditorApplication.isPlaying) return "not playing"; var a = at.Split(','); Controls.Fake ??= new Controls.Pad(); Controls.Fake.skip = true; Time.captureDeltaTime = 0; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; Application.runInBackground = true; if (big) big.Release(); big = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Cam().targetTexture = big;
            Player.I.Teleport(new Vector3(F(a[0]), F(a[1]), F(a[2])), F(a[3])); CamRig.I.Behind(Player.I.transform); if (a.Length > 4) foreach (var q in a[4].Split('+')) Try(q); steps = null; sf = Time.frameCount; stepsOut = ""; EditorApplication.update -= Step; EditorApplication.update += Step; return "timing steps, supported " + SystemInfo.supportsGpuRecorder;
        }
        static void Step()
        {
            if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; return; } var k = Time.frameCount - sf; if (k < 150) return; Controls.Fake.skip = false;
            if (steps == null) { steps = new(); var names = new List<string>(); UnityEngine.Profiling.Sampler.GetNames(names); foreach (var n in names) { var r = UnityEngine.Profiling.Recorder.Get(n); if (r.isValid) { r.enabled = true; steps.Add((n, r, 0, 0)); } } return; }
            if (k < 175) return; for (var i = 0; i < steps.Count; i++) { var (n, r, ns, c) = steps[i]; if (r.gpuElapsedNanoseconds > 0) steps[i] = (n, r, ns + r.gpuElapsedNanoseconds, c + 1); }
            if (k < 225) return; EditorApplication.update -= Step; steps.Sort((x, y) => (y.ns / Mathf.Max(y.k, 1)).CompareTo(x.ns / Mathf.Max(x.k, 1))); var o = new System.Text.StringBuilder(); var m = 0; foreach (var (n, r, ns, c) in steps) { r.enabled = false; if (c > 0 && ns / c > 40000 && m++ < 60) o.AppendLine($"{ns / c / 1e6:F2}  {n}"); } stepsOut = o + "done"; Cam().targetTexture = null; Application.targetFrameRate = 60;
        }
        public static string StepReport() => stepsOut;
        // ---- the sound mix, second by second
        /// <summary>Starts recording what the player would hear.</summary>
        public static string Hear(float seconds = 20) { var l = UnityEngine.Object.FindAnyObjectByType<AudioListener>(); if (!l) return "no listener"; if (!l.GetComponent<Ears>()) l.gameObject.AddComponent<Ears>(); lock (Ears.Heard) { Ears.Heard.Clear(); Ears.Limit = (int)(seconds * AudioSettings.outputSampleRate) * 2; Ears.On = true; } return "recording at " + AudioSettings.outputSampleRate; }
        /// <summary>Loudness of each recorded second, what is playing now, and the recording itself as a file.</summary>
        public static string Heard(string wav = "")
        {
            float[] d; int ch; lock (Ears.Heard) { d = Ears.Heard.ToArray(); ch = Ears.Channels; } var hz = AudioSettings.outputSampleRate; var o = new System.Text.StringBuilder($"{d.Length / (float)ch / hz:F1}s ch{ch}: "); for (var i = 0; i + hz * ch <= d.Length; i += hz * ch) { double q = 0; var pk = 0f; for (var k = 0; k < hz * ch; k++) { var x = d[i + k]; q += x * x; pk = Mathf.Max(pk, Mathf.Abs(x)); } o.Append($"{20 * Mathf.Log10(Mathf.Sqrt((float)(q / hz / ch)) + 1e-6f):F0}/{20 * Mathf.Log10(pk + 1e-6f):F0} "); }
            o.Append("\nnow: "); foreach (var s in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude)) if (s.isPlaying && s.volume > .001f && s.clip) o.Append($"{s.clip.name} {s.volume:F2}, "); if (wav != "" && d.Length > 0) SoundMaker.Write(wav, d, ch, hz); return o.ToString();
        }
        public static string SpeedReport() => report;
        static void Call(string v) { var a = v.Split('!'); var ty = Type.GetType("Academy." + a[0].Substring(0, a[0].LastIndexOf('.')) + ", Academy"); var m = ty?.GetMethod(a[0].Substring(a[0].LastIndexOf('.') + 1)); if (m == null) { Debug.LogWarning("no call " + v); return; } m.Invoke(null, a.Length > 1 ? new object[] { a[1] } : null); }
        static void Stop() { if (on) { EditorApplication.update -= Tick; on = false; } Time.captureDeltaTime = 0; if (Controls.Fake != null) Controls.Fake = new Controls.Pad(); }
        public static string State() { var p = Player.I; if (!p) return "no player"; var s = p.actor; return $"t={Time.time:F1} pos={p.transform.position:F2} yaw={p.transform.eulerAngles.y:F0} speed={p.Speed:F2} grounded={p.Grounded} fps={1 / Time.smoothDeltaTime:F0} shots={taken}/{n}"; }
    }
}
