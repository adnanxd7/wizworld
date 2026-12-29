using System;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>A file of modelled pieces (.amesh). Each piece is a mesh plus the names of the materials it uses.</summary>
    public class AMeshSet : ScriptableObject
    {
        [Serializable] public class Piece { public string name; public Mesh mesh; public string[] slots; public string[] bones; public int[] parents; public Matrix4x4[] rest; }
        public List<Piece> pieces = new List<Piece>();
        public Piece Find(string n) { foreach (var p in pieces) if (p.name == n) return p; return null; }
    }
}
