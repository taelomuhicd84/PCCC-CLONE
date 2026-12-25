# 19 — Sụt áp và thiết bị đóng cắt điện PCCC (QCVN 12:2014/BXD)

File này là nội dung nút **?** của hạng mục 19 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `19_SUT_AP_DONG_CAT/cad/*.cs` và nguồn ca thử
`04_KIEM_THU_TINH/Thu19_*.cs` (mục 7). Trị số máy đọc: `03_DU_LIEU_TINH/dien_ha_ap.json`. `[Cx]` = căn cứ mục 9. Trích dẫn ngắn: `[Q12:n]` = `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md` dòng n.
Ba mức nguồn: **quy chuẩn, tiêu chuẩn Việt Nam** (QCVN 12, TCVN 9206, TCVN 9207) · **tham khảo** (tài liệu nước ngoài, có tên, bảng, trang) · **quy ước** (thông lệ hoặc theo hồ sơ mẫu, sửa được ở ô).

---

## 1. Dùng khi nào
- Lập bảng "Tính toán cáp chính, sụt áp và thiết bị bảo vệ" cho điện cấp tới tủ báo cháy, tủ điều khiển xả khí, đèn sự cố, đèn chỉ dẫn thoát nạn, bơm chữa cháy, quạt.
- Trả lời bốn câu hỏi cho từng lộ: aptomat bao nhiêu ampe, dây bao nhiêu mm², điện áp tới cuối dây còn đủ không, aptomat có cắt nổi khi ngắn mạch không.
- Giới hạn bắt buộc: sụt áp từ đầu cấp điện tới mọi thiết bị không quá **5 %** `[C1]`; aptomat và dây phải hợp nhau `[C5]`; aptomat cắt được dòng ngắn mạch lớn nhất `[C6]`.

**Chữ hay gặp**
- **Lộ**: một thiết bị đóng cắt và một đoạn cáp, đi từ tủ này (Từ) tới tủ hoặc thiết bị kia (Đến).
- **Idm**: dòng điện tải thật sự dùng. **Itt**: Idm nhân hệ số an toàn, dùng để chọn aptomat.
- **AT**: dòng định mức của aptomat (In). **AF**: cỡ khung. **Icu**: dòng ngắn mạch lớn nhất aptomat cắt nổi, tính bằng kA.
- **Icp**: dòng cho phép của cáp theo bảng. **K**: hệ số giảm vì nóng và vì nhiều cáp nằm cạnh nhau. **Icp·K** là số cáp chịu được thật.
- **ΔU**: phần điện áp mất dọc dây. **Cộng dồn**: tổng ΔU của mọi đoạn, từ tủ nguồn tới cuối lộ.
- **MCB** (aptomat tép, tới 63 A), **MCCB** (aptomat khối, tới 800 A), **ACB** (máy cắt không khí, lớn hơn): ranh giới ampe là quy ước `[C19]`.

## 2. Cách dùng trong AutoCAD
1. Gõ `PCCC_TT_DIEN` (hoặc `PCCC_TINHTOAN` → **19 · Sụt áp, đóng cắt điện** → **Quét sơ đồ**), quét vùng sơ đồ nguyên lý điện (sơ đồ một sợi); Enter = cả model space.
   Máy đọc tên tủ, tên lộ, công suất (`0,093 kW`), aptomat (`MCB 2P 10A 16kA`), cáp (`2Cx2,5 + E2,5`), máy biến áp (`2500 kVA`). Chỗ đọc không chắc ghi ở "Lưu ý": phải xem lại.
2. Xem **bảng lộ**. Chữ đứng, màu thường = bạn gõ hoặc đọc từ bản vẽ. Chữ xanh nghiêng = máy chọn vì ô trống. Nền cam = thiếu số, hoặc cỡ gõ vào không có trong bảng, hoặc không cỡ nào đủ. Nền đỏ = gõ sai hoặc không đạt. Rê chuột vào ô để xem vì sao. Xoá trắng một ô = trả về cho máy chọn.
   Không có sơ đồ thì bấm **Thêm lộ** và gõ: **Đến**, **P**, **L**; lộ lấy điện từ tủ khác tủ nguồn thì gõ thêm **Từ** (tên tủ đó). Lộ cấp cho tủ thì để trống P, máy tự cộng.
   Thiếu ô Từ thì máy coi lộ lấy điện thẳng từ tủ nguồn: P của tủ không cộng được, sụt áp cộng dồn thiếu đoạn phía trên.
3. Nhập **chiều dài L** (sơ đồ một sợi không có số này). **Mở bản vẽ mặt bằng trước**, rồi chọn một lộ trong cửa sổ → bấm **Đo chiều dài** → chọn tuyến dây. Nút đo ở bản vẽ đang mở, nên quên đổi bản vẽ thì nhấn Esc, đổi rồi bấm lại. Lộ đã có L thì máy hỏi cộng thêm hay thay.
   Gõ lệnh `PCCC_TT_DIEN_L` thay cho bấm nút thì máy hỏi tên lộ (tên ở cột Đến), dù đang chọn sẵn một dòng.
   Đo trên mặt bằng chưa có đoạn đứng, đoạn đấu nối: gõ số mét thêm ở ô **Cộng thêm mỗi tuyến khi đo** (`DN_L_CONG`), từ 0 tới 500 m; ngoài khoảng đó máy không đo và báo sửa ô.
4. Xem **lưới tham số**: tên tủ nguồn, cách lắp cáp, số mạch đi chung, nhiệt độ, công suất máy biến áp. Sửa số nào khác công trình → **Tính**.
5. **Vẽ bảng** (`PCCC_TT_DIEN_BANG`: một bảng theo khuôn bảng tính cáp, bấm góc trên trái, gõ chiều cao chữ hoặc Enter; vẽ lại thì thay bảng cũ) · **Thuyết minh** (HTML, in ra PDF). Còn thiếu số liệu thì máy từ chối và nói thiếu gì, ở lộ nào.

Quét lại sơ đồ: ô bạn đã sửa và lộ bạn thêm tay giữ nguyên. Lộ có ô sửa tay mà vùng vừa quét không có thì vẫn giữ, có ghi ở "Lưu ý", ở thuyết minh và dưới bảng.
Quét sang bản vẽ khác thì thay cả bảng. Bảng đang có số gõ tay hoặc chiều dài đã đo thì máy hỏi `Giu` hay `Bo`: Enter là **giữ bảng cũ, không lấy số của bản vẽ mới**; chọn `Bo` mới thay.
- Máy nhận ra lộ cũ theo tủ cấp, tên lộ và thứ tự trong tủ đó. Bản vẽ chuyển lộ sang tủ khác, hoặc số lộ cùng tên trong một tủ thay đổi: "Lưu ý" nêu tên lộ, phải xem lại L vì số đo có thể là của tuyến cũ. Hai tủ trùng tên trên bản vẽ thì máy chỉ phân biệt được theo thứ tự: nên đặt tên khác nhau.
- Đổi tên tủ ở ô Đến thì ô Từ của các lộ sau nó đổi theo, cả lộ mới quét về còn ghi tên cũ.
- Sơ đồ không ghi tủ cấp điện: máy không tự coi là tủ nguồn, báo CẢNH BÁO tới khi bạn gõ ô Từ.
- Đo cộng thêm mà ô L đang có chữ không đọc được ("0,05 km", "khoảng 50"): máy không ghi, sửa ô L trước.

## 3. Số liệu vào
### 3.1 Cột của bảng lộ (một dòng một lộ)
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Để trống thì | Căn cứ |
|---|---|---|---|---|---|---|
| `TU` | Từ: tủ cấp điện cho lộ | — | — | sơ đồ, nhập | lộ gõ tay: ô Tên tủ nguồn (`DN_NGUON`); lộ quét về: chưa rõ, CẢNH BÁO | — |
| `DEN` | Đến: tủ hoặc thiết bị nhận điện | — | — | sơ đồ, nhập | bắt buộc, mỗi lộ một tên. DB-1.1 và DB-11 là hai tên; TĐ-UT và TD UT là một | — |
| `TEN` | Tên phụ tải, in ra bảng | — | — | sơ đồ, nhập | không in tên | — |
| `LOAI` | Loại tải: DEN (đèn), DIEU_KHIEN (tủ điều khiển), DONG_CO (bơm, quạt, thang máy), TU (tủ phân phối) | — | — | nhập | máy đoán theo tên | `[C2]` |
| `PHA` | Số pha: 1 hoặc 3 | — | — | sơ đồ, nhập | theo số cực, số lõi, lộ nhận điện; không có thì 1. Cáp 3C không phải động cơ: tính 1 pha (hai lõi và PE), có nhắc | — |
| `P` | Công suất đặt | P | kW | sơ đồ, nhập | tổng các lộ nhận điện từ tủ này, xem bước 1 | `[C10]` |
| `KC` | Hệ số nhu cầu | kc | % | nhập | 100 | bơm chữa cháy, tủ cấp cho bơm phải 100 %, gõ nhỏ hơn thì máy CẢNH BÁO `[C10]`; còn lại quy ước |
| `COS` | Hệ số công suất | cosφ | — | nhãn máy | ô Hệ số công suất mặc định (`DN_COS`); lộ cấp cho tủ: gộp từ các lộ nhận điện, xem bước 1 | — |
| `ETA` | Hiệu suất động cơ | η | — | nhãn động cơ | 1 | — |
| `IST` | Dòng khởi động gấp mấy lần Idm | Ikđ/Idm | — | catalogue động cơ | CẢNH BÁO chưa kiểm lúc khởi động | `[C10]` |
| `TB` | Loại thiết bị: MCB, MCCB, ACB | — | — | sơ đồ, nhập | theo AT và dòng ngắn mạch, xem bước 3 | quy ước `[C19]` |
| `CUC` | Số cực | Pole | P | sơ đồ, nhập | 1 pha: 2; 3 pha: 3 | quy ước |
| `AF` | Cỡ khung, không được nhỏ hơn AT | AF | A | sơ đồ, nhập | cỡ khung nhỏ nhất ≥ AT; MCCB từ 100 A | quy ước |
| `AT` | Dòng định mức của thiết bị | AT | A | sơ đồ, nhập | cỡ nhỏ nhất hợp lệ, xem bước 3 | `[C5]` `[C19]` |
| `ICU` | Khả năng cắt ngắn mạch | Icu | kA | sơ đồ, catalogue | cỡ nhỏ nhất ≥ dòng ngắn mạch, khi đã biết máy biến áp | `[C6]` |
| `VT` | Chỗ đặt thiết bị: DAU = trong tủ cấp điện, CUOI = trong tủ nhận điện | — | — | sơ đồ, nhập | DAU | `[C7]` |
| `CAP` | Loại cáp. Tên quyết định cách điện: có XLPE, CXV, EPR là XLPE; chỉ có PVC, CV, CVV, VV là PVC; không cho biết thì theo ô Cách điện mặc định (`DN_CACH_DIEN`), kèm CẢNH BÁO. Cáp nhôm (Al, AXV, AVV, ABC) bị chặn | — | — | sơ đồ, nhập | ô Loại cáp mặc định (`DN_CAP`) | `[C11]` |
| `SOI` | Số cáp đi song song cho một lộ. Cáp một lõi: số sợi của MỖI pha, không phải tổng số sợi | n | — | sơ đồ, nhập | 1; một cáp không đủ thì máy tăng, tối đa 6 | `[C21]` |
| `LOI` | Số lõi mang điện: 1C, 2C, 3C, 4C | — | — | sơ đồ, nhập | cách lắp B1, F: 1C; cách khác: 1 pha 2C, 3 pha động cơ hoặc không có trung tính 3C, 3 pha khác 4C | — |
| `S` | Tiết diện dây pha | S | mm² | sơ đồ, nhập | cỡ nhỏ nhất hợp lệ, xem bước 5 | `[C2]` `[C5]` `[C1]` |
| `N` | Tiết diện dây trung tính của MỖI cáp; 0 = không có | N | mm² | sơ đồ, nhập | bằng dây pha; động cơ 3 pha: 0 | `[C3]` |
| `PE` | Tiết diện dây bảo vệ (tiếp địa) của MỖI cáp; 0 = bản vẽ không ghi | PE | mm² | sơ đồ, nhập | theo Bảng 2, không dưới 2,5 mm² (cáp đi hở C, E, F: 4 mm²), xem bước 5 | `[C4]` |
| `CACH` | Cách lắp cáp: B1, B2, C, E, F, D | — | — | nhập | ô Cách lắp mặc định (`DN_CACH`) | `[C12]` |
| `L` | Chiều dài cáp MỘT chiều | L | m | đo trên mặt bằng, nhập | bắt buộc | — |

### 3.2 Tham số chung
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `DN_NGUON` | Tên tủ nguồn, nơi bắt đầu cộng sụt áp. TBA, MBA, MSB, trạm biến áp cũng được coi là nguồn | — | — | nhập | Tủ điện tổng | — |
| `DN_U1` | Điện áp pha, dùng cho lộ 1 pha | U1 | V | nhập | 220 | `[C10]` |
| `DN_U3` | Điện áp dây, dùng cho lộ 3 pha | U3 | V | nhập | 380 | `[C10]` |
| `DN_SBA` | Công suất máy biến áp | SBA | kVA | sơ đồ, nhập | trống = chưa kiểm khả năng cắt | `[C6]` |
| `DN_UK` | Điện áp ngắn mạch của máy biến áp | uk | % | nhãn máy | trống = tra theo kVA: tới 630: 4; tới 1250: 5; tới 2500: 6; tới 6300: 7; lớn hơn: 8 | `[C16]` |
| `DN_DU0` | Sụt áp có sẵn từ máy biến áp tới tủ nguồn | ΔU0 | % | nhập | 0 | `[C1]` tính từ điểm đầu cấp điện |
| `DN_COS` | Hệ số công suất mặc định, cho lộ để trống ô cosφ | cosφ | — | nhập | 0,8 | quy ước, theo hồ sơ mẫu |
| `DN_KAT` | Hệ số an toàn của dòng tính toán | K | — | nhập | 1,2 | quy ước, theo hồ sơ mẫu |
| `DN_DU_MAX` | Sụt áp cho phép tới tải. Gõ quá 5 % thì lộ vượt 5 % ra CẢNH BÁO | ΔUmax | % | nhập | 5 | `[C1]` |
| `DN_DU_TU` | Sụt áp tới tủ khi máy chọn dây. Không phải điều kiện đạt | — | % | nhập | 3 | quy ước: chừa 2 % cho đoạn từ tủ tới tải |
| `DN_DU_KD` | Sụt áp cho phép lúc động cơ khởi động | ΔUkđ | % | nhập | 15 | `[C10]` |
| `DN_COS_KD` | cosφ lúc khởi động | cosφkđ | — | nhập | 0,35 | quy ước |
| `DN_CAP` | Loại cáp mặc định, cho lộ để trống ô Loại cáp; tên này cũng quyết định cách điện của lộ đó | — | — | nhập | Cu/XLPE/PVC-FR | `[C11]` |
| `DN_CACH_DIEN` | Cách điện khi tên cáp (cả tên ở ô Loại cáp mặc định, `DN_CAP`) không cho biết: XLPE (90 °C) hoặc PVC (70 °C) | — | — | chọn | XLPE | `[C12]` |
| `DN_CACH` | Cách lắp mặc định, cho lộ để trống ô Cách lắp | — | — | chọn | E | `[C12]` |
| `DN_X` | Điện kháng của cáp | x | Ω/km | catalogue cáp | trống = 0,1 tới 16 mm²; 0,08 từ 25 mm² | `[C15]` |
| `DN_L_CONG` | Mét cộng thêm cho mỗi lần đo (đoạn đứng, đấu nối) | — | m | nhập | 0 | — |
| `DN_NHOM` | Cách xếp các cáp cạnh nhau: TU DONG (máy ghép theo cách lắp), THANG (một lớp trên thang cáp), MANG (một lớp trên máng đục lỗ), TUONG (một lớp sát tường, sàn, máng kín), BO (bó chung, chung ống), RIENG (đi riêng) | — | — | chọn | TU DONG | `[C13]` |
| `DN_SO_MACH` | Số mạch đi chung | — | — | nhập | trống = tổng số cáp trong bảng, kể cả cáp song song máy chọn; cáp chôn đếm riêng với cáp trong không khí | `[C13]` |
| `DN_NHIET` | Nhiệt độ không khí chỗ đặt cáp, để tra K6 | — | °C | nhập | 40 | `[C13]`; mặc định theo hồ sơ mẫu |
| `DN_NHIET_DAT` | Nhiệt độ đất, để tra K1 (chỉ cáp chôn, cách D) | — | °C | nhập | 25 | `[C13]`; mặc định theo hồ sơ mẫu |
| `DN_K1` | Hệ số nhiệt độ đất (chỉ cách D) | K1 | — | nhập | trống = tra theo ô Nhiệt độ đất (`DN_NHIET_DAT`) và cách điện | `[C13]` |
| `DN_K2` | Hệ số độ chôn sâu (chỉ cách D) | K2 | — | nhập | 1 | quy ước, theo hồ sơ mẫu |
| `DN_K3` | Hệ số nhiệt trở của đất (chỉ cách D) | K3 | — | nhập | 1 | `[C13]` |
| `DN_K4` | Hệ số nhóm mạch chôn chung (chỉ cách D) | K4 | — | nhập | trống = tra theo số mạch đi chung, coi như các cáp chôn sát nhau; bảng chỉ tới 6 mạch | `[C13]` |
| `DN_AT_MIN` | Aptomat nhỏ nhất máy được chọn | — | A | nhập | 10 | quy ước, theo hồ sơ mẫu |
| `DN_DT` | Đặc tính cắt của MCB: B, C, D | — | — | catalogue | C | `[C19]` |

**Sáu cách lắp cáp** (tên theo bảng tham khảo `[C12]`): **B1** dây đơn trong ống đặt trên tường · **B2** cáp nhiều lõi trong ống đặt trên tường · **C** cáp cố định sát tường ·
**E** cáp nhiều lõi trên thang, máng thoáng · **F** cáp một lõi trên thang, máng thoáng (bảng chỉ có từ 25 mm²) · **D** cáp chôn đất. B1, B2 chỉ có tới 120 mm².

**Cách xếp phải đi với cách lắp** `[C13]`: THANG, MANG đi với E, F · TUONG đi với C · BO, RIENG đi với mọi cách. Để `TU DONG` thì máy tự ghép: E, F lấy THANG; C lấy TUONG; B1, B2 lấy BO.
Gõ cặp lệch thì máy vẫn tính theo ô gõ, kèm CẢNH BÁO; gõ Lõi 2C, 3C, 4C với B1, F cũng vậy. Cáp chôn (D) không dùng cách xếp, dùng K1 đến K4.

## 4. Công thức từng bước
### Bước 1 — Dòng điện của tải
`Ptt = P·kc` (kW). Bơm chữa cháy: kc = 100 % `[C10]`.

Lộ cấp cho tủ mà để trống P, cosφ thì máy gộp từ các lộ nhận điện từ tủ đó. Với mỗi lộ, `Pi = Ptt/η` là công suất lấy từ lưới (động cơ lấy nhiều hơn công suất ghi trên trục):
- `P = Σ Pi`; `cosφ = Σ Pi/√((Σ Pi)² + (Σ Pi·tanφi)²)`.
- Động cơ dự phòng không cộng vào tủ `[C10]`. Máy nhận ra khi loại tải là DONG_CO và tên có chữ "dự phòng". Dây và aptomat của chính nó vẫn tính đủ. Tủ chỉ cấp cho động cơ dự phòng thì vẫn cộng.
- Động cơ dự phòng lớn nhất mà lớn hơn tổng các tải khác thì tủ lấy P, cosφ của nó: phần ngoại lệ của 5.9 đòi dây và aptomat phải đủ cho động cơ dự phòng khi nó chạy.
- Tủ 3 pha phía sau chỉ có đúng một tải 1 pha: Idm, ΔU của lộ cấp tủ tính theo công thức 1 pha, vì cả dòng đi trên một pha và về trung tính. Tủ có từ hai tải 1 pha thì tính như chia đều ba pha, có câu nhắc dưới bảng.

Dòng định mức:
- 1 pha: `Idm = Ptt·1000/(U·cosφ·η)` (A)
- 3 pha: `Idm = Ptt·1000/(√3·U·cosφ·η)` (A)

### Bước 2 — Dòng tính toán
`Itt = 1,2·Idm` (A). Hệ số 1,2 là quy ước, sửa ở ô Hệ số an toàn dòng tính toán (`DN_KAT`). Itt chỉ dùng để chọn aptomat; sụt áp tính theo Idm.

### Bước 3 — Chọn aptomat (khi để trống)
- AT = cỡ nhỏ nhất trong dãy 6, 10, 16, 20, 25, 32, 40, 50, 63, 80, 100, 125, 160, 200, 250, 315, 400, 500, 630, 800, 1000, 1250, 1600, 2000, 2500, 3200 A thoả cả ba: `AT ≥ Itt`; AT không dưới ô AT nhỏ nhất (`DN_AT_MIN`); lớn hơn AT của mọi lộ con phía sau.
- AF = cỡ khung nhỏ nhất ≥ AT trong dãy 32, 63, 100, 125, 160, 250, 400, 630, 800, 1000, 1600, 2000, 2500, 3200 A. MCCB lấy từ 100 A trở lên (quy ước: khung MCCB nhỏ nhất hay gặp).
- Loại: AT tới 63 A là MCB, tới 800 A là MCCB, lớn hơn là ACB. Dòng ngắn mạch tại chỗ đặt trên **25 kA** thì chọn MCCB dù AT nhỏ, vì dãy khả năng cắt của MCB dừng ở 25 kA `[C19]`.
- Icu = cỡ nhỏ nhất ≥ dòng ngắn mạch (bước 8) trong dãy 6, 10, 16, 25, 36, 50, 65, 85, 100, 150 kA, khi đã biết máy biến áp.

Dãy AT tới 125 A: tham khảo `[C19]`; các cỡ lớn hơn, dãy AF, dãy Icu: quy ước, kiểm lại theo catalogue của hãng.

### Bước 4 — Dòng cho phép của cáp
`Icp·K = Icp·n·K1·K2·K3·K4·K5·K6` (A), n = số cáp song song. Điều kiện `[C5]`: `Idm ≤ AT ≤ Icp·K`.
- Icp tra theo vật liệu cách điện, số ruột mang tải (1 pha: 2; 3 pha: 3), cách lắp, tiết diện `[C12]`.
- Cáp đặt trong không khí: K5 = hệ số nhóm, K6 = hệ số nhiệt độ không khí `[C13]`; K1 đến K4 bằng 1.
- Cáp chôn (cách D): K1 tra theo nhiệt độ đất và cách điện, K4 tra theo số mạch đi chung `[C13]`; K2, K3 lấy ở ô nhập; K5, K6 bằng 1.
  K4 khi các cáp chôn sát nhau: 1 mạch 1; 2 mạch 0,75; 3 mạch 0,65; 4 mạch 0,60; 5 mạch 0,55; 6 mạch 0,50. Trên 6 mạch: ngoài bảng, máy báo thiếu, phải gõ ô Nhóm mạch chôn trong đất (`DN_K4`). Các cáp chôn cách xa nhau thì K4 lớn hơn: gõ ô đó theo bảng gốc.
- Nhiệt độ hoặc số mạch nằm giữa hai cột của bảng: lấy cột bất lợi hơn. Xếp một lớp quá 9 mạch: giữ trị của 9 mạch. Bó (BO) quá 20 mạch: ngoài bảng, máy báo thiếu, phải gõ ô Số mạch đi chung (`DN_SO_MACH`).
- Máy tự thêm cáp song song thì đếm lại số mạch rồi tính lại, tới khi số cáp không đổi. Lộ không cỡ dây nào đủ thì kể 6 cáp; lộ thiếu hệ số vì số mạch vượt bảng thì kể số cáp đã chọn ở lượt trước.

Quy chuẩn còn đòi `I2 ≤ 1,45·Iz`. Điều này tự thoả khi `AT ≤ Icp·K`, vì I2 không quá 1,45·AT với MCB và 1,3·AT với MCCB `[C20]`.

### Bước 5 — Chọn dây (khi để trống)
- **Dây pha S** = cỡ nhỏ nhất thoả cả ba: không nhỏ hơn 1,5 mm² (đèn), 2,5 mm² (tủ điều khiển, động cơ), 4 mm² (tủ phân phối) `[C2]`; `Icp·K ≥ AT`; sụt áp cộng dồn không quá giới hạn (ô Sụt áp cho phép tới tải, `DN_DU_MAX`; lộ cấp tủ: ô Sụt áp tới tủ khi máy chọn dây, `DN_DU_TU`).
  Phía trên đã quá giới hạn sụt áp thì tăng dây của lộ này không cứu được: máy chọn theo dòng điện.
- **Trung tính N** = S, cả 1 pha và 3 pha. Động cơ 3 pha không có trung tính; lộ 3 pha gõ Lõi = 3C cũng vậy, nếu phía sau không có tải 1 pha.
  Quy chuẩn cho N nhỏ hơn S khi lộ 3 pha có S trên 16 mm², nhưng phải đủ cả ba điều kiện `[C3]`: tải cân bằng giữa các pha và ít sóng hài; N có bảo vệ quá dòng; N ≥ S/2 và ≥ 16 mm². Muốn dùng thì gõ N, máy sẽ CẢNH BÁO để bạn soát ba điều kiện đó.
- **Dây PE bằng đồng** `[C4]`: S tới 16 mm² thì PE = S; S trên 16 tới 35 mm² thì PE = 16; S trên 35 mm² thì PE ≥ S/2, lấy cỡ chuẩn kế trên. PE đi riêng, không chung vỏ cáp hay chung ống với dây pha: từ 2,5 mm² khi có bảo vệ cơ, từ 4 mm² khi không có.
  Máy không biết PE đi chung hay đi riêng nên lấy mức của dây đi riêng: cách lắp C, E, F (đi hở) không chọn dưới 4 mm²; B1, B2, D (trong ống, chôn đất) không chọn dưới 2,5 mm².

### Bước 6 — Sụt áp
- Điện trở lúc dây nóng: `r = r20·[1 + 0,004·(θ − 20)]` (Ω/km); θ = 90 °C với XLPE, 70 °C với PVC. XLPE: `r = 1,28·r20` `[C14]` `[C15]`.
- 1 pha: `ΔU = 2·Idm·(L/1000)·(r·cosφ + x·sinφ)` (V). 3 pha: `ΔU = √3·Idm·(L/1000)·(r·cosφ + x·sinφ)` (V). n cáp song song: r, x chia n.
- `ΔU% = 100·ΔU/U`, U là 220 V với lộ 1 pha, 380 V với lộ 3 pha.
- `Cộng dồn = DN_DU0 + ΔU% của mọi lộ phía trên + ΔU% của lộ`. So với 5 % `[C1]`.

### Bước 7 — Sụt áp khi động cơ khởi động (chỉ khi đã nhập ô Ikđ/Idm)
Động cơ để trống ô Ikđ/Idm thì máy CẢNH BÁO chưa kiểm. Dưới đây `IST` là số ở ô đó.
Trên lộ của động cơ: ΔU tính với dòng `IST·Idm` và cosφ khởi động. Trên các lộ phía trên: ΔU thường, cộng ΔU của phần dòng tăng thêm `(IST − 1)·Idm`. Tổng so với 15 % `[C10]`.

### Bước 8 — Dòng ngắn mạch lớn nhất: aptomat có cắt nổi không
Chỉ tính khi biết công suất máy biến áp.
- `U20 = 1,05·DN_U3` (V) `[C17]`. Điện kháng máy biến áp: `Xba = uk/100·U20²/(S·1000)` (Ω). Bỏ qua điện trở máy biến áp và lưới phía trên: dòng tính ra lớn hơn thật, an toàn.
- Tủ còn 3 pha: `Ik = U20/(√3·√(R² + X²))`, R = tổng r20·L của dây pha, X = Xba + tổng x·L của dây pha.
- Tủ đã qua lộ 1 pha: `Ik = (U20/√3)/√(R² + X²)`, R, X cộng cả dây pha và dây trung tính.

Lấy điện trở ở 20 °C, vì dây nguội thì dòng ngắn mạch lớn nhất. Điều kiện `[C6]`: `Icu ≥ Ik` tại chỗ đặt aptomat.

### Bước 9 — Dòng ngắn mạch nhỏ nhất: chạm chập cuối dây aptomat có cắt ngay không
Dây dài và nhỏ thì dòng ngắn mạch cuối dây rất nhỏ, aptomat tưởng là quá tải và cắt chậm. Công thức gần đúng, tham khảo `[C18]`:
- Có trung tính: `IkMin = 0,8·U1/(1,5·0,018·Σ(L/S + L/N))` (A).
- 3 pha không trung tính: `IkMin = 0,8·U3/(1,5·0,018·2·Σ(L/S))` (A).

Σ kể mọi đoạn từ tủ nguồn. S từ 120 mm² nhân thêm hệ số ksec. Có n cáp song song: đoạn phía trên thay S bằng n·S; đoạn của chính lộ thay S bằng kpar·S, `kpar = 4·(n − 1)/n` (2 cáp: 2; 3 cáp: 2,67; 4 cáp: 3), vì chỉ một trong các cáp bị chạm chập.

Công thức này bỏ trở kháng máy biến áp, nên dây ngắn và to thì ra số lớn hơn cả dòng ngắn mạch lớn nhất. Khi đã biết máy biến áp, máy chặn lại theo Ik lớn nhất ở cuối lộ (bước 8):
- Có trung tính: IkMin không quá Ik lớn nhất ở cuối lộ.
- Không có trung tính: IkMin không quá `√3/2·Ik` (0,866 lần), vì ngắn mạch nhỏ nhất ở đó là chập hai pha: `U20/(2·Z)` so với chập ba pha `U20/(√3·Z)`.

So với **ngưỡng cắt tức thời**, tức dòng mà từ đó aptomat chắc chắn cắt ngay:
- MCB `[C19]`: loại B 5·AT, loại C 10·AT, loại D 20·AT.
- MCCB `[C18]`: `1,2·10·AT`, nhưng không dưới `1,2·500 = 600 A`, vì MCCB cỡ nhỏ đặt sẵn ngưỡng từ cố định 500 A. 1,2 là sai số của ngưỡng.
- ACB `[C18]`: `1,2·10·AT`.

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
Mỗi phép kiểm nêu lộ bất lợi nhất và tên mọi lộ không đạt.

| Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|
| Đủ số liệu | mọi lộ có đủ số để tính | CẢNH BÁO, nêu chỗ thiếu; chưa cho vẽ bảng, ghi thuyết minh | — |
| Dòng điện và thiết bị bảo vệ | Idm ≤ AT; nên Itt ≤ AT | Idm > AT: KHÔNG ĐẠT; Itt > AT ≥ Idm: CẢNH BÁO | QCVN 12:2014 2.6.3.1 `[C5]` |
| Hệ số nhu cầu của bơm | Kc của bơm và của tủ có bơm phía sau = 100 % (nhận bơm theo động cơ có tên BƠM) | CẢNH BÁO: máy vẫn tính theo số đã gõ; bơm không dùng cho chữa cháy thì bỏ qua | TCVN 9206:2012 5.10 `[C10]` |
| Cỡ khung thiết bị | AT ≤ AF | KHÔNG ĐẠT: ghi nhầm một trong hai số | định nghĩa cỡ khung |
| Dòng cho phép của cáp | AT ≤ Icp·K | KHÔNG ĐẠT: dây nóng quá mà aptomat chưa cắt. CẢNH BÁO khi tên cáp không cho biết cách điện; khi cáp một lõi mà gõ Số cáp từ 3 (dễ nhầm tổng số sợi với số sợi mỗi pha) | QCVN 12:2014 2.6.3.1 `[C5]` |
| Cách xếp cáp và cách lắp | cách xếp đi với cách lắp (mục 3.2); số cáp song song không nhiều hơn số mạch đã gõ (cáp chôn: chỉ xét điều này, khi trống ô Nhóm mạch chôn trong đất, `DN_K4`); cáp nhiều lõi không đi với B1, F | CẢNH BÁO: K5 lấy nhầm hàng của bảng, hoặc K4, K5 tra thiếu mạch | tham khảo `[C13]` |
| Sụt áp cộng dồn | ≤ ô Sụt áp cho phép tới tải (`DN_DU_MAX`), mặc định 5 % | KHÔNG ĐẠT. Gõ ô đó quá 5 %: lộ trên 5 % mà chưa quá số gõ là CẢNH BÁO, căn cứ ghi là ngưỡng gõ tay | QCVN 12:2014 2.1.7 `[C1]` |
| Đủ đường cấp điện từ nguồn | có lộ cấp điện tới tủ đầu | CẢNH BÁO: cộng dồn chưa kể đoạn từ tủ nguồn tới tủ này; sơ đồ không ghi tủ cấp thì gõ ô Từ | QCVN 12:2014 2.1.7 `[C1]` |
| Khả năng cắt ngắn mạch | Icu ≥ Ik tại chỗ đặt | KHÔNG ĐẠT. CẢNH BÁO khi chưa có công suất máy biến áp, lộ chưa nối tới nguồn, hoặc gõ MCB ở chỗ cần trên 25 kA | QCVN 12:2014 2.3.4.2, 2.6.5.4 a `[C6]` |
| Chỗ đặt thiết bị bảo vệ | đặt ở đầu đường dây | CẢNH BÁO: đường dây chưa có thiết bị bảo vệ ở đầu | QCVN 12:2014 2.6.3.2 a, 2.6.5.2 a `[C7]` |
| Cắt tức thời khi ngắn mạch cuối dây | IkMin ≥ ngưỡng cắt tức thời | CẢNH BÁO: tăng tiết diện hoặc chọn đặc tính B. Chạm vỏ: phải có RCD | QCVN 12:2014 2.6.5.4 b, 2.4.2.2 `[C8]`; công thức tham khảo `[C18]` |
| Chọn lọc giữa hai cấp | AT lộ cấp > AT lộ con | CẢNH BÁO: một lộ hỏng có thể làm mất điện cả tủ | QCVN 12:2014 2.3.8.5 `[C9]` |
| Tiết diện dây pha nhỏ nhất | S ≥ cỡ nhỏ nhất theo loại tải, bước 5 | KHÔNG ĐẠT. Lộ cấp tủ dưới 6 mm² có thêm câu nhắc: không được đi trục đứng cấp điện cho tầng | QCVN 12:2014 2.1.5.1 `[C2]` |
| Tiết diện dây trung tính | N ≥ S; 3 pha trên 16 mm² thì N ≥ S/2 và ≥ 16 mm² | KHÔNG ĐẠT; đủ mức nhỏ nhất mà nhỏ hơn S: CẢNH BÁO. Nhiều cáp song song (1C, 3C) mà gõ N: CẢNH BÁO, N tính cho mỗi cáp | QCVN 12:2014 2.1.5.2 `[C3]` |
| Tiết diện dây PE | theo Bảng 2, bước 5 | KHÔNG ĐẠT; đủ Bảng 2 mà dưới 2,5 mm² (C, E, F: dưới 4 mm²): CẢNH BÁO "chỉ được khi chung vỏ cáp, chung ống với dây pha"; PE = 0: CẢNH BÁO "bản vẽ không ghi dây PE". Nhiều cáp song song mà gõ PE: CẢNH BÁO, PE tính cho mỗi cáp | QCVN 12:2014 2.2.5.1 e, Bảng 2, 2.2.5.3 `[C4]` |
| Cáp chống cháy | tên cáp có FR, FRT, FIRE, MICA hoặc "chống cháy" | CẢNH BÁO | TCVN 9207:2012 5.3 `[C11]` |
| Công suất lộ tổng | P lộ tổng ≥ tổng tính như bước 1 | CẢNH BÁO: sửa một trong hai số | — (số liệu phải khớp nhau) |
| Khởi động động cơ (trống ô Ikđ/Idm: CẢNH BÁO chưa kiểm) | sụt áp ≤ ô Sụt áp cho phép khi khởi động (`DN_DU_KD`), mặc định 15 %; ngưỡng cắt từ dưới (B 3·AT, C 5·AT, D 10·AT; MCCB, ACB 8·AT) ≥ dòng khởi động | sụt áp quá mức: KHÔNG ĐẠT; aptomat có thể nhảy lúc khởi động: CẢNH BÁO | TCVN 9206:2012 4.5 `[C10]`; ngưỡng tham khảo `[C19]`, 8 = 0,8·10 `[C18]` |

Thuyết minh kèm các câu nhắc, không phải phép kiểm:
- Bơm chữa cháy, quạt hút khói đang chạy mà aptomat cắt vì quá tải thì mất bơm, mất quạt, nguy hiểm hơn. Khi đó quy chuẩn đòi báo quá tải để xử lý, không tự cắt `[C9]`.
- Từ 3 cáp song song: một aptomat chung có thể không cắt khi chỉ một cáp bị chạm chập, khi đó phải bảo vệ ngắn mạch ở cả hai đầu từng cáp. Từ 4 cáp: phải xem xét dùng thanh dẫn `[C21]`.
- Năng lượng nhiệt cho qua lúc ngắn mạch chưa kiểm, vì cần số I²t của hãng aptomat `[C8]`.

## 6. Cách đọc kết quả
- **Bảng trên bản vẽ**: mỗi lộ một dòng. Xem ô **Đến** trước: nền đỏ là lộ không đạt, nền vàng là có cảnh báo; lý do ở các dòng "KHÔNG ĐẠT", "CẢNH BÁO" dưới bảng.
  Hai cột "Kết luận" chỉ xét một phần: cột đầu là aptomat với dòng điện và cáp, cột cuối là sụt áp cộng dồn. Hai cột này không xét khả năng cắt Icu, dây PE, dây trung tính, tiết diện nhỏ nhất, lúc khởi động: cả hai ghi ĐẠT mà lộ vẫn có thể không đạt. `Icp·K − AT` là phần dư của cáp: âm là không đạt.
- **Cộng dồn** là số đem so với 5 %, không phải ΔU của riêng lộ.
- **Lộ đạt mà có CẢNH BÁO**: hồ sơ vẫn dùng được, nhưng phải đọc câu cảnh báo và trả lời được khi thẩm định hỏi.
- **Ô chữ xanh nghiêng** là số máy chọn. Số của bản vẽ khác số máy chọn chưa chắc sai: xem ô Đến và các dòng dưới bảng.

**Không đạt thì sửa gì**
- Sụt áp quá 5 %: tăng tiết diện của đoạn có ΔU lớn nhất, thường là lộ tổng; hoặc dời tủ lại gần tải.
- AT > Icp·K: tăng tiết diện, hoặc giảm AT nếu vẫn ≥ Itt; hoặc tách cáp ra rồi sửa ô Cách xếp cáp (`DN_NHOM`), ô Số mạch đi chung (`DN_SO_MACH`) đúng thực tế.
- Khả năng cắt thiếu: chọn aptomat có Icu lớn hơn. Dòng ngắn mạch lớn nhất ở sát máy biến áp và giảm rất nhanh theo chiều dài dây nhỏ.
  Được dùng aptomat có Icu nhỏ hơn khi phía nguồn đã có thiết bị đủ khả năng cắt và hãng xác nhận hai thiết bị phối hợp được `[C6]`.
- Ngắn mạch cuối dây không cắt ngay: tăng tiết diện hoặc dùng loại B. RCD không giúp được ở đây: nó chỉ bắt dòng rò ra vỏ, ra đất, không bắt chập pha với trung tính.

Số ra khác bảng Excel mẫu: xem mục 10.

## 7. Ví dụ tính tay (dùng làm ca thử)
Số liệu của hồ sơ mẫu người dùng gửi. Chung cho 7.1 đến 7.4: 220 V, cosφ 0,8 (sinφ 0,6), kc 100 %, η 1, XLPE, 40 °C; cách lắp, cách xếp để mặc định (E, THANG); bảng có 9 lộ nên 9 mạch.

### 7.1 Lộ Tủ điện tổng → TĐ-UT: 0,507 kW, 200 m, 2C 4 mm²
- P = 0,093 + 0,062 + 0,066 + 0,063 + 0,062 + 0,110 + 0,051 = 0,507 kW (tổng 7 lộ con).
- `Idm = 0,507·1000/(220·0,8) = 2,8807 A`; `Itt = 1,2·2,8807 = 3,4568 A`.
- AT: các lộ con dùng 10 A, lộ tổng phải lớn hơn ⇒ **16 A**, AF 32.
- `K = 0,78·0,91 = 0,7098`; `Icp·K = 49·0,7098 = 34,78 A`; `34,78 − 16 = 18,78` ≥ 0: ĐẠT.
- `r = 4,61·1,28 = 5,9008 Ω/km`; `r·cosφ + x·sinφ = 5,9008·0,8 + 0,1·0,6 = 4,78064`.
- `ΔU = 2·2,8807·0,2·4,78064 = 5,5086 V`; `ΔU% = 5,5086/220 = 2,504 %`.

### 7.2 Các lộ còn lại
Cáp 2,5 mm²: `7,41·1,28·0,8 + 0,06 = 7,64784`. Cáp 1,5 mm²: `12,1·1,28·0,8 + 0,06 = 12,4504`.

| Lộ | P (kW) | Idm (A) | Itt (A) | AT (A) | Dây (mm²) | Icp·K (A) | L (m) | ΔU (V) | ΔU (%) | Cộng dồn (%) |
|---|---|---|---|---|---|---|---|---|---|---|
| Tủ điện tổng → TĐ-UT | 0,507 | 2,88 | 3,46 | 16 | 4 | 34,78 | 200 | 5,51 | 2,50 | 2,50 |
| TĐ-UT → TTBC | 0,093 | 0,53 | 0,63 | 10 | 2,5 | 25,55 | 50 | 0,40 | 0,18 | 2,69 |
| TĐ-UT → TTDKXF 1 | 0,062 | 0,35 | 0,42 | 10 | 2,5 | 25,55 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TTDKXF 2 | 0,066 | 0,38 | 0,45 | 10 | 2,5 | 25,55 | 50 | 0,29 | 0,13 | 2,63 |
| TĐ-UT → TTDKXF 3 | 0,063 | 0,36 | 0,43 | 10 | 2,5 | 25,55 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TTDKXF 4 | 0,062 | 0,35 | 0,42 | 10 | 2,5 | 25,55 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TGDKV | 0,110 | 0,63 | 0,75 | 10 | 2,5 | 25,55 | 50 | 0,48 | 0,22 | 2,72 |
| TĐ-UT → EX | 0,051 | 0,29 | 0,35 | 10 | 1,5 | 18,45 | 250 | 1,80 | 0,82 | 3,32 |
| TĐ-KUT → EM | 0,240 | 1,36 | 1,64 | 10 | 1,5 | 18,45 | 250 | 8,49 | 3,86 | 3,86 |

- Icp·K: `36·0,7098 = 25,55 A` (2,5 mm²); `26·0,7098 = 18,45 A` (1,5 mm²).
- TTBC: `Idm = 93/176 = 0,5284`; `ΔU = 2·0,5284·0,05·7,64784 = 0,4041 V = 0,184 %`; cộng dồn `2,504 + 0,184 = 2,688 %`.
- EX: `Idm = 51/176 = 0,2898`; `ΔU = 2·0,2898·0,25·12,4504 = 1,8039 V = 0,820 %`; cộng dồn `2,504 + 0,820 = 3,324 %`.
- EM: `Idm = 240/176 = 1,3636`; `ΔU = 2·1,3636·0,25·12,4504 = 8,4889 V = 3,859 %`. Bảng không có lộ cấp điện tới TĐ-KUT ⇒ CẢNH BÁO cộng dồn chưa kể đoạn phía trên.

### 7.3 Khả năng cắt, máy biến áp 2500 kVA
- uk = 6 %; `U20 = 1,05·380 = 399 V`; `Xba = 0,06·399²/(2500·1000) = 0,0038208 Ω`.
- Tại tủ nguồn: `Ik = 399/(√3·0,0038208) = 60 291 A = 60,3 kA`.
- Tại TĐ-UT (1 pha, 200 m, 4 mm²): `R = 2·4,61·0,2 = 1,844 Ω`; `X = 0,0038208 + 2·0,1·0,2 = 0,0438208 Ω`; `Ik = 230,36/√(1,844² + 0,0438208²) = 230,36/1,84452 = 124,9 A`.
- MCB 16 kA đặt ở đầu lộ TĐ-UT, tức trong tủ nguồn: 16 < 60,3 ⇒ KHÔNG ĐẠT. Cùng MCB đó đặt ở cuối, trong TĐ-UT: 16 kA > 0,125 kA ⇒ ĐẠT, nhưng CẢNH BÁO 200 m cáp phía trước chưa có thiết bị bảo vệ.
- Để trống ô Thiết bị, Icu ở đầu lộ TĐ-UT: 60,3 kA > 25 kA ⇒ máy chọn **MCCB 65 kA**, vẫn AT 16 A.

### 7.4 Chạm chập cuối dây
- TĐ-UT: `Σ = 2·200/4 = 100`; `IkMin = 0,8·220/(1,5·0,018·100) = 176/2,7 = 65,19 A`.
- TTBC: `Σ = 100 + 2·50/2,5 = 140` ⇒ 46,56 A. EX: `Σ = 100 + 2·250/1,5 = 433,33` ⇒ 15,04 A. EM: `Σ = 2·250/1,5 = 333,33` ⇒ 19,56 A.
- Ngưỡng của MCB C10: `10·10 = 100 A`; của MCB C16 ở lộ TĐ-UT: `10·16 = 160 A`. Cả bốn lộ đều nhỏ hơn ngưỡng của mình ⇒ CẢNH BÁO.
- Lộ TĐ-UT dùng MCCB 16 A như 7.3: `12·16 = 192 < 600` ⇒ ngưỡng 600 A, càng khó cắt ngay.

### 7.5 Bơm 3 pha 37 kW, cosφ 0,85, η 0,9, dài 60 m, 380 V, bảng chỉ có một lộ
- `Idm = 37 000/(√3·380·0,85·0,9) = 73,48 A`; `Itt = 1,2·73,48 = 88,18 A` ⇒ AT 100 A, MCCB.
- Một mạch nên K5 = 1, `K = 0,91`. 16 mm²: `100·0,91 = 91 < 100`; 25 mm²: `127·0,91 = 115,57 ≥ 100` ⇒ **25 mm²**, N 0, PE 16 mm².
- `r = 0,727·1,28 = 0,93056`; sinφ = 0,52678; `0,93056·0,85 + 0,08·0,52678 = 0,83312`; `ΔU = √3·73,48·0,06·0,83312 = 6,362 V = 1,674 %`: ĐẠT.
- Khởi động 6 lần: `Ikđ = 6·73,48 = 440,9 A`; cosφ 0,35 (sin 0,93675): `ΔU = √3·440,91·0,06·(0,93056·0,35 + 0,08·0,93675) = 18,357 V = 4,831 %` ≤ 15 %: ĐẠT. Ngưỡng cắt từ dưới `8·100 = 800 A` ≥ 440,9 A: aptomat không nhảy.
- Ngắn mạch cuối dây, không trung tính: `0,8·380/(0,027·2·60/25) = 304/0,1296 = 2346 A` ≥ `1,2·10·100 = 1200 A`: cắt ngay.
- Gõ ô Số mạch đi chung (`DN_SO_MACH`) = 8: `K = 0,78·0,91 = 0,7098`; 25 mm²: `127·0,7098 = 90,1 < 100`; 35 mm²: `158·0,7098 = 112,15 ≥ 100` ⇒ **35 mm²**, ΔU 4,676 V = 1,230 %.
- Chọn ô Cách lắp mặc định (`DN_CACH`) = B2 (cáp trong ống, máy tự lấy BO, 1 mạch): 25 mm²: `105·0,91 = 95,55 < 100`; 35 mm²: `128·0,91 = 116,48` ⇒ **35 mm²**.

### 7.6 Bơm 160 kW, cosφ 0,85, η 0,93, dài 60 m, để trống S và số cáp
- `Idm = 160 000/(√3·380·0,85·0,93) = 307,52 A`; `Itt = 369,02 A` ⇒ AT 400 A.
- Mặc định, bảng một lộ: 150 mm²: `399·0,91 = 363,1 < 400`; 185 mm²: `456·0,91 = 414,96` ⇒ **1 cáp 185 mm²**, PE `185/2 = 92,5` lấy cỡ 95 mm².
- Gõ B2, THANG, 8 mạch (K 0,7098). Cáp B2 lớn nhất trong bảng là 120 mm², 268 A: một cáp `190,2 A`, hai cáp `380,5 A`, đều không đủ. Ba cáp 70 mm²: `194·3·0,7098 = 413,10` ⇒ **3 cáp 70 mm²**.
- Gõ B2, 8 mạch, để cách xếp tự động (BO, `K = 0,52·0,91 = 0,4732`): ba cáp 120 mm² `380,5 A` không đủ; bốn cáp 70 mm² `367,2 A` không đủ; bốn cáp 95 mm² `233·4·0,4732 = 441,02` ⇒ **4 cáp 95 mm²**.

### 7.7 Tủ cấp cho bơm 37 kW (cosφ 0,85; η 0,9) và quạt 5 kW (cosφ 0,95; η 1), để trống P và cosφ của tủ
- `P = 37/0,9 + 5/1 = 41,11 + 5 = 46,11 kW`.
- tanφ: 0,61974 và 0,32868; `Σ Pi·tanφi = 41,111·0,61974 + 5·0,32868 = 27,122`.
- `cosφ = 46,111/√(46,111² + 27,122²) = 46,111/53,496 = 0,8620`.

### 7.8 Tra bảng nhanh
- K5 với 8 mạch: THANG 0,78; MANG 0,72; TUONG 0,71; BO 0,52. K6 ở 40 °C: XLPE 0,91; PVC 0,87. K1 ở đất 25 °C: XLPE 0,96; PVC 0,95.
- Cáp chôn 3 ruột 50 mm², đất 25 °C, một mạch: `144·0,96 = 138,24 A`.
- Hai bơm 200 kW (cosφ 0,85; η 0,93) chôn chung một tuyến: Itt 461 A ⇒ AT 500 A. 2 mạch, K4 0,75: `351·2·0,96·0,75 = 505` ⇒ mỗi bơm 2 cáp, thành 4 mạch. K4 0,60: `304·3·0,96·0,60 = 525` ⇒ 3 cáp, thành 6 mạch. K4 0,50: `351·3·0,96·0,50 = 505,44` ⇒ **mỗi bơm 3 cáp 240 mm²**, vẫn 6 mạch, dừng.
- 3 pha có trung tính, dây pha → N / PE máy chọn: 16 → 16 / 16; 25 → 25 / 16; 50 → 50 / 25 mm². N nhỏ nhất quy chuẩn cho: 16, 16, 25 mm².

## 8. Giới hạn, giả thiết
- **Không tính**: thanh cái; sóng hài (nhiều đèn LED, biến tần, UPS thì trung tính có thể phải lớn hơn dây pha `[C3]`); chọn lọc theo đường cong cắt (chỉ so AT); năng lượng nhiệt cho qua (I²t).
- **Không làm**: công suất trạm biến áp, máy phát, bộ chuyển nguồn (ATS). Ngắn mạch tính theo máy biến áp; khi chạy máy phát dòng ngắn mạch nhỏ hơn nhiều, phải kiểm riêng.
- **Chỉ cáp đồng.** Gõ tên cáp nhôm thì máy báo lỗi.
- **Trục đứng**: đường trục cấp điện cho một hoặc nhiều tầng phải từ 6 mm² `[C2]`. Máy không biết lộ nào là trục đứng, chỉ giữ mức 4 mm² cho lộ cấp tủ: gõ S cho đúng.
- **Tủ điều khiển được cấp 220 V** xếp vào mạch động lực (2,5 mm²), không phải mạch tín hiệu và điều khiển (0,5 mm²). Đây là cách hiểu của plugin.
- **Số mạch tự đếm** chỉ tách cáp chôn và cáp trong không khí; mọi cáp trong không khí coi như đi chung một tuyến, mọi cáp chôn coi như chung một rãnh, nên thiên về an toàn. Biết số cáp thật đi cạnh nhau thì gõ ô Số mạch đi chung (`DN_SO_MACH`).
- **Tủ sau tủ**: máy giữ sụt áp tới mọi tủ trong ô Sụt áp tới tủ khi máy chọn dây (`DN_DU_TU`), mặc định 3 %. Tủ trước đã gần 3 % thì dây của tủ sau ra rất lớn, hoặc máy báo không có cỡ dây: tăng dây lộ trước, hoặc nâng ô đó.
- **Lộ 3 pha cấp cho từ hai tải 1 pha**: tính như tải chia đều ba pha. Dồn lệch pha thì dòng và sụt áp thật lớn hơn.
- **Cáp chôn K4**: gõ ô Số mạch đi chung (`DN_SO_MACH`) thì số đó dùng cho cả cáp chôn và cáp trong không khí. Trên 6 cáp chôn là ngoài bảng, máy báo thiếu: gõ ô Nhóm mạch chôn trong đất (`DN_K4`).
- **Đổi tên tủ** ở ô Đến: ô Từ của các lộ con đổi theo. Có hai lộ trùng tên đó thì máy không biết lộ con thuộc tủ nào, để nguyên: sửa ô Từ bằng tay.
- **Đoán loại tải** dựa vào tên: xem lại cột Loại tải khi tên viết tắt lạ.
- **RCD** chỉ được nhắc, không tính. Sơ đồ nối đất TT, TN-S bắt buộc có RCD `[C8]`.
- **IkMin** là công thức gần đúng, bỏ qua điện kháng và nguồn phía trên tủ nguồn. Chưa nhập công suất máy biến áp thì không có Ik lớn nhất để chặn: lộ ngắn, dây to có thể ra số lớn hơn thật.
- **Ngưỡng cắt từ của MCCB** mỗi hãng, mỗi cỡ một khác `[C18]`: có catalogue thì so lại với cột "Ik nhỏ nhất".

## 9. Căn cứ (trích nguyên văn)
`[Q12:n]` = dòng n trong bản chữ QCVN 12:2014/BXD dùng để đối chiếu.

**Quy chuẩn, tiêu chuẩn Việt Nam**
- `[C1]` QCVN 12:2014/BXD, 2.1.7 — "Độ sụt điện áp giữa điểm đầu cấp điện so với mọi thiết bị điện trong hệ thống điện nhà không được lớn hơn 5% điện áp danh định của hệ thống điện nhà." — nguồn: `[Q12:222]`.
- `[C2]` QCVN 12:2014/BXD, 2.1.5.1 — "Tiết diện của dây pha trong các mạch xoay chiều không được nhỏ hơn các giá trị sau: Cho mạch chiếu sáng: 1,5 mm2; Cho mạch động lực và chiếu sáng và mạch dành riêng cho động lực: 2,5 mm2; Cho mạch tín hiệu và điều khiển: 0,5 mm2; Cho đường dẫn điện từ tủ điện tầng đến tủ điện của các căn hộ hoặc phòng: 4 mm2; Cho đường dẫn điện trục đứng cấp điện cho một hoặc một số tầng: 6 mm2" — nguồn: `[Q12:188]` đến `[Q12:198]`.
- `[C3]` QCVN 12:2014/BXD, 2.1.5.2 — a) "Dây trung tính phải có tiết diện ít nhất bằng tiết diện của dây pha trong các trường hợp sau đây: Trong mạch điện một pha 2 dây; Trong mạch điện ba pha, tiết diện của dây pha nhỏ hơn hoặc bằng 16 mm2"; c) "tiết diện của dây trung tính cũng không được nhỏ hơn 50 % tiết diện của dây pha"; "Dây trung tính được bảo vệ chống quá dòng điện"; "Tiết diện của dây trung tính không nhỏ hơn 16 mm2." — nguồn: `[Q12:200]` đến `[Q12:218]`.
- `[C4]` QCVN 12:2014/BXD, 2.2.5.1 e — "Tiết diện của dây PE không nhỏ hơn các trị số quy định tại Bảng 2."; Bảng 2, dây PE bằng đồng: "S ≤ 16: S; 16 < S ≤ 35: 16; S > 35: S/2"; 2.2.5.3 — "Dây PE không phải là một bộ phận của cáp hoặc không nằm trong vỏ bảo vệ chung với dây pha thì tiết diện không được nhỏ hơn: a) 2,5 mm2 cho dây dẫn có bảo vệ cơ; b) 4 mm2 cho dây dẫn không có bảo vệ cơ." — nguồn: `[Q12:238]` đến `[Q12:246]`; `[Q12:282]` đến `[Q12:286]`.
- `[C5]` QCVN 12:2014/BXD, 2.6.3.1 — "Trong hệ thống điện nhà phải sử dụng thiết bị bảo vệ chống quá tải đáp ứng đồng thời hai điều kiện sau đây: IB ≤ In ≤ Iz (3) và I2 ≤ 1,45 x Iz (4)" (IB = Idm, In = AT, Iz = Icp·K) — nguồn: `[Q12:158]` đến `[Q12:172]`.
- `[C6]` QCVN 12:2014/BXD, 2.3.4.2 — "Thiết bị bảo vệ phải có khả năng cắt được dòng ngắn mạch lớn nhất."; 2.6.5.4 a — "Dòng cắt của mỗi thiết bị bảo vệ chống ngắn mạch không được nhỏ hơn dòng ngắn mạch dự kiến ở chỗ đặt thiết bị bảo vệ chống ngắn mạch, trừ các trường hợp sau đây: Ở phía nguồn cấp điện đã có một thiết bị bảo vệ khác có đủ khả năng cắt cần thiết; năng lượng cho qua bởi hai thiết bị này không được vượt quá năng lượng mà thiết bị ở phía phụ tải và dây dẫn được bảo vệ có thể chịu đựng được; …" — nguồn: `[Q12:44]`, `[Q12:270]`, `[Q12:272]`.
- `[C7]` QCVN 12:2014/BXD, 2.6.3.2 a — "Thiết bị bảo vệ chống quá tải phải được lắp đặt ở chỗ có sự thay đổi (tiết diện dây dẫn, phương pháp lắp đặt, kết cấu) làm cho khả năng tải dòng điện cho phép của dây dẫn bị giảm đi, trừ các trường hợp quy định tại Điểm b của mục 2.6.3.2 và tại mục 2.6.4."; 2.6.5.2 a nói tương tự cho ngắn mạch — nguồn: `[Q12:176]`, `[Q12:262]`.
- `[C8]` QCVN 12:2014/BXD, 2.6.5.4 b — "Đối với cáp và dây dẫn có cách điện thì tất cả dòng điện do ngắn mạch gây ra ở một điểm bất kỳ của mạch điện phải được cắt trước khi cách điện của dây dẫn nóng tới giới hạn nhiệt độ cho phép"; 2.6.5.4 c — "giá trị (kxS)2 phải lớn hơn năng lượng cho qua (I2xt)"; 2.4.2.2 — "Đối với sơ đồ TT và TN-S phải lắp đặt RCD để bảo vệ chống sự cố chạm vỏ." — nguồn: `[Q12:276]`, `[Q12:306]`, `[Q12:252]`.
- `[C9]` QCVN 12:2014/BXD, 2.3.8.3 — "Trường hợp cắt quá tải làm mất nguồn cấp điện có thể gây ra mối nguy hiểm lớn hơn thì thiết bị bảo vệ chống quá tải không được tự động cắt nguồn điện mà phải có biện pháp theo dõi sự xuất hiện của quá tải để khắc phục."; 2.3.8.5 — "Thiết bị bảo vệ chống quá dòng phải được chọn và lắp đặt sao cho không để quá dòng trong một mạch làm ảnh hưởng đến hoạt động đúng của mạch dùng cho dịch vụ an toàn." — nguồn: `[Q12:100]`, `[Q12:104]`.
- `[C10]` TCVN 9206:2012, 4.3 — "Cấp điện cho các động cơ điện (máy điện) phải lấy từ lưới điện 380/220 V trung tính nối đất trực tiếp."; 4.5 — "Tổn thất điện áp ở cực của các bóng đèn và của các thiết bị động lực đặt xa nhất so với điện áp định mức không được vượt quá các trị số sau: … Khi khởi động động cơ: 15%"; 5.9 — "Khi xác định công suất tính toán của phụ tải động lực không tính công suất của các động cơ điện dự phòng, trừ trường hợp để chọn khí cụ bảo vệ và mặt cắt dây dẫn cấp điện cho động cơ dự phòng đó."; 5.10 — "Khi xác định công suất tính toán của các động cơ điện của thiết bị chữa cháy, phải lấy hệ số yêu cầu bằng 1 với số lượng động cơ bất kì." — nguồn: bản chữ TCVN 9206:2012 trên mạng, tr. 7 và 12; chưa đối chiếu với bản in của tiêu chuẩn.
- `[C11]` TCVN 9207:2012, 5.3 — ý chính: dây cấp điện cho phụ tải PCCC (đèn thoát hiểm, trung tâm báo cháy, bơm, quạt tăng áp…) phải có vỏ chống cháy. CHƯA CÓ NGUYÊN VĂN để đối chiếu, nên chỉ dùng để cảnh báo.
- `[C21]` QCVN 12:2014/BXD, 2.1.4.5 — "Trường hợp không thể phân bổ dòng điện hoặc phải mắc song song từ 4 dây dẫn trở lên thì phải xem xét đến phương án dùng thanh dẫn."; 2.6.5.3 b — "Nếu tác động của một thiết bị bảo vệ duy nhất không hiệu quả, thì phải sử dụng một hay nhiều biện pháp sau đây: … Đối với mạch điện có số dây dẫn đấu song song nhiều hơn 2 dây, các thiết bị bảo vệ chống ngắn mạch phải lắp đặt ở cả hai đầu phía nguồn cấp và phía phụ tải của từng dây dẫn." — nguồn: `[Q12:280]`, `[Q12:296]` đến `[Q12:302]`.

**Tham khảo (tài liệu nước ngoài, không phải quy chuẩn Việt Nam)**
- `[C12]` Dòng cho phép Icp: ABB, Electrical installation handbook, Volume 2, 4th edition (2006), Table 8 tr. 38 đến 40 (B1, B2, C, E, F) và Table 15 tr. 48 (D). Không khí 30 °C; đất 20 °C, 2,5 K·m/W. Hàng dùng trong ví dụ, đồng, XLPE: E 2 ruột "26 36 49" (1,5; 2,5; 4 mm²); E 3 ruột "100 127 158" (16; 25; 35 mm²), "399 456" (150; 185 mm²); B2 3 ruột "105 128 154 194 233 268" (25 đến 120 mm²); D 3 ruột "144" (50 mm²).
- `[C13]` Hệ số hiệu chỉnh: cùng tài liệu ABB Volume 2. Nhiệt độ không khí Table 4 tr. 31, ở 40 °C: PVC "0.87", XLPE "0.91". Nhiệt độ đất Table 10 tr. 44, ở 25 °C: PVC "0.95", XLPE "0.96". Nhiệt trở đất Table 14. Nhóm cáp chôn thẳng trong đất Table 11 tr. 45, cột "Nil (cables touching)", 2 đến 6 mạch: "0.75 0.65 0.60 0.55 0.50"; "The given values apply to an installation depth of 0.7 m and a soil thermal resistivity of 2.5 Km/W." Nhóm cáp trong không khí Table 5 tr. 34, 8 mạch: bó "0.52", trên tường "0.71", máng đục lỗ "0.72", thang "0.78"; "No further reduction factor for more than nine circuits or multicore cables". Cột cuối của Table 5 ghi hàng nào dùng cho cách lắp nào: bó "Methods A to F"; trên tường "Method C"; máng, thang "Methods E and F".
- `[C14]` Điện trở r20 của ruột đồng lớp 2 (IEC 60228), đọc ở bảng cáp IEC 60502-1 của hãng cáp: "12,1 7,41 4,61 3,08 1,83 1,15 0,727 0,524 0,387 0,268" Ω/km cho 1,5 đến 70 mm².
- `[C15]` Hệ số nhiệt và điện kháng: Schneider Electric, Cahier technique no. 158, tr. 25 — "The factor 0.004 / °C is valid for copper, aluminium and aluminium alloys."; tr. 15 — "0.08 mΩ/ m for a three-phase cable". Trị 0,1 Ω/km tới 16 mm² theo bảng cáp của hồ sơ mẫu.
- `[C16]` uk của máy biến áp: IS 2026-5:2011 (chép IEC 60076-5), Table 1, trị NHỎ NHẤT — "25-630: 4.0; 631-1 250: 5.0; 1 251-2 500: 6.0; 2 501-6 300: 7.0" %.
- `[C17]` Hệ số 1,05: Schneider Electric, Cahier technique no. 158, tr. 12 — điện áp không tải của máy biến áp "is 3 to 5 % greater than the on-load voltage across the terminals". IS 13234:1992 (chép IEC 909:1988), Table I, "Other voltages: 1.05"; ví dụ ở tr. 57 tính cho lưới 380 V cũng dùng "1.05 * 380 V". Lưới khai 400 V (ô Điện áp dây = 400): vẫn nhân 1,05, dòng ra lớn hơn khoảng 5 %, an toàn.
- `[C18]` Dòng ngắn mạch nhỏ nhất: ABB Volume 2, tr. 73, công thức (2.1), (2.2), (3): điện trở suất đồng "0.018"; ksec "0.9 0.85 0.80 0.75 0.72" cho 120, 150, 185, 240, 300 mm²; "kpar = 4 (n-1)/n"; "1.2 is the tolerance at the trip threshold". Ngưỡng cắt từ của MCCB: ABB Volume 1, mục 3.2: "I3 = 10 x In", trị thật "within the range 0.8·I3 and 1.2·I3"; tr. 52, loại T1 160: "In = 16 A ⇒ I3 = 500 A", giống vậy tới 40 A. Tr. 53 có đường cong khác của T1 160 đặt 630 A, chắc chắn cắt ở `1,2·630 = 756 A`: đã mua loại đó thì so với 756 A.
- `[C19]` MCB: BEAMA, Guide to low voltage circuit-breaker standards (2022), mục 3.2.1 tr. 9 — "The preferred values are 6, 8, 10, 13, 16, 20, 25, 32, 40, 50, 63, 80, 100 and 125A."; mục 3.3.1 tr. 10 — "B 3 to 5 In", "C 5 to 10 In", "D 10 to 20 In"; mục 3.4.5 — "The preferred short-circuit capacities up to 25 kA are recognised with the following values of Icn". Ranh giới MCB / MCCB / ACB theo ampe, dãy AF, AT trên 125 A: quy ước.
- `[C20]` I2: Siemens, Miniature Circuit Breakers Technology primer, tr. 46 — MCB "= 1.45 x In"; ABB, Electrical installation handbook, Volume 1, 4th edition, mục 3.2.1 — "must trip within 1.3 times the set current".

## 10. Khác gì bảng Excel mẫu
Bảng "Tính toán cáp chính, sụt áp và thiết bị bảo vệ" của hồ sơ mẫu người dùng gửi (file Excel nhúng trong bản vẽ). Dòng điện, sụt áp, cộng dồn, AT, tiết diện dây pha của chín dòng ra y như bảng đó (mục 7.2), dòng nào cũng không vượt giới hạn.

**Vì sao Icp ra 49 / 36 / 26 A thay cho 40 / 30 / 22 A** (cáp 4; 2,5; 1,5 mm²). Bảng mẫu tính hệ số nhóm K5 cho cáp đi trên thang, máng, nhưng lấy Icp ở cột "Air", là số của cáp sát tường hoặc trong ống, nhỏ hơn. Plugin lấy cả hai số theo cùng một cách lắp E.

| Tiết diện (mm²) | 1,5 | 2,5 | 4 | 6 | 10 | 16 | 25 | 35 | 50 | 70 | 95 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Bảng mẫu, cột "Air"; trùng cách C, 3 ruột | 22 | 30 | 40 | 52 | 71 | 96 | 119 | 147 | 179 | 229 | 278 |
| Cách E, 2 ruột (lộ 1 pha, mặc định) | 26 | 36 | 49 | 63 | 86 | 115 | 149 | 185 | 225 | 289 | 352 |
| Cách E, 3 ruột (lộ 3 pha, mặc định) | 23 | 32 | 42 | 54 | 75 | 100 | 127 | 158 | 192 | 246 | 298 |
| Cách B2, 2 ruột (lộ 1 pha) | 22 | 30 | 40 | 51 | 69 | 91 | 119 | 146 | 175 | 221 | 265 |

**Muốn ra y bảng mẫu thì gõ**
- Ô **Cách lắp mặc định** (`DN_CACH`) = **B2**, ô **Cách xếp cáp** (`DN_NHOM`) = **THANG**. Icp·K của ba cỡ dây trên ra `40·0,7098 = 28,39`, `30·0,7098 = 21,29`, `22·0,7098 = 15,62 A`. Máy CẢNH BÁO cách xếp không đi với cách lắp.
- Riêng lộ có thiết bị 1600 A: chọn ô **Cách lắp** của chính lộ đó = **E**. B2 chỉ có tới 120 mm², sáu cáp vẫn không đủ 1600 A, nên để B2 thì máy báo không có cỡ dây nào đủ và không cho vẽ bảng, ghi thuyết minh.
- Lộ 3 pha khác: ô **Cách lắp** của lộ = **C**, Cách xếp cáp vẫn **THANG**, Icp đúng ở mọi cỡ của bảng mẫu, cũng có cảnh báo đó. Lộ 1 pha từ 6 mm² không có cách lắp nào trùng hẳn; B2 gần nhất và nhỏ hơn hoặc bằng.
- Ô **PE**: gõ như bảng mẫu (EX, EM 1,5; các lộ 2,5 mm² gõ 2,5). EX, EM sẽ có CẢNH BÁO: PE dưới 2,5 mm² chỉ được khi chung vỏ cáp, chung ống với dây pha `[C4]`. Để trống thì máy chọn không dưới 2,5 với B2, không dưới 4 với C, E, F.
- Đã nhập công suất máy biến áp mà ngắn mạch ở tủ nguồn trên 25 kA thì lộ ở đó ra MCCB; muốn giữ như bảng mẫu thì chọn ô **Thiết bị** = MCB. Máy sẽ CẢNH BÁO: chỗ đó cần trên 25 kA, dãy khả năng cắt của MCB không có `[C19]`.

**Chỗ khác nữa**
- **Cộng dồn**: bảng mẫu cho lộ đèn sự cố bắt đầu từ 0, bỏ mất đoạn từ nguồn tới tủ của nó. Plugin báo thiếu đoạn phía trên.
- **Khả năng cắt**: bảng mẫu không tính, chỉ ghi 16 kA, 85 kA trên sơ đồ. Plugin tính dòng ngắn mạch rồi so.
- **Ngắn mạch cuối dây**: bảng mẫu không xét. Plugin cảnh báo.
- **Trung tính**: bảng mẫu ghi "= 1/2 phase". Plugin chọn N bằng dây pha, xem bước 5.
