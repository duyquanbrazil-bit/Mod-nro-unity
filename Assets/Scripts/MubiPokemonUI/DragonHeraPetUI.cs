using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using PokeMaster.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// MUBI PokéDex 3D & Pet Window:
    /// - Initializes Pokedex3DStageController on Open() and disables 3D Camera + releases RenderTexture on Close()
    /// - Glowing rarity-framed Pet cards (Thường / Hiếm / SSR / UR / Bá Chủ / Cộng Hưởng)
    /// - Dynamic Pokémon Element badge icons + HP / ATK / DEF / SPD stat bars
    /// - Icon-backed action buttons (Xuất chiến, Tiến hóa, Đột phá, Đóng X)
    /// - Mutual-exclusive modal locking via PokeUiIconHelper
    /// </summary>
    public class DragonHeraPetUI : MonoBehaviour
    {
        public class PetEntry
        {
            public string slug;
            public string name;
            public string baseModel;
            public string apexModel;
            public string[] elements;
            public string rarity; // Thường / Hiếm / SSR / UR / Bá Chủ / Cộng Hưởng
            public int baseHp;
            public int baseAtk;
            public int baseDef;
            public int baseSpd;
            public int shardsUnlock;
            public int bzStickers;
            public int gmStickers;
        }

        public static readonly PetEntry[] Roster = {
            new PetEntry { slug = "arceus_st",      name = "Arceus Sáng Thế",    baseModel = "0019_HT_M_AErZhouSi_WuShuXing",   apexModel = "0182_HT_M_GMAErZhouSi_WuShuXing", elements = new[] { "EFullProperty" },           rarity = "Cộng Hưởng", baseHp = 980, baseAtk = 960, baseDef = 940, baseSpd = 930, shardsUnlock = 300, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "sword_king",     name = "Vua Kiếm",           baseModel = "0133_HT_M_CangXiang",             apexModel = "0300_HT_M_JianZhiWang",           elements = new[] { "ESprite", "ESteel" },       rarity = "Bá Chủ",     baseHp = 840, baseAtk = 990, baseDef = 820, baseSpd = 970, shardsUnlock = 200, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "shield_king",    name = "Vua Khiên",          baseModel = "0496_HT_M_ZangMaRanTe",           apexModel = "0176_HT_M_DunZhiWang",            elements = new[] { "EFight", "ESteel" },        rarity = "Bá Chủ",     baseHp = 990, baseAtk = 790, baseDef = 990, baseSpd = 830, shardsUnlock = 200, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "hoopa",          name = "Hoopa",              baseModel = "0236_HT_M_HuPa",                  apexModel = "0075_HT_M_BZHuPaJieFang",         elements = new[] { "ESuperPower", "EGhost" },   rarity = "Bá Chủ",     baseHp = 810, baseAtk = 950, baseDef = 780, baseSpd = 880, shardsUnlock = 180, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "dialga",         name = "Dialga",             baseModel = "0167_HT_M_DiYaLuKa",              apexModel = "0190_HT_M_GMDiYaLuKa",            elements = new[] { "ESteel", "EDragon" },       rarity = "UR",         baseHp = 890, baseAtk = 880, baseDef = 910, baseSpd = 790, shardsUnlock = 150, bzStickers = 80,  gmStickers = 120 },
            new PetEntry { slug = "palkia",         name = "Palkia",             baseModel = "0399_HT_M_PaLuQiYa",              apexModel = "0203_HT_M_GMPaLuQiYa",            elements = new[] { "EWater", "EDragon" },       rarity = "UR",         baseHp = 860, baseAtk = 910, baseDef = 840, baseSpd = 860, shardsUnlock = 150, bzStickers = 80,  gmStickers = 120 },
            new PetEntry { slug = "giratina",       name = "Giratina",           baseModel = "0404_HT_M_QiLaDiNa",              apexModel = "0204_HT_M_GMQiYuanQiLaDiNa",      elements = new[] { "EGhost", "EDragon" },       rarity = "UR",         baseHp = 950, baseAtk = 870, baseDef = 890, baseSpd = 810, shardsUnlock = 150, bzStickers = 80,  gmStickers = 120 },
            new PetEntry { slug = "lugia",          name = "Lugia",              baseModel = "0346_HT_M_LuoQiYa",               apexModel = "0199_HT_M_GMLuoQiYa",             elements = new[] { "ESuperPower", "EFly" },     rarity = "SSR",        baseHp = 910, baseAtk = 780, baseDef = 940, baseSpd = 870, shardsUnlock = 150, bzStickers = 80,  gmStickers = 120 },
            new PetEntry { slug = "raikou",         name = "Raikou",             baseModel = "upk_2537986833_HT_M_LeiGong",     apexModel = "0198_HT_M_GMLeiGong",             elements = new[] { "EElectric" },               rarity = "Hiếm",       baseHp = 760, baseAtk = 840, baseDef = 730, baseSpd = 920, shardsUnlock = 150, bzStickers = 80,  gmStickers = 120 },
            new PetEntry { slug = "zeraora",        name = "Zeraora",            baseModel = "0304_HT_M_JieLaAoLa",             apexModel = "0195_HT_M_GMJieLaAoLa",           elements = new[] { "EElectric" },               rarity = "SSR",        baseHp = 790, baseAtk = 890, baseDef = 740, baseSpd = 980, shardsUnlock = 150, bzStickers = 80,  gmStickers = 120 },
            new PetEntry { slug = "tapu_koko",      name = "Tapu Koko",          baseModel = "upk_834859284_HT_M_KaPuMingMing", apexModel = "0196_HT_M_GMKaPuMingMing",        elements = new[] { "EElectric", "ESprite" },    rarity = "Thường",     baseHp = 720, baseAtk = 810, baseDef = 720, baseSpd = 940, shardsUnlock = 150, bzStickers = 80,  gmStickers = 120 },
            new PetEntry { slug = "dusk_necrozma",  name = "Ultra Sun Necrozma", baseModel = "0411_HT_M_RiShiNaiKeLuoZiMa",     apexModel = "0307_HT_M_JiuJiNaiKeLuoZiMa",     elements = new[] { "ESuperPower", "ESteel" },   rarity = "UR",         baseHp = 880, baseAtk = 950, baseDef = 870, baseSpd = 840, shardsUnlock = 180, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "dawn_necrozma",  name = "Ultra Moon Necrozma",baseModel = "0495_HT_M_YueShiNaiKeLuoZiMa",    apexModel = "0307_HT_M_JiuJiNaiKeLuoZiMa",     elements = new[] { "ESuperPower", "EGhost" },   rarity = "UR",         baseHp = 880, baseAtk = 940, baseDef = 850, baseSpd = 860, shardsUnlock = 180, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "ultra_necrozma", name = "Ultra Necrozma",     baseModel = "0395_HT_M_NaiKeLuoZiMa",          apexModel = "0307_HT_M_JiuJiNaiKeLuoZiMa",     elements = new[] { "ESuperPower", "EDragon" },  rarity = "Cộng Hưởng", baseHp = 920, baseAtk = 995, baseDef = 860, baseSpd = 960, shardsUnlock = 220, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "unova_kyurem",   name = "Unova Kyurem",       baseModel = "0227_HT_M_HeZhongQiuLeiMu",       apexModel = "0070_HT_M_BZHeZhongQiuLeiMu",     elements = new[] { "EDragon", "EIce" },         rarity = "Cộng Hưởng", baseHp = 940, baseAtk = 965, baseDef = 890, baseSpd = 870, shardsUnlock = 200, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "black_kyurem",   name = "Black Kyurem",       baseModel = "0036_HT_M_AnHeiQiuLeiMu",         apexModel = "0185_HT_M_GMAnHeiQiuLeiMu",       elements = new[] { "EDragon", "EIce" },         rarity = "SSR",        baseHp = 910, baseAtk = 930, baseDef = 850, baseSpd = 830, shardsUnlock = 160, bzStickers = 80,  gmStickers = 120 },
        };

        public static DragonHeraPetUI Instance { get; private set; }
        public static bool IsOpen { get; private set; }

        private Canvas _ownCanvas;
        private GameObject _root;
        private RectTransform _winRt, _stageParent;
        private CanvasGroup _winCg;
        private Pokedex3DStageController _stage;
        private DragonHeraUIFX _fx;
        private RawImage _stageView;
        private Text _titleText, _stageText, _rarityBadgeText, _reqText;
        private Image _rarityBadgeBg;
        private Transform _elementIconsHost;
        private readonly Image[] _statFills = new Image[4];
        private readonly Text[] _statValues = new Text[4];
        private readonly List<Outline> _cardOutlines = new List<Outline>();
        private int _selectedIndex = 0;
        private int _previewTier = 0; // 0 = Dạng Thường, 1 = Bá Chủ (STK BC), 2 = Cộng Hưởng (STK CH)
        private readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private Sprite LoadSp(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (_cache.TryGetValue(path, out var s)) return s;
            var t = Resources.Load<Texture2D>(path);
            if (t == null) return null;
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
            _cache[path] = s;
            return s;
        }

        private static Color GetRarityColor(string rarity)
        {
            switch (rarity)
            {
                case "Cộng Hưởng": return new Color(0.84f, 0.36f, 1.00f, 1f);
                case "Bá Chủ":     return new Color(1.00f, 0.32f, 0.28f, 1f);
                case "UR":         return new Color(1.00f, 0.80f, 0.20f, 1f);
                case "SSR":        return new Color(1.00f, 0.56f, 0.14f, 1f);
                case "Hiếm":       return new Color(0.22f, 0.78f, 1.00f, 1f);
                default:           return new Color(0.62f, 0.76f, 0.88f, 1f); // Thường
            }
        }

        private static string GetRarityFrameResource(string rarity)
        {
            switch (rarity)
            {
                case "Cộng Hưởng": return "Pokedex/UI/pdx_frame_qicai";
                case "Bá Chủ":     return "Pokedex/UI/pdx_frame_hong";
                case "UR":         return "Pokedex/UI/pdx_frame_gold";
                case "SSR":        return "Pokedex/UI/pdx_frame_orange";
                case "Hiếm":       return "Pokedex/UI/pdx_frame_blue";
                default:           return "Pokedex/UI/pdx_frame_white";
            }
        }

        public void Open(Transform canvasRoot = null)
        {
            PokeUiIconHelper.BeginOpenModal("DragonHeraPetUI");
            if (_root == null)
            {
                Transform host = canvasRoot;
                if (host == null)
                {
                    if (_ownCanvas == null)
                    {
                        var cgo = new GameObject("DragonHeraPetUI_Canvas");
                        cgo.transform.SetParent(transform, false);
                        _ownCanvas = cgo.AddComponent<Canvas>();
                        _ownCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                        _ownCanvas.sortingOrder = 999;
                        var sc = cgo.AddComponent<CanvasScaler>();
                        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                        sc.referenceResolution = new Vector2(1280f, 720f);
                        sc.matchWidthOrHeight = 0.5f;
                        cgo.AddComponent<GraphicRaycaster>();
                    }
                    host = _ownCanvas.transform;
                }
                Build(host);
            }
            IsOpen = true;
            var c = _root.GetComponentInParent<Canvas>();
            if (c != null) { c.overrideSorting = true; c.sortingOrder = 999; }
            _root.SetActive(true);
            EnsureStage();
            if (_stage != null) _stage.SetStageActive(true);
            SelectPet(_selectedIndex, _previewTier);
            if (_fx != null) _fx.PlayPopIn(_winRt, _winCg);
        }

        public void Close()
        {
            IsOpen = false;
            if (_stageView != null) _stageView.texture = null;
            if (_stage != null) _stage.SetStageActive(false);
            if (_root != null) _root.SetActive(false);
            PokeUiIconHelper.OnModalClosed();
        }

        private void OnDisable()
        {
            if (IsOpen) Close();
        }

        private void OnDestroy()
        {
            if (_stageView != null) _stageView.texture = null;
            if (_stage != null) _stage.SetStageActive(false);
            IsOpen = false;
            if (Instance == this) Instance = null;
        }

        private void EnsureStage()
        {
            if (Pokedex3DStageController.Instance != null)
            {
                _stage = Pokedex3DStageController.Instance;
                _stage.Initialize();
                return;
            }
            var go = new GameObject("Mubi_CosmicPokedex3DStage");
            DontDestroyOnLoad(go);
            _stage = go.AddComponent<Pokedex3DStageController>();
            _stage.Initialize();
        }

        private void Build(Transform canvasRoot)
        {
            _fx = gameObject.GetComponent<DragonHeraUIFX>() ?? gameObject.AddComponent<DragonHeraUIFX>();
            _root = new GameObject("MubiPetCosmicWindow", typeof(RectTransform), typeof(Image));
            _root.transform.SetParent(canvasRoot, false);
            Stretch(_root.GetComponent<RectTransform>(), 0);
            _root.GetComponent<Image>().color = new Color(0.02f, 0.05f, 0.12f, 0.88f);

            var win = MakeBox(_root.transform, "Window", new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.97f), new Color(0.05f, 0.11f, 0.24f, 0.97f));
            var winOl = win.AddComponent<Outline>();
            winOl.effectColor = new Color(0.24f, 0.78f, 1f, 0.85f);
            winOl.effectDistance = new Vector2(2f, -2f);
            _winRt = win.GetComponent<RectTransform>();
            _winCg = win.AddComponent<CanvasGroup>();

            // Full Cosmic PokéDex 3D Stage Viewport
            var stageGo = new GameObject("CosmicStage3D", typeof(RectTransform), typeof(RawImage), typeof(DragonHeraDragRotate));
            stageGo.transform.SetParent(win.transform, false);
            var sRt = stageGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.015f, 0.15f); sRt.anchorMax = new Vector2(0.615f, 0.90f);
            sRt.offsetMin = Vector2.zero; sRt.offsetMax = Vector2.zero;
            _stageView = stageGo.GetComponent<RawImage>();
            _stageParent = sRt;
            stageGo.GetComponent<DragonHeraDragRotate>().Owner = this;

            // Top Header with PokéDex Logo + Close X Icon Button
            var logoGo = new GameObject("Logo", typeof(RectTransform), typeof(Image));
            logoGo.transform.SetParent(win.transform, false);
            SetAnchor(logoGo.GetComponent<RectTransform>(), new Vector2(0.36f, 0.91f), new Vector2(0.62f, 0.99f));
            var lImg = logoGo.GetComponent<Image>();
            lImg.sprite = LoadSp("Pokedex/UI/pdx_logo_pokedex");
            lImg.preserveAspect = true;
            if (lImg.sprite == null)
            {
                lImg.color = new Color(0, 0, 0, 0);
                var fallbackTitle = MakeText(logoGo.transform, "POKÉDEX 3D & HỆ THỐNG PET", 18, FontStyle.Bold, new Color(1f, 0.90f, 0.36f), TextAnchor.MiddleCenter);
                Stretch(fallbackTitle.rectTransform, 0);
            }

            // Close X button with crisp icon
            var closeBtn = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeBtn.transform.SetParent(win.transform, false);
            SetAnchor(closeBtn.GetComponent<RectTransform>(), new Vector2(0.935f, 0.905f), new Vector2(0.99f, 0.988f));
            var cImg = closeBtn.GetComponent<Image>();
            cImg.sprite = PokeUiIconHelper.GetIconSprite("Pokedex/UI/pdx_btn_close", "close", new Color(0.92f, 0.22f, 0.26f, 1f));
            cImg.preserveAspect = true;
            closeBtn.GetComponent<Button>().onClick.AddListener(Close);

            // Hero Name + Rarity Badge + Element Badges on Stage Top-Left
            _titleText = MakeText(win.transform, "ARCEUS SÁNG THẾ", 20, FontStyle.Bold, new Color(1f, 0.90f, 0.45f), TextAnchor.MiddleLeft);
            SetAnchor(_titleText.rectTransform, new Vector2(0.03f, 0.82f), new Vector2(0.42f, 0.895f));

            var rarGo = MakeBox(win.transform, "RarityBadge", new Vector2(0.43f, 0.83f), new Vector2(0.59f, 0.885f), new Color(0.84f, 0.36f, 1f, 0.92f));
            _rarityBadgeBg = rarGo.GetComponent<Image>();
            var rarOl = rarGo.AddComponent<Outline>();
            rarOl.effectColor = Color.white; rarOl.effectDistance = new Vector2(1.5f, -1.5f);
            _rarityBadgeText = MakeText(rarGo.transform, "CỘNG HƯỞNG", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_rarityBadgeText.rectTransform, 2f);

            // Dynamic Element Icons row
            var elemGo = new GameObject("ElementIcons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            elemGo.transform.SetParent(win.transform, false);
            SetAnchor(elemGo.GetComponent<RectTransform>(), new Vector2(0.03f, 0.755f), new Vector2(0.22f, 0.815f));
            var ehlg = elemGo.GetComponent<HorizontalLayoutGroup>();
            ehlg.spacing = 6f;
            ehlg.childControlWidth = false; ehlg.childControlHeight = true;
            ehlg.childForceExpandWidth = false; ehlg.childForceExpandHeight = true;
            _elementIconsHost = elemGo.transform;

            _stageText = MakeText(win.transform, "DẠNG THƯỜNG (GỐC) • Kéo để xoay 3D", 11, FontStyle.Bold, new Color(0.75f, 0.90f, 1f), TextAnchor.MiddleLeft);
            SetAnchor(_stageText.rectTransform, new Vector2(0.22f, 0.755f), new Vector2(0.60f, 0.815f));

            // 4 Stat Bars (HP / ATK / DEF / SPD) neatly docked at bottom-left of 3D stage
            var statsPanel = MakeBox(win.transform, "StatBarsPanel", new Vector2(0.02f, 0.165f), new Vector2(0.32f, 0.365f), new Color(0.03f, 0.08f, 0.18f, 0.82f));
            var stOl = statsPanel.AddComponent<Outline>();
            stOl.effectColor = new Color(0.22f, 0.74f, 0.98f, 0.75f);
            stOl.effectDistance = new Vector2(1.2f, -1.2f);
            string[] statNames = { "HP", "ATK", "DEF", "SPD" };
            Color[] statColors = {
                new Color(0.18f, 0.86f, 0.46f, 1f),
                new Color(0.96f, 0.34f, 0.28f, 1f),
                new Color(0.26f, 0.72f, 1.00f, 1f),
                new Color(1.00f, 0.82f, 0.22f, 1f)
            };
            for (int i = 0; i < 4; i++)
            {
                float y1 = 0.94f - i * 0.23f;
                float y0 = y1 - 0.18f;
                var lbl = MakeText(statsPanel.transform, statNames[i], 11, FontStyle.Bold, statColors[i], TextAnchor.MiddleLeft);
                SetAnchor(lbl.rectTransform, new Vector2(0.04f, y0), new Vector2(0.22f, y1));

                var track = MakeBox(statsPanel.transform, "Track_" + i, new Vector2(0.23f, y0 + 0.02f), new Vector2(0.76f, y1 - 0.02f), new Color(0.08f, 0.14f, 0.24f, 1f));
                var fillGo = MakeBox(track.transform, "Fill", Vector2.zero, new Vector2(0.8f, 1f), statColors[i]);
                _statFills[i] = fillGo.GetComponent<Image>();

                _statValues[i] = MakeText(statsPanel.transform, "900", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleRight);
                SetAnchor(_statValues[i].rectTransform, new Vector2(0.77f, y0), new Vector2(0.96f, y1));
            }

            // 3 Form Preview Buttons with Real Icons (Thường / Bá Chủ / Cộng Hưởng)
            MakeIconButton(win.transform, "Dạng Thường", "Pokedex/UI/pdx_btn_pokeball_gold", "pokeball", new Vector2(0.02f, 0.03f), new Vector2(0.21f, 0.13f), new Color(0.14f, 0.34f, 0.62f, 0.96f), () => SelectPet(_selectedIndex, 0));
            MakeIconButton(win.transform, "Bá Chủ (STK)", "Pokedex/UI/pdx_badge_overlord", "star", new Vector2(0.22f, 0.03f), new Vector2(0.41f, 0.13f), new Color(0.72f, 0.22f, 0.28f, 0.96f), () => SelectPet(_selectedIndex, 1));
            MakeIconButton(win.transform, "Cộng Hưởng", "Pokedex/UI/pdx_badge_synergy", "evolve", new Vector2(0.42f, 0.03f), new Vector2(0.61f, 0.13f), new Color(0.48f, 0.20f, 0.78f, 0.96f), () => SelectPet(_selectedIndex, 2));

            // Right Panel: 4x4 Glowing Rarity Grid of 16 Pets + Action Buttons with Icons
            var rightPanel = MakeBox(win.transform, "RightPanel", new Vector2(0.625f, 0.03f), new Vector2(0.985f, 0.895f), new Color(0.06f, 0.16f, 0.30f, 0.94f));
            var rpOl = rightPanel.AddComponent<Outline>();
            rpOl.effectColor = new Color(0.20f, 0.68f, 0.96f, 0.75f);
            rpOl.effectDistance = new Vector2(1.5f, -1.5f);

            var gridGo = new GameObject("Pet16Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(rightPanel.transform, false);
            SetAnchor(gridGo.GetComponent<RectTransform>(), new Vector2(0.03f, 0.29f), new Vector2(0.97f, 0.97f));
            var glg = gridGo.GetComponent<GridLayoutGroup>();
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 4;
            glg.cellSize = new Vector2(74f, 74f);
            glg.spacing = new Vector2(6f, 6f);
            glg.childAlignment = TextAnchor.UpperCenter;

            _cardOutlines.Clear();
            for (int i = 0; i < Roster.Length; i++)
            {
                int idx = i; var p = Roster[i];
                Color rarCol = GetRarityColor(p.rarity);

                var card = new GameObject("P_" + p.slug, typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(gridGo.transform, false);
                var cardImg = card.GetComponent<Image>();
                Sprite frameSp = LoadSp(GetRarityFrameResource(p.rarity)) ?? LoadSp("Pokedex/UI/pdx_frame_gold");
                if (frameSp != null)
                {
                    cardImg.sprite = frameSp;
                    cardImg.color = Color.white;
                }
                else
                {
                    cardImg.color = new Color(0.08f, 0.18f, 0.34f, 0.96f);
                }

                // Glowing rarity border on every Pet card
                var cardOl = card.AddComponent<Outline>();
                cardOl.effectColor = rarCol;
                cardOl.effectDistance = new Vector2(2f, -2f);
                _cardOutlines.Add(cardOl);

                var cRt2 = card.GetComponent<RectTransform>();
                card.GetComponent<Button>().onClick.AddListener(() => { _fx.PlayTapPunch(cRt2); SelectPet(idx, 0); });

                var hd = new GameObject("H", typeof(RectTransform), typeof(Image));
                hd.transform.SetParent(card.transform, false);
                Stretch(hd.GetComponent<RectTransform>(), 7f);
                var hImg = hd.GetComponent<Image>();
                hImg.sprite = LoadSp("Pokedex/Heads/" + p.slug) ?? PokeUiIconHelper.GetIconSprite(null, "pokeball", rarCol);
                hImg.preserveAspect = true;
                hImg.raycastTarget = false;

                // Mini rarity tag pill at bottom of card
                var tagStrip = MakeBox(card.transform, "Tag", new Vector2(0.05f, 0.03f), new Vector2(0.95f, 0.24f), new Color(0.02f, 0.06f, 0.14f, 0.84f));
                tagStrip.GetComponent<Image>().raycastTarget = false;
                var tagTxt = MakeText(tagStrip.transform, p.rarity, 8, FontStyle.Bold, rarCol, TextAnchor.MiddleCenter);
                Stretch(tagTxt.rectTransform, 0);
            }

            _reqText = MakeText(rightPanel.transform, "Mở khoá: 300 Mảnh • Tiến cấp: STK Bá Chủ / Cộng Hưởng", 10, FontStyle.Bold, new Color(0.95f, 0.92f, 0.72f), TextAnchor.MiddleCenter);
            SetAnchor(_reqText.rectTransform, new Vector2(0.03f, 0.17f), new Vector2(0.97f, 0.27f));

            // 3 Action Buttons with Icons: Xuất chiến | Tiến hóa | Đột phá
            MakeIconButton(rightPanel.transform, "Xuất chiến", "Pokedex/BagIcons/item_25", "swords",
                new Vector2(0.025f, 0.03f), new Vector2(0.335f, 0.15f), new Color(0.14f, 0.64f, 0.36f, 1f), () =>
                {
                    MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    MubiCommandBridge.Send("/xuatchien " + Roster[_selectedIndex].slug, "Đã xuất chiến " + Roster[_selectedIndex].name);
                });

            var evoGo = MakeIconButton(rightPanel.transform, "Tiến hóa", "Pokedex/UI/pdx_badge_synergy", "evolve",
                new Vector2(0.345f, 0.03f), new Vector2(0.655f, 0.15f), new Color(0.94f, 0.68f, 0.10f, 1f), () =>
                {
                    _fx.PlayEvolutionFlash(_stageParent, new Color(1f, 0.85f, 0.25f, 0.85f));
                    MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                    MubiCommandBridge.Send("/tiencappet " + Roster[_selectedIndex].slug, "Đang tiến hóa " + Roster[_selectedIndex].name);
                });
            _fx.StartButtonPulse(evoGo.GetComponent<RectTransform>());

            MakeIconButton(rightPanel.transform, "Đột phá", "Pokedex/UI/pdx_badge_overlord", "breakthrough",
                new Vector2(0.665f, 0.03f), new Vector2(0.975f, 0.15f), new Color(0.72f, 0.22f, 0.86f, 1f), () =>
                {
                    _fx.PlayEvolutionFlash(_stageParent, new Color(0.84f, 0.38f, 1f, 0.80f));
                    MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                    MubiCommandBridge.Send("/ghep " + Roster[_selectedIndex].slug, "Đang đột phá / ghép mảnh " + Roster[_selectedIndex].name);
                });
        }

        private void SelectPet(int idx, int tier)
        {
            _selectedIndex = Mathf.Clamp(idx, 0, Roster.Length - 1);
            _previewTier = Mathf.Clamp(tier, 0, 2);
            var p = Roster[_selectedIndex];
            Color rarCol = GetRarityColor(p.rarity);

            string tierLabel = _previewTier == 0 ? "DẠNG THƯỜNG (GỐC)" : (_previewTier == 1 ? "BÁ CHỦ (Mảnh STK Bá Chủ)" : "CỘNG HƯỞNG (Mảnh STK Cộng Hưởng)");
            _titleText.text = p.name.ToUpper();
            _stageText.text = tierLabel + " • Kéo xoay 3D";
            _reqText.text = $"Mở dạng thường: {p.shardsUnlock} Mảnh | Lên BC: {p.bzStickers} STK BC | Lên CH: {p.gmStickers} STK CH";

            if (_rarityBadgeBg != null) _rarityBadgeBg.color = rarCol;
            if (_rarityBadgeText != null) _rarityBadgeText.text = p.rarity.ToUpper();

            // Highlight active card outline
            for (int i = 0; i < _cardOutlines.Count; i++)
            {
                Color c = GetRarityColor(Roster[i].rarity);
                _cardOutlines[i].effectColor = (i == _selectedIndex) ? Color.white : c;
                _cardOutlines[i].effectDistance = (i == _selectedIndex) ? new Vector2(3f, -3f) : new Vector2(2f, -2f);
            }

            // Rebuild Element Badge Icons
            if (_elementIconsHost != null)
            {
                for (int i = _elementIconsHost.childCount - 1; i >= 0; i--)
                    Destroy(_elementIconsHost.GetChild(i).gameObject);

                if (p.elements != null)
                {
                    for (int i = 0; i < p.elements.Length; i++)
                    {
                        var eGo = new GameObject("Ele_" + i, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                        eGo.transform.SetParent(_elementIconsHost, false);
                        var le = eGo.GetComponent<LayoutElement>();
                        le.preferredWidth = 30f;
                        le.preferredHeight = 30f;
                        var eImg = eGo.GetComponent<Image>();
                        eImg.sprite = PokeUiIconHelper.GetElementSprite(p.elements[i]);
                        eImg.preserveAspect = true;
                        eImg.raycastTarget = false;
                    }
                }
            }

            // Update HP / ATK / DEF / SPD bars (boosted for Bá Chủ & Cộng Hưởng preview)
            float mult = _previewTier == 0 ? 1.0f : (_previewTier == 1 ? 1.35f : 1.75f);
            int[] stats = {
                Mathf.RoundToInt(p.baseHp * mult),
                Mathf.RoundToInt(p.baseAtk * mult),
                Mathf.RoundToInt(p.baseDef * mult),
                Mathf.RoundToInt(p.baseSpd * mult)
            };
            const float maxStat = 1800f;
            for (int i = 0; i < 4; i++)
            {
                if (_statFills[i] != null)
                {
                    float frac = Mathf.Clamp(stats[i] / maxStat, 0.12f, 1f);
                    _statFills[i].rectTransform.anchorMax = new Vector2(frac, 1f);
                }
                if (_statValues[i] != null)
                {
                    _statValues[i].text = stats[i].ToString();
                }
            }

            if (_stage != null)
            {
                string model = _previewTier == 0 ? p.baseModel : p.apexModel;
                string rar = _previewTier == 0 ? "SS" : (_previewTier == 1 ? "OverLoad" : "Synergy");
                _stage.SetStageActive(true);
                _stage.ShowPokemonModel(model, rar, p.elements);
                if (_stageView != null && _stage.StageRenderTexture != null)
                    _stageView.texture = _stage.StageRenderTexture;
            }
        }

        public void RotateActive(float dx) { if (_stage != null) _stage.RotateTurntable(-dx * 0.6f); }

        private GameObject MakeIconButton(Transform parent, string label, string iconPath, string fallbackKind, Vector2 min, Vector2 max, Color bgCol, UnityEngine.Events.UnityAction onClick)
        {
            var go = MakeBox(parent, "Btn_" + label, min, max, bgCol);
            var ol = go.AddComponent<Outline>();
            ol.effectColor = new Color(1f, 1f, 1f, 0.45f);
            ol.effectDistance = new Vector2(1.5f, -1.5f);
            go.AddComponent<Button>().onClick.AddListener(onClick);

            var ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(go.transform, false);
            SetAnchor(ic.GetComponent<RectTransform>(), new Vector2(0.05f, 0.14f), new Vector2(0.30f, 0.86f));
            var iImg = ic.GetComponent<Image>();
            iImg.sprite = PokeUiIconHelper.GetIconSprite(iconPath, fallbackKind, bgCol);
            iImg.preserveAspect = true;
            iImg.raycastTarget = false;

            var t = MakeText(go.transform, label, 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchor(t.rectTransform, new Vector2(0.30f, 0.04f), new Vector2(0.96f, 0.96f));
            return go;
        }

        private static GameObject MakeBox(Transform parent, string name, Vector2 min, Vector2 max, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            SetAnchor(go.GetComponent<RectTransform>(), min, max);
            go.GetComponent<Image>().color = col;
            return go;
        }

        private static Text MakeText(Transform parent, string txt, int sz, FontStyle style, Color col, TextAnchor align)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = txt; t.fontSize = sz; t.fontStyle = style; t.color = col; t.alignment = align;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.raycastTarget = false;
            return t;
        }

        private static void SetAnchor(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rt, float pad)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
        }
    }

    public class DragonHeraDragRotate : MonoBehaviour, IDragHandler
    {
        public DragonHeraPetUI Owner;
        public void OnDrag(PointerEventData e) { if (Owner != null) Owner.RotateActive(e.delta.x); }
    }
}
