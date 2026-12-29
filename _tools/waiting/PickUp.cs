using System;
using UnityEngine;

namespace Academy
{
    /// <summary>The lantern on the cave floor.</summary>
    public class PickUp : MonoBehaviour
    {
        public float reach = 1.9f; public Light lamp; [NonSerialized] public bool taken; bool near; public bool Within => near && !taken;
        void Update()
        {
            if (taken) return; var p = Player.I; if (!p) return; if (lamp) lamp.intensity = 5.5f * (1 + .10f * U.Noise(Time.time * 6, 3)); var n = Vector3.Distance(p.transform.position, transform.position) < reach;
            near = n; if (n && Level.I && Level.I.hints) Level.I.hints.Near(Controls.PadInUse ? Controls.Button(0) + "   Pick up the lantern" : "E  Pick up the lantern", 1);
            if (near && Controls.Interact) { taken = true; Sfx.Play("pickup", transform.position); Sfx.Play("lantern_on", transform.position, .7f); p.lantern.Give(true); gameObject.SetActive(false); }
        }
    }
}
