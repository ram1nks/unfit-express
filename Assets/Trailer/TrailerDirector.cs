// Written with Claude; edited by Ramin: scripted trailer shots
#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnfitExpress.Audio;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnfitExpress.Player;
using UnfitExpress.Traffic;
using UnfitExpress.Vehicles;
using UnfitExpress.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UnfitExpress.Trailer
{
    /// <summary>Plays the trailer by driving the real game. Only the recording command creates it.</summary>
    [DefaultExecutionOrder(1000)]
    public sealed class TrailerDirector : MonoBehaviour
    {
        private const int Fps = 30;
        private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

        public static bool Finished { get; private set; }

        public Font titleFont;
        public Font bodyFont;

        private readonly HashSet<Key> held = new HashSet<Key>();
        private readonly HashSet<Key> tapped = new HashSet<Key>();
        private Keyboard keyboard;
        private Func<float, Pose> shot;
        private float fieldOfView = 55f;
        private int shotFrame;
        private int frame;

        private Image black;
        private Text title;
        private Text subtitle;

        private Camera view;
        private PlayerController player;
        private PlayerCarry carry;
        private CharacterController body;
        private VanController van;
        private Rigidbody vanBody;
        private Transform walkHeading;

        private IEnumerator Start()
        {
            Finished = false;
            DontDestroyOnLoad(gameObject);
            keyboard = InputSystem.AddDevice<Keyboard>("TrailerKeyboard");
            walkHeading = new GameObject("WalkHeading").transform;
            walkHeading.SetParent(transform);
            BuildOverlay();
            Bind();

            yield return Flyover();
            yield return MainMenu();
            yield return LoadCargo();
            yield return Drive();
            yield return Delivery();
            yield return Outro();

            Mark("done");
            Finished = true;
        }

        private void OnDestroy()
        {
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }

        private void Update()
        {
            frame++;
            LimitStagedDamage();
        }

        /// <summary>Teleporting the van between shots reads as impacts, so staged cargo never drops below these.</summary>
        private static void LimitStagedDamage()
        {
            FieldInfo health = typeof(CargoItem).GetField("health", Private);
            foreach (CargoItem item in CargoItem.All)
            {
                float floor = item.name == "Cargo_Light" ? 93f : item.name == "Cargo_Heavy" ? 82f : 71f;
                if ((float)health.GetValue(item) < floor)
                {
                    health.SetValue(item, floor);
                }
            }
        }

        private static void Stage(string pedestrian, Vector3 position, Vector3 from, Vector3 to)
        {
            GameObject target = GameObject.Find(pedestrian);
            var walker = target.GetComponent<Pedestrians.Pedestrian>();
            System.Type type = typeof(Pedestrians.Pedestrian);
            type.GetField("pointA", Private).SetValue(walker, from);
            type.GetField("pointB", Private).SetValue(walker, to);
            type.GetField("target", Private).SetValue(walker, to);
            type.GetField("crossesRoad", Private).SetValue(walker, false);
            target.transform.position = position;
        }

        private void LateUpdate()
        {
            if (shot == null || view == null)
            {
                return;
            }

            Pose pose = shot(shotFrame++ / (float)Fps);
            view.fieldOfView = fieldOfView;
            view.transform.SetPositionAndRotation(pose.position, pose.rotation);
        }

        // ---------------------------------------------------------------- shots

        private IEnumerator Flyover()
        {
            SetGameUi(false);
            Mark("flyover");
            Cut(Dolly(new Vector3(-118f, 62f, -128f), new Vector3(-84f, 34f, -92f), new Vector3(-20f, 0f, -20f), new Vector3(-56f, 0f, -56f), 2.4f), 55f);
            yield return Fade(1f, 0f, 14);
            yield return Frames(56);
            Cut(Dolly(new Vector3(-66f, 22f, -68f), new Vector3(-56f, 15f, -58f), new Vector3(-42f, 2f, -40f), new Vector3(-42f, 2f, -40f), 1.4f), 55f);
            yield return Frames(42);
            Cut(Dolly(new Vector3(-58f, 14f, 112f), new Vector3(-67f, 5f, 102f), new Vector3(-76.5f, 2f, 90.5f), new Vector3(-76.5f, 1.5f, 90.5f), 1.6f), 55f);
            yield return Frames(36);
            yield return Fade(0f, 1f, 8);
        }

        private IEnumerator MainMenu()
        {
            Mark("menu");
            shot = null;
            SceneManager.LoadScene("MainMenu");
            yield return Frames(3);
            yield return Fade(1f, 0f, 8);
            yield return Frames(50);
            Click();
            yield return Frames(6);
            yield return Fade(0f, 1f, 8);
            SceneManager.LoadScene("PortoTransit");
            yield return Frames(3);
            Bind();
        }

        private IEnumerator LoadCargo()
        {
            Mark("loading");
            CargoItem light = Item("Cargo_Light");
            CargoItem heavy = Item("Cargo_Heavy");
            CargoItem oversized = Item("Cargo_Oversized");
            Vector3 loadSpot = new Vector3(-72.1f, 0.05f, -71.6f);

            Place(light.transform.position + new Vector3(0.6f, 0.05f, 1.5f), 180f);
            Cut(Fixed(new Vector3(-80.2f, 2.1f, -67.2f), new Vector3(-81.6f, 0.8f, -72.3f)), 50f);
            yield return Fade(1f, 0f, 8);
            yield return Frames(8);
            yield return Tap(Key.E, 14);
            Cut(Track(player.transform, new Vector3(2.6f, 2.4f, 4.6f), 0.8f), 52f);
            yield return Walk(loadSpot + new Vector3(-3.4f, 0f, 0.4f), 1.2f);

            Cut(Fixed(new Vector3(-74.6f, 2.5f, -66.6f), new Vector3(-71f, 0.9f, -72f)), 50f);
            Place(loadSpot + new Vector3(-1.6f, 0f, 0.2f), 90f);
            yield return Walk(loadSpot, 0.8f);
            yield return Tap(Key.E, 20);

            Place(heavy.transform.position + new Vector3(0.4f, 0.05f, 1.6f), 180f);
            Cut(Fixed(new Vector3(-77.2f, 1.9f, -67.6f), new Vector3(-79.4f, 0.8f, -72.3f)), 50f);
            yield return Frames(5);
            yield return Tap(Key.E, 14);
            yield return Walk(player.transform.position + new Vector3(1.8f, 0f, 0.3f), 0.6f);
            Cut(Fixed(new Vector3(-74.4f, 1.8f, -74.8f), new Vector3(-70.6f, 0.9f, -71.6f)), 50f);
            Place(loadSpot + new Vector3(-0.9f, 0f, 0f), 90f);
            yield return Walk(loadSpot, 0.5f);
            yield return Tap(Key.E, 16);

            Place(oversized.transform.position + new Vector3(0.3f, 0.05f, 1.8f), 180f);
            Cut(Fixed(new Vector3(-74.2f, 2f, -68f), new Vector3(-76.5f, 0.9f, -72.2f)), 50f);
            yield return Frames(5);
            yield return Tap(Key.E, 16);
            Cut(Fixed(new Vector3(-73.8f, 2.6f, -66.2f), new Vector3(-71f, 1f, -71.5f)), 52f);
            Place(loadSpot + new Vector3(-1f, 0f, 0f), 90f);
            yield return Walk(loadSpot, 0.6f);
            yield return Tap(Key.E, 18);

            yield return Tap(Key.F, 24);
            Mark("loaded=" + van.GetComponent<VanCargo>().LoadedCount + " driven=" + van.IsDriven);
        }

        private IEnumerator Drive()
        {
            Mark("drive-out");
            SetGameUi(true);
            Teleport(new Vector3(-76.5f, 0.05f, -63f), 0f, 4f);
            Cut(Fixed(new Vector3(-73.6f, 0.7f, -52f), () => van.transform.position + Vector3.up), 50f);
            yield return Steer(2.2f, 10f, new Vector3(-76.5f, 0f, -44f), new Vector3(-70f, 0f, -40.5f));

            Mark("red-light");
            ForceRed("TrafficLight_7_7");
            Teleport(new Vector3(-62f, 0.05f, -41.8f), 90f, 10.5f);
            Cut(Chase(8.5f, 4.2f, 1.2f, 1.6f), 58f);
            yield return Steer(2.6f, 11f, new Vector3(-48f, 0f, -41.8f), new Vector3(-42f, 0f, -38f), new Vector3(-39f, 0f, -28f), new Vector3(-39f, 0f, -16f));
            Mark("after-red fines=" + GameSession.Instance.Fines + " pos=" + van.transform.position);

            Mark("bump");
            Teleport(new Vector3(-39f, 0.05f, -20f), 0f, 10.5f);
            Cut(Fixed(new Vector3(-34.2f, 0.75f, -2.5f), () => van.transform.position + Vector3.up * 0.9f), 48f);
            yield return Steer(1.9f, 11f, new Vector3(-39f, 0f, 10f));

            Mark("horn");
            Teleport(new Vector3(-39.3f, 0.05f, -6f), 0f, 6.5f);
            Stage("Pedestrian_7", new Vector3(-36.7f, 0.24f, 11f), new Vector3(-36.7f, 0.24f, 5f), new Vector3(-36.7f, 0.24f, 30f));
            Stage("Pedestrian_9", new Vector3(-36.0f, 0.24f, 14f), new Vector3(-36.0f, 0.24f, 8f), new Vector3(-36.0f, 0.24f, 34f));
            Cut(Fixed(new Vector3(-38.6f, 2.1f, 23f), new Vector3(-37.2f, 1f, 9f)), 50f);
            yield return Steer(0.6f, 6.5f, new Vector3(-39.3f, 0f, 40f));
            Press(Key.H);
            yield return Steer(0.5f, 5f, new Vector3(-39.3f, 0f, 40f));
            Press(Key.H);
            yield return Steer(1.3f, 4f, new Vector3(-39.3f, 0f, 40f));

            Mark("manifest");
            Cut(Chase(9f, 5f, 0f, 1.2f), 58f);
            Press(Key.Tab);
            yield return Steer(1.4f, 0f, new Vector3(-39.3f, 0f, 40f));
            Press(Key.Tab);
            yield return Steer(0.4f, 6f, new Vector3(-39.3f, 0f, 40f));
        }

        private IEnumerator Delivery()
        {
            Mark("delivery");
            Teleport(new Vector3(92f, 0.05f, 93.8f), 270f, 6f);
            Cut(Fixed(new Vector3(75f, 2.4f, 98f), () => van.transform.position + Vector3.up), 48f);
            yield return Steer(1f, 6f, new Vector3(60f, 0f, 93.8f));
            yield return Steer(1f, 0f, new Vector3(60f, 0f, 93.8f));
            yield return Tap(Key.F, 10);

            Cut(Fixed(new Vector3(74.5f, 3.2f, 96.5f), new Vector3(83f, 0.9f, 91.5f)), 50f);
            Vector3 beside = Item("Cargo_Light").transform.position;
            beside.y = 0.05f;
            beside.z = van.transform.position.z - 2f;
            yield return Walk(beside, 1.2f);
            yield return Tap(Key.E, 14);
            yield return Tap(Key.Digit1, 14);

            CargoItem target = carry.Held;
            if (target == null)
            {
                Mark("ERROR: nothing taken from the van");
                yield break;
            }

            Vector3 door = target.Destination.DropPoint;
            Mark("carrying " + target.name + " van=" + van.transform.position);
            yield return Walk(door, 2.6f);
            Cut(Dolly(door + new Vector3(-5f, 2.8f, 4.5f), door + new Vector3(-3.2f, 2f, 3.2f), door + Vector3.up, door + Vector3.up * 0.6f, 1.6f), 50f);
            yield return Frames(6);
            yield return Tap(Key.E, 40);
            LeaveConversation();
            Mark("delivered=" + GameSession.Instance.DeliveredCount);
        }

        private static void LeaveConversation()
        {
            FindFirstObjectByType<UnfitExpress.Residents.ConversationDirector>().Leave();
        }

        private IEnumerator Outro()
        {
            Mark("end-screen");
            yield return Fade(0f, 1f, 6);

            // Off camera: the remaining parcels are delivered through the same interactions.
            foreach (CargoItem item in new List<CargoItem>(CargoItem.All))
            {
                if (item.State == CargoState.Delivered)
                {
                    continue;
                }

                if (item.State == CargoState.InVan)
                {
                    van.GetComponent<VanCargo>().Unload(item);
                }

                item.PlaceInWorld(new Vector3(-60f, 0f, 90.5f), Quaternion.identity, CargoState.Loose);
                Place(new Vector3(-60f, 0.05f, 91.5f), 180f);
                yield return Frames(1);
                carry.TryInteract();
                Place(item.Destination.DropPoint, 180f);
                yield return Frames(1);
                carry.TryInteract();
                LeaveConversation();
            }

            yield return Fade(1f, 0f, 8);
            yield return Frames(130);
            Mark("card delivered=" + GameSession.Instance.DeliveredCount + " ended=" + GameSession.Instance.IsEnded);
            yield return Fade(0f, 1f, 10);
            title.text = "UNFIT EXPRESS";
            subtitle.text = "Yakup Ramin Abdullayev  &  Ahmet Aydın";
            Click();
            for (int i = 1; i <= 12; i++)
            {
                SetTextAlpha(i / 12f);
                yield return null;
            }

            yield return Frames(95);
        }

        // ---------------------------------------------------------------- actions

        private void Bind()
        {
            view = Camera.main;
            player = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
            van = FindFirstObjectByType<VanController>();
            if (player == null || van == null)
            {
                return;
            }

            carry = player.GetComponent<PlayerCarry>();
            body = player.GetComponent<CharacterController>();
            vanBody = van.GetComponent<Rigidbody>();
            typeof(PlayerController).GetField("cameraTransform", Private).SetValue(player, walkHeading);
            FollowCamera follow = view.GetComponent<FollowCamera>();
            if (follow != null)
            {
                follow.enabled = false;
            }
        }

        private static CargoItem Item(string name)
        {
            foreach (CargoItem item in CargoItem.All)
            {
                if (item.name == name)
                {
                    return item;
                }
            }

            throw new InvalidOperationException("Missing cargo " + name);
        }

        private void Place(Vector3 position, float yaw)
        {
            body.enabled = false;
            player.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            body.enabled = true;
        }

        private void Teleport(Vector3 position, float yaw, float speed)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            van.transform.SetPositionAndRotation(position, rotation);
            vanBody.position = position;
            vanBody.rotation = rotation;
            vanBody.linearVelocity = rotation * Vector3.forward * speed;
            vanBody.angularVelocity = Vector3.zero;
            Physics.SyncTransforms();
        }

        private IEnumerator Steer(float seconds, float speed, params Vector3[] path)
        {
            FieldInfo throttle = typeof(VanController).GetField("throttle", Private);
            FieldInfo steering = typeof(VanController).GetField("steer", Private);
            int index = 0;
            int count = Mathf.RoundToInt(seconds * Fps);
            for (int i = 0; i < count; i++)
            {
                Vector3 to = path[index] - van.transform.position;
                to.y = 0f;
                if (to.magnitude < 4.5f && index < path.Length - 1)
                {
                    index++;
                }

                float angle = Vector3.SignedAngle(van.transform.forward, to, Vector3.up);
                float error = speed - van.ForwardSpeed;
                float gas = speed <= 0f
                    ? (van.ForwardSpeed > 0.8f ? -0.7f : 0f)
                    : Mathf.Clamp(error * 0.5f, 0f, 1f);
                throttle.SetValue(van, gas);
                steering.SetValue(van, to.magnitude < 3f ? 0f : Mathf.Clamp(angle / 22f, -1f, 1f));
                yield return null;
            }
        }

        private IEnumerator Walk(Vector3 destination, float maxSeconds)
        {
            int count = Mathf.RoundToInt(maxSeconds * Fps);
            for (int i = 0; i < count; i++)
            {
                Vector3 to = destination - player.transform.position;
                to.y = 0f;
                if (to.magnitude < 0.25f)
                {
                    break;
                }

                walkHeading.rotation = Quaternion.LookRotation(to.normalized);
                held.Add(Key.W);
                SendKeys();
                yield return null;
            }

            held.Remove(Key.W);
            SendKeys();
            yield return null;
        }

        private void Press(Key key)
        {
            tapped.Add(key);
            SendKeys();
            tapped.Clear();
            StartCoroutine(ReleaseNextFrame());
        }

        private IEnumerator ReleaseNextFrame()
        {
            yield return null;
            SendKeys();
        }

        private IEnumerator Tap(Key key, int framesAfter)
        {
            Press(key);
            yield return Frames(framesAfter);
        }

        private void SendKeys()
        {
            var keys = new List<Key>(held);
            keys.AddRange(tapped);
            keyboard.MakeCurrent();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys.ToArray()));
        }

        private static void Click()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play2D(SoundId.UIClick);
            }
        }

        private static void ForceRed(string lightName)
        {
            var light = GameObject.Find(lightName).GetComponent<TrafficLight>();
            const float cycle = 20.5f;
            float offset = Mathf.Repeat(12.5f - Time.time, cycle);
            typeof(TrafficLight).GetField("phaseOffset", Private).SetValue(light, offset);
        }

        private static void SetGameUi(bool visible)
        {
            GameObject ui = GameObject.Find("UI");
            if (ui != null)
            {
                ui.GetComponent<Canvas>().enabled = visible;
            }
        }

        private void Mark(string label)
        {
            Debug.Log($"[Trailer] {frame / (float)Fps:0.0}s {label}");
        }

        // ---------------------------------------------------------------- camera

        private void Cut(Func<float, Pose> next, float fov)
        {
            shot = next;
            shotFrame = 0;
            fieldOfView = fov;
        }

        private static Pose Look(Vector3 from, Vector3 at)
        {
            return new Pose(from, Quaternion.LookRotation(at - from, Vector3.up));
        }

        private static Func<float, Pose> Fixed(Vector3 from, Vector3 at)
        {
            return t => Look(from + (at - from).normalized * (t * 0.25f), at);
        }

        private static Func<float, Pose> Fixed(Vector3 from, Func<Vector3> at)
        {
            return t => Look(from, at());
        }

        private static Func<float, Pose> Dolly(Vector3 from, Vector3 to, Vector3 lookFrom, Vector3 lookTo, float seconds)
        {
            return t =>
            {
                float blend = Mathf.SmoothStep(0f, 1f, t / seconds);
                return Look(Vector3.Lerp(from, to, blend), Vector3.Lerp(lookFrom, lookTo, blend));
            };
        }

        private static Func<float, Pose> Track(Transform subject, Vector3 offset, float height)
        {
            Vector3 position = subject.position + offset;
            return t =>
            {
                position = Vector3.Lerp(position, subject.position + offset, 0.12f);
                return Look(position, subject.position + Vector3.up * height);
            };
        }

        private Func<float, Pose> Chase(float distance, float height, float side, float lookHeight)
        {
            float yaw = van.transform.eulerAngles.y;
            return t =>
            {
                yaw = Mathf.LerpAngle(yaw, van.transform.eulerAngles.y, 0.09f);
                Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
                Vector3 from = van.transform.position + heading * new Vector3(side, height, -distance);
                return Look(from, van.transform.position + Vector3.up * lookHeight + heading * Vector3.forward * 3f);
            };
        }

        // ---------------------------------------------------------------- overlay

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return null;
            }
        }

        private IEnumerator Fade(float from, float to, int count)
        {
            for (int i = 1; i <= count; i++)
            {
                black.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, i / (float)count));
                yield return null;
            }
        }

        private void BuildOverlay()
        {
            var root = new GameObject("TrailerOverlay", typeof(Canvas), typeof(CanvasScaler));
            root.transform.SetParent(transform);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            black = new GameObject("Black", typeof(Image)).GetComponent<Image>();
            black.transform.SetParent(root.transform, false);
            black.rectTransform.anchorMin = Vector2.zero;
            black.rectTransform.anchorMax = Vector2.one;
            black.rectTransform.offsetMin = Vector2.zero;
            black.rectTransform.offsetMax = Vector2.zero;
            black.color = Color.black;

            title = Label(root.transform, titleFont, 150, new Vector2(0f, 60f), new Color(1f, 0.55f, 0.1f));
            subtitle = Label(root.transform, bodyFont, 46, new Vector2(0f, -100f), Color.white);
            SetTextAlpha(0f);
        }

        private static Text Label(Transform parent, Font font, int size, Vector2 position, Color color)
        {
            var text = new GameObject("Label", typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(parent, false);
            text.rectTransform.anchoredPosition = position;
            text.rectTransform.sizeDelta = new Vector2(1800f, 220f);
            text.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private void SetTextAlpha(float alpha)
        {
            Color a = title.color;
            a.a = alpha;
            title.color = a;
            Color b = subtitle.color;
            b.a = alpha;
            subtitle.color = b;
        }
    }
}
#endif
