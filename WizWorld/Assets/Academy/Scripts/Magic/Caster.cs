using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    public enum Spell { Restora, Aperis, Impulsa, Aegira }

    /// <summary>Casts spells for the student and the professor.</summary>
    public class Caster : MonoBehaviour
    {
        public Actor actor; public Wand wand; public bool isPlayer; Spell own; public Spell spell { get => isPlayer ? (Spell)SpellList.Chosen : own; set { if (isPlayer) SpellList.Chosen = (int)value; else own = value; } } public static bool Knows(Spell s) => SpellList.All[(int)s].unlocked; static bool Any { get { foreach (var e in SpellList.All) if (e.unlocked) return true; return false; } } [NonSerialized] public SpellTarget target; [NonSerialized] public bool ready;
        public bool Casting { get; private set; } public event Action<Spell, SpellTarget> Released; float readyT;
        public static Color Tint(Spell s) => SpellList.All[(int)s].colour;
        void Awake() { if (!actor) actor = GetComponent<Actor>(); }
        void Start() { actor.fingersR.Play("m_run_neutral", .01f, .1f, 0, .2f); }
        public void Learn(Spell s) { SpellList.Unlock((int)s); spell = s; }

        void Update()
        {
            if (!isPlayer || Trace.Busy) return; var p = Player.I; if (!p || Time.deltaTime <= 0) return; var rig = CamRig.I;
            if (p.control && !SpellBook.Holds) { if (Controls.NextSpell) for (var i = 1; i < SpellList.Shown; i++) { var q = (SpellList.Chosen + i) % SpellList.Shown; if (SpellList.All[q].unlocked) { SpellList.Pick(q); Sfx.Flat("ui_spell", .5f); break; } } var n = Controls.SpellKey; if (n >= 0 && n < SpellList.Shown) { if (SpellList.Pick(n)) Sfx.Flat("ui_spell", .5f); else if (Level.I && Level.I.hints) Level.I.hints.Note(SpellList.All[n].name + " is still locked. " + SpellList.All[n].how, 3.5f); } }
            target = p.canCast ? Seek(rig) : null; var hold = p.Aiming || readyT > 0; readyT -= Time.deltaTime; var dir = target && (p.Aiming || Casting) ? (target.Point - (transform.position + Vector3.up * 1.4f)).normalized : rig.Forward; actor.aimDir = dir; actor.aimPoint = target && (p.Aiming || Casting) ? target.Point : Far(rig);
            if (!Casting) { actor.wandWant = hold ? 1 : 0; actor.gesture = null; wand.power = hold ? .22f : 0; wand.colour = Tint(spell); }
            if (!Casting && p.control && p.canCast && !p.Rolling && !p.Climbing && Any && !SpellBook.Holds && (Controls.Fake != null || Controls.PadInUse || Application.isEditor || Cursor.lockState == CursorLockMode.Locked) && Controls.CastDown) StartCoroutine(Cast(spell, target));
        }
        /// <summary>The spot under the middle of the view.</summary>
        Vector3 Far(CamRig rig) { var c = rig.cam.transform; var from = c.position + c.forward * (Vector3.Dot(transform.position + Vector3.up * 1.4f - c.position, c.forward) + .3f); return Physics.Raycast(from, c.forward, out var h, 40, actor.ground, QueryTriggerInteraction.Ignore) && h.distance > .3f ? h.point : from + c.forward * 18; }
        /// <summary>The best target near the middle of the view.</summary>
        SpellTarget Seek(CamRig rig)
        {
            SpellTarget best = null; var bs = 1e9f; var c = rig.cam.transform; var tight = Player.I.Aiming ? 1f : .8f;
            foreach (var t in SpellTarget.All)
            {
                if (!t.ready) continue; var d = t.Point - c.position; var dist = Vector3.Distance(t.Point, transform.position); if (dist > t.reach) continue; var ang = Vector3.Angle(c.forward, d); var edge = Mathf.Atan2(t.size, d.magnitude) * Mathf.Rad2Deg; var s = Mathf.Max(0, ang - edge * .8f); if (s > 13 * tight + t.wide) continue; s += dist * .12f; if (s < bs && !Behind(t, dist)) { bs = s; best = t; }
            }
            return best;
        }
        /// <summary>A loose stone stands in front of it, so the spell would meet the stone first.</summary>
        bool Behind(SpellTarget t, float dist) { var from = transform.position + Vector3.up * 1.4f; return Physics.Raycast(from, t.Point - from, out var h, dist, actor.ground, QueryTriggerInteraction.Ignore) && h.collider.GetComponentInParent<Breakable>(); }
        public IEnumerator Cast(Spell s, SpellTarget t, Vector3? at = null, bool quiet = false)
        {
            if (Casting) yield break; Casting = true; var g = isPlayer && !t ? Gesture.Snap : s == Spell.Restora ? Gesture.Restora : Gesture.Aperis; var col = Tint(s); wand.colour = col; actor.gesture = g; actor.gestureTime = 0; actor.wandWant = 1; var to = at ?? (t ? t.Point : isPlayer && actor.aimPoint != null ? actor.aimPoint.Value : transform.position + Vector3.up * 1.5f + actor.aimDir * 14); if (!isPlayer) actor.aimDir = (to - actor.head.position + Vector3.up * .15f).normalized;
            if (isPlayer) { var p = Player.I; if (!p.Aiming) { } }
            if (!isPlayer && Mathf.Abs(actor.speed) < .3f) actor.full.Play("q_Spell_Simple_Enter_M", .35f, .5f, .8f, 0, true); Sfx.Play("wand_swish", wand.tip.position, .8f); var pace = 1f; if (!quiet && Voice != null) { var word = Voice(s); if (word > 0 && g != Gesture.Snap) pace = g.release / word; } var time = 0f; var released = false; var holdUntil = g.length;
            while (time < holdUntil)
            {
                time += Time.deltaTime * (released ? 1 : pace); actor.gestureTime = Mathf.Min(time, g.length); wand.power = Mathf.Lerp(.35f, 1, U.Smooth(.1f, g.release, time)); if (Mathf.Abs(actor.speed) > .4f && actor.full.Name == "q_Spell_Simple_Enter_M") actor.full.Stop(.25f);
                if (!released && time >= g.release)
                {
                    released = true; if (!t && isPlayer && target && target.ready) t = target; Released?.Invoke(s, t); Sfx.Play(s == Spell.Restora ? "restora_cast" : "aperis_cast", wand.tip.position); if (isPlayer) CamRig.I.Shake(.12f, .3f); var ok = t && t.spell == s && t.ready && (t.allowed == null || t.allowed());
                    if (t) to = t.Point; else if (isPlayer && actor.aimPoint != null) to = actor.aimPoint.Value;
                    Bolt.Fire(wand.tip, to, col, s, ok && s == Spell.Restora, () => { Breakable.At(to, transform.position, s); if (!t) { Fx.Burst(to, -actor.aimDir, col, .5f); return; } if (t.spell != s) { Fx.Fizzle(to, col); if (t.wrongSpell != null) t.wrongSpell(); else Hint(t); } else if (!ok) { Fx.Fizzle(to, col); t.refused?.Invoke(); } else { Fx.Burst(to, -actor.aimDir, col, 1); t.struck?.Invoke(); } }, out var beam);
                    if (ok && s == Spell.Restora) { actor.strain = .8f; var limit = 14f; while (limit > 0 && t.finished != null && !t.finished()) { limit -= Time.deltaTime; wand.power = 1; yield return null; } beam?.End(); actor.strain = 0; holdUntil = Mathf.Max(holdUntil, time + .35f); }
                }
                yield return null;
            }
            if (!isPlayer) actor.full.Stop(.5f); wand.power = .1f; readyT = isPlayer ? .8f : 0; Casting = false; if (!isPlayer) { actor.wandWant = 0; wand.power = 0; }
        }
        /// <summary>Says which spell is needed, unless the last room's own scene does.</summary>
        void Hint(SpellTarget t) { var l = Level.I; if (!isPlayer || !l || !l.hints || (l.watcher && l.watcher.seal && t.gameObject == l.watcher.seal.gameObject)) return; l.hints.Note("This needs " + t.spell + "." + (Controls.PadInUse ? " Hold the left shoulder button and press " + Controls.Button((int)t.spell) : " Press " + ((int)t.spell + 1)) + " and cast again.", 3.5f); }
        /// <summary>Says the spell aloud and tells after how many seconds the light should leave the wand: on the last syllable.</summary>
        public Func<Spell, float> Voice;
    }
}
