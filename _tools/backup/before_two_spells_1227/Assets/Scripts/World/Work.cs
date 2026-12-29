using System;
using UnityEngine;

namespace Academy
{
    /// <summary>Something in the world that is put right by a spell: it is at rest, being mended, or done.</summary>
    public abstract class Work : MonoBehaviour { [NonSerialized] public bool busy, done; }
}
