using System;
using UnityEngine;

namespace Academy
{
    /// <summary>The wand in a character's hand: light at the tip, and a trail when it moves in a spell.</summary>
    [DefaultExecutionOrder(80)]
    public class Wand : MonoBehaviour
    {
        public Transform tip; public Light glow; public TrailRenderer trail; public ParticleSystem sparks; public Renderer star; [NonSerialized] public Color colour = new Color(1, .72f, .32f); [NonSerialized] public float power;   // 0 to 1
        float shown; MaterialPropertyBlock mp; static readonly int C = Shader.PropertyToID("_BaseColor");
        void Awake() { mp = new MaterialPropertyBlock(); if (trail) trail.emitting = false; if (sparks) { var e = sparks.emission; e.enabled = false; } }
        void LateUpdate()
        {
            shown = U.Damp(shown, power, power > shown ? 14 : 5, Time.deltaTime); var f = shown * (1 + .12f * U.Noise(Time.time * 9, 3)); if (glow) { glow.enabled = shown > .01f; glow.color = colour; glow.intensity = f * 2.6f; }
            if (star) { star.enabled = shown > .02f; var cam = CamRig.I ? CamRig.I.cam : Camera.main; if (cam) star.transform.rotation = cam.transform.rotation * Quaternion.Euler(0, 0, Time.time * 40); star.transform.localScale = Vector3.one * (.05f + .15f * f); mp.SetColor(C, colour * (1.2f + 4.2f * f)); star.SetPropertyBlock(mp); }
            if (trail) { trail.emitting = shown > .25f; if (shown > .02f) { mp.SetColor(C, colour * 1.9f); trail.SetPropertyBlock(mp); } } if (sparks) { var e = sparks.emission; e.enabled = shown > .3f; var m = sparks.main; m.startColor = new ParticleSystem.MinMaxGradient(colour * 1.0f, Color.Lerp(colour, Color.white, .5f)); }
        }
    }
}
