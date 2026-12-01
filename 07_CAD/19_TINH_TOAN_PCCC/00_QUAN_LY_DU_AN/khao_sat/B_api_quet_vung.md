# Khảo sát B — Catalog hàm dùng lại để "QUÉT CHỌN VÙNG" lấy số liệu cho phép tính PCCC

Khảo sát chỉ đọc, 01/12/2026. Người dùng nhắc: quét vùng chọn là quét **trên AutoCAD** để lấy thông tin, plugin **chạy trong CAD**.
Dòng mã trích theo cây làm việc `main` lúc khảo sát (có sửa chưa commit ở `NhanVung.cs`, `MiengPhong.cs`, `Rai.cs`: số dòng có thể lệch vài dòng sau commit).
Đường dẫn viết tắt: `NV` = `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`, `RAI` = `07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`, `BOC` = `07_CAD/09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs`,
`TI` = `07_CAD/10_TIEN_ICH/cad/TienIch.cs`, `SPEC` = `07_CAD/06_VE_TU_DONG_AI/cad/Spec.cs`, `LENH` = `07_CAD/05_NEN_TANG/cad/Lenh.cs`.

## 0. Kết luận nhanh

1. **Gắn vào plugin không cần sửa build**: `07_CAD/build.bat:20` gom mọi `NN_*\cad\*.cs` và `NN_*\??_*\cad\*.cs` vào `TKPCCC.Cad.dll`. Vậy
   `19_TINH_TOAN_PCCC/05_NEN_TANG_TINH/cad/*.cs`, `19_TINH_TOAN_PCCC/06_.../cad/*.cs` tự vào DLL (chỉ 2 cấp; cấp 3 như `19/06/01/cad` thì KHÔNG).
   Mọi hàm dưới đây là `static` (phần lớn `private`) trong `public partial class Lenh` (namespace `TKPCCC`): file mới khai báo `partial class Lenh`
   là gọi thẳng được, không cần đổi `private` → `internal`.
2. **Chạy trong accoreconsole**: mọi hàm đọc qua `DatabaseServices` + `Editor.GetSelection/GetPoint/GetString` chạy được bằng kịch bản `.scr`
   (bộ test `07_CAD/04_KIEM_THU/chay_thu.ps1:1769` đã chạy `PCCC_DIENTICH` bấm điểm, `PCCC_RAI` quét chọn khung). Phần giao diện (`ui/`, `acmgd`) không.
3. **Có sẵn tốt**: phòng (đa giác, diện tích) theo bấm điểm hoặc theo khung quét; thiết bị theo mã vật tư (đếm, vị trí, chủng loại block động);
   chiều dài ống / dây theo mã (theo layer `PCCC_<mã>`); đơn vị bản vẽ; chữ trong khung; tên khu theo chữ cao nhất; cờ "khu không rải" (WC, thang, sảnh thang máy).
4. **GAP lớn** (phép tính cần mà chưa có hàm): (i) TÊN PHÒNG dạng chuỗi gắn với từng đa giác (nhận dạng chỉ giữ TOẠ ĐỘ chữ); (ii) CỬA có bề rộng + nối
   phòng nào với phòng nào (chỉ có hộp bao ký hiệu cửa); (iii) đồ thị mạng ống (nút, nhánh, chiều đi) và cao độ ống; (iv) cao độ tầng, chiều cao trần
   đọc từ bản vẽ (hiện chỉ hỏi tay); (v) thuộc tính kỹ thuật thiết bị (hệ số K, dB, quang thông) — `vat_tu.json` không có; (vi) ranh giới công trình,
   đường xe chữa cháy — không có hàm nào.
5. Lõi phòng đầy đủ nhất (`RaiLoi`, `RAI:1604–2468`) là quy trình **vùng báo cháy** (bỏ WC, thang, sảnh thang máy, hành lang bên, gộp phòng theo luật
   rải đầu báo) và GHI bản vẽ. **Không dùng nó làm "phòng kiến trúc" cho tính toán** (diện tích sàn, số người): dùng `VungTaiDiem` / `MatChon` + `PhongThat`.

## 1. Nền dùng chung (mọi phép tính cần)

| Việc | Hàm | file:dòng | Trả về / ghi chú | accoreconsole |
|---|---|---|---|---|
| Đổi đơn vị bản vẽ → m | `static double HeSoMet(Database db)` | `LENH:269` | hệ số (mm → 0,001). INSUNITS Unitless thì đoán theo cửa có cánh (`DonVi.cs:165 HeSoUnitless`) rồi luật khổ | có |
| Kiểm / sửa INSUNITS đầu lệnh | `static void KiemDonVi(Document doc)` | `LENH:301` | đổi INSUNITS khi số cửa có cánh không khớp; luật ở `07_CAD/01_TRI_THUC_VE/nhan_dang/don_vi.md:11–26` | có |
| Tên đơn vị cho kết quả | `static string TenDonVi(Database db)` | `LENH:334` | "mm", "m (doan)"… | có |
| Đếm cửa có cánh theo đơn vị | `static int[] DemCua(Database db, out double kho, out int nCua)` | `05_NEN_TANG/cad/DonVi.cs:25` | khổ bản vẽ phân vị 1–99 % | có |
| Esc / quá hạn gói spec | `static void KiemEsc()` | `LENH:119` | gọi thưa trong vòng dài | có |
| Bọc lệnh bắt lỗi | `static void Chay(Action viec)` | `LENH:132` | in "[TKPCCC] Lỗi: …" | có |
| Layer | `static ObjectId DamBaoLayer(Database, Transaction, string ten, short mau)` | `LENH:239` | | có |
| Danh mục vật tư | `static FileDanhMuc DocDanhMuc()`, `static VatTu TimMa(FileDanhMuc, string)` | `LENH:203`, `LENH:210` | đọc `vat_tu.json` cạnh DLL | có |
| Bỏ dấu tiếng Việt | `public static string BoDau(string)` | `LENH:216` | so chữ phòng, layer | có |
| Chuẩn tên (bỏ dấu + ký tự lạ) | `static string ChuanTen(string)` | `NV:237` | "Trục" → TRUC | có |
| Điểm trong đa giác | `static bool TrongDaGiac(List<Point2d>, Point2d)` | `RAI:129` | ray casting, bỏ cung | có |
| Diện tích có dấu | `static double DienTichDaGiac(List<Point2d>)` | `NV:2435` | dương = ngược chiều kim đồng hồ; nhân `m*m` ra m² | có |
| Điểm chắc nằm trong | `static Point2d DiemTrongMat(List<Point2d>)` | `NV:2064` | đặt chữ, đặt nhãn | có |
| Đỉnh polyline / kín | `static List<Point2d> DinhPl(Polyline)`, `static bool KinPl(Polyline)` | `RAI:289`, `RAI:301` | bulge coi là đoạn thẳng (shortcut ghi tại `RAI:292`) | có |
| Tròn → đa giác | `static List<Point2d> DaGiacTron(Circle, int n)` | `TI:132` | | có |
| Bề rộng hẹp nhất | `static double RongHepNhat(List<Point2d>)` | `NV:3755` | bề rộng hành lang, lối đi | có |
| Tỉ lệ dài/rộng | `static double TiLeDai(List<Point2d>)` | `RAI:192` | nhận dải hành lang | có |
| Cắt đa giác bởi đường | `static List<Point2d> CatNua(List<Point2d>, Point2d a, Point2d b)` | `TI:141` | | có |
| Phép boolean vùng | `static List<List<Point2d>> BoolVung(a, b, BooleanOperationType, tol, lo)` | `NV:1590` | qua `Region` của AutoCAD | có |
| Vẽ polyline / chữ | `static Polyline TaoPline(List<Point3d>, bool kin, ObjectId layer)`, `static Polyline PlVung(List<Point2d>, ObjectId)` | `SPEC:524`, `NV:3370` | | có |
| Bảng trị số JSON có căn cứ | `static Dictionary<string,object> TieuChuanRai(string ma, double h)` | `RAI:934` | mẫu đọc `khoang_cach_rai.json` (trị số + `can_cu`) — nên chép cách làm cho `03_DU_LIEU_TINH` | có |
| Ghi số liệu vào chính đối tượng | `DocDam`, `DangKyAppDam`, `GhiDam` (XData app `TKPCCC_DAM`) | `07_CAD/09_PCCC/06_DAM/cad/Dam.cs:44, 64, 108` | mẫu để gắn kết quả tính / tham số (vd tải trọng cháy) lên polyline phòng, lưu theo bản vẽ | có |

**Mẫu quét chọn đã có (dùng lại nguyên)**: `RAI:1324–1327` (`ed.GetSelection` không lọc) + `RAI:1490–1502` lấy KHUNG quét từ
`CrossingOrWindowSelectedObject.GetPickPoints()` thành `double[] hopChon = {x0,y0,x1,y1}`; chọn kiểu khác (bấm, `L`) thì `hopChon = null`.
Mẫu "lõi không hỏi" để vừa gõ lệnh vừa chạy spec/test: lớp tham số `TuyChonRai` (`RAI:1551`) + delegate hỏi điểm `HoiDiemRai` (`RAI:1548`), lõi `RaiLoi(TuyChonRai)` (`RAI:1604`).

## 2. Catalog theo nhu cầu dữ liệu

### a) Phòng trong vùng chọn

| Nhu cầu | Có sẵn? | Hàm, file:dòng | Cách gọi / trả về | Giới hạn |
|---|---|---|---|---|
| Đa giác phòng theo **bấm điểm bên trong** (boundary) | CÓ | `static List<Point2d> VungTaiDiem(Database db, Transaction tr, Point2d p, double ho, out string lyDo)` — `NV:3317` | `VungTaiDiem(db, tr, p, HO_CUA_M / HeSoMet(db), out lyDo)`; null + `lyDo` khi không kín. Dùng nguyên như `PCCC_DIENTICH` (`TI:257–300`) | Tự dò trong ô 10 m nới gấp đôi tới 100 m (`NV:3333`); ô cửa thẳng hàng ≤ 3 m (`HO_CUA_M`, `NV:41`) khép; KHÔNG đọc ký hiệu cửa (cửa chữ T không khép, ghi ở `nhan_dang/phong_vung.md:195–201`); chỉ dùng layer tường nếu bản vẽ có. Không dùng `Editor.TraceBoundary` (người dùng 14/11: treo AutoCAD, `RAI:1322`) |
| Mọi mặt kín từ **khung quét chọn** | CÓ | `static void MatChon(Database db, ObjectId[] ids, HashSet<string> mau, out co, out mat, out oX, out gach)` — `NV:3382` (bản đủ tham số `NV:3399`, có `hopChon` + `out NhanThem them`) | `co` = polyline kín `PCCC_VUNG` có sẵn trong chọn; `mat` = mọi mặt kín dựng từ nét tường (WCS); `oX` = ô dấu X (thông tầng); `gach` = hatch gạch chéo (hiện hữu); `them` (`NhanThem`, `NV:166`) = cột, chữ tên, thang bộ, cửa, WC, tên tầng… | `mat` là mặt THÔ: lòng tường, cột còn lẫn → lọc bằng `PhongThat` |
| Lọc mặt thành phòng thật | CÓ | `static List<List<Point2d>> PhongThat(List<List<Point2d>> mat, double m, double aMin = 1, double rongMin = 1)` — `NV:3734` | bỏ mặt < 1 m², rộng TB 2A/P < 1 m, mặt chứa mặt khác | ngưỡng cố định (shortcut `NV:3732`); WC hẹp truyền `rongMin 0,6` như `NV:2266` |
| Gộp ô nhỏ, sảnh, miệng phòng chữ L | CÓ | `GopMatNho` `NV:3775`, `GopMieng` `07_KIEN_TRUC/cad/MiengPhong.cs:189`, `GopGianPhong` `NV:2294` | quy trình gọi ở `RAI:1692–1709` | gắn luật vùng báo cháy; cho diện tích kiến trúc chỉ nên dùng `GopMatNho` (b) ô giao |
| Bỏ phòng ở hình chi tiết ngoài mặt bằng | CÓ | `static List<List<Point2d>> CumChinh(ds, cach, out boPhong, out boCum, giu, ganTen)` — `NV:3710` | giữ cụm ≥ 20 % cụm lớn nhất | |
| Polyline vùng vẽ sẵn của người dùng | CÓ | `VungCoSan(Database)` `NV:3666` (cả bản vẽ), `VungTrongChon(Database, ObjectId[])` `RAI:1153` (trong vùng chọn), `TheoVungCoSan` `NV:3687` | layer `PCCC_VUNG` | chỉ layer `PCCC_VUNG`; nên mở rộng thành "polyline kín layer bất kỳ người dùng chỉ" |
| Diện tích | CÓ | `Math.Abs(DienTichDaGiac(d)) * m * m` | như `TI:281` | |
| Chu vi | GAP nhỏ | — | 1 dòng: `Σ d[i].GetDistanceTo(d[(i+1)%n]) * m` (đã viết trong lambda `PhongThat`, `NV:3739`) | nên tách hàm `ChuVi` |
| **Tên phòng (chuỗi)** trong đa giác | GAP | Có gần đúng: `ChonKhu(Editor, Database)` `BOC:130` đặt tên khu = **chữ cao nhất** nằm trong polyline kín (DBText/MText ModelSpace). Nhận dạng phòng (`GomChuKhu` `NV:807`) chỉ lưu TOẠ ĐỘ chữ (`TenPhong`, `TenChu`, `TenTam` — `NhanThem`) | Tối thiểu: hàm `ChuTrongDaGiac(db, tr, ids, d)` lấy mọi DBText/MText/AttributeReference trong khung, giữ chữ có điểm (`TamMText` `07_KIEN_TRUC/cad/SanTamCap.cs:235`) trong `d`, bỏ mã cửa / cốt / chữ ≤ 2 chữ cái (luật `GomChuKhu`), chọn chữ cao nhất | `ChonKhu` chỉ đọc chữ cấp ModelSpace, không đọc chữ trong block xref / block tờ |
| **Công năng** phòng | GAP | Có phân loại "khu không rải": `LoaiKhuTen(string)` `NV:797` (sân, mái che, phòng bơm…, bảng `KHU_TEN` `NV:793`), chữ WC/VS, thang (`GomKhu` `NV:602`, `KHU_KHONG_BAO` `NV:597`), sảnh (`NenVung.Sanh`), bếp (`ChuBep`), hành lang (`ChuHanhLang`), ram dốc (`RamChu`) | Tối thiểu: bảng từ khoá → nhóm công năng trong `03_DU_LIEU_TINH` (vd "KHO", "VĂN PHÒNG", "PHÒNG HỌC"…), áp lên tên phòng ở dòng trên; người dùng sửa được trong lưới tham số | mật độ người / tải trọng cháy theo công năng phải lấy NGUYÊN VĂN từ QCVN 06 / TCVN — CHƯA CÓ NGUYÊN VĂN trong khảo sát này (thuộc khảo sát tri thức) |
| Tầng của mặt bằng (quét nhiều tầng một lần) | CÓ | `GomTenTang` `NV:843`, `SoTang(string)` `NV:871` → `NhanThem.TenTang` (tâm, số tầng: trệt 0,9, lửng 1,5, hầm −n) | | chỉ tên có "MẶT BẰNG" / "MB" |
| Thông tầng, lỗ sàn | CÓ | `TachOX` `NV:1130`, `OXKhuat` `NV:1166`, `MatThongTang` `NV:1321` → `oX` của `MatChon` | | |
| Thử nhanh không code | CÓ | spec `doc` `gi:"vung"` (`SPEC:861–876`): handle, m², hộp, ≤ 12 đỉnh của polyline kín layer `PCCC_VUNG`; spec `vung_tu_dong` (`NV:4058`) bấm điểm → polyline + m² | qua MCP `cad_chay` | `DOC_TOI_DA` giới hạn số dòng |

### b) Cửa / lối ra, tường, thang bộ, hành lang

| Nhu cầu | Có sẵn? | Hàm, file:dòng | Trả về | Giới hạn / GAP |
|---|---|---|---|---|
| Ký hiệu cửa | CÓ (hộp bao) | `GomCua(NenVung, Entity, ObjectId lop)` `NV:534` → `NenVung.Cua` / `NhanThem.Cua` = `[min,max]` hộp bao; `CungCua` `NV:495` (cung cánh 60–120°, r 0,4–3 m: trả tâm + 2 đầu cung); `CanhTruot` `NV:521` (cửa trượt) | sau `MatChon(..., out them)`: `them.Cua` | **KHÔNG có bề rộng cửa** dạng số; khối cửa hộp > 3,5 m bị bỏ (`NV:572`) |
| Bề rộng cửa | GAP | Gần có: bán kính cung cánh = bề rộng cánh (luật `nhan_dang/don_vi.md:12–14`); `DonVi.cs:113 LocCuaCoCanh` nhận cánh + cung | Tối thiểu: hàm `CuaTrongChon` trả `{tâm, rộng = r cung (cửa 1 cánh) hoặc 2 cung đối xứng cùng ô (2 cánh), hướng mở = vector tâm → đầu cung không có cánh}`; cửa block động: đọc tham số độ dài (`DynamicBlockReferencePropertyCollection`, như `ChungLoai` `BOC:48`) | bề rộng thông thủy ≠ bề rộng cánh: quy định đo theo điều nào thì xem khảo sát tri thức (CHƯA CÓ NGUYÊN VĂN ở đây) |
| Cửa nối phòng nào với phòng nào / hành lang / thang | GAP | — | Tối thiểu: với mỗi cửa (tâm c, pháp tuyến n theo tường), lấy 2 điểm `c ± n·(dày tường/2 + 0,3 m)`, tìm phòng chứa mỗi điểm bằng `TrongDaGiac` trên danh sách phòng đã dựng → cạnh đồ thị phòng–phòng. Nhãn "hành lang", "thang" lấy từ mục a) | |
| Tường | CÓ (đoạn) | `ThuNet` `NV:345` gom đoạn nét liền; layer tường nhận theo `LOP_TUONG` `NV:51`, bỏ `LOP_BO` `NV:50`; `LoaiLop` `NV:272`; vách 2 nét `VachHaiNet` `NV:2162`; cột `TachCot` `NV:910`; `LaLopTuong(string)` `07_KIEN_TRUC/cad/KienTruc.cs:75` | `List<Point2d[]>` đoạn | không có "đối tượng tường" (dày, vật liệu, giới hạn chịu lửa); luật `nhan_dang/tuong_cot.md` |
| Thang bộ (buồng thang) | CÓ (hộp bao) | `GomKhu` `NV:602` → `NhanThem.ThangBo` (hộp), `ThangXoay` (4 góc vế xiên, `ThangRoi` `NV:732`); `HinhBac` `NV:678` (block hình bậc); `ThangHo` `07_KIEN_TRUC/cad/SanTamCap.cs:369`; tam cấp `DuongBac` `SanTamCap.cs:46` | hộp bao vế thang | không có "buồng thang" kín (thang + chiếu nghỉ + tường bao), không có bề rộng vế / số bậc dạng số (`BacTam.SoBac` chỉ cho tam cấp, `SanTamCap.cs:14`) |
| Thang máy | CÓ | `NenVung.GiengThang` (hộp block ≤ 20 m², `NV:637–640`) | | |
| Hành lang | CÓ một phần | chữ "HÀNH LANG" (`ChuHanhLang`); hành lang bên `HanhLangBen` `RAI:210` (dải 0,8–3 m, một mép hở); `RongHepNhat`, `TiLeDai` | đa giác dải | hành lang trong (hai phía có phòng) chỉ nhận qua chữ hoặc tỉ lệ dài/rộng — cần luật nhỏ cho phép tính thoát nạn |
| Đường thoát nạn đã vẽ | CÓ (vẽ, không đo) | `ThoatNan()` `TI:605` hatch ANSI31 trong polyline chọn, in m² | | không đo chiều dài đường đi; GAP: chiều dài đường thoát nạn (đường gấp khúc trong phòng tới cửa) — tối thiểu đo polyline người dùng vẽ, nâng cấp sau bằng lưới + Dijkstra trên đa giác phòng (lưới đã có mẫu ở `DayBc.cs:350 LuoiDay`, `361 TaoLuoiDay`, `384 DiDuoc`) |

### c) Thiết bị theo mã (`03_DU_LIEU/vat_tu.json`)

| Nhu cầu | Có sẵn? | Hàm, file:dòng | Trả về | Giới hạn |
|---|---|---|---|---|
| Mã thiết bị của block | CÓ | `static string MaThietBi(BlockReference br, BoiCanh bc)` `BOC:261` | thứ tự: attribute `MA_VT` (`TAG_MA`, `LENH:76`) > alias theo trạng thái block động > tên block = mã > alias `block_alias.json` | cần `BoiCanh { Tr, Dm = DocDanhMuc(), Alias = DocAlias() }` (`BOC:202`, `BOC:31`) |
| Chủng loại block động | CÓ | `static string ChungLoai(BlockReference)` `BOC:48` | trạng thái Visibility / Lookup ("BỘT ABC 8KG", "2 HƯỚNG") | |
| Đếm theo mã trong VÙNG CHỌN | CÓ | `Duyet(Entity, Matrix3d, int sau, int nhan, BoiCanh)` `BOC:280` trên từng id chọn (mẫu `BangMb.cs:31 MaTrongVung`) → `bc.Kq.Tong` {mã: số}, `bc.Kq.Dong` (mã + chủng loại) | đệ quy block lồng ≤ 4 (`SAU_TOI_DA` `BOC:24`), nhân MINSERT, bỏ XREF, bỏ bản copy đè 1 mm, bỏ layer `PCCC_SODO` | **không trả VỊ TRÍ từng cái** (chỉ khoá chuỗi trong `Kq.ViTri`) |
| Đếm cả bản vẽ | CÓ | `public static Dictionary<string,double> DemBanVe(Database)` `07_CAD/15_THU_VIEN_BLOCK/cad/Block.cs:273`; spec `dem` (`SPEC:890`) | | cả ModelSpace, không theo vùng |
| Đếm theo khu (polyline kín) | CÓ | `ChonKhu` `BOC:130` + `Khu.Chua(Point3d)` `BOC:115` + `Ghi` `BOC:247` → `Kq.TheoKhu[tên khu][mã]` | | |
| Vị trí, góc từng thiết bị trong chọn | CÓ một phần | `ChonThietBi(Editor, Transaction, BoiCanh, string, bool caBanVe)` `TI:308` → `List<KeyValuePair<ObjectId,string>>` (id, mã) rồi đọc `br.Position`, `br.Rotation`; `TuyenTay` làm y vậy `07_CAD/09_PCCC/03_CHUA_CHAY/cad/Tuyen.cs:325–331` | | chỉ block cấp ModelSpace (block thiết bị nằm trong block khác thì không ra) → nên tách từ `Duyet` một biến thể ghi `(mã, điểm WCS, góc, chủng loại, id)` |
| Điểm nối thật (gốc block xa hình) | CÓ | `PhanLoaiBc(BlockReference, BoiCanh)` `07_CAD/09_PCCC/02_BAO_CHAY/cad/DayBc.cs:62` → `TbBc { P, Loai, DiaChi, CoChuong }` (`DayBc.cs:33`) | loại báo cháy: tủ, đầu báo, nút nhấn, chuông, ZM, CM, R2ML; nhận cả block không mã theo chữ (`ChuNhanBc` `DayBc.cs:42`) | chỉ nhóm báo cháy |
| Cao độ lắp | GAP | — | `br.Position.Z` thường = 0 (block chèn 2D); tối thiểu: attribute `CAO_DO` (mm) đặt khi chèn + mặc định theo loại trong `03_DU_LIEU_TINH` | |
| Thuộc tính block | CÓ | đọc `br.AttributeCollection` (mẫu `MaThietBi` `BOC:263–267`, `ChuNhanBc` `DayBc.cs:45–49`); `ThemAttDef` `07_CAD/15_THU_VIEN_BLOCK/01_PCCC/cad/ThuVien.cs:113` tạo attribute khi dựng block mặc định | | block thư viện mặc định chỉ có `MA_VT` |
| Bán kính bảo vệ / bước rải | CÓ (bảng) | `TieuChuanRai(ma, h)` `RAI:934` đọc `03_DU_LIEU/khoang_cach_rai.json` | BC_KHOI s 10,2 m, tường 5,1 m, r 7,2 m, h_max 15 m — căn cứ ghi trong file "TCVN 7568-14:2025 5.9.1.1.1, 5.9.1.1.2, 5.9.1.1.4 a)" (`03_DU_LIEU/khoang_cach_rai.json:7–8`); BC_NHIET s 7,2, r 5,1 (`:19–20`, 5.9.2.1.2, 5.9.2.1.4 a)) | trị số lấy từ file dữ liệu của repo; đối chiếu nguyên văn TCVN 7568-14:2025 thuộc khảo sát tri thức. Kiểm vùng mù dùng `r`: `KiemTraPhu` `TI:35` |

Mã có trong `vat_tu.json` (74 mã, `03_DU_LIEU/vat_tu.json:14–93`): báo cháy `BC_*` (dòng 14–36: tủ, khói, nhiệt, lửa, beam, tổ hợp, nút ấn, chuông, đèn, module,
còi đèn `BC_COI_DEN`…), sprinkler `SPR_DAU_UP/DOWN/SIDE` (38–40), van `SPR_*`, `HVT_TU` (51), `NUOC_TRU`, `NUOC_TIEP`, bơm `NUOC_BOM_DIEN/DIESEL/BU`,
bình `BINH_BOT`, `BINH_CO2` (63–64), `DEN_SUCO`, `DEN_EXIT` (67–68), ống `ONG_DN25`…`ONG_DN150` (70–78), dây `DAY_*`, `CAP_CC`.
Trường của mỗi mã chỉ có: `ma, ten, dvt, he, loai, ky_hieu` (+ `layer_so_do, net, mau` cho 4 mã dây). **KHÔNG có**: hệ số K đầu phun, nhiệt độ
tác động, áp suất / lưu lượng định mức, dB coi / chuông, quang thông đèn sự cố / exit, công suất bơm, khối lượng chất chữa cháy bình, dung lượng tiêu thụ
dòng báo cháy (cho ắc quy). → GAP dữ liệu: thêm bảng `19_TINH_TOAN_PCCC/03_DU_LIEU_TINH/thiet_bi_ky_thuat.json` khoá theo mã vật tư (không sửa
`vat_tu.json` — nguồn duy nhất của danh mục, luật CLAUDE.md gốc), mỗi trị số ghi nguồn (catalogue hãng / tiêu chuẩn); mặc định theo tiêu chuẩn thì
CHƯA CÓ NGUYÊN VĂN — cần TCVN 7336:2021 (K, áp suất đầu phun), TCVN 7568 phần âm thanh (dB), TCVN 3890 / QCVN 06 (đèn sự cố, độ rọi) — khảo sát tri thức chốt.

### d) Ống, dây báo cháy

| Nhu cầu | Có sẵn? | Hàm, file:dòng | Trả về | Giới hạn |
|---|---|---|---|---|
| Chiều dài theo DN / mã dây | CÓ | `Duyet` `BOC:312–322`: Curve trên layer `PCCC_<mã>` có `loai = "tuyen"` → cộng `dài × HeSo × |scale|` (m), quy vào khu chứa trung điểm | {`ONG_DN25`: m, `DAY_BC`: m…} | ống / dây phải nằm trên layer đúng tên `PCCC_<mã>` (`vat_tu.json` `_ghi_chu`); layer dây của `PCCC_DAYBC` theo bảng Cài đặt mặc định đúng quy ước (`05_NEN_TANG/cad/CaiDat.cs:61–65`) nhưng người dùng đổi tên thì mất; ống bản vẽ người khác (layer "$.2.9DN25", xem `NV:888`) không đếm |
| Cỡ DN của đoạn | CÓ (theo layer) | mã DN = `e.Layer.Substring("PCCC_".Length)`; nhãn DN chữ vẽ trên `PCCC_NHAN` (`ChuDn` `Tuyen.cs:440`) | | không đọc nhãn DN chữ của bản vẽ ngoài |
| Bảng DN ↔ số đầu phun | CÓ (bảng) | `BangDn(string muc, out string ten)` `Tuyen.cs:407`, `MaDn` `Tuyen.cs:425` đọc `03_DU_LIEU/ong_nhanh_dn.json` | | `_nguon` của file ghi "Bảng người dùng gửi 16/11/2026 (ảnh chụp bảng)… chưa ghi số hiệu điều khoản" (`03_DU_LIEU/ong_nhanh_dn.json:2`) → CHƯA CÓ NGUYÊN VĂN điều khoản |
| Mạng ống: nút, nhánh, chiều chảy, số đầu phun sau mỗi đoạn | GAP (đọc lại) | Chỉ có lúc VẼ: `TuyenXuongCa(ps, truc, tu, qua, saiSo, dem)` `Tuyen.cs:65` tính số đầu phun phía sau từng đoạn (`dem`) khi dựng tuyến mới; `TuyenNoiTiep` `Tuyen.cs:44`, `TuyenNhanh` `Tuyen.cs:150` | | Tối thiểu cho thủy lực: hàm `DoThiOng(ids)`: tách mọi Line/Polyline layer `PCCC_ONG_*` thành đoạn, gộp đầu mút trùng (sai số 10 mm như `Tuyen.cs:345` dùng 0,1 m/m), nút = đầu mút + điểm chèn đầu phun / van / bơm nằm trên đoạn (chiếu ≤ 50 mm), cây BFS từ nút nguồn người dùng bấm → mỗi đoạn: DN, L (m), số đầu phun phía sau, đầu phun xa nhất. Lõi toán thủy lực đã có bên web: `04_BACKEND` skill `tkpccc-thuy-luc` (khảo sát khác soát) |
| Cao độ ống, ống đứng | GAP | — | Polyline 2D Z = 0 (`TaoPline` tạo 2D). Tối thiểu: chênh cao nhập tay theo nút / đoạn đứng là block ký hiệu ống đứng + attribute `CAO_DO`; sơ đồ nguyên lý có cao độ tầng mm (`TangSoDo.Cot` `07_CAD/09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs:21`, `ChuCaoDo` `SoDo.cs:24`) nhưng là dữ liệu spec, không đọc từ bản vẽ |
| Dây báo cháy: thiết bị mỗi mạch | GAP (đọc lại) | Lúc VẼ có: `DayBcTay` `DayBc.cs:514`, `GanModule` `DayBc.cs:507`, `VaiTro` `DayBc.cs:340` | | Tối thiểu cho ắc quy / sụt áp: đếm thiết bị theo loại trong chọn (`PhanLoaiBc`) là đủ cho bảng tiêu thụ; sụt áp cần chiều dài mạch dài nhất = cùng đồ thị như ống, layer `PCCC_DAY_*` |

### e) Chữ, kích thước, đơn vị, cao độ tầng, chiều cao trần

| Nhu cầu | Có sẵn? | Hàm, file:dòng | Giới hạn / GAP |
|---|---|---|---|
| Chữ trong khung | CÓ | spec `doc` `gi:"chu"` (`SPEC:877–887`); `Loc(GoiSpec, layer, hop, h, cat)` `SPEC:719`; `TrongHop` / `GiaoHop` `SPEC:692 / 702` | ModelSpace cấp 1; MText trả `.Text` (bỏ định dạng) |
| Tâm nhìn thấy của MText | CÓ | `TamMText(MText)` `SanTamCap.cs:235` | |
| Mô tả một đối tượng (loại, layer, hộp, điểm, tên block, góc) | CÓ | `MoTaDt(GoiSpec, Entity)` `SPEC:801` | cần `GoiSpec` (`GoiTay(Document, Transaction)` `KienTruc.cs:239` tạo gói khi gõ lệnh tay) |
| Kích thước (Dimension) đọc số | GAP | `08_KICH_THUOC/cad/Dim.cs` chỉ VẼ (`ChuoiKt` `Dim.cs:41`, `Adim` `Dim.cs:69`) | Tối thiểu: `Dimension.Measurement` × `HeSoMet` + `DimensionText` (chữ ghi đè) — 10 dòng |
| Số b x h dầm | CÓ | `DocBxh(string)` `KhoangDam.cs:23`, `NhanDam(ObjectId[])` `KhoangDam.cs:42`, XData `DocDam` `Dam.cs:44` | |
| Đơn vị | CÓ | mục 1 | |
| Cao độ tầng / chiều cao tầng | GAP | Chỉ có số tầng theo tên mặt bằng (`SoTang` `NV:871`). Chữ cốt "+0.000" bị loại khỏi tên phòng (`NV:806`) nhưng không đọc giá trị | Tối thiểu: regex chữ cốt `[+-±]\d+[.,]\d{3}` gần tên mặt bằng / mặt cắt, hoặc bảng tầng người dùng nhập (tên, cốt, cao) lưu NOD của DWG; chiều cao nhà PCCC theo định nghĩa QCVN 06 — CHƯA CÓ NGUYÊN VĂN ở khảo sát này |
| Chiều cao trần | GAP | `PCCC_RAI` HỎI tay (`RAI:1218–1222`), chọn dòng bảng theo `h_max` | Tối thiểu: tham số nhập trong lưới, mặc định từ chữ "TRẦN +3.200" nếu có; độ dày sàn / dầm đã có cách hỏi (`hoiSan` `RAI:1186`) |

### f) Ranh giới công trình, đường xe chữa cháy

| Nhu cầu | Có sẵn? | Ghi chú |
|---|---|---|
| Đường bao ngoài nhà (footprint) | GAP, dựng được nhanh | Tối thiểu: `MatChon` trên mặt bằng tổng thể / tầng 1 rồi lấy hợp các phòng (`BoolVung(..., BooleanOperationType.BoolUnite, ...)` `NV:1590`) hoặc mặt kín LỚN NHẤT không bị `PhongThat` bỏ vì chứa mặt khác (hiện `PhongThat` `NV:3734` cố ý bỏ mặt bao này → cần biến thể giữ). Cách chắc nhất cho v1: người dùng chọn polyline kín bao nhà (giống `ChonKhu` `BOC:130`) |
| Khoảng cách giữa hai nhà | GAP | Tối thiểu: khoảng cách nhỏ nhất giữa 2 đa giác = min khoảng cách điểm–đoạn (`CachDoan(Point2d[] s, Point2d q)` `NV:1076`, `DiemGan` `NV:1069`) hai chiều; vẽ kích thước kết quả bằng `VeKt` `SPEC:565` |
| Ranh đất, chỉ giới | GAP | layer tên "RANH", "CHI GIOI", "PROPERTY"… chưa có luật nhận; v1: người dùng chọn polyline |
| Đường xe chữa cháy (bề rộng, bán kính quay, bãi đỗ, khoảng cách tới nhà) | GAP | Không có hàm. Tối thiểu: người dùng chọn polyline tim / mép đường; đo bề rộng bằng `RongHepNhat` `NV:3755` (nếu là polyline kín mặt đường), khoảng cách mép đường – tường ngoài như dòng trên, bán kính cong từ bulge `Polyline.GetArcSegmentAt`. Trị số yêu cầu: CHƯA CÓ NGUYÊN VĂN (QCVN 06:2022/BXD + sửa đổi, mục giao thông chữa cháy — khảo sát tri thức chốt) |

## 3. Đề xuất API chung (bọc lại, đặt ở `19_TINH_TOAN_PCCC/05_NEN_TANG_TINH/cad/QuetVung.cs`, `partial class Lenh`)

Nguyên tắc: một lần `GetSelection` → `VungChon` (ids + khung + hệ số m), mọi hàm đọc nhận `VungChon` và chỉ ĐỌC bản vẽ (transaction riêng, `Commit` không ghi);
tách "hỏi" khỏi "đọc" như `TuyChonRai` / `HoiDiemRai` để spec và `chay_thu.ps1` gọi được không cần người. Đơn vị trả ra luôn là m, m², độ.

| API đề xuất | Bọc hàm có sẵn | Việc mới |
|---|---|---|
| `VungChon QuetChon(Editor ed, string loiNhac)` → `{ ObjectId[] Ids; double[] Hop; double M; Database Db }` | mẫu `RAI:1324–1327` + `RAI:1490–1502`; `KiemDonVi` `LENH:301`, `HeSoMet` `LENH:269` | gói lại, ~25 dòng |
| `List<Point2d> PhongTaiDiem(Database, Point2d, out string lyDo)` | `VungTaiDiem` `NV:3317` | không |
| `List<PhongQuet> PhongTrongVung(VungChon v, bool chiTuong)` → `{ Dinh, M2, ChuVi, Ten, CongNang, Tang, LaWc, LaThang, LaHanhLang }` | `MatChon` `NV:3399` + `PhongThat` `NV:3734` + `CumChinh` `NV:3710` + cờ từ `NhanThem` | tên chuỗi (GAP a), chu vi, công năng theo bảng |
| `List<ThietBiQuet> ThietBiTrongVung(VungChon v, Func<string,bool> locMa)` → `{ Ma, ChungLoai, P (WCS), Goc, Id, ThuocTinh }` | `MaThietBi` `BOC:261`, `ChungLoai` `BOC:48`, cách duyệt lồng của `Duyet` `BOC:280` | biến thể `Duyet` ghi vị trí thay vì chỉ đếm |
| `Dictionary<string,double> DemTrongVung(VungChon v)` | `Duyet` (mẫu `MaTrongVung` `BangMb.cs:31`) | không |
| `Dictionary<string,double> ChieuDaiTuyen(VungChon v)` | nhánh Curve của `Duyet` `BOC:312–322` | không |
| `DoThiOng DocMangOng(VungChon v, Point2d nguon)` | `MaThietBi`, `TrongDaGiac` | MỚI (GAP d) |
| `List<CuaQuet> CuaTrongVung(VungChon v, List<PhongQuet> phong)` → `{ Tam, Rong, PhongA, PhongB }` | `CungCua` `NV:495`, `GomCua` `NV:534`, `LocCuaCoCanh` `DonVi.cs:113` | bề rộng + nối phòng (GAP b) |
| `List<ChuQuet> ChuTrongVung(VungChon v)` | `Loc` `SPEC:719`, `TamMText` `SanTamCap.cs:235` | đọc cả AttributeReference |
| `double KhoangCachDaGiac(List<Point2d> a, List<Point2d> b)` | `CachDoan` `NV:1076` | 10 dòng (GAP f) |
| `void GhiKetQua(Entity e, string khoa, string giaTri)` (XData app `TKPCCC_TINH`) | mẫu `DangKyAppDam` `Dam.cs:64`, `GhiDam` `Dam.cs:108` | lưu tham số + kết quả theo bản vẽ, tính lại không quét lại |

## 4. Rủi ro

- **Ghép nối mã đang sửa**: `NV`, `RAI`, `MiengPhong.cs` đang có sửa chưa commit (phiên khác). API mới chỉ GỌI hàm, không sửa: đổi chữ ký các hàm này
  sẽ làm vỡ `19_*`. Nên khoá danh sách hàm ở mục 3 và báo phiên CAD trước khi đổi chữ ký.
- **Hiệu năng**: `MatChon` trên tầng lớn mất vài giây (`RAI` in `thoi_gian dung_phong=`); bản vẽ cả tờ là một block → phải quét khung (có `hopChon`) không
  quét "ALL". `VungTaiDiem` giới hạn 100 m quanh điểm.
- **Nhận dạng phòng mang luật vùng báo cháy** (WC, thang, sảnh bị bỏ/gộp). Phép tính diện tích, số người cần phòng KIẾN TRÚC: chỉ dùng `VungTaiDiem` /
  `MatChon` + `PhongThat`, và luôn cho người dùng xem đa giác (vẽ tạm layer riêng như `PCCC_DIEN_TICH`) rồi xác nhận — đúng luật "rải hai bước" người dùng chốt 30/11 (`RAI:1328–1330`).
- **Đếm ống / dây phụ thuộc tên layer `PCCC_<mã>`**: bản vẽ của người khác (layer tự đặt) đếm ra 0 mà không báo → API phải báo "layer chưa gán mã" và cho gán (như `PCCC_GAN` cho block).
- **Block thiết bị lồng trong block**: `ChonThietBi` chỉ thấy cấp ModelSpace; `Duyet` thấy lồng nhưng không trả vị trí.
- **`DinhPl` coi cung là đoạn thẳng**: phòng tường cong sai diện tích (shortcut `RAI:292`).
- Không có trị số tiêu chuẩn nào trong báo cáo này được đối chiếu nguyên văn; các số trích chỉ là số trong file dữ liệu của repo (`khoang_cach_rai.json`, `ong_nhanh_dn.json`).

## 5. Tri thức FP đã tra (MCP `fp`, `knowledge_search`, app autocad)

- `m00ffd22c4` (secondary): BOUNDARY / HATCH cần nét nằm trong màn hình, `HPGAPTOL` bỏ khe nhỏ — khớp lý do repo không dùng `TraceBoundary` (phụ thuộc vùng đang zoom, `NV:5–6`).
- `d64dd569d9d6` (thứ cấp): FIELD đối tượng (diện tích polyline) tự cập nhật, mm² → m² hệ số 0,000001 — dùng được cho nhãn diện tích phòng trên bản vẽ (chữ tự đổi khi sửa ranh).
- Không có mục FP nào về API .NET quét vùng; catalog trên dựa trên mã repo.
