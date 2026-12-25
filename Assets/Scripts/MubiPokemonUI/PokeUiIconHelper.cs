using System;
using System.Collections.Generic;
using UnityEngine;
using PokeMaster.UI;
using PokeNRO.UI;

namespace MubiPokemonUI
{
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Cached icon provider (Resources/Pokedex first, crisp anti-aliased procedural badge fallback)
    /// and centralized mutual-exclusive modal locking / 3D camera cleanup coordinator.
    /// Zero per-frame Texture2D allocations.
    /// </summary>
    public static class PokeUiIconHelper
    {
        private static readonly Dictionary<string, Texture2D> _texCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
        private static bool _closingOthers;

        // ==================== MODAL LOCKING & 3D CLEANUP ====================

        public static bool IsAnyPokemonModalOpen()
        {
            return DragonHeraPetUI.IsOpen
                || PokeArena25DController.IsOpen
                || PokeDaiChienEventUI.IsOpen
                || PokeMonDragonHeraBagUI.IsOpen
                || PokeMonPetChestUI.IsOpen
                || EventModalUI.IsAnyOpen
                || PokeMonCharSelectUI.IsOpen
                || PokeNroRuntimeBootstrap.IsPetModalOpen;
        }

        /// <summary>
        /// Mutual-exclusive modal open rule:
        /// Closes all other open Pokémon modals, closes legacy NRO Panel, and sets Main.PauseNroGui = true.
        /// </summary>
        public static void BeginOpenModal(string openingModalKey)
        {
            if (!_closingOthers)
            {
                _closingOthers = true;
                try
                {
                    if (openingModalKey != "DragonHeraPetUI" && DragonHeraPetUI.IsOpen)
                    {
                        var pet = DragonHeraPetUI.Instance ?? UnityEngine.Object.FindObjectOfType<DragonHeraPetUI>();
                        if (pet != null) pet.Close();
                    }
                    if (openingModalKey != "PokeArena25DController" && PokeArena25DController.IsOpen)
                    {
                        PokeArena25DController.CloseArena();
                    }
                    if (openingModalKey != "PokeDaiChienEventUI" && PokeDaiChienEventUI.IsOpen)
                    {
                        PokeDaiChienEventUI.Close();
                    }
                    if (openingModalKey != "PokeMonDragonHeraBagUI" && PokeMonDragonHeraBagUI.IsOpen)
                    {
                        PokeMonDragonHeraBagUI.Close();
                    }
                    if (openingModalKey != "PokeMonPetChestUI" && PokeMonPetChestUI.IsOpen)
                    {
                        PokeMonPetChestUI.Close();
                    }
                    if (openingModalKey != "EventModalUI" && EventModalUI.IsAnyOpen)
                    {
                        var ev = UnityEngine.Object.FindObjectOfType<EventModalUI>();
                        if (ev != null) ev.Hide();
                    }
                    if (openingModalKey != "PokeMonCharSelectUI" && PokeMonCharSelectUI.IsOpen)
                    {
                        PokeMonCharSelectUI.Close();
                    }
                    if (openingModalKey != "PokePet7Tab" && PokeNroRuntimeBootstrap.IsPetModalOpen)
                    {
                        PokeNroRuntimeBootstrap.ClosePetModalStatic();
                    }
                }
                finally
                {
                    _closingOthers = false;
                }
            }

            MubiCommandBridge.CloseLegacyNroPanel();
            Main.PauseNroGui = true;
        }

        /// <summary>
        /// Called when any Pokémon modal closes: if no modal remains open,
        /// restores Main.PauseNroGui = false and ensures all 3D cameras / RenderTextures are shut down.
        /// </summary>
        public static void OnModalClosed()
        {
            if (_closingOthers) return;

            bool anyOpen = IsAnyPokemonModalOpen();
            Main.PauseNroGui = anyOpen;
            if (!anyOpen)
            {
                EnsureAll3DCamerasOff();
            }
        }

        public static void EnsureAll3DCamerasOff()
        {
            if (!DragonHeraPetUI.IsOpen && Pokedex3DStageController.Instance != null)
            {
                Pokedex3DStageController.Instance.SetStageActive(false);
            }
            if (!PokeArena25DController.IsOpen && PokeArena25DController.Instance != null)
            {
                PokeArena25DController.Instance.ForceDisableArenaCamera();
            }
        }

        // ==================== ICON LOADING & CACHING ====================

        public static Texture2D GetIconTexture(string resourcePath, string fallbackKey, Color accent)
        {
            string cacheKey = (resourcePath ?? "") + "|" + fallbackKey + "|" + ColorUtility.ToHtmlStringRGBA(accent);
            if (_texCache.TryGetValue(cacheKey, out var cached) && cached != null)
                return cached;

            Texture2D tex = null;
            if (!string.IsNullOrEmpty(resourcePath))
            {
                tex = Resources.Load<Texture2D>(resourcePath);
            }
            if (tex == null)
            {
                tex = GenerateProceduralBadge(fallbackKey, accent);
            }
            _texCache[cacheKey] = tex;
            return tex;
        }

        public static Sprite GetIconSprite(string resourcePath, string fallbackKey, Color accent)
        {
            string cacheKey = (resourcePath ?? "") + "|" + fallbackKey + "|" + ColorUtility.ToHtmlStringRGBA(accent);
            if (_spriteCache.TryGetValue(cacheKey, out var cached) && cached != null)
                return cached;

            Texture2D tex = GetIconTexture(resourcePath, fallbackKey, accent);
            if (tex == null) return null;
            Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            _spriteCache[cacheKey] = sp;
            return sp;
        }

        public static Texture2D GetElementIcon(string elementCode)
        {
            if (string.IsNullOrEmpty(elementCode)) elementCode = "ENormal";
            return GetIconTexture("Pokedex/UI/pdx_ele_" + elementCode, "star", new Color(0.30f, 0.80f, 1f, 1f));
        }

        public static Sprite GetElementSprite(string elementCode)
        {
            if (string.IsNullOrEmpty(elementCode)) elementCode = "ENormal";
            return GetIconSprite("Pokedex/UI/pdx_ele_" + elementCode, "star", new Color(0.30f, 0.80f, 1f, 1f));
        }

        /// <summary>
        /// Generates a crisp 64x64 circular/rounded badge icon texture once and caches it.
        /// </summary>
        public static Texture2D GenerateProceduralBadge(string kind, Color accent)
        {
            const int S = 64;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.hideFlags = HideFlags.HideAndDontSave;

            Color bgDark = new Color(accent.r * 0.28f, accent.g * 0.28f, accent.b * 0.28f, 0.96f);
            Color rimLight = Color.Lerp(accent, Color.white, 0.45f);
            Color gold = new Color(1f, 0.86f, 0.25f, 1f);
            Color white = Color.white;
            Color clear = new Color(0f, 0f, 0f, 0f);

            float half = (S - 1) * 0.5f;
            float outerR = 29.5f;
            float innerR = 25.5f;

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float nx = (x - half) / half; // -1..1
                    float ny = (y - half) / half; // -1..1 (bottom=-1, top=+1)
                    float dist = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half));

                    if (dist > outerR + 1f)
                    {
                        tex.SetPixel(x, y, clear);
                        continue;
                    }

                    // Smooth badge circle + glowing rim
                    float alpha = Mathf.Clamp01(outerR + 0.8f - dist);
                    Color px;
                    if (dist >= innerR)
                    {
                        float rimT = Mathf.Clamp01((dist - innerR) / (outerR - innerR));
                        px = Color.Lerp(accent, rimLight, 1f - rimT);
                    }
                    else
                    {
                        float sheen = Mathf.Clamp01((ny + 0.4f) * 0.5f);
                        px = Color.Lerp(bgDark, accent * 0.65f, sheen);
                    }
                    px.a *= alpha;

                    // Draw crisp vector glyph inside badge
                    Color? glyph = EvalGlyph(kind, nx, ny, accent, gold, white);
                    if (glyph.HasValue && glyph.Value.a > 0.01f)
                    {
                        float ga = glyph.Value.a * alpha;
                        px = Color.Lerp(px, glyph.Value, ga);
                        px.a = Mathf.Max(px.a, ga);
                    }

                    tex.SetPixel(x, y, px);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Color? EvalGlyph(string kind, float x, float y, Color accent, Color gold, Color white)
        {
            float r = Mathf.Sqrt(x * x + y * y);
            switch ((kind ?? "").ToLowerInvariant())
            {
                case "pokeball":
                    if (r <= 0.62f)
                    {
                        if (r <= 0.16f) return white;
                        if (r <= 0.24f) return new Color(0.10f, 0.12f, 0.18f, 1f);
                        if (Mathf.Abs(y) <= 0.075f) return new Color(0.10f, 0.12f, 0.18f, 1f);
                        if (y > 0f) return new Color(0.95f, 0.22f, 0.24f, 1f);
                        return new Color(0.95f, 0.96f, 0.98f, 1f);
                    }
                    return null;

                case "egg":
                {
                    // Egg oval narrower at top
                    float ex = x / (0.48f - y * 0.11f);
                    float ey = y / 0.62f;
                    float er = ex * ex + ey * ey;
                    if (er <= 1f)
                    {
                        // Decorative spots
                        float s1 = (x + 0.16f) * (x + 0.16f) + (y - 0.14f) * (y - 0.14f);
                        float s2 = (x - 0.17f) * (x - 0.17f) + (y + 0.10f) * (y + 0.10f);
                        float s3 = (x + 0.04f) * (x + 0.04f) + (y + 0.28f) * (y + 0.28f);
                        if (s1 < 0.022f || s2 < 0.026f || s3 < 0.016f)
                            return Color.Lerp(accent, gold, 0.35f);
                        // Glossy shell highlight
                        float hl = (x + 0.14f) * (x + 0.14f) + (y - 0.32f) * (y - 0.32f);
                        if (hl < 0.014f) return white;
                        return Color.Lerp(new Color(0.98f, 0.97f, 0.92f, 1f), accent, 0.18f);
                    }
                    return null;
                }

                case "swords":
                {
                    // Crossed blades X
                    float d1 = Mathf.Abs(x - y);
                    float d2 = Mathf.Abs(x + y);
                    bool inBox = Mathf.Abs(x) <= 0.54f && Mathf.Abs(y) <= 0.54f;
                    if (inBox && (d1 <= 0.10f || d2 <= 0.10f))
                    {
                        if (y < -0.26f) return gold; // Hilts
                        return white; // Blades
                    }
                    // Crossguards
                    if (Mathf.Abs(y + 0.24f) <= 0.06f && Mathf.Abs(x) <= 0.44f && (Mathf.Abs(x - 0.24f) < 0.20f || Mathf.Abs(x + 0.24f) < 0.20f))
                        return gold;
                    return null;
                }

                case "gift":
                {
                    // Gift box + ribbon + bow
                    if (Mathf.Abs(x) <= 0.48f && y >= -0.50f && y <= 0.24f)
                    {
                        if (Mathf.Abs(x) <= 0.09f || Mathf.Abs(y - 0.04f) <= 0.07f)
                            return gold;
                        return new Color(0.96f, 0.28f, 0.36f, 1f);
                    }
                    // Bow loops on top
                    float b1 = (x + 0.18f) * (x + 0.18f) + (y - 0.36f) * (y - 0.36f);
                    float b2 = (x - 0.18f) * (x - 0.18f) + (y - 0.36f) * (y - 0.36f);
                    if (b1 < 0.028f || b2 < 0.028f) return gold;
                    return null;
                }

                case "bag":
                {
                    // Backpack body
                    if (Mathf.Abs(x) <= 0.46f && y >= -0.50f && y <= 0.26f)
                    {
                        // Top flap
                        if (y >= 0.04f && y <= 0.26f)
                            return Color.Lerp(accent, white, 0.32f);
                        // Buckle
                        if (Mathf.Abs(x) <= 0.11f && y >= -0.08f && y <= 0.08f)
                            return gold;
                        // Front pocket
                        if (Mathf.Abs(x) <= 0.30f && y >= -0.40f && y <= -0.14f)
                            return Color.Lerp(accent, new Color(0.08f, 0.16f, 0.30f, 1f), 0.35f);
                        return new Color(0.95f, 0.96f, 0.99f, 1f);
                    }
                    // Handle arc
                    float hr = Mathf.Sqrt(x * x + (y - 0.26f) * (y - 0.26f));
                    if (y >= 0.24f && hr >= 0.16f && hr <= 0.28f)
                        return gold;
                    return null;
                }

                case "evolve":
                {
                    // Upward evolution arrow + sparkles
                    if (y >= -0.48f && y <= 0.10f && Mathf.Abs(x) <= 0.15f)
                        return white;
                    if (y >= 0.04f && y <= 0.52f && Mathf.Abs(x) <= (0.52f - y) * 0.95f)
                        return gold;
                    return null;
                }

                case "breakthrough":
                case "star":
                {
                    // 4-point radiant star
                    float sx = Mathf.Abs(x);
                    float sy = Mathf.Abs(y);
                    if (sx + sy <= 0.56f && (sx * sy <= 0.032f || (sx < 0.22f && sy < 0.22f)))
                        return gold;
                    return null;
                }

                case "calendar":
                {
                    if (Mathf.Abs(x) <= 0.46f && y >= -0.46f && y <= 0.42f)
                    {
                        if (y >= 0.20f) return new Color(0.95f, 0.30f, 0.32f, 1f);
                        if (Mathf.Abs(x) <= 0.36f && y >= -0.36f && y <= 0.12f)
                        {
                            // Checkmark inside calendar
                            bool ck1 = x >= -0.22f && x <= -0.02f && Mathf.Abs((y + 0.16f) + (x + 0.02f)) < 0.08f;
                            bool ck2 = x >= -0.04f && x <= 0.24f && Mathf.Abs((y + 0.16f) - (x + 0.02f)) < 0.08f;
                            if (ck1 || ck2) return new Color(0.10f, 0.72f, 0.36f, 1f);
                            return white;
                        }
                    }
                    return null;
                }

                case "clock":
                {
                    if (r <= 0.54f && r >= 0.42f) return gold;
                    if (r < 0.42f)
                    {
                        if ((Mathf.Abs(x) <= 0.05f && y >= 0f && y <= 0.30f) || (Mathf.Abs(y) <= 0.05f && x >= 0f && x <= 0.24f))
                            return new Color(0.08f, 0.14f, 0.26f, 1f);
                        return white;
                    }
                    return null;
                }

                case "quest":
                {
                    if (Mathf.Abs(x) <= 0.40f && y >= -0.48f && y <= 0.48f)
                    {
                        bool line = Mathf.Abs(x) <= 0.26f && (Mathf.Abs(y - 0.22f) < 0.045f || Mathf.Abs(y) < 0.045f || Mathf.Abs(y + 0.22f) < 0.045f);
                        if (line) return accent;
                        return new Color(0.98f, 0.95f, 0.84f, 1f);
                    }
                    return null;
                }

                case "equip":
                {
                    // Shield silhouette
                    if (y >= -0.50f && y <= 0.46f)
                    {
                        float maxW = y >= 0f ? 0.44f : 0.44f * Mathf.Clamp01((y + 0.52f) / 0.52f);
                        if (Mathf.Abs(x) <= maxW)
                        {
                            if (Mathf.Abs(x) <= 0.08f || Mathf.Abs(y - 0.10f) <= 0.08f) return gold;
                            return white;
                        }
                    }
                    return null;
                }

                case "shard":
                {
                    // Diamond crystal
                    if (Mathf.Abs(x) * 1.35f + Mathf.Abs(y) <= 0.58f)
                    {
                        return x < 0f ? white : Color.Lerp(accent, white, 0.45f);
                    }
                    return null;
                }

                case "potion":
                {
                    // Flask bulb + neck
                    float br = Mathf.Sqrt(x * x + (y + 0.16f) * (y + 0.16f));
                    if (br <= 0.36f)
                        return y < -0.10f ? Color.Lerp(accent, white, 0.25f) : white;
                    if (Mathf.Abs(x) <= 0.12f && y >= 0.12f && y <= 0.44f)
                        return white;
                    if (Mathf.Abs(x) <= 0.18f && y >= 0.40f && y <= 0.50f)
                        return gold;
                    return null;
                }

                case "all":
                {
                    bool qx = Mathf.Abs(x) >= 0.08f && Mathf.Abs(x) <= 0.42f;
                    bool qy = Mathf.Abs(y) >= 0.08f && Mathf.Abs(y) <= 0.42f;
                    if (qx && qy) return white;
                    return null;
                }

                case "close":
                {
                    float d1 = Mathf.Abs(x - y);
                    float d2 = Mathf.Abs(x + y);
                    if (Mathf.Abs(x) <= 0.42f && Mathf.Abs(y) <= 0.42f && (d1 <= 0.13f || d2 <= 0.13f))
                        return white;
                    return null;
                }

                default:
                    if (r <= 0.42f) return gold;
                    return null;
            }
        }
    }
}
