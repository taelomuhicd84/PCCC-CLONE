# dulieuthu: bản vẽ và dữ liệu thử của việc nhận vùng báo cháy

Người dùng giao 29/12/2026: "đưa bản vẽ và dữ liệu thử vào trong folder dự án và tạo tên 1 thư mục là dulieuthu", để tài khoản khác, máy khác vẫn làm tiếp được.
**Bản vẽ của khách: chỉ nằm trên Google Drive, KHÔNG đưa lên GitHub** (repo công khai). `.gitignore` chặn cả thư mục, trừ `README.md` và `chep.py`.

Đây là bản chép. Bản làm việc vẫn ở `C:\TKPCCC_THU`, vì kịch bản ghi đường dẫn tuyệt đối tới đó và AutoCAD chỉ nạp plugin thử từ thư mục tin cậy. Đường dẫn giữ y như bên ổ C: `C:\TKPCCC_THU\moc_T3\...` ứng với `dulieuthu\moc_T3\...`.

## Dùng trên máy khác
1. Máy cần có: Google Drive gắn ổ D: đúng đường dẫn dự án, AutoCAD 2021, Python 3, Git Bash, Node.
2. Tại gốc dự án: `python dulieuthu/chep.py kiem`. Ra "DU" thì đi tiếp; báo thiếu là Drive chưa tải xong, chờ rồi chạy lại.
3. `python dulieuthu/chep.py ra`: chép và bung về `C:\TKPCCC_THU`. Tệp đã có mà khác thì giữ nguyên và báo tên, không đè.
4. Người dùng tự làm một lần: trong AutoCAD, lệnh `OPTIONS`, thẻ Files, mục Trusted Locations, thêm `C:\TKPCCC_THU\...` (có ba chấm để lấy cả thư mục con). Claude không tự đổi thiết lập này.
5. Gõ "chạy tiếp".

Cùng máy này, chỉ đổi tài khoản Claude: không cần làm gì, `C:\TKPCCC_THU` vẫn còn.

## Có gì
| Ở đây | Là gì |
|---|---|
| `moc_T3/gop24/ho_so/` | 7 bản vẽ hồ sơ thật (41 mặt bằng, 510 đầu báo); `nguon.json` ghi mã nào là công trình nào (chưa ghi `xn1`) |
| `moc_T3/gop24/dau24.json`, `khung24.json` | đáp án: chỗ kỹ sư đặt đầu báo, khung từng mặt bằng; `cham24.py` chấm |
| `moc_T3/dieu_phoi/chon/`, `moc_T3/tuchon/moi/` | bản vẽ của 17 mặt bằng đã duyệt và 49 khung |
| `moc_T3/gop30.zip` | thư mục làm việc của việc kế: mã nền, kịch bản |
| `moc_T3/gop29.zip` | số để so của bản đang cài (`ra_q2`, `duyet_q2`, `khung_q2`) |
| `moc_T3/gop27.zip`, `gop28.zip` | 246 hình thử ngược, mã lần thử thang rộng (`src_dll10`) |
| `moc_T3/gop14.zip` | bản sửa quét khung lớn, chờ người dùng trả lời |
| `moc_T3/gop24.zip`, `gop26.zip`, `ghi_chep.zip` | nhật ký đọc đầu báo; dữ liệu ghế ô tô; đề bài, báo cáo soát, hình thử các mốc cũ |
| `canh/` | chương trình canh máy, xếp hàng việc nặng (có mã nguồn `.cs`) |
| `DANH_SACH.tsv` | mã băm, dung lượng từng tệp |

Đã nằm sẵn trong dự án nên không chép lại: `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/` (đáp án bản đã duyệt, hình gửi người dùng), `07_CAD/04_KIEM_THU/file_cad_test/` (bản vẽ của cổng vùng).
Không có ở đây: dữ liệu bóc khối lượng (`C:\TKPCCC_THU\Temp\bkl`, `Temp\ht3`), của việc khác.

## Giữ cho mới
Xong mỗi mốc: thêm thư mục mốc vào `NEN` trong `chep.py`, rồi `python dulieuthu/chep.py vao` (khoảng 2 phút). Máy thiếu thư mục nguồn thì lệnh dừng, không đè bản tốt.
