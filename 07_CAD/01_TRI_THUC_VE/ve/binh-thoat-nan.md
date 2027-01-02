# Bình chữa cháy và đường thoát nạn trên mặt bằng (thao tác `binh`, `duong_thoat`)

Mã: `07_CAD/09_PCCC/09_BINH_THOAT_NAN/cad/` (`Binh.cs`, `DuongThoat.cs`), lõi thuần `07_CAD/19_TINH_TOAN_PCCC/05_NEN_TANG_TINH/cad/TinhBinh.cs`, đường đi giữa lối đi `DuongTam.cs` cùng chỗ. Trị số ở `03_DU_LIEU/bo_tri_chuong_exit.json` (`binh_*`, `thoat_*`).
Nguyên văn: `01_TRI_THUC/10_BINH_DUNG_CU/tcvn7435-1-2004.md`, `01_TRI_THUC/10_BINH_DUNG_CU/qcvn10-2025-binh-dung-cu-co-gioi.md`, `02_DIEU_KHOAN/05_THOAT_NAN/MOD_tinh_toan_khoang_cach.md`. Tờ mẫu: `07_CAD/01_TRI_THUC_VE/mau/hoc-to-in-chi-tiet.md`.
Lối ra, cửa, hành lang nhận như đèn EXIT: `den-exit-su-co.md`.

## 1. Bình: cách làm
1. Có vùng `PCCC_VUNG` (chạy `rai_phong` trước). Gọi `binh` không có `loi_ra`: máy trả lối ra, phòng, nhắc định nghĩa mức nguy hiểm.
2. Gọi lại kèm `loi_ra` và `muc`. Khu nào mức khác thì thêm `khu`. Máy KHÔNG đoán mức: TCVN 7435-1:2004 3.12 tới 3.14 chỉ định nghĩa theo lượng chất cháy. Phòng tên kho, xưởng, sản xuất mà khai dưới mức cao thì máy nhắc.
3. Nhìn ảnh, xem `chua_phu`, `canh_bao`. Chỗ máy không treo được kệ thì đặt tay bằng `dat` mã `BINH_BOT` rồi gọi lại: bình có sẵn được giữ và tính vào số.

## 2. Bình: luật máy làm
| Việc | Luật | Căn cứ |
|---|---|---|
| Số bình | cộng (diện tích chia định mức) của các phòng trong một khu thông nhau, làm tròn lên | TCVN 7435-1:2004 Bảng 1 |
| Ít nhất | 2 bình mỗi tầng, tầng dưới 100 m² thì 1 | TCVN 7435-1:2004 7.2.2 |
| Khu ngăn nhau không có lối qua lại | tính và đặt riêng | QCVN 10:2025/BCA 2.6.3 |
| Chỗ đặt | cạnh lối ra, rồi tường hành lang, mặt cột, sau cùng trong phòng; không đặt sau cánh cửa, không đè chữ, thiết bị | QCVN 10:2025/BCA 2.6.4 |
| Quãng đường | đo theo đường đi thật từ mọi chỗ tới kệ gần nhất; quá mức thì thêm kệ dù đã đủ số | TCVN 7435-1:2004 Bảng 1 |
| Một kệ hai bình, kệ cuối thiếu một bình thì làm chẵn lên | ĐỀ XUẤT, 29/46 tờ mẫu; đổi bằng `moi_ke` | |
| Mỗi kệ một bảng tiêu lệnh | ĐỀ XUẤT; `tieu_lenh`:false thì bỏ | |
| Dự trữ | KHÔNG tự cộng; `du_tru`:10 thì cộng và vẽ luôn như các tờ mẫu | mẫu dẫn TCVN 3890:2023 5.1.1.5, kho chưa có nguyên văn |
| Hai kệ trong một phòng | không gần nhau dưới 5 m | ĐỀ XUẤT |

Diện tích là tổng lòng các phòng, hành lang, không kể tường, buồng thang, giếng. Muốn tính theo diện tích sàn thì khai `dt`. Ô nét kín không có vùng riêng nằm trong phòng vẫn tính là sàn, có nhắc.
Xưởng, kho: nét dầm, khung để hàng vẽ kín trên nền bị đọc thành tường, máy không tìm được đường đi thì báo, không vẽ bừa. Dọn các lớp đó khỏi bản chép rồi gọi lại.
Kệ vẽ bằng hai block `BINH_BOT` (hoặc một `BINH_BOT` một `BINH_CO2`) trong một khung, nên bóc khối lượng đếm đúng hai bình; kệ bóc theo số bình.

## 3. Đường thoát nạn
- Mỗi lối ra một tuyến, từ chỗ xa nhất trong các chỗ gần lối ra đó nhất. Tuyến đi giữa hành lang, L là tổng các đoạn đã vẽ.
- `tu`:`"diem_xa"` (mặc định) đo từ chỗ xa nhất trong phòng. `"cua"` đo từ tâm cửa phòng, chỉ dùng khi phòng ngăn cháy với đường thoát nạn (QCVN 06:2022/BXD 3.3.2).
- Phòng chỉ đọc được đường đi ở một góc (nét thừa chắn) thì không lấy làm chỗ xa nhất, báo tên phòng.
- Cửa phòng nào chưa có tuyến đi qua thì có một nhánh mũi tên nhập vào tuyến, không ghi L.
- Nhà nhỏ: nét mảnh, mũi tên đặc dài 0,7 m, vòng tròn đôi ở chỗ xa nhất. Xưởng, kho: `dai`:1200 vẽ dải hai nét, mũi tên rỗng, kích thước bề rộng (ĐỀ XUẤT theo tờ mẫu).
- Giới hạn Phụ lục G phụ thuộc nhóm nhà, bậc chịu lửa, mật độ người: kỹ sư khai `gioi_han`, máy so và báo.

## 4. Chưa làm
- Máy không đọc số người, chưa ghi số người, chưa cộng L qua cầu thang bộ loại 2.
- Tủ phá dỡ, tủ mặt nạ chỉ đặt khi khai `pha_do`, `mat_na`; số lượng theo Phụ lục E, F QCVN 10:2025/BCA do kỹ sư tính.
