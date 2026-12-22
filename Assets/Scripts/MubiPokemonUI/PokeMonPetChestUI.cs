using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Rương Pet (Pet Chest / Test Opener) — Built for instant testing of the locked 16-Pet Roster & Stickers:
    /// 1) Rương Pet Dạng Thường (mở ra 16 dòng Pet ở Dạng Thường / Mảnh Ghép)
    /// 2) Rương Sticker Bá Chủ (ID 3960 — nâng cấp Zacian Vua Kiếm, Zamazenta Vua Khiên, Hoopa...)
    /// 3) Rương Thần Thoại & Sáng Thế (Cộng Hưởng 3961, Phiến Sáng Thế Arceus 3917, Đá Mega Đệ Tử 3950-3953)
    /// </summary>
    public class PokeMonPetChestUI : MonoBehaviour
    {
        public static PokeMonPetChestUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private Canvas _canvas;
        private GameObject _root;
        private Text _resultHeaderText;
        private Transform _resultGrid;
        private Text _statsText;

        private int _totalOpened = 0;
        private int _shardBaChu = 0;
        private int _shardCongHuong = 0;
        private int _phienSangThe = 0;
        private readonly HashSet<string> _unlockedPets = new HashSet<string>();

        private static readonly (string id, string name, string rarity, Color col)[] PetPool16 = {
            ("arceus_sang_the",   "Arceus Sáng Thế (Dạng Thường)", "THẦN THOẠI", new Color(1.00f, 0.88f, 0.25f)),
            ("zacian",            "Zacian (Dạng Thường)",           "SSR",        new Color(0.25f, 0.85f, 1.00f)),
            ("zamazenta",         "Zamazenta (Dạng Thường)",        "SSR",        new Color(1.00f, 0.35f, 0.45f)),
            ("hoopa",             "Hoopa (Dạng Thường)",            "SSR",        new Color(0.82f, 0.38f, 1.00f)),
            ("dialga",            "Dialga (Dạng Thường)",           "SSR",        new Color(0.32f, 0.65f, 1.00f)),
            ("palkia",            "Palkia (Dạng Thường)",           "SSR",        new Color(0.95f, 0.45f, 0.88f)),
            ("giratina",          "Giratina (Dạng Thường)",         "SSR",        new Color(0.62f, 0.35f, 0.85f)),
            ("lugia",             "Lugia (Dạng Thường)",            "SR+",        new Color(0.55f, 0.88f, 1.00f)),
            ("raikou",            "Raikou (Dạng Thường)",           "SR+",        new Color(1.00f, 0.82f, 0.20f)),
            ("zeraora",           "Zeraora (Dạng Thường)",          "SSR",        new Color(1.00f, 0.90f, 0.28f)),
            ("tapu_koko",         "Tapu Koko (Dạng Thường)",        "SR+",        new Color(1.00f, 0.72f, 0.22f)),
            ("ultra_sun_necro",   "Ultra Sun Necrozma",             "THẦN THOẠI", new Color(1.00f, 0.62f, 0.18f)),
            ("ultra_moon_necro",  "Ultra Moon Necrozma",            "THẦN THOẠI", new Color(0.38f, 0.58f, 1.00f)),
            ("ultra_necrozma",    "Ultra Necrozma",                 "THẦN THOẠI", new Color(1.00f, 0.94f, 0.42f)),
            ("unova_kyurem",      "Unova Kyurem",                   "THẦN THOẠI", new Color(0.30f, 0.92f, 0.98f)),
            ("black_kyurem",      "Black Kyurem",                   "SSR",        new Color(0.38f, 0.72f, 0.98f)),
        };

        private static readonly Color SkyOuter = new Color(0.28f, 0.78f, 0.96f, 0.98f);
        private static readonly Color SkyInner = new Color(0.08f, 0.36f, 0.62f, 0.96f);
        private static readonly Color NavyBorder = new Color(0.05f, 0.20f, 0.40f, 1.00f);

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
            if (Instance == null)
            {
                var go = new GameObject("PokeMonPetChestUI");
                Instance = go.AddComponent<PokeMonPetChestUI>();
            }
            try { MubiCommandBridge.CloseLegacyNroPanel(); } catch { }
            Instance._root.SetActive(true);
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
        }

        public static void Close()
        {
            if (Instance != null && Instance._root != null)
            {
                Instance._root.SetActive(false);
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
            }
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
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("PetChestOverlay");
            _root.transform.SetParent(cgo.transform, false);
            var dim = _root.AddComponent<Image>(); dim.color = new Color(0.02f, 0.05f, 0.14f, 0.80f);
            Stretch(dim.rectTransform);

            // Outer Sky-Blue Glossy Frame (Dragon Hera theme)
            var win = Box(_root.transform, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), SkyOuter, NavyBorder, 3f);

            // Header Banner
            var hdr = Box(win.transform, new Vector2(0.18f, 0.91f), new Vector2(0.82f, 1.03f), new Color(1f, 0.55f, 0.12f), NavyBorder, 2f);
            Label(hdr.transform, "RƯƠNG PET & STICKER POKEMON (TEST NHANH)", 21, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // Close X
            var closeGo = Box(win.transform, new Vector2(0.935f, 0.915f), new Vector2(0.992f, 1.025f), new Color(0.94f, 0.24f, 0.24f), Color.white, 2f);
            closeGo.AddComponent<Button>().onClick.AddListener(Close);
            Label(closeGo.transform, "X", 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // Left: 3 Chest Cards
            var left = Box(win.transform, new Vector2(0.02f, 0.04f), new Vector2(0.41f, 0.88f), SkyInner, NavyBorder, 2f);
            BuildChestCard(left.transform, 0,
                "RƯƠNG PET DẠNG THƯỜNG",
                "Rơi ngẫu nhiên 16 dòng Pet gốc (Zacian, Zamazenta, Hoopa, Dialga, Palkia, Arceus...)",
                new Color(0.16f, 0.65f, 0.95f), 0);
            BuildChestCard(left.transform, 1,
                "RƯƠNG STICKER BÁ CHỦ (3960)",
                "Rơi Mảnh Sticker Bá Chủ để nâng Zacian → Vua Kiếm, Zamazenta → Vua Khiên, Hoopa...",
                new Color(0.95f, 0.52f, 0.12f), 1);
            BuildChestCard(left.transform, 2,
                "RƯƠNG THẦN THOẠI & SÁNG THẾ",
                "Rơi Sticker Cộng Hưởng (3961), Phiến Sáng Thế (3917) & Đá Mega Đệ Tử (3950-3953)",
                new Color(0.68f, 0.24f, 0.92f), 2);

            // Right: Result Showcase Grid + Live Inventory Stats
            var right = Box(win.transform, new Vector2(0.43f, 0.04f), new Vector2(0.98f, 0.88f), SkyInner, NavyBorder, 2f);

            var resHdr = Box(right.transform, new Vector2(0.03f, 0.88f), new Vector2(0.97f, 0.97f), new Color(0.04f, 0.20f, 0.38f), Color.cyan, 1.5f);
            _resultHeaderText = Label(resHdr.transform, "Bấm MỞ x1 hoặc MỞ x10 ở bên trái để mở Rương Pet!", 16, FontStyle.Bold, new Color(1f, 0.92f, 0.42f), TextAnchor.MiddleCenter);

            var gridHost = Box(right.transform, new Vector2(0.03f, 0.18f), new Vector2(0.97f, 0.85f), new Color(0.04f, 0.18f, 0.34f, 0.96f), NavyBorder, 2f);
            var grid = gridHost.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(124, 108);
            grid.spacing = new Vector2(8, 8);
            grid.padding = new RectOffset(10, 10, 10, 10);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            _resultGrid = gridHost.transform;

            // Bottom Stats + Shortcut to Pet 3D
            var foot = Box(right.transform, new Vector2(0.03f, 0.03f), new Vector2(0.70f, 0.15f), new Color(0.95f, 0.98f, 1f), NavyBorder, 2f);
            _statsText = Label(foot.transform, "Đã mở: 0 rương  |  Pet mở khoá: 0/16  |  Bá Chủ: 0  |  Cộng Hưởng: 0  |  Phiến: 0",
                12, FontStyle.Bold, new Color(0.06f, 0.22f, 0.42f), TextAnchor.MiddleCenter);

            var openPetBtn = Box(right.transform, new Vector2(0.72f, 0.03f), new Vector2(0.97f, 0.15f), new Color(0.14f, 0.72f, 0.36f), Color.white, 2f);
            openPetBtn.AddComponent<Button>().onClick.AddListener(() => {
                Close();
                var petUi = FindObjectOfType<DragonHeraPetUI>();
                if (petUi == null) petUi = gameObject.AddComponent<DragonHeraPetUI>();
                petUi.Open(_canvas.transform);
            });
            Label(openPetBtn.transform, "XEM PET 3D", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        }

        void BuildChestCard(Transform parent, int row, string title, string desc, Color theme, int chestType)
        {
            float y1 = 0.96f - row * 0.32f;
            float y0 = y1 - 0.29f;
            var card = Box(parent, new Vector2(0.03f, y0), new Vector2(0.97f, y1), new Color(0.06f, 0.22f, 0.40f), theme, 2f);

            var t = Label(card.transform, title, 15, FontStyle.Bold, new Color(1f, 0.93f, 0.42f), TextAnchor.UpperLeft);
            SetAnchor(t.rectTransform, new Vector2(0.04f, 0.70f), new Vector2(0.96f, 0.94f));

            var d = Label(card.transform, desc, 12, FontStyle.Normal, Color.white, TextAnchor.UpperLeft);
            SetAnchor(d.rectTransform, new Vector2(0.04f, 0.36f), new Vector2(0.96f, 0.70f));

            var b1 = Box(card.transform, new Vector2(0.04f, 0.07f), new Vector2(0.47f, 0.32f), theme, Color.white, 1.5f);
            b1.AddComponent<Button>().onClick.AddListener(() => OpenChest(chestType, 1));
            Label(b1.transform, "MỞ x1", 14, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            var b10 = Box(card.transform, new Vector2(0.53f, 0.07f), new Vector2(0.96f, 0.32f), new Color(1f, 0.62f, 0.08f), Color.white, 1.5f);
            b10.AddComponent<Button>().onClick.AddListener(() => OpenChest(chestType, 10));
            Label(b10.transform, "MỞ x10", 14, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        }

        void OpenChest(int chestType, int count)
        {
            for (int i = _resultGrid.childCount - 1; i >= 0; i--)
                Destroy(_resultGrid.GetChild(i).gameObject);

            _totalOpened += count;
            for (int i = 0; i < count; i++)
            {
                string label; string badge; Color col;
                if (chestType == 0)
                {
                    var p = PetPool16[UnityEngine.Random.Range(0, PetPool16.Length)];
                    _unlockedPets.Add(p.id);
                    label = p.name;
                    badge = p.rarity;
                    col = p.col;
                }
                else if (chestType == 1)
                {
                    int qty = UnityEngine.Random.Range(5, 16);
                    _shardBaChu += qty;
                    label = $"Mảnh Sticker\nBá Chủ x{qty}\n(ID 3960)";
                    badge = "BÁ CHỦ";
                    col = new Color(1f, 0.58f, 0.14f);
                }
                else
                {
                    float r = UnityEngine.Random.value;
                    if (r < 0.45f)
                    {
                        int qty = UnityEngine.Random.Range(5, 12);
                        _shardCongHuong += qty;
                        label = $"Mảnh Sticker\nCộng Hưởng x{qty}\n(ID 3961)";
                        badge = "CỘNG HƯỞNG";
                        col = new Color(0.82f, 0.38f, 1f);
                    }
                    else if (r < 0.72f)
                    {
                        _phienSangThe += 1;
                        label = "Phiến Sáng Thế\nArceus x1\n(ID 3917)";
                        badge = "SIÊU HIẾM";
                        col = new Color(1f, 0.90f, 0.25f);
                    }
                    else
                    {
                        int megaId = UnityEngine.Random.Range(3950, 3954);
                        string megaName = megaId == 3950 ? "Đá Mega Thủy" : megaId == 3951 ? "Đá Mega Hỏa" : megaId == 3952 ? "Đá Mega Thảo" : "Lõi Zygarde";
                        label = $"{megaName}\nx1\n(ID {megaId})";
                        badge = "ĐỆ TỬ MEGA";
                        col = new Color(0.22f, 0.90f, 0.78f);
                    }
                }

                var tile = Box(_resultGrid, Vector2.zero, Vector2.one, new Color(0.08f, 0.24f, 0.46f), col, 2.2f);
                var bTxt = Label(tile.transform, badge, 10, FontStyle.Bold, col, TextAnchor.UpperCenter);
                SetAnchor(bTxt.rectTransform, new Vector2(0.04f, 0.74f), new Vector2(0.96f, 0.96f));
                var nTxt = Label(tile.transform, label, 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(nTxt.rectTransform, new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.74f));
            }

            _resultHeaderText.text = $"ĐÃ MỞ THÀNH CÔNG x{count} RƯƠNG! (Gửi lệnh đồng bộ server)";
            _statsText.text = $"Đã mở: {_totalOpened} rương  |  Pet mở khoá: {_unlockedPets.Count}/16  |  Bá Chủ: {_shardBaChu}  |  Cộng Hưởng: {_shardCongHuong}  |  Phiến: {_phienSangThe}";

            MubiMusicManager.Instance?.PlaySFX(chestType == 2 ? "sfx_evolve" : "sfx_claim");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("chest_" + chestType, new Vector2(0.68f, 0.50f), new Color(1f, 0.88f, 0.30f));
            try { MubiCommandBridge.SendCommand($"pet_chest_open:{chestType}:{count}"); } catch { }
        }

        static GameObject Box(Transform parent, Vector2 aMin, Vector2 aMax, Color bg, Color border, float thick)
        {
            var go = new GameObject("ChestBox"); go.transform.SetParent(parent, false);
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
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al;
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
