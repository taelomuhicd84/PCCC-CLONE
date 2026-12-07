# H — Nguồn chép TCVN 7336:2021 (phần thủy lực) và đối chiếu

Ngày: 2026-12-07. Việc R2. File tri thức kết quả: `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md` (≈ 71 kB, 161 điều/mục có số hiệu, 8 bảng).

## 1. Nguồn dùng

- PDF gốc: `C:\Users\HP\OneDrive\1_Claude\8_TAILIEUHOCTAP\03_Tieu chuan TCVN\Chua chay bang nuoc - sprinkler - hong nuoc\TCVN 7336_2021.pdf` — 44 trang, CÓ lớp chữ (không phải scan), dấu "REVIEWED" góc trang. Số trang in = số thứ tự trang PDF.
- Cách bóc: PyMuPDF `python -I`, script ở `%TEMP%\tl7336\` (ngoài repo): `boc.py` (chữ từng trang → `p001..p044.txt`), `lam.py` (cắt nguyên văn theo số hiệu điều, nối dòng), `mau.md` (khung + bảng, công thức gõ tay đối chiếu ảnh trang). Văn bản thường = chữ PDF nguyên văn do script chép, không gõ lại.
- Bảng và công thức: đối chiếu ảnh trang 10, 12, 13, 32, 33, 35 (Hình B.1 phóng 200 dpi), 36, 37, 38, 40, 41.
- Kho FP (đối chiếu, không chép): `vb:tcvn-7336-2021#Bảng 1`, `#Phụ lục B`, `#B.3.9`, `#3.9`, `#5.8.27` (official, verified) và ghi chú `mffd0450b5`, `m277cc20a4`, `m59775676a`, `m99e7176e1`, `m0b48fd9c3` — khớp PDF ở mọi số đã so.
- Bản PDF khác `D:\$.4. QC - TCVN\TCVN 7336_2021.pdf`: không mở (bản OneDrive đủ chữ).

## 2. Nguồn từng mục

| Mục trong file tri thức | Trang PDF | Cách lấy |
|---|---|---|
| 1 Phạm vi áp dụng (1.1–1.3) | 5 | script |
| 3 Thuật ngữ: 3.5–3.9, 3.11, 3.14–3.19, 3.25, 3.27, 3.32 | 5–9 | script |
| 4.1–4.4 | 10 | script |
| 5.1.1–5.1.16 + Bảng 1, 2, 3 và chú thích | 10–14 | điều + chú thích: script; bảng: gõ tay theo ảnh |
| 5.2.1–5.2.24 + Bảng 4 | 14–17 | script; Bảng 4 gõ tay |
| 5.3 (5.3.1.1–5.3.2.8) | 17–18 | script |
| 5.4.4; 5.5.1, 5.5.3, 5.5.5–5.5.7, 5.5.13, 5.5.26; 5.6.5 | 18–22 | script |
| 5.7.1–5.7.13; 5.8.1–5.8.2 | 23–25 | script |
| Phụ lục A (bảng 8 nhóm + 4 chú thích) | 32–33 | script (ô bảng nối `<br>`), kiểm đủ 10 mục nhóm 1, 13 dòng nhóm 2 |
| Phụ lục B (B.1.1–B.3.16, Hình B.1, Bảng B.1, B.2, B.3) | 34–42 | lời: script; công thức + bảng: gõ tay theo ảnh; Hình B.1: mô tả bằng chữ (ghi rõ không phải nguyên văn) |

## 3. Chỗ bản gốc có lỗi / mơ hồ (đã giữ nguyên văn, đánh [sic])

1. B.2.10.3 (tr. 38): vế thứ hai ghi `P1-2 = A·Q²2-a·L2-a/100` — tên vế trái đúng ra là P2-a.
2. B.2.10.10 (tr. 38): `L_a-` thiếu "b" (đúng ra L_a-b), ở cả hai vế.
3. B.2.10.9 / B.2.10.12: hàng I ký hiệu `BpI` rồi dùng `Bp1` (chỉ số "1" thay "I") — cùng một đại lượng.
4. B.3.11: vế thứ hai ký hiệu `∆i1` (đúng ra ∆Pi).
5. B.3.9: "van bảo động" (đúng ra van báo động; kho FP đã sửa thành "báo động").
6. B.3.12: tiêu đề ghi đơn vị `PCB2, m` nhưng B.3.9 dùng MPa; công thức dùng γ (kg/m³) và Q (m³/h) — đơn vị không tự nhất quán, cần hệ số đổi khi lập trình; B.3.13 (20 % tổn thất dọc đường) là cách gần đúng thay thế.
7. B.2.3 dẫn "(hình 1, phần A)" — đúng ra Hình B.1.
8. Bảng 1: cột "Thời gian phun tối thiểu" KHÔNG ghi đơn vị trong bản gốc; chú thích (2) và kho FP dùng "min".
9. B.2.6 ghi ống "làm bằng vật liệu carbonate" (nguyên văn, có lẽ dịch sai "carbon steel").
10. Bảng B.1 dùng DN 70 (tính toán 67 mm), Bảng B.2 và Bảng B.3 dùng DN 65 / DN 70 khác nhau (B.3 ghi DN 70) — khi tra A theo DN 65 phải quy ước dùng hàng DN 70 của B.1.
11. Bảng B.2 ống thép hàn điện có NHIỀU hàng cho cùng DN (DN 100: 4 hàng; 125: 3; 150: 3), hàng có dấu * là ống mạng ngoài nhà — lập trình phải chọn theo đường kính ngoài + chiều dày, không theo DN đơn thuần.
12. Không có chỗ nào phải ghi "CHƯA CÓ NGUYÊN VĂN": PDF đọc được toàn bộ phạm vi.

## 4. Đối chiếu nguồn phụ (không chép từ đây)

**`07_CAD/20_Tinh_PCCC/03_DU_LIEU_TINH/bang_7336_thuy_luc.json`** — Bảng 2, Bảng 3 (cường độ, lưu lượng, diện tích) và số K_T của các hàng nó chọn: KHỚP PDF. Sai khác:
- `bang_1["7"].t_nuoc = 60` — PDF Bảng 1 nhóm 7 ghi "(10-25)⁽²⁾" (chú thích (2): 25 min nhóm 7; 15 min hạng A, B, C1; 10 min hạng C2, C3). SAI.
- `bang_1[*].omega_max` (12 / 9 m²) — KHÔNG có trong TCVN 7336:2021 (Bảng 1 chỉ cho khoảng cách tối đa 4 / 3 m; B.3.2 dùng Ω = L²). Nguồn lạ (có thể từ bản 2003), không được dùng làm căn cứ.
- `bang_1` ghi 0 cho ô "-" và "Theo bảng 2" — mất phân biệt "không áp dụng" với "tra Bảng 2".
- `ong_thep_khi_nuoc` có DN 200/250/300 — PDF nhóm "Đường ống thép dẫn khí và nước" chỉ tới DN 150; ba hàng đó là ống thép hàn điện có dấu * (mạng ngoài nhà). `ong_thep_han_dien` chỉ giữ 1 hàng mỗi DN (DN 100 lấy 114×2,8; 125 lấy 140×3,2; 150 lấy 159×3,2), bỏ DN 350; trường `id` (đường kính trong) là số tự tính, không có trong 7336.
- Không có Bảng B.1 (sức cản A) dù `_nguon` ghi có.
- `bang_h7_dn50` THIẾU 3 hàng đầu lăng 19 mm ở chiều cao tia 6, 8, 10 m (3,4 / 4,1 / 4,6 L/s; 0,088–0,185 MPa) có trong QCVN 10 Bảng H.7 (đã soi ảnh scan tr. 56).

**`01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md`** (dòng 5, 32, 45, 49): công thức tóm tắt (q = 10K√P, ΔP = Q²L/(100K_T), Bp = Q²/Pa, Q' = Q√(Pa/P'a), vòng 50 %, P_B, 20 %, 10 m/s, 1 MPa, Q_H ≤ Q_C, Q = Q_CCTĐ + Q_TN) và 800 / 1200 đầu, 0,08–0,4 m, 0,07–0,15 m — KHỚP PDF. Riêng PB ghi gọn "ΣΔP + ΣPCB + PĐP + Z − PH" (gộp PDĐ1 + PDĐ2) — tương đương B.3.9.

**Kho FP**: các mục official đã xem khớp nguyên văn PDF; FP đã sửa "bảo động" → "báo động" ở B.3.9 và viết chỉ số dạng P_ĐĐ1.

## 5. Kiểm `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md` (không sửa file)

Soi ảnh scan `D:\$.4. QC - TCVN\TT 103 NGÀY 04.11.2025 BANH HÀNH QCVN 10.pdf` trang PDF 56–59 (tr. in 54–57):
- **Bảng H.5** (dòng 145–171): đủ 5 nhóm, 20 hàng số tia / lưu lượng, ghi chú 1), 2), CHÚ THÍCH 1, 2 — khớp ảnh tr. 54–55. Ghi chú 2) bản gốc là danh sách gạch đầu dòng, file gộp thành một đoạn (chữ giữ nguyên, phần cuối chưa soi từng chữ).
- **Bảng H.6** (dòng 173–184): đủ 10 hàng, 2 cột khối tích (≤ 150 / > 150 nghìn m³), giá trị "số tia × L/s" khớp ảnh tr. 56. Tiêu đề cột gốc ("Số tia phun chữa cháy và lưu lượng nước tối thiểu, L/s, đối với 1 tia phun, cho chữa cháy trong nhà đối với nhà sản xuất và nhà kho có chiều cao PCCC đến 50 m và theo khối tích, 1 000 m³") bị viết gọn vào ngoặc sau tên bảng — ý đủ, không đúng nguyên văn từng chữ.
- **Bảng H.7** (dòng 186–206): DN 50 7 hàng (6–18 m), DN 65 8 hàng (6–20 m), đủ 3 đường kính lăng 13/16/19 mm, áp suất với cuộn vòi 10/15/20 m — mọi số KHỚP ảnh tr. 56–57 (kể cả ô bất thường của bản gốc DN 65, 16 mm, 20 m: 0,412 / 0,424 / 0,418). Bảng được dựng lại thành cột "L/s | MPa (10/15/20 m)" thay cho bố cục gốc; chú thích (1) "DN – Viết tắt của Diameter Nominal – Đường kính trong danh nghĩa, đơn vị tính bằng milimét (mm)" bị viết gọn thành "(DN: đường kính danh nghĩa, tính bằng milimét.)".
- Các yêu cầu đi kèm có trong file: chiều cao tia đặc tối thiểu 6 / 8 / 16 m (dòng 215–218), CHÚ THÍCH 1 cuộn vòi 10, 15, 20 m, CHÚ THÍCH 2 DN 50 đến 4 L/s (dòng 219–220), H.2.9 thời gian 1 h / bằng thời gian chữa cháy tự động (dòng 222).
- Kết luận: đủ SỐ LIỆU nguyên văn để tính họng nước; nếu cần "nguyên văn tuyệt đối" thì chỉ phải chép lại tiêu đề cột H.6, bố cục H.7 và chú thích (1) H.7.
- Liên quan họng nước trong TCVN 7336 chỉ có: 5.2.23 (áp suất tại họng ≤ 0,4 MPa khi kết hợp), B.3.8 (Q = Q_CCTĐ + Q_TN), B.3.16 (thời gian họng = thời gian chữa cháy tự động) — đã chép.
