# Nhật ký dự án con 19_TINH_TOAN_PCCC

## 2026-12-01 — lập dự án con
Người dùng giao (nguyên ý): thêm cây nhỏ dự án `19_TINH_TOAN_PCCC` (cây thư mục như đã dạy, có CLAUDE.md, lịch sử, tiến độ riêng); làm plugin CAD tính toán
mọi thứ về PCCC: tải trọng cháy, khoảng cách PCCC, thủy lực (sprinkler, foam đầu phun kín hoặc hở, pre-action), hút khói – bù khí, tăng áp buồng thang và
buồng đệm, thông gió tự nhiên, bãi đỗ xe PCCC và lối vào trên cao, thoát nạn, ắc quy dự phòng báo cháy, công suất bơm và đường đặc tính khi ghép song song
hoặc nối tiếp, độ rọi exit / đèn sự cố (có mô phỏng + hình ảnh), cường độ âm thanh thiết bị báo cháy (có mô phỏng + hình ảnh); còn nữa sẽ giao sau.
Lưu ý: (1) thư mục hợp lý, có số thứ tự; (2) dẫn chứng + công thức rõ, trích mục / điều của tiêu chuẩn, quy chuẩn; (3) mỗi hạng mục có dấu ? hướng dẫn cách
tính, cách đọc; (4) hạn chế nhập tay, quét chọn vùng trên AutoCAD lấy thông tin, plugin chạy trong CAD; (5) dùng skill + tri thức trong repo và kho FP.
Thêm: Excel tham khảo ở `D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel` (không chép hết, có cái đúng cái sai); ngữ cảnh > 35 % thì compact /
sang phiên mới; usage 5 giờ 90–95 % thì dừng, lưu tiến độ + lịch sử, reset thì tự chạy tiếp không hỏi.

Đã làm:
- Vị trí: `07_CAD/19_TINH_TOAN_PCCC/` (07_CAD đã có tới `18_MCP`, nên 19 là số kế tiếp). Plugin tính toán nằm trong plugin PCCC (`TKPCCC.Cad.dll`,
  `TKPCCC.UI.dll`) vì build tự gom `??_*\??_*\cad|ui` và cần dùng lại hàm nhận phòng, cửa, thiết bị, ống của plugin.
- Sổ sách: `CLAUDE.md`, `README.md` (13 phép tính đánh số 06–18 theo nhóm công trình → nước → khói → điện), `TIEN_DO.md`, file này, `KE_HOACH.md`.
- Skill `fp` hoá ra là bộ đổi key gateway (tải script từ mạng rồi chạy): không chạy. Plugin FP AI CAD (`FPCad.bundle`) là khung chat AI vẽ, không có
  phần tính toán; kho tri thức FP dùng qua MCP `fp`.
- Workflow khảo sát `wf_b2b6632b-c48` (6 agent chỉ đọc) ghi `khao_sat/`.
- Khảo sát xong (6 agent, khoảng 25 phút): `khao_sat/A_kien_truc_plugin.md`, `B_api_quet_vung.md`, `C1_nuoc_bom.md`, `C2_khoi_thong_gio.md`,
  `C3_cong_trinh_thoat_nan.md`, `C4_dien_bao_chay.md`. Phát hiện chính: build tự gom thư mục mới (chỉ 2 cấp); lệnh `PCCC_TT_*` đặt trong `partial class Lenh`
  là đủ, tự chịu chặn bản quyền; quét phòng / thiết bị / ống dùng lại `VungTaiDiem`, `MatChon`, `MaThietBi`; thiếu nguyên văn TCVN 7336, QCVN 06 PL C/E/D,
  TCVN 5687 PL H, TCVN 13456 trong repo (bản gốc có ở `D:\$.4. QC - TCVN\`); chưa có văn bản cho tải trọng cháy g = Q/S, áp suất nổ (SP 12.13130),
  thời gian thoát nạn, NFPA. Excel tham khảo: phần lớn có lỗi (chi tiết từng file trong báo cáo C1–C4); `BANG_TINH_PCCC_TONG_HOP.xlsx` đúng nhiều nhất.
- Chốt thiết kế khung + thứ tự phép tính + điểm chờ người dùng: `KE_HOACH.md`. Script Bước 1: `workflow/buoc1_khung_tri_thuc.js`.
- Worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc`); test gốc ở worktree TAT CA DAT. Phiên chuyển sang phiên mới ở 31 % ngữ cảnh.

## 2026-12-01 tối (máy ADMIN) — chạy lại Bước 1, soạn Bước 2, dừng theo người dùng
Người dùng: "làm tiếp tục"; usage tuần 96–98 % thì dừng ở task gần nhất, ghi tiến độ + lịch sử; ngữ cảnh 35 % thì compact / sang phiên nhánh; cấp toàn quyền.
21:21 người dùng bảo "dừng và ghi tiến độ và history".

Đã làm:
- Phát hiện run Bước 1 `wf_301b8cee-67a` ở máy HP không để lại gì (nhánh `tinh-toan-pccc` vẫn 21a970c, không file mới). Máy ADMIN khác máy HP: AutoCAD 2021 ở
  `F:\Autodesk\AutoCAD 2021` (khoá registry `R24.0\ACAD-4101:409` `AcadLocation`), không có thư viện PDF `D:\$.4. QC - TCVN`; `.git` chung qua OneDrive nên
  worktree trỏ đường dẫn máy HP ⇒ `git worktree repair` về đường dẫn ADMIN. `chay_thu.ps1` ở worktree với `ACAD_DIR` + `TKPCCC_DU_LIEU`: TAT CA DAT.
- Kho FP có chữ văn bản theo mục (`vb:tcvn-5687-2024#Phụ lục H`, verified) ⇒ sửa `workflow/buoc1_khung_tri_thuc.js`: ROOT máy ADMIN, `ACAD_DIR`, nguồn tri thức
  1K = FP + repo, phần thiếu ghi "CHƯA CÓ NGUYÊN VĂN: cần PDF gốc" (ed2cad9). Chạy run `wf_d2f7fc89-8f0` từ 21:10.
- Soạn `workflow/buoc2_phep_tinh.js` (12 phép tính, mỗi phép tính: tri thức → soát độc lập 2 góc → sửa → mã → review 2 góc → sửa → xác nhận; 11, 12 chờ mã 10;
  14, 15 chờ mã 13; cuối hợp nhất + review cuối); chạy khô bằng agent giả 5 tình huống (sạch, lỗi mọi nơi, chuỗi 10 chết, 13 còn CHẶN, mã 10 chết): không treo,
  75–124 agent (37d41e1).
- Dừng 21:21 (TaskStop). Lúc dừng: K4 xong (`01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md`, từ khoảng 35 key FP laws verified, 10 điểm cần PDF gốc; C.2
  TCVN 7568-14 trong FP vẫn vỡ ⇒ không sửa); K3 dở (`01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` chép một phần); K1, K2, 1F chưa ra file.
  Hai file 1K để nguyên, chưa commit (chưa soát; K3 còn dở). Cách chạy tiếp: `TIEN_DO.md` mục 01/12 21:22.

## 2026-12-07 (máy HP) — giao mới: thủy lực + sơ đồ không gian 3D; khảo sát 5 mảng xong
Người dùng giao (nguyên ý): lấy kho plugin, LISP, mọi thứ của kho tri thức FP; làm plugin tính toán PCCC trong `07_CAD/19_TINH_TOAN_PCCC`, tham khảo
`07_CAD/20_Tinh_PCCC`; trước mắt làm tính toán thủy lực và 3D sơ đồ không gian tính toán (vẽ luôn sơ đồ không gian); cấu trúc thư mục như thư mục mẹ,
chia hạng mục rõ để dễ sửa — thủy lực + 3D chỉ là một hạng mục nhỏ trong tính toán PCCC. Dặn thêm: ngữ cảnh tới 40 % thì xong task nhỏ, ghi tiến độ +
lịch sử, sang session mới làm tiếp; KHÔNG tự auto compact (đã gỡ `CLAUDE_AUTOCOMPACT_PCT_OVERRIDE=40` ở `~/.claude/settings.json`, ghi `CLAUDE.md` gốc).
- Worktree `tinh-toan-pccc`: `git worktree repair` về máy HP, rebase lên main 40e7900 (commit khuôn tri thức thành 48d012d). Mã viết ở đó.
- Khảo sát (run `wf_e192ece1-633`, 5 agent, ~13 phút): `khao_sat/D_kho_fp.md` (kho FP: có nguyên văn TCVN 7336 PL B, khoá laws Bảng H.5/H.7;
  không có API .NET chi tiết, không có LISP/plugin vẽ sơ đồ không gian), `E_tham_khao_20.md` (20_: công thức đơn lẻ đúng nhưng tính trên ống giả sinh theo n,
  không dựng đồ thị ống, Stt bị thay bằng Smin, Z không so với trục bơm ⇒ không dùng kết quả; học cách đọc block lồng/Xref, cao độ, khung xem 3D),
  `F_loi_thuy_luc_port.md` (19 hàm lõi TS, 15 ca vàng, đề xuất bộ giải cây + đặc tính nút theo B.2.8–B.2.12), `G_api_cad_thuy_luc.md` (API plugin: ống
  polyline 2D, DN theo layer, không lưu cao độ, chưa có vẽ 3D; 20_ đã sửa 5 file chung), `H_tcvn7336_nguon.md`.
- Tri thức mới (K1 của kế hoạch cũ): `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md` — nguyên văn TCVN 7336:2021 từ PDF gốc (mục 1, 4,
  5.1–5.3, 5.4.4, chọn lọc 5.5–5.8, PL A, PL B đủ + Bảng B.1–B.3), lỗi in giữ nguyên đánh [sic]. JSON của 20_ có số sai (nhóm 7 t = 60, omega_max 12/9,
  DN 200–300 ống dẫn khí và nước, H.7 DN 50 thiếu 3 hàng lăng 19 mm) ⇒ 19_ dựng dữ liệu lại từ file nguyên văn.
- Điểm chờ chốt (làm mặc định, có tuỳ chọn, hỏi gộp khi báo kết quả): tổn thất theo PL B (không Hazen-Williams); cục bộ 20 % B.3.13; cuộn vòi giữ quy tắc cũ;
  A_1 = 0,001108 trong ca mẫu nghi gõ thiếu số 0; MPa↔m theo Z = H/100; cao độ phẳng theo tầng + cote/XData (chưa đọc mái dốc); sơ đồ vẽ cả 3D thật và trục đo
  2D tại điểm chọn; chưa sửa file dùng chung, chưa đụng 20_.
- Đang chạy: thiết kế `KE_HOACH_THUY_LUC.md` (run `wf_b503d8b7-25a`: kiến trúc sư → 2 phản biện → chỉnh sửa).

## 2026-12-07 → 08 (máy HP) — thiết kế thủy lực + sơ đồ không gian XONG (bản sửa 3)
- Người dùng chốt 07/12 11:10 (ponytail ultra hỏi cắt phạm vi, người dùng giữ đủ): plugin có màn XEM 3D riêng, xuất CAD là TRỤC ĐO 2D; mạng có tuỳ chọn
  nhánh cụt + vòng + nhiều tầng tự nối; CÓ chế độ tính nhanh (chép lõi TS); nhập bằng HỘP THOẠI, mỗi dòng nút "?". Sau đó giao toàn quyền, "làm tiếp".
- Sự cố: workflow thiết kế chết khi phiên VS Code nạp lại (11:08), chạm hạn mức 429 hai lần (11:51, 20:30), phản biện lỗi 503 một lần ⇒ resume theo cache.
- 3 phản biện (tiêu chuẩn, CAD/C#, đầy đủ/người dùng): 13 CHẶN + 41 NÊN SỬA, bước sửa xác nhận đúng hết: S1 tự soát SAI (UI.dll đã có
  `[assembly: CommandClass]` ⇒ lớp lệnh UI 19_ phải khai), `HangB2` hai file, bộ giải "hàm mở" mũ ⇒ đổi sang 3 dạng CAY / B212 / GIAI_MANG (GGA
  Todini–Pilati, cùng công thức PL B, tìm áp nguồn đơn điệu; đặc tính đóng chỉ để kiểm chéo + thuyết minh), kiểm áp max ở nơi áp cao nhất, nhập tầng vào
  hộp thoại (thẻ Tầng + `PCCC_TT_TANG`), `chonSoDau` theo Ω = Stt/n, bước 0 đủ cho 4 việc sóng 1.
- Kết quả: `KE_HOACH_THUY_LUC.md` 1663 dòng (45 file, W1–W6, ca vàng 15 TS + G1–G18 + accoreconsole A–H), 9 nhóm câu hỏi người dùng (9.3) chạy mặc định.
  Script workflow lưu ở `00_QUAN_LY_DU_AN/workflow/` (`tt-thuy-luc-thiet-ke.js`, `tt-thuy-luc-viet-ma.js`).

## 2026-12-08 (máy HP) — viết mã sóng 1
- 09:20 chạy `wf_3d558bda-4c8` (args `workflow/tt-thuy-luc-chia-viec.json`). W1, W2, W6 xong; W3 chạm 429 lúc 09:52 (reset 13:59) ⇒ 14:40 resume.
- Người dùng dặn: "chạy xong 1 task nhỏ trong đó thì auto compact lại nha" ⇒ thay luật 07/12 (không auto compact); ghi sổ ở mỗi mốc là đủ.
- 08/12: sóng 1 + sóng 2 + tích hợp xong (mốc 1b904b7, 89b88e8, 07fcebf trên nhánh worktree); test hạng mục TAT CA DAT (1370 ca + accoreconsole A–H);
  bộ chung chỉ còn lỗi có sẵn. Review vòng 1 chạm 429. 09/12 11:50 resume phần review. Người dùng nhắc: xong task gần nhất thì ghi sổ rồi compact.
- 09/12: review vòng 1 xong (11 CHẶN, 27 NÊN SỬA), kiểm chứng chạm 429. 14/12 10:20 resume phần kiểm chứng + sửa + chốt.
- 14/12: người dùng dặn "xong task nhỏ thì nhảy sang phiên mới làm nha" ⇒ luật mới (CLAUDE.md gốc + memory); TIEN_DO có mục VIỆC KẾ cho phiên mới.
- 14/12 10:20–10:55: kiểm chứng vòng 1 xong (47 phiếu), 4 nhóm sửa xong (36 việc đã sửa, test từng nhóm DAT, còn 15 con_loi). Người dùng bảo dừng ở task
  gần nhất ⇒ dừng workflow trước bước test tổng; commit mốc `0ba532b` trên nhánh `tinh-toan-pccc` và push nhánh lên GitHub; xuất lỗi review + việc sửa ra
  `00_QUAN_LY_DU_AN/REVIEW_THUY_LUC.md`; TIEN_DO có mục "▶ CHẠY TIẾP TÍNH TOÁN" (vị trí mã + 5 việc kế) cho lệnh "chạy tiếp tính toán" ở phiên sau.

## 2026-12-15 (máy HP) — test tổng sau sửa vòng 1 ĐẠT; soát lại con_loi
- Người dùng: "chạy tiếp tính toán", nhắc làm trước bước test tổng bị dừng 14/12.
- Test tổng trên `0ba532b` (worktree `tinh-toan-pccc`, chạy tuần tự ≈ 5 phút): `thu_tinh_toan` TAT CA DAT 1452 ca; `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT;
  `chay_thu` 2 LOI có sẵn ca "nha pho"; `thu_mcp` TAT CA DAT; `kiem_lien_ket` 1 LOI có sẵn + 8 cảnh báo lệnh chưa khai (nhánh chỉ đổi 51 file trong 19_).
- Soát 15 con_loi trên mã: 8 đã sửa (nhóm sửa sau phủ mục của nhóm trước), 2 bỏ có chủ ý, 1 báo người dùng ⇒ còn 4 việc mã + sửa tài liệu
  (`REVIEW_THUY_LUC.md` mục 2a). Không đổi mã. Theo luật 14/12: ghi sổ, commit, push rồi sang phiên mới.

## 2026-12-18 (máy HP) — sửa 4 con_loi còn thật (việc 2) XONG, mốc 9aa6ff2
- Workflow `wf_d4943bc0-4f9` (15/12) chết vì 429 ngay đầu, chưa sửa file. Ultracode đã tắt ⇒ chạy lại bằng 2 agent nền song song, bài giao lấy từ
  `workflow/tt-thuy-luc-con-loi.js` (hằng LUAT + mảng VIEC, tập file riêng, TDD).
- A: `SoTinh.LuuYDau` (ghi chú tính nhanh in đầu thuyết minh), `Net3.Ma` + `VeGdi.TimGan` thuần (khung 3D nối bảng ĐOẠN), tài liệu bước 13 (Qbơm / bể Sửa R4, t_ng từ JSON).
  B: `DauTho.NguonZ` (XData z đầu phun luôn so với sàn; trước đó bật TL_Z_THAT thì bị hiểu tuyệt đối, accoreconsole lệch 0,036 MPa), `KetQuaMang.PSpNutRe/PHongNutRe`
  (thuyết minh so áp nút rẽ in đủ 2 vế), ca accoreconsole C2. 12 ca mới đỏ trên mã cũ, xanh sau sửa.
- Phiên chính: áp 2 yêu cầu tài liệu của B vào `10_THUY_LUC.md`, cập nhật `KE_HOACH_THUY_LUC.md` theo hợp đồng mới và các sửa vòng 1; test tổng 1500 ca DAT, các bộ chung
  chỉ lỗi có sẵn; commit `9aa6ff2` trên nhánh, push nhánh. Gộp 10 commit mới của origin/main (phiên CAD + 13_HSNT) bằng merge (cây chính có việc dở phiên khác).
- Kiểm máy: HP có Python 3.12, SECURELOAD=0 (bài học "SECURELOAD=1 / không Python" 18/12 của phiên CAD là máy khác).

## 2026-12-18 chiều (máy HP) — review vòng 2 (việc 3) XONG, mốc 8436eff
- 2 agent review nền (Opus high, chỉ đọc) trên diff `07fcebf..9aa6ff2`: góc tiêu chuẩn + thuật toán (0 CHẶN, 7 NÊN SỬA, 6 GHI CHÚ); góc AutoCAD/C# + UI
  (0 CHẶN, 5 GHI CHÚ; xác nhận 13 lỗi vòng 1 của góc này đã sửa đúng, C# 5 sạch). Báo cáo gốc + phần đã sửa / để lại: `REVIEW_THUY_LUC.md` mục 3.
- Phiên chính kiểm chứng trên mã rồi sửa: nhãn "So áp tại nút rẽ" theo HongThang; bước PB = max(PB_sp; PB_VT) khi họng riêng mạch; cảnh báo "tạm 3 m" vào kq.CanhBao
  (chỉ vùng TuDong); đầu phun Z thật ≈ 0 coi như chưa có Z; kiểm P_vùng ≤ 1 hạ CẢNH BÁO (LUAT K6c); cảnh báo layer PCCC_ONG_<khác DN> (QUET ong_khac=);
  lời báo bảng tầng đường dòng lệnh; ô cao độ gõ lệch < 0,5 mm; tài liệu 10_THUY_LUC.md bước 2 + K6c, KE_HOACH 4.5 / G10 / K6c.
- Test tổng (log `%TEMP%\tt_test_tong_1812b`): `thu_tinh_toan` TAT CA DAT 1507 ca; `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT; `chay_thu` chỉ 2 LOI có sẵn "nha pho";
  `thu_mcp` TAT CA DAT; `kiem_lien_ket` 1 lỗi có sẵn + 37 cảnh báo như cũ. Commit `8436eff` nhánh `tinh-toan-pccc`, đã push.

## 2026-12-18 tối (máy HP) — merge thủy lực vào main (việc 4) XONG
- Kiểm: nhánh `tinh-toan-pccc` chỉ THÊM 52 file trong 19_ (không đụng file chung); phần 19_ `main` đổi từ gốc chung chỉ là sổ sách ⇒ không trùng.
- Trong worktree: `git merge --no-ff main` ⇒ `2cb964c` (sạch). Test tổng trên kết quả merge (log `%TEMP%\tt_test_tong_1812c`): `thu_tinh_toan` TAT CA DAT 1507 ca;
  `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT; `thu_mcp` TAT CA DAT; `chay_thu` 6 LOI; `kiem_lien_ket` 12 lỗi, 39 cảnh báo.
- `chay_thu` 6 LOI (trước 2): đối chứng bằng worktree tạm ở `main` HEAD `c23eb5f` (chưa có 19_) ra Y HỆT 6 LOI ⇒ lỗi có sẵn của phiên báo cháy (ca nhận vùng
  đổi theo `KhoiCung` / `NhanVung` mới), không do 19_. `kiem_lien_ket` 12 lỗi đều ở skill phiên khác (`tkpccc-chon-vung`, `tkpccc-hsnt`, `tkpccc-ghi-chu-ban-ve`,
  `tkpccc-cad-console`). Danh sách lỗi chấp nhận ghi ở TIEN_DO mục ▶.
- Cây chính: `git merge --ff-only tinh-toan-pccc` (chỉ thêm 52 file 19_, file dở chưa commit của phiên khác giữ nguyên); `main` = `2cb964c`.
- Sổ sách: `19/README.md` thêm bảng "Đã có mã" (05 + 10); skill nhỏ mới `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/SKILL.md` (runbook: đọc gì, nơi viết mã,
  test tổng, cách merge, thêm phép tính mới, bài học; có `model: opus`, `effort: high` vì `kiem_lien_ket` bắt frontmatter skill module); TIEN_DO viết lại mục ▶.
- Báo người dùng: 17 câu 9.3, GHI CHÚ để lại review vòng 2, thử tay UI 7.6, tích hợp file chung 9.2 (chờ phiên báo cháy rảnh).

## 2026-12-18 tối (máy HP) — người dùng chốt 17 câu 9.3 (việc 5 xong)
- Báo người dùng 17 câu `KE_HOACH_THUY_LUC.md` 9.3 + việc treo; người dùng trả lời (giữ 1, 2, 3, 7, 8, 11, 15, 16; sửa A_1 #4; #5 đổi sang m ở kết quả cuối; #6 không
  sửa web; #9 K theo block / ghi chú, mặc định 5,6, có khu sửa K; #12, #17 chữa cháy ngoài nhà chỉ một vài hạng mục theo QCVN 10:2025/BCA; #13 bỏ 20_ khỏi build;
  #14 mạch vòng chia ½). Hỏi thêm 2 điểm: #5 hệ số **1 MPa = 100 m**; #10 **giữ xiên, cho chọn góc** (tham số `TL_SD_GOC`, `TL_SD_HE_SO` đã có ⇒ không sửa mã).
- Ghi nguyên ý + cách làm vào `KE_HOACH_THUY_LUC.md` cuối 9.3; TIEN_DO mục ▶: đợt C (C1 #4 + #5, C2 QCVN 10 ngoài nhà, C3 K, C4 vòng ½ Q, C5 bỏ 20_ + tích hợp 9.2).
- Soát cho C5: phần tích hợp 20_ chưa commit (14/12) nằm ở `Lenh.cs`, `KhoiDongUi.cs`, `PackageContents.xml`, `build.bat`, `07_CAD/README.md`, `HUONG_DAN_SU_DUNG.md`;
  20_ và 19_ không trùng lệnh, không trùng thành viên `Lenh` (build cây chính có cả hai vẫn ổn về tên; chưa biên dịch thử cây chính).

## 2026-12-18 khuya (máy HP) — đợt C, task C1 (9.3 #4 + #5) XONG
- #4: `A_1` 0,001108 ⇒ 0,01108 (Bảng B.1 DN50; ghi chú mẫu "Tra bảng 14 TCVN 4513") ở `08_BANG_TINH/thuy_luc/vi_du/mat_bang_so_bo.json`, `so_lieu_nha_may_nhua.json`,
  Excel mẫu `MAU_THUY_LUC_7336.xlsx` (ô nhập I172 + khối phụ S228; ghi bằng `xuat()` của `09_SCRIPTS/xuat_thuy_luc_excel.py` ⇒ công thức giữ, bật tính lại khi mở),
  `04_BACKEND/shared/test/thuy_luc.test.ts` (PVT 0,2429 ⇒ 0,2457; lõi web không sửa), `Thu10_CaMau.cs`, ví dụ TT4 trong `10_THUY_LUC.md`.
- #5: `LoiTs.M_MPA` = `TriSoTl.M_MPA` (100) ⇒ chế độ tính nhanh cũng 1 MPa = 100 m; bước kiểm đường đặc tính bơm in H cả m và MPa (bước PB vốn đã in cả hai);
  lưu ý đầu thuyết minh / dải ghi chú trang tính nhanh / ghi chú chế độ bản vẽ đổi chữ (giữ nhắc web 101,972 ⇒ lệch ≈ 2 %).
- Ca vàng `Thu10_LoiTs` (80 số đổi, generator tsx cũ đã mất): PVT = 0,24571041656 chạy tsx trên lõi TS; PB_m / HMin150 / HMax0 / cột PB_m của C3 = số TS cũ × 100/101,972
  (script kiểm |mới − C#| < 1e-9 trước khi thay); ghi chú nguồn ở đầu phần sinh tự động. KE_HOACH_THUY_LUC dòng 89, 1223, 1235 cập nhật theo chốt.
- Test tổng (`%TEMP%\tt_test_tong_1812d`): `thu_tinh_toan` 1507 ca DAT; `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `npm test` 68/68; `chay_thu` đúng 6 LOI có sẵn;
  `kiem_lien_ket` (cây chính) 10 lỗi phiên khác. Commit `4687bb0` nhánh ⇒ `main` fast-forward.

## 2026-12-18 → 19 (máy HP) — đợt C, task C2 (9.3 #12 + #17: Q ngoài nhà theo QCVN 10:2025/BCA)
- Nguyên văn có sẵn trong repo (không cần FP): `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-nuoc-chua-chay.md` — 2.3.1 (đối tượng = Phụ lục C), 2.3.2 (miễn khi trụ /
  bến lấy nước trong 400 m đủ lưu lượng), Bảng C.1 (13 dòng + 3 chú thích); `qcvn10-2025-phu-luc-h.md` — H.1.3.3 (3 h; 2 h bậc I, II có khu vực D, E; 1 h khi Q đến
  15 l/s F1–F4 / 20 l/s F5), H.1.5.3 (bể bảo đảm đồng thời trụ ngoài nhà + các hệ thống khác).
- Mã (worktree `tinh-toan-pccc`, 8 file 19_): tham số `TL_NGOAI_DIEN` / `TS_NGOAI_DIEN` (Có / Không, mặc định Không). Chặn ngay chỗ đọc lưới: Không ⇒ Q ngoài = 0
  (tính nhanh NaN để `GhiRa` không xoá số người dùng nhập) + cảnh báo "KHÔNG cộng"; Có mà Q = 0 ⇒ cảnh báo 2.3.2; Có, Q ≤ 20 l/s, t > 1 h ⇒ cảnh báo H.1.3.3.
  Lõi giải (`GiaiMang`, `HongBom`, `LoiTs`) giữ nguyên công thức; thêm `TsSoLieu.CanhBaoVao` (LoiTs chép vào `kq.CanhBao`). #17: giữ `max(...) + Q_ng` (= cộng cả hai
  nhánh) vì H.1.5.3 đòi cấp đồng thời; tính nhanh tắt Sửa R4 giữ cách web (khớp ca vàng). Thuyết minh `TrinhBayTl/Ts` thêm căn cứ diện.
- Nút ? `10_THUY_LUC.md`: dòng TL/TS_NGOAI_DIEN, TL/TS_Q_NGOAI, TL_T_NGOAI (ngoại lệ), bước 11, trích dẫn `[C81]`–`[C85]` (script soát: 5/5 khớp nguyên văn).
  `KE_HOACH_THUY_LUC.md`: bảng tham số 3.9 + ghi "ĐÃ LÀM" dưới chốt #12/#17.
- Test (log `%TEMP%\tt_test_tong_1812e`): `thu_tinh_toan` TAT CA DAT 1516 ca (+9 ca P-TL / P-TS mới); `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT.
  Phiên 18/12 chết giữa `chay_thu` ⇒ 19/12: commit nhánh `868a0bd` (push), sổ sách `d9a17bd`; remote `main` có 2 commit báo cháy mới ⇒ merge ở cây chính
  (README `07_CAD` dở của phiên khác: lưu patch, trả file, merge, áp lại — không dùng stash chung) ⇒ `ddb6493`; worktree merge `main` ⇒ `b4d8719`; test trên kết quả merge
  (`%TEMP%\tt_test_tong_1912a`): `bien_dich_thu` OK, `chay_thu` đúng 6 LOI có sẵn, `thu_mcp` DAT (lần chạy trước merge có thêm 1 LOI thời gian `dung phong 15006 ms`
  sát ngưỡng 15 s của báo cháy, lần sau DAT); `kiem_lien_ket` 13 ⇒ 12 lỗi (sửa đường dẫn `thuy_luc.ts` trong skill này). `main` ff ⇒ `b4d8719`, push.

## 2026-12-19 (máy HP) — đợt C, task C3 (9.3 #9: K đầu phun theo block HOẶC ghi chú + khu sửa K) XONG
- Mã (worktree `tinh-toan-pccc`, sau khi fast-forward nhánh lên `origin/main` `7a8660c`): file THUẦN mới `10_THUY_LUC/cad/KGhiChu.cs` — `DocNhan` (nhãn: chữ bắt đầu
  bằng cụm K, đuôi ≤ 15 ký tự, một cụm), `DocTen` (tên block), `DocChung` (ghi chú có sprinkler / SPK / đầu phun), `DocNhap` (ô sửa K theo `TL_K_DV`), `Gan` (sau quét:
  mỗi nhãn ⇒ MỘT đầu gần nhất cùng tầng ≤ 1 m; nhãn thắng tên block; ghi chú chung chỉ khi một giá trị, nhiều giá trị ⇒ cảnh báo). Số nguyên trần < 8 ("K1", "K2" tên phòng)
  không là K. `QuetMangOng`: gom chữ K (ghi chú chung lấy cả ngoài khung tầng), thuộc tính tag khác có giá trị là nhãn K, `DauTho.Ten`. `PhienThuyLuc`: `KNhap` (giữ khi quét
  lại cùng bản vẽ), `SuaK` (NaN = trả K bản vẽ qua `KGoc`), `DaGhiK`, `DemNguonK` (dòng QUET thêm `k_*`). Lệnh MỚI `PCCC_TT_GHIK` (ghi XData `k` cho đầu đã sửa, không dấu
  nhắc ⇒ danh sách tích hợp 9.2 nay 8 lệnh). UI `TrangThuyLuc`: thẻ "Đầu phun (K)" (nhóm block / từng đầu, ô cam = K đoán / mặc định, nút "Ghi K đã sửa vào bản vẽ"),
  thẻ Số quét được thêm dòng nguồn K. `ThamSoTl`: cảnh báo "K lấy mặc định" chỉ khi còn đầu thiếu K; `DvKMa` / `DvKChu` công khai cho UI. Nút ? `10_THUY_LUC.md`:
  quy ước K 7 bậc + dòng `TL_SUA_K`.
- Ca thử: `Thu10_KGhiChu.cs` (đọc nhãn / tên / ghi chú / ô sửa, thứ tự nguồn khi gán), `Thu10_Phien` P-K (sửa, quét lại giữ, xoá trả, ghi ⇒ xdata, bản vẽ khác xoá);
  accoreconsole ca K (DText "K80" sát đầu, block tên "SPRINKLER K115", MText ghi chú chung ngoài vùng, chữ "K2" sát đầu không là K; ca phụ `SUAK` + `PCCC_TT_GHIK` + quét lại ⇒ k_xdata=1).
- Test (log `%TEMP%\tt_test_tong_1912b`): `thu_tinh_toan` TAT CA DAT **1565 ca** (+49); `thu_cad_tinh` TAT CA DAT (biên dịch Cad + UI OK, +6 ca K); `chay_thu` đúng 6 LOI có sẵn
  (báo cháy); `thu_mcp` TAT CA DAT; `kiem_lien_ket` cây chính 12 lỗi đều skill phiên khác (`tkpccc-chon-vung` 10, `tkpccc-hsnt` 2). Lần đầu có 6 cảnh báo `ma-vat-tu` mới do tên
  ví dụ `SPR_K80…` / `SPR_K115` trông như mã vật tư ⇒ đổi sang `SPRINKLER-K80…` / `SPRINKLER K115`.
- Không làm (chưa cần): MLeader / Leader chỉ vào đầu; tự khớp nhiều K ghi chú chung theo hướng đầu (lên / xuống / ngang). Không mở agent review (như C1, C2): review mốc
  `cad-review` để cuối đợt C.

## 2026-12-19 (máy HP) — đợt C, task C4 (9.3 #14: mạch vòng chia ½ Q cho MỌI cấu hình vòng) XONG
- Thiết kế (phiên chính): `KE_HOACH_THUY_LUC.md` mục **4.3b** — mỗi khối vòng mang nước quy về CUNG S (cây Steiner KMB nối các điểm vùng vào khối, trọng số L) + một
  ĐOẠN TƯƠNG ĐƯƠNG n → x, `a_tđ = max(A_1, A_2)/4` (hai nửa = hai đường rời nút x → S, Σa nhỏ nhất, luồng chi phí nhỏ nhất 2 đơn vị, ưu tiên không vào S tại đầu phun);
  x ∈ S (điểm cấp giữa vùng) ⇒ n = x, cụt hai phía, bỏ khe vòng xa nhất. Mạng thành cây ⇒ giải như CAY (GGA + kiểm chéo đặc tính đóng); đi trục dùng `HaiNua` cũ (họng giữ).
  Ứng viên n (cung chạm hai nửa ở 2 nút): ≤ 16 tổ hợp giải hết lấy PB lớn nhất, nhiều hơn lần lượt từng khối. `giai_mang` chỉ còn khi chọn "Giải mạng mọi trường hợp".
- Mã (agent general-purpose vai `cad-lap-trinh`, Opus high — agent `cad-lap-trinh` không nạp được khi phiên mở ở gốc repo; worktree, commit `9ca01ab`, ff vào `main`):
  `GiaiMang.cs` (`PhanDang` chỉ cay/b212/giai_mang-khi-LuonGiaiMang; `QuyKhoi`, `QuyVongDon` (vòng đơn giữ thứ tự vòng như bản cũ ⇒ số cũ chính xác), `QuyKhoiNhieu`;
  `GiaiCay` viết lại trên cây T, đoạn tương đương DoanGoc = −2−i; `DanhSo` nhận `lCha`; bỏ `RA`, `ChuanBi`, `Bv/xv/chuTrinh`), `MangOng.cs` (`KqDoan.KhoiVong`,
  `KetQuaMang.NutKhoi` {n, x, số đoạn, loại}), `ThamSoTl.cs` (`PP_VONG[0]` = "½ Q mỗi nửa cho mọi cấu hình vòng (B.2.12, quy ước [KBT:22] mở rộng)"), `TrinhBayTl.BuocVong`
  (mỗi khối một dòng; câu "QUY ƯỚC NGƯỜI DÙNG CHỐT 18/12 (#14)" cho khối nhiều vòng / x giữa vùng). Nút ? `10_THUY_LUC.md` bước 7 + dòng `TL_PP_VONG` + mục giới hạn (phiên chính).
- Ca thử: G9, G9c, G9d, G9f GIỮ đáp số cũ (không sửa số mong đợi); G9b (2 tầng, mỗi tầng một vòng + 2 ống đứng) ⇒ b212, khối 12 đoạn, A_1 = A_2 = 6,455331e-5 (mỗi nửa qua
  một ống đứng), P_x = 0,193660, PB = 0,209284, mỗi ống đứng Q_CT/2; G9e Hình B.1 C ⇒ b212 (khối 26 đoạn, 2 ứng viên n: PB 0,1733 / 0,1713, lấy 0,1733; vẫn ≤ bản cắt hàng);
  vùng hai phía ⇒ b212, n = x, PB = 0,124331; G9g MỚI (vùng tách ở khớp trên hai vòng đơn: đoạn tương đương trong GGA, max hai nửa = P_x GGA ≤ 1e-9, kiểm chéo ≤ 1e-9);
  G17 ca 0, 1 thực là cây (vẫn "cay") ⇒ thêm ca 3, 4 lưới thật không LuonGiaiMang ⇒ b212 < 5 s; `thu_cad_tinh` ca B3 giai_mang ⇒ b212. Số tay độc lập trong ca thử (1e-9).
- Test (log `%TEMP%\tt_test_tong_1912c` + báo cáo agent): `thu_tinh_toan` TAT CA DAT **1593 ca** (+28); `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT; `thu_mcp` TAT CA DAT;
  `chay_thu` đúng 6 LOI có sẵn (báo cháy); `kiem_lien_ket` 12 lỗi đều skill phiên khác (`tkpccc-chon-vung` 10, `tkpccc-hsnt` 2).
- Chưa có ca thử: nhánh > 16 tổ hợp; lần 2 tìm điểm vào (cho vào S tại đầu phun); tủ gắn trên hai nửa của khối nằm dưới E; JSON phiên chưa xuất `KhoiVong`/`NutKhoi`
  (UI chỉ đọc `CachGiai`); chưa thử bản vẽ thật. Review `cad-review` để cuối đợt C (sau C5).

## 2026-12-19 chiều (máy HP) — C5: bỏ 20_Tinh_PCCC khỏi build + tích hợp file chung 9.2 (`06ed59a`, `9a815a2`, `673630f`)
Người dùng: "chạy tiếp tính toán" ⇒ C5 theo chốt 18/12 tối #13 ("Bỏ khỏi build": 20_ không vào plugin, 19_ thay thế, trang "Tính PCCC" mở `PCCC_TINHTOAN`).
- Soát: diff chưa commit ở 10 file chung 07_CAD (sửa lần cuối 12/12 và 14/12, không phiên nào đụng từ đó) đều là tích hợp 20_; `BangTraCuu.cs`, `LenhBotChat.cs`, `LenhYoutube.cs`
  dùng lớp `CuaSoCad20` của 20_ (bỏ 20_ khỏi build thì không biên dịch được). Sao lưu `git diff` ra `07_CAD/20_Tinh_PCCC/00_QUAN_LY_DU_AN/tich_hop_20_chua_commit_1412.patch`
  (kiểm `git apply --check -R` OK) + bản sao 10 file `ban_sao_file_chung_1412/`, rồi trả 9 file về HEAD. `BangChinh.cs`: giữ trang "Tính PCCC" (hằng `TINH_PCCC`, nút 🧮 màu hồng),
  thay `TrangHubTinh20` bằng `BangTienIch(PhanHe.TINH_PCCC, ...)`; phần `GhimPalette` (không thuộc 20_) để nguyên ngoài commit (commit bằng blob `hash-object` + `update-index`).
- Mã: `DS_LENH` + `PackageContents.xml` 8 lệnh; `PhanHe.TINH_PCCC` 8 thẻ (nhóm 1 Tính toán: TINHTOAN, THUYLUC, SODOKG; nhóm 2 Sửa số liệu: TANG, GAN, GHIK, NGUON, VUNG);
  `build.bat` lọc `20_Tinh_PCCC` ở vòng gom + `xcopy` 19_ `01_TRI_THUC_TINH`, `03_DU_LIEU_TINH` vào `Contents\tinh_toan` (kiểm có `thuy_luc_7336.json`); glob biên dịch của `chay_thu`,
  `thu_mcp`, `thu_ban_quyen`, `bien_dich_thu` lọc 20_; `chay_thu.ps1` cuối gọi `thu_tinh_toan.ps1` + `thu_cad_tinh.ps1` (in dòng LOI, Kiem theo mã thoát); `kiem_lien_ket`
  phep8_9 loại `04_KIEM_THU_TINH`, `20_Tinh_PCCC` vào SKIP; `HUONG_DAN_SU_DUNG.md` 4.8; README 07_CAD "Tính PCCC = 19".
- Sự cố + sửa: `build.bat` trong worktree gọi `cai_dat.bat /lai` dù có chốt chặn ⇒ liên kết `ApplicationPlugins\TKPCCC*.bundle` của AutoCAD trỏ sang worktree. Nguyên nhân CÓ SẴN:
  `findstr /C:"\.claude\worktrees\"` — `findstr` coi `\` là ký tự thoát (cả trong /C:) nên không bao giờ khớp (cả `\Temp\`). Trả liên kết về cây chính (`cai_dat.bat /lai` ở cây
  chính), sửa thành `\\` (thử 4 đường dẫn bằng .bat tạm, build lại trong worktree: liên kết giữ nguyên).
- Test (log `%TEMP%\tt_test_tong_1912d`, worktree = `main` `06ed59a`): build OK 4 s; `chay_thu` 327 / 6 / 5 (6 LOI có sẵn của báo cháy, +2 dòng 19_: `thu_tinh_toan` 1593 ca DAT,
  `thu_cad_tinh` DAT); `thu_mcp` TAT CA DAT; `thu_gui` lần 1 LOI `cad_tt` đầu tiên (các gọi MCP sau DAT), chạy lại TAT CA DAT; `kiem_lien_ket` 12 lỗi (skill phiên khác), 31 cảnh báo
  (trước khi đưa 20_ vào SKIP: 62, 31 cái của 20_).
- Để lại cho người dùng: `GhimPalette` chưa commit; sửa cửa sổ modeless 3 file dùng `CuaSoCad20` (trong patch); thử tay trang "Tính PCCC". Việc kế: review cuối đợt C.

## 2026-12-21 — người dùng chốt 2 điểm để lại của C5
"1/ bỏ, 2/ gỡ": `GhimPalette` bỏ (`BangChinh.cs` cây chính trả về HEAD; bản cũ trong `07_CAD/20_Tinh_PCCC/00_QUAN_LY_DU_AN/ban_sao_file_chung_1412/`); sửa cửa sổ
modeless dùng `CuaSoCad20` ở 3 file gỡ hẳn (đã gỡ ở C5, không áp lại). Cây chính 07_CAD hết phần sửa dở của đợt 20_.

## 2026-12-21 — review cuối đợt C (C1–C5): 1 CHẶN, 11 NÊN SỬA ⇒ đợt D
- Test tổng trên `673630f` (worktree, log `%TEMP%\tt_test_tong_2112a`): build OK; `chay_thu` 327 DAT / đúng 6 LOI có sẵn / 5 bỏ qua (19_: 1593 ca DAT, `thu_cad_tinh` DAT);
  `thu_mcp` TAT CA DAT; liên kết ApplicationPlugins vẫn trỏ cây chính.
- Workflow `wf_52de9a14-ef4` (vai `cad-review`, `general-purpose` Opus effort max, chỉ đọc + chương trình thử trong %TEMP%): 4 góc song song C4 / C3 / C1+C2 / C5 rồi 1 kiểm chứng
  đối kháng. Góc C4 + kiểm chứng chạm 429 (reset 13:50) ⇒ 15:15 resume cùng run id: 3 góc lấy cache, chạy lại 2 agent.
- Kết quả: 31 phát hiện — 1 CHẶN (C4-1: tủ họng dưới đoạn tương đương nằm dưới E ⇒ IndexOutOfRange ở `GiaiMang.cs:1076`, chế độ mặc định; trước C4 ra số), 11 NÊN SỬA
  (C4-2 P_họng thiếu Q_tđ/2; C3-1..4 ô sửa K + ca thử; C12-1..3 cảnh báo Q ngoài chỉ ở Ghi chú, ngưỡng H.1.3.3 viết cứng, chú thích ngoại lệ sai; C5-1..3 `.gitignore`,
  DS_LENH NGUON, thẻ palette TANG / TL), 19 GHI CHÚ. Kiểm chứng: cả 12 CHẶN + NÊN SỬA ĐÚNG. Phần đúng đã xác nhận: A_1 = 0,01108 khớp Bảng B.1; M_MPA = 100 nhất quán;
  nguyên văn [C81]–[C85] đúng; 8 lệnh khai đủ, khớp `[CommandMethod]`; bộ lọc 20_ và chốt findstr đúng; vòng đơn giữ số; > 16 tổ hợp khớp vét cạn (2 mạng).
- Lưu: bảng ở `REVIEW_THUY_LUC.md` mục 4; JSON đủ ở `review_dot_c/review_dot_c.json`; nguồn chương trình thử `review_dot_c/rv_*`. Sửa ngay C5-1 (`.gitignore` thêm
  `07_CAD/TKPCCC.bundle/Contents/tinh_toan/`). TIEN_DO: việc kế đợt D (D1 CHẶN C4 ⇒ D2 C3 ⇒ D3 C1+C2 ⇒ D4 C5).

## 2026-12-22 (máy HP) — D1: tủ họng trong vùng sprinkler, tủ bất lợi, cột áp bơm hai đường, kết quả không theo cách vẽ (`5ca5dd2`, `776ea73`, `3f975ea`, `ed7f27d`, `b3348c9`, `ded44e5`, `415bebf`, `626d3c3`)
Người dùng: "chạy tiếp tính toán" ⇒ đợt D, việc D1 (C4-1 … C4-7 của review 21/12).
- **D1 (`5ca5dd2`)**: nút rẽ j = nút có nước sprinkler đầu tiên gặp khi đi từ tủ c* (mạng con, trục, hai nửa của mọi khối). j dưới E ⇒ QVT là lưu lượng lấy ra cố định tại j trong giải mạng; j trên
  nửa của khối dưới E ⇒ nút phụ lấy ra 2·QVT, x trả lại QVT; họng quyết định ⇒ dời đều áp vùng, giữ lưu lượng đầu. Hết IndexOutOfRange (C4-1), P_họng đủ phần sprinkler (C4-2), ca thử + KQ.json
  "khoi" (C4-3, C4-7), dòng phương án / cảnh báo / ApHong theo phương án được chọn (C4-4 … C4-6). GiaiLuoi: đầu đang đóng mở lại bằng K·√(H − H_đầu); dừng khi tới nền nhiễu số thực.
- **Kiểm chứng vòng 1** (`wf_c2209b80-34c`, 3 góc: thủy lực độc lập bằng Python / mã + báo cáo / test + tài liệu): C4-1 … C4-7 ĐÚNG; hai góc cùng tìm một lỗi CHẶN CÓ TỪ TRƯỚC (tủ bất lợi chọn theo
  R_c) + 12 NÊN SỬA + 16 GHI CHÚ.
- **D1b (`776ea73`)**: thử lấy nước ở từng tủ, PB và Qbom lớn nhất; cảnh báo của phương án bị loại không lẫn vào kết quả; K6, K14 sửa; đánh số nút, ống theo toạ độ (trước: xoá vẽ lại ống làm đổi PB ở 4,7 %
  mạng nhiều vòng, tới 5,8 lần). Bản đầu gom tủ theo nút nối để bớt lần giải là SAI (vòng chỉ có tủ) ⇒ bỏ, giải đủ từng tủ.
- **Kiểm chứng vòng 2** (`wf_c6295ead-6a1`, 2 góc trên `776ea73`, chạm hạn mức 5 giờ ⇒ lấy phát hiện từ bản ghi agent): 1 CHẶN có từ trước (họng riêng khác tầng chọn sai tủ: PB 0,2485 thay vì 0,4473 MPa),
  1 hồi quy của D1b (mất cảnh báo Bảng B.2), 6 NÊN SỬA, 3 GHI CHÚ, 10 dòng mã chưa có ca thử giữ.
- **D1c (`3f975ea`)**: sửa hết vòng 2. Cột áp bơm = max hai đường đi trọn tới bơm, mỗi đường 20 % của chính nó [KBT:41]; mỗi tủ một trường hợp, vùng riêng; họng riêng chọn tủ theo PB_VT; hoà nhau có dung sai
  1e-6 m rồi theo toạ độ; nhiều nguồn như nhau ⇒ cảnh báo; phương án (b) lỗi ⇒ lỗi chặn. Tự quét "tăng dần P lăng" lộ thêm một lỗi có từ trước mà mọi cách kiểm khác bỏ sót: vùng tự động có vòng hai vị trí
  nút n chỉ xét Q_yc ở một vị trí ⇒ P lăng 0,15 → 0,2 MPa làm số đầu 10 → 9, PB 0,5329 → 0,4379; nay xét mọi vị trí.
- **Kiểm chứng vòng 3** (`wf_510d80ac-17c`, 2 góc trên `3f975ea`): bộ tính độc lập viết riêng bằng Python khớp plugin ≤ 6e-11 ở hơn 8 000 lượt (cây, một vòng ½ Q, giải mạng, vùng tự động, nhiều tầng, họng chung và riêng); 22 phát hiện, 0 CHẶN. Sửa ở D1d, D1e, D1f,
trừ 3A-2 (mạch họng riêng có vòng, thiên an toàn) ⇒ D3 (từng dòng: `review_dot_d/d1_vong3.json`, trường `xu_ly`).
- **D1d (`ed7f27d`)**: nhiều tủ chậm gấp 9,6 (320 tủ: 1,2 → 11,6 s) ⇒ sắp nhãn vùng một lần, còn 4,5 s; > 4 khối hai vị trí nút n: leo hai lượt (theo đường đầu phun, theo đường họng), so với thử hết tổ hợp còn 1/150 mạng lệch
  (0,8 %; trước 4 mạng, tới 1,8 %); hoà nhau ở khối nhiều vòng lấy cung có tổng sức cản hai nửa gần nhau hơn; C07 làm tròn lệch biên; ngưỡng cân bằng khối lượng 1e-6; K6 cho họng riêng cùng bơm; cụm van ≤ 3 m là một chỗ.
- **D1e (`b3348c9`)**: hai chỗ im lặng có từ trước do bộ tính độc lập tìm ra: khai họng RIÊNG mà tủ vẽ trên ống sprinkler (PB thấp 7–18 %), tủ rời nguồn bị bỏ (ống hở 0,4 m ⇒ PB thấp 8,6 %) ⇒ CẢNH BÁO nêu tên tủ.
- **D1f (`ded44e5`)**: phần còn lại của vòng 3 và những gì phép thử LẬT GƯƠNG lộ ra: hoà nhau phân xử theo ống nhỏ hơn thay vì toạ độ; đầu xa như nhau tính từng đầu; tủ trên đoạn vòng khô đi đường ít sức cản
  nhất; họng riêng cùng bơm ống chung mang cả hai lưu lượng; đa giác bắt điểm; van báo động trước công tắc dòng chảy; > 4 khối vòng thêm lượt tìm Q_CT nhỏ nhất. Thử bỏ bớt đầu "đối xứng" cho nhanh là SAI
  (lệch 51 %) ⇒ bỏ, tính đủ. 118 đột biến: 21 cái lọt lần đầu ⇒ thêm 9 ca, siết 6 ca (lộ thêm 1 lỗi: báo cảnh báo DN của ống không dùng), nay 114 đỏ, 4 không đổi kết quả.
- **D1g (`415bebf`)**: phép thử CẮT KHÚC (vẽ liền so với chia nhiều khúc) lộ lỗi có từ trước: ống dài đều thì nhiều cách đi bằng hệt nhau, nhiễu số thực 1e-16 chọn thay, nên chia một ống thành hai khúc đổi PB ở
  494/3 708 lưới đều 3 × 3 (13 %, tới 6,7 %), 37/13 120 lưới ngẫu nhiên (tới 15 %), 1 % vòng đơn đều. Sửa ở bốn chỗ chọn (khe bỏ của vòng đơn, cung, hai nửa, chỗ nhánh tủ nối vào): so có dung sai, bằng nhau thì
  phân xử theo hai trục của chính mạng (`TrucHoa`). Bản đầu phân xử theo trục X, Y của bản vẽ: hết lỗi cắt khúc nhưng nhà lật gương lệch nhiều hơn (8 → 23 lượt trong 3 810, tới 28 %) ⇒ đổi sang trục của mạng, nay
  vùng đa giác lật gương 0 lượt lệch. 14 đột biến, 14 đỏ.
- Quét ngẫu nhiên trên mã cuối (`review_dot_d/quet/`, kiểu quét ở `REVIEW_THUY_LUC.md` mục 5): 0 lỗi nội bộ, 0 sai bất biến; nhiều tủ: PB = lớn nhất của từng tủ (13 752 mạng đa giác, 3 318 mạng vùng tự động);
  K14 41 832 tủ khớp cách tính khác; nhiều tầng 5 492 mạng; họng riêng 3 859 mạng; tăng dần P lăng 52 169 lượt không chỗ nhảy; vẽ lại / xoay / toạ độ VN2000 39 669 lần so không đổi; cắt khúc 69 514 lần so +
  103 796 lưới đều, vòng đều không đổi; lật gương 1 300 mạng × 3 kiểu: vùng đa giác, giải mạng không đổi; vùng tự động 1–2 đầu không đo được bước còn lệch (số đo ở `10_THUY_LUC.md`).
- Test tổng trên kết quả merge `main` (log `%TEMP%\tt_test_tong_2212d`): build OK; `thu_tinh_toan` **1827 ca** DAT; `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `chay_thu` đúng 5 LOI có sẵn của báo cháy.
  `thu_gui` không chạy (AutoCAD của người dùng đang mở).

## 2026-12-22 (máy HP) — D2: K đầu phun (`ac8b4ad`)
Tiếp đợt D, bảy phát hiện C3-1 … C3-7 của review 21/12.
- C3-1: bấm vào ô K rồi đi ra là K đoán / K XData thành "Sửa tay" ⇒ chỉ coi là sửa khi CHỮ khác chữ đang hiện (`KGhiChu.HienK`, `GiuK`); gõ lại đúng số KÈM đơn vị = xác nhận K đoán.
- C3-2, C3-3: ô sửa "K80" đọc thành 80 gpm (K lớn gấp 14–19 lần nhãn cùng chữ), đơn vị lạ nhận im lặng ⇒ `Bang7336.DocK` một chỗ cho ô sửa, `PCCC_TT_GAN`, thuộc tính, nhãn; đơn vị lạ ⇒ từ chối, báo lỗi.
  Bản vá đầu coi "TCVN" trên bản vẽ là đơn vị ("K=5.6 TCVN 6305" ⇒ K gấp 13 lần): tự bắt bằng ca thử, sửa trước khi commit.
- C3-4: thêm ca thử nhánh thuộc tính + `kNhan`; accoreconsole đọc giá trị K từng đầu, thuộc tính block và XData `PCCC_TT_GHIK` ghi.
- C3-5: khoảng cách nhãn – đầu đo từ mép hình bao chữ (đối chứng: tắt hộp chữ ⇒ 4 LOI trong accoreconsole). C3-6: chữ "K115 SPRINKLER" vừa là nhãn vừa là ghi chú chung, nhãn không gắn được đầu nào ⇒ báo.
- C3-7: nguồn K theo tới kết quả (`NutMang.NguonK`): K11 CẢNH BÁO kèm số đầu có K đoán, bước P1 ghi nguồn K của đầu chủ đạo.
- 52 đột biến: 51 đỏ, 1 không đổi kết quả. Test tổng (log `%TEMP%\tt_test_tong_2212e`): build OK; `thu_tinh_toan` **1910 ca** DAT; `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `chay_thu` 387 DAT,
  đúng 5 LOI có sẵn, 5 bỏ qua. Chưa làm: bấm thử thẻ Đầu phun (K) trên AutoCAD thật (việc treo 7.6).

## 2026-12-22 (máy HP) — D3: nước ngoài nhà (C12), K19 đối chiếu giải mạng, mạch họng riêng có vòng, GGA (`7fd2345`)
- C12: câu nhắc nước ngoài nhà nay là phép kiểm K18 + dòng trong bảng TỔNG (trước chỉ nằm ở Ghi chú cuối thuyết minh); đủ ngoại lệ H.1.3.3; ngưỡng đọc từ JSON. Viết K18 mới lộ: ống hút, ống góp sát bơm
  chưa mang Q ngoài nhà ⇒ vận tốc hút và tổn thất thấp hơn thật, sửa luôn.
- K19: số ½ Q luôn được so với giải mạng cùng vùng, cùng tủ. Đo trên vòng cỡ thật: DN100 cao hơn giữa 1,14 lần (tối đa 1,48); DN80 1,46 (2,83); DN65 1,86 (4,98: PB 0,854 so với 0,171 MPa) ⇒ ngưỡng 1,5 lần
  cảnh báo đúng vòng dài ống nhỏ và hệ lưới, không kêu ở vòng DN100.
- Mạch họng riêng có vòng: mỗi nửa ½ QVT (trước một đường mang cả QVT, cao hơn thật tới 2,23 lần). Chọn tủ theo giải mạng: theo ½ QVT thì tủ sát chỗ cấp của vòng lại nặng nhất.
- GGA: ống ngắn cỡ lớn mang lưu lượng nhỏ làm 100 vòng lặp không xong. Hạ dần gradient tối thiểu: ma trận suy biến ⇒ bỏ; tính tuyến tính dưới ngưỡng: 0 lưới không ra. Bản đầu đổi công thức đúng lúc vừa
  hội tụ làm sai số còn 6,7e-6 MPa: tự bắt bằng bộ quét, sửa bằng cờ `tuyen`. Mạng thường: kết quả y như cũ từng chữ số.
- Excel mẫu: tính lại bằng Excel thật trên bản sao rồi chỉ vá 6 giá trị lưu sẵn + 1 chuỗi căn cứ trong file gốc.
- Quét ngẫu nhiên trên mã cuối: P lăng tăng dần 52 130 lượt không chỗ nhảy; K14 41 832 tủ khớp; vẽ lại, cắt khúc, xoay, lật gương như mốc D1g; nhiều tầng: 2 369 mạng họng chung hoặc giải mạng bằng lớn nhất
  của từng tủ, 2 081 mạng họng riêng ½ Q có PB_VT đủ cho mọi tủ (bất biến của bộ quét sửa theo cách chọn tủ mới, `them.cs` `SoatTuRieng`).
- Test tổng trên kết quả merge `main` (log `%TEMP%\tt_test_tong_2212f`): build OK; `thu_tinh_toan` **1927 ca** DAT; `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `npm test` 68/68; `chay_thu` 387 DAT,
  đúng 5 LOI có sẵn, 5 bỏ qua. 51 đột biến: 48 đỏ, 3 không đổi kết quả.

## 2026-12-22 (máy HP) — D4: chữ trên palette, trợ giúp, tài liệu dùng (`0c41141`)
- C5-2 … C5-7 + phần sót của C12-5 (từng dòng: `REVIEW_THUY_LUC.md` mục 8). Không đổi phép tính, không đổi cách chạy lệnh.
- Bộ quét loạt báo lệch 107 + 159 lượt ở loại `nt`: không phải lỗi mã, bất biến cũ hết đúng sau D3. Thay bất biến, chạy lại 0 lệch (2 369 lưới chung / giải mạng, 2 081 lưới mạch họng riêng ½ Q).
- C5-3 chọn sửa chữ: bảng tầng nhập ở cửa sổ chưa gắn với bản vẽ nào trước lần quét đầu, lấy nó làm mặc định cho lệnh có thể áp khung tầng của bản vẽ khác.
- Test tổng (log `%TEMP%\tt_test_tong_2212g`): build OK; `thu_tinh_toan` 1927 ca DAT; `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `chay_thu` 387 DAT, đúng 5 LOI có sẵn, 5 bỏ qua. `thu_gui` lần 1 một LOI (lần gọi đếm qua MCP trả rỗng, chập chờn như hôm trước), chạy lại TAT CA DAT (28).

## 2026-12-23 (máy ADMIN) — 13/01 cột áp quạt hút khói: bảng tính Excel theo mẫu người dùng
- Người dùng giao: lập hạng mục tính cột áp trong hạng mục hút khói, bảng Excel giữ nguyên công thức và hình thức như file mẫu gửi kèm; plugin làm sau.
- Làm: `13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/BANG_TINH_COT_AP_QUAT.xlsx`, sửa thẳng XML của mẫu (thư viện `openpyxl` làm mất 6 ô chữ công thức). Khác mẫu 5 chỗ, ghi ở `README.md` cùng thư mục.
- Kiểm: 135 công thức trùng mẫu, Excel tính lại không lỗi, U44 = 495,08 Pa trùng số tính độc lập; đổi ô nhập thì kết quả đổi đúng; in A4 ra 2 trang (mẫu ở 66 % ra 4 trang; 59 % là mức lớn nhất còn vừa).
- Hai agent soát độc lập (so gói file với mẫu; tính lại và soát README): file không lệch mẫu ngoài 5 chỗ đã khai, README sửa theo 5 góp ý. Không chạy `chay_thu`, `thu_mcp` vì không sửa mã.
- Không sửa lỗi của mẫu (người dùng dặn giữ nguyên công thức): 8 chỗ cần chốt ghi ở `README.md` cùng thư mục.
- Cùng ngày, người dùng chọn "Sửa lỗi mẫu": sửa ngay trong bảng Excel (danh sách ở `README.md` cùng thư mục; bản y mẫu ở commit `19b394f`). Tổng 495,08 thành 499,30 Pa; thêm 3 dòng
  phụ kiện theo CT 30, số lượng để 0 chờ người dùng điền. Kiểm: 167 công thức không ô lỗi; so từng ô với bản trước chỉ khác chỗ định sửa; ba ca thử khớp số tính riêng; in vẫn 2 trang.
- Agent soát chỉ ra 5 bẫy nhập liệu làm thiếu cột áp mà không báo (G33 không theo G32, phụ kiện thiếu Co, đổi cỡ ống, chèn dòng dưới cùng, U49 là chữ); đã bịt và thử từng ca trong Excel.
- Cùng ngày, người dùng giao tính cột áp cho một tầng hầm thật theo bản vẽ PDF. Bóc tuyến hai lần độc lập (chiều dài trùng tới 0,01 m), tra hệ số phụ kiện có nguồn, tính ở lưu lượng bản vẽ 2 000 m³/h:
  203,8 Pa với ống xả tạm lấy 5 m, quạt 250 Pa đủ tới khi ống xả dài 25,3 m (10,8 m nếu có louver 30 Pa). Excel và số tính riêng trùng nhau; 175 công thức không ô lỗi; bốn ca đổi số đầu vào chạy đúng.
- Bản vẽ đó nhân lưu lượng khói H.2 với A/1600, cùng loại lỗi đã ghi ở `khao_sat/C2_khoi_thong_gio.md` mục 4.4: 19 316 còn 1 622 m³/h. Agent phản biện không bác được. Đã báo; người dùng chốt giữ 2 000 m³/h.

## 2026-12-23 (máy HP) — review cuối đợt D: 43 phát hiện, sửa hết ⇒ ĐỢT D XONG (`ae2626f` … `73f5d12`)
Một lượt review (3 góc Opus max: bộ giải; K + phiên + giao diện; căn cứ + chữ + Excel) + 1 kiểm chứng đối kháng: 43/43 ĐÚNG (2 CHẶN, 26 NÊN SỬA, 15 GHI CHÚ), thêm 2 do người kiểm chứng tìm. Bảng từng mã: `REVIEW_THUY_LUC.md` mục 9.
- **Bộ giải**: nhà đối xứng mà tải hai bên lệch thì xoay bản vẽ làm PB đổi (tới 34 % vòng đơn, 80 % khối nhiều vòng) ⇒ hai khe bằng hẳn nhau thì tính cả hai. Vùng tự động lấy dở một nhóm đầu ngang nhau thì xoay 180° đổi PB
  tới 74 % ⇒ tính mọi cách lấy. Bản sửa đầu dùng sáu cách xếp cố định: bộ quét còn bắt được 1 nhà trong 6 000 (hạt 870) ⇒ đổi sang vét theo TẬP đầu, vừa đủ vừa nhanh hơn (480 đầu + 120 tủ: 2,05 s còn 1,20 s).
- **K19** giải mạng ở mọi tủ chung mạch; mạch họng riêng có vòng so bằng số giải mạng của chính nó (trước đó so ½ QVT với ½ QVT nên luôn "đạt").
- **Mạch họng riêng vẽ hở ống** (người kiểm chứng tìm): phần rời tự lấy nguồn ở đầu hở, PB thấp 29,8 % mà không báo ⇒ cảnh báo kèm toạ độ.
- **Phiên**: "Lưu tên khác" từng làm mất mọi số nhập tay ⇒ nhận bản vẽ bằng dấu trong `Document.UserData`. DN sửa tay nay giữ khi quét lại. Ô đỏ chặn nút Tính thay vì lặng lẽ tính bằng số cũ.
- **K đầu phun**: một chữ đọc ra một số ở mọi nơi; chặn ngoài 1…30 l/(s·MPa^0,5) (nhầm đơn vị); nhãn MText đo theo chữ thật; gán K không biến tủ họng thành đầu phun.
- **Chữ, căn cứ**: 15 chỗ của nhóm C; mẫu Excel 6 ô còn dẫn QCVN 06:2021 hoặc nhầm bảng (chỉ sửa chữ, 8 926 ô khác nguyên).
- Thử mới: `thu_trang.ps1` dựng trang "Tính PCCC" thật ngoài AutoCAD trên desktop ẩn (57 ca, 18 s); `thu_cad_tinh.ps1` tự dừng `accoreconsole` khi `taskhostw` vượt 1 500 luồng (phiên báo cháy 23/12: hết kịch bản mà còn dấu
  nhắc thì kêu bíp vô hạn, sập máy); bộ quét cuối gom một lệnh `review_dot_d/quet/quet_het.sh`.
- Test tổng (log `%TEMP%\tt_test_tong_1223`): build OK; `chay_thu` 387 DAT, đúng 5 LOI có sẵn, 5 bỏ qua (trong đó `thu_tinh_toan` 2077 ca, `thu_cad_tinh` DAT); `thu_mcp` DAT; `thu_trang` 57 ca DAT; `npm test` 68 DAT; `pytest` 54 DAT, 1 LOI có sẵn (bộ soát liên kết). Bộ quét 63 bộ: 0 đổi, 0 sai bất biến, 3 phút 20 giây.
- Sau test tổng: `chay_thu.ps1` gọi thêm `thu_trang.ps1`. Lần chạy đầu lúc máy bận ra 3 LOI giả (đọc hộp thoại trước khi nó có chữ) ⇒ sửa bộ thử, 8 lần chạy cùng lúc với bộ quét đều đạt.
- CHƯA làm: `thu_gui` và build lại DLL ở cây chính (AutoCAD đang mở bản vẽ của người dùng).

## 2026-12-23 tối (máy HP) — phép tính 16 ắc quy báo cháy XONG, sửa khung chung, ĐÓNG GÓI PLUGIN cho người dùng thử rồi NGƯNG
- Người dùng: "chạy tiếp. xong hết thì đóng thành plugin nha", rồi "chạy xong là chạy xong tính toán thuỷ lực là ngưng rồi đóng plugin cho tôi test trước nha" ⇒ không làm phép tính 18 trở đi.
- **Phép tính 16** (`c55f15c` … `309f04a`): quét thiết bị của một tủ, dung lượng ắc quy C20, dòng nạp, dòng nguồn chính theo TCVN 7568-14:2025 5.13 + Phụ lục C; trang nhập trong cửa sổ tính toán, hai bảng trên bản vẽ, thuyết minh HTML. Sơ đồ nguyên lý (`so_do`) dùng chung hàm C20, dòng nạp.
- Review: hai góc Opus max (công thức + nguồn + chữ: 21 phát hiện; phiên + trang + bản vẽ: 25), kiểm chứng đối kháng dở vì chạm hạn mức 5 giờ (phần đã xong xác nhận gần hết góc thứ nhất). Sửa hết, để lại 4 chỗ nhỏ (ghi ở `TIEN_DO.md`).
  Nặng nhất: ô "12V 7Ah" đọc thành 12 và kết luận ĐẠT; quét lại lúc đang gõ dở thì lưới cũ ghi đè số vừa quét; dòng "Kết luận" nền xanh khi KHÔNG ĐẠT; hai tủ trong một bản vẽ dùng chung số.
- **Sửa ở khung chung, có lợi cho cả thủy lực**: ô số chỉ nhận đúng MỘT số (`SoVn.DocO`: "2x7", "35 40", "12V 7Ah" là ô đỏ, chặn Tính); con trỏ không còn nhảy sang bảng kết quả sau mỗi ô; bảng trên bản vẽ tô bằng màu thật vì màu ACI in qua
  `monochrome.ctb` ra thanh đen che hết chữ (hầu hết dòng bảng NÚT, ĐOẠN của thủy lực); lề ô theo cỡ chữ (trước là 1,5 đơn vị cố định: bản vẽ mm chữ dính vạch, "8,94" nhìn như "3,94"; bản vẽ mét ô phình ra).
- Kiểm: 86 đột biến, chỉ 2 không bắt được vì không đổi kết quả; `thu_cad_tinh` chạy 12 lượt theo ba nhóm cùng lúc (18 giây thay 38); in thử bảng bằng `monochrome.ctb` và xem ảnh.
- Ghép `origin/main` (máy ADMIN: plugin tự chọn cách nhận vùng, ô dấu X) không xung đột. Bộ canh mới `canh_may.ps1` tắt mọi accoreconsole trên máy này vì RAM trống 0,9–1,3 GB dưới mức 1,2 GB ⇒ thêm biến `TKPCCC_RAM_MIN` (mặc định vẫn 1,2; hai canh số luồng và "Invalid point." giữ nguyên).
- Test tổng trên mã đóng gói (log `%TEMP%\tt_test_tong_dong_goi`): build OK; `chay_thu` 475 DAT, 6 LOI đều ở phần nhận vùng báo cháy (danh sách ở `TIEN_DO.md`), trong đó `thu_tinh_toan` 2291 ca, `thu_cad_tinh`, `thu_trang` DAT; `thu_mcp` TAT CA DAT; `npm test` 68 DAT; `pytest` 54 DAT, 1 LOI có sẵn (bộ soát liên kết, tài liệu phiên khác).
- **Đóng gói**: `07_CAD\build.bat` ở cây chính khi AutoCAD đang mở (DLL cũ đang bị giữ được đổi tên). `scripts/thu_goi.ps1` (mới) GOI DAT: DLL mới hơn mọi file mã, dữ liệu trong gói y như repo, 101 ca accoreconsole chạy trên chính DLL của gói. Chép gói ra ngoài repo, bỏ mọi biến môi trường: ca MAU ra Q 155,5224 l/s, P 0,444462 MPa đúng đáp số, có thuyết minh và sơ đồ 3 bảng.
  Đủ 53 lệnh của mã nguồn. So với bản đang cài ở máy HP (16/12) chỉ mất nhóm lệnh của `20_Tinh_PCCC` (`PCCC_TT20*`, `PCCC_GAN_CAO_DO`, `PCCC_XOA_TAG_CAO_DO`): người dùng chốt bỏ khỏi plugin 18/12 (9.3 #13). Đây là bản đầu tiên cài ở máy HP có cửa sổ Tính toán của `19_`.
- CHƯA làm: `thu_gui` (AutoCAD của người dùng đang mở); soát độc lập lần hai phần mã 16 sửa theo review.

## 2026-12-24 (máy ADMIN) — ghép bản mới nhất, làm tiếp thủy lực sau đợt D
Người dùng: lấy mã thủy lực ở `D:\1_DriveHQP\My Drive\1_TKPCCC` sang cây `1.PHÒNG THIẾT KẾ\1_Claude\1_TKPCCC`, làm tiếp phần dở bằng nhiều agent, không gây lag máy; rà CLAUDE.md và skill theo bài Opus 5.6.
- So hai cây: cây cũ và GitHub có đợt D (`7fd2345`, `0c41141`, `73f5d12`) và phép tính 16; cây mới trên đĩa dừng ở C4. Mã mới nhất là `origin/tinh-toan-pccc` (`a8416f6`).
- Ghép `main` vào nhánh đó trong worktree ở ổ C, một chỗ xung đột (`19_TINH_TOAN_PCCC/CLAUDE.md`, lấy câu của `main`). Ba bộ thử nhẹ đạt, `thu_tinh_toan` 2747 ca.
- Mở workflow `wf_279904ae-d61` (viết phần dở, soát mã 24/12, rà luật). Kết quả ghi ở mục kế khi xong.
- Workflow xong (15 agent): nối đủ năm trường còn dở (`d3d79a6`, `2268aa4`, gộp `a644a82`), sửa thêm một lỗi có sẵn (khe hai nhánh đúng 6 m cho PB khác nhau khi xoay bản vẽ). Ba bộ thử nhẹ đạt, 2886 ca.
- Soát mã 24/12: 49 phát hiện được xác nhận, ghi ở `review_dot_e/`, để đợt sửa kế. Rà luật: 84 đề xuất, 12 bị bác bỏ, đã lập báo cáo cho người dùng.
- 12:05 gộp phần sửa 49 phát hiện (15 agent, năm worktree, không xung đột): 3277 ca. 12:15 ca `aqm` của `thu_cad_tinh` đỏ vì ca thử cũ (bảng nộp nền trắng từ `436a902`), đã sửa ca thử.
- 13:00 xong bốn món nợ giữa các nhóm (ký hiệu ống đứng do đoán, so cỡ theo mũi chỉ, đọc chữ ở đầu mũi, cỡ lan sang nhánh cuối) và a_d khi phòng so le. Soát cuối ba góc: 32 phát hiện, bác bỏ 1; soát phần nợ: 12. Còn 43 điểm phải sửa, lưu ở `review_dot_e/soat_cuoi.json`.
- Ghi K20–K23 vào `KE_HOACH_THUY_LUC.md` 4.6, 4.9 và `02_LUAT_TINH/LUAT.md`.
- 13:27–14:24 sửa đủ 43 điểm (workflow `wf_753bff6b-cde`, 5 agent sửa, 2 agent soát). Gộp: hai chỗ nối tay giữa nhóm nguồn và nhóm DN trong `DungDoThi.cs` (`Chay`, `ThanNhanh` bốn tham số). Lượt soát nêu 12 điểm (5 CHẶN): sửa 8, ghi nợ 4, lưu `review_dot_e/soat_sua_43.json`.
- Lỗi chỉ lộ khi ghép: nét người dùng chọn "bỏ" (viền của chính ống) giành chữ DN của ống. Mỗi nhóm thử riêng đều đạt, bản ghép 3554 ca cũng đạt; người soát dựng ca đi hết đường mới thấy.
- 14:31 gộp `origin/main` (`f21231a`, mã nhận vùng mới). Test tổng 14:35–14:49: sửa `thu_cad_tinh.ps1` (DLL thử ở `%TEMP%` không nạp được trên máy ADMIN, nay dùng `C:\TKPCCC_THU` như `chay_thu`) và rút phần đầu `TU_VUNG.md` dưới 1900 ký tự.
- 15:05 người dùng cho phép ghép. Lưu 10 file `07_CAD` sửa dở từ 14/12 thành patch trong `07_CAD/20_Tinh_PCCC/00_QUAN_LY_DU_AN/` (áp thử vào HEAD: mười file khớp mã băm), trả về HEAD, ghép fast-forward `main` tới `c393fb8`, đẩy GitHub.
- Dựng lại ba plugin, MCP, Hub, KeyGen từ `c393fb8` rồi thay vào gói (trước đó gói còn kèm mã `20_`). `thu_goi.ps1` GOI DAT. Sửa `thu_goi.ps1` (thư mục thử `C:\TKPCCC_THU`), thêm biến `TKPCCC_SONG` cho `thu_cad_tinh.ps1`: máy ADMIN đặt 1 để mỗi lúc chỉ một accoreconsole.
- Gỡ chín worktree tạm và sáu nhánh `tl-*`, `ra-luat` đã gộp.
- 15:20 người dùng chốt K22, K23: bơm, bể đã chọn nhỏ hơn số tính thì KHÔNG ĐẠT (trước đó CẢNH BÁO). Sửa mã, ca thử, `LUAT.md`, `KE_HOACH_THUY_LUC.md` 4.9, nút ? (`83efd73`), dựng lại gói plugin.
- 15:42 người dùng chốt K21: hết giới hạn số vùng thì chỉ CẢNH BÁO, vì đầu xa nhất và đầu cao nhất luôn đã tính. Thêm `KetQuaMang.VungLoi`: có vùng tính lỗi thì vẫn KHÔNG ĐẠT (`7cd354e`). `chay_thu` 682 đạt, đúng 4 LOI có sẵn; `thu_mcp` đạt; dựng lại gói plugin.

## 2026-12-24 (máy ADMIN) — giao phép tính 13 hút khói
- Người dùng bỏ qua phần còn dở của ca tính thử 23/12 (ống xả, catalogue) và giao làm phép tính 13 trong plugin: từ mặt bằng ra Q, H, cỡ ống tham khảo, bảng cột áp như file Excel đã làm; chạy nhiều agent, tránh lag máy.
- Lập `KE_HOACH_HUT_KHOI.md` từ những gì đã làm ngày 23/12: công thức, hệ số, số đối chứng, luật chống lag, cách chia agent. Chưa viết mã. Ngữ cảnh phiên cũ gần 80 % nên chuyển phiên nhánh.
- Tối 24/12, phiên nhánh làm xong bản bấm tay và ghép `main` (`53af2d6`): khảo sát 4 agent, thiết kế, 5 agent viết mã ở 5 worktree, 3 người soát + 1 phản biện (33 phát hiện, 8 bị bác), 3 agent sửa; phiên chính giữ accoreconsole, mỗi lúc một tiến trình.
- Người dùng bảo lấy hồ sơ của một công trình thật ra tập dợt luôn. Chạy lại công trình đã duyệt lộ năm lỗi mà ca tự dựng và người soát không thấy: hành lang vòng ra hai vùng nên Q cộng đôi; tên vùng lấy chữ chú thích; ống xả lấy cỡ của ô gõ thay vì cỡ trục; thiếu chỗ cộng khí rò; vùng dài hẹp để loại "phòng" mà không nhắc. Đã sửa cả năm, soát thêm một lượt (1 lỗi chặn, 3 nên sửa).
- Bài học: lần đầu tập dợt lấy hồ sơ đã duyệt có bảng tính để so từng số. Dòng nhắc `[TKPCCC]` không nằm trong kết quả của hàm `Chay` ở `thu_cad_tinh.ps1` (chỉ giữ `[TKPCCC_TT]`, `[THU]`), ca soát câu nhắc phải đọc file `.out.txt`. `main` nhích khi đang thử thì trộn lại rồi thử lại nếu phần đổi có mã dùng chung.
- Người dùng giao tiếp: tự động tối đa từ vùng, ống và phụ kiện là block động thay được, AI chỉ điều khiển plugin. Giao phiên `hk-tu-dong`.

## 2026-12-24 (21:03–21:30) — hút khói tự động: block động khả thi, chốt kế hoạch
- Tạo block động bằng kịch bản trong AutoCAD thật được ngay (khoảng 20 giây cho 9 block); đường lùi viết DXF không cần tới. Nhánh `hut-khoi-2` = `026c55f`, skill `tkpccc-block-dong`.
- Kế hoạch đủ chữ ký hàm: `KE_HOACH_HUT_KHOI_TU_DONG.md`. Chuyển phiên vì ngữ cảnh đạt 80 %.

## 2026-12-24 (19:00–23:00, máy ADMIN) — sơ đồ chữa cháy vẽ theo bản mẫu người dùng đã duyệt
- Người dùng giao ba ý: sơ đồ và ký hiệu giống bản mẫu (xưởng có kiểu theo kèo và kiểu giật cấp); ống mang cao độ ẩn, có block và layer mẫu kèm nút thay; tự động tối đa, AI chỉ gọi lệnh. Cho dùng nhiều agent, không để tràn RAM, CPU.
- Làm: đo bản mẫu (bố cục, góc chiếu, cỡ chữ, 31 ký hiệu, layer), bốn nhánh viết mã song song (`sd-n1` mẫu block + layer, `sd-n2` cao độ + mái, `sd-n3` sơ đồ không gian, `sd-n4` sơ đồ bơm), rồi lệnh một bước `PCCC_TT_SDNL` / spec `so_do_chua_chay`.
- Hai tờ của một tầng (tờ sprinkler, tờ họng nước) khoanh lệch nhau thì máy tự dời cho trùng khi ít nhất ba đầu ống không thẳng hàng khớp nhau; tờ nào người dùng đặt gốc riêng thì tin gốc đó và chỉ báo độ lệch.
- Soát hai lượt: lượt đầu ba người soát và ba người phản biện (33 phát hiện, 29 đúng, ba agent sửa trong ba worktree); lượt sau hai người soát phần vừa sửa (15 phát hiện, không có lỗi chặn, đã sửa hết). Không còn phát hiện nào bỏ ngỏ.
- Bài học: ảnh dựng từ DXF không cho thấy bảng và bề nét thật, phải in bằng máy in của AutoCAD rồi so cạnh tờ mẫu. File `MAU_SO_DO.dwg` sinh từ bản cũ che mất hình mới sửa ⇒ bản thử dùng thư mục mẫu riêng (`TKPCCC_MAU_SD`), plugin thì tự đổi theo hình gốc mới cho ký hiệu chưa ai sửa.
  AutoCAD còn giữ file mẫu thì giờ ghi của file không đổi ⇒ so nội dung, không so giờ ghi.

## 2026-12-25 (08:45–09:30, máy ADMIN) — đợt A của ba phép tính 14, 17, 18: lõi + đối chứng độc lập
- Mỗi lõi do một agent viết, một agent khác viết bộ đối chứng Python từ nguyên văn mà không xem lõi, agent thứ ba so và phân xử. Bộ đối chứng bắt được lỗi thật ở lõi: làm tròn rồi mới so (1,29995 m/s thành 1,30 ĐẠT; 6,0003 thành 6,00), điểm tính không chạm hai đầu hành lang nên nhỏ nhất cao hơn 7 – 9 %,
  khoang đệm cấp nhiều tầng tính thiếu, bảng cường độ cụt góc không báo, hai phòng trùng tên. Danh sách chờ người dùng chốt: `KE_HOACH_3_PHEP_TINH.md` mục 8.
- Đổi mã loa của lõi 18 theo danh mục (`BC_LOA_TRAN`, `BC_LOA_HOP`, `BC_LOA_NEN`); bỏ hai loa đã ngừng sản xuất. `thu_trang.ps1` nhận `-Phan <trang>`, tự gom mọi file `ui`.

## 2026-12-25 (04:35–04:50, máy ADMIN) — giao ba phép tính mới 14, 17, 18: khảo sát, chốt thiết kế
- Người dùng giao: bù khí – tăng áp (buồng thang, buồng đệm thang máy), độ rọi exit / đèn sự cố, cường độ âm thanh thiết bị báo cháy và loa PCCC. Gửi thêm một hồ sơ CAD tham khảo tính tăng áp.
- Người dùng cho phép mở AutoCAD thật, tự bấm OK / Yes khi hiện hộp thoại.
- Soạn `KE_HOACH_3_PHEP_TINH.md`. Bù khí đặt ở phép tính 14, không ở 13 (13 chưa tính bù khí và đang có phiên khác sửa). Mã âm thanh, exit trong `07_CAD/20_Tinh_PCCC` chỉ tham khảo công thức; tìm thấy hai chỗ nó lệch nguyên văn (ghi ở mục 1 kế hoạch).
- Đang chạy: agent bóc hồ sơ CAD mẫu ra `12_KET_QUA/TANG_AP_MAU/BOC_TACH.md`.
- 04:50 người dùng dặn: chạy nhiều agent nhất có thể, không để máy treo, màn hình xanh, tràn RAM, tràn CPU. Dựng cổng `C:\TKPCCC_THU\canh\Cong.exe` (hàng đợi, trần RAM mỗi việc, ưu tiên thấp, 8 / 12 luồng, tự tắt khi RAM cạn).
- 05:00 – 08:40 đứt mạng. 08:45 chạy lại mười một agent theo nhánh độc lập (bảng ở `TIEN_DO.md`).
- Trong hồ sơ mẫu có bảng tính tăng áp nhúng: lấy làm cách tính mặc định của phép tính 14, giữ cách theo chữ QCVN 06 D.11 để so. Hai điểm bảng mẫu lệch nguồn đã ghi ở mục 3 kế hoạch.

## 2026-12-24 (21:30–09:22, máy ADMIN) — hút khói tự động từ vùng + block thay được
- Khảo sát ba góc (vùng, block và spec, luật D.2 / D.3), chốt thiết kế, commit gốc kiểu dữ liệu, ba agent viết mã ở ba worktree (`hut-khoi-2`): lõi, block + vẽ, lệnh + trang + spec. Demo đầu trên mặt bằng thật hai tầng gửi người dùng ngay khi có hình.
- Soát ba góc (luật, hình học, lượt chạy), ba agent sửa, rồi một lượt soát phần vừa sửa. Lỗi nặng tìm ra: số cỡ kéo tay rơi sang đoạn kề khi ống ngắn; gộp hành lang vòng ra kết quả khác nhau theo thứ tự; copy mặt bằng rồi quét bản sao làm mất hệ của bản gốc; Esc giữa lượt để lại nửa hệ. Lượt soát cuối: phòng đổi tên làm đuôi tên hệ đổi, máy coi hệ cũ là thừa và xoá cả hệ người dùng đã kéo sửa.
- Hai lỗi chỉ lộ khi chạy trong AutoCAD: hành lang nối nhau qua ô mở không cửa ra hai vùng, Q cộng hai lần (bộ nhận vùng bắc cầu ô tới 3 m như ô cửa); câu báo "có tên mà không nhận ra vùng" không bao giờ hiện, vì `RaiTheoCach` trả kết quả ở BẢN SAO tham số.
- Bài học: accoreconsole nuốt phần log sau một dòng JSON dài, nên ca có JSON dài phải chạy bằng `PCCC_SPEC` rồi đọc file kết quả. Ca thử dựng hình qua bộ nhận vùng thì phải biết bộ đó bắc cầu ô mở; muốn thử riêng hàm gộp thì gọi thẳng hàm.
- Quạt đè cửa thoát nạn, cửa sổ: hai lượt xem ảnh trước khi gửi đều không thấy, vì xem ở cỡ cả mặt bằng. Từ nay in riêng ảnh phóng to từng chỗ quạt rồi mới gửi. Trừ từng loại ô mở không đủ (cửa mà nét tường vẽ suốt qua ô thì bộ nhận vùng không coi là ô mở;
  khung cửa sổ vẽ kín thì bộ đó coi là dải tường), nên đổi sang kiểm thẳng "sau ranh có phải tường đặc không". Soát độc lập hai góc chạy lại các hàm ngoài AutoCAD, tìm ra đúng lỗi cửa sổ cùng lúc với bản vẽ thật. Ca `hk38` được thử trên bốn bản cố ý bỏ từng luật, bản nào cũng đỏ.
- Quạt đè cột: hai người soát độc lập bộ demo cùng thấy, tôi thì đã thấy trên ảnh mà coi là nhỏ. Mảng tường trống chỉ 0,75 m, ống rộng 850. Bảng có câu nhắc "xoay ống đứng" nhưng hình vẫn vẽ sai: câu nhắc không thay được hình đúng.
  Nay máy tự vẽ quạt quay đứng, có côn chuyển. Lưu ý của máy vào cả thuyết minh HTML và Excel, trước chỉ có ở bảng tổng hợp. Van lùi về đoạn trước khi đoạn vào quạt không đủ chỗ. Mặt bằng có nhãn quạt (tên hệ, Q, H).
- Lượt soát cuối (ba người soát, ba người bác bỏ) nhận bộ file demo nhưng tìm ra một lỗi chỉ lộ khi người dùng thao tác tiếp: kéo quạt lệch khỏi mép tường vài cm rồi chạy lại thì máy không kiểm cột, không nhắc, vì phép so "nằm trên mảng tường" chỉ cho lệch 10 mm dọc tổng hai khoảng cách. Nay dùng hình chiếu, cho lệch ngang 0,5 m.
  Cùng đợt: lưu ý của lượt tự động không còn mất khi bấm Đề xuất tuyến, Quét lại tuyến, Vẽ kết quả; lệnh lỗi hiện ngay đầu trang; bảng tổng hợp in H làm tròn lên. Bài học: bộ file gửi đúng chưa đủ, phải soát cả bước kế người dùng sẽ làm trên đó.
- Soát riêng phần sửa đó (hai người soát, hai người bác bỏ): không còn lỗi làm sai số tính; 27 phát hiện, phần lớn là câu nhắc sai lúc, mất hoặc chỉ sai nút. Đã sửa 20 chỗ, đáng kể nhất: tên file bản vẽ trước không còn lọt vào hồ sơ bản vẽ sau;
  bấm Quét lại tuyến + Enter ở bản vẽ khác có hệ trùng tên không còn xoá số của bản vẽ kia; đổi ô Tên hệ rồi chạy tự động vẫn giữ số đã gõ; trả lời Không ở Đề xuất tuyến không mất lưu ý; cỡ ống đổi sau lần vẽ thì có câu nhắc vẽ lại.
- Soát lại chính đợt sửa 20 chỗ (hai người soát, một người bác bỏ): 6 lỗi, một lỗi làm sai số do đợt sửa đó sinh ra. Gõ ô Tên hệ sang hệ khác, bấm một nút, rồi chọn lại hệ cũ thì tuyến hệ kia nằm chung với vùng hệ cũ, ra cột áp sai mà không báo.
  Sửa ở gốc: tuyến ghi tên hệ lúc đọc bản vẽ, khác hệ của vùng thì không tính, chỉ nút phải bấm. Bài học: đợt sửa nhiều câu nhắc cũng phải soát lại; dữ liệu đọc từ bản vẽ phải mang theo nó thuộc về đâu, đừng suy từ ô người dùng gõ được.
- Soát riêng phần sửa ở gốc đó: không còn lỗi chặn, ba chỗ câu nhắc sai lúc hoặc chỉ sai nút, đã sửa. Trả lời Không ở Đề xuất tuyến nay đọc lại và vẽ lại y như Quét lại tuyến.
- AutoCAD sập ngẫu nhiên: lượt thử tổng chết một lần giữa lệnh Tự động từ vùng, chạy lại thì đạt. Không coi là chập chờn mà ép cho lộ: một luồng nền bắt .NET dọn bộ nhớ liên tục trong lúc chạy ca thử. Gốc là bộ tham số block động, `IdMapping`, `ObjectIdCollection` tạo ra mà không trả ngay, .NET huỷ chúng ở luồng khác khi AutoCAD đang làm việc.
  Đã sửa trong phép tính 13 và DLL thử; ca `hk` từ nay luôn chạy kèm luồng ép đó, và bộ thử báo thẳng khi accoreconsole sập. Bài học: kết quả đỏ một lần rồi xanh lại vẫn là lỗi, phải tìm gốc trước khi giao.
- Thao tác trên AutoCAD 2021 thật bằng gói cuối (nút trên trang, toạ độ gõ, phím gửi vào khung vẽ): tự động hai tầng 40 giây lần đầu, 2–9 giây các lần sau; kéo ống chính 850 lên 1000 rồi Quét lại tuyến thì cột áp 666,3 xuống 597,3 Pa; thay block miệng, trả về mẫu; dời quạt; mở Thuyết minh, Excel.
  Thấy thêm một chỗ im lặng: đã sửa ống rồi kéo quạt tới 1 m thì máy vẫn coi là nối mà không nói, nay có lưu ý ghi khoảng hở. Esc giữa lượt bằng phím thật chưa thử: hàm `UserBreak` của AutoCAD không thấy phím gửi ngầm.
- Bài học: mở AutoCAD thật cùng lúc chạy thử tổng thì hết bộ nhớ, bộ canh máy tắt accoreconsole của cả phiên khác. Hai việc đó phải chạy lần lượt.
- Kiểm: lõi phép tính 13: 1.026 ca; `chay_thu` 843 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER), trong đó nhóm `hk` 117 ca (mọi ca chạy kèm luồng ép dọn bộ nhớ); `thu_mcp` 17 DAT; `thu_gui` (AutoCAD thật có giao diện) và trang giao diện đạt hết; web 68 đạt; Python 50 đạt, 5 hỏng cũ (hai bộ này chạy ở `10aab82`, từ đó chỉ đổi C# của phép tính 10, 13); liên kết 4 lỗi cũ. Đã xem ảnh in, thuyết minh, mở Excel bằng Excel thật (0 ô lỗi).

## 2026-12-25 (09:27–10:15, máy ADMIN) — đợt B, gộp nhánh, sửa nền và nhận vùng của ba phép tính 14, 17, 18
- Đợt B: ba agent viết phần quét, vẽ, lệnh, trang nhập (14, 17, 18), mỗi phần có nhóm thử riêng `ta`, `dr`, `at`. Gộp cả ba vào nhánh `tinh-tong`; xung đột chỉ ở hai file thử, gộp thiếu một dấu ngoặc làm hỏng biên dịch, chạy lại đã bắt được.
- Nền mô phỏng qua một lượt soát: tám lỗi, đều tái hiện được trước khi sửa. Nặng nhất: buồng thang giữa sảnh bị tính là sàn; thiết bị vẽ sát tường, sát cột có điểm tính nằm trong tường nên ra 0; phòng có tên mà không thành vùng thì không nhắc.
- Nhận vùng: polyline tuyến thoát nạn, dây, ống vẽ rời trên nền kiến trúc nằm trong một block bị coi là tường, làm mất hành lang. Sửa bằng `LocNetMp.cs`. `mb_den` 17 thành 36 vùng, thiết bị ngoài phòng 15 còn 0.
- Phép tính 14 từng lấy cửa WC (rộng nhất) làm cửa đang mở của khoang đệm: thêm loại "Cửa phòng phụ". Đọc lại nguyên văn D.11: 1,3 m/s chỉ đòi ở lối vào thang N2, N3, thang loại 2, sảnh thang máy hầm; khoang đệm thang máy chữa cháy chỉ cần 20 – 50 Pa khi cửa đóng, nên lõi đúng chữ dù lệch xa bảng mẫu.
- Bài học: gộp nhiều nhánh cùng sửa file thử thì lấy bản chứa đủ mọi dòng (so tập dòng hai bên) thay vì ghép tay. `git status` file `PCCC_Blocks.dwg` trước mỗi lần commit vì lệnh vẽ tự thêm block vào thư viện.

## 2026-12-25 (14:00–14:25, máy ADMIN) — nhận việc phép tính 19: sụt áp và thiết bị đóng cắt điện
- Người dùng giao: đọc bản vẽ "5. EL" của hồ sơ mẫu, làm phép tính sụt áp và thiết bị đóng cắt điện, thêm vào plugin; dặn dùng nhiều agent nhất có thể nhưng không để máy treo, màn hình xanh, tràn RAM.
- Đọc từng ô bảng tính của tờ EL-01, dựng ngược công thức sụt áp (tính theo dòng định mức, chưa nhân hệ số an toàn), kiểm bằng tay khớp cả 9 dòng. Ghi năm chỗ bảng mẫu thiếu hoặc sai để plugin không lặp lại.
- Bài học: gọi accoreconsole từ Git Bash mà không tắt đổi đường dẫn (`MSYS_NO_PATHCONV=1`) thì `/i`, `/s` bị đổi thành ổ đĩa, máy mở không có kịch bản và giữ khoá CAD chung tới hết hạn.

## 2026-12-25 (13:40–14:57, máy ADMIN) — thử ba phép tính 14, 17, 18 trong AutoCAD thật, soát mã bằng Opus max
- Gộp `main` vào `tinh-tong`, đẩy GitHub. Mở AutoCAD 2021 thật trên bản chép: 17 đề xuất 12 đèn (0 lên 5 trong 10 phòng đạt), 18 đề xuất 23 chuông (20 trong 20 phòng đạt), cả hai vẽ được lên bản vẽ.
- Buồng thang của hồ sơ mẫu không tính được vì bản sửa buổi sáng xếp nhầm "phòng không tên" thành phòng kỹ thuật. Sửa: chỉ WC, kho và phòng kỹ thuật dưới 30 m² là cửa phòng phụ. Bài học: biểu thức tìm tên do MÁY đặt không phải biểu thức tìm phòng kỹ thuật; dùng lại hằng của phần khác phải đọc chú thích của nó.
- Đưa vào lõi 17 các ý của TCVN 13456 lấy từ bản chép trên mạng (đường rộng hơn 2 m, góc của Bảng 1, nơi khói tích tụ), ghi rõ chưa đối chiếu bản chính thức.
- Bảy lượt soát tìm ra khoảng 75 điểm; loại hại nhất là kết luận ĐẠT sai. Ca thử có đáp số tay không lộ các lỗi này vì chỉ thử dạng chữ và hình mà người viết nghĩ tới; người soát thử chữ thật của bản vẽ ("trệt-14", "PHÒNG NGỦ VIP", font VNI).
- Viết `LUAT.md` mục 14, 18, `README.md`. Lượt AutoCAD qua cổng `Cong.exe` phải chờ tới 20 phút khi năm phiên cùng dùng: gom ca vào một lần chạy.

## 2026-12-25 15:05 — phép tính 15 thông gió tự nhiên: soát Excel, chốt thiết kế
Người dùng giao thêm hai cách tính (bằng áp suất, NFPA 204) theo hai file Excel của mình. Soát ra: cách áp suất cân bằng thể tích thay vì khối lượng, vận tốc khói ra dùng mật độ không khí ngoài, không có hệ số lưu lượng;
cách NFPA 204 đưa m³/s vào chỗ của kg/s, hệ số M không bình phương và cố định cửa bù 1,5 m², so ΔT với 383 thay vì 110. Thiết kế và số đối chứng: `KE_HOACH_THONG_GIO.md`. Ngữ cảnh phiên chạm 80 % nên chuyển phiên mới viết mã.

## 2026-12-25 chiều (máy ADMIN): ba phép tính 14, 17, 18, sửa theo hai lượt soát và gộp
- Soát hai lượt bằng `cad-review` (Opus max), lượt sau chỉ xét phần đã sửa. Ca thử viết trước, thấy đỏ trên mã cũ rồi mới sửa. Kết quả gộp ở nhánh `tinh-tong`.
- Nền: bậc thang vẽ bằng ô kín từng bị đọc thành tường, nên tia sáng, tia âm bị chặn ở tam cấp và có cửa giả ở chiếu nghỉ. Nay bậc là sàn, vách giữa hai vế vẫn chắn. Vùng người dùng tự vẽ quanh thang mà không ghi tên thì mang tên Buồng thang.
- 17: đèn đề xuất từng dồn vào góc, có khi hai đèn cách nhau 0,25 m, vì mọi chỗ cùng đạt thì máy lấy chỗ đứng đầu theo toạ độ. Chấm theo điểm tối nhất vẫn kẹt (đèn không với tới điểm đó thì đứng yên); chấm bằng tổng mọi điểm, điểm càng tối càng nặng, thì hết, và bớt được đèn ở một số hành lang.
- 18: hai mặt bằng cùng tên tầng mà một khu quên vẽ loa từng ra ĐẠT; nay KHÔNG ĐẠT. 14: van xả áp tính từng tầng; tên mặt bằng có cao độ, tên khối, tum, áp mái đọc đúng tầng; quét lại không xoá hệ bù khí.
- AutoCAD 2021 thật (16:29): cả ba quét, tính, vẽ được trên bản chép, không sập; ảnh ở `12_KET_QUA/BA_PHEP_TINH/autocad_that/`.
- Sáu bản vẽ thật chạy lại trên bản gộp: không lỗi. Dừng 16:37 vì hạn mức 5 giờ 93 %, cả bộ thử để máy chạy nốt.
- Bài học: phép dò ra kết quả rỗng thì kiểm nó có biên dịch được không trước khi kết luận (một lần dò sai tên biến suýt làm giữ lại đoạn mã thừa).

## 2026-12-25 (15:05–16:55, máy ADMIN) — phép tính 15 thông gió tự nhiên: viết mã, soát, vào `main`
- Ba agent viết cùng lúc trong một worktree theo hợp đồng kiểu dữ liệu chốt trước (lõi; trang + hình; lệnh vẽ), mỗi agent chỉ chạm file của mình: ghép lại không xung đột. Lõi khớp 200 ca ngẫu nhiên với bản Python viết riêng.
- Soát hai góc: 2 lỗi chặn, 9 lỗi nên sửa, đã sửa hết, mỗi lỗi kèm ca thử. Hai lỗi chặn đều cho ra ĐẠT sai: (1) lưu lượng yêu cầu tính ở đáy lớp khói Y, lưu lượng thoát lại tính như khói lấp đầy phòng;
  (2) lăn chuột khi ô chọn đang mở thì "Có người thoát nạn" thành "Không". Thêm dòng 23 cho lỗi (1), 22 dòng đầu giữ như Excel.
- Bài học: 200 ca đối chứng và 4.000 ca của người soát đều khớp mà vẫn sót lỗi (1), vì bản Python viết theo cùng công thức. Đối chứng chỉ bắt lỗi gõ; hai số đem so với nhau thì phải tự hỏi có cùng một giả thiết không.
- Kiểm: `chay_thu` 843 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER); `thu_mcp` 17 DAT; npm 68 đạt; pytest 5 hỏng cũ; kiểm liên kết ở cây chính 3 lỗi cũ (trong worktree thêm 4 vì thư mục `goc/` không commit). AutoCAD thật trên bản chép: bấm trong sảnh ra 93,16 m², trang 15 tự mở, vẽ bảng và hình, nút ?, lăn chuột không đổi ô chọn: đạt. Gói plugin ở cây chính: 294 ca trên DLL của gói đạt.

## 2026-12-25 (13:00–22:00, máy ADMIN) — phép tính 19 sụt áp và thiết bị đóng cắt: viết mã, năm đợt agent, vào `main`
- Lõi, bộ đọc sơ đồ, bảng, lệnh, trang do nhiều agent viết song song theo hợp đồng chốt trước; một bản Python viết riêng để đối chứng (529 959 phép so, lệch 0).
- Ba đợt soát mã ra 109 phát hiện, 16 lỗi chặn. Lỗi chặn gần như đều là ĐẠT sai do ĐỌC CHỮ: "2x2.5mm2/PVC D20" mất cỡ dây nên máy tự chọn dây to hơn; "Stt=50kVA" thành máy biến áp; "2xCu/PVC 1x2.5" thành hai cáp song song.
- Bài học: ô trống mà máy tự chọn thì lỗi đọc chữ biến thành ĐẠT. Chữ có số mà máy chưa hiểu hết thì luôn phải có Lưu ý.
- Bài học: hai trong ba lỗi chặn của hai đợt soát sau do chính lần sửa trước đẻ ra. Sửa biểu thức đọc chữ thì thử lại trên hàng nghìn chuỗi ghép tổ hợp và so với bản cũ, không chỉ thêm ca của lỗi vừa sửa.
- Bài học: gộp nhánh làm mất một dấu `}` trong `thu_cad_tinh.ps1`, bộ thử không chạy mà lệnh gọi vẫn trả mã 0. Sau khi gộp file `.ps1` thì kiểm cú pháp, và đếm số ca đạt, không chỉ tìm dòng LOI.
- Bảng mẫu của người dùng ghi dòng cho phép 40/30/22 A (cách lắp B2); máy mặc định đi trên thang cáp (E) nên ra 49/36/26 A. Cách lấy số như mẫu ghi ở mục 10 của tri thức 19.

## 2026-12-25 (19:30–22:10, máy ADMIN) — ba phép tính 14, 17, 18: lượt soát ba, bốn, năm; gộp với phép tính 19
- Lỗi chặn của các lượt này đều là ĐẠT sai do lần quét bỏ sót mà không nói. Nay lần quét còn phòng, thang, tầng máy chưa đọc được thì cả ba phép tính ra CẢNH BÁO, nêu chỗ kèm toạ độ.
- 14: bộ đọc tên tầng viết lại thành bộ tách chữ có luật (`TenTang.cs`), thay cho chuỗi biểu thức chồng nhau. Kiểm bằng 539 tên có đáp án và 20.000 tên máy sinh. "MẶT BẰNG KIẾN TRÚC TẦNG 1" từng bị đọc thành trục, một giếng tách đôi, mỗi nửa thiếu tầng mà vẫn ĐẠT.
- Bài học: câu nhắc in ra dòng lệnh thì kỹ sư không đọc. Điều gì làm số thiếu thì phải là một dòng trong bảng kết luận.
- Bài học: đọc tên bằng nhiều biểu thức rời thì lần sửa nào cũng làm hỏng một kiểu tên khác. Có bảng đáp án lớn và máy sinh tên thì mới dám sửa tiếp.
- Bài học: gộp với phép tính 19 ra 10 file xung đột vì hai bên cùng thêm vào một dòng danh sách. Giữ cả hai bên bằng kịch bản có đếm số chỗ thay, rồi chạy cả bộ thử, không chọn một bên.

## 2026-12-25 (22:10–22:50, máy ADMIN) — ba phép tính 14, 17, 18 vào `main`, dựng gói, thử AutoCAD thật
- Cả bộ thử không thêm lỗi; sáu bản vẽ thật không lỗi; vào `main` `3e84c08`.
- Lần thử gói đầu ra 16 LOI ở phép tính 13, trong khi cùng mã ở worktree thì đạt. Nguyên nhân: `build.bat` chạy thẳng ở cây chính lúc 21:49 ghi `nguon_vat_tu.txt` mất dấu, bộ thử không tìm thấy `ONG_GIO.dwg` của repo. Ghi lại đường dẫn thì GOI DAT, 416 ca.
- Bài học: gói hỏng mà mã đúng thì so file cạnh DLL trước, đừng tìm trong mã. Thử gói bằng chính DLL và file của gói mới lộ, vì thử ở worktree dùng file của worktree.

## 2026-12-26 (00:53–01:05, máy ADMIN) — bảng trên bản vẽ của phép tính 18, cách nạp plugin
- Bảng mức âm trên bản vẽ có thêm dòng "Phải soát": tờ in ra không kèm thuyết minh nên không được trông như đã kiểm hết mọi phòng.
- Sai của phiên này: tối 25/12 chỉ người dùng `NETLOAD` file trong thư mục Google Drive; .NET từ chối DLL có dấu tải từ Internet. Lần thử AutoCAD thật dùng bản chép ở ổ C nên không lộ. Bài học: hướng dẫn người dùng cách nào thì thử đúng cách đó, đúng đường dẫn đó.
- Bài học: sửa đường dẫn hỏng làm bộ thử gói ghi được vào kho khối thật (`PCCC_Blocks.dwg` đổi lúc 22:40); đã trả lại bản gốc và chặn trong script.

## 2026-12-26 (00:54–02:22, máy ADMIN) — phép tính 15: đối chiếu NFPA 204 bản gốc
- Người dùng giao file NFPA 204-2021 bản tiếng Việt, dặn nạp sau khi cửa sổ 5 giờ reset. Soi từng trị số, công thức, số mục của tờ NFPA 204 với bản gốc: công thức đúng, sai ở cách đo d, số mục, và thiếu các giới hạn áp dụng.
- Soát ba góc, mỗi góc một agent bác bỏ: 1 lỗi chặn (thiếu lời dặn rèm phải hạ tới đáy lớp khói, mục 9.2.2.2), 11 lỗi nên sửa, 10 ghi chú, có lỗi trùng giữa các góc; sửa hết, soát lại không còn lỗi.
- Bài học: bảng Excel tham khảo đúng công thức vẫn có thể sai phạm vi áp dụng. Đối chiếu tiêu chuẩn thì đọc cả chương phạm vi và các câu "không áp dụng khi", không chỉ công thức đang dùng.
- Bài học: hình vẽ có kích thước thì ca thử phải so cả độ dài nét với số ghi, không chỉ kiểm hình có tồn tại. Kích thước d từng ghi 3,00 m mà vẽ dài 5,80 m.
- Kiểm: cả bộ thử không thêm lỗi so với mốc trước; gói đạt; AutoCAD thật đạt trên bản chép, bằng plugin tự nạp. Số đếm ở `TIEN_DO.md`, mục Phép tính 15.

## 2026-12-26 (09:12–10:22, máy ADMIN) — phép tính 15: ô cạnh dài đám cháy dãy kệ
- Người dùng trả lời "Thêm ô" cho câu hỏi có thêm ô cạnh dài đám cháy vào tờ NFPA 204 không. Một ô để trống được, một hệ số nhân, theo mục 9.2.3.4, 9.2.3.5.
- Soát bốn lượt độc lập (một `cad-review`, ba góc số / bề mặt / tiêu chuẩn) rồi một agent bác bỏ. Số không lệch ca nào: khoảng 9.000 bộ ngẫu nhiên để trống Ws so với bản trước, 7.000 bộ có Ws so với hai bản Python viết riêng. Lỗi còn lại là câu chữ và một chỗ chặn nhầm (gõ đúng số √Af vừa in vẫn bị đỏ); đã sửa hết, có ca thử.
- Bài học: lời khuyên trong nút ? cũng phải tính thử. Câu "muốn giảm khói thì nâng zs" nghe đúng vì hệ số nhân nhỏ đi, nhưng tính ra khói và cửa cần đều tăng; ba trong bốn lượt soát cùng bắt được.
- Bài học: câu báo lỗi in số làm tròn thì phép so phải nhận đúng số đó khi người dùng gõ lại.
- Bài học: không mở AutoCAD thật cùng lúc bộ thử gói đang chạy trên máy 16 GB. Lần này bộ nhớ còn 307 MB, `Canh.exe` tắt hai nhóm thử, ra 3 LOI giả; `C:\TKPCCC_THU\canh\canh.txt` ghi rõ tiến trình nào bị tắt, xem file đó trước khi nghi mã.
- Bài học: ca thử ở đúng ngưỡng không bắt được lỗi ở phía bên kia ngưỡng. Mỗi điều kiện rẽ nhánh cần ca ở cả hai phía.

## 2026-12-26 (09:05–10:25, máy ADMIN) — chặn lăn chuột đổi ô chọn ở lưới tham số dùng chung
- Lỗi do người soát phép tính 15 tìm ra khi đọc mã, nay đã tái hiện trên form: bấm vào ô chọn rồi lăn một nấc là trị đổi và được ghi luôn, bảng không cuộn. Bị ở trang 10 (thẻ Tham số, Ống theo DN, cột Nhận là) và trang 13. Trang 16 dùng cùng lưới nhưng chưa có ô chọn nào nên chưa từng bị.
- Sửa: `LuoiThamSo.ChanLan(g)` chặn con lăn khi danh sách chưa xổ và cuộn bảng; `LuoiThamSo` tự gọi, `TrangThuyLuc.Luoi` gọi cho các lưới của trang 10. Lưới vùng của trang 13 chỉ có ô tích, không bị.
- Kiểm: ca `KtLan` đỏ trên mã cũ, xanh trên mã mới. `b0c83c5`: `chay_thu` 867 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER); `thu_mcp` 17 DAT; npm 68 đạt; `pytest` 5 hỏng cũ. Sau khi trộn `main` có phép tính 15: `thu_trang` 692 DAT; gói `08ef1dc` GOI DAT, 416 ca, đã chép sang chỗ AutoCAD tự nạp. Chưa thử lăn chuột trong AutoCAD thật.
- Bài học: ô đang ở mục cuối danh sách thì lăn xuống không đổi gì, ca thử xanh giả. Ca lăn chuột phải chọn ô còn mục phía dưới, không thấy ô nào thì báo LOI.

## 2026-12-26 (chiều, máy ADMIN) — phép tính 14: mặc định cách B
- Người dùng trả lời "B" cho câu hỏi mặc định theo cách A (bảng tính mẫu) hay cách B (chữ D.11). Đổi một chỗ; mọi loại hệ có cửa đều theo.
- Đổi mặc định kéo theo hai chỗ phải sửa: câu nhắc "chọn cách B" hiện cả khi đang ở cách B mà quạt gõ tay nhỏ; cảnh báo về cửa mở của cách A kéo kết luận xuống dù cách B không dùng số đó.
- Các ca có đáp số tay viết theo cách A nay ghi rõ "chọn tay cách A", đáp số giữ nguyên; thêm đáp số tay cho cách B (quạt 45.303 m³/h, van xả áp 1,813 m² ở thang 14 tầng).
- Soát độc lập bốn góc rồi bác bỏ (32 phát hiện, 3 bị bác, nhiều cái trùng). Nặng nhất: gõ nhiệt độ thì máy vẫn lấy 30 Pa ở giữa trục, thang 14 tầng 35/26 °C ra ĐẠT dù tầng 14 còn 5,1 Pa.
- Cách sửa mà lượt soát gợi ý (đổi 30 Pa thành áp lúc cửa mở, vẫn đặt ở giữa trục) cũng sai: cộng 19 % dự phòng thì báo 20,4 Pa trong khi cân bằng lưu lượng còn 13,4 Pa. Đặt áp tại cửa đang mở cũng không đủ: quét 4.000 hệ ngẫu nhiên thấy giếng cao, khe lớn lệch tới 24 Pa. Nên giải thẳng cân bằng từng tầng, bảng in lỗ và áp để cộng lại ra Q.
- Bản vẽ mẫu người dùng gửi chạy lại với cách B: buồng thang 25.802 m³/h (cách A 2,293 m³/s, cách B 6,232 m³/s), khoang đệm 1.732 và 11.794 m³/h.

## 2026-12-26 (16:45–17:50, máy ADMIN) — chặn lăn chuột ở lưới riêng của trang 14, 17, 18
- Người dùng: "Chặn luôn". Ca `KtLan` thêm trước, chạy trên mã cũ: cả 7 cột chọn đều bị đổi trị. Trang 14: Loại, Mở của lưới cửa. Trang 17: Mẫu đèn, Loại phòng. Trang 18: Mẫu của hãng, Gắn, Loại phòng. Lưới "Từng cái" của trang 18 không có cột chọn.
- Sửa: mỗi trang một dòng `LuoiThamSo.ChanLan(g)` ở hàm dựng lưới (`TaoLuoiCua`, `Noi`, `Luoi`). Trang 15 và 19 giữ cách chặn riêng. Hết nợ lăn chuột.
- Kiểm trên `cf71f43`: `chay_thu` 890 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER); lõi 10102 ca; `thu_mcp` 17 DAT; npm 68 đạt; `pytest` trong worktree 7 hỏng như lần trước (2 ca xuất Word đạt ở cây chính), `test_tinh_so_bo.py` không nạp được vì máy thiếu `openpyxl`. Chưa thử lăn chuột trong AutoCAD thật.
- Gói đang dùng dựng từ `ecebb0f` (gồm cả thay đổi nhận vùng của phiên khác), đã chép sang chỗ AutoCAD tự nạp, DLL hai bên khớp. `thu_goi`: GOI DAT, 416 ca.
- Bài học: hai phiên cùng dựng gói ở cây chính thì gói có thể bị thay giữa lúc `thu_goi` đang chạy. Lấy mã băm hai DLL trước và sau lượt thử; khác nhau thì kết quả không tính.

## 2026-12-29 (08:20–09:28, máy ADMIN) — lưới tham số dùng chung: chặn lăn chuột một chỗ, màu hàng nhóm, tên bị cắt
- Phần chặn lăn chuột đã nằm trong `LuoiThamSo.ChanLan(g)` từ 26/12; nay bỏ nốt hai bản chép ở trang 15 và 19. Bản chép của trang 19 nuốt con lăn mà không cuộn: đang đứng ở một ô chọn thì bảng lộ dài không cuộn được.
- Màu hàng nhóm (T3), sửa ở gốc: `GiaoDien.DoiMau` đổi cả màu riêng của hàng, nên hàng nhóm của bảng khối lượng (`TheKhoiLuong.cs`) cũng theo kiểu màu. Màu trạng thái của hàng (đạt, cảnh báo, không đạt, cần xem) không trùng màu nào trong các bảng màu nên giữ nguyên.
- Tên bị cắt (T4): chú giải của ô Tên mở đầu bằng tên đầy đủ. Ô có chú giải riêng thì lưới không tự hiện chữ bị cắt nữa, nên phải ghi tên vào chú giải.
- `TrangAcQuy.cs`: đóng cửa sổ khi lệnh quét còn chờ, lệnh xong thì ra hộp lỗi "No row can be added…"; nay trang đã đóng thì không nạp lại, như `TrangDien.cs`.
- Ca thử viết trước, chạy trên mã cũ ra 14 LOI: 10 ảnh trang 13 ở kiểu sáng (chữ hàng nhóm mờ), 1 chú giải, 1 đóng cửa sổ, 2 lăn chuột ở bảng lộ dài. Sửa xong: 713 DAT, TAT CA DAT.
- Kiểm trên `688edb1`: `chay_thu` 1247 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER), y mốc gop29; lõi 10102 ca; `thu_mcp` 17 DAT; npm 68 đạt; `pytest` 5 hỏng cũ (4 ca thiếu `openpyxl`, 1 ca liên kết), ở worktree ổ C hỏng thêm 2 ca Word vì không có `node_modules`.
- Gói dựng 09:14, đã chép sang chỗ AutoCAD tự nạp, DLL hai bên khớp trước và sau lượt thử. `thu_goi` GOI DAT, 417 ca; `thu_gui` 32 DAT. AutoCAD 2021 thật trên bản chép: lăn 3 nấc trên ô chọn đang mở ở trang 19 (cột Pha) và trang 15 thì trị giữ nguyên, bảng cuộn; trang 16 đóng cửa sổ khi lệnh quét còn chờ, Enter cho lệnh xong thì không hộp lỗi. Chạy lại: `C:\TKPCCC_THU\lts29\gui_lan.ps1` qua `Cong.exe acad han=110 ram=5`.
