using System;
using System.Collections.Generic;
using UnityEngine;

namespace MubiPokemonUI
{
    [Serializable]
    public class PetSkillDef
    {
        public string name;
        public string element;
        public float dmgMult;
        public bool isAoE;
        public bool isUltimate;
        public string effectNote;
    }

    [Serializable]
    public class PetSkillKit
    {
        public string petId;
        public string displayName;
        public string role;
        public Color themeColor;
        public PetSkillDef[] skills; // Always 4: [0] Normal, [1] Elemental, [2] AoE, [3] Ultimate (100% Rage)
    }

    /// <summary>
    /// Complete individual 4-skill kit database for ALL 16 locked MUBI Pokémon Pets.
    /// Shared across PokeArena25DController (3v3 battles) and Pet 3D inspection.
    /// </summary>
    public static class PokeMonPetSkillsDB
    {
        private static Dictionary<string, PetSkillKit> _map;

        public static readonly PetSkillKit[] AllKits = new PetSkillKit[]
        {
            Kit("arceus_sang_the", "Arceus Sáng Thế", "Sáng Thế / Toàn Diện", new Color(1f, 0.90f, 0.30f),
                S("Quang Tiễn", "Light", 1.00f, false, false, "+30 Nộ"),
                S("Thiên Giới Trảm", "Light", 1.40f, false, false, "Xuyên 25% Giáp"),
                S("Ánh Sáng Sáng Thế", "Light", 1.00f, true, false, "Hồi 10% HP đội"),
                S("PHÁN QUYẾT SÁNG THẾ", "Light", 2.35f, true, true, "Bỏ qua kháng tính")),

            Kit("zacian", "Vua Kiếm Zacian", "Tiên / Thép • Sát Thương", new Color(0.25f, 0.85f, 1f),
                S("Kiếm Khí", "Fairy", 1.00f, false, false, "+30 Nộ"),
                S("Thánh Kiếm Xuyên Giáp", "Steel", 1.50f, false, false, "+30% Chí mạng"),
                S("Bão Kiếm Vua Tiên", "Fairy/Steel", 1.00f, true, false, "Phá lá chắn"),
                S("CỰ THÚ TRẢM BÁ CHỦ", "Steel", 2.45f, false, true, "Gấp đôi lên Boss/Dynamax")),

            Kit("zamazenta", "Vua Khiên Zamazenta", "Giác Đấu / Thép • Đỡ Đòn", new Color(1f, 0.35f, 0.45f),
                S("Húc Khiên", "Fighting", 0.95f, false, false, "+35 Nộ"),
                S("Thiết Bích Hộ Thân", "Steel", 1.25f, false, false, "+40% Thủ 2 lượt"),
                S("Chấn Động Chiến Thần", "Fighting/Steel", 0.95f, true, false, "Giảm 20% Công địch"),
                S("CỰ THÚ ĐẠN BÁ CHỦ", "Steel", 2.15f, true, true, "Tạo khiên 25% HP đội")),

            Kit("hoopa", "Hoopa Giải Phóng", "Siêu Linh / Bóng Tối • Khống Chế", new Color(0.84f, 0.34f, 1f),
                S("Vòng Hư Không", "Psychic", 1.00f, false, false, "+30 Nộ"),
                S("Ảo Ảnh Hỗn Loạn", "Dark", 1.40f, false, false, "Xoá buff mục tiêu"),
                S("Cơn Bão Không Gian", "Psychic/Dark", 1.00f, true, false, "Hút 15 Nộ địch"),
                S("DỊ GIỚI CUỒNG NỘ", "Dark", 2.30f, true, true, "Xuyên miễn nhiễm")),

            Kit("dialga", "Dialga Thời Gian", "Thép / Rồng • Kiểm Soát", new Color(0.32f, 0.68f, 1f),
                S("Long Móng", "Dragon", 1.00f, false, false, "+30 Nộ"),
                S("Pháo Thép Quang", "Steel", 1.45f, false, false, "Giảm 20% Tốc địch"),
                S("Vòng Xoáy Thời Gian", "Dragon/Steel", 0.95f, true, false, "Trì hoãn lượt địch"),
                S("TIẾNG GẦM THỜI GIAN", "Dragon", 2.40f, true, true, "Sát thương chuẩn cực đại")),

            Kit("palkia", "Palkia Không Gian", "Nước / Rồng • Bạo Kích", new Color(0.95f, 0.45f, 0.88f),
                S("Thủy Trảm", "Water", 1.00f, false, false, "+30 Nộ"),
                S("Sóng Thần Dị Giới", "Water", 1.45f, false, false, "Xuyên 20% Thủ"),
                S("Xé Rách Không Gian", "Dragon/Water", 1.00f, true, false, "Tăng 20% Chí mạng"),
                S("KHÔNG GIAN ĐOẠN LIỆT", "Dragon", 2.40f, false, true, "Chí mạng đảm bảo")),

            Kit("giratina", "Giratina Phản Thế", "Ma / Rồng • Ám Sát", new Color(0.62f, 0.35f, 0.88f),
                S("Móng Bóng Tối", "Ghost", 1.00f, false, false, "+30 Nộ"),
                S("Bóng Ma Tập Kích", "Ghost", 1.50f, false, false, "Né tránh 1 đòn"),
                S("Oán Hồn Phản Thế", "Ghost/Dragon", 0.98f, true, false, "Hút máu 20%"),
                S("PHẢN THẾ LỰC", "Ghost", 2.38f, false, true, "Phá vô địch & lá chắn")),

            Kit("lugia", "Lugia Hải Thần", "Siêu Linh / Bay • Hỗ Trợ", new Color(0.55f, 0.88f, 1f),
                S("Cánh Gió Biển", "Flying", 0.95f, false, false, "+35 Nộ"),
                S("Hải Lưu Thanh Tẩy", "Water", 1.25f, false, false, "Giải khống chế đội"),
                S("Thủy Triều Phục Hồi", "Psychic/Flying", 0.92f, true, false, "Hồi 18% HP toàn đội"),
                S("KHÍ QUYỂN THẦN THÁNH", "Flying", 2.10f, true, true, "Giảm 30% sát thương nhận")),

            Kit("raikou", "Raikou Lôi Thú", "Điện • Tốc Độ", new Color(1f, 0.84f, 0.22f),
                S("Nanh Sấm", "Electric", 1.00f, false, false, "+30 Nộ"),
                S("Tia Chớp Liên Hoàn", "Electric", 1.38f, false, false, "Tăng 15% Tốc"),
                S("Bão Sét Hoàng Kim", "Electric", 0.96f, true, false, "30% gây Tê liệt"),
                S("LÔI THẦN GIÁNG THẾ", "Electric", 2.28f, true, true, "Sát thương điện cực đại")),

            Kit("zeraora", "Zeraora Điện Quang", "Điện • Sát Thủ", new Color(1f, 0.90f, 0.28f),
                S("Trảo Quang Tốc", "Electric", 1.05f, false, false, "+30 Nộ"),
                S("Cú Đấm Huyết Điện", "Electric", 1.48f, false, false, "Ưu tiên đánh trước"),
                S("Sấm Chớp Plasma", "Electric", 1.00f, true, false, "Giật nảy 3 mục tiêu"),
                S("PLASMA FISTS", "Electric", 2.42f, false, true, "Bộc phá đơn mục tiêu")),

            Kit("tapu_koko", "Tapu Koko Hộ Thần", "Điện / Tiên • Buffer", new Color(1f, 0.72f, 0.22f),
                S("Tia Điện Tiên", "Fairy", 1.00f, false, false, "+30 Nộ"),
                S("Điện Trường Kích Hoạt", "Electric", 1.32f, false, false, "+20% Công hệ Điện"),
                S("Thiên Nhiên Nổi Giận", "Fairy/Electric", 0.98f, true, false, "Đánh mất 25% HP hiện tại"),
                S("GUARDIAN OF ALOLA", "Fairy", 2.22f, true, true, "Khế ước hộ thần")),

            Kit("ultra_sun_necro", "Ultra Sun Necrozma", "Siêu Linh / Thép • Bộc Phá", new Color(1f, 0.62f, 0.18f),
                S("Nanh Mặt Trời", "Psychic", 1.00f, false, false, "+30 Nộ"),
                S("Thái Dương Xuyên Phá", "Steel", 1.48f, false, false, "Bỏ qua bị động địch"),
                S("Hào Quang Nhật Thực", "Psychic/Steel", 1.02f, true, false, "Thiêu đốt 2 lượt"),
                S("SUNSTEEL STRIKE", "Steel", 2.44f, false, true, "Xuyên mọi lá chắn")),

            Kit("ultra_moon_necro", "Ultra Moon Necrozma", "Siêu Linh / Ma • Sát Phép", new Color(0.38f, 0.58f, 1f),
                S("Cánh Trăng Khuyết", "Ghost", 1.00f, false, false, "+30 Nộ"),
                S("Nguyệt Thực Chước", "Ghost", 1.46f, false, false, "Bỏ qua kháng phép"),
                S("Bão Đêm Vô Tận", "Psychic/Ghost", 1.00f, true, false, "Giảm 25% Thủ phép địch"),
                S("MOONGEIST BEAM", "Ghost", 2.42f, true, true, "Chùm sáng bóng đêm")),

            Kit("ultra_necrozma", "Ultra Necrozma", "Siêu Linh / Rồng • Thần Quang", new Color(1f, 0.94f, 0.42f),
                S("Lăng Kính Quang", "Psychic", 1.05f, false, false, "+35 Nộ"),
                S("Quang Tử Pháo", "Dragon", 1.52f, false, false, "Xuyên 30% Giáp"),
                S("Thiêu Đốt Bầu Trời", "Psychic/Dragon", 1.05f, true, false, "Bùng sáng +20% Công"),
                S("ÁNH SÁNG THIÊU ĐỐT", "Psychic", 2.55f, true, true, "Tuyệt kỹ tối thượng")),

            Kit("unova_kyurem", "Unova Kyurem", "Rồng / Băng • Hợp Nhất", new Color(0.30f, 0.92f, 0.98f),
                S("Long Băng Trảm", "Ice", 1.00f, false, false, "+30 Nộ"),
                S("Hơi Thở Băng Lửa", "Dragon/Ice", 1.48f, false, false, "40% gây Đóng băng"),
                S("Bão Tuyết Nguyên Thủy", "Ice", 1.02f, true, false, "Giảm 25% Tốc địch"),
                S("LONG CHÚA HỢP NHẤT", "Dragon/Ice", 2.48f, true, true, "Bùng nổ Băng + Lửa")),

            Kit("black_kyurem", "Black Kyurem", "Rồng / Băng • Bạo Lực", new Color(0.38f, 0.72f, 0.98f),
                S("Vuốt Sét Băng", "Ice", 1.00f, false, false, "+30 Nộ"),
                S("Tia Sét Đông Cứng", "Electric/Ice", 1.50f, false, false, "25% Đóng băng + Tê liệt"),
                S("Chấn Động Cực Hàn", "Ice/Dragon", 1.00f, true, false, "Phá 20% Giáp địch"),
                S("FREEZE SHOCK", "Ice", 2.44f, false, true, "Đóng băng mục tiêu 1 lượt")),
        };

        private static PetSkillKit Kit(string id, string name, string role, Color col, params PetSkillDef[] sk)
            => new PetSkillKit { petId = id, displayName = name, role = role, themeColor = col, skills = sk };

        private static PetSkillDef S(string name, string elem, float mult, bool aoe, bool ult, string note)
            => new PetSkillDef { name = name, element = elem, dmgMult = mult, isAoE = aoe, isUltimate = ult, effectNote = note };

        public static PetSkillKit Get(string petId)
        {
            if (_map == null)
            {
                _map = new Dictionary<string, PetSkillKit>();
                foreach (var k in AllKits) _map[k.petId] = k;
            }
            if (!string.IsNullOrEmpty(petId) && _map.TryGetValue(petId, out var found)) return found;
            return AllKits[0];
        }
    }
}
