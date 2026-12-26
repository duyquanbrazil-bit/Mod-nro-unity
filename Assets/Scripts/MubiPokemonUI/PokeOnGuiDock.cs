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
        private Texture2D _assistantIcon;
        private GUIStyle _labelStyle;
        private GUIStyle _labelShadowStyle;
        private GUIStyle _speedBadgeStyle;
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
            PokeAssistantUI.Ensure();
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
                new DockButtonDef { label = "Pet 7-Tab",  resIconPath = "UI/Icons/ico_pet7tab",    fallbackKind = "pokeball", accentColor = new Color(0.16f, 0.62f, 0.98f), onClick = () => OpenPet7Tab(0) },
                new DockButtonDef { label = "Trứng Pet",  resIconPath = "UI/Icons/ico_egg_gacha",  fallbackKind = "egg",      accentColor = new Color(0.96f, 0.56f, 0.14f), onClick = OpenPetChest },
                new DockButtonDef { label = "Đấu 3v3",    resIconPath = "UI/Icons/ico_arena_3v3",  fallbackKind = "swords",   accentColor = new Color(0.92f, 0.24f, 0.36f), onClick = OpenArena3v3 },
                new DockButtonDef { label = "Sự Kiện",    resIconPath = "UI/Icons/ico_event_gift", fallbackKind = "gift",     accentColor = new Color(0.76f, 0.32f, 0.96f), onClick = OpenEvents },
                new DockButtonDef { label = "Hành Trang", resIconPath = "UI/Icons/ico_backpack",   fallbackKind = "bag",      accentColor = new Color(0.18f, 0.78f, 0.44f), onClick = OpenBag },
                new DockButtonDef { label = "Theo Phụ",   resIconPath = "UI/Icons/ico_follow_pet", fallbackKind = "star",     accentColor = new Color(1.00f, 0.80f, 0.16f), onClick = ToggleCompanionQuick }
            };

            _cachedIcons = new Texture2D[_buttons.Length];
            for (int i = 0; i < _buttons.Length; i++)
                _cachedIcons[i] = PokeUiIconHelper.GetIconTexture(_buttons[i].resIconPath, _buttons[i].fallbackKind, _buttons[i].accentColor);

            _assistantIcon = PokeUiIconHelper.GetIconTexture("UI/Icons/ico_assistant", "star", new Color(0.20f, 0.82f, 1.00f));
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
            _labelStyle.normal.textColor = new Color(1f, 0.98f, 0.90f, 1f);

            _labelShadowStyle = new GUIStyle(_labelStyle);
            _labelShadowStyle.normal.textColor = new Color(0f, 0f, 0f, 0.95f);

            _speedBadgeStyle = new GUIStyle(_labelStyle);
            _speedBadgeStyle.normal.textColor = new Color(0.32f, 1.0f, 0.56f, 1f);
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

            Color prevGuiColor = GUI.color;
            GUI.color = Color.white;

            float scale = Mathf.Clamp(Screen.height / 720f, 0.72f, 2.2f);
            // Leave full clearance on the far top-right (104*scale) so NRO's orange round Chat button is NEVER covered!
            float marginRight = 104f * scale;
            float marginTop = 8f * scale;
            float itemSize = 50f * scale;
            float spacing = 8f * scale;
            float labelH = 18f * scale;

            int count = _buttons.Length;
            float totalW = count * itemSize + (count - 1) * spacing;
            float maxAllowedW = Mathf.Max(220f * scale, Screen.width - marginRight - 320f * scale);
            if (totalW > maxAllowedW)
            {
                float ratio = maxAllowedW / totalW;
                itemSize *= ratio;
                spacing *= ratio;
                totalW = maxAllowedW;
            }

            float startX = Screen.width - totalW - marginRight;

            _labelStyle.fontSize = Mathf.Max(10, Mathf.RoundToInt(11.0f * scale));
            _labelShadowStyle.fontSize = _labelStyle.fontSize;
            _speedBadgeStyle.fontSize = _labelStyle.fontSize;

            for (int i = 0; i < count; i++)
            {
                float bx = startX + i * (itemSize + spacing);
                float by = marginTop;
                Rect hitRect = new Rect(bx, by, itemSize, itemSize + labelH);
                Rect iconRect = new Rect(bx, by, itemSize, itemSize);

                // Crisp borderless AAA hand-painted game icon directly (zero ugly square box or dull backing disc!)
                if (_cachedIcons[i] != null)
                    GUI.DrawTexture(iconRect, _cachedIcons[i], ScaleMode.ScaleToFit, true);

                // Crisp dark-outlined floating label below icon
                string lbl = (i == 5)
                    ? (PokePetProgressStore.IsCompanionFollowing ? "Theo: BẬT" : "Theo: TẮT")
                    : _buttons[i].label;
                Rect lblRect = new Rect(bx - 12f * scale, by + itemSize - 2f * scale, itemSize + 24f * scale, labelH);
                DrawOutlinedLabel(lblRect, lbl, _labelStyle);

                if (GUI.Button(hitRect, GUIContent.none, GUIStyle.none))
                {
                    PokeUiIconHelper.SuppressNroPointerAndChat(0.35f);
                    MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    try { _buttons[i].onClick?.Invoke(); } catch { }
                    if (Event.current != null) Event.current.Use();
                }
            }

            // Left-side floating "Trợ Lý" Auto & Speed button cleanly below HP/KI bar!
            float astSize = 54f * scale;
            float astX = 12f * scale;
            float astY = 114f * scale;
            Rect astHitRect = new Rect(astX, astY, astSize, astSize + labelH);
            Rect astIconRect = new Rect(astX, astY, astSize, astSize);
            if (_assistantIcon != null)
                GUI.DrawTexture(astIconRect, _assistantIcon, ScaleMode.ScaleToFit, true);

            bool fast = PokeAssistantUI.GameSpeedMultiplier > 1.05f;
            string astLbl = fast ? $"Trợ Lý x{PokeAssistantUI.GameSpeedMultiplier:0.#}" : "Trợ Lý";
            Rect astLblRect = new Rect(astX - 10f * scale, astY + astSize - 2f * scale, astSize + 20f * scale, labelH);
            DrawOutlinedLabel(astLblRect, astLbl, fast ? _speedBadgeStyle : _labelStyle);

            if (GUI.Button(astHitRect, GUIContent.none, GUIStyle.none))
            {
                PokeUiIconHelper.SuppressNroPointerAndChat(0.35f);
                PokeAssistantUI.Open();
                if (Event.current != null) Event.current.Use();
            }

            GUI.color = prevGuiColor;
        }

        private void DrawOutlinedLabel(Rect r, string text, GUIStyle fgStyle)
        {
            GUI.Label(new Rect(r.x - 1f, r.y, r.width, r.height), text, _labelShadowStyle);
            GUI.Label(new Rect(r.x + 1f, r.y, r.width, r.height), text, _labelShadowStyle);
            GUI.Label(new Rect(r.x, r.y - 1f, r.width, r.height), text, _labelShadowStyle);
            GUI.Label(new Rect(r.x, r.y + 1.2f, r.width, r.height), text, _labelShadowStyle);
            GUI.Label(r, text, fgStyle);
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
