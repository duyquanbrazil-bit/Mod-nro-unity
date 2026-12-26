using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Dragon Hera-style Pokémon Bag UI:
    /// - Reads live items from Char.myCharz().arrItemBag and renders real icons from SmallImage
    ///   (with crisp category fallback icons while icons download, and PokeMonItemCatalog fallback when offline)
    /// - Glowing quality border per item + quantity badge (xN) in bottom-right corner
    /// - 4 Icon-backed filter tabs: Tất cả / Trang bị / Trứng & Mảnh / Vật phẩm + Close X icon button
    /// - Mutual-exclusive modal locking via PokeUiIconHelper
    /// </summary>
    public class PokeMonDragonHeraBagUI : MonoBehaviour
    {
        public static PokeMonDragonHeraBagUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private enum BagFilter { All = 0, Equip = 1, EggShard = 2, Consumable = 3 }

        private class DisplayBagEntry
        {
            public bool isLiveItem;
            public Item liveItem;
            public PokeItemDef catalogItem;
            public int id;
            public int iconId;
            public string name;
            public string shortName;
            public string categoryLabel;
            public string desc;
            public int qty;
            public Color rarityColor;
            public BagFilter filterBucket;
            public string fallbackIconPath;
            public string fallbackKind;
        }

        private Canvas _canvas;
        private GameObject _root;
        private Transform _gridParent;
        private Text _leftTitleText;
        private Text _trainerStatsText;
        private GameObject _detailPopup;
        private Text _detailTitle, _detailBody, _detailBtnLabel;
        private RawImage _detailIcon;
        private DisplayBagEntry _selectedEntry;

        private readonly List<Image> _topTabBgs = new List<Image>();
        private readonly List<Image> _filterTabBgs = new List<Image>();
        private BagFilter _activeFilter = BagFilter.All;
        private float _nextIconRefreshTime = 0f;
        private readonly List<(RawImage img, int iconId, Texture2D fallback)> _pendingSmallIcons = new List<(RawImage, int, Texture2D)>();

        private static readonly Color SkyOuter = new Color(0.24f, 0.72f, 0.94f, 0.98f);
        private static readonly Color SkyInner = new Color(0.08f, 0.34f, 0.58f, 0.96f);
        private static readonly Color SlotBlue = new Color(0.11f, 0.40f, 0.68f, 0.96f);
        private static readonly Color TabOrange = new Color(1.00f, 0.55f, 0.12f, 1.00f);
        private static readonly Color TabBlue = new Color(0.14f, 0.50f, 0.78f, 1.00f);
        private static readonly Color NavyBorder = new Color(0.05f, 0.20f, 0.38f, 1.00f);

        private static readonly string[] TopTabs = { "HÀNH TRANG", "THÔNG TIN", "BANG HỘI", "ĐỆ TỬ" };
        private static readonly (string label, string resIcon, string fallbackKind)[] FilterDefs = {
            ("Tất cả",       null,                          "all"),
            ("Trang bị",     "Pokedex/BagIcons/item_28",    "equip"),
            ("Trứng & Mảnh", "Pokedex/BagIcons/item_01",    "egg"),
            ("Vật phẩm",     "Pokedex/BagIcons/item_27",    "potion")
        };

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildUI();
            _root.SetActive(false);
        }

        public static void Open(int topTab = 0)
        {
            PokeUiIconHelper.BeginOpenModal("PokeMonDragonHeraBagUI");
            if (Instance == null)
            {
                var go = new GameObject("PokeMonDragonHeraBagUI");
                Instance = go.AddComponent<PokeMonDragonHeraBagUI>();
            }
            Instance._root.SetActive(true);
            Instance.SelectTopTab(topTab);
            Instance.RefreshBagGrid();
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        public static void Close()
        {
            if (Instance != null && Instance._root != null)
            {
                Instance._root.SetActive(false);
                if (Instance._detailPopup != null) Instance._detailPopup.SetActive(false);
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
            }
            PokeUiIconHelper.OnModalClosed();
        }

        void Update()
        {
            if (!IsOpen || _pendingSmallIcons.Count == 0) return;
            if (Time.unscaledTime < _nextIconRefreshTime) return;
            _nextIconRefreshTime = Time.unscaledTime + 0.75f;

            for (int i = _pendingSmallIcons.Count - 1; i >= 0; i--)
            {
                var p = _pendingSmallIcons[i];
                if (p.img == null)
                {
                    _pendingSmallIcons.RemoveAt(i);
                    continue;
                }
                if (TryApplySmallImage(p.img, p.iconId, false))
                {
                    _pendingSmallIcons.RemoveAt(i);
                }
            }
        }

        void BuildUI()
        {
            var cgo = new GameObject("PokeMon_DragonHeraBag_Canvas");
            cgo.transform.SetParent(transform, false);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;
            var sc = cgo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280, 720);
            sc.matchWidthOrHeight = 0.5f;
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("DragonHeraBagOverlay");
            _root.transform.SetParent(cgo.transform, false);
            var dimmer = _root.AddComponent<Image>(); dimmer.color = new Color(0.02f, 0.06f, 0.14f, 0.78f);
            Stretch(dimmer.rectTransform);

            var win = Box(_root.transform, new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.90f), SkyOuter, new Color(0.45f, 0.90f, 1f), 2.5f);

            // Top Tabs
            _topTabBgs.Clear();
            for (int i = 0; i < TopTabs.Length; i++)
            {
                int idx = i;
                float x0 = 0.02f + i * 0.165f;
                var tabGo = Box(win.transform, new Vector2(x0, 0.915f), new Vector2(x0 + 0.155f, 1.03f), TabBlue, NavyBorder, 2f);
                _topTabBgs.Add(tabGo.GetComponent<Image>());
                tabGo.AddComponent<Button>().onClick.AddListener(() => SelectTopTab(idx));
                Label(tabGo.transform, TopTabs[i], 14, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            }

            // Close X Icon Button
            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(win.transform, false);
            SetAnchor(closeGo.GetComponent<RectTransform>(), new Vector2(0.935f, 0.918f), new Vector2(0.992f, 1.028f));
            var cImg = closeGo.GetComponent<Image>();
            cImg.sprite = PokeUiIconHelper.GetIconSprite("Pokedex/UI/pdx_btn_close", "close", new Color(0.94f, 0.24f, 0.24f));
            cImg.preserveAspect = true;
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // Left Showcase Panel
            var leftPanel = Box(win.transform, new Vector2(0.015f, 0.03f), new Vector2(0.40f, 0.89f), SkyInner, NavyBorder, 2f);
            var stageBox = Box(leftPanel.transform, new Vector2(0.18f, 0.30f), new Vector2(0.82f, 0.96f), new Color(0.06f, 0.08f, 0.20f), Color.cyan, 1.5f);
            var bgTex = Resources.Load<Texture2D>("Pokedex/Backgrounds/mubi_login_bg")
                     ?? Resources.Load<Texture2D>("Pokedex/BG/mubi_login_bg");
            if (bgTex != null)
            {
                var rGo = new GameObject("StageBG"); rGo.transform.SetParent(stageBox.transform, false);
                var ri = rGo.AddComponent<RawImage>(); ri.texture = bgTex; ri.color = new Color(0.78f, 0.86f, 1f, 0.90f); ri.raycastTarget = false;
                Stretch(ri.rectTransform);
            }
            _leftTitleText = Label(stageBox.transform, "HÀNH TRANG HUẤN LUYỆN VIÊN", 15, FontStyle.Bold, new Color(1f, 0.92f, 0.38f), TextAnchor.MiddleCenter);

            for (int r = 0; r < 5; r++)
            {
                float y1 = 0.95f - r * 0.132f;
                float y0 = y1 - 0.115f;
                var sl = Box(leftPanel.transform, new Vector2(0.02f, y0), new Vector2(0.16f, y1), SlotBlue, Color.clear, 0f);
                AddIconChild(sl.transform, PokeUiIconHelper.GetIconTexture(null, "equip", new Color(0.24f, 0.74f, 1f)), new Vector2(0.14f, 0.28f), new Vector2(0.86f, 0.94f));
                var slTxt = Label(sl.transform, "TRANG BỊ", 7, FontStyle.Bold, Color.white, TextAnchor.LowerCenter);
                SetAnchor(slTxt.rectTransform, new Vector2(0f, 0.02f), new Vector2(1f, 0.30f));

                var sr = Box(leftPanel.transform, new Vector2(0.84f, y0), new Vector2(0.98f, y1), SlotBlue, Color.clear, 0f);
                AddIconChild(sr.transform, PokeUiIconHelper.GetIconTexture(null, "star", new Color(1f, 0.78f, 0.20f)), new Vector2(0.14f, 0.28f), new Vector2(0.86f, 0.94f));
                var srTxt = Label(sr.transform, "PHỤ KIỆN", 7, FontStyle.Bold, Color.white, TextAnchor.LowerCenter);
                SetAnchor(srTxt.rectTransform, new Vector2(0f, 0.02f), new Vector2(1f, 0.30f));
            }

            var statCard = Box(leftPanel.transform, new Vector2(0.02f, 0.025f), new Vector2(0.98f, 0.275f), new Color(0.95f, 0.98f, 1f, 0.98f), NavyBorder, 1.5f);
            var avatarBox = Box(statCard.transform, new Vector2(0.02f, 0.10f), new Vector2(0.23f, 0.90f), new Color(0.14f, 0.45f, 0.78f, 0.85f), Color.clear, 0f);
            AddIconChild(avatarBox.transform, PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_btn_pokeball_gold", "pokeball", new Color(0.18f, 0.62f, 0.96f)), new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));

            _trainerStatsText = Label(statCard.transform,
                "<b><color=#0E3A66>POKÉMON TRAINER S1</color></b>\n<color=#1D6FA5>Chạm vào ô đồ bên phải để Xem / Sử dụng!</color>",
                12, FontStyle.Normal, new Color(0.1f, 0.2f, 0.35f), TextAnchor.MiddleLeft);
            SetAnchor(_trainerStatsText.rectTransform, new Vector2(0.25f, 0.08f), new Vector2(0.97f, 0.92f));

            // Right Panel: 4 Filter Tabs with Icons + Scrollable Item Grid
            var rightPanel = Box(win.transform, new Vector2(0.415f, 0.03f), new Vector2(0.985f, 0.89f), SkyInner, NavyBorder, 1.5f);

            _filterTabBgs.Clear();
            for (int i = 0; i < FilterDefs.Length; i++)
            {
                int fIdx = i;
                float x0 = 0.02f + i * 0.242f;
                float x1 = x0 + 0.232f;
                var ft = Box(rightPanel.transform, new Vector2(x0, 0.895f), new Vector2(x1, 0.98f), i == 0 ? TabOrange : TabBlue, Color.clear, 0f);
                _filterTabBgs.Add(ft.GetComponent<Image>());
                ft.AddComponent<Button>().onClick.AddListener(() => SelectFilter((BagFilter)fIdx));

                AddIconChild(ft.transform, PokeUiIconHelper.GetIconTexture(FilterDefs[i].resIcon, FilterDefs[i].fallbackKind, TabOrange),
                    new Vector2(0.05f, 0.12f), new Vector2(0.26f, 0.88f));
                var ftLbl = Label(ft.transform, FilterDefs[i].label, 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(ftLbl.rectTransform, new Vector2(0.26f, 0.04f), new Vector2(0.97f, 0.96f));
            }

            // ScrollRect for dynamic arrItemBag items
            var scrollGo = Box(rightPanel.transform, new Vector2(0.02f, 0.025f), new Vector2(0.98f, 0.875f), new Color(0.05f, 0.22f, 0.42f, 0.96f), NavyBorder, 2f);
            var srComp = scrollGo.AddComponent<ScrollRect>();
            srComp.horizontal = false;
            srComp.vertical = true;
            srComp.scrollSensitivity = 32f;

            var vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            vp.transform.SetParent(scrollGo.transform, false);
            vp.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            vp.GetComponent<Mask>().showMaskGraphic = false;
            Stretch(vp.GetComponent<RectTransform>());
            srComp.viewport = vp.GetComponent<RectTransform>();

            var content = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            var grid = content.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(106f, 86f);
            grid.spacing = new Vector2(7f, 7f);
            grid.padding = new RectOffset(8, 8, 8, 12);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;

            var csf = content.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            srComp.content = crt;
            _gridParent = content.transform;

            BuildDetailPopup(win.transform);
        }

        void SelectFilter(BagFilter filter)
        {
            _activeFilter = filter;
            for (int i = 0; i < _filterTabBgs.Count; i++)
                _filterTabBgs[i].color = (i == (int)filter) ? TabOrange : TabBlue;
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            RefreshBagGrid();
        }

        void RefreshTrainerStats()
        {
            if (_trainerStatsText == null) return;
            try
            {
                var c = Char.myCharz();
                if (c != null)
                {
                    string cName = string.IsNullOrEmpty(c.cName) ? "POKÉMON TRAINER" : c.cName;
                    _trainerStatsText.text =
                        $"<b><color=#0E3A66>{cName}</color></b>\n" +
                        $"<color=#1D6FA5>Vàng: {c.xu:N0}   |   Ngọc: {c.luong:N0}</color>\n" +
                        "<color=#D96B00>Chạm vào ô vật phẩm để Xem / Dùng!</color>";
                    return;
                }
            }
            catch { }
            _trainerStatsText.text =
                "<b><color=#0E3A66>POKÉMON TRAINER S1</color></b>\n" +
                "<color=#1D6FA5>Hành trang đồng bộ SmallImage</color>\n" +
                "<color=#D96B00>Chạm vào ô vật phẩm để Xem / Dùng!</color>";
        }

        List<DisplayBagEntry> CollectEntries()
        {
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
                        var entry = MakeLiveEntry(it);
                        if (_activeFilter == BagFilter.All || entry.filterBucket == _activeFilter)
                            list.Add(entry);
                    }
                }
            }
            catch { }

            // Fallback to catalog showcase only when live arrItemBag is not populated (offline/preview)
            if (list.Count == 0 && (Char.myCharz() == null || Char.myCharz().arrItemBag == null))
            {
                foreach (var def in PokeMonItemCatalog.AllItems)
                {
                    var entry = MakeCatalogEntry(def);
                    if (_activeFilter == BagFilter.All || entry.filterBucket == _activeFilter)
                        list.Add(entry);
                }
            }

            return list;
        }

        static DisplayBagEntry MakeLiveEntry(Item it)
        {
            var tpl = it.template;
            int id = tpl.id;
            int type = tpl.type;

            BagFilter bucket;
            string catLbl;
            string fbKind;
            string fbPath = null;
            Color rarCol;

            bool isEggOrShard = (id >= 3917 && id <= 3989) || type == 27 || type == 29;
            bool isEquip = (type >= 0 && type <= 5) || type == 11 || type == 21 || type == 23 || type == 24 || type == 32;

            if (isEggOrShard)
            {
                bucket = BagFilter.EggShard;
                catLbl = (id >= 3950 && id <= 3954) ? "TRỨNG POKÉMON" : "MẢNH / STICKER";
                fbKind = (id >= 3950 && id <= 3954) ? "egg" : "shard";
                rarCol = id >= 3954 ? new Color(1.00f, 0.86f, 0.20f)
                       : id == 3953 ? new Color(1.00f, 0.58f, 0.12f)
                       : id == 3952 ? new Color(0.76f, 0.34f, 1.00f)
                       : id == 3951 ? new Color(0.22f, 0.78f, 1.00f)
                       : new Color(0.95f, 0.68f, 0.20f);
            }
            else if (isEquip)
            {
                bucket = BagFilter.Equip;
                catLbl = "TRANG BỊ";
                fbKind = "equip";
                rarCol = it.upgrade >= 7 ? new Color(1.00f, 0.84f, 0.22f)
                       : it.upgrade >= 4 ? new Color(0.76f, 0.36f, 1.00f)
                       : new Color(0.24f, 0.80f, 1.00f);
            }
            else
            {
                bucket = BagFilter.Consumable;
                catLbl = "VẬT PHẨM";
                fbKind = "potion";
                rarCol = new Color(0.24f, 0.86f, 0.56f);
            }

            string nm = string.IsNullOrEmpty(tpl.name) ? ("Vật phẩm #" + id) : tpl.name;
            string shortNm = nm.Length > 14 ? nm.Substring(0, 13) + "…" : nm;

            return new DisplayBagEntry
            {
                isLiveItem = true,
                liveItem = it,
                id = id,
                iconId = tpl.iconID,
                name = nm,
                shortName = shortNm,
                categoryLabel = catLbl,
                desc = string.IsNullOrEmpty(tpl.description) ? "Vật phẩm trong hành trang." : tpl.description,
                qty = Mathf.Max(1, it.quantity),
                rarityColor = rarCol,
                filterBucket = bucket,
                fallbackIconPath = fbPath,
                fallbackKind = fbKind
            };
        }

        static DisplayBagEntry MakeCatalogEntry(PokeItemDef def)
        {
            BagFilter bucket = (def.category == "RƯƠNG" || def.category == "STICKER" || def.category == "ĐÁ MEGA" || def.category == "MẢNH PET")
                ? BagFilter.EggShard
                : (def.id == 3997 ? BagFilter.Equip : BagFilter.Consumable);
            string fbKind = bucket == BagFilter.EggShard ? "egg" : (bucket == BagFilter.Equip ? "equip" : "potion");

            return new DisplayBagEntry
            {
                isLiveItem = false,
                catalogItem = def,
                id = def.id,
                iconId = -1,
                name = def.name,
                shortName = def.shortName.Replace("\n", " "),
                categoryLabel = def.category,
                desc = def.desc,
                qty = def.qty,
                rarityColor = def.frameColor,
                filterBucket = bucket,
                fallbackIconPath = "Pokedex/BagIcons/" + def.iconKey,
                fallbackKind = fbKind
            };
        }

        void RefreshBagGrid()
        {
            RefreshTrainerStats();
            if (_gridParent == null) return;

            _pendingSmallIcons.Clear();
            for (int i = _gridParent.childCount - 1; i >= 0; i--)
                Destroy(_gridParent.GetChild(i).gameObject);

            var entries = CollectEntries();
            if (entries.Count == 0)
            {
                var emptyLbl = Label(_gridParent, "Không có vật phẩm trong mục này.", 15, FontStyle.Bold, new Color(0.80f, 0.90f, 1f), TextAnchor.MiddleCenter);
                emptyLbl.gameObject.AddComponent<LayoutElement>().minHeight = 60f;
                return;
            }

            foreach (var entry in entries)
            {
                var captured = entry;
                var cell = new GameObject("Item_" + entry.id, typeof(RectTransform), typeof(Image), typeof(Button));
                cell.transform.SetParent(_gridParent, false);
                var cImg = cell.GetComponent<Image>();
                cImg.color = SlotBlue;

                // Sleek top rarity accent bar (no harsh square border)
                var barGo = new GameObject("RarityBar", typeof(RectTransform), typeof(Image));
                barGo.transform.SetParent(cell.transform, false);
                var barImg = barGo.GetComponent<Image>();
                barImg.color = entry.rarityColor;
                barImg.raycastTarget = false;
                SetAnchor(barImg.rectTransform, new Vector2(0.08f, 0.94f), new Vector2(0.92f, 1f));

                // Item Icon (Real SmallImage if live, otherwise Pokedex/BagIcons or procedural fallback)
                var icoGo = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(cell.transform, false);
                var ri = icoGo.GetComponent<RawImage>();
                ri.raycastTarget = false;
                SetAnchor(ri.rectTransform, new Vector2(0.16f, 0.26f), new Vector2(0.84f, 0.92f));

                Texture2D fallbackTex = PokeUiIconHelper.GetIconTexture(entry.fallbackIconPath, entry.fallbackKind, entry.rarityColor);
                if (entry.isLiveItem && entry.iconId >= 0)
                {
                    if (!TryApplySmallImage(ri, entry.iconId, true))
                    {
                        ri.texture = fallbackTex;
                        ri.uvRect = new Rect(0f, 0f, 1f, 1f);
                        _pendingSmallIcons.Add((ri, entry.iconId, fallbackTex));
                    }
                }
                else
                {
                    ri.texture = fallbackTex;
                    ri.uvRect = new Rect(0f, 0f, 1f, 1f);
                }

                // Short name strip at bottom
                var lblBg = new GameObject("LblBg", typeof(RectTransform), typeof(Image));
                lblBg.transform.SetParent(cell.transform, false);
                var lbImg = lblBg.GetComponent<Image>();
                lbImg.color = new Color(0.02f, 0.08f, 0.20f, 0.84f);
                lbImg.raycastTarget = false;
                SetAnchor(lbImg.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.28f));
                Label(lblBg.transform, entry.shortName, 9, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

                // Quantity badge in BOTTOM-RIGHT corner above label strip
                var qtyBg = new GameObject("QtyBadge", typeof(RectTransform), typeof(Image));
                qtyBg.transform.SetParent(cell.transform, false);
                var qbImg = qtyBg.GetComponent<Image>();
                qbImg.color = new Color(0.02f, 0.06f, 0.14f, 0.86f);
                qbImg.raycastTarget = false;
                SetAnchor(qbImg.rectTransform, new Vector2(0.50f, 0.28f), new Vector2(0.98f, 0.50f));
                Label(qtyBg.transform, "x" + entry.qty, 10, FontStyle.Bold, new Color(1f, 0.92f, 0.30f), TextAnchor.MiddleRight);

                cell.GetComponent<Button>().onClick.AddListener(() => ShowItemDetail(captured));
            }
        }

        /// <summary>
        /// Applies a real NRO SmallImage Texture2D (+ uvRect for Big atlas sprites) to a RawImage.
        /// Returns true if a valid non-empty texture (> 1x1) was applied; false if still loading.
        /// </summary>
        private static bool TryApplySmallImage(RawImage target, int iconId, bool requestIfMissing)
        {
            if (target == null || iconId < 0) return false;
            try
            {
                // 1. Check SmallImage big atlas table first
                if (SmallImage.imgbig != null && SmallImage.smallImg != null
                    && iconId < SmallImage.smallImg.Length && SmallImage.smallImg[iconId] != null)
                {
                    int[] info = SmallImage.smallImg[iconId];
                    if (info.Length >= 5 && info[1] < 256 && info[2] < 256 && info[3] > 0 && info[3] < 256 && info[4] > 0 && info[4] < 256)
                    {
                        int bigIdx = info[0];
                        if (bigIdx >= 0 && bigIdx < SmallImage.imgbig.Length && SmallImage.imgbig[bigIdx] != null && SmallImage.imgbig[bigIdx].texture != null)
                        {
                            Texture2D bigTex = SmallImage.imgbig[bigIdx].texture;
                            if (bigTex.width > 1 && bigTex.height > 1)
                            {
                                int zoom = Mathf.Max(1, mGraphics.zoomLevel);
                                float x = info[1] * zoom;
                                float y = info[2] * zoom;
                                float w = info[3] * zoom;
                                float h = info[4] * zoom;
                                if (x + w <= bigTex.width && y + h <= bigTex.height)
                                {
                                    target.texture = bigTex;
                                    target.uvRect = new Rect(
                                        x / bigTex.width,
                                        1f - (y + h) / bigTex.height,
                                        w / bigTex.width,
                                        h / bigTex.height
                                    );
                                    return true;
                                }
                            }
                        }
                    }
                }

                // 2. Check dynamic SmallImage.imgNew cache
                if (SmallImage.imgNew != null && iconId < SmallImage.imgNew.Length)
                {
                    var sm = SmallImage.imgNew[iconId];
                    if (sm == null && requestIfMissing)
                    {
                        SmallImage.createImage(iconId);
                        sm = SmallImage.imgNew[iconId];
                    }
                    if (sm != null && sm.img != null && sm.img != SmallImage.imgEmpty && sm.img.texture != null && sm.img.texture.width > 1)
                    {
                        target.texture = sm.img.texture;
                        target.uvRect = new Rect(0f, 0f, 1f, 1f);
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }

        void BuildDetailPopup(Transform parent)
        {
            _detailPopup = Box(parent, new Vector2(0.24f, 0.22f), new Vector2(0.76f, 0.76f), new Color(0.06f, 0.24f, 0.46f, 0.99f), new Color(1f, 0.85f, 0.25f), 3f);
            var icoGo = new GameObject("PopIcon"); icoGo.transform.SetParent(_detailPopup.transform, false);
            _detailIcon = icoGo.AddComponent<RawImage>();
            _detailIcon.raycastTarget = false;
            SetAnchor(_detailIcon.rectTransform, new Vector2(0.05f, 0.42f), new Vector2(0.30f, 0.88f));

            _detailTitle = Label(_detailPopup.transform, "", 19, FontStyle.Bold, new Color(1f, 0.92f, 0.36f), TextAnchor.UpperLeft);
            SetAnchor(_detailTitle.rectTransform, new Vector2(0.34f, 0.72f), new Vector2(0.95f, 0.90f));

            _detailBody = Label(_detailPopup.transform, "", 14, FontStyle.Normal, Color.white, TextAnchor.UpperLeft);
            SetAnchor(_detailBody.rectTransform, new Vector2(0.34f, 0.32f), new Vector2(0.95f, 0.70f));

            var useBtn = Box(_detailPopup.transform, new Vector2(0.14f, 0.08f), new Vector2(0.56f, 0.24f), TabOrange, Color.white, 2f);
            useBtn.AddComponent<Button>().onClick.AddListener(UseSelectedItem);
            _detailBtnLabel = Label(useBtn.transform, "SỬ DỤNG NGAY", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            var clBtn = Box(_detailPopup.transform, new Vector2(0.60f, 0.08f), new Vector2(0.88f, 0.24f), new Color(0.30f, 0.42f, 0.56f), Color.white, 2f);
            clBtn.AddComponent<Button>().onClick.AddListener(() => _detailPopup.SetActive(false));
            Label(clBtn.transform, "ĐÓNG", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            _detailPopup.SetActive(false);
        }

        void ShowItemDetail(DisplayBagEntry entry)
        {
            _selectedEntry = entry;
            _detailPopup.SetActive(true);

            Texture2D fallbackTex = PokeUiIconHelper.GetIconTexture(entry.fallbackIconPath, entry.fallbackKind, entry.rarityColor);
            if (!entry.isLiveItem || entry.iconId < 0 || !TryApplySmallImage(_detailIcon, entry.iconId, true))
            {
                _detailIcon.texture = fallbackTex;
                _detailIcon.uvRect = new Rect(0f, 0f, 1f, 1f);
            }

            _detailTitle.text = $"{entry.name} (ID {entry.id})";
            _detailBody.text = $"Loại: <color=#7BE3FF>{entry.categoryLabel}</color>\nSố lượng: <color=#FFD700>x{entry.qty}</color>\n\n{entry.desc}";
            _detailBtnLabel.text = (entry.id >= 3950 && entry.id <= 3954) ? "ẤP TRỨNG NGAY"
                : (entry.categoryLabel == "RƯƠNG" ? "MỞ RƯƠNG NGAY" : "SỬ DỤNG NGAY");
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        void UseSelectedItem()
        {
            if (_selectedEntry == null) return;
            _detailPopup.SetActive(false);

            if (_selectedEntry.isLiveItem && _selectedEntry.liveItem != null)
            {
                try
                {
                    Service.gI().useItem(0, 1, (sbyte)_selectedEntry.liveItem.indexUI, -1);
                    MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                    MubiCommandBridge.OnToast?.Invoke("Đã dùng: " + _selectedEntry.name);
                }
                catch { }
                return;
            }

            if (_selectedEntry.categoryLabel == "RƯƠNG" || (_selectedEntry.id >= 3950 && _selectedEntry.id <= 3954))
            {
                PokeMonPetChestUI.Open();
                return;
            }
            if (_selectedEntry.id == 3994) { PokeArena25DController.OpenArena3v3(); return; }
            if (_selectedEntry.id == 3998) { PokeDaiChienEventUI.Open(2); return; }
            if (_selectedEntry.id == 3992) { PokeDaiChienEventUI.Open(1); return; }
            if (_selectedEntry.id == 3995) { PokeDaiChienEventUI.Open(3); return; }

            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("use_" + _selectedEntry.id, new Vector2(0.5f, 0.5f), _selectedEntry.rarityColor);
            try { MubiCommandBridge.SendCommand("use_item:" + _selectedEntry.id); } catch { }
        }

        void SelectTopTab(int idx)
        {
            for (int i = 0; i < _topTabBgs.Count; i++) _topTabBgs[i].color = (i == idx) ? TabOrange : TabBlue;
            if (_leftTitleText != null)
            {
                string[] titles = {
                    "HÀNH TRANG HUẤN LUYỆN VIÊN",
                    "THÔNG TIN CHỈ SỐ NHÂN VẬT",
                    "BANG HỘI POKÉMON",
                    "ĐỆ TỬ MEGA (3 STARTER + ZYGARDE)"
                };
                _leftTitleText.text = titles[Mathf.Clamp(idx, 0, titles.Length - 1)];
            }
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        static void AddIconChild(Transform parent, Texture2D tex, Vector2 aMin, Vector2 aMax)
        {
            if (tex == null) return;
            var go = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(parent, false);
            var ri = go.GetComponent<RawImage>();
            ri.texture = tex;
            ri.raycastTarget = false;
            SetAnchor(ri.rectTransform, aMin, aMax);
        }

        static GameObject Box(Transform parent, Vector2 aMin, Vector2 aMax, Color bg, Color border, float thick)
        {
            var go = new GameObject("DHBox"); go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>(); img.color = bg;
            SetAnchor(img.rectTransform, aMin, aMax);
            if (thick > 0.05f && border.a > 0.01f)
            {
                var o = go.AddComponent<Outline>(); o.effectColor = border; o.effectDistance = new Vector2(thick, -thick);
            }
            return go;
        }

        static Text Label(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt"); go.transform.SetParent(p, false);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al; t.supportRichText = true; t.raycastTarget = false;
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
