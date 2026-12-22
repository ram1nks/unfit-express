// Edited with Claude and Ramin: added Damaged Cargo and Profanity Fine entries to Manifest "Fines so far" list
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnfitExpress.Audio;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>The run keeps going while the manifest is open.</summary>
    public sealed class ManifestView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private DeliveryRoute route;
        [SerializeField] private ManifestRow[] rows;
        [SerializeField] private Text timeText;
        [SerializeField] private Text finesText;
        [SerializeField] private Text fineListText;
        [SerializeField] private Text netText;

        private GameSession session;

        public bool IsOpen { get; private set; }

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

            if (IsOpen)
            {
                CursorLock.Release();
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !session.AcceptsInput)
            {
                return;
            }

            if (keyboard.tabKey.wasPressedThisFrame || keyboard.mKey.wasPressedThisFrame)
            {
                SetOpen(!IsOpen);
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play2D(SoundId.UIClick);
                }
            }

            if (IsOpen)
            {
                Refresh();
            }
        }

        public void Close()
        {
            SetOpen(false);
        }

        private void HandleRunEnded(RunSummary summary)
        {
            SetOpen(false);
        }

        private void SetOpen(bool open)
        {
            if (open == IsOpen)
            {
                return;
            }

            IsOpen = open;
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

        private void Refresh()
        {
            CargoItem next = route.Next;
            for (int i = 0; i < rows.Length && i < CargoItem.All.Count; i++)
            {
                CargoItem item = CargoItem.All[i];
                rows[i].Show(item, item == next, route.DistanceTo(item));
            }

            timeText.text = UiFormat.Clock(session.TimeRemaining);
            finesText.text = UiFormat.Money(-(session.Fines + session.CustomerPenaltyTotal));
            netText.text = UiFormat.Money(session.NetSoFar);
            netText.color = session.NetSoFar < 0 ? UiTheme.StampRed : UiTheme.Ink;

            var builder = new StringBuilder();
            foreach (KeyValuePair<string, int> line in FineSummary.Build(session.Infractions))
            {
                builder.AppendLine($"{line.Key} {UiFormat.Money(-line.Value)}");
            }

            foreach (IGrouping<string, CustomerPenalty> group in session.CustomerPenalties.GroupBy(penalty => penalty.Label))
            {
                int times = group.Count();
                string label = times > 1 ? $"{group.Key} x{times}" : group.Key;
                builder.AppendLine($"{label} {UiFormat.Money(-group.Sum(penalty => penalty.Amount))}");
            }

            fineListText.text = builder.Length > 0 ? builder.ToString() : "None yet";
        }
    }
}
