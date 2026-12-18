---
name: tkpccc-hsnt
description: Lập HỒ SƠ NGHIỆM THU PCCC (HSNT) cho một công trình từ bảng thống kê thiết bị Excel + bản vẽ hoàn công PDF (tự đọc tên CT, địa điểm, đơn vị, người ký) hoặc Excel thông tin ra bộ biên bản Word y mẫu (1. BBNT VLĐV, 2. BBNT lắp đặt, 3. đơn động, 4. liên động, 5. NT hoàn thành, 6. bản vẽ hoàn công, 7. O&M), đổi tên đơn vị và người ký cuối biên bản, bỏ biên bản của hệ thống không có. Dùng khi người dùng nói "hồ sơ nghiệm thu", "HSNT", "biên bản nghiệm thu", gửi Excel khối lượng / đơn vị để lập hồ sơ, hoặc muốn sửa mẫu biên bản trong 13_HSNT.
model: sonnet
effort: medium
---

# Hồ sơ nghiệm thu PCCC (13_HSNT)

Đọc `13_HSNT/00_QUAN_LY_DU_AN/README.md` (cách dùng, danh sách ô `{{...}}`), tiến độ `13_HSNT/00_QUAN_LY_DU_AN/TIEN_DO.md`.

## Lập hồ sơ cho công trình mới
1. Người dùng gửi bảng thống kê theo form `13_HSNT/02_DU_LIEU_VAO/KHOI_LUONG_MAU.xlsx` (HẠNG MỤC | STT | TÊN THIẾT BỊ | các khu | TỔNG)
   và PDF bản vẽ hoàn công (hoặc Excel `THONG_TIN_CONG_TRINH_MAU.xlsx`). Khác form thì chép số sang form, không sửa script.
2. Chạy:
   `powershell -ExecutionPolicy Bypass -File 13_HSNT\03_SCRIPTS\lap_hsnt.ps1 -KhoiLuong <xlsx> -BanVe <pdf>`
   ⇒ `12_KET_QUA/HSNT_<TEN_CT>/1. …7.` + `THONG_TIN_TU_BAN_VE.xlsx` (không commit). Đọc cảnh báo: cột TỔNG lệch, thiếu NGAY_NT.
3. Báo người dùng soát `THONG_TIN_TU_BAN_VE.xlsx` (danh xưng Ông/Bà mặc định "Ông", chức vụ, ngày NT, quy mô) rồi chạy lại `-ThongTin <file>`.
4. Mở 2–3 biên bản (Word ⇒ PDF) soát bố cục; gửi cho người dùng. Mục 6 để trống.
## Sửa mẫu
- Sửa thẳng `.docx` trong `13_HSNT/01_MAU_BIEN_BAN/<hạng mục>/` (Word). Giữ nguyên ô `{{KHOA}}` và thẻ khối `{{#HE}}…{{/HE}}`.
- Đổi cả bộ mẫu gốc: `tao_mau.ps1 -Goc <thư mục HSNT đã làm>` + luật `03_SCRIPTS/quy_tac_mau.json`.
- File gắn hệ thống: bảng `$MAP` trong `lap_hsnt.ps1`.

## Bẫy Word COM (đã gặp)
- Đường dẫn đưa vào `Open`/`SaveAs2` luôn `[string]` (Join-Path ra PSObject ⇒ Word treo).
- Văn bản mẫu trộn Unicode dựng sẵn / tổ hợp ⇒ `Dung-San` trước khi tìm thay (`hsnt_chung.ps1`).
- Chạy thử bằng `Start-Process ... WaitForExit(timeout)`; treo thì kill WINWORD vừa mở.
- PowerShell không phân biệt hoa thường tên biến: `$vai` đè `$VAI` — đặt tên khác hẳn.
- pdftotext không mở được đường dẫn có dấu ⇒ chép PDF sang %TEMP% trước (`doc_ban_ve.ps1`).

Kiểm thử: `powershell -ExecutionPolicy Bypass -File 13_HSNT\04_KIEM_THU\chay_thu.ps1 [-BanVe <pdf hoàn công>]`.
