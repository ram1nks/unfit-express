// Written with Claude; edited by Ahmet: keyboard and gamepad focus in menus
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>Gives a screen its first focus when the player starts using keys or a gamepad.</summary>
    public sealed class MenuFocus : MonoBehaviour
    {
        [SerializeField] private Selectable first;

        private void OnEnable()
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        private void Update()
        {
            EventSystem events = EventSystem.current;
            if (events == null || !NavigationPressed())
            {
                return;
            }

            GameObject selected = events.currentSelectedGameObject;
            if (selected == null || !selected.activeInHierarchy)
            {
                events.SetSelectedGameObject(first.gameObject);
            }
        }

        private static bool NavigationPressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.upArrowKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame
                || keyboard.leftArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame
                || keyboard.wKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame))
            {
                return true;
            }

            Gamepad gamepad = Gamepad.current;
            return gamepad != null && (gamepad.dpad.up.wasPressedThisFrame || gamepad.dpad.down.wasPressedThisFrame
                || gamepad.leftStick.up.wasPressedThisFrame || gamepad.leftStick.down.wasPressedThisFrame);
        }
    }
}
