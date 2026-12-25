// Written with Claude; edited by Ahmet: main menu
// Edited with Claude by Ramin: money reset when a new game starts
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class MainMenuView : MonoBehaviour
    {
        public const string MenuScene = "MainMenu";
        public const string GameScene = "PortoTransit";

        [SerializeField] private GameObject panel;
        [SerializeField] private SubScreen howToScreen;
        [SerializeField] private SubScreen settingsScreen;
        [SerializeField] private SubScreen creditsScreen;
        [SerializeField] private Button startButton;
        [SerializeField] private Button howToButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;

        public static void Load()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MenuScene);
        }

        private void Start()
        {
            Time.timeScale = 1f;
            CursorLock.Reset();
            CursorLock.Acquire();
            startButton.onClick.AddListener(() =>
            {
                Wallet.Reset();
                SceneManager.LoadScene(GameScene);
            });
            howToButton.onClick.AddListener(() => Open(howToScreen));
            settingsButton.onClick.AddListener(() => Open(settingsScreen));
            creditsButton.onClick.AddListener(() => Open(creditsScreen));
            quitButton.onClick.AddListener(Quit);
        }

        private void Open(SubScreen screen)
        {
            panel.SetActive(false);
            screen.Open(() => panel.SetActive(true));
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
