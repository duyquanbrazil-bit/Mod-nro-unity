using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Bright sky-blue glossy Dragon Hera style UI (matching 341678.jpg) with FULL 30 REAL POKEMON ITEMS:
    /// - Tabs: Hành trang | Thông tin | Bang hội | Đệ tử (Pet 3D has its own separate HUD button!)
    /// - Right Grid: 30 real icon PNGs from PokeMonItemCatalog + quantity badges + click-to-inspect/use popup
    /// </summary>
    public class PokeMonDragonHeraBagUI : MonoBehaviour
    {
        public static PokeMonDragonHeraBagUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private Canvas _canvas;
        private GameObject _root;
        private bool _isChestMode = false;
        private readonly List<Image> _topTabBgs = new List<Image>();
        private Image _bagSubBtnBg, _chestSubBtnBg;
        private Text _leftTitleText;
        private GameObject _detailPopup;
        private Text _detailTitle, _detailBody, _detailBtnLabel;
        private RawImage _detailIcon;
        private PokeItemDef _selectedItem;

        private static readonly Color SkyOuter = new Color(0.28f, 0.78f, 0.96f, 0.98f);
        private static readonly Color SkyInner = new Color(0.11f, 0.50f, 0.78f, 0.96f);
        private static readonly Color SlotBlue = new Color(0.16f, 0.58f, 0.86f, 0.96f);
        private static readonly Color TabOrange = new Color(1.00f, 0.55f, 0.12f, 1.00f);
        private static readonly Color TabBlue = new Color(0.16f, 0.62f, 0.88f, 1.00f);
        private static readonly Color NavyBorder = new Color(0.05f, 0.22f, 0.42f, 1.00f);
        private static readonly string[] TopTabs = { "HÀNH TRANG", "THÔNG TIN", "BANG HỘI", "ĐỆ TỬ" };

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
            if (Instance == null)
            {
                var go = new GameObject("PokeMonDragonHeraBagUI");
                Instance = go.AddComponent<PokeMonDragonHeraBagUI>();
            }
            try { MubiCommandBridge.CloseLegacyNroPanel(); } catch { }
            Instance._root.SetActive(true);
            Instance.SelectTopTab(topTab);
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
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("DragonHeraBagOverlay");
            _root.transform.SetParent(cgo.transform, false);
            var dimmer = _root.AddComponent<Image>(); dimmer.color = new Color(0.02f, 0.06f, 0.14f, 0.68f);
            Stretch(dimmer.rectTransform);

            var win = Box(_root.transform, new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.90f), SkyOuter, NavyBorder, 3f);

            // Top Tabs
            _topTabBgs.Clear();
            for (int i = 0; i < TopTabs.Length; i++)
            {
                int idx = i;
                float x0 = 0.02f + i * 0.165f;
                var tabGo = Box(win.transform, new Vector2(x0, 0.915f), new Vector2(x0 + 0.155f, 1.035f), TabBlue, NavyBorder, 2f);
                _topTabBgs.Add(tabGo.GetComponent<Image>());
                tabGo.AddComponent<Button>().onClick.AddListener(() => SelectTopTab(idx));
                Label(tabGo.transform, TopTabs[i], 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            }

            var closeGo = Box(win.transform, new Vector2(0.935f, 0.92f), new Vector2(0.992f, 1.03f), new Color(0.95f, 0.25f, 0.25f), Color.white, 2f);
            closeGo.AddComponent<Button>().onClick.AddListener(Close);
            Label(closeGo.transform, "X", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // Left Showcase
            var leftPanel = Box(win.transform, new Vector2(0.02f, 0.04f), new Vector2(0.47f, 0.88f), SkyInner, NavyBorder, 2f);
            var stageBox = Box(leftPanel.transform, new Vector2(0.16f, 0.30f), new Vector2(0.84f, 0.96f), new Color(0.07f, 0.06f, 0.18f), Color.cyan, 1.5f);
            var bgTex = Resources.Load<Texture2D>("Pokedex/BG/mubi_login_bg");
            if (bgTex != null)
            {
                var rGo = new GameObject("StageBG"); rGo.transform.SetParent(stageBox.transform, false);
                var ri = rGo.AddComponent<RawImage>(); ri.texture = bgTex; ri.color = new Color(0.78f, 0.86f, 1f, 0.90f);
                Stretch(ri.rectTransform);
            }
            _leftTitleText = Label(stageBox.transform, "HÀNH TRANG HUẤN LUYỆN VIÊN", 16, FontStyle.Bold, new Color(1f, 0.92f, 0.38f), TextAnchor.MiddleCenter);

            for (int r = 0; r < 5; r++)
            {
                float y1 = 0.95f - r * 0.132f;
                float y0 = y1 - 0.115f;
                var sl = Box(leftPanel.transform, new Vector2(0.025f, y0), new Vector2(0.145f, y1), SlotBlue, NavyBorder, 1.5f);
                Label(sl.transform, "TRANG\nBỊ", 9, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                var sr = Box(leftPanel.transform, new Vector2(0.855f, y0), new Vector2(0.975f, y1), SlotBlue, NavyBorder, 1.5f);
                Label(sr.transform, "PHỤ\nKIỆN", 9, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            }

            var statCard = Box(leftPanel.transform, new Vector2(0.025f, 0.025f), new Vector2(0.975f, 0.275f), new Color(0.95f, 0.98f, 1f, 0.98f), NavyBorder, 2f);
            var avatarBox = Box(statCard.transform, new Vector2(0.02f, 0.08f), new Vector2(0.24f, 0.92f), new Color(0.14f, 0.45f, 0.78f), NavyBorder, 1.5f);
            Label(avatarBox.transform, "PKM", 18, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            var stTxt = Label(statCard.transform,
                "<b><color=#0E3A66>POKEMON TRAINER S1</color></b>\n<color=#1D6FA5>Vàng: 2.0B   |   Ngọc: 49,000   |   Huy Hiệu: 500</color>\n<color=#D96B00>30 Vật phẩm sẵn sàng • Chạm vào ô để Xem/Dùng!</color>",
                13, FontStyle.Normal, new Color(0.1f, 0.2f, 0.35f), TextAnchor.MiddleLeft);
            SetAnchor(stTxt.rectTransform, new Vector2(0.27f, 0.08f), new Vector2(0.97f, 0.92f));

            // Right Panel: Túi Đồ / Rương + 5x6 Real Icon Grid
            var rightPanel = Box(win.transform, new Vector2(0.49f, 0.04f), new Vector2(0.98f, 0.88f), SkyInner, NavyBorder, 2f);
            var bagSub = Box(rightPanel.transform, new Vector2(0.26f, 0.89f), new Vector2(0.49f, 0.98f), TabOrange, NavyBorder, 2f);
            _bagSubBtnBg = bagSub.GetComponent<Image>();
            bagSub.AddComponent<Button>().onClick.AddListener(() => { _isChestMode = false; RefreshSubTabs(); });
            Label(bagSub.transform, "TÚI ĐỒ (30)", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            var chestSub = Box(rightPanel.transform, new Vector2(0.51f, 0.89f), new Vector2(0.74f, 0.98f), TabBlue, NavyBorder, 2f);
            _chestSubBtnBg = chestSub.GetComponent<Image>();
            chestSub.AddComponent<Button>().onClick.AddListener(() => { _isChestMode = true; RefreshSubTabs(); });
            Label(chestSub.transform, "RƯƠNG", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            var gridBg = Box(rightPanel.transform, new Vector2(0.025f, 0.03f), new Vector2(0.975f, 0.86f), new Color(0.06f, 0.28f, 0.52f, 0.96f), NavyBorder, 2f);
            var grid = gridBg.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(96, 68);
            grid.spacing = new Vector2(6, 6);
            grid.padding = new RectOffset(8, 8, 8, 8);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;

            foreach (var item in PokeMonItemCatalog.AllItems)
            {
                var captured = item;
                var cell = new GameObject("Item_" + item.id);
                cell.transform.SetParent(gridBg.transform, false);
                var cImg = cell.AddComponent<Image>(); cImg.color = SlotBlue;
                var o = cell.AddComponent<Outline>(); o.effectColor = item.frameColor; o.effectDistance = new Vector2(1.8f, -1.8f);

                // Real Pokémon Item Icon PNG
                var tex = Resources.Load<Texture2D>("Pokedex/BagIcons/" + item.iconKey);
                if (tex != null)
                {
                    var icoGo = new GameObject("Icon"); icoGo.transform.SetParent(cell.transform, false);
                    var ri = icoGo.AddComponent<RawImage>(); ri.texture = tex; ri.raycastTarget = false;
                    SetAnchor(ri.rectTransform, new Vector2(0.16f, 0.16f), new Vector2(0.84f, 0.94f));
                }

                // Short label strip at bottom
                var lblBg = new GameObject("LblBg"); lblBg.transform.SetParent(cell.transform, false);
                var lbImg = lblBg.AddComponent<Image>(); lbImg.color = new Color(0.02f, 0.10f, 0.24f, 0.78f); lbImg.raycastTarget = false;
                SetAnchor(lbImg.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.34f));
                Label(lblBg.transform, item.shortName.Replace("\n", " "), 9, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

                // Quantity Badge (top-right)
                var qTxt = Label(cell.transform, "x" + item.qty, 10, FontStyle.Bold, new Color(1f, 0.92f, 0.32f), TextAnchor.UpperRight);
                SetAnchor(qTxt.rectTransform, new Vector2(0.06f, 0.65f), new Vector2(0.94f, 0.96f));

                cell.AddComponent<Button>().onClick.AddListener(() => ShowItemDetail(captured));
            }

            BuildDetailPopup(win.transform);
        }

        void BuildDetailPopup(Transform parent)
        {
            _detailPopup = Box(parent, new Vector2(0.24f, 0.22f), new Vector2(0.76f, 0.76f), new Color(0.06f, 0.24f, 0.46f, 0.99f), new Color(1f, 0.85f, 0.25f), 3f);
            var icoGo = new GameObject("PopIcon"); icoGo.transform.SetParent(_detailPopup.transform, false);
            _detailIcon = icoGo.AddComponent<RawImage>();
            SetAnchor(_detailIcon.rectTransform, new Vector2(0.05f, 0.42f), new Vector2(0.30f, 0.88f));

            _detailTitle = Label(_detailPopup.transform, "", 20, FontStyle.Bold, new Color(1f, 0.92f, 0.36f), TextAnchor.UpperLeft);
            SetAnchor(_detailTitle.rectTransform, new Vector2(0.34f, 0.72f), new Vector2(0.95f, 0.90f));

            _detailBody = Label(_detailPopup.transform, "", 15, FontStyle.Normal, Color.white, TextAnchor.UpperLeft);
            SetAnchor(_detailBody.rectTransform, new Vector2(0.34f, 0.32f), new Vector2(0.95f, 0.70f));

            var useBtn = Box(_detailPopup.transform, new Vector2(0.18f, 0.08f), new Vector2(0.56f, 0.24f), TabOrange, Color.white, 2f);
            useBtn.AddComponent<Button>().onClick.AddListener(UseSelectedItem);
            _detailBtnLabel = Label(useBtn.transform, "SỬ DỤNG NGAY", 16, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            var clBtn = Box(_detailPopup.transform, new Vector2(0.62f, 0.08f), new Vector2(0.86f, 0.24f), new Color(0.30f, 0.42f, 0.56f), Color.white, 2f);
            clBtn.AddComponent<Button>().onClick.AddListener(() => _detailPopup.SetActive(false));
            Label(clBtn.transform, "ĐÓNG", 16, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            _detailPopup.SetActive(false);
        }

        void ShowItemDetail(PokeItemDef item)
        {
            _selectedItem = item;
            _detailPopup.SetActive(true);
            _detailIcon.texture = Resources.Load<Texture2D>("Pokedex/BagIcons/" + item.iconKey);
            _detailTitle.text = $"{item.name} (ID {item.id})";
            _detailBody.text = $"Loại: <color=#7BE3FF>{item.category}</color>\nSố lượng: <color=#FFD700>x{item.qty}</color>\n\n{item.desc}";
            _detailBtnLabel.text = item.category == "RƯƠNG" ? "MỞ RƯƠNG NGAY" : (item.id == 3994 ? "VÀO ĐẤU TRƯỜNG 3v3" : (item.id == 3998 ? "MỞ LỆNH CHIẾN" : "SỬ DỤNG NGAY"));
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        void UseSelectedItem()
        {
            if (_selectedItem == null) return;
            _detailPopup.SetActive(false);
            if (_selectedItem.category == "RƯƠNG") { Close(); PokeMonPetChestUI.Open(); return; }
            if (_selectedItem.id == 3994) { Close(); PokeArena25DController.OpenArena3v3(); return; }
            if (_selectedItem.id == 3998) { Close(); PokeDaiChienEventUI.Open(2); return; }
            if (_selectedItem.id == 3992) { Close(); PokeDaiChienEventUI.Open(1); return; }
            if (_selectedItem.id == 3995) { Close(); PokeDaiChienEventUI.Open(3); return; }
            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("use_" + _selectedItem.id, new Vector2(0.5f, 0.5f), _selectedItem.frameColor);
            try { MubiCommandBridge.SendCommand("use_item:" + _selectedItem.id); } catch { }
        }

        void SelectTopTab(int idx)
        {
            for (int i = 0; i < _topTabBgs.Count; i++) _topTabBgs[i].color = (i == idx) ? TabOrange : TabBlue;
            if (_leftTitleText != null)
            {
                string[] titles = {
                    "HÀNH TRANG HUẤN LUYỆN VIÊN",
                    "THÔNG TIN CHỈ SỐ NHÂN VẬT",
                    "BANG HỘI POKEMON",
                    "ĐỆ TỬ MEGA (3 STARTER + ZYGARDE)"
                };
                _leftTitleText.text = titles[Mathf.Clamp(idx, 0, titles.Length - 1)];
            }
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        void RefreshSubTabs()
        {
            if (_bagSubBtnBg != null) _bagSubBtnBg.color = !_isChestMode ? TabOrange : TabBlue;
            if (_chestSubBtnBg != null) _chestSubBtnBg.color = _isChestMode ? TabOrange : TabBlue;
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        static GameObject Box(Transform parent, Vector2 aMin, Vector2 aMax, Color bg, Color border, float thick)
        {
            var go = new GameObject("DHBox"); go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>(); img.color = bg;
            SetAnchor(img.rectTransform, aMin, aMax);
            var o = go.AddComponent<Outline>(); o.effectColor = border; o.effectDistance = new Vector2(thick, -thick);
            return go;
        }

        static Text Label(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt"); go.transform.SetParent(p, false);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al; t.supportRichText = true;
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
