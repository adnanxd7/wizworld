using UnityEngine;

namespace Academy
{
    /// <summary>For tests in a browser (#go=chapter2&auto=1): plays Chapter 2 by itself with the same controls a person has, and writes down how it goes.</summary>
    [DefaultExecutionOrder(-50)]
    public class Pilot : MonoBehaviour
    {
        Controls.Pad p; float castT, stuckT, noteT, start; Vector3 stuckAt; int stage = -1; bool wrongDoor; int casts;
        void Start() { p = Controls.Fake = new Controls.Pad(); start = Time.time; }
        void Note(string s) => Debug.Log("AUTO " + (Time.time - start).ToString("F0") + "s " + s);
        void Go(Vector3 to, float near)
        {
            var rig = CamRig.I; var at = Player.I.transform.position; p.aim = false; var d = U.Flat(to - at); if (d.magnitude < near) { p.move = Vector2.zero; stuckT = 0; stuckAt = at; return; }
            rig.yaw = Mathf.MoveTowardsAngle(rig.yaw, U.Yaw(d), 170 * Time.deltaTime); rig.pitch = Mathf.MoveTowards(rig.pitch, 6, 30 * Time.deltaTime); p.move = new Vector2(0, 1);
            if ((at - stuckAt).magnitude > .5f) { stuckAt = at; stuckT = 0; } else if ((stuckT += Time.deltaTime) > 3) { Note("STUCK at " + Here(at) + " going to " + Here(to)); stuckT = 0; p.jump = true; }
        }
        static string Here(Vector3 q) => Depths.I.transform.InverseTransformPoint(q).ToString("F1");
        void Shoot(SpellTarget t, Spell s)
        {
            var rig = CamRig.I; var me = Player.I; p.move = Vector2.zero; p.aim = true; stuckT = 0; var c = rig.cam.transform; var want = Quaternion.LookRotation(t.Point - c.position).eulerAngles; var ey = Mathf.DeltaAngle(c.eulerAngles.y, want.y); var ex = Mathf.DeltaAngle(c.eulerAngles.x, want.x); var k = Mathf.Min(1, 5 * Time.deltaTime); rig.yaw += ey * k; rig.pitch += ex * k;
            if (me.caster.spell != s && castT < 1.2f) { if (s == Spell.Aperis) p.spell1 = true; else p.spell2 = true; }
            if (Mathf.Abs(ey) < 1.5f && Mathf.Abs(ex) < 1.8f && castT <= 0 && me.caster.spell == s) { p.cast = true; castT = 2.6f; casts++; Note("casts " + s + " at " + t.label + ", aimed at " + (me.caster.target ? me.caster.target.label : "nothing")); if (t.label == "Closed door" && s == Spell.Restora) wrongDoor = true; }
        }
        void Update()
        {
            var d = Depths.I; var me = Player.I; if (!d || !me) return; castT -= Time.deltaTime; if (d.stage != stage) { stage = d.stage; Note("stage " + stage); }
            if ((noteT -= Time.unscaledDeltaTime) < 0) { noteT = 5; Note("at " + Here(me.transform.position) + (me.control ? "" : " (film)") + " professor " + Here(Level.I.guide.transform.position) + " mother " + d.mother.transform.position.y.ToString("F1") + " fps " + (1 / Mathf.Max(Time.smoothDeltaTime, 1e-4f)).ToString("F0")); }
            if (!me.control) { p.move = Vector2.zero; p.aim = false; return; }
            Vector3 W(float x, float z) => d.transform.TransformPoint(new Vector3(x, 0, z)); Vector3 K(float x, float z) => d.cavern.TransformPoint(new Vector3(x, 0, z)); var z0 = d.transform.InverseTransformPoint(me.transform.position).z;
            if (stage <= 1) Go(W(.5f, 9), .4f);
            else if (stage == 2) { if (d.way.done) Go(W(.5f, 26), .4f); else if (d.path.busy || d.path.done || d.way.busy) { p.aim = false; } else Shoot(d.path.slabs[d.path.tries == 0 ? 0 : d.path.right].target, Spell.Restora); }
            else if (stage == 3) { if (!d.door.done) { if (d.door.busy) p.aim = false; else Shoot(d.door.slabs[0].target, wrongDoor ? Spell.Aperis : Spell.Restora); } else Go(z0 < 33 ? W(0, 34) : K(.3f, 11), .5f); }
            else if (stage == 4)
            {
                SpellTarget t = null; var far = 1e9f; foreach (var c in d.crystals) if (!c.done) { if (c.busy) { p.aim = false; p.move = Vector2.zero; return; } var q = (c.transform.position - me.transform.position).magnitude; if (q < far) { far = q; t = c.GetComponent<SpellTarget>(); } } if (!t) t = d.seal.GetComponent<SpellTarget>(); if (d.seal.busy) { p.aim = false; p.move = Vector2.zero; return; }
                if (U.Flat(t.Point - me.transform.position).magnitude > 8) Go(t.Point, 7.5f); else Shoot(t, Spell.Restora);
            }
            else { p.move = Vector2.zero; p.aim = false; if (stage == 6 && casts > 0) { Note("FINISHED after " + casts + " casts"); casts = 0; } }
        }
    }
}
