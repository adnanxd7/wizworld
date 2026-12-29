using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>All sound effects by name. Each name can have several recordings, picked at random.</summary>
    public class SfxBank : ScriptableObject
    {
        [Serializable] public class Entry { public string name; public AudioClip[] clips; public float volume = 1, pitchSpread = .06f, near = 2.5f, far = 40; }
        public List<Entry> entries = new List<Entry>(); Dictionary<string, Entry> map;
        public Entry Find(string n) { if (map == null) { map = new Dictionary<string, Entry>(); foreach (var e in entries) map[e.name] = e; } return map.TryGetValue(n, out var v) ? v : null; }
        void OnEnable() { map = null; }
    }
}
