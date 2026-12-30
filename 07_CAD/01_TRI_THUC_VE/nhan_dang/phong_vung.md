# Nhận dạng phòng, dựng vùng rải

Mã: `MatChon`, `CacMat`, `PhongThat`, `CumChinh`, `VungTaiDiem`, `LamGon` (`07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`); `PCCC_RAI` (`07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`); thao tác spec `vung_tu_dong` (`07_CAD/01_TRI_THUC_VE/TU_VUNG.md`).
Nét nào là tường: `tuong_cot.md`. Cửa, thang, khu bỏ: `cua_thang_khu.md`. Khoang dầm, vì kèo: `dam_khoang.md`.

Tư duy train, bẫy đã gặp, việc chờ chốt của mục này: `train_vung_khoi_cung.md` (đọc trước mỗi lần train).

## GIAN PHÒNG = KHỐI CỨNG (người dùng chốt 12/12 trên `04_KIEM_THU/file_cad_test/TESTVUNGGIANPHONG.dwg`) — THẮNG mọi luật dưới khi mâu thuẫn; mã: bước 0–4 XONG 12/12 (`vung_tu_dong` / `rai_phong` `"cach":"khoi"`, `07_KIEN_TRUC/cad/KhoiCung.cs`; ca file mẫu 2 × 20,655 m²; CHƯA là mặc định; kế hoạch `00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md`)
Nguyên văn: "1 gian phòng sẽ có cửa ra vào hoặc là 1 ô trống hoặc các cửa cuốn vv... Còn tường là 1 khoảng dày 200-100mm và có nét hatch thông dụng là
ANSI, cột là 1 cấu kiện chịu lực của công trình và thường hatch bằng nét solid (đôi khi cột nhô ra khỏi tường)". File mẫu: phòng KARAOKE V18 + WC chép từ
Hoàng Yến, 2 bản (cửa D1 / ô trống); vùng đúng 5,1 × 4,05 = 20,66 m² mỗi bản. Máy cũ (nut18) ra 21,58: dựng từ nét, nét mặt trong hở đầu ở má D1 nên
dải tường thông vào phòng, trong khi vòng hatch tường ở đó kín. Người dùng chọn hướng "nhận khối cứng trước" (cách kỹ sư đọc bản vẽ).
1. Phòng = khoảng sàn bao bởi KHỐI CỨNG: tường = dải dày (hatch ANSI thường gặp; mặc định nhận 80–350 mm; hatch kiểu khác hoặc 2 nét song song không
   hatch vẫn là tường nếu đúng hình dải; vách BTCT tô SOLID dạng dải dài là tường); cột = khối nhỏ hatch SOLID (có thể lồi khỏi tường); vách, kính, lan
   can (luật cũ). Nhận theo HÌNH, không theo tên layer (file mẫu: nét tường layer `YQ_DIM`, block cửa layer `tuong`).
2. KHÔNG bao phòng: cánh / cung cửa, thẻ, kích thước, chữ, nội thất, ngưỡng, nét lạ trong ô cửa. Chúng chỉ là bằng chứng có cửa.
3. Ô mở (cửa đi, ô trống, cửa cuốn, cửa kéo, cửa sổ) đóng bằng đoạn thẳng nối 2 má theo mặt tường phía phòng. Má lấy theo đầu dải tường (vòng hatch
   kín), không cần nét bịt đầu tường.
4. Hai đầu tường thẳng hàng đối nhau: KHÉP HẾT, mọi độ rộng ("trước mắt là khép hết đi"). Đầu tường nhìn sang MẶT tường vuông góc (cửa sát góc, đầu
   vách ra hành lang, một mảng tường trống 1 bên > 6 m): LUÔN khép theo phương tường, tách 2 vùng ("luôn khép, tách ra làm 2 vùng trong và ngoài, cứ có
   tường là vậy"; mảng tường trống 1 bên: "giống như C"). Khép dài > 6 m ghi cảnh báo để người dùng soát. Đầu tường ở góc chữ L: 9 (g).
5. Dải bề dày tường nằm trong ô mở: hai bên là MỘT gian phòng ⇒ nhập dải vào 1 trong 2 vùng (mặc định vùng lớn hơn); "1 bên là hành lang và 1 bên gian
   phòng thì chia như hình C" (dải không thuộc vùng nào, như D1, Dw của file mẫu). Hai bên khác tên phòng hoặc có cánh cửa: coi là khác gian.
6. Giữ: cột lồi kẻ thẳng theo mặt tường (28/11); cột giữa phòng bỏ qua; WC không vùng; phòng kín không lối vào không vùng (05/12); mảnh < 2,5 m² không
   tên do khép sinh ra (tiền phòng) nhập phòng kề (10/12).
7. Cách máy làm thêm (bước 4, 12/12, Hoàng Yến; luật người dùng đã chốt, chỉ là cách áp vào khối cứng):
   (a) Vách 2 nét mỏng 50–80 mm (vách WC Hoàng Yến 50 mm) cũng là khối cứng khi CÙNG PHƯƠNG (≤ 2°) với tường dày đã có; nắp má cửa bề ngang từ
       40 mm. Không hạ chung ngưỡng 80 mm: nhà phố có cặp nét hatch nổ / nội thất xiên 50–80 mm thành tường giả (P.104 cạnh xiên 13,67).
   (b) Hành lang vòng quanh khối phòng giữa (luật VONG `vung_diem_nut.md` mục 5, hành lang gấp khúc tách đoạn thẳng mục 8b dưới): mặt hành lang
       (chữ HÀNH LANG / CORRIDOR ngoài khối, hoặc dải vòng ≤ 3 m; chỉ chữ SẢNH thì phải là dải ≤ 3 m — sảnh lớn có kho giữa không chẻ, hiện chưa
       ra vùng vì mặt chứa phòng bị bỏ: chờ luật vùng có lỗ) bao cụm khối có phòng; tia ra bỏ qua cột ⇒ kéo hai cạnh dài của khối giữa ra tới tường: hai dải dọc cạnh
       dài liền, hai đầu là sảnh / lối nối riêng (Hoàng Yến: hành lang trên 129,61, dưới 112,81, sảnh 48,98, lối nối 1,35 m 13,09). PCCC_RAI không
       gộp lại hai mảnh qua đường cắt này.
   (c) Ô mở "có cửa" khi các cánh / hộp cửa (hợp lại, cửa 2 cánh) phủ ≥ 60 % bề rộng ô; cánh cửa WC ở tường vuông góc sát ô không tính (VIP 08: ô trống 1,9 m sang tiền phòng
       2,28 m² ⇒ 30,78 + dải 0,19 + 2,28 = 33,25 đúng nhãn).
   (d) PCCC_RAI / rai_phong: nhập dải ô mở (luật 5) và mảnh nhỏ (luật 6) SAU bước làm gọn, như vung_tu_dong. Mảnh chỉ nhập MỘT phòng kề (lớn
       nhất), không để hai vùng chồng nhau (review bước 4).
8. Người dùng chốt 14/12 (train vòng 2 trên DWG khung "Train": Hoàng Yến, nhà phố, Hoàng Anh 2, karaoke HA1; chi tiết
   `nhan_dang/train_vung_khoi_cung.md` mục 6), THẮNG luật 5 và 7(b) khi mâu thuẫn. Mã 14/12 (`KhoiCung.cs`): (a) bóng đầu tường về vùng NHỎ hơn
   (`Dai8a`), (c) khi dải đầu khối rộng ≥ 3 m (`CatVongHanhLang`), (e) nội thất theo layer, nắp lòi ở khấc (`TuaMat`), không áp
   `bo_ngoai_truc`; 14/12 tối: (b) hốc (`Hoc8b`: miệng không cửa ≤ 3 m, mở trọn một phía, không chữ, chỉ mở ra hành lang đó), cửa không má là ranh
   (`DoanCua`: đường cánh đóng ở mép khung, kéo tới khối ≤ 0,45 m); 14/12 tối (2): (d) khu ô X (`GopKhuX8d`: vùng chứa tâm ô X không tên phòng, không hành lang, ≥ 1/2
   trong hộp ô + vùng kề qua cầu không cửa / vách mỏng, ≥ 1/2 trong hộp ô hoặc có nét bậc, không tên phòng, không hành lang), lan can < 80 mm ở
   biên khu ô X là dải 8a (`n.LanCan`; vách WC / thạch cao 50–80 mm giữa hai phòng vẫn là tường, review 15/12),
   nét bậc thang không là tường (`BacThang`), buồng thang theo hộp nét bậc ≥ 1/2 vùng bỏ, cầu bóng trong dải 8c bỏ (`Dai8c`), nắp lõm khung cửa
   (`TimNap` thử ngoài mép xa nhất); 15/12 chiều: (g) dưới (`LamGonKhoi`: làm gọn không lấp khối dải / cầu, nối ở đầu cạnh ngoài, hợp mặt gốc);
   (h) dưới (`DuongCatThang` + `ThangMatCat`: đường cắt zigzag ⇒ bậc, cốn trong hộp vế không là khối, chân thang là ranh, L7 không khoét; CHỈ khi
   phòng ở sườn thang: một bên vế có ≥ 0,6 m sàn trống có tường bao; buồng thang / khu thang hai bên kín giữ như cũ, luật buồng thang ≥ 50 % vẫn bỏ);
   16/12: (i) dưới (`VeThang` + `NetDocVe`: nét dọc vế không ghép tường; `KhoangThang`: ranh nét bậc đầu mũi tên, khoang không vùng; Defpoints
   không đọc; tiêu chí ĐỀ XUẤT, chờ câu (m)); 16/12 chiều: 9 dưới (cửa sổ là ranh ⇒ (j) bếp + P.102 20,42; bậc 3 nét; đọc nét block thiết bị / block động; (d) khung cửa không thuộc vùng nào, (e) không gộp dải qua cửa, (f) chữ tên nhiều dòng); 16/12 tối: 9 (g) nắp không tự do không bắc cầu (`DauVui`), (h) bề rộng dải đầu khối đo cả giữa hai làn ⇒ karaoke L1 14/14 (trường học đổi theo, ĐÃ soát 21/12: `rai_phong` vẽ 43 ⇒ 38 vùng; 7/7 kết luận ĐÚNG được `cad-review` đồng ý; hành lang 55,4 mất, người dùng chốt "Không cần vùng"; mảnh nửa vế thang 5,41 ⇒ 5,79 là lỗi máy (q), chưa sửa):
   (a) Dải hẹp giữa 2 vùng mà không phải tường (bóng đầu tường khi cắt hành lang, bề dày lan can / vách kính mỏng) KHÔNG để hở: có hành lang
       thì nhập về hành lang ("Hoàng Anh 2 thì về hành lang"), hai bên đều là hành lang thì nhập vùng NHỎ hơn ("Hoàng Yến thì nhập về bên nhỏ
       hơn"). Đường cắt hành lang là MỘT đường.
   (b) Hốc mở ra hành lang, miệng hốc không có cửa ⇒ thuộc hành lang, MỌI độ sâu ("cửa mở ra hành lang mà nên nó thuộc hành lang chứ sao lại
       bỏ cái hốc này"; Hoàng Yến 2 hốc trước cửa WC nhập V16).
   (c) Dải đầu khối phòng giữa (không tường ngăn, nối hành lang trên với hành lang dưới) LUÔN là MỘT vùng; hành lang dừng ở mép khối phòng
       ("luôn như karaoke": karaoke HA1 T1 dải trái 4,4 × 15,2 m = 66,88 m²). Hoàng Yến đổi theo: V3, V16 dừng ở x 1552981, dải phải gồm V20 +
       hai đầu hành lang.
   (d) Tầng trên cùng có ô X (thông tầng) + thang, phía trên là mái che ⇒ vùng ôm cả khu ("rải vùng tại vị trí dấu X cao nhất"; Hoàng Anh 2 T2
       73,71 m², dừng ở mặt tường có lỗ mở phía hành lang theo (f) 15/12) — luật 7 ngày 07/12 áp cả cho khối cứng; tầng dưới vẫn bỏ ô X.
   (e) Không đổi luật, chỉ là lỗi máy phải sửa: nội thất (tủ bếp, tủ lạnh, máy giặt: polyline kín / block thiết bị, layer kiểu `THIET BI`) không
       bao phòng (luật 2); khấc đổi bề dày tường không phải đầu tường (không khép theo luật 4); tường bao gen / hộp kỹ thuật 100–200 mm là khối
       cứng; cửa đi giữa 2 khoảng là ranh dù không có má tường; luật cũ PCCC_RAI (`bo_ngoai_truc`, buồng / sảnh thang) không được bỏ vùng đúng.
   Người dùng chốt 15/12 (train vòng 3, hỏi kèm ảnh khoanh `12_KET_QUA/KHOI_CUNG_12_12/hoi_vong3/*.png`; câu hỏi ở `train_vung_khoi_cung.md` mục 6):
   (f) Câu (g): tường 2 nét KHÔNG hatch vì có lỗ mở ở cao độ mặt cắt (mảng tường phía trên tới trần; ảnh `07_CAD/04_KIEM_THU/file_cad_test/ảnh minh hoạ 1.png`:
       hành lang tầng 2 ngăn sảnh thông tầng bằng tường có lỗ) VẪN LÀ TƯỜNG, vùng dừng ở mặt tường ("Tường thật, máy đúng. Tức là mảng tường nằm phía trên,
       phía hành lang hở 1 lỗ nên tôi không vẽ tường"). Hoàng Anh 2 T2 khu X = 73,71 (máy đúng; khung Train ôm dải 200 mm là vẽ dư).
   (g) Câu (h1): làm gọn (khấc < 1 m) KHÔNG lấp tường có hatch, mép vùng luôn sát mặt tường ("không lấp. Lí do là vì nó là tường có nét hatch. Tôi đã train
       rồi mà": 25/11 "hành lang phải bao kẹp sát tường", 07/12 (8) "mép vùng phải sát mặt tường"). Karaoke HA1 T1 dải phải 17,33 (máy 17,98).
   (h) Câu (h2): thang vẽ có mặt cắt nằm trong phòng, phòng ở dưới thang (gầm thang còn khoảng trống) ⇒ KHÔNG khoét thang (ngoại lệ L7 khoét thang), vùng
       phòng phủ qua phần thang tới sát mép tường ("thang kia có mặt cắt. Tức là phòng này nằm dưới cầu thang (vẫn còn khoảng trống) => Bạn phải lấp luôn qua
       sát mép tường"). Karaoke HA1 T1 phòng KT nước 9,52 gồm thang CT2 (máy 6,12).
   (i) Câu (i): phòng mở thẳng ra khu thang không tường ngăn, khu thang thuộc tầng lửng / thông tầng ⇒ ranh phòng theo nét GẦN NHẤT của mũi tên thang; khu
       thang không vùng ở tầng này, vùng đặt ở tầng lửng tại vị trí đó (L5 (b) dưới, "lí do xem lại train về sảnh"). Nhà phố T1 P.101 8,30 cắt ở x 23722.
       [Câu (m) TRẢ LỜI 22/12 tối: xem thang đi tới tầng mấy, bỏ khu thang ở mọi tầng thang đi qua (`cua_thang_khu.md` mục Thang). Ranh và khoang không vùng như
       dưới giữ nguyên; điều kiện (4) một nét khuất không phải bằng chứng "phía trên trống", chỉ còn để phân biệt với kho dưới thang. Muốn bỏ hay nới (4) phải
       chấm lại 8 bản và ca Hoàng Anh 2 T1 CT3.]
       Cách máy áp (16/12, đề xuất của Claude; mã `KhoiCung.cs` `VeThang`, `KhoangThang`):
       chạy từng tầng nên máy không thấy ô X tầng trên; nhận "khu thang dưới khoảng thông tầng" khi ĐỦ cả: (1) vế = dãy ≥ 4 nét bậc (`BacThang`); (2) mũi
       tên ở MỘT đầu vế (≥ 2 nét ngắn 0,05–0,4 m xiên 15–75° so phương vế, hai chiều xiên, trong bề ngang bậc, cách nét bậc đầu ≤ 0,5 m) = đầu trên;
       (3) nét bậc đầu trên kéo hai phía theo phương bậc chạm khối cứng (≤ 6 m) và phía ngoài đầu trên là sàn trống (phòng mở thẳng ra khu thang);
       (4) có MỘT nét đứt (nét khuất mép sàn tầng trên) song song nét bậc, cách nét bậc đầu trên ≤ 0,5 m, phủ ≥ 80 % ranh, và trong 1,5 m quanh
       đầu trên không có nét đứt nào khác ngang khoang (nhiều nét = bậc vẽ khuất phía trên kho dưới thang: Hoàng Anh 2 T1 CT3; trục kéo quá ranh 0,4 m bỏ qua); (5) khu thang là khoang: từ ranh vào theo phương vế chạm tường trong (dài vế + 1,5 m), giữa khoang hai phía chạm
       tường, không có dấu X (ô X = tầng trên cùng của khoảng thông tầng: luật 8d / L5 (b) giữ vùng). Đủ ⇒ ranh = nét bậc đầu trên kéo tới hai tường
       (như ranh cửa), mặt chứa vế (khoang) không vùng ở `rai_phong` / PCCC_RAI (`bo_khoang_thang`); bấm điểm vẫn ra mặt khoang. Thiếu một dấu hiệu
       thì giữ như cũ (L7 khoét thang / buồng thang). Kèm: nét DỌC vế nằm hẳn trong bề ngang bậc (đường đi, nét giữa vế; cách đầu bậc ≥ 0,15 m, không
       chạy quá đầu vế 1 m; vế chỉ gồm bậc dài 0,3–3 m) không ghép tường 2 nét (nhà phố: đường đi y 12692 + mép vế cách 350 mm thành tường giả, cầu từ đầu "tường" cắt ngang P.101).
   (j) Câu (j): hai khoảng thông nhau không tường ngăn (bếp 5,43 + P.102 nhà phố; cửa *U83 ở tường hành lang) ⇒ MỘT vùng, không kéo má cửa để tách ("Không
       tách, gộp một vùng"); đường x 19116 trong khung TRAIN bỏ. Máy 20,83 đúng cách; đích 20,43, lệch 0,40 ở hốc cửa sổ phải / dưới P.102 (xét theo (g) và luật 2 05/12).
9. Cách máy áp thêm (16/12 chiều, nhà phố T1 việc (4); luật đã chốt, chỉ là cách nhận theo hình; mã `KhoiCung.cs`):
   (a) Ô CỬA SỔ / VÁCH KÍNH là RANH như ô có cửa (luật 2 05/12; 8a(1) 07/12 "cửa sổ / kính: ≥ 3 nét song song trong bề dày tường"): ô nối 2 đầu tường thẳng
       hàng có ≥ 3 vị trí nét liền song song phương ô nằm trong bề dày ô, mỗi vị trí phủ ≥ 30 % bề rộng ô ⇒ dải bề dày không nhập vùng nào (mép vùng ở mặt
       trong), mảnh nhỏ / khu ô X không gộp qua. Nhà phố: cửa sổ trượt `*U69` (bếp + P.102; nét x 23716 / 23756 / 23776 / 23816), cửa sổ `*U73` (P.103 – V6).
   (b) BẬC 3 NÉT (L8 (a)): ĐÚNG 3 nét liền song song cách đều 0,2–0,35 m (khe lệch ≤ 15 mm), dài bằng nhau (± 50 mm), đầu thẳng hàng, hai đầu chạm khối cứng
       (cắt ngang trọn lối giữa hai tường) ⇒ bậc, không ghép tường 2 nét; ranh = nét ngoài cùng THẲNG HÀNG MẶT TƯỜNG kề (mặt tường chạy tiếp ra ngoài lối
       đúng theo nét đó ≥ 0,3 m: mặt của khoảng lớn), dải bậc về phía kia (ô nhỏ). Cả hai nét ngoài hay không nét nào thẳng hàng mặt tường ⇒ giữ như cũ
       (chưa biết mặt lớn). Nhà phố P.giặt: nét y 10442 / 10702 / 10962, ranh y 10442 = mặt tường hành lang. 2 nét: vẫn là tường 2 nét (luật 1, chưa phân
       biệt được bằng hình); ≥ 4 nét: thang (`BacThang`).
   (c) ĐỌC NÉT: block đặt trên layer nội thất / thiết bị vẫn lấy HATCH (tường, cột tô) và nét layer tường (tên có TUONG / WALL) bên trong (thang máy nhà
       phố layer `THIET BI` chứa cột góc + vách giếng: thiếu thì đầu tường 2 nét x 18916 bắn cầu cắt ngang hành lang phải 8,96, giếng hở nuốt hành lang);
       nét / polyline khác trong block đó (bàn ghế: trường học đọc cả thì mỗi lớp mất ~8 m²) và nét con layer 0 (nhận layer block) vẫn bỏ. Block động: nét ở trạng
       thái ẩn không đọc (cánh cửa ở các góc mở khác nằm cả trong định nghĩa block ⇒ "cánh dọc cả hai đầu cung", mất đường cửa: nhà phố 13/13 cửa). Ranh
       cửa không má (8e) đi qua BẢN LỀ = mặt cánh đóng phía cánh mở (nhà phố `*U49` người dùng cắt ở y 10942; khung 100 mm sau bản lề thuộc phía kia).
   (d) KHUNG / NGƯỠNG CỬA KHÔNG THUỘC VÙNG NÀO (16/12 chiều, luật 5 "có cánh cửa: dải không thuộc vùng nào, như D1, Dw file mẫu" áp cho cửa không má;
       khớp CẢ HAI bản người dùng train): phía cánh mở vùng dừng ở bản lề (c); phía kia vùng dừng ở mặt khung / ngưỡng xa nhất của block cửa (phần block
       lùi sau đường bản lề 20–250 mm, đo trong bề rộng cánh). Nhà phố `*U49`: hành lang (phía cánh mở) cắt ở bản lề y 10942; Hoàng Yến cửa WC Dw (cánh mở
       vào WC, bản lề y 264075, ngưỡng 263985..264075): hốc dừng ở 263982 như khung Train (ranh chỉ qua bản lề thì hốc lấn ngưỡng, V16 91,36 ⇒ 91,53).
       Cửa 2 cánh như vậy (karaoke SV hành lang – sảnh trái). Dải khung giữa hai đường là mảnh < 1 m², không thành vùng.
   (e) GỘP HAI DẢI (PCCC_RAI bước gộp ô nhỏ, luật 21/11 "hành lang + hành lang ⇒ một"): không gộp qua ô cửa có ký hiệu cửa (26/11, 30/11 "cửa tại hành
       lang thì mới phân vùng"). Phòng chữ L hẹp (2A/P ≤ 2,5 m) bị coi là dải: Hoàng Gia T4 phòng 26,38 (nhãn 26,4) gộp hành lang qua ranh cửa thành 43,34.
   (f) CHỮ TÊN PHÒNG (luật 23/11 "mặt con khối WC không chữ mới bỏ", L8): nhãn nhiều dòng ("PHÒNG NGỦ (S = 16.4m²)" / "Diện tích vật dụng…" / "Số lượng…" /
       "Mật độ…") xét DÒNG ĐẦU có chữ (dòng đầu mã VNI, dòng sau Unicode: bỏ dấu từng dòng); MText khung cao cố định (Hoàng Gia: khung 15,2 m, chữ thật
       1,7 m, TopLeft) lấy tâm theo chiều cao chữ thật, không theo hộp khung (tâm hộp lệch 6,5 m sang phòng dưới). Hoàng Gia T3 thêm 6 phòng ngủ có vùng.
   (g) ĐẦU TƯỜNG PHẢI LÀ ĐẦU TỰ DO (8e "khấc đổi bề dày không phải đầu tường", luật 4; 16/12 tối, karaoke HA1 L1): nắp dải tường KHÔNG bắc cầu khi
       (1) một góc nắp LÕM: sát cạnh bên dải, ngay ngoài nắp, có tường khác chạy tiếp mặt bên đó (≥ bề ngang nắp và ≥ 0,15 m) = khấc của tường dày hơn
       (mẩu tường 100 × 200 giữa cột và cửa ở góc trong chữ L: "nắp" là mặt tường ngang, cầu 9,8 m dọc mặt tường đứng chẻ dải trái 23,96 thành 12,18 + nửa);
       hoặc (2) cả hai cạnh bên ngay sau nắp đều nằm trong tường khác = tường vẽ XUYÊN qua tường kia, nắp nằm trên mặt xa (tường VIP 14 / 15 hatch xuyên qua
       tường hành lang: cầu cắt ngang hành lang trên, vòng hành lang thành chữ C nên không cắt vòng, V1 106,45). Một góc phẳng + một góc lồi (tai má cửa
       cùng mép: Hoàng Yến đầu tường V4) vẫn là đầu tường. Chỉ xét khối dải (tường hatch / polyline / cặp 2 nét; khối dải dựng từ cặp nét không phải tường,
       như lan can chiếu nghỉ, cũng tính: máy không phân biệt), không xét cột (cột lồi giữ như cũ).
       GÓC CHỮ L Ở Ô MỞ (viết lại 22/12)
       LỜI NGƯỜI DÙNG (máy và AI không tự đổi):
       - 12/12 (luật 4): hai đầu tường thẳng hàng đối nhau "khép hết", mọi độ rộng; đầu tường nhìn sang mặt tường "luôn khép, tách ra làm 2 vùng trong và ngoài,
         cứ có tường là vậy".
       - 01/12 (mục GIAN PHÒNG): "phải có tường hoặc vách hoặc cửa đi qua, còn vị trí đó có gì? không có gì cả. Gộp lại vùng cho tôi." 15/12 (câu (j), bếp + P.102
         nhà phố, hai khoảng thông nhau không tường ngăn): "Không tách, gộp một vùng".
       - 26/11 (1), 10/12 (hành lang là dải hẹp dài, không lấn sảnh, sảnh riêng), 14/12 (8 (c)): hành lang mở ra sảnh / gian rộng hơn vẫn là hai vùng, hành lang
         dừng ở miệng.
       - 22/12 tối (câu 1 vòng 4, bếp Hưng Hòa một vùng 49,84 m², Hoàng Gia T5 31,92 m²): "đúng". Câu 3 (hai góc chữ L lệch nhau một bề dày tường, giữa để trống;
         ảnh `n2`, lệch 0,3 m): "hai vùng", tách ở chỗ hở; lệch hơn 0,35 m thì theo lời ~22:00 dưới đây.
       - 22/12 ~21:25 (Hoàng Gia T3, T4, hành lang dưới bị máy chẻ ở hộp PCCC): "Hộp PCCC chỉ là 1 lõm vừa đủ để tủ chữa cháy vách tường cho nó không lồi ra khỏi tường thôi,
         vậy nên tại vị trí đó bạn phải mặc định là như tường á, tường nối thẳng qua nhau luôn và bỏ trống vùng hộp chữa cháy đó." ⇒ HỘP PCCC LÀ TƯỜNG: miệng hộp khép thẳng
         theo mặt tường, trong hộp không vùng và không thuộc phòng hay hành lang; góc hộp KHÔNG bắc cầu ra phòng, ra hành lang. Nhận theo hình (hốc nông sát tường hoặc bọc cột),
         chữ "PCCC" chỉ là gợi ý. Mã 23/12: (i) dưới đây.
       - 22/12 ~22:00 (ảnh `hoi_so_le`: hai góc chữ L so le, A hở 1,2 m lệch 0,9 m; B hở 3,0 m lệch 0,6 m; C phòng ngủ 3,3 × 5 m có WC và hộp gen ở hai góc chéo): "1 vùng hết đi."
         ⇒ hai góc chữ L lệch nhau quá 0,35 m là MỘT vùng, lối rộng hay hẹp cũng vậy; chỉ còn hình `n2` (lệch 0,3 m, gần như thẳng hàng) là "hai vùng" (mã 23/12: điều 4).
       - 22/12 ~22:00 (Hoàng Gia T3, ảnh `T3_ly_do_thieu`; vùng 6 = phòng KHO): "Bạn hãy xem vùng 6 ở phiên trước nó chưa chuẩn (chưa đi theo đường tường, có hộp kỹ thuật lòi mà). Các vùng
         hành lang thì bị tách vùng riêng. Hãy fix sao cho oke nha." ⇒ (1) vùng đi sát mặt tường, KHOÉT hộp kỹ thuật (ô dấu X) và hộp PCCC lấn vào góc phòng: hộp kỹ thuật, hộp gen cũng là
         TƯỜNG như hộp PCCC; (2) hành lang nối hành lang không qua cửa, không qua tường là MỘT vùng `PCCC_VUNG`, kể cả chữ L, T, Z (thay phần "tách đoạn thẳng" của mục 8 (b) ở bước VẼ VÙNG);
         đoạn thẳng chỉ cắt lúc RẢI, mỗi đoạn một hàng giữa bề rộng (`LuoiTach`). Hành lang mở ra sảnh rộng hơn, cửa ngang hành lang: vẫn tách như trước (mã 23/12: (i), (k)).
       - 28/12 ~16:20 (hình hỏi `duyet_mot_hai_vung_2812.png`, mỗi phòng vẽ hai cách A một vùng, B hai vùng: phòng ngủ ôm WC, chỗ hở 3,6 m, một bên là góc WC, bên kia mặt tường chạy
         thẳng; phòng khách thông bếp, hai góc tường cách nhau 2,39 m; câu hỏi có ghi "duyệt A thì thành luật chung: hai phần thông nhau rộng trên 1,5 m, không tường, không cửa là một vùng; từ
         1,5 m trở xuống vẫn tách như 30/11"). Người dùng trả lời kèm ảnh cắt ô A của phòng ngủ: "Một vùng thôi, rồi tự rải. Với theo hình ảnh này chưa bao hết vùng, khúc vùng màu trắng
         trước WC, với 1 phần trống có vùng bo cong ngay ban công, phía dưới phòng có 1 mảng chưa bao hết, hãy xem lại giúp tôi tư duy nha (ảnh 1)"
         ⇒ (1) hai phần của một phòng thông nhau quá 1,5 m, giữa trống (không tường, không cửa, không vách kính, không nét) là MỘT vùng dù hai góc tường thẳng hàng hay lệch: thay điều "hai góc
         chữ L đối nhau là hai má, luôn khép" bên dưới; hình `n2` hở 1,2 m nên vẫn hai vùng; đầu tường CỤT đối nhau vẫn khép mọi độ rộng (12/12). (2) vùng phải ôm HẾT phòng: hốc trước cửa
         WC (0,95 x 0,7 m), phần vách kính lồi bo cong cạnh ban công (sâu 0,4 m), hốc tường (2,6 x 0,6 m) đều thuộc phòng; hốc chỉ mở sang một phòng thì thuộc phòng đó. (3) vùng dựng xong thì
         máy tự rải theo TCVN (phòng ngủ 19,4 m² và phòng khách 21,9 m²: mỗi phòng một đầu).
       CÁCH MÁY HIỂU (ghép các lời trên; người dùng xác nhận 22/12 tối, câu 1 vòng 4): câu 12/12 áp cho đầu tường CỤT; ở góc chữ L, bên kia là mặt tường chạy suốt mà giữa
       trống thì theo 01/12 và 15/12 (gộp). Người dùng nói khác thì đổi điều 2 dưới đây.
       MÁY NHẬN HÌNH (mọi trị số dưới đây do MÁY đặt, đổi được khi có bản mẫu; mã `DungCau`, lớp `NapTuong`). Mặc định là KHÉP: đầu tường cụt luôn bắc cầu. Chỉ nắp ở góc
       chữ L mới có khi không bắc.
       1. GÓC CHỮ L (`OGocL`): tường 2 nét, hai nắp vuông góc chung đỉnh trong, ô góc (bề dày nhánh này × nhánh kia) không thuộc khối nào, ngoài góc lồi không có khối.
          Hai nét ngoài cùng DỪNG quanh giao điểm hai mặt ngoài, sai tới 0,12 m (góc vát, bo, vẽ vượt); nét chạy tiếp qua góc là ngã ba. Nhánh kia quá ngắn để thành khối
          thì nhận bằng nét (`OGocNet`): nét ngoài và nét trong dừng ở góc, đầu kia dừng ở mặt một tường khác. Hộp gen, hộp kỹ thuật, hộp PCCC, hộp bọc cột ở góc phòng là
          góc chữ L như mọi góc khác. RIÊNG hộp bọc cột ở ĐẦU MỘT VÁCH CỤT (`HopDauVach`: trong góc có cột, sau hộp là thân vách, hai bên thân vách trống): cả cụm là đầu
          tường cụt, luôn khép.
       2. KHÔNG bắc cầu, chỉ lấp ô góc, khi đủ HAI điều (a), (b). Đo tới khối cứng gần nhất, không theo cầu đã dựng; riêng Ô ≤ 3 m giữa hai đầu tường đối nhau (cửa, lỗ mở
          trong tường bên kia) cũng chắn như tường, không nhìn xuyên sang phòng bên, trừ ô phủ lên ô góc của chính góc đó. Ô có TRỤ vẽ sẵn ở giữa (`TachTru`: mẩu tường dài
          từ 0,1 m có hai nét ngang hết bề dày, mỗi bên còn ô từ 0,5 m) tách thành hai ô và một trụ.
          (a) mép xa là MẶT TƯỜNG chạy qua cả hai bên dải cầu (`MatChayQua`): không trùng nắp tự do đối hướng nào; đi dọc mép đó ra mỗi bên 0,6 m (13 bước 0,047 m) thì sau
              mép luôn còn tường, hoặc ô nối tiếp tường (ô vừa nói; ô ≤ 3 m giữa một nắp và một CỘT chạm tường khác, hoặc trong ô có vẽ cửa, kính), hoặc gặp TƯỜNG ngang chắn
              trước mặt (góc phòng), kể cả chắn trước một cột nhô. Chỉ gặp cột nhô thì dò tiếp. Mép xa là cột hay là một ô thì tường hai bên được lùi trong bề sâu của cột,
              của ô (hai bên ô dày 220 và 110 mm vẫn là một mặt tường). Hụt một bên là MÁ ô mở: đầu tường, góc tường, cột đứng riêng, trụ, mẩu tường, tường bo. Gặp ô (để
              trống hay có cửa, từ 0,5 m; cửa sổ không tính) ở CẢ HAI bên trong 0,6 m thì vật ở giữa là TRỤ hay CỘT giữa hai cửa, cũng là MÁ. Mức 0,6 m: Hoàng Gia T5 góc
              (183086, 204982), dò 0,5 m thì mất vùng 49,10 m². Có đầu tường THẲNG HÀNG ở bên kia mà chỉ bị ô sát góc đó che (nằm sau mép ô không quá 0,35 m) thì hai góc vẫn
              là hai má, bắc cầu (`Thang`). NGOẠI LỆ: nắp LÕM mà trong dải có nét mép sàn (5), qua một cột phẳng mặt rồi mới gặp vật nhô thì vẫn là góc phòng (trường học
              y 105722; bắc cầu thì ra vùng giả 59,32 m²);
          (b) dải TRỐNG HẲN sau ô góc (`DaiTrong`): không nét nào nằm trọn trong bề dày dải mà dài từ 50 mm theo dải, thẳng hay xiên (vách kính, cửa sổ, lan can, nét bậc,
              cửa xếp), không nét ngang NGẮN đậy kín dải (đầu mẩu tường, thò ra mỗi bên ≤ 0,35 m), không cửa đậy từ 50 % chiều dài dải. Cánh cửa của Ô KHÁC (hộp cửa nằm gọn
              trong một ô ≤ 3 m ở đầu tường cụt) quay vào dải thì chỉ tính khi đậy từ 85 %. Nét ngang chạy suốt (mép sàn) và đoạn vẽ vượt tới 0,12 m của chính góc không tính
              là vật. Cung cánh cửa, ARC hay polyline HỞ không ở layer tường mà mọi đỉnh trên MỘT cung 60–120°, bán kính 0,4–1,6 m, kèm nhiều nhất một đoạn thẳng dài tới 1,2
              bán kính (`CungCanh`), là cửa, không phải nét; đoạn thẳng dài hơn là vách kính, lan can.
       3. TRỪ KHI là MIỆNG HÀNH LANG (`HanhLang`), vẫn bắc trọn cầu: miệng ≤ 3 m; dọc nhánh kia dài từ 3 lần bề rộng miệng và hẹp suốt: 6 chỗ đo cách nhau nửa bề rộng, chỗ rộng
          quá 1,5 lần chỉ được có MỘT, các chỗ khác ≤ 1,3 lần (một hốc sâu hay các hốc nông vẫn là hành lang; phòng thì không); mặt tường của nhánh kia lùi quá 0,3 bề rộng ở
          mức 3 lần là nhánh đã hết (khe cạnh bán đảo dài 2,8 lần: gộp); bên kia góc rộng hơn 1,2 lần. HÀNH LANG CÓ HỘP KỸ THUẬT, HỘP PCCC NHÔ RA VẪN LÀ MỘT VÙNG (người dùng
          22/12): bề ngang ngay ngoài miệng (đo ở 0,1 m và nửa bề rộng miệng, lấy số nhỏ; tới tường và cửa phòng, xuyên qua cột) phải rộng hơn 1,2 lần bề ngang TRONG LÒNG nhánh
          kia (đo cùng cách, qua cả hốc ≤ 1 m giữa hai hộp cùng bên), không thì đó chỉ là chỗ thắt cạnh hộp, hành lang chạy tiếp. Sai số 5 mm. Cột nhô ngay miệng thì đo sát sau
          cột; cột đứng trên trục góc thì đo hai cạnh cột, lấy bên rộng hơn. Bề ngang miệng còn so với TRUNG VỊ đo dọc nhánh kia tới 6 lần bề rộng (23/12): một hốc dài liền
          nhau mà trước và sau nó đều hẹp thì vẫn là hành lang, không nhập vào sảnh. Hai bên rộng ngang nhau là hành lang bẻ góc, không tách (trường học 2,52 / 2,40 m). Mức 3 lần, 1,5
          lần, 1,3 lần đặt theo ca TỰ DỰNG.
       4. HAI GÓC PHÒNG SO LE qua một lối để trống (người dùng 22/12 ~22:00, thay câu trả lời trước đó trong ngày): hai góc ngược phía, cả hai nhánh mỗi góc dài từ 1 m
          (`GocPhong`; hộp nhô ra không phải góc phòng), lối ≤ 3,5 m đo từ góc lồi tới góc lồi. Lệch tới 0,35 m (một bề dày tường, ảnh `n2` lệch 0,3 m) là HAI MÁ, hai vùng; cầu
          là dải XIÊN nối thẳng hai nắp. Lệch quá 0,35 m là MỘT vùng, lối rộng hẹp gì cũng vậy ("1 vùng hết đi").
          28/12 "Một vùng thôi": lối quá 1,5 m thì lệch hay thẳng hàng đều MỘT vùng (`NapTuong.Rong`); "hai má, hai vùng" chỉ còn khi lối ≤ 1,5 m. Áp cho mọi góc chữ L (góc đối góc, góc đối
          tường, góc đối cột ở góc phòng): bề hở đo giữa hai MẶT tường, trừ bề dày nhánh ở cả hai bên; giữa phải trống hẳn (`DaiTrong`: vách kính, lan can, bậc, cửa, trụ vẫn chắn) và không
          phải miệng hành lang (điều 3). Đầu tường CỤT (tự bắc cầu của nó), hộp bọc cột ở đầu vách, trụ đứng giữa hai cửa: vẫn khép như cũ. Bề hở đo tới cầu đã bắc trước, không đo xuyên ô
          cửa đã khép tới tường xa (sảnh thang máy 1,3 m cạnh ô cửa 3,3 m). NGOẠI LỆ giữ theo bản người dùng đã duyệt 12/12 (Hoàng Yến tầng 1, hở 4,5 m): hai bên chỗ hở là hai bức tường
          dài từ 1 m thẳng hàng và từ chỗ hở nhìn thấy chữ SẢNH / HÀNH LANG thì đó là khoảng bên cạnh sảnh, vẫn khép ở đường tường. Chỉ áp cho PHÒNG: chỗ hở bên hông HÀNH LANG
          (`hongHanhLang`: dải ngoài góc rộng ≤ 3 m, dài từ 3 lần, không tên phòng) giữ luật cũ, khép dọc tường hành lang rồi mới xét hốc, thang hở, lô gia (14/12, 26/12).
          Chỗ hở rộng mà một bên là NGOÀI NHÀ (không có mặt kín nào chứa nó) thì khép lại như cũ (`HoRong`, 12/12 "khép hết đi"), không thì phòng hở mặt trước mất cả vùng.
       5. THỨ TỰ, hai lượt. Lượt đầu mọi cầu khác, ngắn trước; nắp LÕM ở góc chữ L (nhánh thẳng hàng mỏng hơn) sau nắp tự do, MỘT nét dọc nối thẳng mặt ngoài của chính nhánh
          nó là mép sàn, không phải vật; hai nhánh dày bằng nhau thì là nắp tự do. Lượt sau là các nắp ở 2: cặp góc so le và góc có đầu tường thẳng hàng trước, rồi ngắn trước;
          đúng hình thì bắc, không thì lấp ô góc, nắp lõm thì bỏ. MIỆNG HÀNH LANG THẮNG nắp kia cùng góc: cầu của nắp kia nhìn dọc vách hành lang sang một cột giữa sảnh hay qua
          vật lẻ (quầy, ghế) mà chiếm ô góc thì bỏ, bắc lại từ đầu. GIỮ cầu đó khi có vật chạy SUỐT dải (chia dải làm năm, phần nào cũng có vật), hoặc khi nó khép Ô MỞ trong
          vách hành lang: bên kia là đầu tường đối hướng, hay tường chạy tiếp dài hơn 0,35 m mà ngay cạnh nó phía hành lang vẫn trống. Bên kia là MỘT cột thì xét vật sau cột:
          tường dính cột, hoặc nửa ô bên kia cột cũng đã bắc cầu.
       6. MẨU TƯỜNG CẠNH CỬA SỔ (`MauNgan`, trường học phòng HỌC PHẨM): mẩu 0,1–0,6 m mà chân tường khác cắt nét viền còn dưới 0,3 m vẫn là tường, khi đủ: có NÉT BỊT ĐẦU vẽ
          sẵn; hai nét viền liền từ nét đó tới một khối (chỗ hở chỉ được là chân tường khác tựa vào); bên kia ô (0,5–3 m) có nét bịt đầu thẳng hàng cùng bề dày; LÒNG MẨU TRỐNG
          (có nét trong lòng là ô kính, khung cửa: karaoke SV T1, ô kính 300 mm giữa hai khung 50 mm).
       7. GÓC ĐẶC (`OGocDac`): hai nhánh tường vẽ thành hai mảnh chồng nhau (một nhánh chạy tới mặt ngoài nhánh kia, ô góc nằm trong khối; kể cả góc ghép vát và góc có cột nhô
          sát bên) là góc chữ L như góc vẽ bằng nét, không phải đầu tường cụt: coi ô góc sâu đúng bề dày nhánh kia rồi xét CẢ HAI nhánh bằng các điều 1–5. Không phải góc đặc: khối
          khác áp liền sau lưng nhánh kia (bậc tam cấp xếp liền), hoặc nhánh kia dày quá 0,35 m. Ô ≤ 3 m có vẽ cửa / cửa sổ chạy tới MẶT tường (không chỉ tới đầu tường đối diện
          hay cột) cũng là tường khi xét "mặt tường chạy qua cả hai bên". Mẫu: Hoàng Gia T3 "27,6", "28,4", "22,6", T4 "22,6" (người dùng ghi trên bản vẽ là một phòng).
       8. GÓC CÓ CỬA (24/12): ô cửa sổ, cửa đi sát góc tính như nhánh tường của góc; cửa không có má bên kia thì lấy dải theo đường cửa đóng nằm ngang ngay đầu tường. Mẫu: nhà phố P.M02 lửng 21,46
          (người dùng vẽ một vùng; trước đó tường đáy WC bắc cầu 6 m qua phòng trống, chia 14,26 | 6,60), Hoàng Gia T2 19,52 thành 18,77. Hai nét ngang ô cửa trùng đường cửa đóng là ngưỡng, không ghép thành tường.
       CÒN NỢ: Hai hộp cùng một bên hành lang: hốc giữa hai hộp bị khép thành vùng
       riêng. Hộp nằm ĐÚNG đầu miệng hành lang (cách miệng 0): dải cạnh hộp thành vùng riêng 0,5–0,9 m², hoặc hành lang nhập vào sảnh (hộp sâu 400 trong hành lang 1,5 m, sâu
       600 trong 1,8–2,1 m). Hành lang VÒNG quanh khối phòng nay là một vùng chữ C, miệng cuối còn hở dải 0,2 m (27/12); vòng quanh một cột còn hai vùng; nhánh dưới 3 cửa không có chữ còn bị tách (chữ L, T, chữ thập
       đã là một vùng từ 23/12). Cột to hơn tường ở miệng hành lang mở ra sảnh: hành lang nhập vào sảnh (15,8 + 48 thành 64); đã thử khép rồi gỡ, vì nó cắt ngang hành lang thẳng
       1,8 m ở cột (khung 7 `hoc_bao_chay`). Sảnh mở hết bề ngang ra hành lang (ca BB) tách rồi lại bị `nhap_dai` nhập. Ngoại lệ mép sàn ở 2 (a) làm sai hộp gen, góc phòng cạnh cột phẳng có nét mép sàn (18 nhà thử nhóm A2), giữ vì trường học. Mẩu tường chữ L dưới 4 m đứng giữa hai
       cửa không chạm khối nào thì không thành khối (`ThemTuong2Net`), góc nhìn xuyên qua nó (nhà 958, 1241). Hành lang 1,2 m có hốc sâu dài 0,9–1,0 m đọc thành phòng (4 nhà);
       hành lang có cột rồi vách ngắn thẳng cột (2 nhà). Tường cuối sảnh vẽ 2 nét mà mặt trùng đúng mép dải thì đáp đổi theo hướng vẽ (nhóm P6). Góc chữ L nhìn sang dải nằm sát
       mặt một tường khác thì vùng hụt một bề dày tường. Góc chữ L vẽ polyline KÍN (ô góc nằm trong khối, không có nắp) chưa khép; tường đúng 350 mm chưa nhận; trụ, mẩu tường
       má dài hơn dải cầu quá 0,6 m về CẢ hai bên bị đọc là mặt tường; miếng ốp mỏng dưới 50 mm trên mặt tường bên kia không tính là má (chưa ai chốt); mẩu tường < 0,3 m giữa
       góc và cửa không thành khối nên không nhận ra góc chữ L; vách kính có khung chưa được nhận là vách. CHỜ NGƯỜI DÙNG: ảnh `n1` vòng 4 (hành lang dài bẻ góc rồi mở ra sảnh,
       đoạn cuối dưới 3 lần bề rộng: máy gộp); hành lang đi suốt dọc một sảnh mở cả bề ngang: máy tách sảnh, để hành lang liền một mạch, trừ khi miệng có vật; góc chữ L nhìn
       sang CỘT ở cuối một bức tường, ngay sau cột là ô để trống ≤ 3 m (nhóm P1e, 18 nhà): máy coi cột là mặt tường chạy tiếp (một vùng), cuoi5 coi là má (hai vùng).
   (h) BỀ RỘNG DẢI ĐẦU KHỐI (8c, ngưỡng 3 m của bẫy 26) đo từ đầu khối phòng giữa tới tường ở GIỮA dải và ở GIỮA HAI LÀN hành lang, lấy NHỎ NHẤT: khoang
       sau hàng cột ở phía ngoài lối (karaoke HA1 L1: lối 1,9 m + khoang 2,1 m) không làm lối thành sảnh. Mẫu tay L1 (08/12): hành lang trên 44,1 / dưới
       34,56 chạy tới tường đầu, dải trái 23,96 = lối giữa hai làn + khoang, một vùng. Sảnh thật (karaoke T1 4,4 m, Hoàng Yến phải 5,05 m) đo đâu cũng ≥ 3 m.
   (i) HỘP CHỮA CHÁY, HỘP KỸ THUẬT, HỘP GEN LÀ TƯỜNG (lời người dùng 22/12 ở (g); mã 23/12 `HopDac.cs`). Các số dưới do MÁY đặt, người dùng chưa duyệt từng con số:
       1. cả lòng lẫn thành hộp là một khối tường: miệng khép thẳng theo mặt tường, trong hộp không vùng, góc hộp không kéo ranh sang tường khác;
       2. nhận theo hình: lòng ≤ 0,65 × 0,87 m, thành nào cũng dày 40–220 mm (hoặc đặc), và hoặc kín bốn phía (ô dấu X, hộp gen), hoặc hở một phía mà hai mép miệng dừng cùng một
          mặt tường, mặt đó chạy tiếp ≥ 0,3 m ở ít nhất một bên, đáy không có cửa, lòng còn chỗ trống 0,35 × 0,35 m;
       3. KHÔNG phải hộp: hốc rộng hơn 0,87 m (tủ âm, lối cửa thụt), sâu hơn 0,65 m (WC, buồng gen người vào được), hốc có cửa ở đáy, lớp ốp quanh cột, khe giữa hai cột hay hai tủ kề nhau,
          gạch lát vẽ ô kín, đồ đạc vẽ nét đơn, bậc thang. Ít nhất một thành phải là cạnh tường hay nét lẻ;
       4. góc tường có cột đứng ở góc, bên kia cột tường khác chạy tiếp phẳng mặt: không phải đầu tường cụt (`GocCot`), không kéo ranh từ đó;
       5. hộp đứng rời giữa gian rộng: vùng không khoét được lỗ, máy CHƯA tự tránh (Hoàng Gia T5), xem lại đầu báo quanh hộp sau khi rải;
       6. hành lang có hộp nhô ra có hai lớp giữ, lo hai hình khác nhau: hộp đặc khi hộp nằm trong tường, phép so bề ngang trong `HanhLang` ((g) 3) khi hộp nông 0,4 m nhô vào lối đi. Bỏ lớp
          nào cũng có ca hỏng;
       7. HÀNH LANG NỐI HÀNH LANG (chữ L, chữ T, chữ thập) mà miệng trống hẳn là MỘT vùng, dù nhánh dài (người dùng 22/12); có nét cửa trong miệng thì tách. Lúc RẢI mới cắt thành dải
          thẳng, mỗi dải một hàng giữa bề rộng (`07_CAD/01_TRI_THUC_VE/ve/bao_chay/rai_dau_bao.md`);
          miệng lệch mép, miệng rộng hơn 3 m, hành lang không chữ hình L (27/12 `MiengHanhLang` nhớ miệng, `HopHanhLang` hợp vùng ở bước cuối, sau khi chọn cách): hai bên ĐỀU là hành lang trong nhà (`LaHanhLangNhieuCua`: chữ HÀNH LANG, hoặc hình hành lang không tên phòng có
          cửa có cánh sang từ 3 mặt) thì cũng một vùng; nét đứt, nét trục kiểu chấm gạch trong miệng không tính, một nét liền là giữ hai vùng (nét trục vẽ nét liền còn bị coi là vật). Bên kia là sảnh (chữ SẢNH,
          sảnh trước thang bộ), phòng, gian mở mang tên phòng khác dù có cả chữ HÀNH LANG, mặt có tên phòng bằng thuộc tính block (27/12, `n.ChuThuoc`: chỉ `MiengHanhLang` đọc, các luật theo chữ khác chưa thấy), hành lang bên, ban công, lô gia không chữ (phía dài nhìn ra ngoài nhà toàn lan can): như cũ (bẫy 29). Buồng thang hở, ban công có chữ,
          phòng giặt, ram dốc: bước sau đã bỏ nên không còn vùng để hợp. Hốc, nhánh cụt không cửa đã nhập vào từng khúc trước khi hợp nên vẫn thuộc hành lang. Vùng vẽ sẵn, phòng đang chia khoang dầm, vùng lấy từ cách cũ không hợp.
          CÒN HỞ (vẫn tách): nhánh dưới 3 cửa không có chữ; hành lang không chữ HÀNH LANG mà có ghi chú HỘP CỨU HỎA, TỦ ĐIỆN, LỐI THOÁT NẠN, EXIT, HỘP KT (máy đọc là tên phòng); hai hành lang nối nhau khép vòng: quanh khối phòng (ba
          miệng đầu hợp thành chữ C, miệng cuối để hở), quanh cột góc cạnh sảnh thang máy, cột đứng giữa miệng; hành lang đang chia khoang dầm; khi máy lấy cách cũ; bấm điểm lấy diện tích.
          Mẫu: nhà ở xã hội tầng 2, 47,74 + 118,34 + 30,36 thành 196,43 (miệng 1,6 m lệch 0,4 m; miệng 4,5 m);
       8. KHẤC CỦA PHÒNG (`KhacRong`): ranh chỉ được kẻ thẳng qua khấc khi trong khấc TOÀN cột hoặc tường đặc (không còn ô trống 0,1 × 0,1 m nào). Có lòng hộp, phòng bên, lối cửa thụt hay
          khoảng trống thì ranh đi theo mặt tường, chừa khấc ra. Đồ cong hai nét ở góc phòng (bồn tắm góc, buồng tắm kính) đặt trên sàn: không khoét khỏi phòng. Mẫu: karaoke SV T2 "20,1",
          T3 "16,31", "16,22"; nhà phố T2 "9,83".
   (j) VÁCH HAI NÉT, VÁCH CONG (22/12, Hoàng Gia T3 / T4; "chưa đi theo đường tường"; mã 23/12 `KhucGan`, `CungNet`, `KhoiCong`; do MÁY đặt, chưa duyệt riêng):
       1. cặp hai nét song song cách 80–350 mm là tường, xét THEO TỪNG KHÚC: ký hiệu, khung nhỏ nằm giữa hai nét (ký hiệu ô cứu nạn 0,5 m trong vách kính) chỉ làm hở đúng khúc đó;
       2. một mặt tường liền, mặt kia vẽ nhiều nét nối nhau: vẫn là một tường, không tuỳ nét nào vẽ trước;
       3. khe 50–80 mm là vách mỏng chỉ khi cả hai nét không có nét nào sát hơn ở phía đó; có thì là cánh / khung cửa sổ, ô cửa sổ khép theo mặt tường;
       4. hai khúc cùng khe cách nhau ≤ 50 mm (đố cửa sổ) là một tường: vùng không lọt qua đố ra ngoài nhà;
       5. hai CUNG đồng tâm cách nhau 50–245 mm, hai đầu chạm tường: tường / vách kính cong, vùng bám theo cung trong. Cánh cửa chỉ có MỘT cung. Không phải tường cong: cung trong dưới 0,4 m
          (chậu rửa, ghế); hai cung cách từ 0,25 m (quầy, bậc cong); một đầu hở (bàn cong). Chưa nhận: tường cong có ô cửa; góc kính cong vẽ thành block nhỏ hơn 3,5 m;
       6. ô mở dài hơn 3 m mà trong bề dày có từ 3 vị trí nét song song, mỗi vị trí phủ ≥ 30 % chiều dài: vách kính / cửa trượt, dải ô không nhập vào phòng.
   (k) CHỮ TÊN PHÒNG, CHỮ WC, GHẾ CẠNH BÀN (22/12, Hoàng Gia T3; mã 23/12 `HopChu`, `TenHop`):
       1. chữ ở đâu là chỗ NHÌN THẤY chữ, không phải điểm chèn: MTEXT có khung rộng / cao cố định thì điểm chèn và hộp bao là của khung, chữ có thể nằm cách đó vài mét. Lấy bề rộng, bề cao chữ
          thật, đặt theo điểm bám + căn đoạn + góc xoay. Áp cho tên phòng, KHO, WC / VỆ SINH, THANG MÁY / THANG BỘ;
       2. KHO là tên phòng: ô kho nhỏ (từ 1 m²), hẹp vẫn có vùng, bám mặt tường, khoét ô dấu X và hộp PCCC (KHO Hoàng Gia T3, T4 3,06 m², 6 đỉnh);
       3. tâm chữ tên rơi vào vách: chữ là tên của ô nhỏ chưa có tên mà nó đè nhiều nhất, ít nhất 1/4 hộp chữ. Tâm trong một phòng, chỉ tràn mép sang ô bên thì không đặt tên cho ô bên. Ô bên đã
          có chữ khác thì không nhận. Tâm chữ và điểm chèn rơi vào HAI ô khác nhau: chữ tràn khỏi ô quá hẹp, nó thuộc ô NHỎ hơn, khi đủ ba điều: giữa hai ô có tường hoặc cửa (chỉ cách
          nhau dải khép tưởng tượng thì là một phòng, giữ tâm chữ); điểm chèn cách chữ nhìn thấy không quá nửa chiều cao chữ; ô nhỏ từ 1 m², không phải lòng tường, hộp gen;
       4. mảnh nằm dưới chữ tên phòng ngủ (≥ 1/4 hộp chữ) là phòng ngủ, không phải khu rửa tay của WC kề bên, dù mảnh đó không chứa tâm chữ;
       5. hai cung hở cùng tâm lồng nhau là lưng ghế, không phải chậu rửa; chỉ là chậu khi có lỗ thoát, két, hoặc lòng con là hình kín;
       6. chữ người dùng ghi trên layer `PCCC_VUNG_*` vẫn đọc như chữ của bản vẽ; nét trên layer đó thì không.
   (l) HÀNH LANG BÊN VÀ BỀ RỘNG 3 m: trần 3 m của `HanhLangBen` đo trên vùng; vùng lấn vào tường 0,2 m thì hành lang hở 2,85 m thành 3,05 m và lọt luật miễn báo cháy (trường học, trước HỌC PHẨM).
       Thấy hành lang hở vẫn có vùng thì soát ranh vùng trước, đừng nới trần.
       PHẦN NỐI CỦA HÀNH LANG BÊN (27/12, `NoHanhLangBen`): trước đây dải dài thông một phía với bất kỳ mặt đã bỏ nào là bỏ theo, nên hành lang trong nhà có lô gia mở kề bên mất cả vùng, không dấu soát. Nay đo mép dọc như `HanhLangBen` (`KhungDai`, `DoMepDai`).
       Đo hai lần: quyết BỎ thì kể cả hành lang bên đã bỏ là phòng (hai phòng sâu 1,8 m bị coi nhầm là hành lang bên vẫn chắn ngoài trời), quyết IM LẶNG thì chỉ kể phòng còn vùng (hàng hiên, lô gia, MÁI CHE, SÂN không phải phòng). Gộp làm một phép đo thì hành lang giữa hai lô gia so le mất lại.
   (m) MÁY TỰ CHỌN CÁCH NHẬN VÙNG (người dùng 22/12: "tôi muốn gom vào plugin và cho AI sử dụng plugin"; thứ tự và các số dưới do phiên điều phối đặt 23/12, người dùng chưa duyệt từng số).
       Không cách nào đúng cho mọi bản vẽ: khối cứng mạnh ở tường có hatch hoặc hai nét, cách cũ mạnh ở nhà xưởng, trường học lớn, tường vẽ một nét. Mặc định (`cach_vung` = `tu` hoặc không có
       khoá) bước 1 "mọi phòng" dựng CẢ HAI cách, giữ một. Chỉ tính vùng nằm trọn trong khung quét. Gặp điều nào quyết được thì dừng:
       a. một cách không ra vùng nào: lấy cách kia;
       b. số vùng gấp hơn 3 lần VÀ mỗi vùng trung bình nhỏ hơn 1/3 cách kia là xé vụn: lấy cách kia (trường học: 606 vùng 7,6 m² với 36 vùng 61 m²); số vùng cách cũ trừ trước số ranh vách mỏng mà khối cứng gộp mất (26/12, `gopKinh`, xem e: bốn, năm cửa hàng sau mặt kính không phải mảnh vụn);
       c. ít tên phòng nằm ngoài vùng hơn thắng (`ten_khong_vung`; chữ SẢNH không tính vì sảnh thường cố ý không vùng);
       d. tổng m² lớn hơn trên 10 % thắng (26/12: trừ trước phần nuốt ban công, buồng thang mà cách kia đã bỏ; 27/12: phải còn đúng khi cộng lại m² WC mà chỉ một cách nhận ra rồi bỏ, trừ phần cách kia có vùng; WC chỉ gỡ trận thua, không tự tạo trận thắng; nhờ WC mà gỡ được thì bỏ qua bước e, so điểm luôn, vì khối cứng có thể thiếu một mảng phòng.
          Khung thật dựa vào: trường học tầng 2, khối cứng nhận thêm ba WC nên tổng m² tụt quá mốc 10 %, cách cũ thắng dù có mảng 347 m² tràn ra sân và làm sót 3 đầu báo);
       e. cùng số vùng, cùng số ranh mất, không cách nào để trống hẳn một phòng: khối cứng (biên sát mặt tường hơn, kể cả khi hai cách chia / gộp khác nhau; mảng bỏ trống một phần không xét; khung thật dựa vào: Hoàng Anh 2 T2, Hoàng Gia T2, kho xưởng). Mọi trường hợp còn lại: điểm = số vùng + 2 × số phòng để trống + 2 × số mảng bỏ trống + 2 × số ranh sảnh – hành lang bị gộp mất + 2 × số ranh vách mỏng giữa hai phòng có tên riêng mà khối cứng gộp mất sau mặt kính (26/12, `gopKinh`, `NganMong`; vách lửng có khúc trống liền từ 1,2 m, kể cả vách kính, bậc, chữ tên không tính; khúc trong ô cửa có cánh là có vách),
          ít điểm hơn thắng, bằng điểm thì ít vùng hơn, vẫn bằng thì cách cũ.
          Mảng bỏ trống (24/12, `MangBoTrong`) = mảng ≥ 2 m² của một phòng bên cách kia mà cách này không phủ, đúng chỗ `can_soat` in "bỏ trống một phần", trừ ban công và chỗ cách này đã nhận là ban công, buồng thang, khoang thang 8(i) không có chữ tên phòng mà bỏ (26/12). Khung thật dựa vào: nhà phố tầng 1 (9 = 9 vùng, cách cũ để trống 1 phòng + 2 mảng, từ 26/12 còn 1 mảng, khối cứng 1 mảng: 13 với 11, khối cứng); Karaoke 123 T2 (khối cứng ít hơn một vùng nhưng thiếu 6 m² của sảnh có thang: 14 với 15, cách cũ; từ tối 24/12 hai cách đều ra trọn sảnh 73,71 nên máy lấy khối cứng, 14 với 13).
          Ranh bị gộp mất (24/12, `RanhSanhMat`; Hoàng Yến tầng 1: cách cũ gộp hành lang trên + SẢNH TRƯỚC + hành lang dưới thành 293,3 m² mà vẫn thắng vì ít vùng): một vùng chứa từ 60 % của ít nhất hai vùng mang chữ SẢNH / HÀNH LANG ở cách kia, đủ cả hai chữ; gộp N vùng như vậy là mất N − 1 ranh.
          Mỗi ranh tính như một phòng để trống, theo luật "hành lang mở ra sảnh là hai vùng, dừng ở miệng". SẢNH phải là một từ (`LaChuSanh`): "SÀN HÀNH LANG", "CỐT SÀN HOÀN THIỆN", "KHÁCH SẠN HOÀNG GIA" không phải sảnh.
          Phòng để trống = vùng ≥ 2 m² của cách kia mà cách này phủ dưới 20 %, trừ BAN CÔNG (`LaBanCong`: dải dài ≥ 2 lần sâu, một cạnh dài nằm trên lan can, ngoài lan can không còn vùng nào; Karaoke L1 11 m²). Tường 110 hai nét không hatch hay mặt kính cũng khớp hình ban công: chỉ ảnh hưởng điểm chọn, chỗ đó vẫn in ở `can_soat`.
       QUÉT NHIỀU TẦNG (24/12, `HopTang`): từ hai tầng trở lên thì `ChonKhoi` chấm lại riêng từng tầng, tầng nào cách kia thắng thì lấy trọn vùng tầng đó của cách kia, in `cach_tang=` (Hoàng Anh 2 T1 + T2: tầng 1 cách cũ, tầng 2 khối cứng).
       GHÉP THEO CỤM (23/12 chiều, `GhepCum` trong `Rai.cs`): cách thắng của cả khung vẫn có chỗ sai mà cách kia đúng, nên chọn xong thì xét tiếp từng cụm vùng chồng nhau (phần chung ≥ 10 % vùng nhỏ).
       Cụm lấy theo cách thua khi: chữ `S = … m²` trong phòng khớp cách thua hơn (lệch ≤ 25 % và ít hơn cách thắng trên 5 %, nhiều phiếu hơn), hoặc cách thua có vùng chứa tên phòng (kể cả SẢNH)
       mà cách thắng để ngoài và không chữ S nào khớp cách thắng. Không đổi, chỉ ghi `can_soat`: tổng m² cụm còn dưới 85 %, đè vùng bên cạnh quá 0,1 m², phòng đang chia khoang. Không ghép khi điều a, b quyết định.
       PHẦN CÙNG PHÒNG (26/12, `PhanCungPhong`; nhà ở xã hội T2, lời người dùng "chỗ nào có đầu báo thì mới có vùng rải"): cách cũ khép ô mở trước ngách rồi `PhongThat` bỏ ngách vì hẹp (2A/P < 1 m), phòng thiếu 1,9–5 m² có đầu báo duyệt.
       Chỉ xét khi cách cũ thắng (khối cứng thắng mà bỏ khoảng thang thì cách cũ hay phủ nhầm lên, ca TH, TR của vách kính). Cụm đúng một vùng cách thắng, một vùng cách thua, không chữ S nào nói cách thắng đúng: lấy vùng cách thua khi nó phủ trọn vùng cách thắng, mỗi mảng thêm (từ 1 m², rộng 0,6 m) nối thẳng qua chỗ mở từ 0,6 m, chỗ mở không có ký hiệu cửa, không có tường hay nét vẽ dọc ranh
       (trừ mặt hai đầu tường ở mép miệng), mảng thêm không có nét bậc, không phải chỗ cách thắng đã nhận ra và bỏ (ban công, thang, WC, sân, ô X), không có dấu hiệu khu không vùng (chữ WC, gen, hộp / trục kỹ thuật, thông tầng, ban công, lô gia, giặt; thiết bị vệ sinh, hình kín cỡ bồn cầu 0,25–0,9 m hay cung cùng cỡ, bán kính dưới 0,4 m; chỉ có lavabo là chỗ rửa, vẫn nhập), không đè vùng khác. Phòng kề của cách thắng lấn qua tường vào mảng thêm (vách gãy khúc mà cách cũ kéo thẳng) thì đổi luôn phòng kề sang vùng cách thua, trừ khi vùng mới của phòng kề phủ thêm khu không vùng. Ô nhỏ 0,8–6 m², hẹp nhất từ 0,9 m, chỉ cách thua có, có ô mở mang ký hiệu cửa trên biên vùng mới (kho cuối ngách, căn 07) thì lấy theo làm vùng riêng (luật 26/11).
       Không đủ điều kiện thì giữ, `can_soat` vẫn in "bỏ trống một phần" (mảng từ 2 m²). In `vì thiếu 3.5 m² cùng phòng`.
       LỐI VÀO PHÒNG CẠNH WC (27/12, `NhapLoiVao`): phòng khách sạn có đầu tường đối diện góc WC thì cầu bắc ngang miệng, lối vào 3,5 m² thành mặt riêng rồi bị `bo_mat_con_wc` ở CẢ hai cách, không cách nào báo cho cách nào. Khối cứng nhập lại vào phòng ngay trước bước lọc đó; cách cũ thắng thì `GhepCum` lấy theo (`khuBo` không tính mặt đã nhận là lối vào).
       Khu rửa tay cạnh một buồng WC mà không vẽ lavabo, có đúng một cửa ngoài thì trùng hình với lối vào: cũng nhập, không phân biệt được.
       HÀNH LANG NHỎ (27/12, `ThemHanhLangNho`): khách sạn, chung cư có khúc hành lang 2–8 m² trước thang, 2A/P dưới 1 m nên `PhongThat` bỏ ở cả hai cách. Làm SAU khi chọn cách, trên mặt của khối cứng; vùng thêm trừ đi vùng đã có (cách cũ thắng thì ranh hai cách lệch nhau 0,5 m²). 30/12: cách cũ thắng thì xét cả mặt không hẹp mà khối cứng đã nhận (bẫy 136 ở `train_vung_khoi_cung.md`), và nối khúc cuối trước ô cửa phòng theo mặt cách cũ (`NoiPhanThieu`, bẫy 137).
       PHÒNG HỞ MỘT CHỖ (27/12, `SoatPhongHo`): chữ tên phòng nằm chỗ không mặt nào mà tường, cột quây từ 3/4 số hướng trong 15 m thì ghi `can_soat` "phòng hở một chỗ, không khép được thành vùng: vẽ vùng tay" (chữ SÂN, MÁI CHE, HIỆN HỮU không tính; PHÒNG BƠM có tính vì nằm trong nhà chính thì phải rải). Phòng hở không có chữ tên thì máy vẫn im.
       GIẾNG VẼ CABIN BẰNG NÉT (27/12, `DauCabin`; chung cư ct1, sáu tầng mỗi tầng một vùng thừa 4 m²; người dùng 16/11 "giếng thang máy không vùng"): không dấu X, không chữ THANG MÁY, block tên vô nghĩa. Xét sau bước bỏ WC theo hình, cả hai cách, chỉ khi rải báo cháy. Phòng ≤ 8 m² mỗi cabin (giếng đôi, ba tính theo số cabin),
       cabin = hình chữ nhật 1,0–2,4 m rời mọi tường ≥ 0,03 m, quanh nó mọi phía chỉ còn khe ≤ 0,45 m (phía có đối trọng thì tính sau đối trọng): phần phòng ngoài tầm đó ≤ 0,3 m², không đủ chỗ một người đứng. Thêm ít nhất một dấu: hai vòng lồng nhau cách 0,01–0,15 m từ ba cạnh; hình chữ nhật dẹt 0,04–0,4 m rời tường dọc cạnh cabin
       (đối trọng, cánh cửa cabin; tủ, kệ thì tựa tường); hai hình nhỏ bằng nhau, cách tường ≤ 0,1 m, đối xứng ở hai khe (ray, giếng thật đo được 23–81 mm; đèn âm trần, tủ đầu giường đứng xa tường hơn). Khối cứng có khi coi đối trọng, ray là khối và cắt mặt ở đó: hai dấu này tìm cả ngoài mặt, trừ nét tường. Đủ ba dấu mới bỏ, in `bo_gieng_cabin=`; một, hai dấu: GIỮ vùng, thêm `can_soat` "có nét giống cabin thang máy: là giếng thì xoá vùng" (trần giật cấp, giường, bệ máy cũng là hai vòng lồng nhau; bỏ nhầm phòng thật nặng hơn thừa một vùng). Nét trên layer tắt, đóng băng không tính. Không xét khi phòng có tên thường gặp, hoặc có cửa có cánh trên biên của chính nó.
       Không vào `oX` để sảnh, hành lang nhỏ kề giếng không mất theo. Chưa nhận: cabin một vòng không kèm dấu nào, cabin vẽ hở một cạnh, giếng thang gia đình có cửa mở cánh.
       CÁC DÒNG `can_soat` THÊM 27/12: "có hai nét chéo …" (ô X nhận theo mặt), "phòng cạnh WC: là khu rửa tay, sân, lô gia …" (giữ vùng), "bỏ vì cạnh WC: là phòng thì bấm vùng", "bỏ vì chữ WC: gồm cả phòng …", "bỏ vì hình giống thiết bị WC: không phải WC …" (không có vùng), "có chữ WC và số phòng: là WC thì xoá vùng" (giữ vùng), "tầng trên có hai nét chéo ở đây" (phòng tầng dưới bị trừ), "bỏ vì chữ sân", "có chữ bể, hố ga", "phòng thông với sân", "sân, sân thượng: hở trời thì xoá vùng", "coi là ram dốc (hatch chữ V)", "có nét giống cabin thang máy: là giếng thì xoá vùng" (giữ vùng), "ô dấu X coi là có mái: hở trời .. thì xoá vùng", "ô dấu X lớn không vùng, .. trên là mái thì bấm vùng", "thông với sân, không tường, không cửa", "bỏ như sảnh thang máy: là phòng thì bấm vùng" (phòng sát ô dấu X cỡ giếng, không chữ THANG); dòng "không tên, không cửa" nay in cả khi cách cũ thắng.
       BLOCK MẶT BẰNG KHÔNG CÓ HỘP BAO (27/12, `HopBao`, `KhongHop` trong `Lenh.cs`): một kích thước góc ẩn trong block cửa động làm `GeometricExtents` ném lỗi cho cả block mặt bằng, trước đây bị bỏ im lặng nên không ra vùng nào. Nay hợp hộp các con đọc được; vẫn không có thì đọc như nằm trong khung và in `khong_hop_bao=`.
       SỐ M² KÈM TÊN PHÒNG (26/12, `ChuDienTich`; trường học): tên phòng không có "S =" thì đọc số m² cùng dòng tên hoặc mở đầu dòng ngay dưới tên ("P. Sinh hoạt đoàn" / "68.25m2 - 46 Người", cùng một chữ hay chữ rời kê sát dưới). Không đọc số m² đứng một mình, bảng thống kê, "m²/người", các dòng sau của nhãn.
       Số m² kiểu này khớp ≤ 5 % vùng cách thua thì được gộp nhiều mảnh của cách thắng làm một, nếu các mảnh kia không mang tên (HỌP, BẾP, PN1, SERVER cũng là tên, `LaTenKhoang`) hay số m² nào và ranh giữa các mảnh không có ký hiệu cửa (block cửa, hoặc cánh lùa trên layer có chữ CUA; cánh vẽ trên layer khác thì chưa nhận ra); gộp rồi vẫn có dòng `can_soat` "đã gộp theo số m² ghi ở tên phòng"; chữ `S = …` đứng riêng thì không (có khi là của cả khu). Số m² kèm tên chỉ dùng để CHỌN cách: có khi là m² cả căn, nên không so ở `SoChuS`, không gỡ dòng soát nào.
       PHẦN THÊM LÀ KHU KHÔNG VÙNG (26/12, `ThemKhongVung`): nhãn m² (cả "S = …" lẫn số kèm tên) hay là m² của cả phòng lẫn WC, thang hở, ban công ("P.201" / "28.8m2"). Trước khi đổi cụm vì m² hay tên phòng thì xét phần vùng mới phủ thêm (mảng từ 1 m²): có chữ hay thiết bị WC, chữ ban công, giặt, thông tầng, giếng trời, có nét bậc (nét nằm trên mép mảng là thang đã khoét, không tính), đè chỗ cách thắng đã bỏ,
       hoặc chỉ nối với vùng cũ qua cửa mà không mang tên phòng ⇒ không đổi, `can_soat` in "chưa đổi, phần thêm là thang, WC hoặc ban công" hay "chưa đổi, phần thêm chỉ vào được qua cửa: là phòng thì bấm vùng". Phần thêm mang tên phòng ("P.NGỦ 2") thì được miễn điều kiện qua cửa: một vùng phủ hai phòng còn hơn bỏ trống phòng có tên; trong phần thêm đó có WC, bậc, ban công thì vẫn không đổi, tên phòng còn trong `ten_khong_vung`. Đã có nhãn nói vùng mới đúng nên không tính dấu hiệu đoán theo cỡ, bề rộng: hình kín 0,25–0,9 m (vòng tròn thẻ cửa D2, cột góc phòng của Hoàng Anh 2), chữ GEN, HỘP / TRỤC KỸ THUẬT ghi cạnh hộp nhỏ trong phòng, chỗ bỏ vì "ô hẹp, buồng đệm", "hành lang bên" (hai phòng của trường học, nhãn 68,25 và 139).
       Cách thắng không có vùng nào ở đó (0 ⇒ SẢNH 386,9) thì vẫn lấy.
       In `ghep_cum=<n>: <m² cũ> => <m² mới>@x,y vì S=.. | tên ..`. Đo 31 khung thật: Hoàng Gia T1 (lễ tân 10,6 ⇒ 23,1; phòng ngủ 12,8 ⇒ 14,6; kho 1,8 ⇒ 3,0), karaoke SV T3 (PHÒNG VIP 16 tách khỏi hành lang),
       Hoàng Anh 2 T1 (10 phòng, trước chạy theo nét tủ, bồn), Hoàng Gia T2, T5 và Karaoke 123 T2 mỗi tầng một phòng (Karaoke 123 T2: tới chiều 24/12, sau đó không còn chỗ phải ghép); các khung khác và 15 khung lạ y nguyên. Nợ: chữ `S = …` đứng riêng nằm trong block chưa đọc.
       SO VỚI CHỮ S (24/12, `SoChuS` trong `Rai.cs`): bước 1 so m² từng vùng với chữ `S = … m²` nằm trong vùng (số m² kèm tên phòng không có "S =" thì không so). Lệch quá 15 % và quá 1,5 m² thì thêm dòng đầu `can_soat` ("chữ S = 31.36 m², vùng thiếu 7.37");
       chữ S không nằm trong vùng nào mà cách vùng gần nhất ≤ 3 m hoặc ≤ √S thì "không có vùng"; xa hơn, nằm trong ô X, hay tên gần nó nhất là khu bỏ (WC, thang, mái che) thì chỉ đếm ở `bo_qua=`, không báo. Chỉ báo, không đổi vùng. Vùng có đúng một chữ S lệch ≤ 5 % thì gỡ dòng nghi của phép so hai cách nằm trong vùng đó (`go_nghi=`), trừ dòng ô dấu X và dòng cụm chưa đổi. In `chu_s=… khop=… lech=… ngoai=…`.
       Đo 46 khung thật: 163 chữ S, bản cũ khớp 156, bản 24/12 khớp 159 (97,5 %). Còn lệch: bếp Hoàng Yến (ghi 31,36; máy 23,99, chưa cộng quầy), PHÒNG 22 Hoàng Anh 2 tầng 2 (ghi 42,8; máy 32,56), một phòng Hoàng Gia tầng 1 (ghi 17,9; máy 14,57), ô 55 m² dưới lỗ thông tầng Hoàng Gia tầng 4 (không vùng).
       S trên bản vẽ có khi tính cả WC, quầy hay bề dày tường (Hoàng Yến, bếp S = 31,36: vùng 23,99 + quầy lên món 6,94): dòng báo là chỗ phải xem, chưa chắc là lỗi. Hai phòng gộp làm một mà tổng S vẫn khớp thì chỉ đếm ở `gop=`, toạ độ ở `gop_tai=`; không vào `can_soat`, không có dấu soát.
       DẤU SOÁT TRÊN BẢN VẼ (24/12, `VeDauSoat` trong `LoaiTru.cs`; lời người dùng 18/12 "người chỉ soát một ít"): bước 1 vẽ ở mỗi chỗ của 30 dòng đầu `can_soat` và mọi dòng `ten_khong_vung` (hai chỗ cách nhau dưới 1 m chung một dấu) một vòng tròn đánh số kèm lý do, layer `PCCC_SOAT` không in.
       Vùng `PCCC_VUNG` có dòng `can_soat` / `ten_khong_vung` chỉ vào vẽ màu 30, vùng khác ByLayer. Phòng ≥ 2 m² bị bỏ ở "mọi phòng" (các dòng `bo_*=` có sẵn đa giác) vẽ ranh + lý do lên `PCCC_VUNG_BO` (`GhiBo`, `VeVungBo`; bỏ phòng mà vùng phủ từ 20 %); `bo_khoang_thang`, `bo_duoi_lo`, `bo_vun`, `bo_ve_thang` chỉ có toạ độ nên không vẽ.
       Lượt quét sau trong khung đó tự xoá dấu cũ. Mọi bước đọc nét, cột, chữ, vùng đều bỏ qua hai layer này. Bước 2 có thêm từ khoá `Them`: bấm điểm trong phòng thiếu vùng, các vùng đã có giữ nguyên; `NhanLai` xoá cả vùng vẽ / sửa tay.
       Khối cứng chạy quá 30 giây (không tính lúc chờ người bấm) thì dừng, lấy cách cũ; khối cứng xong mà cách cũ chạy tới 10 giây cuối của hạn gói 75 giây thì dừng, lấy khối cứng (24/12, trước đó mất hết vùng); cả hai in "chưa so được hai cách", và từ 26/12 thêm một dòng đầu `can_soat` kèm một dấu soát ở góc trên trái mặt bằng ("chưa so được hai cách, quét từng tầng"). Dòng `cach_vung=` in cách đã chọn và vì sao; `can_soat=` là chỗ hai cách khác nhau
       (tối đa 30): vùng chỉ cách kia có, vùng bên này trùm từ hai vùng bên kia, phòng bị bỏ trống một phần (mảng ≥ 2 m²), vùng lệch chữ S. Soát mấy chỗ đó trước.
       Đổi tay: từ khoá `Doicach` ở chỗ hỏi điểm của `PCCC_RAI`; spec `"cach":"tu" | "khoi" | "cu"`; cài đặt `cach_vung`. Bấm điểm (`PCCC_RAI`, `vung_tu_dong`, `PCCC_DIENTICH` từ khoá Vung): khối cứng
       trước, điểm nào không ra vùng thì điểm đó lấy cách cũ và in một dòng. `PCCC_DIENTICH` thường giữ cách cũ, gộp qua vách lửng (mục "Diện tích phòng").
       `vung_tu_dong` nhiều điểm: điểm nằm trong mảnh đã nhập vào vùng của điểm khác thì gom vào vùng đó (`gom_diem`), mỗi điểm thuộc đúng một vùng vẽ ra.
       Bước 1 in `ten_khong_vung=<n>: <chữ>@x,y; ...`: mỗi tên là một phòng phải soát trước khi rải; dòng `bo_*` có `@x,y` của từng mặt bị bỏ.
       Còn yếu: nhà phố `TESTVUNGBCHAY` quét riêng tầng 1 lấy khối cứng, dải 6,66 m² trước cửa hai cánh để trống (`can_soat` có chỉ); bản vẽ lớn quá 30 giây thì `can_soat` chỉ báo chưa so được hai cách, không chỉ ra chỗ khác nhau.
   (n) HỘP, GỜ NHÔ NGẮN CẠNH CỬA (24/12, karaoke SV; nối (g) và (i): hộp là tường dày thêm, không phải đầu vách; mã `NhoNgan`, `goTrong` trong `KhoiCung.cs`): hộp, cột con nhô ≤ 0,65 m khỏi mặt tường, nhìn sang
       MẶT tường đối diện, giữa để trống thì không bắc cầu từ hộp sang tường đó. Trước đó cầu bắc từ hộp 0,2 x 0,4 m áp má cửa sang tường bên kia, mất dải trước cửa rộng 0,9–1,2 m của mỗi phòng.
       Chỉ thay cầu khi khoảng trống trước hộp dài quá 1,5 m và quá 3 lần độ nhô, và ô cửa bên hông hộp rộng ≤ 1,2 m, hoặc ≤ 3 m và có ký hiệu cửa; hộp vẽ bằng nét rời (tường hai nét) vẫn bắc cầu như cũ; ô mặt tiền để trống giữ cầu cũ (không cho vùng ăn ra sân, ban công). Gờ là chỗ duy nhất ngăn hai phòng đều có chữ tên (kể cả cùng tên) thì cũng giữ cầu;
       tường đối diện chạy tiếp từ 0,5 m ở cả hai phía ô bên hông thì là tường lan can, giữ cầu (trừ khi ô đó có vẽ cửa). Karaoke SV: phòng 16,0–16,4 m² thành 20,2, đúng chữ S = 20,18.
   (o) NGOÀI NHÀ (24/12; bản duyệt Tân Tường Khang tầng 2, căn hộ Hoàng Văn Thụ tầng 1 không đặt đầu báo ở đó; mã `BoNgoaiNha` trong `SanTamCap.cs`, in `bo_ngoai_nha=`). Chỉ xét mặt ≤ 30 m² không tên phòng, sau khi khoét ô X.
       Hiên trước bậc tam cấp (L7a): một cạnh ≥ 1 m không cửa, ngay bên kia là ≥ 4 nét bậc cách đều 0,2–0,4 m phủ ≥ 0,7 bề ngang mặt, sau bậc cuối là một vùng khác, dải bậc không phải thang bộ, các phía còn lại giáp phòng khác dưới 0,9 m (từ 0,9 m là sảnh trong nhà: giữ vùng).
       Mái che, mái đua: đúng một phía áp phòng (≥ 1/2 phía đó, qua một bề dày tường ≤ 0,45 m; xa hơn là hai nhà cách nhau một khe), không cửa có cánh nào chạm mặt, phía đối diện nhìn ra 5 m không gặp nét nào.
       GIỮ vùng: có chữ SẢNH; hiên sâu quá 1,8 m có tường, khung cửa ở phía ngoài hoặc có chữ tên; mái che có chữ tên bất kỳ, sâu quá 2,5 m, có ô hở quá 0,3 m vào nhà, có một phía ngoài hở dở dang (quá 0,3 m mà chưa tới 0,9 phía đó), hoặc phía ngoài có khung cửa trượt / cửa cuốn / cửa sổ từ 0,6 m (L7 (a), (c) người dùng chốt 02/12).
       Ban công, lô gia (L7 (b), (c); `LaLoGia`): trọn một phía ngoài từ 1 m (≥ 0,9 phía đó, lệch hướng ≤ 30° tính một phía nên lan can cong là một phía) không tô hatch trong khi viền mặt có từ 1 m tường tô hatch (vòng hatch hẹp cỡ bề dày tường; hatch gạch lát phòng kề không tính),
       không khung cửa (cửa có cánh, hoặc khung kính từ 3 nét có hai nét cách dưới 80 mm trên layer bất kỳ), nét mép nằm trong 0,25 m và ngoài đó tới 5 m không còn nét; hoặc phía đó mở ra ô X không thang. Bỏ vùng khi có cửa sổ, vách kính nhìn vào nhà từ 0,6 m và không có cạnh hở quá 0,3 m sang phòng khác;
       phía ô X thì còn phải không có cửa có cánh. Thiếu kính, hoặc kề ô X mà có cửa có cánh: chỉ `can_soat`. Dương (nhà phố): ban công cong lửng 11,13, lô gia sau P.103 5,30, khoảng trống sau P.M02 6,1.
       Âm: tường ngoài có hatch, mặt kính khung 4 nét (mọi layer), hành lang trong nhà có cửa thoát ở đầu hồi, bản vẽ không hatch tường (kể cả khi phòng kề có hatch gạch), sảnh lửng có cửa, còn nét nhà khác trong 5 m.
       Chưa phân biệt được: phòng không tên có mặt ngoài kính vẽ hai nét ngoài layer cửa, lại có cửa sổ nhìn vào nhà thì bị bỏ như lô gia (có dòng in); ngược lại, lô gia có lan can ngoài trời vẽ từ 3 nét như khung kính thì giữ vùng; phòng nhỏ sâu dưới 2,5 m, không tên, không cửa có cánh, áp sát tường nhà thì bị bỏ như mái che (có dòng in); quá nửa phía ngoài có từ hai lớp nét thì thêm dấu soát "coi là mái che: chỗ này chưa có vùng".
   (p) HATCH PHỦ MỘT PHẦN (24/12, `MatKhongRai` trong `NhanVung.cs`): hatch gạch chéo chỉ làm mất vùng khi phủ ≥ 90 % mặt; phủ 50–90 % thì giữ vùng, ghi `can_soat`. Trước đó thử đúng một điểm tâm: tâm xưởng Tân Tường Khang tầng 1
       rơi vào dải hatch đường thoát nạn nên mất cả xưởng 2.836 m² (43 đầu báo duyệt). Ô có dấu X vẫn xét theo tâm.
   (q) PHÒNG BỊ BỎ IM LẶNG VÌ VÀI MM (24/12): `MatTrongKhoi` (mép khối lệch nhau 1–2 mm làm điểm thử rơi vào tường: hành lang 8,7 m² trước thang máy Hoàng Văn Thụ); `KheCot` (khe lún ≤ 30 mm giữa hai cột là tường, không phải lối đi);
       `TuongTuaCot` (khúc tường từ má cửa tới cột thiếu một nét viền vì lớp trát bọc cột: năm phòng học cánh trái trường Nguyễn Huệ). Khúc tường chỉ nối khi trong ô có vẽ cửa hoặc cửa sổ; ô để trống vẫn là ô mở.
   (r) SẢNH TRƯỚC THANG MÁY (24/12, `SanhThangMay`; nối 07/12 (7)): mặt 1–6 m², chỗ hẹp nhất ≥ 0,9 m, thông thẳng (≤ 0,6 m, không nét tường) vào giếng thang máy ≥ 0,7 m và có cửa có cánh sang một PHÒNG là vùng. Chỉ có cửa từ hành lang, buồng thang thì là buồng đệm: không vùng (L6). Chữ lấy từ TRONG block cửa là nhãn của cửa, không phải tên sảnh; chữ rời của người vẽ nằm trên cung cánh cửa vẫn là tên.
   (s) NÉT TRÊN LAYER TẮT IN (24/12, đường chéo khung in cắt góc sảnh Hoàng Gia tầng 1): cách cũ không đọc làm tường, trừ layer tên có TUONG / WALL / COT / VACH; khối cứng chỉ bỏ layer Defpoints, layer tắt in tên khác vẫn đọc. Nét con trong block đặt trên layer in được vẫn đọc. Bỏ rồi mà không ra vùng nào thì in tên layer và số nét đã bỏ.
   P. DỤNG CỤ VỆ SINH là kho, không phải WC: có vùng (24/12, bản duyệt trường Nguyễn Huệ có đầu báo).
   ĐỐI CHIẾU BẢN VẼ ĐÃ DUYỆT (24/12, cách `tu`; 12 mặt bằng, 401 đầu báo, quét theo 15 khung = 552 lượt đầu báo): đầu báo duyệt nằm ngoài vùng 35 thành 6, vùng không có đầu báo duyệt 26 thành 11, mảng trống từ 12 m² 4 thành 0.
       Khớp hẳn: Hoàng Anh 2 tầng 1, 2; Tân Tường Khang tầng 1, 2; Hoàng Gia tầng 1, 2; ba nhà Vân Hồng. Trường Nguyễn Huệ tầng 2 đủ 141/141 đầu báo, thừa năm ô 4,5–15,2 m².
       Căn hộ Hoàng Văn Thụ tầng 1 và lửng: dải 1,2 m, P.GIẶT, ban công cong đã đúng (24/12 tối). Còn lệch ô X 17 m² trục 5–6 tầng lửng (và dải 1,2 m ngay dưới nó khi quét kèm tầng lửng):
       bản duyệt có đầu báo, mẫu vẽ tay 02/12 và câu "Không rải" 23/12 thì không vùng. Đang chờ người dùng.

## LUẬT 05/12 (người dùng chốt trên `loivungBC.dwg`) — THẮNG mọi luật dưới khi mâu thuẫn; mã: CHƯA (mốc VUNG_LOIVUNG, runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_LOIVUNG.md`)
Yêu cầu nguyên văn: "phải vẽ 1 vùng polyline bao quanh gian phòng (Trừ lỗ thang, lỗ thông tầng, ban công, sảnh thông tầng, khu vực thoáng bên ngoài nhà
không có cửa). Tôi muốn plugin vùng rải phải rải được mọi công trình chứ không phải nhớ lại mấy công trình cũ". Plugin phải nhận nét theo HÌNH,
tên layer chỉ là gợi ý phụ (bản vẽ này: tường T1/T2 là polyline layer `0`, TH layer `. TEXT`; INSERT layer `tuong` là bóng trục). Điều tra:
`12_KET_QUA/VUNG_LOIVUNG_05_12/dieu_tra/` (không commit).
1. Khoảng trống chỉ có cột = MỘT vùng; không suy dầm từ cột thẳng hàng. Dầm thật = nét đứt hoặc liền + tên / kích thước dầm, có mặt cắt dầm để lấy
   chiều cao (chỉ dùng chia khoang khi rải, `dam_khoang.md`).
2. Vách kính / cửa sổ giữa hai không gian = ranh vùng. Mép vùng lấy mặt TRONG (thông thủy), không phủ bì ra phía ngoài.
3. Buồng thang bộ có cửa ⇒ trừ CẢ buồng (vế, chiếu nghỉ, khoảng trước thang trong buồng). Thang hở giữa sảnh ⇒ trừ phần bậc.
4. Hành lang thoát nạn / lối đi quanh nhà không tường bao (TH chữ L, cos +0.000) ⇒ ngoài nhà, không vùng.
5. Ban công (lan can + mặt nhà, cửa từ phòng mở ra) ⇒ không vùng. Dải có thang xuống + cửa xếp mở ra ngoài (T2 trục 1–2) ⇒ ngoài nhà.
6. Phòng kín không cửa ⇒ "phòng không sử dụng", không vùng (mọi cỡ).
7. Ô X (lỗ / sảnh thông tầng, kể cả thang trong ô X): X ở MỌI tầng tại vị trí đó ⇒ không vùng; có tầng không X ⇒ tầng CAO NHẤT có X rải vùng
   (ôm ô X). Thay luật 23/11 (vùng riêng đỉnh sảnh) và L5 (a)(b) 02/12. Chỉ quét một tầng: coi như tầng cao nhất có X ⇒ có vùng + cảnh báo.
8a. LUẬT 07/12 — CÁCH ĐIỂM NÚT (người dùng đề xuất + chốt 07/12, thử trên `gian phòng.dwg`, `nha pho.dwg` T1; bản thử Python + ảnh ở
   `12_KET_QUA/THU_DIEM_NUT_07_12/`, `nut4.py`): nút = chỗ 2 nét tường gặp nhau thành góc; nối nút theo nét tường; vòng kín nhỏ nhất = gian.
   (1) Khe thẳng hàng trên đường tường ≤ 3 m LUÔN nối: có cánh cửa (bản lề ở một đầu khe, cánh đóng dọc khe), cửa sổ / kính (≥ 3 nét song song trong
   bề dày tường), nét bậc / ngưỡng nằm dọc khe (P.giặt: tách hành lang từ nét bậc đầu tiên), và khe KHÔNG có gì (giữa hai má tường có nắp). Cầu
   không được cắt ngang nét tường khác; đầu là cột / chữ T thì không phải má tường (tránh chặt vụn hành lang).
   (2) Cột = ô hatch SOLID nhỏ gần vuông: chỉ dùng khép kín; mép vùng KẺ THẲNG qua cột. Khấc do TƯỜNG / VÁCH thì kẻ theo khấc. Mép hành lang trước
   miệng giếng thang máy kẻ thẳng (không bo vào giếng).
   (3) Thang hở trong hành lang: trừ từng vế, vế kéo theo trục tới tường nếu ≤ 1,5 m (chiếu nghỉ); phần trước cửa thang thuộc hành lang.
   Buồng thang có cửa + sảnh trước thang ≤ 6 m² (L6): không vùng.
   (4) Tầng trên: ghép mặt bằng tầng trên, chiếu ô X xuống ⇒ phần tầng dưới nằm dưới ô X không vùng (V9 trục 1–2, V11, phòng nhỏ dưới ô X 2,3 x 1,1,
   phần P.101 dưới vế thang; phần ngoài ô X giữ vùng).
   (5) Sảnh sát mặt tiền, vào bằng bậc tam cấp không có cửa ⇒ bỏ (L7). Khối mặt tiền không cửa (ô X cong, ram) ⇒ không vùng.
   (6) THAY câu cuối luật 7 (người dùng chốt 07/12 chiều): ô X tầng k CHỈ có vùng (ôm ô X) khi tầng k+1 tại vị trí đó CÓ SÀN (không còn dấu X).
   Không có / không quét tầng trên ⇒ phần ô X KHÔNG vùng (không còn "coi như tầng cao nhất có X ⇒ có vùng + cảnh báo"). Ô X phải TÁCH khỏi
   phòng: ranh là vách kính / lan can / mép ô X gần nhất (vd nhà phố lửng: V1 tách ở vách kính trục 6, V4 tách phần thông tầng, V6 tách ô X 2,3 x 1,1).
   NGƯỜI DÙNG 23/12, trả lời câu "Ô dấu X lớn không có thang, khi quét một tầng, có rải đầu báo không?": "Không rải" ⇒ quét MỘT tầng, ô X không có thang thì không
   vùng, không đầu báo, kể cả ô to cỡ sảnh (Hoàng Gia T5 173,5 m²; đến 23/12 máy vẫn vẽ vùng theo lời 23/11). Ô X có thang: một vùng ôm cả ô (L5 (b)). Trên có trần mà cần
   đầu báo thì bấm một điểm trong ô. Mã 23/12, in `bo_o_x_lon=N m2=..`.
   NGƯỜI DÙNG 27/12, trả lời câu "Gian xưởng 425 m² có dấu X, phía trên là mái: có rải đầu báo không?" (hình tầng lửng một nhà xưởng, hồ sơ duyệt đặt 16 đầu báo trong ô X đó): "Có rải" ⇒ ô X lớn mà phía
   trên là MÁI là gian phòng cao thông tầng: CÓ vùng ở tầng có dấu X, đầu báo lắp dưới mái, kể cả ô trên 300 m² (trước đây coi là sân). Chỉ thay lời 23/12 cho riêng trường hợp này. Vẫn không vùng: sân,
   giếng trời, lỗ hở trời, ô mà tầng trên còn dấu X, ô chưa biết phía trên là gì.
   Mã 27/12 (`ChuaRoMai`, `VienOX` trong `SanTamCap.cs`; cả hai cách nhận vùng, cách cũ dùng lại quyết định của khối cứng). Ô từ 60 m², không thang, không phải dải dài hẹp (khe giữa hai khối) là CÓ MÁI khi đủ:
   (i) viền kín: phần trống, một nét, lan can ≤ 15 % chu vi, cộng vách mỏng dưới 80 mm ≤ 25 %; lan can hai nét cách tới 100 mm không phải tường; (ii) tường ngoài nhà (3 m bên kia không phòng, không tường; hè, lam vẽ nét mảnh thì kệ; tường chạy ra xa hơn 3 m mà không có phòng kín là chưa rõ, không tính) từ 1/5 chu vi; (iii) phòng quanh ô không lấy sáng từ ô:
   cửa sổ nhìn vào ô dưới 1/4 phần giáp phòng và không có ở hai phía (cửa sổ ba nét đều, cửa sổ vẽ đè lên tường cũng nhận: `GiapMo`); (iv) có cửa sổ ở tường ngoài (cổng, cửa cuốn vẽ nép một bên tường không phải), hoặc ô kẹp giữa phòng, không phải hành lang, ở hai phía đối nhau mà
   không cửa sổ nào nhìn vào ô (gian trên 300 m² thì được có cửa sổ trên vách ngăn 100 mm: văn phòng trong xưởng); (v) trong ô không có chữ SÂN, LỘ THIÊN, NGOÀI TRỜI, VƯỜN,
   GIẾNG TRỜI, HỞ TRỜI, LẤY SÁNG, LAN CAN, MÁI..; (vi) không phải mặt bằng thấp nhất (tầng 1 không có trệt, hầm), mặt bằng mái, tum, sân thượng, tầng thượng; (vii) không có vách chia ô thành hai gian. Vùng là mặt theo tường (mặt trừ ô X mà còn lọt ô vuông 1,2 m thì phần đó là hành lang: vùng riêng, xét trên chính ô), giếng thang máy, hộp gen có dấu X riêng trong ô vẫn không vùng, dấu X lệch hay vẽ hai dấu X trong một gian cũng vậy; quét nhiều tầng: ở tầng cao nhất có dấu X.
   In `o_x_co_mai=N m2=..`, dòng `can_soat` "ô dấu X coi là có mái: hở trời, hoặc tầng trên còn dấu X thì xoá vùng". Không đủ: không vùng, từ 60 m² luôn có dòng "ô dấu X lớn không vùng, <lý do> (số đo viền): trên là mái thì bấm vùng"; viền ô có cửa có cánh thì vẫn là câu cũ "có hai nét chéo, đã bỏ: là phòng thì bấm vùng".
   Còn bỏ (bấm vùng): sảnh thông tầng, xưởng có tầng lửng nhìn xuống qua lan can; gian một phía giáp nhà mà ba tường ngoài không cửa sổ (vẽ y như sân sau có tường rào); xưởng vách tôn, vách panel mỏng dưới 80 mm; gian có rãnh nước hai nét sát tường ngoài (máy thấy như tường); gian ngăn với hành lang bằng vách hai nét 100 mm (vẽ y như lan can).
   Có thể có vùng nhầm, có dấu soát: sân, sân thượng khép kín giữa hai khối nhà mà không vẽ cửa sổ nào ra sân và tên mặt bằng không nói là sân thượng; cổng vẽ ba nét đều kín bề dày tường rào.
   Quyết định có mái dựa vào khối cứng; ép `"cach":"cu"` thì đo bằng nét nên có thể khác.
   Quét NHIỀU tầng (23/12 chiều, suy từ câu trên và luật 07/12): ô X lớn ở tầng CAO NHẤT đã quét cũng xét như vậy, không thang thì không vùng; ô đó vẫn chiếu xuống tầng dưới (`ChieuThongTang`), nên sân
   thượng hở trời nằm dưới dấu X của tầng trên hết vùng. Phòng có tên (PHÒNG / P. / KHO) nằm trọn dưới dấu X mà dấu X còn trùm mặt khác là phòng có mái riêng: giữ vùng, in `mai_rieng=`; dấu X trùng đúng một
   phòng thì bỏ như 30/11. Quét riêng một tầng thì máy không biết phía trên có mái: spec thêm `"hop_tren"` = khung mặt bằng tầng ngay trên (chỉ đọc dấu X, không vẽ vùng ở đó). Hoàng Gia T4 kèm `hop_tren` T5:
   17 vùng, phòng đúng 17 / 17, P.KT 20,69 còn, sân 155 m² hết vùng. Chỉ quét riêng T4 thì sân vẫn có vùng: xoá tay hoặc quét lại kèm tầng 5.
   Ô X lớn mà chỉ MỘT trong hai cách nhận vùng nhận ra và bỏ thì cách kia cũng bỏ (vùng nằm ≥ 80 % trong ô), ghi ở `can_soat`; chỉ có khi máy tự chọn, ép `"cach"` thì không.
   (7) Sảnh trước thang máy lửng 2,86 m² (cửa sang phòng): người dùng trả lời "không" cho câu hỏi "có bỏ không" ⇒ GIỮ vùng.
   (8) Mép vùng phải sát mặt tường: không có gấp khúc khi không có nét (lửng V2 trục 2, V4).
8. Ca cũ trong `chay_thu.ps1` đổi số vì luật này ⇒ cập nhật số mới + danh sách, ảnh trước / sau gửi người dùng; không vá riêng cho ca cũ.
9. Giữ: WC không vùng. L8 (chia vùng rải theo bậc / chữ / gấp khúc, 02/12) chưa có mã, để ngoài mốc này.
- Mã S1 (nhận nét theo hình, `07_CAD/07_KIEN_TRUC/cad/NetHinh.cs`, gọi từ `ThuNet` / `MatChon`): block bóng trục (vòng 0,2–1 m + vạch / chữ, không hatch)
  và thẻ / ký hiệu có chữ ≤ 2 m hoặc có WIPEOUT không làm tường, không bật lượt chỉ-tường; vòng textbox của hatch bỏ (cả gạch chéo); nét dưới WIPEOUT
  bỏ (chỉ WIPEOUT trong block thẻ / cửa: WIPEOUT rời có thể nằm dưới nét); LEADER bỏ; MÂY KHOANH SỬA ĐỔI (REVCLOUD) bỏ ở cả hai cách, kể cả trong block, dù nằm layer tường (23/12, `MayKhoanh`, in `may=N`): polyline từ 8 cung 110° cùng chiều (bulge 0,5206), chiếm ≥ 80 % số đoạn, quá nửa số đỉnh nối hai cung gãy ≥ 45°; Hoàng Anh 2 T1 hành lang 18,5 x 1,8 m bị chắn mất. Lan can vỏ sò, hốc vòm, tường cọc nhồi (cung khác 110°) vẫn là tường. Chưa nhận: mây trong block tỉ lệ X khác Y (cách cũ), Polyline2d đời cũ, mây vẽ tay; kính = ≥ 3 nét song song cách ≤ 80 mm, dày 40–300 mm trên layer
  cửa / cửa sổ, hai đầu chạm tường ⇒ ranh phòng; lượt chỉ-tường KHÔNG dựng hatch layer thường (ô cột hatch ngoài nhà sẽ khép khe giữa cột, trái luật 1, 4)
  mà đếm dải hatch tường (t = 2A/P 0,08–0,3 m, dài ≥ 3t) MỚI (có cạnh ≥ 0,3 m không nằm trên nét tường): ≥ 1/4 số dải ⇒ tên layer không đủ tin, bỏ lượt
  chỉ-tường, dựng bằng mọi nét (khung 5 hoc_bao_chay: nhận lượt chỉ-tường khi ≥ 1 phòng thì mất vách không hatch, gộp 4 phòng; S1 vòng 2); lan can = cặp 30–120 mm không hatch, gần cùng dài, đầu chạm tường
  (chỉ đếm `net_hinh lan_can=`, S3 dùng). Test `chay_thu.ps1` E89.

## GIAN PHÒNG (người dùng 01/12) — đọc TRƯỚC mọi luật dưới, áp cho plugin và cho AI vẽ vùng bằng spec
Nguyên văn (01/12, câu C, tiền phòng WC 1,4 x 1,8 m căn TM-21 khung 7): "Tại sao bạn lại nghĩ là 1 phòng riêng, bạn hiểu gian phòng là gì không, phải có
tường hoặc vách hoặc cửa đi qua, còn vị trí đó có gì? không có gì cả. Gộp lại vùng cho tôi."
- Một GIAN PHÒNG phải được bao bởi TƯỜNG, VÁCH hoặc CỬA ĐI. Chỗ không có gì (không tường, không vách, không cửa) KHÔNG phải ranh phòng: hai phía là MỘT vùng.
- Ranh "ảo" do thuật toán tự khép (khép khe thẳng hàng, nắp đầu tường, ranh mặt con khi dựng lại bằng vách hai nét) mà trên bản vẽ không có tường /
  vách / cửa thì không được tách vùng. Mặt có cả MỘT PHÍA để trống (cạnh ảo dài ≥ 0,9 bề ngang của mặt theo phương đó, không nét tường / vách, ký hiệu
  cửa phủ < 1/2) không phải gian riêng: gộp với mặt bên kia (qua dải bề dày tường hai nét nếu có). Dải ≤ 6 m² rộng TB ≥ 0,3 m sau một khe khép ảo mà
  không thông tiếp phòng nào là phần còn lại của phòng: gộp vào phòng (phòng 2 TM-21: khe 2,8 m giữa nắp vách và má cửa sổ chẻ dải 0,7 x 2,8 m).
- Không mâu thuẫn với (2/) 20:50: vách lửng CÓ vách thật; khe cỡ ô cửa ở đầu vách / giữa hai má tường chỉ chiếm MỘT PHẦN cạnh ⇒ coi như ô cửa,
  hai vùng khi rải. Ô trống nhỏ CÓ tường + cửa bao quanh vẫn khoanh (khung 5: 7 ô 2,59–2,75 m²).
- Plugin (E2 01/12): `GopGianPhong` trong `TachVachHai` (`07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`), in `gop_gian_phong=N` cùng dòng `tach_vach_hai_net`.
  Mặt bằng thường (không qua dựng lại vách hai nét) gộp ô / sảnh nhỏ theo `GopMatNho` như cũ. Test chay_thu khung 7 (tiền phòng TM-03, TM-21 2,52 gộp,
  21,08 → 23,74; phòng 2 TM-21 10,08 → 12,04).
- [02/12 người dùng chốt: GIAN dùng cho diện tích; VÙNG RẢI còn chia tiếp ở BẬC, CHỮ TÊN PHÒNG (kề hành lang / mặt tên khác) và chỗ GẤP KHÚC hành lang,
  dù không tường / vách / cửa. Mục VÙNG MẪU NHÀ PHỐ L8.]
- Khép khe theo ô cửa (P3 02/12, mốc VUNG_TRUONGHOC_NHAPHO; truonghoc.dxf nổ block: cửa sổ / ngưỡng / khung kính trên layer thường `N_THAY*`, không vào
  tập nét tường). "Nét ô cửa" = nét layer thường dài ≥ 0,3 m, song song khe, nằm trên đường khe (≤ 10 mm), không thuộc nhóm bậc (bước đều d / 2d hoặc ±d,
  d 0,18–0,37 m; khung cửa sổ cách 170 / 185 / 200 mm cùng phía không phải bậc). Khe giữa hai đầu tường thẳng hàng là Ô CỬA (khép như có ký hiệu cửa) khi:
  (1) có cung cánh cửa cắt khe (hộp cung cánh cách khe ≤ 0,35 m, không đòi phủ 25 %) VÀ hợp (hộp cửa ∪ nét ô cửa) phủ ≥ 80 % khe (phòng học: cửa đôi
  1,0 m + cửa sổ 3,1 m phủ khe 4,1 m); hoặc (2) không cửa: nét ô cửa phủ ≥ 80 % khe VÀ ≥ 80 % một đường song song cách 50–350 mm (ô cửa sổ / cửa kính
  trong lòng tường, nét trên CẢ hai mặt tường: phòng 78,31). Nét cửa sổ chỉ ở một mặt (dải lam, lô gia ngoài kính: S11 / N1) không khép. Nét ô cửa
  KHÔNG vào tập dựng mặt (nét lam xiên giữ nguyên). Mã: `phuO`, `laBac` trong `CacMat` (`NhanVung.cs`), tham số `netCua` (= nét lượt chỉ-tường).
  Test chay_thu E83 (dương: cửa + cửa sổ), E86 (dương: hai mặt), E84 (âm: một mặt), E85 (âm: nhóm bậc).
- Khe 10–30 mm (P3 02/12; truonghoc lỗ X: đáy khối cột y 44772 và đỉnh hộp 600 x 800 y 44752 cách 20 mm): nối từ MỌI đầu nét (đầu hở hoặc GÓC khối kín)
  theo tia kéo dài của nét (cos ≥ 0,98) tới nét KHÔNG song song (|sin| ≥ 0,5) không chạm đầu đó. Nét song song cách 20–60 mm (vách hai nét, kính,
  khung cửa) không nối. ≤ 10 mm giữ luật cũ (điểm gần nhất). Mã: bước 1c `CacMat` (`dTia`). Test chay_thu E87 (dương 20 mm), E88 (âm 40 mm).

## VÙNG MẪU NHÀ PHỐ (người dùng vẽ tay + chốt 02/12) — L1–L8, THẮNG mọi luật cũ trái nó
Nguồn: `07_CAD/04_KIEM_THU/file_cad_test/nha_pho_da_Ve_vung.dwg` (cùng mặt bằng TESTVUNGBCHAY, toạ độ khác); bằng chứng `../mau/hoc-vung-mau-nha-pho.md`,
bảng mọi ô (lý do, dấu hiệu, plugin làm gì) `12_KET_QUA/VUNG_MAU_NHAPHO/P3_ly_do/ly_do_vung.md` (không commit). Người dùng 02/12: dùng plugin tối đa,
hạn chế AI ⇒ mỗi luật là ĐIỀU KIỆN đọc được từ bản vẽ (nét, layer, block, chữ, cung cánh, bậc, dấu X, cạnh hở, diện tích). CHƯA CÓ MÃ (mốc sửa sau;
L1 + L2 sửa chung mốc truonghoc, người dùng chốt 02/12). Toạ độ mm của bản nhà phố.
- L1 MÉP THEO MẶT TƯỜNG PHÍA PHÒNG. Cạnh vùng (≥ 0,3 m) có nét tường / vách song song ở PHÍA TRONG vùng cách 30–250 mm, chồng ≥ 50 %, dải giữa chỉ là
  lòng tường hai nét, tường vẽ chữ nhật kín, khe ô cửa, cánh cửa đóng hoặc tường bao hộp kỹ thuật ⇒ dời cạnh về nét đó. Khấc thật sâu ≥ 0,3 m và dài
  > 1,2 m GIỮ, không kẻ thẳng. Cột lồi giữ luật 28/11 (`tuong_cot.md`: kẻ theo mặt tường, cột nằm trong vùng). Ô X / hộp kỹ thuật khoét theo MẶT NGOÀI
  tường bao hộp. Dương: tầng 1 phòng 21,12 (ô cửa WC: mặt x 10099, plugin 10299); lửng 21,12 (tường ngoài chữ nhật kín 100: y 12837, plugin 12937);
  lửng 21,46 (cửa sổ giữa 2 cột: x 41145, plugin mặt cột 41245); lửng 9,84 (hộp X: 8040, plugin lòng hộp 8138 ⇒ 10,17); tầng 1 9,85 (khấc 7225 / 6725,
  plugin kẻ thẳng 6825). Âm: 6 vùng đã khớp mẫu không đổi; cột 200 lồi 100 trong tường lửng vẫn trong vùng.
- L2 Ô CỬA KHÉP PHÍA PHÒNG. Ô cửa đi / cửa sổ (nét layer cửa bị bỏ khi dựng mặt) khép bằng đoạn nối hai đầu mặt tường PHÍA PHÒNG đang dựng (thẳng hàng
  mặt tường kề), không qua mặt xa, không theo mặt cột. Dương: như L1 (ô cửa WC tầng 1 và lửng, cửa sổ giữa cột, cửa cuối hành lang tầng 1 x 14198).
  Âm: cửa đi cắt ngang hành lang vẫn tách hai vùng (26/11 (2)). Cùng gốc khép ô cửa của mốc truonghoc (`TRUONGHOC_DXF.md` mục 3).
- L3 GIAN PHÒNG CHO MỌI MẶT BẰNG (mở mục GIAN PHÒNG trên ra ngoài `TachVachHai`). Hai mặt kề mà cạnh chung KHÔNG có nét tường / vách, không ô cửa có
  cánh (cung cánh phủ ≥ 1/2 cạnh), chỉ là khép ảo, nét bậc trong nhà hoặc mép thiết bị ⇒ MỘT vùng; gộp TRƯỚC `PhongThat`, `GopMatNho` và lọc WC theo
  thiết bị. L3 cho ra GIAN (dùng cho diện tích, L8 (c)); VÙNG RẢI là gian cắt tiếp theo L8 (bậc, chữ tên phòng, gấp khúc hành lang). Dương: dải bếp mở 3,5 x 1,55 m
  (chậu, tủ lạnh) không tường, không bậc với phòng 15,19 ⇒ một vùng 20,44; hốc 0,9 x 2,65 m trước thang trái tầng 1 (thông hành lang, cửa chỉ ở phía
  thang và phía sân sau) cùng gian hành lang. Âm: sảnh có cửa đi từ hành lang (L6) không gộp; ô nhỏ qua ô cửa có cánh (26/11 (3)) vẫn tách; ô thông
  lối CÓ bậc ⇒ L8 (a) tách vùng rải ("P.giặt"); mặt có chữ tên phòng kề hành lang ⇒ L8 (d) tách vùng rải.
  [24/12 khối cứng `DaiHep`: P.M01 lửng 21,73 + dải 5,04 mở thẳng sang phòng ⇒ 26,76 một vùng. Âm: dải giữa phòng học và lam chắn nắng, cửa sổ vẽ 1–2 nét (trường học T2).]
  [26/12 khối cứng: (1) hốc miệng không cửa vào hành lang chữ L, T không chữ cũng về hành lang (`HinhHanhLang` trong `NhapDaiMo`): nhà ở xã hội tầng 2, hốc 2,12 + 116,22 ⇒ 118,34. Âm: hốc có bậc (thang hở), hốc có lavabo, lô gia lan can.
  (2) gian phụ không chữ ≥ 3 m², hẹp nhất ≥ 0,9 m, cửa có cánh mở thẳng ra hành lang ⇒ vùng riêng (`DaiHep` (c)): gian rác 3,24. Âm: mặt có bậc trên biên (karaoke b6 6,84), buồng đệm thông sang buồng thang, phía ngoài toàn lan can,
  nét chéo dấu X, cửa mở từ phòng (ban công). Gian trong 2,17 rộng 0,8 m dưới ngưỡng ⇒ chỉ dòng `can_soat`.]
- L4 THIẾT BỊ BẾP KHÔNG LÀM WC. Lưới phụ `bo_wc_thiet_bi` chỉ xét SAU L3; hình chữ nhật góc vuông (không đoạn cong) và block tên có SINK / TULANH /
  FRIDGE / BEP / STOVE không tính là thiết bị WC khi mặt không có bồn cầu / tiểu nam. Dương: dải bếp 5,3 m² (`bo_wc_thiet_bi m2=5.3`). Âm: 10 buồng WC tầng 1 +
  lửng có bồn cầu (18 thiết bị nhận theo hình) vẫn bỏ.
- L5 Ô X THÔNG TẦNG (người dùng chốt 02/12 câu 1 + 3; THAY gạch 28/11 "lỗ DỪNG ở k: ô X tầng k là vùng riêng" ở `cua_thang_khu.md` mục Thang, và
  `khoet_thang` / L7 20/11 cho thang nằm TRONG ô X):
  (a) Ô X KHÔNG có thang (không `HinhBac` trong hộp ô X), không nhận ra là có mái (27/12, 8a (6)) ⇒ tầng đó không có sàn ⇒ KHÔNG vùng, kể cả khi là tầng cao nhất đã quét; tầng ngay dưới cũng
  không vùng (30/11 giữ). In dòng `bo_o_x_lon=N m2=..` để soát. [Có mã 24/12, cả ô nhỏ cỡ giếng.] Dương: lửng 2,48 (ô X 2,3 x 1,1 trên phòng nhỏ có cửa tầng 1), 19,68, 9,4 (trên tam
  cấp mặt tiền); giếng trời sau 1,8 x 2,65 (đã đúng). Âm: (b).
  (b) Ô X CÓ thang (≥ 4 nét bậc song song cách 0,2–0,35 m nằm trong hộp ô X) ⇒ ở tầng cao nhất có ô X đó: MỘT vùng ôm TOÀN BỘ ô X, cả thang, không
  khoét thang; các tầng dưới của ô X đó: không vùng. [Có mã 24/12: `ThangTrongOX`, kể cả chỉ quét một tầng; lửng ra 9,7. Thang chiếm từ 1/2 diện tích ô thì là buồng thang: không vùng.] Dương: lửng 3,6 x 2,7 = 9,72 (13 bậc 0,7 m cách 250; plugin khoét 2,7 còn 7,0); tầng 1 dưới đó
  (vế thang lên lửng) không vùng (plugin đã đúng, `bo_duoi_lo 9.52`). Âm: thang ngoài ô X giữ luật thang cũ (`cua_thang_khu.md`).
  (c) Lan can vẽ trên layer cửa (nét / polyline song song dài ≥ 2 m, dày 0,05–0,25 m, không cung cánh, không khung kính cửa sổ) là BIÊN ô X / vùng, không
  vượt qua. Dương: ô X lửng 19,68 vượt lan can x 64346–64546 (`NA_09. CUA`) tới mép mái 65120 rồi khoét "ram" (22 → 19,68). Âm: cửa sổ, cửa có cung cánh (L2).
- L6 SẢNH / BUỒNG ĐỆM TRƯỚC THANG (người dùng chốt 02/12 câu 2 "có gì đâu"; THAY 28/11 (4) và E46 `sanh_thang_bo` ở mục Luật vùng). Mặt kề hộp thang bộ
  (≤ 0,6 m) hoặc giếng thang máy, ngăn hành lang bằng Ô CỬA CÓ CÁNH (cung cánh ở cạnh chung), không chữ tên, không thiết bị, ≤ 6 m² ⇒ KHÔNG vùng,
  KHÔNG gộp hành lang. Dương: lửng 2,5 m² (cửa 900 từ hành lang + cửa vào thang); tầng 1 cùng chỗ 2,3 x 1,2 m (cửa từ hành lang + cửa sang sảnh thang
  máy; plugin chỉ báo vụn); lửng trước thang trái (cửa từ hành lang). Âm: hốc trước thang thông hành lang KHÔNG cửa ⇒ L3 gộp (hốc tầng 1 0,9 x 2,65 m);
  sảnh thang máy mở thẳng ra hành lang vẫn thuộc hành lang (21/11, tầng 1 8,96).
  [24/12, bản thẩm duyệt có đầu báo: dải 1,2 x 3,2 m tầng 1 giữa cửa lùa P.102 và vách kính, thông ra sảnh trước, là lối đi có cửa ⇒ vùng riêng 3,87 (`loi_di_hep`). Quét kèm tầng lửng thì dải này nằm ngay dưới
  ô X 17 m² không thang nên không vùng (30/11).]
- L7 NGOÀI NHÀ (người dùng chốt 02/12 câu 4).
  (a) Mặt có CẠNH HỞ dài ≥ 1 m — không nét layer tường, không ô cửa (cung cánh, khung cửa sổ, block cửa), chỉ nét thấy / nét mảnh (bậc tam cấp, bó vỉa,
  bồn cây) hoặc khép ảo — mà bên kia cạnh hở là tam cấp (≥ 4 bậc song song), sân (layer / block / hatch cây, cỏ) hoặc ngoài đường bao mặt bằng ⇒ hiên /
  sân ngoài nhà: không vùng. Dương: tầng 1 hiên mặt tiền 2,0 x 4,1 m (cạnh 3,7 m chỉ nét thấy kề tam cấp 8 bậc cách 269; cạnh 1,1 m kề sân 1290 nét
  `NA_13. CAY`), plugin vùng 7,64. Âm: phòng có cửa đi / cửa sổ trên mọi cạnh ra sân vẫn vùng.
  (b) Mặt tầng trên chồng ≥ 50 % lên mặt ngoài nhà (a) của tầng ngay dưới (ghép tầng như `PhanTangX`) và KHÔNG có ô cửa có cánh / cửa sổ trên biên
  (chỉ tường, lan can, mép sàn) ⇒ ngoài nhà. [Có mã 24/12, khối cứng (o): xét theo mép lan can và ô X, không cần chồng tầng.] Dương: lửng 11,13 trên hiên tầng 1 (lan can layer cửa + mép sàn cong kề ô X). Âm: phòng lửng có cửa đi.
  (c) LÔ GIA (người dùng chốt 02/12 ~13:35: "ngoài nhà"): mặt sát đường bao ngoài mà mép ngoài KHÔNG có nét layer tường, không khung cửa sổ, chỉ nét
  thấy / thiết bị (bồn hoa, lan can thấp), dù có cửa đi vào từ một phòng ⇒ ngoài nhà, không vùng (cửa vào không làm nó thành phòng). [Có mã 24/12: `LaLoGia`, khối cứng (o).] Dương: lửng lô
  gia giặt phơi 2,4 x 1,0 m (máy giặt, phễu thu; cửa 700 từ phòng 21,12 ở y 11837–11937; mép ngoài y 12937–13037 chỉ `NET THAY` 1EAF + `THIET BI`
  1EB0 / 1EB1, không `NA_01.TUONG`); plugin đã không vùng (bỏ vì hẹp), chỉ đổi dòng báo `bo_lo_gia=`. Âm: phòng có mép ngoài là tường hoặc khung cửa sổ
  (phòng 21,12 kề bên: tường chữ nhật kín 2003) vẫn vùng.
- L8 BẬC, ĐOẠN HÀNH LANG, CHỮ TÊN CHIA VÙNG RẢI, DIỆN TÍCH THÌ GỘP (người dùng chốt 02/12 ~13:35, lượt 3 ở cuối mục; nguyên văn lượt 2: "Tách phòng riêng, từ bậc thang là tách rồi.
  Tại sao lại vậy. Có 1 số hành lang chữ U và L, cũng nên tách như vậy, để phục vụ việc rải đầu báo. Còn chức năng riêng lẻ tính diện tích phòng hay
  hành lang thì gộp m2 lại nha"). Cùng tinh thần mục "Phòng không vuông vức" (7): rải thì tách, diện tích thì một.
  (a) BẬC (đổi cao độ trong nhà) là RANH VÙNG RẢI dù không tường / cửa. Dấu hiệu: 2–3 nét song song (không layer tường, không layer cửa; thường nét
  thấy) cách 0,2–0,35 m, cắt ngang trọn lối giữa hai mặt tường (dài bằng bề rộng lối ± 50 mm, hai đầu chạm / chạy qua nét tường hai bên), không chấm
  tròn + mũi tên đường đi bậc (có thì là tam cấp ngoài nhà, mục "Phòng không vuông vức" (3)); ≥ 4 nét là thang (luật thang). Bản vẽ không có chữ cao
  độ ở đây: chỉ đọc nét. Ranh đặt ở nét bậc thẳng hàng mặt tường của mặt LỚN hơn (dải bậc thuộc ô nhỏ); không thẳng hàng thì nét bậc ngoài cùng phía
  mặt lớn. Dương: "P.giặt" tầng 1 (1,4 x 2,4 m, không cửa, lối 1,03 m có 3 nét `NET THAY` 23D9 / 23D8 / 23D7 ở y 8625 / 8885 / 9145, x 12918–14198):
  vùng rải riêng ≈ 3,87 m² (3,33 + dải bậc 0,54), ranh y 8625 = mặt tường hành lang (nét layer 0 người dùng vẽ thêm 262E trùng đúng nét bậc này);
  plugin hiện ra 3,33 (ranh ở nét bậc trên 9145, dải bậc bị bỏ vụn). [24/12 người dùng: phòng giặt không lấy vùng. Ranh bậc và chữ tên vẫn dùng để tách ô này khỏi hành lang, rồi bỏ vùng của nó ở bước cuối;
  hành lang giữ nguyên.] Âm: ô thông lối không bậc, không tường / cửa vẫn gộp theo L3 (dải bếp 20,44).
  (b) HÀNH LANG GẤP KHÚC tách thành ĐOẠN THẲNG khi rải (người dùng chốt lượt 3: "mọi hành lang U, L hay bất kì gấp khúc nào hành lang"): mọi chỗ hành
  lang đổi hướng hoặc rẽ nhánh (L, U, Z, T, chữ thập, vòng O). Cắt tại mỗi góc lõm theo đường kéo dài mặt tường góc lõm; ô góc / ô giao thuộc đoạn dài
  nhất qua nó; nhánh rẽ cắt ở mép đoạn thân. Nhánh nhô khỏi mép đoạn kề < 1,5 m (ngưỡng Claude đề xuất, chỉnh khi có ca) không thành đoạn riêng: gộp vào
  đoạn kề như hốc. THAY TOÀN BỘ (6) "HÀNH LANG MỘT VÙNG" 30/11 khi rải; mốc sửa đổi kỳ vọng E65, E80, E18 và mốc Karaoke (T2 14 → lại tách). Dương:
  hành lang chữ L / U / Z / T / chữ thập trong nhà thử `12_KET_QUA/NHAN_VUNG_30_11/hinh_phong/` (hl_T 28,44 + 12,6: hai vùng). Âm: hốc trước thang trái
  tầng 1 nhô 0,85 m + 0,5 m ở đầu hành lang (< 1,5 m) gộp vào hành lang (khớp mẫu người dùng); hành lang thẳng không chia.
  (c) DIỆN TÍCH (`PCCC_DIENTICH`, mục "Diện tích phòng"; người dùng chốt lượt 3: "Sẽ có plugin tính diện tích phòng và hành lang. Mặc định gộp đi"):
  ranh = GIAN theo L3 (tường, vách, cửa); nét bậc (a), chữ tên (d) và đường cắt gấp khúc (b) KHÔNG chia; mảnh vùng rải của cùng gian cộng gộp m²
  (in tổng gian + từng mảnh). Dương: hành lang tầng 1 13,39 + "P.giặt" 3,33 + dải bậc 0,54 + hốc 2,4 = một gian
  ≈ 19,7 m² (khối người dùng vẽ 19,23); rải vẫn 2 vùng. Âm: ô có tường + cửa riêng tính riêng.
  (d) CHỮ TÊN PHÒNG một mình (không tường / cửa / bậc) CŨNG LÀ RANH VÙNG RẢI (người dùng chốt lượt 3: "có. tại vì liên quan rải thiết bị báo cháy và
  chữa cháy"; áp cả báo cháy lẫn sprinkler). Điều kiện: mặt kín nhỏ nhất (theo khép khe hiện có) chứa chữ tên phòng (định nghĩa tên 28/11 mục Luật vùng:
  "PHÒNG", "P." + mã / chữ, tên căn) mà mặt kề qua cạnh ảo là HÀNH LANG (dải hẹp / chữ HÀNH LANG) hoặc mặt có chữ tên KHÁC ⇒ hai vùng rải, ranh ở cạnh
  ảo; không gộp ở L3, GIAN PHÒNG, `GopMatNho`, `MiengPhong`. GIỮ luật `phong_ten` 28/11. Dương: "P.giặt" (chữ + bậc) tách khỏi hành lang. Âm: phần
  KHÔNG tên của cùng phòng (miệng chữ L / T / U, hốc: P.M01 lửng 5,45 + 21,15 → 26,76 một vùng; tiền phòng không tên của căn TM-21) vẫn gộp vào mặt
  có tên; chữ số hiệu ("01", "07", "09" layer tên phòng ở lõi thang) và chữ khung tên ngoài mặt bằng không phải tên phòng.
- Người dùng chốt lượt 3 (02/12): (1) chữ tên một mình tạo ranh: CÓ ⇒ L8 (d); (2) mọi hành lang U, L, bất kì gấp khúc ⇒ L8 (b); (3) diện tích gộp ⇒
  L8 (c). Còn lại để mốc sửa: ngưỡng nhánh nhô 1,5 m ở (b) là đề xuất của Claude.

## Quy trình (người dùng dặn 16/11 và 19/11)
1. Vẽ vùng: polyline kín layer `PCCC_VUNG`, ghi rõ vùng nào bỏ và lý do (lõi thang, sảnh thang máy, buồng thang, WC...), in ảnh gửi người dùng.
2. Người dùng DUYỆT (hoặc sửa trong CAD) xong mới rải, đi dây, đi ống. Áp cho mọi lần thiết kế mới / thiết kế lại một tầng; không áp cho sửa plugin, chạy test.
   NGƯỜI DÙNG 30/11 ("rải xong vùng chờ tôi xác nhận hoặc chỉnh sửa tay thì mới rải báo cháy nha, chứ không rải vùng rải xong rải báo cháy hoặc sprinkler
   liền"): lệnh `PCCC_RAI` (gõ tay, nút BỐ TRÍ / RẢI trang Báo cháy, sprinkler) chạy HAI BƯỚC, KHÔNG BAO GIỜ rải ngay sau khi tự nhận vùng.
   Bước 1: vùng chọn chưa có `PCCC_VUNG` -> nhận vùng, vẽ `PCCC_VUNG` rồi DỪNG ("Đã vẽ N vùng ... CHƯA RẢI"). Bước 2: vùng chọn đã có `PCCC_VUNG` (kể cả
   vùng người dùng sửa hoặc vẽ tay) -> hỏi `Rai` (Enter) / `NhanLai` (xoá các vùng đó, nhận lại = bước 1) rồi rải theo đúng các vùng đó. Bot chat / MCP:
   `rai_phong` `chi_vung`:true trước, chờ người dùng duyệt, rồi `rai_phong` cùng `hop`. Test E68 (`chay_thu.ps1`).
3. Rải xong, người dùng chốt vị trí thì tự xoá vùng (`{"op":"xoa","l":"PCCC_VUNG"}`), không hỏi: vùng chỉ là nét phụ. Sửa rải sau đó thì dựng lại vùng đúng chỗ đó rồi xoá lại.
4. Sửa đầu báo đã rải: xoá theo handle (`doc` `gi:"dt"` trước), KHÔNG `xoa` theo hộp (xoá nhầm đầu báo khoang kề, 19/11).

## Luật vùng
- Vùng chạy theo mặt tường thật, kẹp sát tường, không bao cột lồi, không bao nội thất (`tuong_cot.md`). Cạnh vùng là tường thật, không lấy hộp bao.
- Chỉ trong đường trục ngoài cùng (`truc.md`).
- Phòng nhỏ có nét tường bao riêng (kể cả dải tam giác hẹp sát tường xiên, phòng 12 m² ở góc) là MỘT vùng, rải trong tường của nó, không cắt theo khoang xưởng.
- Phòng nhỏ kín (phòng 5 Quyết Thắng) vẫn có vùng và đầu báo.
- Dải không có tường ngăn với xưởng thì gộp vào khoang xưởng kề bên (cạnh theo tường xiên thật). Vách ngăn trong xưởng cắt khoang theo vách.
- Trước khi vẽ `PCCC_VUNG`: liệt kê tường kín -> phòng; phần còn lại của xưởng -> khoang vì kèo. Dò mọi nét tường trong khoang trước khi rải.
- Bản mẫu đã thẩm định chỉ là tham khảo CÁCH chia vùng (người dùng 20/11), số đầu báo vẫn theo TCVN 7568-14:2025.
- NGƯỜI DÙNG 26/11 (`07_CAD/04_KIEM_THU/file_cad_test/TESTBCHAY_20_11.dwg`, vùng tay ở `12_KET_QUA/TESTBCHAY_20_11/cad/skills/b4a_vung.json`): CỬA chia vùng.
  (1) Sảnh vào (trục 1–2) mở thông ra hành lang vẫn là vùng RIÊNG, ranh theo mặt tường hành lang kéo dài (miệng chữ L), không gộp với hành lang.
  (2) Hành lang có cửa đi ngang (tường + ô cửa cắt ngang hành lang, trục 7) thì tách hai vùng ở tường đó.
  (3) Ô nhỏ thông với phòng qua Ô CỬA CÓ CÁNH (tường hai bên, cánh phủ kín ô) KHÔNG gộp vào phòng ("không, phải tách riêng biệt").
  (4) Cùng ngày, nói rõ (3): "vùng wc nhỏ trong phòng này, không được bao phòng này; các phòng có wc nhỏ cũng tương tự" = ô nhỏ trong phòng đó là WC riêng
  của phòng: KHÔNG VÙNG, KHÔNG ĐẦU BÁO; vùng phòng chủ chạy theo tường ngoài của WC (chữ L, khấc), không bao WC. Áp cho mọi phòng có WC nhỏ: phòng
  ≤ 5 m², không chữ tên, có ký hiệu cửa, cửa chỉ mở sang phòng (không sang dải hành lang). Kho nhỏ có cửa ra hành lang vẫn rải.
  Ở TESTBCHAY: ô 2,5 x 1,1 m trong phòng 6–7, 3 ô 2,1 x 1,5 m góc trên phòng 7–9, 6 ô 1,4 x 1,85 m của 3 cột WC dãy dưới.
  (5) NGƯỜI DÙNG 26/11 chiều (sửa (4)): ô 2,5 x 2,75 m = 6,9 m² trong phòng 8–9 TESTBCHAY (trục 8, dãy dưới) "khá to, có thể là kho nên phải bao
  vùng": ô trong phòng > 5 m² là KHO, có vùng riêng (theo mặt tường của ô) và đầu báo; vùng phòng chủ vẫn chừa ô đó (khấc). Ngưỡng 8 → 5 m²
  (`Rai.cs`, test E36).
  (6) NGƯỜI DÙNG 26/11 chiều, chốt cách nhận WC: phòng là WC (không vùng, không đầu báo) khi MỘT trong ba: (a) [BỎ: NGƯỜI DÙNG CHỐT 30/11 phòng trống
  nhỏ ≤ 5 m² có cửa mở vào phòng khác VẪN KHOANH; luật cũ "RẤT NHỎ ≤ 5 m², cửa chỉ mở vào phòng, `bo_wc_trong_phong=`" không còn trong mã]; (b) GHI CHỮ WC / VỆ SINH / TOILET (`bo_khu_khong_bao=`, tới 150 m²); (c) CÓ THIẾT BỊ WC bên trong (bồn cầu, lavabo, tiểu
  nam; block thiết bị → `bo_khu_khong_bao=`, nét nổ rời hình kín 0,25–0,9 m trong phòng ≤ 8 m² không chữ tên → `bo_wc_thiet_bi=`, test E36).
  (b) KHÔNG BỎ CẢ MẶT NUỐT WC (30/11, áp luật (4) "WC nhỏ trong phòng không vùng, phòng chủ chạy theo tường ngoài WC"; hoc_bao_chay khung 7 tầng 1:
  vách WC / phòng ngủ vẽ 2 nét cách 100 mm trên layer "...TDM NET THAY", không phải layer tường → cả căn hộ 25–63 m² một mặt chứa chữ WC + "CĂN TM-xx",
  trước bị bỏ cả căn): mặt > 15 m² có chữ WC mà còn chữ tên phòng ("PHÒNG", "P.xx") hoặc tên căn ("CĂN TM-20", "CĂN HỘ 12"; tâm hộp chữ, không tính
  chữ khu WC / VS) là PHÒNG NUỐT WC: dựng lại mặt đó bằng tường + VÁCH HAI NÉT layer thường (cặp nét song song cách 0,05–0,25 m chồng ≥ 0,3 m + nét
  bịt đầu, cụm chạm tường thật ≥ 2 điểm; CHỈ trong mặt này, bật toàn cục làm TESTVUNGBCHAY lệch): mặt con có dấu hiệu WC bỏ, phòng còn lại có vùng
  (in `tach_vach_hai_net=N`; phòng con của căn không bị `bo_mat_con_wc`). Không tách được (vách 1 nét, vách hở): GIỮ vùng cả mặt, in
  `giu_mat_nuot_wc=N m2=..` để soát (vùng đó bao cả WC). Test E62. Chữ font VNI ("PHOØNG", "VEÄ SINH", "VS-TÑ"): đọc ra không dấu như Unicode khi
  chuỗi có ký tự Latin-1 mà tiếng Việt Unicode không dùng (Ñ Ö Ä Å Ë Ü Æ Ï Ø Û), test E63.
  NGƯỜI DÙNG 30/11 22:05 (câu B, khung 7 tầng 1): WC VẼ HỞ TRONG CĂN: TÁCH WC (không vùng, không đầu báo / đầu phun), phần còn lại của căn có vùng; chờ
  người dùng xem ảnh chốt (`12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_E2/anh/`). Plugin E2 01/12: (1) tường lấy rộng thêm tới 1 m quanh mặt (nét nối đầu mút
  với tường đã lấy): đầu vách WC tựa đúng mép hộp 0,3 m cũ bị rơi, cụm vách không chạm tường nào (chỗ 1, 3); (2) phòng con nhận khi ≥ 1/2 diện tích nằm
  trong mặt (phòng trái TM-03 tâm rơi ra ngoài mặt cũ); (3) mặt 15–60 m² có chữ WC mà KHÔNG tên (nửa căn TM-04) và mặt > 15 m² chứa thiết bị WC nhận theo
  hình cũng thử dựng lại, chỉ nhận khi phần WC ≤ 30 % mặt (khối WC nhiều buồng xí bỏ như cũ), in `khong_ten=N`; (4) vách hai nét: nét bịt đầu tới 0,4 m
  (vách WC bẻ khấc 0,35 m), nét có cặp ở cả hai phía là sọc hatch, không phải vách; (5) làm gọn không lấn vùng kề (đỉnh vùng khác nằm hẳn trong bản
  gọn ⇒ giữ bản gốc, `lam_gon_giu_goc`). Test E73 (căn WC vách hở 0,7 m + lavabo + bồn cầu: WC bỏ, căn 41,49), E74 âm (cùng hình không thiết bị: phòng 3,36 KHÔNG bỏ như WC; từ sửa vòng 1 01/12 căn có tên dựng lại bằng vách nên 41,49 + 3,36, trước 1 vùng 45,24).
  SỬA VÒNG 1 01/12 (soát S4, khung 7 T1 căn TM-10 27,93 m² ôm WC 1,4 x 2,5 m có vách hai nét + cửa nhưng KHÔNG chữ WC, không thiết bị): mặt 15–150 m²
  có chữ tên căn ("CĂN ...") cũng dựng lại bằng vách hai nét (NGUYÊN TẮC GIAN PHÒNG: vách + cửa là ranh phòng), không đợi dấu hiệu WC. Phòng con không chữ,
  không thiết bị theo luật 30/11 "ô trống vẫn khoanh" thì vẫn là vùng (E81E: 41,63 + 3,24); TM-10 khung 7: WC còn hộp gen 0,85 x 0,4 m ở góc, khoét ô X
  ra mảnh chữ L rộng TB < 1 m nên `PhongThat` bỏ (không vùng). Chờ người dùng chốt: phòng nhỏ không chữ trong căn hộ có coi là WC không.
  Ô trống không chữ, không thiết bị (mọi cỡ ≥ ngưỡng phòng) là phòng / KHO: có vùng (người dùng chốt 30/11).
  (01/12, GIAN PHÒNG) "ô trống vẫn khoanh" chỉ đúng với ô có tường / vách / cửa bao kín; ô có một phía để trống (tiền phòng WC TM-03, TM-21) gộp vào vùng
  nó thông sang (mục GIAN PHÒNG đầu file).
  NGƯỜI DÙNG 30/11 (gửi ảnh mẫu 3 thiết bị, "phải phán đoán NGAY và LUÔN là WC, tránh nghĩ là phòng rồi vẽ vùng"): phòng chứa MỘT trong các hình sau là
  WC, không vùng, không đầu báo, BẤT KỂ cỡ phòng, có chữ tên hay không: LAVABO (chậu rửa: hình bầu dục / tròn lồng nhau áp tường, giữa có dấu vòi
  chữ thập nhỏ / tròn nhỏ, cỡ ≈ 0,4–0,6 m); TIỂU NAM (áp tường, hình chữ V / phễu lồng trong khung chữ nhật, có lỗ thoát tròn nhỏ ở giữa, gờ chữ nhật
  hai đầu, cỡ ≈ 0,35–0,5 m); BỒN CẦU (bầu dục dài ≈ 0,6–0,75 m có nắp / mép bệ, đuôi là két nước chữ nhật áp tường ≈ 0,45–0,55 m). Nét vẽ thường là
  block hoặc nét nổ rời (polyline cong, cung, elip) trên layer thiết bị (`...THIET BI`, `TB`, `WC`, `VS`) hoặc layer bất kỳ. Ca phải kiểm: hoc_bao_chay
  khung 5, 6, 7 (sau khi bỏ lọc `bo_wc_trong_phong` 30/11, khung 5 thêm 7 ô 2,59–2,75 m², khung 6 thêm 5 dải hẹp: người dùng nói là WC → nhận WC
  theo thiết bị, không vùng). ĐÃ CÓ MÃ 30/11 (`07_KIEN_TRUC/cad/ThietBiWc.cs`, dòng in `bo_wc_hinh=N m2=.. tb=bon_cau:a,lavabo:b,tieu_nam:c`, test E55):
  nhận theo HÌNH, tên block / layer không dùng (chỉ bỏ layer cửa, cột, trục, kích thước, nét trong block cửa, cung cánh cửa). Gom mọi nét ≤ 0,9 m
  (line, cung, tròn, elip, polyline, spline; cả nét trong block, cả layer tường), nối nét chung đầu mút (≤ 3 mm) thành CHUỖI (chuỗi > 1 m bỏ).
  Chuỗi CONG: phần cong ≥ 35 % chiều dài, hoặc phần cong bán kính ≥ 0,07 m ≥ 12 % (chậu bo góc lớn; chậu bếp chữ nhật bo góc nhỏ không cong).
  LỖ THOÁT / DẤU VÒI: tròn Ø 0,015–0,12 m, cung bán kính 0,008–0,06 m quét ≥ 150°, chuỗi kín ≤ 0,12 m cong ≥ 60 % hoặc đa giác kín ≥ 4 cạnh gần vuông
  (lỗ thoát bát giác / hình thoi vẽ bằng line). LÒNG CHẬU: chuỗi cong, cạnh ngắn ≥ 0,2 m, cạnh dài 0,28–0,85 m; là thiết bị khi có MỘT trong: (a) lòng
  con cong ≥ 0,12 m nằm trong hộp lòng chậu (nắp bồn cầu, lòng lavabo); (b) lỗ thoát trong hộp lòng chậu (nới 0,05 m); (c) KÉT NƯỚC cạnh dài 0,3–0,65,
  cạnh ngắn 0,08–0,32 m đặt ngang ở một đầu trục dài của lòng chậu thuôn (dài / rộng ≥ 1,15), cách ≤ 0,12 m. Lòng tròn đều (dài / rộng ≤ 1,08) phải có lỗ
  thoát (chậu cây hai vòng tròn lồng nhau không tính). Vòng tròn kín nhỏ hơn 1/2 lòng chậu không là lòng con (30/11, TESTBCHAY tầng 1: trụ tay vịn
  thang xoắn = cung 0,6 x 0,52 m + vòng Ø 0,22 m từng bị nhận là lavabo; test E64).
  BỒN CẦU BỆ THUÔN (27/12, `VongThuon`; trường học, 3 tầng không nhận được bồn cầu nào): bệ hình thang, góc bo bán kính ≈ 0,03 m nên chuỗi không "cong". Vòng thuôn = hai đoạn thẳng ≥ 0,2 m của một
  chuỗi, lệch trục X hoặc Y 3–15°, xiên đối xứng (lệch ≤ 4°), chồng nhau ≥ 70 %, đầu rộng 0,3–0,55 m, đầu hẹp ≥ 0,15 m. Bồn cầu = hai vòng thuôn lồng nhau cùng chiều + KÉT LIỀN Ở ĐẦU RỘNG sâu 0,12–0,32 m
  (chính chuỗi bệ kéo dài thêm, ngang lệch ≤ 15 %). Vòng trong phải lùi vào ở đầu rộng (chỗ bản lề) từ 15 mm và gấp đôi đầu hẹp (bồn cầu th1: 95 và 32 mm). Lỗ thoát không thay được điều kiện này: đèn, trụ ghế, nút đệm cũng là
  vòng tròn nhỏ. Kể cả két dài từ 1,35 lần bề rộng đầu rộng (bồn th1: 1,47; ghế đúc liền lưng 1,2). Ghế ô tô, ghế hội trường, ghế ăn: đường may đệm lùi đều bốn phía, tựa ở đầu rộng hay đầu hẹp đều không phải; loa hình thang chỉ có một vòng: không phải.
  Chưa nhận: bồn cầu kiểu này đặt xoay lệch trục bản vẽ (nhà vẽ xoay 30°); két vẽ thành hình rời (màn hình kèm bàn phím, ghế ô tô tựa rời cũng ra đúng hình đó); bồn KSNB của th1 (vòng trong lùi 20 và 18 mm). Ca thử ở nhóm `sm`. TIỂU NAM: khung gần thẳng (cong ≤ 30 %) hai cạnh 0,28–0,6 m, dài / rộng ≤ 1,8, chứa lỗ thoát VÀ
  ≥ 2 nét xiên (chữ V) hoặc chuỗi cong ≥ 0,15 m (tiểu treo có phễu cong thường đã nhận như lòng chậu). Thiết bị cách ≤ 0,25 m gộp một. Loại chỉ để báo:
  có két hoặc thuôn ≥ 1,35 và dài ≥ 0,55 m = bồn cầu, còn lại lavabo. Phòng chứa thiết bị → bỏ (`bo_wc_hinh`, xét sau `bo_khu_khong_bao`), mọi cỡ tới
  150 m² (`WC_HINH_MAX_M2` = trần chữ WC; lớn hơn là dựng thiếu vách WC: giữ vùng, in `wc_hinh_phong_lon=`), cả phòng có chữ tên ("P.105").
  CHẬU BẾP (review 01/12 mục 7): chậu bếp bo góc R ≥ 70 mm có lỗ thoát, chậu tròn có lỗ thoát khớp hình lavabo; phòng có chữ BẾP / PANTRY / KITCHEN
  (`ChuBep`) mà thiết bị nhận được CHỈ là "lavabo" (không bồn cầu, không tiểu) là bếp: GIỮ vùng, in `wc_hinh_nghi=N m2=..` (bếp cần đầu báo nhiệt; test
  E77). Phòng có tên khác (PHÒNG Y TẾ, phòng thí nghiệm) chỉ có lavabo vẫn bỏ theo luật người dùng 30/11 — đã hỏi lại người dùng (review mục 13).
  SPRINKLER (chốt B 30/11 22:05 "WC không vùng, không đầu báo hoặc đầu phun"; QCVN 10:2025 mục 1.5.11 trừ "phòng tắm, phòng rửa, phòng vệ sinh" khỏi cả
  chữa cháy tự động lẫn báo cháy tự động, nguyên văn `01_TRI_THUC/01_CHUNG_THUAT_NGU/qcvn10-2025-chung.md`; người dùng 29/10 "không bố trí sprinkler: ...
  nhà vệ sinh", `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md`): lọc WC (chữ WC, block thiết bị, hình thiết bị, tách WC vẽ hở, mặt con khối
  WC) áp cả khi rải SPRINKLER từ 01/12 (test E73s); lõi thang máy, buồng thang, sảnh thang máy, hiên, chữ khu L5 vẫn chỉ lọc khi rải báo cháy.
  Mặt chứa thiết bị không gộp vào phòng kề ở `GopMatNho` (a), (b). Kiểm trên bản vẽ thật (30/11): TESTVUNGBCHAY (bồn cầu, lavabo bầu dục, bồn tắm đầu
  tròn nhận; chậu bếp chữ nhật, bếp gas không nhận), hoc_bao_chay khung 4 (Karaoke), 6 (200 thiết bị khối WC trường học), 7 (WC Ban quản lý: bồn cầu
  + lavabo chữ D lỗ thoát bát giác). Chưa nhận: thiết bị vẽ bằng hatch / solid, block không nổ được, tiểu nam chỉ là một nét chữ U không lỗ thoát.
  `bo_wc_thiet_bi` cũ (hình kín 0,25–0,9 m bất kỳ trong phòng ≤ 8 m² không chữ tên) GIỮ làm lưới phụ. Soát: đặt biến môi trường `TKPCCC_GO_WC=1`
  thì dòng lệnh in `GO_WC loại@x,y` từng thiết bị nhận được (vẽ vòng tròn quanh điểm rồi in ảnh để xem).
  KHUNG 5 hoc_bao_chay (soát 30/11): 7 ô 2,59–2,75 m² KHÔNG có thiết bị, không chữ (chỉ tường, hatch, block cửa) → theo luật này vẫn khoanh; khu 9 buồng WC
  dãy trên (cửa block "cua wc 600", không vẽ bồn cầu) không thành phòng ở bước dựng mặt (không vùng).
  (7) NGƯỜI DÙNG 26/11: nét vùng `PCCC_VUNG` mặc định màu HỒNG (ACI 230, `MAU_VUNG` ở `NhanVung.cs`; `vung_tu_dong`, `PCCC_RAI`, op `net` layer này). Chỉ áp
  khi tạo layer: layer đã có giữ màu; plugin đang chạy chưa build lại thì spec truyền `"mau":230`.
  (8) NGƯỜI DÙNG 26/11: nét vùng luôn nằm LỚP TRÊN CÙNG (thứ tự vẽ): `VungLenTren` (`NhanVung.cs`) gọi sau mỗi polyline vùng (`vung_tu_dong`, `PCCC_RAI`, `net`
  layer `PCCC_VUNG`), `DrawOrderTable.MoveToTop` + đặt layer `PCCC_VUNG` hồng kể cả khi layer có sẵn màu trắng (thay "chỉ áp khi tạo layer" ở (7)).
  Chỉ sảnh WC MỞ (không cánh, hoặc cánh chỉ phủ một phần chỗ thông) mới gộp vào phòng như mục 6 dưới.
  Plugin: (1), (2) đã đúng sẵn (`CacMat` khép miệng chữ L; khe có ký hiệu cửa thì khép); (3) `GopMatNho` (`o_nho_qua_cua=`, test E34);
  (4) lọc `bo_wc_trong_phong=` đã BỎ 30/11 (người dùng chốt: ô trống nhỏ vẫn khoanh; E34, E35 đổi kỳ vọng: ô nhỏ không chữ không thiết bị là vùng riêng).
  `CungCua` nhận thêm cánh cửa vẽ LWPOLYLINE hở 1–2 đoạn có một cung 60–120°.
- NGƯỜI DÙNG 28/11 (TESTVUNGBCHAY, góp ý spec phân vùng): (1) CHỈ MỘT layer `PCCC_VUNG`, không tách layer theo loại, không vẽ vùng cho WC, sảnh / buồng
  đệm thang máy, thang, giếng, ram dốc. (2) Phòng trống (không thiết bị WC, không tên) vẫn khoanh dù nhỏ, không có ngưỡng 6 m² (lửng trục 4–5/A–B).
  (3) Lỗ thông tầng nhiều tầng: `cua_thang_khu.md` gạch 28/11. Ram dốc: `cua_thang_khu.md` mục Khu không đặt đầu báo. Cột lồi: `tuong_cot.md` 28/11.
  (4) Sảnh trước thang và hành lang thông nhau: hai vùng riêng, ranh là đường ảo vuông góc trục hành lang tại mép buồng thang / giếng thang máy
  (spec người dùng dán 28/11, mục 4). Không phân định được thì để nguyên và in dòng báo.
  [THAY 02/12 (mục VÙNG MẪU NHÀ PHỐ): sảnh trước thang ngăn hành lang bằng ô cửa có cánh ⇒ KHÔNG vùng, không gộp (L6); thông hành lang không cửa ⇒
  cùng vùng hành lang (L3). Ca 28/11 này chính là sảnh 2,5 m² lửng có cửa từ hành lang.]
  Plugin ĐÃ LÀM 28/11: (2) CHỈ ca lửng: phòng trống trục 3–4 / A–B lửng một vùng 10,17 m² (trước chẻ 5,95 + mất nửa phải): nắp đầu tường không khép khe
  (`cua_thang_khu.md` mục Cửa), hộp kỹ thuật có X khoét ra. CHƯA làm phần "vẫn khoanh dù nhỏ": phòng trống ≤ 5 m², không chữ, cửa chỉ mở vào phòng
  khác vẫn bị bỏ như WC riêng (`bo_wc_trong_phong`, luật 26/11 ở dưới; review 28/11 ca phòng trống 1,5 x 2 m mở vào phòng 6 x 4 m: 1 vùng). Luật 26/11
  hay 28/11 (2) thắng: NGƯỜI DÙNG CHỐT 30/11 "phòng trống nhỏ ≤ 5 m² có cửa mở vào phòng khác VẪN KHOANH" (28/11 (2) thắng (6)(a) 26/11: chỉ phòng
  có chữ WC / thiết bị WC mới là WC; ô trống nhỏ cửa mở vào phòng là phòng / kho có vùng). ĐÃ SỬA MÃ 30/11: bỏ lọc `bo_wc_trong_phong` (Rai.cs). Phần chữ "P." / `phong_ten` (dưới) ô nhỏ chỉ là phòng nhờ chữ không được giữ bởi L8 (review 28/11: ô khung
  tên "P. GIÁM ĐỐC" 2 x 0,8 m ngoài mặt bằng không thành vùng). (4) `GopMatNho` (a): mặt nhỏ bị `PhongThat` bỏ nằm ở ĐẦU hành lang (dọc trục hành lang,
  chung ≥ 1/2 bề rộng) và cách hộp thang bộ ≤ 0,6 m thì thành vùng riêng (cả khi nối qua ô cửa thang), không gộp ở (b), không bị bỏ như sảnh thang
  máy hay WC riêng; in `sanh_thang_bo=N m2=..`. Sau `LamGon` nối sảnh tới mép hành lang (khe ≤ 0,3 m, `NoiSanhThang`) cho hai vùng chung cạnh.
  TESTVUNGBCHAY lửng: hành lang 15,73 → 12,48 + sảnh 2,5 m², chung cạnh x 63060. Sảnh thang máy (trước cabin) vẫn không vùng. Test E46.
  Sảnh không ở đầu hành lang hay không sát thang: gộp như cũ (không in dòng).
  [THAY 02/12: vùng sảnh 2,5 m² (E46, `sanh_thang_bo`) SAI theo người dùng chốt ⇒ L6 không vùng; mốc sửa đổi kỳ vọng E46. Phòng trục 3–4 / A–B lửng
  10,17 → 9,84 theo L1 (khoét hộp X theo mặt ngoài tường bao).]
  Tên phòng (người dùng 28/11): chữ "P." + mã / chữ ("P.104", "P.giặt") là tên phòng như chữ có "PHÒNG". Mặt kín nhỏ nhất chứa tên phòng là phòng dù
  `PhongThat` bỏ vì hẹp (`phong_ten=`; P.giặt 1,4 x 2,4 m, 2 bậc ở đáy để ngoài); bếp / bồn rửa trong phòng có tên không làm phòng thành WC.
  [02/12 người dùng chốt: P.giặt này là vùng rải RIÊNG, tách do BẬC (L8 (a), ranh ở nét bậc thẳng hàng mặt tường hành lang, dải bậc thuộc P.giặt) và
  do CHỮ TÊN (L8 (d): chữ tên một mình cũng tạo ranh với hành lang / mặt tên khác); luật `phong_ten` này GIỮ. Diện tích gộp gian (L8 (c)).]
  [24/12 THAY: phòng giặt KHÔNG vùng, không đầu báo, như WC ("phòng giặt không lấy vùng nha"); luật ranh do bậc (L8 (a)) và do chữ tên (L8 (d)) không đổi.]
  CHƯA TỰ DỰNG (chỉ báo `sanh_thang_bo_vun=N m2=a@x,y`): sảnh trước thang bộ bị khe khép ngang cắt vụn (TESTVUNGBCHAY tầng 1 trục 4–5/B–C: hai cửa
  đối nhau qua sảnh có má cửa ngắn thẳng hàng cách 2,3 m, tường giữa hai vế thang thẳng hàng tường dưới; mảnh 1,06 / 0,34 / 1,16 m² không mảnh nào
  thành vùng). Đã thử coi má cửa (chạm hộp cung cánh) là nắp: sảnh lửng nuốt chiếu nghỉ, bỏ. Người dùng vẽ PCCC_VUNG hoặc bấm điểm.
  [02/12: sảnh này có cửa từ hành lang ⇒ L6 KHÔNG vùng (mẫu người dùng không khoanh); không cần dựng, chỉ đổi dòng báo.]
  Sảnh thang máy tầng 1 trục 5 mở thẳng ra hành lang (không vách ngăn) vẫn theo luật 21/11 (`cua_thang_khu.md`: chỉ bỏ sảnh thang máy trong buồng
  đệm ≤ 2 cửa; căn hộ 441 = nhà này, mẫu có đầu báo ở đó): thuộc vùng hành lang 8,96 m², không tách.

## Phòng không vuông vức (người dùng 30/11: "phòng không vuông vức, chữ L, đa giác cần cách nhận diện")
Nhà thử 44 hình (chữ L / T / U, đa giác, vát góc, tường cong, hốc, cột, xoay 30°, hành lang L / U / Z / T): `12_KET_QUA/NHAN_VUNG_30_11/hinh_phong/`
(`gen*.py`, `mong_doi*.json`; không commit). Test E57 (dưới), E58–E60 (`cua_thang_khu.md`), E50. Mã: `LamGonGoc` (`NhanVung.cs`), `07_KIEN_TRUC/cad/MiengPhong.cs`.
(1) MẶT TƯỜNG XIÊN / CONG GIỮ NGUYÊN: chuỗi cạnh ngắn (< 1 m) rẽ CÙNG chiều (không bậc trái – phải) mà dây cung xiên ≥ 15° so với cạnh chính là tường vát
   hoặc tường cong: vùng đi theo đúng các cạnh đó, không thay bằng giao điểm hai cạnh chính (trước: vát 0,5–0,7 m, bo R1, ngũ giác cạnh 0,8 m lấn
   ra ngoài mặt tường 0,1–0,2 m²). Cùng luật áp cho mép cong của thang (Karaoke 123 tầng 1: vùng sảnh chừa mũi bậc đầu tròn của thang xoắn, 122,22 →
   122,08 m²; luật "AI vẽ vùng" mục 3 chừa thang và thang xoắn).
(2) BẬC SÂU GIỮ: bậc sâu ≥ 0,6 lần ngưỡng làm gọn mà cạnh phía trong dài hơn cỡ cột (> 1,2 m) là hốc tường / tường lùi / khối WC, không phải cột: giữ
   bậc, không kéo ra đường ngoài (trước: hốc 3,5 x 0,8 m kéo cả tường 7 m ra 0,8 m, vùng vượt ra ngoài nhà; khung 7 hoc_bao_chay: vùng căn hộ kéo
   thẳng qua WC 2,47 m², nay đi vòng tường ngoài WC theo luật 26/11 (4)). Bậc nông hơn (< 0,6 t) vẫn gộp ra đường ngoài, TRỪ khi phần lấp vào chứa
   dấu hiệu phòng / WC kề (chữ WC, khu không báo, tên phòng, thiết bị WC, điểm trong phòng thật khác): giữ đường bao theo tường, in `lam_gon_giu_goc=N` (test E61).
   SỬA VÒNG 1 01/12: chuỗi cạnh ngắn nằm giữa hai cạnh chính NGƯỢC chiều (đầu dải hẹp: WC 1,4 x 2,5 m có hộp gen 0,85 x 0,4 m ở góc) không có giao
   điểm để thay: khi dây nối lệch ≥ 15° khỏi phương vuông góc và hai cạnh cách nhau ≥ 1 m thì giữ nguyên chuỗi (trước nối thẳng, ra cạnh chéo cắt góc
   phòng); khe mỏng < 1 m quanh đầu tường / túi cột vẫn bỏ chuỗi như cũ (Quyết Thắng 25 / 57 giữ).
(3) HỐC TƯỜNG: mặt bị `PhongThat` bỏ, 0,2–6 m², chỉ chung CẦU (khe khép, không nét thật) với MỘT phòng, cầu ≥ 0,9 bề ngang mặt, sâu 0,6–1,5 m, không
   thiết bị / dấu hiệu WC, không ô X / thang / ram, cầu không có ký hiệu cửa → gộp vào phòng đó. Sâu < 0,6 m (dải trong bề dày tường, ngưỡng cửa,
   dải dưới hộp kỹ thuật) không phải hốc. CHỈ gộp vào phòng, không vào dải hành lang (khung 6 hoc_bao_chay: ô 2,24 m² giữa hai cột mép hành lang bên
   gộp vào làm hành lang đổi hình, không còn nhận hành lang bên). KHÔNG GỘP TAM CẤP (người dùng chốt 30/11 22:05, mục (5)): mặt có ĐƯỜNG ĐI BẬC
   (chấm tròn đặc + nét thẳng + mũi tên, ≥ 2 vạch bậc vuông góc cách 0,2–0,5 m, không trùng hộp thang bộ) mà chấm (đầu thấp) nằm ngoài mọi phòng
   là bậc tam cấp ngoài nhà: không gộp, không vùng, in `bo_tam_cap=N m2=..` (test E69). Luật tam cấp đủ: `cua_thang_khu.md` mục "Tam cấp".
   28/12 (người dùng, phòng ngủ ôm WC: "chưa bao hết vùng ... 1 phần trống có vùng bo cong ngay ban công, phía dưới phòng có 1 mảng chưa bao hết"): bước HỐC chạy HAI lần, trước và sau bước
   MIỆNG PHÒNG, vì phần phòng dài gấp 2,5 lần rộng bị coi là hành lang nên lần đầu không ôm hốc. Lần sau thêm: hốc nằm sau một dải mỏng cỡ bề dày tường (≤ 0,5 m², hẹp ≤ 0,35 m) thì gộp cả dải;
   nhưng miệng có cánh cửa thì đó là ô sau cửa (buồng đệm trước thang của xưởng), không phải hốc; hốc nông 0,35–0,6 m chỉ gộp khi một cạnh là kính (`CoKinh`: hai lớp nét song song trong 0,35 m, phủ quá nửa cạnh): vách kính lồi, cửa sổ lồi. Hốc nông không kính vẫn để ngoài. Bước làm
   gọn không được cắt lại hốc đã gộp (`TraHoc`: mảng sàn từ 0,3 m², rộng trung bình từ 0,25 m thì trả lại; hốc 0,95 x 0,7 m trước cửa WC trước đó bị cắt vì cạnh dưới 1 m).
(4) MIỆNG PHÒNG (bước (e) của `GopMatNho`, in `mieng_phong=N gop=a giu=b hoc=c m2=..`): hai phòng chỉ chung cầu dài ≥ 0,6 m (không nét thật, không
   ký hiệu cửa) mà HAI đầu cầu là GÓC LÕM của mặt gộp (tường vuông góc chạy tiếp ≥ 0,6 m về MỘT phía; chữ T xuyên, nắp đầu tường không tính) là
   MỘT phòng chữ L / T / U: gộp (phòng chữ T miệng 2,8 m bị `CacMat` khép như ô cửa: 37,84 + 8,4 → 46,24 m²). Dải mỏng ≤ 0,35 m giữa hai cầu song đôi
   (tường vẽ khúc rời) gộp kèm (P.M01 lửng, mục 7b (d): 5,45 + 21,16 → 26,77 m², TESTVUNGBCHAY / nhà phố 22 → 21 vùng).
   28/12 ("Một vùng thôi, rồi tự rải"): cầu dài quá 1,5 m thì MỘT đầu góc lõm là đủ, đầu kia là mặt tường chạy thẳng (phòng ngủ chữ L ôm góc WC, hở 3,6 m: 7,4 + 10 → một vùng 19,4 m²);
   cầu ≤ 1,5 m vẫn đòi hai góc lõm. Dải hẹp không chữ HÀNH LANG mà mở sang phòng quá nửa chiều dài của nó là một phần phòng, không phải hành lang (`daiMo`).
   Chạy hai lượt: lượt đầu chỉ hai góc lõm rồi ghép ô giao hành lang, lượt sau mới tới cầu một góc lõm; làm một lượt thì ô giao dính vào sảnh trước, các nhánh hành lang còn lại bị tách.
   GIỮ TÁCH khi: ĐÚNG MỘT mặt là hành lang (khung xoay rộng ≤ 2,5 m và dài ≥ 2,5 lần rộng, hoặc có chữ HÀNH LANG; HAI mặt đều là hành lang thì gộp: (6)), sảnh
   thang bộ, WC (dấu hiệu / thiết bị), ô X / lỗ thông tầng, thang bộ / ram, hoặc CẢ HAI mặt có chữ tên phòng; cầu có ký hiệu cửa: hộp cung cánh chạm
   cầu, các cánh CỘNG LẠI phủ ≥ 80 % cầu (cửa 2 cánh 1,3 + 1,3 m trên khe 2,6 m là cửa, E50: 7,8 + 15 m², không 22,8).
(5) ĐÃ CHỐT 30/11 22:05: dải 0,6 x 3,8 m giữa hàng cột và tường kính ngoài khung 6 hoc_bao_chay (B gộp làm hốc vào sảnh thang 32,28 → 34,56) là
   BẬC TAM CẤP ("tại vị trí đó có chấm tròn và mũi tên, tức là nó là tam cấp ... nằm ngoài nhà => khu này không cần phải rải vùng"): không gộp (mục (3)).
   PLUGIN ĐÃ LÀM 01/12 (E1): `bo_tam_cap=1 m2=2.24`; vùng thang + kho đó nay xét theo thang hở (`cua_thang_khu.md`). (Hai câu hành lang L / U / Z / T và vách lửng hở 1 m: người dùng đã trả lời 30/11, mục (6), (7).)
(6) HÀNH LANG MỘT VÙNG (người dùng 30/11, trả lời hành lang L / U / Z / T: "1 vùng. Nếu có vách hay tường hoặc cửa trượt hoặc cửa tại hành lang thì mới
   phân vùng"; THAY luật 27/11 "AI vẽ vùng" mục 1 "mỗi đoạn thẳng một vùng"):
   [THAY 02/12, người dùng chốt: "mọi hành lang U, L hay bất kì gấp khúc nào hành lang" tách ĐOẠN THẲNG khi rải ⇒ mục VÙNG MẪU NHÀ PHỐ L8 (b);
   diện tích gộp (L8 (c)). Đoạn (6) dưới chỉ còn là lịch sử + cách nhận hành lang; mốc sửa đổi E65, E80, E18.] hành lang mọi hình (thẳng, L, U, Z, T, chữ thập) là MỘT vùng. Chỉ chia ở
   vách / tường cắt ngang hành lang (nét thật), hoặc ô có ký hiệu cửa (cửa đi có cung cánh, CỬA TRƯỢT: `cua_thang_khu.md`). Khe thẳng hàng giữa hai góc lõm
   (chữ T, `CacMat` khép như ô cửa) không cửa thì gộp: bước (e) với HAI mặt đều là hành lang (`MiengPhong.cs`, in `hanh_lang=N` trong dòng `mieng_phong=`;
   hành lang đã gộp vẫn là hành lang với các mặt sau). Hành lang + phòng / sảnh vẫn tách (sảnh vào trục 1–2 mục 26/11 (1); sảnh thang 28/11 (4)); ô giao
   đầu hành lang ≤ 2 x 2 m vẫn gộp vào hành lang (2b (b)); phòng chữ T (E57) là phòng, không phải hành lang. Đầu tường lồi vào lòng hành lang (vách cắt
   ngang có lỗ mở không cửa) vẫn là vách: đầu cầu là nắp đầu tường, không phải góc lõm, nên vẫn tách (chờ người dùng xác nhận). Rải hành lang chữ T / L / U
   một vùng phủ đủ mọi nhánh (`PCCC_KT` mù 0 %). Nhà thử hl_T: 28,44 + 12,6 → 41,04 m². Test E65 (T / L / U một vùng, mù 0), E66 (cửa trượt ở miệng
   chữ T, vách + cửa đi cắt ngang: hai vùng).
   SỬA VÒNG 1 (soát 01/12 S1, S2; `MiengPhong.cs` `gopHl`, bước (f)): (e) cũ đòi HAI đầu cầu là góc lõm nên hành lang gặp nhau ở GÓC chữ L (đầu ngoài
   của cầu là mép tường thẳng chạy qua), vòng chữ O và ô giữa chữ thập vẫn bị chia ở chỗ không tường / vách / cửa. Nay cầu hành lang hợp lệ khi: không
   nét thật, không ký hiệu cửa, dài ≥ 0,6 m, mỗi đầu là góc lõm có mặt tường chạy tiếp ≥ 0,6 m theo CẢ hai phương (đo qua bậc lệch ≤ 10 mm) hoặc mép
   thẳng chạy qua (góc ngoài chữ L), ít nhất một đầu là góc lõm; đầu là NẮP đầu tường chỉ nhận khi cầu rộng hơn ô cửa đi (> `KHE_VACH_M` 1,5 m:
   khe 2,5 m giữa góc phòng và đầu tường khối thang TESTBCHAY T1, mục "AI vẽ vùng" 2), khe ≤ 1,5 m ở đầu vách lửng vẫn chia ((7)). Hành lang chữ L
   dựng liền một mặt (khung xoay không hẹp) nhận theo bề rộng 2A/P ≤ 2,5 m và nửa chu vi ≥ 6 lần bề rộng. (f) Ô GIAO: mặt không phải hành lang nối với
   hành lang qua ≥ 2 cầu hợp lệ (nhiều nhánh, hoặc hai đầu một hành lang = vòng chữ O) gộp làm hành lang; mặt có chữ tên phòng, WC / thiết bị, ô X,
   thang, tam cấp, sảnh thang bộ, ô kề lỗ thông tầng (luật 27/11 mục 6, C1) không gộp; sảnh chỉ chung MỘT cầu vẫn tách (26/11 (1), C2 chờ chốt).
   Vòng chữ O là MỘT polyline: lỗ (khối phòng giữa vòng) nối ra viền bằng khe 5 mm (mất ≈ 0,01 m²). Dòng lệnh: `giao a+b+...->m2 [vong]` trong
   `mieng_phong=`. Kết quả: TESTBCHAY T1 (quét T1 + T2) hành lang 57,24 + 9,72 + 49,88 → MỘT vùng 116,83; T2 60,66 + 9,72 + 35,64 → 106,02 (ô 14,58
   kề lỗ thông tầng giữ riêng); khung 7 T1 chữ thập 131,22 + 11,70 + 8,96 + 9,30 → 161,18 (sảnh 40,84 giữ riêng); T2 187,35 + 9,30 → 196,65.
   Test E80 (vòng chữ O một vùng; âm: vách + cửa cắt ngang vòng vẫn 2 vùng, đoạn nối có chữ tên phòng không gộp, sảnh chung MỘT cầu vẫn tách; chữ thập
   như khung 7 T1 một vùng), E18 (lối dọc 2 m + ô giao + hành lang 14,4 gặp ở góc chữ L: 18 + 10,8 → MỘT vùng 28,8), mốc Karaoke T2 16 → 14 vùng,
   T1 + T2 30 → 26 vùng.
(7) VÁCH LỬNG / KHE HỞ KHÔNG CÁNH (người dùng 30/11: "khi rải vùng báo cháy thì tách 2 vùng. Khi mà vùng tính toán diện tích thì 1 vùng thôi"):
   - VÙNG BÁO CHÁY (`PCCC_RAI` quét chọn, `rai_phong`): vách / tường 2 nét có ĐẦU TỰ DO có nắp, thân dài hơn cỡ cột (> 1,2 m), khe từ đầu vách theo
     phương vách tới mặt tường đối diện (nét vuông góc tia) ≤ 1,5 m (`KHE_VACH_M` = cỡ ô cửa đi cánh đơn 0,9–1,2 m + khuôn; NGƯỠNG MỚI, CHỜ NGƯỜI DÙNG
     CHỐT) thì khép khe như ô cửa (`CacMat` bước 1b, tham số `khepVach`), không cần ký hiệu cửa: HAI vùng, mỗi vùng dừng ở mặt vách phía mình. Căn hộ vách
     hở 1 m: 66,06 → 39,78 + 26,18 m². Không lấy 3 m (`HO_CUA_M`): E41 (hai thân tường 3 x 0,2 m cách tường đối diện 3 m, người dùng 28/11 "một phòng")
     bị chẻ. Khe rộng hơn (vách lửng hở 3,9 m) vẫn MỘT vùng ôm vách (66,35). Trụ / gờ ngắn ≤ 1,2 m (trụ dưới tường thang E46, gờ ngưỡng cửa) không phải
     vách. Phòng chữ L / T / U không bị chẻ thêm: bước (e) chỉ gộp khi hai đầu cầu là góc lõm, đầu vách là nắp nên cầu đầu vách không gộp.
     Đầu vách 1 nét (không nắp) chưa khép. Test E67.
     KHÔNG khép khi đầu vách nằm trong / sát (≤ 0,6 m) hộp ký hiệu thang bộ: đó là tường giữa hai vế thang, khe là chiếu nghỉ, không phải vách lửng
     trong phòng (nhà phố 01/12: khép khe 1 m ở đầu tường giữa hai vế tách vế thứ hai + lối trước thang khỏi buồng thang, hành lang 13,39 thành 17,32 m²
     ôm cả vế thang; nguyên tắc gian phòng: chỗ không có tường / vách / cửa thì không chia).
   - DIỆN TÍCH PHÒNG (`PCCC_DIENTICH`, mục dưới): KHÔNG khép, vách lửng / khe hở tính là MỘT phòng.

## Diện tích phòng (`PCCC_DIENTICH`, phân hệ Tiện ích thẻ DT; người dùng 30/11 "thêm 1 tính năng dành cho plugin ở tiện ích là diện tích phòng")
Bấm điểm trong từng phòng (Enter = xong). Ranh phòng = mặt kín nhỏ nhất quanh điểm dựng từ nét tường (`VungTaiDiem`, cùng lõi với bấm điểm của
`PCCC_RAI`): ô cửa giữa hai má tường thẳng hàng ≤ 3 m là ranh (cửa là ranh); vách lửng, khe hở không cánh KHÔNG chia (khác vùng báo cháy mục (7)).
Không làm gọn (`LamGon`), không lọc WC / thang: đúng mặt tường. Vẽ ranh trên layer `PCCC_DIEN_TICH` (không phải `PCCC_VUNG`, không rải theo nó) + chữ
"xx,xx m²" (dấu phẩy) trong phòng; dòng lệnh in diện tích từng phòng và tổng (`PCCC_DIENTICH phong=N m2=a+b tong=..`). Bản vẽ có layer tường
(TUONG, WALL, VACH...) thì chỉ dò bằng layer đó (nét `PCCC_VUNG` không làm ranh). Chưa có: ô cửa chữ T (cửa giữa đầu tường và tường vuông góc) không có
ký hiệu cửa thì không khép (lõi bấm điểm không đọc ký hiệu cửa). Test E67.
02/12 (người dùng: "chức năng riêng lẻ tính diện tích phòng hay hành lang thì gộp m2 lại", "Mặc định gộp đi"): nét bậc trong nhà, chữ tên phòng và đường
cắt gấp khúc hành lang không chia diện tích; mảnh vùng rải cùng gian cộng gộp (mục VÙNG MẪU NHÀ PHỐ L8 (c)). Bản vẽ không có layer tường thì phải bỏ nét bậc khi dò ranh.

## Soát chỗ hay thiếu vùng sau khi dựng (người dùng khoanh đỏ 21/11, Karaoke 123 tầng 2; AI vẽ bằng chatbot làm y như plugin)
Dựng xong (`PCCC_RAI` Enter mọi phòng, hoặc `vung_tu_dong`), chụp ảnh và dò từng chỗ sau. Mọi khoảng sàn đi lại được trong phạm vi đều phải nằm trong một vùng,
trừ khu được bỏ có lý do (WC, lõi / sảnh thang máy, buồng thang, ô thông tầng).
1. Ô giao hành lang với lối dọc / ngách nhỏ ≤ 2 x 2 m ở đầu hành lang: dễ bị bỏ như dải tường. Thiếu thì `vung_tu_dong` `p` = điểm giữa ô.
2. Hành lang chạy ngang qua buồng thang hở / ô thông tầng: mép sàn, lan can 2 nét (layer nét mảnh, không phải layer tường) là CẠNH vùng; vùng hành lang
   chạy liền qua đó. Thiếu thì vẽ polyline `PCCC_VUNG` theo mặt tường bên kia + mép lan can bên này.
3. Góc phòng bị cắt chéo, vùng có cạnh xiên vô lý: nét hatch tường đã nổ (nét 45° ngắn dày đặc trong dải tường) bị lấy làm tường. Plugin đã bỏ;
   tự vẽ thì không bám các nét đó.
4. Phòng có chữ tên mà không có vùng: đọc dòng `bo_...` (chữ khu khớp nhầm, vd "PHÒNG BỘ MÔN" từng khớp "phòng bơm"); đúng là phòng thì bấm điểm trong phòng.
5. Cả cụm phòng mất (nhà thi đấu, khối tách bởi sân) trong lưới trục: không phải hình chi tiết, phải có vùng.
Mọi chỗ bổ sung tay ghi lại vào file `07_CAD/01_TRI_THUC_VE/mau/` của công trình đó để sửa plugin.
6. NGƯỜI DÙNG 21/11 tối (tự sửa vùng tầng 2 Karaoke 123, ảnh `images/3.png` của phiên): vùng phải KẸP BO theo tường / vách thật, không kẻ thẳng qua
   chỗ hở. Phòng có WC riêng: vùng phòng BAO LUÔN khoảng sảnh nhỏ trước cửa WC (khoảng hở giữa cửa phòng / cửa buồng xí), CHỈ CHỪA buồng xí (có bồn cầu);
   cạnh vùng đi vòng theo vách buồng xí (vùng chữ L, có khấc), không cắt thẳng ở mặt khối WC. Ô giao đầu hành lang (≤ 2 x 2 m) GỘP vào hành lang
   (không thành vùng riêng). Plugin ĐÃ LÀM 23/11 (`GopMatNho`, bước 2b dưới); lối dọc vuông góc hành lang vẫn là vùng riêng như người dùng vẽ.
7. NGƯỜI DÙNG 23/11 (đường đỏ trên ảnh `12_KET_QUA/HOC_BAO_CHAY/anh/k4t2_nguoidung_23_11.png`, phòng thứ 2 từ phải dãy trên): đó là đường bao CHUẨN cho
   mọi phòng công năng và ô thang hở — khép kín, nối liền, bám mặt tường / vách / mép thang, khấc vào ôm sảnh trước WC, chừa buồng xí; KHÔNG băng ngang
   vô lý. Hành lang tại trục (1''–1')/(E–D) (ô giao đầu hành lang trên) phải liền 1 vùng với hành lang, trừ khi có dầm chặn (`GopMatNho` đã làm; bản
   người dùng chụp còn chạy plugin cũ). Sảnh / lỗ thông tầng: vùng riêng (luật ở `cua_thang_khu.md` mục Thang, giếng, lỗ thông tầng; plugin làm 23/11 tối).
   [THAY 24/12 phần "ô thang hở bám mép thang": sảnh thông tầng có thang mà trên là trần thì vùng trọn khoang, ôm cả thang; `cua_thang_khu.md` mục SẢNH THÔNG TẦNG CÓ THANG.]
   Soát lại 23/11 tối trên bản chép T2: mọi phòng dãy trên, dãy giữa, dãy dưới đã bám tường, ôm sảnh WC, chừa buồng xí; không còn cạnh băng ngang.
8. (LAN CAN: ĐÃ THAY 27/11 bằng luật 10 mục "AI vẽ vùng" dưới: lan can thì vùng chạm sảnh; phần còn đúng: vách / tường dừng nét đầu tiên phía mình)
   NGƯỜI DÙNG 23/11 ("hơi lố, đường line đầu tiên của lan can hay tường chứ"; hành lang dưới Karaoke 123 T2 kéo tới nét NGOÀI lan can 60 mm):
   cạnh vùng dừng ở nét ĐẦU TIÊN tính từ phía vùng của lan can / tường / vách (mặt phía mình), không lấy nét ngoài, không lấy mặt cột bên cạnh. Bề dày
   lan can không thuộc vùng nào; vùng bên kia (sảnh thông tầng) dừng ở nét phía nó. Sửa tay 23/11: vùng hành lang x 336915..356655 (19,74 x 1,8 m),
   rải lại 2 ĐB 4945 | 9850 | 4945. Plugin làm 23/11 (`LanCanKin` + `GopMatNho` c, test E27): xem `tuong_cot.md` mục lan can.

## AI vẽ vùng qua spec phải KHỚP plugin (người dùng 27/11, TESTBCHAY T1 + T2: "plugin đã làm đúng, AI thì sai")
`vung_tu_dong` (= `VungTaiDiem`) chỉ lấy mặt kín nhỏ nhất quanh điểm, KHÔNG chạy bước 2b `GopMatNho` và các lọc ở mục dưới. Vì vậy AI phải tự làm cho
ra đúng kết quả "Enter mọi phòng" của `PCCC_RAI`. Đối chiếu plugin với AI trên TESTBCHAY (toạ độ mm), từng luật:
1. HÀNH LANG (THAY 30/11, người dùng: "1 vùng. Nếu có vách hay tường hoặc cửa trượt hoặc cửa tại hành lang thì mới phân vùng"): hành lang mọi hình
   (thẳng, L, U, Z, T) là MỘT vùng; chỉ chia ở vách / tường cắt ngang hoặc ô có cửa đi / cửa trượt (mục "Phòng không vuông vức" (6)). Đoạn đi trọn từ
   tường mút này tới tường mút kia, kể cả ô giao ở đầu đoạn. [Cũ 27/11, BỎ: "mỗi đoạn thẳng là MỘT vùng chữ nhật riêng, KHÔNG gộp thành chữ U / L;
   đoạn nối dọc giữa hai hành lang (T1, T2 1,8 x 5,4 m) là vùng riêng; AI sai: vẽ một vùng chữ U 97,9 m²". Ở TESTBCHAY các đoạn đó có tường / cửa ngăn
   thì vẫn tách; không có thì nay gộp — đối chiếu lại số vùng T1, T2 ở cuối mục này.] PLUGIN 01/12 (sửa vòng 1): TESTBCHAY không có tường / cửa ở
   các chỗ đó: T1 một vùng hành lang vòng chữ O 116,83 m² (quét T1 + T2), T2 một vùng chữ U 106,02 m² (+ ô 14,58 riêng: mục 6).
2. HÀNH LANG THÔNG RA SẢNH: ranh là mặt tường của phòng kéo dài ở phía XA nhất (T1: mặt ngoài tường phải phòng góc dãy dưới, x 301894). Khoảng hở
   giữa phòng dãy giữa và khối thang (2,5 m) thuộc vùng hành lang: vùng C–B có thêm nhánh lên tới mặt dưới hành lang E–D.
   AI sai: cắt hành lang ở mặt tường phòng dãy giữa (x 299194).
3. SẢNH: là vùng riêng. Cạnh trên theo đáy khối thang (T1 -50208). Chừa thang và thang xoắn (bậc tới -51558 ở x 306354..308194). AI sai: chừa cả bề rộng
   thang 2.
4. SẢNH WC CHUNG nằm giữa hai phòng (khối WC giữa phòng, cửa vào từ hành lang): CHIA ĐÔI theo vách giữa, mỗi nửa gộp vào phòng kề. Phòng thành chữ L
   (30,5 → 32 m²). Buồng xí vẫn chừa. AI sai: bỏ cả sảnh.
5. TIỀN PHÒNG WC kề phòng (ô 1,3 x 2,55 m, chỉ có buồng xí phía trên, T1 trục 6–7) gộp vào phòng kề (37,05 → 40,36 m²). AI sai: để vùng riêng 3,18 m².
   (01/12, mục GIAN PHÒNG đầu file) Luật chung: tiền phòng / ô có MỘT PHÍA không tường, không vách, không cửa gộp vào vùng nó thông sang (khung 7 TM-03,
   TM-21: 2,52 m² gộp vào phòng khách / phòng chính). Phía đó là ô cửa giữa hai má tường (chỉ một phần cạnh) thì vẫn tách như vách lửng (2/).
6. KHOẢNG TRỐNG giữa phòng và lỗ thông tầng (T2: 2,7 x 5,4 m, x 354015..356715) có vùng riêng. AI sai: bỏ sót.
7. PHÒNG CÓ WC RIÊNG: vùng chữ L ôm sảnh trước WC, chừa buồng xí. AI đã đúng, trùng plugin tới mm.
7b. PHÒNG MẪU NGƯỜI DÙNG VẼ 30/11 (TESTBCHAY, hộp [222014,-83327,233414,-78528], tái hiện P.M01 tầng lửng trục 5, vùng 253D8 + 253D9):
   (a) mọi cạnh vùng nằm ĐÚNG mặt tường phía trong phòng (polyline mặt trong 24E3A), không tim tường, không mặt ngoài; cửa trên tường bao
   (block cửa đi) thì vùng đi thẳng qua ô cửa theo mặt trong tường đó. (b) Vách 100 mm có cửa đi chia hai phòng: mỗi vùng dừng ở mặt vách phía mình
   (225114 | 225213), không vùng nào lấn bề dày vách. (c) Phòng có WC riêng (bồn cầu + bồn tắm): vùng phòng chữ L/khấc, đi vòng theo mặt NGOÀI
   tường WC phía phòng (-81428, 228714), chừa trọn WC. (d) Khoảng trống phía trên WC, sát trục, KHÔNG có nét tường ngăn = cùng phòng với phần
   lớn bên kia trục: MỘT vùng (8,1 x 4,6 m + nhánh 3,5 x 1,7 m). AI / plugin sai trên bản thật: tách P.M01 ở trục 5 thành 2 vùng (5,45 m² + phần
   chính, 24E00 / 24DFC) và lấn bề dày tường ngăn P.M02 – WC (cạnh 218567 thay vì mặt phía P.M02); cửa trượt kính thì lấy mép kính phía trong.
Cách làm khi AI dựng vùng: `vung_tu_dong` một điểm trong mỗi mặt (phòng, từng ô sảnh nhỏ, từng đoạn hành lang). Rồi áp luật 1–6 để gộp hoặc cắt.
Gộp bằng `net` `PCCC_VUNG` `kin`, xoá mảnh theo handle. Xong thì đếm số vùng của từng tầng: T1 15 vùng, T2 16 vùng.
8. MÉP VÙNG KẸP SÁT TƯỜNG (người dùng 27/11, phòng T1 trục 2–3 hở 50 mm): đầu tường cụt và má cửa thẳng hàng mà mặt tường thật chạy song song ngay cạnh
   (≤ 150 mm, phủ kín khe) thì KHÔNG phải ô cửa: plugin bỏ cầu khép khe đó (`CacMat`, test E37), vùng ra 28,2 m² (trước 28,13). AI tự vẽ thì kiểm
   mọi cạnh vùng trùng mặt tường thật, không dừng ở đầu tường cụt.
9. MỌI CẠNH VÙNG LÀ MẶT TƯỜNG PHÍA VÙNG, ĐO BẰNG NÉT (người dùng 27/11, TESTBCHAY T1 hành lang C–B: "lố qua tường và không kẹp tường").
   AI lấy toạ độ cạnh từ hộp của mặt PHÒNG KỀ (phòng dãy dưới -55907) nên cạnh hành lang nằm ở mặt tường phía bên kia, ăn hết bề dày tường 200 mm
   (đúng: -55707); ranh kéo dài theo luật 2 (x 301894) kéo thẳng qua cột 301694..301894 và tường khối thang 301694..301794 (đúng: khấc vào 301694
   tới đáy khối thang -50208 rồi mới ra 301894). Cách làm: (a) cạnh nào không lấy thẳng từ kết quả `vung_tu_dong` của CHÍNH mặt đó thì `doc` `gi:"dt"`
   nét tường / cột quanh cạnh, lấy mặt gần vùng nhất; tường dày d thì mặt hai phía chênh d, không dùng toạ độ phòng bên kia. (b) Ranh kéo dài
   (luật 2, miệng chữ L) đi qua cột, tường, khối thang nào thì khấc theo mặt của chúng. (c) Vẽ xong chụp `anh` sát cạnh (≤ 8 m) xem nét hồng nằm trên
   mặt tường, không chạy giữa dải gạch tường. (d) Người dùng có thể vừa vẽ thêm nét (T2: nét 1FB0E y -48738 bịt khấc lan can): sửa vùng chỗ nào thì đọc lại nét chỗ đó trước.
   Plugin không mắc lỗi này (mặt dựng từ nét thật); lỗi chỉ ở phần AI tự ghép.
   (e) Người dùng báo "vùng chưa sát mép tường" (27/11, TESTBCHAY T2 dãy dưới, tường 342315–342515 giữa hai phòng): nét hồng thấy được ở mặt tường
   BÊN KIA là cạnh của VÙNG KỀ; cạnh của vùng đang xét trùng nét viền tường phía mình nên bị nét xám che. Người dùng xác nhận đúng như vậy.
   Trước khi sửa: `doc` `PCCC_VUNG` hai bên tường + nét tường, lập bảng cạnh – toạ độ – mặt tường, chỉ rõ nét hồng nào thuộc vùng nào; chỉ sửa cạnh
   lệch thật, không dời cạnh đúng ra giữa tường. Báo người dùng bằng bảng đó (đỡ một vòng hỏi lại).
   (f) CỘT TO HƠN TƯỜNG: KHÔNG lấy mặt cột làm cạnh vùng (người dùng 27/11, TESTBCHAY T2 dãy dưới, tường ngăn WC giữa hai phòng): cột 300
   (x 349465..349765) đầu tường ngăn 200 (mặt thật 349515 / 349715); AI kéo cạnh hai vùng theo mặt cột xuống suốt chiều dài tường nên mỗi bên hở 50 mm.
   THAY 28/11 (người dùng, `tuong_cot.md` gạch 28/11): cột lồi ra bao nhiêu cũng KHÔNG khấc, vùng kẹp thẳng theo mặt tường; câu dưới chỉ còn để biết lịch sử.
   Đúng (cũ): cạnh vùng theo mặt TƯỜNG; chỉ đoạn sát cột mới khấc theo mặt cột (cột lồi ≤ 150 mm thì kẹp thẳng mặt tường, như luật 8). Nguyên nhân sót:
   `doc` mặc định chỉ trả nét nằm TRỌN trong `hop`, nét tường dài vượt hộp soi không hiện, chỉ thấy cột. Soi tường quanh cạnh vùng LUÔN dùng
   `"cat":true` (plugin thêm 27/11, test `chay_thu.ps1` "doc cat:true"); không thấy nét tường thì chụp `anh` sát (≤ 0,5 m) đo mặt hatch, không đoán theo cột.
10. VÁCH VÀ LAN CAN (người dùng chốt 27/11, THAY mục 8 "Soát" ngày 23/11 cho lan can): "khi nào đó là vách thì mới chạm tới mép vách, còn lan can
   thì chạm tới sảnh luôn". Vách / tường: vùng dừng ở mặt phía mình. Lan can (2 nét hoặc polyline kín mỏng 30–90 mm trên layer thường): bề dày lan
   can thuộc vùng phía hành lang, vùng chạm mép sảnh / ô thông tầng (TESTBCHAY T2 hành lang C–B x 356715, 35,64 m²). Nét người dùng vẽ thêm để
   làm thẳng (T2 y -48738, cách lan can 140 mm) là vách: vùng dừng ở đó. Plugin: `GopMatNho` bước (d) (`NhanVung.cs`), test E23, E27, bản chép Karaoke 123 T2.
Mép vùng theo đáy dầm, theo mép sảnh thông tầng: người dùng sẽ train thêm, có mặt cắt (cao trần, b x h dầm) và mặt bằng dầm để đối chiếu.
Khi đó xem `dam_khoang.md`.

## Plugin dựng phòng thế nào ("Enter mọi phòng" của `PCCC_RAI`)
1. Gom đoạn nét từ đối tượng quét chọn (`ThuNet`), tách cột, nhận trục, khép khe cửa, dựng mọi mặt kín (`CacMat`), chỉ giữ mặt có tâm trong khung chọn.
2. `PhongThat`: mặt ≥ 1 m², rộng TB (2A/P) ≥ 1 m, không chứa mặt khác bên trong. 2A/P chỉ bằng nửa cạnh ô vuông: ô ≥ 3 m² có diện tích / cạnh dài
   hộp bao ≥ 1,5 m cũng giữ (Karaoke 123 21/11: ô giao hành lang 2,0 x 1,8 m = 3,6 m², 2A/P = 0,95, và 1,8 x 1,8 m viền khấc cột, bị bỏ im lặng
   như dải tường; mẫu có đầu báo ở đó. Test E18). Mặt bị bỏ ở bước này KHÔNG in dòng lệnh; bấm điểm trong ô thì vẫn rải.
2b. `GopMatNho` (người dùng 21/11 tối, in `gop_sanh= gop_o_nho=`): hai mặt mà chỗ chung CHỈ là cầu khép khe (không nét thật nào song song cách ≤ 10 mm
   ở 1/4, 1/2, 3/4 cạnh chung) là cùng không gian. (a) Mặt bị `PhongThat` bỏ, 0,8–6 m², 2A/P ≥ 0,5 m, không chứa dấu hiệu WC (`GomKhu`) hay hình kín cỡ
   bồn cầu / lavabo (`GomVatDung`: polyline kín, elip, tròn, cạnh 0,25–0,9 m, không thuộc tường / cửa / cột) → gộp vào phòng gốc kề lớn nhất (một lượt:
   buồng xí chỉ kề sảnh không bị kéo theo). (b) Phòng ≤ 4 m² (ô giao) → phòng kề lớn nhất; hai dải hành lang (2A/P ≤ 2,5 m, cạnh dài ≥ 2,5 lần) CÙNG
   PHƯƠNG, cầu chung dài ≥ 0,8 bề rộng (cắt ngang trọn hành lang; cầu ô cửa 0,9 m không tính) → một. Test E18 (ô giao vào hành lang 18 m²), E22, E22B, E23.
   Sau (a)–(d): hốc tường và (e) miệng phòng chữ L / T / U (mục "Phòng không vuông vức" (3), (4); `MiengPhong.cs`).
   NGƯỜI DÙNG 25/11 (Karaoke 123 tầng 1, phòng (A-B)/3'-4: "chưa bao quanh tường WC trong phòng"): vùng phòng phải ÔM sảnh trước cửa WC, đường bao đi vòng
   theo mặt ngoài tường WC (phòng 25,65 → 27,3 m², như các phòng tầng 2). Lỗi: cánh cửa WC vẽ polyline kín 40 x 690 mm trên LAYER TƯỜNG, dựng như tường
   khoét vào sảnh 1,1 x 1,5 m, chu vi tăng 1,4 m, 2A/P còn 0,49 < 0,5 nên (a) không gộp. Sửa: bề rộng của (a) lấy thêm theo chu vi HỘP BAO (khấc, gai
   mỏng không tính). Test E33.
   NGƯỜI DÙNG 26/11: (a), (b) KHÔNG gộp khi cầu chung nằm ở ô cửa có cung cánh (hộp cung chạm cầu, phủ ≥ 80 % chiều dài cầu): ô đó thành vùng riêng
   (`o_nho_qua_cua=`). Test E34. Karaoke 123 T2: cánh 0,89 m đứng tự do trên chỗ thông 1,5 m (phía trên hở) = sảnh mở, vẫn gộp (59 %; bản chép giữ 16 vùng).
   30/11 (khung 6 hoc_bao_chay, người dùng xem: 5 dải mới không phải phòng): dải hẹp (bề rộng hẹp nhất theo phương các cạnh, `RongHepNhat`, < 0,9 m) KHÔNG thành vùng riêng qua cửa:
   dải 0,7–0,8 m trong bề dày tường ngoài có block cửa sổ ("Cua so 2800", "Cửa sổ 3300": `GomCua` coi là cửa) không phải phòng (khung 6: 84 → 79 + WC 74).
3. Lọc lần lượt, mỗi lọc in một dòng: ô X, gạch chéo (`bo_phong=`), ngoài trục (`bo_ngoai_truc=`), WC / thang (`bo_khu_khong_bao=`), sảnh thang (`bo_sanh_thang=`),
   chữ khu (`bo_khu_ten=`), hiên (`bo_hien=`), cụm phòng nhỏ tách xa mặt bằng chính (hình chi tiết, mặt cắt: `bo_cum=`).
   `bo_cum` không xét phòng có tâm trong khung trục (trường học khung 6, 21/11: 2 tầng chọn một lần, nhà thi đấu cách dãy học một sân > 2 m
   thành cụm < 20 % cả tầng 2, bị bỏ như hình chi tiết; mẫu có 15 đầu báo). Hình chi tiết ngoài trục đã lọc ở `bo_ngoai_truc`.
4. Mặt tự dựng được làm gọn (`LamGon`: bỏ bậc tường, học trần, góc cột; cột lồi cỡ ≤ 1,2 m bất kể sâu: `BoCotLoi`; giữ tường vát / cong và bậc
   hốc theo mục "Phòng không vuông vức" (1), (2)) rồi vẽ lên `PCCC_VUNG`.
   Người dùng 28/11: trước bước 3 `PhanTangX` xét ô X theo tầng; sau `LamGon` `NoiSanhThang`, `KhoetOX` (khoét ô X, ram dốc khỏi phòng kề;
   `tach_o_x=`, `bo_ram_doc=`), rồi `ChieuThongTang` (tầng sàn lỗ: bỏ phần dưới ô X), khoét thang (tâm hộp hoặc tâm hai nửa hộp thang trong vùng).
Bấm điểm trong phòng (`VungTaiDiem`): dò dần bán kính từ 10 m, lấy mặt kín nhỏ nhất chứa điểm; không áp các bộ lọc trên (bấm = cho phép).

## Xưởng
Khoang theo vì kèo / dầm: `dam_khoang.md`. Bài học xưởng Quyết Thắng (L1–L8, số liệu đối chiếu): `07_CAD/01_TRI_THUC_VE/mau/phan-vung-xuong-mai-keo.md`.
