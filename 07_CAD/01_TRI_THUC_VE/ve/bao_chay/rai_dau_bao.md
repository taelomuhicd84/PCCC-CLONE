# Rải đầu báo cháy (khói, nhiệt) trong vùng

Mã: `LuoiVung`, `DoiVao`, `PhuKin`, `CatNgang` (`07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`), dim `KtLuoi` (`07_CAD/08_KICH_THUOC/cad/DimRai.cs`); thao tác `rai` (`07_CAD/01_TRI_THUC_VE/TU_VUNG.md`), lệnh `PCCC_RAI`. Vùng: `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md`.

## Trị số
- Đầu báo khói, nhiệt (`BC_KHOI`, `BC_KHOI_TRAN`, `BC_NHIET`): theo TCVN 7568-14:2025, trị số + nguyên văn ở `03_DU_LIEU/khoang_cach_rai.json` gốc repo (một chỗ duy nhất).
  KHÔNG hỏi người dùng khoảng cách hay m², bỏ `s` để plugin tự lấy; có chiều cao trần thì truyền `h` (m). Khói kiểu điểm dùng tới trần 15 m (5.9.1.1.1; 9 m vẫn dùng khói).
- Người dùng chốt 20/11: GIỮ TCVN 7568-14:2025. Bản mẫu đã thẩm định chỉ tham khảo CÁCH rải (vị trí, hàng, lề) và cách chia vùng; mẫu dày hơn (kiểu TCVN 5738) thì không theo.
- Mã khác (sprinkler...): `s`, `dt` tra `07_CAD/02_LUAT_VE/LUAT.md` (BC-02, SP-02), ghi căn cứ khi báo.

## Cách rải trong vùng
- Lưới chia đều theo hộp vùng, cách tường ≤ S/2; điểm cách cạnh < `tuong_min` dời vào trong (kẹp theo hàng hoặc cột, khe hẹp thì đặt giữa khe) TRƯỚC khi phủ kín;
  phủ kín vùng lồi lõm, cạnh xiên bằng cách thêm thiết bị chỗ hở (`ho` > 0 thì nêu cho người dùng). `theo_hang` / câu hỏi Co/Khong: mỗi hàng chia lại theo bề rộng trống thật.
- Kết quả `rai` có `m2`, `ho`, `cheo`; `kt`:true vẽ chuỗi kích thước bước, cách tường như lệnh PCCC_RAI (theo Cài đặt, mọi mã kể cả đầu phun), `kt`:"cheo" thêm chéo góc như TCVN 7568-14 Hình 2. Kiểm phủ kiểu bản mẫu: vòng R7200 ở đầu báo hàng biên.
- Đầu phun dùng ké vùng báo cháy (người dùng 21/11): một lệnh `rai` `ma` SPR_..., `l` PCCC_VUNG + `hop`, `kt`:true. Phòng bị bỏ khi rải báo cháy
  (WC, thang, sảnh thang) KHÔNG cần vùng đầu phun (người dùng chốt 21/11): không dựng thêm vùng cho chúng.
- Xưởng mái kèo: mỗi khoang rải độc lập (khoang 20 x 6 m ra 2 đầu, 30 x 6 m ra 3 đầu, cách tường 5 m, cách vì kèo 3 m với h 9 m).
- NGƯỜI DÙNG 25/11 (Karaoke 123 tầng 1, "dim nhảy tùm lum"): vùng chữ L / T (hành lang 19,8 x 1,8 m + cánh 2,7 x 5,4 m, đặc 35 % hộp bao) rải MỘT lưới
  theo hộp bao 19,8 x 7,2 m thì điểm rơi ra ngoài, bị đẩy lệch hàng, thêm điểm bù, chuỗi dim cắt ngang tường / phòng khác (4 đầu báo, 11 dim loạn).
  Đúng: cắt vùng thành các MẢNH gần chữ nhật, mỗi mảnh rải + dim như một phòng (hành lang 1 hàng đúng giữa 4950 | 9900 | 4950 + 900 | 900 một lần;
  cánh 1350 | 1350, 2700 | 2700); vùng `PCCC_VUNG` vẫn là một. Plugin ĐÃ LÀM (`TachChuNhat`, `LuoiTach`, `VungDim` trong `Rai.cs`, cả `PCCC_RAI`
  lẫn thao tác `rai`; in `manh=N`): vùng đặc < 70 % hộp bao thì cắt thẳng theo trục qua đỉnh lõm (cạnh kề ≥ 0,5 m), chọn đường cắt làm mảnh đặc nhất,
  hoà thì giữ dải dài nhất liền (hành lang chính không bị cắt); mảnh ≥ 90 % hộp hoặc < 8 m² thì thôi. Phòng khấc WC (đặc 80–90 %) vẫn một lưới.
  Phòng tới 100 m², giữa hộp bao nằm trong phòng, một đầu thấy mọi góc và phủ kín thì MỘT đầu, không cắt (người dùng 28/12 "Một vùng thôi, rồi tự rải": phòng ngủ ôm WC
  19,4 m² có ba hốc, đặc 69 %, từng ra ba đầu; bản đã duyệt một đầu). Phòng chữ L hai cánh (giữa hộp bao nằm ngoài) vẫn mỗi cánh một lưới.
  Test E32. Cùng ngày: dim của thao tác `rai` `kt`:true gán kiểu như `PCCC_RAI` (mặc định bản vẽ rồi gán kiểu): trước hiện "3150.0000".
- CẮT DẢI KHI RẢI (người dùng 22/12: "Các vùng hành lang thì bị tách vùng riêng. Hãy fix sao cho oke nha"; mã 23/12 `CatNgang`, thay cách chọn đường cắt theo độ đặc của 25/11). Hành lang chữ L, T, Z,
  chữ thập là MỘT vùng `PCCC_VUNG`; chỉ lúc rải mới cắt thành dải thẳng, mỗi dải một hàng giữa bề rộng:
  - mỗi góc lõm một đường cắt, ô giao thuộc đoạn DÀI hơn: hàng chính chạy suốt qua ngã ba (Hoàng Gia T3 hành lang dưới 14,85 m: 2475 | 4950 | 4950 | 2475, hai bên 600 | 600; trước 3074 | 6100 | 3075,
    ngách phải thêm một đầu). Quá nửa đoạn đó nằm trong ô giao thì đó là phòng: giữ nguyên phòng, cắt nhánh ở miệng (sảnh Hoàng Gia T5);
  - hai đoạn so le nối qua cổ hẹp hơn 0,8 bề rộng: cắt ở cổ. Hốc sâu dưới 1,5 m mở hết bề rộng: gộp vào đoạn kề (hành lang tới 3 m chỉ gộp khi hàng giữa phủ tới đáy hốc);
  - toạ độ lệch tới 2 mm dồn làm một trước khi cắt; mảnh dưới 1 m² nhập lại mảnh bên. Các số 0,8; quá nửa; 1,5 m do MÁY đặt, không phải trị số quy chuẩn;
  - hệ quả đã nhận: Karaoke 123 T1 hành lang vòng 116,83 m² rải 8 đầu khói thay 7 (dải trên nay 31,8 m, dài hơn 3 × 10,2).
  Chưa làm: hành lang vòng khép kín quanh khối phòng (viền tự chạm) vẫn một lưới lệch hàng; vùng xiên chưa thử.
- NGƯỜI DÙNG 22/12 (Hoàng Gia tầng 3): "Nhưng mà tôi thắc mắc là bạn có rải được không. Thử test rải đầu báo theo tiêu chuẩn tôi xem." Chỗ đặt sau lưới và phủ kín
  (`DoiHang`, `CanGiua`, `PhanPhong` trong `Rai.cs`; chỉ khi rải theo trị số tiêu chuẩn, không có `buoc`, `dt`, `le`, `theo_hang`; vùng tới 16 đầu):
  - Hàng hụt một dải hẹp thì DỜI TRỌN HÀNG (cột), không bù một đầu sát tường: sảnh chữ L 86 m² hàng dưới hụt 225 mm, trước bù đầu thứ tư cách tường 0,3 m
    (và cách đầu kề 7,43 m > 7,2 m); nay hàng dưới về giữa khúc trái (3200 | 3200), 3 đầu phủ kín.
  - Đầu lẻ (không chung hàng, cột) đứng GIỮA PHẦN PHÒNG chứa nó, không phải giữa hộp bao: phòng khấc WC ở giữa phần phòng, nhánh vào phòng 1,4–1,5 m ở giữa bề rộng
    nhánh (700 | 700, trước cách tường 300–500). Tới giữa mà hở góc ngách thì dừng ở chỗ xa nhất còn phủ. Kỹ sư đặt y vậy: phòng 15,6; 16,9; 17 trùng đầu của kỹ sư 1–3 mm
    (trước lệch 850 mm).
  - Hành lang một hàng mà rộng hẹp khác nhau: hàng vẫn THẲNG, đi giữa bề rộng của số đầu nhiều nhất, hoà thì giữa khúc hẹp (hành lang dọc 1,5 m / 1,2 m: 600 | 600, trước 450 | 750).
- Kiểm đầu báo đã rải theo tiêu chuẩn, đo trong vùng không xuyên tường: `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/rai/kiem_rai.py <thư mục kết quả> <tên>` (chỉ có trên máy này).

## Khoang dầm (trần hở)
- Loại trần, cách đọc dầm: `07_CAD/01_TRI_THUC_VE/nhan_dang/dam_khoang.md`.
- Một LƯỚI CHUNG cho cả tầng, lề cố định tới dầm, số đầu mỗi khoang theo 7,2 m / 10,2 m (khói); hàng, cột thẳng hàng xuyên tầng. Mẫu nhà xưởng: khoang 10 x 10,6 m,
  2 x 2 đầu cách trục dầm 2 m (`07_CAD/01_TRI_THUC_VE/mau/mau-rai-khoang-dam.md`). Không rải mỗi khoang một đầu ở tâm độc lập (người dùng chê 16/11).
- Khoang phải rải trong ô (≥ 4 m² với trần 2–4 m, ≥ 9 m² với trần ≥ 4 m): mép dầm chính coi như tường, dim từ mép dầm. Đầu báo lắp mặt dưới dầm (khoản c, e) đặt đúng giữa bề rộng dầm.

## Dim vị trí thiết bị (người dùng 16/11, mã `KtLuoi`)
- Ngang: MỘT chuỗi cho các thiết bị chung tập cột x (tường → TB → … → tường); hàng khác cùng các x đó không dim lại. Dọc: MỘT chuỗi trên một cột.
- Đường dim đặt gần hàng / cột thiết bị (ngay trên hàng đầu tiên, sát cột), không đẩy ra xa ngoài mép công trình.
- Chỉ thiết bị lệch lưới mới dim thêm: tới tường gần nhất và tới cột thiết bị gần nhất. Áp cả `kt_chuoi`, `PCCC_ADIM`.
- Đoạn dim ngắn (600 | 600, 700 | 700, 575 | 575): số luôn nằm giữa đoạn của nó (`Dimtix`), AutoCAD không được đẩy ra ngoài đè số đoạn kề. Phòng nhỏ, nhánh hẹp mà số chuỗi
  đứng đè số chuỗi ngang thì đổi phía chuỗi (`SoDe` trong `DimRai.cs`); hoà thì giữ phía tránh cột như cũ (23/12).
- NGƯỜI DÙNG 23/11 (Karaoke 123 tầng 2, ảnh `12_KET_QUA/HOC_BAO_CHAY/anh/k4t2_nguoidung_23_11.png`: dấu X xanh lá = bác bỏ, dấu ✓ = đúng):
  hành lang hẹp vừa đủ MỘT hàng đầu báo thì đặt hàng đó ĐÚNG GIỮA bề rộng hành lang; dim ngang (tường – đầu báo – tường, vd 900 | 900) CHỈ MỘT LẦN cho
  cả hành lang (✓ ở hành lang trên), không lặp ở từng đầu báo; dọc hành lang giữ một chuỗi. Không để số dim đè lên nhau; không đặt đường dim / số dim
  đè lên tường, cột, vật cản làm khó đọc (bác bỏ: chuỗi 900 dọc ở ô giao, các dim 900 ở hành lang dưới sát tường / cột, dim dọc cắt qua cột).
  Plugin ĐÃ LÀM 23/11 (`KtLuoi`): vùng một hàng ≥ 2 thiết bị, bề rộng ≤ 3 m (hành lang) thì chuỗi dọc hành lang lệch khỏi hàng 1/4 bề rộng (tối đa
  2 x cỡ chữ; hành lang 1,8 m lệch 0,45 m), không sát tường; tương tự hành lang dọc một cột. NGƯỜI DÙNG 23/11 chiều: đường dim hành lang KHÔNG nằm
  ngang bằng đầu báo / đầu phun, phải trên hoặc dưới một khoảng vừa phải (bản trước đặt chuỗi ngay trên hàng, lệch 0: bác bỏ). Chuỗi ngang (tường – đầu báo – tường) vẫn một lần, đặt ở cột thiết bị cùng tập
  hàng gần giữa vùng mà đường dim (lệch ±2 x cỡ chữ) không qua cột (tâm cột cách đường < 0,5 m; cột từ `TachCot`); chuỗi chính ngang cũng đổi phía
  khi phía trên cắt cột. Ô giao đã gộp vào hành lang (`GopMatNho`) nên hết chuỗi 900 riêng ở ô giao. Test E25.

## Còn tồn (đầu `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` có phần CÒN)
- Mã chưa khai `tuong_min` (vd đầu phun): tạm 0,1 m (`CACH_TUONG_MIN_M`), KHÔNG phải trị số quy chuẩn; có số thật thì khai vào `03_DU_LIEU/khoang_cach_rai.json`.
- (Đã hết 23/11) Hành lang hẹp đặt sát 0,5 m tới một tường: Karaoke 123 T2 hai hành lang ra đúng giữa (970 | 970, 900 | 900), E25 kiểm hàng y = giữa.
  Hành lang chữ L: rải theo mảnh từ 25/11 (E32). Hành lang lệch xiên (không theo trục) vẫn một lưới.
