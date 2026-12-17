---
name: tkpccc-hsnt
description: Lập HỒ SƠ NGHIỆM THU PCCC (HSNT) cho một công trình từ 2 file Excel (khối lượng thiết bị + thông tin công trình / đơn vị tham gia) ra bộ biên bản Word y mẫu (1. BBNT VLĐV, 2. BBNT lắp đặt, 3. đơn động, 4. liên động, 5. NT hoàn thành, 6. bản vẽ hoàn công, 7. O&M), đổi tên đơn vị và người ký cuối biên bản, bỏ biên bản của hệ thống không có. Dùng khi người dùng nói "hồ sơ nghiệm thu", "HSNT", "biên bản nghiệm thu", gửi Excel khối lượng / đơn vị để lập hồ sơ, hoặc muốn sửa mẫu biên bản trong 13_HSNT.
model: sonnet
effort: medium
---

# Hồ sơ nghiệm thu PCCC (13_HSNT)

Đọc `13_HSNT/00_QUAN_LY_DU_AN/README.md` (cách dùng, danh sách ô `{{...}}`), tiến độ `13_HSNT/00_QUAN_LY_DU_AN/TIEN_DO.md`.

## Lập hồ sơ cho công trình mới
1. Người dùng gửi 2 Excel theo mẫu `13_HSNT/02_DU_LIEU_VAO/KHOI_LUONG_MAU.xlsx`, `THONG_TIN_CONG_TRINH_MAU.xlsx`
   (khác cột thì chép số liệu sang mẫu, không sửa script).
2. Chạy:
   `powershell -ExecutionPolicy Bypass -File 13_HSNT\03_SCRIPTS\lap_hsnt.ps1 -KhoiLuong <xlsx> -ThongTin <xlsx>`
   ⇒ `12_KET_QUA/HSNT_<TEN_CT>/1. …7.` (không commit). Script báo ô `{{...}}` còn thiếu: bổ sung khóa vào sheet CONG_TRINH rồi chạy lại.
3. Mở 2–3 biên bản soát bố cục; gửi thư mục cho người dùng. Mục 6 để trống (người dùng tự thêm bản vẽ hoàn công).

## Sửa mẫu
- Sửa thẳng `.docx` trong `13_HSNT/01_MAU_BIEN_BAN/<hạng mục>/` (Word). Giữ nguyên ô `{{KHOA}}` và thẻ khối `{{#HE}}…{{/HE}}`.
- Đổi cả bộ mẫu gốc: `tao_mau.ps1 -Goc <thư mục HSNT đã làm>` + luật `03_SCRIPTS/quy_tac_mau.json`.
- File gắn hệ thống: bảng `$MAP` trong `lap_hsnt.ps1`.

## Bẫy Word COM (đã gặp)
- Đường dẫn đưa vào `Open`/`SaveAs2` luôn `[string]` (Join-Path ra PSObject ⇒ Word treo).
- Văn bản mẫu trộn Unicode dựng sẵn / tổ hợp ⇒ `Dung-San` trước khi tìm thay (`hsnt_chung.ps1`).
- Chạy thử bằng `Start-Process ... WaitForExit(timeout)`; treo thì kill WINWORD vừa mở.

Kiểm thử: `powershell -ExecutionPolicy Bypass -File 13_HSNT\04_KIEM_THU\chay_thu.ps1`.
