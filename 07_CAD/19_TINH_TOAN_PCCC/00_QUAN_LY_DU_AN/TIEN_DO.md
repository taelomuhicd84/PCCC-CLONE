# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.
(Rút gọn 23/12; bản đủ có diễn biến từng ngày 01/12–22/12: `git show da979cc:07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/TIEN_DO.md`.)

## ▶ CHẠY TIẾP TÍNH TOÁN (người dùng gõ "chạy tiếp tính toán" ⇒ làm theo mục này)

Quy trình (đọc trước, đủ dùng làm runbook): skill `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/SKILL.md`. Bản đồ file: `../README.md`.

**Đang ở đâu (23/12, máy HP):** khung chung `05_NEN_TANG_TINH` + phép tính `10_THUY_LUC` (thủy lực, sơ đồ không gian) XONG trên `main`: đợt C (17 điểm người dùng chốt 18/12) và **ĐỢT D (sửa theo review) XONG 23/12
(`73f5d12`)**, review cuối đợt D 43 phát hiện + 2, sửa hết (`REVIEW_THUY_LUC.md` mục 9). Đang chuyển sang các phép tính còn lại (Bước 2 của `KE_HOACH.md`).
- Mã viết trong worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc`, có trên GitHub); trước khi viết: `git merge main` trong worktree. Sổ sách sửa ở cây chính.
- Lệnh: `PCCC_TINHTOAN`, `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG`, `PCCC_TT_SODOKG`, `PCCC_TT_GHIK`; trang palette "Tính PCCC". `20_Tinh_PCCC` không vào build.
- Test tổng gần nhất (log `%TEMP%\tt_test_tong_1223`): build OK; `chay_thu` 387 DAT, đúng 5 LOI có sẵn, 5 bỏ qua (trong đó `thu_tinh_toan` 2077 ca, `thu_cad_tinh` DAT); `thu_mcp` DAT; `thu_trang` 57 ca DAT; `npm test` 68 DAT; `pytest` 54 DAT, 1 LOI có sẵn (bộ soát liên kết). Chưa chạy `thu_gui`, chưa build lại DLL ở cây chính: AutoCAD đang mở.

**VIỆC KẾ = PHÉP TÍNH 16 (ắc quy báo cháy, TCVN 7568-14:2025 5.13 + Phụ lục C).** Bản nháp đã viết và thử lõi (2001 ca), ở nhánh cục bộ `tt16` (máy HP, tách từ `da979cc`): lõi `TinhAcQuy`, `PhienAcQuy`, `LenhAcQuy`, trang `TrangAcQuy`,
`ac_quy_7568_14.json`, `16_AC_QUY_BAO_CHAY.md`, `Thu16_AcQuy.cs`. Còn: ghép vào `tinh-toan-pccc`, nhận bản vẽ bằng `Document.UserData` như thủy lực, thêm trang vào `thu_trang.ps1`, một lượt review Opus max, test tổng + `thu_gui`, merge.
Sau đó theo thứ tự `KE_HOACH.md`: 18 âm thanh, 09 thoát nạn, 08 giao thông chữa cháy, rồi 11, 12, 07, 06, 13, 14, 15, 17. Mỗi lần MỘT phép tính: tri thức nguyên văn → mã + ca thử → review một lần → test tổng → merge → ghi sổ → push.

**Lỗi CÓ SẴN được chấp nhận** (không do 19_; lỗi khác danh sách này ⇒ sửa tới khi đạt):
- `chay_thu` đúng 5 LOI nhận vùng báo cháy: `hoc_bao_chay khung 7`, `hoc_bao_chay khung 6 SPRINKLER`, `TESTVUNGBCHAY quet tang 1 + lung`, `nha pho goc (INSUNITS 1)`, `nha pho: P.101 8,3`. Phiên báo cháy sắp đưa bản nhận vùng mới vào `main`
  ⇒ danh sách sẽ đổi: đối chứng bằng `chay_thu` ở `main` HEAD.
- `kiem_lien_ket` ở cây chính: 15 lỗi, 31 cảnh báo, đều ở skill / tài liệu phiên khác. `thu_gui`: bước gọi MCP thỉnh thoảng trả rỗng, chạy lại một lần.

**Cần nhớ khi trả lời người dùng**
- ½ Q mỗi nửa vòng (người dùng chốt 18/12 #14) lệch giải mạng cả hai phía; hệ LƯỚI cao hơn 4–60 lần, vòng dài DN65–DN80 tới 5 lần ⇒ nên chọn "Giải mạng mọi trường hợp". Plugin cảnh báo ở K19. Số đo: `../01_TRI_THUC_TINH/10_THUY_LUC.md` mục 8.
- Ống chung của mạch họng riêng và sprinkler (hút, ống góp) phải đánh dấu "cả Q" / "hút" ở thẻ Về bơm.

**Còn treo, chờ người dùng**
1. Thử tay trang "Tính PCCC" trên AutoCAD thật (`KE_HOACH_THUY_LUC.md` 7.6), gồm hai bản vẽ cùng mở, sơ đồ không gian, thẻ Đầu phun (K).
2. Thao tác "Xác nhận DN" (`REVIEW_THUY_LUC.md` mục 3 (1)) có làm không.
3. File của người dùng `08_BANG_TINH/thuy_luc/mẫu 2 hàng ko cùng đặc tính.xlsx` (chưa track) còn A_1 = 0,001108 ở I207, S263 (đúng là 0,01108): không tự sửa.
4. Năm điểm cuối `KE_HOACH.md` (lõi thủy lực (a), áp suất dư trên cửa, văn bản thiếu, catalogue thiết bị, mẫu thuyết minh): làm trước bằng mặc định + tuỳ chọn.
5. Cột áp quạt hút khói (mục dưới): số co / tê / côn trên tuyến bất lợi nhất; tính theo khí tiêu chuẩn hay nhiệt độ khói.

## 23/12 (máy ADMIN) — CỘT ÁP QUẠT HÚT KHÓI: bảng tính Excel XONG, plugin chờ người dùng giao
`13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/`: `BANG_TINH_COT_AP_QUAT.xlsx` (hình thức theo mẫu người dùng, đã sửa lỗi của mẫu) + `README.md` (chỗ đã sửa, ô nhập, công thức từng cột).
Việc kế khi người dùng giao plugin: hỏi 2 điều còn chờ ở cuối `README.md` đó, rồi viết mã ở `13_HUT_KHOI_BU_KHI/cad`, `ui` (build chỉ gom hai cấp thư mục, `01_COT_AP_QUAT/cad` sẽ không được gom).
Đã áp bảng cho một tầng hầm thật (file ở `12_KET_QUA/`, không commit); hệ số phụ kiện đã tra ghi ở `README.md`. Người dùng chốt giữ lưu lượng bản vẽ 2 000 m³/h; còn chờ ống xả, catalogue miệng và van.

## Tri thức nguyên văn còn thiếu cho các phép tính sau (từ Bước 1K, 01/12)
- `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md` (223 dòng, CHƯA commit, chưa soát): còn 10 điểm phải đối chiếu PDF gốc (5.1.1, 5.1.2, 5.1.3, 5.1.5 + Bảng 1, 5.1.6, 5.2.1, 5.2.5, 5.2.7, 5.2.9, ngày công bố) ⇒ phép tính 17.
- `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` (170 dòng, CHƯA commit): H.1 đủ, H.2, H.3 dở; chưa có mục 7, G.7, EN 12101-6, ASHRAE ⇒ phép tính 13–15.
- QCVN 06: Phụ lục C, E chưa có trong repo (⇒ phép tính 06, 07); Phụ lục D chỉ có bản tóm (`02_DIEU_KHOAN/06_CHONG_KHOI/MOD_chong_khoi_PL_D.md`), chưa có nguyên văn (⇒ 13, 14); Phụ lục G đủ
  (`02_DIEU_KHOAN/05_THOAT_NAN/PHU_LUC_G_QCVN06.md`, ⇒ 09). 3.1.10, 3.4.8, 3.4.10: soát lại khi làm 07, 14.
- Nguồn PDF: thư viện `D:\$.4. QC - TCVN` ở máy HP; kho FP (`knowledge_search`, `laws_search` CSDL `pccc`). Máy ADMIN không có thư viện PDF, AutoCAD ở `F:\Autodesk\AutoCAD 2021` (`ACAD_DIR`).
- Script `workflow/buoc2_phep_tinh.js` (Bước 2, soạn 01/12) viết trước khi có khung thật: soát lại trước khi dùng, chạy từng phép tính một (chạy 12 chuỗi cùng lúc sẽ chạm 429).

Luật nhịp (22/12, `CLAUDE.md` gốc QUY TẮC SỐ 1): xong mỗi việc ⇒ ghi TIEN_DO + LICH_SU, commit, push rồi làm luôn việc kế trong cùng phiên; ngữ cảnh 80 % mới sang phiên mới.
