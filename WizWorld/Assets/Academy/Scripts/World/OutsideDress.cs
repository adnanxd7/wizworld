using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    public partial class Outside
    {
        /// <summary>For the start in a browser: the story's own pictures are drawn once behind the black screen, with everybody and everything that appears in them. What is missing here gets its graphics program while playing, and each of those is a stop. place: tells the level whose light and air to use.</summary>
        public IEnumerator Dress(CamRig rig, Action<float> place)
        {
            var near = rig.cam.nearClipPlane;
            IEnumerator See(Vector3 from, Vector3 to, float fov, int frames = 3, bool people = true, bool burn = false)
            {
                var a = W(from); var b = W(to); rig.spy = a; rig.spyLook = b; rig.spyFov = fov; place(a.z); if (people) { var d = U.Flat(b - a).normalized; var r = Vector3.Cross(Vector3.up, d); var at = a + d * 2.3f + Vector3.down * 1.5f; p.Teleport(at + r * .5f, U.Yaw(-d)); G.Place(at - r * .5f, a); }
                for (var i = 0; i < frames; i++) { if (burn) { var m = drake.Mouth; fire.Tick(true, m, (aim - m).normalized, Vector3.zero, .06f, shield.transform, 1); } yield return null; }
            }
            // the coast, the bridge, the dragon beside it, the wall with the light in it
            swirl.show = 1; Show(1.35f); yield return See(X(1.7f, 10.7f, -4.4f), X(.4f, 10.2f, 8), 56); yield return See(X(-1.6f, 14.4f, 43), X(0, 12.8f, 58), 56);
            drake.gameObject.SetActive(true); drake.enabled = true; drake.spread = 1; drake.transform.SetPositionAndRotation(W(12, 15, 68), Quaternion.Euler(0, 200, 0)); yield return See(X(.4f, 14.3f, 54), X(9, 14, 68), 56); yield return See(X(.6f, Top + 1.5f, 97.6f), swirlAt, 56); yield return See(swirlAt + X(.5f, .2f, -2.6f), swirlAt, 50, 4, false);
            // the hall as it is found: the two at the threshold, the hall, the door, the treasures opening
            var h = inside; drake.gameObject.SetActive(false); sealGlow = 1; if (seal) seal.enabled = true; yield return See(h + X(-.55f, 1.62f, 3.1f), h + X(.1f, 1.5f, 0), 44); yield return See(h + X(-.3f, 2.1f, -.55f), h + X(0, 2.6f, 12), 60); yield return See(X(-1.5f, Top + 1.6f, End - 7), X(0, Top + 1.9f, End), 54);
            foreach (var r in relics) { r.Set(.5f); yield return See(transform.InverseTransformPoint(r.W(r.eye)), transform.InverseTransformPoint(r.W(r.look)), 36, 2, false); r.Set(1); yield return null; }
            // the dragon in the broken front, its fire on the shield, stones in the air, the guardian on its feet
            frontWhole.SetActive(false); frontBroken.SetActive(true); drake.gameObject.SetActive(true); drake.spread = .6f; drake.claws = .5f; drake.jawWant = 1; drake.transform.SetPositionAndRotation(W(.3f, Top + 1.7f, Front - 3.6f), Quaternion.identity); drake.Pose(.05f); daylight.enabled = true; daylight.intensity = dayPower; if (day != null) day.power = 1; guardian.gameObject.SetActive(true); guardian.enabled = true; guardian.Place(W(-2.5f, Top, Front + 13), 180); for (var i = 0; i < flying.Length; i++) { flying[i].gameObject.SetActive(true); flying[i].position = W(-3 + i * 6f / flying.Length, Top + 2.5f, Front + 6); }
            aim = W(0, Top + 1.5f, Front + 10.4f); shield.transform.position = aim; shield.enabled = true; shieldLight.intensity = power; mp.Clear(); mp.SetFloat(ShowId, 1); mp.SetFloat(CrackId, .5f); mp.SetVector(HitId, new Vector4(aim.x, aim.y, aim.z, .1f)); shield.SetPropertyBlock(mp);
            yield return See(X(1.9f, Top + 1.7f, End - 3.4f), X(-.3f, Top + 2.4f, Front), 52, 6, true, true); yield return See(X(4, Top + .9f, Front + 13.4f), X(-.2f, Top + 2.1f, Front + 8.2f), 58, 6, false, true); yield return See(X(.5f, Top + .9f, Front + 18.6f), X(-1.9f, Top + 1.2f, Front + 12.5f), 54, 3); yield return See(X(-.2f, Top + 1.7f, Front + 12), X(0, Top + 1.7f, End), 50, 3);
            // the open door, the small room behind it, the newspaper
            look = true; Hall(0); Leaves(1); doorLight.intensity = doorPower; yield return See(X(.3f, Top + 1.6f, End - 4), X(0, Top + 1.5f, End + 4), 56); Leaves(0); doorLight.intensity = 0; yield return See(X(1.5f, Top + 1.5f, End + 5.2f), X(-.1f, Top + 1.7f, End), 54); yield return See(X(-1.25f, Top + 1.75f, End + 1.9f), transform.InverseTransformPoint(paper.position), 44, 2); rig.cam.nearClipPlane = .02f; yield return See(transform.InverseTransformPoint(paper.TransformPoint(0, .34f, -.075f)), transform.InverseTransformPoint(paper.TransformPoint(0, 0, -.035f)), 40, 2, false); rig.cam.nearClipPlane = near;
            // everything back to how it was
            look = false; Hall(0); fire.Stop(); swirl.Clear(); swirl.show = 0; Show(0); frontWhole.SetActive(true); foreach (var r in relics) r.Set(0); if (day != null) day.power = 0; daylight.enabled = false; daylight.intensity = 0; shieldLight.intensity = 0; shield.enabled = false; shield.SetPropertyBlock(null); foreach (var f in flying) f.gameObject.SetActive(false); drake.jawWant = drake.claws = 0; Rouse(false); rig.spy = null;
        }
    }
}
