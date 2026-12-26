using System;
using UnityEngine;
using PokeMaster.UI;

namespace MubiPokemonUI
{
    /// <summary>
    /// Dragon Hera-style floating borderless emblem Dock drawn cleanly inside OnGUI().
    /// - Auto-bootstraps all Pokémon controllers via RuntimeInitializeOnLoadMethod.
    /// - Pure floating game emblems (NO square boxes, NO harsh rectangular borders) with
    ///   soft radial glow & dark-outlined labels matching Dragon Hera's top-right HUD.
    /// - Zero Texture2D allocation inside OnGUI(); all icons & glow textures cached once in Awake().
    /// </summary>
    public class PokeOnGuiDock : MonoBehaviour
    {
        public static PokeOnGuiDock Instance { get; private set; }

        private struct DockButtonDef
        {
            public string label;
            public string resIconPath;
            public string fallbackKind;
            public Color accentColor;
            public Action onClick;
        }

        private DockButtonDef[] _buttons;
        private Texture2D[] _cachedIcons;
        private Texture2D[] _cachedEmblemDiscs;
        private GUIStyle _labelStyle;
        private GUIStyle _labelShadowStyle;
        private bool _stylesReady;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrapPokemonSystems()
        {
            if (Instance != null) return;
            var existing = FindObjectOfType<PokeOnGuiDock>();
            if (existing != null) { Instance = existing; return; }

            var host = new GameObject("PokeNRO_OnGuiDock_Host");
            DontDestroyOnLoad(host);
            Instance = host.AddComponent<PokeOnGuiDock>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            EnsureAllControllers();
            InitDockButtonsAndCacheIcons();
        }

        private void EnsureAllControllers()
        {
            EnsureController<MubiBackgroundOverrider>("MubiBackgroundOverrider");
            EnsureController<MubiMusicManager>("MubiMusicManager");
            EnsureController<MubiSkillVFXManager>("MubiSkillVFXManager");
            EnsureController<DragonHeraPetUI>("DragonHeraPetUI_Host");
            EnsureController<PokeSkillVfx3DRuntime>("PokeSkillVfx3D_Runtime");

            var stage = EnsureController<Pokedex3DStageController>("Mubi_CosmicPokedex3DStage");
            if (stage != null) stage.SetStageActive(false);

            EnsureController<PokeMonPetChestUI>("PokeMonPetChestUI_Host");
            EnsureController<PokeMonDragonHeraBagUI>("PokeMonDragonHeraBagUI_Host");
            EnsureController<PokeArena25DController>("PokeArena25D_Controller");
            EnsureController<PokeDaiChienEventUI>("PokeDaiChienEventUI_Host");
            EnsureController<PokeMonHeroFusion3DController>("PokeMonHeroFusion3D_Host");
        }

        private static T EnsureController<T>(string objName) where T : MonoBehaviour
        {
            var existing = FindObjectOfType<T>();
            if (existing != null) return existing;
            var go = new GameObject(objName);
            DontDestroyOnLoad(go);
            return go.AddComponent<T>();
        }

        private void InitDockButtonsAndCacheIcons()
        {
            _buttons = new DockButtonDef[]
            {
                new DockButtonDef { label = "Pet 7-Tab",  resIconPath = "Pokedex/UI/pdx_btn_pokeball_gold", fallbackKind = "pokeball", accentColor = new Color(0.16f, 0.62f, 0.98f), onClick = () => OpenPet7Tab(0) },
                new DockButtonDef { label = "Trứng Pet",  resIconPath = "Pokedex/UI/pdx_badge_synergy",     fallbackKind = "egg",      accentColor = new Color(0.96f, 0.56f, 0.14f), onClick = OpenPetChest },
                new DockButtonDef { label = "Đấu 3v3",    resIconPath = "Pokedex/BagIcons/item_25",         fallbackKind = "swords",   accentColor = new Color(0.92f, 0.24f, 0.36f), onClick = OpenArena3v3 },
                new DockButtonDef { label = "Sự Kiện",    resIconPath = "Pokedex/BagIcons/item_30",         fallbackKind = "gift",     accentColor = new Color(0.76f, 0.32f, 0.96f), onClick = OpenEvents },
                new DockButtonDef { label = "Hành Trang", resIconPath = "Pokedex/BagIcons/item_01",         fallbackKind = "bag",      accentColor = new Color(0.18f, 0.78f, 0.44f), onClick = OpenBag },
                new DockButtonDef { label = "Theo Phụ",   resIconPath = "Pokedex/UI/pdx_badge_overlord",    fallbackKind = "star",     accentColor = new Color(1.00f, 0.80f, 0.16f), onClick = ToggleCompanionQuick }
            };

            _cachedIcons = new Texture2D[_buttons.Length];
            _cachedEmblemDiscs = new Texture2D[_buttons.Length];
            for (int i = 0; i < _buttons.Length; i++)
            {
                _cachedIcons[i] = PokeUiIconHelper.GetIconTexture(_buttons[i].resIconPath, _buttons[i].fallbackKind, _buttons[i].accentColor);
                _cachedEmblemDiscs[i] = BuildGlossyCircleEmblem(64, _buttons[i].accentColor);
            }
        }

        /// <summary>
        /// Builds a soft, glossy Dragon Hera-style circular emblem backing (zero hard square border!).
        /// Cached once in Awake().
        /// </summary>
        private static Texture2D BuildGlossyCircleEmblem(int sz, Color accent)
        {
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f;
            Color darkCore = new Color(0.05f, 0.11f, 0.24f, 0.84f);
            Color topGloss = Color.Lerp(accent, Color.white, 0.45f);

            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - c) / c;
                    float dy = (y - c) / c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 1.0f) { px[y * sz + x] = Color.clear; continue; }

                    // Soft outer drop shadow + subtle glowing rim, NO thick harsh ring
                    if (r > 0.88f)
                    {
                        float a = Mathf.Clamp01((1.0f - r) / 0.12f) * 0.35f;
                        px[y * sz + x] = new Color(0f, 0f, 0f, a);
                        continue;
                    }

                    float tGrad = Mathf.Clamp01((dy + 0.88f) / 1.76f);
                    Color col = Color.Lerp(darkCore, Color.Lerp(darkCore, accent, 0.55f), tGrad);

                    // Top crescent specular highlight like Dragon Hera circular emblems
                    float spec = Mathf.Exp(-Mathf.Pow((dy - 0.42f) * 3.8f, 2f)) * Mathf.Clamp01(1f - Mathf.Abs(dx) * 1.15f);
                    col = Color.Lerp(col, topGloss, spec * 0.38f);
                    col.a = 0.88f;
                    px[y * sz + x] = col;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        private void EnsureGuiStyles()
        {
            if (_stylesReady) return;
            _stylesReady = true;
            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
            _labelStyle.normal.textColor = Color.white;

            _labelShadowStyle = new GUIStyle(_labelStyle);
            _labelShadowStyle.normal.textColor = new Color(0f, 0f, 0f, 0.92f);
        }

        private void Update()
        {
            bool anyOpen = PokeUiIconHelper.IsAnyPokemonModalOpen();
            if (Main.PauseNroGui && !anyOpen)
                Main.PauseNroGui = false;
        }

        private void OnGUI()
        {
            if (Main.PauseNroGui) return;
            if (!MubiCommandBridge.ShouldShowHud()) return;
            if (PokeUiIconHelper.IsAnyPokemonModalOpen()) return;
            if (_buttons == null || _buttons.Length == 0) return;

            EnsureGuiStyles();

            float scale = Mathf.Clamp(Screen.height / 720f, 0.72f, 2.2f);
            float itemSize = 54f * scale;
            float spacing = 10f * scale;
            float marginRight = 14f * scale;
            float marginTop = 10f * scale;
            float labelH = 18f * scale;

            int count = _buttons.Length;
            float totalW = count * itemSize + (count - 1) * spacing;
            float startX = Screen.width - totalW - marginRight;

            _labelStyle.fontSize = Mathf.Max(10, Mathf.RoundToInt(11.5f * scale));
            _labelShadowStyle.fontSize = _labelStyle.fontSize;

            for (int i = 0; i < count; i++)
            {
                float bx = startX + i * (itemSize + spacing);
                float by = marginTop;
                Rect hitRect = new Rect(bx, by, itemSize, itemSize + labelH);
                Rect discRect = new Rect(bx, by, itemSize, itemSize);

                // Floating glossy circular emblem (NO square box!)
                if (_cachedEmblemDiscs[i] != null)
                    GUI.DrawTexture(discRect, _cachedEmblemDiscs[i], ScaleMode.ScaleToFit, true);

                // Crisp borderless game icon inside emblem
                if (_cachedIcons[i] != null)
                {
                    float pad = itemSize * 0.14f;
                    Rect iconRect = new Rect(bx + pad, by + pad, itemSize - pad * 2f, itemSize - pad * 2f);
                    GUI.DrawTexture(iconRect, _cachedIcons[i], ScaleMode.ScaleToFit, true);
                }

                // Dragon Hera crisp dark-outlined floating text below icon
                string lbl = (i == 5)
                    ? (PokePetProgressStore.IsCompanionFollowing ? "Theo: BẬT" : "Theo: TẮT")
                    : _buttons[i].label;
                Rect lblRect = new Rect(bx - 10f * scale, by + itemSize - 2f * scale, itemSize + 20f * scale, labelH);
                GUI.Label(new Rect(lblRect.x + 1.2f, lblRect.y + 1.2f, lblRect.width, lblRect.height), lbl, _labelShadowStyle);
                GUI.Label(lblRect, lbl, _labelStyle);

                // Invisible clean hit button so zero Unity grey box ever appears
                if (GUI.Button(hitRect, GUIContent.none, GUIStyle.none))
                {
                    PokeUiIconHelper.SuppressNroPointerAndChat(0.35f);
                    MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    try { _buttons[i].onClick?.Invoke(); } catch { }
                    if (Event.current != null) Event.current.Use();
                }
            }
        }

        private void OpenPet7Tab(int startTab)
        {
            var ui = EnsureController<DragonHeraPetUI>("DragonHeraPetUI_Host");
            ui.Open(null, startTab);
        }

        private void OpenPetChest()
        {
            PokeMonPetChestUI.Open();
        }

        private void OpenArena3v3()
        {
            var ui = EnsureController<PokeArena25DController>("PokeArena25D_Controller");
            ui.OpenArena();
        }

        private void OpenEvents()
        {
            // Open the full working 6-Tab Dragon Hera Event Modal!
            HudPokeButtons.OpenEventModal(0);
        }

        private void OpenBag()
        {
            var ui = EnsureController<PokeMonDragonHeraBagUI>("PokeMonDragonHeraBagUI_Host");
            ui.Open(null);
        }

        private void ToggleCompanionQuick()
        {
            PokePetProgressStore.IsCompanionFollowing = !PokePetProgressStore.IsCompanionFollowing;
            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            int idx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
            string nm = DragonHeraPetUI.Roster[idx].name;
            HudPokeButtons.ShowQuickToast(PokePetProgressStore.IsCompanionFollowing
                ? $"Đã bật {nm} đi theo phụ hỗ trợ tấn công!"
                : $"Đã thu hồi {nm} khỏi chế độ theo phụ.");
        }
    }
}
