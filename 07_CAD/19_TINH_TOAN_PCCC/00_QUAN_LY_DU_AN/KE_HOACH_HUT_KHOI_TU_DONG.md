# Thiết kế: hút khói tự động từ vùng + block động thay được (24/12)

Nguồn sự thật của phần tự động. Công thức, cột áp, trang, thuyết minh: `KE_HOACH_HUT_KHOI.md`. Nội dung cho người dùng: `../01_TRI_THUC_TINH/13_HUT_KHOI.md` mục 11. Cách tạo lại block động: skill `tkpccc-block-dong`.
Nguyên tắc: kết quả CHỈ ĐỂ THAM KHẢO; mọi suy luận nằm trong plugin, AI chỉ gọi thao tác spec `hut_khoi`; không sửa `Rai.cs`, `KhoiCung.cs`, `NhanVung.cs` (bộ nhận vùng dùng chung với báo cháy).

## 1. Luồng của `TT_HkTuDong` (`TuDongHk.cs`)
Lệnh `PCCC_TT_HK_TUDONG`, nút **Tự động từ vùng** và thao tác spec cùng gọi hàm này. Cả lượt là MỘT giao dịch: Esc, hết 75 giây hay lỗi bất ngờ thì bản vẽ và phiên về như trước lượt.
1. Thiết bị trên bản vẽ: đầu phun ⇒ chỉ vùng chứa nó tính là có chữa cháy tự động; đầu báo khói tương tự. Ô người dùng gõ thì áp cho mọi vùng.
2. Tách tầng theo chữ "MẶT BẰNG TẦNG n". Tên không có số tầng ("TẦNG ĐIỂN HÌNH") là tầng riêng. "TẦNG 3-15": ống đứng theo tầng thấp nhất, có câu nói đại diện mấy tầng. Không đọc được tên thì mỗi cụm vùng cách nhau trên 5 m là một tầng.
3. Vùng: tầng đã có `PCCC_VUNG` thì dùng, có câu kể số vùng và phòng có tên nằm ngoài mọi vùng; chưa có thì gọi `RaiTheoCach` với `ChiVung = true` cho TỪNG tầng (một lượt nhiều tầng chỉ chọn được một cách nhận vùng cho mọi tầng). `RaiTheoCach` trả BẢN SAO đã chạy: đọc kết quả ở bản sao đó.
4. Gộp hành lang (`TT_HkGopHanhLang`): mảnh chung cạnh, hoặc thông nhau qua ô bắc cầu (`NenKhoi.Cau`) rộng từ 0,6 m mà không có cánh cửa, cửa sổ, vách ⇒ một vùng, kể cả diện tích ô. Có cửa ⇒ để riêng. Không chắc (ký hiệu cửa gần đó, hoặc một nét liền chắn ngang từ 60 % bề rộng ô: cửa cuốn, cửa trượt chỉ vẽ một nét) ⇒ để riêng, báo toạ độ.
   Khúc không tên rộng tới 4 m thông với hành lang thì nhập vào hành lang, trừ khúc từ 50 m² (`d2_phong_min`) trở lên: là phòng thì D.2 g bắt hút riêng. Ô mở và khúc đã nhập đều ghi toạ độ trong lưu ý để người dùng soát.
5. `PhanLoaiHk.Xet`: D.2, D.3 của QCVN 06. `VungTd.Hut` là máy đề xuất, `XemLai` là số liệu còn thiếu (rỗng = chắc), `Bat` là có đưa vào tính. Vùng có nhiều chữ thì lấy chữ dẫn tới yêu cầu nặng hơn.
   Tên trống: rộng ≤ 4 m và dài > 15 m, hoặc rộng ≤ 3 m và dài ≥ 3 lần rộng ⇒ hành lang, phải xem lại. Sảnh thông tầng: phải hút nhưng để TẮT, vì máy chưa dựng được hệ nối nhiều tầng.
6. `TachHeHk.Tach`: mỗi tầng một hệ hành lang `HK-T1-HL`, gara `-G`, kho và xưởng `-K`, phòng `-P`; có từ hai công năng biết chắc thì phòng tách tiếp `-KG`, `-TM`, `-AN`, `-HOC`, `-TL` (D.1.6). Đổi đuôi tên thì sửa luôn mẫu `TU_DONG` của `HeCuHk`.
7. `TT_HkNhanHeCu` + `HeCuHk.Gan`: nhận hệ đã vẽ THEO CHỖ, không theo tên, nên copy mặt bằng rồi quét bản sao thì bản gốc không bị đụng. Quạt mang dấu `cho` (tầng) và `tuyen` (dấu băm của tuyến lúc máy vẽ); lệch dấu là người dùng đã sửa ⇒ giữ tuyến, chỉ tính lại.
   Ba lượt nhận: (a) cùng đuôi tên và có nét trong vùng; (b) khác đuôi mà MIỆNG nằm trong vùng (phòng đổi tên, tách hay nhập nhóm công năng; hành lang và phòng không nhận lẫn nhau) ⇒ giữ hệ cũ kể cả tên; (c) cùng đuôi mà vùng đã đổi chỗ. Chỗ của hệ là chỗ có miệng: quạt kéo đi xa cùng ống ra quạt không phải bản copy.
   Hệ cũ không vùng nào nhận: chỉ xoá khi chính lượt tự động của phiên này đã vẽ nó (`ttHkQuatMay` hoặc `TT_HkHeTd`), không có nét người dùng sửa, và lượt này không có hệ nào hỏng; ngược lại để nguyên và báo. Số gõ mất chỗ (vùng đổi ranh trên 5 %, hệ bị xoá, hệ mới tách) đều kể ra.
8. Từng hệ: B của H.1 = cánh LỚN của cửa ra thang hoặc ra ngoài (không đọc được: 0,9 m, ghi là quy ước) ⇒ `ChonQuatHk` ⇒ `DeXuatHk` ⇒ vẽ block ⇒ HTML, Excel ⇒ lưu hệ vào phiên.
   Chỗ quạt: trục có chữ, rồi hộp không chữ trong 15 m, rồi mảng tường ngoài đặc rộng từ 1 m (`TT_HkTuongDac`: khúc ranh giáp mặt ngoài trừ ô cửa, cửa sổ, ký hiệu cửa, đoạn có bậc thang áp vào); lấy chỗ có cột áp nhỏ nhất. Không có mảng nào thì lấy giữa khúc ranh và nhắc dời quạt. Ống ngoài mặt bằng máy ước = chiều cao từ tầng đó lên mái + 2 m, 2 co.
9. Bảng dưới cửa sổ quét 2 m, né chữ có sẵn; một bảng tổng hợp cho mỗi vùng cửa sổ (hai cửa sổ chung nhau từ nửa cửa sổ nhỏ hơn mới là cùng chỗ).

## 2. Block động
File mẫu chỉ đọc `07_CAD/15_THU_VIEN_BLOCK/02_ONG_GIO/ONG_GIO.dwg`. mm, 1:1, nét ở layer 0. **+X = chiều khí chảy về quạt.** Gốc block = nút của tim ống. Chân = khoảng từ gốc tới mép nối, để cắt ống thẳng.
| Block | Gốc, hướng | Tham số | Trạng thái | Chân (mm) |
|---|---|---|---|---|
| `HK_ONG` | giữa mép đầu, chạy +X | `Dai`, `Rong` | | |
| `HK_CO` | giao hai tim; vào +X, ra +Y (45: ra hướng 45°) | `Rong` | `Kieu`: Cong 90, Vat 90, Cong 45, Vat 45 | 90: 1·Rong; 45: 0,41421·Rong (bán kính tim = 1·Rong) |
| `HK_TE` | giao hai tim; nhánh từ +Y đổ vào | `Rong1` vào, `Rong2` ra, `RongN` | | dọc ống: RongN/2 + 100 mỗi bên; nhánh: Rong2/2 + 150 |
| `HK_THAP` | như tê, nhánh +Y và −Y | như trên | | như trên |
| `HK_CHAC` | hai nhánh +Y, −Y đổ vào, ra +X | `Rong` ra, `RongN` | | ra: RongN/2 + 150; nhánh: Rong/2 + 150 |
| `HK_CON` | giữa đầu Rong1, chạy +X | `Rong1`, `Rong2`, `Dai` | | |
| `HK_MIENG` | tâm; Rong theo X | `Rong`, `Cao` | | |
| `HK_VAN` | tâm; Rong ngang ống, thân 200 theo X | `Rong` | `Loai`: MFD, OBD, VCD | chữ cao 160, nên xoay trong (−90°; 90°] |
| `HK_QUAT` | tâm; khí vào +X, Rong theo Y, Cao theo X | `Rong`, `Cao` | `Kieu`: Truc dung, Quat | |

- Tham số chiều dài đọc và đặt theo đơn vị BẢN VẼ: `p.Value = mm x |tỉ lệ X|`. Người dùng SCALE block thì cỡ thật đổi theo.
- Khung có trạng thái nhìn thấy: duyệt entity `Visible` trong BTR vô danh, vì `GeometricExtents` tính cả nét ẩn. Rẽ phải = tỉ lệ Y âm.
- Thay block (`PCCC_TT_HK_THAYBLOCK`, nút **Thay block**): `ONG_GIO_CUA_TOI.dwg` + `ong_gio.json` nằm cạnh file mẫu, không commit. Biến `TKPCCC_ONG_GIO_DIR` đổi thư mục đó; ca thử BẮT BUỘC đặt biến này.
  Block có tham số cùng tên thì đặt tham số; không thì co giãn cho khít khung mẫu. Một block không nhận hai vai trò.
- Dấu XData trên block: `hkphu` (hệ), `khoi` (vai trò), `co` (cỡ lúc vẽ, mm), `nut`, `may=1`; trên `HK_ONG` thêm `tim` (m, từ gốc tới giữa đoạn tim); block tĩnh thêm `tl` (tỉ lệ lúc vẽ). `Rong` khác `co` là người dùng kéo ⇒ cỡ đoạn đó đổi khi quét lại.

## 3. `PhuKienHk.Dung` (thuần)
Nút 0 = quạt; đoạn i nối nút i về `Cha`. Hướng khí = từ con về cha.
1. Nút không con: đầu ống, kéo dài quá tâm miệng = nửa miệng + 100. Một con đi thẳng, khác cỡ: `HK_CON` trước nút, dài max(300; 1,5 x chênh rộng), không quá 60 % đoạn. Một con rẽ 90 ± 2 hoặc 45 ± 2: `HK_CO`, cỡ đổi thì thêm côn ngay sau co.
   Hai con: một thẳng + một nhánh vuông ⇒ `HK_TE`; đối đầu ⇒ `HK_CHAC`. Ba con: `HK_THAP`. Góc lẻ hoặc không đủ chỗ: nét thường, vòng đỏ, một câu gom.
2. Ống thẳng = đoạn trừ chân hai đầu. Van MFD trên đoạn cuối, cách mép trục 300.
3. Bất biến có ca thử: ống + chân + côn trên mỗi đoạn = L ± 1 mm; số phụ kiện khớp bảng cột áp; xoay, lật, dời gốc ra cùng tập khối.
`DeXuatHk`: hai chỗ rẽ cách nhau dưới 1 m bị tính thêm giá một lần rẽ, để phụ kiện có chỗ. Đánh đổi: vài chỗ đặt quạt có H cao hơn 35 tới 60 Pa.

## 4. Spec `hut_khoi`
`{"op":"hut_khoi","cua_so":[x1,y1,x2,y2],"dat":{"HK_TANG":5}}`. `dat` chỉ có hiệu lực trong lượt; trị rỗng thì bỏ qua; mã sai thì báo đúng mã, không vẽ gì. Kết quả ở `doc`: `he`, `vung`, `khong_hut`, `luu_y`, `go`. Khoá đầy đủ: `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`.

## 5. Ca thử
- Lõi: `Thu13_TuDong` (luật, tách hệ, tầng, nhiều chữ), `Thu13_HeCu` (nhận hệ theo chỗ, phiên), `Thu13_PhuKien` (từng loại nút + bất biến). Trang: `ThuTrangHk`.
- accoreconsole, nhóm `hk` của `thu_cad_tinh.ps1`: hk6 tới hk8, hk31 tới hk34 (block, thay, trả mẫu, SCALE, gộp); hk9 (một cửa sổ hai tầng, chạy lại, spec cùng số, kéo `Rong`); hk10 tới hk14 (copy, quét một phần, số gõ, bảng tổng hợp, dừng giữa lượt); hk15 (tên tầng, đầu phun, nhiều chữ, TCVN3); hk16 (cửa sổ chờm mép, hệ có sẵn, quạt kéo xa, ranh đổi, phòng đổi loại); hk35 tới hk37 (ô mở không cửa, có cửa, có nét chắn ngang).
- accoreconsole nuốt phần log sau một dòng JSON dài: ca có JSON dài thì chạy bằng `PCCC_SPEC` rồi đọc file `.kq.json`.

## 6. Nợ, chỗ người dùng quyết
Ghi ở `TIEN_DO.md`, mục phép tính 13.
