// Edited with Claude and Ramin: added customer penalty lines to the receipt
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnfitExpress.Audio;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>The receipt and the stamp at the end of a run.</summary>
    public sealed class EndScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private GameObject timeUpTint;
        [SerializeField] private RectTransform receipt;
        [SerializeField] private Text subtitleText;
        [SerializeField] private RectTransform parcelLines;
        [SerializeField] private RectTransform costLines;
        [SerializeField] private GameObject costRule;
        [SerializeField] private ReceiptLine lineTemplate;
        [SerializeField] private Text netText;
        [SerializeField] private RectTransform deliveredStamp;
        [SerializeField] private Text deliveredNote;
        [SerializeField] private RectTransform returnStamp;
        [SerializeField] private Text returnNote;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private float slideSeconds = 0.6f;
        [SerializeField] private float stampSeconds = 0.12f;
        [SerializeField] private float stampScale = 1.6f;

        private GameSession session;

        private void Start()
        {
            session = GameSession.Instance;
            session.RunEnded += Show;
            restartButton.onClick.AddListener(Restart);
            menuButton.onClick.AddListener(MainMenuView.Load);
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
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play2D(SoundId.UIClick);
                }

                Restart();
            }
        }

        private void Show(RunSummary summary)
        {
            bool success = summary.Total > 0 && summary.Delivered >= summary.Total;
            int missing = summary.Total - summary.Delivered;
            subtitleText.text = success
                ? $"Porto Transit, {UiFormat.Clock(session.TimeRemaining)} left on the clock"
                : "Porto Transit, out of time";
            deliveredNote.text = $"technically, all {UiFormat.Count(summary.Total)}";
            returnNote.text = summary.Delivered == 0
                ? "nothing made it"
                : $"{UiFormat.Count(missing)} {(missing == 1 ? "parcel" : "parcels")} never made it";
            netText.text = UiFormat.Money(summary.Net);
            netText.color = summary.Net < 0 ? UiTheme.StampRed : UiTheme.Ink;
            WriteLines(summary);

            timeUpTint.SetActive(!success);
            panel.SetActive(true);
            CursorLock.Acquire();
            StartCoroutine(Reveal(success ? deliveredStamp : returnStamp));
        }

        private void WriteLines(RunSummary summary)
        {
            foreach (CargoItem item in CargoItem.All)
            {
                bool delivered = item.State == CargoState.Delivered;
                string label = $"{item.Destination.DoorstepName}, {UiFormat.ParcelType(item).ToLowerInvariant()}";
                AddLine(parcelLines, label, delivered ? UiFormat.Money(item.Payout) : "not delivered", !delivered);
            }

            if (summary.TimeBonus > 0)
            {
                AddLine(parcelLines, "Time bonus", $"+{UiFormat.Money(summary.TimeBonus)}");
            }

            foreach (CargoItem item in session.DeliveredItems)
            {
                int cost = GameSession.DamageCost(item);
                if (cost > 0)
                {
                    AddLine(costLines, $"Damage, {item.Destination.DoorstepName} {100 - UiFormat.Percent(item)}%", UiFormat.Money(-cost));
                }
            }

            foreach (KeyValuePair<string, int> fine in FineSummary.Build(session.Infractions))
            {
                AddLine(costLines, fine.Key, UiFormat.Money(-fine.Value));
            }

            // One line per kind, so repeated fines do not stretch the receipt off the screen.
            foreach (IGrouping<string, CustomerPenalty> group in session.CustomerPenalties.GroupBy(penalty => penalty.Label))
            {
                int times = group.Count();
                string label = times > 1 ? $"{group.Key} x{times}" : group.Key;
                AddLine(costLines, label, UiFormat.Money(-group.Sum(penalty => penalty.Amount)));
            }

            bool hasCosts = costLines.childCount > 0;
            costLines.gameObject.SetActive(hasCosts);
            costRule.SetActive(hasCosts);
        }

        private void AddLine(RectTransform parent, string label, string amount, bool failed = false)
        {
            Instantiate(lineTemplate, parent).Show(label, amount, failed);
        }

        /// <summary>The game is stopped here, so this runs on unscaled time.</summary>
        private IEnumerator Reveal(RectTransform stamp)
        {
            deliveredStamp.gameObject.SetActive(false);
            returnStamp.gameObject.SetActive(false);
            LayoutRebuilder.ForceRebuildLayoutImmediate(receipt);
            Vector2 rest = receipt.anchoredPosition;
            Vector2 hidden = rest + Vector2.up * (receipt.rect.height + 80f);

            for (float t = 0f; t < slideSeconds; t += Time.unscaledDeltaTime)
            {
                receipt.anchoredPosition = Vector2.Lerp(hidden, rest, Mathf.SmoothStep(0f, 1f, t / slideSeconds));
                yield return null;
            }

            receipt.anchoredPosition = rest;
            stamp.gameObject.SetActive(true);
            for (float t = 0f; t < stampSeconds; t += Time.unscaledDeltaTime)
            {
                stamp.localScale = Vector3.one * Mathf.Lerp(stampScale, 1f, t / stampSeconds);
                yield return null;
            }

            stamp.localScale = Vector3.one;
        }

        private static void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
