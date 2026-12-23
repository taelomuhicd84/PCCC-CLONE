# Kế hoạch dự án con 19_TINH_TOAN_PCCC

Chốt 01/12 13:40 sau khảo sát (`khao_sat/A…C4`). Yêu cầu và 5 lưu ý: `../CLAUDE.md`. Danh sách phép tính: `../README.md`.

## Các bước
| Bước | Việc | Ai | Xong khi |
|---|---|---|---|
| 0 | Khảo sát 6 báo cáo `khao_sat/` | xong 01/12 | A kiến trúc, B API quét vùng, C1 nước + bơm, C2 khói, C3 công trình, C4 điện |
| 1F | Khung chung `05_NEN_TANG_TINH` + test `04_KIEM_THU_TINH` + phép tính đầu tiên | XONG 18/12 bằng phép tính 10 (người dùng 07/12 đổi thứ tự: thủy lực + sơ đồ không gian làm trước); sửa theo review tới 23/12 (đợt D) | thiết kế thật: `KE_HOACH_THUY_LUC.md` |
| 1K | Chép NGUYÊN VĂN tri thức còn thiếu vào `01_TRI_THUC/` gốc (song song 1F, cây chính) | agent thường (có MCP fp) | K1 TCVN 7336:2021; K2 QCVN 06 PL C, E, D + 3.1.10, 3.4.8, 3.4.10; K3 TCVN 5687:2024 PL H, G.7, mục 7 + công thức EN 12101-6, ASHRAE; K4 TCVN 13456:2022 + sửa C.2 TCVN 7568-14 |
| 2 (ĐANG LÀM, kế: 16) | 12 phép tính còn lại, làm TỪNG phép tính một, mỗi phép tính một chuỗi: tri thức `01_TRI_THUC_TINH/NN.md` → mã → review → sửa | agent thường → `cad-lap-trinh` → `cad-review` → `cad-lap-trinh` | mỗi phép tính có ca thử có đáp số, `thu_tinh_toan.ps1` + `bien_dich_thu.ps1` đạt |
| 3 | Tích hợp: lệnh vào `DS_LENH` (`Lenh.cs`), `PackageContents.xml`, nút mở trên palette chính (`BangChinh.cs`), `build.bat` chép `01_TRI_THUC_TINH` + `03_DU_LIEU_TINH` vào bundle, `HUONG_DAN_SU_DUNG.md`, `chay_thu.ps1` gọi test tính toán, `02_LUAT_TINH/LUAT.md`, skill `tkpccc-tinh-toan-pccc` | `cad-lap-trinh` + `cad-review` | `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; merge `main` (sau khi phiên báo cháy commit) |

Script workflow từng bước lưu ở `workflow/` (phiên nào cũng chạy được: `Workflow({scriptPath: "<đường dẫn tuyệt đối>"})`).

## Thiết kế khung chung (05_NEN_TANG_TINH) — chốt 01/12, khung thật khác vài chỗ: theo mã `05_NEN_TANG_TINH` và phép tính 10
- Mỗi phép tính = lớp con của `PhepTinh` (namespace `TKPCCC.TinhToan`): số, mã, tên, file tri thức; `ThamSoMacDinh()` (tham số đơn + bảng tham số, mỗi tham số
  có mã, tên, ký hiệu, đơn vị, giá trị, nguồn Bản vẽ / Nhập / Mặc định, căn cứ); `Tinh()` thuần toán → `KetQuaTinh` (các bước: công thức, số thay vào, kết
  quả, căn cứ; các phép kiểm ĐẠT / KHÔNG ĐẠT; lưới mô phỏng; đồ thị; kết luận). Khung tìm lớp con bằng phản chiếu: thêm phép tính không sửa file chung.
- Quét vùng: lệnh `PCCC_TT_*` trong `partial class Lenh` (file mới, `[assembly: CommandClass]` đã có ở `Lenh.cs`), dùng lại `VungTaiDiem`, `MatChon`,
  `MaThietBi`/`Duyet`, `HeSoMet`, `TrongDaGiac`... qua lớp bọc `TT_*` trong `QuetVung.cs` (11 API đề xuất ở `khao_sat/B_api_quet_vung.md`). Bảng giao diện gửi
  lệnh bằng `GiaoDien.GuiLenh`, đọc kết quả từ biến tĩnh khi AutoCAD rảnh (mẫu `BangBoTri.cs:345`). Tên lệnh `PCCC_*` nên tự chịu chặn bản quyền;
  nút Tính trên giao diện gọi `BanQuyen.ChoChay()`.
- Đầu ra: bảng `Table` trên bản vẽ (mẫu `BangMb.cs`), bản đồ màu (Hatch SOLID theo ô) + chú giải, biểu đồ (polyline + chữ), ảnh PNG vẽ bằng `System.Drawing`
  (không phụ thuộc bản vẽ đang hiện), thuyết minh HTML một file (ảnh base64) lưu `<thư mục DWG>\TKPCCC_TinhToan\`.
- Giao diện (`ui/`): PaletteSet riêng "Tính toán PCCC" mở bằng `PCCC_TINHTOAN` (lệnh ở Cad.dll gọi UI.dll qua phản chiếu, không sửa `KhoiDongUi.cs`);
  thẻ phép tính có nút Tính + nút **?**; bảng phép tính chung (lưới tham số có cột Nguồn + Căn cứ, tab bảng tham số, tab Kết quả tô màu ĐẠT / KHÔNG ĐẠT,
  tab Hình; nút Quét vùng, Tính, Ghi bảng, Mô phỏng, Thuyết minh, ?). Widget, màu theo `05_NEN_TANG/ui/GiaoDien.cs`. Nút ? hiện `01_TRI_THUC_TINH/NN_*.md`
  (md → HTML trong WebBrowser, mẫu `BangTraCuu.cs`). Ô số đọc kiểu Việt Nam ("1.200" = 1200, "3,5" = 3,5): bản C# của `docSoVN`.
- Dữ liệu: `03_DU_LIEU_TINH/*.json` (nguồn từng dòng); thông số thiết bị theo hãng (dòng, dB, cd, K, đường bơm) ở `thiet_bi_ky_thuat.json`, để trống
  chờ catalogue, KHÔNG bịa số. Tìm file: biến môi trường `TKPCCC_TT_DU_LIEU` → `<DLL>\tinh_toan\` → repo qua `nguon_vat_tu.txt`.
- Test: `Tinh*.cs` thuần .NET; `04_KIEM_THU_TINH/thu_tinh_toan.ps1 [-PhepTinh NN]` biên dịch exe chạy ca có đáp số; `bien_dich_thu.ps1 [-PhepTinh NN]`
  biên dịch cả plugin nhưng chỉ lấy khung + phép tính NN trong 19_ (các agent làm song song không vấp mã dở của nhau); `thu_cad_tinh.ps1` chạy accoreconsole
  với bản vẽ thử dựng bằng mã (DLL thử riêng, không để trong thư mục `cad/`, `ui/`).

## Thứ tự phép tính (theo độ sẵn sàng tri thức)
- Đủ nguyên văn trong repo: 16 ắc quy (TCVN 7568-14:2025 5.13 + PL C, lõi có ở `SoDo.cs:653-701`), 18 âm thanh (TCVN 7568-14 5.11.2.1 cho còi;
  QCVN 10 H.4 cho loa), 09 thoát nạn (PL G, 3.2.8, 3.3.2), 08 giao thông chữa cháy (Điều 6).
- Sau Bước 1K: 10 thủy lực + 11 bọt (TCVN 7336:2021, chuyển lõi `04_BACKEND/shared/src/thuy_luc.ts` sang C#, dùng chung 18 ca test), 12 bơm (vật lý +
  catalogue, nhãn "dẫn xuất / thông lệ"), 07 khoảng cách (PL E), 06 hạng nhà + ngưỡng C1–C4 (PL C), 13/14/15 khói (TCVN 5687 PL H, QCVN 06 PL D,
  EN 12101-6, ASHRAE), 17 độ rọi (TCVN 13456).
- Hoãn tới khi có văn bản: g = Q/S + nhiệt trị vật liệu + áp suất nổ ΔP (SP 12.13130), thời gian thoát nạn (tài liệu [5] QCVN 06), NFPA 13/20/92/204,
  suy giảm âm qua tường / cửa (BS 5839-1), hệ số duy trì đèn (EN 1838 / BS 5266), khí hậu QCVN 02:2022, kho giá kệ TCVN 14496:2025.

## Điểm chờ người dùng chốt (làm trước bằng mặc định + tuỳ chọn trong bảng nhập)
1. Lõi thủy lực (`khao_sat/C1_nuoc_bom.md` mục 5): (a) cộng tổn thất cuộn vòi trên áp lăng Bảng H.7 (quy tắc người dùng dặn trước) — mặc định GIỮ quy tắc
   cũ, có tuỳ chọn "không cộng" theo H.2.7 chú thích 1; (b)–(e) làm theo nguyên văn TCVN 7336 / QCVN 10 (3 giờ nước ngoài nhà, 20 % cục bộ đúng gốc,
   20 % đã gồm cụm van theo B.3.13, hệ số K = Stt/S + Bảng 2).
2. Áp suất dư tối đa trên cửa lối ra: mặc định 50 Pa (QCVN 06 D.12 d), tuỳ chọn 150 Pa (TCVN 5687 7.14 d). Cách hiểu QCVN 06 D.11 b).
3. Văn bản còn thiếu (danh sách "Hoãn" ở trên): người dùng có file thì đưa vào để chép nguyên văn.
4. Catalogue thiết bị dùng thật (dòng tiêu thụ, dB @ 1 m, cd / lm, hệ số K, đường đặc tính bơm) để điền `thiet_bi_ky_thuat.json`.
5. Sai số học trong mẫu thuyết minh `07_CAD/01_TRI_THUC_VE/ve/mau-thuyet-minh-pccc.md:376-406` (khảo sát C4): sửa ở cây chính khi phiên báo cháy xong.
