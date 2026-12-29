using UnityEngine;

namespace WizWorld
{
    /// <summary>Used only when Cinemachine is not installed. It follows the same target.</summary>
    [DefaultExecutionOrder(100)]
    public class SimpleSideCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 2.4f, -13f);

        void LateUpdate()
        {
            if (target != null) transform.position = target.position + offset;
        }
    }
}
