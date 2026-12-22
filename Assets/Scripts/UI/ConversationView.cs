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

        private void Awake()
        {
            director.Opened += Open;
            director.Closed += Close;
            director.Changed += Refresh;
            director.Returned += GiveBack;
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
            director.Returned -= GiveBack;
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
            if (!director.IsWaiting && !string.IsNullOrWhiteSpace(input.text))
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

        private void GiveBack(string text)
        {
            if (input.text.Length == 0)
            {
                input.text = text;
                input.MoveTextEnd(false);
            }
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
            notice.SetActive(director.Problem.HasValue);
            if (director.Problem.HasValue)
            {
                noticeText.text = Explain(director.Problem.Value);
            }

            sendButton.interactable = !director.IsWaiting;
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
            scroll.verticalNormalizedPosition = 0f;
        }

        /// <summary>Moving dots until the first word of a reply arrives.</summary>
        private void ShowDots()
        {
            int last = shown.Count - 1;
            if (director.IsWaiting && last >= 0 && shown[last].Text.Length == 0)
            {
                bubbles[last].Show(new string('.', 1 + (int)(Time.unscaledTime / DotSeconds) % 3));
            }
        }

        private string Explain(LocalAiProblem problem)
        {
            switch (problem)
            {
                case LocalAiProblem.NotRunning:
                    return "Ollama is not running on this computer. Start it, then send again.";
                case LocalAiProblem.ModelMissing:
                    return $"The AI model is missing. Run: ollama pull {director.ModelName}";
                case LocalAiProblem.TooSlow:
                    return "The AI took too long to answer. Send again.";
                default:
                    return "The AI could not answer. Send again.";
            }
        }
    }
}
