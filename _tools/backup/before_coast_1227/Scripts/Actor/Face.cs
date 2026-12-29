using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>Talking, blinking, looking and feeling, using the face shapes that came with the characters.</summary>
    [DefaultExecutionOrder(60)]
    public class Face : MonoBehaviour
    {
        public enum Mood { Calm, Worried, Warm, Alert, Stern, Pain, Wonder, Asleep, Fear }
        [NonSerialized] public Mood mood; [NonSerialized] public float moodAmount = 1;
        SkinnedMeshRenderer smr; Actor actor; Transform jaw; Quaternion jaw0, eL0, eR0; readonly Dictionary<string, int> ix = new Dictionary<string, int>(); float[] now, want; float blinkAt = 2, blinkT = 9; float closed; Vector2 dart; float dartAt;
        VoiceBank.Line line; AudioSource src; float started; int k;
        static readonly string[] V = { "AA_VI_01", "AA_VI_07", "AA_VI_11", "AA_VI_10", "AA_VI_13", "AA_VI_14", "AA_VI_02", "AA_VI_08" };
        void Awake()
        {
            actor = GetComponent<Actor>(); foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.sharedMesh.blendShapeCount > 10) smr = r; var m = smr.sharedMesh; now = new float[m.blendShapeCount]; want = new float[m.blendShapeCount];
            for (var i = 0; i < m.blendShapeCount; i++) { var n = m.GetBlendShapeName(i); if (n.Contains(".")) n = n.Substring(n.LastIndexOf('.') + 1); ix[n] = i; if (n.StartsWith("AA_VI_")) ix[n.Substring(0, 8)] = i; else if (n.StartsWith("AK_")) ix[n.Substring(6)] = i; }
            var an = GetComponentInChildren<Animator>(); jaw = an.GetBoneTransform(HumanBodyBones.Jaw); jaw0 = jaw.localRotation; eL0 = an.GetBoneTransform(HumanBodyBones.LeftEye).localRotation; eR0 = an.GetBoneTransform(HumanBodyBones.RightEye).localRotation;
        }
        public void Say(VoiceBank.Line l, AudioSource s) { line = l; src = s; k = 0; started = Time.time; }
        public void Hush() { line = null; }
        public bool Talking => line != null;
        void Add(string n, float v) { if (ix.TryGetValue(n, out var i)) want[i] = Mathf.Max(want[i], v); }
        void Both(string n, float v) { Add(n + "Left", v); Add(n + "Right", v); }

        void LateUpdate()
        {
            var dt = Time.deltaTime; if (dt <= 0) return; Array.Clear(want, 0, want.Length); var a = moodAmount;
            switch (mood)
            {
                case Mood.Worried: Add("BrowInnerUp", .7f * a); Both("MouthFrown", .22f * a); Both("BrowDown", .12f * a); break;
                case Mood.Warm: Both("MouthSmile", .38f * a); Both("CheekSquint", .3f * a); Add("BrowInnerUp", .15f * a); break;
                case Mood.Alert: Both("EyeWide", .55f * a); Both("BrowOuterUp", .4f * a); Add("BrowInnerUp", .35f * a); break;
                case Mood.Stern: Both("BrowDown", .6f * a); Both("MouthPress", .3f * a); Both("EyeSquint", .2f * a); break;
                case Mood.Pain: Both("BrowDown", .7f * a); Both("EyeSquint", .65f * a); Both("NoseSneer", .3f * a); Both("MouthStretch", .3f * a); break;
                case Mood.Fear: Both("EyeWide", .85f * a); Add("BrowInnerUp", .95f * a); Both("BrowOuterUp", .25f * a); Both("MouthStretch", .45f * a); Both("MouthFrown", .25f * a); Add("JawOpen", (.10f + .05f * Mathf.PerlinNoise(Time.time * 6, 7)) * a); break;
                case Mood.Wonder: Both("EyeWide", .38f * a); Add("BrowInnerUp", .45f * a); Both("BrowOuterUp", .35f * a); Both("MouthSmile", .14f * a); Add("JawOpen", .06f * a); break;
            }
            if (line != null)
            {
                var t = src && src.isPlaying && src.clip ? src.time : Time.time - started; while (k + 1 < line.times.Length && line.times[k + 1] <= t) k++;
                if (t > line.length + .1f) line = null;
                else
                {
                    var s = line.times.Length > 0 ? line.shapes[k] : 8; var u = .85f;
                    switch (s) { case 0: Add(V[0], 1); break; case 1: Add(V[1], .55f * u); Add("AA_VI_12", .32f * u); break; case 2: Add(V[2], .75f * u); Add(V[3], .12f); break; case 3: Add(V[3], .95f * u); break; case 4: Add(V[4], .8f * u); break; case 5: Add(V[5], .95f * u); break; case 6: Add(V[6], .95f); break; case 7: Add(V[7], .7f * u); Add(V[3], .22f); break; }
                    var beat = Mathf.PerlinNoise(t * 1.6f, 3.1f); Both("BrowOuterUp", Mathf.Clamp01(beat - .55f) * 1.1f); Add("BrowInnerUp", Mathf.Clamp01(beat - .5f) * .7f);
                }
            }
            // blinking
            blinkAt -= dt; if (blinkAt <= 0) { blinkT = 0; blinkAt = UnityEngine.Random.value < .15f ? .3f : UnityEngine.Random.Range(2.2f, 5.5f); }
            blinkT += dt; var b = blinkT < .07f ? blinkT / .07f : blinkT < .10f ? 1 : Mathf.Clamp01(1 - (blinkT - .10f) / .11f); if (mood == Mood.Asleep) closed = 1; else closed = Mathf.MoveTowards(closed, 0, dt * 1.4f); b = Mathf.Max(b, U.Ease(closed)); Both("EyeBlink", mood == Mood.Alert || mood == Mood.Fear ? b : Mathf.Max(b, .13f));
            // eyes: small darts, and lids that follow the gaze
            dartAt -= dt; if (dartAt <= 0) { dartAt = UnityEngine.Random.Range(.4f, 1.9f); dart = new Vector2(UnityEngine.Random.Range(-2.2f, 2.2f), UnityEngine.Random.Range(-1.4f, 1.4f)); }
            var e = (actor ? actor.EyeTurn : Vector2.zero) + dart; if (e.y < 0) Both("EyeLookDown", Mathf.Clamp01(-e.y / 22)); else Both("EyeLookUp", Mathf.Clamp01(e.y / 22));
            for (var i = 0; i < now.Length; i++) { var fast = want[i] > now[i] ? 26f : 19f; now[i] = U.Damp(now[i], want[i], fast, dt); }
            var bl = ix["EyeBlinkLeft"]; now[bl] = Mathf.Max(b, now[bl]); bl = ix["EyeBlinkRight"]; now[bl] = Mathf.Max(b, now[bl]);
            for (var i = 0; i < now.Length; i++) smr.SetBlendShapeWeight(i, now[i] * 100);
            jaw.localRotation = jaw0; if (!actor) return; var h = actor.head; var up = transform.up; var right = Vector3.Cross(up, FaceForward).normalized;
            void Eye(Transform t, Quaternion r0) { t.localRotation = r0; t.rotation = Quaternion.AngleAxis(e.x, up) * Quaternion.AngleAxis(-e.y, right) * t.rotation; }
            Eye(actor.EyeL, eL0); Eye(actor.EyeR, eR0);
        }
        Vector3 FaceForward => Vector3.Cross(actor.EyeR.position - actor.EyeL.position, transform.up).normalized;
    }
}
