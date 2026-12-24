using System;
using UnityEngine;
using UnityEngine.UI;

namespace GGO
{
    /// <summary>运行时 UGUI 构建工具：统一字体/配色/圆角感/文本/按钮，无外部 UI 资源依赖。</summary>
    public static class GGOUiKit
    {
        public static Font CnFont;
        public static Font NumFont;
        static Sprite rounded;

        // 配色（与战台空调色一致）
        public static readonly Color Ink = new Color(0.035f, 0.06f, 0.085f, 0.94f);
        public static readonly Color InkPanel = new Color(0.045f, 0.08f, 0.115f, 0.9f);
        public static readonly Color Edge = new Color(0.42f, 0.62f, 0.72f, 0.28f);
        public static readonly Color Amber = new Color(1f, 0.78f, 0.42f);
        public static readonly Color Cyan = new Color(0.45f, 0.86f, 0.95f);
        public static readonly Color Text = new Color(0.93f, 0.95f, 0.94f);
        public static readonly Color Dim = new Color(0.66f, 0.75f, 0.79f);
        public static readonly Color Good = new Color(0.5f, 0.94f, 0.7f);
        public static readonly Color Warn = new Color(1f, 0.55f, 0.5f);
        public static readonly Color Chizu = new Color(1f, 0.5f, 0.28f);
        public static readonly Color Baiyasi = new Color(0.68f, 0.55f, 1f);

        public static void Init()
        {
            if (CnFont != null) return;
            try { CnFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "SimSun" }, 36); } catch { }
            if (CnFont == null) CnFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            NumFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        public static Color Hex(string hex, float a = 1f) { ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out var c); c.a = a; return c; }
        public static Color A(Color c, float a) { c.a = a; return c; }

        static Sprite Rounded()
        {
            if (rounded != null) return rounded;
            int n = 24; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false); var px = new Color32[n * n]; float r = 5f;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = Mathf.Max(r - x - 0.5f, 0f) + Mathf.Max(x + 0.5f - (n - r), 0f), dy = Mathf.Max(r - y - 0.5f, 0f) + Mathf.Max(y + 0.5f - (n - r), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy); px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d + 0.5f) * 255f));
            }
            tex.SetPixels32(px); tex.Apply(); tex.wrapMode = TextureWrapMode.Clamp; tex.filterMode = FilterMode.Bilinear;
            rounded = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
            return rounded;
        }

        public static RectTransform Rect(string name, Transform parent, float ax, float ay, float px, float py, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform)); var rt = go.GetComponent<RectTransform>(); rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay); rt.pivot = new Vector2(ax, ay); rt.anchoredPosition = new Vector2(px, py); rt.sizeDelta = new Vector2(w, h); return rt;
        }
        public static RectTransform Stretch(string name, Transform parent, float l, float r, float t, float b)
        {
            var go = new GameObject(name, typeof(RectTransform)); var rt = go.GetComponent<RectTransform>(); rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t); return rt;
        }
        public static Image Img(Transform parent, string name, float ax, float ay, float px, float py, float w, float h, Color c, bool roundedBox = true)
        {
            var rt = Rect(name, parent, ax, ay, px, py, w, h); var img = rt.gameObject.AddComponent<Image>(); img.color = c; img.raycastTarget = false;
            if (roundedBox) { img.sprite = Rounded(); img.type = Image.Type.Sliced; }
            return img;
        }
        public static Image Fill(Transform parent, string name, float l, float r, float t, float b, Color c, bool roundedBox = false)
        {
            var rt = Stretch(name, parent, l, r, t, b); var img = rt.gameObject.AddComponent<Image>(); img.color = c; img.raycastTarget = false;
            if (roundedBox) { img.sprite = Rounded(); img.type = Image.Type.Sliced; } return img;
        }
        public static Text Txt(Transform parent, string name, string text, float ax, float ay, float px, float py, float w, float h, int size, Color c, TextAnchor align = TextAnchor.UpperLeft, FontStyle style = FontStyle.Normal, bool wrap = true)
        {
            var rt = Rect(name, parent, ax, ay, px, py, w, h); var t = rt.gameObject.AddComponent<Text>();
            t.font = CnFont; t.fontSize = size; t.color = c; t.alignment = align; t.fontStyle = style; t.text = text; t.raycastTarget = false; t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.supportRichText = true; t.lineSpacing = 1.05f;
            return t;
        }
        public static Button Btn(Transform parent, string name, string label, float ax, float ay, float px, float py, float w, float h, Action onClick, Color? bg = null, int fontSize = 18, Color? fg = null, bool roundedBox = true)
        {
            var rt = Rect(name, parent, ax, ay, px, py, w, h); var img = rt.gameObject.AddComponent<Image>(); img.color = bg ?? new Color(0.1f, 0.16f, 0.21f, 0.95f); img.raycastTarget = true;
            if (roundedBox) { img.sprite = Rounded(); img.type = Image.Type.Sliced; }
            var b = rt.gameObject.AddComponent<Button>(); b.targetGraphic = img;
            var colors = b.colors; colors.normalColor = Color.white; colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f); colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f); colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.7f); colors.colorMultiplier = 1f; colors.fadeDuration = 0.08f; b.colors = colors;
            if (onClick != null) b.onClick.AddListener(() => onClick());
            var t = Txt(rt, "Label", label, 0.5f, 0.5f, 0f, 0f, w - 12f, h, fontSize, fg ?? Text, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f); t.rectTransform.pivot = new Vector2(0.5f, 0.5f); t.rectTransform.sizeDelta = new Vector2(w - 8f, h);
            return b;
        }
        public static Text LabelOf(Button b) => b.GetComponentInChildren<Text>();
        public static Image Bg(Button b) => b.GetComponent<Image>();
        public static void SetBtn(Button b, bool interactable, Color? bg = null, Color? fg = null)
        {
            b.interactable = interactable; if (bg.HasValue) Bg(b).color = bg.Value; if (fg.HasValue) LabelOf(b).color = fg.Value;
        }
        public static void Bar(Transform parent, string name, float ax, float ay, float px, float py, float w, float h, Color fill, Color? bg, out Image filler)
        {
            var bgImg = Img(parent, name + "_bg", ax, ay, px, py, w, h, bg ?? new Color(0.14f, 0.2f, 0.25f, 0.95f));
            var fillRt = Rect("Fill", bgImg.transform, 0f, 0f, 0f, 0f, w, h); filler = fillRt.gameObject.AddComponent<Image>(); filler.color = fill; filler.sprite = Rounded(); filler.type = Image.Type.Sliced; filler.raycastTarget = false;
            filler.rectTransform.anchorMin = new Vector2(0f, 0f); filler.rectTransform.anchorMax = new Vector2(1f, 1f); filler.rectTransform.offsetMin = Vector2.zero; filler.rectTransform.offsetMax = Vector2.zero;
        }
        public static void SetBar(Image filler, float ratio) { filler.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f); }
    }
}
