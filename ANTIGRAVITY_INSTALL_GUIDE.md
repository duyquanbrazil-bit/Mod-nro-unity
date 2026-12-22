# PokeNRO Unity UI v11 — Phong cách Dragon Hera (`duyquanbrazil-bit/Mod-nro-unity`)

Bộ script C# này chạy **tự động hoàn toàn (Zero-Prefab)** trên Unity `2022.3.62f1`, không cần kéo thả Prefab trong Inspector và không đụng sửa packet mạng gốc.

## Cách cài (1 bước duy nhất)
1. Giải nén file `PokeNRO_Unity_UI_DragonHera_v11.zip` vào thư mục gốc repo `duyquanbrazil-bit/Mod-nro-unity` (sẽ tạo `Assets/Scripts/MubiPokemonUI/` gồm 4 file `.cs`).
2. Commit & push để GitHub Actions build APK mới — `HudPokeButtons.cs` có `[RuntimeInitializeOnLoadMethod]` nên tự khởi chạy ngay khi vào game!

## Tính năng bên trong
- **3 nút HUD phát sáng góc trên phải** (tự ẩn khi mở chat/panel, chống spam `1.5s`, kèm thanh Toast thông báo):
  - **`TIẾN HOÁ`** → mở thẳng tab **Tiến Hoá Đệ Tử 5 Bậc** (*Thường → Mega → Bá Chủ → Cộng Hưởng → Cực Đại*, gọi `/xemtienhoa` & `/tienhoadetu`)
  - **`EVENT`** → mở bảng **Sự Kiện dạng Tab dọc bên phải** kiểu *Dragon Hera*
  - **`POKÉMON`** → mở tab **Hệ Thống 86 Pokémon** (`/pokemon`, `/event`)
- **6 Tab dọc bên phải trong `EventModalUI.cs`:**
  1. `Điểm danh` (7 thẻ ngày → `/diemdanh`)
  2. `Quà online` (6 thẻ mốc `5p / 15p / 30p / 60p / 90p / 120p` → `/quaonline`)
  3. `Nhiệm vụ ngày` (`/nvngay` & `/event`)
  4. `Tiến hoá đệ` (5 thanh bậc màu sắc riêng → `/xemtienhoa` & `/tienhoadetu`)
  5. `Hệ Pokémon` (56 Pet SS+, 12 Boss Cộng Hưởng, 8 Đệ tử Mega, 10 Quái → `/pokemon`)
  6. `Cải trang` (16 bộ cải trang Fusion/Champion chủ lực từ `src poke`)

## Prompt copy nhanh gửi cho Antigravity (nếu muốn Antigravity tự ghép vào repo)
> Giải nén gói `PokeNRO_Unity_UI_DragonHera_v11.zip` vào thư mục gốc repo `duyquanbrazil-bit/Mod-nro-unity` (Unity 2022.3.62f1) để thêm 4 script trong `Assets/Scripts/MubiPokemonUI/` (`MubiTheme.cs`, `MubiCommandBridge.cs`, `EventModalUI.cs`, `HudPokeButtons.cs`). Kiểm tra không có lỗi compile C#, giữ nguyên workflow GitHub Actions và build APK Android.
