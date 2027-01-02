# 13 — Hút khói: lưu lượng, ống tham khảo, cột áp quạt (TCVN 5687:2024 phụ lục H, QCVN 06 phụ lục D)

File này là nội dung nút **?** của hạng mục 13 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `13_HUT_KHOI_BU_KHI/cad/*.cs` và nguồn ca thử `04_KIEM_THU_TINH/Thu13_*.cs` (mục 7).
Trị số quy chuẩn: `03_DU_LIEU_TINH/hut_khoi.json` (mỗi khoá có `nguon` file:dòng và `nguyen_van`); hệ số phụ kiện: `03_DU_LIEU_TINH/hut_khoi_he_so.json`.
Trích dẫn ngắn: `[H:n]` = `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` dòng n; `[D:n]` = `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md` dòng n. `[Cx]` = căn cứ mục 9.
**quy ước** = số do plugin đặt, chưa có nguyên văn quy chuẩn, sửa được ở ô. **TẠM TÍNH** (dấu `*`, tô vàng) = số chưa ai xác nhận, phải thay bằng số catalogue hoặc số đo thật.

---

## 1. Dùng khi nào
- Có mặt bằng phòng, hầm, hành lang cần hút khói bằng quạt. Ra: lưu lượng Q, số miệng hút, tuyến ống tham khảo có cỡ, cột áp H cần, bảng cột áp, thuyết minh, file Excel.
- **Tuyến máy đề xuất chỉ để tham khảo: kỹ sư kéo sửa trên bản vẽ rồi bấm Quét lại tuyến.**
- Phòng nào phải hút khói, phòng nào được miễn: QCVN 06, D.2, D.3. Quét tay thì bạn tự chọn phòng; **Tự động từ vùng** (mục 11) thì máy đề xuất kèm lý do, bạn soát rồi bật tắt. Gara kín mà lái xe tự đỗ thì không được miễn dù nhỏ và có sprinkler `[C10]`.
- Phụ lục H của TCVN 5687:2024 là phụ lục THAM KHẢO; phụ lục D của QCVN 06 là bắt buộc.

## 2. Cách dùng trong AutoCAD
1. Một bản vẽ có nhiều hệ thì gõ **Tên hệ** trước. Bấm **1 Quét mặt bằng** (`PCCC_TT_HUTKHOI`). Bấm vào trong từng phòng, xem diện tích ở dòng lệnh. Phòng hở hoặc nhận sai thì gõ `C`, chọn polyline kín.
   Hành lang vòng quanh khối phòng được nhận thành nhiều đoạn: bấm vào từng đoạn còn trống, máy tự gộp thành một vùng. Có màn ngăn khói ở giữa thì vẽ polyline kín cho từng phần rồi gõ `C` để chọn, máy giữ nguyên ranh đã vẽ.
   Vùng dài và hẹp mà ô Loại vùng đang để là phòng thì máy nhắc. Là hành lang thì đổi ô đó, công thức khác hẳn.
2. Enter, rồi bấm điểm đặt quạt (hoặc trục hút). Phòng nằm trọn trong phòng khác, vd lõi thang giữa hầm, tự thành lỗ và được trừ diện tích.
3. Xem ô của từng vùng trước hết: **Loại vùng, vật cháy**, **Cao từ sàn tới mép dưới lớp khói**, **Có sprinkler**. Ba ô này đổi Q nhiều nhất.
4. Bấm **2 Đề xuất tuyến** (`PCCC_TT_HK_DEXUAT`): máy vẽ ống, miệng hút, nhãn cỡ (hình ở mục 11.6).
5. Kéo sửa tuyến bằng lệnh AutoCAD thường: dời miệng, kéo đỉnh, thêm nhánh. Sửa cỡ ống thì sửa chữ ở nhãn, vd `600x300`; lần sau máy giữ đúng cỡ đó.
6. Bấm **3 Quét lại tuyến** (`PCCC_TT_HK_TUYEN`), Enter. Tuyến tự vẽ từ đầu thì chọn tim ống (Line, Polyline, Arc) và miệng hút (polyline kín hoặc block). Vừa thêm nhánh thì chọn cả tuyến cũ, miệng cũ lẫn nhánh mới: Enter chỉ lấy nét máy đã nhận từ trước.
7. Thay số tạm tính ở các ô Ống xả, trục đứng; Miệng, van; Đường kính cổ quạt.
8. Bấm **4 Vẽ kết quả** (`PCCC_TT_HK_VE`): nhãn, chuỗi kích thước, hai bảng lên bản vẽ; số nút, m³/h từng đoạn ở layer không in. Enter = giữ chỗ bảng cũ.
9. **Thuyết minh** (HTML, in ra PDF) · **Excel** (bảng cột áp đúng mẫu, công thức sống). Hai nút này chỉ chạy khi đã có tuyến ống không lỗi.

- Tuyến lỗi (hở, vòng kín, miệng xa ống) thì có vòng đỏ và chữ ngay tại chỗ sai trên bản vẽ. Sửa xong bấm 3 thì vòng đỏ mất.
- Ô đã gõ mất khi đóng AutoCAD hoặc khi quét ở bản vẽ khác; tuyến, nhãn, bảng còn trong bản vẽ. Mở lại thì quét mặt bằng lại (hệ máy vẽ tự động thì bấm **Tự động từ vùng**, mục 11.4), chưa quét thì máy không vẽ đè lên bảng cũ.
- Đổi Tên hệ là sang hệ khác: phải bấm **1 Quét mặt bằng** lại. Đổi tên mà chưa quét thì có cảnh báo, máy không vẽ đè. Xem hệ khác của lượt tự động thì chọn ở ô đầu trang, đừng gõ Tên hệ. Lỡ gõ rồi bấm nút 2, 3 hoặc 4 thì máy dừng, không ghép tuyến hệ này với vùng hệ kia: chọn lại hệ ở đầu trang (hệ quét tay thì gõ lại tên cũ), bấm **3 Quét lại tuyến**, Enter.
- Quét chọn miệng hút: máy bỏ thiết bị PCCC của plugin (đầu báo, đầu phun...), nhận từ hai loại block trở lên thì nhắc tên.

## 3. Số liệu vào
Ô của riêng từng vùng đứng trước, ô chung của hệ đứng sau. Ô không dùng thì không hiện (ô hành lang chỉ hiện khi vùng là hành lang).

| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `HK_VTEN` | Tên vùng | — | — | chữ trong phòng | Vùng 1 | bản vẽ |
| `HK_VA` | Diện tích | A | m² | đo trên bản vẽ, đã trừ lỗ; chỉ đọc | đo | bản vẽ |
| `HK_VLOAI` | Loại vùng, vật cháy | γ | N/m³ | chọn; máy chọn sẵn theo tên: HÀNH LANG, SẢNH là hành lang nhà công cộng (sảnh thông tầng, sảnh tiệc là phòng); kho xăng, dầu, gas, sơn, hoá chất là chất lỏng hoặc khí | Phòng, vật cháy rắn (γ = 5) | `[C1]` `[C4]` |
| `HK_VY` | Cao từ sàn tới mép dưới lớp khói | Y | m | nhập; có màn ngăn khói thì cao tới mép dưới màn | 2,5 | `[C3]` |
| `HK_VSPK` | Có sprinkler | — | — | chọn | Không | `[C2]` |
| `HK_VB` | Rộng cánh cửa lớn nhất | B | m | nhập: cửa từ hành lang ra cầu thang hoặc ra ngoài | bắt buộc nhập | `[C1]` |
| `HK_VH` | Cao cửa | H | m | nhập; dưới 2 lấy 2, trên 2,5 lấy 2,5 | 2,1 | `[C1]`; mặc định là quy ước |
| `HK_VKD` | Người thoát qua một cửa | Kd | — | chọn, chỉ nhà công cộng | Từ 25 người (Kd = 1) | `[C1]` |
| `HK_VN` | Số miệng hút | — | cái | nhập; dùng khi bấm Đề xuất tuyến | trống = máy chọn | `[C8]`; 5.000 m³/h một miệng là quy ước |
| `HK_VAM` | Diện tích nhắm cho một miệng hút | — | m² | nhập, tới 1.000; máy điền 600 cho kho, xưởng | trống = chia theo 5.000 m³/h một miệng | `[C8]`; 600 là đề xuất rút từ bản vẽ mẫu (465 tới 790 m² một miệng), không phải quy chuẩn |
| `HK_VHUT` | Hút khói vùng này | — | — | chọn; chỉ lệnh tự động từ vùng dùng, chọn Có hoặc Không thì thắng máy | Theo luật | QCVN 06 D.2, D.3 |
| `HK_TEN` | Tên hệ | — | — | nhập; đổi tên = sang hệ khác | HK-01 | — |
| `HK_GOP` | Nhiều vùng chung quạt | — | — | chọn, khi có từ hai vùng | Cộng: các vùng bật cùng lúc | cách hiểu `[C8]` |
| `HK_Q` | Lưu lượng quạt gõ đè | Q | m³/h | nhập | trống = dùng Q tính | người dùng nhập |
| `HK_QRO` | Khí rò qua van khói đóng | Qr | m³/h | nhập, cộng vào Q tính | 0 | người dùng nhập; công thức rò CHƯA CÓ NGUYÊN VĂN |
| `HK_H` | Cột áp quạt chọn | H | Pa | nhập theo quạt đã chọn | trống = gợi ý bội 50 Pa | người dùng nhập |
| `HK_LX` | Chiều dài không có trên mặt bằng | L | m | nhập: trục đứng trước và sau quạt | 5 | TẠM TÍNH, theo bảng mẫu |
| `HK_NCX` | Số co 90° ở phần đó | — | cái | nhập | 1 | TẠM TÍNH, theo bảng mẫu |
| `HK_RX` | Co ở phần đó: bán kính tim / cao ống | r/W | — | nhập 0 (co vát) hoặc 0,5 tới 2 | 0 | ASHRAE CR3-6 như bảng mẫu; co cong tra CR3-1 |
| `HK_CX` | Hệ số đầu xả | Co | — | nhập; miệng bằng mặt tường 0,88 | 1,0 | TẠM TÍNH, ASHRAE 2-1, 2-2 |
| `HK_DPL` | Tổn thất louver, tiêu âm | ΔP | Pa | catalogue; 0 = không có | 0 | catalogue |
| `HK_DPM` | Tổn thất miệng hút + OBD | ΔP | Pa | catalogue | 30 | TẠM TÍNH, theo bảng mẫu |
| `HK_NVAN` | Số van chặn lửa trên tuyến | — | cái | nhập | 1 | bảng mẫu |
| `HK_DPV` | Tổn thất một van | ΔP | Pa | catalogue | 30 | TẠM TÍNH, theo bảng mẫu |
| `HK_MIENG` | Cỡ miệng hút | — | mm | nhập dạng 400x200 | trống = máy chọn theo vận tốc qua miệng | — |
| `HK_CO` | Một cỡ cho cả tuyến | — | mm | nhập dạng 400x200; nhãn sửa tay vẫn hơn ô này; ống xả theo cỡ đoạn vào quạt | trống = máy chọn từng đoạn | — |
| `HK_V` | Vận tốc lớn nhất trong ống | V | m/s | nhập | 12 | quy ước |
| `HK_CAO` | Cao ống lớn nhất | — | mm | nhập theo khoảng trống trên trần | 500 | quy ước |
| `HK_EI` | Giới hạn chịu lửa của ống | EI | phút | chọn; chỉ in ra nhãn, bảng. Vùng là gara, chỗ để xe thì máy chọn EI 60. Riêng ống xả đứng máy ghi EI 45: nằm trong giếng ngăn cháy có giới hạn chịu lửa tương đương thì không yêu cầu (chú thích 1) | EI 30 | `[C9]` |
| `HK_D` | Đường kính cổ quạt | D | mm | catalogue | trống = cùng tiết diện ống | TẠM TÍNH |
| `HK_R` | Co mặt bằng: bán kính tim / bề rộng | r/W | — | nhập 0 (co vát) hoặc 0,5 tới 2 | 1 | ASHRAE CR3-1; bảng mẫu |
| `HK_CANH` | Cánh hướng trong co vuông 90° | — | — | chọn; chỉ dùng khi ô r/W bằng 0 | Không | ASHRAE CR3-9, CR3-12, CR3-15 |
| `HK_CHAC` | Hai nhánh đối đầu nhập một ống | — | — | chọn | Tê vát 45° | ASHRAE ER5-3, ER5-4 |
| `HK_PK` | Phụ kiện thêm ở ống sát quạt | — | — | gõ mã, số tra, số lượng, cách nhau dấu chấm phẩy | trống | ASHRAE 2001, chương 34 |
| `HK_VM` | Vận tốc lớn nhất qua miệng | V | m/s | nhập | 8 | quy ước |
| `HK_NHAM` | Độ nhám thành ống | ε | mm | nhập | 0,09 | ASHRAE, tôn mạ kẽm; bảng mẫu |
| `HK_ETA` | Hiệu suất chung của quạt | η | — | nhập; đã gồm dự phòng động cơ | 0,5 | quy ước |
| `HK_TL` | Tỉ lệ in 1/ | — | — | nhập; chữ cao 2,5 mm trên giấy | 100 | quy ước |

Ô công trình, ở thẻ Vùng tự động, chỉ lệnh tự động dùng để dò D.2, D.3:

| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `HK_NHA` | Loại nhà | — | — | chọn | Công cộng | QCVN 06 D.2 a, c; nhà ở tính hành lang theo H.1, còn lại H.2 |
| `HK_TANG` | Số tầng | — | tầng | nhập, kể cả tầng nửa hầm | 2, hoặc số mặt bằng quét được nếu nhiều hơn | D.2 c; mặc định là quy ước |
| `HK_NT_CAO` | Cao một tầng | — | m | nhập | 3,6 | quy ước; để ước ống từ tầng lên mái, gõ thì ước cả chiều cao nhà |
| `HK_HPCCC` | Chiều cao PCCC | — | m | nhập | trống = máy ước theo số tầng | D.2 a |
| `HK_HAM` | Mặt bằng là hầm, nửa hầm | — | — | chọn | Theo tên mặt bằng | D.2 b |
| `HK_THANGN` | Có buồng thang không nhiễm khói | — | — | chọn | Theo chiều cao: trên 28 m là có; nhà sản xuất, kho hạng A, B từ 2 tầng cũng là có | D.2 d; 3.4.13 |
| `HK_CCTD` | Chữa cháy tự động | — | — | chọn; Nước, bọt thì áp cho mọi vùng | Theo đầu phun trên bản vẽ: chỉ vùng có đầu phun nằm trong | D.3 a |
| `HK_TGTN` | Hành lang có thông gió tự nhiên khi cháy | — | — | chọn | Không | D.2 c, chú thích |
| `HK_BCK` | Tầng có đầu báo cháy khói | — | — | chọn; Có thì áp cho mọi tầng | Theo đầu báo trên bản vẽ: chỉ tầng có đầu báo nằm trong vùng | D.2 c, chú thích |
| `HK_HANG` | Hạng của kho, xưởng | — | — | chọn; A, B thì kho, xưởng, phòng chưa rõ công năng không được miễn theo D.3 a | C1 tới C3 | D.2 f, D.3 a; mặc định là quy ước |
| `HK_KIEU` | Kiểu hút khói | — | — | chọn: Tự chọn, Ống, Mái (mục 11.7) | Tự chọn | đề xuất theo mẫu 07_107, không phải quy chuẩn |

- Số tạm tính chỉ hết dấu `*` khi có người gõ vào ô. Số mặc định đã đúng thì vẫn phải gõ lại, vd xác nhận 5 m thì gõ `5,0`.
- Có sprinkler thì chu vi đám cháy lấy 12 m ở MỌI diện tích: phòng nhỏ có Q tăng tới 3 lần, không phải lỗi `[C2]`.
- Thư viện, kho lưu trữ: chưa có nguyên văn trong bộ tri thức, dùng γ = 5 (lưu lượng lớn hơn, thiên an toàn).
- Nhiều vùng chung quạt: **Cộng** khi các vùng bật cùng lúc (chia vùng giả định, không có màn). **Lớn nhất** khi có van hoặc màn ngăn khói thật và chỉ bật vùng cháy. Đây là cách hiểu từ `[C8]`, văn bản không có câu viết thẳng cho quạt chung.

## 4. Công thức từng bước
### Bước 1 — Số bể khói, chu vi đám cháy (phòng)
`n = ⌈A/1600⌉`, `Ab = A/n` (m²). `Pf = 0,38·√Ab` (m), chặn từ 4 tới 12; có sprinkler thì `Pf = 12`. Căn cứ `[C2]`.
Công thức đã kể diện tích trong Pf: không nhân thêm A/1.600. 1.600 m² là ngưỡng chia bể khói.

### Bước 2 — Khối lượng khói
- Phòng: `G = 678,8·Pf·Y^1,5·Ks` (kg/h, một bể); Ks = 1,0 vì hút bằng quạt, kể cả khi có sprinkler `[C3]`.
- Hành lang, sảnh nhà ở: `G = 3420·B·n·H^1,5`. Nhà công cộng: `G = 4300·B·n·H^1,5·Kd` `[C1]`. n nội suy theo Bảng H.1; B ngoài 0,6–2,4 m thì lấy mép bảng, có cảnh báo.
  Nhiều cửa vẫn tra n theo một cánh lớn nhất: ra Q lớn hơn cách tra theo tổng bề rộng.

### Bước 3 — Đổi ra lưu lượng
`ρ = γ/9,81` (kg/m³); `L = n·G/ρ` (m³/h), chỉ làm tròn một lần tới 1 m³/h. Hành lang, sảnh luôn dùng γ = 6 `[C4]`.
Q quạt = tổng hoặc lớn nhất của các vùng, theo ô Nhiều vùng chung quạt; gõ đè thì dùng số gõ và in cả hai.

### Bước 4 — Số miệng hút
Phòng: `max(1; ⌈A/1000⌉; ⌈Q/5000⌉)`; 1.000 m² một miệng theo `[C8]`, 5.000 m³/h một miệng là quy ước. Kho, xưởng (ô `HK_VAM` có số): `⌈A/HK_VAM⌉`, miệng to lên theo lưu lượng, vận tốc qua miệng giữ nguyên. Hành lang thêm điều kiện chiều dài một miệng: 45 m thẳng, 30 m gấp khúc, 20 m vòng khép kín `[C7]`.

### Bước 5 — Cỡ ống
`rộng = Q/(3600·V·cao)`, làm tròn lên bội 50 mm. Cả tuyến một cao: thấp nhất từ 200 mm mà đoạn lớn nhất không rộng quá 3 lần cao, không quá ô Cao ống lớn nhất; về phía quạt chỉ tăng rộng, rộng luôn từ 2 lần cao, không nhỏ lại. Bội 50, cạnh 200, V là quy ước; tỉ lệ 2 tới 3 là đề xuất rút từ bộ bản vẽ mẫu.
Miệng hút vẫn chọn theo cách cũ: cao lớn nhất mà rộng ≥ cao.
Thứ tự ưu tiên: nhãn sửa tay trên bản vẽ, rồi ô Một cỡ cho cả tuyến, rồi máy chọn.

### Bước 6 — Ma sát ống thẳng (y bảng mẫu; ASHRAE 2001, chương 34)
- `V = Q/A` (m/s); `Dh = 4A/P` (mm, công thức 24); `Re = 66,4·Dh·V` (công thức 23).
- `f' = 0,11·(ε/Dh + 68/Re)^0,25`; `f = f'` khi `f' ≥ 0,018`, ngược lại `f = 0,85·f' + 0,0028` (công thức 21).
- `Pv = 1,204·V²/2` (Pa, công thức 8); `ΔP = 1000·f·L·1,204·V²/(2·Dh)` (Pa, công thức 19).

### Bước 7 — Phụ kiện
`ΔP = Co·Pv` (công thức 30). Co tra bảng, nội suy tuyến tính, ngoài bảng lấy mép, làm tròn 2 số lẻ rồi mới nhân.
| Phụ kiện | Bảng ASHRAE | Pv lấy ở |
|---|---|---|
| Khí rẽ vào đầu ống tại miệng cuối | 5-3, Branch (âm thì lấy 0) | ống sau chỗ nhập |
| Ống chính đi qua miệng hút | 5-3, Main, theo tỉ số Q nhập / Q sau | ống sau chỗ nhập |
| Nhánh ống nhập ống chính, tê vát 45° | ER5-3, Cb (âm thì lấy 0); A nhánh/A sau khác 0,5 thì so với 5-3, lấy số lớn hơn | ống nhánh |
| Ống chính đi qua chỗ nhánh nhập | ER5-3, Cs, theo tỉ số Q trước / Q sau; quy về `Cs·(Qs/Qc)²` | ống sau chỗ nhập |
| Hai nhánh đối đầu qua chạc đuôi én (chọn ở `HK_CHAC`) | ER5-4, chỉ khi hai nhánh cùng cỡ, mỗi bên nửa dòng | ống nhánh |
| Co cong; co vát | CR3-1 (r/W, H/W, góc); CR3-6 (góc, H/W) | ống vào co |
| Đổi cỡ | hai cạnh cùng đổi: 4-4; một cạnh đổi: ER4-1; góc 30° | ống nhỏ, phía vào |
| Côn vào quạt; côn ra quạt | 4-6; 4-5 góc 45° | cổ quạt, đã đổi về ống |
| Xả ra trời | 2-1 (SR2-1 cùng trị, chảy rối) | ống xả |
| Co vuông có cánh hướng (`HK_CANH`) | CR3-9: 0,11; CR3-12: 0,33; CR3-15: 0,25 | ống vào co |
| Phụ kiện thêm (`HK_PK`, `TA_PK`) | bảng dưới | ống sát quạt |

Mã gõ được ở ô Phụ kiện thêm (`MÃ số số xN`, cách nhau dấu chấm phẩy; gõ ngoài miền bảng thì báo lỗi):
| Mã | Là gì | Số phải gõ |
|---|---|---|
| CR3-9, CR3-12, CR3-15 | Co vuông có cánh hướng | — |
| CR3-17 | Co chữ Z, đã nhân hệ số Reynolds | L/W (H/W máy lấy của ống) |
| CR6-1 | Lưới | A1/Ao, phần trống n |
| CR9-1 | Van bướm | góc lá (H/W máy lấy của ống) |
| CR9-3, CR9-4 | Van nhiều lá song song, đối nhau | L/R = N·W/(2(H + W)), góc lá (mở hết: 0) |
| CR9-6 | Van chặn lửa kiểu rèm, loại B: 0,19 | — |
| ER4-1, ER4-3, SR4-1, SR4-3 | Côn chữ nhật; vuông tròn. ER ở phía hút, SR ở phía thổi | Ao/A1, góc; o là đoạn vào (ER), đoạn ra (SR) |
| ER7-1 | Co cong 90° sát miệng hút quạt ly tâm | r/H, L/H |
| SR2-1 | Xả thẳng ra ngoài: 1,0 | — |

Van, lưới chỉ tính khi khai. Van chặn lửa đã có Pa theo catalogue ở `HK_DPV` thì không khai thêm CR9-6. Côn ở quạt vẫn 4-6, 4-5: ER4-3, SR4-3 cho Co = 0 khi cổ quạt cùng tiết diện ống nên không thay.
Ô nghi lỗi in của sách: ER5-3 Cs ở Qs/Qc = 0,1 (2,15; ô kế 11,91), dưới 0,2 mã giữ tổn thất của ô 0,2; CR6-1 ở A1/Ao = 1,2, n = 0,65 in 0,36, dùng 0,52. Excel phụ kiện mẫu lệch sách ở SR5-14 (cả hai ô), SR5-1 (As/Ac = 0,75), SR4-3 (hai ô): dùng số của sách.

W là cạnh nằm trong mặt phẳng rẽ: co trên mặt bằng H/W = cao/rộng, co đứng H/W = rộng/cao.
Bảng 5-3 lập cho ống tròn, nay chỉ dùng cho miệng hút gắn trên ống và để so khi ngoài tỉ lệ của ER5-3; các bảng 5-7 tới 5-9 của cùng tài liệu chỉ dẫn dùng 5-3 cho ống chính chữ nhật. Biến của 5-3 là Q nhập / Q sau; tiêu đề in trong sách ghi nhầm.

### Bước 8 — Cột áp, ống xả dài nhất, động cơ
- Tính trọn tuyến cho từng miệng, lấy miệng có tổng lớn nhất (không phải miệng xa nhất).
- `H cần = 1,1·Σ ΔP` (an toàn 10 % như bảng mẫu). Ô Cột áp quạt chọn trống thì gợi ý làm tròn lên bội 50 Pa.
- `L xả lớn nhất = L xả + (H chọn − H cần)/(1,1·Pa/m của ống xả)`; `N = Q·H/(3,6·10⁶·η)` (kW, chỉ để tham khảo).

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|
| Mép dưới lớp khói, thấp nhất | Y ≥ 2 m | KHÔNG ĐẠT | `[C5]` |
| Mép dưới lớp khói, phạm vi công thức | Y ≤ 4 m | KHÔNG ĐẠT "ngoài phạm vi công thức (H.3)"; đã gõ đè Q thì CẢNH BÁO | `[C3]` |
| Lưu lượng đang dùng | Q dùng ≥ Q tính | CẢNH BÁO, in cả hai số | mục 4 |
| Diện tích vùng khói | A ≤ 3.000 m² | CẢNH BÁO "chia vùng" | `[C6]` `[C8]` |
| Phòng và hành lang | không chung một hệ | CẢNH BÁO | `[C6]` |
| Rộng cánh cửa | B trong 0,6–2,4 m | CẢNH BÁO, đã lấy mép bảng | `[C1]` |
| Diện tích một miệng hút (gian phòng) | A / số miệng ≤ 1.000 m² | CẢNH BÁO | `[C8]` |
| Chiều dài hành lang một miệng hút | L / số miệng ≤ 45 m thẳng, 30 m gấp khúc, 20 m vòng khép kín | CẢNH BÁO, nêu số miệng cần | `[C7]` |
| Chiều dài đoạn hành lang | L ≤ 60 m | CẢNH BÁO "tính lưu lượng cho từng đoạn" | `[C6]` |
| Vận tốc trong ống | V ≤ ô Vận tốc lớn nhất trong ống | CẢNH BÁO | quy ước |
| Vận tốc qua miệng | V ≤ ô Vận tốc lớn nhất qua miệng | CẢNH BÁO "tăng cỡ hoặc số miệng" | quy ước |
| Dáng ống | rộng / cao ≤ 4 | CẢNH BÁO "tăng cao ống hoặc chia hai hệ" | quy ước |
| Cỡ ống về phía quạt | không nhỏ lại | CẢNH BÁO (chỉ xảy ra khi sửa tay) | quy ước |
| Vùng của hệ đang mở | vùng quét cho đúng tên hệ | CẢNH BÁO "bấm Quét mặt bằng" | quy ước |
| Ống vào quạt | một ống | CẢNH BÁO "chưa kể tổn thất hộp góp" | — |
| Cột áp quạt | H chọn ≥ H cần | KHÔNG ĐẠT; ô trống thì THÔNG TIN "chưa chọn quạt" kèm gợi ý | bảng mẫu |

Số tạm tính KHÔNG đổi mức kết luận, chỉ ghi thêm "còn n số tạm tính (*)".

## 6. Cách đọc kết quả
- **CỘT ÁP QUẠT**: đi theo tuyến bất lợi nhất, từ miệng tới đầu xả; hàng vàng có dấu `*` là số tạm tính. **ĐOẠN ỐNG THAM KHẢO**: mọi đoạn; cột cuối có `x` là đoạn thuộc tuyến bất lợi.
- **LƯU LƯỢNG VÙNG**: cột Số miệng cần là số tính theo Q và diện tích (hoặc số đã gõ), chưa kể chiều dài hành lang; số miệng thật xem bảng ĐOẠN ỐNG.
- Chọn **Lớn nhất** mà vùng bất lợi về cột áp không phải vùng có Q lớn nhất: bảng CỘT ÁP ghi Q của vùng bất lợi, dưới bảng có dòng nói rõ. Quạt chọn theo Q quạt.
- Số nút đánh từ miệng bất lợi nhất (1) về quạt; số lớn hơn quạt một đơn vị là đầu xả, không có chỗ trên mặt bằng.
- KHÔNG ĐẠT cột áp: chọn quạt cột áp lớn hơn, tăng cỡ đoạn có Pa/m lớn, bớt co, rút ngắn ống xả.
- Ống dẹt quá 4 lần hoặc quá rộng: tăng Cao ống lớn nhất, hoặc chia hai hệ.
- Excel: đổi ô vàng, cỡ ống, chiều dài hoặc lưu lượng đầu tuyến thì tổng tự tính lại. Hệ số Co KHÔNG tự tra lại khi đổi cỡ: đổi cỡ thì tính lại trong plugin rồi xuất lại.

## 7. Ví dụ tính tay (dùng làm ca thử)
**Lưu lượng, phòng 134,42 m², Y = 2,5 m, không sprinkler**
- `Pf = 0,38·√134,42 = 4,406 m`; `G = 678,8·4,406·2,5^1,5·1,0 = 11.821,4 kg/h`.
- Vật cháy dạng sợi, γ = 6: `L = 11.821,4·9,81/6 = 19.328 m³/h`. Vật cháy rắn, γ = 5: `23.194 m³/h`. Có sprinkler, γ = 5: Pf = 12 m, `63.173 m³/h`.

**Cột áp, ca tầng hầm**: ống 400x200, Q 2.000 m³/h, ba miệng chia đều, cổ quạt Ø290, r/W 0,9, H chọn 250 Pa; phần còn lại mặc định.
| Dòng | Pa | Dòng | Pa |
|---|---|---|---|
| Miệng hút + OBD | 30 | Co cong 90° × 2, Co 0,36 | 2,323 |
| Van chặn lửa | 30 | Hợp lưu nút 4, Co 0,53 | 6,839 |
| Ống xả 6-7, 5,00 m, 2.000 m³/h | 10,344 | Hợp lưu nút 5, Co 0,41 | 11,903 |
| Đoạn 5-6, 2,46 m, 2.000 m³/h | 5,089 | Côn vào quạt, Co 0,16 | 4,645 |
| Đoạn 4-5, 5,00 m, 1.333 m³/h | 4,919 | Côn ra quạt, Co 0,48 | 13,935 |
| Đoạn 3-4; 2-3; 1-2, 667 m³/h | 0,453; 0,754; 0,394 | Co vát đứng, Co 1,07 | 31,064 |
| Khí rẽ vào đầu ống, Co 1,10 | 3,548 | Xả ra trời, Co 1,00 | 29,032 |

Tổng 185,240 Pa, an toàn 10 % 18,524 Pa: `H cần = 203,764 Pa`. H chọn 250 Pa: ĐẠT, ống xả dài nhất 25,318 m, động cơ 0,278 kW, còn 5 số tạm tính.

## 8. Giới hạn, giả thiết
- Cột áp tính theo khí tiêu chuẩn 1,204 kg/m³ như bảng mẫu; Q là thể tích khói. Phụ lục H không nêu cách làm tròn ρ: plugin không làm tròn giữa chừng.
- Chưa tính công thức (H.5) (bảo vệ cửa thoát nạn): bản in chưa đối chiếu được. Y > 4 m thì phải tính ngoài rồi gõ đè Q.
- Miệng hút gắn thẳng trên ống coi như nhánh 90° của bảng 5-3. Hệ số CR3-1, CR3-6 không kèm hiệu chỉnh Reynolds.
- H cần là cột áp toàn phần, đã kể áp động mất ở đầu xả. Catalogue ghi áp tĩnh thì cộng áp động ở cửa ra quạt rồi mới so.
- Hai nhánh đâm đầu vào nhau rồi cùng rẽ vào ống chung tra ER5-3, ghi "gần đúng": bảng lập cho ống chính chạy thẳng, số thật có thể cao hơn. Làm chạc đuôi én thì chọn ở ô `HK_CHAC`.
- Chưa kể: lọt khí qua van đóng (trừ khi gõ ô Khí rò), qua thành ống; hộp góp ở quạt; bù khí (phải thiết kế theo `[C12]`).
- Vận tốc ống, vận tốc miệng, hiệu suất quạt, bề dày tôn theo cỡ: CHƯA CÓ NGUYÊN VĂN quy chuẩn, là quy ước hoặc không tính.
- Chưa có: Q riêng từng miệng hoặc gõ đè từng vùng; tự nhận ống vẽ hai mép và chữ cỡ ống có sẵn; tự tránh cột; dãy công suất động cơ;
  lưu ô đã gõ vào bản vẽ; báo "bảng trên bản vẽ đã cũ"; bấm hàng bảng để tô sáng đoạn; hình 3D; một hệ nối nhiều tầng (sảnh thông tầng, trục chung).

## 9. Căn cứ (trích nguyên văn)
`[H:n]` = `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md`; `[D:n]` = `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md` (văn bản hợp nhất 92/2026/VBHN-TT-BXD), dòng n.

- `[C1]` TCVN 5687:2024, H.1 (tham khảo) — "G 1 = 3420 B⋅n⋅H¹,⁵ (H.1)"; "(H.2) nhà công cộng: G1 = 4300·B·n·H^1,5·Kd"; "B là chiều rộng của cánh cửa lớn hơn mở từ hành lang hay sảnh vào cầu thang hay ra ngoài nhà, tính bằng mét (m);"; "H là chiều cao của cửa đi; khi chiều cao cửa đi nhỏ hơn 2 m thì lấy H = 2 m; khi chiều cửa đi [sic] lớn hơn 2,5 m thì lấy H = 2,5 m;"; "1 – nếu lượng người thoát nạn từ 25 người trở lên qua một cửa;" "0,8 – nếu số người thoát nạn dưới 25 người đi qua một cửa;"; Bảng H.1 (B = 0,6; 0,9; 1,2; 1,8; 2,4 m): nhà ở 1,00; 0,82; 0,70; 0,51; 0,41, nhà công cộng 1,05; 0,91; 0,80; 0,62; 0,50; "CHÚ THÍCH: Với các giá trị trung gian của chiều rộng cánh cửa đi thì hệ số n được xác định bằng nội suy tuyến tính." — nguồn: `[H:25]`, `[H:178]`, `[H:30-37]`, `[H:49-55]`.
- `[C2]` H.2 — "Khối lượng khói đối với các phòng có diện tích dưới 1 600 m2 hay đối với bể khói cho phòng có diện tích lớn hơn cần được xác định theo công thức:"; "vật liệu cháy. Đối với các phòng có trang bị hệ thống phun nước chữa cháy (sprinkler) thì lấy giá trị Pf = 12 m. Nếu chu vi đám cháy giai đoạn đầu không thể xác định được thì cho phép xác định chu vi này theo công thức:" "4 ≤Pf =0,38A⁰,⁵ ≤12 (H.4)" "với A là diện tích của gian phòng hay của bể khói, tính bằng mét vuông (m2);…" — nguồn: `[H:63-73]`.
- `[C3]` H.2 — "(H.3) gian phòng: G = 678,8·Pf·Y^1,5·Ks"; "Y là khoảng cách từ mép dưới của vùng khói đến sàn nhà, tính bằng mét (m), đối với gian phòng lấy bằng 2,5 m, hoặc đo từ mép dưới của vách lửng hình thành bể khói đến sàn nhà"; "Ks là hệ số, lấy bằng 1,0; đối với hệ thống thải khói bằng hút tự nhiên kết hợp với chữa cháy bằng hệ phun nước sprinkler lấy bằng 1,2"; "CHÚ THÍCH sau (H.4): Với chu vi đám cháy giai đoạn đầu Pf > 12 m hay khoảng cách Y > 4 m thì lượng khói phải được xác định theo H.3 (mục H.3, công thức H.5; không phải công thức (H.3))." — nguồn: `[H:179-182]` (đã đối chiếu ba bản chép).
- `[C4]` H.3 — "γ là trọng lượng riêng của khói, được lấy theo tính toán từ tải trọng cháy và sản phẩm cháy; trường hợp thiếu các dữ liệu tính toán có thể lấy theo các giá trị sau:" "γv = 4 N/m3, t = 600 °C – khi chất cháy là dạng khí hay lỏng;" "γ = 5 N/m3, t = 450 °C – khi chất cháy ở dạng vật thể rắn;" "γ = 6 N/m3, t = 300 °C – khi vật cháy ở dạng sợi và khói được thải từ hành lang hay từ sảnh." (dòng đầu in nhầm γv, là của khói) — nguồn: `[H:100-105]`, `[H:183]`.
- `[C5]` QCVN 06, D.1.2 — "phải bảo đảm điều kiện biên dưới của lớp khói không thấp hơn 2 m" — nguồn: `[D:21]`.
- `[C6]` D.4 — "a) Từ các hành lang nêu tại các đoạn a), b), c) và d) của D.2 – cho mỗi đoạn chiều dài không lớn hơn 60 m;" "b) Từ các gian phòng nêu tại các đoạn e), f), g) và h) của D.2 – cho mỗi vùng khói có diện tích không lớn hơn 3 000 m2."; D.5 — "D.5 Thiết kế hệ thống hút xả khói bảo vệ các hành lang phải riêng biệt với hệ thống hút xả khói để bảo vệ các phòng." — nguồn: `[D:103]`, `[D:105]`, `[D:107]`.
- `[C7]` D.6 — "Chiều dài hành lang cần lắp một cửa thu khói như sau: − Không lớn hơn 45 m nếu là hành lang thẳng; − Không lớn hơn 30 m nếu là hành lang gấp khúc; − Không lớn hơn 20 m nếu là hành lang dạng vòng khép kín." — nguồn: `[D:111]`.
- `[C8]` D.7 — "Mỗi cửa thu khói chỉ được tính phục vụ cho một diện tích không quá 1 000 m2."; "Nếu sử dụng các bộ phận ngăn khói (màn ngăn khói) để phân chia gian phòng thành các vùng khói thì cho phép thiết kế chỉ bật một hệ thống hút xả khói tại vùng khói có cháy. Nếu sử dụng giải pháp giả định để phân chia gian phòng thành các vùng khói thì phải có cơ sở tính toán tương ứng và phải thiết kế bật tất cả các hệ thống hút xả khói đồng thời cho tất cả các vùng khói." — nguồn: `[D:115]`, `[D:117]`.
- `[C9]` D.9 b — "EI 120 – đối với các đường ống và kênh dẫn khói nằm bên ngoài phạm vi của khoang cháy mà hệ thống đó phục vụ; khi đó tại các vị trí đường ống và kênh khói đi xuyên qua tường, sàn ngăn cháy của khoang cháy không được lắp các van ngăn cháy loại thường mở; − EI 60 – đối với các đường ống và kênh dẫn khói nằm trong phạm vi của khoang cháy được phục vụ, khi sử dụng để thải khói từ các gara để xe dạng kín; − EI 45 – đối với đường ống và kênh dẫn khói theo phương đứng nằm trong phạm vi của khoang cháy được phục vụ, khi hút khói trực tiếp tại khu vực phục vụ đó; − EI 30 – đối với các trường hợp khác nằm trong phạm vi khoang cháy được phục vụ."; CHÚ THÍCH 4 — "Không yêu cầu giới hạn chịu lửa của đường ống, kênh dẫn khói và ống cấp không khí vào nếu thỏa mãn đồng thời các điều kiện sau: 1) ống được làm bằng thép mạ kẽm có chiều dày tối thiểu 1,2 mm; 2) toàn bộ chiều dài ống được bảo vệ bằng hệ thống sprinkler được thiết kế theo tài liệu chuẩn được áp dụng và các đầu phun được bố trí bên trên và bên dưới ống (không phụ thuộc vào kích thước ống); 3) ống và kết cấu treo, đỡ được thiết kế và thi công phù hợp với quy cách của đường ống quy định trong tiêu chuẩn áp dụng."; D.9 c (van) — "Van ngăn cháy loại thường đóng có giới hạn chịu lửa không thấp hơn: − EI 60 – đối với các gara để xe kín; − EI 45 – dùng cho việc xả khói trực tiếp từ các gian phòng được bảo vệ; − EI 30 – đối với các hành lang và sảnh khi lắp đặt van trên các ống nhánh từ giếng thu khói; − EI 30 – đối với các hành lang và sảnh khi lắp đặt van khói trực tiếp trên lỗ mở của giếng thu khói;" — nguồn: `[D:139]`, `[D:151]`, `[D:155]`.
- `[C10]` D.3 — "a) Các gian phòng có diện tích đến 200 m2, được trang bị hệ thống chữa cháy tự động bằng bọt hoặc nước (trừ gian phòng hạng nguy hiểm cháy A, B, các gian phòng liên thông trực tiếp với các buồng thang bộ không nhiễm khói N2 và N3, và các gara ô tô kín với việc đỗ xe thủ công (lái xe phải tự đỗ xe));" "b) Các gian phòng được trang bị chữa cháy tự động bằng khí, bột, aerosol (trừ các gara giữ xe kín với việc đỗ xe thủ công);" — nguồn: `[D:87]`, `[D:89]`.
- `[C11]` D.9 d (vị trí xả) — "Khói và sản phẩm cháy phải được xả ra bên ngoài nhà và công trình theo các phương án sau: − Xả lên trên mái nhà: phải bảo đảm khoảng cách tối thiểu 5 m từ vị trí xả khói đến cửa hút không khí của hệ thống cấp không khí chống khói." — nguồn: `[D:157]`, còn các phương án khác trong cùng đoạn.
- `[C12]` D.14.5 — "Để bù lại khối tích khói đã bị hút ra khỏi khu vực được bảo vệ bởi hệ thống hút xả khói, phải thiết kế cấp không khí vào theo cơ chế tự nhiên hoặc cưỡng bức" — nguồn: `[D:267]`, `[D:269]`.
- Hệ số phụ kiện: ASHRAE CR3-1, CR3-6 (ảnh trong bảng mẫu); fitting 2-1, 4-4, 4-5, 4-6, 5-3 của phụ lục Fitting Loss Coefficients, Principles of HVAC; các mã ER, SR, CR còn lại của ASHRAE Fundamentals 2001 SI, chương 34, trang 34.54–34.66. Đây là tài liệu kỹ thuật, không phải quy chuẩn Việt Nam.

## 10. Đối chiếu Excel tham khảo
- Bảng mẫu `13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/BANG_TINH_COT_AP_QUAT.xlsx`: plugin dùng đúng công thức từng cột, ra đúng 499,30 / 658,43 / 1.105,51 Pa của mẫu. File Excel plugin xuất giữ 28 dòng đầu của mẫu, sinh thân bảng theo số dòng thật.
- Bảng tính lưu lượng của hồ sơ cũ ra 19.316 m³/h cho phòng 134,42 m² vì làm tròn ρ = 0,612; plugin ra 19.328 m³/h, lệch 0,06 %.
- Bảng đó nhân thêm A/1.600 ("số bể khói 0,08") là sai: diện tích đã nằm trong Pf.

## 11. Tự động từ vùng
Lệnh `PCCC_TT_HK_TUDONG`, nút **Tự động từ vùng**. Kết quả chỉ để tham khảo: soát vùng, quạt, tuyến rồi mới dùng.

### 11.1 Cách bấm
1. Mở thẻ **Vùng tự động**, sửa ô công trình đã biết: Loại nhà, Số tầng, Chiều cao PCCC. Để trống cũng chạy, máy lấy mặc định và ghi lưu ý.
2. Bấm **Tự động từ vùng**, bấm hai góc cửa sổ quanh mọi mặt bằng cần xét. Chừa chỗ trống bên dưới cửa sổ: bảng kết quả vẽ ở đó.
3. Chờ máy chạy, mỗi tầng tới hơn một phút. Phím Esc dừng.
4. Đọc các dòng Lưu ý ở đầu trang. Hệ nào máy chưa làm được thì có lý do ở đó. Lưu ý chung của cả lượt còn in ở dòng Chung cuối bảng tổng hợp, trong thuyết minh và Excel của từng hệ.
5. Soát lưới vùng: cột Hút, Lý do, Xem lại. Sai thì bật tắt cột Hút.
6. Chọn từng hệ ở hộp cạnh nút Tự động từ vùng, soát thẻ Số liệu, thẻ Kết quả.
7. Sửa ô hoặc bật tắt vùng xong thì bấm lại **Tự động từ vùng**, Enter = cửa sổ lần trước. Bản vẽ cũ của máy được thay.

### 11.2 Máy làm gì
- Có vùng trên layer `PCCC_VUNG` thì dùng; tầng nào chưa có thì máy tự nhận và vẽ vùng lên layer đó. Vùng sai thì sửa polyline rồi chạy lại.
- Mỗi tên mặt bằng có số tầng là một tầng. Không đọc được tên thì mỗi cụm vùng cách nhau trên 5 m là một tầng, đánh số từ trái sang phải.
- Hành lang bị cắt thành nhiều mảnh chung cạnh, hoặc thông nhau qua ô mở không có cửa, thì gộp thành một vùng; Lưu ý ghi toạ độ từng ô mở để bạn soát. Ở giữa có cửa hay màn ngăn khói thì kéo ranh một vùng lùi khỏi chỗ giáp, khỏi ô mở trên 10 mm rồi chạy lại.
- Ô mở có cánh cửa, hoặc có một nét chắn ngang như cửa cuốn, thì để hai vùng riêng. Chỗ nào không chắc máy ghi toạ độ ở Lưu ý.
- Dò QCVN 06, D.2, D.3 theo tên phòng, hình vùng, ô công trình. Hành lang và phòng tách hệ riêng, mỗi tầng một hệ.
- Đặt quạt ở trục kỹ thuật có chữ, gần vùng nhất; không có thì hộp không chữ gần đó; không có nữa thì mảng tường ngoài đặc rộng từ 1 m, né ô cửa, cửa sổ, cột, thang ngoài nhà, lấy chỗ có cột áp nhỏ nhất. Không có mảng rộng thì lấy mảng từ 0,5 m; không có mảng nào thì máy đặt tạm và nhắc dời quạt. Ống rộng hơn mảng tường thì máy vẽ ống quay đứng, cạnh thấp nằm dọc tường, thêm côn chuyển trước tường, nhãn quạt có dòng "ống đứng"; bảng chưa cộng tổn thất thêm của côn này và của co khi ống quay đứng. Khung vẽ ở quạt là cỡ ống xuyên tường, không phải cỡ thân quạt. Ống xả đi ngoài tường thì tự soát cửa sổ, ban công phía trên, máy chỉ xét mặt bằng đặt quạt. Tự soát thêm hai thứ máy không nhận ra: chiếu nghỉ của thang ngoài nhà; cửa cuốn, lối mở chỉ vẽ hai nét trên bản vẽ không tô hatch tường.
- Phòng trên 3.000 m²: máy chia thành vùng khói không quá 3.000 m² (QCVN 06, D.7, D.4 b), cắt ở trục cột, không có lưới cột thì chia đều; mỗi vùng khói một hệ, tên có đuôi `-K1`, `-K2`, lưu lượng tính riêng. Đây là giải pháp giả định: mọi hệ của phòng phải chạy đồng thời; muốn chỉ chạy hệ ở vùng có cháy thì phải làm màn ngăn khói ở ranh.
- Phần vùng từ 8 m² mà không ống nào tới thì máy báo diện tích và toạ độ ở Lưu ý, phải tự vẽ thêm nhánh.
- Sảnh thông tầng: máy báo phải hút nhưng để tắt, chưa dựng được hệ nối nhiều tầng.

### 11.3 Số máy tự ước, phải soát
| Số | Máy lấy | Sửa ở |
|---|---|---|
| Rộng cánh cửa của hành lang | cánh cửa lớn đọc được ra thang hoặc ra ngoài, chưa xét cửa của sảnh mở thông với hành lang; không đọc được thì 0,9 m (quy ước) | ô Rộng cánh cửa lớn nhất |
| Ống không có trên mặt bằng | từ sàn tầng lên mái cộng 2 m, 2 co cong (quy ước) | ô Chiều dài, Số co ở phần đó |
| Số tầng nhà | 2, hoặc số mặt bằng quét được | ô Số tầng |
| Chiều cao PCCC | ước theo số tầng | ô Chiều cao PCCC |
| Tầng hầm | theo tên mặt bằng; không đọc được tên thì coi là tầng nổi | ô Mặt bằng là hầm |
| Chỗ đặt quạt | như 11.2 | kéo quạt rồi chạy lại Tự động từ vùng |
| Vùng giáp mặt ngoài | nhìn ra 3 m không gặp phòng nào | bật tắt cột Hút |

### 11.4 Kéo sửa
- Dời quạt: kéo block quạt rồi chạy lại Tự động từ vùng, máy đi ống theo chỗ mới và đo lại mảng tường ở đó, quạt lệch khỏi mặt tường tới 0,5 m vẫn đo được. Quạt đã có trên bản vẽ thì máy giữ nguyên chỗ; muốn máy chọn lại thì xoá quạt rồi chạy lại, khi đó tuyến đã kéo, cỡ ống đã sửa cũng vẽ lại từ đầu; có nét ống tự vẽ thì xoá cả nét đó. Ký hiệu quạt / trục đứng giữ như cũ, cần đổi thì chọn ở nút trạng thái `Kieu` của block quạt. Kéo quạt khỏi mảng tường máy đã đo mà chỉ bấm **3 Quét lại tuyến** thì máy nhắc: chỗ mới chưa kiểm cột, ô cửa, cửa sổ, bề rộng tường.
- Mở lại bản vẽ đã có hệ máy vẽ tự động: bấm **Tự động từ vùng**, quét lại hai góc. Quạt, tuyến đã sửa được giữ; số đã gõ phải gõ lại.
- Tự vẽ, thêm nhánh: làm như mục 2, bấm **3 Quét lại tuyến** rồi chọn cả tuyến cũ, miệng cũ lẫn nhánh mới; chọn nhầm thì Undo rồi bấm 3, Enter. Lần tự động sau máy giữ nguyên tuyến của hệ đó, chỉ tính lại.
- Muốn máy đi ống lại từ đầu thì xoá nét tự vẽ rồi chạy lại, hoặc bấm **2 Đề xuất tuyến** và chọn Co (Enter là giữ tuyến cũ); nét tự vẽ vẫn còn trên bản vẽ, không cần thì tự xoá.
- Đổi cỡ một đoạn: kéo bề rộng ngay trên block ống, hoặc sửa chữ ở nhãn, rồi bấm **3 Quét lại tuyến**.
- Đổi tên phòng rồi chạy lại: hệ cũ của phòng đó giữ tên, chỗ quạt và số đã gõ. Ranh vùng đổi trên 5 % diện tích thì số gõ cho vùng không còn dùng, Lưu ý kể ra để gõ lại.
- COPY mặt bằng đã có hệ rồi quét bản copy: máy đổi tên hệ của bản copy, bản gốc giữ nguyên.
- Phòng không còn phải hút: máy chỉ xoá hệ tự vẽ từ lúc mở AutoCAD mà bạn chưa sửa. Hệ khác để nguyên và báo, không cần thì bạn tự xoá.

### 11.5 Thay block
1. Vẽ sẵn block của bạn trên bản vẽ. Tên phải khác tên block mẫu (tên bắt đầu bằng `HK_`); trùng thì đổi bằng RENAME.
2. Bấm **Thay block**, chọn vai trò, bấm **Lấy block trên bản vẽ thay**, rồi bấm vào block đó.
3. Máy vẽ lại mọi hệ đang giữ. Vừa mở lại bản vẽ, chưa mở hệ nào thì hình chưa đổi: hệ máy vẽ tự động thì bấm **Tự động từ vùng**, hệ quét tay thì bấm **1 Quét mặt bằng** rồi **4 Vẽ kết quả**. Các bản vẽ sau cũng dùng block này. **Trả về mẫu** là bỏ block đã thay.
Block động có đúng tên tham số như block mẫu thì đổi cỡ theo ống: ống `Rong`, `Dai`; co `Rong`, `Kieu`; côn `Rong1`, `Rong2`, `Dai`; tê, chữ thập `Rong1`, `Rong2`, `RongN`; chạc ba `Rong`, `RongN`; miệng `Rong`, `Cao`; van `Rong`, `Loai`; quạt `Rong`, `Cao`, `Kieu`. Block khác thì máy co giãn cho khít khung block mẫu.

### 11.6 Hình trên mặt bằng
- Ống hai nét, màu 6. `RỘNGxCAO EInn` nằm giữa lòng ống, xoay theo ống; đoạn dài ghi lặp; lòng hẹp hơn chữ thì đặt sát ngoài ống. Trên một dãy miệng, cứ hai miệng ống mới đổi một nấc cỡ, theo lưu lượng lớn nhất trong nấc (đề xuất từ bản vẽ mẫu).
- Ống quá 4:1 ở cao 500 mà ô Cao ống lớn nhất chưa gõ thì máy nâng lên 600, rồi 700, kèm câu nhắc soát khoảng trống trên trần; hệ chỉ có kho, xưởng thì nâng tiếp tới 800, 1.000, 1.200, 1.500 (quy ước, không phải quy chuẩn), nhắc soát dầm mái và đường cầu trục. Đã gõ ô đó thì máy giữ số gõ, chỉ cảnh báo.
- Hành lang hẹp: nhãn nằm trong lòng hành lang; không đủ chỗ thì đưa ra chỗ trống gần nhất kèm nét dẫn, gần quạt tường thì ra phía ngoài nhà.
- Các đoạn thẳng hàng cùng cỡ, chỉ bị miệng hút cắt ra, chung một nhãn in; sửa nhãn đó là đổi cỡ cả khúc thẳng. Chỉ đổi một đoạn thì kéo bề rộng ống, hoặc sửa nhãn của đoạn đó ở layer `PCCC_TT_HK_SOAT`. Cạnh miệng: `SEAG <cỡ> + OBD`; các miệng sát nhau hơn bề dài nhãn thì chung nhãn, vd `4 x SEAG 400x400 + OBD`.
- EI ống theo D.9 b: gara kín 60, còn lại trong khoang cháy 30, ống đứng 45. EI van theo D.9 c: gara 60, hút thẳng từ phòng 45, hành lang, sảnh 30. Ống ra ngoài khoang cháy (EI 120) máy không tự biết, phải chọn lại ô Giới hạn chịu lửa.
- Quạt ở tường ngoài: thân quạt nằm dọc ống ở đoạn thẳng đầu tiên đủ chỗ kể từ tường, côn và nối mềm hai đầu, khung bao, khung số liệu, louver + lưới côn trùng ở tường. Không đoạn nào đủ dài thì chỉ vẽ ký hiệu quạt và nhắc kèm toạ độ. Hệ này không qua giếng thu khói nên không vẽ van MFD; gõ ô Số van chặn lửa thì máy vẽ.
- Trục đứng: chữ nhật đỏ, nét dẫn `TRỤC ĐỨNG <cỡ>` kèm tên hệ; van MFD sát trục, theo cỡ ống ngang. Cỡ trục chọn gần vuông, cạnh bội 50, không theo cao ống trên trần. Muốn kéo quạt dọc ống thì bật layer `PCCC_TT_HK_SOAT`, kéo ô ký hiệu ở tường.
- Chuỗi kích thước từ mặt tường (ranh vùng) qua tim từng miệng thẳng hàng, nằm bên không có ống nhánh.
- Phòng chia vùng khói: ranh nét đứt và chữ `VÙNG KHÓI K1 2.556 m²` ở layer `PCCC_TT_HK_RANH`, in được.
- Chỗ nối góc vuông mà hai phụ kiện quá sát nhau: máy vẽ hộp nối bằng nét, các ống dừng ở mép nhau, không có block phụ kiện nên bộ bóc khối lượng không đếm chỗ này.
- Chỗ nối ống góc lẻ không có hình khớp: máy không vẽ phụ kiện, khoanh vòng ở layer không in và ghi toạ độ ở Lưu ý.
- Không in: tim ống (`PCCC_TT_HK_TUYEN`), ranh vùng (`PCCC_TT_HK_VUNG`), số nút, m³/h từng đoạn, tên vùng (`PCCC_TT_HK_SOAT`).
- Phòng đã xét là không phải hút: ghi lý do ngay trong phòng. Lý do còn phải xem lại (công năng, số tầng) thì ghi ở layer không in. Phòng hẹp không vừa chữ thì kể ở Lưu ý.
- Nhắc thêm: ống rộng hơn 0,75 m phải xét đầu phun dưới ống (TCVN 7336:2021, 5.2.15); hệ chưa có bù khí (D.14.5).

### 11.7 Quạt gắn mái cho kho, xưởng
Ô `HK_KIEU`. **Tự chọn**: kho, xưởng (ở nhà sản xuất thì cả phòng không tên) nằm ở tầng trên cùng hoặc nhà một tầng thì gắn quạt mái, còn lại đi ống. Chỉ coi là tầng trên cùng khi đã gõ ô Số tầng, hoặc bản vẽ có cả mặt bằng mái; chưa chắc thì đi ống và nhắc một câu. **Mái**: mọi phòng phải hút, trừ hành lang. **Ống**: như 11.2.
- Vùng khói vẫn không quá 3.000 m². Số quạt ít nhất thoả cả ba: mỗi quạt tới 1.000 m² (QCVN 06, D.7), tới 33.000 m³/h (đề xuất: lớn nhất trong 3 hồ sơ mẫu có quạt mái), các vòng bán kính 17,84 m phủ kín vùng. Lưu lượng một quạt làm tròn lên 500 m³/h.
- Quạt ở giữa ô lưới cột; dời tới 1/4 nhịp mà bớt được quạt thì dời, dọc phương ngắn của nhà trước. Cách tường từ 2 m (đề xuất), cách quạt, cửa lấy gió có mã từ 5 m (D.9 d, D.13 c), né nóc gió, máng nước khi chúng nằm trên layer hoặc block có tên đó.
- Cột áp 300 Pa (đề xuất theo mẫu 07_066; gõ ô `HK_H` thì theo số gõ), nhãn chịu nhiệt lấy ở `bo_tri_chuong_exit.json`, khoá `gio_chiu_nhiet`: phải đối chiếu nhiệt độ khí tính toán và hạng phòng (D.9 a).
- Tên quạt `SEF-K1-01`; phòng không chia vùng khói thì `SEF-01`; có quạt ở nhiều tầng mái thì thêm `-T1`. Bảng tổng hợp và `doc.he` mỗi vùng một dòng: số quạt, m³/h một quạt, tổng.
- Mỗi quạt một cáp chống cháy riêng (`CAP_QUAT`) về tủ `TU_QUAT`; tới 14 quạt một tủ (đề xuất, mẫu 07_066). Tủ tựa mảng tường ngoài đặc, gần cửa, không chắn cửa. Cáp đi song song cách 0,8 mm trên giấy, không cắt nhau, không đè nhãn. Không có van MFD.
- Vòng ở layer `PCCC_TT_HK_VONG`, ngắt ở chỗ nhãn. Bóc khối lượng đếm quạt theo mã `QUAT_MAI`, tủ theo `TU_QUAT`, cáp theo layer, tự thêm khung chống dột.
- Chạy lại thì thay đúng hình quạt mái của lượt trước trong cửa sổ, quạt đã kéo tay cũng về chỗ máy chọn. Đổi ô Kiểu hút khói thì hình kiểu cũ bị xoá; hệ ống đã sửa tay thì giữ lại và báo.
- Phòng không rải được: Tự chọn thì đi ống và nhắc; chọn Mái thì báo kèm toạ độ, không vẽ.
- Mặt bằng vẽ kèo thép bằng hai nét song song dọc nhà (như 07_066): máy tưởng kèo là tường, chia xưởng thành nhiều phòng. Vẽ trước một polyline kín theo mép trong tường ở layer `PCCC_VUNG` rồi mới chạy.
