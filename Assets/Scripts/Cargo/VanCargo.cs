// Written with Claude; edited by Ramin: van cargo slots, crash and speed bump damage
using UnfitExpress.Audio;
using UnfitExpress.Vehicles;
using UnfitExpress.World;
using UnityEngine;

namespace UnfitExpress.Cargo
{
    [RequireComponent(typeof(VanController))]
    public sealed class VanCargo : MonoBehaviour
    {
        [SerializeField] private Transform[] slotAnchors;
        [SerializeField] private float reachRadius = 4.8f;
        [SerializeField] private float crashSpeedThreshold = 3.5f;
        [SerializeField] private float crashDamagePerSpeed = 2.5f;
        [SerializeField] private float bumpDamage = 4f;
        [SerializeField] private float bumpDamagePerSpeed = 1.5f;
        [SerializeField] private float eventCooldown = 0.5f;

        private VanController van;
        private CargoItem[] occupants;
        private float nextBumpTime;
        private float nextCrashTime;
        private float nextScrapeTime;

        public int Capacity => slotAnchors.Length;
        public int LoadedCount { get; private set; }
        public bool HasFreeSlot => LoadedCount < Capacity;

        private void Awake()
        {
            van = GetComponent<VanController>();
            occupants = new CargoItem[slotAnchors.Length];
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Speed bumps have their own rule, see CrossBump.
            if (LoadedCount == 0 || Time.time < nextCrashTime || collision.collider.GetComponent<SpeedBump>() != null)
            {
                return;
            }

            // Only hits from the side count. Road, ground and the top of a curb push upwards.
            float impactSpeed = 0f;
            for (int i = 0; i < collision.contactCount; i++)
            {
                Vector3 normal = collision.GetContact(i).normal;
                if (normal.y <= 0.3f)
                {
                    impactSpeed = Mathf.Max(impactSpeed, Mathf.Abs(Vector3.Dot(collision.relativeVelocity, normal)));
                }
            }

            if (impactSpeed <= crashSpeedThreshold)
            {
                return;
            }

            nextCrashTime = Time.time + eventCooldown;
            DamageAll((impactSpeed - crashSpeedThreshold) * crashDamagePerSpeed);
        }

        /// <summary>Called by a speed bump. Only crossing it too fast hurts the cargo.</summary>
        public void CrossBump(float speed, float safeSpeed)
        {
            if (!van.IsDriven || LoadedCount == 0 || speed <= safeSpeed || Time.time < nextBumpTime)
            {
                return;
            }

            // Both axles and a bounce can touch the same bump.
            nextBumpTime = Time.time + 1f;
            DamageAll(bumpDamage + (speed - safeSpeed) * bumpDamagePerSpeed);
        }

        public bool IsWithinReach(Vector3 point)
        {
            return (point - transform.position).sqrMagnitude <= reachRadius * reachRadius;
        }

        public bool TryLoad(CargoItem item)
        {
            for (int i = 0; i < occupants.Length; i++)
            {
                if (occupants[i] != null)
                {
                    continue;
                }

                occupants[i] = item;
                LoadedCount++;
                item.Attach(slotAnchors[i], CargoState.InVan);
                return true;
            }

            return false;
        }

        public void Unload(CargoItem item)
        {
            for (int i = 0; i < occupants.Length; i++)
            {
                if (occupants[i] == item)
                {
                    occupants[i] = null;
                    LoadedCount--;
                    return;
                }
            }
        }

        public CargoItem LowestHealthLoaded()
        {
            CargoItem lowest = null;
            foreach (CargoItem item in occupants)
            {
                if (item != null && (lowest == null || item.HealthFraction < lowest.HealthFraction))
                {
                    lowest = item;
                }
            }

            return lowest;
        }

        private void DamageAll(float amount)
        {
            foreach (CargoItem item in occupants)
            {
                if (item != null)
                {
                    item.ApplyDamage(amount);
                }
            }

            if (Time.time >= nextScrapeTime && AudioManager.Instance != null)
            {
                nextScrapeTime = Time.time + 0.4f;
                AudioManager.Instance.PlayAt(SoundId.CardboardScrape, transform.position);
            }
        }
    }
}
