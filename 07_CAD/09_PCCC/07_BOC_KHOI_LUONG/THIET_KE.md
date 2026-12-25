# Bóc khối lượng — thiết kế (25/12/2026)

Người dùng giao: *"Bóc khối lượng bao gồm bóc luôn các thiết bị PCCC, dây tín hiệu dây nguồn (chống cháy và không chống cháy), ống chữa cháy, van tín hiệu, quạt hút khói tăng áp,
ống gió, nói chung là đầy đủ các mục của hệ thống PCCC. Lưu ý 1: phải làm 1 thư viện block mẫu và layer mẫu (có thể thay đổi được tên và thay đổi block của tôi vào block mẫu).
Lưu ý 2: hình như có build block mẫu rồi, hãy từ đó phát triển thêm."*

Nền có sẵn, KHÔNG viết lại: `05_THONG_KE/cad/BocKhoiLuong.cs` (`Duyet`, `MaThietBi`, `ChonKhu`), `15_THU_VIEN_BLOCK/01_PCCC` (`PCCC_Blocks.dwg`, `hinh_bc.json`), bảng `lop_day` của `CaiDat.cs`,
block ống gió `HK_*`, mạng ống của `10_THUY_LUC` (`TT_QuetMangOng`, `DungDoThi`).

## 1. Vì sao PCCC_BOC hôm nay không ra số trên hồ sơ thật (đo ở 30 bản vẽ thật)

| Nguyên nhân | Đo được | Cách xử lý |
|---|---|---|
| Ống, dây chỉ đếm ở layer tên đúng `PCCC_<mã>` | 0/30 bản dùng tên đó; 21/30 dùng bộ `$.1.FA-SMOKE`, `$.2.9DN25`… | bảng layer mẫu có cột mã + gán layer của bản vẽ + máy tự đoán |
| Thiết bị chỉ đếm khi có `MA_VT` hoặc tên block là mã | 0/30 bản | gợi ý mã theo từ điển, chữ trong block, bảng ký hiệu; người dùng nhận một lần |
| INSUNITS ghi Inches mà vẽ mm | 17/30 bản, dài gấp 25,4 lần | gọi `KiemDonVi` trước, in đơn vị, cho chọn lại |
| Nét mẫu layer dán trong model, bảng ký hiệu bị đếm | 23 nét mẫu dài 84–953 m, không bằng nhau, không cách đều; tới 27 % ký hiệu ở một bản | tự loại, in số đã loại, có nút lấy lại |
| Không có ống gió, quạt, van gió, dây đèn, phụ kiện bơm | thiếu 234 mã | thêm mã vào `vat_tu.json` |

## 2. Người dùng thấy gì

Lệnh `PCCC_KHOILUONG` (thẻ Thống kê): chọn vùng (toàn bộ / chọn / theo khu), máy quét, in tóm tắt, mở cửa sổ **Bóc khối lượng** không chặn AutoCAD, 5 thẻ:

1. **Khối lượng**: lưới nhóm theo hệ. Cột: Mục, Tên, Quy cách, ĐVT, từng khu, Máy đo, Cộng thêm, Hao hụt %, Dùng (gõ đè được), Đặt hàng, Cách lấy, Ghi chú. Nút: Bóc lại, Xem (tô sáng + phóng tới),
   Thêm dòng, Xuất Excel, Chèn bảng, Gửi web.
2. **Gán block**: mọi block trong bản vẽ + số lượng + ảnh + mã gợi ý + lý do; Nhận hết dòng chắc, chọn mã khác, bỏ gán.
3. **Block mẫu**: ảnh, mã, tên, block đang dùng; Lấy block của tôi thay mẫu, Đổi tên, Trả về mẫu, Chèn, Thay hết trên bản vẽ.
4. **Layer**: trên là layer mẫu (mã, tên, màu, kiểu nét: đổi được; nút Bộ tên `$.` / Bộ tên `PCCC_`, Tạo vào bản vẽ, Trả về mẫu), dưới là layer của bản vẽ (số nét, mét, mã gợi ý, Nhận).
5. **Quy ước**: hao hụt, cao lắp, cao tuyến, chừa đầu dây, quy tắc suy ra: bật tắt, sửa số, ghi rõ căn cứ hay "quy ước".

Không có AI trong luồng này: bấm một nút ra kết quả, số máy tự chọn đều in ra và gõ đè được.

## 3. Quyết định

- **Đ1. Một bộ đếm.** Mọi lệnh vẫn qua `Duyet`. `BoiCanh` thêm trường tuỳ chọn (mặc định null = y như cũ): `NhanMon` (`Action<Mon, Entity, Matrix3d, NguonMa>`: từng món kèm đối tượng gốc, ma trận ra Model, nguồn của mã), `OngGio` (móc nhận block ống gió), `Bo` (đối tượng loại trừ),
  `Doan` (`Func<Entity, string>`: máy đoán mã, dùng chung cho nét và block). `PCCC_BOC`, `PCCC_BANG`, `PCCC_GAN` giữ nguyên câu hỏi, dòng in, gói JSON gửi web.
- **Đ2. Mã vật tư là khoá bất biến**, tên block và tên layer đổi thoải mái. Không đổi tên, không xoá, không đổi `he` của mã cũ.
- **Đ3. Layer → mã**, theo thứ tự: gán riêng `layer|màu|kiểu nét` > gán riêng theo tên layer > bảng layer mẫu (`lop_day`, thêm cột thứ 6 `ma`) > `PCCC_<mã>` > máy đoán (chỉ `PCCC_KHOILUONG`, ghi "máy đoán").
- **Đ4. Block → mã**: gán đích danh ở cửa sổ (kèm dấu vân tay: chữ trong block + số đối tượng) > `MA_VT` > block của tôi thay mẫu, đúng vân tay hình lúc lấy (trùng tên mà khác hình thì coi là chưa gán, có câu nhắc) > `block_alias.json` `tên|trạng thái` > tên là mã > alias tên > máy đoán chắc (chỉ `PCCC_KHOILUONG`).
- **Đ5. Đồ của người dùng để file riêng, không commit** (repo công khai): `15_THU_VIEN_BLOCK/01_PCCC/PCCC_CUA_TOI.dwg` (block) và `mau_cua_toi.json` (ánh xạ, gán, quy ước đã sửa). Biến `TKPCCC_MAU_RIENG` đổi thư mục cho bộ thử.
  File mẫu gốc không bao giờ bị ghi đè, nên Trả về mẫu lúc nào cũng được.
- **Đ6. Mét ống một nguồn**: chiều dài nét. DN của từng nét lấy từ bộ quét thủy lực khi có (sửa tay > XData > chữ DN cạnh ống > layer), không thì theo layer; lệch nhau thì cảnh báo.
  Phụ kiện (co, tê, côn, nút bịt) đếm từ bậc nút của đồ thị; mặc định in một dòng lô, bật thì tách từng cái.
  **Nét kín** nằm thẳng trong Model trên layer ống, dây thì cộng (mạch vòng thật: hai bản mẫu bỏ nó thì thiếu 150–290 m) kèm câu báo số mét; nét kín trong block là hình vẽ, bỏ.
  **Nét trong block** mà mã do máy đoán thì không cộng, in số mét theo block (một bản mẫu có trang in dán vào, cộng thì thừa 10 km); người dùng gán layer hoặc layer có trong bảng thì cộng kèm câu báo.
  **Đầu phun** chưa ai gán mã: nhóm ký hiệu tròn không chữ (block cùng tên, hoặc vòng tròn rời cùng bán kính cùng layer) từ 8 cái, từ 70 % có tâm hoặc điểm chèn nằm trên nét ống (lệch không quá nửa cỡ ký hiệu,
  tối đa 0,3 m), cỡ 0,15–1,5 m, cách nhau không quá 5 m thì là đầu phun. Block trùng tên đầu phun trong từ điển mà khác hình thì từng cái phải nằm trên ống mới đếm. Hướng theo chữ trong bản vẽ, không rõ thì hướng xuống kèm câu nhắc.
  **Nét ống vẽ lặp** (ô "Bỏ bảng ký hiệu, tờ sơ đồ, chi tiết, nét vẽ lặp"): nét trùng khít nét khác (kể cả vẽ ngược chiều) chỉ tính một; từ 8 mảnh chép ra chỗ khác cùng một khoảng dời, bản gốc nối ống còn bản chép hở cả hai đầu
  thì bỏ bản chép. Tầng điển hình chép đủ cả mạng nên các nét vẫn nối nhau: giữ hết.
  **Chưa rõ cỡ, chưa rõ loại** (mã `ONG_CHUA_RO`, `DAY_CHUA_RO`, cố ý không có trong `vat_tu.json`): mỗi layer một dòng tô máy đoán ở mục ống, mục báo cháy; đúng số mét đo, không hao hụt, không vào quy tắc suy ra,
  gửi web thì báo tên dòng bị bỏ. Cáp điện, máng cáp, ống gió chưa rõ mã không thành dòng, chỉ có câu "Chưa cộng … m". Ống chính trên layer tên không nói gì được nhận khi từ 8 đầu ống nhánh đấu vào và các nét được đấu chiếm từ 70 % chiều dài layer.
  Layer chỉ ghi "báo cháy" mà trung bình dưới 2 m mỗi nét (theo nhóm layer, màu, kiểu nét; tên có chữ "dây", "tín hiệu" thì không xét) là ký hiệu vẽ tay: không cộng, chỉ báo số mét.
- **Đ6b. Ký hiệu không phải thiết bị thật** (cùng ô bật tắt, mỗi loại một câu kèm số): bảng ký hiệu từ ba hàng có block; bảng ký hiệu phần lớn vẽ nét rời thì nhận ký hiệu có chữ nằm trong cột từ ba tên thiết bị, ngay dưới tiêu đề
  KÝ HIỆU / GHI CHÚ / CHÚ THÍCH; ký hiệu rơi ở chỗ trống, quanh 50 m không có đối tượng nào; khung bảng kẻ vẽ nhờ layer ống. Hai mặt bằng của cùng một tầng (bản báo cháy và bản đèn, phương án cũ và mới) máy KHÔNG tự bỏ: chọn vùng hoặc chia Khu.
  Tờ không phải mặt bằng (`KlTo`: khung tờ + chữ tiêu đề SƠ ĐỒ NGUYÊN LÝ, KHÔNG GIAN, CHI TIẾT, MẶT CẮT, GHI CHÚ…): không đếm, in tên tờ, số ký hiệu, số mét; tờ còn chữ MẶT BẰNG, tờ không có khung hoặc không đọc được tiêu đề thì vẫn đếm. Dãy từ 4 ký hiệu khác mã, mỗi mã đúng một cái trên cả bản vẽ, đứng sát nhau (`KlLoaiTru.HangMau`) là ký hiệu mẫu.
  Cụm thiết bị lặp nguyên bố cục sau một phép dời mà tiêu đề không khác tầng (`KlLoaiTru.BanChep`): chỉ nhắc một câu, không bỏ. Cỡ van lấy theo ống đi qua tâm van, loại bơm và quạt theo chữ cạnh ký hiệu.
- **Đ7. Phần không vẽ** (đoạn đứng xuống thiết bị, chừa đầu dây, kéo từ đầu zone về tủ theo X/Y, đoạn trục giữa tầng) nằm ở cột **Cộng thêm**, tách khỏi số đo, có diễn giải. Chưa đủ số (chưa có cao trần, không thấy tủ) thì KHÔNG đoán, in câu nhắc.
  Riêng ống trục đứng chữa cháy giữa các tầng máy KHÔNG cộng vì không biết có mấy trục: từ hai khu có ống thì in một câu kèm chênh cao sàn lớn nhất, người dùng thêm bằng nút Thêm dòng.
- **Đ8. Hao hụt** có hai bộ, chuyển một nút: "Theo bảng của bạn" (mặc định: ống thép 20 %, dây 10 %, ống luồn 10 % vì bằng mét dây rồi nhân cùng hệ số, cáp nguồn 5 %, tôn 0 %, ống thép dẫn khí như ống thép; quy ước thêm: ống HDPE 20 %, dây tiếp địa, dây thoát sét 10 %) và "Theo định mức TT 38/2026"
  (0,5 % / 1 % / ống luồn nhựa 2 %, kim loại 0,5 % / cáp 1 % / 0 %; HDPE, dây tiếp địa, dây thoát sét chưa có số trong phần đã chép nên để 0). Hàng mét chưa có số hao hụt thì in câu "Chưa có quy ước hao hụt cho …"; sửa một số thì gọi là "Số bạn sửa". Bộ đang dùng in ở trang KHOI_LUONG của Excel. "Dùng" là khối lượng đo, "Đặt hàng" = Dùng × (1 + hao hụt), hàng đếm cái làm tròn lên.
- **Đ9. Ống gió** giữ đủ mét, chu vi, m², EI; in mét theo cỡ + phụ kiện đếm cái, đổi được sang m². Nguồn: block `HK_*` (XData), block người dùng khai tham số dài / rộng (nạp sẵn `duct1110`, `duct1120`), đọc cao ở chữ cỡ cạnh ống.
- **Đ10. Suy ra chỉ phần chưa có trên bản vẽ**, xét ở MỌI mục (bước quét không biết van, ống luồn thuộc hệ nào nên để ở mục mặc định của mã). Hàng đếm cái: có một cái là lấy số đếm, không suy ra thêm;
  đếm ít hơn tổng các quy tắc thì in câu nhắc, đủ thì chỉ ghi ở diễn giải. Hàng đo mét (ống luồn): suy ra = mét dây trừ mét ống luồn đã vẽ, dương mới ra dòng, luôn có câu nhắc; máng, thang cáp không phải ống luồn.
  Người dùng tự thêm dòng hay gõ đè ống luồn ở đúng mục đó thì giữ số của họ. Dòng suy ra ghi rõ "suy ra từ…", tắt được. Quy tắc là dữ liệu trong `03_DU_LIEU/khoi_luong.json`.
- **Đ10b. Số người dùng gõ không bao giờ bị giấu**: dòng thêm tay và dòng gõ đè vẫn in dù mã đó đang gộp vào dòng khác. Số gõ nhớ kèm đơn vị: đổi ống gió sang m² rồi về mét thì số mét trở lại.
  Gõ đè dòng tổ hợp chuông, đèn, nút rồi tách thì nút, còi đèn theo số gõ.
- **Đ11. Excel** ghi bằng .NET thuần, công thức sống, 4 sheet: `THONG_KE` (đúng form 13_HSNT), `KHOI_LUONG` (cột của nhà, theo hệ), `DIEN_GIAI`, `CANH_BAO`. Không có cột đơn giá.
- **Đ12. Chưa làm đợt này**: ký hiệu vẽ nét rời (trừ đầu phun tròn, xem Đ6), web hiện quy cách, mã ưu tiên 3 (bồn và bộ trộn bọt, chống sét chi tiết). Ghi ở mục nợ của TIEN_DO.
- **Đ13. Phần người dùng gõ** (số đè kèm đơn vị, hao hụt riêng, ghi chú, dòng thêm tay, vùng, khu) cất trong NOD của bản vẽ, khoá `TKPCCC_KHOI_LUONG`, ghi mỗi lần sửa, nạp khi bản vẽ chưa có phiên; chưa gõ gì thì không ghi gì. Đổi vùng bóc thì bỏ số đè (kê ra ở cảnh báo), còn lại giữ.
  Phiên nhớ dấu của bảng gán, layer mẫu lúc quét (`KL_DauGan`): dấu khác thì mở thẻ Khối lượng, xuất Excel, chèn bảng, gửi web đều tự bóc lại. File Excel người dùng đã lưu bằng Excel (trong zip có mục lạ so với thứ `KlXlsx` ghi) được cất thành `_cu_<ngày>_<giờ>.xlsx` trước khi ghi đè.

## 4. Chia file

`cad/` không có chữ `Autodesk` là file **thuần** (thử ngoài AutoCAD, 1 giây):

| File | Việc | Thuần |
|---|---|---|
| `cad/KlKieu.cs` | kiểu dữ liệu chung (HỢP ĐỒNG, chỉ phiên điều phối sửa) | có |
| `cad/KlDuLieu.cs` | đọc `vat_tu.json` + `khoi_luong.json` + `mau_cua_toi.json`, ghi phần người dùng | có |
| `cad/KlNhanDang.cs` | gợi ý mã theo layer, block, chữ; đọc DN, cỡ ống gió | có |
| `cad/KlTinh.cs` | gộp món thành dòng, quy tắc suy ra, hao hụt, giữ số gõ tay | có |
| `cad/KlDay.cs` | đoạn thêm của dây: đứng, chừa đầu, về tủ | có |
| `cad/KlOngGio.cs` | chu vi, m² ống gió và phụ kiện | có |
| `cad/KlOngGioNet.cs` | ghép ống gió vẽ hai nét, tìm chữ cỡ, phân hệ thuộc PCCC hay không | có |
| `cad/KlTo.cs` | nhận tờ và tiêu đề, không đếm trên sơ đồ, chi tiết | có |
| `cad/KlPhuKien.cs` | phụ kiện ống từ `MangOng` | có |
| `cad/KlLoaiTru.cs` | nhận bảng ký hiệu, dải nét mẫu layer | có |
| `cad/KlXlsx.cs` | ghi .xlsx, dựng 4 sheet | có |
| `cad/QuetKl.cs` | quét bản vẽ ra `Mon`, layer lạ, block lạ | |
| `cad/QuetGioKl.cs` | phần ống gió của lượt quét | |
| `cad/LenhKl.cs` | lệnh, hàm cho giao diện, thao tác spec `boc`, bảng trên bản vẽ | |
| `cad/MauKl.cs` | thư viện block của người dùng: thay, đổi tên, trả về, thay trên bản vẽ | |
| `cad/LopKl.cs` | layer mẫu: tạo, đổi tên, gán, bộ tên `$.` | |
| `ui/CuaSoKhoiLuong.cs` + `ui/The*.cs` | cửa sổ 5 thẻ | |

Chữ ký hàm giữa các file: xem chú thích trong `cad/KlKieu.cs`.

## 5. Lệnh

| Lệnh | Hỏi | Ra |
|---|---|---|
| `PCCC_KHOILUONG` | vùng [Tatca/Chon/Khu/Doituong] | quét, in tóm tắt, mở cửa sổ |
| `PCCC_KL_EXCEL` | không hỏi | file .xlsx cạnh bản vẽ, in dòng `[TKPCCC] XLSX …` |
| `PCCC_KL_BANG` | điểm, cao chữ | bảng khối lượng trên bản vẽ |
| `PCCC_KL_BLOCK` | [Gan/Nhanhet/Thay/Doiten/Trave/Thaybanve] | gán, thay block |
| `PCCC_KL_LAYER` | [Gan/Nhanhet/Doiten/Tao/Boten/Trave] | gán, đổi tên, tạo layer |

MCP: thao tác spec `boc` {hop, khu, excel, p}. `dem` giữ nguyên.
Bản vẽ đang ở thẻ layout: lệnh và `boc` vẫn đọc Model, in một câu; chỗ phải chọn trên bản vẽ (Chon, Khu, điểm đặt bảng) thì chuyển sang thẻ Model.

## 6. Nghiệm thu

1. Bộ thử thuần: từ điển nhận layer, chữ, DN đúng hết khoá `thu` của khảo sát; m² ống gió, phụ kiện, dây 60 m, quy tắc bơm khớp số tính tay.
2. accoreconsole: bản vẽ thử có đủ thiết bị, dây 4 loại, ống 3 cỡ, ống gió, quạt; số ra đúng từng dòng; đổi tên layer, thay block, đổi tên block xong bóc lại ra y số cũ.
3. Hồ sơ thật (máy này, không đưa vào repo): bóc bản vẽ có sẵn bảng khối lượng của người dùng, so từng dòng, giải thích dòng lệch.
4. `chay_thu.ps1`, `npm test`, `pytest`, `thu_mcp.ps1` không thêm lỗi.

## 7. Cách người dùng bóc tay (đọc công thức trong ô của các bảng khối lượng thật, 25/12) — máy phải ra số theo cách này

- Ống: (mét đo trên mặt bằng + số đoạn đứng × chiều cao) × 1,2 ở hai hồ sơ (8 dòng), × 1,1 ở một hồ sơ. Mét đo khớp chiều dài nét trên layer cỡ ống của bản vẽ bóc (lệch dưới 3 %).
- Dây từng zone: (mặt bằng + đoạn đứng + về tủ) × 1,1 (17 dòng) hoặc × 1,2 (4 dòng); cáp điện × 1,05. Dây tín hiệu 1,0 mm² cho đầu báo, 1,5 mm² cho chuông, đèn, nút ấn.
- Ống luồn = tổng mét dây sau khi nhân hệ số, không thêm hệ số riêng. Phích cắm = đèn sự cố + đèn exit. Kệ đôi = tiêu lệnh = tổng số bình / 2. Cuộn vòi = số tủ × số cuộn mỗi tủ (tủ đôi 2; trạng thái block ghi "2 CUỘN VÒI" thì theo số đó, không ghi mới dùng quy ước SO_HONG_TU);
  lăng, van góc một cái mỗi tủ kể cả tủ đôi, có van giảm áp vẫn đủ van góc. Mỗi họng tiếp nước một van một chiều, ghi ở mục vách tường. Có đầu báo thì có tủ trung tâm, bộ truyền tin (7/7 bảng), tủ nguồn (6/7).
- Mỗi bơm: 1 rọ hút, 1 Y lọc, 2 chống rung, 1 van một chiều; cụm bơm: 1 van an toàn, 3 công tắc áp lực, 4–5 đồng hồ áp, 1 bình tích áp khi có bơm bù. Khớp quy tắc suy ra đang có.
- Đầu phun đếm trên bản vẽ bằng đúng số trong bảng (153 / 153).

**Sửa Đ8 sau khi ghép:** hao hụt có HAI bộ, chuyển một nút ở thẻ Quy ước và in tên bộ đang dùng: "Theo bảng của bạn" (mặc định: ống thép 20 %, dây 10 %, ống luồn theo dây) và "Theo định mức TT 38/2026" (0,5 % / 1 % / 2 %).
Cột Khối lượng luôn là số đo + cộng thêm, hệ số chỉ vào cột Đặt hàng.
