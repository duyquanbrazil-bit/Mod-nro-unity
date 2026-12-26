using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// 2.5D 3v3 Pokémon Pet Arena Battle System (Poke Dai Chien style):
    /// - 3v3 formation with angled 2.5D perspective camera, dynamic skill zoom & hit shake
    /// - Uses real HD 3D Pet models (loaded via Pokedex3DStageController pipeline) or crisp elemental stand-ins
    /// - Turn-based Speed order, Rage 0-100% Ultimate gauge, 4 Skill buttons (Normal / Type / AoE / Ultimate)
    /// - Full Skill VFX (MubiSkillVFXManager) + Poke Dai Chien battle BGM (bgm_battle) & skill SFX
    /// - Auto-Battle & 1x / 2x Speed toggle + Victory/Defeat reward summary
    /// </summary>
    public class PokeArena25DController : MonoBehaviour
    {
        public static PokeArena25DController Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        [Serializable]
        public class BattlePet
        {
            public string id;
            public string displayName;
            public string tierTag;      // "Bá Chủ" / "Cộng Hưởng" / "Sáng Thế"
            public string element;      // "Light", "Fairy/Steel", "Fighting/Steel", "Psychic/Dark", "Dragon/Ice"
            public Color themeColor;
            public int maxHp;
            public int hp;
            public int atk;
            public int speed;
            public int rage;            // 0..100
            public bool isPlayerSide;
            public int slotIndex;       // 0, 1, 2
            public string[] skillNames;
            public bool IsAlive => hp > 0;
        }

        private Canvas _canvas;
        private GameObject _root;
        private RawImage _arenaViewport;
        private RenderTexture _arenaRT;
        private GameObject _arenaWorldRoot;
        private Camera _arenaCam;
        private Vector3 _camBasePos = new Vector3(0f, 3.6f, -9.2f);
        private Quaternion _camBaseRot = Quaternion.Euler(17f, 0f, 0f);

        private readonly List<BattlePet> _allies = new List<BattlePet>();
        private readonly List<BattlePet> _enemies = new List<BattlePet>();
        private readonly Dictionary<BattlePet, Transform> _petNodes = new Dictionary<BattlePet, Transform>();
        private readonly Dictionary<BattlePet, Image> _hpBars = new Dictionary<BattlePet, Image>();
        private readonly Dictionary<BattlePet, Image> _rageBars = new Dictionary<BattlePet, Image>();
        private readonly Dictionary<BattlePet, Text> _hpTexts = new Dictionary<BattlePet, Text>();

        private Text _turnBannerText;
        private Text _logText;
        private Text _speedBtnText;
        private Text _autoBtnText;
        private readonly Button[] _skillBtns = new Button[4];
        private readonly Text[] _skillBtnTexts = new Text[4];
        private GameObject _resultOverlay;
        private Text _resultTitleText;
        private Text _resultDescText;

        private bool _isAuto = false;
        private float _battleSpeed = 1f;
        private bool _waitingPlayerInput = false;
        private BattlePet _currentActor;
        private int _selectedSkillIdx = -1;
        private int _roundCount = 1;
        private Coroutine _battleLoopCo;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildArenaWorld();
            BuildArenaUI();
            _root.SetActive(false);
            SetArenaRenderActive(false);
        }

        void OnDestroy()
        {
            SetArenaRenderActive(false);
            if (_arenaWorldRoot != null) Destroy(_arenaWorldRoot);
            if (Instance == this) Instance = null;
        }

        public static void OpenArena3v3()
        {
            PokeUiIconHelper.BeginOpenModal("PokeArena25DController");
            if (Instance == null)
            {
                var go = new GameObject("PokeArena25DController");
                Instance = go.AddComponent<PokeArena25DController>();
            }
            Instance.StartNewBattle();
        }

        public static void CloseArena()
        {
            if (Instance == null) return;
            if (Instance._battleLoopCo != null) Instance.StopCoroutine(Instance._battleLoopCo);
            if (Instance._root != null) Instance._root.SetActive(false);
            Instance.SetArenaRenderActive(false);
            MubiMusicManager.Instance?.PlayBGM("bgm_town");
            PokeUiIconHelper.OnModalClosed();
        }

        public void ForceDisableArenaCamera()
        {
            SetArenaRenderActive(false);
        }

        private void SetArenaRenderActive(bool active)
        {
            if (active)
            {
                if (_arenaWorldRoot != null) _arenaWorldRoot.SetActive(true);
                if (_arenaRT == null)
                {
                    int rtW = Application.isMobilePlatform ? Mathf.Clamp(Screen.width, 960, 1280) : Mathf.Clamp(Screen.width, 1280, 1920);
                    int rtH = Application.isMobilePlatform ? Mathf.Clamp(Screen.height, 540, 720) : Mathf.Clamp(Screen.height, 720, 1080);
                    int aa = (Application.isMobilePlatform || QualitySettings.antiAliasing == 0) ? 1 : 2;
                    _arenaRT = new RenderTexture(rtW, rtH, 24, RenderTextureFormat.ARGB32)
                    {
                        name = "PokeArena25D_RT",
                        antiAliasing = aa,
                        filterMode = FilterMode.Bilinear
                    };
                    _arenaRT.Create();
                }
                if (_arenaCam != null)
                {
                    _arenaCam.allowMSAA = (_arenaRT.antiAliasing > 1);
                    _arenaCam.targetTexture = _arenaRT;
                    _arenaCam.enabled = true;
                }
                if (_arenaViewport != null)
                {
                    _arenaViewport.texture = _arenaRT;
                }
            }
            else
            {
                if (_arenaCam != null)
                {
                    _arenaCam.enabled = false;
                    _arenaCam.targetTexture = null;
                }
                if (_arenaViewport != null)
                {
                    _arenaViewport.texture = null;
                }
                if (_arenaRT != null)
                {
                    _arenaRT.Release();
                    Destroy(_arenaRT);
                    _arenaRT = null;
                }
                if (_arenaWorldRoot != null) _arenaWorldRoot.SetActive(false);
            }
        }

        void BuildArenaWorld()
        {
            _arenaWorldRoot = new GameObject("PokeArena25D_World");
            _arenaWorldRoot.transform.position = new Vector3(0f, -500f, 0f);
            DontDestroyOnLoad(_arenaWorldRoot);

            // 2.5D Perspective Camera (disabled until Arena modal opens so zero background GPU cost)
            var camGo = new GameObject("Arena25D_Camera");
            camGo.transform.SetParent(_arenaWorldRoot.transform, false);
            camGo.transform.localPosition = _camBasePos;
            camGo.transform.localRotation = _camBaseRot;
            _arenaCam = camGo.AddComponent<Camera>();
            _arenaCam.fieldOfView = 36f;
            _arenaCam.clearFlags = CameraClearFlags.SolidColor;
            _arenaCam.backgroundColor = new Color(0.03f, 0.06f, 0.14f, 0f);
            _arenaCam.nearClipPlane = 0.2f;
            _arenaCam.farClipPlane = 120f;
            _arenaCam.allowMSAA = false;
            _arenaCam.targetTexture = null;
            _arenaCam.enabled = false;

            // Key & Rim Lights for crisp 3D depth
            var keyLightGo = new GameObject("KeyLight");
            keyLightGo.transform.SetParent(_arenaWorldRoot.transform, false);
            keyLightGo.transform.localRotation = Quaternion.Euler(45f, -30f, 0f);
            var keyL = keyLightGo.AddComponent<Light>();
            keyL.type = LightType.Directional;
            keyL.intensity = 1.35f;
            keyL.color = new Color(1f, 0.97f, 0.90f);

            // 2.5D Stadium Floor Platform
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "ArenaStadiumFloor";
            floor.transform.SetParent(_arenaWorldRoot.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            floor.transform.localScale = new Vector3(13.5f, 0.25f, 8.2f);
            var floorShader = Resources.Load<Shader>("Shaders/PokeBuiltinLit")
                           ?? Shader.Find("Standard")
                           ?? Shader.Find("Sprites/Default");
            var floorMat = new Material(floorShader);
            var groundTex = Resources.Load<Texture2D>("Pokedex/Terrain/poke_ground_cosmic")
                         ?? Resources.Load<Texture2D>("Pokedex/Terrain/poke_ground_meadow");
            if (groundTex != null)
            {
                groundTex.filterMode = FilterMode.Bilinear;
                floorMat.mainTexture = groundTex;
                floorMat.mainTextureScale = new Vector2(4f, 3f);
                if (floorMat.HasProperty("_BaseColor")) floorMat.SetColor("_BaseColor", Color.white);
                if (floorMat.HasProperty("_Color")) floorMat.SetColor("_Color", Color.white);
            }
            else
            {
                if (floorMat.HasProperty("_BaseColor")) floorMat.SetColor("_BaseColor", new Color(0.10f, 0.16f, 0.28f));
                if (floorMat.HasProperty("_Color")) floorMat.SetColor("_Color", new Color(0.10f, 0.16f, 0.28f));
            }
            floor.GetComponent<Renderer>().material = floorMat;
        }

        void BuildArenaUI()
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

            _root = new GameObject("ArenaRoot");
            _root.transform.SetParent(cgo.transform, false);
            Stretch(_root.AddComponent<RectTransform>());

            // Background Sky behind 2.5D stage
            var bgGo = new GameObject("ArenaSky");
            bgGo.transform.SetParent(_root.transform, false);
            var bgImg = bgGo.AddComponent<RawImage>();
            bgImg.texture = Resources.Load<Texture2D>("Pokedex/Backgrounds/mubi_map_sky_bg")
                         ?? Resources.Load<Texture2D>("Pokedex/BG/mubi_map_sky_bg");
            bgImg.color = bgImg.texture != null ? new Color(0.65f, 0.74f, 0.92f, 1f) : new Color(0.05f, 0.10f, 0.22f, 1f);
            bgImg.raycastTarget = false;
            Stretch(bgImg.rectTransform);

            // 2.5D Camera Render Output
            var vpGo = new GameObject("Arena3DViewport");
            vpGo.transform.SetParent(_root.transform, false);
            _arenaViewport = vpGo.AddComponent<RawImage>();
            _arenaViewport.texture = _arenaRT;
            _arenaViewport.raycastTarget = false;
            Stretch(_arenaViewport.rectTransform);

            // Top Bar: Round Info + Speed + Auto + Exit
            var topBar = CreatePanel(_root.transform, new Vector2(0f, 0.90f), new Vector2(1f, 1f), new Color(0.03f, 0.08f, 0.18f, 0.82f));
            _turnBannerText = CreateText(topBar.transform, "ĐẤU TRƯỜNG 2.5D 3v3 — HIỆP 1", 22, FontStyle.Bold, new Color(1f, 0.90f, 0.38f), TextAnchor.MiddleCenter);
            Stretch(_turnBannerText.rectTransform);

            var spdBtn = CreateBtn(topBar.transform, new Vector2(0.02f, 0.14f), new Vector2(0.11f, 0.86f), new Color(0.12f, 0.35f, 0.65f), "TỐC ĐỘ 1x", out _speedBtnText);
            spdBtn.onClick.AddListener(() => {
                _battleSpeed = _battleSpeed < 1.5f ? 2f : 1f;
                _speedBtnText.text = $"TỐC ĐỘ {(int)_battleSpeed}x";
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
            });

            var autoBtn = CreateBtn(topBar.transform, new Vector2(0.12f, 0.14f), new Vector2(0.22f, 0.86f), new Color(0.16f, 0.55f, 0.30f), "TỰ ĐÁNH: TẮT", out _autoBtnText);
            autoBtn.onClick.AddListener(() => {
                _isAuto = !_isAuto;
                _autoBtnText.text = _isAuto ? "TỰ ĐÁNH: BẬT" : "TỰ ĐÁNH: TẮT";
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
            });

            var exitBtn = CreateBtn(topBar.transform, new Vector2(0.89f, 0.14f), new Vector2(0.98f, 0.86f), new Color(0.78f, 0.18f, 0.22f), "THOÁT", out _);
            exitBtn.onClick.AddListener(CloseArena);

            // Battle Log Banner
            var logBar = CreatePanel(_root.transform, new Vector2(0.24f, 0.82f), new Vector2(0.76f, 0.89f), new Color(0.02f, 0.06f, 0.14f, 0.72f));
            _logText = CreateText(logBar.transform, "Chuẩn bị giao tranh 3v3...", 17, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(_logText.rectTransform);

            // Bottom 4 Skill Buttons (Poke Dai Chien style)
            var skillPanel = CreatePanel(_root.transform, new Vector2(0.28f, 0.02f), new Vector2(0.98f, 0.18f), new Color(0.04f, 0.10f, 0.22f, 0.88f));
            Color[] btnColors = {
                new Color(0.15f, 0.45f, 0.78f),
                new Color(0.18f, 0.62f, 0.42f),
                new Color(0.55f, 0.30f, 0.78f),
                new Color(0.90f, 0.52f, 0.08f)
            };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                float x0 = 0.02f + i * 0.245f;
                float x1 = x0 + 0.225f;
                _skillBtns[i] = CreateBtn(skillPanel.transform, new Vector2(x0, 0.12f), new Vector2(x1, 0.88f), btnColors[i], "KỸ NĂNG " + (i + 1), out _skillBtnTexts[i]);
                _skillBtns[i].onClick.AddListener(() => {
                    if (_waitingPlayerInput) { _selectedSkillIdx = idx; _waitingPlayerInput = false; }
                });
            }

            // Victory / Defeat Overlay
            _resultOverlay = CreatePanel(_root.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.04f, 0.10f, 0.86f));
            var resBox = CreatePanel(_resultOverlay.transform, new Vector2(0.26f, 0.24f), new Vector2(0.74f, 0.76f), new Color(0.08f, 0.18f, 0.36f, 0.98f));
            _resultTitleText = CreateText(resBox.transform, "CHIẾN THẮNG!", 34, FontStyle.Bold, new Color(1f, 0.88f, 0.25f), TextAnchor.UpperCenter);
            _resultTitleText.rectTransform.anchorMin = new Vector2(0.05f, 0.68f);
            _resultTitleText.rectTransform.anchorMax = new Vector2(0.95f, 0.94f);
            _resultTitleText.rectTransform.offsetMin = Vector2.zero; _resultTitleText.rectTransform.offsetMax = Vector2.zero;

            _resultDescText = CreateText(resBox.transform, "", 19, FontStyle.Normal, Color.white, TextAnchor.MiddleCenter);
            _resultDescText.rectTransform.anchorMin = new Vector2(0.06f, 0.28f);
            _resultDescText.rectTransform.anchorMax = new Vector2(0.94f, 0.68f);
            _resultDescText.rectTransform.offsetMin = Vector2.zero; _resultDescText.rectTransform.offsetMax = Vector2.zero;

            var replayBtn = CreateBtn(resBox.transform, new Vector2(0.10f, 0.08f), new Vector2(0.46f, 0.24f), new Color(0.15f, 0.68f, 0.35f), "ĐẤU TRẬN MỚI", out _);
            replayBtn.onClick.AddListener(StartNewBattle);
            var okBtn = CreateBtn(resBox.transform, new Vector2(0.54f, 0.08f), new Vector2(0.90f, 0.24f), new Color(0.20f, 0.45f, 0.78f), "VỀ MAP CHÍNH", out _);
            okBtn.onClick.AddListener(CloseArena);
            _resultOverlay.SetActive(false);
        }

        private BattlePet BuildBattlePetFromRoster(int rosterIdx, bool isPlayerSide, int slotIndex)
        {
            var entry = DragonHeraPetUI.Roster[Mathf.Clamp(rosterIdx, 0, DragonHeraPetUI.Roster.Length - 1)];
            var kit = PokePetProgressStore.GetSkillKitForSlug(entry.slug);
            int formTier = isPlayerSide ? PokePetProgressStore.GetFormTier(entry.slug) : 1;
            int lv = isPlayerSide ? PokePetProgressStore.GetLevel(entry.slug) : 25;
            int st = isPlayerSide ? PokePetProgressStore.GetStars(entry.slug) : 2;
            PokePetProgressStore.ComputeScaledStats(entry, formTier, out int hp, out int atk, out int _, out int spd);

            string[] skNames = new string[4];
            for (int k = 0; k < 4; k++)
            {
                if (kit != null && kit.skills != null && k < kit.skills.Length)
                    skNames[k] = kit.skills[k].name + (kit.skills[k].isUltimate ? " (NỘ)" : (kit.skills[k].isAoE ? " (AoE)" : ""));
                else
                    skNames[k] = "Kỹ năng " + (k + 1);
            }

            return new BattlePet
            {
                id = entry.slug + "|" + (formTier == 0 ? entry.baseModel : entry.apexModel),
                displayName = $"{entry.name} Lv.{lv}",
                tierTag = st > 0 ? $"{PokePetProgressStore.GetFormLabel(formTier)} ★{st}" : PokePetProgressStore.GetFormLabel(formTier),
                element = (entry.elements != null && entry.elements.Length > 0) ? entry.elements[0] : "Light",
                themeColor = kit != null ? kit.themeColor : new Color(0.30f, 0.82f, 1f),
                maxHp = Mathf.Max(20000, hp * 180),
                hp = Mathf.Max(20000, hp * 180),
                atk = Mathf.Max(4000, atk * 42),
                speed = Mathf.Max(80, spd / 6),
                rage = isPlayerSide ? 50 : 40,
                isPlayerSide = isPlayerSide,
                slotIndex = slotIndex,
                skillNames = skNames
            };
        }

        void StartNewBattle()
        {
            if (_battleLoopCo != null) StopCoroutine(_battleLoopCo);
            ClearDynamicBattleObjects();

            _root.SetActive(true);
            SetArenaRenderActive(true);
            _resultOverlay.SetActive(false);
            _roundCount = 1;

            // Player's actual 3 Slotted & Upgraded Pets from PokéDex 3D!
            _allies.Clear();
            for (int s = 0; s < 3; s++)
            {
                int rIdx = PokePetProgressStore.GetTeamSlotRosterIndex(s);
                _allies.Add(BuildBattlePetFromRoster(rIdx, true, s));
            }

            // Rival 3 Legendary Bosses
            _enemies.Clear();
            int[] enemyRoster = { 13, 3, 14 }; // Ultra Necrozma, Hoopa, Unova Kyurem
            for (int s = 0; s < 3; s++)
            {
                _enemies.Add(BuildBattlePetFromRoster(enemyRoster[s], false, s));
            }

            Spawn3v3StageUnits();
            MubiMusicManager.Instance?.PlayBGM("bgm_battle");
            _battleLoopCo = StartCoroutine(CoBattleLoop());
        }

        void ClearDynamicBattleObjects()
        {
            foreach (var kv in _petNodes) if (kv.Value != null) Destroy(kv.Value.gameObject);
            _petNodes.Clear();
            foreach (var kv in _hpBars) if (kv.Value != null && kv.Value.transform.parent != null) Destroy(kv.Value.transform.parent.gameObject);
            _hpBars.Clear(); _rageBars.Clear(); _hpTexts.Clear();
        }

        void Spawn3v3StageUnits()
        {
            Vector3[] allyPos = { new Vector3(-3.8f, 0.05f, 1.8f), new Vector3(-2.6f, 0.05f, 0.0f), new Vector3(-3.8f, 0.05f, -1.9f) };
            Vector3[] enemyPos = { new Vector3(3.8f, 0.05f, 1.8f), new Vector3(2.6f, 0.05f, 0.0f), new Vector3(3.8f, 0.05f, -1.9f) };

            for (int i = 0; i < 3; i++)
            {
                SpawnUnit(_allies[i], allyPos[i], new Vector2(0.02f, 0.65f - i * 0.14f));
                SpawnUnit(_enemies[i], enemyPos[i], new Vector2(0.75f, 0.65f - i * 0.14f));
            }
        }

        void SpawnUnit(BattlePet pet, Vector3 localPos, Vector2 hudAnchor)
        {
            var node = new GameObject("PetUnit_" + pet.id);
            node.transform.SetParent(_arenaWorldRoot.transform, false);
            node.transform.localPosition = localPos;
            node.transform.localRotation = Quaternion.Euler(0f, pet.isPlayerSide ? 90f : -90f, 0f);

            // Pedestal glow ring using Built-in safe shader
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            var ringCol = ring.GetComponent<Collider>();
            if (ringCol != null) Destroy(ringCol);
            ring.transform.SetParent(node.transform, false);
            ring.transform.localScale = new Vector3(1.55f, 0.035f, 1.55f);
            var ringShader = Resources.Load<Shader>("Shaders/PokeBuiltinLit") ?? Shader.Find("Sprites/Default");
            var rMat = new Material(ringShader);
            if (rMat.HasProperty("_BaseColor")) rMat.SetColor("_BaseColor", pet.themeColor);
            if (rMat.HasProperty("_Color")) rMat.SetColor("_Color", pet.themeColor);
            ring.GetComponent<Renderer>().material = rMat;

            // Load REAL Animated 3D Pokémon Model via Pokedex3DStageController!
            GameObject spawned3D = null;
            try
            {
                var loader = PokeMaster.UI.Pokedex3DStageController.Instance ?? FindObjectOfType<PokeMaster.UI.Pokedex3DStageController>();
                if (loader == null)
                {
                    var loaderGo = new GameObject("Mubi_CosmicPokedex3DStage");
                    DontDestroyOnLoad(loaderGo);
                    loader = loaderGo.AddComponent<PokeMaster.UI.Pokedex3DStageController>();
                }
                string modelKey = pet.id != null && pet.id.Contains("|") ? pet.id.Split('|')[1] : "";
                if (!string.IsNullOrEmpty(modelKey))
                {
                    spawned3D = loader.LoadPokemonIntoExternalParent(modelKey, node.transform, 0, pet.tierTag, null, 0.92f);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[PokeArena25D] 3D model load note: " + ex.Message);
            }

            if (spawned3D == null)
            {
                var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                var bodyCol = body.GetComponent<Collider>();
                if (bodyCol != null) Destroy(bodyCol);
                body.transform.SetParent(node.transform, false);
                body.transform.localPosition = new Vector3(0f, 0.95f, 0f);
                body.transform.localScale = new Vector3(0.85f, 0.95f, 0.85f);
                var bMat = new Material(ringShader);
                if (bMat.HasProperty("_BaseColor")) bMat.SetColor("_BaseColor", pet.themeColor);
                if (bMat.HasProperty("_Color")) bMat.SetColor("_Color", pet.themeColor);
                body.GetComponent<Renderer>().material = bMat;
            }

            _petNodes[pet] = node.transform;

            // Side HUD Card (HP + Rage bar + Name + Tier)
            var card = CreatePanel(_root.transform, hudAnchor, hudAnchor + new Vector2(0.23f, 0.12f), new Color(0.05f, 0.12f, 0.25f, 0.88f));
            var nameTxt = CreateText(card.transform, $"[{pet.tierTag}] {pet.displayName}", 14, FontStyle.Bold, pet.themeColor, TextAnchor.UpperLeft);
            nameTxt.rectTransform.anchorMin = new Vector2(0.04f, 0.56f); nameTxt.rectTransform.anchorMax = new Vector2(0.96f, 0.95f);
            nameTxt.rectTransform.offsetMin = Vector2.zero; nameTxt.rectTransform.offsetMax = Vector2.zero;

            var hpBg = CreatePanel(card.transform, new Vector2(0.04f, 0.28f), new Vector2(0.96f, 0.52f), new Color(0.15f, 0.05f, 0.08f, 1f));
            var hpFillGo = new GameObject("HPFill"); hpFillGo.transform.SetParent(hpBg.transform, false);
            var hpImg = hpFillGo.AddComponent<Image>();
            hpImg.color = pet.isPlayerSide ? new Color(0.18f, 0.85f, 0.40f) : new Color(0.92f, 0.25f, 0.28f);
            hpImg.type = Image.Type.Filled; hpImg.fillMethod = Image.FillMethod.Horizontal; hpImg.fillAmount = 1f;
            Stretch(hpImg.rectTransform);
            _hpBars[pet] = hpImg;

            var hpNum = CreateText(hpBg.transform, $"{pet.hp:N0}/{pet.maxHp:N0}", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(hpNum.rectTransform);
            _hpTexts[pet] = hpNum;

            var rageBg = CreatePanel(card.transform, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.22f), new Color(0.12f, 0.12f, 0.18f, 1f));
            var rageFillGo = new GameObject("RageFill"); rageFillGo.transform.SetParent(rageBg.transform, false);
            var rageImg = rageFillGo.AddComponent<Image>();
            rageImg.color = new Color(1f, 0.78f, 0.12f);
            rageImg.type = Image.Type.Filled; rageImg.fillMethod = Image.FillMethod.Horizontal; rageImg.fillAmount = pet.rage / 100f;
            Stretch(rageImg.rectTransform);
            _rageBars[pet] = rageImg;
        }

        IEnumerator CoBattleLoop()
        {
            while (HasAlive(_allies) && HasAlive(_enemies))
            {
                _turnBannerText.text = $"ĐẤU TRƯỜNG 2.5D 3v3 — HIỆP {_roundCount}";
                var order = new List<BattlePet>();
                foreach (var p in _allies) if (p.IsAlive) order.Add(p);
                foreach (var p in _enemies) if (p.IsAlive) order.Add(p);
                order.Sort((a, b) => b.speed.CompareTo(a.speed));

                foreach (var actor in order)
                {
                    if (!actor.IsAlive || !HasAlive(_allies) || !HasAlive(_enemies)) continue;
                    _currentActor = actor;
                    int skillIdx = 0;

                    if (actor.isPlayerSide && !_isAuto)
                    {
                        UpdateSkillButtons(actor);
                        _logText.text = $"Lượt của <color=#FFD700>{actor.displayName}</color> — Chọn kỹ năng!";
                        _waitingPlayerInput = true;
                        _selectedSkillIdx = -1;
                        while (_waitingPlayerInput && !_isAuto) yield return null;
                        skillIdx = _selectedSkillIdx >= 0 ? _selectedSkillIdx : (actor.rage >= 100 ? 3 : UnityEngine.Random.Range(0, 3));
                    }
                    else
                    {
                        skillIdx = actor.rage >= 100 ? 3 : UnityEngine.Random.Range(0, 3);
                        yield return new WaitForSecondsRealtime(0.45f / _battleSpeed);
                    }

                    yield return StartCoroutine(CoExecuteSkill(actor, skillIdx));
                    yield return new WaitForSecondsRealtime(0.45f / _battleSpeed);
                }
                _roundCount++;
            }

            bool won = HasAlive(_allies);
            _resultOverlay.SetActive(true);
            _resultTitleText.text = won ? "CHIẾN THẮNG ĐẤU TRƯỜNG 3v3!" : "THẤT BẠI — HÃY NÂNG CẤP PET!";
            _resultDescText.text = won
                ? $"Hoàn thành sau {_roundCount} hiệp!\nPhần thưởng: +150 Điểm Đấu Trường, +5 Mảnh Sticker Bá Chủ (3960), +200 EXP Lệnh Chiến."
                : "Đội đối thủ quá mạnh! Hãy tiến cấp Sticker Bá Chủ / Cộng Hưởng và thử lại.";
            MubiMusicManager.Instance?.PlayBGM(won ? "bgm_victory" : "bgm_town");
            if (won) try { MubiCommandBridge.SendCommand("arena_3v3_win:" + _roundCount); } catch { }
        }

        void UpdateSkillButtons(BattlePet p)
        {
            for (int i = 0; i < 4; i++)
            {
                bool canUse = (i < 3) || (p.rage >= 100);
                _skillBtns[i].interactable = canUse;
                string suffix = (i == 3) ? $"\n(Nộ {p.rage}%)" : "";
                var pKit = PokeMonPetSkillsDB.Get(p.id.Replace("_ba_chu", "")); _skillBtnTexts[i].text = pKit.skills[i].name + "\n<size=11>" + pKit.skills[i].effectNote + "</size>" + suffix;
            }
        }

        IEnumerator CoExecuteSkill(BattlePet actor, int skillIdx)
        {
            var targetsPool = actor.isPlayerSide ? _enemies : _allies;
            var aliveTargets = targetsPool.FindAll(t => t.IsAlive);
            if (aliveTargets.Count == 0) yield break;

            bool isUltimate = (skillIdx == 3 && actor.rage >= 100);
            bool isAoE = (skillIdx == 2 || isUltimate);
            var targets = isAoE ? aliveTargets : new List<BattlePet> { aliveTargets[UnityEngine.Random.Range(0, aliveTargets.Count)] };

            var kit = PokeMonPetSkillsDB.Get(actor.id.Replace("_ba_chu", "")); string skillName = kit.skills[Mathf.Clamp(skillIdx, 0, 3)].name;
            _logText.text = $"<b>{actor.displayName}</b> tung chiêu <color=#00E5FF>{skillName}</color>!";

            // 2.5D dash forward + zoom on Ultimate
            var node = _petNodes[actor];
            Vector3 origPos = node.localPosition;
            Vector3 dashPos = origPos + new Vector3(actor.isPlayerSide ? 2.2f : -2.2f, isUltimate ? 0.6f : 0f, 0f);
            float t = 0f;
            while (t < 0.22f)
            {
                t += Time.unscaledDeltaTime * _battleSpeed;
                node.localPosition = Vector3.Lerp(origPos, dashPos, t / 0.22f);
                if (isUltimate) _arenaCam.fieldOfView = Mathf.Lerp(36f, 27f, t / 0.22f);
                yield return null;
            }

            // Trigger full Skill VFX + Audio
            Vector2 hitScreenPos = actor.isPlayerSide ? new Vector2(0.68f, 0.52f) : new Vector2(0.32f, 0.52f);
            MubiSkillVFXManager.Instance?.PlaySkillBurst(actor.id + "_" + skillIdx, hitScreenPos, actor.themeColor);
            if (isUltimate)
            {
                MubiSkillVFXManager.Instance?.PlaySkillBurst(actor.id + "_ult", new Vector2(0.5f, 0.5f), Color.white);
                actor.rage = 0;
            }
            else actor.rage = Mathf.Min(100, actor.rage + 30);

            float mult = kit.skills[Mathf.Clamp(skillIdx, 0, 3)].dmgMult;
            foreach (var tgt in targets)
            {
                bool crit = UnityEngine.Random.value < 0.28f;
                int dmg = Mathf.RoundToInt(actor.atk * mult * (crit ? 1.5f : 1f) * UnityEngine.Random.Range(0.92f, 1.08f));
                tgt.hp = Mathf.Max(0, tgt.hp - dmg);
                tgt.rage = Mathf.Min(100, tgt.rage + 15);
                RefreshUnitHUD(tgt);
                if (!tgt.IsAlive && _petNodes.TryGetValue(tgt, out var tNode)) tNode.gameObject.SetActive(false);
            }
            RefreshUnitHUD(actor);

            // Camera shake + return
            float sh = 0f;
            while (sh < 0.22f)
            {
                sh += Time.unscaledDeltaTime * _battleSpeed;
                _arenaCam.transform.localPosition = _camBasePos + UnityEngine.Random.insideUnitSphere * (isUltimate ? 0.28f : 0.12f);
                yield return null;
            }
            _arenaCam.transform.localPosition = _camBasePos;
            _arenaCam.fieldOfView = 36f;
            node.localPosition = origPos;
        }

        void RefreshUnitHUD(BattlePet p)
        {
            if (_hpBars.TryGetValue(p, out var hb)) hb.fillAmount = (float)p.hp / Mathf.Max(1, p.maxHp);
            if (_rageBars.TryGetValue(p, out var rb)) rb.fillAmount = p.rage / 100f;
            if (_hpTexts.TryGetValue(p, out var ht)) ht.text = $"{p.hp:N0}/{p.maxHp:N0}";
        }

        static bool HasAlive(List<BattlePet> list) => list.Exists(p => p.IsAlive);

        static GameObject CreatePanel(Transform parent, Vector2 aMin, Vector2 aMax, Color c)
        {
            var go = new GameObject("Panel");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>(); img.color = c;
            var rt = img.rectTransform;
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return go;
        }

        static Button CreateBtn(Transform parent, Vector2 aMin, Vector2 aMax, Color c, string label, out Text txtOut)
        {
            var go = CreatePanel(parent, aMin, aMax, c);
            var btn = go.AddComponent<Button>();
            txtOut = CreateText(go.transform, label, 15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(txtOut.rectTransform);
            return btn;
        }

        static Text CreateText(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt");
            go.transform.SetParent(p, false);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al; t.supportRichText = true;
            return t;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }
    }
}
