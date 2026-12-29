using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>Something a spell can work on.</summary>
    public class SpellTarget : MonoBehaviour
    {
        public static readonly List<SpellTarget> All = new List<SpellTarget>();
        public Spell spell; public string label = ""; public Vector3 centre; public float reach = 24, size = 1.6f; [Tooltip("Extra degrees from which it can still be aimed at")] public float wide = 0; public bool ready = true;
        /// <summary>Returns true if the spell may work now. When it returns false the spell fizzles.</summary>
        public Func<bool> allowed; public Action struck, refused, wrongSpell; public Func<bool> finished;
        public Vector3 Point => transform.TransformPoint(centre);
        void OnEnable() { All.Add(this); } void OnDisable() { All.Remove(this); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { All.Clear(); }
    }
}
