# Nhận dạng tường, vách, cột

Mã: `ThuNet`, `LoaiLop`, `NetLien`, `GhiCotUng`, `TachCot`, `MatChon` trong `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`. Vẽ tường, cột: `07_CAD/01_TRI_THUC_VE/ve/truc_tuong_cua.md`.

## Nét nào là tường
- THAY 12/12 (người dùng; luật đủ `phong_vung.md` mục GIAN PHÒNG = KHỐI CỨNG; mã CHƯA, `00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md`): tường = dải dày 80–350 mm
  có hatch (ANSI thường gặp) hoặc 2 nét song song; cột = khối nhỏ hatch SOLID, có thể lồi. Phòng chỉ dựng từ khối cứng; nét khác không bao phòng.
- THAY 05/12 (người dùng: "rải được mọi công trình", `loivungBC.dwg`; `phong_vung.md` mục LUẬT 05/12; mã CHƯA): nhận theo HÌNH, tên layer chỉ là
  gợi ý phụ. Tường = dải 2 nét song song cách 80–300 mm, dài ≥ 3 lần dày, có hatch phủ dải (không hatch: dải nối vào mạng tường). Cột = đa giác
  150–1000 có hatch. Kính / cửa sổ = ≥ 3 nét song song cách 20–70 trên đường mặt tường: là RANH vùng. Lan can = cặp cách 30–120 không hatch hoặc
  nét đơn ở biên ngoài. Bỏ: kích thước, chữ, vòng textbox của hatch, phần bị WIPEOUT che, đối tượng ẩn trong block cửa, block bóng trục, nét trục.
  Bằng chứng: `loivungBC.dwg` tường T1/T2 polyline kín layer `0` + hatch ANSI31, TH 2 nét layer `. TEXT`; INSERT layer `tuong` là bóng trục. Dòng dưới
  (lượt chỉ-tường theo tên layer) bị thay khi mã xong.
- Bản vẽ có layer tên tường (`TUONG`, `WALL`, `VACH`, `COT`, `COLUMN`, danh sách `LOP_TUONG`) thì dựng phòng bằng các layer đó trước.
  Lượt đó không ra phòng thật nào (mặt ≥ 1 m², rộng TB ≥ 1 m) thì dựng lại bằng mọi nét liền.
  Bài học 20/11 (Karaoke ABC, `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md`): layer `tuong` chỉ chứa block cửa, tường thật trên layer `0`; trước đây "Enter mọi phòng" ra 0 vùng.
- Mọi nét liền dùng làm tường, cả nét trong block (đệ quy) và biên hatch cột tô đặc. BỎ: nét có gạch (trục CENTER/DASHDOT, nét khuất), layer có chữ
  `TRUC`, `AXIS`, `GRID`, `CENTER`, `DIM`, `CUA`, `DOOR`, `WINDOW`, `NOI THAT`, `FURN` (so không dấu, danh sách `LOP_BO`), layer `PCCC_*` khác `PCCC_VUNG`,
  layer tắt / đóng băng, chữ, kích thước.
- Hatch gạch chéo (`LaGachCheo`) = công trình hiện hữu: Enter mọi phòng bỏ phòng có tâm nằm trong vùng gạch chéo (`gach_cheo=`). Hatch tường mỏng không làm mất phòng.
- Hai nét tường cắt chéo nhau (một nét vẽ ngược, người dùng 19/11): chọn nét song song ranh đất / thẳng hàng tường kế.
- Hatch gạch chéo tường ĐÃ NỔ thành nét (Karaoke 123 khung 4, 21/11: 3409 nét 45°, dài ≈ 0,28 m, cách 90 mm, layer `02 - TUONG HOAN THIEN` là layer tường):
  KHÔNG làm tường (`BoHatchNo` đầu `CacMat`). Trước đây mẩu cùng một đường gạch ở hai tường kế nhau thẳng hàng, bước khép khe nối ngang góc phòng
  (≤ 3 m luôn khép, tới 6 m nhờ mẩu kề hở cùng chỗ như tường 2 nét) ra vùng cạnh chéo 4–6 m, sót phòng. Nhận: mẩu ≤ 0,8 m lệch trục tường chính
  ≥ 10°, có mẩu song song kề CẢ HAI bên (≤ 0,25 m), cùng hướng ≥ 20 mẩu như thế. Nắp đầu tường (theo trục chính), cặp góc vát tường 2 nét (kề một bên) giữ lại. Test E17.
- Lan can / mép sàn quanh ô cầu thang, lỗ thông tầng (Karaoke 123 tầng 2, 21/11: 2 nét layer `06 - THAY 1` cách 60 mm nối cột này sang cột kia):
  lượt chỉ-tường vẫn lấy (`LanCan`): LINE / polyline hở (trường học khung 6 vẽ lan can bằng polyline) layer thường ≥ 2 m có nét song song cách 20–300 mm phủ ≥ 80 %, HAI đầu chạm (≤ 50 mm) tường / cột.
  Không có thì hành lang trên buồng thang hở thông xuống thang + ô thông tầng ra ngoài nhà, không thành phòng; mẫu có đầu báo ở đó. Test E19.
  Lan can vẽ polyline KÍN mỏng giữa 2 cột (Karaoke 123 T2 đầu phải hành lang dưới: handle 25EC1, 60 x 1800, layer `06 - THAY 1`): ĐÃ nhận 23/11
  (`LanCanKin`: 4 cạnh thẳng, dày 40–90 mm, dài ≥ 1 m; cạnh của nó chỉ cần ≥ 1,2 m, LINE vẫn ≥ 2 m). Dày 20 mm (kính) và 100 mm (vách THAY3) KHÔNG
  nhận: trường học khung 6 tụt 112 → 98 / 111 vùng. Dải giữa mặt cột và nét lan can kề một phòng vẫn gộp vào phòng (`GopMatNho` c); từ 27/11 (người dùng:
  "lan can thì chạm tới sảnh luôn", vách thì dừng mặt vách) lòng lan can 30–90 mm cũng gộp vào mặt kề hẹp nhất không phải ô thông tầng (`GopMatNho` d)
  ⇒ vùng chạm nét NGOÀI lan can (x 356715, hành lang dưới 35,64 m²; luật `phong_vung.md` mục AI vẽ vùng, luật 10). Test E23, E27.
- Vách 2 nét hở đầu (23/11, test E26): một nét có đầu tự do, nét song song cách 0,05–0,35 m dừng cùng chỗ và chạm nét khác (góc tường) → bịt đầu vách
  (`CacMat` bước 1d). Không bịt thì nét hở bị bỏ như nhánh cụt, thân vách nhập vào phòng kề, vùng trùm lên vách (ô 14,56 m² ra 15,6).

## Cột
- L1 (người dùng duyệt 19/11): cột nhận theo HÌNH, không theo tên layer: đa giác kín nhỏ (hộp ≤ 1,2 m: chữ I 12–13 đỉnh, chữ nhật, vuông, tròn) cùng cỡ ± 50 mm,
  ≥ 3 cái thẳng hàng (tâm lệch ≤ 0,15 m) là cột (`cot=` ở dòng lệnh). Bản vẽ thật có cột chữ I trên layer tên ống (`$.2.9DN25`).
  Nét cột vẫn dựng mặt nhưng KHÔNG dùng để khép khe tường (trước đây bụng chữ I bị coi là tường 2 nét rồi bắc cầu sang cột kế, ra tường ảo).
  Review 21/11: nét cột thẳng hàng VÀ chạm (≤ 50 mm) nét tường thường thì khép khe như tường (cột trong tường, cửa cuốn để trống giữa hai cột);
  khe giữa mặt trong hai cột vẫn làm "khe song đôi" cho khe mặt ngoài. Hộp cạnh dài > 2,5 x cạnh ngắn (trụ tường 1000 x 220 vẽ polyline kín) không phải cột.
- Cột đứng giữa phòng: mặt cột < 1 m² bị bỏ, phòng vẫn là một vùng.
- Hàng cột là cơ sở chia khoang vì kèo: `07_CAD/01_TRI_THUC_VE/nhan_dang/dam_khoang.md`.

## Vách hai nét layer thường (chỉ dựng lại trong mặt nuốt WC, `VachHaiNet` / `TachVachHai`, `phong_vung.md` (6))
- Cặp nét song song cách 0,05–0,25 m, chồng ≥ 0,3 m; nét bịt đầu nối đầu mút tới 0,4 m (E2 01/12: vách WC bẻ khấc 0,35 m), tối đa 3 vòng; cụm chạm tường
  thật ≥ 2 điểm. Nét có cặp ở CẢ HAI phía (sọc hatch cách đều, lô gia) không phải vách (E2 01/12).
- Tường để dựng lại lấy trong hộp mặt + 0,3 m, cộng nét tường tới 1,3 m nối đầu mút với nét đã lấy (đầu vách tựa đúng mép hộp không bị rơi).

## Vùng kẹp sát mặt tường (người dùng 20/11, CHƯA có mã)
- NGƯỜI DÙNG 28/11 (THAY ngưỡng "cột lồi ≤ 150 mm" ở `phong_vung.md` luật 9f): cột lồi ra bao nhiêu cũng KHÔNG khấc. Vùng bao theo đường mặt tường,
  kẻ thẳng qua chỗ cột; phần cột lồi nằm trong vùng.
  Plugin ĐÃ LÀM 28/11: `LamGon` vốn đã bỏ khấc có mọi cạnh < 1 m (ngưỡng "sâu" thật là 1 m, không phải 150 mm: 150 mm chỉ là luật AI tự vẽ). Thêm
  `BoCotLoi` sau làm gọn: khấc cỡ cột (mặt cột ≤ 1,2 m, lồi vào lòng vùng ≤ 1,2 m) giữa tường hoặc ở góc phòng kẻ thẳng theo mặt tường. Đuôi tường ngăn
  dài hơn 1,2 m không phải cột: vẫn khấc (`vung_tu_dong` "ho 500"). Kết quả tự cắt / nở > 25 % thì giữ bản cũ. Test E45 (cột 600 x 1100: 40 m²);
  trường học khung 6 một vùng 10,81 → 10,85.
- Vùng rải chạy thẳng theo MẶT TƯỜNG. Tường 200 có cột 300 lồi ra 100 thì vùng đi thẳng theo mặt tường 200, không bao vòng phần cột lồi.
- Nội thất trong phòng (bàn, tủ, thiết bị vệ sinh...) không bao: chỉ bao tường phòng. Plugin hiện bỏ nội thất kín < 1 m² hoặc hẹp; nội thất lớn kín
  có thể làm mất phòng (`PhongThat` bỏ mặt chứa mặt khác): cần nhận nội thất theo layer / block rồi bỏ khỏi `doan`.
