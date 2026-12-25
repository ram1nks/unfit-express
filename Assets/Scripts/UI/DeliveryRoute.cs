// Written with Claude; edited by Ahmet: next stop and route
using System.Collections.Generic;
using UnfitExpress.Cargo;
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.UI
{
    /// <summary>Works out which stop comes next, for the HUD, the maps and the manifest.</summary>
    public sealed class DeliveryRoute : MonoBehaviour
    {
        private const float SwitchMargin = 15f;

        [SerializeField] private VanController van;
        [SerializeField] private PlayerCarry carry;

        private CargoItem next;
        private int refreshedFrame = -1;

        public bool IsDriving => van.IsDriven;

        /// <summary>The van while driving, otherwise the courier.</summary>
        public Transform Mover => van.IsDriven ? van.transform : carry.transform;

        /// <summary>
        /// The parcel in hand, else the nearest address among parcels in the van, else the nearest undelivered address.
        /// Null when everything is delivered.
        /// </summary>
        public CargoItem Next
        {
            get
            {
                if (refreshedFrame != Time.frameCount)
                {
                    refreshedFrame = Time.frameCount;
                    next = FindNext();
                }

                return next;
            }
        }

        public float DistanceTo(CargoItem item)
        {
            Vector3 offset = item.Destination.DropPoint - Mover.position;
            offset.y = 0f;
            return offset.magnitude;
        }

        public static int Count(CargoState state)
        {
            int count = 0;
            foreach (CargoItem item in CargoItem.All)
            {
                if (item.State == state)
                {
                    count++;
                }
            }

            return count;
        }

        private CargoItem FindNext()
        {
            if (carry.Held != null)
            {
                return carry.Held;
            }

            bool vanOnly = Count(CargoState.InVan) > 0;
            CargoItem best = null;
            float bestDistance = float.MaxValue;
            foreach (CargoItem item in CargoItem.All)
            {
                if (item.State == CargoState.Delivered || (vanOnly && item.State != CargoState.InVan))
                {
                    continue;
                }

                // The current stop keeps a head start, so two similar distances do not flicker.
                float distance = DistanceTo(item) - (item == next ? SwitchMargin : 0f);
                if (distance < bestDistance)
                {
                    best = item;
                    bestDistance = distance;
                }
            }

            return best;
        }
    }
}
