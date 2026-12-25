using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Full Poke Dai Chien Event Hub (4 Tabs):
    /// 1) Sự Kiện (Đăng Nhập / Tích Luỹ / Phúc Lợi)
    /// 2) Sự Kiện Đổi (Exchange Shop: Sticker Bá Chủ 3960, Cộng Hưởng 3961, Phiến Sáng Thế 3917, Đá Mega)
    /// 3) Lệnh Chiến (Battle Pass Lv 1-50: Hàng Thường + Hàng VIP + Nhiệm Vụ Ngày/Tuần)
    /// 4) Săn Boss & Quà Tuần
    /// Uses authentic sourcepoke Assets/Resources/GameData/Activities/UI/act_*.png assets.
    /// </summary>
    public class PokeDaiChienEventUI : MonoBehaviour
    {
        public static PokeDaiChienEventUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private Canvas _canvas;
        private GameObject _root;
        private Transform _contentParent;
        private Text _countdownText;
        private Text _headerSubText;
        private int _activeTab = 0;
        private int _battlePassLevel = 12;
        private int _battlePassExp = 650;
        private bool _hasVipPass = false;

        private readonly List<Button> _tabButtons = new List<Button>();
        private Texture2D _texWin, _texHeader, _texTabNorm, _texTabSel, _texRow, _texBtnClaim, _texBtnClose, _texCountdown;

        private static readonly string[] TabNames = {
            "SỰ KIỆN",
            "SỰ KIỆN ĐỔI",
            "LỆNH CHIẾN",
            "SĂN BOSS"
        };

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTextures();
            BuildUI();
            _root.SetActive(false);
        }

        void LoadTextures()
        {
            string p = "GameData/Activities/UI/";
            _texWin = Resources.Load<Texture2D>(p + "act_window_bg");
            _texHeader = Resources.Load<Texture2D>(p + "act_header_logo");
            _texTabNorm = Resources.Load<Texture2D>(p + "act_tab_normal");
            _texTabSel = Resources.Load<Texture2D>(p + "act_tab_selected");
            _texRow = Resources.Load<Texture2D>(p + "act_row_bg");
            _texBtnClaim = Resources.Load<Texture2D>(p + "act_btn_claim");
            _texBtnClose = Resources.Load<Texture2D>(p + "act_btn_close");
            _texCountdown = Resources.Load<Texture2D>(p + "act_countdown_label");
        }

        public static void Open(int tabIndex = 0)
        {
            PokeUiIconHelper.BeginOpenModal("PokeDaiChienEventUI");
            if (Instance == null)
            {
                var go = new GameObject("PokeDaiChienEventUI");
                Instance = go.AddComponent<PokeDaiChienEventUI>();
            }
            Instance._root.SetActive(true);
            Instance.SelectTab(tabIndex);
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        public static void Close()
        {
            if (Instance != null && Instance._root != null)
            {
                Instance._root.SetActive(false);
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
            }
            PokeUiIconHelper.OnModalClosed();
        }

        void Update()
        {
            if (!IsOpen || _countdownText == null) return;
            var rem = DateTime.Today.AddDays(7) - DateTime.Now;
            _countdownText.text = $"Còn lại: {rem.Days} ngày {rem.Hours:00}:{rem.Minutes:00}:{rem.Seconds:00}";
        }

        void BuildUI()
        {
            var cgo = new GameObject("PokeDaiChienEvent_Canvas");
            cgo.transform.SetParent(transform, false);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999; // Always above legacy NRO OnGUI
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            cgo.AddComponent<GraphicRaycaster>();

            // Fullscreen blocker prevents click-through to NRO map
            _root = new GameObject("EventOverlay");
            _root.transform.SetParent(cgo.transform, false);
            var bgBlock = _root.AddComponent<Image>();
            bgBlock.color = new Color(0.02f, 0.05f, 0.12f, 0.82f);
            Stretch(_root.GetComponent<RectTransform>());

            // Main Window
            var win = new GameObject("EventWindow");
            win.transform.SetParent(_root.transform, false);
            var winImg = win.AddComponent<RawImage>();
            winImg.texture = _texWin;
            winImg.color = _texWin != null ? Color.white : new Color(0.06f, 0.14f, 0.28f, 0.98f);
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.06f, 0.07f);
            wrt.anchorMax = new Vector2(0.94f, 0.93f);
            wrt.offsetMin = Vector2.zero;
            wrt.offsetMax = Vector2.zero;

            // Header Banner
            var hdr = new GameObject("HeaderLogo");
            hdr.transform.SetParent(win.transform, false);
            var hdrImg = hdr.AddComponent<RawImage>();
            hdrImg.texture = _texHeader;
            hdrImg.color = _texHeader != null ? Color.white : new Color(0.08f, 0.35f, 0.65f, 1f);
            var hrt = hdr.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.24f, 0.86f);
            hrt.anchorMax = new Vector2(0.76f, 0.99f);
            hrt.offsetMin = Vector2.zero;
            hrt.offsetMax = Vector2.zero;

            _headerSubText = CreateText(hdr.transform, "SỰ KIỆN POKE ĐẠI CHIẾN — MUBI EDITION", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_headerSubText.rectTransform);

            // Countdown Badge
            var cdGo = new GameObject("Countdown");
            cdGo.transform.SetParent(win.transform, false);
            var cdImg = cdGo.AddComponent<RawImage>();
            cdImg.texture = _texCountdown;
            cdImg.color = _texCountdown != null ? Color.white : new Color(0.1f, 0.25f, 0.45f, 0.9f);
            var cdrt = cdGo.GetComponent<RectTransform>();
            cdrt.anchorMin = new Vector2(0.02f, 0.87f);
            cdrt.anchorMax = new Vector2(0.24f, 0.96f);
            cdrt.offsetMin = Vector2.zero;
            cdrt.offsetMax = Vector2.zero;
            _countdownText = CreateText(cdGo.transform, "Còn lại: 6 ngày 23:59:59", 15, FontStyle.Bold, new Color(1f, 0.92f, 0.45f), TextAnchor.MiddleCenter);
            Stretch(_countdownText.rectTransform);

            // Close Button with crisp icon fallback
            var closeGo = new GameObject("BtnClose");
            closeGo.transform.SetParent(win.transform, false);
            var cImg = closeGo.AddComponent<RawImage>();
            cImg.texture = _texBtnClose != null
                ? _texBtnClose
                : PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_btn_close", "close", new Color(0.90f, 0.22f, 0.26f));
            cImg.color = Color.white;
            var crt = closeGo.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.925f, 0.885f);
            crt.anchorMax = new Vector2(0.985f, 0.98f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;
            var cBtn = closeGo.AddComponent<Button>();
            cBtn.onClick.AddListener(Close);

            // Left Tab Bar (4 Tabs with Synchronized Left Icons)
            var tabBar = new GameObject("LeftTabs");
            tabBar.transform.SetParent(win.transform, false);
            var trt = tabBar.AddComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.02f, 0.05f);
            trt.anchorMax = new Vector2(0.23f, 0.84f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var vlg = tabBar.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;

            string[] tabResIcons = { "Pokedex/BagIcons/item_30", "Pokedex/BagIcons/item_23", "Pokedex/BagIcons/item_29", "Pokedex/BagIcons/item_26" };
            string[] tabFallbackKinds = { "calendar", "gift", "star", "swords" };
            Color[] tabAccentCols = { new Color(1f, 0.78f, 0.22f), new Color(0.24f, 0.82f, 1f), new Color(0.84f, 0.36f, 1f), new Color(0.96f, 0.28f, 0.32f) };

            _tabButtons.Clear();
            for (int i = 0; i < TabNames.Length; i++)
            {
                int idx = i;
                var tGo = new GameObject("Tab_" + i);
                tGo.transform.SetParent(tabBar.transform, false);
                var tImg = tGo.AddComponent<RawImage>();
                tImg.texture = _texTabNorm;
                var le = tGo.AddComponent<LayoutElement>();
                le.preferredHeight = 72;
                var btn = tGo.AddComponent<Button>();
                btn.onClick.AddListener(() => SelectTab(idx));

                // Synchronized Icon on the left of Tab Label
                var icoGo = new GameObject("TabIcon", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(tGo.transform, false);
                var irt = icoGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.06f, 0.16f);
                irt.anchorMax = new Vector2(0.28f, 0.84f);
                irt.offsetMin = Vector2.zero;
                irt.offsetMax = Vector2.zero;
                var iri = icoGo.GetComponent<RawImage>();
                iri.texture = PokeUiIconHelper.GetIconTexture(tabResIcons[i], tabFallbackKinds[i], tabAccentCols[i]);
                iri.raycastTarget = false;

                var txt = CreateText(tGo.transform, TabNames[i], 16, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                txt.rectTransform.anchorMin = new Vector2(0.32f, 0f);
                txt.rectTransform.anchorMax = new Vector2(0.96f, 1f);
                txt.rectTransform.offsetMin = Vector2.zero;
                txt.rectTransform.offsetMax = Vector2.zero;
                _tabButtons.Add(btn);
            }

            // Right ScrollView Content Area
            var scrollGo = new GameObject("ContentScroll");
            scrollGo.transform.SetParent(win.transform, false);
            var srt = scrollGo.AddComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.25f, 0.05f);
            srt.anchorMax = new Vector2(0.98f, 0.84f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            var sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 35f;

            var vp = new GameObject("Viewport");
            vp.transform.SetParent(scrollGo.transform, false);
            vp.AddComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            vp.AddComponent<Mask>().showMaskGraphic = false;
            Stretch(vp.GetComponent<RectTransform>());
            sr.viewport = vp.GetComponent<RectTransform>();

            var content = new GameObject("Content");
            content.transform.SetParent(vp.transform, false);
            var contRt = content.AddComponent<RectTransform>();
            contRt.anchorMin = new Vector2(0, 1);
            contRt.anchorMax = new Vector2(1, 1);
            contRt.pivot = new Vector2(0.5f, 1);
            contRt.offsetMin = Vector2.zero;
            contRt.offsetMax = Vector2.zero;
            var clg = content.AddComponent<VerticalLayoutGroup>();
            clg.spacing = 10;
            clg.padding = new RectOffset(8, 8, 8, 16);
            clg.childControlWidth = true;
            clg.childControlHeight = false;
            clg.childForceExpandWidth = true;
            var csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = contRt;
            _contentParent = content.transform;
        }

        public void SelectTab(int idx)
        {
            _activeTab = idx;
            for (int i = 0; i < _tabButtons.Count; i++)
            {
                var img = _tabButtons[i].GetComponent<RawImage>();
                if (img != null)
                {
                    img.texture = (i == idx) ? _texTabSel : _texTabNorm;
                    img.color = (i == idx)
                        ? (_texTabSel != null ? Color.white : new Color(0.95f, 0.65f, 0.1f))
                        : (_texTabNorm != null ? Color.white : new Color(0.12f, 0.28f, 0.50f));
                }
            }
            RebuildTabContent();
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        void ClearContent()
        {
            for (int i = _contentParent.childCount - 1; i >= 0; i--)
                Destroy(_contentParent.GetChild(i).gameObject);
        }

        void RebuildTabContent()
        {
            ClearContent();
            if (_activeTab == 0) BuildEventTab();
            else if (_activeTab == 1) BuildExchangeTab();
            else if (_activeTab == 2) BuildBattlePassTab();
            else BuildBossTab();
        }

        // TAB 1: SỰ KIỆN PHÚC LỢI & CHUỖI ĐIỂM DANH 7 NGÀY
        void BuildEventTab()
        {
            AddBanner("CHUỖI ĐIỂM DANH 7 NGÀY — CHẠM ĐỂ NHẬN QUÀ HẰNG NGÀY");

            // Crisp 7-Day Reward Card Strip
            var strip = new GameObject("Checkin7DayStrip", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            strip.transform.SetParent(_contentParent, false);
            strip.GetComponent<LayoutElement>().preferredHeight = 112f;
            var hlg = strip.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            string[] dayTitles = { "Ngày 1", "Ngày 2", "Ngày 3", "Ngày 4", "Ngày 5", "Ngày 6", "Ngày 7★" };
            string[] dayGifts = { "5M Vàng\n50 Ngọc", "10M Vàng\n80 Ngọc", "1x Đá\nMega", "25M Vàng\n180 Ngọc", "40M Vàng\n250 Ngọc", "10x STK\nBá Chủ", "VIP Pet\n+500 Ngọc" };
            for (int d = 0; d < 7; d++)
            {
                int dayNum = d + 1;
                bool isVip = (d == 6);
                Color borderCol = isVip ? new Color(1f, 0.84f, 0.22f) : new Color(0.24f, 0.78f, 1f);
                var card = new GameObject("DayCard_" + dayNum, typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(strip.transform, false);
                card.GetComponent<Image>().color = isVip ? new Color(0.22f, 0.16f, 0.05f, 0.96f) : new Color(0.06f, 0.18f, 0.34f, 0.96f);
                var ol = card.AddComponent<Outline>();
                ol.effectColor = borderCol;
                ol.effectDistance = new Vector2(isVip ? 2.2f : 1.5f, isVip ? -2.2f : -1.5f);
                card.GetComponent<Button>().onClick.AddListener(() => SendCmd("event_claim:login_" + dayNum));

                var dHdr = CreateText(card.transform, dayTitles[d], 11, FontStyle.Bold, isVip ? new Color(1f, 0.90f, 0.28f) : Color.white, TextAnchor.MiddleCenter);
                dHdr.rectTransform.anchorMin = new Vector2(0.04f, 0.76f); dHdr.rectTransform.anchorMax = new Vector2(0.96f, 0.97f);
                dHdr.rectTransform.offsetMin = Vector2.zero; dHdr.rectTransform.offsetMax = Vector2.zero;

                var dIco = new GameObject("GiftIco", typeof(RectTransform), typeof(RawImage));
                dIco.transform.SetParent(card.transform, false);
                var dRt = dIco.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0.26f, 0.36f); dRt.anchorMax = new Vector2(0.74f, 0.74f);
                dRt.offsetMin = Vector2.zero; dRt.offsetMax = Vector2.zero;
                var dRi = dIco.GetComponent<RawImage>();
                dRi.texture = PokeUiIconHelper.GetIconTexture(isVip ? "Pokedex/BagIcons/item_30" : null, isVip ? "star" : "gift", borderCol);
                dRi.raycastTarget = false;

                var dLbl = CreateText(card.transform, dayGifts[d], 10, FontStyle.Bold, isVip ? new Color(1f, 0.92f, 0.45f) : new Color(0.86f, 0.95f, 1f), TextAnchor.MiddleCenter);
                dLbl.rectTransform.anchorMin = new Vector2(0.04f, 0.03f); dLbl.rectTransform.anchorMax = new Vector2(0.96f, 0.36f);
                dLbl.rectTransform.offsetMin = Vector2.zero; dLbl.rectTransform.offsetMax = Vector2.zero;
            }

            AddBanner("SỰ KIỆN PHÚC LỢI & TÍCH LUỸ — NHẬN MẢNH PET & ĐÁ MEGA");
            AddActionRow("Đăng Nhập Ngày 1", "Nhận 50x Mảnh Ghép Pet + 10x Bóng Master", "NHẬN", () => SendCmd("event_claim:login_1"));
            AddActionRow("Đăng Nhập Ngày 3", "Nhận 1x Đá Mega Tự Chọn (Thủy/Hỏa/Thảo ID 3950-3952)", "NHẬN", () => SendCmd("event_claim:login_3"));
            AddActionRow("Đăng Nhập Ngày 7", "Nhận 20x Mảnh Sticker Bá Chủ (ID 3960) + 10x Cộng Hưởng (ID 3961)", "NHẬN", () => SendCmd("event_claim:login_7"));
            AddActionRow("Tích Luỹ Nạp Mốc 1", "Nhận 1x Lõi Tế Bào Zygarde Siêu VIP (ID 3953) + 50x Mảnh Zacian", "NHẬN", () => SendCmd("event_claim:topup_1"));
            AddActionRow("Tích Luỹ Nạp Mốc 2", "Nhận 1x Phiến Sáng Thế Arceus (ID 3917) + 50x Mảnh Sticker Bá Chủ", "NHẬN", () => SendCmd("event_claim:topup_2"));
            AddActionRow("Đua Top Lực Chiến Tuần", "Top 1: Full Sticker Bá Chủ + Cộng Hưởng Vua Kiếm / Vua Khiên", "XEM TOP", () => SendCmd("event_claim:top_power"));
        }

        // TAB 2: SỰ KIỆN ĐỔI (EXCHANGE SHOP)
        void BuildExchangeTab()
        {
            AddBanner("SỰ KIỆN ĐỔI QUÀ — ĐỔI VẬT PHẨM LẤY STICKER BÁ CHỦ & CỘNG HƯỞNG");
            AddActionRow(
                "Đổi 10x Mảnh Sticker Bá Chủ (ID 3960)",
                "Cần: 20x Huy Hiệu Sự Kiện + 500 Ngọc  |  Lượt: 10/10",
                "ĐỔI NGAY",
                () => SendCmd("event_exchange:sticker_bachu_10")
            );
            AddActionRow(
                "Đổi 10x Mảnh Sticker Cộng Hưởng (ID 3961)",
                "Cần: 25x Huy Hiệu Sự Kiện + 800 Ngọc  |  Lượt: 10/10",
                "ĐỔI NGAY",
                () => SendCmd("event_exchange:sticker_conghuong_10")
            );
            AddActionRow(
                "Đổi 1x Phiến Sáng Thế Arceus (ID 3917)",
                "Cần: 80x Huy Hiệu Sự Kiện + 100x Mảnh Ghép Thần  |  Lượt: 2/2",
                "ĐỔI NGAY",
                () => SendCmd("event_exchange:phien_sang_the")
            );
            AddActionRow(
                "Đổi 1x Rương Đá Mega Đệ Tử (ID 3950..3952)",
                "Cần: 15x Huy Hiệu Sự Kiện  |  Mở chọn Thủy / Hỏa / Thảo  |  Lượt: 5/5",
                "ĐỔI NGAY",
                () => SendCmd("event_exchange:da_mega_box")
            );
            AddActionRow(
                "Đổi 1x Lõi Tế Bào Zygarde Siêu VIP (ID 3953)",
                "Cần: 50x Huy Hiệu Sự Kiện  |  Tiến hoá Zygarde 10% -> 100%  |  Lượt: 3/3",
                "ĐỔI NGAY",
                () => SendCmd("event_exchange:zygarde_core")
            );
            AddActionRow(
                "Đổi 30x Mảnh Pet Tự Chọn (16 Dòng Dạng Thường)",
                "Cần: 30x Huy Hiệu Sự Kiện  |  Zacian, Zamazenta, Hoopa, Dialga, Palkia...  |  Lượt: 5/5",
                "ĐỔI NGAY",
                () => SendCmd("event_exchange:pet_shard_30")
            );
        }

        // TAB 3: LỆNH CHIẾN (BATTLE PASS LV 1 -> LV 50)
        void BuildBattlePassTab()
        {
            string vipStatus = _hasVipPass ? "<color=#FFD700>ĐÃ KÍCH HOẠT VIP</color>" : "<color=#A0C4FF>CHƯA KÍCH HOẠT VIP</color>";
            AddBanner($"LỆNH CHIẾN MÙA 1 — CẤP {_battlePassLevel}/50 (EXP {_battlePassExp}/1000) — {vipStatus}");

            // Top Control Row: Unlock VIP + Claim All
            AddActionRow(
                _hasVipPass ? "Lệnh Chiến VIP Đang Hoạt Động" : "Mở Khoá Lệnh Chiến VIP (Mở Toàn Bộ Hàng Vàng)",
                "Thưởng cuối Lv 50: 100x Sticker Bá Chủ (3960) + 100x Cộng Hưởng (3961) + Khung Vua Kiếm",
                _hasVipPass ? "NHẬN TẤT CẢ" : "MỞ VIP",
                () => {
                    if (!_hasVipPass) { _hasVipPass = true; SendCmd("battlepass:unlock_vip"); RebuildTabContent(); }
                    else SendCmd("battlepass:claim_all");
                }
            );

            // Milestone Rows (Free vs VIP)
            var tiers = new (int lv, string freeReward, string vipReward)[] {
                (1,  "20x Bóng Poké + 200 Ngọc",               "30x Mảnh Zacian Dạng Thường"),
                (5,  "10x Huy Hiệu Sự Kiện",                   "15x Mảnh Sticker Bá Chủ (3960)"),
                (10, "1x Đá Mega Starter (3950-3952)",         "20x Mảnh Sticker Cộng Hưởng (3961)"),
                (20, "30x Mảnh Ghép Pet Tự Chọn",              "1x Lõi Tế Bào Zygarde (3953)"),
                (30, "20x Mảnh Sticker Bá Chủ (3960)",         "50x Mảnh Sticker Bá Chủ (3960)"),
                (40, "20x Mảnh Sticker Cộng Hưởng (3961)",     "1x Phiến Sáng Thế Arceus (3917)"),
                (50, "50x Mảnh Pet Huyền Thoại",               "100x Sticker Bá Chủ + 100x Cộng Hưởng + Danh Hiệu")
            };

            foreach (var t in tiers)
            {
                bool unlocked = _battlePassLevel >= t.lv;
                string btnLabel = unlocked ? "NHẬN" : $"CẤP {t.lv}";
                AddActionRow(
                    $"Mốc Lệnh Chiến Lv.{t.lv}",
                    $"Thường: {t.freeReward}\n<color=#FFD700>VIP: {t.vipReward}</color>",
                    btnLabel,
                    () => SendCmd("battlepass:claim:" + t.lv)
                );
            }

            AddBanner("NHIỆM VỤ LỆNH CHIẾN (CÀY EXP LÊN CẤP)");
            AddActionRow("Nhiệm Vụ Ngày: Tiêu diệt 200 quái Pokémon", "+250 EXP Lệnh Chiến  |  Tiến độ: 200/200", "NHẬN EXP", () => { _battlePassExp += 250; SendCmd("battlepass:quest:daily_mob"); RebuildTabContent(); });
            AddActionRow("Nhiệm Vụ Ngày: Tham gia săn 1 Boss Thế Giới", "+350 EXP Lệnh Chiến  |  Tiến độ: 1/1", "NHẬN EXP", () => { _battlePassExp += 350; SendCmd("battlepass:quest:daily_boss"); RebuildTabContent(); });
            AddActionRow("Nhiệm Vụ Tuần: Tiến cấp Pet hoặc Đệ Tử 1 lần", "+800 EXP Lệnh Chiến  |  Tiến độ: 0/1", "ĐI LÀM", () => SendCmd("battlepass:quest:weekly_evolve"));
        }

        // TAB 4: SĂN BOSS & QUÀ TUẦN
        void BuildBossTab()
        {
            AddBanner("LỊCH BOSS THẾ GIỚI & RƯƠNG BOSS POKÉMON");
            AddActionRow("Boss Vua Kiếm Zacian & Vua Khiên Zamazenta", "Xuất hiện: 12:00 & 20:00 mỗi ngày — Rơi Mảnh Sticker Bá Chủ (3960)", "DỊCH CHUYỂN", () => SendCmd("boss_warp:zacian"));
            AddActionRow("Boss Ultra Necrozma & Unova Kyurem", "Xuất hiện: 15:00 & 21:30 mỗi ngày — Rơi Mảnh Sticker Cộng Hưởng (3961)", "DỊCH CHUYỂN", () => SendCmd("boss_warp:necrozma"));
            AddActionRow("Boss Arceus Sáng Thế (Siêu Boss Tuần)", "Xuất hiện: 20:30 Thứ 7 & Chủ Nhật — Rơi Phiến Sáng Thế (3917)", "DỊCH CHUYỂN", () => SendCmd("boss_warp:arceus"));
        }

        void AddBanner(string title)
        {
            var go = new GameObject("Banner");
            go.transform.SetParent(_contentParent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.08f, 0.30f, 0.56f, 0.92f);
            go.AddComponent<LayoutElement>().preferredHeight = 42;
            var txt = CreateText(go.transform, title, 17, FontStyle.Bold, new Color(0.95f, 0.96f, 1f), TextAnchor.MiddleLeft);
            var rt = txt.rectTransform;
            Stretch(rt);
            rt.offsetMin = new Vector2(14, 0);
        }

        void AddActionRow(string title, string desc, string btnText, Action onClick)
        {
            var row = new GameObject("Row");
            row.transform.SetParent(_contentParent, false);
            var rImg = row.AddComponent<RawImage>();
            rImg.texture = _texRow;
            rImg.color = _texRow != null ? Color.white : new Color(0.09f, 0.20f, 0.38f, 0.95f);
            row.AddComponent<LayoutElement>().preferredHeight = 86;

            var t1 = CreateText(row.transform, title, 18, FontStyle.Bold, new Color(1f, 0.93f, 0.52f), TextAnchor.UpperLeft);
            var t1rt = t1.rectTransform;
            t1rt.anchorMin = new Vector2(0.02f, 0.52f);
            t1rt.anchorMax = new Vector2(0.75f, 0.92f);
            t1rt.offsetMin = Vector2.zero; t1rt.offsetMax = Vector2.zero;

            var t2 = CreateText(row.transform, desc, 14, FontStyle.Normal, Color.white, TextAnchor.UpperLeft);
            t2.supportRichText = true;
            var t2rt = t2.rectTransform;
            t2rt.anchorMin = new Vector2(0.02f, 0.08f);
            t2rt.anchorMax = new Vector2(0.75f, 0.52f);
            t2rt.offsetMin = Vector2.zero; t2rt.offsetMax = Vector2.zero;

            var bGo = new GameObject("BtnAction");
            bGo.transform.SetParent(row.transform, false);
            var bImg = bGo.AddComponent<RawImage>();
            bImg.texture = _texBtnClaim;
            bImg.color = _texBtnClaim != null ? Color.white : new Color(0.15f, 0.72f, 0.35f);
            var brt = bGo.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.77f, 0.18f);
            brt.anchorMax = new Vector2(0.97f, 0.82f);
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;

            var btn = bGo.AddComponent<Button>();
            btn.onClick.AddListener(() => {
                MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                onClick?.Invoke();
            });
            var bt = CreateText(bGo.transform, btnText, 16, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(bt.rectTransform);
        }

        void SendCmd(string cmd)
        {
            Debug.Log("[MUBI Event] Command: " + cmd);
            try { MubiCommandBridge.SendCommand(cmd); } catch { }
            MubiSkillVFXManager.Instance?.PlaySkillBurst(cmd, new Vector2(0.5f, 0.5f), new Color(1f, 0.88f, 0.35f, 1f));
        }

        static Text CreateText(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt");
            go.transform.SetParent(p, false);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al;
            return t;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }
    }
}
