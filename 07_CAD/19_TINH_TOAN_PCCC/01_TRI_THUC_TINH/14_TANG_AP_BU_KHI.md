# 14 — Tăng áp – bù khí (QCVN 06 phụ lục D)

File này là nội dung nút **?** của hạng mục 14 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `14_TANG_AP_BU_KHI/cad/*.cs` và nguồn ca thử
`04_KIEM_THU_TINH/Thu14_TangAp.cs` (mục 7). Trị số: `03_DU_LIEU_TINH/tang_ap.json` (mỗi khoá có `nguon` file:dòng và `nguyen_van`).
`[Cx]` = căn cứ mục 9. EN = EN 12101-6:2005, **chỉ để tham khảo**: QCVN 06 cho mức áp dư, vận tốc và trường hợp tính, không cho công thức rò khe.

---

## 1. Dùng khi nào
- Buồng thang bộ N2, giếng thang máy ở nhà có buồng thang không nhiễm khói, các khoang đệm và sảnh thang máy kể ở D.10 `[C2]`.
- Bù khí cho hành lang, gian phòng có hút khói: chỉ đi kèm hệ hút khói tương ứng `[C1]`.
- Ra: lưu lượng theo hai cách, lưu lượng và cột áp quạt, cỡ trục, miệng, van xả áp, lực mở cửa, sơ đồ nguyên lý, thuyết minh.

## 2. Cách dùng trong AutoCAD
1. Mỗi hệ là một quạt: buồng thang N2, giếng thang máy, khoang đệm, bù khí. Quét mặt bằng hoặc bấm Thêm hệ; mỗi hệ có ô nhập và bảng cửa riêng, sửa hệ này không đụng hệ kia.
2. Bảng cửa: mỗi dòng một kiểu cửa. Cột **Tầng** nhận "5", "2-14", "trệt-12A", "lầu 2 đến lầu 9", "hầm 2-4", "hầm 1, 2" (hai tầng hầm), "B1, 1-3". Tầng không số chỉ nhận: trệt, lửng, kỹ thuật, bán hầm, hầm, sân thượng, áp mái, tum, mái. Chữ khác ("14 tầng", "các tầng") thì báo lỗi ở đúng ô và chưa tính: gõ 1-14. Cột **Số cửa mỗi tầng** nhân với số tầng của dòng.
   Cột **Số cửa mở**, buồng thang và giếng thang máy: chỉ dùng cho cách A, dòng trống thì máy chọn (mục 4), gõ số nào dùng số đó, gõ 0 là đóng; cách B luôn mở cửa theo đúng các trường hợp của D.11. Khoang đệm: gõ một dòng thì dòng trống tính là đóng. Cửa phòng phụ luôn đóng, gõ khác 0 là lỗi. Tầng cháy (giếng thang: tầng dừng chính) không có cửa vào nào mở mà chọn cách A thì CẢNH BÁO.
3. Máy tính theo cách B, theo chữ D.11: buồng thang, giếng thang máy giữ 20 Pa khi cửa mở; khoang đệm giữ ô Áp dư khi cửa đóng, chỗ D.11 đòi thì thêm 1,3 m/s qua cửa mở. Muốn theo bảng tính mẫu thì chọn cách A ở ô Cách tính. Bảng kết quả luôn in cả hai số.
4. Quét lại cùng bản vẽ: số đã gõ, dòng thêm tay còn nguyên; bản vẽ đổi khác số đã gõ thì có báo ở "Lưu ý". Bản vẽ khác thì bắt đầu lại. Sửa hoặc xoá sau khi quét thì câu "Lưu ý" hết đúng tự mất, cả trong thuyết minh.
5. Hệ bù khí lấy lưu lượng hút từ hệ đang mở ở phép tính 13; không có thì gõ. Phép tính 13 có nhiều hệ thì mở từng hệ rồi quét lại ở đây: mỗi hệ hút khói một hệ bù khí. Đã có hệ lấy số từ đúng hệ hút khói đó, kể cả hệ thêm tay, thì quét không lập thêm. Hệ thêm tay chưa bấm Lấy từ hút khói thì quét vẫn lập hệ mới, có nhắc tên cả hai: trùng nhau thì xoá bớt một. Câu "lưu lượng khói hút ... lấy từ phép tính 13" theo số và nguồn đang tính.
   Số đã lấy tự đổi theo phép tính 13. Phép tính 13 bỏ hoặc đổi tên hệ đó, hay sang bản vẽ khác, thì giữ số cũ và CẢNH BÁO. Quét lại không xoá hệ bù khí: không dùng nữa thì tự xoá.
   Nhà có tầng hầm: máy coi hệ bù khí ở tầng 1. Hệ cho tầng hầm thì gõ ô Số tầng trục phục vụ bằng số tầng trục đi qua, kể cả tầng hầm.
6. Quét mỗi lần **một khối nhà**: cửa sổ có hai mặt bằng cùng tầng thì máy dừng, nêu tên hai mặt bằng. Tên ghi hai phần, khu, đoạn, trục khác nhau thì máy coi là hai mảnh của một tầng, chỉ nhắc: buồng nào vẽ ở cả hai mảnh thì xoá bớt một hệ. Hai khoảng trục chồng nhau ("TRỤC 1-9" và "TRỤC 1-5") không phải hai mảnh. Hai phần không trùng tầng nào mà buồng cùng chỗ ("TẦNG HẦM KHU A", "TẦNG 1-5 KHU B") thì máy nối làm một hệ và kể ra. Hai khối, block, tháp, toà có danh sách tầng khác nhau thì máy dừng, vì khối thấp sẽ bị tính theo số tầng khối cao; danh sách tầng giống nhau thì chỉ nhắc. Mặt bằng ghi nhiều khối ("KHỐI A, B", "THÁP 1 VÀ 2", "KHỐI 1-3") là mặt bằng chung, tính cho từng khối nó ghi; khối chỉ có mặt bằng chung thì không đem ra so, nên quét riêng một khối bất kỳ kèm hầm chung, mái chung vẫn chạy, buồng nối liền từ hầm chung lên khối đó. Mỗi lần quét bỏ các hệ không có trong cửa sổ, nên xuất xong khối này mới quét khối kia.
7. Tên mặt bằng: máy bỏ cao độ ("+3,600", "+3,6", "-3,30"), tỉ lệ, mã tờ ("TA-01"), tên khối ("KHỐI A", "TẦNG 5 - B2") rồi mới đọc tầng. "TẦNG 2 (TẦNG 3-20 TƯƠNG TỰ)" là tầng 2 tới 20; "HẦM -1", "TẦNG -1", "HẦM SỐ 1", "HẦM B.1" là hầm 1; "TẦNG-5" viết dính là tầng 5, có nhắc; "MÁI TẦNG THƯỢNG" là mái của tầng thượng; "THƯƠNG MẠI" không phải mái. "HẦM 1, TẦNG 1, 2" là hầm 1, tầng 1, tầng 2. Số có đơn vị hay danh từ đếm ("850 M2", "45 CĂN HỘ", "20-50 PA") không phải tầng. Phần tiếng Anh nhắc lại đúng tầng đó ("3RD FLOOR", "BASEMENT 1") thì bỏ qua.
   Tên còn chữ số hay chữ chỉ tầng chưa hiểu, ghi "tương tự", "điển hình" mà chỉ ra một tầng, ghi "trở lên", "không có tầng 13", "chẵn", "lẻ", hoặc hiểu được hai cách ("TẦNG 2 - 3,6", "TẦNG 2 (3,60)", "TẦNG 5 - 45 CĂN"): máy nhắc và để CẢNH BÁO "Số tầng" ở mọi hệ có buồng trên mặt bằng đó, tới khi sửa cột Tầng. Mặt bằng có buồng mà máy không đọc được cửa nào, tầng ở giữa mà máy không thấy buồng, tầng máy không đọc được phòng cũng CẢNH BÁO, nêu tên tầng: thêm các tầng đó vào cột Tầng. Có thang, giếng thang máy máy chưa xét (không có vùng, không có tên) thì thuyết minh chung là CẢNH BÁO, kèm toạ độ. Đã đủ tầng thì gõ lại có chữ tầng, vd "tầng 2". Có cả tầng 1 và lầu 1, không có trệt, thì lầu 1 tính là tầng 2, có nhắc.
8. Vẽ lên mặt bằng, không hỏi tay: thao tác spec `{"op":"tang_ap","cua_so":[x1,y1,x2,y2],"dat":{"TA_TANG":10}}`. Máy quét cửa sổ, lấy thêm bù khí cho mọi hệ hút khói đã vẽ trong cửa sổ, tính, rồi vẽ; gọi lại thì thay đúng hình của nó đang nằm trong cửa sổ (bản COPY, MOVE tính theo chỗ đang nằm), không đụng hình của `hut_khoi`. Hệ ngoài cửa sổ có số đã gõ thì giữ nguyên; dòng cửa đã gõ nằm ở mặt bằng ngoài cửa sổ thì máy dừng, nêu tên hệ. `dat` chỉ có hiệu lực trong lượt đó, áp cho mọi hệ có ô ấy; riêng `TA_QUAT` thì phiên giữ trị đã vẽ (kể cả khi trước đó người dùng chọn khác) để sơ đồ nguyên lý đặt quạt đúng chỗ.
   - Tăng áp: trục đứng, nhánh, miệng `SAG` + `OBD`, chữ 20Pa~50Pa trong khoang đệm và buồng thang, van xả áp khi cần (khoang đệm: ra ngoài nhà rồi mới sang phòng bên, tường hầm giáp đất không tính là ngoài nhà; buồng thang, giếng: tường ngoài ở tầng trên cùng, không có thì báo cỡ cần). Chỗ đặt trục, theo thứ tự: hộp kỹ thuật, góc trong của chính khoang đệm, phòng phụ hoặc hành lang kề (buồng thang, giếng thang thì cả khoang đệm kề), phòng chính kề, ngoài nhà. Không đặt trong buồng thang, giếng thang. Ngoài nhà là bước cuối, luôn kèm cảnh báo "TRỤC NGOÀI TƯỜNG BAO, KIỂM RANH ĐẤT". Trục không nằm trong hộp kỹ thuật là ĐỀ XUẤT.
   - Trục đặt trong khoang đệm, hành lang: không chắn ô cửa và cánh mở, mọi cửa của buồng vẫn tới được nhau bằng lối thông thuỷ khoảng từ 1,2 m (máy dò lưới 0,1 m). Số 1,2 m là đề xuất; kho tri thức chưa có điều nào về diện tích tối thiểu của khoang đệm nên máy không kiểm diện tích. Trục né cột, né cả ô cửa của các tầng trên trong cửa sổ.
   - Cùng hệ thì mọi tầng chung một chỗ. Câu đề xuất và ô `truc_tai` in chỗ tim trục theo lưới trục gần nhất, vd "trục 4-D, lệch +1.250; -600" (mm). Vẽ tầng sau ở cửa sổ khác, tệp khác: gửi `"truc":{"<tên hệ>":"trục 4-D, lệch +1.250; -600"}` hoặc `[x,y]` là tim trục, máy đặt đúng chỗ đó; chỗ đó không nối được vào buồng thì báo, không dời.
   - Miệng rộng hơn mảng tường đặc thì co hẹp dần tới 300 mm, cao lên tới 1.200 mm (đề xuất), giữ diện tích nên giữ vận tốc miệng. Miệng phải thổi được 0,7 m trong buồng, không vào hốc tường.
   - Trục thử gần vuông trước, không lọt thì dẹt dần tới 2,5:1, cạnh ngắn từ 300 mm, không giảm tiết diện (đề xuất); cỡ đổi thì cột áp tính lại. Gõ `TA_CO` thì giữ đúng cỡ gõ. Nhánh, MFD tới 3:1, không rộng hơn mặt trục, không rộng hơn miệng; cao tới 600 mm hoặc cao miệng cấp. Gõ `TA_CAONH` thì giữ, dẹt quá thì báo.
   - Khoang đệm vừa trước thang máy vừa trên lối vào buồng thang: loại `D.10 b, h`, lấy lưu lượng lớn hơn của hai loại (có 1,3 m/s qua cửa mở, D.11 đoạn sau điểm c), cấp chịu lửa van, ống theo thang máy chữa cháy.
   - Tầng trục chỉ đi qua vẫn có hình trục. Trục đã chốt mà ở tầng khác đè tường, cột, cửa, lối đi thì vẫn vẽ và báo.
   - MFD chỉ vẽ khi hệ phục vụ từ hai khoang đệm (`[C5]` d, e). Quét một tầng thì máy chỉ thấy một khoang: quét cả các tầng hoặc đặt `TA_TANG`.
   - Bù khí: lam ở tường ngoài của vùng hút khói, cỡ thông thoáng Q / 6 m/s (`[C6]` a), chỗ xa miệng hút nhất, mép lam cách mép cửa xả khói của mọi hệ cùng tầng từ 5 m (`[C5]` c). Tầng hầm, không có tường ngoài, hoặc chỉ còn tường cách miệng hút dưới 3 m (đề xuất) thì trục + MFD + miệng; quạt bù chưa vẽ, `q_quat`, `h` trả ở kết quả. Mọi vùng của hệ đều có lam thì hệ thành bù tự nhiên (`bu`, `a_lo`); vùng có vùng không thì vẫn tính quạt, có `canh_bao`. Chọn `TA_BUKIEU` = tự nhiên mà không đặt được lam thì không vẽ, báo diện tích lỗ cần. Đáy lam cách sàn 0,2 m, lam cao tới 1.000 mm là đề xuất.
   - Tên tờ đọc cả chữ VNI, TCVN3 và chữ nằm dưới cửa sổ tới 15 m. Vẫn không đọc được thì máy hỏi lại ở `luu_y`, tính tạm như tầng 1 và bù khí bằng quạt, không khoét tường.
   - Tầng mái (tầng đặt quạt) có trong cửa sổ thì vẽ quạt, cửa lấy gió, số liệu quạt, nằm gọn trong đường bao mái; không đủ chỗ thì không vẽ quạt và báo. Cửa lấy gió cách cửa xả khói (mép tới mép) dưới 5 m thì kéo dài ống lấy gió tới 10 m, vẫn không đủ mới báo (`[C5]` c). Mái chỉ có lưới trục, không vẽ tường: canh theo bóng trục trùng tên, lấy đường bao tầng dưới, có câu nhắc soát sàn chịu lực. Ô Vị trí quạt là dưới cùng thì chưa vẽ quạt, chỉ báo. Mái mà máy không nhận ra phòng nào thì vẽ polyline quanh buồng thang trên mái ở layer `PCCC_VUNG` rồi gọi lại.
   - Mặt bằng có cả tăng áp lẫn hút khói: gọi `hut_khoi`, rồi `tang_ap` một lần là đủ: máy tự vẽ thêm buồng thang, giếng chưa có vùng và kể ra. Vùng có sẵn trên layer `PCCC_VUNG` không bao giờ bị xoá, bị thay; buồng thang nằm chung vùng với phòng khác thì máy báo để người dùng vẽ ranh riêng. Đừng xoá layer `PCCC_VUNG_BO`: lần sau máy dựa vào đó để biết buồng thang, giếng thang.
   - Chỗ nào không chắc thì không vẽ, kể toạ độ ở `luu_y`. Khoảng cách máy đo được ở `do` (mét, kèm toạ độ).

## 3. Số liệu vào
Bảng cửa:

| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `TA_CUA_TEN` | Tên cửa | — | — | bản vẽ, gõ | — | — |
| `TA_CUA_LOAI` | Cửa vào; Cửa ra ngoài trời; Cửa thang máy; Cửa phòng phụ (WC; kho, phòng kỹ thuật dưới 30 m²: luôn coi là đóng, chỉ tính rò) | — | — | bản vẽ, gõ | Cửa vào | `[C3]` |
| `TA_CUA_TANG` | Tầng có cửa này; trống = một tầng không tên | — | — | bản vẽ, gõ | — | — |
| `TA_CUA_RONG` | Rộng lỗ cửa | W | m | bản vẽ | — | — |
| `TA_CUA_CAO` | Cao lỗ cửa; mặt bằng không ghi nên quét luôn đặt 2,1, sửa nếu khác | — | m | gõ | quét đặt 2,1 | quy ước |
| `TA_CUA_CANH` | Số cánh, 1 hoặc 2 | — | — | bản vẽ | 1 | `[C4]` |
| `TA_CUA_CANHLON` | Rộng cánh lớn của cửa hai cánh; trống = nửa bề rộng | — | m | bản vẽ, gõ | — | `[C4]` |
| `TA_CUA_CHIEU` | Cánh mở Vào hay Ra khỏi vùng tăng áp; trống = lấy khe lớn hơn | — | — | bản vẽ | — | EN Bảng A.3 |
| `TA_CUA_SL` | Số cửa ở mỗi tầng của dòng; 0 = không tính | — | cái | bản vẽ | 1 | — |
| `TA_CUA_SLMO` | Số cửa đang mở của cả dòng (khoang đệm: ở một tầng); trống = máy chọn, cách hiểu ở mục 2 | n | cái | gõ | — | `[C3]` |
| `TA_CUA_SAU` | Khe nối tiếp phía sau cửa, vd cửa khoang đệm | A2 | m² | gõ | — | EN A.3 |

Ô của hệ (mỗi loại hệ chỉ hiện ô của nó):

| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `TA_TEN` | Tên hệ | — | — | bản vẽ, gõ | TA-01 | — |
| `TA_KIEU` | Loại khoang đệm theo D.10 | — | — | bản vẽ, chọn | N3 | `[C2]` `[C3]` `[C5]` |
| `TA_TANG` | Số tầng trục phục vụ | n | tầng | bảng cửa, gõ | theo bảng cửa | — |
| `TA_HT` | Cao một tầng; mặt bằng không ghi, sửa nếu khác | h | m | gõ | 3,6 | quy ước |
| `TA_TCHAY` | Tầng cháy (buồng thang) | — | — | gõ | máy chọn | `[C3]` b |
| `TA_TCHINH` | Tầng dừng chính của thang máy; bảng cửa có tầng trệt mà chưa gõ ô này thì máy lấy tầng trệt | — | — | gõ | 1 | `[C3]` a, `[C4]` c |
| `TA_NTC` | Số tầng cấp cùng lúc (khoang đệm, bù khí) | — | tầng | gõ | 1 | `[C2]` d, h |
| `TA_RONGTN` | Rộng lối thoát cần qua một cửa | — | m | gõ | — | `[C4]` b |
| `TA_CACH` | Cách tính A hay B | — | — | chọn | B | mục 4 |
| `TA_DP` | Áp dư khi cửa đóng | ΔP | Pa | gõ | 30 | `[C3]` `[C4]` a; 30 là số của bảng tính mẫu. Buồng thang, giếng thang máy chỉ dùng ở cách A |
| `TA_V` | Vận tốc qua cửa mở của cách A | v | m/s | gõ | 1,3 ; giếng thang máy 2 | bảng tính mẫu |
| `TA_DUPHONG` | Dự phòng | — | % | gõ | 0 | quy ước |
| `TA_RO` | Rò qua thành ống | — | % | gõ | 15 | EN 15.2.12 |
| `TA_Q` | Lưu lượng quạt gõ đè | Q | m³/h | gõ | — | — |
| `TA_KHE_VAO` | Khe cửa một cánh mở vào, cửa 2 x 0,8 m | Ae0 | m² | gõ | 0,01 | EN Bảng A.3 |
| `TA_KHE_RA` | Khe cửa một cánh mở ra, cửa 2 x 0,8 m | Ae0 | m² | gõ | 0,02 | EN Bảng A.3 |
| `TA_KHE_DOI` | Khe cửa hai cánh, cửa 2 x 1,6 m | Ae0 | m² | gõ | 0,03 | EN Bảng A.3 |
| `TA_KHE_TM` | Khe cửa thang máy | Ae0 | m² | catalogue, gõ | 0,06 | EN Bảng A.3 |
| `TA_AVAN` | Diện tích thông thoáng van xả áp chọn | Av | m² | catalogue | — | `[C4]` a, d |
| `TA_FDC` | Lực tay co thuỷ lực | Fdc | N | catalogue | — | EN A.26 |
| `TA_DTAY` | Tay nắm cách mép cánh | d | m | gõ | 0,06 | quy ước |
| `TA_TNGOAI` | Nhiệt độ ngoài | tn | °C | gõ | — | vật lý |
| `TA_TTRONG` | Nhiệt độ trong trục thang | tt | °C | gõ | — | vật lý |
| `TA_LH` | Lưu lượng khói hút | Lk | m³/h | phép tính 13, gõ | bắt buộc | `[C1]` `[C6]` |
| `TA_TK` | Nhiệt độ khói | tk | °C | phép tính 13, gõ | 300 | `[C7]` |
| `TA_TKK` | Nhiệt độ không khí ngoài | ta | °C | gõ | 20 | quy ước |
| `TA_TILE` | Tỉ lệ bù theo khối lượng | — | % | gõ | 100 | quy ước |
| `TA_BUKIEU` | Bù cưỡng bức hay tự nhiên | — | — | chọn | cưỡng bức | `[C6]` |
| `TA_ALO` | Diện tích thông khí lỗ chọn, chỉ kể phần nằm dưới lớp khói | A | m² | gõ | — | `[C6]` a |
| `TA_NGUOI` | Người thoát nạn qua lỗ bù | — | — | chọn | Có | `[C6]` a |
| `TA_YK` | Cao mép dưới lớp khói | Y | m | phép tính 13, gõ | — | `[C6]` a |
| `TA_YLO` | Cao mép trên lỗ, miệng bù | — | m | gõ | — | `[C2]` i, `[C6]` a |
| `TA_YHUT` | Cao mép dưới miệng hút khói | — | m | gõ | — | `[C5]` f |
| `TA_QUAT` | Quạt trên mái hay dưới cùng | — | — | chọn | Trên mái | `[C5]` a |
| `TA_VO` | Vận tốc lớn nhất trong ống | V | m/s | gõ | 12 | bảng tính mẫu |
| `TA_CAO` | Cạnh ngắn lớn nhất của trục | — | mm | gõ | 600 | quy ước |
| `TA_CO` | Cỡ trục đứng, dạng 600x600 | — | mm | gõ | máy chọn | — |
| `TA_CAONH` | Cao ống nhánh lớn nhất | — | mm | gõ | 300 ; giếng thang máy 600 | quy ước |
| `TA_NMT` | Số miệng mỗi tầng; giếng thang máy: số miệng cấp vào giếng | — | cái | gõ | 1 | quy ước |
| `TA_VM` | Vận tốc lớn nhất qua miệng | V | m/s | gõ | 6 | bảng tính mẫu |
| `TA_MIENG` | Cỡ miệng cấp | — | mm | gõ | máy chọn | — |
| `TA_LNH` | Dài ống nhánh | L | m | gõ | 1 | tạm tính |
| `TA_LX` | Dài ống ngoài trục đứng | L | m | gõ | 5 | tạm tính |
| `TA_NCO` | Số co 90° ở phần đó | — | cái | gõ | 2 | tạm tính |
| `TA_DPM` | Tổn thất miệng cấp + OBD | ΔP | Pa | catalogue | 30 | tạm tính |
| `TA_NVAN` | Số van ngăn cháy trên tuyến | — | cái | gõ | 1 ; thang 0 | `[C5]` d, e |
| `TA_DPV` | Tổn thất một van | ΔP | Pa | catalogue | 30 | tạm tính |
| `TA_DPL` | Tổn thất louver lấy gió | ΔP | Pa | catalogue | 30 | tạm tính |
| `TA_H` | Cột áp quạt chọn | H | Pa | gõ | gợi ý | — |
| `TA_KCLAY` | Cửa lấy gió cách cửa xả khói | — | m | gõ | — | `[C5]` c |
| `TA_KRE` | Kiểu rẽ nhánh từ trục | — | — | chọn | Tê vát 45° | ASHRAE SR5-13, SR5-5; SR5-1 |
| `TA_CRE` | Hệ số rẽ nhánh gõ đè | Co | — | gõ | trống = tra bảng | — |
| `TA_PK` | Phụ kiện thêm ở ống ngoài trục | — | — | gõ, cách ghi như `HK_PK` ở `13_HUT_KHOI.md` bước 7 | trống | ASHRAE 2001, chương 34 |
| `TA_NHAM` | Độ nhám thành ống | ε | mm | gõ | 0,09 | như phép tính 13 |
| `TA_ETA` | Hiệu suất chung của quạt | η | — | gõ | 0,5 | quy ước |

## 4. Công thức từng bước
### Bước 1 — Khe hở cửa đóng
`Ae = Ae0·(chu vi khe / chu vi chuẩn)`, m², làm tròn 3 số lẻ (nối tiếp 4 số lẻ); Ae0 nhỏ hơn 0,01 (cửa kín theo catalogue) không làm tròn. Chu vi khe = 2·(rộng + cao), cửa hai cánh cộng thêm khe giữa; chuẩn 5,6 m (một cánh 2 x 0,8 m), 9,2 m (hai cánh 2 x 1,6 m). Cửa thang máy giữ nguyên Ae0.
Song song: `Ae = ΣAi`. Nối tiếp: `Ae = (1/A1² + 1/A2²)^(−1/2)`. Công thức EN A.1, A.3; cách nhân chu vi theo bảng tính mẫu I.4.
**Khe cửa mở vào và mở ra:** EN Bảng A.3 cho mở vào vùng tăng áp 0,01, mở ra 0,02; bảng tính mẫu gán ngược lại. Plugin mặc định theo EN, sửa được.

### Bước 2 — Lưu lượng cách A (bảng tính của hồ sơ mẫu người dùng gửi)
- Buồng thang, giếng thang máy: `Q = Σ n_mở·v·S + Σ n_đóng·1,5·Ae·0,83·√ΔP` (m³/s).
- Khoang đệm, sảnh: `Q = Σ nᵢ·0,827·Aeᵢ·√ΔP`, mọi cửa đóng. Cấp nhiều tầng cùng lúc: nhân số tầng với tầng cần nhiều nhất, vì trục chia đều.
- Cửa mở do máy chọn khi cột Số cửa mở trống: buồng thang = mọi cửa vào ở tầng cháy + cửa ra ngoài trời; giếng thang máy = cửa ở tầng dừng chính, không kể cửa phòng phụ. Không gõ tầng cháy thì lấy tầng có tổng diện tích cửa vào lớn nhất.

### Bước 3 — Lưu lượng cách B (theo chữ D.11 `[C3]`)
- Buồng thang: `Q = 0,83·(S_mở + ΣAe cửa đóng)·√20`, tính hai trường hợp (cửa tầng cháy mở; cửa ra ngoài trời mở), lấy số lớn hơn.
- Giếng thang máy: cùng công thức, cửa tầng dừng chính mở.
- Khoang đệm: `Q = 0,83·ΣAe·√ΔP` khi cửa đóng; chỗ D.11 đòi thì lấy số lớn hơn với bước 4.
- "Cửa mở mà vẫn giữ 20 Pa" là một cách hiểu D.11 b; QCVN không nói vận tốc qua cửa mở của buồng thang.

### Bước 4 — 1,3 m/s qua cửa mở của khoang đệm
`Q = 1,3·S_mở + 0,83·ΣAe còn lại·√20`. Cửa mở: gõ, hoặc cửa rộng nhất (không kể cửa thang máy). D.11 đòi ở lối vào buồng thang N2, N3, cầu thang loại 2, sảnh thông tầng từ hầm, trước sảnh thang máy gara ngầm.
Hệ thuộc diện này thì **cả hai cách** đều bị nâng lên không nhỏ hơn số của bước 4. Bảng tính mẫu không có bước này.

### Bước 5 — Cửa hai cánh
Cánh lớn rộng không nhỏ hơn lối thoát cần thì S tính một cánh, ngược lại tính cả hai cánh `[C4]` b. Chưa gõ lối thoát cần thì tính cả hai cánh (dư, an toàn).

### Bước 6 — Lưu lượng quạt
`Q quạt = Q·(1 + dự phòng + rò ống)·3.600`, m³/h, làm tròn lên. Gõ đè thì dùng số gõ và kiểm lại.

### Bước 7 — Van xả áp, áp dư, lực mở cửa
- Van: `Av = (Q quạt − 0,83·ΣAe·√50)/(0,83·√50)` khi mọi cửa đóng. Dùng cả Q quạt vì ống có thể không rò tới mức dự tính. Đã gõ van thì tính lại `P = [Q/(0,83·(ΣAe + Av))]²` khi van mở hết, phải nằm trong 20 tới 50 Pa. Áp cao nhất lấy cả Q quạt (ống không rò); áp thấp nhất lấy lưu lượng tới vùng, đã trừ rò ống.
- Khoang đệm tính van cho từng tầng. Ô van để trống: máy đề xuất cỡ từng tầng, các tầng như nhau gộp một; tầng rò đủ thì không cần van. Gõ một cỡ chung: có tầng vượt 50 Pa là KHÔNG ĐẠT; có tầng dưới 20 Pa vì van lớn hơn mức cần là CẢNH BÁO, phải chọn van tự khép khi áp tụt (đối trọng, lò xo) hoặc cỡ nhỏ hơn cho tầng đó.
- Áp dư còn lại khi cửa mở (thang): `P = [Q/(0,83·ΣA)]²` ở trường hợp xấu nhất của cách B; Q đã trừ phần rò ống. Số này tính với van xả áp đã khép: phải chọn van tự khép khi áp tụt.
- Lực mở cửa: `F = Fdc + ΔP·D·W/[2·(W − d)]` ở 50 Pa, suy từ EN A.26; chỉ xét cửa mở vào vùng tăng áp.

### Bước 8 — Chênh áp do nhiệt độ (chỉ khi gõ cả hai nhiệt độ)
`Δp = (ρn − ρt)·g` trên một mét cao, `ρ = 353/(273 + t)`. Trong ấm hơn ngoài thì tầng trên áp lớn hơn, tầng dưới nhỏ hơn.
- Khi cửa mở: giải `0,83·Σ Aᵢ·√Pᵢ = Q`, `Pᵢ = P₁ + Δp·zᵢ`; Aᵢ là lỗ mở và khe của tầng i, P₁ là áp dư tầng dưới cùng, zᵢ là cao so với tầng đó. Buồng thang xét cửa ra ngoài trời mở và cửa từng tầng mở (gõ ô Tầng cháy thì chỉ tầng đó); giếng thang máy xét cửa tầng dừng chính mở. Bảng in trường hợp có tầng áp thấp nhất, cộng lại cột lỗ và áp phải ra Q.
- Khi cửa đóng, cách A: áp dư tính toán đặt ở giữa chiều cao trục (quy ước).
- Khi mọi cửa đóng: áp giữa trục khi đó là số của bước 7 (van đề xuất giữ 50 Pa), nên tầng chót vượt 50 Pa dù áp tính toán 30 Pa vẫn đạt.

### Bước 9 — Bù khí
`Gk = Lk·ρk`, `La = tỉ lệ·Gk/ρa` (đổi qua khối lượng vì khói nóng nhẹ hơn). Bù tự nhiên: `A ≥ La/(3.600·6)` khi người thoát nạn qua lỗ `[C6]` a.
Tỉ lệ 100 % là quy ước. TCVN 5687 G.7.1 khuyến nghị 85 tới 95 % cho không gian thể tích lớn (theo `khao_sat/C2_khoi_thong_gio.md`, chưa có nguyên văn trong `01_TRI_THUC/`).

### Bước 10 — Trục, miệng, quạt
- Trục một cỡ từ đầu tới cuối: `rộng ≥ Q/(3.600·V·cao)`, bước 50 mm. Buồng thang chia đều lưu lượng cho mọi tầng; khoang đệm, bù khí dồn cho tầng cháy, lấy tầng xa quạt nhất; giếng thang máy cấp một chỗ ở đầu gần quạt.
- Chiều dài trục tính từ quạt tới tầng xa nhất của hệ, kể cả các tầng trục chỉ đi qua (tầng của mọi hệ đang có), giống sơ đồ nguyên lý. Quạt trên mái mà chưa biết phía trên có tầng nào thì CẢNH BÁO: gõ ô Số tầng.
- `H = 1,1·Σ(ma sát + phụ kiện + miệng + van + louver) + 50 Pa` (bù khí không cộng 50 Pa). Ma sát, co, côn quạt gọi thẳng phép tính 13 (`CotApHk.Cong`, `CotApHk.ChonCo`, `BangCoHk`).
- Rẽ từ trục vào nhánh (dòng **chia**): SR5-13 theo Q nhánh/Q trục, A nhánh/A trục, nhân áp động **ống nhánh**; miệng cuối trục lấy mép bảng 0,9. Chọn chạc cong thì SR5-1.
- Trục đi thẳng qua từng tầng đang cấp: SR5-5, Cs (trục không đổi cỡ, As = Ac; SR5-13 chỉ có As nhỏ hơn Ac), nhân áp động đoạn **sau** chỗ rẽ. Số âm lấy 0.
- Gõ `TA_CRE` thì dùng một số đó nhân áp động đoạn trục cuối, bỏ các dòng đi thẳng (cách tính trước 01/01/2027, mặc định 1).

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|
| Áp dư tính toán khi cửa đóng (khoang đệm; thang chỉ ở cách A) | 20 ≤ ΔP ≤ 50 Pa | KHÔNG ĐẠT | `[C3]` `[C4]` a |
| Áp dư khi cửa mở (thang) | P ≥ 20 Pa | CẢNH BÁO: chọn cách A (giữ vận tốc, không giữ áp), hoặc gõ lưu lượng quạt nhỏ hơn mức cần | `[C3]` a, b |
| Áp dư khi cửa mở, cận trên (thang) | P ≤ 50 Pa | CẢNH BÁO: quạt lớn hơn mức cần | `[C4]` a |
| Cửa mở ở cách A (thang, chỉ khi chọn cách A) | cửa vào ở tầng cháy (giếng thang: tầng dừng chính) mở, cửa ra ngoài trời không gõ 0 | CẢNH BÁO | `[C3]` a, b |
| Số tầng (thang) | ô Số tầng không lớn hơn số tầng có trong bảng cửa | CẢNH BÁO, nêu tầng chưa có cửa | `[C3]` |
| Số tầng (mọi hệ có bảng cửa) | tên mặt bằng đọc được hết | CẢNH BÁO, nêu tên mặt bằng, tầng đã đọc; hết khi sửa cột Tầng | `[C3]` |
| Số tầng (mọi hệ có bảng cửa) | tầng nào có buồng thì có cửa trong bảng cửa | CẢNH BÁO, nêu tầng chưa có cửa | `[C3]` |
| Vận tốc qua cửa mở (khoang đệm) | v ≥ 1,3 m/s | KHÔNG ĐẠT | `[C3]` |
| Áp dư khi mọi cửa đóng | 20 ≤ P ≤ 50 Pa | KHÔNG ĐẠT; dưới 20 Pa chỉ vì van gõ lớn hơn mức cần ⇒ CẢNH BÁO; chưa chọn van ⇒ THÔNG TIN "Av ≥ …" | `[C3]` `[C4]` a |
| Áp dư trên cửa thoát nạn khi hút khói chạy đồng thời | ≤ 50 Pa | THÔNG TIN, kỹ sư kiểm: máy chưa tính độ âm của hành lang | `[C4]` d |
| Lực mở cửa | F ≤ 100 N | CẢNH BÁO | `[C1]` định tính; 100 N theo EN |
| Áp dư các tầng khi cửa mở, xét nhiệt độ | P ≥ 20 Pa ở tầng thấp nhất | CẢNH BÁO: tăng ô Dự phòng, hoặc chia vùng cấp | `[C3]` a, b |
| Áp dư các tầng khi xét nhiệt độ, ở áp tính toán (cách A) và khi mọi cửa đóng | 20 tới 50 Pa | CẢNH BÁO | `[C4]` a |
| Cửa ra ngoài trời (buồng thang) | có trong bảng cửa | CẢNH BÁO: chưa tính trường hợp 2 | `[C3]` b |
| Vận tốc qua lỗ bù tự nhiên | v ≤ 6 m/s, chỉ lỗ có người thoát qua | KHÔNG ĐẠT; chưa chọn lỗ, người không thoát qua ⇒ THÔNG TIN | `[C6]` a |
| Mép trên lỗ bù | dưới lớp khói | miệng thổi: KHÔNG ĐẠT; lỗ tự nhiên: CẢNH BÁO, chỉ kể phần dưới; chưa gõ ⇒ nhắc | `[C2]` i, `[C6]` a |
| Miệng bù cách miệng hút khói | ≥ 1,5 m theo phương đứng | KHÔNG ĐẠT; chưa gõ ⇒ nhắc | `[C5]` f |
| Cửa lấy gió cách cửa xả khói | ≥ 5 m | KHÔNG ĐẠT; chưa gõ ⇒ nhắc | `[C5]` c |
| Lưu lượng, cột áp quạt gõ đè | không nhỏ hơn số tính | KHÔNG ĐẠT | — |
| Vận tốc trong trục, qua miệng | không quá ô nhập | CẢNH BÁO; máy tự chọn cỡ ⇒ THÔNG TIN | quy ước |
| Số tầng trục đi qua | biết các tầng từ hệ lên quạt trên mái | CẢNH BÁO: cột áp có thể thiếu | quy ước |
| Lưu lượng khói hút khớp phép tính 13 (bù khí) | hệ hút khói đã lấy số còn, cùng bản vẽ và còn tính được | CẢNH BÁO | `[C6]` |
| EI của ống, của van | chỉ nêu yêu cầu | THÔNG TIN, kỹ sư kiểm | `[C5]` b, d, e |

## 6. Cách đọc kết quả
- **TỔNG HỢP CÁC HỆ**: mỗi hệ một dòng, có cả cách A và cách B. Hai số lệch nhau nhiều ở buồng thang là bình thường: cách A giữ 1,3 m/s qua cửa, cách B giữ 20 Pa nên khí qua cửa khoảng 3,7 m/s. Giếng thang máy nhiều tầng thì cách A có thể lớn hơn: nó tính rò cửa đóng ở 30 Pa và nhân 1,5.
- **CỘT ÁP**: dòng tô vàng là số tạm tính (dài ống, tổn thất thiết bị), thay bằng số thật.
- **Sơ đồ nguyên lý**: trục, cỡ ống, miệng và lưu lượng từng tầng, van trên nhánh, van xả áp (khoang đệm: cỡ từng tầng). Khoang đệm, bù khí: van chỉ mở ở tầng cháy.
- Vận tốc trục vượt: tăng cỡ trục hoặc chia hai hệ. Áp dư tầng lệch do nhiệt độ: chia vùng cấp theo chiều cao.

## 7. Ví dụ tính tay (dùng làm ca thử)
Bốn đáp số của bảng tính mẫu (cách A), ΔP = 30 Pa, khe cửa mở vào 0,02, mở ra 0,01:
- Buồng thang, 14 cửa 0,9 x 2,2 m, 2 mở: `2·1,3·1,98 + 12·1,5·0,022·0,83·√30 = 5,148 + 1,800 = 6,948 m³/s`.
- Giếng thang máy, 27 cửa 1 x 2 m, 1 mở, 2 m/s: `2·2 + 26·1,5·0,06·0,83·√30 = 4 + 10,64 = 14,64 m³/s`.
- Phòng đệm, 14 cửa + 27 cửa thang máy: `0,827·√30·(14·0,02 + 27·0,06) = 8,606 m³/s`.
- Phòng đệm hầm, 2 cửa vào + 2 cửa ra: `0,827·√30·(2·0,02 + 2·0,01) = 0,272 m³/s`; theo 1,3 m/s cần `1,3·1,6 + 0,83·0,05·√20 = 2,266 m³/s` nên Q dùng là 2,266.

Buồng thang N2, 14 tầng, cửa 0,9 x 2,2 m mở ra (khe 0,022), một cửa ra ngoài 1,2 x 2,2 m (khe 0,024), khe theo EN:
- Cách A: `1,3·(1,98 + 2,64) + 1,5·0,83·√30·13·0,022 = 7,956 m³/s` ⇒ quạt `7,956·1,15·3.600 = 32.939 m³/h`, van xả áp `(9,150 − 0,83·0,332·√50)/(0,83·√50) = 1,227 m²`.
- Cách B (mặc định): trường hợp 1 `0,83·√20·(1,98 + 13·0,022 + 0,024) = 8,500`; trường hợp 2 `0,83·√20·(2,64 + 14·0,022) = 10,943 m³/s` ⇒ quạt `10,9426·1,15·3.600 = 45.303 m³/h`, van xả áp `(12,584 − 0,83·0,332·√50)/(0,83·√50) = 1,8122`, làm tròn lên 1,813 m².

Bù khí: hút 20.000 m³/h ở 300 °C, ngoài 20 °C: `Gk = 20.000·353/573 = 12.321 kg/h`; `La = 12.321/1,20478 = 10.227 m³/h`; lỗ tự nhiên `10.227/21.600 ⇒ 0,474 m²`.

## 8. Giới hạn, giả thiết
- Chỉ kể rò qua cửa. Tường, cửa sổ, trần, hộp kỹ thuật chưa kể; dự phòng để ở ô Dự phòng.
- Chưa kể gió ngoài nhà (hệ số khí động CHƯA CÓ NGUYÊN VĂN) và hút khói chạy đồng thời; D.11 (cửa khoang đệm mở) và D.12 d (50 Pa trên cửa thoát nạn đóng) đều đòi xét hút khói, kỹ sư tự kiểm. Ví dụ thang dư 35 Pa, hành lang âm 20 Pa thì cửa chịu 55 Pa, vượt 50.
- Hai cửa cùng mở nối tiếp trên đường vào thang (thang có khoang đệm): lấy một lỗ cửa thang, lớn hơn lỗ nối tiếp nên thiên an toàn.
- D.11 chỉ nêu 1,3 m/s cho sảnh thang máy của **gara ngầm**; plugin áp cho mọi sảnh thang máy tầng hầm (D.10 m) để an toàn.
- Cửa giếng thang máy ở tầng dừng chính tính cả diện tích lỗ, chưa trừ phần cabin che.
- Khí trong giếng thang máy coi như đi thông suốt; giếng cao có thể phải cấp nhiều chỗ, không được xuống quá tầng dừng chính nếu D.10 áp cho sảnh hầm.
- `tang_ap`: không đọc được cao độ miệng hút trên mặt bằng, nên `[C5]` f chỉ so khi gõ ô Mép dưới miệng hút (`TA_YHUT`). Hệ hút khói nhiều vùng: lượng bù chia theo số miệng của vùng. Mỗi tầng nhiều miệng thì vẽ một, nhãn ghi số lượng.
- Vận tốc ống, miệng: chưa có nguyên văn quy chuẩn. EN 12101-6:2005 cần xác nhận còn hiệu lực hay đã bị thay.

## 9. Căn cứ (trích nguyên văn)
Nguồn: `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md` (số sau dấu hai chấm là dòng).

- `[C1]` D.1.6 — "Hệ thống cấp không khí bù (cấp không khí từ ngoài vào bù lại khối tích khói đã bị hút ra) chỉ được dùng phối hợp với hệ thống hút xả khói. Không được phép áp dụng riêng hệ thống cấp không khí bù mà không có hệ thống hút xả khói tương ứng. Trong mọi trường hợp, chênh lệch áp suất trên các cửa lối ra thoát nạn phải bảo đảm người bình thường có thể dễ dàng mở được cửa." — :35
- `[C2]` D.10 — "Khi có cháy, hệ thống cấp không khí chống khói phải cấp không khí từ ngoài vào các khu vực sau:" các điểm a tới n — :167 tới :205, đủ nguyên văn ở `tang_ap.json`, mục `dieu`.
- `[C3]` D.11 — "Lưu lượng không khí cấp vào của hệ thống cấp không khí chống khói phải được tính toán bảo đảm áp suất dư từ 20 Pa đến 50 Pa trong các khu vực sau:" "a) Trong các giếng thang máy – khi tất cả các cửa giếng thang máy đều đóng, trừ cửa tại tầng dừng chính của thang máy;"
  "b) Trong các buồng thang bộ loại N2 – lấy giá trị lưu lượng lớn hơn trong các trường hợp sau: − Trên tầng có cháy: Khi các cửa từ hành lang và sảnh vào đường thoát nạn dẫn vào buồng thang bộ đều mở, hoặc các cửa từ các gian phòng trực tiếp vào buồng thang bộ đều mở; − Cửa từ trong nhà đi ra ngoài trời mở, còn tất cả các cửa khác dẫn từ hành lang và sảnh trên tất cả các tầng đều đóng;"
  "c) Trong các khoang đệm ngăn cháy tại tầng có cháy (khi các cửa đều đóng)."
  "Lưu lượng không khí cấp vào các khoang đệm ngăn cháy trên lối vào các buồng thang bộ N2 hoặc N3, vào các cầu thang bộ loại 2, trên các lối vào sảnh thông tầng từ các tầng hầm và nửa hầm, trước sảnh thang máy của các ga ra ngầm, cần được tính toán bảo đảm điều kiện vận tốc dòng khí qua lỗ cửa mở không nhỏ hơn 1,3 m/s, có xét đến hoạt động đồng thời của hệ thống hút xả khói." — :207 tới :219
- `[C4]` D.12 — "b) Khi có cửa hai cánh thì lấy diện tích của cánh lớn hơn, khi đó diện tích này phải không nhỏ hơn diện tích cần thiết cho việc thoát nạn. Trong trường hợp ngược lại phải lấy diện tích toàn bộ cửa hai cánh;" "c) Buồng thang máy dừng ở tầng dừng chính;"
  "d) Áp suất dư trên các cửa đóng của lối ra thoát nạn không được vượt quá 50 Pa dưới tác dụng đồng thời của hệ thống hút xả khói và cấp không khí chống khói." Điểm a: 20 tới 50 Pa cho các khu vực liệt kê — :221 tới :229
- `[C5]` D.13 — "c) Các cửa lấy không khí bên ngoài phải bố trí cách cửa xả khói của hệ thống hút xả khói không nhỏ hơn 5 m;" "f) Khoảng cách tối thiểu giữa cửa thu khói của hệ thống hút xả khói và cửa cấp không khí của hệ thống cấp không khí chống khói nêu trong đoạn i) của D.10 không nhỏ hơn 1,5 m theo phương đứng." Điểm b, d, e: EI của kênh và van — :233 tới :251
- `[C6]` D.14.5 — "Để bù lại khối tích khói đã bị hút ra khỏi khu vực được bảo vệ bởi hệ thống hút xả khói, phải thiết kế cấp không khí vào theo cơ chế tự nhiên hoặc cưỡng bức:" Điểm a: "đáp ứng yêu cầu vận tốc dòng không khí đi qua các lỗ cửa không vượt quá 6 m/s" — :267 tới :273
- `[C7]` TCVN 5687:2024 phụ lục H, H.3 — "γ = 6 N/m3, t = 300 °C – khi vật cháy ở dạng sợi và khói được thải từ hành lang" — `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md:104`
- EN 12101-6:2005 (tham khảo): Phụ lục A công thức A.1, A.3, A.16, A.26, Bảng A.3; 15.2.12; trích ở `07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md` dòng 168 tới 171, 195.

## 10. Đối chiếu bảng tính của hồ sơ mẫu
- Số học của mục I.1 tới I.4 đúng và là ca thử hồi quy của cách A.
- Phòng đệm (I.2, I.3) không tính cửa mở 1,3 m/s mà D.11 đòi: plugin nâng lưu lượng lên (bước 4).
- Buồng thang chỉ có một trường hợp 2 cửa mở, không lấy số lớn hơn của hai trường hợp D.11 b: xem cột cách B.
- Khe cửa mở vào và mở ra gán ngược với EN Bảng A.3.
- Không có tính cột áp và van xả áp.
