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
- **MCB** (aptomat tép, tới 63 A), **MCCB** (aptomat khối, tới 800 A), **ACB** (máy cắt không khí, lớn hơn): ranh giới là quy ước `[C19]`.

## 2. Cách dùng trong AutoCAD
1. Gõ `PCCC_TT_DIEN` (hoặc `PCCC_TINHTOAN` → **19 · Sụt áp, đóng cắt điện** → **Quét sơ đồ**), quét vùng sơ đồ nguyên lý điện (sơ đồ một sợi); Enter = cả model space.
   Máy đọc tên tủ, tên lộ, công suất (`0,093 kW`), aptomat (`MCB 2P 10A 16kA`), cáp (`2Cx2,5 + E2,5`), máy biến áp (`2500 kVA`). Chỗ đọc không chắc ghi ở "Lưu ý": phải xem lại.
2. Xem **bảng lộ**. Chữ đen = bạn gõ hoặc đọc từ bản vẽ. Chữ xanh nghiêng = máy chọn vì ô trống. Nền cam = thiếu số. Nền đỏ = không đạt. Xoá trắng một ô = trả về cho máy chọn.
   Không có sơ đồ thì bấm **Thêm lộ** và gõ: chỉ cần **Đến**, **P**, **L**; lộ cấp cho tủ thì để trống P, máy tự cộng.
3. Nhập **chiều dài L** (sơ đồ một sợi không có số này). Chọn một lộ → **Đo chiều dài** (`PCCC_TT_DIEN_L`) → chọn tuyến dây trên mặt bằng, ở bản vẽ nào đang mở cũng được. Lộ đã có L thì máy hỏi cộng thêm hay thay.
   Đo trên mặt bằng chưa có đoạn đứng, đoạn đấu nối: gõ số mét thêm ở ô `DN_L_CONG`.
4. Xem **lưới tham số**: tên tủ nguồn, cách lắp cáp, số mạch đi chung, nhiệt độ, công suất máy biến áp. Sửa số nào khác công trình → **Tính**.
5. **Vẽ bảng** (`PCCC_TT_DIEN_BANG`: một bảng theo khuôn bảng tính cáp, vẽ lại thì thay bảng cũ) · **Thuyết minh** (HTML, in ra PDF). Còn thiếu P hoặc L thì máy từ chối và nói thiếu ở lộ nào.

Quét lại sơ đồ: ô bạn đã sửa và lộ bạn thêm tay giữ nguyên. Lộ có ô sửa tay mà bản vẽ không còn thì vẫn giữ, có ghi ở "Lưu ý".

## 3. Số liệu vào
### 3.1 Cột của bảng lộ (một dòng một lộ)
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Để trống thì | Căn cứ |
|---|---|---|---|---|---|---|
| `TU` | Từ: tủ cấp điện cho lộ | — | — | sơ đồ, nhập | tủ nguồn (`DN_NGUON`) | — |
| `DEN` | Đến: tủ hoặc thiết bị nhận điện | — | — | sơ đồ, nhập | bắt buộc, mỗi lộ một tên | — |
| `TEN` | Tên phụ tải, in ra bảng | — | — | sơ đồ, nhập | không in tên | — |
| `LOAI` | Loại tải: DEN (đèn), DIEU_KHIEN (tủ điều khiển), DONG_CO (bơm, quạt, thang máy), TU (tủ phân phối) | — | — | nhập | máy đoán theo tên | `[C2]` |
| `PHA` | Số pha: 1 hoặc 3 | — | — | sơ đồ, nhập | theo số cực, số lõi, lộ cấp; không có thì 1 | — |
| `P` | Công suất đặt | P | kW | sơ đồ, nhập | tổng các lộ nhận điện từ tủ này | — |
| `KC` | Hệ số nhu cầu | kc | % | nhập | 100 | động cơ chữa cháy bắt buộc 100 % `[C10]`; còn lại quy ước |
| `COS` | Hệ số công suất | cosφ | — | nhãn máy | ô `DN_COS` | — |
| `ETA` | Hiệu suất động cơ | η | — | nhãn động cơ | 1 | — |
| `IST` | Dòng khởi động gấp mấy lần Idm | Ikđ/Idm | — | catalogue động cơ | không kiểm lúc khởi động | `[C10]` |
| `TB` | Loại thiết bị: MCB, MCCB, ACB | — | — | sơ đồ, nhập | theo AT: tới 63 A MCB, tới 800 A MCCB, trên nữa ACB | quy ước `[C19]` |
| `CUC` | Số cực | Pole | P | sơ đồ, nhập | 1 pha: 2; 3 pha: 3 | quy ước |
| `AF` | Cỡ khung | AF | A | sơ đồ, nhập | cỡ khung nhỏ nhất ≥ AT | quy ước |
| `AT` | Dòng định mức của thiết bị | AT | A | sơ đồ, nhập | cỡ nhỏ nhất hợp lệ, xem bước 3 | `[C5]` `[C19]` |
| `ICU` | Khả năng cắt ngắn mạch | Icu | kA | sơ đồ, catalogue | cỡ nhỏ nhất ≥ dòng ngắn mạch, khi đã biết máy biến áp | `[C6]` |
| `VT` | Chỗ đặt thiết bị: DAU = trong tủ cấp điện, CUOI = trong tủ nhận điện | — | — | sơ đồ, nhập | DAU | `[C7]` |
| `CAP` | Loại cáp | — | — | sơ đồ, nhập | ô `DN_CAP` | `[C11]` |
| `SOI` | Số cáp đi song song cho một lộ | n | — | sơ đồ, nhập | 1; một cáp không đủ thì máy tăng, tối đa 6 | — |
| `LOI` | Số lõi mang điện: 1C, 2C, 3C, 4C | — | — | sơ đồ, nhập | 1 pha 2C; động cơ 3 pha 3C; 3 pha khác 4C | — |
| `S` | Tiết diện dây pha | S | mm² | sơ đồ, nhập | cỡ nhỏ nhất hợp lệ, xem bước 5 | `[C2]` `[C5]` `[C1]` |
| `N` | Tiết diện dây trung tính; 0 = không có | N | mm² | sơ đồ, nhập | theo quy chuẩn, xem bước 5 | `[C3]` |
| `PE` | Tiết diện dây bảo vệ (tiếp địa); 0 = bản vẽ không ghi | PE | mm² | sơ đồ, nhập | theo Bảng 2, xem bước 5 | `[C4]` |
| `CACH` | Cách lắp cáp: B1, B2, C, E, F, D | — | — | nhập | ô `DN_CACH` | `[C12]` |
| `L` | Chiều dài cáp MỘT chiều | L | m | đo trên mặt bằng, nhập | bắt buộc | — |

### 3.2 Tham số chung
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `DN_NGUON` | Tên tủ nguồn, nơi bắt đầu cộng sụt áp | — | — | nhập | Tủ điện tổng | — |
| `DN_U1` | Điện áp 1 pha | U | V | nhập | 220 | `[C10]` |
| `DN_U3` | Điện áp 3 pha | U | V | nhập | 380 | `[C10]` |
| `DN_COS` | cosφ cho lộ để trống ô cosφ | cosφ | — | nhập | 0,8 | quy ước, theo hồ sơ mẫu |
| `DN_KAT` | Hệ số an toàn của dòng tính toán | K | — | nhập | 1,2 | quy ước, theo hồ sơ mẫu |
| `DN_DU_MAX` | Sụt áp cho phép tới tải | ΔU% | % | nhập | 5 | `[C1]` |
| `DN_DU_TU` | Sụt áp cho phép tới tủ phân phối, chỉ dùng khi máy chọn dây | ΔU% | % | nhập | 3 | quy ước: 3 % tới tủ, 2 % từ tủ tới tải |
| `DN_DU0` | Sụt áp đã có sẵn từ máy biến áp tới tủ nguồn | ΔU0 | % | nhập | 0 | `[C1]` tính từ điểm đầu cấp điện |
| `DN_DU_KD` | Sụt áp cho phép lúc động cơ khởi động | ΔUkđ | % | nhập | 15 | `[C10]` |
| `DN_COS_KD` | cosφ lúc khởi động | cosφkđ | — | nhập | 0,35 | quy ước |
| `DN_CAP` | Loại cáp cho lộ để trống | — | — | nhập | Cu/XLPE/PVC-FR | `[C11]` |
| `DN_CACH_DIEN` | Vật liệu cách điện: XLPE (90 °C) hoặc PVC (70 °C) | — | — | chọn | XLPE | `[C12]` |
| `DN_CACH` | Cách lắp cho lộ để trống | — | — | chọn | B2 | `[C12]`; mặc định theo hồ sơ mẫu |
| `DN_X` | Điện kháng của cáp | x | Ω/km | catalogue cáp | trống = 0,1 tới 16 mm²; 0,08 từ 25 mm² | `[C15]` |
| `DN_NHOM` | Cách xếp các cáp cạnh nhau: THANG (thang cáp), MANG (máng đục lỗ), TUONG (một lớp trên tường, sàn), BO (bó chung, chung ống), RIENG (cách xa nhau) | — | — | chọn | THANG | `[C13]` |
| `DN_SO_MACH` | Số mạch đi cạnh nhau | — | — | nhập | trống = tổng số cáp trong bảng | `[C13]` |
| `DN_NHIET` | Nhiệt độ không khí chỗ đặt cáp | — | °C | nhập | 40 | `[C13]`; mặc định theo hồ sơ mẫu |
| `DN_K1` | Hệ số nhiệt độ đất (chỉ cáp chôn, cách D) | K1 | — | nhập | 1 | `[C13]` |
| `DN_K2` | Hệ số độ chôn sâu (chỉ cách D) | K2 | — | nhập | 1 | catalogue cáp |
| `DN_K3` | Hệ số nhiệt trở của đất (chỉ cách D) | K3 | — | nhập | 1 | catalogue cáp |
| `DN_K4` | Hệ số nhóm mạch chôn chung (chỉ cách D) | K4 | — | nhập | 1 | catalogue cáp |
| `DN_AT_MIN` | Aptomat nhỏ nhất máy được chọn | — | A | nhập | 10 | quy ước, theo hồ sơ mẫu |
| `DN_DT` | Đặc tính cắt của MCB: B, C, D | — | — | catalogue | C | `[C19]` |
| `DN_SBA` | Công suất máy biến áp | S | kVA | sơ đồ, nhập | trống = chưa kiểm khả năng cắt | — |
| `DN_UK` | Điện áp ngắn mạch của máy biến áp | uk | % | nhãn máy | trống = tra theo kVA: tới 630: 4; tới 1250: 5; tới 2500: 6; tới 6300: 7 | `[C16]` |
| `DN_L_CONG` | Mét cộng thêm cho mỗi lần đo (đoạn đứng, đấu nối) | — | m | nhập | 0 | quy ước |

**Sáu cách lắp cáp** (tên theo bảng tham khảo `[C12]`): **B1** dây đơn trong ống đặt trên tường · **B2** cáp nhiều lõi trong ống đặt trên tường · **C** cáp cố định sát tường ·
**E** cáp nhiều lõi trên thang, máng thoáng · **F** cáp một lõi trên thang, máng thoáng (bảng chỉ có từ 25 mm²) · **D** cáp chôn đất.

## 4. Công thức từng bước
### Bước 1 — Dòng điện của tải
`Ptt = P·kc` (kW). Lộ cấp cho tủ mà để trống P: P = tổng Ptt của các lộ nhận điện từ tủ đó.
- 1 pha: `Idm = Ptt·1000/(U·cosφ·η)` (A)
- 3 pha: `Idm = Ptt·1000/(√3·U·cosφ·η)` (A)

### Bước 2 — Dòng tính toán
`Itt = 1,2·Idm` (A). Hệ số 1,2 là quy ước, sửa ở ô `DN_KAT`. Itt chỉ dùng để chọn aptomat; sụt áp tính theo Idm.

### Bước 3 — Chọn aptomat (khi để trống)
- AT = cỡ nhỏ nhất trong dãy 6, 10, 16, 20, 25, 32, 40, 50, 63, 80, 100, 125, 160, 200, 250, 315, 400, 500, 630, 800, 1000, 1250, 1600, 2000, 2500, 3200 A thoả cả ba: `AT ≥ Itt`; `AT ≥ DN_AT_MIN`; lớn hơn AT của mọi lộ con phía sau.
- AF = cỡ khung nhỏ nhất ≥ AT trong dãy 32, 63, 100, 125, 160, 250, 400, 630, 800, 1000, 1600, 2000, 2500, 3200 A.

Dãy AT tới 125 A: tham khảo `[C19]`; các cỡ lớn hơn và dãy AF: quy ước, kiểm lại theo catalogue của hãng.

### Bước 4 — Dòng cho phép của cáp
`Icp·K = Icp·n·K1·K2·K3·K4·K5·K6` (A), n = số cáp song song. Điều kiện `[C5]`: `Idm ≤ AT ≤ Icp·K`.
- Icp tra theo vật liệu cách điện, số ruột mang tải (1 pha: 2; 3 pha: 3), cách lắp, tiết diện `[C12]`.
- Cáp đặt trong không khí: K5 = hệ số nhóm, K6 = hệ số nhiệt độ không khí `[C13]`; K1 đến K4 bằng 1.
- Cáp chôn (cách D): K1 đến K4 lấy ở ô nhập; K5, K6 bằng 1.
- Nhiệt độ hoặc số mạch nằm giữa hai cột của bảng: lấy cột bất lợi hơn. Xếp một lớp quá 9 mạch: giữ trị của 9 mạch.

Quy chuẩn còn đòi `I2 ≤ 1,45·Iz`. Điều này tự thoả khi `AT ≤ Icp·K`, vì I2 không quá 1,45·AT với MCB và 1,3·AT với MCCB `[C20]`.

### Bước 5 — Chọn dây (khi để trống)
- **Dây pha S** = cỡ nhỏ nhất thoả cả ba: không nhỏ hơn 1,5 mm² (đèn), 2,5 mm² (tủ điều khiển, động cơ), 4 mm² (tủ phân phối) `[C2]`; `Icp·K ≥ AT`; sụt áp cộng dồn không quá giới hạn (tới tải `DN_DU_MAX`, tới tủ `DN_DU_TU`).
- **Trung tính N** `[C3]`: 1 pha bằng dây pha. 3 pha: S tới 16 mm² thì N = S; S trên 16 mm² thì N ≥ S/2 và ≥ 16 mm². Động cơ 3 pha không có trung tính.
- **Dây PE bằng đồng** `[C4]`: S tới 16 mm² thì PE = S; S trên 16 tới 35 mm² thì PE = 16; S trên 35 mm² thì PE ≥ S/2, lấy cỡ chuẩn kế trên.

### Bước 6 — Sụt áp
- Điện trở lúc dây nóng: `r = r20·[1 + 0,004·(θ − 20)]` (Ω/km); θ = 90 °C với XLPE, 70 °C với PVC. XLPE: `r = 1,28·r20` `[C14]` `[C15]`.
- 1 pha: `ΔU = 2·Idm·(L/1000)·(r·cosφ + x·sinφ)` (V). 3 pha: `ΔU = √3·Idm·(L/1000)·(r·cosφ + x·sinφ)` (V). n cáp song song: r, x chia n.
- `ΔU% = 100·ΔU/U`, U là 220 V với lộ 1 pha, 380 V với lộ 3 pha.
- `Cộng dồn = DN_DU0 + ΔU% của mọi lộ phía trên + ΔU% của lộ`. So với 5 % `[C1]`.

### Bước 7 — Sụt áp khi động cơ khởi động (chỉ khi đã nhập `IST`)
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

Σ kể mọi đoạn từ tủ nguồn; n cáp song song thì thay S bằng n·S; S từ 120 mm² nhân thêm hệ số ksec. So với **ngưỡng cắt tức thời**: MCB loại B 5·AT, loại C 10·AT, loại D 20·AT `[C19]`; MCCB, ACB 1,2·10·AT (10·AT là ngưỡng thường gặp, xem catalogue; 1,2 là sai số `[C18]`).

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
Mỗi phép kiểm nêu lộ bất lợi nhất và tên mọi lộ không đạt.

| Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|
| Dòng tải và aptomat | Idm ≤ AT; nên Itt ≤ AT | Idm > AT: KHÔNG ĐẠT; Itt > AT ≥ Idm: CẢNH BÁO | QCVN 12:2014 2.6.3.1 `[C5]` |
| Aptomat và dòng cho phép của cáp | AT ≤ Icp·K | KHÔNG ĐẠT: dây nóng quá mà aptomat chưa cắt | QCVN 12:2014 2.6.3.1 `[C5]` |
| Sụt áp cộng dồn | ≤ `DN_DU_MAX` (5 %) | KHÔNG ĐẠT | QCVN 12:2014 2.1.7 `[C1]` |
| Đủ các đoạn phía trên | có lộ cấp điện tới tủ đầu | CẢNH BÁO: cộng dồn chưa kể đoạn từ tủ nguồn tới tủ này | QCVN 12:2014 2.1.7 `[C1]` |
| Khả năng cắt | Icu ≥ Ik tại chỗ đặt | KHÔNG ĐẠT; chưa có công suất máy biến áp: CẢNH BÁO "chưa kiểm" | QCVN 12:2014 2.3.4.2, 2.6.5.4 a `[C6]` |
| Chỗ đặt thiết bị | đặt ở đầu đường dây | CẢNH BÁO: đường dây chưa có thiết bị bảo vệ ở đầu | QCVN 12:2014 2.6.3.2 a, 2.6.5.2 a `[C7]` |
| Chạm chập cuối dây | IkMin ≥ ngưỡng cắt tức thời | CẢNH BÁO: không cắt ngay; tăng tiết diện, dùng MCB loại B, hoặc thêm RCD | QCVN 12:2014 2.6.5.4 b, 2.4.2.2 `[C8]`; công thức tham khảo `[C18]` |
| Chọn lọc với lộ phía trên | AT lộ cấp > AT lộ con | CẢNH BÁO: một lộ hỏng có thể làm mất điện cả tủ | QCVN 12:2014 2.3.8.5 `[C9]` |
| Tiết diện dây pha nhỏ nhất | đèn 1,5; tủ điều khiển, động cơ 2,5; tủ phân phối 4 mm² | KHÔNG ĐẠT | QCVN 12:2014 2.1.5.1 `[C2]` |
| Dây trung tính | theo bước 5 | KHÔNG ĐẠT | QCVN 12:2014 2.1.5.2 `[C3]` |
| Dây PE | theo bước 5 | KHÔNG ĐẠT; PE = 0: CẢNH BÁO "bản vẽ không ghi dây PE" | QCVN 12:2014 2.2.5.1 e, Bảng 2 `[C4]` |
| Cáp chống cháy | tên cáp có FR, FRT, FIRE, MICA hoặc "chống cháy" | CẢNH BÁO | TCVN 9207:2012 5.3 `[C11]` |
| Công suất lộ tổng | P lộ tổng ≥ tổng Ptt các lộ con | CẢNH BÁO: sửa một trong hai số | — (số liệu phải khớp nhau) |
| Sụt áp khi khởi động (có `IST`) | ≤ `DN_DU_KD` (15 %) | KHÔNG ĐẠT | TCVN 9206:2012 4.5 `[C10]` |
| Aptomat không nhảy khi khởi động (có `IST`) | ngưỡng cắt từ dưới (B 3·AT, C 5·AT, D 10·AT; MCCB 8·AT) > IST·Idm | CẢNH BÁO | tham khảo `[C19]`; 8·AT = 0,8·10·AT `[C18]` |

Lộ động cơ có thêm câu nhắc: bơm chữa cháy đang chạy mà aptomat cắt vì quá tải thì mất bơm, nguy hiểm hơn. Quy chuẩn đòi báo quá tải để xử lý, không tự cắt `[C9]`.

## 6. Cách đọc kết quả
- **Bảng trên bản vẽ**: mỗi lộ một dòng. Đọc hai cột "Kết luận": cột đầu cho aptomat và cáp, cột cuối cho sụt áp. `Icp·K − AT` là phần dư của cáp: âm là không đạt.
- **Cộng dồn** là số đem so với 5 %, không phải ΔU của riêng lộ.
- **Lộ đạt mà có CẢNH BÁO**: hồ sơ vẫn dùng được, nhưng phải đọc câu cảnh báo và trả lời được khi thẩm định hỏi.
- **Ô chữ xanh nghiêng** là số máy chọn. Số của bản vẽ khác số máy chọn chưa chắc sai: xem cột Kết luận.

**Không đạt thì sửa gì**
- Sụt áp quá 5 %: tăng tiết diện của đoạn có ΔU lớn nhất, thường là lộ tổng; hoặc dời tủ lại gần tải.
- AT > Icp·K: tăng tiết diện, hoặc giảm AT nếu vẫn ≥ Itt; hoặc tách cáp ra (`DN_NHOM`, `DN_SO_MACH` đúng thực tế).
- Khả năng cắt thiếu: chọn aptomat có Icu lớn hơn. Dòng ngắn mạch lớn nhất ở sát máy biến áp và giảm rất nhanh theo chiều dài dây nhỏ.
- Chạm chập cuối dây không cắt ngay: tăng tiết diện, dùng loại B, hoặc thêm RCD. RCD chỉ bắt được dòng rò ra vỏ, ra đất; chập pha với trung tính thì RCD không bắt.

**So với bảng Excel mẫu.** Bảng đó lấy Icp ở cột "Air", là số của cách lắp **C với 3 ruột mang tải**: 22, 30, 40, 52, 71, 96, 119, 147, 179, 229, 278 A cho cáp 1,5 đến 95 mm² (bảng ở mục 10).
Plugin mặc định cách B2: trùng bảng mẫu ở cáp 2 lõi 1,5; 2,5; 4 mm². Cáp **từ 6 mm²** muốn ra y bảng mẫu thì chọn cách lắp **C** (lộ 3 pha). Lộ 1 pha cách C tra cột 2 ruột mang tải nên ra số lớn hơn, xem mục 10.

## 7. Ví dụ tính tay (dùng làm ca thử)
Số liệu của hồ sơ mẫu người dùng gửi. Chung cho 7.1 đến 7.4: 220 V, cosφ 0,8 (sinφ 0,6), kc 100 %, η 1, XLPE, cách B2, THANG 8 mạch, 40 °C.

### 7.1 Lộ Tủ điện tổng → TĐ-UT: 0,507 kW, 200 m, 2C 4 mm²
- P = 0,093 + 0,062 + 0,066 + 0,063 + 0,062 + 0,110 + 0,051 = 0,507 kW (tổng 7 lộ con).
- `Idm = 0,507·1000/(220·0,8) = 2,8807 A`; `Itt = 1,2·2,8807 = 3,4568 A`.
- AT: các lộ con dùng 10 A, lộ tổng phải lớn hơn ⇒ **16 A**, AF 32.
- `K = 0,78·0,91 = 0,7098`; `Icp·K = 40·0,7098 = 28,39 A`; `28,39 − 16 = 12,39` ≥ 0: ĐẠT.
- `r = 4,61·1,28 = 5,9008 Ω/km`; `r·cosφ + x·sinφ = 5,9008·0,8 + 0,1·0,6 = 4,78064`.
- `ΔU = 2·2,8807·0,2·4,78064 = 5,5086 V`; `ΔU% = 5,5086/220 = 2,504 %`.

### 7.2 Các lộ còn lại
Cáp 2,5 mm²: `7,41·1,28·0,8 + 0,06 = 7,64784`. Cáp 1,5 mm²: `12,1·1,28·0,8 + 0,06 = 12,4504`.

| Lộ | P (kW) | Idm (A) | Itt (A) | AT (A) | Dây (mm²) | Icp·K (A) | L (m) | ΔU (V) | ΔU (%) | Cộng dồn (%) |
|---|---|---|---|---|---|---|---|---|---|---|
| Tủ điện tổng → TĐ-UT | 0,507 | 2,88 | 3,46 | 16 | 4 | 28,39 | 200 | 5,51 | 2,50 | 2,50 |
| TĐ-UT → TTBC | 0,093 | 0,53 | 0,63 | 10 | 2,5 | 21,29 | 50 | 0,40 | 0,18 | 2,69 |
| TĐ-UT → TTDKXF 1 | 0,062 | 0,35 | 0,42 | 10 | 2,5 | 21,29 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TTDKXF 2 | 0,066 | 0,38 | 0,45 | 10 | 2,5 | 21,29 | 50 | 0,29 | 0,13 | 2,63 |
| TĐ-UT → TTDKXF 3 | 0,063 | 0,36 | 0,43 | 10 | 2,5 | 21,29 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TTDKXF 4 | 0,062 | 0,35 | 0,42 | 10 | 2,5 | 21,29 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TGDKV | 0,110 | 0,63 | 0,75 | 10 | 2,5 | 21,29 | 50 | 0,48 | 0,22 | 2,72 |
| TĐ-UT → EX | 0,051 | 0,29 | 0,35 | 10 | 1,5 | 15,62 | 250 | 1,80 | 0,82 | 3,32 |
| TĐ-KUT → EM | 0,240 | 1,36 | 1,64 | 10 | 1,5 | 15,62 | 250 | 8,49 | 3,86 | 3,86 |

- TTBC: `Idm = 93/176 = 0,5284`; `ΔU = 2·0,5284·0,05·7,64784 = 0,4041 V = 0,184 %`; cộng dồn `2,504 + 0,184 = 2,688 %`.
- EX: `Idm = 51/176 = 0,2898`; `ΔU = 2·0,2898·0,25·12,4504 = 1,8039 V = 0,820 %`; cộng dồn `2,504 + 0,820 = 3,324 %`.
- EM: `Idm = 240/176 = 1,3636`; `ΔU = 2·1,3636·0,25·12,4504 = 8,4889 V = 3,859 %`. Bảng không có lộ cấp điện tới TĐ-KUT ⇒ CẢNH BÁO cộng dồn chưa kể đoạn phía trên.

### 7.3 Khả năng cắt, máy biến áp 2500 kVA
- uk = 6 %; `U20 = 1,05·380 = 399 V`; `Xba = 0,06·399²/(2500·1000) = 0,0038208 Ω`.
- Tại tủ nguồn: `Ik = 399/(√3·0,0038208) = 60 291 A = 60,3 kA`.
- Tại TĐ-UT (1 pha, 200 m, 4 mm²): `R = 2·4,61·0,2 = 1,844 Ω`; `X = 0,0038208 + 2·0,1·0,2 = 0,0438208 Ω`; `Ik = 230,36/√(1,844² + 0,0438208²) = 230,36/1,84452 = 124,9 A`.
- MCB 16 kA đặt ở đầu lộ TĐ-UT, tức trong tủ nguồn: 16 < 60,3 ⇒ KHÔNG ĐẠT. Cùng MCB đó đặt ở cuối, trong TĐ-UT: 16 kA > 0,125 kA ⇒ ĐẠT, nhưng CẢNH BÁO 200 m cáp phía trước chưa có thiết bị bảo vệ.

### 7.4 Chạm chập cuối dây
- TĐ-UT: `Σ = 2·200/4 = 100`; `IkMin = 0,8·220/(1,5·0,018·100) = 176/2,7 = 65,19 A`.
- TTBC: `Σ = 100 + 2·50/2,5 = 140` ⇒ 46,56 A. EX: `Σ = 100 + 2·250/1,5 = 433,33` ⇒ 15,04 A. EM: `Σ = 2·250/1,5 = 333,33` ⇒ 19,56 A.
- Ngưỡng của MCB C10: `10·10 = 100 A`. Cả bốn lộ đều nhỏ hơn ngưỡng của mình (TĐ-UT: C16, 160 A) ⇒ CẢNH BÁO.

### 7.5 Bơm 3 pha 37 kW, cosφ 0,85, η 0,9, dài 60 m, 380 V, `DN_SO_MACH` = 8
- `Idm = 37 000/(√3·380·0,85·0,9) = 73,48 A`; `Itt = 88,18 A` ⇒ AT 100 A.
- Gõ sẵn dây 25 mm²: `r = 0,727·1,28 = 0,93056`; sinφ = 0,52678; `0,93056·0,85 + 0,08·0,52678 = 0,83312`; `ΔU = √3·73,48·0,06·0,83312 = 6,362 V = 1,674 %`: sụt áp ĐẠT.
  Nhưng `Icp·K = 105·0,7098 = 74,5 A < 100 A` ⇒ cáp KHÔNG ĐẠT.
- Khởi động 6 lần, cosφ 0,35 (sin 0,93675): `ΔU = √3·440,91·0,06·(0,93056·0,35 + 0,08·0,93675) = 18,357 V = 4,831 %` ≤ 15 %: ĐẠT.
- Để máy chọn dây: 35 mm² `128·0,7098 = 90,9 < 100`; 50 mm² `154·0,7098 = 109,3 ≥ 100` ⇒ **50 mm²**, ΔU 3,537 V = 0,931 %, PE 25 mm².

### 7.6 Bơm 160 kW, cosφ 0,85, η 0,93, `DN_SO_MACH` = 8, để trống S và số cáp
- `Idm = 160 000/(√3·380·0,85·0,93) = 307,52 A`; `Itt = 369,02 A` ⇒ AT 400 A.
- Cáp B2 lớn nhất trong bảng là 120 mm², 268 A. Một cáp cần `400/0,7098 = 563,5 A`: không đủ. Hai cáp, mỗi cáp cần 281,8 A: không đủ. Ba cáp, mỗi cáp cần 187,8 A ⇒ 70 mm² (194 A): `194·3·0,7098 = 413,1 ≥ 400`: ĐẠT.

### 7.7 Tra bảng nhanh
- K5 với 8 mạch: THANG 0,78; MANG 0,72; TUONG 0,71; BO 0,52. K6 ở 40 °C: XLPE 0,91; PVC 0,87.
- 3 pha có trung tính, dây pha → N / PE: 16 → 16 / 16; 25 → 16 / 16; 50 → 25 / 25 mm².

## 8. Giới hạn, giả thiết
- **Không tính**: thanh cái; sóng hài (nhiều đèn LED, biến tần, UPS thì trung tính có thể phải lớn bằng hoặc hơn dây pha `[C3]`); chọn lọc theo đường cong cắt (chỉ so AT); độ bền nhiệt k²S² của cáp theo số liệu hãng aptomat.
- **Không làm**: công suất trạm biến áp, máy phát, bộ chuyển nguồn (ATS). Ngắn mạch tính theo máy biến áp; khi chạy máy phát dòng ngắn mạch nhỏ hơn nhiều, phải kiểm riêng.
- **Chỉ cáp đồng.** Cáp nhôm không có trong bảng.
- **Trục đứng**: đường trục cấp điện cho một hoặc nhiều tầng phải từ 6 mm² `[C2]`. Máy không biết lộ nào là trục đứng, chỉ giữ mức 4 mm² cho lộ cấp tủ: gõ S cho đúng.
- **Tủ điều khiển được cấp 220 V** xếp vào mạch động lực (2,5 mm²), không phải mạch tín hiệu và điều khiển (0,5 mm²). Đây là cách hiểu của plugin.
- **Hệ số thang cáp (THANG, MANG)** trong bảng gốc đi với cách lắp E, F. Hồ sơ mẫu ghép với Icp của cách B2, nhỏ hơn cách E, nên thiên về an toàn. Nhiều mạch chung một ống hay bó lại thì phải chọn BO.
- **Đoán loại tải** dựa vào tên: xem lại cột Loại tải khi tên viết tắt lạ.
- **RCD** chỉ được nhắc, không tính. Sơ đồ nối đất TT, TN-S bắt buộc có RCD `[C8]`.
- **IkMin** là công thức gần đúng, bỏ qua điện kháng và nguồn phía trên tủ nguồn. Nhiều cáp song song: tài liệu gốc dùng hệ số 2; 2,7; 3; 3,2 cho 2, 3, 4, 5 cáp, nhỏ hơn số cáp từ 3 trở lên; gặp lộ từ 3 cáp thì coi IkMin của plugin là lạc quan.
- Mặc định 1,2; 0,8; 40 °C; aptomat nhỏ nhất 10 A lấy theo hồ sơ mẫu, không phải quy chuẩn.

## 9. Căn cứ (trích nguyên văn)
`[Q12:n]` = `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md`, dòng n (QCVN 12:2014/BXD).

**Quy chuẩn, tiêu chuẩn Việt Nam**
- `[C1]` QCVN 12:2014/BXD, 2.1.7 — "Độ sụt điện áp giữa điểm đầu cấp điện so với mọi thiết bị điện trong hệ thống điện nhà không được lớn hơn 5% điện áp danh định của hệ thống điện nhà." — nguồn: `[Q12:222]`.
- `[C2]` QCVN 12:2014/BXD, 2.1.5.1 — "Tiết diện của dây pha trong các mạch xoay chiều không được nhỏ hơn các giá trị sau: Cho mạch chiếu sáng: 1,5 mm2; Cho mạch động lực và chiếu sáng và mạch dành riêng cho động lực: 2,5 mm2; Cho mạch tín hiệu và điều khiển: 0,5 mm2; Cho đường dẫn điện từ tủ điện tầng đến tủ điện của các căn hộ hoặc phòng: 4 mm2; Cho đường dẫn điện trục đứng cấp điện cho một hoặc một số tầng: 6 mm2" — nguồn: `[Q12:188]` đến `[Q12:198]`.
- `[C3]` QCVN 12:2014/BXD, 2.1.5.2 — a) "Dây trung tính phải có tiết diện ít nhất bằng tiết diện của dây pha trong các trường hợp sau đây: Trong mạch điện một pha 2 dây; Trong mạch điện ba pha, tiết diện của dây pha nhỏ hơn hoặc bằng 16 mm2"; c) "tiết diện của dây trung tính cũng không được nhỏ hơn 50 % tiết diện của dây pha"; "Dây trung tính được bảo vệ chống quá dòng điện"; "Tiết diện của dây trung tính không nhỏ hơn 16 mm2." — nguồn: `[Q12:200]` đến `[Q12:218]`.
- `[C4]` QCVN 12:2014/BXD, 2.2.5.1 e — "Tiết diện của dây PE không nhỏ hơn các trị số quy định tại Bảng 2."; Bảng 2, dây PE bằng đồng: "S ≤ 16: S; 16 < S ≤ 35: 16; S > 35: S/2" — nguồn: `[Q12:238]` đến `[Q12:246]`.
- `[C5]` QCVN 12:2014/BXD, 2.6.3.1 — "Trong hệ thống điện nhà phải sử dụng thiết bị bảo vệ chống quá tải đáp ứng đồng thời hai điều kiện sau đây: IB ≤ In ≤ Iz (3) và I2 ≤ 1,45 x Iz (4)" (IB = Idm, In = AT, Iz = Icp·K) — nguồn: `[Q12:158]` đến `[Q12:172]`.
- `[C6]` QCVN 12:2014/BXD, 2.3.4.2 — "Thiết bị bảo vệ phải có khả năng cắt được dòng ngắn mạch lớn nhất."; 2.6.5.4 a — "Dòng cắt của mỗi thiết bị bảo vệ chống ngắn mạch không được nhỏ hơn dòng ngắn mạch dự kiến ở chỗ đặt thiết bị bảo vệ chống ngắn mạch, trừ các trường hợp sau đây: …" — nguồn: `[Q12:44]`, `[Q12:270]`.
- `[C7]` QCVN 12:2014/BXD, 2.6.3.2 a — "Thiết bị bảo vệ chống quá tải phải được lắp đặt ở chỗ có sự thay đổi (tiết diện dây dẫn, phương pháp lắp đặt, kết cấu) làm cho khả năng tải dòng điện cho phép của dây dẫn bị giảm đi, trừ các trường hợp quy định tại Điểm b của mục 2.6.3.2 và tại mục 2.6.4."; 2.6.5.2 a nói tương tự cho ngắn mạch — nguồn: `[Q12:176]`, `[Q12:262]`.
- `[C8]` QCVN 12:2014/BXD, 2.6.5.4 b — "Đối với cáp và dây dẫn có cách điện thì tất cả dòng điện do ngắn mạch gây ra ở một điểm bất kỳ của mạch điện phải được cắt trước khi cách điện của dây dẫn nóng tới giới hạn nhiệt độ cho phép"; 2.4.2.2 — "Đối với sơ đồ TT và TN-S phải lắp đặt RCD để bảo vệ chống sự cố chạm vỏ." — nguồn: `[Q12:276]`, `[Q12:252]`.
- `[C9]` QCVN 12:2014/BXD, 2.3.8.3 — "Trường hợp cắt quá tải làm mất nguồn cấp điện có thể gây ra mối nguy hiểm lớn hơn thì thiết bị bảo vệ chống quá tải không được tự động cắt nguồn điện mà phải có biện pháp theo dõi sự xuất hiện của quá tải để khắc phục."; 2.3.8.5 — "Thiết bị bảo vệ chống quá dòng phải được chọn và lắp đặt sao cho không để quá dòng trong một mạch làm ảnh hưởng đến hoạt động đúng của mạch dùng cho dịch vụ an toàn." — nguồn: `[Q12:100]`, `[Q12:104]`.
- `[C10]` TCVN 9206:2012, 4.3 — "Cấp điện cho các động cơ điện (máy điện) phải lấy từ lưới điện 380/220 V trung tính nối đất trực tiếp."; 4.5 — "Tổn thất điện áp ở cực của các bóng đèn và của các thiết bị động lực đặt xa nhất so với điện áp định mức không được vượt quá các trị số sau: … Khi khởi động động cơ: 15%"; 5.10 — "Khi xác định công suất tính toán của các động cơ điện của thiết bị chữa cháy, phải lấy hệ số yêu cầu bằng 1 với số lượng động cơ bất kì." — nguồn: bản chữ của TCVN 9206:2012 trên mạng, tr. 7 và 12 của file; chưa chép vào repo.
- `[C11]` TCVN 9207:2012, 5.3 — ý chính: dây cấp điện cho phụ tải PCCC (đèn thoát hiểm, trung tâm báo cháy, bơm, quạt tăng áp…) phải có vỏ chống cháy. CHƯA CÓ NGUYÊN VĂN trong repo; tóm tắt ở `00_QUAN_LY_DU_AN/khao_sat/C4_dien_bao_chay.md` mục 19.1, nên chỉ dùng để cảnh báo.

**Tham khảo (tài liệu nước ngoài, không phải quy chuẩn Việt Nam)**
- `[C12]` Dòng cho phép Icp: ABB, Electrical installation handbook, Volume 2, 4th edition (2006), Table 8 tr. 38 đến 40 (B1, B2, C, E, F) và Table 15 tr. 48 (D). Không khí 30 °C; đất 20 °C, 2,5 K·m/W. Hàng dùng trong ví dụ, đồng, XLPE: B2 2 ruột "22 30 40" (1,5; 2,5; 4 mm²); B2 3 ruột "105 128 154 194 233 268" (25 đến 120 mm²).
- `[C13]` Hệ số hiệu chỉnh: cùng tài liệu ABB Volume 2. Nhiệt độ không khí Table 4 tr. 31, ở 40 °C: PVC "0.87", XLPE "0.91". Nhiệt độ đất Table 10 tr. 44. Nhóm cáp Table 5 tr. 34, 8 mạch: bó "0.52", trên tường "0.71", máng đục lỗ "0.72", thang "0.78"; "No further reduction factor for more than nine circuits or multicore cables".
- `[C14]` Điện trở r20 của ruột đồng lớp 2 (IEC 60228), đọc ở bảng cáp IEC 60502-1 của hãng cáp: "12,1 7,41 4,61 3,08 1,83 1,15 0,727 0,524 0,387 0,268" Ω/km cho 1,5 đến 70 mm².
- `[C15]` Hệ số nhiệt và điện kháng: Schneider Electric, Cahier technique no. 158, tr. 25 — "The factor 0.004 / °C is valid for copper, aluminium and aluminium alloys."; tr. 15 — "0.08 mΩ/ m for a three-phase cable". Trị 0,1 Ω/km tới 16 mm² theo bảng cáp của hồ sơ mẫu.
- `[C16]` uk của máy biến áp: IS 2026-5:2011 (chép IEC 60076-5), Table 1, trị NHỎ NHẤT — "25-630: 4.0; 631-1 250: 5.0; 1 251-2 500: 6.0; 2 501-6 300: 7.0" %.
- `[C17]` Hệ số 1,05: IS 13234:1992 (chép IEC 909:1988), Table I, "Other voltages: 1.05"; ví dụ ở tr. 57 tính cho lưới 380 V cũng dùng "1.05 * 380 V". Cahier 158 tr. 14 — điện áp không tải của máy biến áp "is 3 to 5 % greater than the on-load voltage across the terminals". Lưới khai 400 V (ô `DN_U3` = 400): vẫn nhân 1,05, dòng ra lớn hơn khoảng 5 %, an toàn.
- `[C18]` Dòng ngắn mạch nhỏ nhất và sai số 1,2: ABB Volume 2, tr. 73, công thức (2.1), (2.2), (3): điện trở suất đồng "0.018", ksec "0.9 0.85 0.80 0.75 0.72" cho 120, 150, 185, 240, 300 mm²; "1.2 is the tolerance at the trip threshold". Volume 1, mục 3.2: ngưỡng cắt từ của MCCB "I3 = 10 x In", trị thật "within the range 0.8·I3 and 1.2·I3".
- `[C19]` MCB: BEAMA, Guide to low voltage circuit-breaker standards (2022), mục 3.2.1 tr. 9 — "The preferred values are 6, 8, 10, 13, 16, 20, 25, 32, 40, 50, 63, 80, 100 and 125A."; mục 3.3.1 tr. 10 — "B 3 to 5 In", "C 5 to 10 In", "D 10 to 20 In". Ranh giới MCB / MCCB / ACB theo ampe, dãy AF, AT trên 125 A: quy ước.
- `[C20]` I2: Siemens, Miniature Circuit Breakers Technology primer, tr. 46 — MCB "= 1.45 x In"; ABB, Electrical installation handbook, Volume 1, 4th edition, mục 3.2.1 — "must trip within 1.3 times the set current".

## 10. Đối chiếu Excel tham khảo
Bảng "Tính toán cáp chính, sụt áp và thiết bị bảo vệ" của hồ sơ mẫu người dùng gửi (file Excel nhúng trong bản vẽ): plugin ra đúng cả 9 dòng (mục 7.2). Chỗ plugin làm khác:
- **Icp**: bảng mẫu dùng một cột "Air" cho mọi cáp nhiều lõi. Cột đó trùng cách lắp C, 3 ruột mang tải.

| Tiết diện (mm²) | 1,5 | 2,5 | 4 | 6 | 10 | 16 | 25 | 35 | 50 | 70 | 95 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Bảng mẫu, cột "Air" | 22 | 30 | 40 | 52 | 71 | 96 | 119 | 147 | 179 | 229 | 278 |
| Cách C, 3 ruột (lộ 3 pha) | 22 | 30 | 40 | 52 | 71 | 96 | 119 | 147 | 179 | 229 | 278 |
| Cách C, 2 ruột (lộ 1 pha) | 24 | 33 | 45 | 58 | 80 | 107 | 138 | 171 | 209 | 269 | 328 |
| Cách B2, 2 ruột (lộ 1 pha, mặc định) | 22 | 30 | 40 | 51 | 69 | 91 | 119 | 146 | 175 | 221 | 265 |

- **Cộng dồn**: bảng mẫu cho lộ đèn sự cố bắt đầu từ 0, bỏ mất đoạn từ nguồn tới tủ của nó. Plugin báo thiếu đoạn phía trên.
- **Khả năng cắt**: bảng mẫu không tính, chỉ ghi 16 kA, 85 kA trên sơ đồ. Plugin tính dòng ngắn mạch rồi so.
- **Chạm chập cuối dây**: bảng mẫu không xét. Plugin cảnh báo.
- **Trung tính**: bảng mẫu ghi "= 1/2 phase". Quy chuẩn đòi bằng dây pha ở mạch 1 pha và ở mạch 3 pha tới 16 mm² `[C3]`.
