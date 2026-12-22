using System;
using UnityEngine;

namespace MubiPokemonUI
{
    [Serializable]
    public class PokeItemDef
    {
        public int id;
        public string name;
        public string shortName;
        public string category; // "RƯƠNG", "STICKER", "ĐÁ MEGA", "MẢNH PET", "TIÊU HAO"
        public int qty;
        public string desc;
        public string iconKey;
        public Color frameColor;
    }

    public static class PokeMonItemCatalog
    {
        public static readonly PokeItemDef[] AllItems = new PokeItemDef[]
        {
            new PokeItemDef { id = 3980, name = "Rương Pet Dạng Thường", shortName = "Rương Pet\nThường", category = "RƯƠNG", qty = 99, desc = "Mở ngẫu nhiên 1 trong 16 dòng Pet gốc (Dạng Thường) để test đội hình.", iconKey = "item_01", frameColor = new Color(1.00f, 0.58f, 0.10f) },
            new PokeItemDef { id = 3981, name = "Rương Sticker Bá Chủ", shortName = "Rương\nBá Chủ", category = "RƯƠNG", qty = 50, desc = "Mở nhận Mảnh Sticker Bá Chủ (ID 3960) nâng cấp Vua Kiếm / Vua Khiên.", iconKey = "item_02", frameColor = new Color(0.95f, 0.42f, 0.14f) },
            new PokeItemDef { id = 3982, name = "Rương Thần Thoại & Sáng Thế", shortName = "Rương\nSáng Thế", category = "RƯƠNG", qty = 30, desc = "Cơ hội nhận Sticker Cộng Hưởng (3961), Phiến Sáng Thế (3917) & Đá Mega.", iconKey = "item_03", frameColor = new Color(0.76f, 0.30f, 1.00f) },
            new PokeItemDef { id = 3960, name = "Mảnh Sticker Bá Chủ", shortName = "Sticker\nBá Chủ", category = "STICKER", qty = 200, desc = "Tiến cấp Pet từ Dạng Thường lên Dạng Bá Chủ (Zacian, Zamazenta, Hoopa...).", iconKey = "item_04", frameColor = new Color(1.00f, 0.55f, 0.12f) },
            new PokeItemDef { id = 3961, name = "Mảnh Sticker Cộng Hưởng", shortName = "Sticker\nCộng Hưởng", category = "STICKER", qty = 150, desc = "Tiến cấp Pet lên đỉnh cao Cộng Hưởng, mở khoá hào quang & kỹ năng Nộ.", iconKey = "item_05", frameColor = new Color(0.84f, 0.36f, 1.00f) },
            new PokeItemDef { id = 3917, name = "Phiến Sáng Thế Arceus", shortName = "Phiến\nSáng Thế", category = "ĐÁ MEGA", qty = 5, desc = "Vật phẩm tối thượng bắt buộc để mở khoá Arceus Sáng Thế.", iconKey = "item_06", frameColor = new Color(1.00f, 0.88f, 0.22f) },
            new PokeItemDef { id = 3950, name = "Đá Mega Thủy (Greninja)", shortName = "Đá Mega\nThủy", category = "ĐÁ MEGA", qty = 10, desc = "Tiến hoá Đệ Tử Froakie → Frogadier → Greninja → Ash-Greninja.", iconKey = "item_07", frameColor = new Color(0.20f, 0.72f, 1.00f) },
            new PokeItemDef { id = 3951, name = "Đá Mega Hỏa (Blaziken)", shortName = "Đá Mega\nHỏa", category = "ĐÁ MEGA", qty = 10, desc = "Tiến hoá Đệ Tử Torchic → Combusken → Blaziken → Mega Blaziken.", iconKey = "item_08", frameColor = new Color(1.00f, 0.38f, 0.22f) },
            new PokeItemDef { id = 3952, name = "Đá Mega Thảo (Sceptile)", shortName = "Đá Mega\nThảo", category = "ĐÁ MEGA", qty = 10, desc = "Tiến hoá Đệ Tử Treecko → Grovyle → Sceptile → Mega Sceptile.", iconKey = "item_09", frameColor = new Color(0.22f, 0.86f, 0.45f) },
            new PokeItemDef { id = 3953, name = "Lõi Tế Bào Zygarde VIP", shortName = "Lõi\nZygarde", category = "ĐÁ MEGA", qty = 5, desc = "Tiến hoá Đệ Tử Siêu VIP Zygarde (Cell → 10% → 50% → 100%).", iconKey = "item_10", frameColor = new Color(0.18f, 0.90f, 0.76f) },
            new PokeItemDef { id = 3920, name = "Mảnh Vua Kiếm Zacian", shortName = "Mảnh\nZacian", category = "MẢNH PET", qty = 80, desc = "Ghép đủ mảnh để mở khoá Zacian Dạng Thường.", iconKey = "item_11", frameColor = new Color(0.28f, 0.84f, 1.00f) },
            new PokeItemDef { id = 3921, name = "Mảnh Vua Khiên Zamazenta", shortName = "Mảnh\nZamazenta", category = "MẢNH PET", qty = 80, desc = "Ghép đủ mảnh để mở khoá Zamazenta Dạng Thường.", iconKey = "item_12", frameColor = new Color(1.00f, 0.36f, 0.46f) },
            new PokeItemDef { id = 3922, name = "Mảnh Hoopa Giải Phóng", shortName = "Mảnh\nHoopa", category = "MẢNH PET", qty = 60, desc = "Ghép đủ mảnh để mở khoá Hoopa Dạng Thường.", iconKey = "item_13", frameColor = new Color(0.84f, 0.40f, 1.00f) },
            new PokeItemDef { id = 3923, name = "Mảnh Dialga Thời Gian", shortName = "Mảnh\nDialga", category = "MẢNH PET", qty = 60, desc = "Ghép đủ mảnh để mở khoá Thần Thời Gian Dialga.", iconKey = "item_14", frameColor = new Color(0.32f, 0.68f, 1.00f) },
            new PokeItemDef { id = 3924, name = "Mảnh Palkia Không Gian", shortName = "Mảnh\nPalkia", category = "MẢNH PET", qty = 60, desc = "Ghép đủ mảnh để mở khoá Thần Không Gian Palkia.", iconKey = "item_15", frameColor = new Color(0.95f, 0.46f, 0.88f) },
            new PokeItemDef { id = 3925, name = "Mảnh Giratina Phản Thế", shortName = "Mảnh\nGiratina", category = "MẢNH PET", qty = 60, desc = "Ghép đủ mảnh để mở khoá Chúa Tể Thế Giới Ngược Giratina.", iconKey = "item_16", frameColor = new Color(0.65f, 0.36f, 0.88f) },
            new PokeItemDef { id = 3926, name = "Mảnh Ultra Necrozma", shortName = "Mảnh\nNecrozma", category = "MẢNH PET", qty = 50, desc = "Ghép mở Ultra Sun / Ultra Moon / Ultra Necrozma.", iconKey = "item_17", frameColor = new Color(1.00f, 0.90f, 0.32f) },
            new PokeItemDef { id = 3927, name = "Mảnh Unova & Black Kyurem", shortName = "Mảnh\nKyurem", category = "MẢNH PET", qty = 50, desc = "Ghép mở khoá cặp Rồng Băng Unova Kyurem & Black Kyurem.", iconKey = "item_18", frameColor = new Color(0.30f, 0.90f, 0.98f) },
            new PokeItemDef { id = 3928, name = "Mảnh Lugia Hải Thần", shortName = "Mảnh\nLugia", category = "MẢNH PET", qty = 50, desc = "Ghép mở khoá Thần Biển Cả Lugia.", iconKey = "item_19", frameColor = new Color(0.55f, 0.88f, 1.00f) },
            new PokeItemDef { id = 3929, name = "Mảnh Raikou / Zeraora / Koko", shortName = "Mảnh\nHệ Điện", category = "MẢNH PET", qty = 60, desc = "Ghép mở khoá bộ ba Hệ Điện: Raikou, Zeraora & Tapu Koko.", iconKey = "item_20", frameColor = new Color(1.00f, 0.85f, 0.22f) },
            new PokeItemDef { id = 3990, name = "Bóng Master Ball", shortName = "Master\nBall", category = "TIÊU HAO", qty = 50, desc = "Bóng bắt Pokémon huyền thoại tỷ lệ thành công 100%.", iconKey = "item_21", frameColor = new Color(0.72f, 0.32f, 0.96f) },
            new PokeItemDef { id = 3991, name = "Bóng Ultra Ball", shortName = "Ultra\nBall", category = "TIÊU HAO", qty = 199, desc = "Bóng cao cấp dùng săn Pokémon hiếm trên map.", iconKey = "item_22", frameColor = new Color(1.00f, 0.82f, 0.22f) },
            new PokeItemDef { id = 3992, name = "Huy Hiệu Sự Kiện Poke", shortName = "Huy Hiệu\nSự Kiện", category = "TIÊU HAO", qty = 500, desc = "Dùng trong tab SỰ KIỆN ĐỔI lấy Sticker Bá Chủ & Cộng Hưởng.", iconKey = "item_23", frameColor = new Color(1.00f, 0.56f, 0.14f) },
            new PokeItemDef { id = 3993, name = "Kẹo EXP Siêu Cấp", shortName = "Kẹo EXP\nSiêu Cấp", category = "TIÊU HAO", qty = 999, desc = "Tăng ngay +50.000 EXP cho Pet hoặc Đệ Tử.", iconKey = "item_24", frameColor = new Color(0.24f, 0.84f, 0.98f) },
            new PokeItemDef { id = 3994, name = "Vé Đấu Trường 2.5D 3v3", shortName = "Vé Đấu\nTrường", category = "TIÊU HAO", qty = 20, desc = "Tham gia ngay trận Đấu Trường 2.5D 3v3 nhận thưởng lớn.", iconKey = "item_25", frameColor = new Color(0.68f, 0.28f, 0.96f) },
            new PokeItemDef { id = 3995, name = "Vé Săn Boss Thế Giới", shortName = "Vé Săn\nBoss", category = "TIÊU HAO", qty = 15, desc = "Dịch chuyển tức thì tới Boss Zacian, Necrozma, Arceus.", iconKey = "item_26", frameColor = new Color(0.95f, 0.26f, 0.28f) },
            new PokeItemDef { id = 3996, name = "Bình Phục Hồi Max", shortName = "Bình HP\nMax", category = "TIÊU HAO", qty = 99, desc = "Hồi 100% HP & Năng Lượng cho cả đội 3v3.", iconKey = "item_27", frameColor = new Color(0.20f, 0.86f, 0.48f) },
            new PokeItemDef { id = 3997, name = "Đá Cường Hoá Vũ Trụ", shortName = "Đá Cường\nHoá", category = "TIÊU HAO", qty = 120, desc = "Nâng cấp trang bị & phụ kiện Pokémon lên +10.", iconKey = "item_28", frameColor = new Color(0.32f, 0.72f, 1.00f) },
            new PokeItemDef { id = 3998, name = "Thẻ Kích Hoạt Lệnh Chiến VIP", shortName = "Thẻ VIP\nLệnh Chiến", category = "TIÊU HAO", qty = 1, desc = "Mở khoá toàn bộ hàng thưởng VIP trong Lệnh Chiến Mùa 1.", iconKey = "item_29", frameColor = new Color(1.00f, 0.86f, 0.20f) },
            new PokeItemDef { id = 3999, name = "Hộp Quà Tân Thủ PokeMon", shortName = "Quà Tân\nThủ VIP", category = "RƯƠNG", qty = 3, desc = "Nhận combo Vàng, Ngọc, Bóng Master & Huy Hiệu Sự Kiện.", iconKey = "item_30", frameColor = new Color(1.00f, 0.44f, 0.68f) },
        };
    }
}
