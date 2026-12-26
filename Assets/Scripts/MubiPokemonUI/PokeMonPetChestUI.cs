using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Rương Trứng & Pet Pokémon (5 Egg Tiers 3950..3954: Thường, Hiếm, Sử Thi, Huyền Thoại, Thần Thoại):
    /// - Crisp Pokémon Egg icons with glowing rarity borders for all 5 Egg tiers
    /// - Clear Pet hatch showcase grid with Pet portraits & glowing rarity frames
    /// - Icon-backed buttons: Ấp Trứng (x1 / x10), Xuất Chiến, Xem Pet 3D, Đóng X
    /// - Mutual-exclusive modal locking via PokeUiIconHelper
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
        private string _lastHatchedSlug = "arceus_st";
        private string _lastHatchedName = "Arceus Sáng Thế";
        private readonly HashSet<string> _unlockedPets = new HashSet<string>();

        private struct EggTierDef
        {
            public int itemId;
            public string title;
            public string tierLabel;
            public string desc;
            public Color glowColor;
            public string iconRes;
        }

        private static readonly EggTierDef[] EggTiers = {
            new EggTierDef { itemId = 3950, title = "Trứng Thường (3950)",      tierLabel = "THƯỜNG",      desc = "Tỉ lệ nở Pet cơ bản + Mảnh Ghép",          glowColor = new Color(0.68f, 0.78f, 0.88f, 1f), iconRes = "Pokedex/BagIcons/item_07" },
            new EggTierDef { itemId = 3951, title = "Trứng Hiếm (3951)",        tierLabel = "HIẾM",        desc = "Nở Pet Hiếm & Đá Mega Thủy/Hỏa/Thảo",      glowColor = new Color(0.20f, 0.78f, 1.00f, 1f), iconRes = "Pokedex/BagIcons/item_08" },
            new EggTierDef { itemId = 3952, title = "Trứng Sử Thi (3952)",      tierLabel = "SỬ THI",      desc = "Nở Pet SSR & Mảnh Sticker Bá Chủ (3960)",  glowColor = new Color(0.74f, 0.34f, 1.00f, 1f), iconRes = "Pokedex/BagIcons/item_09" },
            new EggTierDef { itemId = 3953, title = "Trứng Huyền Thoại (3953)", tierLabel = "HUYỀN THOẠI", desc = "Nở Pet UR + Lõi Zygarde + Sticker CH",     glowColor = new Color(1.00f, 0.58f, 0.12f, 1f), iconRes = "Pokedex/BagIcons/item_10" },
            new EggTierDef { itemId = 3954, title = "Trứng Thần Thoại (3954)",  tierLabel = "THẦN THOẠI",  desc = "Bảo đảm Pet Thần Thoại / Arceus Sáng Thế", glowColor = new Color(1.00f, 0.86f, 0.20f, 1f), iconRes = "Pokedex/BagIcons/item_03" },
        };

        private static readonly (string slug, string name, string rarity, Color col)[] PetPool16 = {
            ("arceus_st",      "Arceus Sáng Thế",     "THẦN THOẠI", new Color(1.00f, 0.88f, 0.25f)),
            ("sword_king",     "Vua Kiếm Zacian",     "HUYỀN THOẠI",new Color(0.25f, 0.85f, 1.00f)),
            ("shield_king",    "Vua Khiên Zamazenta", "HUYỀN THOẠI",new Color(1.00f, 0.35f, 0.45f)),
            ("hoopa",          "Hoopa Giải Phóng",    "HUYỀN THOẠI",new Color(0.82f, 0.38f, 1.00f)),
            ("dialga",         "Dialga Thời Gian",    "SỬ THI",     new Color(0.32f, 0.65f, 1.00f)),
            ("palkia",         "Palkia Không Gian",   "SỬ THI",     new Color(0.95f, 0.45f, 0.88f)),
            ("giratina",       "Giratina Phản Thế",   "SỬ THI",     new Color(0.62f, 0.35f, 0.85f)),
            ("lugia",          "Lugia Hải Thần",      "HIẾM",       new Color(0.55f, 0.88f, 1.00f)),
            ("raikou",         "Raikou Lôi Thần",     "HIẾM",       new Color(1.00f, 0.82f, 0.20f)),
            ("zeraora",        "Zeraora Tia Chớp",    "SỬ THI",     new Color(1.00f, 0.90f, 0.28f)),
            ("tapu_koko",      "Tapu Koko",           "THƯỜNG",     new Color(1.00f, 0.72f, 0.22f)),
            ("dusk_necrozma",  "Ultra Sun Necrozma",  "THẦN THOẠI", new Color(1.00f, 0.62f, 0.18f)),
            ("dawn_necrozma",  "Ultra Moon Necrozma", "THẦN THOẠI", new Color(0.38f, 0.58f, 1.00f)),
            ("ultra_necrozma", "Ultra Necrozma",      "THẦN THOẠI", new Color(1.00f, 0.94f, 0.42f)),
            ("unova_kyurem",   "Unova Kyurem",        "THẦN THOẠI", new Color(0.30f, 0.92f, 0.98f)),
            ("black_kyurem",   "Black Kyurem",        "HUYỀN THOẠI",new Color(0.38f, 0.72f, 0.98f)),
        };

        private static readonly Color SkyOuter = new Color(0.18f, 0.64f, 0.90f, 0.98f);
        private static readonly Color SkyInner = new Color(0.06f, 0.22f, 0.42f, 0.96f);
        private static readonly Color NavyBorder = new Color(0.05f, 0.16f, 0.32f, 1.00f);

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
            var dim = _root.AddComponent<Image>(); dim.color = new Color(0.02f, 0.05f, 0.14f, 0.84f);
            Stretch(dim.rectTransform);

            // Outer Glossy Frame
            var win = Box(_root.transform, new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.93f), SkyOuter, new Color(0.45f, 0.90f, 1f, 0.95f), 2.5f);

            // Header Banner with Egg Icon
            var hdr = Box(win.transform, new Vector2(0.18f, 0.91f), new Vector2(0.82f, 1.02f), new Color(0.96f, 0.52f, 0.10f), Color.white, 2f);
            AddIconChild(hdr.transform, PokeUiIconHelper.GetIconTexture(null, "egg", new Color(1f, 0.84f, 0.25f)), new Vector2(0.02f, 0.12f), new Vector2(0.09f, 0.88f));
            var hdrLbl = Label(hdr.transform, "RƯƠNG TRỨNG & ẤP PET POKÉMON (5 BẬC 3950–3954)", 19, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchor(hdrLbl.rectTransform, new Vector2(0.09f, 0f), new Vector2(0.98f, 1f));

            // Close X Icon Button
            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(win.transform, false);
            SetAnchor(closeGo.GetComponent<RectTransform>(), new Vector2(0.935f, 0.915f), new Vector2(0.992f, 1.02f));
            var cImg = closeGo.GetComponent<Image>();
            cImg.sprite = PokeUiIconHelper.GetIconSprite("Pokedex/UI/pdx_btn_close", "close", new Color(0.92f, 0.22f, 0.26f));
            cImg.preserveAspect = true;
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // Left Column: 5 Egg Tiers (3950..3954) with glowing borders & Egg icons
            var left = Box(win.transform, new Vector2(0.015f, 0.03f), new Vector2(0.435f, 0.89f), SkyInner, NavyBorder, 2f);
            for (int i = 0; i < EggTiers.Length; i++)
            {
                BuildEggTierCard(left.transform, i, EggTiers[i]);
            }

            // Right Column: Hatched Pet Showcase Grid + Action Footer
            var right = Box(win.transform, new Vector2(0.45f, 0.03f), new Vector2(0.985f, 0.89f), SkyInner, NavyBorder, 2f);

            var resHdr = Box(right.transform, new Vector2(0.025f, 0.88f), new Vector2(0.975f, 0.97f), new Color(0.04f, 0.18f, 0.34f), Color.cyan, 1.5f);
            _resultHeaderText = Label(resHdr.transform, "Chọn 1 trong 5 bậc Trứng (3950–3954) bên trái rồi bấm ẤP TRỨNG!", 14, FontStyle.Bold, new Color(1f, 0.92f, 0.42f), TextAnchor.MiddleCenter);

            var gridHost = Box(right.transform, new Vector2(0.025f, 0.18f), new Vector2(0.975f, 0.855f), new Color(0.03f, 0.13f, 0.26f, 0.96f), NavyBorder, 2f);
            var grid = gridHost.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(118, 126);
            grid.spacing = new Vector2(8, 8);
            grid.padding = new RectOffset(10, 10, 10, 10);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            _resultGrid = gridHost.transform;

            // Bottom Stats + Action Buttons (Xuất Chiến | Xem Pet 3D)
            var foot = Box(right.transform, new Vector2(0.025f, 0.03f), new Vector2(0.55f, 0.15f), new Color(0.94f, 0.98f, 1f), NavyBorder, 2f);
            _statsText = Label(foot.transform, "Đã ấp: 0 trứng  |  Pet mở khoá: 0/16  |  Bá Chủ: 0  |  CH: 0",
                11, FontStyle.Bold, new Color(0.06f, 0.22f, 0.42f), TextAnchor.MiddleCenter);

            MakeIconActionBtn(right.transform, "XUẤT CHIẾN", "Pokedex/BagIcons/item_25", "swords",
                new Vector2(0.565f, 0.03f), new Vector2(0.765f, 0.15f), new Color(0.14f, 0.68f, 0.36f), () =>
                {
                    MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    MubiCommandBridge.SendCommand("/xuatchien " + _lastHatchedSlug, "Đã xuất chiến " + _lastHatchedName);
                });

            MakeIconActionBtn(right.transform, "POKÉDEX 3D", "Pokedex/UI/pdx_btn_pokeball_gold", "pokeball",
                new Vector2(0.78f, 0.03f), new Vector2(0.975f, 0.15f), new Color(0.14f, 0.48f, 0.88f), () =>
                {
                    var petUi = DragonHeraPetUI.Instance ?? FindObjectOfType<DragonHeraPetUI>();
                    if (petUi == null) petUi = gameObject.AddComponent<DragonHeraPetUI>();
                    petUi.Open(_canvas.transform);
                });
        }

        void BuildEggTierCard(Transform parent, int row, EggTierDef tier)
        {
            float step = 0.192f;
            float y1 = 0.98f - row * step;
            float y0 = y1 - 0.175f;
            var card = Box(parent, new Vector2(0.025f, y0), new Vector2(0.975f, y1), new Color(0.05f, 0.17f, 0.32f, 0.98f), tier.glowColor, 2.2f);

            // Egg Icon slot (clean borderless)
            var iconBox = Box(card.transform, new Vector2(0.02f, 0.10f), new Vector2(0.175f, 0.90f), new Color(0.03f, 0.10f, 0.22f, 0.65f), Color.clear, 0f);
            Texture2D eggTex = PokeUiIconHelper.GetIconTexture(null, "egg", tier.glowColor);
            AddIconChild(iconBox.transform, eggTex, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f));

            // Tier Badge + Title + Description
            var t = Label(card.transform, tier.title, 13, FontStyle.Bold, tier.glowColor, TextAnchor.UpperLeft);
            SetAnchor(t.rectTransform, new Vector2(0.195f, 0.56f), new Vector2(0.68f, 0.93f));

            var d = Label(card.transform, tier.desc, 10, FontStyle.Normal, new Color(0.90f, 0.95f, 1f), TextAnchor.UpperLeft);
            SetAnchor(d.rectTransform, new Vector2(0.195f, 0.10f), new Vector2(0.68f, 0.55f));

            // Ấp Trứng x1 & x10 buttons with Egg icon
            int capturedRow = row;
            MakeIconActionBtn(card.transform, "ẤP x1", null, "egg",
                new Vector2(0.695f, 0.52f), new Vector2(0.975f, 0.91f), tier.glowColor * 0.78f,
                () => HatchEggTier(capturedRow, 1), 11);

            MakeIconActionBtn(card.transform, "ẤP x10", null, "star",
                new Vector2(0.695f, 0.09f), new Vector2(0.975f, 0.48f), new Color(0.94f, 0.54f, 0.08f),
                () => HatchEggTier(capturedRow, 10), 11);
        }

        void HatchEggTier(int tierIdx, int count)
        {
            tierIdx = Mathf.Clamp(tierIdx, 0, EggTiers.Length - 1);
            var tier = EggTiers[tierIdx];

            for (int i = _resultGrid.childCount - 1; i >= 0; i--)
                Destroy(_resultGrid.GetChild(i).gameObject);

            float eMul = PokeLiveConfigManager.Current?.progression != null ? Mathf.Max(0.1f, PokeLiveConfigManager.Current.progression.eggRewardMult) : 1f;
            _totalOpened += count;
            for (int i = 0; i < count; i++)
            {
                string label; string badge; Color col; Texture2D portrait;
                float r = UnityEngine.Random.value;

                if (tierIdx >= 3 && r < 0.35f)
                {
                    int qty = Mathf.RoundToInt(UnityEngine.Random.Range(35, 75) * eMul);
                    if (tierIdx == 4)
                    {
                        int dm = Mathf.RoundToInt(UnityEngine.Random.Range(80, 160) * eMul);
                        _phienSangThe += dm;
                        PokePetProgressStore.ShardsDynamax += dm;
                        label = $"Mảnh Dynamax\nx{dm}";
                        badge = "CỰC ĐẠI";
                        col = new Color(1f, 0.30f, 0.42f);
                        portrait = PokeUiIconHelper.GetIconTexture("Pokedex/BagIcons/item_06", "star", col);
                    }
                    else
                    {
                        _shardCongHuong += qty;
                        PokePetProgressStore.ShardsCongHuong += qty;
                        label = $"Mảnh Cộng Hưởng\nx{qty}";
                        badge = "CỘNG HƯỞNG";
                        col = new Color(0.84f, 0.36f, 1f);
                        portrait = PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_badge_synergy", "shard", col);
                    }
                }
                else if (tierIdx >= 1 && r < 0.45f)
                {
                    int qty = Mathf.RoundToInt(UnityEngine.Random.Range(25, 55) * eMul);
                    _shardBaChu += qty;
                    PokePetProgressStore.ShardsBaChu += qty;
                    label = $"Mảnh Bá Chủ\nx{qty}";
                    badge = "BÁ CHỦ";
                    col = new Color(1f, 0.58f, 0.14f);
                    portrait = PokeUiIconHelper.GetIconTexture("Pokedex/UI/pdx_badge_overlord", "shard", col);
                }
                else
                {
                    var p = PetPool16[UnityEngine.Random.Range(0, PetPool16.Length)];
                    _unlockedPets.Add(p.slug);
                    _lastHatchedSlug = p.slug;
                    _lastHatchedName = p.name;
                    PokePetProgressStore.ExpStones += 4;
                    PokePetProgressStore.Berries += 2;
                    label = p.name + "\n(+4 Đá EXP)";
                    badge = p.rarity;
                    col = p.col;
                    portrait = Resources.Load<Texture2D>("Pokedex/Heads/" + p.slug) ?? PokeUiIconHelper.GetIconTexture(null, "pokeball", col);
                }

                var tile = Box(_resultGrid, Vector2.zero, Vector2.one, new Color(0.06f, 0.20f, 0.38f, 0.96f), Color.clear, 0f);

                // Top rarity pill
                var bStrip = Box(tile.transform, new Vector2(0.04f, 0.80f), new Vector2(0.96f, 0.96f), new Color(0.02f, 0.08f, 0.18f, 0.82f), Color.clear, 0f);
                Label(bStrip.transform, badge, 9, FontStyle.Bold, col, TextAnchor.MiddleCenter);

                // Crisp Pet/Reward Portrait
                AddIconChild(tile.transform, portrait, new Vector2(0.16f, 0.28f), new Vector2(0.84f, 0.78f));

                // Name strip
                var nTxt = Label(tile.transform, label, 10, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(nTxt.rectTransform, new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.28f));
            }

            _resultHeaderText.text = $"ĐÃ ẤP x{count} {tier.title.ToUpper()} — ĐÃ CỘNG VÀO KHO PET 7-TAB!";
            _statsText.text = $"Bá Chủ: {PokePetProgressStore.ShardsBaChu}/300  |  CH: {PokePetProgressStore.ShardsCongHuong}/300  |  Dynamax: {PokePetProgressStore.ShardsDynamax}/1000  |  EXP: {PokePetProgressStore.ExpStones}";

            MubiMusicManager.Instance?.PlaySFX(tierIdx >= 3 ? "sfx_evolve" : "sfx_claim");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("egg_" + tier.itemId, new Vector2(0.68f, 0.50f), tier.glowColor);
        }

        static void MakeIconActionBtn(Transform parent, string label, string resPath, string fallbackKind, Vector2 min, Vector2 max, Color bg, UnityEngine.Events.UnityAction onClick, int fontSize = 13)
        {
            var go = Box(parent, min, max, bg, Color.clear, 0f);
            go.AddComponent<Button>().onClick.AddListener(onClick);
            AddIconChild(go.transform, PokeUiIconHelper.GetIconTexture(resPath, fallbackKind, bg), new Vector2(0.05f, 0.12f), new Vector2(0.28f, 0.88f));
            var lbl = Label(go.transform, label, fontSize, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchor(lbl.rectTransform, new Vector2(0.28f, 0.04f), new Vector2(0.96f, 0.96f));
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
