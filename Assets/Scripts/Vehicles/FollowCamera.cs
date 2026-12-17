using UnityEngine;

namespace UnfitExpress.Vehicles
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Vector3 playerOffset = new Vector3(0f, 8f, -8f);
        [SerializeField] private float vehicleDistance = 10f;
        [SerializeField] private float vehicleHeight = 5.5f;
        [SerializeField] private float followSharpness = 5f;
        [SerializeField] private float yawSharpness = 2.5f;

        private Transform target;
        private bool followsVehicle;
        private float yaw;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            followsVehicle = newTarget.GetComponent<Rigidbody>() != null;
            if (followsVehicle)
            {
                yaw = newTarget.eulerAngles.y;
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = followsVehicle ? VehiclePosition() : target.position + playerOffset;
            float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, blend);
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position, Vector3.up);
        }

        private Vector3 VehiclePosition()
        {
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, 1f - Mathf.Exp(-yawSharpness * Time.deltaTime));
            Vector3 back = Quaternion.Euler(0f, yaw, 0f) * Vector3.back * vehicleDistance;
            return target.position + back + Vector3.up * vehicleHeight;
        }
    }
}
