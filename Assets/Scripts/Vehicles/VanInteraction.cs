using UnfitExpress.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnfitExpress.Vehicles
{
    public sealed class VanInteraction : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private VanController van;
        [SerializeField] private VanAudio vanAudio;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private float enterRange = 3.5f;

        private bool InVan => van.IsDriven;

        private void Start()
        {
            followCamera.SetTarget(player.transform);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.eKey.wasPressedThisFrame)
            {
                return;
            }

            if (InVan)
            {
                Exit();
            }
            else if (Vector3.Distance(player.transform.position, van.transform.position) <= enterRange)
            {
                Enter();
            }
        }

        private void Enter()
        {
            player.InputEnabled = false;
            player.gameObject.SetActive(false);
            van.SetDriven(true);
            followCamera.SetTarget(van.transform);
            vanAudio.PlayDoor();
        }

        private void Exit()
        {
            van.SetDriven(false);
            Vector3 exit = van.ExitPosition;
            player.transform.SetPositionAndRotation(exit, Quaternion.Euler(0f, van.transform.eulerAngles.y, 0f));
            player.gameObject.SetActive(true);
            player.InputEnabled = true;
            followCamera.SetTarget(player.transform);
            vanAudio.PlayDoor();
        }
    }
}
