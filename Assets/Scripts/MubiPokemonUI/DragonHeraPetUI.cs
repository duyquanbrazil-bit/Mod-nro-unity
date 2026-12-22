using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using PokeMaster.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// MUBI v15 Final Pet System:
    /// - Authentic Cosmic PokéDex 3D Stage (hexagonal starry dome + double-ring cyan pedestal + VFX aura)
    /// - Full icon badges on every button (Pokéball, Overlord Sticker, Synergy Sticker, Close)
    /// - Exact 16-Pet Roster starting in Base/Normal form -> upgrade via Mảnh Sticker Bá Chủ (3960) & Cộng Hưởng (3961)
    /// - Smooth 60fps DragonHeraUIFX transitions + click-through/overlap protection
    /// </summary>
    public class DragonHeraPetUI : MonoBehaviour
    {
        public class PetEntry
        {
            public string slug;
            public string name;
            public string baseModel;
            public string apexModel;
            public string[] elements;
            public int shardsUnlock;
            public int bzStickers;
            public int gmStickers;
        }

        public static readonly PetEntry[] Roster = {
            new PetEntry { slug = "arceus_st", name = "Arceus Sáng Thế", baseModel = "0019_HT_M_AErZhouSi_WuShuXing", apexModel = "0182_HT_M_GMAErZhouSi_WuShuXing", elements = new[] { "EFullProperty" }, shardsUnlock = 300, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "sword_king", name = "Vua Kiếm", baseModel = "0133_HT_M_CangXiang", apexModel = "0300_HT_M_JianZhiWang", elements = new[] { "ESprite" }, shardsUnlock = 200, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "shield_king", name = "Vua Khiên", baseModel = "0496_HT_M_ZangMaRanTe", apexModel = "0176_HT_M_DunZhiWang", elements = new[] { "EFight" }, shardsUnlock = 200, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "hoopa", name = "Hoopa", baseModel = "0236_HT_M_HuPa", apexModel = "0075_HT_M_BZHuPaJieFang", elements = new[] { "ESuperPower", "EGhost" }, shardsUnlock = 180, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "dialga", name = "Dialga", baseModel = "0167_HT_M_DiYaLuKa", apexModel = "0190_HT_M_GMDiYaLuKa", elements = new[] { "ESteel", "EDragon" }, shardsUnlock = 150, bzStickers = 80, gmStickers = 120 },
            new PetEntry { slug = "palkia", name = "Palkia", baseModel = "0399_HT_M_PaLuQiYa", apexModel = "0203_HT_M_GMPaLuQiYa", elements = new[] { "EWater", "EDragon" }, shardsUnlock = 150, bzStickers = 80, gmStickers = 120 },
            new PetEntry { slug = "giratina", name = "Giratina", baseModel = "0404_HT_M_QiLaDiNa", apexModel = "0204_HT_M_GMQiYuanQiLaDiNa", elements = new[] { "EGhost", "EDragon" }, shardsUnlock = 150, bzStickers = 80, gmStickers = 120 },
            new PetEntry { slug = "lugia", name = "Lugia", baseModel = "0346_HT_M_LuoQiYa", apexModel = "0199_HT_M_GMLuoQiYa", elements = new[] { "ESuperPower", "EFly" }, shardsUnlock = 150, bzStickers = 80, gmStickers = 120 },
            new PetEntry { slug = "raikou", name = "Raikou", baseModel = "upk_2537986833_HT_M_LeiGong", apexModel = "0198_HT_M_GMLeiGong", elements = new[] { "EElectric" }, shardsUnlock = 150, bzStickers = 80, gmStickers = 120 },
            new PetEntry { slug = "zeraora", name = "Zeraora", baseModel = "0304_HT_M_JieLaAoLa", apexModel = "0195_HT_M_GMJieLaAoLa", elements = new[] { "EElectric" }, shardsUnlock = 150, bzStickers = 80, gmStickers = 120 },
            new PetEntry { slug = "tapu_koko", name = "Tapu Koko", baseModel = "upk_834859284_HT_M_KaPuMingMing", apexModel = "0196_HT_M_GMKaPuMingMing", elements = new[] { "EElectric", "ESprite" }, shardsUnlock = 150, bzStickers = 80, gmStickers = 120 },
            new PetEntry { slug = "dusk_necrozma", name = "Ultra Sun Necrozma", baseModel = "0411_HT_M_RiShiNaiKeLuoZiMa", apexModel = "0307_HT_M_JiuJiNaiKeLuoZiMa", elements = new[] { "ESuperPower", "ESteel" }, shardsUnlock = 180, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "dawn_necrozma", name = "Ultra Moon Necrozma", baseModel = "0495_HT_M_YueShiNaiKeLuoZiMa", apexModel = "0307_HT_M_JiuJiNaiKeLuoZiMa", elements = new[] { "ESuperPower", "EGhost" }, shardsUnlock = 180, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "ultra_necrozma", name = "Ultra Necrozma", baseModel = "0395_HT_M_NaiKeLuoZiMa", apexModel = "0307_HT_M_JiuJiNaiKeLuoZiMa", elements = new[] { "ESuperPower" }, shardsUnlock = 220, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "unova_kyurem", name = "Unova Kyurem", baseModel = "0227_HT_M_HeZhongQiuLeiMu", apexModel = "0070_HT_M_BZHeZhongQiuLeiMu", elements = new[] { "EDragon", "EIce" }, shardsUnlock = 200, bzStickers = 100, gmStickers = 150 },
            new PetEntry { slug = "black_kyurem", name = "Black Kyurem", baseModel = "0036_HT_M_AnHeiQiuLeiMu", apexModel = "0185_HT_M_GMAnHeiQiuLeiMu", elements = new[] { "EDragon", "EIce" }, shardsUnlock = 160, bzStickers = 80, gmStickers = 120 },
        };

        public static bool IsOpen { get; private set; }

        private GameObject _root;
        private RectTransform _winRt, _stageParent;
        private CanvasGroup _winCg;
        private Pokedex3DStageController _stage;
        private DragonHeraUIFX _fx;
        private RawImage _stageView;
        private Text _titleText, _stageText, _reqText;
        private int _selectedIndex = 0;
        private int _previewTier = 0; // 0 = Dạng Thường, 1 = Bá Chủ (STK BC), 2 = Cộng Hưởng (STK CH)
        private readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        private Sprite LoadSp(string path)
        {
            if (_cache.TryGetValue(path, out var s)) return s;
            var t = Resources.Load<Texture2D>(path);
            if (t == null) return null;
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
            _cache[path] = s;
            return s;
        }

        public void Open(Transform canvasRoot)
        {
            if (_root == null) Build(canvasRoot);
            IsOpen = true;
            MubiCommandBridge.CloseLegacyNroPanel();
            var c = _root.GetComponentInParent<Canvas>();
            if (c != null) { c.overrideSorting = true; c.sortingOrder = 999; }
            _root.SetActive(true);
            EnsureStage();
            SelectPet(0, 0);
            if (_fx != null) _fx.PlayPopIn(_winRt, _winCg);
        }

        public void Close()
        {
            IsOpen = false;
            if (_stage != null) _stage.SetStageActive(false);
            if (_root != null) _root.SetActive(false);
        }

        private void EnsureStage()
        {
            if (Pokedex3DStageController.Instance != null) { _stage = Pokedex3DStageController.Instance; return; }
            var go = new GameObject("Mubi_CosmicPokedex3DStage");
            DontDestroyOnLoad(go);
            _stage = go.AddComponent<Pokedex3DStageController>();
            _stage.Initialize();
        }

        private void Build(Transform canvasRoot)
        {
            _fx = gameObject.GetComponent<DragonHeraUIFX>() ?? gameObject.AddComponent<DragonHeraUIFX>();
            _root = new GameObject("MubiPetCosmicWindow", typeof(RectTransform), typeof(Image));
            _root.transform.SetParent(canvasRoot, false);
            Stretch(_root.GetComponent<RectTransform>(), 0);
            _root.GetComponent<Image>().color = new Color(0.03f, 0.06f, 0.14f, 0.86f);

            var win = MakeBox(_root.transform, "Window", new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.97f), new Color(0.05f, 0.11f, 0.24f, 0.96f));
            _winRt = win.GetComponent<RectTransform>();
            _winCg = win.AddComponent<CanvasGroup>();

            // Full Cosmic PokéDex 3D Stage Background (exact starry hex dome + double cyan pedestal!)
            var stageGo = new GameObject("CosmicStage3D", typeof(RectTransform), typeof(RawImage), typeof(DragonHeraDragRotate));
            stageGo.transform.SetParent(win.transform, false);
            var sRt = stageGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.01f, 0.02f); sRt.anchorMax = new Vector2(0.62f, 0.90f);
            sRt.offsetMin = Vector2.zero; sRt.offsetMax = Vector2.zero;
            _stageView = stageGo.GetComponent<RawImage>();
            _stageParent = sRt;
            stageGo.GetComponent<DragonHeraDragRotate>().Owner = this;

            // Top Header with real PokéDex Logo + Real Close Icon Button
            var logoGo = new GameObject("Logo", typeof(RectTransform), typeof(Image));
            logoGo.transform.SetParent(win.transform, false);
            var lRt = logoGo.GetComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0.38f, 0.91f); lRt.anchorMax = new Vector2(0.60f, 0.99f);
            lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
            var lImg = logoGo.GetComponent<Image>();
            lImg.sprite = LoadSp("Pokedex/UI/pdx_logo_pokedex");
            lImg.preserveAspect = true;

            var closeBtn = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            closeBtn.transform.SetParent(win.transform, false);
            var cRt = closeBtn.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.93f, 0.90f); cRt.anchorMax = new Vector2(0.99f, 0.99f);
            cRt.offsetMin = Vector2.zero; cRt.offsetMax = Vector2.zero;
            var cImg = closeBtn.GetComponent<Image>();
            cImg.sprite = LoadSp("Pokedex/UI/pdx_btn_close");
            cImg.preserveAspect = true;
            closeBtn.GetComponent<Button>().onClick.AddListener(Close);

            // Hero Name + Tier Badge on Stage
            _titleText = MakeText(win.transform, "ARCEUS SÁNG THẾ", 20, FontStyle.Bold, new Color(1f, 0.90f, 0.45f), TextAnchor.MiddleLeft);
            SetAnchor(_titleText.rectTransform, new Vector2(0.04f, 0.82f), new Vector2(0.56f, 0.90f));
            _stageText = MakeText(win.transform, "DẠNG THƯỜNG (GỐC) • Kéo để xoay 3D", 12, FontStyle.Bold, new Color(0.75f, 0.90f, 1f), TextAnchor.MiddleLeft);
            SetAnchor(_stageText.rectTransform, new Vector2(0.04f, 0.76f), new Vector2(0.56f, 0.82f));

            // 3 Form Preview Buttons with Real Icons (Thường / Sticker Bá Chủ / Sticker Cộng Hưởng)
            MakeIconButton(win.transform, "Dạng Thường", "Pokedex/UI/pdx_btn_pokeball_gold", new Vector2(0.03f, 0.04f), new Vector2(0.21f, 0.13f), new Color(0.14f, 0.34f, 0.62f, 0.95f), () => SelectPet(_selectedIndex, 0));
            MakeIconButton(win.transform, "Bá Chủ (STK)", "Pokedex/UI/pdx_badge_overlord",    new Vector2(0.22f, 0.04f), new Vector2(0.41f, 0.13f), new Color(0.72f, 0.22f, 0.28f, 0.95f), () => SelectPet(_selectedIndex, 1));
            MakeIconButton(win.transform, "Cộng Hưởng",   "Pokedex/UI/pdx_badge_synergy",     new Vector2(0.42f, 0.04f), new Vector2(0.61f, 0.13f), new Color(0.48f, 0.20f, 0.78f, 0.95f), () => SelectPet(_selectedIndex, 2));

            // Right Panel: 4x4 Grid of 16 Pets + Action Buttons with Icons!
            var rightPanel = MakeBox(win.transform, "RightPanel", new Vector2(0.63f, 0.03f), new Vector2(0.98f, 0.89f), new Color(0.06f, 0.16f, 0.30f, 0.92f));
            var gridGo = new GameObject("Pet16Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(rightPanel.transform, false);
            SetAnchor(gridGo.GetComponent<RectTransform>(), new Vector2(0.03f, 0.28f), new Vector2(0.97f, 0.97f));
            var glg = gridGo.GetComponent<GridLayoutGroup>();
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 4;
            glg.cellSize = new Vector2(72f, 72f);
            glg.spacing = new Vector2(6f, 6f);
            glg.childAlignment = TextAnchor.UpperCenter;

            for (int i = 0; i < Roster.Length; i++)
            {
                int idx = i; var p = Roster[i];
                var card = new GameObject("P_" + p.slug, typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(gridGo.transform, false);
                card.GetComponent<Image>().sprite = LoadSp("Pokedex/UI/pdx_frame_gold");
                var cRt2 = card.GetComponent<RectTransform>();
                card.GetComponent<Button>().onClick.AddListener(() => { _fx.PlayTapPunch(cRt2); SelectPet(idx, 0); });

                var hd = new GameObject("H", typeof(RectTransform), typeof(Image));
                hd.transform.SetParent(card.transform, false);
                Stretch(hd.GetComponent<RectTransform>(), 6f);
                var hImg = hd.GetComponent<Image>();
                hImg.sprite = LoadSp("Pokedex/Heads/" + p.slug);
                hImg.preserveAspect = true;
            }

            _reqText = MakeText(rightPanel.transform, "Mở khoá: 300 Mảnh • Tiến cấp: STK Bá Chủ / Cộng Hưởng", 11, FontStyle.Bold, new Color(0.95f, 0.92f, 0.72f), TextAnchor.MiddleCenter);
            SetAnchor(_reqText.rectTransform, new Vector2(0.03f, 0.16f), new Vector2(0.97f, 0.26f));

            // Action Buttons with Real Icons + Breathing Pulse!
            MakeIconButton(rightPanel.transform, "Ghép Mảnh", "Pokedex/UI/pdx_btn_pokeball_gold", new Vector2(0.03f, 0.03f), new Vector2(0.49f, 0.14f), new Color(0.16f, 0.56f, 0.86f, 1f), () => {
                _fx.PlayEvolutionFlash(_stageParent, new Color(0.35f, 0.85f, 1f, 0.75f));
                MubiCommandBridge.Send("/ghep " + Roster[_selectedIndex].slug);
            });
            var evoGo = MakeIconButton(rightPanel.transform, "Tiến Cấp STK", "Pokedex/UI/pdx_badge_synergy", new Vector2(0.51f, 0.03f), new Vector2(0.97f, 0.14f), new Color(0.96f, 0.74f, 0.12f, 1f), () => {
                _fx.PlayEvolutionFlash(_stageParent, new Color(1f, 0.85f, 0.25f, 0.85f));
                MubiCommandBridge.Send("/tiencappet " + Roster[_selectedIndex].slug);
            });
            _fx.StartButtonPulse(evoGo.GetComponent<RectTransform>());
        }

        private void SelectPet(int idx, int tier)
        {
            _selectedIndex = Mathf.Clamp(idx, 0, Roster.Length - 1);
            _previewTier = Mathf.Clamp(tier, 0, 2);
            var p = Roster[_selectedIndex];

            string tierLabel = _previewTier == 0 ? "DẠNG THƯỜNG (GỐC)" : (_previewTier == 1 ? "BÁ CHỦ (Mảnh STK Bá Chủ)" : "CỘNG HƯỞNG (Mảnh STK Cộng Hưởng)");
            _titleText.text = p.name.ToUpper();
            _stageText.text = tierLabel + " • Kéo để xoay 3D";
            _reqText.text = $"Mở dạng thường: {p.shardsUnlock} Mảnh | Lên BC: {p.bzStickers} STK BC | Lên CH: {p.gmStickers} STK CH";

            if (_stage != null)
            {
                string model = _previewTier == 0 ? p.baseModel : p.apexModel;
                string rar = _previewTier == 0 ? "SS" : (_previewTier == 1 ? "OverLoad" : "Synergy");
                _stage.SetStageActive(true);
                _stage.ShowPokemonModel(model, rar, p.elements);
                if (_stageView != null && _stage.StageRenderTexture != null)
                    _stageView.texture = _stage.StageRenderTexture;
            }
        }

        public void RotateActive(float dx) { if (_stage != null) _stage.RotateTurntable(-dx * 0.6f); }

        private GameObject MakeIconButton(Transform parent, string label, string iconPath, Vector2 min, Vector2 max, Color bgCol, UnityEngine.Events.UnityAction onClick)
        {
            var go = MakeBox(parent, "Btn_" + label, min, max, bgCol);
            go.AddComponent<Button>().onClick.AddListener(onClick);
            var ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(go.transform, false);
            SetAnchor(ic.GetComponent<RectTransform>(), new Vector2(0.05f, 0.14f), new Vector2(0.28f, 0.86f));
            var iImg = ic.GetComponent<Image>();
            iImg.sprite = LoadSp(iconPath);
            iImg.preserveAspect = true;
            iImg.raycastTarget = false;
            var t = MakeText(go.transform, label, 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchor(t.rectTransform, new Vector2(0.28f, 0.04f), new Vector2(0.96f, 0.96f));
            return go;
        }

        private static GameObject MakeBox(Transform parent, string name, Vector2 min, Vector2 max, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            SetAnchor(go.GetComponent<RectTransform>(), min, max);
            go.GetComponent<Image>().color = col;
            return go;
        }

        private static Text MakeText(Transform parent, string txt, int sz, FontStyle style, Color col, TextAnchor align)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = txt; t.fontSize = sz; t.fontStyle = style; t.color = col; t.alignment = align;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.raycastTarget = false;
            return t;
        }

        private static void SetAnchor(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rt, float pad)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
        }
    }

    public class DragonHeraDragRotate : MonoBehaviour, IDragHandler
    {
        public DragonHeraPetUI Owner;
        public void OnDrag(PointerEventData e) { if (Owner != null) Owner.RotateActive(e.delta.x); }
    }
}
