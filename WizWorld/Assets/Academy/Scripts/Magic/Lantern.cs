using System;
using UnityEngine;

namespace Academy
{
    /// <summary>The brass lantern: carried in the left hand, it lights the cave and swings as you walk.</summary>
    [DefaultExecutionOrder(75)]
    public class Lantern : MonoBehaviour
    {
        public bool owned; public Light lamp; public Renderer flame; public Actor holder; public GameObject model; [NonSerialized] public bool lit; public float bright = 13; float k; MaterialPropertyBlock mp;
        void Awake() { mp = new MaterialPropertyBlock(); Show(owned && lit); }
        public void Give(bool light = true) { owned = true; Set(light); }
        public void Toggle() { Set(!lit); Sfx.Play(lit ? "lantern_on" : "lantern_off", transform.position, .6f); }
        public void Set(bool on)
        {
            lit = on; if (!holder) return; Show(owned);
            if (on) { holder.left.Max = .92f; holder.left.Play("q_Idle_Lantern_Loop_M", .45f, .4f, .8f); holder.fingersL.Play("q_Idle_Torch_Loop", .2f, .3f, 0, .1f); } else { holder.left.Stop(.5f); holder.fingersL.Stop(.4f); }
        }
        void Show(bool b) { if (model) model.SetActive(b); if (lamp) lamp.enabled = b; }
        void Update()
        {
            k = Mathf.MoveTowards(k, lit ? 1 : 0, Time.deltaTime * 2.5f); var t = Time.time; var f = 1 + .07f * U.Noise(t * 7, 1) + .05f * U.Noise(t * 17, 2); if (lamp) lamp.intensity = bright * k * f; if (model && !lit && k <= 0 && model.activeSelf) model.SetActive(false);
            if (flame) { mp.SetColor("_BaseColor", new Color(1, .58f, .20f) * (9 * k * f)); flame.SetPropertyBlock(mp); flame.transform.localScale = new Vector3(1, 1 + .16f * U.Noise(t * 8, 5), 1) * (.6f + .4f * k); }
            if (holder) holder.left.Max = Mathf.Lerp(holder.left.Max, Mathf.Abs(holder.speed) > 4.5f ? .55f : .92f, Time.deltaTime * 4);
        }
    }
}
