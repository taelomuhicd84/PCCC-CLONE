# Học từ bộ bản vẽ mẫu: hệ báo cháy địa chỉ (02/01/2027)

Nguồn: 1.052 bản vẽ DWG của 64 công trình (karaoke, phòng khám, nhà xưởng, cơ sở lưu trú, trường học), máy đọc hết rồi soát hình với bảng ký hiệu của chính bản vẽ đó. "Đợt hai" là 12 công trình đọc sau cùng (10 nhà xưởng, 2 cơ sở lưu trú; 10 công trình có báo cháy), "bộ đầu" là 52 công trình còn lại.
Con số "n công trình" là số đếm được, không phải luật. Trị số luôn theo quy chuẩn (`07_CAD/02_LUAT_VE/LUAT.md`), không theo bản mẫu: nhiều hồ sơ cũ còn ghi TCVN 5738.
Luật đi dây do người dùng dạy nằm ở `../ve/tu-duy-di-day-di-ong.md` mục 2 và `../ve/bao_chay/day_zone.md`; ở đây chỉ ghi điều mới.

## 1. Nhận ra hệ địa chỉ trên bản vẽ
- Tủ ghi `LOOP` ("02 LOOP", "4 LOOPS") hoặc chữ "địa chỉ" ⇒ hệ địa chỉ. Tủ ghi `ZONE`, `KÊNH` ⇒ hệ thường. Hình tủ giống nhau ở cả hai loại.
- Có module ZM ⇒ tủ địa chỉ, còn đầu báo sau ZM là loại thường.
- 29/64 công trình có nhắc hệ hoặc thiết bị địa chỉ: nhà xưởng 22/40, lưu trú 4/10, karaoke 1/9. Phòng khám, trường học chỉ có 5 công trình, chưa đủ để kết luận. Hệ thường trong mẫu hay có 8 tới 16 zone; van giám sát một zone riêng (3/3 công trình đợt hai).
- Tủ địa chỉ thường là hệ LAI: 7/7 công trình đợt hai dùng đầu báo thường sau ZM; nối thẳng vào loop chỉ có nút ấn địa chỉ (5/7) và đầu báo địa chỉ ở nhà phụ nhỏ (2/7).
- Tên block có chữ DC chưa chắc là thiết bị địa chỉ (một tủ 15 kênh dùng nút tên `NUT NHAN DC`): xét theo tủ và bảng ký hiệu.

## 2. Ký hiệu
Không có quy ước chung cho dấu "địa chỉ": mỗi đơn vị một kiểu, chỉ bảng ký hiệu mới nói chắc. Thư viện chọn MỘT dấu cho cả bộ: **khung vuông có chữ A ở góc dưới phải** = địa chỉ; đầu báo thường là vòng tròn, chuông đèn thường để trần. Phải có chữ A vì nhiều ký hiệu khác cũng khung vuông. Module không ghi A: chỉ hệ địa chỉ mới dùng module.

| Thiết bị | Cách gặp nhiều nhất | Ghi chú |
|---|---|---|
| Đầu báo khói, nhiệt địa chỉ | ô vuông nét gấp khúc / nhiệt kế; ô vuông bao vòng tròn S, H; vòng tròn kèm chữ A nhỏ | có đơn vị làm ngược: loại thường thêm chữ C |
| Module | hộp chữ nhật ngang, hai chữ ở giữa: MM giám sát (12 công trình), CM điều khiển (14), ZM hoặc CZM nối đầu báo thường (12), I/O vào ra (6), ISO, IM hoặc IS cách ly (6), RM rơ le (2), R2ML điều khiển thiết bị ngoài, chuông đèn (đợt hai 2) | không nơi nào vẽ module bằng vòng tròn. Cùng chữ có nơi khác nghĩa, phải đọc bảng ký hiệu: I/O là cách ly (2 công trình), RM là giám sát van (1), IS nhỏ cạnh ký hiệu là chống nổ |
| Nút ấn địa chỉ | ô vuông chữ M | chữ M một mình chưa nói là địa chỉ, bảng ký hiệu phải ghi |
| Chuông, còi đèn địa chỉ | KHÔNG bản vẽ nào có | hệ địa chỉ vẫn dùng chuông, còi đèn thường, điều khiển qua CM |
| Tổ hợp địa chỉ | nút, chuông, đèn xếp sát nhau thành một cụm | 1 công trình, 452 lần |
| Giám sát van, công tắc dòng chảy, mức nước | ký hiệu thiết bị nối nét gập xuống hộp MM | 2, 2, 3 công trình |
| Tủ phụ | SFACP, ASCP trên hộp gạch chéo | 2 công trình, hai kiểu |
| Chống nổ | chữ EX hoặc IS nhỏ cạnh ký hiệu | 3 công trình |
| Cuối đường dây | điện trở chữ nhật hai chân gập (15 công trình, có nơi thêm chữ R), chữ Ω (13) | ở cuối zone thường, kể cả sau ZM; cuối đường chuông chỉ gặp ở bộ đầu, đợt hai 0/9; vòng loop không có |

Hình thư viện là ĐỀ XUẤT, người dùng đổi được. Không có mẫu nào: BC_LUA_DC, BC_CAP_NHIET, BC_HOP_MODULE, BC_CHUONG_DC, BC_COI_DEN_DC, DEN_FIRE. Chỉ 1 tới 2 công trình có: BC_R2ML, BC_LUA, BC_BEAM_DC, BC_HUT, BINH_KE, SPR_VAN_KT, FOAM_DAU.
Chữ FIRE phải nhìn hình đi kèm: trong khung chữ nhật, thường kèm chấm tròn hoặc tia, là **đèn chỉ thị ngoài nhà** (8/10 công trình đợt hai; cạnh cửa ra vào, nối tủ báo cháy, hệ địa chỉ qua một CM riêng); trong ô vuông có vạch chéo là **nút ấn** (5 công trình, 3 nơi loại thường, 2 nơi loại địa chỉ); FIRE hoặc F cạnh đèn báo phòng là bảng chữ của đèn đó (2 công trình). Không nơi nào là đèn báo vị trí họng nước. Nút địa chỉ còn gặp ô vuông bao vòng tròn (3 công trình).

## 3. Sơ đồ nguyên lý
**Nhà nhiều tầng** (thao tác `so_do` `he:"bc_dc"` vẽ theo kiểu này):
- Tầng xếp từ dưới lên, mỗi tầng một vạch sàn mảnh, tên tầng ở đầu trái. Trục đứng có một hộp kỹ thuật mỗi tầng; từ hộp ra một vòng chữ nhật mảnh, nhãn `LOOP n` ở cuối phải.
- Mỗi loại thiết bị MỘT ký hiệu trên vòng, số lượng ghi ngay phía trên. Không vẽ từng cái.
- Module có thiết bị ngoài thì kéo nhánh xuống: van giám sát, thang máy, quạt tăng áp, quạt hút khói, tủ điện tổng, âm thanh. ZM kéo nhánh đầu báo thường, cuối nhánh có điện trở.
- Đường 24 V lấy từ tủ hoặc bộ nguồn phụ đặt tại chỗ, nét đậm, màu khác, chạy cạnh trục loop, rẽ T vào CM, R2ML, I/O và cả ZM (6/7 công trình địa chỉ đợt hai; `so_do` chưa cấp cho ZM, I/O, chờ người dùng chốt). Module giám sát van: 4 công trình có rẽ vào, 2 không; giữ luật người dùng là chỉ nối vòng.
- Góc dưới trái: khung phòng trực gồm tủ trung tâm (số loop), nguồn 220 VAC, ắc quy, tiếp địa, truyền tin. Thường có một loop dự phòng để trống đầu (5/7 công trình địa chỉ đợt hai); tủ 1 loop hoặc dùng hết loop thì không có.

**Nhà xưởng nhiều khối:** mỗi khối nhà một hộp mảnh có tên khối ở trên, xếp ngang (nhiều khối thì hai ba hàng); loop rắn bò qua hộp nối ở đầu mỗi khối rồi quay về tủ. Trong hộp ba lớp: thiết bị ở trên, module nằm trên đường loop, đường 24 V ở dưới. Bộ cách ly ở HAI ĐẦU loop sát tủ (5/5 công trình đợt hai có vẽ cách ly), nhiều khối thì thêm giữa các cụm; mỗi khối một bộ chỉ gặp ở bộ đầu. Đầu báo thường, tia chiếu vẽ qua ZM, ghi `xN` cạnh từng nhóm. Tủ đặt ở nhà bảo vệ.

**Mặt bằng hệ địa chỉ:** module gom thành MỘT dải cạnh hộp đấu nối ở góc khối hoặc ở cột đầu vùng (5/7 công trình đợt hai), không rải theo thiết bị. Loop vào hộp, xuyên dải, men tường qua các nút địa chỉ rồi về hộp; cạnh hộp ghi loop nào của tủ (`VỊ TRÍ ĐẤU NỐI VỀ LOOP 1 TỦ TRUNG TÂM BÁO CHÁY`). Mỗi ZM một dây ra một khu hoặc một hàng đầu báo, điện trở ở đầu xa; còi một CM, đèn chỉ thị ngoài nhà một CM khác. Nút ấn thường có ZM hoặc zone riêng ở 4/7 công trình, còn `../ve/bao_chay/day_zone.md` cho chung dây với đầu báo: chờ người dùng chốt (TCVN 7568-14 5.10.2 cho chung khi nút đặt ở bên ngoài).

**Hệ thường nhà nhỏ** (khác `so_do` `he:"bc"` ở chỗ tủ vẽ to): tủ bên trái có màn hình, bộ sạc, ắc quy; mỗi zone một đường ngang, trên đường ghi `ZONE n`, dưới đường ghi loại dây; thiết bị là một ký hiệu kèm `X7`; cuối đường có điện trở rồi tên tầng; đường cuối cùng là zone dự phòng.

## 4. Việc rút ra cho plugin
- `so_do` địa chỉ vẽ theo mục 3, nhận số đếm từng tầng, trả số địa chỉ từng loop.
- `day_bc` `he:"dia_chi"` đi vòng loop, module, đường 24 V; chuông và còi đèn mặc định là loại thường qua CM.
- Bảng ký hiệu (`bang`) phải ghi đủ chữ "địa chỉ" ở tên thiết bị, vì hình không đủ nói.
- Đèn chỉ thị ngoài nhà chữ FIRE: mã `BC_CHI_THI_NGOAI`; `day_bc` và `so_do` nối sau CM như còi đèn thường. `DEN_FIRE` là đèn vị trí họng nước, `BC_CHI_THI` là đèn báo phòng, không dùng thay được.
- Chưa có mã: module giám sát van, mức nước, công tắc dòng chảy vẽ liền một cụm; nút xả khí (MR), nút hoãn xả khí (AS) có mã `KHI_NUT_XA`, `KHI_NUT_HOAN` nhưng hình chưa theo mẫu.
- Báo cháy dùng để mở hệ chữa cháy thì mỗi điểm cần 2 đầu báo thuộc 2 kênh hoặc 2 địa chỉ (TCVN 7568-14 5.13.2). Mẫu vẽ (1 công trình): mỗi vùng hai mạch, mỗi mạch một ZM, một màu dây, đầu báo hai mạch đặt cạnh nhau; hai ZM, R2ML mở van, RM giám sát van, hai nút ấn gom ở một cột.
