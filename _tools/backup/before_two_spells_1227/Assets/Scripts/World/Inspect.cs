using System;
using UnityEngine;

namespace Academy
{
    /// <summary>Something worth a closer look: come near, press E, and the eyes rest on it while a few words appear.</summary>
    public class Inspect : MonoBehaviour
    {
        public float reach = 3; public string prompt = "Look closer"; [TextArea] public string[] words = new string[0]; public Vector3 look; public float time = 4.5f; [NonSerialized] public int seen; float busy;
        void Update()
        {
            var p = Player.I; var l = Level.I; if (!p || !l || !l.hints) return; var rig = CamRig.I; var at = transform.TransformPoint(look);
            if (busy > 0) { busy -= Time.deltaTime; var near = U.Flat(at - p.transform.position).magnitude < reach + 1.5f; rig.focus = at; rig.focusWeight = near && busy > .6f && !p.Aiming ? .5f : 0; p.actor.lookPoint = at; p.actor.lookWant = near && busy > .4f ? 1 : 0; if (busy <= 0) rig.focusWeight = 0; return; }
            if (words.Length == 0 || !p.control || p.Aiming || U.Flat(at - p.transform.position).magnitude > reach || (l.lantern && l.lantern.Within)) return;
            l.hints.Near((Controls.PadInUse ? Controls.Button(0) + "   " : "E  ") + prompt); if (!Controls.Interact) return; l.hints.Talk("Student", words[seen % words.Length], time); seen++; busy = time; Sfx.Play("cloth_step", p.transform.position, .5f);
        }
    }
}
