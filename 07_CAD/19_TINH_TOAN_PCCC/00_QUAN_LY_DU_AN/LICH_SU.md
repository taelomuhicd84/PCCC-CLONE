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
