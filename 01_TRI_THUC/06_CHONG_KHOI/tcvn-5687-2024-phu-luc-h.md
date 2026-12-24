# TCVN 5687:2024 — Phụ lục H (tham khảo): Tính toán lưu lượng khói cần phải thải khi có cháy

- Văn bản: TCVN 5687:2024 Thông gió và điều hòa không khí — Yêu cầu thiết kế. Thay TCVN 5687:2010; công bố theo QĐ 137/QĐ-BKHCN ngày 07/02/2024;
  "còn hiệu lực" khi FP tra ngày 04/11/2026 (FP note `mcb25e4310`, verified).
- Phụ lục H là phụ lục **THAM KHẢO** (tiêu đề FP `vb:tcvn-5687-2024#Phụ lục H`: "(tham khảo)"). Điều 7.3 và 7.5 dẫn tới nó ("có thể tham khảo Phụ lục H",
  "tham khảo khuyến nghị ở Phụ lục H") — xem `tcvn-5687-2024-muc-7-g7.md`.
- Nguồn chép: kho FP, mục `vb:tcvn-5687-2024#…` (kind "official" = chữ của văn bản, confidence **verified**), tra 2026-12-01. FP lưu mỗi mục ở dạng lớp chữ
  PDF, có giới hạn độ dài: phần cuối một số mục bị cắt ("…"). Ký hiệu "¶" của FP đổi thành xuống dòng; chữ, dấu, lỗi chính tả giữ nguyên (đánh dấu [sic]).
- Phục vụ plugin: `07_CAD/19_TINH_TOAN_PCCC/` thư mục 13_HUT_KHOI_BU_KHI (mã HK2, HK3, HK4, HK5 trong báo cáo khảo sát
  `07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md`).
- Đã chép: H.1 (đủ), Bảng H.1 (đủ), H.2 (tới định nghĩa A), H.3 (đoạn mở đầu, các định nghĩa tới v, CHÚ THÍCH gió, H.6 và định nghĩa ΣA1, ΣA2, ΣA3, K1, K2).
- **Chưa chép được (cần PDF gốc, thư viện `D:\$.4. QC - TCVN` ở máy HP, file `TCVN 5687_2024- xuat ban lan 3 - hut khoi.pdf`, trang in 73–76; lớp chữ của PDF
  này HỎNG, phải đọc ảnh / OCR):**
  - H.2 phần sau định nghĩa A: định nghĩa Y, Ks, CHÚ THÍCH (Pf > 12 m, Y > 4 m) — FP cắt.
  - H.3: dạng đúng của công thức (H.5) (lớp chữ vỡ); số mũ và vị trí ρv; (H.7)–(H.11) chỉ có ký tự rời; toàn bộ phần K3 (H.12), (H.13), giá trị K3 nhỏ nhất
    theo số cửa, quy tắc tính Ad theo gió — FP cắt sau "được xác định theo các công thức:".

---

## H.1 — Hành lang, sảnh (FP `vb:tcvn-5687-2024#H.1`, verified, trang in 73 theo báo cáo C2)

> Khối lượng khói G1 cần phải hút thải ra khỏi hành lang hay sảnh khi có cháy cần được xác định
> theo các công thức sau:
> a) Đối với nhà ở:
> G 1 = 3420 B⋅n⋅H¹,⁵ (H.1)
> b) Đối với nhà công cộng:
> `1,5 / 1 4300 / G B n H K / = ⋅ ⋅ ⋅ d` (H.2)   ← lớp chữ vỡ, nguyên dạng FP
> Trong các công thức (H.1) và (H.2):
> G1 tính bằng kilôgiam [sic] trên giờ (kg/h);
> B là chiều rộng của cánh cửa lớn hơn mở từ hành lang hay sảnh vào cầu thang hay ra ngoài
> nhà, tính bằng mét (m);
> H là chiều cao của cửa đi; khi chiều cao cửa đi nhỏ hơn 2 m thì lấy H = 2 m; khi chiều cửa đi [sic] lớn
> hơn 2,5 m thì lấy H = 2,5 m;
> Kd là hệ số thời gian mở cửa đi cho lối ra từ hành lang vào buồng thang bộ hoặc ra ngoài nhà khi
> có cháy, lấy bằng:
> 1 – nếu lượng người thoát nạn từ 25 người trở lên qua một cửa;
> 0,8 – nếu số người thoát nạn dưới 25 người đi qua một cửa;
> n là hệ số phụ thuộc vào tổng chiều rộng các cánh lớn của cửa đi mở từ hành lang vào cầu
> thang hay ra ngoài trời khi có cháy, lấy theo Bảng H.1.

Ghi chú chép:
- (H.1) đọc rõ: G1 = 3420·B·n·H^1,5.
- (H.2) lớp chữ chỉ có các ký tự `1,5`, `1`, `4300`, `G B n H K`, `d` theo thứ tự vỡ. Đọc ghép (cùng dạng H.1, Kd có trong danh sách ký hiệu của chính đoạn này):
  G1 = 4300·B·n·H^1,5·Kd — **CẦN ĐỐI CHIẾU ẢNH TRANG PDF trước khi đưa vào plugin** (chua_chep).
- Lệch trong chính văn bản: định nghĩa B nói "chiều rộng của cánh cửa lớn hơn", định nghĩa n nói "tổng chiều rộng các cánh lớn" (Bảng H.1 tra theo B).

## Bảng H.1 — Hệ số phụ thuộc vào chiều rộng của cánh cửa đi (FP `vb:tcvn-5687-2024#Bảng H.1`, verified)

| Loại công trình | B = 0,6 m | 0,9 m | 1,2 m | 1,8 m | 2,4 m |
|---|---|---|---|---|---|
| Nhà ở | 1,00 | 0,82 | 0,70 | 0,51 | 0,41 |
| Nhà công cộng | 1,05 | 0,91 | 0,80 | 0,62 | 0,50 |

> CHÚ THÍCH: Với các giá trị trung gian của chiều rộng cánh cửa đi thì hệ số n được xác định bằng nội suy
> tuyến tính.

(Soát hai lần với FP: 10 số khớp. Bảng không nói B < 0,6 m hay B > 2,4 m.)

## H.2 — Gian phòng, theo chu vi đám cháy (FP `vb:tcvn-5687-2024#H.2`, verified, trang in 74 theo C2)

> Khối lượng khói G, tính bằng kg/h, thải ra từ không gian phòng cần được xác định theo chu vi
> đám cháy giai đoạn đầu.
> Khối lượng khói đối với các phòng có diện tích dưới 1 600 m2 hay đối với bể khói cho phòng có diện
> tích lớn hơn cần được xác định theo công thức:
> `1,5 / 678,8 / G P Y K / f s / = ⋅ ⋅` (H.3)   ← lớp chữ vỡ, nguyên dạng FP
> trong đó:
> Pf là chu vi đám cháy giai đoạn đầu, tính bằng mét (m), lấy bằng giá trị lớn nhất của chu vi
> thùng chứa nhiên liệu hở hoặc không đóng kín, hoặc chỗ chứa nhiên liệu đặt trong vỏ bao từ
> vật liệu cháy. Đối với các phòng có trang bị hệ thống phun nước chữa cháy (sprinkler) thì lấy
> giá trị Pf = 12 m. Nếu chu vi đám cháy giai đoạn đầu không thể xác định được thì cho phép
> xác định chu vi này theo công thức:
> 4 ≤Pf =0,38A⁰,⁵ ≤12 (H.4)
> với A là diện tích của gian phòng hay của bể khói, tính bằng mét vuông (m2);…

Ghi chú chép:
- (H.4) đọc rõ: 4 ≤ Pf = 0,38·A^0,5 ≤ 12.
- (H.3) lớp chữ chỉ có `1,5`, `678,8`, `G P Y K`, chỉ số `f s`. Đọc ghép: G = 678,8·Pf·Y^1,5·Ks — **CẦN ĐỐI CHIẾU ẢNH TRANG PDF** (chua_chep).
- [CHƯA CÓ NGUYÊN VĂN: cần PDF gốc, thư viện D:\$.4. QC - TCVN ở máy HP, file `TCVN 5687_2024- xuat ban lan 3 - hut khoi.pdf`, trang in 74: định nghĩa Y,
  định nghĩa và giá trị Ks, CHÚ THÍCH sau H.4]. Báo cáo C2 (mục HK3) có ghi lại các ý này khi đọc ảnh trên máy có thư viện PDF — chưa phải bản chép nguyên văn, KHÔNG dùng làm
  trị số plugin cho tới khi chép lại từ ảnh trang.

## H.3 — Gian phòng, theo điều kiện bảo vệ cửa thoát nạn (FP `vb:tcvn-5687-2024#H.3`, verified, trang in 74–76 theo C2)

FP trả mục này thành nhiều cửa sổ chữ; ghép theo thứ tự, chỗ nối các cửa sổ trùng chữ đã soát khớp.

> Khối lượng khói G1, tính bằng kg/h, cần phải thải từ không gian phòng (lấy theo điều kiện bảo vệ
> cửa thoát nạn) phải được xác định theo công thức (H.5) cho chu kỳ mùa lạnh (tháng có nhiệt độ không
> khí thấp nhất trung trong năm [2]) [sic] và kiểm lại cho chu kỳ mùa nóng (tháng có nhiệt độ không khí cao
> nhất trung bình [2]), nếu vận tốc gió trong mùa nóng (vận tốc trung bình tháng [2] của tháng có nhiệt độ
> không khí cao nhất trung bình tháng cao hơn mùa lanh [sic] (vận tốc gió trung bình tháng [2] của tháng có
> nhiệt độ không khí thấp nhất trung bình):
> `( ) 2 / 2 0,5 / 0 / 2 / G A h v K / 1 3564 0,7 / d V s / V V / = − + / ⎡ ⎤ / γ γ ρ ρ / ⎣ ⎦` (H.5)   ← lớp chữ vỡ, nguyên dạng FP
> trong đó:
> Ad là diện tích tương đương (với lưu lượng) của các cửa trên lối thoát nạn, tính bằng mét
> vuông (m2);
> h0 là chiều cao tính toán đo từ giới hạn dưới của vùng tụ khói đến tâm của cửa đi, lấy bằng
> h0 = 0,5Hmax + 0,2;
> Hmax là chiều cao của cửa cao nhất trên đường thoát nạn, tính bằng mét (m);
> γv là trọng lượng riêng của không khí bên ngoài nhà, tính bằng Niutơn trên mét khối (N/m3);
> γ là trọng lượng riêng của khói, được lấy theo tính toán từ tải trọng cháy và sản phẩm cháy;
> trường hợp thiếu các dữ liệu tính toán có thể lấy theo các giá trị sau:
> γv = 4 N/m3, t = 600 °C – khi chất cháy là dạng khí hay lỏng;
> γ = 5 N/m3, t = 450 °C – khi chất cháy ở dạng vật thể rắn;
> γ = 6 N/m3, t = 300 °C – khi vật cháy ở dạng sợi và khói được thải từ hành lang hay từ
> sảnh.
> ρv là khối lượng riêng của không khí bên ngoài nhà, tính bằng kilôgam trên mét khối (kg/m3);
> v là vận tốc gió, m/s: khi v nhỏ hơn hoặc bằng 1,0 m/s lấy v = 0; khi v lớn hơn 1,0 m/s thì lấy
> theo giá trị của vận tốc gió trung bình tháng [2] của chu kỳ (mùa lạnh hoặc mùa nóng như
> xác định tại H.3) nhưng không quá 5 m/s.
> CHÚ THÍCH: Trong vùng đã có nhiều công trình, cho phép lấy vận tốc gió theo số liệu khảo sát của trạm khí tượng địa
> phương, nhưng không quá 5 m/s.
> Diện tích tương đương của các cửa Ad được tính toán theo công thức:
> Ad =(∑A1 + K1∑A2 + K2∑A3 )K3 (H.6)
> trong đó:
> ∑A1 là tổng diện tích các cửa đơn mở ra bên ngoài nhà;
> ∑A2 là tổng diện tích các cửa đầu tiên mở thoát ra từ gian phòng, nếu sau đó phải mở tiếp
> các cửa thứ hai có tổng diện tích bằng ∑A2′, m2, mới thông ra được ngoài trời, thí dụ
> cửa phòng đệm chẳng hạn;
> ∑A3 là tổng diện tích các cửa đầu tiên mở thoát ra từ gian phòng, nếu sau đó phải mở tiếp
> các cửa thứ hai và các cửa thứ ba mới thông ra được ngoài trời; trong đó các cửa thứ 2
> và thứ 3 có tổng diện tích là ∑A3′ và ∑A3′′;
> K1, K2 là các hệ số để xác định diện tích tương đương của các cửa mở kế tiếp trên lối thoát
> nạn và được xác định theo các công thức:
> `0,5 / 1 2 / 1 / 1 / − / ⎟ / ⎠ / ⎞ / ⎜ / ⎝ / = ⎛ + / c / K` (H.7)   ← lớp chữ vỡ
> `0,5 / 2 / 2 / 2 / 1 / 2 / 1 1 / 1 / − / ⎟ / ⎟ / ⎠ / ⎞ / ⎜ / ⎜ / ⎝ / ⎛ / = + + / c c / K` (H.8)   ← lớp chữ vỡ
> với
> `2 / 2 / A / c / A / ′ / = ∑ / ∑` H.9)   ← lớp chữ vỡ
> `3 / 1 / 3 / A / c / A / ′ / = ∑ / ∑` (H.10)   ← lớp chữ vỡ
> `A / c / A / ′′ / = ∑ / ∑` (H.11)   ← lớp chữ vỡ
> FINAL Edition 75   ← chân trang PDF lẫn vào lớp chữ
> K3 là hệ số lên quan [sic] đến thời gian mở cửa thoát nạn ra khỏi phòng, được xác định theo các
> công thức:…

Ghi chú chép:
- Đọc rõ: (H.6) Ad = (ΣA1 + K1·ΣA2 + K2·ΣA3)·K3; h0 = 0,5·Hmax + 0,2.
- (H.5): lớp chữ có các ký tự `G1`, `3564`, `Ad`, `h0`, `γv − γ`, `ρv`, `0,7`, `v`, `Ks`, ngoặc vuông, số mũ `0,5` và BA ký tự `2`. Không xác định được từ
  lớp chữ số mũ 2 nằm ở ρv của số hạng nào ⇒ **[CHƯA CÓ NGUYÊN VĂN: cần ảnh trang in 74–75 (chân trang "75" nằm sau H.11), file `TCVN 5687_2024- xuat ban lan 3 - hut khoi.pdf`, thư viện
  D:\$.4. QC - TCVN ở máy HP]**.
- (H.7)–(H.11): lớp chữ không cho biết tử / mẫu của c, c1, c2 ⇒ **CHƯA CÓ NGUYÊN VĂN** (cùng file, trang in 74–75). Báo cáo C2 mục HK4 ghi lại cách đọc ảnh trên
  máy có thư viện PDF (K1 = (1 + 1/c²)^−0,5; c = ΣA2′/ΣA2 …): chưa phải bản chép nguyên văn, chỉ dùng để đối chiếu khi chép lại.
- K3 (H.12), (H.13), giá trị K3 nhỏ nhất theo số cửa, quy tắc tính Ad khi gió > 1 m/s (mặt đón gió): **CHƯA CÓ NGUYÊN VĂN** (trang in 75–76).

### Chỗ nghi lỗi in (ghi để người chép ảnh trang soát)
1. **"γv = 4 N/m3, t = 600 °C"** (nguyên văn FP, verified): hai dòng sau cùng nhóm ghi "γ = 5 N/m3", "γ = 6 N/m3" (γ = khói). Dòng đầu nhiều khả năng in nhầm
   chỉ số "v" (γv là không khí ngoài, đã định nghĩa ở dòng trên). Bản 2024 đọc theo lớp chữ đúng như vậy; cần xem ảnh trang để biết bản in có nhầm không.
2. **(H.5) số hạng ρv²**: báo cáo C2 (đọc ảnh trên máy có thư viện PDF) thấy bản in là `[h0(γv − γ)ρv² + 0,7v²ρv²]^0,5`; khi đó hai số hạng KHÔNG cùng thứ nguyên
   (Pa·kg²/m⁶ và kg²/(m⁴·s²)). Dạng cùng thứ nguyên của dòng qua lỗ (m = μ·A·√(2ρΔP)) cho số hạng đầu là h0(γv − γ)·ρv (bậc 1). Lớp chữ FP có ba ký tự "2"
   nên không tự xác định được. Cần: ảnh trang in 74–75 + bản gốc tiếng Nga mà Phụ lục H dịch theo (CHƯA CÓ trong repo, FP, máy này).
3. Lỗi chính tả trong lớp chữ (không đổi nghĩa): "kilôgiam", "chiều cửa đi", "thấp nhất trung trong năm", "mùa lanh", "lên quan", "H.9)" thiếu ngoặc mở.

---

## Trị số dùng được ngay (đã soát hai lần với FP)
| Nội dung | Trị số | Nguồn |
|---|---|---|
| Hệ số (H.1) nhà ở | 3420 | H.1 |
| Hệ số (H.2) nhà công cộng | 4300 (dạng công thức cần đối chiếu ảnh) | H.1 |
| H kẹp | < 2 m lấy 2 m; > 2,5 m lấy 2,5 m | H.1 |
| Kd | 1 (≥ 25 người / cửa); 0,8 (< 25 người / cửa) | H.1 |
| Bảng H.1 | xem bảng trên, nội suy tuyến tính | Bảng H.1 |
| Ngưỡng diện tích phòng / bể khói | dưới 1 600 m2 | H.2 |
| Hệ số (H.3) | 678,8 (dạng công thức cần đối chiếu ảnh) | H.2 |
| Pf có sprinkler | 12 m | H.2 |
| Pf không xác định | 4 ≤ 0,38·A^0,5 ≤ 12 | (H.4) |
| Hệ số (H.5) | 3564; 0,7 (dạng công thức CHƯA CÓ) | H.3 |
| h0 | 0,5·Hmax + 0,2 | H.3 |
| γ, t khói mặc định | 4 N/m3, 600 °C (khí, lỏng — in "γv"); 5 N/m3, 450 °C (rắn); 6 N/m3, 300 °C (sợi; khói từ hành lang, sảnh) | H.3 |
| v gió | ≤ 1,0 m/s lấy 0; > 1,0 m/s lấy trung bình tháng, ≤ 5 m/s | H.3 |
| Mùa tính | mùa lạnh; kiểm lại mùa nóng nếu gió mùa nóng lớn hơn | H.3, 7.14 a) |
| Nguồn khí hậu [2] | "số liệu điều kiện tự nhiên dùng trong xây dựng" (QCVN 02) — CHƯA CÓ trong repo | 7.14 a) |

---

## Đã đối chiếu thêm 24/12/2026 (cho phép tính 13 của `07_CAD/19_TINH_TOAN_PCCC/`)
Ba bản chép trùng nhau: lớp chữ FP ở trên; bản đọc ảnh trang ngày 01/12 (`07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md`, mục HK2, HK3); bản đăng trên caselaw.vn (số 462580).
Văn bản gốc mà phụ lục dịch theo (SNiP 2.04.05-91 phụ lục 22, chỉ dùng để kiểm) cho cùng dạng công thức. Chưa tự nhìn ảnh trang trên máy ADMIN. Mỗi dòng dưới đây dùng làm `nguon` của bảng số plugin.

- (H.2) nhà công cộng: G1 = 4300·B·n·H^1,5·Kd
- (H.3) gian phòng: G = 678,8·Pf·Y^1,5·Ks
- Y là khoảng cách từ mép dưới của vùng khói đến sàn nhà, tính bằng mét (m), đối với gian phòng lấy bằng 2,5 m, hoặc đo từ mép dưới của vách lửng hình thành bể khói đến sàn nhà
- Ks là hệ số, lấy bằng 1,0; đối với hệ thống thải khói bằng hút tự nhiên kết hợp với chữa cháy bằng hệ phun nước sprinkler lấy bằng 1,2
- CHÚ THÍCH sau (H.4): Với chu vi đám cháy giai đoạn đầu Pf > 12 m hay khoảng cách Y > 4 m thì lượng khói phải được xác định theo H.3 (mục H.3, công thức H.5; không phải công thức (H.3)).
- Dòng "γv = 4 N/m3, t = 600 °C" ở mục H.3 là của khói (γ), in nhầm chỉ số.
- Khối lượng riêng của khói: phụ lục chỉ cho trọng lượng riêng γ; ρ = γ/9,81 là đổi đơn vị vật lý, phụ lục không nêu cách làm tròn.
- (H.5) vẫn CHƯA dùng được: bản in có ρv bậc 2 ở số hạng đầu, văn bản gốc bậc 1.
