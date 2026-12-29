using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>A heavy stone creature on four legs. Nothing is recorded: it plants its paws, shifts its weight over them, breathes, looks and strikes.</summary>
    [DefaultExecutionOrder(60)]
    public class Prowler : MonoBehaviour
    {
        [Tooltip("The floor it walks on: level up to 'top', then stairs that lead down, measured in this frame")] public Transform frame; public float top = 13.51f, run = .40f, rise = .165f; public int steps = 20;
        public Renderer skin; [Tooltip("Which of its materials glows")] public int glowing; public Transform[] eyes = new Transform[0]; public Light fire; public float glow = .5f, firePower = 6;
        // ---- set by the scene
        [NonSerialized] public Vector3 look; [NonSerialized] public float speed, fury, jaw, crouch, low, rear, lids, sink; [NonSerialized] public bool striking;
        class Leg { public Transform a, b, c; public Vector3 home, end, at, from; public float t = -1, side; public bool front; public Leg pair; }
        Transform root, sp, chest, n0, n1, head, jawB; readonly Transform[] tail = new Transform[5]; readonly Leg[] legs = new Leg[4]; Vector3 rRoot; float s = 1, y, pit, breath, jawN, crouchN, furyN, lowN, rearN, lidN, sway, roll, lookY, lookP, turnLag, sinceStep; MaterialPropertyBlock mp; Camera cam;
        float shift, hop, reachW; Vector3 reachL, reachR; bool leaping, ready; static readonly int Glow = Shader.PropertyToID("_Glow");
        public Vector3 Head => head ? head.position : transform.position; public Vector3 Mouth => head ? head.TransformPoint(new Vector3(0, -.12f, .55f)) : transform.position;

        void Awake() { Find(); }
        void Find()
        {
            if (ready) return; ready = true; mp = new MaterialPropertyBlock(); Transform B(string n) => transform.Deep(n); Vector3 R(Transform t) => transform.InverseTransformPoint(t.position); root = B("root"); sp = B("spine1"); chest = B("chest"); n0 = B("neck0"); n1 = B("neck1"); head = B("head"); jawB = B("jaw"); for (var i = 0; i < 5; i++) tail[i] = B("tail" + i); rRoot = R(root);
            Leg L(string a, string b, string c, Vector3 paw, bool front) { var l = new Leg { a = B(a), b = B(b), c = B(c), front = front, side = Mathf.Sign(paw.x), home = new Vector3(paw.x, 0, paw.z) }; l.end = paw - R(l.c); return l; }
            legs[0] = L("armL", "foreL", "handL", new Vector3(-.54f, .09f, 1.10f), true); legs[1] = L("armR", "foreR", "handR", new Vector3(.54f, .09f, 1.10f), true); legs[2] = L("thighL", "shinL", "footL", new Vector3(-.44f, .09f, -1.14f), false); legs[3] = L("thighR", "shinR", "footR", new Vector3(.44f, .09f, -1.14f), false); legs[0].pair = legs[1]; legs[1].pair = legs[0]; legs[2].pair = legs[3]; legs[3].pair = legs[2];
        }
        /// <summary>Stands it somewhere at once.</summary>
        public void Place(Vector3 p, float yaw) { Find(); s = transform.lossyScale.x; transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); y = Floor(p); p.y = y; transform.position = p; shift = hop = reachW = 0; leaping = false; foreach (var l in legs) { l.t = -1; l.at = Want(l); } look = p + transform.forward * 6 + Vector3.up * 2; }
        float Floor(Vector3 p) { if (!frame) return transform.position.y; var q = frame.InverseTransformPoint(p); var n = q.z < top ? 0 : Mathf.Clamp(Mathf.FloorToInt((q.z - top) / run) + 1, 0, steps); return frame.TransformPoint(new Vector3(q.x, -n * rise, q.z)).y - sink; }
        Vector3 Want(Leg l) { var p = transform.TransformPoint(l.home) + transform.forward * (shift + speed * .26f); p.y = Floor(p); return p; }
        Vector3 Now(Leg l) { if (l.t < 0) return l.at; var u = U.Ease(l.t); var w = Want(l); return Vector3.Lerp(l.from, w, u) + Vector3.up * (Mathf.Sin(l.t * Mathf.PI) * (l.front ? .30f : .22f) * s + Mathf.Max(0, l.from.y - w.y) * (1 - u) * .2f); }

        void LateUpdate()
        {
            Find(); var dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0) return; s = transform.lossyScale.x; var f = transform.forward; var t0 = Time.time; transform.position += f * (speed * dt);
            jawN = U.Damp(jawN, jaw, 13, dt); crouchN = U.Damp(crouchN, crouch, 10, dt); furyN = U.Damp(furyN, fury, 5, dt); lowN = U.Damp(lowN, low, 6, dt); rearN = U.Damp(rearN, rear, 14, dt); lidN = U.Damp(lidN, lids, 4, dt); breath += dt * (1.25f + 1.9f * furyN);
            // ---- paws: a few at a time, the one that lags most goes first
            sinceStep += dt; var moving = 0; foreach (var l in legs) if (l.t >= 0) moving++; Leg best = null; var most = 0f;
            foreach (var l in legs)
            {
                if (leaping) { l.t = -1; l.at = transform.TransformPoint(l.home) + f * shift; l.at.y = Floor(l.at) + Mathf.Max(0, hop - (l.front ? 0 : .06f)); continue; }
                if (l.t >= 0) { l.t += dt / Mathf.Lerp(.50f, .27f, Mathf.Abs(speed) / 2.6f); if (l.t >= 1) { l.at = Want(l); l.t = -1; moving--; Land(l.at, l.front ? 1 : .8f); } continue; }
                if (l.pair.t >= 0) continue; var w = Want(l); var d = new Vector2(w.x - l.at.x, w.z - l.at.z).magnitude / s; var limit = Mathf.Abs(speed) > .15f ? .30f : .09f; if (d > limit && d > most) { most = d; best = l; }
            }
            if (best != null && moving < 2 && (sinceStep > .16f || most > 1.1f)) { best.from = best.at; best.t = 0; sinceStep = 0; }
            // ---- the body rides on them
            float hF = 0, hB = 0, lean = 0; foreach (var l in legs) { if (l.front) hF += Floor(Want(l)) * .5f; else hB += Floor(Want(l)) * .5f; if (l.t >= 0) lean -= l.side * Mathf.Sin(l.t * Mathf.PI) * (l.front ? 1 : .7f); }
            y = U.Damp(y, (hF + hB) * .5f, 7, dt); pit = U.Damp(pit, Mathf.Atan2(hB - hF, 2.24f * s) * Mathf.Rad2Deg, 5, dt); sway = U.Damp(sway, lean, 6, dt); { var p = transform.position; p.y = y; transform.position = p; }
            var q0 = transform.rotation; var rb = q0 * Quaternion.Euler(pit + crouchN * 5 - rearN * 26, 0, -sway * 2.4f); var pv = Vector3.Lerp(new Vector3(0, 1, 0), new Vector3(0, .35f, -1.12f), Mathf.Clamp01(rearN)); var air = Mathf.Sin(breath) * .014f;
            foreach (var b in new[] { sp, chest, n0, n1, head, jawB }) b.localRotation = Quaternion.identity;
            root.rotation = rb; root.position = transform.TransformPoint(pv) + f * shift + Vector3.up * (hop + (air - crouchN * .36f) * s) + transform.right * (sway * .055f * s) + rb * ((rRoot - pv) * s);
            var d0 = Quaternion.Inverse(q0) * (look - head.position); lookY = U.Damp(lookY, Mathf.Clamp(Mathf.Atan2(d0.x, Mathf.Max(d0.z, .4f)) * Mathf.Rad2Deg, -58, 58), 4.5f, dt); lookP = U.Damp(lookP, Mathf.Clamp(-Mathf.Atan2(d0.y, new Vector2(d0.x, d0.z).magnitude) * Mathf.Rad2Deg, -38, 48), 4.5f, dt); var even = pit + crouchN * 5 - rearN * 26; var P = lookP - even * .85f;
            sp.localRotation = Quaternion.Euler(Mathf.Sin(breath) * 1.1f + crouchN * 4, lookY * .10f, sway * 1.1f); chest.localRotation = Quaternion.Euler(Mathf.Sin(breath + .5f) * 1.5f + crouchN * 3, lookY * .14f, sway); var shiver = furyN * jawN;
            n0.localRotation = Quaternion.Euler(P * .30f + lowN * 24 - crouchN * 3, lookY * .26f, 0); n1.localRotation = Quaternion.Euler(P * .30f + lowN * 9 - crouchN * 3, lookY * .26f, 0); head.localRotation = Quaternion.Euler(P * .40f - lowN * 32 + Mathf.Sin(breath * .5f) * 1.5f + shiver * U.Noise(t0 * 13, 1) * 3, lookY * .24f, U.Noise(t0 * .33f, 4) * 5 + shiver * U.Noise(t0 * 11, 2) * 4); jawB.localRotation = Quaternion.Euler(jawN * 33 + Mathf.Max(0, Mathf.Sin(breath)) * 1.6f, 0, 0);
            turnLag = U.Damp(turnLag, sway, 3, dt); for (var i = 0; i < 5; i++) if (tail[i]) tail[i].localRotation = Quaternion.Euler(Mathf.Sin(t0 * .8f - i * .5f) * 2.5f - rearN * 6 - pit * .16f, Mathf.Sin(t0 * (1.1f + furyN) - i * .75f) * (5 + 6 * furyN) - turnLag * 3, 0);
            foreach (var l in legs)
            {
                var p = Now(l); if (l.front && reachW > 0) p = Vector3.Lerp(p, l.side < 0 ? reachL : reachR, reachW); var lift = l.t >= 0 ? Mathf.Sin(l.t * Mathf.PI) : 0; var foot = q0 * Quaternion.Euler((l.front ? 34 : 26) * lift * (l.t < .5f ? 1 : .35f) - (l.front ? 62 * reachW : -24 * rearN) + (leaping && !l.front ? 22 * Mathf.Clamp01(hop * 3) : 0), 0, 0);
                l.a.localRotation = l.b.localRotation = l.c.localRotation = Quaternion.identity; var end = p + Vector3.up * (.09f * s) - foot * (l.end * s); var from = l.a.position; Ik.TwoBone(l.a, l.b, l.c, end, from + q0 * (l.front ? new Vector3(l.side * .35f, -.7f, -1.7f) : new Vector3(l.side * .45f, -.6f, 1.7f)) * s, 1); l.c.rotation = foot;
            }
            // ---- the fire inside
            var k = (.72f + .28f * Mathf.Sin(breath * 1.0f)) * (1 + 1.7f * furyN) * (.93f + .07f * U.Noise(t0 * 9, 6)); if (skin) { mp.SetFloat(Glow, glow * k); skin.SetPropertyBlock(mp, glowing); } if (fire) fire.intensity = firePower * k * (.35f + .65f * Mathf.Max(jawN, .35f)); var open = Mathf.Clamp01(1 - lidN) * (Mathf.Repeat(t0, 5.3f) < .13f ? .15f : 1); foreach (var e in eyes) if (e) { var z = e.localScale; z.y = z.x * Mathf.Max(open, .02f); e.localScale = z; }
        }
        void Land(Vector3 p, float hard) { Sfx.Play("beast_step", p, .7f * hard); if (!CamRig.I) return; var d = Vector3.Distance(CamRig.I.cam.transform.position, p); CamRig.I.Shake(.16f * hard * Mathf.Clamp01(1.25f - d / 12), .28f); if (d < 14 && hard > .9f) Fx.Dust(p + Vector3.up * .05f, .22f); }

        /// <summary>Springs back a few metres without turning round.</summary>
        public IEnumerator Recoil(float dist, float time = .62f)
        {
            striking = true; for (var t = 0f; t < 1; t += Time.deltaTime / .22f) { crouch = t; yield return null; } leaping = true; for (var t = 0f; t < 1; t += Time.deltaTime / time) { shift = -dist * (1 - (1 - t) * (1 - t)); hop = Mathf.Sin(t * Mathf.PI) * .30f * s; crouch = .4f * (1 - t); rear = .28f * Mathf.Sin(t * Mathf.PI); yield return null; }
            transform.position += transform.forward * -dist; shift = hop = rear = 0; leaping = false; foreach (var l in legs) { l.at = Want(l); l.t = -1; } Land(transform.position, 1.4f); for (var t = 0f; t < 1; t += Time.deltaTime / .3f) { crouch = .7f * (1 - t); yield return null; } crouch = 0; striking = false;
        }
        /// <summary>Walks, forwards or backwards, until it has come to a depth in the frame.</summary>
        public IEnumerator To(float z, float v) { float Z() => frame.InverseTransformPoint(transform.position).z; var a = Z(); speed = 0; while (Mathf.Sign(z - a) * (z - Z()) > .02f) { speed = Mathf.MoveTowards(speed, v * Mathf.Clamp01(Mathf.Abs(z - Z()) / .7f + .25f), Time.deltaTime * 3.5f); yield return null; } speed = 0; }

        /// <summary>Opens its mouth and lets the whole room hear it.</summary>
        public IEnumerator Roar(float time = 1.8f)
        {
            Sfx.Play("beast_roar", Head, 1); if (CamRig.I) CamRig.I.Shake(.42f, time + .5f); var was = look; for (var t = 0f; t < time; t += Time.deltaTime) { var e = U.Smooth(0, .22f, t) * (1 - U.Smooth(time - .45f, time, t)); jaw = e; fury = .3f + .7f * e; rear = .16f * e; look = Vector3.Lerp(was, transform.position + transform.forward * 5 + Vector3.up * 3.6f, .75f * e); yield return null; } jaw = 0; rear = 0; fury = .3f; look = was;
        }
        /// <summary>Gathers itself, leaps, strikes with both paws, and is thrown back to where it stood.</summary>
        public IEnumerator Strike(Vector3 hit, float reach, Action onHit, float windUp = .85f)
        {
            striking = true; look = hit; Sfx.Play("beast_growl", Head, .85f); for (var t = 0f; t < 1; t += Time.deltaTime / windUp) { var e = U.Ease(Mathf.Clamp01(t * 1.25f)); crouch = e; low = .55f * e; shift = -.42f * e * s; jaw = .28f * e; fury = .3f + .5f * e; yield return null; }
            leaping = true; var a = shift; var side = transform.right * (.40f * s); reachL = hit - side + Vector3.up * .30f; reachR = hit + side - Vector3.up * .05f; low = 0;
            for (var t = 0f; t < 1; t += Time.deltaTime / .34f) { shift = Mathf.Lerp(a, reach, t * t * .45f + t * .55f); hop = Mathf.Sin(t * Mathf.PI * .82f) * .42f * s; crouch = 1 - t; rear = .78f * U.Smooth(.05f, .65f, t); reachW = U.Smooth(.2f, .9f, t); jaw = Mathf.Lerp(.28f, 1, t); yield return null; }
            shift = reach; reachW = 1; onHit?.Invoke(); for (var t = 0f; t < .11f; t += Time.deltaTime) yield return null; var h0 = hop;
            for (var t = 0f; t < 1; t += Time.deltaTime / .72f) { var e = U.EaseOut(t); shift = Mathf.Lerp(reach, -.15f, e); hop = Mathf.Lerp(h0, 0, U.Smooth(0, .62f, t)) + Mathf.Sin(Mathf.Clamp01(t / .62f) * Mathf.PI) * .16f * s; rear = .78f * (1 - U.Smooth(.05f, .7f, t)); reachW = 1 - U.Smooth(0, .4f, t); jaw = 1 - .8f * t; if (leaping && t > .64f) { leaping = false; hop = 0; foreach (var l in legs) l.at.y = Floor(l.at); Land(transform.position, 1.6f); crouch = .55f; } if (!leaping) hop = 0; yield return null; }
            leaping = false; hop = reachW = rear = 0; for (var t = 0f; t < 1; t += Time.deltaTime / .5f) { shift = Mathf.Lerp(-.15f, 0, U.Ease(t)); crouch = .55f * (1 - t); yield return null; } shift = 0; crouch = 0; jaw = .05f; fury = .35f; striking = false;
        }
    }
}
