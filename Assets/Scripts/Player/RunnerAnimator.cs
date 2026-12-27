using UnityEngine;

namespace SkateJordan
{
    /// <summary>
    /// Optional Animator bridge. Create matching float/bool parameters in the Animator Controller.
    /// </summary>
    public sealed class RunnerAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private string groundedParameter = "Grounded";
        [SerializeField] private string verticalSpeedParameter = "VerticalSpeed";
        [SerializeField] private string runSpeedParameter = "RunSpeed";

        private int groundedHash;
        private int verticalSpeedHash;
        private int runSpeedHash;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (characterController == null) characterController = GetComponentInParent<CharacterController>();

            groundedHash = Animator.StringToHash(groundedParameter);
            verticalSpeedHash = Animator.StringToHash(verticalSpeedParameter);
            runSpeedHash = Animator.StringToHash(runSpeedParameter);
        }

        private void Update()
        {
            if (animator == null || characterController == null) return;

            animator.SetBool(groundedHash, characterController.isGrounded);
            animator.SetFloat(verticalSpeedHash, characterController.velocity.y);
            animator.SetFloat(runSpeedHash, characterController.velocity.magnitude);
        }
    }
}
