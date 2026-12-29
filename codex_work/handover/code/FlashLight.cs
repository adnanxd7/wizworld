using UnityEngine;

namespace Academy
{
    /// <summary>A short burst of light that fades out by itself.</summary>
    public class FlashLight : MonoBehaviour
    {
        internal static readonly System.Collections.Generic.Stack<FlashLight> Idle = new System.Collections.Generic.Stack<FlashLight>(); float power, time, t; Light l;
        static FlashLight New() { var g = new GameObject("flash"); g.SetActive(false); var f = g.AddComponent<FlashLight>(); f.l = g.AddComponent<Light>(); f.l.type = LightType.Point; return f; }
        public static void Make() => Idle.Push(New());
        public static void Show(Vector3 p, Color c, float power, float range, float time) { FlashLight f = null; while (Idle.Count > 0 && !f) f = Idle.Pop(); if (!f) f = New(); f.transform.position = p; f.l.color = c; f.l.range = range; f.l.intensity = power; f.power = power; f.time = time; f.t = 0; f.gameObject.SetActive(true); }
        void Update() { t += Time.deltaTime; var k = 1 - t / time; if (k <= 0) { gameObject.SetActive(false); Idle.Push(this); return; } l.intensity = power * k * k; }
    }
}
