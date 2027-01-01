# Chuông, nút ấn, đèn báo phòng

Thao tác `chuong_nut_den` (mã: `07_CAD/09_PCCC/02_BAO_CHAY/cad/ChuongNutDen.cs`) đặt theo luật chắc chắn ở dưới, cộng thói quen rút từ hồ sơ mẫu.
Phần thói quen là ĐỀ XUẤT, người dùng chưa chốt: `07_CAD/01_TRI_THUC_VE/mau/hoc-5-loai-cong-trinh.md` mục 4. Trị số và căn cứ từng số ở `03_DU_LIEU/bo_tri_chuong_exit.json`, không chép vào đây.

## Hai bước
1. Gọi không có `loi_ra`: máy không vẽ, trả các lối ra nó thấy (`chac` = false thì phải nhìn bản vẽ; `ly_do` ghi chữ, bậc thang nhìn thấy ngoài cửa), phòng kín có cửa, cảnh báo.
2. Gọi lại kèm `loi_ra` đúng của tầng: máy đặt thiết bị. Bắt buộc đã có vùng `PCCC_VUNG` (`rai_phong`). Gọi lại trên cùng chỗ: cái có sẵn được giữ, không đặt chồng.

## Luật chắc chắn
- Nút ấn: gần khu vực lối ra của tầng (TCVN 7568-14 5.10.1), trước nút để trống (5.10.4). Đường đi tới nút và quãng giữa hai nút vượt trị số của 5.10.3 thì thêm nút; nút thêm không buộc gần lối ra.
- Chuông: nghe rõ ở mọi nơi (5.11.2.1), mức âm tính riêng ở phép tính 18.
- Đèn báo phòng: liền kề cửa ra vào (5.8.2.4.3 b), một đèn dùng chung cho các đầu báo trong phòng (5.8.2.4.3 d). Không buộc khi tủ trung tâm hiện được vị trí đầu báo, tức hệ địa chỉ (5.8.2.4.3 e).
- Dây từ đầu báo ra đèn báo phòng được đi xiên, thẳng (`tuyen` `tia`, người dùng 19/11).

## Chưa tự làm
- Điện trở cuối: mỗi zone một cái, trong phòng cuối tuyến zone (`day_zone.md`).
- Tủ trung tâm: đặt tay bằng `dat`.

Nguyên văn điều khoản: `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md`. Số đo mẫu: `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md` mục "Chuông, nút, đèn khung 5".
