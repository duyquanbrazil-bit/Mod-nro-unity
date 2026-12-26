using System;
using System.Collections.Generic;
using UnityEngine;
using PokeMaster.UI;

namespace MubiPokemonUI
{
    /// <summary>
    /// Dedicated lightweight offscreen 3D studio rig (Layer 31, transparent ARGB32 RenderTexture 256x256)
    /// that renders the player's active Companion Pokémon as a TRUE animated 3D model walking/floating
    /// beside Char.myCharz() on every NRO map — zero square card background, smooth facing & attack lunge,
    /// and automatically pauses rendering whenever a modal is open to maintain 60 FPS on Android.
    /// </summary>
    public class PokeCompanion3DRig : MonoBehaviour
    {
        public static PokeCompanion3DRig Instance { get; private set; }

        private const int LAYER = 31;
        private Transform _rigRoot;
        private Transform _turntable;
        private Camera _cam;
        private RenderTexture _rt;

        private string _loadedModelKey = "";
        private GameObject _activeModelGo;
        private float _targetYaw = -48f;
        private float _currentYaw = -48f;
        private float _lungeOffset;
        private float _lastUsedTime;

        public RenderTexture Texture => _rt;

        public static PokeCompanion3DRig Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("PokeCompanion3DRig_Host");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<PokeCompanion3DRig>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildRig();
        }

        private void BuildRig()
        {
            var rootGo = new GameObject("PokeCompanion3D_World");
            DontDestroyOnLoad(rootGo);
            _rigRoot = rootGo.transform;
            _rigRoot.position = new Vector3(1650f, -4500f, 0f);

            var keyGo = new GameObject("CompKeyLight");
            keyGo.transform.SetParent(_rigRoot, false);
            keyGo.transform.localRotation = Quaternion.Euler(28f, -30f, 0f);
            var keyL = keyGo.AddComponent<Light>();
            keyL.type = LightType.Directional;
            keyL.color = new Color(1f, 0.99f, 0.98f);
            keyL.intensity = 1.35f;
            keyL.cullingMask = 1 << LAYER;
            keyL.shadows = LightShadows.None;

            var rimGo = new GameObject("CompRimLight");
            rimGo.transform.SetParent(_rigRoot, false);
            rimGo.transform.localRotation = Quaternion.Euler(12f, 145f, 0f);
            var rimL = rimGo.AddComponent<Light>();
            rimL.type = LightType.Directional;
            rimL.color = new Color(0.75f, 0.90f, 1f);
            rimL.intensity = 0.72f;
            rimL.cullingMask = 1 << LAYER;
            rimL.shadows = LightShadows.None;

            _turntable = new GameObject("CompTurntable").transform;
            _turntable.SetParent(_rigRoot, false);
            _turntable.localPosition = new Vector3(0f, -0.05f, 0f);
            _turntable.gameObject.layer = LAYER;

            var camGo = new GameObject("Comp3DCam");
            camGo.transform.SetParent(_rigRoot, false);
            camGo.transform.localPosition = new Vector3(0f, 1.32f, -4.65f);
            camGo.transform.LookAt(_rigRoot.position + new Vector3(0f, 0.82f, 0f));
            _cam = camGo.AddComponent<Camera>();
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            _cam.cullingMask = 1 << LAYER;
            _cam.fieldOfView = 32f;
            _cam.nearClipPlane = 0.2f;
            _cam.farClipPlane = 30f;
            _cam.allowMSAA = false;
            _cam.enabled = false;
        }

        private void EnsureRT()
        {
            if (_rt != null && _rt.IsCreated()) return;
            _rt = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32)
            {
                name = "PokeCompanion3D_RT",
                filterMode = FilterMode.Bilinear,
                antiAliasing = 1,
            };
            _rt.Create();
            if (_cam != null) _cam.targetTexture = _rt;
        }

        public RenderTexture SyncAndGetTexture(DragonHeraPetUI.PetDef pet, int form, int facingDir, float attackLunge)
        {
            _lastUsedTime = Time.unscaledTime;
            EnsureRT();

            string modelKey = DragonHeraPetUI.GetModelKeyForForm(pet, form);
            if (!string.Equals(_loadedModelKey, modelKey, StringComparison.OrdinalIgnoreCase) || _activeModelGo == null)
            {
                if (_activeModelGo != null) Destroy(_activeModelGo);
                _activeModelGo = null;
                _loadedModelKey = modelKey;

                var stage = Pokedex3DStageController.Instance ?? FindObjectOfType<Pokedex3DStageController>();
                if (stage == null)
                {
                    var sgo = new GameObject("Pokedex3DStage_AutoHost");
                    DontDestroyOnLoad(sgo);
                    stage = sgo.AddComponent<Pokedex3DStageController>();
                    stage.Initialize();
                }
                string rarity = form >= 3 ? "Dynamax" : (form == 2 ? "Synergy" : (form == 1 ? "OverLoad" : ""));
                string[] elems = string.IsNullOrEmpty(pet.elem2) ? new[] { pet.elem1 } : new[] { pet.elem1, pet.elem2 };
                _activeModelGo = stage.LoadPokemonIntoExternalParent(modelKey, _turntable, LAYER, rarity, elems, 0.96f);
            }

            // Face right (facingDir == 1) -> angled slightly toward camera on right; facing left -> mirrored yaw
            _targetYaw = facingDir >= 0 ? -52f : 52f;
            _lungeOffset = attackLunge;

            if (_cam != null && !_cam.enabled)
            {
                _cam.targetTexture = _rt;
                _cam.enabled = true;
            }
            return _rt;
        }

        private void Update()
        {
            if (_cam == null) return;
            // Auto-pause camera when companion isn't being painted (e.g., modal open / login screen) to save GPU
            bool active = (Time.unscaledTime - _lastUsedTime) < 0.35f && _activeModelGo != null;
            if (!active)
            {
                if (_cam.enabled) _cam.enabled = false;
                return;
            }

            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.004f, 0.05f);
            _currentYaw = Mathf.Lerp(_currentYaw, _targetYaw, 1f - Mathf.Exp(-10f * dt));
            if (_turntable != null)
            {
                float gentleTurn = Mathf.Sin(Time.unscaledTime * 1.8f) * 6f;
                _turntable.localRotation = Quaternion.Euler(0f, _currentYaw + gentleTurn, 0f);
                _turntable.localPosition = new Vector3(_lungeOffset * 0.25f, -0.05f + Mathf.Sin(Time.unscaledTime * 3.8f) * 0.04f, 0f);
            }
        }

        private void OnDestroy()
        {
            if (_rt != null) { _rt.Release(); Destroy(_rt); _rt = null; }
            if (_rigRoot != null) Destroy(_rigRoot.gameObject);
        }
    }

    /// <summary>
    /// Renders and updates the player's active Pokémon Companion ("Dắt Pet 3D Đi Theo Phụ")
    /// as a TRUE animated 3D model following Char.myCharz() on every NRO map, with glowing ground aura,
    /// floating name/star tag, and periodic elemental assist bolts aimed at Char.myCharz().mobFocus.
    /// </summary>
    public static class PokeCompanionFollower
    {
        private static float _petX;
        private static float _petY;
        private static int _petDir = 1;
        private static bool _posInitialized;
        private static int _lastMapId = -999;

        private static readonly Dictionary<string, global::Image> _auraCache = new Dictionary<string, global::Image>();
        private static readonly Dictionary<string, global::Image> _boltCache = new Dictionary<string, global::Image>();

        private static float _nextAssistAt;
        private static float _boltStartTime;
        private static float _boltDuration = 0.42f;
        private static float _boltStartX, _boltStartY;
        private static float _boltEndX, _boltEndY;
        private static string _boltSkillName = "";
        private static Color _boltColor = Color.cyan;
        private static bool _boltActive;

        private static int _lastServerDisciplePaintFrame = -1;
        private static readonly HashSet<int> _rewardedBossIds = new HashSet<int>();
        private static float _nextBossScanTime;

        private static void CheckBossDefeatRandomPokemonDrop(float now)
        {
            if (now < _nextBossScanTime) return;
            _nextBossScanTime = now + 0.6f;
            try
            {
                if (GameScr.vMob != null)
                {
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m == null || !m.isBigBoss()) continue;
                        if (m.hp <= 0 || m.status == 0 || m.status == 1)
                        {
                            int key = (TileMap.mapID << 16) ^ m.mobId;
                            if (_rewardedBossIds.Add(key))
                                GrantRandomBossPokemonReward(m.getTemplate() != null ? m.getTemplate().name : "Boss");
                        }
                    }
                }
                if (GameScr.vCharInMap != null)
                {
                    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                    {
                        Char b = (Char)GameScr.vCharInMap.elementAt(i);
                        if (b == null || b.me || b.isPet || b.isMiniPet) continue;
                        if ((b.charID < 0 || b.cTypePk == 5) && (b.cHP <= 0 || b.statusMe == 14))
                        {
                            int key = (TileMap.mapID << 16) ^ (b.charID & 0xFFFF);
                            if (_rewardedBossIds.Add(key))
                                GrantRandomBossPokemonReward(string.IsNullOrEmpty(b.cName) ? "Boss" : b.cName);
                        }
                    }
                }
            }
            catch { }
        }

        private static void GrantRandomBossPokemonReward(string bossName)
        {
            var prog = PokeLiveConfigManager.Current != null && PokeLiveConfigManager.Current.progression != null
                ? PokeLiveConfigManager.Current.progression
                : new LiveProgressionCfg();
            PokePetProgressStore.ShardsBaChu += prog.bossDropBaChu;
            PokePetProgressStore.ShardsCongHuong += prog.bossDropCongHuong;
            PokePetProgressStore.ShardsDynamax += prog.bossDropDynamax;
            PokePetProgressStore.ExpStones += prog.bossDropExp;

            float dropPct = Mathf.Clamp(prog.bossDropPetChance, 0f, 100f);
            if (UnityEngine.Random.Range(0f, 100f) <= dropPct)
            {
                int idx = UnityEngine.Random.Range(0, DragonHeraPetUI.Roster.Length);
                var pet = DragonHeraPetUI.Roster[idx];
                PokePetProgressStore.UnlockPokemon(pet.slug, pet.tierLabel, out _);
                PokePetProgressStore.ActiveCompanionRosterIndex = idx;
                PokePetProgressStore.IsCompanionFollowing = true;
                MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                HudPokeButtons.ShowQuickToast($"Hạ {bossName}! Nhận Đệ Tử Pokémon 3D: {pet.name} + {prog.bossDropBaChu} BC / {prog.bossDropCongHuong} CH / {prog.bossDropDynamax} Dynamax!");
            }
            else
            {
                MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                HudPokeButtons.ShowQuickToast($"Hạ {bossName}! Nhận +{prog.bossDropBaChu} BC / +{prog.bossDropCongHuong} CH / +{prog.bossDropDynamax} Dynamax!");
            }
        }

        private static void Draw3DCompanionAt(mGraphics g, DragonHeraPetUI.PetDef pet, int form, int worldX, int worldY, int sz, int dir, float lunge)
        {
            var rig = PokeCompanion3DRig.Ensure();
            if (rig == null) return;
            var rt = rig.SyncAndGetTexture(pet, form, dir, lunge);
            if (rt == null) return;

            if (Event.current != null && Event.current.type == EventType.Repaint)
            {
                int z = Mathf.Max(1, mGraphics.zoomLevel);
                float sx = (worldX - sz * 0.5f + g.getTranslateX()) * z;
                float sy = (worldY - sz + g.getTranslateY() - mGraphics.addYWhenOpenKeyBoard) * z;
                Color prev = GUI.color;
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(sx, sy, sz * z, sz * z), rt, ScaleMode.ScaleToFit, true);
                GUI.color = prev;
            }
        }

        /// <summary>
        /// Replaces the player's Server Disciple (Char.myPetz / isPet) on the map with their TRUE live 3D Pokémon!
        /// </summary>
        public static bool TryPaintServerDiscipleAsPokemon(mGraphics g, Char c)
        {
            if (g == null || c == null || Main.PauseNroGui) return false;
            CheckBossDefeatRandomPokemonDrop(Time.unscaledTime);
            try
            {
                bool isMyDisciple = (c == Char.myPetz());
                if (isMyDisciple) _lastServerDisciplePaintFrame = Time.frameCount;

                int rIdx = isMyDisciple
                    ? Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1)
                    : (Mathf.Abs(c.charID) % DragonHeraPetUI.Roster.Length);
                var pet = DragonHeraPetUI.Roster[rIdx];
                int form = isMyDisciple ? PokePetProgressStore.GetForm(pet.slug) : 0;
                int lv = isMyDisciple ? PokePetProgressStore.GetLevel(pet.slug) : 10;

                float bobY = Mathf.Sin(Time.unscaledTime * 3.8f + c.charID) * 3.0f;
                int drawX = c.cx;
                int drawY = Mathf.RoundToInt(c.cy + bobY);

                // Only show evolved aura ring once Pokémon has actually evolved (form >= 1)
                if (form >= 1)
                {
                    Color auraCol = GetFormAuraColor(form, pet.tierColor);
                    global::Image auraImg = GetAuraImage(form, auraCol);
                    if (auraImg != null)
                    {
                        int aw = form >= 2 ? 52 : 42;
                        int ah = form >= 2 ? 18 : 14;
                        g.drawImageScale(auraImg, drawX - aw / 2, c.cy - ah / 2 + 2, aw, ah, 0);
                    }
                }

                int sz = form >= 3 ? 74 : (form == 2 ? 68 : (form == 1 ? 62 : 58));
                float lunge = (_boltActive && (Time.unscaledTime - _boltStartTime) < 0.25f) ? (c.cdir * 1f) : 0f;
                Draw3DCompanionAt(g, pet, form, drawX, drawY + 6, sz, c.cdir, lunge);

                // Draw companion caption cleanly BELOW feet so it never overlaps red NPC names above!
                string tag = form >= 3 ? "[CĐ] " : (form == 2 ? "[CH] " : (form == 1 ? "[BC] " : ""));
                string label = $"{tag}{pet.name} Lv.{lv}";
                mFont.tahoma_7b_yellow.drawString(g, label, drawX, c.cy + 10, mFont.CENTER);

                if (isMyDisciple)
                    UpdateAndPaintAssistBolt(g, Char.myCharz(), pet, drawX, drawY - sz / 2, Time.unscaledTime);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void PaintCompanion(mGraphics g)
        {
            if (g == null) return;
            CheckBossDefeatRandomPokemonDrop(Time.unscaledTime);
            if (!PokePetProgressStore.IsCompanionFollowing) return;
            if (Main.PauseNroGui) return;
            if (Mathf.Abs(Time.frameCount - _lastServerDisciplePaintFrame) <= 1) return;

            try
            {
                Char me = Char.myCharz();
                if (me == null) return;

                int rIdx = Mathf.Clamp(PokePetProgressStore.ActiveCompanionRosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);
                var pet = DragonHeraPetUI.Roster[rIdx];
                int form = PokePetProgressStore.GetForm(pet.slug);
                int lv = PokePetProgressStore.GetLevel(pet.slug);
                int stars = PokePetProgressStore.GetStars(pet.slug);

                float targetX = me.cx - me.cdir * 42f;
                float targetY = me.cy - 2f;

                int curMap = TileMap.mapID;
                float distSq = (_petX - targetX) * (_petX - targetX) + (_petY - targetY) * (_petY - targetY);
                if (!_posInitialized || curMap != _lastMapId || distSq > 260f * 260f)
                {
                    _petX = targetX;
                    _petY = targetY;
                    _petDir = me.cdir;
                    _lastMapId = curMap;
                    _posInitialized = true;
                }
                else
                {
                    float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.004f, 0.05f);
                    float lerp = 1f - Mathf.Exp(-7.5f * dt);
                    _petX = Mathf.Lerp(_petX, targetX, lerp);
                    _petY = Mathf.Lerp(_petY, targetY, lerp);
                    if (Mathf.Abs(targetX - _petX) > 3f)
                        _petDir = (targetX > _petX) ? 1 : -1;
                    else
                        _petDir = me.cdir;
                }

                float t = Time.unscaledTime;
                float bobY = Mathf.Sin(t * 3.8f) * 3.5f;
                int drawX = Mathf.RoundToInt(_petX);
                int drawY = Mathf.RoundToInt(_petY + bobY);

                // 1. Only show evolved ground aura ring when Pokémon has evolved (form >= 1)
                if (form >= 1)
                {
                    Color auraCol = GetFormAuraColor(form, pet.tierColor);
                    global::Image auraImg = GetAuraImage(form, auraCol);
                    if (auraImg != null)
                    {
                        int auraW = form >= 2 ? 52 : 42;
                        int auraH = form >= 2 ? 18 : 14;
                        g.drawImageScale(auraImg, drawX - auraW / 2, Mathf.RoundToInt(_petY) - auraH / 2 + 2, auraW, auraH, 0);
                    }
                }

                // 2. TRUE LIVE 3D ANIMATED POKÉMON MODEL (transparent RenderTexture, zero square border!)
                int sz = form >= 3 ? 74 : (form == 2 ? 68 : (form == 1 ? 62 : 58));
                float lunge = (_boltActive && (t - _boltStartTime) < 0.25f) ? (_petDir * 1f) : 0f;
                Draw3DCompanionAt(g, pet, form, drawX, drawY + 6, sz, _petDir, lunge);

                // 3. Clean floating Name + Form + Stars caption BELOW feet (never overlaps red NPC names!)
                string formTag = form >= 3 ? "[CĐ] " : (form == 2 ? "[CH] " : (form == 1 ? "[BC] " : ""));
                string caption = $"{formTag}{pet.name} Lv.{lv}" + (stars > 0 ? $" {stars}★" : "");
                mFont font = form >= 2 ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_green2;
                font.drawString(g, caption, drawX, Mathf.RoundToInt(_petY) + 10, mFont.CENTER);

                // 4. Assist Attack ("đi theo phụ")
                UpdateAndPaintAssistBolt(g, me, pet, drawX, drawY - sz / 2, t);
            }
            catch { }
        }

        private static Color GetFormAuraColor(int form, Color tierColor)
        {
            if (form >= 3) return new Color(1f, 0.25f, 0.38f, 0.90f);
            if (form == 2) return new Color(0.86f, 0.28f, 1f, 0.85f);
            if (form == 1) return new Color(1f, 0.72f, 0.14f, 0.82f);
            return new Color(tierColor.r, tierColor.g, tierColor.b, 0.72f);
        }

        private static void UpdateAndPaintAssistBolt(mGraphics g, Char me, DragonHeraPetUI.PetDef pet, int originX, int originY, float now)
        {
            if (!_boltActive && now >= _nextAssistAt && me.mobFocus != null && me.mobFocus.hp > 0 && me.mobFocus.status != 0 && me.mobFocus.status != 1)
            {
                float dx = me.mobFocus.x - originX;
                float dy = (me.mobFocus.y - 20) - originY;
                if (dx * dx + dy * dy <= 240f * 240f)
                {
                    var kit = PokeMonPetSkillsDB.Get(PokePetProgressStore.ResolveSkillKey(pet.slug));
                    int skIdx = UnityEngine.Random.Range(0, 3);
                    _boltSkillName = kit.skills[skIdx].name;
                    _boltColor = kit.themeColor;
                    _boltStartX = originX;
                    _boltStartY = originY;
                    _boltEndX = me.mobFocus.x;
                    _boltEndY = me.mobFocus.y - 20;
                    _boltStartTime = now;
                    _boltActive = true;
                    _nextAssistAt = now + 2.6f;
                }
            }

            if (!_boltActive) return;

            float u = (now - _boltStartTime) / _boltDuration;
            if (u >= 1.25f) { _boltActive = false; return; }

            global::Image boltImg = GetBoltImage(pet.slug, _boltColor);
            if (boltImg == null) return;

            if (u <= 1f)
            {
                float bx = Mathf.Lerp(_boltStartX, _boltEndX, u);
                float by = Mathf.Lerp(_boltStartY, _boltEndY, u) - Mathf.Sin(u * Mathf.PI) * 14f;
                g.drawImageScale(boltImg, Mathf.RoundToInt(bx) - 14, Mathf.RoundToInt(by) - 14, 28, 28, 0);
            }
            else
            {
                int burst = Mathf.RoundToInt(22 + (u - 1f) * 90f);
                g.drawImageScale(boltImg, Mathf.RoundToInt(_boltEndX) - burst / 2, Mathf.RoundToInt(_boltEndY) - burst / 2, burst, burst, 0);
                mFont.tahoma_7b_yellow.drawString(g, _boltSkillName + "!", Mathf.RoundToInt(_boltEndX), Mathf.RoundToInt(_boltEndY) - 26, mFont.CENTER);
            }
        }

        private static global::Image GetAuraImage(int form, Color col)
        {
            string key = $"aura_{form}_{Mathf.RoundToInt(col.r * 10)}_{Mathf.RoundToInt(col.g * 10)}";
            if (_auraCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int W = 64, H = 24;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color[W * H];
            for (int y = 0; y < H; y++)
            {
                float ny = (y - H * 0.5f) / (H * 0.45f);
                for (int x = 0; x < W; x++)
                {
                    float nx = (x - W * 0.5f) / (W * 0.45f);
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r > 1.0f) { px[y * W + x] = Color.clear; continue; }
                    float ring = Mathf.Exp(-Mathf.Pow((r - 0.78f) / 0.14f, 2f));
                    float fill = (1f - r) * 0.28f;
                    float a = Mathf.Clamp01((ring * 0.85f + fill) * col.a);
                    px[y * W + x] = new Color(col.r, col.g, col.b, a);
                }
            }
            tex.SetPixels(px);
            tex.Apply(false, false);

            var img = new global::Image();
            img.texture = tex;
            img.w = W;
            img.h = H;
            _auraCache[key] = img;
            return img;
        }

        private static global::Image GetBoltImage(string slug, Color col)
        {
            string key = "bolt_" + slug;
            if (_boltCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int S = 40;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
            var px = new Color[S * S];
            float c = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / (S * 0.48f);
                    if (d >= 1f) { px[y * S + x] = Color.clear; continue; }
                    float core = Mathf.Pow(1f - d, 2.2f);
                    Color cc = Color.Lerp(col, Color.white, core * 0.78f);
                    cc.a = Mathf.Clamp01(1f - d * d);
                    px[y * S + x] = cc;
                }
            }
            tex.SetPixels(px);
            tex.Apply(false, false);

            var img = new global::Image();
            img.texture = tex;
            img.w = S;
            img.h = S;
            _boltCache[key] = img;
            return img;
        }
    }
}
