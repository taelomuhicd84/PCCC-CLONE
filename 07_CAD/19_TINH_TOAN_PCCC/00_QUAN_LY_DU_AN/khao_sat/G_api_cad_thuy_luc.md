# Khảo sát G — API plugin 07_CAD hiện tại phục vụ THỦY LỰC + SƠ ĐỒ KHÔNG GIAN 3D

Khảo sát chỉ đọc, 07/12/2026. Đường dẫn tương đối từ `07_CAD/` (trừ khi ghi khác). Bổ sung cho `A_kien_truc_plugin.md`, `B_api_quet_vung.md` (01/12):
chỉ ghi phần LIÊN QUAN thủy lực + 3D và phần ĐÃ ĐỔI so với A/B. Số dòng theo cây làm việc 07/12 (có sửa chưa commit ở `Lenh.cs`, `Rai.cs`, `NhanVung.cs`, `BangChinh.cs`, `KhoiDongUi.cs`, `build.bat`, `chay_thu.ps1`: có thể lệch vài dòng).


## 1. Nhận diện thiết bị nước trên bản vẽ (đầu phun, tủ HVT, van, bơm)

**Mã vật tư** (`03_DU_LIEU/vat_tu.json`, đường dẫn gốc repo): `SPR_DAU_UP/DOWN/SIDE` (dòng 38–40), van `SPR_VAN_BD`, `SPR_CTDC`, `SPR_VAN_KT`, `SPR_VAN_OSY_DN65…150`, `SPR_VAN_XK` (41–49),
`HVT_TU`, `HVT_VAN_CHAN`, `HVT_VAN_1C` (51–53), `NUOC_TRU`, `NUOC_TIEP`, `NUOC_BOM_DIEN/DIESEL/BU`, `NUOC_TU_DK`, `NUOC_BINH_AP` (55–61), ống `ONG_DN25…150` (70–78, KHÔNG có `ONG_DN20`), `BE_NUOC` (91, loai `khac`).
Trường mỗi mã chỉ `ma, ten, dvt, he, loai, ky_hieu` ⇒ **không có K đầu phun, áp suất, lưu lượng, Hazen-Williams C, đường kính trong** (giữ kết luận B mục c; chưa đổi).

**block_alias.json** (`15_THU_VIEN_BLOCK/01_PCCC/block_alias.json`, 34 byte): chỉ `{"ĐẦU BÁO CHÁY":"BC_KHOI"}` ⇒ hiện KHÔNG có alias nào cho đầu phun / tủ HVT / bơm.
Bản vẽ ngoài (block tên tùy ý) phải gán bằng `PCCC_GAN` trước khi thủy lực nhận ra.

**Hàm nhận diện** (`09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs`, không đổi số dòng so với B):
| Hàm | Dòng | Ghi chú cho thủy lực |
|---|---|---|
| `static string MaThietBi(BlockReference br, BoiCanh bc)` | 261–278 | thứ tự: attribute `MA_VT` (`TAG_MA`, `05_NEN_TANG/cad/Lenh.cs:76`) > alias "tên\|trạng thái" block động > tên block là mã `loai=block` > alias tên |
| `class BoiCanh { Tr, Dm, Alias, Khu, HeSo, Kq, CoTb }` | 201–219 | dựng tối thiểu `new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias() }` (mẫu `09_PCCC/03_CHUA_CHAY/cad/Tuyen.cs:315`) |
| `static Dictionary<string,string> DocAlias()` | 31–38 | đọc `block_alias.json` ở `ThuMucBlockPccc` |
| `static string ChungLoai(BlockReference br)` | 48–61 | Visibility / Lookup — có thể mang loại đầu phun (K80/K115…) nếu block động có trạng thái đó |
| `static string TenBlock(BlockReference, Transaction)` | 40–44 | |
| `static void Duyet(Entity e, Matrix3d tf, int sau, int nhan, BoiCanh bc)` | 280–323 | ĐẾM: có `p = br.Position.TransformBy(tf)` (dòng 293) nhưng chỉ ghi vào `Kq.ViTri` dạng chuỗi khoá chống trùng, không trả danh sách vị trí ⇒ cần biến thể trả `{ma, P WCS, goc, id}` cho đồ thị thủy lực; bỏ layer `PCCC_SODO*` (dòng 284) |

**Plugin đặt thiết bị ghi gì:** `ChenThietBi(Database db, Transaction tr, VatTu v, Point3d p, double k, double goc)` (`06_VE_TU_DONG_AI/cad/Spec.cs:590–612`):
- block thư viện tên = mã (`bt[v.ma]`), tỉ lệ `k = 0.001 / HeSoMet(db)` (block vẽ theo mm), layer **`PCCC_<he>`** (`PCCC_SPR`, `PCCC_HVT`, `PCCC_NUOC`) màu `MauHe(he)`
  (`05_NEN_TANG/cad/Lenh.cs:232–240`: SPR 5 xanh dương, HVT 3 xanh lá, NUOC 4 cyan), attribute `MA_VT = mã`.
- **KHÔNG XData, KHÔNG cao độ** (Point3d Z theo điểm đầu vào, mọi nơi gọi truyền Z = 0), không K/áp suất.
- Nơi gọi: op `dat` (`Spec.cs:618–630`), `PCCC_DAT` (`15_THU_VIEN_BLOCK/01_PCCC/cad/DatThietBi.cs:50`), `PCCC_RAI` (`09_PCCC/01_RAI_THIET_BI/cad/Rai.cs:996,1026,2439`),
  tia (`Tia.cs:80`), sơ đồ nguyên lý (`09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs:191`, layer bị đổi sang `PCCC_SODO*` nên không bị đếm là thiết bị thật).
- XData duy nhất trong plugin: app `TKPCCC_DAM` của dầm (`09_PCCC/06_DAM/cad/Dam.cs:44–171`: `DocDam`, `DangKyAppDam` 64, `GhiDam` 108) — mẫu để ghi tham số thủy lực (K, cao độ, nút) vào đầu phun / ống.

## 2. Ống: vẽ, DN, layer, cao độ

| Việc | Ở đâu | Ghi gì |
|---|---|---|
| op `ong` (spec) | `06_VE_TU_DONG_AI/cad/Spec.cs:632–638` `OpOng` | `Polyline` 2D (`TaoPline`, `Spec.cs:524–533`, `AddVertexAt(Point2d)` ⇒ **Z mất**), layer `PCCC_<mã>` vd `PCCC_ONG_DN50`, màu theo hệ (ONG → `MauHe("ONG")`) |
| `PCCC_ONG` (gõ tay) | `15_THU_VIEN_BLOCK/01_PCCC/cad/DatThietBi.cs:56–103` `VeOng` | như trên, đặt layer hiện hành, in `[TKPCCC] PCCC_ONG <mã> doan= m=` |
| op `tuyen` (spec) | `09_PCCC/03_CHUA_CHAY/cad/Tuyen.cs:201–262` `OpTuyen` | kiểu `noi_tiep / tia / xuong_ca / cot / nhanh`, MỘT mã cho cả tuyến; `nhan:true` ghi chữ DN (`NhanDoan` 164) |
| `PCCC_TUYEN` (gõ tay) | `Tuyen.cs:265–375` `TuyenTay` | chọn đầu phun (INSERT, lọc `MaThietBi`) + ống chính (`SingleOnly`) + điểm ống góp; `TuDong` ⇒ mỗi đoạn DN theo số đầu phun phía sau |
| Đếm đầu phun phía sau đoạn | `TuyenXuongCa(ps, truc, tu, qua, saiSo, List<int> dem)` `Tuyen.cs:65–123` | `dem[i]` = số đầu phun sau đoạn i — CHỈ lúc vẽ, không lưu lên đối tượng |
| Bảng DN | `BangDn(muc, out ten)` `Tuyen.cs:407–423` đọc `ong_nhanh_dn.json` CẠNH DLL (`ThuMuc`); `MaDn(dm, bang, soDau, thay)` 425–437 | mức `Den05`/`Tren05`; `_nguon` ghi "Bảng người dùng gửi 16/11/2026 … chưa ghi số hiệu điều khoản" (`03_DU_LIEU/ong_nhanh_dn.json:2`) ⇒ CHƯA CÓ NGUYÊN VĂN; DN20 không có trong `vat_tu.json` ⇒ tự lên DN25 |
| Chữ DN | `ChuDn(tr, ms, a, b, chu, cao, lop)` `Tuyen.cs:440–455`: MText "DN50", layer `PCCC_NHAN` (`Rai.cs:23`), song song đoạn | chữ không gắn với đoạn (không handle, không XData) |
| Plugin biết DN của đoạn | **chỉ qua tên layer** `PCCC_ONG_DNxx` (`Duyet` `BocKhoiLuong.cs:317–322`: `TimMa(dm, e.Layer.Substring("PCCC_".Length))`, `loai == "tuyen"`) | ống bản vẽ ngoài (layer tự đặt) ⇒ không nhận; chữ DN ngoài không đọc |
| Cao độ ống | **KHÔNG lưu** ở đâu (Polyline 2D, không XData, không attribute) | ống đứng, chênh cao: phải viết mới |
| Đồ thị mạng ống (nút, nhánh, nguồn → đầu phun) | **KHÔNG có hàm đọc lại**; chỉ dựng lúc vẽ | viết mới (B mục d, vẫn đúng) |

## 3. Đơn vị, toạ độ, hình học dùng chung (số dòng ĐÃ ĐỔI so với A/B)

`05_NEN_TANG/cad/Lenh.cs` có 7 dòng mới (dòng `DS_LENH` của `PCCC_TT20*`, xem mục 6) ⇒ từ dòng 190 trở đi lệch +7: `DocDanhMuc` 210, `TimMa` 217, `BoDau` 223 (public),
`MauHe` 232 (mặc định 30 cam cho ống/dây), `DamBaoLayer(db, tr, ten, mau)` 246, `DamBaoKieuChu(db, tr)` 259, `HeSoMet(db)` 276, `KiemDonVi(doc)` 308, `TenDonVi(db)` 341;
không đổi: `CommandClass` 22, `partial class Lenh` 74, `TAG_MA` 76, `TIEN_TO_LAYER = "PCCC_"` 77, `ThuMuc` 81, `ThuMucBlockPccc` 84–99, `KiemEsc` 119, `Chay` 132, `DS_LENH` 143.
`07_KIEN_TRUC/cad/NhanVung.cs` lệch ≈ +40…+200 dòng so với B (phiên VUNG_LOIVUNG đang sửa, chưa commit; file mới `07_KIEN_TRUC/cad/NetHinh.cs`): `DiemTrongMat` 2104, `DienTichDaGiac` 2475,
`VungTaiDiem` 3478, `PlVung` 3531, `MatChon` 3543 (bản đủ 3560), `VungCoSan` 3862, `PhongThat` 3930. ⇒ 19_ chỉ GỌI theo tên, không trích số dòng vào mã.

| Việc | Hàm (chữ ký) | file:dòng |
|---|---|---|
| Hệ số đơn vị → m | `static double HeSoMet(Database db)`: Meters 1, Millimeters 0,001…; Unitless ⇒ `HeSoUnitless` đoán theo cửa có cánh / khổ + cảnh báo một lần | `05_NEN_TANG/cad/Lenh.cs:276–300`; `05_NEN_TANG/cad/DonVi.cs:165` |
| Sửa INSUNITS đầu lệnh gõ tay | `static void KiemDonVi(Document doc)` | `Lenh.cs:308` |
| Toạ độ | thiết bị: `br.Position` (WCS, Z thường 0); điểm hỏi người dùng: `r.Value.TransformBy(ed.CurrentUserCoordinateSystem)` (mẫu `DatThietBi.cs:50`, `Tuyen.cs:309`) | — |
| Điểm trong đa giác | `static bool TrongDaGiac(List<Point2d> d, Point2d p)` | `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs:129` |
| Đỉnh / kín polyline | `DinhPl(Polyline)`, `KinPl(Polyline)` (cung coi là đoạn thẳng) | `Rai.cs:289, 301` |
| Vùng `PCCC_VUNG` | `VungCoSan(Database)` (cả bản vẽ), `VungTrongChon(Database, ObjectId[])` | `NhanVung.cs:3862`; `Rai.cs:1153` |
| Phòng quanh điểm / từ khung | `VungTaiDiem(db, tr, p, ho, out lyDo)`, `MatChon(...)` + `PhongThat(mat, m, aMin, rongMin)` | `NhanVung.cs:3478, 3543/3560, 3930` |
| Khung quét → hộp | mẫu `CrossingOrWindowSelectedObject.GetPickPoints()` → `double[] hopChon` | `Rai.cs:1491–1502` |
| Chọn thiết bị (INSERT, Enter = cả bản vẽ) | `ChonThietBi(Editor ed, Transaction tr, BoiCanh bc, string loiNhac, bool caBanVe)` → `List<KeyValuePair<ObjectId,string>>` | `10_TIEN_ICH/cad/TienIch.cs:308` |
| Đếm cả bản vẽ theo mã | `public static Dictionary<string,double> DemBanVe(Database db)` | `15_THU_VIEN_BLOCK/cad/Block.cs:273` |
| Lọc đầu phun theo cụm vùng | `LocDauPhun(dau, vung, ke, out bo, out soNhom)` | `09_PCCC/03_CHUA_CHAY/cad/Tuyen.cs:378` |
| Mặc định ký hiệu (cao chữ…) | `NhomKyHieu("chu")` đọc `ky_hieu.json` | `06_VE_TU_DONG_AI/cad/Spec.cs:85` |

## 4. Vẽ lên bản vẽ (2D + 3D)

| Cần | Có sẵn | file:dòng |
|---|---|---|
| Layer | `DamBaoLayer(db, tr, ten, mauAci)`; layer không in `IsPlottable=false` (mẫu `TienIch.cs` A mục 3) | `Lenh.cs:246` |
| Kiểu chữ có dấu | `DamBaoKieuChu(db, tr)` → `PCCC_ARIAL` | `Lenh.cs:259` |
| Polyline 2D | `TaoPline(List<Point3d>, bool kin, ObjectId layer)` — **bỏ Z** (`AddVertexAt(Point2d)`) | `Spec.cs:524–533` |
| MText | `TaoChu(GoiSpec g, p, t, cao, gocDo, giua, layer)` (cần `GoiSpec`); không cần gói: mẫu `ChuDn` | `Spec.cs:534–545`; `Tuyen.cs:440–455` |
| Kích thước | `VeKt(GoiSpec g, a, b, cach, cao, layer)`, `DamBaoKieuKt(db, tr)` (`PCCC_KT`) | `Spec.cs:565–575, 547–563` |
| Linetype | `DamBaoNet(GoiSpec g, ten)` nạp từ `acadiso.lin` | `Spec.cs:577–588` |
| Block ký hiệu | `ChenThietBi(db, tr, v, p, k, goc)` (mục 1); nạp block thư viện `PCCC_Blocks.dwg`: `FileThuVien` | `Spec.cs:590`; `Lenh.cs:101` |
| Bảng `Table` | `09_PCCC/05_THONG_KE/cad/BangMb.cs` (`MaTrongVung` 31, dựng Table 67–128) — số dòng chưa đổi so với A | A mục 3 |
| Sơ đồ nguyên lý (2D, xếp tầng theo `cot` mm) | op `so_do` (`he:"spr"`), `09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs` (`LAYER_SO_DO = "PCCC_SODO"` 17); tầng cách đều `h` 3000, KHÔNG theo cao độ thật | `01_TRI_THUC_VE/ve/so-do-nguyen-ly.md:19–28` |
| **Vẽ 3D trong plugin chính** | **KHÔNG CÓ** ở mọi `0x_`–`18_` (grep `Polyline3d|Solid3d|ViewDirection|VPOINT|SWISO` chỉ ra `NhanVung.cs:517` là ĐỌC `Polyline3d`) | — |
| Vẽ 3D có sẵn (ở 20_) | `public static int VeSoDo3DCad20(Database db, Transaction tr, MoHinh3D20 mh, Point3d gocDich)`: khung dây bằng `Line` 3D (Z = cao độ × 1/m), màu RGB theo vai trò ống / vận tốc, MText nhãn, layer `LOP_TT20_3D`, `LOP_TT20_VUNG_CD`; không đặt view isometric | `20_Tinh_PCCC/05_NEN_TANG_TINH/cad/VeKetQua20.cs:183–468` |

**Quy ước ve/ liên quan (`01_TRI_THUC_VE/ve/`):**
- `quy_uoc.md:8–9`: layer thiết bị `PCCC_<hệ>`, layer ống `PCCC_<mã>` (`PCCC_BOC` đo theo layer); `:11` chữ `PCCC_ARIAL`; `:31–38`: chưa có chuẩn layer người dùng cấp, hình ký hiệu theo block của bản vẽ người dùng.
- `tu-duy-di-day-di-ong.md` (53 dòng): đi ống sprinkler, ống góp do người dùng bấm (`:29,51`); mục 6 "Chuẩn layer, block động, catalog ống và bơm" = **"Để sau"** (`:40–42`).
- `so-do-nguyen-ly.md` (80 dòng): sơ đồ NGUYÊN LÝ 2D (trục DN100, OS&Y, FS, AAV, vạch tầng); không có quy ước SƠ ĐỒ KHÔNG GIAN / isometric.
- `mau-thuyet-minh-pccc.md:224–256` "Chữa cháy — tính lưu lượng, chọn bơm, bể (ví dụ số liệu kho nông sản)", `:257` thời gian phục hồi bể, `:271` van giảm áp, `:200` họng nước trong nhà; dòng 4–5: trị số là của một công trình, phải đối chiếu TCVN 7336:2021 trước khi dùng.
- ⇒ **Chưa có tri thức vẽ "sơ đồ không gian tính toán"** (đánh số nút, ghi Q/P/DN/L từng đoạn, hướng isometric): 19_ phải lập mới (`01_TRI_THUC_TINH` hoặc `01_TRI_THUC_VE/ve/so-do-khong-gian.md`).

## 5. Giao diện

- **Cad.dll → UI.dll:** KHÔNG phản chiếu. Cad.dll khai trường `public static` kiểu delegate, UI.dll gán lúc nạp: `Lenh.MoBangLenh` (`05_NEN_TANG/cad/Lenh.cs:196`), `Lenh.ChonVatTu` (198),
  `Lenh.MoBangTinh20` (`20_Tinh_PCCC/05_NEN_TANG_TINH/cad/QuetBanVe20.cs:58`); gán trong `KhoiDongUi.Initialize` (`05_NEN_TANG/ui/KhoiDongUi.cs:43–46`; `[assembly: ExtensionApplication]` của UI.dll ở
  `15_THU_VIEN_BLOCK/ui/BangBlock.cs:17`). Cad.dll nạp UI.dll bằng `ExtensionLoader.Load` chỉ khi tiến trình là acad (`Lenh.cs:63–65`). UI.dll tham chiếu thẳng Cad.dll (chỉ thấy thành viên `public`).
  ⇒ Lệnh `cad/` của 19_ muốn mở bảng: thêm `public static Action<string> MoBangThuyLuc` trong `partial class Lenh` (file của 19_) + MỘT dòng gán trong `KhoiDongUi.cs` (file chung; mỗi assembly chỉ một
  `ExtensionApplication`, UI.dll đã có). Cách không sửa file chung: lệnh mở bảng đặt ở `ui/` với `[assembly: CommandClass(typeof(...))]` riêng (mẫu `20_Tinh_PCCC/05_NEN_TANG_TINH/ui/BangTinhPccc20.cs:12–33`).
- **GiaoDien.cs** (`05_NEN_TANG/ui/GiaoDien.cs`): `DangMo` 27 (đổi màu sống), `NutLuoi(p, icon, chu, mau, viec)` 87, `Bang()` 239 (DataGridView), `An(Action)` 358 (bọc lỗi → MessageBox),
  `GuiLenh(lenh, choLenh, sau)` 377–403 (Esc×2 + `SendStringToExecute`, chờ `CommandEnded/Cancelled/Failed` của đúng lệnh rồi `sau()` ở `Application.Idle`). Widget khác: A mục 2.3 (số dòng lệch ±5).
- **Palette chính ĐÃ có trang "Tính PCCC"** (sửa chưa commit, của 20_): `05_NEN_TANG/ui/BangChinh.cs` hằng `TINH_PCCC = "Tính PCCC"` (22), trong `DS_PHAN_HE` (48), icon 🧮 + `MauHong` (84–85),
  `TaoTrang`: `if (ten == TINH_PCCC) return new TrangHubTinh20();` (229). ⇒ 19_ KHÔNG thêm trang trùng; cần chốt dùng chung trang này (đổi hub) hay trang riêng.
- **Nút ?**: `BangTraCuu` (`09_PCCC/02_BAO_CHAY/ui/BangTraCuu.cs:14–102`, `static class` không public) KHÔNG dùng WebBrowser: đọc MỘT file cố định `MOD_dau_bao_khoi_khoang_dam.md` cạnh DLL, bảng → DataGridView,
  đoạn → TextBox. Bản md → HTML bằng `WebBrowser` có ở 20_: `public static class BangHuongDan20` — `TaoNutHoiCham(fileMd, tieuDe, tooltip)` (`BangHuongDan20.cs:18–35`), `Mo(fileMd, tieuDe)` (37…, tìm file qua
  `LoiChung20.TimFileTriThuc`, `LoiChung20.cs:565`) — public trong UI.dll; 19_ gọi lại được nhưng sẽ phụ thuộc mã 20_ chưa commit ⇒ nên chép thành bản tổng quát của 19_.
- **PaletteSet riêng:** mẫu `BangChinh.Mo` (A 2.2), GUID mới. 20_ dùng `Form` riêng (`FormTinhPccc20`, `BangTinhPccc20.cs:50`) + khung xem 3D WinForms tự vẽ (`KhungVe3D20.cs`, 731 dòng).

## 6. Đăng ký lệnh, kiểm liên kết, bản quyền

| Việc | Ở đâu | Ghi chú cho 19_ |
|---|---|---|
| `CommandClass` | `Lenh.cs:22` (`TKPCCC.Lenh`), `ExtensionApplication` `Lenh.cs:23`; lớp lồng `KienTruc.cs:18`, `Dim.cs:15`, `DayBc.cs:22`; UI: `BangBlock.cs:16`, `BanQuyenUi.cs:9`, `BangTinhPccc20.cs:12` | `[CommandMethod]` trong `partial class Lenh` ở bất kỳ file `cad/` nào tự đăng ký |
| `DS_LENH` | `Lenh.cs:143–193` (`{tên, việc, cách dùng}`): `PCCC_HELP`, bảng Lệnh + phím tắt (`BangLenh.cs:50`), ô tìm trang Quy trình | phải ở `Lenh.cs` (file chung) vì `04_KIEM_THU/thu_gui.ps1:213` đếm `new[] { "PCCC` đúng file này; 20_ đã thêm 7 dòng `PCCC_TT20*` (186–192, chưa commit) |
| `PackageContents.xml` | `TKPCCC.bundle/PackageContents.xml` `<Command Local Global>`; 7 dòng `PCCC_TT20*` mới (57–63, chưa commit) | file mà `kiem_lien_ket` so |
| `kiem_lien_ket.py` | `09_SCRIPTS/kiem_lien_ket.py:201–212`: `CommandMethod("…")` mọi `07_CAD/??_*/**/*.cs` (trừ `/04_KIEM_THU/`) so `Global=` của `07_CAD/*.bundle/PackageContents.xml`: có mã chưa khai ⇒ CẢNH BÁO, khai không mã ⇒ LỖI. `:213–217`: chữ `PCCC_XXX` trong CLAUDE/README/SKILL/`01_TRI_THUC_VE/*/*.md` phải là lệnh hoặc chuỗi `"PCCC_…` có trong mã. `:85–96` (phép 2): token `SPR_/HVT_/NUOC_/ONG_/BE_…` trong `07_CAD/??_*/**/*.cs`, `01_TRI_THUC_VE/**/*.md` không có trong `vat_tu.json` ⇒ CẢNH BÁO | thêm lệnh = thêm `<Command>`; tránh hằng/chuỗi kiểu `HVT_TINH`, `ONG_DN20`, `SPR_K80` trong `.cs` của 19_ (JSON ở `03_DU_LIEU_TINH` không bị quét) |
| Bản quyền | `11_BAN_QUYEN/cad/BanQuyen.cs:25` `LENH_TU_DO`; `Chan()` 286–300: lệnh bắt đầu `PCCC`, chưa `HopLe()` ⇒ `e.Veto()`; `ChoChay()` 248 cho UI; chỉ bản `build.bat phat_hanh` | tên `PCCC_*` tự được chặn; tính trong UI phải gọi `BanQuyen.ChoChay()` |
| Xung đột tên | 20_ dùng hậu tố `20` (`LoiChung20`, `Diem3D20`, `PCCC_TT20_THUYLUC`, namespace `TKPCCC.TinhPccc20`) và ĐANG nằm trong glob build (`??_*` khớp `20_Tinh_PCCC`) | 19_ phải dùng tên khác hẳn (namespace `TKPCCC.TinhToan`, lệnh không trùng `PCCC_TT20*`), helper `static` trong `partial class Lenh` không trùng 07_CAD lẫn 20_ |

## 7. Kiểm thử

- `04_KIEM_THU/chay_thu.ps1`: build Cad.dll + UI.dll bằng glob y `build.bat` (dòng 10, 17–26) ⇒ **mã 20_ (và 19_ khi có) TỰ vào bộ test**; dữ liệu cạnh DLL tạm chép TỪNG file (43–50; file mới phải thêm `Copy-Item`);
  env `TKPCCC_CAI_DAT`, `TKPCCC_RAI_MOT_BUOC=1`, `TKPCCC_THU_DONG`; mỗi ca = mảng dòng `.scr` ASCII → `accoreconsole /s kb.scr /l en-US` → đọc output UTF-16 → `Kiem (...)`. Dựng bản vẽ bằng
  `_.RECTANG`, `_.LINE`, `-INSERT`, `-HATCH`… hoặc `PCCC_SPEC <file.json>` rồi đọc `*.kq.json` (`DocKq`; mẫu ca E89 mới, dòng ~2118–2152). Hiện ĐỎ do phiên khác: 313 ĐẠT / 5 LỖI (S1 VUNG_LOIVUNG,
  khung 7 tầng 2; `nha pho.dwg` người dùng lưu lại) — `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md:12–14,40`. ⇒ 19_ kiểm bằng script riêng, không chờ "TAT CA DAT" của bộ chung.
- `04_KIEM_THU/thu_mcp.ps1`: Mcp.exe + Cad.dll, kiểm `tools/list` = `cad_tt,cad_chay,cad_anh` — không liên quan trừ khi thêm op spec.
- **Mẫu test thuần .NET (exe, không AutoCAD):** `04_KIEM_THU/thu_bot.ps1:8–13` (`csc /target:exe ThuBot.cs PhienAi.cs`), `thu_ban_quyen.ps1`; mẫu sát nhất là của 20_:
  `20_Tinh_PCCC/04_KIEM_THU_TINH/thu_tinh_pccc.ps1` (liệt kê từng file lõi + `ThuTinhPccc.cs`, `Kiem(dk, ten)` in `DAT/LOI`, exit 1 khi lỗi, env `TKPCCC_20_DIR`) và
  `thu_cad_20.ps1` (accoreconsole riêng, build cả glob ra `%TEMP%`). Điều kiện file lõi: không `using Autodesk.*`, không `partial class Lenh`.
- **Biên dịch nhanh "khung + 1 hạng mục":** chỉ làm được với lõi thuần (exe như trên, vài giây). Mã `Autodesk.*` trong `partial class Lenh` dựa vào helper `private static` rải khắp 07_CAD
  (`HeSoMet`, `DamBaoLayer`, `MaThietBi`…) ⇒ phải biên dịch CẢ glob (lệnh mẫu A mục 4.5) ra thư mục tạm — không chạm bundle, không chạm AutoCAD đang mở.

## 8. File dữ liệu: cạnh DLL hay repo

- `ThuMuc` = thư mục DLL (`Lenh.cs:81`). `DocDanhMuc` đọc `vat_tu.json` CẠNH DLL (`Lenh.cs:210–215`), `BangDn` đọc `ong_nhanh_dn.json` cạnh DLL (`Tuyen.cs:409`) ⇒ `build.bat` chép (`build.bat:51–58`).
- `nguon_vat_tu.txt` cạnh DLL = `<repo>\07_CAD\..\03_DU_LIEU\vat_tu.json` (`build.bat:59`; `cai_dat.bat:22`) ⇒ suy repo: `ThuMucBlockPccc` (`Lenh.cs:84–99`), `PCCC_THEMBLOCK` (`15_THU_VIEN_BLOCK/cad/Block.cs:355–358`),
  20_ `TimThuMucGoc20()` (`20_Tinh_PCCC/05_NEN_TANG_TINH/cad/LoiChung20.cs:533–563`: env `TKPCCC_20_DIR` > repo qua `nguon_vat_tu.txt` > `tinh_pccc_20\` cạnh DLL > đi ngược thư mục), `TimFileTriThuc` 565, `TimFileDuLieu` 578.
- `TKPCCC_DU_LIEU`: CHỈ `chay_thu.ps1:8` dùng (gốc bản vẽ thật `file_cad_test` khi chạy ở worktree); plugin không đọc. Env khác: `TKPCCC_CAI_DAT` (`CaiDat.cs`), `TKPCCC_RAI_MOT_BUOC`, `TKPCCC_THU_DONG`, `TKPCCC_20_DIR`.
- ⇒ 19_ chép khuôn `TimThuMucGoc20` (env riêng, thư mục cạnh DLL riêng) + MỘT dòng `copy` trong `build.bat` (file chung; 20_ đã làm ở `build.bat:69–72`, chưa commit).

## 9. MCP CAD (`06_VE_TU_DONG_AI/mcp/Mcp.cs`, `18_MCP/TKPCCC.Mcp.exe`)

- 3 công cụ `cad_tt`, `cad_chay`, `cad_anh` (`Mcp.cs:94,120,138`). `cad_chay` chỉ chạy op spec (`06_VE_TU_DONG_AI/cad/Spec.cs:472–492`: dat, ong, net, tron, chu, kt, luoi_truc, xoa, doc, sua, dem, rai, rai_phong,
  tuyen, so_do, vung_tu_dong, tuong, cua, kt_chuoi, bang, dam; `anh` chạy sau commit). **Không có op gọi lệnh tuỳ ý, không có op 3D**; điểm spec luôn Z = 0 (`P()` `Spec.cs:63–68`).
- Thử được qua MCP không cần mã mới: dựng bản vẽ mẫu 2D (`dat SPR_DAU_DOWN`, `ong ONG_DN25`, `tuyen`), `doc gi:"dt"` đọc lại, `cad_anh` xem ảnh. Xem 3D cần lệnh tay (`-VIEW _SWISO`) hoặc op mới.
- Muốn AI gọi thủy lực / vẽ sơ đồ không gian qua MCP: thêm `case` trong `Spec.cs` (file chung) + dòng trong `01_TRI_THUC_VE/TU_VUNG.md` (`kiem_lien_ket.py:218–227` bắt khớp hai chiều). Để sau.

## 10. Kết luận

### 10.1. API nên dùng lại (gọi từ `partial class Lenh`, namespace `TKPCCC`)
| Nhóm | Hàm (chữ ký) | file:dòng |
|---|---|---|
| Bọc lệnh / Esc | `static void Chay(Action viec)`, `static void KiemEsc()` | `05_NEN_TANG/cad/Lenh.cs:132, 119` |
| Đơn vị | `static double HeSoMet(Database)`, `static void KiemDonVi(Document)`, `static string TenDonVi(Database)` | `Lenh.cs:276, 308, 341` |
| Danh mục | `static FileDanhMuc DocDanhMuc()`, `static VatTu TimMa(FileDanhMuc, string)`, `public static string BoDau(string)` | `Lenh.cs:210, 217, 223` |
| Layer / chữ | `static ObjectId DamBaoLayer(Database, Transaction, string, short)`, `static short MauHe(string)`, `static ObjectId DamBaoKieuChu(Database, Transaction)` | `Lenh.cs:246, 232, 259` |
| Nhận thiết bị | `class BoiCanh`, `static Dictionary<string,string> DocAlias()`, `static string MaThietBi(BlockReference, BoiCanh)`, `static string ChungLoai(BlockReference)`, `static void Duyet(Entity, Matrix3d, int, int, BoiCanh)` (khuôn đệ quy block lồng) | `09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs:201, 31, 261, 48, 280` |
| Chọn thiết bị | `static List<KeyValuePair<ObjectId,string>> ChonThietBi(Editor, Transaction, BoiCanh, string, bool)` | `10_TIEN_ICH/cad/TienIch.cs:308` |
| Khung quét | mẫu `GetPickPoints()` → `double[] hopChon` | `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs:1491–1502` |
| Hình học | `TrongDaGiac`, `DinhPl`, `KinPl`, `VungCoSan`, `VungTrongChon`, `DienTichDaGiac`, `VungTaiDiem`, `MatChon`+`PhongThat` | mục 3 |
| DN ống | `BangDn(string muc, out string ten)`, `MaDn(FileDanhMuc, bang, int soDau, HashSet<string>)`, DN theo layer (`TimMa(dm, layer.Substring(5))`) | `09_PCCC/03_CHUA_CHAY/cad/Tuyen.cs:407, 425`; `BocKhoiLuong.cs:317–322` |
| Vẽ | `ChenThietBi(Database, Transaction, VatTu, Point3d, double k, double goc)`, `ChuDn(Transaction, BlockTableRecord, Point3d, Point3d, string, double, ObjectId)`, `TaoPline` (chỉ 2D), `DamBaoKieuKt(Database, Transaction)`, `NhomKyHieu("chu")` | `06_VE_TU_DONG_AI/cad/Spec.cs:590, 524, 551, 85`; `Tuyen.cs:440` |
| XData (mẫu) | `DangKyAppDam`, `GhiDam`, `DocDam` (app `TKPCCC_DAM`) | `09_PCCC/06_DAM/cad/Dam.cs:64, 108, 44` |
| UI | `GiaoDien.GuiLenh(lenh, choLenh, sau)`, `NutLuoi`, `Bang()`, `An()`, `DangMo`; khuôn md→HTML `BangHuongDan20` (chép, không gọi) | `05_NEN_TANG/ui/GiaoDien.cs:377, 87, 239, 358, 27`; `20_Tinh_PCCC/05_NEN_TANG_TINH/ui/BangHuongDan20.cs:18–80` |
| Test | khuôn `thu_tinh_pccc.ps1` (exe lõi thuần), `thu_cad_20.ps1` (accoreconsole riêng) | `20_Tinh_PCCC/04_KIEM_THU_TINH/` |

### 10.2. Phải viết mới
1. **Đồ thị mạng ống đọc lại từ bản vẽ** (nút = đầu đoạn / đầu phun / tủ HVT / bơm; cạnh = đoạn ống `PCCC_ONG_DN*` có DN, L; hướng chảy từ nguồn; số đầu phun phía sau) — hiện chỉ có lúc VẼ (`TuyenXuongCa` `dem`).
2. **Cao độ (Z)**: ống, đầu phun, tủ HVT, bơm đều Z = 0 và không lưu cao độ ⇒ XData app mới (vd `TKPCCC_TL`: cao độ, K, nút) theo khuôn `Dam.cs`, hoặc bảng tầng (tên, cốt) + chênh cao nhập; ống đứng.
3. **Thông số kỹ thuật thiết bị** (K, áp suất tối thiểu, C Hazen-Williams, đường kính trong theo DN) — `vat_tu.json` không có; bảng JSON riêng trong `19_…/03_DU_LIEU_TINH` có cột căn cứ, trị số chưa có nguyên văn ghi "CHƯA CÓ NGUYÊN VĂN".
4. **Nhận đầu phun / ống của bản vẽ ngoài**: alias đầu phun/HVT chưa có (`block_alias.json` chỉ 1 dòng), ống trên layer tự đặt + chữ DN ngoài không đọc ⇒ bước "gán mã layer ống / đọc chữ DN" (20_ có heuristics theo tên layer `LaLopOngChuaChay20`, `DocDnTuTen` — `QuetBanVe20.cs:235, 1062`, tham khảo).
5. **Vẽ 3D** (plugin chính chưa có): `Line`/`Polyline3d` có Z, nhãn nút + Q/P/DN/L từng đoạn, khoanh vùng tính toán, đặt view isometric; layer riêng (vd `PCCC_TL_3D`, `PCCC_TL_NHAN`). Tham khảo `VeSoDo3DCad20` (`VeKetQua20.cs:183`).
6. **Tri thức vẽ sơ đồ không gian tính toán** (quy ước ký hiệu, đánh số nút, ghi số liệu) — chưa có file nào trong `01_TRI_THUC_VE/ve/`.
7. **Đọc số kiểu Việt Nam trong C#**: 07_CAD chính chưa có; 20_ có `LoiChung20.DocSoVn` (test ở `ThuTinhPccc.cs:25–29`).
8. **Sửa file chung (một commit gộp, khi phiên CAD rảnh)**: `Lenh.cs` (`DS_LENH`), `PackageContents.xml`, `build.bat` (1 dòng copy), `KhoiDongUi.cs` (1 dòng gán delegate nếu lệnh cad mở bảng), `BangChinh.cs` (trang — đang bị 20_ chiếm tên "Tính PCCC").

### 10.3. Rủi ro đặc thù
- 20_ (chưa commit) đã vào glob build + sửa 5 file chung ⇒ 19_ và 20_ cùng tồn tại trong một DLL: trùng tên helper / lệnh / trang palette là lỗi biên dịch hoặc rối người dùng. Cần người dùng chốt số phận 20_ (giữ song song, gỡ khỏi build, hay 19_ thay thế).
- `NhanVung.cs`, `Rai.cs` đang được phiên VUNG_LOIVUNG sửa (số dòng trôi, bộ test chung đỏ) ⇒ 19_ chỉ gọi theo tên, không sửa các file này.
