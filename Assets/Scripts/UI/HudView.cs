using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnfitExpress.Vehicles;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class HudView : MonoBehaviour
    {
        private static readonly Color StarOn = new Color(1f, 0.82f, 0.1f);
        private static readonly Color StarOff = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        [SerializeField] private VanController van;
        [SerializeField] private PlayerCarry carry;
        [SerializeField] private VanCargo cargo;
        [SerializeField] private Text speedText;
        [SerializeField] private Text timerText;
        [SerializeField] private Text deliveredText;
        [SerializeField] private Text finesText;
        [SerializeField] private Text suspicionText;
        [SerializeField] private Text warningText;
        [SerializeField] private Text parcelText;
        [SerializeField] private Text promptText;
        [SerializeField] private Text toastText;
        [SerializeField] private Text cargoText;
        [SerializeField] private Image[] stars;
        [SerializeField] private Image parcelBar;
        [SerializeField] private float enterRange = 3.5f;
        [SerializeField] private float toastSeconds = 3f;

        private GameSession session;
        private float toastUntil;

        private void Start()
        {
            session = GameSession.Instance;
            session.InfractionReported += ShowToast;
            toastText.text = string.Empty;
        }

        private void OnDestroy()
        {
            if (session != null)
            {
                session.InfractionReported -= ShowToast;
            }
        }

        private void Update()
        {
            if (session == null)
            {
                return;
            }

            UpdateDriving();
            UpdateSession();
            UpdateSuspicion();
            UpdateParcel();
            UpdatePrompt();

            if (Time.unscaledTime > toastUntil)
            {
                toastText.text = string.Empty;
            }
        }

        private void UpdateDriving()
        {
            float kmh = van.IsDriven ? Mathf.Abs(van.ForwardSpeed) * 3.6f : 0f;
            speedText.text = $"{kmh:0} km/h";
            speedText.color = kmh > SpeedingMonitor.SpeedLimit * 3.6f ? Color.red : Color.white;
        }

        private void UpdateSession()
        {
            int seconds = Mathf.CeilToInt(session.TimeRemaining);
            timerText.text = $"{seconds / 60}:{seconds % 60:00}";
            timerText.color = session.TimeRemaining <= 30f ? Color.red : Color.white;
            deliveredText.text = $"Delivered {session.DeliveredCount}/{session.TotalDeliveries}";
            finesText.text = $"Fines ${session.Fines}";
            cargoText.text = $"Van cargo {cargo.LoadedCount}/{cargo.Capacity}";
        }

        private void UpdateSuspicion()
        {
            SuspicionMeter meter = session.Suspicion;
            suspicionText.text = $"Suspicion {meter.Value}";
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].color = i < meter.Stars ? StarOn : StarOff;
            }

            warningText.enabled = meter.PoliceAlert;
            if (meter.PoliceAlert)
            {
                warningText.color = new Color(1f, 0.15f, 0.15f, Mathf.Lerp(0.35f, 1f, Mathf.PingPong(Time.unscaledTime * 2f, 1f)));
            }
        }

        private void UpdateParcel()
        {
            CargoItem item = carry.Held != null ? carry.Held : cargo.LowestHealthLoaded();
            if (item == null)
            {
                parcelText.text = "Parcel: none";
                parcelBar.fillAmount = 0f;
                return;
            }

            parcelText.text = $"Parcel: {item.DisplayName} ({item.WeightKg:0} kg)  {Mathf.RoundToInt(item.HealthFraction * 100f)}%";
            parcelBar.fillAmount = item.HealthFraction;
            parcelBar.color = Color.Lerp(Color.red, Color.green, item.HealthFraction);
        }

        private void UpdatePrompt()
        {
            if (session.IsEnded)
            {
                promptText.text = string.Empty;
                return;
            }

            if (van.IsDriven)
            {
                promptText.text = "[F] Exit van    H / LMB: Horn    Space: Handbrake";
                return;
            }

            string prompt = carry.GetPrompt();
            if (carry.Held == null && Vector3.Distance(carry.transform.position, van.transform.position) <= enterRange)
            {
                prompt = string.IsNullOrEmpty(prompt) ? "[F] Enter van" : prompt + "    [F] Enter van";
            }

            promptText.text = prompt;
        }

        private void ShowToast(Infraction infraction)
        {
            toastText.text = $"{infraction.Label}  +{infraction.Suspicion} suspicion  -${infraction.Fine}";
            toastUntil = Time.unscaledTime + toastSeconds;
        }
    }
}
