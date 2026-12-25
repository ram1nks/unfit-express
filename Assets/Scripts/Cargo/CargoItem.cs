// Written with Claude; edited by Ramin: parcel types, weight, damage and states
using System;
using System.Collections.Generic;
using UnfitExpress.World;
using UnityEngine;

namespace UnfitExpress.Cargo
{
    public sealed class CargoItem : MonoBehaviour
    {
        private const float MaxHealth = 100f;

        private static readonly List<CargoItem> Registry = new List<CargoItem>();

        [SerializeField] private string displayName = "Parcel";
        [SerializeField] private float weightKg = 5f;
        [SerializeField] private float damageMultiplier = 1f;
        [SerializeField] private int payout = 100;
        [SerializeField] private DeliveryZone destination;

        private float health = MaxHealth;
        private Renderer[] renderers;

        public static IReadOnlyList<CargoItem> All => Registry;
        public static event Action<CargoItem> Changed;

        public string DisplayName => displayName;
        public float WeightKg => weightKg;
        public float DamageMultiplier => damageMultiplier;
        public int Payout => payout;
        public DeliveryZone Destination => destination;
        public float HealthFraction => health / MaxHealth;
        public CargoState State { get; private set; } = CargoState.Loose;

        private void OnEnable()
        {
            Registry.Add(this);
            Registry.Sort((a, b) => a.weightKg.CompareTo(b.weightKg));
        }

        private void OnDisable()
        {
            Registry.Remove(this);
        }

        public void ApplyDamage(float baseAmount)
        {
            if (State == CargoState.Delivered)
            {
                return;
            }

            health = Mathf.Max(0f, health - baseAmount * damageMultiplier);
            Changed?.Invoke(this);
        }

        public void Attach(Transform anchor, CargoState state)
        {
            transform.SetParent(anchor, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            SetState(state);
        }

        public void PlaceInWorld(Vector3 position, Quaternion rotation, CargoState state)
        {
            transform.SetParent(null);
            transform.SetPositionAndRotation(position, rotation);
            SetState(state);
        }

        private void SetState(CargoState state)
        {
            State = state;
            SetVisible(state != CargoState.InVan);
            Changed?.Invoke(this);
        }

        private void SetVisible(bool visible)
        {
            if (renderers == null)
            {
                renderers = GetComponentsInChildren<Renderer>(true);
            }

            foreach (Renderer meshRenderer in renderers)
            {
                meshRenderer.enabled = visible;
            }
        }
    }
}
