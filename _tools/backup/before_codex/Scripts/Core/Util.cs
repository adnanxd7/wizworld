using UnityEngine;

namespace Academy
{
    public static class U
    {
        public static float Damp(float a, float b, float rate, float dt) => Mathf.Lerp(a, b, 1 - Mathf.Exp(-rate * dt));
        public static Vector3 Damp(Vector3 a, Vector3 b, float rate, float dt) => Vector3.Lerp(a, b, 1 - Mathf.Exp(-rate * dt));
        public static Quaternion Damp(Quaternion a, Quaternion b, float rate, float dt) => Quaternion.Slerp(a, b, 1 - Mathf.Exp(-rate * dt));
        public static float DampAngle(float a, float b, float rate, float dt) => Mathf.LerpAngle(a, b, 1 - Mathf.Exp(-rate * dt));
        public static float Smooth(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        public static float Ease(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }
        public static float EaseOut(float x) { x = 1 - Mathf.Clamp01(x); return 1 - x * x * x; }
        public static float EaseIn(float x) { x = Mathf.Clamp01(x); return x * x * x; }
        public static float Noise(float t, float seed) => (Mathf.PerlinNoise(t, seed * 17.31f + .5f) - .5f) * 2;
        public static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        public static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
        public static Vector3 Dir(float yaw, float pitch = 0) => Quaternion.Euler(-pitch, yaw, 0) * Vector3.forward;
        public static Transform Deep(this Transform t, string name) { if (t.name == name) return t; foreach (Transform c in t) { var r = c.Deep(name); if (r) return r; } return null; }
        public static T Need<T>(this GameObject g) where T : Component { var c = g.GetComponent<T>(); return c ? c : g.AddComponent<T>(); }
        public static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t) { var s = 1 - t; return a * (s * s * s) + b * (3 * s * s * t) + c * (3 * s * t * t) + d * (t * t * t); }
        public static Vector3 Spline(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t) => .5f * (2 * p1 + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t * t * t);
    }

    public static class Ik
    {
        /// <summary>Bends a two-part limb so its end reaches the target. The pole says which way the elbow or knee points.</summary>
        public static void TwoBone(Transform a, Transform b, Transform c, Vector3 target, Vector3 pole, float w)
        {
            if (w <= .001f) return;
            Vector3 pa = a.position, pb = b.position, pc = c.position; target = Vector3.Lerp(pc, target, w);
            float ab = (pb - pa).magnitude, bc = (pc - pb).magnitude; var d = target - pa; var at = Mathf.Clamp(d.magnitude, Mathf.Abs(ab - bc) + .002f, (ab + bc) * .9985f); d.Normalize();
            var pd = pole - pa; pd -= d * Vector3.Dot(pd, d); if (pd.sqrMagnitude < 1e-6f) pd = Vector3.Cross(d, Vector3.right); pd.Normalize();
            var cos = Mathf.Clamp((ab * ab + at * at - bc * bc) / (2 * ab * at), -1, 1); var mid = pa + d * (ab * cos) + pd * (ab * Mathf.Sqrt(1 - cos * cos)); var end = pa + d * at;
            var n0 = Vector3.Cross(pb - pa, pc - pb); var n1 = Vector3.Cross(mid - pa, end - mid);
            if (n0.sqrMagnitude > 1e-6f && n1.sqrMagnitude > 1e-6f)
            {
                a.rotation = Quaternion.LookRotation(mid - pa, n1) * Quaternion.Inverse(Quaternion.LookRotation(pb - pa, n0)) * a.rotation;
                n0 = Vector3.Cross(b.position - a.position, c.position - b.position); b.rotation = Quaternion.LookRotation(end - b.position, n1) * Quaternion.Inverse(Quaternion.LookRotation(c.position - b.position, n0.sqrMagnitude > 1e-8f ? n0 : n1)) * b.rotation;
            }
            else { a.rotation = Quaternion.FromToRotation(pb - pa, mid - pa) * a.rotation; b.rotation = Quaternion.FromToRotation(c.position - b.position, end - b.position) * b.rotation; }
        }
    }
}
