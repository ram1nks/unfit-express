// Written with Claude; edited by Ahmet: builds the main menu screens
// Edited with Claude by Ramin: How to deliver and Credits text
using System.Collections.Generic;

using UnfitExpress.Audio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnfitExpress.UI.EditorTools.UiKit;

namespace UnfitExpress.UI.EditorTools
{
    /// <summary>Main menu scene and the screens it shares with Pause.</summary>
    internal static class MenuUiBuilder
    {
        private const string ScreenFolder = "Assets/UI/Screens/";

        /// <summary>What the main menu says about the run, read from the game scene.</summary>
        public struct RunFacts
        {
            public string[] Stops;
            public float Seconds;
        }

        public static SubScreen BuildHowTo()
        {
            RectTransform root = CardboardScreen("HowToDeliver", out SubScreen screen);
            RectTransform sheet = Sheet(root, "How to deliver", 90f, 48f, 1100f, 624f, -0.6f);
            (string title, string detail)[] steps =
            {
                ("Pick up and load", "Load all three at the depot. At the van press E, then 1, 2 or 3 to take one out."),
                ("Drive to the orange ring", "Speed builds up to 50, over 40 is fined. Crashes and bumps over 30 hurt cargo."),
                ("Hand it over", "Set it down by the customer. Talk in English and stay polite."),
                ("Get paid, minus fines", "Red light 40, hit a person 120, swearing 100. Deliver all three for Next day.")
            };
            for (int i = 0; i < steps.Length; i++)
            {
                float y = 103f + 114.25f * i;
                Label(sheet, $"Number {i + 1}", 0f, y, 89f, 111f, (i + 1).ToString(), Heavy, 60f, UiTheme.Ink, TextAnchor.MiddleCenter);
                Label(sheet, $"Step {i + 1}", 110f, y + 26f, 470f, 34f, steps[i].title, Heavy, 31f, UiTheme.Ink);
                // Two lines of detail.
                Label(sheet, $"Detail {i + 1}", 110f, y + 60f, 470f, 46f, steps[i].detail, Caption, 17f, UiTheme.Ink);
                if (i > 0)
                {
                    Box(sheet, $"StepRule {i}", 0f, y - 3f, 600f, 3f, UiTheme.Ink);
                }
            }

            Box(sheet, "NumberRule", 89f, 103f, 3f, 454f, UiTheme.Ink);
            Box(sheet, "Middle", 595f, 103f, 5f, 454f, UiTheme.Ink);

            // Jump is in the design but not in the game, so Space only lists the handbrake.
            (string key, string action)[] keys =
            {
                ("WASD", "Walk, or drive and steer"), ("Mouse", "Look around on foot"), ("Shift", "Sprint"), ("Space", "Handbrake in the van"),
                ("E", "Pick up, load, open van, deliver"), ("T", "Talk to a customer, then type"), ("F", "Get in or out of the van"), ("H", "Horn (or left click)"), ("Tab", "Manifest (or M)")
            };
            for (int i = 0; i < keys.Length; i++)
            {
                float y = 103f + 50.4f * i;
                RectTransform cap = KeyCap(sheet, keys[i].key, UiTheme.Ink, out _, out _, true);
                cap.anchoredPosition = new Vector2(620f, -(y + 10f)) * Scale;
                Label(sheet, $"Action {keys[i].key}", 718f, y, 360f, 50f, keys[i].action, Body, 18f, UiTheme.Ink);
                if (i > 0)
                {
                    Box(sheet, $"KeyRule {i}", 600f, y - 1f, 500f, 2f, UiTheme.Hairline);
                }
            }

            Image tip = Box(sheet, "Tip", 0f, 562f, 1100f, 62f, UiTheme.Orange);
            Label(tip.transform, "Text", 22f, 0f, 800f, 62f, "Suspicion over 60: police chase. If caught, a 15 s stop and an 80 fine.", Body, 19f, UiTheme.Ink);
            Box(sheet, "FootRule", 0f, 557f, 1100f, 5f, UiTheme.Ink);
            Finish(root, screen, sheet, 1100f, 624f);
            return Save(root);
        }

        public static SubScreen BuildSettings()
        {
            RectTransform root = CardboardScreen("Settings", out SubScreen screen);
            RectTransform sheet = Sheet(root, "Settings", 140f, 56f, 1000f, 600f, -0.6f);
            Slider music = SliderRow(sheet, "Music", 0f, 0, out Text musicText);
            Slider sfx = SliderRow(sheet, "Sound effects", 0f, 1, out Text sfxText);
            Slider ambience = SliderRow(sheet, "City ambience", 0f, 2, out Text ambienceText);
            Slider mouse = SliderRow(sheet, "Mouse sensitivity", 500f, 0, out Text mouseText);
            SegmentedControl display = SegmentRow(sheet, "Display", 1, "Fullscreen", "Windowed");
            SegmentedControl graphics = SegmentRow(sheet, "Graphics", 2, "Low", "Medium", "High");
            Box(sheet, "RowRule 1", 0f, 244f, 1000f, 3f, UiTheme.Ink);
            Box(sheet, "RowRule 2", 0f, 388f, 1000f, 3f, UiTheme.Ink);
            Box(sheet, "Middle", 495f, 103f, 5f, 430f, UiTheme.Ink);
            Box(sheet, "FootRule", 0f, 533f, 1000f, 5f, UiTheme.Ink);
            LabelButton reset = Button(sheet, "Reset to defaults", 0f, 538f, 188f, 62f, Body, 18f, false, null, 22f);
            Box(sheet, "ResetRule", 188f, 538f, 3f, 62f, UiTheme.Ink);
            Finish(root, screen, sheet, 1000f, 600f);
            Wire(root.gameObject.AddComponent<SettingsView>(), ("musicSlider", music), ("musicText", musicText), ("sfxSlider", sfx), ("sfxText", sfxText),
                ("ambienceSlider", ambience), ("ambienceText", ambienceText), ("mouseSlider", mouse), ("mouseText", mouseText),
                ("display", display), ("graphics", graphics), ("resetButton", reset));
            Wire(root.GetComponent<MenuFocus>(), ("first", music));
            return Save(root);
        }

        public static SubScreen BuildCredits()
        {
            RectTransform root = CardboardScreen("Credits", out SubScreen screen);
            RectTransform sheet = Sheet(root, "Credits", 110f, 24f, 1060f, 664f, -0.6f);
            Sender(sheet, 1, 103f, "Yakup Ramin Abdullayev", "github.com/ram1nks");
            string[] roles = { "Gameplay development", "Audio design", "Unity integration" };
            for (int i = 0; i < roles.Length; i++)
            {
                Label(sheet, roles[i], 26f, 179f + 24f * i, 383f, 24f, roles[i], Body, 18f, UiTheme.Ink);
            }

            Box(sheet, "SenderRule", 0f, 264f, 435f, 5f, UiTheme.Ink);
            Sender(sheet, 2, 269f, "Ahmet Aydin", "github.com/ahmet-lab34");
            (string work, string detail)[] works =
            {
                ("User interface", "Main menu, pause, settings, manifest, receipt"),
                ("HUD", "Next stop, timer, minimap, cargo, suspicion"),
                ("AI residents (local LLM)", "Live conversations with six customers")
            };
            for (int i = 0; i < works.Length; i++)
            {
                float y = 345f + 52f * i;
                Label(sheet, works[i].work, 26f, y, 383f, 24f, works[i].work, Body, 18f, UiTheme.Ink);
                Label(sheet, $"{works[i].work} detail", 26f, y + 24f, 383f, 20f, works[i].detail, Caption, 16f, UiTheme.Ink);
            }

            Box(sheet, "Middle", 435f, 103f, 5f, 414f, UiTheme.Ink);

            (string sound, string author)[] sounds =
            {
                ("Box pickup, box drop", "Yakup Ramin Abdullayev"), ("Van engine", "Lumamorph, CC BY 4.0, Freesound"), ("Footsteps", "audioninja001, Freesound"),
                ("City ambience", "be_a_hero_not_a_patriot, Freesound"), ("Interface click", "packsmithy, CC BY 4.0, Freesound"), ("Vehicle horn", "14FValtrovaT, CC BY-NC 3.0, Freesound")
            };
            Label(sheet, "Sounds", 466f, 121f, 300f, 30f, "Sounds", Heavy, 29f, UiTheme.Ink);
            for (int i = 0; i < sounds.Length; i++)
            {
                float y = 151f + 44f * i;
                Label(sheet, sounds[i].sound, 466f, y, 240f, 42f, sounds[i].sound, Body, 18f, UiTheme.Ink);
                Label(sheet, $"{sounds[i].sound} author", 634f, y, 400f, 42f, sounds[i].author, Caption, 18f, UiTheme.Ink, TextAnchor.MiddleRight);
                Box(sheet, $"SoundRule {i + 1}", 466f, y + 42f, 568f, 2f, UiTheme.Hairline);
            }

            // CC BY sounds have to be credited in the game itself; the full list is in README.md.
            Label(sheet, "Attributed sounds", 466f, 421f, 568f, 44f,
                "Also from Freesound, edited: caseymoura, warehouse (CC BY 3.0); YleArkisto, van door; klankbeeld and thanvannispen, shouts (CC BY 4.0)",
                Caption, 16f, UiTheme.Ink);
            Label(sheet, "AI tools", 466f, 468f, 568f, 46f,
                "AI: Claude (Anthropic), code and development help.\nIn-game customers: qwen3.5:4b (Apache 2.0), run with Ollama.",
                Caption, 16f, UiTheme.Ink);
            Box(sheet, "FootRule", 0f, 517f, 1060f, 5f, UiTheme.Ink);
            Label(sheet, "Courses", 26f, 527f, 840f, 50f,
                "Game Design Studio: team Apex Deliveries, Yakup Ramin Abdullayev and Ahmet Aydin.\nGame Audio Design: solo audio work by Yakup Ramin Abdullayev.",
                Caption, 16f, UiTheme.Ink);
            Box(sheet, "AssetsRule", 0f, 584f, 1060f, 5f, UiTheme.Ink);
            Label(sheet, "Assets", 26f, 593f, 880f, 66f,
                "Unity Asset Store: Low Poly Houses (Palmov Island), Low Poly Environment (Sky Den Games), Characters 3 (Hodaart), Cartoon Cars (OlyPoly), Boxes (PolyOne Studio).\nFonts: Archivo (SIL OFL 1.1), Permanent Marker by Font Diner (Apache 2.0).",
                Caption, 14f, UiTheme.Ink);
            Finish(root, screen, sheet, 1060f, 664f);
            return Save(root);
        }

        /// <summary>Name and link of one person on the credits label.</summary>
        private static void Sender(Transform sheet, int number, float top, string name, string link)
        {
            Label(sheet, $"Sender {number}", 26f, top + 12f, 150f, 20f, $"Sender {number} of 2", Caption, 16f, UiTheme.Ink);
            Label(sheet, $"Link {number}", 176f, top + 12f, 233f, 20f, link, Caption, 16f, UiTheme.Ink, TextAnchor.MiddleRight);
            Label(sheet, $"Name {number}", 26f, top + 30f, 383f, 40f, name, Heavy, 36f, UiTheme.Ink);
        }

        public static void BuildMainMenuScene(string path, RunFacts facts, AudioManager audioSource, SubScreen howToPrefab, SubScreen settingsPrefab, SubScreen creditsPrefab)
        {
            Scene game = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            var view = camera.GetComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color32(0xC4, 0x93, 0x5A, 255);
            view.cullingMask = 0;

            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

            var audio = new GameObject("AudioManager").AddComponent<AudioManager>();
            EditorUtility.CopySerialized(audioSource, audio);

            var canvasObject = new GameObject("UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)) { layer = LayerMask.NameToLayer("UI") };
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            Transform canvas = canvasObject.transform;
            RectTransform panel = Fill(canvas, "MainMenu");
            Backdrop(panel);
            Stamps(panel);
            RectTransform sheet = BuildMenuSheet(panel, facts, out LabelButton[] buttons);
            sheet.SetAsLastSibling();
            Wire(panel.gameObject.AddComponent<MenuFocus>(), ("first", buttons[0]));

            var menu = canvasObject.AddComponent<MainMenuView>();
            Wire(menu, ("panel", panel.gameObject), ("howToScreen", GameUiBuilder.Embed(howToPrefab, canvas)), ("settingsScreen", GameUiBuilder.Embed(settingsPrefab, canvas)),
                ("creditsScreen", GameUiBuilder.Embed(creditsPrefab, canvas)), ("startButton", buttons[0]), ("howToButton", buttons[1]),
                ("settingsButton", buttons[2]), ("creditsButton", buttons[3]), ("quitButton", buttons[4]));

            EditorSceneManager.SaveScene(scene, path);
            SceneManager.SetActiveScene(game);
            EditorSceneManager.CloseScene(scene, true);
        }

        private static RectTransform BuildMenuSheet(Transform panel, RunFacts facts, out LabelButton[] buttons)
        {
            RectTransform sheet = Group(panel, "Label", Vector2.one * 0.5f, 82f, 46f, 850f, 628f, -1.4f);
            Paper(sheet);
            Box(sheet, "Tile", 0f, 0f, 118f, 146f, UiTheme.Orange);
            Label(sheet, "U", 0f, 0f, 118f, 146f, "U", Logo, 108f, UiTheme.Ink, TextAnchor.MiddleCenter);
            Box(sheet, "TileRule", 118f, 0f, 5f, 146f, UiTheme.Ink);
            Label(sheet, "Title", 147f, 18f, 680f, 80f, "UNFIT EXPRESS", Heavy, 90f, UiTheme.Ink);
            Label(sheet, "Tagline", 147f, 106f, 680f, 24f, "Same-day delivery in Porto Transit. Condition on arrival may vary.", Caption, 19f, UiTheme.Ink);
            Box(sheet, "HeaderRule", 0f, 146f, 850f, 5f, UiTheme.Ink);

            string[] labels = { "Start delivery run", "How to deliver", "Settings", "Credits", "Quit" };
            buttons = new LabelButton[labels.Length];
            float y = 151f;
            for (int i = 0; i < labels.Length; i++)
            {
                float height = i == 0 ? 120f : 89.25f;
                buttons[i] = Button(sheet, labels[i], 0f, y, 549f, height, i == 0 ? Heavy : DisplaySoft, i == 0 ? 46f : 32f, i == 0);
                if (i > 1)
                {
                    Box(sheet, $"Rule {i}", 0f, y - 1.5f, 549f, 3f, UiTheme.Ink);
                }

                y += height;
            }

            Wire(buttons[0], ("accent", Picture(buttons[0].transform, "icon_arrow_right", 477f, 43f, 46f, 34f, UiTheme.Orange)));

            Box(sheet, "Middle", 549f, 151f, 5f, 477f, UiTheme.Ink);
            Label(sheet, "DeliverTo", 574f, 165f, 250f, 20f, "Deliver to", Caption, 16f, UiTheme.Ink);
            for (int i = 0; i < facts.Stops.Length; i++)
            {
                Label(sheet, facts.Stops[i], 574f, 185f + 31f * i, 250f, 31f, facts.Stops[i], DisplaySoft, 28f, UiTheme.Ink);
            }

            Box(sheet, "FactsRule", 554f, 292f, 296f, 3f, UiTheme.Ink);
            Label(sheet, "ParcelsCaption", 574f, 307f, 100f, 20f, "Parcels", Caption, 16f, UiTheme.Ink);
            Label(sheet, "Parcels", 574f, 327f, 100f, 50f, facts.Stops.Length.ToString(), Heavy, 48f, UiTheme.Ink);
            Box(sheet, "FactRule", 685f, 295f, 3f, 94f, UiTheme.Ink);
            Label(sheet, "TimeCaption", 708f, 307f, 130f, 20f, "Time allowed", Caption, 16f, UiTheme.Ink);
            Label(sheet, "Time", 708f, 327f, 130f, 50f, UiFormat.Clock(facts.Seconds), Heavy, 48f, UiTheme.Ink);
            Box(sheet, "BarcodeRule", 554f, 389f, 296f, 3f, UiTheme.Ink);
            Picture(sheet, "barcode", 574f, 410f, 256f, 160f);
            Art(sheet, "marker_please_drive_nicely", 688f, 596f, -3f, 0.83f);
            return sheet;
        }

        private static void Backdrop(Transform parent)
        {
            // Covers the screen on any shape without stretching the cardboard.
            RectTransform back = Create(parent, "Cardboard");
            Image image = Paint(back, Color.white);
            image.sprite = LoadSprite("bg_cardboard");
            image.raycastTarget = true;
            var fitter = back.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = 16f / 9f;
        }

        private static void Stamps(Transform parent)
        {
            RectTransform fragile = Group(parent, "Fragile", Vector2.one * 0.5f, 1010f, 66f, 236f, 118f, 7f);
            Paint(fragile, Color.white).sprite = LoadSprite("stamp_fragile");
            RectTransform up = Group(parent, "ThisWayUp", Vector2.one * 0.5f, 1087f, 458f, 140f, 158f, -6f);
            Paint(up, Color.white).sprite = LoadSprite("mark_this_way_up");
        }

        private static RectTransform CardboardScreen(string name, out SubScreen screen)
        {
            var root = new GameObject(name, typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
            var rect = (RectTransform)root.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            screen = root.AddComponent<SubScreen>();
            Backdrop(rect);
            return rect;
        }

        private static void Finish(RectTransform root, SubScreen screen, RectTransform sheet, float width, float height)
        {
            LabelButton back = BackButton(sheet, width - 134f, height - 62f, 134f, 62f);
            Box(sheet, "BackRule", width - 139f, height - 62f, 5f, 62f, UiTheme.Ink);
            Wire(screen, ("backButton", back));
            Wire(root.gameObject.AddComponent<MenuFocus>(), ("first", back));
        }

        private static SubScreen Save(RectTransform root)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root.gameObject, $"{ScreenFolder}{root.name}.prefab");
            Object.DestroyImmediate(root.gameObject);
            return prefab.GetComponent<SubScreen>();
        }

        private static Slider SliderRow(Transform sheet, string title, float x, int row, out Text value)
        {
            float y = 103f + 144f * row;
            Label(sheet, title, x + 24f, y + 32f, 300f, 32f, title, DisplaySoft, 29f, UiTheme.Ink);
            value = Label(sheet, $"{title} value", x + 24f, y + 32f, 447f, 32f, "50", DisplaySoft, 29f, UiTheme.Ink, TextAnchor.MiddleRight);

            RectTransform area = Area(sheet, $"{title} slider", x + 24f, y + 68f, 447f, 40f);
            Paint(area, Color.clear).raycastTarget = true;
            RectTransform bar = Fill(area, "Bar");
            bar.offsetMin = new Vector2(0f, 9f * Scale);
            bar.offsetMax = new Vector2(0f, -9f * Scale);
            Paint(bar, Color.white);
            AddFrame(Fill(bar, "Frame"), 3f, UiTheme.Ink);
            RectTransform fillArea = Fill(area, "FillArea");
            fillArea.offsetMin = new Vector2(0f, 9f * Scale);
            fillArea.offsetMax = new Vector2(0f, -9f * Scale);
            RectTransform fill = Create(fillArea, "Fill");
            Paint(fill, UiTheme.Ink);
            fill.sizeDelta = Vector2.zero;
            RectTransform handleArea = Fill(area, "HandleArea");
            handleArea.offsetMin = new Vector2(10f * Scale, 0f);
            handleArea.offsetMax = new Vector2(-10f * Scale, 0f);
            RectTransform handle = Create(handleArea, "Handle");
            handle.sizeDelta = new Vector2(20f * Scale, 0f);
            Image knob = Paint(handle, Color.white);
            knob.raycastTarget = true;
            AddFrame(Fill(handle, "Frame"), 3f, UiTheme.Ink);

            var slider = area.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = knob;
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.wholeNumbers = true;
            ColorBlock colors = slider.colors;
            colors.normalColor = UiTheme.Orange;
            colors.highlightedColor = colors.pressedColor = colors.selectedColor = UiTheme.Ink;
            colors.fadeDuration = 0f;
            slider.colors = colors;
            slider.value = 50f;
            return slider;
        }

        private static SegmentedControl SegmentRow(Transform sheet, string title, int row, params string[] options)
        {
            float y = 103f + 144f * row;
            Label(sheet, title, 524f, y + 24f, 300f, 32f, title, DisplaySoft, 29f, UiTheme.Ink);
            RectTransform area = Area(sheet, $"{title} options", 524f, y + 65f, 452f, 50f);
            float width = 446f / options.Length;
            var buttons = new List<Object>();
            for (int i = 0; i < options.Length; i++)
            {
                buttons.Add(Button(area, options[i], 3f + width * i, 3f, width, 44f, Body, 18f, false, null, 0f, TextAnchor.MiddleCenter));
            }

            for (int i = 1; i < options.Length; i++)
            {
                Box(area, $"Rule {i}", 1.5f + width * i, 0f, 3f, 50f, UiTheme.Ink);
            }

            AddFrame(Fill(area, "Frame"), 3f, UiTheme.Ink);
            var control = area.gameObject.AddComponent<SegmentedControl>();
            Wire(control, ("options", buttons.ToArray()));
            return control;
        }
    }
}
