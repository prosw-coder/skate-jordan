using UnityEngine;

namespace SkateJordan
{
    [RequireComponent(typeof(Collider))]
    public sealed class CoinPickup : MonoBehaviour
    {
        [SerializeField, Min(1)] private int value = 1;
        [SerializeField] private GameObject visualRoot;

        private bool collected;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !other.GetComponentInParent<RunnerController>()) return;
            collected = true;
            RunManager.Instance?.AddCoin(value);
            if (visualRoot != null) visualRoot.SetActive(false);
            Destroy(gameObject);
        }
    }
}
