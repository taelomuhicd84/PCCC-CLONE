# dulieuthu: mọi bản vẽ và dữ liệu thử của dự án

Người dùng dặn 01/01/2027: mọi dữ liệu khi chạy dự án phải lưu trong thư mục dự án, để máy nhà và máy công ty cùng có. (Từ 29/12/2026 tới đó chỉ có phần nhận vùng báo cháy.)
**Bản vẽ của khách: chỉ nằm trên Google Drive, KHÔNG đưa lên GitHub** (repo công khai). `.gitignore` chặn cả thư mục, trừ `README.md` và `chep.py`.

`C:\TKPCCC_THU` trên mỗi máy chỉ là chỗ CHẠY, đây là chỗ LƯU; đường dẫn hai bên giống nhau: `C:\TKPCCC_THU\hocmau\...` ứng với `dulieuthu\hocmau\...`.
Không chạy thẳng ở đây vì dự án nằm trên ổ ảo của Google Drive: ghi khoảng 62 MB mỗi phút, không tạo được lối tắt (junction), bộ thử bóc khối lượng từng sập khi chạy trên đó; AutoCAD cũng chỉ nạp plugin thử từ thư mục tin cậy.

| Lúc nào | Lệnh, tại gốc dự án |
|---|---|
| Xong mỗi đầu mục, trước khi commit, trước khi dừng phiên | `python dulieuthu/chep.py vao` (chỉ thêm và cập nhật, không xoá gì) |
| Đầu phiên ở máy thiếu dữ liệu | `python dulieuthu/chep.py ra` |
| Muốn biết Google Drive đã tải xong chưa | `python dulieuthu/chep.py kiem` (ra "DU") |

Bỏ qua khi lưu: `.claude`, `__pycache__`, `node_modules` trong các bản chép mã, DLL của Autodesk. Tệp nào đã có trong dự án thì đừng chép thêm một bản vào `C:\TKPCCC_THU`, kẻo Drive chứa hai lần.
Lệnh không xoá gì, nên thư mục đã xong việc (`tkpccc_*`, bản chép mã trong `Temp/`) thì xoá ở cả hai nơi.

## Dùng trên máy khác
1. Máy cần có: Google Drive gắn ổ D: đúng đường dẫn dự án, AutoCAD 2021, Python 3, Git Bash, Node.
2. `python dulieuthu/chep.py kiem`, báo thiếu là Drive chưa tải xong, chờ rồi chạy lại. Ra "DU" thì `python dulieuthu/chep.py ra`.
3. Người dùng tự làm một lần: trong AutoCAD, lệnh `OPTIONS`, thẻ Files, mục Trusted Locations, thêm `C:\TKPCCC_THU\...` (có ba chấm để lấy cả thư mục con). Claude không tự đổi thiết lập này.
4. Gõ "chạy tiếp".

**Máy HQP-MRTIEN chưa lưu theo cách mới** (máy DESKTOP-QI52J7V đã lưu 01/01/2027). Sổ còn nhắc các thư mục `hk`, `el19`, `tg15`, `ta_mau`, `lc3112`, `Temp\bkl`, `Temp\ht3` của `C:\TKPCCC_THU` mà máy DESKTOP-QI52J7V và dự án đều không có. Phiên đầu tiên mở ở HQP-MRTIEN: chạy `chep.py vao`, xem đã có đủ các thư mục đó chưa, rồi sửa đoạn này.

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
| `DANH_SACH.tsv` | mã băm, dung lượng các tệp của `canh/`, `moc_T3/` |
| `hocmau/` | học bản vẽ mẫu (skill `tkpccc-hoc-ban-ve`): `boc/` kết quả bóc từng bản vẽ, `anh/` hình block, `to/` bảng hình, `ds.txt`, `hong.txt` |
| `goi_0201/` | 6 gói nén đồ đang thử của việc học bản vẽ mẫu, dừng 02/01/2027. Mở ra máy khác: `python dulieuthu/goi_0201/goi.py mo`; lưu lại trước khi rời máy: `goi.py dong` |
| `hk2/bd/` | nơi làm việc của block động (skill `tkpccc-block-dong`) |
| `pd/`, `fitting/`, `mau/` | dựng thử `PCCC_DONG.dwg`; bảng tra phụ kiện ống gió ASHRAE; bản vẽ mẫu lấy màu, kiểu nét |
| `Temp/` | bản chép mã đang sửa dở của các phiên |
| `tkpccc_*` | kết quả từng lượt chạy bộ thử plugin, xoá được |

Đã nằm sẵn trong dự án nên không chép lại: `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/` (đáp án bản đã duyệt, hình gửi người dùng), `07_CAD/04_KIEM_THU/file_cad_test/` (bản vẽ của cổng vùng).

## Việc mới
Tạo `C:\TKPCCC_THU\<tên việc>\`, ghi một dòng vào bảng trên; `chep.py vao` tự lưu, không phải khai. Riêng mốc mới trong `moc_T3`: thêm vào `NEN` của `chep.py` để nén thành gói.
