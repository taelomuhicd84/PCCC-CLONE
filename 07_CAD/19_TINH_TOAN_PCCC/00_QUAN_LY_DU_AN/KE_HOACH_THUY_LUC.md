# KẾ HOẠCH THỦY LỰC + SƠ ĐỒ KHÔNG GIAN — đợt 1 (`19_TINH_TOAN_PCCC/10_THUY_LUC`)

Kiến trúc sư viết 07/12/2026. Nguồn: khảo sát F, G, E (đã đọc), D, H, nguyên văn TCVN 7336:2021, khuôn tri thức, lõi TS.
Mã viết trong worktree riêng, đường dẫn và nhánh của từng máy ghi ở `TIEN_DO.md`; các đường dẫn `…/worktrees/tinh-toan-pccc` trong file này là của máy HP.

**TIẾN TRÌNH VIẾT FILE NÀY** (cập nhật mỗi khi xong một mục):
- [x] Đọc khảo sát F, G, E
- [x] Đọc D, H, TCVN 7336 nguyên văn, QCVN 10 PL H, khuôn tri thức, lõi TS, mã plugin (xác nhận chữ ký hàm, build.bat, kiem_lien_ket.py, grep trùng tên)
- [x] Mục 1 · [x] Mục 2 · [x] Mục 3 · [x] Mục 4 · [x] Mục 5 · [x] Mục 6 · [x] Mục 7 · [x] Mục 8 · [x] Mục 9
- [x] Bản sửa 2 (07/12): xử lý 3 phản biện `pb-tieu-chuan`, `pb-cad-csharp`, `pb-day-du` — nhật ký mục 10 (bảng PB); chỗ đổi ghi "(PB …)" để tra ngược
- [x] Bản sửa 3 (08/12): bộ giải 3 dạng (cây · B.2.12 vòng đơn · GIẢI MẠNG toàn cục GGA) thay đặc tính dạng bảng; nhập tầng / khung / gốc trong HỘP THOẠI (lệnh `PCCC_TT_TANG`); mục 10 đủ

## Mục lục
1. Phạm vi đợt 1 + luồng người dùng trong AutoCAD — XONG
2. Cây thư mục + danh sách file — XONG
3. Hợp đồng giao diện (chữ ký C# 5) — XONG
4. Thuật toán chi tiết — XONG
5. Sơ đồ không gian (trục đo 2D + khung xem 3D) — XONG
6. Dữ liệu + tri thức — XONG
7. Kiểm thử — XONG
8. Chia việc W1..W6 — XONG
9. Rủi ro, tích hợp file chung để sau, điểm cần hỏi người dùng — XONG
10. Nhật ký phản biện 07/12 — XONG

---

## 1. Phạm vi đợt 1 + luồng người dùng

### 1.1 Làm / không làm
| Làm (đợt 1) | Không làm (để sau, ghi lý do) |
|---|---|
| Sprinkler nước TCVN 7336:2021 PL B, BA dạng (mục 4.3): **cây** (nhánh cụt đối xứng, bất đối xứng, một phía); **vòng đơn B.2.12** (50 % mỗi nửa, quy ước [KBT:22]: vùng nối vòng ở MỘT hoặc NHIỀU điểm ⇒ cung cụt + hai nửa ½ Q, vòng chuyển tiếp); **mọi cấu hình khác** (hàng nối cả hai nhánh vòng — Hình B.1 C, lưới, khối nhiều vòng: mỗi tầng một vòng + 2 ống đứng nối, nhiều cao độ) ⇒ GIẢI MẠNG toàn cục (cân bằng nút GGA, cùng công thức PL B); NHIỀU TẦNG tự nối ống đứng | Hazen-Williams (quyết định 1); Hardy-Cross (thay bằng GGA); chia ½ Q theo quy ước cho khối NHIỀU vòng (giải mạng cho phân lưu thật — hỏi 9.3 #14) |
| Họng nước vách tường QCVN 10:2025 PL H (H.5–H.7, H.2.2, H.2.3, H.2.7, H.2.9, H.2.11, H.2.12, H.2.15) chung / riêng mạch | Foam, pre-action, drencher chi tiết (quyết định 10); kho giá kệ > 5,5 m; H.2.6 áp THỦY TĨNH (cần đường đặc tính bơm tại Q = 0 — chỉ kiểm cận trên ở điểm làm việc, K17) |
| Bơm: PB theo B.3.9, Qbơm B.3.8 (+ QBmin quy tắc người dùng), bể B.3.15–16 + H.2.9; NHIỀU PHƯƠNG ÁN (nhóm / vùng khác nhau, [KBT:58]) ⇒ bơm lấy max Q, max PB | Kiểm 150 %/65 %/140 % đường đặc tính bơm ở chế độ bản vẽ (CHƯA CÓ NGUYÊN VĂN, chỉ hiện ở chế độ lõi TS như web) |
| Nhóm 5–7 phòng cao > 10 m: tự tăng 10 % mỗi 2 m (Bảng 2 CT3, cách làm tròn chờ chốt); nhóm 2 tải trọng cháy cao × 1,5 / 2,5 (Phụ lục A CT4) | |
| Chế độ TÍNH NHANH không bản vẽ = chép nguyên lõi `thuy_luc.ts` sang C# (F1–F19), 15 ca vàng khớp web | Đọc chữ cote BOP/+x.xxx gần ống (mơ hồ tương đối/tuyệt đối), mái dốc + 2 kiểu treo ống, mặt cắt (quyết định 7) |
| Quét bản vẽ: ống (layer / chữ DN / XData), đầu phun (mã thiết bị / tên block / XData K), marker ống đứng, tủ HVT; dựng đồ thị (gộp nút, tách chữ T, gắn đầu phun) | Block lồng nhiều cấp, Xref (chỉ đếm và cảnh báo), OCR catalogue, op MCP (quyết định 10) |
| Vùng tính: đa giác người dùng HOẶC tự chọn theo C07; đầu chủ đạo tự xác định (đầu bất lợi nhất) | Sơ đồ cho chế độ tính nhanh (không có hình học) |
| Hộp thoại nhập: lưới tham số, MỖI DÒNG có nút ?; xem lại số quét trước khi tính; bảng NÚT / ĐOẠN / TỔNG tô màu | Sửa file chung 07_CAD (mục 9.2, một commit riêng sau) |
| Sơ đồ không gian = TRỤC ĐO XIÊN 2D vẽ lên CAD ở điểm người dùng chọn + bảng Table; khung XEM 3D riêng (GDI+) dùng chung mô hình | Vẽ 3D thật vào CAD (người dùng chốt 11:10: KHÔNG) |
| Thuyết minh HTML 1 file (in PDF), mỗi bước: công thức → ký hiệu + đơn vị → số thay → kết quả → căn cứ | Xuất Excel mẫu |
| Lệnh gán XData `PCCC_TT_GAN` (cao độ, DN, K, ống đứng, bỏ đoạn); lệnh nhỏ `PCCC_TT_TANG` (chọn khung + gốc một dòng của bảng tầng), `PCCC_TT_NGUON`, `PCCC_TT_VUNG` (đổi nguồn / vùng không quét lại) — đều gọi từ nút trong hộp thoại; thẻ Tầng sửa cao độ không quét lại | |

### 1.2 Luồng người dùng trong AutoCAD (chế độ THEO BẢN VẼ)
1. Gõ `PCCC_TINHTOAN` → cửa sổ không chặn (modeless) **"Tính toán PCCC"**: cột trái liệt kê hạng mục (đợt 1 chỉ "10 Thủy lực" bật), bên phải trang Thủy lực.
   Đầu trang: chọn chế độ **Theo bản vẽ** / **Tính nhanh (bảng như web)**. Thanh nút: **Quét bản vẽ · Tính · Vẽ sơ đồ + bảng · Thuyết minh · ?**.
2. **Nhập tầng TRONG HỘP THOẠI (cách chính — PB day-du C5, chốt 11(c))**: thẻ **Tầng** có sẵn một dòng "Tầng 1" (khung = cả bản vẽ, gốc (0,0), cao sàn 0,
   cao tim ống **Thiếu** — cam). Lưới: Tên | Cao sàn | Cao tim ống | Khung | Gốc | nút **Chọn trên bản vẽ…** | **?**; nút **Thêm tầng**, **Xoá tầng**.
   "Chọn trên bản vẽ…" đặt `PhienThuyLuc.TangDangChon = i` rồi gửi `PCCC_TT_TANG` (hỏi 2 góc khung, Enter = cả bản vẽ, rồi điểm gốc = giao trục chung) ⇒ ghi dòng i của
   `PhienThuyLuc.TangNhap`, KHÔNG quét. Nút **Quét bản vẽ** (chỉ bật khi mọi dòng đủ cao tim ống): đặt `PhienThuyLuc.TuHopThoai = true` rồi gửi `PCCC_TT_THUYLUC`
   ⇒ lệnh dùng bảng tầng, KHÔNG hỏi gì, nguồn = tự chọn, vùng = TuDong (đổi sau bằng nút **Nguồn…**, **Vùng…** ngay trong hộp thoại).
   **Dòng lệnh (chỉ cho .scr / accoreconsole, hoặc người quen gõ)**: gõ thẳng `PCCC_TT_THUYLUC` khi `TuHopThoai = false` ⇒ hỏi tuần tự 7 câu dưới (mọi câu trả lời gõ được
   trong .scr; phiên cùng bản vẽ đã có lần quét trước ⇒ mỗi dấu nhắc có mặc định = câu trả lời lần trước, Enter = giữ); kết quả ghi luôn vào `TangNhap` (thẻ Tầng thấy lại):
   1. `Tầng 1 - góc thứ nhất khung quét <Enter = cả bản vẽ | giữ>:` (Enter lần đầu ⇒ một tầng = cả ModelSpace, gốc (0,0), cao độ sàn 0). UCS khác World ⇒ CanhBao "đặt UCS World" (khung lấy hộp bao WCS của 4 góc).
   2. `Góc đối diện:` · `Điểm gốc tầng (giao trục chung mọi tầng) <góc dưới trái khung>:`
   3. `Cao độ sàn tầng (m) <0 | bắt buộc từ tầng 2>:` · `Cao độ tim ống so với sàn (m) <giá trị tầng trước | bắt buộc ở tầng 1>:` (số kiểu VN: "3,5"; ngoài miền ThamSo ⇒ hỏi lại kèm gợi ý "có phải 3,2?").
   4. `Thêm tầng [Co/Khong] <Khong>:` (Co ⇒ lặp 1–3 cho tầng kế).
   5. `Điểm nguồn cấp sprinkler (cụm van / chân trục) <Enter = tự chọn>:` (tự chọn: block cụm van `SPR_VAN_BD`/`SPR_CTDC` chạm mạng, không có ⇒ đầu ống DN lớn nhất).
   6. `Điểm nguồn mạch họng riêng <Enter = tự chọn>:` (luôn hỏi để .scr cố định; chỉ dùng cho tủ nằm ở thành phần KHÔNG nối nguồn sprinkler — PB tieu-chuan N17).
   7. `Vùng tính [Tudong/Dagiac/Chon] <Tudong>:` — DaGiac: bấm các đỉnh, Enter kết thúc; Chon: chọn một polyline kín. Đa giác phải nằm trong khung một tầng.
   Đổi riêng nguồn / vùng sau đó KHÔNG cần quét lại: `PCCC_TT_NGUON` (hỏi 5–6) và `PCCC_TT_VUNG` (hỏi 7), hoặc nút **Nguồn…**, **Vùng…** trên trang (gửi hai lệnh đó).
   Lệnh đọc ModelSpace theo hộp khung (không dùng Editor selection ⇒ chạy được trong accoreconsole), dựng đồ thị, lưu vào `PhienThuyLuc`, rồi
   gọi `TT_MoUi("10")` (phản chiếu sang UI.dll). Không có UI.dll (accoreconsole) ⇒ tính luôn với tham số mặc định + file ghi đè (mục 7.3), in một dòng
   `[TKPCCC_TT] KQ {json}` và đường dẫn thuyết minh.
3. Cửa sổ hiện lại dữ liệu quét: thẻ **Số quét được** (theo tầng: số đầu phun theo nguồn nhận, số đoạn, tổng m theo DN, đoạn thiếu DN, đầu không nối ống,
   phần mạng không nối nguồn, ống đứng đã nối, Xref/ block lồng / MINSERT / block chứa đầu phun bỏ qua), thẻ **Tầng** (bước 2; sau quét: sửa cao độ ⇒ `SuaTang` dựng lại
   mạng KHÔNG quét lại; đổi khung / gốc / thêm tầng ⇒ nút Quét sáng lên "cần quét lại"), dòng **Nguồn** và **Vùng** đầu thẻ Tham số (giá trị hiện tại + nút Nguồn…, Vùng…), thẻ **Tham số** (lưới: Tên | Ký hiệu | Giá trị | Đơn vị | Nguồn | **?**),
   thẻ **Đoạn ống** (sửa DN cho đoạn thiếu / DN đoán, đoạn tô cam; gồm cả ống đứng, nhánh họng), thẻ **Ống theo DN** (mỗi DN có trong mạng: chọn hàng Bảng B.2 OD × dày, mặc định `mac_dinh`; DN không có ở loại đã chọn ⇒ hàng loại kia, tô cam), thẻ **Về bơm** (số trục cấp 1 | 2 + các đoạn từ nguồn về bơm: DN, L, cả Q, hút), thẻ **Kết quả** (bảng NÚT, ĐOẠN, TỔNG tô
   màu ĐẠT / CẢNH BÁO / KHÔNG ĐẠT; nút **Lưu phương án** + bảng PHƯƠNG ÁN "bơm chọn = max"), thẻ **3D** (khung xem xoay / zoom / pan, màu theo DN, số nút / đoạn trùng bảng; nhấp nút / đoạn ⇒ hiện P, Q, z, DN, v và tô dòng bảng).
   Cột Nguồn: **Bản vẽ** (xanh) / **Nhập** (trắng) / **Mặc định** (xám, kèm căn cứ) / **Thiếu** (cam, không cho tính); ô ngoài miền (Min/Max) tô đỏ.
   Nút **?** MỖI DÒNG của MỌI lưới (tham số, tầng, đoạn ống, ống theo DN, về bơm, số quét; lưới tính nhanh) mở cửa sổ trợ giúp (WebBrowser) hiện `01_TRI_THUC_TINH/10_THUY_LUC.md`
   cuộn tới đúng dòng mã của tham số / lưới đó; nút **?** đầu trang mở cả file.
4. **Tính** (`BanQuyen.ChoChay()` trước): đọc tham số → `DauVaoMang` → (vùng tự động: tăng n theo C07) → `GiaiMang.Giai` → hiện kết quả + 3D.
   **Lưu phương án** (tên, nhóm, vùng) giữ kết quả; đổi nhóm / vùng rồi Tính lại; bảng PHƯƠNG ÁN lấy Qbom max, PB max ([KBT:58]).
5. **Vẽ sơ đồ + bảng** gửi `PCCC_TT_SODOKG`: `Điểm đặt sơ đồ (góc dưới trái):` → xoá sơ đồ cũ CÙNG phương án (XData `pa=<tên>`) → vẽ trục đo xiên của toàn mạng đã quét
   (nhiều tầng: mỗi tầng nâng thêm `TL_SD_TACH_TANG` để không chồng hình)
   (phần tính tô đậm + đánh số nút / đoạn TRÙNG bảng, vùng tính khoanh nét đứt + ghi Stt, n tại đầu chủ đạo (B.1.8), đầu phun ký hiệu 5 nét, nguồn, bơm) +
   3 bảng `Table` NÚT / ĐOẠN / TỔNG bên phải. In `[TKPCCC_TT] SODO ve=.. xoa=.. nut=.. doan=..`.
6. **Thuyết minh**: ghi `<thư mục DWG>\TKPCCC_TinhToan\THUY_LUC_<yyyyMMdd_HHmm>.html` (DWG chưa lưu ⇒ `%TEMP%`), mở bằng trình duyệt; HTML có ảnh trục đo PNG
   base64, in ra PDF được (CSS in A4).
7. Gán dữ liệu khi bản vẽ thiếu: `PCCC_TT_GAN` → chọn đối tượng → `[Caodo/Dn/K/Ongdung/Bo/Xoa]` (chỉ hoa chữ ĐẦU ⇒ chữ tắt C/D/K/O/B/X không trùng — PB cad G5) → giá trị (vd `3,2` = cao độ so với SÀN tầng; `50`; `5,6gpm` | `80lpm` | `4,25`
   (không ghi đơn vị = dạng lõi q = K√P, l/(s·MPa^0,5)); `OngDung` = tên ống đứng, vd `OD1`; `Bo` không hỏi giá trị; `Xoa` xoá mọi dữ liệu đã gán).

### 1.3 Luồng chế độ TÍNH NHANH (không bản vẽ)
Lưới số liệu như web (`SoLieuTs`: K + đơn vị, q1, Q_min, Z, PH, Q ngoài, nhóm, S, Stt, n, i_min, đối xứng / một phía / mạng vòng-cụt, họng) + 4 lưới đoạn
(nhánh trái, nhánh phải, ống chính, vòng: DN | L | KT ghi đè | cả Q) + lưới sơ bộ (`MatBangTs`). Nút: **Tính · q1 đạt Qmin · Tối ưu DN · Chọn số đầu ·
Sơ bộ từ mặt bằng · Thuyết minh · ?**. Kết quả hiện như web (Qsp, PJ, PB, PB_m, Qbơm, bể, vMax, cảnh báo nguyên văn chuỗi TS) + bảng hàng + thuyết minh.
Số khớp web đến 1e-6 tương đối (ca vàng F mục 2) khi tắt `TS_SUA_R4`. Mỗi dòng mọi lưới có nút **?**. Dải ghi chú cố định đầu trang + mục đầu thuyết minh (PB day-du N6):
"Tính nhanh = lõi web (Excel mẫu), trừ số mét: 1 MPa = 100 m như chế độ bản vẽ (web 101,972 ⇒ lệch ≈ 2 %; ĐỔI 18/12 theo 9.3 #5). Khác chế độ bản vẽ ở: cục bộ 20 % trên (PJ − P1); [chỉ khi tắt Sửa R4:] cộng P_van, bể 60 phút + ngoài nhà 2 h,
chọn số đầu Ω = 12/9 cố định" — kèm căn cứ B.3.13, B.3.15, H.1.3.3.

---

## 2. Cây thư mục + danh sách file

Gốc mã: `07_CAD/.claude/worktrees/tinh-toan-pccc/07_CAD/19_TINH_TOAN_PCCC/` (viết tắt `19/`). `build.bat` và `chay_thu.ps1` tự gom `19/05_NEN_TANG_TINH/{cad,ui}`
và `19/10_THUY_LUC/{cad,ui}` (cấp 2 `??_*\??_*`); không tạo cấp 3; KHÔNG đặt thư mục `cad/` hay `ui/` trong `04_KIEM_THU_TINH/` (sẽ bị gom vào DLL).
Cột Loại: **Thuần** = không chứa chữ `Autodesk` ở bất kỳ đâu trong file (kể cả chú thích), không gọi `Lenh`, chỉ dùng `System`, `System.Core`, `System.Drawing`,
`System.Web.Extensions` ⇒ biên dịch được vào exe thử ngoài AutoCAD; **CAD** = `partial class Lenh`, chỉ `acdbmgd` + `accoremgd`; **UI** = vào `TKPCCC.UI.dll`.
Chủ = mã việc ở mục 8; mỗi việc CHỈ sửa file của mình.

```
19_TINH_TOAN_PCCC/
├─ 01_TRI_THUC_TINH/10_THUY_LUC.md        nội dung nút ? + nguồn công thức + ca tính tay (W6)
├─ 02_LUAT_TINH/LUAT.md                   phép tính ↔ điều khoản ↔ file nguyên văn ↔ tiêu chí (W6)
├─ 03_DU_LIEU_TINH/thuy_luc_7336.json     Bảng 1, 2, 3, B.1, B.2, B.3, H.5, H.6, H.7, đổi K, quy ước quét (W6)
├─ 04_KIEM_THU_TINH/                      thu_tinh_toan.ps1 · bien_dich_thu.ps1 · thu_cad_tinh.ps1 · Thu*.cs · ThuCadTinh.cs · ca/*.json
├─ 05_NEN_TANG_TINH/
│  ├─ cad/   SoVn · SoTinh · MdHtml · ThuyetMinhHtml · TimDuLieu · MoHinh3D · VeGdi (thuần) · KhungCad (CAD)
│  └─ ui/    CuaSoTinhToan · CuaSoTroGiup · LuoiThamSo · LuoiKetQua · KhungXem3D
└─ 10_THUY_LUC/
   ├─ cad/   Bang7336 · KieuTs · LoiTs · ThamSoTs · ThamSoTl · TrinhBayTs · MangOng · DungDoThi · DacTinh · GiaiLuoi · VungTinh · GiaiMang · HongBom ·
   │         TrinhBayTl · MoHinhThuyLuc · PhienThuyLuc (thuần) · QuetMangOng · LenhThuyLuc · VeSoDoKg (CAD)
   └─ ui/    TrangThuyLuc · TrangTinhNhanh
```

| File | Mục đích | Loại | Chủ |
|---|---|---|---|
| `05_NEN_TANG_TINH/cad/SoVn.cs` | `SoVn`: đọc số người dùng nhập (= `docSoVN` của repo), đọc số cote trên bản vẽ, viết số kiểu VN; `ChuVn`: bỏ dấu, slug | Thuần | W1 |
| `05_NEN_TANG_TINH/cad/SoTinh.cs` | `NguonSo`, `MucDat`, `ThamSo`, `BuocTinh`, `PhepKiem`, `BangKq`, `SoTinh` (sổ bước tính dùng chung mọi hạng mục) | Thuần | W1 |
| `05_NEN_TANG_TINH/cad/MdHtml.cs` | md → HTML (tiêu đề có id, hàng bảng có id `r-<mã>` cho nút ?), CSS chung | Thuần | W1 |
| `05_NEN_TANG_TINH/cad/ThuyetMinhHtml.cs` | `SoTinh` → HTML MỘT file (ảnh PNG base64, CSS in A4), ghi file vào thư mục kết quả | Thuần | W1 |
| `05_NEN_TANG_TINH/cad/TimDuLieu.cs` | `TimDuLieu` (env `TKPCCC_TT_DIR` → `tinh_toan\` cạnh DLL → repo qua `nguon_vat_tu.txt` → đi ngược thư mục DLL), `DocJson` (JavaScriptSerializer) | Thuần | W1 |
| `05_NEN_TANG_TINH/cad/MoHinh3D.cs` | mô hình 3D chung (`Net3`, `KyHieu3`, `Nhan3`, `VungDaGiac3`, `MoHinh3D`), hình ký hiệu 5 nét, `PhepChieu` (trục đo xiên + xoay trực giao) | Thuần | W1 |
| `05_NEN_TANG_TINH/cad/VeGdi.cs` | vẽ `MoHinh3D` lên `Graphics` (khung xem 3D) và ra PNG (thuyết minh) | Thuần | W1 |
| `05_NEN_TANG_TINH/cad/KhungCad.cs` | `partial class Lenh`, thành viên `TT_*`: XData app `TKPCCC_TT`, xoá theo dấu, vẽ `Table` từ `BangKq`, hỏi khung / số VN / từ khoá, mở UI bằng phản chiếu, thư mục kết quả | CAD | W1 |
| `05_NEN_TANG_TINH/ui/CuaSoTinhToan.cs` | Form không chặn "Tính toán PCCC" (cột trái hạng mục, phải trang), `ITrangTinh`, bảng hạng mục, lớp lệnh `PCCC_TINHTOAN` + BẮT BUỘC `[assembly: CommandClass(typeof(TKPCCC.TinhToan.LenhTinhToanUi))]` (xem 3.3) | UI | W1 |
| `05_NEN_TANG_TINH/ui/CuaSoTroGiup.cs` | cửa sổ nút ? (WebBrowser, nạp md → HTML, cuộn tới neo) | UI | W1 |
| `05_NEN_TANG_TINH/ui/LuoiThamSo.cs` | UserControl lưới tham số: Tên · Ký hiệu · Giá trị · Đơn vị · Nguồn · ?, tô màu theo nguồn | UI | W1 |
| `05_NEN_TANG_TINH/ui/LuoiKetQua.cs` | UserControl hiện `BangKq` / danh sách `PhepKiem` tô màu ĐẠT / CẢNH BÁO / KHÔNG ĐẠT | UI | W1 |
| `05_NEN_TANG_TINH/ui/KhungXem3D.cs` | Panel xoay (chuột trái), dịch (chuột phải/giữa), zoom (cuộn), nhấp đúp = vừa khung, nút "Trục đo xiên"; vẽ bằng `VeGdi` | UI | W5 |
| `10_THUY_LUC/cad/Bang7336.cs` | `HangB1`, `HangH7`, `HangH56`, `ThongSoBang`, `Bang7336` (nạp `thuy_luc_7336.json`, tra Bảng 1/2/3, B.1, B.2, B.3, H.7, Kp vòi, đổi K). `HangB2` KHÔNG khai ở đây: ở `MangOng.cs` (W3), Bang7336 chỉ dùng | Thuần | W2 |
| `10_THUY_LUC/cad/KieuTs.cs` | CHỈ kiểu dữ liệu `Ts*` của mục 3.5 (trường + `SaoChep`), viết ở bước 0 để W3 dùng ngay | Thuần | W2 |
| `10_THUY_LUC/cad/LoiTs.cs` | chép lõi `thuy_luc.ts` F1–F19 (chế độ mẫu Excel) — chỉ lớp `LoiTs` | Thuần | W2 |
| `10_THUY_LUC/cad/ThamSoTs.cs` | lưới tham số chế độ tính nhanh ↔ `TsSoLieu` / `TsMatBang` | Thuần | W2 |
| `10_THUY_LUC/cad/ThamSoTl.cs` | lưới tham số chế độ bản vẽ (mã `TL_*` mục 3.9) ↔ `DauVaoMang`, tra lại bảng khi đổi nhóm / họng, đọc file ghi đè | Thuần | W2 |
| `10_THUY_LUC/cad/TrinhBayTs.cs` | `TsKetQua` → `SoTinh` (bước, bảng hàng, cảnh báo → phép kiểm) | Thuần | W2 |
| `10_THUY_LUC/cad/MangOng.cs` | **hợp đồng dữ liệu** thủy lực: chép NGUYÊN khối mã mục 3.4 (dữ liệu thô quét, đồ thị, `DauVaoMang`, `KetQuaMang`) | Thuần | W3 |
| `10_THUY_LUC/cad/DungDoThi.cs` | `DuLieuQuet` → `MangOng`: gộp nút, tách chữ T, gắn đầu phun / họng, chữ DN + lan DN, ống đứng nhiều tầng, nguồn | Thuần | W3 |
| `10_THUY_LUC/cad/DacTinh.cs` | đặc tính nhánh `Q(P)` dạng ĐÓNG (B.2.10–B.2.11, cùng P0) — kiểm chéo + trình bày (mục 4.4) | Thuần | W3 |
| `10_THUY_LUC/cad/GiaiLuoi.cs` | `LuoiCon`, `KqLuoi`, `GiaiLuoi`: giải mạng toàn cục GGA (Todini–Pilati) áp nguồn cố định + tìm áp nguồn theo q1 (mục 4.4) | Thuần | W3 |
| `10_THUY_LUC/cad/VungTinh.cs` | vùng tính: thứ tự C07 (TuDong), đầu trong đa giác, bao phủ + diện tích, đầu xa nhất | Thuần | W3 |
| `10_THUY_LUC/cad/GiaiMang.cs` | bộ giải: tỉa mạng, khối vòng, phân dạng (cây / B.2.12 / giải mạng), gọi `GiaiLuoi`, vòng B.2.12, đường về nguồn + họng, kiểm | Thuần | W3 |
| `10_THUY_LUC/cad/HongBom.cs` | công thức họng (PVT), P_H, PB (B.3.9), cục bộ (B.3.12/13), Q bơm (B.3.8), bể (B.3.15–16, H.2.9) | Thuần | W3 |
| `10_THUY_LUC/cad/TrinhBayTl.cs` | `KetQuaMang` → `SoTinh`: bước tính, bảng NÚT / ĐOẠN / TỔNG, phép kiểm | Thuần | W3 |
| `10_THUY_LUC/cad/MoHinhThuyLuc.cs` | `MangOng` + `KetQuaMang` → `MoHinh3D` (layer, màu theo DN, nhãn nút trùng bảng, vùng tính) | Thuần | W3 |
| `10_THUY_LUC/cad/PhienThuyLuc.cs` | trạng thái phiên (dữ liệu quét, tham số, kết quả) + điều phối `Tinh()`, thuyết minh, dòng KQ JSON | Thuần | W4 |
| `10_THUY_LUC/cad/QuetMangOng.cs` | `TT_QuetMangOng`: đọc ModelSpace theo khung tầng → `DuLieuQuet` | CAD | W4 |
| `10_THUY_LUC/cad/LenhThuyLuc.cs` | lệnh `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG` | CAD | W4 |
| `10_THUY_LUC/cad/VeSoDoKg.cs` | lệnh `PCCC_TT_SODOKG`: trục đo xiên + 3 `Table`, xoá bản cũ | CAD | W4 |
| `10_THUY_LUC/ui/TrangThuyLuc.cs` | trang hạng mục 10 (`ITrangTinh`): chọn chế độ, thanh nút, thẻ Số quét · Tham số · Đoạn ống · Ống theo DN · Về bơm · Kết quả · 3D, hộp chọn dòng H.5/H.6 | UI | W5 |
| `10_THUY_LUC/ui/TrangTinhNhanh.cs` | chế độ tính nhanh: lưới số liệu + 4 lưới đoạn + lưới sơ bộ + kết quả như web | UI | W5 |
| `01_TRI_THUC_TINH/10_THUY_LUC.md` | theo khuôn `00_MAU_TRI_THUC.md`; bảng mục 3 có cột Mã = mã `TL_*`/`TS_*` (neo nút ?) | md | W6 |
| `02_LUAT_TINH/LUAT.md` | bảng phép kiểm thủy lực ↔ điều khoản ↔ file:dòng nguyên văn ↔ mức (KHÔNG ĐẠT / CẢNH BÁO) | md | W6 |
| `03_DU_LIEU_TINH/thuy_luc_7336.json` | lược đồ mục 6.1, mỗi dòng có `nguon` (file:dòng) + `nguyen_van` (chép đúng dòng của file tri thức) | JSON | W6 |
| `04_KIEM_THU_TINH/thu_tinh_toan.ps1` | `[-PhepTinh NN] [-Chi a,b,…] [-Thu Thu10_X]` (`-Chi`: chỉ các file thuần tên đó; `-Thu`: chỉ các file thử đó, LUÔN kèm `Thu<NN>_CaMau.cs` nếu có; in danh sách file bị loại vì chứa `Autodesk`; exe ở `%TEMP%\tkpccc_tt_<guid>\` — hai agent chạy song song không đè nhau, và exe không nằm dưới worktree): gom file thuần của `05` + `NN_*` (lọc file không chứa `Autodesk`) + `ThuChung.cs` + `Thu05_*.cs` + `Thu<NN>_*.cs` → csc exe → chạy; đặt `TKPCCC_TT_DIR` = `19/` | ps1 | W1 |
| `04_KIEM_THU_TINH/bien_dich_thu.ps1` | biên dịch CẢ plugin của worktree (glob như `build.bat`, KỂ CẢ `05_NEN_TANG\chung\HangDoi.cs` như `build.bat` và `chay_thu.ps1:20`) ra `%TEMP%\tkpccc_tt_<guid>\` (không chạm bundle), chép `vat_tu.json`, `ong_nhanh_dn.json`, `ky_hieu.json`, ghi `nguon_vat_tu.txt`; in `OK <thư mục>` | ps1 | W1 |
| `04_KIEM_THU_TINH/ThuChung.cs` | `ThuKiem` (in `DAT`/`LOI`), `Main` gọi mọi lớp `Thu*` có `public static void Chay(ThuKiem k)` bằng phản chiếu, in `TAT CA DAT` hoặc `CO n LOI`, exit 1 khi lỗi | Thuần | W1 |
| `04_KIEM_THU_TINH/Thu05_Khung.cs` | ca khung (mục 7.1) | Thuần | W1 |
| `04_KIEM_THU_TINH/Thu10_CaMau.cs` | `static class CaMau { TsSoLieu Mau(); Goc(); KhoLanh(); }` — số liệu F mục 2.1 dùng chung cho Thu10_LoiTs và Thu10_MangOng (viết ở bước 0). Lớp phụ khác của mỗi file thử BẮT BUỘC lồng trong lớp `Thu*` của file đó (tránh CS0101 khi `-PhepTinh 10` gom mọi `Thu10_*.cs`) | Thuần | W2 |
| `04_KIEM_THU_TINH/Thu10_LoiTs.cs` | 15 ca vàng TS + bảng tra + JSON nguyên văn + tham số (mục 7.2) | Thuần | W2 |
| `04_KIEM_THU_TINH/Thu10_MangOng.cs` | ca đồ thị, giải, vùng, họng, bơm, mô hình 3D (mục 7.3) | Thuần | W3 |
| `04_KIEM_THU_TINH/thu_cad_tinh.ps1`, `ThuCadTinh.cs`, `ca/*.json` | accoreconsole: DLL thử riêng (lệnh `THU_TT_DUNG` dựng bản vẽ thử bằng mã) → quét → tính → vẽ sơ đồ → đọc dòng `[TKPCCC_TT]` (mục 7.4); `ca/*.json` = file ghi đè tham số từng ca (7.5) | ps1 + CAD (ngoài `cad/`) + JSON | W4 |

Bản đồ file cho `19/README.md`: W6 viết khối bản đồ `05_NEN_TANG_TINH/`, `10_THUY_LUC/` vào `bao_cao` của mình; PHIÊN CHÍNH chép vào README ở CÂY CHÍNH
(luật `19/CLAUDE.md`: sổ sách chỉ phiên chính sửa — PB cad N12). Không việc nào sửa README trong worktree.

---

## 3. Hợp đồng giao diện (chữ ký C# 5)

### 3.0 Quy ước chung (đã grep cây chính 07_CAD kể cả `20_Tinh_PCCC`, 07/12)
- Namespace: khung `TKPCCC.TinhToan`; thủy lực `TKPCCC.TinhToan.ThuyLuc`. File CAD: `namespace TKPCCC { public partial class Lenh { … } }`, MỌI thành viên mới
  bắt đầu `TT_` (chưa có thành viên `TT_` nào trong 07_CAD lẫn 20_). File CAD thêm `using TKPCCC.TinhToan; using TKPCCC.TinhToan.ThuyLuc;`.
- Lệnh: `PCCC_TINHTOAN` (ui), `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_SODOKG`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG` (cad). 20_ dùng `PCCC_TT20_*` ⇒ không trùng. Lệnh thử: `THU_TT_DUNG` (chỉ DLL thử).
- Layer: `PCCC_TT_SD_*` (sơ đồ), `PCCC_TT_ONGDUNG` (ký hiệu ống đứng người dùng vẽ). 20_: `PCCC_TT20_3D`, `PCCC_TT20_VUNG_CD`. Layer `PCCC_TT_*` không phải mã vật tư
  ⇒ `BocKhoiLuong` không đếm. Sơ đồ KHÔNG chèn block thư viện (`SPR_DAU_*`) để không bị thống kê là thiết bị thật: ký hiệu vẽ bằng Line.
  Tên layer sơ đồ viết ĐỦ dạng hằng chuỗi (`"PCCC_TT_SD_ONG_KHAC"`, `"PCCC_TT_SD_ONG_DN" + dn`): `Net3/KyHieu3/Nhan3/VungDaGiac3.Lop` = TÊN LAYER ĐỦ (PB cad N1).
- XData app `TKPCCC_TT` (plugin mới có `TKPCCC_DAM`). Mỗi bản ghi = các chuỗi 1000 dạng `khoa=giatri` (số InvariantCulture):
  gán dữ liệu: `z=3.2` (m LUÔN so với SÀN tầng, ống và đầu phun; `TL_Z_THAT` chỉ áp cho Z thật Position.Z — sửa 18/12), `dn=50`, `k=4.2549` (dạng lõi), `kt=13190` (K_T ghi đè, chỉ đặt bằng tay/script —
  quét đọc vào `DoanTho.KtGhiDe`), `dung=OD1`, `bo=1`; sơ đồ: `sodo=thuyluc` + `pa=<tên phương án>` (rỗng ⇒ `chinh`).
- Biến môi trường mới: `TKPCCC_TT_DIR` (thư mục gốc chứa `01_TRI_THUC_TINH/`, `03_DU_LIEU_TINH/`), `TKPCCC_TT_THAMSO` (file JSON ghi đè tham số, mục 7.5).
- Tên lớp đã grep không trùng: SoVn, ChuVn, ThamSo, NguonSo, MucDat, BuocTinh, PhepKiem, BangKq, SoTinh, MdHtml, ThuyetMinhHtml, TimDuLieu, DocJson, MoHinh3D,
  Net3, KyHieu3, Nhan3, VungDaGiac3, PhepChieu, VeGdi, Bang7336, HangB1, HangB2 (CHỈ ở MangOng.cs), HangH7, HangH56, ThongSoBang, Ts* (CHỈ ở KieuTs.cs), CaMau, LoiTs, ThamSoTs, ThamSoTl, TrinhBayTs, TrinhBayTl,
  TangQuet, DoanTho, DauTho, HongTho, OngDungTho, ChuTho, DuLieuQuet, LoaiNut, NutMang, DoanMang, MangOng, DauVaoMang, HongTl, DoanVeBom, KqNut, KqDoan,
  KetQuaMang, DacTinh, LuoiCon, KqLuoi, GiaiLuoi, VungTinh, GiaiMang, HongBom, MoHinhThuyLuc, PhienThuyLuc, CuaSoTinhToan, ITrangTinh, LenhTinhToanUi, CuaSoTroGiup, LuoiThamSo,
  LuoiKetQua, KhungXem3D, TrangThuyLuc, TrangTinhNhanh, ThuKiem. (`MucKiem` trùng 20_ ⇒ dùng `MucDat`.)
- Kiểm liên kết (`09_SCRIPTS/kiem_lien_ket.py`): lệnh có `CommandMethod` mà chưa khai `PackageContents.xml` chỉ là CẢNH BÁO (khai mà không có mã mới là LỖI) ⇒ đợt này
  chấp nhận ĐÚNG 8 cảnh báo lệnh: 7 lệnh mới + `THU_TT_DUNG` (phep8_9 chỉ loại `/04_KIEM_THU/`, không loại `/04_KIEM_THU_TINH/` — kiem_lien_ket.py:202).
  phep2 (kiem_lien_ket.py:89–90) bắt mọi token `BC_ SPR_ HVT_ NUOC_ BINH_ DEN_ ONG_ DAY_ CAP_ QUAT_ DIEN_ CHONG_ CUA_ BE_ HS_…` đứng sau ký tự KHÔNG phải chữ/số/`_` và
  kết thúc bằng chữ/số ⇒ trong `.cs` chỉ được viết: mã có thật trong `vat_tu.json` (`SPR_VAN_BD`, `SPR_CTDC`, `HVT_TU`, `SPR_DAU_DOWN`…), tiền tố có `_` cuối
  (`StartsWith("SPR_DAU_")` — không khớp regex), hoặc token đứng sau `_` (`"PCCC_TT_SD_ONG_KHAC"`); ghép `"PCCC_ONG_DN" + dn`. KHÔNG viết `"SPR_DAU"`, `"ONG_KHAC"`.
- C# 5: không `$""`, `?.`, `nameof`, `out var`, thành viên `=>`, khởi tạo thuộc tính tự động, tuple, `catch when`. Dùng trường công khai (field), `double.NaN` = chưa có.
  Số in / JSON: `CultureInfo.InvariantCulture`; số hiện cho người dùng: `SoVn.Viet`. File `.cs` UTF-8.
- Đơn vị trong mọi lớp thủy lực: m, MPa, l/s, mm (DN, d), l⁶/s² (KT, dùng thẳng số Bảng B.2), s²/l⁶ (A), K dạng lõi `q = K·√P` (l/(s·MPa^0,5)) = 10 × K của B.2.2.

### 3.1 Khung thuần `05_NEN_TANG_TINH/cad` (W1) — kiểu dữ liệu chép nguyên, thân hàm W1 viết
```csharp
using System; using System.Collections.Generic; using System.Drawing;
namespace TKPCCC.TinhToan
{
    // ---------- SoVn.cs ----------
    public static class SoVn
    {
        public static double DocSoNhap(string s);       // như docSoVN (04_BACKEND/shared/src/bao_gia.ts:24): "1.200"=1200, "3,5"=3,5, "1.234,5"=1234,5, "0.5"=0,5,
                                                        // "12,375"=12,375, "1 200"=1200, "5,6gpm"=5,6; không có số ⇒ NaN
        public static double DocSoCote(string s);       // chữ trên bản vẽ: "+3.500"=3,5, "-1,20"=-1,2, "±0.000"/"%%p0.000"=0, "BOP:+3.50"=3,5, "EL 12.40"=12,4,
                                                        // "1.200"=1,2 (MỘT dấu . hoặc , luôn là thập phân, không có nghìn); không có số ⇒ NaN
        public static string Viet(double x, int soLe);  // "1.234,57"; NaN ⇒ "—"
        public static string VietGon(double x, int soLe); // như Viet rồi bỏ 0 thừa: 3,500 ⇒ "3,5"; 2,000 ⇒ "2"
        public static string Inv(double x, int soLe);   // "1234.57" (InvariantCulture) cho JSON / dòng in [TKPCCC_TT]
    }
    public static class ChuVn
    {
        public static string BoDau(string s);           // "Ống Đứng" ⇒ "Ong Dung"
        public static string Slug(string s);            // BoDau, thường, ký tự ngoài [a-z0-9] ⇒ "-", gộp "-": "TL_NHOM" ⇒ "tl-nhom"
    }

    // ---------- SoTinh.cs ----------
    public enum NguonSo { BanVe, Nhap, MacDinh, Tinh, Thieu }   // màu ô: xanh / trắng / xám / xám nhạt / cam
    public enum MucDat { ThongTin, Dat, CanhBao, KhongDat }

    public class ThamSo
    {
        public string Ma;            // khoá duy nhất (mục 3.9), = cột Mã bảng mục 3 của file tri thức ⇒ neo nút ?
        public string Nhom, Ten, KyHieu, DonVi;
        public string GiaTri = "";   // chuỗi hiện / nhập (kiểu VN)
        public string GiaTriMacDinh = "";
        public NguonSo Nguon;
        public string CanCu = "";    // "TCVN 7336:2021 Bảng 1" …
        public string GhiChu = "";   // tooltip
        public string[] LuaChon;     // null = ô tự do; khác null = hộp chọn (GiaTri là một phần tử)
        public bool ChiDoc;
        public double Min = double.NaN, Max = double.NaN;   // miền hợp lệ (NaN = không kiểm) — PB day-du N10, cad G6
        public double So() { return SoVn.DocSoNhap(GiaTri); }
        public string Neo() { return "r-" + ChuVn.Slug(Ma); }
        public string NgoaiMien();   // "" nếu ô trống / LuaChon / trong miền; ngược lại "Tên = 3.200 ngoài miền [−50; 300] — có phải 3,2?"
                                     // (gợi ý khi x/1000 nằm trong miền: bắt lỗi docSoVN đọc "3.200" = 3200)
    }
    public class BuocTinh { public string Nhom, Ten, CongThuc, KyHieu, ThaySo, KetQua, DonVi, CanCu; public MucDat Muc; }
    public class PhepKiem { public string Ten, DieuKien, GiaTri, CanCu, GhiChu; public MucDat Muc; }
    public class BangKq
    {
        public string Ten; public string[] Cot;
        public List<string[]> Hang = new List<string[]>();
        public List<MucDat> MucHang = new List<MucDat>();
        public void Them(MucDat muc, params string[] o) { Hang.Add(o); MucHang.Add(muc); }
    }
    public class SoTinh
    {
        public string TieuDe, HangMuc, BanVe, CheDo;     // CheDo: "Theo bản vẽ" | "Tính nhanh"
        public DateTime Luc = DateTime.Now;
        public List<ThamSo> DsThamSo = new List<ThamSo>();
        public List<BuocTinh> Buoc = new List<BuocTinh>();
        public List<PhepKiem> Kiem = new List<PhepKiem>();
        public List<BangKq> Bang = new List<BangKq>();
        public List<string> GhiChu = new List<string>();
        public string LuuYDau = "";   // 18/12: khối lưu ý in ĐẦU thuyết minh (ngay sau dòng "Chế độ", trước "1. Số liệu vào"); "" = không in. Tính nhanh dùng cho ghi chú khác biệt mục 1.3
        public byte[] AnhPng; public string ChuThichAnh;
        public BuocTinh ThemBuoc(string nhom, string ten, string congThuc, string kyHieu, string thaySo, string ketQua, string donVi, string canCu);
        public PhepKiem ThemKiem(string ten, string dieuKien, string giaTri, bool dat, bool chiCanhBao, string canCu); // dat ⇒ Dat; không ⇒ CanhBao|KhongDat
        public MucDat KetLuan();     // KhongDat nếu có kiểm KhongDat; CanhBao nếu có; còn lại Dat
    }

    // ---------- MdHtml.cs ----------
    public static class MdHtml
    {
        public static string Doi(string md, string tieuDe);   // trang HTML đủ (<meta charset utf-8>, <meta X-UA-Compatible IE=edge>, Css())
        public static string DoiThan(string md);              // chỉ phần thân (nhúng vào thuyết minh)
        public static string Css();                           // CSS chung (bảng viền, @page A4, in đẹp)
        public static string MaHoa(string s);                 // & < > "
        public static string LayMuc(string md, int soMuc);    // khối từ dòng "## <soMuc>" / "## <soMuc>." / "## <soMuc> " tới trước "## " kế; không có ⇒ null
                                                              // (MỘT chỗ cho W4 GhiThuyetMinh và W5 tính nhanh lấy "mục 9 Căn cứ" — PB cad N9)
        // Hỗ trợ: #..####, đoạn, danh sách - / 1., bảng |..|, ``` khối, `mã`, **đậm**, *nghiêng*, liên kết [x](y) giữ chữ.
        // id tiêu đề = Slug(chữ tiêu đề); hàng bảng: id = "r-" + Slug(ô ĐẦU, bỏ dấu `) nếu ô đầu khác rỗng (ô Mã = TL_NHOM ⇒ id "r-tl-nhom").
    }

    // ---------- ThuyetMinhHtml.cs ----------
    public static class ThuyetMinhHtml
    {
        public static string Tao(SoTinh so, string mdCanCu);  // mdCanCu = mục 9 file tri thức (null = bỏ phụ lục)
        // Thứ tự: tiêu đề + bản vẽ + ngày + chế độ · 1 Số liệu vào (bảng ThamSo có cột Nguồn) · 2 Sơ đồ (PNG base64) · 3 Các bước tính (theo Nhom)
        // · 4 Bảng kết quả · 5 Kiểm tra (tô màu) · 6 Kết luận (KetLuan) · Phụ lục căn cứ (MdHtml.DoiThan(mdCanCu)) · ghi chú.
        public static string Ghi(SoTinh so, string mdCanCu, string thuMuc, string tienTo); // ghi <thuMuc>\<tienTo>_yyyyMMdd_HHmm.html (UTF-8 có BOM), trả đường dẫn;
                                                              // thuMuc null/rỗng ⇒ %TEMP%\TKPCCC_TinhToan (tạo nếu chưa có) — chỗ DUY NHẤT xử lý mặc định này
    }

    // ---------- TimDuLieu.cs ----------
    public static class TimDuLieu
    {
        public const string BIEN_GOC = "TKPCCC_TT_DIR";
        public static string ThuMucGoc();   // thư mục có 01_TRI_THUC_TINH hoặc 03_DU_LIEU_TINH: env BIEN_GOC → <DLL>\tinh_toan\ →
                                            // <repo>\07_CAD\19_TINH_TOAN_PCCC (repo = cha của thư mục chứa vat_tu.json ghi trong <DLL>\nguon_vat_tu.txt)
                                            // → đi ngược từ thư mục DLL tìm "07_CAD\19_TINH_TOAN_PCCC"; không có ⇒ null. Nhớ kết quả (static).
        public static string ThuMucGoc(string env, string thuMucDll); // thuần, KHÔNG nhớ: cùng thứ tự tìm với tham số truyền vào (cho test K-TIM)
        public static void XoaNho();                                  // xoá kết quả đã nhớ (test, đổi env)
        public static string FileTriThuc(string ten); // <goc>\01_TRI_THUC_TINH\<ten>; không có ⇒ null
        public static string FileDuLieu(string ten);  // <goc>\03_DU_LIEU_TINH\<ten>; không có ⇒ null
        public static string DocChu(string file);     // UTF-8
    }
    public static class DocJson
    {
        public static object Doc(string file);                     // JavaScriptSerializer.DeserializeObject; MaxJsonLength = int.MaxValue
        public static object DocChuoi(string json);
        public static string Viet(object o);                       // Serialize
        public static Dictionary<string, object> Obj(object o);    // null nếu không phải object
        public static object[] Mang(object o);                     // null nếu không phải mảng (ArrayList ⇒ ToArray)
        public static double So(object o);                         // NaN nếu null / không phải số; chuỗi ⇒ SoVn.DocSoNhap
        public static string Chu(object o);                        // null ⇒ ""
        public static object Lay(Dictionary<string, object> d, string khoa); // không có ⇒ null
    }

    // ---------- MoHinh3D.cs ---------- (toạ độ m, Z hướng lên; Lop = TÊN LAYER ĐỦ, CAD dùng thẳng; GDI bỏ qua)
    public class Net3 { public double X1, Y1, Z1, X2, Y2, Z2; public string Lop = ""; public short Mau = 7; public bool Dam; public string Nhan = "";
        public string Ma = ""; }   // 18/12: Nhan = chữ vẽ ("DN50", mục 5.2); Ma = nhãn dòng bảng ĐOẠN ("1-2") để khung 3D nối với bảng; "" = không nối
    public class KyHieu3 { public double X, Y, Z; public string Loai = ""; /* "DAU_XUONG" "DAU_LEN" "DAU_NGANG" "NGUON" "HONG" "ONGDUNG" */ public string Lop = ""; public short Mau = 7; public bool Dam; }
    public class Nhan3 { public double X, Y, Z; public string Chu = ""; public string Lop = ""; public short Mau = 7; public bool KhungTron; /* vòng tròn quanh số nút */ }
    public class VungDaGiac3 { public List<double[]> Dinh = new List<double[]>(); /* {x,y,z} */ public string Lop = ""; public short Mau = 2; public string Nhan = ""; }
    public class MoHinh3D
    {
        public List<Net3> Net = new List<Net3>();
        public List<KyHieu3> KyHieu = new List<KyHieu3>();
        public List<Nhan3> Nhan = new List<Nhan3>();
        public List<VungDaGiac3> Vung = new List<VungDaGiac3>();
        public double[] HopBao();   // {xmin,ymin,zmin,xmax,ymax,zmax}; rỗng ⇒ {0,0,0,0,0,0}
        // Hình ký hiệu trong mặt phẳng chiếu (u ngang, v hướng lên), cỡ s: danh sách nét {u1,v1,u2,v2}. "DAU_*" = 5 nét (chân 0,36 s,
        // tam giác, thanh tấm định hướng; "DAU_LEN" lật ngược); "NGUON" tam giác đặc 3 nét; "HONG" hình chữ nhật + chữ thập; "ONGDUNG" hình thoi.
        public static List<double[]> NetKyHieu(string loai, double u, double v, double s);
    }
    public class PhepChieu
    {
        public double[] M = new double[9]; // hàng 0: u, hàng 1: v, hàng 2: độ sâu (lớn = xa người xem): u = M0 x + M1 y + M2 z …
        public double TiLe = 1, DichU, DichV; // áp SAU chiếu (khung xem: zoom/pan; CAD: TiLe = 1/HeSoMet)
        public static PhepChieu TrucDoXien(double gocDo, double heSoY); // u = x + k·y·cos α; v = z + k·y·sin α; sâu = y (k = heSoY, α = gocDo)
        public static PhepChieu Xoay(double yawDo, double pitchDo);     // trực giao: xoay quanh Z góc yaw, rồi nghiêng pitch (0 = nhìn ngang, 90 = nhìn từ trên)
        public void Chieu(double x, double y, double z, out double u, out double v); // đã nhân TiLe + Dich
        public double DoSau(double x, double y, double z);
    }

    // ---------- VeGdi.cs ----------
    public static class VeGdi
    {
        public static Color MauAci(short aci);                  // bảng 1..9 + 30, 40, 140, 210 (đủ cho MauDn); khác ⇒ xám
        public static void VuaKhung(MoHinh3D mh, PhepChieu pc, Rectangle khung, double le); // đặt TiLe, DichU, DichV để hình chiếu nằm gọn trong khung (lề px)
        public static void Ve(Graphics g, MoHinh3D mh, PhepChieu pc, Rectangle khung, bool nenToi, Font chu);
        // màn hình: y = khung.Bottom − v (lật trục); thuật toán họa sĩ: vẽ Net3 theo độ sâu giảm dần; Dam ⇒ bút 2,5 px; ký hiệu cỡ 8 px; chữ không chồng lên chính nó (bỏ nhãn trùng ô 6 px)
        public static byte[] Png(MoHinh3D mh, PhepChieu pc, int rong, int cao); // nền trắng, gọi VuaKhung rồi Ve
    }
}
```

### 3.2 Khung CAD `05_NEN_TANG_TINH/cad/KhungCad.cs` (W1)
```csharp
namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_APP = "TKPCCC_TT";
        static void TT_DamBaoApp(Database db, Transaction tr);                                    // đăng ký RegApp nếu chưa có (mẫu DangKyAppDam, Dam.cs)
        static Dictionary<string, string> TT_DocXData(Entity e);                                 // khoá thường; không có ⇒ dictionary rỗng (không null)
        static void TT_GhiXData(Database db, Transaction tr, Entity e, Dictionary<string, string> kv); // e đã ForWrite; kv rỗng ⇒ xoá XData app
        static int TT_XoaTheoDau(Database db, Transaction tr, string khoa, string giaTri);       // xoá mọi entity ModelSpace có XData khoa=giaTri; trả số đã xoá
                                                                                                // (layer khoá ⇒ mở khoá tạm rồi khoá lại; không ném eOnLockedLayer)
        static ObjectId TT_DamBaoLayerSoDo(Database db, Transaction tr, string ten, short mau, LineWeight lw, string linetype); // gọi DamBaoLayer rồi
                                                                                                // MỞ băng / bật / mở khoá, đặt lineweight + linetype (ltt.Has trước LoadLineTypeFile; lỗi ⇒ Continuous) — PB cad G2
        static ObjectId TT_VeBang(Database db, Transaction tr, BlockTableRecord ms, BangKq b, Point3d gocTrenTrai, double caoChu,
                                  ObjectId lop, Dictionary<string, string> dau);                // Table: hàng tiêu đề + đầu cột + hàng; nền hàng theo MucDat
                                                                                                // (Dat 3, CanhBao 2, KhongDat 1, ThongTin không tô); gắn XData dau; trả Id
        static bool TT_HoiKhung(Editor ed, string loiNhac, out Point3d p1, out Point3d p2);   // false = Enter (cả bản vẽ); Esc ⇒ throw; trả {min, max} = hộp bao WCS
                                                                                                // của 4 góc (UCS → WCS); UCS khác World ⇒ WriteMessage "đặt UCS World" — PB cad G4
        static Point3d TT_HoiDiem(Editor ed, string loiNhac, bool choEnter, out bool daEnter); // UCS → WCS
        static double TT_HoiSo(Editor ed, string loiNhac, double macDinh, bool batBuoc, double min, double max); // GetString → SoVn.DocSoNhap; Enter ⇒ macDinh
                                                                                                // (batBuoc && NaN ⇒ hỏi lại); ngoài [min, max] (NaN = không kiểm) ⇒ in gợi ý như ThamSo.NgoaiMien, hỏi lại
        static string TT_HoiTu(Editor ed, string loiNhac, string[] tuKhoa, string macDinh);    // GetKeywords, AllowNone ⇒ macDinh; từ khoá chỉ viết hoa chữ ĐẦU,
                                                                                                // chữ đầu khác nhau trong một dấu nhắc (Tudong/Dagiac/Chon, Co/Khong) — PB cad G5
        static bool TT_MoUi(string maHangMuc);   // tìm assembly đã nạp tên "TKPCCC.UI", kiểu "TKPCCC.TinhToan.CuaSoTinhToan", gọi static Mo(string); không có ⇒ false (accoreconsole)
        static string TT_ThuMucKetQua(Database db); // <thư mục DWG>\TKPCCC_TinhToan (tạo nếu chưa có); DWG chưa lưu ⇒ %TEMP%\TKPCCC_TinhToan
        static void TT_In(Editor ed, string viec, string noiDung);  // ed.WriteMessage("\n[TKPCCC_TT] " + viec + " " + noiDung)
    }
}
```
Dùng lại có sẵn (gọi theo tên, không chép): `Chay`, `KiemEsc`, `KiemDonVi`, `HeSoMet`, `DamBaoLayer`, `DamBaoKieuChu`, `DocDanhMuc`, `TimMa`, `BoDau`
(`05_NEN_TANG/cad/Lenh.cs`), `BoiCanh`, `DocAlias`, `MaThietBi` (`09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs`), `BanQuyen.ChoChay()` (`11_BAN_QUYEN/cad/BanQuyen.cs:248`).

### 3.3 Khung UI `05_NEN_TANG_TINH/ui` (W1; `KhungXem3D` W5)
```csharp
// BẮT BUỘC (PB cad C1, day-du C1 — sửa ngược S1): UI.dll ĐÃ có [assembly: CommandClass] (15_THU_VIEN_BLOCK/ui/BangBlock.cs:16 LenhUi,
// 11_BAN_QUYEN/ui/BanQuyenUi.cs:9 LenhBanQuyen) ⇒ AutoCAD CHỈ quét kiểu đã khai; không khai thì PCCC_TINHTOAN "Unknown command". Thêm dòng này không làm mất
// lệnh nào (mỗi lớp lệnh có attribute riêng; Cad.dll có Lenh.cs:22 nên partial class Lenh của 19_ vẫn đăng ký). Mẫu: 20_ BangTinhPccc20.cs:12.
[assembly: CommandClass(typeof(TKPCCC.TinhToan.LenhTinhToanUi))]
namespace TKPCCC.TinhToan
{
    public interface ITrangTinh { void MoLai(); }              // làm mới từ phiên (sau quét / sau lệnh)
    public class LenhTinhToanUi { [CommandMethod("PCCC_TINHTOAN")] public void Mo() { CuaSoTinhToan.Mo(null); } }
    public class CuaSoTinhToan : Form
    {
        // Bảng hạng mục (mảng tĩnh trong file): {"10", "10 · Thủy lực (sprinkler + họng nước)", "TKPCCC.TinhToan.ThuyLuc.TrangThuyLuc", "10_THUY_LUC.md"};
        // các số khác hiện mờ "chưa có". Trang tạo bằng typeof(CuaSoTinhToan).Assembly.GetType(tenKieu) + Activator (thiếu kiểu ⇒ nhãn "chưa có").
        public static void Mo(string maHangMuc);              // một thể hiện; Application.ShowModelessDialog lần đầu; chọn trang; gọi ITrangTinh.MoLai()
        public static string FileTriThuc(string maHangMuc);   // "10" ⇒ TimDuLieu.FileTriThuc("10_THUY_LUC.md")
    }
    public static class CuaSoTroGiup { public static void Mo(string fileMd, string neo, string tieuDe); } // neo null = đầu trang; không có file ⇒ MessageBox nêu đường dẫn đã tìm
    public class LuoiThamSo : UserControl
    {
        public string FileMd;                                  // nút ? mở CuaSoTroGiup.Mo(FileMd, ts.Neo(), ts.Ten)
        public void Nap(List<ThamSo> ds);                      // nhóm theo ThamSo.Nhom (hàng tiêu đề nhóm)
        public event Action<ThamSo> DaSua;                     // sau khi người dùng sửa: GiaTri mới, Nguon = Nhap (ô trống ⇒ GiaTri = GiaTriMacDinh, Nguon = MacDinh)
        public void LamMoi();                                  // vẽ lại giá trị + màu (sau CapNhatTraBang); ô có NgoaiMien() ≠ "" tô đỏ + tooltip
        public static DataGridViewColumn CotHoi();             // cột nút "?" dùng chung cho MỌI lưới khác (đoạn, tầng, về bơm, ống theo DN, số quét, lưới tính nhanh)
        public static void NutHoi(string fileMd, string ma, string tieuDe); // = CuaSoTroGiup.Mo(fileMd, "r-" + ChuVn.Slug(ma), tieuDe) — PB day-du N1
    }
    public class LuoiKetQua : UserControl
    {
        public void Nap(List<BangKq> bang, List<PhepKiem> kiem);
        public event Action<string> ChonNhan;                  // người dùng chọn dòng NÚT/ĐOẠN ⇒ nhãn ô đầu
        public void ChonDong(string nhan);                     // chọn + cuộn tới dòng có ô đầu = nhan (bảng NÚT hoặc ĐOẠN); không có ⇒ bỏ qua
    }
    public class KhungXem3D : Panel                            // W5
    {
        public void Nap(MoHinh3D mh);                          // giữ góc nhìn, VuaKhung lần đầu
        public void TrucDoXien(double gocDo, double heSoY);    // nút đặt nhanh
        public void VuaKhung();
        public event Action<string> ChonNhan;                  // nhấp trái (không kéo) ⇒ TimGan; khác null ⇒ phát nhãn — PB day-du N2
        public string TimGan(Point p);                         // gọi VeGdi.TimGan (thuần, 18/12): Nhan3 KhungTron (số nút) hoặc Ma của Net3 (trung điểm, bỏ Ma rỗng) gần nhất trong 6 px; cách đều ưu tiên nút; không ⇒ null
        public void ToSang(string nhan);                       // tô nổi nút / đoạn có nhãn đó (vòng tròn đỏ), null ⇒ bỏ tô
    }
}
```

### 3.4 Hợp đồng dữ liệu thủy lực — `10_THUY_LUC/cad/MangOng.cs` (W3 chép NGUYÊN khối này; việc khác chép tạm vào thư mục nháp ngoài repo để biên dịch thử)
```csharp
using System; using System.Collections.Generic;
namespace TKPCCC.TinhToan.ThuyLuc
{
    // ===== Dữ liệu thô do TT_QuetMangOng đổ ra. X, Y: m trong HỆ CHUNG = (WCS − gốc tầng) × HeSoMet.
    //       Z: m, NaN = chưa biết; nghĩa theo DauVaoMang.ZThatTuyetDoi (mặc định false = so với SÀN tầng; true = tuyệt đối, chỉ áp cho NguonZ "z") =====
    public class TangQuet { public int Chi; public string Ten = ""; public double GocX, GocY; /* WCS, đơn vị bản vẽ */
        public double[] Khung; /* {xmin,ymin,xmax,ymax} WCS đơn vị bản vẽ; null = cả bản vẽ */ public double CaoSan, CaoOng; /* m */ }
    public class DoanTho { public string Khoa = ""; /* handle + "#" + chỉ số cạnh */ public int Tang; public double X1, Y1, Z1 = double.NaN, X2, Y2, Z2 = double.NaN;
        public string NguonZ = ""; /* "xdata" | "z" | "" */ public int Dn; public string NguonDn = ""; /* "xdata" "layer" "chu" "nhap" "" */
        public double KtGhiDe = double.NaN; public bool BoQua; public string Layer = "";
        public double LCung = double.NaN; /* m; cạnh cong (bulge / Arc): độ dài cung, NaN = thẳng */ }
    public class DauTho { public string Handle = ""; public int Tang; public double X, Y, Z = double.NaN; public double K = double.NaN; /* dạng lõi */
        public string NguonK = ""; /* "xdata" "thuoc_tinh" "" */ public string Ma = ""; public int Huong; /* 0 xuống, 1 lên, 2 ngang */
        public string NguonZ = ""; /* 18/12: "xdata" | "z" | "" — như DoanTho; ZThatTuyetDoi chỉ áp cho "z" */ }
    public class HongTho { public string Handle = ""; public int Tang; public double X, Y; public int Dn; /* 0 = theo HongTl.Dn; thẻ Đoạn ống sửa được */ }
    public class OngDungTho { public string Handle = ""; public int Tang; public double X, Y; public string Ten = ""; public int Dn; }
    public class ChuTho { public int Tang; public double X, Y; public string Chu = ""; public string Loai = ""; /* "dn" | "ongdung" */ }
    public class DuLieuQuet
    {
        public string BanVe = ""; public double HeSoMet = 1;
        public List<TangQuet> Tang = new List<TangQuet>();
        public List<DoanTho> Doan = new List<DoanTho>();
        public List<DauTho> Dau = new List<DauTho>();
        public List<HongTho> Hong = new List<HongTho>();
        public List<OngDungTho> OngDung = new List<OngDungTho>();
        public List<ChuTho> Chu = new List<ChuTho>();
        public double[] Nguon;                 // {x, y, tang} hệ chung; null = tự chọn
        public double[] NguonHong;             // {x, y, tang} nguồn mạch họng RIÊNG; null = tự chọn (PB tieu-chuan N17)
        public List<double[]> UngVienNguon = new List<double[]>(); // {x, y, tang[, 1 = SPR_CTDC]}: tâm block cụm van SPR_VAN_BD / công tắc dòng chảy SPR_CTDC (PB day-du G5; D1f)
        public string CachVung = "TuDong";     // "TuDong" | "DaGiac" | "Chon"
        public List<double[]> DaGiac;          // {x,y} hệ chung; null khi TuDong
        public int TangVung = -1;
        public List<string> CanhBao = new List<string>();
        public int SoOngTrongBlock, SoXref, SoBoQua, SoMInsert, SoDauTrongBlock, SoCung; // SoDauTrongBlock: block không phải đầu nhưng chứa đầu phun (CoThietBi) ⇒ "EXPLODE"
    }

    // ===== Đồ thị =====
    public enum LoaiNut { Thuong, DauPhun, Nguon, Hong, OngDung }
    public class NutMang
    {
        public int Id, Tang; public double X, Y, Z;   // Z: m TUYỆT ĐỐI (= CaoSan + cao so với sàn)
        public LoaiNut Loai;
        public double K = double.NaN;                 // đầu phun, dạng lõi
        public double ZDau = double.NaN;              // cao độ tấm phun (đầu phun) / van (họng), m tuyệt đối
        public int Huong;                             // như DauTho.Huong
        public string Handle = "", Nhan = "";         // Nhan: số nút trùng bảng (đặt sau khi giải)
        public List<int> Ke = new List<int>();        // id đoạn kề
    }
    public class DoanMang
    {
        public int Id, Tu, Toi, Dn; public double L;   // L: m, chiều dài 3D thật
        public double KtGhiDe = double.NaN;
        public bool OngDung, NhanhHong;
        public string Khoa = "", NguonDn = "", Nhan = "";   // Khoa: DoanTho.Khoa | "dung:<tên>#<chỉ số tầng dưới>" | "hong:<handle tủ>" (PB cad N8) — SuaDn dùng
        public int Khac(int nut) { return nut == Tu ? Toi : Tu; }
    }
    public class MangOng
    {
        public List<NutMang> Nut = new List<NutMang>();
        public List<DoanMang> Doan = new List<DoanMang>();
        public List<TangQuet> Tang = new List<TangQuet>();
        public int NutNguon = -1;
        public List<int> NutNguonHong = new List<int>();     // nguồn của mỗi thành phần chỉ có tủ (mạch họng riêng)
        public List<string> CanhBao = new List<string>();
        public List<string> DauLe = new List<string>();      // handle đầu phun không nối ống
        public int SoThanhPhanRoi;                           // thành phần không nối nguồn
    }

    // ===== Đầu vào bộ giải (ThamSoTl.DocVao điền) =====
    public class HangB2 { public string Loai = ""; /* "han_dien" | "khi_nuoc" */ public int Dn; public double Od, Day, Kt; public bool NgoaiNha, MacDinh;
        public string Nguon = ""; public double DTrong() { return Od - 2 * Day; } }
    public class DoanVeBom { public int Dn; public double L; public bool CaQ; /* đoạn ống góp sát bơm: luôn cả Q */ public bool Hut; public double KtGhiDe = double.NaN; }
    public class HongTl
    {
        public bool Rieng; public int SoTia; public double QTia, QMin1Tia = 2.5, PLang, LVoiH7 = 20, LVoiThuc = 20;
        public double Kp = double.NaN;                 // NaN ⇒ Bang7336.KpVoi(Dn): DN50 ⇒ 0,012; DN65 (vòi 66 mm) ⇒ 0,00385 (TCVN 4513 6.19) — PB tieu-chuan N4
        public bool ChiPhanVuot;                       // false = cộng toàn bộ L·q²·Kp (quy tắc người dùng); true = chỉ phần vượt L_H7 (H.2.7 CT1)
        public int Dn = 50; public double CaoVan = 1.20, LNhanh, DzNguon; // CaoVan: QCVN 10 H.2.12 "1,20 m ± 0,15 m" (PB tieu-chuan N2)
        public double CaoTia, CaoTiaMin;               // m: chiều cao tia đặc đã chọn (dòng H.7) · tối thiểu H.2.7 theo loại nhà (kiểm K15)
        public double QThem;                           // l/s cộng thêm H.2.3 (chỉ vào Q bơm + bể, không vào ống)
    }
    public class DauVaoMang
    {
        public string Nhom = ""; public double CaoPhong = double.NaN, CaoXep = double.NaN;
        public double I, Qmin, Smin, TPhut, LMax; public string CanCuBang = "";   // ThamSoTl điền (đã gồm hệ số CT3 Bảng 2 / CT4 PL A); GiaiMang KHÔNG tra lại
        public double KMacDinh;                        // dạng lõi
        public double Q1 = double.NaN;                 // NaN = tự động Ω·i
        public double PMinHang = 0.05, OmegaMax = 12;
        public bool ApDungCt5 = true;                  // Bảng 1 CT5 "có thể giảm" ⇒ tùy chọn (PB tieu-chuan G4)
        public string CachVung = "TuDong"; public List<double[]> DaGiac; public int TangVung = -1;
        public string LoaiOng = "khi_nuoc";
        public Dictionary<int, HangB2> HangOng = new Dictionary<int, HangB2>(); // DN ⇒ hàng B.2 người dùng chọn; thiếu ⇒ Bang7336.OngTheoDn
        public bool DungA; public int CotNham;          // B.1: 0 lớn nhất, 1 vừa, 2 nhỏ nhất
        public bool CucBoChiTiet; public double PCB1, PCB2;
        public double ZBom, ZNuoc;
        public double ChenhDau;                        // ĐỘ LỚN |Δz| tấm phun – tim ống (m); dấu theo Huong: xuống −, lên +, ngang 0 (PB tieu-chuan N18)
        public bool ZThatTuyetDoi;                     // Z thật (NguonZ "z", Position.Z) là cao độ tuyệt đối, không cộng CaoSan (PB cad N7)
        public bool NoiGiao = true;                    // hai ống cắt nhau cùng cao độ ⇒ nối tại giao (PB cad N6)
        public bool LuonGiaiMang;                      // TL_PP_VONG: true ⇒ mọi khối vòng giải mạng toàn cục (không dùng quy ước ½ Q của B.2.12) — mục 4.3
        public HongTl Hong;                            // null = không họng
        public double QNgoai, TNgoaiH = 3;
        public int SoTruc = 1;                         // số trục cấp từ trạm bơm: 1 ⇒ mọi dòng VeBom cả Q; 2 ⇒ dòng không CaQ mang ½ Q [KBT:24] (PB tieu-chuan N6)
        public string ViTriBdk = "tram_bom";           // "tram_bom" | "nguon": nơi đặt bộ điều khiển cho K8 (PB tieu-chuan C4)
        public List<DoanVeBom> VeBom = new List<DoanVeBom>();
        public double DsNut = 0.05, DsDau = 0.30, DsHong = 1.0, DsOngDung = 0.5, DsChuDn = 0.6;
        public List<string> CanhBaoVao = new List<string>(); // ThamSoTl.DocVao: ô mặc định cần lưu ý (Z bơm chưa nhập, hệ số CT3…) ⇒ GiaiMang chép vào kq.CanhBao
        public static DauVaoMang MacDinhQuet() { return new DauVaoMang(); } // chỉ dung sai, cho DungDoThi lúc vừa quét
    }

    // ===== Kết quả =====
    public class KqNut { public int Nut; public string Nhan = ""; public LoaiNut Loai; public double Z, P, QDau, QBen; /* QBen: Q nhánh bên vào nút */
        public string CanCu = "", GhiChu = ""; }
    public class KqDoan { public int Doan = -1; /* -1 = đoạn về bơm */ public string Nhan = ""; public int Dn; public double D, L, Kt = double.NaN, A = double.NaN,
        Q, V, DeltaP, DeltaZ, PDau, PCuoi; /* PDau: phía xa nguồn; ΔZ = (z_xa − z_gần)/100 MPa */ public bool NuaVong, Dung, VeBom, Hut;
        public int DuongVong; /* 0 = không; 1 | 2 = đường thứ mấy của khối vòng (mỗi đường ½ Q); một đoạn có thể có 2 dòng: dòng cung cụt + dòng đường 2 */
        public string CanCu = "", GhiChu = ""; }
    public class KetQuaMang
    {
        public string Ten = "", Nhom = "";                      // tên phương án (PhienThuyLuc.LuuPhuongAn), nhóm đã dùng
        public List<string> Loi = new List<string>();          // lỗi chặn: còn lỗi thì các số dưới không dùng
        public List<string> CanhBao = new List<string>();
        public int DauChuDao = -1; public double Q1, P1, K1;
        public List<int> DauHoatDong = new List<int>(); public List<double[]> DaGiacVung = new List<double[]>(); /* {x,y,z} để VẼ (bao lồi) */
        public double Stt, Omega, Smin, I, Qmin, HeSoCt5 = 1, Qyc, Qct, Itb, BuocN, BuocD; public int N; /* BuocN/BuocD: a_n, a_d (m) của Stt */
        public int NutE = -1, NutM = -1, NutS = -1;             // gốc phần sprinkler; nút n (đầu cung phía vùng, = m khi nối 1 điểm); nút ra của khối vòng vùng
        public int SoKhoiVong; public List<string> KhoiBo = new List<string>(); // số khối vòng trên đường cấp; mô tả khối vòng đã bỏ (Q = 0)
        public string CachGiai = "";                            // "cay" | "b212" | "giai_mang" (mục 4.3) — thuyết minh ghi điều khoản theo dạng
        public List<int[]> NutKhoi = new List<int[]>();         // b212: mỗi khối vòng đã quy {n, x, số đoạn khối, loại 0 vòng đơn | 1 khối nhiều vòng | 2 x giữa vùng (n = x)} (4.3b)
        public List<double[]> PxKhoi = new List<double[]>();    // song song NutKhoi: {P_x,1; P_x,2} áp cuối hai nửa (MPa); NaN khi loại 2 (D1)
        public double SaiSoKiemCheo = double.NaN;               // |Q_CT(GGA) − Q_CT(đặc tính đóng)|/Q_CT khi kiểm chéo được (cây / B.2.12, cùng P0)
        public double PNguon, QNguon, PJ;                       // PJ: áp cuối đường ống về bơm, CHƯA cục bộ, CHƯA Z_bơm, CHƯA P_H (so với lõi TS)
        public double PDD1, PDD2, PCB, Z, PH, PB, PB_m, QVT, PVT, Qbom, WBe, VMax;
        public double PSpNutRe = double.NaN, PHongNutRe = double.NaN; // 18/12, MPa: hai vế so tại nút rẽ j (P(j) = max). Cây / B.2.12: tại SoHong, P_họng = PVT + Σ(a·QVT² + dz) c*→j;
                                                                     // giải mạng: j = c*, P_sp = áp GGA trước dời đều, P_họng = PVT; tủ ảo: j = nguồn. NaN: không họng / họng riêng
        public double DoiAp = double.NaN;                       // D1, MPa: họng rẽ trong phần giải mạng (dưới E, hoặc giai_mang) ⇒ mọi áp nút phần đó đã dời đều thêm lượng này
                                                                     // (0 = sprinkler quyết định); NaN = họng rẽ trên trục / không họng
        public string NhanhQbom = "";                           // "Q_CT + QVT" | "Q_yc + QHmin" (nhánh thắng của max, PB tieu-chuan N5)
        public double ApBoDieuKhien = double.NaN, ApHong = double.NaN;
        public double ApTuMax = double.NaN, ApDauMax = double.NaN;  // cận trên áp tĩnh-động ở điểm làm việc của MỌI tủ / MỌI đầu quét được (4.8)
        public List<string> DsTuVuot = new List<string>(), DsDauVuot = new List<string>(); // "handle: P MPa" — K10, K17 / K6b
        public int TuHong = -1, NutRe = -1;                     // tủ họng bất lợi, nút rẽ họng
        public List<int[]> DnTu = new List<int[]>();            // D1b, họng chung mạch: mọi tủ nối nguồn {nút tủ, DN ống sprinkler tủ rẽ vào} — K14; tủ nối thẳng nguồn không ghi
        public bool HongThang;                                  // D1c: đường họng quyết định cột áp bơm (PBHong > PBSp); PDD1, PDD2, PCB, Z, PJ là của đường quyết định
        public double PBSp = double.NaN, PBHong = double.NaN; public string ThayPBHai = ""; // D1c: PB theo đường đầu phun / đường họng, mỗi đường cộng cục bộ của chính nó [KBT:41] (4.7.3);
                                                                     // PBHong = NaN khi không có họng chung mạch
        public double PBVt = double.NaN; public string ThayPBVt = ""; // mạch họng riêng: PB_VT + chuỗi số thay vào; NaN = không có
        public List<KqNut> Nut = new List<KqNut>();             // chỉ phần tính, thứ tự tính (mục 4.9)
        public List<KqDoan> Doan = new List<KqDoan>();
        public List<string> PhuongAnDauChuDao = new List<string>(); // so sánh ứng viên (mục 4.6)
        public SoTinh So;                                       // TrinhBayTl.DienSo điền
    }
}
```

### 3.5 Bảng tra + chuyển lõi TS (W2)
```csharp
namespace TKPCCC.TinhToan.ThuyLuc
{
    // ---------- Bang7336.cs ----------
    public class HangB1 { public int Dn; public double DTinh; public double[] A = new double[3]; /* lớn, vừa, nhỏ; NaN = "-" */ public string Nguon = ""; }
    public class HangH7 { public int DnHong, Lang; public double CaoTia, Q; public double[] P = new double[3]; /* vòi 10/15/20 m */ public string Nguon = ""; }
    public class HangH56 { public string Bang = "", DoiTuong = "", DieuKien = "", Nguon = ""; public int SoTia; public double Q, QThem; } // dòng chọn được của H.5 / H.6
                                                                 // (+ H.5 CT2 nhà để xe kín, H.2.2 > 50 m; QThem = H.2.3 "tăng thêm 5 L/s" — PB tieu-chuan N14)
    public class ThongSoBang { public double I = double.NaN, Q = double.NaN, S = double.NaN, TPhut = double.NaN, LMax = double.NaN;
        public string CanCu = ""; /* "TCVN 7336:2021 Bảng 3 (dải 12–14 m)" */ public string Loi = ""; /* khác rỗng ⇒ nhập tay */
        public double HeSo = 1; public string CanhBao = ""; /* hệ số CT3 Bảng 2 đã nhân vào I, Q + cảnh báo cách làm tròn */ }
    public static class Bang7336
    {
        public const string TEN_FILE = "thuy_luc_7336.json";
        public static void Nap(string file);                    // null ⇒ TimDuLieu.FileDuLieu(TEN_FILE); thiếu file ⇒ Exception nêu đường dẫn đã tìm. Gọi lặp an toàn.
        public static ThongSoBang TraNhom(string nhom, double caoPhong, double caoXep); // mục 4.10
        public static List<HangB2> CacHangB2(string loai, int dn);
        public static HangB2 OngMacDinh(string loai, int dn);    // hàng "mac_dinh": true; không có DN ⇒ null
        public static HangB2 OngTheoDn(string loai, int dn, out string canhBao); // OngMacDinh(loai); null ⇒ OngMacDinh(loại kia) + canhBao
                                                                 // "DN200: dùng hàng ống thép hàn điện 219×4,0* (ống mạng ngoài nhà)"; cả hai null ⇒ null (PB day-du N4)
        public static HangB1 B1(int dn);                         // DN65 ⇒ hàng DN 70 (H mục 3 điểm 10); không có ⇒ null (ô "-" của cột ⇒ A[cột] = NaN, người gọi báo Loi)
        public static int DnTheoB3(int soDau, bool apTu05);      // Bảng B.3; DN 70 của bảng ⇒ trả 65
        public static HangH7 TraH7(int dnHong, int lang, double caoTia); // ô "-" hoặc không có ⇒ null
        public static HangH7 ChonH7(int dnHong, int langUuTien, double caoTiaCan, out string ghiChu); // dòng H.7 có chiều cao ≥ caoTiaCan (nhỏ nhất);
                                                                 // lăng ưu tiên "-" ở dòng đó ⇒ lăng kế lớn hơn (13 → 16 → 19) + ghiChu; không có ⇒ null
        public static double CaoTiaMin(string loaiNha);          // H.2.7: "nha_den_50" 6 · "nha_o_tren_50" 8 · "cong_cong_tren_50" 16 · "ham_duong_bo" 6 (JSON "h27")
        public static double KpVoi(int dnHong);                  // TCVN 4513 6.19: 50 ⇒ 0,012; 65 (vòi 66 mm) ⇒ 0,00385; khác ⇒ NaN (JSON "kp_voi")
        public static double HeSoPlA(string nhom, string muc);   // Phụ lục A CT4 (chỉ nhóm 2): "khong" 1 · "tren_1400" 1,5 · "tren_2200" 2,5; nhóm khác ⇒ 1
        public static List<HangH56> CacHangH56();
        public static double DoiK(double k, string donVi);       // "gpm" ≈ ×0,759805 · "lpm_bar" ≈ ×0,0527046 · "tcvn" ×10 · "loi" ×1 (tính từ định nghĩa đơn vị trong JSON "k_dau_phun", mục 6.1)
        public static double DocK(string chu, bool laThuocTinh); // "5,6gpm" "80lpm" "K80" "4,25": hậu tố gpm/lpm/l/min/tcvn; không hậu tố: laThuocTinh ⇒
                                                                 // (< 2 ⇒ tcvn; 2…< 30 ⇒ gpm; ≥ 30 ⇒ lpm_bar — PB tieu-chuan N15), ngược lại ⇒ "loi"; trả dạng lõi; không đọc được ⇒ NaN
        public static List<int> DsDnKhiNuoc();                   // 15, 20, …, 150 (có 90) — cho LoiTs.LenDn
        public static string[] QuyUocQuet(string khoa);          // "layer_ong_co" "layer_ong_bo" "khoi_dau_phun" "khoi_ong_dung"
    }

    // ---------- KieuTs.cs ---------- (bước 0 của W2: CHỈ các lớp Ts* dưới đây, trường + SaoChep; khoá TS ⇒ trường)
    public class TsDoan { public int Dn; public double L; public double Kt = double.NaN; public bool Ca; public string Nut = ""; public double D = double.NaN; /* d trong khi SuaR4 */
        public TsDoan SaoChep(); }
    public class TsHong { public double SoTia, QTia, QTiaH6 = double.NaN, PLang, LVoi, Kp, L1, A1, L2, A2; public TsHong SaoChep(); }
    public class TsHang { public int ChiSo; public List<TsDoan> Trai = new List<TsDoan>(); public List<TsDoan> Phai; /* null = không */ }
    public class TsSoLieu
    {
        public double K = double.NaN, KGpm = double.NaN, Q1, QMin, Z, PH = double.NaN, QNgoai = double.NaN, PVan = double.NaN;
        public List<TsDoan> NhanhTrai = new List<TsDoan>(), NhanhPhai, OngChinh = new List<TsDoan>(), Vong;  // NhanhPhai, Vong: null = không có
        public TsHong Hong; public TsHang HangCuoi; public List<TsHang> HangRieng;
        public bool VtRieng, MotPhia; public bool? DoiXung; public string DoiXungChu; /* khi nhập dạng chữ */ public string Mang; /* "vong" | "cut" | null */
        public string Nhom = "", MoTa = ""; public double S = double.NaN, STt = double.NaN, N = double.NaN, IMin = double.NaN;
        public bool SuaR4;                                   // true = sửa L2–L6 + chọn số đầu Ω theo bố trí + bể theo Bảng 1 + không P_van (mục 4.11; UI mặc định true); ca vàng chạy false
        public bool CongPVan;                                // chỉ khi SuaR4: true = cộng P_van ngoài 20 % (tùy chọn "20 % + P_van (C07 HCB2)"); SuaR4 = false luôn cộng như TS
        public TsSoLieu SaoChep();
    }
    public class TsNhanDien { public bool DoiXung, MotPhia; public string Mang = "vong"; public List<string> LyDo = new List<string>(); }
    public class TsDongDoan { public string Ten = ""; public int Dn; public double L, Kt, Q, DeltaP, PSau, V; }
    public class TsKetQua
    {
        public double K, P1, QI, PA, Bp, Bc, Qsp, Pvung, QVT, PVT, PJ, PB, PB_m, Qbom, Q150M3h, HMin150M, HMax0M, BeM3, VMax;
        public List<double[]> Hang = new List<double[]>();   // {Q, P}
        public double[] QTrai, QPhai; public double PNutTrai, PNutPhai, QNhanhTrai, QNhanhPhai; // nhánh hàng I (cho thuyết minh)
        public List<TsDongDoan> Doan = new List<TsDongDoan>();
        public bool Dat; public List<string> CanhBao = new List<string>(); public TsNhanDien NhanDien;
    }
    public class TsMatBang { public string Nhom = ""; public double CaoPhong, KGpm = double.NaN, KhoangCach = double.NaN, LOngChinhDenBom, ZM, PH = double.NaN;
        public int DauMoiNhanh = 3; public TsHong Hong; public bool Vong; }
    public class TsSoBo { public TsSoLieu SoLieu; public TsKetQua KetQua; public List<string> LoiBoTri = new List<string>(), GiaDinh = new List<string>(); }
    public class TsPhuongAn { public string MoTa = ""; public double Q1, P1, Qsp, PB, Qbom, BeM3, VMax; public List<string> CanhBao; public TsSoLieu SoLieu; }
    public class TsDongChon { public int N, HangDayDu, DauHangCuoi; public double Qsp, Qbom, PB_m, VMax; public bool Dat; public TsSoLieu SoLieu; }
    public class TsChonSoDau { public double Omega, Q1; public int NMin; public string NguonOmega = ""; /* "Stt/n" | "a_n·a_d" | "Ω_max (cách cũ)" */
        public TsDongChon Chon; public List<TsDongChon> PhuongAn = new List<TsDongChon>(); }

    // ---------- LoiTs.cs ---------- (CHỈ lớp LoiTs; tên hàm = F1–F19 của khảo sát F mục 1.4)
    public static class LoiTs
    {
        public static ThongSoBang ThongSoNhom(string nhom, double caoPhong);         // F1 (chỉ nhóm 1, 2, 3, 4.1 như TS; lỗi ⇒ Exception chuỗi như TS)
        public static double OmegaMax(string nhom);                                   // F2
        public static List<string> KiemBoTri(string nhom, double an, double ad, double amax); // F3 (amax NaN ⇒ Bảng 1 L, không có ⇒ 3)
        public static double KTuGpm(double kGpm);                                     // F4
        public static double Kt(TsDoan d);                                            // F5
        public static double TonThat(double q, TsDoan d);                             // F6
        public static double VanToc(double q, int dn);                                // F7 (d khí–nước, không có ⇒ d = dn)
        public static double VanToc(double q, TsDoan d, bool suaR4);                  // suaR4 && !NaN(d.D) ⇒ dùng d.D (L4)
        public static double[] Nhanh(double k, double p1, List<TsDoan> doan, out double[] q); // F8 ⇒ {P, Q}
        public static TsNhanDien NhanDienMang(TsSoLieu sl);                           // F10 (F9 giongNhau là private)
        public static TsKetQua TinhThuyLuc(TsSoLieu sl);                              // F11–F12; chuỗi cảnh báo NGUYÊN như TS (F mục 1.4 bước 13), số InvariantCulture
        public static double Q1DatQmin(TsSoLieu sl);                                  // F13
        public static int LenDn(int dn);                                              // F14
        public static int DnTheoSoDau(int n);                                         // F15
        public static TsHong HongMacDinh(TsHong h, double banKinhTu);                 // F16 (NaN = không có)
        public static TsSoBo SoBoThuyLuc(TsMatBang mb);                               // F17
        public static List<TsPhuongAn> ToiUuThuyLuc(TsSoLieu sl);                     // F18
        public static TsChonSoDau ChonSoDau(TsSoLieu sl, int soHangToiDa);            // F19 (8 như TS); sl.SuaR4 ⇒ Ω theo 4.11 (không cố định 12/9)
    }

    // ---------- ThamSoTs.cs / ThamSoTl.cs / TrinhBayTs.cs ----------
    public static class ThamSoTs
    {
        public static List<ThamSo> TaoMacDinh();                                      // mã TS_* mục 3.9
        public static TsSoLieu DocVao(List<ThamSo> ds, List<TsDoan> trai, List<TsDoan> phai, List<TsDoan> chinh, List<TsDoan> vong, List<string> loi);
                                                                                      // TS_HONG_DN1/DN2 + TS_DO_NHAM ⇒ A1/A2 = Bang7336.B1(dn).A[cột] (không cho gõ A — PB tieu-chuan N11)
        public static TsMatBang DocMatBang(List<ThamSo> ds, List<string> loi);
        public static void GhiRa(TsSoLieu sl, List<ThamSo> ds);                       // sau "q1 đạt Qmin" / "Sơ bộ" / "Chọn số đầu": đưa số về lưới
    }
    public static class ThamSoTl
    {
        public static List<ThamSo> TaoMacDinh(DuLieuQuet dq);                         // mã TL_* mục 3.9; Nguon = BanVe cho số lấy từ quét
        public static void CapNhatTraBang(List<ThamSo> ds);                           // tra lại ô Nguon ∈ {MacDinh, Tinh, Thieu} theo nhóm / cao / họng (mục 4.10)
        public static DauVaoMang DocVao(List<ThamSo> ds, DuLieuQuet dq, List<DoanVeBom> veBom, Dictionary<int, HangB2> hangOng, List<string> loi);
                                                                                      // loi: "Thiếu: <Tên> (<Mã>)" cho mỗi ô Thieu cần dùng; NgoaiMien() ≠ "" ⇒ loi;
                                                                                      // ThongSoBang.Loi (nhóm thiếu / ngoài bảng) ⇒ loi (lỗi nhóm báo Ở ĐÂY, không ở GiaiMang)
        public static void GhiDe(List<ThamSo> ds, string fileJson, List<DoanVeBom> veBom, Dictionary<int, HangB2> hangOng); // mục 7.5; ô ghi đè Nguon = Nhap
        public static ThamSo Tim(List<ThamSo> ds, string ma);                         // null nếu không có
    }
    public static class TrinhBayTs { public static SoTinh Tao(TsSoLieu sl, TsKetQua kq, List<ThamSo> ds); }
}
```

### 3.6 Mạng ống thuần (W3)
```csharp
namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class DungDoThi { public static MangOng Dung(DuLieuQuet dq, DauVaoMang dv); }       // mục 4.1–4.2
    public sealed class DacTinh            // mục 4.4: CHỈ dạng ĐÓNG Q = √(B·(P − P0)) — kiểm chéo GGA + trình bày B.2.10/B.2.11 (bỏ dạng bảng — bản sửa 3)
    {
        public static DacTinh Dau(double k, double p0);                  // B = K², P0
        public static DacTinh QuaDoan(DacTinh con, double a, double dz); // a = L/(100·KT) hoặc A·L/100; dz = (z_con − z_cha)/100 ⇒ B' = B/(1 + a·B), P0' = P0 + dz; con null ⇒ null
        public static DacTinh Gop(List<DacTinh> ds);                     // mọi số hạng cùng P0 (|Δ| < 1e-12) ⇒ B = (Σ√B)²; có null hoặc khác P0 ⇒ null ("không kiểm chéo được")
        public double Q(double p);                                       // √(B·max(0, p − P0))
        public double B(); public double P0();
    }
    public class LuoiCon                   // mạng con cho GiaiLuoi; chỉ số CỤC BỘ 0..SoNut−1 (GiaiMang dựng từ tập chỉ số riêng, không sửa m)
    {
        public int SoNut; public int[] NutGoc;                         // NutGoc[i] = NutMang.Id
        public double[] Z;                                             // m tuyệt đối (tim ống)
        public List<int[]> Doan = new List<int[]>();                   // {u, v} cục bộ; Q dương theo u → v
        public List<double> A = new List<double>();                    // sức cản a (MPa·s²/l²) từng đoạn: ΔH = a·Q·|Q|
        public List<int> DoanGoc = new List<int>();                    // DoanMang.Id
        public double[] K, ZDau;                                       // đầu MỞ: K > 0 (dạng lõi) + ZDau (m tuyệt đối); K NaN/0 = không phải đầu mở
        public double[] QCoDinh;                                       // l/s lấy ra CỐ ĐỊNH tại nút (QVT ở tủ c*; lưu lượng đầu đã "đông cứng"); 0 = không
        public int Nguon;                                              // nút áp cố định
    }
    public class KqLuoi { public double[] P; /* MPa tim ống */ public double[] Q; /* theo Doan, dấu u→v */ public double[] QDau; public double QNguon;
        public int SoVong; public double SaiSo; /* max |mất cân bằng nút| / QNguon */ public string Loi = ""; }
    public static class GiaiLuoi           // mục 4.4: GGA (Todini–Pilati 1988, cách EPANET); KHÔNG ném lỗi (lỗi ⇒ KqLuoi.Loi)
    {
        public static KqLuoi Giai(LuoiCon l, double pNguon, KqLuoi khoiDau);       // áp nguồn cố định; khoiDau (khởi động ấm) null ⇒ tự khởi tạo
        public static KqLuoi GiaiTheoQ1(LuoiCon l, double q1, out double pNguon);  // tìm pNguon (đơn điệu): min_i q_i/q1 = 1 trên mọi đầu mở; chia đôi có kẹp ≤ 200 vòng
    }
    public static class VungTinh                                                                        // mục 4.5
    {
        public static List<int> ThuTuC07(MangOng m, int dauChuDao, List<int> ungVien, int nutRe, List<int> nhom = null);  // nutRe: nút gốc phía nguồn (E tạm = nguồn); nhom[i] = chỗ bắt đầu nhóm đầu ngang nhau chứa O[i] (review cuối đợt D)
        public static List<int> TrongDaGiac(MangOng m, List<double[]> daGiac, int tang);
        public static double DienTichO(MangOng m, List<int> dau, double an, double ad, double gocRad); // diện tích HỢP các ô chữ nhật an × ad (trục xoay gocRad
                                                                         // = hướng nhánh) tâm tại mỗi đầu — Stt (PB tieu-chuan N1)
        public static List<double[]> BaoLoiO(MangOng m, List<int> dau, double an, double ad, double gocRad); // bao lồi các góc ô — CHỈ để VẼ khoanh vùng
        public static double DienTich(List<double[]> daGiac);
        public static bool Trong(List<double[]> d, double x, double y);
        public static double[] BuocDau(MangOng m, List<int> dau);          // {a_n, a_d, gocRad}: a_n = trung vị bước dọc nhánh (đầu kề nối thẳng qua ống không qua đầu khác),
                                                                         // a_d = trung vị khoảng cách vuông góc giữa hai nhánh kề, gocRad = hướng trội của nhánh; thiếu ⇒ 3 m
        public static List<string> KiemKhoangCach(MangOng m, List<int> dau, double lMax); // K13: a_n, a_d từng cặp kề > lMax hoặc < 1,5 m ⇒ "handle–handle: x m" (dùng lại ý F3)
        public static double[] KhoangCachDuongOng(MangOng m, int tu);                 // Dijkstra theo L (∞ nếu không nối)
    }
    public static class HongBom                                                                         // mục 4.7–4.8
    {
        public static double PvtTaiTu(HongTl h);                         // P_lăng + K_p·q_t²·L_tính/100 (Kp NaN ⇒ Bang7336.KpVoi(h.Dn))
        public static double PH(DauVaoMang dv);                          // (z_nước − z_bơm)/100
        public static double CucBo(DauVaoMang dv, double sumDocDuong);   // 0,2·Σ hoặc ΣP_CB1 + P_CB2
        public static double QBomTrong(DauVaoMang dv, double qct, double qyc, double qvt, out string nhanh); // max(Q_CT + QVT, Q_yc + SoTia·QMin1Tia) + QThem (4.8)
        public static double TheTichBe(DauVaoMang dv, double qBomTrong); // m³ = 3,6·(TPhut/60)·qBomTrong + 3,6·TNgoaiH·QNgoai (4.8)
    }
    public static class GiaiMang { public static KetQuaMang Giai(MangOng m, DauVaoMang dv); }           // mục 4.3–4.9. KHÔNG ném lỗi (mọi ngoại lệ, kể cả
        // "lỗi nội bộ: cân bằng khối lượng …" ⇒ kq.Loi). KHÔNG thêm / xoá / sửa Nut, Doan của m (tỉa, khối vòng làm trên tập chỉ số riêng); chạm m DUY NHẤT ở
        // nhãn: bước đầu đặt mọi NutMang.Nhan, DoanMang.Nhan = "", cuối chỉ ghi Nhan cho phương án được chọn (PB cad N10). Dùng dv.I/Qmin/Smin/TPhut/LMax, KHÔNG tra bảng lại.
    public static class TrinhBayTl { public static void DienSo(KetQuaMang kq, MangOng m, DauVaoMang dv, List<ThamSo> ds); } // mục 4.9
    public static class MoHinhThuyLuc                                                                   // mục 5.2
    {
        public static MoHinh3D Tao(MangOng m, KetQuaMang kq, double dzTang); // kq null ⇒ chỉ mạng (màu theo DN, không số nút); dzTang > 0 ⇒ mọi đối tượng tầng thứ i
                                                                         // (xếp theo CaoSan, i = 0, 1, …) nâng thêm i·dzTang (sơ đồ CAD + PNG, 5.3); 0 ⇒ hình thật (khung 3D)
        public static double DzTangTuDong(MangOng m, PhepChieu pc);     // độ cao hình chiếu lớn nhất của một tầng + 2 m (mặc định TL_SD_TACH_TANG)
        public static short MauDn(int dn);
    }
}
```

### 3.7 Phiên + CAD thủy lực (W4)
```csharp
namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class PhienThuyLuc                       // PhienThuyLuc.cs (thuần)
    {
        public static string BanVe = "";
        public static string ThuMucKq = "";                // W4 đặt = TT_ThuMucKetQua(db) mỗi lần chạy lệnh; rỗng (tính nhanh, chưa quét) ⇒ %TEMP%\TKPCCC_TinhToan
        public static DuLieuQuet DuLieu; public static MangOng Mang; public static List<ThamSo> DsThamSo;
        public static List<DoanVeBom> VeBom = new List<DoanVeBom>(); public static Dictionary<int, HangB2> HangOng = new Dictionary<int, HangB2>();
        public static DauVaoMang DauVao; public static KetQuaMang KetQua; public static MoHinh3D MoHinh; // MoHinh: hình thật (dzTang 0) cho khung 3D
        public static List<KetQuaMang> PhuongAn = new List<KetQuaMang>();  // phương án đã lưu (PB tieu-chuan N8, day-du N7)
        public static event Action DaDoi;                  // UI làm mới (gọi trên luồng AutoCAD); UI PHẢI gỡ đăng ký khi Dispose/HandleDestroyed (PB day-du G6)
        public static void DatMoi(DuLieuQuet dq);          // Bang7336.Nap; DsThamSo = ThamSoTl.TaoMacDinh; env TKPCCC_TT_THAMSO ⇒ GhiDe;
                                                           // Mang = DungDoThi.Dung(dq, MacDinhQuet); MoHinh = MoHinhThuyLuc.Tao(Mang, null, 0); KetQua = null; DaDoi
                                                           // (PhuongAn giữ nếu BanVe không đổi, đổi bản vẽ ⇒ xoá)
        public static KetQuaMang Tinh();                   // DocVao (lỗi ⇒ KetQua.Loi) → Dung lại (dung sai mới) → GiaiMang.Giai → TrinhBayTl → MoHinh →
                                                           // So.AnhPng = VeGdi.Png(MoHinhThuyLuc.Tao(Mang, KetQua, TL_SD_TACH_TANG), TrucDoXien(góc, hệ số), 1600, 1000)
                                                           // → So thêm bảng PHƯƠNG ÁN nếu PhuongAn.Count > 0 → DaDoi
        public static void SuaDn(string khoa, int dn);     // thẻ Đoạn ống: khoá DoanTho ⇒ mọi DoanTho có Khoa đó; "dung:<tên>#<t>" ⇒ OngDungTho.Dn mọi marker tên đó;
                                                           // "hong:<handle>" ⇒ HongTho.Dn; NguonDn "nhap"; dựng lại Mang + MoHinh; DaDoi (PB cad N8)
        public static List<TangQuet> TangNhap = new List<TangQuet>(); // BẢNG TẦNG của hộp thoại (thẻ Tầng); rỗng ⇒ UI tạo "Tầng 1" cả bản vẽ, CaoOng NaN (PB day-du C5)
        public static bool TuHopThoai;                     // UI đặt true ngay trước GuiLenh("PCCC_TT_THUYLUC "): lệnh dùng TangNhap, KHÔNG hỏi (nguồn tự chọn, vùng TuDong);
                                                           // lệnh đặt lại false khi bắt đầu. false (gõ tay / .scr) ⇒ hỏi 7 câu mục 1.2 rồi ghi vào TangNhap
        public static int TangDangChon = -1;               // UI đặt trước GuiLenh("PCCC_TT_TANG "): dòng TangNhap cần chọn khung + gốc; −1 / ngoài phạm vi ⇒ thêm dòng mới
        public static void ThemTang(); public static void XoaTang(int chi); // thẻ Tầng (không quét; KetQua giữ, nút Quét báo "cần quét lại"); DaDoi
        public static void SuaTang(int chi, double caoSan, double caoOng); // thẻ Tầng: đổi TangNhap[chi] VÀ DuLieu.Tang[chi] (nếu đã quét); dựng lại Mang + MoHinh KHÔNG quét lại; KetQua = null; DaDoi
        public static void DatNguon(double[] nguon, double[] nguonHong); // PCCC_TT_NGUON: DuLieu.Nguon / NguonHong (null = tự chọn); dựng lại; DaDoi
        public static void DatVung(string cach, List<double[]> daGiac, int tang); // PCCC_TT_VUNG: DuLieu.CachVung/DaGiac/TangVung + ô TL_VUNG; KetQua = null; DaDoi
        public static void LuuPhuongAn(string ten);        // KetQua.Ten = ten (rỗng ⇒ "PA<k>"), Nhom = TL_NHOM; thêm/thay (cùng tên) vào PhuongAn
        public static void XoaPhuongAn(string ten);
        public static BangKq BangPhuongAn();               // Tên | Nhóm | vùng (n, Stt) | Q_CT | Qbom | PB | PB (m) | W bể + dòng "Bơm chọn = max Qbom, max PB, max W" (B.3.8, B.3.9 từng PA; [KBT:58])
        public static string GhiThuyetMinh(string thuMuc); // ThuyetMinhHtml.Ghi(KetQua.So, MdHtml.LayMuc(DocChu(FileTriThuc("10_THUY_LUC.md")), 9), thuMuc ?? ThuMucKq, "THUY_LUC")
        public static string DongQuet();                   // "tang=.. doan=.. dau=.. hong=.. ong_dung=.. thieu_dn=.. dau_le=.. roi=.. minsert=.. dau_trong_block=.."
        public static string KqJson();                     // TỰ GHÉP chuỗi (SoVn.Inv), NaN/Infinity ⇒ null, KHÔNG dùng JavaScriptSerializer (ghi NaN không hợp lệ — PB cad N11):
                                                           // {"loi":[..],"canh_bao":n,"dau":..,"doan":..,"hoat_dong":..,"chu_dao":"<nhãn>","q1":..,"p1":..,"stt":..,"qyc":..,"qct":..,
                                                           //  "pnguon":..,"pj":..,"pb":..,"pb_m":..,"qbom":..,"be":..,"vmax":..,"ap_hong":..,"so_khoi_vong":..,"khoi":[{"n","x","loai","so_doan","px1","px2"}],"cach_giai":"cay|b212|giai_mang","pa":n,"ket_luan":"DAT|CANH_BAO|KHONG_DAT"}
                                                           // W4 in một dòng `[TKPCCC_TT] KQ {json}` VÀ ghi <ThuMucKq>\KQ.json (UTF-8 không BOM)
    }
}
namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TT_THUYLUC")] public void TT_LenhThuyLuc();       // mục 1.2 bước 2 (TuHopThoai ⇒ không hỏi); không UI ⇒ Tinh + in KQ + HTML
        [CommandMethod("PCCC_TT_TANG")] public void TT_LenhTang();             // TT_HoiKhung + TT_HoiDiem gốc ⇒ TangNhap[TangDangChon] (hoặc dòng mới); đặt TangDangChon = −1;
                                                                                // DaDoi; in "[TKPCCC_TT] TANG chi=.. khung=ca_ban_ve|x1,y1,x2,y2"; KHÔNG quét
        [CommandMethod("PCCC_TT_GAN", CommandFlags.UsePickSet)] public void TT_LenhGan();
        [CommandMethod("PCCC_TT_SODOKG")] public void TT_LenhSoDo();
        [CommandMethod("PCCC_TT_NGUON")] public void TT_LenhNguon();         // hỏi bước 5–6 của 1.2 ⇒ PhienThuyLuc.DatNguon (phiên rỗng / bản vẽ khác ⇒ lỗi "quét trước")
        [CommandMethod("PCCC_TT_VUNG")] public void TT_LenhVung();           // hỏi bước 7 ⇒ PhienThuyLuc.DatVung (điểm WCS → hệ chung theo tầng chứa đỉnh đầu)
        static DuLieuQuet TT_QuetMangOng(Database db, Transaction tr, List<TangQuet> tang, double heSo); // mục 4.1
        static int TT_VeMoHinh(Database db, Transaction tr, MoHinh3D mh, PhepChieu pc, Point3d goc, double caoChu, out Extents3d hop); // mục 5.3; trả số entity
    }
}
```

### 3.8 UI thủy lực (W5)
```csharp
namespace TKPCCC.TinhToan.ThuyLuc
{
    public class TrangThuyLuc : UserControl, ITrangTinh   // MoLai(): nạp lại từ PhienThuyLuc; nghe PhienThuyLuc.DaDoi
    {
        // Nút: Quét bản vẽ ⇒ xem dòng "Quét" dưới (TuHopThoai) · Tính ⇒ BanQuyen.ChoChay() rồi PhienThuyLuc.Tinh() ·
        // Vẽ sơ đồ + bảng ⇒ GuiLenh("PCCC_TT_SODOKG ", "PCCC_TT_SODOKG", null) · Thuyết minh ⇒ GhiThuyetMinh(null) + Process.Start · ? ⇒ CuaSoTroGiup (cả file)
        // Lưới Tham số: LuoiThamSo.DaSua ⇒ ThamSoTl.CapNhatTraBang(PhienThuyLuc.DsThamSo) + LamMoi · Thẻ Đoạn ống ⇒ PhienThuyLuc.SuaDn ·
        // Thẻ Ống theo DN ⇒ PhienThuyLuc.HangOng[dn] = hàng chọn từ Bang7336.CacHangB2 · Thẻ Về bơm ⇒ PhienThuyLuc.VeBom + ô TL_VE_BOM_SO_TRUC · hộp H.5/H.6 ⇒ Bang7336.CacHangH56
        // Thẻ Tầng ⇒ PhienThuyLuc.SuaTang / ThemTang / XoaTang; "Chọn trên bản vẽ…" ⇒ TangDangChon = i; GuiLenh("PCCC_TT_TANG ", "PCCC_TT_TANG", MoLai)
        // Quét ⇒ (mọi dòng có CaoOng, không thì tô cam + thông báo) TuHopThoai = true; GuiLenh("PCCC_TT_THUYLUC ", "PCCC_TT_THUYLUC", MoLai)
        // nút Nguồn… ⇒ GuiLenh("PCCC_TT_NGUON ", "PCCC_TT_NGUON", MoLai) · Vùng… ⇒ GuiLenh("PCCC_TT_VUNG ", "PCCC_TT_VUNG", MoLai)
        // Lưu phương án ⇒ PhienThuyLuc.LuuPhuongAn(tên) · Kết quả ↔ 3D: KhungXem3D.ChonNhan ⇒ LuoiKetQua.ChonDong; LuoiKetQua.ChonNhan ⇒ KhungXem3D.ToSang
        // MỌI lưới thêm LuoiThamSo.CotHoi(), nhấp ⇒ LuoiThamSo.NutHoi(file, mã lưới mục 3.9, tên). Gỡ PhienThuyLuc.DaDoi trong Dispose(bool) / HandleDestroyed.
    }
    public class TrangTinhNhanh : UserControl            // Tính · q1 đạt Qmin · Tối ưu DN · Chọn số đầu · Sơ bộ · Thuyết minh · ?  (dải ghi chú khác biệt mục 1.3)
    { }                                                  // Thuyết minh: ThuyetMinhHtml.Ghi(TrinhBayTs.Tao(..), MdHtml.LayMuc(.., 9), PhienThuyLuc.ThuMucKq, "THUY_LUC_NHANH")
}
```

### 3.9 Mã tham số (khoá chung ThamSoTl / ThamSoTs ↔ UI ↔ cột Mã mục 3 của `10_THUY_LUC.md`)
Nguồn: MacDinh = có giá trị mặc định (ghi căn cứ); Tinh = tra bảng (sửa được ⇒ Nhap); Thieu = bắt buộc nhập. "CNNV" = CHƯA CÓ NGUYÊN VĂN.
Miền Min/Max (ThamSo.Min/Max, quy ước plugin — PB day-du N10): cao độ (m) −50…300 · chiều cao phòng / xếp / tia (m) 0…60 · chiều dài, dung sai (m) 0…2 000 ·
áp (MPa) 0…2,5 · lưu lượng (l/s) 0…500 · i (l/(s·m²)) 0…1 · diện tích (m²) 0…10 000 · K dạng lõi 0…100 · DN 15…350 · góc (°) 0…90 · hệ số 0…10.

| Mã | Nhóm | Tên (Ký hiệu, đơn vị) | Mặc định · nguồn | → |
|---|---|---|---|---|
| TL_NHOM | Thiết kế | Nhóm nguy cơ phát sinh cháy (—) | Thieu; chọn 1 · 2 · 3 · 4.1 · 5 · 6 · 7 (Phụ lục A); ghi chú ô: "phòng KHO trong cơ sở nhóm 1 lấy theo nhóm 2 (PL A CT3)" | Nhom |
| TL_HE_SO_PLA | Thiết kế | Tải trọng cháy nhóm 2 (PL A CT4) | "Không" (×1) MacDinh; + "> 1400 MJ/m² (×1,5)", "> 2200 MJ/m² (×2,5)" — nhân i, Q | I, Qmin |
| TL_CAO_PHONG | Thiết kế | Chiều cao phòng (H, m) | rỗng = dưới 10 m, MacDinh (Bảng 1 CT4) | CaoPhong |
| TL_CAO_XEP | Thiết kế | Chiều cao xếp hàng (h_x, m) | Thieu khi nhóm 5–7 (Bảng 2) | CaoXep |
| TL_I · TL_QMIN · TL_SMIN · TL_T · TL_L_MAX | Thiết kế | i (l/(s·m²)) · Q_H (l/s) · S (m²) · t (min) · khoảng cách tối đa giữa đầu (m) | Tinh (Bảng 1/2/3; nhóm 5–7 H > 10 m × hệ số CT3 Bảng 2); nhóm 7 t Thieu (CT(2) Bảng 1) | I, Qmin, Smin, TPhut, LMax |
| TL_CT5 | Thiết kế | Giảm Q theo Stt/S khi vùng gồm mọi đầu (Bảng 1 CT5 "có thể giảm") | "Có" MacDinh; + "Không" | ApDungCt5 |
| TL_K · TL_K_DV | Đầu phun | K đầu không ghi K · đơn vị (gpm/psi^0,5 · l/(min·bar^0,5) · TCVN B.2.2 · l/(s·MPa^0,5)) | 5,6 gpm/psi^0,5 MacDinh ("lấy từ tài liệu kỹ thuật" B.2.2 ⇒ luôn CẢNH BÁO kiểm catalogue; tính nhanh mặc định 8 gpm như web — nút ? ghi rõ) | KMacDinh |
| TL_Q1 | Đầu phun | Lưu lượng đầu chủ đạo (q1, l/s) | rỗng = Ω·i (Tinh, quy tắc 05/11) | Q1 |
| TL_CHENH_DAU | Đầu phun | ĐỘ LỚN chênh cao tấm phun – tim ống (\|Δz_đ\|, m); dấu theo hướng đầu: xuống −, lên +, ngang 0 | 0 MacDinh | ChenhDau |
| TL_P_MIN_HANG | Đầu phun | Áp tối thiểu theo hãng (P_min, MPa) | 0,05 MacDinh (catalogue / C07, CNNV) | PMinHang |
| TL_OMEGA_MAX | Đầu phun | Diện tích tối đa một đầu (Ω_max, m²) | 12 (nhóm 1–3) / 9 (4.1–7) MacDinh (quy tắc người dùng 05/11, C07; CNNV TCVN) | OmegaMax |
| TL_VUNG | Vùng | Cách chọn vùng (—) | từ lệnh `PCCC_TT_THUYLUC` / `PCCC_TT_VUNG`, BanVe, ChiDoc (đổi bằng nút Vùng…) | CachVung |
| TL_LOAI_ONG | Ống | Loại ống | "Đường ống thép dẫn khí và nước" MacDinh (như lõi web — LỆCH quyết định 1 "hàn điện", hỏi 9.3 #1); + "Ống thép hàn điện"; DN không có ở loại đã chọn ⇒ hàng mac_dinh loại kia + CẢNH BÁO | LoaiOng |
| TL_PP_TON_THAT | Ống | Công thức tổn thất | "Q²·L/(100·K_T) — Bảng B.2"; + "A·Q²·L/100 — Bảng B.1" | DungA |
| TL_DO_NHAM | Ống | Độ nhám Bảng B.1 | "lớn nhất" | CotNham |
| TL_CUC_BO | Ống | Tổn thất cục bộ | "20 % dọc đường (B.3.13)"; + "Chi tiết (B.3.12)" | CucBoChiTiet |
| TL_PP_VONG | Ống | Cách tính mạng vòng | "B.2.12 (½ Q mỗi nửa) khi là vòng đơn, còn lại giải mạng" MacDinh; + "Giải mạng mọi trường hợp (phân lưu thật)" (mục 4.3) | LuonGiaiMang |
| TL_P_CB1 · TL_P_CB2 | Ống | ΣP_CB1 phụ kiện · P_CB2 bộ điều khiển (MPa; nút ?: B.3.12 tính ra m ⇒ nhập m/100; hệ số catalogue tự quy đổi — PB tieu-chuan G2) | Thieu khi Chi tiết | PCB1, PCB2 |
| TL_Z_BOM · TL_Z_NUOC | Bơm | Cao độ trục bơm z_B · mực nước thấp nhất z_n (m, so với ±0,000) | MacDinh = cao độ sàn THẤP NHẤT đã quét · = z_B (P_H = 0); còn ở MacDinh ⇒ CẢNH BÁO "chưa nhập cao độ trục bơm / mực nước thấp nhất" (PB tieu-chuan N12) | ZBom, ZNuoc |
| TL_NGOAI_DIEN | Bơm | Thuộc diện cấp nước chữa cháy ngoài nhà (QCVN 10:2025/BCA 2.3.1, Bảng C.1; C2 18/12) | Không (Không ⇒ QNgoai = 0 + cảnh báo) | QNgoai |
| TL_Q_NGOAI · TL_T_NGOAI | Bơm | Q ngoài nhà chung bơm (l/s) · thời gian (h) | 0 · 3, miền 0…72 (QCVN 10 H.1.3.3) | QNgoai, TNgoaiH; câu nhắc K18 `NhacNgoai` (`HongBom.NhacNgoai`, chung hai chế độ; D3) |
| TL_VI_TRI_BDK | Bơm | Vị trí bộ điều khiển (kiểm B.3.14) | "Tại trạm bơm" MacDinh (thiên an toàn); + "Tại điểm nguồn quét" | ViTriBdk |
| TL_HONG_CO · TL_HONG_MACH | Họng | Có họng · mạch Chung/Riêng | Có nếu quét được tủ · Chung | Hong, Rieng |
| TL_HONG_SO_TIA · TL_HONG_Q_MIN · TL_HONG_Q_THEM | Họng | Số tia (n_t) · q tối thiểu 1 tia (l/s) · lưu lượng tăng thêm H.2.3 (l/s) | Thieu (Bảng H.5/H.6, H.5 CT2, H.2.2, H.2.4; nút chọn dòng) · 2,5 (quy tắc người dùng 01/11) · 0 (dòng H.2.3 đặt 5 / theo khối tích) | SoTia, QMin1Tia, QThem |
| TL_HONG_LOAI_NHA | Họng | Loại nhà theo H.2.7 | "Nhà ở / công cộng / sản xuất ≤ 50 m" MacDinh (6 m); + "Nhà ở > 50 m" (8), "Công cộng, sản xuất > 50 m" (16), "Hầm đường bộ" (6) | CaoTiaMin |
| TL_HONG_DN · TL_HONG_LANG · TL_HONG_CAO_TIA · TL_HONG_L_H7 | Họng | DN họng · lăng (mm) · chiều cao tia đặc (m) · cuộn vòi theo H.7 (m) | 50 · 13 (thói quen người dùng [KBT:42]; dòng H.7 "-" ⇒ lăng kế 16, 19 + ghi chú) · Tinh = max(12 [KBT:42], CaoTiaMin H.2.7, TL_CAO_PHONG) làm tròn LÊN dòng H.7 (PB tieu-chuan N3) · 20 | tra H.7 (ChonH7) |
| TL_HONG_Q_TIA · TL_HONG_P_LANG | Họng | q lăng (l/s) · P tại họng (MPa) | Tinh (Bảng H.7) | QTia, PLang |
| TL_HONG_L_VOI · TL_HONG_KP · TL_HONG_CACH_VOI | Họng | Vòi thực (m) · K_p · cách tính tổn thất vòi | = L_H7 · Tinh theo DN họng: 50 ⇒ 0,012, 65 (vòi 66 mm) ⇒ 0,00385 (TCVN 4513 6.19 — PB tieu-chuan N4) · "Cộng toàn bộ (quy tắc người dùng)"; + "Chỉ phần vượt L_H7 (H.2.7 CT1)" | LVoiThuc, Kp, ChiPhanVuot |
| TL_HONG_CAO_VAN | Họng | Cao miệng họng so với sàn (m) | 1,20 MacDinh — QCVN 10 H.2.12 "1,20 m ± 0,15 m" (PB tieu-chuan N2) | CaoVan |
| TL_HONG_L_NHANH · TL_HONG_DZ | Họng | Khi KHÔNG có tủ trên bản vẽ: ống nhánh họng (m, DN = TL_HONG_DN) · chênh cao họng bất lợi so với nguồn (m) | 0 · 0 | LNhanh, DzNguon |
| TL_VE_BOM_SO_TRUC | Về bơm | Số trục cấp từ trạm bơm | 1 MacDinh ("đếm số trục, không đoán" [KBT:24]); 2 ⇒ dòng không "cả Q" mang ½ Q | SoTruc |
| TL_Z_THAT · TL_NOI_GIAO | Quét | Z thật trên bản vẽ là · nối hai ống cắt nhau cùng cao độ | "So với sàn tầng" MacDinh; + "Tuyệt đối" · "Có" MacDinh; + "Không" (quy ước plugin) | ZThatTuyetDoi, NoiGiao |
| TL_DS_NUT · TL_DS_DAU · TL_DS_HONG · TL_DS_ONG_DUNG · TL_DS_CHU_DN | Quét | Dung sai gộp nút · gắn đầu · gắn tủ · khớp ống đứng · chữ DN (m) | 0,05 · 0,30 · 1,0 · 0,5 · 0,6 (quy ước plugin) | Ds* |
| TL_SD_GOC · TL_SD_HE_SO · TL_SD_TI_LE · TL_SD_CAO_CHU · TL_SD_TACH_TANG | Sơ đồ | Góc trục y (°) · hệ số biến dạng y · mẫu số tỉ lệ in · cao chữ in (mm) · khoảng tách tầng thêm (m) | 45 · 0,5 · 100 · 2,5 · rỗng = tự (độ cao hình chiếu lớn nhất một tầng + 2 m) (quy ước chọn được, CNNV) | VeSoDoKg, PNG đọc |

**Mã LƯỚI** (mỗi lưới một mã, neo nút ? mỗi dòng của lưới đó — PB day-du N1): `TL_TANG` (thẻ Tầng: cột `TL_TANG_CAO_SAN`, `TL_TANG_CAO_ONG`, `TL_TANG_KHUNG`, `TL_TANG_GOC`),
`TL_DOAN_DN` (thẻ Đoạn ống), `TL_ONG_HANG_B2` (Ống theo DN), `TL_VE_BOM` (Về bơm: cột `TL_VE_BOM_CA`, `TL_VE_BOM_HUT`), `TL_QUET` (Số quét: dòng `TL_QUET_DAU_LE`, `TL_QUET_ROI`,
`TL_QUET_THIEU_DN`, `TL_QUET_TRONG_BLOCK`), `TL_PHUONG_AN`; tính nhanh: `TS_DOAN_TRAI`, `TS_DOAN_PHAI`, `TS_DOAN_CHINH`, `TS_DOAN_VONG` (cột `TS_DOAN_L`, `TS_DOAN_KT`, `TS_DOAN_CA`), `TS_MB`.
Nút ? của ô trong lưới dùng mã CỘT nếu có dòng riêng ở mục 3 của `10_THUY_LUC.md`, không thì mã LƯỚI.

Chế độ tính nhanh (`ThamSoTs`, mỗi mã ↔ một trường `TsSoLieu`/`TsMatBang`, mặc định như ô web `04_BACKEND/src/thuy_luc.ts:15–39`): `TS_K`, `TS_K_DV` (gpm | l/(s·MPa^0,5)),
`TS_Q1`, `TS_QMIN`, `TS_Z`, `TS_PH`, `TS_NGOAI_DIEN`, `TS_Q_NGOAI`, `TS_P_VAN`, `TS_CONG_P_VAN` (Không, chỉ khi Sửa R4), `TS_NHOM`, `TS_S`, `TS_STT`, `TS_N`, `TS_IMIN`, `TS_DOI_XUNG`, `TS_MOT_PHIA`, `TS_MANG`, `TS_VT_RIENG`,
`TS_SUA_R4` (mặc định Có), `TS_HONG_SO_TIA`, `TS_HONG_Q_TIA`, `TS_HONG_Q_TIA_H6`, `TS_HONG_P_LANG`, `TS_HONG_L_VOI`, `TS_HONG_KP`, `TS_HONG_L1`, `TS_HONG_DN1`,
`TS_HONG_L2`, `TS_HONG_DN2`, `TS_DO_NHAM` (DN ống nhánh họng ⇒ A tra Bảng B.1 theo độ nhám, mặc định "lớn nhất"; KHÔNG có ô gõ A — PB tieu-chuan N11); sơ bộ: `TS_MB_NHOM`, `TS_MB_CAO`, `TS_MB_K`, `TS_MB_KC`, `TS_MB_DAU_NHANH`, `TS_MB_L_BOM`, `TS_MB_Z`, `TS_MB_PH`, `TS_MB_VONG`.
Lưới đoạn (DN | L | KT ghi đè | cả Q | nhãn | ?) không phải ThamSo: `TrangTinhNhanh` đổi thẳng sang `List<TsDoan>`. Ca vàng nạp `A_1`, `A_2` thẳng vào `TsHong` (không qua `ThamSoTs`).

---

## 4. Thuật toán chi tiết

Trích dẫn: `[7336:n]` = `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md` dòng n; `[PLH:n]` = `…/qcvn10-2025-phu-luc-h.md` dòng n;
`[KBT:n]` = `…/kiem-bang-tinh-thuy-luc-7336.md` dòng n (quy tắc người dùng đã chốt); `[4513:n]` = `…/tcvn-4513-1988-muc-6-19.md` dòng n.
Ký hiệu: a_e = sức cản đoạn e (MPa·s²/l²): dạng B.2: a = L/(100·K_T); dạng B.1: a = A·L/100 [7336:599–607, 840–852]. ΔP_e = a_e·Q_e².
Quy ước cao độ: P (MPa) đo ở tim ống tại nút; đi từ nút xa (f) về nút gần nguồn (g): P_g = P_f + a·Q² + (z_f − z_g)/100 (B.2.8 + phần Z của B.3.9 tách theo đoạn,
Z = H/100 [7336:834]). Tổng các Δz/100 trên đường từ đầu chủ đạo tới bơm đúng bằng Z của B.3.9.

### 4.1 Quét bản vẽ — `TT_QuetMangOng` (W4)
```
dm = DocDanhMuc(); bc = new BoiCanh { Tr = tr, Dm = dm, Alias = DocAlias() };  Bang7336.Nap(null)  // quy ước quét đọc từ JSON khoá "quet"
foreach id in ModelSpace (KiemEsc() mỗi 500 đối tượng):
  e = Entity ForRead; bỏ layer đóng băng; bỏ layer bắt đầu "PCCC_TT_SD" / "PCCC_SODO" và mọi e có XData sodo=thuyluc (sơ đồ của chính plugin)
  t = tầng đầu tiên có Khung chứa điểm đại diện (đường: trung điểm cạnh đầu; block: Position; chữ: Position); không tầng nào ⇒ bỏ
  heHe(p) = ((p.X − GocX)·heSo, (p.Y − GocY)·heSo);  xd = TT_DocXData(e)
  Line | Polyline | Polyline3d | Arc:                    (Polyline2d cũ ⇒ CanhBao "dùng CONVERT"; Spline ⇒ bỏ, đếm)
     laOng = xd có "dn"|"z"|"kt" || LaLayerOng(e.Layer);  xd "bo" ⇒ SoBoQua++, bỏ;  không laOng ⇒ bỏ
     mỗi cạnh i (Polyline kín thêm cạnh cuối) ⇒ DoanTho{Khoa = handle#i, Tang = t, X1..Y2 = heHe}; điểm lấy bằng GetPoint3dAt / StartPoint, EndPoint (WCS,
        đã gồm Elevation + Normal — PB cad N7); cạnh cong (bulge ≠ 0, Arc) ⇒ MỘT đoạn mút–mút, LCung = độ dài cung·heSo, SoCung++, CanhBao một lần (PB cad N6)
     Z: xd "z" ⇒ cả hai mút, NguonZ "xdata"; nếu Z điểm ≠ 0 ⇒ Z·heSo, NguonZ "z" (nghĩa theo TL_Z_THAT, 4.2 bước 1); còn lại NaN.  xd "kt" ⇒ KtGhiDe
     DN: xd "dn" ("xdata") > DnTuLayer(layer) ("layer") > 0      // DnTuLayer: "PCCC_ONG_DN(\d+)" hoặc
         regex (?:^|[^A-Z0-9])(?:DN|D|Ø|PHI)\s*(\d{2,3})(?![0-9]) trên BoDau(layer).ToUpper(); chỉ nhận DN ∈ {15,20,25,32,40,50,65,70→65,80,90,100,125,150,200,250,300}
  BlockReference: Xref ⇒ SoXref++, bỏ.  MInsertBlock ⇒ SoMInsert++, CanhBao "MINSERT: EXPLODE rồi quét lại", bỏ (PB cad G3).
     ma = MaThietBi(br, bc) (try/catch ⇒ null).  ten = BoDau(TenBlock).ToUpper()
     cụm van: ma == "SPR_VAN_BD" || ma == "SPR_CTDC" ⇒ UngVienNguon += {heHe(Position), t} (PB day-du G5), rồi xét tiếp như block khác
     đầu phun: ma.StartsWith("SPR_DAU_") || xd có "k" || (ma == null && TenKhop(ten, "khoi_dau_phun"))   // chuỗi có "_" cuối: kiem_lien_ket không bắt (3.0)
        DauTho{X,Y = heHe(Position), Z = xd z (NguonZ "xdata") | (Position.Z ≠ 0 ? Z·heSo, NguonZ "z" : NaN, ""), Huong: ma kết thúc "_UP" ⇒ 1, "_SIDE" ⇒ 2, khác 0,
               K = xd k ("xdata") | thuộc tính tag ∈ {K, K_FACTOR, HE_SO_K, K_GPM} qua Bang7336.DocK(chu, true) ("thuoc_tinh") | NaN}
     tủ họng: ma == "HVT_TU" || (ma == null && TenKhop(ten, "khoi_tu_hong")) ⇒ HongTho
     ống đứng: layer == "PCCC_TT_ONGDUNG" || xd có "dung" || TenKhop(ten, "khoi_ong_dung") ⇒ OngDungTho{Ten = xd dung, Dn = xd dn}
     block khác nằm trên layer ống ⇒ SoOngTrongBlock++ (không đọc nét bên trong — CanhBao "EXPLODE nếu là ống")
     block khác (không phải đầu / tủ / ống đứng / van) mà CoThietBi(br.BlockTableRecord, bc) (BocKhoiLuong.cs:223, static, cùng partial Lenh) ⇒ SoDauTrongBlock++
        + CanhBao "block <tên> chứa thiết bị (có thể đầu phun): EXPLODE" (PB cad G3)
  Circle | DBPoint trên layer PCCC_TT_ONGDUNG hoặc có xd "dung" ⇒ OngDungTho (tâm)
  DBText | MText (MText.Text đã bỏ mã định dạng): khớp ^\s*(?:DN|Ø|%%[cC]|D|PHI)\s*(\d{2,3})\s*(?:mm)?\s*$ ⇒ ChuTho{Loai "dn"};
     trên layer PCCC_TT_ONGDUNG ⇒ ChuTho{Loai "ongdung"}
LaLayerOng(l): L = BoDau(l).ToUpper(); tách token theo ký tự ngoài [A-Z0-9]; có token ∈ quet.layer_ong_bo ⇒ SAI (xét TRƯỚC; JSON có "LUON");
               L == "PCCC_ONG" hoặc bắt đầu "PCCC_ONG_DN" ⇒ đúng; bắt đầu "PCCC_ONG" khác (ONG_LUON ống luồn dây báo cháy…) ⇒ sai;
               còn lại đúng khi có token ∈ quet.layer_ong_co (so token nguyên, không so chuỗi con — tránh lỗi 20_ "ONG" khớp "VONG/DONG/HONG"). Sửa vòng 1 (14/12).
TenKhop(ten, khoa): ten (đã bỏ dấu, hoa) chứa một cụm trong quet.<khoa> như từ nguyên (biên là ký tự ngoài [A-Z0-9] hoặc đầu/cuối)
```
Không duyệt block lồng, không đọc Xref, không đọc cote BOP (mục 1.1). Mọi số đếm bỏ qua vào `DuLieuQuet` để hiện thẻ "Số quét được".

### 4.2 Dựng đồ thị — `DungDoThi.Dung` (W3)
```
1. Cao độ tuyệt đối mút ống: z = NaN(Z) ? CaoSan + CaoOng : (NguonZ == "z" && dv.ZThatTuyetDoi ? Z : CaoSan + Z)   (TL_Z_THAT — PB cad N7, tieu-chuan G9).
   NguonZ "z", không tuyệt đối, Z ≥ 0,5·cao tầng (= CaoSan tầng trên − CaoSan; tầng trên cùng 3 m) ⇒ CanhBao một lần "Z thật có thể là cao độ TUYỆT ĐỐI: đổi TL_Z_THAT".
   Bỏ DoanTho BoQua hoặc dài < DsNut.  L đoạn = LCung nếu có (đoạn con khi tách: chia LCung theo tỉ lệ dây), ngược lại √(Δx² + Δy² + Δz²).
2. Gộp nút: lưới băm ô cạnh max(DsNut, 0,01) theo (ix, iy, tầng); mút mới tìm nút trong 3×3 ô có khoảng cách 3D ≤ DsNut ⇒ dùng lại, không có ⇒ nút mới (Thuong).
   Đoạn trùng hai mút với đoạn đã có ⇒ bỏ + CanhBao "đoạn chồng".
3. Tách chữ T: chỉ số không gian đoạn (ô 1 m, đăng ký theo hộp bao nới DsNut). Với mỗi nút n, mỗi đoạn s không kề n, cùng tầng:
   hình chiếu bằng của n lên s có t ∈ (0, 1), cách hai mút > DsNut, khoảng cách bằng ≤ DsNut, |z_s(t) − z_n| ≤ max(0,1; DsNut) ⇒ tách s thành (Tu, n), (n, Toi)
   (đoạn con giữ Dn, NguonDn, Khoa, KtGhiDe).
   Giao chữ thập (dv.NoiGiao, mặc định Có — PB cad N6): hai đoạn cùng tầng CẮT nhau trên mặt bằng tại điểm X trong cả hai (cách mọi mút > DsNut),
   |z_1(X) − z_2(X)| ≤ max(0,1; DsNut) và không đoạn nào có NguonZ "xdata" khác nhau ⇒ tạo nút tại X, tách cả hai. Ngược lại (khác cao độ / NoiGiao tắt) ⇒ không nối.
4. Gắn đầu phun (DauTho, cùng tầng): điểm gần nhất trên mạng (đoạn hoặc nút) theo khoảng cách bằng; > DsDau ⇒ MangOng.DauLe (không tính, có vẽ, CanhBao);
   điểm đó cách nút có sẵn ≤ DsNut ⇒ dùng nút, ngược lại tách đoạn tại hình chiếu. Nút ⇒ Loai DauPhun, K = DauTho.K (NaN ⇒ GiaiMang dùng KMacDinh), Huong, Handle,
   ZDau = NaN(DauTho.Z) ? nút.Z + dấu(Huong)·ChenhDau : (DauTho.NguonZ == "z" && dv.ZThatTuyetDoi ? Z : CaoSan + Z) — đúng quy tắc bước 1, kể cả cảnh báo
   "Z thật có thể là cao độ TUYỆT ĐỐI" (báo một lần, sửa 18/12: trước đó XData z của đầu bị hiểu là tuyệt đối);  dấu: xuống −1, lên +1, ngang 0 (PB tieu-chuan N18).
   Nút đã là đầu ⇒ CanhBao "hai đầu trùng chỗ", bỏ đầu sau.
5. Gắn tủ họng (HongTho): như bước 4 với DsHong; tạo nút Hong mới tại tâm tủ, Z = CaoSan + Hong.CaoVan (dv.Hong null ⇒ 1,20 — H.2.12), nối bằng đoạn NhanhHong
   DN = HongTho.Dn > 0 ? HongTho.Dn : Hong.Dn (null ⇒ 50), L = khoảng cách bằng + |Δz|, NguonDn "hong", Khoa "hong:<handle>".
6. Ống đứng: tên = OngDungTho.Ten, rỗng ⇒ chữ ChuTho "ongdung" gần nhất ≤ 1 m; nhóm theo tên, marker không tên nhóm theo vị trí tương đối (khoảng cách bằng ≤ DsOngDung,
   khác tầng; hợp nhất union–find; cụm không tên có hai ký hiệu cùng tầng ⇒ TachTruc: đi từ tầng thấp lên, ghép một-một tham lam theo khoảng cách bằng ≤ DsOngDung,
   ký hiệu thừa mở trục mới + CanhBao "nên đặt tên trục" — sửa vòng 1). Mỗi marker gắn vào mạng tầng mình như bước 4 (DsDau); không chạm ⇒ nút lẻ + CanhBao "ống đứng <tên> tầng <t> không chạm ống".
   Sửa vòng 1 (14/12), áp cả bước 1–3: tầng trộn ống Z thật với ống Z NaN mà |Z thật| < max(0,1; DsNut), TL_Z_THAT tắt ⇒ coi Z rác, lấy cao tim ống + CanhBao; Z lệch cao tim ống
   quá ngưỡng ⇒ CanhBao riêng "Ống <khoá>: Z = … khác cao độ tim ống … không nối". Chỉ số không gian ô 1 m duyệt theo cột (DuyetO, O(Lx + Ly)); vượt 1e6 ô ⇒ dừng,
   CanhBao "kiểm đơn vị bản vẽ (INSUNITS)".
   Trong nhóm sắp theo CaoSan; nối từng cặp liền nhau bằng đoạn OngDung, L = |Δz| + khoảng cách bằng, Khoa "dung:<tên>#<chỉ số tầng dưới>",
   Dn = Dn marker (bất kỳ marker > 0) | chữ "dn" ≤ 1 m | DN lớn nhất các đoạn chạm nút dưới (NguonDn "lan" ⇒ tô cam thẻ Đoạn ống + CanhBao "DN ống đứng <tên> đoán" — PB tieu-chuan G8) | 0.
7. Chữ DN (ChuTho "dn", giá trị v): đoạn cùng tầng gần nhất có hình chiếu trong đoạn và khoảng cách bằng ≤ DsChuDn; Dn == 0 ⇒ Dn = v, NguonDn "chu".
8. Lan DN: "đường chạy" = chuỗi đoạn nối qua nút bậc 2 loại Thuong (co, nối thẳng); dừng ở đầu phun, chữ T, ống đứng, họng, nguồn. Trong một đường chạy có đúng một
   giá trị DN > 0 ⇒ gán cho đoạn Dn = 0, NguonDn "lan"; nhiều giá trị khác nhau ⇒ giữ 0. Còn 0 ⇒ thẻ Đoạn ống (cam).
9. Nguồn sprinkler: dq.Nguon có ⇒ điểm gần nhất trên mạng tầng đó trong 2·DsDau (tách đoạn nếu cần) ⇒ nút Loai Nguon; không chạm ⇒ CanhBao (GiaiMang báo lỗi).
   dq.Nguon null ⇒ (a) UngVienNguon chạm mạng ≤ 2·DsDau (thành phần có nhiều đầu phun nhất, rồi van báo động trước công tắc dòng chảy — D1f, rồi Z thấp nhất) ⇒ nút Nguon; (b) không có ⇒ ứng viên = nút bậc 1
   loại Thuong; xếp: DN đoạn kề lớn nhất ↓, Z ↑, tầng ↑ ⇒ chọn đầu.
   Nguồn mạch họng riêng (PB tieu-chuan N17): mỗi thành phần KHÔNG chứa nguồn sprinkler mà có tủ ⇒ nguồn = dq.NguonHong nếu nằm trong thành phần đó, ngược lại
   nút bậc 1 Thuong có DN đoạn kề lớn nhất ⇒ MangOng.NutNguonHong; thành phần này KHÔNG đếm vào SoThanhPhanRoi. Tự lấy đầu ống hở, hay điểm bấm không chạm mạch họng nào ⇒ CanhBao kèm toạ độ, tầng (review cuối đợt D, V-1:
   ống họng vẽ hở 0,2 m từng làm PB thấp 29,8 % mà không báo).
10. BFS từ nguồn (và từng nguồn họng): thành phần không chứa nguồn mà có đầu phun ⇒ SoThanhPhanRoi++ + CanhBao. Đánh Id liên tục; Ke đầy đủ.
    Id nút theo (tầng, x, y, z làm tròn mm), Id đoạn theo (nút nhỏ, nút lớn, DN), không theo thứ tự vẽ (D1b 22/12): bộ giải hoà nhau thì lấy chỉ số nhỏ, trước đó xoá vẽ lại
    một ống đúng chỗ cũ làm PB đổi ở ≈ 5 % mạng nhiều vòng (tới 5,8 lần) — ca G9m.
    HOÀ NHAU (D1c 22/12): hai chiều dài / diện tích lệch ≤ `TriSoTl.HOA` = 1e-6 là bằng nhau (nhiễu số thực ở toạ độ VN2000 ≈ 1e-9) ⇒ hai đường / hai khe của vòng dài bằng nhau: phía ỐNG NHỎ hơn
    (Σ L/DN⁵, `Bac` — phía bất lợi, và nhà lật gương cho cùng kết quả: D1f). Hai khe của vòng, hai cách đi trong khối nhiều vòng bằng hẳn nhau (nhà đối xứng, tải hai bên có thể lệch) ⇒ tính CẢ HAI, lấy PB lớn (review cuối đợt D, A-1; trước đó
    xoay bản vẽ là PB đổi tới 34 % ở vòng đơn, 80 % ở khối nhiều vòng). Còn lại bằng hẳn mới theo toạ độ: điểm gắn đầu / tủ / nguồn `GanHon` (x nhỏ, rồi y nhỏ), Dijkstra lấy nút trước có Id nhỏ, `ThuTuC07` so chiều dài làm tròn 0,1 mm (mốc lệch 0,03 mm để khoảng chia đều kiểu 8450/8 mm không rơi đúng mép — D1d). Nhiều ứng viên nguồn như nhau (cụm van cùng số đầu + cùng Z, hay đầu ống hở cùng DN + cùng Z) ⇒ lấy theo
    toạ độ + CanhBao "chọn nguồn bằng nút Nguồn…" (`BaoHoa`); hai block cách ≤ `CUM_VAN` = 3 m (van báo động + công tắc dòng chảy) là MỘT cụm, không cảnh báo (D1d). Còn lại theo thứ tự vẽ (hiếm, không sửa): từ ba đầu ống trở lên nằm sát nhau cỡ `TL_DS_NUT`.
    L: giữ đúng L của bước 5–6 cho đoạn NhanhHong, OngDung (KHÔNG ghi đè — PB tieu-chuan G7); đoạn khác theo bước 1.
```

### 4.3 Tỉa mạng, khối vòng, cấu trúc E / n / x — `GiaiMang` (W3)
Mọi bước làm trên TẬP CHỈ SỐ riêng của bộ giải, KHÔNG sửa `m` (3.6).
```
Vào: tập đầu hoạt động H (vùng tính, mục 4.5), tủ bất lợi c* (mục 4.7.2, chọn trên mạng CHƯA tỉa) hoặc không.
1. Tỉa lá: lặp bỏ nút bậc ≤ 1 không thuộc H ∪ {nguồn, c*}. Đầu phun ngoài vùng còn trên đường đi ⇒ coi như nút Thuong (đầu đóng, q = 0).
2. H có đầu không nối nguồn ⇒ Loi. (Các Loi cấu hình còn lại của bản 2 bỏ hết — bước 4.)
3. KHỐI (PB tieu-chuan C2 — thay "μ ≥ 2 ⇒ Loi"): Tarjan tìm khối song liên + cây khối–khớp. Giữ các khối nằm trên đường (cây khối–khớp) từ khối chứa nguồn tới
   khối chứa mỗi phần tử của H ∪ {c*}; khối khác (vòng tầng khác, vòng không mang đầu hoạt động) ⇒ bỏ (Q = 0), ghi kq.KhoiBo + ThongTin "bỏ k khối vòng không mang nước".
   Phần còn lại = chuỗi CẦU (một đoạn) và KHỐI VÒNG (khối ≥ 2 đường rời cạnh giữa hai khớp e — phía vùng, x — phía nguồn; nguồn trong khối ⇒ x = nguồn).
4. PHÂN DẠNG (bản sửa 3 — thay các Loi "đầu trên chu trình / lưới / hai phía điểm cấp / không trên một cung" của bản 2; hướng phiên điều phối 08/12):
   CAY       = không còn khối vòng nào.
   B212      = mọi khối vòng còn lại là VÒNG ĐƠN (số đoạn = số nút của khối) VÀ không đầu nào của H nằm trên vòng VÀ (khối vòng vùng B_v, bước 5) x ∉ R_A
               VÀ dv.LuonGiaiMang = false.
   GIAI_MANG = mọi trường hợp còn lại: hàng nối CẢ HAI nhánh vòng (Hình B.1 C/D [7336:567–569]), đầu trên chu trình, lưới, khối nhiều vòng (mỗi tầng một vòng
               + 2 ống đứng nối — PB tieu-chuan C2), vùng hai phía điểm cấp vòng, hoặc LuonGiaiMang. kq.CachGiai ghi dạng.
   Thuyết minh theo dạng: CAY ⇒ "B.2.8–B.2.11"; B212 ⇒ "B.2.12 [7336:741–743]: tính như mạng cụt, 50 % lưu lượng mỗi nửa vòng (quy ước nút n [KBT:22])";
   GIAI_MANG ⇒ "phương pháp giải mạng (cân bằng lưu lượng tại nút, áp nút duy nhất), CÙNG công thức Phụ lục B: ΔP = Q²·L/(100·K_T) (B.2.5/B.3.11), q = K·√P (B.2.2),
   Z = H/100 (B.3.9); lưu lượng mỗi nhánh vòng theo sức cản thật, thay cho quy ước 50 % mỗi nửa vòng của B.2.12 [7336:741–743]" (chữ in: `TrinhBayTl.CC_GIAI_MANG`; review cuối đợt D, C-3: vòng đơn cũng là đối tượng của B.2.12).
5. (B212) Khối vòng vùng B_v = khối vòng trên đường nguồn → H GẦN H nhất (CAY ⇒ r = nguồn, sang bước 7). R_A = nút của B_v có cây con (ngoài B_v) chứa đầu thuộc H.
6. (B212) CUNG (quy ước B.2.12 theo [KBT:22] "tính bình thường tới nút cuối vùng (n), sau n mỗi nửa vòng mang ½ lưu lượng" — PB tieu-chuan C1):
   |R_A| = 1 ⇒ cung = {m}, n = m.  |R_A| ≥ 2 ⇒ B_v bỏ x là một đường; cung = đoạn ngắn nhất của đường đó chứa mọi R_A (luôn có với vòng đơn), hai đầu a, b.
   n thử LẦN LƯỢT a và b (cả 4.4–4.8), lấy phương án PB lớn hơn, Qbom lớn nhất của các ứng viên [KBT:58] (thiên an toàn; ghi PhuongAnDauChuDao). Đoạn cung mang Q cộng dồn như ống chính cụt (B.2.10.10–13).
7. (CAY, B212) Cây sprinkler T_sp = cung + các cây con treo ở nút cung, gốc r = n (B212) hoặc r = nguồn (CAY).
   E = điểm hợp dòng (LCA) của H theo gốc r: bắt đầu ở r, còn đúng MỘT nhánh con chứa toàn bộ H và nút hiện tại không thuộc H ⇒ đi xuống nhánh đó.
   Phần sprinkler cần giải (4.4) = cây con của E (mọi H nằm trong đó; nhánh khác của trục mang Q = 0).
8. (CAY, B212) Đường trục = E → … → r (= n) → [B_v: hai nửa n → x] → … cầu … → [vòng đơn chuyển tiếp: hai nửa e → x] → … → nguồn.
   Vòng đơn có ĐÚNG hai đường e → x (hai nửa vòng; nửa qua cung đi ngược chiều cung — quy ước "nửa vòng" [KBT:22]); mỗi nửa mang ½ Q (B.2.12 [7336:741–743]).
   Họng rẽ trong cây con của E ⇒ 4.7.1c (D1 22/12: so áp tại đúng nút rẽ, bỏ cách cũ "so áp họng tại E"). Họng rẽ ở nút trên vòng của trục ⇒ 4.7.1.
9. (GIAI_MANG) Không có E / cung / hai nửa: toàn bộ mạng hoạt động (sau bước 1, 3) giải một lần bằng GiaiLuoi (4.4), nguồn = nút nguồn quét.
```

### 4.3b B.2.12 MỞ RỘNG cho MỌI cấu hình vòng (C4 — người dùng chốt 18/12 #14 "mạch vòng là chia 1/2"; thiết kế 19/12, THẮNG bước 4–8 của 4.3 khi khác)
Mặc định `TL_PP_VONG` = "½ Q mỗi nửa cho mọi cấu hình vòng"; "Giải mạng mọi trường hợp" giữ làm tuỳ chọn (`LuonGiaiMang`). Không `LuonGiaiMang` ⇒ dạng chỉ còn "cay" | "b212"
(mọi trường hợp trước đây ra "giai_mang" nay ra "b212"). VÒNG ĐƠN cho ĐÚNG số cũ (G9, G9c, G9d, G9f giữ đáp số 1e-9).
**Ý:** mỗi khối vòng B mang nước (sau bước 1, 3) quy về CUNG S (cây cụt trong B nối các điểm vùng vào B) + MỘT **đoạn tương đương** n → x mang dòng chảy qua khối,
`a_tđ = max(A_1, A_2)/4`, A_k = Σa trên nửa k (vì P_x = P_n + max_k Σa·(Q/2)² + dz; Σdz không phụ thuộc đường, dz_tđ = (z_n − z_x)/100). Quy hết các khối ⇒ mạng hoạt động thành
CÂY T gốc nguồn ⇒ giải đúng như CAY: E = điểm hợp dòng của H trong T, GGA trên cây con của E (đoạn tương đương là một "ống" a_tđ) + kiểm chéo đặc tính đóng; đi trục E → nguồn:
ống thật ⇒ `QuaDoan`, đoạn tương đương ⇒ `HaiNua(nửa 1, nửa 2, cung)` (giữ nguyên so họng trên nửa, Q/2 + QVT sau j).
```
Khối B (≥ 2 đoạn), x = khớp phía nguồn (chaKhoi; khối gốc: x = nguồn).
1. R_B = nút v ∈ B dẫn tới vùng: v ∈ H, hoặc v ≠ x là khớp có cây khối–khớp phía dưới chứa đầu thuộc H. R_B rỗng (khối chỉ sống vì c*) ⇒ không quy, không vào T
   (nhánh họng đi qua như hiện tại). Khối nằm DƯỚI khớp tách vùng (mỗi nhánh mang một phần vùng — trước đây giai_mang) quy y như vậy.
2. CUNG S = cây Steiner của R_B trong B, trọng số L: Kou–Markowsky–Berman (Dijkstra từ mỗi R trong B · cây khung nhỏ nhất trên khoảng cách · nở thành đường · cây khung
   nhỏ nhất của hợp · tỉa lá ∉ R_B). Hai cây dài bằng nhau ⇒ cây XA NGUỒN hơn (`LCung` = L·(1 − 1e-6·tổng khoảng cách hai mút tới nguồn): tránh x, phía an toàn, như vòng
   đơn), vẫn bằng ⇒ cây ống NHỎ hơn (thêm 1e-9·DN vào `LCung`, D1d: trước đó xoay bản vẽ làm PB lệch 9 %); vẫn bằng (lưới đều) ⇒ theo `TrucHoa` (D1g). So có dung sai `HOA_CUNG` = 5e-9 m.
   KMB là gần đúng (cây dài ≤ 2 lần cây ngắn nhất).
   `TrucHoa` (D1g): số đo phân xử khi mọi thứ bằng nhau = toạ độ theo hai trục của CHÍNH mạng: trục 1 từ x tới trọng tâm R_B (trùng x thì tới nguồn), trục 2 vuông góc, chiều về phía khối nặng hơn
   (Σ L·khoảng lệch; cân thì về phía nguồn). Không theo trục X, Y của bản vẽ ⇒ xoay, lật gương nhà cho cùng cung; hàm tuyến tính của vị trí ⇒ cộng dồn dọc ống, cắt khúc không đổi. Trước D1g nhiễu
   số thực (1e-16) chọn thay: chia một ống thành hai khúc đổi PB ở 13 % lưới đều 3 × 3 (tới 6,7 %), lưới ngẫu nhiên tới 15 %. Phân xử theo X, Y (đã thử) thì hết lỗi cắt khúc nhưng nhà lật gương lệch tới 28 %.
   |R_B| = 1 ⇒ S = {e}. Vòng đơn ⇒ S = vòng bỏ khe lớn nhất giữa hai R liên tiếp (x tính là nút thường; hoà với khe qua x ⇒ bỏ khe qua x; hai khe
   khác hoà nhau ⇒ bỏ khe ít tổn thất hơn, D1d; vẫn bằng ⇒ bỏ khe để lại nhánh cụt dài hơn, phía bất lợi, D1g).
3. x ∈ S (điểm cấp nằm giữa vùng trên vòng — "vùng hai phía", trước đây giai_mang) ⇒ n = x, KHÔNG có hai nửa: S là cây cụt gốc x, đoạn B ngoài S bỏ (Q = 0).
   ThongTin "điểm cấp x nằm giữa vùng tính trên vòng: tính mạng cụt hai phía từ x, bỏ khe vòng xa nhất (thường thiên an toàn)".
4. x ∉ S ⇒ ĐIỂM VÀO: hai đường RỜI NÚT (chỉ chung x) từ x tới S (S gộp một đích), tổng Σa nhỏ nhất = luồng chi phí nhỏ nhất 2 đơn vị trên đồ thị tách nút
   (nút ≠ x của B ngoài S: vào → ra sức chứa 1; mỗi đoạn hai chiều sức chứa 1 chi phí a; nút S → đích chi phí 0; Suurballe hoặc Bellman-Ford).
   Nhiều cặp đường cùng Σa (lưới đều) ⇒ chi phí khi TÌM đường là a·(1 + 5e-8·(TrucHoa(u) + TrucHoa(v))) (D1g); PB vẫn tính bằng a thật.
   Lần 1 cấm vào S tại nút là đầu phun; không đủ 2 đường ⇒ lần 2 cho phép. Hai đường dừng ở n1, n2 ∈ S (có thể trùng).
   n1 = n2 (luôn vậy khi |R_B| = 1) ⇒ n = n1, nửa k = đường k đảo chiều (n → x).
   n1 ≠ n2 ⇒ ỨNG VIÊN n ∈ {n1, n2}; n = n1: nửa 1 = đường 1 đảo (n1 → x), nửa 2 = đường trong S n1 → n2 + đường 2 đảo (n2 → x) (đoạn S ghi hậu tố "/2" như hiện tại);
   n = n2 đối xứng. Vòng đơn ⇒ đúng hai nửa của bản cũ (n = a: nửa thẳng a → x, nửa ngược qua cung a → b → x).
   Cây T trong B: S gốc n (cung mang Q cộng dồn như ống chính cụt, B.2.10.10–13) + đoạn tương đương n → x.
5. CHỌN ứng viên: tích các khối có 2 ứng viên ≤ 16 tổ hợp ⇒ giải hết, lấy PB lớn nhất; > 16 ⇒ leo lần lượt từng khối tới khi áp không
   tăng nữa, một lượt theo PBSp, một lượt theo PBHong, một lượt tìm Q_CT NHỎ nhất cho `qNho` (D1f) (D1d: PB = max hai đường, mỗi lượt không phụ thuộc áp tại lăng; leo theo PB chung thì dãy phương án đã thử, `qNho`, số đầu của
   vùng đổi theo P lăng). So với thử hết tổ hợp, 300 lượt trên 150 chuỗi ngẫu nhiên 6–8 vòng (D1f): PB, Qbom không lượt nào
   thấp hơn; Q_CT nhỏ nhất cao hơn ở 2 lượt (0,04 %).
   Mỗi phương án một dòng PhuongAnDauChuDao ("Nút n = …: PB = …, Qbom = …"), tên n theo NHÃN của phương án được chọn; đuôi "— lấy PB lớn hơn (B.2.12, quy ước [KBT:22])" chỉ ở
   dòng được chọn. Bơm lấy Qbom lớn nhất của mọi phương án (`LayQLonHon`, [KBT:58] — D1b). Cảnh báo phát sinh trong từng phương án giữ riêng (`Rieng`); chỉ cảnh báo của
   phương án được chọn vào kq.CanhBao (D1: C4-4, C4-5). `NangHon`: PB bằng nhau (họng riêng quyết định) ⇒ lấy PB_sp lớn hơn. Vùng tự động chỉ nhận khi MỌI phương án n đã thử đều
   Q_CT ≥ Q_yc (`qNho`, D1c): xét riêng phương án có PB lớn hơn thì số đầu của vùng đổi theo áp tại lăng, tăng P lăng mà PB tụt (đo được 0,5329 → 0,4379 MPa).
6. Đoạn tương đương nằm TRONG cây con của E (khối dưới khớp tách vùng): Q_tđ lấy từ GGA ⇒ mỗi nửa Q_tđ/2; ghi từng đoạn hai nửa (DuongVong 1/2, P nút trên nửa = P_n + Σ);
   kiểm max(P_x,1; P_x,2) = P_x của GGA ≤ 1e-9 (không đạt ⇒ kq.Loi "lỗi nội bộ"). Chuỗi kiểm soát qua đoạn tương đương ⇒ cộng các đoạn nửa thắng với Q/2.
   Tủ rẽ tại j trên một nửa của khối này ⇒ Q/2 từ n tới j, Q/2 + QVT từ j tới x (4.7.1c). {P_x,1; P_x,2} của mọi khối ghi `kq.PxKhoi` (song song NutKhoi) (D1: C4-7).
   Đánh số: độ dài đoạn tương đương = L nửa thắng; nút trên hai nửa được nhãn sau đường chính (bảng NÚT / ĐOẠN không dòng nào thiếu nhãn).
7. HỌNG: nút rẽ j = nút CÓ NƯỚC SPRINKLER đầu tiên gặp khi đi từ tủ c* (`DuongToi`: đường ÍT SỨC CẢN NHẤT Σa, D1f; trước đó ít đoạn vẽ nhất nên ống vẽ cắt khúc
   làm nước đi đường dài). Ống thiếu DN chỉ đi khi không còn đường khác; tủ đúng giữa khe ⇒ rẽ vào nút xa nguồn hơn, vẫn bằng ⇒ Id nhỏ (D1g). Tập đích = nút của mạng con S + nút trục + nút HAI NỬA đã chọn của MỌI khối (không phải
   cả khối); nhánh c* → j có thể đi qua đoạn khối ngoài hai nửa (mang QVT). j = E, trên trục, hoặc trên nửa của khối trên trục ⇒ 4.7.1 (HaiNua như cũ); j dưới E ⇒ 4.7.1c.
8. GIAI_MANG chỉ còn khi LuonGiaiMang. Cảnh báo SoTruc = 2 giữ. CachGiai giữ chuỗi "b212" (JSON phiên, UI, ca thử dùng chuỗi này).
9. Thuyết minh `BuocVong`: MỖI khối một dòng (vòng đơn | khối nhiều vòng m đoạn | x giữa vùng): n, x, P_x,1, P_x,2, lấy max; căn cứ "TCVN 7336:2021 B.2.12 [C29] — mỗi nửa vòng ½ Q;
   quy ước nút n [KBT:22]; khối nhiều vòng / hàng nối hai nhánh / lưới: hai nửa = hai đường rời nút ít sức cản nhất, cung = cây cụt nối các điểm vùng — QUY ƯỚC NGƯỜI DÙNG
   CHỐT 18/12 (#14), không phải điều khoản riêng". KqDoan thêm số khối (nhóm dòng theo khối; bản cũ gộp DuongVong của mọi khối vào một).
10. ĐỐI CHIẾU (D3 22/12): `CachGiai` = "b212", hoặc mạch họng RIÊNG có vòng tính ½ QVT ⇒ `DoiChieuMang` giải mạng thêm, cùng vùng H, cùng h*, ở MỌI tủ chung mạch, lấy PB lớn nhất (review cuối đợt D, A-5; trước đó chỉ tủ của cách ½ Q);
    mạch họng riêng: R_c* của giải mạng, không lấy lại số ½ QVT (A-6, C-9) ⇒ `PBMang`, `QctMang`, tên tủ (`LoiMang` khi giải không ra) ⇒ K19 (4.9). Số vào bơm vẫn là ½ Q.
```
Ca thử (`Thu10_MangOng.cs`): G9, G9c, G9d, G9f giữ số cũ · G9b (2 tầng, mỗi tầng một vòng + 2 ống đứng) ⇒ "b212", hai nửa đúng đường ít sức cản, P_x = P_n + max(A_1, A_2)·Q²/4 + dz
(1e-9), mỗi ống đứng Q_CT/2; bản LuonGiaiMang ⇒ "giai_mang" như cũ · G9e Hình B.1 C ⇒ "b212" không lỗi, hàng tính cụt; vùng hai phía điểm cấp ⇒ "b212", n = x, số tay cụt hai phía ·
G9g MỚI vùng tách ở khớp trên hai vòng đơn ⇒ "b212", P_x(GGA) = max hai nửa, cân bằng nút, kiểm chéo đặc tính đóng ≤ 1e-9 · G17 ca 0, 1 (lưới, không LuonGiaiMang) ⇒ "b212", < 5 s.

### 4.4 Giải phần sprinkler: giải mạng GGA + đặc tính đóng để kiểm chéo / trình bày — `GiaiLuoi`, `DacTinh`, `GiaiMang` (W3)
Bản sửa 3 (PB tieu-chuan C3, cad C2, day-du C3 + hướng phiên điều phối): bỏ "hàm mở" (lồng chia đôi ≈ 50^(số cấp)) VÀ bỏ đặc tính dạng bảng của bản 2; MỌI dạng
giải bằng CÙNG một bộ giải toàn cục đa thức `GiaiLuoi`; đặc tính dạng đóng chỉ để KIỂM CHÉO và viết thuyết minh đúng điều khoản B.2.10/B.2.11.
**Mạng con S** (`LuoiCon`, chỉ số cục bộ, dựng từ tập chỉ số riêng — không sửa m): CAY / B212 ⇒ cây con của E, nguồn = E; GIAI_MANG ⇒ toàn mạng hoạt động, nguồn = nút
nguồn quét, tủ c* (chung mạch) QCoDinh = QVT. Đầu mở = H (K, ZDau); đoạn: a = L/(100·K_T) | A·L/100. Nhánh chỉ dẫn tới tủ không vào S; tủ rẽ dưới E ⇒ QCoDinh(j) = QVT (4.7.1c).
**Phương trình** (cột áp H = P + z/100, MPa): đoạn u→v: H_u − H_v = a·Q·|Q| (B.2.5/B.3.11 + phần Z của B.3.9); đầu mở i: q_i = K_i·√(max(0, H_i − ZDau_i/100))
(= K·√(P − P0), P0 = (ZDau − z)/100 — DẪN XUẤT từ B.2.2 [7336:571–581] + B.2.8/B.2.9 [7336:675–677], không phải điều khoản riêng); cân bằng nút: Σ Q vào = Σ Q ra + q_i + QCoDinh_i.
**GGA** (`GiaiLuoi.Giai`, Todini–Pilati 1988, cách EPANET; đầu mở = "đoạn" nối nút i với bể ảo cột áp ZDau_i/100, sức cản 1/K², một chiều):
```
khởi tạo (khoiDau null): q đầu = K·√0,05; Q đoạn = tổng q đầu phía xa theo cây BFS từ nguồn (đoạn ngoài cây BFS: 1e-3 l/s)
lặp k = 1..100:
  mỗi "đoạn" l (ống + đầu mở): R_l = a_l | 1/K²;  g_l = 2·R_l·max(|Q_l|, 1e-6);  p_l = 1/g_l;  y_l = p_l·R_l·Q_l·|Q_l|
     (đầu mở Q_l ≤ 0 ⇒ đóng: p_l = 1e-12, Q_l = 0; đầu đang đóng mà H_i > ZDau_i/100 ⇒ mở lại với Q_l = K·√(H_i − ZDau_i/100), không theo Newton từ Q ≈ 0 — D1)
  ma trận đối xứng xác định dương A (nút ≠ nguồn): A_ii += p_l, A_ij −= p_l;  vế phải F_i = −Σ_ra(Q_l − y_l) + Σ_vào(Q_l − y_l) − QCoDinh_i
     + Σ p_l·H_cố_định (đoạn tới nguồn / bể ảo của đầu mở)
  giải A·H = F bằng LDLᵀ THƯA, thứ tự BẬC NHỎ NHẤT tham lam (kề lưu Dictionary<int,double>; cây ⇒ khử lá trước, không lấp ⇒ O(N); vòng ⇒ lấp nhỏ)
  Q_l ← Q_l − y_l + p_l·(H_u − H_v)
  dừng khi Σ|ΔQ|/Σ|Q| ≤ 1e-10, hoặc đã ≤ 1e-6 mà vòng này còn hơn 0,7 lần vòng trước (nền nhiễu số thực của đoạn Q ≈ 0; Newton đang hội tụ thì giảm nhanh hơn — D1);
     thêm 1 vòng Newton sau khi đạt ⇒ sai số ≪ 1e-9 cho kiểm chéo; GiaiMang kiểm SaiSo cân bằng nút ≤ `SAI_SO_MAX` = 1e-6 (D1d: đoạn Q ≈ 0 có
     p = 1/G_MIN = 1e7 nên riêng làm tròn H đã lệch 1e-9; ngưỡng 1e-9 cũ báo "lỗi nội bộ" ở mạng hợp lệ, dễ gặp khi cao độ gốc lớn)
  quá VONG_TUYEN = 20 vòng mà chưa xong (D3): đoạn có g_l < G_TUYEN = 1e-8 tính tuyến tính ΔH = ½·G_TUYEN·Q (p_l = 2/G_TUYEN, y_l = Q_l); lệch ≤ ½·1e-8·|Q| MPa. Lý do: đoạn ngắn cỡ lớn mang
     lưu lượng nhỏ có g_l < G_MIN, mỗi vòng chỉ sửa được g_l/G_MIN phần sai. Đã thử và BỎ: hạ dần G_MIN (ma trận suy biến, còn sót mạng không ra)
không hội tụ ⇒ KqLuoi.Loi "lỗi nội bộ: GGA không hội tụ" (GiaiMang chép vào kq.Loi, không ném)
```
**Tìm áp nguồn theo q1** (`GiaiTheoQ1`): f(P_ng) = min_i q_i(P_ng)/q1 − 1 tăng đơn điệu theo P_ng (mạng thụ động, mọi cột áp tăng theo cột áp nguồn).
lo = min_i[(q1/K_i)² + (ZDau_i − z_ng)/100] (f(lo) ≤ 0 vì ma sát ≥ 0); hi = lo + 0,1, nhân đôi bước tới f(hi) ≥ 0; chia đôi tới (hi − lo) ≤ 1e-13·max(1, |hi|)
(≤ 200 vòng, mỗi vòng `Giai` khởi động ấm từ nghiệm trước). Đầu chủ đạo h* = argmin q_i/q1 TỰ RA (không cần lặp đổi đầu như bản 2 — 4.6).
**Kiểm chéo + trình bày** (CAY / B212 mà mọi P0 bằng nhau, |Δ| < 1e-12, KHÔNG có tủ rẽ dưới E — QVT chảy trong vùng thì đặc tính đóng không gộp được; orchestrator "kiểm chéo hai cách"):
```
DacTinh XayDung(u):  ds = (u ∈ H ? [Dau(K_u, P0_u)] : []);  foreach con c: ds += QuaDoan(XayDung(c), a_(u,c), (z_c − z_u)/100);  return Gop(ds)
Q_CT(đóng) = XayDung(E).Q(P_E của GGA);  kq.SaiSoKiemCheo = |Q_CT(đóng) − Q_CT(GGA)|/Q_CT;  > 1e-9 ⇒ kq.Loi "lỗi nội bộ: hai cách lệch"
```
Gộp cùng P0 `B = (Σ√B_i)²` chính là B.2.10.6 QI = 2·Q2-a, B.2.10.9 Bp = Q²/Pa, B.2.10.12 Q = √(Bp·Pb), B.2.11.3 Q' = Q·√(Pa/P'a) [7336:699–739] viết chung;
qua đoạn B' = B/(1 + a·B), P0' = P0 + dz. Thuyết minh bước 2 (4.9) viết theo các điều đó, SỐ lấy từ GGA (trùng ≤ 1e-9). Khác P0 (nhiều cao độ) hoặc GIAI_MANG ⇒
`Gop` trả null, không kiểm chéo; thuyết minh ghi "giải mạng (cân bằng nút), cùng công thức PL B" + mất cân bằng nút ≤ 1e-6 lần Q nguồn (lớn hơn ⇒ lỗi chặn).
Khi mọi P0 = 0 (không chênh cao), cây ⇒ kết quả trùng lõi TS (MAU, GOC) tới sai số làm tròn — ca vàng bắt buộc của bộ giải (mục 7.3 ca G1–G3).

### 4.5 Vùng tính, Stt, n, Ω, q1, Q yêu cầu — `VungTinh`, `GiaiMang` (W3)
```
Ứng viên vùng: đầu phun nối nguồn, cùng tầng với đầu khởi đầu h0, (DaGiac/Chon: trong đa giác của TangVung).
{a_n, a_d, góc} = BuocDau(ứng viên)  — a_n: trung vị bước giữa hai đầu kề nối thẳng qua ống (không qua đầu khác) dọc nhánh; a_d: trung vị khoảng cách vuông góc
          giữa hai nhánh kề (nhánh = đường chạy mang đầu, hướng trội = góc); đầu cụt nối nhánh bằng ống ngắn ≤ LMAX_ONG_NGAN = 1 m (arm-over / ống xuống
          vẽ trên mặt bằng — quy ước plugin, KHÔNG phải trị số quy chuẩn) ghép cặp qua nút rẽ của ống ngắn; thiếu ⇒ 3 m (quy ước plugin) + chuỗi cảnh báo
          trả qua out canhBao (review v2 18/12): TuDong đưa vào canhBao bộ giải ⇒ kq.CanhBao (thuyết minh, dòng KQ); DaGiac / Chon không dùng a_n·a_d cho Stt ⇒ bỏ.
DaGiac | Chon:  H = đầu trong đa giác; Stt = DienTich(đa giác); h0 = đầu xa nhất (4.6); đa giác vẽ = đa giác người dùng.
                Đầu nằm TRÊN cạnh (lệch ≤ 1 mm: đa giác bắt điểm đúng đầu phun) thuộc vùng (D1f; trước đó bỏ sót im lặng đầu trên cạnh phải / trên).
TuDong:   thứ tự O = ThuTuC07(h0):  lấy đường h0 → nút rẽ (trên mạng chưa tỉa, Dijkstra theo L); với từng nút v trên đường (từ h0 đi về nút rẽ):
            MỌI đầu ứng viên mà đường về của nó gặp đường h0 lần đầu tại v là MỘT nhóm (cả hai phía tê — mã sửa vòng 1, thay "nhóm con theo nhánh con");
            trong nhóm: h0 đứng đầu, rồi theo chiều dài đường ống từ v TĂNG dần ⇒ hai phía tê xen kẽ, đầu gần nút trước ("hàng cuối lấy đầu gần nút" [KBT:23, 39, 60]);
          Hai đường về gốc bằng hệt nhau (h0 giữa cạnh xa của vòng đối xứng) ⇒ đi CẢ HAI, nhóm xếp theo khoảng cách từ h0 tới chỗ rẽ (D1f). a_n, a_d, góc đo trên O (đầu của h0 trước).
          O = nối các nhóm theo thứ tự v. (Lưới hàng nhánh "cây lược": nhóm đầu = hàng I (nhánh của h0 + nhánh đối diện cùng chữ T, xen kẽ); nhóm sau = hàng II…)
          n0 = số đầu nhỏ nhất để DienTichO(O[0..n0), a_n, a_d, góc) ≥ Smin (hết ứng viên ⇒ lấy tất cả)
          HÀNG CUỐI lấy dở một nhóm đầu ngang nhau (cùng chỗ rẽ, cùng khoảng cách, cùng cỡ ống) ⇒ tính MỌI cách lấy, đi theo TẬP đầu từng mức (mỗi tập giải một lần), kể cả khi vùng còn phải nới vì thiếu S hay Q; giữ PB lớn nhất, Qbom lớn nhất
            (review cuối đợt D, A-2; `CACH_MAX` = 70 cách, đủ mọi cách tới 8 đầu ngang nhau; trước đó theo số hiệu nút, xoay nhà 180° làm PB đổi tới 74 %). Sáu cách xếp cố định là KHÔNG đủ: sót 1 trong 6 000 nhà ngẫu nhiên.
          lặp n = n0, n0+1, …:  H = O[0..n);  Stt = DienTichO(H, a_n, a_d, góc);  giải (4.4, 4.6, 4.7)
                                 dừng khi Q_CT ≥ Q_yc ở MỌI phương án nút n (`qNho`, 4.3b bước 5) hoặc hết ứng viên (⇒ KHÔNG ĐẠT B.3.1). Không tự tăng q1 [KBT:62].
          Họng CHUNG mạch: cả vòng lặp n chạy riêng cho TỪNG tủ (`MoiTu`, 4.7.2) ⇒ mỗi tủ một vùng, số đầu của riêng nó (D1c). Họng RIÊNG mạch: vùng y như khi không có họng.
          Đa giác VẼ = BaoLoiO(H, …) (chỉ để khoanh trên sơ đồ; nhãn ghi Stt = diện tích HỢP ô, không phải diện tích đa giác vẽ).
Mọi cách: n = |H|;  Ω = Stt/n (KẾT QUẢ, quy tắc 05/11 [KBT:13, 16]);  q1 = TL_Q1 nếu nhập, ngược lại Ω·i (q1min [KBT:14]);
          HeSoCt5 = (ApDungCt5 && vùng gồm MỌI ứng viên của tầng && Stt < Smin) ? Stt/Smin : 1  (Bảng 1 CT5 "có thể giảm" [7336:170], Bảng 3 CT4 [7336:242]);
          Q_yc = Qmin·HeSoCt5.  Thuyết minh ghi rõ có áp CT5 hay không.
DienTichO(H, a_n, a_d, góc) (PB tieu-chuan N1 — bỏ "bao lồi ô vuông" vì phình diện tích vùng chữ L): xoay toạ độ −góc; mỗi đầu ⇒ ô [x ± a_n/2] × [y ± a_d/2];
          diện tích HỢP bằng nén toạ độ (dải x đã sắp × đoạn y gộp) — O(n² log n), đủ cho vùng ≤ vài trăm đầu ([KBT:11] "diện tích các đầu hoạt động bố trí trên bản vẽ").
          shortcut: O(n² log n), nâng lên quét có cây đoạn khi vùng > 2 000 đầu.
```

### 4.6 Chọn đầu chủ đạo (bất lợi nhất) — `GiaiMang` (W3)
```
Ứng viên khởi đầu: (a) đầu xa nhất theo chiều dài đường ống từ nguồn; (b) đầu có ZDau lớn nhất (hoà ⇒ xa nhất) [KBT:58–59; B.1.9 gạch 1 [7336:541]].
Mạch vòng: Dijkstra tự cho đầu xa nhất ≈ nửa chu vi [KBT:59].
TuDong: (a) ≠ (b) ⇒ chạy CẢ HAI vùng; kết quả chính = phương án PB lớn hơn; Qbom = max hai phương án (bơm lấy Qmax, Hmax [KBT:58]); ghi PhuongAnDauChuDao.
(b) lỗi ⇒ kq.Loi "… (phương án (b), đầu cao nhất …)" (D1c): không biết PB của (b) thì không lặng lẽ lấy (a). Cảnh báo của vùng ít đầu hơn / phương án đã bỏ thì bỏ theo.
Trong một vùng: GiaiTheoQ1 (4.4) ⇒ h* = argmin q_i/q1 (= 1 sau giải), không cần lặp đổi đầu; h* ≠ h0 ⇒ ThongTin "đầu bất lợi về thủy lực khác đầu xa nhất".
NHIỀU đầu xa (hoặc cao) như nhau — dài bằng nhau, cùng cỡ ống, nhà đối xứng — ⇒ mỗi đầu một lần tính đủ (tối đa 8), lấy PB lớn nhất, Qbom lớn nhất (`TuDongHoa`, D1f): vùng hai phía có thể
khác nhau (thiếu nhánh, khác K). Đo được PB 0,108 thay vì 0,151 MPa khi chọn theo toạ độ.
(c) Đầu bất lợi nhất về THỦY LỰC (`BatLoiNhat`, đợt E): (a), (b) có thể rơi vào cụm nhánh dày hoặc nhánh ống to, PB thấp hơn vùng khác tới một nửa. Ứng viên = mọi đầu cuối nhánh + mọi đầu nằm trên vòng
(tầng ≤ 60 đầu: mọi đầu), xếp theo áp ước lượng ở nguồn; giải đủ vùng C07 của từng đầu, song song. PB lớn hơn (a), (b) thì vùng đó là kết quả chính. Giới hạn: `VungMax` = 120 vùng mỗi cụm (cụm = các đầu cùng khối vòng
gần nhất trên đường về nguồn), mạng vòng tính theo số đoạn vòng phải giải (`MANG_DOAN`, `VONG_DOAN`), KHÔNG theo đồng hồ; `VungMs` = 10 giây chỉ là chốt an toàn. Cụm trên vòng bị cắt ⇒ dò thêm giữa nhánh của đầu nặng nhất (`DoGiuaNhanh`).
Vùng còn lại sau khi chọn:
- `VungQ`: vùng cho Qbom lớn nhất khi TẬP đầu khác vùng PB (cùng tập đầu, hoặc hai Q lệch ≤ 1e-9 ⇒ null). Bơm, bể, bảng TỔNG lấy Q của vùng này; H lấy của vùng PB [KBT:58 "Qmax, Hmax"].
- `VungGon` (K20, chỉ đối chiếu): đầu gốc = đầu lấy vùng và đầu có q nhỏ nhất của 3 vùng C07 có PB lớn nhất, tối đa 12 đầu gốc; vùng = các đầu GẦN NHẤT quanh đầu gốc đo thẳng trên mặt bằng
  (cách đều ⇒ đầu có đường ống về nguồn dài hơn trước), thêm dần tới khi đủ S và Q_yc. Không đòi hơn vùng C07 ⇒ null. Đa giác, chỉ họng, hoặc (c) dừng vì `VungMs` ⇒ không dò.
- `VungChuaThu` (K21) = số ứng viên (c) chưa giải + số vùng giải lỗi (`VungLoi`). Chỉ hết giới hạn ⇒ CẢNH BÁO, `VungLoi` > 0 ⇒ KHÔNG ĐẠT (người dùng chốt 24/12): nhà nhiều đầu cuối nhánh hơn giới hạn phải khoanh đa giác vùng bất lợi, hoặc nâng `VungMax`.
Thuyết minh ghi "đầu chủ đạo: nút 1 (handle …), q1 = …, đầu khởi đầu vùng h0 = …".
```

### 4.7 Từ E về nguồn: khối vòng B.2.12, họng, đường về bơm — `GiaiMang`, `HongBom` (W3)
**4.7.1 Đi trục (CAY, B212).** Bộ cộng dồn của "chuỗi kiểm soát": ΣΔP_ngang, ΣΔP_đứng (đoạn OngDung hoặc |Δz| ≥ 0,7·L), danh sách đoạn. Bắt đầu tại E với chuỗi = đường h* → E.
```
HAI ĐƯỜNG kiểm soát đi song song (D1c 22/12; `Di.Pd[t]`, `Di.Cd[t]`): t = 0 từ đầu chủ đạo h*, t = 1 từ tủ c* (chưa có cho tới nút rẽ j). Áp nút ghi bảng P = max(Pd[0]; Pd[1]).
Q = Q_CT (+ QVT khi tủ rẽ dưới E, 4.7.1c);  Pd[0] = P_E của GGA;  Pd[1] = P_E + chênh khi tủ rẽ dưới E
mỗi đoạn trên trục (xa → gần):  Pd[t] += a·Q² + (z_xa − z_gần)/100;  cộng ΔP vào bộ cộng dồn của TỪNG đường; ghi KqDoan
  tại nút rẽ họng j (họng CHUNG mạch):  P_hong(j) = PVT_tu + Σ_nhánh c*→j [a·QVT² + (z_xa − z_gần)/100]
        Pd[1] = P_hong(j), bộ cộng dồn của đường 1 = tổn thất nhánh. KHÔNG bỏ đường nhỏ hơn tại j: 20 % cục bộ (B.3.13) của hai đường khác nhau, so tại j rồi bỏ thì PB thấp
        tới 8,9 % (đo 22/12) ⇒ cả hai đi tiếp, so ở bơm (4.7.3)
        "không thể có hai áp suất khác nhau tại một điểm … lấy giá trị áp suất lớn hơn" (B.2.11.3 [7336:733]); áp nút lấy max, KHÔNG cộng [KBT:41]
        từ j về nguồn: Q = Q_CT + QVT (B.3.8 [7336:810–814])
  qua mỗi VÒNG ĐƠN (e → x, hai nửa k = 1, 2 của 4.3 bước 8), mỗi nửa mang Q/2 (B.2.12 "50% lưu lượng nước tính toán cho mỗi nửa vòng" [7336:741–743]):
        P_x,k = P_e + Σ_{đoạn ∈ nửa k} [a·Q_k² + dz];  P_x = max(P_x,1, P_x,2) (nửa bất lợi quyết định [KBT:22, 57]);
        mỗi đường t lấy nửa bất lợi của CHÍNH NÓ (Pd[t], bộ cộng dồn); cả hai nửa vào bảng ĐOẠN (NuaVong = true, DuongVong = k)
        họng rẽ tại nút j THUỘC nửa k: so max tại j trên nửa k; từ j tới x nửa k mang Q/2 + QVT, nửa kia Q/2 (tương tự lõi TS so max sau đoạn
        vòng đầu — PB tieu-chuan C1; mọi nút của vòng đơn đều thuộc một trong hai nửa)
PNguon = max(Pd[0]; Pd[1]);  QNguon = Q
Tủ ẢO (không tủ trên bản vẽ, họng chung) đặt TẠI nguồn: so max(P, R_ảo) tại nguồn và QNguon = Q_CT + QVT (PB tieu-chuan N16).
  Khác lõi TS CÓ CHỦ Ý: TS so max(P, PVT) SAU đoạn vòng ĐẦU (F12 bước 6), plugin so tại nút rẽ (nguồn) TRƯỚC đường về bơm ⇒ khi họng thắng hai cách lệch đúng
  ΔP đoạn về bơm đầu tiên (ca G1c ghi số lệch); khi họng không thắng hai cách trùng (G1b).
```
**4.7.1c Tủ rẽ TRONG vùng, j dưới E** (CAY, B212; D1 22/12, thay "so áp tại E, ống thật chỉ mang QVT"). Căn cứ quy tắc người dùng: [KBT:25] ống mang Qsp + QVT, chia 2 nếu vòng,
so áp tại nút nối; [KBT:41] so tại nút họng rẽ ra, lưu lượng họng cộng vào ống từ nút rẽ về bơm, cột áp bơm theo đường lớn hơn.
```
j ∈ S (nút có nước của cây con E):  QCoDinh_j = QVT ⇒ GiaiTheoQ1 (q_i, áp nút đã xét QVT chảy từ j về E)
        chênh = P_họng(j) − P_sp(j),  P_họng(j) = PVT_tu + Σ_nhánh c*→j [a·QVT² + dz]
j trên NỬA k của khối dưới E (n → … → j → … → x):  nửa k mang Q/2 từ n tới j, Q/2 + QVT từ j tới x; nửa kia Q/2
        P_x − P_n = [a_trước·Q² + a_sau·(Q + 2·QVT)²]/4 + dz  ⇒ trong GGA: hai ống nối tiếp a_trước/4, a_sau/4 qua nút phụ j lấy ra 2·QVT, x trả lại QVT;
        nửa kia nặng hơn (a_kia·Q² lớn hơn) ⇒ thay bằng một ống a_kia/4, giải lại một lần
        chênh = P_họng(j) + Σ_{j→x}[a·(Q/2 + QVT)² + dz] − P_x
chênh > 0 ⇒ áp họng lớn hơn: mọi áp nút của S ghi bảng dời ĐỀU + chênh, giữ q_i (như 4.7.1b bước 2; quy ước plugin, không phải B.2.11.3 đầy đủ)
chênh như nhau từ j tới E ⇒ vào trục với Pd = {P_E; P_E + chênh}; bộ cộng dồn: đường 0 = h* → E, đường 1 = c* → j (→ x) → E theo lưu lượng GGA
kq.DoiAp = max(0; chênh);  ApHong = P(j) − nhánh;  ThongTin "tủ họng bất lợi rẽ trong vùng sprinkler …".  Mạng cây: PB, Q trùng GIAI_MANG (1e-9, ca G9i, G9k)
```
**4.7.1b GIAI_MANG** (một lần giải cả mạng, họng theo quy tắc "lấy max, không cộng, không tăng lưu lượng đầu" [KBT:25, 41]):
```
1. GiaiTheoQ1(S, q1) với tủ c* (chung mạch) QCoDinh = QVT ⇒ P_ng(sp), q_i, Q_CT = Σ q_i, Q mọi đoạn (đã gồm QVT)
2. HỌNG: ĐÔNG CỨNG mọi q_i thành QCoDinh (mạng chỉ còn lưu lượng cố định ⇒ phân lưu không đổi khi đổi áp nguồn, mọi áp nút dời ĐỀU):
   chênh = PVT_tu − P_van(c*) tại P_ng(sp) (tủ ảo: R_ảo − P_ng(sp));  Pd = {P_ng(sp); P_ng(sp) + chênh};  PNguon = max(Pd);  mọi P nút += max(0; chênh) = kq.DoiAp
   (cùng ý B.2.11.3 [7336:733] "lấy giá trị áp suất lớn hơn" — số đầu giữ q_i, đúng như cách so max tại nút của 4.7.1)
3. QNguon = Q_CT + QVT (chung mạch) | Q_CT; hai chuỗi kiểm soát (từ h*, từ c*) đi ngược về nguồn, so ở bơm (4.7.3), mỗi bước theo đoạn có Q CHẢY VÀO lớn nhất
   (tổng ΔP + dz mọi đường bằng nhau vì áp nút duy nhất ⇒ chỉ cách tách PDĐ1/PDĐ2 phụ thuộc đường chọn); KqDoan một dòng mỗi đoạn, chiều theo dấu Q (PDau = phía hạ lưu)
4. Nguồn TRONG khối vòng hay ngoài đều như nhau; phần cầu + vòng chuyển tiếp đã nằm trong S (không chia ½ Q); đường về bơm 4.7.3 như mọi dạng
```
**4.7.2 Họng nước vách tường** (QCVN 10 PL H, quy tắc người dùng 01/11):
```
QVT = SoTia · QTia  (q lăng tra Bảng H.7 theo chiều cao tia đặc, đường kính lăng, DN họng [PLH:186–206]; dùng cho ống, bơm, bể [KBT:42, 48])
QHmin = SoTia · QMin1Tia (Bảng H.5/H.6 [PLH:145–184]) — kiểm QTia ≥ QMin1Tia (K9) và vào Q bơm tối thiểu (4.8)
L_tinh = ChiPhanVuot ? max(0, LVoiThuc − LVoiH7) : LVoiThuc        // mặc định = cách người dùng (cộng toàn bộ); tùy chọn H.2.7 CT1 [PLH:219]
PVT_tu = PLang + Kp·QTia²·L_tinh/100   (MPa; h = Kp·q²·l (m) [4513:5–12], /100 đổi m → MPa; Kp theo đường kính vòi [4513:18–19])  — PLang = cột vòi LVoiH7 của Bảng H.7
Tủ bất lợi c*, CHUNG mạch (D1b, D1c 22/12) ⇒ mỗi tủ nối nguồn là MỘT trường hợp tính đủ (`MoiTu`: vùng tự động riêng, giải, về bơm), c* = tủ cho PB LỚN NHẤT; Qbom = lớn nhất của
           mọi trường hợp [KBT:58]. Lý do: ống từ nút rẽ về nguồn mang Q_sprinkler + QVT, chọn theo tổn thất chỉ có QVT làm PB thấp 8–19 % khi tủ nặng nhất rẽ trong vùng (ca G9l).
           Đã thử và BỎ: gom tủ theo nút nối (sai với vòng chỉ có tủ, hai phía rẽ khác nhau); một vùng chung cho mọi tủ (thêm đầu cho tủ này làm đổi kết quả của tủ kia);
           thêm đầu tới khi mọi tủ cùng đủ K1, K2 (vùng to vô lý). PhuongAnDauChuDao ghi 6 tủ PB lớn nhất + tủ cho Qbom lớn nhất.
           RIÊNG mạch ⇒ c* = argmax PB_VT, PB_VT = R_c + cục bộ của chính mạch đó + z nguồn họng/100 (D1c: mỗi tầng có thể một mạch, chọn theo R_c làm PB_VT thấp 0,4473 → 0,2485 MPa);
           R_c = PVT_tu + Σ_{đường c→nguồn}[a·Q² + dz], Q = QVT; mạch có VÒNG (D3, `Mang.MaHong`): qua khối vòng mỗi nửa ½ QVT, lấy nửa tổn thất lớn hơn (LuonGiaiMang ⇒ giải mạng), CHỌN c* theo
           số giải mạng (theo ½ QVT thì tủ sát chỗ cấp của vòng nặng nhất). Một tủ: ½ QVT ≥ giải mạng luôn đúng (phân lưu thật tiêu hao ít nhất). (Cả SoTia tia lấy ở c*: nhánh mang QVT — thiên an toàn;
           thuyết minh GHI RÕ là quy ước đơn giản hoá so với H.2.11 CT2 "số tia từ mỗi tủ không lớn hơn 2" và gạch 3 "2 tia từ 2 tủ khác nhau" [PLH:227–229] — PB tieu-chuan G5)
Không có tủ trên bản vẽ ⇒ tủ ảo tại nguồn: R = PVT_tu + a_nh·QVT² + DzNguon/100, a_nh theo LNhanh, DN = Hong.Dn
Mạch RIÊNG: trục sprinkler chỉ mang Q_CT; mạng họng giải riêng từ nguồn họng (MangOng.NutNguonHong của thành phần chứa c*; tủ cùng thành phần nguồn sprinkler mà chọn
            Riêng ⇒ dùng nguồn sprinkler): PB_VT = R_c* (tới nguồn họng) + đường về bơm với QVT + cục bộ + (z_nguồn họng − z_B)/100 − PH;
            PB = max(PB_sprinkler, PB_VT) + CanhBao "mạch họng riêng: nếu bơm riêng thì xét riêng cột áp". Tủ không thuộc thành phần nào có nguồn ⇒ tủ ảo + CanhBao (N17)
ApHong (5.2.23): áp tại van tủ c* trong kịch bản tính = P(j) − Σ nhánh(j→c*) − dz  (≥ PVT_tu)
```
**4.7.3 Đường về bơm** (thẻ "Về bơm", phần KHÔNG vẽ trên bản vẽ, như `vong` của lõi TS): mỗi dòng DoanVeBom:
`Q_d = (CaQ || Hut) ? QNguon + QVT (họng riêng) + QNgoai : SoTruc == 1 ? QNguon : QNguon/2` (PB tieu-chuan N6: mặc định 1 trục ⇒ cả Q, không chia đôi hai lần; QNgoai: D3), `P += a·Q_d²`
(không Δz: chênh cao nguồn – bơm vào Z ở 4.8). SoTruc = 2 mà phần tính đã có vòng (B212 chia ½ / GIAI_MANG phân lưu) ⇒ CanhBao "đã xét vòng trên bản vẽ; 2 trục cấp chia thêm — kiểm lại".
Họng RIÊNG mạch cùng bơm (D1f; [KBT:24], [KBT:41]): dòng đánh dấu `CaQ` (ống góp sát bơm) hoặc `Hut` mang Q_CT + QVT ở CẢ PB_sp và PB_VT; dòng không đánh dấu tính cho từng mạch
+ câu nhắc "ống chung hai mạch phải đánh dấu" (có Q ngoài nhà cũng nhắc). Cảnh báo khi khai RIÊNG mà tủ rẽ từ ống đang cấp đầu phun (`GhiDnTu`; PB thấp hơn thật 7–18 %) và khi có tủ không nối nguồn (D1e).
Dòng `Hut` kiểm v ≤ 2,8 m/s. `PJ` = P sau dòng cuối (so với PJ lõi TS khi mạng phẳng).
**So HAI ĐƯỜNG ở bơm** (`HoanTat`, D1c 22/12; [KBT:41] "áp cột bơm theo max(đường sprinkler, đường họng)"): mỗi đường t tính đủ mọi số hạng của nó,
`PB_t = P_ĐP,t + PDĐ_t + 0,2·PDĐ_t + (z_ĐP,t − z_B)/100 − P_H` (B.3.13: 20 % tổn thất dọc đường của CHÍNH đường đó; đường về bơm tính vào cả hai) ⇒ `PB = max(PB_0; PB_1)`;
`PBSp`, `PBHong`, `ThayPBHai` ghi vào thuyết minh bước "So cột áp hai đường"; `HongThang` = (PB_1 > PB_0). Tự kiểm đồng nhất thức PB (4.8) cho từng đường.

### 4.8 Bơm, cục bộ, bể, áp lớn nhất — `HongBom`, `GiaiMang` (W3)
```
PDĐ1 = ΣΔP_ngang, PDĐ2 = ΣΔP_đứng của chuỗi kiểm soát (gồm đường về bơm, coi là ngang)
PCB  = 0,2·(PDĐ1 + PDĐ2)                     — B.3.13 "tổn thất cục bộ (bao gồm cả tổn thất trong bộ điều khiển) … bằng 20% tổn thất dọc đường" [7336:872]
       | ΣP_CB1 + P_CB2 (người dùng nhập)       — B.3.9 [7336:816–836], B.3.12 [7336:854–870] (chế độ Chi tiết; không cộng 20 %)
P_ĐP = P1 (đường đầu phun) | PVT_tu (đường họng);  z_ĐP = ZDau(h*) | z_van(c*); in ra số của đường quyết định (4.7.3)
Z    = (z_ĐP − ZBom)/100                     — B.3.9 "Z = H/100" [7336:834]
PH   = (ZNuoc − ZBom)/100                    — áp đầu vào bơm (B.3.9 [7336:836]); thuyết minh ghi "tổn thất ống hút đã tính ở dòng Hut của thẻ Về bơm, không trừ lại ở P_H"
PB   = P_ĐP + PDĐ1 + PDĐ2 + PCB + Z − PH     — B.3.9 [7336:818]
       tự kiểm: |PB − (PJ + PCB + (z_nguồn − ZBom)/100 − PH)| ≤ 1e-9 (đồng nhất thức: Σdz trên đường đã nằm trong PJ)
PB_m = 100·PB  (cùng quy ước Z = H/100; lõi TS dùng 101,972 ⇒ lệch ≈ 2 %; thuyết minh CẢ HAI chế độ in hệ số đã dùng — PB tieu-chuan G6)
QHmin = Hong ? SoTia·QMin1Tia : 0
Qbom = max(Q_CT + QVT, Q_yc + QHmin) + QThem + QNgoai   — B.3.8 [7336:810–814] + quy tắc người dùng "QBmin = tổng; QTK = max(Qtt, QBmin)" [KBT:15, 25]
       (PB tieu-chuan N5); NhanhQbom ghi nhánh thắng; nước ngoài nhà ⇒ K18; QThem = H.2.3 [PLH:208–210] (chỉ bơm + bể)
W_bể = 3,6·(TPhut/60)·(Qbom − QNgoai) + 3,6·TNgoaiH·QNgoai  (m³)  — B.3.15 [7336:876] (t theo Bảng 1), B.3.16 [7336:878] (họng cùng t), H.2.9 [PLH:222], H.1.3.3 [PLH:101]
HTinhMax = max(PB; H bơm chọn/100), H bơm chọn = TrinhBayTl.ChonBom (số nhập TL_BOM_H; trống ⇒ PB làm tròn lên bội 5 m): bơm lắp thật có H lớn hơn PB nên mọi áp lớn nhất dưới đây tính theo số này; PB, ApHong giữ nguyên (24/12)
ApBoDieuKhien (B.3.14 ≤ 1 MPa [7336:874]; PB tieu-chuan C4):  ViTriBdk "tram_bom" ⇒ HTinhMax + PH (áp sau bơm, thiên an toàn);  "nguon" ⇒ PNguon + HTinhMax − PB (áp tại điểm nguồn quét; mạch họng riêng: trừ PBSp)
ÁP LỚN NHẤT ở điểm làm việc (PB tieu-chuan C4 — kiểm ở chỗ áp CAO, không chỉ chỗ áp thấp): với MỌI tủ / MỌI đầu phun quét được nối nguồn (kể cả ngoài vùng):
       P_max(e) = HTinhMax + PH − (z_e − ZBom)/100   (bỏ mọi tổn thất ⇒ cận trên, thiên an toàn; z_e = z_van | ZDau)
       ApTuMax = max tủ; DsTuVuot = tủ có P_max > 0,4 (K10, chung mạch) hoặc > 0,45 (K17, mọi tủ);  ApDauMax, DsDauVuot = đầu có P_max > 1 (K6b)
       (đây là áp ĐỘNG ở lưu lượng tính toán; áp thủy tĩnh tại Q = 0 của H.2.6 cần đường đặc tính bơm — không làm, mục 1.1)
```

### 4.9 Kiểm, đánh số, trình bày — `GiaiMang`, `TrinhBayTl` (W3)
**Lỗi chặn (`KetQuaMang.Loi`, không ra số):** dv.I / Qmin / Smin / TPhut không hợp lệ (NaN, ≤ 0) — lỗi NHÓM (thiếu / ngoài bảng) do `ThamSoTl.DocVao` báo, GiaiMang
KHÔNG tra bảng lại (PB day-du G1); không có nguồn; vùng không có đầu; đoạn trong phần tính thiếu DN ("Đoạn thiếu DN: <khoá> tầng <t> — nhập ở thẻ Đoạn ống hoặc
PCCC_TT_GAN Dn"); DN không có ở CẢ HAI loại Bảng B.2 (có ở loại kia ⇒ dùng + CẢNH BÁO, PB day-du N4) / không có trong B.1; ô "-" (null) của Bảng B.1 ở cột độ nhám đã
chọn (DN100–150 nhám nhỏ nhất — PB tieu-chuan G3); lỗi nội bộ (GGA không hội tụ, kiểm chéo lệch > 1e-9, cân bằng nút — 4.4). Cấu hình vòng / lưới KHÔNG còn là lỗi (GIAI_MANG, 4.3).

**Phép kiểm (`SoTinh.ThemKiem`)** — bảng đủ ở `02_LUAT_TINH/LUAT.md` (W6):
| # | Kiểm | Điều kiện | Căn cứ | Không đạt ⇒ |
|---|---|---|---|---|
| K1 | Lưu lượng hệ | Q_CT ≥ Q_yc | B.3.1 [7336:749–757] | KHÔNG ĐẠT |
| K2 | Cường độ trung bình vùng tính | Q_CT/Stt ≥ i | B.1.9 gạch 4 [7336:547] | KHÔNG ĐẠT |
| K3 | Diện tích vùng tính | Stt (hợp ô) ≥ S, hoặc vùng gồm mọi đầu (áp CT5 khi bật) | Bảng 1 [7336:147–170] | KHÔNG ĐẠT |
| K4 | Ω = Stt/n | ≤ Ω_max | quy tắc người dùng 05/11 (C07, CHƯA CÓ NGUYÊN VĂN TCVN) | CẢNH BÁO |
| K5 | Vận tốc mọi đoạn có Q (cả về bơm) | v ≤ 10 m/s; ống hút ≤ 2,8 m/s | B.1.9 gạch 2 [7336:543] | KHÔNG ĐẠT |
| K6 | Áp mọi đầu hoạt động (đã tính; họng quyết định ⇒ cộng max(DoiAp; PB − PBSp), kể cả họng riêng cùng bơm; D1b, D1c, D1d) | P ≤ 1 MPa | 5.1.4 [7336:244] | KHÔNG ĐẠT |
| K6b | Áp lớn nhất MỌI đầu quét được (cận trên 4.8) | P_max ≤ 1 MPa | 5.1.4 [7336:244] | CẢNH BÁO (liệt kê đầu, "cần giảm áp / chia vùng") |
| K6c | Tính nhanh: áp lớn nhất đầu trong vùng (cận trên P_vùng = áp nút hàng cuối; `TrinhBayTs`) | P_vùng ≤ 1 MPa | 5.1.4 [7336:244] | CẢNH BÁO (cận trên như K6b; review v2 18/12 hạ từ KHÔNG ĐẠT) |
| K7 | Áp đầu chủ đạo | P1 ≥ P_min hãng | catalogue (CHƯA CÓ NGUYÊN VĂN) | CẢNH BÁO |
| K8 | Áp bộ điều khiển (theo TL_VI_TRI_BDK) | ≤ 1 MPa | B.3.14 [7336:874] | KHÔNG ĐẠT (ghi "trừ khi thông số kỹ thuật cho phép") |
| K9 | Lăng họng | QTia ≥ QMin1Tia | Bảng H.5/H.6 [PLH:145–184] | CẢNH BÁO |
| K10 | Áp tại họng khi kết hợp (chung mạch): ApHong của c* VÀ P_max MỌI tủ (4.8) | ≤ 0,4 MPa | 5.2.23 [7336:360] | CẢNH BÁO (liệt kê tủ "cần giảm áp") |
| K11 | Nguồn K | không đầu nào dùng TL_K, không đầu nào có K ĐOÁN (nhãn chữ, tên block, ghi chú chung — D2) | B.2.2 "lấy từ tài liệu kỹ thuật" [7336:579] | CẢNH BÁO |
| K12 | Đầu chủ đạo đúng | min q_i/q1 = 1 ± 1e-9 sau GiaiTheoQ1 (h* = argmin) | B.3.4 [7336:784] | THÔNG TIN |
| K13 | Khoảng cách giữa các đầu (đầu vùng tính, dọc nhánh + giữa nhánh) | ≤ L_max (Bảng 1) và ≥ 1,5 m | Bảng 1 [7336:149–158], 5.2.22 [7336:358]; [KBT:13, 30] | KHÔNG ĐẠT (PB tieu-chuan N7) |
| K14 | Họng chung mạch: DN ống sprinkler mà TỪNG tủ rẽ vào (`DnTu`: ống kế, về phía nguồn, sau nút đầu tiên trên đường tủ → nguồn có nước tới đầu phun bất kỳ; hai phía dài bằng nhau ⇒ DN nhỏ hơn) | mọi tủ ≥ DN65 | QCVN 10 H.2.15 [PLH:234] | CẢNH BÁO, liệt kê tủ (PB tieu-chuan N13, day-du N9; D1b) |
| K15 | Tia đặc họng | CaoTia ≥ max(CaoTiaMin H.2.7, cao phòng); DN50 mà QTia > 4 l/s ⇒ dùng DN65 | H.2.7 [PLH:214–218], CT2 [PLH:220] | CẢNH BÁO (PB tieu-chuan N3) |
| K16 | Số tia ở một tủ | SoTia ≤ 2 (plugin đặt cả SoTia ở c*) | H.2.11 CT2 [PLH:229] | CẢNH BÁO "đã quy ước đặt n tia ở một tủ (thiên an toàn)" (PB tieu-chuan G5) |
| K17 | Áp giữa van và đầu nối họng (P_max mọi tủ, 4.8) | ≤ 0,45 MPa | QCVN 10 H.2.6 câu cuối [PLH:213] | CẢNH BÁO "giải pháp giảm áp lực dư" (áp thủy tĩnh H.2.6 không kiểm — mục 1.1) |
| K18 | Nước chữa cháy ngoài nhà (hiện khi thuộc diện hoặc đã nhập Q ngoài; D3) | không có mức đạt: câu `NhacNgoai` (cộng / KHÔNG cộng, Q = 0, giờ bể so H.1.3.3, cột áp tuyến ngoài nhà chưa tính) + dòng TỔNG | 2.3.1, 2.3.2, Bảng C.1; H.1.3.3 [PLH:101–106]; H.1.5.3 [PLH:128] | CẢNH BÁO |
| K19 | ½ Q mỗi nửa vòng so với giải mạng (dạng b212, hoặc mạch họng riêng có vòng; D3) | áp SAU BƠM PB + PH (in đúng số đem so; giải mạng lấy tủ nặng nhất) và Q_CT (cùng tủ) ≥ 99 % giải mạng; PB + PH ≤ 1,5 lần (`TriSoTl.MANG_THIEU`, `MANG_DU`) | ½ Q: chốt 18/12 #14; hai ngưỡng: quy ước plugin | CẢNH BÁO "chọn Giải mạng mọi trường hợp"; `LoiMang` ⇒ THÔNG TIN |
| K20 | Đối chiếu vùng gọn `VungGon` (chỉ hiện khi vùng gọn đòi hơn; 4.6) | PB và Qbom của vùng gọn ≤ của vùng C07 | vùng C07 [KBT:23, 60]; vùng gọn: quy ước plugin, không phải điều khoản | CẢNH BÁO; bơm giữ theo vùng C07 |
| K21 | So đủ các vùng tính (chỉ hiện khi `VungChuaThu` > 0; 4.6) | `VungChuaThu` = 0 | bơm lấy số lớn nhất của các phương án [KBT:58]; giới hạn số vùng: quy ước plugin | CẢNH BÁO; `VungLoi` > 0 ⇒ KHÔNG ĐẠT |
| K22 | Bơm đã chọn (chỉ hiện khi nhập TL_BOM_Q hoặc TL_BOM_H) | Q ≥ Qbom; H ≥ PB_m (số cần in làm tròn LÊN: `TrinhBayTl.LenSo`) | B.3.8, B.3.9 | KHÔNG ĐẠT |
| K23 | Bể đã chọn (chỉ hiện khi nhập TL_BE) | V ≥ W bể | B.3.15, B.3.16; H.2.9, H.1.3.3 | KHÔNG ĐẠT |

v = 4·Q/1000/(π·(d/1000)²), d = đường kính trong của hàng Bảng B.2 đã chọn (OD − 2·dày) hoặc d tính toán Bảng B.1 (sửa L4 của F).

**Đánh số nút** (một nhãn dùng chung cho bảng, sơ đồ CAD, khung 3D): số nguyên tăng từ 1 theo thứ tự tính:
```
k = 1
DanhNhanh(c): với mỗi con của c (phía xa) xếp theo chiều dài tới đầu xa nhất GIẢM dần: DanhNhanh(con); rồi Nhan(c) = k++   (hậu tự: đầu xa nhất trước)
Bước 0: mọi NutMang.Nhan, DoanMang.Nhan của m = "" (lần tính trước không để lại nhãn — PB cad N10).
Đường chủ đạo v0 = h* … E … n … (mỗi khối vòng: đường thắng, rồi đường còn lại) … x … nguồn:
   với mỗi vj: các nhánh bên gắn vào vj (không thuộc đường), xếp như trên ⇒ DanhNhanh(gốc nhánh); rồi Nhan(vj) = k++
Đoạn: Nhan = "<nhãn nút xa>-<nhãn nút gần>" (đoạn cung dùng lại ở đường 2: thêm hậu tố "/2" trong bảng); dòng về bơm: "B1", "B2", …; bơm "B".
Nút / đoạn ngoài phần tính: không nhãn. Chỉ ghi Nhan cho phương án ĐƯỢC CHỌN (n = a hay b, 4.6 (a)/(b)).
```
**Bảng** (`BangKq`, tô màu dòng theo kiểm):
- NÚT: Nút | Loại | z (m) | P (MPa) | q đầu = K·√(P − P0) (l/s) | Q nhánh bên vào (l/s) | Căn cứ (B.2.2/B.2.9 · B.2.10.12/B.2.11.3 · B.2.12 · max SP–VT).
- ĐOẠN: Đoạn | DN | d (mm) | L (m) | K_T hoặc A | Q (l/s) | v (m/s) | ΔP = Q²·L/(100·K_T) (MPa) | Δz/100 (MPa) | P xa → P gần | Ghi chú (½Q B.2.12, đứng, hút).
- TỔNG: Q_yc · Q_CT (B.3.1) · Stt · n · Ω · q1 · i_tb · P_ĐP · PDĐ1 · PDĐ2 · PCB · Z · PH · PB (B.3.9) · PB (m) · Qbom (B.3.8, nhánh thắng) · W bể · v_max · áp bộ điều khiển (vị trí) · áp họng · áp lớn nhất tủ / đầu.
- PHƯƠNG ÁN (khi đã lưu ≥ 1): `PhienThuyLuc.BangPhuongAn()`.
**Bước tính (`BuocTinh`)**, mỗi bước: công thức → ký hiệu + đơn vị → số thay vào (SoVn.Viet) → kết quả → căn cứ:
1 Thông số thiết kế (tra bảng; Stt, n, Ω, q1, K đổi đơn vị, P1 = (q1/K)²) · 2 Đường chủ đạo h* → E: mỗi đoạn `P_g = P_f + Q²·L/(100·K_T) + Δz/100`;
tại nút có nhánh bên: "B = (Σ√B_i)² = …; Q = √(B·(P − P0)) = …" (CAY/B212 cùng P0, kiểm chéo ≤ 1e-9) hoặc "giải mạng: P, Q từng nút/đoạn ở bảng" · 3 Vòng (B212: cung, n, hai nửa, Q/2, lấy max — quy ước [KBT:22];
GIAI_MANG: ghi câu căn cứ của 4.3 bước 4 + sai số cân bằng nút) · 4 Họng (PVT_tu, R tại j, so sánh; ghi quy ước n tia ở một tủ) ·
5 Về bơm (số trục) · 6 Bơm (họng chung mạch: trước hết "So cột áp hai đường" `ThayPBHai`, D1c; PDĐ1, PDĐ2, PCB, Z, PH, PB, PB_m với hệ số 100, Qbom = max(…) ghi nhánh thắng) · 7 Bể · 8 Áp lớn nhất tủ / đầu. Nhánh bên KHÔNG viết từng bước (đủ trong bảng NÚT/ĐOẠN để kiểm tay).

### 4.10 Tra bảng — `Bang7336.TraNhom`, H.7, K (W2)
```
nhóm 1, 2, 3, 4.1:  H rỗng hoặc < 10 ⇒ Bảng 1 [7336:149–154]; 10 ≤ H ≤ 20 ⇒ Bảng 3 nước [7336:211–234], dải: H ≤ 12 ⇒ 0; ≤ 14 ⇒ 1; ≤ 16 ⇒ 2; ≤ 18 ⇒ 3; ≤ 20 ⇒ 4
                    (t, LMax vẫn Bảng 1; căn cứ CT4 Bảng 1 [7336:168]); H > 20 ⇒ Loi "ngoài Bảng 3: nhập tay i, Q, S".
nhóm 4.2:           Loi "nhóm 4.2 chỉ có trị số dung dịch chất tạo bọt (Bảng 1): ngoài đợt 1".
nhóm 5, 6, 7:       S, t, LMax từ Bảng 1 [7336:156–158]; i, Q nước từ Bảng 2 [7336:182–195] theo h_x: ≤ 1 | ≤ 2 | ≤ 3 | ≤ 4 | ≤ 5,5;
                    h_x > 5,5 ⇒ Loi (CT5 Bảng 2 [7336:207]); nhóm 7 nước "-" ⇒ Loi; nhóm 7 t = "(10-25)" ⇒ TL_T Thieu (CT(2) [7336:162]);
                    H > 10 ⇒ HeSo = 1 + 0,1·⌈(H − 10)/2⌉ nhân vào i, Q (CT3 Bảng 2 [7336:203] "tăng 10% cho mỗi 2 m chiều cao tăng thêm"), Nguon Tinh,
                    CanhBao "CT3: phần lẻ 2 m làm tròn LÊN (chờ người dùng chốt)"; người dùng vẫn ghi đè (PB day-du N8).
                    H > cao độ cuối Bảng 3 (max CaoDen JSON = 20) ⇒ Loi "Phòng cao … m > 20 m: ngoài phạm vi 5.2.2 TCVN 7336:2021 — nhập tay i, Q" (sửa vòng 1).
Phụ lục A: CT3 [7336:501] (kho trong cơ sở nhóm 1 lấy theo nhóm 2) = ghi chú ở ô chọn nhóm + nút ?; CT4 [7336:503–507] nhóm 2 tải trọng cháy > 1400 / > 2200 MJ/m²
                    ⇒ ThamSoTl nhân i, Q với HeSoPlA (1,5 / 2,5) theo TL_HE_SO_PLA (PB tieu-chuan N9); CanCuBang ghi hệ số đã nhân.
Ω_max mặc định: nhóm 1–3 ⇒ 12, còn lại 9 (giống LoiTs.OmegaMax).
H.7: ChonH7(DN họng, lăng ưu tiên, chiều cao cần): dòng có chiều cao ≥ cần NHỎ nhất (giữa hai dòng ⇒ dòng CAO hơn + ghi chú); lăng ưu tiên "-" ở dòng đó ⇒ lăng kế lớn hơn
                    + ghi chú; không có ⇒ null (Thieu); cột P theo L_H7 ∈ {10, 15, 20}.
B.2: OngTheoDn(loại, DN) — không có ở loại đã chọn ⇒ hàng mac_dinh loại kia + CẢNH BÁO (vd DN200 ⇒ hàn điện 219×4,0*, "ống mạng ngoài nhà"); không loại nào ⇒ Loi.
K: Bang7336.DoiK — gpm/psi^0,5 ≈ ×0,759805 · l/(min·bar^0,5) ≈ ×0,0527046 · TCVN B.2.2 ×10 · lõi ×1 (định nghĩa đơn vị, F mục 5.1; không phải điều khoản).
   DocK thuộc tính không đơn vị: < 2 ⇒ TCVN (K B.2.2 ≈ 0,3–1,5), 2…< 30 ⇒ gpm (catalogue ≥ 2,8), ≥ 30 ⇒ l/(min·bar^0,5) (PB tieu-chuan N15).
Kp vòi: KpVoi(DN họng) — DN50 ⇒ vòi 50 mm 0,012; DN65 ⇒ vòi 66 mm 0,00385 [4513:18–19] (PB tieu-chuan N4).
```

### 4.11 Chuyển lõi TS (chế độ tính nhanh) — `LoiTs` (W2)
Viết lại ĐÚNG từng hàm F1–F19 theo đặc tả `khao_sat/F_loi_thuy_luc_port.md` mục 1.4 (bước, thứ tự cảnh báo, chuỗi nguyên văn, `toFixed` ⇒
`ToString("F2", InvariantCulture)`), bảng số đọc từ `Bang7336` (hàng khí–nước Bảng B.2, Bảng 1, Bảng 3 — số trùng `thuy_luc.ts:27–45`).
Cờ `TsSoLieu.SuaR4` (UI mặc định true; ca vàng chạy false = khớp web 1e-6):
L2/L5 (`hang` = 1 hoặc `ong_chinh` rỗng mà có `hang_cuoi` ⇒ thay hàng I bằng hàng cuối thiếu đầu) · L3 (vận tốc mọi đoạn có lưu lượng, kể cả nhánh phải đã điều chỉnh,
`hang_rieng`, `hang_cuoi`) · L4 (d trong theo `TsDoan.D`; `ThamSoTs` điền D từ hàng B.2 khớp KT ghi đè, không khớp ⇒ giữ d khí–nước) ·
L6 (không đối xứng mà thiếu nhánh phải ⇒ Exception "không đối xứng nhưng thiếu nhánh phải"; L6 áp cả khi SuaR4 = false vì TS lỗi chạy).
L1 (`A_1` = 0,001108 của ca mẫu) ĐÃ SỬA 18/12 thành 0,01108 (9.3 #4) ở mọi file mẫu + ca vàng (nạp thẳng `TsHong`); UI tính nhanh KHÔNG có ô A: `TS_HONG_DN1/DN2` + `TS_DO_NHAM` ⇒ A tra Bảng B.1 (PB tieu-chuan N11).
Thêm khi `SuaR4 = true` (quyết định 6: sửa ở C#, KHÔNG sửa TS; `SuaR4 = false` giữ đúng TS để khớp ca vàng):
- **Chọn số đầu** (PB tieu-chuan C5, day-du N5 — quy tắc 05/11, SKILL tkpccc-thuy-luc:28 "đừng dùng Ω = 12/9 cố định"): Ω lấy từ số liệu, thứ tự:
  (1) có `TS_STT` và `TS_N` ⇒ Ω = Stt/n ("Stt/n"); (2) có ≥ 2 đoạn nhánh trái và ≥ 1 đoạn ống chính ⇒ Ω = a_n·a_d = `nhanh_trai[0].L × ong_chinh[0].L` ("a_n·a_d");
  (3) không có ⇒ Ω = Ω_max + CẢNH BÁO "chưa có số liệu bố trí: tạm Ω = Ω_max (cách cũ)". q1 = Ω·i_min (trừ khi nhập TS_Q1); nMin = ⌈S/Ω⌉;
  Ω > Ω_max ⇒ CẢNH BÁO (không chặn). Vòng tăng n như TS. GOC ⇒ a_n·a_d = 3·3 = 9 ⇒ q1 = 1,44, nMin = 10 (ca T-R4 (v)).
- **Cục bộ / P_van** (PB tieu-chuan N10, day-du N6): PB = PJ + 0,2·(PJ − P1) + (CongPVan ? P_van : 0) + Z − PH — B.3.13 "bao gồm cả tổn thất trong bộ điều khiển"
  [7336:872] ⇒ mặc định KHÔNG cộng P_van (quyết định 2); cảnh báo TS #5 "Chưa cộng … ghi P_van" chuyển thành ThongTin trích B.3.13.
- **Bơm + bể** (sửa vòng 1, 14/12 — thay công thức cũ trừ Q_ngoai): Qbom_trong = max(Q_sp + QVT; Q_min + n_t·q_H6); Qbom = Qbom_trong + Q_ngoai (B.3.8, H.1.5.3,
  như HongBom); be = 3,6·(t/60)·Qbom_trong + 3,6·t_ng·Q_ngoai, t = `ThongSoNhom(nhom).TPhut` (B.3.15 [7336:876]; nhóm 1 = 30 phút), t_ng = JSON `nguong.t_ngoai_nha_h`
  = 3 h (H.1.3.3 [PLH:101]); nhóm không tra được ⇒ t = 60 + CẢNH BÁO. Cảnh báo Ω = Stt/n trích `LoiTs.CC_OMEGA` ("quy tắc người dùng 05/11, tập huấn C07 — CHƯA CÓ
  NGUYÊN VĂN TCVN"), không trích "TCVN 7336 Bảng 1".
Chuỗi cảnh báo và mọi số khác giữ như TS, trừ PB_m / H bơm dùng 1 MPa = 100 m (ĐỔI 18/12 theo 9.3 #5; ca vàng = số TS × 100/101,972); dải ghi chú khác biệt ở mục 1.3.

---

## 5. Sơ đồ không gian (trục đo 2D trên CAD + khung xem 3D)

**Từ 24/12/2026 hình vẽ lên CAD và PNG theo bản mẫu người dùng đã duyệt** (`SoDoKg.cs`, `HinhBom.cs`): bố cục, góc chiếu, màu, ký hiệu ở `07_CAD/01_TRI_THUC_VE/ve/so-do-chua-chay.md`. Các mục 5.2–5.4 dưới đây chỉ còn đúng cho khung xem 3D (`MoHinhThuyLuc`), nhãn nút, bảng và cách xoá bản cũ.

Căn cứ: "Sơ đồ nguyên lý mạng đường ống và mặt bằng vị trí bố trí đầu phun … phải được thể hiện dưới dạng sơ đồ không gian (không bắt buộc phải theo tỷ lệ)" (B.1.7 [7336:535]);
"Khu vực để tính toán của hệ thống phải được đánh dấu trên sơ đồ tại vị trí bố trí đầu phun chủ đạo" (B.1.8 [7336:537]). Kiểu chiếu, góc, hệ số, cỡ chữ là QUY ƯỚC
CHỌN ĐƯỢC (kho FP và TCVN không có nguyên văn về hình chiếu trục đo — khảo sát D mục d): thuyết minh và nút ? ghi rõ điều này.

### 5.1 Một mô hình, ba nơi dùng
`MoHinhThuyLuc.Tao(Mang, KetQua, dzTang)` (W3) ⇒ `MoHinh3D` (m, Z lên) ⇒ (a) `TT_VeMoHinh` vẽ trục đo xiên 2D lên CAD (W4, dzTang = tách tầng); (b) `KhungXem3D` xoay / zoom / pan (W5, dzTang = 0);
(c) `VeGdi.Png` cho thuyết minh, dùng ĐÚNG phép chiếu + dzTang của (a) (`TL_SD_GOC`, `TL_SD_HE_SO`) ⇒ ảnh trong HTML giống sơ đồ trên bản vẽ. Nhãn nút lấy `NutMang.Nhan` (mục 4.9) ⇒ trùng bảng.

### 5.2 Ánh xạ mạng → mô hình (`MoHinhThuyLuc`, W3)
| Thành phần | Đối tượng mô hình | Hậu tố layer (`Lop` = hằng ĐỦ TÊN `"PCCC_TT_SD_" + hậu tố`, vd `"PCCC_TT_SD_ONG_KHAC"`, `"PCCC_TT_SD_ONG_DN" + dn` — 3.0) | Màu (ACI, theo layer) |
|---|---|---|---|
| Đoạn trong phần tính | `Net3` Dam = true; Nhan "DN50" đặt ở đoạn dài nhất mỗi đường chạy | `ONG_DN<dn>` | `MauDn`: ≤ 20: 6 · 25: 1 · 32: 30 · 40: 2 · 50: 3 · 65: 4 · 80: 5 · 90/100: 140 · 125: 210 · ≥ 150: 40 |
| Đoạn ngoài phần tính | `Net3` mảnh | `ONG_KHAC` | 8 |
| Đoạn thiếu DN (chỉ khi vẽ "chỉ mạng") | `Net3` | `ONG_THIEU_DN` | 30 |
| Đầu phun hoạt động / không | `KyHieu3` DAU_XUONG / DAU_LEN / DAU_NGANG tại (X, Y, ZDau) | `DAU` / `DAU_KHAC` | 1 / 8 |
| Nguồn, tủ họng, ống đứng | `KyHieu3` NGUON / HONG / ONGDUNG + `Nhan3` ("NGUỒN (cụm van) → bơm: ΣL = … m", tên ống đứng) | `KHAC` | 4 |
| Số nút | `Nhan3` KhungTron = true | `NUT` | 7 |
| Vùng tính (B.1.8) | `VungDaGiac3` = `kq.DaGiacVung` ở cao độ ZDau của đầu chủ đạo; Nhan "VÙNG TÍNH: Stt = … m²; n = …; Ω = … m²; i = … l/(s·m²)"; `Nhan3` "Đầu chủ đạo (1): q1 = … l/s; P1 = … MPa" | `VUNG` | 2 (nét DASHED) |
| Nhãn tầng | `Nhan3` "Tầng <tên> (+cao độ sàn)" tại gốc tầng (sơ đồ tách tầng: ghi thêm "sơ đồ nâng +<i·dzTang> m, quy ước vẽ") | `NHAN` | 7 |
| Bảng NÚT / ĐOẠN / TỔNG (chỉ CAD) | `Table` | `BANG` | 7 |
Ký hiệu đầu phun 5 nét (học 20_ — E mục 2.9), cỡ s, gốc (u, v) = điểm chiếu của tấm phun: chân (u, v)→(u, v − 0,36s); tam giác (u ± 0,3s, v − 0,36s)→(u, v − 0,8s);
thanh tấm định hướng (u − 0,4s, v − 0,9s)→(u + 0,4s, v − 0,9s). DAU_LEN lật dấu v; DAU_NGANG quay 90°. Hình đặt trong `MoHinh3D.NetKyHieu` (W1) — CAD và GDI+ dùng chung.

### 5.3 Phép chiếu (`PhepChieu`, W1)
- Trục đo xiên góc cân (mặc định CAD + PNG): `u = x + k·cos α·y`, `v = z + k·sin α·y`, độ sâu = y; α = `TL_SD_GOC` (45°), k = `TL_SD_HE_SO` (0,5).
  Ma trận M = [1, k·cos α, 0 | 0, k·sin α, 1 | 0, 1, 0].
- Xoay trực giao (khung xem): x' = x·cos ψ − y·sin ψ, y' = x·sin ψ + y·cos ψ; `u = x'`, `v = y'·sin θ + z·cos θ`, độ sâu = y'·cos θ − z·sin θ
  (θ = 0 nhìn ngang, 90° nhìn từ trên; mặc định ψ = −45°, θ = 30°; học 20_ — E mục 2.10).
- Sau chiếu: `u·TiLe + DichU`, `v·TiLe + DichV`. CAD: TiLe = 1/HeSoMet (m → đơn vị bản vẽ), Dich đặt góc dưới trái hộp hình chiếu tại điểm người dùng chọn.
- TÁCH TẦNG (PB cad N13): sơ đồ CAD + PNG dùng `MoHinhThuyLuc.Tao(m, kq, dzTang)`, dzTang = `TL_SD_TACH_TANG` (rỗng ⇒ `DzTangTuDong`: độ cao hình chiếu k·sin α·(độ sâu y)
  lớn nhất của một tầng + 2 m) ⇒ tầng thứ i nâng i·dzTang, ống đứng tự dài ra; quy ước chọn được, ghi ở nhãn tầng + thuyết minh. Khung 3D dùng dzTang = 0 (xoay được).

### 5.4 Vẽ lên CAD — `PCCC_TT_SODOKG` / `TT_VeMoHinh` (W4)
```
kq = PhienThuyLuc.KetQua; mh = MoHinhThuyLuc.Tao(Mang, kq, dzTang);  phiên rỗng ⇒ lỗi "chạy PCCC_TT_THUYLUC trước";  PhienThuyLuc.BanVe ≠ bản vẽ hiện hành ⇒ lỗi "phiên thuộc bản vẽ khác: quét lại"
kq null hoặc có Loi ⇒ vẽ "chỉ mạng" (MoHinhThuyLuc.Tao(Mang, null, dzTang)), không bảng, CanhBao
pa = kq.Ten rỗng ? "chinh" : kq.Ten;  dau = {sodo=thuyluc, pa=<pa>}  (nhiều phương án / hai hệ không xoá nhau — PB day-du G4)
goc = TT_HoiDiem("Điểm đặt sơ đồ (góc dưới trái)")
caoChu = TL_SD_CAO_CHU/1000 · TL_SD_TI_LE / HeSoMet (đơn vị bản vẽ; "cao chữ = cao in × mẫu số tỉ lệ" — D mục b6);  s ký hiệu = 1,2·caoChu
Transaction:
  TT_DamBaoApp; xoa = TT_XoaTheoDau(db, tr, "pa", pa)                              // vẽ lại thì xoá bản cũ CÙNG phương án (cả Table; layer khoá vẫn xoá được)
  TT_DamBaoLayerSoDo cho từng layer (hằng chuỗi ĐỦ tên): mở băng / bật / mở khoá; layer ống phần tính lineweight 0,35 mm (mở LayerTableRecord ghi);
  layer VUNG linetype DASHED (ltt.Has trước LoadLineTypeFile acadiso.lin; lỗi ⇒ Continuous) — PB cad G2
  DamBaoKieuChu
  n = TT_VeMoHinh(...):  Net3 ⇒ Line; ký hiệu ⇒ Line theo NetKyHieu; Nhan3 ⇒ DBText cao caoChu (KhungTron ⇒ thêm Circle r = 0,9·caoChu, chữ căn giữa);
                         Net3.Nhan ⇒ DBText song song hình chiếu đoạn, lệch 0,5·caoChu; VungDaGiac3 ⇒ Polyline kín DASHED (LinetypeScale = caoChu / cao chữ in / max(1e-9; LTSCALE)
                         — 100 với bản vẽ mm 1:100 — và Plinegen bật, sửa vòng 1; để nét đứt thấy được ở tỉ lệ in) + MText nhãn; mọi entity ByLayer, gắn XData dau; vẽ thẳng entity (không qua lệnh ⇒ không dính OSNAP — D mục b7)
  3 Table từ kq.So.Bang ("NÚT", "ĐOẠN", "TỔNG"; + "PHƯƠNG ÁN" nếu có): góc trên trái x = hop.Max.X + 10·caoChu, y = hop.Max.Y, bảng sau cách 5·caoChu xuống dưới; TT_VeBang(…, dau)
ve = n + số Table đã vẽ (ĐẾM CẢ Table — để ca E so xoa = ve lần trước — PB cad G9)
TT_In(ed, "SODO", "ve=<ve> xoa=<xoa> nut=<số nút có nhãn> doan=<số đoạn phần tính> bang=<0|3|4> pa=<pa>")
```
Không vẽ 3D thật, không đổi view (người dùng chốt 11:10). Bảng `Table` không annotative (D mục b11) ⇒ cỡ chữ đã tính theo tỉ lệ in.

### 5.5 Khung xem 3D — `KhungXem3D` (W5)
Panel `DoubleBuffered`, `ResizeRedraw`. Trạng thái: ψ, θ, `PhepChieu` hiện tại. `OnPaint` ⇒ `VeGdi.Ve(g, mh, pc, ClientRectangle, nenToi = GiaoDien.ChuDe == "toi", GiaoDien.Nho)`.
Chuột trái kéo: ψ += dx·0,6°, θ = kẹp(θ + dy·0,5°, −89°, 89,5°) (giữ TiLe, Dich quanh tâm khung); chuột phải / giữa kéo: Dich; cuộn: TiLe ×1,15 mỗi nấc, giữ điểm dưới con trỏ;
nhấp đúp: `VuaKhung` (84 % khung). Nút "Trục đo xiên" (giống CAD), "Từ trên", "Vừa khung". Không tính lại mô hình khi vẽ (chỉ chiếu); mô hình > 20 000 nét thì bỏ nhãn khi đang kéo.
Màu theo DN (`VeGdi.MauAci(MauDn)`), số nút / đoạn đúng nhãn bảng, vùng tính nét đứt.
CHỌN (PB day-du N2): nhấp trái không kéo (dịch < 3 px) ⇒ `TimGan` ⇒ `ChonNhan(nhãn)` ⇒ TrangThuyLuc chọn dòng bảng + hiện tooltip P, Q, z, DN, v của dòng đó;
chọn dòng bảng ⇒ `ToSang(nhãn)`. Nút so theo số nút (`Nhan3`); đoạn so theo `Net3.Ma` = nhãn KqDoan đầu tiên của đoạn (18/12; trước đó so `Nhan` "DN.." nên đoạn
không nối được). Giới hạn: dòng thứ hai của đoạn vòng (hậu tố `/2`) và đoạn về bơm B1… (không có nét 3D) không tô được.

---

## 6. Dữ liệu + tri thức

### 6.1 `03_DU_LIEU_TINH/thuy_luc_7336.json` (W6 viết, W2 đọc)
Luật: mọi trị số quy chuẩn lấy từ file tri thức nguyên văn; mỗi dòng có `nguon` = `<đường dẫn từ gốc repo>:<dòng>` (nhiều dòng ⇒ "a:151,191") và `nguyen_van`
= chuỗi (hoặc mảng chuỗi) chép ĐÚNG từng ký tự một dòng của file đó (test W2 kiểm chuỗi có trong file). Ô "-" ⇒ `null`; "Theo bảng 2" ⇒ `null` + `"theo_bang_2": true`.
Số thập phân dấu chấm (JSON). Phần không phải quy chuẩn ghi `"nguon": "quy ước plugin …"`.
```json
{
  "_mo_ta": "Bảng tra thủy lực cho 19_TINH_TOAN_PCCC/10_THUY_LUC. Nguồn nguyên văn: 01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md (T) và qcvn10-2025-phu-luc-h.md (H).",
  "bang1": [
    { "nhom": "1", "i": 0.08, "q": 10, "s": 60, "t_phut": 30, "l_max": 4,
      "nguon": "01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:151", "nguyen_van": "| 1 | 0,08 | - | 10 | - | 60 | 30 | 4 |" },
    { "nhom": "5", "i": null, "q": null, "theo_bang_2": true, "s": 90, "t_phut": 60, "l_max": 3, "nguon": "…:156", "nguyen_van": "…" },
    { "nhom": "7", "i": null, "q": null, "theo_bang_2": true, "s": 90, "t_phut": null, "t_ghi_chu": "(10-25)⁽²⁾", "l_max": 3, "nguon": "…:158,162", "nguyen_van": ["…", "…"] }
  ],                                   // đủ 8 hàng: 1, 2, 3, 4.1, 4.2 (i, q nước null), 5, 6, 7
  "bang2": [                           // chỉ cột NƯỚC; cao_xep_den: 1, 2, 3, 4, 5.5
    { "nhom": "5", "cao_xep_den": 1, "i": 0.08, "q": 15, "nguon": "…:185,191", "nguyen_van": ["| Đến 1 | 0,08 | 0,04 | 0,16 | 0,08 | - | 0,1 |", "| Đến 1 | 15 | 7,5 | 30 | 15 | - | 18 |"] }
  ],                                   // 15 hàng (nhóm 5, 6, 7 × 5 dải; nhóm 7 i = q = null)
  "bang3": [                           // chỉ cột "Bằng nước"; cao_tu/cao_den: 10/12, 12/14, 14/16, 16/18, 18/20
    { "nhom": "1", "cao_tu": 10, "cao_den": 12, "i": 0.09, "q": 12, "s": 66, "nguon": "…:214,220,230", "nguyen_van": ["…", "…", "…"] }
  ],                                   // 20 hàng (nhóm 1, 2, 3, 4.1 × 5 dải)
  "b1": [ { "dn": 20, "d_tinh": 20.25, "a": [1.643, 1.15, 0.98], "nguon": "…:615", "nguyen_van": "| 20 | 20,25 | 1,643 | 1,15 | 0,98 |" } ],          // 10 hàng; "-" ⇒ null
  "b2": [ { "loai": "han_dien", "dn": 100, "od": 114, "day": 2.8, "kt": 5872, "ngoai_nha": false, "mac_dinh": true, "nguon": "…:640", "nguyen_van": "…" } ],
                                       // 34 hàng (22 hàn điện + 12 khí–nước); "*" ⇒ ngoai_nha true; mac_dinh: đúng MỘT hàng mỗi (loai, dn):
                                       // khí–nước: hàng duy nhất; hàn điện: hàng không "*" có OD lớn nhất (DN100: 114×2,8; DN125: 140×3,2; DN150: 159×3,2);
                                       // DN200–350 chỉ có hàng "*" ⇒ mac_dinh true nhưng ngoai_nha true (plugin CẢNH BÁO "ống mạng ngoài nhà")
  "b3": { "den_05": [ { "dn": 25, "so_dau": 2 }, { "dn": 32, "so_dau": 3 }, { "dn": 40, "so_dau": 5 }, { "dn": 50, "so_dau": 10 }, { "dn": 65, "dn_bang": 70, "so_dau": 20 },
                      { "dn": 80, "so_dau": 36 }, { "dn": 100, "so_dau": 75 }, { "dn": 125, "so_dau": 140 }, { "dn": 150, "so_dau": null } ],
          "tu_05":  [ … 20:1, 25:3, 32:5, 40:9, 50:18, 65(70):28, 80:46, 100:80, 125:150, 150:null ],
          "nguon": "…:779-782", "nguyen_van": ["…", "…", "…"] },
  "h5": [ { "doi_tuong": "1. Nhà chung cư, nhà ở tập thể", "dieu_kien": "≤ 16 tầng, khi hành lang chung dài ≤ 10 m", "so_tia": 1, "q": 2.5,
            "nguon": "01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:148", "nguyen_van": "| ≤ 16 tầng, khi hành lang chung dài ≤ 10 m | 1 | 2,5 |" } ],
  "h6": [ { "bac_chiu_lua": "I, II", "hang": "A, B, C", "cap_ket_cau": "S0, S1", "khoi_tich": "≤ 150", "so_tia": 2, "q": 2.5, "nguon": "…:175", "nguyen_van": "…" } ],
                                       // mỗi hàng bảng ⇒ 2 dòng JSON (≤ 150 và > 150 nghìn m³)
  "h7": [ { "dn_hong": 50, "cao_tia": 6, "lang": 16, "q": 2.6, "p": [0.092, 0.096, 0.100],
            "nguon": "…/qcvn10-2025-phu-luc-h.md:189", "nguyen_van": "| 6 | - | - | 2,6 | 0,092 / 0,096 / 0,100 | 3,4 | 0,088 / 0,096 / 0,104 |" } ],
                                       // một dòng JSON mỗi ô có số (DN50: 7 chiều cao, DN65: 8 chiều cao × lăng 13/16/19; ô "-" bỏ)
  "h5_them": [ { "doi_tuong": "Nhà để xe ô tô dạng kín (H.5 CHÚ THÍCH 2)", "dieu_kien": "khoang cháy 500–5 000 m³", "so_tia": 2, "q": 2.5, "nguon": "…/qcvn10-2025-phu-luc-h.md:171", "nguyen_van": "…" },
               { "…": "khoang cháy > 5 000 m³: 2 × 5" }, { "…": "H.2.2 nhà công cộng phần cao PCCC > 50 m: 4 × 2,5; F5 hạng A, B, C > 50 m: 4 × 5", "nguon": "…:207" },
               { "…": "H.2.3 gạch 1, 2: q_them 5 (theo khối tích ở gạch 2)", "q_them": 5, "nguon": "…:208,209,210" } ],   // PB tieu-chuan N14: hiện chung hộp chọn H.5/H.6
  "h27": [ { "loai_nha": "nha_den_50", "cao_tia_min": 6, "nguon": "…/qcvn10-2025-phu-luc-h.md:215", "nguyen_van": "…" }, "… nha_o_tren_50 8 · cong_cong_tren_50 16 · ham_duong_bo 6 (:216–218)" ],
  "h212_cao_van": { "gia_tri": 1.20, "dung_sai": 0.15, "nguon": "…/qcvn10-2025-phu-luc-h.md:231", "nguyen_van": "…" },
  "kp_voi": [ { "dn_hong": 50, "d_voi": 50, "kp": 0.012, "nguon": "01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md:18", "nguyen_van": "| 50 mm | 0,012 |" },
              { "dn_hong": 65, "d_voi": 66, "kp": 0.00385, "nguon": "…:19", "nguyen_van": "| 66 mm | 0,00385 |" } ],
  "bang2_ct3": { "tang_moi_2m": 0.10, "tu_cao": 10, "nguon": "…/tcvn-7336-2021-thuy-luc.md:203", "nguyen_van": "…" },
  "pla_ct4": [ { "nhom": "2", "muc": "tren_1400", "he_so": 1.5, "nguon": "…:505", "nguyen_van": "- 1,5 lần khi tải trọng cháy trên 1400 MJ/m2;" }, { "…": "tren_2200 2,5 (:507)" } ],
  "k_dau_phun": { "gal_min_l_s": 0.0630902, "psi_mpa": 0.00689476, "bar_mpa": 0.1, "tcvn_nhan": 10,
                  "pho_bien_gpm": [5.6, 8.0, 11.2, 16.8, 25.2],
                  "nguon": "định nghĩa đơn vị (khảo sát F mục 5.1; B.2.2 q = 10·K·√P) — không phải điều khoản; K phổ biến là catalogue tham khảo" },
  "quet": { "layer_ong_co": ["ONG", "PIPE", "SPRINKLER", "SPK"], "layer_ong_bo": ["GIO", "DUCT", "THAI", "XA", "DIEN", "CAP", "THOAT", "TT", "SODO"],
            "khoi_dau_phun": ["SPRINKLER", "SPRINKLE", "DAU PHUN", "DAUPHUN", "SPR"], "khoi_tu_hong": ["HVT", "TU CHUA CHAY", "HONG NUOC", "TU PCCC"],
            "khoi_ong_dung": ["ONG DUNG", "ONGDUNG", "RISER"], "nguon": "quy ước plugin (không phải quy chuẩn) — người dùng sửa được" }
}
```
Đọc: `Bang7336.Nap` → `DocJson.Doc` → dựng danh sách kiểu mục 3.5, nhớ tĩnh; dòng thiếu `nguon`/`nguyen_van` (trừ `k_dau_phun`, `quet`) ⇒ Exception nêu khoá + chỉ số.
So `nguyen_van` với file tri thức THEO DÒNG (`File.ReadAllLines` / tách theo regex `\r?\n`): worktree CRLF (core.autocrlf), cây chính LF, số dòng như nhau (PB cad G7).
`DoiK`: gpm ⇒ `k·gal_min_l_s/√psi_mpa` (= `kTuGpm` của TS, không dùng hằng làm tròn); lpm_bar ⇒ `k/60/√bar_mpa`; tcvn ⇒ `k·tcvn_nhan`; lõi ⇒ k.
(Các chú thích "≈ ×0,759805 / ≈ ×0,0527046" ở mục 3.5, 4.10 là giá trị gần đúng để đọc; mã tính từ định nghĩa.)
Chạy ngoài repo (bản phát hành): `build.bat` chép `01_TRI_THUC_TINH\` + `03_DU_LIEU_TINH\` vào `<bundle>\Contents\tinh_toan\` — việc tích hợp mục 9.2.

### 6.2 `01_TRI_THUC_TINH/10_THUY_LUC.md` (W6) — theo khuôn `00_MAU_TRI_THUC.md`
| Mục khuôn | Nội dung bắt buộc |
|---|---|
| 1 Dùng khi nào | sprinkler nước TCVN 7336:2021 PL B (5.1.5 [7336:246]); họng nước trong nhà QCVN 10:2025 PL H; hai chế độ (theo bản vẽ / tính nhanh như web) |
| 2 Cách dùng trong AutoCAD | luồng mục 1.2–1.3 rút gọn + **quy ước bản vẽ**: layer ống (`PCCC_ONG_DNxx` hoặc tên có token ONG/PIPE…, mục 4.1), DN (layer > chữ "DN50" ≤ 0,6 m > lan theo đường chạy), đầu phun (mã `SPR_DAU_*`, tên block, K ở thuộc tính K/K_FACTOR), tủ `HVT_TU`, **ống đứng**: vẽ đường tròn trên layer `PCCC_TT_ONGDUNG` tại tâm ống đứng ở MỖI mặt bằng tầng + chữ tên (vd `OD1`) trên cùng layer trong 1 m (thiếu tên thì khớp theo vị trí tương đối với gốc tầng ≤ 0,5 m), **gốc tầng** = cùng một giao trục trên mọi mặt bằng, cao độ (sàn tầng + tim ống; `PCCC_TT_GAN CaoDo` cho đoạn khác cao), **quy ước Z**: Z thật / XData z mặc định là cao độ SO VỚI SÀN tầng; bản vẽ 3D ghi cao độ tuyệt đối ⇒ đặt `TL_Z_THAT` = Tuyệt đối (plugin cảnh báo khi Z ≥ 0,5 cao tầng), **ống cắt nhau** cùng cao độ được nối (tê chữ thập; `TL_NOI_GIAO`), cung / Arc tính một đoạn theo độ dài cung, nguồn = cụm van (`SPR_VAN_BD`/`SPR_CTDC`) / chân trục, nguồn mạch họng riêng, ống nối ngoài bản vẽ nhập ở thẻ Về bơm (số trục cấp), nhiều phương án (Lưu phương án) |
| 3 Số liệu vào | bảng `Mã \| Tên \| Ký hiệu \| Đơn vị \| Lấy từ \| Mặc định \| Miền \| Căn cứ`, MỖI mã của mục 3.9 (TL_*, TS_* VÀ mã LƯỚI / mã CỘT lưới) một dòng, cột Mã đầu tiên viết trần (không dấu `) ⇒ neo `r-tl-nhom`; dòng TL_K / TS_K ghi rõ mặc định khác nhau (5,6 gpm bản vẽ, 8 gpm tính nhanh như web); TL_P_CB1/2 ghi "B.3.12 ra m, nhập MPa = m/100"; TL_NHOM ghi PL A CT3 |
| 4 Công thức từng bước | Bước 1 tra bảng (4.10, hệ số CT3 Bảng 2 / CT4 PL A) · 2 vùng tính, Stt = hợp ô a_n × a_d, n, Ω, q1 (4.5) · 3 đầu chủ đạo, P1 (B.2.2) · 4 đoạn ống ΔP (B.2.5/B.3.11), áp nút (B.2.8) · 5 nhánh bên: đặc tính B (B.2.10.9, B.2.10.12, B.2.11.3) và dạng P0 khi có chênh cao (ghi rõ là DẪN XUẤT từ B.2.8 + B.2.2, không phải điều khoản) · 6 chọn đầu chủ đạo (B.3.4; h* = argmin q_i/q1) · 7 ba dạng giải (4.3): vòng đơn B.2.12 + quy ước cung / hai nửa [KBT:22]; giải mạng GGA (phương trình 4.4, nói rõ là phương pháp số trên cùng công thức PL B) · 8 họng (H.7, TCVN 4513 6.19, max tại nút) · 9 về bơm (số trục [KBT:24]) · 10 PB (B.3.9, B.3.13 / B.3.12) · 11 Q bơm (B.3.8 + QBmin [KBT:15]) · 12 bể (B.3.15–16, H.2.9, H.1.3.3) · 12b áp lớn nhất tủ / đầu · 13 chế độ tính nhanh = thuật toán Excel mẫu (F mục 1.4 tóm tắt) |
| 5 Kiểm tra | bảng K1–K23 (mục 4.9), nói rõ K6b/K10/K17 là cận trên ở điểm làm việc (không phải áp thủy tĩnh H.2.6) |
| 6 Cách đọc kết quả | 3 bảng, màu, sơ đồ, nhãn nút; KHÔNG ĐẠT thì sửa gì (v > 10: tăng DN đoạn đó; Q_CT < Q_yc: tăng DN đường chính / kiểm K / thêm đầu; PB > 1 MPa: giảm áp, chia vùng; đoạn thiếu DN: thẻ Đoạn ống / `PCCC_TT_GAN Dn`) |
| 7 Ví dụ tính tay (= ca thử) | **TT1** (W3 dùng làm ca G4): hàng I đối xứng, mỗi nhánh 2 đầu: đầu 1 —DN25, 3 m— đầu 2 —DN25, 1,5 m— nút a; nhánh phải giống hệt; a —DN50, 10 m— nguồn; cùng cao độ; ống thép dẫn khí và nước (K_T DN25 = 3,65, DN50 = 135); K = 5,6 gpm/psi^0,5; q1 = 1,2 l/s nhập. W6 tính từng bước, 6 chữ số (kiến trúc sư đã chạy kiểm: K = 4,254910; P1 = 0,079539; P2 = 0,091375; q2 = 1,286186; Pa = 0,116777; QI = 4,972372; Bp = 211,7243; P_nguồn = 0,135091 MPa). **TT2** = TT1 nhưng nguồn thấp hơn a 3,0 m (ống đứng DN50 3 m) ⇒ P_nguồn tăng đúng 0,03 + ΔP đoạn đứng. **TT3** họng: DN50, lăng 16 mm, tia 6 m, vòi 20 m ⇒ q = 2,6 l/s, P = 0,100 MPa (H.7); cộng toàn bộ vòi: 0,012·2,6²·20 = 1,6224 m ⇒ PVT = 0,116224 MPa; chỉ phần vượt ⇒ 0,100. **TT4** = Excel mẫu (MAU, F mục 2.1) ⇒ Qsp 155,522396 l/s, PJ 1,127995 MPa |
| 8 Giới hạn, giả thiết | mục 1.1 cột "Không làm"; ba dạng giải (4.3): vòng đơn = cung cụt + hai nửa ½ Q — QUY ƯỚC [KBT:22] cho B.2.12; cấu hình khác (Hình B.1 C khi hàng nối hai nhánh, lưới, khối nhiều vòng, nhiều cao độ) = giải mạng GGA, cùng công thức PL B, phân lưu thật (KHÔNG phải điều khoản riêng — ghi rõ trong thuyết minh); cả số tia lấy ở một tủ bất lợi (khác H.2.11 CT2, thiên an toàn); P_H: tổn thất hút ở dòng Hut; PB_m = 100·PB (lõi web 101,972: lệch 2 %); K không đơn vị ở thuộc tính block (< 2 TCVN, < 30 gpm, ≥ 30 lpm); dung sai quét; z ống mặc định theo tầng; **Bảng B.2 "K_T, x 10⁻⁶"**: dùng thẳng số trong bảng — kiểm chéo A ≈ 1/K_T (A_DN125 = 8,623e-5 ≈ 1/13190), "x 10⁻⁶" coi là lỗi in (chép lập luận F_loi_thuy_luc_port.md:405–406 — PB tieu-chuan G1); Stt = hợp ô a_n × a_d (đa giác vẽ chỉ để khoanh) |
| 9 Căn cứ (nguyên văn) | `[C1]`… mỗi dòng: văn bản + điều/bảng — "trích" — `đường dẫn:dòng`. Tối thiểu: B.1.7, B.1.8, B.1.9, B.2.2, B.2.5, B.2.8, B.2.9, B.2.10.6, B.2.10.9, B.2.10.12, B.2.11.3, B.2.12, B.3.1, B.3.2, B.3.4, B.3.8, B.3.9, B.3.10, B.3.11, B.3.12, B.3.13, B.3.14, B.3.15, B.3.16, 5.1.4, 5.2.22, 5.2.23, Bảng 1 + CT4, CT5, Bảng 2 + CT3, CT5, Bảng 3 + CT4, Phụ lục A CT3, CT4, Bảng B.1, B.2 + chú thích, B.3 (TCVN 7336:2021); H.1.3.3, H.2.2, H.2.3, H.2.4, H.2.6, H.2.7 + CT1, CT2, H.2.9, H.2.11 CT2, H.2.12, H.2.15, Bảng H.5 + CT2, H.6, H.7 (QCVN 10:2025); TCVN 4513 6.19 (bảng Kp); quy tắc người dùng `[KBT:n]` ghi rõ "quy tắc người dùng đã chốt, không phải văn bản". Mục này được chép nguyên vào phụ lục thuyết minh HTML |
| 10 Đối chiếu Excel | `08_BANG_TINH/thuy_luc/MAU_THUY_LUC_7336.xlsx` (qua lõi web, ca TT4); điểm khác của 20_ (E mục 3.2) để người dùng biết vì sao kết quả khác |

### 6.3 `02_LUAT_TINH/LUAT.md` (W6)
Bảng: `Mã kiểm | Phép kiểm | Điều kiện ĐẠT | Mức khi không đạt | Văn bản, điều | File nguyên văn:dòng | Hàm mã` cho K1–K23 (mục 4.9) và các lỗi chặn; thêm mục
"Quy tắc người dùng đã chốt dùng trong mã" (Smin ≠ Stt; Ω = Stt/n là kết quả; q1min = Ω·i; Qsp so Qmintt; QBmin 2,5 l/s, QTK = max(Qtt, QBmin); vòi cộng toàn bộ; họng so áp max tại nút;
20 % trên ΣΔP dọc đường; 2 trục cấp ½ Q; mạch vòng: cụt tới n, sau n mỗi nửa ½ Q; nhiều khu nhóm khác ⇒ bơm lấy max; lăng 13 mm tia 12 m thường dùng; hàng cuối lấy đầu gần nút) — mỗi quy tắc trỏ `[KBT:n]` / `SKILL.md tkpccc-thuy-luc`.

---

## 7. Kiểm thử

Mọi script in từng dòng `DAT   <ca>` / `LOI   <ca> (thuc=…, mong=…)`, cuối `TAT CA DAT` hoặc `CO n LOI` (exit 1). Sai số "rel" = |thực − mong| ≤ tol·max(1, |mong|).
Ca vàng TS: mong = cột "Giá trị lõi TS" của khảo sát F mục 2 (6 chữ số) với tol 1e-6 rel, KÈM điều kiện của test TS gốc (cột "Test TS").

### 7.1 Khung — `Thu05_Khung.cs` (W1)
| Ca | Kiểm |
|---|---|
| K-SO1 | `DocSoNhap`: "1.200"→1200 · "3,5"→3,5 · "1.234,5"→1234,5 · "12,375"→12,375 · "0.5"→0,5 · "-2,5"→−2,5 · "1 200"→1200 · "5,6gpm"→5,6 · "abc"/""→NaN (đúng như `docSoVN`) |
| K-SO2 | `DocSoCote`: "+3.500"→3,5 · "-1,20"→−1,2 · "±0.000"→0 · "%%p0.000"→0 · "BOP:+3.50"→3,5 · "EL 12.40"→12,4 · "1.200"→1,2 (khác DocSoNhap — đúng lỗi 20_ mà E mục 3.3 chỉ ra) |
| K-SO3 | `Viet(1234.567, 2)` = "1.234,57" · `Viet(0.5, 3)` = "0,500" · `VietGon(3.5, 3)` = "3,5" · `Viet(NaN, 2)` = "—" · `Inv(1234.5, 1)` = "1234.5"; `ChuVn.Slug("TL_NHOM")` = "tl-nhom" |
| K-MD | `MdHtml.Doi`: "# Tiêu đề" có `id="tieu-de"`; bảng có hàng `id="r-tl-nhom"` khi ô đầu "TL_NHOM"; "<" được mã hoá; **đậm**, `mã`, danh sách, khối ```; `LayMuc(md, 9)` trả đúng khối "## 9 …" tới trước "## 10", không có ⇒ null |
| K-SO | `SoTinh.KetLuan`: chỉ Dat ⇒ Dat; thêm CanhBao ⇒ CanhBao; thêm KhongDat ⇒ KhongDat |
| K-MIEN | `ThamSo{Min −50, Max 300, GiaTri "3.200"}.NgoaiMien()` chứa "3,2?"; GiaTri "3,2" ⇒ ""; Min NaN ⇒ "" |
| K-HTML | `ThuyetMinhHtml.Tao`: chứa tiêu đề, mọi `ThamSo.Ten`, "data:image/png;base64,", "@page", chữ kết luận; `Ghi` tạo file UTF-8 có BOM, tên `THU_yyyyMMdd_HHmm.html`; `Ghi(.., null, ..)` ghi vào `%TEMP%\TKPCCC_TinhToan` |
| K-TIM | `ThuMucGoc(env = 19/, thuMucDll = %TEMP%\…)` ⇒ 19/; `ThuMucGoc("", thuMucDll = thư mục exe ở %TEMP%)` ⇒ null (exe thử ở `%TEMP%\tkpccc_tt_<guid>`, không đi ngược ra worktree); `XoaNho()` rồi đặt env 19/ ⇒ `FileTriThuc("00_MAU_TRI_THUC.md")` khác null (PB cad N3); `DocJson` đọc chuỗi mẫu (số, mảng, object lồng) |
| K-CHIEU | `TrucDoXien(45, 0.5)`: (1,0,0)→(1, 0); (0,1,0)→(0,353553; 0,353553); (0,0,1)→(0, 1) (1e-9). `Xoay(0, 0)`: (0,0,1)→(0,1); `Xoay(0, 90)`: (0,1,0)→(0,1). `VuaKhung` ⇒ mọi điểm chiếu trong khung |
| K-PNG | `VeGdi.Png(mô hình 3 nét + 1 ký hiệu + 1 nhãn, 400, 300)`: giải mã được, rộng 400, ≥ 2 màu điểm ảnh; `NetKyHieu("DAU_XUONG", 0, 0, 1)` = 5 nét |

### 7.2 Bảng tra + lõi TS — `Thu10_LoiTs.cs` (W2)
| Ca | Kiểm |
|---|---|
| T1–T11 | 11 ca `thuy_luc.test.ts` (F mục 2.2) với `SuaR4 = false`: mọi số cột "Giá trị lõi TS" (K, P1, q từng đầu, QI, PA, Bp, 8 hàng (Q; P), Qsp, Pvung, QVT, PVT, PJ, PB, PB_m, Qbom, be, vMax, bom_kiem, dat) tol 1e-6; chuỗi cảnh báo ĐÚNG thứ tự và chữ (T2: P_van, "Vận tốc 15.09 m/s > 10 m/s (B.1.9)", "PB 1.459 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)") |
| C1–C4 | 4 ca `chon_so_dau.test.ts` (F mục 2.3) + dãy (n; đủ; lẻ; Qsp; đạt) của C3 |
| T-PHU | F mục 2.4: dnTheoSoDau 15 giá trị; vanToc(10; 100) = 1,1332; (1; 32) = 0,9453; (1; 70) = 0,2598; tonThat(60; DN125, 10 m) = 0,021251; kTuGpm(5,6) = 4,254910 |
| T-R4 | `SuaR4 = true`: (i) chonSoDau với S nhỏ (n < số đầu một hàng) ⇒ hàng I là hàng cuối thiếu đầu (Qsp nhỏ hơn bản `SuaR4 = false`); (ii) T3 kho lạnh: vMax = vận tốc nhánh trái đã điều chỉnh tính với d = 57 − 2·2,5 = 52 mm (tính trong test, không gõ cứng) và > 8,2843; (iii) T2, T3: Qsp, PJ KHÔNG đổi; PB(true) = PB(false) − P_van (CongPVan = false; = nhau khi CongPVan = true); be(true) = 3,6·(t/60)·(Qbom − Q_ngoai) + 10,8·Q_ngoai với t = ThongSoNhom(nhom).TPhut; chuỗi "ghi P_van" KHÔNG còn trong CanhBao; (iv) L6: không đối xứng + thiếu nhánh phải ⇒ Exception có chữ "thiếu nhánh phải"; (v) ChonSoDau(GOC) ⇒ NguonOmega "a_n·a_d", Omega = 9, Q1 = 1,44, NMin = 10; GOC + TS_STT 90, TS_N 15 ⇒ "Stt/n", Omega 6, Q1 0,96; (vi) bỏ hết số liệu bố trí ⇒ Omega = Ω_max + cảnh báo "cách cũ" |
| B-NAP | `Bang7336.Nap`: đủ 8 + 15 + 20 + 10 + 34 hàng; MỖI chuỗi `nguyen_van` có NGUYÊN trong file chỉ ở `nguon` (gốc repo = `TKPCCC_TT_DIR`\..\.. — thư mục chứa `01_TRI_THUC`); đúng một `mac_dinh` mỗi (loai, dn) |
| B-TRA | `TraNhom`: ("3", NaN).Q = 60; ("3", 10).Q = 70 (Bảng 3); ("2", 14,9).I = 0,16; ("4.1", 20) = {0,45; 240; 270}; ("1", 9,99) = Bảng 1 {0,08; 10; 60; 30; 4}; ("5", 4, 3) = {i 0,24; Q 45; S 90; t 60}; ("5", 12, 3) ⇒ HeSo 1,1, i 0,264, Q 49,5, Loi rỗng, CanhBao có "CT3"; ("5", 13, 3) ⇒ HeSo 1,2; ("7", 4, 2).Loi khác rỗng; ("4.2", 4, NaN).Loi khác rỗng; ("1", 21).Loi có "Bảng 3"; `HeSoPlA("2", "tren_1400")` = 1,5, ("1", "tren_1400") = 1 |
| B-ONG | `OngMacDinh("han_dien", 100)` = 114×2,8 KT 5872; ("khi_nuoc", 50) KT 135, DTrong 54; `OngTheoDn("khi_nuoc", 200, out cb)` = hàn điện 219×4,0, NgoaiNha, cb có "DN200"; `OngTheoDn("khi_nuoc", 90, out cb)` = khí–nước, cb rỗng; `OngTheoDn(.., 400, ..)` = null; `B1(65).Dn` = 70; `B1(100).A[2]` NaN; `DnTheoB3(20, false)` = 65; `DnTheoB3(21, false)` = 80; `KpVoi(50)` = 0,012, `KpVoi(65)` = 0,00385 |
| B-H7 | (50, 16, 6) ⇒ q 2,6, P {0,092; 0,096; 0,100}; (65, 16, 20) ⇒ 5,6 {0,412; 0,424; 0,418}; (50, 19, 14) ⇒ null; (50, 16, 7) ⇒ dòng 8 m; `ChonH7(50, 13, 12)` ⇒ lăng 13 q 2,6 P20 0,210; `ChonH7(50, 13, 6)` ⇒ lăng 16 q 2,6 + ghiChu; `CaoTiaMin("cong_cong_tren_50")` = 16 |
| B-K | DoiK(5,6; gpm) = 4,254910 (= KTuGpm); DoiK(80; lpm_bar) = 4,216370 (1e-6); DoiK(0,42; tcvn) = 4,2; DocK("5,6gpm", false) = 4,254910; DocK("K80", true) = DoiK(80, lpm_bar); DocK("4,25", false) = 4,25; DocK("0,42", true) = 4,2; DocK("5,6", true) = 4,254910 |
| P-TL | `ThamSoTl.TaoMacDinh(dq rỗng)`: mã duy nhất, đủ mã TL_* mục 3.9, mọi ô số có Min/Max; TL_NHOM Thieu ⇒ `DocVao` loi có "(TL_NHOM)"; đặt nhóm "2" + `CapNhatTraBang` ⇒ TL_QMIN = "30" Nguon Tinh; + TL_HE_SO_PLA "> 1400" ⇒ dv.Qmin 45, dv.I 0,18; TL_HONG_CAO_VAN mặc định "1,2"; TL_HONG_DN 65 ⇒ dv.Hong.Kp 0,00385; TL_Z_BOM để mặc định ⇒ dv.CanhBaoVao có "cao độ trục bơm"; TL_CAO_PHONG "3.200" ⇒ loi có "3,2?"; `GhiDe` file mẫu 7.5 ⇒ ô Nhap, `veBom` 2 dòng, dv.SoTruc 2 |
| P-TS | `ThamSoTs` + lưới đoạn MAU ⇒ `TsSoLieu` cho cùng Qsp với T2; TS_HONG_DN2 50 + TS_DO_NHAM "lớn nhất" ⇒ A2 = B1(50).A[0] (không có ô A) |
| P-TB | `TrinhBayTs.Tao(MAU)` ⇒ ≥ 10 bước, bảng hàng 8 dòng, KetLuan = KhongDat (vMax > 10) |

### 7.3 Mạng ống — `Thu10_MangOng.cs` (W3)
Số liệu MAU / GOC / KHO LẠNH lấy từ `CaMau` (Thu10_CaMau.cs, W2 bước 0); mọi lớp phụ lồng trong lớp `Thu10_MangOng`. Test dựng `DauVaoMang` TRỰC TIẾP (không qua
`ThamSoTl.DocVao`, W2 có thể chưa xong): I, Qmin, Smin, TPhut, LMax, KMacDinh, HangOng, Hong… gán tay (PB day-du C4).
Hàm dựng trong test: `TuTs(TsSoLieu sl)` ⇒ `DuLieuQuet` hình học thật: ống chính dọc trục x (đoạn `ong_chinh[i]` dài L), mỗi nút hàng một chữ T,
nhánh trái theo −y, nhánh phải theo +y (đoạn i dài L_i, đầu ở mỗi mút xa), cùng cao độ, DN + KT ghi đè từ `TsDoan`, nguồn đặt ĐÚNG tại nút T của hàng cuối
(không đoạn ống chính nào sau đó — PB day-du G9); `vong` của TS ⇒ `DoanVeBom` (CaQ = ca hoặc mang "cut"; dv.SoTruc = mang "vong" ? 2 : 1); họng TS ⇒ không tủ (tủ ảo tại nguồn).
| Ca | Kiểm |
|---|---|
| G1 MAU | vùng DaGiac bao mọi đầu, TL_Q1 = 2,88, K 8 gpm, Q_min 60, nhóm 3, không họng: Q_CT = 155,522396 và P_E = Pvung 0,444462 (rel 1e-6, yêu cầu tối thiểu 0,1 %); đầu chủ đạo = đầu xa nhất nhánh trái hàng I (lặp chủ đạo không đổi đầu) |
| G1b MAU + vòng + họng | + `VeBom` = 4 đoạn vòng TS (SoTruc 2), họng chung SoTia 2 QTia 2,6 PLang 0,21 L 40 Kp 0,012, LNhanh 0 ⇒ QNguon = Q_CT + QVT (tủ ảo tại nguồn), PJ = 1,127995 (rel 1e-6: họng không thắng ở cả hai cách nên PJ trùng TS dù PVT không có A_1·L_1), Qbom = 160,722396 (nhánh "Q_CT + QVT" thắng 65) |
| G1c họng thắng (MAU, PLang 0,9) | như G1b nhưng PLang 0,9 ⇒ tại nguồn P = PVT_plugin = 0,9 + 0,012·2,6²·40/100 = 0,932448 (HongThang = true); PJ = 0,932448 + Σ a·Q_d² 4 dòng (Q 160,722396; ½ trừ dòng ca) tính trong test (1e-9); in hiệu số với `LoiTs.TinhThuyLuc` cùng số liệu (lệch CÓ CHỦ Ý, 4.7.1 — PB tieu-chuan N16, G12) |
| G2 GOC | Q_CT = 23,802080; GOC hàng II chỉ lấy `nhanh_trai[2..]` + `nhanh_phai[1..]` (DaGiac chọn đúng các đầu đó) ⇒ 19,581899; một hàng ⇒ 11,897481 |
| G3 bất đối xứng | một hàng: trái 2 đầu, phải 1 đầu ⇒ QI = kết quả `LoiTs.TinhThuyLuc` cùng số liệu (1e-9) — chạy sau khi W2 xong LoiTs |
| G4 TT1 | số W6 ghi ở `10_THUY_LUC.md` mục 7 (P1, P2, q2, Pa, QI, P_nguồn) tol 1e-5 rel |
| G5 TT2 chênh cao | nguồn thấp hơn 3 m qua ống đứng ⇒ P_nguồn(TT2) − P_nguồn(TT1) = 0,03 + ΔP đoạn đứng (1e-9); Z, PDĐ2 đúng; L đoạn đứng = 3 m (bước 10 không ghi đè) |
| G6 hướng đầu | TT1 với ChenhDau = 0,2: đầu XUỐNG ⇒ P tại nút đầu = P1 − 0,002; đầu LÊN ⇒ P1 + 0,002; đầu NGANG ⇒ P1; một nhánh có cả đầu lên và xuống ⇒ khác P0 ⇒ không kiểm chéo (SaiSoKiemCheo NaN), cân bằng nút ≤ 1e-9; PB tăng đúng (đồng nhất thức 4.8 ≤ 1e-9) |
| G7 nhiều cao độ + KIỂM CHÉO | (i) MAU, GOC, TT1 (cùng P0): SaiSoKiemCheo ≤ 1e-9 (GGA ≡ đặc tính đóng B.2.10/B.2.11); (ii) hàng I: nhánh trái cao +1 m so với nhánh phải ⇒ GGA; mọi đoạn thỏa H_u − H_v = a·Q·\|Q\| (1e-12), cân bằng nút ≤ 1e-10·Q; so với lời giải chuẩn chia đôi lồng (viết trong test, cây ≤ 3 cấp) ≤ 1e-9 rel |
| G7b nhiều cấp cao độ | nhánh 8 đầu, mỗi đầu cao độ khác (+0,1 m/đầu) trên ống chính 6 hàng lệch 0,1 m/hàng ⇒ Dung + Giai < 2 s, cân bằng ≤ 1e-10·Q, KqLuoi.SoVong ≤ 30 mỗi lần Giai (PB tieu-chuan C3) |
| G8 chọn đầu chủ đạo | đầu xa thấp + đầu gần cao hơn 2 m ⇒ h* (argmin) = đầu cao, ThongTin "khác đầu xa nhất"; min q_i/q1 = 1 ± 1e-9 |
| G9 vòng nối 1 điểm | B212: vòng m→x hai nửa 20 m và 35 m DN100: P_x = P_m + a_35·(Q/2)²; đoạn x→nguồn mang cả Q; vòng chết (không mang vùng) ⇒ bỏ (KhoiBo 1), CachGiai "cay"; cùng mạng với LuonGiaiMang ⇒ CachGiai "giai_mang", P_x(giải mạng) ≤ P_x(B212) (½ Q nửa dài thiên an toàn) và hai nửa có Q tỉ lệ đúng √(a_20/a_35) |
| G9b nhiều tầng (PB tieu-chuan C2) | 2 tầng, MỖI tầng một vòng, 2 ống đứng nối hai vòng, nguồn trên vòng tầng 1, vùng ở tầng 2 ⇒ KHÔNG Loi; SoKhoiVong 1 (khối nhiều vòng) ⇒ CachGiai "b212" (4.3b; "giai_mang" khi LuonGiaiMang); cân bằng nút ≤ 1e-10·Q; Q hai ống đứng cộng = Q_CT; thêm vòng tầng 3 nối bằng MỘT ống đứng ⇒ KhoiBo 1 |
| G9c lược trên vòng (PB tieu-chuan C1) | vòng đơn DN100 chu vi 80 m, 3 hàng lược (mỗi hàng 4 đầu, cụt) rẽ ở 3 nút của vòng, nguồn trên vòng ⇒ CachGiai "b212"; cung = đoạn vòng qua 3 nút rẽ, Q cộng dồn trên cung; n thử 2 đầu cung, chọn PB lớn hơn; từ n hai nửa ½ Q (một nửa đi ngược qua cung); số tay trong test (1e-9) |
| G9d tủ trên vòng | như G9c + tủ họng chung rẽ ở nút j trên vòng (nửa 1) ⇒ so max tại j trên nửa 1; nửa 1 từ j tới x mang Q/2 + QVT, nửa 2 Q/2; cùng mạng LuonGiaiMang ⇒ 4.7.1b: PVT thắng ⇒ mọi P nút dời đúng một lượng, q_i không đổi |
| G9e Hình B.1 C (hàng nối hai nhánh vòng) | 3 hàng nối CẢ HAI nhánh vòng (đầu nằm trên chu trình) ⇒ KHÔNG Loi, CachGiai "b212" (4.3b; "giai_mang" khi LuonGiaiMang); cân bằng ≤ 1e-10·Q; PNguon ≤ PNguon của cùng mạng có mỗi hàng cắt khỏi một nhánh (cách tay thiên an toàn cũ); vùng hai phía điểm cấp vòng ⇒ "b212" (n = x), không Loi |
| G7c đầu đóng / nhánh chết (D1) | 2 mạng 4 nút tính tay: đầu cao đóng rồi mở lại; vòng Q ≈ 0 ⇒ GGA hội tụ, đúng số tay |
| G9h tủ rẽ trong vùng (D1: C4-1 … C4-7) | tủ rẽ trên ống thật, trên cung, trên nửa của khối dưới E (nửa nặng / nhẹ), khe bỏ: P_sp(j), P_họng(j), PB tính tay; hai nửa, bảng ĐOẠN, ApHong, cảnh báo, K14 (hai phía dài bằng nhau ⇒ DN nhỏ) |
| G9i quét tủ (D1) | đặt tủ lần lượt trên mọi ống của 5 mạng ⇒ bất biến `SoatTu`; cây: PB = giải mạng 1e-9; vòng: ≥ giải mạng − 1 % |
| G9k lưới ngẫu nhiên (D1, D1b) | 500 hạt × PLang 0,6 / 0,05: không lỗi nội bộ, `SoatTu`, cây = giải mạng; hai tủ ⇒ PB, Qbom = lớn nhất khi thử từng tủ |
| G9l hai tủ (D1b, D1c) | tủ cuối ống chính DN65 trong vùng so với tủ gần nguồn có nhánh dài: chọn tủ cho PB lớn hơn (R_c chọn sai); vùng tự động: PB, Qbom, số đầu = trường hợp nặng nhất khi chỉ để từng tủ |
| G9m thứ tự vẽ, soi gương (D1b) | hai ô vuông: 11 cách đặt đầu × 4 soi gương × 2 thứ tự vẽ ⇒ cung tránh x (loại 1), đầu 6 cùng PB; 700 lưới ngẫu nhiên vẽ ngược thứ tự ⇒ PB, Qbom không đổi 1e-6; đảo chiều mút ống, dời gốc toạ độ ⇒ không đổi |
| G9n hai đường tới bơm, mạch riêng (D1c) | đường họng thắng ở nút rẽ mà đường đầu phun thắng ở bơm (và ngược lại); 2 mạch riêng khác tầng ⇒ tủ cho PB_VT lớn nhất; phương án (b) lỗi ⇒ lỗi chặn; vòng hai vị trí n: số đầu không đổi theo P lăng; họng riêng quyết định ⇒ PB_sp, vùng y như mạng không họng |
| G9o soát vòng 3 (D1d) | chuỗi 6 vòng: phương án đã thử, số đầu không theo P lăng; xoay 60 hướng + lật + dời VN2000 ⇒ một kết quả; đầu cách 8450/8 mm; K6 họng riêng; hai block cụm van cách 0 / 0,6 / 12 m; cao độ gốc 1500 m, giải mạng 269 mạng ⇒ không lỗi nội bộ, PB như gốc 0 |
| G9p soát đột biến (D1f) | 43 ca: lật gương × xoay 30° × dời VN2000, hoà nhau, đầu xa như nhau, đa giác bắt điểm, chọn nguồn, họng riêng cùng bơm tính tay, cảnh báo không lẫn, câu chữ. Mỗi ca giữ một dòng mã mà bộ thử trước không thấy khi hỏng: 118 đột biến, 114 đỏ, 4 không đổi kết quả |
| G9q cắt khúc, lật gương (D1g) | lưới đều, vòng đều: 9 ca mỗi ống vẽ liền hay hai khúc, 7 ca nhà lật ba kiểu ⇒ PB, Qbom không đổi 1e-9; vòng hai khe bằng nhau ⇒ bỏ khe để lại nhánh cụt dài hơn, đánh số chiều nào cũng vậy. 14 đột biến, 14 đỏ |
| G9f vòng vẽ ≡ `vong` TS (PB tieu-chuan G12) | MAU không họng + VÒNG VẼ từ nút nguồn cũ: nửa 1 = 85 + 44,3 + 34 m DN125, nửa 2 = 100 m DN125, x → nguồn mới 4 m DN125 (cầu) ⇒ PNguon = PJ của `LoiTs.TinhThuyLuc(MAU, hong null)` (rel 1e-6) |
| G10 TuDong C07 | lược 3 hàng × 6 đầu, Smin nhỏ: vùng = hàng I đủ + đầu GẦN nút của hàng II; ống chính cấp ở GIỮA (hàng hai phía): mọi đầu rẽ từ một nút là một nhóm, theo chiều dài ống từ nút ⇒ đầu 7–10 = (6; ±1,5), (6; ±4,5); tăng n tới Q_CT ≥ Q_yc; Ω = Stt/n; TL_Q1 rỗng ⇒ q1 = Ω·i |
| G11 CT5 | vùng gồm mọi đầu, Stt < Smin ⇒ HeSoCt5 = Stt/Smin, Q_yc giảm; ApDungCt5 = false ⇒ HeSoCt5 = 1 |
| G11b Stt hợp ô (PB tieu-chuan N1) | lưới 3 × 3,4 m: vùng 6 đầu hàng I + 2 đầu hàng II (chữ L) ⇒ BuocDau = {3; 3,4}, Stt = 8·3·3,4 = 81,6 (1e-9), KHÔNG bằng diện tích bao lồi |
| G12 họng | 2 tủ, tủ xa/cao được chọn; P tại nút rẽ = max; từ nút rẽ Q += QVT; mạch riêng (thành phần riêng + nguồn họng) ⇒ trục không cộng QVT, PB = max; tủ tầng thấp gần bơm: P_max > 0,4 ⇒ K10 liệt kê ĐÚNG tủ đó (không phải c*); > 0,45 ⇒ K17; nút rẽ trên ống DN50 ⇒ K14; SoTia 3 ⇒ K16 (PB tieu-chuan C4) |
| G13 bơm, bể | PB = P1 + PDĐ1 + PDĐ2 + 0,2·Σ + Z − PH (từng số); chế độ Chi tiết ⇒ không 20 %; Qbom = max(Q_CT + QVT, Q_yc + QHmin) + QThem + QNgoai: ca Q_CT nhỏ ⇒ nhánh "Q_yc + QHmin" thắng; W = 3,6·(t/60)·(Qbom − QNgoai) + 3,6·3·QNgoai; SoTruc 1 ⇒ mọi dòng về bơm cả Q; ViTriBdk "tram_bom" ⇒ ApBoDieuKhien = PB + PH |
| G14 kiểm | đoạn v > 10 ⇒ K5 KHÔNG ĐẠT; đầu P > 1 ⇒ K6; đầu ngoài vùng tầng thấp P_max > 1 ⇒ K6b; K mặc định ⇒ K11; bước đầu 4,5 m nhóm 1 ⇒ K13; 1,2 m ⇒ K13; đoạn thiếu DN trong phần tính ⇒ Loi, ngoài phần tính ⇒ không lỗi; DN200 khí–nước ⇒ hàng hàn điện + CẢNH BÁO, không Loi; B.1 nhám nhỏ nhất DN100 ⇒ Loi "ô -" |
| G15 dựng đồ thị | gộp khe 0,03 m; tách T (mút chạm giữa đoạn); hai ống CẮT nhau cùng cao độ ⇒ NỐI (NoiGiao Có), NoiGiao Không ⇒ không nối, khác cao độ 0,5 m ⇒ không nối; polyline bulge / Arc ⇒ một đoạn, L = độ dài cung; đầu giữa đoạn ⇒ tách; đầu cách 0,5 m ⇒ DauLe; chữ "DN50" ⇒ đoạn gần, lan qua co, dừng ở đầu phun; ống đứng 2 tầng khớp theo tên và theo vị trí, Khoa "dung:…"; nhánh họng Khoa "hong:…"; nguồn tự chọn = UngVienNguon (van) nếu có, không có ⇒ mút DN lớn nhất; thành phần rời đếm đúng; thành phần chỉ có tủ ⇒ NutNguonHong, không đếm rời; Z thật 3,6 trên tầng CaoSan 3,6 ⇒ CanhBao "tuyệt đối", ZThatTuyetDoi ⇒ z = 3,6 |
| G16 đánh số + mô hình | nhãn 1 = đầu chủ đạo; mọi KqNut có nhãn duy nhất; KqDoan.Nhan = "xa-gần"; `MoHinhThuyLuc.Tao(m, kq, 0)`: số Net3 = số đoạn mạng, Nhan3 lớp "PCCC_TT_SD_NUT" = số KqNut, có 1 VungDaGiac3; mọi Lop bắt đầu "PCCC_TT_SD_"; dzTang 5 ⇒ Z mọi đối tượng tầng 2 tăng 5 |
| G17 hiệu năng | lưới 40 × 40 đầu (1 600 đầu, ~3 300 đoạn) TuDong ⇒ Dung + Giai < 5 s |
| G17b hiệu năng nhiều cao độ (PB cad C2, day-du C3) | như G17, mỗi hàng lệch cao 0,1 m và Z đầu ngẫu nhiên (hạt giống cố định) ±0,3 m ⇒ Dung + Giai < 5 s, cân bằng ≤ 1e-10·Q; lưới 40 × 40 có ống góp hai đầu (lưới thật, LuonGiaiMang) < 5 s |
| G18 không sửa mạng (PB cad N10) | Giai hai lần trên cùng m với hai vùng DaGiac khác nhau ⇒ số Nut/Doan của m không đổi; số NutMang có Nhan ≠ "" = số KqNut của lần SAU |
| G19–G20 (sửa vòng 1) | G19: K3 vùng gồm mọi đầu / CT5 tắt, thuyết minh mọi bước có ký hiệu + số thay vào, Stt đa giác; G20: nguồn tự chọn, Z rác, TachTruc, DuyetO + chặn 1e6 ô |
| G21 + G1b/G1c/G9d/G12 (18/12) | G21: tầng 2 sàn 3,6, đầu XData z 0,3 + TL_Z_THAT tuyệt đối ⇒ ZDau 3,9; Z thật 3,9 ⇒ cảnh báo TUYỆT ĐỐI. Bước "So áp tại nút rẽ": PSpNutRe, PHongNutRe hữu hạn khi họng chung mạch, max = P(j) (1e-9), thuyết minh in cả hai số; họng riêng / không họng ⇒ NaN |

### 7.4 accoreconsole — `thu_cad_tinh.ps1` + `ThuCadTinh.cs` (W4)
`bien_dich_thu.ps1` ⇒ DLL thử; csc `ThuCadTinh.cs` (acdbmgd + accoremgd, lệnh `THU_TT_DUNG <ca>`) dựng bản vẽ bằng mã: block định nghĩa tạm tên `SPR_DAU_DOWN`
(một Circle — `MaThietBi` nhận qua tên block = mã `loai=block`), `HVT_TU`, Polyline trên `PCCC_ONG_DNxx`, Circle + DBText `OD1` trên `PCCC_TT_ONGDUNG`. INSUNITS 4 (mm).
`thu_cad_tinh.ps1` BẮT BUỘC đặt `$env:TKPCCC_TT_DIR = <worktree>\07_CAD\19_TINH_TOAN_PCCC` TRƯỚC khi gọi accoreconsole (kế thừa env; `nguon_vat_tu.txt` của DLL thử trỏ
`%TEMP%` nên TimDuLieu bước 3–4 không tìm ra 19_ — PB cad N2), và `$env:TKPCCC_TT_THAMSO = <19>\04_KIEM_THU_TINH\ca\<ca>.json` mỗi ca.
Mỗi ca = `.scr` ASCII (chữ Việt không có trong .scr) do script sinh trong `%TEMP%`; đọc output UTF-16 như `chay_thu.ps1`; đọc thêm `<ThuMucKq>\KQ.json` (ConvertFrom-Json — KqJson không có NaN).
Dấu nhắc `PCCC_TT_THUYLUC` cố định 7 câu (mục 1.2) ⇒ .scr mẫu ca A (một tầng = cả bản vẽ; dòng trống = Enter; chú thích sau `;` chỉ để đọc, script không ghi):
```
THU_TT_DUNG A
PCCC_TT_THUYLUC
                   ; khung tang 1 = ca ban ve
                   ; cao do san 0 (mac dinh)
0                  ; cao do tim ong so voi san (bat buoc tang 1)
Khong              ; them tang
                   ; nguon sprinkler tu chon
                   ; nguon mach hong rieng tu chon
DaGiac             ; + cac dinh bao moi dau + dong trong (ca A = G1: vung bao moi dau)
```
| Ca | Dựng | Kiểm (dòng `[TKPCCC_TT]` + KQ.json) |
|---|---|---|
| A cây | hình học MAU (G1) ở mm; ghi đè `ca/A.json` (7.5) | QUET dau=48, hong=0, thieu_dn=0; KQ qct = 155,5224 (rel 1e-5), pnguon = 0,444462, ap_hong = null, ket_luan có; HTML tồn tại, > 5 kB, chứa "TCVN 7336" |
| B vòng | vòng DN100 + một hàng 4 đầu | KQ loi rỗng, pnguon > P_m, so_khoi_vong = 1, cach_giai "b212"; thêm vòng ở tầng KHÁC không mang vùng ⇒ vẫn giải được (loi rỗng); hàng nối hai nhánh vòng ⇒ loi rỗng, cach_giai "giai_mang" (KqJson thêm khoá "cach_giai") |
| C hai tầng | TT1 trên tầng 2 (sàn +3,6 m, khung riêng, gốc tầng = cùng giao trục), ống đứng OD1 ở cả hai tầng, nguồn ở tầng 1 | QUET tang=2 ong_dung=1; pnguon(C) − pnguon(cùng mạng một tầng) = 0,036 + ΔP đứng (1e-6) |
| C0 (sửa vòng 1) | tầng 1 không khung + thêm tầng qua dòng lệnh | lệnh dừng, báo lỗi, không QUET / KQ, không đổi bản vẽ |
| C2 (18/12) | như C, đầu phun có XData z = 0, `ca\C2.json` đặt `TL_Z_THAT` = Tuyệt đối | KQ trùng ca C (XData z vẫn so với sàn); thu_cad_tinh lần 3 có 5 dòng KQ + 5 dòng QUET |
| D gán | `THU_TT_DUNG D` vẽ đoạn đích CUỐI CÙNG ⇒ .scr: `PCCC_TT_GAN` · `L` · (Enter) · `Dn` · `65`, rồi quét lại (PB cad N5: không gõ được handle ở Select objects) | đoạn đó DN 65 (QUET thieu_dn giảm); `PCCC_TT_GAN` · `L` · (Enter) · `Xoa` ⇒ trở lại |
| E sơ đồ | sau ca A: `PCCC_TT_SODOKG` điểm (200000,0) | SODO ve > 0, bang=3, pa=chinh; mọi entity có XData sodo nằm bên phải x ≥ 200000; chạy lại ⇒ xoa = ve lần trước (ve ĐẾM cả 3 Table), tổng entity sodo không đổi |
| F không UI | toàn bộ trên | không ngoại lệ; `TT_MoUi` trả false |
| G đổi vùng | sau ca A: `PCCC_TT_VUNG` · `DaGiac` · đỉnh bao hàng I · (Enter), rồi `PCCC_TT_THUYLUC` với mọi câu (Enter) = giữ | `PCCC_TT_VUNG` không in dòng QUET (không quét lại); KQ hoat_dong = số đầu hàng I |
| H đường hộp thoại | bản vẽ ca C: `PCCC_TT_TANG` · 2 góc khung tầng 1 · gốc; `PCCC_TT_TANG` · khung tầng 2 · gốc (TangDangChon −1 ⇒ thêm dòng); `THU_TT_DUNG HOPTHOAI` (đặt CaoOng 2 dòng + `PhienThuyLuc.TuHopThoai = true` — thay cho nút UI); `PCCC_TT_THUYLUC` KHÔNG có dòng trả lời nào | 2 dòng `TANG chi=0`, `chi=1`; QUET tang=2 và KQ trùng ca C (1e-9); sau lệnh TuHopThoai = false (in qua `THU_TT_DUNG TRANGTHAI`) |

### 7.5 File ghi đè tham số (`TKPCCC_TT_THAMSO`, đọc bởi `ThamSoTl.GhiDe`)
`ca/A.json` (ca A — đúng số liệu MAU, KHÔNG đổi hàng ống: ống chính DN125 giữ K_T khí–nước 16940 để khớp 155,5224 — PB cad N4):
```json
{ "TL_NHOM": "3", "TL_Q1": "2,88", "TL_K": "8", "TL_K_DV": "gpm/psi^0,5", "TL_HONG_CO": "Không", "TL_Z_BOM": "0", "TL_VE_BOM_SO_TRUC": "2",
  "_ve_bom": [ { "dn": 125, "l": 85 }, { "dn": 125, "l": 44.3 }, { "dn": 125, "l": 34 }, { "dn": 125, "l": 4, "ca": true } ] }
```
Mẫu CÚ PHÁP (chỉ minh hoạ; test P-TL dùng; KHÔNG dùng cho ca A vì đổi DN125 sang hàn điện 133×3,5 K_T 13190):
```json
{ "TL_NHOM": "3", "TL_Q1": "2,88", "TL_VE_BOM_SO_TRUC": "2",
  "_ve_bom": [ { "dn": 125, "l": 85, "ca": false }, { "dn": 125, "l": 4, "ca": true, "hut": false } ],
  "_hang_ong": { "125": "han_dien|133|3,5" } }
```
Khoá `TL_*` = giá trị chuỗi (kiểu VN), Nguon = Nhap; `_ve_bom` ⇒ danh sách `DoanVeBom`; `_hang_ong` ⇒ "loai|od|day" chọn hàng B.2. Khoá lạ ⇒ CanhBao.
Muốn thử K_T ghi đè từ CAD: XData `kt=` trên đoạn (quét đọc vào `DoanTho.KtGhiDe`).

### 7.6 UI (W5, W1) — biên dịch + thử tay
`bien_dich_thu.ps1` phải ra `OK` (UI.dll biên dịch cùng Cad.dll). Thử tay trong AutoCAD 2021 (không chạy `thu_gui.ps1` khi AutoCAD đang mở): GÕ `PCCC_TINHTOAN` ⇒ MỞ cửa sổ
(không "Unknown command" — kiểm `[assembly: CommandClass]`, PB cad C1); `PCCC`, `PCCC_BLOCK`, `PCCC_BANQUYEN` vẫn chạy; thẻ Tầng: Thêm tầng, "Chọn trên bản vẽ…" ⇒ bấm khung + gốc rồi dòng tự điền; Quét KHÔNG hỏi
gì ở dòng lệnh ⇒ thẻ Số quét có số; thẻ Tầng sửa cao sàn ⇒ mạng dựng lại không hỏi lại; nút Nguồn…, Vùng… chạy lệnh; ? từng dòng của MỌI lưới cuộn đúng mục; ô "3.200" tô đỏ + gợi ý; sửa nhóm ⇒ i/Q/S đổi; Tính ⇒ bảng tô màu + 3D xoay/zoom/pan;
nhấp nút trên 3D ⇒ chọn dòng bảng và ngược lại; Lưu phương án ×2 ⇒ bảng PHƯƠNG ÁN; đóng rồi mở lại cửa sổ, Quét ⇒ không lỗi ObjectDisposed (gỡ DaDoi); Vẽ sơ đồ (2 tầng
không chồng hình); Thuyết minh mở trình duyệt; chế độ Tính nhanh ra số như web với MAU khi tắt Sửa R4, dải ghi chú khác biệt hiện.

### 7.7 Tiêu chí và lệnh chạy (trong worktree)
```
set TKPCCC_DU_LIEU=C:\Users\HP\OneDrive\1_Claude\1_TKPCCC        (chỉ chay_thu.ps1 chung cần: bản vẽ thật ở cây chính)
W=C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\.claude\worktrees\tinh-toan-pccc
powershell -ExecutionPolicy Bypass -File %W%\07_CAD\19_TINH_TOAN_PCCC\04_KIEM_THU_TINH\thu_tinh_toan.ps1 [-PhepTinh 10]   ⇒ TAT CA DAT
powershell -ExecutionPolicy Bypass -File %W%\07_CAD\19_TINH_TOAN_PCCC\04_KIEM_THU_TINH\bien_dich_thu.ps1                ⇒ OK <thư mục>
powershell -ExecutionPolicy Bypass -File %W%\07_CAD\19_TINH_TOAN_PCCC\04_KIEM_THU_TINH\thu_cad_tinh.ps1                 ⇒ TAT CA DAT
powershell -ExecutionPolicy Bypass -File %W%\07_CAD\04_KIEM_THU\chay_thu.ps1   ⇒ không thêm lỗi mới so với main (bộ chung đang đỏ do phiên báo cháy, G mục 7)
python %W%\09_SCRIPTS\kiem_lien_ket.py   ⇒ chỉ thêm ĐÚNG 8 CẢNH BÁO "lệnh … chưa khai báo" (PCCC_TINHTOAN, PCCC_TT_THUYLUC, PCCC_TT_TANG, PCCC_TT_GAN, PCCC_TT_SODOKG,
                                           PCCC_TT_NGUON, PCCC_TT_VUNG, THU_TT_DUNG), KHÔNG cảnh báo ma-vat-tu mới, không LỖI (3.0)
```
Xong đợt = cả ba script 19_ ra `TAT CA DAT`/`OK` + review `cad-review` + thử tay 7.6.

---

## 8. Chia việc W1..W6

Cách chạy chung: mọi việc làm trong CÙNG worktree `07_CAD/.claude/worktrees/tinh-toan-pccc`, CHỈ tạo/sửa file của mình (bảng mục 2), KHÔNG commit (phiên điều phối
commit sau mỗi sóng), KHÔNG sửa file chung 07_CAD, sổ sách ở cây chính. Tự kiểm bằng `thu_tinh_toan.ps1 -Chi <tên file thuần cần> -Thu <tên file thử>` để không vấp
file đang viết dở của việc khác. Xong thì ghi `bao_cao` ngắn (làm gì, kiểm gì, lệch hợp đồng nào — lệch phải ghi, không tự sửa file người khác).
**Bước 0 (đầu sóng 1, việc đầu tiên của từng người — PB day-du C4, cad G8):**
- W1: `SoVn.cs`, `SoTinh.cs`, `TimDuLieu.cs`, `MoHinh3D.cs`, `MdHtml.cs` (kiểu + thân đơn giản), `thu_tinh_toan.ps1`, `ThuChung.cs`.
- W3: chép NGUYÊN `MangOng.cs` (mục 3.4, gồm `HangB2`).
- W2: `Bang7336.cs` (chữ ký đủ + `Nap`), `KieuTs.cs` (ĐỦ mọi lớp `Ts*` mục 3.5), `Thu10_CaMau.cs` (ĐỦ MAU, GOC, KHO LẠNH theo F mục 2.1), `LoiTs.cs` khung (mọi hàm
  thân `throw new NotImplementedException()`) ⇒ W3 biên dịch được `Thu10_MangOng.cs` ngay.
- W6: khoá JSON `bang1`, `bang3`, `b1`, `b2`, `h7`, `k_dau_phun`, `kp_voi`, `h27`, `h212_cao_van` (đủ cho W3 tự kiểm G1, G1b, G12 sớm).
Việc khác dùng chữ ký mục 3 (bản nháp NGOÀI repo) tới khi bước 0 có. Thứ tự chờ trong sóng 1: W3 ca G3, G1c, G9f (so với `LoiTs`) chạy sau khi W2 báo `LoiTs` xong;
W2 ca B-NAP đủ khi W6 xong JSON; W3 ca G4 khi W6 có ca TT1 trong `10_THUY_LUC.md`.

| Mã | Tên | File sở hữu | Phụ thuộc (hợp đồng) | Tự kiểm | Sóng · gợi ý model |
|---|---|---|---|---|---|
| W1 | Khung tính toán chung (cad + ui) + hạ tầng thử | `05_NEN_TANG_TINH/cad/{SoVn,SoTinh,MdHtml,ThuyetMinhHtml,TimDuLieu,MoHinh3D,VeGdi,KhungCad}.cs`, `05_NEN_TANG_TINH/ui/{CuaSoTinhToan,CuaSoTroGiup,LuoiThamSo,LuoiKetQua}.cs`, `04_KIEM_THU_TINH/{thu_tinh_toan.ps1,bien_dich_thu.ps1,ThuChung.cs,Thu05_Khung.cs}` | không (dùng lại API plugin mục 3.2) | `thu_tinh_toan.ps1 -PhepTinh 05` ⇒ TAT CA DAT (7.1); `bien_dich_thu.ps1` ⇒ OK | 1 · Opus, effort high |
| W2 | Bảng tra 7336 + chuyển lõi TS + tham số | `10_THUY_LUC/cad/{Bang7336,KieuTs,LoiTs,ThamSoTs,ThamSoTl,TrinhBayTs}.cs`, `04_KIEM_THU_TINH/{Thu10_LoiTs,Thu10_CaMau}.cs` | 3.1 (W1), 3.4 (W3: `HangB2`, `DauVaoMang`, `DuLieuQuet`, `DoanVeBom`, `HongTl`), JSON 6.1 (W6), đặc tả F mục 1–2 | `thu_tinh_toan.ps1 -PhepTinh 10 -Thu Thu10_LoiTs` ⇒ 15 ca vàng + 7.2 DAT | 1 · Opus, high |
| W3 | Mạng ống thuần: đồ thị, giải (cây / B.2.12 / giải mạng GGA), vùng, họng, bơm, trình bày, mô hình 3D | `10_THUY_LUC/cad/{MangOng,DungDoThi,DacTinh,GiaiLuoi,VungTinh,GiaiMang,HongBom,TrinhBayTl,MoHinhThuyLuc}.cs`, `04_KIEM_THU_TINH/Thu10_MangOng.cs` | 3.1 (W1), 3.5 `Bang7336`, `KieuTs`, `CaMau` (W2 bước 0), `LoiTs` chỉ trong ca G3, G1c, G9f, ca tay TT1 (W6 mục 6.2) | `thu_tinh_toan.ps1 -PhepTinh 10 -Thu Thu10_MangOng` ⇒ G1–G18 (kể cả G1c, G7b, G9b–G9f, G11b, G17b) DAT (G1 MAU khớp TS ≤ 1e-6) | 1 · Opus, high (lõi khó nhất) |
| W6 | Tri thức nút ? + luật + dữ liệu JSON (+ khối bản đồ README ghi trong `bao_cao`, phiên chính chép) | `01_TRI_THUC_TINH/10_THUY_LUC.md`, `02_LUAT_TINH/LUAT.md`, `03_DU_LIEU_TINH/thuy_luc_7336.json` | mã tham số + mã lưới 3.9, kiểm K1–K17 4.9, lược đồ 6.1, khuôn `00_MAU_TRI_THUC.md`, file nguyên văn ở `01_TRI_THUC/08_CHUA_CHAY_NUOC/` | JSON hợp lệ (`python -I -c "import json;json.load(open(...,encoding='utf-8'))"`); mỗi `nguyen_van` có trong file `nguon` (script python tạm ngoài repo); mọi mã 3.9 có một dòng bảng mục 3; ca TT1–TT4 tính đủ 6 chữ số | 1 · Opus, high (nguyên văn) |
| W4 | CAD thủy lực: phiên (+ phương án, sửa tầng / nguồn / vùng), quét, 6 lệnh CAD (`PCCC_TT_THUYLUC`, `_TANG`, `_GAN`, `_SODOKG`, `_NGUON`, `_VUNG`), sơ đồ + bảng, thử accoreconsole | `10_THUY_LUC/cad/{PhienThuyLuc,QuetMangOng,LenhThuyLuc,VeSoDoKg}.cs`, `04_KIEM_THU_TINH/{thu_cad_tinh.ps1,ThuCadTinh.cs,ca/*.json}` | 3.2 `TT_*` kể cả `TT_DamBaoLayerSoDo`, `TT_HoiSo(min, max)` (W1), `MdHtml.LayMuc` (W1), 3.5 `ThamSoTl`, `Bang7336` (W2), 3.6 `DungDoThi`, `GiaiMang`, `TrinhBayTl`, `MoHinhThuyLuc` (W3), `ThuyetMinhHtml`, `VeGdi`, `PhepChieu` (W1); API plugin `MaThietBi`, `BoiCanh`, `DocAlias`, `HeSoMet`, `DamBaoLayer`… | `bien_dich_thu.ps1` OK; `thu_cad_tinh.ps1` ⇒ ca A–H (7.4) DAT; `kiem_lien_ket.py` đúng 8 cảnh báo lệnh | 2 · Opus, high |
| W5 | UI trang thủy lực + chế độ tính nhanh + khung xem 3D | `10_THUY_LUC/ui/{TrangThuyLuc,TrangTinhNhanh}.cs`, `05_NEN_TANG_TINH/ui/KhungXem3D.cs` | 3.3 (W1: `ITrangTinh`, `LuoiThamSo` + `CotHoi`/`NutHoi`, `LuoiKetQua` + `ChonDong`/`ChonNhan`, `CuaSoTroGiup`), 3.7 `PhienThuyLuc` (W4: kể cả `ThuMucKq`, `SuaDn`, `SuaTang`, `TangNhap`, `TuHopThoai`, `TangDangChon`, `ThemTang`, `XoaTang`, `PhuongAn`, `LuuPhuongAn`, `BangPhuongAn`), `MdHtml.LayMuc` (W1), 3.5 `ThamSoTs`, `ThamSoTl.CapNhatTraBang`, `LoiTs`, `TrinhBayTs`, `Bang7336.CacHangB2`/`CacHangH56` (W2), `VeGdi`, `PhepChieu`, `ThuyetMinhHtml` (W1), `GiaoDien`, `BanQuyen.ChoChay` (sẵn có) | `bien_dich_thu.ps1` OK; danh sách thử tay 7.6 (người dùng hoặc phiên chính chạy trong AutoCAD) | 2 · Opus, medium |

Sóng 1: W1 ∥ W2 ∥ W3 ∥ W6 (bước 0 trước). Sóng 2: W4 ∥ W5 (W4 viết `PhienThuyLuc.cs` TRƯỚC — W5 cần).
**Tùy chọn chạy sớm W4/W5 song song sóng 1** (hợp đồng mục 3 đủ chữ ký cho mọi lời gọi chéo): sau bước 0, W4/W5 viết mã theo mục 3; biên dịch thử bằng bản nháp
chữ ký các lớp CHƯA có (thân `throw new NotImplementedException()`), mỗi việc tự chép vào thư mục `%TEMP%` riêng, KHÔNG đặt trong worktree (glob `build.bat` sẽ gom
⇒ trùng lớp). Tự kiểm thật (`bien_dich_thu.ps1`, `thu_cad_tinh.ps1`, thử tay 7.6) dời tới khi W1–W3 báo xong. Lệch hợp đồng phát hiện lúc đó ghi `bao_cao`, phiên điều phối sửa. Sau sóng 2 — **tích hợp** (phiên điều phối):
chạy đủ 7.7, sửa lệch hợp đồng (ghi lại người sửa), review `cad-review` (Opus max) theo `07_CAD/CLAUDE.md`, commit nhánh `tinh-toan-pccc`, merge `main` khi đạt; việc file chung ở 9.2.

---

## 9. Rủi ro, tích hợp file chung để sau, điểm cần hỏi người dùng

### 9.1 Rủi ro và cách tránh
| # | Rủi ro | Cách tránh |
|---|---|---|
| R1 | 20_ (chưa commit) nằm trong glob build ở cây chính ⇒ khi merge, một DLL có cả 19_ và 20_ | đã grep: không trùng lớp / lệnh / layer / XData / env / thành viên `Lenh` (mục 3.0); không chạm trang "Tính PCCC" của 20_; số phận 20_ hỏi người dùng (9.3 #13) |
| R2 | Phiên báo cháy đang sửa file chung, bộ `chay_thu.ps1` đỏ sẵn | 19_ không sửa file chung; kiểm bằng 3 script riêng; với bộ chung chỉ yêu cầu "không thêm lỗi mới" |
| R3 | Nhiều agent cùng một worktree | mỗi việc chỉ file của mình, không commit; tự kiểm bằng `-Chi`/`-Thu`; bước 0 đưa kiểu dữ liệu chung lên trước |
| R4 | Bản vẽ ngoài "bẩn": khe hở, đoạn chồng, ống trong block, polyline 2D cũ, block đầu phun lệch tâm | dung sai là tham số (thẻ Tham số), đếm + cảnh báo ở thẻ Số quét, `PCCC_TT_GAN`, thẻ Đoạn ống sửa DN. Shortcut: dùng `Position` của block, chưa tính tâm hình học (E 2.2) — block lệch > 0,3 m thành đầu lẻ; nâng cấp khi gặp bản vẽ thật như vậy |
| R5 | Vùng TuDong / đầu chủ đạo sai trên mạng không dạng lược | thứ tự C07 tổng quát theo đường ống (4.5), so 2 ứng viên (4.6), lặp đầu bất lợi; vùng luôn hiện trên 3D + sơ đồ; người dùng chuyển DaGiac/Chon |
| R6 | Mạng vòng / lưới phức tạp | mặc định mọi khối vòng ⇒ B.2.12 mở rộng (4.3b: cung + hai nửa ½ Q, quy ước [KBT:22], người dùng chốt 18/12 #14); GIẢI MẠNG GGA khi chọn "Giải mạng mọi trường hợp"; không còn Loi cấu hình; ca G9–G9o. ½ Q lệch giải mạng cả hai phía (hệ lưới cao hơn nhiều lần): số đo ở `10_THUY_LUC.md` mục 8; đợt D3 thêm cảnh báo hai phía |
| R7 | Nhiều cao độ / GGA không hội tụ hoặc sai | GGA (Newton, hội tụ bậc 2) + kiểm cân bằng nút 1e-10·Q + kiểm từng đoạn; cùng P0 ⇒ kiểm chéo với đặc tính đóng ≤ 1e-9; sai ⇒ kq.Loi "lỗi nội bộ" (không ném); G7, G7b, G9, G17b |
| R8 | Hiệu năng (nghìn đầu, TuDong lặp n) | lưới băm; mạng hoạt động sau tỉa nhỏ; LDLᵀ thưa thứ tự bậc nhỏ nhất (cây không lấp ⇒ O(N) mỗi vòng Newton); GiaiTheoQ1 ≤ 200 vòng chia đôi, khởi động ấm; ca G17, G17b < 5 s |
| R9 | JSON lệch nguyên văn | test B-NAP so từng `nguyen_van` với file tri thức; trị số không có nguyên văn để người dùng nhập (CNNV) |
| R10 | UI: WebBrowser (IE), luồng | HTML/CSS đơn giản + `X-UA-Compatible IE=edge`; `PhienThuyLuc.DaDoi` gọi trên luồng AutoCAD, UI dùng `BeginInvoke` khi cần; `GiaoDien.An` bọc lỗi |
| R11 | Bản phát hành chưa có dữ liệu cạnh DLL (build.bat chưa chép) | `TimDuLieu` đi qua repo (`nguon_vat_tu.txt`); bản cài không repo sẽ báo rõ "không tìm thấy thuy_luc_7336.json" tới khi làm 9.2 #3 |
| R12 | K ghi ở thuộc tính block không đơn vị ⇒ đoán sai | quy tắc < 2 ⇒ TCVN, < 30 ⇒ gpm, ≥ 30 ⇒ l/(min·bar^0,5), dùng chung cho nhãn, thuộc tính, ô sửa có chữ K (D2: `Bang7336.DocK`; đơn vị lạ ⇒ từ chối); hiện nguồn K từng đầu ở thẻ Số quét, thẻ Đầu phun (K), bước P1; K11 cảnh báo |
| R13 | `kiem_lien_ket` cảnh báo 8 lệnh chưa khai (7 lệnh + `THU_TT_DUNG`) | chấp nhận đợt này (chỉ CẢNH BÁO), hết khi làm 9.2 #2, #10 |
| R15 | Áp cao ở tủ / đầu gần bơm bị bỏ sót (kiểm ở chỗ áp thấp) | cận trên P_max mọi tủ / đầu quét được (4.8), K6b, K10, K17 |
| R16 | Nhập "3.200" thành 3 200 (docSoVN) | ThamSo.Min/Max + gợi ý "có phải 3,2?" ở lưới, DocVao, TT_HoiSo |
| R14 | Mã thuần lỡ chứa chữ `Autodesk` (chú thích) ⇒ bị loại khỏi exe thử, lỗi biên dịch khó hiểu | `thu_tinh_toan.ps1` in danh sách file bị loại; review kiểm |

### 9.2 Việc tích hợp file chung (MỘT commit riêng, khi phiên báo cháy rảnh)
**ĐÃ LÀM C5 19/12** (`06ed59a` trên `main`): mục 1–5, 8, 10 xong; 6 không cần; 7 để sau; 9 giữ nguyên. Thêm ngoài danh sách: `build.bat` + glob biên dịch của `chay_thu`, `thu_mcp`, `thu_ban_quyen`, `bien_dich_thu` bỏ `20_Tinh_PCCC` (#13); trang "Tính PCCC" = lưới thẻ `BangTienIch` (`PhanHe.TINH_PCCC`, 8 thẻ); `HUONG_DAN_SU_DUNG.md` 4.8.
1. `05_NEN_TANG/cad/Lenh.cs` `DS_LENH`: 8 dòng `PCCC_TINHTOAN`, `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_SODOKG`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG`,
   `PCCC_TT_GHIK` (thêm ở C3 19/12) (tên, việc, cách dùng).
2. `TKPCCC.bundle/PackageContents.xml`: 8 `<Command Local="…" Global="…"/>` ⇒ hết 8 cảnh báo `kiem_lien_ket`.
3. `build.bat` (ASCII): chép `19_TINH_TOAN_PCCC\01_TRI_THUC_TINH\*` và `03_DU_LIEU_TINH\*` vào `%OUT%\tinh_toan\` (giữ cây con).
4. `04_KIEM_THU/chay_thu.ps1`: gọi `19_TINH_TOAN_PCCC\04_KIEM_THU_TINH\thu_tinh_toan.ps1` (+ `thu_cad_tinh.ps1` hoặc gộp ca vào bộ chung).
5. `05_NEN_TANG/ui/BangChinh.cs`: nút / trang mở `PCCC_TINHTOAN` (đang có trang "Tính PCCC" của 20_ — theo quyết định 9.3 #13).
6. `05_NEN_TANG/ui/KhoiDongUi.cs`: KHÔNG cần (đã mở UI bằng phản chiếu); chỉ sửa nếu muốn đổi sang delegate.
7. Để sau (quyết định 10): op MCP `thuy_luc` (`06_VE_TU_DONG_AI/cad/Spec.cs` + `01_TRI_THUC_VE/TU_VUNG.md`).
8. Sổ sách: `07_CAD/README.md`, `19/README.md`, `19/00_QUAN_LY_DU_AN/TIEN_DO.md`, `LICH_SU.md`; skill `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/` liệt kê file mới.
9. Lõi TS (`04_BACKEND/shared/src/thuy_luc.ts`) KHÔNG sửa đợt này; các lỗi L2–L6, chọn số đầu Ω cố định, bể 60 phút / ngoài nhà 2 h, cộng P_van chỉ sửa ở C# (cờ `SuaR4`)
   ⇒ báo người dùng để sửa đồng bộ web + SKILL-PCCC-NEW nếu muốn.
10. `09_SCRIPTS/kiem_lien_ket.py` phep8_9: loại thêm `/04_KIEM_THU_TINH/` (như `/04_KIEM_THU/`) ⇒ hết cảnh báo `THU_TT_DUNG`.

### 9.3 Điểm cần hỏi người dùng (đang chạy theo mặc định ghi trong ngoặc)
1. Loại ống mặc định (thép dẫn khí và nước như web — LỆCH quyết định 1 "ống thép hàn điện" của phiên chính, chọn để khớp web; DN không có ở loại này tự lấy hàng hàn điện + cảnh báo) và hàng Bảng B.2 mặc định cho ống thép hàn điện DN100 / 125 / 150 (114×2,8 / 140×3,2 / 159×3,2) — đúng ống hay dùng?
2. Cục bộ (20 % dọc đường theo B.3.13, đã gồm bộ điều khiển, không cộng P_van; chế độ Chi tiết B.3.12 nhập P_CB2) — C07 tách HCB2: giữ?
3. Tổn thất cuộn vòi (cộng toàn bộ L·q²·K_p như quy tắc cũ; tùy chọn chỉ phần vượt chiều dài trong H.7 theo H.2.7 CT1) — chốt cách nào?
4. Ca mẫu `A_1 = 0,001108` nghi gõ thiếu một số 0 (Bảng B.1 DN50 = 0,01108): sửa file mẫu / vi_du?
5. Đổi MPa ↔ m (Z = H/100 và PB_m = 100·PB ở chế độ bản vẽ; lõi web 101,972 ⇒ lệch ≈ 2 %): thống nhất một quy ước?
6. `chonSoDau` của lõi TS dùng Ω cố định 12/9 (trái quy tắc 05/11), bể 60 phút + ngoài nhà 2 h, cảnh báo cộng P_van và lỗi L2–L6: bản C# đã sửa (Sửa R4 mặc định Có, Ω theo Stt/n hoặc a_n·a_d) — sửa đồng bộ web + SKILL-PCCC-NEW?
7. Ω_max 12 / 9 m² không có trong TCVN 7336:2021 (chỉ tập huấn C07): giữ làm CẢNH BÁO?
8. Họng: lấy cả số tia ở MỘT tủ bất lợi (thiên an toàn, khác H.2.11 CT2 "≤ 2 tia mỗi tủ" — có cảnh báo K16) hay chia 2 tủ kề nhau? (Cao van: đã có nguyên văn H.2.12 1,20 m — bỏ câu hỏi.) Mặc định lăng 13 mm, tia ≥ 12 m theo thói quen [KBT:42]: giữ?
9. K đầu phun khi block không ghi K (5,6 gpm/psi^0,5 + cảnh báo); K thuộc tính không đơn vị (< 2 ⇒ TCVN, < 30 ⇒ gpm, ≥ 30 ⇒ l/(min·bar^0,5)).
10. Sơ đồ (trục đo xiên góc cân 45°, hệ số 0,5, tỉ lệ in 1:100, chữ 2,5 mm) hay isometric 30°?
11. Hướng nhiều tầng đã chốt 11(a); chỉ xác nhận chi tiết ký hiệu: gốc tầng = cùng một giao trục; ống đứng = đường tròn + tên trên layer `PCCC_TT_ONGDUNG` ở mỗi mặt bằng; Z thật mặc định so với sàn.
12. Nước ngoài nhà chung bơm (cộng vào Q bơm, không tính cột áp tuyến ngoài; thời gian 3 h theo H.1.3.3).
13. Số phận `07_CAD/20_Tinh_PCCC` (giữ song song / gỡ khỏi build / 19_ thay thế) và trang palette "Tính PCCC".
14. Mạng vòng: vòng đơn tính theo B.2.12 (½ Q mỗi nửa, cung + nút n [KBT:22]); cấu hình khác (hàng nối hai nhánh vòng như Hình B.1 C, lưới, mỗi tầng một vòng + 2 ống đứng) GIẢI MẠNG với phân lưu thật (cùng công thức PL B, không chia ½ theo quy ước; `TL_PP_VONG` ép giải mạng cả vòng đơn) — chấp nhận, hay muốn ép quy ước ½ Q (thiên an toàn hơn) cho cả khối nhiều vòng?
15. Nhóm 5–7 phòng cao trên 10 m: đã tự tăng theo CT3 Bảng 2 (10 % mỗi 2 m); phần lẻ 2 m đang làm tròn LÊN (12,5 m ⇒ ×1,2) — đúng ý?
16. Bơm nhiều phương án (Lưu phương án, lấy max Q, max PB) thay cho "nhóm theo tầng" tự động: đủ dùng?
17. Q bơm = max(Q_CT + QVT, Q_yc + số tia·2,5) + Q tăng thêm H.2.3 + Q ngoài: đúng cách cộng Q ngoài (cộng vào cả hai nhánh, khác lõi web chỉ cộng nhánh tối thiểu)?

**NGƯỜI DÙNG CHỐT 18/12 tối (THẮNG mặc định trong ngoặc ở trên; nguyên ý trả lời + cách làm):**
- Giữ mặc định: #1 "đúng" (loại ống + hàng B.2), #2 giữ cục bộ 20 %, #3 giữ cách tính vòi, #7 giữ Ω_max mức CẢNH BÁO, #8 "trước mắt giữ" (một tủ bất lợi),
  #11 xác nhận ký hiệu nhiều tầng, #15 làm tròn LÊN đúng, #16 bơm nhiều phương án đủ.
- #4 "Sửa": `A_1 = 0,001108` ⇒ `0,01108` (Bảng B.1 DN50) ở mọi file mẫu / vi_du + đáp số ca thử theo.
- #5 "Đổi sang m ở mục tính toán kết quả cuối cùng" + hỏi thêm: hệ số **1 MPa = 100 m**. Tính bên trong bằng MPa; bước kết quả cuối (PB, cột áp bơm) in thêm m
  với hệ số 100. Áp cho cả chế độ tính nhanh (`LoiTs.M_MPA` đang 101,972 như web) ⇒ lệch web ≈ 2 % ở số m (chấp nhận, xem #6).
- #6 "không": KHÔNG sửa đồng bộ lõi web `thuy_luc.ts` / SKILL-PCCC-NEW.
- #9: K lấy theo block (thuộc tính) HOẶC ghi chú trên bản vẽ; không có thì mặc định K 5,6 (+ cảnh báo). Khung tính toán có KHU SỬA K (sửa K từng đầu / nhóm đầu).
  ⇒ ĐÃ LÀM (C3, 19/12): `10_THUY_LUC/cad/KGhiChu.cs` (thuần) — thứ tự nguồn: sửa tay > XData `k` > thuộc tính (tag K… hoặc giá trị là nhãn K) > nhãn chữ sát đầu ≤ 1 m
  (đo từ mép hình bao chữ — D2; mỗi nhãn một đầu gần nhất) > tên block > ghi chú chung có sprinkler / SPK / đầu phun (một giá trị; nhiều giá trị ⇒ cảnh báo) > `TL_K` + K11; số nguyên trần < 8 không
  là K. Thẻ "Đầu phun (K)" (nhóm block / từng đầu, giữ khi quét lại cùng bản vẽ), lệnh mới `PCCC_TT_GHIK` ghi XData `k`. Nút ? `TL_SUA_K` + quy ước bản vẽ mục K.
- #10 hỏi thêm: "giữ xiên, cho chọn góc" ⇒ trục đo xiên một trục nghiêng; góc + hệ số chọn được = tham số `TL_SD_GOC` (0–90°), `TL_SD_HE_SO` ĐÃ CÓ (thẻ Tham số).
- #12 "Đúng" (chung bơm, cộng Q bơm, 3 h) NHƯNG chữa cháy ngoài nhà chỉ bắt buộc cho MỘT VÀI hạng mục: theo QCVN 10:2025/BCA ⇒ chỉ cộng Q ngoài khi công trình thuộc diện
  (tra nguyên văn QCVN 10:2025/BCA, nút ? ghi diện + căn cứ). #17: như #12 — cách cộng Q ngoài làm theo QCVN 10:2025/BCA (tra nguyên văn trước khi đổi).
  ⇒ ĐÃ LÀM (C2, 18/12 khuya): nguyên văn có sẵn ở `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-nuoc-chua-chay.md` (2.3.1 diện = Phụ lục C; 2.3.2 miễn 400 m; Bảng C.1)
  và `qcvn10-2025-phu-luc-h.md` (H.1.3.3 3 h + ngoại lệ 2 h / 1 h; H.1.5.3 bể bảo đảm ĐỒNG THỜI trụ ngoài nhà + hệ thống khác). Tham số mới `TL_NGOAI_DIEN` /
  `TS_NGOAI_DIEN` (Có / Không, mặc định Không): Không ⇒ Q ngoài = 0 + CẢNH BÁO "KHÔNG cộng"; Có mà Q = 0 ⇒ CẢNH BÁO (2.3.2); Có, Q ≤ 20 l/s, t > 1 h ⇒ CẢNH BÁO H.1.3.3.
  #17 giữ `max(...) + Q_ng` (cộng cả hai nhánh) theo H.1.5.3; tính nhanh tắt Sửa R4 giữ cách web. Nút ? `[C81]`–`[C85]`.
- #13 "Bỏ khỏi build": `07_CAD/20_Tinh_PCCC` không vào plugin; `19_` thay thế (trang "Tính PCCC" mở `PCCC_TINHTOAN`).
- #14 "Mạch vòng là chia 1/2": quy ước B.2.12 (½ Q mỗi nửa) cho MỌI cấu hình vòng, kể cả khối nhiều vòng (thay giải mạng phân lưu thật làm mặc định).
  ⇒ THIẾT KẾ C4 (19/12): mục 4.3b (cung Steiner + đoạn tương đương a_tđ = max(A_1, A_2)/4 ⇒ mạng thành cây; hai nửa = hai đường rời nút ít sức cản nhất).

---

## 10. Nhật ký phản biện 07/12

### 10.1 Tự soát của kiến trúc sư (bản 1, khi hai phản biện đầu lỗi 503) — GIỮ, S1 và S6 cập nhật
| # | Phát hiện (tự soát) | Mức | Xử lý |
|---|---|---|---|
| S1 | (Bản 1 kết luận: UI.dll không có `[assembly: CommandClass]` nên bỏ attribute của `LenhTinhToanUi`.) **KẾT LUẬN ĐÓ SAI** — pb-cad C1, pb-day-du C1 đúng; tự kiểm lại 08/12 bằng grep worktree: UI.dll ĐÃ có `15_THU_VIEN_BLOCK/ui/BangBlock.cs:16` (`LenhUi`) và `11_BAN_QUYEN/ui/BanQuyenUi.cs:9` (`LenhBanQuyen`); Cad.dll có `05_NEN_TANG/cad/Lenh.cs:22` (`Lenh`) + `KienTruc.cs:18`, `Dim.cs:15`, `DayBc.cs:22` | CHẶN | ĐÃ SỬA NGƯỢC: `CuaSoTinhToan.cs` BẮT BUỘC `[assembly: CommandClass(typeof(TKPCCC.TinhToan.LenhTinhToanUi))]` (mục 2, 3.3); lệnh CAD của 19_ nằm trong `partial class Lenh` nên được quét nhờ Lenh.cs:22; thử tay 7.6 gõ `PCCC_TINHTOAN` |
| S2 | W5 không lấy được thư mục kết quả (`TT_ThuMucKetQua` là thành viên riêng của `Lenh`) | NÊN SỬA | ĐÃ SỬA: `PhienThuyLuc.ThuMucKq`; mặc định `%TEMP%` dồn về MỘT chỗ `ThuyetMinhHtml.Ghi` (pb-cad N9) |
| S3 | Sửa DN trên `Mang.Doan` bị mất khi dựng lại | NÊN SỬA | ĐÃ SỬA: `PhienThuyLuc.SuaDn(khoa, dn)`; khoá đoạn sinh ra `dung:`, `hong:` (pb-cad N8) |
| S4 | Thẻ "Ống theo DN" thiếu ở luồng 1.2; W5 thiếu phụ thuộc | NÊN SỬA | ĐÃ SỬA (1.2 bước 3, 3.8, mục 8) |
| S5 | W4/W5 viết song song W1–W3 được không | NÊN SỬA | ĐÃ SỬA: mục 8 "Tùy chọn chạy sớm" (nháp ở `%TEMP%`); bước 0 thêm `KieuTs.cs`, `Thu10_CaMau.cs` (pb-day-du C4) |
| S6 | Chủ sở hữu file (soát lại 08/12 bằng script đếm bảng mục 2): 45 dòng — W1 16, W2 8, W3 10, W4 5 dòng (7 file), W5 3, W6 3; cột "File sở hữu" mục 8 khớp từng tên; mỗi file đúng MỘT chủ; `HangB2` chỉ khai ở `MangOng.cs`, `Ts*` chỉ ở `KieuTs.cs`; README của 19_ không ai sửa trong worktree (pb-cad N12) | Kiểm | Không cần sửa thêm |
| S7 | Ca vàng: 15 ca TS (T1–T11, C1–C4) + T-PHU, T-R4 (i–vi) cho W2; G1–G18 (+ G1b, G1c, G7b, G9b–G9f, G11b, G17b) cho W3, trong đó G1/G1b/G2/G3/G9f neo số lõi TS, G4–G6 neo TT1/TT2 tay của W6, G7 kiểm chéo GGA ≡ đặc tính đóng; A–H accoreconsole cho W4; 7.6 thử tay W5 | Kiểm | Đủ |

### 10.2 Ba phản biện 07/12 (`pb-tieu-chuan`, `pb-cad-csharp`, `pb-day-du`) — xử lý ở bản sửa 2 (07/12) và bản sửa 3 (08/12)
Tự kiểm trước khi sửa (08/12): grep `[assembly: CommandClass]` (S1); `09_SCRIPTS/kiem_lien_ket.py` phep2 regex dòng 89–90 bắt token sau ký tự không phải chữ/số/`_` và
kết thúc bằng chữ/số, phep8_9 dòng 201 chỉ loại `/04_KIEM_THU/`; `GiaoDien.GuiLenh(lenh, choLenh, sau)` (GiaoDien.cs:377) gửi qua `SendStringToExecute` ⇒ lệnh từ
hộp thoại không khoá; nguyên văn B.2.12 [7336:741–743], mô tả Hình B.1 [7336:565] ("các hàng I, II, III cắt cả hai nhánh vòng" — mô tả của người chép, không phải
nguyên văn), [KBT:22, 24, 57]; `SKILL.md tkpccc-thuy-luc:28` "Đừng dùng cách cũ (n nhập, Ω = 12/9 cố định)". Mọi CHẶN đều được xác nhận đúng; không bác bỏ mục nào.

| Mục | Kết luận kiểm | Xử lý (chỗ sửa) |
|---|---|---|
| **tc C1** vòng nối nhiều điểm ⇒ Loi | ĐÚNG (bản 1 :801–804) | ĐÃ SỬA: B212 cung cụt + hai nửa ½ Q, n thử 2 đầu cung (4.3 bước 5–8); họng trên vòng so max trên nửa chứa j, nửa đó Q/2 + QVT (4.7.1); ca G9c, G9d. Bản 3 thêm: hàng nối CẢ HAI nhánh (Hình B.1 C theo mô tả) không còn Loi ⇒ GIAI_MANG (G9e) |
| **tc C2** μ ≥ 2 ⇒ Loi trước khi xét vòng mang nước | ĐÚNG | ĐÃ SỬA: Tarjan khối–khớp, bỏ khối không trên đường nguồn → H ∪ {c*} (4.3 bước 3); khối nhiều vòng (mỗi tầng một vòng + 2 ống đứng) ⇒ GIAI_MANG phân lưu thật thay cho hai đường ½ Q của bản 2 (hỏi 9.3 #14); G9b |
| **tc C3 · cad C2 · dd C3** hàm mở lồng chia đôi hàm mũ (3 phản biện cùng báo) | ĐÚNG (≈ 50^(số cấp)) | ĐÃ SỬA (bản 3, thay cả bảng (P, Q) của bản 2): một bộ giải đa thức GGA Todini–Pilati cho mọi dạng (4.4), LDLᵀ thưa bậc nhỏ nhất (cây O(N)), tìm áp nguồn theo q1 bằng chia đôi ≤ 200 vòng khởi động ấm; đặc tính đóng chỉ để kiểm chéo + trình bày B.2.10/B.2.11; `GiaiMang` không ném lỗi; ca G7, G7b, G17b |
| **tc C4** K6/K10/K8 kiểm ở chỗ áp thấp | ĐÚNG | ĐÃ SỬA: cận trên P_max mọi tủ / mọi đầu quét được (4.8), K6b, K10 liệt kê tủ, K17 (H.2.6 câu cuối), `TL_VI_TRI_BDK` cho K8; H.2.6 áp thủy tĩnh ghi "không làm" (1.1); G12, G14 |
| **tc C5 · dd N5** chonSoDau C# giữ Ω 12/9 | ĐÚNG (SKILL:28) | ĐÃ SỬA: SuaR4 = true ⇒ Ω = Stt/n, hoặc a_n·a_d, hoặc Ω_max + cảnh báo "cách cũ"; SuaR4 = false giữ TS cho C1–C4 (4.11); T-R4 (v), (vi) |
| **cad C1 · dd C1** thiếu CommandClass ⇒ "Unknown command" | ĐÚNG (S1 sai) | ĐÃ SỬA: xem S1 |
| **cad C3 · dd C2** `HangB2` khai hai file (CS0101) | ĐÚNG | ĐÃ SỬA: chỉ ở `MangOng.cs` (W3); dòng `Bang7336.cs` mục 2 ghi "chỉ dùng"; 3.0 ghi chủ duy nhất; S6 soát lại toàn bảng |
| **dd C4** bước 0 chưa đủ cho sóng 1 song song | ĐÚNG | ĐÃ SỬA: `KieuTs.cs` (mọi `Ts*`), `LoiTs.cs` khung `throw`, `Thu10_CaMau.cs` dùng chung, lớp phụ lồng trong `Thu*`; test W3 dựng `DauVaoMang` trực tiếp; W6 bước 0 có `h7`, `k_dau_phun`, `kp_voi`, `h27`, `h212_cao_van` (cad G8) |
| **dd C5** tầng / nguồn / vùng chỉ nhập ở dòng lệnh | ĐÚNG | ĐÃ SỬA (bản 2 + 3): thẻ Tầng trong hộp thoại có Thêm / Xoá tầng, nút "Chọn trên bản vẽ…" gửi lệnh mới `PCCC_TT_TANG` (khung + gốc), mỗi dòng có ?; Quét từ hộp thoại đặt `TuHopThoai` ⇒ `PCCC_TT_THUYLUC` không hỏi; dòng Nguồn / Vùng có nút gửi `PCCC_TT_NGUON` / `PCCC_TT_VUNG`; `SuaTang` không quét lại; dòng lệnh 7 câu chỉ cho .scr (1.2, 3.7, 3.8); ca H (7.4). Giá: thêm 1 lệnh ⇒ 8 cảnh báo `kiem_lien_ket` (3.0, 7.7, 9.2) |
| tc N1 Stt bao lồi phình | ĐÚNG | ĐÃ SỬA: diện tích HỢP ô a_n × a_d (`DienTichO`); bao lồi chỉ để vẽ; G11b |
| tc N2 · dd N3 cao van 1,25 CNNV | ĐÚNG (H.2.12 [PLH:231] 1,20 ± 0,15) | ĐÃ SỬA: 1,20 MacDinh, JSON `h212_cao_van`, bỏ câu hỏi 9.3 #8 phần cao van |
| tc N3 lăng 16 mm, tia 6 m | ĐÚNG | ĐÃ SỬA: lăng 13 [KBT:42], tia = max(12, H.2.7 theo loại nhà, cao phòng) làm tròn lên dòng H.7; `TL_HONG_LOAI_NHA`; K15 (+ H.2.7 CT2 DN65 khi > 4 l/s) |
| tc N4 Kp cố định 0,012 | ĐÚNG | ĐÃ SỬA: `Bang7336.KpVoi(dn)` (TCVN 4513 6.19), JSON `kp_voi` |
| tc N5 Q bơm thiếu QBmin | ĐÚNG | ĐÃ SỬA: Qbom = max(Q_CT + QVT, Q_yc + QHmin) + QThem + QNgoai, ghi nhánh thắng (4.8); G13 |
| tc N6 về bơm chia đôi hai lần | ĐÚNG | ĐÃ SỬA: `SoTruc` (mặc định 1 ⇒ cả Q), cảnh báo khi đã có vòng (4.7.3) |
| tc N7 · dd N9 thiếu K khoảng cách đầu, H.2.15 | ĐÚNG | ĐÃ SỬA: K13 (≤ L_max, ≥ 1,5 m), K14 (DN nút rẽ họng ≥ 65) |
| tc N8 · dd N7 một nhóm cho cả bản vẽ | ĐÚNG | ĐÃ SỬA theo cách nhỏ của dd N7: Lưu phương án + bảng PHƯƠNG ÁN "bơm = max Q, max PB" (không tự nhóm theo tầng — hỏi 9.3 #16) |
| tc N9 PL A CT3, CT4 | ĐÚNG | ĐÃ SỬA: `TL_HE_SO_PLA`, ghi chú CT3 ở ô nhóm (4.10) |
| tc N10 · dd N6 tính nhanh giữ bể 60 phút, P_van | ĐÚNG | ĐÃ SỬA: SuaR4 = true ⇒ bể theo t Bảng 1 + ngoài nhà 3 h, không P_van (tùy chọn `TS_CONG_P_VAN`); dải ghi chú khác biệt hai chế độ (1.3) |
| tc N11 ô gõ A_1/A_2 | ĐÚNG | ĐÃ SỬA: `TS_HONG_DN1/DN2` + `TS_DO_NHAM` tra B.1; ca vàng nạp A thẳng |
| tc N12 Z bơm mặc định 0 | ĐÚNG | ĐÃ SỬA: mặc định = sàn thấp nhất đã quét + CẢNH BÁO qua `CanhBaoVao` |
| tc N13 H.2.15 | ĐÚNG | = K14 |
| tc N14 thiếu dòng H.5 CT2, H.2.2, H.2.3 | ĐÚNG | ĐÃ SỬA: JSON `h5_them`, `HangH56.QThem`, `TL_HONG_Q_THEM` |
| tc N15 đoán đơn vị K | ĐÚNG | ĐÃ SỬA: < 2 TCVN · 2–30 gpm · ≥ 30 lpm_bar; B-K `DocK("0,42", true)` = 4,2 |
| tc N16 · G12 tủ ảo tại nguồn, ca họng thắng | ĐÚNG | ĐÃ SỬA: QNguon = Q_CT + QVT, lệch có chủ ý so với TS ghi rõ (4.7.1); G1c, G9f |
| tc N17 nguồn mạch họng riêng | ĐÚNG | ĐÃ SỬA: dấu nhắc 6, `NguonHong`, `NutNguonHong` (4.2 bước 9) |
| tc N18 chênh đầu không theo hướng | ĐÚNG | ĐÃ SỬA: `ChenhDau` = độ lớn, dấu theo `Huong`; G6 |
| tc G1–G12 | ĐÚNG | ĐÃ SỬA hết: G1 (10_THUY_LUC.md mục 8 lập luận "x 10⁻⁶"), G2 (TL_P_CB đơn vị), G3 (ô "-" ⇒ Loi), G4 (`TL_CT5`), G5 (K16 + ghi quy ước), G6 (in hệ số 100 / 101,972, K mặc định ở nút ?), G7 (L ống đứng không ghi đè), G8 (DN ống đứng đoán tô cam), G9 (`TL_Z_THAT`), G10 (câu P_H), G11 (nhóm con theo hàng), G12 (G9f, G1c). G13 là ghi nhận khớp |
| cad N1 · dd G3 kiem_lien_ket thêm cảnh báo | ĐÚNG (dòng 89–90, 201) | ĐÃ SỬA: luật viết mã ở 3.0 (`StartsWith("SPR_DAU_")`, tên layer đủ dạng hằng); chấp nhận cảnh báo `THU_TT_DUNG` ⇒ tiêu chí ĐÚNG 8 (sau bản 3) |
| cad N2 test không tìm ra dữ liệu 19_ | ĐÚNG | ĐÃ SỬA: `thu_cad_tinh.ps1` đặt `TKPCCC_TT_DIR`; `bien_dich_thu.ps1` gom `HangDoi.cs` |
| cad N3 K-TIM mâu thuẫn nhớ tĩnh | ĐÚNG | ĐÃ SỬA: `ThuMucGoc(env, thuMucDll)` thuần + `XoaNho()`; exe thử ở `%TEMP%\tkpccc_tt_<guid>` |
| cad N4 file ghi đè ca A đổi K_T | ĐÚNG | ĐÃ SỬA: `ca/A.json` riêng đúng MAU; mẫu cú pháp tách riêng (7.5); XData `kt=` |
| cad N5 ca D gõ handle | ĐÚNG | ĐÃ SỬA: đoạn đích vẽ cuối, .scr chọn `L` |
| cad N6 ống cắt chữ thập, Arc | ĐÚNG | ĐÃ SỬA: `TL_NOI_GIAO` (mặc định Có), Arc/bulge một đoạn theo độ dài cung; G15 |
| cad N7 · tc G9 Z tuyệt đối / tương đối | ĐÚNG | ĐÃ SỬA: `TL_Z_THAT`, cảnh báo Z ≥ 0,5 cao tầng, `GetPoint3dAt` |
| cad N8 ống đứng thiếu DN không sửa được | ĐÚNG | ĐÃ SỬA: Khoa `dung:` / `hong:` cho `SuaDn` |
| cad N9 thiếu hàm lấy mục 9 | ĐÚNG | ĐÃ SỬA: `MdHtml.LayMuc`; `%TEMP%` một chỗ trong `ThuyetMinhHtml.Ghi` |
| cad N10 Giai sửa m / nhãn cũ | ĐÚNG | ĐÃ SỬA: hợp đồng 3.6 "không sửa m, xoá Nhan trước"; G18 |
| cad N11 NaN trong JSON | ĐÚNG | ĐÃ SỬA: `KqJson` tự ghép, NaN ⇒ null, ghi `KQ.json` |
| cad N12 W6 sửa README worktree | ĐÚNG (luật 19/CLAUDE.md) | ĐÃ SỬA: W6 ghi khối bản đồ vào `bao_cao`, phiên chính chép ở cây chính |
| cad N13 trục đo nhiều tầng chồng hình | ĐÚNG | ĐÃ SỬA: `TL_SD_TACH_TANG`, `MoHinhThuyLuc.Tao(.., dzTang)` (5.3) |
| cad G1–G10 | G1 ghi nhận | ĐÃ SỬA: G2 `TT_DamBaoLayerSoDo`, G3 MINSERT + block chứa đầu, G4 UCS, G5 từ khoá chỉ hoa chữ đầu (bản 3: `Caodo/Dn/K/Ongdung/Bo/Xoa`, `Tudong/Dagiac/Chon`), G6 Min/Max, G7 so theo dòng, G8 bước 0 W6, G9 `ve` đếm Table, G10 = S1 |
| dd N1 lưới chưa có ? | ĐÚNG | ĐÃ SỬA: `LuoiThamSo.CotHoi/NutHoi`, mã LƯỚI / mã CỘT (3.9) |
| dd N2 khung 3D không chọn được | ĐÚNG | ĐÃ SỬA: `TimGan`, `ChonNhan`, `ToSang` ↔ `LuoiKetQua.ChonDong` |
| dd N4 DN lớn / lẻ chặn tính | ĐÚNG | ĐÃ SỬA: `OngTheoDn` lấy loại kia + CẢNH BÁO; Loi chỉ khi không loại nào có |
| dd N8 nhóm 5–7 H > 10 m bị chặn | ĐÚNG (Bảng 2 CT3 [7336:203]) | ĐÃ SỬA: hệ số 1 + 0,1·⌈(H − 10)/2⌉, cảnh báo cách làm tròn (9.3 #15) |
| dd N10 thiếu miền giá trị | ĐÚNG | ĐÃ SỬA: `ThamSo.Min/Max/NgoaiMien`, `TT_HoiSo(min, max)`; K-MIEN, P-TL |
| dd G1–G9 | ĐÚNG | ĐÃ SỬA: G1 lỗi nhóm báo ở `ThamSoTl.DocVao`; G2 ghi lệch quyết định 1 (9.3 #1, GIỮ khí–nước để khớp web — lý do: ca vàng web); G4 khoá `pa=`; G5 `UngVienNguon`; G6 gỡ `DaDoi`; G7 rút gọn 9.3; G8, G9 ghi nhận / ghi rõ nguồn tại nút T |
| **Hướng phiên điều phối 08/12** (bộ giải toàn cục, kiểm ap max, hộp thoại, chonSoDau, bước 0) | — | Bản 3: GIAI_MANG GGA + kiểm chéo với đặc tính đóng; điều khoản theo dạng ghi trong thuyết minh (4.3 bước 4); áp max / min (4.8); hộp thoại tầng (dd C5); 4.11; bước 0 (dd C4) |
