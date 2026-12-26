using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Rương Trứng & Ấp Pet Pokémon 3D (5 Bậc 3950..3954):
    /// - Yêu cầu tiêu hao THỎI VÀNG (ID 457 / tài khoản) HOẶC KIM CƯƠNG (Ngọc xanh/hồng) để ấp!
    /// - Giá Thỏi Vàng, giá Kim Cương và TỈ LỆ RA PET (%) theo từng bậc hiếm được đồng bộ LIVE
    ///   từ Web Admin Panel (http://103.82.135.229:8088) — chỉnh sửa trực tiếp không cần build lại APK!
    /// - Quay ra toàn bộ 106 loài Pokémon 3D thật (DragonHeraPetUI.Roster) kèm khung phẩm chất & chân dung 100% thật!
    /// - Hỗ trợ nút Dắt Theo 3D ngay lập tức sau khi ấp nở Pet hiếm!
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
        private Transform _leftEggHost;
        private Image _btnGoldBg;
        private Image _btnDiamondBg;

        private bool _useDiamond = false;
        private bool _isHatching = false;
        private int _lastHatchedRosterIdx = 0;
        private string _lastHatchedSlug = "arceus_st";
        private string _lastHatchedName = "Arceus Sáng Thế";

        private static readonly Color[] TierColors =
        {
            new Color(0.68f, 0.80f, 0.92f, 1f), // 3950 Thường
            new Color(0.22f, 0.80f, 1.00f, 1f), // 3951 Hiếm
            new Color(0.76f, 0.36f, 1.00f, 1f), // 3952 Sử Thi
            new Color(1.00f, 0.56f, 0.12f, 1f), // 3953 Huyền Thoại
            new Color(1.00f, 0.86f, 0.22f, 1f)  // 3954 Thần Thoại
        };

        private static readonly LiveEggTierCfg[] DefaultEggTiers =
        {
            new LiveEggTierCfg {
                itemId = 3950, title = "Trứng Thường (3950)", desc = "Khởi đầu • Dễ ra Pet Thường / Hiếm / SSR",
                costGoldBar = 1, costGoldBar10 = 9, costDiamond = 50, costDiamond10 = 450,
                rateThuong = 38f, rateHiem = 36f, rateSsr = 18f, rateBaChu = 6f, rateCongHuong = 1.5f, rateCucDai = 0.4f, rateThanThoai = 0.1f
            },
            new LiveEggTierCfg {
                itemId = 3951, title = "Trứng Hiếm (3951)", desc = "Tăng mạnh tỉ lệ SSR & Pet Bá Chủ",
                costGoldBar = 3, costGoldBar10 = 27, costDiamond = 150, costDiamond10 = 1350,
                rateThuong = 12f, rateHiem = 34f, rateSsr = 30f, rateBaChu = 16f, rateCongHuong = 6f, rateCucDai = 1.5f, rateThanThoai = 0.5f
            },
            new LiveEggTierCfg {
                itemId = 3952, title = "Trứng Sử Thi (3952)", desc = "Chuyên săn Bá Chủ & Cộng Hưởng 3D",
                costGoldBar = 8, costGoldBar10 = 72, costDiamond = 400, costDiamond10 = 3600,
                rateThuong = 0f, rateHiem = 10f, rateSsr = 30f, rateBaChu = 32f, rateCongHuong = 20f, rateCucDai = 6f, rateThanThoai = 2f
            },
            new LiveEggTierCfg {
                itemId = 3953, title = "Trứng Huyền Thoại (3953)", desc = "Tỉ lệ cao Cộng Hưởng & Cực Đại Dynamax",
                costGoldBar = 20, costGoldBar10 = 180, costDiamond = 1000, costDiamond10 = 9000,
                rateThuong = 0f, rateHiem = 0f, rateSsr = 12f, rateBaChu = 28f, rateCongHuong = 32f, rateCucDai = 20f, rateThanThoai = 8f
            },
            new LiveEggTierCfg {
                itemId = 3954, title = "Trứng Thần Thoại (3954)", desc = "Đỉnh cao • Săn Arceus, Mewtwo, Rayquaza, Primal!",
                costGoldBar = 50, costGoldBar10 = 450, costDiamond = 2500, costDiamond10 = 22500,
                rateThuong = 0f, rateHiem = 0f, rateSsr = 0f, rateBaChu = 15f, rateCongHuong = 30f, rateCucDai = 33f, rateThanThoai = 22f
            }
        };

        private static LiveEggTierCfg GetEggCfg(int idx)
        {
            var live = PokeLiveConfigManager.Current?.eggTiers;
            if (live != null && idx >= 0 && idx < live.Length && live[idx] != null)
                return live[idx];
            return DefaultEggTiers[Mathf.Clamp(idx, 0, DefaultEggTiers.Length - 1)];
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

        private static int GetLocalDiamondBalance()
        {
            int dbGem = PokeLiveConfigManager.CachedTopup != null ? Mathf.Max(0, PokeLiveConfigManager.CachedTopup.diamondBalance) : 0;
            int charGem = 0;
            try
            {
                var c = Char.myCharz();
                if (c != null) charGem = Mathf.Max(0, c.luong + c.luongKhoa);
            }
            catch { }
            return Mathf.Max(dbGem, charGem);
        }

        private static int GetTotalGoldBars(out int bagGold, out int accGold)
        {
            bagGold = PokeMonDragonHeraBagUI.CountGoldBarsInBag();
            accGold = PokeLiveConfigManager.CachedTopup != null ? Mathf.Max(0, PokeLiveConfigManager.CachedTopup.thoiVang) : 0;
            return accGold > 0 ? accGold : bagGold;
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

            // Unified Safe-Area Royal Sapphire & Gold Shell (1192x642 — identical to Pet 7-Tab & Bag!)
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

            // Clean procedural cosmic background sheen (zero third-party screenshots)
            var bgArt = new GameObject("BgArt", typeof(RectTransform), typeof(RawImage));
            bgArt.transform.SetParent(win.transform, false);
            var ra = bgArt.GetComponent<RawImage>();
            ra.texture = MubiTheme.GetCleanHologramStage(MubiTheme.Gold);
            ra.color = new Color(0.55f, 0.65f, 0.85f, 0.22f); ra.raycastTarget = false;
            Stretch(ra.rectTransform);

            // Header Banner
            var hdr = Box(win.transform, new Vector2(0.004f, 0.908f), new Vector2(0.996f, 0.994f), MubiTheme.HeaderBg, Color.clear, 0f);
            AddIconChild(hdr.transform, PokeUiIconHelper.GetIconTexture(null, "egg", MubiTheme.Gold), new Vector2(0.012f, 0.14f), new Vector2(0.048f, 0.86f));
            var hdrLbl = Label(hdr.transform, "QUAY TRỨNG GACHA POKÉMON 3D — MỞ KHÓA 106 LOÀI", 16, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleLeft);
            SetAnchor(hdrLbl.rectTransform, new Vector2(0.055f, 0f), new Vector2(0.62f, 1f));

            // Currency Selector Toggle: [THỎI VÀNG] [KIM CƯƠNG]
            var gBtn = MakeActionBtn(hdr.transform, "THỎI VÀNG", new Vector2(0.635f, 0.14f), new Vector2(0.765f, 0.86f), MubiTheme.BtnGold, () =>
            {
                _useDiamond = false;
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                RefreshBalancesAndCards();
            }, 11);
            _btnGoldBg = gBtn.GetComponent<Image>();

            var dBtn = MakeActionBtn(hdr.transform, "KIM CƯƠNG", new Vector2(0.772f, 0.14f), new Vector2(0.902f, 0.86f), MubiTheme.BtnSlate, () =>
            {
                _useDiamond = true;
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                RefreshBalancesAndCards();
            }, 11);
            _btnDiamondBg = dBtn.GetComponent<Image>();

            // Close Button
            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(hdr.transform, false);
            SetAnchor(closeGo.GetComponent<RectTransform>(), new Vector2(0.946f, 0.10f), new Vector2(0.992f, 0.90f));
            var cImg = closeGo.GetComponent<Image>();
            var cSp = LoadPdxSprite("Pokedex/UI/pdx_btn_close");
            if (cSp != null) { cImg.sprite = cSp; cImg.preserveAspect = true; cImg.color = Color.white; }
            else { cImg.sprite = MubiTheme.GlossySprite; cImg.type = Image.Type.Sliced; cImg.color = MubiTheme.BtnCrimson; Label(closeGo.transform, "✕", 18, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter); }
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // Live Balance Strip
            var balBar = Box(win.transform, new Vector2(0.012f, 0.846f), new Vector2(0.988f, 0.900f), MubiTheme.CardBg, MubiTheme.SapphireBorder, 1f);
            _balanceText = Label(balBar.transform, "Đang đồng bộ số dư Thỏi Vàng & Kim Cương...", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetAnchor(_balanceText.rectTransform, new Vector2(0.015f, 0f), new Vector2(0.84f, 1f));
            MakeActionBtn(balBar.transform, "ĐỒNG BỘ SỐ DƯ", new Vector2(0.855f, 0.10f), new Vector2(0.99f, 0.90f), MubiTheme.BtnSapphire, () =>
            {
                _resultHeaderText.text = "Đang đồng bộ Tỉ lệ & Số dư mới nhất từ VPS...";
                PokeLiveConfigManager.Ensure().RefreshNow(() =>
                {
                    PokeLiveConfigManager.Ensure().FetchPlayerTopup(_ =>
                    {
                        RefreshBalancesAndCards();
                        _resultHeaderText.text = $"Đã cập nhật Live Config v{PokeLiveConfigManager.Current.configVersion} & số dư thành công!";
                    });
                });
            }, 10);

            // Left Column: 5 Egg Tiers (3950..3954)
            var left = Box(win.transform, new Vector2(0.012f, 0.018f), new Vector2(0.464f, 0.836f), MubiTheme.PanelBg, MubiTheme.SapphireBorder, 1.2f);
            _leftEggHost = left.transform;

            // Right Column: Hatched 3D Pokémon Showcase Grid + Action Footer
            var right = Box(win.transform, new Vector2(0.474f, 0.018f), new Vector2(0.988f, 0.836f), MubiTheme.PanelBg, MubiTheme.SapphireBorder, 1.2f);

            var resHdr = Box(right.transform, new Vector2(0.02f, 0.885f), new Vector2(0.98f, 0.975f), MubiTheme.HeaderBg, MubiTheme.GoldBorder, 1.2f);
            _resultHeaderText = Label(resHdr.transform, "Quay Trứng để mở khóa Pokémon 3D! Trùng sẽ tự đổi thành Mảnh Tiến Hoá + EXP!", 11, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleCenter);

            var gridHost = Box(right.transform, new Vector2(0.02f, 0.175f), new Vector2(0.98f, 0.868f), new Color(0.02f, 0.07f, 0.16f, 0.96f), Color.clear, 0f);
            var grid = gridHost.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(110f, 128f);
            grid.spacing = new Vector2(7f, 7f);
            grid.padding = new RectOffset(9, 9, 9, 9);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            _resultGrid = gridHost.transform;

            // Bottom Stats + Action Buttons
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

        private void RefreshBalancesAndCards()
        {
            if (_btnGoldBg != null) _btnGoldBg.color = !_useDiamond ? MubiTheme.BtnGold : MubiTheme.BtnSlate;
            if (_btnDiamondBg != null) _btnDiamondBg.color = _useDiamond ? MubiTheme.BtnSapphire : MubiTheme.BtnSlate;

            int totalGold = GetTotalGoldBars(out int bagGold, out int accGold);
            int totalDiamond = GetLocalDiamondBalance();
            int ownedCnt = PokePetProgressStore.GetOwnedCount();
            string curLabel = _useDiamond ? "<color=#55EEFF>KIM CƯƠNG (NGỌC)</color>" : "<color=#FFD700>THỎI VÀNG (ID 457)</color>";

            if (_balanceText != null)
                _balanceText.text = $"Đang dùng: {curLabel}  •  Thỏi Vàng: <color=#FFD700>{totalGold:N0}</color> (TK:{accGold:N0}|Túi:{bagGold:N0})  •  Kim Cương: <color=#55EEFF>{totalDiamond:N0}</color>  •  Sở hữu: <color=#66FFAA>{ownedCnt}/{DragonHeraPetUI.Roster.Length}</color>";

            if (_statsText != null)
                _statsText.text = $"Sở hữu: <color=#66FFAA>{ownedCnt}/{DragonHeraPetUI.Roster.Length}</color>  |  Bá Chủ: {PokePetProgressStore.ShardsBaChu}/{PokePetProgressStore.ReqBaChuLive}\nCH: {PokePetProgressStore.ShardsCongHuong}/{PokePetProgressStore.ReqCongHuongLive}  |  Dynamax: {PokePetProgressStore.ShardsDynamax}/{PokePetProgressStore.ReqDynamaxLive}";

            if (_leftEggHost == null) return;
            for (int c = _leftEggHost.childCount - 1; c >= 0; c--)
                Destroy(_leftEggHost.GetChild(c).gameObject);

            for (int i = 0; i < 5; i++)
                BuildEggTierCard(_leftEggHost, i, GetEggCfg(i));
        }

        void BuildEggTierCard(Transform parent, int row, LiveEggTierCfg cfg)
        {
            Color glow = TierColors[Mathf.Clamp(row, 0, TierColors.Length - 1)];
            float step = 0.194f;
            float y1 = 0.985f - row * step;
            float y0 = y1 - 0.180f;
            var card = Box(parent, new Vector2(0.02f, y0), new Vector2(0.98f, y1), MubiTheme.CardBg, new Color(glow.r, glow.g, glow.b, 0.72f), 1.4f);

            var iconBox = Box(card.transform, new Vector2(0.018f, 0.10f), new Vector2(0.155f, 0.90f), new Color(0.02f, 0.08f, 0.18f, 0.72f), Color.clear, 0f);
            Texture2D eggTex = PokeUiIconHelper.GetIconTexture(null, "egg", glow);
            AddIconChild(iconBox.transform, eggTex, new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));

            var t = Label(card.transform, cfg.title, 12, FontStyle.Bold, glow, TextAnchor.MiddleLeft);
            SetAnchor(t.rectTransform, new Vector2(0.17f, 0.64f), new Vector2(0.66f, 0.96f));

            string rateSummary = BuildCompactRateText(cfg);
            var rLbl = Label(card.transform, rateSummary, 9, FontStyle.Bold, new Color(0.94f, 0.98f, 1f), TextAnchor.MiddleLeft);
            SetAnchor(rLbl.rectTransform, new Vector2(0.17f, 0.06f), new Vector2(0.66f, 0.65f));

            int cost1 = _useDiamond ? Mathf.Max(1, cfg.costDiamond) : Mathf.Max(1, cfg.costGoldBar);
            int cost10 = _useDiamond ? Mathf.Max(1, cfg.costDiamond10) : Mathf.Max(1, cfg.costGoldBar10);
            string unit = _useDiamond ? "KC" : "TV";

            int capturedRow = row;
            MakeActionBtn(card.transform, $"QUAY x1\n{cost1:N0} {unit}", new Vector2(0.675f, 0.52f), new Vector2(0.982f, 0.93f),
                _useDiamond ? MubiTheme.BtnSapphire : MubiTheme.BtnGold,
                () => TryStartHatch(capturedRow, 1, cost1), 10);

            MakeActionBtn(card.transform, $"QUAY x10\n{cost10:N0} {unit}", new Vector2(0.675f, 0.07f), new Vector2(0.982f, 0.48f),
                MubiTheme.BtnPurple,
                () => TryStartHatch(capturedRow, 10, cost10), 10);
        }

        private static string BuildCompactRateText(LiveEggTierCfg c)
        {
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

        private void TryStartHatch(int tierIdx, int count, int cost)
        {
            if (_isHatching) return;
            string currency = _useDiamond ? "diamond" : "gold_bar";
            string unitName = _useDiamond ? "Kim Cương" : "Thỏi Vàng (457)";
            var cfg = GetEggCfg(tierIdx);

            int avail = _useDiamond ? GetLocalDiamondBalance() : GetTotalGoldBars(out _, out _);
            if (avail < cost)
            {
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                _resultHeaderText.text = $"<color=#FF6666>KHÔNG ĐỦ {unitName.ToUpper()}! Cần {cost:N0} (hiện có {avail:N0}). Hãy nạp hoặc nhận quà!</color>";
                return;
            }

            _isHatching = true;
            _resultHeaderText.text = $"Đang trừ {cost:N0} {unitName} và quay x{count} {cfg.title}...";

            PokeLiveConfigManager.Ensure().RequestEggHatch(tierIdx, count, currency, cost, (ok, msg, remainGold, remainDiamond) =>
            {
                _isHatching = false;
                if (!ok)
                {
                    MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    _resultHeaderText.text = "<color=#FF6666>" + msg + "</color>";
                    RefreshBalancesAndCards();
                    return;
                }

                if (_useDiamond)
                {
                    try
                    {
                        var ch = Char.myCharz();
                        if (ch != null && ch.luong >= cost) ch.luong -= cost;
                    }
                    catch { }
                }

                ExecuteHatchRolls(tierIdx, cfg, count, cost, unitName);
            });
        }

        private void ExecuteHatchRolls(int tierIdx, LiveEggTierCfg cfg, int count, int cost, string unitName)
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
                string rolledTier = RollTierFromRates(cfg);
                int rosterIdx = PickRandomPokemonOfTier(rolledTier);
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

                // Tier badge pill + NEW/DUPE indicator
                var bStrip = Box(tile.transform, new Vector2(0.04f, 0.85f), new Vector2(0.96f, 0.98f),
                    isNew ? new Color(0.55f, 0.36f, 0.04f, 0.95f) : new Color(0.03f, 0.08f, 0.18f, 0.90f), Color.clear, 0f);
                Label(bStrip.transform, isNew ? $"★ MỚI • {pet.tierLabel}" : $"TRÙNG • {pet.tierLabel}", 7, FontStyle.Bold, isNew ? Color.yellow : pet.tierColor, TextAnchor.MiddleCenter);

                // Real 160x160 Portrait
                AddIconChild(tile.transform, DragonHeraPetUI.LoadPetPortrait(pet), new Vector2(0.14f, 0.30f), new Vector2(0.86f, 0.82f));

                // Name + New/Dupe reward line
                string subLine = isNew ? $"<color=#66FFAA>ĐÃ MỞ KHÓA!</color>" : $"<color=#FFD700>+Mảnh & {bonusExp} EXP</color>";
                var nTxt = Label(tile.transform, $"{pet.name}\n{subLine}", 8, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(nTxt.rectTransform, new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.28f));
            }

            string hi = newUnlockCount > 0 ? $" • MỞ KHÓA {newUnlockCount} PET MỚI!" : " • ĐỔI MẢNH TIẾN HOÁ!";
            _resultHeaderText.text = $"ĐÃ TRỪ {cost:N0} {unitName.ToUpper()} — QUAY x{count} {cfg.title.ToUpper()}{hi}";
            RefreshBalancesAndCards();

            Color glow = TierColors[Mathf.Clamp(tierIdx, 0, TierColors.Length - 1)];
            MubiMusicManager.Instance?.PlaySFX(newUnlockCount > 0 || mythicCount > 0 || tierIdx >= 3 ? "sfx_evolve" : "sfx_claim");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("egg_" + cfg.itemId, new Vector2(0.72f, 0.50f), glow);
        }

        private static string RollTierFromRates(LiveEggTierCfg c)
        {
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
