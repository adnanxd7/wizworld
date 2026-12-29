using System;
using UnityEngine;

namespace Academy
{
    /// <summary>One of the three treasures before the door. Each opens in its own way, and that is what they share.</summary>
    public class Relic : MonoBehaviour
    {
        public enum Kind { Iris, Buds, Cup } public Kind kind; public Transform[] parts = new Transform[0]; public Quaternion[] rest = new Quaternion[0]; public Transform fill; public Light glow; public float power = 3; [Tooltip("The same sign on the sealed door: it lights up once this has been understood")] public Renderer sign; [Tooltip("Which beam of light in the air belongs to it, or -1")] public int beam = -1; [Tooltip("Where the student stands, and the close look: from, at")] public Vector3 stand, eye, look; [Tooltip("The word, with its first letters marked")] public string word;
        [NonSerialized] public bool seen; float open, want; const float Time_ = 2.6f; Air.Shaft ray; MaterialPropertyBlock mp; static readonly int Colour = Shader.PropertyToID("_BaseColor");
        public Vector3 W(Vector3 v) => transform.TransformPoint(v);
        void Start() { if (beam >= 0 && Air.I) ray = Air.I.shafts[beam]; Set(0); }
        public void Open() { seen = true; want = 1; Sfx.Play(kind == Kind.Cup ? "drip" : kind == Kind.Iris ? "stone_set" : "cloth_step", W(look), .7f, kind == Kind.Iris ? 1.7f : 1.1f); }
        void Update() { if (open == want) return; open = Mathf.MoveTowards(open, want, Time.deltaTime / Time_); Set(open); }
        public void Set(float k)
        {
            open = k; var e = U.Ease(Mathf.Clamp01(k)); for (var i = 0; i < parts.Length; i++) parts[i].localRotation = rest[i] * (kind == Kind.Iris ? Quaternion.Euler(0, 0, Mathf.Lerp(31, 0, e)) : Quaternion.Euler(Mathf.Lerp(7, 74, U.Smooth(0, .55f, k - .06f * (i / 5 % 8))), 0, 0));
            if (fill) { var y = Mathf.Lerp(.150f, .238f, e); fill.localPosition = new Vector3(0, y, 0); var w = Mathf.Sqrt(1 - 100 * (.24f - y) * (.24f - y)); /* the inside of the goblet */ fill.localScale = new Vector3(w, 1, w); fill.gameObject.SetActive(e > .01f); } if (glow) glow.intensity = power * (.25f + .75f * e); if (ray != null) ray.power = e; if (sign) { mp ??= new MaterialPropertyBlock(); mp.SetColor(Colour, new Color(1, .72f, .30f) * Mathf.Lerp(.45f, 2.7f, e)); sign.SetPropertyBlock(mp); }
        }
    }
}
