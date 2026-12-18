using System.Text;
using UnfitExpress.Audio;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class ManifestView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Text bodyText;
        [SerializeField] private VanCargo cargo;

        private GameSession session;
        private bool isOpen;

        private void Start()
        {
            session = GameSession.Instance;
            session.RunEnded += HandleRunEnded;
            panel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.RunEnded -= HandleRunEnded;
            }

            if (isOpen)
            {
                CursorLock.Release();
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || session.IsEnded)
            {
                return;
            }

            if (keyboard.tabKey.wasPressedThisFrame || keyboard.mKey.wasPressedThisFrame)
            {
                SetOpen(!isOpen);
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play2D(SoundId.UIClick);
                }
            }

            if (isOpen)
            {
                bodyText.text = BuildText();
            }
        }

        private void HandleRunEnded(RunSummary summary)
        {
            SetOpen(false);
        }

        private void SetOpen(bool open)
        {
            if (open == isOpen)
            {
                return;
            }

            isOpen = open;
            panel.SetActive(open);
            if (open)
            {
                CursorLock.Acquire();
            }
            else
            {
                CursorLock.Release();
            }
        }

        private string BuildText()
        {
            var builder = new StringBuilder();
            foreach (CargoItem item in CargoItem.All)
            {
                string check = item.State == CargoState.Delivered ? "[x]" : "[  ]";
                builder.AppendLine($"{check}  {item.DisplayName}  ({item.WeightKg:0} kg, x{item.DamageMultiplier:0.0} dmg)  ->  {item.Destination.DoorstepName}   ${item.Payout}   {Mathf.RoundToInt(item.HealthFraction * 100f)}%");
            }

            builder.AppendLine();
            builder.AppendLine($"Van cargo: {cargo.LoadedCount}/{cargo.Capacity}");
            builder.AppendLine("Tab / M: close");
            return builder.ToString();
        }
    }
}
