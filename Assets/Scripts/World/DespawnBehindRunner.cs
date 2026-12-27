using UnityEngine;

namespace SkateJordan
{
    /// <summary>Destroys a spawned prop after it falls safely behind the runner.</summary>
    public sealed class DespawnBehindRunner : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(1f)] private float behindDistance = 35f;

        public void Initialize(Transform followTarget, float distance = 35f)
        {
            target = followTarget;
            behindDistance = Mathf.Max(1f, distance);
        }

        private void Update()
        {
            if (target != null && target.position.z - transform.position.z > behindDistance)
                Destroy(gameObject);
        }
    }
}
