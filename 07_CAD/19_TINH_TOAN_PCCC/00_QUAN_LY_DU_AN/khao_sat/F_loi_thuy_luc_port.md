# Khảo sát F (R4) — Đặc tả chuyển lõi thủy lực TS sang C# (plugin `19_TINH_TOAN_PCCC/10_THUY_LUC`)

Agent khảo sát, chỉ đọc (2026-12-07). Không sửa mã, không chạy build. Số "giá trị lõi" ở mục 2 lấy bằng cách chạy lõi TS hiện có
(`npx tsx` một script tạm ngoài repo gọi `04_BACKEND/shared/src/thuy_luc.ts`), không đổi file nào trong repo.

Quy ước trích:
- **[TL:n]** `04_BACKEND/shared/src/thuy_luc.ts:n` · **[TT:n]** `04_BACKEND/shared/test/thuy_luc.test.ts:n` · **[CS:n]** `04_BACKEND/shared/test/chon_so_dau.test.ts:n`
- **[BE:n]** `04_BACKEND/src/thuy_luc.ts:n` · **[ON:n]** `08_BANG_TINH/thuy_luc/o_nhap.json:n` · **[KBT:n]** `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:n`
- **[H:n]** `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:n` · **[4513:n]** `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md:n`
- **[C1:n]** `07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/khao_sat/C1_nuoc_bom.md:n` · **[SK:n]** `.claude/skills/tkpccc-thuy-luc/SKILL.md:n`
- **[7336 tr.N]** `D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\03_Tieu chuan TCVN\Chua chay bang nuoc - sprinkler - hong nuoc\TCVN 7336_2021.pdf` trang in N
  (đọc lớp chữ bằng pymupdf ngày 07/12; NGOÀI repo — khoảng trống K1 của C1 vẫn còn: chưa chép vào `01_TRI_THUC/`).

---

## 0. Kết luận nhanh

1. Lõi TS gồm 19 hàm thuần số học, ~260 dòng, không phụ thuộc gì ngoài `Math` ⇒ chuyển C# 5 thẳng (≈ 450 dòng), đặt `10_THUY_LUC/cad/LoiThuyLuc.cs`, không `Autodesk.*`.
2. Thuật toán lõi = TCVN 7336 Phụ lục B **dạng "Excel mẫu"**: một hàng chuẩn (hàng I, 2 nhánh trái/phải) + ống chính thẳng + chuỗi ống vòng/cụt về bơm. Đủ cho bảng nhập
   như Excel, KHÔNG đủ cho mạng ống quét từ CAD (cây/vòng bất kỳ, cao độ khác nhau). Mục 4 đề xuất bộ giải "cây + đặc tính nút" tổng quát hoá đúng B.2.8–B.2.12, cho
   cùng kết quả với lõi TS trên các ca có cấu trúc Excel (dùng làm ca vàng đối chứng).
3. 15 ca test (11 + 4) chép đủ ở mục 2, kèm giá trị lõi 6 chữ số để test C# chặt hơn test TS.
4. 5 điểm chờ chốt (a)–(e) nằm ở **C1 mục 3.2** [C1:271–282] (không phải mục 5; mục 5 của C1 là khoảng trống tri thức). Đề xuất: lõi C# có cờ chế độ cho (a), (c), (d),
   mặc định = cách lõi TS hiện tại để ca vàng khớp; người dùng chốt thì đổi mặc định.
5. Phát hiện thêm khi đặc tả (mục 1.6): `A_1 = 0,001108` trong ca mẫu không khớp ô nào của Bảng B.1; `chonSoDau` với n < số đầu một hàng tính sai; vận tốc bỏ qua nhánh phải
   và hàng riêng; `vanToc` dùng d trong của ống thép dẫn khí và nước cả khi đoạn ghi KT ống hàn điện.

---

## 1. Mô hình dữ liệu và danh sách hàm của lõi TS

### 1.1 Đơn vị (dùng nguyên trong C#)
Q, q l/s · P MPa · L m · DN mm (danh định) · d mm (đường kính trong) · KT "l⁶/s²" (số Bảng B.2 dùng thẳng) · A s²/l⁶ · Z = H/100 MPa (H m) · v m/s ·
K đầu phun theo dạng lõi `q = K·√P` (l/(s·MPa^0,5)) = **10 × K của B.2.2** [TL:4], [TL:10]. Đổi đơn vị chi tiết ở mục 5.

### 1.2 Kiểu dữ liệu

**`Doan`** (đoạn ống) [TL:6]
| Trường | Kiểu | Đơn vị | Bắt buộc | Ý nghĩa |
|---|---|---|---|---|
| `dn` | số | mm | có | DN; tra KT và d trong ở `ONG_THEP` |
| `l` | số | m | có | chiều dài (đoạn đứng cộng vào chiều dài, C07 HDĐ2 [KBT:63]) |
| `kt` | số? | l⁶/s² | không | ghi đè KT (vd thép hàn điện Bảng B.2) |
| `ca` | bool? | — | không | đoạn vòng mang CẢ lưu lượng (ống góp sát bơm, trục cấp duy nhất) |
| `nut` | chuỗi? | — | không | nhãn nút theo bản vẽ ("1-2"), chỉ để xuất Excel |
Quy ước dãy nhánh: phần tử i là đoạn từ đầu i tới đầu i+1, đoạn cuối tới nút ống chính; đầu 1 = đầu xa nhất (chủ đạo ở nhánh trái) [ON:2], [KBT:55].

**`HongNuoc`** (họng vách tường) [TL:7–8]
| Trường | Đơn vị | Ý nghĩa | Mặc định |
|---|---|---|---|
| `so_tia` | tia | Bảng H.5/H.6 | — |
| `q_tia` | l/s | lưu lượng lăng tra **Bảng H.7** theo chiều cao tia đặc (dùng cho ống vòng, bơm, bể) | — |
| `q_tia_h6` | l/s | lưu lượng TỐI THIỂU 1 tia Bảng H.5/H.6 (chỉ để tính QBmin) | 2,5 [TL:138] |
| `P_lang` | MPa | áp tại họng Bảng H.7 | — |
| `L_voi` | m | chiều dài cuộn vòi | 0 ⇒ `hongMacDinh` đổi thành 20 (hoặc bán kính tủ) [TL:180] |
| `Kp` | — | sức cản vòi TCVN 4513 6.19 | 0 ⇒ 0,012 (vòi DN50) [TL:180], [4513:15–19] |
| `L_1`, `A_1`, `L_2`, `A_2` | m, s²/l⁶ | ống nhánh họng 1, 2 (A Bảng B.1) | 0 |

**`SoLieuThuyLuc`** (đầu vào tính) [TL:9–24]
| Trường | Kiểu | Đơn vị | Ý nghĩa / mặc định |
|---|---|---|---|
| `K` / `K_gpm` | số? | l/(s·MPa^0,5) / gpm/psi^0,5 | ưu tiên `K`; không có thì `kTuGpm(K_gpm)`; thiếu cả hai ⇒ lỗi "Thiếu K hoặc K_gpm" |
| `q1` | số | l/s | lưu lượng đầu chủ đạo (người dùng chốt: mặc định q1min = Ω·imin, chỉnh được [KBT:14]) |
| `Q_min` | số | l/s | Qsp = Qmintt Bảng 1/2/3 (điều kiện B.3.1) |
| `Z` | số | MPa | H/100, H = cao độ đầu chủ đạo − trục bơm |
| `PH` | số? | MPa | áp đầu vào bơm; mặc định 0 |
| `Q_ngoai_nha` | số? | l/s | chữa cháy ngoài nhà chung bơm; mặc định 0 |
| `nhanh_trai` | Doan[] | | nhánh chứa đầu chủ đạo (phía dài) |
| `nhanh_phai` | Doan[]? | | nhánh kia; trống = đối xứng (trừ `mot_phia`) |
| `ong_chinh` | Doan[] | | đoạn ống phân phối giữa các hàng: phần tử i nối nút hàng i+1 → hàng i+2 (0 = đoạn a–b); số hàng = length + 1 |
| `vong` | Doan[]? | | từ nút cuối vùng tính về bơm: mặc định ½ lưu lượng mỗi đoạn; `ca` hoặc `mang = "cut"` thì cả lưu lượng |
| `hong` | HongNuoc? | | họng vách tường |
| `hang_cuoi` | {nhanh_trai, nhanh_phai?}? | | hàng CUỐI thiếu đầu (C07): đặc tính Bp riêng tại nút cuối |
| `hang_rieng` | {chi_so, nhanh_trai, nhanh_phai?}[]? | | hàng có cấu trúc khác; `chi_so` = chỉ số đoạn `ong_chinh` DẪN TỚI hàng đó (0 = hàng II) |
| `P_van` | số? | MPa | HCB2 cụm van (C07) — cộng ngoài 20 % (điểm chờ chốt (d)) |
| `vt_rieng` | bool? | | họng mạch riêng: ống sprinkler chỉ mang Qsp, QVT cộng ở bơm |
| `doi_xung` | bool / chuỗi? | | bỏ trống = tự nhận; chuỗi bắt đầu "đối xứng" (không phân biệt hoa thường) = đối xứng |
| `mot_phia` | bool? | | đầu chỉ một phía ống phân phối: QI = Q nhánh trái |
| `mang` | "vong"/"cut"? | | mặc định "vong" |
| `nhom` | chuỗi? | | "Nhóm 1"…"Nhóm 7": chỉ để chọn Ω max 12/9 |
| `S`, `S_tt`, `n`, `i_min` | số? | m², m², đầu, l/(s·m²) | Smin, Stt (mặc định = S), ntt,tk, imin |
| (khác) | | | `mo_ta` và khóa lạ được giữ nguyên (chỉ cho Excel) |

**`MatBang`** (sơ bộ) [TL:182–185]: `nhom` ("1","2","3","4.1"), `cao_phong` m, `K_gpm`? (8), `khoang_cach`? m, `dau_moi_nhanh`? (3), `L_ong_chinh_den_bom` m, `Z_m` m, `PH`? MPa, `hong`?, `vong`? bool.

**Kết quả `tinhThuyLuc`** [TL:156–162]: `K, P1, QI, PA, Bp, Bc, hang[] {Q,P}, Qsp, Pvung, QVT, PVT, PJ, PB, PB_m, Qbom, bom_kiem {Q_150_m3h, H_toi_thieu_tai_Q150_m,
H_toi_da_tai_Q0_m}, be_m3, vMax, dat, canhBao[], nhan_dien {doi_xung, mot_phia, mang, ly_do[]}`.

### 1.3 Bảng số nhúng trong lõi
- `ONG_THEP` [TL:27–31] — Bảng B.2 "Đường ống thép dẫn khí và nước" [7336 tr.37]: DN → {d trong = OD − 2t, KT}:
  15 {16,3; 0,18} · 20 {21,8; 0,926} · 25 {27,9; 3,65} · 32 {36,7; 16,5} · 40 {42; 34,5} · 50 {54; 135} · 65 {69,1; 517} · 80 {81,5; 1262} · 90 {94; 2725} ·
  100 {106; 5205} · 125 {132; 16940} · 150 {157; 43000}. Danh sách DN (để "nâng 1 cấp") = khóa theo thứ tự tăng (có DN90).
- `BANG1` [TL:36–39] — Bảng 1 nước, nhóm → {i l/(s·m²), Q l/s, S m², t phút, L m}: "1" {0,08; 10; 60; 30; 4} · "2" {0,12; 30; 120; 60; 4} · "3" {0,24; 60; 120; 60; 4} · "4.1" {0,3; 110; 180; 60; 4}.
- `BANG3` [TL:40–45] — Bảng 3 nước, 5 dải cao 10–12/12–14/14–16/16–18/18–20 m: i, Q, S theo dải (số ở [TL:41–44]); t, L lấy Bảng 1.
- Thiếu (shortcut [TL:35]): Bảng 2 (kho 5–7), nhóm 4.2, cột bọt, TCVN 14496.

### 1.4 Danh sách hàm (đủ để viết lại không cần mở TS)

**F1 `thongSoNhom(nhom, caoPhong)`** [TL:46–54] → {i, Q, S, t, L, nguon}
- nhom ∉ {"1","2","3","4.1"} ⇒ lỗi "Nhóm … chưa có trong bảng". caoPhong < 10 ⇒ Bảng 1, nguon "TCVN 7336 Bảng 1". caoPhong > 20 ⇒ lỗi.
- 10 ≤ caoPhong ≤ 20: `k = min(4, max(0, ceil((h − 10)/2) − 1))` (h = 10 và 12 → dải 0; 12,1 → dải 1), nguon "TCVN 7336 Bảng 3" (căn cứ: chú thích 4 Bảng 1 [C1:68]).

**F2 `omegaMax(nhom)`** [TL:57] = 12 nếu parseFloat(nhom) < 4, ngược lại 9 (m²). Căn cứ thật: tập huấn C07 tr.21, KHÔNG phải TCVN 7336 Bảng 1 [C1:86–87].

**F3 `kiemBoTri(nhom, an, ad, amax = BANG1[nhom].L ?? 3)`** [TL:58–64] → danh sách lỗi (chuỗi):
1. max(an, ad) > amax ⇒ "Khoảng cách đầu phun {max} m > amax {amax} m (Bảng 1)";
2. min(an, ad) < 1,5 ⇒ "Khoảng cách đầu phun {min} m < 1,5 m (5.2.22)";
3. an·ad > omegaMax + 1e-9 ⇒ "Ω = {an·ad, 2 số lẻ} m2 > {12|9} m2 cho nhóm {nhom}".

**F4 `kTuGpm(k)`** [TL:66] = k·0,0630902/√0,00689476 = 0,759808·k (gpm/psi^0,5 → l/(s·MPa^0,5)).

**F5 `kt(d)`** [TL:67–71] = d.kt ?? ONG_THEP[d.dn].kt; không có ⇒ lỗi "Không có KT cho DN…: ghi kt vào đoạn ống".

**F6 `tonThat(Q, d)`** [TL:72] — B.2.5 / B.3.11: `ΔP = Q²·L/(100·KT)` (MPa). Nguyên văn: "Tổn thất P1-2 ở đoạn L1-2 được xác định theo công thức: P1-2 = Q²1-2·L1-2/(100·KT)
hoặc P1-2 = A·Q²1-2·L1-2/100" [7336 tr.36].

**F7 `vanToc(Q, dn)`** [TL:73] = `4·(Q/1000)/(π·(d/1000)²)` m/s, d = ONG_THEP[dn].d, không có thì d = dn. Giới hạn 10 m/s (B.1.9 [7336 tr.34]).

**F8 `nhanh(K, P1, doan[])`** [TL:76–81] — nhánh cụt tính ngược từ đầu xa: P = P1, Q = 0; với từng đoạn: `q_i = K·√P` (B.2.2/B.2.9), `Q += q_i` (B.2.10.1),
`P += ΔP(Q, đoạn)` (B.2.8, B.2.10.4). Trả {P = áp tại nút, Q = tổng nhánh, q[] từng đầu}. Số đầu = số đoạn.

**F9 `giongNhau(a, b)`** [TL:83] — cùng số đoạn, từng đoạn cùng DN, |ΔL| < 0,05 m, cùng `kt` (so bằng, kể cả cùng null).

**F10 `nhanDienMang(sl)`** [TL:85–96] → {doi_xung, mot_phia, mang, ly_do[]}; thứ tự ưu tiên:
1. `mot_phia` ⇒ {false, true, mang ?? "vong"}.
2. `doi_xung` bool ⇒ theo số liệu; chuỗi ⇒ `/^đối xứng/i` trên chuỗi đã trim ("Không đối xứng…" = false).
3. không có nhánh phải ⇒ đối xứng ("coi nhánh phải giống hệt").
4. còn lại ⇒ `giongNhau(trai, phai)`.
`mang` = sl.mang ?? "vong" (ly do "mặc định mạch vòng như Excel mẫu").

**F11 `hangNhanh(K, P1, trai, phai, mot_phia, doi_xung)`** [TL:99–108] → {PA, QI, Bp, trai}
- t = nhanh(K, P1, trai); PA = t.P; QI = mot_phia ? t.Q : 2·t.Q (B.2.10.6 "QI = 2Q2-a").
- Không đối xứng, không một phía: ph = nhanh(K, P1, phai); PA = max(t.P, ph.P); `QI = t.Q·√(PA/t.P) + ph.Q·√(PA/ph.P)` (B.2.11.3: "lấy giá trị áp suất lớn hơn Pa và xác định
  lưu lượng được điều chỉnh … Q3-a = Q'3-a·√(Pa/P'a)" [7336 tr.39]). Lưu ý: cả hai nhánh BẮT ĐẦU từ cùng P1 (đầu xa nhất mỗi nhánh cùng áp chủ đạo), nhánh áp thấp hơn được nâng.
- `Bp = QI²/PA` (B.2.10.9 "BpI = Q²I/Pa" [7336 tr.38]).

**F12 `tinhThuyLuc(sl)`** [TL:110–163] — từng bước:
1. K = sl.K ?? kTuGpm(sl.K_gpm); K ≤ 0 hoặc NaN ⇒ lỗi. `P1 = (q1/K)²` (B.2.2 đảo).
2. nd = nhanDienMang(sl); h0 = hangNhanh(K, P1, trai, phai, nd.mot_phia, nd.doi_xung) ⇒ QI, PA, Bp.
3. Bp riêng: với mỗi `hang_rieng` c: bpRieng[c.chi_so] = hangNhanh(K, P1, c.trai, c.phai, mot = (c.phai trống), dx = !mot && giongNhau(c.trai, c.phai)).Bp.
   Với `hang_cuoi`: bpRieng[cuoi = ong_chinh.length − 1] = như trên với mot = nd.mot_phia || hang_cuoi.phai trống (ghi đè hang_rieng cùng chỉ số). Bc = bpRieng[cuoi] ?? Bp.
   (Bp không phụ thuộc áp khởi đầu vì ΔP ∝ Q² và q ∝ √P — đúng khi không có chênh cao trong hàng, xem mục 4.)
4. Ống chính (B.2.10.10–13): Q = QI, P = PA; hang = [{QI, PA}]; với i = 0…n−1: `P += ΔP(Q, ong_chinh[i])` (Pb = Pa + Pa−b); `Q += √(Bp_i·P)` với Bp_i = bpRieng[i] ?? Bp
   (QII = √(BpI·Pb), dùng áp nút SAU đoạn — đã sửa lỗi F106 Excel [KBT:49]); hang.push({Q, P}). Qsp = Q, Pvung = P.
5. Họng: h = hongMacDinh(sl.hong). `QVT = so_tia·q_tia`. `PVT = P_lang + (L_voi·q_tia²·Kp + (A_1·L_1 + A_2·L_2)·q_tia²)/100` (MPa; h = Kp·q²·l (m) [4513:5–12], chia 100 đổi m → MPa).
6. Vòng / ống về bơm (B.2.12 "tính toán tương tự như mạng lưới cụt, nhưng ở mức 50 % lưu lượng nước tính toán cho mỗi nửa vòng" [7336 tr.39]):
   `Qcap = Qsp + (vt_rieng ? 0 : QVT)`; P = Pvung; đoạn i: `P += ΔP(ca ? Qcap : Qcap/2, đoạn)` với ca = (mang == "cut") || đoạn.ca;
   sau đoạn ĐẦU TIÊN (i = 0) và không vt_rieng: `P = max(P, PVT)` (họng là nhánh song song, áp nút lấy max, không cộng [KBT:41]).
   Không có vòng và không vt_rieng: `P = max(P, PVT)`. PJ = P.
7. `PB = PJ + 0,2·(PJ − P1) + (P_van ?? 0) + Z − (PH ?? 0)` (B.3.9 "PB = PDĐ1 + PDĐ2 + ΣPCB1 + PCB2 + PĐP + Z − PH" [7336 tr.40]; 20 % B.3.13 [7336 tr.42]; P_van theo C07 HCB2).
   `PB_m = PB·101,972`.
8. `QHR6 = so_tia·(q_tia_h6 ?? 2,5)` (0 nếu không họng). `Qbom = max(Qsp + QVT, Q_min + QHR6 + (Q_ngoai_nha ?? 0))`.
9. bom_kiem: `Q_150_m3h = Qbom·3,6·1,5`; `H_toi_thieu_tai_Q150_m = PB_m·0,65`; `H_toi_da_tai_Q0_m = PB_m·1,4` (tập huấn C07 tr.37, CHƯA CÓ NGUYÊN VĂN văn bản — K4 của C1).
10. `be_m3 = Qbom·3,6 + Q_ngoai·2·3,6` (60 phút + ngoài nhà 2 h; điểm chờ chốt (b)).
11. Vận tốc: danh sách đoạn = nhanh_trai (Q = tổng cộng dồn q của nhánh trái CHƯA điều chỉnh), ong_chinh[i] (Q = hang[i].Q), vong (Q = ca ? Qcap : Qcap/2). vMax = max vanToc.
    KHÔNG gồm nhánh phải, hang_rieng, hang_cuoi.
12. `dat = Qsp ≥ Q_min && vMax ≤ 10`.
13. Cảnh báo (đúng thứ tự, chuỗi nguyên văn cho test C#):
    1. Qsp < Q_min: "KHÔNG ĐẠT: Q sprinkler {Qsp:F2} < Qmin {Q_min} (B.3.1)"
    2. ωMax = 12 nếu `nhom` khớp `/nhóm\s*[123](?!\d)/i`, ngược lại 9; Stt = S_tt ?? S; nếu Stt, n có và Stt/n > ωMax + 1e-9: "Ω = Stt/n = {:F2} m2 > {ωMax} m2 (TCVN 7336 Bảng 1): tăng số đầu"
    3. vt_rieng và QVT > 0: "Mạch họng vách tường riêng: kiểm riêng cột áp bơm cho mạch họng (PVT + tổn thất mạch họng + Z)"
    4. họng và q_tia + 1e-9 < q_tia_h6 (mặc định 2,5): "Lăng phun {q_tia} l/s (Bảng H.7) < tối thiểu {qMin1} l/s/tia (Bảng H.5/H.6): chọn đường kính lăng hoặc chiều cao tia đặc lớn hơn"
    5. P_van không có: "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van"
    6. vMax > 10: "Vận tốc {:F2} m/s > 10 m/s (B.1.9)"
    7. PB > 1: "PB {:F3} MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)"
    8. P1 < 0,05: "P1 {:F3} MPa < 0,05 MPa (Hmin 5 m.c.n theo catalogue): kiểm áp tối thiểu của hãng"
    9. P1 > 1: "P1 {:F3} MPa > 1 MPa (Hmax 100 m.c.n, 5.1.4)"
    (Số định dạng `toFixed` = dấu chấm thập phân; C# dùng `CultureInfo.InvariantCulture` để khớp; phần thuyết minh tiếng Việt đổi sang dấu phẩy ở tầng trình bày.)

**F13 `q1DatQmin(sl)`** [TL:166–173] — f(q1) = tinhThuyLuc({…sl, q1}).Qsp − Q_min. f(sl.q1) ≥ 0 ⇒ trả sl.q1. Ngược lại a = q1, b = 2·q1, nhân đôi b tới f(b) ≥ 0;
50 vòng chia đôi; trả `ceil(b·100)/100` (làm tròn LÊN 0,01 l/s).

**F14 `lenDn(dn)`** [TL:175] = DN kế tiếp trong danh sách ONG_THEP (80 → 90 → 100), lớn nhất giữ nguyên.

**F15 `dnTheoSoDau(n)`** [TL:177] — Bảng B.3 cột "áp suất đến 0,5 MPa" [7336 tr.40]: n ≤ 2 → 25; ≤ 3 → 32; ≤ 5 → 40; ≤ 10 → 50; ≤ 20 → 65 (bảng ghi DN70); ≤ 36 → 80; ≤ 75 → 100;
≤ 140 → 125; còn lại 150. Cột "từ 0,5 MPa trở lên" (1/3/5/9/18/28/46/80/150) có trong `03_DU_LIEU/ong_nhanh_dn.json` nhưng lõi chưa dùng.

**F16 `hongMacDinh(h, banKinhTu?)`** [TL:180] — L_voi > 0 giữ, ngược lại banKinhTu ?? 20; Kp > 0 giữ, ngược lại 0,012.

**F17 `soBoThuyLuc(mb)`** [TL:187–220] (chỉ có mặt bằng; mọi số là ước lượng):
1. ts = thongSoNhom(nhom, cao_phong). `a = khoang_cach ?? min(ts.L, floor(√omegaMax(nhom)·10)/10)` (nhóm 1–3: 3,4 m; 4.1: 3,0 m). loiBoTri = kiemBoTri(nhom, a, a, ts.L). Ω = a².
2. `qe = 1,15·i·Ω` (GIẢ ĐỊNH 1,15: đầu sau áp cao hơn). `n = max(ceil(S/Ω − 1e-9), ceil(Q/qe))`. m = dau_moi_nhanh ?? 3. soHang = ceil(n/(2m)).
3. dnV(Q, vmax) = DN nhỏ nhất trong danh sách có vanToc ≤ vmax (không có → 150).
   Nhánh: m đoạn, đoạn i: dn = max(dnTheoSoDau(i+1), dnV((i+1)·qe, 6)), l = a (đoạn cuối a/2).
   Ống chính: soHang − 1 đoạn, đoạn r: dn = max(65, dnTheoSoDau(2m(r+1)), dnV(2m(r+1)·qe, 4)), l = a.
   Qc = ts.Q + (họng ? so_tia·q_tia : 0); dnChinh = max(100, dnTheoSoDau(2m·soHang), dnV(vong ? Qc/2 : Qc, 4)); vong = [{dnChinh, L_ong_chinh_den_bom, ca: !vong}].
4. sl = {K_gpm ?? 8, q1 = round(i·Ω, 3), Q_min = ts.Q, Z = Z_m/100, PH, doi_xung "Đối xứng với nhánh phải", nhanh_trai, ong_chinh, vong, hong = hongMacDinh, S, i_min, n = 2m·soHang,
   nhom "Nhóm x", mo_ta}. sl.q1 = q1DatQmin(sl). Trả {so_lieu, ket_qua = tinhThuyLuc(sl), loi_bo_tri, gia_dinh[5 dòng]}.

**F18 `toiUuThuyLuc(sl)`** [TL:223–237] — 4 phương án: giữ nguyên; nâng ong_chinh + vong 1 cấp; nâng nhanh_trai + nhanh_phai 1 cấp; nâng tất cả. Đoạn có `kt` ghi đè KHÔNG nâng.
Mỗi phương án: q1 = q1DatQmin, kq = tinhThuyLuc ⇒ {mo_ta, q1, P1, Qsp, PB, Qbom, be_m3, vMax, canhBao, so_lieu}. Sắp tăng dần theo PB.

**F19 `chonSoDau(sl, soHangToiDa = 8)`** [TL:241–260] — C07: số đầu tối thiểu + hàng cuối lấy đầu gần nút:
1. ω = 12 nếu `nhom` khớp nhóm 1–3, ngược lại 9; `q1 = sl.q1 ?? ω·i_min`; `nMin = ceil(S/ω − 1e-9)` (dùng ω CỐ ĐỊNH 12/9 — trái quy tắc 05/11 "Ω là kết quả Stt/n", xem mục 3).
2. A = nhanh_trai; B = mot_phia ? [] : (nhanh_phai có ? nhanh_phai : A). Khoảng cách đầu j tới nút = Σ l từ đoạn j tới cuối. Danh sách mọi đầu (A, B) sắp tăng theo khoảng cách.
   moiHang = |A| + |B|.
3. Với n = nMin … soHangToiDa·moiHang: day = floor(n/moiHang), r = n mod moiHang, hang = day + (r > 0). r đầu gần nút nhất: nA thuộc A, nB thuộc B;
   phanA = nA đoạn CUỐI của A, phanB = nB đoạn cuối của B. hang_cuoi = r > 0 ? (nA > 0 ? {trai: phanA, phai: nB > 0 ? phanB : null} : {trai: phanB}) : null.
   ong_chinh = (hang − 1) bản sao của ong_chinh[0]. kq = tinhThuyLuc. Ghi {n, hang_day_du = day, dau_hang_cuoi = r, Qsp, Qbom, PB_m, vMax, dat, so_lieu}.
4. Trả {omega, n_min, q1, chon = phương án ĐẦU TIÊN có dat (gồm cả vMax ≤ 10), phuong_an[]}.

**Phần chuẩn hoá ô nhập web** [BE:15–39] (không chuyển vào lõi C#, chỉ ghi để làm hộp thoại plugin): số kiểu VN ("3,5") đọc bằng `docSoVN`; nhóm chỉ 1/2/3/4.1; cao phòng,
L ống về bơm, Z bắt buộc; họng chỉ có khi nhập số tia; L_voi/Kp trống = 0 ⇒ hongMacDinh. `chuanHoaSoLieu`: mọi chuỗi (trừ khóa `nhom`, `mang`, `nut`, `doi_xung`) đổi sang số,
lỗi ghi đúng đường khóa (vd `nhanh_trai[0].l`). Phần xuất Excel (`soLieuExcel`, `vongMau` gộp vòng tương đương L' = L·KT(DN')/KT(DN) [BE:43–53]) chỉ cần nếu plugin xuất Excel mẫu.

### 1.5 Ánh xạ C# 5 (đề xuất)
- `class Doan { int Dn; double L; double? Kt; bool Ca; string Nut; }`, `class HongNuoc {…}`, `class SoLieuThuyLuc {…}` (trường `double?` cho mục tùy chọn), `class KetQuaThuyLuc {…}`,
  `static class LoiThuyLuc` chứa F1–F19. Không `?.`, không `$""`, không tuple, không `nameof`; dùng `string.Format(CultureInfo.InvariantCulture, …)`.
- `doi_xung` kiểu hỗn hợp bool/chuỗi ⇒ C# `bool? DoiXung` + bộ đọc chuỗi riêng (regex `^đối xứng` IgnoreCase, chuỗi đã Trim).
- Bảng số: đọc JSON `03_DU_LIEU_TINH/tcvn7336_bang1.json`, `…bangB2.json` (C1 mục 6.3), có `nguon` + `trang` + `nguyen_van`; hằng trong mã chỉ làm dự phòng khi thiếu file.
- `Math.Sqrt`, `Math.Ceiling`, `Math.Floor`: khớp JS. `toFixed(3)` của q1 sơ bộ: `Math.Round(x, 3, MidpointRounding.AwayFromZero)` (JS toFixed làm tròn theo biểu diễn nhị phân — lệch
  hiếm ở số .xxx5; chấp nhận, test dùng dung sai).

### 1.6 Điểm lệch / lỗi nhỏ phát hiện khi đặc tả (ngoài (a)–(e) của C1)
| # | Chỗ | Hiện tượng | Đề xuất khi chuyển |
|---|---|---|---|
| L1 | ca mẫu [TT:10], `vi_du/*.json` | `A_1 = 0,001108` không khớp Bảng B.1 [7336 tr.36]: DN50 = 0,01108 (độ nhám lớn nhất), DN80 = 0,001168. Nghi gõ thiếu 1 chữ số 0 → tổn thất ống nhánh họng nhỏ 10 lần. `A_2 = 8,623e-5` = DN125 ĐÚNG | giữ số trong ca vàng (để khớp), hỏi người dùng; plugin tra A theo DN từ bảng, không cho gõ |
| L2 | `chonSoDau` [TL:250–255] | n < moiHang (hang = 1, r > 0): `ong_chinh` rỗng ⇒ `cuoi = −1`, `hang_cuoi` bị bỏ qua, tính cả hàng I ĐẦY ĐỦ | C#: khi hang = 1 thì thay hàng I bằng hàng cuối thiếu đầu |
| L3 | `tinhThuyLuc` bước 11 [TL:141–144] | vận tốc bỏ qua nhánh phải, hang_rieng, hang_cuoi; Q nhánh trái chưa nhân hệ số √(PA/P) khi nhánh phải áp cao hơn | C#: kiểm mọi đoạn có lưu lượng, dùng Q đã điều chỉnh |
| L4 | `vanToc` [TL:73] | d trong lấy theo ống thép dẫn khí và nước cả khi đoạn ghi `kt` ống hàn điện (d khác) | `Doan` thêm `d` (hoặc `loai_ong`) tra cùng dòng Bảng B.2 với KT |
| L5 | `ong_chinh` rỗng + `hang_cuoi` [TL:119–121] | khóa −1, hàng cuối không áp dụng (như L2) | như L2 |
| L6 | `hangNhanh` [TL:103] | `doi_xung = false` (ghi tay) mà không có nhánh phải ⇒ lỗi chạy (TS `phai!` undefined) | C#: báo lỗi rõ "không đối xứng nhưng thiếu nhánh phải" |
| L7 | `lenDn` | 80 → 90 (DN90 ít dùng ở VN) | giữ (đúng Bảng B.2), ghi chú trong phương án |

---

## 2. Toàn bộ ca thử (chép sang test C#)

Dung sai `toBeCloseTo(x, d)` của vitest: |thực − x| < 10^(−d)/2 (d = 0: 0,5; 1: 0,05; 2: 0,005; 3: 0,0005; 6: 5e-7; 9: 5e-10).
Cột "Giá trị lõi TS" = chạy lõi hiện tại ngày 07/12 (6 chữ số), dùng làm ca vàng C# với dung sai 1e-6 tương đối; cột "Test TS" = điều test đang kiểm.

### 2.1 Số liệu dùng chung
**MAU** (Excel mẫu 8 hàng [TT:5–12]): `K_gpm 8, q1 2,88, Q_min 60, Z 0,15, doi_xung "Không đối xứng với nhánh phải"`;
nhanh_trai = [(32; 3), (40; 2,5), (40; 1,2)]; nhanh_phai = [(32; 2,4), (40; 2), (40; 1)];
ong_chinh = [(125; 3,55), (125; 4), (125; 3), (125; 3), (100; 3), (100; 2,5), (100; 0,75)];
hong = {so_tia 2, q_tia 2,6, P_lang 0,21, L_voi 40, Kp 0,012, L_1 4,2, A_1 0,001108, L_2 20, A_2 8,623e-5};
vong = [(125; 85), (125; 44,3), (125; 34), (125; 4; ca)]. (Dạng (DN; L) hoặc (DN; L; ca).)

**GOC** (kho nhóm 5 [CS:4–10]): `nhom "Nhóm 5", S 90, i_min 0,16, n 10, K_gpm 8, q1 1,44, Q_min 30, Z 0,08`;
nhanh_trai = [(25; 3), (32; 3), (32; 3), (32; 2,43)]; nhanh_phai = [(25; 3), (25; 0,57)]; ong_chinh = [(125; 3)]; vong = [(125; 77,2), (125; 91; ca)].

**KHO LẠNH PCCC-18** [TT:28–34]: `K 12,752, q1 5,84, Q_min 58,45, Z 0,067, PH −0,04, doi_xung false`;
nhanh_trai = [(40; 3; kt 28,7), (50; 3; kt 110), (50; 1,5; kt 110)]; nhanh_phai = [(40; 3; kt 28,7), (50; 1,5; kt 110)];
ong_chinh = [(125; 3; kt 13190)]; vong = 7 đoạn DN125 kt 13190, L = 65,25 / 26,3 / 15 / 5,8 / 7 / 4,15 / 4,1.

### 2.2 `thuy_luc.test.ts` (11 ca)
| # | Ca [TT:dòng] | Đầu vào | Test TS (mong đợi, dung sai) | Giá trị lõi TS (ca vàng) |
|---|---|---|---|---|
| T1 | đổi K [15–18] | kTuGpm(8), kTuGpm(16,8) | 6,078 (±0,005); 12,765 (±0,005) | 6,078443; 12,764729; (thêm kTuGpm(5,6) = 4,254910) |
| T2 | khớp Excel mẫu [19–26] | MAU | hang[1].Q ≈ 36,2 (±0,5); Qsp 155,4969 (±0,05); PJ 1,1277 (±0,005); PVT 0,2429 (±0,0005); canhBao chứa "1 MPa" | K 6,078443; P1 0,224492; nhánh trái q = 2,880000 / 2,975163 / 3,125615, P nút 0,292469, Q 8,980778; nhánh phải q = 2,880000 / 2,956375 / 3,077296, P 0,279333, Q 8,913671; QI 18,101626; PA 0,292469; Bp 1120,354665; hang (Q; P) = (18,1016; 0,29247) (36,2245; 0,29316) (54,4429; 0,29625) (72,8220; 0,30150) (91,4851; 0,31089) (111,5439; 0,35913) (133,2075; 0,41889) (155,5224; 0,44446); Qsp 155,522396; Pvung 0,444462; QVT 5,2; PVT 0,242879; PJ 1,127995; PB 1,458696; PB_m 148,746; Qbom 160,722396; be 578,601 m³; vMax 15,0948; dat false; bom_kiem 867,901 m³/h / 96,685 m / 208,245 m; canhBao = [P_van, "Vận tốc 15.09 …", "PB 1.459 …"] |
| T3 | kho lạnh [27–38] | KHO LẠNH | QI 32,62 (±0,05); Qsp 65,36 (±0,05); PB 0,5937 (±0,0005) | P1 0,209734; QI 32,622948; PA 0,334777; Bp 3178,9988; Qsp 65,363623; Pvung 0,337198; PJ 0,440526; PB 0,593684; PB_m 60,539; vMax 8,2843; dat true; be 235,309; canhBao = [P_van] |
| T4 | Bảng 1/3 [39–43] | thongSoNhom("3", 8).Q; ("3", 10).Q; ("2", 14,9).i | 60; 70; 0,16 (bằng) | thêm: ("4.1", 20) = {0,45; 240; 270}; ("1", 9,99) = Bảng 1 {0,08; 10; 60; 30; 4} |
| T5 | q1 đạt Qmin [44–50] | MAU, ong_chinh = 2 đoạn đầu (3 hàng) | dat false; q1DatQmin > 3,1; Qsp(q1 mới) ≥ 60 | Qsp gốc 54,442875; q1DatQmin = 3,18; Qsp(3,18) = 60,114007 |
| T6 | sơ bộ + tối ưu [51–58] | soBoThuyLuc({nhom "2", cao_phong 4, L 60, Z_m 8}) rồi toiUuThuyLuc | Qsp ≥ 30; 4 phương án; pa[0].PB ≤ pa[3].PB; mọi Qsp ≥ 30 | so_lieu: a = 3,4; nhanh_trai [(25; 3,4), (25; 3,4), (32; 1,7)]; ong_chinh [(65; 3,4), (80; 3,4), (100; 3,4)]; vong [(100; 60; ca)]; n 24; q1 1,387 (đã đạt, không tăng); kq: P1 0,052068; QI 10,753822; Qsp 44,593924; PJ 0,440036; PB 0,59763; vMax 5,0829. Tối ưu (đã sắp PB): "Nâng cả…" PB 0,23431 Qsp 36,5491 · "Nâng ống chính và vòng" 0,38399 / 43,6852 · "Nâng ống nhánh" 0,38787 / 37,6958 · "Giữ nguyên" 0,59763 / 44,5939 (q1 đều 1,387) |
| T7 | nhận diện, vòng/cụt [59–65] | MAU bỏ doi_xung; MAU bỏ doi_xung + nhanh_phai = bản sao nhanh_trai; MAU mang "cut" | false; true; PJ(cut) > PJ(vòng); nhan_dien.mang = "vong" | PJ cụt 2,995608; PB cụt 3,699831 |
| T8 | bố trí C07 [66–71] | kiemBoTri("2", 3, 3); ("4.1", 3,4, 3,4); ("2", 1,2, 3); soBo nhóm 4.1 cao 6 L 50 Z 6 | []; chứa "9 m2"; chứa "1,5 m"; loi_bo_tri [] | chuỗi: "Ω = 11.56 m2 > 9 m2 cho nhóm 4.1"; "Khoảng cách đầu phun 1.2 m < 1,5 m (5.2.22)" |
| T9 | một phía [72–77] | MAU bỏ nhanh_phai, doi_xung; so với + mot_phia | QI(một) = QI(hai)/2 (±5e-7); nhan_dien.mot_phia true | QI hai 17,961556; một 8,980778; Qsp một 73,204727 |
| T10 | họng H.5/H.6 vs H.7 [78–85] | MAU Q_min 200; + q_tia_h6 5; MAU; MAU + q_tia_h6 5 | Qbom = 205 (±5e-10); 210; QVT = 5,2; canhBao có "H.5/H.6" khi q_tia_h6 5; MAU không có | như test |
| T11 | họng mạch riêng [86–92] | MAU + vt_rieng | Qsp, Qbom bằng MAU (±5e-10); PJ < PJ(MAU); canhBao có "mạch họng" | PJ 1,084481; PB 1,406479; Qbom 160,722396 |

### 2.3 `chon_so_dau.test.ts` (4 ca)
| # | Ca [CS:dòng] | Đầu vào | Test TS | Giá trị lõi TS |
|---|---|---|---|---|
| C1 | hàng cuối đủ đầu = hàng đầy đủ [12–16] | GOC; so với GOC + hang_cuoi {trai = nhanh_trai, phai = nhanh_phai} | Qsp bằng (±5e-10) | 23,802080 cả hai |
| C2 | hàng cuối ít đầu nằm giữa [17–22] | GOC ong_chinh []; GOC; GOC + hang_cuoi {trai = nhanh_trai[2..], phai = nhanh_phai[1..]} | Q(1 hàng) < Q(ba) < Q(2 hàng) | 11,897481 < 19,581899 < 23,802080 |
| C3 | chọn n [23–29] | chonSoDau(GOC) | n_min = 10; chon.n ≥ 10; chon.Qsp ≥ 30; mọi n < chon.n đều không đạt | ω 9; q1 1,44; chon n = 15 (2 hàng đủ + 3 đầu), Qsp 31,2906, PB_m 40,594; dãy (n; đủ; lẻ; Qsp; đạt): (10;1;4;21,6357;×) (11;1;5;23,1052;×) (12;2;0;23,8021;×) (13;2;1;26,5149;×) (14;2;2;29,2319;×) (15;2;3;31,2906;✓) (16;2;4;33,5635;✓) (17;2;5;35,0366;✓) |
| C4 | hang_rieng [30–36] | GOC + hang_rieng [{0, nhanh_trai, nhanh_phai}]; GOC + hang_rieng [{0, nhanh_trai[2..]}] | Qsp = GOC (±5e-7); Qsp < GOC | 23,802080; 16,875571 |
GOC đầy đủ (2 hàng): P1 0,056123; QI 11,897481; PA 0,20942; Bp 675,913884; Qsp 23,80208; PJ 0,246559; PB 0,364647; Qbom 30 (nhánh Q_min); be 108; vMax 6,7498;
canhBao = ["KHÔNG ĐẠT: Q sprinkler 23.80 < Qmin 30 (B.3.1)", P_van].

### 2.4 Ca bổ sung cho hàm phụ (giá trị lõi)
- dnTheoSoDau: 1→25, 2→25, 3→32, 4→40, 5→40, 6→50, 10→50, 11→65, 20→65, 21→80, 36→80, 37→100, 75→100, 76→125, 140→125, 141→150.
- vanToc(10; DN100) = 1,1332; (1; DN32) = 0,9453; (1; "DN70" ngoài bảng ⇒ d = 70) = 0,2598 m/s. tonThat(60; DN125, 10 m) = 0,021251 MPa.
- `04_BACKEND/test/thuy_luc.test.ts` (3 ca, chuẩn hoá ô web + Excel): không chuyển; chỉ mượn quy tắc đọc số VN cho hộp thoại plugin.
- Đề xuất thêm ca vàng C# (chưa có trong TS): (i) L2 — chonSoDau với S nhỏ (n < moiHang); (ii) ca có `kt` hàn điện + vận tốc theo d đúng; (iii) ca mạng cây từ CAD đối chứng
  với MAU (mục 4.4).

---

## 3. Quy tắc người dùng đã chốt và 5 điểm chờ chốt

### 3.1 Đã chốt (giữ nguyên khi chuyển)
| Quy tắc | Nguồn | Trong lõi TS |
|---|---|---|
| Smin (Bảng 1) ≠ Stt (diện tích thực tế các đầu hoạt động trên bản vẽ); Stt ≥ Smin; Stt < Smin thì Qmin giảm theo K = Stt/Smin (chú thích 5 Bảng 1) | [KBT:11], [SK:27] | chỉ có trường S, S_tt; **chưa áp hệ số giảm** ((e)) |
| Qtt = Stt × imin chỉ tham chiếu; **Qsp = Qmintt (H11)** dùng so đạt | [KBT:12], [KBT:15] (chốt 05/11) | `dat` so với `Q_min` ✓ |
| ntt,tk đếm từ bản vẽ; **Ω = Stt/ntt,tk là kết quả**, ≤ 12 m² (nhóm 1–3) / 9 m² (4–7) | [KBT:13], [KBT:16] | cảnh báo Ω ✓ [TL:147–148]; **`chonSoDau` vẫn dùng Ω cố định 12/9 và q1 = Ω·i** [TL:242] — trái quy tắc, C# phải đổi |
| q1min = Ω × imin; q1 chỉnh được; P1 = (q1/K)² | [KBT:14] | q1 nhập ✓, P1 ✓ |
| QBmin = số tia × 2,5 (H.5/H.6, ô H21); lưu lượng chạy ống/bơm/bể = số tia × lăng **H.7 theo chiều cao tia đặc** | [KBT:42], [KBT:48], [SK:24] (chốt 01/11) | `q_tia_h6` (2,5), `q_tia` ✓ |
| Tổn thất cuộn vòi = L_voi·Q²·Kp/100, Kp 0,012 (DN50), L_voi mặc định 20 m (bán kính tủ nếu có; sơ bộ 20/40 m) | [KBT:78], [4513:21–24] | ✓ (nhưng xem (a)) |
| F106: QII dùng áp nút b (B.2.10.12); D184: ống vòng dùng lăng H.7 | [SK:23], [KBT:49] | ✓ |
| Cục bộ 20 % trên (PJ − P1), không nhân cả P1 | [KBT:45] | ✓ (nhưng xem (c)) |
| Họng chung: ống mang Qsp + QVT, so áp PVT tại nút (max, không cộng); riêng: ống chỉ Qsp, QVT cộng ở bơm | [KBT:25], [KBT:41] | ✓ |
| 2 trục cấp mỗi trục ½ Q; đoạn ống góp sát bơm cả Q; công trình lớn ống chính tầng là mạch vòng | [KBT:24], [KBT:57] | `vong` + `ca` ✓ |
| Vùng tính: hàng xa đủ đầu, hàng cuối lấy đầu gần nút nhất, tăng n tới Q_CT ≥ QTT; tăng ống không tăng lưu lượng | [KBT:23], [KBT:39], [KBT:60] | `chonSoDau`, `hang_cuoi` ✓ |
| Một vị trí tính = điểm xa nhất bất lợi nhất về áp; tính thêm khi có khu nhóm cao hơn, bơm lấy Qmax, Hmax | [KBT:58] | ngoài lõi (plugin chọn) |
| Đầu chủ đạo trên mạch vòng: đầu cuối phía dài của nhánh ở điểm xa nhất trên vòng (≈ chu vi/2); ưu tiên đầu cao nhất | [KBT:59] | ngoài lõi |
| Bơm: 150 % Qtk ≥ 65 % Htk; H(Q = 0) ≤ 140 % Htk; MPa → m dùng 101,97 | [KBT:33], [KBT:43] | `bom_kiem` ✓ (tập huấn C07, chưa nguyên văn) |

### 3.2 Năm điểm chờ chốt — C1 mục 3.2 [C1:271–282]
| # | Nội dung | Căn cứ nguyên văn | Đề xuất cho lõi C# |
|---|---|---|---|
| (a) | Cộng TRÙNG tổn thất cuộn vòi: PVT = P_lang (H.7 đã gồm vòi 10/15/20 m) + L_voi·q²·Kp | "Mỗi ô là lưu lượng lăng phun (L/s), sau đó là áp suất (MPa) của họng nước chữa cháy với chiều dài cuộn vòi 10 m / 15 m / 20 m" [H:187]; "Áp suất của họng nước chữa cháy phải được tính toán tổn thất của cuộn vòi chữa cháy dài 10, 15 và 20 m" (H.2.7 CT1 [H:219]) — mâu thuẫn quy tắc [KBT:78] | cờ `CongToanBoCuonVoi` (mặc định = true như TS để khớp ca vàng) và `L_voi_trong_H7` (10/15/20); false ⇒ cộng Kp·q²·max(0, L_voi − L_H7)/100. Cần người dùng chốt |
| (b) | Bể = Qbom·3,6 (cố định 60 phút) + Q_ngoài·2·3,6 | t theo Bảng 1 (nhóm 1: 30 min) — B.3.15 "phải tính thời gian chữa cháy theo Bảng 1" [7336 tr.42]; ngoài nhà 3 h (ngoại lệ 2 h / 1 h, H.1.3.3) | viết lại: W = 3,6·(Qsp·t_sp + QVT·t_sp (B.3.16) + Q_ngoài·t_ngoài); t lấy từ thongSoNhom; giữ hàm cũ `beCu` chỉ cho ca vàng |
| (c) | 20 % cục bộ tính trên (PJ − P1) cả khi PVT thắng (PJ chứa hiệu áp họng) | B.3.13: "tổn thất cục bộ … bằng 20 % tổn thất dọc đường mạng lưới đường ống" [7336 tr.42] | cộng dồn riêng ΣΔP dọc đường trên ĐƯỜNG KIỂM SOÁT (đường sprinkler hay đường họng, đường nào thắng thì lấy ΣΔP của nó); cờ để so với cách cũ |
| (d) | `P_van` cộng thêm trên 20 % | B.3.13 "(bao gồm cả tổn thất trong bộ điều khiển)"; B.3.12 công thức chi tiết PCB2 [7336 tr.41] | 2 chế độ loại trừ: "Gần đúng 20 % (B.3.13)" — không cộng P_van; "Chi tiết (B.3.12)" — ΣPCB1 phụ kiện + P_van catalogue, không 20 %. Mặc định đề xuất: gần đúng 20 % (cần chốt vì C07 tách HCB2) |
| (e) | Thiếu: K = Stt/S giảm Qmin không tự áp; Q_ngoài chỉ ở nhánh tối thiểu của Qbom; ống nhánh họng dùng q 1 tia cho đoạn mang 2 tia | chú thích 5 Bảng 1 ([C1:70], FP `sprinkler.bang1.ct5.he_so_giam_q` verified); B.3.8 Q = QCCTĐ + QTN | Q_yc = Qmin·min(1, Stt/S); Qbom = max(Qsp + QVT, Q_min + QHR6) + Q_ngoài (nếu chung bơm); đoạn ống họng mang số tia thật theo sơ đồ (mạng cây mục 4 tự giải) |

Bản tham khảo `07_CAD/20_Tinh_PCCC/07_THUY_LUC_PCCC/cad/LoiThuyLuc20.cs:43–97` đã có sẵn các cờ tương ứng (`CongToanBoCuonVoi`, `DaiVoiTrongH7M`, `DungCucBo20Pct`,
`PVanChiTietMpa`, `ThoiGianNgoaiNhaH` 3 h) — có thể mượn tên trường, nhưng mặc định phải theo người dùng chốt.

---

## 4. Giới hạn của lõi TS với mạng ống quét từ CAD, và thuật toán đề xuất

### 4.1 Chỗ lõi TS đang XẤP XỈ hoặc GIẢ ĐỊNH CẤU TRÚC
| # | Giả định của lõi | Mạng CAD thật | Hậu quả |
|---|---|---|---|
| G1 | Mọi hàng giống hàng I (B.2.10.8 "các hàng có cấu trúc giống nhau"), ngoại lệ khai tay `hang_rieng` / `hang_cuoi` | mỗi nhánh mỗi khác (số đầu, DN, L, lệch tâm) | phải khai tay từng hàng; dễ sai |
| G2 | Một hàng = tối đa 2 nhánh (trái/phải) gặp nhau ở 1 nút trên ống chính | nhánh có nhánh con, nhánh nối qua đoạn lên/xuống (drop, sprig), đầu trên + dưới trần | không biểu diễn được |
| G3 | Ống chính là MỘT đường thẳng, các hàng nối tuần tự | ống chính rẽ chữ T, hai ống phân phối song song, cross-main + branch-line | không biểu diễn được |
| G4 | Không có chênh cao trong vùng tính; Z một số duy nhất cộng cuối (B.3.9) | mái dốc, đầu dưới sàn kỹ thuật, nhiều cao độ | Bp = Q²/P không còn bất biến (q ∝ √P chỉ đúng với P tại đầu; ΔP_tĩnh không ∝ Q²) ⇒ sai số khi lệch cao độ > 0,5–1 m trong vùng |
| G5 | Vòng = ½ Q mỗi nửa (B.2.12, gần đúng) | vòng không đối xứng, vòng lồng nhau, lưới (grid) | sai phân bố lưu lượng; nửa dài nhận ít hơn ½ thực tế |
| G6 | Đầu chủ đạo do người nhập (nhánh trái, đầu 1) | phải tự xác định | có thể chọn nhầm đầu không bất lợi nhất |
| G7 | Họng nối ngay sau đoạn vòng đầu tiên; PVT không tính chênh cao họng – đầu phun | họng ở tầng khác, vị trí bất kỳ | sai áp nút họng |
| G8 | Vận tốc chỉ kiểm một phần đoạn (L3) | — | sót đoạn vượt 10 m/s |

### 4.2 Thuật toán đề xuất: "cây + đặc tính nút" (tổng quát hoá B.2.8–B.2.12, KHÔNG thêm công thức ngoài tiêu chuẩn)

**Dữ liệu (từ quét CAD, `DocMangOng` — GAP d khảo sát B):**
- Nút `Nut {id, x, y, z (m), loai: DAU | TE | CO | NGUON | HONG, K (đầu), tenNhan}`; đoạn `DoanMang {id, tu, toi, DN, d, L (chiều dài 3D = √(ΔxΔy² + Δz²) hoặc ngang + đứng), KT | A, loai_ong}`.
- Đầu HOẠT ĐỘNG = đầu trong đa giác vùng tính (người dùng quét, hoặc tự chọn theo C07, bước 5). Đầu ngoài vùng: lưu lượng 0 (bỏ khỏi đồ thị tính, vẫn vẽ).
- Nút NGUỒN = điểm nối cụm van / trục đứng (người dùng chọn hoặc block `NUOC_BOM_*`/cụm van).

**Bước 1 — Cắt gọn thành cây:** từ nguồn duyệt BFS, bỏ nhánh không dẫn tới đầu hoạt động (Q = 0, không tổn thất). Nếu còn vòng ⇒ bước 4.

**Bước 2 — Đặc tính nhánh con (đúng tinh thần B.2.10.8–9, B.2.11.3):** mỗi cây con gốc u được mô tả bằng hàm `Q_u(P_u)` đơn điệu tăng:
- Đầu phun: `Q(P) = K·√P` (B.2.2).
- Trường hợp KHÔNG chênh cao trong cây con (mọi đầu cùng z và mọi nút cùng z): `Q_u(P) = √(B_u·P)` với `B_u = Q_u²/P_u` — đây chính là đặc tính Bp của B.2.10.9, bất biến theo áp
  (vì ΔP ∝ Q², q ∝ √P ⇒ nhân P lên λ thì mọi Q nhân √λ). Tính B_u một lần bằng cách "tính ngược" từ một áp khởi đầu bất kỳ như `nhanh()`.
- Có chênh cao: dùng đặc tính hai tham số `Q_u(P) = √(B_u·(P − P0_u))` với P0_u = (z_đầu − z_u)/100 khi mọi đầu trong cây con cùng cao độ (đường ống xuống/lên chỉ ở đoạn gốc — trường hợp
  phổ biến: nhánh dưới trần nối từ ống chính qua đoạn đứng). Đầu ở nhiều cao độ: tính số (nội suy) bằng giải lồng bước 3.

**Bước 3 — Tính ngược từ đầu chủ đạo (thứ tự B.2.8 → B.2.10.13):**
1. Đặt q1 tại đầu chủ đạo (mặc định q1min = Ω·imin), `P1 = (q1/K)²`.
2. Đi dọc ĐƯỜNG CHÍNH từ đầu chủ đạo về nguồn (đường duy nhất trên cây). Tại mỗi nút v trên đường:
   `P_v = P_trước + ΔP(Q_đoạn) + (z_trước − z_v)/100` (B.2.8 + phần Z của B.3.9 tách theo từng đoạn; ΣΔz/100 trên đường chính = Z của lõi TS).
   Mỗi cây con bên c gắn vào v: `Q_c = Q_c(P_v)` (đặc tính bước 2); `Q_đoạn_sau = Q_đoạn_trước + ΣQ_c`.
   Với nhánh bên do chính đầu chủ đạo tạo (hàng I hai phía): nhánh còn lại tính độc lập từ đầu xa nhất của nó tới nút, nhánh áp thấp hơn được nâng `Q·√(P_v/P'_v)` — đúng B.2.11.3
   (trường hợp không chênh cao), tương đương dùng đặc tính.
3. Tới nguồn: Q_CT = Σq mọi đầu hoạt động; P_nguồn; ΣΔP dọc đường (tách ngang PDĐ1 / đứng PDĐ2 theo đoạn có Δz ≠ 0).
4. **Kiểm đầu chủ đạo đúng chưa:** sau khi có mọi P_đầu, nếu tồn tại đầu hoạt động i có q_i < q1min (do cao hơn hoặc xa hơn theo đường thủy lực) ⇒ đầu i mới là đầu bất lợi: đặt đầu i làm chủ
   đạo, lặp lại (tối đa số đầu lần; thường 1–2 lần). Không chênh cao ⇒ đơn giản là nhân mọi áp với (q1min/q_i)² (tính chất thuần nhất). Báo trong thuyết minh "đầu chủ đạo được xác định là …".
5. Điều kiện: Q_CT ≥ Q_yc (B.3.1); thiếu ⇒ tăng số đầu theo C07 (thêm đầu gần nút của hàng cuối) — KHÔNG tự tăng q1 trừ khi người dùng chọn phương án (đúng [KBT:62]).

**Bước 4 — Mạng vòng:**
- Chế độ TCVN (mặc định, để thuyết minh khớp tiêu chuẩn): "tính toán tương tự như mạng lưới cụt, nhưng ở mức 50 % lưu lượng nước tính toán cho mỗi nửa vòng" (B.2.12 [7336 tr.39]).
  Thực hiện: vùng tính → nút m (điểm vùng tính nối vòng) như cây; từ m về nguồn hai đường theo hai nửa vòng, mỗi đường mang Q/2; lấy áp lớn hơn của hai đường (nửa vòng dài hơn,
  [KBT:57]); đoạn chung (ống góp sát bơm, trục cấp đơn) mang cả Q (`ca`).
- Chế độ "kiểm chính xác" (DẪN XUẤT, ghi rõ không phải điều khoản): giải mạng vòng bằng Hardy-Cross trên các vòng độc lập (ΔP = Q²L/(100KT) như B.2.5, tổng ΔP quanh mỗi vòng = 0),
  đầu phun là nút có `q = K√P`. Dùng để báo lệch so với 50 % (cảnh báo khi lệch > 10 %), không thay kết quả TCVN trừ khi người dùng chọn.

**Bước 5 — Phần sau vùng tính (y nguyên lõi TS, sửa theo (a)–(e)):** ống/vòng về bơm, nút họng (tại đúng nút trên đồ thị, PVT + Δz họng – nút/100, lấy max), cục bộ 20 % trên ΣΔP dọc
đường của đường kiểm soát, PB = PJ + PCB + Z − PH (B.3.9), Qbom, bể, bom_kiem, vận tốc MỌI đoạn có Q > 0.

**Đối chứng với lõi TS:** đồ thị dựng lại từ số liệu MAU (hàng = 2 nhánh, ống chính thẳng, cùng cao độ) phải cho đúng Qsp 155,522396, PJ 1,127995 (khác 0 ở mức 1e-9) — đây là ca vàng
bắt buộc của bộ giải cây. GOC + hang_cuoi cũng vậy.

### 4.3 Trình bày "từng bước" để thuyết minh đối chứng được (giống Excel mẫu, đủ để kiểm tay)
- **Bảng NÚT** (theo thứ tự tính ngược): Nút | loại | z (m) | P (MPa) | q đầu (l/s) = K√P | Q vào nút từ nhánh bên (l/s) | căn cứ (B.2.2 / B.2.9 / B.2.11.3 / B.2.10.12).
  Đầu chủ đạo dòng 1 in đậm; dòng nút cân bằng ghi câu so áp "P'a = … < Pa = … ⇒ Q' = Q·√(Pa/P'a) = …" và "Bp = Q²/Pa = …".
- **Bảng ĐOẠN**: Đoạn (1-2, 2-a, a-b… theo nhãn nút bản vẽ hoặc tự đánh như [KBT:74]) | DN | d (mm) | L (m) | KT (Bảng B.2, loại ống) | Q (l/s) | v (m/s) | ΔP = Q²L/(100KT) (MPa) |
  Δz/100 | P đầu → P cuối | căn cứ. Đoạn vòng ghi "½ Q (B.2.12)".
- **Bảng TỔNG**: Q_CT vs Q_yc (B.3.1), PDĐ1, PDĐ2, ΣPCB (20 % hay chi tiết), PĐP, Z, PH, PB (B.3.9), PB ≤ 1 MPa (B.3.14), v_max ≤ 10 m/s (B.1.9), Qbom (B.3.8), W bể (B.3.15–16, H.2.9).
- Mỗi số trong bảng mang công thức + số thay vào (lưu ý 2 của `CLAUDE.md` dự án con); nhãn nút trên bảng TRÙNG nhãn vẽ trên sơ đồ không gian 3D (B.1.7 "phải được thể hiện dưới dạng sơ đồ
  không gian (không bắt buộc phải theo tỷ lệ)" và B.1.8 "Khu vực để tính toán … phải được đánh dấu trên sơ đồ tại vị trí bố trí đầu phun chủ đạo" [7336 tr.34]).

---

## 5. Đơn vị và hằng số

### 5.1 Hệ số K đầu phun
| Dạng | Công thức | Hệ số đổi sang K lõi (q = K·√P, l/(s·MPa^0,5)) |
|---|---|---|
| TCVN 7336 B.2.2: "q1 = 10K√P … K – hệ số hiệu suất của đầu phun, được lấy từ tài liệu kỹ thuật, l/(s.MPa^0,5); P – áp suất tại đầu phun, MPa" [7336 tr.35] | q = 10·K_TCVN·√P | K_lõi = 10·K_TCVN |
| Hệ Mỹ (catalogue UL/FM): K gpm/psi^0,5 | q[gpm] = K·√P[psi] | K_lõi = K·0,0630902/√0,00689476 = **0,759808·K** (K5,6 → 4,2549; K8 → 6,0784; K11,2 → 8,5098; K16,8 → 12,7647) |
| Hệ mét (catalogue EN/ISO): K l/(min·bar^0,5) (K80, K115…) | q[l/min] = K·√P[bar] | K_lõi = K·√10/60 = **0,0527046·K** (K80 → 4,2164; K115 → 6,0610) |
| Hệ Nga/C07: H1 = (I·Fv/kv)² theo m.c.n | — | CHƯA CÓ NGUYÊN VĂN đơn vị kv (tài liệu tập huấn); không dùng trong lõi |
Hằng: 1 gal(US)/min = 0,0630902 l/s; 1 psi = 0,00689476 MPa; 1 bar = 0,1 MPa. (Định nghĩa đơn vị, không phải điều khoản.)
Lưu ý: TCVN ghi đơn vị K_TCVN "l/(s·MPa^0,5)" nhưng có thừa số 10, nên số K_TCVN bằng 1/10 số K "thật" theo l/(s·MPa^0,5) — hộp thoại plugin phải hỏi rõ dạng K (gpm / l/min·bar / TCVN).

### 5.2 KT, A, d theo DN và loại ống
- **Bảng B.1** (A, s²/l⁶; DN | d tính toán | nhám lớn nhất / vừa / nhỏ nhất) [7336 tr.36]: 20 | 20,25 | 1,643 / 1,15 / 0,98 · 25 | 26 | 0,4367 / 0,306 / 0,261 · 32 | 34,75 | 0,09386 / 0,0656 / 0,059 ·
  40 | 40 | 0,04453 / 0,0312 / 0,0277 · 50 | 52 | 0,01108 / 0,0078 / 0,00698 · 70 | 67 | 0,002893 / 0,00202 / 0,00187 · 80 | 79,5 | 0,001168 / 0,00082 / 0,000755 ·
  100 | 105 | 0,0002674 / 0,000187 / – · 125 | 130 | 0,00008623 / 0,0000605 / – · 150 | 155 | 0,00003395 / 0,0000238 / –.
- **Bảng B.2** (KT; loại | DN | OD mm | dày mm | KT) [7336 tr.36–37]:
  - Ống thép hàn điện: 15 | 18 | 2,0 | 0,0755 · 20 | 25 | 2,0 | 0,75 · 25 | 32 | 2,2 | 3,44 · 32 | 40 | 2,2 | 13,97 · 40 | 45 | 2,2 | 28,7 · 50 | 57 | 2,5 | 110 · 65 | 76 | 2,8 | 572 ·
    80 | 89 | 2,8 | 1429 · 100 | 108 | 2,8 | 4322 · 100 | 108 | 3,0 | 4231 · 100 | 114 | 2,8 | 5872 · 100 | 114* | 3,0* | 5757 · 125 | 133 | 3,2 | 13530 · 125 | 133* | 3,5* | 13190 ·
    125 | 140 | 3,2 | 18070 · 150 | 152 | 3,2 | 28690 · 150 | 159 | 3,2 | 36920 · 150 | 159* | 4,0* | 34880 · 200 | 219* | 4,0* | 209900 · 250 | 273* | 4,0* | 711300 ·
    300 | 325* | 4,0* | 1856000 · 350 | 377* | 5,0* | 4062000.
  - Đường ống thép dẫn khí và nước: 15 | 21,3 | 2,5 | 0,18 · 20 | 26,8 | 2,5 | 0,926 · 25 | 33,5 | 2,8 | 3,65 · 32 | 42,3 | 2,8 | 16,5 · 40 | 48 | 3,0 | 34,5 · 50 | 60 | 3,0 | 135 ·
    65 | 75,5 | 3,2 | 517 · 80 | 88,5 | 3,5 | 1262 · 90 | 101 | 3,5 | 2725 · 100 | 114 | 4,0 | 5205 · 125 | 140 | 4,0 | 16940 · 150 | 165 | 4,0 | 43000.
  - Nguyên văn chú thích: "Các ống có thông số được đánh dấu bằng "*" được sử dụng trong các mạng đường cấp nước bên ngoài." Ống nhựa: "Sức cản đơn vị của ống nhựa được lấy theo thông
    số của nhà sản xuất … đường kính của ống nhựa được biểu thị bằng đường kính ngoài" (B.2.7 [7336 tr.37]).
  - Tiêu đề cột ghi "KT, x 10-6 l6/s2" nhưng mọi bảng tính, C07 và lõi dùng thẳng số trong bảng; kiểm chéo: A_DN125 (nhám lớn) = 8,623e-5 ≈ 1/KT (1/13190 = 7,58e-5; 1/16940 = 5,9e-5)
    ⇒ dùng thẳng là nhất quán với dạng A của B.2.5; "x 10-6" coi là lỗi in (NGHI văn bản, giữ như C1 [C1:114]).
  - d trong = OD − 2·dày (lõi dùng cho thép dẫn khí và nước). Đề xuất dữ liệu: khóa (loai_ong, DN, OD, dày) → {d, KT}; CAD quét DN, người dùng chọn loại ống một lần cho cả hệ.
- DN dùng trong lõi theo Bảng B.3: "DN70" của bảng ↔ DN65 (ONG_DN65) [C1:115–116].

### 5.3 Hằng khác
- Z = H/100 MPa (B.3.9 "Z = H/100" [7336 tr.41]); đổi MPa → m.c.n trong kết quả bơm: × 101,972 (lõi) — chọn MỘT quy ước và ghi trong thuyết minh (Z dùng 100, PB_m dùng 101,972
  là hai quy ước khác nhau: kết quả lệch ~2 %; NÊN báo người dùng).
- Kp vòi: 0,012 (50 mm), 0,00385 (66 mm), h = Kp·q²·l (m) [4513:5–19]; chia 100 để ra MPa (quy ước 1 MPa = 100 m của lõi).
- v ≤ 10 m/s, ống hút ≤ 2,8 m/s (B.1.9); PB tại bộ điều khiển ≤ 1 MPa (B.3.14); P1 ∈ [0,05; 1] MPa (0,05 = Hmin catalogue C07, chỉ cảnh báo); cục bộ 20 % (B.3.13).
- Không có hệ Mỹ psi/gpm cho ống (Hazen-Williams) trong lõi; HW không có trong TCVN 7336 (CHƯA CÓ NGUYÊN VĂN NFPA 13, K5 của C1) — không đưa vào lõi C#.
