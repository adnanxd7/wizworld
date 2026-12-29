using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy
{
    /// <summary>The over-the-shoulder camera, plus film shots for the story.</summary>
    [DefaultExecutionOrder(100)]
    public class CamRig : MonoBehaviour
    {
        public static CamRig I; [Tooltip("Soft background in talks and close looks")] public Volume lens; float soft, sharpAt = 3, stop = 2.8f; Vector3 seen; public Camera cam; public Transform target; public LayerMask solid = ~0;
        [NonSerialized] public float yaw, pitch = 8; [NonSerialized] public bool aim, sprint; [NonSerialized] public float speed01; /* height of a small jump that the view leaves out */ [NonSerialized] public float hop; [NonSerialized] public bool locked;
        [NonSerialized] public float distance = 3.0f, height = 1.52f, shoulder = .48f; [NonSerialized] public Vector3 focus; [NonSerialized] public float focusWeight;     // story can pull the view towards something
        /// <summary>While the story turns the view aside, the keys still mean this direction.</summary>
        [NonSerialized] public float? heading;
        float dist = 3, aimW, py, fov = 55, shakeA, shakeT, shakeD = 1; Vector3 pivot; bool first = true; Vector3 pos; Quaternion rot = Quaternion.identity;
        float mine = 9; Vector2 peek; Vector3 was; Shot shot; float shotT, blend, blendDur; Vector3 bp; Quaternion br; float bf;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { I = null; }
        /// <summary>For tests: look at the scene from another place without stopping play.</summary>
        [NonSerialized] public Vector3? spy; [NonSerialized] public Vector3 spyLook; [NonSerialized] public Transform spyOn; [NonSerialized] public float spyFov = 40;
        void Awake() { I = this; if (!cam) cam = GetComponentInChildren<Camera>(); }

        /// <summary>One film shot. Points are in world space, or relative to a moving thing.</summary>
        public class Shot
        {
            public Vector3 from, to, lookFrom, lookTo; public float time = 4, fovFrom = 40, fovTo = 40, roll, hand = .35f; public Transform on, lookOn; public bool ease = true; public Func<float, (Vector3 pos, Vector3 look)> path; public float focusDistance = -1, aperture = 5.6f, stick = .6f; public Vector3 up = Vector3.up; public bool still;       // still: the mouse does not turn the view
                  // stick: how far the picture leans along with what the camera is fixed to
            public Shot(Vector3 a, Vector3 la, float t = 4, float f = 40) { from = to = a; lookFrom = lookTo = la; time = t; fovFrom = fovTo = f; }
            public Shot(Vector3 a, Vector3 la, Vector3 b, Vector3 lb, float t = 4, float f = 40, float f2 = -1) { from = a; to = b; lookFrom = la; lookTo = lb; time = t; fovFrom = f; fovTo = f2 < 0 ? f : f2; }
        }
        public bool InShot => shot != null; public Shot Current => shot; public float ShotTime => shotT;
        /// <summary>Starts a film shot. A blend of 0 is a cut.</summary>
        public void Play(Shot s, float blendIn = 0) { if (blendIn > 0) StartBlend(blendIn); else blend = 0; shot = s; shotT = 0; }
        public void Release(float blendOut = 1.2f) { if (shot == null) return; if (blendOut > 0) StartBlend(blendOut); else blend = 0; shot = null; }
        void StartBlend(float d) { bp = pos; br = rot; bf = fov; blend = 1; blendDur = d; }
        public void Shake(float amount, float time) { if (amount > shakeA * Mathf.Clamp01(1 - shakeT / shakeD)) { shakeA = amount; shakeT = 0; shakeD = time; } }
        public void Behind(Transform t, float p = 8) { target = t; yaw = t.eulerAngles.y; pitch = p; first = true; }
        public Vector3 Forward => Quaternion.Euler(pitch, yaw, 0) * Vector3.forward;

        void LateUpdate()
        {
            var dt = Time.deltaTime; if (!cam) return; if (!locked && shot == null && Time.timeScale > 0) { var l = Controls.Look; mine = l.sqrMagnitude > .0004f ? 1.6f : mine - dt; if (mine < .6f && !aim && focusWeight < .01f && Controls.Fake == null && target) { var v = (target.position - was) / Mathf.Max(dt, 1e-4f); v.y = 0; if (v.magnitude > 1 && v.magnitude < 12) { var d = Mathf.DeltaAngle(yaw, U.Yaw(v)); if (Mathf.Abs(d) < 135) yaw += Mathf.Sin(d * Mathf.Deg2Rad) * 48 * Mathf.Clamp01((.6f - mine) * 1.5f) * dt; } } var slow = Mathf.Lerp(1, .62f, aimW); yaw += l.x * slow; pitch = Mathf.Clamp(pitch - l.y * slow, -38, 62); }
            if (heading != null && (shot != null || focusWeight < .01f && (mine > 1.5f || Mathf.Abs(Mathf.DeltaAngle(yaw, heading.Value)) < 8))) heading = null;
            if (target) was = target.position; if (shot != null && shot.still) peek = Vector2.zero; else if (shot != null) { var l = Controls.Look * .35f; peek.x = Mathf.Clamp(peek.x + l.x, -13, 13); peek.y = Mathf.Clamp(peek.y - l.y, -8, 8); if (l.sqrMagnitude < .0004f) peek = Vector2.Lerp(peek, Vector2.zero, 1 - Mathf.Exp(-.8f * dt)); } else peek = Vector2.Lerp(peek, Vector2.zero, 1 - Mathf.Exp(-6 * dt)); Vector3 p; Quaternion r; float f; Follow(dt, out p, out r, out f);
            if (shot != null) { shotT += dt; Film(shot, shotT, out p, out r, out f); r *= Quaternion.Euler(peek.y, peek.x, 0); }
            if (blend > 0) { blend = Mathf.Max(0, blend - dt / blendDur); var k = U.Ease(blend); p = Vector3.Lerp(p, bp, k); r = Quaternion.Slerp(r, br, k); f = Mathf.Lerp(f, bf, k); }
            pos = p; rot = r; fov = f; var t = Time.time; var a = shot != null ? shot.hand : .10f + .10f * speed01; var off = new Vector3(U.Noise(t * .55f, 1), U.Noise(t * .5f, 2), 0) * a * .035f; var tilt = Quaternion.Euler(U.Noise(t * .45f, 3) * a * .7f, U.Noise(t * .4f, 4) * a * .8f, U.Noise(t * .35f, 5) * a * .5f);
            shakeT += dt; var s = shakeA * Mathf.Clamp01(1 - shakeT / shakeD); s *= s > 0 ? Mathf.Clamp01(1 - shakeT / shakeD) : 0; if (s > .0005f) { off += new Vector3(U.Noise(t * 19, 6), U.Noise(t * 21, 7), U.Noise(t * 17, 8)) * s * .12f; tilt *= Quaternion.Euler(U.Noise(t * 20, 9) * s * 3.2f, U.Noise(t * 18, 10) * s * 3.2f, U.Noise(t * 16, 11) * s * 4); }
            cam.transform.SetPositionAndRotation(p + r * off, r * tilt); cam.fieldOfView = f; if (spy != null) { var o = spyOn ? spyOn : transform; var a0 = spyOn ? o.TransformPoint(spy.Value) : spy.Value; var l0 = spyOn ? o.TransformPoint(spyLook) : spyLook; cam.transform.SetPositionAndRotation(a0, Quaternion.LookRotation(l0 - a0)); cam.fieldOfView = spyFov; } Thin(); Soften(dt);
        }
        /// <summary>With a wall right behind the student the camera would look through the coat from inside: then the student is not drawn.</summary>
        void Thin() { var near = shot == null && blend <= 0 && spy == null && target && U.Flat(cam.transform.position - target.position).magnitude < (thin ? .76f : .66f); if (near == thin) return; thin = near; body ??= target.GetComponentsInChildren<Renderer>(true); foreach (var q in body) if (q) q.forceRenderingOff = near; }
        Renderer[] body; bool thin;
        /// <summary>The soft background of a real lens, in film shots with an open aperture (a number below 5). Slow graphics chips do without.</summary>
        void Soften(float dt)
        {
            if (!lens) return; var open = shot != null && shot.aperture < 5 && spy == null && !AirLight.Weak; if (open) { stop = shot.aperture; sharpAt = Mathf.Max(shot.focusDistance > 0 ? shot.focusDistance : Vector3.Distance(seen, cam.transform.position), .2f); }
            soft = blend <= 0 && shot != null ? open ? 1 : 0 : Mathf.MoveTowards(soft, open ? 1 : 0, dt * 2.5f); var on = soft > 0 || PlanarMirror.All; lens.weight = on ? 1 : 0; if (!on || !lens.profile.TryGet(out DepthOfField d)) return;
            d.focusDistance.value = sharpAt; d.focalLength.value = 12 / Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) * 1.15f; d.aperture.value = Mathf.Min(stop / Mathf.Max(soft * soft, .02f), 32);
        }
        void Film(Shot s, float t, out Vector3 p, out Quaternion r, out float f)
        {
            var u = Mathf.Clamp01(t / Mathf.Max(s.time, .01f)); if (s.ease) u = u * u * (3 - 2 * u) * .75f + u * .25f; Vector3 l; if (s.path != null) (p, l) = s.path(u); else { p = Vector3.Lerp(s.from, s.to, u); l = Vector3.Lerp(s.lookFrom, s.lookTo, u); }
            if (s.on) p = s.on.TransformPoint(p); if (s.lookOn) l = s.lookOn.TransformPoint(l); else if (s.on) l = s.on.TransformPoint(l); seen = l; r = Quaternion.LookRotation(l - p, s.on ? Vector3.Lerp(Vector3.up, s.on.up, s.stick) : s.up) * Quaternion.Euler(0, 0, s.roll); f = Mathf.Lerp(s.fovFrom, s.fovTo, u);
        }
        void Follow(float dt, out Vector3 p, out Quaternion r, out float f)
        {
            p = pos; r = rot; f = fov; if (!target) return; aimW = Mathf.MoveTowards(aimW, aim ? 1 : 0, dt * 4.2f); var w = U.Ease(aimW); var tp = target.position; if (first) { pivot = tp; py = tp.y; dist = distance; }
            py = U.Damp(py, tp.y - hop, 9, dt); pivot = U.Damp(pivot, tp, first ? 1000 : 22, dt); pivot.y = py; first = false;
            if (focusWeight > .001f && (mine < .4f || focusWeight >= 1)) { var d = focus - (pivot + Vector3.up * height); var k = 1 - Mathf.Exp(-2.4f * focusWeight * dt); yaw = Mathf.LerpAngle(yaw, U.Yaw(d), k); pitch = Mathf.Lerp(pitch, Mathf.Clamp(-Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg + 4, -30, 50), k); }
            r = Quaternion.Euler(pitch, yaw, 0); var top = pivot + Vector3.up * Mathf.Lerp(height, 1.56f, w); var flat = Quaternion.Euler(0, yaw, 0); var side = Mathf.Lerp(shoulder, .56f, w); var o = top + flat * Vector3.right * side;
            if (Physics.SphereCast(top, .17f, flat * Vector3.right, out var h, side, solid, QueryTriggerInteraction.Ignore)) o = top + flat * Vector3.right * Mathf.Max(h.distance - .02f, 0);
            var look = -(r * Vector3.forward); var wantD = Mathf.Lerp(distance + (sprint ? .35f : 0), 1.65f, w); if (pitch < 0) wantD *= Mathf.Lerp(1, .62f, -pitch / 38); var d2 = wantD; if (Physics.SphereCast(o, .18f, look, out h, wantD, solid, QueryTriggerInteraction.Ignore)) d2 = Mathf.Max(h.distance, .35f);
            dist = d2 < dist ? U.Damp(dist, d2, 30, dt) : U.Damp(dist, d2, 4, dt); p = o + look * dist; f = U.Damp(fov, Mathf.Lerp(sprint ? 61 : 56, 44, w), 6, dt); if (shot != null) f = Mathf.Lerp(56, 44, w);
        }
    }
}
