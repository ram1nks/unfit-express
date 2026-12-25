// Written with Claude; edited by Ramin: detects running a red light
using UnfitExpress.Gameplay;
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.Traffic
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class StopLineSensor : MonoBehaviour
    {
        public enum Rule
        {
            MainRed,
            CrossRed
        }

        [SerializeField] private TrafficLight trafficLight;
        [SerializeField] private Rule rule;
        [SerializeField] private Vector3 approachDirection = Vector3.right;
        [SerializeField] private float minApproachSpeed = 2.5f;
        [SerializeField] private float cooldownSeconds = 6f;

        private float nextAllowedTime;

        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            Rigidbody body = other.attachedRigidbody;
            if (body == null || Time.time < nextAllowedTime)
            {
                return;
            }

            VanController van = body.GetComponent<VanController>();
            if (van == null || !van.IsDriven || Vector3.Dot(body.linearVelocity, approachDirection.normalized) < minApproachSpeed)
            {
                return;
            }

            bool red = rule == Rule.MainRed ? trafficLight.MainIsRed : trafficLight.CrossIsRed;
            if (!red || GameSession.Instance == null)
            {
                return;
            }

            nextAllowedTime = Time.time + cooldownSeconds;
            GameSession.Instance.ReportInfraction(Infraction.RedLight);
        }
    }
}
