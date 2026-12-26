using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace MubiPokemonUI
{
    [Serializable]
    public class LiveProgressionCfg
    {
        public int reqBaChu = 300;
        public int reqCongHuong = 300;
        public int reqDynamax = 1000;
        public int bossDropBaChu = 30;
        public int bossDropCongHuong = 25;
        public int bossDropDynamax = 60;
        public int bossDropExp = 12;
        public float bossDropPetChance = 100f;
        public float arenaRewardMult = 1.0f;
        public float eggRewardMult = 1.0f;
        public float arenaCritChance = 24f;
        public float arenaCritMult = 1.85f;
        public float arenaSkillDmgMult = 1.0f;
        public float companionAtkCooldown = 1.8f;
        public float companionDmgMult = 1.0f;
        public float upgradeCostMult = 1.0f;
    }

    [Serializable]
    public class LiveRewardBundle
    {
        public string id;
        public string code;
        public string title;
        public string subtitle;
        public string itemName;
        public string label;
        public string desc;
        public int day;
        public int minutes;
        public int reqVnd;
        public int minVnd;
        public bool enabled = true;
        public string grantPetSlug;
        public int baChu;
        public int congHuong;
        public int dynamax;
        public int exp;
        public int berry;
        public int skillBook;
        public int gearStone;
        public int trainPill;
        public int geneDna;
    }

    [Serializable]
    public class LiveRechargeCfg
    {
        public bool enabled = true;
        public int promoMultiplier = 2;
        public string promoBanner = "KHUYẾN MÃI NẠP x2 TOÀN SERVER — TÍCH NẠP NHẬN POKÉMON 3D!";
        public string paymentInfo = "Liên hệ Admin để nạp nhanh — Tự động cộng Tích Nạp vào nhân vật!";
        public LiveRewardBundle firstRecharge = new LiveRewardBundle();
        public LiveRewardBundle[] cumulativeMilestones = new LiveRewardBundle[0];
        public LiveRewardBundle[] dailyMilestones = new LiveRewardBundle[0];
    }

    [Serializable]
    public class LiveSkillOverride
    {
        public string name;
        public string element;
        public float dmgMult;
        public string effectNote;
    }

    [Serializable]
    public class LivePokemonOverride
    {
        public string slug;
        public string name;
        public string tierLabel;
        public string elem1;
        public string elem2;
        public int hp;
        public int atk;
        public int def;
        public int spd;
        public LiveSkillOverride[] skills;
    }

    [Serializable]
    public class LiveEggPetPoolEntry
    {
        public string slug;
        public float weight = 10f;
    }

    [Serializable]
    public class LiveEggTierCfg
    {
        public int itemId;
        public bool enabled = true;
        public string title;
        public string desc;
        public string defaultCurrency = "ngoc";
        public bool allowNgoc = true;
        public bool allowVang = true;
        public bool allowCoin = true;
        public bool allowGoldBar = true;
        public int costNgoc = 50;
        public int costNgoc10 = 450;
        public int costDiamond = 50;
        public int costDiamond10 = 450;
        public long costVang = 5000000;
        public long costVang10 = 45000000;
        public int costCoin = 1000;
        public int costCoin10 = 9000;
        public int costGoldBar = 1;
        public int costGoldBar10 = 9;
        public float rateThuong = 30f;
        public float rateHiem = 35f;
        public float rateSsr = 22f;
        public float rateBaChu = 9f;
        public float rateCongHuong = 3f;
        public float rateCucDai = 0.8f;
        public float rateThanThoai = 0.2f;
        public LiveEggPetPoolEntry[] petPool = new LiveEggPetPoolEntry[0];
    }

    [Serializable]
    public class LiveGameConfig
    {
        public int configVersion = 1;
        public string updatedAt = "";
        public string serverNotice = "";
        public string[] starterPetSlugs = new string[0];
        public LiveProgressionCfg progression = new LiveProgressionCfg();
        public LiveRechargeCfg recharge = new LiveRechargeCfg();
        public LiveEggTierCfg[] eggTiers = new LiveEggTierCfg[0];
        public LiveRewardBundle[] checkinDays = new LiveRewardBundle[0];
        public LiveRewardBundle[] onlineMilestones = new LiveRewardBundle[0];
        public LiveRewardBundle[] dailyQuests = new LiveRewardBundle[0];
        public LiveRewardBundle[] customEvents = new LiveRewardBundle[0];
        public LivePokemonOverride[] pokemonOverrides = new LivePokemonOverride[0];
    }

    [Serializable]
    public class PlayerTopupStatus
    {
        public bool ok;
        public string username;
        public int totalVnd;
        public int dailyVnd;
        public int vndBalance;
        public int coinBalance;
        public long goldBalance;
        public int thoiVang;
        public int diamondBalance;
        public string today;
    }

    [Serializable]
    public class GiftcodeRedeemResponse
    {
        public bool ok;
        public string error;
        public LiveRewardBundle reward;
    }

    [Serializable]
    public class EggHatchResponse
    {
        public bool ok;
        public string error;
        public long remainGold;
        public int remainDiamond;
        public int remainCoin;
        public int remainGoldBar;
        public long costPaid;
        public string currency;
    }

    /// <summary>
    /// Zero-APK-Update Live-Ops Remote Config Client.
    /// Automatically syncs live_config.json from VPS Admin Panel (http://103.82.135.229:8088)
    /// on launch and every 45 seconds, hot-patching Pokémon stats, 4 skills, Evolution costs,
    /// Boss/3v3/Egg rewards, Events, Recharge/Top-Up milestones, and Giftcode redemption in real time!
    /// </summary>
    public class PokeLiveConfigManager : MonoBehaviour
    {
        public static PokeLiveConfigManager Instance { get; private set; }
        public static LiveGameConfig Current { get; private set; } = new LiveGameConfig();
        public static PlayerTopupStatus CachedTopup { get; private set; } = new PlayerTopupStatus();
        public static event Action OnConfigUpdated;

        private const string CACHE_KEY = "MUBI_LIVE_CFG_JSON_V1";
        private const string DEFAULT_PANEL_BASE = "http://103.82.135.229:8088";
        private float _nextSyncTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBoot()
        {
            Ensure();
        }

        public static PokeLiveConfigManager Ensure()
        {
            if (Instance != null) return Instance;
            var existing = FindObjectOfType<PokeLiveConfigManager>();
            if (existing != null) { Instance = existing; return Instance; }
            var go = new GameObject("PokeLiveConfigManager_Host");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<PokeLiveConfigManager>();
            return Instance;
        }

        public static string GetPanelBaseUrl()
        {
            try
            {
                if (ServerListScreen.address != null && ServerListScreen.ipSelect >= 0 && ServerListScreen.ipSelect < ServerListScreen.address.Length)
                {
                    string ip = ServerListScreen.address[ServerListScreen.ipSelect];
                    if (!string.IsNullOrEmpty(ip) && ip != "127.0.0.1" && ip != "localhost")
                        return "http://" + ip.Trim() + ":8088";
                }
            }
            catch { }
            return DEFAULT_PANEL_BASE;
        }

        public static string GetCurrentPlayerKey()
        {
            try
            {
                string acc = Rms.loadRMSString("acc");
                if (!string.IsNullOrEmpty(acc)) return acc.Trim();
            }
            catch { }
            try
            {
                var c = Char.myCharz();
                if (c != null && !string.IsNullOrEmpty(c.cName)) return c.cName.Trim();
            }
            catch { }
            return "guest";
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load cached JSON immediately so game has latest live rules even before network completes
            string cached = PlayerPrefs.GetString(CACHE_KEY, "");
            if (!string.IsNullOrEmpty(cached))
                TryParseAndApplyConfig(cached, false);

            RefreshNow();
        }

        private void Update()
        {
            if (Time.unscaledTime >= _nextSyncTime)
            {
                _nextSyncTime = Time.unscaledTime + 45f;
                StartCoroutine(CoFetchLiveConfig());
            }
        }

        public void RefreshNow(Action onDone = null)
        {
            _nextSyncTime = Time.unscaledTime + 45f;
            StartCoroutine(CoFetchLiveConfig(onDone));
        }

        private IEnumerator CoFetchLiveConfig(Action onDone = null)
        {
            string url = GetPanelBaseUrl() + "/api/live-config.json?t=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            using (var req = UnityWebRequest.Get(url))
            {
                req.timeout = 8;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    string json = req.downloadHandler.text;
                    if (TryParseAndApplyConfig(json, true))
                    {
                        PlayerPrefs.SetString(CACHE_KEY, json);
                        PlayerPrefs.Save();
                    }
                }
            }
            onDone?.Invoke();
        }

        public void FetchPlayerTopup(Action<PlayerTopupStatus> onResult)
        {
            StartCoroutine(CoFetchPlayerTopup(onResult));
        }

        private IEnumerator CoFetchPlayerTopup(Action<PlayerTopupStatus> onResult)
        {
            string user = UnityWebRequest.EscapeURL(GetCurrentPlayerKey());
            string url = GetPanelBaseUrl() + "/api/player-topup?user=" + user;
            using (var req = UnityWebRequest.Get(url))
            {
                req.timeout = 8;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var st = JsonUtility.FromJson<PlayerTopupStatus>(req.downloadHandler.text);
                        if (st != null && st.ok) CachedTopup = st;
                    }
                    catch { }
                }
            }
            onResult?.Invoke(CachedTopup);
        }

        public void RedeemGiftcode(string code, Action<bool, string> onResult)
        {
            StartCoroutine(CoRedeemGiftcode(code, onResult));
        }

        private IEnumerator CoRedeemGiftcode(string code, Action<bool, string> onResult)
        {
            string cleanCode = (code ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(cleanCode))
            {
                onResult?.Invoke(false, "Vui lòng nhập mã Giftcode!");
                yield break;
            }
            string user = GetCurrentPlayerKey().Replace("\"", "");
            string payload = "{\"code\":\"" + cleanCode.Replace("\"", "") + "\",\"user\":\"" + user + "\"}";
            string url = GetPanelBaseUrl() + "/api/redeem-giftcode";

            using (var req = new UnityWebRequest(url, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(payload));
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                req.timeout = 8;
                yield return req.SendWebRequest();

                string body = req.downloadHandler != null ? req.downloadHandler.text : "";
                GiftcodeRedeemResponse resp = null;
                try { resp = JsonUtility.FromJson<GiftcodeRedeemResponse>(body); } catch { }

                if (resp != null && resp.ok && resp.reward != null)
                {
                    string summary = GrantRewardBundle(resp.reward);
                    onResult?.Invoke(true, $"Đổi mã {cleanCode} thành công! Nhận: {summary}");
                }
                else
                {
                    string err = (resp != null && !string.IsNullOrEmpty(resp.error))
                        ? resp.error
                        : "Không kết nối được server Giftcode hoặc mã không hợp lệ!";
                    onResult?.Invoke(false, err);
                }
            }
        }

        public void RequestEggHatch(int tierIdx, int count, string currency, long cost, Action<bool, string, EggHatchResponse> onResult)
        {
            StartCoroutine(CoRequestEggHatch(tierIdx, count, currency, cost, onResult));
        }

        private IEnumerator CoRequestEggHatch(int tierIdx, int count, string currency, long cost, Action<bool, string, EggHatchResponse> onResult)
        {
            string user = GetCurrentPlayerKey().Replace("\"", "");
            string cur = (currency ?? "ngoc").Replace("\"", "");
            string payload = "{\"user\":\"" + user + "\",\"tierIdx\":" + tierIdx + ",\"count\":" + count + ",\"currency\":\"" + cur + "\",\"cost\":" + cost + "}";
            string url = GetPanelBaseUrl() + "/api/hatch-egg";

            using (var req = new UnityWebRequest(url, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(payload));
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                req.timeout = 8;
                yield return req.SendWebRequest();

                string body = req.downloadHandler != null ? req.downloadHandler.text : "";
                EggHatchResponse resp = null;
                try { resp = JsonUtility.FromJson<EggHatchResponse>(body); } catch { }

                if (resp != null && resp.ok)
                {
                    if (CachedTopup != null)
                    {
                        CachedTopup.goldBalance = resp.remainGold;
                        CachedTopup.diamondBalance = resp.remainDiamond;
                        CachedTopup.coinBalance = resp.remainCoin;
                        CachedTopup.vndBalance = resp.remainCoin;
                        CachedTopup.thoiVang = resp.remainGoldBar;
                    }
                    onResult?.Invoke(true, "OK", resp);
                }
                else
                {
                    string err = (resp != null && !string.IsNullOrEmpty(resp.error))
                        ? resp.error
                        : "Không đủ tiền tệ (Ngọc / Vàng / Coin) hoặc không kết nối được máy chủ Ấp Pet!";
                    onResult?.Invoke(false, err, resp);
                }
            }
        }

        public static string GrantRewardBundle(LiveRewardBundle r)
        {
            if (r == null) return "";
            var sb = new StringBuilder();
            if (r.baChu > 0) { PokePetProgressStore.ShardsBaChu += r.baChu; sb.Append($"+{r.baChu} Mảnh BC "); }
            if (r.congHuong > 0) { PokePetProgressStore.ShardsCongHuong += r.congHuong; sb.Append($"+{r.congHuong} Mảnh CH "); }
            if (r.dynamax > 0) { PokePetProgressStore.ShardsDynamax += r.dynamax; sb.Append($"+{r.dynamax} Dynamax "); }
            if (r.exp > 0) { PokePetProgressStore.ExpStones += r.exp; sb.Append($"+{r.exp} EXP "); }
            if (r.berry > 0) { PokePetProgressStore.Berries += r.berry; sb.Append($"+{r.berry} Berry "); }
            if (r.skillBook > 0) { PokePetProgressStore.SkillBooks += r.skillBook; sb.Append($"+{r.skillBook} Sách KN "); }
            if (r.gearStone > 0) { PokePetProgressStore.GearStones += r.gearStone; sb.Append($"+{r.gearStone} Đá C.Hoá "); }
            if (r.trainPill > 0) { PokePetProgressStore.TrainPills += r.trainPill; sb.Append($"+{r.trainPill} Viên HL "); }
            if (r.geneDna > 0) { PokePetProgressStore.GeneDna += r.geneDna; sb.Append($"+{r.geneDna} DNA "); }
            if (!string.IsNullOrEmpty(r.grantPetSlug))
            {
                for (int i = 0; i < DragonHeraPetUI.Roster.Length; i++)
                {
                    if (string.Equals(DragonHeraPetUI.Roster[i].slug, r.grantPetSlug, StringComparison.OrdinalIgnoreCase))
                    {
                        var pet = DragonHeraPetUI.Roster[i];
                        bool isNew = PokePetProgressStore.UnlockPokemon(pet.slug, pet.tierLabel, out string bonus);
                        PokePetProgressStore.ActiveCompanionRosterIndex = i;
                        PokePetProgressStore.IsCompanionFollowing = true;
                        sb.Append(isNew ? $"& MỞ KHÓA Pet 3D {pet.name}!" : $"& {pet.name} ({bonus})!");
                        break;
                    }
                }
            }
            return sb.Length > 0 ? sb.ToString().Trim() : "Quà đặc biệt";
        }

        private static bool TryParseAndApplyConfig(string json, bool notify)
        {
            if (string.IsNullOrEmpty(json) || !json.Contains("configVersion")) return false;
            try
            {
                var parsed = JsonUtility.FromJson<LiveGameConfig>(json);
                if (parsed == null) return false;
                if (parsed.progression == null) parsed.progression = new LiveProgressionCfg();
                if (parsed.recharge == null) parsed.recharge = new LiveRechargeCfg();
                Current = parsed;
                ApplyLiveOverridesToRuntime(parsed);
                if (notify) OnConfigUpdated?.Invoke();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void ApplyLiveOverridesToRuntime(LiveGameConfig cfg)
        {
            // 1. Hot-patch Evolution Requirements & Starter Pokémon
            if (cfg.progression != null)
            {
                PokePetProgressStore.ReqBaChuLive = Mathf.Max(1, cfg.progression.reqBaChu);
                PokePetProgressStore.ReqCongHuongLive = Mathf.Max(1, cfg.progression.reqCongHuong);
                PokePetProgressStore.ReqDynamaxLive = Mathf.Max(1, cfg.progression.reqDynamax);
            }
            if (cfg.starterPetSlugs != null && cfg.starterPetSlugs.Length > 0)
            {
                PokePetProgressStore.ApplyLiveStarterPets(cfg.starterPetSlugs);
            }

            // 2. Hot-patch Pokémon Stats & 4 Skills across DragonHeraPetUI.Roster & PokeMonPetSkillsDB!
            if (cfg.pokemonOverrides == null) return;
            for (int i = 0; i < cfg.pokemonOverrides.Length; i++)
            {
                var ov = cfg.pokemonOverrides[i];
                if (ov == null || string.IsNullOrEmpty(ov.slug)) continue;

                for (int r = 0; r < DragonHeraPetUI.Roster.Length; r++)
                {
                    if (!string.Equals(DragonHeraPetUI.Roster[r].slug, ov.slug, StringComparison.OrdinalIgnoreCase)) continue;
                    var p = DragonHeraPetUI.Roster[r];
                    if (!string.IsNullOrEmpty(ov.name)) p.name = ov.name;
                    if (!string.IsNullOrEmpty(ov.tierLabel)) p.tierLabel = ov.tierLabel;
                    if (!string.IsNullOrEmpty(ov.elem1)) p.elem1 = ov.elem1;
                    if (ov.elem2 != null) p.elem2 = ov.elem2;
                    if (ov.hp > 0) p.hp = ov.hp;
                    if (ov.atk > 0) p.atk = ov.atk;
                    if (ov.def > 0) p.def = ov.def;
                    if (ov.spd > 0) p.spd = ov.spd;
                    DragonHeraPetUI.Roster[r] = p;
                    break;
                }

                if (ov.skills != null && ov.skills.Length > 0)
                {
                    var kit = PokeMonPetSkillsDB.Get(PokePetProgressStore.ResolveSkillKey(ov.slug));
                    if (kit != null && kit.skills != null)
                    {
                        for (int s = 0; s < Mathf.Min(4, ov.skills.Length); s++)
                        {
                            var sov = ov.skills[s];
                            if (sov == null) continue;
                            if (!string.IsNullOrEmpty(sov.name)) kit.skills[s].name = sov.name;
                            if (!string.IsNullOrEmpty(sov.element)) kit.skills[s].element = sov.element;
                            if (sov.dmgMult > 0.05f) kit.skills[s].dmgMult = sov.dmgMult;
                            if (!string.IsNullOrEmpty(sov.effectNote)) kit.skills[s].effectNote = sov.effectNote;
                        }
                    }
                }
            }
        }
    }
}
