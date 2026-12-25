// Written with Claude; edited by Ramin: walking, sprinting, camera look and footsteps
using UnfitExpress.Audio;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnfitExpress.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        private static readonly int WalkingHash = Animator.StringToHash("Walking");
        private static readonly int RunningHash = Animator.StringToHash("Running");

        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float sprintSpeed = 6.2f;
        [SerializeField] private float turnSharpness = 14f;
        [SerializeField] private float gravity = -25f;
        [SerializeField] private float walkStepInterval = 0.5f;
        [SerializeField] private float sprintStepInterval = 0.3f;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform cameraTransform;

        private CharacterController characterController;
        private float verticalVelocity;
        private float stepTimer;

        public bool InputEnabled { get; set; } = true;
        public float SpeedMultiplier { get; set; } = 1f;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            if (animator != null)
            {
                animator.applyRootMotion = false;
            }

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            Vector2 input = InputEnabled ? ReadMoveInput() : Vector2.zero;
            bool sprinting = InputEnabled && IsSprintHeld() && input.sqrMagnitude > 0.01f;
            Vector3 direction = ToWorldDirection(input);
            float speed = (sprinting ? sprintSpeed : walkSpeed) * SpeedMultiplier;

            Move(direction, speed);
            Rotate(direction);
            UpdateAnimator(direction.sqrMagnitude > 0.01f, sprinting);
            UpdateFootsteps(direction.sqrMagnitude > 0.01f, sprinting);
        }

        private void Move(Vector3 direction, float speed)
        {
            verticalVelocity = characterController.isGrounded ? -2f : verticalVelocity + gravity * Time.deltaTime;
            Vector3 velocity = direction * speed + Vector3.up * verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
        }

        private void Rotate(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.01f)
            {
                return;
            }

            Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, 1f - Mathf.Exp(-turnSharpness * Time.deltaTime));
        }

        private void UpdateAnimator(bool moving, bool sprinting)
        {
            if (animator == null)
            {
                return;
            }

            animator.SetBool(WalkingHash, moving && !sprinting);
            animator.SetBool(RunningHash, moving && sprinting);
        }

        private void UpdateFootsteps(bool moving, bool sprinting)
        {
            if (!moving || !characterController.isGrounded)
            {
                stepTimer = 0f;
                return;
            }

            stepTimer -= Time.deltaTime;
            if (stepTimer > 0f)
            {
                return;
            }

            stepTimer = sprinting ? sprintStepInterval : walkStepInterval;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAt(SoundId.Footstep, transform.position);
            }
        }

        private Vector3 ToWorldDirection(Vector2 input)
        {
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
            forward.y = 0f;
            right.y = 0f;
            Vector3 direction = forward.normalized * input.y + right.normalized * input.x;
            return Vector3.ClampMagnitude(direction, 1f);
        }

        private static Vector2 ReadMoveInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            return new Vector2(x, y);
        }

        private static bool IsSprintHeld()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.leftShiftKey.isPressed;
        }
    }
}
