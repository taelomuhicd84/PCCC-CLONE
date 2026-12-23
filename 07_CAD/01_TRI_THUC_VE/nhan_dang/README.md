# 07_CAD/01_TRI_THUC_VE/nhan_dang — ĐỌC bản vẽ (DWG hoặc PDF) ra dữ liệu

Mỗi file một đối tượng; sửa luật nhận dạng nào thì mở đúng file đó. Luật người dùng dặn có ngày; mã thực hiện ghi ở đầu mỗi file.

| File | Nhận gì |
|---|---|
| `luat_hien_hanh.md` | MỤC LỤC mọi luật vùng còn hiệu lực, mỗi luật một dòng, kèm bảng luật đã bỏ; đọc TRƯỚC `phong_vung.md` |
| `don_vi.md` | đơn vị bản vẽ (INSUNITS sai hoặc Unitless): đoán theo cửa có cánh, luật khổ cũ |
| `truc.md` | bóng trục, nét trục, khung trục; vùng chỉ trong trục ngoài cùng |
| `tuong_cot.md` | nét nào là tường, layer tường, hatch, cột theo hình (L1), kẹp mặt tường bỏ cột lồi, nội thất |
| `cua_thang_khu.md` | khép ô cửa, thang bộ, giếng / ô X, sảnh thang, WC, chữ khu (mái che, sân, hiện hữu, phòng bơm), hiên, hộp kỹ thuật |
| `phong_vung.md` | quy trình vùng (duyệt, xoá), luật vùng, plugin dựng phòng thế nào (Enter mọi phòng, bấm điểm) |
| `vung_diem_nut.md` | BỘ LOGIC vùng báo cháy đã train 07/12–10/12 (cách điểm nút, bản thử nut18, 6 bản vẽ): đọc nét, khép cửa, phòng, hành lang / sảnh, thông tầng X, bộ cờ + hồi quy |
| `train_vung_khoi_cung.md` | TƯ DUY TRAIN vùng khối cứng (12/12, file riêng, gộp khi train xong): quy trình một vòng train, chẩn đoán, 15 bẫy / bug đã gặp cho plugin + AI vẽ, việc chờ chốt — ĐỌC ĐẦU MỖI LẦN TRAIN VÙNG |
| `dam_khoang.md` | loại trần, kết cấu (mái kèo / sàn), dầm b x h, d = h − dày sàn, khoang vì kèo / dầm sàn |
| `ky_hieu.md` | block thiết bị có sẵn: `MA_VT`, `block_alias.json`, block tên lạ |
| `pdf.md` | PDF nhiều trang (mục lục), tỉ lệ, nhập nền, kiểm tỉ lệ bằng trục, lấy ký hiệu từ PDF mẫu |
