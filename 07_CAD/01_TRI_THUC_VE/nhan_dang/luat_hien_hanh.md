# Luật nhận vùng gian phòng ĐANG hiệu lực (gom 22/12/2026, mã cập nhật 23/12)

Mỗi luật một dòng: luật · ngày + lời người dùng · mã (hàm) · chỗ nguyên văn. File này là MỤC LỤC: lời đầy đủ, ca đo, trị số nằm ở chỗ nguyên văn.
Lời mới nhất thắng. Luật mới: sửa đúng dòng ở đây, ghi nguyên văn vào file chi tiết, dòng cũ chuyển xuống bảng "Đã bỏ".
- Chỗ nguyên văn: `PV` = `phong_vung.md`, `CT` = `cua_thang_khu.md`, `TC` = `tuong_cot.md`, `TT` = `truc.md`, `RD` = `../ve/bao_chay/rai_dau_bao.md`. Số sau là số dòng lúc 23/12; lệch thì tìm bằng chữ trong ngoặc kép.
- Mã: **K** = có ở cách khối cứng (`07_KIEN_TRUC/cad/KhoiCung.cs`, `HopDac.cs`); **C** = có ở lõi cách cũ hoặc bộ lọc của `Rai.cs`, `NhanVung.cs`, `MiengPhong.cs`, `SanTamCap.cs`, tác dụng khi chạy `"cach":"khoi"` thì chưa kiểm riêng từng luật;
  **CHƯA** = chưa có mã. Luật chỉ ghi K thì KHÔNG có tác dụng ở bản vẽ mà máy chọn cách cũ (mục 17).

## 0. Chuẩn đúng, sai
- Đáp án là bản vẽ PCCC ĐÃ DUYỆT: chỗ nào bản duyệt có đầu báo thì mới có vùng rải; máy khác bản duyệt là máy sai, kiểm lại máy trước · 24/12 "chỗ nào có đầu báo thì mới có vùng rải, nếu mà bạn nhận diện sai thì kiểm tra lại" · lời nguyên văn chỉ ghi ở dòng này; số đối chiếu ở PV 285 "ĐỐI CHIẾU BẢN VẼ ĐÃ DUYỆT"

## 1. Tường, vách
- Phòng là sàn bao bởi KHỐI CỨNG (tường, cột, vách, lan can), nhận theo HÌNH, tên layer chỉ là gợi ý · 12/12 "khoảng dày 200-100mm và có nét hatch" · K `DocKhoi`, `DungNenKhoi` · PV 8–16
- Tường là dải dày 80–350 mm: hatch, hoặc 2 nét song song không hatch; BTCT tô SOLID dạng dải dài cũng là tường · 12/12 · K `ThemTuong2Net` · PV 13
- Vách 2 nét 50–80 mm chỉ là tường khi cùng phương (≤ 2°) với tường dày đã có · 12/12 · K · PV 27
- Tường 2 nét không hatch vì có lỗ mở ở cao độ mặt cắt vẫn là tường · 15/12 "Tường thật, máy đúng" · K · PV 65
- Mép vùng sát MẶT TƯỜNG phía phòng; làm gọn không lấp tường có hatch · 27/11, 02/12 (L1), 15/12 "không lấp. Lí do là vì nó là tường có nét hatch" · K `LamGonKhoi` · PV 68, 333, 667
- Khấc đổi bề dày tường không phải đầu tường: không bắc cầu từ đó · 14/12, 16/12 · K `TuaMat`, `DauVui` · PV 61, 114
- Bậc thang vẽ bằng ô chữ nhật kín (từ 3 ô bằng nhau, rộng 0,2–0,35 m, dài từ 0,6 m, kề cạnh dài) không phải đầu tường: không bắc cầu từ đó, thân ô vẫn là khối · 24/12, thang thoát ngoài nhà karaoke · K `OBac`
- Hai nét ngang ô cửa đi trùng đường cửa đóng là NGƯỠNG CỬA, không phải tường 2 nét · 24/12, rút từ nhà phố (P.103), chưa có lời người dùng · K `ThemTuong2Net` · PV 9 (g) điểm 8
- Vòng hatch vẽ đi về nhiều lượt ở đầu tường: cạnh ngược chiều triệt tiêu từng cặp, phần lẻ giữ · 24/12 (lỗi máy) · K `HopVongCham`
- Bậc sâu, hốc tường, tường xiên, tường cong: giữ nguyên, không kẻ thẳng · 30/11 "phòng không vuông vức" · C `LamGonGoc` · PV 536, 540
- Mây khoanh sửa đổi (REVCLOUD) không phải tường dù nằm layer tường · 23/12, Hoàng Anh 2 T1 · CÓ `MayKhoanh` (`NetHinh.cs`), in `net_hinh … may=N` · PV 303
- Nội thất, thiết bị, thẻ, kích thước, nét Defpoints không bao phòng; block thiết bị vẫn lấy hatch và nét layer tường bên trong · 12/12, 16/12 · K `LopBoKhoi` · PV 16, 61, 99
- Vách: vùng dừng ở mặt vách phía mình. Lan can: vùng chạm tới sảnh · 27/11 "khi nào đó là vách thì mới chạm tới mép vách, còn lan can thì chạm tới sảnh luôn" · C `LanCanKin`, K `Dai8a` · PV 688
- Vách kính, cửa sổ giữa hai không gian là ranh; mép vùng ở mặt trong · 05/12 · K (≥ 3 nét song song) · PV 91, 264
- Vách kính là ranh của vùng khi trong khung có nét kính (từ 3 nét song song) và có đố ở ít nhất một đầu; khung dày từ 0,2 m phải thấy tấm kính vẽ hai nét cách nhau 2–40 mm (một nét trong lòng là quầy, kệ, ghế, bậc, rãnh). Phải có một khe từ 50 mm giữa hai nét liền nhau. Khung hai lớp kính (0, 10, 90, 100) nhận khi đố vẽ kín bốn cạnh; đố sâu từ 0,2 m xen giữa các đố thường thì vẫn lấy bề dày của nét kính. Nét kính dừng ở mép trong của đố vẫn nhận, đố cách tường, cột, tấm bên tới 0,06 m. Ranh thêm sau khi đã bắc cầu, tấm kính không thành khối tường; ô đã có cầu khép (cửa sổ trong tường, nhà phố P.M02) thì giữ cầu đó. Dải kính nằm lọt trong một phòng hay một hành lang vòng (bình phong, tấm gắn một đầu vào tường, phòng kính đứng rời, cụm phòng kính giữa sàn) không phải ranh, như trước 26/12. Chỉ có hai nét (lan can có trụ, kệ, tủ có nắp) thì không phải kính. Chưa nhận, như trước 26/12: kính giữa khung mà mọi khe dưới 50 mm (0, 45, 55, 100), hai nét trơn không đố, vách kính ngăn hai phòng trong khối giữa có hành lang vòng. Khoảng giữa hai ô kính cố định thẳng hàng cũng là ranh khi các cánh cửa lùa che hết khoảng, mỗi cánh ngắn hơn khoảng đó và có hai mặt cách nhau 10–60 mm trong bề dày khung; nét chạy suốt khoảng là ngưỡng, quầy, ghế, kệ kê thẳng mặt kính chỉ có một mép trong khung, hoặc có thêm mép mặt đá nhưng cạnh bên chạy ra ngoài khung quá 100 mm (cánh lùa thì nét bịt đầu nằm trọn trong khung): không tính. Cánh vẽ một nét cũng chưa tính. Chưa có ranh: cửa lùa một cánh vẽ đúng bằng khoảng, cửa lùa giữa ô kính và tường: phòng tràn sang bên kia, có `can_soat` khi bên kia có chữ BAN CÔNG hay lan can kính, còn hiên, hành lang bên không chữ sau lan can thường thì không có dòng nào. Cửa lùa hai ray vẽ ba nét chắn hết ô mở thì tách hai bên, như cửa. Còn nhầm: hộp rèm, máng đèn, kệ mỏng dưới 0,2 m vẽ ba nét chắn hết một ô mở · 26/12, rút từ luật trên, hội trường Hoàng Gia T2 (vùng tràn ra ban công 114,5 m²) · K `ToiHetDo`, `RanhKinh`, `DungNenKhoi` (`KhoiCung.cs`; bỏ dải kính thì khoang thang `KhoangThang` đo lại; các số mm là số máy đặt)
- Vách kính CONG (2 cung đồng tâm) cũng là tường · rút từ luật trên, ca Hoàng Gia T3 22/12 · K `CungNet`, `KhoiCong` (hai cung cách 50–245 mm) · PV 264 ; 220
- Hatch gạch chéo thưa là công trình hiện hữu: không vùng · 20/11 · C `LaGachCheo` · TC 20
- Trục không phải biên phòng; phòng ngoài trục ngoài cùng không vùng nếu người dùng chưa cho phép · 17/11 · C (cách khối cứng KHÔNG áp `bo_ngoai_truc`) · TT 14, PV 41

## 2. Cột
- Cột lồi bao nhiêu cũng kẻ thẳng theo mặt tường, không khấc · 28/11 · K, C `BoCotLoi` · TC 52
- Cột đứng giữa phòng: bỏ qua · 12/12 · K · PV 24
- Khoảng trống chỉ có cột là MỘT vùng, không suy ra dầm từ hàng cột · 05/12 · K · PV 262

## 3. Cửa
- Cửa đi là ranh, kể cả cửa không có má tường · 14/12 · K `DoanCua` · PV 61
- Cánh và cung chỉ là BẰNG CHỨNG có cửa, không phải biên · 12/12 · K `GomDuongCua` · PV 16
- Ô mở coi là "có cửa" khi cánh / hộp cửa phủ ≥ 60 % bề rộng ô · 12/12 · K `CoCuaO` · PV 34
- Khung và ngưỡng cửa không thuộc vùng nào · 16/12 (rút từ hai bản người dùng vẽ) · K · PV 104
- Cửa trượt cũng là cửa · 30/11 "cửa trượt hoặc cửa tại hành lang thì mới phân vùng" · C `CanhTruot` (layer tên CUA / DOOR) · CT 44
- Cửa vẽ một nét ở vị trí đóng và từ 2 nét ở vị trí mở: nét lẻ là ngưỡng, bên nhiều nét là cánh; các nét cánh cách nhau ≤ 60 mm, rộng hơn thì không đoán · 24/12, rút từ nhà phố · K `GomDuongCua`
- Cửa sổ sát góc tường (một má là mặt tường vuông góc) vẫn là ranh, dài ngắn không kể · 24/12, rút từ nhà phố (P.M02) · K `LaCuaSo`
- Cửa đi ngang hành lang tách hành lang làm hai vùng · 26/11, 30/11 · K · PV 428
- Ô nhỏ sau cửa có cánh là vùng riêng (nếu không phải WC) · 26/11 "không, phải tách riêng biệt" · K · PV 429

## 4. Ô mở không có cửa
- Hai đầu tường thẳng hàng đối nhau: KHÉP, mọi độ rộng; cầu > 6 m ghi cảnh báo `khep_dai` · 12/12 "trước mắt là khép hết đi" · K `DungCau` · PV 19
- Đầu tường CỤT nhìn sang mặt tường vuông góc: luôn khép, hai vùng · 12/12 "luôn khép, tách ra làm 2 vùng trong và ngoài, cứ có tường là vậy" · K `DungCau` · PV 19
- Chỗ không tường, không vách, không cửa thì hai phía là MỘT vùng · 01/12 "không có gì cả. Gộp lại vùng cho tôi"; 15/12 "Không tách, gộp một vùng" · K, C `GopGianPhong` · PV 88, 301
- Vách lửng hở ≤ 1,5 m, không cánh: vùng báo cháy tách HAI, tính diện tích là MỘT · 30/11 · C · PV 588
- Miệng phòng chữ L / T / U của cùng một phòng: gộp · 30/11 · C `MiengPhong.cs` · PV 553
- Bậc trong nhà (đúng 3 nét cách đều, chạm hai tường) là ranh vùng rải · 02/12 (L8a) "từ bậc thang là tách rồi" · K · PV 94, 381

## 5. Góc chữ L ở ô mở (PV 9 (g), dòng 121 trở đi)
- Mặc định KHÉP; chỉ gộp khi bên kia là mặt tường chạy suốt và giữa trống hẳn · 22/12 "đúng" (bếp Hưng Hòa 49,84 m², Hoàng Gia T5 31,92 m²) · K `OGocL`, `MatChayQua`, `DaiTrong` · PV 121
- Hai góc chữ L SO LE quá 0,35 m: MỘT vùng, lối rộng hay hẹp · 22/12 ~22:00 "1 vùng hết đi" · K `DungCau` · PV 135
- Hai góc gần thẳng hàng (hình `n2`, lệch 0,3 m): HAI vùng, tách ở chỗ hở · 22/12 tối "hai vùng" · K `DungCau` · PV 129
- Góc tường vẽ hai mảnh chồng (góc WC đặc) xét như góc chữ L, không phải đầu tường cụt · rút từ hai luật trên · K `OGocDac` · PV 19, 121
- Nhánh kia của góc là cửa sổ hoặc cửa đi sát góc: vẫn là góc chữ L, không phải đầu tường cụt, không bắc cầu qua phòng trống · 24/12, rút từ nhà phố P.M02 21,46 m² người dùng vẽ một vùng · K `DungCau`, `OGocDac` · PV 9 (g) điểm 8

## 6. Hộp PCCC, hộp kỹ thuật, hộp gen
- Hộp PCCC là TƯỜNG: miệng hộp khép thẳng theo mặt tường, trong hộp không vùng, góc hộp không bắc cầu · 22/12 ~21:25 "tường nối thẳng qua nhau luôn và bỏ trống vùng hộp chữa cháy đó" · K `HopDac.cs` · PV 131, CT 51 ; 205
- Nhận hộp PCCC theo hình (hốc nông sát tường hoặc bọc cột); chữ "PCCC" chỉ là gợi ý · 22/12 · K `HopDac.cs` (lòng ≤ 0,65 × 0,87 m) · PV 131 ; 205
- Hộp kỹ thuật (ô dấu X), hộp gen lấn vào góc phòng: KHOÉT như hộp PCCC, vùng đi theo mặt ngoài hộp · 22/12 ~22:00 "chưa đi theo đường tường, có hộp kỹ thuật lòi mà"; 02/12 (L1) · K `HopDac.cs`, `KhacRong`, C `KhoetOX` · PV 137, 335 ; 205
- Phòng KHO nhỏ có cửa vẫn có vùng, khoét hộp như trên (Hoàng Gia T3 vùng 6; mẫu đúng là KHO tầng 4, 3,06 m², 6 đỉnh) · 22/12 ~22:00 · K `TenHop`, `HopChu` · PV 137 ; 228

## 7. Hành lang
- Hành lang nối hành lang không qua cửa, không qua tường là MỘT vùng `PCCC_VUNG`, kể cả chữ L, T, Z · 22/12 ~22:00 "Các vùng hành lang thì bị tách vùng riêng. Hãy fix sao cho oke nha" · K `HanhLang`, `MiengHanhLang`, `HopHanhLang` (27/12: hai mặt đều là hành lang trong nhà theo `LaHanhLangNhieuCua`, qua ô mở không cửa, không kính, không nét liền trong ô, miệng rộng mấy, hai mép lệch cũng vậy: nhớ miệng lúc lọc vùng, hợp ở bước cuối, sau khi chọn cách, nên mọi bước lọc vẫn xét từng khúc. Không ghép: mặt có chữ SẢNH, sảnh trước thang bộ, hành lang bên, hành lang vòng, ban công, gian mở mang tên phòng khác, vùng vẽ sẵn, và vùng bước sau đã bỏ: buồng thang, ram dốc. Tên phòng ghi bằng thuộc tính block (đang hiện, không phải mã có số hay gạch nối) cũng chặn: SẢNH, LOBBY luôn chặn; thẻ khác (KHU CHỜ, P.101, kể cả EXIT, DKT) chặn khi trong mặt không có chữ HÀNH LANG, kèm dấu soát "chưa hợp vì thẻ …", `GomChuThuoc`. Còn hở: xem `phong_vung.md` (i) 7) · PV 137 ; 205
- Đoạn thẳng chỉ cắt lúc RẢI: mỗi đoạn một hàng đầu báo giữa bề rộng; ô giao thuộc đoạn dài hơn · 25/11, giữ 22/12 · CÓ `LuoiTach`, `CatNgang` (`Rai.cs`) · RD, PV 137
- Hành lang mở ra sảnh hoặc gian rộng hơn: hai vùng, hành lang dừng ở miệng · 26/11, 10/12, 14/12, giữ 22/12 · K `HanhLang` · PV 127, 427
- Hốc miệng không cửa mở ra hành lang thuộc hành lang, mọi độ sâu · 14/12 "cửa mở ra hành lang mà nên nó thuộc hành lang" · K `Hoc8b` (mã giới hạn miệng ≤ 3 m); hành lang chữ L, T không chữ nhận theo hình `HinhHanhLang` (2A/P ≤ 2,5 m, nửa chu vi ≥ 6 lần bề rộng đó) cũng nhận hốc, nối với hành lang khác ở `HopHanhLang` (27/12); không phải hốc, hành lang thẳng hay có chữ cũng vậy (26/12): chỗ có bậc thang (nét hoặc ô kín `OBac`: từ 0,7 m thì mọi hướng, 0,6–0,7 m thì phải song song miệng hốc; ngăn tủ sâu tới 0,6 m vuông góc miệng thì vẫn là hốc), chỗ có chữ hay thiết bị WC, lavabo, chỗ đã bỏ vì ô X, thang, hành lang bên (`NenKhoi.KhongRai`), lô gia có một phía ngoài nhà là lan can (`GiapLanCan`; khung cửa sổ vẽ cặp nét dưới 80 mm không phải lan can: từ 4 nét song song, hoặc 3 nét cách đều dày từ 90 mm, `LaKhungCuaSo`). Ô không chữ chỉ bị bỏ vì ĐOÁN thì vẫn thuộc hành lang khi miệng không cửa: hốc có ghế chờ, chậu cây, máy nước (hình kín nhỏ giống thiết bị WC), hốc trước cửa WC ("khu WC"), hốc cạnh hộp gen ("sảnh thang máy") · PV 54
- Dải đầu khối phòng giữa (nối hành lang trên với dưới) là một vùng · 14/12 "luôn như karaoke" · K `CatVongHanhLang` (dải ≥ 3 m) · PV 56; xem "Chưa rõ" 1
- Hành lang bên (một phía hở ra sân hoặc ngoài nhà): không vùng, không đầu báo · 23/11 "hành lang bên làm gì rải đầu báo" · C `HanhLangBen`, `NoHanhLangBen`; mép ngoài là lan can kính thì vẽ y như mặt dựng kính: giữ vùng, `can_soat` "nghi là ban công, hành lang bên sau lan can kính" khi hẹp tới 3 m (chữ L cũng tính) và không có chữ tên, chữ ghi chú (GẠCH, DỐC 1%) và HÀNH LANG không tính, dòng này xếp sau cùng, chỉ có khi máy lấy cách khối cứng (26/12) · dải dài từ 4 lần rộng thông với hành lang bên, lô gia, ban công đã bỏ thì bỏ theo khi: mép dọc có lan can từ nửa chiều dài; hoặc một mép nhìn ra ngoài, mép kia giáp phòng, mà nối ở đầu dải hay từ hai phía (kèm dấu soát). Còn lại là hành lang trong nhà: giữ vùng, kèm dấu soát, trừ khi hai mép đều giáp phòng và chỉ nối một phía (27/12) · CT 209

## 8. Sảnh
- Sảnh lớn, sảnh tiếp tân, chữ SẢNH / LỄ TÂN: có vùng riêng · 21/11 "sảnh thang máy thì không, sảnh tiếp tân hoặc sảnh thì có" · C `GomKhu` · CT 185
- Sảnh thang máy ≤ 30 m² dạng buồng đệm (ít cửa): không vùng; mở thẳng ra hành lang thì thuộc hành lang, kể cả sảnh chỉ ghi THANG MÁY (kề ô X của giếng mà trong mặt không có X thì là sảnh, không phải giếng, 26/12 `laGieng`). Miệng không cửa, không kính, rộng bao nhiêu cũng nhập vào hành lang, sảnh có mặt kính ngoài nhà cũng vậy, luôn có dấu soát "sảnh thang máy tính vào hành lang"; không nhập được (cột giữa miệng, hành lang vòng, hành lang bên đã bỏ, sảnh mang chữ khu như HIỆN HỮU) thì có dấu "chưa có vùng"; ô không chữ SẢNH, không có cửa tầng thì không nhập, có dấu (26/12, `OMoGiua`, `NoiQuaCau`; chỉ khối cứng; sảnh không chữ mà máy không bỏ thì vẫn là vùng riêng; sảnh có thang bộ hở chưa nhập, chưa có dấu) · 16/11, 21/11, 02/12 · C, K (nhập qua miệng) · CT 177, PV 361
- Buồng đệm trước thang, có cửa cánh, không tên, ≤ 6 m²: không vùng, không gộp hành lang · 02/12 (L6) "có gì đâu" · C (mã hiện chưa rà theo L6) · PV 361
- Hốc trước thang KHÔNG cửa: thuộc hành lang · 02/12 (L3) · K `Hoc8b` · PV 361
- Tiền phòng không cửa gộp vào phòng; sảnh WC chung giữa hai phòng chia đôi · 01/12, 27/11 · C `GopMatNho` · PV 301, 651

## 9. Thang
- Khu thang không vùng ở MỌI tầng thang đi qua, kể cả tầng đầu trên; tầng cao hơn là sàn thường · 22/12 "Bạn phải xem thang đó đi tới tàng mấy" · một phần (bỏ theo nét thang vẽ ở tầng đó) · CT 52
- Buồng thang bộ có cửa: bỏ CẢ buồng; thang hở giữa sảnh: chỉ trừ phần bậc; hành lang, sảnh (có chữ HÀNH LANG; có chữ SẢNH, TIẾP TÂN và thấy nét bậc hay trên 30 m²; hoặc trên 30 m² hay thấy nét bậc mà có cửa mở vào từ 3 phòng khác nhau, WC nhỏ cũng đếm, không tính phòng mang chữ HÀNH LANG; luôn có dấu soát) từ 60 m² trở xuống có khu thang hở cũng vậy, không bỏ cả mặt (26/12, `boKhu` trong `Rai.cs`) · 05/12 · K, C (thang ≥ 50 % phòng thì bỏ phòng) · PV 265, CT 66
- Vách lửng cạnh thang hở không làm thang thành buồng: vẫn chỉ trừ phần bậc, chỗ sau thang thông với phòng qua đầu vách vẫn là vùng. Không trừ ra được (vách kéo tới tường sau, thang giữa phòng) thì giữ vùng, có dấu soát "vùng phủ bậc thang" · 27/12, theo luật 05/12 · K `TruThangVach` (`Rai.cs`)
- Chiếu nghỉ bị mép tay vịn, cốn thang vẽ sát bậc đầu cắt rời khỏi buồng thang vẫn là buồng thang: ô không chữ, một phía là dãy bậc phủ ≥ 90 % bề ngang cách không quá một bước (0,36 m), sâu không quá bề ngang, mọi miệng không cửa (từ 0,6 m; hẹp hơn là khe tường vẽ hở) đều mở sang mặt có bậc không thành vùng, nhiều nhất một phòng mở cửa vào (hai phòng là sảnh) ⇒ bỏ, có dòng soát. Xét ở mức mặt, không xoá nét nào: vách kho, WC gầm thang luôn là tường (kín quanh, không có miệng nên không dính) · 26/12, theo luật trên · K `LaChieuNghi`, `SatBac` (`KhoiCung.cs`)
- Buồng thang hai vế cạnh nhau: hộp bậc chưa tới 1/2 buồng nhưng phủ trọn bề ngang, phần còn lại là chiếu nghỉ (mỗi đầu ≤ 1 lần bề ngang) thì vẫn là buồng thang, không vùng; vùng có tên phòng, hoặc một đầu dài hơn, thì không áp, chỉ khoét cả hai vế lẫn chiếu nghỉ (phòng có tên: đầu không chữ dài quá 0,65 bề ngang là phần nhà sau thang, không phải chiếu nghỉ) · 24/12, theo luật trên · K `BuongHaiVe` (`Rai.cs`, in `bo_buong_thang_bac=`); C, K `buongHai` (`Rai.cs`, in `buong_2_ve=`), cùng hai điều đó
- Buồng thang xoay có cửa: không vùng (≥ 8 bậc hướng tâm, có số bậc hoặc chữ LÊN / XUỐNG, không còn chỗ trống 1,5 x 1,5 m, mọi đỉnh vùng cách thang ≤ 2,5 m; mã chỉ áp khi rải báo cháy, không xét buồng có cửa hay không) · 05/12 điều 3, mã 24/12 · CÓ `ThangXoay.cs` · CT 252
- Phòng nằm DƯỚI thang vẽ mặt cắt (còn gầm trống): không khoét, vùng phủ tới tường · 15/12 "phải lấp luôn qua sát mép tường" · K `ThangMatCat`, `DuongCatThang` · PV 70
- Phòng mở thẳng ra khu thang: ranh ở nét bậc gần mũi tên nhất, khu thang không vùng · 15/12 · K `KhoangThang`, `VeThang` · PV 73
- Kho, phòng nhỏ có tên và cửa riêng dưới gầm thang: có vùng · 23/11, 30/11, 22/12 · C `ThangHo` · CT 52, 230
- Thang hở của hành lang bên: không vùng · 30/11 "cũng không cần phải rải vùng" · C `ThangHo` · CT 230
- Tam cấp ngoài nhà (chấm tròn + mũi tên): không vùng · 30/11 · C `GomCham`, `DuongBac` · CT 271, PV 561
- Ram dốc: không vùng, không gộp vùng kề · 28/11 "ghi nhớ luôn" · C `RamDoc` · CT 193
- Giếng thang máy: không vùng · 16/11 · C `TachOX`, `OXNho` · CT 50

## 10. Ô dấu X, thông tầng
- Ô X ở tầng k chỉ có vùng khi tầng k+1 ngay trên đó CÓ SÀN; không quét tầng trên thì không vùng · 07/12 · C `PhanTangX` (phải quét nhiều tầng) · PV 283
- Sân, sân thượng hở trời dưới dấu X của tầng trên: không vùng khi quét kèm tầng trên (`"hop_tren"` hoặc hai khung trong `hop`); phòng có tên có mái riêng thì giữ (`mai_rieng`) · 23/12 · CÓ `ChieuThongTang` (`NhanVung.cs`) · PV 283
- Ô X không có thang: không vùng, không đầu báo, cả khi chỉ quét một tầng và ô to cỡ sảnh, và ở tầng cao nhất khi quét nhiều tầng (cả ô nhỏ cỡ giếng) · 02/12 (L5a), 23/12 "Không rải" · CÓ `Rai.cs` (in `bo_o_x_lon=`), `PhanTangX` · PV 283, 351
- Ô X có thang bên trong, ở tầng cao nhất: MỘT vùng trọn ô, mọi cỡ ô, không khoét thang, kể cả chỉ quét một tầng; thang chiếm từ 1/2 diện tích ô là buồng thang: KHÔNG vùng (luật 05/12) · 02/12 (L5b), 14/12 "rải vùng tại vị trí dấu X cao nhất" · CÓ 24/12 `ThangTrongOX` (≥ 4 nét bậc có trung điểm trong ô, các vế phủ dưới 90 % bề ngang ô và dưới 1/2 diện tích ô; nét cách mép ô ≤ 0,05 m là cạnh ô, không phải bậc), in `o_x_co_thang=`; ô đã gộp vào khu 8d thì không thêm vùng nữa; K `GopKhuX8d` · PV 59, 351
- Sảnh thông tầng có thang, nghĩ theo TRẦN: tầng cao nhất của khoang (trên là trần / mái) MỘT vùng trọn khoang = ô X + vế thang sát mép ngoài ô + chiếu nghỉ, không khoét thang; phía trên còn tầng có sàn mà thang đi tiếp lên thì tầng dưới trừ phần thang, tầng có sàn đó thì đủ; lối đi sau thang vẫn là vùng, dải hẹp dưới 1 m thì ghi vào `vung_bo`; có cửa giữa ô X và thang là buồng thang riêng, không nối · 24/12 "đáng ra bao hết vùng chứ. Tại vì trên nó là 1 cái trần rồi" · CÓ 24/12 `KhoangOX` (`NhanVung.cs`), in `khoang_thong_tang=`, cả ba cách, quét một hay nhiều tầng (Hoàng Anh 2, Karaoke 123 tầng 2: 73,71 m²); K `GopKhuX8d` · CT mục SẢNH THÔNG TẦNG CÓ THANG
- Phần phòng nằm ngay dưới ô X của tầng trên: không vùng · 30/11 · CÓ `ChieuThongTang`; quét riêng một tầng thì `TangTren.cs` tự đọc tầng trên (24/12) · CT 123
- Ô X tách khỏi phòng kề ở vách kính, lan can hoặc mép ô · 07/12 · C, K `LanCan` · PV 283
- Dải 2 nét không cửa bị nét X cắt ngang trong lỗ sàn là gờ, mép sàn tầng dưới: cả ô X không vùng; dải có cửa là vách thật · 24/12, rút từ nhà phố (ô X 17 m²) · K `MatQuaX`

## 11. Hở trời, ngoài nhà
- Dưới dấu X của tầng trên hoặc của mái là HỞ TRỜI: không vùng, không quyết bằng chữ "SÂN THƯỢNG" · 22/12 "thấy dấu X tại vị trí đó là không có mái che hay sàn tức là hở trời" · CÓ 24/12 `TangTren.cs`, khi bản vẽ có mặt bằng tầng trên cùng loại tên · CT 59
- Phòng có tường và cửa riêng nằm dưới dấu X đó vẫn là vùng · 22/12 · CÓ (`mai_rieng=`) khi phòng có tên, nằm trọn dưới dấu X và dấu X còn trùm thêm mặt khác từ 1 m²; nằm một phần thì phần dưới dấu X bị khoét, dấu X trùm đúng một phòng thì phòng đó mất vùng · CT 59
- Ban công, lô gia, hiên mặt tiền, lối đi quanh nhà không tường bao: không vùng · 02/12 (L7) "ngoài nhà", 05/12 · hiên trước bậc tam cấp, mái che áp tường, ban công, lô gia: CÓ 24/12 `BoNgoaiNha`, `LaLoGia` (`SanTamCap.cs`, in `bo_ngoai_nha=`; nghi thì `can_soat` "nghi là ban công, lô gia"); ô có chữ BẮT ĐẦU bằng BAN CÔNG, LÔ GIA, LOGIA, LOGGIA: CÓ 24/12 `LaTenBanCong` (`NhanVung.cs`, in `bo_ban_cong=`), cùng luật phòng giặt (mục 12: chung vùng với chữ tên khác hoặc > 150 m² thì giữ, ghi `can_soat`); chữ bắt đầu bằng LAN CAN, VÁCH (VÁCH KÍNH) là ghi chú, không phải tên phòng khác, ô bị bỏ mà có chữ VÁCH thì ghi thêm `can_soat`; CỬA / LAN CAN / TRẦN BAN CÔNG, PHÒNG NGỦ + BAN CÔNG, BAN CÔNG AN / ĐOÀN / TÁC / NGHỆ không phải; chưa có: bản vẽ không hatch tường mà ô không có chữ, lối đi quanh nhà · PV 267, 367, 374
- Hành lang có tường, cửa sổ hoặc vách kính ngăn với sân trong là hành lang trong nhà: có vùng · 24/12, suy từ nghĩa "hành lang bên" 23/11, 30/11 · CÓ `GiapMo` khi cạnh đó có vẽ cửa sổ, vách kính; tường đặc không cửa sổ chưa phân biệt được với lan can xây nên hành lang vẫn bị bỏ · CT 274
- Sân trong bao bởi hành lang bên: không vùng (mọi hệ) · 30/11 "tôi duyệt là bỏ và không rải" · C `SanTrong` · CT 248
- Phòng kín không có cửa: không vùng · 05/12 "phòng không sử dụng" · mã chưa kiểm · PV 24, 268

## 12. WC và khu bỏ
- WC không vùng, không đầu báo, không đầu phun; phòng chủ đi vòng mặt ngoài tường WC · 26/11, 30/11 "WC không vùng, không đầu báo hoặc đầu phun" · C, K · PV 430, 484
- Lối vào phòng nằm cạnh WC là phần của phòng, không phải khu rửa tay: mọi ô mở không cửa đều sang đúng một phòng lớn hơn, và không kể cửa buồng WC (nhiều nhất một buồng) thì còn đúng một cửa, không sang phòng có tên hay kho. Có lavabo, hoặc có cửa của hai buồng WC, là khu rửa tay: không vùng; buồng thang, ô mang thẻ SÂN, GIẾNG TRỜI cũng không phải lối vào · 27/12, theo luật cùng phòng 26/12 · K `NhapLoiVao`, `TbTrenKhoi`, in `nhap_loi_vao=`
- Phòng giặt (chữ bắt đầu bằng P.GIẶT, PHÒNG GIẶT, GIẶT, LAUNDRY) KHÔNG vùng, không đầu báo, đầu phun, như WC · 24/12 "phòng giặt không lấy vùng nha" (đổi lại ngay sau câu "Giữ vùng" cùng ngày) · thay quyết định 28/11, 02/12 "P.giặt là vùng riêng" · CÓ `LaPhongGiat` (`NhanVung.cs`), in `bo_phong_giat=`; chung vùng với chữ tên khác bất kỳ (kể cả BẾP, GARA, SẢNH, HÀNH LANG không có chữ PHÒNG) hoặc > 150 m² thì giữ và ghi `can_soat`. GIẬT (giật cấp, giật cốt) không phải GIẶT, chữ không dấu thì GIAT đi liền CAP, COT, XUONG, LEN, TRAN, BAC là giật. Chữ BẮT ĐẦU như ghi chú (chữ số; COS, CỐT, FFL, CAO ĐỘ, CAO TRẦN; LÁT, ỐP, GẠCH, TRẦN, CHỐNG THẤM; DT, DIỆN TÍCH; SÀN kèm số hoặc vật liệu; CỬA trừ CỬA HÀNG; LAN CAN; VÁCH; mã 1–3 chữ cái liền số như DW1a) không tính là tên: vẫn không vùng. MÁY GIẶT, MÁY SẤY là nhãn máy; K.GIẶT, KHU GIẶT, KHO GIẶT vẫn có vùng (bản duyệt có đầu báo) · PV 559
- Nhận WC bằng chữ (WC, VỆ SINH, TOILET, VS) hoặc hình thiết bị (bồn cầu, tiểu nam, lavabo), mọi cỡ · 30/11 "phải phán đoán NGAY và LUÔN là WC" · C `ThietBiWc`, `GomKhu` · PV 462
- Ô nhỏ có tường + cửa, không chữ, không thiết bị: vẫn khoanh; ô > 5 m² là kho · 26/11, 30/11 · C · PV 429 (mục (5))
- Bếp (chậu rửa, tủ bếp, chữ BẾP) không phải WC · 02/12 (L4) · C `ChuBep` · PV 348
- Chữ WC / KHO tính theo tâm chữ và phòng chứa nó, không theo điểm chèn; bàn có nửa vòng tròn không phải lavabo · 22/12 (lỗi máy ở Hoàng Gia T3) · K, C `HopChu`, `TenHop` · `12_KET_QUA/KHOI_CUNG_12_12/moc_D4/T3_thieu_vung.md` ; PV 228
- Chữ MÁI CHE, SÂN, HIỆN HỮU, KHÔNG CÓ CÔNG NĂNG, phòng bơm đứng riêng: không vùng · 19/11 · C `GomChuKhu`, `LoaiKhuTen` · CT 189

## 13. Chữ tên phòng
- "PHÒNG ...", "P." + mã hoặc chữ là tên phòng; mặt kín nhỏ nhất chứa tên là phòng dù hẹp · 28/11 · C (`phong_ten=`) · PV 522
- Chữ tên một mình cũng là ranh với hành lang và với phòng tên khác · 02/12 (L8d) "có. tại vì liên quan rải thiết bị báo cháy và chữa cháy" · CHƯA rõ trong khối cứng, xem "Chưa rõ" 2 · PV 398
- Nhãn nhiều dòng: xét dòng đầu; tâm lấy theo chữ thật, không theo khung MText · 16/12 · K, C `GomChuKhu` · PV 111

## 14. Nhập dải, mảnh vụn
- Dải bề dày tường trong ô mở KHÔNG cửa: nhập vùng lớn hơn; có cửa hoặc khác tên thì không thuộc vùng nào · 12/12 · K `NhapDaiMo` · PV 22
- Bóng đầu tường, lan can mỏng giữa hai vùng: về hành lang; hai bên đều hành lang thì về vùng nhỏ hơn · 14/12 "Hoàng Anh 2 thì về hành lang" · K `Dai8a` · PV 51
- Mảnh < 2,5 m² không tên do khép sinh ra: nhập phòng kề lớn nhất · 10/12 · K · PV 24
- Dải hẹp mở thẳng sang phòng, không cửa, hai bên dài đều trong nhà: nhập vào phòng đó; buồng thang không nhận dải · 24/12, theo L3 · K `DaiHep` (`KhoiCung.cs`, in `gop_dai_hep=`)
- Gian phụ (rác, kho, kỹ thuật) không chữ, hẹp, có cửa CÓ CÁNH mở thẳng ra hành lang: vùng riêng khi đạt hai ngưỡng của dòng dưới; gian trong vào bằng cửa có cánh từ chính gian đó cũng vậy, chưa đạt ngưỡng thì `can_soat` "gian nhỏ sau gian phụ chưa có vùng"; vùng gian phụ nào cũng kèm dấu `can_soat` "gian phụ hẹp cạnh hành lang: là ban công thì xoá vùng" (chỉ khi cuối lượt vùng còn); ban công, lô gia (cửa từ phòng, hoặc phía ngoài nhà ≥ 0,9 là lan can; lan can hai nét từ 80 mm trên bản vẽ tường không hatch thì không tách được, chỉ có dấu soát), WC, sát thang / giếng, có bậc bên trong hoặc trên biên, buồng đệm (cửa có cánh hoặc ô mở sang mặt có bậc không phải hành lang), nét chéo dấu X, chữ gen / hộp kỹ thuật / trục kỹ thuật (TRỤC KT) thì không. Hành lang: chữ HÀNH LANG, hoặc hình hành lang không có tên phòng (thẻ cửa, cốt, ghi chú không tính) còn cửa có cánh sang từ 3 mặt khác · 26/12, theo luật 26/11, 30/11 "ô nhỏ có tường + cửa: vẫn khoanh", bản duyệt nhà ở xã hội có đầu báo · K `DaiHep` (c), `QuaCuaCanh`, `LaHanhLangNhieuCua`, `GiapLanCan` (in chung `loi_di_hep=`)
- Lối đi hẹp ≥ 3 m², chỗ hẹp nhất ≥ 0,9 m, kẹp giữa hai vùng, có cửa hoặc ô mở: vùng riêng; chỉ có cửa lùa hoặc cửa sổ thì ghi thêm `can_soat`; lô gia, dải có nét chéo dấu X, dải có chữ giếng trời, thông tầng, hộp kỹ thuật, gen thì không · 24/12, bản duyệt nhà phố có đầu báo; hai ngưỡng do máy đề xuất · K `DaiHep` (in `loi_di_hep=`; mặt hẹp bị bỏ in ở `bo_mat_hep=`)
- Không vùng nào chồng vùng nào; mảnh chỉ nhập MỘT phòng · 12/12 · K · PV 37

## 15. Diện tích (`PCCC_DIENTICH`, không phải vùng rải)
- Theo gian (tường, vách, cửa); KHÔNG chia ở bậc, chữ tên, góc gấp, vách lửng · 30/11, 02/12 "Mặc định gộp đi" · CÓ `VungTaiDiem` · PV 601

## 16. Quy trình với người dùng
- Hai bước: vẽ vùng, DỪNG chờ duyệt, rồi mới rải (mọi hệ) · 30/11 "rải xong vùng chờ tôi xác nhận" · CÓ (`rai_phong` tự chặn) · PV 407
- Vùng là polyline kín trên MỘT layer `PCCC_VUNG`; người dùng chốt vị trí xong thì xoá vùng · 19/11 · CÓ · PV 407
- Sửa đầu báo đã rải: xoá theo handle, không xoá theo hộp · 19/11 · quy trình · PV 407
- Tự động khoảng 90 %, người soát ít; không bấm tay từng phòng · 18/12 · quy trình

## 17. Chọn cách nhận vùng theo từng bản vẽ (PV 240)
- Không cách nào đúng cho mọi bản vẽ: plugin dựng CẢ HAI cách (khối cứng, cách cũ) rồi giữ một · 23/12, thứ tự do phiên điều phối đặt, người dùng chưa duyệt từng số · CÓ `RaiTuChon`, `ChonKhoi` (`Rai.cs`)
- Chỗ một cách đã nhận là ban công (có chữ) hoặc buồng thang (theo hình bậc phủ từ nửa buồng hoặc hai vế; theo chữ THANG BỘ khi không thấy nét bậc rời; thang hở có nét bậc rời thì chỉ trừ phần bậc), giếng thang máy, sảnh thang máy sau vách kính (sảnh mở thẳng ra hành lang thì không: thuộc hành lang), khoang thang dưới thông tầng (luật 8(i); trong khoang có chữ tên phòng, kể cả BẾP, tên tắt ĂN, PK, PN, PB, PN1, tên có số thứ tự kèm dấu ngăn "2. BẾP", thì là phòng thật, không trừ; số trơ, số không có dấu ngăn "21 CỔ BẬC", mã cửa, cao độ, LÊN, XUỐNG, UP, DN, số bậc, CẦU THANG, THÔNG TẦNG, HÀNH LANG không phải tên) và bỏ: phần cách kia phủ lên đó không tính là phủ thêm m² (trừ khi chỗ đó chiếm từ nửa vùng trở lên: có khi là phòng thật bị nhận nhầm), không tính là mảng bị bỏ trống; cả phòng để trống thì vẫn tính; khu thang, sảnh thang máy cách thua bỏ mà cách thắng phủ từ 60 % thì `can_soat` có một dòng "coi là thang máy, buồng thang nên bỏ, … có vùng phủ lên" · 26/12, rút từ luật "ban công, buồng thang không vùng" · CÓ `boDung` (`LaChoBoDung`), `nuot` trong `RaiTuChon`, `LaTenKhoang` (`Rai.cs`, `NhanVung.cs`; dòng `cach_vung` in số m² đã trừ)
- Thứ tự: cách có vùng; không xé vụn; ít tên phòng ngoài vùng; phủ thêm trên 10 % sàn; cùng số vùng, cùng số ranh bị gộp mất và không cách nào để trống hẳn một phòng thì khối cứng; còn lại so điểm = số vùng + 2 × (phòng để trống + mảng ≥ 2 m² của phòng khác bị bỏ trống + ranh sảnh – hành lang bị gộp mất), ít hơn thắng, bằng điểm thì ít vùng hơn, vẫn bằng thì cách cũ (ban công để trống là đúng, không tính). Vùng khối cứng tựa mặt kính đã là ranh mà gộp từ hai vùng của cách cũ, mỗi vùng có tên phòng riêng, thì mỗi ranh mất cũng tính 2 điểm, và trừ vào số vùng của cách cũ khi xét xé vụn (26/12, ba cửa hàng ngăn bằng vách kính máy chưa nhận); chỉ tính khi giữa hai vùng có vách mỏng vẽ ra: quá nửa chiều dài chỗ khối cứng để trống có hai nét song song cách nhau 2–80 mm (khúc trong ô cửa có cánh cũng tính là có vách), và không có khúc trống liền nào từ 1,2 m trở lên; vách lửng chừa lỗ (kể cả vách kính), bậc, một nét, chữ tên thì không chia (luật 30/11 ở mục 15) · 24/12, số do phiên điều phối đặt · CÓ `ChonKhoi`, `MangBoTrong`, `RanhSanhMat`, `gopKinh`, `NganMong` (`Rai.cs`)
- Quét nhiều tầng một lượt (nên mỗi tầng một khung; một khung lớn chỉ tách tầng khi máy nhận ra từ hai cụm phòng mang tên tầng khác nhau) thì chọn cách riêng cho từng tầng, ra như quét riêng từng tầng; máy in `cach_tang` khi có tầng lấy cách khác với cách chấm cho cả lượt; cách chính = cách phủ nhiều m² hơn trong các tầng nó thắng; vùng thò ra ngoài khung theo cách của tầng đó · 24/12, người dùng: quét một tầng hay nhiều tầng phải ra như nhau · CÓ `RaiTuChon`, `HopTang` (`Rai.cs`)
- Chọn xong thì ghép từng cụm phòng theo cách kia khi chữ `S = … m²`, số m² ghi kèm tên phòng ("P. Hội đồng" / "139m2 - 93 Người") hoặc tên phòng cho thấy cách kia đúng hơn, hoặc khi cách cũ thắng mà vùng của nó mới là một phần của cùng căn phòng (lối vào, ngách trước cửa phòng ngủ mở thẳng vào phòng, không cửa, không tường, không có chữ WC, gen, hộp kỹ thuật, ban công, giặt, không có thiết bị vệ sinh trừ lavabo); số m² kèm tên phòng chỉ để chọn cách, không gỡ dòng soát; phần vùng mới phủ thêm là thang hở, WC, ban công, phòng giặt, hoặc chỉ vào được qua cửa mà không mang tên phòng, thì không đổi, ghi `can_soat` (nhãn m² khi đó là của cả phòng lẫn khu không vùng); không gộp mảnh có tên riêng (HỌP, BẾP, SERVER) hay sau cửa, kể cả cửa lùa; gộp nhiều mảnh theo số m² kèm tên thì có dòng soát; máy in `ghep_cum` · 23/12, thêm 26/12, số đo thật, người dùng chưa duyệt từng số · CÓ `GhepCum`, `ThemKhongVung`, `PhanCungPhong`, `ChuDienTich` (`Rai.cs`)
- Soát trước ở hai danh sách máy in: `can_soat` (vùng lệch chữ `S = … m²`, chỗ hai cách khác nhau, phòng bị bỏ trống một phần), `ten_khong_vung` (tên phòng chưa có vùng); mỗi chỗ có vòng tròn đánh số trên bản vẽ, layer `PCCC_SOAT` không in · 24/12 · CÓ `SoChuS`, `VeDauSoat`
- Lấy khối cứng mà có vùng không chữ tên nào, không cửa trên biên, cách cũ cũng không có vùng ở đó (khoảng lõm ngoài nhà giữa hai phòng, ô sân): giữ vùng, `can_soat` "không tên, không cửa: ngoài nhà thì xoá" · 27/12 · CÓ `gop` trong `RaiTuChon` (`Rai.cs`)
- Vùng có chỗ phải soát vẽ màu 30; phòng máy bỏ có ranh + lý do trên layer `PCCC_VUNG_BO` không in, rải xong tự xoá · 24/12 · CÓ `GhiBo`, `VeVungBo` (`LoaiTru.cs`)
- Phòng thiếu vùng: chạy lại `PCCC_RAI`, từ khoá `Them`, bấm vào phòng; vùng đã có giữ nguyên · 24/12 · CÓ `Rai.cs`
- Đổi tay: `"cach":"khoi"` / `"cu"` trong spec, từ khoá `Doicach` của `PCCC_RAI`, cài đặt `cach_vung`
- Nợ: khung lớn, khối cứng quá 30 giây thì lấy cách cũ, khối cứng xong mà cách cũ hết giờ gói thì lấy khối cứng: chưa so được hai cách, `can_soat` có một dòng đầu và một dấu ở góc mặt bằng "chưa so được hai cách, quét từng tầng" (26/12, `ChuaSo`), không chỉ ra được chỗ nào khác nhau; nhà phố quét riêng tầng 1 có thể lấy khối cứng, sót dải trước cửa hai cánh; Hoàng Anh 2 quét bằng MỘT khung lớn ra 836,89 m² (hai khung 935,89): tầng 1 thiếu khoảng 99 m² hành lang và sảnh, không in `cach_tang`, nên quét hai khung; một khung có hai khối cùng số tầng thì hai khối chung một cách, gặp thì mỗi khối một khung

## Chưa rõ (hai lời trái nhau hoặc chưa có lời; KHÔNG tự chọn khi viết mã)
1. Hành lang VÒNG quanh khối phòng giữa (Hoàng Yến, karaoke HA1): đáp án đã duyệt cắt thành nhiều vùng (14/12), lời 22/12 nói hành lang là một vùng. Tạm giữ đáp án đã duyệt.
2. Bậc 3 nét và chữ tên phòng (L8a, L8d, 02/12) giữa hai đoạn hành lang nối nhau: còn là ranh sau lời 22/12 "một vùng" không. Tạm hiểu: còn, vì 22/12 chỉ nói hành lang nối hành lang.
3. Hành lang bẻ góc rồi mở ra sảnh, đoạn cuối ngắn hơn 3 lần bề rộng: đo cả lối đi hay chỉ đoạn cuối.
4. (Đã rõ 23/12: ô X không thang thì "Không rải". Karaoke 123 T2 61,78 m²: hai vế thang sát ngoài mép ô X, đầu bậc cách mép 60 mm, tính là ô có thang (≤ 80 mm), giữ một vùng; tối 24/12: vùng trọn khoang 73,71.)
5. Sảnh lớn có kho ở giữa (vùng có lỗ): chưa có luật, hiện máy bỏ mất vùng · PV 28.
6. Dải ô mở giữa phòng và buồng thang; dải ≤ 1 m giữa ô X và tường: thuộc vùng nào.
7. (Hết: P.giặt không còn vùng từ 24/12.)
8. Hai nét mỏng ở biên khu X cạnh phòng có tên. (Vùng 5,30 m² ở nhà phố: đã rõ 24/12, là lô gia, không vùng.)
9. Buồng kín có chữ THANG BỘ nằm trong ô X lớn, thang sát mép ô: 16/11 nói buồng thang không đầu báo, 24/12 nói sảnh có trần thì bao hết. Tạm giữ: ô X có chữ đó thì không dựng khoang (như trước 24/12).

## Đã bỏ (đừng làm theo khi gặp trong file cũ)
| Luật cũ | Ngày | Thay bằng |
|---|---|---|
| Hành lang tách vùng theo đoạn thẳng, góc gấp ngay ở bước vẽ vùng | 27/11, 02/12 (L8b), 14/12 | 22/12 ~22:00: một vùng, chỉ cắt lúc rải |
| Hộp PCCC bọc cột được coi là góc chữ L có ngoại lệ (`HopBocCot`) | 22/12 chiều | 22/12 ~21:25: hộp PCCC là tường |
| Hai góc chữ L lệch nhau quá một bề dày tường là hai vùng (câu 3) | 22/12 tối | 22/12 ~22:00: lệch quá 0,35 m là một vùng; chỉ `n2` còn hai vùng |
| Ô mở chỉ khép khi có bằng chứng cửa, khe ≤ 3 m | 14/11, 07/12 | 12/12: khép hết |
| Ô X tầng cao nhất luôn là vùng riêng | 23/11, 25/11, 28/11 | 02/12 (L5), 07/12 |
| Quét một tầng thì coi như tầng cao nhất có X, vẫn vẽ vùng | 05/12 | 07/12 (6): không vùng |
| Quét một tầng, ô dấu X lớn (sảnh thông tầng) là vùng rải riêng | 23/11 | 23/12 "Không rải": chỉ ô có thang mới có vùng |
| P.giặt là vùng rải riêng | 28/11, 02/12 (L8a, L8d) | 24/12: phòng giặt không vùng |
| Thang nằm trong ô X: vùng khấc theo mép thang | 23/11 | 02/12 (L5b), có mã 24/12: ôm cả thang |
| Ô X có thang sát NGOÀI mép ô (Karaoke 123 tầng 2, 61,78 m²): vùng đi theo mép bậc | 23/11 | 24/12: tầng cao nhất một vùng trọn khoang (73,71 m²); chỉ còn trừ thang khi tầng trên có sàn mà thang đi tiếp lên |
| Vùng dừng ở nét đầu của lan can | 23/11 | 27/11: chạm tới sảnh |
| Cột lồi quá 150 mm thì khấc | 27/11 | 28/11: không khấc |
| Ô trong phòng ≤ 5 m² không chữ là WC | 26/11 | 30/11: phải có chữ hoặc thiết bị |
| Ô trong phòng > 8 m² mới là kho | 26/11 sáng | 26/11 chiều: > 5 m² |
| Sảnh trước thang bộ là vùng riêng | 28/11 (4) | 02/12 (L6): không vùng |
| Khoét thang trong mọi phòng | 20/11 (L7) | 02/12 (L5b), 15/12: trừ thang trong ô X và phòng dưới thang có mặt cắt |
| Nét khuất ở đầu thang chứng minh phía trên trống | 16/12 (Claude đề xuất) | 22/12: chỉ giúp tìm ranh phòng |
| Sân 145,66 m² Hoàng Gia T4 là phòng ngủ | 11/12 | 22/12: sân hở trời, không vùng |
