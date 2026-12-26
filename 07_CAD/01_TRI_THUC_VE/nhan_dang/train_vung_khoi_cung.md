# TƯ DUY TRAIN VÙNG — GIAN PHÒNG = KHỐI CỨNG (file train riêng, bắt đầu 12/12)

Người dùng dặn 12/12: "gom tất cả tư duy train vừa nãy thành 1 file tư duy skill train riêng biệt, sau này sẽ gộp. Do tôi chưa train xong. File train
này sẽ dùng ở lần training để bạn không quên, train này sau này sẽ làm plugin lẫn vẽ bằng AI, bạn hãy lưu ý khi làm để tránh bug sau này".

- ĐỌC FILE NÀY ĐẦU MỖI LẦN TRAIN VÙNG (plugin `rai_phong` / `PCCC_RAI` / `vung_tu_dong` "cach":"khoi", hoặc AI tự vẽ vùng qua MCP / spec).
- Luật người dùng chốt vẫn ghi ở `phong_vung.md` mục GIAN PHÒNG = KHỐI CỨNG (điểm 1–7) và `vung_diem_nut.md` (luật phân loại mục 3–7). File này
  giữ CÁCH TRAIN, CÁCH CHẨN ĐOÁN, BẪY ĐÃ GẶP; không chép lại luật. Khi người dùng train xong: gộp phần còn dùng vào hai file trên, xoá file này.
- Mỗi lần train thêm: ghi bài học mới vào mục 4 (bẫy) hoặc mục 6 (chờ chốt), có ngày + bản vẽ.

## 1. Mục tiêu và nguyên tắc
1. Vùng = khoảng sàn bao bởi KHỐI CỨNG (tường dải dày, cột SOLID), ô mở khép theo mặt tường phía phòng. Nhận theo HÌNH, không theo tên layer.
2. Rải được MỌI công trình, không nhớ riêng từng bản vẽ: mỗi lỗi tìm NGUYÊN NHÂN CHUNG, sửa một chỗ dùng chung; cấm cờ riêng cho một bản
   (bài học nut18: mỗi bản vẽ một bộ cờ ⇒ vỡ trên bản vẽ lạ).
3. Cùng một bộ luật cho PLUGIN (C#, `07_CAD/07_KIEN_TRUC/cad/KhoiCung.cs`) và AI VẼ (spec / MCP): AI không tự nghĩ luật khác; luật mới ghi vào
   `phong_vung.md` trước rồi mới sửa mã.
4. Kết quả phải: không hai vùng chồng nhau; WC không vùng; mép vùng sát mặt tường (không lấn bề dày tường, trừ dải ô mở theo luật 5);
   hành lang tách đoạn thẳng ở chỗ gấp khúc / vòng; mặc định plugin vẫn CÁCH CŨ cho tới khi người dùng duyệt.

## 2. Quy trình một vòng train (đã chạy 12/12)
1. Bản sao: không mở / sửa file gốc của người dùng; chép vào `12_KET_QUA/...` (không commit). AutoCAD người dùng đang mở bản khác thì KHÔNG
   dùng MCP lên đó: chạy accoreconsole.
2. Đơn vị: xem `don_vi` trong kết quả; bản ghi INSUNITS inch mà vẽ mm (Hoàng Yến, file mẫu) phải ép `INSUNITS 4` (không thì lỗi "Array
   dimensions exceeded").
3. Chạy: `rai_phong` `"cach":"khoi"` `"chi_vung":true` từng tầng một khung (+ `doc` vùng), và `vung_tu_dong` `"cach":"khoi"` tại điểm nghi vấn
   (`"xem":true` trả khối, cầu, đoạn cắt `ds_cat`; luôn truyền `hop` = khung tầng, kết quả có `canh_bao` thì m² có thể lệch: thêm `hop` rồi chạy lại). Bộ chạy sẵn `12_KET_QUA/KHOI_CUNG_12_12/b4/`: `build.ps1`, `chay.ps1 <dwg> <ten> 4`,
   `ban.py <ten>` (mọi tầng + ảnh + so nut18 / mẫu), `in_cs.ps1` (in cửa sổ), `phu.py` (phủ vùng màu + m² lên ảnh).
4. Nhìn: ảnh phủ vùng màu trong suốt + nhãn m² (đường vùng đỏ trùng màu nét kiến trúc thì không thấy gì). So nhãn S= trên bản vẽ, vùng mẫu tay
   (karaoke Hoàng Anh 1: `THU_DIEM_NUT_07_12/karaoke/vung_mau_nguoi_dung.json`), kết quả nut18 (`THU_DIEM_NUT_07_12/<ten>/t*.json`).
5. Chẩn đoán mỗi chỗ thiếu / thừa bằng số: bấm điểm (`vung_tu_dong`) trong phòng thiếu và phòng kề, đọc diện tích từng mảnh, cộng lại so nhãn
   (VIP 08: 30,78 + dải 0,19 + tiền phòng 2,28 = 33,25 đúng nhãn ⇒ biết ngay thiếu luật nào). `doc` `gi:"dt"` trong hộp để xem nét thật (dày bao nhiêu).
6. Sửa theo luật chung (mục 3), ghi luật / cách làm vào `phong_vung.md` điểm 7, rồi chạy lại: file mẫu `TESTVUNGGIANPHONG.dwg` + ca A–D + ca
   review `kcrv` (trong `chay_thu.ps1`) + Hoàng Yến (26 vùng 794,95) + bản vừa sửa; một sửa làm lệch bản khác thì thu hẹp điều kiện.
7. Cuối mốc: `chay_thu.ps1` (không thêm lỗi so baseline 5 lỗi cũ + ca thời gian chập chờn) + `thu_mcp.ps1`; review mốc (vai `cad-review`,
   có phá luật bằng ca tổng hợp); gửi ảnh / DXF người dùng duyệt.
8. HỎI người dùng LUÔN kèm ảnh khoanh từng chỗ (người dùng 15/12: "khoanh vào hình rồi hỏi lại"; chỉ toạ độ thì không trả lời): in cửa sổ quanh chỗ
   hỏi từ bản máy (`b4/in_cs.ps1` với tham số TÊN `-x0 -y0 -x1 -y1`, toạ độ âm truyền theo vị trí thì treo), phủ vùng mẫu + ô lệch + vòng khoanh
   bằng `12_KET_QUA/KHOI_CUNG_12_12/hoi_vong3/khoanh.py` (khai cửa sổ, vòng, nhãn trong bảng `C`), gửi ảnh rồi mới hỏi; mỗi câu nói "xem hình x".
9. (16/12 tối) Sau MỖI sửa nhận dạng: 8 bản (`b4/chay_8g2.sh <ten>`, so md chốt gần nhất); bản nào đổi thì so ĐA GIÁC với DLL trước sửa (`b4_old/`
   `build_old.ps1` dựng từ `src/KhoiCung.cs` bản cũ, `chay_so.sh` chạy cả hai, `so_cu_moi.py <ten>` in vùng chỉ có ở một bên kèm hộp) và soát ẢNH đỏ cũ /
   xanh mới (`phu_cm.py`) TỪNG chỗ đổi, so nhãn S= (Hưng Hoá VIP 4 22,8 ⇒ 23,4 = nhãn: sửa đúng). Chưa soát hết thì ghi "CHƯA SOÁT" ở TIEN_DO, không
   lấy làm số chốt. Một sửa đúng cho bản train vẫn có thể lùi bản khác (9 (g) đổi trường học 40 ⇒ 37 vùng).

## 3. Tư duy chẩn đoán đã dùng (triệu chứng ⇒ nguyên nhân ⇒ cách chung)
- Mất hẳn một vùng lớn ở PCCC_RAI mà bấm điểm vẫn ra: mặt đó BAO phòng khác (hành lang vòng quanh khối giữa) ⇒ bước "mặt chứa mặt" (`PhongThat`)
  bỏ ⇒ cắt vòng theo luật VONG (`CatVongHanhLang`). Không phải hành lang (sảnh lớn có kho giữa) thì chưa có luật: hiện mất vùng (chờ "vùng có lỗ").
- Vùng gộp nhiều khúc / hành lang vòng không cắt / dải bị chẻ dọc (16/12 tối, karaoke HA1 L1): tìm CẦU GIẢ trước khi nghĩ luật mới. DLL đủ đỉnh
  (`b4_diag`; cạnh xiên dài trong ảnh từ `doc` 12 đỉnh là giả, bẫy 40) + `diem.py` đọc dòng `nap A B u= d=` trong `hatch_bo`, `ds_cau`, `ds_khoi` quanh chỗ lạ.
  Dấu hiệu: cầu dài > 6 m (`cau_dai`), cầu rộng đúng một bề dày tường cắt ngang hành lang, đa giác hành lang có khe hẹp (vòng thành chữ C). Xét hai góc của
  nắp (lồi / phẳng / lõm, luật 9 (g)) và khối nào ôm đầu tường; sổ cũ đoán "luật 4 ở cột" là SAI, số đo mới là bằng chứng.
- Vùng tràn sang khu khác (hành lang nuốt khu WC rồi bị bỏ cả vì chứa chữ WC): vách ở đó không thành khối (vách 50 mm < ngưỡng) ⇒ đo nét thật.
- Phòng thiếu đúng một mảnh nhỏ: ô mở bị coi là "có cửa" do ký hiệu cửa của ô KHÁC nằm gần ⇒ cửa phải phủ phần lớn bề rộng ô.
- Vùng hình lạ có cạnh xiên: thường là "tường giả" từ cặp nét xiên (hatch nổ, nội thất) ⇒ xem có vừa hạ ngưỡng nào không.
- Phòng đúng hình nhưng bị bỏ: luật phân loại cũ của PCCC_RAI (ngoài khung trục, cụm phụ, WC, thang) chứ không phải khối cứng ⇒ đọc dòng
  `[TKPCCC] bo_...` trong log trước khi sửa khối.
- Diện tích lệch nhãn S= vài m²: nhãn kiến trúc có thể gồm phòng phụ khác tên (bếp 31,36 = bếp + quầy lên món) ⇒ khác tên = khác gian, giữ tách
  (luật 5), ghi chú cho người dùng thay vì ép khớp nhãn.

## 4. BẪY / BUG ĐÃ GẶP — tránh cho cả plugin lẫn AI vẽ
| # | Bẫy | Hậu quả đã thấy | Cách đúng |
|---|---|---|---|
| 1 | Hạ CHUNG ngưỡng bề dày tường (80 ⇒ 50 mm) để bắt vách mỏng | nhà phố: cặp nét hatch nổ / nội thất xiên thành tường, P.104 cạnh xiên 13,67 | vách 50–80 mm chỉ nhận khi CÙNG PHƯƠNG (≤ 2°) với tường dày đã có; dải hatch giữ 80 mm |
| 2 | Coi ô "có cửa" khi hộp cửa (nới 0,3 m) chạm cầu | cánh cửa WC ở tường vuông góc làm ô trống VIP 08 thành có cửa, mất tiền phòng | cửa phải phủ ≥ 60 % bề rộng ô, HỢP đoạn chiếu mọi hộp (cửa 2 cánh 2 block) |
| 3 | Nhập mảnh nhỏ (luật 6) vào mọi phòng kề có ô mở sang nó | hai vùng chồng nhau ⇒ rải thiết bị trùng (CHẶN review) | mảnh có MỘT chủ: phòng kề lớn nhất (bằng nhau: trọng tâm x rồi y) |
| 4 | Làm gọn (LamGon, gộp khấc < 1 m về đường ngoài) SAU khi nhập dải ô mở | dải 0,2 m kéo cả cạnh phòng ra mặt ngoài tường | làm gọn TRƯỚC, nhập dải / mảnh SAU; hợp bằng mặt GỐC của mảnh (bản làm gọn có thể nở lấn WC) |
| 5 | Bước gộp cũ "hành lang một vùng" (30/11) chạy lại sau khi đã cắt | hành lang chữ U 255,52 gộp lại qua đường cắt | luật mới thắng (hành lang tách đoạn thẳng); bước gộp không được gộp qua đường cắt (`quaCat`) |
| 6 | Chỉ có chữ SẢNH là coi như hành lang để cắt vòng | sảnh 24 x 16 m có kho giữa bị chẻ 4 | chữ HÀNH LANG / CORRIDOR mới cắt; chỉ chữ SẢNH phải thêm dải vòng ≤ 3 m |
| 7 | Tia cắt dừng ở khối gần nhất kể cả cột giữa hành lang | hành lang dọc dính mảnh đầu thành chữ L | tia ra tới tường bỏ qua cột (Loai 2) |
| 8 | Giả định mọi khối có 4 đỉnh (lấy q[3]) | crash "Index out of range" karaoke Hoàng Anh 1 | kiểm số đỉnh trước khi lấy nắp; khối hatch có thể 3 đỉnh |
| 9 | Đọc khối cứng cả bản vẽ mỗi lượt | bản nhiều tờ (Hoàng Anh 2, Hoàng Gia) quá 75 s, không ra vùng | đọc trong khung chọn ± 15 m (tầm cầu); bấm điểm chưa có khung: chậm, chưa sai |
| 10 | Nhiều cụm xa nhau trong một khung `rai_phong` | luật "cụm chính" bỏ cụm nhỏ (ca thử mất cả phòng) | mỗi tầng / ca một khung; ca thử đặt cách nhau > 15 m và rải riêng |
| 11 | Khung trục nhận sai | karaoke HA1 T1 mất hành lang + phòng góc (`bo_ngoai_truc`) | chưa sửa: chờ người dùng chốt; khi soát luôn đọc log `khung_truc` |
| 12 | Truyền toạ độ âm làm đối số PowerShell `-File` | "-35152" thành tên tham số, ảnh không in | truyền theo tên (`-x0 <số>`) |
| 13 | In / build song song trên cùng thư mục | ảnh thiếu; DLL bị khoá khi accoreconsole đang chạy | in tuần tự; build xong mới chạy; đổi mã giữa chừng thì chạy lại cả lượt (kết quả cũ là DLL cũ) |
| 14 | Biến ThreadStatic giữ nền khối của lượt trước | lượt PCCC_RAI thoát sớm để lại `nenKhoiRai` | hiện lượt sau tự xoá; khi sửa tiếp nên bọc try/finally |
| 15 | Tin số tổng m² để kết luận | tổng gần nut18 nhưng sai chỗ (hai lỗi bù nhau) | luôn nhìn ảnh từng tầng + so từng phòng theo nhãn |
| 16 | Kiểm DXF xuất ra bằng accoreconsole | accoreconsole sập khi mở MỌI DXF (12/12, phiên DXF) | soát bằng ảnh in từ DWG lưu cùng lúc với DXF; người dùng mở DXF trong AutoCAD |
| 17 | Gửi bảng số cũ sau khi mã đã sửa | DXF (sau bước 5) lệch TONG_HOP cũ: trường học 1448,36 / 1453,76, Hoàng Anh 2 T2 15 / 17 vùng | đổi mã thì chạy lại cả lượt rồi mới xuất / gửi; ghi rõ bảng số thuộc bản DLL nào |
| 18 | Đọc DWG người dùng lưu lại từ DXF (Hoàng Yến, Hoàng Anh 2, cả .bak) bằng accoreconsole `/i` | "ErrorStatus=53"; `-INSERT` "*Invalid*"; script `/s` dừng sau RECOVER | đưa lệnh qua STDIN (không `/s`), dòng LF, KHÔNG dòng trống (Enter lặp RECOVER): `12_KET_QUA/KHOI_CUNG_12_12/train/doc.ps1 <dwg> <ten>` ⇒ `<ten>.deep.txt`; so khung Train bằng `pt.py`, ảnh phủ `ve.py` |
| 19 | Cắt hành lang ở đầu tường bằng 2 tia (mỗi mặt tường 1 tia) | Hoàng Yến V3 / V4 hở dải 200 mm (0,89 m²) | một đường cắt; dải về hành lang / vùng nhỏ hơn (`phong_vung.md` 8a) |
| 20 | Polyline kín nội thất (tủ bếp, tủ lạnh, máy giặt layer `THIET BI`) qua cửa "polyline kín dải" | nhà phố P.104 14,38 / 19,18, P.101 3,83 / 8,30 | nội thất không bao phòng (luật 2): tên layer thiết bị / nội thất + block thiết bị là gợi ý loại trừ |
| 21 | Khấc đổi bề dày tường bị coi là đầu tường, khép ngang phòng (luật 4) | nhà phố P.103 cắt ở y 6742, mảnh dưới 7 m² mất | đầu tường phải là đầu tự do; khấc nối tiếp mặt tường không khép |
| 22 | Luật bỏ của PCCC_RAI cũ chạy sau khối cứng | karaoke T1 `bo_ngoai_truc` mất hành lang trên 36,18; HA2 T2 khu thang + X bỏ 2 khúc | đọc `dong` trong kq.json (`[TKPCCC] bo_...`); với khối cứng soát từng luật bỏ |
| 23 | In `dong` của kq.json ra màn hình Windows | UnicodeEncodeError cp1252 | `PYTHONIOENCODING=utf-8` |
| 24 | Đọc layer nội thất như nét kiến trúc | tủ bếp layer `NA_07. THIET BI` thành dải / cột, cắt P.104 ở y 11242 (14,38 / 19,18) | `LopBoKhoi` bỏ layer chứa THIET BI / THIẾT BỊ / NOI THAT / NỘI THẤT / FURN (14/12) |
| 25 | Polyline tường lòi 2 mm khỏi mặt hatch ở khấc (nhà phố P.103) | nắp giả, cầu khép ngang phòng (14,03 / 21,11) | `TuaMat`: nắp LÒI 0,5–10 mm khỏi cạnh dài hơn của khối hatch / pl khác thì bỏ. Nắp nằm ĐÚNG trên cạnh đó vẫn là đầu tường (Hoàng Yến đầu tường V4: tai má cửa cùng mép; bỏ cả loại này thì mất cầu V4, nhưng lại hết méo karaoke L1 V1 107,36 ⇒ còn thiếu tiêu chí; ĐÃ có 16/12 tối: bẫy 69) |
| 26 | Cắt 8c cho MỌI đầu cụm phòng | Hoàng Yến đầu trái (lối nối 1,35 m) chẻ hành lang trên đang chạy tiếp tới x 1529231 (V3 65,02) | 8c chỉ khi dải đầu khối rộng ≥ 3 m (sảnh); hẹp hơn là lối nối, cắt kéo cạnh dài như cũ |
| 27 | Region hợp 2 đa giác chỉ chạm cạnh | lệch phần mm ⇒ ra 2 mặt, dải V4 không nhập được | lấn dải 1 mm vào vùng nhận rồi mới hợp (`Dai8a`) |
| 28 | Coi chữ trong mặt là "tên phòng" | thẻ cửa D1 / Dw, ký hiệu TG (≥ 2 ký tự có chữ cái) cũng vào `n.Chu` ⇒ mọi mặt đều "có tên" | không dùng `n.Chu` để phân phòng có tên; hành lang theo chữ HÀNH LANG / SẢNH hoặc hình dải |
| 29 | Coi mọi cầu nối 2 đầu tường thẳng hàng là ô cửa (luật 5) | lối đi 4,45 m dưới đầu tường V4 Hoàng Yến nhập vùng lớn | ô thẳng hàng > 3 m là lối đi: luật 8a (`CauMo`) |
| 30 | Build / chạy test trên cây chung khi phiên khác đang sửa dở | `07_CAD/20_Tinh_PCCC/` chưa commit lỗi biên dịch; file UI sửa dở trỏ vào nó ⇒ `chay_thu.ps1` không build | bộ b4 lọc thư mục đó; `chay_thu.ps1` chạy trên worktree tạm (HEAD + đúng file mình sửa), `TKPCCC_DU_LIEU` trỏ cây chính |
| 31 | Nét bậc thang (4 nét song song cách đều 250 mm) | thành tường 2 nét, nắp ở x 23722 bắn cầu xiên cắt P.101 nhà phố (5,52 / 8,30) | ĐÃ sửa 14/12 tối (2) `BacThang`: dãy ≥ 4 nét song song cách đều 0,2–0,35 m (khe kề lệch ≤ 15 mm) không thành tường 2 nét (HA2 2 nét 98 ⇒ 62). Ranh P.101 / thang nhà phố: soát ở (d) |
| 39 | Bỏ nét bậc khỏi tường làm buồng thang thành MỘT vùng | karaoke HA1 T1 thang CT1 ra vùng 15,61 thừa (trước bị băm vụn rồi bỏ) | khối cứng BC: hộp bao nét bậc trong vùng ≥ 1/2 vùng = buồng thang, bỏ (`bo_buong_thang_bac`); khu ô X 8d giữ |
| 40 | `doc` trả tối đa 12 đỉnh mỗi vùng | `dich.py` tính diện tích đa giác cắt cụt ⇒ LECH giả (hành lang 59,92 thành 48,58) | so bằng `m2` + `hop` của kq (`dich.py` đã sửa; chung tính trên hộp, ghi `~`) |
| 41 | Coi mọi mảnh hẹp < 0,25 m là khe tường | phòng 27,30 HA2 mất dải bóng tường 100 mm + khe 58 mm (26,59) | chỉ bỏ khe khi lối vào ngắn (< 1/4 chu vi khe): khe giữa 2 lớp tường ngoài / khung cửa sổ (khu X HA2 lấn 0,27) |
| 42 | Chiếu nghỉ dải hẹp bị `LaHanhLangKhoi` coi là hành lang theo hình | 8d không gộp đỉnh thang 9,07 (6,3 × 1,44 m) | mặt có nét bậc: chỉ chữ HÀNH LANG mới chặn |
| 43 | L7 khoét thang chạy sau 8d | vùng khu X mất vế thang 2,3 | vùng chứa tâm ô X đã gom (8d) không khoét, không bỏ buồng thang |
| 44 | Thử "ngoài nắp" ở giữa dây cung (TimNap, DungCau) | má cửa có khấc cong / lõm (khung cửa FD1 phòng kỹ thuật karaoke HA1 T1): giữa dây cung nằm trong khối (hoặc bản sao hatch + pl của chính má) ⇒ mất nắp, cửa không khép, dải phải 17,33 gộp phòng 9,52 thành 24,10 | thử ở ngoài mép XA NHẤT của chuỗi nắp theo u (f + 1 mm) |
| 45 | Cầu bóng của đầu tường cụt trong dải đầu khối 8c | karaoke HA1 T1 đầu tường 0,8 m ở y 39992 chẻ sảnh 66,88 thành 47,52 + 19,28 | `CatVongHanhLang` ghi hộp dải 8c (`Dai8c`); cầu bóng chạy dọc bề rộng dải nằm trong hộp thì bỏ (cầu dọc phương kia như Hoàng Yến V3 / V4 giữ) |
| 46 | `SAVEAS` trong accoreconsole lên file đã có | console hỏi Replace?, file không ghi đè ⇒ ảnh soát `dxf/_tam/*.png` in từ bản DWG 12/12 (HA2 T2 hiện 35,15 dù DXF đã 73,71) | xoá file đích trước khi SAVEAS (`ra_dxf.py` đã sửa 14/12); soát DXF bằng grep nhãn `KC_CHU` |
| 47 | Coi MỌI cặp 2 nét 50–80 mm là lan can (dải 8a) | vách WC / thạch cao giữa hai phòng nhập vào phòng nhỏ, vùng lấn tường bao hai đầu (ca B review 10,91 ⇒ 11,15; trường học 7 lớp +0,12–0,19 m²) | ĐÃ sửa 15/12: chỉ cặp mỏng ở BIÊN khu ô X (bên kia không tên phòng, không ngăn bằng cửa) là lan can (`n.LanCan`), kể cả ô X đứng riêng; dải cắt theo đoạn chung với cạnh vùng (`DoanChung`) |
| 48 | Gốc khu 8d không xét chính vùng chứa tâm ô X | phòng có tên chứa ô X nét đơn thành gốc khu, gộp cả buồng thang kề, ô không khoét (ca A1 35,04 + 18 ⇒ 90,72) | ĐÃ sửa 15/12: gốc cũng phải không tên phòng, không hành lang, ≥ 1/2 trong hộp ô (phần trong hộp = vùng TRỪ phần ngoài, giao Region trùng mép hay rỗng) |
| 49 | Nối khu qua mọi cầu / cặp mỏng, không xét cửa | buồng thang sau cửa nhập khu X (ca A2 90,66; vách 70 mm có cửa: nhập qua đoạn vách liền cạnh cửa, 68,34) | ĐÃ sửa 15/12: bỏ cầu có cửa (`CoCuaO`); hai vùng có ô CÓ cửa giữa nhau thì không gom qua cặp mỏng nào |
| 50 | Dựng ca tổng hợp 8c bằng một đầu tường cụt trong dải đầu hành lang vòng | cầu bóng chẻ vòng thành chữ C, `CatVongHanhLang` không chạy, ca không thử được 8c | thử 8c bằng bản thật (karaoke HA1 T1 dải trái 66,88 trong `chay4.sh`) |
| 51 | Giữ CHỈ SỐ vùng (sảnh thang `iSanh`) qua các bước đổi danh sách (gom khu, bỏ vùng nhập trọn, bỏ buồng thang) | nối khe sảnh cho sai vùng / vượt chỉ số (review 14/12, đọc mã) | giữ ĐIỂM TRONG, tìm lại chỉ số ngay trước khi dùng |
| 52 | `LamGon` gộp hai cạnh song song lệch < 1 m về đường NGOÀI (luật làm gọn 16/11) trên mặt khối cứng | karaoke HA1 T1 dải phải lấp dải tường 0,2 m + cột + cầu cửa FD1 phòng bên (17,98 / mẫu 17,33); ca 8d hành lang lấp dải tường lệch 70 mm so mặt lan can (22,41 ⇒ 21,99) | ĐÃ sửa 15/12 chiều (luật 8g): `LamGonKhoi` = `LamGon` + điểm cấm (khối dải Loai 1, cầu ô mở): không gộp khi phủ vùng cấm, nối vuông góc ở đầu cạnh NGOÀI (cạnh trong kéo thẳng qua khấc cột: cột lồi vẫn kẻ thẳng), góc giao rơi vào tường thì giữ chuỗi, `BoCotLoi` bỏ khấc là tường; cuối hợp với mặt gốc (không bỏ phần sàn, mép sát mặt tường). Cách cũ (cam null) không đổi |
| 53 | Thang có mặt cắt vẽ bậc bằng polyline KÍN 900 × 250 (layer `0.10-140`) + cốn 100 mm hatch liền tường trên chạy tới đường cắt (đầu cắt chéo NẰM TRÊN đường cắt zigzag) | karaoke HA1 T1 thang CT2: 2 bậc pl kín thành khối dải, 2 bậc pl hở thành cặp 2 nét (chỉ 3 nét rời < 4 nên `BacThang` không bắt); cốn = đuôi tường, cầu từ đầu cốn xuống tường dưới ⇒ phòng KT nước 6,12 + mảnh gầm 2,39 bị bỏ (đích 9,52 cả phòng) | ĐÃ sửa 15/12 chiều (2) (luật 8h, `KhoiCung.cs` `DuongCatThang` + `ThangMatCat`, karaoke T1 14/14): `GomPlKhoi` nhận đường cắt (polyline hở ≥ 5 đỉnh, đoạn đầu / cuối ≥ 0,2 m trên dây cung, đỉnh giữa lệch 30–400 mm), không cho vào nét; vế = dãy `BacThang` trên nét rời + cạnh khối pl mỏng, có bậc cách đường cắt ≤ 0,36 m; hộp vế = bề dài bậc × từ đường cắt tới bậc xa; bỏ khối pl mỏng / chấm ≤ 0,3 m / nét rời trong hộp + nét cốn dọc vế chạm đường cắt; cốn là đuôi dải tường (cạnh đầu trên đường cắt) thì xén bán đảo về đầu xa; L7 (`Rai.cs`) bỏ qua hộp `ThangCat` |
| 55 | Áp 8(h) cho MỌI thang có đường cắt zigzag | Hoàng Anh 2 T1 buồng thang CT2 (vế phủ trọn bề ngang 1,6 m, có cửa D3, phần trên đường cắt nét đứt) thành vùng 9,85; nhà phố khu thang 2 vế cạnh hành lang: máy mở dải tường giữa hai vế phía trên đường cắt (+0,11 m²); `Rai.cs` bỏ qua L7 làm mất luôn luật buồng thang ≥ 50 % | ĐÃ sửa 16/12: chỉ áp khi phòng ở SƯỜN thang = ít nhất một bên vế (ở 1/4, 1/2, 3/4 dãy bậc) có ≥ 0,6 m sàn trống (bỏ qua cốn: khối có cạnh trên đường cắt, nét dọc chạm đường cắt) rồi chạm tường ≤ 15 m (không chạm gì = ngoài nhà / mép sàn); không áp thì đường cắt vẫn vào nét như cũ; `Rai.cs` chỉ bỏ bước KHOÉT, luật buồng thang ≥ 50 % vẫn chạy |
| 56 | Nét đường đi / nét giữa vế thang (song song phương vế, giữa bề ngang bậc) cách mép vế 350 mm | nhà phố T1 thang block `A$C45e069d5`: mép vế y 12342 + đường đi 12692 + mép 13042 thành 2 tường 2 nét giả, nắp ở x 23722 bắn cầu cắt ngang P.101 | ĐÃ sửa 16/12 (`VeThang` + `NetDocVe`): nét dọc vế nằm hẳn trong bề ngang bậc (cách đầu bậc ≥ 0,15 m), không chạy quá đầu vế 1 m không ghép tường 2 nét |
| 57 | Lấy mọi dãy `BacThang` làm vế thang | Hoàng Gia T1: nét dọc hành lang dài 18,5 m cách đều thành "bậc", nét tường ngang hành lang thành "nét dọc vế" ⇒ hành lang nhập phòng (23,09 ⇒ 80,36); karaoke L1 tay vịn cách đầu bậc 50 mm quanh giếng thang bị bỏ (đổi lý do bỏ vùng) | vế chỉ gồm bậc dài 0,3–3 m; nét dọc vế cách đầu bậc ≥ 0,15 m. Mỗi sửa nhận dạng thang: chạy đủ 8 bản, đọc cả dòng log (lý do bỏ vùng đổi là dấu hiệu) |
| 58 | Coi nét đứt sát đầu vế là mép sàn tầng trên (8(i)) | Hoàng Anh 2 T1 thang CT3: bậc phía trên vẽ khuất qua KHO dưới thang (2 nét đứt rời, không thành dãy cách đều nên lọc `BacThang` không ăn) ⇒ khoang 3,91 bị bỏ | mép sàn = MỘT nét đứt duy nhất ngang khoang trong 1,5 m quanh đầu trên; trục kéo quá ranh 0,4 m bỏ qua |
| 59 | Layer `Defpoints` (không in) đọc như nét kiến trúc | khung máy giặt / tủ lạnh 600 × 600 (block `INT_MAY GIAT`, `INT_TU LANH`) thành cột, khấc P.101 (7,58 / 8,30) | `LopBoKhoi` bỏ `DEFPOINTS` như `LOP_BO` cách cũ |
| 60 | Đo bằng `doc` trong khung = hộp vùng nut18 ± 1,5 m | mặt vượt khung (P.101 + khoang thang tới x 27441, khung tới 25222) vẫn vẽ vùng nhưng `doc` hộp không trả ⇒ tưởng "mất vùng" | so "Đã vẽ N vùng" trong log với số `doc`; ca thử 8(i) (`chay_thu.ps1`) dùng khung phủ cả khoang |
| 61 | Quét block động lấy cả nét ở trạng thái ẩn (visibility state) | nhà phố 13/13 cửa: cánh ở các góc mở khác nằm trong định nghĩa block ⇒ "cánh dọc cả hai đầu cung", `GomDuongCua` bỏ cửa, cửa không má `*U49` không thành ranh (hành lang trái gồm khoang vế thang) | `QuetCua` bỏ entity `Visible = false` (16/12 chiều). Bật lại đường cửa thì soát tiếp bẫy 62 |
| 62 | Cửa 2 cánh: mỗi cánh một đường cửa nửa ô | karaoke SV hành lang + sảnh trái gộp 21,48 + 12 ⇒ 33,47 (mỗi nửa không chạm tường trong 0,45 m nên `DoanCua` bỏ cả hai) | `DoanCua` nối các đường cửa thẳng hàng chạm đầu nhau (≤ 20 mm) thành một đường rồi mới kéo tới tường |
| 63 | Bỏ CẢ block đặt trên layer thiết bị (`THIET BI`) | thang máy nhà phố mất 4 cột góc + vách giếng ⇒ đầu tường 2 nét x 18916 bắn cầu cắt ngang hành lang phải (8,96 mất) | block layer nội thất vẫn lấy HATCH + nét layer tường (TUONG / WALL) bên trong; nét / polyline khác KHÔNG đọc (đọc cả thì trường học mỗi lớp mất ~8 m²: bàn ghế thành tường) |
| 64 | Ranh cửa không má ở mép khung SAU bản lề | nhà phố `*U49` khung 100 mm sau bản lề ⇒ hành lang trái lấn 0,095 m² (15,59 / người dùng cắt ở bản lề y 10942) | ranh qua BẢN LỀ (mặt cánh đóng phía cánh mở); karaoke SV cửa 2 cánh theo đó dời 0,2 m (hành lang +0,26) |
| 65 | Hộp gen / nét không hiện khi in mà máy vẫn đọc | nhà phố P.giặt: 2 hình chữ nhật xref `gen nuoc` layer `NA_17. TEN PHONG` (250 × 1100, X nét khuất) không in ra (không do layer tắt / không in / XCLIP: chưa rõ vì sao), khung TRAIN phủ qua; máy khoét ⇒ 3,26 / 3,71 | CHƯA sửa: hỏi người dùng (câu (n) mục 6) kèm ảnh; soát cách in (`in_cs.ps1`) và WIPEOUT trước khi đặt luật |
| 66 | Gộp "hai dải hành lang" (`GopMatNho` (b)) không xét cửa | Hoàng Gia T4: phòng chữ L 26,38 m² (2A/P 2,26 ≤ 2,5 nên bị coi là dải) gộp hành lang qua ranh cửa thành 43,34; T3 cùng mặt bằng tách đúng vì số sát ngưỡng | ĐÃ sửa 16/12 chiều: mọi cặp gộp ở bước (b) không qua ô cửa có ký hiệu cửa (`cauCua`, luật 26/11 + 30/11); trước chỉ xét ô nhỏ không phải dải |
| 67 | Ranh cửa không má CHỈ một đường qua bản lề | Hoàng Yến cửa WC Dw mở vào WC: hốc lấn ngưỡng 90 mm (V16 91,36 ⇒ 91,53, khung Train dừng ở mặt ngưỡng 263982); trước đó đường ở mép khung sau bản lề thì nhà phố `*U49` lấn khung 100 mm | ĐÃ sửa 16/12 chiều (luật 9(d)): thêm đường thứ hai ở mặt khung / ngưỡng phía không mở (phần block lùi sau đường bản lề 20–250 mm); khung không thuộc vùng nào |
| 68 | Phòng ngủ có chữ tên bị bỏ như "mặt con khối WC" (`bo_mat_con_wc`) | Hoàng Gia T3 / T4 6 phòng ngủ 15,6–17,4 m² không vùng: nhãn MText 4 dòng (dòng đầu trống, "PHOØNG NGUÛ" mã VNI, dòng sau Unicode) dài > 30 ký tự nên `GomChuKhu` bỏ; khung MText cao 15,2 m nên tâm hộp lệch 6,5 m sang phòng dưới | ĐÃ sửa 16/12 chiều (luật 9(f)): xét dòng đầu có chữ; tâm đứng theo `ActualHeight` + điểm bám (góc 1,8e-5 rad: so sin, không so 0) |
| 69 | Nắp không tự do vẫn bắc cầu: tường hatch vẽ XUYÊN qua tường kia (nắp nằm trên mặt xa, hai cạnh bên ngay sau nắp đều trong tường khác) hoặc mẩu tường ngắn cạnh tường khác chạy tiếp mặt bên (góc nắp lõm) | karaoke HA1 L1: tường VIP 14 / 15 qua tường hành lang ⇒ cầu 1,8 m cắt ngang hành lang trên, vòng thành chữ C, `CatVongHanhLang` không cắt (V1 106,45); mẩu 100 × 200 giữa cột và cửa ⇒ cầu 9,8 m dọc mặt tường trái chẻ dải trái (12,18). Cạnh xiên dài trong ảnh cũ là `doc` cắt 12 đỉnh (bẫy 40) | ĐÃ sửa 16/12 tối (luật 9 (g), `DauVui`): góc lõm hoặc hai góc phẳng ⇒ không phải đầu tường; góc phẳng + góc lồi (Hoàng Yến V4 tai má cửa) giữ; chỉ xét khối dải (mọi khối dải kể cả cặp nét lan can, không xét cột). Hưng Hoá theo đó 8 phòng về sát mặt tường (VIP 4 = nhãn 23,4); trường học `rai_phong` vẽ 43 ⇒ 38 vùng (`doc` đếm 40 ⇒ 37), ĐÃ soát 21/12, kết quả ở `TIEN_DO.md` mục 21/12 |
| 71 | Từ b13d397 (21/12): nắp ở góc chữ L 2 nét ô góc hở CHỈ LẤP Ô GÓC ở MỌI hình, không xét bên kia là gì | gốc là ca đúng: trường học góc P. DỤNG CỤ VỆ SINH, cầu 2,62 m ngang hành lang ở chỗ không tường, mảnh 20,99. Cách sửa quá rộng nên mất cả cầu thật (góc chữ L đối nhau, má cột, cửa, kính, miệng hành lang): 60 nhà đề nghi đúng 51 xuống 11 (bản 21/12) và 5 (bản sửa dở sáng 22/12); 6 bản thật gần như không lộ (chỉ mất cầu chân thang karaoke L1) | luật 9 (g) viết lại 22/12: mặc định KHÉP, chỉ gộp khi mép xa là mặt tường chạy qua hai bên VÀ dải trống hẳn, trừ miệng hành lang. Bài học: (1) nhận ra góc chữ L chưa đủ để bỏ cầu, phải xét BÊN KIA và GIỮA Ô; (2) mỗi luật bỏ cầu phải có ca "phải GIỮ cầu" kèm đề nhà dựng, chạy cả bản TRƯỚC khi sửa: bản thật y nguyên không chứng minh luật đúng; (3) bỏ một cầu thì soát cả các nắp nó từng che |
| 72 | Nhận góc chữ L chỉ bằng nét tại chỗ: "nhánh kia chỉ có nét", hộp nhỏ quanh cột | tai ốp cột, má cửa, hộp bọc cột có y hình góc tường: trường học 38 ⇒ 36 vùng (mất hành lang trên 279,8; Lý 1 92,12 ⇒ 92,72); bỏ cầu ở hộp bọc cột thì mất cầu dãy cột trường học y 51772, Hoàng Gia x 17166 | luật 9 (g) 1: nhánh chỉ có nét thì đầu kia của cả hai nét phải dừng ở mặt một tường khác (`OGocNet`); hai nhánh ≤ 1,2 m mà có cột trong góc là hộp bọc cột, vẫn bắc cầu (`HopBocCot`; ca AC, AD `chay_thu.ps1`: cùng hộp 0,9 × 0,8, không cột thì gộp, có cột thì tách). Bài học: xem nhánh kia đi tới đâu, trong góc có cột không |
| 73 | Vá từng bằng chứng cho bắc cầu lại (nắp đối diện, má cột, nét nối tiếp từ góc phủ ≥ 1/2 dải) lên trên mặc định "bỏ cầu" | vẫn sót má là mẩu tường, khung bao, má lệch, miệng hành lang: 60 ca đề nghi chỉ đúng 5, đề mù 395 nhà đúng 171 (đảo mặc định: 53 và 214) | luật 9 (g) 2–5: đảo mặc định về KHÉP, má = bất cứ thứ gì không phải mặt tường chạy qua hai bên dải; lấp ô góc SAU cùng (lấp trước thì chiếm ô góc của nắp nhánh kia). Bài học: danh sách ngoại lệ dài ra là dấu hiệu mặc định sai chiều; thử mỗi ca đủ 8 hướng quay / lật và đảo thứ tự vẽ; đừng nới `DauVui` cho mọi nắp (lùi 1 mm: Lý 1 chẻ lại 66,05), chỉ nới cho nắp ở góc chữ L hai nhánh dày bằng nhau (`DauVui` trả 3; ca AG: 4 / 8 hướng từng gộp nhầm); bề rộng hành lang đòi ĐỦ 6 chỗ đo, lấy 5 / 6 thì khe cạnh bán đảo dài 2,8 lần bị tách (ca AF); luật không được hỏi "cầu nào đã bắc" (cửa 1,6 m ở tường bên kia dài hơn dải cầu 1,4 m nên bắc sau, bị đọc là má), hỏi thẳng nắp |
| 74 | Dò má 0,5 m mỗi bên dải cầu (`MatChayQua`) | Hoàng Gia T5: hộp PCCC góc (183086, 204982) nhìn sang x 178686, cột góc hết ở y 204381, cách dải 0,50 m: bị đọc là mặt tường, mất vùng 49,10 m² | dò 0,6 m, bước 0,047 m thay 0,05 (luật 9 (g) 2 (a); ca AE `chay_thu.ps1`: má hết cách dải 0,51 m phải tách). Bài học: bước dò trùng đúng khoảng cách thật thì kết quả tuỳ làm tròn (nên bước lẻ), lấy mức cách xa cả hai cụm (má thật tới 0,50 m, mặt tường từ 0,9 m ở đề thử) |
| 75 | Đề thử góc chữ L chỉ có nhà trơn: sảnh trống, tường đối diện thẳng, cửa là ARC | bốn lỗi mà 17 tầng thật không lộ: (a) cột đứng trên trục vách hành lang ⇒ cầu dọc vách tới cột chiếm ô góc của miệng, hành lang nhập vào sảnh; (b) tường đối diện hết ở cột nhô ⇒ cột bị đọc là tường ngang (góc phòng), gộp; (c) cửa xếp zic zắc ⇒ chỉ đếm nét song song nên ô mở "trống"; (d) cửa vẽ bằng polyline rời ⇒ chỉ nhận cung ARC (đề mù mu3 có ca `2_phong_L_155` sai vì vậy mà báo cáo không nêu) | ĐÃ sửa 22/12 (luật 9 (g) 2, 5; ca AH, AI, AJ, AK `chay_thu.ps1`). KHÔNG cho miệng hành lang bắc trước: hành lang có ô mở từ 2,0 m ở vách bên thì hỏng (20 / 20 biến thể đúng xuống 0), vì cầu dọc vách ở đó khép ô mở thật; phải bắc hết, lượt cuối mới bỏ cầu dọc vách rồi bắc lại từ đầu. Bài học: (1) đề dựng phải có cột, cột nhô, đủ kiểu vẽ cửa; (2) sửa (b) từng mở lại cầu giả 2,6 m trường học (vùng 59,32 m²) mà 17 tầng và cổng vẫn xanh vì `rai_phong` bỏ cụm đó: đụng `MatChayQua` thì BẤM ĐIỂM [230000,107000] và [240000,107000], phải ra "không có mặt kín" (ca AN) |
| 70 | Đo bề rộng dải đầu khối 8c bằng MỘT tia ở giữa đầu cụm | karaoke HA1 L1 sau khi bỏ cầu giả: tia giữa xuyên khe hai cột vào khoang 2,1 m ⇒ 4 m "sảnh", hành lang dừng ở mép khối (lệch mẫu tay 44,1 / 34,56) | ĐÃ sửa 16/12 tối (9 (h)): đo thêm ở giữa hai làn hành lang, có làn < 3 m thì là lối nối |
| 54 | Bỏ HẾT nét trong hộp vế thang có mặt cắt (kể cả mép bậc đầu xa) | karaoke T1 phòng KT nước tràn lên dải 1 m phía chân thang (15,5 thay 9,52): chân thang không có tường, chính khối bậc pl kín trên cùng là ranh | mép bậc đầu xa (chân thang) thành ranh mặt (`n.RanhThang`, thêm vào `doan` như ranh cửa); ranh chỉ khép khi hai đầu chạm khối, chân thang giữa phòng không chẻ |
| 32 | Xét dải ô mở theo biên vùng ĐÃ NỞ (sau khi nhập mảnh luật 6) | ca `kcrv` 1: A nhập tiền phòng rồi lấy luôn dải ô mở của B ⇒ hai vùng chồng 0,18 m² (đoạn tường 0,5 m bị nhận là cột nên cầu thành "bóng") | `NhapDaiMo` / `Dai8a` xét dải theo biên GỐC `d0`; dải chỉ kề mảnh vừa nhập thì bên kia tự xét (14/12 tối) |
| 33 | Bỏ CẢ cặp 2 nét khi tâm cặp nằm trong hatch | Hoàng Yến: 2 nét vách WC y 262610..262710 chạy tiếp từ hatch (tới x 1532983) ra x 1534031 bị bỏ, vách 50 mm nối vào nó cũng rớt (không chạm khối) ⇒ hốc trước WC không khép | `NgoaiKhoi`: chỉ bỏ PHẦN nằm trong khối, giữ đoạn ngoài ≥ 0,3 m, lấn 20 mm vào khối cho khỏi hở khe |
| 34 | Cửa không má (cửa trong vách mỏng, khung cửa ngắn < 0,3 m) không thành ranh | Hoàng Yến tiền phòng WC + hốc trước WC thành một mặt 4,46 m² | ranh cửa `DoanCua`: block cửa có cung + nét cánh ⇒ đường cánh đóng (vuông góc nét cánh) ở mép khung sau bản lề, kéo hai đầu tới khối / cầu ≤ 0,45 m; cửa nằm trong / sát (≤ 0,1 m) cầu thì bỏ. Lấy phương theo nét cánh, không theo đầu cung (cung ellipse trong block méo ⇒ đường xiên 3–5 cm) |
| 35 | Luật 5 hợp dải chỉ chạm cạnh (như bẫy 27) | Hoàng Yến V16 không nhập được dải miệng hốc | lấn 1 mm vào vùng nhận ở mọi chỗ hợp dải (luật 5, 8a, 8b) |
| 36 | Nhận "hốc" (luật 8b) quá rộng | V4 Hoàng Yến (lối 4,45 m) nhập dải phải; sảnh vào ngoài nhà karaoke HA1 10,46 m² (miệng 0,65 m, dài 5,2 m) nhập dải trái ⇒ vùng tràn khỏi khung, bị bỏ cả | hốc: miệng ≤ 3 m (ô > 3 m là lối đi, bẫy 29), mở TRỌN một phía (bề ngang dọc miệng ≤ 1,1 × miệng), không chữ, mọi miệng không cửa chỉ ra hành lang đó, nhỏ hơn hành lang, ở `rai_phong` không là phần của vùng khác lớn hơn |
| 37 | Bỏ nắp 2 nét thẳng hàng cạnh khối khác ("góc chữ L") | HA2 T2 mất 2 hành lang, karaoke L1 mất 2 vùng, nhà phố P.101: cửa sát chỗ giao tường nhìn cục bộ giống góc L | KHÔNG bỏ: nắp góc L bắn tia không chạm gì trong 15 m thì tự không có cầu (đã thử rồi xoá `GocL`, 14/12). Từ 16/12 chỉ còn ngoại lệ hẹp 9 (g): nắp ở góc chữ L nhìn sang mặt tường chạy suốt, giữa trống hẳn (bẫy 69, 71–75) |
| 38 | Bước bỏ vùng trùng lấy một điểm trong sát biên | karaoke HA1 dải trái 47,52 bị xoá vì điểm rơi vào dải cầu hành lang vừa nhập | chỉ bỏ vùng khi vùng nhập nó lớn thêm ≥ 90 % diện tích của nó |
| 76 | Phân biệt lan can với tường bằng TÊN layer | xref tên có chữ TUONG làm mọi layer của nó, cả `NET THAY`, thành layer tường: lô gia nhà phố 5,30 m² bị coi là phòng | so hatch: tường tô hatch, lan can / tường thấp để trống (`LaLoGia`, 24/12) |
| 77 | Tin rằng `Doan`, `NetPhu` có đủ nét | lượt chỉ-tường không đọc polyline kín dày trên 90 mm ở layer thường: khối cứng có khối mà cách cũ không có nét, mép ngoài lô gia thành "không nét" | không có nét ở mép thì vẫn xét là lan can thấp, so với hatch quanh mặt |
| 78 | Đầu tường vẽ hatch đi về nhiều lượt | `HopVongCham` triệt tiêu theo tập cạnh: 3 xuôi 2 ngược bị xoá sạch, vòng hở, khép chéo qua phòng (P.101 lửng có cạnh xiên) | triệt tiêu theo từng cặp, phần lẻ giữ (24/12) |
| 79 | Mẫu tay vẽ trên layer 0 nằm sẵn trong bản vẽ thử | nét mẫu trùng mép tường ghép với nét ngưỡng cửa thành "tường 2 nét": cùng mặt bằng mà bản chép có mẫu ra khác (P.103 IoU 0,90) | hai nét ngang ô cửa đi trùng đường cửa đóng là ngưỡng (`ThemTuong2Net`); so hai bản chép thì kiểm nét mẫu trước |
| 80 | Hỏi `CoCuaO` ở cửa lùa có một má là mặt tường | `CauMo` tắt nên trả lời "không cửa", dải bên kia bị nhập vào phòng | gọi `LaCuaSo(n, q.ToList(), true)` trên BẢN CHÉP của cầu, để không đổi kết quả đã nhớ |
| 81 | Mặt hẹp `PhongThat` bỏ thì mất im lặng | khối cứng: hai mặt cách nhau bởi cầu dày bằng tường nên `GopHai`, `GopMatNho` không gộp được; dải 1,2 m có đầu báo duyệt biến mất, không dòng nào nói | `DaiHep` xét lại, phần còn lại in `bo_mat_hep=`; mọi mặt bị bỏ phải có dòng lý do |
| 82 | Dựng hatch thử bằng `entmake` viết từng cạnh (72 . 1) | trả nil, ca thử không có hatch mà vẫn chạy | dùng đường biên polyline (92 . 3) |
| 83 | Ô bậc thang vẽ polyline kín đọc là dải tường | karaoke tầng 2, thang thoát ngoài nhà 11 ô 1000 x 250: hai ô đầu dãy bắc cầu 11,7 m qua sân ⇒ vùng giả 26,32 ngoài nhà, kéo theo "lối đi hẹp" 5,76 | `OBac`: từ 3 ô kề cạnh dài thì không làm nắp (24/12) |
| 84 | Mép tay vịn / cốn thang cách bậc đầu 50 mm chen vào khe bậc | nhà ở xã hội tầng 2: khe 280 còn 230 + 50, nét tay vịn ghép với bậc kề thành "tường" 1,2 m, bắc cầu sang tường đối diện, chiếu nghỉ 4,9 thành vùng; hai buồng cùng mẫu không sao, nghi do chấm tròn đường đi che mất cặp nét (chưa chứng minh) | bỏ ở mức MẶT (`LaChieuNghi`, 26/12): ô không chữ sát dãy bậc, miệng không cửa đều mở sang mặt có bậc không thành vùng. Đã thử ở mức nét (nét ngang trong lòng vế không ghép với bậc) rồi rút: vách 50, 100, 200, 220 của kho gầm thang có mặt rơi đúng vị trí bậc cũng bị xoá, vùng kho trùm bậc, không dấu soát. "Không có cửa trên biên" không dùng được: chiếu nghỉ mang chính cửa của buồng thang; cửa sang hai phòng là sảnh (cửa ra ngoài nhà không có mặt nên không đếm được). Khe tường vẽ hở dưới 0,6 m không phải miệng: phòng thật sau vách cuối vế thang từng mất vì khe 30 mm |
| 85 | Hốc vào hành lang chữ L không chữ còn là vùng riêng | nhà ở xã hội tầng 2: hộp bao hành lang 57 x 9,2 m nên `LaHanhLangKhoi` sai, `Hoc8b` không chạy; bóng đầu tường (`CauMo` tắt) về vùng nhỏ hơn nên luật 6 cũng không tới | `HinhHanhLang` trong `NhapDaiMo`; chỉ nhận hốc (26/12); hành lang nối hành lang: bẫy 86 (27/12). Miệng không cửa chưa đủ là hốc: buồng thang hở, hốc lavabo đã bỏ cũng vậy ⇒ loại hốc có bậc (nét, ô kín: từ 0,7 m mọi hướng, 0,6–0,7 m chỉ khi song song miệng), hốc chứa điểm `KhongRai`, lô gia lan can. `KhongRai` không được lấy mọi phòng đã bỏ: "khu WC", "sảnh thang máy" là lý do bỏ tạm của ô không chữ, chính `Hoc8b` đưa ô đó về hành lang (Hoàng Yến, hốc trước cửa WC); lý do "WC" cũng có khi chỉ đoán theo hình kín 0,25–0,9 m (ghế chờ, chậu cây) ⇒ WC tính theo chữ, thiết bị nhận ra hình. Khung cửa sổ cũng là cặp nét < 80 mm như lan can (trong 0,25 m có từ 4 nét song song, hoặc 3 nét cách đều, là cửa sổ; lan can hai nét cộng mép sàn cũng đủ 3 nét nhưng lệch); tủ có ngăn 300 mm cũng cách đều như bậc (ngăn tủ ngắn, sâu tới 0,6 m; thang có vế chạy dọc hành lang thì bậc cũng vuông góc miệng nên phải xét cả chiều dài) |
| 86 | Hai hành lang chung ô mở không cửa vẫn là hai vùng | nhà ở xã hội tầng 2: có đúng một cầu chung cho hai mặt, nhưng `NhapDaiMo` chỉ hỏi miệng ≤ 3 m (miệng 4,5 m bị bỏ qua) và `Hoc8b` trả 0 khi hành lang lớn chỉ nhận theo `HinhHanhLang` (miệng 1,6 m) | `MiengHanhLang` nhớ miệng trước khi nhập sảnh thang máy, điều kiện hai bên đều `LaHanhLangNhieuCua` (giữ bẫy 29); `HopHanhLang` hợp vùng ở bước cuối, sau khi chọn cách (27/12). `LaChuHanhLang` nhận cả chữ SẢNH, LOBBY: hỏi "có phải hành lang" thì phải loại chữ SẢNH trước. Dựng ca thử miệng rộng: hai góc phải là tường liền một nét kín hình L và cột ở góc, vẽ rời từng ô chữ nhật thì cầu rơi chỗ khác, bản cũ cũng ra một vùng. Cầu của góc chữ L vẽ hở phủ cả ô góc trong bề dày tường, nét tường ở đó không phải vật trong miệng: cắt cầu theo phần hai mặt cùng giáp (`MiengChung`) rồi mới xét nét (26/12). Bài học: ghép vùng trước các bước lọc thì mọi bước sau xét sai hình (hai nhóm bậc thành buồng thang, hốc và sảnh thang máy mất vùng); nhớ chỗ nối, hợp ở cuối. Vùng đã hợp nằm sẵn trên bản vẽ mà quét lại (layer vùng đang tắt nên không nằm trong tập chọn): `TheoVungCoSan` so từng khúc nên vẽ chồng, có khi cả hành lang; phải hỏi TỪNG khúc "đã có vùng vẽ sẵn phủ quá nửa chưa", khúc chưa có thì vẫn vẽ (27/12). Đừng hợp các khúc trước rồi mới so: vùng vẽ tay chỉ có một khúc mà lấn qua miệng thì khúc kia mất vùng. Hợp hai vùng đã làm gọn mà toạ độ lệch 0,01–0,5 mm: `BoolVung` với sai số nối 2 mm thì hụt vòng, dùng 1e-6 m rồi mới `BoThangHang` 2 mm |

## 5. Khi AI tự vẽ vùng (spec / MCP) — làm như plugin
- Dùng thao tác có sẵn: `vung_tu_dong` `"cach":"khoi"` (bấm điểm từng phòng, luôn truyền `hop` = khung tầng; có `canh_bao` thì thêm `hop` rồi chạy lại), `rai_phong` `"cach":"khoi"` 2 bước (bước 1 chỉ vẽ vùng, DỪNG chờ
  người dùng duyệt, gọi lại mới rải). Không tự vẽ polyline vùng bằng tay theo nét khi thao tác trên đã làm được.
- Sau khi vẽ: `doc` `gi:"vung"` kiểm (a) không vùng nào chồng vùng khác, (b) không vùng trong WC / thang / ô X, (c) hành lang tách đoạn thẳng,
  (d) phòng có nhãn S= lệch > 1 m² thì soát bằng bấm điểm như mục 2 bước 5, (e) `khep_dai` (cầu > 6 m) thì báo người dùng soát.
- Gói spec ≤ 75 s: một tầng một gói, khung sát tầng.

## 6. Còn mở / chờ người dùng chốt (cập nhật mỗi lần train)
- TRAIN vòng 2 (12/12 tối, người dùng sửa DWG khung "Train" trong `12_KET_QUA/KHOI_CUNG_12_12/dxf/`). Hoàng Yến (khung Train lệch +54966,1 / 0):
  (a) V3 / V4: máy cắt hành lang ở đầu tường (mặt x 1558031 / 1558231, đầu y 279210) bằng HAI tia, mỗi mặt một tia ⇒ dải 200 mm (0,89 m²) không
  vùng; người dùng gộp dải vào V4 (30,56 ⇒ 31,45), V3 giữ 129,61 ⇒ đường cắt hành lang là MỘT đường, dải dưới đầu tường về một bên. Người dùng
  hỏi gộp V3 + V4 thì rải có đúng không: trả lời GIỮ 2 vùng (chữ L một lưới thì nhánh này lệch tim nhánh kia; người dùng đặt 4 báo khói dọc tim,
  3 ở V3, 1 ở V4 tại ô giao). (b) V16: máy 112,81 (mép trái x 1534031 nối đầu vách WC) ⇒ người dùng 115,11: thêm 2 hốc trước cửa WC
  (x 1533033..1534031, y 262710..263982 = 1,27 m² và y 260310..261339 = 1,03 m²); hốc không cửa ra hành lang ⇒ thuộc hành lang. Nguyên nhân máy
  bỏ hốc CHƯA tìm (14/12 tối: ĐÃ sửa, bẫy 33–36; máy V16 91,36 = 89,06 theo 8c + 1,27 + 1,03). 24 vùng khác trùng. Ảnh `12_KET_QUA/KHOI_CUNG_12_12/train/hy_noi_ss.png`, `hy_wc_ss.png` (đỏ máy, xanh người dùng).
  Đọc tiếp 14/12 (so bằng `train/so.py`, ảnh `train/np_t1_ss.png`, `ha2_t2_ss.png`):
  (c) Nhà phố T1 (khung TRAIN lệch +40097,4): người dùng lấy 9 vùng nut18, sửa 2 chỗ (hành lang trái cắt ở y 10942, bỏ khúc 10942..11342 sát
  thang; ô 5,43 mép trái 15616) ⇒ 9 vùng 107,05. Máy lệch vì LỖI trái luật đã chốt: tủ bếp / tủ lạnh / máy giặt (polyline kín layer
  `NA_07. THIET BI`, block MBTULANH, mb-sink) bị nhận là tường (P.104 14,38 / 19,18; P.101 3,83 / 8,30; P.giặt 2,73 / 3,71; luật 2 "nội thất không
  bao phòng"); khấc tường P.103 (mặt 10117 ⇒ 10315 tại y 6742) bị khép ngang phòng như đầu tường (luật 4) ⇒ P.103 14,03 / 21,11, mảnh dưới mất;
  ô 5,43 gộp P.102 (V4 20,84) vì cửa *U83 không có má tường; tường bao gen nước 100–200 mm không nhận ⇒ vùng ôm sát hộp X (10,17 / 9,85);
  thêm V6 5,30 không tên bên trái P.103 (người dùng không vùng).
  (d) Hoàng Anh 2 T2 (khung TRAIN lệch +98582,1): giữ 12 vùng máy (phòng 32,00 theo máy, nut18 30,50). Sửa: khu thang + ô thông tầng (X nét
  DASHDOT layer `19- TIM TRUC`, lan can 60 mm) gom 1 vùng 74,93 (máy 35,15 + mảnh 0,53: khép ngang từ đầu cột, bỏ khúc có thang và khúc dưới);
  hành lang chữ U 59,51 ⇒ 59,94: lấy bề dày lan can 60 mm (x 2165546..2165606) về hành lang.
  (e) Karaoke HA1 (mẫu tay 08/12): phòng khớp 0,01 m²; T1 mất hành lang trên 36,18 + phòng góc trên trái do `bo_ngoai_truc` (khung trục sai
  y 26951..35796); mẫu gom cả dải trái x 61561..65961 (sảnh vào, 4,4 × 15,2 m) thành 1 vùng 66,88, máy cắt theo tia hành lang (V2 27,28, đầu
  hành lang dưới nhập V3 34,56); bên phải 17,33 + phòng 9,52 gộp V1 24,10. L1: V1 107,36 méo (cạnh xiên), hành lang dưới 34,56 mất,
  `sanh_thang_bo_vun=3`, `bo_khu_khong_bao` 12,3, `bo_cum` 1.
  (f) Trường học: khung TRAIN đã chép nhưng chưa sửa vùng.
  ĐÃ CHỐT 15/12 (g)–(j) (hỏi kèm ảnh `12_KET_QUA/KHOI_CUNG_12_12/hoi_vong3/g.png` … `j.png`; luật ghi `phong_vung.md` khối cứng điểm 8 (f)–(j)):
  (g) "Tường thật, máy đúng. Tức là mảng tường nằm phía trên, phía hành lang hở 1 lỗ nên tôi không vẽ tường" (ảnh minh hoạ mặt cắt
      `07_CAD/04_KIEM_THU/file_cad_test/ảnh minh hoạ 1.png`) ⇒ khu X 73,71, HA2 T2 coi như 14/14.
  (h) "h1: không lấp. Lí do là vì nó là tường có nét hatch. Tôi đã train rồi mà. h2: Theo yêu cầu của tôi thì vùng rải phải sát mép tường, còn thang
      kia có mặt cắt. Tức là phòng này nằm dưới cầu thang (vẫn còn khoảng trống)=> Bạn phải lấp luôn qua sát mép tường" ⇒ theo mẫu tay 17,33 + 9,52.
  (i) "ranh lấy theo nét gần nhất của mũi tên thang (do khu này là tầng lửng hoặc thông tầng, nên ta phải lấy luật giống như Hoàng Anh 2). Khu thang
      này không rải, chỉ tầng lửng rải vùng vị trí đó (lí do xem lại train về sảnh)" ⇒ P.101 8,30, khu thang tầng 1 không vùng (L5 (b)).
  (j) "Không tách, gộp một vùng" ⇒ bếp 5,43 + P.102 15,00 là MỘT vùng (máy 20,83; còn 0,40 ở hốc cửa sổ).
  Câu gốc (14/12 tối 2, sau sửa 8d / 8c / bậc thang):
  (g) Hoàng Anh 2 T2 khu X: máy 73,71 dừng ở mặt dải hatch 200 mm y -464528..-464328 (layer `02 - TUONG HOAN THIEN`, nét THAY phía thang, nét
      TUONG phía hành lang trên) theo luật 1; khung Train ôm cả dải (74,93). Dải đó là tường thật hay dầm / mép sàn?
  (h) Karaoke HA1 T1 dải phải 17,98 / 17,33: làm gọn (người dùng 16/11, khấc < 1 m) lấp dải tường 0,2 m ở cửa FD1 và mép trên; phòng KT nước 6,12 /
      9,52: mẫu tay gồm cả thang CT2, máy khoét thang theo L7 (19/11). Giữ hai luật cũ hay theo mẫu tay?
  (i) Nhà phố T1 P.101: bỏ nét bậc khỏi tường thì P.101 hở sang khu thang x 23722..27441 (mặt 11,64) và mất vùng; khung TRAIN cắt ở x 23722,
      khu thang + phần dưới thang không vùng. Ranh x 23722 lấy theo nét nào (cốn thang / lan can?), khu đó là buồng thang?
  (j) Nhà phố cửa *U83 (ô 5,43 gộp P.102): ranh người dùng là đường x 19116 từ góc tường (19116, 7393) lên má trái cửa (19116, 8942): luật
      "kéo má cửa thẳng xuống góc tường đối diện" có đúng cho mọi bản không?
  Mã theo (g)–(j) (15/12 chiều): (g) XONG (`LamGonKhoi`, bẫy 52; karaoke T1 dải phải 17,33 khớp, nhà phố gen 9,85 khớp luôn); (h) XONG 15/12 chiều (2)
  (`ThangMatCat`, bẫy 53–54; karaoke T1 phòng KT nước 9,52 khớp ⇒ T1 14/14). Chưa: (i), (j). Thang nhà phố (i) là block layer `NET THAY`, KHÔNG có
  đường cắt zigzag (chỉ mũi tên "<" ở x ≈ 23722 và nét khuất `NET KHUAT` x 23816 = mép sàn lửng) ⇒ luật (h) không chạm nhà phố. Cần phân biệt (h) "thang có mặt cắt TRONG phòng (phòng KT nước: thang dọc tường phải, phòng nằm bên sườn thang, tường bao kín) ⇒ vùng
  phủ thang" với (i) "phòng mở ra KHU thang (nhà phố: thang nằm trong khoang riêng 3 mặt tường, phòng ở ĐẦU thang) ⇒ cắt ở nét bậc gần nhất, khu
  thang bỏ": đề xuất tiêu chí phòng ở sườn / ở đầu thang; nếu cả hai đều có đường cắt zigzag thì hỏi người dùng (câu (m), kèm ảnh khoanh) cùng (k), (l).
  (i) XONG 16/12 theo tiêu chí ĐỀ XUẤT (`phong_vung.md` 8 (i) "Cách máy áp"; `KhoangThang`, bẫy 56–60): nhà phố P.101 8,30 khớp, khoang thang 10,27
  không vùng; 7 bản khác không đổi vùng. Chờ câu (m) dưới.
  CHỜ NGƯỜI DÙNG (hỏi kèm ảnh khoanh như mục 2 bước 8):
  (k) (15/12, review) Cặp 2 nét mỏng 50–80 mm ở biên khu ô X: máy coi là LAN CAN (dải 8a, về vùng nhỏ hơn) khi bên kia là hành lang / vùng không
      tên; bên kia là PHÒNG CÓ TÊN (vd phòng ngủ cạnh buồng thang hở) thì coi là TƯỜNG, phòng dừng ở mặt phía mình (ca rv2: 16,65, không 16,99). Đúng không?
  (l) (15/12) Ô mở không cửa giữa phòng và buồng thang (bị bỏ theo nét bậc): dải tường trong ô đang về phòng theo luật 5 (ca A1 35,28; trước khi
      bỏ nét bậc khỏi tường: 35,04). Giữ, hay buồng thang là khác gian nên dải để ngoài?
  (m) (16/12) Luật (i) máy chỉ áp khi ĐỦ: mũi tên ở đầu vế sát phòng; MỘT nét khuất (mép sàn tầng trên) ngang khoang sát đầu đó; khoang ba mặt tường,
      không dấu X ⇒ ranh = nét bậc đầu mũi tên kéo tới hai tường, khoang không vùng (nhà phố P.101 8,30). Thiếu dấu hiệu (thang lên tầng trên bình
      thường, không nét mép sàn) thì giữ cũ (L7 khoét thang / buồng thang). Đúng chưa, có trường hợp nào khác cũng cắt như (i)? Hỏi kèm ảnh khoanh.
      TRẢ LỜI 22/12 tối: không dựa vào nét khuất, xem thang đi tới tầng mấy; khu thang bỏ ở mọi tầng thang đi qua (`cua_thang_khu.md` mục Thang).
  (n) (16/12 chiều) Nhà phố P.giặt: hộp gen 250 × 1100 ở góc trên phải (2 hình chữ nhật xref `gen nuoc` layer `NA_17. TEN PHONG`, X nét khuất) KHÔNG
      hiện khi in; khung TRAIN vẽ P.giặt phủ qua hộp (3,71), máy khoét theo L1 / `o_x_net_khuat` (3,26). Hộp này bỏ (vùng phủ qua) hay khoét?
      HẾT 24/12: phòng giặt không vùng ("phòng giặt không lấy vùng nha").
  (o) (16/12 chiều) Nhà phố V6 5,30 (sau P.103, cửa đi + cửa sổ từ P.103): mép ngoài x 2016..2116 là polyline kín 100 × 2550 layer `NA_02. NET THAY`
      (nét thấy, không hatch; tường khác đều hatch + layer `NA_01.TUONG`) ⇒ tường lửng / lan can ⇒ lô gia L7 (c), không vùng? Máy chưa có luật lô gia
      cho khối cứng (đề xuất: dải KHÔNG hatch nằm trên đường bao ngoài, hai đầu nối tường hatch ⇒ tường thấp; mặt sau nó không tên ⇒ lô gia, không vùng).
      LỜI ĐÁP 24/12 (bản thẩm duyệt không đặt đầu báo ở đó; "chỗ nào có đầu báo thì mới có vùng rải"): không vùng; đã có mã `LaLoGia`.
  (p) (16/12 chiều (2)) Hoàng Gia T2: kho 1,3 × 1,9 m = 2,66 m² sau cửa D2 cuối hành lang 1,4 m (không tên, không cửa sổ). Máy KHÔNG vùng vì ngưỡng phòng
      (rộng trung bình 2A/P ≥ 1 m hoặc ≥ 3 m²; hộp kỹ thuật hẹp bỏ). Phòng nhỏ có cửa như vậy có cần vùng (đặt đầu báo) không? (cửa x -46075..-44675, y 194661)
      LỜI ĐÁP 22/12 (bản thẩm duyệt của người dùng, trang 42): không phải kho mà là lối vào phòng 22,34 m², có 1 đầu báo trong ô ⇒ thuộc vùng phòng đó.
  ĐÃ CHỐT 14/12 (luật ghi `phong_vung.md` khối cứng điểm 8): dải hẹp có hành lang thì về hành lang, hai bên hành lang thì về vùng nhỏ hơn;
  mọi hốc không cửa ở miệng mở ra hành lang thuộc hành lang; dải đầu khối phòng LUÔN 1 vùng (như karaoke); tầng trên cùng có X + mái che
  ⇒ vùng ôm cả khu (luật 7).
  Người dùng hỏi thêm: gộp vùng hành lang có giúp tối ưu số thiết bị và rải đều (báo cháy + chữa cháy) không; Hoàng Yến có 4 đầu báo khói mẫu
  (block "báo khói" layer KC_KHUNG, tâm y 276960, x 1532231 / 1539931 / 1550131 / 1560331). Đã trả lời: GIỮ tách đoạn thẳng, tối ưu ở bước
  RẢI (đầu ở ô giao dùng chung, chia đều dọc tim); gộp không bớt thiết bị (mẫu: 4 đầu, tách đúng cách cũng 4) mà lưới hộp của vùng chữ L lệch
  tim một nhánh (V3 + V4 gộp: hàng rơi vào y 278397, lệch 1,4 m). Sprinkler (TCVN 7336 Bảng 1: ≤ 4 m nhóm 1–4.1; tới tường ≤ 1/2 theo 5.2.22)
  hành lang 4,5 m cần 2 hàng, báo khói 1 hàng (7568-14 5.9.1.1.2 / 5.9.1.1.4: ≤ 10,2 m, ≤ 5,1 m tới tường). Mẫu đạt; góp ý: hai khoảng
  10,2 m sát giới hạn, nên chia đều; đầu ở ô giao tới đầu trên V4 5,08 m (giới hạn 5,1). VIỆC MỚI cho `rai` hành lang: rải nối tiếp qua ô giao.
- Sảnh lớn có kho / phòng ở giữa (không phải hành lang): vùng có lỗ hay chia? Hiện mất vùng.
- Karaoke Hoàng Anh 1: T1 14/14 (15/12), L1 14/14 (16/12 tối, bẫy 69–70).
- Nhà phố T1 hành lang chính không ra vùng; trường học thiếu ≈ 620 m² so nut18 (hành lang bên / sân); Hoàng Gia, Karaoke SV, Hoàng Anh 2 T1 lệch số
  vùng — chưa soát. Ảnh + bảng: `12_KET_QUA/KHOI_CUNG_12_12/b4/TONG_HOP.md`; DXF (phiên `dxf-khoi-cung`): `12_KET_QUA/KHOI_CUNG_12_12/dxf/`.
- Luật 6 có thể nuốt kho nhỏ có cửa trượt không ký hiệu; khung ± 15 m có thể cắt phòng rất dài; chạy từng tầng nên luật ô X nhiều tầng chưa áp.
- Trường học: nhiều vùng cạnh xiên / tam giác ở dãy phòng phải và dãy dưới; Hoàng Gia T3 vùng V3 cạnh xiên (soát DXF 12/12) — nghi bẫy 1 / nắp xiên, chưa soát.
- DXF cho người dùng train: `12_KET_QUA/KHOI_CUNG_12_12/dxf/<ban>_khoi_cung.dxf` (layer `KC_VUNG` đỏ + `KC_CHU` 'V<số> m²', `NUT18_*` tím, `MAU_*` xanh,
  `KC_KHUNG`); người dùng chỉ chỗ sai theo bản + tầng + số V.
- Đổi mặc định PCCC_RAI sang khối cứng: CHỈ khi người dùng duyệt.
