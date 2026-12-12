# Kế hoạch: plugin nhận gian phòng theo KHỐI CỨNG (tường, cột, ô mở)

## Bối cảnh
- 12/12 người dùng gửi `07_CAD/04_KIEM_THU/file_cad_test/TESTVUNGGIANPHONG.dwg` (phòng KARAOKE V18 + WC chép từ bản Hoàng Yến, 2 bản:
  có cửa D1 / ô trống) và giải thích: phòng có lối vào (cửa, ô trống, cửa cuốn, cửa kéo); tường dày 100–200 hatch ANSI; cột hatch SOLID,
  có khi lồi khỏi tường. Vùng đúng (PCCC_VUNG người dùng vẽ) = 5,1 × 4,05 = 20,66 m² mỗi bản: kẻ thẳng qua cửa, ô trống, cột lồi; WC không vùng.
- Máy sai: nut18 ra V18 = 21,58 m² (5,2 × 4,15). Máy dựng phòng từ NÉT; nét mặt trong tường hở đầu ở má D1 nên dải tường trên (và tường phải)
  thông vào phòng. Vòng hatch tường ở đó KÍN (đã đọc trong dump Hoàng Yến). Nét tường nằm layer `YQ_DIM` (plugin bỏ vì chữ DIM), cửa nằm layer `tuong`.
- Gốc chung: plugin (`NhanVung.cs` ~4300 dòng) và nut18 (20+ cờ theo từng bản vẽ) lấy MỌI nét làm ứng viên tường rồi gỡ dần, nên bản vẽ lạ vỡ kiểu mới.
  Người dùng chọn hướng "nhận khối cứng trước" (cách kỹ sư đọc bản vẽ); vẫn là cách điểm nút 07/12, chỉ đổi: nút lấy từ góc khối cứng.
- Đích: file mẫu ra đúng 2 × 20,66 m²; các bản đã train không tệ hơn; bớt cờ theo bản vẽ.

## Luật người dùng chốt 12/12 (ghi vào `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md`, mục mới "GIAN PHÒNG = KHỐI CỨNG", THẮNG luật cũ)
1. Khối cứng bao phòng: tường = dải dày (hatch ANSI thường gặp); cột = khối nhỏ hatch SOLID (có thể lồi); vách, kính, lan can (luật cũ).
   Cánh / cung cửa, thẻ, kích thước, chữ, nội thất, ngưỡng, nét lạ trong ô cửa KHÔNG bao phòng, chỉ là bằng chứng có cửa.
2. Ô mở (cửa đi, ô trống, cửa cuốn, cửa kéo, cửa sổ) đóng bằng đoạn thẳng nối 2 má, theo mặt tường phía phòng.
3. Hai đầu tường thẳng hàng đối nhau: khép hết, mọi độ rộng ("trước mắt là khép hết đi").
4. Đầu tường nhìn sang mặt tường vuông góc (cửa sát góc, đầu vách ra hành lang, mảng tường trống 1 bên > 6 m): luôn khép theo phương tường,
   tách 2 vùng ("luôn khép, tách ra làm 2 vùng trong và ngoài, cứ có tường là vậy"; hình D "giống như C").
5. Dải bề dày tường nằm trong ô mở: hai bên là MỘT gian phòng ⇒ nhập dải vào 1 trong 2 vùng; "1 bên là hành lang và 1 bên gian phòng thì chia như
   hình C" (dải không thuộc vùng nào, như D1, Dw của file mẫu).
6. Giữ: cột lồi kẻ thẳng theo mặt tường (28/11); cột giữa phòng bỏ qua; WC không vùng; phòng kín không lối vào không vùng (05/12).
Mặc định em đặt (đã báo người dùng): tường dày 80–350 mm; tường không hatch hoặc hatch kiểu khác vẫn là tường nếu đúng hình dải (2 nét song song);
vách BTCT tô SOLID dạng dải dài là tường; khép dài > 6 m ghi cảnh báo `khep_dai` để soát; dải ô mở "cùng gian" nhập vào vùng LỚN hơn; hai bên khác
tên phòng hoặc có cánh cửa thì coi là khác gian (chia như C); mảnh < 2,5 m² không tên sinh ra do khép (tiền phòng) nhập phòng kề (luật 10/12).

## Cách làm: module mới `07_CAD/07_KIEN_TRUC/cad/KhoiCung.cs` (partial class Lenh), chạy song song cách cũ
1. Nhận khối cứng (đa giác), không dựa tên layer (YQ_DIM vẫn đọc; nét có gạch, layer tắt vẫn bỏ):
   - Tường có hatch: `VongHatch` (NhanVung.cs:1090) + thử dải như `VongDaiTuong` (NetHinh.cs:80), ngưỡng 0,08–0,35 m; bỏ vòng textbox (`VongChu`).
   - Tường không hatch: cặp nét song song cách 80–350 mm (`SongSong`, NetHinh.cs:113), chồng ≥ 0,3 m, nối vào mạng tường, không có nét thứ ba
     ở giữa (đó là cửa sổ / kính).
   - Cột: vòng SOLID / polyline kín 150–1200 mm gần chữ nhật, tròn, chữ I (`OCot`, `GhiCotUng`); khối SOLID dài > 3 lần rộng là vách BTCT.
   - Kính, lan can: `Kinh`, `LanCanHinh` (NetHinh.cs). Bỏ block chú thích (`KhoiChuThich`), chữ, kích thước, nội thất, cửa.
2. Má cửa và cầu khép: má = cạnh nắp của dải (cạnh 40–400 mm, từ bước 4 nhận cả đầu vách 50 mm; hai cạnh kề song song cùng chiều; gọt khấc khung cửa ≤ 60 mm trước). Từ mỗi má quét
   theo phương dải tới khối cứng gần nhất; gặp má thẳng hàng hoặc mặt khối vuông góc ⇒ cầu = hình chữ nhật dày bằng dải (không giới hạn rộng).
   Ghi bằng chứng của cầu: cánh / cung cửa (`CungCua` NhanVung.cs:534, cánh `LA`), thẻ cửa.
3. Lòng phòng: cạnh khối cứng + cầu ⇒ dựng mặt bằng `CacMat` (NhanVung.cs:2580), TẮT các bước khép khe cũ của nó ⇒ bỏ mặt nằm trong khối / cầu
   và mặt ngoài cùng.
4. Làm gọn + dải ô mở: `LamGon`, `BoCotLoi` (cột lồi kẻ thẳng), `GopMatNho` (mảnh nhỏ); cầu không có bằng chứng cửa nối 2 mặt "cùng gian" (không mặt
   nào là hành lang theo luật hành lang hiện có, không 2 tên khác nhau, không mặt ngoài nhà) ⇒ hợp dải vào mặt lớn hơn bằng `BoolVung` (NhanVung.cs:1630).
5. Nối lệnh: `vung_tu_dong` thêm `"cach":"khoi"` (`OpVungTuDong` NhanVung.cs:4254); `rai_phong` / `PCCC_RAI` "Enter mọi phòng" thêm lựa chọn khối
   cứng (`MatChon`, `Rai.cs`); phân loại WC, thang, ô X giữ nguyên. Mặc định vẫn cách cũ tới khi người dùng duyệt, nên ca cũ trong `chay_thu.ps1` không đổi.

## File
- Mới: `07_CAD/07_KIEN_TRUC/cad/KhoiCung.cs`; bản chép kế hoạch này vào `07_CAD/00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md`.
- Sửa: `07_KIEN_TRUC/cad/NhanVung.cs` (gọi khối cứng theo cờ), `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`, `04_KIEM_THU/chay_thu.ps1` (ca mới),
  `01_TRI_THUC_VE/nhan_dang/phong_vung.md` + `tuong_cot.md` + `vung_diem_nut.md` (trỏ luật mới), `01_TRI_THUC_VE/TU_VUNG.md` (`cach`),
  `07_CAD/README.md` (1 dòng file mới), `00_QUAN_LY_DU_AN/TIEN_DO.md` + `LICH_SU.md` của CAD.
- Cây làm việc đang có S1 dở (`NetHinh.cs` mới, +72 dòng `NhanVung.cs`, `chay_thu.ps1`, `Rai.cs`) và diff của phiên Tính PCCC (`Lenh.cs`, `ui/*`,
  `build.bat`, bundle, `20_Tinh_PCCC/`, `vscode-usage`): đo baseline `chay_thu` trước khi sửa; KhoiCung chỉ gọi hàm thuần của NetHinh; commit
  `NetHinh.cs` cùng mốc (ghi rõ trong commit); không commit file của phiên Tính PCCC; không stash / reset.

## Kiểm tra
1. File mẫu (bản sao trong thư mục kiểm thử, không sửa file người dùng): `vung_tu_dong` cach khoi, mỗi phòng karaoke một điểm ⇒ 2 vùng
   20,655 m² ± 0,01, 4 đỉnh, trùng PCCC_VUNG người dùng; `rai_phong chi_vung` bằng khối cứng ⇒ 2 vùng karaoke; ghi WC ra sao (chữ "WC" nằm layer `PCCC_VUNG_CHU`).
2. Ca tổng hợp trong `chay_thu.ps1` (vẽ bằng `tuong`, `cua`): A cửa sát góc (khép); B đầu vách ra hành lang 1,4 m (khép); C ô trống 8 m trong một phòng
   (khép, dải nhập vùng lớn); C' ô trống phòng – hành lang (dải bỏ); D mảng tường trống 1 bên 7 m (khép, dải nhập, có `khep_dai`).
3. Bản thật, so với nut18 và vùng mẫu: Hoàng Yến (V18 phải = 20,66), karaoke Hoàng Anh 1 (vùng tay `sửa vùng karaoke.dwg`), nhà phố, truonghoc,
   Hưng Hòa, Hoàng Anh 2, Karaoke SV, KS Hoàng Gia: số vùng, diện tích, chỗ khác; ảnh / DXF gửi người dùng.
4. `07_CAD\04_KIEM_THU\chay_thu.ps1`, `thu_mcp.ps1` TẤT CẢ ĐẠT (hoặc chỉ còn lỗi có sẵn của baseline); `npm test`, pytest theo `CLAUDE.md` gốc.

## Thứ tự (mỗi bước xong: ghi TIEN_DO + LICH_SU CAD, commit, push)
0. Ghi luật 12/12 vào `01_TRI_THUC_VE` + chép kế hoạch vào repo.
1. Baseline `chay_thu` trên cây hiện tại.
2. KhoiCung bước 1–3 + ca file mẫu ⇒ đạt 20,66 m².
3. Bước 4–5 + ca A–D.
4. Chạy bản thật, gửi ảnh / DXF; người dùng OK thì đổi mặc định sang khối cứng (mốc sau).
5. Review (`cad-review`) một lần cuối mốc.
Thực hiện: Opus 5.5 high (`07_CAD/CLAUDE.md`). Ngữ cảnh phiên ≥ 45 % thì chuyển sang phiên nhánh mới, brief trỏ `KE_HOACH_KHOI_CUNG.md` + TIEN_DO CAD.

## Dữ liệu file mẫu `TESTVUNGGIANPHONG.dwg` (đọc 12/12 bằng `cad_chay doc`, không sửa file người dùng; đơn vị bản vẽ ghi "in" nhưng số là mm)
- Bản TRÁI (có cửa D1), x 54255–61455; bản PHẢI (ô trống) giống hệt, dời +11797,8 theo x.
- Tường: LWPOLYLINE layer `YQ_DIM` (tên giống layer kích thước). Hatch tường ANSI layer `0.10-140`: 367 (tường trên; hộp lạ
  [56430,7 14312,3 61355,5 15128,4] — đọc vòng trước khi tin), 36A (tường trái + khối góc), 36B (tường WC), 36E (tường dưới + phải).
- Cột: polyline kín 3E5 layer `0` (58617,9–58765,2 × 10162,3–10368,7: 147 × 206, lồi vào phòng 106,4) + hatch SOLID 3EF layer `0-HATCH`.
- Cửa: block `A$Cf159a6b7` layer `tuong` — D1 handle 3CB tại (56372,5; 14412,3) quay 180, cánh 990; Dw handle 3CE tại (56255,5; 11231,4) quay 90, cánh 688.
  Thẻ cửa `doors&wins schedule$0$Door mark` layer `_Blocks`; thẻ tường `Tag 03` layer `A-Win-Tags`; cao độ `cao trinh` layer `chi tiet - ki hieu`
  (có tam giác SOLID nhỏ: không phải cột).
- Má D1: khối góc 3CD (56155,5–56417,5 × 14312,3–14412,3, kín) ↔ đầu tường trên x ≈ 57317 (nét 368 / 369 HỞ đầu, không nét bịt).
  Bản phải có thêm nét bịt LINE 469 ở x ≈ 69115.
- Má Dw: tường trái trên (36D mặt trong dừng y 11200,1; mặt ngoài 36C từ 11184,4) ↔ đoạn dưới 370 (mặt trong 10543,2, mặt ngoài 10577,7): đầu xiên, hở.
- Vùng đúng (PCCC_VUNG người dùng, handle 3D6 / 466): (56255,5; 10262,3)–(61355,5; 14312,3) và (68053,3; 10262,3)–(73153,3; 14312,3), 20,655 m² mỗi vùng.
  Điểm thử trong phòng (tránh chữ và block cao độ): (59000; 13300), (70800; 13300).
- Chữ "KARAOKE V18", "WC" nằm layer `PCCC_VUNG_CHU` (người dùng ghi, màu đỏ).
- Gốc Hoàng Yến = file mẫu dời (+1491525,4; +260298,1). nut18 ra V18 21,58 m² (`12_KET_QUA/THU_DIEM_NUT_07_12/hoangyen/t1.json`):
  ăn dải tường trên + phải; cầu D1 dựng theo mặt NGOÀI y 274710,44. Hatch tường gốc (trong block) là vòng kín, có khấc khung cửa 37,5 × 31,3 ở má.
