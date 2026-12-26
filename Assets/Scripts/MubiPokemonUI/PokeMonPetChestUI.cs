using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Rương Trứng & Quay Gacha Pokémon 3D — Full Live-Ops Control:
    /// - Hỗ trợ đầy đủ 3 loại tiền tệ chính: NGỌC (Gem/Ruby), VÀNG (Gold), COIN (VNĐ Tài khoản) + tùy chọn THỎI VÀNG (457)!
    /// - Admin có thể thêm/xóa loại trứng, bật/tắt từng loại tiền tệ, chỉnh giá x1/x10, và chọn ĐÍCH DANH danh sách Pet & trọng số rơi
    ///   ngay trên Web Admin Panel (http://103.82.135.229:8088) — tự đồng bộ không cần build lại APK!
    /// </summary>
    public class PokeMonPetChestUI : MonoBehaviour
    {
        public static PokeMonPetChestUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private Canvas _canvas;
        private GameObject _root;
        private Text _balanceText;
        private Text _resultHeaderText;
        private Transform _resultGrid;
        private Text _statsText;
        private Transform _leftEggContent;

        private Image _btnNgocBg;
        private Image _btnVangBg;
        private Image _btnCoinBg;
        private Image _btnGoldBarBg;

        // "ngoc", "vang", "coin", "gold_bar"
        private string _selectedCurrency = "ngoc";
        private bool _isHatching = false;
        private int _lastHatchedRosterIdx = 0;
        private string _lastHatchedSlug = "eevee";
        private string _lastHatchedName = "Eevee Tiến Hoá";

        private static readonly Color[] TierColors =
        {
            new Color(0.68f, 0.80f, 0.92f, 1f), // Thường
            new Color(0.22f, 0.80f, 1.00f, 1f), // Hiếm
            new Color(0.76f, 0.36f, 1.00f, 1f), // Sử Thi
            new Color(1.00f, 0.56f, 0.12f, 1f), // Huyền Thoại
            new Color(1.00f, 0.86f, 0.22f, 1f), // Thần Thoại
            new Color(1.00f, 0.34f, 0.62f, 1f)  // Custom VIP
        };

        private static readonly LiveEggTierCfg[] DefaultEggTiers =
        {
            new LiveEggTierCfg {
                itemId = 3950, enabled = true, title = "Trứng Thường (3950)", desc = "Khởi đầu • Dễ ra Pet Thường / Hiếm / SSR",
                defaultCurrency = "vang", allowNgoc = true, allowVang = true, allowCoin = true, allowGoldBar = true,
                costNgoc = 50, costNgoc10 = 450, costDiamond = 50, costDiamond10 = 450,
                costVang = 5000000, costVang10 = 45000000, costCoin = 1000, costCoin10 = 9000, costGoldBar = 1, costGoldBar10 = 9,
                rateThuong = 38f, rateHiem = 36f, rateSsr = 18f, rateBaChu = 6f, rateCongHuong = 1.5f, rateCucDai = 0.4f, rateThanThoai = 0.1f
            },
            new LiveEggTierCfg {
                itemId = 3951, enabled = true, title = "Trứng Hiếm (3951)", desc = "Tăng mạnh tỉ lệ SSR & Pet Bá Chủ",
                defaultCurrency = "ngoc", allowNgoc = true, allowVang = true, allowCoin = true, allowGoldBar = true,
                costNgoc = 150, costNgoc10 = 1350, costDiamond = 150, costDiamond10 = 1350,
                costVang = 15000000, costVang10 = 135000000, costCoin = 3000, costCoin10 = 27000, costGoldBar = 3, costGoldBar10 = 27,
                rateThuong = 12f, rateHiem = 34f, rateSsr = 30f, rateBaChu = 16f, rateCongHuong = 6f, rateCucDai = 1.5f, rateThanThoai = 0.5f
            },
            new LiveEggTierCfg {
                itemId = 3952, enabled = true, title = "Trứng Sử Thi (3952)", desc = "Chuyên săn Bá Chủ & Cộng Hưởng 3D",
                defaultCurrency = "ngoc", allowNgoc = true, allowVang = true, allowCoin = true, allowGoldBar = true,
                costNgoc = 400, costNgoc10 = 3600, costDiamond = 400, costDiamond10 = 3600,
                costVang = 50000000, costVang10 = 450000000, costCoin = 10000, costCoin10 = 90000, costGoldBar = 8, costGoldBar10 = 72,
                rateThuong = 0f, rateHiem = 10f, rateSsr = 30f, rateBaChu = 32f, rateCongHuong = 20f, rateCucDai = 6f, rateThanThoai = 2f
            },
            new LiveEggTierCfg {
                itemId = 3953, enabled = true, title = "Trứng Huyền Thoại (3953)", desc = "Tỉ lệ cao Cộng Hưởng & Cực Đại Dynamax",
                defaultCurrency = "coin", allowNgoc = true, allowVang = true, allowCoin = true, allowGoldBar = true,
                costNgoc = 1000, costNgoc10 = 9000, costDiamond = 1000, costDiamond10 = 9000,
                costVang = 150000000, costVang10 = 1350000000, costCoin = 25000, costCoin10 = 225000, costGoldBar = 20, costGoldBar10 = 180,
                rateThuong = 0f, rateHiem = 0f, rateSsr = 12f, rateBaChu = 28f, rateCongHuong = 32f, rateCucDai = 20f, rateThanThoai = 8f
            },
            new LiveEggTierCfg {
                itemId = 3954, enabled = true, title = "Trứng Thần Thoại (3954)", desc = "Đỉnh cao • Săn Arceus, Mewtwo, Rayquaza, Primal!",
                defaultCurrency = "coin", allowNgoc = true, allowVang = false, allowCoin = true, allowGoldBar = true,
                costNgoc = 2500, costNgoc10 = 22500, costDiamond = 2500, costDiamond10 = 22500,
                costVang = 500000000, costVang10 = 4500000000, costCoin = 50000, costCoin10 = 450000, costGoldBar = 50, costGoldBar10 = 450,
                rateThuong = 0f, rateHiem = 0f, rateSsr = 0f, rateBaChu = 15f, rateCongHuong = 30f, rateCucDai = 33f, rateThanThoai = 22f
            }
        };

        private static LiveEggTierCfg[] GetActiveEggTiers()
        {
            var live = PokeLiveConfigManager.Current?.eggTiers;
            if (live != null && live.Length > 0) return live;
            return DefaultEggTiers;
        }

        private static Sprite LoadPdxSprite(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var sp = Resources.Load<Sprite>(path);
            if (sp != null) return sp;
            var tex = Resources.Load<Texture2D>(path);
            if (tex == null) return null;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static string GetTierFrameRes(string tierLabel)
        {
            if (tierLabel == "THẦN THOẠI") return "Pokedex/UI/pdx_frame_qicai";
            if (tierLabel == "CỰC ĐẠI") return "Pokedex/UI/pdx_frame_gold";
            if (tierLabel == "CỘNG HƯỞNG") return "Pokedex/UI/pdx_frame_hong";
            if (tierLabel == "BÁ CHỦ") return "Pokedex/UI/pdx_frame_zi";
            if (tierLabel == "SSR") return "Pokedex/UI/pdx_frame_orange";
            if (tierLabel == "HIẾM") return "Pokedex/UI/pdx_frame_blue";
            return "Pokedex/UI/pdx_frame_green";
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildUI();
            _root.SetActive(false);
        }

        public static void Open()
        {
            PokeUiIconHelper.BeginOpenModal("PokeMonPetChestUI");
            if (Instance == null)
            {
                var go = new GameObject("PokeMonPetChestUI");
                Instance = go.AddComponent<PokeMonPetChestUI>();
            }
            Instance._root.SetActive(true);
            Instance.RefreshBalancesAndCards();
            PokeLiveConfigManager.Ensure().RefreshNow(() =>
            {
                PokeLiveConfigManager.Ensure().FetchPlayerTopup(_ =>
                {
                    if (IsOpen && Instance != null) Instance.RefreshBalancesAndCards();
                });
            });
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

        private static int GetNgocBalance()
        {
            int dbGem = PokeLiveConfigManager.CachedTopup != null ? Mathf.Max(0, PokeLiveConfigManager.CachedTopup.diamondBalance) : 0;
            int charGem = 0;
            try
            {
                var c = Char.myCharz();
                if (c != null) charGem = Mathf.Max(0, c.luong + c.luongKhoa);
            }
            catch { }
            return dbGem > 0 ? dbGem : charGem;
        }

        private static long GetVangBalance()
        {
            long dbGold = PokeLiveConfigManager.CachedTopup != null ? System.Math.Max(0L, PokeLiveConfigManager.CachedTopup.goldBalance) : 0L;
            long charGold = 0L;
            try
            {
                var c = Char.myCharz();
                if (c != null) charGold = System.Math.Max(0L, c.xu);
            }
            catch { }
            return dbGold > 0L ? dbGold : charGold;
        }

        private static int GetCoinBalance()
        {
            if (PokeLiveConfigManager.CachedTopup == null) return 0;
            return Mathf.Max(0, PokeLiveConfigManager.CachedTopup.coinBalance > 0
                ? PokeLiveConfigManager.CachedTopup.coinBalance
                : PokeLiveConfigManager.CachedTopup.vndBalance);
        }

        private static int GetGoldBarBalance()
        {
            int bagGold = PokeMonDragonHeraBagUI.CountGoldBarsInBag();
            int accGold = PokeLiveConfigManager.CachedTopup != null ? Mathf.Max(0, PokeLiveConfigManager.CachedTopup.thoiVang) : 0;
            return accGold > 0 ? accGold : bagGold;
        }

        private static string FormatCompactNumber(long v)
        {
            if (v >= 1000000000L) return (v / 1000000000.0).ToString("0.##") + " Tỷ";
            if (v >= 1000000L) return (v / 1000000.0).ToString("0.##") + " Tr";
            if (v >= 10000L) return (v / 1000.0).ToString("0.#") + "K";
            return v.ToString("N0");
        }

        void BuildUI()
        {
            var cgo = new GameObject("PokeMon_PetChest_Canvas");
            cgo.transform.SetParent(transform, false);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;
            var sc = cgo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280, 720);
            sc.matchWidthOrHeight = 0.5f;
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("PetChestOverlay");
            _root.transform.SetParent(cgo.transform, false);
            var dim = _root.AddComponent<Image>(); dim.color = MubiTheme.BgOverlay;
            Stretch(dim.rectTransform);

            // Unified Safe-Area Royal Sapphire & Gold Shell (1192x642)
            var win = new GameObject("PetChestWindow", typeof(RectTransform), typeof(Image));
            win.transform.SetParent(_root.transform, false);
            var winImg = win.GetComponent<Image>();
            winImg.sprite = MubiTheme.RoundedSprite; winImg.type = Image.Type.Sliced;
            winImg.color = MubiTheme.ShellBg;
            var winOl = win.AddComponent<Outline>();
            winOl.effectColor = MubiTheme.GoldBorder;
            winOl.effectDistance = new Vector2(2f, -2f);
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f); wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(1192f, 642f);

            var bgArt = new GameObject("BgArt", typeof(RectTransform), typeof(RawImage));
            bgArt.transform.SetParent(win.transform, false);
            var ra = bgArt.GetComponent<RawImage>();
            ra.texture = MubiTheme.GetCleanHologramStage(MubiTheme.Gold);
            ra.color = new Color(0.55f, 0.65f, 0.85f, 0.22f); ra.raycastTarget = false;
            Stretch(ra.rectTransform);

            // Header Banner with 3 Primary Currencies (NGỌC | VÀNG | COIN) + THỎI VÀNG
            var hdr = Box(win.transform, new Vector2(0.004f, 0.908f), new Vector2(0.996f, 0.994f), MubiTheme.HeaderBg, Color.clear, 0f);
            AddIconChild(hdr.transform, PokeUiIconHelper.GetIconTexture(null, "egg", MubiTheme.Gold), new Vector2(0.010f, 0.14f), new Vector2(0.044f, 0.86f));
            var hdrLbl = Label(hdr.transform, "QUAY TRỨNG GACHA POKÉMON 3D", 15, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleLeft);
            SetAnchor(hdrLbl.rectTransform, new Vector2(0.050f, 0f), new Vector2(0.455f, 1f));

            _btnNgocBg = MakeActionBtn(hdr.transform, "NGỌC", new Vector2(0.465f, 0.14f), new Vector2(0.578f, 0.86f), MubiTheme.BtnSapphire, () => SelectCurrency("ngoc"), 11).GetComponent<Image>();
            _btnVangBg = MakeActionBtn(hdr.transform, "VÀNG", new Vector2(0.584f, 0.14f), new Vector2(0.697f, 0.86f), MubiTheme.BtnSlate, () => SelectCurrency("vang"), 11).GetComponent<Image>();
            _btnCoinBg = MakeActionBtn(hdr.transform, "COIN", new Vector2(0.703f, 0.14f), new Vector2(0.816f, 0.86f), MubiTheme.BtnSlate, () => SelectCurrency("coin"), 11).GetComponent<Image>();
            _btnGoldBarBg = MakeActionBtn(hdr.transform, "THỎI VÀNG", new Vector2(0.822f, 0.14f), new Vector2(0.935f, 0.86f), MubiTheme.BtnSlate, () => SelectCurrency("gold_bar"), 10).GetComponent<Image>();

            // Close Button
            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(hdr.transform, false);
            SetAnchor(closeGo.GetComponent<RectTransform>(), new Vector2(0.946f, 0.10f), new Vector2(0.992f, 0.90f));
            var cImg = closeGo.GetComponent<Image>();
            var cSp = LoadPdxSprite("Pokedex/UI/pdx_btn_close");
            if (cSp != null) { cImg.sprite = cSp; cImg.preserveAspect = true; cImg.color = Color.white; }
            else { cImg.sprite = MubiTheme.GlossySprite; cImg.type = Image.Type.Sliced; cImg.color = MubiTheme.BtnCrimson; Label(closeGo.transform, "✕", 18, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter); }
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // Live 3-Currency + GoldBar Balance Strip
            var balBar = Box(win.transform, new Vector2(0.012f, 0.846f), new Vector2(0.988f, 0.900f), MubiTheme.CardBg, MubiTheme.SapphireBorder, 1f);
            _balanceText = Label(balBar.transform, "Đang đồng bộ số dư Ngọc • Vàng • Coin từ Server...", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetAnchor(_balanceText.rectTransform, new Vector2(0.014f, 0f), new Vector2(0.845f, 1f));
            MakeActionBtn(balBar.transform, "ĐỒNG BỘ SỐ DƯ", new Vector2(0.855f, 0.10f), new Vector2(0.99f, 0.90f), MubiTheme.BtnSapphire, () =>
            {
                _resultHeaderText.text = "Đang đồng bộ Cấu hình Trứng & Số dư mới nhất từ VPS...";
                PokeLiveConfigManager.Ensure().RefreshNow(() =>
                {
                    PokeLiveConfigManager.Ensure().FetchPlayerTopup(_ =>
                    {
                        RefreshBalancesAndCards();
                        _resultHeaderText.text = $"Đã đồng bộ Live Config v{PokeLiveConfigManager.Current.configVersion} & số dư thành công!";
                    });
                });
            }, 10);

            // Left Column: Scrollable Dynamic Egg Tiers List (supports 5+ custom egg tiers from Web Panel!)
            var left = Box(win.transform, new Vector2(0.012f, 0.018f), new Vector2(0.464f, 0.836f), MubiTheme.PanelBg, MubiTheme.SapphireBorder, 1.2f);
            var scrollGo = new GameObject("EggScroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(left.transform, false);
            scrollGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            var srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = Vector2.zero; srt.anchorMax = Vector2.one;
            srt.offsetMin = new Vector2(6f, 6f); srt.offsetMax = new Vector2(-6f, -6f);

            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 32f;

            var vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            vp.transform.SetParent(scrollGo.transform, false);
            vp.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            vp.GetComponent<Mask>().showMaskGraphic = false;
            Stretch(vp.GetComponent<RectTransform>());
            sr.viewport = vp.GetComponent<RectTransform>();

            var content = new GameObject("EggContent", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f); crt.anchorMax = new Vector2(1f, 1f); crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero; crt.offsetMax = Vector2.zero;
            var vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 7f; vlg.padding = new RectOffset(2, 2, 2, 6);
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = crt;
            _leftEggContent = content.transform;

            // Right Column: Hatched 3D Pokémon Showcase Grid + Action Footer
            var right = Box(win.transform, new Vector2(0.474f, 0.018f), new Vector2(0.988f, 0.836f), MubiTheme.PanelBg, MubiTheme.SapphireBorder, 1.2f);

            var resHdr = Box(right.transform, new Vector2(0.02f, 0.885f), new Vector2(0.98f, 0.975f), MubiTheme.HeaderBg, MubiTheme.GoldBorder, 1.2f);
            _resultHeaderText = Label(resHdr.transform, "Chọn Ngọc / Vàng / Coin để quay Trứng mở khóa Pokémon 3D!", 11, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleCenter);

            var gridHost = Box(right.transform, new Vector2(0.02f, 0.175f), new Vector2(0.98f, 0.868f), new Color(0.02f, 0.07f, 0.16f, 0.96f), Color.clear, 0f);
            var grid = gridHost.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(110f, 128f);
            grid.spacing = new Vector2(7f, 7f);
            grid.padding = new RectOffset(9, 9, 9, 9);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            _resultGrid = gridHost.transform;

            var foot = Box(right.transform, new Vector2(0.02f, 0.024f), new Vector2(0.51f, 0.152f), MubiTheme.CardBg, MubiTheme.SapphireBorder, 1f);
            _statsText = Label(foot.transform, "Đang tải tiến độ...", 10, FontStyle.Bold, MubiTheme.TextMain, TextAnchor.MiddleCenter);

            MakeActionBtn(right.transform, "DẮT THEO 3D", new Vector2(0.525f, 0.024f), new Vector2(0.745f, 0.152f), MubiTheme.BtnEmerald, () =>
            {
                if (!PokePetProgressStore.IsOwned(_lastHatchedSlug))
                {
                    _resultHeaderText.text = "<color=#FF8888>Hãy quay trứng để mở khóa Pokémon trước khi dắt theo!</color>";
                    return;
                }
                PokePetProgressStore.ActiveCompanionRosterIndex = Mathf.Clamp(_lastHatchedRosterIdx, 0, DragonHeraPetUI.Roster.Length - 1);
                PokePetProgressStore.IsCompanionFollowing = true;
                MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                _resultHeaderText.text = $"ĐÃ BẬT DẮT THEO 3D: {_lastHatchedName.ToUpper()} SẼ ĐI CÙNG BẠN TRÊN MAP!";
            }, 11);

            MakeActionBtn(right.transform, "MỞ PET 7-TAB", new Vector2(0.76f, 0.024f), new Vector2(0.98f, 0.152f), MubiTheme.BtnSapphire, () =>
            {
                Close();
                var petUi = DragonHeraPetUI.Instance ?? FindObjectOfType<DragonHeraPetUI>();
                if (petUi == null) { var g = new GameObject("DragonHeraPetUI_Host"); DontDestroyOnLoad(g); petUi = g.AddComponent<DragonHeraPetUI>(); }
                petUi.Open(null, 0);
            }, 11);

            RefreshBalancesAndCards();
        }

        private void SelectCurrency(string cur)
        {
            _selectedCurrency = cur;
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            RefreshBalancesAndCards();
        }

        private void RefreshBalancesAndCards()
        {
            if (_btnNgocBg != null) _btnNgocBg.color = _selectedCurrency == "ngoc" ? MubiTheme.BtnSapphire : MubiTheme.BtnSlate;
            if (_btnVangBg != null) _btnVangBg.color = _selectedCurrency == "vang" ? MubiTheme.BtnGold : MubiTheme.BtnSlate;
            if (_btnCoinBg != null) _btnCoinBg.color = _selectedCurrency == "coin" ? MubiTheme.BtnPurple : MubiTheme.BtnSlate;
            if (_btnGoldBarBg != null) _btnGoldBarBg.color = _selectedCurrency == "gold_bar" ? new Color(0.84f, 0.46f, 0.08f, 1f) : MubiTheme.BtnSlate;

            int ngoc = GetNgocBalance();
            long vang = GetVangBalance();
            int coin = GetCoinBalance();
            int gb = GetGoldBarBalance();
            int ownedCnt = PokePetProgressStore.GetOwnedCount();

            if (_balanceText != null)
                _balanceText.text = $"Ngọc: <color=#55EEFF>{ngoc:N0}</color>  •  Vàng: <color=#FFD700>{FormatCompactNumber(vang)}</color>  •  Coin: <color=#EE99FF>{coin:N0}</color>  •  TV: <color=#FFAA44>{gb:N0}</color>  •  Sở hữu: <color=#66FFAA>{ownedCnt}/{DragonHeraPetUI.Roster.Length}</color>";

            if (_statsText != null)
                _statsText.text = $"Sở hữu: <color=#66FFAA>{ownedCnt}/{DragonHeraPetUI.Roster.Length}</color>  |  Bá Chủ: {PokePetProgressStore.ShardsBaChu}/{PokePetProgressStore.ReqBaChuLive}\nCH: {PokePetProgressStore.ShardsCongHuong}/{PokePetProgressStore.ReqCongHuongLive}  |  Dynamax: {PokePetProgressStore.ShardsDynamax}/{PokePetProgressStore.ReqDynamaxLive}";

            if (_leftEggContent == null) return;
            for (int c = _leftEggContent.childCount - 1; c >= 0; c--)
                Destroy(_leftEggContent.GetChild(c).gameObject);

            var tiers = GetActiveEggTiers();
            for (int i = 0; i < tiers.Length; i++)
            {
                if (tiers[i] == null || !tiers[i].enabled) continue;
                BuildEggTierCard(_leftEggContent, i, tiers[i]);
            }
        }

        private bool IsCurrencyAllowed(LiveEggTierCfg cfg, string cur)
        {
            if (cfg == null) return false;
            if (cur == "ngoc") return cfg.allowNgoc;
            if (cur == "vang") return cfg.allowVang;
            if (cur == "coin") return cfg.allowCoin;
            return cfg.allowGoldBar;
        }

        private long GetEggCost(LiveEggTierCfg cfg, string cur, bool tenPull)
        {
            if (cur == "ngoc")
            {
                int v = tenPull
                    ? (cfg.costNgoc10 > 0 ? cfg.costNgoc10 : cfg.costDiamond10)
                    : (cfg.costNgoc > 0 ? cfg.costNgoc : cfg.costDiamond);
                return System.Math.Max(1L, v);
            }
            if (cur == "vang")
            {
                long v = tenPull ? cfg.costVang10 : cfg.costVang;
                return System.Math.Max(1L, v > 0 ? v : (tenPull ? 45000000L : 5000000L));
            }
            if (cur == "coin")
            {
                int v = tenPull ? cfg.costCoin10 : cfg.costCoin;
                return System.Math.Max(1L, v > 0 ? v : (tenPull ? 9000 : 1000));
            }
            int gb = tenPull ? cfg.costGoldBar10 : cfg.costGoldBar;
            return System.Math.Max(1L, gb);
        }

        private static string GetCurrencyUnit(string cur)
        {
            if (cur == "ngoc") return "Ngọc";
            if (cur == "vang") return "Vàng";
            if (cur == "coin") return "Coin";
            return "TV";
        }

        private static Color GetCurrencyBtnColor(string cur)
        {
            if (cur == "ngoc") return MubiTheme.BtnSapphire;
            if (cur == "vang") return MubiTheme.BtnGold;
            if (cur == "coin") return MubiTheme.BtnPurple;
            return new Color(0.84f, 0.46f, 0.08f, 1f);
        }

        void BuildEggTierCard(Transform parent, int tierIdx, LiveEggTierCfg cfg)
        {
            Color glow = TierColors[tierIdx % TierColors.Length];
            var card = new GameObject("EggCard_" + tierIdx, typeof(RectTransform), typeof(Image));
            card.transform.SetParent(parent, false);
            var img = card.GetComponent<Image>();
            img.sprite = MubiTheme.RoundedSprite; img.type = Image.Type.Sliced;
            img.color = MubiTheme.CardBg;
            var ol = card.AddComponent<Outline>();
            ol.effectColor = new Color(glow.r, glow.g, glow.b, 0.72f);
            ol.effectDistance = new Vector2(1.4f, -1.4f);
            var le = card.AddComponent<LayoutElement>();
            le.preferredHeight = 96f; le.minHeight = 96f;

            var iconBox = Box(card.transform, new Vector2(0.018f, 0.10f), new Vector2(0.155f, 0.90f), new Color(0.02f, 0.08f, 0.18f, 0.72f), Color.clear, 0f);
            AddIconChild(iconBox.transform, PokeUiIconHelper.GetIconTexture(null, "egg", glow), new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));

            var t = Label(card.transform, cfg.title, 12, FontStyle.Bold, glow, TextAnchor.MiddleLeft);
            SetAnchor(t.rectTransform, new Vector2(0.17f, 0.64f), new Vector2(0.66f, 0.96f));

            string rateSummary = BuildPoolOrRateText(cfg);
            var rLbl = Label(card.transform, rateSummary, 9, FontStyle.Bold, new Color(0.94f, 0.98f, 1f), TextAnchor.MiddleLeft);
            SetAnchor(rLbl.rectTransform, new Vector2(0.17f, 0.06f), new Vector2(0.66f, 0.65f));

            bool allowed = IsCurrencyAllowed(cfg, _selectedCurrency);
            long cost1 = GetEggCost(cfg, _selectedCurrency, false);
            long cost10 = GetEggCost(cfg, _selectedCurrency, true);
            string unit = GetCurrencyUnit(_selectedCurrency);
            int capturedIdx = tierIdx;

            if (!allowed)
            {
                var hints = new List<string>();
                if (cfg.allowNgoc) hints.Add("Ngọc");
                if (cfg.allowVang) hints.Add("Vàng");
                if (cfg.allowCoin) hints.Add("Coin");
                if (cfg.allowGoldBar) hints.Add("TV");
                string hintStr = hints.Count > 0 ? string.Join("/", hints) : "Admin tắt";
                MakeActionBtn(card.transform, $"CHỈ NHẬN:\n{hintStr}", new Vector2(0.675f, 0.16f), new Vector2(0.982f, 0.84f),
                    MubiTheme.BtnSlate, () =>
                    {
                        if (cfg.allowCoin) SelectCurrency("coin");
                        else if (cfg.allowNgoc) SelectCurrency("ngoc");
                        else if (cfg.allowVang) SelectCurrency("vang");
                        else if (cfg.allowGoldBar) SelectCurrency("gold_bar");
                    }, 9);
            }
            else
            {
                MakeActionBtn(card.transform, $"QUAY x1\n{FormatCompactNumber(cost1)} {unit}", new Vector2(0.675f, 0.52f), new Vector2(0.982f, 0.93f),
                    GetCurrencyBtnColor(_selectedCurrency),
                    () => TryStartHatch(capturedIdx, 1, cost1), 10);

                MakeActionBtn(card.transform, $"QUAY x10\n{FormatCompactNumber(cost10)} {unit}", new Vector2(0.675f, 0.07f), new Vector2(0.982f, 0.48f),
                    MubiTheme.BtnEmerald,
                    () => TryStartHatch(capturedIdx, 10, cost10), 10);
            }
        }

        private static string BuildPoolOrRateText(LiveEggTierCfg c)
        {
            if (c.petPool != null && c.petPool.Length > 0)
            {
                var names = new List<string>();
                for (int i = 0; i < c.petPool.Length && names.Count < 3; i++)
                {
                    string slug = c.petPool[i]?.slug;
                    if (string.IsNullOrEmpty(slug)) continue;
                    string found = slug;
                    for (int r = 0; r < DragonHeraPetUI.Roster.Length; r++)
                        if (string.Equals(DragonHeraPetUI.Roster[r].slug, slug, StringComparison.OrdinalIgnoreCase))
                        { found = DragonHeraPetUI.Roster[r].name; break; }
                    names.Add(found);
                }
                string extra = c.petPool.Length > 3 ? $" +{c.petPool.Length - 3} loài" : "";
                return $"<color=#66FFAA>🎯 Pool Riêng ({c.petPool.Length} Pet):</color> {string.Join(", ", names)}{extra}";
            }

            var parts = new List<string>();
            if (c.rateThanThoai > 0.01f) parts.Add($"<color=#FFE044>Thần {c.rateThanThoai:0.#}%</color>");
            if (c.rateCucDai > 0.01f) parts.Add($"<color=#55EEFF>CựcĐại {c.rateCucDai:0.#}%</color>");
            if (c.rateCongHuong > 0.01f) parts.Add($"<color=#FF77CC>CH {c.rateCongHuong:0.#}%</color>");
            if (c.rateBaChu > 0.01f) parts.Add($"<color=#BB88FF>BC {c.rateBaChu:0.#}%</color>");
            if (c.rateSsr > 0.01f) parts.Add($"SSR {c.rateSsr:0.#}%");
            if (c.rateHiem > 0.01f) parts.Add($"Hiếm {c.rateHiem:0.#}%");
            if (c.rateThuong > 0.01f) parts.Add($"Thường {c.rateThuong:0.#}%");
            return string.Join(" • ", parts);
        }

        private void TryStartHatch(int tierIdx, int count, long cost)
        {
            if (_isHatching) return;
            var tiers = GetActiveEggTiers();
            var cfg = tiers[Mathf.Clamp(tierIdx, 0, tiers.Length - 1)];
            string cur = _selectedCurrency;
            string unitName = GetCurrencyUnit(cur);

            long avail = cur == "ngoc" ? GetNgocBalance()
                       : cur == "vang" ? GetVangBalance()
                       : cur == "coin" ? GetCoinBalance()
                       : GetGoldBarBalance();
            if (avail < cost)
            {
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                _resultHeaderText.text = $"<color=#FF6666>KHÔNG ĐỦ {unitName.ToUpper()}! Cần {FormatCompactNumber(cost)} (hiện có {FormatCompactNumber(avail)}).</color>";
                return;
            }

            _isHatching = true;
            _resultHeaderText.text = $"Đang trừ {FormatCompactNumber(cost)} {unitName} và quay x{count} {cfg.title}...";

            PokeLiveConfigManager.Ensure().RequestEggHatch(tierIdx, count, cur, cost, (ok, msg, resp) =>
            {
                _isHatching = false;
                if (!ok)
                {
                    MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    _resultHeaderText.text = "<color=#FF6666>" + msg + "</color>";
                    RefreshBalancesAndCards();
                    return;
                }

                // Sync NRO local HUD balance immediately
                try
                {
                    var ch = Char.myCharz();
                    if (ch != null)
                    {
                        if (cur == "ngoc" && ch.luong >= cost) ch.luong -= (int)cost;
                        else if (cur == "vang" && ch.xu >= cost) ch.xu -= cost;
                    }
                }
                catch { }

                ExecuteHatchRolls(tierIdx, cfg, count, cost, unitName);
            });
        }

        private void ExecuteHatchRolls(int tierIdx, LiveEggTierCfg cfg, int count, long cost, string unitName)
        {
            for (int i = _resultGrid.childCount - 1; i >= 0; i--)
                Destroy(_resultGrid.GetChild(i).gameObject);

            float eMul = PokeLiveConfigManager.Current?.progression != null
                ? Mathf.Max(0.1f, PokeLiveConfigManager.Current.progression.eggRewardMult)
                : 1f;

            var frameCache = new Dictionary<string, Sprite>();
            int mythicCount = 0;
            int newUnlockCount = 0;

            for (int i = 0; i < count; i++)
            {
                int rosterIdx = RollPokemonFromEgg(cfg);
                var pet = DragonHeraPetUI.Roster[rosterIdx];

                bool isNew = PokePetProgressStore.UnlockPokemon(pet.slug, pet.tierLabel, out string unlockNote);
                if (isNew) newUnlockCount++;

                _lastHatchedRosterIdx = rosterIdx;
                _lastHatchedSlug = pet.slug;
                _lastHatchedName = pet.name;

                int bonusExp = Mathf.RoundToInt((3 + tierIdx * 3) * eMul);
                PokePetProgressStore.ExpStones += bonusExp;
                PokePetProgressStore.Berries += 2;
                if (pet.tierLabel == "THẦN THOẠI" || pet.tierLabel == "CỰC ĐẠI")
                {
                    mythicCount++;
                    PokePetProgressStore.ShardsDynamax += Mathf.RoundToInt((25 + tierIdx * 12) * eMul);
                }
                else if (pet.tierLabel == "CỘNG HƯỞNG")
                    PokePetProgressStore.ShardsCongHuong += Mathf.RoundToInt((18 + tierIdx * 8) * eMul);
                else if (pet.tierLabel == "BÁ CHỦ")
                    PokePetProgressStore.ShardsBaChu += Mathf.RoundToInt((15 + tierIdx * 6) * eMul);

                var tile = Box(_resultGrid, Vector2.zero, Vector2.one, MubiTheme.CardBg, isNew ? MubiTheme.Gold : Color.clear, isNew ? 1.5f : 0f);
                string fRes = GetTierFrameRes(pet.tierLabel);
                if (!frameCache.TryGetValue(fRes, out var fSp))
                {
                    fSp = LoadPdxSprite(fRes);
                    frameCache[fRes] = fSp;
                }
                if (fSp != null)
                {
                    var frm = new GameObject("Frame", typeof(RectTransform), typeof(Image));
                    frm.transform.SetParent(tile.transform, false);
                    var fi = frm.GetComponent<Image>();
                    fi.sprite = fSp; fi.color = Color.white; fi.raycastTarget = false;
                    SetAnchor(fi.rectTransform, new Vector2(0.06f, 0.27f), new Vector2(0.94f, 0.85f));
                }

                var bStrip = Box(tile.transform, new Vector2(0.04f, 0.85f), new Vector2(0.96f, 0.98f),
                    isNew ? new Color(0.55f, 0.36f, 0.04f, 0.95f) : new Color(0.03f, 0.08f, 0.18f, 0.90f), Color.clear, 0f);
                Label(bStrip.transform, isNew ? $"★ MỚI • {pet.tierLabel}" : $"TRÙNG • {pet.tierLabel}", 7, FontStyle.Bold, isNew ? Color.yellow : pet.tierColor, TextAnchor.MiddleCenter);

                AddIconChild(tile.transform, DragonHeraPetUI.LoadPetPortrait(pet), new Vector2(0.14f, 0.30f), new Vector2(0.86f, 0.82f));

                string subLine = isNew ? $"<color=#66FFAA>ĐÃ MỞ KHÓA!</color>" : $"<color=#FFD700>+Mảnh & {bonusExp} EXP</color>";
                var nTxt = Label(tile.transform, $"{pet.name}\n{subLine}", 8, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(nTxt.rectTransform, new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.28f));
            }

            string hi = newUnlockCount > 0 ? $" • MỞ KHÓA {newUnlockCount} PET MỚI!" : " • ĐỔI MẢNH TIẾN HOÁ!";
            _resultHeaderText.text = $"ĐÃ TRỪ {FormatCompactNumber(cost)} {unitName.ToUpper()} — QUAY x{count} {cfg.title.ToUpper()}{hi}";
            RefreshBalancesAndCards();

            Color glow = TierColors[tierIdx % TierColors.Length];
            MubiMusicManager.Instance?.PlaySFX(newUnlockCount > 0 || mythicCount > 0 || tierIdx >= 3 ? "sfx_evolve" : "sfx_claim");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("egg_" + cfg.itemId, new Vector2(0.72f, 0.50f), glow);
        }

        private static int RollPokemonFromEgg(LiveEggTierCfg cfg)
        {
            var roster = DragonHeraPetUI.Roster;
            // Priority 1: Admin Custom Pet Pool (weighted exact species list!)
            if (cfg != null && cfg.petPool != null && cfg.petPool.Length > 0)
            {
                var validIdx = new List<int>();
                var validW = new List<float>();
                float sumW = 0f;
                for (int i = 0; i < cfg.petPool.Length; i++)
                {
                    var entry = cfg.petPool[i];
                    if (entry == null || string.IsNullOrEmpty(entry.slug)) continue;
                    float w = Mathf.Max(0.01f, entry.weight);
                    for (int r = 0; r < roster.Length; r++)
                    {
                        if (string.Equals(roster[r].slug, entry.slug, StringComparison.OrdinalIgnoreCase))
                        {
                            validIdx.Add(r);
                            validW.Add(w);
                            sumW += w;
                            break;
                        }
                    }
                }
                if (validIdx.Count > 0 && sumW > 0f)
                {
                    float roll = UnityEngine.Random.Range(0f, sumW);
                    for (int i = 0; i < validIdx.Count; i++)
                    {
                        roll -= validW[i];
                        if (roll <= 0f) return validIdx[i];
                    }
                    return validIdx[validIdx.Count - 1];
                }
            }

            // Priority 2: Standard 7-Tier Rarity Rates across all 106 Pokémon
            string rolledTier = RollTierFromRates(cfg);
            return PickRandomPokemonOfTier(rolledTier);
        }

        private static string RollTierFromRates(LiveEggTierCfg c)
        {
            if (c == null) return "SSR";
            float w1 = Mathf.Max(0f, c.rateThuong);
            float w2 = Mathf.Max(0f, c.rateHiem);
            float w3 = Mathf.Max(0f, c.rateSsr);
            float w4 = Mathf.Max(0f, c.rateBaChu);
            float w5 = Mathf.Max(0f, c.rateCongHuong);
            float w6 = Mathf.Max(0f, c.rateCucDai);
            float w7 = Mathf.Max(0f, c.rateThanThoai);
            float total = w1 + w2 + w3 + w4 + w5 + w6 + w7;
            if (total <= 0.001f) return "SSR";

            float roll = UnityEngine.Random.Range(0f, total);
            if ((roll -= w7) < 0f) return "THẦN THOẠI";
            if ((roll -= w6) < 0f) return "CỰC ĐẠI";
            if ((roll -= w5) < 0f) return "CỘNG HƯỞNG";
            if ((roll -= w4) < 0f) return "BÁ CHỦ";
            if ((roll -= w3) < 0f) return "SSR";
            if ((roll -= w2) < 0f) return "HIẾM";
            return "THƯỜNG";
        }

        private static int PickRandomPokemonOfTier(string targetTier)
        {
            var matches = new List<int>();
            var roster = DragonHeraPetUI.Roster;
            for (int i = 0; i < roster.Length; i++)
            {
                if (roster[i].tierLabel == targetTier)
                    matches.Add(i);
            }
            if (matches.Count > 0)
                return matches[UnityEngine.Random.Range(0, matches.Count)];
            return UnityEngine.Random.Range(0, roster.Length);
        }

        static GameObject MakeActionBtn(Transform parent, string label, Vector2 min, Vector2 max, Color bg, UnityEngine.Events.UnityAction onClick, int fontSize = 12)
        {
            var go = new GameObject("ChestBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = MubiTheme.GlossySprite;
            img.type = Image.Type.Sliced;
            img.color = bg;
            SetAnchor(img.rectTransform, min, max);
            go.GetComponent<Button>().onClick.AddListener(onClick);
            Label(go.transform, label, fontSize, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            return go;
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
            var go = new GameObject("ChestBox"); go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = MubiTheme.RoundedSprite;
            img.type = Image.Type.Sliced;
            img.color = bg;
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
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al; t.raycastTarget = false;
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
