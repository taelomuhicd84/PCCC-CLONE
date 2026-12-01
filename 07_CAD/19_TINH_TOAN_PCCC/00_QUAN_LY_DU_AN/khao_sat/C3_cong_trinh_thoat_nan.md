# C3 — Tri thức + công thức nhóm CÔNG TRÌNH: tải trọng cháy, khoảng cách PCCC, giao thông chữa cháy, thoát nạn

Khảo sát CHỈ ĐỌC, 2026-12-01. Phạm vi: thư mục phép tính `06_TAI_TRONG_CHAY`, `07_KHOANG_CACH_PCCC`, `08_GIAO_THONG_CHUA_CHAY`, `09_THOAT_NAN` của `19_TINH_TOAN_PCCC/`.
Quy ước dẫn nguồn: `đường_dẫn:dòng` tính từ gốc repo `1_TKPCCC/`. "docx QCVN 06" = `D:\$.4. QC - TCVN\QCVN 06 SỬA ĐỔI BỔ SUNG 10.2023.docx` (bản hợp nhất SĐ1:2023, chính là file nguồn của `01_TRI_THUC/.../qcvn06-dieu-*.md`); đã đọc bằng script `zipfile` + `document.xml`, bỏ run có gạch ngang (`w:strike`), CHƯA chép vào repo.
FP = kho MCP `fp` (id + mức tin cậy ghi kèm).

## 0. Kết luận chính

1. **Thoát nạn (09) và giao thông (08) đủ nguyên văn trong repo** để lập trình ngay: Phụ lục G đầy đủ (`02_DIEU_KHOAN/05_THOAT_NAN/PHU_LUC_G_QCVN06.md`), Điều 6 đầy đủ (`01_TRI_THUC/03_GIAO_THONG_CUU_NAN/qcvn06-dieu-6.md`), 3.2.8 và 3.3.2 nguyên văn (`MOD_tinh_toan_khoang_cach.md`). Các điều 3.2.5–3.2.7, 3.2.9, 3.3.5–3.3.6, 3.4.1 trong repo là **bản rút gọn** (tự ghi "rút gọn"), trị số khớp ghi chú FP `m5138f4aa3`, `m5b7c69a81`, `m4026b2257` (verified) nhưng câu cho nút **?** nên chép lại nguyên văn từ docx QCVN 06.
2. **Khoảng cách PCCC (07): Phụ lục E CHƯA có trong repo**, chỉ có bài học giáp ranh (`01_TRI_THUC/03_GIAO_THONG_CUU_NAN/giap-ranh-khoang-cach-pccc.md:2`) và 4.34 (`01_TRI_THUC/04_NGAN_CHAY_CHIU_LUA/qcvn06-dieu-4.md:96-97`). Đã đọc đủ Bảng E.1, E.2, E.3, E.4a, E.4b từ docx QCVN 06; FP có `vb:qcvn-06-2022#Bảng E.3` (verified, khớp docx) và một phần chú thích Bảng E.1 (`vb:qcvn-06-2022#Bảng E.1`). Phải chép Phụ lục E vào `01_TRI_THUC/04_NGAN_CHAY_CHIU_LUA/` bằng script trước khi đưa số vào plugin.
3. **Tải trọng cháy (06):** QCVN 06 Phụ lục C chỉ cho **ngưỡng** (C1 > 2 200; C2 1 401–2 200; C3 181–1 400; C4 1–180 MJ/m²; A/B: ΔP > 5 kPa, nhiệt độ bùng cháy ≤ / > 28 °C) và **luật xếp hạng nhà A–E theo tỉ lệ diện tích** (nguyên văn docx; FP `vb:qcvn-06-2022#Bảng C.1` verified). **Phương pháp tính** (g = Q/S, nhiệt trị vật liệu, điều kiện đặt vật liệu, công thức ΔP) nằm ở SP 12.13130.2009 = tài liệu [8] của QCVN 06: **CHƯA CÓ NGUYÊN VĂN** (không có trong repo, FP, thư mục D:). Lưu ý tên gọi: "B1–B4" người dùng nói là ký hiệu Nga В1–В4; QCVN 06 gọi **C1–C4**, cùng ngưỡng.
4. **Thời gian thoát nạn: QCVN 06 Phụ lục G KHÔNG có** phương pháp dòng người / tốc độ / thời gian (chỉ dùng "mật độ dòng người = N / diện tích đường thoát nạn" để tra bảng khoảng cách). Phương pháp tính nằm ở tài liệu [5] của QCVN 06 (Методика определения расчётных величин пожарного риска, МЧС Nga): **CHƯA CÓ NGUYÊN VĂN** → không làm trong đợt đầu.
5. **Excel:** file áp suất nổ có ít nhất 4 lỗi công thức chắc chắn (Z gõ tay = 0 ở sheet E.4, tham chiếu nhầm ô K2, ngoặc sai công thức E.10–E.12, IFERROR che lỗi ra ΔP = 0); file R15 đúng hình học nhưng dùng "< 250" trong khi QCVN 06 cho "≤ 250 m⁻¹" và không kiểm điều kiện "yêu cầu R 15"; BANG_TINH_PCCC_TONG_HOP không có sheet thoát nạn / khoảng cách / giao thông, và ghi sai "ngưỡng Am/V chưa có nguồn" (nguồn có: QCVN 06, đoạn ngay sau Bảng 4).
6. **Rủi ro tái dùng luật máy kiểm PDF:** `06_THAM_DINH_PDF/rules/qcvn06_2022_sd01_2023.yaml:52` (cửa EI30 nhà > 28 m) và `:236` (bản thang 0,7 m "chỗ làm việc đơn lẻ") áp các câu **đã bị gạch** trong SĐ1:2023 (theo `02_DIEU_KHOAN/05_THOAT_NAN/MOD_loi_ra_va_cua.md:91`, `MOD_cau_thang_buong_thang.md:50`). Không chép hai luật này sang plugin.

## 1. Nguồn đã tra và mức nguyên văn

| Chủ đề | Nguồn | Mức |
|---|---|---|
| Phụ lục G (G.1–G.3, Bảng G.1–G.9) | `02_DIEU_KHOAN/05_THOAT_NAN/PHU_LUC_G_QCVN06.md:5-215` | Nguyên văn (chép từ PDF SĐ 10.2023); dòng 217-223 là nhận xét Claude |
| 3.2.8 phân tán, 3.3.2 cách đo, thang loại 2 = 3H | `02_DIEU_KHOAN/05_THOAT_NAN/MOD_tinh_toan_khoang_cach.md:12-14, 28-34` | Nguyên văn |
| 3.2.5–3.2.7 số lối ra | `02_DIEU_KHOAN/05_THOAT_NAN/MOD_so_luong_loi_ra.md:4-31`; câu 3.2.6.1 nguyên văn trong `06_THAM_DINH_PDF/rules/qcvn06_2022_sd01_2023.yaml:117-122` | Rút gọn; FP `m5138f4aa3` verified |
| 3.2.1, 3.2.3, 3.2.10 lối ra, cửa | `02_DIEU_KHOAN/05_THOAT_NAN/MOD_loi_ra_va_cua.md:5-14, 24-25, 34-40` | Nguyên văn (người dùng cung cấp) |
| 3.2.9 kích thước lối ra; 3.2.13 lối ra khẩn cấp | `MOD_loi_ra_va_cua.md:86-91, 110-115` | Rút gọn; FP `m5b7c69a81` verified |
| 3.3.5 hành lang 60 m, 3.3.6 bề rộng hành lang | `02_DIEU_KHOAN/05_THOAT_NAN/MOD_hanh_lang_bao_che.md:11, 26-27` | Rút gọn; FP `m5b7c69a81` |
| 3.4.1–3.4.3 bản thang, chiếu thang | `02_DIEU_KHOAN/05_THOAT_NAN/MOD_cau_thang_buong_thang.md:50-52` | Rút gọn; FP `m4026b2257` verified |
| Điều 6 (đường, bãi đỗ xe, lối vào từ trên cao, bãi quay, 6.13) | `01_TRI_THUC/03_GIAO_THONG_CUU_NAN/qcvn06-dieu-6.md:17-123` | Nguyên văn (từ docx, bỏ chữ gạch); dòng 103-108 bãi quay = câu CŨ, chỉ tham khảo |
| Cách đọc tổng mặt bằng, bãi đỗ (quy trình) | `01_TRI_THUC/03_GIAO_THONG_CUU_NAN/so-bo-thiet-ke-pccc.md:7-36` | Quy trình, không phải quy chuẩn |
| 4.29, 4.32–4.35 (cháy lan, giữa các nhà) | `01_TRI_THUC/04_NGAN_CHAY_CHIU_LUA/qcvn06-dieu-4.md:76, 79-106` | Nguyên văn |
| Phụ lục C (Bảng C.1, hạng nhà A–E) | docx QCVN 06, Phụ lục C; FP `vb:qcvn-06-2022#Bảng C.1` (verified) | Có nguyên văn ngoài repo, CHƯA chép |
| Phụ lục E (E.1, E.2, E.3, E.4a, E.4b) | docx QCVN 06, Phụ lục E; FP `vb:qcvn-06-2022#Bảng E.3` (verified) | Có nguyên văn ngoài repo, CHƯA chép |
| Am/V ≤ 250 m⁻¹ cho thép không bọc khi yêu cầu R 15 | docx QCVN 06, đoạn ngay sau Bảng 4 (mục 2.6; số mục cần đối chiếu PDF) | Có nguyên văn ngoài repo |
| SP 12.13130.2009 (ΔP, g = Q/S, nhiệt trị, B1–B4) | không có (repo, FP, `D:\$.4. QC - TCVN\`); chỉ có bài viết thứ cấp `D:\$.4. QC - TCVN\1_ Cao Duy Khoi - Phân hạng nguy hiểm cháy nổ cho NSX có nguy cơ bụi nổ.pdf` | **CHƯA CÓ NGUYÊN VĂN** |
| Phương pháp thời gian thoát nạn | không có; QCVN 06 chỉ dẫn tài liệu [5] (danh mục tham khảo cuối docx) | **CHƯA CÓ NGUYÊN VĂN** |
| Tải trọng xe chữa cháy lên mặt đường / sàn | QCVN 06 6.2.9 không có số (`qcvn06-dieu-6.md:89`); FP `ma4ccc868b` TCVN 2737:2023 mục 8.6 (**secondary**) | Chỉ tham khảo |
| FP laws CSDL `pccc` | có 3.2.5 d (`loi_ra.phong.min2.duoi50_l_max`), 3.3.5 (`thoat_nan.do.khong_ngan_chay`) verified; KHÔNG có Phụ lục C, E, G, Điều 6 | Bổ trợ |

## 2. Dữ liệu CAD đọc được sẵn (quét vùng) và còn thiếu

| Có sẵn | Mã | Cho phép tính |
|---|---|---|
| Vùng phòng = polyline kín layer `PCCC_VUNG`, đặt tên + m² (`PCCC_KHUVUC`) | `07_CAD/10_TIEN_ICH/cad/TienIch.cs:128, 200-248`; hằng `LAYER_VUNG` `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs:23` | S phòng + tên → tra G.9 (09.1), hạng nhà (06.3) |
| Diện tích phòng bằng bấm điểm (mặt kín nhỏ nhất quanh điểm, ô cửa ≤ 3 m là ranh) `PCCC_DIENTICH` | `TienIch.cs:250-326`, lõi `VungTaiDiem` `NhanVung.cs:3317` | S phòng không cần vẽ trước |
| Vùng đường thoát nạn hatch ANSI31 layer `PCCC_THOAT_NAN`, in tổng m² | `TienIch.cs:599-641` | S đường thoát nạn → mật độ dòng người (09.4) |
| Tách vùng bằng đường cắt `PCCC_TACHVUNG` | `TienIch.cs:156-197` | chia khoang / phần nhà |
| Đổi đơn vị bản vẽ → mét, kiểm đơn vị | `07_CAD/05_NEN_TANG/cad/Lenh.cs:269, 301` | mọi phép đo |
| Diện tích đa giác, điểm trong đa giác | `NhanVung.cs:2435`; `07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs:129` | dùng lại |
| Logic phân tán ½D / ⅓D, ngưỡng 7 m; số lối ra 3.2.6 | `06_THAM_DINH_PDF/rules/qcvn06_2022_sd01_2023.yaml:100-166`, `06_THAM_DINH_PDF/pccc_checker/rules/checks.py:195, 257` | tham khảo khi viết C# |

Còn thiếu (phải viết mới, gom ở `05_NEN_TANG_TINH/`): (a) polyline **tuyến thoát nạn** (layer mới, vd `PCCC_TUYEN_TN`) → tổng chiều dài từng đoạn; (b) **cửa**: vị trí 2 mép + bề rộng thông thủy (nhận dạng cửa thuộc `07_KIEN_TRUC`, tri thức `07_CAD/01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md`; xem báo cáo B); (c) **đường chéo lớn nhất D** của đa giác = khoảng cách lớn nhất giữa 2 đỉnh; (d) **khoảng cách nhỏ nhất giữa 2 đa giác** (nhà–nhà, tường–ranh); (e) **chu vi, diện tích** đường bao nhà; (f) offset vùng (dải 2–10 m, 5/8/10 m) để vẽ kết quả.

## 3. Phép tính (khuôn: mục đích · đầu vào · công thức · bảng · tiêu chí · hình · thiếu)

### 06.1 Tải trọng cháy riêng g và hạng C1–C4 của gian phòng
- Mục đích: xếp hạng gian phòng sản xuất / kho (F5) không thuộc A, B. Bắt buộc khi nhà có F5 (hạng dùng cho bậc chịu lửa, khoang cháy Phụ lục H, khoảng cách E.2, Bảng G.3/G.4/G.7/G.8, QCVN 10 Bảng A.3).
- Đầu vào: [quét CAD: S gian phòng (vùng `PCCC_VUNG`)] / [nhập: danh mục vật liệu cháy + khối lượng Gᵢ (kg), nhiệt trị Qᵢ (MJ/kg) — mặc định từ JSON nhiệt trị khi có nguồn].
- Công thức: Q = Σ Gᵢ·Qᵢ (MJ); g = Q / S (MJ/m²). Căn cứ: phương pháp theo [8] SP 12.13130 (QCVN 06 Phụ lục C, đoạn "Phương pháp xác định các dấu hiệu để xếp hạng", docx) — **CHƯA CÓ NGUYÊN VĂN**. Các điểm phải đối chiếu khi có SP 12: S tối thiểu khi tính g, điều kiện vị trí đặt vật liệu (khoảng cách giữa các khu vật liệu, chiều cao phòng) để quyết định C2/C3, cách tính khi nhiều khu.
- Bảng: ngưỡng hạng (nguyên văn, docx QCVN 06 Bảng C.1; FP `vb:qcvn-06-2022#Bảng C.1` verified): "C1 - Có tải trọng cháy riêng lớn hơn 2 200 MJ/m2; C2 - … từ 1 401 MJ/m2 đến 2 200 MJ/m2; C3 - … từ 181 MJ/m2 đến 1 400 MJ/m2; C4 - … từ 1 MJ/m2 đến 180 MJ/m2". Hạng D, E theo mô tả chất (không số). Nhiệt trị vật liệu: **CHƯA CÓ NGUYÊN VĂN** (cần SP 12 phụ lục hoặc sổ tay SITIS-SPN-1 — tài liệu tham khảo của QCVN 06).
- Tiêu chí: xếp hạng theo khoảng g (không phải ĐẠT/KHÔNG ĐẠT).
- Hình: bảng vật liệu + g trên bản vẽ; tô màu vùng theo hạng C1–C4.
- Thiếu: SP 12.13130.2009 phụ lục về tải trọng cháy + bảng nhiệt trị.

### 06.2 Áp suất nổ dư ΔP và hạng A / B
- Mục đích: kiểm gian phòng có khí cháy, chất lỏng dễ cháy, bụi cháy. Ngưỡng nguyên văn (docx Bảng C.1): hạng A "chất lỏng dễ bắt cháy có nhiệt độ bùng cháy không lớn hơn 28 oC … áp suất nổ dư tính toán trong gian phòng vượt quá 5 kPa"; hạng B "… nhiệt độ bùng cháy lớn hơn 28oC … vượt quá 5 kPa".
- Đầu vào: [quét CAD: kích thước phòng → S, V (cao nhập)] / [nhập: chất, khối lượng / thể tích, nhiệt độ bùng cháy, hằng số Antoine, M, НКПР, nhiệt độ tính toán].
- Công thức (theo Excel, CHỜ đối chiếu SP 12 Phụ lục А, Е — **CHƯA CÓ NGUYÊN VĂN**): ΔP = (Pmax − P0)·m·Z·100 / (Vtd·ρ·Cct·Kn); Vtd = 0,8·V; Cct = 100/(1 + 4,84·β), β = nC + (nH − nX)/4 − nO/2; ρ = M / (V0·(1 + 0,00367·tp)); W = 10⁻⁶·η·√M·Pbh; m = W·F·T.
- Tiêu chí: ΔP > 5 kPa và t_bùng ≤ 28 °C → A; ΔP > 5 kPa và > 28 °C → B; ngược lại xét 06.1.
- Hình: không cần.
- Thiếu: SP 12.13130.2009 toàn bộ Phụ lục А, Б, Е và bảng hằng số chất. Đề xuất: **chưa làm** trong plugin; nút ? chỉ nêu ngưỡng QCVN 06.

### 06.3 Hạng nguy hiểm cháy nổ của NHÀ (A–E) theo tỉ lệ diện tích  ← làm được ngay
- Mục đích: hạng nhà cho Phụ lục H, E.2, Bảng 16. Căn cứ nguyên văn: docx QCVN 06 Phụ lục C, mục "Hạng nguy hiểm cháy và cháy nổ của nhà, công trình" (số mục C.x cần đối chiếu PDF); FP `vb:qcvn-06-2022#Phụ lục C` (verified, chỉ tiêu đề).
- Đầu vào: [quét CAD: S từng gian phòng (vùng)] / [nhập: hạng từng gian (từ 06.1, 06.2 hoặc chọn), gian có chữa cháy tự động không].
- Công thức: S_tổng = Σ S gian phòng; xét lần lượt:
  - A: S_A > 5 % S_tổng hoặc > 200 m²; miễn khi S_A ≤ 25 % S_tổng (≤ 1 000 m²) và các gian A có chữa cháy tự động.
  - B: không A; S_A+B > 5 % hoặc > 200 m²; miễn khi ≤ 25 % (≤ 1 000 m²) và có chữa cháy tự động.
  - C: không A, B; S_A+B+C1+C2+C3 > 5 % (10 % nếu không có gian A, B); miễn khi ≤ 25 % (≤ 3 500 m²) và có chữa cháy tự động.
  - D: không A, B, C; S_A+B+C1..C3+D > 5 %; miễn khi ≤ 25 % (≤ 5 000 m²) và gian A, B, C1–C3 có chữa cháy tự động.
  - E: còn lại.
  (Nguyên văn từng câu đã đọc ở docx; phải chép vào `01_TRI_THUC/` trước khi đưa vào nút ?.)
- Tiêu chí: ra hạng nhà; hiện từng điều kiện đúng / sai.
- Hình: bảng tổng diện tích theo hạng + tô màu vùng.
- Thiếu: số mục C.x (đánh số Word bị mất khi trích).

### 07.1 Khoảng cách PCCC giữa nhà ở / công cộng, và tới nhà sản xuất, kho (Bảng E.1)
- Mục đích: 4.34 (nguyên văn `01_TRI_THUC/04_NGAN_CHAY_CHIU_LUA/qcvn06-dieu-4.md:96-97`): "Phải bảo đảm khoảng cách phòng cháy chống cháy giữa các nhà (quy định tại E.1 và E.2 trong Phụ lục E) hoặc … theo đường ranh giới (… E.3 …)".
- Đầu vào: [quét CAD: 2 polyline đường bao tường ngoài 2 nhà → d_thực = khoảng cách thông thủy nhỏ nhất; cấu kiện cháy vươn > 1 m (nếu vẽ)] / [nhập: bậc chịu lửa + cấp S của 2 nhà, loại nhà thứ nhất (dân dụng / SX-kho), tường đối diện đặc không cửa sổ?, tường ngăn cháy loại 1?, mái vật liệu cháy / khung-tấm bậc V?].
- Công thức: d_yc = E.1[nhà 1][nhà 2]; × 0,8 khi đủ điều kiện CHÚ THÍCH 2 (tường đặc, bậc I–IV, S0/S1, hoàn thiện ≥ Ch1, mái Ch1 và LT1); × 1,2 khi CHÚ THÍCH 3; không quy định khi CHÚ THÍCH 4 (tường ngăn cháy loại 1) hoặc CHÚ THÍCH 5 (tổng diện tích đất ≤ diện tích tầng cho phép một khoang cháy, Phụ lục H). Gara tính như kho, nhà hành chính – phụ trợ trong cơ sở công nghiệp tính như nhà công cộng (CHÚ THÍCH dưới E.1).
- Bảng (docx QCVN 06 Bảng E.1, m; cột = nhà thứ hai: I,II,III S0 | II,III S1 | IV S0,S1 | IV,V S2,S3):
  - Nhà ở + công cộng: I,II,III S0: 6 | 8 | 8 | 10 · II,III S1: 8 | 10 | 10 | 12 · IV S0,S1: 8 | 10 | 10 | 12 · IV,V S2,S3: 10 | 12 | 12 | 15.
  - Nhà sản xuất, kho: I,II,III S0: 10 | 12 | 12 | 12 · II,III S1: 12 | 12 | 12 | 12 · IV S0,S1: 12 | 12 | 12 | 15 · IV,V S2,S3: 15 | 15 | 15 | 18.
  - Chú thích 2–5: FP `vb:qcvn-06-2022#Bảng E.1` (verified) khớp docx.
- Tiêu chí: d_thực ≥ d_yc → ĐẠT. Không đạt → gợi ý E.3 (07.3) hoặc tường ngăn cháy loại 1.
- Hình: vẽ đoạn đo d_thực giữa 2 đường bao (ghi số), vẽ offset d_yc quanh nhà đang xét (vùng cấm, tô đỏ nhạt).
- Thiếu: chép Phụ lục E vào repo.

### 07.2 Khoảng cách giữa các nhà trong một cơ sở công nghiệp (Bảng E.2)
- Đầu vào: như 07.1 + hạng nhà (06.3).
- Bảng (docx Bảng E.2, m; cột = nhà kia: [I, II; III, IV S0] | [III S1] | [III S2,S3; IV S1–S3; V]): hàng 1 [I, II; III, IV S0]: hạng D, E không quy định, hạng A, B, C 9 | 9 | 12 · hàng 2 [III S1]: 9 | 12 | 15 · hàng 3: 12 | 15 | 18. Chú thích 2: không quy định khi tổng sàn 2 nhà bậc III, IV ≤ diện tích tầng một khoang cháy; tường cao/rộng hơn là tường ngăn cháy loại 1; bậc III có tường đối diện ngăn cháy loại 2 với lỗ mở chèn cửa / van ngăn cháy loại 2. (Chú thích 3 của hàng 1 bị cắt trong bản trích → đối chiếu PDF.)
- Tiêu chí, hình: như 07.1.
- Thiếu: chú thích 3 Bảng E.2.

### 07.3 Khoảng cách theo đường ranh giới: GHCL tường ngoài (E.3) và lỗ mở không bảo vệ (E.4a/E.4b)
- Mục đích: công trình sát ranh đất / tim đường quy ước. Bài học người dùng: khoảng cách đo từ **tường công trình**, không từ ranh đất (`giap-ranh-khoang-cach-pccc.md:6`); phương án thay E60 chỉ hợp lệ khi kính cường lực ≥ 6 mm **kết hợp** sprinkler ≤ 2 m, ≤ 0,5 m (`giap-ranh-khoang-cach-pccc.md:2`, 4.35 b `qcvn06-dieu-4.md:101`).
- Đầu vào: [quét CAD: polyline tường ngoài từng mặt + polyline ranh / tim đường quy ước → d từng đoạn; chiều dài đoạn tường; block cửa sổ / cửa trên đoạn → bề rộng lỗ mở] / [nhập: chiều cao tường mặt đó (mặc định cao nhà), chiều cao lỗ mở, nhóm F (karaoke/vũ trường F2.1, F3.1, F3.2, F5 hạng), có chữa cháy tự động].
- Công thức: A_tường = L·H; A_lỗ = Σ bᵢ·hᵢ (lỗ không được bảo vệ: cửa không phải cửa ngăn cháy, phần tường GHCL thấp hơn, bề mặt vật liệu ≥ Ch1, LT1 — CHÚ THÍCH E.3); GHCL_yc = E.3[nhóm][d]; nếu GHCL_yc ≠ 0: p_cp = E.4a|E.4b[d][A_tường] (nội suy tuyến tính, chú thích E.4), × 2 nếu có chữa cháy tự động; kiểm A_lỗ / A_tường ≤ p_cp.
- Bảng: E.3 (docx; FP `vb:qcvn-06-2022#Bảng E.3` verified): d ≤ 1,5 | 1,5–3 | 3–9 | > 9 m → nhóm F3.1, F3.2, karaoke/vũ trường F2.1, F5 hạng C: E 120 | E 60 | 0 | 0 (E.4a); F5 hạng A, B: E 180 | E 120 | E 60 | 0 (E.4a); còn lại: E 60 | E 60 | 0 | 0 (E.4b). E.4a, E.4b: lưới 19 cột diện tích tường (9 … ≥ 1 860 m²) × hàng d (0; 0,9; 1,2 … 9,0; > 9,0 với E.4a; tới > 3,0 với E.4b), đã đọc đủ ở docx.
- Tiêu chí: tường đạt GHCL_yc (hoặc giải pháp 4.35 b cho ô cửa ≤ E 60) và tỉ lệ lỗ mở ≤ p_cp → ĐẠT. Phải kiểm thêm 4.32, 4.33 (CHÚ THÍCH E.3).
- Hình: dải màu offset từ ranh 1,5 / 3 / 9 m; tô đỏ đoạn tường cần E 60/E 120; nhãn % lỗ mở.
- Thiếu: docx Bảng E.4b hàng d = 2,4 m, cột 14 m² ghi "2.5" (nghi lỗi gõ của 25) → đối chiếu PDF trước khi nhập JSON.

### 07.4 (ngoài kế hoạch, đề xuất số kế tiếp) Thép không bọc khi yêu cầu R 15: hệ số tiết diện Am/V
- Căn cứ nguyên văn (docx QCVN 06, đoạn ngay sau Bảng 4): "Khi giới hạn chịu lửa tối thiểu của các cấu kiện được yêu cầu là R 15 (RE 15, REI 15) thì cho phép sử dụng các kết cấu thép không bọc bảo vệ nếu giới hạn chịu lửa của chúng theo kết quả thử nghiệm hoặc theo tính toán từ R 8 trở lên, hoặc hệ số tiết diện Am/V nhỏ hơn hoặc bằng 250 m-1. CHÚ THÍCH: Hệ số tiết diện Am/V xác định theo ISO 834-10 hoặc các tiêu chuẩn tương đương."
- Công thức (chữ I lộ lửa 4 mặt): Am = 4b + 2h − 2tw; A = tw·(h − 2tf) + 2·b·tf; Am/V = Am / A. Tiêu chí Am/V ≤ 250 m⁻¹, chỉ khi yêu cầu là R 15 (Bảng 4). Ít liên quan quét vùng → để sau.

### 08.1 Đường cho xe chữa cháy
- Căn cứ (nguyên văn `01_TRI_THUC/03_GIAO_THONG_CUU_NAN/qcvn06-dieu-6.md`): 6.2.1.1 bề rộng thông thủy ≥ 3,5 m (`:19`); 6.2.1.3 kết cấu chặn trên: cao thông thủy ≥ 4,5 m, dài chặn ≤ 10 m, khoảng thông giữa 2 kết cấu ≥ 20 m, đoạn cuối không chặn ≥ 20 m (`:31-36`); 6.2.2.1 nhà F1–F4 cao ≤ 15 m: đường tiếp cận tới điểm bất kỳ trên hình chiếu bằng ≤ 60 m (`:40`); khoảng cách mép đường tới tường: ≤ 5 m (cao PCCC < 12 m), ≤ 8 m (12–28 m), ≤ 10 m (> 28 m) (`:51`); ngoại lệ tới 60 m với đường cụt + bãi quay, nhà cách bãi quay 5–15 m, đường cụt cách nhau ≤ 100 m (`:52`); 6.2.4 dốc đường ≤ 1:8,3 (`:83`); 6.2.5 cụt > 46 m phải có bãi quay (`:84`); 6.5 đường 1 làn: mỗi ≤ 100 m có đoạn mở rộng ≥ 8 m × 7 m (`:109`); 6.2.2.2, 6.2.2.4: ≤ 18 m tới khoang đệm thang máy chữa cháy / buồng thang có họng chờ DN 65 (`:42, 81`).
- Đầu vào: [quét CAD: polyline tim/mép đường xe, polyline đường bao nhà, vị trí lối vào khoang đệm] / [nhập: chiều cao PCCC, nhóm F, bề rộng thông thủy, cao thông thủy, độ dốc].
- Công thức: d_mép→tường = min khoảng cách polyline mép đường – đường bao; d_max = max_{điểm trên hình chiếu nhà} khoảng cách tới đường (≤ 60 m); L_cụt = chiều dài đoạn cụt.
- Tiêu chí: từng điều như trên.
- Hình: vòng / offset 60 m từ đường tô vùng nhà phủ / không phủ; dải 5/8/10 m; đánh dấu đoạn cụt > 46 m.
- Thiếu: **bán kính quay xe**: 6.4 chỉ "phù hợp với phương tiện chữa cháy ở địa phương" (`:102`), không có số → **CHƯA CÓ NGUYÊN VĂN** (cần thông số xe của Cảnh sát PCCC địa phương); quy trình đã ghi "không tự đặt số" (`so-bo-thiet-ke-pccc.md:30`). **Tải trọng mặt đường**: 6.2.9 không có số (`:89`); FP `ma4ccc868b` (TCVN 2737:2023 8.6, secondary): ≥ 15 kN/m², 160 kN/trục hoặc 450 kN → chỉ ghi tham khảo, không kết luận.

### 08.2 Bãi đỗ xe chữa cháy: có bắt buộc, kích thước, chiều dài
- Căn cứ (`qcvn06-dieu-6.md`): Bảng 14 (`:21-30`): F1.3 ≤ 15 m không yêu cầu; > 15 m rộng ≥ 6, dài ≥ 15; nhóm khác: rộng ≥ 6 khi > 15 m, dài theo Bảng 15/16; chú thích 1): không yêu cầu bãi khi ≤ 50 người/tầng (Bảng G.9) và đường → họng tiếp nước ≤ 18 m (áp cho cột > 15–28 m). 6.2.2.1 F1–F4 ≤ 15 m không yêu cầu bãi (`:40`). 6.2.2.2 F1.3 > 15 m: bãi tiếp cận ≥ một mặt ngoài, cách tường 2–10 m (`:41-44`). 6.2.2.3 F1.1, F1.2, F2–F4 > 15 m: bãi tại mỗi lối vào từ trên cao, dài theo Bảng 15 theo diện tích sàn cho phép tiếp cận lớn nhất (sàn thông tầng cộng dồn) (`:45-48`). F5 theo Bảng 16 theo khối tích (không tính hầm) (`:49`). 6.2.2.4 nhà hỗn hợp (`:75-81`). 6.2.3 mép bãi → điểm giữa lối vào từ trên cao 2–10 m (`:82`). 6.2.4 dốc bãi ≤ 1:15 (`:83`).
- Đầu vào: [quét CAD: polyline đường bao nhà → chu vi P, diện tích sàn từng tầng (vùng hoặc đường bao) → S_tiếp cận lớn nhất; polyline bãi đỗ → rộng, dài, khoảng cách tới lối vào từ trên cao] / [nhập: chiều cao PCCC, nhóm F, sprinkler, số người/tầng (lấy từ 09.1), khối tích F5 (= Σ S·h tầng, h nhập)].
- Công thức: L_yc = hệ số(Bảng 15 hoặc 16)·P, với sàn "≥ 15 m" khi bảng ghi; nhiều bãi cộng dồn (quy trình `so-bo-thiet-ke-pccc.md:11`, mỗi bãi ≥ 15 m — quy ước, cần xác nhận). Kiểm rộng ≥ 6 m, khoảng cách 2–10 m.
- Bảng 15 (`:54-63`) / Bảng 16 (`:64-74`) — nguyên văn trong repo.
- Tiêu chí: Σ L_bãi hợp lệ ≥ L_yc; rộng; khoảng cách; dốc.
- Hình: hatch bãi (xanh lá), dải 2–10 m song song tường, nhãn L từng bãi + tổng so L_yc.
- Thiếu / nghi: Bảng 16 cột có sprinkler hàng "> 56 800–85 200" và "> 85 200–113 600" cùng "1/4 chu vi" → đối chiếu PDF. "Diện tích sàn cho phép tiếp cận" không có định nghĩa số trong repo → mặc định = diện tích sàn tầng lớn nhất (theo 6.2.2.3), ghi rõ giả định.

### 08.3 Lối vào từ trên cao
- Căn cứ (`qcvn06-dieu-6.md`): 6.3.4 rộng ≥ 850 mm, cao ≥ 1 000 mm, mép dưới ≤ 1 100 mm, mép trên ≥ 1 800 mm so sàn trong (`:94`); 6.3.5: mỗi đoạn đủ / không đủ 20 m bãi đỗ có 1 lối; tâm 2 lối liên tiếp ≤ 20 m dọc tường; F1.1, F1.2, F2–F4 cao > 15 đến 50 m: có ở tất cả các tầng trừ tầng 1, đối diện bãi; F5: phía trên bãi tới 50 m; không áp F1.3 (`:95-101`); 6.3.2 không đặt ở kho, phòng máy, buồng thang, sảnh thang máy chữa cháy, không gian cụt (`:92`); 6.3.1 trống 1 m phía trong (`:91`).
- Đầu vào: [quét CAD: block cửa sổ / ô kính được đánh dấu "lối vào từ trên cao" trên mặt bằng từng tầng (vị trí tâm, bề rộng), polyline bãi] / [nhập: cao bậu, cao ô (từ mặt đứng)].
- Công thức: n_yc = ⌈L_bãi / 20⌉ mỗi bãi; khoảng cách tâm liên tiếp đo dọc tường ≤ 20 m; tầng yêu cầu = 2 … tầng cao nhất ≤ 50 m.
- Tiêu chí: số lượng, khoảng cách, kích thước, phòng đặt hợp lệ (tên vùng ∉ kho / phòng máy / buồng thang).
- Hình: tam giác đỏ tại lối, đoạn đo 20 m, vùng trống 1 m.
- Thiếu: không.

### 08.4 Bãi quay xe, bãi tránh xe
- 6.4 hiện hành: "phù hợp với phương tiện chữa cháy ở địa phương" (`qcvn06-dieu-6.md:102`). Hình dạng tối thiểu (tam giác cạnh 7 m, vuông 12 m, tròn Ø 10 m, chữ nhật 5 × 20 m) là câu CŨ đã bị thay, người dùng cho dùng **tham khảo** (`:103-108`). Plugin: kiểm hình học theo bản tham khảo, kết luận ghi "tham khảo, cần xác nhận xe địa phương". Bãi tránh xe: 6.5 (`:109`) — nguyên văn hiện hành.

### 09.1 Số người thoát nạn N
- Căn cứ: G.3 + Bảng G.9 (`PHU_LUC_G_QCVN06.md:193-215`); 3.2.4 chú thích 1 (`MOD_loi_ra_va_cua.md:63`).
- Đầu vào: [quét CAD: vùng phòng + tên (`PCCC_KHUVUC`) → S, tên → gợi ý dòng G.9] / [nhập: số người thiết kế nếu hồ sơ có (ưu tiên), xác nhận dòng G.9; số ô đỗ xe].
- Công thức: Nᵢ = Sᵢ / kᵢ (kᵢ m²/người, Bảng G.9), nhà để xe Nᵢ = 2 × số ô; S không kể cầu thang, thang máy, WC, phụ trợ (CHÚ THÍCH G.3, `:195`); khu nhiều mục đích lấy hệ số cho N lớn nhất (chú thích (3) `:215`). N_tầng = Σ Nᵢ. Làm tròn lên số nguyên (quy ước an toàn — QCVN không quy định, ghi rõ trong nút ?).
- Tiêu chí: không có; là đầu vào cho 09.2–09.4, 08.2.
- Hình: nhãn "S / k = N" trong từng vùng; bảng tổng theo tầng.
- Thiếu: không. Lưu ý G.2.1.2 trường học: N tầng = số người lớn nhất đồng thời (`:118`).

### 09.2 Số lối ra tối thiểu (gian phòng, tầng, nhà)
- Căn cứ: 3.2.5 (`MOD_so_luong_loi_ra.md:4-12`; FP laws `loi_ra.phong.min2.duoi50_l_max` verified cho mục d), 3.2.6.1 / 3.2.6.2 (`:14-26`; nguyên văn 3.2.6.1 trong YAML `:117-122`), 3.2.7 (`:29-31`).
- Đầu vào: [quét CAD: N phòng (09.1), S tầng, L từ chỗ xa nhất tới lối ra (09.4), số lối ra đếm được (cửa ra ngoài / cửa vào buồng thang đã gán nhãn)] / [nhập: nhóm F, hầm?, chiều cao PCCC, bậc chịu lửa, hạng F5, sprinkler, báo cháy].
- Công thức (bảng quyết định): phòng cần ≥ 2 khi F1.1 > 15 người; hầm > 15 người; ≥ 50 người; (trừ F5) < 50 người mà L > 25 m; tổng phòng + phòng liền kề chỉ thoát qua nó ≥ 50; F5 A/B > 5, C > 25 người hoặc > 1 000 m²; sàn công tác F5 > 100 m² (A, B) / > 400 m². Tầng cần ≥ 2 theo 3.2.6.1; được 1 lối theo 3.2.6.2 a–d (≤ 15 m: ≤ 300 m², ≤ 20 người; 15–21 m: ≤ 200 m², ≤ 20 người + chữa cháy tự động…; 21–25 m: ≤ 150 m², ≤ 15 người + báo cháy và chữa cháy tự động; trừ bậc V). 3.2.7: tầng có 1 phòng cần 2 lối → tầng ≥ 2; nhà ≥ max tầng.
- Tiêu chí: số lối thực ≥ yêu cầu; điều kiện ngoài hình học (xe, kho A/B/C, lối khẩn cấp) → "CẦN XÁC NHẬN" như máy PDF.
- Hình: đánh số lối ra (tam giác), nhãn số yêu cầu / thực.
- Thiếu: câu nguyên văn 3.2.5, 3.2.6.2 cho nút ? (chép từ docx).

### 09.3 Bề rộng lối ra, cửa, hành lang, bản thang
- Căn cứ: 3.2.9 (≥ 0,8 m; ≥ 1,2 m khi F1.1 > 15 người hoặc nhóm khác trừ F1.3 > 50 người; cao ≥ 1,9 m; cửa 2 cánh chỉ tính cánh mở) `MOD_loi_ra_va_cua.md:87-90`; 3.3.6 hành lang ≥ 1,2 / 1,0 / 0,7 m, cao ≥ 2 m `MOD_hanh_lang_bao_che.md:27`; 3.4.1 bản thang 1,2 / 1,0 / 1,2 (> 200 người/tầng) / 0,7 (≤ 15 m và ≤ 15 người/tầng) / 0,9 m `MOD_cau_thang_buong_thang.md:50`; G.2.1.1 (`PHU_LUC_G_QCVN06.md:113-116`) 165 / 115 / 80 người/m; G.2.1.3 lớp học > 15 hs ≥ 0,9 m (`:119`); G.2.1.4 + Bảng G.5 (`:120-132`, ≥ 1,2 m khi > 50 người); G.2.1.5 lối đi thương mại 1,4 / 1,6 / 2,0 / 2,5 m (`:134-138`); G.1.2.2 lối chung ≥ tổng lối thành phần (`:26`); nhà SX: G.2.2.1 + Bảng G.7 (`:152-178`, ≥ 0,9 m, tăng 20/30/40 % khi phòng cao > 6 m), G.2.2.2 + Bảng G.8 (`:180-191`).
- Đầu vào: [quét CAD: bề rộng thông thủy cửa (block cửa), bề rộng hành lang (khoảng cách 2 tường song song của vùng hành lang), bề rộng vế thang (vùng thang); khối tích phòng V = S·h] / [nhập: chiều cao phòng, bậc chịu lửa, cấp S, hạng F5, số người qua từng lối (mặc định chia đều — giả định phải ghi)].
- Công thức: b_tính = N_qua_lối / q (q theo G.2.1.1 / G.5 / G.7 / G.8, nội suy khối tích theo G.2.2.1); b_yc = max(b_tính, b_min theo 3.2.9 / 3.3.6 / 3.4.1 / G.2.1.3 / G.2.1.4 / G.2.2); cửa ra của buồng thang ≥ b_tính và ≥ bản thang (`MOD_loi_ra_va_cua.md:88`). Kiểm một lối bị chặn (giả thiết của 3.2.8, `MOD_tinh_toan_khoang_cach.md:5`): Σ_{lối còn lại} b·q ≥ N (cách áp dụng người dùng chốt, `MOD_loi_ra_va_cua.md:99`).
- Tiêu chí: b_thực ≥ b_yc từng lối, hành lang, vế thang.
- Hình: nhãn b_thực / b_yc tại mỗi cửa, tô đỏ cửa thiếu.
- Thiếu / nghi: "bề rộng hiệu dụng hành lang trừ ½ cánh cửa nhô" (`MOD_hanh_lang_bao_che.md:13`) không rõ điều khoản → để tùy chọn, ghi "quy ước của skill, chưa có nguyên văn". Bảng G.7 hạng E không có trị số (`PHU_LUC_G_QCVN06.md:178`).

### 09.4 Chiều dài đường thoát nạn (khoảng cách tới lối ra gần nhất)
- Căn cứ: 3.3.2 nguyên văn (`MOD_tinh_toan_khoang_cach.md:28-34`): đo dọc tâm đường thoát nạn, từ tâm cửa phòng (có ngăn cháy) hoặc chỗ xa nhất có người, tới tâm lối ra gần nhất; thang loại 2 = 3 × chiều cao thang (`:34`; cách cộng L = L1 + 3H + L3 người dùng chốt `:40`). G.1.2.1 + chú thích (`PHU_LUC_G_QCVN06.md:22-24`; karaoke luôn đo từ cửa phòng); FP laws `thoat_nan.do.khong_ngan_chay` (verified). Bảng G.1 nhà ở (`:10-19`), G.2a công cộng (`:28-41`), G.2b gian phòng không ghế khán giả theo khối tích (`:43-59`), G.3 SX theo khối tích + hạng + MĐ (`:62-94`, nội suy G.1.3.2, phòng cao > 6 m tăng 20/30/40 % nhưng ≤ 140 m hạng A, B, ≤ 240 m hạng C — G.1.3.3 `:64`), G.4 cửa phòng SX ≤ 1 000 m² (`:96-108`). 3.2.5 d: phòng < 50 người, L > 25 m → cần 2 lối.
- Đầu vào: [quét CAD: polyline tuyến thoát nạn (người dùng vẽ, layer `PCCC_TUYEN_TN`) → L từng đoạn; vùng `PCCC_THOAT_NAN` → S_đtn; N từ 09.1; vị trí cửa: giữa 2 lối hay cụt (đếm số lối ra tới được theo hai hướng); thang loại 2 trên tuyến] / [nhập: H thang loại 2, bậc chịu lửa, cấp S, loại công trình (mầm non / phổ thông / nội trú / khách sạn → cột cố định theo CHÚ THÍCH 2 Bảng G.2a `:41`), hành lang có bao che 3.3.5 không].
- Công thức: L = Σ Lᵢ + Σ 3Hⱼ; MĐ = N / S_đtn (CHÚ THÍCH 1 G.2a `:40`); L_cp = bảng[bậc][MĐ hoặc khối tích][vị trí]; với G.3: × (1,2 | 1,3 | 1,4) theo chiều cao phòng, chặn trên 140 / 240 m.
- Tiêu chí: L ≤ L_cp → ĐẠT; ghi cả L tới lối còn lại.
- Hình: mũi tên tuyến + nhãn L từng đoạn + chấm đen điểm xa nhất (quy ước bản vẽ `MOD_tinh_toan_khoang_cach.md` mục 9.1); tùy chọn **bản đồ màu** L/L_cp trên vùng thoát nạn (cần tìm đường ngắn nhất trong đa giác — để giai đoạn 2).
- Thiếu: không (bảng đủ). Tự tìm đường ngắn nhất (đồ thị nhìn thấy trong đa giác) là việc thuật toán, chưa có trong repo.

### 09.5 Phân tán lối ra (3.2.8)
- Căn cứ nguyên văn `MOD_tinh_toan_khoang_cach.md:12-14`: đo đường thẳng giữa 2 cạnh xa nhất, ≥ 7 m; < 7 m thì đo 2 cạnh gần nhất; sprinkler toàn nhà: ≥ 1/3 đường chéo lớn nhất; 2 buồng thang nối bằng hành lang bảo vệ 3.3.5 → đo dọc hành lang (Hình I.5). Quy tắc ½D: `:8` (mức không sprinkler; câu ½D nằm ở phần bị cắt của nguyên văn trong file — FP / docx cần đối chiếu cho nút ?).
- Đầu vào: [quét CAD: đa giác phòng / tầng → D = max khoảng cách 2 đỉnh; 2 mép của từng lối ra (block cửa) → L_xa, L_gần; polyline hành lang nếu đo dọc] / [nhập: sprinkler toàn nhà, hành lang bảo vệ 3.3.5].
- Công thức: L = L_xa nếu L_xa ≥ 7 m, ngược lại L_gần; yêu cầu L ≥ D/2 (D/3 nếu sprinkler toàn nhà).
- Tiêu chí: như trên; lưu ý thứ tự xét khi 2 thang gần nhau (`MOD_tinh_toan_khoang_cach.md:15-22`).
- Hình: vẽ D (nét đứt) + đoạn L giữa 2 lối, nhãn "L = … ≥ D/3 = …" (giống bản vẽ mẫu DA-10).
- Thiếu: câu ½D nguyên văn.

### 09.6 Hành lang dài > 60 m
- Căn cứ: 3.3.5 (`MOD_hanh_lang_bao_che.md:11, 26`): đo trục tim, > 60 m phải chia bằng vách ngăn cháy loại 2 (hoặc vách / màn ngăn khói mép dưới ≤ 2,5 m) thành đoạn ≤ 60 m.
- Đầu vào: [quét CAD: polyline trục hành lang hoặc trục giữa vùng hành lang] / [—]. Tiêu chí: mỗi đoạn ≤ 60 m. Hình: đánh dấu điểm cần vách.

### 09.7 Thời gian thoát nạn (dòng người, mật độ, tốc độ)
- QCVN 06 Phụ lục G **không có** phương pháp này (đã soát `PHU_LUC_G_QCVN06.md` toàn bộ). QCVN 06 chỉ cho phép đánh giá an toàn bằng tính toán (3.1.11, rút gọn `MOD_loi_ra_va_cua.md:84`) và dẫn tài liệu [5] (phương pháp xác định trị số rủi ro cháy, МЧС Nga) ở danh mục tham khảo.
- **CHƯA CÓ NGUYÊN VĂN**: bảng mật độ – tốc độ – cường độ dòng người, thời gian cần thiết / cho phép. Đề xuất: không làm đợt đầu; nút ? ghi rõ lý do. FP không có ghi chú nào về nội dung này.

## 4. Soát Excel tham khảo (chỉ tóm logic)

### 4.1 `Bảng Tính Áp Suất Nổ Dư SP 12.13130.2009 (1).xlsx` (2 sheet "E.2", "E.4", cùng ví dụ phòng dầu diesel 8,7 × 7,5 × 5,5 m)
Không có nguyên văn SP 12 để đối chiếu công thức → công thức SP 12 ghi NGHI; lỗi nội tại ghi SAI.

| Ô | Logic | Đánh giá | Lý do / căn cứ |
|---|---|---|---|
| E10 | F (diện tích tràn) = V lít (1 lít → 1 m²) | NGHI | Theo SP 12 A.1.2 (chưa nguyên văn) |
| E13 | Vtd = 0,8·V | NGHI | SP 12 A.1.4 (chưa nguyên văn) |
| E14 | tp = 41 °C "QC 02:2022" | NGHI | Phải lấy nhiệt độ tối đa của địa phương công trình, không cố định |
| E15 | Antoine lg P = A − B/(tp + Ca) | NGHI (dạng đúng thông dụng) | Hằng số "theo nhà sản xuất" không có nguồn |
| E22, E24 | W = 10⁻⁶·η·√M·P; m = W·min(F, S)·T, T = 3 600 s | NGHI | Không chặn m ≤ khối lượng chất thực có (ở đây 164 kg) |
| E28, E29 | Cct = 100/(1 + 4,84β), β = nC + (nH − nX)/4 − nO/2 | NGHI (khớp công thức thông dụng) | SP 12 A.3 chưa nguyên văn |
| E34 | ρ = M / (22,413·(1 + 0,00367 tp)) | NGHI (đúng vật lý) | — |
| E37 (sheet E.2), E31 (E.4) | nhãn "0,5 НКПР" nhưng công thức `0.6*E20` | **SAI** | Tự mâu thuẫn nhãn / công thức |
| B39 + E43–E49 (E.2) | chọn nhánh "khí cháy, không khí động", U = 20 m/s cho hơi diesel | **SAI** | Diesel là hơi chất lỏng, nhánh khí cháy không đúng; U = 20 m/s phi thực tế |
| E48 (E.2) | K2 xét ô `B40` (nhãn "Nồng độ:") thay vì `B39` | **SAI** | Tham chiếu nhầm ô; bị che vì T = 3 600 s cho K2 = 1 |
| E44–E46 (E.2) | `K1*L*(K2*LN(..)^0.5)` | **SAI** | Ngoặc sai: phải căn bậc hai của (K2·ln(...)); chỉ trùng khi K2 = 1 |
| E44–E46 (E.2) | `IFERROR(...,0)` | **SAI** | ln âm → khoảng cách = 0 → Z = 0 → ΔP = 0, che lỗi, kết luận "không vượt 5 kPa" sai lệch |
| E51 (E.2) | nhánh 2 dùng E10 (diện tích tràn) làm F; thiếu nhánh hỗn hợp (một trục > nửa) → FALSE; đơn vị "kPa" cho Z | SAI (đơn vị, thiếu nhánh) / NGHI (F) | Z không thứ nguyên |
| E43 (sheet E.4) | Z = 0 **gõ tay** ("tra hình E.1") | **SAI** | ΔP luôn = 0, bảng luôn kết luận không thuộc A, B |
| E41–E42 (E.4) | C* = 1,9·Cct; X = min(1, Cn/C*) | NGHI | SP 12 E.8–E.9 chưa nguyên văn |
| E52 / E45 | ΔP = (Pmax − P0)·m·Z·100/(Vtd·ρ·Cct·Kn), Pmax = 900, P0 = 101, Kn = 3 | NGHI (khớp dạng thông dụng) | SP 12 A.2.1 chưa nguyên văn |
| E7 | nhiệt độ bùng cháy diesel = 28 °C | NGHI | Giá trị biên đúng ngưỡng A/B; phải nhập theo chất |
| A62 / A55 | ΔP > 5 kPa & t ≤ 28 °C → A; > 28 °C → B; còn lại không A, B | **ĐÚNG** | Khớp nguyên văn Bảng C.1 (docx; FP `vb:qcvn-06-2022#Bảng C.1`) |

Kết luận: không dùng file này làm mẫu lõi tính; chỉ lấy cấu trúc bước. ΔP chờ nguyên văn SP 12.

### 4.2 `Bảng Tính Kết Cấu R15.xlsx` (sheet "Table 1", 4 cấu kiện C1–C4)
| Ô | Logic | Đánh giá | Lý do |
|---|---|---|---|
| H5:I8 | Am = (4b + 2h − 2tw)/1000 | ĐÚNG | Chu vi lộ lửa chữ I 4 mặt (hình học) |
| J5:K8 | A = tw(h − 2tf) + 2·b·tf | ĐÚNG nếu h là chiều cao toàn tiết diện | — |
| B4, C4 | ghi chú "h1 = PL − tf*2" | NGHI | Nếu người nhập theo ghi chú (chiều cao bụng) thì J trừ tf hai lần → sai |
| N5:N8 | `Am/V < 250` → ĐẠT | **SAI biên** | QCVN 06 (đoạn sau Bảng 4): "nhỏ hơn hoặc bằng 250 m-1" |
| (thiếu) | không kiểm cấu kiện có thuộc diện yêu cầu R 15 | **SAI phạm vi** | Ngoại lệ chỉ áp khi Bảng 4 yêu cầu R 15 (RE 15, REI 15) |

### 4.3 `BANG_TINH_PCCC_TONG_HOP.xlsx`
- Không có sheet thoát nạn, khoảng cách PCCC, giao thông, tải trọng cháy (12 sheet: sprinkler, họng nước, bể bơm, hút khói, thoát khói, quạt, máy phát, khí, foam, dây, kết cấu, dữ liệu).
- `11_Ket_cau` D16:D22 chép logic R15 → cùng nhận xét 4.2 (`D22` dùng "<").
- `HUONG_DAN` A29 "ngưỡng Am/V < 250 chưa tìm được nguồn": **SAI**, nguồn là QCVN 06 đoạn sau Bảng 4 (≤ 250 m⁻¹, theo ISO 834-10). A31 ghi không đưa áp suất nổ dư vào: hợp lý (thiếu nguyên văn).

## 5. Rủi ro, mâu thuẫn cần biết
1. Luật máy PDF đã gạch: `06_THAM_DINH_PDF/rules/qcvn06_2022_sd01_2023.yaml:52-62` (EXIT-DOOR-EI30-28M) và `:236-238` (bản thang 0,7 m "chỗ làm việc đơn lẻ") trái với `MOD_loi_ra_va_cua.md:91`, `MOD_cau_thang_buong_thang.md:50`. (0,7 m cho **hành lang** tới chỗ làm việc đơn lẻ ở 3.3.6 vẫn hiện hành, YAML `:184` đúng.)
2. Danh mục tham khảo QCVN 06 ghi SP 12 là "SP 12.13330.2009" (lỗi dịch); tài liệu đúng: SP 12.13130.2009.
3. Docx QCVN 06: Bảng E.4b ô "2.5" (nghi 25); Bảng 16 hai hàng liền cùng "1/4 chu vi" (cột sprinkler); chú thích 3 Bảng E.2 bị cắt → đối chiếu PDF `D:\$.4. QC - TCVN\QCVN 06 SỬA ĐỔI BỔ SUNG 10.2023.pdf` trước khi nhập JSON.
4. Số mục C.x, E.x, mục chứa câu Am/V: đánh số Word bị mất khi trích → cần đối chiếu PDF để ghi căn cứ.
5. Tuyến thoát nạn: tự dò đường đi trong đa giác dễ sai (lõi thang, cột); đợt đầu để người dùng vẽ polyline tuyến, plugin chỉ đo và tra bảng.
6. N chia đều cho các lối, nhập "loại công trình" cho cột G.2a là giả định → phải hiện rõ trong thuyết minh.

## 6. Đề xuất cho plugin

**Thứ tự làm (nguyên văn có sẵn + quét vùng dùng được ngay):**
1. `09_THOAT_NAN`: 09.1 số người → 09.3 bề rộng → 09.4 chiều dài (tuyến người dùng vẽ) → 09.5 phân tán → 09.2 số lối ra → 09.6. Lõi tính thuần (bảng tra + nội suy), dùng lại logic YAML (trừ 2 luật đã gạch).
2. `08_GIAO_THONG_CHUA_CHAY`: 08.2 bãi đỗ (chu vi + diện tích sàn từ đường bao) → 08.3 lối vào từ trên cao → 08.1 đường xe → 08.4 (tham khảo).
3. `07_KHOANG_CACH_PCCC`: sau khi chép Phụ lục E vào `01_TRI_THUC/04_NGAN_CHAY_CHIU_LUA/qcvn06-phu-luc-e.md` bằng script (cách đọc docx ở đầu báo cáo) và đối chiếu PDF 3 điểm nghi: 07.1 → 07.3 → 07.2.
4. `06_TAI_TRONG_CHAY`: 06.3 hạng nhà (chép Phụ lục C trước) → 06.1 chỉ phần ngưỡng C1–C4 với g người dùng nhập. 06.2 ΔP, nhiệt trị, 09.7 thời gian thoát nạn: **hoãn** tới khi có nguyên văn SP 12.13130 và tài liệu [5].

**Dữ liệu CAD cần quét (khung chung `05_NEN_TANG_TINH/`):** vùng phòng + tên (có sẵn `PCCC_VUNG`), vùng đường thoát nạn (có sẵn `PCCC_THOAT_NAN`), polyline tuyến (mới), cửa: tâm, 2 mép, bề rộng (lấy từ nhận dạng của `07_KIEN_TRUC`), đường bao nhà + chu vi + diện tích, polyline ranh đất / tim đường quy ước, polyline mép đường xe và bãi đỗ, điểm lối vào từ trên cao; hàm hình học: đường chéo D, khoảng cách min 2 đa giác, offset, độ dài polyline.

**Bảng số đưa vào `03_DU_LIEU_TINH/` (JSON, mỗi bản ghi kèm `nguon: {file, dong | fp_id, tin_cay}`):**
| File JSON | Nội dung | Nguồn | Sẵn sàng |
|---|---|---|---|
| `g9_he_so_khong_gian.json` | 14 dòng m²/người + từ khóa tên phòng gợi ý | `PHU_LUC_G_QCVN06.md:197-213` | có |
| `g_khoang_cach_thoat_nan.json` | Bảng G.1, G.2a (+ ánh xạ cột CHÚ THÍCH 2), G.2b, G.3 (+ hệ số chiều cao, trần 140/240), G.4 | `PHU_LUC_G_QCVN06.md:10-108` | có |
| `g_be_rong.json` | G.2.1.1 (165/115/80), G.5, G.2.1.5, G.6, G.7, G.8, các b_min 3.2.9, 3.3.6, 3.4.1 | `PHU_LUC_G_QCVN06.md:113-191`; MOD 3.2.9/3.3.6/3.4.1 | có (3.x rút gọn, nên chép nguyên văn) |
| `so_loi_ra.json` | điều kiện 3.2.5, 3.2.6.1, 3.2.6.2 | `MOD_so_luong_loi_ra.md`, YAML `:113-166` | có |
| `giao_thong_chua_chay.json` | Bảng 14, 15, 16; 3,5 / 4,5 / 5–8–10 / 60 / 46 / 18 / 20 m; dốc 1:8,3, 1:15; 6.3.4 | `qcvn06-dieu-6.md:19-109` | có |
| `qcvn06_bang_e1_e2.json`, `qcvn06_bang_e3_e4.json` | Phụ lục E | docx QCVN 06 (chép vào repo trước) | sau khi chép + đối chiếu PDF |
| `qcvn06_hang_c.json` | ngưỡng C1–C4, A/B, luật hạng nhà | docx QCVN 06; FP `vb:qcvn-06-2022#Bảng C.1` | sau khi chép |
| `nhiet_tri_vat_lieu.json` | Qᵢ MJ/kg | **CHƯA CÓ NGUYÊN VĂN** (SP 12 / SITIS-SPN-1) | không đưa vào |
