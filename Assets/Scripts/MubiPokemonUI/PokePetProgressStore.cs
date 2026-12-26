using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// Persistent Pet progression & 3-Slot Active Squad store (saved via PlayerPrefs).
    /// Powers real interactive Pet Upgrading (Level, Stars, Evolution Form) in DragonHeraPetUI
    /// and feeds the player's actual 3 slotted upgraded 3D Pokémon into PokeArena25DController.
    /// </summary>
    public static class PokePetProgressStore
    {
        private const string PrefPrefix = "MUBI_PET_V2_";

        public static int GetLevel(string slug) => Mathf.Clamp(PlayerPrefs.GetInt(PrefPrefix + "LV_" + slug, 10), 1, 100);
        public static int GetStars(string slug) => Mathf.Clamp(PlayerPrefs.GetInt(PrefPrefix + "ST_" + slug, 0), 0, 10);
        public static int GetFormTier(string slug) => Mathf.Clamp(PlayerPrefs.GetInt(PrefPrefix + "FM_" + slug, 0), 0, 2);

        public static int GetTeamSlotRosterIndex(int slotIndex)
        {
            slotIndex = Mathf.Clamp(slotIndex, 0, 2);
            int def = slotIndex; // 0: Arceus, 1: Vua Kiếm, 2: Vua Khiên
            return Mathf.Clamp(PlayerPrefs.GetInt(PrefPrefix + "TEAM_" + slotIndex, def), 0, DragonHeraPetUI.Roster.Length - 1);
        }

        public static void SetTeamSlot(int slotIndex, int rosterIndex)
        {
            slotIndex = Mathf.Clamp(slotIndex, 0, 2);
            rosterIndex = Mathf.Clamp(rosterIndex, 0, DragonHeraPetUI.Roster.Length - 1);

            // If this pet is already in another slot, swap cleanly so 3 slots are always distinct
            int prevInTarget = GetTeamSlotRosterIndex(slotIndex);
            for (int s = 0; s < 3; s++)
            {
                if (s != slotIndex && GetTeamSlotRosterIndex(s) == rosterIndex)
                {
                    PlayerPrefs.SetInt(PrefPrefix + "TEAM_" + s, prevInTarget);
                }
            }
            PlayerPrefs.SetInt(PrefPrefix + "TEAM_" + slotIndex, rosterIndex);
            PlayerPrefs.Save();
        }

        public static int FindSlotOfPet(int rosterIndex)
        {
            for (int s = 0; s < 3; s++)
            {
                if (GetTeamSlotRosterIndex(s) == rosterIndex) return s;
            }
            return -1;
        }

        public static int LevelUp(string slug, int delta = 5)
        {
            int lv = Mathf.Clamp(GetLevel(slug) + delta, 1, 100);
            PlayerPrefs.SetInt(PrefPrefix + "LV_" + slug, lv);
            PlayerPrefs.Save();
            return lv;
        }

        public static int BreakthroughStar(string slug)
        {
            int st = Mathf.Clamp(GetStars(slug) + 1, 0, 10);
            PlayerPrefs.SetInt(PrefPrefix + "ST_" + slug, st);
            PlayerPrefs.Save();
            return st;
        }

        public static int EvolveNextForm(string slug)
        {
            int fm = Mathf.Clamp(GetFormTier(slug) + 1, 0, 2);
            PlayerPrefs.SetInt(PrefPrefix + "FM_" + slug, fm);
            PlayerPrefs.Save();
            return fm;
        }

        public static string GetFormLabel(int formTier)
        {
            if (formTier == 1) return "BÁ CHỦ";
            if (formTier >= 2) return "CỘNG HƯỞNG";
            return "DẠNG THƯỜNG";
        }

        public static void ComputeScaledStats(DragonHeraPetUI.PetEntry p, int formTierOverride, out int hp, out int atk, out int def, out int spd)
        {
            int lv = GetLevel(p.slug);
            int st = GetStars(p.slug);
            int fm = formTierOverride >= 0 ? formTierOverride : GetFormTier(p.slug);

            float lvMul = 1f + (lv - 1) * 0.035f;
            float starMul = 1f + st * 0.20f;
            float formMul = fm == 0 ? 1.00f : (fm == 1 ? 1.40f : 1.85f);
            float totalMul = lvMul * starMul * formMul;

            hp  = Mathf.RoundToInt(p.baseHp * totalMul);
            atk = Mathf.RoundToInt(p.baseAtk * totalMul);
            def = Mathf.RoundToInt(p.baseDef * totalMul);
            spd = Mathf.RoundToInt(p.baseSpd * (1f + st * 0.05f + fm * 0.12f));
        }

        public static PetSkillKit GetSkillKitForSlug(string slug)
        {
            switch (slug)
            {
                case "arceus_st":      return PokeMonPetSkillsDB.Get("arceus_sang_the");
                case "sword_king":     return PokeMonPetSkillsDB.Get("zacian");
                case "shield_king":    return PokeMonPetSkillsDB.Get("zamazenta");
                case "dusk_necrozma":  return PokeMonPetSkillsDB.Get("ultra_sun_necro");
                case "dawn_necrozma":  return PokeMonPetSkillsDB.Get("ultra_moon_necro");
                default:               return PokeMonPetSkillsDB.Get(slug);
            }
        }
    }
}
