# Bộ logic vùng báo cháy đã train — cách ĐIỂM NÚT (07/12 → 10/12)

Gom mọi luật người dùng đã chốt khi train bản thử Python `nut4` → `nut18` (thư mục `12_KET_QUA/THU_DIEM_NUT_07_12/`, KHÔNG commit) trên
6 bản vẽ: nhà phố, truonghoc, karaoke Hoàng Anh 1 (vùng mẫu tay `file_cad_test/sửa vùng karaoke.dwg`), karaoke Hưng Hòa (xiên 17,78°),
karaoke Hoàng Anh 2 (vùng minh hoạ `file_cad_test/vungHA2Train.dwg`). Plugin C# CHƯA có các luật này (mốc VUNG_LOIVUNG).
Luật gốc từng ngày: `phong_vung.md` mục 8a (07/12) + `cua_thang_khu.md`; file này là bản gộp để đưa vào plugin, THẮNG khi mâu thuẫn.
Mỗi luật ghi: ý người dùng → cách máy làm → cờ `nut18` (không cờ = luôn bật) → bản vẽ đã kiểm.
THAY 12/12 (người dùng): phần đọc nét (mục 1, 2: cờ PHU, PHUL, GOP, MAY, NAP, LA, CUAB, CUAR, HEP, COTX) sẽ thay bằng nhận KHỐI CỨNG khi mã xong
(`phong_vung.md` mục GIAN PHÒNG = KHỐI CỨNG, `00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md`); luật phân loại mục 3–7 giữ.

## 0. Quy trình (người dùng 10/12)
1. Quét TỔNG MẶT BẰNG + MẶT BẰNG để biết khu nào thông thoáng với sân / ngoài trời ⇒ không rải vùng. KHÔNG rải trên tổng mặt bằng.
2. Rải trên MẶT BẰNG từng tầng. Bản vẽ không có tờ "mặt bằng kiến trúc" riêng thì dùng tờ mặt bằng sạch nhất có đủ tường, cửa, tên phòng
   (Hoàng Anh 2: tờ "mặt bằng ngăn cháy hành lang tầng 1 / 2").
3. Quét KÈM TẦNG TRÊN (khung + độ dời dx, dy) cho mỗi tầng; tầng cao nhất kèm mặt bằng mái / áp mái (để biết trên ô thông tầng có sàn không).
4. Bản vẽ xiên: xoay dump về thẳng, chạy, xoay vùng về khi xuất.
5. Xuất DXF nét vùng 0,35 (layer PCCC_VUNG; khu bỏ PCCC_VUNG_BO + lý do), gửi người dùng soát.

## 1. Đọc nét
- Tường = layer tường của bản vẽ (regex theo bản vẽ) + cột. Layer chung (0.10-140, xref…) chỉ là tường khi có nét song song cách 60–350 (`PHU=`);
  nét phụ nằm trong block (cửa) không xét tường (PHUL). Nét phụ vẽ chồng tường chính (≤ 5 mm) bỏ.
- Gộp nét thẳng hàng chồng nhau (GOP); trong bước dựng mặt, đoạn thẳng hàng chồng một phần phải tách nút ở đầu mút của nhau (CHONG), nếu không
  mặt "đi vòng" sai: hành lang biến mất hoặc rò ra ngoài nhà (karaoke 1 lầu 1, Hoàng Anh 2 tầng 2 cửa D3).
- Đám mây sửa đổi (polyline toàn cung lồi) không phải tường (MAY). Nắp ngắn ≤ 400 nối 2 đầu tường giữ lại (NAP).
- Cột: vòng hatch SOLID nhỏ gần vuông; hatch ANSI gạch chéo là tường, không phải cột; khung + dấu X ≤ 1,5 m là cột (COTX). Khe có cột giữa nối qua cột.

## 2. Khép ô cửa (cầu) — luật 1: khe chỉ nối khi có BẰNG CHỨNG
- Cánh cửa có cung: bản lề ở một má khe, đầu cung ở má kia; CHỈ khi khe ≈ bán kính cánh (±25 %), hoặc ≈ 2 bán kính và có cung thứ 2 ở má kia
  (cửa 2 cánh) (CUAR, Hoàng Anh 2: cánh mở 90° nằm dọc khe đầu vách WC từng tạo cầu sai cắt tiền phòng khỏi phòng).
- Cánh vẽ hình chữ nhật mảnh 15–60 mm dài 500–1300 (LA); khung 30 mm; cánh 1 nét vuông góc khe; cửa là block chữ V không cung (CUAB, Hưng Hòa).
  CUAB / CAT dễ bắt nhầm ở bản vẽ có cung cửa chuẩn ⇒ chỉ bật khi bản vẽ cần.
- Kính / cửa kính lùa: 2 nét song song cách 40–150 phủ ≥ 70 % khe. Khe 3–6 m chỉ nối khi phủ ≥ 90 % bằng cánh đóng + kính.
- Bậc / ngưỡng: nét nằm đúng đường khe. Bậc thang = cụm ≥ 3 nét song song đều 150–400 ở ≥ 3 vị trí KHÁC nhau (tường vẽ trùng 2 lần không tính) (BAC).
- Đầu tường có nắp cách tường vuông góc ≤ 450 (đầu tự do ≤ 150) ⇒ nối (khe không lọt người) (HEP).
- Khe XUYÊN (tường ngăn hai bên hành lang thẳng hàng, cả hai đầu chữ T) KHÔNG khép ⇒ hành lang liền.

## 3. Phòng / gian
- Phòng = mặt kín có cửa; vùng KẸP SÁT MẶT TƯỜNG (không lấn bề dày tường ở ô cửa, không đi vòng ô cửa).
- Tiền phòng / hốc sau cửa (giữa vách WC và tường) là MỘT PHẦN của phòng (người dùng 10/12, Hoàng Anh 2) — không được tách thành mảnh < 2,5 m² rồi bỏ.
- Gian nhỏ trong phòng có vách + cửa là vùng riêng (kho trong bếp Hưng Hòa 7,37).
- Phòng dưới gầm thang có nét cắt zigzag: bao như phòng thường (CAT, karaoke 1 P.KT nước 9,52) — TRỪ khi gầm thang nằm trong khoang thông tầng (mục 6).
- Khấc: hốc lõm / tường dày thêm / khấc có hatch tường ⇒ đi theo tường; khấc ô cửa chỉ kẻ thẳng khi nối hai má tường.
- Mảnh vụn < 2,5 m² bỏ. Tên phòng lấy tâm chữ thật (theo kiểu căn lề); ≥ 2 tên trong một mặt ⇒ cảnh báo `nhieu_ten`.

## 4. WC, thang, giếng (không vùng)
- WC theo tên (WC, WC1…WC9, VS, VỆ SINH; trừ DỤNG CỤ) (WCSO cho tên có số), theo ellipse thiết bị, hoặc theo block lavabo / bồn cầu / xí bệt trong
  mặt < 10 m² (WCSO). Khu ≥ 3 thiết bị vệ sinh: WC lớn.
- Hành lang / sảnh (tên HÀNH LANG / SẢNH, ≥ 30 m²) dính WC mở cửa ra (cửa WC không khép) KHÔNG bỏ cả mặt theo luật WC (11/12 Karaoke Hoàng Yến:
  hành lang + sảnh 356,54 m² bị bỏ vì 2 WC trái) (cờ WCL). Còn dở: WC vẫn gộp vào hành lang, cần khép cửa WC.
- Buồng thang (phần còn lại < 5 m²) bỏ cả buồng; thang hở: trừ vế thang; chiếu nghỉ / sảnh trước thang ≤ 6 m² có cửa kề buồng thang bỏ (L6).
- Giếng thang máy, ô X cỡ giếng bỏ.
- NHẬN CẦU THANG (người dùng 10/12, Hoàng Anh 2 CT3; ĐÃ DUYỆT hình, cờ KT trong nut18, mã `hoanganh2/thang_kt.py`, ảnh `thang.py`): thang có DẤU (chấm tròn nhỏ ở chân) và ĐƯỜNG CHỈ DẪN
  có MŨI TÊN; thang là MỘT KHỐI LIỀN, không cắt riêng từng cụm bậc (bản cũ cắt 2 ô "bậc thang hở" trong vùng thông tầng là SAI). Máy: đường chỉ dẫn
  (polyline ≥ 1,5 m, một đầu có chấm / mũi tên) mà mỗi đoạn có ≥ 3 nét bậc cắt vuông góc đều 150–400 (nét bậc dài 0,6–2,5 m, không layer tường / dim /
  trục) ⇒ dải vế = dọc đoạn × trung vị bề rộng bậc; chỗ rẽ thêm chiếu nghỉ; gộp thành một viền. Không có nét đường: dựng chữ L từ chấm tới trục mũi tên
  (đỉnh mũi tên = điểm trên trục đối xứng xa tâm nhất), thử 5 mũi tên gần, giữ đường cắt nhiều bậc nhất. Tầng có vế đi lên trên mặt cắt: khối thang
  dừng ở đỉnh mũi tên, phần vế phía trên là gầm (kho). Thang không dấu / mũi tên (CT1 ngoài nhà, bậc nét đứt) không nhận.
  Dùng (KT): ô "bậc thang hở" nằm trong khối bị thay bằng khối; khối chạm khoang thông tầng có sàn trên (cách ≤ 300) ⇒ ôm vào vùng thông tầng;
  khối khác ⇒ cả khối bỏ "khối thang (luật 3)" (Hoàng Anh 2 T2 thông tầng 70,69 → 75,37 m², CT2 bỏ 9,84).
- THANG XOẮN / THANG CÓ SỐ BẬC (11/12, Karaoke SV, cờ SOBAC): bậc vẽ toả tia (không có cụm nét song song) nhưng có SỐ BẬC (chữ số nguyên 1–2 chữ số,
  cao ≤ 200). Mặt chứa ≥ 3 số bậc và KHÔNG có tên phòng thật ⇒ thang, bỏ "thang theo số bậc"; mảnh ≤ 6 m² kề mặt thang (≥ 2 đỉnh cách biên < 20 mm) ⇒
  chiếu nghỉ, bỏ theo. Mặt có tên phòng (vd phòng ở nhân viên dưới thang, áp mái Karaoke SV) GIỮ (chưa trừ vế thang xoắn: chờ người dùng).

## 5. Hành lang và sảnh
- Hành lang = dải hẹp dài, tường 1 hoặc 2 bên, sát mép tường. Hành lang / lối đi THẲNG một đường KHÔNG tách; chỉ tách ở chỗ gấp khúc / nhánh rẽ
  (VONG, VONG2: hành lang vòng quanh khối giữa ⇒ dải dọc từng cạnh khối; chữ U ở góc lõm kéo mép chạy tiếp thẳng hàng).
- Cửa ngăn ngang hành lang là ranh vùng (Hưng Hòa đoạn trái 19,12).
- Hốc cửa / má ô cửa phòng (mép chạy tiếp < 1 m, vd bề dày tường 600 ở ô cửa) KHÔNG là chỗ gấp khúc ⇒ không chẻ hành lang thẳng (11/12, Karaoke SV:
  hành lang T1 bị chẻ 7,55 + 7,71 + 14,06 ở các ô cửa phòng VIP ⇒ liền 29,32) (cờ HOC: tia dự phòng của VONG2 chỉ nhận khi mép chạy ≥ 1 m).
- SẢNH lớn là vùng riêng, tách khỏi hành lang (hành lang không lấn sang sảnh): vùng tên SẢNH ≥ 40 m² cắt ở miệng dải hẹp 0,5–2,8 m nối vào, mảnh ≥ 6 m² (SANH).
- Sảnh mở trọn một phía ra hành lang bên, không tường bao ⇒ không vùng (truonghoc V26).
- Hành lang bên (một mép dài ≥ 8 m mở ra sân / ngoài nhà) ⇒ bỏ dải.

## 6. Thông tầng, dấu X (luật 7; người dùng 23/11, 25/11, 07/12, 10/12 `vungHA2Train.dwg`)
- Ô X = lỗ thông tầng. Ô X ở tầng k CÓ vùng khi tầng k+1 (hoặc mái / áp mái) có SÀN tại đó; vùng đó ÔM CẢ THANG nằm trong khoang thông tầng, ranh
  là mép khoang, TÁCH BIỆT với hành lang kế bên (Hoàng Anh 2 tầng 2: thông tầng + thang CT3 = 1 vùng 70,69; dải hành lang cạnh khoang riêng 13,45).
  Luật "sảnh mặt tiền không cửa" (L7) và "kín không cửa" (luật 6) không áp cho vùng này (XD).
- Tầng DƯỚI ô X: TOÀN BỘ khoang bên dưới vùng thông tầng tầng trên (sảnh, thang, kho gầm thang) BỎ VÙNG, vì đã rải ở đỉnh khoang; dải hành lang
  bên cạnh khoang là vùng hành lang riêng (chiếu vùng thông tầng tầng trên xuống: XT=<kq tầng trên>.json; chỉ chiếu hộp X là thiếu thang + kho).
- Ô X ở TẦNG TRÊN có chữ "LAN CAN" sát mép (≤ 1,5 m) = sân thượng / mái của tầng đang xét, KHÔNG phải lỗ thông tầng ⇒ tầng dưới giữ vùng
  (11/12 KS Hoàng Gia: T4 bị bỏ 145,66 + 20,57 m² phòng ngủ dưới sân thượng T5) (cờ XLC).
  [SỬA 22/12, người dùng trả lời: 145,66 là SÂN THƯỢNG tầng 4 hở trời, không phải phòng ngủ ⇒ KHÔNG vùng; 20,57 là P. kỹ thuật có tường, cửa riêng ⇒ giữ.
  Dưới ô X tầng trên: phần sàn trống bỏ, phòng có tường và cửa giữ. Luật: `cua_thang_khu.md` mục Thang, gạch HỞ TRỜI.]
- Ô X không có sàn tầng trên ⇒ không vùng và cắt khỏi phòng; ô X ở mọi tầng ⇒ không vùng; ô X cỡ giếng (≤ 4 m, ≤ 12 m²), dài hẹp, > 300 m² ⇒ không vùng.

## 7. Ngoài nhà, sân, thềm
- Vùng DỪNG Ở CỬA ra ngoài; ngoài cửa là thềm / bậc tam cấp / ban công / sân ⇒ không vùng. Mảnh < 15 m² không tên, ngoài một cạnh ≥ 1 m có ≥ 3 nét
  bậc đều 150–450 ⇒ thềm tam cấp bỏ (THEM; Hoàng Anh 2 bắt nhầm dải hành lang cạnh thang CT3 ⇒ không bật).
- Tên "SÂN" ⇒ sân ngoài nhà; nét lan can / mép sàn tách sân khỏi phòng. Khu thông với sân trên tổng mặt bằng (lối vào, mái sảnh ngoài cửa,
  thang ngoài nhà) không vùng.

## 8. Bộ cờ theo bản vẽ (nut18) và hồi quy
| Bản vẽ | Cờ |
|---|---|
| nhà phố, truonghoc | không cờ (hồi quy: nhà phố t1 9 / t2 7 GIỐNG kq5; truonghoc 34 vùng 2074,19) |
| karaoke Hoàng Anh 1 | `PHU=^0\.10-140$ GOP LA BAC COTX VONG VONG2 HEP THEM MAY NAP CAT` (IoU 0,997 / 0,999 so vùng mẫu) |
| Hưng Hòa | `PHU=^(0\.10-140\|xref)$ GOP LA BAC COTX VONG VONG2 HEP THEM MAY NAP CAT CUAB PHUL` (26 vùng 706,07) |
| Hoàng Anh 2 | `PHU=^(0\.10-140\|xref)$ GOP LA BAC COTX VONG VONG2 HEP MAY NAP PHUL WCSO SANH CHONG CUAR XD KT` + T1 `XT=t2.json` |
| KS Hoàng Gia (11/12, CHƯA ĐẠT) | tường `^(TUONG.*\|Netcat - DMC)$`, `PHU=^(0\|09\.CUA\|0\.10-140)$` (mặt tiền kính nét rời layer cửa), bộ Karaoke SV + `XLC` |
| Karaoke Hoàng Yến (11/12) | tường `^(tuong\|YQ_DIM)$` (mặt bằng trong block), `PHU=^0$`, bộ KS Hoàng Gia + `WCL` (1 tầng, mái tôn: không kèm tầng trên) |
| Karaoke SV (11/12) | tường `^(WALL\|tuong)$`, `PHU=^(0\|xref)$` + bộ Hoàng Anh 2 + `HOC SOBAC` (hầm 3, T1 11, T2 11, T3 11, áp mái 11 vùng) |
- Luật đã tổng quát (không đổi nhà phố / truonghoc khi bật): MAY, NAP, VONG2. Các cờ khác chưa tổng quát: khi đưa vào plugin cần thêm điều kiện
  (vd CAT chỉ khi zigzag nằm trên vế thang thật, CUAB chỉ khi không có cung cửa, THEM chỉ khi mảnh ở NGOÀI tường bao).
- Mỗi lần thêm luật: để dưới CỜ mới (không đổi kết quả khi không có cờ), chạy hồi quy 4 bản (karaoke `r1.sh`/`r2.sh`, nhà phố `so_np17.sh`, Hưng Hòa,
  truonghoc ~15 phút) và ghi vào bảng trên.
