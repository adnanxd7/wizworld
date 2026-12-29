using UnityEngine;

namespace Academy
{
    /// <summary>A candle's unsteady light.</summary>
    public class Flicker : MonoBehaviour
    {
        public float power = 2; Light l; float seed; void Awake() { l = GetComponent<Light>(); seed = transform.position.x * 3.1f + transform.position.z; } void Update() { l.intensity = power * (1 + .12f * U.Noise(Time.time * 5, seed) + .07f * U.Noise(Time.time * 13, seed + 4)); }
    }
}
