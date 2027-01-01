# EXIT, EXIT chỉ hướng, đèn sự cố, sơ đồ chỉ dẫn

Thao tác `den_exit` (mã: `07_CAD/19_TINH_TOAN_PCCC/17_DO_ROI_SU_CO/cad/BoTriExit.cs`), gọi hai bước giống `chuong_nut_den` (`bao_chay/chuong_nut_den.md`).
Phần thói quen rút từ hồ sơ mẫu là ĐỀ XUẤT, người dùng chưa chốt: `07_CAD/01_TRI_THUC_VE/mau/hoc-5-loai-cong-trinh.md` mục 4. Trị số và căn cứ từng số ở `03_DU_LIEU/bo_tri_chuong_exit.json`, không chép vào đây.

## Luật chắc chắn (TCVN 13456:2022)
- EXIT trên cửa: mọi lối ra vào buồng thang thoát nạn, lối ra trên đường thoát nạn, mọi cửa của phòng có từ hai lối ra (5.2.1).
- EXIT chỉ hướng: chỗ không nhìn thấy lối ra (5.2.2); hai biển kề nhau không quá trị số của 5.2.6, không kể biển tầm thấp.
- Đèn sự cố: chỗ phải có ở 5.1.1; độ rọi ở 5.1.2, tính bằng lõi phép tính 17 khi có thông số đèn. Máy không tự điền quang thông.
- Sơ đồ chỉ dẫn `DEN_SO_DO`: 5.2.9. Máy chỉ đặt khi `"so_do":true`; tầng có từ hai lối ra mà không khai thì nhắc.

## Cách máy chọn
- Đường tới lối ra chỉ đi trong hành lang, sảnh. Chỉ khi không còn đường nào khác mới tính xuyên phòng thường, kèm cảnh báo tên phòng.
- Chỗ rẽ: biển đặt trên mảng tường mà nhiều nhánh nhìn thấy nhất, mũi tên theo nhánh rút ngắn quãng đường nhiều nhất. Xong mà trong hành lang còn chỗ không thấy biển nào thì thêm biển.
- Hai khu không có đường đi nối nhau thì khoảng cách 5.2.6 kiểm riêng từng khu.
- Cửa ra chỗ trống ở tầng trên tầng trệt có thể là ban công, sân thượng: bước 1 trả `chac:false`, phải xác nhận rồi mới khai vào `loi_ra`.
- `loi_ra` khai lệch giữa ô rộng (mặt kính có một cánh cửa): EXIT nằm đúng chỗ đã khai, kèm cảnh báo.
- Vùng không tên mà hẹp dài thì máy đoán là hành lang, bước 1 liệt kê ở `hanh_lang_doan`. Thật ra là phòng thì khai `"la_phong":[[x,y],...]` ở cả hai bước.

## Chưa tự làm
Biển tầm thấp `DEN_EXIT_THAP` (5.2.3), EXIT chỉ hướng trong phòng lớn không có hành lang, đèn sự cố trong phòng lớn và buồng thang (xem phép tính 17).

Nguyên văn điều khoản: `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn13456-2022-nguyen-van.md`.
