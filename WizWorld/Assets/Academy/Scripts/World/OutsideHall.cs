using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>The second half of Chapter One: the golden hall with its three treasures, the dragon that breaks in, and the room behind the door.</summary>
    public partial class Outside
    {
        [Header("The hall")] public Relic[] relics = new Relic[0]; public Transform doorL, doorR; public SpellTarget door; public Collider doorBlock, frontBlock, shieldLine; public Renderer seal; public Light doorLight, daylight; public Mend pieces; public Prowler guardian; public GameObject frontWhole, frontBroken, doorDark; public Transform[] flying = new Transform[0]; public int dayBeam = -1;
        [Header("The dragon")] public Drake drake; public DragonFire fire; public Renderer shield; public Light shieldLight; [Header("Behind the door")] public Transform paper;
        const float Top = 16.8f, Front = 108.2f, End = 134; float power, dayPower, dayShow, show, showWant, hitT = 99, crack, sealGlow = 1, calm = 1, doorPower; Vector3 hitAt, aim; bool burning, loud, fighting; Air.Shaft day; static readonly int ShowId = Shader.PropertyToID("_Show"), HitId = Shader.PropertyToID("_Hit"), CrackId = Shader.PropertyToID("_Crack"), ColourId = Shader.PropertyToID("_BaseColor"); static readonly Color Gold = new Color(1f, .72f, .30f);

        void Hall0()
        {
            power = shieldLight.intensity; shieldLight.intensity = 0; shield.enabled = false; dayPower = daylight.intensity; daylight.intensity = 0; doorPower = doorLight.intensity; doorLight.intensity = 0; door.ready = false; drake.gameObject.SetActive(false); frontBroken.SetActive(false); foreach (var f in flying) f.gameObject.SetActive(false); pieces.GetComponent<SpellTarget>().ready = arch.GetComponent<SpellTarget>().ready = bridge.GetComponent<SpellTarget>().ready = false; frontBlock.enabled = shieldLine.enabled = false;
        }
        void Start() { if (enabled && Air.I && dayBeam >= 0) { day = Air.I.shafts[dayBeam]; day.power = 0; } }
        Light above, table; Level.Zone study; bool look;      // the room behind the door is only drawn while the door is open, or when one is in it
        void Hall(float dt)
        {
            // a round lamp with shadows draws its surroundings six times: only the one that matters has them, and in the fight only the daylight from the broken front
            if (!above) { above = transform.Deep("Hall light 1").GetComponent<Light>(); table = transform.Deep("Lamp on the table").GetComponent<Light>(); } var room = look || stage == 8 || !doorBlock.enabled; doorDark.SetActive(!room);      // without the room the sky would shine through the gaps of the door
             if (study == null) study = Array.Find(Level.I.zones, z => z.name == "Study"); study.seeFrom = room ? -9999 : 9999; above.shadows = room || frontBroken.activeSelf ? LightShadows.None : LightShadows.Soft; table.shadows = room ? LightShadows.Soft : LightShadows.None;
            if (stage == 7 && daylight.enabled) { var away = Mathf.InverseLerp(Front + 11, Front + 19, rig.cam.transform.position.z - transform.position.z); if (day != null) day.power = dayShow * Mathf.Lerp(.12f, .6f, away); if (Air.I) Air.I.more = Mathf.Lerp(1, Mathf.Lerp(.35f, .8f, away), dayShow); } else if (Air.I) Air.I.more = 1;
            show = Mathf.MoveTowards(show, showWant, dt * 3); hitT += dt; shield.enabled = show > .001f; if (shield.enabled) { mp.Clear(); mp.SetFloat(ShowId, show); mp.SetFloat(CrackId, crack); mp.SetVector(HitId, new Vector4(hitAt.x, hitAt.y, hitAt.z, Mathf.Min(hitT, 90))); shield.SetPropertyBlock(mp); } shieldLight.intensity = power * show;
            if (stage == 7 && drake.gameObject.activeSelf) { var m = drake.Mouth; fire.Tick(burning, m, (aim - m).normalized, Vector3.zero, dt, show > .05f ? shield.transform : null, show); if (burning && show > .5f && hitT > .3f) { hitT = 0; hitAt = shield.transform.position + (m - shield.transform.position).normalized * shield.transform.lossyScale.x * .5f + UnityEngine.Random.insideUnitSphere * .7f; rig.Shake(.22f, .3f); } }
            calm = Mathf.MoveTowards(calm, Trace.Busy ? .22f : 1, dt * 2.5f); if (seal) { mp.Clear(); mp.SetColor(ColourId, Gold * (sealGlow * calm * (1.9f + .4f * Mathf.Sin(Time.time * 1.7f)))); seal.SetPropertyBlock(mp); seal.enabled = sealGlow > .01f; seal.transform.localRotation = Quaternion.Euler(0, 0, Time.time * 7); }
        }
        void Shut() { swirl.Clear(); swirl.show = 0; Show(0); if (panelBlock) panelBlock.enabled = true; }

        // ---- 5 a touch, a blink of light, and both stand on the other side of the stone
        IEnumerator Enter()
        {
            if (!entered) while (!entered) yield return null; stage = 5; prompt = false; p.control = false; p.actor.upper.Play("q_Interact", .15f, .3f); for (var t = 0f; t < .45f; t += Time.deltaTime) { Show(open + Time.deltaTime * 2.5f); yield return null; }
            Fx.Flash(W(swirlAt), new Color(.55f, .82f, 1f), 60, 14, 1f); Sfx.Play("shield_up", W(swirlAt), 1); rig.Shake(.5f, .5f); yield return Wait(.3f); H.Black(1, .16f); yield return Wait(.55f); G.Quiet(); H.Talk("", "", 0); Shut(); p.Teleport(W(inside), 0); G.Place(W(insideProf), W(inside + X(0, 0, 9))); G.Look.mood = p.face.mood = Face.Mood.Wonder; p.actor.lookWant = 0;
            rig.Play(new CamRig.Shot(W(inside + X(-.55f, 1.62f, 3.1f)), W(inside + X(.1f, 1.5f, 0)), W(inside + X(-.4f, 1.66f, 2.6f)), W(inside + X(.12f, 1.52f, 0)), 3.4f, 44, 40) { still = true }, 0); yield return Wait(.3f); H.Black(0, .7f); yield return Wait(.9f); StartCoroutine(Say(P("By all the old words...", Face.Mood.Wonder))); yield return Wait(2.0f);
            rig.Play(new CamRig.Shot(W(inside + X(-.3f, 2.1f, -.55f)), W(inside + X(0, 2.6f, 12)), W(inside + X(-.2f, 4.2f, 5.5f)), W(inside + X(0, 2.6f, 18)), 5.4f, 60, 52), 0); H.Title("The Golden Hall", 5); yield return Wait(5.0f);
            Stand(inside + X(-.2f, 0, .4f), inside + X(1.05f, 0, 1.3f), 1); yield return Scene(S("You really couldn't see it?", Face.Mood.Wonder), P("No. And I'll be honest with you, that worries me more than the dragon does.", Face.Mood.Worried)); Free(0);
        }
        // ---- 6 a door without a handle, and three treasures that share one thing
        static readonly string[] Lines = { "Aperture. The little opening that lets in the light.", "April. The month when the buds open.", "Aperitif. The small drink that opens a feast." };
        IEnumerator Treasures()
        {
            stage = 6; Level.I.Here(); G.Follow(new[] { A(.9f, Front + 7), A(.9f, End - 9), A(1.0f, End - 3.2f, true) }); H.Say("Go to the door at the far end", 8); while (Z < End - 7.6f) yield return null; Stand(X(-.6f, Top, End - 4.0f), X(.62f, Top, End - 3.0f), -1);
            rig.Play(new CamRig.Shot(W(-1.5f, Top + .7f, End - 7.0f), W(0, Top + 1.9f, End), W(-1.0f, Top + 1.2f, End - 5.6f), W(0, Top + 2.7f, End), 5.2f, 54, 46) { ease = true, still = true }, 0); yield return Say(P("No handle. No keyhole. Someone didn't want this door forced.", Face.Mood.Wonder)); yield return Scene(S("Then how do we open it?", Face.Mood.Wonder), P("With a word, I'd say. But not one I was ever taught. This time, you'll have to teach me.", Face.Mood.Warm, "m_gestic_talk_relaxed_01")); G.Hold(Firm(X(1.0f, Top, End - 2.2f)), W(0, Top + 1.5f, End - 8)); Free(200); H.Say("Look at the three treasures", 0);
            while (Array.Exists(relics, r => !r.seen)) { Relic near = null; var best = 2.3f; foreach (var r in relics) if (!r.seen) { var d = U.Flat(r.transform.position - p.transform.position).magnitude; if (d < best) { best = d; near = r; } } if (near && p.control) { H.Near(Key("E", Controls.Button(0)) + "   Look closer", 1); if (Controls.Interact) yield return Examine(near); } yield return null; }
            H.Say("", 0); yield return Whisper("Aper..."); yield return Ask();
        }
        IEnumerator Examine(Relic r)
        {
            film = true; p.control = false; H.Say("", 0); var from = r.W(r.eye); var at = r.W(r.look); rig.Play(new CamRig.Shot(from, at, Vector3.Lerp(from, at, .22f), at, 6.5f, 36, 30) { hand = .2f, still = true, ease = true, aperture = 3.4f }, .6f); yield return Wait(.45f); var foot = r.W(r.stand); foot.y = p.transform.position.y; p.Teleport(foot, U.Yaw(r.transform.position - foot)); yield return Wait(.15f); r.Open(); H.Title(r.word, 30, .9f);
            p.face.mood = Face.Mood.Wonder; yield return Say(S(Lines[(int)r.kind], Face.Mood.Wonder)); yield return Wait(.45f); H.Title("", 0); Free(U.Yaw(r.transform.position - foot), .7f); var left = Array.FindAll(relics, q => !q.seen).Length; if (left > 0) H.Say(left == 2 ? "Two more" : "One more", 0);
        }
        IEnumerator Ask()
        {
            Stand(X(-.55f, Top, End - 4.4f), X(.62f, Top, End - 3.4f), -1); yield return Scene(P("Three odd little treasures to keep together. What do they share?", Face.Mood.Warm, "m_gestic_talk_relaxed_01")); H.Title("<color=#FFD98F>APER</color>TURE     <color=#FFD98F>APR</color>IL     <color=#FFD98F>APER</color>ITIF", 90, .92f);
            yield return Quiz(new[] { "Light. They're all about light.", "They all open something.", "They're all very old." }, 1, k => new[] { k == 0 ? P("A drink, about light? What does each one do?", Face.Mood.Warm) : P("So am I, and nobody keeps me in a golden box. What does each one do?", Face.Mood.Warm) }); H.Title("", 0);
        }
        // ---- 7 the word that the hall gives away
        IEnumerator Word()
        {
            if (!film) Stand(X(-.55f, Top, End - 4.4f), X(.62f, Top, End - 3.4f), -1); rig.Play(new CamRig.Shot(W(-.9f, Top + 1.9f, End - 5.6f), W(0, Top + 2.3f, End), W(-.6f, Top + 2.0f, End - 4.6f), W(0, Top + 2.3f, End), 4, 48, 42) { still = true }, 0); for (var t = 0f; t < .8f; t += Time.deltaTime) { sealGlow = 1 + t * 2.2f; yield return null; } yield return Whisper("Aperis."); yield return Scene(S("Aperis. It means... you open.", Face.Mood.Wonder), P("Who told you that?", Face.Mood.Wonder), S("The hall did.", Face.Mood.Warm));
            p.Teleport(Firm(X(-.25f, Top, End - 4.6f)), 0); G.Place(Firm(X(-1.9f, Top, End - 2.9f)), p.transform.position); film = false; yield return Trace.Draw(Spell.Aperis, Key("Move the mouse along the light: up, over, and open", "Move a stick along the light: up, over, and open")); Learn(Spell.Aperis, "you open"); Free(0); Bid("Aperis", "door"); for (var t = 0f; t < 3.4f && !p.caster.Casting; t += Time.deltaTime) yield return null; yield return Wait(.3f); H.Say("", 0);
        }
        // ---- 8 the dragon comes through the wall
        IEnumerator Fight()
        {
            stage = 7; H.Title("", 0); loud = true; fighting = true; var d = drake.transform; p.control = false; if (Ambience.I) Ambience.I.battle = 1; Sfx.Play("dragon_far", W(0, Top + 6, Front - 10), 1); rig.Shake(.5f, 1.2f); p.Teleport(Firm(X(-.6f, Top, End - 6.2f)), 180); G.Place(Firm(X(.8f, Top, End - 7.0f)), W(0, Top + 2, Front)); p.face.mood = G.Look.mood = Face.Mood.Alert;
            rig.Play(new CamRig.Shot(W(1.9f, Top + 1.7f, End - 3.4f), W(-.3f, Top + 2.4f, Front), W(1.5f, Top + 1.6f, End - 4.6f), W(-.2f, Top + 2.9f, Front), 5, 52, 46) { hand = .7f, still = true }, 0); yield return Wait(.75f);
            frontWhole.SetActive(false); frontBroken.SetActive(true); frontBlock.enabled = true; Through(true); var mid = W(0, Top + 3, Front); for (var i = 0; i < 5; i++) { var q = mid + X((i - 2) * 1.7f, (i % 2) * 2 - .5f, .6f); Fx.Debris(q, 2.2f); Fx.Dust(q, 3.6f); } Fx.Flash(mid + X(0, 1, 2), new Color(1, .9f, .72f), 90, 22, .8f); Sfx.Play("coach_break", mid, 1, .8f); Sfx.Play("stone_fall", mid, 1, .7f); Sfx.Play("crash", mid, 1, .8f); rig.Shake(1.6f, 1.8f); StartCoroutine(Blocks());
            drake.gameObject.SetActive(true); drake.spread = 1; drake.beat = .35f; drake.power = .25f; drake.claws = .5f; drake.lookWant = 1; drake.look = p.actor.Eyes.position; drake.jawWant = 0; var far = W(0, Top + 4.2f, Front - 17); var here = W(.3f, Top + 1.7f, Front - 3.6f); d.SetPositionAndRotation(far, Quaternion.identity); drake.Pose(.02f); daylight.enabled = true;
            for (var t = 0f; t < 1; t += Time.deltaTime / 1.3f) { d.position = Vector3.Lerp(far, here, U.EaseOut(t)); drake.spread = Mathf.Lerp(1, .6f, U.EaseOut(t)); daylight.intensity = dayPower * U.Smooth(.05f, .5f, t); dayShow = U.Smooth(.1f, .7f, t); yield return null; } rig.Play(new CamRig.Shot(W(1.5f, Top + 1.5f, Front + 13.4f), W(.2f, Top + 2.9f, Front + 6), W(1.1f, Top + 1.5f, Front + 12.4f), W(.2f, Top + 3.0f, Front + 6), 3, 54, 48) { hand = .8f, still = true }, 0); drake.look = W(.9f, Top + .1f, Front + 10.6f); drake.jawWant = 1; Sfx.Play("dragon_roar", drake.Mouth, 1); rig.Shake(1.1f, 1.8f); StartCoroutine(Say(P("It's found us! Get behind me!", Face.Mood.Alert))); yield return Wait(1.9f);
            // his shield, just in time
            G.Quiet(); G.Place(Firm(X(0, Top, Front + 11.6f)), W(0, Top + 2, Front)); p.Teleport(Firm(X(1.5f, Top, Front + 15.6f)), 180); aim = W(0, Top + 1.5f, Front + 10.4f); shield.transform.position = aim; shieldLine.enabled = true; drake.look = aim; fire.speed = 26; fire.scale = .32f; var b = G.Body; b.gesture = Gesture.Shield; b.gestureTime = 0; b.wandWant = 1; b.aimDir = (drake.Head - b.Eyes.position).normalized; drake.jawWant = .3f; Sfx.Play("dragon_inhale", drake.Mouth, 1);
            rig.Play(new CamRig.Shot(W(4.0f, Top + .9f, Front + 13.4f), W(-.2f, Top + 2.1f, Front + 8.2f), W(3.7f, Top + 1.0f, Front + 12.8f), W(-.2f, Top + 2.2f, Front + 8.4f), 4, 58, 54) { hand = .6f, still = true }, 0); for (var t = 0f; t < .75f; t += Time.deltaTime) { b.gestureTime = Mathf.Min(t * 1.3f, Gesture.Shield.length); if (t > .4f && showWant < 1) { showWant = 1; Sfx.Play("shield_up", aim, 1); } yield return null; }
            StartCoroutine(Brace(b)); StartCoroutine(Waves()); yield return Wait(1.9f); rig.Play(new CamRig.Shot(W(1.05f, Top + 1.40f, Front + 10.0f), W(0, Top + 1.60f, Front + 11.6f), W(.95f, Top + 1.42f, Front + 10.15f), W(0, Top + 1.62f, Front + 11.6f), 3, 44, 40) { hand = .9f, still = true }, 0); yield return Say(P("I can hold it! Not for long!", Face.Mood.Pain)); var tg = pieces.GetComponent<SpellTarget>(); rig.Play(new CamRig.Shot(W(1.0f, Top + 1.5f, Front + 17.2f), tg.Point, W(.7f, Top + 1.45f, Front + 16.4f), tg.Point, 3, 46, 40) { hand = .5f, still = true }, 0); yield return Say(S("The guardian. It's only broken!", Face.Mood.Alert));
            // the student mends the one who was built to guard this place
            Free(200, .5f); p.face.mood = Face.Mood.Alert; if (SpellList.All[0].unlocked) SpellList.Pick(0); tg.ready = true; Bid("Restora", "broken guardian"); StartCoroutine(Glance(tg.Point, 1.6f)); while (!pieces.busy && !pieces.done) yield return null; H.Say("", 0); yield return Wait(.6f); p.control = false; rig.Play(new CamRig.Shot(W(.5f, Top + .9f, Front + 18.6f), W(-1.9f, Top + 1.2f, Front + 12.5f), W(.1f, Top + 1.7f, Front + 17.9f), W(-1.7f, Top + 1.8f, Front + 12), pieces.total + 1.4f, 54, 48) { hand = .4f, still = true, ease = true }, 0); while (!pieces.done) yield return null;
            guardian.Place(W(-2.5f, Top, Front + 13), 180); guardian.look = drake.Head; guardian.fury = 1; StartCoroutine(guardian.Roar(1.5f)); yield return Wait(1.6f); fighting = false; burning = false;
            rig.Play(new CamRig.Shot(W(1.3f, Top + .7f, Front + 17.8f), W(-.8f, Top + 1.8f, Front + 9), W(1.1f, Top + 1.0f, Front + 16.4f), W(-.5f, Top + 2.4f, Front + 7.5f), 3.2f, 58, 50) { hand = .7f, still = true }, 0); showWant = 0; shieldLine.enabled = false; yield return null; b.gesture = null; b.wandWant = 0; b.strain = 0; G.Place(Firm(X(3.0f, Top, Front + 19.4f)), W(0, Top + 2, Front)); p.Teleport(Firm(X(3.7f, Top, Front + 20)), 200); guardian.Place(W(-1.9f, Top, Front + 16.6f), 168); guardian.look = drake.Head; guardian.fury = 1; while (guardian.transform.position.z > W(0, 0, Front + 12.4f).z) { guardian.speed = Mathf.MoveTowards(guardian.speed, 6.5f, Time.deltaTime * 14); yield return null; } guardian.speed = 0;
            yield return guardian.Strike(drake.Head - Vector3.up * .5f, 2.9f, Hurt, .3f); StartCoroutine(Struggle()); Stand(X(-.4f, Top, End - 7.4f), X(.1f, Top, End - 9.0f), 1); rig.Play(Over(false, 40), 0); yield return Say(P("Oh, well done! Now the door! The door!", Face.Mood.Alert));
            // and opens the door with the word it was given
            Free(0, .4f); if (SpellList.All[1].unlocked) SpellList.Pick(1); door.ready = true; door.struck = () => { door.ready = false; }; door.finished = () => !door.ready; Bid("Aperis", "door"); G.Hold(Firm(X(1.7f, Top, End - 3.0f)), W(0, Top + 2, End)); while (door.ready) yield return null; H.Say("", 0); yield return Opens(); StartCoroutine(Say(P("Go, go, go!", Face.Mood.Alert))); H.Say("Run through the door", 5); G.Hold(W(1.0f, Top, End + 3.0f), W(0, Top + 1, End + 9)); while (Z < End + .7f) yield return null; yield return Slam();
        }
        void Hurt() { rig.Shake(1.2f, .8f); Fx.Burst(drake.Head, Vector3.forward, new Color(1f, .62f, .25f), 1.8f); Fx.Debris(drake.Head, 1.2f); Sfx.Play("dragon_roar", drake.Head, 1, 1.15f); drake.jawWant = 0; drake.look = drake.Head + new Vector3(6, 2, 1); }
        IEnumerator Struggle() { var n = 0; while (stage == 7 && guardian) { yield return Wait(.9f); drake.look = guardian.Head; drake.jawWant = .9f; Sfx.Play(n % 2 == 0 ? "dragon_roar" : "beast_roar", drake.Head, .8f, 1.1f); yield return Wait(.7f); guardian.look = drake.Head; if (stage == 7) yield return guardian.Strike(drake.Head - Vector3.up * .5f, 2.4f, Hurt, .4f); n++; } }
        IEnumerator Brace(Actor b) { while (showWant > 0) { b.strain = burning ? 1 : .45f; b.gesture = Gesture.Shield; b.gestureTime = Gesture.Shield.length; b.wandWant = 1; b.aimDir = (drake.Head - b.Eyes.position).normalized; yield return null; } }
        /// <summary>Breath after breath; each leaves more cracks in the shield.</summary>
        IEnumerator Waves() { while (fighting) { burning = true; Sfx.Play("dragon_fire", drake.Mouth, 1); drake.jawWant = 1; for (var t = 0f; t < 2.8f && fighting; t += Time.deltaTime) { crack = Mathf.MoveTowards(crack, .82f, Time.deltaTime * .045f); yield return null; } burning = false; drake.jawWant = .25f; if (!fighting) break; yield return Wait(.7f); Sfx.Play("dragon_inhale", drake.Mouth, .9f); yield return Wait(1.0f); } }
        /// <summary>The stones that the dragon throws into the hall.</summary>
        IEnumerator Blocks()
        {
            var n = flying.Length; var v = new Vector3[n]; var w = new Vector3[n]; var floor = W(0, Top, 0).y; for (var i = 0; i < n; i++) { var x = U.Noise(i * 1.7f, 3) * 3.6f; flying[i].gameObject.SetActive(true); flying[i].position = W(x, Top + .9f + 5.4f * Mathf.Abs(U.Noise(i * 2.3f, 5)) * 1.3f, Front + .3f); v[i] = X(x * .9f + U.Noise(i * 3.1f, 7) * 2.4f, 1.4f + 3 * U.Noise(i * 1.3f, 8), 6.5f + 5 * U.Noise(i * 2.9f, 9)); w[i] = X(U.Noise(i * 2.1f, 3), U.Noise(i * 2.7f, 4), U.Noise(i * 3.9f, 5)) * 700; }
            for (var t = 0f; t < 4; t += Time.deltaTime) { var dt = Time.deltaTime; for (var i = 0; i < n; i++) { if (v[i] == Vector3.zero) continue; v[i] += Vector3.down * (11 * dt); var q = flying[i].position + v[i] * dt; if (q.y < floor + .16f) { q.y = floor + .16f; v[i] = X(v[i].x * .55f, Mathf.Abs(v[i].y) * .24f, v[i].z * .55f); w[i] *= .5f; if (v[i].sqrMagnitude < .12f) v[i] = Vector3.zero; } flying[i].position = q; flying[i].Rotate(w[i] * dt, Space.World); } yield return null; }
        }
        /// <summary>The seal turns, breaks up, and both leaves swing away.</summary>
        IEnumerator Opens()
        {
            Sfx.Play("ward_turn", door.Point, 1, 1.2f); for (var t = 0f; t < .5f; t += Time.deltaTime) { sealGlow = 1 + 6 * t; seal.transform.localScale = Vector3.one * (2.4f + t * 1.2f); yield return null; } Fx.Burst(door.Point, Vector3.back, Caster.Tint(Spell.Aperis), 2); Sfx.Play("deep_move", door.Point, 1, 1.3f); rig.Shake(.3f, .8f); doorBlock.enabled = false; foreach (var r in relics) if (r.sign) r.sign.enabled = false;
            for (var t = 0f; t < 1; t += Time.deltaTime / 1.25f) { var e = U.EaseOut(t); Leaves(e); sealGlow = (1 - e) * 3; doorLight.intensity = doorPower * e; yield return null; } Leaves(1); sealGlow = 0;
        }
        void Leaves(float k) { doorR.localRotation = Quaternion.Euler(0, 98 * k, 0); doorL.localRotation = Quaternion.Euler(0, -98 * k, 0); }
        /// <summary>From inside of the small room: they are through, and the door falls shut behind them.</summary>
        IEnumerator Slam()
        {
            p.control = false; film = true; H.Say("", 0); H.Black(1, .10f); yield return Wait(.16f); Stand(X(-.55f, Top, End + 2.7f), X(.70f, Top, End + 2.4f), 1); p.transform.rotation = Quaternion.Euler(0, 180, 0); p.actor.lookPoint = W(0, Top + 1.7f, End); G.Place(Firm(X(.70f, Top, End + 2.4f)), W(.3f, Top + 1.5f, End)); rig.Play(new CamRig.Shot(W(1.5f, Top + 1.5f, End + 5.2f), W(-.1f, Top + 1.7f, End), W(1.3f, Top + 1.45f, End + 4.7f), W(-.1f, Top + 1.6f, End), 5, 54, 48) { hand = .5f, still = true }, 0); H.Black(0, .12f); Sfx.Play("dragon_roar", W(0, Top + 3, Front + 6), 1); Fx.Flash(W(0, Top + 2, End - 3), new Color(1, .5f, .16f), 60, 16, .9f);
            for (var t = 0f; t < 1; t += Time.deltaTime / .5f) { Leaves(1 - U.EaseIn(t)); yield return null; } Leaves(0); stage = 8; Through(false); burning = false; fire.Stop(); doorBlock.enabled = true; Sfx.Play("crash", door.transform.position, 1, .6f); Sfx.Play("stone_fall", door.transform.position, 1, .6f); rig.Shake(1.3f, 1.0f); Fx.Dust(W(0, Top + .4f, End + .8f), 2); Fx.Dust(W(0, Top + 3.2f, End + 1.4f), 1.6f); drake.gameObject.SetActive(false); guardian.gameObject.SetActive(false); doorLight.intensity = 0; loud = false; if (Ambience.I) { Ambience.I.battle = 0; Ambience.I.music = 0; }
            yield return Wait(1.7f);
        }
        /// <summary>What can be seen of the coast through the broken front: only what is near it, and large things. Once the door has fallen shut, nothing of the coast and only the door's end of the hall.</summary>
        void Through(bool open)
        {
            if (!open) { daylight.enabled = false; if (day != null) day.power = 0; frontBroken.SetActive(false); }      // without the front the sun goes too (Level.Day)
             var hole = W(0, Top + 3, Front); var end = W(0, 0, End - 1.2f).z; foreach (var z in Level.I.zones)
            {
                if (z.name == "Hillside") { z.seeTo = open ? 9999 : Door + 4; if (open) z.parts = Array.FindAll(z.parts, q => { if (!q) return false; var size = q.bounds.size.magnitude; var far = q.bounds.SqrDistance(hole); return size > 14 || far < 16 * 16 || size > 4 && far < 46 * 46; }); }
                else if (z.name == "Golden hall" && !open) foreach (var q in z.parts) if (q && q.bounds.max.z < end) q.forceRenderingOff = true;
            }
        }
        // ---- 9 the room behind the door
        IEnumerator Paper()
        {
            stage = 8; if (Ambience.I) Ambience.I.music = 0; StartCoroutine(Tick()); Stand(X(-.5f, Top, End + 2.7f), X(.68f, Top, End + 2.35f), 1); p.transform.rotation = Quaternion.Euler(0, 180, 0); p.actor.lookPoint = W(0, Top + 1.7f, End); G.Place(Firm(X(.68f, Top, End + 2.35f)), W(.3f, Top + 1.5f, End)); p.face.mood = Face.Mood.Fear; rig.Play(new CamRig.Shot(W(-.12f, Top + 1.52f, End + .75f), W(.10f, Top + 1.47f, End + 2.6f), W(-.05f, Top + 1.52f, End + .85f), W(.10f, Top + 1.48f, End + 2.6f), 8, 48, 45) { hand = .4f, still = true }, 0);
            yield return Say(S("Is it holding?", Face.Mood.Fear)); yield return Wait(.5f); yield return Say(P("It's holding.", Face.Mood.Worried)); yield return Wait(.3f); p.Teleport(p.transform.position, 12); p.actor.lookPoint = paper.position; rig.Play(new CamRig.Shot(W(-1.25f, Top + 1.75f, End + 1.9f), paper.position + Vector3.up * .15f, W(-1.0f, Top + 1.72f, End + 2.3f), paper.position + Vector3.up * .1f, 6, 44, 36) { hand = .3f, still = true, ease = true }, 0); yield return Wait(.5f); yield return Say(S("That's Mr. Pell's newspaper.", Face.Mood.Wonder));
            Free(12, .6f); p.canCast = false; H.Say("", 0); G.Hold(Firm(X(1.45f, Top, End + 3.2f)), paper.position); while (true) { if (U.Flat(paper.position - p.transform.position).magnitude < 1.7f) { H.Near(Key("E", Controls.Button(0)) + "   Read the newspaper", 1); if (Controls.Interact) break; } yield return null; }
            // the date, the headline, and a face that has to lie
            Stand(X(-.45f, Top, End + 4.55f), X(1.35f, Top, End + 3.9f), 1); p.transform.rotation = Quaternion.Euler(0, U.Yaw(paper.position - p.transform.position), 0); p.actor.lookPoint = paper.position; Vector3 L(float x, float y, float z) => paper.TransformPoint(x, y, z); CamRig.Shot Page(Vector3 a, Vector3 la, Vector3 c, Vector3 lc, float time, float f) => new CamRig.Shot(a, la, c, lc, time, f, f) { hand = .12f, still = true, ease = true, up = paper.forward }; var near0 = rig.cam.nearClipPlane; rig.cam.nearClipPlane = .02f;
            rig.Play(Page(L(-.03f, .115f, .150f), L(-.02f, 0, .167f), L(.02f, .105f, .152f), L(.02f, 0, .167f), 4.6f, 36), 0); p.face.mood = Face.Mood.Worried; yield return Wait(1.3f); yield return Say(S("Professor... it has tomorrow's date.", Face.Mood.Worried)); yield return Wait(.3f); rig.cam.nearClipPlane = near0; G.Look.mood = Face.Mood.Alert; rig.Play(Near(false, 30, 6), 0); yield return Say(P("What does it say?", Face.Mood.Worried)); rig.cam.nearClipPlane = .02f;
            Sfx.Play("deep_move", paper.position, .8f, .6f); rig.Play(Page(L(-.05f, .22f, .060f), L(-.045f, 0, .095f), L(.05f, .22f, .056f), L(.045f, 0, .090f), 3.6f, 40), 0); yield return Wait(3.5f); rig.Play(Page(L(0, .34f, -.075f), L(0, 0, -.035f), L(.004f, .20f, -.070f), L(.004f, 0, -.050f), 4.2f, 40), 0); yield return Wait(4.0f); rig.cam.nearClipPlane = near0;
            p.actor.lookPoint = eyeP; p.face.mood = Face.Mood.Fear; rig.Play(Near(true, 24, 6), 0); yield return Wait(1.5f); yield return Say(S("Nothing. It doesn't say anything.", Face.Mood.Worried)); yield return Wait(.7f); H.Black(1, .05f); Sfx.Flat("crash", .9f, .45f); H.Talk("", "", 0); yield return Wait(1.8f); H.Card("Tomorrow's Paper", "Chapter Two", 600); Debug.Log("Reached: the end"); yield return Wait(3.4f); H.Say(Key("Enter", Controls.Button(3)) + "   play Chapter One again", 0); while (!Controls.Confirm) yield return null; foreach (var e in SpellList.All) e.unlocked = false; UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
        /// <summary>A clock in a silent room.</summary>
        IEnumerator Tick() { var n = 0; while (stage == 8) { Sfx.Play("stone_set", W(-2.6f, Top + 1.7f, End + 5.4f), .10f, n++ % 2 == 0 ? 2.6f : 2.3f); yield return Wait(1); } }
    }
}
