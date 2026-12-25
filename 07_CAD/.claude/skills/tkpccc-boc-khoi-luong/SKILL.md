---
name: tkpccc-boc-khoi-luong
description: Bóc khối lượng PCCC từ bản vẽ trong plugin AutoCAD của TKPCCC (07_CAD/09_PCCC/07_BOC_KHOI_LUONG) — thiết bị, dây tín hiệu / nguồn chống cháy và thường, ống chữa cháy + phụ kiện, van, quạt hút khói tăng áp, ống gió; thư viện block mẫu và layer mẫu đổi tên được, thay bằng block của người dùng; xuất Excel. Dùng khi người dùng nói "bóc khối lượng", "tiếp tục bóc khối lượng", "thống kê khối lượng", "gán block / layer của tôi", "block mẫu", "layer mẫu", "PCCC_KHOILUONG", hoặc khi sửa mã, dữ liệu, quy tắc suy ra của hạng mục này.
---

# Bóc khối lượng

Đọc theo thứ tự: `07_CAD/09_PCCC/07_BOC_KHOI_LUONG/THIET_KE.md` (quyết định, chia file, lệnh, nghiệm thu) → `cad/KlKieu.cs` (kiểu chung + chữ ký hợp đồng) → mục BÓC KHỐI LƯỢNG trong `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`.

## Chỗ làm
- Worktree `C:\TKPCCC_THU\Temp\wt_bkl`, nhánh `boc-khoi-luong` (chưa ghép vào `main`). Luật chung cho mọi agent: `C:\TKPCCC_THU\Temp\LUAT_AGENT_BKL.md` (cổng `Cong.exe`, C# 5, không commit, riêng tư).
- Khảo sát 25/12 (chỉ trên máy ADMIN, có tên block của hồ sơ khách nên KHÔNG đưa vào repo): `C:\TKPCCC_THU\Temp\bkl\<tên>\bao_cao.md` với tên = `block layer onggio ong day ui spec web banve excelthat danhmuc lichsu`;
  bản gọn cả 12: `bkl\ket_qua_ks1.json`, xem từng phần bằng `python bkl\xem.py <tên> tom_tat,dung_lai,thieu,rui_ro,de_xuat`.
  Dữ liệu: `bkl\danhmuc\danh_muc.json` (311 mã, 30 quy tắc suy ra, 22 quy ước, 13 gộp / tách), `bkl\banve\tong_hop.json` (17 luật layer, 12 kiểu nét, 96 luật tên thiết bị, 462 tên block, khoá `thu` là bộ thử), `bkl\excelthat\hang_muc.json`.

## Đợt viết mã (mỗi agent một nhóm file riêng, không ai sửa file của người khác)
| Việc | File |
|---|---|
| 0. dữ liệu (làm trước, các việc sau cần) | `03_DU_LIEU/vat_tu.json` (mã ưu tiên 1 + 2, 3 mã loa y nguyên nhánh `tinh-loa`, `QUAT_TANG_AP` `DIEN_TU_UT` `CUA_CC` đổi sang block), `03_DU_LIEU/khoi_luong.json`, `cad/KlDuLieu.cs` |
| 1. nhận dạng | `cad/KlNhanDang.cs`, `cad/KlLoaiTru.cs` |
| 2. tính | `cad/KlTinh.cs`, `cad/KlDay.cs` |
| 3. ống gió, phụ kiện | `cad/KlOngGio.cs`, `cad/KlPhuKien.cs` |
| 4. Excel | `cad/KlXlsx.cs` |
| 5. quét, lệnh | `cad/QuetKl.cs`, `cad/LenhKl.cs`, móc trong `05_THONG_KE/cad/BocKhoiLuong.cs`, thao tác `boc` trong `06_VE_TU_DONG_AI/cad/Spec.cs` |
| 6. mẫu | `cad/MauKl.cs`, `cad/LopKl.cs`, cột `ma` của `lop_day` trong `05_NEN_TANG/cad/CaiDat.cs` + `05_NEN_TANG/ui/BangChinh.cs` |
| 7. cửa sổ | `ui/CuaSoKhoiLuong.cs`, `ui/The*.cs` |
| 8. hình block | `15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json` cho mã block mới (13 mã lấy từ `ky_hieu_sodo.json`), kèm ảnh PNG để xem |
| 9. ghép (sau cùng, MỘT người) | `Lenh.cs` (`DS_LENH`, `MauHe`), `PackageContents.xml`, `PhanHe.cs`, `build.bat`, `TU_VUNG.md`, `HUONG_DAN_SU_DUNG.md`, `README.md`, `STRUCTURE.md`, bảng skill ở `CLAUDE.md` gốc, `chay_thu.ps1`, `thu_trang.ps1`, `KhungGia.cs` |

Sau đó: một `cad-review` + một agent bác bỏ, sửa, chạy cả bộ một lần, thử AutoCAD thật, so với bảng khối lượng thật của người dùng.

## Bẫy đã biết
- `chay_thu.ps1` gửi sẵn câu trả lời cho `PCCC_BOC`, `PCCC_BANG`, `PCCC_THEMBLOCK`: không thêm câu hỏi, không đổi dòng in; dòng in của lệnh mới không được bắt đầu bằng chữ L sau `[TKPCCC]`.
- XData `sodo` có ba giá trị: `thuyluc`, `bom` là sơ đồ (không đếm); `hutkhoi` là ống gió thật. Có `khoi` là phụ kiện thật; có `hkphu` mà không có `khoi` là nhãn, nét phụ.
- Không gắn `MA_VT` vào block `HK_*` (phép tính 13 sẽ bỏ qua block đó). Mã ống gió để `loai` = `khac`.
- `DynamicBlockReferencePropertyCollection`, `IdMapping`, `ObjectIdCollection` phải bọc `using`, không thì AutoCAD sập lúc có lúc không.
- Mã `he` = BC và `loai` = block tự vào bảng tính ắc quy: loa, thiết bị không lấy nguồn tủ báo cháy phải loại ra. Thêm `ONG_DN200` phải thêm cả `SPR_VAN_OSY_DN200`.
- Tên layer mẫu của người dùng `DN250` là layer linh tinh, không phải ống DN250. Kiểu nét `TÍN_HIỆU`, `NGUỒN` là dây CHỐNG CHÁY.
- Hai lệnh ghi cai_dat.json (cạnh DLL) cùng khoá `lop_day` (trang Cài đặt, thẻ Layer): thêm cột phải sửa cả hai, không thì bấm Lưu ở Cài đặt xoá mất cột mã.
