// Written with Claude; edited by Ahmet: builds the HUD, manifest, pause and end screens
using System.Collections.Generic;
using UnfitExpress.Cargo;
using UnfitExpress.Minimap;
using UnfitExpress.Residents;
using UnfitExpress.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static UnfitExpress.UI.EditorTools.UiKit;

namespace UnfitExpress.UI.EditorTools
{
    /// <summary>HUD, manifest, pause and end screen inside the game scene.</summary>
    internal static class GameUiBuilder
    {
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

        public static void Build(RoadMap map, SubScreen howToPrefab, SubScreen settingsPrefab)
        {
            HudView hud = Object.FindFirstObjectByType<HudView>(FindObjectsInactive.Include);
            Transform canvas = hud.transform.parent;
            Clear(canvas, hud.transform);
            Clear(hud.transform, null);
            canvas.GetComponent<CanvasScaler>().matchWidthOrHeight = 1f;

            var hudData = new SerializedObject(hud);
            Object van = hudData.FindProperty("van").objectReferenceValue;
            Object carry = hudData.FindProperty("carry").objectReferenceValue;
            var route = GetOrAdd<DeliveryRoute>(hud.gameObject);
            Wire(route, ("van", van), ("carry", carry));

            // Fixed order, so rebuilding does not shuffle the stops.
            CargoItem[] items = Object.FindObjectsByType<CargoItem>(FindObjectsSortMode.None);
            var manifest = hud.GetComponent<ManifestView>();
            RectTransform groups = Fill(hud.transform, "Groups");
            Wire(hud, ("route", route), ("manifest", manifest), ("groups", groups.gameObject));

            BuildTags(groups, hud, items.Length);
            BuildKeyBar(groups, hud);
            BuildPrompt(groups, hud);
            BuildStopCard(groups, hud, items.Length);
            BuildTimer(groups, hud);
            BuildMinimap(groups, map, route);
            BuildDrivingPanel(groups, hud);
            BuildFootPanel(groups, hud);

            BuildManifest(canvas, manifest, map, route, items.Length);
            var howTo = Embed(howToPrefab, canvas);
            var settings = Embed(settingsPrefab, canvas);
            BuildPause(canvas, GetOrAdd<PauseView>(hud.gameObject), manifest, howTo, settings);
            BuildConversation(canvas, hud);
            BuildEndScreen(canvas, hud.GetComponent<EndScreenView>());
            RetireOldMinimap();
        }

        public static SubScreen Embed(SubScreen prefab, Transform canvas)
        {
            var screen = (SubScreen)PrefabUtility.InstantiatePrefab(prefab, canvas);
            screen.gameObject.SetActive(false);
            return screen;
        }

        private static void Clear(Transform parent, Transform keep)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform child = parent.GetChild(i);
                if (child != keep)
                {
                    Object.DestroyImmediate(child.gameObject);
                }
            }
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            var component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static void BuildStopCard(Transform parent, HudView hud, int stopCount)
        {
            RectTransform card = Group(parent, "NextStop", TopLeft, 28f, 26f, 306f, 171f, -1.2f, 1f);
            Paper(card);
            Box(card, "Tile", 0f, 0f, 74f, 81f, UiTheme.Orange);
            Image arrow = Picture(card, "icon_arrow_up", 16f, 17.5f, 42f, 46f, UiTheme.Ink);
            Recenter(arrow.rectTransform);
            Image parcel = Picture(card, "icon_parcel", 13f, 16.5f, 48f, 48f, UiTheme.Ink);
            Box(card, "TileRule", 74f, 0f, 4f, 81f, UiTheme.Ink);
            Text caption = Label(card, "Caption", 92f, 8f, 206f, 20f, "Next stop", Caption, 16f, UiTheme.Ink);
            Shrink(caption, 12f);
            Text title = Label(card, "Title", 92f, 27f, 206f, 46f, "Pizzeria", Heavy, 42f, UiTheme.Ink);
            Shrink(title, 24f);
            Box(card, "HeaderRule", 0f, 81f, 306f, 4f, UiTheme.Ink);

            var rows = new List<Object>();
            for (int i = 0; i < stopCount; i++)
            {
                RectTransform row = Area(card, $"Stop {i + 1}", 0f, 85f + 43f * i, 306f, 43f);
                Text stop = Label(row, "Name", 14f, 0f, 180f, 41f, "Stop", DisplaySoft, 25f, UiTheme.Ink);
                Text status = Label(row, "Status", 150f, 0f, 142f, 41f, "0 m", Caption, 16f, UiTheme.Ink, TextAnchor.MiddleRight);
                Image strike = Box(row, "Strike", 14f, 20f, 80f, 3f, UiTheme.StruckGrey);
                Image done = Art(row, "marker_done", 264f, 21f, -3f, 0.7f);
                Image rule = Box(row, "Rule", 0f, 41f, 306f, 2f, UiTheme.Ink);
                var stopRow = row.gameObject.AddComponent<StopRow>();
                Wire(stopRow, ("nameText", stop), ("statusText", status), ("strike", strike.rectTransform), ("doneMark", done.gameObject), ("rule", rule.gameObject));
                rows.Add(stopRow);
            }

            Wire(hud, ("stopCard", card), ("stopCaption", caption), ("stopTitle", title), ("stopArrow", arrow.rectTransform),
                ("stopParcelIcon", parcel.gameObject), ("stopRows", rows.ToArray()));
        }

        private static void BuildTimer(Transform parent, HudView hud)
        {
            // The event sticker drops in from behind the timer.
            RectTransform events = Fill(parent, "Events");
            RectTransform label = Group(events, "Sticker", TopCenter, 536f, 150f, 208f, 46f, 1.6f);
            Paper(label);
            Paint(Fill(label, "Orange"), UiTheme.Orange);
            Text what = Label(label, "Label", 14f, 0f, 120f, 46f, "Red light", DisplaySoft, 25f, UiTheme.Ink);
            Shrink(what, 14f);
            Text amount = Label(label, "Amount", 134f, 0f, 60f, 46f, "-$40", Heavy, 30f, UiTheme.Ink, TextAnchor.MiddleRight);
            var sticker = events.gameObject.AddComponent<EventSticker>();
            Wire(sticker, ("sticker", label), ("labelText", what), ("amountText", amount));

            RectTransform timer = Group(parent, "Timer", TopCenter, 536f, 20f, 208f, 120f);
            Paper(timer);
            Image panel = Box(timer, "Panel", 0f, 0f, 208f, 122f, UiTheme.Ink);
            Box(timer, "Edge", 0f, 0f, 208f, 10f, UiTheme.Orange);
            Text caption = Label(timer, "Caption", 0f, 18f, 208f, 20f, "Deliver within", Caption, 16f, UiTheme.Paper, TextAnchor.MiddleCenter);
            Text time = Label(timer, "Time", 0f, 36f, 208f, 76f, "3:00", Heavy, 76f, UiTheme.Paper, TextAnchor.MiddleCenter);
            Wire(hud, ("timerText", time), ("timerCaption", caption), ("timerPanel", panel), ("sticker", sticker));
        }

        private static void BuildMinimap(Transform parent, RoadMap map, DeliveryRoute route)
        {
            RectTransform frame = Group(parent, "Minimap", TopRight, 1024f, 26f, 228f, 240f, 1f);
            Paper(frame);
            BuildMap(frame, map, route, 8f, 8f, 212f, 196f, true, 105f, 10f);
            Picture(frame, "barcode", 8f, 212f, 212f, 20f);
        }

        private static void BuildMap(Transform parent, RoadMap map, DeliveryRoute route, float x, float y, float w, float h, bool follow, float metres, float pinRadius)
        {
            RectTransform area = Area(parent, "Map", x, y, w, h);
            var image = area.gameObject.AddComponent<RawImage>();
            image.texture = map.Texture;
            image.raycastTarget = false;
            RectTransform lineArea = Fill(area, "Route");
            var line = lineArea.gameObject.AddComponent<RouteLine>();
            line.color = UiTheme.Orange;
            line.raycastTarget = false;

            var view = area.gameObject.AddComponent<CityMapView>();
            DeliveryZone[] zones = Object.FindObjectsByType<DeliveryZone>(FindObjectsSortMode.None);
            var data = new SerializedObject(view);
            SerializedProperty pins = data.FindProperty("pins");
            pins.arraySize = zones.Length;
            for (int i = 0; i < zones.Length; i++)
            {
                float size = pinRadius * 2f;
                RectTransform pin = Centered(area, $"Pin {zones[i].DoorstepName}", size + 5f);
                Paint(pin, Color.white).sprite = LoadSprite("map_disc");
                Image disc = Paint(Centered(pin, "Disc", size), UiTheme.Orange);
                disc.sprite = LoadSprite("map_disc");
                Paint(Centered(pin, "Icon", size * 0.62f), UiTheme.Ink).sprite = LoadSprite(PinIcon(zones[i].DoorstepName));

                SerializedProperty entry = pins.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("zone").objectReferenceValue = zones[i];
                entry.FindPropertyRelative("root").objectReferenceValue = pin;
                entry.FindPropertyRelative("disc").objectReferenceValue = disc;
            }

            data.ApplyModifiedPropertiesWithoutUndo();
            RectTransform arrow = Centered(area, "Arrow", 34f);
            Paint(arrow, Color.white).sprite = LoadSprite("map_arrow");
            Wire(view, ("map", map), ("route", route), ("image", image), ("line", line), ("arrow", arrow),
                ("followMover", follow), ("metresAcross", metres), ("edgeMargin", (pinRadius + 4f) * Scale));
        }

        private static RectTransform Centered(Transform parent, string name, float size)
        {
            RectTransform rect = Create(parent, name);
            rect.sizeDelta = Vector2.one * (size * Scale);
            return rect;
        }

        private static string PinIcon(string stop)
        {
            switch (stop)
            {
                case "Pizzeria":
                    return "icon_pizzeria";
                case "Post Office":
                    return "icon_post_office";
                default:
                    return "icon_cottage";
            }
        }

        private static void BuildTags(Transform parent, HudView hud, int count)
        {
            float[] tilts = { -1.5f, 1.2f, -1f };
            var tags = new List<Object>();
            for (int i = 0; i < count; i++)
            {
                RectTransform tag = Group(parent, $"CargoTag {i + 1}", BottomLeft, 28f + 162f * i, 546f, 148f, 141f, tilts[i % tilts.Length]);
                Paper(tag);
                Image edge = Box(tag, "Edge", 0f, 0f, 148f, 8f, UiTheme.Ink);
                Picture(tag, "icon_parcel", 14f, 17f, 22f, 22f, UiTheme.Ink);
                Text type = Label(tag, "Type", 44f, 18f, 100f, 20f, "Heavy", Body, 17f, UiTheme.Ink);
                Text percent = Label(tag, "Percent", 14f, 40f, 80f, 54f, "100", Heavy, 52f, UiTheme.Ink);
                Text sign = Label(tag, "Sign", 90f, 55f, 20f, 34f, "%", DisplaySoft, 26f, UiTheme.Ink);
                Image track = Box(tag, "Track", 14f, 96f, 120f, 8f, UiTheme.TrackGrey);
                Image bar = Paint(Fill(track.transform, "Bar"), UiTheme.Ink);
                Text destination = Label(tag, "Destination", 14f, 110f, 126f, 20f, "Pizzeria", Caption, 16f, UiTheme.Ink);
                var cargoTag = tag.gameObject.AddComponent<CargoTag>();
                Wire(cargoTag, ("typeText", type), ("percentText", percent), ("percentSign", sign.rectTransform), ("destinationText", destination), ("topEdge", edge), ("bar", bar));
                tags.Add(cargoTag);
            }

            Wire(hud, ("tags", tags.ToArray()));
        }

        private static void BuildKeyBar(Transform parent, HudView hud)
        {
            RectTransform bar = Group(parent, "Keys", BottomCenter, 376f, 668f, 528f, 42f);
            Paper(bar);
            var layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = layout.childControlHeight = true;
            layout.padding = new RectOffset(27, 27, 9, 9);
            layout.spacing = 30f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            bar.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var hints = new List<Object>();
            for (int i = 0; i < 4; i++)
            {
                hints.Add(Hint(bar, "Tab", "Manifest", false));
            }

            Wire(hud, ("keyBar", bar), ("keyHints", hints.ToArray()));
        }

        private static void BuildPrompt(Transform parent, HudView hud)
        {
            RectTransform root = Fill(parent, "InteractPrompt");
            RectTransform label = Group(root, "Label", Vector2.one * 0.5f, 828f, 362f, 253f, 68f, -1f);
            Paper(label);
            Box(label, "Tile", 0f, 0f, 58f, 68f, UiTheme.Orange);
            Text key = Label(label, "Key", 0f, 0f, 58f, 68f, "E", Heavy, 38f, UiTheme.Ink, TextAnchor.MiddleCenter);
            Box(label, "TileRule", 58f, 0f, 4f, 68f, UiTheme.Ink);
            Text title = Label(label, "Title", 76f, 9f, 170f, 29f, "Load into van", Heavy, 28f, UiTheme.Ink);
            Text detail = Label(label, "Detail", 76f, 38f, 170f, 20f, "Oversized parcel", Caption, 16f, UiTheme.Ink);
            var prompt = root.gameObject.AddComponent<InteractPrompt>();
            Wire(prompt, ("label", label), ("keyText", key), ("titleText", title), ("detailText", detail));
            Wire(hud, ("prompt", prompt));
        }

        private static void BuildDrivingPanel(Transform parent, HudView hud)
        {
            RectTransform panel = Group(parent, "SpeedPanel", BottomRight, 948f, 500f, 304f, 215f, -0.8f, 1f);
            Paper(panel);
            Text speed = Label(panel, "Speed", 16f, 6f, 92f, 80f, "0", Heavy, 80f, UiTheme.Ink);
            Label(panel, "Unit", 110f, 57f, 60f, 20f, "km/h", Caption, 16f, UiTheme.Ink);
            Box(panel, "SpeedRule", 164f, 0f, 4f, 90f, UiTheme.Ink);
            Text net = NetCell(panel, 182f, 112f, 36f);
            Box(panel, "Rule", 0f, 90f, 304f, 4f, UiTheme.Ink);
            SuspicionGauge gauge = Gauge(panel, 94f, 272f);
            Image strip = Box(panel, "Police", 16f, 169f, 272f, 32f, UiTheme.Ink);
            Label(strip.transform, "Text", 10f, 0f, 255f, 32f, "Police alerted. Slow down.", Body, 17f, UiTheme.Paper);
            Wire(hud, ("drivingPanel", panel), ("speedText", speed), ("drivingNet", net), ("drivingGauge", gauge), ("policeStrip", strip.gameObject));
        }

        private static void BuildFootPanel(Transform parent, HudView hud)
        {
            RectTransform panel = Group(parent, "FootPanel", BottomRight, 948f, 574f, 304f, 88f, -0.8f, 1f);
            Paper(panel);
            SuspicionGauge gauge = Gauge(panel, 0f, 160f);
            Box(panel, "Rule", 192f, 0f, 4f, 88f, UiTheme.Ink);
            Text net = NetCell(panel, 210f, 84f, 34f);
            Image strip = Box(panel, "Police", 0f, 88f, 304f, 36f, UiTheme.Ink);
            Label(strip.transform, "Text", 16f, 0f, 280f, 36f, "Police alerted. Slow down.", Body, 17f, UiTheme.Paper);
            Wire(hud, ("footPanel", panel), ("footNet", net), ("footGauge", gauge), ("footPoliceStrip", strip.gameObject));
        }

        private static Text NetCell(Transform panel, float x, float width, float top)
        {
            Label(panel, "NetCaption", x, 10f, width, 20f, "Net so far", Caption, 16f, UiTheme.Ink);
            return Shrink(Label(panel, "Net", x, top, width, 44f, "$0", Heavy, 40f, UiTheme.Ink), 22f);
        }

        private static SuspicionGauge Gauge(Transform panel, float y, float width)
        {
            Label(panel, "Suspicion", 16f, y + 11f, 120f, 29f, "Suspicion", DisplaySoft, 23f, UiTheme.Ink);
            Text value = Label(panel, "Value", 16f, y + 9f, width, 29f, "0", Heavy, 28f, UiTheme.Ink, TextAnchor.MiddleRight);
            RectTransform bar = Area(panel, "SuspicionBar", 16f, y + 43f, width, 22f);
            RectTransform inner = Fill(bar, "Track", 2.5f);
            Paint(inner, Color.white);
            Image fill = Paint(Fill(inner, "Fill"), Color.white);
            fill.sprite = LoadSprite("hazard_stripes_tile");
            fill.type = Image.Type.Tiled;
            fill.pixelsPerUnitMultiplier = 2f;
            AddFrame(Fill(bar, "Frame"), 3f, UiTheme.Ink);
            RectTransform tick = Create(inner, "Tick");
            Paint(tick, UiTheme.Ink);
            tick.anchorMin = new Vector2(0.4f, 0.5f);
            tick.anchorMax = new Vector2(0.4f, 0.5f);
            tick.sizeDelta = new Vector2(4f, 32f) * Scale;
            var gauge = bar.gameObject.AddComponent<SuspicionGauge>();
            Wire(gauge, ("valueText", value), ("fill", fill.rectTransform), ("tick", tick));
            return gauge;
        }

        private static RectTransform Dimmed(Transform canvas, string name)
        {
            RectTransform panel = Fill(canvas, name);
            Image dim = Paint(Fill(panel, "Dim"), new Color(0.07f, 0.07f, 0.11f, 0.62f));
            dim.raycastTarget = true;
            return panel;
        }

        private static void BuildManifest(Transform canvas, ManifestView view, RoadMap map, DeliveryRoute route, int stopCount)
        {
            RectTransform panel = Dimmed(canvas, "Manifest");
            RectTransform sheet = Sheet(panel, "Delivery manifest", 100f, 54f, 1080f, 596f, -0.6f);
            Image clock = Box(sheet, "Clock", 904f, 0f, 176f, 98f, UiTheme.Ink);
            Label(clock.transform, "Caption", 20f, 11f, 140f, 20f, "Time left", Caption, 16f, UiTheme.Paper);
            Text time = Label(clock.transform, "Time", 20f, 31f, 150f, 56f, "3:00", Heavy, 56f, UiTheme.Paper);

            float[] columns = { 16f, 230f, 400f, 518f };
            string[] heads = { "Stop", "Condition", "Pays", "Status" };
            for (int i = 0; i < heads.Length; i++)
            {
                Label(sheet, heads[i], columns[i], 103f, 140f, 38f, heads[i], Caption, 16f, UiTheme.Ink);
            }

            Box(sheet, "HeadRule", 0f, 141f, 680f, 3f, UiTheme.Ink);
            var rows = new List<Object>();
            for (int i = 0; i < stopCount; i++)
            {
                Image back = Box(sheet, $"Row {i + 1}", 0f, 144f + 107f * i, 680f, 104f, UiTheme.Paper);
                Transform row = back.transform;
                Text stop = Label(row, "Stop", columns[0], 21f, 200f, 40f, "Stop", Heavy, 38f, UiTheme.Ink);
                Text parcel = Label(row, "Parcel", columns[0], 62f, 200f, 20f, "Parcel", Caption, 16f, UiTheme.Ink);
                Text percent = Label(row, "Percent", columns[1], 25f, 90f, 42f, "100", Heavy, 40f, UiTheme.Ink);
                Text sign = Label(row, "Sign", 300f, 36f, 20f, 28f, "%", DisplaySoft, 22f, UiTheme.Ink);
                Image track = Box(row, "Track", columns[1], 69f, 138f, 8f, new Color(0.08f, 0.08f, 0.08f, 0.2f));
                Image bar = Paint(Fill(track.transform, "Bar"), UiTheme.Ink);
                Text pays = Label(row, "Pays", columns[2], 0f, 110f, 104f, "$0", DisplaySoft, 36f, UiTheme.Ink);
                Text status = Label(row, "Status", columns[3], 0f, 160f, 104f, "In the van", Body, 19f, UiTheme.Ink);
                Image done = Art(row, "marker_delivered", 577f, 53f, -3f, 0.83f);
                Box(sheet, $"RowRule {i + 1}", 0f, 248f + 107f * i, 680f, 3f, UiTheme.Ink);
                var manifestRow = back.gameObject.AddComponent<ManifestRow>();
                Wire(manifestRow, ("background", back), ("stopText", stop), ("parcelText", parcel), ("percentText", percent), ("percentSign", sign.rectTransform),
                    ("bar", bar.rectTransform), ("paysText", pays), ("statusText", status), ("deliveredMark", done.gameObject));
                rows.Add(manifestRow);
            }

            float foot = 144f + 107f * stopCount;
            Label(sheet, "FinesCaption", columns[0], foot + 14f, 180f, 20f, "Fines so far", Caption, 16f, UiTheme.Ink);
            Text fines = Label(sheet, "Fines", columns[0], foot + 34f, 180f, 42f, "$0", Heavy, 38f, UiTheme.Ink);
            Text fineList = Label(sheet, "FineList", columns[1], foot + 16f, 260f, 100f, "None yet", Caption, 17f, UiTheme.Ink, TextAnchor.UpperLeft);
            Box(sheet, "NetRule", 502f, foot, 3f, 596f - foot, UiTheme.Ink);
            Label(sheet, "NetCaption", columns[3] + 3f, foot + 14f, 150f, 20f, "Net so far", Caption, 16f, UiTheme.Ink);
            Text net = Label(sheet, "Net", columns[3] + 3f, foot + 34f, 150f, 42f, "$0", Heavy, 38f, UiTheme.Ink);

            Box(sheet, "MapRule", 680f, 103f, 5f, 493f, UiTheme.Ink);
            BuildMap(sheet, map, route, 685f, 103f, 395f, 426f, false, 212f, 15f);
            Box(sheet, "KeysRule", 685f, 529f, 395f, 5f, UiTheme.Ink);
            Hint(sheet, "Tab", "Back to the road", true).GetComponent<RectTransform>().anchoredPosition = new Vector2(705f, -550f) * Scale;
            Hint(sheet, "Esc", "Pause", true).GetComponent<RectTransform>().anchoredPosition = new Vector2(910f, -550f) * Scale;

            Wire(view, ("panel", panel.gameObject), ("route", route), ("rows", rows.ToArray()), ("timeText", time), ("finesText", fines), ("fineListText", fineList), ("netText", net));
            panel.gameObject.SetActive(false);
        }

        private static void BuildPause(Transform canvas, PauseView view, ManifestView manifest, SubScreen howTo, SubScreen settings)
        {
            RectTransform panel = Dimmed(canvas, "Pause");
            RectTransform sheet = Sheet(panel, "Paused", 300f, 58f, 640f, 604f, -1f);
            LabelButton resume = Button(sheet, "Resume", 0f, 103f, 640f, 101f, Heavy, 42f, true, "Esc");
            string[] labels = { "Restart run", "How to deliver", "Settings", "Quit to main menu" };
            var buttons = new LabelButton[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                float y = 204f + 77.75f * i;
                buttons[i] = Button(sheet, labels[i], 0f, y, 640f, 77.75f, DisplaySoft, 31f, false);
                if (i > 0)
                {
                    Box(sheet, $"Rule {i}", 0f, y - 1.5f, 640f, 3f, UiTheme.Ink);
                }
            }

            Box(sheet, "FootRule", 0f, 515f, 640f, 5f, UiTheme.Ink);
            Text time = Fact(sheet, "Time left", 20f);
            Box(sheet, "FactRule 1", 212f, 520f, 3f, 84f, UiTheme.Ink);
            Text delivered = Fact(sheet, "Delivered", 235f);
            Box(sheet, "FactRule 2", 427f, 520f, 3f, 84f, UiTheme.Ink);
            Text net = Fact(sheet, "Net so far", 450f);
            RectTransform stamp = Group(panel, "OnHold", Vector2.one * 0.5f, 850f, 386f, 292f, 200f, -9f);
            Paint(stamp, Color.white).sprite = LoadSprite("stamp_on_hold");

            var focus = panel.gameObject.AddComponent<MenuFocus>();
            Wire(focus, ("first", resume));
            Wire(view, ("panel", panel.gameObject), ("manifest", manifest), ("howToScreen", howTo), ("settingsScreen", settings), ("resumeButton", resume),
                ("restartButton", buttons[0]), ("howToButton", buttons[1]), ("settingsButton", buttons[2]), ("quitButton", buttons[3]),
                ("timeText", time), ("deliveredText", delivered), ("netText", net));
            panel.gameObject.SetActive(false);
        }

        private static Text Fact(Transform sheet, string caption, float x)
        {
            Label(sheet, caption, x, 531f, 170f, 20f, caption, Caption, 16f, UiTheme.Ink);
            return Label(sheet, $"{caption} value", x, 550f, 170f, 42f, "0", Heavy, 38f, UiTheme.Ink);
        }

        private static void BuildConversation(Transform canvas, HudView hud)
        {
            var director = Object.FindFirstObjectByType<ConversationDirector>();
            if (director == null)
            {
                throw new System.InvalidOperationException("Run Tools/Unfit Express/Place Residents before building the UI.");
            }

            RectTransform panel = Fill(canvas, "Conversation");
            RectTransform sheet = Group(panel, "Sheet", new Vector2(1f, 0.5f), 684f, 44f, 556f, 632f);
            Paper(sheet);
            Box(sheet, "Tile", 0f, 0f, 84f, 84f, UiTheme.Orange);
            Text initial = Label(sheet, "Initial", 0f, 0f, 84f, 84f, "O", Logo, 66f, UiTheme.Ink, TextAnchor.MiddleCenter);
            Box(sheet, "TileRule", 84f, 0f, 5f, 84f, UiTheme.Ink);
            Text name = Shrink(Label(sheet, "Name", 106f, 8f, 434f, 46f, "Name", Heavy, 42f, UiTheme.Ink), 26f);
            Text role = Shrink(Label(sheet, "Role", 106f, 53f, 434f, 22f, "Role", Caption, 17f, UiTheme.Ink), 13f);
            Box(sheet, "HeaderRule", 0f, 84f, 556f, 5f, UiTheme.Ink);

            RectTransform viewport = Area(sheet, "Lines", 0f, 89f, 556f, 405f);
            viewport.gameObject.AddComponent<RectMask2D>();
            Paint(viewport, Color.clear).raycastTarget = true;
            RectTransform content = Create(viewport, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = content.pivot = Vector2.one;
            content.sizeDelta = Vector2.zero;
            var stack = content.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandHeight = false;
            stack.spacing = 10f * Scale;
            stack.padding = new RectOffset(27, 27, 24, 24);
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            ChatBubble residentBubble = Bubble(sheet, "ResidentBubble", TextAnchor.UpperLeft, UiTheme.MapGround, UiTheme.Ink);
            ChatBubble playerBubble = Bubble(sheet, "PlayerBubble", TextAnchor.UpperRight, UiTheme.Ink, UiTheme.Paper);

            Image notice = Box(sheet, "Notice", 0f, 458f, 556f, 36f, UiTheme.StampRed);
            Text noticeText = Shrink(Label(notice.transform, "Text", 18f, 0f, 520f, 36f, "Notice", Body, 16f, UiTheme.Paper), 11f);
            Box(sheet, "InputRule", 0f, 494f, 556f, 5f, UiTheme.Ink);
            InputField input = TypingField(sheet, 0f, 499f, 432f, 66f);
            Box(sheet, "SendRule", 432f, 499f, 4f, 66f, UiTheme.Ink);
            LabelButton send = Button(sheet, "Send", 436f, 499f, 120f, 66f, Heavy, 30f, true, null, 10f, TextAnchor.MiddleCenter);
            Box(sheet, "FootRule", 0f, 565f, 556f, 5f, UiTheme.Ink);
            LabelButton leave = BackButton(sheet, 0f, 570f, 160f, 62f);
            leave.GetComponentsInChildren<Text>()[1].text = "Leave";
            Label(sheet, "ClockNote", 180f, 570f, 356f, 62f, "The clock is stopped while you talk", Caption, 16f, UiTheme.Ink, TextAnchor.MiddleRight);

            Wire(GetOrAdd<ConversationView>(hud.gameObject), ("director", director), ("panel", panel.gameObject), ("initialText", initial), ("nameText", name), ("roleText", role),
                ("scroll", scroll), ("residentBubble", residentBubble), ("playerBubble", playerBubble), ("notice", notice.gameObject), ("noticeText", noticeText),
                ("input", input), ("sendButton", send), ("leaveButton", leave));
            Wire(hud, ("conversation", director));
            panel.gameObject.SetActive(false);
        }

        /// <summary>A full-width row whose bubble is only as wide as its words need.</summary>
        private static ChatBubble Bubble(Transform parent, string name, TextAnchor side, Color fill, Color ink)
        {
            const int Gap = 105;
            RectTransform row = Area(parent, name, 0f, 0f, 520f, 40f);
            var line = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            line.childControlWidth = line.childControlHeight = true;
            line.childForceExpandWidth = line.childForceExpandHeight = false;
            line.childAlignment = side;
            line.padding = side == TextAnchor.UpperLeft ? new RectOffset(0, Gap, 0, 0) : new RectOffset(Gap, 0, 0, 0);
            RectTransform box = Create(row, "Box");
            Paint(box, fill);
            var inside = box.gameObject.AddComponent<HorizontalLayoutGroup>();
            inside.childControlWidth = inside.childControlHeight = true;
            inside.childForceExpandWidth = false;
            inside.padding = new RectOffset(21, 21, 13, 15);
            Text words = AddText(Create(box, "Words"), "Words", Body, 18f, ink, TextAnchor.UpperLeft);
            words.horizontalOverflow = HorizontalWrapMode.Wrap;
            var bubble = row.gameObject.AddComponent<ChatBubble>();
            Wire(bubble, ("words", words));
            row.gameObject.SetActive(false);
            return bubble;
        }

        private static InputField TypingField(Transform parent, float x, float y, float w, float h)
        {
            Image field = Box(parent, "Typing", x, y, w, h, UiTheme.Paper);
            field.raycastTarget = true;
            Text hint = Label(field.transform, "Hint", 18f, 0f, w - 36f, h, "Say something", Body, 19f, UiTheme.StruckGrey);
            Text typed = Label(field.transform, "Typed", 18f, 0f, w - 36f, h, string.Empty, Body, 19f, UiTheme.Ink);
            var input = field.gameObject.AddComponent<ChatField>();
            input.transition = Selectable.Transition.None;
            input.navigation = new Navigation { mode = Navigation.Mode.None };
            input.targetGraphic = field;
            input.textComponent = typed;
            input.placeholder = hint;
            input.lineType = InputField.LineType.SingleLine;
            input.characterLimit = 240;
            input.customCaretColor = true;
            input.caretColor = UiTheme.Ink;
            input.caretWidth = 3;
            input.selectionColor = new Color(UiTheme.Orange.r, UiTheme.Orange.g, UiTheme.Orange.b, 0.45f);
            return input;
        }

        private static void BuildEndScreen(Transform canvas, EndScreenView view)
        {
            RectTransform panel = Fill(canvas, "EndScreen");
            Paint(Fill(panel, "Blocker"), Color.clear).raycastTarget = true;
            Image tint = Paint(Fill(panel, "TimeUpTint"), new Color(0.22f, 0.24f, 0.26f, 0.45f));

            RectTransform receipt = Create(panel, "Receipt");
            receipt.anchorMin = receipt.anchorMax = receipt.pivot = new Vector2(0f, 1f);
            receipt.anchoredPosition = new Vector2(64f, 10f) * Scale;
            receipt.sizeDelta = new Vector2(456f, 600f) * Scale;
            Paper(receipt);
            Image torn = Paint(Create(receipt, "TornEdge"), Color.white);
            torn.sprite = LoadSprite("receipt_torn_edge");
            torn.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            torn.rectTransform.anchorMin = new Vector2(0f, 0f);
            torn.rectTransform.anchorMax = new Vector2(1f, 0f);
            torn.rectTransform.pivot = new Vector2(0.5f, 1f);
            torn.rectTransform.sizeDelta = new Vector2(0f, 19.5f);

            VerticalLayoutGroup column = Column(receipt, 0f, new RectOffset(51, 51, 60, 27));
            receipt.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            Line(column, "Title", 52f, "UNFIT EXPRESS", Heavy, 54f, TextAnchor.MiddleCenter);
            Text subtitle = Line(column, "Subtitle", 34f, "Porto Transit", Caption, 17f, TextAnchor.UpperCenter);
            Dash(column);
            RectTransform parcels = Lines(column, "Parcels");
            Dash(column);
            RectTransform costs = Lines(column, "Costs");
            GameObject costRule = Dash(column);
            RectTransform total = Create(column.transform, "Total");
            total.gameObject.AddComponent<LayoutElement>().preferredHeight = 94f * Scale;
            RectTransform totalText = Fill(total, "Caption");
            totalText.offsetMin = new Vector2(0f, 24f);
            totalText.offsetMax = new Vector2(0f, -33f);
            AddText(totalText, "Net payout", Heavy, 34f, UiTheme.Ink, TextAnchor.LowerLeft);
            Text net = AddText(Fill(total, "Net"), "$0", Heavy, 74f, UiTheme.Ink, TextAnchor.MiddleRight);
            RectTransform barcode = Create(column.transform, "Barcode");
            Paint(barcode, Color.white).sprite = LoadSprite("barcode");
            barcode.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f * Scale;

            RectTransform line = Create(panel, "LineTemplate");
            line.gameObject.AddComponent<LayoutElement>().preferredHeight = 27f * Scale;
            Text label = AddText(Fill(line, "Label"), "Item", Body, 20f, UiTheme.Ink, TextAnchor.MiddleLeft);
            Text amount = AddText(Fill(line, "Amount"), "$0", Body, 20f, UiTheme.Ink, TextAnchor.MiddleRight);
            var template = line.gameObject.AddComponent<ReceiptLine>();
            Wire(template, ("labelText", label), ("amountText", amount));
            line.gameObject.SetActive(false);

            RectTransform delivered = Stamp(panel, "Delivered", "DELIVERED", 742f, 44f, 474f, 162f, 84f, 80f, out Text deliveredNote);
            RectTransform returned = Stamp(panel, "ReturnToSender", "RETURN TO\nSENDER", 700f, 48f, 520f, 226f, 76f, 144f, out Text returnNote);

            RectTransform actions = Group(panel, "Actions", BottomRight, 858f, 574f, 358f, 122f);
            Paper(Area(actions, "RestartLabel", 0f, 0f, 358f, 62f));
            LabelButton restart = Button(actions, "Run it again", 0f, 0f, 358f, 62f, Heavy, 34f, true, "R", 20f);
            Paper(Area(actions, "MenuLabel", 0f, 72f, 358f, 50f));
            LabelButton menu = Button(actions, "Main menu", 0f, 72f, 358f, 50f, DisplaySoft, 26f, false, null, 20f);

            Wire(panel.gameObject.AddComponent<MenuFocus>(), ("first", restart));
            Wire(view, ("panel", panel.gameObject), ("timeUpTint", tint.gameObject), ("receipt", receipt), ("subtitleText", subtitle), ("parcelLines", parcels),
                ("costLines", costs), ("costRule", costRule), ("lineTemplate", template), ("netText", net), ("deliveredStamp", delivered), ("deliveredNote", deliveredNote),
                ("returnStamp", returned), ("returnNote", returnNote), ("restartButton", restart), ("menuButton", menu));
            panel.gameObject.SetActive(false);
        }

        private static RectTransform Stamp(Transform parent, string name, string words, float x, float y, float w, float h, float size, float wordsHeight, out Text note)
        {
            RectTransform stamp = Group(parent, name, TopRight, x, y, w, h, -5f);
            Paint(Fill(stamp, "Paper", 1f), UiTheme.Paper);
            AddFrame(Fill(stamp, "Border"), 9f, UiTheme.StampRed);
            Text text = Label(stamp, "Words", 0f, 21f, w, wordsHeight, words, Heavy, size, UiTheme.StampRed, TextAnchor.MiddleCenter);
            text.lineSpacing = 0.87f;
            note = Label(stamp, "Note", 0f, 23f + wordsHeight, w, 34f, "note", Marker, 29f, UiTheme.Ink, TextAnchor.MiddleCenter);
            return stamp;
        }

        private static VerticalLayoutGroup Column(RectTransform target, float spacing, RectOffset padding)
        {
            var column = target.gameObject.AddComponent<VerticalLayoutGroup>();
            column.childControlWidth = column.childControlHeight = true;
            column.padding = padding;
            column.spacing = spacing;
            column.childForceExpandHeight = false;
            return column;
        }

        private static Text Line(VerticalLayoutGroup column, string name, float height, string content, Font font, float size, TextAnchor align)
        {
            Text text = AddText(Create(column.transform, name), content, font, size, UiTheme.Ink, align);
            text.gameObject.AddComponent<LayoutElement>().preferredHeight = height * Scale;
            return text;
        }

        private static RectTransform Lines(VerticalLayoutGroup column, string name)
        {
            RectTransform rect = Create(column.transform, name);
            Column(rect, 7.5f, new RectOffset(0, 0, 18, 18));
            return rect;
        }

        private static GameObject Dash(VerticalLayoutGroup column)
        {
            RectTransform rect = Create(column.transform, "Dashes");
            Image image = Paint(rect, UiTheme.Ink);
            image.sprite = LoadSprite("dash_tile");
            image.type = Image.Type.Tiled;
            image.pixelsPerUnitMultiplier = 1.78f;
            rect.gameObject.AddComponent<LayoutElement>().preferredHeight = 4.5f;
            return rect.gameObject;
        }

        /// <summary>The flat map replaces the top-down camera, so the city is no longer rendered twice.</summary>
        private static void RetireOldMinimap()
        {
            var marker = Object.FindFirstObjectByType<MinimapActorMarker>(FindObjectsInactive.Include);
            if (marker != null && marker.transform.parent != null)
            {
                marker.transform.parent.gameObject.SetActive(false);
            }
        }
    }
}
