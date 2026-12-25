// Written with Claude; edited by Ramin: third person camera
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnfitExpress.Vehicles
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private float orbitDistance = 6.5f;
        [SerializeField] private float pivotHeight = 1.6f;
        [SerializeField] private float mouseSensitivity = 0.12f;
        [SerializeField] private float minPitch = -8f;
        [SerializeField] private float maxPitch = 60f;
        [SerializeField] private float orbitSharpness = 18f;
        [SerializeField] private float collisionRadius = 0.25f;
        [SerializeField] private float vehicleDistance = 10f;
        [SerializeField] private float vehicleHeight = 5.5f;
        [SerializeField] private float followSharpness = 5f;
        [SerializeField] private float yawSharpness = 2.5f;

        [Header("Close-up of a resident")]
        [SerializeField] private Vector3 closeUpOffset = new Vector3(0.75f, 1.45f, 2.3f);
        [SerializeField] private float closeUpLookHeight = 1.25f;

        private Transform target;
        private Transform closeUp;
        private bool followsVehicle;
        private float yaw;
        private float pitch = 20f;
        private float smoothYaw;
        private float smoothPitch = 20f;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            followsVehicle = newTarget.GetComponent<Rigidbody>() != null;
            yaw = newTarget.eulerAngles.y;
            smoothYaw = yaw;
        }

        /// <summary>Frames a person from the front, on the left of the screen. Null returns to the target.</summary>
        public void SetCloseUp(Transform person)
        {
            closeUp = person;
        }

        private void LateUpdate()
        {
            if (closeUp != null)
            {
                ShowCloseUp();
                return;
            }

            if (target == null)
            {
                return;
            }

            if (followsVehicle)
            {
                FollowVehicle();
            }
            else
            {
                OrbitPlayer();
            }
        }

        private void ShowCloseUp()
        {
            Vector3 side = closeUp.right * -closeUpOffset.x;
            Vector3 eye = closeUp.position + side + closeUp.up * closeUpOffset.y + closeUp.forward * closeUpOffset.z;
            Vector3 look = closeUp.position + side + closeUp.up * closeUpLookHeight;
            transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye, Vector3.up));
        }

        private void OrbitPlayer()
        {
            Mouse mouse = Mouse.current;
            if (CursorLock.IsLocked && mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue() * (mouseSensitivity * GameSettings.MouseScale);
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);
            }

            float blend = 1f - Mathf.Exp(-orbitSharpness * Time.unscaledDeltaTime);
            smoothYaw = Mathf.LerpAngle(smoothYaw, yaw, blend);
            smoothPitch = Mathf.Lerp(smoothPitch, pitch, blend);

            Quaternion rotation = Quaternion.Euler(smoothPitch, smoothYaw, 0f);
            Vector3 pivot = target.position + Vector3.up * pivotHeight;
            Vector3 back = rotation * Vector3.back;
            float distance = orbitDistance;
            if (Physics.SphereCast(pivot, collisionRadius, back, out RaycastHit hit, orbitDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                distance = Mathf.Max(1f, hit.distance - 0.1f);
            }

            transform.SetPositionAndRotation(pivot + back * distance, rotation);
        }

        private void FollowVehicle()
        {
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, 1f - Mathf.Exp(-yawSharpness * Time.deltaTime));
            Vector3 back = Quaternion.Euler(0f, yaw, 0f) * Vector3.back * vehicleDistance;
            Vector3 desired = target.position + back + Vector3.up * vehicleHeight;
            float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, blend);
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position, Vector3.up);
        }
    }
}
