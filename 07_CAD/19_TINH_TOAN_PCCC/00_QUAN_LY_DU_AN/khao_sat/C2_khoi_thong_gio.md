# Khảo sát C2 — Tri thức + công thức nhóm CHỐNG KHÓI (hút khói, tăng áp, thoát khói tự nhiên)

Agent khảo sát, chỉ đọc. Ngày 2026-12-01. Phục vụ 3 thư mục phép tính đã lên kế hoạch: `13_HUT_KHOI_BU_KHI`, `14_TANG_AP`, `15_THONG_GIO_TU_NHIEN`
(`07_CAD/19_TINH_TOAN_PCCC/README.md`). Hàm quét vùng đã có: xem `00_QUAN_LY_DU_AN/khao_sat/B_api_quet_vung.md`.

## 0. Kết luận nhanh

1. **Repo chưa có công thức tính khói nào.** `01_TRI_THUC/06_CHONG_KHOI/hut-khoi-thong-tang.md` chỉ là bài học nhận diện (53 dòng).
   `02_DIEU_KHOAN/06_CHONG_KHOI/MOD_chong_khoi_PL_D.md` là bản **RÚT GỌN** Phụ lục D (dòng 2: "rút gọn"), không phải nguyên văn.
   Vì vậy mọi trị số ở dưới trích từ bản gốc trên máy người dùng (ổ D:) hoặc FP. Muốn đưa vào repo phải chép nguyên văn vào `01_TRI_THUC/06_CHONG_KHOI/`.
2. **Nguồn nguyên văn đã tìm được trên máy** (thư mục `D:\$.4. QC - TCVN\`, gọi tắt `[D]`):
   | Ký hiệu | File | Đọc được | Đã dùng |
   |---|---|---|---|
   | [T5687] | `[D]\TCVN 5687_2024- xuat ban lan 3 - hut khoi.pdf` (90 tr.) | lớp chữ HỎNG (font mã riêng, ra ký tự rác); phải đọc ảnh trang | Phụ lục H (tr. in 73–76), G.7 (tr. 71–72), đọc ảnh |
   | FP | `vb:tcvn-5687-2024#…` (verified) | có, nhưng đoạn dài bị cắt "…" | 6.8.6, 7.3, 7.5, 7.7, 7.8, 7.13, 7.14, H.1–H.3, Bảng H.1, Bảng G.1 |
   | [QC06] | `[D]\QCVN 06 SỬA ĐỔI BỔ SUNG 10.2023.pdf` (135 tr., có lớp chữ) | có | Phụ lục D tr. PDF 82–89; 3.4.8 tr. 34–35 |
   | [EN] | `[D]\excell\BS EN 12101-6_SMOKE & HEAT CONTROL SYSTEM.pdf` (EN 12101-6:2005) | có | 4.2–4.7, Điều 15, Phụ lục A |
   | [SP7] | `[D]\sp-7.13130.2013-2.pdf` (tiếng Nga) | có | 7.4, 7.8, 7.9, 7.15, 7.16, 8.5, 8.8 |
   | [QC13] | `[D]\qcvn-13-2018-bxd753.pdf` (gara) | có | 2.3.3.1–2.3.3.10 (tr. PDF 10–11) |
   | [ASH] | `[D]\2001 ASHRAE Fundamentals Handbook SI Edition.pdf` | có | Ch.34, tr. PDF 794–795: phương trình (19), (21), (23), (24) |
3. **CHƯA CÓ NGUYÊN VĂN**: NFPA 92, NFPA 204 (cả repo, FP, ổ D đều không có); "phương pháp tính khói Nga" (Методические рекомендации к СП 7.13130 / Р НП АВОК 5.5.1) — đây là gốc của công thức Phụ lục H TCVN 5687; QCVN 02:2022/BXD (nhiệt độ, gió tháng — đầu vào bắt buộc của H.5 và thoát khói tự nhiên).
4. **Mâu thuẫn cần người dùng chốt:** áp suất dư trên cửa lối ra thoát nạn đóng — QCVN 06 D.12 d) **≤ 50 Pa** ([QC06] tr. 88) ; TCVN 5687 7.14 d) **≤ 150 Pa** (FP `vb:tcvn-5687-2024#7.14`); SP 7.13130 7.16 cũng 150 Pa ([SP7] tr. 43). Quy chuẩn bắt buộc thắng ⇒ plugin dùng **50 Pa**, ghi chú TCVN/SP cho 150 Pa.
5. **Excel tham khảo:** 7 file soát hết. Lỗi nặng: nhân lưu lượng theo số bể khói lẻ (2,19), chia G theo m² rồi nhân diện tích, nhầm thứ nguyên m³/s thay kg/s trong NFPA 204, công thức mặt phẳng cân bằng bỏ tỷ số khối lượng riêng, tham chiếu sai ô. Chi tiết mục 4.

## 1. Mã phép tính và nguồn — tổng hợp

| Mã | Phép tính | Thư mục | Căn cứ chính | Độ chắc nguồn |
|---|---|---|---|---|
| HK1 | Có phải thoát khói không (D.2, D.3) | 13 | QCVN 06 D.2, D.3 | nguyên văn [QC06] |
| HK2 | G1 hành lang, sảnh (H.1, H.2) | 13 | TCVN 5687 H.1, Bảng H.1 | nguyên văn (ảnh + FP) |
| HK3 | G gian phòng theo chu vi đám cháy (H.3, H.4) | 13 | TCVN 5687 H.2 | nguyên văn (ảnh) |
| HK4 | G1 gian phòng theo bảo vệ cửa thoát nạn (H.5–H.13) | 13 | TCVN 5687 H.3 | nguyên văn (ảnh), nghi lỗi in |
| HK5 | Đổi kg/h → m³/h, nhiệt độ khói | 13 | TCVN 5687 H.3 (γ, t) | nguyên văn |
| HK6 | Vùng khói, số và vị trí cửa thu khói | 13 | QCVN 06 D.4, D.6, D.7 | nguyên văn |
| HK7 | Bù khí: lượng, vị trí, vận tốc | 13 | TCVN 5687 G.7.1–G.7.4; QCVN 06 D.1.6, D.13 f), D.14.5 | nguyên văn |
| HK8 | Gara | 13 | QCVN 13:2018 2.3.3; QCVN 04:2021 2.6 (FP) | nguyên văn / FP verified |
| HK9 | Ống gió: ma sát + cục bộ, cột áp, công suất quạt | 13 | ASHRAE 2001 ch.34; QCVN 06 D.9 (GHCL) | nguyên văn [ASH] |
| TA1 | Tăng áp buồng thang N2 | 14 | QCVN 06 D.10, D.11 b), D.12; EN 12101-6 Phụ lục A | tiêu chí nguyên văn, công thức tham khảo EN |
| TA2 | Khoang đệm N3, khoang đệm thang máy, sảnh hầm (1,3 m/s) | 14 | QCVN 06 D.11; TCVN 5687 6.8.6 b) | nguyên văn |
| TA3 | Giếng thang máy (thường, chữa cháy) | 14 | QCVN 06 D.10 a), D.11 a); EN Bảng A.3 | nguyên văn + tham khảo |
| TA4 | Lực mở cửa, van xả áp | 14 | QCVN 06 D.1.6, D.12 d); EN A.5, A.6 | QCVN định tính; EN định lượng |
| TA5 | Hiệu ứng ống khói, gió (kiểm áp suất tầng trên/dưới) | 14 | TCVN 5687 7.14 a)–c) | CHƯA CÓ công thức nguyên văn |
| TN1 | Hành lang thông gió tự nhiên khi cháy | 15 | QCVN 06 D.2 CHÚ THÍCH 2 | nguyên văn |
| TN2 | Gian phòng thông gió tự nhiên (0,24 m/m; 2,5 %) | 15 | QCVN 06 D.2 CHÚ THÍCH 3, 4; TCVN 5687 7.7 | nguyên văn |
| TN3 | Buồng thang L1, L2, lỗ thoát khói đỉnh thang | 15 | QCVN 06 3.4.8 | nguyên văn [QC06] tr. 34–35 |
| TN4 | Khoảng đệm buồng thang N1 (hình học) | 15 | QCVN 06 3.4.10 | rút gọn trong repo |
| TN5 | Thoát khói tự nhiên có tính toán (D.8): mặt phẳng cân bằng / NFPA 204 | 15 | QCVN 06 D.8; NFPA 204 | yêu cầu nguyên văn; công thức CHƯA CÓ |
| TN6 | Gara thoát khói tự nhiên | 15 | QCVN 13:2018 2.3.3.5 | nguyên văn |

---

## 2. Từng phép tính

### HK1 Điều kiện phải thoát khói
- Mục đích: quyết định có phải hút / thoát khói cho hành lang, sảnh, phòng, gara. Bắt buộc mọi hồ sơ có hành lang > 15 m, nhà > 28 m, hầm, gara kín.
- Đầu vào: [quét CAD] chiều dài hành lang (polyline tâm hoặc trục dài vùng hành lang), diện tích phòng, có cửa sổ trên tường ngoài hay không, cửa sổ thuộc tường ngoài nào; [nhập] chiều cao PCCC, nhóm F, số tầng, hạng nguy hiểm cháy, có sprinkler / chữa cháy khí, mật độ người.
- Logic: D.2 a)–h) (danh mục khu vực phải thoát khói) trừ D.3 a)–f) (miễn). Nguyên văn D.2 h), đoạn "Cho phép hút xả khói qua hành lang liền kề… 200 m2… 800 m2… 25 m", CHÚ THÍCH 1: [QC06] tr. PDF 84 (`qc06` dòng D.2 đến D.3). Bản rút gọn trong repo: `02_DIEU_KHOAN/06_CHONG_KHOI/MOD_chong_khoi_PL_D.md:15-29`. FP: `gp.qc06.khoi.d2a.h_gt`, `d2b`, `d2c.dai_gt`, `d2c.mien_f4`, `d2g`, `d2h` (laws pccc, verified).
- ĐẠT / KHÔNG ĐẠT: không phải phép tính số; ra danh sách khu vực "PHẢI THOÁT KHÓI / MIỄN theo D.3 x) / CẦN XÁC NHẬN".
- Hình nên vẽ: tô màu vùng phải thoát khói trên mặt bằng, nhãn điều khoản.
- Thiếu: không.

### HK2 Khối lượng khói hành lang, sảnh G1 (TCVN 5687:2024 H.1)
- Mục đích: lưu lượng hút khói hành lang / sảnh (D.2 a–d). D.4 a): tính cho mỗi đoạn hành lang ≤ 60 m ([QC06] tr. 84).
- Đầu vào: [quét CAD] cửa đi từ hành lang / sảnh vào buồng thang hoặc ra ngoài (block cửa → bề rộng cánh lớn B, chiều cao H nếu có thuộc tính); số cửa; [nhập] loại nhà (nhà ở / công cộng), số người thoát qua cửa (lấy từ phép tính thoát nạn `09_THOAT_NAN` nếu có).
- Công thức ([T5687] tr. in 73, FP `vb:tcvn-5687-2024#H.1`):
  - Nhà ở: G1 = 3420·B·n·H^1,5 (H.1); nhà công cộng: G1 = 4300·B·n·H^1,5·Kd (H.2); G1 kg/h; B m (cánh cửa lớn hơn); H m, kẹp: H < 2 m lấy 2; H > 2,5 m lấy 2,5.
  - Kd = 1 khi ≥ 25 người qua một cửa; 0,8 khi < 25 người.
  - n tra Bảng H.1 theo B, nội suy tuyến tính.
- Bảng H.1 ([T5687] tr. 73; FP `vb:tcvn-5687-2024#Bảng H.1`): B = 0,6 / 0,9 / 1,2 / 1,8 / 2,4 m → nhà ở n = 1,00 / 0,82 / 0,70 / 0,51 / 0,41; nhà công cộng 1,05 / 0,91 / 0,80 / 0,62 / 0,50.
- Ghi chú: Bảng H.1 nói "tổng chiều rộng các cánh lớn", định nghĩa B nói "cánh cửa lớn hơn" — plugin hỏi người dùng khi có nhiều cửa, mặc định tra n theo B của cửa đang xét (cách bảng tính công ty) và ghi rõ.
- Ngoài khoảng 0,6–2,4 m: tiêu chuẩn không nói ⇒ dùng giá trị biên + cảnh báo "ngoại suy".
- ĐẠT: G1 tính ≤ lưu lượng quạt chọn (đổi đơn vị theo HK5).
- Thiếu: không (H.1 là phụ lục **tham khảo**: ghi rõ trong thuyết minh).

### HK3 Khối lượng khói gian phòng theo chu vi đám cháy G (TCVN 5687:2024 H.2)
- Mục đích: phòng D.2 e)–h); D.4 b) tính cho mỗi vùng khói ≤ 3 000 m².
- Đầu vào: [quét CAD] diện tích phòng hoặc bể khói A (polyline kín; màn ngăn khói vẽ bằng layer riêng để chia bể); [nhập] có sprinkler; Y (mặc định 2,5 m); hệ thống tự nhiên hay cơ khí.
- Công thức ([T5687] tr. in 74, nguyên văn đọc ảnh):
  - "Khối lượng khói đối với các phòng có diện tích dưới 1 600 m2 hay đối với bể khói cho phòng có diện tích lớn hơn": G = 678,8·Pf·Y^1,5·Ks (H.3), kg/h.
  - Pf (m): chu vi đám cháy giai đoạn đầu; có sprinkler lấy Pf = 12 m; không xác định được: 4 ≤ Pf = 0,38·A^0,5 ≤ 12 (H.4).
  - Y (m): từ mép dưới vùng khói đến sàn; "đối với gian phòng lấy bằng 2,5 m, hoặc đo từ mép dưới của vách lửng hình thành bể khói đến sàn nhà".
  - Ks = 1,0; "đối với hệ thống thải khói bằng hút tự nhiên kết hợp với chữa cháy bằng hệ phun nước sprinkler lấy bằng 1,2".
  - CHÚ THÍCH: Pf > 12 m hay Y > 4 m thì lượng khói xác định theo H.3 (tức HK4).
- Số bể khói: phòng ≥ 1 600 m² chia bể khói, mỗi bể tính G riêng (A của bể). D.7: vùng khói ≤ 3 000 m²; dùng màn thật → chỉ bật vùng cháy; giả định → bật đồng thời mọi vùng ([QC06] tr. 84–85). Số bể là số nguyên.
- ĐẠT: Q quạt ≥ Σ Q các bể bật đồng thời; Y ≥ 2 m (D.1.1 biên dưới lớp khói ≥ 2 m, `MOD_chong_khoi_PL_D.md:6`, [QC06] tr. 85 D.8); màn ngăn khói hạ ≥ chiều dày lớp khói (D.7 CHÚ THÍCH).
- Hình nên vẽ: mặt cắt phòng có lớp khói (đáy ở cao độ Y), màn ngăn khói; mặt bằng các bể khói tô màu, số G mỗi bể.
- Thiếu: Y ở đây là **chọn**, không phải tính từ cân bằng khói; muốn tính chiều dày lớp khói theo thời gian / plume (NFPA 92) → CHƯA CÓ NGUYÊN VĂN NFPA 92 (điều 5.5 plume, 5.8).

### HK4 Khối lượng khói gian phòng theo bảo vệ cửa thoát nạn G1 (TCVN 5687:2024 H.3)
- Mục đích: TCVN 5687 7.5 b) (FP `vb:tcvn-5687-2024#7.5`): G1 theo yêu cầu bảo vệ các cửa thoát nạn; bắt buộc dùng khi Pf > 12 m hoặc Y > 4 m (CHÚ THÍCH H.2).
- Đầu vào: [quét CAD] các cửa trên lối thoát nạn của phòng: diện tích từng cửa, cửa nào ra ngoài trực tiếp (A1), cửa nào qua 1 lớp cửa nữa (A2, A2'), qua 2 lớp (A3, A3', A3''), chiều cao cửa cao nhất Hmax, số cửa; [nhập] số người N mỗi cửa, mùa tính, nhiệt độ ngoài, vận tốc gió (QCVN 02), loại chất cháy.
- Công thức ([T5687] tr. in 74–76, đọc ảnh):
  - G1 = 3564·Ad·[h0(γv − γ)ρv² + 0,7v²ρv²]^0,5·Ks (H.5), kg/h. Tính mùa lạnh, kiểm lại mùa nóng nếu gió mùa nóng lớn hơn.
  - h0 = 0,5·Hmax + 0,2 (m).
  - γv (N/m³) trọng lượng riêng không khí ngoài; ρv (kg/m³) khối lượng riêng không khí ngoài; v gió: ≤ 1,0 m/s lấy 0; > 1,0 m/s lấy gió trung bình tháng nhưng ≤ 5 m/s.
  - γ khói: thiếu dữ liệu lấy 4 N/m³ ở 600 °C (khí, lỏng); 5 N/m³ ở 450 °C (vật rắn); 6 N/m³ ở 300 °C (dạng sợi, và khói thải từ hành lang, sảnh).
  - Ad = (ΣA1 + K1·ΣA2 + K2·ΣA3)·K3 (H.6); K1 = (1 + 1/c²)^−0,5 (H.7); K2 = (1 + 1/c1² + 1/c2²)^−0,5 (H.8); c = ΣA2'/ΣA2 (H.9); c1 = ΣA3'/ΣA3 (H.10); c2 = ΣA3''/ΣA3 (H.11).
  - K3 = 0,03N ≤ 1 cửa đơn (H.12); K3 = 0,05N ≤ 1 cửa kép qua buồng đệm (H.13); K3 không nhỏ hơn 0,8 / 0,7 / 0,6 / 0,5 / 0,4 khi phòng có 1 / 2 / 3 / 4 / ≥ 5 cửa.
  - Gió ≤ 1 m/s: Ad = tổng mọi lối thoát; > 1 m/s: tính riêng mặt chịu gió và tổng các cửa còn lại.
- **NGHI lỗi in (cần đối chiếu bản gốc Nga):** (1) số hạng đầu "h0(γv − γ)ρv²" không cùng thứ nguyên với số hạng thứ hai: (Pa·kg²/m⁶) so với (kg²/(m⁴·s²)); dạng lỗ tiết lưu m = μ·A·√(2ρΔP) cho số hạng đầu là h0(γv − γ)·ρv (bậc 1); hệ số 3564 = 3600·0,99 khớp μ√2 với μ ≈ 0,7. (2) dòng "γv = 4 N/m3, t = 600 °C" in nhầm chỉ số v, đúng ra là γ của khói. Plugin: cài đúng như in, thêm cờ cảnh báo và cho người dùng chọn dạng ρv bậc 1 sau khi có bản gốc.
- ĐẠT: G1 ≤ lưu lượng hút thiết kế; so với HK3, lấy lớn hơn (7.5 a), b) liệt kê cả hai; TCVN không ghi rõ "lấy lớn hơn" → ghi "theo cách hiểu").
- Thiếu: CHƯA CÓ NGUYÊN VĂN bản gốc Nga để kiểm (H.5); QCVN 02:2022/BXD bảng nhiệt độ, gió tháng.

### HK5 Đổi đơn vị, nhiệt độ khói
- Công thức: L = G/ρ, ρ = γ/g (g = 9,81). TCVN chỉ cho γ và t (HK4); ρ khói 450 °C = 5/9,81 = 0,51 kg/m³.
- Bảng tính công ty dùng ×0,102 (= 1/9,81): ĐÚNG.
- Khí lý tưởng ρ = p/(R·T), R = 287,05 J/(kg·K): kiểm chéo (5 N/m³ ↔ 450 °C cho ρ = 0,49 kg/m³, chênh 4 %: chấp nhận, ghi rõ nguồn γ là TCVN).
- Nhiệt độ khói dùng cho chọn quạt (GHCL 0,5 h / 200 °C … 1,5 h / 600 °C): QCVN 06 D.9 a) ([QC06] tr. 85). SP 7.13130 7.4 cấm lấy nhiệt độ khói cố định không tính toán ([SP7] tr. 32) — TCVN thì cho phép giá trị mặc định ⇒ plugin theo TCVN, ghi chú.

### HK6 Vùng khói, số và vị trí cửa thu khói (QCVN 06 D.4, D.6, D.7)
- Đầu vào: [quét CAD] polyline hành lang (chiều dài theo các đoạn chữ nhật liên tiếp; nhận dạng thẳng / gấp khúc / vòng kín), block miệng hút khói (vị trí), polyline phòng + màn ngăn khói; [nhập] không.
- Luật nguyên văn ([QC06] tr. PDF 84–85):
  - D.4 a) hành lang: mỗi đoạn ≤ 60 m; b) phòng: mỗi vùng khói ≤ 3 000 m².
  - D.6: cửa thu khói dưới trần, không thấp hơn dạ cửa lối ra thoát nạn; một cửa thu khói cho ≤ 45 m hành lang thẳng, ≤ 30 m gấp khúc, ≤ 20 m vòng khép kín; chiều dài = tổng các đoạn chữ nhật liên tiếp.
  - D.7: phòng > 3 000 m² chia vùng ≤ 3 000 m²; mỗi cửa thu khói ≤ 1 000 m².
  - D.5: hệ hành lang riêng hệ phòng (trừ D.3 f).
  - TCVN 5687 7.5: cửa hút khói đặt trên giếng thải khói, dưới trần hành lang / sảnh (FP `vb:tcvn-5687-2024#7.5`). SP7 7.8, 7.9 giống hệt ([SP7] tr. 33–34).
- ĐẠT: số cửa thu khói ≥ ⌈L/45⌉ (30, 20) mỗi đoạn; ≥ ⌈A/1000⌉ mỗi vùng; mọi điểm hành lang nằm trong đoạn phục vụ của một cửa.
- Hình nên vẽ: tô đoạn hành lang theo cửa thu khói phục vụ; vòng 1 000 m² quanh miệng hút phòng.
- Thiếu: vận tốc qua cửa thu khói, vận tốc trong ống khói: **CHƯA CÓ NGUYÊN VĂN** trong QCVN 06 / TCVN 5687 đã đọc (Excel công ty dùng ≤ 20 m/s trong ống — không có nguồn). Cần tra TCVN 5687 mục 7 đầy đủ (bản ảnh) hoặc tài liệu hãng.

### HK7 Bù khí (lượng, vị trí, vận tốc)
- Nguyên văn:
  - QCVN 06 D.1.6: bù khí chỉ dùng phối hợp hút xả khói; "chênh lệch áp suất trên các cửa lối ra thoát nạn phải bảo đảm người bình thường có thể dễ dàng mở được cửa" ([QC06] tr. 82).
  - QCVN 06 D.14.5 a): lỗ bù tự nhiên ở phần dưới phòng; tổng diện tích theo D.4 và "vận tốc dòng không khí đi qua các lỗ cửa không vượt quá 6 m/s (không yêu cầu vận tốc này đối với các lỗ mở để bù không khí mà con người không thoát nạn qua đó)"; b) bù cơ khí độc lập hoặc dùng hệ cấp khí khoang đệm / giếng thang máy (trừ giếng thang máy chữa cháy và buồng thang N2) ([QC06] tr. 89). SP7 8.8 cùng 6 m/s ([SP7] tr. 48).
  - QCVN 06 D.13 f): cửa thu khói cách cửa cấp khí bù (D.10 i) ≥ 1,5 m theo phương đứng ([QC06] tr. 88).
  - TCVN 5687 G.7.1: "Khuyến nghị rằng không khí cấp bù được thiết kế ở mức 85 % đến 95 % lượng khói thải, không bao gồm rò rỉ qua các đường dẫn nhỏ" — trích từ tài liệu [18] cho **không gian có thể tích lớn** ([T5687] tr. in 71).
  - TCVN 5687 G.7.2: điểm cấp bù thấp hơn mặt dưới lớp khói; bù cơ khí nhỏ hơn khói thải; chênh áp qua bộ phận cản khói theo Bảng G.1 ([T5687] tr. 71).
  - TCVN 5687 G.7.4: Ga = Gsm/(1 − n) (G.10), −0,3 < n < 0,3; La = Gsm/ρa (G.11); Lsm = La·Ta/Tsm (G.12) ([T5687] tr. 71–72). SP7 7.4: mất cân bằng âm ≤ 30 % ([SP7] tr. 32).
- Bảng G.1 (chênh áp tối thiểu qua bộ phận cản khói, FP `vb:tcvn-5687-2024#Bảng G.1`, [T5687] tr. 71): không sprinkler, trần bất kỳ: 12,5 Pa; có sprinkler: trần 2,745 m → 25 Pa; 4,575 m → 35 Pa; 6,405 m → 45 Pa (cơ sở khói 927 °C).
- Đầu vào: [quét CAD] lỗ bù (cửa sổ, cửa đi ra ngoài: rộng × cao, cao độ mép trên so với đáy lớp khói), miệng cấp khí bù (vị trí, cao độ so với miệng hút); [nhập] tỷ lệ bù (mặc định 85 %), hệ số diện tích hữu hiệu của lam / cửa.
- Công thức: Ga (kg/s) = G/(1 − n) → La = Ga/ρa (đổi ở nhiệt độ không khí ngoài, KHÔNG dùng ρ khói); v = La/A_hữu hiệu.
- ĐẠT: v ≤ 6 m/s trên lỗ người thoát qua; mép trên lỗ bù thấp hơn đáy lớp khói; khoảng cách đứng ≥ 1,5 m; −0,3 < n < 0,3; áp trên cửa lối ra ≤ 50 Pa (D.12 d).
- Thiếu: định nghĩa "diện tích hữu hiệu" của lam / cửa (hệ số lưu lượng) — CHƯA CÓ NGUYÊN VĂN (Excel lấy 85 % diện tích hình học, không nguồn).

### HK8 Gara
- QCVN 13:2018/BXD ([QC13] tr. PDF 10–11): 2.3.3.4 phải hút khói từ gian giữ xe và đường dốc cách ly; 2.3.3.5 hút qua giếng có đầu hút nhân tạo; gara ngầm cho phép nối các vùng khói ≤ 900 m² mỗi tầng hầm vào một giếng khói; lượng khói, số giếng, số van "xác định theo tính toán"; 2.3.3.6 tăng áp buồng thang, giếng thang máy gara (a)–c)); 2.3.3.9 van khói sức cản thẩm thấu khói ≥ 8000 kg⁻¹·m⁻¹ cho 1 m²; 2.3.3.10 dữ liệu đầu vào tính (cháy 1 ô tô…).
- QCVN 06 D.2 h) phải thoát khói gara kín; D.9 ống EI 60 thải khói gara kín (`MOD_chong_khoi_PL_D.md:40`).
- QCVN 04:2021/BXD 2.6 (FP note `m6bd540673`, verified, nhà chung cư): gara ≥ 6 lần/h thông gió thường, ≥ 9 lần/h chế độ hút khói. TCVN 5687 G.7.3: thanh lọc khói ≥ 9 ACH (theo tài liệu [12]) ([T5687] tr. 71).
- Đầu vào: [quét CAD] diện tích tầng hầm, vùng khói, giếng khói; [nhập] chiều cao thông thủy (thể tích), loại công trình.
- Công thức: L = 9·V (m³/h) theo QCVN 04 (chỉ chung cư) **và** G theo HK3 cho vùng khói; ghi rõ cái nào là bắt buộc.
- ĐẠT: vùng khói / giếng ≤ 900 m² (gara ngầm); L ≥ max(9·V, tính toán).
- Thiếu: hiệu lực QCVN 13:2018 đến 2026 — CẦN XÁC NHẬN (tra `tkpccc-tra-quy-chuan` không có file này); công thức "cháy 1 ô tô" (nhiệt lượng ô tô) — CHƯA CÓ NGUYÊN VĂN.

### HK9 Ống gió, cột áp, chọn quạt
- Nguyên văn [ASH] ch.34, tr. PDF 794–795:
  - Darcy (19): Δpf = (1000·f·L/Dh)·(ρV²/2), Pa; Dh mm, L m.
  - Altshul–Tsal (21): f' = 0,11·(ε/Dh + 68/Re)^0,25; f' ≥ 0,018 → f = f'; f' < 0,018 → f = 0,85f' + 0,0028.
  - Re = Dh·V/(1000·ν) (22); không khí chuẩn Re = 66,4·Dh·V (23).
  - Dh = 4A/P (24).
  - Độ nhám ε: Bảng 1 ch.34 (thép tráng kẽm ~0,09 mm — giá trị Excel dùng, CẦN chép bảng nguyên văn).
  - Cục bộ: Δpj = C0·pv, pv = ρV²/2 (ch.34 eq. 30 theo ghi chú Excel; CHƯA trích trang) — hệ số C0 tra cơ sở dữ liệu phụ kiện ASHRAE (ch.34 trang 34.29–34.68 theo Excel).
- Rò rỉ ống, van: SP7 7.5 a), b) + 6.14 ([SP7] tr. 23, 32–33) — công thức (3) bị mất trong bản PDF (ảnh) ⇒ CHƯA CÓ NGUYÊN VĂN công thức.
- Quạt: Q_quạt = ΣQ + rò rỉ; ΔP_quạt = Σ(ma sát + cục bộ) tuyến bất lợi + tổn thất miệng, van (catalogue); công suất trục N = Q·ΔP/(η·1000) kW (Q m³/s) — vật lý cơ bản, không cần trích.
- Khói nóng: ρ nhỏ hơn ⇒ Δp ma sát nhỏ hơn ở cùng V; chọn quạt theo lưu lượng THỂ TÍCH ở nhiệt độ khói; GHCL quạt theo D.9 a).
- Đầu vào: [quét CAD] polyline ống (layer ống khói), chiều dài từng đoạn, kích thước ghi trên text/thuộc tính, đỉnh gãy → cút, nhánh → tê, block van, miệng gió; [nhập] ε, hệ số cục bộ (chọn từ danh mục), tổn thất thiết bị.
- ĐẠT: điểm làm việc quạt (catalogue) ≥ (Q, ΔP) yêu cầu; vận tốc ống trong giới hạn người dùng nhập (không có ngưỡng quy chuẩn).
- Hình nên vẽ: sơ đồ đường ống đánh số đoạn, tô màu theo tổn thất Pa/m; đường đặc tính quạt + đường ống.
- Thiếu: hệ số rò rỉ ống, giới hạn vận tốc ống khói — CHƯA CÓ NGUYÊN VĂN.

### TA1 Tăng áp buồng thang N2
- Bắt buộc: QCVN 06 D.10 (buồng thang N2, giếng thang máy nhà có thang không nhiễm khói…), [QC06] tr. 86; 3.4.9 chống khói N2, N3 theo Phụ lục D (`02_DIEU_KHOAN/05_THOAT_NAN/MOD_cau_thang_buong_thang.md:58`); QCVN 13 2.3.3.6 (gara).
- Tiêu chí nguyên văn [QC06] tr. 87–88:
  - D.11: lưu lượng bảo đảm áp suất dư 20 Pa đến 50 Pa; b) buồng thang N2 lấy lưu lượng lớn hơn của 2 trường hợp: (1) tầng cháy: cửa từ hành lang và sảnh vào đường thoát nạn dẫn vào buồng thang đều mở, hoặc cửa từ các phòng trực tiếp vào buồng thang đều mở; (2) cửa từ trong nhà ra ngoài trời mở, mọi cửa khác từ hành lang / sảnh các tầng đều đóng. Áp suất dương so với phòng lân cận.
  - D.12 a) 20–50 Pa (N2, khoang đệm N2/N3, …, giếng thang máy); b) cửa hai cánh lấy cánh lớn nếu đủ bề rộng thoát nạn, không thì cả cửa; c) cabin dừng ở tầng chính; d) áp suất dư trên cửa đóng lối ra thoát nạn ≤ 50 Pa khi hút và cấp cùng chạy.
  - TCVN 5687 7.13: điểm cấp phân bố đều, khoảng cách giữa các điểm cấp ≤ 2 tầng (FP `vb:tcvn-5687-2024#7.13`). 7.14 a)–h): nhiệt độ, gió mùa lạnh, gió ≤ 5 m/s; f) cabin ở tầng dưới, cửa giếng tầng đó mở (FP `#7.14`).
- Công thức (TCVN / QCVN không cho công thức rò rỉ) — dùng EN 12101-6:2005 Phụ lục A ([EN], tham khảo):
  - Q = 0,83·Ae·ΔP^(1/R) (A.16), m³/s; R = 2 cho khe cửa và lỗ lớn, 1,6 cho khe cửa sổ.
  - Song song Ae = ΣAi (A.1); nối tiếp Ae = (Σ 1/Ai²)^−1/2 (A.3; bản in ghi số mũ "½" ở A.3 và dấu "−" ở A.3a — lỗi in, đúng là −½ và "+"); hai đường nối tiếp Ae = A1·A2/(A1² + A2²)^½ (A.4).
  - Tổng: QDC (cửa đóng) + QDO (cửa mở theo cấp hệ thống); QSDO = Q + 15 % rò rỉ ống (15.2.12); QS = 1,5·QDC (A.3, "adding at least 50 %"); quạt lấy max(QS, QSDO) (15.2.14).
  - Bảng A.3 khe cửa (m²): cửa 1 cánh mở vào không gian tăng áp 0,01; mở ra 0,02; 2 cánh 0,03; cửa tầng thang máy 0,06. Bảng A.2: 50 Pa ↔ 5,9 m/s; 25 Pa ↔ 4,2 m/s qua khe.
  - Tiêu chí EN (để so, KHÔNG thay QCVN): Class A 0,75 m/s qua cửa mở, 50 Pa ± 10 % cửa đóng, lực ≤ 100 N (4.2.2, [EN] tr. PDF 17–19); Class B 2 m/s, 45/50 Pa (4.3).
- **Cách hiểu D.11 b) (1) "cửa tầng cháy mở mà vẫn 20 Pa"**: QCVN không nói vận tốc qua cửa mở của buồng thang (1,3 m/s chỉ cho khoang đệm). Hai cách hiểu: (i) Q_mở = 0,83·A_cửa·√20 (≈ 3,7 m/s qua cửa) + rò rỉ cửa đóng tầng khác; (ii) theo EN Class (0,75 / 2 m/s). Plugin phải để người dùng chọn, mặc định (i) và ghi "CẦN XÁC NHẬN".
- Đầu vào: [quét CAD] buồng thang (polyline, số tầng từ khung tầng), cửa vào buồng thang mỗi tầng (1 / 2 cánh, chiều mở → loại khe Bảng A.3), cửa ra ngoài tầng 1, cửa sổ buồng thang (chiều dài khe); [nhập] số tầng, chiều cao tầng, nhiệt độ trong / ngoài, kiểu hệ, tỷ lệ rò rỉ tường (Bảng A.5, A.6 EN).
- ĐẠT: 20 Pa ≤ ΔP ≤ 50 Pa mọi tầng (cửa đóng); trường hợp cửa mở đạt tiêu chí đã chọn; lực mở cửa (TA4).
- Hình nên vẽ: mặt cắt buồng thang, cột áp từng tầng (biểu đồ cột ΔP theo cao độ), mũi tên dòng khí qua cửa mở.
- Thiếu: CHƯA CÓ NGUYÊN VĂN phương pháp tính Nga (Р НП АВОК 5.5.1 / МДС) mà QCVN 06 dịch theo; EN 12101-6:2005 nhiều khả năng đã bị EN 12101-13:2022 thay — CẦN XÁC NHẬN hiệu lực, chỉ dùng như "tiêu chuẩn tham khảo".

### TA2 Khoang đệm N3, khoang đệm thang máy, sảnh hầm
- Nguyên văn [QC06] tr. 87: "Lưu lượng không khí cấp vào các khoang đệm ngăn cháy trên lối vào các buồng thang bộ N2 hoặc N3, vào các cầu thang bộ loại 2, trên các lối vào sảnh thông tầng từ các tầng hầm và nửa hầm, trước sảnh thang máy của các ga ra ngầm, cần được tính toán bảo đảm điều kiện vận tốc dòng khí qua lỗ cửa mở không nhỏ hơn 1,3 m/s, có xét đến hoạt động đồng thời của hệ thống hút xả khói." Khoang đệm khác (cửa đóng): kể rò rỉ khe cửa (TCVN 5687 6.8.6 b), FP `#6.8.6`). 6.8.6 c) hành lang chung của phòng hút khói trực tiếp: cân bằng khối lượng với lưu lượng khói lớn nhất hút từ một phòng.
- Khoang đệm N3 ≥ 3,0 m² (≥ 6,0 m² nếu đồng thời là sảnh thang máy chữa cháy) — 3.4.9 (`MOD_cau_thang_buong_thang.md:58`, bản rút gọn).
- Công thức: Q_mở = 1,3·A_cửa (cánh lớn theo D.12 b) + Σ rò rỉ cửa đóng (A.16); cửa đóng: 20–50 Pa (D.12 a).
- Đầu vào: [quét CAD] polyline khoang đệm (diện tích ≥ 3 m²), cửa vào / ra khoang đệm (bề rộng × cao); [nhập] chiều cao cửa nếu block không có.
- ĐẠT: v ≥ 1,3 m/s; 20 ≤ ΔP ≤ 50 Pa; diện tích khoang đệm.
- Thiếu: không (phần rò rỉ dùng EN tham khảo).

### TA3 Giếng thang máy
- D.10 a), D.11 a): áp dư 20–50 Pa khi mọi cửa giếng đóng trừ tầng dừng chính ([QC06] tr. 86–87); D.12 c) cabin dừng tầng chính. Van ngăn cháy kênh cấp khí: EI 120 thang máy chữa cháy (D.13, `MOD_chong_khoi_PL_D.md:49`).
- Công thức: Q = Q_cửa tầng chính mở (0,83·A·ΔP^0,5) + Σ_tầng 0,83·0,06·ΔP^0,5 (Bảng A.3 EN, cửa tầng thang máy 0,06 m²) — tham khảo.
- Đầu vào: [quét CAD] số giếng, số tầng dừng, cửa tầng (block thang máy); [nhập] kích thước cửa tầng chính.
- Thiếu: khe cửa thang máy thực tế (catalogue hãng).

### TA4 Lực mở cửa, van xả áp
- QCVN 06 D.1.6 (định tính: "người bình thường có thể dễ dàng mở được cửa") và D.12 d) ≤ 50 Pa ([QC06] tr. 82, 88). TCVN 5687 7.14 d) ≤ 150 Pa (FP) — mâu thuẫn, xem mục 0.4.
- EN 12101-6 A.6.1 (A.26) ([EN] tr. PDF 90): P = 2·(100 − Fdc)·(Wd − d)/(DA·Wd); P (Pa) chênh áp lớn nhất; Fdc (N) lực thắng tay co thủy lực; Wd (m) rộng cánh; d (m) khoảng cách tay nắm tới mép cánh; DA (m²) diện tích cánh. Không biết Fdc ⇒ dùng tối đa 60 Pa. Giới hạn lực 100 N (4.2.2.3).
- Van xả áp A.5.1 (A.25): A_PV = Q_fr … Q_p / (0,83·60^½) — bản in mất ký hiệu giữa Q_fr và Q_p; theo lời văn A.5.1 (lưu lượng thừa khi cửa tầng cháy đóng) đây là HIỆU (Q_fr − Q_p): NGHI, cần bản in chuẩn.
- Đầu vào: [quét CAD] bề rộng cánh, diện tích cánh; [nhập] Fdc (catalogue tay co), d (mặc định 0,06 m — giả định, ghi nhãn).
- ĐẠT: ΔP_thiết kế ≤ min(50 Pa QCVN, P theo A.26).

### TA5 Hiệu ứng ống khói, gió (kiểm áp từng tầng)
- TCVN 5687 7.14 a)–c), h) yêu cầu xét nhiệt độ, gió, áp suất dư "trong mối tương quan so với áp suất gió trên mặt nhà ở hướng gió tới" (FP `#7.14`). SP7 7.16 a) cấm coi nhiệt độ trong nhà bằng nhiệt độ buồng thang ([SP7] tr. 42).
- Công thức áp suất ống khói ΔP = (ρ_ngoài − ρ_trong)·g·h — vật lý cơ bản (dùng chung với TN5). Áp gió p = Cp·ρv²/2: hệ số Cp **CHƯA CÓ NGUYÊN VĂN** (TCVN 2737:2023 có hệ số khí động — chưa trích).
- Thiếu: QCVN 02:2022 (khí hậu); TCVN 2737 hệ số khí động.

### TN1 Hành lang thông gió tự nhiên khi cháy
- Nguyên văn [QC06] tr. 84, D.2 CHÚ THÍCH 2: "Mép trên ô cửa không thấp hơn 2,5 m và mép dưới ô cửa không cao quá 1,5 m tính từ mặt sàn; Tổng chiều rộng phần mở được của các ô cửa không nhỏ hơn 1,6 m cho mỗi đoạn 30 m chiều dài hành lang; Ô cửa phải mở được bằng tay một cách dễ dàng khi người đứng trên sàn." SP7 8.5 giống ([SP7] tr. 48).
- Đầu vào: [quét CAD] hành lang (chiều dài), cửa sổ trên tường ngoài giáp hành lang (bề rộng phần mở — block hoặc nhập), cao độ mép trên / dưới (thuộc tính block hoặc nhập); [nhập] cửa sổ có mở được không.
- Công thức: mỗi đoạn 30 m (chia ⌈L/30⌉ đoạn): Σ b_mở ≥ 1,6 m.
- ĐẠT / KHÔNG ĐẠT theo từng đoạn ⇒ nếu KHÔNG ĐẠT và L > 15 m → quay về HK1 (D.2 c) phải hút khói).
- Hình nên vẽ: chia hành lang thành đoạn 30 m, tô xanh / đỏ, ghi Σ b.

### TN2 Gian phòng thông gió tự nhiên
- Nguyên văn [QC06] tr. 84, CHÚ THÍCH 3: ô cửa như CHÚ THÍCH 2, "chiều rộng tối thiểu 0,24 m cho mỗi m chiều dài tường ngoài"; tường ngoài một phía: tới tường ngăn trong ≤ 20 m; hai phía đối diện: ≤ 40 m và chiều dài tường ngoài ≥ 1/3 tổng chiều dài tường ngăn phòng bên trong. CHÚ THÍCH 4: phương án khác: ô cửa phân bố đều, mép dưới ≥ 2,2 m, tổng diện tích hữu hiệu ≥ 2,5 % diện tích sàn. TCVN 5687 7.7: phòng rộng ≤ 15 m có cửa thông gió mép dưới ≥ 2,2 m được thải khói qua đó; thư viện, kho sách: γ = 7 (in "N/m2") và 220 °C (FP `#7.7`).
- Đầu vào: [quét CAD] polyline phòng (diện tích, cạnh nào là tường ngoài, chiều sâu tới tường đối diện), cửa sổ (bề rộng, cao độ); [nhập] diện tích hữu hiệu nếu là lam / cửa lật.
- Công thức: Σb ≥ 0,24·L_tường ngoài; d_sâu ≤ 20 m (1 phía) hoặc ≤ 40 m (2 phía) + L_ngoài ≥ ΣL_trong/3; hoặc ΣA_hh ≥ 0,025·A_sàn, mép dưới ≥ 2,2 m.
- Thiếu: "diện tích hữu hiệu" cửa lật / lam — CHƯA CÓ NGUYÊN VĂN cách tính.

### TN3 Buồng thang L1, L2, lỗ thoát khói đỉnh thang
- Nguyên văn [QC06] tr. 34–35 (3.4.8): L1 lỗ lấy sáng ≥ 1,2 m² trên tường ngoài mỗi tầng; L2 lỗ trên mái ≥ 4 m² với khoảng hở giữa vế ≥ 0,7 m hoặc giếng lấy sáng ≥ 2 m²; 3.4.8 b) buồng thang thông thường không có lỗ lấy sáng: "lỗ thoát khói trên tum thang với tổng diện tích tối thiểu bằng 10 % diện tích phủ bì (tính cả tường bao che) của sàn buồng thang" (miễn khi có ≥ 2 thang thoát nạn hoặc lối thoát khẩn cấp 3.2.6.2). Repo rút gọn: `MOD_cau_thang_buong_thang.md:57`, L2 điều kiện 3.4.12 dòng 61.
- Đầu vào: [quét CAD] polyline phủ bì buồng thang (gồm tường), cửa sổ tường ngoài mỗi tầng (diện tích); [nhập] loại buồng thang.
- ĐẠT: A_lỗ ≥ 1,2 m²/tầng; ≥ 0,10·A_phủ bì; L2 ≥ 4 m².

### TN4 Khoảng đệm không nhiễm khói N1 (3.4.10)
- Nguồn repo rút gọn `MOD_cau_thang_buong_thang.md:59` (góc < 135° → cửa cách đỉnh góc ≥ 4 m; tường giữa cửa khoảng đệm và cửa sổ phòng ≥ 2 m; lối đi ≥ 1,2 m; sảnh ngăn khói ≥ 6 m², mỗi chiều ≥ 2 m, lỗ thông gió ≥ 15 % sàn sảnh, ≤ 9 m; giếng ≥ 6 m rộng, mặt thoáng ≥ 93 m²; hành lang ngang ≤ 13 m). Bắt buộc N1: 3.4.13 (dòng 14).
- Đầu vào: toàn hình học CAD (góc tường, khoảng cách) — hợp quét vùng.
- Thiếu: bản trong repo là RÚT GỌN ⇒ phải chép nguyên văn 3.4.10 và Hình I.7, I.8 trước khi làm (có trong [QC06] — chưa trích trang).

### TN5 Thoát khói tự nhiên có tính toán (D.8, sảnh thông tầng 4.35 e)
- Yêu cầu nguyên văn [QC06] tr. 85 (D.8): nhà nhiều tầng dùng cưỡng bức, hoặc tự nhiên "nếu tính toán thoát khói cho phép"; tầng trên cùng / nhà một tầng được thông gió tự nhiên khi: tính toán theo tiêu chuẩn áp dụng "với các điều kiện bất lợi nhất… (về nhiệt độ không khí bên ngoài, vận tốc gió bên ngoài, vị trí đám cháy, vị trí và tình trạng mở của các ô cửa…)", biên dưới lớp khói ≥ 2 m; ô cửa luôn mở hoặc tự mở khi cháy, điều khiển từ xa. Bài học sảnh thông tầng: `01_TRI_THUC/06_CHONG_KHOI/hut-khoi-thong-tang.md:18-19,28`.
- Mô hình 1 (mặt phẳng cân bằng, như Excel công ty): hai lỗ A1 (bù, dưới), A2 (thoát, trên), cách nhau H; cân bằng khối lượng: A1²·ρ0·H1 = A2²·ρ1·H2, H1 + H2 = H; ΔP1 = (ρ0 − ρ1)·g·H1; m = Cd·A·√(2ρΔP). Vật lý cơ bản, không có nguyên văn tiêu chuẩn; giả định cả cột khí giữa hai lỗ ở nhiệt độ khói (bảo thủ ngược — xem đánh giá Excel).
- Mô hình 2 (NFPA 204, 2 vùng + plume Heskestad): CHƯA CÓ NGUYÊN VĂN NFPA 204 / NFPA 92. Công thức trong Excel NFPA 204 (mục 4) chỉ dùng để tham khảo cấu trúc.
- Mô hình 3 (TCVN): G theo H.3 với Ks = 1,2 (tự nhiên + sprinkler) → lưu lượng cần thoát; diện tích lỗ theo mô hình 1.
- Đầu vào: [quét CAD] diện tích sàn, lỗ trên cao (cửa trời, cửa chớp: diện tích, cao độ tâm), lỗ bù dưới (cửa đi ra ngoài, cửa sổ thấp), chiều cao không gian (mặt cắt — nhập); [nhập] nhiệt độ ngoài bất lợi (QCVN 02), gió, Cd.
- ĐẠT: lưu lượng thoát ≥ G yêu cầu; biên lớp khói ≥ 2 m (2,5 m khi có màn ngăn khói theo 4.35 c), `hut-khoi-thong-tang.md:20`); v qua lỗ bù ≤ 6 m/s (D.14.5).
- Hình nên vẽ: mặt cắt với lớp khói, mặt phẳng trung hòa, mũi tên vào / ra, biểu đồ áp suất theo cao độ.
- Thiếu: NFPA 204 (điều 9.2 lưu lượng plume, diện tích lỗ, 5.4 khoảng cách lỗ), NFPA 92; QCVN 02:2022; Cd chuẩn cho cửa trời.

### TN6 Gara thoát khói tự nhiên
- [QC13] 2.3.3.5: cửa sổ / cửa trời mở cơ khí, mép dưới ô thoáng ≥ 2,2 m; tổng diện tích lỗ theo tính toán nhưng ≥ 0,2 % diện tích phòng; cửa sổ tới điểm xa nhất ≤ 18 m; gara trong nhà công năng khác KHÔNG được đẩy khói qua lỗ cửa mở; giếng hút tự nhiên chỉ cho gara ≤ 2 tầng nổi và 1 tầng ngầm.
- Đầu vào: [quét CAD] diện tích gara, cửa sổ / lỗ (diện tích, vị trí) → khoảng cách lớn nhất tới lỗ (lưới điểm trong polyline).
- ĐẠT: ΣA ≥ 0,002·A; d_max ≤ 18 m.

---

## 3. Bảng số cần có (đề xuất JSON `03_DU_LIEU_TINH/`)

| File JSON đề xuất | Nội dung | Nguồn |
|---|---|---|
| `tcvn5687_H1_he_so_n.json` | Bảng H.1 n theo B, nhà ở / công cộng; giới hạn H 2–2,5 m; Kd | [T5687] tr. 73, FP `#Bảng H.1` |
| `tcvn5687_H_khoi.json` | γ, t khói theo loại chất cháy (4/600, 5/450, 6/300); Ks 1,0/1,2; Pf 4–12, 12 khi sprinkler; Y mặc định 2,5; ngưỡng 1 600 m², 12 m, 4 m; K3 tối thiểu theo số cửa; hệ số 3420, 4300, 678,8, 3564 | [T5687] tr. 73–76 |
| `tcvn5687_G1_chenh_ap.json` | Bảng G.1 (12,5; 25/35/45 Pa theo trần 2,745/4,575/6,405 m); bù khí 85–95 %; n ±0,3 | [T5687] tr. 71–72 |
| `qcvn06_pl_d_nguong.json` | 60 m; 45/30/20 m; 3 000 m²; 1 000 m²; biên khói 2 m (2,5 m màn 4.35 c); 20–50 Pa; 1,3 m/s; 6 m/s; 1,5 m; 5 m; 1,6 m/30 m; 2,5 m / 1,5 m; 0,24 m/m; 20/40 m; 2,5 %; 2,2 m; EI ống / van D.9, D.13 | [QC06] tr. 82–89 |
| `qcvn06_buong_thang.json` | 1,2 m²; 4 m²; 0,7 m; 2 m²; 10 %; khoang đệm 3,0 / 6,0 m²; N1 3.4.10 | [QC06] tr. 34–35; repo `MOD_cau_thang_buong_thang.md` |
| `qcvn13_gara.json` | 900 m²; 0,2 %; 18 m; 2,2 m; 8000 kg⁻¹m⁻¹; 9 lần/h (QCVN 04, chung cư) | [QC13] tr. 10–11; FP `m6bd540673` |
| `en12101_6_ro_ri.json` | 0,83; R 2 / 1,6; Bảng A.2, A.3 (0,01/0,02/0,03/0,06 m²), A.4 cửa sổ, A.5 tường, A.6 sàn; QS = 1,5·QDC; +15 % ống; 100 N; 60 Pa; tiêu chí Class A–F | [EN] Phụ lục A, 4.2–4.7, 15.2 |
| `ashrae_ong_gio.json` | ε Bảng 1 ch.34; hằng số Altshul 0,11 / 68 / 0,018 / 0,85 / 0,0028; 66,4; hệ số C0 phụ kiện thường dùng (cút 90°, tê, côn, miệng, van) | [ASH] ch.34 — C0 phải chép từ bảng ASHRAE, KHÔNG lấy từ Excel |
| `khi_hau_qcvn02.json` | t max / min trung bình tháng, gió tháng theo trạm | CHƯA CÓ (QCVN 02:2022/BXD) |

---

## 4. Soát Excel tham khảo (`D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel\`)

Đã đọc bằng openpyxl (công thức + số). Không chép, chỉ tóm logic.

### 4.1 `Bảng Tính Công Suất Quạt Hút Khói TCVN 5687.xlsx` (sheet "CÔNG SUẤT QUẠT", 6 công thức)
| Ô | Logic | Đánh giá | Lý do / căn cứ |
|---|---|---|---|
| G10 | G = 678,8·Pf·Y^1,5·Ks, Pf 12, Y 2,5 | ĐÚNG | H.3 [T5687] tr. 74 |
| G9 | Ks = 1,2 cho QUẠT hút | SAI | Ks 1,2 chỉ cho "hút tự nhiên kết hợp sprinkler"; quạt cơ khí Ks = 1,0 (tr. 74) — thừa 20 % |
| G12 | ρ = 5·0,102 = 0,51 | ĐÚNG | γ/g, H.3 |
| G15–G16 | số bể = 3500/1600 = 2,19 rồi nhân lưu lượng | SAI | số bể phải nguyên, mỗi bể A ≤ 1 600 m²; bật 1 bể (màn thật) hay mọi bể (giả định) theo D.7; nhân số lẻ không có nghĩa |
| G17 | chia đều cho 3 quạt, làm tròn nghìn | NGHI | không kể rò rỉ ống / van (SP7 7.5) |

### 4.2 `BANG_TINH_PCCC_TONG_HOP.xlsx` — sheet 4_Hut_khoi, 5_Thoat_khoi_TN, 6_Quat_ong_gio (bản đã có người sửa, ghi "mức kiểm")
| Sheet / ô | Logic | Đánh giá | Lý do |
|---|---|---|---|
| 4: D9 | Pf = 12 nếu sprinkler, còn lại kẹp 0,38√A trong 4–12 | ĐÚNG | H.4 |
| 4: D11 | Ks nhập 1 (ghi chú 1,2 cho tự nhiên + sprinkler) | ĐÚNG | tr. 74 |
| 4: D15 | số bể = ROUNDUP(A/1600) | ĐÚNG | sửa lỗi 4.1 |
| 4: D21 | Q_bù = 0,85·Q_khói (thể tích ở nhiệt độ khói) | NGHI | G.7.1 nói theo lượng (85–95 %), G.11–G.12 đổi ở nhiệt độ không khí: L_a = G/ρ_a nhỏ hơn 0,85·G/ρ_khói ⇒ thừa an toàn nhưng sai mô hình; G.7.1 vốn cho không gian thể tích lớn |
| 4: D28–D30 | n nội suy Bảng H.1, kẹp B; G1 nhà ở / công cộng, kẹp H | ĐÚNG | H.1, Bảng H.1 |
| 4: D31 | Q1 = G1/(6/9,81) | ĐÚNG | γ = 6 cho khói từ hành lang (tr. 75) |
| 4: D36–D41 | H.5 cài đúng như bản in (ρv² cả hai số hạng) | NGHI | nghi lỗi in TCVN (HK4); Ad nhập tay, không tính K1–K3 |
| 4: D38 | γv = 353/(273+t)·9,81 | ĐÚNG | gần đúng khí khô 1 atm |
| 4: D18 | hệ số dự phòng 1,1 | NGHI | không nguồn |
| 5: D19 | H1 = H/(1 + (A1/A2)²·ρ0/ρ1) | ĐÚNG | cân bằng khối lượng (sửa bảng cũ) |
| 5: D26 | v2 dùng ρ1 | ĐÚNG | dòng ra là khói |
| 5: D22 | mặt phẳng cân bằng > 2 m ⇒ "lớp khói không xuống dưới 2 m" | SAI | mặt phẳng trung hòa không phải biên dưới lớp khói (D.1.1 / D.8 cần mô hình lớp khói) |
| 5: D9, D10 | diện tích hữu hiệu = 85 % hình học | NGHI | không nguồn; khác hệ số lưu lượng Cd |
| 5: D31 | v bù < 6 m/s | ĐÚNG | QCVN 06 D.14.5 [QC06] tr. 89 |
| 6: H16 | Swamee–Jain thay Altshul–Tsal | ĐÚNG (phương pháp khác) | sai khác nhỏ; ASHRAE dùng Altshul–Tsal (21) |
| 6: D10, D11, D12 | phụ kiện 30 %, 40 Pa miệng, an toàn 1,1 | NGHI | quy ước công ty, không nguồn; phải tính C0 từng phụ kiện |
| 6: D9 | ρ = 1,2 cho khói | NGHI | khói nóng ρ nhỏ hơn: Δp thực nhỏ hơn (thiên an toàn) nhưng lưu lượng thể tích quạt phải ở nhiệt độ khói |
| 6: D33 | vận tốc ống ≤ 20 m/s | NGHI | không có ngưỡng trong QCVN / TCVN đã đọc |

### 4.3 `Bảng Tính Cột Áp Quạt Hút Khói Ashrae.xlsm` (sheet "Tính cột áp Quạt", 83 công thức)
| Ô | Logic | Đánh giá | Lý do |
|---|---|---|---|
| L (Dh) | 4A/P | ĐÚNG | ASHRAE (24) |
| M (Re) | 66,4·Dh·V | ĐÚNG | (23), không khí chuẩn; khói nóng ν lớn hơn |
| O, P (f) | Altshul–Tsal + hiệu chỉnh 0,85f' + 0,0028 | ĐÚNG | (21) [ASH] tr. 794 |
| U (Δpf) | 1000·f·L·ρV²/(2Dh) | ĐÚNG | (19) |
| Q (pv) | 1,204·V²/2 | ĐÚNG | không khí 20 °C |
| R (C0) | nhập tay 0,27 / 0,28 / 1,55; R ống thẳng 1,55 vô nghĩa | NGHI | C0 phải tra bảng phụ kiện ASHRAE theo kích thước |
| T30, T31 | miệng gió, van 30 Pa nhập tay | NGHI | catalogue, không ghi hãng / model |
| U41 | +10 % an toàn | NGHI | quy ước |
| U43 | lưu lượng 60 000 m³/h, cột áp 450 Pa nhập tay | SAI | không liên kết với đoạn ống (đoạn lớn nhất 20 000 m³/h); nhãn "CẤP KHÍ TƯƠI" cho bảng hút khói |
- Sheet "Fitting Local Resistance" (57 công thức): chưa soát chi tiết; nếu dùng phải đối chiếu bảng ASHRAE gốc.

### 4.4 `Bảng Tính Cột Áp Quạt Hút Khói.xlsx` (sheet "QUẠT 43000 (2)", 123 công thức)
| Ô | Logic | Đánh giá | Lý do |
|---|---|---|---|
| J (Pa/m) | nhập tay (tra đồ thị) | NGHI | không công thức, không ghi nguồn đồ thị |
| I (V) | gõ 20 m/s cho mọi đoạn dù ống chọn (F) lớn hơn tiết diện tính | SAI | ví dụ 18 000 m³/h ống 1300×700 cho V ≈ 5,5 m/s, không phải 20; tổn thất tính sai |
| B16 | khối 60 000 m³/h nhưng B16 = B17 + $A$3/7 (lấy A3 = 18 000 của khối khác) | SAI | tham chiếu nhầm khối (copy) |
| H53 | dùng B54 thay B53 | SAI | lệch dòng |
| N36, O36, N54 | lưu lượng = 75 760·(A/1600) | SAI | G (H.3) không tỷ lệ diện tích; trong A < 1 600 m² G là hằng theo Pf, Y |
| L4, L23… | phụ kiện 30 %, 40 Pa, ×1,1 | NGHI | quy ước |
| O4 | `=#REF!-#REF!` | SAI | ô lỗi; nhiều ô #DIV/0! do hàng trống |

### 4.5 `Bảng Tính Thoát Khói Tự Nhiên NFPA 204 (1).xlsx` (Sheet1, 41 công thức)
Không có nguyên văn NFPA 204 ⇒ đánh giá theo vật lý + chéo nội bộ.
| Ô | Logic | Đánh giá | Lý do |
|---|---|---|---|
| C11–C14 | Q = A·Q" (45 m² × 3 000 kW/m² = 135 MW) | NGHI | Q" và diện tích cháy chọn tùy ý; phải luận chứng theo hàng (FP `m583a2283c`, experience) |
| C41, C42 | chiều cao lửa L = −1,02D + 0,235Q^(2/5); z0 = 0,083Q^(2/5) − 1,02D | ĐÚNG (dạng Heskestad) | chưa đối chiếu NFPA |
| C43 | plume Heskestad 2 nhánh | NGHI | dạng quen thuộc; chưa đối chiếu nguyên văn |
| C44 | T = T0 + K·Qc/(cp·m), K 0,5 | NGHI | chưa đối chiếu |
| C46 | ΔT > 383 K ⇒ "thỏa thông gió tự nhiên" | NGHI | không thấy cơ sở; nhãn kết luận sai bản chất |
| C51 | Ava = **mv (m³/s)** / √(2·1,2²·g·T0ΔT/T²·d) | SAI | thứ nguyên: công thức lỗ thoát khói dùng lưu lượng KHỐI LƯỢNG (kg/s); dùng m³/s làm diện tích lớn ×1/ρk ≈ 2,4 lần; còn dùng 1,2 kg/m³ thay ρ ở T0 |
| C52, C53 | AV = Ava/0,55; M = (1 + (AV/1,5)·T0/T)^½ với "Ai = 1,5" | SAI | hệ số hiệu chỉnh lỗ cấp phải dùng tỷ số diện tích bình phương (Av·Cv/(Ai·Ci))², Ai là diện tích lỗ cấp thật; M = 3,5 vô lý |
| B62 | nhãn "2.8Hv =" in giá trị 4·Hv | SAI | lỗi nhãn |
| C37 | T0 = 10 °C | SAI | D.8 đòi điều kiện bất lợi nhất ⇒ nhiệt độ ngoài CAO (giảm sức đẩy nổi) |
| C78–C82 | G' = G/1 600 (kg/s/m²) × diện tích 3 600 m² | SAI | G (H.3) là cho một phòng / bể khói, không phải suất trên m² |
| C85, C90 | bù 85 %, v < 6 m/s | NGHI / ĐÚNG | 85 % (G.7.1) cho hệ cơ khí; 6 m/s đúng D.14.5 |

### 4.6 `Bảng Tính Thoát Khói Tự Nhiên Tính Toán Cơ Sở .xlsx` và `hút khói tự nhiên 2025 vip pro.xlsx` (Sheet1, 29 công thức; hai file giống nhau trừ 19 ô số liệu / nhãn)
| Ô | Logic | Đánh giá | Lý do |
|---|---|---|---|
| E8, E9 | ρ = 101325/(R·T) | ĐÚNG | khí lý tưởng |
| E5 | toàn không gian ở 300 °C | NGHI | H.3 cho 300 °C với khói thải từ hành lang / sảnh để dùng trong H.5, không phải nhiệt độ cả cột khí |
| E13, E14 | Z1 = Z/(1 + (A1/A2)²) | SAI | bỏ tỷ số ρ0/ρ1 (cân bằng thể tích thay vì khối lượng) |
| E23 | v2 dùng ρ0 (không khí ngoài) cho dòng khói ra | SAI | phải dùng ρ1 khói |
| E24 = E25 | Q bù = Q thoát (thể tích) — hệ quả hai lỗi trên | SAI | khối lượng phải bằng nhau, không phải thể tích |
| G16 | mặt phẳng cân bằng > 2 m ⇒ đạt D.8 | SAI | như 4.2 sheet 5 D22 |
| E10, E11 | diện tích hữu hiệu = 85 % | NGHI | không nguồn |
| H22 | v1 < 6 m/s | ĐÚNG | D.14.5 |
| G21 | Q thoát yêu cầu 3 000 m³/h nhập tay | NGHI | không liên kết H.3 |

---

## 5. Đề xuất cho plugin

### 5.1 Thứ tự làm (ít rủi ro nguồn trước, nhiều dữ liệu CAD trước)
1. **TN1, TN2, TN3, HK6, HK1** — kiểm tra hình học thuần QCVN 06 nguyên văn (không có công thức nghi vấn), tận dụng quét vùng: hành lang, cửa sổ, buồng thang, miệng hút. Giá trị thẩm định cao, ra ĐẠT / KHÔNG ĐẠT rõ.
2. **HK2, HK3, HK5, HK7** — lưu lượng khói TCVN 5687 Phụ lục H (đã đọc nguyên văn) + bù khí. Trước khi code: chép nguyên văn Phụ lục H, G.7 vào `01_TRI_THUC/06_CHONG_KHOI/tcvn5687-2024-phu-luc-h-g7.md` (đọc ảnh trang 71–76, lớp chữ PDF hỏng).
3. **HK9** — ống gió + quạt (ASHRAE ch.34 đã xác minh); hệ số C0 phải chép từ ASHRAE.
4. **TA2, TA3, TA1, TA4** — tăng áp: tiêu chí QCVN nguyên văn + công thức rò rỉ EN 12101-6 (tham khảo). Chặn bởi quyết định người dùng: cách hiểu D.11 b) cửa mở; 50 Pa (QCVN) vs 150 Pa (TCVN).
5. **HK4, TN5, TA5, HK8 phần tính** — cuối cùng, sau khi có bản gốc Nga cho H.5, NFPA 204 / 92, QCVN 02:2022, xác nhận hiệu lực QCVN 13:2018.

### 5.2 Dữ liệu CAD cần quét (dùng hàm trong `B_api_quet_vung.md`)
| Dữ liệu | Dùng cho | Cách lấy |
|---|---|---|
| Polyline phòng / hành lang / sảnh: diện tích, chu vi, chiều dài theo đoạn chữ nhật, tường nào là tường ngoài | HK1, HK3, HK6, TN1, TN2, HK8 | vùng phòng có sẵn (`07_KIEN_TRUC/cad/NhanVung.cs`, `DienTichDaGiac` dòng 2435) |
| Block cửa đi: bề rộng cánh, số cánh, chiều mở, phòng hai bên (ra buồng thang / ra ngoài / qua khoang đệm) | HK2, HK4 (A1/A2/A3), TA1–TA4 | block + thuộc tính; chiều cao cửa thường không có → nhập |
| Block cửa sổ / lam / cửa trời: bề rộng phần mở, diện tích, cao độ mép dưới / trên | TN1–TN3, TN5, TN6, HK7 | thuộc tính hoặc bảng nhập theo mã cửa |
| Block miệng hút khói, miệng cấp khí bù, van khói | HK6, HK7 (1,5 m đứng), HK9 | mã thiết bị trong `03_DU_LIEU/vat_tu.json` |
| Đường màn ngăn khói (layer riêng) | HK3 chia bể khói, D.7 | line / polyline cắt vùng phòng |
| Polyline ống gió + text kích thước; đỉnh gãy, nhánh | HK9 | đồ thị ống như phần ống sprinkler (`10_THUY_LUC`) |
| Buồng thang, khoang đệm: polyline phủ bì, diện tích; số tầng, cao tầng | TN3, TN4, TA1, TA2 | khung tầng + nhập |
| Cao độ trần, chiều cao không gian, mặt cắt | HK3 (Y, màn), TN5 | nhập (mặt bằng không có) |

### 5.3 Nút "?" cho mỗi phép tính
Nội dung lấy từ mục 2 (công thức + nguồn + ĐẠT); với HK4, TA1, TA4, TN5 phải hiện dòng cảnh báo nguồn (nghi lỗi in / tiêu chuẩn tham khảo / chưa có nguyên văn).

### 5.4 Việc cần người dùng quyết
1. Áp dư tối đa trên cửa lối ra: 50 Pa (QCVN 06 D.12 d) hay cho phép 150 Pa (TCVN 5687 7.14 d) — đề xuất 50 Pa.
2. N2 trường hợp cửa tầng cháy mở (D.11 b): tiêu chí lưu lượng nào.
3. Có cho dùng EN 12101-6:2005 làm "tiêu chuẩn áp dụng" cho phần rò rỉ không (bản 2005, nghi đã bị EN 12101-13:2022 thay).
4. Gửi bản NFPA 204, NFPA 92, QCVN 02:2022, bản gốc Nga phương pháp tính khói nếu có.
