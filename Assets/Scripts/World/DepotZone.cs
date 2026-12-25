// Written with Claude; edited by Ramin: depot ambience area
using UnfitExpress.Audio;
using UnityEngine;

namespace UnfitExpress.World
{
    [RequireComponent(typeof(ZoneTrigger))]
    public sealed class DepotZone : MonoBehaviour
    {
        private ZoneTrigger trigger;

        private void Awake()
        {
            trigger = GetComponent<ZoneTrigger>();
        }

        private void OnEnable()
        {
            trigger.OccupantEntered += HandleEntered;
            trigger.OccupantExited += HandleExited;
        }

        private void OnDisable()
        {
            trigger.OccupantEntered -= HandleEntered;
            trigger.OccupantExited -= HandleExited;
        }

        private void HandleEntered(GameObject occupant)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetAmbience(SoundId.WarehouseAmbience);
            }
        }

        private void HandleExited(GameObject occupant)
        {
            if (AudioManager.Instance != null && !trigger.IsOccupied)
            {
                AudioManager.Instance.SetAmbience(SoundId.CityAmbience);
            }
        }
    }
}
