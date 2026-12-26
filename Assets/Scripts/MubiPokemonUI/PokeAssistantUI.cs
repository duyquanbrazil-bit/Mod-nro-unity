using System;
using UnityEngine;
using UnityEngine.UI;
using Mod.CuongLe;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;

    /// <summary>
    /// TRỢ LÝ AUTO TOÀN NĂNG (Game Speed + Auto Nhiệm Vụ + Auto Đánh / Nhặt / Đậu Thần / Hồi Sinh / Săn Boss / Pet 3D):
    /// - Điều chỉnh tốc độ game mượt mà (x1.0 -> x4.0) giữ nguyên khi không mở modal 3D.
    /// - Auto Nhiệm Vụ Chính (tự tìm mục tiêu NPC/Quái nhiệm vụ & chạy/đánh) + Auto Bò Mộng.
    /// - Auto Đánh Quái (AutoTrain), Auto Xả Skill (AutoSkill), Auto Nhặt Đồ (AutoPick),
    ///   Auto Ăn Đậu Thần (hồi HP/KI tự động), Auto Hồi Sinh, Auto Săn Boss, Auto Cộng Điểm, Auto Pet 3D.
    /// </summary>
    public class PokeAssistantUI : MonoBehaviour
    {
        public static PokeAssistantUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        public static float GameSpeedMultiplier { get; private set; } = 1.0f;
        public static bool AutoMainQuest { get; set; } = false;
        public static bool AutoEatPeanSmart { get; set; } = false;
        public static bool AutoBuffItems { get; set; } = false;

        private const string KEY_SPEED = "MUBI_AST_SPEED_V1";

        private GameObject _root;
        private Text _statusLabel;
        private Text _speedLabel;
        private readonly Image[] _speedBtnImgs = new Image[6];
        private readonly Image[] _toggleBtnImgs = new Image[10];
        private readonly Text[] _toggleBtnTexts = new Text[10];
        private float _nextQuestTick;
        private float _nextPeanTick;
        private float _nextBuffTick;

        private static readonly float[] SpeedPresets = { 1.0f, 1.5f, 2.0f, 2.5f, 3.0f, 4.0f };

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            GameSpeedMultiplier = Mathf.Clamp(PlayerPrefs.GetFloat(KEY_SPEED, 1.0f), 1.0f, 4.0f);
            BuildUI();
            _root.SetActive(false);
        }

        public static void Ensure()
        {
            if (Instance != null) return;
            var ex = FindObjectOfType<PokeAssistantUI>();
            if (ex != null) { Instance = ex; return; }
            var go = new GameObject("PokeAssistantUI_Host");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<PokeAssistantUI>();
        }

        public static void Open()
        {
            PokeUiIconHelper.BeginOpenModal("PokeAssistantUI");
            Ensure();
            Instance._root.SetActive(true);
            Instance.RefreshStates();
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

        void Update()
        {
            // Keep Time.timeScale synchronized to user's chosen Game Speed when in gameplay (reset to 1f inside 3D modals so animations stay smooth)
            float targetScale = PokeUiIconHelper.IsAnyPokemonModalOpen() ? 1.0f : GameSpeedMultiplier;
            if (Mathf.Abs(Time.timeScale - targetScale) > 0.02f)
                Time.timeScale = targetScale;

            if (Main.PauseNroGui || GameCanvas.currentScreen != GameScr.instance) return;
            var me = Char.myCharz();
            if (me == null) return;

            float now = Time.unscaledTime;

            // 1. Smart Auto Eat Pean (HP < 45% or MP < 30%)
            if (AutoEatPeanSmart && now >= _nextPeanTick)
            {
                _nextPeanTick = now + 1.5f;
                try
                {
                    bool lowHp = me.cHPFull > 0 && me.cHP > 0 && (me.cHP * 100L / me.cHPFull) < 45;
                    bool lowMp = me.cMPFull > 0 && (me.cMP * 100L / me.cMPFull) < 30;
                    if (lowHp || lowMp) GameScr.gI().doUseHP();
                }
                catch { }
            }

            // 2. Smart Auto Buff Items (Cuồng Nộ 381, Bổ Huyết 382, Bổ Khí 383, Giáp Xên 384)
            if (AutoBuffItems && now >= _nextBuffTick)
            {
                _nextBuffTick = now + 8.0f;
                try
                {
                    if (me.arrItemBag != null)
                    {
                        for (int i = 0; i < me.arrItemBag.Length; i++)
                        {
                            var it = me.arrItemBag[i];
                            if (it == null || it.template == null) continue;
                            int tid = it.template.id;
                            if (tid == 381 || tid == 382 || tid == 383 || tid == 384)
                            {
                                Service.gI().useItem(0, 1, (sbyte)i, -1);
                                break;
                            }
                        }
                    }
                }
                catch { }
            }

            // 3. Auto Main Quest Assist (focus nearest live mob or quest NPC & engage)
            if (AutoMainQuest && now >= _nextQuestTick)
            {
                _nextQuestTick = now + 0.75f;
                RunSmartQuestTick(me);
            }
        }

        private static void RunSmartQuestTick(Char me)
        {
            try
            {
                if (me.meDead)
                {
                    if (MainMod.isAutoRevive) Service.gI().wakeUpFromDead();
                    return;
                }

                // Auto-enable AutoSkill & AutoPick when AutoMainQuest is active
                if (!AutoSkill.isAutoSendAttack) AutoSkill.isAutoSendAttack = true;
                if (!AutoPick.isAutoPick) AutoPick.isAutoPick = true;

                // Pick nearest alive mob on current map if no focus
                if (me.mobFocus == null || me.mobFocus.hp <= 0 || me.mobFocus.status == 0 || me.mobFocus.status == 1)
                {
                    Mob best = null;
                    int bestD = int.MaxValue;
                    if (GameScr.vMob != null)
                    {
                        for (int i = 0; i < GameScr.vMob.size(); i++)
                        {
                            var m = (Mob)GameScr.vMob.elementAt(i);
                            if (m == null || m.hp <= 0 || m.status == 0 || m.status == 1) continue;
                            int d = Res.distance(me.cx, me.cy, m.x, m.y);
                            if (d < bestD) { bestD = d; best = m; }
                        }
                    }
                    if (best != null)
                    {
                        me.mobFocus = best;
                        me.npcFocus = null;
                        me.charFocus = null;
                        if (bestD > 65)
                        {
                            me.cx = best.x;
                            me.cy = best.y;
                            Service.gI().charMove();
                        }
                    }
                    else if (GameScr.vNpc != null && GameScr.vNpc.size() > 0 && me.npcFocus == null)
                    {
                        // Focus nearest NPC if map has no mobs (e.g. village quest turn-in)
                        var npc = (Npc)GameScr.vNpc.elementAt(0);
                        if (npc != null) me.npcFocus = npc;
                    }
                }
                else
                {
                    int d = Res.distance(me.cx, me.cy, me.mobFocus.x, me.mobFocus.y);
                    if (d > 70)
                    {
                        me.cx = me.mobFocus.x;
                        me.cy = me.mobFocus.y;
                        Service.gI().charMove();
                    }
                }
            }
            catch { }
        }

        private void BuildUI()
        {
            var cgo = new GameObject("PokeAssistant_Canvas");
            cgo.transform.SetParent(transform, false);
            var canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1005;
            var sc = cgo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280, 720);
            sc.matchWidthOrHeight = 0.5f;
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("AssistantOverlay", typeof(RectTransform), typeof(Image));
            _root.transform.SetParent(cgo.transform, false);
            _root.GetComponent<Image>().color = MubiTheme.BgOverlay;
            Stretch(_root.GetComponent<RectTransform>());

            var win = new GameObject("AssistantWin", typeof(RectTransform), typeof(Image));
            win.transform.SetParent(_root.transform, false);
            var wImg = win.GetComponent<Image>();
            wImg.sprite = MubiTheme.RoundedSprite; wImg.type = Image.Type.Sliced;
            wImg.color = MubiTheme.ShellBg;
            var wol = win.AddComponent<Outline>();
            wol.effectColor = MubiTheme.GoldBorder; wol.effectDistance = new Vector2(2f, -2f);
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f); wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(960f, 590f);

            // Header
            var hdr = Box(win.transform, new Vector2(0.005f, 0.89f), new Vector2(0.995f, 0.993f), MubiTheme.HeaderBg, Color.clear, 0f);
            var icoTex = Resources.Load<Texture2D>("UI/Icons/ico_assistant");
            if (icoTex != null)
            {
                var ig = new GameObject("Ico", typeof(RectTransform), typeof(RawImage));
                ig.transform.SetParent(hdr.transform, false);
                var ri = ig.GetComponent<RawImage>(); ri.texture = icoTex; ri.raycastTarget = false;
                SetAnchor(ri.rectTransform, new Vector2(0.015f, 0.10f), new Vector2(0.072f, 0.90f));
            }
            var hTitle = Label(hdr.transform, "TRỢ LÝ POKÉMON — TĂNG TỐC GAME & AUTO TOÀN NĂNG", 16, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleLeft);
            SetAnchor(hTitle.rectTransform, new Vector2(0.082f, 0f), new Vector2(0.84f, 1f));

            var closeBtn = MakeBtn(hdr.transform, "✕", new Vector2(0.938f, 0.14f), new Vector2(0.988f, 0.86f), MubiTheme.BtnCrimson, Close, 17);
            closeBtn.name = "BtnClose";

            // Section 1: Game Speed Control (Time.timeScale 1.0x -> 4.0x)
            var spdBox = Box(win.transform, new Vector2(0.02f, 0.72f), new Vector2(0.98f, 0.872f), MubiTheme.PanelBg, MubiTheme.GoldBorder, 1.3f);
            _speedLabel = Label(spdBox.transform, "TỐC ĐỘ GAME HIỆN TẠI: x1.0 (Tăng tốc chạy, đánh & làm nhiệm vụ cực nhanh!)", 13, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleLeft);
            SetAnchor(_speedLabel.rectTransform, new Vector2(0.02f, 0.54f), new Vector2(0.98f, 0.94f));

            for (int i = 0; i < SpeedPresets.Length; i++)
            {
                int idx = i;
                float x0 = 0.02f + i * 0.161f;
                var b = MakeBtn(spdBox.transform, $"TỐC ĐỘ x{SpeedPresets[i]:0.0}", new Vector2(x0, 0.10f), new Vector2(x0 + 0.150f, 0.52f),
                    MubiTheme.BtnSlate, () => SetGameSpeed(SpeedPresets[idx]), 12);
                _speedBtnImgs[i] = b.GetComponent<Image>();
            }

            // Section 2: 10 Auto Feature Toggle Cards (2 columns x 5 rows)
            string[] titles =
            {
                "Auto Nhiệm Vụ Chính (Tự tìm & đánh mục tiêu)",
                "Auto Nhiệm Vụ Bò Mộng (Tự nhận & làm NV)",
                "Auto Đánh Quái / Train (Tàn sát tự động)",
                "Auto Xả Chiêu Liên Tục (Auto Skill)",
                "Auto Nhặt Vật Phẩm (Hút đồ rơi)",
                "Auto Ăn Đậu Thần (HP < 45% / KI < 30%)",
                "Auto Hồi Sinh (Tự sống lại khi chết)",
                "Auto Săn Boss (Tự động tìm & đánh Boss)",
                "Auto Cộng Chỉ Số (Tự tăng HP/KI/SĐ)",
                "Auto Buff Vật Phẩm & Pet 3D Đi Theo"
            };

            var gridBox = Box(win.transform, new Vector2(0.02f, 0.165f), new Vector2(0.98f, 0.702f), MubiTheme.PanelBg, MubiTheme.SapphireBorder, 1.2f);
            for (int i = 0; i < 10; i++)
            {
                int row = i / 2;
                int col = i % 2;
                float x0 = col == 0 ? 0.015f : 0.508f;
                float x1 = col == 0 ? 0.492f : 0.985f;
                float y1 = 0.965f - row * 0.190f;
                float y0 = y1 - 0.168f;

                var card = Box(gridBox.transform, new Vector2(x0, y0), new Vector2(x1, y1), MubiTheme.CardBg, MubiTheme.SapphireBorder, 1f);
                var lbl = Label(card.transform, titles[i], 11, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(lbl.rectTransform, new Vector2(0.03f, 0f), new Vector2(0.73f, 1f));

                int captured = i;
                var tb = MakeBtn(card.transform, "TẮT", new Vector2(0.75f, 0.14f), new Vector2(0.97f, 0.86f), MubiTheme.BtnSlate, () => ToggleFeature(captured), 11);
                _toggleBtnImgs[i] = tb.GetComponent<Image>();
                _toggleBtnTexts[i] = tb.GetComponentInChildren<Text>();
            }

            // Section 3: Status + Master ON / Master OFF Buttons
            _statusLabel = Label(win.transform, "Bấm bật bất kỳ chế độ Auto nào hoặc chọn BẬT TẤT CẢ AUTO để cày rảnh tay!", 11, FontStyle.Bold, MubiTheme.Cyan, TextAnchor.MiddleCenter);
            SetAnchor(_statusLabel.rectTransform, new Vector2(0.02f, 0.105f), new Vector2(0.98f, 0.160f));

            MakeBtn(win.transform, "BẬT TẤT CẢ AUTO (CÀY RẢNH TAY + x2.0)", new Vector2(0.02f, 0.022f), new Vector2(0.49f, 0.100f), MubiTheme.BtnEmerald, () =>
            {
                SetGameSpeed(2.0f);
                AutoMainQuest = true;
                AutoTrain.isAutoTrain = true;
                AutoSkill.isAutoSendAttack = true;
                AutoPick.isAutoPick = true;
                AutoEatPeanSmart = true;
                MainMod.isAutoRevive = true;
                AutoBuffItems = true;
                PokePetProgressStore.IsCompanionFollowing = true;
                MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                RefreshStates();
                _statusLabel.text = "ĐÃ BẬT FULL AUTO CÀY RẢNH TAY + TỐC ĐỘ x2.0! Đóng bảng để xem nhân vật tự chiến!";
            }, 12);

            MakeBtn(win.transform, "TẮT TẤT CẢ AUTO & VỀ TỐC ĐỘ x1.0", new Vector2(0.51f, 0.022f), new Vector2(0.98f, 0.100f), MubiTheme.BtnCrimson, () =>
            {
                SetGameSpeed(1.0f);
                AutoMainQuest = false;
                AutoboMong.autoboMong = false;
                AutoTrain.isAutoTrain = false;
                AutoSkill.isAutoSendAttack = false;
                AutoPick.isAutoPick = false;
                AutoEatPeanSmart = false;
                MainMod.isAutoRevive = false;
                MainMod.isAutoAttackBoss = false;
                AutoPoint.isAutoPoint = false;
                AutoBuffItems = false;
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                RefreshStates();
                _statusLabel.text = "Đã tắt toàn bộ Auto và đưa tốc độ game về x1.0!";
            }, 12);
        }

        private void SetGameSpeed(float spd)
        {
            GameSpeedMultiplier = Mathf.Clamp(spd, 1.0f, 4.0f);
            PlayerPrefs.SetFloat(KEY_SPEED, GameSpeedMultiplier);
            PlayerPrefs.Save();
            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            RefreshStates();
            if (_statusLabel != null) _statusLabel.text = $"Đã đặt Tốc Độ Game = x{GameSpeedMultiplier:0.0} (tự kích hoạt ngay khi đóng bảng)!";
        }

        private bool GetFeatureState(int idx)
        {
            switch (idx)
            {
                case 0: return AutoMainQuest;
                case 1: return AutoboMong.autoboMong;
                case 2: return AutoTrain.isAutoTrain;
                case 3: return AutoSkill.isAutoSendAttack;
                case 4: return AutoPick.isAutoPick;
                case 5: return AutoEatPeanSmart;
                case 6: return MainMod.isAutoRevive;
                case 7: return MainMod.isAutoAttackBoss;
                case 8: return AutoPoint.isAutoPoint;
                case 9: return AutoBuffItems && PokePetProgressStore.IsCompanionFollowing;
                default: return false;
            }
        }

        private void ToggleFeature(int idx)
        {
            switch (idx)
            {
                case 0: AutoMainQuest = !AutoMainQuest; break;
                case 1:
                    AutoboMong.autoboMong = !AutoboMong.autoboMong;
                    if (AutoboMong.autoboMong) { try { new System.Threading.Thread(AutoboMong.StartAuto).Start(); } catch { } }
                    break;
                case 2: AutoTrain.isAutoTrain = !AutoTrain.isAutoTrain; break;
                case 3: AutoSkill.isAutoSendAttack = !AutoSkill.isAutoSendAttack; break;
                case 4: AutoPick.isAutoPick = !AutoPick.isAutoPick; break;
                case 5: AutoEatPeanSmart = !AutoEatPeanSmart; break;
                case 6: MainMod.isAutoRevive = !MainMod.isAutoRevive; break;
                case 7: MainMod.isAutoAttackBoss = !MainMod.isAutoAttackBoss; break;
                case 8: AutoPoint.isAutoPoint = !AutoPoint.isAutoPoint; break;
                case 9:
                    bool next = !(AutoBuffItems && PokePetProgressStore.IsCompanionFollowing);
                    AutoBuffItems = next;
                    PokePetProgressStore.IsCompanionFollowing = next;
                    break;
            }
            MubiMusicManager.Instance?.PlaySFX("sfx_click");
            RefreshStates();
        }

        private void RefreshStates()
        {
            if (_speedLabel != null)
                _speedLabel.text = $"TỐC ĐỘ GAME HIỆN TẠI: <color=#66FFAA>x{GameSpeedMultiplier:0.0}</color>  (Bấm chọn x1.0 – x4.0 để tăng tốc chạy & đánh!)";

            for (int i = 0; i < SpeedPresets.Length; i++)
            {
                if (_speedBtnImgs[i] == null) continue;
                bool active = Mathf.Abs(GameSpeedMultiplier - SpeedPresets[i]) < 0.05f;
                _speedBtnImgs[i].color = active ? MubiTheme.BtnGold : MubiTheme.BtnSlate;
            }

            for (int i = 0; i < 10; i++)
            {
                bool on = GetFeatureState(i);
                if (_toggleBtnImgs[i] != null) _toggleBtnImgs[i].color = on ? MubiTheme.BtnEmerald : MubiTheme.BtnSlate;
                if (_toggleBtnTexts[i] != null) _toggleBtnTexts[i].text = on ? "ĐANG BẬT" : "ĐANG TẮT";
            }
        }

        static GameObject Box(Transform parent, Vector2 aMin, Vector2 aMax, Color bg, Color border, float thick)
        {
            var go = new GameObject("AstBox", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = MubiTheme.RoundedSprite; img.type = Image.Type.Sliced; img.color = bg;
            SetAnchor(img.rectTransform, aMin, aMax);
            if (thick > 0.05f && border.a > 0.01f)
            {
                var ol = go.AddComponent<Outline>(); ol.effectColor = border; ol.effectDistance = new Vector2(thick, -thick);
            }
            return go;
        }

        static GameObject MakeBtn(Transform parent, string text, Vector2 aMin, Vector2 aMax, Color bg, UnityEngine.Events.UnityAction onClick, int fontSize)
        {
            var go = new GameObject("AstBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = MubiTheme.GlossySprite; img.type = Image.Type.Sliced; img.color = bg;
            SetAnchor(img.rectTransform, aMin, aMax);
            go.GetComponent<Button>().onClick.AddListener(onClick);
            Label(go.transform, text, fontSize, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            return go;
        }

        static Text Label(Transform p, string s, int sz, FontStyle st, Color c, TextAnchor al)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(p, false);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = s; t.fontSize = sz; t.fontStyle = st; t.color = c; t.alignment = al; t.supportRichText = true; t.raycastTarget = false;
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
