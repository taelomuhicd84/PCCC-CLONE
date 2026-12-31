---
name: tkpccc-boc-khoi-luong
description: Bóc khối lượng PCCC từ bản vẽ trong plugin AutoCAD của TKPCCC (07_CAD/09_PCCC/07_BOC_KHOI_LUONG) — thiết bị, dây tín hiệu / nguồn chống cháy và thường, ống chữa cháy + phụ kiện, van, quạt hút khói tăng áp, ống gió; thư viện block mẫu và layer mẫu đổi tên được, thay bằng block của người dùng; xuất Excel. Dùng khi người dùng nói "bóc khối lượng", "tiếp tục bóc khối lượng", "thống kê khối lượng", "gán block / layer của tôi", "block mẫu", "layer mẫu", "PCCC_KHOILUONG", hoặc khi sửa mã, dữ liệu, quy tắc suy ra của hạng mục này.
---

# Bóc khối lượng

Đọc theo thứ tự: `07_CAD/09_PCCC/07_BOC_KHOI_LUONG/THIET_KE.md` (quyết định Đ1–Đ13, lệnh) → `cad/KlKieu.cs` (kiểu chung, cuối file là chữ ký hàm giữa các file) → chỉ file cần sửa theo bảng dưới.
Tiến độ, việc nợ: mục BÓC KHỐI LƯỢNG trong `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`. Đường dẫn không ghi gốc là tính từ `07_CAD/09_PCCC/07_BOC_KHOI_LUONG/`.

## Sửa gì vào file nào
| Sửa gì | File |
|---|---|
| Mã, tên, ĐVT vật tư | `03_DU_LIEU/vat_tu.json` (gốc repo); mục in, nhóm, quy ước, quy tắc suy ra, gộp tách, layer mẫu, luật nhận dạng: `03_DU_LIEU/khoi_luong.json` |
| Đọc dữ liệu, ghi phần riêng của người dùng | `cad/KlDuLieu.cs` |
| Đoán mã theo tên layer, block, chữ; đọc DN, cỡ ống gió | `cad/KlNhanDang.cs` |
| Bỏ bảng ký hiệu, nét mẫu, nét lặp; nhắc bản chép; ống chính, ống theo đầu phun, đầu phun theo ống | `cad/KlLoaiTru.cs` |
| Tờ sơ đồ, chi tiết không đếm | `cad/KlTo.cs` |
| Gộp dòng, suy ra, hao hụt, giữ số gõ tay | `cad/KlTinh.cs` |
| Đoạn đứng, chừa đầu dây, về tủ | `cad/KlDay.cs` |
| Ống gió: m², tên cỡ (`KlOngGio.cs`); ghép hai nét, phân hệ (`KlOngGioNet.cs`); quét block và nét (`QuetGioKl.cs`) | `cad/` |
| Co, tê, côn, thập, nút bịt | `cad/KlPhuKien.cs` |
| Excel 4 trang | `cad/KlXlsx.cs` |
| Quét bản vẽ, câu cảnh báo của lượt quét | `cad/QuetKl.cs`; bộ đếm chung với `PCCC_BOC`: `07_CAD/09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs` |
| Lệnh, vùng bóc, cất trong bản vẽ, bảng trên bản vẽ, thao tác spec `boc` | `cad/LenhKl.cs` |
| Block mẫu; layer mẫu | `cad/MauKl.cs`; `cad/LopKl.cs` |
| Cửa sổ 5 thẻ (không xử lý bản vẽ) | `ui/CuaSoKhoiLuong.cs`, `ui/The*.cs` |

- Vùng bóc: `Tatca` cả Model; `Chon` hai góc, nhiều vùng, Enter ngay = vùng lần trước; `Khu` đường bao kín, hỏi số tầng, cao sàn, cao tuyến; `Doituong` chọn từng đối tượng.
- Khoá NOD `TKPCCC_KHOI_LUONG` giữ phần gõ tay, khu, lựa chọn khác mặc định, vùng bóc; thêm trường thì sửa cặp `KL_VietSua` / `KL_NhoHoacNod`, `KL_VietTuyChon` / `KL_DocTuyChon`, chữ phải ra ASCII.
- Thêm mã vật tư: `vat_tu.json` (`ma`, `ten`, `dvt`, `he`, `loai`, `ky_hieu`; `loai` block = đếm, tuyen = đo mét, còn lại = nhập tay) → `khoi_luong.json` khoá `vat_tu` (`muc`, `nhom` để lấy hao hụt, `chong_chay` với dây) → luật trong `nhan_dang` nếu muốn máy đoán.
  Mã block cần hình thì thêm vào `07_CAD/15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json`; lệnh `PCCC_LIB` bổ sung block còn thiếu vào `PCCC_Blocks.dwg`. Mã cũ không đổi tên, không xoá, không đổi `he`.
- Luật tên layer (`nhan_dang.lop`), tên thiết bị (`ten_thiet_bi`): luật đứng trước thắng, luật hẹp để trên. Biểu thức viết chữ HOA không dấu, "_" đọc như dấu cách, KHỐI đọc là KHOOI (KHÓI là KHOI); `{n}` là DN lấy ở nhóm 1.
- Ký hiệu lấy từ hồ sơ mẫu: `tu_dien_block.json` (không commit), khoá là tên block hoặc `tên|số đối tượng`, giá trị `ma` ("A|B" = chưa phân biệt được, "A+B" = một block là nhiều thiết bị, "-" = không đếm), `so`, `chu`, `chac`.
- Tên block máy đặt: `<tên>_GIUA` là bản chép dời gốc về giữa hình; block con trong thư viện là `<cha>$con$<con>` để không đụng tên block của bản vẽ. Đừng đổi hai kiểu tên này.

## Chạy thử (`04_KIEM_THU/`, sửa phần nào chạy bộ đó, một lần)
| Bộ | Thử gì | AutoCAD |
|---|---|---|
| `thu_kl_thuan.ps1` | các file `cad/` không có chữ `Autodesk` (`Thu07_*.cs`) | không |
| `thu_kl_trang.ps1` | cửa sổ, bấm nút (`trang/ThuKlTrang.cs`, `trang/ThuKlGan.cs`; bản vẽ giả `trang/KhungGiaKl.cs`); `-Anh <thư mục>` in PNG từng thẻ, xem bằng mắt | không |
| `thu_kl.ps1` | vẽ bản thử, bóc, vùng, cất và mở lại, Excel (`ThuKl.cs`) | accoreconsole |
| `thu_kl_mau.ps1` | block mẫu, layer mẫu (`ThuKlMau.cs`) | accoreconsole |

Hai bộ sau tự dịch plugin; có sẵn DLL thì truyền `-Dll <thư mục>`. Trên máy ADMIN đi qua cổng, mỗi lúc một accoreconsole (Git Bash, timeout 600000):
`/c/TKPCCC_THU/canh/Cong.exe acad han=400 -- powershell -NoProfile -ExecutionPolicy Bypass -File <đường dẫn>.ps1`; hai bộ đầu bỏ `acad han=400`. `07_CAD/04_KIEM_THU/chay_thu.ps1` chạy cả bốn. Số mong đợi trong ca thử phải tính tay từ toạ độ vẽ, không chép số máy ra. Tài liệu người dùng ở `07_CAD/00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md` mục 3.6.

## Bóc một bộ hồ sơ thật (thử 26/12, máy ADMIN)
Công cụ và ví dụ đủ bước: `C:\TKPCCC_THU\Temp\ht3\` (đọc file VIEC và HUONG_DAN_AGENT ở đó; không đưa vào repo vì là hồ sơ khách).
1. Chép bản vẽ sang thư mục tạm, plugin bóc hàng loạt qua cổng `Cong.exe acad` và xuất DXF; mọi agent chỉ đọc JSON rút từ DXF và PDF bản in, không ai mở AutoCAD.
2. Đặt toạ độ CAD lên bản in bằng khung nhìn (viewport), không tin tỉ lệ ghi ở khung tên. Chỉ tính block có in ra giấy.
3. Đọc bảng ký hiệu của chính hồ sơ trước, gán vào file mẫu riêng (mau_cua_toi) của bản chép plugin, bóc lần hai rồi so.
4. Agent bóc theo từng hệ, từng nhóm tầng; lượt sau soát bằng cách khác; một agent gộp mỗi hệ; cuối cùng đối chiếu câu chữ với số.
5. Bảng khối lượng có sẵn của thiết kế để niêm phong tới khi số của mình chốt, rồi mới so và phân xử từng chỗ lệch trên bản vẽ. Thiết kế thiếu bao nhiêu thì thử cộng theo tầng: thường là sót hẳn vài tầng.
6. Phần bản vẽ không vẽ mà phải tính (đoạn đứng, dây về tủ, phụ kiện, giá treo): ghi "suy ra" kèm công thức, và nêu ảnh hưởng nếu giả định sai.

## Bẫy đã biết
- `chay_thu.ps1` gửi sẵn câu trả lời cho `PCCC_BOC`, `PCCC_BANG`, `PCCC_THEMBLOCK`: không thêm câu hỏi, không đổi dòng in; dòng in của lệnh mới không được bắt đầu bằng chữ L sau `[TKPCCC]`.
- XData `sodo` có ba giá trị: `thuyluc`, `bom` là sơ đồ (không đếm); `hutkhoi` là ống gió thật. Có `khoi` là phụ kiện thật; có `hkphu` mà không có `khoi` là nhãn, nét phụ.
- Không gắn `MA_VT` vào block `HK_*` (phép tính 13 sẽ bỏ qua block đó). Mã ống gió để `loai` = `khac`.
- `DynamicBlockReferencePropertyCollection`, `IdMapping`, `ObjectIdCollection` phải bọc `using`, không thì AutoCAD sập lúc có lúc không.
- Mã `he` = BC và `loai` = block tự vào bảng tính ắc quy: loa, thiết bị không lấy nguồn tủ báo cháy phải loại ra. Thêm `ONG_DN200` phải thêm cả `SPR_VAN_OSY_DN200`.
- Tên layer mẫu của người dùng `DN250` là layer linh tinh, không phải ống DN250. Kiểu nét `TÍN_HIỆU`, `NGUỒN` là dây CHỐNG CHÁY.
- Hai lệnh ghi `%APPDATA%\TKPCCC\cai_dat.json` cùng khoá `lop_day` (trang Cài đặt, thẻ Layer): thêm cột phải sửa cả hai, không thì bấm Lưu ở Cài đặt xoá mất cột mã.
- Từ điển block đoán theo chữ cạnh ký hiệu hay sai: trước khi thêm hoặc nhận phải in bảng hình các block ra xem bằng mắt.
- Mọi biểu thức tên được thử trên hai cách đọc, Unicode và VNI: "THOÁT" đọc kiểu VNI ra "THOT". Thêm luật thì thử cả tên gõ VNI lẫn tên Unicode, kẻo khớp nhầm.
- Biến trong lambda trùng tên biến ngoài là lỗi CS0136 (C# 5), kể cả khi biến ngoài khai sau. Đối tượng AutoCAD tạm chưa đưa vào bản vẽ (nét, `ResultBuffer`) phải bọc `using`.
- Câu cảnh báo mới: kèm số lượng, chỗ (layer, toạ độ) và cách sửa ở thẻ nào. Còn nghi thì đếm và nhắc, không lặng lẽ bỏ. Không đưa tên hồ sơ, tên block của khách vào mã, ca thử, tài liệu.
