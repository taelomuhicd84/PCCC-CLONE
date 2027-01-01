# Học từ bộ bản vẽ mẫu: hệ báo cháy địa chỉ (02/01/2027)

Nguồn: 1.030 bản vẽ DWG của 52 công trình (karaoke, phòng khám, nhà xưởng, cơ sở lưu trú, trường học), máy đọc hết rồi soát hình với bảng ký hiệu của chính bản vẽ đó.
Con số "n công trình" là số đếm được, không phải luật. Trị số luôn theo quy chuẩn (`07_CAD/02_LUAT_VE/LUAT.md`), không theo bản mẫu: nhiều hồ sơ cũ còn ghi TCVN 5738.
Luật đi dây do người dùng dạy nằm ở `../ve/tu-duy-di-day-di-ong.md` mục 2 và `../ve/bao_chay/day_zone.md`; ở đây chỉ ghi điều mới.

## 1. Nhận ra hệ địa chỉ trên bản vẽ
- Tủ ghi `LOOP` ("02 LOOP", "4 LOOPS") hoặc chữ "địa chỉ" ⇒ hệ địa chỉ. Tủ ghi `ZONE`, `KÊNH` ⇒ hệ thường. Hình tủ giống nhau ở cả hai loại.
- Có module ZM ⇒ tủ địa chỉ, còn đầu báo sau ZM là loại thường.
- 22/52 công trình có nhắc hệ hoặc thiết bị địa chỉ: nhà xưởng 16/30, lưu trú 3/8, karaoke 1/9. Phòng khám, trường học chỉ có 5 công trình, chưa đủ để kết luận. Hệ thường trong mẫu hay có 8 tới 15 zone.

## 2. Ký hiệu
Không có quy ước chung cho dấu "địa chỉ": mỗi đơn vị một kiểu, chỉ bảng ký hiệu mới nói chắc. Thư viện chọn MỘT dấu cho cả bộ: **khung vuông có chữ A ở góc dưới phải** = địa chỉ; đầu báo thường là vòng tròn, chuông đèn thường để trần. Phải có chữ A vì nhiều ký hiệu khác cũng khung vuông. Module không ghi A: chỉ hệ địa chỉ mới dùng module.

| Thiết bị | Cách gặp nhiều nhất | Ghi chú |
|---|---|---|
| Đầu báo khói, nhiệt địa chỉ | ô vuông nét gấp khúc / nhiệt kế; ô vuông bao vòng tròn S, H; vòng tròn kèm chữ A nhỏ | có đơn vị làm ngược: loại thường thêm chữ C |
| Module | hộp chữ nhật ngang, hai chữ ở giữa: MM giám sát (7 công trình), CM điều khiển (8), ZM nối đầu báo thường (5), I/O vào ra (4), RM rơ le (2), ISO hoặc IM cách ly (3) | không nơi nào vẽ module bằng vòng tròn |
| Nút ấn địa chỉ | ô vuông chữ M | chữ M một mình chưa nói là địa chỉ, bảng ký hiệu phải ghi |
| Chuông, còi đèn địa chỉ | KHÔNG bản vẽ nào có | hệ địa chỉ vẫn dùng chuông, còi đèn thường, điều khiển qua CM |
| Tổ hợp địa chỉ | nút, chuông, đèn xếp sát nhau thành một cụm | 1 công trình, 452 lần |
| Giám sát van, công tắc dòng chảy, mức nước | ký hiệu thiết bị nối nét gập xuống hộp MM | 2, 2, 3 công trình |
| Tủ phụ | SFACP, ASCP trên hộp gạch chéo | 2 công trình, hai kiểu |
| Chống nổ | chữ EX hoặc IS nhỏ cạnh ký hiệu | 3 công trình |
| Cuối đường dây | điện trở chữ nhật hai chân gập (11 công trình), chữ Ω (7) | chỉ ở cuối zone thường (kể cả sau ZM) và cuối đường chuông; vòng loop không có |

Hình thư viện là ĐỀ XUẤT, người dùng đổi được. Không có mẫu nào: BC_LUA_DC, BC_CAP_NHIET, BC_HOP_MODULE, BC_CHUONG_DC, BC_COI_DEN_DC, DEN_FIRE. Chỉ 1 tới 2 công trình có: BC_R2ML, BC_LUA, BC_BEAM_DC, BC_HUT, BINH_KE, SPR_VAN_KT, FOAM_DAU.
Chữ FIRE trong mẫu là **đèn chỉ thị ngoài nhà** (đặt cạnh cửa chính, nối tủ báo cháy), không phải đèn báo vị trí họng nước.

## 3. Sơ đồ nguyên lý
**Nhà nhiều tầng** (thao tác `so_do` `he:"bc_dc"` vẽ theo kiểu này):
- Tầng xếp từ dưới lên, mỗi tầng một vạch sàn mảnh, tên tầng ở đầu trái. Trục đứng có một hộp kỹ thuật mỗi tầng; từ hộp ra một vòng chữ nhật mảnh, nhãn `LOOP n` ở cuối phải.
- Mỗi loại thiết bị MỘT ký hiệu trên vòng, số lượng ghi ngay phía trên. Không vẽ từng cái.
- Module có thiết bị ngoài thì kéo nhánh xuống: van giám sát, thang máy, quạt tăng áp, quạt hút khói, tủ điện tổng, âm thanh. ZM kéo nhánh đầu báo thường, cuối nhánh có điện trở.
- Đường 24 V cho chuông đèn nét đậm, màu khác, chạy cạnh trục loop, rẽ T qua CM từng tầng.
- Góc dưới trái: khung phòng trực gồm tủ trung tâm (số loop), nguồn 220 VAC, ắc quy, tiếp địa, truyền tin. Luôn có một loop dự phòng để trống đầu.

**Nhà xưởng nhiều khối:** mỗi khối nhà một hộp mảnh có tên khối ở trên, xếp ngang. Loop đi qua hộp nối ở đầu mỗi khối rồi quay về tủ; mỗi khối một bộ cách ly (ISO) ở chỗ loop vào. Nhóm đầu báo tia chiếu thường vẽ qua ZM, ghi `xN` cạnh từng nhóm. Tủ đặt ở nhà bảo vệ.

**Hệ thường nhà nhỏ** (khác `so_do` `he:"bc"` ở chỗ tủ vẽ to): tủ bên trái có màn hình, bộ sạc, ắc quy; mỗi zone một đường ngang, trên đường ghi `ZONE n`, dưới đường ghi loại dây; thiết bị là một ký hiệu kèm `X7`; cuối đường có điện trở rồi tên tầng; đường cuối cùng là zone dự phòng.

## 4. Việc rút ra cho plugin
- `so_do` địa chỉ vẽ theo mục 3, nhận số đếm từng tầng, trả số địa chỉ từng loop.
- `day_bc` `he:"dia_chi"` đi vòng loop, module, đường 24 V; chuông và còi đèn mặc định là loại thường qua CM.
- Bảng ký hiệu (`bang`) phải ghi đủ chữ "địa chỉ" ở tên thiết bị, vì hình không đủ nói.
- Chưa có mã: module giám sát van, mức nước, công tắc dòng chảy vẽ liền một cụm; nút xả khí (MR), nút hoãn xả khí (AS) có mã `KHI_NUT_XA`, `KHI_NUT_HOAN` nhưng hình chưa theo mẫu.
