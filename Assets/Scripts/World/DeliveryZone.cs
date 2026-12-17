using System;
using UnityEngine;

namespace UnfitExpress.World
{
    [RequireComponent(typeof(ZoneTrigger))]
    public sealed class DeliveryZone : MonoBehaviour
    {
        [SerializeField] private string doorstepName = "Doorstep";

        private ZoneTrigger trigger;

        public string DoorstepName => doorstepName;
        public bool IsOccupied => trigger != null && trigger.IsOccupied;

        public event Action<DeliveryZone, GameObject> PlayerArrived;

        private void Awake()
        {
            trigger = GetComponent<ZoneTrigger>();
        }

        private void OnEnable()
        {
            trigger.OccupantEntered += HandleEntered;
        }

        private void OnDisable()
        {
            trigger.OccupantEntered -= HandleEntered;
        }

        private void HandleEntered(GameObject occupant)
        {
            PlayerArrived?.Invoke(this, occupant);
        }
    }
}
