using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Dragon Hera-style 6-Tab Live-Ops Event & Recharge Modal.
    /// Powered 100% by PokeLiveConfigManager (VPS Web Admin Panel :8088) — zero APK update needed!
    ///   0: Nạp / Tích Nạp (First Recharge + Cumulative Top-Up + Daily Top-Up synced with MySQL tongnap!)
    ///   1: SK Hot / Code  (Dynamic Custom Events + Event Items + Live Giftcode redemption!)
    ///   2: Điểm danh      (Live 7-Day Check-In rewards)
    ///   3: Quà online     (Live 6 Online Time milestones)
    ///   4: Nhiệm vụ ngày  (Live Daily Quests)
    ///   5: Tiến hoá & Đệ  (Live Evolution Costs + Companion Pet toggle + Pet 7-Tab shortcut)
    /// </summary>
    public class EventModalUI : MonoBehaviour
    {
        private GameObject _overlayRoot;
        private Transform _contentHost;
        private Text _headerTitle;
        private Text _feedbackBanner;
        private readonly List<Image> _tabBgs = new List<Image>();
        private readonly List<Text> _tabLabels = new List<Text>();
        private Sprite _actTabSel;
        private Sprite _actTabNorm;
        private Sprite _actRowBg;
        private int _currentTab = 0;
        private static float _sessionStartTime = -1f;

        private static Sprite LoadUiSprite(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var sp = Resources.Load<Sprite>(path);
            if (sp != null) return sp;
            var tex = Resources.Load<Texture2D>(path);
            if (tex == null) return null;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static readonly string[] TabNames =
        {
            "Nạp / Tích Nạp",
            "SK Hot / Code",
            "Điểm danh",
            "Quà online",
            "Nhiệm vụ ngày",
            "Tiến hoá & Đệ"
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

            _actTabSel = LoadUiSprite("GameData/Activities/UI/act_tab_selected");
            _actTabNorm = LoadUiSprite("GameData/Activities/UI/act_tab_normal");
            _actRowBg = LoadUiSprite("GameData/Activities/UI/act_row_bg");
            var actWinTex = Resources.Load<Texture2D>("GameData/Activities/UI/act_window_bg");
            var actCloseSp = LoadUiSprite("GameData/Activities/UI/act_btn_close");

            Image bg = MubiTheme.CreateBox(canvasRoot, "MubiEventModalOverlay", MubiTheme.BgOverlay);
            bg.sprite = null;
            _overlayRoot = bg.gameObject;
            Stretch(bg.rectTransform, 0f);

            GameObject shell = new GameObject("ModalShell", typeof(RectTransform));
            shell.transform.SetParent(_overlayRoot.transform, false);
            RectTransform shellRt = shell.GetComponent<RectTransform>();
            shellRt.anchorMin = new Vector2(0.5f, 0.5f);
            shellRt.anchorMax = new Vector2(0.5f, 0.5f);
            shellRt.sizeDelta = new Vector2(1090f, 616f);

            Image mainFrame = MubiTheme.CreateBox(shell.transform, "MainFrame", MubiTheme.ShellBg, MubiTheme.GoldBorder, 2f);
            RectTransform mainRt = mainFrame.rectTransform;
            mainRt.anchorMin = new Vector2(0f, 0f);
            mainRt.anchorMax = new Vector2(0f, 1f);
            mainRt.pivot = new Vector2(0f, 0.5f);
            mainRt.sizeDelta = new Vector2(874f, 0f);
            mainRt.anchoredPosition = Vector2.zero;

            if (actWinTex != null)
            {
                var bgArt = new GameObject("WinArtBG", typeof(RectTransform), typeof(RawImage));
                bgArt.transform.SetParent(mainFrame.transform, false);
                var rArt = bgArt.GetComponent<RawImage>();
                rArt.texture = actWinTex;
                rArt.color = new Color(0.28f, 0.42f, 0.65f, 0.16f);
                rArt.raycastTarget = false;
                Stretch(rArt.rectTransform, 4f);
            }

            Image headerBar = MubiTheme.CreateBox(mainFrame.transform, "HeaderBar", MubiTheme.HeaderBg, MubiTheme.SapphireBorder, 1f);
            RectTransform hdrRt = headerBar.rectTransform;
            hdrRt.anchorMin = new Vector2(0f, 1f);
            hdrRt.anchorMax = new Vector2(1f, 1f);
            hdrRt.pivot = new Vector2(0.5f, 1f);
            hdrRt.sizeDelta = new Vector2(-16f, 52f);
            hdrRt.anchoredPosition = new Vector2(0f, -8f);

            _headerTitle = MubiTheme.CreateLabel(headerBar.transform, "HeaderTitle", "SỰ KIỆN & NẠP MUBI POKÉMON", 18, MubiTheme.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            _headerTitle.rectTransform.anchorMin = Vector2.zero;
            _headerTitle.rectTransform.anchorMax = Vector2.one;
            _headerTitle.rectTransform.offsetMin = new Vector2(16f, 0f);
            _headerTitle.rectTransform.offsetMax = new Vector2(-166f, 0f);

            Button syncBtn = MubiTheme.CreateButton(headerBar.transform, "SyncBtn", "ĐỒNG BỘ", new Color(0.14f, 0.52f, 0.88f), Color.white, 13, () =>
            {
                SetFeedback("Đang đồng bộ Live Config & Tích Nạp từ Server...");
                PokeLiveConfigManager.Ensure().RefreshNow(() =>
                {
                    PokeLiveConfigManager.Ensure().FetchPlayerTopup(_ =>
                    {
                        SetFeedback($"Đã đồng bộ Live Config v{PokeLiveConfigManager.Current.configVersion} thành công!");
                        if (IsOpen) SelectTab(_currentTab);
                    });
                });
            });
            RectTransform syncRt = syncBtn.GetComponent<RectTransform>();
            syncRt.anchorMin = new Vector2(1f, 0.5f); syncRt.anchorMax = new Vector2(1f, 0.5f); syncRt.pivot = new Vector2(1f, 0.5f);
            syncRt.sizeDelta = new Vector2(96f, 38f); syncRt.anchoredPosition = new Vector2(-58f, 0f);

            Button closeBtn = MubiTheme.CreateButton(headerBar.transform, "CloseBtn", actCloseSp != null ? "" : "✕", MubiTheme.Crimson, Color.white, 20, Hide);
            RectTransform closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 0.5f); closeRt.anchorMax = new Vector2(1f, 0.5f); closeRt.pivot = new Vector2(1f, 0.5f);
            closeRt.sizeDelta = new Vector2(44f, 38f); closeRt.anchoredPosition = new Vector2(-8f, 0f);
            if (actCloseSp != null)
            {
                var ci = closeBtn.GetComponent<Image>();
                ci.sprite = actCloseSp; ci.type = Image.Type.Simple; ci.preserveAspect = true; ci.color = Color.white;
            }

            Image fbBar = MubiTheme.CreateBox(mainFrame.transform, "FeedbackBar", new Color(0.05f, 0.16f, 0.30f, 0.96f));
            RectTransform fbRt = fbBar.rectTransform;
            fbRt.anchorMin = new Vector2(0f, 1f); fbRt.anchorMax = new Vector2(1f, 1f); fbRt.pivot = new Vector2(0.5f, 1f);
            fbRt.sizeDelta = new Vector2(-24f, 30f); fbRt.anchoredPosition = new Vector2(0f, -66f);
            _feedbackBanner = MubiTheme.CreateLabel(fbBar.transform, "FeedbackTxt", "Hệ thống Live-Ops: tự cập nhật Sự Kiện, Nạp & Quà trực tiếp từ Admin Panel!", 12, new Color(0.55f, 0.96f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(_feedbackBanner.rectTransform, 0f);

            GameObject body = new GameObject("BodyHost", typeof(RectTransform));
            body.transform.SetParent(mainFrame.transform, false);
            RectTransform bodyRt = body.GetComponent<RectTransform>();
            bodyRt.anchorMin = Vector2.zero; bodyRt.anchorMax = Vector2.one;
            bodyRt.offsetMin = new Vector2(14f, 12f); bodyRt.offsetMax = new Vector2(-14f, -102f);
            _contentHost = body.transform;

            // Right-side vertical Dragon Hera tab rail
            GameObject tabRail = new GameObject("RightTabRail", typeof(RectTransform), typeof(VerticalLayoutGroup));
            tabRail.transform.SetParent(shell.transform, false);
            RectTransform railRt = tabRail.GetComponent<RectTransform>();
            railRt.anchorMin = new Vector2(1f, 0f); railRt.anchorMax = new Vector2(1f, 1f); railRt.pivot = new Vector2(1f, 0.5f);
            railRt.sizeDelta = new Vector2(208f, 0f); railRt.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup vlg = tabRail.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f; vlg.padding = new RectOffset(6, 0, 10, 10);
            vlg.childControlWidth = true; vlg.childControlHeight = true; vlg.childForceExpandHeight = true;

            _tabBgs.Clear();
            _tabLabels.Clear();
            string[] tabResIcons = {
                "UI/Icons/ico_recharge_coins",
                "UI/Icons/ico_event_gift",
                "UI/Icons/ico_checkin_cal",
                "UI/Icons/ico_online_chest",
                "UI/Icons/ico_daily_quest",
                "UI/Icons/ico_evo_stone"
            };
            string[] tabFallbackKinds = { "star", "gift", "calendar", "gift", "quest", "evolve" };
            Color[] tabAccentCols = { MubiTheme.Gold, MubiTheme.Crimson, MubiTheme.Cyan, MubiTheme.Emerald, MubiTheme.Purple, MubiTheme.Gold };

            for (int i = 0; i < TabNames.Length; i++)
            {
                int idx = i;
                Button tb = MubiTheme.CreateButton(tabRail.transform, "Tab_" + idx, TabNames[idx], MubiTheme.CardBg, MubiTheme.TextSub, 13, () => SelectTab(idx));
                _tabBgs.Add(tb.GetComponent<Image>());
                Text lbl = tb.GetComponentInChildren<Text>();
                _tabLabels.Add(lbl);

                GameObject icoGo = new GameObject("TabIcon", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(tb.transform, false);
                RectTransform irt = icoGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.04f, 0.10f); irt.anchorMax = new Vector2(0.27f, 0.90f);
                irt.offsetMin = Vector2.zero; irt.offsetMax = Vector2.zero;
                RawImage ri = icoGo.GetComponent<RawImage>();
                ri.texture = PokeUiIconHelper.GetIconTexture(tabResIcons[i], tabFallbackKinds[i], tabAccentCols[i]);
                ri.raycastTarget = false;

                if (lbl != null)
                {
                    lbl.alignment = TextAnchor.MiddleLeft;
                    lbl.rectTransform.anchorMin = new Vector2(0.29f, 0f);
                    lbl.rectTransform.anchorMax = new Vector2(0.96f, 1f);
                    lbl.rectTransform.offsetMin = Vector2.zero; lbl.rectTransform.offsetMax = Vector2.zero;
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

            // Show live currency bar right away
            var top = PokeLiveConfigManager.CachedTopup;
            var me = Char.myCharz();
            long gold = me != null ? me.xu : (top != null ? top.goldBalance : 0);
            int gem = me != null ? me.luong : (top != null ? top.diamondBalance : 0);
            int tv = top != null ? top.thoiVang : 0;
            int coin = top != null ? top.coinBalance : 0;
            SetFeedback($"<color=#FFD700>Thỏi Vàng: {tv:N0}</color>  •  <color=#FFE066>Vàng: {gold:N0}</color>  •  <color=#66EEFF>Ngọc: {gem:N0}</color>  •  <color=#88FF88>Coin: {coin:N0}</color>");

            // Auto refresh latest Live Config & Player Topup whenever Event window opens!
            PokeLiveConfigManager.Ensure().RefreshNow(() =>
            {
                PokeLiveConfigManager.Ensure().FetchPlayerTopup(st =>
                {
                    if (st != null && IsOpen)
                    {
                        var curMe = Char.myCharz();
                        long g2 = curMe != null ? curMe.xu : st.goldBalance;
                        int gm2 = curMe != null ? curMe.luong : st.diamondBalance;
                        SetFeedback($"<color=#FFD700>Thỏi Vàng: {st.thoiVang:N0}</color>  •  <color=#FFE066>Vàng: {g2:N0}</color>  •  <color=#66EEFF>Ngọc: {gm2:N0}</color>  •  <color=#88FF88>Coin: {st.coinBalance:N0}</color>");
                    }
                    if (IsOpen && (_currentTab == 0 || _currentTab == 1))
                        SelectTab(_currentTab);
                });
            });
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
                if (_actTabSel != null && _actTabNorm != null)
                {
                    _tabBgs[i].sprite = active ? _actTabSel : _actTabNorm;
                    _tabBgs[i].type = Image.Type.Simple;
                    _tabBgs[i].color = active ? new Color(1f, 0.94f, 0.72f, 1f) : new Color(0.82f, 0.90f, 1f, 0.94f);
                    _tabLabels[i].color = active ? new Color(0.10f, 0.06f, 0.02f, 1f) : Color.white;
                }
                else
                {
                    _tabBgs[i].color = active ? MubiTheme.Gold : MubiTheme.CardBg;
                    _tabLabels[i].color = active ? new Color(0.08f, 0.08f, 0.12f, 1f) : MubiTheme.TextMain;
                }
            }

            for (int c = _contentHost.childCount - 1; c >= 0; c--)
                Destroy(_contentHost.GetChild(c).gameObject);

            switch (_currentTab)
            {
                case 0: BuildRechargeTopupTab(); break;
                case 1: BuildCustomEventsAndGiftcodeTab(); break;
                case 2: BuildCheckinTab(); break;
                case 3: BuildOnlineGiftsTab(); break;
                case 4: BuildDailyQuestTab(); break;
                case 5: BuildEvoAndDiscipleTab(); break;
            }
        }

        private void SetFeedback(string msg)
        {
            if (_feedbackBanner != null) _feedbackBanner.text = msg;
        }

        // ==================== TAB 0: SỰ KIỆN NẠP ĐẦU, TÍCH NẠP & NẠP NGÀY (VISUAL BANNER + FRAMED REWARD ICONS) ====================
        private void BuildRechargeTopupTab()
        {
            var rec = PokeLiveConfigManager.Current?.recharge ?? new LiveRechargeCfg();
            var top = PokeLiveConfigManager.CachedTopup ?? new PlayerTopupStatus();
            string userDisplay = string.IsNullOrEmpty(top.username) ? PokeLiveConfigManager.GetCurrentPlayerKey() : top.username;
            _headerTitle.text = $"SỰ KIỆN NẠP & TÍCH NẠP (KM x{Mathf.Max(1, rec.promoMultiplier)})";

            Transform list = CreateScrollStack(_contentHost, 10f);

            // Illustrated Gold-Framed Recharge Hero Banner with Rayquaza / Arceus visual showcase!
            string heroSlug = (rec.firstRecharge != null && !string.IsNullOrEmpty(rec.firstRecharge.grantPetSlug)) ? rec.firstRecharge.grantPetSlug : "rayquaza_mega";
            AddHeroBanner(list, "UI/mubi_banner_recharge", heroSlug,
                $"KHUYẾN MÃI NẠP x{Mathf.Max(1, rec.promoMultiplier)}  •  {userDisplay.ToUpper()}",
                $"{rec.promoBanner}\n<color=#FFE680>Tổng Tích Nạp: {top.totalVnd:N0}đ  •  Nạp Hôm Nay: {top.dailyVnd:N0}đ  •  Thỏi Vàng: {top.thoiVang:N0}</color>");

            // 1. First Recharge VIP Card (with Visual Reward Icons!)
            if (rec.firstRecharge != null && rec.firstRecharge.enabled)
            {
                var fr = rec.firstRecharge;
                string frKey = "FIRST_RECHARGE_" + userDisplay.ToLowerInvariant();
                bool claimed = PokePetProgressStore.IsLiveRewardClaimed(frKey);
                bool eligible = !claimed && top.totalVnd >= Mathf.Max(1, fr.minVnd);
                AddVisualRewardRow(list, fr.title, fr,
                    claimed ? "ĐÃ NHẬN ✓" : (eligible ? "NHẬN NẠP ĐẦU!" : $"Nạp {fr.minVnd:N0}đ"),
                    claimed ? MubiTheme.BtnSlate : (eligible ? MubiTheme.BtnGold : MubiTheme.BtnSlate),
                    MubiTheme.Gold, () =>
                    {
                        if (claimed) { SetFeedback("Bạn đã nhận Quà Nạp Đầu rồi!"); return; }
                        if (top.totalVnd < fr.minVnd) { SetFeedback($"Chưa đủ điều kiện Nạp Đầu ({top.totalVnd:N0}/{fr.minVnd:N0}đ). Hãy liên hệ Admin cộng nạp!"); return; }
                        string got = PokeLiveConfigManager.GrantRewardBundle(fr);
                        PokePetProgressStore.MarkLiveRewardClaimed(frKey);
                        MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                        SetFeedback("NHẬN QUÀ NẠP ĐẦU THÀNH CÔNG! " + got);
                        SelectTab(0);
                    });
            }

            // 2. Cumulative Top-Up Milestones
            if (rec.cumulativeMilestones != null)
            {
                foreach (var m in rec.cumulativeMilestones)
                {
                    if (m == null) continue;
                    var captured = m;
                    string key = "CUM_" + (m.id ?? m.reqVnd.ToString()) + "_" + userDisplay.ToLowerInvariant();
                    bool claimed = PokePetProgressStore.IsLiveRewardClaimed(key);
                    bool eligible = !claimed && top.totalVnd >= m.reqVnd;
                    AddVisualRewardRow(list,
                        $"[TÍCH NẠP] {m.title} ({top.totalVnd:N0} / {m.reqVnd:N0}đ)", m,
                        claimed ? "ĐÃ NHẬN ✓" : (eligible ? "NHẬN QUÀ!" : "CHƯA ĐẠT"),
                        claimed ? MubiTheme.BtnSlate : (eligible ? MubiTheme.BtnEmerald : MubiTheme.BtnSlate),
                        MubiTheme.Gold, () =>
                        {
                            if (claimed) { SetFeedback("Bạn đã nhận mốc tích nạp này rồi!"); return; }
                            if (top.totalVnd < captured.reqVnd) { SetFeedback($"Cần tổng tích nạp {captured.reqVnd:N0}đ (hiện {top.totalVnd:N0}đ)!"); return; }
                            string got = PokeLiveConfigManager.GrantRewardBundle(captured);
                            PokePetProgressStore.MarkLiveRewardClaimed(key);
                            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                            SetFeedback($"Nhận mốc {captured.title} thành công! {got}");
                            SelectTab(0);
                        });
                }
            }

            // 3. Daily Top-Up Milestones
            if (rec.dailyMilestones != null)
            {
                string dayTag = DateTime.UtcNow.ToString("yyyyMMdd");
                foreach (var m in rec.dailyMilestones)
                {
                    if (m == null) continue;
                    var captured = m;
                    string key = "DAY_" + dayTag + "_" + (m.id ?? m.reqVnd.ToString()) + "_" + userDisplay.ToLowerInvariant();
                    bool claimed = PokePetProgressStore.IsLiveRewardClaimed(key);
                    bool eligible = !claimed && top.dailyVnd >= m.reqVnd;
                    AddVisualRewardRow(list,
                        $"[NẠP NGÀY] {m.title} ({top.dailyVnd:N0} / {m.reqVnd:N0}đ)", m,
                        claimed ? "ĐÃ NHẬN ✓" : (eligible ? "NHẬN NGAY!" : "CHƯA ĐẠT"),
                        claimed ? MubiTheme.BtnSlate : (eligible ? MubiTheme.BtnSapphire : MubiTheme.BtnSlate),
                        MubiTheme.Cyan, () =>
                        {
                            if (claimed) { SetFeedback("Bạn đã nhận mốc nạp ngày này hôm nay rồi!"); return; }
                            if (top.dailyVnd < captured.reqVnd) { SetFeedback($"Cần nạp hôm nay {captured.reqVnd:N0}đ (hiện {top.dailyVnd:N0}đ)!"); return; }
                            string got = PokeLiveConfigManager.GrantRewardBundle(captured);
                            PokePetProgressStore.MarkLiveRewardClaimed(key);
                            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                            SetFeedback($"Nhận mốc {captured.title} thành công! {got}");
                            SelectTab(0);
                        });
                }
            }
        }

        // ==================== TAB 1: SỰ KIỆN HOT TÙY BIẾN & NHẬP GIFTCODE LIVE ====================
        private void BuildCustomEventsAndGiftcodeTab()
        {
            var cfg = PokeLiveConfigManager.Current ?? new LiveGameConfig();
            _headerTitle.text = $"SỰ KIỆN HOT & GIFTCODE LIVE (Config v{cfg.configVersion})";
            Transform list = CreateScrollStack(_contentHost, 10f);

            AddHeroBanner(list, "UI/mubi_banner_event", "arceus_st",
                "SỰ KIỆN ĐẶC BIỆT TOÀN SERVER — MUBI POKÉMON 3D",
                string.IsNullOrEmpty(cfg.serverNotice) ? "Đổi Giftcode & nhận quà sự kiện trực tiếp từ Admin Panel!" : cfg.serverNotice);

            // Live Giftcode Input Bar with Ornate Gold Rim
            Image gcBox = MubiTheme.CreateBox(list, "GiftcodeBox", MubiTheme.CardBg, MubiTheme.GoldBorder, 1.4f);
            var gcLe = gcBox.gameObject.AddComponent<LayoutElement>();
            gcLe.preferredHeight = 76f; gcLe.minHeight = 76f;
            Text gcTitle = MubiTheme.CreateLabel(gcBox.transform, "GCT", "🎁 NHẬP GIFTCODE LIVE (VD: MUBIPOKEMON, DYNAMAX2026):", 12, MubiTheme.Gold, TextAnchor.UpperLeft, FontStyle.Bold);
            gcTitle.rectTransform.anchorMin = new Vector2(0.02f, 0.56f); gcTitle.rectTransform.anchorMax = new Vector2(0.98f, 0.94f);
            gcTitle.rectTransform.offsetMin = Vector2.zero; gcTitle.rectTransform.offsetMax = Vector2.zero;

            Image inpBg = MubiTheme.CreateBox(gcBox.transform, "GCInput", new Color(0.03f, 0.08f, 0.18f, 1f), MubiTheme.SapphireBorder, 1f);
            inpBg.rectTransform.anchorMin = new Vector2(0.02f, 0.10f); inpBg.rectTransform.anchorMax = new Vector2(0.70f, 0.54f);
            inpBg.rectTransform.offsetMin = Vector2.zero; inpBg.rectTransform.offsetMax = Vector2.zero;
            InputField codeInput = inpBg.gameObject.AddComponent<InputField>();
            Text inpTxt = MubiTheme.CreateLabel(inpBg.transform, "InpTxt", "", 14, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
            Stretch(inpTxt.rectTransform, 8f);
            Text phTxt = MubiTheme.CreateLabel(inpBg.transform, "PhTxt", "Nhập mã Giftcode tại đây...", 13, new Color(0.60f, 0.72f, 0.88f), TextAnchor.MiddleLeft, FontStyle.Italic);
            Stretch(phTxt.rectTransform, 8f);
            codeInput.textComponent = inpTxt;
            codeInput.placeholder = phTxt;

            Button redeemBtn = MubiTheme.CreateButton(gcBox.transform, "RedeemBtn", "ĐỔI GIFTCODE", MubiTheme.BtnEmerald, Color.white, 13, () =>
            {
                string code = codeInput.text;
                SetFeedback("Đang kiểm tra Giftcode trên Server...");
                PokeLiveConfigManager.Ensure().RedeemGiftcode(code, (ok, msg) =>
                {
                    if (ok) { MubiMusicManager.Instance?.PlaySFX("sfx_evolve"); codeInput.text = ""; }
                    SetFeedback(msg);
                });
            });
            RectTransform rrt = redeemBtn.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.72f, 0.10f); rrt.anchorMax = new Vector2(0.98f, 0.54f);
            rrt.offsetMin = Vector2.zero; rrt.offsetMax = Vector2.zero;

            // Dynamic Custom Events with Ornate Framed Visual Reward Icons!
            if (cfg.customEvents != null && cfg.customEvents.Length > 0)
            {
                foreach (var ev in cfg.customEvents)
                {
                    if (ev == null || !ev.enabled) continue;
                    var captured = ev;
                    string key = "CEVT_" + (ev.id ?? ev.title);
                    bool claimed = PokePetProgressStore.IsLiveRewardClaimed(key);
                    AddVisualRewardRow(list, ev.title, ev,
                        claimed ? "ĐÃ NHẬN ✓" : "NHẬN QUÀ SK",
                        claimed ? MubiTheme.BtnSlate : MubiTheme.BtnGold, MubiTheme.Purple, () =>
                        {
                            if (claimed) { SetFeedback("Bạn đã nhận quà sự kiện này rồi!"); return; }
                            string got = PokeLiveConfigManager.GrantRewardBundle(captured);
                            PokePetProgressStore.MarkLiveRewardClaimed(key);
                            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                            SetFeedback($"Nhận quà {captured.title} thành công! {got}");
                            SelectTab(1);
                        });
                }
            }
        }

        // ==================== TAB 2: ĐIỂM DANH 7 NGÀY (ORNATE GOLD-FRAMED VISUAL CARDS) ====================
        private void BuildCheckinTab()
        {
            int claimedDays = PokePetProgressStore.CheckinDaysClaimed;
            bool claimedToday = PokePetProgressStore.LastCheckinDate == DateTime.Now.ToString("yyyyMMdd");
            _headerTitle.text = $"ĐIỂM DANH CHUỖI 7 NGÀY ({claimedDays}/7 NGÀY)";

            var liveDays = PokeLiveConfigManager.Current?.checkinDays;
            var goldFrame = LoadUiSprite("UI/mubi_card_frame_gold");
            GridLayoutGroup grid = CreateGrid(_contentHost, 4, new Vector2(194f, 156f), new Vector2(10f, 10f), 68f);

            for (int i = 0; i < 7; i++)
            {
                bool done = i < claimedDays;
                bool isNext = (i == claimedDays && !claimedToday);
                Color acc = done ? MubiTheme.Emerald : (isNext ? MubiTheme.Gold : MubiTheme.Cyan);
                Image card = MubiTheme.CreateBox(grid.transform, "Day_" + (i + 1), done ? new Color(0.06f, 0.20f, 0.16f, 0.96f) : MubiTheme.CardBg, isNext ? MubiTheme.Gold : MubiTheme.SapphireBorder, isNext ? 2f : 1.2f);

                if (goldFrame != null && (isNext || i == 6))
                {
                    var fg = new GameObject("GoldRim", typeof(RectTransform), typeof(Image));
                    fg.transform.SetParent(card.transform, false);
                    var fi = fg.GetComponent<Image>(); fi.sprite = goldFrame; fi.raycastTarget = false;
                    Stretch(fi.rectTransform, 0f);
                }

                Image hdr = MubiTheme.CreateBox(card.transform, "Hdr", acc);
                hdr.rectTransform.anchorMin = new Vector2(0.03f, 0.78f); hdr.rectTransform.anchorMax = new Vector2(0.97f, 0.97f);
                hdr.rectTransform.offsetMin = Vector2.zero; hdr.rectTransform.offsetMax = Vector2.zero;
                string dayTxt = done ? $"NGÀY {i + 1} ✓" : (i == 6 ? "NGÀY 7 ★ VIP" : $"NGÀY {i + 1}");
                Text ht = MubiTheme.CreateLabel(hdr.transform, "HT", dayTxt, 11, new Color(0.05f, 0.06f, 0.10f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold);
                Stretch(ht.rectTransform, 0f);

                var icoBox = MubiTheme.CreateBox(card.transform, "IcoBg", new Color(0.03f, 0.09f, 0.20f, 0.92f), acc, 1.2f);
                icoBox.rectTransform.anchorMin = new Vector2(0.28f, 0.36f); icoBox.rectTransform.anchorMax = new Vector2(0.72f, 0.75f);
                icoBox.rectTransform.offsetMin = Vector2.zero; icoBox.rectTransform.offsetMax = Vector2.zero;
                var icoGo = new GameObject("Ico", typeof(RectTransform), typeof(RawImage));
                icoGo.transform.SetParent(icoBox.transform, false);
                Stretch(icoGo.GetComponent<RectTransform>(), 5f);
                var ri = icoGo.GetComponent<RawImage>();
                string dayIco = i == 6 ? "UI/Icons/ico_event_gift" : (i % 2 == 0 ? "UI/Icons/ico_checkin_cal" : "UI/Icons/ico_evo_stone");
                ri.texture = PokeUiIconHelper.GetIconTexture(dayIco, i == 6 ? "star" : "gift", acc);
                ri.raycastTarget = false;

                string rewardLabel = (liveDays != null && i < liveDays.Length && !string.IsNullOrEmpty(liveDays[i].label))
                    ? liveDays[i].label
                    : $"+{50 + i * 20} Mảnh Tiến Hoá";
                Text lbl = MubiTheme.CreateLabel(card.transform, "Lbl", rewardLabel, 10, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
                lbl.rectTransform.anchorMin = new Vector2(0.04f, 0.03f); lbl.rectTransform.anchorMax = new Vector2(0.96f, 0.35f);
                lbl.rectTransform.offsetMin = Vector2.zero; lbl.rectTransform.offsetMax = Vector2.zero;
            }

            AddFooterButtons((claimedToday ? "HÔM NAY ĐÃ ĐIỂM DANH ✓" : "NHẬN QUÀ ĐIỂM DANH NGÀY " + (claimedDays + 1),
                claimedToday ? MubiTheme.BtnSlate : MubiTheme.BtnGold,
                claimedToday ? Color.white : new Color(0.06f, 0.05f, 0.02f), () =>
            {
                if (PokePetProgressStore.LastCheckinDate == DateTime.Now.ToString("yyyyMMdd"))
                {
                    SetFeedback("Bạn đã nhận quà Điểm danh hôm nay rồi!"); return;
                }
                int day = PokePetProgressStore.CheckinDaysClaimed;
                string got;
                if (liveDays != null && day < liveDays.Length)
                    got = PokeLiveConfigManager.GrantRewardBundle(liveDays[day]);
                else
                {
                    PokePetProgressStore.ShardsBaChu += 60; PokePetProgressStore.ExpStones += 15;
                    got = "+60 Mảnh BC +15 EXP";
                }
                PokePetProgressStore.CheckinDaysClaimed = (day + 1) % 7;
                PokePetProgressStore.LastCheckinDate = DateTime.Now.ToString("yyyyMMdd");
                MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                SetFeedback($"Nhận Điểm danh Ngày {day + 1} thành công! {got}");
                SelectTab(2);
            }));
        }

        // ==================== TAB 3: QUÀ ONLINE 6 MỐC (VISUAL FRAMED CARDS) ====================
        private void BuildOnlineGiftsTab()
        {
            float minsOnline = Mathf.Max(1f, (Time.unscaledTime - _sessionStartTime) / 60f);
            _headerTitle.text = $"QUÀ ONLINE TÍCH LŨY (ĐÃ ONLINE: {minsOnline:0.#} PHÚT)";
            GridLayoutGroup grid = CreateGrid(_contentHost, 3, new Vector2(258f, 152f), new Vector2(12f, 12f), 68f);

            var liveOl = PokeLiveConfigManager.Current?.onlineMilestones;
            int count = (liveOl != null && liveOl.Length > 0) ? Mathf.Min(6, liveOl.Length) : 6;
            int[] defMins = { 1, 3, 5, 10, 20, 30 };

            for (int i = 0; i < count; i++)
            {
                int idx = i;
                var entry = (liveOl != null && i < liveOl.Length) ? liveOl[i] : null;
                int reqMin = entry != null ? Mathf.Max(1, entry.minutes) : defMins[i];
                string lblTxt = entry != null && !string.IsNullOrEmpty(entry.label) ? entry.label : $"MỐC {reqMin} PHÚT\n+50 Mảnh Tiến Hoá";
                bool claimed = PokePetProgressStore.IsOnlineMilestoneClaimed(i);
                bool ready = !claimed && minsOnline >= reqMin;
                Color acc = claimed ? MubiTheme.Emerald : (ready ? MubiTheme.Gold : MubiTheme.Cyan);

                Image card = MubiTheme.CreateBox(grid.transform, "OL_" + i,
                    claimed ? new Color(0.06f, 0.20f, 0.16f, 0.96f) : (ready ? new Color(0.16f, 0.24f, 0.12f, 0.98f) : MubiTheme.CardBg), acc, ready ? 2f : 1.2f);

                // Framed Gift Icon on left
                var icoBox = MubiTheme.CreateBox(card.transform, "OIco", new Color(0.03f, 0.09f, 0.20f, 0.92f), acc, 1.2f);
                icoBox.rectTransform.anchorMin = new Vector2(0.05f, 0.20f); icoBox.rectTransform.anchorMax = new Vector2(0.32f, 0.80f);
                icoBox.rectTransform.offsetMin = Vector2.zero; icoBox.rectTransform.offsetMax = Vector2.zero;
                var ig = new GameObject("Img", typeof(RectTransform), typeof(RawImage));
                ig.transform.SetParent(icoBox.transform, false);
                Stretch(ig.GetComponent<RectTransform>(), 4f);
                ig.GetComponent<RawImage>().texture = PokeUiIconHelper.GetIconTexture(i >= 4 ? "UI/Icons/ico_event_gift" : "UI/Icons/ico_online_chest", i >= 4 ? "star" : "gift", acc);

                string tag = claimed ? "\n<color=#66FF88>✓ ĐÃ NHẬN</color>" : (ready ? "\n<color=#FFD700>[BẤM NHẬN NGAY!]</color>" : $"\n<color=#99BBDD>(Cần {reqMin} phút)</color>");
                Text lbl = MubiTheme.CreateLabel(card.transform, "Lbl", lblTxt + tag, 11, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
                lbl.rectTransform.anchorMin = new Vector2(0.36f, 0.08f); lbl.rectTransform.anchorMax = new Vector2(0.96f, 0.92f);
                lbl.rectTransform.offsetMin = Vector2.zero; lbl.rectTransform.offsetMax = Vector2.zero;

                card.gameObject.AddComponent<Button>().onClick.AddListener(() =>
                {
                    if (PokePetProgressStore.IsOnlineMilestoneClaimed(idx)) { SetFeedback("Mốc quà này đã nhận rồi!"); return; }
                    if (minsOnline < reqMin) { SetFeedback($"Chưa đủ thời gian online ({minsOnline:0.#}/{reqMin} phút)!"); return; }
                    string got = entry != null ? PokeLiveConfigManager.GrantRewardBundle(entry) : "+50 Mảnh BC";
                    if (entry == null) PokePetProgressStore.ShardsBaChu += 50;
                    PokePetProgressStore.MarkOnlineMilestoneClaimed(idx);
                    MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                    SetFeedback($"Đã nhận Quà Online Mốc {reqMin} phút! {got}");
                    SelectTab(3);
                });
            }

            AddFooterButtons(("LÀM MỚI ĐỒNG HỒ ONLINE", MubiTheme.BtnSapphire, Color.white, () => SelectTab(3)));
        }

        // ==================== TAB 4: NHIỆM VỤ NGÀY (LIVE CONFIG + VISUAL REWARDS) ====================
        private void BuildDailyQuestTab()
        {
            _headerTitle.text = "NHIỆM VỤ HẰNG NGÀY (CẬP NHẬT LIVE)";
            var liveQ = PokeLiveConfigManager.Current?.dailyQuests;
            VerticalLayoutGroup v = CreateStack(_contentHost, 10f, 68f);

            int cnt = (liveQ != null && liveQ.Length > 0) ? Mathf.Min(4, liveQ.Length) : 3;
            for (int i = 0; i < cnt; i++)
            {
                bool done = PokePetProgressStore.IsDailyQuestClaimed(i);
                var q = (liveQ != null && i < liveQ.Length) ? liveQ[i] : null;
                string title = (q != null && !string.IsNullOrEmpty(q.title) ? q.title : $"NHIỆM VỤ {i + 1}") + (done ? " ✓ ĐÃ NHẬN" : "");
                if (q != null)
                {
                    AddVisualRewardRow(v.transform, title, q, done ? "ĐÃ NHẬN ✓" : "HOÀN THÀNH", done ? MubiTheme.BtnSlate : MubiTheme.BtnEmerald, done ? MubiTheme.Emerald : MubiTheme.Cyan, () =>
                    {
                        if (done) { SetFeedback("Nhiệm vụ này đã nhận hôm nay!"); return; }
                        string got = PokeLiveConfigManager.GrantRewardBundle(q);
                        PokePetProgressStore.MarkDailyQuestClaimed(i);
                        MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                        SetFeedback($"Nhận thưởng nhiệm vụ thành công! {got}");
                        SelectTab(4);
                    });
                }
                else
                {
                    AddInfoCard(v.transform, title, "Thưởng mảnh tiến hoá & Đá EXP", done ? MubiTheme.Emerald : MubiTheme.Cyan, 82f);
                }
            }

            AddFooterButtons(("NHẬN TẤT CẢ THƯỞNG NV NGÀY", MubiTheme.BtnGold, new Color(0.06f, 0.05f, 0.02f), () =>
            {
                int claimed = 0;
                for (int i = 0; i < cnt; i++)
                {
                    if (PokePetProgressStore.IsDailyQuestClaimed(i)) continue;
                    var q = (liveQ != null && i < liveQ.Length) ? liveQ[i] : null;
                    if (q != null) PokeLiveConfigManager.GrantRewardBundle(q);
                    else { PokePetProgressStore.ShardsBaChu += 60; PokePetProgressStore.ExpStones += 15; }
                    PokePetProgressStore.MarkDailyQuestClaimed(i);
                    claimed++;
                }
                if (claimed > 0) { MubiMusicManager.Instance?.PlaySFX("sfx_evolve"); SetFeedback($"Đã nhận thưởng {claimed} Nhiệm vụ ngày vào kho Pet 7-Tab!"); SelectTab(4); }
                else SetFeedback("Bạn đã nhận hết Nhiệm vụ ngày hôm nay rồi!");
            }));
        }

        // ==================== TAB 5: TIẾN HOÁ & ĐỆ TỬ POKÉMON ====================
        private void BuildEvoAndDiscipleTab()
        {
            int cIdx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
            var comp = DragonHeraPetUI.Roster[cIdx];
            bool on = PokePetProgressStore.IsCompanionFollowing;
            _headerTitle.text = "TIẾN HOÁ PET 7-TAB & ĐỆ TỬ POKÉMON";

            VerticalLayoutGroup v = CreateStack(_contentHost, 10f, 68f);
            AddHeroBanner(v.transform, "UI/mubi_banner_event", comp.slug,
                $"ĐỒNG HÀNH 3D HIỆN TẠI: {comp.name.ToUpper()} — {(on ? "ĐANG ĐI THEO ✓" : "ĐANG TẮT")}",
                $"Bá Chủ: {PokePetProgressStore.ShardsBaChu}/{PokePetProgressStore.ReqBaChuLive}  •  Cộng Hưởng: {PokePetProgressStore.ShardsCongHuong}/{PokePetProgressStore.ReqCongHuongLive}  •  Dynamax: {PokePetProgressStore.ShardsDynamax}/{PokePetProgressStore.ReqDynamaxLive}");

            AddInfoCard(v.transform, "LỘ TRÌNH TIẾN HOÁ 3 BẬC CHUẨN (ĐỒNG BỘ LIVE TỪ ADMIN)",
                "Thường → Bá Chủ (300 Mảnh BC) → Cộng Hưởng (300 Mảnh CH) → Cực Đại Dynamax (1000 Mảnh Dynamax).", MubiTheme.Gold, 78f);

            AddFooterButtons(
                ("MỞ PET 7-TAB (TIẾN HOÁ)", MubiTheme.BtnPurple, Color.white, () =>
                {
                    Hide();
                    var petUi = DragonHeraPetUI.Instance ?? FindObjectOfType<DragonHeraPetUI>();
                    if (petUi == null) { var g = new GameObject("DragonHeraPetUI_Host"); DontDestroyOnLoad(g); petUi = g.AddComponent<DragonHeraPetUI>(); }
                    petUi.Open(null, 5);
                }),
                ("🥚 QUAY TRỨNG MỞ PET", MubiTheme.BtnGold, new Color(0.06f, 0.05f, 0.02f), () =>
                {
                    Hide();
                    PokeMonPetChestUI.Open();
                }),
                (on ? "TẮT THEO 3D" : "BẬT THEO 3D", on ? MubiTheme.BtnCrimson : MubiTheme.BtnEmerald, Color.white, () =>
                {
                    PokePetProgressStore.IsCompanionFollowing = !PokePetProgressStore.IsCompanionFollowing;
                    MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                    SelectTab(5);
                })
            );
        }

        // ==================== VISUAL BANNER & FRAMED REWARD TILE HELPERS ====================
        private void AddHeroBanner(Transform parent, string bannerRes, string showcaseSlug, string title, string subtitle)
        {
            var box = MubiTheme.CreateBox(parent, "HeroBanner", MubiTheme.HeaderBg, MubiTheme.GoldBorder, 1.5f);
            var le = box.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 104f; le.minHeight = 104f;

            var bTex = Resources.Load<Texture2D>(bannerRes);
            if (bTex != null)
            {
                var bgGo = new GameObject("BannerArt", typeof(RectTransform), typeof(RawImage));
                bgGo.transform.SetParent(box.transform, false);
                var ri = bgGo.GetComponent<RawImage>();
                ri.texture = bTex; ri.raycastTarget = false;
                Stretch(ri.rectTransform, 0f);
            }

            // Featured Pokémon 3D Portrait in Ornate Gold Frame on Right Side of Banner!
            DragonHeraPetUI.PetDef? feat = null;
            for (int i = 0; i < DragonHeraPetUI.Roster.Length; i++)
                if (string.Equals(DragonHeraPetUI.Roster[i].slug, showcaseSlug, StringComparison.OrdinalIgnoreCase))
                { feat = DragonHeraPetUI.Roster[i]; break; }
            if (!feat.HasValue && DragonHeraPetUI.Roster.Length > 0) feat = DragonHeraPetUI.Roster[0];

            if (feat.HasValue)
            {
                var pSlot = MubiTheme.CreateBox(box.transform, "FeatPet", new Color(0.03f, 0.08f, 0.18f, 0.92f), MubiTheme.Gold, 1.6f);
                pSlot.rectTransform.anchorMin = new Vector2(0.84f, 0.08f); pSlot.rectTransform.anchorMax = new Vector2(0.975f, 0.92f);
                pSlot.rectTransform.offsetMin = Vector2.zero; pSlot.rectTransform.offsetMax = Vector2.zero;
                var pGo = new GameObject("Portrait", typeof(RectTransform), typeof(RawImage));
                pGo.transform.SetParent(pSlot.transform, false);
                Stretch(pGo.GetComponent<RectTransform>(), 4f);
                pGo.GetComponent<RawImage>().texture = DragonHeraPetUI.LoadPetPortrait(feat.Value);
                pGo.GetComponent<RawImage>().raycastTarget = false;
            }

            Text t1 = MubiTheme.CreateLabel(box.transform, "BTitle", title, 14, MubiTheme.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            t1.rectTransform.anchorMin = new Vector2(0.025f, 0.56f); t1.rectTransform.anchorMax = new Vector2(0.82f, 0.94f);
            t1.rectTransform.offsetMin = Vector2.zero; t1.rectTransform.offsetMax = Vector2.zero;

            Text t2 = MubiTheme.CreateLabel(box.transform, "BSub", subtitle, 11, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
            t2.rectTransform.anchorMin = new Vector2(0.025f, 0.08f); t2.rectTransform.anchorMax = new Vector2(0.82f, 0.58f);
            t2.rectTransform.offsetMin = Vector2.zero; t2.rectTransform.offsetMax = Vector2.zero;
        }

        private void AddVisualRewardRow(Transform parent, string title, LiveRewardBundle b, string btnText, Color btnBg, Color accent, UnityEngine.Events.UnityAction onClick)
        {
            Image card = MubiTheme.CreateBox(parent, "VisualRewardCard", MubiTheme.CardBg, new Color(accent.r, accent.g, accent.b, 0.62f), 1.4f);
            var le = card.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 92f; le.minHeight = 92f;

            Image bar = MubiTheme.CreateBox(card.transform, "Accent", accent);
            bar.rectTransform.anchorMin = Vector2.zero; bar.rectTransform.anchorMax = new Vector2(0.012f, 1f);
            bar.rectTransform.offsetMin = Vector2.zero; bar.rectTransform.offsetMax = Vector2.zero;

            Text t1 = MubiTheme.CreateLabel(card.transform, "T1", title, 12, accent, TextAnchor.MiddleLeft, FontStyle.Bold);
            t1.rectTransform.anchorMin = new Vector2(0.024f, 0.66f); t1.rectTransform.anchorMax = new Vector2(0.75f, 0.96f);
            t1.rectTransform.offsetMin = Vector2.zero; t1.rectTransform.offsetMax = Vector2.zero;

            // Visual Framed Reward Icon Strip (up to 6 crisp framed icon tiles with qty badges!)
            var strip = new GameObject("RewardIcons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            strip.transform.SetParent(card.transform, false);
            var srt = strip.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.024f, 0.08f); srt.anchorMax = new Vector2(0.75f, 0.64f);
            srt.offsetMin = Vector2.zero; srt.offsetMax = Vector2.zero;
            var hlg = strip.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f; hlg.childControlWidth = false; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;

            int shown = 0;
            if (b != null && !string.IsNullOrEmpty(b.grantPetSlug))
            {
                for (int i = 0; i < DragonHeraPetUI.Roster.Length; i++)
                {
                    if (string.Equals(DragonHeraPetUI.Roster[i].slug, b.grantPetSlug, StringComparison.OrdinalIgnoreCase))
                    {
                        var pet = DragonHeraPetUI.Roster[i];
                        AddFramedRewardTile(strip.transform, DragonHeraPetUI.LoadPetPortrait(pet), "PET 3D", MubiTheme.Gold);
                        shown++;
                        break;
                    }
                }
            }
            if (b != null && b.baChu > 0 && shown < 6) { AddFramedRewardTile(strip.transform, PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_badge_overlord", "shard", new Color(1f, 0.62f, 0.14f)), "BC x" + b.baChu, new Color(1f, 0.62f, 0.14f)); shown++; }
            if (b != null && b.congHuong > 0 && shown < 6) { AddFramedRewardTile(strip.transform, PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_badge_synergy", "shard", MubiTheme.Purple), "CH x" + b.congHuong, MubiTheme.Purple); shown++; }
            if (b != null && b.dynamax > 0 && shown < 6) { AddFramedRewardTile(strip.transform, PokeUiIconHelper.GetIconTexture("Pokedex/BagIcons/item_06", "star", MubiTheme.Crimson), "DM x" + b.dynamax, MubiTheme.Crimson); shown++; }
            if (b != null && b.exp > 0 && shown < 6) { AddFramedRewardTile(strip.transform, PokeUiIconHelper.GetIconTexture("Pokedex/BagIcons/item_01", "gift", MubiTheme.Cyan), "EXP x" + b.exp, MubiTheme.Cyan); shown++; }
            if (b != null && b.berry > 0 && shown < 6) { AddFramedRewardTile(strip.transform, PokeUiIconHelper.GetIconTexture(null, "egg", MubiTheme.Emerald), "BR x" + b.berry, MubiTheme.Emerald); shown++; }
            if (b != null && b.geneDna > 0 && shown < 6) { AddFramedRewardTile(strip.transform, PokeUiIconHelper.GetIconTexture("Pokedex/BagIcons/item_30", "evolve", MubiTheme.Gold), "DNA x" + b.geneDna, MubiTheme.Gold); shown++; }

            if (shown == 0)
                AddFramedRewardTile(strip.transform, PokeUiIconHelper.GetIconTexture(null, "gift", MubiTheme.Gold), "QUÀ VIP", MubiTheme.Gold);

            Button btn = MubiTheme.CreateButton(card.transform, "Btn", btnText, btnBg, Color.white, 12, onClick);
            RectTransform brt = btn.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.765f, 0.18f); brt.anchorMax = new Vector2(0.985f, 0.82f);
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
        }

        private void AddFramedRewardTile(Transform parent, Texture2D iconTex, string badgeText, Color borderCol)
        {
            var tile = MubiTheme.CreateBox(parent, "RTile", new Color(0.03f, 0.08f, 0.18f, 0.96f), borderCol, 1.3f);
            var le = tile.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = 54f; le.minWidth = 54f;

            var ig = new GameObject("Icon", typeof(RectTransform), typeof(RawImage));
            ig.transform.SetParent(tile.transform, false);
            var ri = ig.GetComponent<RawImage>();
            ri.texture = iconTex; ri.raycastTarget = false;
            ri.rectTransform.anchorMin = new Vector2(0.10f, 0.30f); ri.rectTransform.anchorMax = new Vector2(0.90f, 0.94f);
            ri.rectTransform.offsetMin = Vector2.zero; ri.rectTransform.offsetMax = Vector2.zero;

            var qtyStrip = MubiTheme.CreateBox(tile.transform, "QtyBg", new Color(0.02f, 0.05f, 0.12f, 0.90f));
            qtyStrip.rectTransform.anchorMin = new Vector2(0.02f, 0.02f); qtyStrip.rectTransform.anchorMax = new Vector2(0.98f, 0.30f);
            qtyStrip.rectTransform.offsetMin = Vector2.zero; qtyStrip.rectTransform.offsetMax = Vector2.zero;
            var qt = MubiTheme.CreateLabel(qtyStrip.transform, "Q", badgeText, 8, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(qt.rectTransform, 0f);
        }

        // ==================== LAYOUT HELPERS ====================
        private Transform CreateScrollStack(Transform parent, float spacing)
        {
            GameObject scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(parent, false);
            scrollGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            Stretch(scrollGo.GetComponent<RectTransform>(), 0f);
            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 38f;

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            vp.transform.SetParent(scrollGo.transform, false);
            vp.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            vp.GetComponent<Mask>().showMaskGraphic = false;
            Stretch(vp.GetComponent<RectTransform>(), 0f);
            sr.viewport = vp.GetComponent<RectTransform>();

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            RectTransform crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f); crt.anchorMax = new Vector2(1f, 1f); crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero; crt.offsetMax = Vector2.zero;

            var vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing; vlg.padding = new RectOffset(2, 2, 2, 12);
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = crt;
            return content.transform;
        }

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
            vlg.spacing = spacing; vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            return vlg;
        }

        private void AddInfoCard(Transform parent, string title, string desc, Color accent, float height = 78f)
        {
            Image card = MubiTheme.CreateBox(parent, "InfoCard", MubiTheme.CardBg, new Color(accent.r, accent.g, accent.b, 0.45f), 1.2f);
            var le = card.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height; le.minHeight = height;

            Image bar = MubiTheme.CreateBox(card.transform, "Accent", accent);
            bar.rectTransform.anchorMin = Vector2.zero; bar.rectTransform.anchorMax = new Vector2(0.012f, 1f);
            bar.rectTransform.offsetMin = Vector2.zero; bar.rectTransform.offsetMax = Vector2.zero;

            Text t1 = MubiTheme.CreateLabel(card.transform, "Title", title, 13, accent, TextAnchor.MiddleLeft, FontStyle.Bold);
            t1.rectTransform.anchorMin = new Vector2(0f, 0.50f); t1.rectTransform.anchorMax = Vector2.one;
            t1.rectTransform.offsetMin = new Vector2(18f, 0f); t1.rectTransform.offsetMax = new Vector2(-12f, -4f);

            Text t2 = MubiTheme.CreateLabel(card.transform, "Desc", desc, 11, MubiTheme.TextMain, TextAnchor.MiddleLeft, FontStyle.Normal);
            t2.rectTransform.anchorMin = Vector2.zero; t2.rectTransform.anchorMax = new Vector2(1f, 0.54f);
            t2.rectTransform.offsetMin = new Vector2(18f, 4f); t2.rectTransform.offsetMax = new Vector2(-12f, 0f);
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
                MubiTheme.CreateButton(bar.transform, "Btn_" + b.label, b.label, b.bg, b.fg, 14, b.act);
        }

        private static void Stretch(RectTransform rt, float pad)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
        }
    }
}
