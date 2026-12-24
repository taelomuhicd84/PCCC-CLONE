# Kế hoạch: hút khói tự động từ vùng + block động thay được (24/12)

Chỗ ghi **[KS]** lấy theo ba file khảo sát `KS1_VUNG.md`, `KS2_BLOCK_SPEC.md`, `KS3_LUAT.md` ở thư mục ghi chú chung của phiên (máy ADMIN).

Viết khi vừa đọc trọn `HutKhoiKieu, PhienHutKhoi, LenhHutKhoi, VeHk, QuetHk, DeXuatHk, ThamSoHk, CotApHk`.

## 1. Block động: ĐÃ XONG PHẦN KHẢ THI
Tạo bằng AutoCAD thật chạy LISP (`-BEDIT`, `BPARAMETER`, `BACTIONTOOL`, `BVSTATE`): được ngay, khoảng 20 giây cho 9 block. Kịch bản sinh lại: `07_CAD/15_THU_VIEN_BLOCK/02_ONG_GIO/nguon/tao_ong_gio.lsp`; file ra `ONG_GIO.dwg` (49 KB, có bảng mẫu trong ModelSpace). Cách mở AutoCAD và giao việc: skill `tkpccc-block-dong`.

Quy ước hình: mm, 1:1, mọi nét ở layer 0. **+X = chiều khí chảy về quạt.** Gốc block = nút của tim ống. Chân = khoảng từ gốc tới mép nối (để cắt ống thẳng).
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
Bẫy: `GeometricExtents` của block có trạng thái nhìn thấy tính CẢ nét ẩn ⇒ đo khung bằng cách duyệt entity `Visible` trong BTR vô danh. Lật (rẽ phải) = tỉ lệ Y âm.

## 2. Kiểu dữ liệu chung (thêm vào `HutKhoiKieu.cs`, commit gốc TRƯỚC khi chia nhóm)
```csharp
public class KhoiHk { public string VaiTro; /* "HK_CO"...; "" = nét thường */ public double X, Y, Goc; /* m cục bộ, rad */ public bool Lat; public int Nut = -1; /* đoạn / nút sinh ra nó */
  public Dictionary<string,double> So = new Dictionary<string,double>(); /* mm */ public Dictionary<string,string> Chon = new Dictionary<string,string>(); public List<List<double[]>> Net; /* {x, y, bulge}, khi VaiTro rỗng */ }
public delegate double[] DoKhoiHk(string vaiTro, Dictionary<string,double> so, Dictionary<string,string> chon); // khung nhìn thấy {x0,y0,x1,y1} mm; null = dùng chân của mẫu
public class VungTd { public VungHk V; public string Ten; public double Dai, Rong; public bool GiapNgoai; public double Cua = double.NaN; public int Tang; public int Loai; public int Hut; /* 1 có, 0 không, 2 cần xem lại */ public string LyDo, Dieu; public bool Bat; }
public class HeTd { public string Ten; public int Tang; public bool HanhLang; public List<VungTd> Vung = new List<VungTd>(); public double[] Quat; public string CachChonQuat; }
public class TomTatHe { public string Ten, Co, Html, Xlsx, KetLuan; public int SoVung, SoMieng; public double Q, H, Kw; public List<string> CanhBao = new List<string>(); }
```

## 3. File mới và chữ ký
**N1, lõi thuần** (không chữ "Autodesk"):
- `PhanLoaiHk.cs`: `static void Xet(List<VungTd> vung, List<ThamSo> congTrinh)` ghi `Loai, Hut, LyDo, Dieu, Bat` theo bảng luật **[KS3]**; `Bat = Hut != 0`. Tên trống ⇒ hình dạng (rộng ≤ 4 m, dài ≥ 8 lần rộng = hành lang, như câu nhắc trong `TT_HkGhiVung`).
- `ThamSoHk.TaoCongTrinh()`: ô cấp công trình **[KS3]**, thêm `HK_NT_CAO` cao một tầng 3,6 m và số tầng để tự ước `HK_LX` = tổng cao từ tầng đó lên mái + 2 m, `HK_NCX` = 2, `HK_RX` = 1 (in rõ "máy ước", gõ đè được).
- `TachHeHk.cs`: `static List<HeTd> Tach(List<VungTd> vung, Dictionary<int,string> tenTang)`: mỗi tầng một hệ hành lang `HK-T1-HL`, một hệ phòng `HK-T1-P`; gara riêng `HK-T1-G` (D.5 **[KS3]**).
- `ChonQuatHk.cs`: `static double[] Chon(HeTd he, List<double[]> truc /* {x,y} chữ trục, hộp kỹ thuật */, Func<double[],double> gia, out string cach)`: (a) trục gần vùng nhất trong 15 m; (b) điểm giữa các cạnh biên giáp ngoài, tối đa 12 điểm, cách nhau ≥ 3 m; `gia` = H cần khi thử đề xuất tuyến từ điểm đó (NaN = không đi được), chọn nhỏ nhất. Bằng nhau thì theo toạ độ trong khung vùng để kết quả không phụ thuộc thứ tự vẽ.
- `PhuKienHk.cs`: `static List<KhoiHk> Dung(TuyenHk t, List<ThamSo> ts, DoKhoiHk doKhoi, List<string> luuY)`, thuật toán mục 4.
- `PhienHutKhoi`: thêm `LuuHe()`, `MoHe(string ten)`, `DsHe()` (ảnh chụp Ts, Vung, HeVung, Tho, Goc theo tên hệ, xoá khi đổi bản vẽ), `TomTat(KqHk)`.
- `TongHopHk.cs`: `BangKq Bang(List<TomTatHe>)`, `string Json(List<TomTatHe>, List<VungTd>)`.

**N2, block và vẽ:**
- `BlockHk.cs`: `ObjectId TT_HkBlock(Database, Transaction, string vaiTro)` (định nghĩa có trong bản vẽ thì dùng, không thì chép từ file người dùng, rồi file mẫu); `BlockReference TT_HkChen(db, tr, KhoiHk k, string lop, dau)`; `double[] TT_HkDoKhoi(...)` đúng `DoKhoiHk`; `TT_HkThayBlock(db, tr, ObjectId br, string vaiTro)`, `TT_HkTraMau(string vaiTro)`. Block thay khác tên mẫu, vai trò ⇒ tên + file trong JSON **[KS2]**. Block động có tham số cùng tên ⇒ đặt tham số, đo khung thật lấy chân; block tĩnh ⇒ co giãn X/Y cho khít khung của mẫu (khớp khung, không khớp gốc).
- `VeKhoiHk.cs` + sửa `VeHk.cs`: `TT_HkVePhu` gọi thêm vẽ khối (cả cách làm bấm tay cũng ra block); XData `hkphu=<hệ>`, `khoi=<vai trò>`, `co=<cỡ lúc vẽ>`, `nut=<số>`; ống và phụ kiện layer mới `PCCC_TT_HK_ONG` (30, 0,35), van `PCCC_TT_HK_VAN`. Quạt, miệng: đổi vòng tròn / khung thành `HK_QUAT`, `HK_MIENG` mang dấu `hk=quat|mieng` như cũ (không xoá khi vẽ lại, người dùng kéo được).
- Sửa `QuetHk.TT_HkDoc`: `HK_ONG` có `Rong` khác `co` ⇒ thêm một `NhanHk` ở giữa block (Goc = góc block, Cao giữ nguyên) để `DungTuyenHk` coi là cỡ sửa tay; block có dấu `khoi`: vị trí = điểm chèn, KHÔNG dùng `TT_HkTam` (khung gồm nét ẩn); miệng lấy cỡ từ tham số, block tĩnh thì từ `co`. `TT_HkLoai` không nhận khối `hkphu`.
- `build.bat` chép `ONG_GIO.dwg` vào bundle **[KS2]**.

**N3, lệnh, trang, spec:**
- `TuDongHk.cs`: `PCCC_TT_HK_TUDONG` (`GetPoint` + `GetCorner`), lõi `static string TT_HkTuDong(Document doc, Extents2d cua, Dictionary<string,string> ghiDe)` trả JSON; nút, lệnh và spec cùng gọi hàm này. Bước: vùng `PCCC_VUNG` trong cửa sổ, không có thì bộ nhận vùng **[KS1]** ⇒ gộp hành lang vòng (`TT_HkThemVung`, `TT_HkGop`) ⇒ tên (`TT_HkTenPhong`) ⇒ cụm tầng (hộp nới 5 m, chữ "MẶT BẰNG TẦNG n" gần nhất, không có thì đánh số trái sang phải) ⇒ `PhanLoaiHk` ⇒ `TachHeHk` ⇒ từng hệ: nạp phiên, B cửa **[KS1]** (không đọc được: 0,9 m + cảnh báo), chọn quạt, `DeXuat`, vẽ, HTML, Excel, `LuuHe` ⇒ bảng tổng hợp. Bảng đặt dưới mép dưới cửa sổ quét 2 m, các hệ cạnh nhau. Chạy lại: thay hệ cùng tên còn dấu `may=1`; hệ có nét người dùng sửa thì giữ dấu, cảnh báo.
- `TrangHutKhoi.cs`: nút "Tự động từ vùng", hộp chọn hệ (gọi `MoHe`), lưới vùng bật tắt + lý do, nút "Thay block" mở `BangThayBlockHk.cs` (9 vai trò có ảnh, "Lấy block trên bản vẽ thay", "Trả về mẫu").
- `Spec.cs` một thao tác `hut_khoi` {cua_so, dat} **[KS2]**; `DS_LENH`, `PackageContents.xml`, bảng lệnh, `13_HUT_KHOI.md`, skill.

## 4. `PhuKienHk.Dung`
Nút 0 = quạt; đoạn i nối nút i về `Cha`, cỡ `Nut[i].Rong/Cao`. Hướng khí = từ con về cha. Góc rẽ: `t.GocRe(con)`.
1. Mỗi nút k ≠ 0, theo số con:
   - 0 con: đầu ống, kéo dài quá tâm miệng = nửa miệng theo tim + 100.
   - 1 con, góc < 5°: đi thẳng; khác cỡ ⇒ `HK_CON` nằm TRƯỚC nút (phía con), mép sau cách nút = nửa miệng + 100 (nút có miệng) hoặc 0. `Dai` = max(300; 1,5·chênh rộng) bội 50, không quá 60 % đoạn.
   - 1 con, góc 90 ± 2 hoặc 45 ± 2: `HK_CO` cỡ của con, `Kieu` theo `HK_R` (0 = Vat); cỡ đổi thì `HK_CON` ngay SAU co. `HK_R` khác 0 và 1: vẽ hình r/W = 1, ghi lưu ý (số tính vẫn theo `HK_R`).
   - 2 con: một thẳng (cùng luật "thang" của `CotApHk.DungDong`) + một nhánh 90 ± 2 ⇒ `HK_TE`; hai con đối đầu, không con nào thẳng ⇒ `HK_CHAC`.
   - 3 con: thẳng + hai nhánh đối nhau ⇒ `HK_THAP`. Nhánh nhỏ hơn thì `RongN` lấy lớn, thêm `HK_CON` ở nhánh nhỏ.
   - Còn lại (góc lẻ, chân không đủ chỗ): nét thường, lưu ý một câu gom số chỗ.
2. Nút 0: `HK_QUAT` xoay theo đoạn vào có Q lớn nhất, `Rong/Cao` = cỡ ống xả; `Kieu` = Truc dung, trừ khi chọn ở tường ngoài ⇒ Quat. Ống vào cắt ở mép chữ nhật.
3. Ống thẳng: chiều dài đoạn trừ chân hai đầu (chân lấy từ `doKhoi`, null thì bảng mục 1); còn > 1 mm thì vẽ; âm ⇒ lưu ý.
4. Van: `HK_NVAN` ≥ 1 ⇒ một `HK_VAN` Loai MFD trên đoạn cuối, cách mép trục 300; thiếu chỗ thì giữa đoạn. Nhiều hơn 1: lưu ý "tự đặt thêm".
Bất biến để thử: tổng (ống + chân + côn) trên mỗi đoạn = L ± 1 mm; đếm phụ kiện khớp dòng `PhuKien` của bảng cột áp; xoay, lật, dời gốc cho cùng tập khối.

## 5. Ca thử
Lõi `Thu13_TuDong.cs` (ca a tới k của KS3, tách hệ, chọn quạt), `Thu13_PhuKien.cs` (mỗi loại nút + bất biến). CAD nhóm `hk`: một cửa sổ hai "tầng" ⇒ hai hệ; đổi `Rong` một `HK_ONG` rồi quét lại ⇒ cỡ, H đổi; thay `HK_CO` bằng block tĩnh rồi trả mẫu; spec ra cùng JSON với lệnh. Trang: nút, hộp hệ, bảng thay block.

## 6. Chia việc
Commit gốc: mục 2 + `ONG_GIO.dwg`. Ba nhóm N1, N2, N3 song song, mỗi nhóm một worktree cắt từ commit gốc, agent không commit, không chạy accoreconsole. N3 viết theo chữ ký ở đây, ghép sau N1, N2. File chạm chung: `VeHk.cs`, `QuetHk.cs` chỉ N2; `LenhHutKhoi.cs`, `TrangHutKhoi.cs` chỉ N3; `PhienHutKhoi.cs`, `ThamSoHk.cs` chỉ N1.
