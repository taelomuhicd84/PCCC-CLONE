# Khảo sát A — Kiến trúc plugin AutoCAD TKPCCC và cách gắn hệ TÍNH TOÁN PCCC

Agent khảo sát, chỉ đọc (2026-12-01). Đường dẫn tương đối tính từ `07_CAD/`. Mọi khẳng định về mã kèm `file:dòng` (cây chính, commit `09bbbef`).
Ghi chú: `19_TINH_TOAN_PCCC/CLAUDE.md` (cây chính) và nhánh worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (commit `8cb5366`) đã có `19_TINH_TOAN_PCCC/README.md` + `CLAUDE.md` với cây
`00`–`05` (quản lý, tri thức, luật, dữ liệu, kiểm thử, khung chung) và `06_TAI_TRONG_CHAY` … `18_AM_THANH_BAO_CHAY`. Đề xuất ở mục 6 bám cây đó.
Báo cáo này KHÔNG chứa trị số tiêu chuẩn (việc A là kiến trúc), nên không có mục "CHƯA CÓ NGUYÊN VĂN".

---

## 0. Bức tranh nhanh

| Thành phần | Ở đâu | Ghi chú |
|---|---|---|
| `TKPCCC.Cad.dll` | mọi `??_*\cad\*.cs` + `??_*\??_*\cad\*.cs` + `05_NEN_TANG\chung\HangDoi.cs` (`build.bat:20,42-45`) | chỉ `acdbmgd` + `accoremgd`, chạy được trong accoreconsole |
| `TKPCCC.UI.dll` | mọi `??_*\ui\*.cs` + `??_*\??_*\ui\*.cs` (`build.bat:21,74-78`) | được `acmgd`, `AdWindows`, WPF; tham chiếu `TKPCCC.Cad.dll` (`build.bat:77`) |
| Nạp | `KhoiDong.Initialize` (`05_NEN_TANG/cad/Lenh.cs:51-69`): chỉ khi tiến trình là `acad` mới `ExtensionLoader.Load(TKPCCC.UI.dll)` (`Lenh.cs:60-65`) | accoreconsole không nạp UI |
| Bundle | `TKPCCC.bundle/PackageContents.xml`: MỘT `ComponentEntry` (Cad.dll), danh sách `<Command>` (`PackageContents.xml:12-58`) | |

**Hệ quả quan trọng:** thư mục `19_TINH_TOAN_PCCC\NN_*\cad|ui\` được build TỰ GOM (glob hai cấp), không sửa `build.bat`. Cấp thứ ba
(`19_…\NN_*\MM_*\cad`) KHÔNG được gom. Không đặt file `.cs` thử nghiệm trong thư mục tên `cad`/`ui` (sẽ lọt vào DLL).

---

## 1. Thêm LỆNH mới

### 1.1. `[CommandMethod]` đặt ở đâu, `CommandClass`, namespace
- Assembly khai `[assembly: CommandClass(typeof(TKPCCC.Lenh))]` (`Lenh.cs:22`). Khi assembly có `CommandClass`, AutoCAD chỉ quét các lớp đã khai.
- `Lenh` là `public partial class` (`Lenh.cs:74`), namespace `TKPCCC`. Mọi file `cad/` là phần nối của nó (README.md:10), nên
  `[CommandMethod]` đặt trong `partial class Lenh` ở BẤT KỲ file `cad/` nào đều được đăng ký, không cần khai thêm. Ví dụ đang chạy:
  `10_TIEN_ICH/cad/TienIch.cs:17-27`, `09_PCCC/05_THONG_KE/cad/BangMb.cs:24-25,172`, `09_PCCC/06_DAM/cad/Dam.cs:27-28`.
- Kiểu thứ hai: lớp lồng riêng + `[assembly: CommandClass(...)]` trong chính file đó: `07_KIEN_TRUC/cad/KienTruc.cs:18,363-368`
  (`Lenh.LenhKienTruc`), `08_KICH_THUOC/cad/Dim.cs:15,184-186`, `09_PCCC/02_BAO_CHAY/cad/DayBc.cs:22,28-31`.
- Trong UI.dll: `[assembly: CommandClass(typeof(TKPCCC.LenhUi))]` (`15_THU_VIEN_BLOCK/ui/BangBlock.cs:16`) cho `PCCC`, `PCCC_BLOCK`,
  `PCCC_BOTRI`, `PCCC_TIENICH` (`05_NEN_TANG/ui/KhoiDongUi.cs:29-32`); `11_BAN_QUYEN/ui/BanQuyenUi.cs:9` khai lớp riêng `LenhBanQuyen`.
- README.md:10 ghi "`[CommandMethod]` và `DS_LENH` vẫn gom ở Lenh.cs" — thực tế lệnh đã rải ra nhiều file (trên); chỉ `DS_LENH` còn gom.
- Mọi lệnh bọc `Chay(...)` để lỗi ra dòng `[TKPCCC] Lỗi: …` thay vì hộp "Unhandled exception" (`Lenh.cs:132-140`).

Mẫu chép (file mới `19_TINH_TOAN_PCCC/06_TAI_TRONG_CHAY/cad/LenhTaiTrong.cs`):
```csharp
using Autodesk.AutoCAD.Runtime;
namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TT_TAITRONG", CommandFlags.UsePickSet)] public void LenhTtTaiTrong() { Chay(TaiTrongTay); }
        public static string KetQuaTaiTrongCuoi = ""; // palette đọc sau khi lệnh xong (kiểu Rai.cs:1150, TienIch.cs:31)
        static void TaiTrongTay() { /* GetSelection -> đọc -> gọi lõi tính -> vẽ bảng -> ed.WriteMessage("\n[TKPCCC] PCCC_TT_TAITRONG ...") */ }
    }
}
```
`CommandFlags.UsePickSet` cho phép chọn trước rồi gõ lệnh (mẫu `12_BOT_CHAT/01_KHUNG_CHAT/LenhBotChat.cs:66-77`).

### 1.2. `DS_LENH` — định dạng
`public static readonly string[][] DS_LENH` (`Lenh.cs:142-186`), mỗi dòng `{ tên lệnh, việc làm, cách dùng }`:
```csharp
new[] { "PCCC_DIENTICH", "Diện tích phòng (DT): ranh theo tường + cửa, ...", "Bấm điểm trong từng phòng, Enter = xong: ..." },
```
Ai đọc: `PCCC_HELP` không giao diện in ra (`Lenh.cs:193-199`); bảng Lệnh của palette + phím tắt (`05_NEN_TANG/ui/BangLenh.cs:3,50,52`);
thẻ tìm kiếm của trang Quy trình (`05_NEN_TANG/ui/BangChinh.cs:254`). **Phím tắt chỉ đặt được cho lệnh có trong `DS_LENH`** (`BangLenh.cs:50`).
`thu_gui.ps1:213` đếm số dòng bằng regex `new\[\] \{ "PCCC` trong `Lenh.cs` ⇒ tên lệnh mới PHẢI bắt đầu `PCCC` và dòng phải nằm trong `Lenh.cs`.

### 1.3. `PackageContents.xml`
Có liệt kê từng lệnh (`TKPCCC.bundle/PackageContents.xml:13-57`), dạng `<Command Local="PCCC_X" Global="PCCC_X" />`.
`09_SCRIPTS/kiem_lien_ket.py:200-211` so `CommandMethod` (mọi `07_CAD/??_*/**/*.cs` trừ `04_KIEM_THU`) với `Global=`: lệnh có mã mà chưa khai
⇒ CẢNH BÁO; khai mà không có mã ⇒ LỖI. Skill `tkpccc-xong-dau-muc` yêu cầu LỖI = 0.

### 1.4. `HUONG_DAN_SU_DUNG.md`
`00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md`: mục 4 "Danh sách lệnh" chia 4.1–4.7, mỗi mục một bảng `| Lệnh | Việc | Cách dùng |` (dòng 122-196);
mục 6 bảng layer plugin tạo (dòng 214-219). README.md:19 dặn: sửa lệnh thì sửa cả file này + `DS_LENH`. Lệnh tính toán nên thêm mục 4.8 và
dòng layer mới ở mục 6. Lưu ý `kiem_lien_ket.py:212-216`: mọi chữ `PCCC_XXX` trong tài liệu phải là lệnh hoặc layer có trong mã.

### 1.5. Bản quyền chặn lệnh thế nào
- Chỉ bản `build.bat phat_hanh` (`/define:BAN_QUYEN`, `build.bat:33-37`) — và CHỈ cho `TKPCCC.Cad.dll`; `TKPCCC.UI.dll` build không có `%DEF%` (`build.bat:74`).
- `BanQuyen.Chan()` (gọi ở `Lenh.cs:53`) móc `DocumentLockModeChanged`: tên lệnh bắt đầu `PCCC`, không thuộc `LENH_TU_DO = { "PCCC", "PCCC_BANQUYEN",
  "PCCC_CAIDAT", "PCCC_HELP" }` và chưa `HopLe()` thì `e.Veto()` (`11_BAN_QUYEN/cad/BanQuyen.cs:25,286-300`).
  ⇒ Đặt tên `PCCC_TT_*` là TỰ ĐƯỢC bảo vệ, không sửa `BanQuyen.cs`.
- Lỗ hổng: việc palette tự làm không qua lệnh (đọc bản vẽ bằng `doc.LockDocument()` từ UI, tính trong UI) không có tên lệnh `PCCC*` nên không bị chặn.
  Muốn chặn trong UI dùng `BanQuyen.ChoChay()` (`BanQuyen.cs:247-255`: biên dịch trong Cad.dll nên theo đúng cờ phát hành), KHÔNG gọi `HopLe()` trần
  (bản dev chưa có key sẽ bị khoá).

### 1.6. Phím tắt
Người dùng tự đặt trong bảng Lệnh (`PCCC_HELP`), lưu `phim_tat.txt` cạnh DLL, đăng ký thành lệnh thật bằng `Internal.Utils.AddCommand`
nhóm riêng rồi `SendStringToExecute` lệnh PCCC (`BangLenh.cs:1-3,79-89,92-111`); không sửa `acad.pgp`. Mã tắt trên thẻ Tiện ích chỉ là nhãn,
KHÔNG đăng ký lệnh (`10_TIEN_ICH/ui/BangTienIch.cs:3`). Không cần làm gì thêm cho lệnh mới ngoài dòng `DS_LENH`.

---

## 2. Giao diện

### 2.1. Palette chính `BangChinh` — thêm phân hệ (trang) mới
`05_NEN_TANG/ui/BangChinh.cs`:
- Hằng tên trang: dòng 22 (`QUY_TRINH = "Quy trình vẽ", TIEN_ICH = …, LENH, CAI_DAT`).
- Thứ tự thanh dọc: `DS_PHAN_HE` dòng 48; mảng biểu tượng `icon` dòng 84 và màu `mau` dòng 85 PHẢI cùng độ dài với `DS_PHAN_HE` (lặp theo chỉ số, dòng 86-93).
- Tạo trang lười (lần đầu chọn): `TaoTrang` dòng 220-231; `ChonTrang` dòng 202-218.
- Ô tìm của palette chỉ lọc trang Tiện ích và `luoiKhac` (Chữa cháy, Thống kê) (dòng 98-104); trang khác thì nhảy về Quy trình.
- Menu ☰ tự liệt kê `DS_PHAN_HE` (dòng 176-183): không sửa thêm.

Thêm trang "Tính toán" = 4 chỗ sửa trong `BangChinh.cs`:
```csharp
public const string ..., TINH_TOAN = "Tính toán";                                  // dòng 22
static readonly string[] DS_PHAN_HE = { QUY_TRINH, TIEN_ICH, BO_TRI, CHUA_CHAY, THONG_KE, TINH_TOAN, THU_VIEN, LENH, CAI_DAT }; // dòng 48
string[] icon = { "📐", "🔧", "🔔", "💧", "📊", "🧮", "📚", "⌨", "⚙" };              // dòng 84 (+ 1 màu cùng vị trí ở dòng 85)
if (ten == TINH_TOAN) return new BangTinhToan(delegate(string t) { ChonTrang(t); }); // trong TaoTrang, dòng 220-231
```
Cách nhẹ hơn (1 dòng/thẻ, không thêm trang): thẻ trong `05_NEN_TANG/ui/PhanHe.cs` (mảng `CHUA_CHAY`, `THONG_KE`: `{ nhóm, mã tắt, tên, mô tả, lệnh }`, dòng 61-88)
hoặc `10_TIEN_ICH/ui/BangTienIch.cs:18-49`. Lệnh bắt đầu `#` là việc của giao diện, xử lý trong `BangTienIch.Chay` (dòng 144-155) — thêm `#tinhtoan` phải sửa hàm đó.

**PhanHe = lưới thẻ dùng lại được:** `new BangTienIch(string[][] THE, string[] NHOM, string[] NUT, string nhanDem, Action<string> moTrang)`
(`BangTienIch.cs:66`; dùng ở `BangChinh.cs:227-228`). Mỗi thẻ có tooltip "tên (mã): mô tả + Gửi: lệnh" sẵn (`BangTienIch.cs:57,102`).

### 2.2. PaletteSet riêng
Được. Mẫu tạo: `BangChinh.Mo` (`BangChinh.cs:28-46`): `new PaletteSet("TKPCCC - PCCC", new Guid("3E7A2C91-…"))`, `MinimumSize`, `Add`,
`DockEnabled`, `Dock`. Palette riêng cần GUID MỚI, một lệnh mở trong `ui/` với `[assembly: CommandClass]` của chính file (kiểu `BanQuyenUi.cs:9,15`).
Ưu: KHÔNG sửa file chung nào. Nhược: hai palette, người dùng phải gõ lệnh riêng; khuyến nghị gắn vào palette chính (mục 6).

### 2.3. Widget và màu (`05_NEN_TANG/ui/GiaoDien.cs`)
| Cần | Dùng | Dòng |
|---|---|---|
| 3 kiểu màu `toi` (mặc định) / `sang` / `claude` | `BangMau`, biến tĩnh `Xanh, XanhDam, XanhNhat, Nen, The, Vien, LuoiKe, ChuDam, ChuMo, Do, XanhLa, Cam` | 22-25, 111-137 |
| Đổi kiểu sống | control gốc phải `GiaoDien.DangMo.Add(this)` (như `BangChinh.cs:69`); đổi theo bảng ánh xạ màu cũ → mới | 27, 143-195 |
| Màu nhóm tươi cố định | `MauLa, MauCam, MauDuong, MauTim, MauDo, MauVang, MauHong, MauLuc, MauXam`; `MauNhom[]` | 38-42 |
| Phông | `Chu`, `Dam`, `Nho`, `To`, `NhoDam`, `Icon` | 30-36 |
| Lưới nút tròn biểu tượng | `LuoiNut()`, `NutLuoi(p, icon, chu, mau, viec)`, `XepLuoi(p, w)`, `RongDung(t)` | 76-107 |
| Nút bo góc | `NutBo(chu, mau)` | 406-436 |
| Ô tổng số nổi bật | `OTong(nhan).Dat(so, phu)` | 438-474 |
| Tab viên thuốc | `ThanhTab(string[] ten)`, sự kiện `DaChon` | 511-573 |
| Tiêu đề nhóm | `TieuDeNhom(chu, mau)` | 575-598 |
| Khung TRẠNG THÁI ✔/⚠/• | `KhungTrangThai.Dat(KhungTrangThai.D(DAT|CANH_BAO|TIN, chu), …)` | 600-625 |
| Bảng dòng | `Bang()`, `Cot(ten, rong, giua)` | 239-285 |
| Ô tìm có chữ gợi ý | `OTim(TextBox, goiY)` | 221-237 |
| Bọc lỗi giao diện | `An(Action)` → `MessageBox` | 357-362 |
| Cài đặt người dùng | `DocCaiDat(khoa, macDinh)`, `LuuCaiDat` (→ `CaiDat`, `%APPDATA%\TKPCCC\cai_dat.json`) | 197-202 |
- **Ô nhập số:** chưa có widget riêng; trang Báo cháy dùng `TextBox` + `Replace(',', '.')` + `InvariantCulture` (`09_PCCC/02_BAO_CHAY/ui/BangBoTri.cs:328-335`).
  Rủi ro: "1.200" kiểu Việt Nam sẽ đọc thành 1,2 (luật repo dùng `docSoVN` bên TS, `04_BACKEND/shared/src/bao_gia.ts`, chưa có bản C#).
- **Tooltip:** `System.Windows.Forms.ToolTip` (`BangTienIch.cs:57,102`; ô bảng: `BangLenh.cs:140,169-171`).
- Mẫu trang có tab + nút: `BangBoTri` (`09_PCCC/02_BAO_CHAY/ui/BangBoTri.cs:19-27,44-66,355-382`): mỗi tab một `FlowLayoutPanel` TopDown AutoScroll,
  `thanh.DaChon` ẩn/hiện, `XepLai` co nút theo bề rộng, `VisibleChanged` → đếm lại. Ghi `f.Text = "BoTri: n"` để `thu_gui.ps1` đọc (dòng 63).

### 2.4. Mẫu hiện hướng dẫn / tra cứu (`BangTraCuu`) — dùng cho nút "?"
`09_PCCC/02_BAO_CHAY/ui/BangTraCuu.cs:19-102`: đọc file `.md` cạnh DLL (thiếu thì ném lỗi "chạy lại build.bat"), tách bảng `|…|` thành
`DataGridView`, đoạn chữ thành `TextBox` chỉ đọc, ghi "Nguồn: <file>", mở `Form` KHÔNG chặn (`fm.Show()`, dòng 101), giữ một cửa sổ (`dang`, dòng 17-21).
Nút gọi: `GiaoDien.NutLuoi(cb, "\U0001F4D6", "Tra cứu TCVN", GiaoDien.MauDuong, delegate { BangTraCuu.Mo(); })` (`BangBoTri.cs:267`).
Nút "?" của hệ tính toán: tổng quát hoá thành `BangHuongDan.Mo(string fileMd)` đọc `01_TRI_THUC_TINH/NN_*.md` (cùng số phép tính).

### 2.5. Gọi lệnh từ nút
`GiaoDien.GuiLenh(lenh, choLenh, sau)` (`GiaoDien.cs:376-403`): `doc.SendStringToExecute("\x03\x03" + lenh, true, false, true)` (Esc hai lần huỷ lệnh dở),
trả focus về vùng vẽ; nếu có `choLenh` thì móc `CommandEnded/Cancelled/Failed` của đúng lệnh đó rồi chạy `sau()` ở `Application.Idle` (bản vẽ đã rảnh).
Chuỗi lệnh điền sẵn câu trả lời dấu nhắc bằng `\n`: `"PCCC_RAI\nBC_KHOI\nLoaiTran\n…"` (`BangBoTri.cs:345-350`).

### 2.6. Chọn đối tượng từ palette (khoá tài liệu)
- **Đường chuẩn (khuyên dùng):** palette KHÔNG tự `GetSelection`; gửi lệnh `PCCC_TT_*` (lệnh mới làm `GetSelection` + lọc + tính), lệnh ghi kết quả vào
  biến `public static` của `Lenh`, palette đọc trong `sau()`:
  ```csharp
  GiaoDien.GuiLenh("PCCC_TT_TAITRONG\n", "PCCC_TT_TAITRONG", delegate { ketQua.Text = Lenh.KetQuaTaiTrongCuoi; });
  ```
  Mẫu đang chạy: `BangBoTri.cs:345-350` đọc `Lenh.KetQuaRaiCuoi` (`09_PCCC/01_RAI_THIET_BI/cad/Rai.cs:1150,2456-2460`).
  Lợi: kịch bản accoreconsole trả lời được (`W x1,y1 x2,y2`, `L`), bản quyền chặn được, một bước Undo.
- **Đọc nhanh không cần người dùng chọn** (đếm, liệt kê layer): hàm `public static` trong Cad.dll tự `using (doc.LockDocument())` + transaction đọc
  (`DayBc.cs:277-295,298-318`: `DsLopBanVe`, `DemVung`; `15_THU_VIEN_BLOCK/ui/BangBlock.cs:155-163`). UI chỉ thấy thành viên `public` của Cad.dll
  (`GoiSpec`, các hàm `static` mặc định private đều không gọi được từ UI).
- **Theo vùng đang chọn sẵn (pickfirst):** `Document.ImpliedSelectionChanged` + `Editor.SelectImplied()` (`LenhBotChat.cs:51-63`).
- Khoá ghi có tên lệnh = một bước Undo riêng: `doc.LockDocument(DocumentLockMode.Write, "PCCC_SPEC", "PCCC_SPEC", false)` (`06_VE_TU_DONG_AI/cad/Spec.cs:168`).

---

## 3. Hạ tầng dùng lại

| Việc | Hàm / cách | Chỗ |
|---|---|---|
| Thư mục DLL | `Lenh.ThuMuc` (private static) | `Lenh.cs:81` |
| Đường về repo | `nguon_vat_tu.txt` cạnh DLL chứa `<repo>\07_CAD\..\03_DU_LIEU\vat_tu.json` (`build.bat:59`); `ThuMucBlockPccc` suy ra `<repo>\07_CAD\15_THU_VIEN_BLOCK\01_PCCC`, hỏng thì về cạnh DLL | `Lenh.cs:84-100` |
| File dữ liệu cạnh DLL | `build.bat` chép TỪNG file: `vat_tu.json`, `khoang_cach_rai.json`, `ong_nhanh_dn.json`, `chon-loai-dau-bao.md`, `mau-thuyet-minh-pccc.md`, `MOD_dau_bao_khoi_khoang_dam.md`, `ky_hieu.json`, `hinh_bc.json`, `cau_hinh_ban_quyen.json` | `build.bat:47-68` |
| Đọc JSON | `JavaScriptSerializer().DeserializeObject` + `Lay`, `LaySo`, `LayChu`, `D` | `Spec.cs:49-53`; mẫu `BangMb.cs:46-63` |
| Cài đặt người dùng | `CaiDat.Doc(khoa, macDinh)`, `CaiDat.Luu` — JSON phẳng chuỗi; biến môi trường `TKPCCC_CAI_DAT` cho test | `05_NEN_TANG/cad/CaiDat.cs:16-58` |
| Đơn vị bản vẽ → m | `HeSoMet(db)` (INSUNITS; Unitless đoán theo cửa có cánh / khổ); `KiemDonVi(doc)` đầu lệnh gõ tay (tự sửa INSUNITS sai, có báo); `TenDonVi(db)` | `Lenh.cs:269-346`; `05_NEN_TANG/cad/DonVi.cs:25,145,165` |
| Layer | `DamBaoLayer(db, tr, ten, mauAci)`; layer không in: `IsPlottable = false` | `Lenh.cs:239-250`; `TienIch.cs:327-329` |
| Kiểu chữ tiếng Việt | `DamBaoKieuChu(db, tr)` → `PCCC_ARIAL` (arial.ttf; `txt.shx` không có dấu) | `Lenh.cs:78,252-264` |
| Cao chữ mặc định | `LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001 / m` (từ `ky_hieu.json`) | `Spec.cs:85`; dùng ở `TienIch.cs:205,264` |
| Bảng trên bản vẽ | `Table` + `SetSize`, `MergeCells`, `TextStyleId`, `TextHeight`, `ContentColor`, `Columns[c].Width`, `GenerateLayout`; cao chữ mặc định `0.25 / HeSoMet(db)` | `BangMb.cs:67-128,147-152` |
| MText | `Contents`, `TextHeight`, `Attachment`, `Location`, `Width`, `LayerId`; thoát ký tự `E(s)` (`\\`, `{}`, `\n`→`\P`) | `BangMb.cs:236-244`; `09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs:288` |
| Hatch | `new Hatch(); SetDatabaseDefaults; LayerId; AppendEntity; SetHatchPattern(PreDefined, "ANSI31"); Associative=false; AppendLoop(Outermost, ids); EvaluateHatch(true)` — thứ tự: append vào bản vẽ TRƯỚC khi đặt mẫu | `TienIch.cs:605-641` |
| Tô đặc màu (bản đồ màu lux / dB) | **CHƯA có trong mã.** Cách làm theo mẫu Hatch trên: `SetHatchPattern(PreDefined, "SOLID")`, `Color = Color.FromRgb(r,g,b)` hoặc ACI, `Transparency = new Transparency(alpha)` (`Autodesk.AutoCAD.Colors`, có trong acdbmgd). `Solid` 3–4 đỉnh có dùng ở `15_THU_VIEN_BLOCK/01_PCCC/cad/ThuVien.cs:97`. Lưới ô màu nhiều nghìn hatch: cần thử hiệu năng | — |
| Vùng / phòng | `DinhPl(pl)`, `KinPl(pl)`, `TrongDaGiac(d, p)`, `DienTichDaGiac(d)`, `PlVung(d, lop)`, `DiemTrongMat(d)`; phòng quanh điểm `VungTaiDiem(db, tr, p, ho, out lyDo)`; dựng phòng từ vùng quét `MatChon(...)`; `VungTrongChon(db, ids)` | `Rai.cs:129,289,301,1153`; `07_KIEN_TRUC/cad/NhanVung.cs:2435,3317,3370,3382-3399` |
| Thiết bị theo mã | `DocDanhMuc()`, `TimMa`, `MaThietBi(br, bc)`, `MaTrongVung(db, tr, ids, dm)` (đếm như PCCC_BOC), `DemBanVe(db)` (public) | `Lenh.cs:203-213`; `09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs:261`; `BangMb.cs:31-43`; `15_THU_VIEN_BLOCK/cad/Block.cs:273` |
| Chọn thiết bị (lọc INSERT, Enter = cả bản vẽ) | `ChonThietBi(ed, tr, bc, loiNhac, caBanVe)` | `TienIch.cs:302-322` |
| Xuất PNG | `InAnh(GoiSpec g, o)`: `PublishToWeb PNG.pc3`, khổ định sẵn 640–1600 px, `BACKGROUNDPLOT=0`, tự dọn ảnh > 1 ngày ở `HangDoi.Goc\anh`; chỉ chạy trên bản vẽ ĐANG HIỆN (`CanDangHien`), ngoài transaction vẽ, sau commit | `Spec.cs:375-465,186-191,256-282` |
| | Dùng lại từ lệnh mới: dựng `GoiSpec` tối thiểu `{ Doc, Db }` (lớp lồng private của `Lenh`, `Spec.cs:25-41`) rồi `InAnh(g, {"hop":[x1,y1,x2,y2],"rong":1600})`; hoặc AI gọi op `anh` / `cad_anh`. Chưa thử đường này | — |
| | Bộ test xem ảnh: `DocAnh` đếm số giá trị byte (ảnh trắng = 1) | `04_KIEM_THU/chay_thu.ps1:54-63` |
| Thuyết minh | `PCCC_THUYETMINH`: đọc `## tiêu đề` + khối ```` ```text ```` của `mau-thuyet-minh-pccc.md` cạnh DLL, chèn MỖI HỆ MỘT CỘT **MText** trên layer `PCCC_THUYET_MINH` vào bản vẽ — KHÔNG ghi file | `BangMb.cs:172-253` |
| Ghi file cạnh DWG | `PCCC_BOC` ghi `<bản vẽ>_KL.json` cạnh DWG (`BocKhoiLuong.cs:426-427`) và POST lên runner web (dòng 414-418). Thuyết minh HTML của hệ tính toán làm theo kiểu này (`File.WriteAllText(..., Encoding.UTF8)`) | |
| Esc / quá hạn | `KiemEsc()` gọi thưa trong vòng lặp dài | `Lenh.cs:119-126` |
| Bỏ dấu để tìm | `Lenh.BoDau(s)` (public) | `Lenh.cs:216-222` |

---

## 4. Kiểm thử

### 4.1. Cấu trúc `04_KIEM_THU/chay_thu.ps1` (2 296 dòng, một file)
1. Build Cad.dll + UI.dll + `ThuBlockDong.dll` ra `%TEMP%\tkpccc_thu_xxxxxxxx` bằng `csc` cùng glob với `build.bat` (dòng 9-31). UI.dll chỉ KIỂM BIÊN DỊCH (dòng 20).
2. Đặt môi trường thử: `TKPCCC_CAI_DAT` → file tạm (dòng 13), `TKPCCC_RAI_MOT_BUOC=1` (dòng 15); chép dữ liệu cạnh DLL tạm TỪNG FILE (dòng 44-48);
   `nguon_vat_tu.txt` trỏ bản chép tạm (dòng 50-52).
3. Mỗi nhóm kiểm = mảng dòng kịch bản → `kbN.scr` (ASCII) → `Start-Process accoreconsole.exe /s kbN.scr /l en-US` (`/i <dwg>` nếu mở bản vẽ có sẵn),
   `-WorkingDirectory $T`, `WaitForExit(180000)` quá giờ thì `Stop-Process` (dòng 70-91) → đọc output UTF-16 (dòng 91) → so regex:
   `$can = @(@('regex', 'mô tả'), …)` + vòng `DAT`/`LOI` (dòng 93-118), hoặc `Kiem (điều kiện) "mô tả"` (dòng 140, 513).
   Tách đoạn theo mốc LISP `(princ "\n==D67H==")` rồi `CaD`, `CaRv` (dòng 1543, 1769, 1782). Kết quả spec đọc `*.kq.json` (`DocKq`, dòng 512).
4. Cuối: `if ($loi) { exit 1 } else { 'TAT CA DAT' }` (dòng 2296).

### 4.2. Thêm nhóm kiểm cho lệnh mới
Mẫu tối thiểu (chép kiểu nhóm `kbd.scr`, dòng 1760-1798):
```powershell
$kbT = @('INSUNITS','4','NETLOAD',"`"$T\TKPCCC.Cad.dll`"",'RECTANG','0,0','10000,8000',
         'PCCC_TT_TAITRONG','W','-1,-1','10001,8001','', '_.QSAVE')
$kbT -join "`r`n" | Set-Content -Encoding ascii "$T\kbtt.scr"
$pT = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbtt.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbtt.out.txt"
if (-not $pT.WaitForExit(180000)) { Stop-Process -Id $pT.Id -Force }
$oT = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\kbtt.out.txt")) -replace "`0", ''
Kiem ($oT -match 'PCCC_TT_TAITRONG m2=80\b') 'PCCC_TT_TAITRONG: phong 10 x 8 m doc dung 80 m2'
```
Quy ước: mỗi lệnh in MỘT dòng máy đọc được `"[TKPCCC] PCCC_X khoa=gia_tri …"` (`TienIch.cs:3`, `BangMb.cs:168,251`); số dạng InvariantCulture.
Tìm theo `Command: PCCC_X`, không theo tên trần (SKILL `tkpccc-cad-console` mục "Đọc kết quả").

### 4.3. Giới hạn accoreconsole
- Không nạp được DLL tham chiếu `acmgd` ⇒ không có palette, `PaletteSet`, `Autodesk.AutoCAD.Internal.Utils.SetFocusToDwgView`, phím tắt (`build.bat:71`, `Lenh.cs:57-66`).
- Không vòng lặp thông điệp ⇒ không timer, cầu nối MCP tắt (`Lenh.cs:57`). Không tự nạp bundle (README.md:128).
- Chọn: không chọn bằng toạ độ điểm; dùng `L`, `W x1,y1 x2,y2` (sau `_.ZOOM _E`), Enter; `GetEntity` KHÔNG trả lời được; `SingleOnly` kết thúc ngay sau `L`
  (`00_QUAN_LY_DU_AN/TIEN_DO.md:1377`). Đặt `OSMODE 0` trước lệnh cần điểm chính xác (TIEN_DO.md:1386).
- `EXTMIN/EXTMAX` không cập nhật (`DonVi.cs:24`). `TEXT` không thêm dòng trống; `MINSERT` thứ tự riêng (SKILL "Viết kịch bản .scr").
- `-PLOT` ra PNG chạy được; `Editor.Command` chạy được (TIEN_DO.md:1381-1382).

### 4.4. `thu_gui.ps1`, `thu_mcp.ps1`
- `thu_gui.ps1` (dòng 1-60, 187-222): từ chối chạy nếu có `acad` đang mở; chép DLL từ BUNDLE (phải `build.bat` trước) ra thư mục tạm, gỡ tạm liên kết
  `ApplicationPlugins` rồi trả lại; mở AutoCAD thật, NETLOAD, gõ `PCCC`, `PCCC_BLOCK`, `PCCC_BOTRI`, `PCCC_TIENICH`, plugin YouTube/Bot, `PCCC_DAT ?`, phím tắt `PHX`;
  đọc chữ cửa sổ con bằng UI Automation + `EnumChildWindows`: `The: n` (Quy trình = 8, dòng 199), `Block: n`, `Lenh: n` (= số `new[] { "PCCC` trong Lenh.cs, dòng 213),
  `BoTri: n`, `TienIch: n` (dòng 196-220). Trang Tính toán mới muốn được kiểm thì ghi `Text = "TinhToan: n"` và thêm 1 regex + 1 `Kiem` ở đây.
- `thu_mcp.ps1`: build Mcp.exe + Cad.dll (cùng glob, dòng 9-18), giả hàng đợi, kiểm `tools/list` = `cad_tt,cad_chay,cad_anh` (dòng 51). Lệnh mới không ảnh hưởng
  trừ khi thêm công cụ MCP.

### 4.5. Biên dịch thử chỉ một tập file ra thư mục tạm
- **Cả plugin + hạng mục mới (bắt buộc khi có mã `Autodesk.*`):** `partial class Lenh` dựa vào helper ở nhiều file ⇒ phải biên dịch CẢ glob. Lệnh (sao từ `chay_thu.ps1:9,17-19`):
  ```powershell
  $GOC='<gốc repo hoặc worktree>'; $FW="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"; $ACAD='C:\Program Files\Autodesk\AutoCAD 2021'
  $cs=@(Get-ChildItem "$GOC\07_CAD\??_*\cad\*.cs","$GOC\07_CAD\??_*\??_*\cad\*.cs" | % FullName)
  & "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$env:TEMP\tt\TKPCCC.Cad.dll" /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" `
    /r:"$FW\System.Web.Extensions.dll" /r:System.Core.dll /r:System.Management.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll $cs "$GOC\07_CAD\05_NEN_TANG\chung\HangDoi.cs"
  ```
  `$GOC` suy từ vị trí script (`chay_thu.ps1:6`) ⇒ chạy `chay_thu.ps1` NẰM TRONG worktree là build mã worktree. `build.bat` trong worktree / `\Temp\` không gọi
  `cai_dat.bat /lai` (`build.bat:141-143`) nên không chiếm liên kết AutoCAD thật.
- **Chỉ lõi tính thuần (không `Autodesk.*`):** kiểu `thu_bot.ps1` / `thu_ban_quyen.ps1`: `csc /target:exe ThuTinhToan.cs <các file lõi>` rồi chạy exe
  (`04_KIEM_THU/thu_bot.ps1:8-13`; `thu_ban_quyen.ps1:17-20` biên dịch `BanQuyen.cs` — file Cad.dll nhưng không đụng AutoCAD ngoài `#if`).
  Điều kiện: file lõi KHÔNG `using Autodesk.*`, KHÔNG là `partial class Lenh`, chỉ `System.*`. Chạy trong vài giây, không cần AutoCAD.

---

## 5. Ràng buộc C# 5 và bẫy đã gặp

| Bẫy | Cách tránh | Nguồn |
|---|---|---|
| csc .NET Framework = C# 5: không `$""`, `?.`, `nameof`, `out var`, `=>` thuộc tính, `default` trần | viết kiểu cũ; `delegate { }`, lambda thường được | `Lenh.cs:3`; SKILL `tkpccc-cad-console` "Ràng buộc biên dịch" |
| `Exception` trùng tên `Autodesk.AutoCAD.Runtime.Exception` | luôn `System.Exception` | SKILL; vd `Lenh.cs:121` |
| Mã có tiếng Việt | `/codepage:65001` (đã trong build/test); file `.cs` UTF-8 | `build.bat:42` |
| `.bat`, `.ps1` | chỉ ASCII (PowerShell 5.1); kịch bản `.scr` `Set-Content -Encoding ascii` | `chay_thu.ps1:2,87` |
| `eWrongDatabase` khi tạo đối tượng trong database khác / bản vẽ nền | tạm `HostApplicationServices.WorkingDatabase = db` trong `try/finally` | `Spec.cs:160-183`; `Block.cs:388`; `ThuVien.cs:138,176` |
| Palette / sự kiện ghi bản vẽ không khoá | `using (doc.LockDocument())` (lệnh thường đã có khoá sẵn) | `DayBc.cs:282`; `BangBlock.cs:160`; `Dam.cs:225,249` |
| Đọc bản vẽ trong sự kiện lệnh khi bản vẽ còn bận | đợi `Application.Idle` (đã có trong `GuiLenh`) | `GiaoDien.cs:390-395` |
| Esc giữa lệnh dài | ném lỗi trong transaction để không commit (`KiemEsc`) | `Lenh.cs:118-126` |
| Sự kiện AutoCAD ném lỗi ra ngoài | bọc `try/catch` rỗng | `LenhBotChat.cs:55-62` |
| `DBText` căn giữa ở database phụ lệch tâm | dùng `MText` `MiddleCenter` | SKILL "Bẫy API" |
| `Table` kế thừa `BlockReference` | quét block phải bỏ `Table` | SKILL; `TienIch.cs:314` |
| `PromptKeywordOptions` tự nối `[A/B] <mặc định>` | không tự viết lại | SKILL; `Dam.cs:215` |
| Block thư viện vẽ theo mm | nhân `0.001 / HeSoMet(db)` | SKILL |
| INSUNITS sai (inch vẽ mm) | `KiemDonVi(doc)` đầu lệnh gõ tay, trước mọi phép đổi m | `Lenh.cs:296-332` |
| UI.dll gọi Cad.dll | chỉ thành viên `public`; `GoiSpec` và helper `static` mặc định private | `build.bat:77`; `Spec.cs:25` |
| `PCCC_*` trong tài liệu | phải là lệnh / layer có thật (`kiem_lien_ket.py`) | `09_SCRIPTS/kiem_lien_ket.py:212-216` |
| Bash của Claude mất `\` trong heredoc; lệnh > ~8000 ký tự bị cắt | ghi file bằng Write rồi chạy | TIEN_DO.md:1395,1399 |
| PowerShell: `$a` đè `$A`; hàm trả 1 object thì `.Count` là `$null` | tên biến khác hẳn; bọc `@(...)` | `chay_thu.ps1:8`; TIEN_DO.md:1404 |

---

## 6. Đề xuất đặt hệ tính toán vào plugin (ít sửa file chung nhất)

### 6.1. Bố trí mã (theo cây đã lập ở worktree)
```
19_TINH_TOAN_PCCC/
  03_DU_LIEU_TINH/              bảng số JSON (không phải cad/ui -> không vào DLL)
  04_KIEM_THU_TINH/             thu_tinh_toan.ps1 + ThuTinhToan.cs (KHÔNG đặt trong thư mục tên cad/ui)
  05_NEN_TANG_TINH/cad/         KhungTinh.cs   : partial class Lenh - quét vùng chung, đọc phòng/chữ/block, phiếu kết quả, bảng, bản đồ màu, HTML
                                SoCanCu.cs     : lõi thuần (namespace TKPCCC.TinhToan, chỉ System.*) - bước tính {công thức, ký hiệu, số thay, kết quả, căn cứ}
                   /ui/         BangTinhToan.cs: trang palette (lưới thẻ phép tính), BangHuongDan.cs: nút ? (tổng quát BangTraCuu), CommandClass riêng nếu cần
  06_TAI_TRONG_CHAY/cad/        LoiTaiTrong.cs (thuần, test ngoài AutoCAD) + LenhTaiTrong.cs (partial class Lenh, [CommandMethod("PCCC_TT_TAITRONG")])
                   /ui/         (chỉ khi cần bảng nhập riêng)
  07_… 18_…                     cùng khuôn
```
- **Lệnh:** `partial class Lenh` (namespace `TKPCCC`) — được đăng ký sẵn nhờ `Lenh.cs:22`, dùng thẳng mọi helper ở mục 3, không cần `CommandClass` mới.
  Tên `PCCC_TT_<PHEP>` (vd `PCCC_TT_TAITRONG`, `PCCC_TT_THOATNAN`, `PCCC_TT_DORoi` → viết hoa `PCCC_TT_DOROI`): tự được bản quyền chặn, khớp regex đếm của `thu_gui.ps1`.
  Thêm một lệnh mở trang: `PCCC_TINHTOAN` trong `ui/` (mẫu `KhoiDongUi.cs:29-32`, nhưng đặt ở file mới với lớp + `[assembly: CommandClass]` riêng để KHÔNG sửa `KhoiDongUi.cs`).
- **Lõi tính:** lớp tĩnh thuần `TKPCCC.TinhToan.*` (không `Autodesk.*`), trả danh sách bước có căn cứ ⇒ cùng một dữ liệu sinh: dòng lệnh `[TKPCCC] …`, bảng trên bản vẽ,
  thuyết minh HTML, nút ?. Test bằng `thu_tinh_toan.ps1` (exe nhỏ, giây) + một nhóm accoreconsole cho phần quét vùng.
- **Quét vùng (yêu cầu 4 của người dùng):** nút trên trang gửi `PCCC_TT_*` qua `GuiLenh(…, choLenh, sau)`; lệnh `GetSelection` có `SelectionFilter`
  (LWPOLYLINE phòng, TEXT/MTEXT tên phòng, INSERT thiết bị…) + `UsePickSet`; số không đọc được thì `PromptDoubleOptions` có `DefaultValue` theo tiêu chuẩn
  (mẫu `BangMb.cs:147-152`). Kết quả về palette qua biến `public static` của `Lenh`.
- **Dữ liệu cạnh DLL:** đọc `03_DU_LIEU_TINH/*.json` bằng đường repo suy từ `nguon_vat_tu.txt` (như `ThuMucBlockPccc`, `Lenh.cs:84-100`), không thấy thì cạnh DLL.
  Bản phát hành (không có repo) vẫn cần `build.bat` chép ⇒ một dòng `copy` (xem 6.2).

### 6.2. File chung BẮT BUỘC sửa (và sửa gì)
| File | Sửa gì | Bắt buộc vì |
|---|---|---|
| `05_NEN_TANG/cad/Lenh.cs` | thêm dòng `new[] { "PCCC_TT_…", "việc", "cách dùng" }` vào `DS_LENH` (dòng 143-186) cho mỗi lệnh + `PCCC_TINHTOAN` | PCCC_HELP, tìm lệnh, phím tắt (`BangLenh.cs:50`), đếm `thu_gui.ps1:213` |
| `TKPCCC.bundle/PackageContents.xml` | mỗi lệnh một `<Command Local=… Global=… />` (dòng 13-57) | bundle khai lệnh; `kiem_lien_ket.py:208-211` |
| `05_NEN_TANG/ui/BangChinh.cs` | hằng `TINH_TOAN` (dòng 22), phần tử trong `DS_PHAN_HE` (48), `icon` (84), `mau` (85), một nhánh `TaoTrang` (220-231) | trang Tính toán trong palette chính |
| `build.bat` | MỘT dòng chép dữ liệu, vd `copy /y "%~dp019_TINH_TOAN_PCCC\03_DU_LIEU_TINH\*.json" "%OUT%\" >nul` (+ `01_TRI_THUC_TINH\*.md` nếu nút ? đọc cạnh DLL) — đặt sau dòng 68 | bản phát hành không có repo |
| `00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md` | mục 4.8 bảng lệnh tính toán; mục 6 layer mới (`PCCC_TT_*`) | luật README.md:19 |
| `README.md` (07_CAD) | dòng `19_TINH_TOAN_PCCC/` trong cây (sau dòng 47) + dòng "Hạng mục ↔ trang palette" (49) + 1 dòng bảng "Sửa gì thì vào đâu" | luật `07_CAD/CLAUDE.md` |

Không cần sửa: `build.bat` phần gom mã (tự gom), `BanQuyen.cs` (tên `PCCC*` tự chặn), `KhoiDongUi.cs` (lệnh mở trang để file riêng), `GiaoDien.cs` (đủ widget),
`chay_thu.ps1`/`thu_mcp.ps1` (glob tự gom mã mới; tự biên dịch được).
Tuỳ chọn (nên làm khi ổn định): 1 lời gọi `thu_tinh_toan.ps1` + 1 nhóm accoreconsole trong `chay_thu.ps1` (để cổng `TAT CA DAT` bắt buộc phủ hệ tính toán;
nếu chép dữ liệu tạm thì thêm dòng `Copy-Item` cạnh dòng 44-48); 1 regex `TinhToan: n` trong `thu_gui.ps1` (dòng 196, 220).

### 6.3. Thứ tự gợi ý
1. `05_NEN_TANG_TINH` (sổ căn cứ thuần + `thu_tinh_toan.ps1`) → 2. một phép tính mẫu đầu-cuối (quét vùng → tính → bảng + dòng `[TKPCCC]` → HTML)
→ 3. trang palette + nút ? → 4. sửa 6 file chung ở 6.2 trong MỘT commit gộp, khi phiên cây chính rảnh (tránh xung đột: `Lenh.cs`, `BangChinh.cs`, `chay_thu.ps1`
đang có phiên khác sửa).

---

## Rủi ro, khoảng trống
- **Xung đột merge:** `Lenh.cs` (DS_LENH), `BangChinh.cs`, `PackageContents.xml`, `chay_thu.ps1` là file nóng; worktree `tinh-toan-pccc` phải gom các sửa này vào cuối.
- **UI không test tự động được** ngoài `thu_gui.ps1` (cần đóng hết AutoCAD). Giữ UI mỏng, xử lý ở `cad/`.
- **Bản quyền:** phép tính làm hoàn toàn trong UI sẽ lọt chặn; mọi phép tính nên qua lệnh `PCCC_TT_*` hoặc kiểm `BanQuyen.ChoChay()`.
- **Số kiểu Việt Nam** ("1.200") chưa có hàm đọc C#; cần một hàm tương đương `docSoVN` trong lõi chung trước khi có ô nhập số.
- **Bản đồ màu** (lux, dB) bằng Hatch SOLID/Transparency: chưa có mã mẫu trong repo, hiệu năng với lưới dày chưa thử; `InAnh` chỉ chạy trên bản vẽ đang hiện.
- **`InAnh` gắn `GoiSpec`:** dùng lại từ lệnh mới cần dựng `GoiSpec` tối thiểu — chưa thử; nếu không ổn phải tách hàm ở `06_VE_TU_DONG_AI/cad/Spec.cs` (thêm 1 file chung).
- **Glob hai cấp:** không lồng thêm cấp `cad/` thứ ba; không để file `.cs` thử trong thư mục tên `cad`/`ui`.
- Chưa đọc: `PhanHe`/`BangTienIch` chi tiết vẽ thẻ (`TheNho`), `BangAdim`, `Cau.cs`, `HangDoi.cs`; chưa chạy build hay test (theo lệnh của việc).
