using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy
{
    /// <summary>How the story begins: a carriage flies between mountains above a sea of clouds, the academy shows far away, and something follows. Everything is worked out from one clock, so any moment can be looked at.</summary>
    [DefaultExecutionOrder(40)]
    public class Flight : MonoBehaviour
    {
        public static bool On; public static Flight I; public const float Far = 5000;       // while it runs, the level takes its light from here
        public Transform coach, mid, clouds, shieldBall; public Transform[] sails = new Transform[0], wheels = new Transform[0], birds = new Transform[0], planks = new Transform[0]; public Drake drake; public Actor student, teacher; public Renderer shield; public Light shieldLight, inside; public Material sky; public GameObject land; public Texture reflections; public DragonFire fire; public ParticleSystem puffs; [Tooltip("The metal names in the clouds before the journey")] public Transform titles; public Quaternion sunTurn = Quaternion.identity;
        [NonSerialized] public float T; [NonSerialized] public bool done; Material oldSky; float oldFar, oldNear, shieldUp, shieldWant, hitT = 99, wind; Vector3 hitAt; Quaternion drakeTurn = Quaternion.identity; MaterialPropertyBlock mp; Vector3 s0, t0; AudioSource air, creak, tune; GameObject box; float beatWas; bool torn, wheelOff; Hints h; CamRig rig; float jolt;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { On = false; I = null; Shader.SetGlobalVector("_AStage", Vector4.zero); }
        void Awake() { I = this; if (!On) Show(false); }
        /// <summary>Everything the flight needs, once, so that it can be made ready.</summary>
        public void ShowAll() => Show(true);
        void Show(bool on) { land.SetActive(on); foreach (Transform t in transform) if (t != land.transform) t.gameObject.SetActive(on); }
        // ---------------------------------------------------------------- where everything is at a moment
        static float K(float t, params float[] k)
        {
            var n = k.Length / 2; if (t <= k[0]) return k[1]; if (t >= k[2 * n - 2]) return k[2 * n - 1]; var i = 0; while (k[2 * i + 2] < t) i++; float a = k[2 * i], b = k[2 * i + 2], u = (t - a) / (b - a); float S(int j) { if (j <= 0) return (k[3] - k[1]) / (k[2] - k[0]); if (j >= n - 1) return (k[2 * n - 1] - k[2 * n - 3]) / (k[2 * n - 2] - k[2 * n - 4]); return (k[2 * j + 3] - k[2 * j - 1]) / (k[2 * j + 2] - k[2 * j - 2]); }
            float m0 = S(i) * (b - a), m1 = S(i + 1) * (b - a), u2 = u * u, u3 = u2 * u; return (2 * u3 - 3 * u2 + 1) * k[2 * i + 1] + (u3 - 2 * u2 + u) * m0 + (-2 * u3 + 3 * u2) * k[2 * i + 3] + (u3 - u2) * m1;
        }
        public const float End = 64;
        static float Along(float t) => K(t, 0, -330, 10, -102, 20, 126, 30, 354, 39, 560, 46, 752, 50, 880, 54, 1018, 58, 1165, 61, 1278, End, 1391);
        static float Side(float t) => K(t, 0, 0, 44, 0, 47, 9, 50, -9, 53, 5, 55.6f, 2, 58, -5, 61, 3, End, 0);
        static float High(float t) => K(t, 0, 2, 8, -1, 16, 1, 24, -1, 32, 1, 40, 0, 46, 4, 50, 0, 54, 5, 55.8f, 4, 57.5f, -6, 59.5f, -7, 62, -20, End, -34);
        // the fire chase is put in between: while it runs, T stands still and L counts instead (leg 1 at T = 50.2, leg 2 at T = 52)
        static int leg; static float L; public const float Beat1 = 9.3f / 22, L1 = 36 * Beat1, L2 = 8 * Beat1; const float C1 = 50.2f, C2 = 52; float late;       // late = how much the chase has added
        static float FSide(float f) => K(f, 0, 0, 2.0f, 1, 3.5f, -14, 5.0f, -13, 6.9f, 7, 8.2f, 13, 9.4f, 9, 10.8f, -5, 12.2f, -13, 13.6f, -2, L1, 1);
        static float FHigh(float f) => K(f, 0, 5, 2.0f, 3, 3.6f, 10, 5.4f, 6, 7.4f, -12, 9.2f, -24, 11.0f, -20, 12.8f, -4, L1, 5);
        static Vector3 Rail(float f) { var z = 300 + 36 * f; return new Vector3(26 * Mathf.Sin(z * .0042f), 0, z); }
        // before the journey (leg 3): names in the clouds, then the carriage comes out of the mist straight at the camera
        public const float L3 = 23.2f, Meet = 16.4f, Close = 7.8f; const float Top = 420, Start = -3000; static float Eye(float f) => Start + 11.4f * (Meet - f);
        static Vector3 LegWay(float f) { if (leg == 5) return WayDown(f); if (leg == 4) { var z = Mathf.LerpUnclamped(Slow0, Slow1, f / L4); return new Vector3(26 * Mathf.Sin(z * .0042f), High(Mathf.Clamp(f * .69f, 0, 39.4f)), z); } if (leg == 3) return new Vector3(1.2f * Mathf.Sin(f * .5f), Top + .8f * Mathf.Sin(f * .7f), Start + 27 * (f - Meet)); if (leg == 2) { var z = 838 + 34 * f; return new Vector3(26 * Mathf.Sin(z * .0042f) + 3 * Mathf.Sin(f * 1.3f), 2 + Mathf.Sin(f), z); } return Rail(f) + new Vector3(FSide(f), FHigh(f), 0); }
        static readonly float[] DF = { 0, 9, 15, -50, 1.6f, 4, 10, -37, 3.6f, 6, 10, -34, 5.2f, 9, 12, -36, 7.4f, -5, 19, -36, 9.4f, -5, 17, -31, 11.4f, 4, 12, -30, 13.4f, 5, 11, -29, 15.3f, 6.5f, 8, -31 }, DG = { 0, 6, 8, -31, 1.7f, 4.5f, 5.5f, -25, 3.4f, 3.8f, 4, -20 };
        static readonly float[] Bursts = { 1.5f, 3.7f, 4.9f, 6.9f, 8.2f, 11.1f, 11.6f, 14.2f }, Bursts2 = { .35f, 2.9f };
        static bool Burning(float f, float before = 0) { var b = leg == 2 ? Bursts2 : Bursts; for (var i = 0; i < b.Length; i += 2) if (f > b[i] - before && f < b[i + 1]) return true; return false; }
        static Vector3 FoeWay(float f) { if (leg == 2) return LegWay(f) + V(DG, f); var a = LegWay(f - .55f); return new Vector3(a.x, a.y, LegWay(f).z) + V(DF, f); }
        static Vector3 Way(float t) => leg > 0 ? LegWay(t) : Calm(t);
        Vector3 CoachAt(float t) => Way(t) + new Vector3(.25f * Mathf.Sin(t * .9f), .14f * Mathf.Sin(t * 5.6f) + .3f * Mathf.Sin(t * .7f), 0);
        // the dragon: first over the shoulder of the mountain, later measured from the carriage
        static readonly float[] DW = { 38, -560, 40, 318, 39.4f, -522, 126, 338, 40.4f, -462, 186, 370, 41.5f, -390, 226, 408, 42.5f, -318, 212, 446, 43.6f, -205, 140, 508, 45, -90, 60, 600 };
        static readonly float[] DB = { 42.6f, -40, 40, -122, 43.4f, -32, 32, -100, 45.2f, -14, 14, -50, 46, -10, 10, -40 }, DR = { 44.4f, -20, 24, -78, 45.2f, -6, 20, -68, 46.6f, 2, 14, -55, 48.4f, 6, 9.5f, -42, 50.4f, 6.5f, 6.5f, -30, 51.8f, 4, 4.2f, -21, 52.7f, 1.4f, 1.2f, -13.4f, 53.4f, 2, 4.5f, -17, 54.4f, -3, 13, -20, 55.2f, -2, 11, -11, 55.8f, -.4f, 4.7f, -2.2f, 56.6f, 1, 9, 9, 58, 9, 16, 30, 60, 26, 26, 40 };
        static readonly float[] DE = { 59.4f, -42, 40, -84, 60.5f, -33, 32, -70, 61.7f, -24, 24, -54, 63, -13, 16, -36, 65, -8, 12, -26 };
        static Vector3 V(float[] k, float t) { var n = k.Length / 4; float C(int c) { var q = new float[n * 2]; for (var i = 0; i < n; i++) { q[2 * i] = k[4 * i]; q[2 * i + 1] = k[4 * i + 1 + c]; } return K(t, q); } return new Vector3(C(0), C(1), C(2)); }
        public const float Leap = 43.4f, Shoulder = 45.2f, Turn = 60.5f, Hold = 56.6f;       // the picture changes here, and the dragon may stand somewhere else
        static float Size(float t) => t < Leap ? 2.7f : 1.5f;
        Vector3 DrakeAt(float t, int part) => part == 0 ? V(DW, t) : Way(t) + V(part == 1 ? DB : part == 2 ? DR : DE, t);
        static int Part(float t) => t < Leap ? 0 : t < Shoulder ? 1 : t < Turn ? 2 : 3;
        Vector3 W(Vector3 v) => transform.TransformPoint(v);

        void Place(float dt)
        {
            var t = leg > 0 ? L : T; var p = CoachAt(t); var v = (Way(t + .15f) - Way(t - .15f)) / .3f; var v2 = (Way(t + .6f) - Way(t + .3f)) / .3f; var yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; var turn = Mathf.DeltaAngle(yaw, Mathf.Atan2(v2.x, v2.z) * Mathf.Rad2Deg);
            var roll = -turn * 2.6f + 1.6f * Mathf.Sin(t * .8f) + K(t, 0, 0, 52.6f, 0, 53, 9, 53.8f, -5, 54.8f, 0, 55.7f, 0, 56.1f, -36, 57.2f, 24, 58.4f, -15, 59.6f, 8, 61, -14, 62.6f, -34, End, -58); var pitch = -Mathf.Atan2(v.y, v.z) * Mathf.Rad2Deg * .8f + 1.2f * Mathf.Sin(t * 1.1f) + K(t, 0, 0, 55.6f, 0, 56.1f, 13, 57.4f, -7, 59, 4, 61, 8, End, 16);
            if (leg == 5) { roll = -18 * Mathf.Sin(t * 2.1f) * U.Smooth(0, 1, t) - 40 * Mathf.Max(t - 6, 0); pitch = 10 * U.Smooth(0, 2, t) + 7 * Mathf.Sin(t * 1.6f) + 26 * Mathf.Max(t - 7, 0); } jolt = Mathf.MoveTowards(jolt, 0, dt * 1.4f); var j = jolt * jolt; roll += j * 9 * U.Noise(t * 9, 3); pitch += j * 7 * U.Noise(t * 8, 4); p += j * .35f * new Vector3(U.Noise(t * 9, 5), U.Noise(t * 10, 6), 0);
            coach.localPosition = p; coach.localRotation = Quaternion.Euler(pitch, yaw, roll); mid.localPosition = Way(t); mid.localRotation = Quaternion.Euler(0, Mathf.Atan2((Way(t + .8f) - Way(t - .8f)).x, (Way(t + .8f) - Way(t - .8f)).z) * Mathf.Rad2Deg, 0);
            // sails beat like slow wings, the back pair a little later
            var rate = leg >= 3 ? .8f : leg > 0 ? 1.35f : Mathf.Lerp(.72f, 1.25f, U.Smooth(43, 47, t)); if (leg > 0) roll = Mathf.Clamp(roll, -62, 62); beatWas += dt * rate; var low = leg == 4 ? Mathf.Max(1 - U.Smooth(3.5f, 5.5f, t), U.Smooth(37, 38.9f, t)) : leg == 3 ? U.Smooth(Meet + .85f, Meet + 3, t) : 0;      // the sails stay under the windows while the camera looks through them
            for (var i = 0; i < sails.Length; i++) { var a = beatWas * Mathf.PI * 2 - (i / 2) * 1.1f; var up = Mathf.Lerp(12 + 24 * Mathf.Sin(a), -24 + 4 * Mathf.Sin(a), low); var back = -6 + 9 * Mathf.Cos(a); var hang = i == 1 && torn ? U.Smooth(55.8f, 56.6f, t) : 0; sails[i].localRotation = Quaternion.Euler(-9 * Mathf.Cos(a), Mathf.Lerp(back, 58, hang), Mathf.Lerp(up, -52 + 16 * U.Noise(t * 5, 9), hang)); }
            for (var i = 0; i < wheels.Length; i++) if (i != 0 || !wheelOff) wheels[i].localRotation = Quaternion.Euler(t * (14 + i * 3), 0, 0);
            if (wheelOff) Fly(wheels[0], 55.8f, wheelFrom, new Vector3(-7.5f, 5.5f, 24), new Vector3(290, 60, 130)); for (var i = 0; i < planks.Length; i++) { var on = torn && t < 60; if (planks[i].gameObject.activeSelf != on) planks[i].gameObject.SetActive(on); if (on) { var r = new System.Random(i * 7 + 1); float R(float x, float y) => x + (float)r.NextDouble() * (y - x); Fly(planks[i], 55.8f, plankFrom + new Vector3(R(-.9f, .9f), R(-.3f, 1.2f), R(-1.2f, 1.2f)), new Vector3(R(-9, 7), R(0, 10), R(12, 29)), new Vector3(R(-400, 400), R(-400, 400), R(-400, 400))); } }
            // the dragon
            var see = leg == 0 && t > 38.15f && t < End; if (leg == 0) if (drake.gameObject.activeSelf != see) drake.gameObject.SetActive(see); if (see)
            {
                var pt = Part(t); var d = DrakeAt(t, pt); var dv = (DrakeAt(t + .12f, pt) - DrakeAt(t - .12f, pt)) / .24f; var flat = new Vector3(dv.x, dv.y * .55f, dv.z); var acc = ((DrakeAt(t + .5f, pt) - DrakeAt(t + .25f, pt)) / .25f - dv) / .37f; var side = Vector3.Cross(Vector3.up, flat.normalized); var bank = Mathf.Clamp(-Vector3.Dot(acc, side) * 2.1f, -62, 62) * Mathf.Clamp01(1 - (t - 51.4f) * 1.2f) + (t > 56.4f ? -24 : 0); var q = Quaternion.LookRotation(flat) * Quaternion.Euler(0, 0, bank); drakeTurn = dt > 0 && pt == wasPart ? Quaternion.Slerp(drakeTurn, q, 1 - Mathf.Exp(-6 * dt)) : q; wasPart = pt; var size = Size(t); drake.claws = U.Smooth(54.8f, 55.5f, t) * (1 - U.Smooth(56.6f, 57.8f, t)); drake.transform.localScale = Vector3.one * size; drake.transform.localPosition = pt == 0 ? d : d + (size - 1) * (drake.claws * 2.1f * Vector3.up - (1 - drake.claws) * 8.15f * (drakeTurn * Vector3.forward)); drake.transform.localRotation = drakeTurn;
                drake.look = coach.TransformPoint(0, 1.4f, 0); drake.power = K(t, 37, .9f, 40.6f, .95f, 42, .45f, 43.2f, .30f, 44.6f, .9f, 51.8f, 1, 52.6f, .6f, 54.4f, .9f, 55.4f, .35f, 56.6f, 1.1f, 64, 1); drake.beat = K(t, 37, .75f, 41, .62f, 43, .5f, 47, .85f, 52, .95f, 64, .8f); drake.spread = 1 - .30f * U.Smooth(42.2f, 43.2f, t) * (1 - U.Smooth(43.4f, 44.4f, t));
                drake.jawWant = (t > 41.2f && t < 43.0f) || (t > 48.6f && t < 50.4f) || (t > 52.2f && t < 53.0f) || (t > 54.9f && t < 56.4f) ? 1 : .08f;
            }
            if (leg == 3) for (var i = 0; i < titles.childCount; i++) { var g = titles.GetChild(i).gameObject; var on = t < Meet + .3f && (i < 2 ? t < 7.4f : t > 6.2f); if (g.activeSelf != on) g.SetActive(on); }
            if (leg == 5) Torn(L, dt); if (leg == 4) Cabin(L); if (leg == 1 || leg == 2) FoeInFire(dt); else if ((leg == 3 || leg == 4) && drake.gameObject.activeSelf) drake.gameObject.SetActive(false);
            Birds(leg == 4 ? L * 39.4f / L4 : T);
            // the professor's shield
            hitT += dt; shieldUp = Mathf.MoveTowards(shieldUp, shieldWant, dt / (shieldWant > shieldUp ? .9f : .16f)); shield.enabled = shieldUp > .001f; if (shield.enabled) { mp ??= new MaterialPropertyBlock(); mp.Clear(); mp.SetFloat("_Show", shieldUp); var a = coach.TransformPoint(hitAt); mp.SetVector("_Hit", new Vector4(a.x, a.y, a.z, Mathf.Min(hitT, 90))); mp.SetVector("_From", coach.TransformDirection(toFoe)); shield.SetPropertyBlock(mp); shieldBall.position = coach.TransformPoint(0, 1.35f, .1f); shieldBall.rotation = mid.rotation; }
            if (shieldLight) shieldLight.intensity = 9 * shieldUp * (1 + 5 * Mathf.Exp(-hitT * 5)); if (inside) inside.intensity = insidePower * (1 - .75f * shade); shade = Mathf.MoveTowards(shade, 0, dt * 1.6f);
        }
        /// <summary>The dragon while it breathes fire, and the fire itself.</summary>
        void FoeInFire(float dt)
        {
            var f = L; if (!drake.gameObject.activeSelf) drake.gameObject.SetActive(true); var d = FoeWay(f); var dv = (FoeWay(f + .12f) - FoeWay(f - .12f)) / .24f; var on = Burning(f); var aimAt = coach.TransformPoint(0, 1.3f, leg == 2 ? -1.5f : -3); var flat = new Vector3(dv.x, dv.y * .5f, dv.z); var acc = ((FoeWay(f + .5f) - FoeWay(f + .25f)) / .25f - dv) / .37f; var side = Vector3.Cross(Vector3.up, flat.normalized); var q = Quaternion.LookRotation(flat) * Quaternion.Euler(0, 0, Mathf.Clamp(-Vector3.Dot(acc, side) * 1.7f, -48, 48));
            drakeTurn = dt > 0 && wasPart == 9 + leg ? Quaternion.Slerp(drakeTurn, q, 1 - Mathf.Exp(-6 * dt)) : q; var fresh = wasPart != 9 + leg; wasPart = 9 + leg; const float size = 1.5f; drake.claws = 0; drake.transform.localScale = Vector3.one * size; drake.transform.localPosition = d - (size - 1) * 8.15f * (drakeTurn * Vector3.forward); drake.transform.localRotation = drakeTurn; drake.look = aimAt; drake.spread = 1; drake.power = on ? .55f : 1; drake.beat = on ? .8f : 1.05f; drake.jawWant = Burning(f, .55f) ? 1 : .08f;
            if (!fire) return; if (fresh) aim = aimAt; aim = Vector3.Lerp(aim, aimAt, 1 - Mathf.Exp(-(leg == 2 ? 20 : 2.6f) * dt)); aim.z = aimAt.z; var m = drake.Mouth; fire.Tick(on, m, (aim - m).normalized, transform.TransformVector(dv), dt, shield && shield.enabled ? shieldBall : null, shieldUp);
        }
        Vector3 aim; Light sun; Quaternion oldTurn; Color oldColour; float oldPower;
        void Leave() { leg = 0; L = 0; wasPart = -1; }
        int wasPart = -1; float shade, insidePower; Vector3 wheelFrom, plankFrom;
        /// <summary>Something that broke off: keeps some of the speed, falls behind and tumbles.</summary>
        void Fly(Transform o, float from, Vector3 at, Vector3 v, Vector3 spin) { var t = T - from; if (o.parent != transform) o.SetParent(transform, true); var slow = (1 - Mathf.Exp(-t * .5f)) / .5f; o.localPosition = Way(from) + at + v * slow + Vector3.down * (3.4f * t * t); o.localRotation = Quaternion.Euler(spin * t); }
        void Birds(float t)
        {
            // two flocks: one that crosses under the first picture, one near the academy
            for (var i = 0; i < birds.Length; i++)
            {
                var two = i >= birds.Length / 2; var k = two ? i - birds.Length / 2 : i; var r = new System.Random(i * 13 + 5); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var lane = (k + 1) / 2 * (k % 2 == 0 ? 1 : -1); var off = new Vector3(lane * 3.4f + R(-1, 1), R(-1.2f, 1.2f), -Mathf.Abs(lane) * 3.1f + R(-1, 1)); Vector3 c, dir;
                if (!two) { dir = new Vector3(.80f, .03f, .60f); c = new Vector3(-46, -3.5f, -262) + dir * ((t - 1.2f) * 13.5f); } else { dir = new Vector3(-.55f, .02f, .83f); c = new Vector3(96, 17, 330) + dir * ((t - 27) * 11); }
                var q = Quaternion.LookRotation(dir); var b = birds[i]; b.localPosition = c + q * off + Vector3.up * (.5f * Mathf.Sin(t * .8f + i)); b.localRotation = q * Quaternion.Euler(0, 0, 8 * Mathf.Sin(t * .5f + i)); var g = Mathf.Clamp01(Mathf.Sin(t * .55f + i * 1.7f) * 3 + 2); var f = Mathf.Sin(t * (15 + R(-1, 2)) + i * 2) * 38 * g + 10; if (b.childCount > 1) { b.GetChild(0).localRotation = Quaternion.Euler(0, 0, f); b.GetChild(1).localRotation = Quaternion.Euler(0, 0, -f); }
            }
        }

        // ---------------------------------------------------------------- the play
        /// <summary>Runs the whole opening, or ends at once when the player holds the skip key.</summary>
        public IEnumerator Play(Hints words)
        {
            h = words; rig = CamRig.I; On = true; Show(true); if (Level.I && (sun = Level.I.sun)) { oldTurn = sun.transform.rotation; oldColour = sun.color; oldPower = sun.intensity; sun.transform.rotation = sunTurn; sun.color = new Color(1, .79f, .55f); sun.intensity = 5.6f; } Scatter(); insidePower = inside ? inside.intensity : 0; oldSky = RenderSettings.skybox; if (sky) RenderSettings.skybox = sky; oldFar = rig.cam.farClipPlane; oldNear = rig.cam.nearClipPlane; rig.cam.farClipPlane = 4300; Shader.SetGlobalVector("_AStage", new Vector4(transform.position.x, transform.position.y, transform.position.z, 1)); s0 = student.transform.localPosition; seatS = student.transform.parent; seatT = teacher.transform.parent; t0 = teacher.transform.localPosition; tq = teacher.transform.localRotation; if (pell) p0 = pell.transform.localPosition; sq = student.transform.localRotation; wheelFrom = new Vector3(-.90f, .62f, -1.14f); plankFrom = new Vector3(-.3f, 1.6f, -.4f);
            foreach (var a in pell ? new[] { student, teacher, pell } : new[] { student, teacher }) { a.feet = false; a.speed = 0; a.elbows = 16; a.full.Play("q_Sitting_Idle_Loop", 0, .2f, 1, a == student ? 0 : a == pell ? 2.1f : 1.3f); a.Snap(); } box = new GameObject("Opening sound"); air = Sfx.Loop("loop_flight", box, 1, false); creak = Sfx.Loop("loop_coach", box, 1, false); tune = Sfx.Loop("music_flight", box, 1, false); foreach (var a in new[] { air, creak, tune }) if (a) { a.volume = 0; a.reverbZoneMix = 0; } if (tune) tune.loop = false; drake.Down += Beat; h.Black(1, 0); h.Black(0, 2.6f); Begin(from);
            while (T < End + Close && !Controls.SkipHeld) yield return null; StopCoroutine(run); Cursor.visible = true; Finish();
        }
        void Finish()
        {
            drake.Down -= Beat; from = 0; Leave(); if (fire) fire.Stop(); if (sun) { sun.transform.rotation = oldTurn; sun.color = oldColour; sun.intensity = oldPower; } h.Black(1, 0); h.Say("", 0); h.Talk("", "", 0); h.talk.text = ""; h.Title("", 0); rig.Release(0); rig.cam.farClipPlane = oldFar; rig.cam.nearClipPlane = oldNear; RenderSettings.skybox = oldSky; Shader.SetGlobalVector("_AStage", Vector4.zero); if (box) box.AddComponent<FadeAway>(); if (Ambience.I) Ambience.I.Restart(); On = false; done = true; Show(false); gameObject.SetActive(false);
        }
        Coroutine run; float from;
        /// <summary>Starts the film at one moment of it.</summary>
        void Begin(float t) { if (run != null) StopCoroutine(run); T = t; Leave(); quiet = 1; Window(false); land.SetActive(true); if (titles) titles.gameObject.SetActive(false); late = (t >= C1 ? L1 : 0) + (t >= C2 ? L2 : 0); if (fire) fire.Stop(); if (t == C1 || t == C2) late -= t == C1 ? L1 : L2; torn = wheelOff = false; cast = -1; if (paper) paper.gameObject.SetActive(false); if (light) light.Clear(); if (pell) { pell.holdWant = 0; pell.spineAdd = Vector3.zero; } shieldUp = shieldWant = 0; hitT = 99; jolt = shade = 0; if (seatS && student.transform.parent != seatS) student.transform.SetParent(seatS, false); if (seatT && teacher.transform.parent != seatT) { teacher.transform.SetParent(seatT, false); teacher.aimPoint = null; } student.transform.localRotation = sq; teacher.transform.localRotation = tq; if (front) { front.gameObject.SetActive(true); front.localPosition = Vector3.zero; front.localRotation = Quaternion.identity; } if (pell) pell.transform.localPosition = p0; student.transform.localPosition = s0; teacher.transform.localPosition = t0; student.spineAdd = teacher.spineAdd = Vector3.zero; teacher.wandWant = 0; if (tune && tune.clip) { tune.Stop(); tune.time = Mathf.Clamp(t + late, 0, tune.clip.length - .1f); tune.Play(); } Place(0); run = StartCoroutine(Scene()); }
        /// <summary>Loose clouds along the way.</summary>
        public void Scatter()
        {
            if (!puffs) return; puffs.Clear(); var r = new System.Random(8); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); void P(Vector3 at, float size, float a) => puffs.Emit(new ParticleSystem.EmitParams { position = W(at), velocity = Vector3.zero, startSize = size, startLifetime = 9999, rotation = R(-25, 25), startColor = new Color(R(0, 1), R(0, 1), 1, a), applyShapeToPosition = false }, 1);
            for (var i = 0; i < 44; i++) { var z = R(-290, 1180); var s = R(40, 90); var side = R(0, 1) < .5f ? -1 : 1; P(new Vector3(26 * Mathf.Sin(z * .0042f) + side * R(16, 60), R(-46, -30), z), s, R(.3f, .6f)); }
            // round the names: a bright tunnel of cloud, and thick ones in between that hide what comes next
            for (var i = 0; i < 46; i++) { var a = R(0, 6.28f); var d = R(50, 92); P(new Vector3(Mathf.Cos(a) * d * 1.35f, Top + 5 + Mathf.Sin(a) * d, Start + R(-190, 190)), R(38, 84), R(.35f, .75f)); }
            foreach (var z in new[] { 90f, 86, 18, 13 }) for (var i = 0; i < 2; i++) P(new Vector3(R(-14, 14), Top + 5 + R(-6, 6), Start + z), R(44, 58), R(.7f, .9f));
            for (var i = 0; i < 16; i++) { var z = R(290, 860); P(new Vector3(26 * Mathf.Sin(z * .0042f) + R(-16, 16), R(-32, -23), z), R(20, 40), R(.3f, .55f)); }
        }
        void Beat() { if (T > 38 && T < End - .5f) Sfx.Play("dragon_wing", drake.transform.position, 1); }
        /// <summary>For tests: go to a moment of the flight.</summary>
        public static void At(string t) { var f = I; f.from = float.Parse(t, System.Globalization.CultureInfo.InvariantCulture); if (On) { f.h.Black(0, 0); f.Begin(f.from); } else { f.done = false; f.gameObject.SetActive(true); Level.I.Again(); } }
        void Update()
        {
            if (!On || !h) return; { var step = Mathf.Min(Time.deltaTime, .06f); if (leg > 0) L += step; else T += step; if (leg == 0 && fire) fire.Tick(false, drake.Mouth, Vector3.forward, Vector3.zero, Time.deltaTime); } Place(Time.deltaTime); var fast = K(T, 0, .5f, 40, .55f, 47, .9f, 56, 1, 64, 1.1f); var hush = T > End ? 0 : 1; if (air) { air.volume = Mathf.MoveTowards(air.volume, hush * fast * indoor * Voice.Room * Sfx.Volume * .8f, Time.deltaTime * (T > End ? 6 : .8f)); air.pitch = .9f + .25f * fast; } if (tune && leg == 4 && !tuneAt && L > L4 - 39.4f) { tuneAt = true; tune.time = 0; tune.Play(); } if (tune) tune.volume = .54f * quiet * Voice.Room * Sfx.Volume * (Ambience.I ? Ambience.I.music : 1); if (creak) creak.volume = Mathf.MoveTowards(creak.volume, hush * (.22f + .3f * (1 - indoor)) * Sfx.Volume, Time.deltaTime);
            var pr = teacher; if (!stick) stick = pr.GetComponentInChildren<Wand>(true); if (stick && stick.gameObject.activeSelf != cast >= 0) stick.gameObject.SetActive(cast >= 0);      // the wand comes out when he needs it
            if (cast >= 0) { cast += Time.deltaTime; pr.gesture = Gesture.Low; pr.gestureTime = Mathf.Min(cast, Gesture.Low.length); pr.wandWant = 1; var foe = coach.InverseTransformPoint(drake.gameObject.activeSelf ? drake.Head : coach.TransformPoint(0, 3, -9)) - ProfHand; foe = foe.normalized; var side = pell ? Mathf.Clamp(Mathf.Atan2(foe.x, -foe.z) * Mathf.Rad2Deg - 20, -64, -44) : Mathf.Clamp(Mathf.Atan2(foe.x, -foe.z) * Mathf.Rad2Deg, -34, 34);      // out of the window at his side
                var up = Mathf.Clamp(Mathf.Asin(foe.y) * Mathf.Rad2Deg, -8, 34); toFoe = Vector3.Slerp(toFoe, Quaternion.Euler(0, 180 - side, 0) * (Quaternion.Euler(-up, 0, 0) * Vector3.forward), 1 - Mathf.Exp(-9 * Time.deltaTime)); pr.aimDir = coach.TransformDirection(toFoe).normalized; pr.lookPoint = coach.TransformPoint(ProfHand + toFoe * 9); pr.lookWant = 1; if (T < 57.3f) pr.spineAdd = new Vector3(pell ? 13 : 7, -side * .5f, pell ? -9 : 0); pr.strain = T > 52.7f ? 1.2f : .4f; var w = pr.GetComponentInChildren<Wand>(true); if (w) { w.colour = new Color(.34f, .72f, 1f); w.power = shieldWant > 0 ? .9f : 0; } }
        }
        void LateUpdate() { if (On && h && clouds) { clouds.position = rig.cam.transform.position; clouds.localScale = Vector3.one * 60; } }
        Wand stick; float indoor = 1, cast = -1; static readonly Vector3 ProfHand = new Vector3(0, 1.75f, .3f); Vector3 toFoe = Vector3.back;
        void S(float at, string n, Vector3? where = null, float vol = 1, float pitch = 1) { if (T - at > .6f) return; if (where == null) Sfx.Flat(n, vol, pitch); else Sfx.Play(n, where.Value, vol, pitch); }
        /// <summary>While the camera looks in at the left window, the sails on that side are out of the way.</summary>
        void Window(bool on)
        {
            Curtains(!on); Sails(on);
        }
        Mesh hung, bare; MeshFilter wall;
        /// <summary>The curtains at the professor's window hide him from a camera outside, so they are left out while it looks in.</summary>
        void Curtains(bool on)
        {
            if (!wall) { var b = front ? front.Find("body front") : null; if (!b) return; wall = b.GetComponent<MeshFilter>(); hung = wall.sharedMesh; bare = Instantiate(hung); var v = hung.vertices; var m = wall.GetComponent<Renderer>().sharedMaterials; for (var s = 0; s < hung.subMeshCount && s < m.Length; s++) { if (!m[s] || !m[s].name.Contains("Velvet")) continue; var t = hung.GetTriangles(s); var keep = new System.Collections.Generic.List<int>(); for (var i = 0; i < t.Length; i += 3) { var c = (v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3; if (c.x < -.5f && c.y > 1.36f) continue; keep.Add(t[i]); keep.Add(t[i + 1]); keep.Add(t[i + 2]); } bare.SetTriangles(keep, s); } }
            wall.sharedMesh = on ? hung : bare;
        }
        void Sails(bool on) { for (var i = 1; i < sails.Length; i += 2) if (sails[i]) sails[i].gameObject.SetActive(!on); }
        CamRig.Shot Shot(Transform on, Vector3 a, Vector3 la, Vector3 b, Vector3 lb, float from, float to, float f, float f2 = -1, float near = .1f, float hand = .5f, Transform lookOn = null) { rig.cam.nearClipPlane = near; var s = new CamRig.Shot(a, la, b, lb, to - from, f, f2) { on = on, ease = false, hand = hand, lookOn = lookOn }; rig.Play(s, 0); return s; }
        static Vector3 X(float x, float y, float z) => new Vector3(x, y, z);

        void Roar(int k) { Sfx.Play("dragon_fire", rig.cam.transform.position + (drake.Head - rig.cam.transform.position).normalized * 9, 1, k == 0 ? 1 : .94f + .05f * k); rig.Shake(.8f, 2.2f); }
        CamRig.Shot Film(float from, float to, float f, float f2, float hand, Func<float, (Vector3, Vector3)> path, float near = .3f) { var s = Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, from, to, f, f2, near, hand); s.path = path; return s; }
        /// <summary>It breathes fire four times, and the carriage gets out of the way each time.</summary>
        IEnumerator Chase(Face sf, Face tf, string who)
        {
            if (T > C1 + .5f) yield break; T = C1; leg = 1; L = 0; indoor = 1; Vector3 At(float side, float high, float ahead) => W(Rail(L + ahead / 36) + X(side, high, 0)); var n = 0; IEnumerator Until(float t) { while (L < t) { if (n < 4 && L > Bursts[2 * n] - .55f && !gulp) { gulp = true; Sfx.Play("dragon_inhale", rig.cam.transform.position + (drake.Head - rig.cam.transform.position).normalized * 8, .9f); } if (n < 4 && L > Bursts[2 * n]) { Roar(n); n++; gulp = false; } yield return null; } } gulp = false;
            // a --- from the front: the throat glows, the carriage throws itself aside
            Film(0, 4.1f, 42, 50, .9f, u => (At(Mathf.Lerp(7.5f, 9.5f, u), Mathf.Lerp(3.2f, 5.5f, u), Mathf.Lerp(20, 16, u)), Vector3.Lerp(coach.TransformPoint(0, 1.6f, 0), drake.Head, Mathf.Lerp(.34f, .42f, u)))); { var e = Until(4.1f); while (e.MoveNext()) yield return e.Current; }
            // b --- from the side, with the whole stream in the picture
            Film(4.1f, 7.0f, 56, 52, .7f, u => (At(Mathf.Lerp(-50, -42, u), Mathf.Lerp(16, 9, u), Mathf.Lerp(4, -2, u)), Vector3.Lerp(coach.position, drake.Head, .52f))); { var e = Until(7.0f); while (e.MoveNext()) yield return e.Current; }
            // c --- inside
            indoor = .45f; sf.mood = tf.mood = Face.Mood.Fear; sf.moodAmount = 1; tf.moodAmount = .8f; if (pell) { var pf = pell.GetComponent<Face>(); pf.mood = Face.Mood.Fear; pf.moodAmount = 1; pell.lookPoint = coach.TransformPoint(-1.4f, 2.3f, -4); pell.lookWant = 1; } jolt = .9f; Shot(coach, X(-1.34f, 1.84f, .05f), X(0, 1.70f, .02f), X(-1.24f, 1.83f, .0f), X(0, 1.69f, 0), 7.0f, 9.5f, 45, 43, .06f, .8f).stick = .9f; Window(true); h.Talk("Student", "It's breathing fire!", 1.3f); var said = false; while (L < 9.5f) { if (!said && L > 8.35f) { said = true; h.Talk(who, "Stay behind me! I'll hold it off!", 2.3f); } var u = U.Smooth(7.0f, 7.4f, L) * (1 - U.Smooth(9.2f, 9.5f, L)); var duck = U.Smooth(8.4f, 8.8f, L) * u; student.spineAdd = X(8 * u + 22 * duck, 0, 7 * u * Mathf.Sin(L * 3.4f)); teacher.spineAdd = X(9 * u, 0, -6 * u * Mathf.Sin(L * 3.4f)); student.lookPoint = coach.TransformPoint(-1.5f, 2.2f - duck, -4); student.lookWant = 1; teacher.lookPoint = L < 8.3f ? coach.TransformPoint(-1.4f, 2.3f, -4) : student.head.position; teacher.lookWant = 1; if (n < 3 && L > Bursts[4]) { Roar(2); n = 3; jolt = 1; } yield return null; } student.spineAdd = teacher.spineAdd = Vector3.zero;
            Window(false);
            // d --- over the dragon's shoulder, down on the clouds
            indoor = 1; Film(9.5f, 11.3f, 58, 54, .9f, u => (drake.transform.TransformPoint(Vector3.Lerp(X(-4.2f, 6.0f, -6.0f), X(-3.6f, 5.0f, -3.6f), u)), Vector3.Lerp(drake.Head, coach.TransformPoint(0, 1.4f, 0), .86f))); { var e = Until(11.3f); while (e.MoveNext()) yield return e.Current; }
            // e --- low over the clouds, the carriage climbs out with the fire behind it
            Film(11.3f, L1, 50, 60, 1.0f, u => (At(Mathf.Lerp(-3, 5, u), Mathf.Lerp(-19, 1, u), Mathf.Lerp(25, 11, u)), Vector3.Lerp(coach.TransformPoint(0, 1.6f, 0), drake.Head, .30f))); { var e = Until(L1); while (e.MoveNext()) yield return e.Current; }
            late += L1; Leave();
        }
        bool gulp;
        /// <summary>Where the camera is and where it looks before the journey, in the world.</summary>
        public (Vector3, Vector3) Eyes(float f)
        {
            if (f > Meet + .85f) { var u = Mathf.InverseLerp(Meet + .85f, L3, f); var k = u * u * (3 - 2 * u); return (mid.TransformPoint(Vector3.Lerp(Vector3.Lerp(X(-9.5f, 5.2f, -19), X(-6.4f, 2.6f, -4.5f), Mathf.Clamp01(k * 1.7f)), X(-3.0f, 1.86f, .1f), U.Smooth(.42f, 1, u))), coach.TransformPoint(Vector3.Lerp(X(0, 1.3f, 0), X(0, 1.72f, .02f), k))); }
            var near = U.Smooth(Meet - 4.5f, Meet - 1.4f, f); var eye = X(Mathf.Lerp(0, -2.4f, near) + 1.2f * Mathf.Sin(f * .25f), Top + 5.3f + .5f * Mathf.Sin(f * .4f) - 2.6f * near, Eye(Mathf.Min(f, Meet - .5f))); var ahead = eye + X(0, Mathf.Lerp(-.6f, 0, U.Smooth(3, 6, f)), -60);
            var c = transform.InverseTransformPoint(coach.TransformPoint(0, 1.5f, .4f)); return (W(eye), W(Vector3.Lerp(ahead, eye + (c - eye).normalized * 60, near)));
        }
        /// <summary>For pictures in the editor: puts everything where it is at a moment before the journey.</summary>
        public (Vector3, Vector3) Pose(float f) { Show(true); land.SetActive(false); titles.gameObject.SetActive(true); leg = 3; L = f; Place(0); var e = Eyes(f); Leave(); return e; }
        public void PoseCabin(float f) { Show(true); land.SetActive(true); titles.gameObject.SetActive(false); paper.gameObject.SetActive(true); leg = 4; L = f; Place(0); Leave(); }
        /// <summary>The names in the clouds, and the carriage that comes from the front.</summary>
        IEnumerator Overture()
        {
            if (T > .5f || !titles) yield break; T = 0; leg = 3; L = 0; indoor = .7f; land.SetActive(false); titles.gameObject.SetActive(true); h.Say(Controls.PadInUse ? "Hold the View button to skip" : "Tab to skip", 4); IEnumerator Until(float t) { while (L < t) yield return null; }
            // slowly on towards the names; between the mark and the word there is room for the camera
            Film(0, Meet + .85f, 44, 52, .25f, u => Eyes(u * (Meet + .85f))).still = true; Cursor.visible = false; { var e = Until(Meet - .55f); while (e.MoveNext()) yield return e.Current; }
            Sfx.Play("dragon_wing", rig.cam.transform.position + Vector3.up * 2, .7f, .6f); rig.Shake(.5f, .9f); { var e = Until(Meet + .85f); while (e.MoveNext()) yield return e.Current; }
            // behind it, closer and closer, and in at the window
            Film(Meet + .85f, L3, 40, 30, .35f, u => Eyes(Mathf.Lerp(Meet + .851f, L3, u))).still = true;
            { var e = Until(L3); while (e.MoveNext()) { if (tune) quiet = U.Smooth(L3, L3 - 3.5f, L); yield return e.Current; } }
            Cursor.visible = true; quiet = 1; land.SetActive(true); titles.gameObject.SetActive(false); Leave(); T = pell ? 0 : 15; if (tune && tune.clip) tune.time = T;
        }
        // the talk (leg 4): slow, along the same way, and it ends where the dragon comes over the mountain
        public const float L4 = 57.6f; const float Slow0 = 20, Slow1 = 567; [Tooltip("The third traveller, his newspaper and the places on it for his hands")] public Actor pell; public Transform paper, holdL, holdR; public OldMagic light;
        // where the light is while the student looks, measured from the carriage
        static readonly float[] DL = { 38, 74, 1, 34, 44, 60, 2.5f, 25, 49, 40, 1.5f, 17, 53, 30, 5, 10, 57, 26, 9, 4 };
        static float Up(float f, float a, float b) => U.Smooth(a, b, f);
        /// <summary>Where the newspaper is: up while he reads, turned to the others, then down on his knees. Measured from Mr. Pell.</summary>
        public static (Vector3, Quaternion) PaperAt(float f)
        {
            var show = Up(f, 9.7f, 10.9f) * (1 - Up(f, 18.3f, 19.6f)); var down = Up(f, 29.2f, 31.2f); var p = Vector3.Lerp(Vector3.Lerp(new Vector3(0, .82f, .22f), new Vector3(.05f, .87f, .29f), show), new Vector3(0, .66f, .20f), down); p.y += .006f * Mathf.Sin(f * 1.9f);
            return (p, Quaternion.Euler(0, 180, 0) * Quaternion.Euler(Mathf.Lerp(Mathf.Lerp(20, 6, show), 52, down) + 1.2f * Mathf.Sin(f * 1.3f), 16 * show, 1.5f * Mathf.Sin(f * .9f)));
        }
        public void Cabin(float f) { if (!paper) return; var (p, q) = PaperAt(f); paper.localPosition = p; paper.localRotation = q; if (light) light.transform.position = mid.TransformPoint(V(DL, f)); }
        /// <summary>Three people in the carriage: a newspaper, an old worry, and a light that only one of them can see.</summary>
        IEnumerator Talk(Face sf, Face tf, string who)
        {
            if (T > .5f || !pell) yield break; T = 15; leg = 4; L = 0; indoor = .35f; var pf = pell.GetComponent<Face>(); var n = 0; tuneAt = false; if (tune) tune.Stop(); paper.gameObject.SetActive(true); light.Clear(); pell.holdL = holdL; pell.holdR = holdR; pell.holdWant = 1; const string P = "Mr. Pell";
            Vector3 C(float x, float y, float z) => coach.TransformPoint(X(x, y, z)); Vector3 out1() => light.transform.position; void Eyes3(Vector3 s, Vector3 t, Vector3 p) { student.lookPoint = s; teacher.lookPoint = t; pell.lookPoint = p; student.lookWant = teacher.lookWant = pell.lookWant = 1; }
            Vector3 SH() => student.head.position; Vector3 TH() => teacher.head.position; Vector3 PH() => pell.head.position; void Say(int k, float at, string a, string w, float len) { if (n == k && L >= at) { n++; h.Talk(a, w, len); (a == "Student" ? student : a == P ? null : teacher)?.full.Play("q_Sitting_Talking_Loop", .4f, .4f, .8f); } } void Rest(Actor a) { if (a.full.Name != "q_Sitting_Idle_Loop") a.full.Play("q_Sitting_Idle_Loop", .5f, .4f, 1, 1.1f); }
            IEnumerator Until(float t, Action each) { while (L < t) { each(); yield return null; } }
            // a --- from the window: all three
            pf.mood = Face.Mood.Warm; pf.moodAmount = .7f; Window(true); Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 0, 3.5f, 40, 53, .06f, .15f).path = u => { var q = 1 - Mathf.Pow(1 - u, 2.4f); return (C(Mathf.Lerp(-2.30f, -.93f, q), 1.86f, Mathf.Lerp(-.06f, -.12f, q)), C(0, 1.72f, .05f)); };
            { var e = Until(3.5f, () => { Say(0, .7f, P, "So this is the one who's starting late.", 2.7f); Eyes3(PH(), SH(), SH()); }); while (e.MoveNext()) yield return e.Current; }
            // b --- past the student's shoulder at the two of them
            Window(false);
            tf.mood = Face.Mood.Warm; Shot(coach, X(-.34f, 2.0f, -.84f), X(-.10f, 1.74f, .6f), X(-.36f, 1.98f, -.78f), X(-.12f, 1.75f, .6f), 3.5f, 8.4f, 50, 47, .06f, .3f);
            { var e = Until(8.4f, () => { Say(1, 3.8f, who, "Late, yes. Slow, no. You'd be surprised.", 4.6f); if (L > 8) Rest(teacher); Eyes3(TH(), L < 6.2f ? PH() : SH(), TH()); }); while (e.MoveNext()) yield return e.Current; }
            // c --- the student, a little proud
            sf.mood = Face.Mood.Warm; Shot(coach, X(-.12f, 1.93f, .46f), X(.10f, 1.84f, -.60f), X(-.10f, 1.92f, .40f), X(.10f, 1.85f, -.60f), 8.4f, 9.9f, 36, 35, .06f, .3f); { var e = Until(9.9f, () => Eyes3(TH(), SH(), paper.position)); while (e.MoveNext()) yield return e.Current; }
            // d --- the front page
            sf.mood = Face.Mood.Calm; pf.mood = Face.Mood.Worried; Shot(paper, X(.10f, .08f, -.62f), X(.13f, .03f, 0), X(.155f, .075f, -.43f), X(.16f, .055f, 0), 9.9f, 14.4f, 40, 36, .05f, .22f).lookOn = paper;
            { var e = Until(14.4f, () => { Say(2, 10.0f, P, "Here. This morning's Lantern. Look at that.", 2.8f); Say(3, 13.2f, who, "Dragon over the North Pass. Oh, they see something every winter.", 5.3f); Eyes3(paper.position, paper.position, SH()); }); while (e.MoveNext()) yield return e.Current; }
            // e --- the professor is amused
            Shot(coach, X(.14f, 1.90f, -.24f), X(-.30f, 1.88f, .55f), X(.10f, 1.90f, -.18f), X(-.30f, 1.89f, .55f), 14.4f, 18.5f, 34, 32, .06f, .3f); { var e = Until(18.5f, () => Eyes3(TH(), L < 16.4f ? paper.position : PH(), TH())); while (e.MoveNext()) yield return e.Current; }
            // f --- Mr. Pell is not
            Rest(teacher); tf.moodAmount = .5f; Shot(coach, X(-.22f, 1.92f, -.30f), X(.30f, 1.86f, .55f), X(-.16f, 1.91f, -.20f), X(.30f, 1.87f, .55f), 18.5f, 23.6f, 36, 31, .06f, .3f);
            { var e = Until(23.6f, () => { Say(4, 18.7f, P, "Not like this. Three villages. Three. And do you know what the council said? A story for children.", 9.5f); Eyes3(PH(), PH(), L < 21 ? TH() : SH()); }); while (e.MoveNext()) yield return e.Current; }
            sf.mood = Face.Mood.Worried; sf.moodAmount = .6f; Shot(coach, X(-.12f, 1.92f, .44f), X(.10f, 1.86f, -.60f), X(-.10f, 1.92f, .36f), X(.10f, 1.86f, -.60f), 23.6f, 25.6f, 34, 32, .06f, .3f); { var e = Until(25.6f, () => Eyes3(PH(), PH(), SH())); while (e.MoveNext()) yield return e.Current; }
            Shot(coach, X(-.16f, 1.91f, -.16f), X(.30f, 1.87f, .55f), X(-.12f, 1.91f, -.12f), X(.30f, 1.87f, .55f), 25.6f, 28.4f, 32, 30, .06f, .3f); { var e = Until(28.4f, () => Eyes3(PH(), PH(), TH())); while (e.MoveNext()) yield return e.Current; }
            Shot(coach, X(-.34f, 2.0f, -.84f), X(-.10f, 1.74f, .6f), X(-.33f, 1.98f, -.76f), X(-.10f, 1.75f, .6f), 28.4f, 31.8f, 46, 44, .06f, .3f); { var e = Until(31.8f, () => { Say(5, 28.6f, who, "Hah. Well... and you? What do you say it is?", 3.1f); Eyes3(PH(), PH(), TH()); }); while (e.MoveNext()) yield return e.Current; }
            Rest(teacher); pf.mood = Face.Mood.Worried; pf.moodAmount = 1; Shot(coach, X(-.14f, 1.90f, -.14f), X(.30f, 1.86f, .55f), X(-.06f, 1.90f, -.04f), X(.30f, 1.87f, .55f), 31.8f, 36.2f, 33, 28, .06f, .25f); { var e = Until(36.2f, () => { Say(6, 32.6f, P, "I think... it's looking for something.", 4.2f); Eyes3(PH(), PH(), L < 33.6f ? paper.position : TH()); }); while (e.MoveNext()) yield return e.Current; }
            tf.mood = Face.Mood.Worried; tf.moodAmount = .9f; Shot(coach, X(.10f, 1.90f, -.16f), X(-.30f, 1.89f, .55f), X(.06f, 1.90f, -.10f), X(-.30f, 1.89f, .55f), 36.2f, 38.9f, 32, 29, .06f, .2f); { var e = Until(38.9f, () => { Say(7, 36.5f, who, "[quietly] Looking for what?".Substring(10), 2.1f); Eyes3(L < 37.8f ? TH() : C(1.6f, 1.9f, .1f), PH(), TH()); }); while (e.MoveNext()) yield return e.Current; }
            // g --- over the student's shoulder, out of the window
            Rest(teacher); sf.mood = Face.Mood.Wonder; sf.moodAmount = .7f; light.show = 1; void Turn(float w) { var a = Up(L, 38.9f, 40.4f) * w; student.spineAdd = X(9 * a, 34 * a, 0); } indoor = .5f; var blue = new GameObject("Strange light").AddComponent<Light>(); blue.transform.SetParent(coach, false); blue.transform.localPosition = X(1.25f, 2.02f, .10f); blue.type = LightType.Point; blue.color = new Color(.42f, .74f, 1f); blue.range = 3.2f; blue.intensity = 0; blue.shadows = LightShadows.None; Shot(coach, X(.60f, 1.93f, .06f), X(.14f, 1.86f, -.50f), X(.54f, 1.92f, -.03f), X(.15f, 1.865f, -.49f), 38.9f, 45.2f, 35, 29, .06f, .3f);
            { var e = Until(45.2f, () => { Turn(1); blue.intensity = 2.6f * Up(L, 40.2f, 42.2f) * (.78f + .22f * Mathf.Sin(L * 2.3f)); Say(8, 41.3f, "Student", "Wait... Professor? What's that light?", 3.6f); Eyes3(out1(), SH(), TH()); }); while (e.MoveNext()) yield return e.Current; }
            Destroy(blue.gameObject); Rest(student); tf.mood = Face.Mood.Calm; Shot(coach, X(.12f, 1.90f, -.20f), X(-.28f, 1.88f, .55f), X(.10f, 1.90f, -.16f), X(-.26f, 1.88f, .55f), 45.2f, 47.2f, 36, 34, .06f, .3f); { var e = Until(47.2f, () => { Turn(1); var a = Up(L, 45.4f, 46.4f); teacher.spineAdd = X(12 * a, -20 * a, 0); Say(9, 45.4f, who, "Hm? What light?", 1.6f); Eyes3(out1(), Vector3.Lerp(SH(), C(3, 1.9f, .4f), a), SH()); }); while (e.MoveNext()) yield return e.Current; }
            // h --- what the student sees
            indoor = .75f; { var s = Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 47.2f, 52.4f, 46, 32, .06f, .35f); s.path = u => (C(Mathf.Lerp(.42f, .62f, u), 1.90f, Mathf.Lerp(-.34f, -.22f, u)), out1()); } { var e = Until(52.4f, () => { Turn(1); teacher.spineAdd = X(12, -20, 0); Say(10, 47.4f, "Student", "There. In the clouds. It's... it's moving.", 4.9f); Eyes3(out1(), C(3, 1.9f, .4f), SH()); }); while (e.MoveNext()) yield return e.Current; }
            // i --- the professor sees something else
            Rest(student); indoor = .4f; var heard = false; Shot(coach, X(.16f, 1.90f, -.12f), X(-.22f, 1.88f, .52f), X(.10f, 1.90f, -.02f), X(-.22f, 1.89f, .52f), 52.4f, L4, 36, 29, .06f, .4f);
            { var e = Until(L4, () => { Turn(1); Say(11, 52.6f, who, "I don't see any... oh no. Get down. Get down, both of you!", 5.0f); var a = Up(L, 54.0f, 54.5f); if (!heard && L > 53.9f) { heard = true; light.show = 0; Sfx.Play("dragon_far", W(Way(L) + X(-120, 40, 160)), 1); shade = 1; jolt = .8f; tf.mood = Face.Mood.Alert; tf.moodAmount = 1.3f; pf.mood = sf.mood = Face.Mood.Alert; pf.moodAmount = sf.moodAmount = 1; } var b = Up(L, 54.9f, 55.3f); teacher.spineAdd = Vector3.Lerp(Vector3.Lerp(X(12, -20, 0), X(4, 24, 0), a), X(8, -6, 0), b); Eyes3(L < 54.6f ? out1() : TH(), Vector3.Lerp(Vector3.Lerp(C(3, 1.9f, .4f), C(-3, 2.3f, -1.5f), a), SH(), b), L < 54.6f ? SH() : TH()); }); while (e.MoveNext()) yield return e.Current; }
            Rest(teacher); student.spineAdd = teacher.spineAdd = Vector3.zero; pell.holdWant = 0; paper.gameObject.SetActive(false); light.Clear(); Leave(); T = 39.4f; if (tune && tune.clip) { tune.time = T; if (!tune.isPlaying) tune.Play(); }
        }
        bool tuneAt;
        // the end of the journey (leg 5): the front half breaks away with Mr. Pell, the rest falls, and the old light catches the student
        public const float L5 = 18.6f, Break = 4.6f, Out = 10; [Tooltip("The part of the carriage that is torn off, with everything on it")] public Transform front;
        static Vector3 Calm(float t) { var z = Along(t); return new Vector3(26 * Mathf.Sin(z * .0042f) + Side(t), High(t), z); }
        public static readonly Vector3 Rest0 = new Vector3(-8.5f, -28.6f, 1387.6f);          // where the student is laid down: a ledge on the side of the mountain
        static float Height(float f) => K(f, Out, 96, 12.4f, 62, 14.6f, 24, 15.5f, 6, 16.2f, 2.6f, 17.3f, 1.7f, L5, .55f);
        static Vector3 Falling(float f) { var h = Height(f); return Rest0 + new Vector3(-.10f * h + .5f * Mathf.Sin(f * 1.7f), h, -.16f * h); }
        static Vector3 WayDown(float f)
        {
            if (f > Out) return Falling(f) + new Vector3(5 + .5f * (f - Out), 13 + 1.2f * (f - Out), 9); const float t0 = 57.3f, r = .5f; if (f < 5) return Calm(t0 + r * f); var a = Calm(t0 + r * 5); var v = (a - Calm(t0 + r * 5 - .1f)) / .1f * r; var u = f - 5; return a + v * u + Vector3.down * (2.4f * u * u);
        }
        static readonly float[] DK = { 0, 5, 12, -7, 1.8f, 2, 8.5f, -4.5f, 3.2f, -.4f, 4.9f, -2.0f, 4.6f, -.4f, 4.7f, -1.6f };
        /// <summary>The torn-off front and the dragon that carries it.</summary>
        void Torn(float f, float dt)
        {
            var u = Mathf.Max(f - Break, 0); var give = .10f * U.Smooth(3.4f, Break, f); var far = f > Out ? 0 : 1; if (front.gameObject.activeSelf != far > 0) front.gameObject.SetActive(far > 0); if (drake.gameObject.activeSelf != far > 0) drake.gameObject.SetActive(far > 0); if (far == 0) return;
            front.localPosition = new Vector3(.9f * u + .02f * U.Noise(f * 13, 2) * give * 10, .5f * u + 1.5f * u * u + give, 2.4f * u + .7f * u * u + give); front.localRotation = Quaternion.Euler(-16 * Mathf.Min(u, 2.2f) - 14 * give, 9 * u, 11 * Mathf.Min(u, 2.5f) + 2 * U.Noise(f * 9, 5) * give * 10);
            var p = transform.InverseTransformPoint(front.position); var d = p + V(DK, Mathf.Min(f, Break)); var v = (Way(f + .1f) - Way(f - .1f)) / .2f + new Vector3(.9f, 3 * u, 3) * Mathf.Clamp01(u); var flat = new Vector3(v.x, v.y * .4f, v.z); var q = Quaternion.LookRotation(flat); drakeTurn = dt > 0 && wasPart == 15 ? Quaternion.Slerp(drakeTurn, q, 1 - Mathf.Exp(-5 * dt)) : q; wasPart = 15; const float size = 1.5f; drake.claws = U.Smooth(2.0f, 3.2f, f); drake.transform.localScale = Vector3.one * size; drake.transform.localPosition = d + (size - 1) * (drake.claws * 2.1f * Vector3.up - (1 - drake.claws) * 8.15f * (drakeTurn * Vector3.forward)); drake.transform.localRotation = drakeTurn;
            drake.look = coach.TransformPoint(0, 1.4f, 0); drake.power = 1.1f; drake.beat = 1; drake.spread = 1; drake.jawWant = f > 3 && f < 6.4f ? 1 : .1f;
        }
        /// <summary>The student in the air, and the light that comes up to meet him.</summary>
        void Drop()
        {
            var soft = U.Smooth(15.2f, 16.6f, L); var still = 1 - soft; student.transform.localPosition = Falling(L); student.transform.localRotation = Quaternion.Euler(-78 + 13 * still * Mathf.Sin(L * 1.9f), 150 + 26 * still * (L - Out) * Mathf.Exp(-.1f * (L - Out)), 16 * still * Mathf.Sin(L * 1.4f)); student.spineAdd = X(-10 * soft, 15 * still * Mathf.Sin(L * 5.1f), 10 * still * Mathf.Sin(L * 4.2f));
            // the professor falls beside him and reaches for him
            teacher.transform.localPosition = Falling(L) + Beside(L); teacher.transform.localRotation = Quaternion.Euler(-52 + 20 * soft + 9 * still * Mathf.Sin(L * 1.6f + 1), 214 - 12 * still * (L - Out) * Mathf.Exp(-.1f * (L - Out)), -14 * still * Mathf.Sin(L * 1.3f + 2)); teacher.spineAdd = X(16 * still, -10 * still * Mathf.Sin(L * 4.6f), 8 * still * Mathf.Sin(L * 3.9f)); { var to = student.head ? student.head.position : W(Falling(L)); teacher.aimPoint = to; teacher.aimDir = (to - (teacher.head ? teacher.head.position : W(Falling(L) + Beside(L)))).normalized; teacher.wandWant = still; teacher.lookPoint = to; teacher.lookWant = student.lookWant = 1; student.lookPoint = L < 13.6f ? (teacher.head ? teacher.head.position : to) : light.transform.position; }
            light.transform.position = W(Falling(L) + Vector3.up * Mathf.Lerp(-19, -.35f, U.Smooth(12.4f, 15.3f, L))); if (glowA) { glowA.transform.position = W(Falling(L) + X(-3.2f, 3.4f, -3.6f)); glowB.transform.position = light.transform.position + Vector3.up * .8f; glowB.intensity = 34 * U.Smooth(12.4f, 14.6f, L) * (1 - .75f * U.Smooth(17.2f, L5, L)); }
        }
        /// <summary>Where the professor is while they fall, measured from the student: closer and closer, but never close enough.</summary>
        static Vector3 Beside(float f) { var k = U.Smooth(Out, 13.4f, f); var apart = U.Smooth(14.2f, 16.4f, f); return Vector3.Lerp(Vector3.Lerp(X(2.5f, 1.7f, 1.2f), X(1.35f, .55f, .75f), k), X(2.3f, .55f, .9f), apart) + X(.10f * Mathf.Sin(f * 2.1f), .14f * Mathf.Sin(f * 1.7f + 1), 0); }
        Light glowA, glowB;
        /// <summary>Moonlight on the falling student, and what the old light throws on the rocks.</summary>
        GameObject Glow()
        {
            var g = new GameObject("Glow"); g.transform.SetParent(transform, false); Light N(Color c, float power, float range) { var l = new GameObject("light").AddComponent<Light>(); l.transform.SetParent(g.transform, false); l.type = LightType.Point; l.color = c; l.intensity = power; l.range = range; l.shadows = LightShadows.None; return l; } glowA = N(new Color(.62f, .74f, 1f), 46, 18); glowB = N(new Color(.42f, .74f, 1f), 0, 30); return g;
        }
        (Vector3, Vector3) FallFirst(float u) => (W(Falling(L) + Vector3.Lerp(X(-2.3f, 3.0f, -1.6f), X(-2.7f, 3.7f, -1.9f), u)), W(Falling(L) + X(.45f, 1.25f, .4f)));
        (Vector3, Vector3) FallSide(float u) => (W(Falling(L) + Vector3.Lerp(X(-2.9f, 1.5f, -2.6f), X(-2.7f, .8f, -2.9f), u)), W(Falling(L) + X(.6f, Mathf.Lerp(.3f, -.4f, u), .3f)));
        (Vector3, Vector3) FallEnd(float u) => (W(Rest0 + Vector3.Lerp(X(-4.4f, 1.9f, -3.9f), X(-2.7f, 1.7f, -2.5f), U.Ease(u))), W(Falling(L) + X(0, .15f * u, 0)));
        /// <summary>For pictures without playing: one moment of the fall and where the camera is.</summary>
        public (Vector3, Vector3) PoseFall(float f)
        {
            Show(true); land.SetActive(true); titles.gameObject.SetActive(false); leg = 5; L = f; Place(0); student.transform.SetParent(transform, true); teacher.transform.SetParent(transform, true); var g = Glow(); Drop(); light.size = 2.6f; light.show = 1; var c = f < 12.4f ? FallFirst(Mathf.Clamp01((f - Out) / (12.4f - Out))) : f < 14.8f ? FallSide((f - 12.4f) / 2.4f) : FallEnd((f - 14.8f) / (L5 - 14.8f)); Leave(); return c;
        }
        /// <summary>From the strike to the ground.</summary>
        IEnumerator Fall(Face sf, Face tf, string who)
        {
            if (T > 57.8f || !front) yield break; leg = 5; L = 0; indoor = .6f; cast = -1; teacher.wandWant = 0; teacher.gesture = null; teacher.strain = 0; var pf = pell.GetComponent<Face>(); sf.mood = tf.mood = pf.mood = Face.Mood.Fear; sf.moodAmount = tf.moodAmount = pf.moodAmount = 1; const string P = "Mr. Pell"; var n = 0;
            var s1 = s0; var tp = teacher.transform.parent; var t1 = tp.InverseTransformPoint(coach.TransformPoint(-.34f, .735f, -.49f)); teacher.transform.rotation = coach.rotation; void Say(int k, float at, string a, string w, float len) { if (n == k && L >= at) { n++; h.Talk(a, w, len); } } var seat = student.transform.localRotation;
            void Shake(float w) { var y = Mathf.Sin(L * 4.3f); student.transform.localPosition = s1 + X(.05f * y, 0, .03f) * w; teacher.transform.localPosition = t1 + X(.04f * y, 0, 0) * w; pell.transform.localPosition = p0 + X(-.03f * y, 0, 0) * w; student.spineAdd = X(12, 10 * y, -14 * y) * w; teacher.spineAdd = X(9, 14, -12 * y) * w; pell.spineAdd = X(14 + 5 * y, 0, 13 * y) * w; student.lookWant = teacher.lookWant = pell.lookWant = 1; } IEnumerator Until(float t, Action each) { while (L < t) { each(); yield return null; } }
            // a --- the two of them, close together
            rig.Shake(1.2f, 3); jolt = 1; Shot(coach, X(-.06f, 1.92f, .42f), X(-.12f, 1.83f, -.6f), X(-.10f, 1.90f, .30f), X(-.12f, 1.83f, -.6f), 0, 3.2f, 50, 46, .06f, 1.3f).stick = .4f;
            { var e = Until(3.2f, () => { Shake(.6f); Say(0, .4f, who, "I know! Hold on to something!", 2.1f); student.lookPoint = L < 1.6f ? teacher.head.position : coach.TransformPoint(.2f, 3, 1); teacher.lookPoint = coach.TransformPoint(.1f, 3.2f, .8f); pell.lookPoint = coach.TransformPoint(0, 3.4f, .6f); }); while (e.MoveNext()) yield return e.Current; }
            // b --- the front tears away in front of their eyes
            var gone = false; { var s = Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 3.2f, 7.0f, 56, 48, .06f, 1.1f); s.stick = .6f; s.path = u => { var q = U.Smooth(.16f, .42f, u); var o = U.Smooth(.52f, .82f, u); return (coach.TransformPoint(X(-.12f, Mathf.Lerp(2.05f, 1.97f, q) - .32f * o, Mathf.Lerp(-.90f, -.34f, q) + .36f * o)), pell.head.position); }; }
            { var e = Until(7.0f, () => { Shake(.4f); Say(1, 3.3f, P, "The front's coming loose! Varen! Varen!", 3.7f); student.lookPoint = teacher.lookPoint = pell.head.position; pell.lookPoint = teacher.head.position; pell.holdL = pell.holdR = null; if (!gone && L > Break) { gone = true; jolt = 1.5f; rig.Shake(1.8f, 1.6f); Sfx.Play("coach_break", coach.TransformPoint(0, 1.2f, .3f), 1, .9f); Sfx.Play("dragon_roar", drake.Head, 1); indoor = 1; } }); while (e.MoveNext()) yield return e.Current; }
            // c --- from outside: up with the dragon goes one half, down goes the other
            Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 7.0f, Out, 48, 56, .3f, .9f).path = u => (W(Way(L) + Vector3.Lerp(X(-15, 5, 13), X(-17, 9, 9), u)), Vector3.Lerp(coach.TransformPoint(0, 1.3f, 0), front.position, Mathf.Lerp(.5f, .32f, u)));
            { var e = Until(Out, () => { Shake(1); Say(2, 7.15f, who, "Pell! No... Pell!", 3.0f); teacher.lookPoint = student.lookPoint = pell.head.position; pell.lookPoint = coach.position; }); while (e.MoveNext()) yield return e.Current; }
            // d --- the student falls
            student.transform.SetParent(transform, true); student.full.Play("q_Jump_Loop", .1f, .3f, 1.25f); teacher.transform.SetParent(transform, true); teacher.full.Play("q_Jump_Loop", .1f, .3f, 1.05f, .35f); student.spineAdd = Vector3.zero; student.lookWant = 0;
            Drop(); if (air) air.pitch = 1.3f; var glow = Glow(); Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, Out, 12.4f, 48, 52, .1f, 1.2f).path = FallFirst;
            { var e = Until(12.4f, () => { Drop(); Say(3, 10.2f, "Student", "Professor! Professor Varen!", 1.9f); Say(4, 11.7f, who, "Give me your hand!", 1.6f); }); while (e.MoveNext()) yield return e.Current; }
            // e --- beside him, the rocks come up; something bright wakes below
            light.size = 2.6f; light.Clear(); light.show = 1; Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 12.4f, 14.8f, 52, 46, .1f, 1.1f).path = FallSide;
            { var e = Until(14.8f, Drop); while (e.MoveNext()) yield return e.Current; }
            // f --- the light catches him, just above the stones
            if (tune) quiet = .5f; var caught = false; Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 14.8f, L5, 54, 40, .1f, .5f).path = FallEnd;
            { var e = Until(L5, () => { Drop(); if (!caught && L > 15.45f) { caught = true; Sfx.Play("shield_up", W(Rest0), 1, .7f); Fx.Flash(W(Falling(L)), new Color(.45f, .75f, 1f), 22, 9, .8f); rig.Shake(.5f, .6f); sf.mood = Face.Mood.Wonder; } if (L > 17.3f) { light.show = 0; sf.mood = Face.Mood.Asleep; } }); while (e.MoveNext()) yield return e.Current; }
            if (glow) Destroy(glow); light.Clear(); light.size = 5; quiet = 1; student.transform.SetParent(seatS, false); student.transform.localRotation = seat; teacher.transform.SetParent(tp, false); teacher.transform.localPosition = t0; teacher.transform.localRotation = tq; teacher.wandWant = 0; teacher.aimPoint = null; teacher.spineAdd = Vector3.zero; Leave(); T = End;
        }
        Vector3 p0; Quaternion tq, sq; Transform seatS, seatT;      // what the bodies of the student and the professor hang on: each has its own seat in the carriage
        float quiet = 1;
        /// <summary>One more breath, straight at them, and the shield holds.</summary>
        IEnumerator Against(Face sf, Face tf)
        {
            if (T > C2 + .5f) yield break; T = C2; if (cast < 0) { cast = 0; } shieldWant = 1; shieldUp = 1; leg = 2; L = 0; indoor = 1; var went = false; Shot(mid, X(11.5f, 4.6f, 5.5f), X(0, 1.8f, -5), X(10.4f, 3.4f, 7.5f), X(0, 1.6f, -4.2f), 0, 2.0f, 54, 50, .3f, 1.0f);
            while (L < 2.0f) { if (!went && L > .35f) { went = true; Roar(1); hitAt = X(.5f, 1.6f, -4.1f); } if (went && hitT > .32f && L > .75f) { hitT = 0; hitAt = X(.5f + .9f * U.Noise(L * 5, 2), 1.7f + .8f * U.Noise(L * 5, 7), -4.1f); jolt = Mathf.Max(jolt, .55f); } yield return null; }
            indoor = .5f; Shot(coach, X(-.16f, 1.84f, -.50f), X(.0f, 1.96f, .62f), X(-.12f, 1.86f, -.42f), X(.0f, 1.98f, .62f), 2.0f, L2, 52, 48, .06f, 1.4f); while (L < L2) { if (hitT > .4f) { hitT = 0; jolt = Mathf.Max(jolt, .6f); } yield return null; }
            late += L2; Leave();
        }

        IEnumerator Scene()
        {
            var sf = student.GetComponent<Face>(); var tf = teacher.GetComponent<Face>(); sf.mood = Face.Mood.Calm; tf.mood = Face.Mood.Calm; string who = Level.I && Level.I.guide ? Level.I.guide.title : "Professor"; void Look(Actor a, Vector3 at, float w = 1) { a.lookPoint = at; a.lookWant = w; }
            { var e = Overture(); while (e.MoveNext()) yield return e.Current; }
            { var e = Talk(sf, tf, who); while (e.MoveNext()) yield return e.Current; }
            // 1 --- mountains, clouds, a small thing flying
            Shot(transform, X(-37, 5.5f, -300), X(-12, 1.5f, -230), X(-33, 13, -236), X(4, -1, -60), 0, 9.2f, 58, 46, .3f); while (T < 1.4f) yield return null; if (T < 6) h.Say(Controls.PadInUse ? "Hold the View button to skip" : "Tab to skip", 4); while (T < 2.4f) yield return null; S(2.4f, "birds", W(X(-30, -2, -245)), .8f); while (T < 9.2f) yield return null;
            // 2 --- beside it: the sails work
            Shot(mid, X(-7.6f, 1.2f, 6.4f), X(0, 1.5f, .2f), X(-8.6f, 2.6f, -2.4f), X(0, 1.4f, .4f), 9.2f, 15, 44, 42, .3f); while (T < 15) yield return null;
            // 3 --- inside: nearly there
            indoor = .35f; Look(student, coach.TransformPoint(.05f, 1.92f, .62f)); Look(teacher, coach.TransformPoint(.02f, 1.86f, -.6f)); Window(true); Shot(coach, X(-1.50f, 1.84f, .06f), X(0, 1.71f, 0), X(-1.22f, 1.83f, -.04f), X(0, 1.71f, -.02f), 15, 21.4f, 42, 42, .06f, .15f); while (T < 15.8f) yield return null; h.Talk(who, "Our journey is almost complete. Beyond those peaks lies the academy.", 5.2f); teacher.full.Play("q_Sitting_Talking_Loop", .4f, .4f, .9f); while (T < 21.4f) { Look(student, coach.TransformPoint(.05f, 1.92f, .62f)); Look(teacher, coach.TransformPoint(.02f, 1.86f, -.6f)); yield return null; }
            Window(false);
            // 4 --- the student cannot stop looking out
            sf.mood = Face.Mood.Wonder; teacher.full.Play("q_Sitting_Idle_Loop", .4f, .4f, 1, 1.3f); Shot(coach, X(.30f, 1.96f, .42f), X(.02f, 1.84f, -.62f), X(.36f, 1.92f, .34f), X(.03f, 1.85f, -.62f), 21.4f, 26.4f, 36, 33, .06f, .3f); var said = false; while (T < 26.4f) { if (!said && T > 21.9f) { said = true; h.Talk("Student", "I've read about it all my life. I never thought I'd see it.", 4.4f); } Look(student, W(X(440, 210, 1690))); yield return null; }
            // 5 --- the academy, barely there
            indoor = .8f; Shot(mid, X(3.6f, 2.2f, 1.0f), X(0, 0, 0), X(4.2f, 2.6f, 2.0f), X(0, 0, 0), 26.4f, 33, 27, 22, .3f, .4f).path = null; { var s = rig.Current; s.on = null; s.path = u => (mid.TransformPoint(Vector3.Lerp(X(3.6f, 2.2f, 1), X(4.6f, 3.0f, 2.4f), u)), W(Vector3.Lerp(X(400, 176, 1690), X(432, 206, 1690), u))); } while (T < 33) yield return null;
            // 6 --- a sound that does not belong here
            indoor = .3f; tf.mood = Face.Mood.Alert; S(33, "dragon_far", W(X(-300, 60, 300)), 1); jolt = .8f; shade = 1; Shot(coach, X(-.30f, 1.90f, -.36f), X(.02f, 1.92f, .62f), X(-.27f, 1.92f, -.22f), X(.02f, 1.94f, .62f), 33, 39.4f, 40, 35, .06f, .5f); while (T < 34.2f) { Look(teacher, coach.TransformPoint(-1.2f, 2.0f, -4)); yield return null; } sf.mood = Face.Mood.Worried; while (T < 35.2f) { Look(teacher, coach.TransformPoint(-1.6f, 2.0f, -4)); yield return null; } tf.mood = Face.Mood.Stern; h.Talk(who, "Stay inside. Something is following us.", 2.9f); said = false; while (T < 39.4f) { if (!said && T > 38.42f) { said = true; h.Talk("Student", "What is it?", 1.3f); } Look(teacher, T < 37.6f ? student.head.position : coach.TransformPoint(-1.6f, 2.1f, -4)); Look(student, teacher.head.position); yield return null; }
            // 7 --- it comes over the shoulder of the mountain
            indoor = 1; { var ridge = X(-392, 200, 404); Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 39.4f, Leap, 13.5f, 17, .3f, .35f).path = u => (mid.TransformPoint(Vector3.Lerp(X(-9, 3.4f, 4), X(-9, 4.0f, 6), u)), W(Vector3.Lerp(ridge, transform.InverseTransformPoint(drake.transform.position) + X(0, 6, 0), .15f + .75f * U.Smooth(.30f, .75f, u)))); } while (T < 41.2f) yield return null; S(41.2f, "dragon_roar", rig.cam.transform.position + (drake.transform.position - rig.cam.transform.position).normalized * 14, 1); while (T < Leap) yield return null;
            // 7b --- it dives after the carriage
            Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, Leap, 45.2f, 44, 38, .3f, .8f).path = u => (mid.TransformPoint(Vector3.Lerp(X(5.2f, .6f, 13.5f), X(4.2f, 1.2f, 15.5f), u)), Vector3.Lerp(coach.TransformPoint(0, 1.6f, 0), drake.transform.position, .10f)); while (T < 45.2f) yield return null;
            // 8 --- on its shoulder, the carriage grows
            Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, 45.2f, 50.2f, 52, 46, .3f, .8f).path = u => (drake.transform.TransformPoint(Vector3.Lerp(X(-3.9f, 4.5f, -5.0f), X(-3.3f, 3.7f, -2.4f), u)), Vector3.Lerp(drake.Head, coach.TransformPoint(0, 1.4f, 0), .88f)); while (T < 48.6f) yield return null; S(48.6f, "dragon_roar", drake.Head, 1, 1.06f); while (T < 50.2f) yield return null;
            // 8b --- fire
            { var e = Chase(sf, tf, who); while (e.MoveNext()) yield return e.Current; }
            // 9 --- the shield
            indoor = .4f; cast = 0; Look(teacher, coach.TransformPoint(-1, 2.6f, -4)); sf.mood = tf.mood = Face.Mood.Fear; sf.moodAmount = 1; tf.moodAmount = .9f; if (pell) { pell.GetComponent<Face>().mood = Face.Mood.Fear; pell.lookPoint = teacher.head.position; } Shot(coach, X(-1.75f, 2.0f, -1.05f), X(-.42f, 1.86f, .42f), X(-1.55f, 1.98f, -.80f), X(-.42f, 1.88f, .42f), 50.2f, 52, 42, 38, .06f, .7f); while (T < 50.8f) { Look(student, teacher.head.position); yield return null; } shieldWant = 1; { var w = teacher.GetComponentInChildren<Wand>(true); if (w && w.tip) { Fx.Flash(w.tip.position, new Color(.34f, .72f, 1f), 16, 5, .7f); } } S(50.8f, "shield_up", coach.position, 1); while (T < 52) yield return null;
            // 9b --- the fire breaks on it
            { var e = Against(sf, tf); while (e.MoveNext()) yield return e.Current; }
            indoor = 1; Shot(mid, X(7.4f, 2.9f, 7.6f), X(0, 1.2f, -3.2f), X(8.2f, 2.5f, 6.0f), X(0, 1.4f, -4.4f), 52, 54.7f, 52, 50, .3f, .9f); while (T < 52.68f) yield return null; hitAt = X(.3f, .3f, -4.1f); hitT = 0; jolt = 1; S(52.7f, "shield_hit", coach.position, 1); S(52.7f, "dragon_roar", drake.Head, .7f, 1.15f); rig.Shake(1.1f, 1.1f); Fx.Flash(coach.TransformPoint(0, 1.5f, -4.4f), new Color(.34f, .72f, 1f), 40, 22, .4f); while (T < 53.5f) yield return null; h.Talk("Student", "The shield, it's breaking!", 1.8f); while (T < 54.7f) yield return null;
            // 10 --- it strikes from above
            Shot(mid, X(-11.5f, .5f, 8.0f), X(0, 4.6f, -1.5f), X(-10.6f, 1.6f, 10.8f), X(0, 3.0f, 1.0f), 54.7f, 57.3f, 60, 54, .3f, .9f); while (T < 55.75f) yield return null;
            shieldWant = 0; hitT = 0; hitAt = X(0, 3.6f, -.6f); torn = wheelOff = true; jolt = 1.5f; rig.Shake(1.7f, 1.6f); S(55.8f, "shield_hit", coach.position, 1, .8f); S(55.8f, "coach_break", coach.position, 1); S(55.8f, "dragon_roar", drake.Head, 1, .95f); Fx.Burst(coach.TransformPoint(0, 3.2f, -.4f), Vector3.up, new Color(.34f, .72f, 1f), 3.2f); while (T < 57.3f) yield return null;
            { var e = Fall(sf, tf, who); while (e.MoveNext()) yield return e.Current; }
            // 11 --- inside, everything slides
            if (T < End - .1f)
            {
            indoor = .6f; sf.mood = Face.Mood.Pain; tf.mood = Face.Mood.Stern; h.Talk(who, "I know! Hold on to something!", 2.1f); Shot(coach, X(-2.46f, 1.85f, .02f), X(0, 1.66f, 0), X(-2.43f, 1.75f, .06f), X(0, 1.62f, 0), 57.3f, Turn, 34, 31, 2.03f, 1.1f).stick = .2f; rig.Shake(1.3f, 3.4f); said = false; while (T < Turn) { if (!said && T > 59.3f) { said = true; h.Talk("Student", "Professor! Professor Varen!", 2.0f); } var u = U.Smooth(57.3f, 58.0f, T); var sway = Mathf.Sin((T - 57.3f) * 4.2f); student.transform.localPosition = s0 + X((.10f + .12f * sway) * u, -.04f * u, .10f * u); student.spineAdd = X(20 * u, 26 * u * sway, -30 * u * sway); teacher.transform.localPosition = t0 + X((.06f - .10f * sway) * u, 0, .02f); teacher.spineAdd = X(10 * u, -14 * u * sway, 24 * u * sway); Look(student, coach.TransformPoint(1, 1.4f, .4f)); Look(teacher, coach.TransformPoint(-1.4f, 2.4f, -1.5f)); yield return null; }
            // 12 --- the mountainside, seen from the rock it is coming to
            indoor = 1;             { var hit = Way(End); Shot(null, Vector3.zero, Vector3.forward, Vector3.zero, Vector3.forward, Turn, End, 13, 60, .3f, .7f).path = u => (W(hit + X(3.2f, 1.5f, -2.5f)), Vector3.Lerp(coach.TransformPoint(0, 1.6f, 0), drake.transform.position, .12f * (1 - u))); } while (T < 61.4f) yield return null; S(61.4f, "dragon_roar", rig.cam.transform.position + (drake.transform.position - rig.cam.transform.position).normalized * 20, .7f, .9f); while (T < End - .10f) { if (T > 63) rig.Shake(.5f + (T - 63), .5f); yield return null; }
            }
            h.Black(1, 0); S(End, "crash", null, .7f); while (T < End + 1.6f) yield return null; S(End + 1.6f, "wreck_settle", null, 1); while (T < End + 2.6f) yield return null; h.Card("WizWorld", "Chapter One", 3.4f); while (T < End + 4.2f) yield return null; S(End + 4.2f, "dragon_far", null, .5f, .85f); while (true) yield return null;
        }
    }
    /// <summary>Lets the sounds on this object die away, then removes it.</summary>
    public class FadeAway : MonoBehaviour
    {
        AudioSource[] a; float[] v; float t = 1;
        void Start() { a = GetComponents<AudioSource>(); v = System.Array.ConvertAll(a, x => x.volume); }
        void Update() { t -= Time.unscaledDeltaTime / .7f; for (var i = 0; i < a.Length; i++) if (a[i]) a[i].volume = v[i] * Mathf.Max(t, 0); if (t <= 0) Destroy(gameObject); }
    }
}
