# Chuông, nút ấn, đèn báo phòng

Thao tác `chuong_nut_den` (mã: `07_CAD/09_PCCC/02_BAO_CHAY/cad/ChuongNutDen.cs`) đặt theo luật chắc chắn ở dưới, cộng thói quen rút từ hồ sơ mẫu.
Phần thói quen là ĐỀ XUẤT, người dùng chưa chốt: `07_CAD/01_TRI_THUC_VE/mau/hoc-5-loai-cong-trinh.md` mục 4. Trị số và căn cứ từng số ở `03_DU_LIEU/bo_tri_chuong_exit.json`, không chép vào đây.

## Hai bước
1. Gọi không có `loi_ra`: máy không vẽ, trả các lối ra nó thấy (`chac` = false thì phải nhìn bản vẽ; `ly_do` ghi chữ, bậc thang nhìn thấy ngoài cửa), phòng kín có cửa, cảnh báo.
2. Gọi lại kèm `loi_ra` đúng của tầng: máy đặt thiết bị. Bắt buộc đã có vùng `PCCC_VUNG` (`rai_phong`). Gọi lại trên cùng chỗ: cái có sẵn được giữ, không đặt chồng.

## Luật chắc chắn
- Nút ấn: gần khu vực lối ra của tầng (TCVN 7568-14 5.10.1), trước nút để trống (5.10.4). Đường đi tới nút và quãng giữa hai nút vượt trị số của 5.10.3 thì thêm nút, kể cả hành lang bên; nút thêm không buộc gần lối ra.
  Hai lối ra gần nhau chỉ dùng chung nút khi đi được từ cửa này sang cửa kia không quá hai lần `gop_loi_ra`. Khu trong phòng không có đường tới lối ra (phòng kính, ô thông tầng vẽ một nét) thì không thêm nút, chỉ cảnh báo kèm toạ độ; hành lang, sảnh bị vách một nét chia đôi thì phía kia vẫn có nút riêng kèm cảnh báo.
- Chuông: nghe rõ ở mọi nơi (5.11.2.1), mức âm tính riêng ở phép tính 18.
- Đèn báo phòng: liền kề cửa ra vào (5.8.2.4.3 b), một đèn dùng chung cho các đầu báo trong phòng (5.8.2.4.3 d). Không buộc khi tủ trung tâm hiện được vị trí đầu báo (5.8.2.4.3 e): máy xét từng phòng theo mã ĐẦU BÁO, không theo mã nút ấn.
  Đầu báo thường sau module ZM thì tủ chỉ biết tới zone, vẫn cần đèn; phòng chỉ có đầu báo `_DC` thì không. Phòng thông thẳng với lối đi, không vách, thì không đặt (5.8.2.4.3 a).
- Chỗ đặt: đo từ CÁNH CỬA thật, không từ cả ô kính; ô rộng không đọc được cánh thì theo điểm `loi_ra` đã khai, kèm cảnh báo cánh thật có thể lệch bao nhiêu. Kính không gắn được thiết bị: máy tìm tường đặc, cột gần nhất, quá `sat_cua` thì kèm cảnh báo khoảng cách, quá `tim_cho_trong` thì không đặt và báo. Cái có sẵn cũng đo lại và cảnh báo như cái mới.
- Máy nhận kính: layer có chữ KINH, GLASS, WINDOW, CUA SO; nét layer CUA, DOOR chạy dọc trong bề dày tường; nét liền bất kỳ nằm giữa hai mặt tường ở mảng không tô hatch (cửa sổ ba, bốn nét, khung hai nét có kính ở giữa). Còn sót: cửa sổ hai nét ở hai mặt tường trên layer khác trông y như tường không tô, phải soát ảnh.
- Tường vẽ một nét: nét liền trên layer có chữ TUONG, WALL, VACH, COT. Nét đứt, nét trong block chèn trên layer đóng băng, layer trục, tim, lỗ mở, hatch, vạch sơn, kích thước thì không phải tường. Layer của xref chỉ xét phần tên sau tiền tố. Lan can (LAN CAN, RAILING, HRAL, TAY VIN) và mép bậc thang không gắn được thiết bị; nút ấn không đặt trên bậc thang.
- Cửa của phòng: cửa ra lối đi, ô thấy cánh trước ô không cánh. Phòng giáp lối đi mà chỉ đọc được cửa sang phòng khác: tường ra lối đi đặc thì vẫn đặt ở cửa đó và cảnh báo; có ô kính, ô trống ra lối đi, hoặc phòng bên kia cũng chỉ có đúng cửa này để ra, thì không đặt đèn, chỉ cảnh báo. Đèn có sẵn tính cho cửa gần nó nhất, kể cả cửa của phòng được miễn đèn.
- Nút, còi, đèn nằm cùng phía với cửa: giữa cửa và thiết bị không có tường, vách kính, lan can, kể cả khi một vùng gộp cả hai bên vách.
- Bước 1, lối ra chưa chắc (`chac: false`): cánh lớn nhất hẹp hơn 0,65 m (có khi là cửa sổ mở quay), cửa mở ra chỗ vây kính.
- Gian quá rộng, giữa gian xa tường hơn cự ly của 5.10.3: máy không đặt thêm nút cách nút cũ trong cùng phòng dưới `gop_loi_ra`, báo chỗ còn thiếu kèm khoảng cách.
- Dây từ đầu báo ra đèn báo phòng được đi xiên, thẳng (`tuyen` `tia`, người dùng 19/11).

## Chưa tự làm
- Điện trở cuối: mỗi zone một cái, trong phòng cuối tuyến zone (`day_zone.md`).
- Tủ trung tâm: đặt tay bằng `dat`.

Nguyên văn điều khoản: `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md`. Số đo mẫu: `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md` mục "Chuông, nút, đèn khung 5".
