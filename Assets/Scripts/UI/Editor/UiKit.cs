// Written with Claude; edited by Ahmet: UI building blocks
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI.EditorTools
{
    /// <summary>
    /// Building blocks for the shipping-label look. All positions and sizes are the pixels from UI_Handoff/html
    /// (1280x720, measured from the parent's top left corner) and are scaled to the 1920x1080 canvas here.
    /// </summary>
    internal static class UiKit
    {
        public const float Scale = 1.5f;

        public static Font Heavy => LoadFont("ArchivoCondensed-Black");
        public static Font DisplaySoft => LoadFont("ArchivoCondensed-ExtraBold");
        public static Font Logo => LoadFont("Archivo-Black");
        public static Font Body => LoadFont("Archivo-Bold");
        public static Font Caption => LoadFont("Archivo-SemiBold");
        public static Font Marker => LoadFont("PermanentMarker-Regular");

        public static Sprite LoadSprite(string file)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/UI/Sprites/{file}.png");
            return sprite != null ? sprite : throw new System.IO.FileNotFoundException($"Missing UI sprite {file}");
        }

        public static RectTransform Area(Transform parent, string name, float x, float y, float w, float h)
        {
            RectTransform rect = Create(parent, name);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y) * Scale;
            rect.sizeDelta = new Vector2(w, h) * Scale;
            return rect;
        }

        public static RectTransform Fill(Transform parent, string name, float inset = 0f)
        {
            RectTransform rect = Create(parent, name);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * (inset * Scale);
            rect.offsetMax = -rect.offsetMin;
            return rect;
        }

        /// <summary>A tilted group. The anchor is 0, 0.5 or 1 on each axis; x and y are the place on the 1280x720 screen.</summary>
        public static RectTransform Group(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h, float tiltClockwise = 0f, float pivotY = 0.5f)
        {
            RectTransform rect = Create(parent, name);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, pivotY);
            float pivotX = x + w * 0.5f - anchor.x * 1280f;
            float pivotFromTop = y + h * (1f - pivotY) - (1f - anchor.y) * 720f;
            rect.anchoredPosition = new Vector2(pivotX, -pivotFromTop) * Scale;
            rect.sizeDelta = new Vector2(w, h) * Scale;
            rect.localRotation = Quaternion.Euler(0f, 0f, -tiltClockwise);
            return rect;
        }

        /// <summary>White label with its soft shadow, stretched over the parent.</summary>
        public static Image Paper(Transform parent)
        {
            RectTransform rect = Create(parent, "Paper");
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * -42f;
            rect.offsetMax = Vector2.one * 42f;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = LoadSprite("label_shadow_9slice");
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 2f;
            image.raycastTarget = false;
            rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            return image;
        }

        public static Image Box(Transform parent, string name, float x, float y, float w, float h, Color color)
        {
            return Paint(Area(parent, name, x, y, w, h), color);
        }

        public static Image Paint(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<SoftImage>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static Image Picture(Transform parent, string file, float x, float y, float w, float h, Color? tint = null)
        {
            Image image = Box(parent, file, x, y, w, h, tint ?? Color.white);
            image.sprite = LoadSprite(file);
            return image;
        }

        /// <summary>A picture at half its pixel size, times an optional scale, centred on a point.</summary>
        public static Image Art(Transform parent, string file, float centerX, float centerY, float tiltClockwise = 0f, float scale = 1f)
        {
            Sprite sprite = LoadSprite(file);
            Vector2 size = sprite.rect.size * (scale / (2f * Scale));
            Image image = Picture(parent, file, centerX - size.x * 0.5f, centerY - size.y * 0.5f, size.x, size.y);
            Recenter(image.rectTransform);
            image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -tiltClockwise);
            return image;
        }

        public static void Recenter(RectTransform rect)
        {
            Vector2 topLeft = rect.anchoredPosition;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = topLeft + new Vector2(rect.sizeDelta.x, -rect.sizeDelta.y) * 0.5f;
        }

        public static FrameGraphic Frame(Transform parent, string name, float x, float y, float w, float h, float thickness, Color color)
        {
            return AddFrame(Area(parent, name, x, y, w, h), thickness, color);
        }

        public static FrameGraphic AddFrame(RectTransform rect, float thickness, Color color)
        {
            var frame = rect.gameObject.AddComponent<FrameGraphic>();
            frame.Thickness = thickness * Scale;
            frame.color = color;
            frame.raycastTarget = false;
            return frame;
        }

        public static Text Label(Transform parent, string name, float x, float y, float w, float h, string content, Font font, float size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            return AddText(Area(parent, name, x, y, w, h), content, font, size, color, align);
        }

        public static Text AddText(RectTransform rect, string content, Font font, float size, Color color, TextAnchor align)
        {
            var text = rect.gameObject.AddComponent<Text>();
            text.text = content;
            text.font = font;
            text.fontSize = Mathf.RoundToInt(size * Scale);
            text.color = color;
            text.alignment = align;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = false;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>Shrinks the text when it is wider than its box.</summary>
        public static Text Shrink(Text text, float minSize)
        {
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.RoundToInt(minSize * Scale);
            text.resizeTextMaxSize = text.fontSize;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;

            // Room above and below, so only the width limits the size.
            float extra = text.rectTransform.sizeDelta.y * 0.25f;
            text.rectTransform.sizeDelta += new Vector2(0f, extra * 2f);
            text.rectTransform.anchoredPosition += new Vector2(0f, extra);
            return text;
        }

        /// <summary>Key cap that grows with its text.</summary>
        public static RectTransform KeyCap(Transform parent, string key, Color ink, out Text text, out FrameGraphic frame, bool sizeSelf)
        {
            RectTransform cap = Area(parent, "Key", 0f, 0f, 30f, 30f);
            frame = AddFrame(cap, 2f, ink);
            var layout = cap.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = layout.childControlHeight = true;
            layout.padding = new RectOffset(12, 12, 0, 0);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = true;
            var element = cap.gameObject.AddComponent<LayoutElement>();
            element.minWidth = 30f * Scale;
            element.minHeight = element.preferredHeight = 30f * Scale;
            text = AddText(Create(cap, "Text"), key, DisplaySoft, 17f, ink, TextAnchor.MiddleCenter);
            if (sizeSelf)
            {
                cap.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            }

            return cap;
        }

        /// <summary>Key cap and action, laid out left to right.</summary>
        public static KeyHint Hint(Transform parent, string key, string action, bool sizeSelf)
        {
            RectTransform root = Area(parent, $"Hint {key}", 0f, 0f, 100f, 30f);
            var layout = root.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = layout.childControlHeight = true;
            layout.spacing = 8f * Scale;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            KeyCap(root, key, UiTheme.Ink, out Text keyText, out _, false);
            Text actionText = AddText(Create(root, "Action"), action, Body, 16f, UiTheme.Ink, TextAnchor.MiddleLeft);
            if (sizeSelf)
            {
                root.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            }

            var hint = root.gameObject.AddComponent<KeyHint>();
            Wire(hint, ("keyText", keyText), ("actionText", actionText));
            return hint;
        }

        public static LabelButton Button(Transform parent, string label, float x, float y, float w, float h, Font font, float size, bool primary, string key = null, float padding = 26f, TextAnchor align = TextAnchor.MiddleLeft)
        {
            Color fillColor = primary ? UiTheme.Ink : UiTheme.Paper;
            Color inkColor = primary ? UiTheme.Paper : UiTheme.Ink;
            Image fill = Box(parent, label, x, y, w, h, fillColor);
            fill.raycastTarget = true;
            RectTransform textRect = Fill(fill.transform, "Text");
            textRect.offsetMin = new Vector2(padding * Scale, 0f);
            textRect.offsetMax = new Vector2(-padding * Scale, 0f);
            var ink = new List<Graphic> { AddText(textRect, label, font, size, inkColor, align) };
            if (key != null)
            {
                RectTransform cap = KeyCap(fill.transform, key, inkColor, out Text keyText, out FrameGraphic frame, true);
                cap.anchorMin = cap.anchorMax = cap.pivot = new Vector2(1f, 0.5f);
                cap.anchoredPosition = new Vector2(-padding * Scale, 0f);
                ink.Add(keyText);
                ink.Add(frame);
            }

            return MakeButton(fill, ink, fillColor, inkColor);
        }

        public static LabelButton MakeButton(Image fill, List<Graphic> ink, Color fillColor, Color inkColor)
        {
            var button = fill.gameObject.AddComponent<LabelButton>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = fill;
            Wire(button, ("fill", fill), ("ink", ink.ToArray()), ("normalFill", fillColor), ("normalInk", inkColor));
            return button;
        }

        /// <summary>"Esc Back" in the bottom right corner of a sub-screen.</summary>
        public static LabelButton BackButton(Transform parent, float x, float y, float w, float h)
        {
            Image fill = Box(parent, "Back", x, y, w, h, UiTheme.Paper);
            fill.raycastTarget = true;
            RectTransform cap = KeyCap(fill.transform, "Esc", UiTheme.Ink, out Text keyText, out FrameGraphic frame, true);
            cap.anchorMin = cap.anchorMax = cap.pivot = new Vector2(0f, 0.5f);
            cap.anchoredPosition = new Vector2(20f * Scale, 0f);
            Text text = Label(fill.transform, "Text", 76f, 0f, w - 76f, h, "Back", Body, 16f, UiTheme.Ink);
            return MakeButton(fill, new List<Graphic> { keyText, frame, text }, UiTheme.Paper, UiTheme.Ink);
        }

        /// <summary>Label with the U tile and a title, as used by every menu screen.</summary>
        public static RectTransform Sheet(Transform parent, string title, float x, float y, float w, float h, float tilt)
        {
            RectTransform sheet = Group(parent, "Sheet", Vector2.one * 0.5f, x, y, w, h, tilt);
            Paper(sheet);
            Box(sheet, "Tile", 0f, 0f, 98f, 98f, UiTheme.Orange);
            Label(sheet, "U", 0f, 0f, 98f, 98f, "U", Logo, 84f, UiTheme.Ink, TextAnchor.MiddleCenter);
            Box(sheet, "TileRule", 98f, 0f, 5f, 98f, UiTheme.Ink);
            Label(sheet, "Title", 125f, 0f, 700f, 98f, title.ToUpperInvariant(), Heavy, 58f, UiTheme.Ink);
            Box(sheet, "HeaderRule", 0f, 98f, w, 5f, UiTheme.Ink);
            return sheet;
        }

        public static RectTransform Create(Transform parent, string name)
        {
            var target = new GameObject(name, typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
            var rect = (RectTransform)target.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        /// <summary>Fills private serialized fields. An unknown name is an error, so a rename cannot go unnoticed.</summary>
        public static void Wire(Object target, params (string field, object value)[] values)
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field)
                    ?? throw new System.ArgumentException($"{target.GetType().Name} has no serialized field '{field}'");
                Assign(property, value);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Assign(SerializedProperty property, object value)
        {
            switch (value)
            {
                case Object reference:
                    property.objectReferenceValue = reference;
                    if (property.objectReferenceValue == null)
                    {
                        throw new System.ArgumentException($"{property.propertyPath} does not accept {reference.GetType().Name}");
                    }

                    break;
                case Object[] list:
                    property.arraySize = list.Length;
                    for (int i = 0; i < list.Length; i++)
                    {
                        property.GetArrayElementAtIndex(i).objectReferenceValue = list[i];
                    }

                    break;
                case Color color:
                    property.colorValue = color;
                    break;
                case float number:
                    property.floatValue = number;
                    break;
                case string text:
                    property.stringValue = text;
                    break;
                case bool flag:
                    property.boolValue = flag;
                    break;
                default:
                    throw new System.ArgumentException($"No value for {property.propertyPath}");
            }
        }

        private static Font LoadFont(string file)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>($"Assets/UI/Fonts/{file}.ttf");
            return font != null ? font : throw new System.IO.FileNotFoundException($"Missing UI font {file}");
        }
    }
}
