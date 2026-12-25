// Written with Claude; edited by Ahmet: menu button with hover and focus
using UnfitExpress.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>A label row that turns orange with ink text on hover and on keyboard or gamepad focus.</summary>
    public sealed class LabelButton : Button
    {
        [SerializeField] private Graphic fill;
        [SerializeField] private Graphic[] ink = new Graphic[0];
        [Tooltip("Optional orange detail that turns to ink with the text.")]
        [SerializeField] private Graphic accent;
        [SerializeField] private Color normalFill = Color.white;
        [SerializeField] private Color normalInk = Color.black;

        public void SetColors(Color fillColor, Color inkColor)
        {
            normalFill = fillColor;
            normalInk = inkColor;
            DoStateTransition(currentSelectionState, true);
        }

        protected override void Awake()
        {
            base.Awake();
            if (Application.isPlaying)
            {
                onClick.AddListener(PlayClick);
            }
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (EventSystem.current != null && IsInteractable())
            {
                EventSystem.current.SetSelectedGameObject(gameObject);
            }
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            bool lit = state == SelectionState.Highlighted || state == SelectionState.Pressed || state == SelectionState.Selected;
            if (fill != null)
            {
                fill.color = lit ? UiTheme.Orange : normalFill;
            }

            if (accent != null)
            {
                accent.color = lit ? UiTheme.Ink : UiTheme.Orange;
            }

            foreach (Graphic graphic in ink)
            {
                if (graphic != null)
                {
                    graphic.color = lit ? UiTheme.Ink : normalInk;
                }
            }
        }

        private static void PlayClick()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play2D(SoundId.UIClick);
            }
        }
    }
}
