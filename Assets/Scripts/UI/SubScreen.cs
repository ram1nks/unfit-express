// Written with Claude; edited by Ahmet: screen that returns to its opener
using System;
using UnfitExpress.Audio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>A screen that returns to whichever screen opened it: How to deliver, Settings, Credits.</summary>
    public sealed class SubScreen : MonoBehaviour
    {
        [SerializeField] private Button backButton;

        private Action closed;

        /// <summary>The frame of the last close, so one Esc press does not also close the screen below.</summary>
        public static int LastClosedFrame { get; private set; } = -1;

        private void Awake()
        {
            backButton.onClick.AddListener(Close);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame) || (gamepad != null && gamepad.buttonEast.wasPressedThisFrame))
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play2D(SoundId.UIClick);
                }

                Close();
            }
        }

        public void Open(Action onClosed)
        {
            closed = onClosed;
            gameObject.SetActive(true);
        }

        private void Close()
        {
            LastClosedFrame = Time.frameCount;
            gameObject.SetActive(false);
            closed?.Invoke();
        }
    }
}
