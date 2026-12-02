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

## Luật rút ra (chờ người dùng chốt; chi tiết, ca dương / âm: `12_KET_QUA/VUNG_MAU_NHAPHO/P2_doi_chieu/doi_chieu.md`)
L1 kẹp mép về mặt tường phía phòng (dời cạnh qua lòng tường 30–250 mm, không làm phẳng khấc thật ≥ 0,3 x 1,2 m) · L2 ô cửa khép theo mặt tường phía phòng
(cùng gốc mốc truonghoc) · L3 GIAN PHÒNG cho mọi mặt bằng, gộp trước lọc WC · L4 thiết bị bếp không phải WC · L5 thang hở < 50 % phòng không khoét.
