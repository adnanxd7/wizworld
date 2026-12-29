using UnityEngine;

namespace Academy
{
    /// <summary>What lives along the coast: gulls that glide in circles over the inlet, and the voice of the waterfall.</summary>
    public class CoastLife : MonoBehaviour
    {
        [System.Serializable] public class Gull { public Transform bird, left, right; public Vector3 centre; public Vector2 round; public float speed, phase; }
        public Gull[] gulls = new Gull[0]; public Transform fall; AudioSource voice; float cry = 9;
        void Start() { if (fall) { voice = Sfx.Loop("loop_fall", fall.gameObject, 1); if (voice) { voice.minDistance = 9; voice.maxDistance = 90; voice.reverbZoneMix = 0; } } }
        void Update()
        {
            var t = Time.time; foreach (var g in gulls)
            {
                var a = t * g.speed + g.phase; Vector3 At(float q) => g.centre + new Vector3(Mathf.Cos(q) * g.round.x, 1.6f * Mathf.Sin(q * .7f + g.phase), Mathf.Sin(q) * g.round.y); var p = At(a); var d = At(a + .02f * Mathf.Sign(g.speed)) - p; g.bird.localPosition = p; g.bird.localRotation = Quaternion.LookRotation(d) * Quaternion.Euler(0, 0, 22 * Mathf.Sign(g.speed));
                var beat = Mathf.Clamp01(Mathf.Sin(t * .42f + g.phase * 3) * 3 - .6f); var f = Mathf.Sin(t * 9.5f + g.phase * 5) * 30 * beat + 9; g.left.localRotation = Quaternion.Euler(0, 0, f); g.right.localRotation = Quaternion.Euler(0, 0, f);
            }
            if ((cry -= Time.deltaTime) > 0 || gulls.Length == 0 || Flight.On) return; cry = Random.Range(14f, 30f); var who = gulls[Random.Range(0, gulls.Length)].bird.position; if (CamRig.I && (CamRig.I.cam.transform.position - who).magnitude < 90) Sfx.Play("birds", who, .5f, Random.Range(.92f, 1.05f));
        }
    }
}
