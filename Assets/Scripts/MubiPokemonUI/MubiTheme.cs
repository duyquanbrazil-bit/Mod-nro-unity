using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Unified Royal Sapphire & Brushed Gold AAA Visual Design System for MUBI Pokémon 3D.
    /// Shared across ALL modals (Pet 7-Tab, Gacha Egg Hatching, Bag & Chest, Events/Recharge, 3v3 Arena)
    /// for 100% visual cohesion — includes procedural 9-slice glossy bevel sprites and a clean,
    /// zero-clutter procedural Cosmic Hologram Pedestal backdrop.
    /// </summary>
    public static class MubiTheme
    {
        // === UNIFIED ROYAL SAPPHIRE & GOLD PALETTE ===
        public static readonly Color BgOverlay      = new Color(0.02f, 0.04f, 0.09f, 0.86f);
        public static readonly Color ShellBg        = new Color(0.04f, 0.09f, 0.19f, 0.99f);
        public static readonly Color HeaderBg       = new Color(0.06f, 0.15f, 0.30f, 1.00f);
        public static readonly Color PanelBg        = new Color(0.05f, 0.11f, 0.22f, 0.98f);
        public static readonly Color CardBg         = new Color(0.08f, 0.16f, 0.30f, 0.96f);
        public static readonly Color CardHighlight  = new Color(0.14f, 0.28f, 0.50f, 1.00f);

        public static readonly Color Gold           = new Color(0.98f, 0.80f, 0.28f, 1.00f);
        public static readonly Color GoldDark       = new Color(0.72f, 0.52f, 0.14f, 0.85f);
        public static readonly Color GoldBorder     = new Color(0.86f, 0.68f, 0.26f, 0.72f);
        public static readonly Color SapphireBorder = new Color(0.26f, 0.66f, 0.96f, 0.48f);

        public static readonly Color Cyan           = new Color(0.22f, 0.82f, 0.98f, 1.00f);
        public static readonly Color Purple         = new Color(0.58f, 0.32f, 0.88f, 1.00f);
        public static readonly Color Crimson        = new Color(0.82f, 0.22f, 0.30f, 1.00f);
        public static readonly Color Emerald        = new Color(0.15f, 0.64f, 0.40f, 1.00f);
        public static readonly Color TextMain       = new Color(0.96f, 0.97f, 1.00f, 1.00f);
        public static readonly Color TextSub        = new Color(0.68f, 0.78f, 0.90f, 1.00f);

        // Refined AAA Glossy Button Tints (harmonious, never harsh neon)
        public static readonly Color BtnGold        = new Color(0.88f, 0.58f, 0.12f, 1.00f);
        public static readonly Color BtnSapphire    = new Color(0.15f, 0.44f, 0.78f, 1.00f);
        public static readonly Color BtnEmerald     = new Color(0.13f, 0.58f, 0.36f, 1.00f);
        public static readonly Color BtnPurple      = new Color(0.50f, 0.26f, 0.76f, 1.00f);
        public static readonly Color BtnCrimson     = new Color(0.78f, 0.22f, 0.30f, 1.00f);
        public static readonly Color BtnSlate       = new Color(0.14f, 0.22f, 0.36f, 1.00f);

        public static readonly Color[] EvoTierColors = new[]
        {
            new Color(0.58f, 0.68f, 0.80f, 1f), // 1. Thường
            new Color(0.20f, 0.80f, 0.96f, 1f), // 2. Mega
            new Color(0.94f, 0.36f, 0.26f, 1f), // 3. Bá Chủ
            new Color(0.74f, 0.36f, 0.98f, 1f), // 4. Cộng Hưởng
            new Color(1.00f, 0.82f, 0.22f, 1f)  // 5. Cực Đại
        };

        private static Sprite _roundedSprite;
        private static Sprite _glossySprite;
        private static Font _defaultFont;
        private static readonly Dictionary<int, Texture2D> _stageBgCache = new Dictionary<int, Texture2D>();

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
                        float dx = x < radius ? radius - x : (x >= size - radius ? x - (size - radius - 1) : 0f);
                        float dy = y < radius ? radius - y : (y >= size - radius ? y - (size - radius - 1) : 0f);
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        if (dist <= radius - 0.5f) tex.SetPixel(x, y, white);
                        else if (dist <= radius + 0.5f)
                        {
                            byte a = (byte)Mathf.RoundToInt(Mathf.Clamp01(radius + 0.5f - dist) * 255f);
                            tex.SetPixel(x, y, new Color32(255, 255, 255, a));
                        }
                        else tex.SetPixel(x, y, clear);
                    }
                }
                tex.Apply();
                _roundedSprite = Sprite.Create(
                    tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                    SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius)
                );
                return _roundedSprite;
            }
        }

        /// <summary>
        /// Procedural 9-slice glossy beveled AAA button sprite (top glass sheen + subtle vertical shade + crisp metallic rim).
        /// </summary>
        public static Sprite GlossySprite
        {
            get
            {
                if (_glossySprite != null) return _glossySprite;
                const int size = 64;
                const int radius = 11;
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                for (int y = 0; y < size; y++)
                {
                    float ny = y / (float)(size - 1); // 0 bottom -> 1 top
                    for (int x = 0; x < size; x++)
                    {
                        float dx = x < radius ? radius - x : (x >= size - radius ? x - (size - radius - 1) : 0f);
                        float dy = y < radius ? radius - y : (y >= size - radius ? y - (size - radius - 1) : 0f);
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        float alpha = Mathf.Clamp01(radius + 0.6f - dist);
                        if (alpha <= 0.001f)
                        {
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0f));
                            continue;
                        }

                        // Vertical satin gradient + subtle upper specular band
                        float lum = Mathf.Lerp(0.76f, 1.05f, ny);
                        if (ny > 0.54f) lum += Mathf.Lerp(0.02f, 0.14f, (ny - 0.54f) / 0.46f);

                        // Crisp inner rim highlight near edges
                        float edgeDist = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
                        if (dist > radius - 1.8f || edgeDist < 1.8f)
                            lum = ny > 0.45f ? 1.22f : 0.62f;

                        lum = Mathf.Clamp(lum, 0.55f, 1.25f);
                        tex.SetPixel(x, y, new Color(lum, lum, lum, alpha));
                    }
                }
                tex.Apply();
                _glossySprite = Sprite.Create(
                    tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                    SpriteMeshType.FullRect, new Vector4(radius + 2, radius + 2, radius + 2, radius + 2)
                );
                return _glossySprite;
            }
        }

        private static Texture2D _bakedStageTex;
        private static bool _bakedStageChecked;

        /// <summary>
        /// Returns our custom 768x768 AAA Cosmic Hologram Pedestal artwork (zero clutter, zero fake UI icons),
        /// falling back to a procedural stage if the asset is unavailable.
        /// </summary>
        public static Texture2D GetCleanHologramStage(Color accent)
        {
            if (!_bakedStageChecked)
            {
                _bakedStageChecked = true;
                _bakedStageTex = Resources.Load<Texture2D>("UI/mubi_hologram_stage");
            }
            if (_bakedStageTex != null) return _bakedStageTex;

            int key = (Mathf.RoundToInt(accent.r * 10f) << 8)
                    | (Mathf.RoundToInt(accent.g * 10f) << 4)
                    | Mathf.RoundToInt(accent.b * 10f);
            if (_stageBgCache.TryGetValue(key, out var cached) && cached != null)
                return cached;

            const int W = 384;
            const int H = 384;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color deepSpace = new Color(0.020f, 0.052f, 0.118f, 1f);
            Color midSapphire = new Color(0.055f, 0.145f, 0.295f, 1f);
            Color pedGlow = Color.Lerp(new Color(0.18f, 0.78f, 1.00f, 1f), accent, 0.52f);

            var pixels = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                float ny = y / (float)(H - 1); // 0 bottom, 1 top
                for (int x = 0; x < W; x++)
                {
                    float nx = x / (float)(W - 1);
                    float dx = nx - 0.5f;

                    // 1. Deep sapphire cosmic backdrop with soft central spotlight
                    float spotD = Mathf.Sqrt(dx * dx * 1.55f + (ny - 0.52f) * (ny - 0.52f));
                    float spot = Mathf.Clamp01(1f - spotD * 1.45f);
                    Color c = Color.Lerp(deepSpace, midSapphire, spot * spot);
                    c += pedGlow * (Mathf.Pow(spot, 3.2f) * 0.14f);

                    // 2. Subtle sci-fi horizontal scan/grid lines in upper aura (very clean & tasteful)
                    if (ny > 0.24f)
                    {
                        float gx = Mathf.Abs(Mathf.Sin(nx * Mathf.PI * 14f));
                        float gy = Mathf.Abs(Mathf.Sin(ny * Mathf.PI * 14f));
                        float gridMask = (gx < 0.045f || gy < 0.045f) ? 1f : 0f;
                        float fade = Mathf.Clamp01(1f - spotD * 1.6f) * Mathf.Clamp01((ny - 0.24f) * 3f);
                        c += pedGlow * (gridMask * fade * 0.055f);
                    }

                    // 3. Soft vertical hologram beam rising from pedestal
                    if (ny >= 0.16f && ny <= 0.82f)
                    {
                        float beamW = Mathf.Lerp(0.32f, 0.44f, (ny - 0.16f) / 0.66f);
                        float bx = Mathf.Clamp01(1f - Mathf.Abs(dx) / beamW);
                        float by = Mathf.Pow(1f - (ny - 0.16f) / 0.66f, 1.6f);
                        c += pedGlow * (bx * bx * by * 0.16f);
                    }

                    // 4. Crisp elliptical Hologram Pedestal at y = 0.185
                    float py = (ny - 0.185f) / 0.088f;
                    float px = dx / 0.385f;
                    float rEll = Mathf.Sqrt(px * px + py * py);
                    if (rEll <= 1.25f)
                    {
                        // Inner metallic dark pad
                        if (rEll <= 0.96f)
                        {
                            float padFill = Mathf.Clamp01(1f - rEll * 0.65f);
                            c = Color.Lerp(c, new Color(0.05f, 0.18f, 0.34f, 1f), 0.72f);
                            c += pedGlow * (padFill * 0.22f);
                        }
                        // Outer bright glowing hologram rim
                        float ring1 = Mathf.Exp(-Mathf.Pow((rEll - 0.96f) / 0.045f, 2f));
                        // Middle concentric tech ring
                        float ring2 = Mathf.Exp(-Mathf.Pow((rEll - 0.66f) / 0.032f, 2f));
                        // Inner core ring
                        float ring3 = Mathf.Exp(-Mathf.Pow((rEll - 0.34f) / 0.035f, 2f));
                        // Soft ambient halo beneath pedestal
                        float halo = Mathf.Exp(-Mathf.Pow((rEll - 1.02f) / 0.18f, 2f));

                        c += pedGlow * (ring1 * 0.95f + ring2 * 0.55f + ring3 * 0.38f + halo * 0.22f);
                        c += Color.white * (ring1 * 0.35f);
                    }

                    // 5. Subtle dark vignette at borders so stage melts seamlessly into shell
                    float vig = Mathf.Clamp01(Mathf.Sqrt(dx * dx * 2.2f + (ny - 0.5f) * (ny - 0.5f) * 2.0f) - 0.58f);
                    c = Color.Lerp(c, new Color(0.015f, 0.038f, 0.085f, 1f), vig * 0.75f);

                    c.a = 1f;
                    pixels[y * W + x] = (Color32)c;
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            _stageBgCache[key] = tex;
            return tex;
        }

        public static Image CreateBox(Transform parent, string name, Color color, Color? outlineColor = null, float outlinePx = 1.5f)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.sprite = RoundedSprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            if (outlineColor.HasValue && outlinePx > 0.05f)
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
            t.raycastTarget = false;
            return t;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color bgColor, Color textColor,
            int fontSize, UnityEngine.Events.UnityAction onClick, Color? border = null)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Image bg = go.GetComponent<Image>();
            bg.sprite = GlossySprite;
            bg.type = Image.Type.Sliced;
            bg.color = bgColor;

            if (border.HasValue)
            {
                Outline ol = go.AddComponent<Outline>();
                ol.effectColor = border.Value;
                ol.effectDistance = new Vector2(1.2f, -1.2f);
            }

            Button btn = go.GetComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            cb.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            btn.colors = cb;
            btn.onClick.AddListener(onClick);

            Text t = CreateLabel(bg.transform, "Label", label, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            RectTransform trt = t.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(6, 3);
            trt.offsetMax = new Vector2(-6, -3);
            return btn;
        }
    }
}
