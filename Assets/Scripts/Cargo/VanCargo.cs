using UnfitExpress.Audio;
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.Cargo
{
    [RequireComponent(typeof(VanController))]
    public sealed class VanCargo : MonoBehaviour
    {
        [SerializeField] private Transform[] slotAnchors;
        [SerializeField] private float reachRadius = 4.8f;
        [SerializeField] private float hardBrakeDeceleration = 13f;
        [SerializeField] private float hardBrakeMinSpeed = 5f;
        [SerializeField] private float hardBrakeDamage = 4f;
        [SerializeField] private float sharpTurnLateralSpeed = 2.2f;
        [SerializeField] private float sharpTurnMinSpeed = 6f;
        [SerializeField] private float sharpTurnDamage = 1.5f;
        [SerializeField] private float bumpVerticalKick = 0.45f;
        [SerializeField] private float bumpDamage = 3f;
        [SerializeField] private float crashSpeedThreshold = 2.5f;
        [SerializeField] private float crashDamagePerSpeed = 1.4f;
        [SerializeField] private float eventCooldown = 0.5f;

        private VanController van;
        private Rigidbody body;
        private CargoItem[] occupants;
        private float previousForward;
        private float previousVertical;
        private float nextBrakeTime;
        private float nextTurnTime;
        private float nextBumpTime;
        private float nextCrashTime;
        private float nextScrapeTime;

        public int Capacity => slotAnchors.Length;
        public int LoadedCount { get; private set; }
        public bool HasFreeSlot => LoadedCount < Capacity;

        private void Awake()
        {
            van = GetComponent<VanController>();
            body = GetComponent<Rigidbody>();
            occupants = new CargoItem[slotAnchors.Length];
        }

        private void FixedUpdate()
        {
            Vector3 velocity = body.linearVelocity;
            float forward = Vector3.Dot(velocity, transform.forward);
            float lateral = Vector3.Dot(velocity, transform.right);

            if (van.IsDriven && LoadedCount > 0)
            {
                EvaluateDrivingDamage(forward, lateral, velocity.y);
            }

            previousForward = forward;
            previousVertical = velocity.y;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (LoadedCount == 0 || Time.time < nextCrashTime)
            {
                return;
            }

            ContactPoint contact = collision.GetContact(0);
            float impactSpeed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, contact.normal));
            if (contact.normal.y > 0.3f || impactSpeed < crashSpeedThreshold)
            {
                return;
            }

            nextCrashTime = Time.time + eventCooldown;
            DamageAll(impactSpeed * crashDamagePerSpeed);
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

        private void EvaluateDrivingDamage(float forward, float lateral, float vertical)
        {
            float speed = Mathf.Abs(forward);
            float deceleration = (previousForward - forward) / Time.fixedDeltaTime;

            if (previousForward > hardBrakeMinSpeed && deceleration > hardBrakeDeceleration && Time.time >= nextBrakeTime)
            {
                nextBrakeTime = Time.time + eventCooldown;
                DamageAll(hardBrakeDamage);
            }

            if (speed > sharpTurnMinSpeed && Mathf.Abs(lateral) > sharpTurnLateralSpeed && Time.time >= nextTurnTime)
            {
                nextTurnTime = Time.time + eventCooldown;
                DamageAll(sharpTurnDamage);
            }

            if (speed > 3f && vertical - previousVertical > bumpVerticalKick && Time.time >= nextBumpTime)
            {
                nextBumpTime = Time.time + eventCooldown;
                DamageAll(bumpDamage * Mathf.Clamp(speed / 6f, 0.5f, 2.5f));
            }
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
