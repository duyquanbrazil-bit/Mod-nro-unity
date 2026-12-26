using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Dragon Hera-styled Character Selection UI (matching 341737.jpg):
    /// - HD floating sky ruins background (Resources/Pokedex/BG/char_select_bg)
    /// - Left column: 3 Region emblems (Vùng Thủy Giới / Vùng Thảo Giới / Vùng Hỏa Giới)
    /// - Top-center: Orange "NHÂN VẬT" ribbon + colored Region banner
    /// - Center pedestal: Active Hero showcase + 3 Character selection pills per Region (Total = 9 Heroes)
    /// - Right card: White "THÔNG TIN" parchment card + red "KỸ NĂNG" pill + 2x3 circular skill badges
    /// - Bottom bar: "Máy chủ: PokeMon S1" | Character Name input | Golden "BẮT ĐẦU" button
    /// </summary>
    public class PokeMonCharSelectUI : MonoBehaviour
    {
        public static PokeMonCharSelectUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private Canvas _canvas;
        private GameObject _root;
        private int _regionIdx = 1; // Default: Vùng Thảo Giới (matches green floating ruins aesthetic)
        private int _heroSlotInRegion = 0;

        private readonly List<Image> _regionBtnImgs = new List<Image>();
        private readonly List<Image> _heroPillImgs = new List<Image>();
        private readonly List<Text> _heroPillTexts = new List<Text>();
        private Image _regionBannerBg;
        private Text _regionBannerText;
        private RawImage _heroPortraitImg;
        private Text _heroNameTitle;
        private Text _heroRoleText;
        private Text _infoDescText;
        private readonly Text[] _skillBadgeTexts = new Text[6];
        private readonly Image[] _skillBadgeBgs = new Image[6];
        private InputField _nameInput;

        private static readonly Color[] RegionColors = {
            new Color(0.14f, 0.56f, 0.92f), // Vùng Thủy Giới
            new Color(0.46f, 0.24f, 0.72f), // Vùng Thảo Giới (purple pill like 341737.jpg!)
            new Color(0.88f, 0.30f, 0.16f), // Vùng Hỏa Giới
        };

        private static readonly string[][] RegionSkills = {
            new[] { "Thủy Trảm", "Phi Tiêu Nước", "Hào Quang Nhật Thực", "Cầu Sáng Thế", "Tăng Tốc Điện", "Khiên Thần" },
            new[] { "Lưỡi Lá Sắc", "Bão Lá Sceptile", "Hồi Phục Tự Nhiên", "Quang Pháo", "Triệu Hồi Mega", "Song Trảm Thảo" },
            new[] { "Hỏa Quyền", "Cầu Lửa Hủy Diệt", "Phục Hồi Max", "Hóa Bá Chủ", "Bộc Phá Ultra", "Liên Hoàn Trảm" },
        };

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
            PokeUiIconHelper.BeginOpenModal("PokeMonCharSelectUI");
            if (Instance == null)
            {
                var go = new GameObject("PokeMonCharSelectUI");
                Instance = go.AddComponent<PokeMonCharSelectUI>();
            }
            Instance._root.SetActive(true);
            Instance.RefreshSelection();
            MubiMusicManager.Instance?.PlayBGM("bgm_login");
        }

        public static void Close()
        {
            if (Instance != null && Instance._root != null) Instance._root.SetActive(false);
            PokeUiIconHelper.OnModalClosed();
        }

        void BuildUI()
        {
            var cgo = new GameObject("PokeMon_CharSelect_Canvas");
            cgo.transform.SetParent(transform, false);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;
            var sc = cgo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280, 720);
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("CharSelectOverlay");
            _root.transform.SetParent(cgo.transform, false);
            Stretch(_root.AddComponent<RectTransform>());

            // Fullscreen HD floating sky ruins BG
            var bgGo = new GameObject("CharSelectBG"); bgGo.transform.SetParent(_root.transform, false);
            var bgImg = bgGo.AddComponent<RawImage>();
            bgImg.texture = Resources.Load<Texture2D>("Pokedex/BG/char_select_bg")
                         ?? Resources.Load<Texture2D>("Pokedex/Backgrounds/mubi_login_bg")
                         ?? Resources.Load<Texture2D>("Pokedex/BG/mubi_login_bg");
            Stretch(bgImg.rectTransform);

            // Top-center: Orange "NHÂN VẬT" ribbon + Region Banner
            var ribbon = Box(_root.transform, new Vector2(0.32f, 0.87f), new Vector2(0.46f, 0.96f), new Color(1.00f, 0.56f, 0.10f), Color.black, 2f);
            Label(ribbon.transform, "NHÂN VẬT", 19, FontStyle.Bold, Color.black, TextAnchor.MiddleCenter);

            var rBanner = Box(_root.transform, new Vector2(0.40f, 0.80f), new Vector2(0.60f, 0.89f), RegionColors[_regionIdx], Color.white, 2f);
            _regionBannerBg = rBanner.GetComponent<Image>();
            _regionBannerText = Label(rBanner.transform, "Vùng Thảo Giới", 18, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // Close / Back arrow (top-right)
            var backGo = Box(_root.transform, new Vector2(0.90f, 0.89f), new Vector2(0.97f, 0.96f), new Color(0.95f, 0.78f, 0.18f), Color.black, 2f);
            backGo.AddComponent<Button>().onClick.AddListener(Close);
            Label(backGo.transform, "QUAY LẠI", 13, FontStyle.Bold, Color.black, TextAnchor.MiddleCenter);

            // Left Column: 3 Region Emblem Buttons
            _regionBtnImgs.Clear();
            string[] rShort = { "THỦY\nGIỚI", "THẢO\nGIỚI", "HỎA\nGIỚI" };
            for (int r = 0; r < 3; r++)
            {
                int rCopy = r;
                float y1 = 0.84f - r * 0.19f;
                float y0 = y1 - 0.15f;
                var rb = Box(_root.transform, new Vector2(0.04f, y0), new Vector2(0.145f, y1), RegionColors[r], Color.white, 3f);
                _regionBtnImgs.Add(rb.GetComponent<Image>());
                rb.AddComponent<Button>().onClick.AddListener(() => { _regionIdx = rCopy; _heroSlotInRegion = 0; RefreshSelection(); MubiMusicManager.Instance?.PlaySFX("sfx_click"); });
                Label(rb.transform, rShort[r], 16, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            }

            // Center Pedestal Trainer Portrait Image
            var pGo = new GameObject("HeroPortrait"); pGo.transform.SetParent(_root.transform, false);
            _heroPortraitImg = pGo.AddComponent<RawImage>();
            SetAnchor(_heroPortraitImg.rectTransform, new Vector2(0.35f, 0.45f), new Vector2(0.49f, 0.72f));

            // Center Pedestal Hero Display Title + 3 Hero Selector Pills (3 Heroes per Region = 9 Total!)
            var heroCard = Box(_root.transform, new Vector2(0.28f, 0.30f), new Vector2(0.56f, 0.44f), new Color(0.04f, 0.12f, 0.24f, 0.82f), new Color(1f, 0.86f, 0.25f), 2f);
            _heroNameTitle = Label(heroCard.transform, "", 19, FontStyle.Bold, new Color(1f, 0.92f, 0.38f), TextAnchor.UpperCenter);
            SetAnchor(_heroNameTitle.rectTransform, new Vector2(0.04f, 0.46f), new Vector2(0.96f, 0.94f));
            _heroRoleText = Label(heroCard.transform, "", 13, FontStyle.Bold, Color.white, TextAnchor.LowerCenter);
            SetAnchor(_heroRoleText.rectTransform, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.48f));

            _heroPillImgs.Clear(); _heroPillTexts.Clear();
            for (int h = 0; h < 3; h++)
            {
                int hCopy = h;
                float x0 = 0.22f + h * 0.14f;
                var pill = Box(_root.transform, new Vector2(x0, 0.19f), new Vector2(x0 + 0.13f, 0.27f), new Color(0.10f, 0.32f, 0.56f, 0.95f), Color.white, 1.8f);
                _heroPillImgs.Add(pill.GetComponent<Image>());
                pill.AddComponent<Button>().onClick.AddListener(() => { _heroSlotInRegion = hCopy; RefreshSelection(); MubiMusicManager.Instance?.PlaySFX("sfx_click"); });
                var pt = Label(pill.transform, "Hero " + (h + 1), 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                _heroPillTexts.Add(pt);
            }

            // Right White Parchment Card: "THÔNG TIN" + red "KỸ NĂNG" pill + 2x3 Skill Badges
            var infoCard = Box(_root.transform, new Vector2(0.65f, 0.20f), new Vector2(0.95f, 0.84f), new Color(0.97f, 0.97f, 0.95f, 0.98f), new Color(0.18f, 0.18f, 0.20f), 3f);
            var infoHdr = Box(infoCard.transform, new Vector2(0.06f, 0.86f), new Vector2(0.94f, 0.97f), new Color(1f, 0.96f, 0.86f), new Color(0.85f, 0.48f, 0.12f), 1.5f);
            Label(infoHdr.transform, "THÔNG TIN", 19, FontStyle.Bold, Color.black, TextAnchor.MiddleCenter);

            _infoDescText = Label(infoCard.transform, "", 13, FontStyle.Normal, new Color(0.12f, 0.14f, 0.18f), TextAnchor.UpperLeft);
            SetAnchor(_infoDescText.rectTransform, new Vector2(0.07f, 0.62f), new Vector2(0.93f, 0.84f));

            var skillPill = Box(infoCard.transform, new Vector2(0.28f, 0.51f), new Vector2(0.72f, 0.60f), new Color(0.88f, 0.16f, 0.14f), Color.white, 1.5f);
            Label(skillPill.transform, "KỸ NĂNG", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                float x0 = 0.06f + col * 0.305f;
                float y1 = 0.46f - row * 0.21f;
                var sb = Box(infoCard.transform, new Vector2(x0, y1 - 0.17f), new Vector2(x0 + 0.27f, y1), RegionColors[_regionIdx], Color.white, 2f);
                _skillBadgeBgs[i] = sb.GetComponent<Image>();
                _skillBadgeTexts[i] = Label(sb.transform, "", 11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            }

            // Bottom Bar: Server Pill | Character Name Input | Golden "BẮT ĐẦU" Button
            var srv = Box(_root.transform, new Vector2(0.04f, 0.04f), new Vector2(0.24f, 0.12f), new Color(0.16f, 0.68f, 0.96f), Color.black, 2f);
            Label(srv.transform, "Máy chủ: PokeMon S1", 14, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            var nameBox = Box(_root.transform, new Vector2(0.32f, 0.04f), new Vector2(0.64f, 0.12f), Color.white, Color.black, 2f);
            _nameInput = nameBox.AddComponent<InputField>();
            var txtGo = new GameObject("InputTxt"); txtGo.transform.SetParent(nameBox.transform, false);
            var inpText = txtGo.AddComponent<Text>();
            inpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            inpText.fontSize = 16; inpText.color = Color.black; inpText.alignment = TextAnchor.MiddleCenter;
            Stretch(inpText.rectTransform);
            _nameInput.textComponent = inpText;
            _nameInput.text = "TrainerPoke";

            var startBtn = Box(_root.transform, new Vector2(0.76f, 0.04f), new Vector2(0.95f, 0.12f), new Color(1.00f, 0.72f, 0.14f), Color.black, 2f);
            startBtn.AddComponent<Button>().onClick.AddListener(() => {
                var hero = PokeMon3Regions9Heroes.All9Heroes[_regionIdx * 3 + _heroSlotInRegion];
                MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                try { MubiCommandBridge.SendCommand($"create_hero:{_regionIdx}:{hero.heroKey}:{_nameInput.text}"); } catch { }
                Close();
            });
            Label(startBtn.transform, "BẮT ĐẦU", 18, FontStyle.Bold, Color.black, TextAnchor.MiddleCenter);
        }

        void RefreshSelection()
        {
            string rName = PokeMon3Regions9Heroes.RegionNames[_regionIdx];
            _regionBannerText.text = rName;
            _regionBannerBg.color = RegionColors[_regionIdx];

            for (int r = 0; r < 3; r++)
                _regionBtnImgs[r].color = (r == _regionIdx) ? RegionColors[r] : new Color(0.28f, 0.30f, 0.34f, 0.82f);

            int baseIdx = _regionIdx * 3;
            for (int h = 0; h < 3; h++)
            {
                var def = PokeMon3Regions9Heroes.All9Heroes[baseIdx + h];
                _heroPillTexts[h].text = def.displayName;
                _heroPillImgs[h].color = (h == _heroSlotInRegion) ? new Color(1.00f, 0.56f, 0.10f) : new Color(0.08f, 0.24f, 0.44f, 0.92f);
            }

            var active = PokeMon3Regions9Heroes.All9Heroes[baseIdx + _heroSlotInRegion];
            _heroNameTitle.text = active.displayName;
            if (_heroPortraitImg != null) _heroPortraitImg.texture = Resources.Load<Texture2D>(active.portraitResource);
            _heroRoleText.text = $"{active.regionName}  •  {active.roleTag}";
            _infoDescText.text = $"<b>{active.displayName}</b> thuộc <b>{active.regionName}</b>.\nHuấn Luyện Viên chính (tách riêng với Đệ Tử 3 Starter/Zygarde và 16 dòng Pet 3D)!";

            for (int i = 0; i < 6; i++)
            {
                _skillBadgeBgs[i].color = RegionColors[_regionIdx];
                _skillBadgeTexts[i].text = RegionSkills[_regionIdx][i];
            }
        }

        static GameObject Box(Transform parent, Vector2 aMin, Vector2 aMax, Color bg, Color border, float thick)
        {
            var go = new GameObject("CSBox"); go.transform.SetParent(parent, false);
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
