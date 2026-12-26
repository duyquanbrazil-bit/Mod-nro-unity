using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Dragon Hera-style Event & Pokémon Modal with a right-side vertical tab bar:
    ///   1. Điểm danh (7 ngày)     -> /diemdanh
    ///   2. Quà online (6 mốc)     -> /quaonline
    ///   3. Nhiệm vụ ngày          -> /nvngay
    ///   4. Tiến hoá đệ (5 bậc)    -> /xemtienhoa & /tienhoadetu
    ///   5. Hệ Pokémon (86 loài)   -> /pokemon & /event
    ///   6. Cải trang Fusion       -> 16 flagship Fashion/Fusion sets
    /// </summary>
    public class EventModalUI : MonoBehaviour
    {
        private GameObject _overlayRoot;
        private Transform _contentHost;
        private Text _headerTitle;
        private readonly List<Image> _tabBgs = new List<Image>();
        private readonly List<Text> _tabLabels = new List<Text>();

        private static readonly string[] TabNames =
        {
            "Điểm danh",
            "Quà online",
            "Nhiệm vụ ngày",
            "Tiến hoá đệ",
            "Hệ Pokémon",
            "Cải trang"
        };

        public static bool IsAnyOpen { get; private set; }
        public bool IsOpen => _overlayRoot != null && _overlayRoot.activeSelf;

        public void Build(Transform canvasRoot)
        {
            if (_overlayRoot != null) return;

            // Dim fullscreen backdrop
            Image bg = MubiTheme.CreateBox(canvasRoot, "MubiEventModalOverlay", MubiTheme.BgOverlay);
            bg.sprite = null;
            _overlayRoot = bg.gameObject;
            RectTransform bgRt = bg.rectTransform;
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            // Main container (centered, 940x540 in 1280x720 reference)
            GameObject shell = new GameObject("ModalShell", typeof(RectTransform));
            shell.transform.SetParent(_overlayRoot.transform, false);
            RectTransform shellRt = shell.GetComponent<RectTransform>();
            shellRt.anchorMin = new Vector2(0.5f, 0.5f);
            shellRt.anchorMax = new Vector2(0.5f, 0.5f);
            shellRt.sizeDelta = new Vector2(960f, 540f);

            // Left content panel (760px wide)
            Image mainFrame = MubiTheme.CreateBox(shell.transform, "MainFrame", MubiTheme.PanelBg, MubiTheme.Gold, 2f);
            RectTransform mainRt = mainFrame.rectTransform;
            mainRt.anchorMin = new Vector2(0f, 0f);
            mainRt.anchorMax = new Vector2(0f, 1f);
            mainRt.pivot = new Vector2(0f, 0.5f);
            mainRt.sizeDelta = new Vector2(760f, 0f);
            mainRt.anchoredPosition = Vector2.zero;

            // Top header bar inside MainFrame
            Image headerBar = MubiTheme.CreateBox(mainFrame.transform, "HeaderBar", MubiTheme.CardBg, MubiTheme.GoldDark, 1f);
            RectTransform hdrRt = headerBar.rectTransform;
            hdrRt.anchorMin = new Vector2(0f, 1f);
            hdrRt.anchorMax = new Vector2(1f, 1f);
            hdrRt.pivot = new Vector2(0.5f, 1f);
            hdrRt.sizeDelta = new Vector2(-20f, 58f);
            hdrRt.anchoredPosition = new Vector2(0f, -10f);

            _headerTitle = MubiTheme.CreateLabel(headerBar.transform, "HeaderTitle", "SỰ KIỆN MUBI POKÉMON", 22, MubiTheme.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            RectTransform titleRt = _headerTitle.rectTransform;
            titleRt.anchorMin = new Vector2(0f, 0f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.offsetMin = new Vector2(18f, 0f);
            titleRt.offsetMax = new Vector2(-60f, 0f);

            Button closeBtn = MubiTheme.CreateButton(headerBar.transform, "CloseBtn", "✕", MubiTheme.Crimson, Color.white, 20, Hide, MubiTheme.Gold);
            RectTransform closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 0.5f);
            closeRt.anchorMax = new Vector2(1f, 0.5f);
            closeRt.pivot = new Vector2(1f, 0.5f);
            closeRt.sizeDelta = new Vector2(44f, 40f);
            closeRt.anchoredPosition = new Vector2(-10f, 0f);

            // Body host inside MainFrame
            GameObject body = new GameObject("BodyHost", typeof(RectTransform));
            body.transform.SetParent(mainFrame.transform, false);
            RectTransform bodyRt = body.GetComponent<RectTransform>();
            bodyRt.anchorMin = new Vector2(0f, 0f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.offsetMin = new Vector2(16f, 16f);
            bodyRt.offsetMax = new Vector2(-16f, -78f);
            _contentHost = body.transform;

            // Right-side vertical tab rail (Dragon Hera style, 190px wide)
            GameObject tabRail = new GameObject("RightTabRail", typeof(RectTransform), typeof(VerticalLayoutGroup));
            tabRail.transform.SetParent(shell.transform, false);
            RectTransform railRt = tabRail.GetComponent<RectTransform>();
            railRt.anchorMin = new Vector2(1f, 0f);
            railRt.anchorMax = new Vector2(1f, 1f);
            railRt.pivot = new Vector2(1f, 0.5f);
            railRt.sizeDelta = new Vector2(190f, 0f);
            railRt.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup vlg = tabRail.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.padding = new RectOffset(6, 0, 12, 12);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = true;

            _tabBgs.Clear();
            _tabLabels.Clear();
            string[] tabResIcons = {
                null,
                "Pokedex/BagIcons/item_30",
                null,
                "Pokedex/UI/pdx_badge_synergy",
                "Pokedex/UI/pdx_btn_pokeball_gold",
                "Pokedex/UI/pdx_badge_overlord"
            };
            string[] tabFallbackKinds = { "calendar", "gift", "quest", "evolve", "pokeball", "star" };
            Color[] tabAccentCols = { MubiTheme.Gold, MubiTheme.Emerald, MubiTheme.Cyan, MubiTheme.Purple, MubiTheme.Crimson, MubiTheme.Gold };

            for (int i = 0; i < TabNames.Length; i++)
            {
                int idx = i;
                Button tb = MubiTheme.CreateButton(tabRail.transform, "Tab_" + idx, TabNames[idx], MubiTheme.CardBg, MubiTheme.TextSub, 15, () => SelectTab(idx), MubiTheme.GoldDark);
                _tabBgs.Add(tb.GetComponent<Image>());
                Text lbl = tb.GetComponentInChildren<Text>();
                _tabLabels.Add(lbl);

                // Synchronized icon on the left of every tab button label
                GameObject icoGo = new GameObject("TabIcon", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(tb.transform, false);
                RectTransform irt = icoGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.05f, 0.16f);
                irt.anchorMax = new Vector2(0.27f, 0.84f);
                irt.offsetMin = Vector2.zero;
                irt.offsetMax = Vector2.zero;
                RawImage ri = icoGo.GetComponent<RawImage>();
                ri.texture = PokeUiIconHelper.GetIconTexture(tabResIcons[i], tabFallbackKinds[i], tabAccentCols[i]);
                ri.raycastTarget = false;

                if (lbl != null)
                {
                    lbl.alignment = TextAnchor.MiddleLeft;
                    lbl.rectTransform.anchorMin = new Vector2(0.30f, 0f);
                    lbl.rectTransform.anchorMax = new Vector2(0.96f, 1f);
                    lbl.rectTransform.offsetMin = Vector2.zero;
                    lbl.rectTransform.offsetMax = Vector2.zero;
                }
            }

            SelectTab(0);
            _overlayRoot.SetActive(false);
        }

        public void Show(int tabIndex = 0)
        {
            if (_overlayRoot == null) return;
            PokeUiIconHelper.BeginOpenModal("EventModalUI");
            _overlayRoot.SetActive(true);
            IsAnyOpen = true;
            var c = _overlayRoot != null ? _overlayRoot.GetComponentInParent<Canvas>() : null;
            if (c != null) { c.overrideSorting = true; c.sortingOrder = 999; }
            SelectTab(tabIndex);
        }

        public void Hide()
        {
            IsAnyOpen = false;
            if (_overlayRoot != null) _overlayRoot.SetActive(false);
            PokeUiIconHelper.OnModalClosed();
        }

        public void SelectTab(int index)
        {
            for (int i = 0; i < _tabBgs.Count; i++)
            {
                bool active = (i == index);
                _tabBgs[i].color = active ? MubiTheme.Gold : MubiTheme.CardBg;
                _tabLabels[i].color = active ? new Color(0.08f, 0.08f, 0.12f, 1f) : MubiTheme.TextMain;
            }

            for (int c = _contentHost.childCount - 1; c >= 0; c--)
                Destroy(_contentHost.GetChild(c).gameObject);

            switch (index)
            {
                case 0: BuildCheckinTab(); break;
                case 1: BuildOnlineGiftsTab(); break;
                case 2: BuildDailyQuestTab(); break;
                case 3: BuildPetEvoTab(); break;
                case 4: BuildPokemonTab(); break;
                case 5: BuildFashionTab(); break;
            }
        }

        // ==================== TAB 1: ĐIỂM DANH 7 NGÀY ====================
        private void BuildCheckinTab()
        {
            _headerTitle.text = "ĐIỂM DANH HẰNG NGÀY (CHUỖI 7 NGÀY)";
            GridLayoutGroup grid = CreateGrid(_contentHost, 4, new Vector2(168f, 146f), new Vector2(12f, 12f), 80f);
            string[] dayHeaders = { "NGÀY 1", "NGÀY 2", "NGÀY 3", "NGÀY 4", "NGÀY 5", "NGÀY 6", "NGÀY 7 ★ VIP" };
            string[] rewards =
            {
                "5M Vàng\n50 Ngọc",
                "10M Vàng\n80 Ngọc",
                "15M Vàng\n120 Ngọc",
                "25M Vàng\n180 Ngọc",
                "40M Vàng\n250 Ngọc",
                "60M Vàng\n350 Ngọc",
                "100M Vàng + 500 Ngọc\n+ Trứng Hiếm"
            };
            for (int i = 0; i < rewards.Length; i++)
            {
                bool isVip = (i == 6);
                Color borderCol = isVip ? MubiTheme.Gold : MubiTheme.Cyan;
                Image card = MubiTheme.CreateBox(grid.transform, "Day_" + (i + 1), isVip ? MubiTheme.CardHighlight : MubiTheme.CardBg, borderCol, isVip ? 2.5f : 1.6f);

                // Top Day Banner Strip
                Image hdr = MubiTheme.CreateBox(card.transform, "DayHdr", isVip ? MubiTheme.Gold : new Color(0.08f, 0.28f, 0.48f, 1f));
                hdr.rectTransform.anchorMin = new Vector2(0.03f, 0.76f);
                hdr.rectTransform.anchorMax = new Vector2(0.97f, 0.96f);
                hdr.rectTransform.offsetMin = Vector2.zero;
                hdr.rectTransform.offsetMax = Vector2.zero;
                Text hdrTxt = MubiTheme.CreateLabel(hdr.transform, "HdrLbl", dayHeaders[i], 12, isVip ? new Color(0.08f, 0.08f, 0.12f, 1f) : Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
                Stretch(hdrTxt.rectTransform, 0f);

                // Gift / Star Icon in center
                GameObject icoGo = new GameObject("GiftIcon", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(card.transform, false);
                RectTransform irt = icoGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.32f, 0.38f);
                irt.anchorMax = new Vector2(0.68f, 0.73f);
                irt.offsetMin = Vector2.zero;
                irt.offsetMax = Vector2.zero;
                RawImage ri = icoGo.GetComponent<RawImage>();
                ri.texture = PokeUiIconHelper.GetIconTexture(isVip ? "Pokedex/BagIcons/item_30" : null, isVip ? "star" : "gift", borderCol);
                ri.raycastTarget = false;

                // Reward text at bottom
                Text lbl = MubiTheme.CreateLabel(card.transform, "Lbl", rewards[i], 13, isVip ? MubiTheme.Gold : MubiTheme.TextMain, TextAnchor.MiddleCenter, FontStyle.Bold);
                lbl.rectTransform.anchorMin = new Vector2(0.04f, 0.04f);
                lbl.rectTransform.anchorMax = new Vector2(0.96f, 0.37f);
                lbl.rectTransform.offsetMin = Vector2.zero;
                lbl.rectTransform.offsetMax = Vector2.zero;
            }

            AddFooterButtons(("NHẬN QUÀ ĐIỂM DANH HÔM NAY", MubiTheme.Gold, new Color(0.08f, 0.08f, 0.12f, 1f), () => MubiCommandBridge.SendCommand("/diemdanh", "Đang nhận quà Điểm danh...")));
        }

        // ==================== TAB 2: QUÀ ONLINE 6 MỐC ====================
        private void BuildOnlineGiftsTab()
        {
            _headerTitle.text = "QUÀ ONLINE TÍCH LŨY (6 MỐC PHÚT)";
            GridLayoutGroup grid = CreateGrid(_contentHost, 3, new Vector2(226f, 140f), new Vector2(14f, 14f), 80f);
            string[] milestones =
            {
                "5 PHÚT\n2M Vàng + 20 Ngọc",
                "15 PHÚT\n5M Vàng + 40 Ngọc",
                "30 PHÚT\n10M Vàng + 80 Ngọc",
                "60 PHÚT\n20M Vàng + 150 Ngọc",
                "90 PHÚT\n35M Vàng + 250 Ngọc",
                "120 PHÚT (MAX)\n60M Vàng + 400 Ngọc"
            };
            for (int i = 0; i < milestones.Length; i++)
            {
                Image card = MubiTheme.CreateBox(grid.transform, "OL_" + i, MubiTheme.CardBg, i == 5 ? MubiTheme.Gold : MubiTheme.Cyan, 1.5f);
                Text lbl = MubiTheme.CreateLabel(card.transform, "Lbl", milestones[i], 16, i == 5 ? MubiTheme.Gold : MubiTheme.TextMain, TextAnchor.MiddleCenter, FontStyle.Bold);
                Stretch(lbl.rectTransform, 8f);
            }

            AddFooterButtons(("NHẬN QUÀ ONLINE", MubiTheme.Emerald, Color.white, () => MubiCommandBridge.SendCommand("/quaonline", "Đang nhận Quà Online...")));
        }

        // ==================== TAB 3: NHIỆM VỤ NGÀY & GIỜ VÀNG ====================
        private void BuildDailyQuestTab()
        {
            _headerTitle.text = "NHIỆM VỤ NGÀY & GIỜ VÀNG TNSM";
            VerticalLayoutGroup v = CreateStack(_contentHost, 12f, 80f);

            AddInfoCard(v.transform, "NHIỆM VỤ 1: HẠ GỤC QUÁI HẰNG NGÀY", "Mục tiêu: 50 Quái Pokémon  |  Thưởng: 15M Vàng + 100 Ngọc", MubiTheme.Cyan);
            AddInfoCard(v.transform, "NHIỆM VỤ 2: SĂN BOSS CỘNG HƯỞNG", "Mục tiêu: 1 Boss  |  Thưởng: 50M Vàng + 300 Ngọc + Cơ hội Set Boss SKH", MubiTheme.Crimson);
            AddInfoCard(v.transform, "GIỜ VÀNG x2/x3 TNSM & BOSS SỰ KIỆN", "Mở hằng ngày theo lịch Admin Swing Panel (mặc định 19h–21h)", MubiTheme.Gold);

            AddFooterButtons(
                ("KIỂM TRA / NHẬN THƯỞNG NV", MubiTheme.Gold, new Color(0.08f, 0.08f, 0.12f, 1f), () => MubiCommandBridge.SendCommand("/nvngay", "Đang kiểm tra Nhiệm vụ ngày...")),
                ("XEM LỊCH EVENT", MubiTheme.Cyan, new Color(0.05f, 0.08f, 0.14f, 1f), () => MubiCommandBridge.SendCommand("/event", "Đang xem tổng quan Event..."))
            );
        }

        // ==================== TAB 4: TIẾN HOÁ ĐỆ TỬ 5 BẬC ====================
        private void BuildPetEvoTab()
        {
            _headerTitle.text = "TIẾN HOÁ ĐỆ TỬ MEGA DẠNG NGƯỜI (5 BẬC)";
            VerticalLayoutGroup v = CreateStack(_contentHost, 6f, 76f);

            string[] tiers =
            {
                "Bậc 1 — THƯỜNG: +20% HP/KI/SĐ (Mewtwo X, Lucario, Gallade, Gardevoir...)",
                "Bậc 2 — MEGA: +45% HP/KI/SĐ, +5 Chí mạng",
                "Bậc 3 — BÁ CHỦ: +80% HP/KI/SĐ, +10 Chí mạng",
                "Bậc 4 — CỘNG HƯỞNG: +130% HP/KI/SĐ, +15 Chí mạng",
                "Bậc 5 — CỰC ĐẠI: +200% HP/KI/SĐ, +25 Chí mạng (Dạng Giáp / Đặc Biệt)"
            };
            for (int i = 0; i < tiers.Length; i++)
                AddInfoCard(v.transform, "BẬC " + (i + 1), tiers[i], MubiTheme.EvoTierColors[i], 46f);

            AddFooterButtons(
                ("XEM BẬC HIỆN TẠI", MubiTheme.Cyan, new Color(0.05f, 0.08f, 0.14f, 1f), () => MubiCommandBridge.SendCommand("/xemtienhoa", "Đang xem bậc Tiến hoá đệ...")),
                ("TIẾN HOÁ NGAY", MubiTheme.Purple, Color.white, () => MubiCommandBridge.SendCommand("/tienhoadetu", "Đang tiến hoá đệ tử..."))
            );
        }

        // ==================== TAB 5: HỆ THỐNG POKÉMON (86 LOÀI) ====================
        private void BuildPokemonTab()
        {
            _headerTitle.text = "HỆ THỐNG POKÉMON RIÊNG (86 LOÀI)";
            GridLayoutGroup grid = CreateGrid(_contentHost, 2, new Vector2(350f, 155f), new Vector2(16f, 16f), 80f);

            AddStatTile(grid.transform, "56 PET BẬC SS / SS+", "Arceus, Rayquaza, Primal Kyogre/Groudon, Ultra Necrozma, Zacian, Eternatus, Koraidon, Miraidon...", MubiTheme.Emerald);
            AddStatTile(grid.transform, "12 BOSS CỘNG HƯỞNG", "Rơi 8 Set Boss Kích Hoạt (SKH): Thunder, Ho-Oh, Mars, Origin, Eternity, Endless, Regigigas, Doyen", MubiTheme.Crimson);
            AddStatTile(grid.transform, "8 ĐỆ TỬ MEGA DẠNG NGƯỜI", "Mewtwo X, Mewtwo Hắc, Lucario, Gallade, Gardevoir, Blaziken, Medicham, Lopunny (5 bậc tiến hoá)", MubiTheme.Purple);
            AddStatTile(grid.transform, "10+ QUÁI BẢN ĐỒ", "Các loài dưới bậc SS + đồng bộ bộ 111 sprite quái Pokémon bản đồ", MubiTheme.Cyan);

            AddFooterButtons(
                ("MỞ THẺ POKÉMON", MubiTheme.Emerald, Color.white, () => MubiCommandBridge.SendCommand("/pokemon", "Đang mở thông tin Pokémon...")),
                ("TỔNG QUAN EVENT", MubiTheme.Gold, new Color(0.08f, 0.08f, 0.12f, 1f), () => MubiCommandBridge.SendCommand("/event", "Đang mở Event..."))
            );
        }

        // ==================== TAB 6: CẢI TRANG FUSION (SRC POKE) ====================
        private void BuildFashionTab()
        {
            _headerTitle.text = "CẢI TRANG NHÂN VẬT CHÍNH (118 BỘ SRC POKE)";
            VerticalLayoutGroup v = CreateStack(_contentHost, 10f, 80f);

            AddInfoCard(v.transform, "NHÓM FUSION CROSSOVER (DM_ZJ_)", "Fusion K, Long Sĩ, Lộ Triệt, Thác Nhân, Hạng Vũ, Tiểu Dã, Du (ID 3800–3806)", MubiTheme.Gold);
            AddInfoCard(v.transform, "NHÓM CHAMPION & MASTER (HT_ZJ_)", "Huyền Thoại Red, Steven, Leon, Lance, Lysandre, Lillie, Hoàng Tử N, Serena, Giovanni (ID 3807–3815)", MubiTheme.Cyan);
            AddInfoCard(v.transform, "TƯƠNG THÍCH 3D GLB & SERVER", "Khớp thẳng bảng character_fashion_catalog (118 bộ) và char_disciple_manifest.json trên VPS", MubiTheme.Purple);

            AddFooterButtons(("ĐÓNG BẢNG", MubiTheme.CardHighlight, MubiTheme.TextMain, Hide));
        }

        // ==================== LAYOUT HELPERS ====================
        private GridLayoutGroup CreateGrid(Transform parent, int cols, Vector2 cellSize, Vector2 spacing, float bottomReserve)
        {
            GameObject go = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(0f, bottomReserve);
            rt.offsetMax = Vector2.zero;

            GridLayoutGroup glg = go.GetComponent<GridLayoutGroup>();
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = cols;
            glg.cellSize = cellSize;
            glg.spacing = spacing;
            glg.childAlignment = TextAnchor.UpperCenter;
            return glg;
        }

        private VerticalLayoutGroup CreateStack(Transform parent, float spacing, float bottomReserve)
        {
            GameObject go = new GameObject("Stack", typeof(RectTransform), typeof(VerticalLayoutGroup));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(0f, bottomReserve);
            rt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = go.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            return vlg;
        }

        private void AddInfoCard(Transform parent, string title, string desc, Color accent, float height = 96f)
        {
            Image card = MubiTheme.CreateBox(parent, "InfoCard", MubiTheme.CardBg, accent, 1.5f);
            LayoutElement le = card.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;

            Text t1 = MubiTheme.CreateLabel(card.transform, "Title", title, 16, accent, TextAnchor.UpperLeft, FontStyle.Bold);
            t1.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            t1.rectTransform.anchorMax = new Vector2(1f, 1f);
            t1.rectTransform.offsetMin = new Vector2(14f, 0f);
            t1.rectTransform.offsetMax = new Vector2(-14f, -8f);

            Text t2 = MubiTheme.CreateLabel(card.transform, "Desc", desc, 14, MubiTheme.TextMain, TextAnchor.LowerLeft, FontStyle.Normal);
            t2.rectTransform.anchorMin = new Vector2(0f, 0f);
            t2.rectTransform.anchorMax = new Vector2(1f, 0.58f);
            t2.rectTransform.offsetMin = new Vector2(14f, 8f);
            t2.rectTransform.offsetMax = new Vector2(-14f, 0f);
        }

        private void AddStatTile(Transform parent, string title, string desc, Color accent)
        {
            Image card = MubiTheme.CreateBox(parent, "Tile", MubiTheme.CardBg, accent, 1.5f);
            Text t1 = MubiTheme.CreateLabel(card.transform, "Title", title, 17, accent, TextAnchor.UpperLeft, FontStyle.Bold);
            t1.rectTransform.anchorMin = new Vector2(0f, 0.65f);
            t1.rectTransform.anchorMax = new Vector2(1f, 1f);
            t1.rectTransform.offsetMin = new Vector2(14f, 0f);
            t1.rectTransform.offsetMax = new Vector2(-14f, -12f);

            Text t2 = MubiTheme.CreateLabel(card.transform, "Desc", desc, 14, MubiTheme.TextSub, TextAnchor.UpperLeft, FontStyle.Normal);
            t2.rectTransform.anchorMin = new Vector2(0f, 0f);
            t2.rectTransform.anchorMax = new Vector2(1f, 0.65f);
            t2.rectTransform.offsetMin = new Vector2(14f, 10f);
            t2.rectTransform.offsetMax = new Vector2(-14f, -4f);
        }

        private void AddFooterButtons(params (string label, Color bg, Color fg, UnityEngine.Events.UnityAction act)[] buttons)
        {
            GameObject bar = new GameObject("FooterBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bar.transform.SetParent(_contentHost, false);
            RectTransform rt = bar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(0f, 58f);
            rt.anchoredPosition = Vector2.zero;

            HorizontalLayoutGroup hlg = bar.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            foreach (var b in buttons)
                MubiTheme.CreateButton(bar.transform, "Btn_" + b.label, b.label, b.bg, b.fg, 17, b.act, MubiTheme.Gold);
        }

        private static void Stretch(RectTransform rt, float pad)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }
    }
}
