# LUẬT TÍNH — 19_TINH_TOAN_PCCC

Nối mỗi phép tính / phép kiểm của plugin Tính toán PCCC với điều khoản, file nguyên văn (đường dẫn từ gốc repo : dòng) và hàm mã. Trị số quy chuẩn KHÔNG chép ở đây:
nguyên văn ở `01_TRI_THUC/` gốc repo, số máy đọc ở `03_DU_LIEU_TINH/*.json` (mỗi dòng có `nguon` + `nguyen_van`), công thức + nút ? ở `01_TRI_THUC_TINH/NN_*.md`.
Mức: **KHÔNG ĐẠT** (kết luận chung KHÔNG ĐẠT) · **CẢNH BÁO** (đạt nhưng phải xem) · **THÔNG TIN** (ghi thuyết minh) · **LỖI CHẶN** (không ra số, báo người dùng sửa số liệu).

---

## 10 — Thủy lực (`10_THUY_LUC/`, tri thức `01_TRI_THUC_TINH/10_THUY_LUC.md`, dữ liệu `03_DU_LIEU_TINH/thuy_luc_7336.json`)
Viết tắt file: **T** = `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md` · **H** = `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md` ·
**P** = `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md` · **KBT** = `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md` (quy tắc người dùng).
Cột "Ngưỡng JSON" = khoá trong `thuy_luc_7336.json` mã phải đọc (không viết cứng trị số).

### 10.1 Phép kiểm K1–K23 (KE_HOACH_THUY_LUC.md mục 4.9)
| Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Hàm mã |
|---|---|---|---|---|---|---|
| K1 | Lưu lượng hệ | Q_CT ≥ Q_yc (Q_yc = Q_H × hệ số CT5) | KHÔNG ĐẠT | TCVN 7336:2021 B.3.1 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:749,751,755` | `GiaiMang.Giai` (vòng tăng n, 4.5) → `TrinhBayTl.DienSo` |
| K2 | Cường độ trung bình vùng tính | Q_CT / Stt ≥ i | KHÔNG ĐẠT | TCVN 7336:2021 B.1.9 gạch 4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:547` | `GiaiMang.Giai` |
| K3 | Diện tích vùng tính | Stt (hợp ô a_n × a_d) ≥ S, hoặc vùng gồm mọi đầu (áp CT5 khi TL_CT5 = Có) | KHÔNG ĐẠT | TCVN 7336:2021 Bảng 1 + CT5; Bảng 3 CT4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:147,170,242` | `VungTinh.DienTichO`, `GiaiMang.Giai` |
| K4 | Ω = Stt / n | ≤ Ω_max (TL_OMEGA_MAX 12 / 9 m²) | CẢNH BÁO | quy tắc người dùng 05/11 (tập huấn C07) — CHƯA CÓ NGUYÊN VĂN trong TCVN | `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:13` | `GiaiMang.Giai` |
| K5 | Vận tốc mọi đoạn có Q (cả đường về bơm; trừ ống của mạch họng riêng, không vào bảng ĐOẠN) | v ≤ 10 m/s; dòng "hút" ≤ 2,8 m/s | KHÔNG ĐẠT | TCVN 7336:2021 B.1.9 gạch 2 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:543` | `GiaiMang.Giai` (KqDoan.V). Ngưỡng JSON `nguong.v_max`, `nguong.v_max_hut` |
| K6 | Áp mọi đầu hoạt động (đã tính; họng quyết định cột áp ⇒ cộng số lớn hơn trong `DoiAp` và `PB − PBSp`) | P ≤ 1 MPa | KHÔNG ĐẠT | TCVN 7336:2021 5.1.4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:244` | `GiaiMang.Giai`. Ngưỡng `nguong.p_dau_max` |
| K6b | Áp lớn nhất MỌI đầu quét được (cận trên: PB + PH − (z − z_B)/100) | P_max ≤ 1 MPa | CẢNH BÁO (liệt kê đầu, "cần giảm áp / chia vùng") | TCVN 7336:2021 5.1.4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:244` | `GiaiMang.Giai` (ApDauMax, DsDauVuot). Ngưỡng `nguong.p_dau_max` |
| K6c | Chế độ TÍNH NHANH: áp lớn nhất đầu trong vùng (cận trên P_vùng = áp nút hàng cuối, ≥ mọi đầu trong vùng) | P_vùng ≤ 1 MPa | CẢNH BÁO (cận trên, chưa phải áp đầu thật — như K6b) | TCVN 7336:2021 5.1.4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:244` | `TrinhBayTs.Tao` (TsKetQua.Pvung). Ngưỡng `nguong.p_dau_max` |
| K7 | Áp đầu chủ đạo | P1 ≥ P_min hãng (TL_P_MIN_HANG) | CẢNH BÁO | B.1.9 gạch 4 (theo tài liệu kỹ thuật nhà sản xuất); trị số 0,05 MPa CHƯA CÓ NGUYÊN VĂN (catalogue / C07) | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:547` | `GiaiMang.Giai` |
| K8 | Áp tại bộ điều khiển (TL_VI_TRI_BDK: trạm bơm ⇒ PB + PH; điểm nguồn ⇒ P_nguồn) | ≤ 1 MPa | KHÔNG ĐẠT (ghi "trừ khi có quy định khác theo thông số kỹ thuật") | TCVN 7336:2021 B.3.14 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:874` | `GiaiMang.Giai` (ApBoDieuKhien). Ngưỡng `nguong.p_bdk_max` |
| K9 | Lưu lượng lăng họng | q_t (H.7) ≥ q_min,tia (H.5 / H.6) | CẢNH BÁO | QCVN 10:2025 Bảng H.5, H.6; H.2.1 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:140,145,173` | `GiaiMang.Giai` (dùng `HongBom`) |
| K10 | Áp tại họng khi kết hợp (chung mạch): ApHong của c* VÀ P_max mọi tủ | ≤ 0,4 MPa | CẢNH BÁO (liệt kê tủ "cần giảm áp") | TCVN 7336:2021 5.2.23 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:360` | `GiaiMang.Giai` (ApHong, ApTuMax, DsTuVuot). Ngưỡng `nguong.p_hong_ket_hop_max` |
| K11 | K mặc định hoặc K đoán | không đầu hoạt động nào dùng TL_K hay K đoán từ chữ trên bản vẽ (nhãn, tên block, ghi chú chung) | CẢNH BÁO "kiểm K theo catalogue" | TCVN 7336:2021 B.2.2 ("được lấy từ tài liệu kỹ thuật") | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:579` | `GiaiMang.Giai` |
| K12 | Đầu chủ đạo đúng | min q_i / q1 = 1 ± 1e-9 sau `GiaiTheoQ1` (h* = argmin) | THÔNG TIN | TCVN 7336:2021 B.3.4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:784` | `GiaiLuoi.GiaiTheoQ1`, `GiaiMang.Giai` |
| K13 | Khoảng cách giữa các đầu vùng tính (dọc nhánh + giữa nhánh) | ≤ L_max (Bảng 1) và ≥ 1,5 m | KHÔNG ĐẠT | TCVN 7336:2021 Bảng 1 (cột khoảng cách tối đa), 5.2.22 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:149,358` | `VungTinh.KiemKhoangCach`. Ngưỡng `bang1[].l_max`, `nguong.kc_dau_min` |
| K14 | Họng chung mạch: DN ống sprinkler mà từng tủ rẽ vào (ống kế chỗ rẽ, về phía nguồn; hai phía dài bằng nhau ⇒ DN nhỏ hơn) | mọi tủ ≥ DN65 | CẢNH BÁO (liệt kê tủ) | QCVN 10:2025 H.2.15 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:234` | `GiaiMang.Giai` (DnTu). Ngưỡng `nguong.dn_hong_chung_min` |
| K15 | Tia đặc họng | h_t ≥ max(cao tia tối thiểu H.2.7, cao phòng); DN50 mà q_t > 4 l/s ⇒ dùng DN65 | CẢNH BÁO | QCVN 10:2025 H.2.7 + CHÚ THÍCH 2 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:214,215,216,217,218,220` | `GiaiMang.Giai`, `Bang7336.CaoTiaMin`. Ngưỡng `h27[]`, `nguong.q_tia_dn50_max` |
| K16 | Số tia ở một tủ | n_t ≤ 2 (plugin đặt cả n_t ở tủ c*) | CẢNH BÁO "đã quy ước đặt n tia ở một tủ (thiên an toàn)" | QCVN 10:2025 H.2.11 gạch 3 + CHÚ THÍCH 2 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:227,229` | `GiaiMang.Giai`. Ngưỡng `nguong.so_tia_tu_max` |
| K17 | Áp giữa van và đầu nối họng (P_max mọi tủ, cận trên ở điểm làm việc) | ≤ 0,45 MPa | CẢNH BÁO "giải pháp giảm áp lực dư" (áp thủy tĩnh H.2.6 KHÔNG kiểm — cần đường đặc tính bơm) | QCVN 10:2025 H.2.6 câu cuối | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:213` | `GiaiMang.Giai`. Ngưỡng `nguong.p_van_hong_max` |
| K18 | Nước chữa cháy ngoài nhà (hiện khi thuộc diện Bảng C.1 hoặc đã nhập Q ngoài) | không có mức đạt: Q ngoài có cộng hay không, thuộc diện mà Q = 0, thời gian bể so với H.1.3.3, cột áp tuyến ngoài nhà chưa tính | CẢNH BÁO | QCVN 10:2025 2.3.1, 2.3.2, Bảng C.1; H.1.3.3; cộng đồng thời: suy ra từ H.1.5.3 và TCVN 7336 B.3.8 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-nuoc-chua-chay.md:6,7,57` · `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:101,106,128` | `HongBom.NhacNgoai` (chung hai chế độ) → `TrinhBayTl.DienSo`; tính nhanh: dòng "Cảnh báo lõi" (`TrinhBayTs.Tao`). Ngưỡng `nguong.t_ngoai_nha_h`, `nguong.t_ngoai_1h`, `nguong.q_ngoai_1h_f1_f4`, `nguong.q_ngoai_1h_f5` |
| K19 | ½ Q mỗi nửa vòng so với giải mạng, cùng vùng (chỉ khi dùng cách ½ Q và mạng sprinkler hoặc mạch họng riêng có vòng); áp sau bơm PB + P_H của giải mạng lấy số lớn nhất qua mọi tủ, Q_CT ở tủ đã chọn | áp sau bơm và Q_CT ≥ 99 % giải mạng; áp sau bơm ≤ 1,5 lần | CẢNH BÁO "chọn Giải mạng mọi trường hợp"; giải mạng không ra ⇒ THÔNG TIN | ½ Q: quy ước người dùng chốt 18/12; hai ngưỡng: quy ước plugin, CHƯA CÓ NGUYÊN VĂN | `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:22` | `GiaiMang` (DoiChieuMang) → `TrinhBayTl.DienSo`. `TriSoTl.MANG_THIEU`, `TriSoTl.MANG_DU` |
| K20 | Đối chiếu vùng gọn (chỉ hiện khi vùng gọn đòi PB hoặc Qbom lớn hơn) | vùng gọn không đòi hơn vùng lấy theo C07 | CẢNH BÁO; bơm giữ theo vùng C07 | cách lấy vùng: công văn C07; vùng gọn: quy ước plugin, CHƯA CÓ NGUYÊN VĂN | `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:23,60` | `GiaiMang` (TimVungGon) → `TrinhBayTl.Kiem` |
| K21 | So đủ các vùng tính (chỉ hiện khi còn vùng chưa giải hoặc giải lỗi) | mọi vùng có thể bất lợi nhất đã tính và so | CẢNH BÁO khi chỉ hết giới hạn số vùng (người dùng chốt 24/12); KHÔNG ĐẠT khi có vùng giải lỗi | bơm lấy số lớn nhất của các phương án; giới hạn số vùng: quy ước plugin, CHƯA CÓ NGUYÊN VĂN | `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:58` | `GiaiMang` (BatLoiNhat) → `TrinhBayTl.Kiem` |
| K22 | Bơm đã chọn (chỉ hiện khi nhập TL_BOM_Q hoặc TL_BOM_H) | Q chọn ≥ Qbom; H chọn ≥ PB (m) | KHÔNG ĐẠT | TCVN 7336:2021 B.3.8, B.3.9 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:810,816` | `TrinhBayTl.ThieuBom` → `TrinhBayTl.Kiem` |
| K23 | Bể đã chọn (chỉ hiện khi nhập TL_BE) | V chọn ≥ W | KHÔNG ĐẠT | TCVN 7336:2021 B.3.15, B.3.16; QCVN 10:2025 H.2.9, H.1.3.3 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:876,878`; `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:101,222` | `TrinhBayTl.ThieuBe` → `TrinhBayTl.Kiem` |

### 10.2 Lỗi chặn (`KetQuaMang.Loi` / `ThamSoTl.DocVao` loi — không ra số, thông báo rõ cho người dùng)
| Mã | Lỗi | Khi nào | Thông báo (ý) | Căn cứ / nguồn | Hàm mã |
|---|---|---|---|---|---|
| L1 | Thiếu tham số bắt buộc | ô Nguồn = Thiếu mà cần dùng (TL_NHOM, TL_CAO_XEP nhóm 5–7, TL_T nhóm 7, TL_HONG_SO_TIA khi có họng, TL_P_CB1/2 khi Chi tiết, cao tim ống tầng) | "Thiếu: <Tên> (<Mã>)" | — | `ThamSoTl.DocVao` |
| L2 | Ô ngoài miền | giá trị ngoài Min/Max mục 3.9 | "<Tên> = x ngoài miền a…b — có phải …?" | quy ước plugin | `ThamSoTl.DocVao` (`ThamSo.NgoaiMien`) |
| L3 | Nhóm không tra được bảng | nhóm 4.2; nhóm 1–4.1 cao phòng > 20 m; nhóm 5–7 cao phòng > 20 m (cao độ cuối Bảng 3); nhóm 5–7 h_x > 5,5 m; nhóm 7 nước "-" | "nhóm 4.2 chỉ có trị số dung dịch chất tạo bọt" · "ngoài Bảng 3: nhập tay i, Q, S" · "Phòng cao … m > 20 m: ngoài phạm vi 5.2.2 TCVN 7336:2021 — nhập tay i, Q" · "h_x > 5,5 m: Bảng 2 CT5 cần thử nghiệm" | TCVN 7336:2021 5.2.2, Bảng 1, Bảng 2 CT5, Bảng 3 — T:155,158,207,209,290 | `Bang7336.TraNhom` → `ThamSoTl.DocVao` (KHÔNG báo lại ở GiaiMang) |
| L4 | Không có nguồn | không block cụm van / chân trục, không chọn điểm, mạng rỗng | "chưa có nguồn cấp: chọn bằng nút Nguồn…" | — | `DungDoThi.Dung`, `GiaiMang.Giai` |
| L5 | Vùng không có đầu / đầu vùng không nối nguồn | đa giác rỗng; đầu thuộc vùng ở phần mạng rời | "vùng tính không có đầu phun" · "đầu <handle> không nối nguồn" | — | `VungTinh`, `GiaiMang.Giai` |
| L6 | Đoạn thiếu DN | đoạn trong phần tính chưa có DN | "Đoạn thiếu DN: <khoá> tầng <t> — nhập ở thẻ Đoạn ống hoặc PCCC_TT_GAN Dn" | TCVN 7336:2021 B.2.5 — T:599,601 | `GiaiMang.Giai` |
| L7 | DN không có trong Bảng B.2 / B.1 | DN không có ở CẢ HAI loại ống B.2 (có ở loại kia ⇒ dùng + CẢNH BÁO); dạng A mà DN không có trong B.1; ô "-" của B.1 ở cột độ nhám đã chọn | "DN<x> không có trong Bảng B.2" · "Bảng B.1 DN<x> độ nhám nhỏ nhất: '-'" | TCVN 7336:2021 Bảng B.1, B.2 — T:611,622,626 | `Bang7336.OngTheoDn`, `Bang7336.B1`, `GiaiMang.Giai` |
| L8 | Thiếu file dữ liệu / dòng thiếu nguyên văn | không tìm thấy `thuy_luc_7336.json`; dòng bảng thiếu `nguon` / `nguyen_van` | "không thấy thuy_luc_7336.json (đã tìm: …)" · "<khoá>[i] thiếu nguon" | — | `Bang7336.Nap` (`TimDuLieu`) |
| L9 | Lỗi nội bộ bộ giải | GGA không hội tụ; kiểm chéo đặc tính đóng lệch > 1e-9; mất cân bằng nút > 1e-6 lần Q nguồn | "lỗi nội bộ: GGA không hội tụ" · "lỗi nội bộ: hai cách lệch" · "lỗi nội bộ: cân bằng khối lượng lệch" | KE_HOACH_THUY_LUC.md 4.4 | `GiaiLuoi.Giai`, `GiaiMang.Giai` (không ném ngoại lệ) |

### 10.3 Phép tính ↔ điều khoản (cách ghi bước thuyết minh: công thức → ký hiệu + đơn vị → số thay → kết quả → căn cứ)
| Phép tính | Công thức | Văn bản, điều | File nguyên văn:dòng | Hàm mã |
|---|---|---|---|---|
| Tra i, Q, S, t, L_max | Bảng 1 (H < 10) / Bảng 3 (10–20 m) / Bảng 2 (nhóm 5–7) | TCVN 7336:2021 Bảng 1 + CT4, Bảng 2, Bảng 3 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:149,168,182,211` | `Bang7336.TraNhom` |
| Hệ số chiều cao nhóm 5–7 | 1 + 0,1·⌈(H − 10)/2⌉ | Bảng 2 CT3 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:203` | `Bang7336.TraNhom` (JSON `bang2_ct3`) |
| Hệ số tải trọng cháy nhóm 2 | × 1,5 / × 2,5 | Phụ lục A CT4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:503,505,507` | `Bang7336.HeSoPlA` (JSON `pla_ct4`) |
| Giảm Q theo Stt/S | Q_yc = Q_H·Stt/S (vùng gồm mọi đầu) | Bảng 1 CT5, Bảng 3 CT4 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:170,242` | `GiaiMang.Giai` |
| Lưu lượng đầu | q = 10·K·√P (dạng lõi q = K·√P) | B.2.2, B.2.9 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:573,677` | `GiaiLuoi`, `DacTinh.Dau` |
| Tổn thất đoạn | ΔP = Q²·L/(100·K_T) hoặc A·Q²·L/100 | B.2.5, B.3.11 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:601,842` | `GiaiLuoi`, `LoiTs.TonThat` |
| Áp nút + chênh cao | P_g = P_f + ΔP + (z_f − z_g)/100 | B.2.8 + B.3.9 (Z = H/100) | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:673,834` | `GiaiLuoi`, `GiaiMang` |
| Hàng đối xứng / bất đối xứng | QI = 2·Q2-a; Bp = QI²/Pa; QII = √(Bp·Pb); Q = Q'·√(Pa/P'a) | B.2.10.6, B.2.10.9, B.2.10.12, B.2.11.3 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:701,711,723,735` | `DacTinh.Gop`, `LoiTs.TinhThuyLuc` |
| Vòng đơn | mỗi nửa vòng ½ Q | B.2.12 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:743` | `GiaiMang.Giai` (dạng B212) |
| Vòng của mạch họng riêng | mỗi nửa ½ QVT, lấy nửa tổn thất lớn hơn; tủ bất lợi chọn theo giải mạng | B.2.12 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:743` | `GiaiMang` (Mang.MaHong) |
| Đường về bơm | đoạn "cả Q" / "hút": Q_nguồn + QVT họng riêng + Q_ng; đoạn khác: Q_nguồn hoặc ½ (2 trục) | B.3.8 (cộng lưu lượng), B.2.12; số trục [KBT:24] | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:810,743` · `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:24` | `GiaiMang` (HoanTat) |
| Giải mạng (cấu hình khác) | cân bằng nút, áp nút duy nhất, cùng công thức PL B — phương pháp số GGA | B.2.5, B.2.2, B.3.9 (không có điều riêng) | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:601,573,834` | `GiaiLuoi.Giai`, `GiaiLuoi.GiaiTheoQ1` |
| Vận tốc | v = 4·Q/1000/(π·(d/1000)²) | B.1.9 gạch 2 (giới hạn); B.2.4 (dạng công thức) | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:543,587` | `GiaiMang`, `LoiTs.VanToc` |
| Họng: lưu lượng, áp | QVT = n_t·q_t; PVT = P_l + K_p·q_t²·L/100 | QCVN 10 H.2.1, Bảng H.7; TCVN 4513 6.19 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:141,187` · `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md:6,18,19` | `HongBom.PvtTaiTu`, `Bang7336.ChonH7`, `Bang7336.KpVoi` |
| Họng so áp tại nút rẽ | P_j = max(P_sp, P_họng) | B.2.11.3 ("lấy giá trị áp suất lớn hơn") | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:733` | `GiaiMang.Giai` |
| Cục bộ | PCB = 0,2·(PDĐ1 + PDĐ2) hoặc ΣPCB1 + PCB2 | B.3.13; B.3.12 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:872,854,858` | `HongBom.CucBo`. Ngưỡng `nguong.cuc_bo_ti_le` |
| Cột áp bơm | PB = PDĐ1 + PDĐ2 + ΣPCB1 + PCB2 + PĐP + Z − PH | B.3.9 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:818,834,836` | `GiaiMang.Giai`, `HongBom.PH` |
| Lưu lượng bơm | Qbom = max(Q_CT + QVT; Q_yc + QH,min) + Q_them + Q_ng | B.3.8; H.2.3; quy tắc QBmin | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:810,812` · `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:208` | `HongBom.QBomTrong` |
| Thể tích bể | W = 3,6·(t/60)·(Qbom − Q_ng) + 3,6·t_ng·Q_ng | B.3.15, B.3.16; H.2.9; H.1.3.3 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:876,878` · `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:222,101` | `HongBom.TheTichBe`. Ngưỡng `nguong.t_ngoai_nha_h`, `nguong.t_hong_rieng_h` |
| Sơ đồ không gian + vùng tính | trục đo xiên (quy ước chọn được, CHƯA CÓ NGUYÊN VĂN về kiểu chiếu) | B.1.7, B.1.8 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:535,537` | `MoHinhThuyLuc.Tao`, `TT_VeMoHinh` |
| Đổi đơn vị K | gpm: ×0,0630902/√0,00689476; l/(min·bar^0,5): /60/√0,1; TCVN: ×10 | định nghĩa đơn vị (không phải điều khoản); B.2.2 cho thừa số 10 | `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:573` | `Bang7336.DoiK`, `Bang7336.DocK` (JSON `k_dau_phun`) |

### 10.4 Quy tắc người dùng đã chốt dùng trong mã (KHÔNG phải văn bản pháp quy — thuyết minh ghi rõ)
| # | Quy tắc | Nguồn | Dùng ở |
|---|---|---|---|
| Q1 | Smin (Bảng 1) ≠ Stt: Stt = diện tích các đầu hoạt động bố trí trên bản vẽ (hợp ô a_n × a_d), không lấy Smin thay Stt | [KBT:11], [KBT:16]; `.claude/skills/tkpccc-thuy-luc/SKILL.md:27` | `VungTinh.DienTichO`, `GiaiMang` |
| Q2 | Ω = Stt / n là KẾT QUẢ (không gõ 12 / 9); ≤ 12 m² (nhóm 1–3) / 9 m² (nhóm 4–7) | [KBT:13], [KBT:16]; SKILL.md:27–28 | `GiaiMang` (K4), `LoiTs.ChonSoDau` (Sửa R4) |
| Q3 | q1min = Ω·i; q1 chỉnh được; P1 = (q1/K)² | [KBT:14]; SKILL.md:28 | `ThamSoTl`, `GiaiMang` |
| Q4 | Qsp so đạt với Q_min (Qmintt Bảng 1); Qtt = Stt·i chỉ tham chiếu | [KBT:15]; SKILL.md:28 | K1 |
| Q5 | QBmin = n_t × 2,5 (H.5 / H.6) chỉ để kiểm; lưu lượng chạy ống / bơm / bể = n_t × q lăng H.7 theo chiều cao tia đặc; QTK = max(Qtt, QBmin) | [KBT:15], [KBT:42], [KBT:48]; SKILL.md:24 | `HongBom.QBomTrong`, K9 |
| Q6 | Tổn thất cuộn vòi cộng TOÀN BỘ: h = K_p·q²·L_v (m), /100 ra MPa; K_p 0,012 vòi DN50; L_v = bán kính tủ hoặc 20 / 40 m | [KBT:78]; `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md:21,22,23` | `HongBom.PvtTaiTu` (TL_HONG_CACH_VOI mặc định) |
| Q7 | Họng so áp MAX tại nút rẽ (không cộng áp họng vào áp sprinkler); lưu lượng họng cộng vào đoạn từ nút rẽ về bơm; cột áp bơm = max(đường đầu phun, đường họng) đi trọn tới bơm, mỗi đường cộng 20 % của chính nó | [KBT:41], [KBT:25] | `GiaiMang` (4.7.1), `HoanTat` (4.7.3) |
| Q8 | Cục bộ 20 % chỉ trên ΣΔP dọc đường (không nhân cả P1): 20 %·(PJ − P1) | [KBT:45] | `HongBom.CucBo`, `LoiTs.TinhThuyLuc` |
| Q9 | 2 trục cấp: mỗi trục ½ Q; đoạn ống góp sát bơm mang cả Q; đếm số trục, không đoán | [KBT:24] | thẻ Về bơm, `TL_VE_BOM_SO_TRUC` |
| Q10 | Mạch vòng: tính bình thường tới nút cuối vùng (n), sau n mỗi nửa vòng mang ½ Q (vòng đơn B.2.12); công trình lớn ống chính tầng là mạch vòng | [KBT:22], [KBT:57] | `GiaiMang` (dạng B212), đối chiếu K19 |
| Q11 | Nhiều khu / tầng khác nhóm: tính từng vị trí, bơm lấy Q lớn nhất và H lớn nhất | [KBT:58] | `PhienThuyLuc.BangPhuongAn` |
| Q12 | Đầu chủ đạo: mạch vòng ≈ nửa chu vi từ điểm cấp; mạch cụt nhánh xa nhất theo đường ống; ưu tiên đầu cao nhất | [KBT:59] | `GiaiMang` (4.6) |
| Q13 | Vùng tính C07: n ≥ S/Ω tối thiểu; nhánh xa lấy đủ, hàng cuối lấy đầu GẦN NÚT ống chính; thiếu Q thì tăng số đầu (không tự tăng q1; tăng ống không tăng lưu lượng) | [KBT:23], [KBT:39], [KBT:60] | `VungTinh.ThuTuC07`, `GiaiMang` |
| Q14 | Lăng 13 mm, tia đặc 12 m là lựa chọn thường dùng (q 2,6 l/s) | [KBT:42] | mặc định `TL_HONG_LANG`, `TL_HONG_CAO_TIA` |
| Q15 | QII dùng áp nút của chính hàng (B.2.10.12), không dùng áp nút a (lỗi F106 Excel mẫu) | [KBT:49]; SKILL.md:23 | `LoiTs.TinhThuyLuc`, `DacTinh` |
| Q16 | Khoảng cách đầu: a ≤ a_max (Bảng 1), a ≥ 1,5 m (5.2.22), a_n × a_d ≤ 12 / 9 m² | [KBT:30] | K13, K4 |

---

## 13 — Hút khói (`13_HUT_KHOI_BU_KHI/`, tri thức `01_TRI_THUC_TINH/13_HUT_KHOI.md`, dữ liệu `03_DU_LIEU_TINH/hut_khoi.json`, hệ số phụ kiện `hut_khoi_he_so.json`)
Viết tắt file: **H** = `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` · **D** = `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md`. Cột "Ngưỡng JSON" = khoá `hang_so.*` mã phải đọc.
Phụ lục H là phụ lục THAM KHẢO, phụ lục D của QCVN 06 là BẮT BUỘC: thuyết minh nói rõ hai mức này. "Quy ước" = số của plugin, chưa có nguyên văn, người dùng sửa được ở ô.

### 13.1 Phép kiểm
| Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Ngưỡng JSON | Hàm mã |
|---|---|---|---|---|---|---|---|
| K1 | Mép dưới lớp khói, thấp nhất | Y ≥ 2 m | KHÔNG ĐẠT | QCVN 06 D.1.2 | D:21 | `y_min` | `LuuLuongHk.Tinh` |
| K2 | Phạm vi công thức (H.3) | Y ≤ 4 m | KHÔNG ĐẠT "phải tính theo mục H.3 của phụ lục, bản này chưa tính"; đã gõ Q ⇒ CẢNH BÁO | TCVN 5687:2024 H.2, CHÚ THÍCH | H:182 | `y_max` | `LuuLuongHk.Tinh` |
| K3 | Lưu lượng đang dùng | Q dùng ≥ Q tính | CẢNH BÁO, in cả hai số | TCVN 5687:2024 H.1, H.2 | H:178, 179 | — | `LuuLuongHk.Tinh` |
| K4 | Diện tích vùng khói | A ≤ 3.000 m² | CẢNH BÁO | QCVN 06 D.4 b, D.7 | D:105, 115 | `vung_khoi_max` | `LuuLuongHk.Tinh` |
| K5 | Phòng và hành lang chung hệ | không lẫn | CẢNH BÁO | QCVN 06 D.5 | D:107 | — | `LuuLuongHk.Tinh` |
| K6 | Rộng cánh cửa trong Bảng H.1 | 0,6 ≤ B ≤ 2,4 m | CẢNH BÁO, lấy mép bảng | TCVN 5687:2024 Bảng H.1 | H:49, 54 | bảng `H1` | `LuuLuongHk.Tinh` |
| K7 | Diện tích một miệng hút (chỉ gian phòng) | A vùng / số miệng thật ≤ 1.000 m² | CẢNH BÁO | QCVN 06 D.7 | D:115 | `mieng_dien_tich_max` | `CotApHk.Tinh` |
| K7a | Chiều dài hành lang một miệng hút | L / số miệng thật ≤ 45 m thẳng, 30 m gấp khúc, 20 m vòng khép kín | CẢNH BÁO, nêu số miệng cần | QCVN 06 D.6 | D:111 | `hl_mieng_thang`, `hl_mieng_gap`, `hl_mieng_vong` | `CotApHk.KiemHanhLang` |
| K7b | Chiều dài đoạn hành lang | L ≤ 60 m | CẢNH BÁO "tính lưu lượng cho từng đoạn" | QCVN 06 D.4 a | D:103 | `hl_doan_max` | `CotApHk.KiemHanhLang` |
| K8 | Vận tốc mọi đoạn ống | V ≤ ô Vận tốc lớn nhất trong ống | CẢNH BÁO, nêu đoạn lớn nhất | quy ước, CHƯA CÓ NGUYÊN VĂN | — | — | `CotApHk.Tinh` |
| K9 | Vận tốc qua miệng rõ cỡ | V ≤ ô Vận tốc lớn nhất qua miệng | CẢNH BÁO "tăng cỡ hoặc số miệng" | quy ước, CHƯA CÓ NGUYÊN VĂN | — | — | `CotApHk.Tinh` |
| K10 | Dáng ống | rộng / cao ≤ 4 | CẢNH BÁO "tăng cao ống hoặc chia hai hệ" | quy ước | — | — | `CotApHk.Tinh` |
| K11 | Cỡ ống về phía quạt | không nhỏ lại | CẢNH BÁO (chỉ khi sửa tay) | quy ước | — | — | `CotApHk.Tinh` |
| K12 | Số ống vào thẳng quạt | một ống | CẢNH BÁO "chưa kể tổn thất hộp góp" | — (không có bảng hệ số cho hộp góp) | — | — | `CotApHk.Tinh` |
| K13 | Cột áp quạt | H chọn ≥ H cần | KHÔNG ĐẠT; ô trống ⇒ THÔNG TIN "chưa chọn quạt" kèm gợi ý bội 50 Pa | bảng mẫu cột áp quạt | — | — | `CotApHk.Tinh` |
| K14 | Vùng của hệ đang mở | vùng quét cho đúng tên hệ | CẢNH BÁO "bấm Quét mặt bằng" | quy ước | — | — | `PhienHutKhoi.Tinh` |

Phép không áp dụng thì không ghi. Số tạm tính (*) không đổi mức, chỉ kèm vào câu kết luận.

### 13.2 Lỗi chặn (`KqHk.Loi`: không ra số phía sau, không vẽ bảng, không ghi Excel)
Chưa có vùng và chưa gõ Q; ô ngoài miền hoặc thiếu (hành lang thiếu Rộng cánh cửa lớn nhất); vùng chưa có miệng hút. Lỗi của tuyến (`TuyenHk.Loi`): vòng kín, miệng hoặc quạt cách tim ống quá 1,0 m,
miệng chưa thông về quạt, miệng không thuộc vùng nào (cách ranh quá 0,5 m; hệ chỉ có một vùng thì quá 5 m): khoanh đỏ trên bản vẽ, không tính cột áp.

### 13.3 Phép tính ↔ điều khoản
| Phép tính | Công thức | Văn bản, điều | File nguyên văn:dòng | Hàm mã | Hằng số JSON |
|---|---|---|---|---|---|
| Số bể khói | n = ⌈A/1600⌉ | TCVN 5687:2024 H.2 | H:63 | `LuuLuongHk.Tinh` | `be_khoi_max` |
| Chu vi đám cháy | 4 ≤ Pf = 0,38·√A ≤ 12; sprinkler 12 | H.2, công thức H.4 | H:70, 72 | `LuuLuongHk.Tinh` | `pf_he_so`, `pf_min`, `pf_max`, `pf_sprinkler` |
| Khối lượng khói, phòng | G = 678,8·Pf·Y^1,5·Ks | H.2, công thức H.3 | H:179, 180, 181 | `LuuLuongHk.Tinh` | `phong_he_so`, `y_mac_dinh`, `ks_quat` |
| Khối lượng khói, hành lang | G = 3420·B·n·H^1,5; 4300·B·n·H^1,5·Kd | H.1, công thức H.1, H.2, Bảng H.1 | H:25, 178, 32, 33, 37, 51, 52 | `LuuLuongHk.Tinh` | `hl_nha_o`, `hl_cong_cong`, `hl_h_min`, `hl_h_max`, `hl_kd_it`, bảng `H1` |
| Đổi ra m³/h | L = n·G·9,81/γ | H.3 | H:102, 103, 104 | `LuuLuongHk.Tinh` | `gamma_long_khi`, `gamma_ran`, `gamma_soi`, `gamma_hanh_lang` |
| Nhiều vùng chung quạt | cộng, hoặc lớn nhất khi có màn, van | QCVN 06 D.7 (cách hiểu) | D:115, 117 | `LuuLuongHk.Tinh` | — |
| Số miệng hành lang | dài / 45; gấp khúc dài / 30; vòng khép kín dài / 20; đoạn ≤ 60 m | QCVN 06 D.4 a, D.6 | D:103, 111 | `DungTuyenHk.DaiHanhLang`, `DeXuatHk.Tao` | `hl_mieng_thang`, `hl_mieng_gap`, `hl_mieng_vong`, `hl_doan_max` |
| Ma sát, phụ kiện, tổng cột áp | như bảng mẫu; Co tra ASHRAE | bảng mẫu cột áp quạt; ASHRAE (tài liệu kỹ thuật) | `13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/README.md` | `CotApHk.Cong`, `BangCoHk` | `hut_khoi_he_so.json` |
| Giới hạn chịu lửa ống (chỉ in nhãn) | EI 30 / 45 / 60 / 120 | QCVN 06 D.9 b | D:139 | `TrinhBayHk` | — |

---

## 14 — Tăng áp, bù khí (`14_TANG_AP_BU_KHI/`, tri thức `01_TRI_THUC_TINH/14_TANG_AP_BU_KHI.md`, dữ liệu `03_DU_LIEU_TINH/tang_ap.json`)
Viết tắt file: **D** = `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md` · **C2** = `00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md` của dự án con. Hàm mã ở `14_TANG_AP_BU_KHI/cad/TinhTa.cs` trừ khi ghi khác. Cột "Ngưỡng JSON" = khoá `hang_so.*` mã phải đọc.
Phụ lục D cho mục tiêu (áp dư, vận tốc, khoảng cách), KHÔNG cho công thức lưu lượng. Công thức lấy theo EN 12101-6:2005 (tham khảo, đã được EN 12101-13:2022 thay thế) và bảng tính của hồ sơ mẫu người dùng gửi: thuyết minh nói rõ mức này.

### 14.1 Phép kiểm
| Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Ngưỡng JSON | Hàm mã |
|---|---|---|---|---|---|---|---|
| T1 | Lưu lượng quạt | Q đang dùng ≥ Q tính | KHÔNG ĐẠT | QCVN 06 D.11; bù khí D.14.5 | D:207, 267 | — | `Quat` |
| T2 | Áp dư tính toán khi cửa đóng: khoang đệm; buồng thang, giếng thang chỉ ở cách A | 20 ≤ ΔP ≤ 50 Pa | KHÔNG ĐẠT | QCVN 06 D.11, D.12 a | D:207, 223 | `dp_min`, `dp_max` | `VanXa` |
| T3 | Áp dư khi cửa mở (buồng thang, giếng thang) | P ≥ 20 Pa; quạt lớn hơn mức cần thì thêm dòng cận trên P ≤ 50 Pa | CẢNH BÁO: chọn cách A (giữ vận tốc, không giữ áp), hoặc gõ quạt nhỏ hơn mức cần; mặc định cách B giữ đủ | QCVN 06 D.11 a, b; cận trên D.12 a | D:209, 213, 223 | `dp_min`, `dp_max` | `VanXa` |
| T4 | Vận tốc qua cửa mở (khoang đệm thuộc diện) | v ≥ 1,3 m/s | KHÔNG ĐẠT; không có cửa đi trong bảng ⇒ CẢNH BÁO | QCVN 06 D.11, đoạn sau điểm c | D:217 | `v_dem` | `KhoangDem`, `VanXa` |
| T5 | Áp dư khi mọi cửa đóng, van xả đã gõ mở hết | 20 ≤ P ≤ 50 Pa, xét cả tầng rò nhiều nhất và ít nhất | KHÔNG ĐẠT; chưa chọn van ⇒ THÔNG TIN "Av ≥ …" | QCVN 06 D.11, D.12 a, d | D:207, 223, 229 | `dp_min`, `dp_max` | `VanXa` |
| T6 | Áp dư trên cửa thoát nạn khi hút khói chạy đồng thời | ≤ 50 Pa | THÔNG TIN, kỹ sư kiểm (máy chưa tính độ âm của hành lang) | QCVN 06 D.12 d | D:229 | `dp_max` | `VanXa` |
| T7 | Lực mở cửa vào vùng tăng áp | F ≤ 100 N | CẢNH BÁO; chưa gõ lực tay co ⇒ THÔNG TIN phần còn lại | QCVN 06 D.1.6 (định tính); 100 N theo EN 12101-6 | D:35; C2:195 | `luc_max` | `LucMo` |
| T8 | Áp dư các tầng khi xét nhiệt độ: lúc cửa mở (cân bằng lưu lượng từng tầng, mọi trường hợp mở cửa của D.11); theo áp dư tính toán (cách A); theo áp giữa trục lúc mọi cửa đóng | cửa mở: ≥ 20 Pa ở tầng thấp nhất; cửa đóng: 20 tới 50 Pa ở mọi tầng | CẢNH BÁO | QCVN 06 D.11 a, b; D.12 a | D:209, 213, 223 | `dp_min`, `dp_max` | `NhietDo` |
| T9 | Cửa ra ngoài trời của buồng thang; cửa mở, chỉ khi chọn cách A | có trong bảng cửa; có cửa mở, cửa ra ngoài trời không gõ 0 | CẢNH BÁO: chưa tính trường hợp 2, hoặc thiếu phần khí qua cửa mở | QCVN 06 D.11 b, ý 2 | D:213 | — | `BuongThang`, `DatMo` |
| T10 | Vận tốc qua lỗ bù tự nhiên | v ≤ 6 m/s, chỉ lỗ có người thoát qua | KHÔNG ĐẠT; chưa gõ diện tích, hoặc người không thoát qua ⇒ THÔNG TIN | QCVN 06 D.14.5 a | D:269 | `v_bu` | `BuKhi` |
| T11 | Mép trên lỗ, miệng bù | nằm dưới lớp khói | miệng thổi: KHÔNG ĐẠT; lỗ tự nhiên: CẢNH BÁO, chỉ kể phần nằm dưới; chưa gõ ⇒ THÔNG TIN | QCVN 06 D.10 i, D.14.5 a | D:167, 269 | — | `ViTri` |
| T12 | Miệng bù cách miệng hút khói | ≥ 1,5 m theo phương đứng | KHÔNG ĐẠT; chưa gõ ⇒ THÔNG TIN | QCVN 06 D.13 f | D:251 | `cach_dung` | `ViTri` |
| T13 | Cửa lấy gió cách cửa xả khói | ≥ 5 m | KHÔNG ĐẠT; chưa gõ ⇒ THÔNG TIN | QCVN 06 D.13 c | D:241 | `cach_xa` | `ViTri` |
| T14 | Giới hạn chịu lửa ống, kênh cấp khí; độ kín cấp B | chỉ nêu yêu cầu | THÔNG TIN, kỹ sư kiểm | QCVN 06 D.13 b | D:237, 239 | `ei_ong_ngoai`, `ei_ong_ccc`, `ei_ong_n`, `ei_ong_trong` | `ViTri`, `EiOng` |
| T15 | Van ngăn cháy thường đóng trên nhánh | chỉ nêu yêu cầu | THÔNG TIN, kỹ sư kiểm; hệ một khoang đệm không cần van | QCVN 06 D.13 d, e | D:243, 249 | `ei_van_ccc`, `ei_van_n`, `ei_van_khac` | `ViTri` |
| T16 | Cột áp quạt | H chọn ≥ H cần | KHÔNG ĐẠT; ô trống ⇒ THÔNG TIN kèm gợi ý | bảng mẫu cột áp quạt (phép tính 13) | — | — | `OngTa.Ghi` |
| T17 | Vận tốc trong trục đứng, qua miệng cấp | V ≤ ô nhập; cỡ do máy tự chọn theo chính ô đó ⇒ THÔNG TIN, không tính là đạt | CẢNH BÁO | quy ước, CHƯA CÓ NGUYÊN VĂN | — | — | `OngTa.Ghi` |
| T18 | Số tầng; số tầng cấp cùng lúc; số tầng trục đi qua | khớp bảng cửa; tầng có buồng thì có cửa trong bảng; tên mặt bằng đọc được hết, hoặc cột Tầng đã sửa tay; không lớn hơn số tầng phục vụ; quạt trên mái thì biết đủ tầng từ hệ lên mái | CẢNH BÁO, nêu tên tầng thiếu cửa, tên mặt bằng đọc chưa hết | QCVN 06 D.11 (rò qua cửa mọi tầng) | D:213 | — | `DatTang`, `OngTa.Ghi` |
| T19 | Bù khí: lưu lượng khói khớp phép tính 13 | đúng số đang có của hệ hút khói đã lấy | CẢNH BÁO: hệ hút khói đã đổi hoặc không còn | QCVN 06 D.14.5 | D:267 | — | `BuKhi`, `PhienTangAp.DongBo13` |

Loại cửa quyết định cửa nào được coi là mở: chỉ cửa vào và cửa ra ngoài trời. Cửa thang máy và cửa phòng phụ (WC; kho, phòng kỹ thuật dưới 30 m², quy ước) luôn đóng, chỉ tính rò. Phòng không có tên trên bản vẽ KHÔNG phải phòng phụ.

### 14.2 Lỗi chặn (`KqTa.Loi`: hệ đó không ra số, không vẽ bảng)
Chưa có hệ hoặc chưa có cửa; buồng thang chưa có cửa vào từ các tầng; ô bắt buộc để trống, sai đơn vị, ngoài miền; loại cửa, chiều mở không có trong danh sách; số cửa mở lớn hơn số cửa;
rộng cánh lớn ngoài khoảng từ nửa tới cả bề rộng cửa; tay nắm cách mép không nhỏ hơn bề rộng cánh; tầng cháy, tầng dừng chính không có trong cột Tầng; hai hệ cùng tên.

### 14.3 Phép tính ↔ điều khoản
| Phép tính | Công thức | Văn bản, điều | File nguyên văn:dòng | Hàm mã | Hằng số JSON |
|---|---|---|---|---|---|
| Khe hở cửa đóng | Ae = Ae0·(chu vi khe / chu vi chuẩn); nối tiếp (1/A1² + 1/A2²)^(−1/2) | EN 12101-6:2005 Bảng A.3, A.1, A.3 | C2:171 | `Khe`, `CongThucTa.ChuVi`, `CongThucTa.NoiTiep` | `khe_vao`, `khe_ra`, `khe_doi`, `khe_tm` |
| Lưu lượng cách A | thang, giếng: Σ n·v·S + Σ n·1,5·Ae·0,83·√ΔP; khoang đệm: Σ n·0,827·Ae·√ΔP | bảng tính hồ sơ mẫu | C2:168, 170 | `CachA` | `c_khe`, `he_so_dong` |
| Lưu lượng cách B, buồng thang và giếng thang | 0,83·(S mở + ΣAe đóng)·√20, lấy lớn hơn của hai trường hợp | QCVN 06 D.11 a, b (cách hiểu) | D:209, 213 | `CachB`, `BuongThang`, `GiengThang` | `dp_min`, `c_khe` |
| Lưu lượng cách B, khoang đệm | 0,83·ΣAe·√ΔP khi cửa đóng; chỗ D.11 đòi thì lấy số lớn hơn với dòng dưới | QCVN 06 D.11 c | D:215 | `KhoangDem` | `c_khe` |
| Khoang đệm có cửa mở | 1,3·S mở + 0,83·ΣAe còn lại·√20 | QCVN 06 D.11, đoạn sau điểm c | D:217 | `KhoangDem` | `v_dem` |
| Cửa hai cánh | cánh lớn đủ rộng thì S một cánh, không thì cả hai | QCVN 06 D.12 b | D:225 | `DocCua` | — |
| Lưu lượng quạt | Q·(1 + dự phòng + rò ống)·3.600 | bảng tính hồ sơ mẫu | C2:170 | `Quat` | `ro_ong` |
| Van xả áp | Av = (Q − 0,83·ΣAe·√50)/(0,83·√50) | suy từ công thức khe; áp giới hạn D.12 a | D:223 | `CongThucTa.VanXa` | `c_khe`, `dp_max` |
| Lực mở cửa | F = Fdc + ΔP·D·W/[2·(W − d)] | suy từ EN 12101-6:2005 công thức A.26 | C2:195 | `CongThucTa.LucMo` | `luc_max` |
| Chênh áp do nhiệt độ | Δp = (ρn − ρt)·g mỗi mét cao, ρ = 353/(273 + t) | vật lý; giới hạn D.12 a | D:223 | `NhietDo` | — |
| Bù khí | La = tỉ lệ·Lk·ρk/ρa; lỗ tự nhiên A ≥ La/(3.600·6) | QCVN 06 D.1.6, D.14.5 a, b; tỉ lệ 100 % là quy ước | D:35, 269, 273 | `BuKhi` | `v_bu` |
| Trục, ma sát, phụ kiện, cột áp | như phép tính 13, cộng 50 Pa áp dư (bù khí không cộng) | bảng mẫu cột áp quạt | `13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/README.md` | `OngTa.Tinh`, `CotApHk.Cong`, `BangCoHk` | `hut_khoi_he_so.json` |

## 15 — Thông gió tự nhiên (`15_THONG_GIO_TU_NHIEN/`, tri thức `01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md`, dữ liệu `03_DU_LIEU_TINH/thong_gio.json`)
Viết tắt file: **H** = `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` · **D** = `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md` · **C2** = `07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md`.
Hàm mã ở `15_THONG_GIO_TU_NHIEN/cad/PhienThongGio.cs`: cách A `TinhApSuat`, cách B `TinhNfpa`; công thức ở `TinhThongGio.cs`. Cột "Ngưỡng JSON" = khoá `hang_so.*` mã phải đọc.
Khoá `nf_*` đã đối chiếu bản tiếng Việt NFPA 204-2021 người dùng giao; **N** = file PDF đó (không để trong repo), số sau dấu hai chấm là trang PDF. Quy ước, chưa có nguồn: `k_hh`.

### 15.1 Phép kiểm
| Mã kiểm | Dòng | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Ngưỡng JSON |
|---|---|---|---|---|---|---|---|
| T1 | A 8 | Diện tích cửa thoát khói | A2 ≥ 2,5 % F | KHÔNG ĐẠT | QCVN 06 D.2 CHÚ THÍCH 4 | D:83 | `a2_ty_le` |
| T2 | A 8 | Mép dưới cửa thoát khói | z2 − cao/2 ≥ 2,2 m | KHÔNG ĐẠT | QCVN 06 D.2 CHÚ THÍCH 4 | D:83 | `cua_thoat_thap` |
| T3 | A 13 | Cao độ mặt phẳng cân bằng | z0 ≥ 2 m | KHÔNG ĐẠT | điều kiện của bảng Excel người dùng giao (trên z0 khói bị đẩy ra qua khe cửa) | — | `z_min` |
| T4 | A 12, 14 | Dòng một chiều qua hai cửa | mép trên cửa bù khí ≤ z0 ≤ mép dưới cửa thoát khói | CẢNH BÁO | ASHRAE 2021 chương 16, công thức (38) | JSON `cd` | — |
| T5 | A 18 | Phép kiểm của lõi phép tính 13 | mục 13.1, K2, K4, K6 (K1 là T17) | như 13.1 | TCVN 5687:2024 H.1, H.2; QCVN 06 D.1.2, D.4 b | mục 13.1 | `hut_khoi.json` |
| T6 | A 18 | Nhiệt độ khói khi tính Q2yc theo phụ lục H | phòng: T1 ≤ 300 / 450 / 600 °C theo vật cháy; hành lang, sảnh: T1 ≤ 300 °C | CẢNH BÁO | TCVN 5687:2024 H.3 | H:102, 103, 104 | `t1_soi`, `t1_ran`, `t1_long_khi` |
| T7 | A 19, B 20 | Vận tốc trung bình qua cửa bù khí | A: Cd·V1 = Q1tt/A1, B: mp/(ρ0·Ai), ≤ 6 m/s; không có người thoát nạn qua cửa thì không xét | KHÔNG ĐẠT | QCVN 06 D.14.5 a | D:269 | `v_max` |
| T8 | A 21 | Lưu lượng bù khí | Q1tt ≥ Q1yc = 0,85·Q2yc·ρ1/ρ0 | KHÔNG ĐẠT | TCVN 5687:2024 G.7.1 (không gian thể tích lớn) | C2:127 | `bu_ty_le` |
| T9 | A 22 | Lưu lượng thoát khói | Q2tt ≥ Q2yc | KHÔNG ĐẠT | TCVN 5687:2024 phụ lục H | H:178, 179 | — |
| T10 | B 8 | Đáy lớp khói | zs ≥ 2 m | KHÔNG ĐẠT | QCVN 06 D.1.2, D.8 | D:21, 129 | `z_min` |
| T11 | B 18 | Chênh nhiệt độ | ΔT ≥ 110 K | CẢNH BÁO | NFPA 204 A.10.1.1, A.4.4.3 | N:58, 47 | `nf_dt` |
| T12 | B 22 | Cửa bù khí đủ lớn | x < 1 | KHÔNG ĐẠT "tăng cửa thoát khói cũng không đủ" | NFPA 204 9.2.4.1, 9.2.5.3 | N:31, 33 | — |
| T13 | B 24 | Diện tích cửa thoát khói | n·rộng·dài ≥ Av cần; n: số cửa trong khu vực đang tính | KHÔNG ĐẠT | NFPA 204 9.2.5.1, 9.2.5.3 | N:32, 33 | — |
| T14 | B 27 | Khoảng cách hai cửa thoát khói | S ≤ 4Hv; chỉ một cửa thì không xét | KHÔNG ĐẠT | NFPA 204 5.4.2 | N:21, 22 | `nf_s` |
| T15 | B 28 | Từ điểm tường xa nhất tới tâm cửa thoát gần nhất | r ≤ 2,8Hv | KHÔNG ĐẠT | NFPA 204 5.4.3 | N:21 | `nf_r` |
| T16 | A 23 | Lưu lượng thoát khói khi đáy lớp khói ở Y (hành lang, sảnh: 2 m) | Q2k ≥ Q2yc | KHÔNG ĐẠT, nêu A2 cần; hoặc "cửa thoát phải cao hơn đáy khói", "cửa bù khí phải nằm dưới đáy khói", "phải tăng cửa bù khí hoặc khoảng cách H" | QCVN 06 D.8, D.14.5 a; TCVN 5687:2024 phụ lục H | D:129, 269; H:178, 179 | `z_min` |
| T18 | B 5 | Nhiệt lượng đám cháy | Q ≤ Qmax = 12.000·zs^2,5 | KHÔNG ĐẠT "NFPA 204 không áp dụng" | NFPA 204 1.3.5 | N:11 | `nf_q_max` |
| T19 | B 17 | Nhiệt độ lớp khói | T ≤ 600 °C | KHÔNG ĐẠT "NFPA 204 không áp dụng" | NFPA 204 1.3.4, A.1.3.4 | N:11, 45 | `nf_t_max` |
| T20 | B 24 | Diện tích một cửa thoát khói | rộng·dài ≤ 2d²; khi đó 5.4.1.2 tự thoả | KHÔNG ĐẠT | NFPA 204 5.4.1.1, 5.4.1.2 | N:21 | `nf_av_max` |
| T17 | A 18 | Đáy lớp khói Y (gõ số, phòng) | Y ≥ 2 m | KHÔNG ĐẠT | QCVN 06 D.1.2, D.8 | D:21, 129 | `z_min` |

So bằng số chưa làm tròn. Không đạt mà hai số in ra trùng nhau thì in thêm số lẻ.

### 15.2 Lỗi chặn (`KqTg.Loi`: tờ tính vẫn đủ dòng, ô tính in "–", không vẽ bảng, không ghi thuyết minh)
Ô không phải MỘT số (`SoVn.DocO`), ngoài miền, thiếu Rộng cánh cửa lớn nhất khi tính hành lang; chuỗi cửa không đọc được (`DocCua`); T1 ≤ T0; mép dưới cửa bù khí dưới sàn; Af > F; Ws < √Af; zs ≥ H; hv ≥ H − zs.
Ô mặc định là số mẫu của Excel (danh sách `MAU`) KHÔNG chặn: ghi "số mẫu, sửa theo công trình", đếm ở dòng KẾT LUẬN, kể tên ở đầu thuyết minh.

### 15.3 Phép tính ↔ điều khoản
| Phép tính | Công thức | Văn bản, điều | File nguyên văn:dòng | Hàm mã | Hằng số JSON |
|---|---|---|---|---|---|
| Khối lượng riêng | ρ = P/(R·T), T = °C + 273 | vật lý, số của bảng Excel | — | `TinhThongGio.Rho` | `p`, `r`, `do_k` |
| Mặt phẳng cân bằng, áp suất, vận tốc | H1 = H/(1 + (ρ0/ρ1)·(A1/A2)²); P = Δρ·g·h; V = √(2P/ρ) | ASHRAE 2021 chương 16, công thức (24) | trang PDF 427 | `TinhThongGio.ApSuat` | `g` |
| Lưu lượng qua cửa | Q = Cd·A·V | ASHRAE 2021 chương 16, công thức (38) | trang PDF 434 | `TinhThongGio.ApSuat` | `cd`, `k_hh` |
| Lưu lượng khi đáy lớp khói ở Y | Q2k = Cd·A2·√(2(ρ0 − ρ1)·g·H2k/ρ1), H2k = (z2 − Y)·r/(1 + r), r = (ρ0/ρ1)·(A1k/A2)²; A1k: phần A1 dưới Y | như hai dòng trên; QCVN 06 D.8, D.14.5 a | trang PDF 427, 434; D:129, 269 | `TinhApSuat` → `TinhThongGio.ApSuat` | `z_min` |
| A2 cần | A2 = m·A1k·√(ρ0/(Cd²·A1k²·2ρ0ρ1(ρ0 − ρ1)g(z2 − Y) − m²ρ1)) | suy từ ba dòng trên | — | `TinhThongGio.A2Can` | — |
| T0, T1 mặc định | trạm Đồng Phú tháng 3; theo vật cháy | QCVN 02:2022/BXD Bảng A.5; TCVN 5687:2024 H.3 | trang PDF 131; H:102, 103, 104 | `TaoApSuat`, `Sua` | `t0`, `t1_soi`, `t1_ran`, `t1_long_khi` |
| Lưu lượng khói yêu cầu | lõi 13 (Ks = 1); phòng có sprinkler nhân Ks = 1,2 vì hút tự nhiên | TCVN 5687:2024 H.1, H.2 | H:178, 179, 181 | `KhoiYeuCau` → `LuuLuongHk.Tinh` | `ks_tu_nhien` |
| Cột khói, lớp khói, cửa mái | mục 4B của file tri thức; d đo tới tâm cửa thoát | NFPA 204-2021 5.4.2, 9.2.3, 9.2.4, 9.2.5.3 | N:22, 30 tới 33 | `TinhThongGio.Nfpa204` | `nf_*` |
| Khói của đám cháy dài, hẹp (có gõ Ws) | mp nhân kdh = (4·Ws/zs)^(2/3) khi zs < 4·Ws; còn lại kdh = 1 | NFPA 204-2021 9.2.3.4, 9.2.3.5 | N:30 | `TinhThongGio.Nfpa204` | `nf_ws` |
| Lối đi để lửa không lan (chỉ ghi chú trong thuyết minh) | Wmin = 0,042·√Q | NFPA 204-2021 8.2.3 | N:26 | `TinhNfpa` | `nf_lan` |

---

## 16 — Ắc quy báo cháy (`16_AC_QUY_BAO_CHAY/`, tri thức `01_TRI_THUC_TINH/16_AC_QUY_BAO_CHAY.md`, dữ liệu `03_DU_LIEU_TINH/ac_quy_7568_14.json`)
Viết tắt file: **B** = `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md`. Hàm mã ở `16_AC_QUY_BAO_CHAY/cad/PhienAcQuy.cs` trừ khi ghi khác. Cột "Ngưỡng JSON" = khoá `hang_so.*` mã phải đọc.
Mục 5.13 là phần BẮT BUỘC; Phụ lục C ghi "(tham khảo)": thuyết minh nói rõ hai mức này.

### 16.1 Phép kiểm
| Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Ngưỡng JSON |
|---|---|---|---|---|---|---|
| A1 | Thời gian thường trực | TQ ≥ 24 h | KHÔNG ĐẠT | TCVN 7568-14:2025 5.13 | B:593 | `tq_h` |
| A2 | Thời gian báo cháy | TA ≥ 0,5 h | KHÔNG ĐẠT | TCVN 7568-14:2025 5.13 | B:593 | `ta_h` |
| A3 | Dung lượng ắc quy đã chọn | C_chọn ≥ C20 (đã làm tròn lên 0,01 Ah) | KHÔNG ĐẠT; chưa nhập ⇒ CẢNH BÁO "chọn ≥ …" | Phụ lục C, C.1.1 d, công thức C.1 | B:661 | — |
| A4 | Dòng nạp của tủ | I_nạp ≥ IC (đã làm tròn lên 0,001 A) | KHÔNG ĐẠT; chưa nhập ⇒ THÔNG TIN "cần ≥ …" | Phụ lục C, C.2.1, C.2.3 | B:667, 671 | — |
| A5 | Dòng ra bộ nguồn chính (tĩnh + nạp ắc quy) | I_nguồn ≥ IPSE (đã làm tròn lên 0,001 A) | KHÔNG ĐẠT; chưa nhập ⇒ THÔNG TIN "cần ≥ …" | Phụ lục C, C.3 | B:673 | — |
| A6 | Hệ số giảm dung lượng | Fc ≥ 2 | CẢNH BÁO "phải có số liệu của hãng ắc quy" | Phụ lục C, C.1.1 c + CHÚ THÍCH | B:657, 659 | `fc` |
| A7 | Phụ tải toàn tải | mọi thiết bị cùng báo động (n_b = n) | CẢNH BÁO "ghi rõ lý do vào hồ sơ" | Phụ lục C, C.1.1 b | B:655 | — |
| A8 | Đơn vị dòng điện | Ia ≥ Iq (đổi cùng ra mA), tủ cũng vậy; dòng khác 0 không nhỏ bất thường (Iq 1 µA; Ia 0,1 mA, không có Iq thì 1 mA; tủ 1 mA) | CẢNH BÁO "kiểm lại đơn vị" | — (bắt gõ nhầm, ngưỡng của plugin) | — | — |
| A9 | Số tủ trong vùng quét | một tủ `BC_TT` | CẢNH BÁO "quét lại vùng của từng tủ" | — (mỗi tủ một ắc quy) | — | — |
| A10 | Thiết bị nối vào tủ | có ít nhất một loại, số lượng > 0 | CẢNH BÁO "mới tính dòng của riêng tủ" | — (bắt quên quét) | — | — |
| A11 | Dòng ra bộ nguồn chính (khi báo cháy) | I_nguồn ≥ IA (đã làm tròn lên 0,001 A) | CẢNH BÁO "phần thiếu lấy từ ắc quy, kiểm catalogue tủ"; chưa nhập ⇒ không xét | TCVN 7568-14:2025 5.13 "hai nguồn điện độc lập" (C.3 chỉ xét điều kiện tĩnh) | B:593, 673 | — |

### 16.2 Lỗi chặn (`KqAcQuy.Loi`: không ra số, không vẽ bảng, không ghi thuyết minh)
Thiếu dòng của tủ (`AQ_IQ_TU`, `AQ_IA_TU`) hoặc Iq, Ia của một loại thiết bị; ô không phải MỘT số (`SoVn.DocO`), sai đơn vị của ô, vượt miền nhập; số lượng không nguyên; số báo động lớn hơn số lượng.
Dòng điện KHÔNG có trị số mặc định: TCVN không cho, plugin không đoán.
Số liệu đang giữ quét từ bản vẽ khác: trang vẫn hiện số kèm dòng "SỐ LIỆU CỦA BẢN VẼ KHÁC", chặn Vẽ bảng và Thuyết minh (nút và lệnh).

### 16.3 Phép tính ↔ điều khoản
| Phép tính | Công thức | Văn bản, điều | File nguyên văn:dòng | Hàm mã | Hằng số JSON |
|---|---|---|---|---|---|
| Dòng tĩnh tổng | IQ = IQWS + IQANC; IQWS = I_tủ,q + Σ n·Iq/1000 | Phụ lục C, C.1.1 a; C.3, công thức C.4 | B:653, 673 | `Tinh` | — |
| Dòng báo cháy tổng | IA = I_tủ,a + I_ANC,a + Σ [n_b·Ia + (n − n_b)·Iq/1000] | Phụ lục C, C.1.1 b | B:655 | `Tinh` | — |
| Dung lượng ắc quy | C20 = 1,25·[(IQ·TQ) + Fc·(IA·TA)] | Phụ lục C, công thức C.1 | B:661 | `TinhAcQuy.C20` | `hs` |
| Dòng nạp nhỏ nhất | IC = 1,25·[(IQ·5) + (IA·0,5)]/24 (không có Fc) | Phụ lục C, công thức C.2 | B:667, 671 | `TinhAcQuy.DongNap` | `hs_nap`, `tq_nap_h`, `ta_nap_h`, `t_nap_h` |
| Dòng nguồn chính | IPSE = IQ + IC | Phụ lục C, công thức C.3 | B:673 | `Tinh` | — |
| Bảng nguồn của sơ đồ nguyên lý (`so_do`) | cùng C20 và IC (`ta_nap` 0,5 h, không theo `ta`) | như trên | B:661, 667, 671 | `09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs` gọi `TinhAcQuy` | — |

Phần không báo động (n − n_b) vẫn ăn dòng tĩnh là suy từ mạch điện, KHÔNG phải câu chữ của tiêu chuẩn; chỉ có tác dụng khi người dùng nhập n_b < n (luôn kèm cảnh báo A7).

---

## 17 — Độ rọi đèn sự cố, biển exit (`17_DO_ROI_SU_CO/`, tri thức `01_TRI_THUC_TINH/17_DO_ROI_SU_CO.md`, dữ liệu `03_DU_LIEU_TINH/do_roi.json`)
Viết tắt file: **E** = `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md` (TCVN 13456:2022). Hàm mã ở `17_DO_ROI_SU_CO/cad/PhienDoRoi.cs` trừ khi ghi khác. Cột "Ngưỡng JSON" = khoá `hang_so.*` mã phải đọc.
Dòng E:229 trở đi là TÓM Ý từ bản chép trên mạng, chưa đối chiếu bản chính thức: phép kiểm dựa vào đó phải in kèm câu này. Có bản chính thức thì soát góc 60° tới 90° trước, vì đó là chỗ duy nhất nhẹ hơn cách xét mọi góc.

### 17.1 Phép kiểm
| Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Điều của TCVN 13456 | File nguyên văn:dòng | Ngưỡng JSON | Hàm mã |
|---|---|---|---|---|---|---|---|
| S1 | Có đèn sự cố | phòng phải có đèn (5.1.1 a tới h) có ít nhất một đèn | KHÔNG ĐẠT; không đọc được lối ra của phòng ⇒ CẢNH BÁO | 5.1.1 | E:30, 35 | `xa_loi_ra` | `PhanLoaiPhong.Xet`, `TinhPhong` |
| S2 | Đường thoát nạn: trung bình dọc tim | ≥ 1 lux; đường rộng hơn 2 m chia dải thì dải nào cũng phải đạt | KHÔNG ĐẠT | 5.1.2; chia dải: chú thích, theo bản chép | E:45, 230 | `e_tim`, `rong_max` | `TinhPhong`, `SoDai` |
| S3 | Đường thoát nạn: dải giữa rộng bằng nửa đường | mọi điểm ≥ 0,5 lux | KHÔNG ĐẠT | 5.1.2 | E:45, 231 | `ty_le_dai`, `ty_le_e_dai` | `TinhPhong` |
| S4 | Phần sàn nối liền đường mà ngoài mọi nhánh của tim (sảnh bên, đoạn rẽ ngắn) | cách ranh từ 0,5 m, mọi điểm ≥ 0,5 lux | KHÔNG ĐẠT, tính chung với S3 | 5.1.3 | E:53, 232 | `e_trong`, `vien_bo` | `LapBai`, `TimDuong.TrongNhanh` |
| S5 | Khoảng trống: mọi điểm vùng lõi | nhỏ nhất ≥ 0,5 lux (trung bình chỉ in) | KHÔNG ĐẠT; phòng hẹp không còn vùng lõi, đường không dựng được tim ⇒ CẢNH BÁO | 5.1.3; hình A.3 theo bản chép | E:53, 232 | `e_trong`, `vien_bo` | `TinhPhong` |
| S6 | Lớn nhất / nhỏ nhất | ≤ 40 | KHÔNG ĐẠT; cùng ngoại lệ như S5 | 5.1.4 | E:61 | `ty_so_max` | `TinhPhong` |
| S7 | Sàn chỗ đặt phương tiện PCCC, tủ báo cháy, nút ấn (ngoài đường thoát nạn, khoảng trống) | ≥ 5 lux | KHÔNG ĐẠT | 5.1.6 | E:91 | `e_phuong_tien` | `TinhPhong` |
| S8 | Lóa, sàn ngang | cường độ lớn nhất trong góc 60° tới 90° ≤ Bảng 1 theo cao lắp | KHÔNG ĐẠT; bảng cường độ dừng trước 90° ⇒ CẢNH BÁO | 5.1.5, Bảng 1; góc theo bản chép | E:67, 233, 234 | `bang_1`, `loa_goc_tu` | `GioiHanLoa`, `VietDen` |
| S9 | Lóa, cầu thang bộ và đường dốc | cường độ lớn nhất ở mọi góc ≤ Bảng 1 | KHÔNG ĐẠT | 5.1.5, Bảng 1; góc theo bản chép | E:67, 233 | `bang_1` | `GioiHanLoa`, `VietDen` |
| S10 | Thời gian sáng khi mất điện | ≥ 120 min | KHÔNG ĐẠT; chưa nhập, hoặc mới có pin của mẫu đèn mà bản vẽ có biển ⇒ CẢNH BÁO | 4.5 | E:16 | `pin_min` | `Tinh` |
| S11 | Biển trên đường thoát nạn | có ít nhất một biển | KHÔNG ĐẠT | 5.2.1 | E:101 | — | `VietBien` |
| S12 | Biển ở phòng có từ 2 lối ra; ở lối vào thang bộ | số biển không ít hơn số lối ra; có biển trong thang hoặc trong 2 m quanh cửa thang (quy ước) | CẢNH BÁO (có trường hợp miễn) | 5.2.1 | E:101, 236 | — | `VietBien`, `BienCanhCua` |
| S13 | Khoảng cách hai biển kề nhau | ≤ 25 m | KHÔNG ĐẠT | 5.2.6 | E:152 | `bien_cach_max` | `VietBien`, `TinhDoRoi.KhoangCachBien` |
| S14 | Chỗ xa nhất của đường thoát nạn tới biển gần nhất | ≤ 25 m theo lối đi | CẢNH BÁO: điều này chỉ nói khoảng cách giữa hai biển | 5.2.6 (cách hiểu) | E:152 | `bien_cach_max` | `VietBien` |
| S15 | Bề cao biển | h ≥ L/Z, Z = 100 chiếu sáng ngoài, 200 chiếu sáng trong | KHÔNG ĐẠT; chưa nhập ⇒ THÔNG TIN | 5.2.7 | E:160, 239 | `z_ngoai`, `z_trong` | `VietBien`, `TinhDoRoi.CaoBien` |
| S16 | Cao độ lắp biển | 2 m tới 2,7 m | thấp hơn: KHÔNG ĐẠT; cao hơn: CẢNH BÁO (được khi lắp trên cửa cao hơn 2,7 m); chưa nhập ⇒ THÔNG TIN | 5.2.8 | E:167 | `bien_cao_min`, `bien_cao_max` | `VietBien` |
| S17 | Tầm nhìn tới biển | mọi chỗ thấy ít nhất một biển | CẢNH BÁO | 5.2.2 | E:121 | — | `VietBien` |
| S18 | Phần chưa tính của lần quét; mẫu đèn hai đầu | không còn chỗ chưa tính, đọc chưa chắc; mô hình một chùm đúng | CẢNH BÁO | — (chặn ĐẠT giả) | — | — | `Tinh`, `MatBangMp.ChuaTinh`, `VietDen` |

Chỉ nhắc: nơi khói có thể tích tụ thì biển thấp hơn trần từ 0,5 m (E:171, khoá `bien_duoi_tran`), không dùng biển chiếu sáng từ bên ngoài (E:240, theo bản chép).

### 17.2 Lỗi chặn (`KqDoRoi.Loi`: không ra số, không vẽ bản đồ, bảng)
Loại đèn đang dùng thiếu quang thông, góc chùm hoặc cường độ (I0, bảng); thiếu cao lắp, hệ số duy trì; ô không đọc được thành một số hoặc ngoài miền.
Quang thông, cường độ, góc chùm, thời gian pin KHÔNG có trị số mặc định: chọn mẫu đèn của hãng hoặc gõ. Hệ số duy trì, bước lưới, cao lắp là quy ước, tiêu chuẩn không cho.

### 17.3 Phép tính ↔ điều khoản
| Phép tính | Công thức | Căn cứ | File nguyên văn:dòng | Hàm mã | Hằng số JSON |
|---|---|---|---|---|---|
| Cường độ theo góc | I(θ) = I0·cosᵐθ, m từ góc chùm; hoặc bảng của hãng | quang học; catalogue | — | `TinhDoRoi.SoMu`, `TuCuongDo`, `TuQuangThong`, `TuBang` | — |
| Độ rọi tại điểm trên sàn | E = MF·Σ I(θ)·cos³θ/h², chỉ ánh sáng thẳng, tường chắn; khối kề bậc thang chưa chắc là bậc thì là tường | định luật nghịch đảo bình phương; MF là quy ước | E:242 | `TinhDoRoi.E`, `E`, `HamDoRoi` | — |
| Phòng nào phải có đèn, loại nào | tên phòng, lý do của bộ nhận vùng, khoảng cách từ điểm xa nhất tới lối ra | 5.1.1 a tới h, f: quá 13 m | E:30, 35, 229 | `PhanLoaiPhong.Xet`, `XaLoiRa` | `xa_loi_ra` |
| Tim đường, dải giữa, vùng lõi | cắt lát vuông góc với hướng tường; bỏ viền 0,5 m | 5.1.2, 5.1.3 | E:45, 53 | `TimDuong.Tim`, `VienLoi` | `rong_max`, `ty_le_dai`, `vien_bo` |
| Đề xuất thêm đèn | thêm dần chỗ bù được nhiều nhất, nhắm dư 10 %, bỏ đèn thừa, rồi dời đèn cho sáng đều (bớt, dời dừng sau 1.000.000 lượt thử, có nhắc); phòng chưa đủ đèn mà lý do bỏ gộp hai loại chỗ thì chờ chọn loại | không phải điều khoản: cách của plugin | — | `DeXuatDen.Tim` | — |

---

## 18 — Mức âm báo cháy, loa (`18_AM_THANH_BAO_CHAY/`, tri thức `01_TRI_THUC_TINH/18_AM_THANH_BAO_CHAY.md`, dữ liệu `03_DU_LIEU_TINH/am_thanh.json`)
Viết tắt file: **B** = `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md` · **Q** = `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn10-2025-den-loa.md`. Hàm mã ở `18_AM_THANH_BAO_CHAY/cad/KiemAmThanh.cs` trừ khi ghi khác. Cột "Ngưỡng JSON" = khoá `hang_so.*` mã phải đọc.
Hai hệ kiểm RIÊNG, không cộng âm của nhau: còi, chuông theo TCVN 7568-14 (mức của thiết bị); loa theo QCVN 10 H.4 (75, 70, 120 dBA là mức TỔNG kể cả ồn nền). Ồn nền từng loại phòng là quy ước, gõ lại được; karaoke, vũ trường, bar không có số mặc định vì không có nguồn.

### 18.1 Phép kiểm
| Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Ngưỡng JSON | Hàm mã |
|---|---|---|---|---|---|---|---|
| L1 | Còi: mức âm ở mọi vị trí | ≥ 65 dBA; khu vực ngủ ≥ 75 dBA | KHÔNG ĐẠT | TCVN 7568-14:2025 5.11.2.1 | B:525, 527 | `coi_min`, `coi_ngu_min` | `Kiem1`, `DuMin` |
| L2 | Còi: vượt ồn nền | ≥ 10 dBA; khu vực ngủ ≥ 15 dBA | KHÔNG ĐẠT | TCVN 7568-14:2025 5.11.2.1 | B:525, 527 | `coi_vuot`, `coi_ngu_vuot` | `Kiem1`, `DuVuot` |
| L3 | Còi: mức lớn nhất | ≤ 105 dBA | KHÔNG ĐẠT | TCVN 7568-14:2025 5.11.2.1 | B:527 | `coi_max` | `Kiem1`, `DuoiTran` |
| L4 | Loa: vượt ồn nền, đo ở 1,5 m | ≥ 15 dBA | KHÔNG ĐẠT | QCVN 10:2025/BCA H.4 | Q:26, 27 | `loa_vuot`, `loa_ngu_vuot`, `h_do` | `Kiem1`, `DuVuot` |
| L5 | Loa: mức tổng trong phòng ngủ | ≥ 70 dBA | KHÔNG ĐẠT | QCVN 10:2025/BCA H.4 | Q:27 | `loa_ngu_min` | `Kiem1`, `DuMin` |
| L6 | Loa: mức tổng lớn nhất | ≤ 120 dBA | KHÔNG ĐẠT | QCVN 10:2025/BCA H.4 | Q:25 | `loa_max` | `Kiem1`, `DuoiTran` |
| L7 | Loa: mức tổng ở cách loa 3 m | ≥ 75 dBA, xét riêng từng loa | KHÔNG ĐẠT | QCVN 10:2025/BCA H.4 | Q:25 | `loa_tong`, `loa_r` | `KiemLoa`, `Du3m` |
| L8 | Loa gắn tường: cao đỉnh loa, cách trần | ≥ 2,3 m; ≥ 0,15 m | KHÔNG ĐẠT | QCVN 10:2025/BCA H.4 | Q:28 | `loa_cao`, `loa_cach_tran` | `KiemLoa`, `DuCao`, `DuCachTran` |
| L9 | Đèn chớp ở phòng ồn trên 95 dBA | có thiết bị báo cháy bằng ánh sáng | KHÔNG ĐẠT | TCVN 7568-14:2025 5.11.3.1.1, 5.11.3.1.2; QCVN 10:2025/BCA H.4 | B:541, 547; Q:29 | `coi_on_den`, `loa_on_den` | `LapSo` |
| L10 | Ồn nền quá lớn | có mức âm vừa đủ vừa không quá trần | CẢNH BÁO nếu đã có đèn chớp; chưa có thì KHÔNG ĐẠT | như L1 tới L6 | B:527; Q:25 | — | `BatKha`, `Kiem1` |
| L11 | Trang bị hệ thống loa | có loa, hoặc công trình không thuộc Bảng G.1 | CẢNH BÁO; thiếu số liệu công trình ⇒ THÔNG TIN | QCVN 10:2025/BCA 2.2.4, Phụ lục G | Q:9, 13 tới 19 | `g1_*` | `XetG1`, `LapSo` |
| L12 | Phòng chưa có điểm đo | mọi phòng đều có | CẢNH BÁO: giảm bước lưới | — | — | — | `Kiem1`, `LapSo` |
| L13 | Phòng chưa kiểm | không còn phòng bị bộ nhận vùng xếp ngoài mà người vào được (WC, buồng thang…) | CẢNH BÁO, nêu tên và lý do | như L1, L4: ở mọi vị trí | B:525; Q:26 | — | `LapSo` |
| L14 | Hai mặt bằng cùng tên tầng, mỗi bản vẽ một hệ | mỗi hệ chỉ kiểm ở mặt bằng có vẽ hệ đó | CẢNH BÁO: quét riêng từng mặt bằng | — (chặn trộn hai bản vẽ) | — | — | `CanKiem`, `LapSo` |
| L15 | Còi, chuông khi vùng quét chỉ có loa | — | THÔNG TIN "chưa kiểm" và câu ở đầu thuyết minh | TCVN 7568-14:2025 5.11.2.1 | B:525 | — | `LapSo` |
| L16 | Loa: nấc công suất | trùng một nấc của hãng | CẢNH BÁO | catalogue | — | — | `LapSo` |
| L17 | Phần chưa tính của lần quét | không còn chỗ chưa tính, đọc chưa chắc | CẢNH BÁO | như L1, L4: ở mọi vị trí | B:525; Q:26 | — | `LapSo`, `MatBangMp.ChuaTinh` |

Chỉ nhắc, không kết luận: dải tần 200 Hz tới 5 000 Hz của loa (Q:30); buồng bệnh (B:529); đèn chớp ở hành lang, lối ra, nơi có người khiếm thính, khu hạn chế âm thanh (B:537, 539, 543).

### 18.2 Lỗi chặn (`KqAmThanh.Loi`: không ra số, không vẽ bảng)
Chưa có phòng để kiểm; loại thiết bị thiếu mức âm, khoảng cách đo, công suất hoặc cao lắp; thiếu ồn nền của loại phòng không có mặc định; cao lắp lớn hơn cao trần; ô sai đơn vị hoặc ngoài miền.

### 18.3 Phép tính ↔ điều khoản
| Phép tính | Công thức | Văn bản, điều | File nguyên văn:dòng | Hàm mã | Hằng số JSON |
|---|---|---|---|---|---|
| Mức âm loa ở 1 m | L₁ = S + 10·lg P | catalogue hãng (độ nhạy 1 W ở 1 m) | — | `TinhAmThanh.MucLoa` | — |
| Mức âm tại điểm đo | L = Lref − 20·lg(r/rref) − ΣΔL, r không nhỏ hơn 0,5 m | nghịch đảo bình phương; ΔL của vách, cửa, r nhỏ nhất là quy ước | — | `TinhAmThanh.MucTai`, `MucTaiDiem` | — |
| Cộng các nguồn cùng hệ | L = 10·lg Σ 10^(Lᵢ/10) | cộng năng lượng | — | `TinhAmThanh.Cong` | — |
| Mức tổng kể cả ồn nền (loa) | 10·lg(10^(L/10) + 10^(Ln/10)) | QCVN 10:2025/BCA H.4 | Q:25 | `TinhAmThanh.Cong`, `Kiem1` | — |
| Mức phải có, mức được phép | lấy lớn hơn của mức tối thiểu và ồn nền + mức vượt; trần trừ ồn nền | hai bộ luật ở 18.1 | B:527; Q:25, 26, 27 | `TinhAmThanh.Luat`, `Can`, `TranTinHieu` | như 18.1 |
| Làm tròn | mức nhỏ nhất xuống, mức lớn nhất lên, 0,1 dBA; số in ra là số đem so | — | — | `TinhAmThanh.Xuong`, `Len` | — |
| Cao lắp mặc định của tổ hợp nút ấn, chuông, đèn | 1,4 m từ mặt sàn | TCVN 7568-14:2025 5.10.4 | B:511 | `PhienAmThanh` | `nut_an_cao` |
| Đề xuất thêm thiết bị | nâng nấc loa, rồi thêm ở chỗ kéo được nhiều điểm thiếu nhất | không phải điều khoản: cách của plugin | — | `DeXuatAmThanh.DeXuat` | — |

## 19 — Sụt áp và thiết bị đóng cắt điện (`19_SUT_AP_DONG_CAT/`, tri thức `01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md`, dữ liệu `03_DU_LIEU_TINH/dien_ha_ap.json`)
Viết tắt file: **Q** = `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md`. Phép kiểm ở `19_SUT_AP_DONG_CAT/cad/PhienDien.cs` (hằng tên ghi ở cột Mã kiểm), công thức ở `cad/TinhDien.cs`, tra bảng ở `cad/BangDien.cs`. Cột "Ngưỡng JSON" = khoá `hang_so.*` mã phải đọc.
Trị số lấy từ tài liệu nước ngoài (ABB, Schneider, BEAMA, Siemens, IS) chỉ là THAM KHẢO, tên tài liệu và trang ở mục 9 file tri thức; giao diện, thuyết minh không gọi đó là quy chuẩn Việt Nam.

### 19.1 Phép kiểm
| Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Ngưỡng JSON |
|---|---|---|---|---|---|---|
| KT_DU_SO | Đủ số liệu | mọi lộ đủ số để tính | CẢNH BÁO; chưa cho vẽ bảng, ghi thuyết minh | — | — | — |
| KT_DONG | Dòng điện và thiết bị bảo vệ | Idm ≤ AT; nên Itt ≤ AT | Idm > AT ⇒ KHÔNG ĐẠT; Itt > AT ≥ Idm ⇒ CẢNH BÁO | QCVN 12:2014 2.6.3.1 (3) | Q:160 | — |
| KT_NHU_CAU | Hệ số nhu cầu của bơm | động cơ có tên BƠM, lộ cấp tủ có bơm ở bất kỳ cấp nào phía sau: Kc = 100 % | CẢNH BÁO, vẫn tính theo số gõ | TCVN 9206:2012 5.10 | chưa chép vào repo; câu trích ở mục 9 file tri thức | — |
| KT_KHUNG | Cỡ khung thiết bị | AT ≤ AF | KHÔNG ĐẠT | định nghĩa cỡ khung | — | — |
| KT_CAP | Dòng cho phép của cáp | AT ≤ Icp·K (kéo theo I2 ≤ 1,45·Iz) | KHÔNG ĐẠT; tên cáp không cho biết cách điện, hoặc cáp 1C gõ Số cáp từ 3 ⇒ CẢNH BÁO "chưa chắc dòng cho phép" | QCVN 12:2014 2.6.3.1 (3), (4) | Q:160, 162 | — |
| KT_XEP | Cách xếp cáp và cách lắp | THANG, MANG với E, F; TUONG với C; BO, RIENG với mọi cách; số cáp song song ≤ số mạch đã gõ (cách D: chỉ xét điều này, khi DN_K4 trống); cáp 2C, 3C, 4C không đi với B1, F | CẢNH BÁO | tham khảo ABB Vol. 2 Table 5 tr. 34, Table 11 tr. 45 | — | — |
| KT_SUT_AP | Sụt áp cộng dồn | ≤ DN_DU_MAX (5 %) | KHÔNG ĐẠT; gõ DN_DU_MAX quá 5 %: lộ trên 5 % mà chưa quá số gõ ⇒ CẢNH BÁO, căn cứ ghi "ngưỡng gõ tay" | QCVN 12:2014 2.1.7 | Q:222 | `du_max` |
| KT_PHIA_TREN | Đủ đường cấp điện từ nguồn | có lộ cấp điện tới tủ đầu; lộ quét về mà ô Từ trống coi là chưa nối nguồn | CẢNH BÁO "cộng dồn chưa kể đoạn phía trên" | QCVN 12:2014 2.1.7 | Q:222 | — |
| KT_CAT | Khả năng cắt ngắn mạch | Icu ≥ Ik tại chỗ đặt | KHÔNG ĐẠT; chưa có DN_SBA, chưa nối tới nguồn, hoặc gõ MCB ở chỗ cần trên 25 kA ⇒ CẢNH BÁO | QCVN 12:2014 2.3.4.2; 2.6.5.4 a | Q:44, 270, 272 | `icn_mcb` |
| KT_VI_TRI | Chỗ đặt thiết bị bảo vệ | ở đầu đường dây (VT khác CUOI) | CẢNH BÁO | QCVN 12:2014 2.6.3.2 a; 2.6.5.2 a | Q:176, 262 | — |
| KT_CUOI_DAY | Cắt tức thời khi ngắn mạch cuối dây | IkMin ≥ ngưỡng cắt tức thời | CẢNH BÁO "tăng tiết diện hoặc chọn đặc tính B"; chạm vỏ: phải có RCD | QCVN 12:2014 2.6.5.4 b; 2.4.2.2; công thức tham khảo ABB Vol. 2 tr. 73 | Q:276, 252 | `tu_b_tren`, `tu_c_tren`, `tu_d_tren`, `tu_mccb`, `tu_mccb_nho`, `dung_sai_tu` |
| KT_CHON_LOC | Chọn lọc giữa hai cấp | AT lộ cấp > AT lộ con | CẢNH BÁO | QCVN 12:2014 2.3.8.5 | Q:104 | — |
| KT_TIET_DIEN | Tiết diện dây pha nhỏ nhất | đèn 1,5; tủ điều khiển, động cơ 2,5; tủ phân phối 4 mm² (dưới 6: nhắc không được đi trục đứng) | KHÔNG ĐẠT | QCVN 12:2014 2.1.5.1 | Q:190, 192, 196, 198 | `s_den`, `s_dong_luc`, `s_tu`, `s_truc_dung` |
| KT_TRUNG_TINH | Tiết diện dây trung tính | 1 pha, 3 pha tới 16 mm²: N ≥ S; trên 16: N ≥ S/2 và ≥ 16 mm² | KHÔNG ĐẠT; đủ mức nhỏ nhất mà N < S ⇒ CẢNH BÁO, nêu ba điều kiện của điểm c; nhiều cáp 1C, 3C mà gõ N ⇒ CẢNH BÁO "tính cho mỗi cáp" | QCVN 12:2014 2.1.5.2 a, c | Q:204, 206, 214, 216, 218 | `n_bang_pha`, `n_ty_le`, `n_min` |
| KT_PE | Tiết diện dây PE | S ≤ 16: S; tới 35: 16; trên 35: S/2 | KHÔNG ĐẠT; đủ Bảng 2 mà dưới 2,5 mm² (cách C, E, F: dưới 4 mm²) ⇒ CẢNH BÁO "chỉ được khi chung vỏ cáp, chung ống"; PE = 0 ⇒ CẢNH BÁO "bản vẽ không ghi dây PE"; nhiều cáp mà gõ PE ⇒ CẢNH BÁO "tính cho mỗi cáp" | QCVN 12:2014 2.2.5.1 e, Bảng 2; 2.2.5.3 | Q:238, 244, 245, 246, 282, 284, 286 | `pe_bang_pha`, `pe_giua`, `pe_toi`, `pe_ty_le`, `pe_roi`, `pe_roi_ho` |
| KT_CAP_CHAY | Cáp chống cháy | tên cáp có FR, FRT, FIRE, MICA, "chống cháy" | CẢNH BÁO | TCVN 9207:2012 5.3 — CHƯA CÓ NGUYÊN VĂN trong repo | tóm tắt ở `00_QUAN_LY_DU_AN/khao_sat/C4_dien_bao_chay.md` mục 19.1 | — |
| KT_TONG_P | Công suất lộ tổng | P lộ tổng ≥ số lớn hơn giữa Σ Ptt/η tải thường và Ptt/η của động cơ dự phòng lớn nhất | CẢNH BÁO | — (số liệu phải khớp) | — | — |
| KT_KHOI_DONG | Khởi động động cơ | ΔU khởi động ≤ DN_DU_KD (15 %); ngưỡng cắt từ dưới ≥ IST·Idm | ΔU ⇒ KHÔNG ĐẠT; ngưỡng ⇒ CẢNH BÁO; động cơ thiếu IST ⇒ CẢNH BÁO "chưa kiểm lúc khởi động" | TCVN 9206:2012 4.5 | chưa chép vào repo; câu trích ở mục 9 file tri thức | `du_kd`, `tu_b_duoi`, `tu_c_duoi`, `tu_d_duoi` |

Lưu ý in kèm thuyết minh, không phải phép kiểm: động cơ, quá tải không tự cắt (2.3.8.3, Q:100); từ 3 cáp song song (2.6.5.3 b, Q:302); từ 4 cáp (2.1.4.5, Q:280); chưa kiểm năng lượng nhiệt cho qua (2.6.5.4 b, c, Q:276, 306); động cơ dự phòng không cộng vào tủ (TCVN 9206:2012 5.9).
Câu in cả dưới bảng trên bản vẽ (`KqDien.GhiChuBang`): tủ lấy theo động cơ dự phòng lớn nhất; tủ một tải 1 pha; tải 1 pha coi như chia đều ba pha; cáp 3C tính 1 pha; DN_CACH_DIEN khác tên cáp mặc định; lộ không có trong vùng vừa quét.

### 19.2 Lỗi chặn (`KqDien.Loi`, `KqDien.Thieu`: không vẽ bảng, không ghi thuyết minh)
`Loi` (không ra số): ô không phải MỘT số, ngoài miền hoặc ngoài danh sách chọn; tham số bắt buộc để trống; DEN trống, trùng tên; TU = DEN; vòng kín; cáp nhôm (ô CAP hoặc DN_CAP); lộ 3 pha có Pole dưới 3 hoặc cáp 2C; lộ 3 pha nhận điện từ lộ 1 pha.
`Thieu` (vẫn tính phần còn lại để xem): thiếu L; thiếu P mà không có lộ con; không có cỡ thiết bị, cỡ khung, cỡ dây nào đủ; cỡ dây không có trong bảng; bó quá 20 mạch; cáp chôn quá 6 mạch mà DN_K4 trống; nhiệt độ không khí, nhiệt độ đất ngoài bảng.

### 19.3 Phép tính ↔ căn cứ
| Phép tính | Công thức | Căn cứ | File nguyên văn:dòng | Hàm mã | Hằng số JSON |
|---|---|---|---|---|---|
| Công suất, cosφ của tủ (ô trống) | Pi = Ptt/η; P = Σ Pi; cosφ = Σ Pi/√((Σ Pi)² + (Σ Pi·tanφi)²); bỏ động cơ dự phòng, trừ khi động cơ dự phòng lớn nhất > Σ tải thường: lấy riêng nó | công thức mạch điện; động cơ dự phòng: TCVN 9206:2012 5.9 | — | `PhienDien.ChonCong`, `PhienDien.TongCon`, `PhienDien.CosGop` | — |
| Dòng định mức, tính toán | Idm = Ptt·1000/(U·cosφ·η), 3 pha chia √3; Itt = 1,2·Idm; tủ 3 pha chỉ cấp một tải 1 pha: theo 1 pha, cả ΔU | công thức mạch điện; 1,2 là quy ước; động cơ chữa cháy kc = 1 (TCVN 9206:2012 5.10) | — | `TinhDien.Idm` | — |
| Dòng cho phép của cáp | Icp·n·K1·K2·K3·K4·K5·K6; cách D dùng K1–K4 (K1 tra theo nhiệt độ đất, K4 theo số mạch, chôn sát nhau), cách khác dùng K5, K6 | tham khảo ABB Vol. 2, Table 8, 15, 4, 5, 10, 11 | — | `BangDien.Icp`, `KNhom`, `KNhomDat`, `KNhiet`, `KNhietDat` | `icp.*`, `nhom.*`, `nhom_dat.*`, `nhiet.*`, `nhiet_dat.*` |
| Cỡ khung máy chọn | cỡ đầu ≥ AT; MCCB ≥ 100 A | quy ước | — | `PhienDien.ChonAf` | `day.af`, `af_mccb` |
| Dây trung tính, dây PE máy chọn | N = S (động cơ 3 pha: 0); PE = max(Bảng 2; 2,5 mm² với B1, B2, D; 4 mm² với C, E, F), lấy cỡ chuẩn kế trên | QCVN 12:2014 2.1.5.2; 2.2.5.1 e, Bảng 2; 2.2.5.3 a, b | Q:200, 238, 284, 286 | `BangDien.NMin`, `BangDien.PeMin`, `PhienDien.PeRoi` | như KT_TRUNG_TINH, KT_PE |
| Điện trở dây nóng | r = r20·[1 + 0,004·(θ − 20)], θ 90 °C (XLPE), 70 °C (PVC) | tham khảo IEC 60228, Cahier 158 tr. 25 | — | `TinhDien.RNong` | `day.r20`, `alpha` |
| Sụt áp | ΔU = (2 hoặc √3)·Idm·L/1000·(r·cosφ + x·sinφ); cộng dồn từ tủ nguồn | giới hạn: QCVN 12:2014 2.1.7 | Q:222 | `TinhDien.SutAp` | `x_nho`, `x_lon`, `x_moc` |
| Ngắn mạch lớn nhất | U20 = 1,05·U; Xba = uk/100·U20²/(S·1000); Ik = U20/(√3·Z) hoặc (U20/√3)/Z(pha + trung tính) | yêu cầu tính: QCVN 12:2014 2.6.5.1; hệ số tham khảo IS 2026-5, Cahier 158 tr. 12, IS 13234 | Q:258 | `TinhDien.XBienAp`, `TinhDien.IkMax` | `he_so_u20`, `day.uk` |
| Ngắn mạch nhỏ nhất | 0,8·U/(1,5·0,018·Σ(L/S + L/N)); 3 pha không trung tính: 2·Σ(L/S); n cáp song song: đoạn của lộ chia kpar = 4(n − 1)/n, đoạn phía trên chia n; đã biết máy biến áp thì lấy không quá Ik lớn nhất ở cuối lộ, lộ không có trung tính không quá √3/2 lần số đó (chập hai pha), vì công thức bỏ trở kháng máy biến áp | tham khảo ABB Vol. 2 tr. 73; mức chặn: công thức mạch điện | — | `TinhDien.IkMin`, `TinhDien.KPar` | `ikmin_u`, `ikmin_r`, `rho`, `day.ksec` |
| Ngưỡng cắt tức thời | MCB B 5, C 10, D 20·AT; MCCB 1,2·max(10·AT; 500 A); ACB 1,2·10·AT | tham khảo BEAMA 3.3.1; ABB Vol. 1 mục 3.2, tr. 52 | — | `TinhDien.NguongTu` | như KT_CUOI_DAY |
