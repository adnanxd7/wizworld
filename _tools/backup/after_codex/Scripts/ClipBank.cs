using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>Every movement in the game, with the numbers needed to blend steps without sliding feet.</summary>
    public class ClipBank : ScriptableObject
    {
        [Serializable] public class Entry { public string name; public AnimationClip clip; public float speed; public float phase; public bool loop; }
        public List<Entry> items = new List<Entry>();
        public AvatarMask upper, rightArm, leftArm, rightFingers, leftFingers;
        Dictionary<string, Entry> map;
        public Entry this[string n] { get { if (map == null) { map = new Dictionary<string, Entry>(); foreach (var i in items) map[i.name] = i; } return map.TryGetValue(n, out var v) ? v : null; } }
        static ClipBank bank;
        public static ClipBank Get => bank ? bank : bank = Resources.Load<ClipBank>("ClipBank");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { bank = null; }
        void OnEnable() { map = null; }
    }
}
