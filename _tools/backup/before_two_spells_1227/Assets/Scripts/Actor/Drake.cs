using System;
using UnityEngine;

namespace Academy
{
    /// <summary>The dragon in the air: wings that beat from the shoulder and trail at the tips, a body that rises against them, a neck that keeps its eyes on something, and a long tail.</summary>
    [DefaultExecutionOrder(54)]
    public class Drake : MonoBehaviour
    {
        [NonSerialized] public float beat = .62f, power = 1, claws, jaw, jawWant, lookWant = 1, spread = 1; [NonSerialized] public Vector3 look; public Action Down;
        Transform root, chest, head, jawB; readonly Transform[] neck = new Transform[6], tail = new Transform[9], arm = new Transform[2], fore = new Transform[2], trail = new Transform[2], thigh = new Transform[2], shin = new Transform[2], foot = new Transform[2]; readonly Transform[,,] f = new Transform[2, 4, 3];
        Vector3 root0; float ph, yaw, pitch, turn, was; bool ready;
        void Awake() { Find(); }
        void Find()
        {
            if (ready) return; ready = true; Transform B(string n) => transform.Deep(n); root = B("root"); chest = B("chest"); head = B("head"); jawB = B("jaw"); root0 = root.localPosition; for (var i = 0; i < 6; i++) neck[i] = B("neck" + i); for (var i = 0; i < 9; i++) tail[i] = B("tail" + i);
            for (var s = 0; s < 2; s++) { var c = s == 0 ? "L" : "R"; arm[s] = B("arm" + c); fore[s] = B("fore" + c); trail[s] = B("trail" + c); thigh[s] = B("thigh" + c); shin[s] = B("shin" + c); foot[s] = B("foot" + c); for (var k = 0; k < 4; k++) for (var j = 0; j < 3; j++) f[s, k, j] = B("f" + k + j + c); }
        }
        public Vector3 Head => head ? head.position : transform.position; public float Phase => ph; public Vector3 Mouth => jawB ? jawB.position + head.forward * (.55f * transform.lossyScale.x) : Head;
        void Update() { Pose(Time.deltaTime); }
        /// <summary>Takes up the pose for this moment.</summary>
        public void Pose(float dt)
        {
            Find(); var before = ph; ph += dt * beat; if (Mathf.Floor(ph - .25f) > Mathf.Floor(before - .25f)) Down?.Invoke(); var a = ph * Mathf.PI * 2; var up = Mathf.Max(0, Mathf.Cos(a)) * power; float S(float lag) => Mathf.Sin(a - lag) * power; var t = Time.time; jaw = Mathf.MoveTowards(jaw, jawWant, dt * 4.5f);
            root.localPosition = root0 + new Vector3(0, -.42f * S(.15f), 0); root.localRotation = Quaternion.Euler(2.4f * S(1.1f), 0, 0); chest.localRotation = Quaternion.Euler(-2.2f * S(.9f), 0, 0);
            for (var s = 0; s < 2; s++)
            {
                var k = s == 0 ? -1f : 1f; Quaternion Q(float lift, float back, float twist) => Quaternion.Euler(twist, k * back, k * lift); var shut = 1 - spread; var hold = Mathf.Lerp(7, 3, power);
                arm[s].localRotation = Q(hold + 27 * S(0) + 26 * shut, -9 * up + 30 * shut, -10 * Mathf.Cos(a) * power); var fr = Q(-3 + 21 * S(.85f) - 30 * shut, 27 * up + 42 * shut, 0); fore[s].localRotation = fr; trail[s].localRotation = Quaternion.Slerp(Quaternion.identity, fr, .35f);
                for (var q = 0; q < 4; q++) { var out_ = 1 - q * .22f; f[s, q, 0].localRotation = Q(13 * S(1.5f) * out_ - 5 * shut, (20 - 6 * q) * up + (46 - 16 * q) * shut, 0); f[s, q, 1].localRotation = Q(11 * S(2.0f) * out_ + 2, (8 - 2 * q) * up, 0); f[s, q, 2].localRotation = Q(9 * S(2.5f) * out_ + 3, 4 * up, 0); }
                thigh[s].localRotation = Quaternion.Euler(Mathf.Lerp(64, -34, claws), 0, k * Mathf.Lerp(4, 10, claws)); shin[s].localRotation = Quaternion.Euler(Mathf.Lerp(18, -26, claws), 0, 0); foot[s].localRotation = Quaternion.Euler(Mathf.Lerp(30, -38, claws), 0, 0);
            }
            var d = transform.InverseTransformPoint(look) - new Vector3(0, .4f, 2.9f); var wy = lookWant * Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -95, 95); var wp = lookWant * Mathf.Clamp(Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -60, 55); yaw = U.Damp(yaw, wy, 3.4f, dt); pitch = U.Damp(pitch, wp, 3.4f, dt);
            float[] w = { .10f, .13f, .15f, .16f, .16f, .14f }; for (var i = 0; i < 6; i++) neck[i].localRotation = Quaternion.Euler(-pitch * w[i] - 2.0f * Mathf.Sin(a - .6f - i * .25f) * power * (i < 3 ? 1 : -1) + (i < 2 ? -5 : i > 3 ? 4 : 0), yaw * w[i] + 1.2f * Mathf.Sin(t * .9f - i * .6f), 0); head.localRotation = Quaternion.Euler(-pitch * .16f - jaw * 13, yaw * .16f, 0); jawB.localRotation = Quaternion.Euler(jaw * 34, 0, 0);
            var h = transform.eulerAngles.y; if (dt > 0) { var r = Mathf.DeltaAngle(was, h) / dt; turn = U.Damp(turn, Mathf.Clamp(r, -60, 60), 2, dt); } was = h; for (var i = 0; i < 9; i++) tail[i].localRotation = Quaternion.Euler(2.6f * Mathf.Sin(a - 1.2f - i * .42f) * power + .8f * Mathf.Sin(t * .8f - i * .5f), 3.2f * Mathf.Sin(t * 1.5f - i * .55f) - turn * .16f, 0);
        }
    }
}
