using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PokeMaster.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;

    /// <summary>
    /// Full 3D 3v3 Battle Arena with Opponent Search / Matchmaking Lobby,
    /// properly framed full-body 3D Pokémon models (facing each other),
    /// per-Pokémon 4-skill kits, real 3D elemental Skill VFX (PokeSkillVfx3DRuntime),
    /// active-turn pedestal highlight, and real reward payouts into PokePetProgressStore.
    /// </summary>
    public class PokeArena25DController : MonoBehaviour
    {
        public static PokeArena25DController Instance { get; private set; }

        [Serializable]
        public class BattlePet
        {
            public string slug;
            public string skillKey;
            public string modelKey;
            public string displayName;
            public string tierTag;
            public Color themeColor;
            public int maxHp, hp, atk, def, speed, rage;
            public int form;
            public bool isPlayerSide;
            public int slotIndex;
            public bool IsAlive => hp > 0;
        }

        private class OpponentEntry
        {
            public string trainerName;
            public string rankLabel;
            public Color rankColor;
            public int[] rosterIndices;
            public int levelScale;
            public int formScale;
            public int totalPower;
            public int rewardBaChu;
            public int rewardCongHuong;
            public int rewardDynamax;
            public int rewardExp;
            public int rewardPoints;
        }

        private GameObject _arenaWorldRoot;
        private Camera _arenaCam;
        private RenderTexture _arenaRT;
        private Canvas _canvas;
        private GameObject _root;
        private RawImage _arenaViewport;

        // Lobby UI
        private GameObject _lobbyRoot;
        private InputField _searchInput;
        private Text _lobbyStatusText;
        private Text _lobbyRankText;
        private Transform _opponentListHost;
        private Transform _myTeamHost;
        private readonly List<OpponentEntry> _opponents = new List<OpponentEntry>();
        private OpponentEntry _activeOpponent;
        private Coroutine _matchmakingCo;

        // Battle UI
        private GameObject _battleHudRoot;
        private Text _turnBannerText;
        private Text _logText;
        private Text _floatingDmgText;
        private Text _speedBtnText;
        private Text _autoBtnText;
        private readonly Button[] _skillBtns = new Button[4];
        private readonly Text[] _skillBtnTexts = new Text[4];
        private GameObject _resultOverlay;
        private Text _resultTitleText;
        private Text _resultDescText;

        private readonly List<BattlePet> _allies = new List<BattlePet>();
        private readonly List<BattlePet> _enemies = new List<BattlePet>();
        private readonly Dictionary<BattlePet, Transform> _petNodes = new Dictionary<BattlePet, Transform>();
        private readonly Dictionary<BattlePet, Image> _hpBars = new Dictionary<BattlePet, Image>();
        private readonly Dictionary<BattlePet, Image> _rageBars = new Dictionary<BattlePet, Image>();
        private readonly Dictionary<BattlePet, Text> _hpTexts = new Dictionary<BattlePet, Text>();
        private Transform _turnHighlightRing;

        private bool _isAuto = false;
        private float _battleSpeed = 1f;
        private int _roundCount = 1;
        private bool _waitingPlayerInput = false;
        private int _selectedSkillIdx = -1;
        private Coroutine _battleLoopCo;

        // Wide, balanced 2.5D perspective camera that shows all 6 full-body 3D Pokémon clearly!
        private readonly Vector3 _camBasePos = new Vector3(0f, 5.2f, -15.4f);
        private readonly Quaternion _camBaseRot = Quaternion.Euler(14.5f, 0f, 0f);

        private static readonly string[] RivalNames =
        {
            "Red Huyền Thoại", "Cynthia Quán Quân", "Leon Bất Bại", "Steven Đại Sư",
            "Lance Long Vương", "Blue Kình Địch", "N Hoàng Tử", "Giovanni Rocket",
            "Ash Ketchum S1", "Alain Mega X", "Toby Thần Thú", "Mubi Đấu Thần"
        };

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildArenaWorld();
            BuildArenaUI();
            _root.SetActive(false);
            SetArenaRenderActive(false);
        }

        private void OnDestroy()
        {
            SetArenaRenderActive(false);
            if (_arenaWorldRoot != null) Destroy(_arenaWorldRoot);
            if (Instance == this) Instance = null;
        }

        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        public void ForceDisableArenaCamera() => SetArenaRenderActive(false);

        private void SetArenaRenderActive(bool active)
        {
            if (active)
            {
                if (_arenaRT == null)
                {
                    int w = Mathf.Clamp(Screen.width, 800, 1280);
                    int h = Mathf.Clamp(Screen.height, 450, 720);
                    _arenaRT = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32)
                    {
                        name = "PokeArena25D_RT",
                        antiAliasing = 1,
                        filterMode = FilterMode.Bilinear
                    };
                    _arenaRT.Create();
                }
                if (_arenaWorldRoot != null) _arenaWorldRoot.SetActive(true);
                if (_arenaCam != null)
                {
                    _arenaCam.targetTexture = _arenaRT;
                    _arenaCam.enabled = true;
                }
                if (_arenaViewport != null) _arenaViewport.texture = _arenaRT;
            }
            else
            {
                if (_arenaCam != null)
                {
                    _arenaCam.enabled = false;
                    _arenaCam.targetTexture = null;
                }
                if (_arenaViewport != null) _arenaViewport.texture = null;
                if (_arenaRT != null)
                {
                    _arenaRT.Release();
                    Destroy(_arenaRT);
                    _arenaRT = null;
                }
                if (_arenaWorldRoot != null) _arenaWorldRoot.SetActive(false);
            }
        }

        public static void OpenArena3v3()
        {
            if (Instance == null)
            {
                var go = new GameObject("PokeArena25D_Controller");
                DontDestroyOnLoad(go);
                Instance = go.AddComponent<PokeArena25DController>();
            }
            Instance.OpenArena();
        }

        /// <summary>Opens the 3v3 Arena into the Opponent Search / Matchmaking Lobby first.</summary>
        public void OpenArena()
        {
            PokeUiIconHelper.BeginOpenModal("PokeArena25DController");
            if (_battleLoopCo != null) { StopCoroutine(_battleLoopCo); _battleLoopCo = null; }
            if (_matchmakingCo != null) { StopCoroutine(_matchmakingCo); _matchmakingCo = null; }
            ClearDynamicBattleObjects();

            _root.SetActive(true);
            if (_canvas != null) { _canvas.overrideSorting = true; _canvas.sortingOrder = 999; }

            _lobbyRoot.SetActive(true);
            _battleHudRoot.SetActive(false);
            _resultOverlay.SetActive(false);
            SetArenaRenderActive(false); // Zero GPU while browsing opponents

            RefreshMyTeamPreview();
            GenerateOpponents("");
            MubiMusicManager.Instance?.PlayBGM("bgm_event");
        }

        public static void CloseArena()
        {
            if (Instance == null) return;
            if (Instance._battleLoopCo != null) { Instance.StopCoroutine(Instance._battleLoopCo); Instance._battleLoopCo = null; }
            if (Instance._matchmakingCo != null) { Instance.StopCoroutine(Instance._matchmakingCo); Instance._matchmakingCo = null; }
            Instance._waitingPlayerInput = false;
            Instance.ClearDynamicBattleObjects();
            Instance._root.SetActive(false);
            Instance.SetArenaRenderActive(false);
            PokeUiIconHelper.OnModalClosed();
            MubiMusicManager.Instance?.PlayBGM("bgm_town");
        }

        private void BuildArenaWorld()
        {
            _arenaWorldRoot = new GameObject("PokeArena25D_World");
            _arenaWorldRoot.transform.position = new Vector3(0f, -500f, 0f);
            DontDestroyOnLoad(_arenaWorldRoot);

            var camGo = new GameObject("Arena25D_Camera");
            camGo.transform.SetParent(_arenaWorldRoot.transform, false);
            camGo.transform.localPosition = _camBasePos;
            camGo.transform.localRotation = _camBaseRot;
            _arenaCam = camGo.AddComponent<Camera>();
            _arenaCam.fieldOfView = 34f;
            _arenaCam.clearFlags = CameraClearFlags.SolidColor;
            _arenaCam.backgroundColor = new Color(0.03f, 0.06f, 0.14f, 0f);
            _arenaCam.nearClipPlane = 0.2f;
            _arenaCam.farClipPlane = 120f;
            _arenaCam.allowMSAA = false;
            _arenaCam.enabled = false;

            var keyLightGo = new GameObject("KeyLight");
            keyLightGo.transform.SetParent(_arenaWorldRoot.transform, false);
            keyLightGo.transform.localRotation = Quaternion.Euler(42f, -28f, 0f);
            var keyL = keyLightGo.AddComponent<Light>();
            keyL.type = LightType.Directional;
            keyL.intensity = 1.35f;
            keyL.color = new Color(1f, 0.98f, 0.92f);

            // Wide 3D Stadium Floor Platform
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "ArenaStadiumFloor";
            var fCol = floor.GetComponent<Collider>(); if (fCol != null) Destroy(fCol);
            floor.transform.SetParent(_arenaWorldRoot.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            floor.transform.localScale = new Vector3(16.0f, 0.25f, 9.2f);
            var litSh = Resources.Load<Shader>("Shaders/PokeBuiltinLit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            var floorMat = new Material(litSh);
            var groundTex = Resources.Load<Texture2D>("Pokedex/Terrain/poke_ground_cosmic")
                         ?? Resources.Load<Texture2D>("Pokedex/Terrain/poke_ground_meadow");
            if (groundTex != null)
            {
                groundTex.filterMode = FilterMode.Bilinear;
                floorMat.mainTexture = groundTex;
                floorMat.mainTextureScale = new Vector2(4f, 3f);
                if (floorMat.HasProperty("_Color")) floorMat.SetColor("_Color", new Color(0.88f, 0.92f, 1f, 1f));
            }
            else if (floorMat.HasProperty("_Color"))
            {
                floorMat.SetColor("_Color", new Color(0.10f, 0.18f, 0.34f, 1f));
            }
            floor.GetComponent<Renderer>().material = floorMat;

            // Active turn golden indicator ring
            var turnRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            turnRing.name = "ActiveTurnRing";
            var tc = turnRing.GetComponent<Collider>(); if (tc != null) Destroy(tc);
            turnRing.transform.SetParent(_arenaWorldRoot.transform, false);
            turnRing.transform.localScale = new Vector3(2.15f, 0.04f, 2.15f);
            var tMat = new Material(litSh);
            if (tMat.HasProperty("_Color")) tMat.SetColor("_Color", new Color(1f, 0.88f, 0.15f, 1f));
            turnRing.GetComponent<Renderer>().material = tMat;
            turnRing.SetActive(false);
            _turnHighlightRing = turnRing.transform;
        }

        private void BuildArenaUI()
        {
            var cgo = new GameObject("PokeArena25D_Canvas");
            cgo.transform.SetParent(transform, false);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("ArenaRoot", typeof(RectTransform));
            _root.transform.SetParent(cgo.transform, false);
            Stretch(_root.GetComponent<RectTransform>());

            // Background Sky
            var bgGo = new GameObject("ArenaSky", typeof(RectTransform), typeof(RawImage));
            bgGo.transform.SetParent(_root.transform, false);
            var bgImg = bgGo.GetComponent<RawImage>();
            bgImg.texture = Resources.Load<Texture2D>("Pokedex/Backgrounds/mubi_map_sky_bg")
                         ?? Resources.Load<Texture2D>("Pokedex/BG/mubi_map_sky_bg");
            bgImg.color = bgImg.texture != null ? new Color(0.55f, 0.68f, 0.90f, 1f) : new Color(0.05f, 0.10f, 0.22f, 1f);
            bgImg.raycastTarget = false;
            Stretch(bgImg.rectTransform);

            // 3D Stage Viewport
            var vpGo = new GameObject("Arena3DViewport", typeof(RectTransform), typeof(RawImage));
            vpGo.transform.SetParent(_root.transform, false);
            _arenaViewport = vpGo.GetComponent<RawImage>();
            _arenaViewport.raycastTarget = false;
            Stretch(_arenaViewport.rectTransform);

            BuildLobbyUI();
            BuildBattleHudUI();
        }

        // ==================== OPPONENT SEARCH / MATCHMAKING LOBBY ====================
        private void BuildLobbyUI()
        {
            _lobbyRoot = CreatePanel(_root.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.06f, 0.15f, 0.94f));

            var win = new GameObject("LobbyWindow", typeof(RectTransform), typeof(Image));
            win.transform.SetParent(_lobbyRoot.transform, false);
            win.GetComponent<Image>().color = new Color(0.04f, 0.10f, 0.22f, 0.98f);
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f); wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(1200f, 660f);

            // Top bar
            var hdr = CreatePanel(win.transform, new Vector2(0f, 0.89f), new Vector2(1f, 1f), new Color(0.06f, 0.16f, 0.34f, 1f));
            var title = CreateText(hdr.transform, "CHIẾN TRƯỜNG 3v3 3D — TÌM KIẾM ĐỐI THỦ", 21, FontStyle.Bold, new Color(1f, 0.90f, 0.32f), TextAnchor.MiddleLeft);
            SetAnchor(title.rectTransform, new Vector2(0.02f, 0.05f), new Vector2(0.50f, 0.95f));

            _lobbyRankText = CreateText(hdr.transform, "Điểm Rank: 100", 14, FontStyle.Bold, new Color(0.55f, 0.95f, 1f), TextAnchor.MiddleRight);
            SetAnchor(_lobbyRankText.rectTransform, new Vector2(0.52f, 0.05f), new Vector2(0.89f, 0.95f));

            var closeBtn = CreateBtn(hdr.transform, new Vector2(0.91f, 0.14f), new Vector2(0.985f, 0.86f), new Color(0.80f, 0.18f, 0.24f), "THOÁT", out _);
            closeBtn.onClick.AddListener(CloseArena);

            // Left Column: Player's 3-Pet Squad
            var left = CreatePanel(win.transform, new Vector2(0.015f, 0.025f), new Vector2(0.32f, 0.87f), new Color(0.03f, 0.08f, 0.18f, 0.98f));
            var lHdr = CreateText(left.transform, "ĐỘI HÌNH 3 PET CỦA BẠN", 14, FontStyle.Bold, new Color(0.45f, 0.92f, 1f), TextAnchor.MiddleCenter);
            SetAnchor(lHdr.rectTransform, new Vector2(0.03f, 0.89f), new Vector2(0.97f, 0.98f));

            var myTeamGo = new GameObject("MyTeamHost", typeof(RectTransform));
            myTeamGo.transform.SetParent(left.transform, false);
            SetAnchor(myTeamGo.GetComponent<RectTransform>(), new Vector2(0.03f, 0.24f), new Vector2(0.97f, 0.88f));
            _myTeamHost = myTeamGo.transform;

            var editBtn = CreateBtn(left.transform, new Vector2(0.04f, 0.12f), new Vector2(0.96f, 0.22f), new Color(0.14f, 0.50f, 0.88f), "ĐỔI / NÂNG CẤP PET (7-TAB)", out _);
            editBtn.onClick.AddListener(() =>
            {
                CloseArena();
                var petUi = DragonHeraPetUI.Instance ?? FindObjectOfType<DragonHeraPetUI>();
                if (petUi == null)
                {
                    var go = new GameObject("DragonHeraPetUI_Host");
                    DontDestroyOnLoad(go);
                    petUi = go.AddComponent<DragonHeraPetUI>();
                }
                petUi.Open(null, 0);
            });

            var autoMatchBtn = CreateBtn(left.transform, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.105f), new Color(0.92f, 0.48f, 0.08f), "TÌM ĐỐI THỦ TỰ ĐỘNG (GHÉP TRẬN)", out _);
            autoMatchBtn.onClick.AddListener(StartAutoMatchmaking);

            // Right Column: Search Bar + Opponent List
            var right = CreatePanel(win.transform, new Vector2(0.335f, 0.025f), new Vector2(0.985f, 0.87f), new Color(0.03f, 0.08f, 0.18f, 0.98f));

            // Search InputField + Search + Refresh buttons
            var searchBox = CreatePanel(right.transform, new Vector2(0.02f, 0.885f), new Vector2(0.56f, 0.975f), new Color(0.08f, 0.16f, 0.30f, 1f));
            _searchInput = searchBox.AddComponent<InputField>();
            var inpText = CreateText(searchBox.transform, "", 13, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetAnchor(inpText.rectTransform, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.95f));
            var phText = CreateText(searchBox.transform, "Nhập tên đối thủ hoặc hạng (Vàng, Kim Cương, Red...)", 12, FontStyle.Italic, new Color(0.65f, 0.78f, 0.92f), TextAnchor.MiddleLeft);
            SetAnchor(phText.rectTransform, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.95f));
            _searchInput.textComponent = inpText;
            _searchInput.placeholder = phText;

            var searchBtn = CreateBtn(right.transform, new Vector2(0.575f, 0.885f), new Vector2(0.775f, 0.975f), new Color(0.14f, 0.62f, 0.36f), "TÌM KIẾM", out _);
            searchBtn.onClick.AddListener(() => { MubiMusicManager.Instance?.PlaySFX("sfx_click"); GenerateOpponents(_searchInput.text); });

            var refBtn = CreateBtn(right.transform, new Vector2(0.79f, 0.885f), new Vector2(0.98f, 0.975f), new Color(0.20f, 0.42f, 0.72f), "LÀM MỚI", out _);
            refBtn.onClick.AddListener(() => { MubiMusicManager.Instance?.PlaySFX("sfx_click"); _searchInput.text = ""; GenerateOpponents(""); });

            _lobbyStatusText = CreateText(right.transform, "Chọn 1 đối thủ bên dưới hoặc bấm TÌM ĐỐI THỦ TỰ ĐỘNG!", 12, FontStyle.Bold, new Color(1f, 0.92f, 0.45f), TextAnchor.MiddleLeft);
            SetAnchor(_lobbyStatusText.rectTransform, new Vector2(0.02f, 0.815f), new Vector2(0.98f, 0.875f));

            var listHost = new GameObject("OpponentListHost", typeof(RectTransform));
            listHost.transform.SetParent(right.transform, false);
            SetAnchor(listHost.GetComponent<RectTransform>(), new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.805f));
            _opponentListHost = listHost.transform;
        }

        private void RefreshMyTeamPreview()
        {
            if (_lobbyRankText != null)
            {
                int pts = PokePetProgressStore.ArenaPoints;
                string rank = pts >= 800 ? "THẦN THOẠI" : (pts >= 500 ? "ĐẠI CAO THỦ" : (pts >= 300 ? "KIM CƯƠNG" : (pts >= 180 ? "VÀNG" : "BẠC")));
                _lobbyRankText.text = $"Hạng: <color=#FFD700>{rank}</color>  •  Điểm: <color=#66FF88>{pts}</color>";
            }

            if (_myTeamHost == null) return;
            for (int c = _myTeamHost.childCount - 1; c >= 0; c--) Destroy(_myTeamHost.GetChild(c).gameObject);

            int totalPower = 0;
            for (int s = 0; s < 3; s++)
            {
                int rIdx = PokePetProgressStore.GetTeamSlotRosterIndex(s, DragonHeraPetUI.Roster.Length);
                var p = DragonHeraPetUI.Roster[Mathf.Clamp(rIdx, 0, DragonHeraPetUI.Roster.Length - 1)];
                PokePetProgressStore.GetScaledStats(p.slug, p.hp, p.atk, p.def, p.spd, out int hp, out int atk, out _, out _, out int pwr);
                totalPower += pwr;

                float y1 = 0.98f - s * 0.305f;
                float y0 = y1 - 0.28f;
                var card = CreatePanel(_myTeamHost, new Vector2(0f, y0), new Vector2(1f, y1), new Color(0.06f, 0.16f, 0.32f, 0.98f));

                var ico = new GameObject("Head", typeof(RectTransform), typeof(RawImage));
                ico.transform.SetParent(card.transform, false);
                var ri = ico.GetComponent<RawImage>();
                ri.texture = DragonHeraPetUI.LoadPetPortrait(p);
                ri.raycastTarget = false;
                SetAnchor(ri.rectTransform, new Vector2(0.03f, 0.10f), new Vector2(0.28f, 0.90f));

                int lv = PokePetProgressStore.GetLevel(p.slug);
                int st = PokePetProgressStore.GetStars(p.slug);
                int fm = PokePetProgressStore.GetForm(p.slug);
                var txt = CreateText(card.transform,
                    $"<b>Ô {s + 1}: {p.name}</b>\n" +
                    $"<color=#FFD700>Lv.{lv} • {st}★ • {PokePetProgressStore.GetFormLabel(fm)}</color>\n" +
                    $"<color=#66FF88>LC: {pwr:N0} (HP {hp:N0} | ATK {atk:N0})</color>",
                    11, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(txt.rectTransform, new Vector2(0.31f, 0.05f), new Vector2(0.97f, 0.95f));
            }

            var pwrBar = CreatePanel(_myTeamHost, new Vector2(0f, 0f), new Vector2(1f, 0.08f), new Color(0.08f, 0.24f, 0.44f, 1f));
            var pTxt = CreateText(pwrBar.transform, $"TỔNG LỰC CHIẾN ĐỘI: <color=#FFD700>{totalPower:N0}</color>", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(pTxt.rectTransform);
        }

        private void GenerateOpponents(string query)
        {
            _opponents.Clear();
            string q = (query ?? "").Trim().ToLowerInvariant();

            string[] ranks = { "HẠNG ĐỒNG", "HẠNG BẠC", "HẠNG VÀNG", "BẠCH KIM", "KIM CƯƠNG", "ĐẠI CAO THỦ" };
            Color[] rCols = {
                new Color(0.78f, 0.56f, 0.36f),
                new Color(0.78f, 0.86f, 0.96f),
                new Color(1.00f, 0.84f, 0.22f),
                new Color(0.32f, 0.90f, 0.86f),
                new Color(0.45f, 0.65f, 1.00f),
                new Color(1.00f, 0.34f, 0.48f)
            };

            int rosterLen = DragonHeraPetUI.Roster.Length;

            // 1. Live online players currently in the same NRO map/zone!
            try
            {
                if (GameScr.vCharInMap != null)
                {
                    for (int m = 0; m < GameScr.vCharInMap.size() && _opponents.Count < 3; m++)
                    {
                        Char other = (Char)GameScr.vCharInMap.elementAt(m);
                        if (other == null || other.me || other.isPet || other.isMiniPet || string.IsNullOrEmpty(other.cName)) continue;
                        if (!string.IsNullOrEmpty(q) && !other.cName.ToLowerInvariant().Contains(q) && !"online".Contains(q)) continue;
                        int hash = Mathf.Abs(other.cName.GetHashCode());
                        int[] livePicks = { hash % rosterLen, (hash / 7 + 5) % rosterLen, (hash / 13 + 11) % rosterLen };
                        int lvScale = Mathf.Clamp(12 + (int)(other.cPower / 5000000L), 12, 85);
                        int fmScale = lvScale >= 60 ? 2 : (lvScale >= 30 ? 1 : 0);
                        _opponents.Add(new OpponentEntry
                        {
                            trainerName = other.cName,
                            rankLabel = "ONLINE CÙNG KHU",
                            rankColor = new Color(0.22f, 0.96f, 0.48f),
                            rosterIndices = livePicks,
                            levelScale = lvScale,
                            formScale = fmScale,
                            totalPower = Mathf.Max(22000, (int)Mathf.Min(999999f, other.cPower / 100f)),
                            rewardBaChu = 45,
                            rewardCongHuong = 40,
                            rewardDynamax = 90,
                            rewardExp = 16,
                            rewardPoints = 45
                        });
                    }
                }
            }
            catch { }

            // 2. Ranked Trainers / Boss Rivals
            for (int i = 0; i < 6 && _opponents.Count < 6; i++)
            {
                int lvScale = 8 + i * 12;
                int fmScale = i < 2 ? 0 : (i < 4 ? 1 : (i == 4 ? 2 : 3));
                int[] picks = {
                    UnityEngine.Random.Range(0, rosterLen),
                    UnityEngine.Random.Range(0, rosterLen),
                    UnityEngine.Random.Range(0, rosterLen)
                };
                string name = RivalNames[(i * 2 + UnityEngine.Random.Range(0, 2)) % RivalNames.Length] + $" #{100 + UnityEngine.Random.Range(1, 899)}";
                int pwr = 0;
                for (int k = 0; k < 3; k++)
                {
                    var p = DragonHeraPetUI.Roster[picks[k]];
                    float mul = (1f + (lvScale - 1) * 0.045f) * (1f + fmScale * 0.42f);
                    pwr += Mathf.RoundToInt((p.hp / 2 + p.atk * 4 + p.def * 3 + p.spd * 5) * mul);
                }

                var opp = new OpponentEntry
                {
                    trainerName = name,
                    rankLabel = ranks[i],
                    rankColor = rCols[i],
                    rosterIndices = picks,
                    levelScale = lvScale,
                    formScale = fmScale,
                    totalPower = pwr,
                    rewardBaChu = 20 + i * 15,
                    rewardCongHuong = 15 + i * 15,
                    rewardDynamax = 35 + i * 30,
                    rewardExp = 8 + i * 5,
                    rewardPoints = 25 + i * 15
                };

                if (string.IsNullOrEmpty(q) || opp.trainerName.ToLowerInvariant().Contains(q) || opp.rankLabel.ToLowerInvariant().Contains(q))
                    _opponents.Add(opp);
            }

            if (_opponents.Count == 0)
            {
                // Always provide a direct custom-named rival matching the search query!
                _opponents.Add(new OpponentEntry
                {
                    trainerName = string.IsNullOrEmpty(query) ? "Đối Thủ Bí Ẩn" : query.Trim(),
                    rankLabel = "KHIÊU CHIẾN RIÊNG",
                    rankColor = new Color(1f, 0.84f, 0.22f),
                    rosterIndices = new[] { UnityEngine.Random.Range(0, rosterLen), UnityEngine.Random.Range(0, rosterLen), UnityEngine.Random.Range(0, rosterLen) },
                    levelScale = 22,
                    formScale = 1,
                    totalPower = 48000,
                    rewardBaChu = 45,
                    rewardCongHuong = 40,
                    rewardDynamax = 90,
                    rewardExp = 15,
                    rewardPoints = 50
                });
            }

            RebuildOpponentCards();
        }

        private void RebuildOpponentCards()
        {
            if (_opponentListHost == null) return;
            for (int c = _opponentListHost.childCount - 1; c >= 0; c--) Destroy(_opponentListHost.GetChild(c).gameObject);

            int count = Mathf.Min(6, _opponents.Count);
            float step = 1f / 6f;
            for (int i = 0; i < count; i++)
            {
                var opp = _opponents[i];
                float y1 = 1f - i * step;
                float y0 = y1 - step + 0.015f;

                var row = CreatePanel(_opponentListHost, new Vector2(0f, y0), new Vector2(1f, y1), new Color(0.06f, 0.15f, 0.30f, 0.98f));
                CreatePanel(row.transform, new Vector2(0f, 0f), new Vector2(0.012f, 1f), opp.rankColor);

                // Opponent Info
                var info = CreateText(row.transform,
                    $"<b>{opp.trainerName}</b>  <color=#{ColorUtility.ToHtmlStringRGB(opp.rankColor)}>[{opp.rankLabel}]</color>\n" +
                    $"<color=#FFD700>Lực chiến: {opp.totalPower:N0}</color>  •  <color=#66FF88>Thưởng: +{opp.rewardBaChu} BC, +{opp.rewardCongHuong} CH, +{opp.rewardDynamax} DMax</color>",
                    11, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(info.rectTransform, new Vector2(0.025f, 0.05f), new Vector2(0.54f, 0.95f));

                // 3 Rival Pet Mini Portraits
                for (int k = 0; k < 3; k++)
                {
                    var p = DragonHeraPetUI.Roster[Mathf.Clamp(opp.rosterIndices[k], 0, DragonHeraPetUI.Roster.Length - 1)];
                    var ico = new GameObject("OppPet_" + k, typeof(RectTransform), typeof(RawImage));
                    ico.transform.SetParent(row.transform, false);
                    var ri = ico.GetComponent<RawImage>();
                    ri.texture = DragonHeraPetUI.LoadPetPortrait(p);
                    ri.raycastTarget = false;
                    float x0 = 0.55f + k * 0.088f;
                    SetAnchor(ri.rectTransform, new Vector2(x0, 0.10f), new Vector2(x0 + 0.080f, 0.90f));
                }

                var fightBtn = CreateBtn(row.transform, new Vector2(0.83f, 0.14f), new Vector2(0.985f, 0.86f), new Color(0.88f, 0.24f, 0.32f), "KHIÊU CHIẾN", out _);
                fightBtn.onClick.AddListener(() =>
                {
                    MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    StartBattleAgainst(opp);
                });
            }
        }

        private void StartAutoMatchmaking()
        {
            if (_matchmakingCo != null) StopCoroutine(_matchmakingCo);
            _matchmakingCo = StartCoroutine(CoAutoMatchmaking());
        }

        private IEnumerator CoAutoMatchmaking()
        {
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            for (int step = 0; step < 3; step++)
            {
                if (_lobbyStatusText != null)
                    _lobbyStatusText.text = $"<color=#44EEFF>Đang quét tìm đối thủ 3v3 phù hợp lực chiến{new string('.', step + 1)}</color>";
                yield return new WaitForSecondsRealtime(0.4f);
            }
            if (_opponents.Count == 0) GenerateOpponents("");
            var chosen = _opponents[UnityEngine.Random.Range(0, _opponents.Count)];
            if (_lobbyStatusText != null)
                _lobbyStatusText.text = $"<color=#66FF88>ĐÃ TÌM THẤY ĐỐI THỦ: {chosen.trainerName} ({chosen.rankLabel}) — Đang vào sân đấu!</color>";
            yield return new WaitForSecondsRealtime(0.45f);
            StartBattleAgainst(chosen);
        }

        // ==================== 3v3 BATTLE HUD ====================
        private void BuildBattleHudUI()
        {
            _battleHudRoot = new GameObject("BattleHudRoot", typeof(RectTransform));
            _battleHudRoot.transform.SetParent(_root.transform, false);
            Stretch(_battleHudRoot.GetComponent<RectTransform>());

            var topBar = CreatePanel(_battleHudRoot.transform, new Vector2(0f, 0.91f), new Vector2(1f, 1f), new Color(0.03f, 0.08f, 0.18f, 0.86f));
            _turnBannerText = CreateText(topBar.transform, "ĐẤU TRƯỜNG 3v3 3D — HIỆP 1", 20, FontStyle.Bold, new Color(1f, 0.90f, 0.36f), TextAnchor.MiddleCenter);
            Stretch(_turnBannerText.rectTransform);

            var spdBtn = CreateBtn(topBar.transform, new Vector2(0.015f, 0.14f), new Vector2(0.115f, 0.86f), new Color(0.12f, 0.36f, 0.68f), "TỐC ĐỘ 1x", out _speedBtnText);
            spdBtn.onClick.AddListener(() => {
                _battleSpeed = _battleSpeed < 1.5f ? 2f : 1f;
                _speedBtnText.text = $"TỐC ĐỘ {(int)_battleSpeed}x";
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
            });

            var autoBtn = CreateBtn(topBar.transform, new Vector2(0.125f, 0.14f), new Vector2(0.24f, 0.86f), new Color(0.16f, 0.56f, 0.32f), "TỰ ĐÁNH: TẮT", out _autoBtnText);
            autoBtn.onClick.AddListener(() => {
                _isAuto = !_isAuto;
                _autoBtnText.text = _isAuto ? "TỰ ĐÁNH: BẬT" : "TỰ ĐÁNH: TẮT";
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
            });

            var backBtn = CreateBtn(topBar.transform, new Vector2(0.79f, 0.14f), new Vector2(0.895f, 0.86f), new Color(0.20f, 0.42f, 0.72f), "SẢNH TÌM", out _);
            backBtn.onClick.AddListener(OpenArena);

            var exitBtn = CreateBtn(topBar.transform, new Vector2(0.905f, 0.14f), new Vector2(0.985f, 0.86f), new Color(0.78f, 0.18f, 0.22f), "THOÁT", out _);
            exitBtn.onClick.AddListener(CloseArena);

            var logBar = CreatePanel(_battleHudRoot.transform, new Vector2(0.26f, 0.835f), new Vector2(0.74f, 0.90f), new Color(0.02f, 0.06f, 0.14f, 0.78f));
            logBar.GetComponent<Image>().raycastTarget = false;
            _logText = CreateText(logBar.transform, "Chuẩn bị giao tranh 3v3...", 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_logText.rectTransform);

            // Floating damage callout in upper-center
            _floatingDmgText = CreateText(_battleHudRoot.transform, "", 28, FontStyle.Bold, new Color(1f, 0.88f, 0.20f), TextAnchor.MiddleCenter);
            SetAnchor(_floatingDmgText.rectTransform, new Vector2(0.30f, 0.62f), new Vector2(0.70f, 0.76f));

            // Bottom 4 Skill Buttons (Full width centered, cleanly below 3D models)
            var skillPanel = CreatePanel(_battleHudRoot.transform, new Vector2(0.14f, 0.015f), new Vector2(0.86f, 0.155f), new Color(0.03f, 0.08f, 0.20f, 0.88f));
            Color[] btnColors = {
                new Color(0.14f, 0.44f, 0.78f),
                new Color(0.16f, 0.58f, 0.40f),
                new Color(0.54f, 0.28f, 0.78f),
                new Color(0.90f, 0.48f, 0.08f)
            };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                float x0 = 0.015f + i * 0.246f;
                float x1 = x0 + 0.232f;
                _skillBtns[i] = CreateBtn(skillPanel.transform, new Vector2(x0, 0.10f), new Vector2(x1, 0.90f), btnColors[i], "KỸ NĂNG " + (i + 1), out _skillBtnTexts[i]);
                _skillBtns[i].onClick.AddListener(() => {
                    if (_waitingPlayerInput) { _selectedSkillIdx = idx; _waitingPlayerInput = false; }
                });
            }

            // Victory / Defeat Overlay
            _resultOverlay = CreatePanel(_root.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.04f, 0.10f, 0.88f));
            var resBox = CreatePanel(_resultOverlay.transform, new Vector2(0.24f, 0.22f), new Vector2(0.76f, 0.78f), new Color(0.06f, 0.16f, 0.34f, 0.98f));
            _resultTitleText = CreateText(resBox.transform, "CHIẾN THẮNG!", 30, FontStyle.Bold, new Color(1f, 0.88f, 0.25f), TextAnchor.UpperCenter);
            SetAnchor(_resultTitleText.rectTransform, new Vector2(0.05f, 0.68f), new Vector2(0.95f, 0.94f));

            _resultDescText = CreateText(resBox.transform, "", 16, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchor(_resultDescText.rectTransform, new Vector2(0.06f, 0.28f), new Vector2(0.94f, 0.66f));

            var replayBtn = CreateBtn(resBox.transform, new Vector2(0.08f, 0.08f), new Vector2(0.47f, 0.23f), new Color(0.16f, 0.65f, 0.35f), "TÌM ĐỐI THỦ MỚI", out _);
            replayBtn.onClick.AddListener(OpenArena);

            var doneBtn = CreateBtn(resBox.transform, new Vector2(0.53f, 0.08f), new Vector2(0.92f, 0.23f), new Color(0.80f, 0.20f, 0.24f), "VỀ BẢN ĐỒ", out _);
            doneBtn.onClick.AddListener(CloseArena);
            _resultOverlay.SetActive(false);
            _battleHudRoot.SetActive(false);
        }

        private BattlePet BuildPlayerPet(int rosterIdx, int slotIndex)
        {
            var p = DragonHeraPetUI.Roster[Mathf.Clamp(rosterIdx, 0, DragonHeraPetUI.Roster.Length - 1)];
            int lv = PokePetProgressStore.GetLevel(p.slug);
            int fm = PokePetProgressStore.GetForm(p.slug);
            PokePetProgressStore.GetScaledStats(p.slug, p.hp, p.atk, p.def, p.spd, out int hp, out int atk, out int def, out int spd, out _);
            return new BattlePet
            {
                slug = p.slug,
                skillKey = PokePetProgressStore.ResolveSkillKey(p.slug),
                modelKey = DragonHeraPetUI.GetModelKeyForForm(p, fm),
                displayName = $"{p.name} Lv.{lv}",
                tierTag = PokePetProgressStore.GetFormLabel(fm),
                themeColor = p.tierColor,
                maxHp = hp * 4,
                hp = hp * 4,
                atk = atk,
                def = def,
                speed = spd,
                rage = 50,
                form = fm,
                isPlayerSide = true,
                slotIndex = slotIndex
            };
        }

        private BattlePet BuildRivalPet(int rosterIdx, int lv, int fm, int slotIndex)
        {
            var p = DragonHeraPetUI.Roster[Mathf.Clamp(rosterIdx, 0, DragonHeraPetUI.Roster.Length - 1)];
            float mul = (1f + (lv - 1) * 0.045f) * (1f + fm * 0.40f);
            int hp = Mathf.RoundToInt(p.hp * mul);
            int atk = Mathf.RoundToInt(p.atk * mul * 0.85f);
            int def = Mathf.RoundToInt(p.def * mul);
            int spd = Mathf.RoundToInt(p.spd * (1f + lv * 0.01f));
            return new BattlePet
            {
                slug = p.slug,
                skillKey = PokePetProgressStore.ResolveSkillKey(p.slug),
                modelKey = DragonHeraPetUI.GetModelKeyForForm(p, fm),
                displayName = $"{p.name} Lv.{lv}",
                tierTag = PokePetProgressStore.GetFormLabel(fm),
                themeColor = p.tierColor,
                maxHp = hp * 4,
                hp = hp * 4,
                atk = atk,
                def = def,
                speed = spd,
                rage = 40,
                form = fm,
                isPlayerSide = false,
                slotIndex = slotIndex
            };
        }

        private void StartBattleAgainst(OpponentEntry opp)
        {
            _activeOpponent = opp;
            if (_battleLoopCo != null) StopCoroutine(_battleLoopCo);
            ClearDynamicBattleObjects();

            _lobbyRoot.SetActive(false);
            _battleHudRoot.SetActive(true);
            _resultOverlay.SetActive(false);
            SetArenaRenderActive(true);
            _roundCount = 1;

            _allies.Clear();
            for (int s = 0; s < 3; s++)
            {
                int rIdx = PokePetProgressStore.GetTeamSlotRosterIndex(s, DragonHeraPetUI.Roster.Length);
                _allies.Add(BuildPlayerPet(rIdx, s));
            }

            _enemies.Clear();
            for (int s = 0; s < 3; s++)
            {
                _enemies.Add(BuildRivalPet(opp.rosterIndices[s], opp.levelScale, opp.formScale, s));
            }

            Spawn3v3StageUnits();
            MubiMusicManager.Instance?.PlayBGM("bgm_battle");
            _battleLoopCo = StartCoroutine(CoBattleLoop());
        }

        private void ClearDynamicBattleObjects()
        {
            foreach (var kv in _petNodes) if (kv.Value != null) Destroy(kv.Value.gameObject);
            _petNodes.Clear();
            foreach (var kv in _hpBars) if (kv.Value != null && kv.Value.transform.parent != null && kv.Value.transform.parent.parent != null)
                Destroy(kv.Value.transform.parent.parent.gameObject);
            _hpBars.Clear(); _rageBars.Clear(); _hpTexts.Clear();
            if (_turnHighlightRing != null) _turnHighlightRing.gameObject.SetActive(false);
            if (_floatingDmgText != null) _floatingDmgText.text = "";
        }

        private void Spawn3v3StageUnits()
        {
            // Clean staggered 3v3 V-formation fully visible in the center of the camera!
            Vector3[] allyPos = { new Vector3(-4.2f, 0.04f, 1.8f), new Vector3(-2.4f, 0.04f, 0.0f), new Vector3(-4.2f, 0.04f, -1.8f) };
            Vector3[] enemyPos = { new Vector3(4.2f, 0.04f, 1.8f), new Vector3(2.4f, 0.04f, 0.0f), new Vector3(4.2f, 0.04f, -1.8f) };

            // Compact top-left & top-right HP bars (never overlapping the 3D Pokémon below!)
            for (int i = 0; i < 3; i++)
            {
                SpawnUnit(_allies[i], allyPos[i], new Vector2(0.01f, 0.80f - i * 0.095f));
                SpawnUnit(_enemies[i], enemyPos[i], new Vector2(0.77f, 0.80f - i * 0.095f));
            }
        }

        private void SpawnUnit(BattlePet pet, Vector3 localPos, Vector2 hudAnchor)
        {
            var node = new GameObject("PetUnit_" + pet.slug + "_" + pet.slotIndex);
            node.transform.SetParent(_arenaWorldRoot.transform, false);
            node.transform.localPosition = localPos;
            // PMOD models face -Z, so -90° makes Left Allies face Right (+X) and +90° makes Right Enemies face Left (-X)!
            node.transform.localRotation = Quaternion.Euler(0f, pet.isPlayerSide ? -90f : 90f, 0f);

            // Pedestal ring
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            var ringCol = ring.GetComponent<Collider>(); if (ringCol != null) Destroy(ringCol);
            ring.transform.SetParent(node.transform, false);
            ring.transform.localScale = new Vector3(1.50f, 0.03f, 1.50f);
            var litSh = Resources.Load<Shader>("Shaders/PokeBuiltinLit") ?? Shader.Find("Sprites/Default");
            var rMat = new Material(litSh);
            if (rMat.HasProperty("_Color")) rMat.SetColor("_Color", pet.themeColor);
            ring.GetComponent<Renderer>().material = rMat;

            // Load REAL normalized animated 3D Pokémon model
            GameObject spawned3D = null;
            try
            {
                var loader = Pokedex3DStageController.Instance ?? FindObjectOfType<Pokedex3DStageController>();
                if (loader == null)
                {
                    var loaderGo = new GameObject("Mubi_CosmicPokedex3DStage");
                    DontDestroyOnLoad(loaderGo);
                    loader = loaderGo.AddComponent<Pokedex3DStageController>();
                }
                if (!string.IsNullOrEmpty(pet.modelKey))
                {
                    string rarityTag = PokePetProgressStore.GetFormRarityTag(pet.form);
                    spawned3D = loader.LoadPokemonIntoExternalParent(pet.modelKey, node.transform, 0, rarityTag, null, 0.80f);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[PokeArena25D] 3D model load note: " + ex.Message);
            }

            if (spawned3D == null)
            {
                var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                var bc = body.GetComponent<Collider>(); if (bc != null) Destroy(bc);
                body.transform.SetParent(node.transform, false);
                body.transform.localPosition = new Vector3(0f, 0.85f, 0f);
                body.transform.localScale = new Vector3(0.75f, 0.85f, 0.75f);
                body.GetComponent<Renderer>().material = rMat;
            }

            _petNodes[pet] = node.transform;

            // Compact top corner HP/Rage card
            var card = CreatePanel(_battleHudRoot.transform, hudAnchor, hudAnchor + new Vector2(0.22f, 0.088f), new Color(0.04f, 0.11f, 0.24f, 0.86f));
            card.GetComponent<Image>().raycastTarget = false;
            var nameTxt = CreateText(card.transform, $"[{pet.tierTag}] {pet.displayName}", 11, FontStyle.Bold, pet.themeColor, TextAnchor.UpperLeft);
            SetAnchor(nameTxt.rectTransform, new Vector2(0.04f, 0.54f), new Vector2(0.96f, 0.96f));

            var hpBg = CreatePanel(card.transform, new Vector2(0.04f, 0.25f), new Vector2(0.96f, 0.52f), new Color(0.15f, 0.05f, 0.08f, 1f));
            hpBg.GetComponent<Image>().raycastTarget = false;
            var hpFillGo = new GameObject("HPFill", typeof(RectTransform), typeof(Image));
            hpFillGo.transform.SetParent(hpBg.transform, false);
            var hpImg = hpFillGo.GetComponent<Image>();
            hpImg.color = pet.isPlayerSide ? new Color(0.18f, 0.85f, 0.40f) : new Color(0.92f, 0.25f, 0.28f);
            hpImg.type = Image.Type.Filled; hpImg.fillMethod = Image.FillMethod.Horizontal; hpImg.fillAmount = 1f;
            hpImg.raycastTarget = false;
            Stretch(hpImg.rectTransform);
            _hpBars[pet] = hpImg;

            var hpNum = CreateText(hpBg.transform, $"{pet.hp:N0}/{pet.maxHp:N0}", 10, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(hpNum.rectTransform);
            _hpTexts[pet] = hpNum;

            var rageBg = CreatePanel(card.transform, new Vector2(0.04f, 0.07f), new Vector2(0.96f, 0.20f), new Color(0.10f, 0.10f, 0.16f, 1f));
            rageBg.GetComponent<Image>().raycastTarget = false;
            var rageFillGo = new GameObject("RageFill", typeof(RectTransform), typeof(Image));
            rageFillGo.transform.SetParent(rageBg.transform, false);
            var rageImg = rageFillGo.GetComponent<Image>();
            rageImg.color = new Color(1f, 0.78f, 0.12f);
            rageImg.type = Image.Type.Filled; rageImg.fillMethod = Image.FillMethod.Horizontal; rageImg.fillAmount = pet.rage / 100f;
            rageImg.raycastTarget = false;
            Stretch(rageImg.rectTransform);
            _rageBars[pet] = rageImg;
        }

        private IEnumerator CoBattleLoop()
        {
            while (HasAlive(_allies) && HasAlive(_enemies))
            {
                string oppTitle = _activeOpponent != null ? $" vs {_activeOpponent.trainerName}" : "";
                _turnBannerText.text = $"ĐẤU TRƯỜNG 3v3 3D{oppTitle} — HIỆP {_roundCount}";

                var order = new List<BattlePet>();
                foreach (var p in _allies) if (p.IsAlive) order.Add(p);
                foreach (var p in _enemies) if (p.IsAlive) order.Add(p);
                order.Sort((a, b) => b.speed.CompareTo(a.speed));

                foreach (var actor in order)
                {
                    if (!actor.IsAlive || !HasAlive(_allies) || !HasAlive(_enemies)) continue;

                    // Position active golden ring under acting 3D Pokémon
                    if (_turnHighlightRing != null && _petNodes.TryGetValue(actor, out var aNode))
                    {
                        _turnHighlightRing.gameObject.SetActive(true);
                        _turnHighlightRing.localPosition = new Vector3(aNode.localPosition.x, 0.02f, aNode.localPosition.z);
                    }

                    int skillIdx = 0;
                    if (actor.isPlayerSide && !_isAuto)
                    {
                        UpdateSkillButtons(actor);
                        _logText.text = $"Lượt của <color=#FFD700>{actor.displayName}</color> — Chọn kỹ năng bên dưới!";
                        _waitingPlayerInput = true;
                        _selectedSkillIdx = -1;
                        while (_waitingPlayerInput && !_isAuto) yield return null;
                        skillIdx = _selectedSkillIdx >= 0 ? _selectedSkillIdx : (actor.rage >= 100 ? 3 : UnityEngine.Random.Range(0, 3));
                    }
                    else
                    {
                        skillIdx = actor.rage >= 100 ? 3 : UnityEngine.Random.Range(0, 3);
                        yield return new WaitForSecondsRealtime(0.42f / _battleSpeed);
                    }

                    yield return StartCoroutine(CoExecuteSkill(actor, skillIdx));
                    yield return new WaitForSecondsRealtime(0.35f / _battleSpeed);
                }
                _roundCount++;
            }

            if (_turnHighlightRing != null) _turnHighlightRing.gameObject.SetActive(false);

            bool won = HasAlive(_allies);
            _resultOverlay.SetActive(true);
            if (won && _activeOpponent != null)
            {
                float rMul = PokeLiveConfigManager.Current?.progression != null ? Mathf.Max(0.1f, PokeLiveConfigManager.Current.progression.arenaRewardMult) : 1f;
                int rBc = Mathf.RoundToInt(_activeOpponent.rewardBaChu * rMul);
                int rCh = Mathf.RoundToInt(_activeOpponent.rewardCongHuong * rMul);
                int rDm = Mathf.RoundToInt(_activeOpponent.rewardDynamax * rMul);
                int rExp = Mathf.RoundToInt(_activeOpponent.rewardExp * rMul);
                PokePetProgressStore.ShardsBaChu += rBc;
                PokePetProgressStore.ShardsCongHuong += rCh;
                PokePetProgressStore.ShardsDynamax += rDm;
                PokePetProgressStore.ExpStones += rExp;
                PokePetProgressStore.ArenaPoints += _activeOpponent.rewardPoints;

                _resultTitleText.text = "CHIẾN THẮNG ĐẤU TRƯỜNG 3v3!";
                _resultDescText.text =
                    $"Hạ gục <b>{_activeOpponent.trainerName}</b> sau {_roundCount} hiệp!\n\n" +
                    $"<color=#FFD700>+{rBc} Mảnh Bá Chủ</color>  •  <color=#FF88EE>+{rCh} Mảnh Cộng Hưởng</color>\n" +
                    $"<color=#FF5566>+{rDm} Mảnh Dynamax</color>  •  <color=#66FF88>+{rExp} Đá EXP & +{_activeOpponent.rewardPoints} Điểm Rank</color>";
            }
            else
            {
                _resultTitleText.text = "THẤT BẠI — HÃY NÂNG CẤP TRONG PET 7-TAB!";
                _resultDescText.text = "Đối thủ quá mạnh! Hãy vào Pet 7-Tab nâng Cấp, Thân Mật, Kỹ Năng, Trang Bị, Huấn Luyện, Tiến Hoá & Gen rồi phục thù!";
            }
            MubiMusicManager.Instance?.PlayBGM(won ? "bgm_victory" : "bgm_town");
        }

        private void UpdateSkillButtons(BattlePet p)
        {
            var kit = PokeMonPetSkillsDB.Get(p.skillKey);
            for (int i = 0; i < 4; i++)
            {
                bool canUse = (i < 3) || (p.rage >= 100);
                _skillBtns[i].interactable = canUse;
                var sk = kit.skills[i];
                int skLv = p.isPlayerSide ? PokePetProgressStore.GetSkillLevel(p.slug, i) : 1;
                string suffix = (i == 3) ? $"\n<color=#FFD700>(Nộ {p.rage}%)</color>" : $" <size=10>Lv.{skLv}</size>";
                _skillBtnTexts[i].text = $"{sk.name}{suffix}\n<size=10>{sk.element} • {sk.effectNote}</size>";
            }
        }

        private IEnumerator CoExecuteSkill(BattlePet actor, int skillIdx)
        {
            var targetsPool = actor.isPlayerSide ? _enemies : _allies;
            var aliveTargets = targetsPool.FindAll(t => t.IsAlive);
            if (aliveTargets.Count == 0) yield break;

            var kit = PokeMonPetSkillsDB.Get(actor.skillKey);
            var sk = kit.skills[Mathf.Clamp(skillIdx, 0, 3)];
            bool isUltimate = (skillIdx == 3 && actor.rage >= 100);
            bool isAoE = (sk.isAoE || isUltimate);
            var targets = isAoE ? aliveTargets : new List<BattlePet> { aliveTargets[UnityEngine.Random.Range(0, aliveTargets.Count)] };

            _logText.text = $"<b>{actor.displayName}</b> tung chiêu <color=#00E5FF>{sk.name}</color> (Hệ {sk.element})!";

            // 3D Dash forward toward target
            var node = _petNodes[actor];
            Vector3 origPos = node.localPosition;
            Vector3 dashPos = origPos + new Vector3(actor.isPlayerSide ? 2.1f : -2.1f, isUltimate ? 0.55f : 0.15f, 0f);
            float t = 0f;
            while (t < 0.20f)
            {
                t += Time.unscaledDeltaTime * _battleSpeed;
                node.localPosition = Vector3.Lerp(origPos, dashPos, t / 0.20f);
                if (isUltimate) _arenaCam.fieldOfView = Mathf.Lerp(34f, 28f, t / 0.20f);
                yield return null;
            }

            // Fire REAL 3D Elemental Skill VFX directly between 3D attacker & 3D targets!
            MubiMusicManager.Instance?.PlaySFX(isUltimate ? "sfx_evolve" : "sfx_skill_0" + (skillIdx + 1));
            foreach (var tgt in targets)
            {
                if (_petNodes.TryGetValue(tgt, out var tNode))
                {
                    PokeSkillVfx3DRuntime.Ensure().SpawnSkill3D(
                        _arenaWorldRoot.transform,
                        node.localPosition,
                        tNode.localPosition,
                        sk.element,
                        kit.themeColor,
                        skillIdx,
                        isUltimate,
                        0,
                        _battleSpeed);
                }
            }

            if (isUltimate) actor.rage = 0;
            else actor.rage = Mathf.Min(100, actor.rage + 35);

            int skLv = actor.isPlayerSide ? PokePetProgressStore.GetSkillLevel(actor.slug, skillIdx) : 1;
            float lvBoost = 1f + (skLv - 1) * 0.08f;
            int hitTicks = isUltimate ? 4 : (isAoE ? 3 : 2);
            int totalDmgShown = 0;
            bool anyCrit = false;

            // Real-time multi-hit damage cascade right over each hit 3D Pokémon!
            for (int tick = 0; tick < hitTicks; tick++)
            {
                bool isFinalTick = (tick == hitTicks - 1);
                foreach (var tgt in targets)
                {
                    if (!tgt.IsAlive) continue;
                    var progCfg = PokeLiveConfigManager.Current?.progression;
                    float liveCritP = progCfg != null ? Mathf.Clamp01(progCfg.arenaCritChance / 100f) : 0.24f;
                    float liveCritMul = progCfg != null ? Mathf.Max(1.0f, progCfg.arenaCritMult) : 1.85f;
                    float liveDmgMul = progCfg != null ? Mathf.Max(0.1f, progCfg.arenaSkillDmgMult) : 1.0f;
                    bool crit = UnityEngine.Random.value < (isFinalTick ? Mathf.Min(0.95f, liveCritP * 1.35f) : liveCritP);
                    if (crit) anyCrit = true;

                    float baseFull = actor.atk * sk.dmgMult * lvBoost * liveDmgMul * UnityEngine.Random.Range(0.92f, 1.08f);
                    int tickDmg = Mathf.Max(120, Mathf.RoundToInt((baseFull / hitTicks) * (isFinalTick ? 1.25f : 0.90f) * (crit ? liveCritMul : 1f)));
                    totalDmgShown += tickDmg;

                    tgt.hp = Mathf.Max(0, tgt.hp - tickDmg);
                    tgt.rage = Mathf.Min(100, tgt.rage + (isFinalTick ? 12 : 4));
                    RefreshUnitHUD(tgt);

                    // Spawn real-time animated floating damage popup directly over this hit 3D Pokémon!
                    SpawnFloatingDamageOverUnit(tgt, tickDmg, crit, sk.element, kit.themeColor, tick);

                    // 3D Impact Recoil + 2D screen hit-burst flash
                    if (_petNodes.TryGetValue(tgt, out var tNode) && tNode != null)
                    {
                        StartCoroutine(CoHitRecoil(tNode, tgt.isPlayerSide ? -0.36f : 0.36f));
                        if (_arenaCam != null)
                        {
                            Vector3 vp = _arenaCam.WorldToViewportPoint(tNode.position + Vector3.up * 0.9f);
                            MubiSkillVFXManager.Instance?.PlaySkillBurst(sk.name + "_" + tick, new Vector2(Mathf.Clamp01(vp.x), Mathf.Clamp01(vp.y)), kit.themeColor);
                        }
                        if (!tgt.IsAlive) tNode.gameObject.SetActive(false);
                    }
                }

                if (_floatingDmgText != null)
                    _floatingDmgText.text = (anyCrit ? "<color=#FF4455>★ BẠO KÍCH! </color>" : "<color=#FFD700>SÁT THƯƠNG: </color>") + $"<color=#FFFFFF>-{totalDmgShown:N0} HP</color>";

                // Brief impact camera punch on every hit tick!
                if (_arenaCam != null)
                    _arenaCam.transform.localPosition = _camBasePos + UnityEngine.Random.insideUnitSphere * (isUltimate ? 0.24f : 0.11f);

                yield return new WaitForSecondsRealtime(0.11f / _battleSpeed);
            }

            RefreshUnitHUD(actor);

            // Smooth camera settle + return attacker to formation
            float sh = 0f;
            while (sh < 0.22f)
            {
                sh += Time.unscaledDeltaTime * _battleSpeed;
                float u = Mathf.Clamp01(sh / 0.22f);
                _arenaCam.transform.localPosition = Vector3.Lerp(_arenaCam.transform.localPosition, _camBasePos, u);
                _arenaCam.fieldOfView = Mathf.Lerp(_arenaCam.fieldOfView, 34f, u);
                node.localPosition = Vector3.Lerp(dashPos, origPos, u);
                yield return null;
            }
            _arenaCam.transform.localPosition = _camBasePos;
            _arenaCam.fieldOfView = 34f;
            node.localPosition = origPos;
            if (_floatingDmgText != null) _floatingDmgText.text = "";
        }

        private IEnumerator CoHitRecoil(Transform tNode, float kickX)
        {
            if (tNode == null) yield break;
            Vector3 rest = tNode.localPosition;
            Vector3 kicked = rest + new Vector3(kickX, 0.12f, 0f);
            float e = 0f;
            while (e < 0.14f)
            {
                if (tNode == null) yield break;
                e += Time.unscaledDeltaTime * _battleSpeed;
                float u = Mathf.Clamp01(e / 0.14f);
                tNode.localPosition = u < 0.4f ? Vector3.Lerp(rest, kicked, u / 0.4f) : Vector3.Lerp(kicked, rest, (u - 0.4f) / 0.6f);
                yield return null;
            }
            if (tNode != null) tNode.localPosition = rest;
        }

        private void SpawnFloatingDamageOverUnit(BattlePet tgt, int dmg, bool crit, string element, Color elemCol, int tickIdx)
        {
            if (_battleHudRoot == null || _arenaCam == null) return;
            if (!_petNodes.TryGetValue(tgt, out var tNode) || tNode == null) return;

            Vector3 vp = _arenaCam.WorldToViewportPoint(tNode.position + Vector3.up * 1.45f);
            float vx = Mathf.Clamp(vp.x + UnityEngine.Random.Range(-0.045f, 0.045f), 0.10f, 0.90f);
            float vy = Mathf.Clamp(vp.y + tickIdx * 0.032f, 0.22f, 0.84f);

            var go = new GameObject("FloatDmg_" + tickIdx, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(_battleHudRoot.transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(vx, vy);
            rt.anchorMax = new Vector2(vx, vy);
            rt.sizeDelta = new Vector2(320f, 64f);
            rt.anchoredPosition = Vector2.zero;

            var txt = go.GetComponent<Text>();
            txt.font = MubiTheme.DefaultFont;
            txt.fontSize = crit ? 32 : 24;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.supportRichText = true;
            txt.raycastTarget = false;
            txt.color = crit ? new Color(1f, 0.30f, 0.24f, 1f) : Color.Lerp(Color.white, elemCol, 0.35f);
            txt.text = crit
                ? $"<color=#FFE044>★ BẠO KÍCH!</color>\n-{dmg:N0}"
                : $"-{dmg:N0}";

            var ol = go.AddComponent<Outline>();
            ol.effectColor = new Color(0.02f, 0.03f, 0.08f, 0.96f);
            ol.effectDistance = new Vector2(2f, -2f);

            StartCoroutine(CoAnimateFloatingDamage(rt, txt, crit));
        }

        private IEnumerator CoAnimateFloatingDamage(RectTransform rt, Text txt, bool crit)
        {
            float dur = 0.88f;
            float e = 0f;
            Vector2 start = Vector2.zero;
            Vector2 end = new Vector2(0f, crit ? 92f : 68f);
            Color baseCol = txt != null ? txt.color : Color.white;
            while (e < dur)
            {
                if (rt == null || txt == null) yield break;
                e += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(e / dur);
                float ease = 1f - Mathf.Pow(1f - u, 3f);
                rt.anchoredPosition = Vector2.Lerp(start, end, ease);
                float sc = u < 0.18f ? Mathf.Lerp(0.6f, crit ? 1.32f : 1.12f, u / 0.18f) : Mathf.Lerp(crit ? 1.32f : 1.12f, 0.94f, (u - 0.18f) / 0.82f);
                rt.localScale = Vector3.one * sc;
                if (u > 0.65f)
                {
                    var c = baseCol;
                    c.a = Mathf.Clamp01(1f - (u - 0.65f) / 0.35f);
                    txt.color = c;
                }
                yield return null;
            }
            if (rt != null) Destroy(rt.gameObject);
        }

        private void RefreshUnitHUD(BattlePet p)
        {
            if (_hpBars.TryGetValue(p, out var hb)) hb.fillAmount = (float)p.hp / Mathf.Max(1, p.maxHp);
            if (_rageBars.TryGetValue(p, out var rb)) rb.fillAmount = p.rage / 100f;
            if (_hpTexts.TryGetValue(p, out var ht)) ht.text = $"{p.hp:N0}/{p.maxHp:N0}";
        }

        private static bool HasAlive(List<BattlePet> list) => list.Exists(p => p.IsAlive);

        private static GameObject CreatePanel(Transform parent, Vector2 aMin, Vector2 aMax, Color c)
        {
            var go = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = MubiTheme.RoundedSprite;
            img.type = Image.Type.Sliced;
            img.color = c;
            SetAnchor(img.rectTransform, aMin, aMax);
            return go;
        }

        private static Button CreateBtn(Transform parent, Vector2 aMin, Vector2 aMax, Color c, string label, out Text txtOut)
        {
            var go = new GameObject("ArenaBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = MubiTheme.GlossySprite;
            img.type = Image.Type.Sliced;
            img.color = c;
            SetAnchor(img.rectTransform, aMin, aMax);
            var btn = go.GetComponent<Button>();
            txtOut = CreateText(go.transform, label, 13, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(txtOut.rectTransform);
            return btn;
        }

        private static Text CreateText(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(p, false);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al;
            t.supportRichText = true; t.raycastTarget = false;
            return t;
        }

        private static void SetAnchor(RectTransform rt, Vector2 aMin, Vector2 aMax)
        {
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rt) => SetAnchor(rt, Vector2.zero, Vector2.one);
    }
}
