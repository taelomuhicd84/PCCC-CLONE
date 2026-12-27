# Nhận dạng trục

Mã: `GomTruc`, `KhungTruc` trong `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`. Vẽ trục: `07_CAD/01_TRI_THUC_VE/ve/truc_tuong_cua.md`.

## Plugin nhận trục thế nào
- Block ký hiệu trục: tên hoặc layer có `TRUC`, `AXIS`, `GRID`; hoặc vòng tròn có chữ ngắn bên trong (bóng trục). Tâm bóng = mốc trục.
- Nét trục: nét gạch (CENTER, DASHDOT) và layer có `TRUC`, `AXIS`, `GRID`, `CENTER` không bao giờ dùng làm tường.
- Khi dựng phòng bằng mọi nét liền (bản vẽ không có layer tường): nét thẳng ≥ 3 m trùng đường trục (lệch ≤ 5 mm) là trục vẽ nét liền, bị bỏ (`bo_net_truc=`).
- Khung trục = hộp các mốc trục ngoài cùng (`khung_truc x=.. y=..` ở dòng lệnh).
- Tên trục (30/11, nhà phố: bóng trục là block tên bất kỳ `MODUL-X` layer `A_NOTE`, tỉ lệ −0,5, vòng tròn r 257 / 300 mm + ATTRIBUTE `X` = "1".."8",
  "A".."C"; nổ block chỉ ra định nghĩa attribute rỗng): bóng có tên = vòng 0,2–1 m chứa đúng một chữ / ATTRIBUTE (giá trị thật trên block chèn) ≤ 3 ký tự;
  vòng đồng tâm lấy một. Cả lưới trục là MỘT block, bóng trục là block con (chung cư, 27/12): nổ block ngoài làm mất ATTRIBUTE của block con,
  nên đọc trong định nghĩa block ngoài rồi đặt theo phép biến của nó (`NhanTrucLong`; chỉ lồng tới đâu máy nổ tới đó). Dùng để GHÉP TẦNG (`DoiTangKhung`, `cua_thang_khu.md` mục quét nhiều tầng); chưa đổi khung trục / `bo_ngoai_truc`.

## Luật người dùng (17/11, file KOCHAM: trục vẽ polyline nét liền layer 0 trong block)
- Đường trục KHÔNG BAO GIỜ là biên vùng.
- Tự nhận vùng (Enter mọi phòng, `vung_tu_dong`) chỉ lấy phòng nằm TRONG đường trục ngoài cùng (X-1..X-n, Y-1..Y-n).
  Phòng ngoài trục (mái che, phần tờ khác, khoảng giữa trục và ký hiệu trục) KHÔNG phân vùng khi người dùng chưa cho phép; bấm điểm trong phòng = cho phép.
  Plugin: `bo_ngoai_truc=`. Ngoại lệ L8 (20/11): phòng có chữ tên phòng ("VĂN PHÒNG", có chữ PHÒNG trừ phòng bơm) nằm ngoài trục vẫn giữ,
  nhưng cụm phòng nhỏ chứa nó phải cách cụm mặt bằng chính ≤ 10 m (review 21/11: hình chi tiết cách 20 m có "PHÒNG KỸ THUẬT" bị rải). Chữ "PHÒNG CHÁY CHỮA CHÁY" (khung tên) không phải tên phòng.

## PDF
Trục cũng là thước kiểm tỉ lệ khi nhập PDF: `07_CAD/01_TRI_THUC_VE/nhan_dang/pdf.md`.
