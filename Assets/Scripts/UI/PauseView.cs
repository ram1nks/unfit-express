// Written with Claude; edited by Ahmet: pause screen
using UnfitExpress.Audio;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class PauseView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private ManifestView manifest;
        [SerializeField] private SubScreen howToScreen;
        [SerializeField] private SubScreen settingsScreen;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button howToButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Text timeText;
        [SerializeField] private Text deliveredText;
        [SerializeField] private Text netText;

        private GameSession session;

        private void Start()
        {
            session = GameSession.Instance;
            resumeButton.onClick.AddListener(Resume);
            restartButton.onClick.AddListener(Restart);
            howToButton.onClick.AddListener(() => OpenSubScreen(howToScreen));
            settingsButton.onClick.AddListener(() => OpenSubScreen(settingsScreen));
            quitButton.onClick.AddListener(MainMenuView.Load);
            panel.SetActive(false);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame || session.IsEnded || session.IsTalking
                || session.ConversationEndedFrame == Time.frameCount || SubScreen.LastClosedFrame == Time.frameCount)
            {
                return;
            }

            if (!session.IsPaused)
            {
                PlayClick();
                Pause();
            }
            else if (panel.activeSelf)
            {
                PlayClick();
                Resume();
            }
        }

        private void Pause()
        {
            manifest.Close();
            session.SetPaused(true);
            CursorLock.Acquire();
            timeText.text = UiFormat.Clock(session.TimeRemaining);
            deliveredText.text = $"{session.DeliveredCount} of {session.TotalDeliveries}";
            netText.text = UiFormat.Money(session.NetSoFar);
            netText.color = session.NetSoFar < 0 ? UiTheme.StampRed : UiTheme.Ink;
            panel.SetActive(true);
        }

        private void Resume()
        {
            panel.SetActive(false);
            session.SetPaused(false);
            CursorLock.Release();
        }

        private void OpenSubScreen(SubScreen screen)
        {
            panel.SetActive(false);
            screen.Open(() => panel.SetActive(true));
        }

        private static void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
