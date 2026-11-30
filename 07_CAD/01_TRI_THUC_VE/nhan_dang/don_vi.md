# Nhận dạng đơn vị bản vẽ

Mã: `DemCua`, `DonViTheoCua`, `HeSoUnitless` trong `07_CAD/05_NEN_TANG/cad/DonVi.cs`; `KiemDonVi`, `HeSoMet`, `TenDonVi` trong `07_CAD/05_NEN_TANG/cad/Lenh.cs`.
Test: E-a … E-f và bản chép `nha pho.dwg` trong `07_CAD/04_KIEM_THU/chay_thu.ps1`.

## Vì sao phải đoán
- Người dùng 16/11 (ảnh "rải linh tinh"): bản vẽ vẽ theo mm mà để `INSUNITS` = 1 (inch): PCCC_RAI coi 1 m = 39 đơn vị, khe cửa không khép, lòng tường thành phòng.
- 30/11 (`07_CAD/04_KIEM_THU/file_cad_test/nha pho.dwg`, INSUNITS 1, vẽ mm): luật khổ cũ (đổi khi khổ theo INSUNITS > 2 km) bỏ sót vì nhà 70 m
  x 0,0254 = 1,8 km: "Enter mọi phòng" ra 69 vùng rác. Bản vẽ mm để inch chỉ bị luật khổ bắt khi rộng > 78,7 m: nhà phố, căn hộ, xưởng nhỏ đều lọt.

## Luật đoán đơn vị (30/11)
- Dấu hiệu = CỬA CÓ CÁNH: cung 80–100° (ARC hoặc cung polyline) có một đoạn thẳng (cánh) mọc ở tâm cung (lệch < 0,08 r), đầu kia chạm một đầu
  cung (< 0,15 r). Không phụ thuộc đơn vị. Cửa trong block nhân |tỉ lệ X| của block (block lồng tới 3 cấp).
- Bán kính cung = bề rộng cánh: hợp lý 0,55–1,3 m. Đếm số cửa hợp lý theo từng đơn vị m, dm, cm, mm, in, ft; khổ bản vẽ (phân vị 1–99 % các điểm,
  không dùng EXTMIN vì accoreconsole không cập nhật) theo đơn vị đó phải 2 m – 50 km.
- Có ≥ 3 cửa hợp lý ở đơn vị tốt nhất: `INSUNITS` đang đặt giữ nguyên nếu nó cũng có ≥ 50 % số cửa đó; không thì plugin ĐỔI `INSUNITS` và báo
  dòng `[TKPCCC] Chú ý: INSUNITS = .. không khớp hình (cua co canh mm:33, N ms) ... don_vi=mm don_vi_doi=1->4`.
- Dưới 3 cửa: giữ LUẬT KHỔ cũ (16/11): khổ EXTMIN–EXTMAX theo INSUNITS > 2 km mà theo mm ra 5 m – 2 km thì mm; < 2 m mà theo m ra 5 m – 2 km thì m.
- Unitless (`INSUNITS` 0): đoán theo cửa như trên (kết quả `don_vi` = "mm (doan)", "m (doan)"...), không đủ cửa thì luật khổ cũ (< 2 000 đơn vị là m,
  còn lại mm). Tính một lần mỗi bản vẽ.
- Mỗi bản vẽ chỉ xét một lần: người dùng gõ lại `INSUNITS` cũ sau khi plugin đổi thì tôn trọng, không đổi lại.
- Đã thử và BỎ (30/11): cặp nét tường (Vanhong ra cm sai, hatch / nét dày), chiều cao chữ (chữ mm dưới INSUNITS 6/1 làm hỏng test), cung 90° không
  lọc cánh (nội thất nhà phố có r 1–32 lần cửa).
- Bảng kiểm 30/11 trên các DWG thật (`12_KET_QUA/NHAN_VUNG_30_11/don_vi/bao_cao.md`, máy người dùng): nhà phố, PCCC_TANTUONGKHAN (INSUNITS 1, cửa mm) → mm;
  TESTVUNGBCHAY, test vùng báo cháy → mm (như cũ); 6 bản INSUNITS 4 → giữ mm; PCCC_Vanhong (0 cửa) → luật khổ. Thời gian 3–300 ms (38 000 đối tượng ~0,5 s).
- Lệnh gọi `KiemDonVi`: PCCC_SPEC / MCP, PCCC_RAI, PCCC_DAYBC, dầm. Lệnh khác chỉ dùng `HeSoMet` (không tự đổi INSUNITS).
