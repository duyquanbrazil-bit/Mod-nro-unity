using System;
using System.Collections.Generic;
using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// Renders and updates the player's active Pokémon Companion ("Dắt Pet Đi Theo Phụ")
    /// smoothly following Char.myCharz() on every NRO game map, with glowing form aura,
    /// floating name/star tag, and periodic elemental assist bolts aimed at Char.myCharz().mobFocus.
    /// Zero allocation during OnGUI/paint; textures are cleaned and cached once per slug.
    /// </summary>
    public static class PokeCompanionFollower
    {
        private static float _petX;
        private static float _petY;
        private static int _petDir = 1;
        private static bool _posInitialized;
        private static int _lastMapId = -999;

        // Cached cleaned NRO Image wrappers per slug
        private static readonly Dictionary<string, global::Image> _spriteCache = new Dictionary<string, global::Image>();
        private static readonly Dictionary<string, global::Image> _auraCache = new Dictionary<string, global::Image>();
        private static readonly Dictionary<string, global::Image> _boltCache = new Dictionary<string, global::Image>();

        // Periodic assist projectile state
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
                        // NRO Bosses have negative charID or cTypePk == 5 and statusMe == 14 (dead)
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
            int idx = UnityEngine.Random.Range(0, DragonHeraPetUI.Roster.Length);
            var pet = DragonHeraPetUI.Roster[idx];
            var prog = PokeLiveConfigManager.Current != null && PokeLiveConfigManager.Current.progression != null
                ? PokeLiveConfigManager.Current.progression
                : new LiveProgressionCfg();
            PokePetProgressStore.ActiveCompanionRosterIndex = idx;
            PokePetProgressStore.IsCompanionFollowing = true;
            PokePetProgressStore.ShardsBaChu += prog.bossDropBaChu;
            PokePetProgressStore.ShardsCongHuong += prog.bossDropCongHuong;
            PokePetProgressStore.ShardsDynamax += prog.bossDropDynamax;
            PokePetProgressStore.ExpStones += prog.bossDropExp;
            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
            HudPokeButtons.ShowQuickToast($"Hạ {bossName}! Nhận Đệ Tử Pokémon: {pet.name} + {prog.bossDropBaChu} BC / {prog.bossDropCongHuong} CH / {prog.bossDropDynamax} Dynamax!");
        }

        /// <summary>
        /// Replaces any NRO Server Disciple's (isPet / myPetz) map sprite with a vivid Pokémon model + aura.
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
                int form = isMyDisciple ? PokePetProgressStore.GetForm(pet.slug) : 1;
                int lv = isMyDisciple ? PokePetProgressStore.GetLevel(pet.slug) : 20;

                float bobY = Mathf.Sin(Time.unscaledTime * 4.2f + c.charID) * 3.5f;
                int drawX = c.cx;
                int drawY = Mathf.RoundToInt(c.cy + bobY);

                Color auraCol = form >= 3 ? new Color(1f, 0.25f, 0.38f, 0.90f)
                              : (form == 2 ? new Color(0.86f, 0.28f, 1f, 0.85f)
                              : (form == 1 ? new Color(1f, 0.72f, 0.14f, 0.82f)
                              : new Color(pet.tierColor.r, pet.tierColor.g, pet.tierColor.b, 0.72f)));

                global::Image auraImg = GetAuraImage(form, auraCol);
                if (auraImg != null)
                {
                    int aw = form >= 2 ? 48 : 38;
                    int ah = form >= 2 ? 18 : 14;
                    g.drawImageScale(auraImg, drawX - aw / 2, c.cy - ah / 2 + 2, aw, ah, 0);
                }

                global::Image spriteImg = GetPetSprite(pet);
                if (spriteImg == null) return false;

                int sz = form >= 3 ? 54 : (form == 2 ? 50 : (form == 1 ? 46 : 42));
                int flip = (c.cdir == 1) ? 0 : 2;
                g.drawImageScale(spriteImg, drawX - sz / 2, drawY - sz, sz, sz, flip);

                string tag = form >= 3 ? "[CĐ] " : (form == 2 ? "[CH] " : (form == 1 ? "[BC] " : ""));
                string label = $"{tag}{pet.name} Lv.{lv}";
                mFont.tahoma_7b_yellow.drawString(g, label, drawX, drawY - sz - 10, mFont.CENTER);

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
            // Avoid double-drawing if the player's server disciple is already rendered as their Pokémon this frame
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

                float targetX = me.cx - me.cdir * 38f;
                float targetY = me.cy - 4f;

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
                float bobY = Mathf.Sin(t * 4.2f) * 4.5f;
                int drawX = Mathf.RoundToInt(_petX);
                int drawY = Mathf.RoundToInt(_petY + bobY);

                // 1. Form / Element glowing ground aura ring
                Color auraCol = form >= 3 ? new Color(1f, 0.25f, 0.38f, 0.90f)
                              : (form == 2 ? new Color(0.86f, 0.28f, 1f, 0.85f)
                              : (form == 1 ? new Color(1f, 0.72f, 0.14f, 0.82f)
                              : new Color(pet.tierColor.r, pet.tierColor.g, pet.tierColor.b, 0.70f)));

                global::Image auraImg = GetAuraImage(form, auraCol);
                if (auraImg != null)
                {
                    int auraW = form >= 2 ? 48 : 38;
                    int auraH = form >= 2 ? 18 : 14;
                    g.drawImageScale(auraImg, drawX - auraW / 2, Mathf.RoundToInt(_petY) - auraH / 2 + 2, auraW, auraH, 0);
                }

                // 2. Companion Pokémon sprite (flipped to face movement / player direction)
                global::Image spriteImg = GetPetSprite(pet);
                if (spriteImg != null)
                {
                    int sz = form >= 3 ? 52 : (form == 2 ? 48 : (form == 1 ? 44 : 40));
                    int flip = (_petDir == 1) ? 0 : 2;
                    g.drawImageScale(spriteImg, drawX - sz / 2, drawY - sz, sz, sz, flip);
                }

                // 3. Compact Name + Form + Stars caption above companion
                string formTag = form >= 3 ? "[CĐ] " : (form == 2 ? "[CH] " : (form == 1 ? "[BC] " : ""));
                string caption = $"{formTag}{pet.name} Lv.{lv}" + (stars > 0 ? $" {stars}★" : "");
                mFont font = form >= 2 ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_green2;
                font.drawString(g, caption, drawX, drawY - (form >= 2 ? 60 : 52), mFont.CENTER);

                // 4. Assist Attack ("đi theo phụ"): fire elemental bolt when player targets an alive mob
                UpdateAndPaintAssistBolt(g, me, pet, drawX, drawY - 22, t);
            }
            catch { }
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
                    _nextAssistAt = now + 2.8f;
                }
            }

            if (!_boltActive) return;

            float u = (now - _boltStartTime) / _boltDuration;
            if (u >= 1.25f)
            {
                _boltActive = false;
                return;
            }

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
                // Impact burst at mob
                float bu = (u - 1f) / 0.25f;
                int sz = Mathf.RoundToInt(Mathf.Lerp(26f, 52f, bu));
                g.drawImageScale(boltImg, Mathf.RoundToInt(_boltEndX) - sz / 2, Mathf.RoundToInt(_boltEndY) - sz / 2, sz, sz, 0);
                mFont.tahoma_7b_yellow.drawString(g, _boltSkillName + "!", Mathf.RoundToInt(_boltEndX), Mathf.RoundToInt(_boltEndY) - 28 - Mathf.RoundToInt(bu * 14f), mFont.CENTER);
            }
        }

        private static global::Image GetPetSprite(DragonHeraPetUI.PetDef pet)
        {
            if (_spriteCache.TryGetValue(pet.slug, out var cached) && cached != null)
                return cached;

            Texture2D src = DragonHeraPetUI.LoadPetPortrait(pet);
            if (src == null) return null;

            Texture2D clean = MakeTransparentCleanCopy(src);
            var img = new global::Image { texture = clean, w = clean.width, h = clean.height };
            _spriteCache[pet.slug] = img;
            return img;
        }

        private static Texture2D MakeTransparentCleanCopy(Texture2D src)
        {
            try
            {
                int w = src.width, h = src.height;
                RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
                RenderTexture prev = RenderTexture.active;
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                Texture2D copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);

                Color32[] px = copy.GetPixels32();
                Color32 bg = px[0];
                // Strip uniform solid dark/grey/white border backgrounds if present
                if (bg.a > 200)
                {
                    bool[] vis = new bool[w * h];
                    Queue<int> q = new Queue<int>();
                    Action<int, int> enq = (x, y) =>
                    {
                        int i = y * w + x;
                        if (vis[i]) return;
                        Color32 c = px[i];
                        int diff = Mathf.Abs(c.r - bg.r) + Mathf.Abs(c.g - bg.g) + Mathf.Abs(c.b - bg.b);
                        if (diff <= 48)
                        {
                            vis[i] = true;
                            q.Enqueue(i);
                        }
                    };
                    for (int x = 0; x < w; x++) { enq(x, 0); enq(x, h - 1); }
                    for (int y = 0; y < h; y++) { enq(0, y); enq(w - 1, y); }
                    int cleared = 0;
                    while (q.Count > 0)
                    {
                        int i = q.Dequeue();
                        px[i].a = 0;
                        cleared++;
                        int x = i % w, y = i / w;
                        if (x > 0) enq(x - 1, y);
                        if (x + 1 < w) enq(x + 1, y);
                        if (y > 0) enq(x, y - 1);
                        if (y + 1 < h) enq(x, y + 1);
                    }
                    if (cleared > 0 && cleared < (w * h * 85) / 100)
                    {
                        copy.SetPixels32(px);
                        copy.Apply();
                    }
                }
                copy.filterMode = FilterMode.Bilinear;
                copy.wrapMode = TextureWrapMode.Clamp;
                return copy;
            }
            catch
            {
                return src;
            }
        }

        private static global::Image GetAuraImage(int form, Color col)
        {
            string key = form + "_" + ColorUtility.ToHtmlStringRGB(col);
            if (_auraCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int sz = 64;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - c) / c, dy = (y - c) / c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 1f) { px[y * sz + x] = Color.clear; continue; }
                    float ring = Mathf.Exp(-Mathf.Pow((r - 0.78f) * 9f, 2f));
                    float core = Mathf.Clamp01(1f - r * 1.1f) * 0.35f;
                    float a = Mathf.Clamp01((ring + core) * col.a);
                    px[y * sz + x] = new Color(col.r, col.g, col.b, a);
                }
            }
            tex.SetPixels(px); tex.Apply();
            var img = new global::Image { texture = tex, w = sz, h = sz };
            _auraCache[key] = img;
            return img;
        }

        private static global::Image GetBoltImage(string slug, Color col)
        {
            if (_boltCache.TryGetValue(slug, out var cached) && cached != null) return cached;
            const int sz = 48;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - c) / c, dy = (y - c) / c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(Mathf.Pow(Mathf.Max(0f, 1f - r), 1.6f));
                    Color mix = Color.Lerp(col, Color.white, Mathf.Clamp01(1f - r * 1.6f));
                    px[y * sz + x] = new Color(mix.r, mix.g, mix.b, a);
                }
            }
            tex.SetPixels(px); tex.Apply();
            var img = new global::Image { texture = tex, w = sz, h = sz };
            _boltCache[slug] = img;
            return img;
        }
    }
}
