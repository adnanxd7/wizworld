using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>Everything you hear without looking at it: air, water, drops, far stones, the hum of crystals, echo and music.</summary>
    [DefaultExecutionOrder(160)]
    public class Ambience : MonoBehaviour
    {
        [Serializable] public class Water { public Vector3 centre; public Vector2 half; }
        public static Ambience I; public Water[] waters = new Water[0]; public Vector3[] crystals = new Vector3[0]; public Vector3[] path = new Vector3[0]; public Vector3 hole = new Vector3(-7.5f, 12, -12); public Work[] works = new Work[0]; public float music = 1; [Tooltip("Where the sea breaks on the rocks; only heard outside")] public Vector3 surf; [NonSerialized] public float battle; [Tooltip("From here on we are inside the old hall")] public float indoors = 2000; [Tooltip("And from here on in the deep cavern")] public float cavern = 5000;
        AudioSource cave, pass, garden, wind, sea, draught, lake, tuneA, tuneB, tuneP, tuneH, tuneC, tuneF; AudioReverbZone echo; float drip = 2, far = 14, duck = 1, musicIn; Work heard; bool mended; Transform ear;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { I = null; }
        void Awake() { I = this; }
        AudioSource Bed(string n, float pitch = 1) { var s = Sfx.Loop(n, gameObject, 1, false); if (s) { s.volume = 0; s.pitch = pitch; s.reverbZoneMix = 0; } return s; }
        AudioSource At(string n, Vector3 p, float near, float reach) { var g = new GameObject(n); g.transform.SetParent(transform); g.transform.position = p; var s = Sfx.Loop(n, g); if (s) { s.minDistance = near; s.maxDistance = reach; } return s; }
        void Start()
        {
            cave = Bed("loop_cave"); pass = Bed("loop_passage"); garden = Bed("loop_garden"); wind = Bed("loop_wind"); if (surf != Vector3.zero) sea = Bed("loop_surf"); tuneA = Bed("music_cave"); tuneB = Bed("music_garden"); tuneP = Bed("music_passage"); tuneH = Bed("music_hall"); tuneC = Bed("music_cavern"); tuneF = Bed("music_flight"); foreach (var s in new[] { tuneP, tuneH, tuneC }) if (s) s.time = 0; if (tuneA) tuneA.time = 0; if (tuneB) tuneB.time = 0; draught = At("loop_wind", hole, 7, 45); lake = At("loop_lake", Vector3.zero, 3.5f, 34); foreach (var c in crystals) { var s = At("crystal_hum", c, 1.2f, 10); if (s) s.rolloffMode = AudioRolloffMode.Linear; }
            echo = new GameObject("Echo").AddComponent<AudioReverbZone>(); echo.transform.SetParent(transform); echo.minDistance = 900; echo.maxDistance = 1000; echo.reverbPreset = AudioReverbPreset.User;
        }
        /// <summary>The music begins anew, after the opening film.</summary>
        public void Restart() { musicIn = 0; foreach (var s in new[] { tuneP, tuneH, tuneC }) if (s) s.time = 0; if (tuneA) tuneA.time = 0; if (tuneB) tuneB.time = 0; drip = 2; far = 14; }
        static float Part(float z, float a, float b, float blend = 6) => Mathf.Clamp01((z - a) / blend + .5f) * Mathf.Clamp01((b - z) / blend + .5f);
        static void Set(AudioSource s, float v) { if (s) s.volume = Mathf.MoveTowards(s.volume, v * Sfx.Volume, Time.unscaledDeltaTime * .5f); }
        /// <summary>The music of one stage: comes in softly, and starts from its beginning when you enter the place anew.</summary>
        static void Stage(AudioSource s, float v) { if (!s) return; if (v < .001f && s.volume < .001f) { s.time = 0; return; } s.volume = Mathf.MoveTowards(s.volume, v * Sfx.Volume, Time.unscaledDeltaTime * .16f); }
        public bool OnPath(Vector3 p) { for (var i = 0; i + 1 < path.Length; i++) { var a = path[i]; var e = path[i + 1] - a; e.y = 0; var d = p - a; d.y = 0; var t = Mathf.Clamp01(Vector3.Dot(d, e) / e.sqrMagnitude); if ((d - e * t).magnitude < path[i].y) return true; } return false; }
        void Update()
        {
            if (!ear) { var c = CamRig.I ? CamRig.I.cam : Camera.main; if (!c) return; ear = c.transform; } var p = ear.position; var z = p.z; var dt = Time.deltaTime; float a = Part(z, -300, 30) + Part(z, cavern, 9000), b = Part(z, 30, 79) + Part(z, indoors, cavern) + Part(z, Outside.Door, Outside.To), g = Part(z, 79, indoors, 9) + Part(z, Outside.From - 99, Outside.Door); if (Flight.On) { a = b = g = 0; musicIn = 0; }
            Set(cave, .46f * a); Set(pass, .55f * b); Set(garden, .50f * g); Set(wind, .16f * g * (1 + .8f * Shader.GetGlobalVector("_AWind").z)); Set(sea, (.40f + .16f * U.Noise(Time.time * .13f, 9)) * g * Mathf.InverseLerp(46, 14, p.x < surf.x ? surf.x - p.x : 0) + .05f * b); musicIn = Mathf.MoveTowards(musicIn, 1, dt / 7); foreach (var w in works) if (w && w.busy && w != heard) { heard = w; mended = true; var sp = w.GetComponent<SpellTarget>(); Sfx.Play("mend_rumble", sp ? sp.Point : w.transform.position + Vector3.up); } duck = Mathf.MoveTowards(duck, 1, mended ? dt / 14 : dt); var m = music * musicIn * duck * duck;
            var own = Flight.On ? 0 : 1 - battle; if (tuneF) { if (battle > 0 && tuneF.volume < .001f) tuneF.time = Mathf.Min(78, tuneF.clip.length * .6f); tuneF.volume = Mathf.MoveTowards(tuneF.volume, battle * .85f * Sfx.Volume, Time.unscaledDeltaTime * (battle > 0 ? 1.2f : 2)); } Stage(tuneA, m * .46f * own * Part(z, -300, 30)); Stage(tuneP, m * .46f * own * Part(z, 30, 79)); Stage(tuneH, m * .50f * own * (Part(z, indoors, cavern) + Part(z, Outside.Door, Outside.To))); Stage(tuneC, m * .50f * own * Part(z, cavern, 9000)); Set(tuneB, m * .50f * g); if (tuneB && g < .02f && tuneB.volume < .001f) tuneB.time = 0;
            // the nearest edge of water is where it laps
            var best = 1e9f; foreach (var w in waters) { var q = new Vector3(Mathf.Clamp(p.x, w.centre.x - w.half.x, w.centre.x + w.half.x), w.centre.y, Mathf.Clamp(p.z, w.centre.z - w.half.y, w.centre.z + w.half.y)); var d = (q - p).sqrMagnitude; if (d < best && lake) { best = d; lake.transform.position = q; } }
            if ((drip -= dt) < 0) { drip = UnityEngine.Random.Range(1.1f, 4.2f) / Mathf.Max(a + b * .35f, .15f); if (a + b > .2f) { var r = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(4f, 13f); Sfx.Play("drip", p + new Vector3(r.x, UnityEngine.Random.Range(-1.5f, 1f), r.y), UnityEngine.Random.Range(.35f, .9f) * Mathf.Max(a, b * .5f)); } }
            if ((far -= dt) < 0) { far = UnityEngine.Random.Range(22f, 48f); if (a + b > .3f) { var r = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(14f, 24f); Sfx.Play("stone_fall", p + new Vector3(r.x, 3, r.y), .5f, .8f); } }
            float L(float x, float y, float w) => (x * a + y * b + w * g) / Mathf.Max(a + b + g, .01f); echo.transform.position = p; echo.room = (int)L(-1000, -900, -6500); echo.roomHF = (int)L(-700, -450, -2000); echo.decayTime = L(3.6f, 2.3f, .6f); echo.decayHFRatio = L(.62f, .78f, .5f); echo.reflections = (int)L(-1100, -650, -8000); echo.reflectionsDelay = L(.025f, .012f, .02f); echo.reverb = (int)L(-150, 0, -8000); echo.reverbDelay = L(.035f, .018f, .02f);
        }
    }
}
