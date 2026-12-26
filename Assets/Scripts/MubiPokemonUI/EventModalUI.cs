using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Dragon Hera-style 6-Tab Event & Evolution Modal with REAL persisted rewards!
    /// Every button works immediately (no dead slash commands) and feeds real
    /// Evolution Shards (Bá Chủ / Cộng Hưởng / Dynamax), EXP Stones, Berries,
    /// Skill Books, Gear Stones, and Gene DNA directly into PokePetProgressStore.
    /// </summary>
    public class EventModalUI : MonoBehaviour
    {
        private GameObject _overlayRoot;
        private Transform _contentHost;
        private Text _headerTitle;
        private Text _feedbackBanner;
        private readonly List<Image> _tabBgs = new List<Image>();
        private readonly List<Text> _tabLabels = new List<Text>();
        private int _currentTab = 0;
        private static float _sessionStartTime = -1f;

        private static readonly string[] TabNames =
        {
            "Điểm danh",
            "Quà online",
            "Nhiệm vụ ngày",
            "Tiến hoá Pet",
            "Hệ Pokémon",
            "Đệ Tử PKM"
        };

        public static bool IsAnyOpen { get; private set; }
        public bool IsOpen => _overlayRoot != null && _overlayRoot.activeSelf;

        private void Awake()
        {
            if (_sessionStartTime < 0f) _sessionStartTime = Time.unscaledTime;
        }

        public void Build(Transform canvasRoot)
        {
            if (_overlayRoot != null) return;

            Image bg = MubiTheme.CreateBox(canvasRoot, "MubiEventModalOverlay", MubiTheme.BgOverlay);
            bg.sprite = null;
            _overlayRoot = bg.gameObject;
            Stretch(bg.rectTransform, 0f);

            GameObject shell = new GameObject("ModalShell", typeof(RectTransform));
            shell.transform.SetParent(_overlayRoot.transform, false);
            RectTransform shellRt = shell.GetComponent<RectTransform>();
            shellRt.anchorMin = new Vector2(0.5f, 0.5f);
            shellRt.anchorMax = new Vector2(0.5f, 0.5f);
            shellRt.sizeDelta = new Vector2(1020f, 580f);

            Image mainFrame = MubiTheme.CreateBox(shell.transform, "MainFrame", MubiTheme.PanelBg, MubiTheme.Gold, 1.5f);
            RectTransform mainRt = mainFrame.rectTransform;
            mainRt.anchorMin = new Vector2(0f, 0f);
            mainRt.anchorMax = new Vector2(0f, 1f);
            mainRt.pivot = new Vector2(0f, 0.5f);
            mainRt.sizeDelta = new Vector2(815f, 0f);
            mainRt.anchoredPosition = Vector2.zero;

            Image headerBar = MubiTheme.CreateBox(mainFrame.transform, "HeaderBar", MubiTheme.CardBg);
            RectTransform hdrRt = headerBar.rectTransform;
            hdrRt.anchorMin = new Vector2(0f, 1f);
            hdrRt.anchorMax = new Vector2(1f, 1f);
            hdrRt.pivot = new Vector2(0.5f, 1f);
            hdrRt.sizeDelta = new Vector2(-16f, 54f);
            hdrRt.anchoredPosition = new Vector2(0f, -8f);

            _headerTitle = MubiTheme.CreateLabel(headerBar.transform, "HeaderTitle", "SỰ KIỆN MUBI POKÉMON", 20, MubiTheme.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            _headerTitle.rectTransform.anchorMin = Vector2.zero;
            _headerTitle.rectTransform.anchorMax = Vector2.one;
            _headerTitle.rectTransform.offsetMin = new Vector2(16f, 0f);
            _headerTitle.rectTransform.offsetMax = new Vector2(-58f, 0f);

            Button closeBtn = MubiTheme.CreateButton(headerBar.transform, "CloseBtn", "✕", MubiTheme.Crimson, Color.white, 20, Hide);
            RectTransform closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 0.5f);
            closeRt.anchorMax = new Vector2(1f, 0.5f);
            closeRt.pivot = new Vector2(1f, 0.5f);
            closeRt.sizeDelta = new Vector2(44f, 40f);
            closeRt.anchoredPosition = new Vector2(-8f, 0f);

            // Live Feedback Toast strip inside Event Modal
            Image fbBar = MubiTheme.CreateBox(mainFrame.transform, "FeedbackBar", new Color(0.05f, 0.16f, 0.30f, 0.96f));
            RectTransform fbRt = fbBar.rectTransform;
            fbRt.anchorMin = new Vector2(0f, 1f);
            fbRt.anchorMax = new Vector2(1f, 1f);
            fbRt.pivot = new Vector2(0.5f, 1f);
            fbRt.sizeDelta = new Vector2(-24f, 30f);
            fbRt.anchoredPosition = new Vector2(0f, -68f);
            _feedbackBanner = MubiTheme.CreateLabel(fbBar.transform, "FeedbackTxt", "Chạm nút bên dưới để nhận quà thật vào kho nâng cấp Pet 7-Tab!", 13, new Color(0.55f, 0.96f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(_feedbackBanner.rectTransform, 0f);

            GameObject body = new GameObject("BodyHost", typeof(RectTransform));
            body.transform.SetParent(mainFrame.transform, false);
            RectTransform bodyRt = body.GetComponent<RectTransform>();
            bodyRt.anchorMin = new Vector2(0f, 0f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.offsetMin = new Vector2(14f, 14f);
            bodyRt.offsetMax = new Vector2(-14f, -106f);
            _contentHost = body.transform;

            // Right-side vertical Dragon Hera tab rail
            GameObject tabRail = new GameObject("RightTabRail", typeof(RectTransform), typeof(VerticalLayoutGroup));
            tabRail.transform.SetParent(shell.transform, false);
            RectTransform railRt = tabRail.GetComponent<RectTransform>();
            railRt.anchorMin = new Vector2(1f, 0f);
            railRt.anchorMax = new Vector2(1f, 1f);
            railRt.pivot = new Vector2(1f, 0.5f);
            railRt.sizeDelta = new Vector2(196f, 0f);
            railRt.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup vlg = tabRail.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(6, 0, 10, 10);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = true;

            _tabBgs.Clear();
            _tabLabels.Clear();
            string[] tabResIcons = { null, "Pokedex/BagIcons/item_30", null, "Pokedex/UI/pdx_badge_synergy", "Pokedex/UI/pdx_btn_pokeball_gold", "Pokedex/UI/pdx_badge_overlord" };
            string[] tabFallbackKinds = { "calendar", "gift", "quest", "evolve", "pokeball", "star" };
            Color[] tabAccentCols = { MubiTheme.Gold, MubiTheme.Emerald, MubiTheme.Cyan, MubiTheme.Purple, MubiTheme.Crimson, MubiTheme.Gold };

            for (int i = 0; i < TabNames.Length; i++)
            {
                int idx = i;
                Button tb = MubiTheme.CreateButton(tabRail.transform, "Tab_" + idx, TabNames[idx], MubiTheme.CardBg, MubiTheme.TextSub, 14, () => SelectTab(idx));
                _tabBgs.Add(tb.GetComponent<Image>());
                Text lbl = tb.GetComponentInChildren<Text>();
                _tabLabels.Add(lbl);

                GameObject icoGo = new GameObject("TabIcon", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(tb.transform, false);
                RectTransform irt = icoGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.05f, 0.16f);
                irt.anchorMax = new Vector2(0.26f, 0.84f);
                irt.offsetMin = Vector2.zero; irt.offsetMax = Vector2.zero;
                RawImage ri = icoGo.GetComponent<RawImage>();
                ri.texture = PokeUiIconHelper.GetIconTexture(tabResIcons[i], tabFallbackKinds[i], tabAccentCols[i]);
                ri.raycastTarget = false;

                if (lbl != null)
                {
                    lbl.alignment = TextAnchor.MiddleLeft;
                    lbl.rectTransform.anchorMin = new Vector2(0.29f, 0f);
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
            var c = _overlayRoot.GetComponentInParent<Canvas>();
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
            _currentTab = Mathf.Clamp(index, 0, TabNames.Length - 1);
            for (int i = 0; i < _tabBgs.Count; i++)
            {
                bool active = (i == _currentTab);
                _tabBgs[i].color = active ? MubiTheme.Gold : MubiTheme.CardBg;
                _tabLabels[i].color = active ? new Color(0.08f, 0.08f, 0.12f, 1f) : MubiTheme.TextMain;
            }

            for (int c = _contentHost.childCount - 1; c >= 0; c--)
                Destroy(_contentHost.GetChild(c).gameObject);

            switch (_currentTab)
            {
                case 0: BuildCheckinTab(); break;
                case 1: BuildOnlineGiftsTab(); break;
                case 2: BuildDailyQuestTab(); break;
                case 3: BuildPetEvoTab(); break;
                case 4: BuildPokemonTab(); break;
                case 5: BuildDisciplePokemonTab(); break;
            }
        }

        private void SetFeedback(string msg)
        {
            if (_feedbackBanner != null) _feedbackBanner.text = msg;
        }

        // ==================== TAB 1: ĐIỂM DANH 7 NGÀY (HOẠT ĐỘNG THẬT) ====================
        private void BuildCheckinTab()
        {
            int claimedDays = PokePetProgressStore.CheckinDaysClaimed;
            bool claimedToday = PokePetProgressStore.LastCheckinDate == DateTime.Now.ToString("yyyyMMdd");
            _headerTitle.text = $"ĐIỂM DANH CHUỖI 7 NGÀY ({claimedDays}/7 NGÀY)";

            GridLayoutGroup grid = CreateGrid(_contentHost, 4, new Vector2(182f, 152f), new Vector2(10f, 10f), 70f);
            string[] rewards =
            {
                "+50 Mảnh Bá Chủ\n+15 Đá EXP",
                "+60 Mảnh Bá Chủ\n+15 Quả Berry",
                "+60 Mảnh CH\n+12 Sách Kỹ Năng",
                "+80 Mảnh Bá Chủ\n+15 Đá Cường Hoá",
                "+80 Mảnh CH\n+20 Viên HL",
                "+150 Mảnh Dynamax\n+12 Gen DNA",
                "+200 BC + 150 CH\n+300 Mảnh Dynamax"
            };

            for (int i = 0; i < 7; i++)
            {
                bool done = i < claimedDays;
                bool isNext = (i == claimedDays && !claimedToday);
                Color acc = done ? MubiTheme.Emerald : (isNext ? MubiTheme.Gold : MubiTheme.Cyan);
                Image card = MubiTheme.CreateBox(grid.transform, "Day_" + (i + 1), done ? new Color(0.06f, 0.22f, 0.16f, 0.96f) : MubiTheme.CardBg);

                Image hdr = MubiTheme.CreateBox(card.transform, "Hdr", acc);
                hdr.rectTransform.anchorMin = new Vector2(0f, 0.78f); hdr.rectTransform.anchorMax = Vector2.one;
                hdr.rectTransform.offsetMin = Vector2.zero; hdr.rectTransform.offsetMax = Vector2.zero;
                string dayTxt = done ? $"NGÀY {i + 1} ✓ ĐÃ NHẬN" : (i == 6 ? "NGÀY 7 ★ VIP" : $"NGÀY {i + 1}");
                Text ht = MubiTheme.CreateLabel(hdr.transform, "HT", dayTxt, 11, new Color(0.05f, 0.06f, 0.10f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold);
                Stretch(ht.rectTransform, 0f);

                var icoGo = new GameObject("Ico", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(card.transform, false);
                var irt = icoGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.32f, 0.40f); irt.anchorMax = new Vector2(0.68f, 0.75f);
                irt.offsetMin = Vector2.zero; irt.offsetMax = Vector2.zero;
                var ri = icoGo.GetComponent<RawImage>();
                ri.texture = PokeUiIconHelper.GetIconTexture(i == 6 ? "Pokedex/BagIcons/item_30" : null, i == 6 ? "star" : "gift", acc);
                ri.raycastTarget = false;

                Text lbl = MubiTheme.CreateLabel(card.transform, "Lbl", rewards[i], 12, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
                lbl.rectTransform.anchorMin = new Vector2(0.04f, 0.04f); lbl.rectTransform.anchorMax = new Vector2(0.96f, 0.39f);
                lbl.rectTransform.offsetMin = Vector2.zero; lbl.rectTransform.offsetMax = Vector2.zero;
            }

            AddFooterButtons((claimedToday ? "HÔM NAY ĐÃ ĐIỂM DANH ✓" : "NHẬN QUÀ ĐIỂM DANH NGÀY " + (claimedDays + 1),
                claimedToday ? new Color(0.24f, 0.34f, 0.42f) : MubiTheme.Gold,
                claimedToday ? Color.white : new Color(0.06f, 0.06f, 0.10f), () =>
            {
                if (PokePetProgressStore.LastCheckinDate == DateTime.Now.ToString("yyyyMMdd"))
                {
                    SetFeedback("Bạn đã nhận quà Điểm danh hôm nay rồi! Hãy quay lại vào ngày mai.");
                    return;
                }
                int day = PokePetProgressStore.CheckinDaysClaimed;
                switch (day)
                {
                    case 0: PokePetProgressStore.ShardsBaChu += 50; PokePetProgressStore.ExpStones += 15; break;
                    case 1: PokePetProgressStore.ShardsBaChu += 60; PokePetProgressStore.Berries += 15; break;
                    case 2: PokePetProgressStore.ShardsCongHuong += 60; PokePetProgressStore.SkillBooks += 12; break;
                    case 3: PokePetProgressStore.ShardsBaChu += 80; PokePetProgressStore.GearStones += 15; break;
                    case 4: PokePetProgressStore.ShardsCongHuong += 80; PokePetProgressStore.TrainPills += 20; break;
                    case 5: PokePetProgressStore.ShardsDynamax += 150; PokePetProgressStore.GeneDna += 12; break;
                    default:
                        PokePetProgressStore.ShardsBaChu += 200; PokePetProgressStore.ShardsCongHuong += 150; PokePetProgressStore.ShardsDynamax += 300;
                        break;
                }
                PokePetProgressStore.CheckinDaysClaimed = (day + 1) % 7;
                PokePetProgressStore.LastCheckinDate = DateTime.Now.ToString("yyyyMMdd");
                MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                SetFeedback($"NHẬN THÀNH CÔNG QUÀ NGÀY {day + 1}! Đã cộng vào kho nâng cấp Pet 7-Tab!");
                SelectTab(0);
            }));
        }

        // ==================== TAB 2: QUÀ ONLINE 6 MỐC (HOẠT ĐỘNG THẬT) ====================
        private void BuildOnlineGiftsTab()
        {
            float minsOnline = Mathf.Max(1f, (Time.unscaledTime - _sessionStartTime) / 60f);
            _headerTitle.text = $"QUÀ ONLINE TÍCH LŨY (ĐÃ ONLINE: {minsOnline:0.#} PHÚT)";
            GridLayoutGroup grid = CreateGrid(_contentHost, 3, new Vector2(246f, 148f), new Vector2(12f, 12f), 70f);

            int[] reqMins = { 1, 3, 5, 10, 20, 30 };
            string[] names = {
                "MỐC 1 PHÚT\n+30 Mảnh Bá Chủ + 10 EXP",
                "MỐC 3 PHÚT\n+40 Mảnh Bá Chủ + 10 Berry",
                "MỐC 5 PHÚT\n+50 Mảnh CH + 10 Sách KN",
                "MỐC 10 PHÚT\n+70 Mảnh CH + 15 Đá C.Hoá",
                "MỐC 20 PHÚT\n+120 Mảnh Dynamax + 15 HL",
                "MỐC 30 PHÚT (VIP)\n+200 Dynamax + 15 Gen DNA"
            };

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                bool claimed = PokePetProgressStore.IsOnlineMilestoneClaimed(i);
                bool ready = !claimed && minsOnline >= reqMins[i];
                Color bg = claimed ? new Color(0.06f, 0.22f, 0.16f, 0.96f) : (ready ? new Color(0.14f, 0.34f, 0.18f, 0.98f) : MubiTheme.CardBg);
                Image card = MubiTheme.CreateBox(grid.transform, "OL_" + i, bg);
                string tag = claimed ? "\n<color=#66FF88>✓ ĐÃ NHẬN</color>" : (ready ? "\n<color=#FFD700>[BẤM ĐỂ NHẬN NGAY!]</color>" : $"\n<color=#99BBDD>(Cần {reqMins[i]} phút)</color>");
                Text lbl = MubiTheme.CreateLabel(card.transform, "Lbl", names[i] + tag, 13, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
                Stretch(lbl.rectTransform, 6f);

                card.gameObject.AddComponent<Button>().onClick.AddListener(() =>
                {
                    if (PokePetProgressStore.IsOnlineMilestoneClaimed(idx)) { SetFeedback("Mốc quà này đã nhận rồi!"); return; }
                    if (minsOnline < reqMins[idx]) { SetFeedback($"Chưa đủ thời gian online ({minsOnline:0.#}/{reqMins[idx]} phút)!"); return; }
                    switch (idx)
                    {
                        case 0: PokePetProgressStore.ShardsBaChu += 30; PokePetProgressStore.ExpStones += 10; break;
                        case 1: PokePetProgressStore.ShardsBaChu += 40; PokePetProgressStore.Berries += 10; break;
                        case 2: PokePetProgressStore.ShardsCongHuong += 50; PokePetProgressStore.SkillBooks += 10; break;
                        case 3: PokePetProgressStore.ShardsCongHuong += 70; PokePetProgressStore.GearStones += 15; break;
                        case 4: PokePetProgressStore.ShardsDynamax += 120; PokePetProgressStore.TrainPills += 15; break;
                        default: PokePetProgressStore.ShardsDynamax += 200; PokePetProgressStore.GeneDna += 15; break;
                    }
                    PokePetProgressStore.MarkOnlineMilestoneClaimed(idx);
                    MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                    SetFeedback($"Đã nhận Quà Online Mốc {reqMins[idx]} phút vào kho Pet 7-Tab!");
                    SelectTab(1);
                });
            }

            AddFooterButtons(("LÀM MỚI ĐỒNG HỒ ONLINE", MubiTheme.Cyan, new Color(0.05f, 0.08f, 0.14f), () => SelectTab(1)));
        }

        // ==================== TAB 3: NHIỆM VỤ NGÀY (HOẠT ĐỘNG THẬT) ====================
        private void BuildDailyQuestTab()
        {
            _headerTitle.text = "NHIỆM VỤ HẰNG NGÀY (NHẬN MẢNH TIẾN HOÁ)";
            VerticalLayoutGroup v = CreateStack(_contentHost, 12f, 70f);

            bool q0 = PokePetProgressStore.IsDailyQuestClaimed(0);
            bool q1 = PokePetProgressStore.IsDailyQuestClaimed(1);
            bool q2 = PokePetProgressStore.IsDailyQuestClaimed(2);

            AddInfoCard(v.transform, "NHIỆM VỤ 1: HUẤN LUYỆN & DẮT PET RA TRẬN " + (q0 ? "✓ ĐÃ NHẬN" : ""),
                "Thưởng: +60 Mảnh Bá Chủ + 20 Đá EXP + 10 Quả Berry", q0 ? MubiTheme.Emerald : MubiTheme.Cyan, 88f);
            AddInfoCard(v.transform, "NHIỆM VỤ 2: THAM GIA CHIẾN TRƯỜNG 3v3 3D " + (q1 ? "✓ ĐÃ NHẬN" : ""),
                "Thưởng: +60 Mảnh Cộng Hưởng + 15 Sách Kỹ Năng + 15 Đá Cường Hoá", q1 ? MubiTheme.Emerald : MubiTheme.Crimson, 88f);
            AddInfoCard(v.transform, "NHIỆM VỤ 3: SĂN BOSS CỘNG HƯỞNG & NÂNG GEN " + (q2 ? "✓ ĐÃ NHẬN" : ""),
                "Thưởng: +180 Mảnh Dynamax + 15 Viên Huấn Luyện + 12 Gen DNA", q2 ? MubiTheme.Emerald : MubiTheme.Gold, 88f);

            AddFooterButtons(
                ("NHẬN TẤT CẢ THƯỞNG NV NGÀY", MubiTheme.Gold, new Color(0.06f, 0.06f, 0.10f), () =>
                {
                    int claimed = 0;
                    if (!PokePetProgressStore.IsDailyQuestClaimed(0)) { PokePetProgressStore.ShardsBaChu += 60; PokePetProgressStore.ExpStones += 20; PokePetProgressStore.Berries += 10; PokePetProgressStore.MarkDailyQuestClaimed(0); claimed++; }
                    if (!PokePetProgressStore.IsDailyQuestClaimed(1)) { PokePetProgressStore.ShardsCongHuong += 60; PokePetProgressStore.SkillBooks += 15; PokePetProgressStore.GearStones += 15; PokePetProgressStore.MarkDailyQuestClaimed(1); claimed++; }
                    if (!PokePetProgressStore.IsDailyQuestClaimed(2)) { PokePetProgressStore.ShardsDynamax += 180; PokePetProgressStore.TrainPills += 15; PokePetProgressStore.GeneDna += 12; PokePetProgressStore.MarkDailyQuestClaimed(2); claimed++; }
                    if (claimed > 0)
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                        SetFeedback($"Đã nhận thưởng {claimed} Nhiệm vụ ngày! Kiểm tra kho mảnh trong Pet 7-Tab!");
                        SelectTab(2);
                    }
                    else SetFeedback("Bạn đã hoàn thành và nhận toàn bộ Nhiệm vụ ngày hôm nay rồi!");
                })
            );
        }

        // ==================== TAB 4: TIẾN HOÁ PET (CHUẨN 300 / 300 / 1000) ====================
        private void BuildPetEvoTab()
        {
            _headerTitle.text = "LỘ TRÌNH TIẾN HOÁ POKÉMON 3D (TRONG PET 7-TAB)";
            VerticalLayoutGroup v = CreateStack(_contentHost, 10f, 70f);

            AddInfoCard(v.transform, $"BẬC 1 — TIẾN HOÁ BÁ CHỦ  (Kho: {PokePetProgressStore.ShardsBaChu} / 300 Mảnh)",
                "Điều kiện: Cần đủ 300 Mảnh Bá Chủ • Mở khoá model 3D Bá Chủ & tăng mạnh 45% chỉ số!", MubiTheme.Gold, 86f);
            AddInfoCard(v.transform, $"BẬC 2 — TIẾN HOÁ CỘNG HƯỞNG  (Kho: {PokePetProgressStore.ShardsCongHuong} / 300 Mảnh)",
                "Điều kiện: BẮT BUỘC đã lên Bá Chủ + 300 Mảnh Cộng Hưởng • Mở hào quang đỏ & x2.0 chỉ số!", MubiTheme.Purple, 86f);
            AddInfoCard(v.transform, $"BẬC 3 — TIẾN HOÁ CỰC ĐẠI DYNAMAX  (Kho: {PokePetProgressStore.ShardsDynamax} / 1000 Mảnh)",
                "Điều kiện: BẮT BUỘC đã lên Cộng Hưởng + 1000 Mảnh Dynamax • Mở hình thái Cực Đại x2.8 chỉ số!", MubiTheme.Crimson, 86f);

            AddFooterButtons(
                ("MỞ PET 7-TAB → TAB TIẾN HOÁ NGAY", MubiTheme.Purple, Color.white, () => OpenPet7TabAt(5))
            );
        }

        // ==================== TAB 5: HỆ POKÉMON 48 LOÀI 3D ====================
        private void BuildPokemonTab()
        {
            _headerTitle.text = $"THẾ GIỚI POKÉMON 3D ({DragonHeraPetUI.Roster.Length} LOÀI FULL 3D + 4 KỸ NĂNG)";
            GridLayoutGroup grid = CreateGrid(_contentHost, 2, new Vector2(380f, 152f), new Vector2(14f, 14f), 70f);

            AddStatTile(grid.transform, "48 LOÀI POKÉMON 3D ĐẦY ĐỦ", "Arceus, Mega Rayquaza, Mega Mewtwo X, Pikachu Ash, Mega Charizard X, Primal Groudon/Kyogre, Eternatus, Zygarde 100%, Ash-Greninja...", MubiTheme.Emerald);
            AddStatTile(grid.transform, "HIỆU ỨNG KỸ NĂNG 3D RIÊNG BIỆT", "Mỗi Pokémon có bộ 4 chiêu riêng + hiệu ứng 3D theo hệ (Sấm sét, Cột lửa, Băng tinh, Hố đen, Mưa kiếm, Chùm tia năng lượng)!", MubiTheme.Cyan);
            AddStatTile(grid.transform, "NÂNG CẤP CHUẨN POKE ĐẠI CHIẾN", "Toàn bộ nâng cấp tập trung trong Pet 7-Tab: Thuộc Tính, Thân Mật, Kỹ Năng, Trang Bị, Huấn Luyện, Tiến Hoá (300/300/1000), Gen!", MubiTheme.Gold);
            AddStatTile(grid.transform, "CHIẾN TRƯỜNG 3v3 TÌM ĐỐI THỦ", "Tìm kiếm đối thủ theo tên/hạng hoặc ghép trận tự động, khiêu chiến người chơi cùng khu & nhận mảnh tiến hoá!", MubiTheme.Crimson);

            AddFooterButtons(
                ("MỞ PET 7-TAB 3D", MubiTheme.Emerald, Color.white, () => OpenPet7TabAt(0)),
                ("VÀO SẢNH ĐẤU 3v3", MubiTheme.Crimson, Color.white, () =>
                {
                    Hide();
                    var arena = PokeArena25DController.Instance ?? FindObjectOfType<PokeArena25DController>();
                    if (arena == null) { var g = new GameObject("PokeArena25D_Controller"); DontDestroyOnLoad(g); arena = g.AddComponent<PokeArena25DController>(); }
                    arena.OpenArena();
                })
            );
        }

        // ==================== TAB 6: ĐỆ TỬ POKÉMON ĐI THEO PHỤ ====================
        private void BuildDisciplePokemonTab()
        {
            int cIdx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
            var comp = DragonHeraPetUI.Roster[cIdx];
            bool on = PokePetProgressStore.IsCompanionFollowing;
            _headerTitle.text = "ĐỆ TỬ POKÉMON & DẮT PET ĐI THEO PHỤ";

            VerticalLayoutGroup v = CreateStack(_contentHost, 12f, 70f);
            AddInfoCard(v.transform, $"PET ĐANG CHỌN: {comp.name} ({PokePetProgressStore.GetFormLabel(PokePetProgressStore.GetForm(comp.slug))})",
                $"Trạng thái đi theo phụ trên bản đồ: {(on ? "<color=#66FF88>ĐANG BẬT ✓</color>" : "<color=#FF6666>ĐANG TẮT</color>")}  •  Tự động hỗ trợ tấn công quái mục tiêu!", MubiTheme.Gold, 92f);
            AddInfoCard(v.transform, "THAY THẾ MODEL ĐỆ TỬ SERVER THÀNH POKÉMON",
                "Khi nhận Đệ Tử ngẫu nhiên từ Boss Ngọc Rồng, ngoại hình Đệ Tử trên map tự động hiển thị thành Pokémon bạn chọn!", MubiTheme.Cyan, 92f);

            AddFooterButtons(
                (on ? "TẮT PET THEO PHỤ" : "BẬT PET THEO PHỤ NGAY", on ? MubiTheme.Crimson : MubiTheme.Emerald, Color.white, () =>
                {
                    PokePetProgressStore.IsCompanionFollowing = !PokePetProgressStore.IsCompanionFollowing;
                    MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                    SetFeedback(PokePetProgressStore.IsCompanionFollowing ? $"Đã bật {comp.name} đi theo phụ trên bản đồ!" : "Đã thu hồi Pet theo phụ.");
                    SelectTab(5);
                }),
                ("ĐỔI PET ĐI THEO (PET 7-TAB)", MubiTheme.Gold, new Color(0.06f, 0.06f, 0.10f), () => OpenPet7TabAt(0))
            );
        }

        private void OpenPet7TabAt(int tabIdx)
        {
            Hide();
            var petUi = DragonHeraPetUI.Instance ?? FindObjectOfType<DragonHeraPetUI>();
            if (petUi == null)
            {
                var g = new GameObject("DragonHeraPetUI_Host");
                DontDestroyOnLoad(g);
                petUi = g.AddComponent<DragonHeraPetUI>();
            }
            petUi.Open(null, tabIdx);
        }

        // ==================== LAYOUT HELPERS ====================
        private GridLayoutGroup CreateGrid(Transform parent, int cols, Vector2 cellSize, Vector2 spacing, float bottomReserve)
        {
            GameObject go = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(0f, bottomReserve); rt.offsetMax = Vector2.zero;
            GridLayoutGroup glg = go.GetComponent<GridLayoutGroup>();
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = cols; glg.cellSize = cellSize; glg.spacing = spacing;
            glg.childAlignment = TextAnchor.UpperCenter;
            return glg;
        }

        private VerticalLayoutGroup CreateStack(Transform parent, float spacing, float bottomReserve)
        {
            GameObject go = new GameObject("Stack", typeof(RectTransform), typeof(VerticalLayoutGroup));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(0f, bottomReserve); rt.offsetMax = Vector2.zero;
            VerticalLayoutGroup vlg = go.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing; vlg.childControlWidth = true; vlg.childControlHeight = false; vlg.childForceExpandWidth = true;
            return vlg;
        }

        private void AddInfoCard(Transform parent, string title, string desc, Color accent, float height = 88f)
        {
            Image card = MubiTheme.CreateBox(parent, "InfoCard", MubiTheme.CardBg);
            card.gameObject.AddComponent<LayoutElement>().preferredHeight = height;

            Image bar = MubiTheme.CreateBox(card.transform, "Accent", accent);
            bar.rectTransform.anchorMin = Vector2.zero; bar.rectTransform.anchorMax = new Vector2(0.014f, 1f);
            bar.rectTransform.offsetMin = Vector2.zero; bar.rectTransform.offsetMax = Vector2.zero;

            Text t1 = MubiTheme.CreateLabel(card.transform, "Title", title, 15, accent, TextAnchor.UpperLeft, FontStyle.Bold);
            t1.rectTransform.anchorMin = new Vector2(0f, 0.50f); t1.rectTransform.anchorMax = Vector2.one;
            t1.rectTransform.offsetMin = new Vector2(18f, 0f); t1.rectTransform.offsetMax = new Vector2(-12f, -8f);

            Text t2 = MubiTheme.CreateLabel(card.transform, "Desc", desc, 13, MubiTheme.TextMain, TextAnchor.LowerLeft, FontStyle.Normal);
            t2.rectTransform.anchorMin = Vector2.zero; t2.rectTransform.anchorMax = new Vector2(1f, 0.54f);
            t2.rectTransform.offsetMin = new Vector2(18f, 8f); t2.rectTransform.offsetMax = new Vector2(-12f, 0f);
        }

        private void AddStatTile(Transform parent, string title, string desc, Color accent)
        {
            Image card = MubiTheme.CreateBox(parent, "Tile", MubiTheme.CardBg);
            Text t1 = MubiTheme.CreateLabel(card.transform, "Title", title, 15, accent, TextAnchor.UpperLeft, FontStyle.Bold);
            t1.rectTransform.anchorMin = new Vector2(0f, 0.64f); t1.rectTransform.anchorMax = Vector2.one;
            t1.rectTransform.offsetMin = new Vector2(14f, 0f); t1.rectTransform.offsetMax = new Vector2(-12f, -10f);

            Text t2 = MubiTheme.CreateLabel(card.transform, "Desc", desc, 13, MubiTheme.TextSub, TextAnchor.UpperLeft, FontStyle.Normal);
            t2.rectTransform.anchorMin = Vector2.zero; t2.rectTransform.anchorMax = new Vector2(1f, 0.64f);
            t2.rectTransform.offsetMin = new Vector2(14f, 8f); t2.rectTransform.offsetMax = new Vector2(-12f, -4f);
        }

        private void AddFooterButtons(params (string label, Color bg, Color fg, UnityEngine.Events.UnityAction act)[] buttons)
        {
            GameObject bar = new GameObject("FooterBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bar.transform.SetParent(_contentHost, false);
            RectTransform rt = bar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f); rt.sizeDelta = new Vector2(0f, 54f); rt.anchoredPosition = Vector2.zero;
            HorizontalLayoutGroup hlg = bar.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f; hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

            foreach (var b in buttons)
                MubiTheme.CreateButton(bar.transform, "Btn_" + b.label, b.label, b.bg, b.fg, 15, b.act);
        }

        private static void Stretch(RectTransform rt, float pad)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
        }
    }
}
