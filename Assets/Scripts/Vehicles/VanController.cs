// Written with Claude; edited by Ramin: van driving physics
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnfitExpress.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VanController : MonoBehaviour
    {
        [SerializeField] private float acceleration = 3.5f;
        [SerializeField] private float brakeDeceleration = 18f;
        [SerializeField] private float coastDeceleration = 3f;
        [SerializeField] private float maxForwardSpeed = 20f;
        [SerializeField] private float maxReverseSpeed = 7f;
        [SerializeField] private float maxSteerRate = 95f;
        [SerializeField] private float steerSpeedReference = 6f;
        [SerializeField] private float grip = 9f;
        [SerializeField] private float handbrakeGrip = 1.2f;
        [SerializeField] private float groundCheckDistance = 0.9f;
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, 0.5f, 0f);
        [SerializeField] private Transform exitPoint;

        private Rigidbody body;
        private float throttle;
        private float steer;
        private bool handbrake;

        public bool IsDriven { get; private set; }
        public bool IsGrounded { get; private set; }
        /// <summary>Held by the police: no driving, getting in or getting out.</summary>
        public bool IsLocked { get; private set; }
        public float Throttle => throttle;
        public float Steer => steer;
        public bool Handbrake => handbrake;
        public float ForwardSpeed { get; private set; }
        public float LateralSpeed { get; private set; }
        public float MaxForwardSpeed => maxForwardSpeed;
        public Vector3 ExitPosition => exitPoint != null ? exitPoint.position : transform.position - transform.right * 2.2f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = centerOfMassOffset;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            ReadInput();
        }

        private void FixedUpdate()
        {
            IsGrounded = Physics.Raycast(body.worldCenterOfMass, Vector3.down, groundCheckDistance + centerOfMassOffset.y, groundMask, QueryTriggerInteraction.Ignore);
            Vector3 velocity = body.linearVelocity;
            ForwardSpeed = Vector3.Dot(velocity, transform.forward);
            LateralSpeed = Vector3.Dot(velocity, transform.right);

            if (!IsGrounded)
            {
                return;
            }

            ApplyDrive();
            ApplyGrip();
            ApplySteering();
        }

        public void SetDriven(bool driven)
        {
            IsDriven = driven;
            if (!driven)
            {
                throttle = 0f;
                steer = 0f;
                handbrake = false;
            }
        }

        public void SetLocked(bool locked)
        {
            IsLocked = locked;
            throttle = 0f;
            steer = 0f;
            handbrake = locked;
        }

        private void ReadInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (!IsDriven || IsLocked || keyboard == null)
            {
                return;
            }

            throttle = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            steer = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            handbrake = keyboard.spaceKey.isPressed;
        }

        private void ApplyDrive()
        {
            float dt = Time.fixedDeltaTime;
            float target = throttle > 0f ? maxForwardSpeed : -maxReverseSpeed;

            if (handbrake)
            {
                ForwardSpeed = Mathf.MoveTowards(ForwardSpeed, 0f, brakeDeceleration * 0.6f * dt);
            }
            else if (Mathf.Abs(throttle) < 0.01f)
            {
                ForwardSpeed = Mathf.MoveTowards(ForwardSpeed, 0f, coastDeceleration * dt);
            }
            else if (Mathf.Sign(throttle) != Mathf.Sign(ForwardSpeed) && Mathf.Abs(ForwardSpeed) > 0.5f)
            {
                ForwardSpeed = Mathf.MoveTowards(ForwardSpeed, 0f, brakeDeceleration * dt);
            }
            else
            {
                ForwardSpeed = Mathf.MoveTowards(ForwardSpeed, target * Mathf.Abs(throttle), acceleration * dt);
            }

            Vector3 planar = transform.forward * ForwardSpeed + transform.right * LateralSpeed;
            body.linearVelocity = new Vector3(planar.x, body.linearVelocity.y, planar.z);
        }

        private void ApplyGrip()
        {
            float currentGrip = handbrake ? handbrakeGrip : grip;
            float retained = Mathf.Lerp(LateralSpeed, 0f, 1f - Mathf.Exp(-currentGrip * Time.fixedDeltaTime));
            Vector3 correction = transform.right * (retained - LateralSpeed);
            body.linearVelocity += correction;
            LateralSpeed = retained;
        }

        private void ApplySteering()
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(ForwardSpeed) / steerSpeedReference);
            float direction = ForwardSpeed >= 0f ? 1f : -1f;
            float handbrakeBoost = handbrake ? 1.5f : 1f;
            float yawRate = steer * maxSteerRate * speedFactor * direction * handbrakeBoost;
            Vector3 angular = body.angularVelocity;
            angular.y = yawRate * Mathf.Deg2Rad;
            body.angularVelocity = angular;
        }
    }
}
