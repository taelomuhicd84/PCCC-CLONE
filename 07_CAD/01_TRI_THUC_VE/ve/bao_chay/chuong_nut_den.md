# Chuông, nút ấn, đèn báo phòng

Thao tác `chuong_nut_den` (mã: `07_CAD/09_PCCC/02_BAO_CHAY/cad/ChuongNutDen.cs`) tự đặt theo các luật dưới đây. Trị số, căn cứ và đề xuất nằm ở `03_DU_LIEU/bo_tri_chuong_exit.json`,
không chép vào đây. Ghi sau mỗi luật: **QC** = quy chuẩn, **ĐX** = đề xuất rút từ 9 hồ sơ mẫu, người dùng sửa được.

## Hai bước
1. Gọi không có `loi_ra`: máy không vẽ, trả các lối ra nó thấy (`chac` = false thì phải nhìn bản vẽ; `ly_do` ghi chữ, bậc thang nhìn thấy ngoài cửa), phòng kín có cửa, cảnh báo.
2. Gọi lại kèm `loi_ra` đúng của tầng: máy đặt thiết bị. Bắt buộc đã có vùng `PCCC_VUNG` (`rai_phong`). Gọi lại trên cùng chỗ: cái có sẵn được giữ, không đặt chồng.

## Nút ấn
- Mỗi lối ra của tầng một nút (QC: TCVN 7568-14 5.10.1), gắn tường phía người đi tới, cạnh mép cửa, phía không bị cánh cửa che (ĐX). Trước nút để trống (QC: 5.10.4).
- Hai lối ra của cùng một chỗ gần nhau thì chung một nút (ĐX).
- Thêm nút tới khi mọi chỗ trong hành lang, sảnh, phòng lớn có đường đi tới nút, và hai nút kề nhau, đều không quá trị số của 5.10.3 (QC). Nút thêm vì khoảng cách không buộc gần lối ra.
- Nút ấn nằm trên dây tín hiệu (cùng đầu báo), đặt ở tường, cạnh cửa / lối ra; dời nút lên tuyến hoặc cho tuyến đi qua nút (người dùng 19/11). Nút ở tường gần đầu ra zone.

## Chuông, còi đèn
- Đi cặp nút: sát cạnh nút, cùng mặt tường (ĐX; 5.11.2.1 chỉ buộc nghe rõ ở mọi nơi, mức âm tính riêng ở phép tính 18). Mã tổ hợp `BC_TOHOP` thì một khối thay cả hai.
- Phòng cách âm, khu ngủ: thêm một chuông trong mỗi phòng có cửa, trên tường có cửa, phía trong (ĐX). Máy nhận theo từ trong tên phòng, hoặc `"chuong_phong":true` cho mọi phòng.
  Không chuông: WC, kho nhỏ, phòng tủ TTBC, lối đi, hành lang (trừ chuông đi cặp nút).
- Chuông không nằm trên dây tín hiệu: đi đường dây nguồn riêng, mạch cụt (`day_zone.md`).

## Đèn báo phòng
- Một đèn NGOÀI cửa mỗi phòng có đầu báo, trên tường phía hành lang, sát mép cửa (QC: liền kề cửa, 5.8.2.4.3 b; khoảng cách là ĐX).
- Dây từ đầu báo ra đèn được đi xiên, thẳng (`tuyen` `tia`, người dùng 19/11): mỗi đầu báo một nét, máy vẽ luôn.
- Hệ địa chỉ không đặt (QC: 5.8.2.4.3 e), cần thì `"den_phong":true`.

## Chưa tự làm
- Điện trở cuối: mỗi zone một cái, trong phòng cuối tuyến zone (`day_zone.md`).
- Tủ trung tâm: đặt tay bằng `dat`.
- Số đo mẫu: `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md` mục "Chuông, nút, đèn khung 5".

Nguyên văn điều khoản: `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md`.
