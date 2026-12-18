# 00 — Mẫu file tri thức của một phép tính

Mỗi phép tính `NN_TEN/` có MỘT file `01_TRI_THUC_TINH/NN_TEN.md` cùng số, viết theo khuôn dưới. File đó là:
- nội dung nút **?** của phép tính trong plugin (bảng Tính toán PCCC đọc và hiện file này);
- nguồn công thức + căn cứ DUY NHẤT của mã `NN_TEN/cad/Tinh*.cs` (mã ghi mã căn cứ `[C1]`, `[C2]`... khớp mục 9);
- nguồn ca thử của `04_KIEM_THU_TINH/` (mục 7).
Sửa công thức: sửa file tri thức trước, rồi sửa mã cho khớp, chạy `04_KIEM_THU_TINH/thu_tinh_toan.ps1`.

Luật viết (người dùng dặn 01/12, `../CLAUDE.md`):
- Trị số quy chuẩn chép NGUYÊN VĂN, kèm nguồn: file trong `01_TRI_THUC/`, `02_DIEU_KHOAN/` gốc repo (đường dẫn + dòng), hoặc kho FP (id + mức tin cậy).
  Không viết theo trí nhớ. Chưa có nguyên văn: ghi `CHƯA CÓ NGUYÊN VĂN` + văn bản, điều cần bổ sung; plugin không dùng trị số đó (để người dùng nhập).
- Hệ số kỹ thuật không có trong quy chuẩn (vật lý, giả thiết mô hình) ghi rõ là GIẢ THIẾT + nguồn tham khảo, để người dùng sửa được trong bảng nhập.
- Excel tham khảo (`D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel`) chỉ để đối chiếu, không phải căn cứ.

---

# NN — <Tên phép tính>

## 1. Dùng khi nào
Phạm vi, khi nào bắt buộc phải tính (căn cứ `[Cx]`).

## 2. Cách dùng trong AutoCAD
1. Lệnh `PCCC_TINHTOAN` → thẻ <tên> (hoặc lệnh riêng nếu có) → **Quét vùng**.
2. Quét chọn trên bản vẽ: đối tượng nào được đọc (layer, block / mã thiết bị, chữ tên phòng, polyline, ống...).
3. Kiểm bảng tham số: cột **Nguồn** cho biết số lấy từ Bản vẽ / Nhập tay / Mặc định theo căn cứ; sửa số cần thiết → **Tính**.
4. **Ghi bảng** (bảng kết quả lên bản vẽ) · **Thuyết minh** (HTML in ra PDF) · **Mô phỏng** (nếu có: bản đồ màu, biểu đồ).

## 3. Số liệu vào
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|

## 4. Công thức từng bước
### Bước 1 — <tên bước>
`ký hiệu = công thức` (đơn vị). Ý nghĩa ký hiệu. Căn cứ `[C1]`.

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Kiểm | Điều kiện đạt | Căn cứ |
|---|---|---|

## 6. Cách đọc kết quả
Bảng kết quả, thuyết minh, hình mô phỏng đọc thế nào; KHÔNG ĐẠT thì sửa gì.

## 7. Ví dụ tính tay (dùng làm ca thử)
Số vào → từng bước → kết quả, làm tròn như plugin.

## 8. Giới hạn, giả thiết
Trường hợp plugin không xử lý; giả thiết mô hình.

## 9. Căn cứ (trích nguyên văn)
- `[C1]` <văn bản, điều / mục / bảng> — "<trích nguyên văn>" — nguồn: <đường dẫn:dòng> hoặc <FP id, mức tin cậy>.

## 10. Đối chiếu Excel tham khảo (nếu có)
File nào, công thức nào đúng / sai so với căn cứ, plugin làm khác ở đâu.
