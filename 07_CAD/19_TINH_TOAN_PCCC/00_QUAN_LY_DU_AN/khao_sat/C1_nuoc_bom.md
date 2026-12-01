# Khảo sát C1 — Tri thức + công thức nhóm NƯỚC CHỮA CHÁY và BƠM (plugin `19_TINH_TOAN_PCCC`)

Agent khảo sát, chỉ đọc (2026-12-01). Phạm vi: sprinkler đầu kín, drencher / màn nước, pre-action (Sprinkler-Drencher điền khí), bọt đầu kín / đầu hở
(nở thấp, trung, cao), họng nước vách tường, bơm (công suất, đặc tính, ghép, bù áp, dự phòng), bể. Phép tính của nhóm này đi vào
`10_THUY_LUC/`, `11_BOT_FOAM/`, `12_BOM/` (theo `07_CAD/19_TINH_TOAN_PCCC/README.md`).

Quy ước trích nguồn:
- **[7336 tr.N]** = `D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\03_Tieu chuan TCVN\Chua chay bang nuoc - sprinkler - hong nuoc\TCVN 7336_2021.pdf`, trang N của PDF (PDF có lớp chữ, đã đọc nguyên văn bằng pymupdf). File này NẰM NGOÀI repo: xem khoảng trống K1.
- **[H:dòng]** = `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:dòng` (QCVN 10:2025/BCA Phụ lục H, chép từ bản scan).
- **[KBT:dòng]** = `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:dòng` (sổ tri thức + bài học người dùng đã duyệt).
- **[4513:dòng]** = `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md:dòng`.
- **[C07 tr.N]** = `D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\05_Tai lieu tap huan - chuyen de C07\Tài liệu tập huấn hệ thống sprinkler.pdf` trang N.
- **[FP:key]** = `mcp__fp__laws_get` database `pccc` (độ tin ghi kèm); **[FP:id]** = `mcp__fp__knowledge_search` note/excerpt.
- **[TL:dòng]** = `04_BACKEND/shared/src/thuy_luc.ts:dòng` (lõi tính TS hiện có).

---

## 0. Kết luận nhanh

1. **Nguồn chính đủ cho sprinkler / drencher / bọt nở cao**: TCVN 7336:2021 Phụ lục B (thuật toán, công thức, Bảng B.1–B.3) và Phụ lục C (bọt nở cao)
   đọc được nguyên văn [7336 tr.34–43]; họng nước, bể, bơm dự phòng theo QCVN 10:2025 Phụ lục H đã có trong repo [H:139–251]. FP có các khoá
   `sprinkler.*` của TCVN 7336 ở mức **verified** (Bảng 1/2/3, chú thích, Bảng B.3, 5.2.3, 5.2.11, 5.2.24…).
2. **Không có nguyên văn** (không bịa số): đường đặc tính bơm, ghép song song / nối tiếp, hệ số dự trữ động cơ, cỡ bơm bù, điểm kiểm 150 % / 65 % / 140 %
   (chỉ có biểu đồ tập huấn C07 tr.37), công thức Hazen-Williams (NFPA 13), thời gian nạp nước pre-action, thời gian phun màn nước, bọt nở thấp/trung
   cho bể chứa. Những phép này plugin làm theo vật lý + catalogue, gắn nhãn "dẫn xuất / thông lệ", không ghi là điều khoản.
3. **Lõi `thuy_luc.ts` đúng thuật toán B.2–B.3 và có test khớp Excel**, nên CHUYỂN sang C# (plugin phải chạy trong AutoCAD, không phụ thuộc Node). Khi chuyển
   phải sửa 5 điểm nghi sai (mục 3.2): nghi cộng TRÙNG tổn thất cuộn vòi khi áp lăng lấy từ Bảng H.7; bể cố định 60 phút; lưu lượng ngoài nhà vào bể chỉ 2 h ở
   một nhánh; 20 % cục bộ tính trên (PJ − P1) khi PVT thắng; cộng `P_van` lên trên 20 % (B.3.13 đã gồm bộ điều khiển).
4. **Excel tham khảo**: 2/6 file dùng được làm đối chiếu (`BANG_TINH_PCCC_TONG_HOP.xlsx` sheet 1, 2, 3, 9; `Bảng Tính Foam Bội Số Nở Cao.xlsx`);
   `Bảng Tính Toán Bơm SP241…xlsx` có sheet hỏng (tra nhầm cột → tổn thất 10⁶⁹ m) và trích văn bản hết hiệu lực; `Bảng Tính Thủy Lực Sprinkler, Tủ Vách Tường.xls`
   chọn lưu lượng nhỏ hơn Qmin Bảng 1 (vi phạm B.3.1). `Công Thức Tính Ống.xls` là bảng khối lượng **ống gió** — ngoài nhóm C1.
5. **Dữ liệu CAD**: số đầu, vị trí đầu, chiều dài + DN ống theo layer `PCCC_<mã>`, diện tích vùng tính đều quét được (khảo sát B); thiếu **đồ thị mạng ống** và
   **cao độ** (khảo sát B GAP d) — đây là việc nền phải làm trước khi tính thủy lực tự động từ bản vẽ.

---

## 1. Nguồn đã tra

| Nguồn | Đường dẫn / id | Dùng cho | Độ tin |
|---|---|---|---|
| TCVN 7336:2021 toàn văn | [7336] (PDF ngoài repo) | Bảng 1–4, 5.1–5.8, 6, Phụ lục B, C | bản chính, chữ PDF |
| TCVN 7336 trong repo | chỉ có tóm tắt + bài học [KBT:1–85]; file "toàn văn" `runner/cache/van_ban/TCVN 7336_2021.pdf.txt` mà [KBT:2] trỏ tới **không còn tồn tại** | | đường dẫn hỏng |
| QCVN 10:2025 Phụ lục H | [H:7–251] | họng nước H.2, cấp nước ngoài nhà H.1, trạm bơm H.3 | chép từ scan (đã duyệt) |
| QCVN 10:2025 2.5 | `01_TRI_THUC/07_BAO_CHAY/qcvn10-2025-bao-chay-chua-chay-tu-dong.md:11–12` | đối tượng trang bị; 2.5.2 viện dẫn TCVN 7336, 13926, 14496, NFPA 15… | đã duyệt |
| QCVN 10:2025 2.3, 2.4, Phụ lục B, C | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-nuoc-chua-chay.md:5–72` | nhà nào phải có họng / cấp nước ngoài nhà | đã duyệt |
| TCVN 4513:1988 mục 6.19 | [4513:5–25] | tổn thất cuộn vòi `h = Kp·q²·l` | bản đọc sạch |
| Tập huấn C07 sprinkler | [C07] | Ω ≤ 12/9 m² (tr.21), ví dụ 14 đầu (tr.27), H_CT (tr.30), bơm 150/65/140 (tr.37 biểu đồ) | tài liệu tập huấn, không phải văn bản QPPL |
| FP laws `pccc` | `sprinkler.bang1.*`, `sprinkler.bang2.*`, `sprinkler.bang3.*`, `sprinkler.dn.*`, `sprinkler.cum.*` | trị số TCVN 7336 | verified; `sprinkler.bang1.*.s_dau_max_dan_xuat` = **uncertain, usable:false** |
| FP knowledge | `d5c77db23113` (B.1.9 vận tốc, 5.5), `d430b308036e` (5.1, 5.2.3), `m92182d087` (H.2), `mabd208e77` (4513 6.16 cục bộ 0,2), `ma184ed0dd` (HW, secondary), `m492704d6b` (kịch bản bơm, experience) | | như ghi |
| FP không có | NFPA 20, bơm bù, ghép bơm, SP 5.13130 / SP 485, pre-action, bọt nở trung | | — |
| Dữ liệu repo | `03_DU_LIEU/ong_nhanh_dn.json:1–11`, `03_DU_LIEU/vat_tu.json` (mã `SPR_*`, `HVT_TU`, `NUOC_BOM_*`, `ONG_DN*`) | | |
| Lõi + test | [TL:1–260], `04_BACKEND/shared/test/thuy_luc.test.ts` (11 ca), `chon_so_dau.test.ts` (4 ca), `04_BACKEND/test/thuy_luc.test.ts` (3 ca) | | |
| Excel mẫu repo | `08_BANG_TINH/thuy_luc/MAU_THUY_LUC_7336.xlsx`, `o_nhap.json`, `mẫu 2 hàng ko cùng đặc tính.xlsx` (chưa commit), `vi_du/*.json` | | |

---

## 2. Phép tính (khuôn chung)

Ký hiệu đơn vị dùng xuyên suốt (theo [7336 tr.35–41] và [TL:4]): Q, q l/s; P MPa; L m; DN mm; KT l⁶/s²; A s²/l⁶; Z = H/100 MPa (H m).
"Quét CAD" = dữ liệu lấy bằng quét chọn vùng trên AutoCAD (API đề xuất ở `khao_sat/B_api_quet_vung.md` mục 3).

### N01 Thông số thiết kế theo nhóm nguy cơ (i, Qmin, Smin, t, Lmax)
- Mục đích: chốt cường độ phun, lưu lượng tối thiểu, diện tích tính toán, thời gian, khoảng cách tối đa. Bắt buộc với mọi hệ sprinkler / drencher / bọt theo
  5.1.3 [7336 tr.10]; nhà nào phải trang bị: QCVN 10:2025 2.5.1, Phụ lục A (`qcvn10-2025-bao-chay-chua-chay-tu-dong.md:11`).
- Đầu vào: [phải nhập] nhóm nguy cơ (Phụ lục A TCVN 7336 [7336 tr.32–33]), chất chữa cháy (nước / dung dịch bọt), chiều cao phòng, chiều cao xếp hàng (kho 5–7),
  hạng nguy hiểm cháy (cho thời gian bọt). [quét CAD] Stt = diện tích vùng tính thực tế (đa giác vùng đầu phun hoạt động).
- Công thức:
  1. Phòng < 10 m: tra Bảng 1 [7336 tr.10]. 10–20 m: Bảng 3 [7336 tr.12–13] (chú thích 4 Bảng 1 [7336 tr.11]). Kho nhóm 5, 6, 7 hàng ≤ 5,5 m: Bảng 2 [7336 tr.11–12];
     phòng kho > 10 m: tăng 10 % Q và i cho mỗi 2 m (chú thích 3 Bảng 2 [7336 tr.12]; [FP:sprinkler.bang2.ct3.tang_moi_2m] verified). Hàng > 5,5 m: ngoài Bảng 2 (chú thích 5) → TCVN 14496:2025.
  2. Stt < S: `Q_yc = Qmin·Stt/S` (chú thích 5 Bảng 1 [7336 tr.11], chú thích 4 Bảng 3 [7336 tr.13]; [FP:sprinkler.bang1.ct5.he_so_giam_q] verified). Stt > S: KHÔNG tăng Qmin theo tỷ lệ (tiêu chuẩn không quy định).
  3. Nước có phụ gia thấm ướt: i, Q giảm 1,5 lần (chú thích 3 Bảng 1; [FP:sprinkler.bang1.ct3.phu_gia_giam]).
  4. Thời gian bọt nở thấp / trung: 25 min nhóm 7, 15 min hạng A, B, C1, 10 min C2, C3 (chú thích 1(2) Bảng 1 [7336 tr.11]).
- Bảng số cần: Bảng 1 (nhóm 1–7, nước + bọt), Bảng 2 (5 dải cao xếp × nhóm 5/6/7 × nước/bọt), Bảng 3 (5 dải cao × nhóm 1, 2, 3, 4.1, 4.2 × nước/bọt, i, Q, S).
  Lõi hiện chỉ có Bảng 1 + 3 phần NƯỚC nhóm 1–4.1 [TL:34–45]; thiếu Bảng 2, nhóm 4.2, mọi cột bọt.
- ĐẠT / KHÔNG ĐẠT: không phải phép kiểm; là đầu vào. Báo lỗi khi cao phòng > 20 m (5.2.2 [7336 tr.14]), nhóm 7 bằng nước (Bảng 2 ô "-").
- Hình: bảng tra có tô ô đang dùng (nút "?" hiện đúng trang bảng).
- Thiếu: Phụ lục A TCVN 7336 chưa chép nguyên văn vào `01_TRI_THUC/` (FP có note phân nhóm `m0b48fd9c3` verified); TCVN 14496:2025 chưa chép (chỉ tóm tắt [KBT:6]).

### N02 Bố trí đầu phun và số đầu vùng tính
- Mục đích: kiểm khoảng cách, diện tích bảo vệ 1 đầu, số đầu tối thiểu trong vùng tính; B.1.8 [7336 tr.34] bắt buộc đánh dấu vùng tính tại đầu chủ đạo.
- Đầu vào: [quét CAD] vị trí từng đầu (`ThietBiTrongVung`, mã `SPR_DAU_*`), tường (khoảng cách đầu–tường), dầm (khoang dầm, `09_PCCC/06_DAM`), đa giác vùng tính,
  đếm ntt,tk; [phải nhập] cấp K0–K3 của trần / tường, độ dốc mái.
- Công thức:
  1. `n ≥ S/Ω`, `Ω = L²` (B.3.2 [7336 tr.39]); theo cách làm người dùng chốt: Ω = Stt/ntt,tk là KẾT QUẢ [KBT:11–16].
  2. `a ≤ Lmax` (Bảng 1), `a ≥ 1,5 m` (5.2.22 [7336 tr.16]); đầu–tường ≤ Lmax/2 (K0, K1) hoặc ≤ 1,2 m (K2, K3) (5.2.22); mái dốc > 1/3: ≤ 1,5 m (K0), ≤ 0,8 m (5.2.16 [7336 tr.15]).
  3. `an·ad ≤ 12 m²` nhóm 1–3, `≤ 9 m²` nhóm 4–7: **chỉ có ở tập huấn C07** [C07 tr.21: "an x ad ≤ 12 m2 (với nhóm 1 - 3) và 9 m2 với nhóm 4 – 7"]; TCVN 7336 không có
     điều này (FP đánh `sprinkler.bang1.*.s_dau_max_dan_xuat` uncertain, usable:false). Plugin ghi căn cứ "Tập huấn C07", không ghi "TCVN 7336 Bảng 1" như [TL:56], [TL:148].
  4. Khoang dầm > 0,3 m (K0, K1) / > 0,2 m (khác): đầu trong từng khoang (5.2.11 [7336 tr.15]); vật cản > 0,75 m cao ≥ 0,7 m: thêm đầu dưới (5.2.15).
  5. Vùng tính: hàng xa đủ đầu, hàng cuối lấy đầu gần nút ống chính nhất, tăng n tới khi Q_CT ≥ Q_yc ([KBT:23], [KBT:60]; [C07 tr.27] ví dụ S 120 m², 3×3 m → 14 đầu).
- Bảng số: Lmax (Bảng 1), 12/9 m² (C07), 1,5 / 1,2 / 0,8 m.
- ĐẠT: mọi điều kiện 2–4 thỏa, ntt,tk ≥ ⌈S/Ω⌉. KHÔNG ĐẠT: chỉ ra đầu vi phạm (tô đỏ trên bản vẽ).
- Hình: lưới đầu + vòng tròn bảo vệ, khung vùng tính, đầu chủ đạo đỏ (như `scripts/khoanh_thuy_luc.py` [KBT:65] nhưng vẽ trong CAD).
- Thiếu: nguyên văn TCVN cho "≤ 12/9 m²" (chỉ có C07; gốc có thể là SP 5.13130 — CHƯA CÓ NGUYÊN VĂN SP 5.13130 / SP 485 trong repo và FP).

### N03 Lưu lượng và áp đầu chủ đạo; đổi hệ số K
- Mục đích: áp yêu cầu tại đầu chủ đạo (B.1.9 gạch 1 [7336 tr.34]).
- Đầu vào: [quét CAD] Stt, ntt,tk (→ Ω), mã đầu (→ K từ `03_DU_LIEU_TINH`); [phải nhập] K catalogue nếu block không mang thuộc tính, áp tối thiểu hãng.
- Công thức:
  1. `q1 = 10·K·√P` (B.2.2 [7336 tr.35]; K l/(s·MPa^0,5)). Lõi dùng dạng `q = K'·√P` với `K' = 10·K` [TL:10], [KBT:5].
  2. `q1min = Ω·i`, `P1 = (q1/K')²` [KBT:14].
  3. Đổi K hệ Mỹ: `K' [l/(s·MPa^0,5)] = K[gpm/psi^0,5] × 3,785412/60 / √0,0068948 = 0,7598·K` (định nghĩa đơn vị; [TL:66], test `kTuGpm(8) = 6,078`).
- ĐẠT: `0,05 MPa ≤ P1 ≤ 1 MPa` (5 m.c.n theo catalogue [KBT:29]; 1 MPa: 5.1.4 [7336 tr.13]); cường độ và áp phù hợp tài liệu hãng (B.1.9 gạch 4 [7336 tr.35]).
- Thiếu: Hmin 5 m chỉ có ở C07 / catalogue, không có trong TCVN 7336 (giữ là cảnh báo, không là KHÔNG ĐẠT).

### N04 Tổn thất đoạn ống, vận tốc, chọn DN
- Mục đích: tổn thất dọc đường từng đoạn (B.2.5, B.3.11), kiểm vận tốc (B.1.9), chọn DN sơ bộ (B.3.3).
- Đầu vào: [quét CAD] chiều dài + DN từng đoạn (layer `PCCC_ONG_DN*`, `ChieuDaiTuyen`), số đầu sau mỗi đoạn (cần đồ thị mạng ống — GAP); [phải nhập] loại ống
  (thép hàn điện / thép dẫn khí và nước / nhựa theo hãng), đoạn đứng (chiều cao).
- Công thức (nguyên văn B.2.5 [7336 tr.36], B.3.11 [7336 tr.41]):
  `ΔP = Q²·L/(100·KT)` hoặc `ΔP = A·Q²·L/100`; `v = 4Q/(1000·π·d²)` với d (m) đường kính trong.
  Đường kính theo vận tốc: B.2.4 ghi `d = 1000·√(4Q/(π·μ·v))` [7336 tr.36] — **NGHI đơn vị**: Q l/s phải đổi m³/s (Q/1000) mới ra mm; lõi tính đúng [TL:73].
  Ống nhựa: tổn thất theo hãng, DN theo đường kính NGOÀI (B.2.7 [7336 tr.37], 5.5.26 [7336 tr.21]).
- Bảng số: Bảng B.1 A theo DN và 3 độ nhám [7336 tr.36]; Bảng B.2 KT theo loại ống, OD, dày [7336 tr.36–37] (dấu * = mạng ngoài nhà). Lõi có KT thép dẫn khí và nước +
  d trong (OD − 2t, khớp Bảng B.2) [TL:27–31]. Tiêu đề cột KT ghi "x 10-6 l6/s2" nhưng mọi bảng tính, C07 và lõi dùng thẳng số trong bảng → coi là lỗi in (**NGHI** văn bản, không đổi cách tính).
  Bảng B.3 DN ↔ số đầu [7336 tr.39–40] = đúng nội dung `03_DU_LIEU/ong_nhanh_dn.json` (file ghi "chưa ghi số hiệu điều khoản" `:2`; nay xác định được: **TCVN 7336:2021 Phụ lục B Bảng B.3**,
  [FP:sprinkler.dn.*] verified; DN70 của bảng ↔ `ONG_DN65`).
- ĐẠT: `v ≤ 10 m/s` mọi đoạn, `v ≤ 2,8 m/s` ống hút (B.1.9 [7336 tr.34]; [FP:d5c77db23113]). DN không nhỏ hơn Bảng B.3 chỉ là CẢNH BÁO (bảng "gần đúng").
- Hazen-Williams: KHÔNG có trong TCVN 7336; chỉ để đối chiếu (NFPA 13, [FP:ma184ed0dd] secondary; `BANG_TINH_PCCC_TONG_HOP.xlsx` sheet 1 cột K dùng C = 120 ướt, 100 khô / pre-action).
  Thiếu: CHƯA CÓ NGUYÊN VĂN NFPA 13 (công thức HW, bảng C).
- Hình: tô màu đoạn ống theo vận tốc (xanh < 5, vàng 5–10, đỏ > 10 m/s), nhãn Q/v/ΔP trên từng đoạn.

### N05 Cân bằng nhánh, hàng, đặc tính Bp (mạng cụt)
- Mục đích: lưu lượng từng đầu tăng dần về nguồn (B.1.9 gạch 3), cân bằng áp tại nút.
- Đầu vào: [quét CAD] đồ thị: nhánh trái / phải của từng hàng, đầu trên mỗi nhánh, chiều dài đoạn, DN (GAP đồ thị); [phải nhập / tự nhận] đối xứng hay không, một phía.
- Công thức (nguyên văn [7336 tr.37–39]):
  `P2 = P1 + P1-2` (B.2.8); `q2 = 10K√P2` (B.2.9); `Q2-a = q1 + q2` (B.2.10.1); `Pa = P2 + P2-a` (B.2.10.4); đối xứng `QI = 2·Q2-a` (B.2.10.6);
  `BpI = QI²/Pa` (B.2.10.9); `Pb = Pa + Pa-b` (B.2.10.11); `QII = √(BpI·Pb)` (B.2.10.12, **dùng Pb**, lỗi Excel mẫu F106 [KBT:49]);
  bất đối xứng: lấy áp lớn hơn, `Q3-a = Q'3-a·√(Pa/P'a)` (B.2.11.3), `QI = Q2-a + Q3-a` (B.2.11.4).
  Nhánh một phía: QI = Q nhánh (không nhân 2) [KBT:21]; hàng cấu trúc khác: Bp riêng (`hang_rieng`, [TL:13], [TL:117–121]).
- ĐẠT: `Q_CT = Σqi ≥ Q_yc` (B.3.1 `QH ≤ QC` [7336 tr.39]; [KBT:39] lỗi 4: tăng ống không làm tăng Q). KHÔNG ĐẠT → tăng số đầu / áp đầu chủ đạo (q1DatQmin, chonSoDau [TL:166–173], [TL:241–260]).
- Hình: sơ đồ không gian nhánh + nút a, b…n (B.1.7 [7336 tr.34]), bảng nút.

### N06 Mạng vòng
- Công thức: "tính tương tự mạng cụt, nhưng ở mức 50 % lưu lượng nước tính toán cho mỗi nửa vòng" (B.2.12 [7336 tr.39]). Vòng không đối xứng: lấy nửa vòng dài hơn [KBT:57];
  đoạn ống góp sát bơm mang cả lưu lượng [KBT:24]; 2 trục cấp mỗi trục ½ Q (người dùng chốt [KBT:24]).
- Đầu vào: [quét CAD] chu vi vòng, điểm cấp, điểm xa nhất (≈ chu vi/2); [phải nhập] số trục cấp nếu bản vẽ không thể hiện.
- ĐẠT: như N05 + vận tốc. Kịch bản cô lập một hướng (một nhánh mang cả Q, tổn thất ≈ 4 lần) chỉ là kiểm bổ sung [FP:m492704d6b] experience; 5.5.3 [7336 tr.19] cho phép không tính ngắt đoạn sửa chữa.
- Thiếu: B.2.12 là gần đúng; giải mạng vòng thật (Hardy-Cross) không có trong TCVN — nếu làm, ghi "dẫn xuất".

### N07 Lưu lượng và cột áp yêu cầu tại bơm (sprinkler, có / không họng)
- Công thức (nguyên văn B.3.9 [7336 tr.40–41]): `PB = PDĐ1 + PDĐ2 + ΣPCB1 + PCB2 + PĐP + Z − PH = PCT − PH`, `Z = H/100`.
  Cục bộ gần đúng: 20 % tổn thất dọc đường, ĐÃ GỒM bộ điều khiển; không cần với bọt nồng độ ≤ 10 % (B.3.13 [7336 tr.42]). Cục bộ bộ điều khiển chính xác:
  `PCB2 = (ξVTH + ξK)·γ·Q²` sprinkler, `(ξVTH + 2ξK)·γ·Q²` drencher (B.3.12 [7336 tr.41]) — **NGHI đơn vị** (γ kg/m³, Q m³/h, kết quả ghi "m"): plugin dùng ΔP catalogue van.
  Họng chung bơm: `Q = QCCTĐ + QTN` (B.3.8 [7336 tr.40]); họng là nhánh song song: áp nút lấy max, không cộng áp [KBT:41]; sprinkler + màn nước `QCCTĐ = Qs + Qd` (B.3.7).
- Đầu vào: [quét CAD] chiều dài ống từ vùng tính về trạm bơm (theo layer), vị trí trạm bơm (block `NUOC_BOM_*`); [phải nhập] cao độ đầu chủ đạo và trục bơm (Z), mực nước thấp nhất (PH; hút âm thì PH < 0).
- ĐẠT: `PB` tại bộ điều khiển ≤ 1 MPa (B.3.14 [7336 tr.42], 5.5.12 [7336 tr.20]); áp tại họng ≤ 0,4 MPa khi kết hợp (5.2.23 [7336 tr.16]); Q_CT ≥ Q_yc.
- Hình: biểu đồ cột áp chồng (PĐP, PDĐ, PCB, Z, −PH).
- Thiếu: ΔP cụm van báo động theo catalogue (C07 tách HCB2 [C07 tr.30]) — xem mâu thuẫn ở 3.2 (d).

### N08 Thời gian và thể tích bể
- Công thức: `W = 3,6·Σ(Qi·ti[h])` m³. Sprinkler: t theo Bảng 1/2 (B.3.15 [7336 tr.42]); họng kết hợp: t = t sprinkler (B.3.16 [7336 tr.42], H.2.9 [H:222]); họng riêng: 1 h (H.2.9);
  ngoài nhà: 3 h, ngoại lệ 2 h / 1 h (H.1.3.3 [H:101–106]); được tính nước bổ sung trong thời gian chữa cháy (5.7.12 [7336 tr.24], H.1.5.4 [H:129]).
- ĐẠT: số bể ≥ 2, mỗi bể 50 %, cho phép 1 bể khi ≤ 1 000 m³ (5.7.13 [7336 tr.24]); H.1.5.6 [H:132]; thời gian phục hồi (H.1.3.4 [H:107]), `ΔW = W(K−1)/K` nếu không đủ.
- Đầu vào: chủ yếu phải nhập (chọn hệ, Q từ N07/N13); [quét CAD] diện tích đáy bể (polyline) × chiều cao → kiểm dung tích bể vẽ.

### N09 Drencher / màn nước (đầu hở, deluge)
- Mục đích: lưu lượng khi TOÀN BỘ đầu trong cụm phun.
- Công thức: `Qd = Σ qn` mọi đầu trong khu (B.3.6 [7336 tr.40]); tính mạng khi tất cả đầu trong cụm kích hoạt (B.1.9 gạch 5 [7336 tr.35]); i theo Bảng 1–3 (chú thích 6 [7336 tr.11]);
  khoảng cách đầu được lớn hơn Bảng 1 nếu đủ i cho toàn khu (chú thích 8). Màn nước: cửa ≤ 5 m: 1 dải, `1 l/s` cho 1 m dài (5.3.2.4 [7336 tr.17]); > 5 m thay bộ phận ngăn cháy:
  2 dải, mỗi dải ≥ `0,5 l/s·m`, cách nhau 0,4–0,6 m, so le, đầu cách tường ≤ 0,5 m (5.3.2.5); tăng giới hạn chịu lửa tường: 2 dải 2 phía, ≥ 0,5 l/s·m, cách tường ≤ 0,5 m (5.3.2.6 [7336 tr.18]);
  không chất cháy trong 2 m (5.3.2.7). Ống kích hoạt ≥ 15 mm (5.3.1.3).
- Đầu vào: [quét CAD] chiều dài màn (polyline layer màn nước), số đầu và vị trí trên màn, bề rộng cửa (cửa có bề rộng — GAP b khảo sát B); [phải nhập] K đầu hở, chức năng màn.
- ĐẠT: `Σq / L_màn ≥ 1` (hoặc ≥ 0,5 mỗi dải); cường độ khu ≥ Bảng 1–3.
- Thiếu: **thời gian phun màn nước** — TCVN 7336 không quy định (đã đọc 5.3 [7336 tr.17–18]); chỉ QCVN 04:2021 SĐ1 2.10.2.1 f) cho khu sạc ô tô điện "duy trì ít nhất 1 giờ"
  [FP:mbe691daa0] verified. CHƯA CÓ NGUYÊN VĂN quy định chung (Excel trích "H.1.2 QCVN 06:2010" — hết hiệu lực).

### N10 Pre-action (Sprinkler-Drencher điền khí) và sprinkler khô
- TCVN 7336 gọi là hệ **Sprinkler-Drencher** điền nước / điền khí (1) / điền khí (2) (5.4.1–5.4.2 [7336 tr.18]); tính thủy lực theo Phụ lục B (5.4.4); điền khí tính thêm 5.2, 5.3.1 (5.4.6 [7336 tr.19]);
  thời gian đáp ứng điền khí (2) tính cả thời gian giảm áp khí tới mức công tắc áp lực (5.4.5).
- Yêu cầu số: ống khô: thời gian từ đầu kích hoạt tới phun ≤ 180 s, vượt thì bộ tăng tốc / xả khí (5.2.4–5.2.5 [7336 tr.14]); bơm khí đầy ống ≤ 1 h (5.2.7 [7336 tr.15]);
  máy nén bù rò với tốc độ thấp hơn 2–3 lần tốc độ xả khi kích hoạt đầu chủ đạo (5.2.8); máy nén tắt khi áp < áp làm việc tối thiểu 0,01 MPa (5.2.9); máy nén độc lập mỗi cụm (5.7.17 [7336 tr.24]);
  ống khô chỉ đầu hướng lên / ngang (5.2.20 [7336 tr.16]); dưới 5 °C chỉ hướng lên / ngang (5.4.3).
- Công thức plugin (DẪN XUẤT, không phải điều khoản): thể tích ống `V = Σ π·d²/4·L` (d trong, quét CAD theo DN + chiều dài); thời gian nạp nước ước `t ≈ V / Q_nạp`; cảnh báo nếu ước > 180 s.
- Thiếu: CHƯA CÓ NGUYÊN VĂN phương pháp tính thời gian đáp ứng / giới hạn dung tích ống (NFPA 13 phần ống khô) và hệ số C cho ống khô (NFPA 13).

### N11 Bọt bội số nở thấp / trung (sprinkler, drencher bọt — bề mặt)
- Công thức: thủy lực như N04–N07 với i, Q, S cột "dung dịch chất tạo bọt" Bảng 1–3; không cộng 20 % cục bộ khi nồng độ ≤ 10 % (B.3.13); thời gian theo chú thích 1(2) Bảng 1.
  Lượng chất tạo bọt (DẪN XUẤT từ định nghĩa nồng độ, TCVN 7336 không cho công thức cho nở thấp): `V_ctb = c/100·(Q_dd·t·60/1000 + V_ống)` m³, nhân 2 cho dự trữ 100 % (5.7.19 [7336 tr.24]),
  cộng lượng tồn trong ống (5.7.20). Hệ định lượng: 2 bơm định lượng hoặc bồn / màng / ejector (5.7.22–5.7.23 [7336 tr.25]).
- Đầu vào: như N04–N07 + [phải nhập] nồng độ c % (tài liệu chất tạo bọt), bội số nở.
- ĐẠT: Q_dd ≥ Bảng; V bồn ≥ V_ctb·2.
- Thiếu: CHƯA CÓ NGUYÊN VĂN cho bọt nở trung (chỉ có cột chung ở Bảng 1) và cho chữa cháy bể chứa xăng dầu (Excel `Bọt CC` dùng i = 0,068 / 0,08 / 0,05 l/s·m², làm mát 0,5 / 0,2 l/s·m — nguồn có lẽ TCVN 5307 / SP 155: chưa tra, không thuộc TCVN 7336).

### N12 Bọt bội số nở cao (thể tích, Phụ lục C)
- Công thức nguyên văn [7336 tr.43]: `V` = diện tích sàn × chiều cao đầy bọt − kết cấu không thấm (C.1); `n = a·V·10³/(q·τ·K)` (C.3, in nhầm "(D.1)"); `a = a1·a2·a3` (D.2):
  a1 = 1,2 (H ≤ 4 m), 1,5 (H ≤ 10 m), > 10 m thử nghiệm; a2 = 1,2 không lỗ mở; a3 = 1,5 sản phẩm cháy hydrocarbon; τ ≤ 10 min;
  `Q = n·q/(60·10³)` m³/s (C.4); `V_bọt = 1,2·c·Q·τ·10⁻²·60` m³ (C.6).
- Điều kiện kèm (nguyên văn 6.3 [7336 tr.28–29]): bọt cao hơn điểm cao nhất thiết bị ≥ 1 m trong ≤ 10 min (6.3.1.2); đáp ứng ≤ 180 s (6.3.1.3); cục bộ: lưới ô ≤ 5 mm, cao hơn thiết bị 1 m, cách ≥ 0,5 m,
  phun ≤ 180 s (6.3.1.5–6.3.1.6); một loại thiết bị / phòng, n ≥ 2 (6.3.1.8); dự trữ 100 % thiết bị (6.3.1.10); ống thép mạ kẽm (6.3.1.11); kênh bọt ≤ 10 m (6.3.2.1);
  phòng > 400 m² phun từ 2 phía đối diện (6.3.2.4); chất tạo bọt dự trữ 100 % (5.7.19).
- Đầu vào: [quét CAD] diện tích sàn (đa giác phòng), cột / dầm để trừ (nếu vẽ), vị trí thiết bị tạo bọt; [phải nhập] H đầy bọt (= max(cao thiết bị + 1 m) ≤ cao phòng), K, q, c, loại chất cháy.
- ĐẠT: n chọn ≥ max(⌈n⌉, 2); có dự trữ thiết bị; ≥ 2 phía nếu > 400 m².
- Hình: mặt bằng thiết bị tạo bọt + mũi tên hướng phun, mặt cắt mức bọt.

### N13 Họng nước vách tường (trong nhà)
- Mục đích: số tia, lưu lượng, áp tại họng, cột áp bơm khi họng riêng hoặc chung với sprinkler.
- Công thức / bảng (nguyên văn QCVN 10:2025):
  1. Số tia × q 1 tia: Bảng H.5 nhà ở, công cộng [H:145–171]; Bảng H.6 sản xuất, kho [H:173–184]; > 50 m: 4 tia × 2,5 (F5 A, B, C: 4 × 5) (H.2.2 [H:207]); +5 l/s kết cấu dễ hư hỏng (H.2.3 [H:208]);
     mỗi điểm cháy 2 tia khi yêu cầu ≥ 2 (H.2.4 [H:211]).
  2. Lưu lượng lăng và áp **tại họng** theo chiều cao tia đặc, đường kính lăng, DN họng, cuộn vòi 10 / 15 / 20 m: Bảng H.7 [H:186–205]; chiều cao tia ≥ cao tới xà, ≥ 6 / 8 / 16 m (H.2.7 [H:214–219]);
     "Áp suất của họng nước chữa cháy phải được tính toán tổn thất của cuộn vòi chữa cháy dài 10, 15 và 20 m" (H.2.7 chú thích 1) → áp H.7 đã GỒM tổn thất cuộn vòi.
     DN50 khi q ≤ 4 l/s, lớn hơn DN65 (chú thích 2 [H:220]); nối vòi tới 40 m (H.2.11 chú thích 3 [H:224–230]).
  3. Tổn thất cuộn vòi (chỉ phần vượt chiều dài đã có trong H.7, ví dụ vòi 40 m): `h = Kp·q²·l` (m), Kp = 0,012 (DN50), 0,00385 (DN66) [4513:5–19].
  4. Cục bộ mạng họng (nếu tính riêng theo TCVN 4513): 0,2 × dọc đường cho hệ kết hợp sinh hoạt – chữa cháy (4513 mục 6.16, [FP:mabd208e77] secondary) — CHƯA CÓ NGUYÊN VĂN 6.14–6.16 trong repo.
  5. Lưu lượng vào bơm / bể = số tia × lăng H.7 (người dùng chốt; QBmin = số tia × H.5/H.6) [KBT:42], [KBT:48].
- Đầu vào: [quét CAD] vị trí tủ `HVT_TU`, ống nhánh họng (layer), khoảng cách tủ – điểm xa (bán kính phục vụ = chiều dài vòi + tầm tia); [phải nhập] công năng, số tầng, khối tích, hạng, bậc chịu lửa, cao trần.
- ĐẠT: áp thủy tĩnh ≤ 0,45 MPa (hệ kết hợp sinh hoạt) / ≤ 0,6 MPa (riêng), > 0,45 MPa giữa van và đầu nối → giảm áp (H.2.6 [H:213]); ≤ 0,4 MPa khi kết hợp sprinkler (5.2.23 [7336 tr.16]);
  mỗi điểm được đủ số tia từ tủ khác nhau (H.2.11); ≤ 5 họng / đoạn khóa (H.2.17); thời gian H.2.9.
- Hình: vòng phục vụ từng tủ (vòi + tia) phủ mặt bằng; điểm không phủ tô đỏ.

### B01 Công suất bơm
- Công thức (vật lý, không phải điều khoản): `N_trục = ρ·g·Q·H/η = Q[l/s]·H[m]/(102·η)` kW; `N_đc = k·N_trục/η_tđ`.
- Đầu vào: Q, H từ N07/N13; [phải nhập] η bơm theo đường đặc tính hãng, η truyền động, k.
- Bảng: k dự trữ động cơ 1,10–1,20 chỉ là "thực hành thiết kế; không phải điều khoản" (nhãn trong `BANG_TINH_PCCC_TONG_HOP.xlsx` sheet 3 F28) — CHƯA CÓ NGUYÊN VĂN văn bản nào; FP không có note.
- ĐẠT: N_đc ≤ công suất động cơ catalogue; nguồn điện 2 nguồn độc lập (H.3.2 [H:250]); diesel dự phòng được (5.8.4 [7336 tr.25]).

### B02 Đường đặc tính bơm, đặc tính mạng, điểm làm việc
- Công thức (DẪN XUẤT): mạng theo TCVN có tổn thất ∝ Q² (B.2.5) và đầu phun q ∝ √P, nên với cùng tập đầu mở: `H_mạng(Q) = H_tĩnh + S·Q²`, `H_tĩnh = 100·(Z − PH)` m,
  `S = (H_CT − H_tĩnh)/Q_CT²`. Đường bơm xấp xỉ từ catalogue: `H_b(Q) = H0 + a·Q + b·Q²` (khớp ≥ 3 điểm: Q = 0, Q định mức, 150 %). Điểm làm việc: nghiệm `H_b(Q) = H_mạng(Q)`.
- ĐẠT: Q_lv ≥ Q_yc và H_lv ≥ H_yc; kiểm B04.
- Hình: biểu đồ H–Q (đường bơm, đường mạng, điểm làm việc, vùng 150 %).
- Thiếu: CHƯA CÓ NGUYÊN VĂN văn bản VN nào quy định cách dựng / kiểm đường đặc tính; 5.8.1 [7336 tr.25] chỉ yêu cầu "đáp ứng lưu lượng và áp suất làm việc tối đa".

### B03 Ghép bơm song song / nối tiếp (kể cả 2 bơm khác đặc tính)
- Công thức (DẪN XUẤT, cơ học chất lưu): song song: tại cùng H, `Q_tổng(H) = Σ Qi(H)`, bơm i chỉ góp khi `H < H0,i` (van một chiều đóng, Qi = 0);
  nối tiếp: tại cùng Q, `H_tổng(Q) = Σ Hi(Q)`, chỉ trong miền Q mà mọi bơm còn H > 0. Điểm làm việc giao với đường mạng (B02).
  Bơm khác đặc tính song song: cảnh báo khi H làm việc ≥ H0 của bơm yếu (bơm yếu không ra nước / chạy kín van).
- Căn cứ liên quan: 5.8.2 [7336 tr.25] "một hoặc một số máy bơm chính", dự phòng tương ứng lưu lượng tối đa và áp lực của bơm chính; H.3.1 [H:246].
- Thiếu: CHƯA CÓ NGUYÊN VĂN quy định nào về ghép bơm; FP không có note.

### B04 Kiểm điểm đặc tính bơm (150 % / 65 % / 140 %)
- Công thức: `H(1,5·Q_tk) ≥ 0,65·H_tk`; `H(0) ≤ 1,4·H_tk` [KBT:33]; [TL:158–159].
- Căn cứ: chỉ có biểu đồ tập huấn [C07 tr.37] ("> 150% Qtk", "> 65% Htk", "< 140% Htk"), không trích điều khoản; gốc là NFPA 20 — CHƯA CÓ NGUYÊN VĂN NFPA 20 trong repo và FP
  (FP chỉ có note experience nhắc NFPA 20 về ống hút 4,57 m/s [FP:m9a528ce50]). Plugin: mức CẢNH BÁO, căn cứ "Tập huấn C07".

### B05 Bơm bù áp, thiết bị cấp nước tự động / phụ trợ
- Nguyên văn: sprinkler phải có một trong: bình tích áp tổng ≥ 1 m³ chứa (0,5 ± 0,1) m³ nước; **bơm bù có bình tích áp ≥ 40 lít**; hoặc đường ống đủ áp (5.7.4 [7336 tr.23]);
  thiết bị phụ trợ khi bơm khởi động > 30 s (5.7.5); ngắt khi bơm chính chạy (5.7.6); bơm bù có đồng hồ + công tắc áp lực (5.7.8); nhà > 30 m nên đặt phụ trợ ở tầng kỹ thuật trên / mái (5.7.10);
  khởi động bơm chỉ sau kiểm áp tự động (5.8.27 [7336 tr.27]); tự khởi động / tắt bơm bù (7.1.1 d) [7336 tr.29]).
- Cỡ bơm bù (Q ≈ 1–2 % Q bơm chính hoặc ≥ 1 l/s; H = H bơm chính + 8–10 m hoặc × 1,1) trong các Excel: **CHƯA CÓ NGUYÊN VĂN** — chỉ thông lệ; plugin để người dùng nhập, ghi nhãn "thông lệ".
- Ngưỡng áp ví dụ (duy trì 6,5 bar, điện 5,5, diesel 4,5) [FP:maeb234b40] secondary — chỉ làm ví dụ.

### B06 Số bơm, dự phòng, ống hút, khởi động
- Nguyên văn: 1–3 bơm chính ≥ 1 dự phòng; ≥ 4 bơm chính ≥ 2 dự phòng; thông số dự phòng ≥ bơm chính (H.3.1 [H:246]); ≥ 2 đường hút mỗi đường đủ lưu lượng (H.3.1; 5.8.21 [7336 tr.27]);
  không cần dự phòng khi sản xuất / kho bậc I, II hạng D, E và ngoài nhà < 20 l/s (H.3.2 [H:250]); ngoài nhà ≥ 25 l/s: điều khiển tự động / từ xa, kích hoạt ≤ 3 min (H.3.3 [H:251]);
  áp cao ngoài nhà: bơm hoạt động ≤ 5 phút (H.1.1.1 [H:9]); ống hút dốc lên bơm ≥ 0,05 % (5.8.23); ống hút v ≤ 2,8 m/s (B.1.9); họng tiếp nước DN80, khớp DN65, cao 1,35 ± 0,15 m (5.8.11 [7336 tr.26]);
  lối đi trạm bơm 0,5 / 0,7 / 1 m (5.8.10 [7336 tr.26]).
- Đầu vào: [quét CAD] số block bơm trong phòng bơm, kích thước phòng bơm (kiểm lối đi); [phải nhập] số bơm chính theo tính toán.

---

## 3. Lõi `04_BACKEND/shared/src/thuy_luc.ts`: đánh giá và chuyển C#

### 3.1 Có gì, đúng tới đâu
| Hàm | Dòng | Việc | Đánh giá |
|---|---|---|---|
| `ONG_THEP` | [TL:27–31] | KT + d trong thép dẫn khí và nước | ĐÚNG Bảng B.2 (d = OD − 2t khớp từng cỡ); thiếu thép hàn điện, Bảng B.1 (A) |
| `BANG1`, `BANG3`, `thongSoNhom` | [TL:36–54] | tra i, Q, S, t, L | ĐÚNG số (đối chiếu [7336 tr.10, 12–13]); thiếu Bảng 2, nhóm 4.2, cột bọt (đã ghi `shortcut` [TL:35]) |
| `omegaMax`, `kiemBoTri` | [TL:57–64] | a ≤ Lmax, ≥ 1,5 m, Ω ≤ 12/9 | đúng C07, nhưng chú thích nguồn ghi "TCVN 7336 Bảng 1" — SAI căn cứ (xem N02) |
| `kTuGpm` | [TL:66] | đổi K | ĐÚNG |
| `tonThat`, `vanToc` | [TL:72–73] | B.2.5, vận tốc | ĐÚNG |
| `nhanh`, `hangNhanh`, `nhanDienMang` | [TL:76–108] | B.2.8–B.2.11, một phía, Bp | ĐÚNG |
| `tinhThuyLuc` | [TL:110–163] | hàng, ống chính, vòng ½ Q, họng, PB, cảnh báo | đúng thuật toán; 5 điểm nghi ở 3.2 |
| `q1DatQmin`, `toiUuThuyLuc`, `chonSoDau` | [TL:166–260] | chia đôi tìm q1, so phương án DN, chọn số đầu C07 | ĐÚNG logic |
| `dnTheoSoDau` | [TL:177] | Bảng B.3 cột ≤ 0,5 MPa | ĐÚNG |
| `soBoThuyLuc` | [TL:187–220] | sơ bộ từ mặt bằng | ước lượng (hệ số 1,15 [TL:192], v ≤ 6/4 m/s [TL:196] là giả định, đã ghi nhãn) |

Test hiện có (`npx vitest`): `thuy_luc.test.ts` 11 ca — khớp Excel mẫu (Qsp 155,4969; PJ 1,1277; PVT 0,2429), khớp bản vẽ kho lạnh PCCC-18 (QI 32,62; Qsp 65,36; PB 0,5937), Bảng 1/3,
q1 đạt Qmin, sơ bộ + tối ưu, nhận diện đối xứng / vòng, bố trí, một phía, QBmin H.5/H.6 vs H.7, họng mạch riêng; `chon_so_dau.test.ts` 4 ca; `04_BACKEND/test/thuy_luc.test.ts` 3 ca (chuẩn hoá ô Excel, không cần cho plugin).

### 3.2 Điểm nghi sai (sửa khi chuyển, báo người dùng vì lõi do người dùng phát triển ở repo SKILL-PCCC-NEW [TL:2–3])
- (a) **NGHI SAI — cộng trùng tổn thất cuộn vòi**: `PVT = P_lang + (L_voi·q²·Kp + (A1·L1 + A2·L2)·q²)/100` [TL:128]; test dùng `P_lang = 0,21` (= Bảng H.7 lăng 13 mm, tia 12 m, DN50, vòi **20 m**)
  cộng thêm vòi 40 m. Bảng H.7 là "áp suất của họng nước chữa cháy với chiều dài cuộn vòi 10/15/20 m" [H:187] và H.2.7 chú thích 1 nói áp họng đã tính tổn thất cuộn vòi [H:219].
  Đúng ra chỉ cộng phần vòi vượt 20 m (vd vòi 40 m: cộng tổn thất 20 m). `BANG_TINH_PCCC_TONG_HOP.xlsx` sheet 2 F17 hiểu giống vậy. Quy tắc người dùng [KBT:78] đang dặn cộng
  `L_voi·Q²·Kp` → CẦN NGƯỜI DÙNG XÁC NHẬN trước khi sửa.
- (b) **SAI một phần — bể**: `be_m3 = Qbom·3,6 + Q_ngoai·2·3,6` [TL:160]: cố định 60 phút sprinkler (nhóm 1 chỉ 30 min, Bảng 1); khi `Qbom` lấy nhánh `Qsp + QVT` [TL:140] thì nước
  ngoài nhà chỉ được 2 h (H.1.3.3 yêu cầu 3 h, ngoại lệ 2 h / 1 h [H:101–106]). Viết lại theo N08.
- (c) **NGHI — 20 % cục bộ**: `PB = PJ + 0,2·(PJ − P1) + …` [TL:136]; khi `P = max(P, PVT)` [TL:133–134] thắng thì (PJ − P1) chứa cả hiệu áp họng, không còn là "tổn thất dọc đường" (B.3.13).
  Sửa: cộng dồn riêng ΣΔP dọc đường.
- (d) **NGHI — `P_van` cộng trên 20 %**: B.3.13 nói 20 % "bao gồm cả tổn thất trong bộ điều khiển" [7336 tr.42]; lõi cộng thêm `P_van` và cảnh báo khi thiếu [TL:136], [TL:151] (theo C07 HCB2).
  Đề xuất: hai chế độ loại trừ nhau — "gần đúng 20 % (B.3.13)" hoặc "chi tiết: cục bộ phụ kiện + PCB2 catalogue (B.3.12)".
- (e) **Thiếu**: hệ số `K = Stt/S` giảm Qmin (chú thích 5) không áp tự động; `Qbom` [TL:140] chỉ cộng `Q_ngoai_nha` ở nhánh tối thiểu; nhánh ống họng dùng `q_tia` một tia cho cả đoạn mang 2 tia [TL:128] (NGHI).

### 3.3 Có nên chuyển sang C# không: **CÓ**
- Lý do: plugin phải chạy trong AutoCAD (`07_CAD/CLAUDE.md`: chỉ C# 5, `acdbmgd` + `accoremgd`; xử lý ở `cad/` vào `TKPCCC.Cad.dll`), không gọi được Node trên máy người dùng;
  lõi thuần số học, ~260 dòng TS → ước ~400–500 dòng C# 5, không phụ thuộc API AutoCAD → chạy được trong accoreconsole và bộ thử ngoài AutoCAD.
- Hàm chuyển: `tonThat`, `vanToc`, `kTuGpm`, `nhanh`, `hangNhanh`, `nhanDienMang`, `tinhThuyLuc`, `q1DatQmin`, `chonSoDau`, `toiUuThuyLuc`, `kiemBoTri`, `dnTheoSoDau` (đọc `ong_nhanh_dn.json` thay hằng),
  `thongSoNhom` (đọc JSON thay hằng). Không cần chuyển phần Excel (`04_BACKEND/src/thuy_luc.ts`).
- Lưu ý C# 5: không có `?.`, chuỗi `$""`, tuple; dùng lớp kết quả + `string.Format`. Bảng số để JSON trong `03_DU_LIEU_TINH/` (đọc bằng bộ đọc JSON plugin đang dùng cho `vat_tu.json`).
- Chống lệch hai bản: đưa các ca test trên thành **ca vàng JSON** trong `04_KIEM_THU_TINH/` (đầu vào + đáp số), chạy bởi cả vitest và bộ thử C#. Sửa 3.2 ở cả hai bản cùng lúc,
  ghi `00_QUAN_LY_DU_AN/LICH_SU.md` gốc và báo người dùng đồng bộ SKILL-PCCC-NEW (quy tắc `.claude/skills/tkpccc-thuy-luc/SKILL.md`).

---

## 4. Soát Excel tham khảo (chỉ tóm logic; đánh giá ĐÚNG / SAI / NGHI)

Thư mục `D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel`. Đọc bằng openpyxl (công thức + giá trị) / xlrd (.xls: chỉ giá trị + nhãn).

### 4.1 `BẢNG TÍNH THUỶ LỰC PHỤ LỤC B 7336.xlsx` (2 sheet; bản CŨ của `MAU_THUY_LUC_7336.xlsx`, lệch 1210 ô so với mẫu repo)
| Ô / logic | Đánh giá | Lý do, căn cứ |
|---|---|---|
| Bảng ống O5:S20 (DN, t, OD, ID = OD − 2t, KT) | ĐÚNG | khớp Bảng B.2 thép dẫn khí và nước |
| H13 `q1 = max(S, Stt)·i/n`, K14 đổi K (`K·3,785412/√0,068948/60/√0,1`) = 0,7598·K | ĐÚNG | N03 |
| H15 `P1 = (q1/K)²`; nhánh `ΔP = Q²L/(100·KT)`; `q = K√P`; vận tốc `4Q/(1000π d²)` | ĐÚNG | B.2.2, B.2.5 |
| H17 Qsp = 54 gõ tay "tính theo diện tích thực tế" với Stt 190 > S 90 | NGHI | chú thích 5 chỉ cho GIẢM khi Stt < S |
| J18, J19 trích "Bảng 12, Bảng 9 QCVN 06:2021" | SAI (hết hiệu lực) | thay QCVN 10:2025 Bảng H.6, H.1.2 [KBT:44] |
| F161 `SQRT(G100*N131)` (Q hàng II lấy áp nút khác) | SAI | B.2.10.12 dùng Pb [KBT:49] |
| L183 `= 20%·L182` với L182 = PJ (đã gồm P1) | SAI | B.3.13 chỉ 20 % dọc đường [KBT:45] |
| K191 `MAX(…, G191·1,4)` nhãn "150 %" | SAI | điểm kiểm là 150 % Q [KBT:43] |
| N192 `HMAX = HTK·101 %` | SAI | tập huấn: H(0) ≤ 140 % Htk [C07 tr.37] |
| I189 bơm bù `ROUNDUP(1 %·Q) + 1`, K189 `P·1,1` | NGHI | thông lệ, không có nguyên văn (B05) |
| G193 bể `Qtt·3,6 + QNN·2·3,6` | SAI | ngoài nhà 3 h (H.1.3.3); sprinkler cố định 1 h |

### 4.2 `Bảng Tính Thủy Lực Sprinkler, Tủ Vách Tường.xls` (2 sheet)
| Logic | Đánh giá | Lý do |
|---|---|---|
| Q1 = Sv·Ict = 12·0,12; `Pđp = Q²/K²`, K = 5,6·0,7601 | ĐÚNG | N03 |
| A DN50 = 0,0111, DN125 = 8,6·10⁻⁵ (độ nhám lớn nhất Bảng B.1) | ĐÚNG | Bảng B.1 |
| Chỉ tính 1 nhánh 3 đầu rồi gõ tay lưu lượng ống chính 22,28 / 52,28 | SAI | không cân bằng hàng theo B.2.10 |
| F21 "Qtd lựa chọn" = 11,37 l/s < Qmin 30 l/s (F20) | SAI | B.3.1 `QH ≤ QC` |
| Pcb = 20 % chỉ của Pdđ1 (bỏ phần đứng) | NGHI | B.3.13: 20 % tổn thất dọc đường mạng |
| Pb cộng `+Ph` (0,05) | NGHI | B.3.9 trừ PH; chỉ đúng nếu là chiều cao hút âm (khi đó PH âm) |
| Trích QCVN 06:2022 Bảng 9, 12, 13, 5.1.3.3; TCVN 2622 10.11; "TCVN 4513:1998" | SAI (văn bản cũ / sai năm) | thay QCVN 10:2025 Phụ lục H; TCVN 4513:1988 |
| Chọn K theo "NFPA 13-1994 Km = 14K, Pm 5–7 bar" | NGHI | NFPA cũ, áp 5–7 bar tùy ý |
| Vách tường: Kp 0,0039 cho vòi lưu lượng 2,5 l/s | NGHI | 0,00385 là vòi 66 mm; vòi DN50 dùng 0,012 [4513:18–19] |
| H0 = 21 m (lăng D13, vòi 20 m) CỘNG thêm Hv vòi 20 m | SAI | H.7 đã gồm tổn thất vòi 20 m [H:187], [H:219] |
| `i = A·q²`, cục bộ 10 % (TCVN 4513 6.16), "Spare 30 %" | NGHI | 4513 6.16 hệ kết hợp là 0,2 [FP:mabd208e77] secondary; 30 % không có căn cứ |
| Vận tốc chọn 7–7,5 m/s, `D = √(4Q/πv)` | ĐÚNG | ≤ 10 m/s (B.1.9) |

### 4.3 `Bảng Tính Toán Bơm SP241 7336 (Giá Kệ Cao Tầng).xlsx` (18 sheet; sheet khí FM200 / IG / chống sét ngoài nhóm)
| Sheet / logic | Đánh giá | Lý do |
|---|---|---|
| `Thông số CC Tự động` (Bảng 1) | ĐÚNG | khớp [7336 tr.10] |
| `Bang tinh thuy luc`, ` Sprinkler - Man ngan chay`, `Man ngan chay`: `VLOOKUP(DN,'Du lieu'!A:B,2)` lấy **đường kính** (130, 155…) làm sức cản A | SAI nặng | kết quả 3,4·10⁵ m, 4,7·10⁶ m, 6·10⁶⁹ m; ô #N/A |
| Các sheet đó trích TCVN 7336:2003, QCVN 06:2010, TCVN 2622:1995 | SAI (hết hiệu lực) | dùng TCVN 7336:2021, QCVN 10:2025 |
| Màn ngăn `i = 1 l/s·m`, t = 1 h | ĐÚNG phần lưu lượng (5.3.2.4 [7336 tr.17]); thời gian 1 h: NGHI (N09) |
| ` Sprinkler (Chuẩn 7336)`: K ≈ 0,75·K_gpm | NGHI nhỏ | đúng là 0,7598 |
| C84 Q đoạn a-b = `2·C75` (Q đoạn 4-5) thay vì `2·C77` | SAI | lệch QI; chữ diễn giải và số không khớp |
| H109 Pcb = 20 % chỉ Pd2 (ống chính ngang) | SAI | B.3.13 |
| H111 cộng `+Ph` | NGHI | như 4.2 |
| Bơm bù `max(2 %Q, 1 l/s)`, H + 10 m | NGHI | thông lệ (B05) |
| Ict = i/2 cho giá kệ 2 tầng, `qcđ = [q5,5 + 0,19(h − 5,5)]·[1 + ψ(H − 10)]`, ix = 0,46 + 0,36(K − 1,26) (SP 241) | NGHI (ngoài TCVN 7336) | nay theo TCVN 14496:2025; công thức qcđ trùng [KBT:6]; CHƯA CÓ NGUYÊN VĂN 14496 trong repo |
| `Bọt CC` (bể xăng dầu): "lượng chất tạo bọt" = Q·t thực ra là DUNG DỊCH; C20 cộng thể tích ống m³ vào lít | SAI (nhãn, đơn vị) | 5.7.20 cần cộng ống nhưng cùng đơn vị |
| `Bọt CC`: dự trữ ×2 (nở thấp) ×3 (nở trung), i 0,068/0,08/0,05, làm mát 0,5/0,2 l/s·m, 3 h | NGHI | không thuộc TCVN 7336; 5.7.19 chỉ nói dự trữ 100 % |

### 4.4 `Bảng Tính Foam Bội Số Nở Cao.xlsx`
| Logic | Đánh giá | Lý do |
|---|---|---|
| `n = a·V·10³/(q·τ·K)`, `a = a1·a2·a3` (1,5·1,2·1,5), `Q = n·q/(60·10³)`, `V = 1,2·c·Q·τ·60/100`, ×2 dự trữ | ĐÚNG | C.3–C.6 [7336 tr.43], 5.7.19 |
| V = diện tích × "chiều cao khu vực cần bảo vệ" 6,5 m | NGHI | cần ≥ cao thiết bị + 1 m (6.3.1.2) và trừ kết cấu (C.1) |
| Không kiểm n ≥ 2, dự trữ 100 % thiết bị, 2 phía khi > 400 m² (sàn 1 000 m²), không cộng chất tạo bọt trong ống | THIẾU | 6.3.1.8, 6.3.1.10, 6.3.2.4, 5.7.20 |

### 4.5 `BANG_TINH_PCCC_TONG_HOP.xlsx` (sheet 1_Sprinkler, 2_Hong_nuoc, 3_Be_Bom, 9_Foam)
| Logic | Đánh giá | Lý do |
|---|---|---|
| Ghi nguồn từng dòng, mức kiểm A/B, tra Bảng 1 qua `DU_LIEU`, K đổi đúng, `PB = ΣΔP + 0,2ΣΔP + P1 + Z − PH`, v ≤ 10, PB ≤ 1 MPa | ĐÚNG | B.3.9, B.3.13, B.1.9, B.3.14 |
| Lưu lượng từng đoạn NHẬP TAY (không lặp `q = K√P`, không cân bằng hàng) | NGHI | đơn giản hoá, không phải B.2.10; ghi rõ là kiểm nhanh |
| HW đối chiếu (C = 120 ướt, 100 khô / pre-action) | ĐÚNG như tham khảo | NFPA 13 — chưa có nguyên văn |
| Sheet 2: P_họng H.7 "gồm tổn thất vòi và lăng" | ĐÚNG | [H:187], [H:219] |
| Sheet 3: `N = Q·H/(102η)`, k 1,15 ghi rõ "không phải điều khoản"; t họng = max(1 h, t sprinkler) | ĐÚNG / NGHI nhỏ | H.2.9 nói "bằng" thời gian sprinkler (max là thiên an toàn) |
| Sheet 9: Phụ lục C | ĐÚNG | như 4.4, cùng các THIẾU của 4.4 |

### 4.6 Ngoài nhóm / trong repo
- `Công Thức Tính Ống.xls`: khối lượng tôn **ống gió** (ống thẳng, côn, cút, tê, hộp gió) — ngoài phạm vi C1 (thuộc nhóm hút khói / khối lượng).
- `08_BANG_TINH/thuy_luc/mẫu 2 hàng ko cùng đặc tính.xlsx` (người dùng thêm, chưa commit; sheet "SP tách rieng HR và NN"): mẫu hàng II khác hàng I (= `hang_rieng` lõi). Ô I18 `=125*30/120`
  tăng Qmin theo Stt > S (NGHI, như 4.1); L109 20 % × PJ (SAI, [KBT:45]); N122 `HMAX = HTK·101 %` (SAI); K115–K116 trích QCVN 06:2021 (SAI); L110 `0,00385·52·20/100` không phải `Kp·q²·l` (NGHI).
  Báo người dùng (thuộc skill `tkpccc-thuy-luc`, không sửa trong khảo sát này).

---

## 5. Khoảng trống tri thức (CHƯA CÓ NGUYÊN VĂN — cần chép trước khi code nút "?")

| # | Thiếu | Cần văn bản / điều | Ảnh hưởng |
|---|---|---|---|
| K1 | Toàn văn TCVN 7336:2021 trong repo (5.1–5.8, 6, Bảng 1–4, Phụ lục A, B, C). Đường dẫn [KBT:2] hỏng | chép từ PDF [7336] vào `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021.md` bằng script (pymupdf), giữ số trang | mọi nút "?" của 10_, 11_, 12_ |
| K2 | Phụ lục A TCVN 7336 (phân nhóm) | [7336 tr.32–33] | chọn nhóm (N01) |
| K3 | TCVN 14496:2025 (kho giá kệ > 5,5 m) | PDF có ở thư mục TCVN; cần chép | thay SP 241 |
| K4 | NFPA 20 (điểm 150 % / 65 % / 140 %, bơm bù) | NFPA 20 phần thử bơm, jockey pump | B04, B05 (hiện chỉ là "tập huấn C07") |
| K5 | NFPA 13 (Hazen-Williams, bảng C, thời gian / dung tích ống khô) | NFPA 13 | N04 đối chiếu, N10 |
| K6 | Thời gian phun màn nước (chung) | chưa xác định văn bản (TCVN 7336 không có) | N09 |
| K7 | TCVN 4513:1988 mục 6.14–6.16 (sức cản ống, cục bộ 0,2) | 4513 (FP chỉ secondary) | N13 khi tính mạng họng riêng |
| K8 | Nguồn gốc Ω ≤ 12 / 9 m² ngoài tài liệu C07 | SP 5.13130 / SP 485 (chưa có) | N02 (để ghi căn cứ chuẩn) |
| K9 | Ghép bơm, đường đặc tính, hệ số dự trữ động cơ | không có văn bản VN; dùng vật lý + catalogue | B01–B03 gắn nhãn "dẫn xuất / thông lệ" |
| K10 | Bọt nở thấp / trung cho bể chứa xăng dầu, làm mát | TCVN 5307 / SP 155 (chưa tra) | chỉ khi mở phạm vi kho xăng dầu |

---

## 6. Đề xuất cho plugin

### 6.1 Thứ tự làm (ưu tiên)
1. **Chép K1, K2** vào `01_TRI_THUC/08_CHUA_CHAY_NUOC/` (nguồn duy nhất), rồi `01_TRI_THUC_TINH/10_*.md`, `12_*.md` chỉ trỏ tới.
2. **Lõi C# `10_THUY_LUC/cad/` + ca vàng** (chuyển `thuy_luc.ts`, sửa 3.2 sau khi người dùng chốt (a)); chạy ngoài AutoCAD. Đây là nền của mọi phép N03–N08, N09, N11.
3. **N01 + N02 + N13 bằng quét vùng** (đã có hàm quét: đếm đầu, vị trí, diện tích, tủ họng) — giá trị ngay, ít rủi ro.
4. **Đồ thị mạng ống `DocMangOng`** (khảo sát B GAP d) → N04–N07 tự động từ bản vẽ (nhánh, hàng, nút, số đầu sau đoạn, đoạn vòng). Trước khi có: bảng nhập nhánh như Excel mẫu, điền sẵn từ quét.
5. **12_BOM**: B01, B02, B03 (biểu đồ H–Q, ghép bơm), B04–B06 kiểm — tách khỏi thủy lực, nhận (Q, H) từ 10_.
6. **N09 drencher / màn nước** (dùng lại lõi, chế độ "mọi đầu mở"), **N12 bọt nở cao** (công thức đóng, dễ), **N10 pre-action** (thể tích ống + 180 s, nhãn dẫn xuất), **N11** cuối.

### 6.2 Dữ liệu CAD cần quét (theo API khảo sát B mục 3)
| Dữ liệu | Hàm | Phép |
|---|---|---|
| Đầu phun: mã, vị trí, K (thuộc tính) | `ThietBiTrongVung(v, ma ⇒ ma.StartsWith("SPR_DAU"))` | N02, N03, N05 |
| Diện tích vùng tính Stt (đa giác quanh đầu hoạt động) | `PhongTaiDiem` / đa giác người dùng chọn | N01–N03 |
| Ống: chiều dài theo DN, đồ thị nút–đoạn, chiều chảy | `ChieuDaiTuyen`, `DocMangOng` (MỚI) | N04–N07, N10 |
| Tường, dầm, khoang dầm | `PhongTrongVung`, `09_PCCC/06_DAM` | N02 |
| Tủ họng `HVT_TU`, ống họng | `ThietBiTrongVung` | N13 |
| Bơm `NUOC_BOM_*`, phòng bơm (kích thước) | `ThietBiTrongVung`, `PhongTaiDiem` | B06 |
| Chiều dài màn nước, cửa (bề rộng) | polyline layer màn, `CuaTrongVung` (GAP b) | N09 |
| Diện tích sàn + cao phòng (bọt nở cao) | `PhongTrongVung` + nhập cao | N12 |
| Cao độ đầu chủ đạo / trục bơm | GAP: attribute `CAO_DO` hoặc nhập | N07 |

### 6.3 Bảng số đưa vào `19_TINH_TOAN_PCCC/03_DU_LIEU_TINH/` (JSON, mỗi dòng có `nguon` + `trang` + `nguyen_van`)
| File | Nội dung | Nguồn |
|---|---|---|
| `tcvn7336_bang1.json` | nhóm 1–7: i nước/bọt, Q nước/bọt, S, t, Lmax + chú thích 1–9 | [7336 tr.10–11]; [FP:sprinkler.bang1.*] |
| `tcvn7336_bang2.json` | 5 dải cao xếp × nhóm 5/6/7 × nước/bọt: i, Q + chú thích 3 (+10 %/2 m) | [7336 tr.11–12] |
| `tcvn7336_bang3.json` | 5 dải cao × nhóm 1, 2, 3, 4.1, 4.2 × nước/bọt: i, Q, S | [7336 tr.12–13] |
| `tcvn7336_bangB1.json` | A theo DN (d tính toán, 3 độ nhám) | [7336 tr.36] |
| `tcvn7336_bangB2.json` | KT theo loại ống, DN, OD, dày (cờ * ngoài nhà) | [7336 tr.36–37] |
| dùng lại `03_DU_LIEU/ong_nhanh_dn.json` | Bảng B.3 — chỉ bổ sung `_nguon`: "TCVN 7336:2021 Phụ lục B Bảng B.3" (sửa ở repo gốc, việc riêng) | [7336 tr.39–40] |
| `tcvn7336_bang4.json` | nhiệt độ tác động theo nhiệt độ môi trường | [7336 tr.16] |
| `qcvn10_H5_H6_H7.json` | số tia × q, lăng: q + áp theo tia / lăng / DN / vòi 10–15–20 m | [H:145–205] |
| `tcvn4513_kp.json` | Kp 0,012 (50 mm), 0,00385 (66 mm) | [4513:15–19] |
| `bot_no_cao.json` | a1, a2, a3, τ ≤ 10 min, nhãn điều kiện | [7336 tr.43] |
| `thiet_bi_ky_thuat.json` (khảo sát B đề xuất) | K đầu phun, áp min/max, q định mức thiết bị tạo bọt, đường đặc tính bơm theo mã vật tư — nguồn catalogue | catalogue hãng (không phải tiêu chuẩn) |
| `thong_le.json` | k dự trữ động cơ 1,1–1,2; bơm bù; điểm 150/65/140 | gắn nhãn `do_tin: "thông lệ" / "tập huấn C07"` |

### 6.4 Nút "?" mỗi phép
Mỗi `01_TRI_THUC_TINH/NN_*.md` theo khuôn mục 2: công thức từng bước + trích nguyên văn (file:dòng của bản chép K1) + bảng số + tiêu chí ĐẠT + ví dụ số (lấy từ ca vàng)
+ "Cách đọc kết quả" (ô đỏ / vàng / xanh) + mục "Dẫn xuất / thông lệ" tách riêng để kỹ sư biết dòng nào không phải điều khoản.

---
Chưa làm / chưa kiểm: không chạy test (theo lệnh khảo sát); không đọc `Bảng Tính Toán Bơm SP241…` các sheet `Giàn`, `mái`, `APS (m)` chi tiết, `Nuoc`, `Du lieu`;
không mở .xls bằng Excel COM nên không thấy công thức gốc của 2 file .xls (chỉ giá trị + nhãn).
