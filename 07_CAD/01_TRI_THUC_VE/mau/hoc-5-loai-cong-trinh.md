# Học từ bộ bản vẽ mẫu: năm loại công trình vẽ báo cháy, EXIT khác nhau thế nào (02/01/2027)

Nguồn: cùng bộ 64 công trình với `hoc-bao-chay-dia-chi.md`; phần bố trí xem tận ảnh 14 tờ mặt bằng và đo khoảng cách ở 9 công trình. "4/4" là 4 trên 4 công trình xem được.
Đây là THÓI QUEN của kỹ sư, chưa phải luật: luật người dùng đã chốt nằm ở `../ve/`. Trị số quy chuẩn ở tệp nguyên văn, không lấy theo mẫu.

## 1. Khác nhau theo loại công trình

| | Karaoke | Phòng khám, trường học | Nhà xưởng | Cơ sở lưu trú |
|---|---|---|---|---|
| Đầu báo | nhiệt ở cả phòng hát và hành lang; khói ở sảnh, phòng kỹ thuật | khói | khói điểm là chính (8/8 nhà xưởng đợt hai), nhiệt ở nhà xe, nhà ăn, phòng bơm, máy phát; bộ đầu hay dùng nhiệt hoặc tia chiếu; lưới đều theo nhịp cột, mái kèo thì mỗi bước một hàng giữa hai vì kèo (bộ đầu hai hàng) | khói mỗi phòng một cái, hành lang một hàng |
| Chuông | một cái TRONG mỗi phòng hát, cạnh cửa (4/4), cộng cái đi cặp nút | chỉ đi cặp nút | chuông + đèn chớp đi cặp nút | còi đèn đi cặp nút ở hành lang |
| Đèn báo phòng | ngoài mỗi cửa phòng (4/4) | ngoài mỗi cửa phòng | khu xưởng trống không có, phòng có vách vẫn đặt ở cửa (7/8 nhà xưởng đợt hai); thêm đèn chỉ thị ngoài nhà kèm chữ FIRE cạnh các cửa ra vào (7/8) | ngoài mỗi cửa phòng |
| Nút ấn | hai đầu hành lang, sảnh, thêm giữa khi hành lang dài | cạnh cầu thang, lối ra | cạnh từng cửa ra hai bên nhà, thêm cột giữa khi nhà rộng | một cái mỗi tầng, cạnh cầu thang |
| Zone | một dãy phòng một zone | một tầng một zone | mỗi zone hoặc ZM là một khu có vách, 2 tới 4 bước cột, hoặc một hàng đầu báo suốt nhà; thường 16 tới 24 đầu (đợt hai 2 nơi tới 27, 30, vượt mức 25 của người dùng); khoanh mây từng zone, ô chữ ghi diện tích và số đầu; hệ địa chỉ thường mỗi ZM một vùng, ghi `VÙNG PHÁT HIỆN CHÁY n, S=... m2` trên mặt bằng hoặc ở hình phân vùng riêng (4/7) | một tầng một zone |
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
Thao tác `chuong_nut_den`, `den_exit`. Các số dưới đây sửa ở `03_DU_LIEU/bo_tri_chuong_exit.json` (khoá có `de_xuat`), không phải sửa mã. Điều khoản bắt buộc ở `ve/bao_chay/chuong_nut_den.md`, `ve/den-exit-su-co.md`.
1. **Nút ấn:** mỗi lối ra của tầng một nút, gắn tường phía người đi tới, cạnh mép cửa, phía không bị cánh cửa che; hai lối ra của cùng một chỗ cách nhau dưới 5 m dùng chung một nút. Phòng từ 100 m2 cũng xét quãng đường tới nút như hành lang.
2. **Chuông hoặc còi đèn:** luôn đi cặp nút, sát cạnh, cùng mặt tường; mã tổ hợp `BC_TOHOP` thì một khối thay cả hai. Phòng hát, phòng ngủ (nhận theo từ trong tên phòng) thêm một cái trong phòng, trên tường có cửa. Không đặt trong WC, kho, phòng kỹ thuật.
3. **Đèn báo phòng:** xét theo loại ĐẦU BÁO, không theo tủ. Đầu báo thường, kể cả sau ZM của tủ địa chỉ: đặt ngoài cửa mỗi phòng có đầu báo, trên tường phía hành lang, sát mép cửa, vì tủ chỉ hiện tới ZM chứ không hiện vị trí từng đầu (TCVN 7568-14 5.8.2.4.3 a, e; 6/7 công trình tủ địa chỉ đợt hai vẽ vậy). Phòng chỉ có đầu báo địa chỉ, phòng thông thẳng với lối đi: mặc định không đặt; cần thì `"den_phong":true`. Cửa nằm giữa vách kính: đèn lên tường đặc, cột gần nhất, xa cánh cửa quá 1 m thì kèm cảnh báo.
4. **EXIT:** ký hiệu ở phía người đi tới, sát tường, giữa ô cửa. Biển chỉ hướng ở chỗ rẽ, ngã ba; từ chỗ rẽ thấy ngay EXIT trên cửa thì không thêm. Mũi tên theo quãng đường ngắn nhất, hai phía xấp xỉ nhau thì dùng biển hai hướng.
5. **Đèn sự cố:** cạnh mỗi EXIT trên cửa; không khai thông số đèn thì rải dọc hành lang bước 8 m và cảnh báo chưa tính độ rọi.
6. **Sơ đồ chỉ dẫn:** mỗi lối ra một cái trên tường cạnh cửa.
