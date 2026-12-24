# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.
(Rút gọn 23/12; bản đủ có diễn biến từng ngày 01/12–22/12: `git show da979cc:07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/TIEN_DO.md`.)

## ▶ CHẠY TIẾP TÍNH TOÁN (người dùng gõ "chạy tiếp tính toán" ⇒ làm theo mục này)

**ĐANG LÀM (24/12, máy ADMIN): làm tiếp thủy lực, bắt đầu từ SAU đợt D.** Mục "Đang ở đâu (23/12 tối)" bên dưới là trạng thái trước đó.
- Mã mới nhất: nhánh `tinh-toan-pccc` (`a8416f6`, máy HP 24/12 08:38) có đủ đợt C, đợt D, phép tính 16 và đợt "nhận bản vẽ thật" (65 commit sau `origin/main`, trước đây chưa ghi sổ, chưa ai soát độc lập).
  Máy ADMIN ghép `main` vào thành nhánh `tinh-toan-pccc-admin` (`a9a877c`): `thu_tinh_toan` 2747 ca đạt, `bien_dich_thu` đạt, `thu_trang` đạt. Chưa chạy `chay_thu`, `thu_mcp`, `thu_cad_tinh`.
- Cây `D:\1_DriveHQP\My Drive\1.PHÒNG THIẾT KẾ\1_Claude\1_TKPCCC` trên đĩa CHƯA có đợt D: `main` ở đó dừng ở C4, thiếu 96 commit của `origin/main`. Ghép vào ở bước cuối.
- Worktree trên máy ADMIN: `C:\TKPCCC_THU\wt_tl` (nhánh `tinh-toan-pccc-admin`, nơi gộp, bản mới nhất của sổ này). Năm nơi sửa: `wt_tl_tb` (nhánh `tl-nguon`), `wt_tl_dt` (`tl-dt`), `wt_tl_nd` (`tl-nd`), `wt_tl_giai` (`tl-giai`), `wt_tl_ph` (`tl-ph`); chỉ đọc: `wt_tl_doc`.
- Phần dở của đợt này đã nối xong: `VungQ`, `VungGon` (phép kiểm K20), `VungChuaThu` (K21), `HTinhMax`, `CauLenh`. Bản gộp `a644a82`: `thu_tinh_toan` 2886 ca đạt, `bien_dich_thu` đạt, `thu_trang` đạt.
- Đã soát mã 24/12 (workflow `wf_279904ae-d61`, năm mảng, mỗi mảng một người kiểm chứng): 49 phát hiện, cả 49 được xác nhận (13 CHẶN, 30 NÊN SỬA, 6 GHI CHÚ). Đã sửa cả 49 cùng các lỗi người soát tìm thêm, gộp ở `934ee33` (24/12 12:05):
  `thu_tinh_toan` 3277 ca đạt, `bien_dich_thu` đạt, `thu_trang` đạt. `main` tới `bd1d345` đã ghép vào nhánh.
  Đầu vào, bằng chứng, cách sửa: `review_dot_e/review_dot_e.json`, xếp theo mức; khoá `chua_soat` ghi phần chưa ai soát.
- Chạy thử nhẹ qua cổng `C:\TKPCCC_THU\log_tl\chay.ps1 -Wt <worktree> -Ten thu_tinh_toan` (tối đa hai lượt cùng lúc, chờ khi RAM trống dưới 2,5 GB).

**VIỆC KẾ của đợt này** (phiên 24/12 dừng ở 83 % ngữ cảnh, theo QUY TẮC SỐ 1)
0. Bản hiện tại (24/12 13:10): `thu_tinh_toan` 3534 ca đạt; `thu_cad_tinh` đủ ba nhóm trong accoreconsole đạt (124 ca); `thu_trang` đạt. Chưa chạy `chay_thu`, `thu_mcp`, `npm test`, `pytest`, `kiem_lien_ket` trên bản gộp.
1. Sửa 43 điểm của lượt soát cuối (10 CHẶN, 23 NÊN SỬA, 10 GHI CHÚ): `review_dot_e/soat_cuoi.json`, mỗi điểm có `nhom`, `dan_chung`, `cach_sua`, `kiem`. Kịch bản có sẵn, chạy thẳng:
   công cụ Workflow với `scriptPath` = `C:\TKPCCC_THU\log_tl\wf_sua_43.js` (5 agent sửa, 2 agent soát; năm worktree ở trên đã đứng sẵn ở bản mới nhất). Agent không commit.
   Xong thì commit từng nhánh, gộp vào `tinh-toan-pccc-admin`, chạy `log_tl\chay.ps1` (ba bộ thử nhẹ) và `log_tl\cad_luot.ps1 -Wt C:\TKPCCC_THU\wt_tl`. Người soát nêu CHẶN thì sửa; NÊN SỬA có từ trước thì ghi nợ, không mở lượt soát mới.
2. Nợ biết trước: ống rẽ tới đầu phun dài hơn 2 m không được coi là của nhánh nên cỡ lan không báo; lưới rất lớn không thử hết vùng trong giới hạn (K21 báo KHÔNG ĐẠT, PB có thể thấp hơn thật, đo tệ nhất 2,3 %).
3. Rà luật xong 24/12: 72 mục đã sửa, gộp ở `47b5194`; plugin `caveman`, `superpowers` tắt cho riêng dự án này ở `.claude/settings.local.json` gốc repo (không commit; bản cũ ở `C:\TKPCCC_THU\log_tl\sao_luu_cai_dat_2412`).
   Chờ người dùng: thang hở nối các tầng nổi có phải không gian thông tầng không (lời 06/11 và 09/11 trái nhau).
4. Test tổng một lần ở worktree mới `C:\TKPCCC_THU\Temp\wt_test` (đường có `\Temp\` thì `build.bat` không gọi `cai_dat.bat`), đặt `ACAD_DIR=C:\TKPCCC_THU\canh\acad` và `TKPCCC_DU_LIEU` = gốc cây mới:
   `build.bat`, `chay_thu` (gồm `thu_tinh_toan`, `thu_cad_tinh`), rồi `thu_mcp`, chạy lần lượt vì mỗi lúc chỉ một accoreconsole trên máy này, và giữ khoá `Global\TKPCCC_ACAD`.
   Phiên `CAD mốc D vòng 4` cũng dùng accoreconsole: chờ nó rảnh. `npm test`, `pytest`, `kiem_lien_ket` chạy cùng lúc được.
5. Ghép vào `main` ở cây mới theo skill, mục "Merge nhánh". Cây đó có 10 file sửa dở từ 14/12 (tích hợp `20_Tinh_PCCC` và `GhimPalette`), 6 file trùng file cần ghép và khớp hết với
   `20_Tinh_PCCC/00_QUAN_LY_DU_AN/tich_hop_20_chua_commit_1412.patch` ở cây cũ; 4 file còn lại cũng khớp (so 24/12 11:01). Cây cũ đã được dời từ `D:\1_DriveHQP\My Drive\1_TKPCCC` sang
   `D:\1_DriveHQP\My Drive\1.PHÒNG THIẾT KẾ\1_Claude\1_TKPCCC1` sáng 24/12; `19_TINH_TOAN_PCCC` ở đó không có gì chưa commit. Người dùng đã chốt 21/12 "1/ bỏ, 2/ gỡ"
   (bỏ `GhimPalette`, gỡ phần dùng `CuaSoCad20`) nên khi ghép: sao lưu `git diff` vào `20_Tinh_PCCC/00_QUAN_LY_DU_AN/`, trả cả 10 file về HEAD, rồi `--ff-only`. Không dùng stash.
   Người dùng xác nhận 24/12: máy HP không còn mã nào sau `a8416f6` chưa đẩy lên GitHub, nên chỉ máy ADMIN làm tiếp đợt này.
   Phiên CAD mốc D (`local_1ee022f6-6fcb-41ff-a088-0d08cb463da1`) làm trên cùng cây và cùng dùng accoreconsole: nhắn báo trước khi ghép. Ghép xong: push `main` và nhánh, gỡ các worktree `wt_tl*`, `wt_luat`, `Temp\wt_test`.
6. Hỏi người dùng lúc báo xong: K22 "Bơm đã chọn", K23 "Bể đã chọn" đang CẢNH BÁO, có nâng lên KHÔNG ĐẠT không; K21 KHÔNG ĐẠT ở nhà quá nhiều đầu cuối nhánh có hợp lời dặn 29/10 "cùng nhóm thì chỉ tính điểm xa nhất" không; thang hở (mục 3).

Quy trình (đọc trước, đủ dùng làm runbook): skill `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/SKILL.md`. Bản đồ file: `../README.md`.

**Đang ở đâu (23/12 tối, máy HP): NGƯNG THEO LỜI NGƯỜI DÙNG, chờ người dùng thử plugin** ("chạy xong là chạy xong tính toán thuỷ lực là ngưng rồi đóng plugin cho tôi test trước nha").
- XONG trên `main` và đã đóng vào plugin (`07_CAD\build.bat` ở cây chính, DLL 23/12 19:13): khung chung `05_NEN_TANG_TINH`; phép tính `10_THUY_LUC` (thủy lực, sơ đồ không gian: đợt C 18/12, đợt D 23/12, `REVIEW_THUY_LUC.md` mục 9);
  phép tính `16_AC_QUY_BAO_CHAY` (23/12). KHÔNG tự làm phép tính kế khi người dùng chưa bảo làm tiếp.
- Mã viết trong worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc`, có trên GitHub); trước khi viết: `git merge main` trong worktree. Sổ sách sửa ở cây chính.
- Lệnh: `PCCC_TINHTOAN`, `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG`, `PCCC_TT_SODOKG`, `PCCC_TT_GHIK`, `PCCC_TT_ACQUY`, `PCCC_TT_ACQUY_BANG`; trang palette "Tính PCCC". `20_Tinh_PCCC` không vào build.
- Test tổng gần nhất trên mã đã đóng gói (log `%TEMP%\tt_test_tong_dong_goi`): build OK; `chay_thu` 475 DAT, 6 LOI đều ở phần nhận vùng báo cháy (danh sách ngay dưới), trong đó `thu_tinh_toan` 2291 ca, `thu_cad_tinh`, `thu_trang` DAT; `thu_mcp` TAT CA DAT; `npm test` 68 DAT; `pytest` 54 DAT, 1 LOI có sẵn (bộ soát liên kết, tài liệu phiên khác).
- Chưa kiểm: `thu_gui` (AutoCAD của người dùng đang mở); mã phép tính 16 sau khi sửa theo review chưa có người soát độc lập lần hai (thay bằng 86 đột biến, chỉ 2 không bắt được vì không đổi kết quả).
- Máy HP thường chỉ còn 1–1,5 GB RAM trống: `canh_may.ps1` (mặc định 1,2 GB) tắt mọi accoreconsole của `chay_thu`, `thu_mcp` ⇒ đặt biến `TKPCCC_RAM_MIN=0.5` rồi mới chạy.

**VIỆC KẾ**
1. Người dùng báo lỗi khi thử ⇒ sửa trước: tái hiện thành ca `thu_cad_tinh` / `thu_trang`, sửa ở worktree, test tổng, merge, build lại.
2. Người dùng bảo làm tiếp ⇒ PHÉP TÍNH 18 (âm thanh báo cháy, có bản đồ màu + PNG). Đã tra sẵn, chưa viết mã:
   - Căn cứ: còi TCVN 7568-14:2025 5.11.2.1 (`01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md` dòng 517–549); loa QCVN 10:2025 H.4 (`01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn10-2025-den-loa.md` dòng 24–31); khảo sát `khao_sat/C4_dien_bao_chay.md` mục 3, `khao_sat/B_api_quet_vung.md`.
   - Mô hình: L = Lref − 20·log10(r/rref), cộng năng lượng các nguồn, lưới 0,5 m. Mức âm của thiết bị, suy giảm qua tường / cửa, ồn nền: người dùng nhập (CHƯA CÓ NGUYÊN VĂN).
3. Sau đó theo thứ tự `KE_HOACH.md`: 09 thoát nạn, 08 giao thông chữa cháy, rồi 11, 12, 07, 06, 13, 14, 15, 17. Mỗi lần MỘT phép tính: tri thức nguyên văn → mã + ca thử → review một lần → test tổng → merge → ghi sổ → push.

**Lỗi CÓ SẴN được chấp nhận** (không do 19_; lỗi khác danh sách này ⇒ sửa tới khi đạt):
- `chay_thu` đúng 6 LOI nhận vùng báo cháy: `hoc_bao_chay khung 7`, `hoc_bao_chay khung 6 SPRINKLER`, `TESTVUNGBCHAY quet tang 1 + lung`, `nha pho goc (INSUNITS 1)`, `nha pho: P.101 8,3`, và từ bản nhận vùng mới 23/12 (`3b82251`)
  thêm `Ban ve that test bao chay.dwg` (bản vẽ không commit, máy HP có: `PCCC_RAI` chạm hạn 75 giây; đã ghi cho phiên báo cháy ở `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`). Phiên báo cháy đổi mã thì đối chứng bằng `chay_thu` ở `main` HEAD.
- `kiem_lien_ket` ở cây chính: 5 lỗi, 32 cảnh báo, đều ở skill / tài liệu phiên khác. `thu_gui`: bước gọi MCP thỉnh thoảng trả rỗng, chạy lại một lần.

**Cần nhớ khi trả lời người dùng**
- ½ Q mỗi nửa vòng (người dùng chốt 18/12 #14) lệch giải mạng cả hai phía; hệ LƯỚI cao hơn 4–60 lần, vòng dài DN65–DN80 tới 5 lần ⇒ nên chọn "Giải mạng mọi trường hợp". Plugin cảnh báo ở K19. Số đo: `../01_TRI_THUC_TINH/10_THUY_LUC.md` mục 8.
- Ống chung của mạch họng riêng và sprinkler (hút, ống góp) phải đánh dấu "cả Q" / "hút" ở thẻ Về bơm.

**Còn treo, chờ người dùng**
1. Thử tay trang "Tính PCCC" trên AutoCAD thật (`KE_HOACH_THUY_LUC.md` 7.6), gồm hai bản vẽ cùng mở, sơ đồ không gian, thẻ Đầu phun (K), trang 16 Ắc quy. ĐANG CHỜ (23/12).
2. Thao tác "Xác nhận DN" (`REVIEW_THUY_LUC.md` mục 3 (1)) có làm không.
3. File của người dùng `08_BANG_TINH/thuy_luc/mẫu 2 hàng ko cùng đặc tính.xlsx` (chưa track) còn A_1 = 0,001108 ở I207, S263 (đúng là 0,01108): không tự sửa.
4. Năm điểm cuối `KE_HOACH.md` (lõi thủy lực (a), áp suất dư trên cửa, văn bản thiếu, catalogue thiết bị, mẫu thuyết minh): làm trước bằng mặc định + tuỳ chọn.
5. Cột áp quạt hút khói (mục dưới): số co / tê / côn trên tuyến bất lợi nhất; tính theo khí tiêu chuẩn hay nhiệt độ khói.

**Phép tính 16: chỗ biết mà để lại** (nhỏ, không sai số): chép bảng `PCCC_TT_ACQUY_BANG` sang chỗ khác rồi vẽ lại cùng tên tủ thì bản chép cũng bị thay; tên tủ quá 249 ký tự; bấm Esc ở dòng mới còn lại một dòng trống;
chuyển bản vẽ khi cửa sổ đang mở thì dòng tóm tắt đổi ở lần bấm kế.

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
