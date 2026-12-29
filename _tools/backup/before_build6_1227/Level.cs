using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy
{
    /// <summary>Runs the first level: which part is shown, its light and air, the small hints, and where you return to after a fall.</summary>
    [DefaultExecutionOrder(150)]
    public class Level : MonoBehaviour
    {
        [Serializable] public class Zone { public string name; public Transform root; public Volume look; public float from, to, blend = 5, seeFrom, seeTo; public Color sky, mid, ground; [Tooltip("Edge light on the people from the left and the right, and fill")] public Color heroA, heroB, heroF; public float reflection = .35f, skyBoost = 1; [Tooltip("Browsers only: how thick the air is, 1 is usual")] public float haze = 1; [Tooltip("Only shown once this has begun")] public Work when; [NonSerialized] public Renderer[] parts; [NonSerialized] public Light[] lights; [NonSerialized] public float[] power; [NonSerialized] public bool shown = true; }
        /// <summary>Things that can only be seen from part of the way through the level.</summary>
        [Serializable] public class Veil { public string name; public Renderer[] parts; public Light[] lights; public float from, to; [NonSerialized] public bool shown = true; }
        public static Level I; public Zone[] zones; public Veil[] veils = new Veil[0]; public Light sun; public float sunFrom = 40, floor = -5; public Hints hints; public PickUp lantern; public Mend gate, bridge; [Tooltip("The question before the bridge, and the sealed door")] public Riddle riddle, door; public Beneath beneath; public Watcher watcher; public Flight flight; public Guide guide; public float bridgeEnd = 139, doorAt = 156, endAt = 163; [Tooltip("The professor's stops at the bridge and at the door")] public int bridgeStop, doorStop; public Depths depths; [Tooltip("The way up to the ruins, before the passage")] public Outside outside; [Tooltip("From here on we are below the ground")] public float deep = 1e9f; public bool wake = true; public Vector3 restart; public float restartYaw;
        Vector3 safe, next; float safeYaw, nextYaw, safeT, lowT, calm, alone; bool told; int step; float stepT; bool waking, ending; public int Step => step;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { I = null; }
        void Awake()
        {
            I = this; Application.targetFrameRate = Application.platform == RuntimePlatform.WebGLPlayer ? -1 : 60; if (Application.platform == RuntimePlatform.OSXPlayer && Screen.width * (float)Screen.height > 4.2e6f) Screen.SetResolution(Mathf.RoundToInt(Screen.width * .7f), Mathf.RoundToInt(Screen.height * .7f), FullScreenMode.FullScreenWindow);      // a MacBook's screen has three times the points of a normal one
            var inVeil = new System.Collections.Generic.HashSet<Component>(); foreach (var v in veils) { foreach (var r in v.parts) inVeil.Add(r); foreach (var l in v.lights) inVeil.Add(l); } foreach (var z in zones) { z.parts = Array.FindAll(z.root.GetComponentsInChildren<Renderer>(true), r => !inVeil.Contains(r)); z.lights = Array.FindAll(z.root.GetComponentsInChildren<Light>(true), l => !inVeil.Contains(l)); }
        }
        // ---- the picture is drawn a little smaller on big screens and sharpened up again, so that the game stays smooth
        int screenH; UpscalingFilterSelection oldFilter; float oldScale, oldFar, oldBias; int oldCascades, oldMain, oldMore; UniversalRenderPipelineAsset rp; float budget, before, tried, sum; int slow, counted; float watch = -6, settled; bool lighter;
        /// <summary>How strong the graphics chip is: 0 built into the processor, 1 a small card, 2 in between, 3 a strong card. The memory alone does not tell: a built-in chip counts the computer's own memory and looks like a big card.</summary>
        public static int Strength(string name, int memory)
        {
            var n = name.ToLowerInvariant(); bool Has(string p) => System.Text.RegularExpressions.Regex.IsMatch(n, p);
            if (n.Contains("apple")) return Has(@"\b(max|ultra)\b") ? 3 : Has(@"\bpro\b") ? 2 : 1;
            if (Has(@"intel") && !Has(@"\b[ab]\d{3}m?\b")) return 0; if (Has(@"adreno|basic render|llvmpipe")) return 0;
            if (Has(@"radeon") && (Has(@"vega \d{1,2}\b") || !Has(@"\b(rx|pro|vii)\b|\b\d{4}s\b"))) return 0;
            return memory >= 7000 ? 3 : memory >= 1900 ? 1 : 0;
        }
        // the player's own choice: 0 automatic, 1 low, 2 medium, 3 high, 4 ultra
        static readonly string[] Names = { "Automatic", "Low", "Medium", "High", "Ultra" }; static readonly string[] Words = { "auto", "low", "medium", "high", "ultra" }; int choice = -1;
        /// <summary>How strong a graphics card the browser names, for instance "nvidia ampere". It tells the maker and the family only.</summary>
        static int Strength(string family)
        {
            var n = family.ToLowerInvariant(); bool Has(string p) => System.Text.RegularExpressions.Regex.IsMatch(n, p);
            if (Has("nvidia")) return Has("lovelace|blackwell|ampere|turing") ? 2 : 1; if (Has("apple")) return 2; if (Has("amd")) return 1;      // the browser does not say whether it is a card or built into the processor
             return Has("intel.*(xe-2|hpg)") ? 1 : Has("intel|qualcomm|arm|img") ? 0 : 1;
        }
        static string Asked(string k) { var m = System.Text.RegularExpressions.Regex.Match(Application.absoluteURL ?? "", "[?#&]" + k + "=([^&#]*)"); return m.Success ? Uri.UnescapeDataString(m.Groups[1].Value) : ""; }
        void Set(int c)
        {
            choice = c; var web = Application.platform == RuntimePlatform.WebGLPlayer; var family = web ? Asked("gpu") : ""; var k = c > 0 ? c - 1 : web ? Strength(family) : Strength(SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);
            budget = c == 4 ? 8.3e6f : Budget(k); QualitySettings.lodBias = k <= 1 ? 1 : oldBias; QualitySettings.meshLodThreshold = k <= 1 ? 2.5f : 1; Weak(k == 0); screenH = 0; tried = 0; settled = 0; watch = -3; if (rp) { lighter = false; rp.shadowDistance = oldFar; rp.shadowCascadeCount = oldCascades; rp.mainLightShadowmapResolution = oldMain; rp.additionalLightsShadowmapResolution = oldMore; if (k <= 1) Lighter(); if (k == 0) { rp.shadowDistance = 22; rp.mainLightShadowmapResolution = 1024; rp.additionalLightsShadowmapResolution = 1024; } }
            Debug.Log("Graphics: " + Names[c] + ", " + (web ? family : SystemInfo.graphicsDeviceName) + ", " + SystemInfo.graphicsMemorySize + " MB, strength " + k + ", window " + Screen.width + " x " + Screen.height);
        }
        /// <summary>The next graphics setting, remembered for the next time.</summary>
        void Next() { Set((choice + 1) % Names.Length); PlayerPrefs.SetInt("picture", choice); PlayerPrefs.Save(); Debug.Log("Picture: " + Words[choice]); if (hints) hints.Note("Graphics: " + Names[choice] + (choice == 0 ? ", fits itself to this computer" : ""), 2.5f); }
        /// <summary>How many points to draw: a strong graphics card gets the full sharpness, a small one a lighter picture.</summary>
        static float Budget(int strength) => strength == 3 ? 3.7e6f : strength == 2 ? 2.2e6f : strength == 1 ? 1.40e6f : .80e6f;
        void Fit()
        {
            if (!rp) return; if (choice < 0) { var q = Array.IndexOf(Words, Asked("q")); var fixedSize = budget; Set(q >= 0 ? q : Mathf.Clamp(PlayerPrefs.GetInt("picture", 0), 0, 4)); if (fixedSize > 0) budget = fixedSize; } if (Controls.Graphics) Next();
            if (choice == 0) Watch(); if (Screen.height == screenH) return; screenH = Screen.height; var want = Mathf.Sqrt(budget / (Screen.width * (float)screenH)); var big = screenH >= 900 || want < .98f; rp.upscalingFilter = big ? Application.platform == RuntimePlatform.WebGLPlayer ? UpscalingFilterSelection.FSR : UpscalingFilterSelection.STP : oldFilter; rp.renderScale = !big ? 1 : Mathf.Clamp(want, .5f, 1);
        }
        /// <summary>Shadows a little shorter and simpler: less work for the graphics chip and for the processor.</summary>
        void Lighter() { if (lighter || !rp) return; lighter = true; rp.shadowDistance = 32; rp.shadowCascadeCount = 2; rp.mainLightShadowmapResolution = 2048; rp.additionalLightsShadowmapResolution = 2048; }
        /// <summary>Thinner light in the air, a smaller mirror image and simpler shapes.</summary>
        void Weak(bool on) { AirLight.Weak = on; PlanarMirror.Weak = on; if (on) { QualitySettings.lodBias = .8f; QualitySettings.meshLodThreshold = 5; } }
        /// <summary>If the picture stays too slow for this computer, first the shadows get simpler, then the light in the air and the mirror, then it is drawn smaller, by as much as is missing. If drawing it smaller does not help, that is taken back for half a minute.</summary>
        void Watch()
        {
            var d = Time.unscaledDeltaTime; if (busy || Time.captureDeltaTime > 0 || Time.timeScale <= 0 || !Application.isFocused) { watch = -2; slow = counted = 0; sum = 0; return; } watch += d; if (watch < 0) return; counted++; sum += Mathf.Min(d, .1f); if (d > .0205f) slow++;
            if (watch < 3) return; var mean = sum / counted; var bad = slow > counted * .6f; watch = 0; slow = counted = 0; sum = 0;
            if (tried > 0) { if (bad && mean > tried * .97f) { budget = before; settled = Time.unscaledTime + 30; screenH = 0; } tried = 0; }
            if (!bad || Time.unscaledTime < settled) return; if (!lighter) { Lighter(); watch = -1; return; } if (!AirLight.Weak) { Weak(true); watch = -1; return; }
            var all = Screen.width * (float)Screen.height; var now = Mathf.Min(budget, all); if (now <= all * .26f) return; before = budget; tried = mean; budget = Mathf.Max(all * .25f, now * Mathf.Clamp(.0165f / mean, .6f, .9f)); screenH = 0; watch = -1;
        }
        void OnEnable() { rp = UniversalRenderPipeline.asset; if (rp) { oldBias = QualitySettings.lodBias; oldFilter = rp.upscalingFilter; oldScale = rp.renderScale; oldFar = rp.shadowDistance; oldCascades = rp.shadowCascadeCount; oldMain = rp.mainLightShadowmapResolution; oldMore = rp.additionalLightsShadowmapResolution; screenH = 0; } }
        void OnDisable() { if (rp) { QualitySettings.lodBias = oldBias; rp.upscalingFilter = oldFilter; rp.renderScale = oldScale; rp.shadowDistance = oldFar; rp.shadowCascadeCount = oldCascades; rp.mainLightShadowmapResolution = oldMain; rp.additionalLightsShadowmapResolution = oldMore; lighter = false; } }
        void Start()
        {
            var p = Player.I; p.canCast = false; if (!Application.isEditor) Cursor.lockState = CursorLockMode.Locked; CamRig.I.Behind(p.transform); safe = next = p.transform.position; safeYaw = nextYaw = p.transform.eulerAngles.y; Look(flight && wake ? Flight.Far : p.transform.position.z, true); if (Web) Choices(); if (go != "") StartCoroutine(Straight(p)); else if (wake) StartCoroutine(Opening(p));
        }
        string go = "";
        /// <summary>Browsers only: the address may say where to begin (#go=chapter2) and, for speed tests, what to leave out (off=ao+mirror+lampshadow, scale=.8).</summary>
        void Choices()
        {
            var u = Application.absoluteURL; string V(string k) { var m = System.Text.RegularExpressions.Regex.Match(u, "[?#&]" + k + "=([^&#]*)"); return m.Success ? m.Groups[1].Value : ""; } go = V("go"); if (V("auto") != "") { if (depths) gameObject.AddComponent<Pilot>(); else gameObject.AddComponent<Understudy>(); } var off = V("off"); if (float.TryParse(V("scale"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var k)) { budget = 1.4e6f * k * k; Lighter(); }
            if (off.Contains("ao")) foreach (var d in rp.rendererDataList) if (d) foreach (var f in d.rendererFeatures) if (f && f.GetType().Name.Contains("Occlusion")) f.SetActive(false); if (off.Contains("air")) AirLight.Off = true; if (off.Contains("mirror")) foreach (var m in FindObjectsByType<PlanarMirror>(FindObjectsInactive.Include)) m.enabled = false; if (off.Contains("lampshadow")) foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Include)) if (l.type != LightType.Directional) l.shadows = LightShadows.None; if (off.Contains("sunshadow") && sun) sun.shadows = LightShadows.None;
        }
        /// <summary>Begins further on, without the opening.</summary>
        IEnumerator Straight(Player p)
        {
            hints.Black(1, 0); yield return Prepare(p); waking = false; Flight.On = false; if (flight) flight.gameObject.SetActive(false); p.control = true;
            if (!depths) { outside.Ready(p); CamRig.I.Behind(p.transform); Here(); hints.Black(0, 1); outside.Skip(Mathf.Clamp(int.TryParse(go, out var part) ? part : Array.IndexOf(new[] { "cliff", "bridge", "cross", "wall", "hall", "door", "word", "fight", "paper" }, go), 0, 8)); yield break; }
            switch (go) { case "cave": GiveLantern(); p.canCast = true; p.caster.Learn(Spell.Restora); break; case "bridge": AtBridge(); p.Teleport(new Vector3(Garden.x, Garden.y, 100), 0); break; case "door": AtDoor(); p.Teleport(new Vector3(bridge.transform.position.x, bridge.transform.position.y + 1, doorAt - 8), 0); break; case "watcher": AtEnd(); p.Teleport(beneath.transform.TransformPoint(0, .1f, 1.5f), 0); break; case "end": AtCalm(); calm = 4; p.Teleport(beneath.transform.TransformPoint(0, .1f, 1.5f), 0); break; case "path": Depths.Jump(1); yield break; case "cavern": Depths.Jump(2); yield break; case "seal": Depths.Jump(3); yield break; default: Depths.Jump(0); yield break; }
            CamRig.I.Behind(p.transform); Here(); hints.Black(0, 1);
        }
        static readonly Vector3 Garden = new Vector3(0, 3.6f, 100);
        /// <summary>From now on a fall brings you back to this spot.</summary>
        public void Here(bool firm = false) { var p = Player.I; if (firm && !p.Firm) return; safeT = 0; safe = next = p.transform.position; safeYaw = nextYaw = p.transform.eulerAngles.y; }
        /// <summary>For tests: the first chapter is over.</summary>
        public void Skipped() { StopAllCoroutines(); waking = false; ending = false; step = 15; }
        /// <summary>Brings the student back to the last firm ground.</summary>
        public void Back() { var p = Player.I; p.Teleport(safe + Vector3.up * .3f, safeYaw); CamRig.I.Behind(p.transform); }
        /// <summary>For tests: the opening once more.</summary>
        public void Again() { StopAllCoroutines(); StartCoroutine(Opening(Player.I)); }
        /// <summary>First the flight and the crash, then the cave.</summary>
        IEnumerator Opening(Player p) { yield return Prepare(p); if (outside) { outside.Ready(p); Here(); } if (flight) { waking = true; p.control = false; yield return flight.Play(hints); waking = false; } yield return Wake(p); }
        /// <summary>Makes the graphics programs ready behind the black screen, a few in each frame, so that nothing has to wait for them later.</summary>
        IEnumerator Prepare(Player p)
        {
            var rig = CamRig.I; var list = Application.isEditor ? null : Resources.Load<ShaderVariantCollection>("Warm"); var web = Application.platform == RuntimePlatform.WebGLPlayer; if (!list || list.isWarmedUp || prepared) yield break; busy = true; waking = true; p.control = false; if (flight) Flight.On = true; hints.Black(1, 0); AudioListener.volume = 0;      // the places are visited now, but nobody shall hear them yet
            hints.Say("Getting ready...", 0); var t = Time.realtimeSinceStartup;
            if (web && Asked("ahead") != "") { rig.cam.enabled = false; while (!made && Time.realtimeSinceStartup - t < 150) yield return null; rig.cam.enabled = true; }      // the start page makes the graphics programs in the background; drawing now would only get in its way
            yield return null; while (!web && !list.WarmUpProgressively(4) && Time.realtimeSinceStartup - t < 90) yield return null;
            Sfx.Ready("wand_swish", "restora_cast", "aperis_cast", "bolt_fly", "spell_hit", "fizzle", "mend_rumble", "stone_set", "stone_fall"); if (web) { foreach (var l in VoiceBank.Get.lines) if (l.clip) l.clip.LoadAudioData(); /* a browser unpacks a sound at its first use, which would make the first shout late */ yield return Tour(); }
            StartCoroutine(Fx.Warm(CamRig.I.cam)); for (var k = 0; k < 6; k++) yield return null; hints.Say("", 0); AudioListener.volume = 1; Debug.Log("Prepared " + list.warmedUpVariantCount + " of " + list.variantCount + " graphics programs in " + (Time.realtimeSinceStartup - t).ToString("F1") + " s");
            if (web && Asked("film") != "") { rig.cam.enabled = false; Application.targetFrameRate = 12; while (!begun) yield return null; rig.cam.enabled = true; Application.targetFrameRate = -1; }      // the start page still shows the opening film; it calls Begin when that is over
            else if (web) for (var e = Time.realtimeSinceStartup + 1.9f; Time.realtimeSinceStartup < e;) yield return null;      // the start page fades out first, so that nothing begins behind it
            busy = false; prepared = true;
        }
        bool begun, made, busy; static bool prepared;      // busy: getting ready or waiting for the film, both slow on purpose, so the speed says nothing; prepared: "play again" need not do it twice
        /// <summary>Called by the start page when the opening film is over.</summary>
        public void Begin() => begun = true;
        /// <summary>Called by the start page when it has made the graphics programs.</summary>
        public void Made() => made = true;
        static bool Web => Application.platform == RuntimePlatform.WebGLPlayer;
        float? tour; float lampT, findT; Light[] lamps = new Light[0]; readonly System.Collections.Generic.List<(float far, Light l)> near = new System.Collections.Generic.List<(float far, Light l)>(); readonly System.Collections.Generic.HashSet<Light> resting = new System.Collections.Generic.HashSet<Light>();
        /// <summary>Stones that a spell moves glow, and glowing things need graphics programs of their own. Each is shown that way once, so that the first spell on it does not have to wait.</summary>
        IEnumerator Rehearse(float from, float to, Transform torch)
        {
            var rig = CamRig.I; var glow = new MaterialPropertyBlock(); glow.SetFloat("_Rehearsal", 1); var things = new System.Collections.Generic.List<Component>(); things.AddRange(FindObjectsByType<Work>(FindObjectsInactive.Exclude)); things.AddRange(FindObjectsByType<Ward>(FindObjectsInactive.Exclude)); if (watcher) things.Add(watcher);
            foreach (var c in things)
            {
                var z = c.transform.position.z; if (z < from || z >= to) continue; if (c is Kindle) continue; var m = c as Mend; var all = new System.Collections.Generic.HashSet<Renderer>(); var plain = new System.Collections.Generic.HashSet<Renderer>();      // plain: only shown, never glowing
                if (!m) foreach (var r in c.GetComponentsInChildren<Renderer>()) if (!r.enabled || r.HasPropertyBlock()) all.Add(r);
                var sleeping = m && m.whole && !m.whole.activeSelf; if (sleeping) { m.whole.SetActive(true); foreach (var r in m.whole.GetComponentsInChildren<Renderer>()) { all.Add(r); plain.Add(r); } }
                Vector3[] at = null; Quaternion[] turned = null; if (m) { at = Array.ConvertAll(m.stones, s => s.localPosition); turned = Array.ConvertAll(m.stones, s => s.localRotation); for (var i = 0; i < m.stones.Length; i++) { m.stones[i].localPosition = m.home[i]; m.stones[i].localRotation = Quaternion.identity; foreach (var r in m.stones[i].GetComponentsInChildren<Renderer>()) all.Add(r); } }
                if (all.Count == 0) { if (sleeping) m.whole.SetActive(false); continue; } var list = new System.Collections.Generic.List<Renderer>(all); var had = new System.Collections.Generic.List<MaterialPropertyBlock>(); var on = new System.Collections.Generic.List<bool>(); var b = new Bounds(c.transform.position, Vector3.one); foreach (var r in list) { MaterialPropertyBlock o = null; if (r.HasPropertyBlock()) { o = new MaterialPropertyBlock(); r.GetPropertyBlock(o); } had.Add(o); on.Add(r.enabled); r.enabled = true; r.forceRenderingOff = false; if (r.bounds.size.sqrMagnitude < 1e4f) b.Encapsulate(r.bounds); }
                var size = Mathf.Clamp(b.extents.magnitude, 2, 40); rig.spyLook = b.center; for (var k = 0; k < 2; k++) { rig.spy = b.center + new Vector3(.3f, .45f, k == 0 ? -1 : 1) * size * 1.5f; torch.position = b.center + new Vector3(.4f, .8f, k == 0 ? -.8f : .8f) * size; for (var i = 0; i < list.Count; i++) if (list[i] && !plain.Contains(list[i])) list[i].SetPropertyBlock(glow); yield return null; }
                for (var i = 0; i < list.Count; i++) if (list[i]) { list[i].SetPropertyBlock(had[i]); list[i].enabled = on[i]; } if (m) for (var i = 0; i < m.stones.Length; i++) { m.stones[i].localPosition = at[i]; m.stones[i].localRotation = turned[i]; } if (sleeping) m.whole.SetActive(false);
            }
        }
        /// <summary>Browsers only: every place is drawn a few times behind the black screen, so that the graphics programs are made now and not while playing.</summary>
        IEnumerator Tour()
        {
            var rig = CamRig.I; var bias = QualitySettings.lodBias; var far = rig.cam.farClipPlane; QualitySettings.lodBias = 60; if (flight) flight.ShowAll(); var low = depths && go != "" && go != "cave" && go != "bridge" && go != "door" && go != "watcher"; if (outside) outside.Rouse(true); var turn = 0; var clock = Time.realtimeSinceStartup;
            // things that only show later: the creatures, stones that wait below, and the shadows a lamp throws
            var woken = new System.Collections.Generic.List<GameObject>(); void Rouse(Prowler q) { if (q && !q.gameObject.activeSelf) { q.enabled = false; q.gameObject.SetActive(true); woken.Add(q.gameObject); } } if (depths) { Rouse(depths.young); Rouse(depths.mother); } if (watcher) Rouse(watcher.beast);
            var torch = new GameObject("Torch").AddComponent<Light>(); torch.type = LightType.Point; torch.range = 40; torch.intensity = .02f; torch.shadows = LightShadows.Soft; PlanarMirror.All = true;
            SpellBar.Rehearse(true); SpellBook.Rehearse(true);
            foreach (var z in zones)
            {
                turn++; if (outside && z.name == "Cave" && go != "cave") continue; if (low && !(z.from >= deep - 1 && z.from < 1500)) continue;
                if (z.parts.Length == 0) continue; var has = false; var b = new Bounds(); foreach (var q in z.parts) if (q && q.gameObject.activeInHierarchy) { if (has) b.Encapsulate(q.bounds); else { b = q.bounds; has = true; } } if (!has) continue;
                tour = z.from > 1500 ? Flight.Far : Mathf.Clamp(b.center.z, z.from + z.blend, z.to - z.blend); yield return null; var hidden = Array.FindAll(z.parts, q => q && !q.enabled); foreach (var q in hidden) q.enabled = true; foreach (var q in z.parts) if (q) q.forceRenderingOff = false; foreach (var v in veils) foreach (var q in v.parts) if (q) q.forceRenderingOff = false;
                var r = b.extents.magnitude; rig.cam.farClipPlane = r * 4; rig.spyFov = 70; for (var k = 0; k < 6; k++) { var d = Quaternion.Euler(0, k * 90 + 20, 0) * Vector3.forward; rig.spy = k < 4 ? b.center : b.center - d * r * 1.6f + Vector3.up * r * .4f; rig.spyLook = k < 4 ? b.center + d - Vector3.up * .2f : b.center; hints.Say("Getting ready...  " + Mathf.RoundToInt(100f * (turn - 1 + k / 6f) / zones.Length) + " %", 0); torch.transform.position = rig.spy.Value; yield return null; }
                { var e = Rehearse(z.from, z.to, torch.transform); while (e.MoveNext()) yield return e.Current; }
                foreach (var q in hidden) q.enabled = false;
                Debug.Log("Ready: " + z.name + " after " + (Time.realtimeSinceStartup - clock).ToString("F1") + " s");
            }
            if (outside) outside.Rouse(false); SpellBar.Rehearse(false); SpellBook.Rehearse(false); Destroy(torch.gameObject); foreach (var o in woken) { o.SetActive(false); o.GetComponent<Prowler>().enabled = true; } PlanarMirror.All = false; if (outside && outside.enabled) yield return outside.Dress(rig, z => tour = z); rig.spy = null; tour = null; rig.cam.farClipPlane = far; QualitySettings.lodBias = bias; Look(flight ? Flight.Far : rig.cam.transform.position.z, true);
        }
        /// <summary>Browsers only: they can light the scene with 32 lamps at once, so the ones that matter least from here rest.</summary>
        void Lamps(Vector3 at)
        {
            if ((lampT -= Time.unscaledDeltaTime) > 0) return; lampT = .25f; var all = near; all.Clear(); if ((findT -= lampT) <= 0) { findT = 4; lamps = FindObjectsByType<Light>(FindObjectsInactive.Include); resting.RemoveWhere(l => !l); }
            foreach (var l in lamps) if (l && l.gameObject.activeInHierarchy && l.type != LightType.Directional && (l.enabled || resting.Contains(l))) all.Add((Vector3.Distance(at, l.transform.position) - l.range, l)); all.Sort((a, b) => a.far.CompareTo(b.far));
            for (var i = 0; i < all.Count; i++) { var l = all[i].l; if (i < 31) { if (resting.Remove(l)) l.enabled = true; } else if (resting.Add(l)) l.enabled = false; }
        }
        /// <summary>The student comes round on the cave floor, beside what is left of the carriage.</summary>
        IEnumerator Wake(Player p)
        {
            waking = true; p.control = false; var rig = CamRig.I; var ac = p.actor; var fs = p.face; hints.Black(1, 0); if (guide && step == 0) guide.Beside(p.transform.TransformPoint(new Vector3(1.5f, 0, 2.3f)), p.transform.position); ac.full.Play("q_LayToIdle", 0, .7f, .001f, 0, true); ac.lay = ac.headRest = 1; fs.mood = Face.Mood.Asleep; var t = p.transform; Vector3 W(float x, float y, float z) => t.TransformPoint(new Vector3(x, y, z)); float len = ac.full.Length, clock = 0; var let = false; bool Skip() { if (!Controls.SkipHeld) let = true; return let && Controls.SkipHeld; }      // the press that ended the flight does not count here
            CamRig.Shot Film(float time, float f, float f2, float near, Func<float, (Vector3, Vector3)> path) { rig.cam.nearClipPlane = near; var q = new CamRig.Shot(Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, time, f, f2) { ease = true, hand = .35f, path = path }; rig.Play(q, 0); return q; }
            var near0 = rig.cam.nearClipPlane; var headAt = Vector3.zero; Vector3 Head() { headAt = headAt == Vector3.zero ? ac.head.position : Vector3.Lerp(headAt, ac.head.position, 1 - Mathf.Exp(-5 * Time.deltaTime)); return headAt; }
            // a slow breath the whole time, deeper when it hurts
            var deep = 1.2f; void Breathe() { ac.lay = 1 - U.Smooth(.42f, .80f, ac.full.Time / len); ac.headRest = 1 - U.Smooth(.01f, .10f, ac.full.Time / len); clock += Time.deltaTime; ac.spineAdd = new Vector3(deep * Mathf.Sin(clock * 2.1f), 0, .4f * deep * Mathf.Sin(clock * .9f)); }
            IEnumerator Wait(float s) { for (var a = 0f; a < s && !Skip(); a += Time.deltaTime) { Breathe(); yield return null; } }
            // moves the body to a share of the getting-up movement, starting and ending softly
            IEnumerator To(float share, float s) { var a0 = ac.full.Time; var a1 = share * len; for (var a = 0f; a < s && !Skip(); a += Time.deltaTime) { Breathe(); ac.full.Seek(Mathf.Lerp(a0, a1, U.Ease(a / s))); yield return null; } if (!Skip()) ac.full.Seek(a1); }
            IEnumerator Story()
            {
                // the face on the ground; the eyes open
                yield return null; Film(5.4f, 30, 26, .05f, u => (Head() + t.right * Mathf.Lerp(-.80f, -.70f, u) + Vector3.up * Mathf.Lerp(.34f, .30f, u) + t.forward * .30f, Head() + Vector3.up * .03f)); hints.Black(0, 3.0f); yield return Wait(2.7f); fs.mood = Face.Mood.Worried; yield return Wait(1.5f); fs.mood = Face.Mood.Pain; yield return Wait(.4f); Sfx.Play("cloth_roll", ac.head.position, .6f); deep = 2.4f; yield return To(.10f, .8f);
                // the first try: halfway up, and down again
                headAt = Vector3.zero; Film(6.4f, 38, 42, .1f, u => (W(-1.9f, Mathf.Lerp(.42f, .62f, u), Mathf.Lerp(1.35f, 1.65f, u)), Vector3.Lerp(Head(), W(0, .35f, -.1f), .45f))); yield return To(.30f, 1.5f); Sfx.Play("cloth_roll", ac.head.position, .7f); deep = 3.4f; yield return Wait(.35f); yield return To(.12f, .7f); Sfx.Play("cloth_step", ac.head.position, .9f); yield return Wait(.9f);
                // once more, slowly; sits, and has to breathe
                yield return To(.42f, 2.0f); fs.mood = Face.Mood.Worried; ac.lookWant = .8f; ac.lookPoint = W(.2f, .1f, 1.2f); yield return Wait(1.0f); ac.lookPoint = W(1.5f, 1.4f, 2.3f); yield return Wait(.8f);
                // on one knee, a pause, then up
                headAt = Vector3.zero; Film(6.5f, 42, 44, .1f, u => (W(Mathf.Lerp(-1.7f, -1.5f, u), Mathf.Lerp(.75f, 1.25f, u), Mathf.Lerp(2.3f, 2.7f, u)), Vector3.Lerp(Head(), W(0, .6f, 0), .35f))); Sfx.Play("cloth_roll", ac.head.position, .7f); yield return To(.62f, 1.7f); deep = 4.2f; Sfx.Play("step_gravel", t.position, .6f); yield return Wait(.9f); yield return To(.97f, 1.8f); Sfx.Play("step_gravel", t.position, .5f);
                // unsteady on the feet, knocks the dust off
                deep = 2.6f; ac.full.Play("m_idle_dust_01", .9f, .7f, .95f, .1f); fs.mood = Face.Mood.Wonder; ac.lookWant = 0; Sfx.Play("cloth_step", t.position, .8f); rig.Release(2.6f); yield return Wait(2.8f);
            }
            for (var e = new System.Collections.Generic.Stack<IEnumerator>(new[] { Story() }); e.Count > 0 && !Skip();) { if (!e.Peek().MoveNext()) { e.Pop(); continue; } if (e.Peek().Current is IEnumerator c) { e.Push(c); continue; } yield return null; }
            hints.Black(0, .4f); ac.spineAdd = Vector3.zero; ac.lookWant = 0; rig.cam.nearClipPlane = near0; rig.Release(.8f); ac.full.Stop(.6f); fs.mood = Face.Mood.Wonder; p.control = true; waking = false; yield return new WaitForSeconds(.4f); if (outside && outside.on) outside.Woke(); else if (guide) guide.Comfort(); yield return new WaitForSeconds(5.6f); if (fs.mood == Face.Mood.Wonder) fs.mood = Face.Mood.Calm;
        }
        void LateUpdate()
        {
            if (Controls.Fake == null || Web) Fit(); Shader.SetGlobalFloat("_AFrame", Time.frameCount % 64); { var t = Time.time; var g = .35f + .5f * U.Noise(t * .11f, 3) + .3f * U.Noise(t * .37f, 7); Shader.SetGlobalVector("_AWind", new Vector4(.85f, .35f + .3f * U.Noise(t * .07f, 5), Mathf.Max(g, 0), 0)); } var p = Player.I; if (!p) return; { var q = p.transform.position; Shader.SetGlobalVector("_APlayer", new Vector4(q.x, q.y, q.z, .75f)); } var rig = CamRig.I;
            if (Controls.Fake == null && !Application.isFocused && Time.unscaledTime > 3) hints.Note("Click here to go on", .6f); else if (Web && !waking && p.control && Cursor.lockState == CursorLockMode.None && !Controls.PadInUse) hints.Note("Click to look around with the mouse", .6f);
            if (Controls.Spells && !waking && !SpellBook.IsOpen && !SpellBook.Holds && Player.I.control) SpellBook.Open(); if (SpellBook.IsOpen) return;
            if (Controls.Fake == null && !SpellBook.Holds) { if (Cursor.lockState == CursorLockMode.None && (Controls.CastDown || Controls.Aim || Controls.Move.sqrMagnitude > .1f)) Cursor.lockState = CursorLockMode.Locked; if (Controls.Pause) { if (Cursor.lockState == CursorLockMode.None && !Application.isEditor && !Web) Application.Quit(); Cursor.lockState = CursorLockMode.None; Cursor.visible = true; if (!Application.isEditor && !Web) hints.Note("Press Esc again to quit, or click to go on", 4); } else if (Cursor.lockState == CursorLockMode.Locked) Cursor.visible = false; }
            Look(tour ?? (Flight.On ? Flight.Far : rig.cam.transform.position.z), false); if (Web) Lamps(rig.cam.transform.position);
            // remember firm ground, and bring the student back after a fall, also from a ledge that has no way up
            var low = outside ? outside.Low(p.transform.position.z) : floor; lowT = p.transform.position.y < low ? lowT + Time.deltaTime : 0; safeT += Time.deltaTime; if (p.Firm && safeT > 1.5f && p.transform.position.y > low + 1) { safeT = 0; safe = next; safeYaw = nextYaw; next = p.transform.position; nextYaw = p.transform.eulerAngles.y; }      // one step back, or whoever still holds the key runs over the edge again
            if (p.transform.position.y < floor || lowT > .9f) { lowT = 0; hints.Black(1, 0); hints.Black(0, 1.1f); p.Teleport(safe + Vector3.up * .3f, safeYaw); rig.Behind(p.transform); }
            Steps(p);
        }
        void Steps(Player p)
        {
            if (waking || outside && outside.on) return; stepT += Time.deltaTime; var z = p.transform.position.z; if (!hints) return; void Next(string s, float hold = 0) { step++; stepT = 0; hints.Say(s, hold); }
            var pad = Controls.PadInUse;
            switch (step)
            {
                case 0: if (stepT > 1.2f) { hints.Title("The Forgotten Cave", 5); Next(pad ? "Left stick to walk, right stick to look around" : "W A S D to walk, mouse to look, Shift to run"); } break;
                case 1: if (stepT > 6 || p.Speed > 2) Next("Find the lantern lying near the crash"); break;
                case 2: if (gate && (gate.busy || gate.done)) step = 3; else if (!lantern || lantern.taken) Next(pad ? "Follow the crystals to the old gateway" : "F lights the lantern.  Follow the crystals to the old gateway", 9); break;
                case 3: if (gate && !gate.done && (guide ? guide.spoke : z > 15)) Next(pad ? "Hold the left trigger to aim at the fallen stones, then cast Restora" : "Hold the right mouse button to aim at the fallen stones, then click left to cast Restora"); else if (gate && gate.done) step = 5; break;
                case 4: if (gate.busy || gate.done) { hints.Say("", 0); step++; } break;
                case 5 when guide && !guide.leading: if (gate.done) { guide.Lead(1.2f); guide.Tell(Guide.Reply("I can't believe that worked.", 2.0f), new Guide.Line { words = "Your hands remember, even when you're afraid. Come.", time = 4.4f, mood = Face.Mood.Warm }); hints.Say("Follow the professor", 6); } break;
                case 5: if (gate.done && z > 30) { hints.Title("The Buried Passage", 5); Next("", 0); } break;
                case 6: if (z > 82) { hints.Title("The Cliff Garden", 5); Next("", 0); } break;
                case 7: if (!bridge) break; if (bridge.done) step = 9; else if (bridge.busy) step = 8; else { if (!riddle.asked && z > 100.5f && (!guide || guide.Told(bridgeStop) || (alone += Time.deltaTime) > 20)) { riddle.Ask(); stepT = 0; hints.Say(riddle.question + "\nGo to the stone you believe and touch it", 0); } if (!told && (riddle.busy || riddle.done) && Caster.Knows(Spell.Restora)) { told = true; hints.Say(pad ? "You have learned Restora. Aim at the broken bridge and cast" : "You have learned Restora. Aim at the broken bridge with the right mouse button, then click left", 0); } } break;
                case 8: if (bridge.busy || bridge.done) { hints.Say("", 0); step++; alone = 0; if (bridge.busy) StartCoroutine(Film()); } break;
                case 9: if (bridge.done && p.control) { Next("Cross the bridge", 6); if (guide) guide.Tell(Guide.Reply("It's holding. It's really holding!", 2.8f), new Guide.Line { words = "Stay close to me, and don't look down.", time = 2.9f, mood = Face.Mood.Warm }); } break;
                case 10: if (z > bridgeEnd) { hints.Title("The Hall Before the Academy", 5); Next("", 0); } break;
                case 11: if (!door) break; if (door.done) step = 13; else if (z > doorAt - 15.5f) { door.Ask(); Next(pad ? "The door is sealed. Aim at it and cast Restora" : "The door is sealed. Aim at it with the right mouse button, then click left to cast Restora"); } break;
                case 12: if (door.busy || door.done) { hints.Say("", 0); step++; } break;
                case 13: if (door.done) Next("The way is open", 6); break;
                case 14 when watcher && watcher.stage < 4: if (watcher.stage == 0 && z > doorAt + 3.1f) watcher.Begin(guide); calm = 0; break;
                case 14: if (!ending && (watcher ? (calm += Time.deltaTime) > 8.2f : z > endAt)) { ending = true; StartCoroutine(End(p)); } break;
            }
        }
        /// <summary>The bridge puts itself together, seen from the side.</summary>
        IEnumerator Film()
        {
            var rig = CamRig.I; for (var a = 0f; a < .9f; a += Time.deltaTime) yield return null; var b = bridge.transform.position; var p = Player.I; p.control = false; hints.Say("", 0);
            rig.Play(new CamRig.Shot(b + new Vector3(16.5f, 2.2f, 4.5f), b + new Vector3(-.5f, -.9f, 7.2f), b + new Vector3(20.5f, 4.6f, 11.5f), b + new Vector3(0, -.9f, 13), bridge.total - .2f, 50, 46)); while (bridge.busy) yield return null; for (var a = 0f; a < .9f; a += Time.deltaTime) yield return null; rig.Behind(p.transform); rig.yaw = 0; rig.Release(0); p.control = true;
        }
        /// <summary>The first chapter ends on the stairs that lead down; afterwards you may go on looking around.</summary>
        IEnumerator End(Player p)
        {
            var rig = CamRig.I; hints.Say("", 0); p.control = false;
            if (beneath)
            {
                Vector3 W(float x, float y, float z) => beneath.transform.TransformPoint(new Vector3(x, y, z)); if (watcher) rig.Play(new CamRig.Shot(W(.95f, 1.75f, 13.15f), W(-.1f, -1.7f, 20.5f), W(.70f, 1.05f, 14.3f), W(0, -1.3f, 20.6f), 8, 56, 48), 0); else rig.Play(new CamRig.Shot(W(1.0f, 1.95f, 11.7f), W(0, -1.6f, 20.5f), W(.8f, 1.45f, 12.5f), W(0, -1.1f, 20.5f), 8, 52, 46), 1.5f); for (var a = 0f; a < 1.5f; a += Time.deltaTime) yield return null;
                beneath.Stir(); p.face.mood = Face.Mood.Alert; for (var a = 0f; a < 1.4f; a += Time.deltaTime) yield return null; rig.Shake(.55f, 3.6f); for (var a = 0f; a < 3.9f; a += Time.deltaTime) yield return null;
            }
            hints.Black(1, 1.8f); for (var a = 0f; a < 2.4f; a += Time.deltaTime) yield return null; hints.Title("Discover What Lies Beneath", 5.5f); hints.Say("Chapter 2 begins", 6); Debug.Log("Reached: chapter2"); for (var a = 0f; a < 7.5f; a += Time.deltaTime) yield return null; if (beneath) beneath.Calm(); p.face.mood = Face.Mood.Calm; rig.Release(0); if (depths) { step = 15; ending = false; depths.Begin(); yield break; }
            if (watcher && guide) { var x = beneath.transform.TransformPoint(new Vector3(-1.9f, .02f, 6.3f)); guide.Place(x, x + Vector3.back * 4); guide.Free(); } p.Teleport(new Vector3(bridge ? bridge.transform.position.x : 0, p.transform.position.y + 3, doorAt - 5), 180); rig.Behind(p.transform); for (var a = 0f; a < .4f; a += Time.deltaTime) yield return null; hints.Black(0, 2); p.control = true; ending = false; step = 15;
        }
        /// <summary>Hands over the lantern at once (used by tests that start further on).</summary>
        public static void GiveLantern() { I.lantern.taken = true; I.lantern.gameObject.SetActive(false); Player.I.lantern.Give(true); }
        /// <summary>Mends the gateway at once and lets the professor lead (used by tests that start further on).</summary>
        public static void OpenGate() { var l = I; l.GiveLanternIfNone(); if (l.gate.isActiveAndEnabled) l.gate.Finish(); else l.gate.done = true; if (l.guide) { l.guide.spoke = true; } l.step = 5; }
        /// <summary>Everything up to the edge of the garden is behind us; the bridge still lies broken.</summary>
        public static void AtBridge() { OpenGate(); I.step = 6; if (I.guide) I.guide.Jump(I.bridgeStop); }
        /// <summary>The bridge stands and the professor waits at the sealed door.</summary>
        public static void AtDoor() { AtBridge(); Player.I.canCast = true; Player.I.caster.Learn(Spell.Restora); I.riddle.Finish(); I.bridge.Finish(); I.step = 10; if (I.guide) I.guide.Jump(I.doorStop); }
        /// <summary>The door is open as well.</summary>
        public static void AtEnd() { AtDoor(); I.door.Finish(); I.step = 13; }
        /// <summary>The creature is gone as well, and the ward turns.</summary>
        public static void AtCalm() { AtEnd(); I.step = 14; if (I.watcher) { I.watcher.Finish(); I.calm = -999; } }
        /// <summary>Out of the golden hall: the student and the professor come into the buried passage.</summary>
        public void Below() { OpenGate(); step = 5; stepT = 0; var p = Player.I; p.Teleport(new Vector3(.35f, .3f, 31.2f), 0); CamRig.I.Behind(p.transform); Here(); if (guide) guide.Jump(3); }
        public void GiveLanternIfNone() { if (lantern && !lantern.taken) GiveLantern(); }
        /// <summary>Sets light and air as they are at one place, without hiding anything (used for pictures in the editor).</summary>
        public void Preview(float at)
        {
            Color a = Color.black, b = Color.black, c = Color.black, ha = Color.clear, hb = Color.clear, hf = Color.clear; float sum = 0, r = 0, k = 0; foreach (var z in zones) { var w = Weight(z, at); k += z.skyBoost * w; z.look.weight = w; z.look.enabled = w > 0; a += z.sky * w; b += z.mid * w; c += z.ground * w; r += z.reflection * w; ha += z.heroA * w; hb += z.heroB * w; hf += z.heroF * w; sum += w; }
            if (sum < .001f) return; RenderSettings.ambientSkyColor = a / sum; RenderSettings.ambientEquatorColor = b / sum; RenderSettings.ambientGroundColor = c / sum; RenderSettings.reflectionIntensity = r / sum; Shader.SetGlobalColor("_AHeroA", ha / sum); Shader.SetGlobalColor("_AHeroB", hb / sum); Shader.SetGlobalColor("_AHeroF", hf / sum); Shader.SetGlobalFloat("_ASkyBoost", k / sum); if (sun) sun.enabled = Day(at);
        }
        /// <summary>Is there sunlight here? In the golden hall only once its front is broken.</summary>
        bool Day(float at) => at > sunFrom && at < deep || at < Outside.Door + 2 || at < Outside.To - 24 && outside && outside.frontBroken && outside.frontBroken.activeInHierarchy;
        static float Weight(Zone z, float at) => Mathf.Clamp01((at - z.from) / z.blend + .5f) * Mathf.Clamp01((z.to - at) / z.blend + .5f);
        void Look(float at, bool force)
        {
            Color a = Color.black, b = Color.black, c = Color.black, ha = Color.clear, hb = Color.clear, hf = Color.clear; float sum = 0, r = 0, k = 0, thick = 0;
            foreach (var z in zones)
            {
                var w = Weight(z, at); thick += z.haze * w; k += z.skyBoost * w; z.look.weight = w; z.look.enabled = w > 0; a += z.sky * w; b += z.mid * w; c += z.ground * w; r += z.reflection * w; ha += z.heroA * w; hb += z.heroB * w; hf += z.heroF * w; sum += w; var see = at > z.seeFrom && at < z.seeTo && (tour != null || !z.when || z.when.busy || z.when.done);
                if (see != z.shown || force) { z.shown = see; foreach (var q in z.parts) if (q) q.forceRenderingOff = !see; foreach (var l in z.lights) if (l) l.gameObject.SetActive(see); }
            }
            foreach (var v in veils) { var see = at > v.from && at < v.to; if (see == v.shown && !force) continue; v.shown = see; foreach (var q in v.parts) if (q) q.forceRenderingOff = !see; foreach (var l in v.lights) if (l) l.gameObject.SetActive(see); }
            var hand = Player.I ? Player.I.lantern : null; if (hand && hand.lamp) hand.lamp.shadows = at > 84 && at < deep || at < Outside.Door ? LightShadows.None : LightShadows.Soft;      // in daylight nobody can see them
            if (sum < .001f) return; RenderSettings.ambientSkyColor = a / sum; RenderSettings.ambientEquatorColor = b / sum; RenderSettings.ambientGroundColor = c / sum; RenderSettings.reflectionIntensity = r / sum; Shader.SetGlobalColor("_AHeroA", ha / sum); Shader.SetGlobalColor("_AHeroB", hb / sum); Shader.SetGlobalColor("_AHeroF", hf / sum); Shader.SetGlobalFloat("_ASkyBoost", k / sum); if (sun) sun.enabled = Day(at);
            if (Application.platform == RuntimePlatform.WebGLPlayer) { var day = at > deep ? 0 : at < Outside.To ? Mathf.InverseLerp(Outside.Door + 4, Outside.Door - 4, at) : Mathf.InverseLerp(sunFrom - 6, sunFrom + 6, at); if (Air.I) { Shader.SetGlobalVector("_AAir", Vector4.zero); return; } var air = b / sum * Mathf.Lerp(.55f, .9f, day); thick /= sum; air *= Mathf.Sqrt(thick); air.a = Mathf.Lerp(.014f, .0035f, day) * thick; Shader.SetGlobalVector("_AAir", air); }
        }
    }
}
