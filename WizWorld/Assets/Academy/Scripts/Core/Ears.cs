using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>Records what the listener hears, for checking the mix without playing it out loud.</summary>
    public class Ears : MonoBehaviour
    {
        public static readonly List<float> Heard = new List<float>(); public static int Channels = 2, Limit; public static bool On;
        void OnAudioFilterRead(float[] d, int ch) { if (!On) return; lock (Heard) { Channels = ch; if (Heard.Count < Limit) Heard.AddRange(d); else On = false; } }
    }
}
