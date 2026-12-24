# 19_TINH_TOAN_PCCC/ — dự án con: plugin AutoCAD TÍNH TOÁN PCCC

Luật chung: `CLAUDE.md` gốc repo và `07_CAD/CLAUDE.md` vẫn áp dụng. File này chỉ thêm phần riêng của dự án con (người dùng giao 2026-12-01).

- **Phiên mới: đọc `00_QUAN_LY_DU_AN/TIEN_DO.md` trước.** Bản đồ thư mục, sửa gì vào đâu: `README.md`. Kế hoạch: `00_QUAN_LY_DU_AN/KE_HOACH.md`.
  Nhật ký: `00_QUAN_LY_DU_AN/LICH_SU.md`. Tiến độ, nhật ký dự án con ghi RIÊNG ở đây; `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` chỉ trỏ tới.
- Plugin chạy TRONG AutoCAD, là một phần plugin PCCC: `NN_*/cad/*.cs` vào `TKPCCC.Cad.dll` (chỉ `acdbmgd` + `accoremgd`, thử được trong accoreconsole),
  `NN_*/ui/*.cs` vào `TKPCCC.UI.dll` (giao diện, chỗ duy nhất được `acmgd`). `07_CAD/build.bat` và `chay_thu.ps1` tự gom hai cấp `??_*\??_*\cad|ui`:
  thêm hạng mục = thêm thư mục số kế tiếp, không sửa build. C# 5. Lõi tính thuần toán (không `Autodesk.*`) để file riêng cho test nhanh ngoài AutoCAD.

## 5 lưu ý của người dùng (2026-12-01), áp cho MỌI hạng mục
1. Thư mục đánh số, mỗi số MỘT phép tính (bảng ở `README.md`) để sau dễ sửa; phép tính mới lấy số kế tiếp, không chèn giữa.
2. Công thức rõ ràng, rành mạch, có dẫn chứng để đối chứng: mỗi bước ghi công thức, ký hiệu + đơn vị, số thay vào, kết quả và căn cứ
   (văn bản, điều / mục / bảng / phụ lục). Trị số quy chuẩn trích NGUYÊN VĂN từ `01_TRI_THUC/`, `02_DIEU_KHOAN/` gốc repo, `01_TRI_THUC_TINH/` của dự án con,
   hoặc kho FP (MCP `fp`: `knowledge_search`, `laws_search` CSDL `pccc`; ghi id + mức tin cậy). Không viết theo trí nhớ; chưa có nguyên văn thì ghi
   "CHƯA CÓ NGUYÊN VĂN" và không đưa trị số đó vào plugin.
3. Mỗi hạng mục trong plugin có nút **?**: cách tính, công thức, căn cứ, cách đọc kết quả, ví dụ.
4. Hạn chế nhập tay: QUÉT CHỌN VÙNG TRÊN AUTOCAD (polyline phòng, chữ tên phòng, block thiết bị, ống, cửa...) để lấy số liệu nạp vào tính.
   Chỉ hỏi số không đọc được từ bản vẽ, và luôn có giá trị mặc định theo tiêu chuẩn.
5. Dùng skill + tri thức có sẵn trong repo (`tkpccc-thuy-luc`, `tkpccc-tra-quy-chuan`, lõi `04_BACKEND/shared/src/thuy_luc.ts`, `06_THAM_DINH_PDF/`, hàm nhận vùng
   của `07_KIEN_TRUC/`...) và kho tri thức FP. Skill `fp` (đổi key gateway) không liên quan, không chạy.

## Người dùng dặn thêm cùng ngày
- Bảng Excel tham khảo: `D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel` (16 file, chỉ có trên máy HP; đã soát xong, máy khác đọc
  `00_QUAN_LY_DU_AN/khao_sat/C*.md`). CHỈ THAM KHẢO: có cái đúng cái sai, không chép nguyên; công thức nào dùng phải đối chiếu tiêu chuẩn trước.
- Độ rọi đèn sự cố / exit và cường độ âm thanh báo cháy PHẢI có mô phỏng + hình ảnh (bản đồ màu trên bản vẽ + ảnh PNG trong thuyết minh).
- Kết quả mỗi phép tính: bảng trên bản vẽ + thuyết minh tính toán (HTML, in ra PDF được) có công thức, số thay vào, căn cứ, kết luận ĐẠT / KHÔNG ĐẠT.
- Hạn mức, ngữ cảnh: `CLAUDE.md` gốc, QUY TẮC SỐ 1. Sổ của dự án con: `00_QUAN_LY_DU_AN/TIEN_DO.md` + `LICH_SU.md`.

## Cách làm
- Viết mã: agent `cad-lap-trinh` (Opus); review mỗi mốc: `cad-review` (Opus max), như `07_CAD/CLAUDE.md`. Skill của module: `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/`.
- Viết mã trong worktree riêng, không ở cây chính, vì phiên báo cháy hay sửa cây chính; đường dẫn và nhánh của từng máy ghi ở `00_QUAN_LY_DU_AN/TIEN_DO.md`.
  Merge vào `main` ở mỗi mốc sau khi test đạt. Sổ sách (file này, `README.md`, `00_QUAN_LY_DU_AN/`) chỉ phiên chính sửa, ở cây chính.
- Kiểm thử, đang sửa: chạy một lần script của phần vừa sửa trong `04_KIEM_THU_TINH/`: `thu_tinh_toan.ps1` (lõi tính, ca có đáp số tay / ví dụ tiêu chuẩn), `thu_cad_tinh.ps1` hoặc
  `thu_trang.ps1` (trang giao diện). Cuối việc: một lần `07_CAD/04_KIEM_THU/chay_thu.ps1` (đã gồm ba script đó) và `thu_mcp.ps1`, không thêm lỗi so với danh sách ở
  `00_QUAN_LY_DU_AN/TIEN_DO.md`; sửa giao diện thì thêm `thu_gui.ps1` khi không có AutoCAD nào đang mở.
