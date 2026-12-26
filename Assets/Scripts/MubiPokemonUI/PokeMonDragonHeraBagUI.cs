using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Dragon Hera-style Character, 10 Equipment Slots, Hành Trang (Bag) & Rương Đồ (Chest) UI.
    /// - Intercepts both top-left NRO Chest button (GameScr.actMenu) and NPC Chest (Panel.type == 2).
    /// - Shows LIVE animated 3D Companion Pokémon over holographic sci-fi pedestal in the center showcase!
    /// - 5 Tabs: HÀNH TRANG | RƯƠNG ĐỒ | THÔNG TIN | BANG HỘI | ĐỆ TỬ + "⚙ NRO" fallback button.
    /// </summary>
    public class PokeMonDragonHeraBagUI : MonoBehaviour
    {
        public static PokeMonDragonHeraBagUI Instance { get; private set; }
        public static bool AllowLegacyNroMenuOnce = false;

        private enum BagFilter { All = 0, Equip = 1, EggShard = 2, Item = 3 }

        private struct DisplayBagEntry
        {
            public bool isLiveItem;
            public bool isEquippedSlot;
            public bool isBoxItem;
            public int slotIndex;
            public int id;
            public int iconId;
            public string fullName;
            public string shortName;
            public string desc;
            public int qty;
            public Color rarityColor;
            public BagFilter filterBucket;
            public string fallbackIconPath;
            public string fallbackKind;
        }

        private static readonly string[] EquipSlotLabels =
        {
            "ÁO", "QUẦN", "GĂNG", "GIÀY", "RAĐA",
            "CẢI TRANG", "GIÁP TẬP", "ĐEO LƯNG", "CÁNH / PET", "VÁN BAY"
        };

        private static readonly (string label, string resIcon, string fallbackKind)[] FilterDefs =
        {
            ("Tất cả",       null,                          "bag"),
            ("Trang bị",     "Pokedex/BagIcons/item_01",    "equip"),
            ("Trứng & Mảnh", "Pokedex/UI/pdx_badge_synergy","egg"),
            ("Vật phẩm",     "Pokedex/BagIcons/item_30",    "gift"),
        };

        private static readonly Color FrameBlue = new Color(0.11f, 0.56f, 0.88f, 0.99f);
        private static readonly Color PanelDark = new Color(0.04f, 0.15f, 0.32f, 0.98f);
        private static readonly Color SlotBg = new Color(0.06f, 0.21f, 0.44f, 0.96f);
        private static readonly Color TabOrange = new Color(0.96f, 0.56f, 0.10f, 1f);
        private static readonly Color TabBlue = new Color(0.10f, 0.36f, 0.66f, 1f);

        private GameObject _root;
        private Canvas _canvas;
        private int _activeTopTab = 0; // 0=Hành Trang, 1=Rương Đồ, 2=Thông Tin, 3=Bang Hội, 4=Đệ Tử
        private BagFilter _activeFilter = BagFilter.All;

        private readonly List<Image> _topTabBgs = new List<Image>();
        private readonly List<Image> _filterTabBgs = new List<Image>();

        private readonly RawImage[] _equipSlotIcons = new RawImage[10];
        private readonly Text[] _equipSlotTexts = new Text[10];
        private readonly Image[] _equipSlotTopBars = new Image[10];

        private RawImage _centerPetPreview;
        private Text _centerHeroTitle;
        private Text _trainerStatsText;

        private GameObject _rightBagView;
        private GameObject _rightInfoView;
        private Text _rightInfoText;
        private Text _bagHeaderNote;
        private Transform _gridParent;

        private GameObject _detailPopup;
        private RawImage _detailIcon;
        private Text _detailName;
        private Text _detailDesc;
        private Text _detailUseBtnText;
        private GameObject _detailChestBtn;
        private Text _detailChestBtnText;
        private DisplayBagEntry _selectedEntry;

        private readonly List<(RawImage img, int iconId, Texture2D fallback)> _pendingSmallIcons = new List<(RawImage, int, Texture2D)>();
        private float _nextIconPollTime;

        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
        }

        private void Update()
        {
            if (!IsOpen) return;

            // Keep live 3D Companion Pokémon spinning gently inside the Dragon Hera center showcase!
            if (_centerPetPreview != null && DragonHeraPetUI.Roster.Length > 0)
            {
                int compIdx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
                var comp = DragonHeraPetUI.Roster[compIdx];
                int form = PokePetProgressStore.GetForm(comp.slug);
                var rt = PokeCompanion3DRig.Ensure().SyncAndGetTexture(comp, form, 1, 0f);
                if (rt != null && _centerPetPreview.texture != rt)
                    _centerPetPreview.texture = rt;
            }

            if (_pendingSmallIcons.Count == 0 || Time.unscaledTime < _nextIconPollTime) return;
            _nextIconPollTime = Time.unscaledTime + 0.35f;

            for (int i = _pendingSmallIcons.Count - 1; i >= 0; i--)
            {
                var p = _pendingSmallIcons[i];
                if (p.img == null) { _pendingSmallIcons.RemoveAt(i); continue; }
                if (TryApplySmallImage(p.img, p.iconId, false))
                    _pendingSmallIcons.RemoveAt(i);
            }
        }

        public static void Open(int tabIndex)
        {
            if (Instance == null)
            {
                var go = new GameObject("PokeMonDragonHeraBagUI_Host");
                DontDestroyOnLoad(go);
                Instance = go.AddComponent<PokeMonDragonHeraBagUI>();
            }
            Instance._activeTopTab = Mathf.Clamp(tabIndex, 0, 4);
            Instance.Open((Transform)null);
        }

        public void Open(Transform host = null)
        {
            PokeUiIconHelper.BeginOpenModal("PokeMonDragonHeraBagUI");
            if (_root == null) BuildUI();
            _root.SetActive(true);
            if (_canvas != null) { _canvas.overrideSorting = true; _canvas.sortingOrder = 999; }
            if (_detailPopup != null) _detailPopup.SetActive(false);

            RefreshEquipmentSlots();
            RefreshCenterPreviewAndStats();
            SelectTopTab(_activeTopTab);
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        public static void Close()
        {
            if (Instance != null)
            {
                if (Instance._detailPopup != null) Instance._detailPopup.SetActive(false);
                if (Instance._root != null) Instance._root.SetActive(false);
            }
            PokeUiIconHelper.OnModalClosed();
        }

        private void BuildUI()
        {
            var cgo = new GameObject("PokeDragonHeraBag_Canvas");
            DontDestroyOnLoad(cgo);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("DHBagRoot", typeof(RectTransform), typeof(Image));
            _root.transform.SetParent(cgo.transform, false);
            _root.GetComponent<Image>().color = new Color(0.01f, 0.04f, 0.11f, 0.86f);
            Stretch(_root.GetComponent<RectTransform>());

            // Authentic Dragon Hera Sky-Blue Outer Glossy Frame (centered 1160x640)
            var win = new GameObject("DHWindow", typeof(RectTransform), typeof(Image));
            win.transform.SetParent(_root.transform, false);
            var winImg = win.GetComponent<Image>();
            winImg.color = FrameBlue;
            var winOut = win.AddComponent<Outline>();
            winOut.effectColor = new Color(0.55f, 0.92f, 1f, 0.95f);
            winOut.effectDistance = new Vector2(2.5f, -2.5f);
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f);
            wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(1160f, 640f);

            // Top Header Strip with 5 Dragon Hera Tabs + Legacy NRO Menu + Close X
            var hdr = Box(win.transform, new Vector2(0f, 0.892f), new Vector2(1f, 1f), new Color(0.05f, 0.24f, 0.48f, 1f));
            string[] topTabs = { "HÀNH TRANG", "RƯƠNG ĐỒ", "THÔNG TIN", "BANG HỘI", "ĐỆ TỬ" };
            _topTabBgs.Clear();
            Sprite tabGoldSp = Resources.Load<Sprite>("Pokedex/UI/pdx_tab_wide_gold");
            Sprite tabBlueSp = Resources.Load<Sprite>("Pokedex/UI/pdx_tab_wide_blue");
            for (int i = 0; i < topTabs.Length; i++)
            {
                int idx = i;
                float x0 = 0.012f + i * 0.165f;
                float x1 = x0 + 0.158f;
                var tb = Box(hdr.transform, new Vector2(x0, 0.10f), new Vector2(x1, 0.90f), i == 0 ? TabOrange : TabBlue);
                var tbImg = tb.GetComponent<Image>();
                if (tabBlueSp != null && tabGoldSp != null)
                {
                    tbImg.sprite = i == 0 ? tabGoldSp : tabBlueSp;
                    tbImg.color = Color.white;
                }
                else
                {
                    var o = tb.AddComponent<Outline>(); o.effectColor = new Color(0.7f, 0.95f, 1f, 0.6f);
                }
                _topTabBgs.Add(tbImg);
                Label(tb.transform, topTabs[i], 13, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                tb.AddComponent<Button>().onClick.AddListener(() => SelectTopTab(idx));
            }

            // Compact "⚙ NRO" button for accessing Chức năng / Đổi khu / Cài đặt when needed
            var nroBtn = Box(hdr.transform, new Vector2(0.842f, 0.14f), new Vector2(0.928f, 0.86f), new Color(0.14f, 0.34f, 0.56f, 1f));
            var nroOut = nroBtn.AddComponent<Outline>(); nroOut.effectColor = new Color(0.55f, 0.88f, 1f, 0.8f);
            Label(nroBtn.transform, "⚙ NRO", 12, FontStyle.Bold, new Color(1f, 0.92f, 0.45f), TextAnchor.MiddleCenter);
            nroBtn.AddComponent<Button>().onClick.AddListener(() =>
            {
                Close();
                AllowLegacyNroMenuOnce = true;
                try { GameScr.gI().actMenu(); } catch { AllowLegacyNroMenuOnce = false; }
            });

            // Close X Icon Button
            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(hdr.transform, false);
            SetAnchor(closeGo.GetComponent<RectTransform>(), new Vector2(0.938f, 0.08f), new Vector2(0.992f, 0.92f));
            var cImg = closeGo.GetComponent<Image>();
            cImg.sprite = PokeUiIconHelper.GetIconSprite("Pokedex/UI/pdx_btn_close", "close", new Color(0.92f, 0.22f, 0.26f));
            cImg.preserveAspect = true;
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // ==================== LEFT PANEL: 10 REAL EQUIPMENT SLOTS + LIVE 3D COMPANION SHOWCASE ====================
            var left = Box(win.transform, new Vector2(0.012f, 0.020f), new Vector2(0.458f, 0.878f), PanelDark);
            left.AddComponent<Outline>().effectColor = new Color(0.35f, 0.82f, 1f, 0.7f);

            // Center Showcase with AAA Hologram Pedestal Backdrop + LIVE 3D Companion Pokémon!
            var centerBox = Box(left.transform, new Vector2(0.215f, 0.250f), new Vector2(0.785f, 0.976f), new Color(0.03f, 0.10f, 0.24f, 1f));
            centerBox.AddComponent<Outline>().effectColor = new Color(0.28f, 0.84f, 1f, 0.85f);

            var stageBgTex = Resources.Load<Texture2D>("UI/Pet7Tabs/tab_01_attribute");
            if (stageBgTex != null)
            {
                var bgGo = new GameObject("StageBackdrop", typeof(RectTransform), typeof(RawImage));
                bgGo.transform.SetParent(centerBox.transform, false);
                var bgRi = bgGo.GetComponent<RawImage>();
                bgRi.texture = stageBgTex;
                bgRi.uvRect = new Rect(0.10f, 0.06f, 0.48f, 0.88f); // Crops right onto the glowing circular hologram pedestal!
                bgRi.raycastTarget = false;
                Stretch(bgRi.rectTransform);
            }

            var petPreGo = new GameObject("CenterPet3DPreview", typeof(RectTransform), typeof(RawImage));
            petPreGo.transform.SetParent(centerBox.transform, false);
            _centerPetPreview = petPreGo.GetComponent<RawImage>();
            _centerPetPreview.raycastTarget = false;
            SetAnchor(_centerPetPreview.rectTransform, new Vector2(0.04f, 0.16f), new Vector2(0.96f, 0.94f));

            var heroBar = Box(centerBox.transform, new Vector2(0f, 0f), new Vector2(1f, 0.19f), new Color(0.02f, 0.07f, 0.18f, 0.88f));
            _centerHeroTitle = Label(heroBar.transform, "HUẤN LUYỆN VIÊN\nSức mạnh: 0", 11, FontStyle.Bold, new Color(1f, 0.92f, 0.36f), TextAnchor.MiddleCenter);

            // 10 REAL Equipment Slots (5 Left: 0..4, 5 Right: 5..9)
            for (int r = 0; r < 5; r++)
            {
                float y1 = 0.976f - r * 0.147f;
                float y0 = y1 - 0.133f;
                BuildEquipSlot(left.transform, r, new Vector2(0.018f, y0), new Vector2(0.202f, y1));
                BuildEquipSlot(left.transform, r + 5, new Vector2(0.798f, y0), new Vector2(0.982f, y1));
            }

            // Bottom Character Currency Card (Dragon Hera bright white-blue strip)
            var statCard = Box(left.transform, new Vector2(0.018f, 0.018f), new Vector2(0.982f, 0.232f), new Color(0.92f, 0.97f, 1f, 0.98f));
            statCard.AddComponent<Outline>().effectColor = new Color(0.18f, 0.54f, 0.86f, 1f);
            var avBox = Box(statCard.transform, new Vector2(0.02f, 0.10f), new Vector2(0.20f, 0.90f), new Color(0.14f, 0.44f, 0.78f, 1f));
            AddIconChild(avBox.transform, PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_btn_pokeball_gold", "pokeball", TabOrange),
                new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));

            _trainerStatsText = Label(statCard.transform, "POKÉMON TRAINER", 11, FontStyle.Bold, new Color(0.06f, 0.18f, 0.36f), TextAnchor.MiddleLeft);
            SetAnchor(_trainerStatsText.rectTransform, new Vector2(0.22f, 0.06f), new Vector2(0.98f, 0.94f));

            // ==================== RIGHT PANEL: BAG / CHEST GRID & INFO VIEWS ====================
            var right = Box(win.transform, new Vector2(0.468f, 0.020f), new Vector2(0.988f, 0.878f), PanelDark);
            right.AddComponent<Outline>().effectColor = new Color(0.35f, 0.82f, 1f, 0.7f);

            // --- TAB 0 (HÀNH TRANG) & TAB 1 (RƯƠNG ĐỒ): SHARED GRID VIEW ---
            _rightBagView = new GameObject("RightBagView", typeof(RectTransform));
            _rightBagView.transform.SetParent(right.transform, false);
            Stretch(_rightBagView.GetComponent<RectTransform>());

            _filterTabBgs.Clear();
            for (int i = 0; i < FilterDefs.Length; i++)
            {
                int fIdx = i;
                float x0 = 0.016f + i * 0.244f;
                float x1 = x0 + 0.234f;
                var ft = Box(_rightBagView.transform, new Vector2(x0, 0.900f), new Vector2(x1, 0.982f), i == 0 ? TabOrange : TabBlue);
                ft.AddComponent<Outline>().effectColor = new Color(0.45f, 0.85f, 1f, 0.55f);
                _filterTabBgs.Add(ft.GetComponent<Image>());
                ft.AddComponent<Button>().onClick.AddListener(() => SelectFilter((BagFilter)fIdx));

                AddIconChild(ft.transform, PokeUiIconHelper.GetIconTexture(FilterDefs[i].resIcon, FilterDefs[i].fallbackKind, TabOrange),
                    new Vector2(0.05f, 0.14f), new Vector2(0.26f, 0.86f));
                var ftLbl = Label(ft.transform, FilterDefs[i].label, 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(ftLbl.rectTransform, new Vector2(0.26f, 0.04f), new Vector2(0.97f, 0.96f));
            }

            var noteBar = Box(_rightBagView.transform, new Vector2(0.016f, 0.835f), new Vector2(0.984f, 0.892f), new Color(0.04f, 0.18f, 0.36f, 0.95f));
            _bagHeaderNote = Label(noteBar.transform, "HÀNH TRANG: Chạm ô vật phẩm để Xem / Mặc / Sử Dụng / Cất Rương", 11, FontStyle.Bold, new Color(0.70f, 0.95f, 1f), TextAnchor.MiddleCenter);

            var scrollGo = Box(_rightBagView.transform, new Vector2(0.016f, 0.018f), new Vector2(0.984f, 0.825f), new Color(0.03f, 0.11f, 0.24f, 0.98f));
            var srComp = scrollGo.AddComponent<ScrollRect>();
            srComp.horizontal = false; srComp.vertical = true; srComp.scrollSensitivity = 36f;

            var vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            vp.transform.SetParent(scrollGo.transform, false);
            vp.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            vp.GetComponent<Mask>().showMaskGraphic = false;
            Stretch(vp.GetComponent<RectTransform>());
            srComp.viewport = vp.GetComponent<RectTransform>();

            var content = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f); crt.anchorMax = new Vector2(1f, 1f); crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero; crt.offsetMax = Vector2.zero;

            var grid = content.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(104f, 96f);
            grid.spacing = new Vector2(9f, 9f);
            grid.padding = new RectOffset(12, 12, 10, 14);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            srComp.content = crt;
            _gridParent = content.transform;

            // --- TABS 2..4: INFO / CLAN / DISCIPLE VIEW ---
            _rightInfoView = Box(right.transform, new Vector2(0.018f, 0.018f), new Vector2(0.982f, 0.982f), new Color(0.03f, 0.11f, 0.24f, 0.98f));
            _rightInfoText = Label(_rightInfoView.transform, "", 14, FontStyle.Bold, Color.white, TextAnchor.UpperLeft);
            SetAnchor(_rightInfoText.rectTransform, new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.96f));

            var openPetBtn = Box(_rightInfoView.transform, new Vector2(0.04f, 0.03f), new Vector2(0.56f, 0.12f), new Color(0.14f, 0.56f, 0.34f));
            Label(openPetBtn.transform, "MỞ PET 7-TAB (ĐỔI / NÂNG CẤP PET 3D)", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            openPetBtn.AddComponent<Button>().onClick.AddListener(() =>
            {
                Close();
                var petUi = DragonHeraPetUI.Instance ?? FindObjectOfType<DragonHeraPetUI>();
                if (petUi == null) { var g = new GameObject("DragonHeraPetUI_Host"); DontDestroyOnLoad(g); petUi = g.AddComponent<DragonHeraPetUI>(); }
                petUi.Open(null, 0);
            });
            _rightInfoView.SetActive(false);

            BuildDetailPopup(win.transform);
            _root.SetActive(false);
        }

        private void BuildEquipSlot(Transform parent, int slotIdx, Vector2 aMin, Vector2 aMax)
        {
            var slotGo = Box(parent, aMin, aMax, SlotBg);
            var outl = slotGo.AddComponent<Outline>();
            outl.effectColor = new Color(0.32f, 0.78f, 1f, 0.65f);

            var bar = Box(slotGo.transform, new Vector2(0.06f, 0.93f), new Vector2(0.94f, 1f), new Color(0.25f, 0.65f, 0.95f));
            bar.GetComponent<Image>().raycastTarget = false;
            _equipSlotTopBars[slotIdx] = bar.GetComponent<Image>();

            var icoGo = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
            icoGo.transform.SetParent(slotGo.transform, false);
            var ri = icoGo.GetComponent<RawImage>();
            ri.raycastTarget = false;
            SetAnchor(ri.rectTransform, new Vector2(0.16f, 0.28f), new Vector2(0.84f, 0.90f));
            _equipSlotIcons[slotIdx] = ri;

            var lbl = Label(slotGo.transform, EquipSlotLabels[slotIdx], 8, FontStyle.Bold, new Color(0.90f, 0.96f, 1f), TextAnchor.MiddleCenter);
            SetAnchor(lbl.rectTransform, new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.28f));
            _equipSlotTexts[slotIdx] = lbl;

            int captured = slotIdx;
            slotGo.AddComponent<Button>().onClick.AddListener(() => OnClickEquipSlot(captured));
        }

        private void BuildDetailPopup(Transform parent)
        {
            _detailPopup = Box(parent, new Vector2(0.22f, 0.16f), new Vector2(0.78f, 0.84f), new Color(0.03f, 0.10f, 0.24f, 0.99f));
            _detailPopup.AddComponent<Outline>().effectColor = new Color(0.45f, 0.90f, 1f, 0.95f);

            var hdr = Box(_detailPopup.transform, new Vector2(0f, 0.84f), new Vector2(1f, 1f), new Color(0.08f, 0.28f, 0.56f, 1f));
            _detailName = Label(hdr.transform, "CHI TIẾT VẬT PHẨM", 15, FontStyle.Bold, new Color(1f, 0.92f, 0.34f), TextAnchor.MiddleCenter);

            var icoBox = Box(_detailPopup.transform, new Vector2(0.04f, 0.44f), new Vector2(0.28f, 0.80f), new Color(0.06f, 0.18f, 0.36f, 1f));
            var icoGo = new GameObject("DetailIcon", typeof(RectTransform), typeof(RawImage));
            icoGo.transform.SetParent(icoBox.transform, false);
            _detailIcon = icoGo.GetComponent<RawImage>();
            _detailIcon.raycastTarget = false;
            SetAnchor(_detailIcon.rectTransform, new Vector2(0.10f, 0.10f), new Vector2(0.90f, 0.90f));

            _detailDesc = Label(_detailPopup.transform, "", 13, FontStyle.Normal, Color.white, TextAnchor.UpperLeft);
            SetAnchor(_detailDesc.rectTransform, new Vector2(0.31f, 0.20f), new Vector2(0.96f, 0.80f));

            var useBtn = Box(_detailPopup.transform, new Vector2(0.04f, 0.04f), new Vector2(0.37f, 0.16f), new Color(0.14f, 0.66f, 0.36f));
            _detailUseBtnText = Label(useBtn.transform, "SỬ DỤNG / MẶC", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            useBtn.AddComponent<Button>().onClick.AddListener(OnConfirmUseOrEquip);

            _detailChestBtn = Box(_detailPopup.transform, new Vector2(0.39f, 0.04f), new Vector2(0.69f, 0.16f), new Color(0.86f, 0.50f, 0.10f));
            _detailChestBtnText = Label(_detailChestBtn.transform, "CẤT RƯƠNG", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            _detailChestBtn.AddComponent<Button>().onClick.AddListener(OnConfirmChestTransfer);

            var closePop = Box(_detailPopup.transform, new Vector2(0.71f, 0.04f), new Vector2(0.96f, 0.16f), new Color(0.76f, 0.20f, 0.24f));
            Label(closePop.transform, "ĐÓNG", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            closePop.AddComponent<Button>().onClick.AddListener(() => _detailPopup.SetActive(false));

            _detailPopup.SetActive(false);
        }

        private void RefreshEquipmentSlots()
        {
            _pendingSmallIcons.Clear();
            Item[] body = null;
            try { body = Char.myCharz()?.arrItemBody; } catch { }

            for (int i = 0; i < 10; i++)
            {
                Item it = (body != null && i < body.Length) ? body[i] : null;
                if (it != null && it.template != null)
                {
                    Color rCol = ResolveItemRarity(it);
                    _equipSlotTopBars[i].color = rCol;
                    _equipSlotTexts[i].text = Shorten(it.template.name, 10);
                    _equipSlotTexts[i].color = new Color(1f, 0.94f, 0.55f);
                    Texture2D fb = PokeUiIconHelper.GetIconTexture(null, "equip", rCol);
                    if (!TryApplySmallImage(_equipSlotIcons[i], it.template.iconID, true))
                    {
                        _equipSlotIcons[i].texture = fb;
                        _equipSlotIcons[i].uvRect = new Rect(0f, 0f, 1f, 1f);
                        _pendingSmallIcons.Add((_equipSlotIcons[i], it.template.iconID, fb));
                    }
                }
                else
                {
                    _equipSlotTopBars[i].color = new Color(0.22f, 0.42f, 0.66f);
                    _equipSlotTexts[i].text = EquipSlotLabels[i];
                    _equipSlotTexts[i].color = new Color(0.75f, 0.88f, 1f);
                    _equipSlotIcons[i].texture = PokeUiIconHelper.GetIconTexture(null, i < 5 ? "equip" : "swords", new Color(0.45f, 0.72f, 1f));
                    _equipSlotIcons[i].uvRect = new Rect(0f, 0f, 1f, 1f);
                }
            }
        }

        private void OnClickEquipSlot(int slotIdx)
        {
            try
            {
                var body = Char.myCharz()?.arrItemBody;
                if (body != null && slotIdx < body.Length && body[slotIdx] != null && body[slotIdx].template != null)
                {
                    ShowItemDetail(MakeLiveEntry(body[slotIdx], true, false, slotIdx));
                    return;
                }
            }
            catch { }
            ShowSimplePopup($"Ô {EquipSlotLabels[slotIdx]}", "Chưa mặc trang bị ở ô này.\nChọn trang bị ở bảng Hành Trang bên phải rồi bấm MẶC TRANG BỊ!");
        }

        private void RefreshCenterPreviewAndStats()
        {
            int compIdx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
            var comp = DragonHeraPetUI.Roster[compIdx];
            if (_centerPetPreview != null)
            {
                int form = PokePetProgressStore.GetForm(comp.slug);
                var rt = PokeCompanion3DRig.Ensure().SyncAndGetTexture(comp, form, 1, 0f);
                _centerPetPreview.texture = rt != null ? (Texture)rt : DragonHeraPetUI.LoadPetPortrait(comp);
                _centerPetPreview.uvRect = new Rect(0f, 0f, 1f, 1f);
            }

            try
            {
                var c = Char.myCharz();
                if (c != null)
                {
                    string cName = string.IsNullOrEmpty(c.cName) ? "POKÉMON TRAINER" : c.cName;
                    int goldBars = CountGoldBarsInBag();
                    if (_centerHeroTitle != null)
                        _centerHeroTitle.text = $"{cName} • Pet 3D: {comp.name}\n<color=#66FF88>Sức mạnh: {c.cPower:N0}</color>";
                    if (_trainerStatsText != null)
                        _trainerStatsText.text =
                            $"<b><color=#0B2A55>{cName}</color></b>  |  HP: {c.cHP:N0}/{c.cHPFull:N0}\n" +
                            $"Vàng: <color=#B86200>{c.xu:N0}</color> | Ngọc: <color=#0D7A3F>{c.luong:N0}</color> | Thỏi Vàng: <color=#C87800>{goldBars}</color>\n" +
                            $"<color=#1C5CA8>Chạm 10 ô trang bị hoặc vật phẩm để Mặc / Dùng / Cất Rương!</color>";
                    return;
                }
            }
            catch { }
        }

        public static int CountGoldBarsInBag()
        {
            int total = 0;
            try
            {
                var bag = Char.myCharz()?.arrItemBag;
                if (bag != null)
                {
                    for (int i = 0; i < bag.Length; i++)
                    {
                        var it = bag[i];
                        if (it != null && it.template != null && it.template.id == 457)
                            total += Mathf.Max(1, it.quantity);
                    }
                }
            }
            catch { }
            return total;
        }

        private void SelectTopTab(int idx)
        {
            _activeTopTab = Mathf.Clamp(idx, 0, 4);
            Sprite tabGoldSp = Resources.Load<Sprite>("Pokedex/UI/pdx_tab_wide_gold");
            Sprite tabBlueSp = Resources.Load<Sprite>("Pokedex/UI/pdx_tab_wide_blue");
            for (int i = 0; i < _topTabBgs.Count; i++)
            {
                if (tabGoldSp != null && tabBlueSp != null)
                {
                    _topTabBgs[i].sprite = (i == _activeTopTab) ? tabGoldSp : tabBlueSp;
                    _topTabBgs[i].color = Color.white;
                }
                else
                {
                    _topTabBgs[i].color = (i == _activeTopTab) ? TabOrange : TabBlue;
                }
            }

            if (_activeTopTab == 0 || _activeTopTab == 1)
            {
                _rightBagView.SetActive(true);
                _rightInfoView.SetActive(false);
                if (_bagHeaderNote != null)
                    _bagHeaderNote.text = _activeTopTab == 0
                        ? "HÀNH TRANG: Chạm ô vật phẩm để Xem / Mặc / Sử Dụng / Cất vào Rương Đồ"
                        : "RƯƠNG ĐỒ (arrItemBox): Chạm vật phẩm để Rút về Hành Trang";
                RefreshBagOrBoxGrid(_activeTopTab == 1);
            }
            else
            {
                _rightBagView.SetActive(false);
                _rightInfoView.SetActive(true);
                RefreshRightInfoTab(_activeTopTab);
            }
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        private void RefreshRightInfoTab(int tabIdx)
        {
            if (_rightInfoText == null) return;
            Char c = null;
            try { c = Char.myCharz(); } catch { }
            int compIdx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
            var comp = DragonHeraPetUI.Roster[compIdx];
            PokePetProgressStore.GetScaledStats(comp.slug, comp.hp, comp.atk, comp.def, comp.spd, out int pHp, out int pAtk, out int pDef, out int pSpd, out int pPwr);

            if (tabIdx == 2)
            {
                string nm = c != null && !string.IsNullOrEmpty(c.cName) ? c.cName : "Huấn Luyện Viên";
                _rightInfoText.text =
                    $"<size=18><color=#FFD700>THÔNG TIN NHÂN VẬT: {nm}</color></size>\n\n" +
                    (c != null
                        ? $"• Sức mạnh: <color=#66FF88>{c.cPower:N0}</color>   |   Tiềm năng: <color=#44EEFF>{c.cTiemNang:N0}</color>\n" +
                          $"• Sinh lực (HP): <color=#FF7777>{c.cHP:N0} / {c.cHPFull:N0}</color>   |   KI: <color=#66CCFF>{c.cMP:N0} / {c.cMPFull:N0}</color>\n" +
                          $"• Sức đánh: <color=#FFAA44>{c.cDamFull:N0}</color>   |   Giáp: <color=#88CCFF>{c.cDefull:N0}</color>   |   Chí mạng: <color=#FF66AA>{c.cCriticalFull}%</color>\n" +
                          $"• Vàng: <color=#FFD700>{c.xu:N0}</color>   |   Ngọc: <color=#66FF88>{c.luong:N0}</color>   |   Thỏi Vàng: <color=#FFCC33>{CountGoldBarsInBag()}</color>\n\n"
                        : "Chưa kết nối dữ liệu nhân vật.\n\n") +
                    $"<color=#FFD700>KHO MẢNH TIẾN HOÁ PET:</color>\n" +
                    $"• Mảnh Bá Chủ: <b>{PokePetProgressStore.ShardsBaChu}</b> / {PokePetProgressStore.ReqBaChuLive}\n" +
                    $"• Mảnh Cộng Hưởng: <b>{PokePetProgressStore.ShardsCongHuong}</b> / {PokePetProgressStore.ReqCongHuongLive}\n" +
                    $"• Mảnh Dynamax: <b>{PokePetProgressStore.ShardsDynamax}</b> / {PokePetProgressStore.ReqDynamaxLive}\n" +
                    $"• Đá EXP: {PokePetProgressStore.ExpStones}  |  Quả Berry: {PokePetProgressStore.Berries}  |  Sách KN: {PokePetProgressStore.SkillBooks}";
            }
            else if (tabIdx == 3)
            {
                string clanTxt = (c != null && c.clan != null)
                    ? $"• Tên Bang Hội: <color=#FFD700>{c.clan.name}</color>\n• Khẩu hiệu: {c.clan.slogan}\n• Cấp độ: {c.clan.level}  |  Thành viên: {c.clan.currMember}/{c.clan.maxMember}\n• Sức mạnh bang: {c.clan.powerPoint:N0}"
                    : "Bạn chưa gia nhập Bang Hội Pokémon nào.\nHãy gặp NPC Bang Hội để lập hoặc gia nhập Bang Hội săn Boss Cộng Hưởng!";
                _rightInfoText.text = $"<size=18><color=#FFD700>BANG HỘI POKÉMON</color></size>\n\n{clanTxt}";
            }
            else
            {
                Char petSrv = null;
                try { petSrv = Char.myPetz(); } catch { }
                string srvInfo = (petSrv != null && petSrv.cPower > 0)
                    ? $"• Đệ tử Server: <color=#66FF88>{petSrv.cName}</color> (Sức mạnh: {petSrv.cPower:N0}, HP: {petSrv.cHPFull:N0})\n  → Đã tự động hiển thị bằng mô hình Pokémon 3D trên bản đồ!\n\n"
                    : "• Chưa có Đệ Tử Server (hạ Boss rơi ngẫu nhiên), bạn vẫn đang dắt Pokémon 3D đi theo phụ!\n\n";

                _rightInfoText.text =
                    $"<size=18><color=#FFD700>ĐỆ TỬ & POKÉMON 3D ĐỒNG HÀNH</color></size>\n\n" +
                    srvInfo +
                    $"<color=#44EEFF>PET 3D ĐANG DẮT THEO:</color> <b>{comp.name}</b>\n" +
                    $"• Hình thái: <color=#FFD700>{PokePetProgressStore.GetFormLabel(PokePetProgressStore.GetForm(comp.slug))}</color>\n" +
                    $"• Cấp độ: Lv.{PokePetProgressStore.GetLevel(comp.slug)}  |  Đột phá: {PokePetProgressStore.GetStars(comp.slug)}★  |  Thân mật: Lv.{PokePetProgressStore.GetFriendship(comp.slug)}\n" +
                    $"• Chỉ số chiến đấu: HP {pHp:N0} | ATK {pAtk:N0} | DEF {pDef:N0} | SPD {pSpd:N0}\n" +
                    $"• Lực chiến: <color=#66FF88>{pPwr:N0}</color>  |  Theo phụ: {(PokePetProgressStore.IsCompanionFollowing ? "<color=#66FF88>ĐANG BẬT ✓</color>" : "<color=#FF6666>ĐANG TẮT</color>")}";
            }
        }

        private void SelectFilter(BagFilter filter)
        {
            _activeFilter = filter;
            for (int i = 0; i < _filterTabBgs.Count; i++)
                _filterTabBgs[i].color = (i == (int)filter) ? TabOrange : TabBlue;
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            RefreshBagOrBoxGrid(_activeTopTab == 1);
        }

        private void RefreshBagOrBoxGrid(bool isBox)
        {
            if (_gridParent == null) return;
            for (int i = _gridParent.childCount - 1; i >= 0; i--)
                Destroy(_gridParent.GetChild(i).gameObject);

            var list = new List<DisplayBagEntry>();
            try
            {
                var c = Char.myCharz();
                Item[] arr = isBox ? c?.arrItemBox : c?.arrItemBag;
                if (arr != null)
                {
                    for (int i = 0; i < arr.Length; i++)
                    {
                        Item it = arr[i];
                        if (it == null || it.template == null) continue;
                        var entry = MakeLiveEntry(it, false, isBox, i);
                        if (_activeFilter == BagFilter.All || entry.filterBucket == _activeFilter)
                            list.Add(entry);
                    }
                }
            }
            catch { }

            if (list.Count == 0)
            {
                var empty = Label(_gridParent, isBox ? "Rương đồ hiện đang trống." : "Hành trang không có vật phẩm trong mục này.", 14, FontStyle.Bold, new Color(0.80f, 0.90f, 1f), TextAnchor.MiddleCenter);
                empty.gameObject.AddComponent<LayoutElement>().minHeight = 60f;
                return;
            }

            foreach (var entry in list)
            {
                var captured = entry;
                var cell = new GameObject((isBox ? "Box_" : "Bag_") + entry.slotIndex, typeof(RectTransform), typeof(Image), typeof(Button));
                cell.transform.SetParent(_gridParent, false);
                cell.GetComponent<Image>().color = SlotBg;
                var cOut = cell.AddComponent<Outline>();
                cOut.effectColor = new Color(entry.rarityColor.r, entry.rarityColor.g, entry.rarityColor.b, 0.65f);

                var bar = Box(cell.transform, new Vector2(0.08f, 0.94f), new Vector2(0.92f, 1f), entry.rarityColor);
                bar.GetComponent<Image>().raycastTarget = false;

                var icoGo = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(cell.transform, false);
                var ri = icoGo.GetComponent<RawImage>();
                ri.raycastTarget = false;
                SetAnchor(ri.rectTransform, new Vector2(0.18f, 0.30f), new Vector2(0.82f, 0.91f));

                Texture2D fb = PokeUiIconHelper.GetIconTexture(entry.fallbackIconPath, entry.fallbackKind, entry.rarityColor);
                if (!TryApplySmallImage(ri, entry.iconId, true))
                {
                    ri.texture = fb;
                    ri.uvRect = new Rect(0f, 0f, 1f, 1f);
                    _pendingSmallIcons.Add((ri, entry.iconId, fb));
                }

                var lblBg = Box(cell.transform, new Vector2(0f, 0f), new Vector2(1f, 0.28f), new Color(0.02f, 0.08f, 0.20f, 0.88f));
                lblBg.GetComponent<Image>().raycastTarget = false;
                Label(lblBg.transform, entry.shortName, 9, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

                var qtyBg = Box(cell.transform, new Vector2(0.56f, 0.29f), new Vector2(0.97f, 0.49f), new Color(0.02f, 0.06f, 0.14f, 0.86f));
                qtyBg.GetComponent<Image>().raycastTarget = false;
                Label(qtyBg.transform, "x" + entry.qty, 9, FontStyle.Bold, new Color(1f, 0.92f, 0.30f), TextAnchor.MiddleRight);

                cell.GetComponent<Button>().onClick.AddListener(() => ShowItemDetail(captured));
            }
        }

        private static DisplayBagEntry MakeLiveEntry(Item it, bool isEquipped, bool isBox, int slotIdx)
        {
            int tid = it.template.id;
            int ttype = it.template.type;
            string nm = string.IsNullOrEmpty(it.template.name) ? ("Vật phẩm #" + tid) : it.template.name;

            BagFilter bucket = BagFilter.Item;
            string fbKind = "gift";
            if ((ttype >= 0 && ttype <= 5) || ttype == 11 || ttype == 23 || ttype == 32 || ttype == 35)
            {
                bucket = BagFilter.Equip; fbKind = "equip";
            }
            else if ((tid >= 3950 && tid <= 3965) || nm.IndexOf("Trứng", StringComparison.OrdinalIgnoreCase) >= 0 || nm.IndexOf("Mảnh", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                bucket = BagFilter.EggShard; fbKind = "egg";
            }

            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(it.template.description))
                sb.AppendLine(it.template.description);
            if (it.itemOption != null && it.itemOption.Length > 0)
            {
                sb.AppendLine("<color=#66FF88><b>CHỈ SỐ TRANG BỊ:</b></color>");
                for (int k = 0; k < it.itemOption.Length; k++)
                {
                    var opt = it.itemOption[k];
                    if (opt == null) continue;
                    string os = opt.getOptionString();
                    if (!string.IsNullOrEmpty(os))
                        sb.AppendLine("• <color=#FFD700>" + os + "</color>");
                }
            }
            sb.Append($"<color=#99CCFF>ID: {tid}  •  Số lượng: x{Mathf.Max(1, it.quantity)}</color>");

            return new DisplayBagEntry
            {
                isLiveItem = true,
                isEquippedSlot = isEquipped,
                isBoxItem = isBox,
                slotIndex = slotIdx,
                id = tid,
                iconId = it.template.iconID,
                fullName = nm,
                shortName = Shorten(nm, 12),
                desc = sb.ToString(),
                qty = Mathf.Max(1, it.quantity),
                rarityColor = ResolveItemRarity(it),
                filterBucket = bucket,
                fallbackIconPath = null,
                fallbackKind = fbKind
            };
        }

        private static Color ResolveItemRarity(Item it)
        {
            if (it == null || it.template == null) return Color.cyan;
            int opts = it.itemOption != null ? it.itemOption.Length : 0;
            if (opts >= 5 || it.template.id >= 3953 || it.template.id == 457) return new Color(1f, 0.84f, 0.22f);
            if (opts >= 3) return new Color(0.84f, 0.36f, 1f);
            if (opts >= 1) return new Color(0.28f, 0.82f, 1f);
            return new Color(0.32f, 0.90f, 0.56f);
        }

        private void ShowItemDetail(DisplayBagEntry entry)
        {
            _selectedEntry = entry;
            _detailPopup.SetActive(true);
            _detailName.text = entry.fullName;
            _detailDesc.text = entry.desc;
            if (entry.isBoxItem)
            {
                _detailUseBtnText.text = "RÚT VỀ TÚI";
                if (_detailChestBtn != null) _detailChestBtn.SetActive(false);
            }
            else if (entry.isEquippedSlot)
            {
                _detailUseBtnText.text = "THÁO TRANG BỊ";
                if (_detailChestBtn != null) { _detailChestBtn.SetActive(true); _detailChestBtnText.text = "CẤT RƯƠNG"; }
            }
            else
            {
                _detailUseBtnText.text = entry.filterBucket == BagFilter.Equip ? "MẶC TRANG BỊ" : "SỬ DỤNG NGAY";
                if (_detailChestBtn != null) { _detailChestBtn.SetActive(true); _detailChestBtnText.text = "CẤT RƯƠNG"; }
            }

            Texture2D fb = PokeUiIconHelper.GetIconTexture(entry.fallbackIconPath, entry.fallbackKind, entry.rarityColor);
            if (!TryApplySmallImage(_detailIcon, entry.iconId, true))
            {
                _detailIcon.texture = fb;
                _detailIcon.uvRect = new Rect(0f, 0f, 1f, 1f);
            }
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        private void ShowSimplePopup(string title, string msg)
        {
            _selectedEntry = default;
            _detailPopup.SetActive(true);
            _detailName.text = title;
            _detailDesc.text = msg;
            _detailUseBtnText.text = "ĐÃ HIỂU";
            if (_detailChestBtn != null) _detailChestBtn.SetActive(false);
            _detailIcon.texture = PokeUiIconHelper.GetIconTexture(null, "equip", Color.cyan);
            _detailIcon.uvRect = new Rect(0f, 0f, 1f, 1f);
        }

        private void OnConfirmUseOrEquip()
        {
            _detailPopup.SetActive(false);
            if (!_selectedEntry.isLiveItem) return;
            try
            {
                if (_selectedEntry.isBoxItem)
                    Service.gI().getItem(0, (sbyte)_selectedEntry.slotIndex); // BOX_BAG
                else if (_selectedEntry.isEquippedSlot)
                    Service.gI().getItem(5, (sbyte)_selectedEntry.slotIndex); // BODY_BAG
                else if (_selectedEntry.filterBucket == BagFilter.Equip)
                    Service.gI().getItem(4, (sbyte)_selectedEntry.slotIndex); // BAG_BODY
                else
                    Service.gI().useItem(0, 1, (sbyte)_selectedEntry.slotIndex, -1);
                MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            }
            catch { }
            Invoke(nameof(DelayedRefreshAfterAction), 0.35f);
        }

        private void OnConfirmChestTransfer()
        {
            _detailPopup.SetActive(false);
            if (!_selectedEntry.isLiveItem) return;
            try
            {
                if (_selectedEntry.isEquippedSlot)
                    Service.gI().getItem(3, (sbyte)_selectedEntry.slotIndex); // BODY_BOX
                else if (!_selectedEntry.isBoxItem)
                    Service.gI().getItem(1, (sbyte)_selectedEntry.slotIndex); // BAG_BOX
                MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            }
            catch { }
            Invoke(nameof(DelayedRefreshAfterAction), 0.35f);
        }

        private void DelayedRefreshAfterAction()
        {
            if (!IsOpen) return;
            RefreshEquipmentSlots();
            RefreshCenterPreviewAndStats();
            if (_activeTopTab == 0 || _activeTopTab == 1)
                RefreshBagOrBoxGrid(_activeTopTab == 1);
        }

        private static bool TryApplySmallImage(RawImage target, int iconId, bool requestIfMissing)
        {
            if (target == null || iconId < 0) return false;
            try
            {
                if (SmallImage.imgbig != null && SmallImage.smallImg != null
                    && iconId < SmallImage.smallImg.Length && SmallImage.smallImg[iconId] != null)
                {
                    int[] info = SmallImage.smallImg[iconId];
                    if (info.Length >= 5 && info[1] < 256 && info[2] < 256 && info[3] > 0 && info[3] < 256 && info[4] > 0 && info[4] < 256)
                    {
                        int bigIdx = info[0];
                        if (bigIdx >= 0 && bigIdx < SmallImage.imgbig.Length && SmallImage.imgbig[bigIdx] != null && SmallImage.imgbig[bigIdx].texture != null)
                        {
                            Texture2D atlas = SmallImage.imgbig[bigIdx].texture;
                            int z = Mathf.Max(1, mGraphics.zoomLevel);
                            float w = atlas.width, h = atlas.height;
                            float rx = (info[1] * z) / w;
                            float rw = (info[3] * z) / w;
                            float rh = (info[4] * z) / h;
                            float ry = 1f - ((info[2] * z) / h) - rh;
                            if (rw > 0.001f && rh > 0.001f)
                            {
                                target.texture = atlas;
                                target.uvRect = new Rect(rx, ry, rw, rh);
                                return true;
                            }
                        }
                    }
                }
                if (SmallImage.imgNew != null && iconId >= 0 && iconId < SmallImage.imgNew.Length)
                {
                    var s = SmallImage.imgNew[iconId];
                    if (s != null && s.img != null && s.img.texture != null && s.img.texture.width > 2 && s.img.texture.height > 2)
                    {
                        target.texture = s.img.texture;
                        target.uvRect = new Rect(0f, 0f, 1f, 1f);
                        return true;
                    }
                    if (requestIfMissing) SmallImage.createImage(iconId);
                }
            }
            catch { }
            return false;
        }

        private static string Shorten(string s, int max) => (string.IsNullOrEmpty(s) || s.Length <= max) ? s : (s.Substring(0, max - 1) + "…");

        private static void AddIconChild(Transform parent, Texture2D tex, Vector2 aMin, Vector2 aMax)
        {
            if (tex == null) return;
            var go = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(parent, false);
            var ri = go.GetComponent<RawImage>();
            ri.texture = tex; ri.raycastTarget = false;
            SetAnchor(ri.rectTransform, aMin, aMax);
        }

        private static GameObject Box(Transform parent, Vector2 aMin, Vector2 aMax, Color bg)
        {
            var go = new GameObject("DHBox", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            SetAnchor(go.GetComponent<RectTransform>(), aMin, aMax);
            return go;
        }

        private static Text Label(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(p, false);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al; t.supportRichText = true; t.raycastTarget = false;
            Stretch(t.rectTransform);
            return t;
        }

        private static void SetAnchor(RectTransform rt, Vector2 aMin, Vector2 aMax)
        {
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rt) => SetAnchor(rt, Vector2.zero, Vector2.one);
    }
}
