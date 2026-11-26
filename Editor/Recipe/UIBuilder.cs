// ArchNet · Core — UI builder for recipes
// Small helpers recipes use to build uGUI screens by code: a full-screen canvas that scales
// for phones, tablets and desktops (1920×1080 reference), panels, TextMeshPro texts, buttons
// and input fields in the ArchNet look. The result is a normal prefab the developer restyles
// freely.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using ArchNet.Installer.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArchNet.Core.Editor
{
    public static class UIBuilder
    {
        public static readonly Vector2 ReferenceResolution = new Vector2(1920, 1080);
        public static readonly Color Backdrop = new Color(0.04f, 0.03f, 0.08f, 0.96f);
        public static readonly Color Shade = new Color(0f, 0f, 0f, 0.6f);
        public static readonly Color Window = new Color(0.12f, 0.1f, 0.18f, 1f);
        public static readonly Color Accent = new Color32(0x8b, 0x5c, 0xf6, 0xff);
        public static readonly Color Neutral = new Color(0.25f, 0.23f, 0.3f, 1f);
        public static readonly Color TextColor = new Color(0.95f, 0.94f, 0.98f, 1f);
        public static readonly Color MutedText = new Color(0.7f, 0.68f, 0.78f, 1f);

        /// <summary>Imports the TextMesh Pro essentials (default font, settings) when the project lacks them.</summary>
        public static void EnsureTextMeshPro()
        {
            if (Resources.Load<TMP_Settings>("TMP Settings") != null) return;
            ArchNetLog.Info("Importing the TextMesh Pro Essential Resources (default font and settings)…");
            TMP_PackageResourceImporter.ImportResources(true, false, false);
        }

        /// <summary>
        /// A screen-space canvas with a CanvasGroup and a UIPanel, hidden until Show().
        /// Higher sorting orders draw on top (popups above credits, for instance).
        /// </summary>
        public static GameObject ScreenCanvas(string name, int sortingOrder, bool asPanel = true)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            if (asPanel) root.AddComponent<UIPanel>(); // brings its CanvasGroup; a scene's own canvas stays always visible
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // the whole 1920×1080 design stays visible on any screen shape
            return root;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        /// <summary>Fills the parent, minus a margin on each side.</summary>
        public static RectTransform Stretch(RectTransform rect, float margin = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(margin, margin);
            rect.offsetMax = new Vector2(-margin, -margin);
            return rect;
        }

        public static RectTransform Anchor(RectTransform rect, Vector2 anchor, Vector2 size, Vector2 position)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        public static Image Image(string name, Transform parent, Color color)
        {
            RectTransform rect = Rect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        public static TextMeshProUGUI Text(string name, Transform parent, string text, float size,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal)
        {
            RectTransform rect = Rect(name, parent);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.alignment = alignment;
            label.fontStyle = style;
            label.color = TextColor;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.raycastTarget = false;
            return label;
        }

        /// <summary>A button with a label; its size comes from a LayoutElement so layout groups can place it.</summary>
        public static Button Button(string name, Transform parent, string label, Color color, out TextMeshProUGUI text)
        {
            Image background = Image(name, parent, color);
            var button = background.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            button.colors = colors;
            var layout = background.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = 300;
            layout.preferredHeight = 84;
            text = Text("Label", background.transform, label, 36, style: FontStyles.Bold);
            Stretch(text.rectTransform, 8);
            return button;
        }

        /// <summary>A vertical column that sizes itself to its children (menus, windows, settings pages).</summary>
        public static VerticalLayoutGroup Column(RectTransform rect, float spacing, int padding = 0, TextAnchor alignment = TextAnchor.UpperCenter)
        {
            var layout = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(padding, padding, padding, padding);
            layout.childAlignment = alignment;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return layout;
        }

        /// <summary>A row: a label on the left and the control on the right.</summary>
        public static RectTransform OptionRow(string label, Transform parent, out RectTransform controlSlot)
        {
            RectTransform row = Rect(label, parent);
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 24;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false; // otherwise the page hands its spare height to every row
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 72;
            TextMeshProUGUI text = Text("Label", row, label, 36, TextAlignmentOptions.Left);
            text.gameObject.AddComponent<LayoutElement>().preferredWidth = 380;
            controlSlot = Rect("Control", row);
            var slot = controlSlot.gameObject.AddComponent<LayoutElement>();
            slot.flexibleWidth = 1;
            slot.preferredHeight = 64;
            return row;
        }

        public static Slider Slider(string name, Transform parent)
        {
            GameObject slider = DefaultControls.CreateSlider(new DefaultControls.Resources());
            slider.name = name;
            slider.transform.SetParent(parent, false);
            Stretch((RectTransform)slider.transform, 12);
            Tint(slider.transform, "Background", Neutral);
            Tint(slider.transform, "Fill Area/Fill", Accent);
            Tint(slider.transform, "Handle Slide Area/Handle", TextColor);
            var handle = (RectTransform)slider.transform.Find("Handle Slide Area/Handle");
            handle.sizeDelta = new Vector2(36f, 0f);
            return slider.GetComponent<Slider>();
        }

        public static Toggle Toggle(string name, Transform parent)
        {
            GameObject toggle = DefaultControls.CreateToggle(new DefaultControls.Resources());
            toggle.name = name;
            toggle.transform.SetParent(parent, false);
            Object.DestroyImmediate(toggle.transform.Find("Label").gameObject); // the row already has a label
            var box = (RectTransform)toggle.transform.Find("Background");
            box.anchorMin = box.anchorMax = new Vector2(0f, 0.5f);
            box.pivot = new Vector2(0f, 0.5f);
            box.sizeDelta = new Vector2(56f, 56f);
            box.anchoredPosition = Vector2.zero;
            box.GetComponent<Image>().color = Neutral;
            var check = (RectTransform)box.Find("Checkmark");
            Stretch(check, 10);
            check.GetComponent<Image>().color = Accent;
            Stretch((RectTransform)toggle.transform);
            return toggle.GetComponent<Toggle>();
        }

        public static TMP_Dropdown Dropdown(string name, Transform parent)
        {
            GameObject dropdown = TMP_DefaultControls.CreateDropdown(new TMP_DefaultControls.Resources());
            dropdown.name = name;
            dropdown.transform.SetParent(parent, false);
            dropdown.transform.localScale = Vector3.one; // TMP creates it scaled ×1.4
            Stretch((RectTransform)dropdown.transform);
            dropdown.GetComponent<Image>().color = Neutral;
            var template = (RectTransform)dropdown.transform.Find("Template");
            template.sizeDelta = new Vector2(0f, 360f);
            template.GetComponent<Image>().color = Window;
            var item = (RectTransform)template.Find("Viewport/Content/Item");
            item.sizeDelta = new Vector2(item.sizeDelta.x, 64f);
            ((RectTransform)template.Find("Viewport/Content")).sizeDelta = new Vector2(0f, 64f);
            Tint(item, "Item Background", Neutral);
            Tint(item, "Item Checkmark", Accent);
            foreach (TMP_Text text in dropdown.GetComponentsInChildren<TMP_Text>(true))
            {
                text.fontSize = 32;
                text.color = TextColor;
                text.verticalAlignment = VerticalAlignmentOptions.Middle;
            }
            return dropdown.GetComponent<TMP_Dropdown>();
        }

        static void Tint(Transform root, string path, Color color)
        {
            Transform child = root.Find(path);
            if (child != null && child.TryGetComponent(out Image image)) image.color = color;
        }

        public static TMP_InputField InputField(string name, Transform parent, string placeholder)
        {
            GameObject field = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            field.name = name;
            field.transform.SetParent(parent, false);
            field.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.08f);
            var input = field.GetComponent<TMP_InputField>();
            input.pointSize = 34;
            foreach (TMP_Text text in field.GetComponentsInChildren<TMP_Text>(true))
            {
                text.color = TextColor;
                text.alignment = TextAlignmentOptions.Left;
                text.verticalAlignment = VerticalAlignmentOptions.Middle;
            }
            if (input.textViewport != null)
            {
                input.textViewport.offsetMin = new Vector2(24f, 8f);
                input.textViewport.offsetMax = new Vector2(-24f, -8f);
            }
            if (input.placeholder is TMP_Text hint)
            {
                hint.text = placeholder;
                hint.color = MutedText;
            }
            var layout = field.AddComponent<LayoutElement>();
            layout.preferredHeight = 84;
            return input;
        }
    }
}
