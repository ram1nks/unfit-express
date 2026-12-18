using UnfitExpress.Audio;
using UnfitExpress.Gameplay;
using UnfitExpress.Player;
using UnfitExpress.World;
using UnityEngine;

namespace UnfitExpress.Cargo
{
    public sealed class PlayerCarry : MonoBehaviour
    {
        public enum ActionKind
        {
            None,
            PickUp,
            Deliver,
            WrongAddress,
            Load,
            Drop
        }

        [SerializeField] private Transform carryAnchor;
        [SerializeField] private PlayerController controller;
        [SerializeField] private VanCargo van;
        [SerializeField] private DeliveryZone[] zones;
        [SerializeField] private float pickupRange = 2.8f;
        [SerializeField] private float weightSlowdownPerKg = 0.005f;

        public CargoItem Held { get; private set; }

        public ActionKind Resolve(out CargoItem target, out DeliveryZone zone)
        {
            target = null;
            zone = null;
            Vector3 position = transform.position;

            if (Held != null)
            {
                zone = ZoneContaining(position);
                if (zone != null && !zone.Completed)
                {
                    return zone == Held.Destination ? ActionKind.Deliver : ActionKind.WrongAddress;
                }

                zone = null;
                return van.IsWithinReach(position) && van.HasFreeSlot ? ActionKind.Load : ActionKind.Drop;
            }

            target = NearestPickup(position);
            return target != null ? ActionKind.PickUp : ActionKind.None;
        }

        public string GetPrompt()
        {
            ActionKind action = Resolve(out CargoItem target, out DeliveryZone zone);
            switch (action)
            {
                case ActionKind.PickUp:
                    string verb = target.State == CargoState.InVan ? "Take" : "Pick up";
                    return $"[E] {verb} {target.DisplayName} ({target.WeightKg:0} kg)";
                case ActionKind.Deliver:
                    return $"[E] Deliver to {zone.DoorstepName}";
                case ActionKind.WrongAddress:
                    return $"Wrong address - this goes to {Held.Destination.DoorstepName}";
                case ActionKind.Load:
                    return "[E] Load into van";
                case ActionKind.Drop:
                    return "[E] Put down";
                default:
                    return string.Empty;
            }
        }

        public bool TryInteract()
        {
            ActionKind action = Resolve(out CargoItem target, out DeliveryZone zone);
            switch (action)
            {
                case ActionKind.PickUp:
                    PickUp(target);
                    return true;
                case ActionKind.Deliver:
                    Deliver(zone);
                    return true;
                case ActionKind.Load:
                    Load();
                    return true;
                case ActionKind.Drop:
                    Drop();
                    return true;
                case ActionKind.WrongAddress:
                    PlaySound(SoundId.FineOrDamageAlert);
                    return true;
                default:
                    return false;
            }
        }

        private void PickUp(CargoItem item)
        {
            if (item.State == CargoState.InVan)
            {
                van.Unload(item);
            }

            Held = item;
            item.Attach(carryAnchor, CargoState.Carried);
            controller.SpeedMultiplier = Mathf.Clamp(1f - item.WeightKg * weightSlowdownPerKg, 0.5f, 1f);
            PlaySound(SoundId.BoxPickup);
        }

        private void Deliver(DeliveryZone zone)
        {
            CargoItem item = Held;
            ReleaseHeld();
            item.PlaceInWorld(zone.DropPoint, zone.transform.rotation, CargoState.Delivered);
            zone.MarkCompleted();
            PlaySound(SoundId.BoxDrop);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play2D(SoundId.DeliverySuccessChime);
            }

            if (GameSession.Instance != null)
            {
                GameSession.Instance.RegisterDelivery(item);
            }
        }

        private void Load()
        {
            CargoItem item = Held;
            ReleaseHeld();
            van.TryLoad(item);
            PlaySound(SoundId.BoxDrop);
        }

        private void Drop()
        {
            CargoItem item = Held;
            ReleaseHeld();
            Vector3 position = transform.position + transform.forward * 1.1f;
            position.y = 0f;
            item.PlaceInWorld(position, transform.rotation, CargoState.Loose);
            PlaySound(SoundId.BoxDrop);
        }

        private void ReleaseHeld()
        {
            Held = null;
            controller.SpeedMultiplier = 1f;
        }

        private DeliveryZone ZoneContaining(Vector3 point)
        {
            foreach (DeliveryZone zone in zones)
            {
                if (zone.ContainsPoint(point))
                {
                    return zone;
                }
            }

            return null;
        }

        private CargoItem NearestPickup(Vector3 position)
        {
            CargoItem best = null;
            float bestDistance = float.MaxValue;
            bool nearVan = van.IsWithinReach(position);

            foreach (CargoItem item in CargoItem.All)
            {
                if (item.State == CargoState.Delivered || item.State == CargoState.Carried)
                {
                    continue;
                }

                if (item.State == CargoState.InVan && !nearVan)
                {
                    continue;
                }

                float distance = Vector3.Distance(position, item.transform.position);
                bool reachable = item.State == CargoState.InVan || distance <= pickupRange;
                if (reachable && distance < bestDistance)
                {
                    best = item;
                    bestDistance = distance;
                }
            }

            return best;
        }

        private void PlaySound(SoundId id)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAt(id, transform.position);
            }
        }
    }
}
