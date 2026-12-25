# 15 — Thông gió (thoát khói) tự nhiên: bằng áp suất và NFPA 204

File này là nội dung nút **?** của hạng mục 15 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `15_THONG_GIO_TU_NHIEN/cad/*.cs` và nguồn ca thử
`04_KIEM_THU_TINH/Thu15_ThongGio.cs` (mục 7). Trị số: `03_DU_LIEU_TINH/thong_gio.json` (mỗi khoá có `nguon`, `nguyen_van`). `[Cx]` = căn cứ mục 9.

**Các trị số NFPA 204 lấy theo bảng tính người dùng giao, chưa đối chiếu nguyên văn tiêu chuẩn.**

---

## 1. Dùng khi nào
- Nhà một tầng, tầng trên cùng của nhà nhiều tầng (hoặc nhà nhiều tầng khi tính toán cho phép) muốn dùng thoát khói tự nhiên thay cho quạt: QCVN 06 D.8 đòi **có tính toán thoát khói** với điều kiện bất lợi nhất `[C1]`.
- **Bằng áp suất:** phòng, hành lang, sảnh có cửa bù khí ở thấp và cửa thoát khói ở cao trên tường. Tìm mặt phẳng cân bằng áp suất, vận tốc, lưu lượng qua hai cửa.
- **NFPA 204:** nhà xưởng, kho có cửa thoát khói trên mái, đám cháy thiết kế biết trước nhiệt lượng. Tìm diện tích cửa mái cần.
- Hai cách độc lập, mỗi cách một tờ tính, không dùng chung ô.

## 2. Cách dùng trong AutoCAD
1. Gõ `PCCC_TINHTOAN` → **15 · Thông gió tự nhiên**, chọn thẻ **Bằng áp suất** hoặc **NFPA 204**.
2. **Chọn vùng** (`PCCC_TT_THONGGIO`): bấm trong phòng hoặc chọn polyline kín; plugin điền tên khu vực và diện tích sàn cho thẻ đang mở, ô khác giữ nguyên. Chọn vùng ở bản vẽ khác thì mọi ô về mặc định, có báo.
3. Sửa ô nền vàng, kết quả tính lại ngay. Ô trống trở về mặc định. Ô sai nền đỏ kèm lý do, khi đó ô tính in "–".
   Kích thước cửa gõ trong MỘT ô, theo mét: `2x1,3x1,8` là 2 cửa rộng 1,3 cao 1,8; `1,3x1,8` là một cửa.
4. **Số mẫu:** kích thước, cao độ, diện tích, lưu lượng, đám cháy mặc định là số của file Excel mẫu, KHÔNG phải trị số tiêu chuẩn. Ô nào chưa sửa thì ghi "số mẫu, sửa theo công trình"; dòng KẾT LUẬN đếm số ô còn lại, đầu thuyết minh kể tên.
   Số mẫu trùng số thật thì gõ lại đúng số đó.
5. **Vẽ bảng** (`PCCC_TT_THONGGIO_BANG`: bảng và hình mặt cắt lên bản vẽ) · **Thuyết minh** (HTML, in ra PDF).

## 3. Số liệu vào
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
| `TGA_Y` | Cao từ sàn tới mép dưới lớp khói | Y | m | nhập | 2,5 | `[C7]` |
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
| `TGB_QM` | Nhiệt giải phóng trên 1 m² sàn | q″ | kW/m² | nhập | 3.000 | số mẫu; `[C9]` Bảng E.5.2(b) |
| `TGB_ZS` | Chiều cao từ sàn tới đáy lớp khói | zs | m | nhập | 3 | số mẫu |
| `TGB_T0` | Nhiệt độ không khí ngoài công trình | T0 | °C | nhập | 40,6 | `[C3]` |
| `TGB_CUA1` | Cửa bù khí: số lượng × rộng × cao, tính từ sàn | — | m | nhập | 3 × 4 × 2,5 | số mẫu |
| `TGB_CDI` | Hệ số lưu lượng cửa bù khí | Cdi | — | nhập | 0,55 | quy ước: bằng Cdv |
| `TGB_THOAT` | Người thoát nạn qua cửa bù khí | — | — | chọn | Có | `[C6]` |
| `TGB_CDV` | Hệ số lưu lượng cửa thoát khói | Cdv | — | nhập, hãng cửa | 0,55 | `[C9]` |
| `TGB_CUA2` | Cửa thoát khói trên mái: số lượng × rộng × dài | — | m | nhập | 2 × 3 × 42 | số mẫu |
| `TGB_HV` | Từ tâm cửa thoát khói lên nóc | hv | m | nhập | 0,6 | số mẫu |
| `TGB_KC` | Khoảng cách tâm hai cửa thoát khói | S | m | nhập | 32 | số mẫu |
| `TGB_R` | Từ tường xa nhất tới tâm cửa thoát khói | r | m | nhập | 15 | số mẫu |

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
9. Thiếu Q2: `A2 cần = m·A1·√(ρ0 / (Cd²·A1²·2·ρ0·ρ1·(ρ0 − ρ1)·g·H − m²·ρ1))`, `m = Q2yc·ρ1`. Mẫu số không dương: tăng cửa thoát khói bao nhiêu cũng không đủ, phải tăng cửa bù khí hoặc H.

### B. NFPA 204 `[C9]`
1. `Q = Af·q″`, `D = √(4·Af/π)`, `Qc = 0,7·Q`, `d = H − zs`.
2. `L = 0,235·Q^0,4 − 1,02·D` (cao ngọn lửa), `zv = 0,083·Q^0,4 − 1,02·D` (gốc ảo của cột khói).
3. Khói vào lớp khói: L ≥ zs thì `mp = 0,0056·Qc·zs/L`; L < zs thì `mp = 0,071·Qc^(1/3)·(zs − zv)^(5/3)·[1 + 0,027·Qc^(2/3)·(zs − zv)^(−5/3)]`.
4. `T = T0 + K·Qc/(cp·mp)`, K = 0,5, cp = 1 kJ/(kg·K); `ΔT = T − T0`.
5. `Ava = mp / √(2·ρ0²·g·d·T0·ΔT/T²)`: diện tích khí động cần, khi cửa bù khí rất lớn.
6. `x = (Ava/(Cdi·Ai))²·T0/T`, `M = 1/√(1 − x)`, `Av cần = M·Ava/Cdv`. Ai chỉ tính phần cửa nằm dưới đáy lớp khói `[C6]`. x ≥ 1: cửa bù khí quá nhỏ.
7. `v = mp/(ρ0·Ai)`: không khí vào bằng khối lượng khói ra. `Av có = n·min(rộng·dài, 2d²)`. `Hv = H − hv`.

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Cách | Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|---|
| A | Diện tích cửa thoát khói | A2 ≥ 2,5 % F | KHÔNG ĐẠT | `[C11]` |
| A | Mép dưới cửa thoát khói | z2 − cao/2 ≥ 2,2 m | KHÔNG ĐẠT | `[C11]` |
| A | Mặt phẳng cân bằng | z0 ≥ 2 m | KHÔNG ĐẠT | `[C1]` |
| A | Dòng một chiều | mép trên cửa bù khí ≤ z0 ≤ mép dưới cửa thoát khói | CẢNH BÁO: khí đi hai chiều, số tính kém tin | `[C4]` |
| A | Vận tốc qua cửa bù khí | V1 ≤ 6 m/s, chỉ khi có người thoát nạn qua cửa | KHÔNG ĐẠT | `[C6]` |
| A | Lưu lượng | Q1tt ≥ Q1yc; Q2tt ≥ Q2yc | KHÔNG ĐẠT, nêu A2 cần | `[C10]` `[C7]` |
| A | Phép kiểm của phụ lục H | 2 m ≤ Y ≤ 4 m; F ≤ 3.000 m²; B trong Bảng H.1 | như phép tính 13, in ở dòng 18 | `[C1]` `[C7]` |
| A | Nhiệt độ khói khi tính Q2yc theo phụ lục H | T1 ≤ nhiệt độ của H.3 (phòng: theo vật cháy; hành lang, sảnh: 300 °C) | CẢNH BÁO: khói nóng hơn thì nở nhiều hơn, Q2yc tính theo H.3 bị thiếu | `[C2]` |
| B | Đáy lớp khói | zs ≥ 2 m | KHÔNG ĐẠT | `[C1]` |
| B | Chênh nhiệt độ | ΔT ≥ 110 K | CẢNH BÁO: khói nguội, khó tự thoát | `[C9]` |
| B | Vận tốc qua cửa bù khí | v ≤ 6 m/s, chỉ khi có người thoát nạn qua cửa | KHÔNG ĐẠT | `[C6]` |
| B | Cửa bù khí đủ lớn | x < 1 | KHÔNG ĐẠT: tăng cửa thoát khói cũng không đủ | `[C9]` |
| B | Diện tích cửa thoát khói | Av có ≥ Av cần | KHÔNG ĐẠT | `[C9]` |
| B | Bố trí | S ≤ 4Hv (từ hai cửa); r ≤ 2,8Hv | KHÔNG ĐẠT | `[C9]` |

Ô sai (không tính): ô không phải một số, ngoài miền; T1 ≤ T0; mép dưới cửa bù khí nằm dưới sàn; Af > F; zs ≥ H; hv ≥ d.

## 6. Cách đọc kết quả
- Cột Ghi chú: chữ thường là công thức, căn cứ (dòng không đạt thì là cách sửa); câu đậm là phép kiểm, in cả hai con số. Rê chuột xem công thức, thay số, căn cứ đủ. Hai số sát nhau thì in thêm số lẻ để thấy số nào lớn hơn.
- **z0 không phải là biên dưới lớp khói.** Đó là nơi áp suất trong bằng ngoài. Biên dưới lớp khói ở cách A là ô Y khi tính Q2yc cho phòng, ở cách B là zs.
- Q2 thiếu: tăng cửa thoát khói tới A2 nêu ở cột Ghi chú; hoặc tăng cửa bù khí; hoặc đặt hai cửa xa nhau hơn (H lớn hơn).
- V1 quá 6 m/s: tăng cửa bù khí. Tăng cửa thoát khói làm V1 tăng thêm.
- z0 quá thấp: cửa bù khí lớn hơn nhiều so với cửa thoát khói; tăng cửa thoát khói thì z0 lên.
- Cách B, "cửa bù khí quá nhỏ": tăng số hoặc bề rộng cửa bù khí. Tăng chiều cao cửa quá zs không có tác dụng.
- CẢNH BÁO vẫn là đạt nhưng phải xem lại; KHÔNG ĐẠT ở một dòng thì cả tờ KHÔNG ĐẠT.

## 7. Ví dụ tính tay (dùng làm ca thử)
**A, số mẫu:** A1 = 1·1·1·0,85 = 0,85 m²; A2 = 1·1,3·1,8·0,85 = 1,989 m²; H = 4,4 m; z1 = 0,5 m; T1 = 573 K; T0 = 313,6 K; Cd = 0,65.
- `ρ0 = 101325/(287,05·313,6) = 1,1256`; `ρ1 = 101325/(287,05·573) = 0,61603 kg/m³`
- `H1 = 4,4/(1 + (1,1256/0,61603)·(0,85/1,989)²) = 3,2991 m`; `z0 = 3,7991 m ≥ 2 m`: ĐẠT
- `P1 = (1,1256 − 0,61603)·9,81·3,2991 = 16,492 Pa`; `P2 = −5,5031 Pa`
- `V1 = √(2·16,492/1,1256) = 5,4132 m/s ≤ 6 m/s`: ĐẠT; `V2 = √(2·5,5031/0,61603) = 4,2269 m/s`
- `Q1tt = 0,65·0,85·5,4132 = 2,9908 m³/s`; `Q2tt = 0,65·1,989·4,2269 = 5,4647 m³/s`; `m = 3,3664 kg/s` ở cả hai cửa
- `Q2yc = 3000/3600 = 0,8333 m³/s`; `Q1yc = 0,85·0,8333·0,61603/1,1256 = 0,3877 m³/s`: ĐẠT

**B:** Af = 45 m²; q″ = 3.000 kW/m²; H = 11 m; zs = 3 m; Cdv = Cdi = 0,55; Ai = 30 m².
| Ca | Kết quả |
|---|---|
| T0 = 283 K | mp 84,553 kg/s; T 841,82 K; Ava 11,454 m²; M 1,0924; Av cần 22,749 m²; v 2,2596 m/s |
| T0 = 313,6 K (số mẫu) | T 872,42 K; Ava 12,495 m²; M 1,1224; Av cần 25,499 m²; v 2,5039 m/s |
| Af = 5, q″ = 500, T0 = 313,6 K (L < zs) | L 2,7997 m; zv −0,67578 m; mp 10,845 kg/s; ΔT 80,679 K (cảnh báo); Av cần 3,4846 m² |
| Ai = 12, T0 = 313,6 K | x 1,2884: cửa bù khí quá nhỏ; v 6,2598 m/s > 6 m/s |

**Q2yc theo phụ lục H, tính tay:**
- Phòng 100 m², vật cháy rắn, Y = 2,5 m: `Pf = 0,38·√100 = 3,8`, lấy 4 m; `G = 678,8·4·2,5^1,5 = 10.732,8 kg/h`; `L = G·9,81/5 = 21.058 m³/h`.
- Như trên, có sprinkler: Pf = 12 m, `L = 63.173 m³/h`, nhân Ks = 1,2 ra `75.807,6 m³/h`.
- Hành lang nhà công cộng, B = 1,2 m (n = 0,80), cao cửa 2,1 m, từ 25 người: `G = 4300·1,2·0,8·2,1^1,5 = 12.562,3 kg/h`; `L = G·9,81/6 = 20.539 m³/h`.

## 8. Giới hạn, giả thiết
- **Chưa xét:** gió; cửa nằm phía đón gió; sprinkler làm nguội khói. QCVN 06 D.8 đòi điều kiện bất lợi nhất về cả gió và vị trí cửa `[C1]`: phải tự đánh giá thêm.
- Khói một nhiệt độ T1 suốt chiều cao; hai cửa là hai lỗ gọn ở hai cao độ. Cửa bị mặt phẳng cân bằng cắt ngang thì có dòng hai chiều, công thức kém tin (có cảnh báo).
- k = 0,85, Cdi = 0,55 là quy ước, chưa có tiêu chuẩn. Có số của hãng cửa thì thay.
- Q1yc theo 85 %, mức thấp của khoảng 85 % đến 95 %, vốn viết cho không gian có thể tích lớn `[C10]`.
- Đám cháy thiết kế (Af, q″) do người dùng chọn; plugin không có bảng tra.
- NFPA 204: chưa có nguyên văn trong kho, xem câu ở đầu file.

## 9. Căn cứ (trích nguyên văn)
`[D:n]` = `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md`, dòng n. `[H:n]` = `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md`, dòng n.

- `[C1]` QCVN 06:2022/BXD (Sửa đổi 1:2023), D.1.2 — "phải bảo đảm điều kiện biên dưới của lớp khói không thấp hơn 2 m (hoặc lấy theo giá trị quy định trong tài liệu chuẩn áp dụng)" — nguồn: `[D:21]`. D.8 — "Có tính toán thoát khói phù hợp với tiêu chuẩn áp dụng, với các điều kiện bất lợi nhất đối với thoát khói (về nhiệt độ không khí bên ngoài, vận tốc gió bên ngoài, vị trí đám cháy, vị trí và tình trạng mở của các ô cửa và các yếu tố khác)." — nguồn: `[D:129]`.
- `[C2]` TCVN 5687:2024, H.3 — "γ = 6 N/m3, t = 300 °C – khi vật cháy ở dạng sợi và khói được thải từ hành lang hay từ sảnh."; "γ = 5 N/m3, t = 450 °C – khi chất cháy ở dạng vật thể rắn;"; "γv = 4 N/m3, t = 600 °C – khi chất cháy là dạng khí hay lỏng;" — nguồn: `[H:102]` tới `[H:105]`.
- `[C3]` QCVN 02:2022/BXD, Bảng A.5 "Nhiệt độ không khí cao nhất tuyệt đối tháng và năm (oC)" — "136.Đồng Phú (Đồng Xoài) 37,7 38,2 40,6 40,1 40,0 36,5 35,5 35,1 35,5 35,7 35,0 36,2 40,6" (tháng 1 tới 12, năm) — nguồn: trang PDF 131.
- `[C4]` ASHRAE Handbook Fundamentals 2021 (SI), chương 16, công thức (38), dòng khí một chiều qua cửa — "A discharge coefficient of CD = 0.65 should then be used." — nguồn: trang PDF 434.
- `[C5]` ASHRAE Handbook Fundamentals 2021 (SI), chương 16, công thức (24): Δp = (ρo − ρi)·g·(H_NPL − H) — "HNPL = height of neutral pressure level above reference plane" — nguồn: trang PDF 427.
- `[C6]` QCVN 06, D.14.5 a) — "Tổng diện tích thông khí của các lỗ mở (phần ô cửa, cửa sổ, khe hở nằm dưới biên dưới của tầng khói) phải được xác định phù hợp với D.4 và đáp ứng yêu cầu vận tốc dòng không khí đi qua các lỗ cửa không vượt quá 6 m/s (không yêu cầu vận tốc này đối với các lỗ mở để bù không khí mà con người không thoát nạn qua đó)" — nguồn: `[D:269]`.
- `[C7]` TCVN 5687:2024 phụ lục H (tham khảo), H.1 và H.2 — "(H.2) nhà công cộng: G1 = 4300·B·n·H^1,5·Kd"; "(H.3) gian phòng: G = 678,8·Pf·Y^1,5·Ks" — nguồn: `[H:178]`, `[H:179]`. Trích đủ ở nút ? của phép tính 13.
- `[C8]` TCVN 5687:2024, H.2 — "Ks là hệ số, lấy bằng 1,0; đối với hệ thống thải khói bằng hút tự nhiên kết hợp với chữa cháy bằng hệ phun nước sprinkler lấy bằng 1,2" — nguồn: `[H:181]`.
- `[C9]` NFPA 204-2021, các mục 5.4.1.1, 5.4.2, 5.4.3, 8.2.4, 8.3.7, 9.2.3.1, 9.2.3.2, 9.2.3.6, 9.2.4.2 tới 9.2.4.4, A.4.4.3, A.10.1.1, D.7, E.5.2 — CHƯA CÓ NGUYÊN VĂN. Số mục và trị số ghi theo bảng tính Excel người dùng giao 25/12/2026.
- `[C10]` TCVN 5687:2024, G.7.1 (cho không gian có thể tích lớn) — "Khuyến nghị rằng không khí cấp bù được thiết kế ở mức 85 % đến 95 % lượng khói thải, không bao gồm rò rỉ qua các đường dẫn nhỏ" — nguồn: `07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md`, dòng 127 (tiêu chuẩn, trang in 71).
- `[C11]` QCVN 06, D.2 CHÚ THÍCH 4 — "Để thông gió tự nhiên khi có cháy cho các gian phòng hoặc hành lang, cũng có thể bố trí (phân bố tương đối đều) các ô cửa mở trên kết cấu bao che ngoài của gian phòng, hành lang ở độ cao không nhỏ hơn 2,2 m từ mặt sàn đến mép dưới của ô cửa và với tổng diện tích hữu hiệu không nhỏ hơn 2,5 % diện tích sàn của gian phòng, hành lang." — nguồn: `[D:83]`.

## 10. Đối chiếu Excel tham khảo
Hai file: "hút khói tự nhiên 2025 vip pro" (A) và "Bảng Tính Thoát Khói Tự Nhiên NFPA 204" (B). Cùng số vào mà khác kết quả là vì các chỗ dưới.
| Cách | Excel | Plugin | Vì sao | Số mẫu, Excel → plugin |
|---|---|---|---|---|
| A | H1 = H/(1 + (A1/A2)²) | nhân thêm ρ0/ρ1 | khối lượng vào bằng khối lượng ra; thể tích thì không bằng, vì khói nhẹ hơn | H1 3,72 → 3,30 m; z0 4,22 → 3,80 m |
| A | V2 chia cho ρ0 | chia cho ρ1 | khí qua cửa thoát là khói | V2 2,46 → 4,23 m/s |
| A | Q = A·V | Q = Cd·A·V | dòng qua cửa bị thắt; gõ Cd = 1 thì bỏ hệ số | Q1tt 4,89 → 2,99; Q2tt 4,89 → 5,46 m³/s |
| A | Q1yc = 85 % THỂ TÍCH khói nóng | 85 % LƯỢNG khói, đổi ra không khí ngoài | G.7.1 nói lượng khói thải | Q1yc 0,71 → 0,39 m³/s |
| A | "Đảm bảo 4.22m > 2m" gõ sẵn chữ | so bằng số đang tính | đổi số vào thì câu cũ sai | — |
| B | Ava lấy lưu lượng THỂ TÍCH 201,6 m³/s | lấy khối lượng 84,6 kg/s | công thức có ρ0², cần kg/s | Ava 28,4 → 11,5 m² (T0 = 283 K) |
| B | M không bình phương tỉ số diện tích, cửa bù lấy cố định 1,5 | M = 1/√(1 − x) với Ai thật | giải đúng phương trình dòng qua hai cửa nối tiếp | Av cần 183 → 22,7 m² (T0 = 283 K) |
| B | ΔT > 383 | ΔT ≥ 110 K, chỉ cảnh báo | 383 K là 110 °C cộng 273, nhưng ΔT là hiệu | — |
| B | T0 = 10 °C, ρ0 = 1,2 | T0 cao nhất ở địa phương, ρ0 theo T0 | D.8: điều kiện bất lợi nhất; trời nóng thì khói thoát yếu | Av cần 22,7 → 25,5 m² |
| B | diện tích có = 2d² mỗi cửa | min(rộng × dài, 2d²) | 2d² là mức tối đa được tính, không phải diện tích cửa | — |
| B | nhãn 2,8Hv in ra 4Hv; π = 3,14 | in đúng 2,8Hv; dùng π | — | — |
| B | bù khí 85 % của lưu lượng tính theo TCVN 5687 | bù khí bằng khối lượng khói thoát ra | cùng một mô hình; kiểm v ≤ 6 m/s | v 1,34 → 2,50 m/s |
