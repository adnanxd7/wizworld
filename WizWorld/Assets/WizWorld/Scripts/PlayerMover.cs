using UnityEngine;

namespace WizWorld
{
    /// <summary>Walks and jumps left and right. The player never leaves the side-on path.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMover : MonoBehaviour
    {
        [Header("Feel: change these while playing to try them out")]
        public float walkSpeed = 5f;
        public float acceleration = 30f;
        public float jumpHeight = 1.9f;
        public float gravity = 24f;

        [Header("Set by the level builder")]
        public Transform body;
        public float fallLimit = -11f;

        /// <summary>True while a spell is being cast, so the player stands still.</summary>
        public bool Locked { get; set; }
        public bool Grounded { get { return controller != null && controller.isGrounded; } }

        const float CoyoteTime = 0.1f;   // you can still jump just after leaving an edge
        const float JumpBuffer = 0.12f;  // a jump pressed just before landing still counts

        CharacterController controller;
        Vector3 startPoint;
        float speed;
        float fallSpeed;
        float sinceGrounded;
        float sinceJumpPressed = 1f;
        float facing = 1f;
        float walkCycle;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            startPoint = transform.position;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            float wanted = Locked ? 0f : WizInput.Move * walkSpeed;
            speed = Mathf.MoveTowards(speed, wanted, acceleration * dt);

            sinceGrounded = controller.isGrounded ? 0f : sinceGrounded + dt;
            sinceJumpPressed = !Locked && WizInput.JumpPressed ? 0f : sinceJumpPressed + dt;

            if (controller.isGrounded && fallSpeed < 0f) fallSpeed = -2f;

            if (sinceJumpPressed < JumpBuffer && sinceGrounded < CoyoteTime)
            {
                fallSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
                sinceJumpPressed = 1f;
                sinceGrounded = 1f;
            }

            fallSpeed = Mathf.Max(fallSpeed - gravity * dt, -25f);

            Vector3 step = new Vector3(speed, fallSpeed, 0f) * dt;
            step.z = -transform.position.z; // stay on the path
            CollisionFlags hit = controller.Move(step);
            if ((hit & CollisionFlags.Above) != 0 && fallSpeed > 0f) fallSpeed = 0f;
            if ((hit & CollisionFlags.Sides) != 0) speed = 0f;

            if (transform.position.y < fallLimit) ReturnToStart();

            AnimateBody(dt);
        }

        void ReturnToStart()
        {
            controller.enabled = false;
            transform.position = startPoint;
            controller.enabled = true;
            speed = 0f;
            fallSpeed = 0f;
        }

        void AnimateBody(float dt)
        {
            if (body == null) return;
            if (Mathf.Abs(speed) > 0.1f) facing = Mathf.Sign(speed);

            Quaternion turn = Quaternion.Euler(0f, facing > 0f ? 0f : 180f, 0f);
            body.localRotation = Quaternion.Slerp(body.localRotation, turn, 1f - Mathf.Exp(-14f * dt));

            walkCycle += Mathf.Abs(speed) * dt * 2.4f;
            float bob = controller.isGrounded && Mathf.Abs(speed) > 0.1f
                ? Mathf.Abs(Mathf.Sin(walkCycle)) * 0.07f
                : 0f;
            body.localPosition = new Vector3(0f, bob, 0f);
        }
    }
}
