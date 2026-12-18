using UnfitExpress.Audio;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class EndScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Text titleText;
        [SerializeField] private Text breakdownText;
        [SerializeField] private Button restartButton;

        private GameSession session;

        private void Start()
        {
            session = GameSession.Instance;
            session.RunEnded += Show;
            restartButton.onClick.AddListener(Restart);
            panel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.RunEnded -= Show;
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (panel.activeSelf && keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                Restart();
            }
        }

        private void Show(RunSummary summary)
        {
            titleText.text = summary.Delivered >= summary.Total ? "ROUTE COMPLETE" : "TIME'S UP";
            breakdownText.text =
                $"Delivered           {summary.Delivered}/{summary.Total}\n\n" +
                $"Base payout         ${summary.BasePayout}\n" +
                $"Time bonus          +${summary.TimeBonus}\n" +
                $"Damage deductions   -${summary.DamageDeduction}\n" +
                $"Fines               -${summary.Fines}\n" +
                "------------------------------\n" +
                $"NET PAYOUT          ${summary.Net}";
            panel.SetActive(true);
            CursorLock.Acquire();
        }

        private void Restart()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play2D(SoundId.UIClick);
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
