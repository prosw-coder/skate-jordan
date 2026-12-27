using UnityEngine;

namespace SkateJordan
{
    [RequireComponent(typeof(Collider))]
    public sealed class Obstacle : MonoBehaviour
    {
        private void Reset()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = false;
        }
    }
}
