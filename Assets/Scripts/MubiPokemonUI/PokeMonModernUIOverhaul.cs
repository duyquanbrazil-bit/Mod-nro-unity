using System;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Modern Pokémon Cyber-Glass HUD Overhaul:
    /// Replaces legacy NRO brown/yellow HUD buttons with a sleek modern Pokémon interface:
    /// - Top-Left: Modern Trainer Status Card (Pokéball emblem, glowing HP/KI bars, BGM toggle)
    /// - Top-Right: Modern Icon-Backed Function Dock (Pet 3D, Đệ Tử, Sự Kiện & Đổi, Lệnh Chiến, Đấu Trường 2.5D 3v3)
    /// - Bottom-Right: Modern Pokémon Skill Hotbar wired to MubiSkillVFXManager + Pokémon SFX
    /// Automatically hides when any full-screen modal (Pet 3D, Event/Pass, Arena 2.5D) is open.
    /// </summary>
    public class PokeMonModernUIOverhaul : MonoBehaviour
    {
        public static PokeMonModernUIOverhaul Instance { get; private set; }

        private Canvas _hudCanvas;
        private GameObject _hudRoot;
        private Text _bgmBtnText;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildModernHud();
        }

        void BuildModernHud()
        {
            var cgo = new GameObject("PokeMon_ModernHUD_Canvas");
            cgo.transform.SetParent(transform, false);
            _hudCanvas = cgo.AddComponent<Canvas>();
            _hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _hudCanvas.sortingOrder = 520;
            var sc = cgo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280, 720);
            cgo.AddComponent<GraphicRaycaster>();

            _hudRoot = new GameObject("ModernHudRoot");
            _hudRoot.transform.SetParent(cgo.transform, false);
            Stretch(_hudRoot.AddComponent<RectTransform>());

            // 1. TOP-LEFT: Modern Pokémon Trainer Card
            var card = CreateGlassPanel(_hudRoot.transform, new Vector2(0.012f, 0.855f), new Vector2(0.265f, 0.982f),
                new Color(0.04f, 0.10f, 0.22f, 0.90f), new Color(0.18f, 0.78f, 1f, 0.90f));
            var badge = CreateGlassPanel(card.transform, new Vector2(0.03f, 0.14f), new Vector2(0.25f, 0.86f),
                new Color(0.88f, 0.18f, 0.24f, 1f), Color.white);
            CreateText(badge.transform, "PKM", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            var nameTxt = CreateText(card.transform, "HUẤN LUYỆN VIÊN POKEMON", 13, FontStyle.Bold, new Color(1f, 0.92f, 0.42f), TextAnchor.UpperLeft);
            SetAnchor(nameTxt.rectTransform, new Vector2(0.28f, 0.62f), new Vector2(0.96f, 0.92f));

            // HP Bar
            var hpBg = CreateSolid(card.transform, new Vector2(0.28f, 0.36f), new Vector2(0.95f, 0.56f), new Color(0.12f, 0.05f, 0.08f, 1f));
            CreateSolid(hpBg.transform, Vector2.zero, new Vector2(0.92f, 1f), new Color(0.16f, 0.86f, 0.48f, 1f));
            CreateText(hpBg.transform, "HP  100%", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // KI / Energy Bar
            var mpBg = CreateSolid(card.transform, new Vector2(0.28f, 0.12f), new Vector2(0.95f, 0.30f), new Color(0.06f, 0.10f, 0.20f, 1f));
            CreateSolid(mpBg.transform, Vector2.zero, new Vector2(0.85f, 1f), new Color(0.20f, 0.72f, 1f, 1f));
            CreateText(mpBg.transform, "NĂNG LƯỢNG  100%", 10, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // 2. TOP-RIGHT: Modern Pokémon Feature Dock (5 crisp buttons + Music Toggle)
            var dock = CreateGlassPanel(_hudRoot.transform, new Vector2(0.46f, 0.885f), new Vector2(0.988f, 0.982f),
                new Color(0.04f, 0.10f, 0.22f, 0.88f), new Color(0.22f, 0.75f, 1f, 0.75f));

            AddDockBtn(dock.transform, 0, 6, "PET 3D\n(16 DÒNG)", new Color(0.12f, 0.48f, 0.88f), () => {
                var petUi = FindObjectOfType<DragonHeraPetUI>(); if (petUi == null) petUi = gameObject.AddComponent<DragonHeraPetUI>(); petUi.Open(_hudCanvas.transform);
            });
            AddDockBtn(dock.transform, 1, 6, "RƯƠNG\nPET", new Color(0.95f, 0.56f, 0.10f), () => PokeMonPetChestUI.Open());
            AddDockBtn(dock.transform, 2, 6, "LỆNH\nCHIẾN", new Color(0.82f, 0.62f, 0.08f), () => PokeDaiChienEventUI.Open(2));
            AddDockBtn(dock.transform, 3, 6, "ĐẤU TRƯỜNG\n2.5D 3v3", new Color(0.68f, 0.18f, 0.78f), () => PokeArena25DController.OpenArena3v3());
            AddDockBtn(dock.transform, 4, 6, "HÀNH\nTRANG", new Color(0.18f, 0.72f, 0.94f), () => PokeMonDragonHeraBagUI.Open(0));
            _bgmBtnText = AddDockBtn(dock.transform, 5, 6, "NHẠC\nBẬT", new Color(0.14f, 0.62f, 0.44f), () => {
                if (MubiMusicManager.Instance != null)
                {
                    MubiMusicManager.Instance.ToggleMute();
                    _bgmBtnText.text = MubiMusicManager.Instance.isMuted ? "NHẠC\nTẮT" : "NHẠC\nBẬT";
                }
            });

            // 3. BOTTOM-RIGHT: Modern Pokémon Quick Skill Bar (4 elemental skill triggers)
            var skillBar = CreateGlassPanel(_hudRoot.transform, new Vector2(0.66f, 0.02f), new Vector2(0.988f, 0.145f),
                new Color(0.04f, 0.09f, 0.20f, 0.86f), new Color(1f, 0.80f, 0.22f, 0.85f));
            var skills = PokeMonTrainerSkills.MainQuickSkills;
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                AddDockBtn(skillBar.transform, i, 4, skills[i].label, skills[i].col * 0.75f, () => {
                    MubiSkillVFXManager.Instance?.PlaySkillBurst(skills[idx].key, new Vector2(0.55f, 0.50f), skills[idx].col);
                });
            }
        }

        void Update()
        {
            if (_hudRoot == null) return;
            bool inGame = false;
            try
            {
                var gs = Type.GetType("GameScr, Assembly-CSharp")?.GetField("instance")?.GetValue(null);
                var curr = Type.GetType("GameCanvas, Assembly-CSharp")?.GetField("currentScreen")?.GetValue(null);
                inGame = (gs != null && curr != null && curr == gs);
            }
            catch { }

            bool modalOpen = PokeDaiChienEventUI.IsOpen || DragonHeraPetUI.IsOpen || PokeArena25DController.IsOpen || PokeMonDragonHeraBagUI.IsOpen || PokeMonPetChestUI.IsOpen || PokeMonCharSelectUI.IsOpen;
            bool visible = inGame && !modalOpen;
            if (_hudRoot.activeSelf != visible) _hudRoot.SetActive(visible);
        }

        Text AddDockBtn(Transform parent, int index, int total, string label, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            float pad = 0.012f;
            float step = (1f - pad * (total + 1)) / total;
            float x0 = pad + index * (step + pad);
            float x1 = x0 + step;
            var go = CreateGlassPanel(parent, new Vector2(x0, 0.10f), new Vector2(x1, 0.90f), bg, new Color(1f, 1f, 1f, 0.35f));
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => {
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                onClick?.Invoke();
            });
            return CreateText(go.transform, label, 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        }

        static GameObject CreateGlassPanel(Transform parent, Vector2 aMin, Vector2 aMax, Color bg, Color border)
        {
            var go = CreateSolid(parent, aMin, aMax, bg);
            var outline = go.AddComponent<Outline>();
            outline.effectColor = border;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            return go;
        }

        static GameObject CreateSolid(Transform parent, Vector2 aMin, Vector2 aMax, Color c)
        {
            var go = new GameObject("UIBox");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>(); img.color = c;
            SetAnchor(img.rectTransform, aMin, aMax);
            return go;
        }

        static Text CreateText(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt"); go.transform.SetParent(p, false);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al;
            Stretch(t.rectTransform);
            return t;
        }

        static void SetAnchor(RectTransform rt, Vector2 aMin, Vector2 aMax)
        {
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        static void Stretch(RectTransform rt) => SetAnchor(rt, Vector2.zero, Vector2.one);
    }
}
