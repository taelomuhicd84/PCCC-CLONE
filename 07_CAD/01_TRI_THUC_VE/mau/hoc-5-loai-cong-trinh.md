# Học từ bộ bản vẽ mẫu: năm loại công trình vẽ báo cháy, EXIT khác nhau thế nào (02/01/2027)

Nguồn: cùng bộ 52 công trình với `hoc-bao-chay-dia-chi.md`; phần bố trí xem tận ảnh 14 tờ mặt bằng và đo khoảng cách ở 9 công trình. "4/4" là 4 trên 4 công trình xem được.
Đây là THÓI QUEN của kỹ sư, chưa phải luật: luật người dùng đã chốt nằm ở `../ve/`. Trị số quy chuẩn ở tệp nguyên văn, không lấy theo mẫu.

## 1. Khác nhau theo loại công trình

| | Karaoke | Phòng khám, trường học | Nhà xưởng | Cơ sở lưu trú |
|---|---|---|---|---|
| Đầu báo | nhiệt ở cả phòng hát và hành lang; khói ở sảnh, phòng kỹ thuật | khói | nhiệt hoặc tia chiếu; lưới đều theo nhịp cột, hai hàng mỗi bước cột | khói mỗi phòng một cái, hành lang một hàng |
| Chuông | một cái TRONG mỗi phòng hát, cạnh cửa (4/4), cộng cái đi cặp nút | chỉ đi cặp nút | chuông + đèn chớp đi cặp nút | còi đèn đi cặp nút ở hành lang |
| Đèn báo phòng | ngoài mỗi cửa phòng (4/4) | ngoài mỗi cửa phòng | không có; thay bằng đèn chỉ thị ngoài nhà kèm chữ FIRE cạnh cửa chính | ngoài mỗi cửa phòng |
| Nút ấn | hai đầu hành lang, sảnh, thêm giữa khi hành lang dài | cạnh cầu thang, lối ra | cạnh từng cửa ra hai bên nhà, thêm cột giữa khi nhà rộng | một cái mỗi tầng, cạnh cầu thang |
| Zone | một dãy phòng một zone | một tầng một zone | mỗi zone 2 tới 4 bước cột, 24 đầu báo; khoanh mây từng zone, ô chữ ghi diện tích và số đầu | một tầng một zone |
| Ghi chú riêng | chuông có ở hành lang và trong phòng hát; khi cháy tự ngắt âm thanh phòng hát, liên động tủ điện | | ghi cao độ, bước khung; tủ ở nhà bảo vệ | tầng giống nhau vẽ MỘT mặt bằng "TẦNG 2, 3, 4, 5, 6", bảng ký hiệu có cột số lượng theo tầng |
| Trên cùng tờ | bảng ký hiệu, chi tiết lắp đầu báo dưới trần, bảng quy định đầu báo, ghi chú | bảng ký hiệu | bảng ký hiệu có cột số lượng, cấu tạo đầu báo | bảng tổng hợp: ký hiệu, tên, vị trí, số lượng |

## 2. Chuông, nút, đèn báo phòng: đo được gì
- Nút ấn sát tường phía hành lang, cạnh cửa, cách mép cửa 0,3 tới 1 m, phía không bị cánh cửa che. Chuông, còi đèn đặt ngay cạnh nút (dưới 1,2 m ở 5/8 công trình).
- Đèn báo phòng trên tường hành lang, sát cửa phòng, cách đầu báo gần nhất 1,7 tới 2,7 m; mỗi đầu báo trong phòng một nét thẳng (xiên được) ra đèn.
- Zone về tủ: đuôi dây kết thúc bằng mũi tên cờ, chữ `ZONE n VỀ TỦ TT BÁO CHÁY` nằm trên dây.
- Điện trở cuối dây ở đầu báo cuối zone, phía xa tủ, nằm trong phòng.

## 3. EXIT, đèn sự cố
- EXIT trên mỗi cửa ra, cửa buồng thang; đèn sự cố đứng ngay cạnh EXIT.
- Hành lang: EXIT có mũi tên chỉ hướng ở chỗ rẽ và giữa đoạn dài; đèn sự cố cách nhau 8 tới 16 m ở không gian lớn.
- Sơ đồ chỉ dẫn thoát nạn ở mỗi lối ra (mẫu nhà xưởng).
- Ba ký hiệu EXIT: mũi tên trái, phải, hai hướng. Bảng ký hiệu ghi cả ba chung một dòng.

## 4. Luật ĐỀ XUẤT đã đưa vào plugin, chờ người dùng chốt
Thao tác `chuong_nut_den`, `den_exit`: bước 1 tìm lối ra rồi dừng, bước 2 có `loi_ra` mới đặt. Trị số đề xuất nằm ở tệp dữ liệu trong `03_DU_LIEU/` (khoá `de_xuat`), sửa số ở đó, không phải sửa mã.
1. Mỗi lối ra của tầng một nút ấn; hai lối ra cách nhau dưới 5 m dùng chung một nút.
2. Chuông hoặc còi đèn luôn đi cặp nút. Phòng hát, phòng ngủ thêm một cái trong phòng.
3. Hệ thường: đèn báo phòng ngoài mỗi phòng kín có đầu báo. Hệ địa chỉ: mặc định không đặt, vì tủ đã hiện vị trí đầu báo.
4. EXIT: trên cửa ra, cửa buồng thang, cửa phòng có từ hai lối ra; trong hành lang đặt thêm biển chỉ hướng để không chỗ nào vượt cự ly quy chuẩn.
5. Đèn sự cố cạnh mỗi EXIT; không khai thông số đèn thì rải bước 8 m và cảnh báo chưa tính độ rọi.
