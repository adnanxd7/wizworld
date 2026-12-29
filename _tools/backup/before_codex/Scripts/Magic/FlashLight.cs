using UnityEngine;

namespace Academy
{
    /// <summary>A short burst of light that fades out by itself.</summary>
    public class FlashLight : MonoBehaviour { public float power, time; float t; Light l; void Update() { if (!l) l = GetComponent<Light>(); t += Time.deltaTime; var k = 1 - t / time; if (k <= 0) { Destroy(gameObject); return; } l.intensity = power * k * k; } }
}
