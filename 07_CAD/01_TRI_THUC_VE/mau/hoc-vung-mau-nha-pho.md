# Học từ vùng mẫu người dùng vẽ tay — nhà phố (= TESTVUNGBCHAY), 02/12/2026

Nguồn: `07_CAD/04_KIEM_THU/file_cad_test/nha_pho_da_Ve_vung.dwg` (người dùng vẽ 15 polyline layer `0` màu ByLayer: 14 vùng + 1 nét hở), đối chiếu 21 vùng plugin
(mã HEAD 02/12). Số liệu, ảnh, công cụ: `12_KET_QUA/VUNG_MAU_NHAPHO/` (P1 dữ liệu, P2 đối chiếu; không commit). Luật đề xuất CHƯA chốt: chưa chép vào `../nhan_dang/`.

## Quan sát (02/12)
- Khớp 6 / 14 vùng (Hausdorff ≤ 50 mm): phòng tầng 1 trục giữa, sảnh thang máy 8,96, hành lang lửng 12,48–12,50, phòng lửng 26,76, 9,0.
- Mép lệch đúng một bề dày tường (98–200 mm), không chỗ nào do đồ đạc, hatch, kích thước:
  - ô cửa WC trong tường 100 lệch mặt 200 (tầng 1 x 10099/10299, lửng x 47145/47345): người dùng khép theo mặt tường PHÍA PHÒNG, plugin theo mặt xa (+200 mm).
  - tường ngoài vẽ chữ nhật kín 100 mm giữa cột 200 x 200 lồi 100, có ô cửa: người dùng theo mặt trong (y 12837), plugin theo mặt ngoài (12937).
  - cửa sổ (layer CUA) giữa hai cột góc: người dùng theo mặt tường x 41145, plugin theo mặt trong cột 41245.
  - khấc thật 1,7 x 0,5 m cạnh hộp kỹ thuật X: người dùng giữ khấc (7225 / 6725), plugin kẻ thẳng ở 6825.
  - hộp kỹ thuật X có tường bao 98 mm: người dùng khoét theo mặt NGOÀI tường bao (8040), plugin theo lòng hộp (8138) ⇒ 10,17 so 9,84 m².
- Bếp mở 3,5 x 1,55 m (chậu, bếp, tủ lạnh) không tường ngăn với phòng: người dùng GỘP vào phòng (20,44 m²); plugin tách bằng ranh ảo thẳng hàng tường WC rồi
  bỏ như WC (`bo_wc_thiet_bi m2=5.3`).
- Ô 3,33 m² thông hành lang không tường / cửa và hốc 0,9 x 2,65 m có hai cửa mở vào: người dùng gộp cả hai vào hành lang (19,23); plugin tách / bỏ.
- Thang hở trong phòng lửng (bậc 250 x 700, 2,7 m²): người dùng ÔM thang trong vùng (9,72); plugin khoét (`khoet_thang`, luật L7 20/11).
- Người dùng KHÔNG khoanh: 3 ô X tầng lửng (2,48; 19,68; 9,4 m²), sảnh trước thang bộ lửng 2,5 m² (luật 28/11 (4) tách vùng riêng), 2 ô mặt tiền phải 7,64 / 11,13 m² không chữ.

## Người dùng chốt 02/12 (~12:35) sau đối chiếu
1. Ô X (thông tầng) KHÔNG có thang ⇒ tầng đó không có sàn ⇒ không vùng (3 ô X lửng 2,48 / 19,68 / 9,4). Plugin còn nhận sai hình ô 19,68: vượt lan can
   (vẽ trên layer cửa) gộp dải sát mép mái rồi khoét "ram" (22 → 19,68).
2. Sảnh trước thang bộ lửng 2,5 m² "có gì đâu" ⇒ không vùng riêng, không gộp hành lang.
3. Ô X CÓ thang ⇒ tầng cao nhất: vùng ôm toàn bộ ô X, cả thang (9,72); tầng dưới của ô X đó không vùng.
4. Hiên mặt tiền tầng 1 7,64 hở, không cửa che ⇒ ngoài nhà; sàn lửng 11,13 trên nó cũng ngoài nhà.
5. Gộp L1 + L2 vào mốc sửa truonghoc.

Lượt 2 (~13:35): lô gia giặt phơi lửng = NGOÀI NHÀ; "P.giặt": "Tách phòng riêng, từ bậc thang là tách rồi ... Có 1 số hành lang chữ U và L, cũng nên
tách như vậy, để phục vụ việc rải đầu báo. Còn chức năng riêng lẻ tính diện tích phòng hay hành lang thì gộp m2 lại nha" (khối 19,23 người dùng vẽ ôm
cả P.giặt là vẽ gộp, không phải ý tách vùng).

Lượt 3 (02/12): (1) chữ tên phòng một mình có tạo ranh vùng không: "có. tại vì liên quan rải thiết bị báo cháy và chữa cháy"; (2) phạm vi tách hành
lang: "mặc định mọi hành lang U,L hay bất kì gấp khúc nào hành lang"; (3) diện tích: "Sẽ có plugin tính diện tích phòng và hành lang. Mặc định gộp đi".

## Quan sát thêm khi lập bảng mọi ô (P3, 02/12)
- Ô 3,33 m² có chữ "P.giặt" (layer TEN PHONG), không cửa, thông lối 1,03 m có 2 bậc: 3 nét `NET THAY` cách 260 (y 8625 / 8885 / 9145); nét layer 0
  người dùng vẽ thêm (262E, 1030 mm) trùng đúng nét bậc y 8625 = mặt tường hành lang ⇒ ranh vùng ở bậc giáp hành lang. Bản vẽ không có chữ cao độ.
- Lô gia lửng: mép ngoài chỉ có bồn hoa (`NET THAY` + `THIET BI`), không nét tường, không khung cửa sổ; cửa 700 từ phòng ngủ.
- Sảnh 2,5 m² lửng và sảnh cùng chỗ ở tầng 1 đều có cửa đi có cánh từ hành lang; hốc trước thang trái tầng 1 (mẫu gộp) KHÔNG có cửa phía hành lang.
- Hiên 7,64: cạnh 3,7 m chỉ là nét thấy (rộng 269) kề tam cấp 8 bậc cách 269; cạnh dưới kề sân có 1290 nét layer `NA_13. CAY` + 20 block cây.
- 18 thiết bị WC nhận theo hình (10 bồn cầu, 8 lavabo, cờ `TKPCCC_GO_WC`) nằm đúng 10 buồng WC; mọi WC không vùng ở cả mẫu lẫn plugin.
- Lô gia giặt phơi lửng 2,4 m² (máy giặt, phễu thu, cửa chỉ từ phòng ngủ) không vùng ở cả mẫu lẫn plugin (người dùng chốt lượt 2: ngoài nhà).
- Ô hatch chevron mặt tiền lửng (plugin gọi ram dốc, `bo_ram_doc 13.4`) nằm trên sân trước tầng 1: nhiều khả năng là mái; kết quả không vùng vẫn đúng.

## Luật (đã chép lên `../nhan_dang/phong_vung.md` mục "VÙNG MẪU NHÀ PHỐ", chưa có mã)
L1 mép theo mặt tường phía phòng · L2 ô cửa khép phía phòng (L1 + L2 sửa chung mốc truonghoc) · L3 GIAN PHÒNG cho mọi mặt bằng (gian dùng cho diện tích) ·
L4 thiết bị bếp không làm WC · L5 ô X: không thang không vùng, có thang vùng ôm cả ô ở tầng cao nhất, lan can layer cửa là biên · L6 sảnh trước thang có
cửa từ hành lang không vùng · L7 ngoài nhà (cạnh hở ra tam cấp / sân, tầng trên chồng lên ô ngoài nhà, lô gia mép ngoài không tường) · L8 bậc, chữ tên
phòng kề hành lang và mọi chỗ gấp khúc hành lang chia vùng rải, diện tích gộp m² cả gian.
Bảng mọi ô: `12_KET_QUA/VUNG_MAU_NHAPHO/P3_ly_do/ly_do_vung.md`, ảnh mã ô `o_tang1.png`, `o_lung.png` cùng thư mục.
