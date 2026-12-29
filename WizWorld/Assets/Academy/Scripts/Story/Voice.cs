using UnityEngine;

namespace Academy
{
    /// <summary>Speaks a caption aloud when there is a recording of it: the sound comes from the speaker's head, the mouth follows, and music and effects step back.</summary>
    public class Voice : MonoBehaviour
    {
        static Voice me; AudioSource src; Face face; float duck = 1;
        /// <summary>1 when nobody speaks, lower while someone does.</summary>
        public static float Room => me ? me.duck : 1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { me = null; }
        public static float Say(string words)
        {
            if (!me) { me = new GameObject("Voice").AddComponent<Voice>(); me.src = me.gameObject.AddComponent<AudioSource>(); me.src.playOnAwake = false; me.src.dopplerLevel = 0; me.src.spatialBlend = .7f; me.src.minDistance = 5; me.src.maxDistance = 60; me.src.rolloffMode = AudioRolloffMode.Logarithmic; me.src.reverbZoneMix = .85f; me.src.priority = 0; }
            if (me.face) me.face.Hush(); me.src.Stop(); if (string.IsNullOrEmpty(words)) return 0; var bank = VoiceBank.Get; var l = bank ? bank.lines.Find(x => x.text == words) : null; if (l == null || !l.clip) { if (bank) Debug.Log("no recording: " + words); return 0; }
            var young = l.who == "Student"; var hall = l.who == "Hall"; me.src.spatialBlend = hall ? 0 : .7f; me.src.reverbZoneMix = hall ? 1.1f : .85f; me.face = hall ? null : Flight.On && Flight.I ? (young ? Flight.I.student : l.who == "Pell" && Flight.I.pell ? Flight.I.pell : Flight.I.teacher).GetComponentInChildren<Face>() : young ? (Player.I ? Player.I.face : null) : Level.I && Level.I.guide ? Level.I.guide.Look : null; me.Follow(); me.src.clip = l.clip; me.src.volume = Sfx.Volume; me.src.Play(); if (me.face) me.face.Say(l, me.src); return l.length;
        }
        void Follow() { if (face) transform.position = face.transform.position + Vector3.up * 1.6f; }
        void LateUpdate() { Follow(); var on = src.isPlaying; duck = Mathf.MoveTowards(duck, on ? .5f : 1, Time.deltaTime * (on ? 3 : 1.2f)); Sfx.Duck = Mathf.Lerp(.55f, 1, (duck - .5f) * 2); }
    }
}
