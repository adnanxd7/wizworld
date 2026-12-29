using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Academy
{
    /// <summary>Moves a character's body: blended walking and running, layered actions, feet on uneven ground, looking, and the wand arm.</summary>
    [DefaultExecutionOrder(50)]
    public class Actor : MonoBehaviour
    {
        // ------------ what other scripts set
        public string[] gait = { "m_idle_neutral_01", "m_walk_slow_01", "m_walk_neutral", "m_run_neutral", "m_run_fast_01" };
        [NonSerialized] public float speed;            // metres per second along the hips' direction, negative walks backwards
        [NonSerialized] public float hipYaw;           // lower body turned away from the chest, degrees
        [NonSerialized] public float lean;             // sideways lean into a turn, degrees
        [NonSerialized] public bool grounded = true;
        public bool feet = true;
        public LayerMask ground = ~0; [Tooltip("1 while the body lies on the ground and must follow its slope")] [NonSerialized] public float lay, headRest;
        [NonSerialized] public Vector3 lookPoint; [NonSerialized] public float lookWant;       // 0 to 1
        [NonSerialized] public Vector3 aimDir = Vector3.forward; [NonSerialized] public Vector3? aimPoint; [NonSerialized] public float surge, turn;     // leaning into a start or a stop, degrees; turning on the spot, degrees per second
        [NonSerialized] public float wandWant;
        [NonSerialized] public Gesture gesture; [NonSerialized] public float gestureTime; [NonSerialized] public float strain;
        [NonSerialized] public Vector3 spineAdd; [NonSerialized] public float elbows;   // degrees the upper arms are brought forward, for sitting with a seat back behind
        [NonSerialized] public Transform holdL, holdR; [NonSerialized] public float holdWant; float holdW;      // places for both hands on something held; their forward is where the fingers point, their up is the side of the index finger
        public event Action<int, float> Step;          // foot (0 left, 1 right), how hard

        // ------------ body parts
        [NonSerialized] public Animator an; [NonSerialized] public Transform hips, chest, head, neck, handR, handL, grip, gripL, footL, footR; Transform sp0, sp1, uaR, faR, uaL, faL, ulL, llL, ulR, llR, eyeL, eyeR, clR;
        public Transform Eyes => head;

        PlayableGraph g; AnimationLayerMixerPlayable layers; AnimationMixerPlayable loco; AnimationClipPlayable[] cl; ClipBank.Entry[] en; float[] w; float cycle, idleTime; readonly List<Slot> slots = new List<Slot>();
        public Slot full, upper, left, right, fingersR, fingersL;
        float spin, qT = 1; Gesture qG; Gesture.Key qLast = Gesture.Rest, qFrom = Gesture.Rest; Vector3 smWand = Vector3.forward; float look, lookYaw, lookPitch, eyeYaw, eyePitch, wandW, hL, hR, hipDrop; bool stepL, stepR; Vector3 nL = Vector3.up, nR = Vector3.up; Vector3 smAim = Vector3.forward;

        /// <summary>One layer that crossfades between clips.</summary>
        public class Slot
        {
            internal AnimationMixerPlayable mix; internal PlayableGraph g; internal AnimationLayerMixerPlayable layers; internal int index; AnimationClipPlayable[] p = new AnimationClipPlayable[2]; int cur; float x = 1, fade = .2f, fadeOut = .25f, weight, want; bool hold; ClipBank.Entry item; float rate = 1; Action done;
            public string Name => want > 0 && item != null ? item.name : null; public float Weight => weight; public float Time => p[cur].IsValid() ? (float)p[cur].GetTime() : 0; public float Length => item != null ? item.clip.length : 0; public float Max = 1;
            public bool Busy => want > 0;
            public void Play(string clip, float fadeIn = .2f, float fadeOutTime = .25f, float speed = 1, float start = 0, bool holdEnd = false, Action onDone = null)
            {
                var it = ClipBank.Get[clip]; if (it == null) { Debug.LogWarning("no clip " + clip); return; }
                var nx = weight > .01f ? 1 - cur : cur; if (p[nx].IsValid()) { mix.DisconnectInput(nx); p[nx].Destroy(); }
                p[nx] = AnimationClipPlayable.Create(g, it.clip); p[nx].SetApplyFootIK(false); p[nx].SetTime(start); p[nx].SetSpeed(speed); g.Connect(p[nx], 0, mix, nx); x = nx == cur ? 1 : 0; cur = nx; item = it; fade = Mathf.Max(fadeIn, .001f); fadeOut = Mathf.Max(fadeOutTime, .001f); hold = holdEnd || it.loop; want = 1; rate = speed; done = onDone;
            }
            public void Stop(float f = .25f) { want = 0; fadeOut = Mathf.Max(f, .001f); done = null; }
            /// <summary>Goes to a moment of the movement and stays there.</summary>
            public void Seek(float s) { if (p[cur].IsValid()) { p[cur].SetSpeed(0); p[cur].SetTime(s); } }
            public void SetSpeed(float s) { if (p[cur].IsValid()) { p[cur].SetSpeed(s); rate = s; } }
            internal void Tick(float dt)
            {
                if (item != null && want > 0 && !hold && p[cur].IsValid() && Time >= item.clip.length - fadeOut * Mathf.Abs(rate)) { want = 0; var d = done; done = null; d?.Invoke(); }
                if (hold && item != null && !item.loop && p[cur].IsValid() && Time > item.clip.length) { p[cur].SetTime(item.clip.length); }
                x = Mathf.MoveTowards(x, 1, dt / fade); weight = Mathf.MoveTowards(weight, want, dt / (want > 0 ? fade : fadeOut)); var e = U.Ease(x); if (p[cur].IsValid()) mix.SetInputWeight(cur, e); if (p[1 - cur].IsValid()) mix.SetInputWeight(1 - cur, 1 - e);
                layers.SetInputWeight(index, U.Ease(weight) * Max);
            }
        }

        void Awake() { Build(); }
        public void Build()
        {
            if (g.IsValid()) return; an = GetComponentInChildren<Animator>(); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate; an.runtimeAnimatorController = null; Transform B(HumanBodyBones b) => an.GetBoneTransform(b);
            hips = B(HumanBodyBones.Hips); sp0 = B(HumanBodyBones.Spine); sp1 = B(HumanBodyBones.Chest); chest = B(HumanBodyBones.UpperChest); neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head); eyeL = B(HumanBodyBones.LeftEye); eyeR = B(HumanBodyBones.RightEye); clR = B(HumanBodyBones.RightShoulder);
            uaR = B(HumanBodyBones.RightUpperArm); faR = B(HumanBodyBones.RightLowerArm); handR = B(HumanBodyBones.RightHand); uaL = B(HumanBodyBones.LeftUpperArm); faL = B(HumanBodyBones.LeftLowerArm); handL = B(HumanBodyBones.LeftHand);
            ulL = B(HumanBodyBones.LeftUpperLeg); llL = B(HumanBodyBones.LeftLowerLeg); footL = B(HumanBodyBones.LeftFoot); ulR = B(HumanBodyBones.RightUpperLeg); llR = B(HumanBodyBones.RightLowerLeg); footR = B(HumanBodyBones.RightFoot);
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>()) { r.updateWhenOffscreen = true; }
            MakeGrips();
            g = PlayableGraph.Create(name); g.SetTimeUpdateMode(DirectorUpdateMode.GameTime); var bank = ClipBank.Get; layers = AnimationLayerMixerPlayable.Create(g, 7);
            loco = AnimationMixerPlayable.Create(g, 12); SetGait(gait); layers.ConnectInput(0, loco, 0, 1);
            Slot S(int i, AvatarMask m) { var s = new Slot { g = g, layers = layers, index = i, mix = AnimationMixerPlayable.Create(g, 2) }; layers.ConnectInput(i, s.mix, 0, 0); if (m) layers.SetLayerMaskFromAvatarMask((uint)i, m); slots.Add(s); return s; }
            full = S(1, null); upper = S(2, bank.upper); left = S(3, bank.leftArm); right = S(4, bank.rightArm); fingersR = S(5, bank.rightFingers); fingersL = S(6, bank.leftFingers);
            var o = AnimationPlayableOutput.Create(g, "body", an); o.SetSourcePlayable(layers); g.Play();
        }
        public void SetGait(params string[] names)
        {
            var bank = ClipBank.Get; if (cl != null) for (var i = 0; i < cl.Length; i++) { loco.DisconnectInput(i); cl[i].Destroy(); }
            gait = names; en = new ClipBank.Entry[names.Length]; cl = new AnimationClipPlayable[names.Length]; w = new float[names.Length];
            for (var i = 0; i < names.Length; i++) { en[i] = bank[names[i]]; cl[i] = AnimationClipPlayable.Create(g, en[i].clip); cl[i].SetApplyFootIK(false); cl[i].SetSpeed(0); g.Connect(cl[i], 0, loco, i); loco.SetInputWeight(i, i == 0 ? 1 : 0); }
        }
        void OnDestroy() { if (g.IsValid()) g.Destroy(); }

        void MakeGrips()
        {
            grip = handR.Find("WandGrip"); if (!grip) { grip = new GameObject("WandGrip").transform; grip.SetParent(handR, false); }
            gripL = handL.Find("LanternGrip"); if (!gripL) { gripL = new GameObject("LanternGrip").transform; gripL.SetParent(handL, false); }
            Vector3 L(Transform h, HumanBodyBones b) => h.InverseTransformPoint(an.GetBoneTransform(b).position);
            Vector3 ix = L(handR, HumanBodyBones.RightIndexProximal), li = L(handR, HumanBodyBones.RightLittleProximal), md = L(handR, HumanBodyBones.RightMiddleProximal), th = L(handR, HumanBodyBones.RightThumbProximal);
            var along = md.normalized; var across = (ix - li).normalized; var palm = Vector3.Cross(across, along).normalized; if (Vector3.Dot(th, palm) < 0) palm = -palm;       // palm points out of the hand towards the held thing
            grip.localPosition = md * .84f + palm * .027f + across * .006f; grip.localRotation = Quaternion.LookRotation((across * .42f + along * .90f + palm * .10f).normalized, -palm); Fist(along, across, palm);
            ix = L(handL, HumanBodyBones.LeftIndexProximal); li = L(handL, HumanBodyBones.LeftLittleProximal); md = L(handL, HumanBodyBones.LeftMiddleProximal); th = L(handL, HumanBodyBones.LeftThumbProximal); along = md.normalized; across = (ix - li).normalized; palm = Vector3.Cross(across, along).normalized; if (Vector3.Dot(th, palm) < 0) palm = -palm;
            gripL.localPosition = md * 1.02f + palm * .030f; gripL.localRotation = Quaternion.LookRotation(across, along);
        }

        // ------------ the wand hand: the fingers close around the handle, the thumb lies along it
        Transform[] fb; Quaternion[] fr;
        void Fist(Vector3 along, Vector3 across, Vector3 palm)
        {
            var bs = new[] { HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightMiddleDistal, HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate, HumanBodyBones.RightRingDistal, HumanBodyBones.RightLittleProximal, HumanBodyBones.RightLittleIntermediate, HumanBodyBones.RightLittleDistal, HumanBodyBones.RightThumbProximal, HumanBodyBones.RightThumbIntermediate, HumanBodyBones.RightThumbDistal };
            float[] curl = { 34, 88, 118, 52, 126, 160, 62, 142, 180, 68, 148, 186 }; var axis = Vector3.Cross(along, palm).normalized; fb = new Transform[15]; fr = new Quaternion[15]; var inv = Quaternion.Inverse(handR.rotation);
            for (var i = 0; i < 15; i++) { fb[i] = an.GetBoneTransform(bs[i]); if (fb[i]) fr[i] = inv * fb[i].rotation; }
            for (var i = 0; i < 12; i++) fr[i] = Quaternion.AngleAxis(curl[i], axis) * fr[i];
            if (!fb[12] || !fb[13] || !fb[14]) return; var d = inv * (fb[13].position - fb[12].position); var e = inv * (fb[14].position - fb[13].position); fr[12] = Quaternion.FromToRotation(d, along * .74f + palm * .60f + across * .22f) * fr[12]; var q = Quaternion.FromToRotation(e, along * .96f + palm * .26f - across * .10f); fr[13] = q * fr[13]; fr[14] = Quaternion.AngleAxis(14, axis) * q * fr[14];
        }
        void Hold() { if (fb == null) return; var h = handR.rotation; for (var i = 0; i < 15; i++) if (fb[i]) fb[i].rotation = h * fr[i]; }

        void Update()
        {
            var dt = Time.deltaTime; if (dt <= 0 || !g.IsValid()) return; var v = Mathf.Abs(speed); spin = U.Damp(spin, v < .3f && grounded ? turn : 0, 10, dt); v = Mathf.Max(v, Mathf.Min(Mathf.Abs(spin) / 150, 1) * .62f); idleTime += dt;
            // which two gaits, and how much of each
            var n = en.Length; for (var i = 0; i < n; i++) w[i] = 0;
            if (v < .02f) w[0] = 1;
            else { var i = 1; while (i < n - 1 && en[i].speed < v) i++; var a = i - 1; var va = a == 0 ? 0 : en[a].speed; var k = Mathf.Clamp01((v - va) / Mathf.Max(en[i].speed - va, .01f)); if (a == 0) k = U.Smooth(0, 1, Mathf.Sqrt(k)); w[a] = 1 - k; w[i] = k; }
            float stride = 0, sw = 0; for (var i = 1; i < n; i++) { stride += w[i] * en[i].speed * en[i].clip.length; sw += w[i]; }
            var before = cycle; if (sw > .001f) { stride /= sw; cycle += Mathf.Sign(speed) * dt * Mathf.Max(v, .28f) / Mathf.Max(stride, .3f); cycle = Mathf.Repeat(cycle, 1); }
            for (var i = 0; i < n; i++) { loco.SetInputWeight(i, w[i]); cl[i].SetTime(i == 0 ? idleTime : Mathf.Repeat(cycle + en[i].phase, 1) * en[i].clip.length); }
            foreach (var s in slots) s.Tick(dt);
            // heel strikes
            if (sw > .35f && grounded && full.Weight < .5f) { if (Crossed(before, cycle, .04f)) Step?.Invoke(0, Mathf.InverseLerp(.5f, 6, v)); if (Crossed(before, cycle, .54f)) Step?.Invoke(1, Mathf.InverseLerp(.5f, 6, v)); }
            look = Mathf.MoveTowards(look, lookWant, dt * 2.2f); wandW = Mathf.MoveTowards(wandW, wandWant, dt * (wandWant > wandW ? 4.5f : 3f)); smAim = Vector3.Slerp(smAim, aimDir, 1 - Mathf.Exp(-16 * dt));
        }
        bool Crossed(float a, float b, float m) { if (speed >= 0) { return a <= b ? a < m && b >= m : m > a || m <= b; } return a >= b ? a > m && b <= m : m < a || m >= b; }

        void LateUpdate()
        {
            if (!g.IsValid()) return; var dt = Time.deltaTime; var t = transform;
            // hips point where the feet go, chest stays where the character faces
            if (Mathf.Abs(hipYaw) > .5f || Mathf.Abs(lean) > .1f)
            {
                hips.rotation = Quaternion.AngleAxis(hipYaw, Vector3.up) * Quaternion.AngleAxis(-lean, t.forward) * hips.rotation; var back = Quaternion.AngleAxis(-hipYaw / 3, Vector3.up) * Quaternion.AngleAxis(lean * .12f, t.forward); sp0.rotation = back * sp0.rotation; sp1.rotation = back * sp1.rotation; chest.rotation = back * chest.rotation;
            }
            if (Mathf.Abs(surge) > .05f) { hips.rotation = Quaternion.AngleAxis(surge * .35f, t.right) * hips.rotation; var up = Quaternion.AngleAxis(surge * .3f, t.right); sp0.rotation = up * sp0.rotation; chest.rotation = up * chest.rotation; neck.rotation = Quaternion.AngleAxis(-surge * .55f, t.right) * neck.rotation; }
            if (feet) Feet(dt);
            var q = Gesture.Rest; if (gesture != null) q = gesture.At(gestureTime); if (gesture != qG) { qG = gesture; qFrom = qLast; qT = 0; } if (qT < 1) { qT = Mathf.Min(1, qT + dt / .26f); q = Gesture.Mix(qFrom, q, U.Ease(qT)); } qLast = q; var W = U.Ease(wandW);
            var add = spineAdd + q.spine * W; if (add.sqrMagnitude > .01f) { var r = Quaternion.AngleAxis(add.y / 3, Vector3.up) * Quaternion.AngleAxis(add.x / 3, t.right) * Quaternion.AngleAxis(add.z / 3, t.forward); sp0.rotation = r * sp0.rotation; sp1.rotation = r * sp1.rotation; chest.rotation = r * chest.rotation; }
            if (elbows != 0) foreach (var (a, b) in new[] { (uaL, faL), (uaR, faR) }) { var keep = b.rotation; a.rotation = Quaternion.AngleAxis(-elbows, t.right) * a.rotation; b.rotation = Quaternion.AngleAxis(elbows * .25f, t.right) * keep; }
            holdW = Mathf.MoveTowards(holdW, holdWant, dt * 2.6f); if (holdW > 0 && holdL && holdR) Grab(an, holdL, holdR, U.Ease(holdW), t.right);
            if (W > .001f) Arm(q, W, dt); Hold();
            if (look > .001f || Mathf.Abs(lookYaw) > .1f) Look(dt);
            if (lay > 0) { if (full.Name != "q_LayToIdle") lay = Mathf.MoveTowards(lay, 0, dt / .5f); Lying.Fit(an, hips, t.position, ground, lay, headRest); }       // last, when the pose is complete
        }

        void Arm(Gesture.Key q, float W, float dt)
        {
            var aim = Quaternion.LookRotation(smAim, Vector3.up); var len = Vector3.Distance(uaR.position, faR.position) + Vector3.Distance(faR.position, handR.position);
            clR.rotation = Quaternion.AngleAxis(-8 * W * Mathf.Clamp01(q.hand.y + .6f), t2.forward) * clR.rotation;
            var tm = Time.time; var jit = strain * .012f * new Vector3(U.Noise(tm * 11, 1), U.Noise(tm * 12, 2), U.Noise(tm * 10, 3)); var br = .006f * Mathf.Sin(tm * 1.7f);
            var p = uaR.position + aim * ((q.hand + new Vector3(0, br, 0)) * len) + aim * jit; var pole = uaR.position + aim * new Vector3(.42f, -1f, -.05f);
            Ik.TwoBone(uaR, faR, handR, p, pole, W);
            var to = aimPoint != null ? (aimPoint.Value - handR.position).normalized : smAim; if (Vector3.Dot(to, smAim) < .5f) to = smAim; smWand = Vector3.Slerp(smWand, to, 1 - Mathf.Exp(-22 * dt));
            var wand = Quaternion.LookRotation(smWand, Vector3.up) * Quaternion.Euler(-q.pitch + jit.y * 300, q.yaw + jit.x * 300, 0) * Quaternion.Euler(0, 0, -q.roll - 58); var want = wand * Quaternion.Inverse(grip.localRotation);
            // the forearm turns with the hand, so that the wrist does not wring
            var ax = (handR.position - faR.position).normalized; var dq = want * Quaternion.Inverse(handR.rotation); var tw = 2 * Mathf.Atan2(Vector3.Dot(new Vector3(dq.x, dq.y, dq.z), ax), dq.w) * Mathf.Rad2Deg; tw = Mathf.DeltaAngle(0, tw); var keep = handR.rotation; faR.rotation = Quaternion.AngleAxis(tw * .55f * W, ax) * faR.rotation; handR.rotation = keep; handR.rotation = Quaternion.Slerp(handR.rotation, want, W);
        }
        Transform t2 => transform;
        /// <summary>Puts both hands on two places.</summary>
        public static void Grab(Animator an, Transform l, Transform r, float w, Vector3 right)
        {
            void One(Transform to, HumanBodyBones ua, HumanBodyBones fa, HumanBodyBones h, HumanBodyBones mid, HumanBodyBones index, HumanBodyBones little, float side)
            {
                Transform a = an.GetBoneTransform(ua), b = an.GetBoneTransform(fa), c = an.GetBoneTransform(h); var along = an.GetBoneTransform(mid).position - c.position; var across = an.GetBoneTransform(index).position - an.GetBoneTransform(little).position; var want = Quaternion.LookRotation(to.forward, to.up) * Quaternion.Inverse(Quaternion.LookRotation(along, across)) * c.rotation;
                Ik.TwoBone(a, b, c, to.position, a.position + right * side * .30f + Vector3.down * .6f, w); c.rotation = Quaternion.Slerp(c.rotation, want, w);
                // the fingers close on what they hold: they bend towards the palm, and the thumb lies against the other side
                var al = (an.GetBoneTransform(mid).position - c.position).normalized; var ac = (an.GetBoneTransform(index).position - an.GetBoneTransform(little).position).normalized; var palm = Vector3.Cross(al, ac) * side; var hinge = Vector3.Cross(al, palm).normalized; var first = side < 0 ? (int)HumanBodyBones.LeftThumbProximal : (int)HumanBodyBones.RightThumbProximal;
                for (var i = 1; i < 5; i++) for (var j = 0; j < 3; j++) { var q = an.GetBoneTransform((HumanBodyBones)(first + i * 3 + j)); if (q) q.rotation = Quaternion.AngleAxis((j == 0 ? 14 : j == 1 ? 30 : 20) * w + (j == 0 ? (i - 1) * 3 : 0), hinge) * q.rotation; }
                for (var j = 0; j < 2; j++) { var q = an.GetBoneTransform((HumanBodyBones)(first + j)); if (q) q.rotation = Quaternion.AngleAxis((j == 0 ? 16 : 10) * w, hinge) * q.rotation; }
            }
            One(l, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftLittleProximal, -1); One(r, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightIndexProximal, HumanBodyBones.RightLittleProximal, 1);
        }

        void Look(float dt)
        {
            var to = lookPoint - head.position; var l = transform.InverseTransformDirection(to.normalized); var yaw = Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg; var pitch = Mathf.Asin(Mathf.Clamp(l.y, -1, 1)) * Mathf.Rad2Deg;
            if (Mathf.Abs(yaw) > 125) yaw = 0; var wy = Mathf.Clamp(yaw, -72, 72) * look; var wp = Mathf.Clamp(pitch, -38, 40) * look; lookYaw = U.Damp(lookYaw, wy, 5.5f, dt); lookPitch = U.Damp(lookPitch, wp, 5.5f, dt);
            var f = transform; void R(Transform b, float k) { b.rotation = Quaternion.AngleAxis(lookYaw * k, Vector3.up) * Quaternion.AngleAxis(-lookPitch * k, Quaternion.AngleAxis(lookYaw, Vector3.up) * f.right) * b.rotation; }
            R(chest, .14f); R(neck, .32f); R(head, .48f);
            eyeYaw = U.Damp(eyeYaw, Mathf.Clamp(yaw * look - lookYaw * .94f, -28, 28), 18, dt); eyePitch = U.Damp(eyePitch, Mathf.Clamp(pitch * look - lookPitch * .94f, -18, 18), 18, dt);
        }
        /// <summary>Eye turn left over after the head has moved, used by Face.</summary>
        public Vector2 EyeTurn => new Vector2(eyeYaw, eyePitch);
        public Transform EyeL => eyeL; public Transform EyeR => eyeR;

        void Feet(float dt)
        {
            var y0 = transform.position.y; var on = grounded ? 1 - lay : 0;
            float Probe(Transform foot, ref Vector3 n, float old)
            {
                var o = foot.position; o.y = y0 + .55f; var h = 0f; var nn = Vector3.up; if (on > 0 && Physics.SphereCast(o + foot.TransformDirection(Vector3.zero), .05f, Vector3.down, out var hit, 1.15f, ground, QueryTriggerInteraction.Ignore) && hit.normal.y > .5f) { h = Mathf.Clamp(hit.point.y - y0, -.45f, .45f); nn = hit.normal; }
                n = Vector3.Slerp(n, nn, 1 - Mathf.Exp(-14 * dt)); return U.Damp(old, h, 16, dt);
            }
            hL = Probe(footL, ref nL, hL); hR = Probe(footR, ref nR, hR); if (Mathf.Abs(hL) < .004f && Mathf.Abs(hR) < .004f && Mathf.Abs(hipDrop) < .004f && nL.y > .998f && nR.y > .998f) { hipDrop = 0; return; }
            hipDrop = U.Damp(hipDrop, Mathf.Min(hL, hR, 0), 12, dt); Vector3 fl = footL.position, fr = footR.position; Quaternion ql = footL.rotation, qr = footR.rotation; hips.position += Vector3.up * hipDrop;
            void Leg(Transform a, Transform b, Transform c, Vector3 f0, Quaternion r0, float h, Vector3 n)
            {
                var lift = Mathf.Clamp01(1 - (f0.y - y0 - .11f) / .18f); Ik.TwoBone(a, b, c, f0 + Vector3.up * h, b.position + hipForward * 1.0f, 1); c.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, n), lift) * r0;
            }
            hipForward = Quaternion.AngleAxis(hipYaw, Vector3.up) * transform.forward; Leg(ulL, llL, footL, fl, ql, hL, nL); Leg(ulR, llR, footR, fr, qr, hR, nR);
        }
        Vector3 hipForward;
        /// <summary>Puts every smoothed value at its goal, for cuts.</summary>
        public void Snap() { look = lookWant; wandW = wandWant; smAim = smWand = aimDir; hL = hR = hipDrop = 0; }
        public float Cycle => cycle; public float WandWeight => wandW;
    }

    /// <summary>A drawn wand movement: where the hand goes, where the wand points, and how the back turns with it.</summary>
    public class Gesture
    {
        public struct Key { public float t; public Vector3 hand; public float yaw, pitch, roll; public Vector3 spine; }
        public string name; public Key[] keys; public float release, length;
        public static readonly Key Rest = new Key { hand = new Vector3(.20f, -.12f, .78f), yaw = -2, pitch = 5, roll = 0, spine = new Vector3(3, -9, 0) };
        static Key K(float t, float x, float y, float z, float yaw, float pitch, float roll, float sx = 0, float sy = 0, float sz = 0) => new Key { t = t, hand = new Vector3(x, y, z), yaw = yaw, pitch = pitch, roll = roll, spine = new Vector3(sx, sy, sz) };

        /// <summary>Restora: lift, draw a full circle, then press forward and hold while the stones move.</summary>
        public static readonly Gesture Restora = new Gesture
        {
            name = "Restora", release = 1.12f, length = 1.5f, keys = new[] {
            K(0, .20f, -.12f, .78f, -2, 5, 0, 3, -9), K(.24f, .16f, .26f, .48f, 14, 58, 6, -5, 6, -2), K(.42f, .46f, .20f, .58f, 34, 26, 18, -2, 14, -4), K(.58f, .36f, -.20f, .64f, 26, -20, 24, 4, 12, -2), K(.74f, -.06f, -.28f, .66f, -12, -26, 8, 6, -4, 2), K(.88f, -.26f, .06f, .62f, -30, 18, -8, 0, -12, 3), K(.99f, -.04f, .24f, .50f, -6, 46, 0, -5, 4, 0),
            K(1.12f, .02f, .02f, .96f, 0, 4, 0, 7, -14, 0), K(1.5f, .02f, .05f, .93f, 0, 8, 0, 5, -12, 0) }
        };
        /// <summary>Aperis: a short point, then a turn of the wrist like a key in a lock, then a flick open.</summary>
        public static readonly Gesture Aperis = new Gesture
        {
            name = "Aperis", release = .74f, length = 1.15f, keys = new[] {
            K(0, .20f, -.12f, .78f, -2, 5, 0, 3, -9), K(.20f, .10f, .04f, .52f, 6, 34, -24, -3, 4), K(.40f, .00f, .00f, .94f, 0, 2, -30, 5, -10), K(.60f, .00f, .00f, .95f, 0, 2, 58, 5, -11), K(.74f, .10f, .03f, .93f, 14, 8, 70, 4, -6), K(.90f, .36f, .12f, .80f, 44, 18, 40, 0, 8), K(1.15f, -.02f, -.14f, .66f, 0, 14, 0, 2, -5) }
        };
        /// <summary>The professor's shield: both feet planted, the wand sweeps up and across and is held high.</summary>
        public static readonly Gesture Shield = new Gesture
        {
            name = "Shield", release = .62f, length = .95f, keys = new[] {
            K(0, .20f, -.12f, .78f, -2, 5, 0, 3, -9), K(.20f, -.42f, -.30f, .52f, -50, -20, -10, 8, -24), K(.42f, .10f, .34f, .66f, 6, 40, 0, -2, 0), K(.62f, .20f, .48f, .74f, 10, 62, 0, -6, 8), K(.95f, .14f, .40f, .78f, 6, 54, 0, -3, 4) }
        };
        /// <summary>Under a low roof: the wand sweeps across and is held straight out.</summary>
        public static readonly Gesture Low = new Gesture
        {
            name = "Low", release = .5f, length = .9f, keys = new[] {
            K(0, .20f, -.12f, .78f, -2, 5, 0, 3, -9), K(.22f, -.30f, -.26f, .50f, -40, -12, -10, 6, -16), K(.50f, .04f, .02f, .92f, 2, 6, 0, 4, -10), K(.90f, .02f, .00f, .88f, 0, 5, 0, 3, -8) }
        };
        /// <summary>A quick snap forward.</summary>
        public static readonly Gesture Snap = new Gesture
        {
            name = "Snap", release = .30f, length = .62f, keys = new[] {
            K(0, .20f, -.12f, .78f, -2, 5, 0, 3, -9), K(.16f, .22f, .20f, .42f, 26, 60, 10, -4, 12), K(.30f, .00f, .02f, .97f, 0, 0, 0, 6, -14), K(.62f, -.04f, -.12f, .70f, -2, 12, 0, 2, -7) }
        };
        public static Key Mix(Key a, Key b, float u) => new Key { t = b.t, hand = Vector3.Lerp(a.hand, b.hand, u), yaw = Mathf.Lerp(a.yaw, b.yaw, u), pitch = Mathf.Lerp(a.pitch, b.pitch, u), roll = Mathf.Lerp(a.roll, b.roll, u), spine = Vector3.Lerp(a.spine, b.spine, u) };
        public Key At(float t)
        {
            var k = keys; if (t <= k[0].t) return k[0]; var n = k.Length; if (t >= k[n - 1].t) return k[n - 1]; var i = 0; while (k[i + 1].t < t) i++; var u = (t - k[i].t) / (k[i + 1].t - k[i].t);
            Key a = k[Mathf.Max(i - 1, 0)], b = k[i], c = k[i + 1], d = k[Mathf.Min(i + 2, n - 1)]; Vector3 E(Key q) => new Vector3(q.yaw, q.pitch, q.roll); var e = U.Spline(E(a), E(b), E(c), E(d), u);
            return new Key { t = t, hand = U.Spline(a.hand, b.hand, c.hand, d.hand, u), yaw = e.x, pitch = e.y, roll = e.z, spine = U.Spline(a.spine, b.spine, c.spine, d.spine, u) };
        }
    }
}
