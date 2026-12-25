// Written with Claude; edited by Ramin: shared trigger area logic
using System;
using UnityEngine;

namespace UnfitExpress.World
{
    [RequireComponent(typeof(Collider))]
    public class ZoneTrigger : MonoBehaviour
    {
        private int occupantCount;

        public event Action<GameObject> OccupantEntered;
        public event Action<GameObject> OccupantExited;

        public bool IsOccupied => occupantCount > 0;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            occupantCount++;
            OccupantEntered?.Invoke(RootOf(other));
        }

        private void OnTriggerExit(Collider other)
        {
            occupantCount = Mathf.Max(0, occupantCount - 1);
            OccupantExited?.Invoke(RootOf(other));
        }

        private static GameObject RootOf(Collider other)
        {
            return other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
        }
    }
}
