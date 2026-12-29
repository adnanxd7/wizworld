using System.Collections;
using UnityEngine;

namespace WizWorld
{
    /// <summary>One carved stone. It waits on a ledge and becomes part of the bridge.</summary>
    public class BridgeStone : MonoBehaviour
    {
        [Tooltip("Which line of LevelText is carved here. 0 is the first stone of the story.")]
        public int line;
        public Vector3 bridgeSize = new Vector3(4f, 0.6f, 3f);
        public Renderer stoneRenderer;
        public Collider stoneCollider;
        public Material asleep;
        public Material awake;
        public Material chosen;
        public Material cracked;

        public bool IsAwake { get; private set; }
        public bool Placed { get; private set; }

        Vector3 home;
        Vector3 homeSize;
        Quaternion homeTurn;

        void Awake()
        {
            home = transform.position;
            homeSize = transform.localScale;
            homeTurn = transform.rotation;
            stoneCollider.enabled = false; // you can walk past it until it is part of the bridge
            stoneRenderer.sharedMaterial = asleep;
        }

        public void Wake()
        {
            IsAwake = true;
            stoneRenderer.sharedMaterial = awake;
        }

        public void ShowChosen(bool isChosen)
        {
            if (IsAwake && !Placed) stoneRenderer.sharedMaterial = isChosen ? chosen : awake;
        }

        /// <summary>0 is resting on the ledge, 1 is hanging above its place in the bridge.</summary>
        public void Lift(float amount, Vector3 slot)
        {
            float t = Mathf.SmoothStep(0f, 1f, amount);
            Vector3 above = slot + Vector3.up * 1.2f;
            Vector3 position = Vector3.Lerp(home, above, t);

            // The longer you hold, the steadier it gets.
            float shake = amount > 0f ? (1f - amount) * 0.12f : 0f;
            position.x += Mathf.Sin(Time.time * 31f) * shake;
            position.y += Mathf.Sin(Time.time * 23f) * shake;

            transform.position = position;
            transform.localScale = Vector3.Lerp(homeSize, bridgeSize, t);
            transform.rotation = Quaternion.Slerp(homeTurn, Quaternion.identity, t);
        }

        public IEnumerator LockInto(Vector3 slot)
        {
            Vector3 from = transform.position;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.35f)
            {
                transform.position = Vector3.Lerp(from, slot, t * t);
                yield return null;
            }
            transform.position = slot;
            transform.localScale = bridgeSize;
            transform.rotation = Quaternion.identity;
            stoneRenderer.sharedMaterial = awake;
            stoneCollider.enabled = true;
            Placed = true;
        }

        public IEnumerator CrackAndFall()
        {
            stoneRenderer.sharedMaterial = cracked;
            Vector3 hang = transform.position;
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                transform.position = hang + Vector3.right * (Mathf.Sin(t * 60f) * 0.05f);
                yield return null;
            }

            Vector3 size = transform.localScale;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.6f)
            {
                transform.position = Vector3.Lerp(hang, home, t * t);
                transform.localScale = Vector3.Lerp(size, homeSize, t);
                transform.rotation = Quaternion.Slerp(Quaternion.identity, homeTurn, t);
                yield return null;
            }
            transform.position = home;
            transform.localScale = homeSize;
            transform.rotation = homeTurn;
            stoneRenderer.sharedMaterial = awake;
        }
    }
}
