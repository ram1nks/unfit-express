// Written with Claude; edited by Ahmet: conversation screen
// Edited with Claude by Ramin: chat screen fixes for the new chat rules
// Edited with Claude and Ramin: added typing indicator, mood badge and penalty notice
using System.Collections.Generic;
using UnfitExpress.Audio;
using UnfitExpress.Gameplay;
using UnfitExpress.Residents;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>The conversation with a resident: what was said, and the field the player types in.</summary>
    public sealed class ConversationView : MonoBehaviour
    {
        private const float DotSeconds = 0.35f;

        [SerializeField] private ConversationDirector director;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text initialText;
        [SerializeField] private Text nameText;
        [SerializeField] private Text roleText;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private ChatBubble residentBubble;
        [SerializeField] private ChatBubble playerBubble;
        [SerializeField] private GameObject notice;
        [SerializeField] private Text noticeText;
        [SerializeField] private InputField input;
        [SerializeField] private Button sendButton;
        [SerializeField] private Button leaveButton;

        private readonly List<ChatBubble> bubbles = new List<ChatBubble>();
        private readonly List<SpokenLine> shown = new List<SpokenLine>();
        private int focusFrame = -1;
        private Image moodBadge;
        private Text moodText;
        private Vector2 viewportBottom;

        private void Awake()
        {
            director.Opened += Open;
            director.Closed += Close;
            director.Changed += Refresh;
            viewportBottom = ((RectTransform)scroll.transform).offsetMin;
            BuildMoodBadge();
            input.onSubmit.AddListener(_ => Send());
            sendButton.onClick.AddListener(Send);
            leaveButton.onClick.AddListener(director.Leave);
            panel.SetActive(false);
        }

        private void OnDestroy()
        {
            director.Opened -= Open;
            director.Closed -= Close;
            director.Changed -= Refresh;
        }

        private void Update()
        {
            if (!panel.activeSelf)
            {
                return;
            }

            // One frame late, so the T that opened the conversation is not typed into it.
            if (focusFrame >= 0 && Time.frameCount > focusFrame)
            {
                focusFrame = -1;
                input.ActivateInputField();
            }
            else if (focusFrame < 0 && !input.isFocused && Application.isFocused && !IsPressing())
            {
                FocusInput();
            }

            ShowDots();
        }

        /// <summary>A click on the panel takes the focus away. It returns when the button is released.</summary>
        private static bool IsPressing()
        {
            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.isPressed;
        }

        private void Open()
        {
            ResidentProfile who = director.Current.Profile;
            initialText.text = who.ShortName.Substring(0, 1);
            nameText.text = who.FullName.ToUpperInvariant();
            roleText.text = who.Role;
            ((Text)input.placeholder).text = $"Say something to {who.ShortName}";
            input.text = string.Empty;
            input.interactable = true;
            foreach (ChatBubble bubble in bubbles)
            {
                Destroy(bubble.gameObject);
            }

            bubbles.Clear();
            shown.Clear();
            panel.SetActive(true);
            CursorLock.Acquire();
            FocusInput();
            Refresh();
        }

        private void Close()
        {
            input.DeactivateInputField();
            panel.SetActive(false);
            CursorLock.Release();
        }

        private void Send()
        {
            if (!director.IsWaiting && !director.IsHangingUp && !string.IsNullOrWhiteSpace(input.text))
            {
                string text = input.text;
                input.text = string.Empty;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play2D(SoundId.UIClick);
                }

                director.Say(text);
            }

            FocusInput();
        }

        private void FocusInput()
        {
            focusFrame = Time.frameCount;
        }

        private void Refresh()
        {
            if (director.Current == null)
            {
                return;
            }

            IReadOnlyList<SpokenLine> lines = director.Current.Lines;
            int same = 0;
            while (same < shown.Count && same < lines.Count && shown[same] == lines[same])
            {
                same++;
            }

            for (int i = shown.Count - 1; i >= same; i--)
            {
                Destroy(bubbles[i].gameObject);
                bubbles.RemoveAt(i);
                shown.RemoveAt(i);
            }

            for (int i = same; i < lines.Count; i++)
            {
                bubbles.Add(Instantiate(lines[i].FromPlayer ? playerBubble : residentBubble, scroll.content));
                shown.Add(lines[i]);
                bubbles[i].Show(lines[i].Text);
            }

            if (lines.Count > 0)
            {
                bubbles[lines.Count - 1].Show(lines[lines.Count - 1].Text);
            }

            ShowDots();
            ShowNotice();
            ShowMood();
            sendButton.interactable = !director.IsWaiting && !director.IsHangingUp;
            input.interactable = !director.IsHangingUp;
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
            scroll.verticalNormalizedPosition = 0f;
        }

        /// <summary>Charges come first. Otherwise it says why a preset line was used.</summary>
        private void ShowNotice()
        {
            bool charged = director.Charges.Count > 0;
            bool visible = charged || director.Problem.HasValue;
            notice.SetActive(visible);
            if (visible)
            {
                noticeText.text = charged ? string.Join("   ", director.Charges) : Explain(director.Problem.Value);
            }

            // The lines make room, so the strip never covers the latest reply.
            float covered = visible ? ((RectTransform)notice.transform).rect.height : 0f;
            ((RectTransform)scroll.transform).offsetMin = viewportBottom + Vector2.up * covered;
        }

        private void BuildMoodBadge()
        {
            // The role line is 22 design units high, which gives the size of one unit.
            float unit = roleText.rectTransform.sizeDelta.y / 22f;
            moodBadge = new GameObject("Mood", typeof(RectTransform)).AddComponent<Image>();
            moodBadge.raycastTarget = false;
            RectTransform badge = moodBadge.rectTransform;
            badge.SetParent(nameText.transform.parent, false);
            badge.anchorMin = badge.anchorMax = badge.pivot = Vector2.one;
            badge.anchoredPosition = new Vector2(-10f, -10f) * unit;
            badge.sizeDelta = new Vector2(84f, 24f) * unit;

            moodText = new GameObject("Text", typeof(RectTransform)).AddComponent<Text>();
            moodText.rectTransform.SetParent(badge, false);
            moodText.rectTransform.anchorMin = Vector2.zero;
            moodText.rectTransform.anchorMax = Vector2.one;
            moodText.rectTransform.sizeDelta = Vector2.zero;
            moodText.font = roleText.font;
            moodText.fontSize = Mathf.RoundToInt(15f * unit);
            moodText.alignment = TextAnchor.MiddleCenter;
            moodText.raycastTarget = false;
        }

        private void ShowMood()
        {
            Mood? mood = director.CurrentMood;
            moodBadge.gameObject.SetActive(mood.HasValue);
            if (!mood.HasValue)
            {
                return;
            }

            moodBadge.color = mood == Mood.Angry ? UiTheme.StampRed : mood == Mood.Happy ? UiTheme.Orange : UiTheme.Ink;
            moodText.color = mood == Mood.Happy ? UiTheme.Ink : UiTheme.Paper;
            moodText.text = mood.Value.ToString();
        }

        /// <summary>A typing line at the bottom of the list until the reply arrives.</summary>
        private void ShowDots()
        {
            int last = shown.Count - 1;
            if (director.IsWaiting && last >= 0 && shown[last].Text.Length == 0)
            {
                string dots = new string('.', 1 + (int)(Time.unscaledTime / DotSeconds) % 3);
                bubbles[last].Show($"{director.Current.Profile.ShortName} is typing{dots}");
            }
        }

        private string Explain(LocalAiProblem problem)
        {
            switch (problem)
            {
                case LocalAiProblem.NotRunning:
                    return "Preset reply: Ollama is not running on this computer.";
                case LocalAiProblem.ModelMissing:
                    return $"Preset reply. Run: ollama pull {director.ModelName}";
                case LocalAiProblem.TooSlow:
                    return "Preset reply: the AI took too long.";
                default:
                    return "Preset reply: the AI could not answer.";
            }
        }
    }
}
