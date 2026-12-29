using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    public class Sfx : MonoBehaviour
    {
        static Sfx me; static SfxBank bank; readonly List<AudioSource> pool = new List<AudioSource>(); readonly Dictionary<string, int> last = new Dictionary<string, int>(); static HashSet<string> missing;
        public static float Volume = 1; public static float Duck = 1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { me = null; bank = null; missing = new HashSet<string>(); Duck = 1; }
        static Sfx Me { get { if (!me) { me = new GameObject("Sound").AddComponent<Sfx>(); DontDestroyOnLoad(me.gameObject); bank = Resources.Load<SfxBank>("SfxBank"); } return me; } }
        AudioSource Free() { foreach (var s in pool) if (!s.isPlaying) return s; if (pool.Count > 40) return pool[0]; var g = new GameObject("voice"); g.transform.SetParent(transform); var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.dopplerLevel = 0; pool.Add(a); return a; }
        static SfxBank.Entry Get(string n) { var m = Me; if (!bank) return null; var e = bank.Find(n); if (e == null && missing.Add(n)) Debug.Log("sound not in bank: " + n); return e; }
        static AudioClip Pick(SfxBank.Entry e) { var n = e.clips.Length; if (n == 0) return null; me.last.TryGetValue(e.name, out var l); var i = UnityEngine.Random.Range(0, n); if (n > 1 && i == l) i = (i + 1) % n; me.last[e.name] = i; return e.clips[i]; }
        /// <summary>A sound at a place in the world.</summary>
        public static AudioSource Play(string n, Vector3 p, float vol = 1, float pitch = 1)
        {
            var e = Get(n); if (e == null) return null; var s = me.Free(); s.transform.position = p; s.clip = Pick(e); s.volume = e.volume * vol * Volume * Duck; s.pitch = pitch * (1 + UnityEngine.Random.Range(-e.pitchSpread, e.pitchSpread)); s.spatialBlend = 1; s.minDistance = e.near; s.maxDistance = e.far; s.rolloffMode = AudioRolloffMode.Logarithmic; s.loop = false; s.reverbZoneMix = 1; s.Play(); return s;
        }
        /// <summary>A sound that is not in the world, such as a menu click.</summary>
        /// <summary>Unpacks these sounds now, so that they are there at once when needed.</summary>
        public static void Ready(params string[] names) { foreach (var n in names) { var e = Get(n); if (e != null) foreach (var c in e.clips) if (c && c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData(); } }
        public static AudioSource Flat(string n, float vol = 1, float pitch = 1) { var e = Get(n); if (e == null) return null; var s = me.Free(); s.clip = Pick(e); s.volume = e.volume * vol * Volume; s.pitch = pitch; s.spatialBlend = 0; s.loop = false; s.reverbZoneMix = 0; s.Play(); return s; }
        /// <summary>A sound that keeps going on an object until stopped.</summary>
        public static AudioSource Loop(string n, GameObject on, float vol = 1, bool world = true)
        {
            var e = Get(n); if (e == null) return null; var s = on.AddComponent<AudioSource>(); s.clip = Pick(e); s.volume = e.volume * vol * Volume; s.spatialBlend = world ? 1 : 0; s.minDistance = e.near; s.maxDistance = e.far; s.rolloffMode = AudioRolloffMode.Logarithmic; s.loop = true; s.dopplerLevel = 0; if (s.clip) { s.time = UnityEngine.Random.value * s.clip.length * .9f; s.Play(); } return s;
        }
    }
}
