using UnityEngine;

namespace Academy
{
    /// <summary>For tests, here and in a browser (#auto=1): plays Chapter One by itself with the same controls a person has, and writes down how it goes.</summary>
    [DefaultExecutionOrder(-50)]
    public class Understudy : MonoBehaviour
    {
        [Tooltip("Seconds to stand still whenever the control comes back, as a person does who looks around first")] public float patience;
        Controls.Pad p; float idle, castT, stuckT, noteT, start, pressT, slow, worst; Vector3 stuckAt; int stage = -1, asked, casts, frames, late; bool open;
        static readonly Vector2[] Way = { new(1.2f, -1), new(0, 3), new(1, 10), new(.8f, 16), new(.1f, 20.5f), new(0, 23.5f), new(-.6f, 29), new(-.9f, 37), new(-.5f, 42), new(0, 47.5f), new(0, 78), new(.3f, 84), new(0, 91), new(0, 98), new(0, 110) };
        void Start() { p = Controls.Fake = new Controls.Pad(); start = Time.time; Trace.Auto = true; }
        void OnDisable() { Controls.Fake = null; }
        void Note(string s) => Debug.Log("AUTO " + (Time.time - start).ToString("F0") + "s " + s);
        string Here(Vector3 q) => Level.I.outside.transform.InverseTransformPoint(q).ToString("F1");
        void Go(Vector3 to, float near, bool run = false)
        {
            var rig = CamRig.I; var at = Player.I.transform.position; p.aim = false; var d = U.Flat(to - at); if (d.magnitude < near) { p.move = Vector2.zero; p.run = false; stuckT = 0; stuckAt = at; return; }
            rig.yaw = Mathf.MoveTowardsAngle(rig.yaw, U.Yaw(d), 200 * Time.deltaTime); rig.pitch = Mathf.MoveTowards(rig.pitch, 6, 30 * Time.deltaTime); p.move = new Vector2(0, 1); p.run = run;
            if ((at - stuckAt).magnitude > .5f) { stuckAt = at; stuckT = 0; } else if ((stuckT += Time.deltaTime) > 3) { Note("STUCK at " + Here(at) + " going to " + Here(to)); stuckT = 0; p.jump = true; }
        }
        void Shoot(SpellTarget t, Spell s)
        {
            var rig = CamRig.I; var me = Player.I; p.move = Vector2.zero; p.run = false; p.aim = true; stuckT = 0; var c = rig.cam.transform; var want = Quaternion.LookRotation(t.Point - c.position).eulerAngles; var ey = Mathf.DeltaAngle(c.eulerAngles.y, want.y); var ex = Mathf.DeltaAngle(c.eulerAngles.x, want.x); var k = Mathf.Min(1, 5 * Time.deltaTime); rig.yaw += ey * k; rig.pitch += ex * k;
            if (me.caster.spell != s && castT < 1.2f) { if (s == Spell.Aperis) p.spell2 = true; else p.spell1 = true; }
            if (Mathf.Abs(ey) < 1.8f && Mathf.Abs(ex) < 2.2f && castT <= 0 && me.caster.spell == s) { p.cast = true; castT = 2.8f; casts++; Note("casts " + s + " at " + t.label + ", aimed at " + (me.caster.target ? me.caster.target.label : "nothing")); }
        }
        void Press() { if ((pressT -= Time.deltaTime) < 0) { p.interact = true; pressT = .6f; } }
        void Update()
        {
            var o = Level.I ? Level.I.outside : null; var me = Player.I; if (!o || !me || !Level.I.guide) return; Controls.Fake = p; var dt = Time.deltaTime; castT -= dt; if (o.stage != stage) { stage = o.stage; Note("stage " + stage); }
            { var u = Time.unscaledDeltaTime; frames++; if (u > .034f) late++; worst = Mathf.Max(worst, u); slow += u; } if (slow >= 5) { slow = 0; Note("at " + Here(me.transform.position) + (me.control ? "" : " (film)") + " professor " + Here(Level.I.guide.transform.position) + " pictures a second " + (frames / 5f).ToString("F0") + ", slow ones " + late + ", longest " + (worst * 1000).ToString("F0") + " ms"); frames = late = 0; worst = 0; }
            if (Replies.Open != open) { open = !open; if (open) { asked++; Replies.Auto = asked % 2 == 1 ? 0 : stage == 2 ? 2 : 1; Note("asked, answers " + Replies.Auto); } }
            if (!me.control || CamRig.I.InShot) { idle = patience; p.move = Vector2.zero; p.aim = p.run = false; return; }
            if ((idle -= dt) > 0) return;
            Vector3 W(float x, float z) => o.transform.TransformPoint(x, 0, z); var z0 = o.transform.InverseTransformPoint(me.transform.position).z; void Along(float to) { foreach (var q in Way) if (q.y > z0 + .7f) { Go(W(q.x, Mathf.Min(q.y, to)), .4f, z0 > 14 && z0 < 21 || z0 > 48 && z0 < 78); return; } }
            var bt = o.bridge.GetComponent<SpellTarget>(); var at = o.arch.GetComponent<SpellTarget>(); var pt = o.pieces.GetComponent<SpellTarget>();
            if (stage <= 1) { Along(47); if (z0 > 19.7f && z0 < 20.4f && me.Grounded) p.jump = true; }
            else if (stage == 2) { if (bt.ready && !o.bridge.busy && !o.bridge.done) Shoot(bt, Spell.Restora); else { p.move = Vector2.zero; p.aim = false; } }
            else if (stage == 3) Along(98);
            else if (stage == 4) { if (o.arch.done) { Go(o.transform.TransformPoint(o.swirlAt), 1.9f); if (p.move == Vector2.zero) Press(); } else if (z0 < 97) Along(98); else if (at.ready && !o.arch.busy) Shoot(at, Spell.Restora); else { p.move = Vector2.zero; p.aim = false; } }
            else if (stage <= 6)
            {
                if (z0 < 126 && !System.Array.Exists(o.relics, r => r.seen)) { Go(W(0, 128), .4f, true); return; } Relic next = null; var far = 1e9f; foreach (var r in o.relics) if (!r.seen) { var d = (r.transform.position - me.transform.position).magnitude; if (d < far) { far = d; next = r; } } if (!next) { p.move = Vector2.zero; p.aim = false; return; } Go(next.W(next.stand), .5f); if (far < 2.2f) Press();
            }
            else if (stage == 7) { if (pt.ready && !o.pieces.busy && !o.pieces.done) Shoot(pt, Spell.Restora); else if (o.door.ready) Shoot(o.door, Spell.Aperis); else if (o.pieces.done && !o.doorBlock.enabled) Go(W(0, 137), .3f, true); else { p.move = Vector2.zero; p.aim = false; } }
            else { Go(o.paper.position + Vector3.back * .9f, .5f); if (p.move == Vector2.zero) Press(); }
        }
    }
}
