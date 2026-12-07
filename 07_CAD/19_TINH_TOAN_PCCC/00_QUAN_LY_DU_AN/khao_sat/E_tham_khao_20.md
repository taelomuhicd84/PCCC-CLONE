# E — Đánh giá mã tham khảo `07_CAD/20_Tinh_PCCC` (thủy lực + 3D)

Ngày: 2026-12-07. Phạm vi: chỉ đọc. Gốc đường dẫn: `07_CAD/20_Tinh_PCCC/` (viết tắt `20/`).
Dữ liệu đối chiếu: luật người dùng đã chốt `.claude/skills/tkpccc-thuy-luc/SKILL.md:21-29`, `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md`,
`01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md` (H.2.6–H.2.9, Bảng H.7), `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md`.

Kết luận nhanh: 20_ có nhiều ý hay về QUÉT bản vẽ (hiệu chuẩn cao độ mặt cắt, tâm hình học block, đọc cote ẩn, khung 3D GDI+), nhưng
**phần tính thủy lực KHÔNG dùng mạng ống quét được**: nhánh/ống chính đưa vào lõi tính là ống GIẢ sinh từ số đầu n (bước 3 bên dưới),
đầu chủ đạo chọn theo khoảng cách Manhattan + hằng số ma thuật, Stt bị ghi đè bằng Smin. Chỉ nên học thuật toán từng mảnh, viết lại lõi đồ thị.

---

## 1. Kiến trúc và luồng làm việc

### 1.1 Lớp và file (dòng = số dòng file)
| Lớp / file | Vai trò |
|---|---|
| `20/07_THUY_LUC_PCCC/cad/LenhThuyLuc20.cs` (83) | 4 lệnh `PCCC_TT20_THUYLUC / _FOAM / _PREACTION / _3D`; một hàm chung `ChayQuetThuyLuc20` (dòng 33–81) |
| `20/07_THUY_LUC_PCCC/cad/LoiThuyLuc20.cs` (1142) | Dữ liệu vào `DauVaoThuyLuc20` (75–145), `DauVaoHvt20` (43–73), `DoanOng20` (10–19); lõi tĩnh `LoiThuyLuc20` (147): bảng B.2 (149–186), `TraBang7336` (207–290), `TonThat7336` (293), Hazen-Williams (300), `VanToc` (310), `DnTheoBangB3` (317), `TinhCotApBatLoiUngVien` (333), `CapNhatVungChuDaoTheoNhom` (348–498), `TinhNhanh` (530), `TinhToan` (557–920), `DungMoHinh3DTuThamSo` (970–1142) |
| `20/05_NEN_TANG_TINH/cad/QuetBanVe20.cs` (4006, 231 KB) | `partial class Lenh`: quét mặt cắt `QuetMatCatChiTiet20` (374–1000), quét MB thủy lực `QuetDuLieuThuyLucTuIds` (1383–2945, MỘT hàm 1560 dòng), tách cụm MB (2948), chồng khớp 2 MB (3294), cote ống (3493), ống theo mái (3663), trục hạ trần (3780), khung vùng chủ đạo theo mái (3938) |
| `20/05_NEN_TANG_TINH/cad/VeKetQua20.cs` (510) | Vẽ sơ đồ 3D + bảng lên CAD (`VeSoDo3DCad20`) |
| `20/05_NEN_TANG_TINH/cad/LoiChung20.cs` (1432) | Đọc số VN, sổ bước tính `KetQuaTinh20.ThemBuoc/ThemKiemTra`, mô hình 3D (`MoHinh3D20`, `DoanOng3D20`, `ThietBi3D20`, `VungChuDao3D20`, `BienDangMai20`), xuất HTML/Excel, vẽ công thức kiểu equation |
| `20/05_NEN_TANG_TINH/ui/KhungVe3D20.cs` (731) | Khung 3D tương tác GDI+ (xoay/zoom/pan) |
| `20/05_NEN_TANG_TINH/ui/BangHuongDan20.cs` (151) | Cửa sổ nút `?` đọc `01_TRI_THUC_TINH/*.md` |
| `20/07_THUY_LUC_PCCC/ui/TrangThuyLuc20.cs` (980) | Trang nhập + kết quả + 3D + soát lỗi Excel |

### 1.2 Luồng
`PCCC_TT20_THUYLUC` → `ChonVung20` MB (pickfirst được, `QuetBanVe20.cs:85`) → `ChonVung20` MC (Enter = bỏ qua) →
`QuetDuLieuThuyLucTuIds` (`QuetBanVe20.cs:1383`): (a) `QuetMatCatChiTiet20` hiệu chuẩn Z, biên dạng mái; (b) lượt thu thô đệ quy block/Xref (1509–1806);
(c) đọc cote ẩn trên layer tắt; (d) sửa đơn vị; (e) tách cụm MB + chồng khớp; (f) BƯỚC A dựng ống trên mái theo 2 kiểu treo (2158); (g) BƯỚC B ống dưới trần
+ trục hạ trần (2359); (h) BƯỚC C gắn đầu phun vào ống (2464); (i) BƯỚC D trạm bơm/bể (2513); (j) BƯỚC E chọn ĐP1 + vùng chủ đạo (2665) →
gán vào `DauVaoThuyLuc20` (biến tĩnh `QuetThuyLucCuoi20`) → `MoBangTinh20(tab)` mở UI → người dùng bấm Tính → `LoiThuyLuc20.TinhToan` → sổ bước
→ 3D (ưu tiên mô hình quét, `LoiThuyLuc20.cs:906-908`) → `PCCC_TT20_3D` vẽ `VeSoDo3DCad20` lên CAD (`LenhThuyLuc20.cs:41-49, 66-74`).
Trạng thái giữa lệnh và UI truyền qua biến tĩnh `Lenh.QuetThuyLucCuoi20 / KetQuaTinhCuoi20 / MoBangTinh20` (`QuetBanVe20.cs:54-58`).

---

## 2. Thuật toán đáng học lại (mô tả đủ để viết lại, không chép mã)
Ký hiệu `Q:` = `20/05_NEN_TANG_TINH/cad/QuetBanVe20.cs`, `L:` = `20/07_THUY_LUC_PCCC/cad/LoiThuyLuc20.cs`.

### 2.1 Duyệt đối tượng
- Duyệt đệ quy block lồng (sâu ≤ 7) + Xref đã nạp, mang ma trận gộp `mat * br.BlockTransform`, layer hiệu lực (layer "0" lấy layer cha),
  cờ `trongXref` (Q:191-226). Thiết bị/ống trong Xref bị bỏ, trục lưới trong Xref vẫn lấy (Q:1663-1685). **Học**: cờ Xref + layer hiệu lực.
- `Table` đọc từng hàng ghép chữ (Q:1530-1549); `Ole2Frame` chỉ đặt cờ "có OLE không đọc được" (Q:1526) để hỏi người dùng nhóm nguy cơ. **Học**.
- Chữ trên layer TẮT/ĐÓNG BĂNG không vào selection: quét thêm ModelSpace, chỉ lấy DBText/MText trên layer tắt trong hộp bao ống ±5 m (Q:1808-1850). **Học** (cote ẩn).

### 2.2 Nhận block đầu phun
- Theo mã alias (`MaThietBi` → `SPR_DAU*`) hoặc tên block chứa `SPR|SPINKLER|DAU_PHUN` (Q:1614). Hướng: tên/mã chứa `DOWN|XUONG|PENDENT` → xuống,
  `UP|LEN` → lên, `SIDE|NGANG` → ngang; không có thì mặc định theo mặt bằng (trên mái `huongMacDinhMai`, dưới trần xuống) (Q:1644-1646, 2495).
- **Tâm hình học block** thay điểm chèn: trung bình tâm các `Circle` trong BTR, không có thì tâm hộp bao nét (bỏ chữ/attdef), cache theo BTR, rồi
  `TransformBy(matCha * BlockTransform)` (Q:141-189). **Học**.
- K đọc từ attribute `K_GPM|HE_SO_K|K_FACTOR` của block đầu tiên gặp (Q:1649): học, nhưng phải đọc cho từng đầu.
- Khử trùng đầu ≤ 0,28 m sau bắt dính (Q:2486-2492). Lọc đầu lẻ: cách mọi ống > 8 m VÀ mọi đầu khác > 15 m (Q:1888-1910).

### 2.3 Ống và DN
- Chỉ nhận ống theo LAYER: DN đọc `DN\s*(\d{2,3})` hoặc `[DØΦ](15..300)` trong tên layer (Q:1062-1078); layer có `ONG|PIPE|SPK|SPRINKLER` mà không có DN
  thì gán **DN32 im lặng** (Q:246-250). KHÔNG đọc chữ "DN50" ghi cạnh ống trên mặt bằng (chỉ đọc cho trục đứng/mặt cắt: Q:400, 1653, 3261).
- Lấy Line, Polyline (mỗi cạnh 1 đoạn, bỏ cung bulge), Polyline3d; bỏ đoạn < 0,2 m (Q:1747-1804).
- Cao độ ống "ẩn": hậu tố layer `_Z|_BOP|_COP|_COT|_EL<số>` (Q:72, 1738-1747); Z của Line/3DPOLY (ống dốc Start Z → End Z); `Elevation` LWPOLYLINE
  (Q:1768-1806); chữ `BOP:+3.50`, `BOP:3.5->9.5` (Q:70-71) gán cho chuỗi ống thẳng hàng rồi nội suy (`GanCoteOngTrenMatBang20`, Q:3493). **Học** cả 4 cách, gom một hàm.

### 2.4 "Đồ thị" mạng ống — 20_ KHÔNG có
- Không dựng nút–cạnh, không tách chữ T, không duyệt đường đi (không có `Dijkstra|Queue<|adj`). Chỉ có:
  (a) bắt đầu phun vào ống gần nhất bằng chiếu vuông góc: ưu tiên ống DN ≤ 65; giữa đoạn ≤ 0,45 m thì dời đầu về tim ống, Z nội suy theo t;
  sát mút ≤ 0,25 m; 0,45–1,65 m thì TỰ SINH đoạn DN25 (`GanDauPhunVaoOng3D`, Q:1324-1381) — học chiếu + nội suy Z, bỏ việc tự sinh ống;
  (b) kiểm "bậc" 2 mút một đoạn (khoảng cách tới đoạn khác ≤ 0,28 m) để nhận nhánh cụt (Q:2183-2213).
- ⇒ 19_ viết mới: băm lưới, gộp nút theo dung sai, tách đoạn tại hình chiếu của mút đoạn khác (chữ T), cạnh mang DN/L/Z, đầu phun là nút lá, Dijkstra từ điểm cấp.

### 2.5 Cao độ từ mặt cắt / mặt đứng (`QuetMatCatChiTiet20`, Q:374-1000)
- Mốc cốt: chữ khớp `RX_COT_CAO` (tiền tố tùy chọn `COS|FL|EL|BOP|TRẦN...` + dấu `+ - ±` + số thập phân), `±` = 0, số > 200 coi là mm (Q:405-418);
  block tên chứa `CAO DO|COTE|LEVEL` lấy điểm chèn block làm y (Q:451-462).
- **Hiệu chuẩn Z(y) = Z0 + s·y kiểu Theil–Sen**: s = trung vị độ dốc mọi cặp mốc chênh ≥ 1,5 m; Z0 = trung vị; loại mốc lệch > 0,75 m; ước lại trên inlier
  (Q:516-566). Một mốc: s = hệ số đơn vị. Không có mốc: dùng kích thước đứng 2–60 m (Q:599-605). **Học** (bền với chữ lạc).
- Từ s suy đơn vị bản vẽ khi INSUNITS sai (0,001/0,01/0,1/1 trong ±15 %) (Q:1388-1399); không có mặt cắt thì đoán qua khoảng cách đầu 20–250 (Q:1853-1884). Học, nhưng phải BÁO người dùng.
- Biên dạng mái: nét không thuộc layer kích thước/trục/chữ/nét đứt (Q:346-357) → (u, z); hàn khe đỉnh chữ A ≤ 4,5 m bằng giao 2 đường dốc; khép bậc giật cấp
  ≤ 1,4 m; rút gọn Douglas–Peucker (`ToiGianBienDangDP`, Q:1029) (Q:641-830). Khớp tên trục MB ↔ MC để ánh xạ toạ độ MB sang u của MC (Q:1965-2035). Học ý, viết gọn.
- `ChenhCaoZM` = cốt max − cốt sàn (Q:580) rồi = Z_ĐP1 − cốt min (Q:2703): cao độ ĐP1 so với SÀN, không phải so với TRỤC BƠM (xem 4.6).

### 2.6 Nhiều mặt bằng (trên trần / dưới trần / tổng thể)
- Tách cụm: union–find trên hộp bao phần tử, lưới băm ô 20 m (`Dictionary<long, List<int>>`), gộp cụm nhỏ trong 38 m (Q:2948-3065).
- Đọc tên mặt bằng ("MẶT BẰNG ... TRÊN/DƯỚI TRẦN/TỔNG THỂ/TỦ VÁCH TƯỜNG") và cos dưới trần ghi trên MB (Q:3215-3256).
- **Chồng khớp 2 MB theo tên trục chung**: dx = trung vị (x trục dọc MB chính − x trục dọc MB phụ), dy tương tự trục ngang, cần ≥ 2 trục mỗi phương;
  hụt thì khớp mốc thiết bị (GVATS, công tắc dòng chảy) (`TimDoLechChongKhop2MatBang`, Q:3294-3398). **Học** (MB nhiều tầng, MB ↔ MC).

### 2.7 Chọn đầu chủ đạo + vùng tính (chỉ học cách TRÌNH BÀY)
- ĐP1 = argmax [Z + j_chính·L_chính + j_nhánh·L_nhánh], L = khoảng cách Manhattan tới điểm đấu nối, L_nhánh = min(18, min(dx, dy)), Q tham chiếu 16/32 l/s,
  j_nhánh = 0,22 m/m cố định (L:333-346, Q:2672-2696). Học: thuyết minh so 3 ứng viên "bất lợi nhất / cao nhất / xa nhất" (Q:2706-2711, L:631-641).
- Vùng chủ đạo: chữ nhật diện tích S_min, cạnh √(1,15·S), TÂM tại ĐP1, trượt vào biên; thiếu đầu thì lấy n đầu gần ĐP1 nhất theo Euclid (L:403-444). Lỗi: mục 3.2.

### 2.8 Mô hình 3D chung (`20/05_NEN_TANG_TINH/cad/LoiChung20.cs:59-340`)
- `DoanOng3D20` (A, B, Dn, Q, v, cờ: trục đứng, hạ trần, xuống HVT, cấp bể, vùng chủ đạo, chế độ treo ống chính 0/1/2), `ThietBi3D20` (Loai SPR/HVT/VAN/BOM,
  P, ZNoiOng, HuongPhun, chiều dài ống đứng), `VungChuDao3D20` (đa giác 3D), `Tang3D20`, `BeNuoc3D20`, `Truc3D20`. Một mô hình dùng cho khung 3D, PNG trong HTML
  và vẽ CAD. **Học** (điểm tốt nhất của 20_).
- Đầu phun đặt ở `ZNoiOng ± ống đứng` (0,48 m trên mái, 0,38 m dưới trần, Q:2496-2510). Hai kiểu treo ống chính sinh 2 bộ đoạn, chọn bộ hiệu lực khi vẽ.

### 2.9 Vẽ 3D lên CAD (`20/05_NEN_TANG_TINH/cad/VeKetQua20.cs:183-466`)
- Chỉ `Line` 3D + `Circle` + `MText`; 2 layer `PCCC_TT20_3D` (ACI 1), `PCCC_TT20_VUNG_CD` (ACI 2); màu RGB gán cứng từng đối tượng (đỏ ống, tím trần thạch cao,
  xanh lá HVT, vàng vùng chủ đạo, cam khi v > 10 m/s) (210-217, 299-306); nét dày theo DN (308).
- Ký hiệu đầu phun "5 nét": chân 36 % + tam giác + thanh tấm định hướng, lật theo UP/DOWN (357-380). Nhãn "DNxx \P Q= v=" giữa đoạn, khử chồng nhãn trong 4,5 m
  (310-327). **Học** ký hiệu + khử chồng nhãn; phần khác xem 3.4.

### 2.10 Khung xem 3D tương tác (`20/05_NEN_TANG_TINH/ui/KhungVe3D20.cs`)
- Chiếu trực giao quanh tâm hộp bao: `rx = dx·cosY − dy·sinY; ry = dx·sinY + dy·cosY; sy = ry·sinP + dz·cosP` (327-347); tự căn khung theo hộp bao HÌNH CHIẾU ở góc
  hiện tại (~84 %); kéo trái xoay (0,6°/px yaw, 0,5°/px pitch, kẹp −89..89,5°), kéo phải dịch, cuộn zoom (222-240); Panel DoubleBuffered (156-160); thuật toán họa sĩ
  sắp đoạn theo độ sâu trung bình (497-503). Cùng hàm vẽ ra PNG cho HTML (`VePngMoHinh3D`, 266). **Học** nguyên ý.

### 2.11 Sổ bước tính + HTML
- `KetQuaTinh20.ThemBuoc(hạng mục, công thức, ký hiệu, thay số, kết quả, đơn vị, căn cứ, ĐẠT/CẢNH BÁO/KHÔNG ĐẠT)` + `ThemKiemTra(...)`, kết luận chung tự hạ cấp
  (LoiChung20.cs:19-47, 423-474). **Học** (khớp lưu ý 2 của người dùng).
- Xuất HTML nhúng PNG base64 (LoiChung20.cs:1175), Excel SpreadsheetML (1246); công thức kiểu equation qua bộ phân tích LaTeX mini → HTML (`RenderMathHtml`, 646-910).
  Học ý xuất HTML; bộ LaTeX thì không (3.5).

---

## 3. Điều KHÔNG nên học

### 3.1 Xử lý cứng cho một bản vẽ (xưởng Tiêu Liên Thành)
- Tên block/layer riêng: bảng chú giải `ZZZ`, `321312`, `CCZZZ` (Q:228-233); HVT `B1`, `TUVT` (Q:1617-1619); layer `PC - CHUA CHAY`, `ONG PCCC`, `PCCC` bị LOẠI khỏi ống (Q:244-246);
  block `DSFSDGGDHGRH` (chú thích Q:2486); toạ độ thật trong chú thích (Q:2209). Bảng lọc chữ "ONG" loại cả `VONG`, `DONG`, `HONG` (Q:240-243) → layer "ONG VONG" không có DN sẽ mất.
- Hằng số ma thuật theo mét, không theo dung sai người dùng: 0,28 / 0,45 / 1,65 m bắt dính; 4,5 m khe đỉnh mái; 1,4 m bậc mái; 0,85 m nới biên; 18 m nhánh; 20 m / 38 m cụm;
  22 m bán kính lưới trục; 2,4–36 m hộp bể/phòng bơm; +1,25 m họng; cos dưới trần mặc định 3,5 m (Q:2084-2114). Nhận `UP` trong tên block (khớp nhầm `GROUP`, `SUPPORT`).
- Hàm `QuetDuLieuThuyLucTuIds` dài 1560 dòng, gộp quét + hình học mái + dựng 3D + chọn ĐP1 + trạm bơm (Q:1383-2945); khối mã chết lặp lại (Q:1585-1603 nằm trong nhánh
  BlockReference nên `e as Circle`/`e is Line` luôn sai). Không thể bảo trì → không chép cấu trúc.
- Nhận "nhánh cụt DN65–150 không có đầu phun" là "HỌNG TIẾP NƯỚC VÁCH TƯỜNG +1,25 m" (Q:2183-2213, 2849-2895): trộn khái niệm họng tiếp nước (cho xe chữa cháy) với họng vách tường.

### 3.2 Lỗi logic thủy lực (nặng)
1. **Lõi tính không dùng mạng ống quét**: `CapNhatVungChuDaoTheoNhom` XOÁ `NhanhTrai/OngChinh` rồi sinh ống giả: số đầu/nhánh = clamp(round(√(n/2)), 2, 4),
   bước 3,0/2,8 m, DN theo Bảng B.3 theo số đầu cộng dồn (L:486-497). Ống về bơm = MỘT đoạn `Vong-Bom` DN max, L = Manhattan + Z + khoảng cách bơm (Q:2735-2737).
   ⇒ kết quả P_B, Q không phản ánh bản vẽ. Khi không có ống quét còn tự vẽ ống DN32 nối các đầu vùng chủ đạo (Q:2750-2766).
2. **Stt bị ghi đè bằng S_min** (`dv.DienTichThucTeM2 = sTc`, L:372, 460) — trái luật người dùng chốt "Smin ≠ Stt, Stt lấy từ bản vẽ" (`tkpccc-thuy-luc/SKILL.md:27`).
   n tối thiểu = max(4, ⌈S/Ω_max⌉) với "4" không có căn cứ (L:434).
3. **Vùng tính đặt TÂM tại ĐP1** (L:403-411) — trái C07/luật đã duyệt: vùng bắt đầu từ ĐP1 đi về phía nguồn, nhánh xa lấy đủ, hàng cuối lấy đầu GẦN NÚT ống chính
   (`kiem-bang-tinh-thuy-luc-7336.md` mục "VÙNG TÍNH", bước 6). Thiếu đầu thì lấy theo khoảng cách Euclid tới ĐP1 chứ không theo đường ống.
4. **ĐP1 theo Manhattan + hằng số** (mục 2.7), không theo đường ống, bỏ qua mạch vòng; luật đã chốt: mạch vòng = đầu cuối nhánh tại điểm cách điểm cấp ≈ chu vi/2,
   mạch cụt = nhánh xa nhất theo đường ống, ưu tiên đầu cao nhất (bước 5b).
5. **Z sai mốc**: Z = Z_ĐP1 − cốt SÀN thấp nhất (Q:2703), không trừ cao độ trục bơm; UI để mặc định Z = 12 m, H phòng = 6 m (L:126, 132) nếu không quét — trái
   lưu ý "thiếu thì để trống". Lưới nhập ống: ô trống thành DN32, L = 3 m; HVT trống thành 2,6 l/s, 0,21 MPa (`TrangThuyLuc20.cs:653-668`).
6. **Mạch vòng chia đôi cả đoạn ống về bơm** (`caQ = !LaMangVong || d.MangCaLuuLuong`, L:755) mà đoạn `Vong-Bom` sinh tự động có `ca = false` ⇒ ống góp + trục đứng
   + ống đẩy cũng chỉ mang Q/2 — trái luật "ống góp sát bơm mang cả lưu lượng".
7. **So áp họng với sprinkler sai chỗ**: `pDenBom = max(pDenBom, pVt)` sau đoạn cấp ĐẦU TIÊN bất kể họng nối ở đâu, và P_VT không có cao độ họng (L:765, 782);
   luật đã chốt (lỗi hay gặp 6): P_VT = áp lăng + vòi + ống nhánh + Z, so tại NÚT RẼ họng.
8. Hàng II, III… đều tính `Q = √(B_pI·P_nút)` (L:696), coi mọi hàng giống hàng I; không có hàng cuối thiếu đầu (C07: B_p riêng). Một hàng ở mỗi nút ống chính.
9. Kiểm "áp tại họng ≤ 0,4 MPa" bằng P_B tại BƠM (L:847-848): sai đại lượng; QCVN 10 H.2.6 dùng áp thủy tĩnh tại họng thấp nhất (0,45 / 0,6 MPa).
10. Thời gian họng khi mạch RIÊNG = 1 h (L:867): sai H.2.9 — công trình CÓ chữa cháy tự động thì thời gian họng = thời gian sprinkler, bất kể chung hay riêng ống
    (`qcvn10-2025-phu-luc-h.md:222`). Nhóm 1 (30 min) bị gấp đôi thể tích họng.
11. Q_bơm cộng luôn Q ngoài nhà (L:824) dù cột áp không tính tuyến ngoài nhà; chỉ đúng khi cùng bơm — phải là tùy chọn có ghi rõ.
12. Bước "Thông số thiết kế" luôn ĐẠT (L:600); kiểm Bảng 2 ghi căn cứ "Chú thích 5 Bảng 1" cho mọi bảng (L:598).
13. Dữ liệu trùng: Bảng 1/2/3, B.2 viết cứng trong `L:149-290`, file `03_DU_LIEU_TINH/bang_7336_thuy_luc.json` KHÔNG được mã nào đọc (grep `bang_7336` trong *.cs = 0)
    — trái luật "một số liệu một chỗ". Bảng B.2 thêm DN200–300 với KT GIỐNG NHAU cho cả 2 loại ống (L:163-165, 183-185): CHƯA CÓ NGUYÊN VĂN để kiểm.
    `LayOng` tự lấy DN lớn hơn kế tiếp khi thiếu (vd DN90 ống hàn điện → DN100), không báo (L:188-199).
    Bảng 2 nhóm 5 bọt cột 5,5 m: i = 0,32 nhưng Q = 37,5 (dãy i 0,04→0,16 rồi nhảy 0,32) (L:223) — nghi vấn, cần đối chiếu nguyên văn.

### 3.3 Đọc số
- `DocSoVn("1.200")` trả **1,2** (nhánh xử lý để trống, `LoiChung20.cs:497-503`), trái luật `docSoVN` ("1.200" = 1200). Lý do có thể là để đọc cote "+3.500";
  19_ cần HAI hàm riêng: số người dùng nhập (docSoVN chuẩn repo) và số cote trong bản vẽ.
- `RX_COT_CAO` có tiền tố TÙY CHỌN (Q:60) ⇒ mọi chữ dạng "-1,5", "+12.40" đều thành mốc cốt (vd ghi chú độ dốc, toạ độ).

### 3.4 Vẽ lên CAD
- Vẽ tại `Point3d.Origin` theo toạ độ thật của mặt bằng (`LenhThuyLuc20.cs:46, 71`) ⇒ sơ đồ 3D CHỒNG LÊN mặt bằng; không xoá bản vẽ lần trước (chạy lại là nhân đôi);
  hàng nghìn `Line` rời, màu RGB gán cứng (không ByLayer), không block ký hiệu, không group ⇒ khó sửa, khó tắt theo loại. Sơ đồ không gian chuẩn nên vẽ ở chỗ
  trống, phép chiếu trục đo 2D (người dùng in được) hoặc 3D có layer theo loại.

### 3.5 Quy ước
- Tri thức nút `?` viết LaTeX `$$ ... \tag{} \unit{}` (65 dòng có `$` trong `01_TRI_THUC_TINH/02_THUY_LUC_SPRINKLER_VACH_TUONG.md`), dịch bằng parser tự viết
  (`LoiChung20.cs:646-910`, 977-1006) — repo dùng chữ thường + Unicode. Không có trích NGUYÊN VĂN điều khoản (chỉ diễn giải), nhiều căn cứ ghi theo trí nhớ
  ("Tập huấn C07 tr.37", "B.3.2", "5.5.12", "QCVN 10 H.1.5.6", "nồng độ bọt ≤ 10 % không cộng 20 % theo B.3.13" L:791-793) → phải ghi "CHƯA CÓ NGUYÊN VĂN" nếu không trích được.
- `TinhCotApBatLoiUngVien` (L:333) đổi MPa → m bằng 101,972 nhưng Z → MPa bằng /100 (L:820-823): hai hệ số trộn nhau (sai lệch 2 %).
- `DocCatalogue20.cs:3, 172-176` gọi Gemini Vision qua `GEMINI_API_KEY` — trái tinh thần "không dùng API key" của repo; nếu cần OCR dùng Gemini CLI theo skill `tkpccc-phoi-hop-model`.
- C# 5: không phát hiện vi phạm (`$"`, `?.`, `nameof`, `out var` không có). Kiểm thử thủy lực chỉ kiểm cấu trúc (Pcb = 20 % ΣΔP, H140 = 1,4·H) không có ca số chuẩn
  đối chiếu lõi `04_BACKEND/shared/src/thuy_luc.ts` (`04_KIEM_THU_TINH/ThuTinhPccc.cs:61-97`). `thu_cad_20.ps1` dựa vào bản vẽ thử tự sinh (hợp lệ, không dùng hồ sơ khách).

### 3.6 Hiệu năng
- Bắt dính đầu phun O(N_đầu × N_ống) (Q:1324-1381), lọc đầu lẻ O(N_đầu × N_ống) (Q:1888), đo bước đầu O(120 × N) — 1 066 đầu × vài nghìn đoạn còn chịu được,
  nhưng toà nhà nhiều tầng sẽ chậm: dùng lưới băm. Khung 3D tính lại hộp bao và sắp xếp toàn bộ mỗi lần Paint; vẽ CAD tạo 5 Line/đầu phun.

---

## 4. Kiểm công thức thủy lực 20_ từng bước
| # | Đại lượng | Mã 20_ | Đánh giá |
|---|---|---|---|
| 4.1 | Đổi K | `K' = (K_gpm·3,785412/60)/√0,006894757` = 0,7598·K_gpm (L:201-205); q = K'·√P | ĐÚNG (khớp `kiem-bang-tinh-thuy-luc-7336.md:5`). |
| 4.2 | q1, P1 | q1 = Ω·i_min, Ω = Stt/n, q1 ghi đè được; P1 = (q1/K')² (L:581-585) | Công thức ĐÚNG theo luật 05/11; nhưng Stt đã bị thay bằng S_min và n do hộp quanh ĐP1 sinh ra (3.2.2–3) ⇒ số SAI khi đi từ quét. Kiểm 0,05 ≤ P1 ≤ 1,0 MPa: đúng ý C07 (5 m.c.n) + 5.1.4. |
| 4.3 | Q_yc | Q_min·Stt/S_min khi Stt < S_min (L:568-570); so Q_SP ≥ Q_yc (L:714) | ĐÚNG luật (Qsp so Qmintt). Áp Chú thích 5 cho cả Bảng 2: nghi vấn (CHƯA CÓ NGUYÊN VĂN Bảng 2). |
| 4.4 | Dọc đường | ΔP = Q²·L/(100·K_T) MPa (L:293-298) | ĐÚNG B.2.5/B.3.11. K_T bảng thép khí-nước DN15–150 khớp `04_BACKEND/shared/src/thuy_luc.ts:27-30`; DN200–300 chưa kiểm. |
| 4.5 | Nhánh | q_i = K'√P_i; Q cộng dồn; P += ΔP (L:530-555) | ĐÚNG B.2.8. Bất đối xứng: P_A = max, nhánh thấp nhân √(P_A/P) (L:648-659) ĐÚNG B.2.11.3. Đối xứng Q = 2·Q_trái ĐÚNG. |
| 4.6 | Hàng II.. | P_b = P_a + ΔP_ab; Q_II = √(B_pI·P_b) (L:688-697) | ĐÚNG B.2.10.11–12 (dùng P_b). Nhưng áp cho MỌI hàng như hàng I: SAI khi hàng khác cấu hình/hàng cuối thiếu đầu. |
| 4.7 | Cục bộ | 0,20·ΣΔP_dọc (L:786-801), chi tiết B.3.12 tùy chọn | ĐÚNG B.3.13 (không nhân P1). ΣΔP chỉ gồm tuyến đã tính (nhánh + ống chính + về bơm) — đúng nếu ống thật. Nhánh bọt bỏ 20 %: nghi vấn, CHƯA CÓ NGUYÊN VĂN. |
| 4.8 | Z | Z/100 MPa (L:820) | Quy đổi Z = H/100 đúng như B.3.9 người dùng nêu; nhưng H_B = P_B·101,972 (L:823) trộn hệ số. GIÁ TRỊ Z sai mốc (so sàn, không so trục bơm; 3.2.5). |
| 4.9 | P_B | P_B = P_nút + P_CB + Z − P_H (L:822-823); P_nút đã gồm P1 + ΣΔP | Dạng ĐÚNG B.3.9 (P_ĐP + ΣΔP + ΣP_CB + Z − P_H). Thiếu P_CB2 cụm van khi dùng 20 % (C07: HCB2 theo catalogue, luật bước 9 ghi "CẦN XÁC NHẬN") — 20_ coi 20 % "đã gồm bộ điều khiển" (L:798): nghi vấn. P_H mặc định 0,5 m (L:133). |
| 4.10 | Vận tốc | v = 4Q/(1000πd²) (L:310-315), ≤ 10 m/s, hút ≤ 2,8 m/s | ĐÚNG B.1.9. |
| 4.11 | HVT | Q_VT = n_tia·q_H7; h_vòi = K_p·q²·L_vượt/100; P_VT = P_H7 + h_vòi + ΔP_nhánh (L:733-746) | Lưu lượng ĐÚNG luật 01/11 (H.7 cho ống/bơm/bể, H.5/H.6 chỉ kiểm tối thiểu). h_vòi = K_p·q²·l (m) /100 → MPa ĐÚNG TCVN 4513 6.19; chỉ cộng phần vượt chiều dài đã có trong H.7 ĐÚNG H.2.7 CT1. THIẾU Z họng; ΔP nhánh dùng q 1 tia; so áp sai nút (3.2.7). |
| 4.12 | Bơm | 150 %Q → ≥ 65 %H; H(0) ≤ 140 %H; N = Q·H/(102η)·k (L:851-863) | ĐÚNG C07 (luật lỗi hay gặp 8). k = 1,15, η = 0,72 mặc định là thực hành, cần ghi rõ. |
| 4.13 | Bể | W = 3,6·(Q_SP·t_SP + Q_VT·t_VT + Q_NN·t_NN); > 1 000 m³ chia 2 bể (L:865-885) | Dạng ĐÚNG; Q_SP lấy max(Q_tính, Q_yc). t_VT khi riêng = 1 h: SAI H.2.9 (3.2.10). |
| 4.14 | Hazen-Williams | 6,05·10⁵·Q_lpm^1,85/(C^1,85·d^4,87) bar/m ×L×0,1 (L:300-308) | ĐÚNG dạng SI NFPA 13, chỉ tham khảo, không vào P_B — giữ nhãn "đối chiếu". |
| 4.15 | Bảng 1/3 | `TraBang7336` (L:207-290) | Số Bảng 1 nhóm 2 khớp test; Bảng 3 chỉ số dải ⌈(H−10)/2⌉−1 đúng biên 12/14/16/18. CHƯA đối chiếu nguyên văn toàn bảng (repo chưa có bản chép Bảng 1–3 trong `01_TRI_THUC`; toàn văn ở `runner/cache/van_ban/TCVN 7336_2021.pdf.txt` theo `kiem-bang-tinh-thuy-luc-7336.md:2`). |

Tóm lại: các CÔNG THỨC đơn lẻ đúng (đã sửa đủ lỗi F106, L199, N208 của Excel), nhưng DỮ LIỆU ĐẦU VÀO cho công thức (nhánh, ống chính, Stt, n, Z, ống về bơm, nút họng)
đều do heuristic sinh ra ⇒ P_B và Q của 20_ không dùng được làm kết quả thiết kế.

---

## 5. Đề xuất cho 19_TINH_TOAN_PCCC (hạng mục thủy lực + sơ đồ không gian)

### 5.1 Tách file / lớp (mỗi file một việc, lõi thuần không `using Autodesk`)
| File đề xuất (trong `10_THUY_LUC/` hoặc khung chung `05_NEN_TANG_TINH/`) | Nội dung | Nguồn ý |
|---|---|---|
| `05_NEN_TANG_TINH/cad/DuyetDoiTuong.cs` | duyệt đệ quy block/Xref, layer hiệu lực, cờ Xref, chữ layer tắt | 2.1 (viết lại) |
| `05_NEN_TANG_TINH/cad/CaoDoMatCat.cs` | mốc cốt, hiệu chuẩn Theil–Sen, khớp trục MB↔MC, chồng khớp 2 MB | 2.5, 2.6 (viết lại gọn, hằng số thành tham số) |
| `05_NEN_TANG_TINH/cad/MoHinh3D.cs` (lõi thuần) | Diem3D, DoanOng3D, ThietBi3D, VungTinh, Tang | 2.8 (giữ ý, bỏ cờ thừa) |
| `05_NEN_TANG_TINH/cad/SoBuocTinh.cs` (lõi thuần) | ThemBuoc/ThemKiemTra + căn cứ NGUYÊN VĂN (mã điều khoản → trích từ `01_TRI_THUC`) | 2.11 |
| `05_NEN_TANG_TINH/ui/KhungXem3D.cs` | chiếu trực giao, xoay/zoom/pan, họa sĩ, xuất PNG | 2.10 |
| `10_THUY_LUC/cad/QuetMangOng.cs` | nhận đầu phun (tâm hình học, hướng, K từng đầu), ống (layer + CHỮ DN gần ống), cao độ ống 4 cách | 2.2, 2.3 |
| `10_THUY_LUC/cad/DoThiOng.cs` (lõi thuần) | **MỚI**: gộp nút, tách T, gắn đầu phun làm nút lá, nhận vòng/cụt, Dijkstra từ điểm cấp, ĐP1 theo đường ống + Z | thay 2.4, 2.7 |
| `10_THUY_LUC/cad/VungTinh.cs` (lõi thuần) | **MỚI**: vùng từ ĐP1 về nguồn theo C07 (nhánh xa đủ, hàng cuối gần nút), Stt từ bản vẽ | thay L:348-498 |
| `10_THUY_LUC/cad/LoiThuyLuc.cs` (lõi thuần) | giải theo cây đồ thị (mỗi nút: P, Q, B_p riêng), 20 %, P_B, HVT tại nút rẽ, bơm, bể; bảng đọc từ `03_DU_LIEU` JSON (một nguồn) | công thức 4.x (giữ phần ĐÚNG) |
| `10_THUY_LUC/cad/VeSoDoKhongGian.cs` | vẽ sơ đồ ở điểm người dùng chọn, layer theo loại, block ký hiệu đầu phun, nhãn DN/Q/v/P nút, xoá bản cũ theo layer/group | 2.9 (viết lại) |
| `10_THUY_LUC/ui/TrangThuyLuc.cs` | ô trống tô cam khi thiếu, nhãn [Bản vẽ], nút `?` | — |

### 5.2 Viết lại / bỏ
- **Viết lại**: đồ thị ống + ĐP1 + vùng tính (cốt lõi, 20_ không có); bộ giải cho từng hàng có B_p riêng; so họng tại nút rẽ có Z; Z so với trục bơm (người dùng nhập/quét cao độ bơm).
- **Giữ ý (viết lại gọn)**: tâm hình học block, hiệu chuẩn cốt Theil–Sen, cote ẩn 4 cách, chồng khớp theo trục, mô hình 3D chung, khung xem 3D, sổ bước, ký hiệu đầu phun 5 nét.
- **Bỏ**: sinh ống giả theo n; ĐP1 Manhattan; hộp vùng quanh ĐP1; tự sinh đoạn DN25/DN32; mặc định DN32/L = 3 m/Z = 12 m; biên dạng mái giật cấp + 2 kiểu treo ống chính
  cho đợt đầu (để sau, khi có cao độ ống trên mặt cắt); trạm bơm/bể từ khung chữ nhật tổng thể; Gemini API; bộ LaTeX; Foam/Pre-Action (hạng mục khác).
- **Kiểm thử 19_**: ca số chuẩn so với `04_BACKEND/shared/src/thuy_luc.ts` (cùng đầu vào → cùng P_B, Q, sai ≤ 0,1 %); ca đồ thị nhỏ (mạch cụt, vòng, bất đối xứng, hàng cuối thiếu đầu).
