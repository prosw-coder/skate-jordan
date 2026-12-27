using UnityEngine;

namespace SkateJordan
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class RunnerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float forwardSpeed = 9f;
        [SerializeField, Min(0f)] private float laneChangeSpeed = 12f;
        [SerializeField, Min(0.1f)] private float laneWidth = 2.5f;
        [SerializeField] private float jumpHeight = 2.2f;
        [SerializeField] private float gravity = -24f;
        [SerializeField, Min(0.1f)] private float slideDuration = 0.8f;

        [Header("Swipe")]
        [SerializeField, Min(10f)] private float swipeThresholdPixels = 55f;

        private CharacterController controller;
        private int lane = 1;
        private float verticalVelocity;
        private float slideTimer;
        private Vector2 touchStart;
        private bool trackingTouch;
        private float standingHeight;
        private Vector3 standingCenter;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            standingHeight = controller.height;
            standingCenter = controller.center;
        }

        private void Start()
        {
            if (RunManager.Instance != null)
                RunManager.Instance.BeginRun(transform);
        }

        private void Update()
        {
            if (RunManager.Instance != null && !RunManager.Instance.IsRunning) return;

            ReadKeyboardInput();
            ReadTouchInput();
            UpdateSlide();

            float targetX = (lane - 1) * laneWidth;
            float deltaX = (targetX - transform.position.x) * laneChangeSpeed;
            Vector3 motion = new Vector3(deltaX, verticalVelocity, forwardSpeed);
            controller.Move(motion * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            else
                verticalVelocity += gravity * Time.deltaTime;
        }

        private void ReadKeyboardInput()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) ChangeLane(-1);
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) ChangeLane(1);
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) Jump();
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) Slide();
        }

        private void ReadTouchInput()
        {
            if (Input.touchCount == 0)
            {
                trackingTouch = false;
                return;
            }

            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                touchStart = touch.position;
                trackingTouch = true;
            }
            else if (trackingTouch && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                Vector2 delta = touch.position - touchStart;
                trackingTouch = false;
                if (delta.magnitude < swipeThresholdPixels) return;

                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    ChangeLane(delta.x > 0f ? 1 : -1);
                else if (delta.y > 0f)
                    Jump();
                else
                    Slide();
            }
        }

        private void ChangeLane(int direction)
        {
            lane = Mathf.Clamp(lane + direction, 0, 2);
        }

        private void Jump()
        {
            if (controller.isGrounded && slideTimer <= 0f)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        private void Slide()
        {
            if (!controller.isGrounded) return;
            slideTimer = slideDuration;
            controller.height = standingHeight * 0.55f;
            controller.center = standingCenter * 0.55f;
        }

        private void UpdateSlide()
        {
            if (slideTimer <= 0f) return;
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0f)
            {
                controller.height = standingHeight;
                controller.center = standingCenter;
            }
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.collider.GetComponentInParent<Obstacle>() != null)
                RunManager.Instance?.EndRun();
        }
    }
}
