// Written with Claude; edited by Ramin: mouse cursor lock
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnfitExpress.Gameplay
{
    public static class CursorLock
    {
        private static int unlockRequests;

        public static bool IsLocked => unlockRequests == 0;

        public static void Reset()
        {
            unlockRequests = 0;
            Apply();
        }

        public static void Acquire()
        {
            unlockRequests++;
            Apply();
        }

        public static void Release()
        {
            unlockRequests = Mathf.Max(0, unlockRequests - 1);
            Apply();
        }

        public static void EnsureLocked()
        {
            Mouse mouse = Mouse.current;
            if (IsLocked && Cursor.lockState != CursorLockMode.Locked && mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                Apply();
            }
        }

        private static void Apply()
        {
            Cursor.lockState = IsLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !IsLocked;
        }
    }
}
