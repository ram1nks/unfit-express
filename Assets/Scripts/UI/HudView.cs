// Written with Claude; edited by Ramin: first HUD (later rebuilt by Ahmet)
using System.Collections.Generic;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnfitExpress.Residents;
using UnfitExpress.Vehicles;
using UnfitExpress.World;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>Driving and on-foot HUD. Reads the game's values and never changes them.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private const float DoorRange = 30f;

        [Header("Game")]
        [SerializeField] private VanController van;
        [SerializeField] private PlayerCarry carry;
        [SerializeField] private VanCargo cargo;
        [SerializeField] private DeliveryRoute route;
        [SerializeField] private float enterRange = 3.5f;

        [Header("Visibility")]
        [SerializeField] private GameObject groups;
        [SerializeField] private ManifestView manifest;
        [SerializeField] private ConversationDirector conversation;

        [Header("Size")]
        [Tooltip("1 is the size in the design. Everything keeps its corner of the screen.")]
        [SerializeField, Range(0.5f, 1f)] private float hudScale = 0.7f;

        [Header("Next stop")]
        [SerializeField] private RectTransform stopCard;
        [SerializeField] private Text stopCaption;
        [SerializeField] private Text stopTitle;
        [SerializeField] private RectTransform stopArrow;
        [SerializeField] private GameObject stopParcelIcon;
        [SerializeField] private StopRow[] stopRows;
        [SerializeField] private float stopHeaderHeight = 127.5f;
        [SerializeField] private float stopRowHeight = 64.5f;

        [Header("Timer and events")]
        [SerializeField] private Text timerText;
        [SerializeField] private Text timerCaption;
        [SerializeField] private Image timerPanel;
        [SerializeField] private EventSticker sticker;

        [Header("Cargo and keys")]
        [SerializeField] private CargoTag[] tags;
        [SerializeField] private RectTransform keyBar;
        [SerializeField] private KeyHint[] keyHints;
        [SerializeField] private InteractPrompt prompt;
        [SerializeField] private float tagsLeft = 42f;
        [SerializeField] private float tagPitch = 243f;
        [SerializeField] private float speedPanelWidth = 498f;

        [Header("Driving panel")]
        [SerializeField] private RectTransform drivingPanel;
        [SerializeField] private Text speedText;
        [SerializeField] private Text drivingNet;
        [SerializeField] private SuspicionGauge drivingGauge;
        [SerializeField] private GameObject policeStrip;
        [SerializeField] private float drivingHeight = 258f;
        [SerializeField] private float drivingAlertHeight = 322.5f;

        [Header("On-foot panel")]
        [SerializeField] private RectTransform footPanel;
        [SerializeField] private Text footNet;
        [SerializeField] private SuspicionGauge footGauge;
        [SerializeField] private GameObject footPoliceStrip;
        [SerializeField] private float footHeight = 132f;
        [SerializeField] private float footAlertHeight = 187f;

        private readonly Dictionary<CargoItem, float> knownHealth = new Dictionary<CargoItem, float>();
        private readonly Dictionary<CargoItem, float> stickerDamage = new Dictionary<CargoItem, float>();
        private readonly List<CargoItem> stops = new List<CargoItem>();
        private GameSession session;
        private bool stickerIsDamage;
        private int hintCount;

        private void Awake()
        {
            ApplyScale();
        }

        private void OnValidate()
        {
            if (Application.isPlaying && groups != null)
            {
                ApplyScale();
            }
        }

        /// <summary>Shrinks the HUD on an area enlarged to match, so its edges still meet the screen edges.</summary>
        private void ApplyScale()
        {
            var area = (RectTransform)groups.transform;
            float half = 0.5f / hudScale;
            area.anchorMin = Vector2.one * (0.5f - half);
            area.anchorMax = Vector2.one * (0.5f + half);
            area.localScale = new Vector3(hudScale, hudScale, 1f);
        }

        private void Start()
        {
            session = GameSession.Instance;
            session.InfractionReported += ShowFine;
            CargoItem.Changed += HandleCargoChanged;
            foreach (CargoItem item in CargoItem.All)
            {
                knownHealth[item] = item.HealthFraction;
            }
        }

        private void OnDestroy()
        {
            CargoItem.Changed -= HandleCargoChanged;
            if (session != null)
            {
                session.InfractionReported -= ShowFine;
            }
        }

        private PoliceChase chase;

        private void Update()
        {
            bool visible = !manifest.IsOpen && session.AcceptsInput;
            groups.SetActive(visible);
            if (!visible)
            {
                return;
            }

            bool driving = van.IsDriven;
            UpdateTimer();
            UpdateStops(driving);
            UpdateTags();
            UpdatePanel(driving);
            UpdatePrompt(driving);
            UpdateKeys(driving);
        }

        private void UpdateTimer()
        {
            bool last = session.TimeRemaining <= UiTheme.LastSeconds;
            timerText.text = UiFormat.Clock(session.TimeRemaining);
            timerPanel.color = last ? UiTheme.Orange : UiTheme.Ink;
            timerText.color = last ? UiTheme.Ink : UiTheme.Paper;
            timerCaption.color = timerText.color;
        }

        private void UpdateStops(bool driving)
        {
            CargoItem next = route.Next;
            if (next == null)
            {
                return;
            }

            float distance = route.DistanceTo(next);
            bool pointAtStop = true;
            if (driving)
            {
                stopCaption.text = $"Next stop, {UiFormat.Distance(distance)}";
                stopTitle.text = next.Destination.DoorstepName;
            }
            else
            {
                pointAtStop = DescribeFootTask(next, distance);
            }

            stopArrow.gameObject.SetActive(pointAtStop);
            stopParcelIcon.SetActive(!pointAtStop);
            if (pointAtStop)
            {
                PointArrow(next, driving);
            }

            // Waiting stops first, delivered ones at the bottom.
            stops.Clear();
            foreach (CargoItem item in CargoItem.All)
            {
                if (item.State != CargoState.Delivered && !(driving && item == next))
                {
                    stops.Add(item);
                }
            }

            stops.AddRange(session.DeliveredItems);
            int shown = Mathf.Min(stops.Count, stopRows.Length);
            for (int i = 0; i < stopRows.Length; i++)
            {
                if (i >= shown)
                {
                    stopRows[i].Hide();
                    continue;
                }

                CargoItem item = stops[i];
                string status = driving ? UiFormat.Distance(route.DistanceTo(item)) : Whereabouts(item);
                stopRows[i].Show(item.Destination.DoorstepName, status, item.State == CargoState.Delivered, i == shown - 1);
            }

            stopCard.sizeDelta = new Vector2(stopCard.sizeDelta.x, stopHeaderHeight + stopRowHeight * shown);
        }

        /// <summary>Returns true when the task is to go to the next stop, so the arrow should show.</summary>
        private bool DescribeFootTask(CargoItem next, float distance)
        {
            int loaded = DeliveryRoute.Count(CargoState.InVan);
            int waiting = session.TotalDeliveries - session.DeliveredCount;
            bool atDoor = distance <= DoorRange;

            if (carry.Held != null && atDoor)
            {
                stopCaption.text = $"Carry it to the door, {UiFormat.Distance(distance)}";
                stopTitle.text = next.Destination.DoorstepName;
                return true;
            }

            if (loaded > 0 && atDoor)
            {
                stopCaption.text = $"For {next.Destination.DoorstepName}";
                stopTitle.text = $"Take out {UiFormat.ParcelType(next)}";
                return false;
            }

            if (loaded < waiting)
            {
                stopCaption.text = $"{loaded} of {waiting} parcels loaded";
                stopTitle.text = "Load the van";
                return false;
            }

            stopCaption.text = $"Drive to the next stop, {UiFormat.Distance(distance)}";
            stopTitle.text = next.Destination.DoorstepName;
            return true;
        }

        private void PointArrow(CargoItem next, bool driving)
        {
            Transform facing = driving ? van.transform : Camera.main.transform;
            Vector3 forward = Vector3.ProjectOnPlane(facing.forward, Vector3.up);
            Vector3 direction = Vector3.ProjectOnPlane(next.Destination.DropPoint - route.Mover.position, Vector3.up);
            stopArrow.localRotation = Quaternion.Euler(0f, 0f, -Vector3.SignedAngle(forward, direction, Vector3.up));
        }

        private static string Whereabouts(CargoItem item)
        {
            switch (item.State)
            {
                case CargoState.InVan:
                    return "In the van";
                case CargoState.Carried:
                    return "In your hands";
                default:
                    return "Not loaded";
            }
        }

        private void UpdateTags()
        {
            int shown = 0;
            foreach (CargoItem item in CargoItem.All)
            {
                if (item.State != CargoState.Delivered && shown < tags.Length)
                {
                    tags[shown++].Show(item);
                }
            }

            for (int i = shown; i < tags.Length; i++)
            {
                tags[i].Hide();
            }
        }

        /// <summary>The police strip warns at first, then says what the police are doing.</summary>
        private bool ShowPoliceStrip(GameObject strip, SuspicionMeter meter)
        {
            if (chase == null)
            {
                chase = FindFirstObjectByType<PoliceChase>();
            }

            string status = chase != null ? chase.Status : null;
            bool visible = meter.PoliceAlert || status != null;
            strip.SetActive(visible);
            if (visible)
            {
                Text label = strip.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = status ?? "Police alerted. Slow down.";
                }
            }

            return visible;
        }

        private void UpdatePanel(bool driving)
        {
            drivingPanel.gameObject.SetActive(driving);
            footPanel.gameObject.SetActive(!driving);
            SuspicionMeter meter = session.Suspicion;
            Text net = driving ? drivingNet : footNet;
            net.text = UiFormat.Money(session.NetSoFar);
            net.color = session.NetSoFar < 0 ? UiTheme.StampRed : UiTheme.Ink;

            if (!driving)
            {
                footGauge.Show(meter);
                SetHeight(footPanel, ShowPoliceStrip(footPoliceStrip, meter) ? footAlertHeight : footHeight);
                return;
            }

            float speed = Mathf.Abs(van.ForwardSpeed);
            speedText.text = $"{speed * 3.6f:0}";
            speedText.color = speed > SpeedingMonitor.SpeedLimit ? UiTheme.StampRed : UiTheme.Ink;
            drivingGauge.Show(meter);
            SetHeight(drivingPanel, ShowPoliceStrip(policeStrip, meter) ? drivingAlertHeight : drivingHeight);
        }

        private static void SetHeight(RectTransform panel, float height)
        {
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, height);
        }

        private void UpdatePrompt(bool driving)
        {
            if (driving || !session.AcceptsInput)
            {
                prompt.Hide();
                return;
            }

            PlayerCarry.ActionKind action = carry.Resolve(out CargoItem target, out DeliveryZone zone);
            switch (action)
            {
                case PlayerCarry.ActionKind.PickUp:
                    prompt.Show("E", "Pick up", $"{target.DisplayName}, {target.WeightKg:0} kg", target.transform.position + Vector3.up * 0.5f);
                    break;
                case PlayerCarry.ActionKind.OpenVan:
                    prompt.Show("E", "Open van", "Choose a parcel", van.transform.position + Vector3.up * 1.5f);
                    break;
                case PlayerCarry.ActionKind.CloseVan:
                    ShowVanList();
                    break;
                case PlayerCarry.ActionKind.Load:
                    prompt.Show("E", "Load into van", carry.Held.DisplayName, van.transform.position + Vector3.up * 1.5f);
                    break;
                case PlayerCarry.ActionKind.Deliver:
                    prompt.Show("E", "Deliver", carry.Held.DisplayName, zone.DropPoint + Vector3.up);
                    break;
                case PlayerCarry.ActionKind.WrongAddress:
                    prompt.Show("!", "Wrong address", $"This one goes to {carry.Held.Destination.DoorstepName}", carry.transform.position + Vector3.up * 1.2f);
                    break;
                case PlayerCarry.ActionKind.None when conversation.Nearby != null:
                    Resident resident = conversation.Nearby;
                    prompt.Show("T", $"Talk to {resident.Profile.ShortName}", resident.Profile.Role, resident.transform.position + Vector3.up * 1.3f);
                    break;
                default:
                    prompt.Hide();
                    break;
            }
        }

        /// <summary>The parcels in the van with the number that takes each one out.</summary>
        private void ShowVanList()
        {
            var numbers = new List<string>();
            var parcels = new List<string>();
            foreach (CargoItem item in CargoItem.All)
            {
                if (item.State == CargoState.InVan)
                {
                    int number = PlayerCarry.NumberOf(item);
                    numbers.Add(number.ToString());
                    parcels.Add($"{number} {item.DisplayName.Replace(" parcel", string.Empty)}");
                }
            }

            prompt.Show("E", $"Press {string.Join(" / ", numbers)} to take", string.Join("  ·  ", parcels), van.transform.position + Vector3.up * 1.5f);
        }

        private void UpdateKeys(bool driving)
        {
            hintCount = 0;
            if (driving)
            {
                AddHint("Space", "Brake");
                AddHint("H", "Horn");
                if (!van.IsLocked)
                {
                    AddHint("F", "Exit van");
                }
            }
            else
            {
                AddHint("Shift", "Sprint");
                if (carry.Held != null)
                {
                    if (carry.Resolve(out _, out _) == PlayerCarry.ActionKind.Drop)
                    {
                        AddHint("E", "Put down");
                    }
                }
                else if (!van.IsLocked && Vector3.Distance(carry.transform.position, van.transform.position) <= enterRange)
                {
                    AddHint("F", "Drive");
                }

                if (conversation.Nearby != null)
                {
                    AddHint("T", "Talk");
                }
            }

            AddHint("Tab", "Manifest");
            for (int i = hintCount; i < keyHints.Length; i++)
            {
                keyHints[i].Hide();
            }

            PlaceKeyBar(driving);
        }

        private void AddHint(string key, string action)
        {
            keyHints[hintCount++].Show(key, action);
        }

        /// <summary>Centred, but moved right or made smaller when the cargo tags or the speed panel are in the way.</summary>
        private void PlaceKeyBar(bool driving)
        {
            float screenWidth = ((RectTransform)keyBar.parent).rect.width;
            float width = keyBar.rect.width;
            int tagCount = 0;
            foreach (CargoTag cargoTag in tags)
            {
                tagCount += cargoTag.gameObject.activeSelf ? 1 : 0;
            }

            float leftLimit = tagsLeft + tagPitch * tagCount;
            float rightLimit = screenWidth - (driving ? speedPanelWidth + 12f : tagsLeft);
            float scale = Mathf.Clamp((rightLimit - leftLimit) / width, 0.6f, 1f);
            float half = width * scale * 0.5f;
            float center = Mathf.Max(leftLimit + half, Mathf.Min(screenWidth * 0.5f, rightLimit - half));
            keyBar.localScale = new Vector3(scale, scale, 1f);
            keyBar.anchoredPosition = new Vector2(center - screenWidth * 0.5f, keyBar.anchoredPosition.y);
        }

        private void ShowFine(Infraction infraction)
        {
            stickerIsDamage = false;
            sticker.Show(infraction.Label, UiFormat.Money(-infraction.Fine));
        }

        private void HandleCargoChanged(CargoItem item)
        {
            knownHealth.TryGetValue(item, out float before);
            knownHealth[item] = item.HealthFraction;
            float lost = before - item.HealthFraction;
            if (lost <= 0f)
            {
                return;
            }

            // A fine stays up for its full time. Damage in quick succession adds up on one sticker.
            bool fresh = !sticker.IsShowing;
            if (!fresh && !stickerIsDamage)
            {
                return;
            }

            if (fresh)
            {
                stickerDamage.Clear();
            }

            stickerIsDamage = true;
            stickerDamage.TryGetValue(item, out float total);
            stickerDamage[item] = total + lost;
            float worst = 0f;
            foreach (float amount in stickerDamage.Values)
            {
                worst = Mathf.Max(worst, amount);
            }

            sticker.Show("Cargo hit", $"-{Mathf.Max(1, Mathf.RoundToInt(worst * 100f))}%", fresh);
        }
    }
}
