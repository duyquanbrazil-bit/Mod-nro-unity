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
    /// Complete individual 4-skill kit database for ALL 48 MUBI + Google Drive 3D Pokémon Pets.
    /// Shared across DragonHeraPetUI (PokéDex 3D), PokeArena25DController (3v3 battles),
    /// PokeSkillVfx3DRuntime (3D elemental skill VFX), and PokeCompanionFollower (map companion assist).
    /// </summary>
    public static class PokeMonPetSkillsDB
    {
        private static Dictionary<string, PetSkillKit> _map;

        public static readonly PetSkillKit[] AllKits = new PetSkillKit[]
        {
            // === 16 ORIGINAL LOCKED LEGENDARIES ===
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
                S("Cánh Gió Biển", "Water", 0.95f, false, false, "+35 Nộ"),
                S("Hải Lưu Thanh Tẩy", "Water", 1.25f, false, false, "Giải khống chế đội"),
                S("Thủy Triều Phục Hồi", "Psychic/Water", 0.92f, true, false, "Hồi 18% HP toàn đội"),
                S("KHÍ QUYỂN THẦN THÁNH", "Water", 2.10f, true, true, "Giảm 30% sát thương nhận")),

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
                S("GUARDIAN OF ALOLA", "Electric", 2.22f, true, true, "Khế ước hộ thần")),

            Kit("ultra_sun_necro", "Dusk Mane Necrozma", "Siêu Linh / Thép • Bộc Phá", new Color(1f, 0.62f, 0.18f),
                S("Nanh Mặt Trời", "Psychic", 1.00f, false, false, "+30 Nộ"),
                S("Thái Dương Xuyên Phá", "Steel", 1.48f, false, false, "Bỏ qua bị động địch"),
                S("Hào Quang Nhật Thực", "Fire/Steel", 1.02f, true, false, "Thiêu đốt 2 lượt"),
                S("SUNSTEEL STRIKE", "Steel", 2.44f, false, true, "Xuyên mọi lá chắn")),

            Kit("ultra_moon_necro", "Dawn Wings Necrozma", "Siêu Linh / Ma • Sát Phép", new Color(0.38f, 0.58f, 1f),
                S("Cánh Trăng Khuyết", "Ghost", 1.00f, false, false, "+30 Nộ"),
                S("Nguyệt Thực Chước", "Ghost", 1.46f, false, false, "Bỏ qua kháng phép"),
                S("Bão Đêm Vô Tận", "Psychic/Ghost", 1.00f, true, false, "Giảm 25% Thủ phép địch"),
                S("MOONGEIST BEAM", "Ghost", 2.42f, true, true, "Chùm sáng bóng đêm")),

            Kit("ultra_necrozma", "Ultra Necrozma", "Siêu Linh / Rồng • Thần Quang", new Color(1f, 0.94f, 0.42f),
                S("Lăng Kính Quang", "Light", 1.05f, false, false, "+35 Nộ"),
                S("Quang Tử Pháo", "Dragon", 1.52f, false, false, "Xuyên 30% Giáp"),
                S("Thiêu Đốt Bầu Trời", "Light/Dragon", 1.05f, true, false, "Bùng sáng +20% Công"),
                S("ÁNH SÁNG THIÊU ĐỐT", "Light", 2.55f, true, true, "Tuyệt kỹ tối thượng")),

            Kit("black_kyurem", "Black Kyurem", "Rồng / Băng • Lôi Băng", new Color(0.28f, 0.72f, 1f),
                S("Vuốt Băng Sét", "Ice", 1.00f, false, false, "+30 Nộ"),
                S("Hợp Nhất Lôi Điện", "Electric", 1.48f, false, false, "Gây Tê liệt"),
                S("Băng Long Quét Ngang", "Ice/Dragon", 1.02f, true, false, "Đóng băng mục tiêu"),
                S("FREEZE SHOCK", "Electric", 2.45f, true, true, "Sấm băng hủy diệt")),

            Kit("unova_kyurem", "Unova Kyurem", "Rồng / Băng • Viễn Cổ", new Color(0.42f, 0.92f, 1f),
                S("Hơi Thở Băng Giá", "Ice", 1.00f, false, false, "+30 Nộ"),
                S("Mũi Tên Vĩnh Cửu", "Ice", 1.42f, false, false, "Giảm 20% Tốc địch"),
                S("Bão Tuyết Hợp Châu", "Ice/Dragon", 1.02f, true, false, "Đóng băng diện rộng"),
                S("GLACIATE MAX", "Ice", 2.38f, true, true, "Đóng băng cả chiến trường")),

            // === 11 EXTRA REPO 3D POKÉMON (ALREADY IN Assets/Resources/Pokedex/Models/) ===
            Kit("white_kyurem", "White Kyurem", "Rồng / Lửa / Băng • Viêm Băng", new Color(1f, 0.56f, 0.24f),
                S("Hơi Thở Viêm Băng", "Fire", 1.02f, false, false, "+30 Nộ"),
                S("Hợp Nhất Hỏa Diệm", "Fire", 1.50f, false, false, "Thiêu đốt 2 lượt"),
                S("Băng Hỏa Giao Long", "Ice", 1.04f, true, false, "Phá giáp phép"),
                S("ICE BURN MAX", "Fire", 2.48f, true, true, "Đốt cháy & đóng băng toàn đội")),

            Kit("ho_oh", "Ho-Oh Phượng Vương", "Lửa / Bay • Bất Tử", new Color(1f, 0.48f, 0.16f),
                S("Lông Vũ Cầu Vồng", "Fire", 1.00f, false, false, "+30 Nộ"),
                S("Thánh Hỏa Phượng Hoàng", "Fire", 1.48f, false, false, "50% Thiêu đốt"),
                S("Bão Lửa Thần Thánh", "Fire", 1.02f, true, false, "Hồi 12% HP đội"),
                S("SACRED FIRE PHOENIX", "Fire", 2.44f, true, true, "Tái sinh bất diệt")),

            Kit("koraidon", "Koraidon Cổ Long", "Giác Đấu / Rồng • Thái Cổ", new Color(0.98f, 0.28f, 0.22f),
                S("Xung Kích Thái Cổ", "Fighting", 1.04f, false, false, "+30 Nộ"),
                S("Hỏa Quyền Bộc Phá", "Fire", 1.46f, false, false, "Xuyên 20% Thủ"),
                S("Long Lực Đạp Đất", "Dragon", 1.02f, true, false, "Tăng 20% Công đội"),
                S("COLLISION COURSE", "Fire", 2.46f, false, true, "Bộc phá chí mạng cực đại")),

            Kit("miraidon", "Miraidon Tương Lai", "Điện / Rồng • Tương Lai", new Color(0.45f, 0.52f, 1f),
                S("Tia Điện Tương Lai", "Electric", 1.04f, false, false, "+30 Nộ"),
                S("Xung Điện Quang Tốc", "Electric", 1.48f, false, false, "Ưu tiên đánh trước"),
                S("Lưới Điện Lượng Tử", "Electric", 1.02f, true, false, "Gây Tê liệt toàn đội"),
                S("ELECTRO DRIFT", "Electric", 2.48f, true, true, "Sấm sét lượng tử")),

            Kit("suicune", "Suicune Thủy Quân", "Nước / Băng • Bắc Phong", new Color(0.24f, 0.78f, 1f),
                S("Sóng Bắc Phong", "Water", 0.98f, false, false, "+35 Nộ"),
                S("Thủy Pháo Cực Quang", "Water", 1.38f, false, false, "Giải hiệu ứng xấu"),
                S("Băng Tuyền Thanh Tẩy", "Ice", 0.96f, true, false, "Hồi 16% HP & +Thủ"),
                S("AURORA HYDRO STORM", "Water", 2.25f, true, true, "Tạo khiên băng toàn đội")),

            Kit("entei", "Entei Viêm Đế", "Lửa • Núi Lửa", new Color(1f, 0.36f, 0.12f),
                S("Nanh Dung Nham", "Fire", 1.02f, false, false, "+30 Nộ"),
                S("Núi Lửa Phun Trào", "Fire", 1.46f, false, false, "Thiêu đốt cực mạnh"),
                S("Địa Ngục Hỏa Diệm", "Fire", 1.02f, true, false, "Giảm 20% Thủ địch"),
                S("SACRED VOLCANO", "Fire", 2.40f, true, true, "Dung nham hủy diệt")),

            Kit("ceruledge", "Ceruledge Nhẫn Quỷ", "Lửa / Ma • Song Kiếm", new Color(0.58f, 0.32f, 1f),
                S("Song Đao U Hỏa", "Ghost", 1.04f, false, false, "+30 Nộ"),
                S("Huyết Kiếm Hấp Hồn", "Fire", 1.48f, false, false, "Hút 35% sát thương thành HP"),
                S("Thương Viêm Loạn Trảm", "Ghost", 1.02f, true, false, "Xuyên khiên"),
                S("BITTER BLADE MAX", "Fire", 2.44f, false, true, "Chém đôi không gian & hồi đầy HP")),

            Kit("zygarde", "Zygarde 100% Trật Tự", "Rồng / Đất • Hộ Vệ", new Color(0.24f, 0.92f, 0.45f),
                S("Tia Tế Bào Xanh", "Dragon", 1.00f, false, false, "+30 Nộ"),
                S("Ngàn Mũi Tên Thần", "Dragon", 1.45f, false, false, "Phá miễn nhiễm"),
                S("Sóng Địa Chấn Z", "Grass", 1.02f, true, false, "Giảm 25% Công địch"),
                S("CORE ENFORCER Z", "Dragon", 2.48f, true, true, "Chùm tia chữ Z hủy diệt")),

            Kit("greninja", "Ash-Greninja", "Nước / Bóng Tối • Nhẫn Giả", new Color(0.18f, 0.62f, 1f),
                S("Phi Tiêu Nước", "Water", 1.04f, false, false, "+30 Nộ"),
                S("Ảnh Phân Thân Trảm", "Dark", 1.46f, false, false, "+30% Chí mạng"),
                S("Bão Shuriken Đôi", "Water", 1.02f, true, false, "Đánh liên hoàn 3 nhịp"),
                S("WATER SHURIKEN BOND", "Water", 2.46f, false, true, "Phi tiêu nước khổng lồ")),

            Kit("blaziken", "Mega Blaziken", "Lửa / Giác Đấu • Hỏa Kê", new Color(1f, 0.38f, 0.14f),
                S("Cước Hỏa Diệm", "Fire", 1.04f, false, false, "+30 Nộ"),
                S("Liên Hoàn Hỏa Cước", "Fighting", 1.48f, false, false, "Tăng 20% Tốc độ"),
                S("Bão Lửa Chiến Thần", "Fire", 1.00f, true, false, "Thiêu đốt toàn địch"),
                S("BLAZE KICK OVERDRIVE", "Fire", 2.42f, false, true, "Cú đá xuyên trời")),

            Kit("sceptile", "Mega Sceptile", "Cỏ / Rồng • Lâm Vương", new Color(0.22f, 0.88f, 0.38f),
                S("Lá Kiếm Xanh", "Grass", 1.02f, false, false, "+30 Nộ"),
                S("Long Vĩ Cuồng Phong", "Dragon", 1.46f, false, false, "+25% Chí mạng"),
                S("Bão Lá Rừng Sâu", "Grass", 1.02f, true, false, "Hồi 15% HP bản thân"),
                S("FRENZY PLANT DRAGON", "Grass", 2.38f, true, true, "Rễ cây rồng cổ đại")),

            // === 21 ICONIC GOOGLE DRIVE 3D POKÉMON ===
            Kit("pikachu", "Pikachu (Bá Chủ Ash)", "Điện • Biểu Tượng", new Color(1f, 0.88f, 0.14f),
                S("Điện Quang Thạch Hỏa", "Electric", 1.02f, false, false, "+35 Nộ"),
                S("Đuôi Sắt Lôi Điện", "Steel", 1.42f, false, false, "Phá giáp địch"),
                S("Mười Vạn Vôn", "Electric", 1.04f, true, false, "35% gây Tê liệt"),
                S("10 TRIỆU VÔN SẤM SÉT", "Electric", 2.48f, true, true, "Tuyệt kỹ mũ Ash")),

            Kit("charizard", "Mega Charizard X", "Lửa / Rồng • Hỏa Long X", new Color(0.22f, 0.68f, 1f),
                S("Long Trảo Xanh", "Dragon", 1.04f, false, false, "+30 Nộ"),
                S("Hỏa Long Phun Lửa", "Fire", 1.48f, false, false, "Thiêu đốt 2 lượt"),
                S("Bão Lửa Xanh Lam", "Fire", 1.04f, true, false, "Giảm 20% Thủ địch"),
                S("BLAST BURN DRAGON X", "Fire", 2.48f, true, true, "Lửa rồng xanh hủy diệt")),

            Kit("mewtwo", "Mega Mewtwo X", "Siêu Linh / Giác Đấu • Tối Thượng", new Color(0.76f, 0.42f, 1f),
                S("Niệm Lực Trảm", "Psychic", 1.05f, false, false, "+35 Nộ"),
                S("Quả Cầu Bóng Đêm", "Ghost", 1.50f, false, false, "Bỏ qua kháng phép"),
                S("Bão Tâm Linh Phá Hủy", "Psychic", 1.05f, true, false, "Choáng 25% toàn đội"),
                S("PSYSTRIKE OMEGA", "Psychic", 2.55f, true, true, "Sát thương tâm linh cực đại")),

            Kit("rayquaza", "Mega Rayquaza", "Rồng / Bay • Thiên Không Thần", new Color(0.18f, 0.92f, 0.56f),
                S("Long Vũ Thiên Không", "Dragon", 1.05f, false, false, "+35 Nộ"),
                S("Nghịch Lân Phá Thiên", "Dragon", 1.52f, false, false, "Xuyên 30% Giáp"),
                S("Thiên Thạch Rồng Xanh", "Dragon", 1.06f, true, false, "Tăng 20% Công đội"),
                S("DRAGON ASCENT MEGA", "Dragon", 2.58f, true, true, "Thiên không giáng thế")),

            Kit("groudon", "Primal Groudon", "Đất / Lửa • Đại Địa Vương", new Color(1f, 0.30f, 0.14f),
                S("Động Đất Dung Nham", "Fire", 1.02f, false, false, "+30 Nộ"),
                S("Kiếm Đoạn Nhai", "Fire", 1.50f, false, false, "Xuyên 25% Thủ"),
                S("Biển Lửa Nguyên Thủy", "Fire", 1.04f, true, false, "Thiêu đốt toàn đội"),
                S("PRECIPICE BLADES", "Fire", 2.50f, true, true, "Nứt toác chiến trường")),

            Kit("kyogre", "Primal Kyogre", "Nước • Hải Dương Thần", new Color(0.14f, 0.58f, 1f),
                S("Sóng Thần Nguyên Thủy", "Water", 1.02f, false, false, "+30 Nộ"),
                S("Băng Tuyết Đại Dương", "Ice", 1.46f, false, false, "30% Đóng băng"),
                S("Đại Hồng Thủy", "Water", 1.05f, true, false, "Hồi 12% HP đội"),
                S("ORIGIN PULSE MAX", "Water", 2.50f, true, true, "Xung động khởi nguyên")),

            Kit("eternatus", "Eternatus Vô Cực", "Độc / Rồng • Vô Cực", new Color(0.88f, 0.22f, 0.68f),
                S("Tia Vô Cực", "Dragon", 1.05f, false, false, "+35 Nộ"),
                S("Độc Long Xuyên Thấu", "Dark", 1.52f, false, false, "Trúng độc cực mạnh"),
                S("Bão Năng Lượng Dynamax", "Dragon", 1.06f, true, false, "Hút 20 Nộ địch"),
                S("ETERNABEAM", "Dragon", 2.58f, true, true, "Chùm tia vô cực hủy diệt")),

            Kit("diancie", "Mega Diancie", "Đá / Tiên • Nữ Hoàng Kim Cương", new Color(1f, 0.56f, 0.86f),
                S("Ánh Sáng Kim Cương", "Fairy", 1.00f, false, false, "+30 Nộ"),
                S("Bão Đá Quý Hồng", "Fairy", 1.44f, false, false, "+30% Thủ đội"),
                S("Ánh Trăng Tiên Giới", "Fairy", 1.02f, true, false, "Hồi 15% HP đội"),
                S("DIAMOND STORM", "Fairy", 2.42f, true, true, "Cơn bão kim cương rực rỡ")),

            Kit("darkrai", "Darkrai Ác Mộng", "Bóng Tối • Chúa Tể Ác Mộng", new Color(0.54f, 0.20f, 0.86f),
                S("Móng Ác Mộng", "Dark", 1.02f, false, false, "+30 Nộ"),
                S("Hố Đen Ru Ngủ", "Dark", 1.45f, false, false, "Ru ngủ mục tiêu"),
                S("Bóng Đêm Nuốt Chửng", "Ghost", 1.02f, true, false, "Hút máu 25%"),
                S("DARK VOID", "Dark", 2.44f, true, true, "Hư không ác mộng")),

            Kit("deoxys", "Deoxys Chiến Thần", "Siêu Linh • Tốc Độ Vũ Trụ", new Color(1f, 0.42f, 0.34f),
                S("Tia Vũ Trụ", "Psychic", 1.04f, false, false, "+30 Nộ"),
                S("Siêu Tốc Công Kích", "Psychic", 1.50f, false, false, "Luôn đánh trước"),
                S("Bão Thiên Thạch", "Psychic", 1.04f, true, false, "Xuyên 25% Giáp"),
                S("PSYCHO BOOST", "Psychic", 2.48f, false, true, "Bộc phát năng lượng vũ trụ")),

            Kit("jirachi", "Jirachi Ước Nguyện", "Thép / Siêu Linh • Tinh Linh", new Color(1f, 0.92f, 0.46f),
                S("Sao Băng Nhỏ", "Light", 0.98f, false, false, "+35 Nộ"),
                S("Ước Nguyện Chữa Lành", "Fairy", 1.25f, false, false, "Hồi 22% HP toàn đội"),
                S("Mưa Sao Thép", "Steel", 1.00f, true, false, "+20% Công & Thủ đội"),
                S("DOOM DESIRE", "Light", 2.38f, true, true, "Ánh sáng hủy diệt từ thiên hà")),

            Kit("solgaleo", "Solgaleo Thái Dương", "Siêu Linh / Thép • Thần Mặt Trời", new Color(1f, 0.74f, 0.24f),
                S("Vuốt Mặt Trời", "Steel", 1.02f, false, false, "+30 Nộ"),
                S("Thái Dương Xung Kích", "Fire", 1.48f, false, false, "Miễn giảm chỉ số"),
                S("Nhật Quang Phổ Chiếu", "Light", 1.02f, true, false, "Thiêu đốt toàn đội"),
                S("SEARING SUNRAZE SMASH", "Fire", 2.46f, false, true, "Mặt trời giáng thế")),

            Kit("lunala", "Lunala Nguyệt Thần", "Siêu Linh / Ma • Thần Mặt Trăng", new Color(0.46f, 0.48f, 1f),
                S("Tia Nguyệt Quang", "Ghost", 1.02f, false, false, "+30 Nộ"),
                S("Cánh Trăng Bóng Đêm", "Ghost", 1.48f, false, false, "Giảm 30% ST nhận"),
                S("Màn Đêm Huyền Ảo", "Psychic", 1.02f, true, false, "Hút 15 Nộ địch"),
                S("MENACING MOONRAZE", "Ghost", 2.46f, true, true, "Chùm nguyệt quang cực đại")),

            Kit("xerneas", "Xerneas Sinh Mệnh", "Tiên • Thần Sự Sống", new Color(0.32f, 0.86f, 1f),
                S("Sừng Ánh Sáng", "Fairy", 1.00f, false, false, "+35 Nộ"),
                S("Địa Mạch Hồi Sinh", "Fairy", 1.32f, false, false, "+30% Công & Tốc đội"),
                S("Cực Quang Tiên Giới", "Fairy", 1.00f, true, false, "Hồi 20% HP đội"),
                S("GEOMANCY AURA", "Fairy", 2.36f, true, true, "Thần lực sinh mệnh")),

            Kit("yveltal", "Yveltal Hủy Diệt", "Bóng Tối / Bay • Tử Thần", new Color(0.96f, 0.18f, 0.26f),
                S("Cánh Tử Thần", "Dark", 1.04f, false, false, "+30 Nộ"),
                S("Bóng Tối Hấp Thụ", "Dark", 1.48f, false, false, "Hút 40% ST thành HP"),
                S("Cơn Bão Diệt Vong", "Dark", 1.04f, true, false, "Giảm 25% Hồi máu địch"),
                S("OBLIVION WING", "Dark", 2.46f, true, true, "Đôi cánh hủy diệt")),

            Kit("zekrom", "Zekrom Hắc Lôi Long", "Rồng / Điện • Lý Tưởng", new Color(0.32f, 0.66f, 1f),
                S("Long Điện Trảo", "Electric", 1.02f, false, false, "+30 Nộ"),
                S("Sấm Sét Xuyên Phá", "Electric", 1.48f, false, false, "Bỏ qua khiên"),
                S("Bão Lôi Hắc Long", "Electric", 1.02f, true, false, "35% gây Tê liệt"),
                S("BOLT STRIKE", "Electric", 2.48f, false, true, "Hắc lôi giáng thế")),

            Kit("gengar", "Gengar Bóng Ma", "Ma / Độc • Ảo Ảnh", new Color(0.68f, 0.34f, 0.96f),
                S("Bóng Ma Quấy Phá", "Ghost", 1.02f, false, false, "+30 Nộ"),
                S("Quả Cầu Bóng Tối", "Ghost", 1.44f, false, false, "Giảm 25% Thủ phép"),
                S("Lời Nguyền Oán Hồn", "Ghost", 1.00f, true, false, "Gây Trúng độc"),
                S("PHANTOM SHADOW BALL", "Ghost", 2.38f, true, true, "Địa ngục bóng ma")),

            Kit("dragonite", "Dragonite Khoái Long", "Rồng / Bay • Hộ Vệ", new Color(1f, 0.68f, 0.24f),
                S("Long Đuôi", "Dragon", 1.02f, false, false, "+30 Nộ"),
                S("Thần Tốc Xung Kích", "Dragon", 1.44f, false, false, "Đánh trước +20% Tốc"),
                S("Cuồng Phong Rồng Vàng", "Dragon", 1.02f, true, false, "Tăng 20% Giáp đội"),
                S("DRACO METEOR", "Dragon", 2.42f, true, true, "Mưa sao băng rồng")),

            Kit("gardevoir", "Mega Gardevoir", "Siêu Linh / Tiên • Nữ Hoàng", new Color(1f, 0.54f, 0.78f),
                S("Tia Tiên Quang", "Fairy", 1.00f, false, false, "+35 Nộ"),
                S("Hố Đen Tâm Linh", "Psychic", 1.45f, false, false, "Xuyên kháng phép"),
                S("Âm Hưởng Chữa Lành", "Fairy", 0.98f, true, false, "Hồi 18% HP toàn đội"),
                S("MOONBLAST NOVA", "Fairy", 2.40f, true, true, "Ánh trăng hủy diệt")),

            Kit("gyarados", "Gyarados Bạo Lý Long", "Nước / Bóng Tối • Cuồng Nộ", new Color(0.18f, 0.56f, 0.98f),
                S("Nanh Rồng Biển", "Water", 1.02f, false, false, "+30 Nộ"),
                S("Thác Nước Cuồng Nộ", "Water", 1.46f, false, false, "25% Choáng"),
                S("Long Vũ Bạo Tẩu", "Dragon", 1.02f, true, false, "+25% Công & Tốc"),
                S("HYDRO TYPHOON", "Water", 2.38f, true, true, "Vòi rồng đại dương")),

            Kit("blastoise", "Mega Blastoise", "Nước • Thủy Pháo", new Color(0.20f, 0.68f, 1f),
                S("Pháo Nước Đôi", "Water", 1.00f, false, false, "+30 Nộ"),
                S("Giáp Rùa Bất Hoại", "Water", 1.32f, false, false, "+35% Giáp 2 lượt"),
                S("Sóng Thần Đại Pháo", "Water", 1.02f, true, false, "Đẩy lùi lượt địch"),
                S("HYDRO CANNON MEGA", "Water", 2.40f, true, true, "Đại pháo thủy lực")),

            Kit("marshadow", "Marshadow Ảnh Thần", "Giác Đấu / Ma • Sát Thủ", new Color(0.42f, 0.78f, 0.68f),
                S("Bóng Đêm Đột Kích", "Ghost", 1.05f, false, false, "+30 Nộ"),
                S("Đánh Cắp Hồn Lực", "Ghost", 1.50f, false, false, "Cướp toàn bộ buff địch"),
                S("Thất Tinh Liên Hoàn", "Fighting", 1.04f, true, false, "+30% Chí mạng"),
                S("SOUL-STEALING 7-STAR", "Ghost", 2.48f, false, true, "Thất tinh đoạt hồn")),

            Kit("celebi", "Celebi Thần Rừng", "Siêu Linh / Cỏ • Thời Gian", new Color(0.42f, 0.95f, 0.42f),
                S("Lá Thời Gian", "Grass", 0.98f, false, false, "+35 Nộ"),
                S("Hồi Sinh Rừng Xanh", "Grass", 1.25f, false, false, "Hồi 24% HP & giải khống chế"),
                S("Bão Lá Lục Bảo", "Grass", 1.00f, true, false, "+15 Nộ toàn đội"),
                S("TIME FOREST BLESSING", "Grass", 2.32f, true, true, "Phúc lành thần rừng")),

            Kit("absol", "Absol Ám Ảnh", "Bóng Tối • Tai Ương", new Color(0.74f, 0.80f, 0.95f),
                S("Trảm Bóng Đêm", "Dark", 1.04f, false, false, "+30 Nộ"),
                S("Lưỡi Đao Tai Ương", "Dark", 1.48f, false, false, "+40% Chí mạng"),
                S("Hắc Nguyệt Loạn Vũ", "Dark", 1.02f, true, false, "Phá giáp địch"),
                S("NIGHT SLASH ECLIPSE", "Dark", 2.42f, false, true, "Chí mạng đảm bảo"))
        };

        public static PetSkillKit Get(string petId)
        {
            if (_map == null)
            {
                _map = new Dictionary<string, PetSkillKit>(StringComparer.OrdinalIgnoreCase);
                foreach (var k in AllKits) _map[k.petId] = k;
            }
            if (!string.IsNullOrEmpty(petId))
            {
                if (_map.TryGetValue(petId, out var exact)) return exact;
                // Strip any pipe or suffix if caller passed composite ID
                int pipe = petId.IndexOf('|');
                if (pipe > 0 && _map.TryGetValue(petId.Substring(0, pipe), out var prefix)) return prefix;
            }
            return AllKits[0];
        }

        private static PetSkillKit Kit(string id, string name, string role, Color col, PetSkillDef s0, PetSkillDef s1, PetSkillDef s2, PetSkillDef s3)
            => new PetSkillKit { petId = id, displayName = name, role = role, themeColor = col, skills = new[] { s0, s1, s2, s3 } };

        private static PetSkillDef S(string name, string el, float mult, bool aoe, bool ult, string note)
            => new PetSkillDef { name = name, element = el, dmgMult = mult, isAoE = aoe, isUltimate = ult, effectNote = note };
    }
}
