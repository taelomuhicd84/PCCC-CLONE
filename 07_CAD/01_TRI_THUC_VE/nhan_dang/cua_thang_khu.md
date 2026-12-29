# Nhận dạng cửa, thang, khu không rải

Mã: `CacMat` (khép khe cửa), `GomCua`, `GomKhu`, `HinhBac`, `TachOX`, `GomChuKhu`, `LoaiKhuTen` trong `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`; các bộ lọc "Enter mọi phòng" ở `07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`.

## Cửa (khép ô cửa để phòng kín)
- Khe giữa hai đoạn tường thẳng hàng ≤ `HO_CUA_M` (3 m): luôn khép (chỉ khe gần nhất ở mỗi đầu đoạn).
- Khe 3 m tới `HO_CUA_MAX_M` (12 m): chỉ khép khi có ký hiệu cửa NẰM TRONG khe (hộp cửa phủ ≥ 25 % chiều dài khe), hoặc tường 2 nét hở đúng chỗ đó (khe ≤ 6 m).
  Người dùng 14/11: "cứ có cửa mình khép lại 1 vùng". Khe 11 m có cung nắp bồn cầu chạm một đầu thì không khép (KOCHAM 17/11).
  Một cửa thuộc ô cửa nó phủ gần trọn (sửa vòng 1, soát 01/12 S5, khung 7 T2 căn 17,41): hộp cửa (gồm cả cung cánh với vào phòng 0,9 m) phủ < 80 % khe
  mà có khe khác song song, cách > 0,3 m (ngoài bề dày tường), hộp phủ ≥ 80 % (ô cửa thật trên mặt tường) thì cửa không làm khép khe này: khe 4 m giữa
  hai hộp gen trong căn không còn cắt căn, vùng kéo tới mặt tường hành lang (17,41 → 18,89 m²; cùng kiểu: 7 phòng khung 7 và 6 lớp học khung 6 tới mặt
  tường có cửa, `NhanVung.cs` `cuaCuaKhe`). Ngưỡng 80 % (không phải 50 %): khe chỉ dài hơn hộp cửa chút ít (lớp học khung 6, hộp phủ 50–79 %) vẫn là khe ảo.
  CHƯA hết: căn khung 7 T2 [858398..862598] tiền phòng vẫn hụt dải 0,6 m (tường hành lang vẽ một nét + cột, ô cửa thật không thành khe ứng viên). Hai mặt của cùng một ô cửa trên tường 2 nét (cách ≤ 0,3 m) vẫn chung cửa như cũ.
- Khe chữ T có cửa (cửa giữa đầu tường và tường vuông góc): đầu tường cách hộp cửa ≤ 0,5 m, chiếu tới nét gần nhất trong 12 m, tia cắt hộp cửa thì khép.
  Plugin ĐÃ LÀM 28/11 (TESTVUNGBCHAY lửng, WC sau khu rửa P.M03 bị nuốt): đầu tường 2 nét có NẮP (polyline kín) cũng là đầu tường: điểm đầu chỉ chạm một
  nét nắp vuông góc 50–600 mm, đầu kia của nắp nối mặt tường bên kia đi lùi vào thân (không đi tiếp qua nắp: bậc đổi bề dày tường không phải đầu tường).
  Cầu từ đầu có nắp chỉ tới 3 m (trường học khung 6: nắp bậc tường cho cầu 5,5–8,5 m dọc lớp học). `CacMat` bước 1b `chiNap`, test E40.
- NẮP ĐẦU TƯỜNG không làm "tường thẳng hàng" (người dùng 28/11, lửng trục 4/A–B: nắp tường ngoài trục A và cạnh 0,66 m đầu tường ngang thẳng hàng cách
  2,9 m bị khép, phòng trống chẻ đôi). Plugin ĐÃ LÀM 28/11 (`CacMat` `napDau`): khe ≥ 0,6 m mà CẢ HAI đầu là nắp (đoạn ≤ 1 m, hai đầu nối nét vuông góc đi
  cùng phía, thân dài ≥ 1,5 lần nắp và > 1,2 m) thì không khép. Một đầu là mặt tường / mặt cột vẫn khép (cột 200 x 500 không phải thân tường: trường học
  khung 6 cầu mặt trong hai cột qua dải cửa sổ giữ nguyên). Test E41. Review 28/11: khe có KÝ HIỆU CỬA (hộp cung cánh nới 50 mm) vẫn khép như ô cửa,
  cả hai luật nắp ở gạch này (luật 14/11 "có cửa thì khép"; test E50: E41 + cửa 2 cánh 1,3 m ra 7,8 + 15 m²).
  Cũng không khép khe ≥ 0,6 m có một đầu là nắp, đầu kia nằm GIỮA một mặt tường vuông góc khe (mặt chạy tiếp ≥ 50 mm cả hai phía): khe xuyên lòng phòng
  (TESTVUNGBCHAY tầng 1 P.104: cột trục 3 vẽ trên layer trục, tường hở chỗ cột, nắp tường ngoài thẳng hàng mép hộp tường chồng trong tường hành lang
  cách 2,8 m; `giuaMat`, test E48).
- Khe XUYÊN không gian liền thì KHÔNG khép (Karaoke ABC 21/11, `dauXuyen` trong `CacMat`): tường ngăn hai bên hành lang thẳng hàng (mặt tường cùng
  toạ độ) làm khe ngang hành lang 1,7 m trông như ô cửa, hành lang vỡ 5 vùng; mẫu đã thẩm định rải đều cả hành lang. Khe 0,7 m tới max(3 m, 6 m)
  mà ở CẢ HAI đầu có nét vuông góc chạy liền hai phía (mặt hành lang chạy tiếp qua đầu tường, chữ T) trong 0,6 m trước hoặc sau đầu khe
  (bề dày tường; đầu khe ở mặt trụ lồi) thì bỏ; phía là ô cửa (hộp ký hiệu cửa nới 0,3 m) cũng tính là chạy tiếp (má cửa phòng thẳng hàng tường ngăn).
  Có ký hiệu cửa NẰM TRONG khe thì vẫn khép (cửa ngang hành lang chia vùng). Miệng lối đi, sảnh (góc chữ L), má cửa thường (nắp đầu tường một phía) vẫn khép.
  Trên bản vẽ nhà máy thật bỏ thêm ~900 khe ≤ 6 m: đều là cầu ảo vắt qua WC, mái che, lưới ngoài nhà (đã xem ảnh 21/11).
  Nét chữ T phải chạy ≥ 0,15 m MỖI phía đầu khe (23/11, Quyết Thắng): vạch đầu tường 0,2 m (±0,1 m) ở hai đầu ô cửa 5,6 m tường 1 nét xưởng 2 bị tính
  là chữ T, khe không khép, xưởng 2 không thành mặt, cả cụm phía đông bị `bo_cum` bỏ: 25 vùng / 57 ĐB còn 12 / 20 (lỗi từ 1bd93ea, 21/11).
  Ngưỡng 0,25–0,5 m thì Karaoke 123, trường học vỡ vùng lại (mặt hành lang sau trụ lồi ngắn); 0,15 m giữ nguyên số vùng các khung 3–6.
  Kiểm: `chay_thu.ps1` phép "Ban chep Quyet Thang" (chạy khi máy có `12_KET_QUA/QUYET_THANG/cad/thu_maikeo/qt_maikeo.dwg`).
- Block cửa (hộp ≤ 3,5 m, có cung cánh cửa bên trong) KHÔNG góp nét làm tường, kể cả khi đặt trên layer tường (Karaoke ABC 21/11, người dùng khoanh đỏ):
  khuôn / cánh cửa bên này lối thẳng hàng cánh cửa phòng bên kia thành khe ≤ 3 m bị khép ngang lối, lối 1,5 m mất dải 1 m cuối; cánh cửa mở ra hành lang
  cắt tiền sảnh 1 m khỏi vùng hành lang. Chỉ gom ký hiệu cửa (cờ `TrongCua` trong `ThuNet`). Ô cửa vẫn khép nhờ khe giữa hai má tường.
- Block tên / layer CỬA mà hộp bao rộng CẢ HAI chiều > 3,5 m không phải một cửa (căn hộ 441 21/11: block xref gom mọi cửa của tầng, hộp = cả mặt bằng,
  làm mọi khe 3–12 m thành "có cửa trong khe", phòng vỡ vụn): không lấy hộp; cung cánh cửa bên trong vẫn được gom khi đọc lồng (`GomCua`, test E15).
- Chưa giải (căn hộ 441): cột vẽ bằng KHE HỞ tường (2 nắp đầu tường + hatch) ở hai đầu một phòng hẹp ≤ 3 m: hai nắp thẳng hàng, khe ≤ 3 m luôn khép, chẻ phòng.
  Ngoại lệ "có cửa trong khe" của khe xuyên: hộp cửa chỉ nới 50 mm (0,3 m thì cửa vách ngang cách khe 0,2 m bị tính nhầm).
- Ký hiệu cửa: cung `ARC` hoặc cung `ELLIPSE` gần tròn (tỉ lệ trục ≥ 0,8; block cửa Karaoke `A$Cf159a6b7` vẽ cánh bằng elip tỉ lệ 0,9, 95°), block / layer tên CUA, DOOR.
- CỬA TRƯỢT (người dùng 30/11: "cửa trượt hoặc cửa tại hành lang thì mới phân vùng"): không có cung cánh. Nhận cánh trượt = polyline KÍN chữ nhật mỏng
  (4 cạnh thẳng vuông góc, cạnh ngắn 20–100 mm, cạnh dài 0,4–3 m) trên layer có CUA / DOOR mà không phải cửa sổ (CUA SO, WINDOW): hộp bao là ký hiệu cửa
  như cung cánh (`GomCua`, `CanhTruot` trong `NhanVung.cs`). Hai cánh chồng nhau phủ kín ô nên ô đó là cửa (cầu có cửa, không gộp hai bên). Block tên /
  layer CỬA (kể cả block cửa trượt) đã nhận từ trước theo hộp bao. Chưa nhận: cánh vẽ bằng 2 line rời, hoặc nằm trên layer không có chữ CỬA. Test E66.
- `vung_tu_dong` / bấm điểm: cửa rộng hơn 3 m (cửa cuốn) thì truyền `ho`. Lệnh này không dùng ký hiệu cửa (chỉ `PCCC_RAI` dùng), nên khe xuyên có má cửa vẫn khép.

## Thang, giếng, lỗ thông tầng
- HỘP PCCC (tủ chữa cháy vách tường) là TƯỜNG, người dùng chốt 22/12: tường nối thẳng qua, trong hộp bỏ trống. Lời nguyên văn và cách nhận: `phong_vung.md` mục 9 (g).
- THANG ĐI TỚI TẦNG NÀO (người dùng 22/12 tối, trả lời câu (m); nguyên văn: "Bạn phải xem thang đó đi tới tàng mấy. Ví dụ thang tới tàng 2 là dừng. Trong khi
  đó nhà có 5 tầng, thì chỉ khu thang tầng và 1 là không rải thôi"; tin gõ thiếu một số; Claude đọc là "tầng 2 và 1", người dùng xác nhận "Đúng" cùng tối): khu thang chỉ
  bỏ ở các tầng thang ĐI QUA, từ tầng chân tới tầng đầu trên, kể cả tầng đầu trên dù phía trên là sàn kín. Tầng cao hơn không còn thang ⇒ sàn thường, rải
  như phòng, không trừ gì. Một nét khuất ở đầu thang KHÔNG chứng minh phía trên là khoảng trống, chỉ giúp tìm ranh phòng.
  Bằng chứng: Hoàng Gia thang trục E / 5–6 chỉ đi tầng 1 lên tầng 2: hai tầng đó không đầu báo trong thang; tầng 3 phòng 17,45 m² và sảnh phủ lên đúng chỗ
  đó, đo 1825 / 1825 từ tường trục E. Claude rút thêm từ cùng bản vẽ: khu thang của một tầng là phần thang VẼ ở mặt bằng tầng đó; kho dưới vế (tầng 1) và
  phòng ngủ nằm trên vế đầu (tầng 2) vẫn rải. Giữ: thang nằm trong ô X thông tầng (L5 (b), khối cứng 8 (d)) thì tầng cao nhất có X vẫn một vùng ôm cả ô.
- HỞ TRỜI (người dùng 22/12 tối: "nhìn mặt cắt hay đứng hoặc là mặt bằng tầng trên (thấy dấu X tại vị trí đó là không có mái che hay sàn tức là hở trời)"):
  chỗ nằm dưới dấu X của mặt bằng TẦNG TRÊN (hoặc mặt bằng mái), hoặc mặt cắt / mặt đứng cho thấy phía trên không sàn không mái ⇒ không vùng, không đầu báo.
  Không quyết bằng chữ "SÂN THƯỢNG": Hoàng Gia tầng 5 có hai chỗ cùng chữ đó, trục C–D có mái (mặt bằng mái không X) ⇒ 8 đầu báo; dải B–C và trục 5–7 dưới
  dấu X của mặt bằng mái ⇒ không. Tầng 4 trục 5–7 dưới dấu X của tầng 5 (DWG có, PDF trang 11 không vẽ; mặt đứng 1–7 trang 21 cho thấy không sàn) ⇒ không.
  Dấu X đó trùm cả P. kỹ thuật 21 m² tầng 4: phòng có tường và cửa riêng ⇒ vẫn là vùng (người dùng đặt 1 đầu khói). Lối 1,0 m có lan can bên phải thang
  tầng 5 ⇒ không ("hành lang đó nó hở ngoài trời mà"), dù mép mái phủ qua.
  MÃ 24/12 (`TangTren.cs`; người dùng 24/12: "Về sảnh thông tầng của HA2 bạn hãy xem kĩ skill tôi đã train về sảnh"): quét "mọi phòng" theo khung (một hay nhiều tầng, chưa có `PCCC_VUNG`), máy tự tìm mặt bằng của tầng NGAY TRÊN tầng cao nhất đang quét trong cùng bản vẽ rồi đọc dấu X ở đó
  (chỉ đọc, không vẽ). Tên mặt bằng "MẶT BẰNG … TẦNG n" lấy trong khung quét, không có thì lấy tên ngoài khung gần nhất cùng cột / cùng hàng ≤ 15 m (in `ten_ngoai_khung=`). Tầng trên phải CÙNG LOẠI tên ("MẶT BẰNG BÁO CHÁY"
  đi với "MẶT BẰNG BÁO CHÁY"; khác loại chỉ nhận khi cả bản vẽ có đúng một mặt bằng của tầng trên, mọi tên của tầng đang quét nằm trong khung quét, và một tên là phần rút gọn của tên kia), hai tờ khác nhau cũng được, và ghép đạt: ≥ 3 phòng và ≥ 25 % số phòng trùng, hoặc trục có tên / ≥ 60 % tâm cột trùng cả hai phương. Tầng trên là tầng thấp nhất cùng loại tên nằm phía trên (tầng 1 đi với lửng nếu có), cách tối đa một tầng (đang quét hầm, hoặc tầng trên là mái / tum thì không xét khoảng cách); giữa hai tầng còn mặt bằng khác loại tên (như lửng) nằm gần hơn thì không dùng; tên đang quét ghi gộp "TẦNG 2-5" cũng không dùng.
  Nhiều nhà hay nhiều bản chép trùng tên: chỉ dùng khi mọi mặt bằng cùng loại của tầng đang quét đều có tầng trên riêng, dời gần bằng nhau (sai ≤ 15 %). Hai nhà xếp đối xứng A1 B1 B2 A2 còn có thể lấy nhầm. Không đạt, hoặc chạy quá 25 giây, thì làm như quét một tầng, in `tang_tren=khong dung … lý do`; không đọc được tên tầng của khung đang quét hoặc bản vẽ không có tầng nào cao hơn thì không in dòng `tang_tren=` nào.
  Tắt bằng `"hop_tren": false`. Hoàng Anh 2 tầng 1 quét riêng: 505,3 thành 431,1 m², khớp 59/59 đầu báo duyệt; Hoàng Gia T4 quét riêng hết sân 155,5 m² dưới mái. Chưa đọc: tên nằm trong block lồng, xref, chữ font VNI.
- SẢNH THÔNG TẦNG CÓ THANG, BAO TỚI ĐÂU (người dùng 24/12 tối; nguyên văn: "Sảnh thông tầng của Hoàng Anh 2 chưa bao đúng vùng, hãy kiểm tra lại tôi đã train rồi, đáng ra bao hết vùng chứ. Tại vì trên nó là 1 cái trần rồi.
  Còn nếu tầng 1-2 mà còn có tầng 3 mà có miếng sàn thì mới đục khoét 1 vùng trừ vùng thang tại tầng 2, tầng 3 thì full. tôi đã train rồi mà"). Nghĩ theo TRẦN: ở mỗi tầng, chỗ nào trong khoang (ô X + thang + chiếu nghỉ) có trần hay sàn ngay phía trên thì có vùng.
  (a) Tầng cao nhất của khoang, phía trên là trần / mái: MỘT vùng trọn khoang, ôm cả thang, không khoét (Hoàng Anh 2 tầng 2: 73,71 m²). Quét một tầng hay nhiều tầng một lượt phải ra như nhau.
  (b) Phía trên còn một tầng có sàn che khoang mà thang đi tiếp lên tầng đó: tầng dưới vùng = khoang TRỪ phần thang (trên thang là lỗ), tầng có miếng sàn: vùng đủ, không trừ gì.
  MÃ 24/12 (`KhoangOX`, `NhanVung.cs`; gọi ở `Rai.cs` cạnh `xThang`, chung cho cả `cu`, `khoi`, `tu`; in `khoang_thong_tang=`): khoang = hộp ô X lớn nới ra các vế thang chạy dọc sát mép ngoài ô (từ 4 nét bậc vuông góc cạnh ô, đầu bậc cách cạnh ≤ 80 mm), cả chiếu nghỉ giữa và cạnh các vế.
  Mỗi cạnh ô nới một lần, sâu bằng bề rộng vế, xét lại các cạnh kia (thang chữ L). KHÔNG nới, để như trước, khi: thang chạm mép ô bằng đầu hẹp (Hoàng Gia tầng 5); có tường, hoặc cửa mở qua cạnh ô (vách mỏng ≤ 80 mm), giữa ô và thang (buồng thang riêng) hay tường cắt ngang phần nới; chỗ trống cạnh vế dài quá 2 lần bề rộng vế (lối đi);
  phần nới có tên phòng, lớn hơn ô (thang quanh giếng), hoặc trùm từ 1/2 một vùng có tên khác. (b): `PhanTangX` cho biết dời lên từng tầng trên (quét cùng, `hop_tren`, `TangTren`); tầng ngay trên có hộp thang bộ (từ 6 bậc) nằm trong khoang thì khoang đó khoét thang (in "trừ thang"), hộp thang ở tầng cao nhất còn vẽ thang thì không khoét.
  Vùng khác chỉ bị trừ phần nằm trong khoang, lối đi sau thang còn vùng (mảnh hẹp dưới 1 m: `vung_bo`); khoang cắt theo mặt tường (`CatTheoMat`, dấu X hay vẽ lố); ô của tầng trên chỉ đọc cũng dựng khoang để chiếu xuống tầng dưới; mặt chứa ô đã bỏ vì chữ thang, WC nằm trong ô thì không dựng khoang.
  Hoàng Anh 2 tầng 2 và Karaoke 123 tầng 2: 73,71 ở cả ba cách (trước 70,29 / 69,03 / 61,78 / 55,86). Test W7. Chưa có: quét riêng tầng CÓ SÀN (không quét tầng dưới) thì vẫn khoét thang như L7; thang chỉ nằm TRONG ô X mà tầng trên vẽ thang tiếp: vẫn trọn ô;
  tầng trên có một thang KHÁC đứng trên sàn che khoang: vẫn trừ thang ở tầng dưới; giếng thang máy, hộp kỹ thuật nằm giữa ô X lớn: khoang phủ luôn; đầu phun: không khoét thang ở tầng nào; ép cách cũ: thang chữ U dọc một cạnh ô thì vế ngoài thành vùng riêng.
- THAY 05/12 (thắng dòng 02/12 ngay dưới; `phong_vung.md` mục LUẬT 05/12, mã CHƯA): buồng thang bộ có cửa ⇒ trừ CẢ buồng; thang hở giữa sảnh ⇒
  trừ phần bậc; bậc nhận cả nét đứt và polyline kín bậc. Ô X: có ở MỌI tầng tại vị trí đó ⇒ không vùng; có tầng không X ⇒ tầng cao nhất có X rải vùng
  ôm ô X; quét một tầng ⇒ có vùng + cảnh báo. Ban công (lan can + mặt nhà), lối đi / hành lang thoát nạn quanh nhà không tường bao ⇒ ngoài nhà,
  không vùng (mọi loại trần, không chỉ mái kèo). Phòng kín không cửa ⇒ không vùng.
- THAY 02/12 (người dùng chốt nhà phố): ô X / thang hở (L5) và sảnh trước thang (L6) theo `phong_vung.md` mục VÙNG MẪU NHÀ PHỐ; thắng dòng
  L7 20/11 (khoét thang) và luật "ô X tầng cao nhất là vùng" (25/11, 28/11) dưới đây khi trái.
- Thang bộ (L7, 20/11): block / nét có tên thang (`THANGBO`, `STAIR`...) hoặc HÌNH bậc cách đều (`HinhBac`) -> khoét hộp bao khỏi vùng (nắn sát tường ≤ 0,3 m);
  thang chiếm ≥ 50 % phòng thì bỏ cả phòng (buồng thang). Buồng thang trong sảnh: khoét như lỗ thông tầng.
  [THAY 02/12 khi thang nằm TRONG ô X: L5 (b) `phong_vung.md` mục VÙNG MẪU NHÀ PHỐ — tầng cao nhất có ô X đó: MỘT vùng ôm cả ô X lẫn thang, không
  khoét (lửng nhà phố 9,72); các tầng dưới: không vùng. Thang ngoài ô X giữ dòng này.]
  30/11 (người dùng giao "phòng không vuông vức", nhà thử `12_KET_QUA/NHAN_VUNG_30_11/hinh_phong/`, test E58, E59): (a) THANG 2 VẾ nét rời: hai hộp vế
  song song cách ≤ 0,3 m, cùng chiều dài bậc (bề hộp theo phương kề nhau lệch ≤ 5 cm), chồng ≥ 80 % theo phương kia là MỘT thang: luật 50 % xét trên
  TỔNG hai vế (buồng 3 x 5 m hai vế 4,3 m²: 8,6 / 14,2 → bỏ cả buồng; trước còn vùng 9,9 m²); in thêm `thang_2_ve=N` sau `bo_buong_thang=`.
  SỬA VÒNG 1 01/12 (review mục 8, soát S6; khung 7 tầng 2 buồng 2,7 x 6 m, hai vế 2,7 + 2,4 m² = 31 %, hai chiếu nghỉ 1,5 / 2,1 m còn vùng 11,16 / 10,35):
  thang 2 vế (cặp vế như (a), bỏ điều kiện tổng ≥ 50 %) mà hộp hai vế phủ ≥ 90 % BỀ NGANG phòng (đo vuông góc vế) và phần dọc vế còn lại mỗi đầu ≤ 1 lần bề ngang
  (chiếu nghỉ; 24/12, trước cộng hai đầu ≤ 2 lần) = BUỒNG THANG: bỏ cả phòng, in `buong_2_ve=N` sau `bo_buong_thang=`; vùng có tên phòng, hoặc một đầu dài hơn, thì không áp, chỉ khoét cả hai vế lẫn chiếu nghỉ (phòng có tên: chiếu nghỉ ≤ 0,65 bề ngang; 24/12, test W6). Sảnh rộng có thang 2 vế sát
  một tường (hai vế phủ < 90 % bề ngang) vẫn chỉ khoét vế. Vế xoay (`ThangXoay`) chưa xét. Test E81C, E81D (âm). Khung 7 trước có vùng 11,16 x 2 + 10,35.
  (b) VẾ THANG XIÊN (phòng xoay): hộp vế lấy theo 4 góc thật (phương bậc), khoét và tính diện tích trong hệ trục của vế rồi xoay về; hộp trục toạ độ
  của vế xoay 30° rộng hơn vế (khoét 6,9 m² thay 4 m²).
  [26/12: mép tay vịn, cốn thang vẽ cách bậc đầu 50 mm ghép với bậc kề thành "tường", cắt chiếu nghỉ 4,9 khỏi buồng thành vùng (nhà ở xã hội tầng 2) ⇒ bỏ chiếu nghỉ ở mức mặt sau `bo_buong_thang_bac` (`LaChieuNghi`: không chữ, sát dãy bậc, miệng không cửa từ 0,6 m đều mở sang mặt có bậc không thành vùng, nhiều nhất một phòng mở cửa vào), in `bo_chieu_nghi=` và một dòng `can_soat`. Chiếu nghỉ có cửa của chính buồng thang vẫn bỏ. Không sửa ở mức nét: vách kho gầm thang có thể trùng vị trí bậc.]
- Ô có dấu X (`TachOX`) = giếng thang máy: không rải (`o_x=`). Block thang máy cũng là giếng. (Lỗ thông tầng: xem dòng 23/11 dưới.)
- NGƯỜI DÙNG 23/11 (Karaoke 123 tầng 2, ảnh `12_KET_QUA/HOC_BAO_CHAY/anh/k4t2_nguoidung_23_11.png`; THAY dòng trên cho sảnh / lỗ thông tầng, giếng
  thang máy vẫn không rải): sảnh thông tầng / lỗ thông tầng phải TÁCH THÀNH VÙNG RẢI RIÊNG — đầu báo, đầu phun của khu đó lắp trên ĐỈNH sảnh thông tầng;
  khu tiếp giáp (hành lang giáp sảnh, ô cạnh thang hở) vẫn là vùng riêng, rải trên trần tầng đó. Ranh giới hai vùng: đường kẻ thẳng theo mép sàn / mặt
  tường (đường xanh dương người dùng vẽ ở x ≈ 356515, tim trục giữa dãy phòng giữa và ô thang), KHÔNG gộp hành lang vào vùng thông tầng.
  Ô thang hở: đường bao bám mép bậc thang (đường đỏ người dùng: đi theo mép thang, khấc theo vế thang), khép kín, không kẻ thẳng băng ngang thang.
  [THAY 24/12, mục SẢNH THÔNG TẦNG CÓ THANG: chỉ còn đúng cho (b), tầng trên có sàn mà thang đi tiếp lên; tầng cao nhất của khoang: một vùng trọn khoang, ôm cả thang.]
  Plugin ĐÃ LÀM 23/11 tối (in `thong_tang=N m2=..(dài x rộng)@tâm`): dấu X nhận cả trên layer bỏ (trục: Karaoke vẽ X trên `19- TIM TRUC`) và layer thường
  ở lượt chỉ-tường (`NetBo`, nét xiên). Ô X KHÔNG rải (`o_x=`, `OXKhongRai`) khi cỡ giếng thang máy (mọi cạnh ≤ 4 m và ≤ 12 m²) hoặc dải dài hẹp
  (cạnh dài ≥ 4 lần cạnh ngắn = khe giữa hai khối: Quyết Thắng khe 41,4 x 5 m giữa 2 xưởng, đáp án bỏ) hoặc > 300 m² (trường học khung 6: ô 19 x 32 m,
  mẫu không có thiết bị = sân / khoảng trống); còn lại là sảnh / lỗ thông tầng: rải như vùng thường. Dấu X từ nguồn mới (layer bỏ, layer thường lượt
  chỉ-tường) CHỈ nhận khi là thông tầng (trường học có 40 block "ống thoát nước" vẽ dấu X ~1 m: nhận làm giếng thì bỏ nhầm 5 phòng sát nó). Ô thông tầng không thành mặt kín (Karaoke: cạnh trên là thang hở, góc cửa kính hở) thì dựng mặt từ khung X + nét trong ô (mép thang, lan can),
  lấy mặt lớn nhất (`MatThongTang`): Karaoke T2 61,78 m² khấc theo vế thang (24/12: 73,71, trọn khoang `KhoangOX`). Test E24, W7. shortcut: lỗ thông tầng nhỏ cỡ giếng hay dài hẹp vẫn bỏ (bấm điểm).
- NGƯỜI DÙNG 27/12 "Có rải" (nguyên văn ở `phong_vung.md` 8a (6)): ô X lớn mà phía trên là mái (gian xưởng 425 m²) có vùng, đầu báo lắp dưới mái (mã `ChuaRoMai`, in `o_x_co_mai=`); các gạch dưới đây chỉ còn cho sân, giếng trời, lỗ hở trời, ô chưa biết phía trên là gì.
- NGƯỜI DÙNG 23/12 "Không rải" (nguyên văn câu hỏi ở `phong_vung.md` 8a (6)): THAY gạch 23/11 ngay trên khi chỉ quét MỘT tầng và ô dấu X KHÔNG có thang: không vùng, không
  đầu báo. Ô có thang vẫn một vùng (24/12: thang nằm TRONG ô thì vùng là trọn ô, không khấc theo mép thang; tối 24/12: thang sát ngoài mép ô thì vùng là trọn khoang, mục SẢNH THÔNG TẦNG CÓ THANG): tâm hộp thang nằm trong ô, hoặc từ 4 nét bậc có đầu nằm trong ô hay cách mép ô ≤ 80 mm (Karaoke 123 T2: thang sát ngoài mép ô, cách 60 mm). Quét nhiều tầng: các gạch 25/11, 28/11, 30/11 dưới đây.
- NGƯỜI DÙNG 25/11 (Karaoke 123, quét tầng 1 + tầng 2 một lần; "tại trục (A-B)/4 tầng 1 chưa bao đúng vùng rải"): các tầng trên có dấu X lỗ thông tầng
  mà tầng dưới KHÔNG có dấu X ở đó (tầng dưới là sàn đáy sảnh) thì VÙNG RẢI của tầng dưới ở chỗ đó NHƯ CÁC TẦNG TRÊN: tách riêng đúng đường bao vùng
  ô X tầng trên (đầu báo / đầu phun lắp ở đỉnh sảnh); phần còn lại của phòng tầng dưới là vùng riêng, lắp ở trần tầng đó. Tầng dưới không có tường ngăn
  sảnh với hành lang nên tự dựng phòng ra một mặt chung (Karaoke tầng 1: hành lang B–C + khoảng trái thang + sảnh = 122,22 m²); chỉ nhìn các tầng
  trên mới biết ranh. Chỉ tầng NGAY DƯỚI (tầng trên gần nhất khớp được không có X ở đó thì thôi; tầng dưới cũng có X = giữa sảnh nhiều tầng, không
  chiếu). Phần còn lại nằm dưới lỗ thang tầng trên (≤ 15 m², < 1/2 diện tích có phòng tầng trên phủ) hoặc chứa hộp thang ≥ 1/3 mảnh = vế thang cạnh
  sảnh: bỏ, như tầng trên không có vùng ở lỗ thang.
  Plugin ĐÃ LÀM 25/11 (`ChieuThongTang`, in `mat_bang_tang=1,2` và `chieu_thong_tang=N tang a duoi b m2=cũ->sảnh+còn lại bo_ve_thang=..`):
  tầng nhận theo TÊN MẶT BẰNG "MẶT BẰNG / MB ... TẦNG n" (chữ, MText hoặc thuộc tính block khung tên, vd `NAMECHITIET` DONG2; `GomTenTang`, `SoTang`:
  TẦNG 2-5 = 2, HẦM 1 = -1, TRỆT = 0,9, LỬNG = 1,5, LẦU 1 = 1,9, MÁI / TUM = 1000); cụm phòng (hộp bao cách ≤ 2 m) nhận tên gần nhất ≤ 15 m;
  dời giữa hai tầng = dời được nhiều cặp phòng cùng diện tích + cùng cỡ hộp nhất (≥ 3 phòng, ≥ 25 %); tách phòng bằng Region AutoCAD SAU `LamGon`
  (phòng chưa làm gọn tự chạm qua khe cửa 100 mm kho gầm thang, Region không dựng). Karaoke tầng 1: 122,22 → 61,77 (= ô X tầng 2) + 49,88, bỏ 10,6.
  Người dùng sửa tay 25/11 "hành lang phải bao kẹp sát tường": mảnh sau khi tách KHÔNG làm gọn lại (LamGon gộp bậc 0,2 m mặt tường thang ra cạnh cắt
  sảnh, hành lang lấn vào tường thang 1,7 m: 50,22 m²); nay giữ bậc, 49,88 m² đúng như vùng người dùng sửa. Hành lang chữ L này rải theo mảnh
  (`07_CAD/01_TRI_THUC_VE/ve/bao_chay/rai_dau_bao.md`, gạch 25/11).
  Cũng 25/11: quét nhiều tầng (≥ 2 tên tầng) thì khung trục chỉ áp cho cụm phòng có phòng trong khung (trước: trục nhận ở tầng 1, bỏ hết 16 phòng tầng 2
  `bo_ngoai_truc`). Test E31 + phép kiểm bản chép Karaoke tầng 1 + 2 trong `chay_thu.ps1`.
  shortcut: không có tên mặt bằng ghi số tầng, mặt bằng đặt xoay / lật, hoặc quét từng tầng riêng thì không chiếu: vẽ polyline `PCCC_VUNG` theo ô X tầng trên.
  CÒN: thang tầng 1 Karaoke (nét rời, vế cong) chưa nhận là thang bộ (không `khoet_thang`); mảnh vế thang chỉ bỏ nhờ luật "dưới lỗ tầng trên".
- NGƯỜI DÙNG 28/11 (`07_CAD/04_KIEM_THU/file_cad_test/TESTVUNGBCHAY.dwg`, tầng 1 + tầng lửng; THAY phần "lắp ở đâu" của gạch 23/11 và 25/11 trên):
  plugin TỰ đọc các tầng người dùng quét (tên mặt bằng), "quét tới đâu tính tới đó", không hỏi. Ô X cùng vị trí ở các tầng liền nhau = một cột lỗ thông tầng;
  gọi k là tầng CAO NHẤT có X của cột lỗ.
  (a) Trên k còn tầng đã quét KHÔNG có X ở đó, hoặc k là tầng cao nhất đã quét → lỗ DỪNG ở k: ô X tầng k là vùng riêng, rải đầu báo ở đó.
  [THAY 02/12, L5 `phong_vung.md` mục VÙNG MẪU NHÀ PHỐ: ô X KHÔNG thang ⇒ tầng đó không có sàn ⇒ không vùng, kể cả ở k (L5 (a); nhà phố lửng 2,48 /
  19,68 / 9,4); ô X CÓ thang ⇒ ở k một vùng ôm cả ô (L5 (b)). Tầng dưới k vẫn không vùng. Mốc sửa mã soát Karaoke T2 61,78 (gạch 23/11): ô X đó có
  thang trong hộp thì giữ vùng theo L5 (b); không có thì L5 (a) bỏ vùng, trái lời người dùng 23/11 ⇒ hỏi lại trước khi đổi E24, E31. Đã rõ 24/12: trọn khoang 73,71.]
  (b) X lên tới tầng trên cùng của nhà (MÁI / TUM) → thông toàn bộ: không vùng, không đầu báo ở mọi tầng của cột lỗ.
  Các tầng có X thấp hơn k: không vùng. Tầng sàn lỗ (ngay dưới cột lỗ, không có X): chỉ lắp ở tầng k, nên phần nằm dưới ô X được tách khỏi phòng, không vùng
  (NGƯỜI DÙNG CHỐT 30/11: "phòng ngay dưới ô X (tầng trên có X, tầng này không) thì không khoanh vùng"; trước đó là cách hiểu của Claude 28/11).
  Ô X nhỏ (cỡ giếng) mà trong ô ghi "THÔNG TẦNG" cũng là LỖ THÔNG TẦNG, xét như ô lớn khi đã ghép được tầng trên (27/12, chung cư: ô 3,0 x 3,6 m, hồ sơ duyệt đặt một đầu báo;
  "GEN KT THÔNG TẦNG", "GIẾNG TRỜI" không tính; quét một tầng mà không tìm được tầng trên thì vẫn không vùng).
  Ô X nhỏ (cỡ giếng) mà tầng ngay dưới cùng vị trí là phòng có cửa, không có X là LỖ THÔNG TẦNG, không phải giếng / hộp kỹ thuật (TESTVUNGBCHAY lửng
  trục 3–4/A–B: ô X 2,3 x 1,1 m dưới khối WC; tầng 1 ở đó là phòng nhỏ có cửa). Giếng thang máy, hộp kỹ thuật (X ở mọi tầng, block / cabin thang máy) vẫn không rải.
  Ô X không bao giờ gộp với phòng kề (lửng: ô thông tầng có thang trục 6–7/B–C dính vào P.101 qua vách 1 nét).
  Plugin ĐÃ LÀM 28/11: (1) dấu X vẽ NÉT KHUẤT (line / polyline 2 đỉnh kiểu nét đứt gạch đều, mọi layer; nét gạch chấm CENTER / DASHDOT / PHANTOM là
  trục, không gom: review 28/11, test E53 nhà xoay 45°) nhận bằng `OXKhuat` (hai nét xiên dài lệch ≤ 10 %, cắt nhau
  gần trung điểm ≤ 5 %, bốn đầu ở bốn góc hộp; không đòi đầu chạm tường: ô trục 6–7 vẽ lệch 100 mm). Cỡ giếng vào `OXNho` (không rải, KHÔNG làm giếng
  thang máy cho luật sảnh thang: phòng sát hộp kỹ thuật không bị bỏ), lớn vào thông tầng; X nằm trong ram dốc là của ram. In `o_x_net_khuat=`.
  30/11 (nhà thử gieng_X, test E60): dấu X NÉT LIỀN trên layer thường (không phải layer tường, không nét khuất) cỡ giếng nhận là ô X (`OXNho`) CHỈ khi
  bốn đầu X là bốn góc một MẶT KÍN (đỉnh mặt cách đầu X ≤ 50 mm, diện tích mặt lệch hộp X ≤ 5 %) và mặt ≥ 1,5 m²: giếng 1,85 x 1,85 m vách 100
  không vùng (trước thành vùng 3,42 m²). Block ống thoát nước có X ~1 m (trường học khung 6) không có mặt kín riêng cỡ đó: không nhận.
  SỬA VÒNG 1 01/12 (review mục 8, soát S3; khung 7 hai giếng thang máy 6,81 m² có vùng): X vẽ trong CABIN thang máy (LINE layer trục "1.VTH-TRUC",
  cabin 1,6 x 2,2 m nét layer thường, cả cụm là block lồng trên layer tường) không trùng mặt giếng 2,2 x 3,1 m. Thêm: mặt kín NHỎ NHẤT chứa tâm X có
  hộp ≤ 4 x 4 m và ≤ 12 m² (cỡ giếng), X phủ ≥ 40 % mặt đó (cabin chiếm phần lớn giếng), KHÔNG có ký hiệu cửa (cung cánh, block cửa; hộp chồng mặt
  ≥ 20 %) ⇒ CẢ MẶT là ô X (`OXNho`: không vùng, không làm "giếng thang máy" cho luật sảnh thang). Phòng nhỏ có cửa với bàn / hatch vẽ chéo giữ vùng
  (E81B); phòng kín KHÔNG cửa mà X phủ gần nửa là hộp, không vùng (E81B2). Test E81A. Thang máy vẽ cửa tầng bằng block cửa có cung cánh: chưa nhận (bấm điểm).
  X vẽ LỆCH (lửng trục 6–7/A–B: nét 6 m và 4,8 m cắt nhau ở 40 % / 58 %, một đầu giữa cạnh) nhận theo MẶT (`OXMat`): mặt kín nhỏ nhất ≥ 1 m² chứa
  giao điểm, bốn đầu nét cách viền ≤ 0,3 m, mỗi nét ≥ 1/2 đường chéo hộp mặt; ô = chính mặt đó (lửng: thông tầng 21,8 m², test E47). X vẽ trùng
  trên hai xref chỉ nhận một lần.
  (2) `KhoetOX` sau `LamGon`: hộp ô X (và hộp ram) khoét khỏi phòng kề khi phần chung ≥ 0,2 m² và ≥ 1/4 ô (`tach_o_x=` cũ->mới): P.101 16,02 → 9,02,
  hộp kỹ thuật trục 4 khoét khỏi phòng trống. Phòng rộng hơn 1,3 lần ô mà có điểm trong nằm trong ô không bị `MatKhongRai` bỏ cả phòng. Test E42.
  Review 28/11 (CHẶN): mảnh còn lại ≥ 1 m² bị `PhongThat` bỏ vì đuôi hẹp dọc mép ô (TESTVUNGBCHAY tầng 1 trục 7–8: ô 4,5 x 3,2 m cách tường 0,39 m) thì
  trừ dải khe ≤ 1 m (= bề rộng tối thiểu của `PhongThat`; review lần 2: 0,5 m còn mất mảnh khi đuôi 0,55 m) giữa mép ô và cạnh phòng song song (`DaiKhe`)
  rồi xét lại: quét 1 tầng dải 1,5 x 4,4 m trước cửa 2 cánh là vùng 6,66 m² + ô 14,31. Test E49, E49b. Dải khe 0,39 x 3,2 m giữa ô và tường không thuộc
  vùng nào (gộp vào ô hay bỏ: chờ người dùng). Quét 2 tầng: dải nằm ~5 m² dưới ô X thông tầng lửng 13 m² @80251,60497 nên theo luật "phần dưới ô X
  không vùng" bị bỏ (5,04 dưới ô + 1,62 mảnh vụn `PhongThat` bỏ), báo cháy và sprinkler như nhau: NGƯỜI DÙNG CHỐT 30/11 đúng (mảnh 1,62 bỏ luôn).
  (3) Quét nhiều tầng (`PhanTangX`, in `o_x_nhieu_tang= vung lo_nho duoi_lo mai_ram gieng ghep_tang`): cột lỗ theo dời tầng `DoiTang`; k là tầng cao nhất
  có X: tầng dưới k không vùng; k = MÁI / TUM hoặc cột lên tới ram: không vùng (NGƯỜI DÙNG 28/11 chốt "không rải": ô X tầng 1 trục 7–8/A–B
  TESTVUNGBCHAY ngay dưới ram dốc lửng không vùng, không đầu báo; phần phòng ngoài ô X vẫn là vùng riêng); ô lớn ở k: vùng; ô cỡ giếng ở k: X ở mọi tầng = giếng, tầng ngay dưới
  đáy cột là phòng có cửa (mặt kín ≥ 1 m² chứa tâm, có hộp cửa trong / cách ≤ 0,5 m) = lỗ thông tầng nhỏ → vùng (mặt kín quanh tâm ô). Tầng sàn lỗ:
  `ChieuThongTang` tách phần dưới ô và BỎ (thay 25/11), in `chieu_thong_tang=... m2=cũ->còn lại bo_duoi_lo= [bo_vun=]` (bo_vun: mảnh vụn còn lại, không lọt ô vuông 1,5 m, bị
  `PhongThat` bỏ). Review lần 2: tầng của vùng tính theo cụm gồm cả ô X (bỏ ô X không làm mảnh sát ô mất tên tầng), dời giữa tầng lấy của `PhanTangX`
  (tính trên phòng chưa khoét: báo cháy và sprinkler cùng dời). Dải ≤ 0,2 m giữa mép ô và mép phòng dưới
  (tường hai tầng lệch 0,1 m) chỉ trừ thêm khi mảnh còn lại bị `PhongThat` bỏ (`DaiKhe`). `DoiTang`: dời lấy TRUNG VỊ (một cặp lệch 50 mm kéo cả tầng
  5 mm), thiếu 3 cặp phòng khớp thì nhận cặp đưa hộp tầng phủ ≥ 80 % hộp tầng kia mỗi chiều (cũng lấy trung vị; TESTVUNGBCHAY: chỉ P.M02 trùng);
  không cặp nào khớp mà hai hộp bao tầng cùng cỡ (lệch ≤ 0,5 m mỗi chiều) thì dời theo TÂM hộp (cách hiểu của Claude 28/11, chưa có bản vẽ thật kiểm). TESTVUNGBCHAY 2 tầng: ô lửng trục 6–7
  vùng 7 m² (sau khoét thang), ô lửng trục 3–4 vùng 2,48 m², tầng 1 dưới ô trục 6–7: 17,83 → 8,3 (bỏ 9,52). Karaoke 123 T1+T2: 122,22 → 49,88
  (bỏ 61,77 dưới ô X, vế thang 10,6), 30 vùng (trước 31). Tầng 1 dưới ô X lệch trục 6–7/A–B: phòng 10,79 m² bỏ, hành lang 12,54 → 7,64.
  Test E31 (đổi kỳ vọng), E44, bản chép TESTVUNGBCHAY + Karaoke trong `chay_thu.ps1`.
  shortcut: tầng nhận theo tên mặt bằng; không ghép được tầng (một tầng, thiếu tên) thì ô cỡ giếng không vùng, ô lớn rải như vùng thường (như cũ).
  30/11 (nhà phố = TESTVUNGBCHAY dời toạ độ mà ghép hỏng): (a) khép khe `dauXuyen` chỉ xét nét CHẠM đường khe (trước lấy cả nét cùng ô lưới 0,5 m:
  kết quả phụ thuộc toạ độ, P.M02 lửng 21,70 / 21,34 tuỳ chỗ đặt nhà). (b) GHÉP TẦNG THEO KHUNG NHÀ `DoiTangKhung` = DỰ PHÒNG khi `DoiTang` (cặp phòng)
  không ghép được, và kiểm chéo: mỗi phương lấy theo bóng trục CÙNG TÊN ở hai tầng (≥ 2 trục, ≥ 80 % lệch trung vị ≤ 50 mm; bóng gán cho tầng có hộp gần
  nhất ≤ 15 m (27/12, trước là 5 m: chung cư có bóng trục đứng ngoài ranh đất), bóng gần tầng khác cùng lượt quét hơn thì bỏ, vòng có chữ trong hộp phòng hay cách hộp chưa tới 1 m (số phòng, thẻ cửa) chỉ dùng khi bóng ở xa hơn không đủ 2 tên; bóng cùng hàng = trục đứng, cùng cột = trục ngang; `truc.md`) → dãy nhịp trục (≥ 2 nhịp liền khớp ≤ 20 mm, tên khác nhau) → tâm cột (≥ 4 cột,
  ≥ 60 % cột tầng ít hơn trùng ≤ 50 mm) → đoạn tường ≥ 2 m (cặp cùng dài ±5 %, đỉnh phiếu ≥ 30 % tổng chiều dài); sau dời hộp tầng phủ ≥ 80 % hộp tầng
  kia mỗi chiều. Dòng in: `ghep_tang=1/1.5:phong+truc(8x3)` (theo phòng, khung khớp), `1/2:truc(3x2) doi=-30000,0` (chỉ khung), `1/2? khong_truc_cot`;
  hai cách lệch > 100 mm: `ghep_tang_lech=` (vẫn lấy theo phòng). Nhà phố gốc: 22 vùng trùng TESTVUNGBCHAY đã duyệt; tắt `DoiTang` thử thì khung (trục,
  hoặc chỉ tường) cũng ra 22 vùng. Test E56 (tầng 2 không cặp phòng trùng m², hộp hai tầng lệch 3 m).
  CÒN (30/11, chờ người dùng): nhà phố lửng trục 1–2/A–B có dấu X 1,8 x 2,65 m nằm ngoài hộp phòng lửng; tầng 1 dưới đó (không gian có cửa từ P.103)
  không dựng thành mặt phòng nên plugin coi là giếng (không vùng; gán ô X cho tầng gần nhất thử 30/11: vẫn giếng) — theo luật lỗ thông tầng nhỏ lửng
  có thể phải có vùng ~4,8 m².
  [XONG 02/12: mẫu người dùng vẽ tay KHÔNG vùng cả ô X 1,8 x 2,65 m lửng lẫn ô tầng 1 dưới nó (L5 (a), bảng mọi ô T1-B, L-B); plugin đang đúng.]
- Sảnh thang máy (người dùng 16–17/11): phòng ≤ 30 m² sát giếng thang (cách ≤ 0,6 m) không đặt đầu báo (`bo_sanh_thang=`).
  NGƯỜI DÙNG 21/11 (căn hộ 441, mẫu có đầu báo ở sảnh trước thang máy): chỉ bỏ khi sảnh nằm trong BUỒNG ĐỆM (≤ 2 ký hiệu cửa có tâm trong phòng hoặc
  cách biên ≤ 1 m) hoặc trong BUỒNG THANG (phòng chứa tâm hộp thang bộ). Sảnh tiếp tân, thông tầng, hành lang chung nhiều cửa phòng: RẢI theo mẫu (test E16).
  NGƯỜI DÙNG 28/11 (phong_vung.md 28/11 (4)): sảnh trước THANG BỘ ở đầu hành lang là vùng riêng (không bỏ như sảnh thang máy, không coi là WC riêng).
  [THAY 02/12, L6 `phong_vung.md` mục VÙNG MẪU NHÀ PHỐ (người dùng: "có gì đâu"): sảnh / buồng đệm sát hộp thang bộ (≤ 0,6 m) hoặc giếng thang máy,
  ngăn hành lang bằng ô cửa có cánh, không chữ tên, không thiết bị, ≤ 6 m² ⇒ KHÔNG vùng, không gộp hành lang (lửng nhà phố 2,5 m²). Hốc trước thang
  thông hành lang KHÔNG cửa ⇒ gộp hành lang (L3). Mốc sửa mã đổi E46 `sanh_thang_bo`.]
  Người dùng nhắc lại 21/11: "sảnh thang máy thì không, sảnh tiếp tân hoặc sảnh thì có". Chữ trong phòng thắng phép đoán theo hình: có chữ SẢNH (không kèm
  THANG), TIẾP TÂN, LỄ TÂN thì luôn rải (`Sanh` trong `GomKhu`, test E20); chữ "SẢNH THANG MÁY" chứa THANG MÁY nên bỏ theo `bo_khu_khong_bao`.

## Khu không đặt đầu báo
- Lõi thang máy, sảnh thang máy, buồng thang bộ, WC (người dùng 16/11): phòng ≤ 60 m² chứa dấu hiệu (tên block, layer, chữ phòng; block `BON_CAU`...) bị bỏ (`bo_khu_khong_bao=`).
  26/12: mặt chỉ có dấu hiệu thang (không có dấu hiệu WC) mà là hành lang thì giữ, chỉ khoét phần bậc như mặt trên 60 m²: có chữ HÀNH LANG, hoặc trên 30 m² hay thấy nét bậc thang bộ mà có cửa mở vào từ 3 phòng khác nhau.
  Đếm phòng ở bên kia cửa của chính mặt đó (WC có chữ hoặc có thiết bị thì đếm dù nhỏ), không đếm ký hiệu: cửa sổ nhìn ra ngoài nhà, ký hiệu tên cửa, cửa ra ngoài nhà (trừ sân có tường rào kín: máy coi sân là một phòng), cửa hộp kỹ thuật (trừ hộp nông, lưng sát phòng khác), cửa giếng thang máy không thêm phòng nào. Mặt được giữ luôn có dấu soát "hành lang có khu thang". Có chữ SẢNH (không kèm THANG), TIẾP TÂN, LỄ TÂN mà thấy nét bậc (hoặc trên 30 m², không ghi THANG BỘ) thì giữ dù mấy phòng kề (21/11). Không chữ HÀNH LANG, không chữ SẢNH: dưới ba phòng kề, kể cả phòng mang chữ HÀNH LANG, thì bỏ cả buồng, không dấu; đủ ba phòng mà bớt phòng mang chữ HÀNH LANG thì chưa đủ ba: là buồng thang cạnh hành lang, bỏ cả buồng, có dấu soát "khu thang bỏ vì cạnh hành lang"; đủ ba phòng khác thì giữ. Từ 30 m² trở xuống chỉ có dấu hiệu THANG MÁY, không chữ HÀNH LANG: là sảnh thang máy, bỏ dù nhiều cửa; thông ra hành lang qua miệng không cửa, không kính thì nhập vào hành lang (`OMoGiua`, `NoiQuaCau`, chỉ khối cứng). Nhập sau mọi phép lọc: hành lang đã bỏ (hành lang bên có lan can) thì không nhận sảnh; ghép ra mặt có lỗ (cột giữa miệng, hành lang vòng) thì không nhập; sảnh mang chữ khu (HIỆN HỮU, MÁI CHE) thì không nhập; ba trường hợp đó có dấu soát "sảnh thang máy mở ra hành lang: chưa có vùng". Ô không có chữ SẢNH mà ngoài miệng ra hành lang không còn ô mở nào (giếng quên dấu X): không nhập, có dấu soát "ô cạnh thang máy mở ra hành lang: là sảnh thì bấm vùng". Sảnh có thang bộ hở: không nhập, không dấu (nợ).
  Vẫn bỏ khi là buồng thang thật (`LaBuongThang`), là giếng, hoặc không có chữ HÀNH LANG, ghi THANG BỘ mà không thấy nét bậc để khoét.
- Chữ khu (L5, 19/11): "MÁI CHE", "KHÔNG CÓ CÔNG NĂNG", "SÂN", "HIỆN HỮU" (cả khi không gạch chéo), "PHÒNG BƠM" (KHÔNG khớp "PHÒNG BỘ MÔN": bỏ dấu, bỏ cách cũng ra PHONGBOM…, trường học 21/11, test E21): phòng ≤ 100 m², hoặc ≤ 500 m² hình dải
  (rộng TB 2A/P ≤ 6 m, review 21/11) chứa tâm chữ bị bỏ (`bo_khu_ten=`); phòng khác chỉ báo (`chu_khu_trong_phong_lon`): người dùng vẽ `PCCC_VUNG` tách ra.
  MaiKeo: khoang chứa chữ chỉ bỏ khi là khoang đầu / cuối theo phương chia và < 0,9 x diện tích khoang trung vị (`mai_keo bo_khoang_khu_ten=`);
  chữ ở khoang giữa (mái che dọc cạnh dài không tường ngăn) chỉ báo (`mai_keo chu_khu_khoang_giua=`).
- RAM DỐC (người dùng 28/11, "ghi nhớ luôn"): không vùng, không đầu báo, không gộp vào vùng kề. Hình nhận: dải nét xiên ngắn song song xếp thành hàng
  mũi tên (chevron) lặp đều, thường là hatch / block ẩn danh màu xanh trên layer HATCH, kèm nét tâm dọc và dấu X nét khuất. TESTVUNGBCHAY lửng trục 7–8/A–B:
  block `*U126` layer `xref_FRASER_ARC_TL$0$NA_08. HATCH` hộp 76935–81847 x 55145–58345; X trên layer `...04. NET KHUAT`, nét tâm `...03. NET MANH` y 56746.
  Chữ RAM / DỐC trong vùng cũng là ram dốc ("DỐC LÊN", "DỐC 1:8", "DỐC 15%", "DỐC i=15%", "DỐC LÊN i=12%", "RAM DỐC": test E54). Nhãn DỐC có "PHỄU",
  độ dốc < 5 % (số trước "%" hoặc số sau "i="; "i=0,02" không "%" là tỉ số = 2 %) hoặc "i=" không kèm số là dốc thoát nước sàn, không phải ram
  ("DỐC 1%", "DỐC i=2%", "DỐC i=": test E51). Ngưỡng 5 % người dùng chốt 30/11.
  Plugin ĐÃ LÀM 28/11 (`RamDoc`, `KhoetOX`, in `bo_ram_doc=N m2=..`): ≥ 6 chữ V (hai nét xiên cùng dài 0,3–3 m chung đỉnh, đầu kia tự do: không chạm nét
  CÙNG cỡ) cùng hướng mũi, đỉnh thẳng hàng theo hướng mũi, cách đều 0,1–0,6 m → hộp ram; vùng chung ≥ 1/2 với hộp ram: bỏ cả vùng, ít hơn: khoét hộp ram
  (lửng: ram 13,36 m² bỏ, phòng trục 6–7/A–B 22 → 19,68 vì chevron lấn qua trục 7). Chữ: nhãn ≤ 12 ký tự bắt đầu RAM, hoặc DỐC trừ nhãn thoát nước như trên (vùng ≤ 150 m²). Test E43.
  Ram cũng chỉ làm cột lỗ "lên tới ram" ở `PhanTangX` khi rải báo cháy (review 28/11: sprinkler 2 tầng TESTVUNGBCHAY sảnh dưới ram vẫn có vùng).
  27/12 (`RamHatch`, `NetVKhuat`): nhận hai hatch một họ nét soi gương qua cạnh chung (hai mép ngoài trùng tường, lan can hoặc biên hatch tường từ 80 %; mẫu có nhiều định nghĩa cùng góc cùng bước như JIS_LC_20 cũng tính), và chữ V vẽ polyline nét khuất 3–5 đỉnh (đo bước riêng với nét liền, vì ram vẽ hai lần thì trộn vào mất bước đều). Ram theo hatch luôn kèm dấu soát.
  Mỗi dải chữ V là một ram: hai mặt bằng xếp cùng hàng thì ram của hai tầng thẳng hàng nhau, trước 27/12 chỉ nhận dải dài hơn, ram tầng kia thành vùng.
  shortcut: một hatch mẫu chevron không nổ, hai hatch cách nhau một khe chưa nhận; ram dốc chỉ áp cho báo cháy (như các khu không đặt đầu báo khác).
- Phòng bơm PCCC đứng riêng, không thuộc hạng mục nào: KHÔNG lắp báo cháy. Nằm trong hạng mục có báo cháy thì xét theo hạng mục đó.
  Plugin (review 21/11): phòng có chữ PHÒNG BƠM / TRẠM BƠM / NHÀ BƠM thuộc cụm mặt bằng chính (trong nhà, tầng hầm): vẫn rải, chỉ báo (`phong_bom_trong_nha`); nhà bơm tách rời (cụm nhỏ, kể cả sát bể nước) vẫn bỏ.
- Hiên (L6, chỉ `LoaiTran MaiKeo`): dải hẹp rộng TB ≤ 3 m, ≤ 200 m² có ≥ 2 cột không thuộc phòng khác, VÀ mép trong (cạnh sát phòng thật)
  là tường nét đôi (nét song song 0,08–0,45 m phủ ≥ 50 %), mép ngoài không phải tường liền (phủ ≤ 80 %; Quyết Thắng viền mái 2 nét phủ 34–50 %) -> bỏ (`bo_hien=`).
  Bản vẽ tường 1 nét, hành lang có cột trong tường ngoài: chỉ báo (`hien_nghi=`), vẫn rải (review 21/11). Hiên không vẽ cột: người dùng tự vẽ vùng.
- NGƯỜI DÙNG 23/11 (trường học khung 6, bản chép `hoc_bao_chay.dwg`: "hành lang bên làm gì rải đầu báo"): HÀNH LANG BÊN không đặt đầu báo
  (QCVN 10:2025 1.5.11, nguyên văn `01_TRI_THUC/01_CHUNG_THUAT_NGU/qcvn10-2025-chung.md`), với MỌI loại trần, không chỉ `MaiKeo` như L6 Hiên ở trên. Dấu hiệu: dải rộng ≤ 3 m,
  dài ≥ 4 lần rộng; một cạnh dài là tường có cửa phòng, cạnh dài kia là hàng cột + lan can / tường lửng / nét mảnh mở ra SÂN TRONG hoặc ra ngoài nhà
  (bên kia không có phòng). Có chữ "HÀNH LANG", "HÀNH LANG THOÁT NẠN" mà mép ngoài hở thì vẫn bỏ. Phần nở rộng của chính hành lang đó (ô 4,1 m trước
  lối xuống sân) cũng bỏ. Dải 1,65 m ngoài cửa sổ phòng (lan can mép ngoài, lam che nắng ngoài nữa) là hành lang ngoài / lô gia: bỏ.
  Ca gốc: hành lang 2,3 m bao 3 phía sân chào cờ + dải 1,65 m ngoài dãy văn phòng; plugin rải 45 đầu báo ở đó, người dùng bắt bỏ hết. Hành lang
  trong nhà (hai bên đều là phòng) vẫn rải.
  PLUGIN ĐÃ LÀM 23/11 (`Rai.cs` `HanhLangBen`, in `bo_hanh_lang_ben=`, test E28, E29): dải rộng 0,8–3 m theo phương cạnh dài nhất; điểm thử dời ra
  ngoài mép 0,4 m không rơi vào / sát (≤ 0,25 m) phòng nào trên ≥ 60 % một mép dọc, mép kia có phòng ≥ 40 %; không chữ "PHÒNG". Nhận khi mép ngoài
  có lan can (`LanCan` phủ ≥ 50 %), hoặc cùng chuỗi (cùng đường mép ngoài lệch ≤ 0,15 m, hở ≤ 6 m) với dải đã nhận, hoặc chuỗi ≥ 3 dải dài ≥ 12 m
  mà ≥ 2/3 dải không có cửa. Bản chép trường học: nhận đủ 15 dải (5 đoạn hành lang + 10 ô dải 1,65 m).
  PLUGIN ĐÃ LÀM 01/12 (sửa vòng 1 phần 4/4, soát S8 S9 S10; `SanTamCap.cs` `NoHanhLangBen`, in `bo_no_hanh_lang_ben=N m2=..`, chỉ khi rải báo cháy):
  PHẦN NỞ / Ô GÓC / ĐOẠN NỐI của hành lang bên bỏ theo (GIAN PHÒNG: không tường / vách / cửa ngăn thì cùng một khoảng). Điều kiện: mặt ≤ 250 m², không
  chữ tên, không chứa hộp thang bộ, HẸP như hành lang (rộng TB 2A/P ≤ 3,2 m = trần bề rộng hành lang bên 3 m + sai số), thông với hành lang bên đã bỏ qua
  cạnh ảo ≥ 0,9 m (`CanhAo`: không nét tường / vách, không hộp cửa) ở ≥ 2 PHÍA (hướng lệch > 30°), hoặc chính nó là dải (dài ≥ 4 lần rộng) thông ≥ 1 phía.
  Lặp (mặt vừa bỏ thành nguồn). Khung 6: ô góc 4,1 / 4,9 / 4,9, ô giữa hai cột trước tam cấp 33,62, dải hành lang đông T2 73,6 (cả đoạn đầu bắc kín hai
  phía: cùng một hành lang, không tường / cửa cắt ngang) bỏ; 68 → 63 vùng. GIỮ (rộng hơn 3,2 m = sảnh / khoảng có tường bao; luật 26/11 (1) + C5 chờ
  người dùng chốt): sảnh T1 51,35 (rộng TB 3,57, mở 7,4 m ra hành lang bên và dải ngoài nhà), góc tây nam sân 77,14 (rộng TB 3,77, tường 3 phía, 2 cửa lớp
  mở vào). Hốc / phòng không chữ chỉ thông MỘT phía (lỗ mở 1 m không cánh) GIỮ (test E82 âm). Rải sprinkler: hành lang bên còn vùng nên phần nở cũng còn.
- Cùng ca 23/11: buồng thang hở dính hành lang bên + phòng nhỏ dưới gầm thang (P. THIẾT BỊ, KHO 10,57 m²) thành MỘT vùng 35 m² nên luật thang ≥ 50 %
  không bắt. Đúng: tách phòng nhỏ (có chữ tên, cửa riêng) thành vùng riêng và rải; phần thang + chiếu nghỉ + hành lang bên thì bỏ.
  NGƯỜI DÙNG CHỐT LẠI 30/11 22:05: "hành lang bên và thang hở của hành lang bên cũng không cần phải rải vùng"; KHO / P. THIẾT BỊ có chữ tên + cửa riêng là vùng riêng.
  PLUGIN ĐÃ LÀM 01/12 (`SanTamCap.cs` `ThangHo`, in `bo_thang_ho=N m2=.. giu_phong_gam_thang=K m2=..`, test E72): sau hành lang bên, mặt ≤ 80 m² chứa tâm
  hộp thang bộ, kề dải hành lang bên vừa bỏ (≥ 2 đỉnh cách ≤ 0,3 m) là thang hở: dựng lại bằng tường + cạnh hộp thang; mảnh có chữ tên (tâm NHÌN THẤY
  của chữ: MText theo khung + căn đoạn, vì điểm chèn KHO khung 6 nằm giữa thang), không chứa hộp thang, ≥ 2 m² giữ làm vùng, còn lại bỏ. Mặt ≤ 30 m²
  không chữ, không ký hiệu cửa, sát hộp thang ≤ 0,6 m, kề hành lang bên (chiếu nghỉ / sảnh thang hở tách khỏi vế) cũng bỏ.
  SỬA 01/12 (review mục 2, CHẶN): chỉ là thang HỞ khi mặt và dải hành lang bên chung một đoạn ≥ 0,6 m KHÔNG nằm trên nét tường / vách, không trong hộp
  ký hiệu cửa (cạnh ảo, `CanhAo`; 0,6 m = bề rộng một vế thang nhỏ nhất). Phòng tường kín có cửa ra hành lang bên mà bên trong có thang (thang trong
  phòng, gác lửng) KHÔNG phải thang hở: giữ vùng như mọi phòng, luật L7 xét thang (test E72b).
  Khung 6: KHO và P. THIẾT BỊ còn 8,36 m² mỗi phòng (2,2 x 3,8 m giữa tường có cửa và tường ngoài; nhãn ghi 10,57: phần dưới vế thang không có tường
  ngăn nên bỏ theo thang). Hai thang giữa dãy lớp học phía bắc (32,17 m², mở thẳng ra hành lang bên quanh sân chào cờ, không tường / cửa) bỏ theo luật này.
  WC có chữ VỆ SINH / WC > 60 m² (79–80 m²) cũng bỏ: chữ thắng ngưỡng diện tích. Các mặt con của khối WC không có chữ (khu rửa tay, khu tiểu
  8–17 m²) kề mặt có chữ VỆ SINH, không có cửa phòng khác: bỏ theo.
  PLUGIN ĐÃ LÀM 23/11: chữ WC / VỆ SINH / TOILET / nhãn ngắn bắt đầu "VS" ("VS-TĐ HS NỮ", "VS GV NAM") bỏ phòng tới 150 m² (test E29);
  mặt ≤ 20 m², dài ≤ 3 lần rộng, không chữ tên, kề phòng WC đã bỏ -> `bo_mat_con_wc=` (xét sau hành lang bên). Thang vẽ NÉT RỜI (≥ 6 bậc
  0,6–2,5 m cách đều 0,2–0,4 m, `ThangRoi`) nay là thang bộ như block (test E30); từ 27/12 cả bậc vẽ nét khuất có đường đi hoặc nét cắt; từ 29/12 cả vế rộng 2,5–4 m khi cụm vế có mũi tên thật hoặc nét cắt hai đường gãy khúc (`CumThang.cs`). Buồng thang hở gộp hành lang + phòng gầm thang (bản vẽ chỉ vẽ
  vế dưới): PLUGIN ĐÃ LÀM 30/11 (đợt E1, 01/12), xem gạch trên (`ThangHo`).
  THANG XOAY (24/12, `ThangXoay.cs`; luật 05/12 điều 3): từ 8 nét bậc dài 0,6–2,5 m hướng về một tâm, quay liên tục ≥ 120° quanh lòng ≤ 1 m, bước đều, mặt bậc ở giữa 0,15–0,45 m, VÀ có ≥ 3 số bậc nằm trên bậc
  hoặc chữ LÊN / XUỐNG / UP / DN cách thang ≤ 1 m. Chỉ BỎ vùng khi rải báo cháy và đó là buồng thang: ≥ 80 % dải bậc nằm trong vùng (thang không có số bậc thì chữ LÊN / XUỐNG phải nằm ngay trong vùng), ngoài bậc và lòng thang không còn ô vuông 1,5 x 1,5 m nào lọt và mọi đỉnh của vùng cách thang ≤ 2,5 m (hành lang hẹp nối vào thang thì giữ); không khoét thang xoay ra khỏi sảnh, phòng lớn. In `bo_buong_thang_xoay=`.
  Không số bậc, không chữ thì không phải thang: sofa cong, quầy, hoa văn sàn (hai bản trước nhận theo hình thuần đã bỏ nhầm phòng). Karaoke SV tầng 2, tầng 3 hết vùng buồng thang xoay; 46 khung thật không bỏ nhầm phòng nào. Chưa nhận: bậc vẽ hình nêm kín; tầng thang chỉ vẽ tới nét cắt, nửa buồng
  để trống (Karaoke SV tầng 1, 20,2 m²): vùng đó xoá tay.
- L5b (MaiKeo): phòng ≤ 100 m² không có chữ tên nào (≥ 3 chữ cái: KHO 1, BẢO VỆ giữ lại, review 21/11), sát (≤ 0,3 m) khoang đã bỏ vì mái che -> bỏ theo (`mai_keo bo_ke_mai_che=`).
- Ô không cột, không vì kèo, không nhãn phòng (sân trống): HỎI người dùng, không tự vẽ vùng. TRỪ sân trong giữa mặt bằng bao bởi hành lang bên (dưới): tự bỏ.
- SÂN TRONG (người dùng chốt 30/11 22:05, câu A, khung 6 tầng 2: "Sân lộ thiên là sân ở giữa mặt bằng ... tôi duyệt là bỏ và không rải, tôi quên đánh dấu X
  và ghi nó là sân. 1 khi nó là sân thì các hành lang sẽ là hành lang bên và cầu thang của hành lang đó là cầu thang hở của hành lang ... plugin phải tự
  xác nhận hành lang bên"): mặt ≥ 200 m², không chữ tên phòng / căn / sảnh, ≥ 50 % chu vi giáp dải hành lang (rộng TB 2A/P ≤ 3,2 m; thử ra ngoài 0,6 / 1 /
  1,5 m vì giữa mép sân và hành lang có dải lan can + bồn hoa), ≤ 30 % giáp phòng khác, KHÔNG ký hiệu cửa nào trên chu vi (≤ 0,5 m) hay trong mặt
  → sân trong: không vùng, in `bo_san_trong=N m2=..`. Xét TRƯỚC hành lang bên: sân không còn là "phòng bên kia" nên các dải quanh sân thành hành lang bên
  (lan can quanh sân cũng đưa vào luật hành lang bên), thang của chúng là thang hở (gạch trên). Mặt sân dính liền hành lang (lan can vẽ polyline 4 nét
  không chạm tường ở đầu, `LanCan` không nhận): dựng lại mặt bằng tường + nét lan can (nét thường ≥ 2 m có nét song song cách 20–300 mm phủ ≥ 80 %);
  mặt lớn nhất là sân; mảnh không cửa, không chữ, kề sân (≥ 2 đỉnh cách ≤ 1 m) phía sân của lan can bỏ theo sân; mảnh có cửa là vùng như thường.
  KHÔNG BẮT: sảnh lớn tường kín có cửa (test E71), nhà xưởng / kho một gian (bao quanh là ngoài nhà, không phải hành lang), phòng có chữ tên phòng / căn / sảnh.
  SỬA 01/12 (review mục 1, CHẶN): cửa đếm theo HỘP ký hiệu cửa chạm dải 0,6 m quanh mặt (một góc / tâm hộp trong mặt hoặc cách viền ≤ 0,6 m, hoặc đỉnh mặt
  nằm trong hộp): cửa phòng đông người mở RA hành lang (chiều thoát nạn) có hộp nằm phía bên kia tường, tâm hộp cách mặt > 0,5 m nên trước đây đếm 0 cửa
  (test E71b cửa mở ra, E71c thêm chữ HỘI TRƯỜNG). Chữ tên bất kỳ ("HỘI TRƯỜNG" không có chữ PHÒNG) KHÔNG dùng để loại sân: sân khung 6 chứa 54 chữ
  (bảng diện tích, ghi chú). Tỉ lệ viền là tường cũng không dùng được: lan can 2 nét nằm trong nét dựng mặt như tường (sân E70: 100 % viền trên nét).
  Mảnh dựng lại nằm phía NHÀ của lan can (đoạn từ điểm trong mảnh tới điểm gần nhất trên viền sân cắt một nét lan can, `QuaLanCan`) không bỏ theo sân dù
  không cửa (review mục 10): rải BÁO CHÁY thì mảnh đó là hành lang bên (mở ra sân qua lan can: bỏ, kể cả khi không dài như luật dải hẹp — khung 6:
  11,47 m² giữa lan can và hàng cửa lớp, tách khỏi hành lang bởi hình một đồ vật); rải SPRINKLER thì giữ vùng (hành lang bên chờ người dùng chốt).
  24/12 (bản duyệt trường Nguyễn Huệ tầng 2 không có đầu báo nào trong hành lang quanh sân): cách khối cứng cũng chạy luật này. Đã nhận ra sân thì dải hẹp (rộng TB ≤ 3,2 m, dài ≥ 4 lần rộng, ≤ 250 m²,
  không chữ tên) có ≥ 1/2 chiều dài MỞ ra sân là hành lang bên, kể cả dải chữ L và dải dính khoang thang. MỞ = cạnh đó không có cửa sổ, vách kính (`GiapMo`): hành lang TRONG nhà nhìn ra giếng trời qua cửa sổ vẫn có vùng.
  Phòng có chữ tên giáp sân (THƯ VIỆN, CĂNG TIN) vẫn có vùng. Ô vẽ ba nét 0 / 100 / 200 mm hay một khung chữ nhật là cửa sổ khi HAI bên ô là tường phẳng mặt dài từ 0,6 m, không thì là lan can xây.
  Chưa phân biệt được: cửa sổ có bệ nhô 60 mm, tường giữa các ô ngắn hơn 0,6 m, kho hẹp không chữ có tường đặc giáp sân: bị bỏ; cách được chọn tự bỏ thì chỉ có dòng `bo_hanh_lang_ben`, không có trong `can_soat`; `can_soat` ghi "coi là hành lang bên nên bỏ" khi chỉ cách kia nhận ra dải đó, còn cách được chọn không có vùng mà cũng không in dòng bỏ.
  SÂN Ở TẦNG KHÁC (24/12): sân tầng 1 mở một phía nên hành lang chỉ giáp 22 % chu vi. Mặt ≥ 200 m² không cửa, không chữ tên mà hộp bao cùng cỡ (lệch ≤ 5 % mỗi phương) với một sân đã nhận trong cùng lượt quét, và giáp dải hành lang từ 10 % chu vi, là cùng sân đó: không vùng.
  Trong mặt có nhãn SÂN thì các chữ ghi chú khác không cản; SÂN KHẤU không phải sân.
  Dòng `bo_san_trong=` in thêm `hop=x0,y0,x1,y1;...` từng mặt sân (review mục 12): LỖ THÔNG TẦNG CÓ MÁI quên dấu X trông y như sân (mặt lớn không chữ,
  bao bởi hành lang có lan can) mà luật 23/11 là vùng riêng ⇒ người dùng duyệt hộp đó ở bước 1; là thông tầng thì vẽ polyline kín PCCC_VUNG ở đó.
  PLUGIN ĐÃ LÀM 01/12 (`SanTamCap.cs` `SanTrong`, test E70, E71). Khung 6 tầng 2: mặt 3333 m² → sân 2890 + dải dấu X "dầm facade" 3 m giữa bồn hoa và
  lan can + 2 mảnh nhỏ (3016,6 m² bỏ); hành lang quanh sân 204 / 110,4 / 83,3 m² + 7 mảnh hành lang phía nam thành hành lang bên.
  MỌI HỆ (phiên chính quyết 01/12 02:45 (a), review mục 5): sân lộ thiên + tam cấp ngoài nhà không vùng cả khi rải SPRINKLER / hệ khác (ngoài trời,
  không trần để lắp). Hành lang bên + thang hở chỉ bỏ khi rải BÁO CHÁY (sprinkler giữ, chờ người dùng chốt). Khoảng 77,14 m² góc tây nam (trước
  P. ngoại ngữ, cuối hành lang phía nam, có cửa) vẫn là vùng.
- TAM CẤP (người dùng chốt 30/11 22:05: "dải 0,6 m đó là bậc tam cấp ... tại vị trí đó có chấm tròn và mũi tên ... tam cấp là do bậc thang này nó nằm
  ngoài nhà => khu này không cần phải rải vùng"): ĐƯỜNG ĐI BẬC = chấm tròn đặc (donut / nửa donut: polyline 2 đỉnh cung có bề rộng, ≤ 0,3 m; hatch SOLID
  tròn và vòng nhỏ CHƯA nhận — review mục 9: bản vẽ thật khung 6 vẽ donut; bản vẽ thật có ~1000 vòng ≤ 0,1 m nằm trên nét, xét hết làm dựng phòng chậm
  0,3–0,5 s) nằm trên nét thẳng 0,3–4 m, đầu kia là mũi tên (≥ 2 nét 0,1–0,6 m chung đỉnh lệch 20–70°, hai phía), ≥ 2 vạch bậc ≥ 0,5 m vuông góc cắt nét đi,
  cách 0,2–0,5 m. Trùng hộp thang bộ (`ThangBo`) là vế thang trong nhà (luật thang riêng). Chấm (đầu thấp) nằm ngoài mọi phòng = TAM CẤP ngoài nhà:
  dải đó không vùng, hốc không gộp nó vào sảnh / phòng (`phong_vung.md` "Phòng không vuông vức" (3)); mặt ≤ 30 m² mà dải bậc chiếm ≥ 1/2 bỏ, VỚI ĐIỀU
  KIỆN mặt HỞ ra ngoài nhà (review mục 6): có đoạn viền ≥ 0,9 m (bề rộng một lối đi) không trên nét tường, không trong hộp cửa, phía ngoài 0,6 m không
  phải phòng nào (`CanhAo`). Tiền sảnh kín (3 tường + cửa ngoài + cửa vào nhà) có bậc + chấm + mũi tên là PHÒNG: giữ vùng (test E69b). In
  `bo_tam_cap=N m2=..`. PLUGIN ĐÃ LÀM 01/12 (`SanTamCap.cs` `GomCham`, `DuongBac`, test E69). Khung 6: sảnh thang + kho trục giữa 34,56 → dải 2,24 m² không
  gộp (thang + kho đó nay xét theo thang hở). Các tam cấp khác trên khung 6 (lối từ sân chào cờ lên hành lang bên, mặt ngoài dãy nhà) nằm trong
  hành lang bên / ngoài mặt bằng nên không đổi số vùng.
- Mọi khu bỏ đều in ở dòng lệnh; cần rải thì bấm điểm trong phòng đó.

## Hộp kỹ thuật
Điểm lên dây, ống đứng: trước mắt lấy hộp gen thông tầng trên mặt bằng; sau này người dùng vẽ tay vị trí cho plugin nhận (16/11).
