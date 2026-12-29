using UnityEngine;

namespace Academy
{
    /// <summary>Lays a body on uneven ground: tilts it with the slope and lifts it until nothing sinks in.</summary>
    public static class Lying
    {
        // how far the skin and clothes reach below each joint while someone lies on the back
        static readonly (HumanBodyBones b, float r)[] Parts = { (HumanBodyBones.Head, .115f), (HumanBodyBones.Neck, .09f), (HumanBodyBones.UpperChest, .15f), (HumanBodyBones.Spine, .13f), (HumanBodyBones.Hips, .13f), (HumanBodyBones.LeftUpperArm, .09f), (HumanBodyBones.RightUpperArm, .09f), (HumanBodyBones.LeftLowerArm, .065f), (HumanBodyBones.RightLowerArm, .065f), (HumanBodyBones.LeftHand, .07f), (HumanBodyBones.RightHand, .07f), (HumanBodyBones.LeftLowerLeg, .085f), (HumanBodyBones.RightLowerLeg, .085f), (HumanBodyBones.LeftFoot, .10f), (HumanBodyBones.RightFoot, .10f) };
        static readonly Transform[] T = new Transform[15]; static Animator of;
        static float Ground(Vector3 p, float top, LayerMask m) => Physics.Raycast(new Vector3(p.x, top + .9f, p.z), Vector3.down, out var h, 2.4f, m, QueryTriggerInteraction.Ignore) ? h.point.y : top;
        public static void Fit(Animator an, Transform hips, Vector3 root, LayerMask ground, float w, float rest)
        {
            if (w <= .001f) return; if (of != an || !T[0]) { of = an; for (var i = 0; i < T.Length; i++) T[i] = an.GetBoneTransform(Parts[i].b); }
            // the slope under the whole body: the plane that fits the heights best
            double xx = 0, xz = 0, zz = 0, xy = 0, zy = 0, my = 0; var n = 0; foreach (var t in T) { if (!t) continue; my += Ground(t.position, root.y, ground); n++; } my /= n; Vector3 c = Vector3.zero; foreach (var t in T) if (t) c += t.position / n;
            foreach (var t in T) { if (!t) continue; double x = t.position.x - c.x, z = t.position.z - c.z, y = Ground(t.position, root.y, ground) - my; xx += x * x; xz += x * z; zz += z * z; xy += x * y; zy += z * y; }
            var det = xx * zz - xz * xz; float a = 0, b = 0; if (det > 1e-4) { a = (float)((xy * zz - zy * xz) / det); b = (float)((zy * xx - xy * xz) / det); } a = Mathf.Clamp(a, -.4f, .4f); b = Mathf.Clamp(b, -.4f, .4f);
            var tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, new Vector3(-a, 1, -b).normalized), w); var pivot = new Vector3(c.x, root.y, c.z); hips.SetPositionAndRotation(pivot + tilt * (hips.position - pivot), tilt * hips.rotation);
            // down until the first part touches, up until none is under the ground
            var lift = -9f; for (var i = 0; i < T.Length; i++) if (T[i]) lift = Mathf.Max(lift, Ground(T[i].position, root.y, ground) + Parts[i].r - T[i].position.y); hips.position += Vector3.up * (lift * w);
            // the head sinks back until it rests on the stone
            var neck = T[1]; var head = T[0]; if (rest > .001f && neck && head) { var side = Vector3.Cross(Vector3.up, head.position - T[4].position).normalized; for (var k = 0; k < 5; k++) { var up = (head.position - neck.position).normalized; var back = head.position + up * .10f; var gap = back.y - Ground(back, root.y, ground) - .118f; if (gap < .004f) break; neck.rotation = Quaternion.AngleAxis(Mathf.Min(gap / .2f * Mathf.Rad2Deg, 9) * rest * .7f, side) * neck.rotation; } }
        }
    }
}
