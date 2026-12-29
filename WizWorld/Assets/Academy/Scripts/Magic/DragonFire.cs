using UnityEngine;

namespace Academy
{
    /// <summary>A stream of fire that keeps flying after it has left the mouth: flames, a white-hot start, sparks, and light on everything near.</summary>
    public class DragonFire : MonoBehaviour
    {
        public ParticleSystem flames, core, sparks; public Light[] lamps = new Light[0]; [Tooltip("Metres a second, seen from the mouth")] public float speed = 58; [System.NonSerialized] public float scale = 1;      // less than 1 for a fire in a room
        /// <summary>The film draws its own fire: on, mouth, direction, the dragon's speed, the fire's speed, time (below 0: gone), shield, how much of it is up.</summary>
        public static System.Action<bool, Vector3, Vector3, Vector3, float, float, Transform, float> Film;
        ParticleSystem.Particle[] buf = new ParticleSystem.Particle[1200]; float owed, glow; Vector3 lastMouth, lastDir; bool was; static readonly int FireAt = Shader.PropertyToID("_AFire");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() => Shader.SetGlobalVector(FireAt, Vector4.zero);
        void OnDisable() { Clear(); glow = 0; was = false; foreach (var l in lamps) if (l) l.intensity = 0; }
        public void Stop() { Film?.Invoke(false, default, Vector3.forward, default, 0, -1, null, 0); foreach (var p in new[] { flames, core, sparks }) if (p) p.Clear(); glow = 0; was = false; Clear(); foreach (var l in lamps) if (l) l.intensity = 0; }
        /// <summary>One step. 'carry' is the speed of the dragon itself; 'ball' is a shield that the fire has to flow around (radius 0: none).</summary>
        public void Tick(bool on, Vector3 mouth, Vector3 dir, Vector3 carry, float dt, Transform ball = null, float up = 0)
        {
            if (dt <= 0) return; var size = Mathf.Sqrt(scale); if (on)
            {
                if (!was) { lastMouth = mouth; lastDir = dir; owed = 0; } owed += dt * 260; var n = (int)owed; owed -= n; if (Film != null) n = Mathf.Min(n, 1); var side = Vector3.Cross(dir, Vector3.up).normalized; var top = Vector3.Cross(side, dir);
                for (var i = 0; i < n; i++)
                {
                    var u = (i + Random.value) / Mathf.Max(n, 1); var d = Vector3.Slerp(lastDir, dir, u); var o = Random.insideUnitCircle; var v = carry + d * (speed * Random.Range(.86f, 1.10f)) + (side * o.x + top * o.y) * (5.2f * scale); var at = Vector3.Lerp(lastMouth, mouth, u) + v * ((1 - u) * dt) + (side * o.x + top * o.y) * .25f;
                    if (Film == null) flames.Emit(new ParticleSystem.EmitParams { position = at, velocity = v, startSize = Random.Range(1.0f, 1.7f) * size, startLifetime = Random.Range(.75f, 1.25f) * scale, rotation = Random.value * 360, applyShapeToPosition = false }, 1);
                    if (i % 2 == 0 && Film == null) core.Emit(new ParticleSystem.EmitParams { position = at, velocity = carry + d * speed + (v - carry - d * speed) * .3f, startSize = Random.Range(.7f, 1.1f) * size, startLifetime = Random.Range(.25f, .42f) * size, rotation = Random.value * 360 }, 1);
                    if (i % 3 == 0) sparks.Emit(new ParticleSystem.EmitParams { position = at, velocity = v * .95f + Random.insideUnitSphere * (9 * size), startSize = Random.Range(.05f, .15f), startLifetime = Random.Range(.9f, 2.0f) }, 1);
                }
            }
            Film?.Invoke(on, mouth, dir, carry, speed, dt, ball, up); was = on; lastMouth = mouth; lastDir = dir; if (ball && up > .5f) Around(ball); glow = Mathf.MoveTowards(glow, on ? 1 : 0, dt * (on ? 5 : 2.2f)); var fl = .82f + .18f * Mathf.PerlinNoise(Time.time * 17, 3) + .12f * Mathf.Sin(Time.time * 43);
            for (var i = 0; i < lamps.Length; i++) if (lamps[i]) { lamps[i].transform.position = mouth + dir * ((4 + i * 13) * scale); lamps[i].intensity = glow * fl * scale * (i == 0 ? 130 : 330) * (ball && up > .5f ? .4f : 1); }
            var m = mouth + dir * 24; Shader.SetGlobalVector(FireAt, new Vector4(m.x, m.y, m.z, glow * fl));
        }
        void Around(Transform ball)
        {
            foreach (var p in new[] { flames, core, sparks })
            {
                var n = p.GetParticles(buf); for (var i = 0; i < n; i++) { var q = ball.InverseTransformPoint(buf[i].position); var r = q.magnitude; const float R = .56f; if (r > R || r < 1e-3f) continue; var nl = q / r; buf[i].position = ball.TransformPoint(nl * R); var nw = ball.InverseTransformVector(nl); nw = new Vector3(nl.x / ball.lossyScale.x, nl.y / ball.lossyScale.y, nl.z / ball.lossyScale.z); nw = (ball.rotation * nw).normalized; var v = buf[i].velocity; var into = Vector3.Dot(v, nw); if (into < 0) buf[i].velocity = v - nw * into * 1.08f; }
                p.SetParticles(buf, n);
            }
        }
    }
}
