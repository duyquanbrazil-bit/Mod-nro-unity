using System;
using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// Unified Pet 7-Tab Upgrade Store (Thuộc Tính, Thân Mật, Kỹ Năng, Trang Bị Pet, Huấn Luyện EV,
    /// Tiến Hoá 3 Bậc chuẩn xác, Gen IV), 3-Slot 3v3 Squad, Companion Pet Follow, and Event Rewards.
    /// Evolution rules (exact user spec):
    ///   - Thường -> Bá Chủ:     300 Mảnh Bá Chủ
    ///   - Bá Chủ -> Cộng Hưởng: Bắt buộc đã đạt Bá Chủ + 300 Mảnh Cộng Hưởng
    ///   - Cộng Hưởng -> Cực Đại (Dynamax): Bắt buộc đã đạt Cộng Hưởng + 1000 Mảnh Dynamax
    /// </summary>
    public static class PokePetProgressStore
    {
        private const string PFX = "POKENRO_V3_PET_";

        public const int REQ_SHARDS_BACHU = 300;
        public const int REQ_SHARDS_CONGHUONG = 300;
        public const int REQ_SHARDS_DYNAMAX = 1000;

        public static int ReqBaChuLive = REQ_SHARDS_BACHU;
        public static int ReqCongHuongLive = REQ_SHARDS_CONGHUONG;
        public static int ReqDynamaxLive = REQ_SHARDS_DYNAMAX;

        public static bool IsLiveRewardClaimed(string key) => PlayerPrefs.GetInt(PFX + "LIVE_CLM_" + key, 0) == 1;
        public static void MarkLiveRewardClaimed(string key) { PlayerPrefs.SetInt(PFX + "LIVE_CLM_" + key, 1); PlayerPrefs.Save(); }

        public struct EvoRequirement
        {
            public int currentForm;
            public int targetForm; // 1 = Bá Chủ, 2 = Cộng Hưởng, 3 = Cực Đại (Dynamax)
            public string targetFormName;
            public string matName;
            public int reqMatCount;
            public int haveMatCount;
            public bool prevFormSatisfied;
            public bool canEvolve;
            public bool isMaxForm;
            public string summaryRichText;
            public string failReason;
        }

        public const string STARTER_SLUG = "eevee";

        public static int GetStarterRosterIndex()
        {
            var r = DragonHeraPetUI.Roster;
            for (int i = 0; i < r.Length; i++)
                if (string.Equals(r[i].slug, STARTER_SLUG, StringComparison.OrdinalIgnoreCase))
                    return i;
            return 0;
        }

        public static bool IsOwned(string slug)
        {
            EnsureStarterInit();
            if (string.IsNullOrEmpty(slug)) return false;
            if (string.Equals(slug, STARTER_SLUG, StringComparison.OrdinalIgnoreCase)) return true;
            return PlayerPrefs.GetInt(PFX + "OWN_V4_" + slug.ToLowerInvariant(), 0) == 1;
        }

        public static int GetOwnedCount()
        {
            EnsureStarterInit();
            int c = 0;
            var r = DragonHeraPetUI.Roster;
            for (int i = 0; i < r.Length; i++)
                if (IsOwned(r[i].slug)) c++;
            return c;
        }

        public static void ApplyLiveStarterPets(string[] slugs)
        {
            if (slugs == null || slugs.Length == 0) return;
            EnsureStarterInit();
            bool changed = false;
            for (int i = 0; i < slugs.Length; i++)
            {
                string s = (slugs[i] ?? "").Trim().ToLowerInvariant();
                if (string.IsNullOrEmpty(s)) continue;
                string key = PFX + "OWN_V4_" + s;
                if (PlayerPrefs.GetInt(key, 0) != 1)
                {
                    PlayerPrefs.SetInt(key, 1);
                    if (PlayerPrefs.GetInt(PFX + "LV_" + s, 0) < 10)
                        PlayerPrefs.SetInt(PFX + "LV_" + s, 10);
                    changed = true;
                }
            }
            if (changed) PlayerPrefs.Save();
        }

        /// <summary>
        /// Unlocks a Pokémon from Gacha Egg Hatching, Boss Drop, Giftcode, or Top-Up.
        /// Returns true if NEWLY unlocked; returns false if duplicate and converts it to Evolution Shards + EXP!
        /// </summary>
        public static bool UnlockPokemon(string slug, string tierLabel, out string bonusSummary)
        {
            EnsureStarterInit();
            bonusSummary = "";
            if (string.IsNullOrEmpty(slug)) return false;
            string key = PFX + "OWN_V4_" + slug.ToLowerInvariant();
            bool already = IsOwned(slug);
            if (!already)
            {
                PlayerPrefs.SetInt(key, 1);
                if (PlayerPrefs.GetInt(PFX + "LV_" + slug, 0) < 10)
                    PlayerPrefs.SetInt(PFX + "LV_" + slug, 10);
                PlayerPrefs.Save();
                bonusSummary = "MỞ KHÓA MỚI!";
                return true;
            }

            // Duplicate conversion into Shards + EXP
            if (tierLabel == "THẦN THOẠI")
            {
                ShardsDynamax += 60; ExpStones += 20;
                bonusSummary = "TRÙNG → +60 Dynamax, +20 EXP";
            }
            else if (tierLabel == "CỰC ĐẠI")
            {
                ShardsDynamax += 45; ExpStones += 15;
                bonusSummary = "TRÙNG → +45 Dynamax, +15 EXP";
            }
            else if (tierLabel == "CỘNG HƯỞNG")
            {
                ShardsCongHuong += 35; ExpStones += 12;
                bonusSummary = "TRÙNG → +35 Mảnh CH, +12 EXP";
            }
            else if (tierLabel == "BÁ CHỦ")
            {
                ShardsBaChu += 30; ExpStones += 10;
                bonusSummary = "TRÙNG → +30 Mảnh BC, +10 EXP";
            }
            else
            {
                ShardsBaChu += 15; ExpStones += 8;
                bonusSummary = "TRÙNG → +15 Mảnh BC, +8 EXP";
            }
            return false;
        }

        private static void EnsureStarterInit()
        {
            if (PlayerPrefs.GetInt(PFX + "INIT_V4_GACHA", 0) == 1) return;
            PlayerPrefs.SetInt(PFX + "INIT_V4_GACHA", 1);
            int starterIdx = GetStarterRosterIndex();
            PlayerPrefs.SetInt(PFX + "OWN_V4_" + STARTER_SLUG, 1);
            PlayerPrefs.SetInt(PFX + "COMP_IDX", starterIdx);
            PlayerPrefs.SetInt(PFX + "TEAM_0", starterIdx);
            PlayerPrefs.SetInt(PFX + "TEAM_1", starterIdx);
            PlayerPrefs.SetInt(PFX + "TEAM_2", starterIdx);
            if (PlayerPrefs.GetInt(PFX + "INIT_V3", 0) != 1)
            {
                PlayerPrefs.SetInt(PFX + "INIT_V3", 1);
                PlayerPrefs.SetInt(PFX + "MAT_BACHU", 120);
                PlayerPrefs.SetInt(PFX + "MAT_CONGHUONG", 60);
                PlayerPrefs.SetInt(PFX + "MAT_DYNAMAX", 100);
                PlayerPrefs.SetInt(PFX + "MAT_EXP", 50);
                PlayerPrefs.SetInt(PFX + "MAT_BERRY", 25);
                PlayerPrefs.SetInt(PFX + "MAT_SKILLBOOK", 20);
                PlayerPrefs.SetInt(PFX + "MAT_GEARSTONE", 25);
                PlayerPrefs.SetInt(PFX + "MAT_TRAINPILL", 30);
                PlayerPrefs.SetInt(PFX + "MAT_GENEDNA", 15);
                PlayerPrefs.SetInt(PFX + "ARENA_PTS", 100);
                PlayerPrefs.SetInt(PFX + "COMP_FOLLOW", 1);
            }
            PlayerPrefs.Save();
        }

        // === MATERIALS ===
        public static int ShardsBaChu
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_BACHU", 320)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_BACHU", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int ShardsCongHuong
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_CONGHUONG", 120)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_CONGHUONG", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int ShardsDynamax
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_DYNAMAX", 250)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_DYNAMAX", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int ExpStones
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_EXP", 80)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_EXP", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int Berries
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_BERRY", 40)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_BERRY", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int SkillBooks
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_SKILLBOOK", 30)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_SKILLBOOK", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int GearStones
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_GEARSTONE", 40)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_GEARSTONE", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int TrainPills
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_TRAINPILL", 50)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_TRAINPILL", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int GeneDna
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "MAT_GENEDNA", 25)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "MAT_GENEDNA", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int ArenaPoints
        {
            get { EnsureStarterInit(); return Mathf.Max(0, PlayerPrefs.GetInt(PFX + "ARENA_PTS", 100)); }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "ARENA_PTS", Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        // === TAB 1: THUỘC TÍNH (LEVEL + STARS — BẮT BUỘC TIẾN HOÁ TRƯỚC KHI THĂNG CẤP!) ===
        public static int GetLevel(string slug) => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "LV_" + slug, 10), 1, 120);
        public static int GetStars(string slug) => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "ST_" + slug, 0), 0, 10);
        public static int GetForm(string slug) => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "FM_" + slug, 0), 0, 3);

        public static int GetMaxLevelForForm(int form)
        {
            switch (form)
            {
                case 0: return 10;   // Trạng thái Thường: chưa mở khóa thăng cấp
                case 1: return 50;   // Sau khi tiến hoá Bá Chủ: mở tối đa Lv.50
                case 2: return 80;   // Sau khi tiến hoá Cộng Hưởng: mở tối đa Lv.80
                default: return 120; // Sau khi tiến hoá Cực Đại Dynamax: mở tối đa Lv.120
            }
        }

        public static int GetMaxStarsForForm(int form)
        {
            switch (form)
            {
                case 0: return 0;   // Trạng thái Thường: chưa mở khóa đột phá
                case 1: return 3;   // Bá Chủ: mở tối đa 3★
                case 2: return 6;   // Cộng Hưởng: mở tối đa 6★
                default: return 10; // Cực Đại Dynamax: mở tối đa 10★
            }
        }

        public static bool TryUpgradeLevel(string slug, out string msg)
        {
            EnsureStarterInit();
            int fm = GetForm(slug);
            if (fm < 1)
            {
                msg = "🔒 Chưa tiến hoá! Phải Tiến Hoá lên BÁ CHỦ (Tab Tiến Hoá) trước mới có thể Thăng Cấp!";
                return false;
            }
            int lv = GetLevel(slug);
            int maxLv = GetMaxLevelForForm(fm);
            if (lv >= maxLv)
            {
                msg = fm >= 3
                    ? $"Pet đã đạt cấp tối đa Lv.{maxLv}!"
                    : $"Đã đạt giới hạn Lv.{maxLv} của bậc {GetFormLabel(fm)}! Hãy Tiến Hoá lên bậc tiếp theo để mở giới hạn cấp!";
                return false;
            }
            int cost = 2 + (lv / 20);
            if (ExpStones < cost)
            {
                msg = $"Thiếu Đá EXP! Cần {cost} (đang có {ExpStones}). Kiếm thêm ở Đấu 3v3 / Sự Kiện / Trứng!";
                return false;
            }
            ExpStones -= cost;
            int nextLv = Mathf.Min(maxLv, lv + 5);
            PlayerPrefs.SetInt(PFX + "LV_" + slug, nextLv);
            PlayerPrefs.Save();
            msg = $"Nâng cấp Lv.{lv} → Lv.{nextLv}/{maxLv} (-{cost} Đá EXP)!";
            return true;
        }

        public static bool TryBreakthroughStar(string slug, out string msg)
        {
            EnsureStarterInit();
            int fm = GetForm(slug);
            if (fm < 1)
            {
                msg = "🔒 Chưa tiến hoá! Phải Tiến Hoá lên BÁ CHỦ (Tab Tiến Hoá) trước mới có thể Đột Phá Sao!";
                return false;
            }
            int st = GetStars(slug);
            int maxSt = GetMaxStarsForForm(fm);
            if (st >= maxSt)
            {
                msg = fm >= 3
                    ? $"Pet đã đạt tối đa {maxSt} ★!"
                    : $"Đã đạt giới hạn {maxSt} ★ của bậc {GetFormLabel(fm)}! Hãy Tiến Hoá lên bậc tiếp theo để mở giới hạn Sao!";
                return false;
            }
            int cost = 5 + st * 3;
            if (ExpStones < cost)
            {
                msg = $"Thiếu Đá EXP đột phá! Cần {cost} (có {ExpStones}).";
                return false;
            }
            ExpStones -= cost;
            int nextSt = st + 1;
            PlayerPrefs.SetInt(PFX + "ST_" + slug, nextSt);
            PlayerPrefs.Save();
            msg = $"Đột phá thành công {nextSt}/{maxSt} ★ (-{cost} Đá EXP)!";
            return true;
        }

        // === TAB 2: THÂN MẬT (FRIENDSHIP 0..50) ===
        public static int GetFriendship(string slug) => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "FR_" + slug, 1), 0, 50);

        public static bool TryFeedFriendship(string slug, int amount, out string msg)
        {
            EnsureStarterInit();
            int cur = GetFriendship(slug);
            if (cur >= 50) { msg = "Thân Mật đã đạt tối đa Lv.50!"; return false; }
            int cost = Mathf.Max(1, amount);
            if (Berries < cost)
            {
                msg = $"Thiếu Quả Berry! Cần {cost} (đang có {Berries}).";
                return false;
            }
            Berries -= cost;
            int next = Mathf.Min(50, cur + amount);
            PlayerPrefs.SetInt(PFX + "FR_" + slug, next);
            PlayerPrefs.Save();
            msg = $"Tăng Thân Mật Lv.{cur} → Lv.{next} (+{next * 2}% HP & +{next}% Chí mạng)!";
            return true;
        }

        // === TAB 3: KỸ NĂNG (4 SKILLS LV 1..20) ===
        public static int GetSkillLevel(string slug, int skillSlot)
            => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "SK_" + slug + "_" + skillSlot, 1), 1, 20);

        public static bool TryUpgradeSkill(string slug, int skillSlot, out string msg)
        {
            EnsureStarterInit();
            int cur = GetSkillLevel(slug, skillSlot);
            if (cur >= 20) { msg = "Kỹ năng đã đạt tối đa Lv.20!"; return false; }
            int cost = 1 + (cur / 4);
            if (SkillBooks < cost)
            {
                msg = $"Thiếu Sách Kỹ Năng! Cần {cost} (có {SkillBooks}).";
                return false;
            }
            SkillBooks -= cost;
            int next = cur + 1;
            PlayerPrefs.SetInt(PFX + "SK_" + slug + "_" + skillSlot, next);
            PlayerPrefs.Save();
            msg = $"Nâng Chiêu {skillSlot + 1} lên Lv.{next} (+{(next - 1) * 8}% sát thương chiêu)!";
            return true;
        }

        // === TAB 4: TRANG BỊ PET (6 HELD GEAR SLOTS LV 0..15) ===
        public static readonly string[] PetGearSlotNames = {
            "Vũ Khí Hệ", "Giáp Long Lân", "Nhẫn Công Kích",
            "Dây Chuyền Thủ", "Đá Tốc Độ", "Ấn Ký Thần"
        };

        public static int GetPetGearLevel(string slug, int gearSlot)
            => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "GR_" + slug + "_" + gearSlot, 0), 0, 15);

        public static bool TryUpgradePetGear(string slug, int gearSlot, out string msg)
        {
            EnsureStarterInit();
            int cur = GetPetGearLevel(slug, gearSlot);
            if (cur >= 15) { msg = $"{PetGearSlotNames[gearSlot]} đã cường hoá tối đa +15!"; return false; }
            int cost = 2 + cur;
            if (GearStones < cost)
            {
                msg = $"Thiếu Đá Cường Hoá! Cần {cost} (có {GearStones}).";
                return false;
            }
            GearStones -= cost;
            int next = cur + 1;
            PlayerPrefs.SetInt(PFX + "GR_" + slug + "_" + gearSlot, next);
            PlayerPrefs.Save();
            string action = cur == 0 ? "Trang bị & kích hoạt" : "Cường hoá";
            msg = $"{action} {PetGearSlotNames[gearSlot]} +{next} (-{cost} Đá Cường Hoá)!";
            return true;
        }

        // === TAB 5: HUẤN LUYỆN (EV 0..100 FOR HP, ATK, DEF, SPD) ===
        public static readonly string[] TrainStatNames = { "Huấn Luyện HP", "Huấn Luyện Công", "Huấn Luyện Thủ", "Huấn Luyện Tốc" };

        public static int GetTrainEv(string slug, int statIdx)
            => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "EV_" + slug + "_" + statIdx, 0), 0, 100);

        public static bool TryTrainStat(string slug, int statIdx, out string msg)
        {
            EnsureStarterInit();
            int cur = GetTrainEv(slug, statIdx);
            if (cur >= 100) { msg = $"{TrainStatNames[statIdx]} đã đạt tối đa 100/100!"; return false; }
            int cost = 2;
            if (TrainPills < cost)
            {
                msg = $"Thiếu Viên Huấn Luyện! Cần {cost} (có {TrainPills}).";
                return false;
            }
            TrainPills -= cost;
            int next = Mathf.Min(100, cur + 10);
            PlayerPrefs.SetInt(PFX + "EV_" + slug + "_" + statIdx, next);
            PlayerPrefs.Save();
            msg = $"{TrainStatNames[statIdx]}: {cur} → {next}/100 (-{cost} Viên HL)!";
            return true;
        }

        // === TAB 6: TIẾN HOÁ (EXACT 300 BÁ CHỦ -> 300 CỘNG HƯỞNG -> 1000 DYNAMAX!) ===
        public static EvoRequirement EvaluateEvolution(string slug, int targetStage)
        {
            EnsureStarterInit();
            int curForm = GetForm(slug);
            targetStage = Mathf.Clamp(targetStage, 1, 3);
            var req = new EvoRequirement { currentForm = curForm, targetForm = targetStage, targetFormName = GetFormLabel(targetStage) };

            if (curForm >= targetStage)
            {
                req.isMaxForm = true;
                req.prevFormSatisfied = true;
                req.canEvolve = false;
                req.summaryRichText = $"<color=#66FF88>✓ Đã mở khoá hình thái {req.targetFormName}!</color>";
                req.failReason = $"Pet đã đạt bậc {req.targetFormName} rồi!";
                return req;
            }

            if (targetStage == 1)
            {
                req.prevFormSatisfied = true;
                req.matName = "Mảnh Bá Chủ";
                req.reqMatCount = ReqBaChuLive;
                req.haveMatCount = ShardsBaChu;
            }
            else if (targetStage == 2)
            {
                req.prevFormSatisfied = (curForm >= 1); // Phải lên Bá Chủ trước!
                req.matName = "Mảnh Cộng Hưởng";
                req.reqMatCount = ReqCongHuongLive;
                req.haveMatCount = ShardsCongHuong;
            }
            else
            {
                req.prevFormSatisfied = (curForm >= 2); // Phải lên Cộng Hưởng trước!
                req.matName = "Mảnh Dynamax";
                req.reqMatCount = ReqDynamaxLive;
                req.haveMatCount = ShardsDynamax;
            }

            bool okMat = req.haveMatCount >= req.reqMatCount;
            req.canEvolve = req.prevFormSatisfied && okMat;

            string prevLine = targetStage == 1
                ? "<color=#66FF88>✓ Bậc hiện tại: Thường</color>"
                : (targetStage == 2
                    ? (req.prevFormSatisfied ? "<color=#66FF88>✓ Đã tiến hoá BÁ CHỦ</color>" : "<color=#FF6666>✗ Bắt buộc lên BÁ CHỦ trước!</color>")
                    : (req.prevFormSatisfied ? "<color=#66FF88>✓ Đã tiến hoá CỘNG HƯỞNG</color>" : "<color=#FF6666>✗ Bắt buộc lên CỘNG HƯỞNG trước!</color>"));

            string matLine = okMat
                ? $"<color=#66FF88>✓ {req.matName}: {req.haveMatCount}/{req.reqMatCount}</color>"
                : $"<color=#FF6666>✗ {req.matName}: {req.haveMatCount}/{req.reqMatCount}</color>";

            req.summaryRichText = $"{prevLine}\n{matLine}";

            if (!req.prevFormSatisfied)
                req.failReason = targetStage == 2
                    ? "Phải tiến hoá lên BÁ CHỦ trước mới được tiến hoá CỘNG HƯỞNG!"
                    : "Phải tiến hoá lên CỘNG HƯỞNG trước mới được tiến hoá CỰC ĐẠI (Dynamax)!";
            else if (!okMat)
                req.failReason = $"Chưa đủ {req.matName}! Cần {req.reqMatCount} (hiện có {req.haveMatCount}). Kiếm thêm ở Ấp Trứng / Sự Kiện / Đấu 3v3!";

            return req;
        }

        public static bool TryEvolveToStage(string slug, int targetStage, out string msg)
        {
            var req = EvaluateEvolution(slug, targetStage);
            if (!req.canEvolve) { msg = req.failReason; return false; }

            if (targetStage == 1) ShardsBaChu -= ReqBaChuLive;
            else if (targetStage == 2) ShardsCongHuong -= ReqCongHuongLive;
            else if (targetStage == 3) ShardsDynamax -= ReqDynamaxLive;

            PlayerPrefs.SetInt(PFX + "FM_" + slug, targetStage);
            PlayerPrefs.Save();
            msg = $"TIẾN HOÁ THÀNH CÔNG lên {req.targetFormName} (-{req.reqMatCount} {req.matName})!";
            return true;
        }

        // === TAB 7: GEN (4 GENE CORES: 0=B, 1=A, 2=S, 3=SS, 4=SSS) ===
        public static readonly string[] GeneNames = { "Gen Sinh Mệnh (HP)", "Gen Bạo Lực (ATK)", "Gen Kim Cang (DEF)", "Gen Thần Tốc (SPD)" };
        public static readonly string[] GeneGrades = { "B", "A", "S", "SS", "SSS" };

        public static int GetGeneRank(string slug, int geneIdx)
            => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "GN_" + slug + "_" + geneIdx, 0), 0, 4);

        public static bool TryAwakenGene(string slug, int geneIdx, out string msg)
        {
            EnsureStarterInit();
            int cur = GetGeneRank(slug, geneIdx);
            if (cur >= 4) { msg = $"{GeneNames[geneIdx]} đã đạt cấp tối thượng SSS!"; return false; }
            int cost = 3 + cur * 3;
            if (GeneDna < cost)
            {
                msg = $"Thiếu Tinh Chất Gen DNA! Cần {cost} (có {GeneDna}).";
                return false;
            }
            GeneDna -= cost;
            int next = cur + 1;
            PlayerPrefs.SetInt(PFX + "GN_" + slug + "_" + geneIdx, next);
            PlayerPrefs.Save();
            msg = $"Thức tỉnh {GeneNames[geneIdx]}: {GeneGrades[cur]} → {GeneGrades[next]} (+{next * 10}% chỉ số)!";
            return true;
        }

        // === 3-SLOT ACTIVE ARENA SQUAD (OWNED ONLY) ===
        public static int GetTeamSlotRosterIndex(int slot, int maxRoster = 106)
        {
            EnsureStarterInit();
            slot = Mathf.Clamp(slot, 0, 2);
            int starter = GetStarterRosterIndex();
            int v = Mathf.Clamp(PlayerPrefs.GetInt(PFX + "TEAM_" + slot, starter), 0, Mathf.Max(0, maxRoster - 1));
            var r = DragonHeraPetUI.Roster;
            if (v >= 0 && v < r.Length && IsOwned(r[v].slug)) return v;
            return starter;
        }

        public static void SetTeamSlotRosterIndex(int slot, int rosterIdx)
        {
            EnsureStarterInit();
            var r = DragonHeraPetUI.Roster;
            if (rosterIdx < 0 || rosterIdx >= r.Length || !IsOwned(r[rosterIdx].slug)) return;
            slot = Mathf.Clamp(slot, 0, 2);
            PlayerPrefs.SetInt(PFX + "TEAM_" + slot, rosterIdx);
            PlayerPrefs.Save();
        }

        public static int FindTeamSlotOfRosterIndex(int rosterIdx, int maxRoster = 106)
        {
            for (int i = 0; i < 3; i++)
                if (GetTeamSlotRosterIndex(i, maxRoster) == rosterIdx) return i;
            return -1;
        }

        // === MAP COMPANION FOLLOWER ("Dắt pet đi theo phụ" — OWNED ONLY) ===
        public static int ActiveCompanionRosterIndex
        {
            get
            {
                EnsureStarterInit();
                int starter = GetStarterRosterIndex();
                int v = PlayerPrefs.GetInt(PFX + "COMP_IDX", starter);
                var r = DragonHeraPetUI.Roster;
                if (v >= 0 && v < r.Length && IsOwned(r[v].slug)) return v;
                return starter;
            }
            set
            {
                EnsureStarterInit();
                var r = DragonHeraPetUI.Roster;
                if (value < 0 || value >= r.Length || !IsOwned(r[value].slug)) return;
                PlayerPrefs.SetInt(PFX + "COMP_IDX", value);
                PlayerPrefs.Save();
            }
        }

        public static bool IsCompanionFollowing
        {
            get { EnsureStarterInit(); return PlayerPrefs.GetInt(PFX + "COMP_FOLLOW", 1) == 1; }
            set { EnsureStarterInit(); PlayerPrefs.SetInt(PFX + "COMP_FOLLOW", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        // === EVENT REWARDS PERSISTENCE ===
        public static int CheckinDaysClaimed
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(PFX + "EVT_CHECKIN_DAYS", 0), 0, 7);
            set { PlayerPrefs.SetInt(PFX + "EVT_CHECKIN_DAYS", Mathf.Clamp(value, 0, 7)); PlayerPrefs.Save(); }
        }

        public static string LastCheckinDate
        {
            get => PlayerPrefs.GetString(PFX + "EVT_CHECKIN_DATE", "");
            set { PlayerPrefs.SetString(PFX + "EVT_CHECKIN_DATE", value ?? ""); PlayerPrefs.Save(); }
        }

        public static bool IsOnlineMilestoneClaimed(int idx)
            => PlayerPrefs.GetInt(PFX + "EVT_ONLINE_" + idx, 0) == 1;

        public static void MarkOnlineMilestoneClaimed(int idx)
        {
            PlayerPrefs.SetInt(PFX + "EVT_ONLINE_" + idx, 1);
            PlayerPrefs.Save();
        }

        public static bool IsDailyQuestClaimed(int idx)
            => PlayerPrefs.GetString(PFX + "EVT_QUEST_" + idx, "") == DateTime.Now.ToString("yyyyMMdd");

        public static void MarkDailyQuestClaimed(int idx)
        {
            PlayerPrefs.SetString(PFX + "EVT_QUEST_" + idx, DateTime.Now.ToString("yyyyMMdd"));
            PlayerPrefs.Save();
        }

        // === COMBINED 7-TAB STAT FORMULA ===
        public static void GetScaledStats(string slug, int baseHp, int baseAtk, int baseDef, int baseSpd,
            out int hp, out int atk, out int def, out int spd, out int power)
        {
            int lv = GetLevel(slug);
            int st = GetStars(slug);
            int fm = GetForm(slug);
            int fr = GetFriendship(slug);
            int gearSum = 0;
            for (int g = 0; g < 6; g++) gearSum += GetPetGearLevel(slug, g);

            float lvMul = 1f + (lv - 1) * 0.045f;
            float stMul = 1f + st * 0.14f;
            float fmMul = fm == 0 ? 1f : (fm == 1 ? 1.45f : (fm == 2 ? 2.00f : 2.80f));
            float baseMul = lvMul * stMul * fmMul;

            float hpGene = 1f + GetGeneRank(slug, 0) * 0.10f + fr * 0.02f;
            float atkGene = 1f + GetGeneRank(slug, 1) * 0.10f + fr * 0.01f;
            float defGene = 1f + GetGeneRank(slug, 2) * 0.10f;
            float spdGene = 1f + GetGeneRank(slug, 3) * 0.08f;

            hp = Mathf.RoundToInt(baseHp * baseMul * hpGene) + GetTrainEv(slug, 0) * 18 + gearSum * 35;
            atk = Mathf.RoundToInt(baseAtk * baseMul * atkGene) + GetTrainEv(slug, 1) * 12 + gearSum * 24;
            def = Mathf.RoundToInt(baseDef * baseMul * defGene) + GetTrainEv(slug, 2) * 10 + gearSum * 20;
            spd = Mathf.RoundToInt(baseSpd * (1f + (lv - 1) * 0.01f + st * 0.04f + fm * 0.14f) * spdGene) + GetTrainEv(slug, 3) * 4 + gearSum * 5;
            power = hp / 2 + atk * 4 + def * 3 + spd * 5;
        }

        public static string GetFormLabel(int form)
        {
            switch (form)
            {
                case 1: return "BÁ CHỦ";
                case 2: return "CỘNG HƯỞNG";
                case 3: return "CỰC ĐẠI DYNAMAX";
                default: return "THƯỜNG";
            }
        }

        public static string GetFormRarityTag(int form)
        {
            switch (form)
            {
                case 1: return "OverLoad";
                case 2: return "Synergy";
                case 3: return "Dynamax";
                default: return "Normal";
            }
        }

        public static string ResolveSkillKey(string slug)
        {
            switch (slug)
            {
                case "arceus_st": return "arceus_sang_the";
                case "sword_king": return "zacian";
                case "shield_king": return "zamazenta";
                case "dusk_necrozma": return "ultra_sun_necro";
                case "dawn_necrozma": return "ultra_moon_necro";
                default: return slug;
            }
        }
    }
}
