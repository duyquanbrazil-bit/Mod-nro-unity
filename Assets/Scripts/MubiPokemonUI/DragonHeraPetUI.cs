using System;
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
    /// Unified PokéDex 3D & Pet 7-Tab Upgrade Hub (48 playable 3D Pokémon: Repo + Google Drive).
    /// All upgrades live inside the 7-Tab panel:
    ///   0: Thuộc Tính  (Level, Stars, 4 Scaled Stat Bars, Power)
    ///   1: Thân Mật    (Friendship Lv.0..50 with Berries)
    ///   2: Kỹ Năng     (4 Signature Skills Lv.1..20 + Live 3D Skill VFX Preview!)
    ///   3: Trang Bị    (6 Pet Held-Gear slots +0..+15)
    ///   4: Huấn Luyện  (EV Training HP/ATK/DEF/SPD 0..100)
    ///   5: Tiến Hoá    (Strict rules: 300 Mảnh Bá Chủ -> 300 Mảnh Cộng Hưởng -> 1000 Mảnh Dynamax)
    ///   6: Gen         (4 Gene Cores B -> A -> S -> SS -> SSS)
    /// Also includes 3-Slot 3v3 Squad selector & "Dắt Theo Phụ" Map Companion toggle.
    /// </summary>
    public class DragonHeraPetUI : MonoBehaviour
    {
        public static DragonHeraPetUI Instance { get; private set; }

        public struct PetDef
        {
            public string slug;
            public string name;
            public string tierLabel;
            public string elem1;
            public string elem2;
            public Color tierColor;
            public string modelNormal;
            public string modelBaChu;
            public string modelCongHuong;
            public string modelDynamax;
            public int hp, atk, def, spd;
        }

        private static PetDef P(string slug, string name, string tier, string e1, string e2, Color col,
            string m0, string m1, string m2, string m3, int hp, int atk, int def, int spd)
            => new PetDef {
                slug = slug, name = name, tierLabel = tier, elem1 = e1, elem2 = e2, tierColor = col,
                modelNormal = m0, modelBaChu = m1, modelCongHuong = m2, modelDynamax = m3,
                hp = hp, atk = atk, def = def, spd = spd
            };

        public static readonly PetDef[] Roster =
        {
            // === 16 HUYỀN THOẠI CHỦ LỰC (100% ĐÚNG TÊN & ĐÚNG MODEL 3D) ===
            P("arceus_st",      "Arceus Sáng Thế",      "THẦN THOẠI", "Light",    "Dragon",   new Color(1.00f,0.86f,0.22f), "0019_HT_M_AErZhouSi_WuShuXing",   "0182_HT_M_GMAErZhouSi_WuShuXing", "0182_HT_M_GMAErZhouSi_WuShuXing", "0272_HT_M_JDGMAErZhouSi_WuShuXing", 2400,2200,2100,1950),
            P("sword_king",     "Vua Kiếm Zacian",      "CỰC ĐẠI",    "Fairy",    "Steel",    new Color(0.24f,0.85f,1.00f), "0133_HT_M_CangXiang",             "0300_HT_M_JianZhiWang",           "0257_HT_M_JDBZJianZhiWang",       "0257_HT_M_JDBZJianZhiWang",         2150,2350,1850,2200),
            P("shield_king",    "Vua Khiên Zamazenta",  "CỰC ĐẠI",    "Fighting", "Steel",    new Color(1.00f,0.34f,0.44f), "0496_HT_M_ZangMaRanTe",           "0176_HT_M_DunZhiWang",            "0253_HT_M_JDBZDunZhiWang",        "0253_HT_M_JDBZDunZhiWang",          2500,1900,2450,1800),
            P("hoopa",          "Hoopa Giải Phóng",     "CỘNG HƯỞNG", "Psychic",  "Dark",     new Color(0.84f,0.36f,1.00f), "0236_HT_M_HuPa",                  "0075_HT_M_BZHuPaJieFang",         "0075_HT_M_BZHuPaJieFang",         "0075_HT_M_BZHuPaJieFang",           2100,2280,1750,2050),
            P("dialga",         "Dialga Thời Gian",     "CỘNG HƯỞNG", "Steel",    "Dragon",   new Color(0.32f,0.68f,1.00f), "0167_HT_M_DiYaLuKa",              "0190_HT_M_GMDiYaLuKa",            "0190_HT_M_GMDiYaLuKa",            "0190_HT_M_GMDiYaLuKa",              2300,2100,2250,1750),
            P("palkia",         "Palkia Không Gian",    "CỘNG HƯỞNG", "Water",    "Dragon",   new Color(0.95f,0.44f,0.86f), "0399_HT_M_PaLuQiYa",              "0203_HT_M_GMPaLuQiYa",            "0203_HT_M_GMPaLuQiYa",            "0203_HT_M_GMPaLuQiYa",              2180,2260,1920,1980),
            P("giratina",       "Giratina Phản Thế",    "CỘNG HƯỞNG", "Ghost",    "Dragon",   new Color(0.66f,0.38f,0.92f), "0404_HT_M_QiLaDiNa",              "0204_HT_M_GMQiYuanQiLaDiNa",      "0204_HT_M_GMQiYuanQiLaDiNa",      "0204_HT_M_GMQiYuanQiLaDiNa",        2450,2150,2100,1820),
            P("lugia",          "Lugia Hải Thần",       "CỘNG HƯỞNG", "Psychic",  "Water",    new Color(0.42f,0.86f,1.00f), "0346_HT_M_LuoQiYa",               "0199_HT_M_GMLuoQiYa",             "0199_HT_M_GMLuoQiYa",             "0199_HT_M_GMLuoQiYa",               2380,1880,2350,2020),
            P("raikou",         "Raikou Lôi Thú",       "CỘNG HƯỞNG", "Electric", "",         new Color(1.00f,0.84f,0.18f), "upk_2537986833_HT_M_LeiGong",     "0198_HT_M_GMLeiGong",             "0198_HT_M_GMLeiGong",             "0198_HT_M_GMLeiGong",               1950,2120,1760,2320),
            P("zeraora",        "Zeraora Điện Quang",   "CỘNG HƯỞNG", "Electric", "",         new Color(1.00f,0.92f,0.24f), "0304_HT_M_JieLaAoLa",             "0195_HT_M_GMJieLaAoLa",           "0195_HT_M_GMJieLaAoLa",           "0195_HT_M_GMJieLaAoLa",             1920,2280,1720,2480),
            P("tapu_koko",      "Tapu Koko Hộ Thần",    "CỘNG HƯỞNG", "Electric", "Fairy",    new Color(1.00f,0.72f,0.20f), "upk_834859284_HT_M_KaPuMingMing", "0196_HT_M_GMKaPuMingMing",        "0196_HT_M_GMKaPuMingMing",        "0196_HT_M_GMKaPuMingMing",          1900,2060,1800,2380),
            P("dusk_necrozma",  "Dusk Mane Necrozma",   "BÁ CHỦ",     "Psychic",  "Steel",    new Color(1.00f,0.60f,0.18f), "0395_HT_M_NaiKeLuoZiMa",          "0411_HT_M_RiShiNaiKeLuoZiMa",     "0411_HT_M_RiShiNaiKeLuoZiMa",     "0307_HT_M_JiuJiNaiKeLuoZiMa",       2220,2300,2050,1840),
            P("dawn_necrozma",  "Dawn Wings Necrozma",  "BÁ CHỦ",     "Psychic",  "Ghost",    new Color(0.42f,0.58f,1.00f), "0395_HT_M_NaiKeLuoZiMa",          "0495_HT_M_YueShiNaiKeLuoZiMa",    "0495_HT_M_YueShiNaiKeLuoZiMa",    "0307_HT_M_JiuJiNaiKeLuoZiMa",       2180,2320,1920,1880),
            P("ultra_necrozma", "Ultra Necrozma",       "THẦN THOẠI", "Psychic",  "Dragon",   new Color(1.00f,0.94f,0.40f), "0395_HT_M_NaiKeLuoZiMa",          "0411_HT_M_RiShiNaiKeLuoZiMa",     "0495_HT_M_YueShiNaiKeLuoZiMa",    "0307_HT_M_JiuJiNaiKeLuoZiMa",       2320,2480,1960,2360),
            P("black_kyurem",   "Black Kyurem",         "CỰC ĐẠI",    "Dragon",   "Ice",      new Color(0.30f,0.74f,1.00f), "0036_HT_M_AnHeiQiuLeiMu",         "0185_HT_M_GMAnHeiQiuLeiMu",       "0185_HT_M_GMAnHeiQiuLeiMu",       "0274_HT_M_JDGMAnHeiQiuLeiMu",       2360,2420,2020,1920),
            P("unova_kyurem",   "Unova Kyurem",         "BÁ CHỦ",     "Dragon",   "Ice",      new Color(0.44f,0.92f,1.00f), "0227_HT_M_HeZhongQiuLeiMu",       "0070_HT_M_BZHeZhongQiuLeiMu",     "0070_HT_M_BZHeZhongQiuLeiMu",     "0284_HT_M_JDGMYanBaiQiuLeiMu",      2340,2240,2040,1880),

            // === 16 SIÊU CẤP REPO (ĐÃ BỔ SUNG ĐỦ 100% PORTRAIT THẬT + ĐÚNG MODEL) ===
            P("white_kyurem",   "White Kyurem",         "CỰC ĐẠI",    "Dragon",   "Fire",     new Color(1.00f,0.56f,0.22f), "0227_HT_M_HeZhongQiuLeiMu",       "0284_HT_M_JDGMYanBaiQiuLeiMu",    "0284_HT_M_JDGMYanBaiQiuLeiMu",    "0284_HT_M_JDGMYanBaiQiuLeiMu",      2340,2440,1980,1940),
            P("ho_oh",          "Ho-Oh Phượng Vương",   "CỰC ĐẠI",    "Fire",     "Flying",   new Color(1.00f,0.48f,0.16f), "0276_HT_M_JDGMFengWang",          "0276_HT_M_JDGMFengWang",          "0276_HT_M_JDGMFengWang",          "0276_HT_M_JDGMFengWang",            2360,2260,2180,1960),
            P("koraidon",       "Koraidon Cổ Long",     "CỰC ĐẠI",    "Fighting", "Dragon",   new Color(0.98f,0.28f,0.22f), "0277_HT_M_JDGMGuLeDun",           "0277_HT_M_JDGMGuLeDun",           "0277_HT_M_JDGMGuLeDun",           "0277_HT_M_JDGMGuLeDun",             2260,2420,2080,2260),
            P("miraidon",       "Miraidon Tương Lai",   "CỰC ĐẠI",    "Electric", "Dragon",   new Color(0.45f,0.52f,1.00f), "0280_HT_M_JDGMMiLeDun",           "0280_HT_M_JDGMMiLeDun",           "0280_HT_M_JDGMMiLeDun",           "0280_HT_M_JDGMMiLeDun",             2240,2440,2020,2320),
            P("suicune",        "Suicune Thủy Quân",    "CỰC ĐẠI",    "Water",    "Ice",      new Color(0.24f,0.78f,1.00f), "0281_HT_M_JDGMShuiJun",           "0281_HT_M_JDGMShuiJun",           "0281_HT_M_JDGMShuiJun",           "0281_HT_M_JDGMShuiJun",             2320,1980,2340,1940),
            P("entei",          "Entei Viêm Đế",        "CỰC ĐẠI",    "Fire",     "",         new Color(1.00f,0.36f,0.14f), "0285_HT_M_JDGMYanDi",             "0285_HT_M_JDGMYanDi",             "0285_HT_M_JDGMYanDi",             "0285_HT_M_JDGMYanDi",               2280,2280,1980,2040),
            P("ceruledge",      "Ceruledge Nhẫn Quỷ",   "CỰC ĐẠI",    "Fire",     "Ghost",    new Color(0.58f,0.32f,1.00f), "0275_HT_M_JDGMCangYanRenGui",     "0275_HT_M_JDGMCangYanRenGui",     "0275_HT_M_JDGMCangYanRenGui",     "0275_HT_M_JDGMCangYanRenGui",       2020,2360,1860,2140),
            P("zygarde",        "Zygarde 100% Trật Tự", "CỰC ĐẠI",    "Dragon",   "Grass",    new Color(0.24f,0.92f,0.45f), "0491_HT_M_YuanChuangJiGeErDe50",  "0297_HT_M_JiGeErDeWanQuanTi",     "0283_HT_M_JDGMYCJiGeErDeWanQuanTi","0283_HT_M_JDGMYCJiGeErDeWanQuanTi",2520,2240,2280,1980),
            P("greninja",       "Ash-Greninja",         "CỘNG HƯỞNG", "Water",    "Dark",     new Color(0.18f,0.62f,1.00f), "0468_HT_M_XiaoZhiJiaHeRengWa",    "0468_HT_M_XiaoZhiJiaHeRengWa",    "0468_HT_M_XiaoZhiJiaHeRengWa",    "0468_HT_M_XiaoZhiJiaHeRengWa",      1960,2320,1740,2420),
            P("blaziken",       "Mega Blaziken",        "CỘNG HƯỞNG", "Fire",     "Fighting", new Color(1.00f,0.38f,0.14f), "0365_HT_M_MeGaHuoYanJi",          "0365_HT_M_MeGaHuoYanJi",          "0365_HT_M_MeGaHuoYanJi",          "0365_HT_M_MeGaHuoYanJi",            1980,2340,1760,2220),
            P("sceptile",       "Mega Sceptile",        "CỘNG HƯỞNG", "Grass",    "Dragon",   new Color(0.22f,0.88f,0.38f), "upk_3281383063_HT_M_MeGaXiYiWang","upk_3281383063_HT_M_MeGaXiYiWang","upk_3281383063_HT_M_MeGaXiYiWang","upk_3281383063_HT_M_MeGaXiYiWang",  1940,2240,1760,2360),
            P("necrozma_base",  "Necrozma Hắc Quang",   "SSR",        "Psychic",  "",         new Color(0.45f,0.52f,0.75f), "0395_HT_M_NaiKeLuoZiMa",          "0411_HT_M_RiShiNaiKeLuoZiMa",     "0495_HT_M_YueShiNaiKeLuoZiMa",    "0307_HT_M_JiuJiNaiKeLuoZiMa",       1950,2100,1860,1780),
            P("zacian_base",    "Zacian Cổ Điển",       "SSR",        "Fairy",    "",         new Color(0.32f,0.78f,0.98f), "0133_HT_M_CangXiang",             "0300_HT_M_JianZhiWang",           "0257_HT_M_JDBZJianZhiWang",       "0257_HT_M_JDBZJianZhiWang",         1920,2140,1750,2080),
            P("zamazenta_base", "Zamazenta Cổ Điển",    "SSR",        "Fighting", "",         new Color(0.95f,0.40f,0.48f), "0496_HT_M_ZangMaRanTe",           "0176_HT_M_DunZhiWang",            "0253_HT_M_JDBZDunZhiWang",        "0253_HT_M_JDBZDunZhiWang",          2250,1780,2220,1700),
            P("hoopa_confined", "Hoopa Ma Nhẫn",        "HIẾM",       "Psychic",  "Ghost",    new Color(0.82f,0.46f,0.96f), "0236_HT_M_HuPa",                  "0075_HT_M_BZHuPaJieFang",         "0075_HT_M_BZHuPaJieFang",         "0075_HT_M_BZHuPaJieFang",           1760,1920,1580,1840),
            P("zygarde_50",     "Zygarde 50% Rắn Thần", "BÁ CHỦ",     "Dragon",   "Ground",   new Color(0.28f,0.88f,0.52f), "0491_HT_M_YuanChuangJiGeErDe50",  "0297_HT_M_JiGeErDeWanQuanTi",     "0283_HT_M_JDGMYCJiGeErDeWanQuanTi","0283_HT_M_JDGMYCJiGeErDeWanQuanTi",2220,2020,2080,1850),

            // === 27 HUYỀN THOẠI DRIVE ĐỢT 1 (100% ĐÚNG MODEL & PORTRAIT) ===
            P("pikachu",        "Pikachu Ash",          "CỰC ĐẠI",    "Electric", "",         new Color(1.00f,0.88f,0.14f), "pikachu",       "pikachu",       "pikachu_jd",    "pikachu_jd",     1920,2180,1720,2380),
            P("charizard_x",    "Mega Charizard X",     "CỘNG HƯỞNG", "Fire",     "Dragon",   new Color(0.22f,0.68f,1.00f), "charizard",     "charizard_x",   "charizard_x",   "charizard_x",    2120,2380,1920,2140),
            P("charizard",      "Charizard Hỏa Long",   "SSR",        "Fire",     "Flying",   new Color(1.00f,0.46f,0.14f), "charizard",     "charizard_x",   "charizard_x",   "charizard_x",    1920,2120,1740,2020),
            P("mewtwo_mega",    "Mega Mewtwo X",        "THẦN THOẠI", "Psychic",  "Fighting", new Color(0.76f,0.42f,1.00f), "mewtwo_mega",   "mewtwo_mega",   "mewtwo_armor",  "mewtwo_armor",   2320,2520,2040,2340),
            P("mewtwo_dark",    "Shadow Mewtwo X",      "CỰC ĐẠI",    "Psychic",  "Dark",     new Color(0.62f,0.22f,0.96f), "mewtwo_dark",   "mewtwo_dark",   "mewtwo_dark",   "mewtwo_dark",    2260,2560,1940,2380),
            P("mewtwo_armor",   "Armored Mewtwo",       "BÁ CHỦ",     "Psychic",  "Steel",    new Color(0.55f,0.68f,0.92f), "mewtwo_armor",  "mewtwo_armor",  "mewtwo_armor",  "mewtwo_armor",   2420,2320,2360,2040),
            P("rayquaza_mega",  "Mega Rayquaza",        "THẦN THOẠI", "Dragon",   "Flying",   new Color(0.18f,0.92f,0.56f), "rayquaza",      "rayquaza_mega", "rayquaza_mega", "rayquaza_mega",  2360,2560,2040,2320),
            P("rayquaza",       "Rayquaza Liệt Không",  "CỘNG HƯỞNG", "Dragon",   "Flying",   new Color(0.24f,0.84f,0.48f), "rayquaza",      "rayquaza_mega", "rayquaza_mega", "rayquaza_mega",  2180,2360,1880,2120),
            P("groudon_bz",     "Primal Groudon",       "THẦN THOẠI", "Fire",     "Ground",   new Color(1.00f,0.30f,0.14f), "groudon",       "groudon_bz",    "groudon_bz",    "groudon_bz",     2460,2480,2380,1860),
            P("groudon",        "Groudon Đại Địa",      "BÁ CHỦ",     "Ground",   "",         new Color(0.92f,0.36f,0.20f), "groudon",       "groudon_bz",    "groudon_bz",    "groudon_bz",     2280,2280,2180,1740),
            P("kyogre",         "Primal Kyogre",        "THẦN THOẠI", "Water",    "",         new Color(0.14f,0.58f,1.00f), "kyogre",        "kyogre",        "kyogre",        "kyogre",         2440,2460,2260,1900),
            P("eternatus",      "Eternatus Vô Cực",     "CỰC ĐẠI",    "Dragon",   "Dark",     new Color(0.88f,0.22f,0.68f), "eternatus",     "eternatus",     "eternatus",     "eternatus",      2560,2440,2160,2280),
            P("diancie_bz",     "Mega Diancie Bá Chủ",  "CỘNG HƯỞNG", "Fairy",    "Rock",     new Color(1.00f,0.56f,0.86f), "diancie_bz",    "diancie_bz",    "diancie_bz",    "diancie_bz",     2020,2280,2240,2120),
            P("darkrai",        "Darkrai Ác Mộng",      "BÁ CHỦ",     "Dark",     "Ghost",    new Color(0.54f,0.20f,0.86f), "darkrai",       "darkrai",       "darkrai",       "darkrai",        2040,2340,1860,2280),
            P("deoxys",         "Deoxys Vũ Trụ",        "BÁ CHỦ",     "Psychic",  "",         new Color(1.00f,0.42f,0.34f), "deoxys",        "deoxys",        "deoxys",        "deoxys",         1880,2460,1740,2550),
            P("jirachi",        "Jirachi Ước Nguyện",   "BÁ CHỦ",     "Steel",    "Psychic",  new Color(1.00f,0.92f,0.46f), "jirachi",       "jirachi",       "jirachi",       "jirachi",        2220,2080,2120,2100),
            P("solgaleo",       "Solgaleo Thái Dương",  "CỘNG HƯỞNG", "Psychic",  "Steel",    new Color(1.00f,0.74f,0.24f), "solgaleo",      "solgaleo",      "solgaleo",      "solgaleo",       2380,2340,2160,1980),
            P("lunala",         "Lunala Nguyệt Thần",   "CỘNG HƯỞNG", "Psychic",  "Ghost",    new Color(0.46f,0.48f,1.00f), "lunala",        "lunala",        "lunala",        "lunala",         2360,2360,2020,2020),
            P("xerneas",        "Xerneas Sinh Mệnh",    "CỘNG HƯỞNG", "Fairy",    "",         new Color(0.32f,0.86f,1.00f), "xerneas",       "xerneas",       "xerneas",       "xerneas",        2380,2260,2140,2040),
            P("yveltal",        "Yveltal Hủy Diệt",     "CỘNG HƯỞNG", "Dark",     "Flying",   new Color(0.96f,0.18f,0.26f), "yveltal",       "yveltal",       "yveltal",       "yveltal",        2360,2360,2040,2060),
            P("zekrom",         "Zekrom Hắc Lôi",       "CỘNG HƯỞNG", "Dragon",   "Electric", new Color(0.32f,0.66f,1.00f), "zekrom",        "zekrom",        "zekrom",        "zekrom",         2280,2420,2180,1960),
            P("gengar",         "Gengar Bóng Ma",       "SSR",        "Ghost",    "Dark",     new Color(0.68f,0.34f,0.96f), "gengar",        "gengar",        "gengar",        "gengar",         1880,2260,1680,2240),
            P("dragonite",      "Dragonite Khoái Long", "SSR",        "Dragon",   "Flying",   new Color(1.00f,0.68f,0.24f), "dragonite",     "dragonite",     "dragonite",     "dragonite",      2180,2280,2040,1960),
            P("gardevoir_mega", "Mega Gardevoir",       "SSR",        "Psychic",  "Fairy",    new Color(1.00f,0.54f,0.78f), "gardevoir_mega","gardevoir_mega","gardevoir_mega","gardevoir_mega", 1980,2320,1860,2080),
            P("gyarados",       "Gyarados Bạo Long",    "SSR",        "Water",    "Dark",     new Color(0.18f,0.56f,0.98f), "gyarados",      "gyarados",      "gyarados_red",  "gyarados_red",   2160,2240,1960,1920),
            P("blastoise_mega", "Mega Blastoise",       "SSR",        "Water",    "",         new Color(0.20f,0.68f,1.00f), "blastoise_mega","blastoise_mega","blastoise_mega","blastoise_mega", 2220,2180,2240,1840),
            P("marshadow",      "Marshadow Ảnh Thần",   "BÁ CHỦ",     "Fighting", "Ghost",    new Color(0.42f,0.78f,0.68f), "marshadow",     "marshadow",     "marshadow",     "marshadow",      2060,2340,1920,2360),
            P("celebi",         "Celebi Thần Rừng",     "BÁ CHỦ",     "Psychic",  "Grass",    new Color(0.42f,0.95f,0.42f), "celebi",        "celebi",        "celebi",        "celebi",         2180,2040,2080,2120),
            P("absol",          "Absol Ám Ảnh",         "SSR",        "Dark",     "",         new Color(0.74f,0.80f,0.95f), "absol",         "absol",         "absol",         "absol",          1860,2300,1680,2180),

            // === 45 POKÉMON 3D MỚI BỔ SUNG TỪ GOOGLE DRIVE (TỔNG 106 LOÀI 3D!) ===
            P("lucario_mega",   "Mega Lucario",         "CỘNG HƯỞNG", "Fighting", "Steel",    new Color(0.22f,0.68f,1.00f), "lucario_mega",  "lucario_mega",  "lucario_mega",  "lucario_mega",   2040,2420,1880,2320),
            P("garchomp_mega",  "Mega Garchomp",        "CỘNG HƯỞNG", "Dragon",   "Ground",   new Color(0.38f,0.46f,0.96f), "garchomp_mega", "garchomp_mega", "garchomp_mega", "garchomp_mega",  2260,2480,2060,2140),
            P("metagross_mega", "Mega Metagross",       "CỘNG HƯỞNG", "Steel",    "Psychic",  new Color(0.46f,0.74f,0.98f), "metagross_mega","metagross_mega","metagross_mega","metagross_mega", 2240,2380,2340,2120),
            P("venusaur",       "Venusaur Diệu Hoa",    "SSR",        "Grass",    "Poison",   new Color(0.24f,0.86f,0.44f), "venusaur",      "venusaur",      "venusaur",      "venusaur",       2180,1980,2120,1820),
            P("reshiram",       "Reshiram Bạch Long",   "CỘNG HƯỞNG", "Dragon",   "Fire",     new Color(1.00f,0.66f,0.30f), "reshiram",      "reshiram",      "reshiram",      "reshiram",       2320,2440,2120,1980),
            P("articuno",       "Articuno Băng Điểu",   "BÁ CHỦ",     "Ice",      "Flying",   new Color(0.36f,0.88f,1.00f), "articuno",      "articuno",      "articuno",      "articuno",       2140,2020,2180,2040),
            P("moltres",        "Moltres Hỏa Điểu",     "BÁ CHỦ",     "Fire",     "Flying",   new Color(1.00f,0.44f,0.14f), "moltres",       "moltres",       "moltres",       "moltres",        2120,2280,1960,2080),
            P("victini",        "Victini Chiến Thắng",  "BÁ CHỦ",     "Psychic",  "Fire",     new Color(1.00f,0.62f,0.18f), "victini",       "victini",       "victini",       "victini",        2160,2240,2060,2180),
            P("cresselia",      "Cresselia Nguyệt Điệp","BÁ CHỦ",     "Psychic",  "Fairy",    new Color(0.95f,0.58f,0.92f), "cresselia",     "cresselia",     "cresselia",     "cresselia",      2420,1920,2380,1960),
            P("heatran",        "Heatran Hỏa Cương",    "BÁ CHỦ",     "Fire",     "Steel",    new Color(0.94f,0.34f,0.18f), "heatran",       "heatran",       "heatran",       "heatran",        2240,2280,2220,1820),
            P("mew",            "Mew Mộng Ảo",          "THẦN THOẠI", "Psychic",  "",         new Color(1.00f,0.66f,0.84f), "mew",           "mew",           "mew",           "mew",            2240,2240,2240,2240),
            P("snorlax",        "Snorlax Khổng Lồ",     "SSR",        "Normal",   "",         new Color(0.52f,0.72f,0.86f), "snorlax",       "snorlax",       "snorlax",       "snorlax",        2680,2120,2080,1420),
            P("eevee",          "Eevee Tiến Hoá",       "THƯỜNG",     "Normal",   "",         new Color(0.88f,0.70f,0.46f), "eevee",         "eevee",         "eevee",         "eevee",          1640,1680,1620,1760),
            P("flareon",        "Flareon Hỏa Hồ",       "HIẾM",       "Fire",     "",         new Color(1.00f,0.48f,0.18f), "flareon",       "flareon",       "flareon",       "flareon",        1840,2160,1740,1860),
            P("espeon",         "Espeon Thái Dương",    "HIẾM",       "Psychic",  "",         new Color(0.88f,0.56f,0.96f), "espeon",        "espeon",        "espeon",        "espeon",         1820,2180,1760,2140),
            P("umbreon",        "Umbreon Nguyệt Ảnh",   "HIẾM",       "Dark",     "",         new Color(0.42f,0.52f,0.82f), "umbreon",       "umbreon",       "umbreon",       "umbreon",        2180,1860,2240,1860),
            P("leafeon",        "Leafeon Diệp Thảo",    "HIẾM",       "Grass",    "",         new Color(0.36f,0.88f,0.42f), "leafeon",       "leafeon",       "leafeon",       "leafeon",        1860,2080,2120,2040),
            P("gallade_mega",   "Mega Gallade",         "SSR",        "Psychic",  "Fighting", new Color(0.30f,0.88f,0.62f), "gallade_mega",  "gallade_mega",  "gallade_mega",  "gallade_mega",   1960,2380,1880,2220),
            P("steelix_mega",   "Mega Steelix",         "SSR",        "Steel",    "Ground",   new Color(0.68f,0.78f,0.88f), "steelix_mega",  "steelix_mega",  "steelix_mega",  "steelix_mega",   2240,2140,2560,1480),
            P("aggron_mega",    "Mega Aggron",          "SSR",        "Steel",    "",         new Color(0.62f,0.74f,0.86f), "aggron_mega",   "aggron_mega",   "aggron_mega",   "aggron_mega",    2280,2240,2540,1560),
            P("houndoom",       "Houndoom Hắc Khuyển",  "HIẾM",       "Dark",     "Fire",     new Color(0.96f,0.34f,0.20f), "houndoom",      "houndoom",      "houndoom",      "houndoom",       1860,2180,1680,2080),
            P("hydreigon",      "Hydreigon Tam Thủ Long","SSR",       "Dark",     "Dragon",   new Color(0.46f,0.34f,0.92f), "hydreigon",     "hydreigon",     "hydreigon",     "hydreigon",      2140,2340,1960,2080),
            P("zoroark",        "Zoroark Ảo Ảnh",       "BÁ CHỦ",     "Dark",     "",         new Color(0.86f,0.22f,0.36f), "zoroark",       "zoroark",       "zoroark",       "zoroark",        1880,2280,1720,2320),
            P("mimikyu",        "Mimikyu Bóng Ma",      "HIẾM",       "Ghost",    "Fairy",    new Color(0.92f,0.84f,0.44f), "mimikyu",       "mimikyu",       "mimikyu",       "mimikyu",        1780,2040,1860,2080),
            P("lycanroc_dusk",  "Lycanroc Hoàng Hôn",   "SSR",        "Rock",     "",         new Color(1.00f,0.56f,0.18f), "lycanroc_dusk", "lycanroc_dusk", "lycanroc_dusk", "lycanroc_dusk",  1920,2260,1760,2240),
            P("urshifu",        "Urshifu Võ Đạo",       "CỰC ĐẠI",    "Fighting", "Water",    new Color(0.24f,0.66f,1.00f), "urshifu",       "urshifu",       "urshifu",       "urshifu",        2240,2420,2080,2180),
            P("tapu_lele",      "Tapu Lele Điệp Thần",  "BÁ CHỦ",     "Psychic",  "Fairy",    new Color(1.00f,0.46f,0.78f), "tapu_lele",     "tapu_lele",     "tapu_lele",     "tapu_lele",      1980,2320,1980,2140),
            P("tapu_bulu",      "Tapu Bulu Ngưu Thần",  "BÁ CHỦ",     "Grass",    "Fairy",    new Color(0.34f,0.88f,0.38f), "tapu_bulu",     "tapu_bulu",     "tapu_bulu",     "tapu_bulu",      2120,2340,2180,1860),
            P("tapu_fini",      "Tapu Fini Hải Thần",   "BÁ CHỦ",     "Water",    "Fairy",    new Color(0.32f,0.74f,1.00f), "tapu_fini",     "tapu_fini",     "tapu_fini",     "tapu_fini",      2180,2060,2320,1980),
            P("melmetal",       "Melmetal Thiết Đế",    "CỰC ĐẠI",    "Steel",    "",         new Color(0.86f,0.78f,0.36f), "melmetal",      "melmetal",      "melmetal",      "melmetal",       2560,2420,2440,1520),
            P("keldeo",         "Keldeo Thánh Kiếm",    "BÁ CHỦ",     "Water",    "Fighting", new Color(0.28f,0.82f,1.00f), "keldeo",        "keldeo",        "keldeo",        "keldeo",         2080,2320,1960,2240),
            P("magearna",       "Magearna Cơ Giáp",     "BÁ CHỦ",     "Steel",    "Fairy",    new Color(0.92f,0.72f,0.86f), "magearna",      "magearna",      "magearna",      "magearna",       2140,2320,2280,1840),
            P("genesect",       "Genesect Hỏa Pháo",    "BÁ CHỦ",     "Bug",      "Steel",    new Color(0.76f,0.36f,0.92f), "genesect",      "genesect",      "genesect",      "genesect",       2040,2340,2040,2180),
            P("volcanion",      "Volcanion Hơi Nước",   "BÁ CHỦ",     "Fire",     "Water",    new Color(1.00f,0.38f,0.28f), "volcanion",     "volcanion",     "volcanion",     "volcanion",      2180,2360,2220,1860),
            P("thundurus",      "Thundurus Lôi Vân",    "BÁ CHỦ",     "Electric", "Flying",   new Color(0.36f,0.78f,1.00f), "thundurus",     "thundurus",     "thundurus",     "thundurus",      2040,2380,1880,2240),
            P("tornadus",       "Tornadus Phong Vân",   "BÁ CHỦ",     "Flying",   "",         new Color(0.34f,0.90f,0.58f), "tornadus",      "tornadus",      "tornadus",      "tornadus",       2060,2240,1960,2360),
            P("landorus",       "Landorus Thổ Vân",     "BÁ CHỦ",     "Ground",   "Flying",   new Color(0.98f,0.56f,0.22f), "landorus",      "landorus",      "landorus",      "landorus",       2180,2420,2040,2120),
            P("gyarados_red",   "Mega Gyarados Đỏ",     "CỘNG HƯỞNG", "Water",    "Dark",     new Color(1.00f,0.24f,0.24f), "gyarados",      "gyarados_red",  "gyarados_red",  "gyarados_red",   2280,2420,2120,2020),
            P("dark_dialga",    "Primal Dark Dialga",   "THẦN THOẠI", "Steel",    "Dragon",   new Color(0.48f,0.32f,1.00f), "dark_dialga",   "dark_dialga",   "dark_dialga",   "dark_dialga",    2460,2460,2380,1980),
            P("dark_hooh",      "Shadow Ho-Oh",         "THẦN THOẠI", "Fire",     "Dark",     new Color(0.92f,0.20f,0.34f), "dark_hooh",     "dark_hooh",     "dark_hooh",     "dark_hooh",      2440,2420,2280,2080),
            P("dark_lugia",     "Shadow Lugia XD001",   "THẦN THOẠI", "Dark",     "Psychic",  new Color(0.42f,0.36f,0.92f), "dark_lugia",    "dark_lugia",    "dark_lugia",    "dark_lugia",     2480,2320,2440,2140),
            P("nihilego",       "Nihilego Hư Vô",       "BÁ CHỦ",     "Rock",     "Poison",   new Color(0.68f,0.88f,1.00f), "nihilego",      "nihilego",      "nihilego",      "nihilego",       2240,2280,1920,2180),
            P("guzzlord",       "Guzzlord Ác Thực",     "BÁ CHỦ",     "Dark",     "Dragon",   new Color(0.28f,0.38f,0.72f), "guzzlord",      "guzzlord",      "guzzlord",      "guzzlord",       2720,2280,1860,1540),
            P("pheromosa",      "Pheromosa Mỹ Nương",   "BÁ CHỦ",     "Bug",      "Fighting", new Color(0.98f,0.92f,0.78f), "pheromosa",     "pheromosa",     "pheromosa",     "pheromosa",      1860,2480,1540,2620),
            P("xurkitree",      "Xurkitree Điện Thụ",   "BÁ CHỦ",     "Electric", "",         new Color(0.24f,0.88f,1.00f), "xurkitree",     "xurkitree",     "xurkitree",     "xurkitree",      1980,2540,1820,2040),
        };

        public static string GetModelKeyForForm(PetDef p, int form)
        {
            if (form >= 3 && !string.IsNullOrEmpty(p.modelDynamax)) return p.modelDynamax;
            if (form == 2 && !string.IsNullOrEmpty(p.modelCongHuong)) return p.modelCongHuong;
            if (form == 1 && !string.IsNullOrEmpty(p.modelBaChu)) return p.modelBaChu;
            return p.modelNormal;
        }

        private static readonly Dictionary<string, Texture2D> _portraitCache = new Dictionary<string, Texture2D>();

        public static Texture2D LoadPetPortrait(PetDef p)
        {
            if (_portraitCache.TryGetValue(p.slug, out var cached) && cached != null)
                return cached;
            Texture2D tex = Resources.Load<Texture2D>("PokeDrive3D/Heads/" + p.slug)
                ?? Resources.Load<Texture2D>("Pokedex/Heads/" + p.slug)
                ?? Resources.Load<Texture2D>("PokeDrive3D/Heads/" + p.modelNormal)
                ?? Resources.Load<Texture2D>("Pokedex/Heads/" + p.modelNormal)
                ?? PokeUiIconHelper.GetIconTexture(null, "pokeball", p.tierColor);
            if (tex != null) _portraitCache[p.slug] = tex;
            return tex;
        }

        private static readonly string[] SevenTabNames =
        {
            "Thuộc Tính", "Thân Mật", "Kỹ Năng", "Trang Bị", "Huấn Luyện", "Tiến Hoá", "Gen"
        };

        private static readonly string[] TierFilterLabels = { "Đang Có", "Tất Cả", "Thần", "Cực Đại", "CH/BC", "SSR+" };

        private static Sprite LoadPdxSprite(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var sp = Resources.Load<Sprite>(path);
            if (sp != null) return sp;
            var tex = Resources.Load<Texture2D>(path);
            if (tex == null) return null;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static string GetTierFrameRes(string tierLabel)
        {
            if (tierLabel == "THẦN THOẠI") return "Pokedex/UI/pdx_frame_qicai";
            if (tierLabel == "CỰC ĐẠI") return "Pokedex/UI/pdx_frame_gold";
            if (tierLabel == "CỘNG HƯỞNG") return "Pokedex/UI/pdx_frame_hong";
            if (tierLabel == "BÁ CHỦ") return "Pokedex/UI/pdx_frame_zi";
            if (tierLabel == "SSR") return "Pokedex/UI/pdx_frame_orange";
            if (tierLabel == "HIẾM") return "Pokedex/UI/pdx_frame_blue";
            return "Pokedex/UI/pdx_frame_green";
        }

        private GameObject _root;
        private Canvas _canvas;
        private Pokedex3DStageController _stage3D;
        private RawImage _stage3DView;
        private RawImage _stageBackdrop;
        private Text _windowTitleText;
        private Text _stageHeaderText;
        private Text _statusBannerText;
        private Text _companionBtnText;
        private Image _companionBtnBg;

        private int _selectedIdx = -1;
        private int _activeTeamSlot = 0;
        private int _activeRightTab = 0;
        private int _activeTierFilter = 1; // 0 = Đang Có, 1 = Tất Cả (Owned sorted first!)

        private readonly List<GameObject> _cardObjects = new List<GameObject>();
        private readonly List<Image> _cardBgs = new List<Image>();
        private readonly List<RawImage> _cardHeads = new List<RawImage>();
        private readonly List<GameObject> _cardLockBadges = new List<GameObject>();
        private readonly List<Image> _cardSelectGlows = new List<Image>();
        private readonly List<Text> _cardSubTexts = new List<Text>();
        private readonly Image[] _filterBtnBgs = new Image[6];
        private readonly Image[] _tabBtnBgs = new Image[7];
        private Sprite _tabSpriteGold;
        private Sprite _tabSpriteBlue;
        private Transform _tabContentHost;

        private readonly Image[] _teamSlotBgs = new Image[3];
        private readonly RawImage[] _teamSlotIcons = new RawImage[3];
        private readonly Text[] _teamSlotTexts = new Text[3];

        public static bool IsOpen => Instance != null && Instance._root != null && Instance._root.activeSelf;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
        }

        public void Open(Transform host = null, int startTab = 0)
        {
            PokeUiIconHelper.BeginOpenModal("DragonHeraPetUI");
            if (_root == null) BuildUI();

            _root.SetActive(true);
            if (_canvas != null) { _canvas.overrideSorting = true; _canvas.sortingOrder = 999; }

            Ensure3DStageReady();
            if (_stage3D != null)
            {
                _stage3D.SetStageActive(true);
                if (_stage3DView != null) _stage3DView.texture = _stage3D.StageRenderTexture;
            }

            if (_selectedIdx < 0 || _selectedIdx >= Roster.Length)
                _selectedIdx = PokePetProgressStore.ActiveCompanionRosterIndex;

            _activeRightTab = Mathf.Clamp(startTab, 0, 6);
            RefreshAllCardsOwnershipAndOrder();
            ApplyTierFilter(_activeTierFilter);
            RefreshTeamSlotBar();
            SelectPet(_selectedIdx);
            MubiMusicManager.Instance?.PlayBGM("bgm_pokedex");
        }

        public void Close()
        {
            if (_root != null) _root.SetActive(false);
            if (_stage3D != null) _stage3D.SetStageActive(false);
            PokeUiIconHelper.OnModalClosed();
        }

        private void Ensure3DStageReady()
        {
            if (_stage3D == null)
            {
                _stage3D = Pokedex3DStageController.Instance ?? FindObjectOfType<Pokedex3DStageController>();
                if (_stage3D == null)
                {
                    var go = new GameObject("Mubi_CosmicPokedex3DStage");
                    DontDestroyOnLoad(go);
                    _stage3D = go.AddComponent<Pokedex3DStageController>();
                }
            }
            _stage3D.Initialize();
        }

        private void RefreshAllCardsOwnershipAndOrder()
        {
            int ownedCnt = PokePetProgressStore.GetOwnedCount();
            if (_windowTitleText != null)
                _windowTitleText.text = $"POKÉDEX 3D & PET 7-TAB  •  <color=#66FFAA>SỞ HỮU {ownedCnt}/{Roster.Length}</color>";

            // Sort Owned Pokémon cleanly to the top while preserving original order within Owned / Locked
            int sibIdx = 0;
            for (int pass = 0; pass < 2; pass++)
            {
                bool wantOwned = (pass == 0);
                for (int i = 0; i < _cardObjects.Count && i < Roster.Length; i++)
                {
                    var p = Roster[i];
                    bool owned = PokePetProgressStore.IsOwned(p.slug);
                    if (owned != wantOwned) continue;
                    _cardObjects[i].transform.SetSiblingIndex(sibIdx++);
                    if (i < _cardHeads.Count && _cardHeads[i] != null)
                        _cardHeads[i].color = owned ? Color.white : new Color(0.28f, 0.34f, 0.45f, 0.88f);
                    if (i < _cardLockBadges.Count && _cardLockBadges[i] != null)
                        _cardLockBadges[i].SetActive(!owned);
                    if (i < _cardSubTexts.Count && _cardSubTexts[i] != null)
                    {
                        _cardSubTexts[i].text = owned ? ("Lv." + PokePetProgressStore.GetLevel(p.slug)) : "🔒 Chưa có";
                        _cardSubTexts[i].color = owned ? p.tierColor : new Color(0.55f, 0.64f, 0.78f);
                    }
                }
            }
        }

        private void ApplyTierFilter(int filterIdx)
        {
            _activeTierFilter = Mathf.Clamp(filterIdx, 0, TierFilterLabels.Length - 1);
            for (int f = 0; f < _filterBtnBgs.Length; f++)
            {
                if (_filterBtnBgs[f] != null)
                    _filterBtnBgs[f].color = (f == _activeTierFilter) ? MubiTheme.BtnGold : MubiTheme.BtnSlate;
            }

            for (int i = 0; i < _cardObjects.Count && i < Roster.Length; i++)
            {
                string tl = Roster[i].tierLabel;
                bool owned = PokePetProgressStore.IsOwned(Roster[i].slug);
                bool show = (_activeTierFilter == 0 && owned)
                    || (_activeTierFilter == 1)
                    || (_activeTierFilter == 2 && tl == "THẦN THOẠI")
                    || (_activeTierFilter == 3 && tl == "CỰC ĐẠI")
                    || (_activeTierFilter == 4 && (tl == "CỘNG HƯỞNG" || tl == "BÁ CHỦ"))
                    || (_activeTierFilter == 5 && (tl == "SSR" || tl == "HIẾM" || tl == "THƯỜNG"));
                _cardObjects[i].SetActive(show);
            }
        }

        private void BuildUI()
        {
            var goldFrameTex = Resources.Load<Texture2D>("UI/mubi_card_frame_gold");
            Sprite goldFrameSp = goldFrameTex != null
                ? Sprite.Create(goldFrameTex, new Rect(0, 0, goldFrameTex.width, goldFrameTex.height), new Vector2(0.5f, 0.5f), 100f)
                : null;

            var cgo = new GameObject("PokePet7Tab3D_Canvas");
            DontDestroyOnLoad(cgo);
            _canvas = cgo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            cgo.AddComponent<GraphicRaycaster>();

            _root = new GameObject("Pet7TabRoot", typeof(RectTransform), typeof(Image));
            _root.transform.SetParent(cgo.transform, false);
            _root.GetComponent<Image>().color = MubiTheme.BgOverlay;
            Stretch(_root.GetComponent<RectTransform>());

            // Unified Safe-Area Royal Obsidian-Sapphire & Brushed Gold Shell (1184x634)
            var win = new GameObject("Window", typeof(RectTransform), typeof(Image));
            win.transform.SetParent(_root.transform, false);
            var winImg = win.GetComponent<Image>();
            winImg.sprite = MubiTheme.RoundedSprite;
            winImg.type = Image.Type.Sliced;
            winImg.color = MubiTheme.ShellBg;
            var winOl = win.AddComponent<Outline>();
            winOl.effectColor = MubiTheme.GoldBorder;
            winOl.effectDistance = new Vector2(2f, -2f);
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f);
            wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(1184f, 634f);

            // ==================== SLIM UNIFIED HEADER ====================
            var topBar = Box(win.transform, new Vector2(0.006f, 0.908f), new Vector2(0.994f, 0.992f), MubiTheme.HeaderBg);
            _windowTitleText = Label(topBar.transform, $"✦ POKÉMON 3D • SỞ HỮU 1/{Roster.Length}", 14, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleLeft);
            SetAnchor(_windowTitleText.rectTransform, new Vector2(0.014f, 0.05f), new Vector2(0.305f, 0.95f));

            // Quick Gacha Egg Hatch pill right in header!
            MakeAnchoredBtn(topBar.transform, "🥚 QUAY PET", MubiTheme.BtnGold, new Vector2(0.310f, 0.14f), new Vector2(0.410f, 0.86f), 10, () =>
            {
                Close();
                PokeMonPetChestUI.Open();
            });

            // Unified 7-Tab Pill Rail (100% same GlossySprite language — zero clashing external textures!)
            var tabStrip = new GameObject("SevenTabBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            tabStrip.transform.SetParent(topBar.transform, false);
            SetAnchor(tabStrip.GetComponent<RectTransform>(), new Vector2(0.422f, 0.13f), new Vector2(0.936f, 0.87f));
            var thlg = tabStrip.GetComponent<HorizontalLayoutGroup>();
            thlg.spacing = 4f; thlg.childControlWidth = true; thlg.childControlHeight = true;
            thlg.childForceExpandWidth = true; thlg.childForceExpandHeight = true;

            for (int t = 0; t < 7; t++)
            {
                int tabIdx = t;
                var tb = new GameObject("Tab_" + t, typeof(RectTransform), typeof(Image), typeof(Button));
                tb.transform.SetParent(tabStrip.transform, false);
                _tabBtnBgs[t] = tb.GetComponent<Image>();
                _tabBtnBgs[t].sprite = MubiTheme.GlossySprite;
                _tabBtnBgs[t].type = Image.Type.Sliced;
                _tabBtnBgs[t].color = MubiTheme.BtnSlate;
                Label(tb.transform, SevenTabNames[t], 10, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                tb.GetComponent<Button>().onClick.AddListener(() => SelectRightTab(tabIdx));
            }

            // Sleek Ruby-Gold Close Button (unified GlossySprite)
            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(topBar.transform, false);
            SetAnchor(closeGo.GetComponent<RectTransform>(), new Vector2(0.946f, 0.13f), new Vector2(0.992f, 0.87f));
            var cImg = closeGo.GetComponent<Image>();
            cImg.sprite = MubiTheme.GlossySprite; cImg.type = Image.Type.Sliced;
            cImg.color = MubiTheme.BtnCrimson;
            Label(closeGo.transform, "✕", 16, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            // ==================== LEFT COLUMN: SPACIOUS 2-COLUMN GALLERY (ZERO CRAMPING!) ====================
            var filterRow = new GameObject("TierFilterBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            filterRow.transform.SetParent(win.transform, false);
            SetAnchor(filterRow.GetComponent<RectTransform>(), new Vector2(0.010f, 0.852f), new Vector2(0.266f, 0.896f));
            var fhlg = filterRow.GetComponent<HorizontalLayoutGroup>();
            fhlg.spacing = 3f; fhlg.childControlWidth = true; fhlg.childControlHeight = true;
            fhlg.childForceExpandWidth = true; fhlg.childForceExpandHeight = true;
            for (int f = 0; f < TierFilterLabels.Length; f++)
            {
                int fIdx = f;
                var fb = new GameObject("Flt_" + f, typeof(RectTransform), typeof(Image), typeof(Button));
                fb.transform.SetParent(filterRow.transform, false);
                var fImg = fb.GetComponent<Image>();
                fImg.sprite = MubiTheme.GlossySprite; fImg.type = Image.Type.Sliced;
                fImg.color = f == _activeTierFilter ? MubiTheme.BtnGold : MubiTheme.BtnSlate;
                _filterBtnBgs[f] = fImg;
                Label(fb.transform, TierFilterLabels[f], 8, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                fb.GetComponent<Button>().onClick.AddListener(() => { MubiMusicManager.Instance?.PlaySFX("sfx_click"); ApplyTierFilter(fIdx); });
            }

            var leftPanel = Box(win.transform, new Vector2(0.010f, 0.016f), new Vector2(0.266f, 0.844f), MubiTheme.PanelBg);
            leftPanel.AddComponent<Outline>().effectColor = MubiTheme.SapphireBorder;
            var scroll = leftPanel.AddComponent<ScrollRect>();
            scroll.horizontal = false; scroll.vertical = true; scroll.scrollSensitivity = 40f;

            var vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            vp.transform.SetParent(leftPanel.transform, false);
            vp.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            vp.GetComponent<Mask>().showMaskGraphic = false;
            Stretch(vp.GetComponent<RectTransform>());
            scroll.viewport = vp.GetComponent<RectTransform>();

            var content = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f); crt.anchorMax = new Vector2(1f, 1f); crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero; crt.offsetMax = Vector2.zero;
            var grid = content.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(138f, 114f);
            grid.spacing = new Vector2(7f, 7f);
            grid.padding = new RectOffset(8, 8, 8, 14);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = crt;

            _cardObjects.Clear();
            _cardBgs.Clear();
            _cardHeads.Clear();
            _cardLockBadges.Clear();
            _cardSelectGlows.Clear();
            _cardSubTexts.Clear();
            for (int i = 0; i < Roster.Length; i++)
            {
                int idx = i;
                var p = Roster[i];
                var card = new GameObject("Pet_" + p.slug, typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(content.transform, false);
                var cbg = card.GetComponent<Image>();
                cbg.sprite = MubiTheme.RoundedSprite;
                cbg.type = Image.Type.Sliced;
                cbg.color = MubiTheme.CardBg;
                _cardObjects.Add(card);
                _cardBgs.Add(cbg);

                // Clean sleek top tier accent bar
                var topLine = Box(card.transform, new Vector2(0.08f, 0.94f), new Vector2(0.92f, 0.99f), p.tierColor);
                topLine.GetComponent<Image>().raycastTarget = false;

                // Large crisp 160x160 Pokémon portrait with generous breathing room
                var ico = new GameObject("Head", typeof(RectTransform), typeof(RawImage));
                ico.transform.SetParent(card.transform, false);
                var ri = ico.GetComponent<RawImage>();
                ri.texture = LoadPetPortrait(p);
                ri.raycastTarget = false;
                SetAnchor(ri.rectTransform, new Vector2(0.20f, 0.29f), new Vector2(0.80f, 0.91f));
                _cardHeads.Add(ri);

                // Clean Lock Pill for Unowned Gacha Pokémon
                var lockGo = Box(card.transform, new Vector2(0.70f, 0.72f), new Vector2(0.95f, 0.94f), new Color(0.04f, 0.08f, 0.16f, 0.92f));
                lockGo.GetComponent<Image>().raycastTarget = false;
                Label(lockGo.transform, "🔒", 11, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleCenter);
                _cardLockBadges.Add(lockGo);

                // Ornate Gold Selection Frame when active
                var selGo = new GameObject("SelectGlow", typeof(RectTransform), typeof(Image));
                selGo.transform.SetParent(card.transform, false);
                var selImg = selGo.GetComponent<Image>();
                selImg.raycastTarget = false;
                if (goldFrameSp != null) { selImg.sprite = goldFrameSp; selImg.color = Color.white; }
                else { selImg.sprite = MubiTheme.RoundedSprite; selImg.type = Image.Type.Sliced; selImg.color = new Color(1f, 0.85f, 0.20f, 0.30f); }
                Stretch(selImg.rectTransform);
                selImg.enabled = false;
                _cardSelectGlows.Add(selImg);

                var nm = Label(card.transform, p.name, 10, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                SetAnchor(nm.rectTransform, new Vector2(0.04f, 0.12f), new Vector2(0.96f, 0.29f));

                var sub = Label(card.transform, "🔒 Chưa có", 9, FontStyle.Bold, MubiTheme.TextSub, TextAnchor.MiddleCenter);
                SetAnchor(sub.rectTransform, new Vector2(0.04f, 0.01f), new Vector2(0.96f, 0.14f));
                _cardSubTexts.Add(sub);

                card.GetComponent<Button>().onClick.AddListener(() => { MubiMusicManager.Instance?.PlaySFX("sfx_click"); SelectPet(idx); });
            }

            // ==================== CENTER COLUMN: CLEAN 768x768 COSMIC HOLOGRAM STAGE ====================
            var centerPanel = Box(win.transform, new Vector2(0.273f, 0.016f), new Vector2(0.642f, 0.896f), MubiTheme.PanelBg);
            centerPanel.AddComponent<Outline>().effectColor = MubiTheme.SapphireBorder;

            var stageFrame = Box(centerPanel.transform, new Vector2(0.014f, 0.238f), new Vector2(0.986f, 0.986f), new Color(0.02f, 0.05f, 0.12f, 1f));
            var stageOl = stageFrame.AddComponent<Outline>();
            stageOl.effectColor = MubiTheme.GoldBorder;
            stageOl.effectDistance = new Vector2(1.2f, -1.2f);

            // Studio-Rendered 768x768 Cosmic Hologram Pedestal (ZERO fake icons or third-party clutter!)
            var bgGo = new GameObject("HologramStageBG", typeof(RectTransform), typeof(RawImage));
            bgGo.transform.SetParent(stageFrame.transform, false);
            _stageBackdrop = bgGo.GetComponent<RawImage>();
            _stageBackdrop.texture = MubiTheme.GetCleanHologramStage(MubiTheme.Gold);
            _stageBackdrop.uvRect = new Rect(0f, 0f, 1f, 1f);
            _stageBackdrop.color = Color.white;
            _stageBackdrop.raycastTarget = false;
            Stretch(_stageBackdrop.rectTransform);

            // Transparent ARGB32 Live 3D Pokémon View
            var stageGo = new GameObject("Stage3DView", typeof(RectTransform), typeof(RawImage));
            stageGo.transform.SetParent(stageFrame.transform, false);
            _stage3DView = stageGo.GetComponent<RawImage>();
            _stage3DView.color = Color.white;
            Stretch(_stage3DView.rectTransform);
            var dragger = stageGo.AddComponent<StageDragRotator>();
            dragger.onDragX = dx => { if (_stage3D != null) _stage3D.RotateTurntable(-dx * 0.55f); };

            var stageHdr = Box(stageFrame.transform, new Vector2(0.04f, 0.885f), new Vector2(0.96f, 0.980f), new Color(0.03f, 0.08f, 0.18f, 0.82f));
            stageHdr.GetComponent<Image>().raycastTarget = false;
            _stageHeaderText = Label(stageHdr.transform, "EEVEE TIẾN HOÁ", 12, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // Slim 1-line status strip
            var stBar = Box(centerPanel.transform, new Vector2(0.014f, 0.174f), new Vector2(0.986f, 0.228f), MubiTheme.CardBg);
            _statusBannerText = Label(stBar.transform, "Kéo xoay 3D • Quay Trứng / Săn Boss để mở khóa 106 loài 3D!", 10, FontStyle.Bold, MubiTheme.Gold, TextAnchor.MiddleCenter);

            // Clean Action Row
            var actRow = new GameObject("CenterActions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            actRow.transform.SetParent(centerPanel.transform, false);
            SetAnchor(actRow.GetComponent<RectTransform>(), new Vector2(0.014f, 0.100f), new Vector2(0.986f, 0.166f));
            var ahlg = actRow.GetComponent<HorizontalLayoutGroup>();
            ahlg.spacing = 6f; ahlg.childControlWidth = true; ahlg.childControlHeight = true;
            ahlg.childForceExpandWidth = true; ahlg.childForceExpandHeight = true;

            MakeBtn(actRow.transform, "BỎ VÀO Ô ĐỘI", MubiTheme.BtnEmerald, 11, OnSlotPetIntoTeam);
            var compBtn = MakeBtn(actRow.transform, "DẮT THEO 3D", MubiTheme.BtnSapphire, 11, OnToggleCompanionFollow);
            _companionBtnBg = compBtn.GetComponent<Image>();
            _companionBtnText = compBtn.GetComponentInChildren<Text>();
            MakeBtn(actRow.transform, "ĐẤU 3v3 NGAY", MubiTheme.BtnCrimson, 11, () =>
            {
                Close();
                var arena = PokeArena25DController.Instance ?? FindObjectOfType<PokeArena25DController>();
                if (arena == null)
                {
                    var go = new GameObject("PokeArena25D_Controller");
                    DontDestroyOnLoad(go);
                    arena = go.AddComponent<PokeArena25DController>();
                }
                arena.OpenArena();
            });

            // Clean Bottom 3 Active Team Slots
            var teamBar = new GameObject("TeamBar3", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            teamBar.transform.SetParent(centerPanel.transform, false);
            SetAnchor(teamBar.GetComponent<RectTransform>(), new Vector2(0.014f, 0.014f), new Vector2(0.986f, 0.092f));
            var tmh = teamBar.GetComponent<HorizontalLayoutGroup>();
            tmh.spacing = 5f; tmh.childControlWidth = true; tmh.childControlHeight = true;
            tmh.childForceExpandWidth = true; tmh.childForceExpandHeight = true;

            for (int s = 0; s < 3; s++)
            {
                int slotIdx = s;
                var sl = new GameObject("Slot_" + s, typeof(RectTransform), typeof(Image), typeof(Button));
                sl.transform.SetParent(teamBar.transform, false);
                _teamSlotBgs[s] = sl.GetComponent<Image>();
                _teamSlotBgs[s].sprite = MubiTheme.GlossySprite;
                _teamSlotBgs[s].type = Image.Type.Sliced;
                _teamSlotBgs[s].color = MubiTheme.BtnSlate;

                var sIco = new GameObject("Ico", typeof(RectTransform), typeof(RawImage));
                sIco.transform.SetParent(sl.transform, false);
                _teamSlotIcons[s] = sIco.GetComponent<RawImage>();
                _teamSlotIcons[s].raycastTarget = false;
                SetAnchor(_teamSlotIcons[s].rectTransform, new Vector2(0.04f, 0.10f), new Vector2(0.32f, 0.90f));

                _teamSlotTexts[s] = Label(sl.transform, $"Ô {s + 1}", 10, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(_teamSlotTexts[s].rectTransform, new Vector2(0.35f, 0.05f), new Vector2(0.97f, 0.95f));

                sl.GetComponent<Button>().onClick.AddListener(() =>
                {
                    _activeTeamSlot = slotIdx;
                    RefreshTeamSlotBar();
                    int rIdx = PokePetProgressStore.GetTeamSlotRosterIndex(slotIdx, Roster.Length);
                    SelectPet(rIdx);
                    SetStatus($"Đang chọn Ô ĐỘI {slotIdx + 1} — Chọn Pet ĐÃ SỞ HỮU bên trái rồi bấm BỎ VÀO Ô ĐỘI!");
                });
            }

            // ==================== RIGHT COLUMN: AIRY 7-TAB INSPECTOR ====================
            var rightPanel = Box(win.transform, new Vector2(0.649f, 0.016f), new Vector2(0.990f, 0.896f), MubiTheme.PanelBg);
            rightPanel.AddComponent<Outline>().effectColor = MubiTheme.SapphireBorder;
            _tabContentHost = rightPanel.transform;

            _root.SetActive(false);
        }

        private void SelectPet(int idx)
        {
            _selectedIdx = Mathf.Clamp(idx, 0, Roster.Length - 1);
            var p = Roster[_selectedIdx];
            bool owned = PokePetProgressStore.IsOwned(p.slug);
            int lv = PokePetProgressStore.GetLevel(p.slug);
            int st = PokePetProgressStore.GetStars(p.slug);
            int fm = PokePetProgressStore.GetForm(p.slug);

            for (int i = 0; i < _cardBgs.Count; i++)
            {
                bool sel = (i == _selectedIdx);
                _cardBgs[i].color = sel ? MubiTheme.CardHighlight : MubiTheme.CardBg;
                if (i < _cardSelectGlows.Count && _cardSelectGlows[i] != null)
                    _cardSelectGlows[i].enabled = sel;
            }

            if (_stageBackdrop != null)
                _stageBackdrop.texture = MubiTheme.GetCleanHologramStage(p.tierColor);

            if (_stageHeaderText != null)
            {
                string elemTxt = string.IsNullOrEmpty(p.elem2) ? p.elem1 : (p.elem1 + " / " + p.elem2);
                _stageHeaderText.text = owned
                    ? $"{p.name.ToUpper()}  •  <color=#FFD700>Lv.{lv}</color>  •  <color=#FF88EE>{st}★</color>  •  <color=#44EEFF>{PokePetProgressStore.GetFormLabel(fm)}</color> ({elemTxt})"
                    : $"🔒 {p.name.ToUpper()}  •  <color=#FFD700>{p.tierLabel}</color>  •  <color=#FF8888>CHƯA SỞ HỮU</color> ({elemTxt})";
            }

            SetStatus(owned
                ? $"Kéo xoay 3D {p.name} • Chọn 1 trong 7 Tab bên phải để nâng cấp toàn diện!"
                : $"🔒 Chưa sở hữu {p.name}! Bấm 🥚 QUAY PET hoặc Săn Boss để mở khóa!");

            if (_stage3D != null)
            {
                int showForm = owned ? fm : 0;
                string modelKey = GetModelKeyForForm(p, showForm);
                string rarityTag = PokePetProgressStore.GetFormRarityTag(showForm);
                string[] elems = string.IsNullOrEmpty(p.elem2) ? new[] { p.elem1 } : new[] { p.elem1, p.elem2 };
                _stage3D.ShowPokemonModel(modelKey, rarityTag, elems, showForm == 2 ? "synergy" : (showForm == 1 ? "overlord" : ""));
                if (_stage3DView != null) _stage3DView.texture = _stage3D.StageRenderTexture;
            }

            RefreshCompanionButton();
            SelectRightTab(_activeRightTab);
        }

        private void SelectRightTab(int tabIdx)
        {
            _activeRightTab = Mathf.Clamp(tabIdx, 0, 6);
            for (int i = 0; i < 7; i++)
            {
                if (_tabBtnBgs[i] == null) continue;
                bool active = (i == _activeRightTab);
                _tabBtnBgs[i].color = active ? MubiTheme.BtnGold : MubiTheme.BtnSlate;
                var lbl = _tabBtnBgs[i].GetComponentInChildren<Text>();
                if (lbl != null) lbl.color = active ? new Color(0.08f, 0.05f, 0.01f, 1f) : new Color(0.86f, 0.92f, 1f, 1f);
            }

            if (_tabContentHost == null) return;
            for (int c = _tabContentHost.childCount - 1; c >= 0; c--)
                Destroy(_tabContentHost.GetChild(c).gameObject);

            var selPet = Roster[_selectedIdx];
            if (!PokePetProgressStore.IsOwned(selPet.slug))
            {
                BuildLockedPokemonPreviewTab(selPet);
                return;
            }

            switch (_activeRightTab)
            {
                case 0: BuildTabAttributes(); break;
                case 1: BuildTabFriendship(); break;
                case 2: BuildTabSkills3D(); break;
                case 3: BuildTabPetGear(); break;
                case 4: BuildTabTrainingEV(); break;
                case 5: BuildTabEvolutionStrict(); break;
                case 6: BuildTabGeneAwakening(); break;
            }
        }

        private void BuildLockedPokemonPreviewTab(PetDef p)
        {
            AddTabHeader($"POKÉDEX XEM TRƯỚC — {p.tierLabel}", "Trạng thái: 🔒 CHƯA SỞ HỮU (Cần Quay Trứng / Săn Boss)");

            var lockBanner = Box(_tabContentHost, new Vector2(0.03f, 0.72f), new Vector2(0.97f, 0.88f), new Color(0.14f, 0.10f, 0.05f, 0.96f));
            var ol = lockBanner.AddComponent<Outline>();
            ol.effectColor = MubiTheme.GoldBorder; ol.effectDistance = new Vector2(1.5f, -1.5f);
            Label(lockBanner.transform,
                $"<size=14><color=#FFD700>🔒 CHƯA SỞ HỮU {p.name.ToUpper()}</color></size>\n" +
                $"<color=#DDEEFF>Quay Trứng bằng Ngọc, Vàng, Coin hoặc Thỏi Vàng, Săn Boss rơi Đệ Tử, hoặc nhận Giftcode / Tích Nạp để mở khóa & nâng cấp!</color>",
                11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            // Base stats preview so players see why this Pokémon is worth pulling
            AddStatBar("HP GỐC", p.hp, 3000f, MubiTheme.Emerald, 0.60f);
            AddStatBar("ATK GỐC", p.atk, 3000f, MubiTheme.Crimson, 0.49f);
            AddStatBar("DEF GỐC", p.def, 3000f, MubiTheme.Cyan, 0.38f);
            AddStatBar("SPD GỐC", p.spd, 3000f, MubiTheme.Gold, 0.27f);

            // Skill 3D Preview + Instant Go-To-Gacha CTA
            MakeAnchoredBtn(_tabContentHost, "THỬ HIỆU ỨNG KỸ NĂNG 3D", MubiTheme.BtnPurple,
                new Vector2(0.03f, 0.145f), new Vector2(0.97f, 0.245f), 12, () =>
                {
                    TriggerPreviewSkillVfx(3);
                    var kit = PokeMonPetSkillsDB.Get(PokePetProgressStore.ResolveSkillKey(p.slug));
                    SetStatus($"Xem trước Tuyệt Chiêu 3D của {p.name}: {kit.skills[3].name}!");
                });

            MakeAnchoredBtn(_tabContentHost, "🥚 ĐI QUAY TRỨNG MỞ KHÓA NGAY →", MubiTheme.BtnGold,
                new Vector2(0.03f, 0.025f), new Vector2(0.97f, 0.130f), 13, () =>
                {
                    Close();
                    PokeMonPetChestUI.Open();
                });
        }

        // ==================== TAB 0: THUỘC TÍNH ====================
        private void BuildTabAttributes()
        {
            var p = Roster[_selectedIdx];
            int lv = PokePetProgressStore.GetLevel(p.slug);
            int st = PokePetProgressStore.GetStars(p.slug);
            int fm = PokePetProgressStore.GetForm(p.slug);
            int maxLv = PokePetProgressStore.GetMaxLevelForForm(fm);
            int maxSt = PokePetProgressStore.GetMaxStarsForForm(fm);
            bool evolved = fm >= 1;
            PokePetProgressStore.GetScaledStats(p.slug, p.hp, p.atk, p.def, p.spd, out int hp, out int atk, out int def, out int spd, out int power);

            AddTabHeader("TAB 1: THUỘC TÍNH & CẤP ĐỘ", $"Đá EXP: {PokePetProgressStore.ExpStones}  |  Lực Chiến: {power:N0}");

            var info = Box(_tabContentHost, new Vector2(0.03f, 0.71f), new Vector2(0.97f, 0.875f),
                evolved ? new Color(0.06f, 0.16f, 0.32f, 0.96f) : new Color(0.18f, 0.10f, 0.06f, 0.96f));
            string lockNotice = evolved
                ? $"Cấp độ: <color=#66FF88>Lv.{lv}/{maxLv}</color>   |   Đột phá: <color=#FF88EE>{st}/{maxSt} ★</color>   |   Thân mật: <color=#FF99BB>Lv.{PokePetProgressStore.GetFriendship(p.slug)}</color>"
                : $"<color=#FF8866>🔒 CHƯA TIẾN HOÁ — Cần Tiến Hoá lên BÁ CHỦ trước mới mở khóa Thăng Cấp & Đột Phá!</color>";
            Label(info.transform,
                $"<b>{p.name}</b> — Trạng thái: <color=#FFD700>{PokePetProgressStore.GetFormLabel(fm)}</color>\n" + lockNotice,
                11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            AddStatBar("HP (SINH LỰC)", hp, 18000f, new Color(0.20f, 0.86f, 0.42f), 0.60f);
            AddStatBar("ATK (TẤN CÔNG)", atk, 18000f, new Color(0.96f, 0.34f, 0.28f), 0.49f);
            AddStatBar("DEF (PHÒNG THỦ)", def, 18000f, new Color(0.24f, 0.68f, 1.00f), 0.38f);
            AddStatBar("SPD (TỐC ĐỘ)", spd, 6000f, new Color(1.00f, 0.82f, 0.18f), 0.27f);

            // Upgrade Level + Breakthrough buttons (locked until evolved to Bá Chủ!)
            int lvCost = 2 + (lv / 20);
            int stCost = 5 + st * 3;
            string lvBtnLabel = evolved
                ? (lv >= maxLv ? $"ĐẠT GIỚI HẠN Lv.{maxLv}\n(Cần Tiến Hoá tiếp)" : $"NÂNG CẤP +5 LV\n(Tốn {lvCost} Đá EXP)")
                : "🔒 THĂNG CẤP\n(Cần Tiến Hoá trước)";
            string stBtnLabel = evolved
                ? (st >= maxSt ? $"ĐẠT GIỚI HẠN {maxSt} ★\n(Cần Tiến Hoá tiếp)" : $"ĐỘT PHÁ +1 ★\n(Tốn {stCost} Đá EXP)")
                : "🔒 ĐỘT PHÁ SAO\n(Cần Tiến Hoá trước)";

            MakeAnchoredBtn(_tabContentHost, lvBtnLabel,
                (evolved && lv < maxLv) ? new Color(0.14f, 0.52f, 0.92f) : MubiTheme.BtnSlate,
                new Vector2(0.03f, 0.12f), new Vector2(0.485f, 0.24f), 11, () =>
                {
                    if (PokePetProgressStore.TryUpgradeLevel(p.slug, out string msg))
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                        TriggerPreviewSkillVfx(0);
                        RefreshCardSub(p.slug);
                        RefreshTeamSlotBar();
                        SelectPet(_selectedIdx);
                    }
                    else MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    SetStatus(msg);
                });

            MakeAnchoredBtn(_tabContentHost, stBtnLabel,
                (evolved && st < maxSt) ? new Color(0.62f, 0.24f, 0.88f) : MubiTheme.BtnSlate,
                new Vector2(0.515f, 0.12f), new Vector2(0.97f, 0.24f), 11, () =>
                {
                    if (PokePetProgressStore.TryBreakthroughStar(p.slug, out string msg))
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                        TriggerPreviewSkillVfx(2);
                        RefreshTeamSlotBar();
                        SelectPet(_selectedIdx);
                    }
                    else MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    SetStatus(msg);
                });

            string evoCta = evolved
                ? "ĐI TỚI TAB TIẾN HOÁ (300 BÁ CHỦ → 300 CỘNG HƯỞNG → 1000 DYNAMAX) →"
                : "⚡ TIẾN HOÁ LÊN BÁ CHỦ NGAY ĐỂ MỞ KHÓA THĂNG CẤP →";
            MakeAnchoredBtn(_tabContentHost, evoCta,
                evolved ? new Color(0.92f, 0.52f, 0.08f) : MubiTheme.BtnGold,
                new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.105f), 11, () => SelectRightTab(5));
        }

        // ==================== TAB 1: THÂN MẬT ====================
        private void BuildTabFriendship()
        {
            var p = Roster[_selectedIdx];
            int fr = PokePetProgressStore.GetFriendship(p.slug);
            AddTabHeader("TAB 2: THÂN MẬT ĐỒNG HÀNH", $"Quả Berry: {PokePetProgressStore.Berries}");

            var card = Box(_tabContentHost, new Vector2(0.03f, 0.56f), new Vector2(0.97f, 0.87f), new Color(0.16f, 0.08f, 0.24f, 0.96f));
            Label(card.transform,
                $"<size=18><color=#FF77AA>♥ THÂN MẬT CẤP {fr} / 50</color></size>\n\n" +
                $"• Cộng vĩnh viễn <color=#66FF88>+{fr * 2}% HP</color> & <color=#FFD700>+{fr}% Công & Chí Mạng</color>\n" +
                $"• Khi dắt theo phụ trên map, Pet có hào quang hồng lấp lánh!",
                13, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            AddStatBar("TIẾN ĐỘ THÂN MẬT", fr, 50f, new Color(1f, 0.40f, 0.68f), 0.43f);

            MakeAnchoredBtn(_tabContentHost, "TẶNG 1 BERRY (+1 CẤP)\nTốn 1 Berry", new Color(0.86f, 0.30f, 0.56f),
                new Vector2(0.03f, 0.24f), new Vector2(0.485f, 0.38f), 12, () =>
                {
                    if (PokePetProgressStore.TryFeedFriendship(p.slug, 1, out string msg))
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                        TriggerPreviewSkillVfx(0);
                        SelectPet(_selectedIdx);
                    }
                    SetStatus(msg);
                });

            MakeAnchoredBtn(_tabContentHost, "TẶNG 5 BERRY (+5 CẤP)\nTốn 5 Berry", new Color(0.95f, 0.46f, 0.18f),
                new Vector2(0.515f, 0.24f), new Vector2(0.97f, 0.38f), 12, () =>
                {
                    if (PokePetProgressStore.TryFeedFriendship(p.slug, 5, out string msg))
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                        TriggerPreviewSkillVfx(2);
                        SelectPet(_selectedIdx);
                    }
                    SetStatus(msg);
                });
        }

        // ==================== TAB 2: KỸ NĂNG & HIỆU ỨNG 3D ====================
        private void BuildTabSkills3D()
        {
            var p = Roster[_selectedIdx];
            var kit = PokeMonPetSkillsDB.Get(PokePetProgressStore.ResolveSkillKey(p.slug));
            AddTabHeader("TAB 3: 4 KỸ NĂNG & HIỆU ỨNG 3D", $"Sách Kỹ Năng: {PokePetProgressStore.SkillBooks}");

            Color[] sCols = {
                new Color(0.12f, 0.38f, 0.68f),
                new Color(0.14f, 0.52f, 0.42f),
                new Color(0.46f, 0.24f, 0.68f),
                new Color(0.86f, 0.42f, 0.08f)
            };

            for (int i = 0; i < 4; i++)
            {
                int skIdx = i;
                var sk = kit.skills[i];
                int skLv = PokePetProgressStore.GetSkillLevel(p.slug, i);
                int cost = 1 + (skLv / 4);
                float y1 = 0.875f - i * 0.21f;
                float y0 = y1 - 0.19f;

                var row = Box(_tabContentHost, new Vector2(0.03f, y0), new Vector2(0.97f, y1), new Color(0.06f, 0.16f, 0.32f, 0.96f));
                var strip = Box(row.transform, new Vector2(0f, 0f), new Vector2(0.02f, 1f), sCols[i]);
                strip.GetComponent<Image>().raycastTarget = false;

                string tag = sk.isUltimate ? "[NỘ 100%]" : (sk.isAoE ? "[AoE]" : $"[Chiêu {i + 1}]");
                var txt = Label(row.transform,
                    $"<color=#FFD700>{tag} {sk.name}</color>  <color=#66FF88>Lv.{skLv}/20</color>\n" +
                    $"<color=#99DDFF>Hệ {sk.element} • Sát thương {Mathf.RoundToInt(sk.dmgMult * (1f + (skLv - 1) * 0.08f) * 100)}%</color>\n" +
                    $"<color=#DDEEFF>{sk.effectNote}</color>",
                    10, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(txt.rectTransform, new Vector2(0.04f, 0.04f), new Vector2(0.60f, 0.96f));

                MakeAnchoredBtn(row.transform, "THỬ 3D", sCols[i], new Vector2(0.61f, 0.14f), new Vector2(0.79f, 0.86f), 11, () =>
                {
                    TriggerPreviewSkillVfx(skIdx);
                    SetStatus($"Đang trình diễn kỹ năng 3D: {sk.name} (Hệ {sk.element})!");
                });

                MakeAnchoredBtn(row.transform, $"NÂNG\n({cost} Sách)", new Color(0.16f, 0.58f, 0.34f), new Vector2(0.805f, 0.14f), new Vector2(0.985f, 0.86f), 10, () =>
                {
                    if (PokePetProgressStore.TryUpgradeSkill(p.slug, skIdx, out string msg))
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                        TriggerPreviewSkillVfx(skIdx);
                        SelectRightTab(2);
                    }
                    SetStatus(msg);
                });
            }
        }

        // ==================== TAB 3: TRANG BỊ PET (6 Ô) ====================
        private void BuildTabPetGear()
        {
            var p = Roster[_selectedIdx];
            AddTabHeader("TAB 4: TRANG BỊ RIÊNG CHO PET (6 Ô)", $"Đá Cường Hoá: {PokePetProgressStore.GearStones}");

            for (int g = 0; g < 6; g++)
            {
                int slot = g;
                int gLv = PokePetProgressStore.GetPetGearLevel(p.slug, g);
                int cost = 2 + gLv;
                int col = g % 2;
                int row = g / 2;
                float x0 = col == 0 ? 0.03f : 0.51f;
                float x1 = col == 0 ? 0.49f : 0.97f;
                float y1 = 0.87f - row * 0.275f;
                float y0 = y1 - 0.25f;

                var card = Box(_tabContentHost, new Vector2(x0, y0), new Vector2(x1, y1), new Color(0.06f, 0.17f, 0.34f, 0.96f));
                var ico = new GameObject("GIco", typeof(RectTransform), typeof(RawImage));
                ico.transform.SetParent(card.transform, false);
                var ri = ico.GetComponent<RawImage>();
                ri.texture = PokeUiIconHelper.GetIconTexture("Pokedex/BagIcons/item_0" + (g + 1), "equip", p.tierColor);
                ri.raycastTarget = false;
                SetAnchor(ri.rectTransform, new Vector2(0.04f, 0.38f), new Vector2(0.32f, 0.92f));

                var lbl = Label(card.transform,
                    $"<b>{PokePetProgressStore.PetGearSlotNames[g]}</b>\n" +
                    (gLv > 0 ? $"<color=#66FF88>Đã mặc +{gLv}</color>\n<color=#FFD700>+{gLv * 35} HP | +{gLv * 24} ATK</color>" : "<color=#FFAA66>Chưa kích hoạt</color>"),
                    10, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(lbl.rectTransform, new Vector2(0.35f, 0.36f), new Vector2(0.97f, 0.94f));

                MakeAnchoredBtn(card.transform, gLv == 0 ? $"TRANG BỊ ({cost} Đá)" : $"CƯỜNG HOÁ +{gLv + 1} ({cost} Đá)",
                    gLv == 0 ? new Color(0.14f, 0.52f, 0.88f) : new Color(0.88f, 0.48f, 0.10f),
                    new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.33f), 10, () =>
                    {
                        if (PokePetProgressStore.TryUpgradePetGear(p.slug, slot, out string msg))
                        {
                            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                            SelectRightTab(3);
                        }
                        SetStatus(msg);
                    });
            }
        }

        // ==================== TAB 4: HUẤN LUYỆN (EV 0..100) ====================
        private void BuildTabTrainingEV()
        {
            var p = Roster[_selectedIdx];
            AddTabHeader("TAB 5: HUẤN LUYỆN CHỈ SỐ (EV)", $"Viên Huấn Luyện: {PokePetProgressStore.TrainPills}");

            Color[] cols = {
                new Color(0.20f, 0.86f, 0.42f),
                new Color(0.96f, 0.34f, 0.28f),
                new Color(0.24f, 0.68f, 1.00f),
                new Color(1.00f, 0.82f, 0.18f)
            };

            for (int s = 0; s < 4; s++)
            {
                int statIdx = s;
                int ev = PokePetProgressStore.GetTrainEv(p.slug, s);
                float y1 = 0.86f - s * 0.205f;
                float y0 = y1 - 0.18f;

                var card = Box(_tabContentHost, new Vector2(0.03f, y0), new Vector2(0.97f, y1), new Color(0.06f, 0.16f, 0.32f, 0.96f));
                var t = Label(card.transform, $"{PokePetProgressStore.TrainStatNames[s]}: <color=#FFD700>{ev}/100</color>", 12, FontStyle.Bold, Color.white, TextAnchor.UpperLeft);
                SetAnchor(t.rectTransform, new Vector2(0.04f, 0.52f), new Vector2(0.68f, 0.92f));

                var bg = Box(card.transform, new Vector2(0.04f, 0.14f), new Vector2(0.68f, 0.44f), new Color(0.02f, 0.06f, 0.14f, 1f));
                var fill = Box(bg.transform, Vector2.zero, new Vector2(Mathf.Clamp01(ev / 100f), 1f), cols[s]);
                fill.GetComponent<Image>().raycastTarget = false;

                MakeAnchoredBtn(card.transform, "HUẤN LUYỆN\n(+10 | 2 Viên)", cols[s] * 0.78f,
                    new Vector2(0.71f, 0.12f), new Vector2(0.97f, 0.88f), 10, () =>
                    {
                        if (PokePetProgressStore.TryTrainStat(p.slug, statIdx, out string msg))
                        {
                            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
                            SelectRightTab(4);
                        }
                        SetStatus(msg);
                    });
            }
        }

        // ==================== TAB 5: TIẾN HOÁ (300 BÁ CHỦ -> 300 CỘNG HƯỞNG -> 1000 DYNAMAX) ====================
        private void BuildTabEvolutionStrict()
        {
            var p = Roster[_selectedIdx];
            int curForm = PokePetProgressStore.GetForm(p.slug);
            AddTabHeader("TAB 6: TIẾN HOÁ POKÉMON 3D (ĐIỀU KIỆN CHUẨN)",
                $"Bá Chủ: {PokePetProgressStore.ShardsBaChu}  |  Cộng Hưởng: {PokePetProgressStore.ShardsCongHuong}  |  Dynamax: {PokePetProgressStore.ShardsDynamax}");

            // Current form status banner
            var curBox = Box(_tabContentHost, new Vector2(0.03f, 0.79f), new Vector2(0.97f, 0.88f), new Color(0.07f, 0.20f, 0.38f, 1f));
            Label(curBox.transform,
                $"Hình thái hiện tại: <color=#FFD700>{PokePetProgressStore.GetFormLabel(curForm)}</color>  " +
                $"(Thường → Bá Chủ [{PokePetProgressStore.ReqBaChuLive}] → Cộng Hưởng [{PokePetProgressStore.ReqCongHuongLive}] → Cực Đại [{PokePetProgressStore.ReqDynamaxLive}])",
                11, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

            string[] titles = {
                $"BẬC 1: TIẾN HOÁ BÁ CHỦ ({PokePetProgressStore.ReqBaChuLive} Mảnh Bá Chủ)",
                $"BẬC 2: TIẾN HOÁ CỘNG HƯỞNG (Đã Bá Chủ + {PokePetProgressStore.ReqCongHuongLive} Mảnh CH)",
                $"BẬC 3: TIẾN HOÁ CỰC ĐẠI DYNAMAX (Đã CH + {PokePetProgressStore.ReqDynamaxLive} Mảnh Dynamax)"
            };
            Color[] accents = {
                new Color(1.00f, 0.62f, 0.12f),
                new Color(0.86f, 0.24f, 0.96f),
                new Color(1.00f, 0.22f, 0.34f)
            };

            for (int stg = 1; stg <= 3; stg++)
            {
                int targetStage = stg;
                var req = PokePetProgressStore.EvaluateEvolution(p.slug, targetStage);
                float y1 = 0.77f - (stg - 1) * 0.25f;
                float y0 = y1 - 0.23f;

                var card = Box(_tabContentHost, new Vector2(0.03f, y0), new Vector2(0.97f, y1), new Color(0.05f, 0.14f, 0.28f, 0.98f));
                Box(card.transform, new Vector2(0f, 0f), new Vector2(0.02f, 1f), accents[stg - 1]);

                var hd = Label(card.transform, titles[stg - 1], 11, FontStyle.Bold, accents[stg - 1], TextAnchor.UpperLeft);
                SetAnchor(hd.rectTransform, new Vector2(0.04f, 0.64f), new Vector2(0.68f, 0.94f));

                var cond = Label(card.transform, req.summaryRichText, 11, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
                SetAnchor(cond.rectTransform, new Vector2(0.04f, 0.08f), new Vector2(0.68f, 0.66f));

                string btnLbl = req.isMaxForm ? "ĐÃ ĐẠT ✓" : (req.canEvolve ? "TIẾN HOÁ NGAY!" : "CHƯA ĐỦ ĐK");
                Color btnCol = req.isMaxForm ? new Color(0.16f, 0.56f, 0.32f) : (req.canEvolve ? accents[stg - 1] : new Color(0.28f, 0.32f, 0.40f));
                MakeAnchoredBtn(card.transform, btnLbl, btnCol, new Vector2(0.70f, 0.16f), new Vector2(0.97f, 0.84f), 11, () =>
                {
                    if (PokePetProgressStore.TryEvolveToStage(p.slug, targetStage, out string msg))
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                        TriggerPreviewSkillVfx(3);
                        RefreshTeamSlotBar();
                        SelectPet(_selectedIdx);
                    }
                    else
                    {
                        MubiMusicManager.Instance?.PlaySFX("sfx_click");
                    }
                    SetStatus(msg);
                });
            }
        }

        // ==================== TAB 6: GEN (IV B -> A -> S -> SS -> SSS) ====================
        private void BuildTabGeneAwakening()
        {
            var p = Roster[_selectedIdx];
            AddTabHeader("TAB 7: THỨC TỈNH GEN (B → A → S → SS → SSS)", $"Tinh Chất Gen DNA: {PokePetProgressStore.GeneDna}");

            Color[] rankCols = {
                new Color(0.65f, 0.72f, 0.82f),
                new Color(0.28f, 0.82f, 0.48f),
                new Color(0.24f, 0.72f, 1.00f),
                new Color(0.84f, 0.36f, 1.00f),
                new Color(1.00f, 0.84f, 0.18f)
            };

            for (int g = 0; g < 4; g++)
            {
                int gIdx = g;
                int rank = PokePetProgressStore.GetGeneRank(p.slug, g);
                int cost = 3 + rank * 3;
                float y1 = 0.86f - g * 0.205f;
                float y0 = y1 - 0.18f;

                var card = Box(_tabContentHost, new Vector2(0.03f, y0), new Vector2(0.97f, y1), new Color(0.06f, 0.15f, 0.30f, 0.96f));
                var t = Label(card.transform,
                    $"<b>{PokePetProgressStore.GeneNames[g]}</b>\n" +
                    $"Phẩm chất: <color=#FFD700>{PokePetProgressStore.GeneGrades[rank]}</color>  (+{rank * 10}% chỉ số gốc)",
                    12, FontStyle.Bold, rankCols[rank], TextAnchor.MiddleLeft);
                SetAnchor(t.rectTransform, new Vector2(0.04f, 0.08f), new Vector2(0.68f, 0.92f));

                MakeAnchoredBtn(card.transform, rank >= 4 ? "TỐI THƯỢNG SSS" : $"THỨC TỈNH\n({cost} DNA)",
                    rank >= 4 ? new Color(0.16f, 0.56f, 0.32f) : new Color(0.58f, 0.24f, 0.86f),
                    new Vector2(0.70f, 0.14f), new Vector2(0.97f, 0.86f), 10, () =>
                    {
                        if (PokePetProgressStore.TryAwakenGene(p.slug, gIdx, out string msg))
                        {
                            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
                            TriggerPreviewSkillVfx(2);
                            SelectRightTab(6);
                        }
                        SetStatus(msg);
                    });
            }
        }

        // ==================== ACTIONS & HELPERS ====================
        private void TriggerPreviewSkillVfx(int skillIdx)
        {
            var p = Roster[_selectedIdx];
            var kit = PokeMonPetSkillsDB.Get(PokePetProgressStore.ResolveSkillKey(p.slug));
            var sk = kit.skills[Mathf.Clamp(skillIdx, 0, 3)];

            MubiMusicManager.Instance?.PlaySFX(sk.isUltimate ? "sfx_evolve" : "sfx_skill_0" + (skillIdx + 1));
            MubiSkillVFXManager.Instance?.PlaySkillBurst(p.slug + "_" + skillIdx, new Vector2(0.43f, 0.54f), kit.themeColor);

            // Real 3D Skill VFX directly on the 3D PokéDex Stage!
            if (_stage3D != null && _stage3D.StageRoot != null)
            {
                PokeSkillVfx3DRuntime.Ensure().SpawnSkill3D(
                    _stage3D.StageRoot,
                    new Vector3(0f, 0.4f, 0.3f),
                    new Vector3(0f, 0.6f, -0.5f),
                    sk.element,
                    kit.themeColor,
                    skillIdx,
                    sk.isUltimate,
                    _stage3D.StageRoot.gameObject.layer,
                    1.0f);
            }
        }

        private void OnSlotPetIntoTeam()
        {
            var p = Roster[_selectedIdx];
            if (!PokePetProgressStore.IsOwned(p.slug))
            {
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                SetStatus($"🔒 Chưa sở hữu {p.name}! Hãy vào Quay Trứng (Gacha) hoặc Săn Boss để mở khóa trước!");
                return;
            }
            PokePetProgressStore.SetTeamSlotRosterIndex(_activeTeamSlot, _selectedIdx);
            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            RefreshTeamSlotBar();
            SetStatus($"Đã bỏ {p.name} vào Ô ĐỘI {_activeTeamSlot + 1}! Sẵn sàng vào Chiến Trường 3v3!");
        }

        private void OnToggleCompanionFollow()
        {
            var p = Roster[_selectedIdx];
            if (!PokePetProgressStore.IsOwned(p.slug))
            {
                MubiMusicManager.Instance?.PlaySFX("sfx_click");
                SetStatus($"🔒 Chưa sở hữu {p.name}! Không thể dắt theo — hãy Quay Trứng mở khóa trước!");
                return;
            }
            bool isSame = (PokePetProgressStore.ActiveCompanionRosterIndex == _selectedIdx);
            if (isSame && PokePetProgressStore.IsCompanionFollowing)
            {
                PokePetProgressStore.IsCompanionFollowing = false;
                SetStatus($"Đã thu hồi {p.name} khỏi chế độ đi theo 3D.");
            }
            else
            {
                PokePetProgressStore.ActiveCompanionRosterIndex = _selectedIdx;
                PokePetProgressStore.IsCompanionFollowing = true;
                SetStatus($"Đã cho {p.name} DẮT THEO 3D đi cùng nhân vật trên bản đồ!");
            }
            MubiMusicManager.Instance?.PlaySFX("sfx_claim");
            RefreshCompanionButton();
        }

        private void RefreshCompanionButton()
        {
            if (_companionBtnBg == null || _companionBtnText == null) return;
            var p = Roster[_selectedIdx];
            if (!PokePetProgressStore.IsOwned(p.slug))
            {
                _companionBtnBg.color = MubiTheme.BtnSlate;
                _companionBtnText.text = "🔒 CHƯA SỞ HỮU";
                return;
            }
            bool activeThis = PokePetProgressStore.IsCompanionFollowing && PokePetProgressStore.ActiveCompanionRosterIndex == _selectedIdx;
            _companionBtnBg.color = activeThis ? MubiTheme.BtnEmerald : MubiTheme.BtnSapphire;
            _companionBtnText.text = activeThis ? "ĐANG THEO 3D ✓" : "DẮT THEO 3D";
        }

        private void RefreshTeamSlotBar()
        {
            for (int s = 0; s < 3; s++)
            {
                int rIdx = PokePetProgressStore.GetTeamSlotRosterIndex(s, Roster.Length);
                var p = Roster[Mathf.Clamp(rIdx, 0, Roster.Length - 1)];
                if (_teamSlotIcons[s] != null) _teamSlotIcons[s].texture = LoadPetPortrait(p);
                if (_teamSlotTexts[s] != null)
                    _teamSlotTexts[s].text = $"Ô {s + 1}: {p.name}\n<color=#FFD700>Lv.{PokePetProgressStore.GetLevel(p.slug)} {PokePetProgressStore.GetStars(p.slug)}★</color>";
                if (_teamSlotBgs[s] != null)
                    _teamSlotBgs[s].color = (s == _activeTeamSlot) ? MubiTheme.BtnSapphire : MubiTheme.BtnSlate;
            }
        }

        private void RefreshCardSub(string slug)
        {
            for (int i = 0; i < Roster.Length && i < _cardSubTexts.Count; i++)
                if (Roster[i].slug == slug)
                    _cardSubTexts[i].text = PokePetProgressStore.IsOwned(slug) ? ("Lv." + PokePetProgressStore.GetLevel(slug)) : "🔒 Chưa có";
        }

        private void SetStatus(string msg)
        {
            if (_statusBannerText != null) _statusBannerText.text = msg;
        }

        private void AddTabHeader(string title, string rightRes)
        {
            var hdr = Box(_tabContentHost, new Vector2(0.02f, 0.90f), new Vector2(0.98f, 0.985f), MubiTheme.HeaderBg);
            var t = Label(hdr.transform, title, 12, FontStyle.Bold, MubiTheme.Gold, TextAnchor.UpperLeft);
            SetAnchor(t.rectTransform, new Vector2(0.03f, 0.48f), new Vector2(0.97f, 0.96f));
            var r = Label(hdr.transform, rightRes, 10, FontStyle.Bold, MubiTheme.Cyan, TextAnchor.LowerLeft);
            SetAnchor(r.rectTransform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.50f));
        }

        private void AddStatBar(string label, int val, float maxRef, Color col, float yBottom)
        {
            var row = Box(_tabContentHost, new Vector2(0.03f, yBottom), new Vector2(0.97f, yBottom + 0.095f), MubiTheme.CardBg);
            var l = Label(row.transform, label, 10, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
            SetAnchor(l.rectTransform, new Vector2(0.03f, 0.48f), new Vector2(0.60f, 0.96f));
            var v = Label(row.transform, val.ToString("N0"), 11, FontStyle.Bold, col, TextAnchor.MiddleRight);
            SetAnchor(v.rectTransform, new Vector2(0.60f, 0.48f), new Vector2(0.97f, 0.96f));

            var bg = Box(row.transform, new Vector2(0.03f, 0.12f), new Vector2(0.97f, 0.42f), new Color(0.02f, 0.05f, 0.12f, 1f));
            var fill = Box(bg.transform, Vector2.zero, new Vector2(Mathf.Clamp01(val / maxRef), 1f), col);
            fill.GetComponent<Image>().raycastTarget = false;
        }

        private static GameObject MakeBtn(Transform parent, string label, Color bg, int sz, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject("Btn", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = MubiTheme.GlossySprite;
            img.type = Image.Type.Sliced;
            img.color = bg;
            Label(go.transform, label, sz, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            go.GetComponent<Button>().onClick.AddListener(onClick);
            return go;
        }

        private static GameObject MakeAnchoredBtn(Transform parent, string label, Color bg, Vector2 aMin, Vector2 aMax, int sz, UnityEngine.Events.UnityAction onClick)
        {
            var go = MakeBtn(parent, label, bg, sz, onClick);
            SetAnchor(go.GetComponent<RectTransform>(), aMin, aMax);
            return go;
        }

        private static GameObject Box(Transform parent, Vector2 aMin, Vector2 aMax, Color bg)
        {
            var go = new GameObject("Box", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = MubiTheme.RoundedSprite;
            img.type = Image.Type.Sliced;
            img.color = bg;
            SetAnchor(go.GetComponent<RectTransform>(), aMin, aMax);
            return go;
        }

        private static Text Label(Transform parent, string text, int sz, FontStyle st, Color col, TextAnchor align)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = text; t.fontSize = sz; t.fontStyle = st; t.color = col; t.alignment = align;
            t.supportRichText = true; t.raycastTarget = false;
            Stretch(t.rectTransform);
            return t;
        }

        private static void SetAnchor(RectTransform rt, Vector2 aMin, Vector2 aMax)
        {
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rt) => SetAnchor(rt, Vector2.zero, Vector2.one);

        private class StageDragRotator : MonoBehaviour, IDragHandler
        {
            public Action<float> onDragX;
            public void OnDrag(PointerEventData eventData) => onDragX?.Invoke(eventData.delta.x);
        }
    }
}
