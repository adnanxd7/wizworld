using UnityEngine;

namespace Academy
{
    public class GymLogic : MonoBehaviour
    {
        void Start() { var p = Player.I; p.canCast = true; p.caster.Learn(Spell.Aperis); p.caster.Learn(Spell.Restora); CamRig.I.Behind(p.transform); p.lantern.Give(false); Application.targetFrameRate = 60; }
        // clicking or walking catches the mouse so it can turn the camera; Escape lets it go
        void Update() { if (Controls.Fake == null) { if (Cursor.lockState == CursorLockMode.None && (Controls.CastDown || Controls.Aim || Controls.Move.sqrMagnitude > .1f)) Cursor.lockState = CursorLockMode.Locked; if (Controls.Pause) Cursor.lockState = CursorLockMode.None; } Shader.SetGlobalFloat("_AFrame", Time.frameCount % 64); }
    }
}
