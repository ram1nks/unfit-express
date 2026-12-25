// Written with Claude; edited by Ahmet: event sticker under the timer
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>One event at a time under the timer. A new event replaces the old one.</summary>
    public sealed class EventSticker : MonoBehaviour
    {
        [SerializeField] private RectTransform sticker;
        [SerializeField] private Text labelText;
        [SerializeField] private Text amountText;
        [SerializeField] private float showSeconds = 2.5f;
        [SerializeField] private float dropSeconds = 0.15f;
        [SerializeField] private float dropHeight = 45f;
        [SerializeField] private float extraTilt = 6f;

        private Vector2 restPosition;
        private float restAngle;
        private float shownAt;

        public bool IsShowing => sticker.gameObject.activeSelf;

        private void Awake()
        {
            restPosition = sticker.anchoredPosition;
            restAngle = sticker.localEulerAngles.z;
            sticker.gameObject.SetActive(false);
        }

        /// <param name="animate">False updates the text of the sticker that is already up.</param>
        public void Show(string label, string amount, bool animate = true)
        {
            labelText.text = label;
            amountText.text = amount;
            shownAt = animate ? Time.time : Mathf.Max(shownAt, Time.time - dropSeconds);
            sticker.gameObject.SetActive(true);
            Place();
        }

        private void Update()
        {
            if (!IsShowing)
            {
                return;
            }

            if (Time.time - shownAt > showSeconds)
            {
                sticker.gameObject.SetActive(false);
                return;
            }

            Place();
        }

        private void Place()
        {
            float left = 1f - Mathf.Clamp01((Time.time - shownAt) / dropSeconds);
            sticker.anchoredPosition = restPosition + Vector2.up * (dropHeight * left);
            sticker.localRotation = Quaternion.Euler(0f, 0f, restAngle - extraTilt * left);
        }
    }
}
