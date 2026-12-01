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
