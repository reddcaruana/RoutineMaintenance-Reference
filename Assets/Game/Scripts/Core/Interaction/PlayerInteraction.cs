using UnityEngine;

namespace Game.Core.Interaction
{
    // A capsule cast checks a volume in front of the player
    // We ask the nearest usable object to decide what happens.
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Physics Cast Settings")]
        [SerializeField, Tooltip("The radius of the physics cast.")]
        private float castRadius = 0.5f;

        [SerializeField, Tooltip("The height used to position the upper end of the capsule.")]
        private float castHeight = 1.2f;

        [SerializeField, Tooltip("The interaction range.")]
        private float detectionRange = 4f;

        [SerializeField, Tooltip("The layers to take into consideration.")]
        private LayerMask interactionLayers = Physics.DefaultRaycastLayers;

        // Reuse the same array each time the player interacts
        private readonly RaycastHit[] results = new RaycastHit[8];

        private void Awake()
        {
            if (interactionLayers.value == 0)
                Debug.LogWarning("Select at least one layer under Interaction Layers.", this);
        }

        public void Interact()
        {
            // The two points are the centres of the spheres at either end of the capsule
            var bottom = transform.position + Vector3.up * (castRadius + 0.05f);
            var top = transform.position + Vector3.up * (castHeight - 0.1f);

            // Cast the capsule forwards and store up to eight hits in results
            var hitCount = Physics.CapsuleCastNonAlloc(
                bottom, top, castRadius,
                transform.forward, results, detectionRange,
                interactionLayers, QueryTriggerInteraction.Collide);

            var interactable = GetClosestInteractable(hitCount);
            interactable?.Interact();
        }

        private IInteractable GetClosestInteractable(int hitCount)
        {
            // The hits aren't necessarily returned in order of distance
            var bestDistance = Mathf.Infinity;
            IInteractable bestTarget = null;

            // Entries past hitCount may still contain results from a previous cast
            for (var i = 0; i < hitCount; i++)
            {
                var hit = results[i];

                if (hit.distance >= bestDistance)
                    continue;

                // The collider may be on a child of the object we're interacting with
                var interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable == null)
                    continue;

                bestDistance = hit.distance;
                bestTarget = interactable;
            }

            return bestTarget;
        }
    }
}
