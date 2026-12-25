# 19_TINH_TOAN_PCCC/ — plugin AutoCAD tính toán PCCC

Dự án con của `07_CAD/` (người dùng giao 2026-12-01). Luật riêng: `CLAUDE.md`. Phiên mới đọc `00_QUAN_LY_DU_AN/TIEN_DO.md` trước.

## Cây thư mục (đánh số như `07_CAD/`)
`00`–`05` là quản lý, tri thức, luật, dữ liệu, kiểm thử, khung chung; từ `06` trở đi **mỗi số là MỘT phép tính** (sửa phép tính nào chỉ vào thư mục đó).
Trong một phép tính: `cad/` (quét vùng, lõi tính, vẽ kết quả; vào `TKPCCC.Cad.dll`), `ui/` (bảng nhập, nút ?; vào `TKPCCC.UI.dll`).
Công thức + căn cứ của phép tính `NN` nằm ở `01_TRI_THUC_TINH/NN_*.md` (cùng số), ca thử ở `04_KIEM_THU_TINH/`.
```
19_TINH_TOAN_PCCC/
├─ CLAUDE.md · README.md        luật riêng · bản đồ này
├─ 00_QUAN_LY_DU_AN/            TIEN_DO.md · LICH_SU.md · KE_HOACH.md · khao_sat/ (báo cáo khảo sát: kiến trúc plugin, API quét vùng, tri thức 4 nhóm, soát Excel)
├─ 01_TRI_THUC_TINH/            công thức + căn cứ từng phép tính (một file một số, nội dung nút ?), trỏ file nguyên văn ở 01_TRI_THUC/, 02_DIEU_KHOAN/ gốc
├─ 02_LUAT_TINH/                LUAT.md: phép tính ↔ điều khoản ↔ file nguyên văn ↔ tiêu chí ĐẠT / KHÔNG ĐẠT
├─ 03_DU_LIEU_TINH/             bảng số JSON plugin đọc (hệ số K, ống, nhiệt trị vật liệu, dB thiết bị, quang thông đèn...)
├─ 04_KIEM_THU_TINH/            ca thử có đáp số + thu_tinh_toan.ps1 (lõi tính chạy ngoài AutoCAD)
├─ 05_NEN_TANG_TINH/            khung chung: quét vùng, sổ căn cứ, bảng trên bản vẽ, biểu đồ, bản đồ màu, thuyết minh HTML, bảng Tính toán + nút ?
│
├─ 06_TAI_TRONG_CHAY/           tải trọng cháy, phân hạng nguy hiểm cháy (B1–B4), áp suất nổ (hạng A, B)
├─ 07_KHOANG_CACH_PCCC/         khoảng cách phòng cháy giữa các nhà, công trình, giáp ranh
├─ 08_GIAO_THONG_CHUA_CHAY/     đường, bãi đỗ xe chữa cháy, lối vào từ trên cao
├─ 09_THOAT_NAN/                số người, số lối ra, bề rộng, chiều dài đường thoát nạn, thời gian thoát nạn
├─ 10_THUY_LUC/                 sprinkler đầu kín, drencher đầu hở, pre-action, họng nước vách tường
├─ 11_BOT_FOAM/                 chữa cháy bằng bọt đầu kín / đầu hở, bội số nở thấp – trung – cao
├─ 12_BOM/                      công suất bơm, đường đặc tính, ghép song song / nối tiếp, điểm làm việc
├─ 13_HUT_KHOI_BU_KHI/          hút khói: lưu lượng, tuyến ống tham khảo, cỡ ống, cột áp, chọn quạt (có mã 24/12); bù khí chưa có
│  └─ 01_COT_AP_QUAT/           bảng tính Excel cột áp theo mẫu người dùng (23/12), plugin ghi Excel ra theo mẫu này
├─ 14_TANG_AP/                  tăng áp buồng thang, buồng đệm, giếng thang máy
├─ 15_THONG_GIO_TU_NHIEN/       thoát khói / thông gió tự nhiên: bằng áp suất, NFPA 204 (có mã 25/12)
├─ 16_AC_QUY_BAO_CHAY/          dung lượng ắc quy dự phòng + bộ nguồn của tủ trung tâm báo cháy (có mã 23/12)
├─ 17_DO_ROI_SU_CO/             độ rọi đèn chiếu sáng sự cố, đèn exit (mô phỏng bản đồ lux + ảnh)
├─ 18_AM_THANH_BAO_CHAY/        mức âm thanh còi, loa báo cháy (mô phỏng bản đồ dB + ảnh)
└─ 19_SUT_AP_DONG_CAT/          sụt áp, chọn aptomat (MCB, MCCB, ACB) và cáp cho điện PCCC từ sơ đồ một sợi (có mã 25/12)
   (phép tính sau này lấy số kế tiếp: 20_...)
```
Thư mục phép tính được tạo khi có mã; danh sách trên là kế hoạch (`00_QUAN_LY_DU_AN/KE_HOACH.md`).

## Đã có mã: khung `05` + phép tính `10` thủy lực và sơ đồ không gian (đợt C 18/12, đợt D sửa theo review 23/12) + phép tính `16` ắc quy báo cháy (23/12)
Thiết kế, hợp đồng hàm, ca thử: `00_QUAN_LY_DU_AN/KE_HOACH_THUY_LUC.md` (nguồn sự thật). Lỗi review và phần để lại: `00_QUAN_LY_DU_AN/REVIEW_THUY_LUC.md`. Quy trình: skill `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/`.
| Thư mục | File | Sửa gì vào đâu |
|---|---|---|
| `05_NEN_TANG_TINH/cad` | `SoVn` (số kiểu VN), `SoTinh` (tham số, bước tính, kiểm ĐẠT, `LuuYDau`), `MdHtml`, `ThuyetMinhHtml`, `TimDuLieu` (tìm thư mục chứa `01_TRI_THUC_TINH`, `03_DU_LIEU_TINH`: biến môi trường `TKPCCC_TT_DIR` → `tinh_toan` cạnh DLL, do `build.bat` chép → repo; sửa tri thức hay JSON xong phải build lại mới thấy trong AutoCAD), `MoHinh3D` (+ phép chiếu trục đo), `VeGdi` (ảnh PNG, `TimGan`), `KyHieuSd` (đọc hình ký hiệu của sơ đồ từ JSON), `KhungCad` (helper `TT_*` AutoCAD) | khung chung mọi phép tính: thuyết minh HTML, bước có công thức + số thay vào + căn cứ, mô hình 3D thuần |
| `05_NEN_TANG_TINH/ui` | `CuaSoTinhToan` (lệnh `PCCC_TINHTOAN`), `CuaSoTroGiup` (nút ?), `LuoiThamSo`, `LuoiKetQua`, `KhungXem3D` (xem 3D GDI+) | cửa sổ chung, lưới nhập / kết quả, màn xem 3D riêng |
| `10_THUY_LUC/cad` lõi thuần | `Bang7336`, `KieuTs`, `LoiTs` (lõi web `thuy_luc.ts` chép sang C#, chế độ tính nhanh), `ThamSoTs`, `ThamSoTl`, `TrinhBayTs`, `MangOng`, `DungDoThi`, `DacTinh`, `GiaiLuoi` (GGA), `GiaiMang` (CAY / B212 / GIAI_MANG), `VungTinh`, `HongBom`, `TrinhBayTl`, `MoHinhThuyLuc`, `KGhiChu` (hàm đọc K DUY NHẤT: ô gõ, nhãn, tên block, thuộc tính, ghi chú chung), `PhienThuyLuc` (phiên: số quét, mạng, tham số, kết quả, phương án, bảng tầng) | công thức TCVN 7336, giải mạng nhánh cụt / vòng / nhiều tầng, họng + bơm, thuyết minh |
| `10_THUY_LUC/cad` AutoCAD | `QuetMangOng` (quét ống, đầu phun, họng, chữ K), `LenhThuyLuc` (`PCCC_TT_THUYLUC`, `_TANG`, `_GAN`, `_NGUON`, `_VUNG`, `_GHIK`), `VeSoDoKg` (`PCCC_TT_SODOKG`: sơ đồ không gian + bảng), `SoDoBom` (`PCCC_TT_SODOBOM`) | quét bản vẽ, lệnh, vẽ kết quả lên CAD |
| `10_THUY_LUC/cad` sơ đồ chữa cháy | thuần: `MaiNha` (cao độ ống theo mái kèo / giật cấp), `SoDoKg` (hình sơ đồ không gian), `HinhBom` (hình sơ đồ nguyên lý bơm), `MauSd` (ký hiệu và layer nào thay cho loại nào); bản vẽ: `SoDoChuaChay` (`PCCC_TT_SDNL`, thao tác spec `so_do_chua_chay`), `LenhMai` (`PCCC_TT_MAI`, spec `mai`), `MauSoDo` (`PCCC_MAUSODO`, file `MAU_SO_DO.dwg` người dùng sửa) | một lần gọi ra cả hai sơ đồ; quy ước vẽ: `07_CAD/01_TRI_THUC_VE/ve/so-do-chua-chay.md` |
| `10_THUY_LUC/ui` | `TrangThuyLuc` (thẻ Tầng, Số quét, Tham số, Đoạn ống, Đầu phun (K), Ống theo DN, Về bơm, Kết quả, 3D), `TrangTinhNhanh` (tính nhanh như web), `CuaSoMauSoDo` (thay block, layer mẫu của sơ đồ) | hộp thoại |
| `13_HUT_KHOI_BU_KHI/cad` | thuần: `HutKhoiKieu`, `ThamSoHk`, `LuuLuongHk`, `BangCoHk`, `CotApHk`, `DungTuyenHk`, `DeXuatHk`, `PhienHutKhoi`, `TrinhBayHk`, `ExcelHk`; bản vẽ: `QuetHk`, `VeHk`, `LenhHutKhoi` (`PCCC_TT_HUTKHOI`, `PCCC_TT_HK_DEXUAT`, `PCCC_TT_HK_TUYEN`, `PCCC_TT_HK_VE`). Việc từng file: `00_QUAN_LY_DU_AN/KE_HOACH_HUT_KHOI.md` mục 8. Tự động từ vùng, thuần: `PhanLoaiHk` (D.2, D.3, tên phòng), `TachHeHk`, `ChonQuatHk`, `HeCuHk` (nhận hệ cũ theo chỗ), `PhuKienHk` (tuyến ⇒ co, tê, côn, ống), `TongHopHk`; bản vẽ: `TuDongHk` (`PCCC_TT_HK_TUDONG`, `PCCC_TT_HK_THAYBLOCK`), `BlockHk` (chèn, thay block), `VeKhoiHk`. Thiết kế: `00_QUAN_LY_DU_AN/KE_HOACH_HUT_KHOI_TU_DONG.md` | TCVN 5687:2024 Phụ lục H, QCVN 06 Phụ lục D, ASHRAE |
| `13_HUT_KHOI_BU_KHI/ui` | `TrangHutKhoi`, `BangThayBlockHk` (bảng thay block) | hộp thoại |
| `15_THONG_GIO_TU_NHIEN/cad` | thuần: `TinhThongGio` (công thức hai cách), `PhienThongGio` (ô nhập `TGA_*`, `TGB_*`, dòng của tờ tính, phép kiểm, thuyết minh), `KieuTg` (kiểu dòng dùng chung cho lưới, bảng, HTML), `HinhTg` (hình mặt cắt dùng chung cho màn hình, PNG, bản vẽ); bản vẽ: `LenhThongGio` (`PCCC_TT_THONGGIO`, `PCCC_TT_THONGGIO_BANG`). Lưu lượng khói gọi `LuuLuongHk` của 13 | công thức, chỗ Excel mẫu sai: `00_QUAN_LY_DU_AN/KE_HOACH_THONG_GIO.md` |
| `15_THONG_GIO_TU_NHIEN/ui` | `TrangThongGio` (hai thẻ, mỗi thẻ một tờ như Excel, hình mặt cắt bên phải) | hộp thoại |
| `16_AC_QUY_BAO_CHAY/cad` | `TinhAcQuy` (công thức C.1–C.5, thuần; sơ đồ nguyên lý `09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs` dùng chung C20 và IC), `PhienAcQuy` (phiên: bảng thiết bị, tham số `AQ_*`, phép kiểm, thuyết minh; thuần), `LenhAcQuy` (`PCCC_TT_ACQUY`, `PCCC_TT_ACQUY_BANG`) | TCVN 7568-14:2025 5.13 + Phụ lục C |
| `16_AC_QUY_BAO_CHAY/ui` | `TrangAcQuy` (lưới thiết bị, lưới tham số, kết quả; tính lại sau mỗi ô sửa) | hộp thoại |
| `19_SUT_AP_DONG_CAT/cad` | thuần: `KieuDien` (cột lộ, kết quả), `TinhDien` (công thức), `BangDien` (bảng tra từ `dien_ha_ap.json`, tên tủ, tên cáp), `PhienDien` (phiên: bảng lộ, tham số `DN_*`, phép kiểm `KT_*`, quét lại giữ số gõ tay), `DocSoDoDien` (hiểu sơ đồ một sợi từ chữ và nét), `XuatDien` (bảng 41 cột, bước tính, thuyết minh); bản vẽ: `LenhDien` (`PCCC_TT_DIEN`, `PCCC_TT_DIEN_L`), `VeBangDien` (`PCCC_TT_DIEN_BANG`). Thiết kế: `00_QUAN_LY_DU_AN/KE_HOACH_SUT_AP_DONG_CAT.md` | QCVN 12:2014/BXD, TCVN 9206, 9207:2012; bảng dòng cho phép tham khảo ABB Vol. 2 |
| `19_SUT_AP_DONG_CAT/ui` | `TrangDien` (lưới lộ, lưới tham số, kết quả) | hộp thoại |
| `01_TRI_THUC_TINH` | `00_MAU_TRI_THUC.md` (khuôn), `10_THUY_LUC.md`, `13_HUT_KHOI.md`, `15_THONG_GIO_TU_NHIEN.md`, `16_AC_QUY_BAO_CHAY.md`, `19_SUT_AP_DONG_CAT.md` (nội dung nút ?) | công thức + căn cứ hiện cho người dùng |
| `02_LUAT_TINH` · `03_DU_LIEU_TINH` | `LUAT.md` (trỏ nguyên văn) · `thuy_luc_7336.json` (bảng tra TCVN 7336 / QCVN 10 PL H, mỗi dòng có nguồn + nguyên văn, khoá `nguong`) · `thong_gio.json` (phép tính 15; trị số NFPA 204 lấy theo Excel người dùng, chưa có nguyên văn) · `dien_ha_ap.json` (phép tính 19) · `ac_quy_7568_14.json` (TCVN 7568-14 5.13 + PL C) · `ky_hieu_sodo.json` (hình ký hiệu, layer gốc của sơ đồ chữa cháy; không phải trị số quy chuẩn) | trị số quy chuẩn: chỉ ở JSON, có nguyên văn |
| `04_KIEM_THU_TINH` | `thu_tinh_toan.ps1` (exe thuần, ≈ 2290 ca: `ThuChung`, `Thu05_Khung`, `Thu10_LoiTs`, `Thu10_MangOng`, `Thu10_CaMau`, `Thu10_KGhiChu`, `Thu10_Phien`, `Thu10_Mai`, `Thu10_SoDo`, `Thu10_HinhBom`, `Thu10_MauSoDo`, `Thu15_ThongGio` + `ca/doi_chung_15.json`, `Thu16_AcQuy`, `Thu19_Dien`, `Thu19_Xuat`, `Thu19_DocSoDo`), `bien_dich_thu.ps1` (biên dịch Cad.dll + UI.dll), `thu_cad_tinh.ps1` + `ThuCadTinh.cs` + `ca/*.json` (accoreconsole quét → tính → vẽ), `thu_trang.ps1` + `trang/` (dựng trang giao diện thật ngoài AutoCAD trên desktop ẩn) | thêm ca thử khi sửa lõi, lệnh, giao diện |
| `00_QUAN_LY_DU_AN/review_dot_d/quet` | `quet_het.sh` (63 bộ quét ngẫu nhiên của bộ giải), `bd.ps1`, `QMain.cs`, `them.cs`, `rv/` | chạy khi sửa `VungTinh`, `GiaiMang`, `GiaiLuoi`, `HongBom`, `DungDoThi` |
