using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>A cluster of crystals that has gone dark. Restora brings its light back.</summary>
    [RequireComponent(typeof(SpellTarget))]
    public class Kindle : Work
    {
        public Renderer[] gems = new Renderer[0]; public Light lamp; public float dim = .06f, bright = 1.5f; float power, v; MaterialPropertyBlock mp; SpellTarget target; static readonly int Power = Shader.PropertyToID("_Power");
        void Awake() { mp = new MaterialPropertyBlock(); target = GetComponent<SpellTarget>(); target.ready = false; target.allowed = () => !busy && !done; target.finished = () => done; target.struck = () => { if (!busy && !done) StartCoroutine(Wake()); }; if (lamp) power = lamp.intensity; Set(0); }
        public void Ready() { if (!done) target.ready = true; }
        void Set(float k) { v = k; mp.SetFloat(Power, Mathf.Lerp(dim, bright, k)); foreach (var g in gems) if (g) g.SetPropertyBlock(mp); if (lamp) lamp.intensity = power * k; }
        IEnumerator Wake()
        {
            busy = true; Fx.Sparkle(target.Point, Caster.Tint(Spell.Restora), 1.8f); Sfx.Play("shield_up", target.Point, .7f, 1.25f);
            for (var t = 0f; t < 1; t += Time.deltaTime / 1.9f) { Set(U.Ease(t) * (1 + .5f * Mathf.Sin(t * Mathf.PI))); yield return null; }
            Set(1); done = true; busy = false; target.ready = false;
        }
        public void Finish() { StopAllCoroutines(); Set(1); done = true; busy = false; target.ready = false; }
    }
}
