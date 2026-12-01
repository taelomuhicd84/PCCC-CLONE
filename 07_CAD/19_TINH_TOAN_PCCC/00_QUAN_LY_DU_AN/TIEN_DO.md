# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `../README.md` (cây thư mục), `KE_HOACH.md` (các bước), `LICH_SU.md` (nhật ký). Luật riêng: `../CLAUDE.md`.

## 01/12 12:30 (máy HP) — BƯỚC 0: KHẢO SÁT (đang chạy)
- Người dùng giao: plugin AutoCAD tính toán mọi thứ PCCC (danh sách 13 phép tính ở `../README.md`), 5 lưu ý (`../CLAUDE.md`), Excel tham khảo ở
  `D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel` (chỉ tham khảo, có cái sai).
- Đã có: sổ sách dự án con (CLAUDE.md, README.md, TIEN_DO.md, LICH_SU.md, KE_HOACH.md).
- Đang chạy: workflow khảo sát `wf_b2b6632b-c48` (6 agent, chỉ đọc): A kiến trúc plugin, B API quét vùng, C1 nước + bơm, C2 khói, C3 công trình + thoát nạn,
  C4 điện + báo cháy + chiếu sáng; mỗi agent ghi `khao_sat/<mã>.md`. Bị ngắt: cùng phiên thì
  `Workflow({scriptPath: "C:\Users\HP\.claude\projects\C--Users-HP-OneDrive-1-Claude-1-TKPCCC-07-CAD\c8b026f8-990d-49d4-bd5c-a64434dcece9\workflows\scripts\khao-sat-tinh-toan-pccc-wf_b2b6632b-c48.js", resumeFromRunId: "wf_b2b6632b-c48"})`;
  phiên khác: xem file nào trong `khao_sat/` đã có, chỉ giao lại phần thiếu.
- Bước tiếp: đọc 6 báo cáo → chốt thiết kế khung chung + thứ tự phép tính vào `KE_HOACH.md` → tạo worktree `tinh-toan-pccc` → workflow viết khung chung (05)
  → workflow các phép tính (06–18) → review + test → merge `main`, commit, push.
- Lưu ý cây chính: phiên VS Code báo cháy (`830d4623`, workflow3 `wf_f1ab48f0-1ea`) hết hạn mức 5 giờ lúc 11:17, reset 14:10, sẽ tự chạy lại và sửa
  `07_KIEN_TRUC`, `09_PCCC`, `chay_thu.ps1`, `README.md` của 07_CAD. Không đụng các file đó khi chưa commit; mã tính toán viết trong worktree.
