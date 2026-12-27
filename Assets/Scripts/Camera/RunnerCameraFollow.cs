using UnityEngine;

namespace SkateJordan
{
    public sealed class RunnerCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5.2f, -8f);
        [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.12f;
        [SerializeField, Min(0f)] private float lookAhead = 7f;
        [SerializeField, Min(0.1f)] private float lookHeight = 1.3f;

        private Vector3 velocity;

        private void Start()
        {
            if (target == null)
            {
                RunnerController runner = FindObjectOfType<RunnerController>();
                if (runner != null) target = runner.transform;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPosition, ref velocity, positionSmoothTime);

            Vector3 lookPoint = target.position + Vector3.up * lookHeight + Vector3.forward * lookAhead;
            transform.rotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        }
    }
}
