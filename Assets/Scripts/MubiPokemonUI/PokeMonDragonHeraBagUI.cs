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
    /// Dragon Hera-style Character, Equipment (10 real arrItemBody slots) & Bag UI.
    /// - Fixed centered 1140x620 layout inside 1280x720 reference canvas (zero distortion on ultra-wide phones).
    /// - Reads REAL equipped items from Char.myCharz().arrItemBody[0..9] with SmallImage icons & full ItemOption stats.
    /// - Reads REAL bag items from Char.myCharz().arrItemBag with Equip / Use / Unequip via Service.gI().
    /// - All 4 Top Tabs (HÀNH TRANG | THÔNG TIN | BANG HỘI | ĐỆ TỬ) display real live data.
    /// </summary>
    public class PokeMonDragonHeraBagUI : MonoBehaviour
    {
        public static PokeMonDragonHeraBagUI Instance { get; private set; }

        private enum BagFilter { All = 0, Equip = 1, EggShard = 2, Item = 3 }

        private struct DisplayBagEntry
        {
            public bool isLiveItem;
            public bool isEquippedSlot;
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

        private static readonly Color FrameBlue = new Color(0.06f, 0.28f, 0.56f, 0.99f);
        private static readonly Color PanelDark = new Color(0.04f, 0.14f, 0.30f, 0.98f);
        private static readonly Color SlotBg = new Color(0.07f, 0.22f, 0.44f, 0.96f);
        private static readonly Color TabOrange = new Color(0.95f, 0.54f, 0.10f, 1f);
        private static readonly Color TabBlue = new Color(0.12f, 0.38f, 0.68f, 1f);

        private GameObject _root;
        private Canvas _canvas;
        private int _activeTopTab = 0;
        private BagFilter _activeFilter = BagFilter.All;

        private readonly List<Image> _topTabBgs = new List<Image>();
        private readonly List<Image> _filterTabBgs = new List<Image>();

        // Left Equipment slots (10 live slots bound to Char.myCharz().arrItemBody)
        private readonly RawImage[] _equipSlotIcons = new RawImage[10];
        private readonly Text[] _equipSlotTexts = new Text[10];
        private readonly Image[] _equipSlotTopBars = new Image[10];
        private readonly Button[] _equipSlotBtns = new Button[10];

        private RawImage _centerPetPreview;
        private Text _centerHeroTitle;
        private Text _trainerStatsText;

        // Right views for the 4 top tabs
        private GameObject _rightBagView;
        private GameObject _rightInfoView;
        private Text _rightInfoText;
        private Transform _gridParent;

        // Detail Popup
        private GameObject _detailPopup;
        private RawImage _detailIcon;
        private Text _detailName;
        private Text _detailDesc;
        private Text _detailUseBtnText;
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
            if (!IsOpen || _pendingSmallIcons.Count == 0) return;
            if (Time.unscaledTime < _nextIconPollTime) return;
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
            Instance._activeTopTab = Mathf.Clamp(tabIndex, 0, 3);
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
            _root.GetComponent<Image>().color = new Color(0.02f, 0.05f, 0.12f, 0.86f);
            Stretch(_root.GetComponent<RectTransform>());

            // Perfectly centered 1140x628 Dragon Hera Window (never misaligned on 20:9 phones!)
            var win = new GameObject("DHWindow", typeof(RectTransform), typeof(Image));
            win.transform.SetParent(_root.transform, false);
            win.GetComponent<Image>().color = FrameBlue;
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f);
            wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(1140f, 628f);

            // Top Header Strip with 4 balanced tabs + Close X
            var hdr = Box(win.transform, new Vector2(0f, 0.895f), new Vector2(1f, 1f), new Color(0.04f, 0.18f, 0.38f, 1f));
            string[] topTabs = { "HÀNH TRANG", "THÔNG TIN", "BANG HỘI", "ĐỆ TỬ" };
            _topTabBgs.Clear();
            for (int i = 0; i < topTabs.Length; i++)
            {
                int idx = i;
                float x0 = 0.015f + i * 0.215f;
                float x1 = x0 + 0.205f;
                var tb = Box(hdr.transform, new Vector2(x0, 0.12f), new Vector2(x1, 0.88f), i == 0 ? TabOrange : TabBlue);
                _topTabBgs.Add(tb.GetComponent<Image>());
                Label(tb.transform, topTabs[i], 14, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                tb.AddComponent<Button>().onClick.AddListener(() => SelectTopTab(idx));
            }

            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(hdr.transform, false);
            SetAnchor(closeGo.GetComponent<RectTransform>(), new Vector2(0.935f, 0.12f), new Vector2(0.988f, 0.88f));
            closeGo.GetComponent<Image>().color = new Color(0.84f, 0.18f, 0.24f, 1f);
            Label(closeGo.transform, "✕", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // ==================== LEFT PANEL: 10 REAL EQUIPMENT SLOTS + HERO/COMPANION ====================
            var left = Box(win.transform, new Vector2(0.014f, 0.022f), new Vector2(0.455f, 0.880f), PanelDark);

            // Center Showcase (Clean deep-space backdrop + active Companion Pokémon + Hero Name)
            var centerBox = Box(left.transform, new Vector2(0.22f, 0.255f), new Vector2(0.78f, 0.975f), new Color(0.03f, 0.10f, 0.24f, 1f));
            var petPreGo = new GameObject("CenterPetPreview", typeof(RectTransform), typeof(RawImage));
            petPreGo.transform.SetParent(centerBox.transform, false);
            _centerPetPreview = petPreGo.GetComponent<RawImage>();
            _centerPetPreview.raycastTarget = false;
            SetAnchor(_centerPetPreview.rectTransform, new Vector2(0.14f, 0.22f), new Vector2(0.86f, 0.88f));

            var heroBar = Box(centerBox.transform, new Vector2(0f, 0f), new Vector2(1f, 0.21f), new Color(0.02f, 0.06f, 0.16f, 0.92f));
            _centerHeroTitle = Label(heroBar.transform, "HUẤN LUYỆN VIÊN\nSức mạnh: 0", 11, FontStyle.Bold, new Color(1f, 0.92f, 0.36f), TextAnchor.MiddleCenter);

            // 10 REAL Equipment Slots (5 Left: 0..4, 5 Right: 5..9)
            for (int r = 0; r < 5; r++)
            {
                float y1 = 0.975f - r * 0.146f;
                float y0 = y1 - 0.132f;
                BuildEquipSlot(left.transform, r, new Vector2(0.02f, y0), new Vector2(0.205f, y1));
                BuildEquipSlot(left.transform, r + 5, new Vector2(0.795f, y0), new Vector2(0.98f, y1));
            }

            // Bottom Character Currency & Quick Stats Card
            var statCard = Box(left.transform, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.235f), new Color(0.06f, 0.20f, 0.40f, 0.98f));
            var avBox = Box(statCard.transform, new Vector2(0.02f, 0.10f), new Vector2(0.20f, 0.90f), new Color(0.04f, 0.13f, 0.28f, 0.95f));
            AddIconChild(avBox.transform, PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_btn_pokeball_gold", "pokeball", TabOrange),
                new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f));

            _trainerStatsText = Label(statCard.transform, "POKÉMON TRAINER", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetAnchor(_trainerStatsText.rectTransform, new Vector2(0.22f, 0.06f), new Vector2(0.98f, 0.94f));

            // ==================== RIGHT PANEL: BAG GRID (TAB 0) & INFO VIEWS (TABS 1..3) ====================
            var right = Box(win.transform, new Vector2(0.468f, 0.022f), new Vector2(0.986f, 0.880f), PanelDark);

            // --- TAB 0: BAG VIEW ---
            _rightBagView = new GameObject("RightBagView", typeof(RectTransform));
            _rightBagView.transform.SetParent(right.transform, false);
            Stretch(_rightBagView.GetComponent<RectTransform>());

            _filterTabBgs.Clear();
            for (int i = 0; i < FilterDefs.Length; i++)
            {
                int fIdx = i;
                float x0 = 0.018f + i * 0.244f;
                float x1 = x0 + 0.232f;
                var ft = Box(_rightBagView.transform, new Vector2(x0, 0.895f), new Vector2(x1, 0.98f), i == 0 ? TabOrange : TabBlue);
                _filterTabBgs.Add(ft.GetComponent<Image>());
                ft.AddComponent<Button>().onClick.AddListener(() => SelectFilter((BagFilter)fIdx));

                AddIconChild(ft.transform, PokeUiIconHelper.GetIconTexture(FilterDefs[i].resIcon, FilterDefs[i].fallbackKind, TabOrange),
                    new Vector2(0.05f, 0.14f), new Vector2(0.26f, 0.86f));
                var ftLbl = Label(ft.transform, FilterDefs[i].label, 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(ftLbl.rectTransform, new Vector2(0.26f, 0.04f), new Vector2(0.97f, 0.96f));
            }

            var scrollGo = Box(_rightBagView.transform, new Vector2(0.018f, 0.02f), new Vector2(0.982f, 0.88f), new Color(0.03f, 0.11f, 0.24f, 0.98f));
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

            // Exact symmetric 5-column math for 568px right scroll viewport: 5*102 + 4*9 + 2*11 = 568px!
            var grid = content.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(102f, 94f);
            grid.spacing = new Vector2(9f, 9f);
            grid.padding = new RectOffset(11, 11, 10, 14);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            srComp.content = crt;
            _gridParent = content.transform;

            // --- TABS 1..3: INFO / CLAN / DISCIPLE VIEW ---
            _rightInfoView = Box(right.transform, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.98f), new Color(0.03f, 0.11f, 0.24f, 0.98f));
            _rightInfoText = Label(_rightInfoView.transform, "", 14, FontStyle.Bold, Color.white, TextAnchor.UpperLeft);
            SetAnchor(_rightInfoText.rectTransform, new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.96f));

            var openPetBtn = Box(_rightInfoView.transform, new Vector2(0.04f, 0.03f), new Vector2(0.52f, 0.12f), new Color(0.14f, 0.56f, 0.34f));
            Label(openPetBtn.transform, "MỞ PET 7-TAB (ĐỔI / NÂNG CẤP PET)", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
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
            var bar = Box(slotGo.transform, new Vector2(0.06f, 0.93f), new Vector2(0.94f, 1f), new Color(0.25f, 0.65f, 0.95f));
            bar.GetComponent<Image>().raycastTarget = false;
            _equipSlotTopBars[slotIdx] = bar.GetComponent<Image>();

            var icoGo = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
            icoGo.transform.SetParent(slotGo.transform, false);
            var ri = icoGo.GetComponent<RawImage>();
            ri.raycastTarget = false;
            SetAnchor(ri.rectTransform, new Vector2(0.18f, 0.28f), new Vector2(0.82f, 0.90f));
            _equipSlotIcons[slotIdx] = ri;

            var lbl = Label(slotGo.transform, EquipSlotLabels[slotIdx], 8, FontStyle.Bold, new Color(0.88f, 0.95f, 1f), TextAnchor.MiddleCenter);
            SetAnchor(lbl.rectTransform, new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.28f));
            _equipSlotTexts[slotIdx] = lbl;

            int captured = slotIdx;
            var btn = slotGo.AddComponent<Button>();
            btn.onClick.AddListener(() => OnClickEquipSlot(captured));
            _equipSlotBtns[slotIdx] = btn;
        }

        private void BuildDetailPopup(Transform parent)
        {
            _detailPopup = Box(parent, new Vector2(0.24f, 0.16f), new Vector2(0.76f, 0.84f), new Color(0.03f, 0.10f, 0.24f, 0.99f));
            var hdr = Box(_detailPopup.transform, new Vector2(0f, 0.84f), new Vector2(1f, 1f), new Color(0.08f, 0.26f, 0.52f, 1f));
            _detailName = Label(hdr.transform, "CHI TIẾT TRANG BỊ / VẬT PHẨM", 15, FontStyle.Bold, new Color(1f, 0.90f, 0.34f), TextAnchor.MiddleCenter);

            var icoBox = Box(_detailPopup.transform, new Vector2(0.04f, 0.44f), new Vector2(0.28f, 0.80f), new Color(0.06f, 0.18f, 0.36f, 1f));
            var icoGo = new GameObject("DetailIcon", typeof(RectTransform), typeof(RawImage));
            icoGo.transform.SetParent(icoBox.transform, false);
            _detailIcon = icoGo.GetComponent<RawImage>();
            _detailIcon.raycastTarget = false;
            SetAnchor(_detailIcon.rectTransform, new Vector2(0.10f, 0.10f), new Vector2(0.90f, 0.90f));

            _detailDesc = Label(_detailPopup.transform, "", 13, FontStyle.Normal, Color.white, TextAnchor.UpperLeft);
            SetAnchor(_detailDesc.rectTransform, new Vector2(0.31f, 0.20f), new Vector2(0.96f, 0.80f));

            var useBtn = Box(_detailPopup.transform, new Vector2(0.06f, 0.04f), new Vector2(0.52f, 0.16f), new Color(0.16f, 0.66f, 0.36f));
            _detailUseBtnText = Label(useBtn.transform, "SỬ DỤNG / MẶC", 13, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            useBtn.AddComponent<Button>().onClick.AddListener(OnConfirmUseOrEquip);

            var closePop = Box(_detailPopup.transform, new Vector2(0.56f, 0.04f), new Vector2(0.94f, 0.16f), new Color(0.76f, 0.20f, 0.24f));
            Label(closePop.transform, "ĐÓNG", 13, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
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
                    _equipSlotTexts[i].text = Shorten(it.template.name, 11);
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
                    _equipSlotTopBars[i].color = new Color(0.22f, 0.38f, 0.56f, 0.65f);
                    _equipSlotTexts[i].text = EquipSlotLabels[i];
                    _equipSlotIcons[i].texture = PokeUiIconHelper.GetIconTexture(null, i < 5 ? "equip" : "star", new Color(0.35f, 0.55f, 0.78f));
                    _equipSlotIcons[i].uvRect = new Rect(0f, 0f, 1f, 1f);
                }
            }
        }

        private void OnClickEquipSlot(int slotIdx)
        {
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            Item it = null;
            try
            {
                var body = Char.myCharz()?.arrItemBody;
                if (body != null && slotIdx < body.Length) it = body[slotIdx];
            }
            catch { }

            if (it == null || it.template == null)
            {
                ShowSimplePopup($"Ô TRANG BỊ: {EquipSlotLabels[slotIdx]}", "Hiện chưa mặc trang bị ở ô này.\nHãy chọn trang bị ở tab Hành Trang bên phải để mặc!");
                return;
            }

            var entry = MakeLiveEntry(it, true, slotIdx);
            ShowItemDetail(entry);
        }

        private void RefreshCenterPreviewAndStats()
        {
            int compIdx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
            var comp = DragonHeraPetUI.Roster[compIdx];
            if (_centerPetPreview != null) _centerPetPreview.texture = DragonHeraPetUI.LoadPetPortrait(comp);

            try
            {
                var c = Char.myCharz();
                if (c != null)
                {
                    string cName = string.IsNullOrEmpty(c.cName) ? "POKÉMON TRAINER" : c.cName;
                    if (_centerHeroTitle != null)
                        _centerHeroTitle.text = $"{cName}  •  Đệ Pet: {comp.name}\n<color=#66FF88>Sức mạnh: {c.cPower:N0}</color>";
                    if (_trainerStatsText != null)
                        _trainerStatsText.text =
                            $"<b><color=#FFD700>{cName}</color></b>  |  HP: {c.cHP:N0}/{c.cHPFull:N0}\n" +
                            $"Vàng: <color=#FFD700>{c.xu:N0}</color>  |  Ngọc: <color=#66FF88>{c.luong:N0}</color>\n" +
                            $"<color=#88DDFF>Chạm 10 ô trang bị hoặc đồ bên phải để Xem / Mặc / Tháo!</color>";
                    return;
                }
            }
            catch { }
        }

        private void SelectTopTab(int idx)
        {
            _activeTopTab = Mathf.Clamp(idx, 0, 3);
            for (int i = 0; i < _topTabBgs.Count; i++)
                _topTabBgs[i].color = (i == _activeTopTab) ? TabOrange : TabBlue;

            if (_activeTopTab == 0)
            {
                _rightBagView.SetActive(true);
                _rightInfoView.SetActive(false);
                RefreshBagGrid();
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

            if (tabIdx == 1)
            {
                string nm = c != null && !string.IsNullOrEmpty(c.cName) ? c.cName : "Huấn Luyện Viên";
                _rightInfoText.text =
                    $"<size=18><color=#FFD700>THÔNG TIN NHÂN VẬT: {nm}</color></size>\n\n" +
                    (c != null
                        ? $"• Sức mạnh: <color=#66FF88>{c.cPower:N0}</color>\n" +
                          $"• Tiềm năng: <color=#44EEFF>{c.cTiemNang:N0}</color>\n" +
                          $"• Sinh lực (HP): <color=#FF7777>{c.cHP:N0} / {c.cHPFull:N0}</color>\n" +
                          $"• Năng lượng (KI): <color=#66CCFF>{c.cMP:N0} / {c.cMPFull:N0}</color>\n" +
                          $"• Sức đánh: <color=#FFAA44>{c.cDamFull:N0}</color>   |   Giáp: <color=#88CCFF>{c.cDefull:N0}</color>   |   Chí mạng: <color=#FF66AA>{c.cCriticalFull}%</color>\n" +
                          $"• Vàng: <color=#FFD700>{c.xu:N0}</color>   |   Ngọc: <color=#66FF88>{c.luong:N0}</color>\n\n"
                        : "Chưa kết nối dữ liệu nhân vật.\n\n") +
                    $"<color=#FFD700>KHO MẢNH TIẾN HOÁ PET:</color>\n" +
                    $"• Mảnh Bá Chủ: <b>{PokePetProgressStore.ShardsBaChu}</b> / 300\n" +
                    $"• Mảnh Cộng Hưởng: <b>{PokePetProgressStore.ShardsCongHuong}</b> / 300\n" +
                    $"• Mảnh Dynamax: <b>{PokePetProgressStore.ShardsDynamax}</b> / 1000\n" +
                    $"• Đá EXP: {PokePetProgressStore.ExpStones}  |  Quả Berry: {PokePetProgressStore.Berries}  |  Sách KN: {PokePetProgressStore.SkillBooks}";
            }
            else if (tabIdx == 2)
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
                    ? $"• Đệ tử Server: <color=#66FF88>{petSrv.cName}</color> (Sức mạnh: {petSrv.cPower:N0}, HP: {petSrv.cHPFull:N0})\n  → Đã tự động thay thế model trên bản đồ thành Pokémon đồng hành!\n\n"
                    : "• Bạn chưa có Đệ Tử Server (săn Boss nhận ngẫu nhiên), nhưng vẫn có thể dắt Pet Pokémon đi theo phụ ngay!\n\n";

                _rightInfoText.text =
                    $"<size=18><color=#FFD700>ĐỆ TỬ & POKÉMON ĐỒNG HÀNH</color></size>\n\n" +
                    srvInfo +
                    $"<color=#44EEFF>PET ĐANG DẮT THEO PHỤ:</color> <b>{comp.name}</b>\n" +
                    $"• Hình thái: <color=#FFD700>{PokePetProgressStore.GetFormLabel(PokePetProgressStore.GetForm(comp.slug))}</color>\n" +
                    $"• Cấp độ: Lv.{PokePetProgressStore.GetLevel(comp.slug)}  |  Đột phá: {PokePetProgressStore.GetStars(comp.slug)}★  |  Thân mật: Lv.{PokePetProgressStore.GetFriendship(comp.slug)}\n" +
                    $"• Chỉ số chiến đấu: HP {pHp:N0} | ATK {pAtk:N0} | DEF {pDef:N0} | SPD {pSpd:N0}\n" +
                    $"• Lực chiến: <color=#66FF88>{pPwr:N0}</color>  |  Trạng thái theo phụ: {(PokePetProgressStore.IsCompanionFollowing ? "<color=#66FF88>ĐANG BẬT ✓</color>" : "<color=#FF6666>ĐANG TẮT</color>")}";
            }
        }

        private void SelectFilter(BagFilter filter)
        {
            _activeFilter = filter;
            for (int i = 0; i < _filterTabBgs.Count; i++)
                _filterTabBgs[i].color = (i == (int)filter) ? TabOrange : TabBlue;
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            RefreshBagGrid();
        }

        private void RefreshBagGrid()
        {
            if (_gridParent == null) return;
            for (int i = _gridParent.childCount - 1; i >= 0; i--)
                Destroy(_gridParent.GetChild(i).gameObject);

            var list = new List<DisplayBagEntry>();
            try
            {
                var c = Char.myCharz();
                if (c != null && c.arrItemBag != null)
                {
                    for (int i = 0; i < c.arrItemBag.Length; i++)
                    {
                        Item it = c.arrItemBag[i];
                        if (it == null || it.template == null) continue;
                        var entry = MakeLiveEntry(it, false, i);
                        if (_activeFilter == BagFilter.All || entry.filterBucket == _activeFilter)
                            list.Add(entry);
                    }
                }
            }
            catch { }

            if (list.Count == 0)
            {
                var empty = Label(_gridParent, "Hành trang hiện không có vật phẩm trong mục này.", 14, FontStyle.Bold, new Color(0.80f, 0.90f, 1f), TextAnchor.MiddleCenter);
                empty.gameObject.AddComponent<LayoutElement>().minHeight = 60f;
                return;
            }

            foreach (var entry in list)
            {
                var captured = entry;
                var cell = new GameObject("Bag_" + entry.slotIndex, typeof(RectTransform), typeof(Image), typeof(Button));
                cell.transform.SetParent(_gridParent, false);
                cell.GetComponent<Image>().color = SlotBg;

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

        private static DisplayBagEntry MakeLiveEntry(Item it, bool isEquipped, int slotIdx)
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
            if (opts >= 5 || it.template.id >= 3953) return new Color(1f, 0.84f, 0.22f);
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
            _detailUseBtnText.text = entry.isEquippedSlot ? "THÁO TRANG BỊ" : (entry.filterBucket == BagFilter.Equip ? "MẶC TRANG BỊ" : "SỬ DỤNG NGAY");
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
            _detailIcon.texture = PokeUiIconHelper.GetIconTexture(null, "equip", Color.cyan);
            _detailIcon.uvRect = new Rect(0f, 0f, 1f, 1f);
        }

        private void OnConfirmUseOrEquip()
        {
            _detailPopup.SetActive(false);
            if (!_selectedEntry.isLiveItem) return;
            try
            {
                if (_selectedEntry.isEquippedSlot)
                {
                    // Unequip body -> bag (type 5 in NRO Service.getItem)
                    Service.gI().getItem(5, (sbyte)_selectedEntry.slotIndex);
                }
                else if (_selectedEntry.filterBucket == BagFilter.Equip)
                {
                    // Equip bag -> body (type 4 in NRO Service.getItem)
                    Service.gI().getItem(4, (sbyte)_selectedEntry.slotIndex);
                }
                else
                {
                    Service.gI().useItem(0, 1, (sbyte)_selectedEntry.slotIndex, -1);
                }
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
            if (_activeTopTab == 0) RefreshBagGrid();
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
