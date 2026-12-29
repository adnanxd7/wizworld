using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>Every spoken line: who says it, the words on screen, the recording, and the mouth shapes over time.</summary>
    public class VoiceBank : ScriptableObject
    {
        [Serializable] public class Line { public string id, who, text; public AudioClip clip; public float length; public float[] times = new float[0]; public byte[] shapes = new byte[0]; }
        public List<Line> lines = new List<Line>(); Dictionary<string, Line> map; static VoiceBank bank;
        public Line Find(string id) { if (map == null) { map = new Dictionary<string, Line>(); foreach (var l in lines) map[l.id] = l; } return map.TryGetValue(id, out var v) ? v : null; }
        public static VoiceBank Get => bank ? bank : bank = Resources.Load<VoiceBank>("VoiceBank");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { bank = null; }
        void OnEnable() { map = null; }
    }
}
