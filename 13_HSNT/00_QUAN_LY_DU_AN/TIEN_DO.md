# 13_HSNT — TIẾN ĐỘ (máy lập hồ sơ nghiệm thu PCCC)

Kế hoạch đã duyệt (2026-12-17): `C:\Users\ADMIN\.claude\plans\t-i-mu-n-t-o-th-m-encapsulated-wind-of-5af9f6f3-570e-4253-a463-c00003861d6c.md`
Mẫu gốc: `D:\1_DriveHQP\My Drive\1.PHÒNG THIẾT KẾ\6. FILE CAD MẪU\3. MẪU HSNT CLAUDE\1. HSNT XƯỞNG BÌNH HÒA FINAL 10-10-2026`

## Đã chốt với người dùng
- Cây: 00_QUAN_LY_DU_AN · 01_MAU_BIEN_BAN (7 thư mục con y tên mẫu "1. BBNT VLĐV" … "7. TÀI LIỆU HƯỚNG DẪN VẬN HÀNH") · 02_DU_LIEU_VAO (2 Excel mẫu) · 03_SCRIPTS · 04_KIEM_THU.
- Kết quả: `12_KET_QUA/HSNT_<tên CT>/` cây 1.→7. y mẫu. Mục 6 rỗng. Mục 7: O&M FA chỉ khi có BAO_CHAY, O&M FF chỉ khi có chữa cháy (VACH_TUONG|SPRINKLER|BOM); thay tên CĐT, địa chỉ, tên CT trong O&M.
- Máy: PowerShell + Word/Excel COM (máy không có Python). Văn mô tả riêng CT lấy từ ô Excel thông tin; câu zone lấy từ Excel khối lượng.
- Người dùng cấp toàn quyền, không cần hỏi. Ngữ cảnh ~40 % ⇒ ghi TIEN_DO + LICH_SU rồi mới compact; sau compact đọc file này làm tiếp.

## ĐÃ XONG
- `03_SCRIPTS/quy_tac_mau.json` (luật đổi mẫu: doan / khoi {{#HE}}..{{/HE}} / thay / thay_wildcard).
- `03_SCRIPTS/hsnt_chung.ps1`: Chuan-Hoa (NFC), To-Hop, Khop, Doc-Doan, Than-Doan, Thay-Het (tìm cả 2 kiểu Unicode), Thay-Mot, Dung-San (đổi tổ hợp → dựng sẵn cả tài liệu), Mo-Word.
- `03_SCRIPTS/tao_mau.ps1 -Goc <mẫu gốc> [-Loc <lọc tên>] [-Ra] [-Bo doan,khoi,bang,ky] [-ChiNap]`: sinh `01_MAU_BIEN_BAN/*.docx` (18 file, O&M cũng .docx). Bảng thiết bị VLĐV → ô `{{BANG_IV}}`, `{{BANG_V}}`. Khối ký: thêm `{{X_KY_DON_VI}}` dưới tiêu đề, `{{X_DAI_DIEN}}` in đậm cuối ô (X = CDT/TC/GS).
- `04_KIEM_THU/doc_chu.ps1 -Vao -Ra`: xuất chữ .docx ra .txt để soát.

- `02_DU_LIEU_VAO/THONG_TIN_CONG_TRINH_MAU.xlsx`, `KHOI_LUONG_MAU.xlsx` (số liệu giả) do `03_SCRIPTS/tao_excel_mau.ps1` sinh.
- `03_SCRIPTS/lap_hsnt.ps1 -KhoiLuong -ThongTin [-Ra] [-Mau]`: bỏ file theo hệ thống, xử lý khối {{#HE}}, dựng bảng VLĐV (cộng số lượng cùng vị trí + thiết bị qua các zone), điền ô, báo ô chưa điền.
- `04_KIEM_THU/chay_thu.ps1`: ca đủ hệ thống (7 kiểm) + ca bỏ SPRINKLER, BOM (3 kiểm) ĐẠT (17/12). Soát bản in 1.2 VLĐV: đúng bố cục, khối ký 3 bên.
- README, skill `tkpccc-hsnt`, dòng bảng module CLAUDE.md, STRUCTURE, .gitignore O&M.

- 18/12 (người dùng gửi form thật): KHOI_LUONG_MAU.xlsx đổi sang form "THỐNG KÊ THIẾT BỊ PCCC" của người dùng (HẠNG MỤC | STT | TÊN THIẾT BỊ | các khu | TỔNG;
  CHỮA CHÁY tự tách vách tường / sprinkler / bơm theo tên). `doc_ban_ve.ps1` đọc PDF hoàn công (pdftotext) ⇒ THONG_TIN_TU_BAN_VE.xlsx; `lap_hsnt -BanVe`.
  Khối ký: tên đơn vị bỏ thụt lề âm, tên người ký căn giữa, dòng bảng ký không tách trang. Chạy thật công trình Bao Bì Anh Trị (Nhà xưởng bao bì) đạt, không sót ô.
  Kiểm thử 3 ca đạt (ca 3 cần `-BanVe <pdf>`).
## BÀI HỌC (đừng lặp)
- Đường dẫn từ Join-Path là PSObject: đưa thẳng vào Word COM (SaveAs2/Open) thì TREO. Luôn `[string]$path`.
- PowerShell không phân biệt hoa thường: `$q` trùng `$Q`, `$vai` trùng `$VAI` (lặp lại 18/12!). Đặt tên biến khác hẳn.
- pdftotext không mở đường dẫn có dấu ⇒ chép PDF sang %TEMP%. Regex Multiline `$` vướng `\r` ⇒ bỏ `\r` khỏi chữ PDF trước.
- `-ne`/`-eq` coi 2 kiểu Unicode là bằng nhau ⇒ dùng `[string]::Equals(...,Ordinal)`.
- Văn bản mẫu trộn Unicode dựng sẵn và tổ hợp (trong cùng 1 cụm) ⇒ chạy Dung-San trước mọi luật.
- Đoạn cuối trong ô bảng không `Range.Delete()` được ⇒ xoá chữ rồi xoá dấu kết đoạn phía trước.
- Chạy thử Word COM bằng `Start-Process powershell ... -RedirectStandardOutput` + `WaitForExit(timeout)` rồi kill WINWORD mình mở (StartTime gần đây), tránh treo phiên.


## VIỆC KẾ
1. Người dùng soát 4 biên bản mẫu đã gửi (1.2, 1.6, 2.1, Báo cáo KQ) của `12_KET_QUA/HSNT_Nhà xưởng bao bì/`; sửa theo góp ý.
2. Còn biết: danh xưng Ông/Bà không đọc được từ PDF (mặc định Ông); NGAY_NT không có trên bản vẽ; QUY_MO chỉ có diện tích sàn khu có bảng tính bình
   (thiếu tầng 2 nhà phụ trợ, số tầng, chiều cao); tên người ký trong bảng ký lệch dòng nhau (mẫu gốc); số/chữ mục nhảy cóc khi bỏ mục; 2.1 tường thuật trộn báo cháy + đèn.
3. Có thể: đọc zone thật từ sơ đồ nguyên lý báo cháy (hiện câu báo cháy chia theo khu, không theo zone).