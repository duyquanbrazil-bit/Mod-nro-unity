using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Dragon Hera-inspired dark obsidian + gold + cyan palette and procedural rounded sprites.
    /// Zero external textures required — works immediately in any Unity 2022.3 project.
    /// </summary>
    public static class MubiTheme
    {
        public static readonly Color BgOverlay    = new Color(0.03f, 0.05f, 0.10f, 0.78f);
        public static readonly Color PanelBg      = new Color(0.07f, 0.10f, 0.18f, 0.96f);
        public static readonly Color CardBg       = new Color(0.11f, 0.16f, 0.27f, 0.96f);
        public static readonly Color CardHighlight= new Color(0.16f, 0.23f, 0.38f, 1.00f);
        public static readonly Color Gold         = new Color(0.98f, 0.78f, 0.24f, 1.00f);
        public static readonly Color GoldDark     = new Color(0.68f, 0.48f, 0.10f, 1.00f);
        public static readonly Color Cyan         = new Color(0.18f, 0.82f, 0.96f, 1.00f);
        public static readonly Color Purple       = new Color(0.66f, 0.35f, 0.98f, 1.00f);
        public static readonly Color Crimson      = new Color(0.92f, 0.26f, 0.36f, 1.00f);
        public static readonly Color Emerald      = new Color(0.18f, 0.80f, 0.48f, 1.00f);
        public static readonly Color TextMain     = new Color(0.96f, 0.97f, 1.00f, 1.00f);
        public static readonly Color TextSub      = new Color(0.68f, 0.76f, 0.88f, 1.00f);

        public static readonly Color[] EvoTierColors = new[]
        {
            new Color(0.55f, 0.65f, 0.78f, 1f), // 1. Thường
            new Color(0.18f, 0.82f, 0.96f, 1f), // 2. Mega
            new Color(0.95f, 0.32f, 0.26f, 1f), // 3. Bá Chủ
            new Color(0.72f, 0.34f, 1.00f, 1f), // 4. Cộng Hưởng
            new Color(1.00f, 0.80f, 0.20f, 1f)  // 5. Cực Đại
        };

        private static Sprite _roundedSprite;
        private static Font _defaultFont;

        public static Font DefaultFont
        {
            get
            {
                if (_defaultFont == null)
                {
                    _defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (_defaultFont == null)
                        _defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
                return _defaultFont;
            }
        }

        public static Sprite RoundedSprite
        {
            get
            {
                if (_roundedSprite != null) return _roundedSprite;
                const int size = 32;
                const int radius = 8;
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                Color32 white = new Color32(255, 255, 255, 255);
                Color32 clear = new Color32(255, 255, 255, 0);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        int dx = x < radius ? radius - x : (x >= size - radius ? x - (size - radius - 1) : 0);
                        int dy = y < radius ? radius - y : (y >= size - radius ? y - (size - radius - 1) : 0);
                        bool inside = (dx * dx + dy * dy) <= (radius * radius);
                        tex.SetPixel(x, y, inside ? white : clear);
                    }
                }
                tex.Apply();
                _roundedSprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, size, size),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect,
                    new Vector4(radius, radius, radius, radius)
                );
                return _roundedSprite;
            }
        }

        public static Image CreateBox(Transform parent, string name, Color color, Color? outlineColor = null, float outlinePx = 1.5f)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.sprite = RoundedSprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            if (outlineColor.HasValue)
            {
                Outline ol = go.AddComponent<Outline>();
                ol.effectColor = outlineColor.Value;
                ol.effectDistance = new Vector2(outlinePx, -outlinePx);
            }
            return img;
        }

        public static Text CreateLabel(Transform parent, string name, string text, int fontSize, Color color,
            TextAnchor align = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text t = go.GetComponent<Text>();
            t.font = DefaultFont;
            t.text = text;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color bgColor, Color textColor,
            int fontSize, UnityEngine.Events.UnityAction onClick, Color? border = null)
        {
            Image bg = CreateBox(parent, name, bgColor, border ?? GoldDark, 1.5f);
            Button btn = bg.gameObject.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            btn.colors = cb;
            btn.onClick.AddListener(onClick);

            Text t = CreateLabel(bg.transform, "Label", label, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform trt = t.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(6, 4);
            trt.offsetMax = new Vector2(-6, -4);
            return btn;
        }
    }
}
