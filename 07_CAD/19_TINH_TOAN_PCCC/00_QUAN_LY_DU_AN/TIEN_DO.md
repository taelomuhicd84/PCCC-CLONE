# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.

## 01/12 21:15 (máy ADMIN) — BƯỚC 1 CHẠY LẠI Ở MÁY ADMIN
- Run `wf_301b8cee-67a` ở máy HP KHÔNG để lại gì (nhánh `tinh-toan-pccc` vẫn 21a970c, không có `05_NEN_TANG_TINH`, `bao_cao/`, file mới trong `01_TRI_THUC/`).
- Máy ADMIN: AutoCAD 2021 ở `F:\Autodesk\AutoCAD 2021` ⇒ mọi build / test đặt `ACAD_DIR=F:\Autodesk\AutoCAD 2021` (+ `TKPCCC_DU_LIEU` = gốc repo).
  KHÔNG có thư viện PDF `D:\$.4. QC - TCVN` (ở máy HP) ⇒ 1K chép từ kho FP (`knowledge_search` mục `vb:<văn bản>#<mục>` + `knowledge_get`, `laws_*`);
  phần FP không có / chữ hỏng ghi "CHƯA CÓ NGUYÊN VĂN: cần PDF gốc" ⇒ việc bổ sung khi về máy HP.
- Worktree đã `git worktree repair` về đường dẫn ADMIN (về máy HP thì chạy lại `git worktree repair 07_CAD/.claude/worktrees/tinh-toan-pccc` từ gốc repo).
- Script `workflow/buoc1_khung_tri_thuc.js` đã đổi ROOT sang `C:\Users\ADMIN\...`, thêm `ACAD`, nguồn tri thức FP.
- **Bước 2 đã soạn sẵn**: `workflow/buoc2_phep_tinh.js` (đã chạy khô 5 tình huống, không treo; 75–124 agent). Chạy SAU khi Bước 1 xong và đã đọc `bao_cao/B1F_khung.md`:
  `Workflow({scriptPath: "<thư mục này>\workflow\buoc2_phep_tinh.js", args: {tri_thuc_moi: [file 1K], chua_chep: [phần 1K thiếu]}})`. Gồm: agent chuẩn bị (script test nhận
  phụ thuộc + chạy song song an toàn + quy ước `bao_cao/B2_0_quy_uoc.md`); 12 chuỗi (06–15, 17, 18): tri thức → soát 2 góc (trích dẫn, toán) → sửa ≤ 2 vòng → mã (`cad-lap-trinh`)
  → review 2 góc (`cad-review`: mã / API, công thức / đột biến test) → sửa + xác nhận ≤ 2 vòng; 11, 12 chờ mã 10; 14, 15 chờ mã 13; agent song song KHÔNG commit;
  cuối: hợp nhất (test toàn bộ, đề xuất khung, commit từng phép tính) → review cuối → sửa.
- **Đang chạy từ 21:10, run `wf_d2f7fc89-8f0`** (phiên desktop máy ADMIN `d33838ad`). Cùng phiên bị ngắt: `Workflow({scriptPath: "C:\Users\ADMIN\OneDrive\1_Claude\1_TKPCCC\07_CAD\19_TINH_TOAN_PCCC\00_QUAN_LY_DU_AN\workflow\buoc1_khung_tri_thuc.js", resumeFromRunId: "wf_d2f7fc89-8f0"})`.
  Phiên khác: xem `bao_cao/`, `git -C <worktree> log`, file mới trong `01_TRI_THUC/`, bỏ phần đã xong khỏi script rồi chạy lại. Mục 13:50 dưới đây là lần chạy ở máy HP (không ra gì).

## 01/12 13:50 (máy HP) — BƯỚC 0 XONG, BƯỚC 1 SẴN SÀNG CHẠY
- Bước 0 xong: 6 báo cáo khảo sát `khao_sat/` (A kiến trúc plugin, B API quét vùng, C1 nước + bơm, C2 khói, C3 công trình + thoát nạn, C4 điện + báo cháy).
  Thiết kế khung + thứ tự phép tính + điểm chờ người dùng chốt: `KE_HOACH.md`.
- Mã viết trong worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc`, tách từ 8cb5366). Test gốc ở worktree: `chay_thu.ps1` TAT CA DAT
  (3 phút 19 giây; đặt `TKPCCC_DU_LIEU` = gốc repo cây chính). Worktree đã có `01_TRI_THUC_TINH/00_MAU_TRI_THUC.md` (khuôn file tri thức = nội dung nút ?).
- **BƯỚC 1 ĐANG CHẠY từ 13:58** ở phiên desktop c8b026f8 (run `wf_301b8cee-67a`; phiên mới KHÔNG chạy lại kẻo hai agent cùng sửa worktree). Cùng phiên bị ngắt thì `Workflow({scriptPath: ..., resumeFromRunId: "wf_301b8cee-67a"})`. Lệnh gốc: `Workflow({scriptPath: "C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\19_TINH_TOAN_PCCC\00_QUAN_LY_DU_AN\workflow\buoc1_khung_tri_thuc.js"})`
  (đã chạy khô: 7 agent). 1F: `cad-lap-trinh` viết khung `05_NEN_TANG_TINH` + `04_KIEM_THU_TINH` + phép tính mẫu 16 → `cad-review` → sửa; song song 1K: 4 agent
  chép nguyên văn vào `01_TRI_THUC/` gốc (K1 TCVN 7336, K2 QCVN 06 PL C/E/D, K3 TCVN 5687 + EN 12101-6 + ASHRAE + QCVN 13 + SP 7, K4 TCVN 13456 + sửa C.2
  TCVN 7568-14). Báo cáo agent ghi `bao_cao/`. Bị ngắt: cùng phiên thì resume run id; phiên khác xem `bao_cao/`, `git -C <worktree> log`, file mới trong
  `01_TRI_THUC/`, sửa script bỏ phần đã xong rồi chạy lại.
- Sau Bước 1: phiên chính commit file tri thức 1K ở cây chính (chỉ đường dẫn mới), đọc `bao_cao/B1F_khung.md` (API khung) rồi viết workflow Bước 2
  (12 phép tính, mỗi phép tính: tri thức `01_TRI_THUC_TINH/NN.md` → `cad-lap-trinh` → `cad-review` → sửa; mỗi agent chỉ sửa thư mục phép tính của mình,
  kiểm bằng `bien_dich_thu.ps1 -PhepTinh NN` + `thu_tinh_toan.ps1 -PhepTinh NN`).
- Chưa hỏi người dùng các điểm chờ chốt (`KE_HOACH.md` mục cuối): làm trước bằng mặc định + tuỳ chọn trong bảng nhập, hỏi gộp khi báo kết quả.
- Lưu ý cây chính: phiên VS Code báo cháy (`830d4623`, workflow3 `wf_f1ab48f0-1ea`) hết hạn mức 5 giờ lúc 11:17, reset 14:10, sẽ tự chạy lại và sửa
  `07_KIEN_TRUC`, `09_PCCC`, `chay_thu.ps1`, `README.md` của 07_CAD. Không đụng các file đó; merge nhánh `tinh-toan-pccc` vào `main` ở Bước 3 khi họ đã commit.
- Phiên desktop c8b026f8 (gateway, không giới hạn 5 giờ) ở 31 % ngữ cảnh: phiên mới chỉ mở được khi người dùng nhắn (lượt tự động không được mở phiên),
  nên Bước 1 chạy tại đây; người dùng nhắn lần tới thì chuyển phiên mới ngữ cảnh sạch cho Bước 2.
