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
    /// Full 3D PokéDex, Interactive Pet Upgrade & 4-Skill Showcase Window:
    /// - Full-color Built-in Pipeline 3D Pokémon models + Cosmic Hologram Stage (drag to rotate 360°)
    /// - Real Pet Slotting (3 Active Squad Slots -> carried directly into Đấu Trường 2.5D 3v3!)
    /// - Working Upgrades saved via PokePetProgressStore: Nâng Cấp (+5 Lv), Đột Phá (+★), Tiến Hóa (Thường -> Bá Chủ -> Cộng Hưởng live 3D model swap!)
    /// - Full 4 Signature Skills per Pokémon from PokeMonPetSkillsDB with tap-to-cast 3D Skill VFX + SFX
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
            public string rarity;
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
        private Text _titleText, _stageText, _rarityBadgeText, _progressText, _skillBannerText;
        private Image _rarityBadgeBg;
        private Transform _elementIconsHost;
        private readonly Image[] _statFills = new Image[4];
        private readonly Text[] _statValues = new Text[4];
        private readonly Text[] _skillTitleTexts = new Text[4];
        private readonly Text[] _skillDescTexts = new Text[4];
        private readonly Image[] _skillBtnBgs = new Image[4];
        private readonly RawImage[] _teamSlotIcons = new RawImage[3];
        private readonly Text[] _teamSlotLabels = new Text[3];
        private readonly Image[] _teamSlotBgs = new Image[3];
        private readonly List<Image> _cardHighlightOverlays = new List<Image>();

        private int _selectedIndex = 0;
        private int _previewTier = 0;
        private int _activeTeamSlot = 0;
        private float _skillBannerHideAt = 0f;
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

        private void Update()
        {
            if (_skillBannerText != null && _skillBannerText.gameObject.activeSelf && Time.unscaledTime > _skillBannerHideAt)
            {
                _skillBannerText.gameObject.SetActive(false);
            }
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
                default:           return new Color(0.62f, 0.76f, 0.88f, 1f);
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
            RefreshTeamSlotBar();
            SelectPet(_selectedIndex, PokePetProgressStore.GetFormTier(Roster[_selectedIndex].slug));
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

        private void OnDisable() { if (IsOpen) Close(); }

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
            _root.GetComponent<Image>().color = new Color(0.02f, 0.05f, 0.12f, 0.90f);

            var win = MakeBox(_root.transform, "Window", new Vector2(0.015f, 0.025f), new Vector2(0.985f, 0.975f), new Color(0.04f, 0.10f, 0.22f, 0.98f));
            _winRt = win.GetComponent<RectTransform>();
            _winCg = win.AddComponent<CanvasGroup>();

            // 1. LEFT 3D POKÉDEX STAGE (61% width)
            var stageGo = new GameObject("CosmicStage3D", typeof(RectTransform), typeof(RawImage), typeof(DragonHeraDragRotate));
            stageGo.transform.SetParent(win.transform, false);
            var sRt = stageGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.012f, 0.155f); sRt.anchorMax = new Vector2(0.615f, 0.905f);
            sRt.offsetMin = Vector2.zero; sRt.offsetMax = Vector2.zero;
            _stageView = stageGo.GetComponent<RawImage>();
            _stageParent = sRt;
            stageGo.GetComponent<DragonHeraDragRotate>().Owner = this;

            // Header Logo + Close X
            var logoGo = new GameObject("Logo", typeof(RectTransform), typeof(Image));
            logoGo.transform.SetParent(win.transform, false);
            SetAnchor(logoGo.GetComponent<RectTransform>(), new Vector2(0.35f, 0.912f), new Vector2(0.63f, 0.992f));
            var lImg = logoGo.GetComponent<Image>();
            lImg.sprite = LoadSp("Pokedex/UI/pdx_logo_pokedex");
            lImg.preserveAspect = true;
            if (lImg.sprite == null)
            {
                lImg.color = new Color(0, 0, 0, 0);
                MakeText(logoGo.transform, "POKÉDEX 3D • NÂNG PET & KỸ NĂNG", 18, FontStyle.Bold, new Color(1f, 0.90f, 0.36f), TextAnchor.MiddleCenter);
            }

            var closeBtn = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeBtn.transform.SetParent(win.transform, false);
            SetAnchor(closeBtn.GetComponent<RectTransform>(), new Vector2(0.94f, 0.91f), new Vector2(0.99f, 0.99f));
            var cImg = closeBtn.GetComponent<Image>();
            cImg.sprite = PokeUiIconHelper.GetIconSprite("Pokedex/UI/pdx_btn_close", "close", new Color(0.92f, 0.22f, 0.26f, 1f));
            cImg.preserveAspect = true;
            closeBtn.GetComponent<Button>().onClick.AddListener(Close);

            // Top-left Pet Name + Rarity Badge + Element Badges
            _titleText = MakeText(win.transform, "ARCEUS SÁNG THẾ", 19, FontStyle.Bold, new Color(1f, 0.92f, 0.44f), TextAnchor.MiddleLeft);
            SetAnchor(_titleText.rectTransform, new Vector2(0.025f, 0.835f), new Vector2(0.43f, 0.898f));

            var rarGo = MakeBox(win.transform, "RarityBadge", new Vector2(0.44f, 0.842f), new Vector2(0.605f, 0.892f), new Color(0.84f, 0.36f, 1f, 0.92f));
            _rarityBadgeBg = rarGo.GetComponent<Image>();
            _rarityBadgeText = MakeText(rarGo.transform, "CỘNG HƯỞNG", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_rarityBadgeText.rectTransform, 0f);

            var elemGo = new GameObject("ElementIcons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            elemGo.transform.SetParent(win.transform, false);
            SetAnchor(elemGo.GetComponent<RectTransform>(), new Vector2(0.025f, 0.775f), new Vector2(0.22f, 0.832f));
            var ehlg = elemGo.GetComponent<HorizontalLayoutGroup>();
            ehlg.spacing = 5f; ehlg.childControlWidth = false; ehlg.childControlHeight = true;
            ehlg.childForceExpandWidth = false; ehlg.childForceExpandHeight = true;
            _elementIconsHost = elemGo.transform;

            _stageText = MakeText(win.transform, "Lv.10 • ★0 • Kéo xoay 3D", 11, FontStyle.Bold, new Color(0.78f, 0.92f, 1f), TextAnchor.MiddleLeft);
            SetAnchor(_stageText.rectTransform, new Vector2(0.22f, 0.775f), new Vector2(0.605f, 0.832f));

            // Floating Skill Cast Banner over 3D Stage
            var banBg = MakeBox(win.transform, "SkillCastBanner", new Vector2(0.10f, 0.69f), new Vector2(0.53f, 0.76f), new Color(0.03f, 0.08f, 0.20f, 0.88f));
            _skillBannerText = MakeText(banBg.transform, "", 13, FontStyle.Bold, new Color(1f, 0.92f, 0.35f), TextAnchor.MiddleCenter);
            Stretch(_skillBannerText.rectTransform, 2f);
            banBg.SetActive(false);

            // 4 Live Stat Bars (Bottom-Left of 3D Stage)
            var statsPanel = MakeBox(win.transform, "StatBarsPanel", new Vector2(0.018f, 0.168f), new Vector2(0.265f, 0.365f), new Color(0.03f, 0.08f, 0.18f, 0.82f));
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
                var lbl = MakeText(statsPanel.transform, statNames[i], 10, FontStyle.Bold, statColors[i], TextAnchor.MiddleLeft);
                SetAnchor(lbl.rectTransform, new Vector2(0.04f, y0), new Vector2(0.22f, y1));
                var track = MakeBox(statsPanel.transform, "Track_" + i, new Vector2(0.23f, y0 + 0.02f), new Vector2(0.70f, y1 - 0.02f), new Color(0.08f, 0.14f, 0.24f, 1f));
                var fillGo = MakeBox(track.transform, "Fill", Vector2.zero, new Vector2(0.8f, 1f), statColors[i]);
                _statFills[i] = fillGo.GetComponent<Image>();
                _statValues[i] = MakeText(statsPanel.transform, "900", 10, FontStyle.Bold, Color.white, TextAnchor.MiddleRight);
                SetAnchor(_statValues[i].rectTransform, new Vector2(0.71f, y0), new Vector2(0.96f, y1));
            }

            // 4 INTERACTIVE POKÉMON SKILL CARDS (Bottom-Right of 3D Stage — tap to cast live 3D Skill VFX!)
            var skillBox = MakeBox(win.transform, "PetSkills4Panel", new Vector2(0.275f, 0.168f), new Vector2(0.608f, 0.425f), new Color(0.03f, 0.09f, 0.20f, 0.86f));
            var skHdr = MakeText(skillBox.transform, "4 KỸ NĂNG RIÊNG (CHẠM ĐỂ THI TRIỂN VFX)", 10, FontStyle.Bold, new Color(1f, 0.88f, 0.38f), TextAnchor.MiddleLeft);
            SetAnchor(skHdr.rectTransform, new Vector2(0.03f, 0.84f), new Vector2(0.97f, 0.98f));

            Color[] skColors = {
                new Color(0.12f, 0.42f, 0.72f, 0.92f),
                new Color(0.14f, 0.56f, 0.38f, 0.92f),
                new Color(0.48f, 0.24f, 0.74f, 0.92f),
                new Color(0.88f, 0.46f, 0.08f, 0.96f)
            };
            for (int i = 0; i < 4; i++)
            {
                int skIdx = i;
                int col = i % 2;
                int row = i / 2;
                float x0 = col == 0 ? 0.02f : 0.51f;
                float x1 = col == 0 ? 0.49f : 0.98f;
                float y1 = row == 0 ? 0.81f : 0.41f;
                float y0 = row == 0 ? 0.44f : 0.04f;

                var card = MakeBox(skillBox.transform, "Skill_" + i, new Vector2(x0, y0), new Vector2(x1, y1), skColors[i]);
                _skillBtnBgs[i] = card.GetComponent<Image>();
                card.AddComponent<Button>().onClick.AddListener(() => CastPreviewSkill(skIdx));

                _skillTitleTexts[i] = MakeText(card.transform, "Kỹ năng " + (i + 1), 11, FontStyle.Bold, Color.white, TextAnchor.UpperLeft);
                SetAnchor(_skillTitleTexts[i].rectTransform, new Vector2(0.05f, 0.48f), new Vector2(0.96f, 0.94f));

                _skillDescTexts[i] = MakeText(card.transform, "Sát thương 100%", 9, FontStyle.Normal, new Color(0.92f, 0.96f, 1f), TextAnchor.LowerLeft);
                SetAnchor(_skillDescTexts[i].rectTransform, new Vector2(0.05f, 0.06f), new Vector2(0.96f, 0.50f));
            }

            // 2. BOTTOM BAR UNDER 3D STAGE: 3 ACTIVE SQUAD SLOTS (Bỏ Pet vào ô 1 / 2 / 3) + VÀO 3v3
            var teamBar = MakeBox(win.transform, "ActiveSquad3Bar", new Vector2(0.012f, 0.022f), new Vector2(0.615f, 0.142f), new Color(0.05f, 0.14f, 0.28f, 0.96f));
            for (int s = 0; s < 3; s++)
            {
                int slotIdx = s;
                float x0 = 0.012f + s * 0.245f;
                float x1 = x0 + 0.232f;
                var slotGo = MakeBox(teamBar.transform, "SquadSlot_" + s, new Vector2(x0, 0.08f), new Vector2(x1, 0.92f), new Color(0.09f, 0.24f, 0.46f, 0.96f));
                _teamSlotBgs[s] = slotGo.GetComponent<Image>();
                slotGo.AddComponent<Button>().onClick.AddListener(() => OnClickTeamSlot(slotIdx));

                var icoGo = new GameObject("Portrait", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(slotGo.transform, false);
                SetAnchor(icoGo.GetComponent<RectTransform>(), new Vector2(0.04f, 0.10f), new Vector2(0.36f, 0.90f));
                _teamSlotIcons[s] = icoGo.GetComponent<RawImage>();
                _teamSlotIcons[s].raycastTarget = false;

                _teamSlotLabels[s] = MakeText(slotGo.transform, $"Ô {s + 1}", 10, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(_teamSlotLabels[s].rectTransform, new Vector2(0.39f, 0.06f), new Vector2(0.96f, 0.94f));
            }

            // Direct "VÀO 3v3" button with Swords icon
            MakeIconButton(teamBar.transform, "VÀO 3v3", "Pokedex/BagIcons/item_25", "swords",
                new Vector2(0.755f, 0.08f), new Vector2(0.988f, 0.92f), new Color(0.68f, 0.18f, 0.78f, 1f), () =>
                {
                    PokeArena25DController.OpenArena3v3();
                });

            // 3. RIGHT PANEL: 4x4 PET GRID + REAL UPGRADE CONTROLS
            var rightPanel = MakeBox(win.transform, "RightPanel", new Vector2(0.625f, 0.022f), new Vector2(0.988f, 0.905f), new Color(0.05f, 0.14f, 0.28f, 0.96f));

            var gridGo = new GameObject("Pet16Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(rightPanel.transform, false);
            SetAnchor(gridGo.GetComponent<RectTransform>(), new Vector2(0.03f, 0.33f), new Vector2(0.97f, 0.98f));
            var glg = gridGo.GetComponent<GridLayoutGroup>();
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 4;
            glg.cellSize = new Vector2(72f, 70f);
            glg.spacing = new Vector2(6f, 6f);
            glg.childAlignment = TextAnchor.UpperCenter;

            _cardHighlightOverlays.Clear();
            for (int i = 0; i < Roster.Length; i++)
            {
                int idx = i; var p = Roster[i];
                Color rarCol = GetRarityColor(p.rarity);

                var card = new GameObject("P_" + p.slug, typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(gridGo.transform, false);
                var cardImg = card.GetComponent<Image>();
                cardImg.color = new Color(0.08f, 0.20f, 0.36f, 0.96f);

                var cRt2 = card.GetComponent<RectTransform>();
                card.GetComponent<Button>().onClick.AddListener(() =>
                {
                    _fx.PlayTapPunch(cRt2);
                    SelectPet(idx, PokePetProgressStore.GetFormTier(Roster[idx].slug));
                });

                var hd = new GameObject("H", typeof(RectTransform), typeof(Image));
                hd.transform.SetParent(card.transform, false);
                SetAnchor(hd.GetComponent<RectTransform>(), new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.96f));
                var hImg = hd.GetComponent<Image>();
                hImg.sprite = LoadSp("Pokedex/Heads/" + p.slug) ?? PokeUiIconHelper.GetIconSprite(null, "pokeball", rarCol);
                hImg.preserveAspect = true;
                hImg.raycastTarget = false;

                var tagStrip = MakeBox(card.transform, "Tag", new Vector2(0f, 0f), new Vector2(1f, 0.24f), new Color(0.02f, 0.06f, 0.14f, 0.88f));
                tagStrip.GetComponent<Image>().raycastTarget = false;
                var tagTxt = MakeText(tagStrip.transform, p.name.Length > 10 ? p.name.Substring(0, 9) + "…" : p.name, 8, FontStyle.Bold, rarCol, TextAnchor.MiddleCenter);
                Stretch(tagTxt.rectTransform, 0);

                // Clean top selection highlight bar (no thick clunky outline!)
                var hl = MakeBox(card.transform, "SelBar", new Vector2(0f, 0.92f), new Vector2(1f, 1f), rarCol);
                hl.GetComponent<Image>().raycastTarget = false;
                _cardHighlightOverlays.Add(hl.GetComponent<Image>());
            }

            _progressText = MakeText(rightPanel.transform, "Lv.10 • ★0 • Dạng Thường • Chọn Ô 1–3 rồi bấm Bỏ Vào Ô", 10, FontStyle.Bold, new Color(1f, 0.92f, 0.56f), TextAnchor.MiddleCenter);
            SetAnchor(_progressText.rectTransform, new Vector2(0.03f, 0.24f), new Vector2(0.97f, 0.32f));

            // 4 WORKING UPGRADE & SQUAD BUTTONS (2x2 clean grid, borderless icons)
            MakeIconButton(rightPanel.transform, "Bỏ vào Ô Đội", null, "pokeball",
                new Vector2(0.03f, 0.135f), new Vector2(0.49f, 0.235f), new Color(0.12f, 0.58f, 0.34f, 1f), PutSelectedPetInActiveSlot);

            MakeIconButton(rightPanel.transform, "Nâng Cấp (+5 Lv)", null, "evolve",
                new Vector2(0.51f, 0.135f), new Vector2(0.97f, 0.235f), new Color(0.14f, 0.50f, 0.88f, 1f), UpgradeSelectedPetLevel);

            var evoGo = MakeIconButton(rightPanel.transform, "Tiến Hóa 3D", "Pokedex/UI/pdx_badge_synergy", "star",
                new Vector2(0.03f, 0.025f), new Vector2(0.49f, 0.125f), new Color(0.94f, 0.62f, 0.10f, 1f), EvolveSelectedPet);
            _fx.StartButtonPulse(evoGo.GetComponent<RectTransform>());

            MakeIconButton(rightPanel.transform, "Đột Phá (+1 ★)", "Pokedex/UI/pdx_badge_overlord", "breakthrough",
                new Vector2(0.51f, 0.025f), new Vector2(0.97f, 0.125f), new Color(0.68f, 0.20f, 0.84f, 1f), BreakthroughSelectedPet);
        }

        private void OnClickTeamSlot(int slotIdx)
        {
            _activeTeamSlot = slotIdx;
            int petIdx = PokePetProgressStore.GetTeamSlotRosterIndex(slotIdx);
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            SelectPet(petIdx, PokePetProgressStore.GetFormTier(Roster[petIdx].slug));
            RefreshTeamSlotBar();
            ShowSkillBanner($"Đang chọn Ô ĐỘI HÌNH {slotIdx + 1}: {Roster[petIdx].name} — chọn Pet khác bên phải rồi bấm 'Bỏ vào Ô Đội' để thay!");
        }

        private void PutSelectedPetInActiveSlot()
        {
            var p = Roster[_selectedIndex];
            PokePetProgressStore.SetTeamSlot(_activeTeamSlot, _selectedIndex);
            RefreshTeamSlotBar();
            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            _fx?.PlayEvolutionFlash(_stageParent, new Color(0.24f, 0.92f, 0.56f, 0.65f));
            ShowSkillBanner($"ĐÃ BỎ {p.name.ToUpper()} VÀO Ô ĐỘI {_activeTeamSlot + 1}! (Sẵn sàng vào Đấu Trường 3v3)");
            MubiCommandBridge.Send("/xuatchien " + p.slug, $"Xuất chiến {p.name} (Ô {_activeTeamSlot + 1})");
        }

        private void UpgradeSelectedPetLevel()
        {
            var p = Roster[_selectedIndex];
            int newLv = PokePetProgressStore.LevelUp(p.slug, 5);
            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("lvup_" + p.slug, new Vector2(0.32f, 0.55f), new Color(0.28f, 0.88f, 1f));
            _fx?.PlayEvolutionFlash(_stageParent, new Color(0.28f, 0.88f, 1f, 0.65f));
            SelectPet(_selectedIndex, _previewTier);
            RefreshTeamSlotBar();
            ShowSkillBanner($"NÂNG CẤP THÀNH CÔNG! {p.name} đạt Lv.{newLv} — Chỉ số HP/ATK/DEF/SPD tăng mạnh!");
        }

        private void EvolveSelectedPet()
        {
            var p = Roster[_selectedIndex];
            int oldForm = PokePetProgressStore.GetFormTier(p.slug);
            int newForm = PokePetProgressStore.EvolveNextForm(p.slug);
            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("evo_" + p.slug, new Vector2(0.32f, 0.55f), new Color(1f, 0.84f, 0.20f));
            _fx?.PlayEvolutionFlash(_stageParent, new Color(1f, 0.84f, 0.20f, 0.85f));
            SelectPet(_selectedIndex, newForm);
            RefreshTeamSlotBar();
            string msg = newForm == oldForm
                ? $"{p.name} đã đạt dạng tiến hóa TỐI THƯỢNG ({PokePetProgressStore.GetFormLabel(newForm)})!"
                : $"TIẾN HÓA THÀNH CÔNG! {p.name} -> {PokePetProgressStore.GetFormLabel(newForm)} (Đổi Model 3D!)";
            ShowSkillBanner(msg);
            MubiCommandBridge.Send("/tiencappet " + p.slug, msg);
        }

        private void BreakthroughSelectedPet()
        {
            var p = Roster[_selectedIndex];
            int newStar = PokePetProgressStore.BreakthroughStar(p.slug);
            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("star_" + p.slug, new Vector2(0.32f, 0.55f), new Color(0.86f, 0.36f, 1f));
            _fx?.PlayEvolutionFlash(_stageParent, new Color(0.86f, 0.36f, 1f, 0.80f));
            SelectPet(_selectedIndex, _previewTier);
            RefreshTeamSlotBar();
            ShowSkillBanner($"ĐỘT PHÁ THÀNH CÔNG! {p.name} đạt ★{newStar} (+{newStar * 20}% toàn bộ chỉ số!)");
            MubiCommandBridge.Send("/ghep " + p.slug, $"Đột phá {p.name} ★{newStar}");
        }

        private void CastPreviewSkill(int skillIdx)
        {
            var p = Roster[_selectedIndex];
            var kit = PokePetProgressStore.GetSkillKitForSlug(p.slug);
            if (kit == null || kit.skills == null || skillIdx < 0 || skillIdx >= kit.skills.Length) return;
            var sk = kit.skills[skillIdx];

            MubiSkillVFXManager.Instance?.PlaySkillBurst(p.slug + "_" + skillIdx, new Vector2(0.32f, 0.56f), kit.themeColor);
            _fx?.PlayEvolutionFlash(_stageParent, new Color(kit.themeColor.r, kit.themeColor.g, kit.themeColor.b, sk.isUltimate ? 0.82f : 0.52f));
            ShowSkillBanner($"[{p.name}] THI TRIỂN: {sk.name} ({Mathf.RoundToInt(sk.dmgMult * 100)}% ST • {sk.effectNote})");
        }

        private void ShowSkillBanner(string text)
        {
            if (_skillBannerText == null) return;
            _skillBannerText.text = text;
            _skillBannerText.transform.parent.gameObject.SetActive(true);
            _skillBannerHideAt = Time.unscaledTime + 3.2f;
        }

        private void RefreshTeamSlotBar()
        {
            for (int s = 0; s < 3; s++)
            {
                int rIdx = PokePetProgressStore.GetTeamSlotRosterIndex(s);
                var p = Roster[rIdx];
                int lv = PokePetProgressStore.GetLevel(p.slug);
                int st = PokePetProgressStore.GetStars(p.slug);
                if (_teamSlotIcons[s] != null)
                {
                    _teamSlotIcons[s].texture = Resources.Load<Texture2D>("Pokedex/Heads/" + p.slug)
                        ?? PokeUiIconHelper.GetIconTexture(null, "pokeball", GetRarityColor(p.rarity));
                }
                if (_teamSlotLabels[s] != null)
                {
                    string shortName = p.name.Length > 11 ? p.name.Substring(0, 10) + "…" : p.name;
                    _teamSlotLabels[s].text = $"Ô {s + 1}: {shortName}\n<color=#FFD74A>Lv.{lv} ★{st}</color>";
                }
                if (_teamSlotBgs[s] != null)
                {
                    _teamSlotBgs[s].color = (s == _activeTeamSlot)
                        ? new Color(0.18f, 0.44f, 0.78f, 1f)
                        : new Color(0.08f, 0.20f, 0.38f, 0.96f);
                }
            }
        }

        private void SelectPet(int idx, int tier)
        {
            _selectedIndex = Mathf.Clamp(idx, 0, Roster.Length - 1);
            _previewTier = Mathf.Clamp(tier, 0, 2);
            var p = Roster[_selectedIndex];
            Color rarCol = GetRarityColor(p.rarity);
            int lv = PokePetProgressStore.GetLevel(p.slug);
            int st = PokePetProgressStore.GetStars(p.slug);
            int slotNum = PokePetProgressStore.FindSlotOfPet(_selectedIndex);

            _titleText.text = $"{p.name.ToUpper()}  <color=#7CE8FF>Lv.{lv}</color>  <color=#FFD74A>★{st}</color>";
            _stageText.text = $"{PokePetProgressStore.GetFormLabel(_previewTier)} • Kéo xoay 3D";
            _progressText.text = (slotNum >= 0 ? $"[Đang ở Ô Đội {slotNum + 1}] " : $"[Sẵn sàng bỏ vào Ô {_activeTeamSlot + 1}] ")
                + $"Lv.{lv}/100 • ★{st}/10 • {PokePetProgressStore.GetFormLabel(_previewTier)}";

            if (_rarityBadgeBg != null) _rarityBadgeBg.color = rarCol;
            if (_rarityBadgeText != null) _rarityBadgeText.text = p.rarity.ToUpper();

            for (int i = 0; i < _cardHighlightOverlays.Count; i++)
            {
                _cardHighlightOverlays[i].color = (i == _selectedIndex) ? Color.white : GetRarityColor(Roster[i].rarity);
            }

            // Element icons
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
                        le.preferredWidth = 28f; le.preferredHeight = 28f;
                        var eImg = eGo.GetComponent<Image>();
                        eImg.sprite = PokeUiIconHelper.GetElementSprite(p.elements[i]);
                        eImg.preserveAspect = true;
                        eImg.raycastTarget = false;
                    }
                }
            }

            // Scaled Live Stats
            PokePetProgressStore.ComputeScaledStats(p, _previewTier, out int hp, out int atk, out int def, out int spd);
            int[] stats = { hp, atk, def, spd };
            float[] maxRef = { 12000f, 12000f, 12000f, 2200f };
            for (int i = 0; i < 4; i++)
            {
                if (_statFills[i] != null)
                    _statFills[i].rectTransform.anchorMax = new Vector2(Mathf.Clamp(stats[i] / maxRef[i], 0.14f, 1f), 1f);
                if (_statValues[i] != null)
                    _statValues[i].text = stats[i].ToString("N0");
            }

            // 4 Signature Skills from PokeMonPetSkillsDB
            var kit = PokePetProgressStore.GetSkillKitForSlug(p.slug);
            if (kit != null && kit.skills != null)
            {
                for (int i = 0; i < 4 && i < kit.skills.Length; i++)
                {
                    var sk = kit.skills[i];
                    string tag = sk.isUltimate ? "★ NỘ" : (sk.isAoE ? "AoE" : $"Chiêu {i + 1}");
                    if (_skillTitleTexts[i] != null) _skillTitleTexts[i].text = $"[{tag}] {sk.name}";
                    if (_skillDescTexts[i] != null) _skillDescTexts[i].text = $"{Mathf.RoundToInt(sk.dmgMult * 100)}% ST • {sk.effectNote}";
                }
            }

            // 3D Stage Model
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
            go.AddComponent<Button>().onClick.AddListener(onClick);

            var ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(go.transform, false);
            SetAnchor(ic.GetComponent<RectTransform>(), new Vector2(0.05f, 0.14f), new Vector2(0.26f, 0.86f));
            var iImg = ic.GetComponent<Image>();
            iImg.sprite = PokeUiIconHelper.GetIconSprite(iconPath, fallbackKind, Color.white);
            iImg.preserveAspect = true;
            iImg.raycastTarget = false;

            var t = MakeText(go.transform, label, 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchor(t.rectTransform, new Vector2(0.26f, 0.04f), new Vector2(0.96f, 0.96f));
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
            t.text = txt; t.fontSize = sz; t.fontStyle = style; t.color = col; t.alignment = align; t.supportRichText = true;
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
