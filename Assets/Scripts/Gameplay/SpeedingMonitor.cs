// Written with Claude; edited by Ramin: speeding fine
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.Gameplay
{
    [RequireComponent(typeof(VanController))]
    public sealed class SpeedingMonitor : MonoBehaviour
    {
        public const float SpeedLimit = 11.5f;

        [SerializeField] private float graceSeconds = 1.5f;
        [SerializeField] private float cooldownSeconds = 8f;

        private VanController van;
        private float overSpeedTime;
        private float nextAllowedTime;

        private void Awake()
        {
            van = GetComponent<VanController>();
        }

        private void Update()
        {
            bool speeding = van.IsDriven && Mathf.Abs(van.ForwardSpeed) > SpeedLimit;
            overSpeedTime = speeding ? overSpeedTime + Time.deltaTime : 0f;

            if (overSpeedTime < graceSeconds || Time.time < nextAllowedTime || GameSession.Instance == null)
            {
                return;
            }

            nextAllowedTime = Time.time + cooldownSeconds;
            overSpeedTime = 0f;
            GameSession.Instance.ReportInfraction(Infraction.Speeding);
        }
    }
}
