using UnityEngine;

namespace WizWorld
{
    /// <summary>
    /// An invisible point that the camera follows. It normally sits just ahead of the player.
    /// During the bridge spell it slides out so the whole gorge is in view.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public class CameraTarget : MonoBehaviour
    {
        public Transform player;
        public float lookAhead = 1.5f;
        public Vector3 bridgeView;
        public float slideTime = 0.9f;

        public bool ShowBridge { get; set; }

        Vector3 slideVelocity;

        void Update()
        {
            if (player == null || Time.deltaTime <= 0f) return;
            Vector3 goal = ShowBridge
                ? bridgeView
                : new Vector3(player.position.x + lookAhead, player.position.y, 0f);
            float time = ShowBridge ? slideTime : 0.25f;
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref slideVelocity, time);
        }
    }
}
