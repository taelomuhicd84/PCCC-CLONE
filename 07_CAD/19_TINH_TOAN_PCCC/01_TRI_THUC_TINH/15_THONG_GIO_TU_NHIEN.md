# 15 — Thông gió (thoát khói) tự nhiên: bằng áp suất và NFPA 204

File này là nội dung nút **?** của hạng mục 15 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `15_THONG_GIO_TU_NHIEN/cad/*.cs` và nguồn ca thử
`04_KIEM_THU_TINH/Thu15_ThongGio.cs` (mục 7). Trị số: `03_DU_LIEU_TINH/thong_gio.json` (mỗi khoá có `nguon`, `nguyen_van`). `[Cx]` = căn cứ mục 9.

**NFPA 204-2021 chương 9 dùng cho nhà một tầng không có sprinkler (mục 1.1.1), hoặc tầng trên cùng của nhà nhiều tầng (A.1.1.1). Tờ tính lấy một đám cháy, chân ở mặt sàn. Đám cháy dài, hẹp (dãy kệ) thì phải có cạnh dài Ws để nhân thêm khói theo mục 9.2.3.5; tờ để trống Ws là tính cho đám cháy gọn.**

Trị số, công thức cách B đã đối chiếu bản tiếng Việt NFPA 204-2021 `[C9]`; tính lại 9 ca của Bảng D.8 trong tiêu chuẩn thì khớp (mục 7).

---

## 1. Dùng khi nào
- Nhà một tầng, tầng trên cùng của nhà nhiều tầng (hoặc nhà nhiều tầng khi tính toán cho phép) muốn dùng thoát khói tự nhiên thay cho quạt: QCVN 06 D.8 đòi **có tính toán thoát khói** với điều kiện bất lợi nhất `[C1]`.
- **Bằng áp suất:** phòng, hành lang, sảnh có cửa bù khí ở thấp và cửa thoát khói ở cao trên tường. Tìm mặt phẳng cân bằng áp suất, vận tốc, lưu lượng qua hai cửa.
- **NFPA 204:** nhà xưởng, kho một tầng (hoặc tầng trên cùng của nhà nhiều tầng), không có sprinkler, có cửa thoát khói trên mái, đám cháy thiết kế biết trước nhiệt lượng. Tìm diện tích cửa mái cần.
- Hai cách độc lập, mỗi cách một tờ tính, không dùng chung ô.

## 2. Cách dùng trong AutoCAD
1. Gõ `PCCC_TINHTOAN` → **15 · Thông gió tự nhiên**, chọn thẻ **Bằng áp suất** hoặc **NFPA 204**.
2. **Chọn vùng** (`PCCC_TT_THONGGIO`): bấm trong phòng hoặc chọn polyline kín; plugin điền tên khu vực và diện tích sàn cho thẻ đang mở, ô khác giữ nguyên. Chọn vùng ở bản vẽ khác thì mọi ô về mặc định, có báo.
3. Sửa ô nền vàng, kết quả tính lại ngay. Ô trống trở về mặc định; riêng Ws để trống nghĩa là đám cháy gọn. Ô sai nền đỏ kèm lý do, khi đó ô tính in "–".
   Kích thước cửa gõ trong MỘT ô, theo mét: `2x1,3x1,8` là 2 cửa rộng 1,3 cao 1,8; `1,3x1,8` là một cửa.
4. **Số mẫu:** kích thước, cao độ, diện tích, lưu lượng, đám cháy mặc định là số của file Excel mẫu, KHÔNG phải trị số tiêu chuẩn. Ô nào chưa sửa thì ghi "số mẫu, sửa theo công trình"; dòng KẾT LUẬN đếm số ô còn lại, đầu thuyết minh kể tên.
   Số mẫu trùng số thật thì gõ lại đúng số đó.
5. **Vẽ bảng** (`PCCC_TT_THONGGIO_BANG`: bảng và hình mặt cắt lên bản vẽ) · **Thuyết minh** (HTML, in ra PDF).

## 3. Số liệu vào
Gõ `TGA_T1`, `TGA_K`, `TGA_CD`, `TGB_CDV`, `TGB_CDI` khác số mặc định thì căn cứ in là "người dùng nhập", không mang tên tiêu chuẩn nữa.
### Bằng áp suất
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `TGA_TEN` | Tên khu vực | — | — | bản vẽ, nhập | Sảnh thông tầng | — |
| `TGA_T1` | Nhiệt độ khói trong công trình | T1 | °C | theo vật cháy, gõ đè được | 300 | `[C2]` |
| `TGA_LOAI` | Vật cháy | — | — | chọn | Sợi; hành lang, sảnh | `[C2]` |
| `TGA_T0` | Nhiệt độ không khí ngoài công trình: cao nhất ở địa phương | T0 | °C | nhập | 40,6 | `[C3]` |
| `TGA_CUA1` | Cửa bù khí: số lượng × rộng × cao | — | m | nhập | 1 × 1 × 1 | số mẫu |
| `TGA_K` | Tỉ lệ diện tích hữu hiệu của cửa | k | — | nhập | 0,85 | quy ước của bảng Excel |
| `TGA_THOAT` | Người thoát nạn qua cửa bù khí | — | — | chọn | Có | `[C6]` |
| `TGA_CUA2` | Cửa thoát khói: số lượng × rộng × cao | — | m | nhập | 1 × 1,3 × 1,8 | số mẫu |
| `TGA_S` | Diện tích sàn khu vực | F | m² | bản vẽ, nhập | 76,3 | số mẫu |
| `TGA_H` | Khoảng cách đứng từ tâm cửa bù khí tới tâm cửa thoát khói | H | m | nhập | 4,4 | số mẫu |
| `TGA_Z1` | Cao độ tâm cửa bù khí | z1 | m | nhập; chưa gõ thì bằng nửa chiều cao cửa bù khí (cửa sát sàn) | 0,5 | số mẫu |
| `TGA_QCACH` | Cách lấy lưu lượng khói | — | — | chọn | Gõ số | `[C7]` |
| `TGA_Q` | Lưu lượng khói yêu cầu | Q2yc | m³/h | nhập | 3.000 | số mẫu |
| `TGA_Y` | Cao từ sàn tới mép dưới lớp khói (gõ số và phòng; hành lang, sảnh lấy 2 m) | Y | m | nhập | 2,5 | `[C1]` `[C7]` |
| `TGA_SPK` | Có sprinkler | — | — | chọn | Không | `[C8]` |
| `TGA_NHA` | Loại nhà | — | — | chọn | Hành lang, sảnh nhà ở (γ = 6) | `[C7]` |
| `TGA_B` | Rộng cánh cửa lớn nhất | B | m | nhập |  | `[C7]` |
| `TGA_HC` | Cao cửa | H | m | nhập | 2,1 | quy ước plugin |
| `TGA_KD` | Người thoát qua một cửa (nhà công cộng) | Kd | — | chọn | Từ 25 người (Kd = 1) | `[C7]` |
| `TGA_CD` | Hệ số lưu lượng của cửa, dùng cho cả hai cửa | Cd | — | nhập | 0,65 | `[C4]` |

### NFPA 204
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `TGB_TEN` | Tên khu vực | — | — | bản vẽ, nhập | Nhà xưởng | — |
| `TGB_H` | Chiều cao từ sàn tới nóc gió | H | m | nhập | 11 | số mẫu |
| `TGB_S` | Diện tích sàn khu vực (chỉ để chặn đám cháy lớn hơn sàn) | F | m² | bản vẽ, nhập | 3.600 | số mẫu |
| `TGB_AF` | Diện tích đám cháy | Af | m² | nhập | 45 | số mẫu |
| `TGB_WS` | Cạnh dài đám cháy dãy kệ (hoặc dãy hàng, băng tải dài và hẹp); đám cháy gọn thì để trống | Ws | m | nhập |  | `[C9]` mục 9.2.3.4, 9.2.3.5 |
| `TGB_QM` | Nhiệt giải phóng trên 1 m² sàn | q″ | kW/m² | nhập | 3.000 | số mẫu; `[C9]` Bảng E.5.2(b) |
| `TGB_ZS` | Chiều cao từ sàn tới đáy lớp khói | zs | m | nhập | 3 | số mẫu |
| `TGB_T0` | Nhiệt độ không khí ngoài công trình | T0 | °C | nhập | 40,6 | `[C3]` |
| `TGB_CUA1` | Cửa bù khí: số lượng × rộng × cao, tính từ sàn | — | m | nhập | 3 × 4 × 2,5 | số mẫu |
| `TGB_CDI` | Hệ số lưu lượng cửa bù khí | Cdi | — | nhập, hãng cửa | 0,55 | `[C9]` Bảng 9.2.4.2 |
| `TGB_THOAT` | Người thoát nạn qua cửa bù khí | — | — | chọn | Có | `[C6]` |
| `TGB_CDV` | Hệ số lưu lượng cửa thoát khói | Cdv | — | nhập, hãng cửa | 0,55 | `[C9]` Bảng 9.2.4.2 |
| `TGB_CUA2` | Cửa thoát khói trên mái, chỉ đếm cửa trong khu vực đang tính: số lượng × rộng × dài | — | m | nhập | 2 × 3 × 42 | số mẫu |
| `TGB_HV` | Từ tâm cửa thoát khói lên nóc | hv | m | nhập | 0,6 | số mẫu |
| `TGB_KC` | Khoảng cách tâm hai cửa thoát khói | S | m | nhập | 32 | số mẫu |
| `TGB_R` | Từ điểm tường xa nhất tới tâm cửa thoát gần nhất: điểm bất kỳ trên tường hoặc rèm, thường là góc nhà | r | m | nhập | 15 | số mẫu |

## 4. Công thức từng bước
T do K = °C + 273; R = 287,05 J/(kg·K); P = 101.325 Pa; g = 9,81 m/s² (số của bảng Excel).
### A. Bằng áp suất
1. `ρ0 = P/(R·T0)`, `ρ1 = P/(R·T1)`: khối lượng riêng không khí ngoài, khói trong.
2. `A1 = n·rộng·cao·k`, `A2 = n·rộng·cao·k`: diện tích hữu hiệu cửa bù khí, cửa thoát khói.
3. `H1 = H / (1 + (ρ0/ρ1)·(A1/A2)²)`, `H2 = H − H1`, `z0 = z1 + H1`, `z2 = z1 + H`: mặt phẳng cân bằng áp suất, nơi áp suất trong nhà bằng ngoài nhà. Suy từ khối lượng không khí vào bằng khối lượng khói ra.
4. `P1 = (ρ0 − ρ1)·g·H1`, `P2 = −(ρ0 − ρ1)·g·H2` `[C5]`. P1 dương: không khí từ ngoài vào. P2 âm: khói từ trong ra.
5. `V1 = √(2·P1/ρ0)`, `V2 = √(2·|P2|/ρ1)`.
6. `Q1tt = Cd·A1·V1`, `Q2tt = Cd·A2·V2` `[C4]`. Hai lưu lượng thể tích khác nhau vì khói nhẹ hơn; khối lượng `Q1tt·ρ0 = Q2tt·ρ1` bằng nhau, tờ tính in cả hai để tự kiểm.
7. `Q2yc`: gõ số, hoặc tính theo TCVN 5687:2024 phụ lục H bằng lõi của phép tính 13 Hút khói (H.2 cho phòng, H.1 cho hành lang, sảnh) `[C7]`. Phòng có sprinkler nhân thêm Ks = 1,2 vì hút tự nhiên `[C8]`.
8. `Q1yc = 0,85·Q2yc·ρ1/ρ0`: bù khí 85 % LƯỢNG khói `[C10]`, đổi từ khói nóng sang không khí ngoài.
9. **Lúc đáy lớp khói ở cao độ Y** (dòng 23). Các bước trên coi khói đầy từ z1 lên z2, như bảng Excel. Nhưng cửa phải giữ đáy lớp khói ở Y `[C1]`, khi đó khói chỉ đẩy trên đoạn z2 − Y:
   `Q2k = Cd·A2·√(2·(ρ0 − ρ1)·g·H2k/ρ1)`, `H2k = (z2 − Y)·r/(1 + r)`, `r = (ρ0/ρ1)·(A1k/A2)²` `[C4]` `[C5]`. A1k là phần A1 của cửa bù khí nằm dưới Y `[C6]`. Hành lang, sảnh: Y = 2 m. z2 ≤ Y hoặc A1k = 0 thì Q2k = 0.
10. Thiếu Q2k: `A2 cần = m·A1k·√(ρ0 / (Cd²·A1k²·2·ρ0·ρ1·(ρ0 − ρ1)·g·(z2 − Y) − m²·ρ1))`, `m = Q2yc·ρ1`. Mẫu số không dương: tăng cửa thoát khói bao nhiêu cũng không đủ, phải tăng cửa bù khí hoặc H.

### B. NFPA 204 `[C9]`
1. `Q = Af·q″`, `D = √(4·Af/π)`, `Qc = 0,7·Q`. `d = H − hv − zs`: độ dày lớp khói, đo tới tâm cửa thoát khói (Hình 5.4.2(b) của tiêu chuẩn).
2. `L = 0,235·Q^0,4 − 1,02·D` (cao ngọn lửa), `zv = 0,083·Q^0,4 − 1,02·D` (gốc ảo của cột khói).
3. Khói vào lớp khói: L ≥ zs thì `mp = 0,0056·Qc·zs/L` (mục 9.2.3.7); L < zs thì (mục 9.2.3.6) `mp = 0,071·Qc^(1/3)·(zs − zv)^(5/3)·[1 + 0,027·Qc^(2/3)·(zs − zv)^(−5/3)]`.
   Đám cháy dài, hẹp có gõ Ws: nhân mp ở trên với `kdh = (4·Ws/zs)^(2/3)` khi zs < 4·Ws (mục 9.2.3.5); zs ≥ 4·Ws thì kdh = 1 (mục 9.2.3.4).
4. `T = T0 + K·Qc/(cp·mp)`, K = 0,5, cp = 1 kJ/(kg·K); `ΔT = T − T0`.
5. `Ava = mp / √(2·ρ0²·g·d·T0·ΔT/T²)`: diện tích khí động cần, khi cửa bù khí rất lớn.
6. `x = (Ava/(Cdi·Ai))²·T0/T`, `M = 1/√(1 − x)`, `Av cần = M·Ava/Cdv`: nghiệm của công thức 9.2.4.1 khi khói ra bằng khói vào (mục 9.2.5.3). Ai chỉ tính phần cửa nằm dưới đáy lớp khói `[C6]`. x ≥ 1: cửa bù khí quá nhỏ.
7. `v = mp/(ρ0·Ai)`: không khí vào bằng khối lượng khói ra. `Av có = n·rộng·dài`, n là số cửa trong khu vực đang tính (mục 9.2.5.1). `Hv = H − hv`: là H trong NFPA 204.

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Cách | Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|---|
| A | Diện tích cửa thoát khói | A2 ≥ 2,5 % F | KHÔNG ĐẠT | `[C11]` |
| A | Mép dưới cửa thoát khói | z2 − cao/2 ≥ 2,2 m | KHÔNG ĐẠT | `[C11]` |
| A | Mặt phẳng cân bằng | z0 ≥ 2 m | KHÔNG ĐẠT | điều kiện của bảng Excel: trên z0 khói bị đẩy ra qua khe cửa |
| A | Đáy lớp khói | Y ≥ 2 m | KHÔNG ĐẠT | `[C1]` |
| A | Dòng một chiều | mép trên cửa bù khí ≤ z0 ≤ mép dưới cửa thoát khói | CẢNH BÁO: khí đi hai chiều, số tính kém tin | `[C4]` |
| A | Vận tốc qua cửa bù khí | Cd·V1 = Q1tt/A1 ≤ 6 m/s (vận tốc trung bình qua cửa), chỉ khi có người thoát nạn qua cửa | KHÔNG ĐẠT | `[C6]` |
| A | Lưu lượng | Q1tt ≥ Q1yc; Q2tt ≥ Q2yc | KHÔNG ĐẠT | `[C10]` `[C7]` |
| A | Lưu lượng khi đáy lớp khói ở Y | Q2k ≥ Q2yc | KHÔNG ĐẠT, nêu A2 cần | `[C1]` `[C6]` `[C7]` |
| A | Phép kiểm của phụ lục H | Y ≤ 4 m; F ≤ 3.000 m²; B trong Bảng H.1 | như phép tính 13, in ở dòng 18 | `[C1]` `[C7]` |
| A | Nhiệt độ khói khi tính Q2yc theo phụ lục H | T1 ≤ nhiệt độ của H.3 (phòng: theo vật cháy; hành lang, sảnh: 300 °C) | CẢNH BÁO: khói nóng hơn thì nở nhiều hơn, Q2yc tính theo H.3 bị thiếu | `[C2]` |
| B | Nhiệt lượng đám cháy | Q ≤ Qmax = 12.000·zs^2,5 (kW, m) | KHÔNG ĐẠT: NFPA 204 không áp dụng | `[C9]` |
| B | Đáy lớp khói | zs ≥ 2 m | KHÔNG ĐẠT | `[C1]` |
| B | Nhiệt độ lớp khói | T ≤ 600 °C | KHÔNG ĐẠT: NFPA 204 không áp dụng | `[C9]` |
| B | Chênh nhiệt độ | ΔT ≥ 110 K | CẢNH BÁO: khói nguội, khó tự thoát | `[C9]` |
| B | Vận tốc qua cửa bù khí | v ≤ 6 m/s, chỉ khi có người thoát nạn qua cửa | KHÔNG ĐẠT | `[C6]` |
| B | Cửa bù khí đủ lớn | x < 1 | KHÔNG ĐẠT: tăng cửa thoát khói cũng không đủ | `[C9]` |
| B | Diện tích cửa thoát khói | Av có ≥ Av cần | KHÔNG ĐẠT | `[C9]` |
| B | Diện tích một cửa thoát khói | rộng × dài ≤ 2d² | KHÔNG ĐẠT | `[C9]` |
| B | Bố trí | S ≤ 4Hv (từ hai cửa); r ≤ 2,8Hv, r đo từ điểm tường xa nhất tới tâm cửa thoát gần nhất | KHÔNG ĐẠT | `[C9]` |

Ô sai (không tính): ô không phải một số, ngoài miền; T1 ≤ T0; mép dưới cửa bù khí nằm dưới sàn; Af > F; Ws < √Af (cạnh dài không thể ngắn hơn cạnh hình vuông cùng diện tích); zs ≥ H; hv ≥ H − zs.

## 6. Cách đọc kết quả
- Cột Ghi chú: chữ thường là công thức, căn cứ (dòng không đạt thì là cách sửa); câu đậm là phép kiểm, in cả hai con số. Rê chuột xem công thức, thay số, căn cứ đủ. Hai số sát nhau thì in thêm số lẻ để thấy số nào lớn hơn.
- **z0 không phải là biên dưới lớp khói.** Đó là nơi áp suất trong bằng ngoài. Biên dưới lớp khói ở cách A là Y (hành lang, sảnh: 2 m), ở cách B là zs.
- **Dòng 23 là dòng quyết định:** dòng 22 tính lúc khói đã xuống tới cửa bù khí; dòng 23 tính lúc khói mới dày tới Y, lực đẩy yếu hơn. Dòng 22 đạt mà dòng 23 không đạt nghĩa là khói sẽ hạ xuống thấp hơn Y.
- Q2k thiếu: làm theo cột Ghi chú (tăng cửa thoát khói tới A2 đã nêu, tăng cửa bù khí, đặt cửa thoát cao hơn đáy khói, đặt cửa bù khí dưới đáy khói).
- H gõ tay là số đo từ tâm cửa bù khí: đổi cửa bù khí thì tâm cửa đổi, đo lại H.
- Cd·V1 quá 6 m/s: tăng cửa bù khí. Tăng cửa thoát khói làm V1 tăng thêm.
- z0 quá thấp: cửa bù khí lớn hơn nhiều so với cửa thoát khói; tăng cửa thoát khói thì z0 lên.
- Cách B, "cửa bù khí quá nhỏ": tăng số hoặc bề rộng cửa bù khí. Tăng chiều cao cửa quá zs không có tác dụng.
- Cách B, T quá 600 °C hoặc Q quá Qmax: không dùng NFPA 204 cho ca đó được. Nâng đáy lớp khói zs, hoặc giảm đám cháy thiết kế.
- Cách B, một cửa quá 2d²: cửa lớn hút lẫn không khí sạch dưới lớp khói. Chia thành nhiều cửa nhỏ hơn.
- Cách B, có gõ Ws: khói tăng kdh lần nên cả cửa bù khí lẫn cửa thoát khói phải lớn hơn nhiều. Muốn giảm thì cắt dãy kệ ngắn lại bằng lối đi đủ rộng (mục 8.2.3, xem mục 8). Nâng zs thường không bớt: kdh nhỏ đi nhưng khói và diện tích cửa cần lại tăng.
- CẢNH BÁO vẫn là đạt nhưng phải xem lại; KHÔNG ĐẠT ở một dòng thì cả tờ KHÔNG ĐẠT.

## 7. Ví dụ tính tay (dùng làm ca thử)
**A, số mẫu:** A1 = 1·1·1·0,85 = 0,85 m²; A2 = 1·1,3·1,8·0,85 = 1,989 m²; H = 4,4 m; z1 = 0,5 m; T1 = 573 K; T0 = 313,6 K; Cd = 0,65.
- `ρ0 = 101325/(287,05·313,6) = 1,1256`; `ρ1 = 101325/(287,05·573) = 0,61603 kg/m³`
- `H1 = 4,4/(1 + (1,1256/0,61603)·(0,85/1,989)²) = 3,2991 m`; `z0 = 3,7991 m ≥ 2 m`: ĐẠT
- `P1 = (1,1256 − 0,61603)·9,81·3,2991 = 16,492 Pa`; `P2 = −5,5031 Pa`
- `V1 = √(2·16,492/1,1256) = 5,4132 m/s`; `Cd·V1 = 3,5186 m/s ≤ 6 m/s`: ĐẠT; `V2 = √(2·5,5031/0,61603) = 4,2269 m/s`
- `Q1tt = 0,65·0,85·5,4132 = 2,9908 m³/s`; `Q2tt = 0,65·1,989·4,2269 = 5,4647 m³/s`; `m = 3,3664 kg/s` ở cả hai cửa
- `Q2yc = 3000/3600 = 0,8333 m³/s`; `Q1yc = 0,85·0,8333·0,61603/1,1256 = 0,3877 m³/s`: ĐẠT
- Đáy khói ở Y = 2,5 m: `r = (1,1256/0,61603)·(0,85/1,989)² = 0,33369`; `H2k = (4,9 − 2,5)·r/(1 + r) = 0,60049 m`; `Q2k = 0,65·1,989·√(2·(1,1256 − 0,61603)·9,81·0,60049/0,61603) = 4,0359 m³/s ≥ 0,8333`: ĐẠT

**A, dòng 22 đạt mà dòng 23 không đạt:** như trên, phòng F = 70 m², vật cháy rắn (T1 = 723 K), Y = 2,5 m. `Q2yc = 21.058/3600 = 5,849`; `Q2tt = 7,471`; `r = 0,42105`; `H2k = 0,71111 m`; `Q2k = 5,518 m³/s < 5,849`: KHÔNG ĐẠT, cần A2 ≥ 2,52 m².

**B:** Af = 45 m²; q″ = 3.000 kW/m²; zs = 3 m; Cdv = Cdi = 0,55; Ai = 30 m²; tâm cửa thoát khói cao 11 m, trừ dòng số mẫu.
| Ca | Kết quả |
|---|---|
| T0 = 283 K | mp 84,553 kg/s; T 841,82 K; Ava 11,454 m²; M 1,0924; Av cần 22,749 m²; v 2,2596 m/s |
| T0 = 313,6 K | T 872,42 K; Ava 12,495 m²; M 1,1224; Av cần 25,499 m²; v 2,5039 m/s |
| Số mẫu: T0 = 313,6 K, H = 11 m, hv = 0,6 m (d = 7,4 m) | Ava 12,992 m²; M 1,1344; Av cần 26,796 m² |
| Af = 5, q″ = 500, T0 = 313,6 K (L < zs) | L 2,7997 m; zv −0,67578 m; mp 10,845 kg/s; ΔT 80,679 K (cảnh báo); Av cần 3,4846 m² |
| Ws = 15 m, Ai = 300, T0 = 313,6 K | kdh = (4·15/3)^(2/3) = 7,3681; mp 622,99 kg/s; ΔT 75,844 K (cảnh báo); M 1,2580; Av cần 255,16 m²; v 1,8449 m/s |
| Af = 5, q″ = 500, Ws = 5, T0 = 313,6 K (L < zs) | kdh = (4·5/3)^(2/3) = 3,5422; mp 38,417 kg/s; Av cần 25,505 m² |
| Ai = 12, T0 = 313,6 K | x 1,2884: cửa bù khí quá nhỏ; v 6,2598 m/s > 6 m/s |

**Bảng D.8 của NFPA 204-2021** (trang PDF 125, 9 ca: 34,4 tới 100 MW, d 1,8 tới 6,1 m): ΔT, mp, Av cần lệch dưới 1 %, M lệch dưới 0,01 so với số in trong tiêu chuẩn.

**Q2yc theo phụ lục H, tính tay:**
- Phòng 100 m², vật cháy rắn, Y = 2,5 m: `Pf = 0,38·√100 = 3,8`, lấy 4 m; `G = 678,8·4·2,5^1,5 = 10.732,8 kg/h`; `L = G·9,81/5 = 21.058 m³/h`.
- Như trên, có sprinkler: Pf = 12 m, `L = 63.173 m³/h`, nhân Ks = 1,2 ra `75.807,6 m³/h`.
- Hành lang nhà công cộng, B = 1,2 m (n = 0,80), cao cửa 2,1 m, từ 25 người: `G = 4300·1,2·0,8·2,1^1,5 = 12.562,3 kg/h`; `L = G·9,81/6 = 20.539 m³/h`.

## 8. Giới hạn, giả thiết
- **Điều kiện đi kèm, plugin không kiểm:** cửa kể trong tính toán phải luôn mở, hoặc tự mở khi có cháy và mở được từ xa `[C1]`.
- **Chưa xét:** gió; cửa nằm phía đón gió; sprinkler làm nguội khói. QCVN 06 D.8 đòi điều kiện bất lợi nhất về cả gió và vị trí cửa `[C1]`: phải tự đánh giá thêm.
- Khói một nhiệt độ T1 suốt chiều cao; hai cửa là hai lỗ gọn ở hai cao độ. Cửa bị mặt phẳng cân bằng cắt ngang thì có dòng hai chiều, công thức kém tin (có cảnh báo).
- Khói cắt ngang cửa thoát (Y hoặc zs cao hơn mép dưới cửa): công thức tính theo tâm cửa cho lưu lượng cao hơn thật, tối đa khoảng 15 %.
  Gọi c là tỉ số khoảng từ đáy khói tới tâm cửa trên nửa chiều cao cửa, tỉ số hai lưu lượng là `2√c / (⅔·(c + 1)^1,5)`, lớn nhất ở c = 0,5.
- Lưới, bảng dòng 1 tới 22 giữ giả thiết của Excel: khói đầy từ z1 lên z2. Chỉ dòng 23 tính theo đáy lớp khói Y.
- k = 0,85 là quy ước, chưa có tiêu chuẩn. Có số của hãng cửa thì thay.
- Cdi, Cdv: lấy số của hãng cửa; không có thì theo Bảng 9.2.4.2 `[C9]`: 0,55 cho lá sách cánh 90° so với luồng khí; 0,35 cho cửa lật mở từ 30°; 0,25 cho lá sách cố định 45°. Cửa lật mở từ 55° và cửa rơi thoáng hẳn: bản tiếng Việt để trống số, hiểu là chung ô 0,55 với dòng lá sách 90° ở trên; mục A.9.2.4.2 (trang PDF 56) nói 0,6 là hợp lý cho cửa mở từ 45°.
- Q1yc theo 85 %, mức thấp của khoảng 85 % đến 95 %, vốn viết cho không gian có thể tích lớn `[C10]`.
- Đám cháy thiết kế (Af, q″) do người dùng chọn; plugin không có bảng tra.
- **NFPA 204, plugin chưa kiểm, phải kiểm riêng** (thuyết minh cũng in):
  - Rèm chặn khói hoặc tường bao phải hạ tới đáy lớp khói zs hoặc thấp hơn (mục 9.2.2.2), sâu ít nhất 20 % Hv (mục 7.3.1). Khu vực giữa các rèm dài và rộng không quá 8Hv (mục 7.4.1). Rèm sâu dưới 30 % Hv thì các rèm cách nhau ít nhất 1Hv (mục 7.4.2).
  - Mỗi khu vực giữa các rèm, tường bao một tờ tính, chỉ đếm cửa thoát trong khu vực đó (mục 9.1.4, 9.2.5.1).
  - Lối đi quanh khối hàng cháy rộng ít nhất 0,042·√Q (m, Q: kW; số mẫu 15,43 m) thì lửa mới không lan sang khối bên (mục 8.2.3). Hẹp hơn thì Af phải gồm cả khối bên cạnh, Ws (nếu có gõ) đo lại theo cả cụm.
  - Không khí vào tới cột khói không quá 1 m/s (mục 6.6.3). Đường dẫn khí từ cửa bù khí tới khu vực đó có diện tích ít nhất 3 lần cửa (mục 6.7). Phải xét lúc phát hiện cháy và mở cửa (mục 9.2.5.4).
- **NFPA 204, đám cháy dài, hẹp (dãy kệ):** chỉ nhân khói khi có gõ Ws. Cháy dãy kệ dài mà để trống Ws, trong khi zs < 4Ws, thì mp và Av cần bị thiếu. Tiêu chuẩn không cho tỉ lệ dài / rộng để phân biệt gọn với dài, hẹp: người thiết kế tự xét. Mốc tham khảo: ví dụ D.6 của tiêu chuẩn (trang PDF 122), hai giá quay mặt vào nhau thành cụm 9,75 × 4,8 m, vẫn tính như đám cháy gọn, không nhân. Ngược lại, gõ Ws cho đám cháy gọn thì nhiệt độ khói ra thấp hơn thật, dòng 17 (T ≤ 600 °C) có thể đạt oan.
- Chân đám cháy lấy ở mặt sàn. Hàng kê cao h0 thì khói ít hơn nhưng nóng hơn, Qmax cũng nhỏ hơn: tính thêm một lần với H − h0, zs − h0, chỉ đọc dòng 5 (Qmax) và dòng 17 (T). Các dòng khác lấy theo lần tính từ sàn; có gõ Ws thì lấy số bất lợi hơn của hai lần tính, vì khi q″ thấp (khoảng 500 kW/m² trở xuống) lần tính từ mặt hàng có thể ra nhiều khói hơn.
- Qmax: phần bắt buộc (mục 1.3.5) ghi 12.000, ví dụ ở phụ lục D.7 dùng 23.200; plugin lấy 12.000.
- Mục 5.4.1.2 (cửa dài hơn 2 lần rộng: rộng ≤ d) tự thoả khi một cửa ≤ 2d², nên chỉ kiểm một điều kiện.

## 9. Căn cứ (trích nguyên văn)
`[D:n]` = `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md`, dòng n. `[H:n]` = `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md`, dòng n.

- `[C1]` QCVN 06:2022/BXD (Sửa đổi 1:2023), D.1.2 — "phải bảo đảm điều kiện biên dưới của lớp khói không thấp hơn 2 m (hoặc lấy theo giá trị quy định trong tài liệu chuẩn áp dụng)" — nguồn: `[D:21]`. D.8 — "Có tính toán thoát khói phù hợp với tiêu chuẩn áp dụng, với các điều kiện bất lợi nhất đối với thoát khói (về nhiệt độ không khí bên ngoài, vận tốc gió bên ngoài, vị trí đám cháy, vị trí và tình trạng mở của các ô cửa và các yếu tố khác)." — nguồn: `[D:129]`; "Các ô cửa, cửa trời được kể đến trong tính toán thoát khói phải luôn mở, hoặc tự động mở khi có cháy và phải đảm bảo có thể điều khiển mở từ xa bởi con người." — nguồn: `[D:129]`.
- `[C2]` TCVN 5687:2024, H.3 — "γ = 6 N/m3, t = 300 °C – khi vật cháy ở dạng sợi và khói được thải từ hành lang hay từ sảnh."; "γ = 5 N/m3, t = 450 °C – khi chất cháy ở dạng vật thể rắn;"; "γv = 4 N/m3, t = 600 °C – khi chất cháy là dạng khí hay lỏng;" — nguồn: `[H:102]` tới `[H:105]`.
- `[C3]` QCVN 02:2022/BXD, Bảng A.5 "Nhiệt độ không khí cao nhất tuyệt đối tháng và năm (oC)" — "136.Đồng Phú (Đồng Xoài) 37,7 38,2 40,6 40,1 40,0 36,5 35,5 35,1 35,5 35,7 35,0 36,2 40,6" (tháng 1 tới 12, năm) — nguồn: trang PDF 131.
- `[C4]` ASHRAE Handbook Fundamentals 2021 (SI), chương 16, công thức (38), dòng khí một chiều qua cửa — "A discharge coefficient of CD = 0.65 should then be used." — nguồn: trang PDF 434.
- `[C5]` ASHRAE Handbook Fundamentals 2021 (SI), chương 16, công thức (24): Δp = (ρo − ρi)·g·(H_NPL − H) — "HNPL = height of neutral pressure level above reference plane" — nguồn: trang PDF 427.
- `[C6]` QCVN 06, D.14.5 a) — "Tổng diện tích thông khí của các lỗ mở (phần ô cửa, cửa sổ, khe hở nằm dưới biên dưới của tầng khói) phải được xác định phù hợp với D.4 và đáp ứng yêu cầu vận tốc dòng không khí đi qua các lỗ cửa không vượt quá 6 m/s (không yêu cầu vận tốc này đối với các lỗ mở để bù không khí mà con người không thoát nạn qua đó)" — nguồn: `[D:269]`.
- `[C7]` TCVN 5687:2024 phụ lục H (tham khảo), H.1 và H.2 — "(H.2) nhà công cộng: G1 = 4300·B·n·H^1,5·Kd"; "(H.3) gian phòng: G = 678,8·Pf·Y^1,5·Ks" — nguồn: `[H:178]`, `[H:179]`. Trích đủ ở nút ? của phép tính 13.
- `[C8]` TCVN 5687:2024, H.2 — "Ks là hệ số, lấy bằng 1,0; đối với hệ thống thải khói bằng hút tự nhiên kết hợp với chữa cháy bằng hệ phun nước sprinkler lấy bằng 1,2" — nguồn: `[H:181]`.
- `[C9]` NFPA 204-2021, bản tiếng Việt người dùng giao (file PDF không để trong repo; công thức viết lại một dòng). Phạm vi và cửa: mục 1.1.1 — "tòa nhà một tầng, không có hệ thống phun nước" — trang PDF 10; mục 1.3.4 — "sẽ không áp dụng trong khoảng thời gian mà nhiệt độ lớp khói vượt quá 600°C", mục 1.3.5 — "Qfeasible = 12,000(zs)^(5/2)" — trang PDF 11; mục 5.4.1.1 — "Diện tích của một lỗ thông không được vượt quá 2d²", mục 5.4.2 — "không được vượt quá 4H", mục 5.4.3 — "không vượt quá 2.8H" — trang PDF 21; mục 3.3.6, Hình 5.4.2(b): đo H và độ dày lớp khói — trang PDF 17, 22.
- `[C9]` Đám cháy, cột khói: mục 8.2.4 (D), 8.2.5 (Q) — trang PDF 26; Bảng E.5.2(b) (q″) — trang PDF 146; mục 9.2.3.1 — "L = −1.02D + 0.235Q^(2/5)", mục 9.2.3.2 — "zo = 0.083Q^(2/5) − 1.02D", mục 9.2.3.4 (đám cháy dài, hẹp) — "chỉ được áp dụng nếu chiều cao của biên lớp khói phía trên nền của đám cháy (zs) lớn hơn hoặc bằng bốn lần kích thước ngang lớn nhất của đám cháy, Ws", mục 9.2.3.5 — "phải được tăng thêm bội số [4Ws/(zs)]^(2/3)", mục 9.2.3.6 — "mp = [0.071Qc^(1/3)(zs − zo)^(5/3)][1 + 0.027Qc^(2/3)(zs − zo)^(−5/3)]" và "Qc = tốc độ tỏa nhiệt đối lưu = 0.7Q (kW)" — trang PDF 30; mục 9.2.3.7 — "mp = (0.0056Qc)·zs/L" — trang PDF 31.
- `[C9]` Phạm vi, rèm, lối đi, đường khí: mục A.1.1.1 — "có thể được áp dụng cho tầng trên cùng của tòa nhà nhiều tầng" — trang PDF 44; mục 6.6.3 — "Vận tốc không khí tại cột khói không được vượt quá 1 m/sec", mục 6.7 — "phải có kích cỡ ít nhất là gấp ba lần khe hở lỗ khí vào" — trang PDF 24; mục 7.3.1 — "tối thiểu bằng 20% chiều cao trần", mục 7.4.1 — "không được vượt quá tám lần chiều cao trần", mục 7.4.2 — "thấp hơn 30% chiều cao trần, khoảng cách giữa các rèm kéo phải không được thấp hơn một lần chiều cao trần" — trang PDF 25; mục 8.2.3 — "Wmin = 0.042Qmax^(1/2)" — trang PDF 26; mục 9.1.4 — "thiết kế riêng cho nguy cơ của từng khu vực có rèm che", mục 9.2.2.2 — "Biên lớp khói phải ngang hoặc phía trên đáy của rèm che" — trang PDF 29; mục 9.2.5.1 — "tổng diện tích tối thiểu của tất cả lỗ thông trong một khu vực có rèm che" — trang PDF 32.
- `[C9]` Dòng qua cửa: mục 9.2.4.1 — "mv = Cd,v·Av/√(1 + (Cd,v²Av²/(Cd,i²Ai²))·(To/T)) · √(2ρo²gd) · √(To(T − To)/T²)" — trang PDF 31; Bảng 9.2.4.2 (Cdv, Cdi), mục 9.2.4.3 — "T = To + KQc/(cp·mp)", mục 9.2.4.4 — "Giá trị của K dùng trong Phương trình 9.2.4.3 phải bằng 0.5" — trang PDF 32; cp = 1,00 kJ/(kg·K) ở mục D.6 — trang PDF 122; mục 9.2.5.3 (khói ra bằng khói vào) — trang PDF 33; mục A.10.1.1 — "độ chênh nhiệt độ thấp hơn 110°C (230°F), dòng qua lỗ thông có thể bị giảm đi đáng kể" — trang PDF 58, cùng ý ở mục A.4.4.3 — trang PDF 47.
- `[C10]` TCVN 5687:2024, G.7.1 (cho không gian có thể tích lớn) — "Khuyến nghị rằng không khí cấp bù được thiết kế ở mức 85 % đến 95 % lượng khói thải, không bao gồm rò rỉ qua các đường dẫn nhỏ" — nguồn: `07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md`, dòng 127 (tiêu chuẩn, trang in 71).
- `[C11]` QCVN 06, D.2 CHÚ THÍCH 4 — "Để thông gió tự nhiên khi có cháy cho các gian phòng hoặc hành lang, cũng có thể bố trí (phân bố tương đối đều) các ô cửa mở trên kết cấu bao che ngoài của gian phòng, hành lang ở độ cao không nhỏ hơn 2,2 m từ mặt sàn đến mép dưới của ô cửa và với tổng diện tích hữu hiệu không nhỏ hơn 2,5 % diện tích sàn của gian phòng, hành lang." — nguồn: `[D:83]`.

## 10. Đối chiếu Excel tham khảo
Hai file: "hút khói tự nhiên 2025 vip pro" (A) và "Bảng Tính Thoát Khói Tự Nhiên NFPA 204" (B). Cùng số vào mà khác kết quả là vì các chỗ dưới.

Excel mẫu của cách B là nhà có sprinkler (Ks = 1,2), nên ngoài phạm vi chương 9 (mục 1.1.1). Nhà như vậy dùng cách A với Q2yc theo H.2 và Ks `[C8]`, hoặc phân tích riêng theo chương 11 của NFPA 204. Số cách B dưới đây chỉ để đối chiếu công thức.

| Cách | Excel | Plugin | Vì sao | Số mẫu, Excel → plugin |
|---|---|---|---|---|
| A | H1 = H/(1 + (A1/A2)²) | nhân thêm ρ0/ρ1 | khối lượng vào bằng khối lượng ra; thể tích thì không bằng, vì khói nhẹ hơn | H1 3,72 → 3,30 m; z0 4,22 → 3,80 m |
| A | V2 chia cho ρ0 | chia cho ρ1 | khí qua cửa thoát là khói | V2 2,46 → 4,23 m/s |
| A | Q = A·V | Q = Cd·A·V | dòng qua cửa bị thắt; gõ Cd = 1 thì bỏ hệ số | Q1tt 4,89 → 2,99; Q2tt 4,89 → 5,46 m³/s |
| A | Q1yc = 85 % THỂ TÍCH khói nóng | 85 % LƯỢNG khói, đổi ra không khí ngoài | G.7.1 nói lượng khói thải | Q1yc 0,71 → 0,39 m³/s |
| A | chỉ tính lúc khói đầy từ z1 lên z2 | thêm dòng 23: lúc đáy khói ở Y | D.8 đòi giữ đáy lớp khói, khi đó khói chỉ đẩy trên đoạn z2 − Y | Q2 4,89 → 4,04 m³/s |
| A | so V1 với 6 m/s | so Cd·V1 = Q1tt/A1 | D.14.5 a nói vận tốc đi qua lỗ cửa: vận tốc trung bình, như cách B | 5,75 → 3,52 m/s |
| A | "Đảm bảo 4.22m > 2m" gõ sẵn chữ | so bằng số đang tính | đổi số vào thì câu cũ sai | — |
| B | Ava lấy lưu lượng THỂ TÍCH 201,6 m³/s | lấy khối lượng 84,6 kg/s | công thức có ρ0², cần kg/s | Ava 28,4 → 11,5 m² (T0 = 283 K) |
| B | M không bình phương tỉ số diện tích, cửa bù lấy cố định 1,5 | M = 1/√(1 − x) với Ai thật | giải đúng phương trình dòng qua hai cửa nối tiếp | Av cần 183 → 22,7 m² (T0 = 283 K) |
| B | ΔT > 383 | ΔT ≥ 110 K, chỉ cảnh báo | 383 K là 110 °C cộng 273, nhưng ΔT là hiệu | — |
| B | T0 = 10 °C, ρ0 = 1,2 | T0 cao nhất ở địa phương, ρ0 theo T0 | D.8: điều kiện bất lợi nhất; trời nóng thì khói thoát yếu | đã sửa Ava, M: Av cần 23,8 → 25,5 m² |
| B | d đo tới nóc | đo tới tâm cửa thoát khói | Hình 5.4.2(b) đo tới tâm cửa; cửa thấp hơn nóc thì lực đẩy ít hơn | d 8 → 7,4 m; đã sửa Ava, M, T0: Av cần 25,5 → 26,8 m² |
| B | diện tích có = 2d² mỗi cửa | rộng × dài; kiểm riêng một cửa ≤ 2d² | 2d² là mức tối đa của một cửa (mục 5.4.1.1), không phải diện tích cửa | một cửa 126 m² > 109,5 m²: KHÔNG ĐẠT |
| B | không xét giới hạn áp dụng | kiểm T ≤ 600 °C, Q ≤ Qmax | mục 1.3.4, 1.3.5 | 599 °C; 135.000 ≤ 187.061 kW: đạt |
| B | không xét đám cháy dài, hẹp | ô Ws, nhân mp với kdh | mục 9.2.3.5 | để trống Ws: không đổi |
| B | nhãn 2,8Hv in ra 4Hv; π = 3,14 | in đúng 2,8Hv; dùng π | — | — |
| B | bù khí 85 % của lưu lượng tính theo TCVN 5687 | bù khí bằng khối lượng khói thoát ra | cùng một mô hình; kiểm v ≤ 6 m/s | v 1,34 → 2,50 m/s |
