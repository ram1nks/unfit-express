// Written with Claude; edited by Ramin: delivery point logic
using System;
using UnityEngine;

namespace UnfitExpress.World
{
    [RequireComponent(typeof(ZoneTrigger))]
    public sealed class DeliveryZone : MonoBehaviour
    {
        [SerializeField] private string doorstepName = "Doorstep";
        [SerializeField] private ZoneBeacon beacon;
        [SerializeField] private Transform dropPoint;

        private ZoneTrigger trigger;
        private Collider zoneCollider;

        public string DoorstepName => doorstepName;
        public bool IsOccupied => trigger != null && trigger.IsOccupied;
        public bool Completed { get; private set; }
        public Vector3 DropPoint => dropPoint != null ? dropPoint.position : new Vector3(transform.position.x, 0f, transform.position.z);

        public event Action<DeliveryZone, GameObject> PlayerArrived;
        public event Action<DeliveryZone> DeliveryCompleted;

        private void Awake()
        {
            trigger = GetComponent<ZoneTrigger>();
            zoneCollider = GetComponent<Collider>();
        }

        private void OnEnable()
        {
            trigger.OccupantEntered += HandleEntered;
        }

        private void OnDisable()
        {
            trigger.OccupantEntered -= HandleEntered;
        }

        public bool ContainsPoint(Vector3 point)
        {
            Bounds bounds = zoneCollider.bounds;
            return point.x >= bounds.min.x && point.x <= bounds.max.x && point.z >= bounds.min.z && point.z <= bounds.max.z;
        }

        public void MarkCompleted()
        {
            if (Completed)
            {
                return;
            }

            Completed = true;
            if (beacon != null)
            {
                beacon.SetCompleted(true);
            }

            DeliveryCompleted?.Invoke(this);
        }

        private void HandleEntered(GameObject occupant)
        {
            PlayerArrived?.Invoke(this, occupant);
        }
    }
}
