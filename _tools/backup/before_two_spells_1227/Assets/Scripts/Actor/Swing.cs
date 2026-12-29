using UnityEngine;

namespace Academy
{
    /// <summary>A hanging thing (lantern, satchel) that swings as its owner moves.</summary>
    [DefaultExecutionOrder(70)]
    public class Swing : MonoBehaviour
    {
        public Transform anchor; public Vector3 offset; public float length = .22f, damping = 2.2f, gravity = 9.8f, maxAngle = 40; public bool followYaw = true; public Transform yawFrom; public float restPitch; public Collider keepOut;
        Vector3 bob, vel; bool ready; Vector3 last;
        void OnEnable() { ready = false; }
        void LateUpdate()
        {
            var dt = Mathf.Min(Time.deltaTime, .034f); if (!anchor || dt <= 0) return; var top = anchor.TransformPoint(offset); if (!ready || (top - last).sqrMagnitude > 1) { bob = top + Vector3.down * length; vel = Vector3.zero; ready = true; }
            for (var i = 0; i < 2; i++)
            {
                var h = dt / 2; vel += Vector3.down * gravity * h; vel *= Mathf.Exp(-damping * h); bob += vel * h; var d = bob - top; var ang = Vector3.Angle(Vector3.down, d); if (ang > maxAngle) d = Vector3.Slerp(Vector3.down, d.normalized, maxAngle / ang) * length; var nb = top + d.normalized * length; vel += (nb - bob) / h * .9f; bob = nb;
            }
            last = top; var dn = (bob - top).normalized; var f = yawFrom ? yawFrom.forward : transform.forward; f = Vector3.ProjectOnPlane(f, dn).normalized; transform.SetPositionAndRotation(top, Quaternion.LookRotation(f, -dn));
        }
    }
}
