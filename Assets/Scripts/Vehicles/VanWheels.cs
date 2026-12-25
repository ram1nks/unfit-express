// Written with Claude; edited by Ramin: wheel turning and steering visuals
using UnityEngine;

namespace UnfitExpress.Vehicles
{
    [RequireComponent(typeof(VanController))]
    public sealed class VanWheels : MonoBehaviour
    {
        private const float WheelRadius = 0.36f;

        [SerializeField] private Transform[] frontWheels;
        [SerializeField] private Transform[] rearWheels;
        [SerializeField] private float maxSteerAngle = 28f;
        [SerializeField] private float steerSmoothing = 10f;

        private VanController van;
        private Quaternion[] frontRest;
        private Quaternion[] rearRest;
        private float spinAngle;
        private float steerAngle;

        private void Awake()
        {
            van = GetComponent<VanController>();
            frontRest = CaptureRest(frontWheels);
            rearRest = CaptureRest(rearWheels);
        }

        private void Update()
        {
            spinAngle += van.ForwardSpeed / WheelRadius * Mathf.Rad2Deg * Time.deltaTime;
            float targetSteer = van.Steer * maxSteerAngle;
            steerAngle = Mathf.Lerp(steerAngle, targetSteer, 1f - Mathf.Exp(-steerSmoothing * Time.deltaTime));

            Apply(frontWheels, frontRest, steerAngle);
            Apply(rearWheels, rearRest, 0f);
        }

        private void Apply(Transform[] wheels, Quaternion[] rest, float steering)
        {
            Quaternion steerRotation = Quaternion.AngleAxis(steering, Vector3.up);
            Quaternion spinRotation = Quaternion.AngleAxis(spinAngle, Vector3.right);
            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i] != null)
                {
                    wheels[i].localRotation = steerRotation * rest[i] * spinRotation;
                }
            }
        }

        private static Quaternion[] CaptureRest(Transform[] wheels)
        {
            var rest = new Quaternion[wheels.Length];
            for (int i = 0; i < wheels.Length; i++)
            {
                rest[i] = wheels[i] != null ? wheels[i].localRotation : Quaternion.identity;
            }

            return rest;
        }
    }
}
