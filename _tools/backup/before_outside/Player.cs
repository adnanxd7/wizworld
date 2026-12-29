using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>The student under the player's control.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class Player : MonoBehaviour
    {
        public static Player I; [NonSerialized] public Actor actor; [NonSerialized] public Face face; [NonSerialized] public Caster caster; CharacterController cc;
        public bool control = true; [NonSerialized] public bool canCast, canRun = true, canRoll = true; [NonSerialized] public float topSpeed = 99; public Lantern lantern;
        public const float Walk = 1.5f, Jog = 3.5f, Sprint = 5.9f;
        Vector3 vel; float push, surge, vy, spd, airT, rollT = -1, hipYaw, lean, lastYaw; Vector3 rollDir; bool aiming, air, hop; float topY, hopY; Transform body; float bodyY; Vector3 scripted; float scriptSpeed; bool hasScript; float lockT, blockT;
        public bool Aiming => aiming; public bool Rolling => rollT >= 0; public float Speed => spd; public bool Grounded => cc.isGrounded || airT < .12f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { I = null; }
        void Awake() { I = this; cc = GetComponent<CharacterController>(); cc.minMoveDistance = 0;      // at high frame rates each step is tiny and must still count
            actor = GetComponentInChildren<Actor>(); face = GetComponentInChildren<Face>(); caster = GetComponentInChildren<Caster>(); body = actor.transform; bodyY = transform.position.y; lastYaw = transform.eulerAngles.y; actor.ground = gameObject.layer == 0 ? ~0 : ~(1 << gameObject.layer); }

        public void Teleport(Vector3 p, float yaw) { cc.enabled = false; transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); cc.enabled = true; vel = Vector3.zero; vy = 0; spd = 0; topY = p.y; hop = false; if (CamRig.I) CamRig.I.hop = 0; bodyY = p.y; lastYaw = yaw; body.localPosition = Vector3.zero; }
        /// <summary>Walks the student to a point without player input.</summary>
        public IEnumerator GoTo(Vector3 p, float speed, float stop = .15f, float limit = 12)
        {
            hasScript = true; scriptSpeed = speed; var t = 0f; while (t < limit) { scripted = p; var d = U.Flat(p - transform.position); if (d.magnitude < stop) break; t += Time.deltaTime; yield return null; }
            hasScript = false;
        }
        public IEnumerator Face(Vector3 p, float time = .5f) { var a = transform.eulerAngles.y; var b = U.Yaw(p - transform.position); for (var t = 0f; t < time; t += Time.deltaTime) { transform.rotation = Quaternion.Euler(0, Mathf.LerpAngle(a, b, U.Ease(t / time)), 0); yield return null; } }
        public void Hold(float seconds) { lockT = Mathf.Max(lockT, seconds); }

        // ---- never wedged between rocks: when no direction leads anywhere, the student goes back to the last place with room around
        readonly System.Collections.Generic.List<Vector3> trail = new System.Collections.Generic.List<Vector3>(); Vector3 stuckAt; float stuckT; [NonSerialized] public int freed;
        void Free(bool trying, bool free, float dt)
        {
            var p = transform.position; if (cc.isGrounded && (trail.Count == 0 || (trail[trail.Count - 1] - p).sqrMagnitude > .36f)) { trail.Add(p); if (trail.Count > 60) trail.RemoveAt(0); }
            if (!trying || !free || (p - stuckAt).sqrMagnitude > .06f) { stuckAt = p; stuckT = 0; return; } stuckT += dt; if (stuckT < .55f) return; stuckT = 0; if (Room(p) > 1) return;
            for (var i = trail.Count - 1; i >= 0; i--) { var q = trail[i]; if ((q - p).sqrMagnitude < .5f || Room(q) < 7) continue; trail.RemoveRange(i + 1, trail.Count - i - 1); freed++; Teleport(q + Vector3.up * .03f, transform.eulerAngles.y); return; }
            Teleport(p, transform.eulerAngles.y); if (Level.I) Level.I.Back();
        }
        /// <summary>In how many of twelve directions the body can really walk from here.</summary>
        int Room(Vector3 from)
        {
            var home = transform.position; var n = 0; void To(Vector3 v) { cc.enabled = false; transform.position = v; cc.enabled = true; }
            for (var i = 0; i < 12; i++) { To(from); var d = Quaternion.Euler(0, i * 30, 0) * Vector3.forward; for (var k = 0; k < 12; k++) cc.Move((d * 3.5f + Vector3.down * 3.5f) / 60); if (U.Flat(transform.position - from).magnitude > .35f) n++; }
            To(home); return n;
        }

        void Update()
        {
            var dt = Time.deltaTime; if (dt <= 0) return; var rig = CamRig.I; lockT -= dt; var free = control && lockT <= 0 && !rig.InShot; var mv = free ? Controls.Move : Vector2.zero; var camYaw = Quaternion.Euler(0, rig.yaw, 0);
            aiming = free && canCast && rollT < 0 && (Controls.Aim || (caster && caster.Casting)); rig.aim = aiming && Controls.Aim;
            // ---- where to go
            var want = camYaw * new Vector3(mv.x, 0, mv.y); var mag = Mathf.Clamp01(mv.magnitude); var run = free && Controls.Run && canRun && !aiming; var top = run ? Sprint : mag > .55f ? Jog : Walk; if (aiming) top = Walk * 1.15f; top = Mathf.Min(top, topSpeed); var goal = mag > .05f ? top * (mag > .55f ? 1 : Mathf.Lerp(.6f, 1, mag / .55f)) : 0;
            if (hasScript) { want = U.Flat(scripted - transform.position); var d = want.magnitude; goal = Mathf.Min(scriptSpeed, d * 3 + .3f); want /= Mathf.Max(d, .001f); }
            if (want.sqrMagnitude > .001f) want.Normalize();
            if (free && canRoll && rollT < 0 && Controls.Dodge && Grounded) { rollT = 0; rollDir = mag > .1f ? want : transform.forward; actor.full.Play("q_Roll", .08f, .3f, 1.42f, .06f); Sfx.Play("cloth_roll", transform.position, .7f); }
            if (rollT >= 0)
            {
                rollT += dt; var k = rollT / .92f; vel = rollDir * Mathf.Lerp(6.2f, 2.4f, U.Ease(k)); spd = vel.magnitude; transform.rotation = U.Damp(transform.rotation, Quaternion.LookRotation(rollDir), 20, dt); if (k >= 1) { rollT = -1; }
            }
            else
            {
                if (goal > .01f && spd > 1.6f) goal *= Mathf.Lerp(1, .42f, Mathf.InverseLerp(50, 165, Vector3.Angle(U.Flat(vel), want))); var was = spd; spd = Mathf.MoveTowards(spd, goal, (goal > spd ? Mathf.Lerp(8.5f, 6.5f, spd / Sprint) : 13) * dt); push = (spd - was) / dt; var dir = vel.sqrMagnitude > .01f ? vel.normalized : (want.sqrMagnitude > .1f ? want : transform.forward);
                if (goal > .01f) { var turn = Mathf.Lerp(13, 7.5f, spd / Sprint); dir = Vector3.Slerp(dir, want, 1 - Mathf.Exp(-turn * dt)); if (Vector3.Dot(dir, want) < -.3f) dir = Vector3.Slerp(dir, want, .35f); dir = U.Flat(dir).normalized; }
                vel = dir * spd;
                if (aiming) { transform.rotation = U.Damp(transform.rotation, Quaternion.Euler(0, rig.yaw, 0), 14, dt); }
                else if (spd > .15f && goal > .01f) transform.rotation = U.Damp(transform.rotation, Quaternion.LookRotation(vel), Mathf.Lerp(9, 12, spd / Jog), dt);
            }
            // ---- falling, jumping, landing
            if (cc.isGrounded) { if (air) { // how far down it went decides how hard the landing is: a normal jump is a light step, only a real fall shakes the view
                var drop = topY - transform.position.y; if (hop && drop < 1.3f && spd > 1.2f) { actor.full.Stop(.22f); Sfx.Play("land", transform.position, .22f); } else if (airT > .28f) { actor.full.Play("q_Jump_Land", .08f, .35f, drop < 1.3f ? 2f : 1.5f, .10f); Sfx.Play("land", transform.position, Mathf.Lerp(.22f, 1, Mathf.InverseLerp(.8f, 4, drop))); if (drop > 2.2f) rig.Shake(Mathf.Lerp(.15f, .5f, Mathf.InverseLerp(2.2f, 6, drop)), .35f); } else actor.full.Stop(.18f); } air = hop = false; airT = 0; topY = transform.position.y; vy = -3.5f; if (free && Controls.Jump && rollT < 0 && !aiming) { vy = 4.5f; air = hop = true; airT = .13f; hopY = transform.position.y; actor.full.Play("q_Jump_Loop", .14f, .2f, 1, 0, true); Sfx.Play("cloth_step", transform.position, .5f); } }
            else { airT += dt; if (airT > .16f && !air && (airT > .5f || !Physics.Raycast(transform.position + Vector3.up * .3f, Vector3.down, .95f, actor.ground, QueryTriggerInteraction.Ignore))) { air = true; vy = Mathf.Max(vy, -1.2f); if (airT > .16f) actor.full.Play("q_Jump_Loop", .25f, .2f, 1, 0, true); } vy -= (hop ? vy > 0 ? 13.5f : 18f : 12.5f) * dt; topY = Mathf.Max(topY, transform.position.y); }
            // a small jump keeps much of the running pose; the view follows it only a little
            if (hop && transform.position.y < hopY - .5f) hop = false; actor.full.Max = Mathf.MoveTowards(actor.full.Max, hop ? .6f : 1, dt * 4); rig.hop = hop ? Mathf.Max(0, transform.position.y - hopY) * .65f : 0;
            var before = transform.position; cc.Move((vel + Vector3.up * vy) * dt); var real = U.Flat(transform.position - before).magnitude / dt; blockT = rollT < 0 && real < spd * .5f ? blockT + dt : 0; if (blockT > .1f) spd = Mathf.Max(real, Mathf.MoveTowards(spd, real, 20 * dt));
            Free(mag > .3f && rollT < 0 || Controls.Fake == null && !Grounded && airT > 1.2f, free, dt);
            // ---- tell the body
            var yaw = transform.eulerAngles.y; var av = Mathf.DeltaAngle(lastYaw, yaw) / dt; lastYaw = yaw; lean = U.Damp(lean, aiming ? 0 : Mathf.Clamp(av * spd * .012f, -9, 9), 6, dt);
            var sign = 1f; var hy = 0f; if (aiming && spd > .1f) { hy = Mathf.DeltaAngle(yaw, U.Yaw(vel)); if (Mathf.Abs(hy) > 105) { hy = Mathf.DeltaAngle(0, hy + 180); sign = -1; } hy = Mathf.Clamp(hy, -75, 75); }
            hipYaw = U.Damp(hipYaw, hy, 9, dt); actor.speed = (rollT >= 0 ? 0 : spd) * sign; actor.hipYaw = hipYaw; actor.lean = lean; actor.turn = av; surge = U.Damp(surge, rollT >= 0 || air ? 0 : Mathf.Clamp(push * .95f, -9, 7) + spd * .35f, 7, dt); push = 0; actor.surge = aiming ? 0 : surge; actor.grounded = Grounded && rollT < 0;
            rig.sprint = spd > 4.6f; rig.speed01 = Mathf.Clamp01(spd / Sprint);
            // smooth the body over steps so stairs do not jolt
            bodyY = Mathf.Abs(bodyY - transform.position.y) > .8f ? transform.position.y : U.Damp(bodyY, transform.position.y, air ? 40 : 16, dt); body.localPosition = new Vector3(0, bodyY - transform.position.y, 0);
            if (free && Controls.Lantern && lantern && lantern.owned) lantern.Toggle();
        }
    }
}
