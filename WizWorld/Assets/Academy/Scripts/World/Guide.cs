using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>The professor: waits by the gateway, speaks to you, then leads the way with a lantern and waits whenever you fall behind.</summary>
    [DefaultExecutionOrder(40)]
    [RequireComponent(typeof(CharacterController))]
    public class Guide : MonoBehaviour
    {
        [Serializable] public class Line { public string words, move; public float time = 5; public Face.Mood mood; public Vector3 look; [Tooltip("Your eyes are drawn there as well")] public bool show; [Tooltip("The student says this one")] public bool student; }
        /// <summary>A place on the way: he can wait there for you, say something, and stay until a piece of work is done.</summary>
        [Serializable] public class Stop { public Vector3 at; public bool wait; public Vector3 look; public float near = 5; public Work until; public Line[] say = new Line[0]; [NonSerialized] public bool said, told; }
        [Tooltip("What the two say to each other after the crash")] public Line[] comfort = new Line[0]; public Stop[] way = new Stop[0]; public Line[] lines = new Line[0]; public Lantern lantern; [NonSerialized] public bool spoke, leading; public string title = "Professor";
        Actor actor; Face face; CharacterController cc; Transform body; int k; float spd, bodyY, pause, seeT; bool turning, waiting, talking; Vector3 dir, watch, leapA, leapB; float leapT = -1, watchT, sideT, heldUp, side = 1; Climb climb;
        void Awake() { cc = GetComponent<CharacterController>(); cc.minMoveDistance = 0; actor = GetComponentInChildren<Actor>(); face = GetComponentInChildren<Face>(); body = actor.transform; actor.ground = ~(1 << gameObject.layer | 1 << 2 | 1 << 9); bodyY = transform.position.y; dir = transform.forward; }
        Vector3 home; bool minding, escort; float slideT;
        /// <summary>After the crash he is beside the student; they talk, and then he walks ahead to the gateway.</summary>
        public void Beside(Vector3 at, Vector3 student) { home = transform.position; at.y = Physics.Raycast(new Vector3(at.x, at.y + 3, at.z), Vector3.down, out var h, 9, ~(1 << gameObject.layer | 1 << 2 | 1 << 9), QueryTriggerInteraction.Ignore) ? h.point.y : at.y; Place(at, student); minding = true; }
        public void Comfort() { if (minding && !leading) StartCoroutine(Comforting()); }
        IEnumerator Comforting() { yield return Say(comfort, Level.I ? Level.I.gate : null); if (!minding) yield break; escort = true; holdAt = home; while (minding && U.Flat(holdAt - transform.position).magnitude > .4f) yield return null; if (minding) { minding = escort = false; Free(); } }
        void Start() { if (lantern) lantern.Give(true); }
        /// <summary>Starts walking ahead along the way.</summary>
        public void Lead(float after = 0) { if (leading) return; leading = true; pause = after; }
        /// <summary>Puts him at one of his stops at once (used by tests that start further on).</summary>
        void Let() { if (leapT >= 0) { leapT = -1; actor.full.Stop(.1f); } if (climb == null) return; climb = null; actor.full.Stop(.1f); body.localPosition = Vector3.zero; }
        public void Jump(int i) { Let(); minding = escort = held = false; k = i; leading = true; pause = 0; waiting = false; spoke = true; for (var j = 0; j < i; j++) way[j].said = way[j].told = true; var p = way[i].at; p.y = Physics.Raycast(new Vector3(p.x, Mathf.Max(9, Player.I ? Player.I.transform.position.y + 4 : 9), p.z), Vector3.down, out var h, 20, ~(1 << gameObject.layer | 1 << 2 | 1 << 9), QueryTriggerInteraction.Ignore) ? h.point.y : transform.position.y; cc.enabled = false; transform.position = p; cc.enabled = true; bodyY = p.y; spd = 0; }
        /// <summary>Leads along another way from its beginning.</summary>
        public void Follow(Stop[] w) { minding = escort = held = false; spoke = true; way = w; k = 0; leading = true; pause = .3f; waiting = false; }
        /// <summary>Is he at this stop, or past it?</summary>
        public bool At(int i) => k > i || k == i && i < way.Length && U.Flat(way[i].at - transform.position).magnitude < 1.2f;
        /// <summary>A reply of the student, for the lists above.</summary>
        public static Line Reply(string words, float time) => new Line { words = words, time = time, student = true };
        /// <summary>Says a few words now, for example to explain a mistake.</summary>
        public void Tell(params Line[] ls) { if (!talking) StartCoroutine(Say(ls, null)); }
        /// <summary>Has he said what he has to say at one of his stops?</summary>
        public bool Told(int i) => i >= way.Length || way[i].told || way[i].say.Length == 0;
        public bool Talking => talking; public Actor Body => actor; public Face Look => face;
        /// <summary>Sends him to a place at once and keeps him there, facing something, until Free is called.</summary>
        public void Hold(Vector3 at, Vector3 towards) { minding = escort = false; held = true; holdAt = at; holdLook = towards; waiting = false; }
        /// <summary>The same, without the walk (while the camera looks elsewhere).</summary>
        public void Place(Vector3 at, Vector3 towards) { Let(); Hold(at, towards); cc.enabled = false; transform.SetPositionAndRotation(at, Quaternion.LookRotation(U.Flat(towards - at).normalized)); cc.enabled = true; bodyY = at.y; spd = 0; dir = transform.forward; }
        public void Free() { held = false; } /// <summary>Stops whatever he is saying.</summary>
        public void Quiet() { StopAllCoroutines(); talking = false; } bool held; Vector3 holdAt, holdLook;
        IEnumerator Speak() { yield return Say(lines, Level.I ? Level.I.gate : null); spoke = true; }
        IEnumerator Say(Line[] ls, Work w, Stop at = null)
        {
            talking = true; yield return new WaitForSeconds(.5f);
            foreach (var l in ls) { if (w && (w.busy || w.done)) break; if (l.student) { var s0 = Level.I && Level.I.hints ? Level.I.hints.Talk("Student", l.words, l.time) : l.time; yield return new WaitForSeconds(s0 + .25f); continue; } face.mood = l.mood; if (!string.IsNullOrEmpty(l.move)) actor.upper.Play(l.move, .35f, .5f); if (l.look != Vector3.zero) { watch = l.look; watchT = l.time * .45f; if (l.show) StartCoroutine(Show(l.look, Mathf.Min(l.time, 3.4f))); } var s1 = Level.I && Level.I.hints ? Level.I.hints.Talk(title, l.words, l.time) : l.time; yield return new WaitForSeconds(s1 + .25f); }
            face.mood = Face.Mood.Calm; talking = false; if (at != null) at.told = true;
        }
        /// <summary>Gently turns the view towards what he is speaking about; the mouse still works.</summary>
        IEnumerator Show(Vector3 at, float time) { var rig = CamRig.I; if (!rig) yield break; for (var t = 0f; t < time; t += Time.deltaTime) { var p = Player.I; var q = at; if (p) { var d = U.Flat(at - p.transform.position); var m = d.magnitude; if (m < 3.4f) { q = p.transform.position + (m > .3f ? d / m : p.transform.forward) * 3.4f; q.y = at.y; } } rig.focus = q; rig.focusWeight = p && p.control && !p.Aiming ? .7f * Mathf.Sin(Mathf.Clamp01(t / time) * Mathf.PI) : 0; yield return null; } rig.focusWeight = 0; }
        /// <summary>No ground just ahead, but firm ground at the same height a jump away.</summary>
        bool Gap(Vector3 me)
        {
            bool Ground(float ahead, float up, float down, out RaycastHit h) => Physics.Raycast(me + dir * ahead + Vector3.up * up, Vector3.down, out h, up + down, actor.ground, QueryTriggerInteraction.Ignore); if (Ground(.55f, .5f, 1.1f, out _)) return false;
            for (var a = 1.5f; a <= 3.7f; a += .2f) if (Ground(a, .9f, .5f, out var h) && h.normal.y > .7f && Ground(a + .3f, .9f, .6f, out var k) && k.normal.y > .7f) { leapB = k.point; return true; } return false;
        }
        /// <summary>Up on a ledge, a little slower than the student.</summary>
        void Climbs(float dt)
        {
            var c = climb; cc.enabled = false; transform.position = c.Step(dt); transform.rotation = U.Damp(transform.rotation, Quaternion.LookRotation(c.dir), 12, dt); body.localPosition = c.Body(true); actor.speed = 0; actor.grounded = false; actor.lookWant = 0; bodyY = transform.position.y; if (!c.Done) return;
            climb = null; body.localPosition = Vector3.zero; actor.full.Stop(.2f); transform.position = c.to; cc.enabled = true; dir = c.dir; pause = .25f;
        }
        /// <summary>Would someone here stand between the camera and the student? Also: which way is out.</summary>
        static bool InView(Vector3 q, float wide, out Vector3 aside)
        {
            aside = Vector3.zero; if (!CamRig.I || !CamRig.I.cam || CamRig.I.InShot) return false; var c = U.Flat(CamRig.I.cam.transform.position); var l = U.Flat(Player.I.transform.position) - c; var t = Vector3.Dot(U.Flat(q) - c, l) / Mathf.Max(l.sqrMagnitude, .01f); if (t < -.15f || t > 1) return false;
            var left = Vector3.Cross(l, Vector3.up).normalized; var k = Vector3.Dot(U.Flat(q) - c, left); if (Mathf.Abs(k) > wide) return false; aside = k > -.2f ? left : -left; return true;
        }
        void Update()
        {
            var dt = Time.deltaTime; var p = Player.I; if (dt <= 0 || !p) return; if (climb != null) { Climbs(dt); return; } var me = transform.position; var to = U.Flat(p.transform.position - me); var far = to.magnitude; var ahead = me.z - p.transform.position.z;
            if (minding) holdLook = p.transform.position; if (!talking && !spoke && !held && far < 8.5f && p.control) StartCoroutine(Speak());
            // ---- where to go
            var goal = 0f; var want = dir; pause -= dt;
            if (held) { var v = U.Flat(holdAt - me); if (v.magnitude > .12f) { want = v.normalized; goal = Mathf.Min(escort ? ahead > 6 ? 0 : ahead < 1.5f ? 3.6f : 2.3f : 2.9f, v.magnitude * 3 + .25f); } }
            else if (leading && pause <= 0 && k < way.Length)
            {
                var s = way[k]; var v = U.Flat(s.at - me); var late = p.transform.position.z > s.at.z + 3.5f && far > 4.5f;      // you went on without him: no more waiting, he hurries after you
                if (v.magnitude < .45f + Mathf.Max(0, spd - 3.35f) * .6f || (v.magnitude < 2.4f && InView(s.at, .95f, out _)) || (v.magnitude < 1.9f && U.Flat(s.at - p.transform.position).magnitude < .95f))      // there, or as near as he can get because you stand on the spot
                {
                    if (s.say.Length > 0 && !s.said && late && (!s.until || s.until.done)) s.said = s.told = true;
                    else if (s.say.Length > 0 && !s.said) { waiting = true; if (!talking && far < 9.5f) { s.said = true; StartCoroutine(Say(s.say, s.until, s)); } }
                    else if ((talking && s.say.Length > 0) || (s.until && !s.until.done)) { waiting = true; if (s.until && s.until.busy && s.look != Vector3.zero) { watch = s.look; watchT = .4f; } }
                    else if (!s.wait || far < s.near || late) { k++; waiting = false; pause = s.wait && !late ? .8f : 0; } else { waiting = true; if (s.look != Vector3.zero && watchT <= -3) { watch = s.look; watchT = 2.4f; } } }
                else { if (ahead > 7.5f || (ahead > 0 && far > 9)) waiting = true; else if (ahead < -1 || ahead < 5 && far < 6.5f) waiting = false; if (!waiting) { want = v.normalized; goal = ahead < -5 ? 4.5f : ahead < 2.4f || (spd > 2.4f && ahead < 4.2f) ? 3.35f : 1.65f; goal = Mathf.Min(goal, k == way.Length - 1 || (way[k].wait && !late) ? v.magnitude * 1.6f + .4f : 9); } }
            }
            // ---- he does not stand in your view
            if (!held && p.control && InView(me, .78f, out var aside)) { want = goal > .5f ? (want + aside * 1.3f).normalized : aside; goal = Mathf.Max(goal, 2.1f); }
            // ---- he walks around you, never through you
            if (goal > 0 && far < 1.7f && Vector3.Dot(to.normalized, want) > .25f) { var x = Vector3.Cross(Vector3.up, want); if (sideT <= 0) side = Vector3.Dot(x, to) > 0 ? -1 : 1; sideT = .6f; want = (want + x * (side * 1.7f * Mathf.InverseLerp(1.7f, .75f, far))).normalized; if (far < .85f) goal = Mathf.Min(goal, 1.2f); }
            else if (goal > 0 && slideT > 0) { slideT -= dt; want = (want + Vector3.Cross(Vector3.up, want) * (side * 1.1f)).normalized; }      // something was in the way: a few steps to one side
            if (goal > 0 && spd > .3f && U.Flat(cc.velocity).magnitude < spd * .5f && far > .9f) { climb = Climb.Find(me, want, .62f, actor.ground); if (climb != null) { spd = 0; heldUp = 0; actor.full.Play(Climb.Move, .15f, .25f, climb.Speed * .85f); climb.time /= .85f; return; } }
            if (leapT < 0 && goal > 0 && spd > .8f && Gap(me)) { leapT = 0; leapA = me; actor.full.Play("q_Jump_Start", .08f, .2f, 1.2f, .02f); Sfx.Play("cloth_step", me, .5f); }
            if (leapT >= 0) { leapT += dt / .66f; var u = Mathf.Clamp01(leapT); var q = Vector3.Lerp(leapA, leapB, u); q.y += 4 * .62f * u * (1 - u); cc.enabled = false; transform.position = q; cc.enabled = true; dir = U.Flat(leapB - leapA).normalized; transform.rotation = U.Damp(transform.rotation, Quaternion.LookRotation(dir), 12, dt); bodyY = q.y; body.localPosition = Vector3.zero; actor.speed = 0; actor.grounded = false; if (leapT >= 1) { leapT = -1; spd = 3; actor.full.Play("q_Jump_Land", .06f, .3f, 1.9f, .03f); Sfx.Play("land", q, .3f); } return; }
            sideT -= dt; if (spd > .5f && U.Flat(cc.velocity).magnitude < spd * .22f) { if ((heldUp += dt) > .5f) { heldUp = 0; goal = spd = 0; pause = Mathf.Max(pause, .9f); side = side == 0 ? 1 : -side; sideT = 1.5f; slideT = 1; } } else heldUp = 0;
            spd = Mathf.MoveTowards(spd, goal, (goal > spd ? 3.2f : 5.5f) * dt);
            // ---- turning: along the way, or towards you when standing
            if (spd > .2f && goal > 0) { dir = Vector3.Slerp(dir, want, 1 - Mathf.Exp(-5.5f * dt)); dir = U.Flat(dir).normalized; turning = false; transform.rotation = U.Damp(transform.rotation, Quaternion.LookRotation(dir), 8, dt); }
            else if (held) { transform.rotation = U.Damp(transform.rotation, Quaternion.LookRotation(U.Flat(holdLook - me).normalized), 6, dt); dir = transform.forward; }
            else if (far < 12 && far > .6f) { var a = Vector3.Angle(transform.forward, to); if (a > 58) turning = true; else if (a < 7) turning = false; if (turning) { transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), Mathf.Clamp(a * 3.2f, 25, 135) * dt); dir = transform.forward; } }
            cc.Move((dir * spd + Vector3.down * 3.5f) * dt); actor.speed = spd; actor.grounded = true; actor.lean = 0;
            bodyY = Mathf.Abs(bodyY - transform.position.y) > .8f ? transform.position.y : U.Damp(bodyY, transform.position.y, 14, dt); body.localPosition = new Vector3(0, bodyY - transform.position.y, 0);
            // ---- eyes: on you, on what is being shown, or on the way
            watchT -= dt; var head = p.actor.Eyes ? p.actor.Eyes.position : p.transform.position + Vector3.up * 1.6f; var see = far < 13 && Vector3.Angle(transform.forward, to) < 105; if (held && watchT <= 0) { actor.lookPoint = U.Flat(holdLook - p.transform.position).magnitude < .6f ? head : holdLook; actor.lookWant = 1; } else if (watchT > 0) { actor.lookPoint = watch; actor.lookWant = 1; } else if (spd > .5f) { seeT += dt; var glance = seeT % 6.5f < 1.5f && see; actor.lookPoint = glance ? head : me + Vector3.up * 1.6f + dir * 5; actor.lookWant = glance ? .8f : .5f; } else { actor.lookPoint = head; actor.lookWant = see ? 1 : 0; }
        }
    }
}
