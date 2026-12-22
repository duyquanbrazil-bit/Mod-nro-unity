using System;
using System.Collections.Generic;
using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// Replaces ALL legacy Dragon Ball skills for the main character with Pokémon-themed skills:
    /// - Class 0 (Hệ Thủy / Tiên — Ash-Greninja style)
    /// - Class 1 (Hệ Thảo / Hỗ Trợ — Sceptile style)
    /// - Class 2 (Hệ Hỏa / Chiến — Blaziken style)
    /// Keeps exact NRO skill template IDs & server packet compatibility so gameplay works 100%.
    /// </summary>
    public static class PokeMonTrainerSkills
    {
        private static readonly Dictionary<string, string> RenameMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Base melee & ranged
            { "Chiêu đấm Dragon", "Thủy Trảm Cận Chiến" },
            { "Chiêu Kamejoko", "Phi Tiêu Nước Khổng Lồ" },
            { "Thái Dương Hạ San", "Hào Quang Nhật Thực" },
            { "Quả cầu kênh khi", "Cầu Sáng Thế Arceus" },
            { "Kaioken", "Tăng Tốc Quang Điện" },

            // Class 1 (Namek -> Grass / Support)
            { "Chiêu đấm Demon", "Lưỡi Lá Sắc Bén" },
            { "Chiêu Masenko", "Bão Lá Sceptile" },
            { "Trị thương", "Hồi Phục Tự Nhiên" },
            { "Makankosappo", "Quang Pháo Mặt Trời" },
            { "Đẻ trứng", "Triệu Hồi Đệ Tử Mega" },
            { "Liên hoàn", "Song Trảm Hệ Thảo" },

            // Class 2 (Saiyan -> Fire / Fighter)
            { "Chiêu đấm Galick", "Hỏa Quyền Blaziken" },
            { "Chiêu Antomic", "Cầu Lửa Hủy Diệt" },
            { "Tái tạo năng lượng", "Phục Hồi Max" },
            { "Biến hình", "Hóa Hình Thái Bá Chủ" },
            { "Tự phát nổ", "Bộc Phá Ultra Necrozma" },

            // Shared / Special
            { "Khiên năng lượng", "Khiên Thần Zamazenta" },
            { "Dịch chuyển tức thời", "Dịch Chuyển Hoopa" },
            { "Thôi miên", "Ánh Nhìn Siêu Linh" },
            { "Trói", "Trói Buộc Hư Không" },
            { "Huýt sáo", "Gầm Vang Long Chúa" },
            { "Socola", "Nguyền Rủa Bóng Tối" },
            { "Mafuba", "Phong Ấn Pokéball" },
            { "Super Kamejoko", "Siêu Phi Tiêu Ash-Greninja" },
            { "Liên hoàn chưởng", "Cự Thú Trảm Bá Chủ" },
            { "Ma phong ba", "Bão Hư Không Hoopa" },
        };

        /// <summary>
        /// Translates any legacy NRO skill name into its Pokémon Trainer equivalent.
        /// </summary>
        public static string TranslateSkillName(string original)
        {
            if (string.IsNullOrEmpty(original)) return original;
            foreach (var kv in RenameMap)
            {
                if (original.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    return original.Replace(kv.Key, kv.Value);
            }
            return original;
        }

        /// <summary>
        /// 4 Quick-Cast Main Character Pokémon Skills shown on the modern bottom-right HUD.
        /// </summary>
        public static readonly (string label, string key, Color col)[] MainQuickSkills = {
            ("PHI TIÊU\nNƯỚC",    "greninja_shuriken", new Color(0.20f, 0.78f, 1.00f)),
            ("HỎA QUYỀN\nBLAZIKEN", "blaziken_kick",   new Color(1.00f, 0.42f, 0.20f)),
            ("BÃO LÁ\nSCEPTILE",  "sceptile_storm",    new Color(0.22f, 0.88f, 0.46f)),
            ("CẦU SÁNG\nTHẾ",     "arceus_sphere",     new Color(1.00f, 0.86f, 0.24f)),
        };
    }
}
