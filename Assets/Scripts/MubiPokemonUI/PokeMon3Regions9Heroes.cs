using System;
using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// 3 Pokémon Regions x 3 REAL HUMAN TRAINERS = 9 Playable Main Characters!
    /// Strictly separated from Đệ Tử (3 Starters + Zygarde) and Pet (16 Legendary Pokémon).
    /// </summary>
    public static class PokeMon3Regions9Heroes
    {
        [Serializable]
        public class HeroDef
        {
            public int regionIndex;
            public string regionName;
            public string heroKey;
            public string displayName;
            public string roleTag;
            public string portraitResource;
            public Color themeColor;
        }

        public static readonly string[] RegionNames = {
            "Vùng Thủy Giới",
            "Vùng Thảo Giới",
            "Vùng Hỏa Giới"
        };

        public static readonly HeroDef[] All9Heroes = {
            // VÙNG 1: VÙNG THỦY GIỚI (3 Huấn Luyện Viên)
            new HeroDef { regionIndex = 0, regionName = "Vùng Thủy Giới", heroKey = "trainer_red",     displayName = "Red (Huyền Thoại)",   roleTag = "HLV Kanto • Công Toàn Diện",  portraitResource = "Pokedex/Trainers/trainer_red",     themeColor = new Color(0.18f, 0.68f, 1.00f) },
            new HeroDef { regionIndex = 0, regionName = "Vùng Thủy Giới", heroKey = "trainer_serena",  displayName = "Serena (Noel)",       roleTag = "HLV Kalos • Buff Thủy / Tiên",portraitResource = "Pokedex/Trainers/trainer_serena",  themeColor = new Color(1.00f, 0.36f, 0.44f) },
            new HeroDef { regionIndex = 0, regionName = "Vùng Thủy Giới", heroKey = "trainer_lana",    displayName = "Lana (Alola)",        roleTag = "HLV Alola • Hỗ Trợ Hệ Thủy",  portraitResource = "Pokedex/Trainers/trainer_lana",    themeColor = new Color(0.28f, 0.88f, 0.96f) },

            // VÙNG 2: VÙNG THẢO GIỚI (3 Huấn Luyện Viên)
            new HeroDef { regionIndex = 1, regionName = "Vùng Thảo Giới", heroKey = "trainer_cynthia", displayName = "Cynthia (Quán Quân)", roleTag = "HLV Sinnoh • Cân Bằng",       portraitResource = "Pokedex/Trainers/trainer_cynthia", themeColor = new Color(1.00f, 0.84f, 0.28f) },
            new HeroDef { regionIndex = 1, regionName = "Vùng Thảo Giới", heroKey = "trainer_lillie",  displayName = "Lillie (Alola)",      roleTag = "HLV Alola • Hồi Phục / Khiên",portraitResource = "Pokedex/Trainers/trainer_lillie",  themeColor = new Color(0.46f, 0.92f, 0.62f) },
            new HeroDef { regionIndex = 1, regionName = "Vùng Thảo Giới", heroKey = "trainer_may",     displayName = "May (Hoenn)",         roleTag = "HLV Hoenn • Tốc Độ Hệ Thảo",  portraitResource = "Pokedex/Trainers/trainer_may",     themeColor = new Color(0.26f, 0.84f, 0.48f) },

            // VÙNG 3: VÙNG HỎA GIỚI (3 Huấn Luyện Viên)
            new HeroDef { regionIndex = 2, regionName = "Vùng Hỏa Giới",  heroKey = "trainer_lance",   displayName = "Lance (Bậc Thầy Rồng)", roleTag = "HLV Johto • Bộc Phá Hỏa/Rồng",portraitResource = "Pokedex/Trainers/trainer_lance",   themeColor = new Color(1.00f, 0.34f, 0.22f) },
            new HeroDef { regionIndex = 2, regionName = "Vùng Hỏa Giới",  heroKey = "trainer_brendan", displayName = "Brendan (Hoenn)",       roleTag = "HLV Hoenn • Sát Thương Đột Phá",portraitResource = "Pokedex/Trainers/trainer_brendan", themeColor = new Color(1.00f, 0.56f, 0.14f) },
            new HeroDef { regionIndex = 2, regionName = "Vùng Hỏa Giới",  heroKey = "trainer_steven",  displayName = "Giovanni (Thủ Lĩnh)",   roleTag = "HLV Team • Áp Chế / Khống Chế",portraitResource = "Pokedex/Trainers/trainer_steven",  themeColor = new Color(0.66f, 0.34f, 0.92f) },
        };
    }
}
