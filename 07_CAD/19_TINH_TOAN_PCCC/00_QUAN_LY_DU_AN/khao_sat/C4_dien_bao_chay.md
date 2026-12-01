# C4 — Khảo sát tri thức + công thức nhóm ĐIỆN – BÁO CHÁY – CHIẾU SÁNG SỰ CỐ

Agent khảo sát C4, chỉ đọc, ngày 2026-12-01. Phạm vi: ắc quy báo cháy, mức âm còi / loa (mô phỏng dB), độ rọi đèn sự cố + EXIT (mô phỏng lux),
máy phát, dây + MCB, sụt áp. Đường dẫn tương đối tính từ gốc repo `C:\Users\HP\OneDrive\1_Claude\1_TKPCCC`.

Quy ước độ tin nguồn:
- **[NV]**: nguyên văn trong repo (`file:dòng`).
- **[FP-v]**: kho FP, `confidence: verified`. Ghi id hoặc key. Mục `vb:*` ghi "bản tự bóc, chưa soát".
- **[FP-s]**: kho FP, `secondary` (bản chép thứ cấp).
- **[VL]**: công thức vật lý cơ bản, không phải trị số tiêu chuẩn. Ghi rõ trong nút ?.
- **CHƯA CÓ NGUYÊN VĂN**: không đưa trị số vào plugin.

---

## 0. Kết luận nhanh

| Nhóm | Căn cứ hiện có | Mức sẵn sàng làm plugin |
|---|---|---|
| Ắc quy trung tâm báo cháy | TCVN 7568-14:2025 5.13 + Phụ lục C [NV]. Mã tính đã có ở `07_CAD/09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs:653-701` | Cao. Tách lõi ra dùng lại. Riêng công thức C.2 bị vỡ chữ, phải soát PDF |
| Mức âm còi / loa | TCVN 7568-14 5.11.2 [NV]; QCVN 10:2025 H.4 [NV]. Hai bộ tiêu chí KHÁC nhau | Tiêu chí: cao. Mô hình lan truyền (20 log r, cộng nguồn): [VL]. Suy giảm qua cửa / tường: CHƯA CÓ NGUYÊN VĂN |
| Đèn sự cố + EXIT | QCVN 10 2.2 [NV] chỉ trỏ TCVN 13456. **TCVN 13456:2022 KHÔNG có trong `01_TRI_THUC/`**, chỉ có ở FP laws (verified) | Trung bình. Phải chép nguyên văn TCVN 13456 vào repo trước. Mô hình E = I·cos³θ/h²: [VL] + dữ liệu quang hãng |
| Máy phát | QCVN 06 3.1.10 (2 nguồn) [FP-v]. TCVN 9206 9.13, Phụ lục A [FP-v tự bóc] | Thấp. Không văn bản nào cho công thức chọn kVA máy phát. Chỉ làm "ước tính kỹ thuật", ghi rõ |
| Dây + MCB + sụt áp | QCVN 12:2014 2.6.3.1 (IB ≤ In ≤ Iz), 2.1.7 (5 %) [FP-v]; TCVN 9207 10.8, 10.10 + Bảng 9, 11 [FP-s]; TCVN 9206 4.5 [FP-s]; TCVN 7568-14 5.14.5 [NV] | Trung bình. Bảng Iz, bảng K cần bản chính |

Excel trong nhóm (mục 6): không file nào tính ắc quy, dB hay lux. Máy phát và dây / MCB có nhiều chỗ SAI hoặc NGHI. Không chép.

---

## 1. Nguồn tri thức đã tra

| Nguồn | Nội dung dùng được | Ghi chú |
|---|---|---|
| `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md` | 5.11.2 âm thanh (519–529), 5.11.3 đèn chớp (535–549), 5.13 nguồn (593), 5.14.5 tiết diện, 100 Ω (609), Phụ lục C (647–673) | Trích bằng pdf.js. **Bảng, hình không trích** (dòng 2). C.2 vỡ chữ (671). "Fe"/"Fc" lẫn do OCR (657, 661) |
| `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn10-2025-den-loa.md` | 2.2.1–2.2.5 (6–10), Bảng G.1 (13–20), H.4 loa (23–31) | Bản scan chép lại |
| `01_TRI_THUC/07_BAO_CHAY/qcvn10-2025-bao-chay-chua-chay-tu-dong.md:8` | 2.1.2: thiết kế báo cháy theo TCVN 7568-14, 7568-25 | |
| `01_TRI_THUC/01_CHUNG_THUAT_NGU/thuat-ngu-chuan.md:33,50` | TCVN 13456:2022 hiện hành cho chiếu sáng sự cố | Chỉ tên văn bản |
| `02_DIEU_KHOAN/07_BAO_CHAY/` | Chỉ có `MOD_dau_bao_khoi_khoang_dam.md` | Không liên quan C4 |
| `03_DU_LIEU/vat_tu.json:14-36,66-67` | Mã block `BC_CHUONG`, `BC_COI_DEN`, `BC_TOHOP`, `BC_CHUONG_DC`, `DEN_SUCO`, `DEN_EXIT`, `DAY_BC*` | **Không có thông số kỹ thuật** (dB, mA, lm, cd, Ah). Chỉ mã, tên, ký hiệu |
| `07_CAD/01_TRI_THUC_VE/vi_du/so_do_bc.json:31` | Ví dụ dòng tĩnh / báo động từng thiết bị, TQ 24, TA 0,5, Fc 2, hs 1,25 | Số của hãng trong 1 hồ sơ, không phải tiêu chuẩn |
| `07_CAD/01_TRI_THUC_VE/ve/mau-thuyet-minh-pccc.md:340-417` | Cách viết thuyết minh đèn của đơn vị thiết kế | Tự ghi "KHÔNG phải nguyên văn tiêu chuẩn" (dòng 4). Có lỗi tính (mục 6.4) |
| FP `laws_search` CSDL `pccc` | 40+ key `den.*` TCVN 13456:2022 (verified); `coi.*` TCVN 7568-14 5.11.2.1; `nguon.*` 5.13 | Tốt nhất hiện có cho đèn |
| FP `knowledge_search` | TCVN 5738:2021 10.1 (đã hết hiệu lực); QCVN 06 3.1.10; TCVN 9206, 9207, QCVN 12 | Không có EN 1838, BS 5839-1, BS 5266, NFPA 72 (tìm 3 lần, rỗng) |

---

## 2. Nhóm 16 — ẮC QUY DỰ PHÒNG BÁO CHÁY

### 16.1 Dung lượng ắc quy tủ trung tâm C20
- **Mục đích, bắt buộc:** mọi hệ báo cháy tự động. Trung tâm phải có 2 nguồn độc lập: 220 V AC + ắc quy. Ắc quy "bảo đảm ít nhất 24 h cho thiết bị hoạt động ở chế độ thường trực và 30 min khi có cháy" — TCVN 7568-14:2025 5.13 [NV `tcvn7568-14-2025.md:593`; FP `nguon.ac_quy_thuong_truc_min`, `nguon.ac_quy_bao_dong_min` verified]. Báo cháy bắt buộc theo QCVN 10 Phụ lục A.
- **Đầu vào:**
  - Quét vùng CAD: đếm block theo `MA_VT` trong vùng / zone (cách đếm có sẵn `07_CAD/09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs:130` `ChonKhu`, `:261` `MaThietBi`). Ra số lượng từng mã: `BC_KHOI*`, `BC_NHIET*`, `BC_NUTAN*`, `BC_CHUONG*`, `BC_COI_DEN`, `BC_DEN`, `BC_CHI_THI*`, `BC_MODULE`, `BC_ZM`, `BC_CM`, `BC_R2ML`. Số zone: đếm zone trong vùng.
  - Phải nhập: dòng tĩnh Iq (µA), dòng báo động Ia (mA) mỗi loại, dòng tủ. Lấy từ catalog hãng; lưu trong `03_DU_LIEU_TINH` (mục 9). Không có giá trị mặc định tiêu chuẩn.
  - Mặc định theo tiêu chuẩn: TQ = 24 h, TA = 0,5 h (5.13 + C.1.1 d); hệ số 1,25 (C.1.1 d); Fc = 2 (C.1.1 c, CHÚ THÍCH: "Hệ số giảm dung lượng điển hình là 2", `:659`).
- **Công thức** (TCVN 7568-14:2025 Phụ lục C, C.1.1 d, công thức C.1, `tcvn7568-14-2025.md:661`):
  - `IQ = I_tủ,q + Σ n_i·Iq_i` (A) — dòng tổng ở tải tĩnh. C.1.1 a, `:653`: tải thay đổi thì lấy dòng trung bình trong 24 h.
  - `IA = I_tủ,a + Σ n_i·Ia_i` (A) — dòng tổng khi báo cháy (C.1.1 b, `:655`).
  - `C20 = 1,25·[(IQ·TQ) + Fc·(IA·TA)]` (Ah). Nguyên văn: "C20 = 1,25[(IQ x TQ) + Fc(IA x TA)] (C.1) … 1,25 Là hệ số gây hư hỏng ắc quy … TQ … (thường là 24 h) … TA … (thường là 0,5 h)".
  - Chọn ắc quy thương mại `C_chọn ≥ C20`. Ghép nối tiếp theo điện áp hệ (12 V / 24 V): dữ liệu hãng.
- **Bảng số:** không có bảng. C.1.2 (`:663`): nhiệt độ ngoài 15–30 °C thì dùng hệ số hãng.
- **ĐẠT / KHÔNG ĐẠT:** `C_chọn ≥ C20` và `TQ ≥ 24 h`, `TA ≥ 0,5 h` (5.13). Người dùng nhập TQ < 24 hoặc TA < 0,5 thì báo KHÔNG ĐẠT.
- **Lưu ý tính hợp lệ:**
  - Phụ lục C là **(tham khảo)** (`:647`). Trị số bắt buộc chỉ là 24 h + 30 min (5.13). Nút ? phải ghi rõ: "phương pháp tham khảo Phụ lục C".
  - TCVN 5738:2021 10.1 ghi "1 h khi có cháy" [FP `vb:tcvn-5738-2021#10.1`]. Văn bản này **hết hiệu lực từ 12/05/2025** [FP `md431b2afd` verified]. Không dùng 1 h. Hồ sơ cũ ghi 1 h: chỉ là cách thể hiện cũ.
  - Ví dụ `so_do_bc.json:31` cho TẤT CẢ đầu báo vào IA (59 đầu nhiệt × 40 mA). C.1.1 b chỉ nói "dòng điện ở phụ tải toàn tải". Cách đó thiên an toàn, không sai. Plugin cho chọn: "tất cả đầu báo báo động" (mặc định, an toàn) hoặc "n đầu / zone". Ghi giả định vào thuyết minh.
- **Hình nên vẽ:** bảng nguồn trên bản vẽ (đã có `SoDo.cs:653` `VeBangNguon`). Thêm biểu đồ cột: Ah thường trực / Ah báo động / dự phòng.
- **Mã sẵn có:** `07_CAD/09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs:659-662` tính đúng C.1. Đã kiểm tay ở `07_CAD/01_TRI_THUC_VE/ve/so-do-nguyen-ly.md:76`: C20 = 8,20568 Ah. Tôi tính lại: (0,103481·24 + 2·4,081·0,5)·1,25 = 8,2057 Ah, khớp. Nên tách phần số học ra lõi thuần (không `Autodesk.*`) để 16_ và 04_SO_DO dùng chung, tránh 2 bản công thức.
- **Thiếu:** dữ liệu Iq/Ia của hãng (CHƯA CÓ trong repo, chỉ có 1 ví dụ).

### 16.2 Dòng nạp tối thiểu IC
- **Mục đích:** ắc quy phải nạp tự động (5.13). C.2.1 (`:667`): nạp lại trong 24 h đủ cho 5 h tĩnh + 30 min báo cháy.
- **Đầu vào:** IQ, IA từ 16.1.
- **Công thức:** C.2.3, công thức C.2, `tcvn7568-14-2025.md:671`. **Chữ công thức bị vỡ khi trích PDF**: "( ) ( ) 24 5,0525,1 + = AQ C II I". Đọc theo thứ tự ký tự: `IC = 1,25·(5·IQ + 0,5·IA)/24` (A).
  - Phần "Trong đó" lại liệt kê Fc. Vậy chưa rõ có nhân Fc vào số hạng 0,5·IA hay không.
  - Mã hiện tại `SoDo.cs:661` dùng bản KHÔNG có Fc: `ic = hs*(iq*tqNap + ia*ta)/tNap`.
  - **NGHI.** Phải mở PDF gốc (`D:\$.4. QC - TCVN\$1.báo cháy\TCVN 7568-14_2025 bản riu ko chỉnh dc .pdf`, trang Phụ lục C) để chốt, rồi chép lại đúng vào `01_TRI_THUC/`.
- **ĐẠT:** dòng nạp của bộ nạp (hãng) ≥ IC.
- **Thiếu:** CHƯA CÓ NGUYÊN VĂN sạch của công thức C.2.

### 16.3 Dòng nguồn chính IPSE
- Công thức C.3, C.4 (`:673`): `IPSE = IQ + IC`; `IQ = IQWS + IQANC` (IQANC = dòng tĩnh của phụ tải phụ trợ bất kỳ).
- 5.13 (`:593`): công suất nguồn "phải bao gồm bất cứ các phụ tải phụ trợ" do thiết bị cấp điện cấp.
- **ĐẠT:** dòng ra định mức bộ nguồn (hãng) ≥ IPSE.

### 16.4 Ắc quy nguồn phụ (bộ nguồn còi / module cấp nguồn rời)
- 5.13 nói về "Trung tâm". Phụ tải phụ trợ phải tính vào nguồn (5.13, C.3).
- Bộ nguồn phụ có ắc quy riêng: áp lại 16.1 cho riêng tải của bộ đó (còi, module R2ML…). Đây là **suy luận áp dụng**, ghi rõ trong nút ?. Không có điều khoản riêng.
- Quét CAD: thiết bị nối vào bộ nguồn phụ. Cần quy ước block / thuộc tính `NGUON=` trên thiết bị. Hiện chưa có trong `vat_tu.json`.

### 16.5 Sụt áp mạch còi / mạch tín hiệu khi chạy ắc quy
- **Căn cứ:** 5.14.5 (`tcvn7568-14-2025.md:609`): "Tiết diện lõi đồng … phải được xác định dựa trên độ sụt áp cho phép của hệ thống báo cháy nhưng không nhỏ hơn 0,75 mm² … Tổng điện trở của đường dây tín hiệu trên mỗi kênh báo cháy không được lớn hơn 100 Ω và không được lớn hơn giá trị yêu cầu đối với từng loại trung tâm báo cháy."
- **Đầu vào:**
  - Quét CAD: chiều dài tuyến dây theo layer `PCCC_<ma>` (cách cộng tuyến có sẵn, `vat_tu.json` loai=tuyen); thứ tự thiết bị trên tuyến; tiết diện theo mã dây (`DAY_BC_10` = 1,0 mm², `DAY_BC` = 1,5 mm²).
  - Phải nhập: điện áp cuối xả ắc quy và điện áp làm việc nhỏ nhất của thiết bị (hãng).
- **Công thức** [VL]:
  - `R = ρ·2L/S` (Ω), ρ đồng ≈ 0,0175 Ω·mm²/m ở 20 °C. Hằng số vật lý; trị ρ CHƯA CÓ NGUYÊN VĂN trong kho, nên ghi nguồn sổ tay.
  - Tải phân bố: `ΔU = Σ_k I_k·R_k` (cộng từng đoạn với dòng đi qua đoạn đó).
  - `U_cuối = U_ắc quy,min − ΔU`.
- **ĐẠT:** `R_kênh ≤ 100 Ω` và ≤ giới hạn của tủ; `S ≥ 0,75 mm²` (trục), mỗi lõi ≥ 0,5 mm²; `U_cuối ≥ U_min thiết bị`.
- **Thiếu:** "độ sụt áp cho phép của hệ thống báo cháy" không có trị số trong TCVN 7568-14. Lấy theo hãng tủ. CHƯA CÓ NGUYÊN VĂN.

---

## 3. Nhóm 18 — MỨC ÂM THANH CÒI / LOA (mô phỏng bản đồ dB)

### 18.1 Tiêu chí mức âm — HAI bộ khác nhau

| Tiêu chí | Còi, chuông báo cháy: TCVN 7568-14:2025 5.11.2.1 [NV `:519-527`; FP `coi.*` verified] | Loa thông báo, hướng dẫn thoát nạn: QCVN 10:2025 H.4 [NV `qcvn10-2025-den-loa.md:24-31`] |
|---|---|---|
| Mức tối thiểu | ≥ 65 dBA | Mức tổng ≥ 75 dBA ở khoảng cách 3 m từ tín hiệu |
| Vượt ồn nền | ≥ 10 dBA | ≥ 15 dBA |
| Tối đa | ≤ 105 dBA | ≤ 120 dBA ở bất kỳ vị trí nào |
| Khu ngủ | ≥ ồn nền + 15 dBA (cửa đóng) và ≥ 75 dBA | ≥ ồn nền + 15 dBA, mức tổng ≥ 70 dBA, ≤ 120 dBA, đo ngang đầu người ngủ |
| Cách đo | Trung bình trong 60 s, "ở tất cả các vị trí" | Cao 1,5 m từ sàn |
| Thêm | Ồn nền > 95 dBA: phải thêm đèn chớp (5.11.3.1.1, `:541`). Bệnh viện: xem 5.11.2.2 (`:529`) | Ồn > 95 dBA: kết hợp đèn; loa tường đỉnh ≥ 2,3 m từ sàn, cách trần ≥ 0,15 m; dải 200–5 000 Hz |

- Loa bắt buộc theo Bảng G.1 QCVN 10 (`qcvn10-2025-den-loa.md:13-20`). Quét CAD có thể gợi ý (số tầng, tầng hầm, diện tích), người dùng xác nhận.
- **Mâu thuẫn số cần nút ? nói rõ:** khu ngủ 75 dBA (TCVN) với 70 dBA (QCVN). Chúng là hai đối tượng khác nhau (còi khác loa), nên không mâu thuẫn pháp lý. Plugin chọn bộ tiêu chí theo loại thiết bị:
  - `BC_CHUONG*`, `BC_COI_DEN`, `BC_TOHOP`: TCVN 7568-14.
  - Loa: QCVN 10 H.4.
  - Công trình có cả hai, kiểm mỗi hệ theo bộ của nó.
- Còi chỉ có trong `vat_tu.json`; **chưa có mã block loa** (`vat_tu.json` không có `LOA_*`). Cần thêm mã.

### 18.2 Mức âm tại một điểm từ một nguồn
- **Mục đích:** dựng bản đồ dB để kiểm 18.1 "ở tất cả các vị trí".
- **Đầu vào:**
  - Quét CAD: vị trí, góc quay block còi / loa (x, y); polyline phòng + tên phòng (nhận vùng `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`, lớp `NenVung` `:102`); cửa (`NhanVung.cs:534` `GomCua`, hộp cửa `:121`); tường (nét tường trong `NenVung`); phòng ngủ theo tên phòng.
  - Phải nhập (mặc định từ thư viện thiết bị): mức âm danh định Lref (dBA) tại rref (thường 1 m, theo catalog); cao độ lắp hc; ồn nền theo loại phòng (CHƯA CÓ NGUYÊN VĂN cho bảng ồn nền, nên bắt buộc người dùng nhập hoặc chọn từ bảng hãng / đo thực tế).
- **Công thức** [VL — lan truyền trường tự do, nguồn điểm]:
  - `r = √(Δx² + Δy² + (hc − hđo)²)` (m). hđo = 1,5 m (QCVN 10 H.4, cho loa). Phòng ngủ: cao đầu người nằm. TCVN 7568-14 không nêu cao đo.
  - `L(r) = Lref − 20·log10(r/rref) − ΣΔL_vật cản` (dBA).
  - 20 log r là định luật nghịch đảo bình phương (giảm 6 dB mỗi lần gấp đôi khoảng cách). Bỏ qua phản xạ phòng, nên thiên an toàn trong phòng kín. Bỏ qua tính hướng của còi (hãng có thì dùng).
- **Suy giảm qua cửa / tường ΔL:** **CHƯA CÓ NGUYÊN VĂN.**
  - Trị kinh nghiệm hay dùng có trong BS 5839-1 / NFPA 72 phụ lục, nhưng kho FP và repo không có. Tìm FP 3 lần, rỗng.
  - Plugin không được tự đặt số. Phương án:
    - (a) Người dùng nhập ΔL cho cửa / tường, mặc định trống, bắt nhập khi tia đi qua cửa.
    - (b) Mặc định an toàn: điểm sau tường / cửa đóng không được nhận âm từ còi ngoài phòng, tức mỗi phòng phải tự đạt bằng còi trong phòng hoặc ΔL nhập tay. Khu ngủ TCVN ghi rõ "với điều kiện các cửa ra vào đều đóng", nên phương án (b) hợp với khu ngủ.
- **Kiểm tia:** đoạn nguồn – điểm cắt nét tường / cửa nào (giao đoạn thẳng với `List<Point2d[]>` tường của `NenVung`). Đếm vật cản, cộng ΔL.

### 18.3 Cộng nhiều nguồn
- [VL] `L_tổng = 10·log10( Σ_i 10^(L_i/10) )` (cộng năng lượng, các nguồn không tương quan).
- Kiểm ồn nền: `L_tổng − L_nền ≥ 10 (15)`. Kiểm "mức tổng" QCVN H.4: `10·log10(10^(L_tổng/10) + 10^(L_nền/10))` ≥ 75 (70). H.4 định nghĩa "mức âm thanh tổng thể (mức âm thanh của tiếng ồn thường xuyên cùng với âm thanh từ các tín hiệu cảnh báo tạo ra)" (`:25`).

### 18.4 Kiểm thiết bị loa ở 3 m (QCVN 10 H.4)
- Mức tổng ≥ 75 dBA ở 3 m từ tín hiệu (`:25`). Tính: `L(3 m) = Lref − 20·log10(3/rref)`, cộng ồn nền như 18.3.
- Cao lắp: đỉnh loa tường ≥ 2,3 m từ sàn và ≥ 0,15 m dưới trần (`:28`). Lấy cao trần từ người dùng hoặc thuộc tính khối; cao lắp từ thuộc tính block.
- Đèn chớp (TCVN 5.11.3.1.2, `:545-549`): lắp tường cao ≥ 2 m, cách nhau ≤ 45 m. Kiểm bằng khoảng cách hai block `BC_DEN`/`BC_COI_DEN` liền kề trên hành lang.

### 18.5 Mô phỏng bản đồ dB
- Lưới điểm bước 0,5–1 m trong mỗi polyline phòng (bỏ điểm trong tường / cột).
- Mỗi điểm tính 18.2 + 18.3. Tô màu theo ngưỡng:
  - đỏ: < tiêu chí;
  - vàng: đạt mức tối thiểu nhưng thiếu dư so với ồn nền;
  - xanh: đạt;
  - tím: > 105 / 120 dBA.
- Vẽ lên layer riêng (hatch ô lưới hoặc ảnh raster), thêm chú giải, giá trị min / max mỗi phòng.
- Xuất PNG cho thuyết minh (người dùng yêu cầu, `07_CAD/19_TINH_TOAN_PCCC/CLAUDE.md` mục "Người dùng dặn thêm").
- Bảng kết quả mỗi phòng: Lmin, Lmax, L_nền, chênh, ĐẠT / KHÔNG ĐẠT, còi đóng góp chính.

---

## 4. Nhóm 17 — ĐỘ RỌI ĐÈN SỰ CỐ + EXIT (mô phỏng bản đồ lux)

**Điều kiện tiên quyết:** QCVN 10:2025 2.2.1, 2.2.2 (`qcvn10-2025-den-loa.md:6-7`) chuyển toàn bộ sang TCVN 13456. Repo KHÔNG có nguyên văn TCVN 13456:2022. Các trị số dưới lấy từ **FP laws CSDL `pccc`, verified**. Ghi key FP vào sổ căn cứ. Việc trước khi viết mã: chép nguyên văn TCVN 13456:2022 (mục 4.5, 4.6, 5.1, 5.2, Bảng 1) vào `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn13456-2022.md`. Cần bản PDF.

### 17.1 Độ rọi điểm trên sàn
- **Đầu vào:**
  - Quét CAD: vị trí, góc quay block `DEN_SUCO`, `DEN_EXIT`; polyline phòng, hành lang, cầu thang (nhận vùng `NhanVung.cs`); tường để chặn tia (đèn không chiếu xuyên tường).
  - Phải nhập: cao lắp h; đường phân bố cường độ sáng I(θ, φ) chế độ sự cố (file IES/LDT của hãng, hoặc bảng cd/1000 lm × quang thông sự cố). Không có mặc định tiêu chuẩn. `vat_tu.json` không có thông số quang.
- **Công thức** [VL — định luật nghịch đảo bình phương + cosin]:
  - Đèn ở độ cao h trên mặt tính, điểm cách chân đèn d.
  - `θ = atan(d/h)`.
  - `E = I(θ, φ)·cosθ / D²`, với `D = h/cosθ`.
  - Suy ra `E = I(θ, φ)·cos³θ / h²` (lux; I theo cd).
  - Nhiều đèn: `E = Σ E_i` (chỉ thành phần trực tiếp, bỏ phản xạ: an toàn).
  - Hệ số suy giảm theo thời gian, hệ số pin cuối thời gian xả: CHƯA CÓ NGUYÊN VĂN (EN 1838 / BS 5266 không có trong kho). Plugin để ô nhập "hệ số duy trì", mặc định 1, ghi rõ.
- **Mặt tính:** "trên mặt sàn" (5.1.2, 5.1.3, 5.1.6).

### 17.2 Đường thoát nạn
- **Căn cứ:** TCVN 13456:2022 5.1.2 [FP `den.su_co.do_roi.duong_thoat_nan_min`, verified]: "Đối với những đường thoát nạn có chiều rộng đến 2 m, thì độ rọi trung bình theo phương nằm ngang trên mặt sàn dọc theo tâm của đường thoát nạn phải lớn hơn hoặc bằng 1 lux và dải ở giữa với chiều rộng lớn hơn hoặc bằng một nửa chiều rộng của đường thoát nạn phải có được chiếu sáng tối thiểu 50 % giá trị đó".
- Đồng đều 5.1.4 [FP `den.su_co.dong_deu.max_min_max`]: "Tỉ lệ giữa độ rọi lớn nhất và độ rọi nhỏ nhất dọc theo đường tâm của đường thoát nạn và chiếu sáng khoảng trống (chống hoảng loạn) không được lớn hơn 40:1."
- **Quét CAD:** polyline hành lang → đường tâm (trục giữa) + bề rộng W. Có sẵn đường thoát nạn từ `09_THOAT_NAN` (C khác) thì dùng lại.
- **Tính:** điểm cách đều 0,25–0,5 m dọc tâm. `E_tb,tâm`, `E_min`, `E_max`. Dải giữa rộng W/2: E mọi điểm ≥ 0,5 lux.
- **ĐẠT:** `E_tb,tâm ≥ 1 lux`; dải giữa ≥ 0,5 lux; `E_max/E_min ≤ 40`.
- W > 2 m: FP ghi điều kiện "rộng hơn → chia dải 2 m hoặc tính như khoảng trống". Đó là trường `condition` của FP, không phải câu trích. Coi là NGHI cho tới khi có nguyên văn.

### 17.3 Khoảng trống (chống hoảng loạn)
- 5.1.3 [FP `den.su_co.do_roi.khoang_trong_min`]: "Độ rọi trung bình theo phương nằm ngang không được nhỏ hơn 0,5 lux tại mặt sàn tại mọi điểm lỗi của khoảng trống, không bao gồm đường viền 0,5 m theo chu vi khu vực".
- "lỗi" là lỗi chép của "lõi". Câu vừa nói "trung bình" vừa nói "mọi điểm", nên mơ hồ.
- Plugin tính cả E_tb và E_min trên lưới lõi (polyline phòng co vào 0,5 m). Mặc định kết luận theo E_min ≥ 0,5 (chặt hơn), ghi rõ. Cần nguyên văn để chốt.
- Phòng nào bắt buộc có chiếu sáng sự cố: 5.1.1 a–f [FP `den.su_co.vi_tri`, `den.su_co.phong_xa_loi_ra_gt`]. Ví dụ f): phòng có người làm việc, điểm xa nhất tới lối ra gần nhất > 13 m. Quét CAD đo được khoảng cách này (polyline phòng + cửa).
- Miễn: nhà 1 tầng ≤ 200 m², lỗ hở tường ngoài ≥ 80 % [FP `den.su_co.mien.nha_1_tang.*`].

### 17.4 Phương tiện PCCC
- 5.1.6 [FP `den.su_co.do_roi.thiet_bi_pccc_min`]: tủ trung tâm, nút ấn, phương tiện chữa cháy "nếu không nằm trên đường thoát nạn hoặc không nằm trong một phạm vi khoảng trống thì phải được chiếu sáng tối thiểu 5 lux tại mặt sàn".
- Quét CAD: block `BC_TT`, `BC_NUTAN*`, `BC_TOHOP`, `HVT_TU`, `BINH_*`. Tính E tại điểm sàn dưới thiết bị. ĐẠT: ≥ 5 lux.

### 17.5 Giới hạn lóa
- 5.1.5 Bảng 1 [FP `den.su_co.choi_max.*`]: H < 2,5 m → 500 cd; 2,5–3,0 → 900; 3,0–3,5 → 1 600; 3,5–4,0 → 2 500; 4,0–4,5 → 3 500; ≥ 4,5 → 5 000 cd.
- Theo cách viết của đơn vị thiết kế (`mau-thuyet-minh-pccc.md:356-358`): áp trong góc 60°–90° cho đường thoát nạn ngang, khoảng trống; mọi góc cho đường thoát nạn khác. Câu áp dụng góc này CHƯA CÓ NGUYÊN VĂN (FP chỉ có bảng).
- **ĐẠT:** `max I(θ) trong vùng góc ≤ giới hạn Bảng 1 theo h`. Lấy từ file quang hãng.

### 17.6 Biển EXIT, biển chỉ hướng
- Cỡ chữ / cao biển 5.2.7 [FP `den.bien.h_min.cong_thuc`, `den.bien.Z.*`]: `h = L/Z`. Z = 200 (biển chiếu sáng bên trong), 100 (chiếu từ ngoài). L = khoảng cách quan sát xa nhất.
  - Quét CAD: từ block `DEN_EXIT`, tìm điểm xa nhất trong vùng nhìn thấy (cùng phòng / hành lang, không bị tường chắn) → L.
  - ĐẠT: cao biển (thuộc tính block hoặc thư viện) ≥ L/Z.
- Khoảng cách 2 biển liên tiếp ≤ 25 m (5.2.6). Biển tầm thấp ≤ 10 m, đáy cách sàn 150–200 mm (5.2.3). Cao lắp 2–2,7 m hoặc ngay trên cửa cao > 2,7 m; khu không chống khói thấp hơn trần ≥ 0,5 m (5.2.8).
- Độ chói biển khi sự cố ≥ 2 cd/m², nhiều khói ≥ 10 cd/m² (5.2.4). Thông số hãng, chỉ kiểm khai báo.
- Vị trí bắt buộc: 5.2.1, 5.2.2. Miễn: phòng 1 lối ra ≤ 7 m; ≤ 13 m với tường kính ≥ 50 % [FP `den.exit.*`].
- Sơ đồ thoát nạn: tầng > 1 000 m² hoặc ≥ 2 lối ra; cỡ ≥ 600×400 (tầng), 400×300 (phòng); mép dưới 1,5 ± 0,2 m (5.2.9). Diện tích tầng quét được.

### 17.7 Thời gian duy trì
- ≥ 120 min (TCVN 13456 4.5 [FP `den.thoi_gian_min`]).
- Công trình đang thi công: ≥ 1 h, ≥ 0,5 lux ngang trên sàn tại phòng máy phát, phòng biến áp, phòng bơm (QCVN 10 2.2.3 [NV `qcvn10-2025-den-loa.md:8`]).
- Chỉ kiểm khai báo thời gian pin của hãng ≥ 120 min.

### 17.8 Mô phỏng bản đồ lux
- Lưới 0,25–0,5 m trên sàn mỗi vùng. Lõi khoảng trống co 0,5 m. Thêm đường tâm hành lang.
- Màu theo ngưỡng 0,5 / 1 / 5 lux (thang log). Đường đồng mức 0,5 và 1 lux. Ghi E_min, E_tb, E_max, tỉ số max/min mỗi vùng.
- Xuất PNG + bảng. Tia chặn bởi tường (như 18.2).
- **Khu nguy cơ cao** (high risk task area, EN 1838: 10 % độ rọi làm việc, ≥ 15 lux): **CHƯA CÓ NGUYÊN VĂN**. TCVN 13456 trong FP không có mục này. EN 1838 không có trong kho. Không làm cho tới khi có văn bản.

---

## 5. Nhóm đề xuất 19 — NGUỒN ĐIỆN PCCC: máy phát, dây + MCB, sụt áp

`README.md` của dự án con chưa có số cho nhóm này. Đề xuất `19_NGUON_DIEN_PCCC/`. Phiên chính quyết định.

### 19.1 Yêu cầu nguồn (kiểm định tính, không tính số)
- QCVN 06:2022 3.1.10 [FP `vb:qcvn-06-2022#3.1.10` verified]: "Các thiết bị điện của hệ thống bảo vệ chống cháy của nhà phải được cấp điện ưu tiên từ hai nguồn độc lập (một nguồn điện lưới và một nguồn máy phát điện dự phòng)". CHÚ THÍCH: thiết bị có nguồn dự phòng riêng (bơm diesel, tủ có ắc quy) chỉ cần 1 nguồn lưới. Repo chỉ có bản tóm tắt (`02_DIEU_KHOAN/05_THOAT_NAN/MOD_loi_ra_va_cua.md:83`). Nên chép nguyên văn.
- QCVN 10 H.3.2 [NV `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:250`]: bơm chữa cháy điện nối 2 nguồn độc lập.
- TCVN 9206:2012 9.13 (bơm chữa cháy cấp điện hộ loại I) + Phụ lục A [FP `vb:tcvn-9206-2012#9.13`, `#Phụ lục A`, bản tự bóc].
- TCVN 9207:2012 5.3 [FP `vb:tcvn-9207-2012#5.3`, tự bóc]: dây cấp cho phụ tải PCCC (đèn thoát hiểm, trung tâm báo cháy, bơm, quạt tăng áp, thang máy…) phải có vỏ chống cháy.

### 19.2 Công suất máy phát cho phụ tải PCCC
- **Căn cứ công thức: CHƯA CÓ NGUYÊN VĂN.** TCVN 9206 mục 5 là phụ tải tính toán nhà ở / công trình công cộng, không có công thức chọn kVA máy phát (FP chỉ thấy 5.6.2.3, 5.9; `vb:tcvn-9206-2012#5.9`). Excel ghi "MỤC 5 – TCVN 9206" (mục 6.1) là dẫn sai chỗ.
- **Đầu vào:**
  - Quét CAD: đếm block `NUOC_BOM_DIEN`, `NUOC_BOM_BU`, quạt (chưa có mã quạt trong `vat_tu.json`), `BC_TT`, `DEN_*`.
  - Phải nhập: công suất từng thiết bị (từ 10_THUY_LUC/12_BOM, 13_HUT_KHOI, 14_TANG_AP nếu đã tính), cosφ, cách khởi động.
- **Cách tính đề xuất** (ghi rõ "ước tính kỹ thuật, không phải điều khoản"):
  - `P_tt = Kđt·Σ P_i` (kW). Kđt = 1 cho phụ tải PCCC, vì chạy đồng thời khi cháy. TCVN 9206 5.9 nói không tính động cơ dự phòng: bơm dự phòng không cộng.
  - `S_tt = P_tt/cosφ` (kVA).
  - Kiểm khởi động động cơ lớn nhất: `S_kđ = S_tt − P_max/cosφ + k_mở·P_max/(η·cosφ_kđ)`. k_mở theo phương pháp khởi động và dữ liệu máy phát / hãng động cơ: CHƯA CÓ NGUYÊN VĂN.
  - Sụt áp khởi động ≤ 15 % (TCVN 9206 4.5 [FP-s `m898f37156`, "khởi động động cơ: 15 %"]). Đây là tiêu chí đúng để kiểm máy phát khi khởi động, cần đường cong sụt áp của hãng.
- **ĐẠT:** `S_máy phát ≥ max(S_tt·k_dp, S_kđ)`. k_dp do người dùng chọn (không có số tiêu chuẩn).

### 19.3 Dòng làm việc, chọn MCB / MCCB, chọn dây
- `IB = P/(√3·U·cosφ·η)` (3 pha), `IB = P/(U·cosφ·η)` (1 pha) [VL].
- Phối hợp bảo vệ: `IB ≤ In ≤ Iz`, `I2 ≤ 1,45·Iz` — QCVN 12:2014/BXD 2.6.3.1 [FP `de34098a81e5`, "đã kiểm bản chính"].
- `Iz = Iz0 · k_nhiệt · k_nhóm`:
  - Iz0 tra TCVN 9207:2012 Bảng B.52.x (= IEC 60364-5-52) theo cách lắp;
  - hệ số nhiệt Bảng B.52.14, hệ số nhóm Bảng B.52.17 [FP-s `dbb8c9a0158b`].
  - **Bảng Iz đầy đủ: CHƯA CÓ NGUYÊN VĂN** trong repo / FP (chỉ trỏ tên bảng). Cần chép TCVN 9207 Phụ lục B.
- Động cơ bơm chữa cháy: chỉnh định bảo vệ theo dòng khởi động. Không có điều khoản trong kho, nên CHƯA CÓ NGUYÊN VĂN.
- Dây PCCC: vỏ chống cháy (TCVN 9207 5.3); báo cháy: cáp chống cháy chịu lửa 30 min cho mạch điều khiển ngoại vi / kích chữa cháy (TCVN 7568-14 5.14.6, `:611`).

### 19.4 Sụt áp mạch động lực, mạch đèn sự cố
- `ΔU = K·IB·L` (V; L km) — TCVN 9207:2012 10.10 [FP `vb:tcvn-9207-2012#10.10` tự bóc].
- K: Bảng 11 [FP-s `m481fb8c34`]: 1 pha cosφ 0,8: 1,5 mm² 24; 2,5 mm² 14,4; 4 mm² 9,1… V/(A·km).
- Giới hạn:
  - QCVN 12:2014 2.1.7 = 5 % [FP `d661daa52c60`, đã kiểm bản chính];
  - TCVN 9206 4.5 [FP-s]: chiếu sáng sơ tán / sự cố 5 %, động cơ ổn định 5 %, khởi động 15 %;
  - TCVN 9207 10.8 + Bảng 9 [FP-s].
- Quét CAD: chiều dài tuyến dây nguồn theo layer (`DAY_NGUON_15`, `DAY_NGUON_15_FR` — `07_CAD/01_TRI_THUC_VE/ve/so-do-nguyen-ly.md:72`). Số tải trên tuyến: đếm block nối.
- Mạch đèn sự cố có pin riêng: sụt áp chỉ cho chế độ sạc, không quyết định khi cháy. Ghi chú trong nút ?.

---

## 6. Soát Excel tham khảo (`D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel`)

Trong 16 file, không file nào có ắc quy báo cháy, dB còi / loa, lux đèn (đã liệt kê tên sheet cả 16 file). Nhóm C4 chỉ có 3 file dưới.

### 6.1 `Bảng Tính Toán Máy Phát Điện TCVN 9206.xlsx` (Sheet1)
Logic: 8 loại tải. `Pi = SL × P`. `P_PCCC = Σ`. `S = P/0,8`. `S_vh = S × 1,2`. `S_kđ = S_vh + F5×4×1,2`. Kết luận 20 kVA.

| Ô / hằng số | Đánh giá | Lý do, căn cứ |
|---|---|---|
| Tiêu đề "MỤC 5 – TCVN 9206:2012; 11TCN-18-2006" | NGHI | TCVN 9206 mục 5 là phụ tải tính toán, không có công thức máy phát (mục 5.2) |
| H5 `=(162*70*1000)/(102*0.8)/3600` (công suất bơm) | ĐÚNG về dạng (P = ρ·Q·H/(102·η), Q m³/h → /3600) | Chỉ là công suất trục; thiếu hiệu suất động cơ và hệ số dự trữ. Sheet `3_Be_Bom` của file tổng hợp có thêm |
| H4 = 0 (số bơm) | SAI theo bài toán | Bơm điện 38,6 kW bị loại khỏi tổng, trong khi đây là tải lớn nhất cần máy phát (QCVN 10 H.3.2) |
| E7 `=E6+…+K6` | ĐÚNG | Kđt = 1 hợp lý cho phụ tải PCCC (chạy đồng thời) — ý kiến kỹ thuật, không có số tiêu chuẩn |
| L7 `=L6*SQRT(1)+L6` | NGHI | Nhân đôi công suất thang máy, không giải thích. `SQRT(1)` = 1 vô nghĩa |
| E10 `=E9/0.8` ghi "máy biến áp" | ĐÚNG số / SAI tên | S = P/cosφ đúng; nhãn "máy biến áp" sai đối tượng |
| E11 × 1,2 (kdp) | NGHI | Hệ số dự phòng không có nguồn tiêu chuẩn |
| E12 `=E11+F5*4*1.2` | SAI | Cộng kW (F5) vào kVA (thiếu /cosφ); cộng chồng phần chạy của động cơ đã có trong E11; F5 gõ cứng (quạt), không lấy động cơ lớn nhất; bội số 4 không có nguồn |
| Kết luận 20 kVA | SAI | Tự mâu thuẫn: S_kđ = 28,4 kVA > 20 kVA, trái chính tiêu chí ghi trong ô A13 |
| D26 `=17.625*3.5*2.6` | — | Ô lạc, không liên quan |

### 6.2 `bang chon day va mcb.xls` (Sheet1, chỉ đọc được giá trị — xlrd không đọc công thức)
Bảng tra cố định theo cấp công suất 0,5–950 kW: dòng tính, tiết diện tính, dây chọn, MCCB chọn, cho tải thường và động cơ.

| Nội dung | Đánh giá | Lý do |
|---|---|---|
| Cột "TT dòng" (vd 22 kW → 37,6 A tải thường) | ĐÚNG gần đúng | Khớp `I = P/(√3·380·cosφ)` với cosφ ≈ 0,89. Riêng dòng "<1 kW → 0,25 A" SAI (1 kW 1 pha ≈ 4,5–5 A) |
| Cột "TT td" (tiết diện tính, vd 15 kW → 3,5 mm²) | NGHI | Không ghi phương pháp. Tỉ số ≈ 7 A/mm², không phải Iz theo cách lắp. Không có hệ số nhiệt độ, nhóm mạch, sụt áp |
| Cặp dây – MCCB | NGHI | Không kiểm `In ≤ Iz` (QCVN 12 2.6.3.1). Vd 90 kW: 3×70+35 với 3p-200 (tải thường) / 3p-250 (động cơ). Đạt hay không tùy loại cách điện và cách lắp, mà bảng không ghi |
| Không có chiều dài | SAI về phương pháp | Không kiểm sụt áp (TCVN 9207 10.8–10.10). Tuyến dài vẫn ra cùng dây |

Dùng được làm bảng gợi ý ban đầu. Không dùng làm căn cứ.

### 6.3 `BANG_TINH_PCCC_TONG_HOP.xlsx` — sheet `7_May_phat`, `10_Day_MCB`, `DU_LIEU`
Bảng tổng hợp đời sau, tự ghi mức kiểm "C — chưa đối chiếu được nguồn" (ô A3 hai sheet). Đã sửa vài lỗi của 6.1: lấy Pmax bằng MAX, nối công suất bơm từ sheet `3_Be_Bom`.

| Ô | Đánh giá | Lý do |
|---|---|---|
| `7_May_phat!D25 =Kđt·ΣP/cosφ` | ĐÚNG | |
| `D24 =MAX(E14:E21)` | NGHI | Lấy max mọi tải kể cả không phải động cơ; nên lọc tải động cơ |
| `D27 =D26+D24*D10*D9` | SAI | Như 6.1: cộng kW vào kVA, cộng chồng, K_mở = 4 không có nguồn (ô F10 tự ghi "kinh nghiệm") |
| `D28 =MAX(D26,D27)` | Vô nghĩa | D27 luôn ≥ D26 |
| `10_Day_MCB!D16` công thức I | ĐÚNG | |
| `D17 = 1,25·I` | NGHI | "Kinh nghiệm", thiếu bước `In ≤ Iz` |
| `D19, D20` tra bảng `DU_LIEU!A99:E126` bằng `COUNTIF("<"&P)+1` | NGHI nhẹ | Cột A ghi "P từ" nhưng tra theo cận trên (lấy dòng ≥ P), nên thiên an toàn, nhãn sai. Bảng chính là 6.2 |
| `A3` "TCVN 9207:2012 mục 5.3" | ĐÚNG | Khớp FP `vb:tcvn-9207-2012#5.3` |

### 6.4 Lỗi trong mẫu thuyết minh của đơn vị thiết kế (để plugin KHÔNG lặp)
File `07_CAD/01_TRI_THUC_VE/ve/mau-thuyet-minh-pccc.md`:
- `:376-382`: `E = ksd·Φ/S` (phương pháp quang thông trung bình) không có trong TCVN 13456. Không kiểm được "dọc tâm", "mọi điểm lõi", tỉ số 40:1. Φ lấy quang thông 10 W × 100 lm/W (chế độ thường, không phải sự cố). S ghi 1 601,7 m² nhưng thay 820. Phép chia sai: 0,4 × 10 000 / 820 = 4,88, không phải 12,19.
- `:383-388`: h = L/Z ghi L = 85 m nhưng thay 30. Với 85 m: h = 0,425 m > biển 0,202 m chọn, nên KHÔNG ĐẠT.
- `:396-406`: "độ chói L = Φ/2π = 159 cd". Đơn vị cd là cường độ sáng trung bình, không phải độ chói (cd/m²). So với Bảng 1 phải dùng cường độ lớn nhất trong vùng góc, không phải trung bình. NGHI.
- `:417`: "≥ 10 LUX" không có căn cứ trong TCVN 13456 (FP).

---

## 7. Rủi ro

1. **TCVN 13456:2022 chưa có nguyên văn trong repo.** Toàn bộ nhóm 17 dựa vào FP laws. FP ghi verified, nhưng câu 5.1.3 có lỗi chép ("lỗi"); điều kiện góc 60°–90° của Bảng 1 và quy tắc đường > 2 m chưa có câu trích. Phải chép bản chính trước khi mã hoá.
2. **Công thức C.2 (dòng nạp) vỡ chữ.** Mã `SoDo.cs:661` đang dùng một cách đọc, nên cần soát PDF.
3. **Suy giảm âm qua cửa / tường, ồn nền theo loại phòng, hệ số duy trì đèn:** không có nguồn. Nếu plugin tự đặt mặc định là "bịa số". Phải để người dùng nhập, hoặc mặc định an toàn (mỗi phòng tự đạt).
4. **Dữ liệu thiết bị** (dB @1 m của còi / loa, I(θ) và quang thông sự cố của đèn, Iq / Ia báo cháy, cao biển EXIT) không có ở `vat_tu.json`. Kết quả mô phỏng chỉ đúng bằng dữ liệu hãng nhập vào.
5. **Hai bộ tiêu chí âm thanh** (TCVN 7568-14 cho còi, QCVN 10 H.4 cho loa) dễ bị lẫn. Plugin phải gắn bộ tiêu chí theo loại block. Chưa có mã block loa.
6. Máy phát: không văn bản nào cho công thức chọn kVA. Plugin phải ghi "ước tính kỹ thuật". Excel hiện có cho kết luận sai (6.1).
7. Mô hình 20 log r bỏ phản xạ và tính hướng. Phòng lớn có vật cản thì sai lệch. Nút ? phải ghi giới hạn mô hình.

---

## 8. Khoảng trống — CHƯA CÓ NGUYÊN VĂN (cần văn bản, điều)

| Thiếu | Văn bản, điều cần chép |
|---|---|
| Nguyên văn TCVN 13456:2022 | mục 4.5, 4.6, 5.1.1–5.1.6 + Bảng 1 (kèm câu áp góc 60°–90°), 5.2.1–5.2.9 (bản PDF chính) |
| Công thức C.2 sạch | TCVN 7568-14:2025 Phụ lục C, C.2.3 (trang PDF) |
| Suy giảm âm qua cửa / tường; cách tính bản đồ âm | BS 5839-1:2017 (mục 16), hoặc NFPA 72 Phụ lục A.18 — không có trong kho |
| Khu nguy cơ cao, hệ số duy trì, bỏ phản xạ | EN 1838:2013 mục 4.2–4.4; BS 5266-1 — không có trong kho |
| Độ sụt áp cho phép hệ báo cháy | Tài liệu hãng tủ (TCVN 7568-14 5.14.5 không cho số) |
| Bảng Iz, hệ số nhiệt, nhóm | TCVN 9207:2012 Phụ lục B (B.52.2…B.52.17) |
| Bảng K, Bảng 9 nguyên văn | TCVN 9207:2012 10.8–10.10 (FP chỉ secondary) |
| Công thức chọn máy phát, k_mở | Không có trong TCVN 9206. Cần tài liệu hãng máy phát / ISO 8528 nếu muốn |
| Nguyên văn QCVN 06 3.1.10 trong repo | `01_TRI_THUC/` (hiện chỉ tóm tắt ở `MOD_loi_ra_va_cua.md:83`; FP có nguyên văn) |

---

## 9. Đề xuất cho plugin

**Thứ tự làm:**
1. **16_AC_QUY_BAO_CHAY** trước, vì nguồn đủ nhất và đã có mã kiểm tay.
   - Tách lõi `SoDo.cs:659-662` thành lớp thuần dùng chung.
   - Quét vùng → đếm block theo `MA_VT` (dùng `ChonKhu`/`MaThietBi`).
   - Bảng nhập Iq / Ia mặc định từ thư viện hãng.
   - Kiểm TQ ≥ 24, TA ≥ 0,5.
   - Chốt C.2 trước khi bật dòng nạp.
2. **18_AM_THANH_BAO_CHAY**.
   - Tiêu chí: nguyên văn đủ.
   - Mô hình [VL]: dễ viết lõi thuần + ca thử tay (1 nguồn: 90 dBA@1 m → 4 m = 77,96 dBA; 2 nguồn bằng nhau +3,01 dB).
   - Bản đồ dB, mặc định "không truyền qua tường / cửa đóng".
   - Thêm mã block loa vào `03_DU_LIEU/vat_tu.json` (nguồn DUY NHẤT vật tư, phiên chính sửa).
3. **17_DO_ROI_SU_CO**, chỉ sau khi chép TCVN 13456 vào `01_TRI_THUC/09_DEN_LOA_SU_CO/`.
   - Lõi E = I·cos³θ/h², đọc file IES (LM-63) / EULUMDAT.
   - Bản đồ lux, đường tâm hành lang, lõi khoảng trống, điểm thiết bị PCCC.
   - Kiểm EXIT h = L/Z, khoảng cách 25 m.
4. **19_NGUON_DIEN_PCCC** sau cùng: sụt áp K·I·L, IB ≤ In ≤ Iz (khi có bảng Iz), máy phát ghi "ước tính".

**Dữ liệu CAD cần quét:**
- Block theo `MA_VT`: báo cháy, còi, loa, đèn, EXIT, `BC_TT`, `HVT_TU`, `BINH_*`, bơm. Lấy vị trí, góc, thuộc tính cao lắp.
- Polyline phòng + tên phòng → loại phòng (ngủ, hành lang, cầu thang, khoảng trống); diện tích tầng.
- Nét tường + cửa (chặn tia âm / sáng).
- Đường tâm, bề rộng hành lang.
- Tuyến dây theo layer + chiều dài; điểm đấu thiết bị trên tuyến.
- Cao trần (nhập hoặc thuộc tính vùng).

**JSON đề xuất cho `03_DU_LIEU_TINH/`** (mỗi file ghi `nguon`, `do_tin`, `ngay`):
- `tieu_chi_am_thanh.json`: hai bộ `tcvn7568_14_5_11_2` và `qcvn10_H4`. Trị: min, vượt nền, max, khu ngủ, cao đo, ngưỡng 95 dBA, cao lắp 2,3 / 0,15 m, đèn chớp 2 m / 45 m. Mỗi trị kèm `file:dong`.
- `tieu_chi_den_su_co.json`: 1 / 0,5 / 5 lux, 40:1, viền 0,5 m, Bảng 1 (H → cd), Z 100/200, 25 m, 10 m, 2–2,7 m, 2 / 10 cd/m², 120 min, 13 m / 7 m, sơ đồ 1 000 m². Mỗi trị kèm key FP. Đổi sang `file:dong` khi đã chép nguyên văn.
- `nguon_bao_chay.json`: TQ 24, TA 0,5, hs 1,25, Fc 2 (CHÚ THÍCH C.1.1), tq_nạp 5, t_nạp 24; 0,75 / 0,5 mm², 100 Ω.
- `thiet_bi_bao_chay.json` (dữ liệu hãng, `do_tin: "hang"`): mã → Iq µA, Ia mA, dB@1 m, hướng, điện áp min.
- `thiet_bi_den.json` (dữ liệu hãng): mã → quang thông sự cố, đường cong I(θ) hoặc tên file IES, cao biển, thời gian pin.
- `dien_sut_ap.json`: Bảng K (TCVN 9207 Bảng 11), giới hạn % (QCVN 12 2.1.7, TCVN 9206 4.5). Ghi `do_tin: secondary` cho tới khi có bản chính.
- **Không đưa vào JSON:** ΔL cửa / tường, ồn nền mặc định theo loại phòng, k_mở máy phát, hệ số duy trì đèn (CHƯA CÓ NGUYÊN VĂN). Chỉ để ô nhập.
