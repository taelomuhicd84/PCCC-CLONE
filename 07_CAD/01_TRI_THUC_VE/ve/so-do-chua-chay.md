# Sơ đồ chữa cháy (không gian + nguyên lý cụm bơm)

Bài này đo trên một hồ sơ; góc trục, màu, chỗ đặt chữ ở các hồ sơ khác: `../mau/hoc-chua-chay-nuoc.md` mục 4, 5.

Nguồn: tờ sơ đồ không gian và tờ nguyên lý bơm của một hồ sơ thẩm định nhà xưởng đã được duyệt (bộ CAD thật người dùng chỉ định làm mẫu ngày 24/12/2026).
Repo công khai: không ghi tên khách, tên công trình, khung tên, mây sửa đổi. Đường dẫn bộ hồ sơ mẫu nằm trong memory của Claude trên máy, không ghi ở đây.

## Vẽ bằng gì
| Việc | Lệnh người dùng | Thao tác spec (AI gọi) |
|---|---|---|
| Một bước: quét ống → đặt mái → tính → vẽ cả hai sơ đồ | `PCCC_TT_SDNL` | `so_do_chua_chay` |
| Chỉ đặt / sửa mái (đường nóc, kèo hay giật cấp) | `PCCC_TT_MAI` | `mai` |
| Vẽ lại từng sơ đồ sau khi sửa số trong cửa sổ Tính toán | `PCCC_TT_SODOKG`, `PCCC_TT_SODOBOM` | |
| Thay block, layer mẫu | `PCCC_MAUSODO` (nút Mẫu block, layer) | |

Khoá của spec: `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`. Mã: `07_CAD/19_TINH_TOAN_PCCC/10_THUY_LUC/cad/` — `SoDoKg.cs` (dàn hình không gian), `HinhBom.cs` (sơ đồ bơm, toạ độ từng phần tử theo mm bản in),
`MaiNha.cs` (cao độ theo mái), `MauSoDo.cs` (file mẫu người dùng sửa); hình ký hiệu: `07_CAD/19_TINH_TOAN_PCCC/05_NEN_TANG_TINH/cad/KyHieuSd.cs` + `07_CAD/19_TINH_TOAN_PCCC/03_DU_LIEU_TINH/ky_hieu_sodo.json`.

## Sơ đồ không gian: quy ước đo trên bản mẫu (c = cao chữ DN)
- Trục đo đều 30°/30°. Ống nóc chạy một hướng, nhánh chạy hướng kia, nghiêng thêm theo dốc mái.
- Ống DN ≥ 65 nét đậm ≈ 0,4c, nhánh ≈ 0,2c, màu đỏ. Chữ "DNxx" xanh lá, dọc theo ống, sát dưới ống, nhánh ghi lặp ở từng nhịp. Đầu phun, van màu đen, tủ xanh dương.
- Tủ: ống DN50 thả đứng từ ống chính, van giảm áp ở khoảng 2/3 đường thả, tủ ở đáy (rộng 4c, cao 5,3c).
- Van xả khí ở cuối ống nóc. Họng tiếp nước vẽ ở đầu ống có chữ chỉ trên mặt bằng (mỗi chữ một đầu ống), không có chữ thì ở đầu ống chính của mạng tủ; có van một chiều. Đường từ phòng bơm tới mạng ghi cỡ đã khai ở bảng Về bơm, chưa khai thì lấy cỡ ống sát nguồn. Họng tiếp nước trạm bơm và họng lấy nước nằm trên ống ra từ phòng bơm, cùng cỡ với sơ đồ nguyên lý cụm bơm.
- Phòng bơm khối nét liền, bể ngầm khối nét đứt liền kề. Mỗi trục từ phòng bơm lên mạng: van cổng OS&Y giám sát + công tắc dòng chảy; ống xả ghi "XẢ VỀ HỐ GA GẦN NHẤT".
- Góc trên trái: bảng ký hiệu hai cặp cột; tủ và đầu phun có cả ký hiệu mặt bằng lẫn ký hiệu sơ đồ. Bên phải bảng: khung thông số cụm bơm. Góc dưới trái: "CHI TIẾT C" (tủ + van giảm áp + ghi chú). Tiêu đề gạch chân dưới mạng.
- Bảng tính của plugin đặt bên phải hình, không thuộc bản mẫu.

## Nhà xưởng: hai cách đi ống theo mái
- **Theo kèo**: nhánh chạy song song mái, gãy ở nóc. Ống chính DN ≥ 65 chạy theo chiều dốc thì đi ngang ở cao độ thấp, nối lên ống cao hơn bằng đoạn đứng.
- **Giật cấp**: mỗi nhánh gồm các đoạn ngang, tới ranh cấp thì có đoạn đứng.
Cao độ lấy từ đường nóc trên layer không in `PCCC_TT_NOC` (hai đầu nóc, cao tim ống ở nóc và ở hiên). Ống người dùng gán cao độ riêng thì giữ cao độ đó.
Mọi cao độ ẩn trong dữ liệu đối tượng, không in ra; bật chữ cao độ để soát thì chữ nằm trên layer không in `PCCC_TT_CAODO`.

## Sơ đồ nguyên lý cụm bơm
Bơm điện EP-01, bơm bù áp JP-01, bơm diesel DP-01 trên ba tuyến song song; mỗi tuyến: rọ hút, đồng hồ, van OS&Y, Y lọc, khớp mềm, bơm, khớp mềm, van một chiều, đồng hồ, van OS&Y, ống góp.
Từ ống góp: đường xả về bể + van an toàn, cụm van báo động từng trục, tuyến họng riêng (nếu có) qua van cổng, bình tích áp có van khóa, nhánh đồng hồ và công tắc áp (mỗi bơm một cái, dây về tủ), van xả khí ở đỉnh, ống ra họng tiếp nước và họng lấy nước.
Kèm bể + mồi nước + cấp bể, tủ điều khiển, cáp, nguồn điện, nối đất, bảng ký hiệu góc trên phải (chỉ thứ có trên hình), bảng thông số bơm + thể tích bể + bảng phục hồi bể góc dưới trái, ghi chú bên phải bảng.

Số liệu nằm ở trường công khai của `SoLieuBom` (`HinhBom.cs`); hình khác của trạm bơm đọc từ đó, không tính lại.

| Việc | Luật | Căn cứ |
|---|---|---|
| Số bơm | Hệ có đầu phun: 3 (chính, dự phòng, bù áp). Chỉ có họng nước: 2, không bình tích áp. Sửa: `bu`, `TL_BOM_BU` | 3/12 sơ đồ mẫu vẽ 2 bơm |
| Bơm dự phòng | Diesel; khai động cơ điện thì EP-02, hai nguồn điện độc lập, bỏ bồn dầu | QCVN 10:2025/BCA H.3.1, H.3.2 |
| Chỗ bể | Thấp hơn bơm: rọ hút, đường mồi. Ngang hoặc cao hơn bơm: ống hút ra ngang thành bể, bỏ rọ và mồi | TCVN 4513:1988 7.13 |
| Cấp bể, van phao | Cỡ nhỏ nhất đủ thể tích bể trong 24, 36 hoặc 72 giờ theo hạng nhà, không dưới DN40. Sửa: `dn_cap_be`, `TL_DN_CAP_BE` | Giờ: H.1.3.4. Vận tốc 2 m/s: đề xuất theo tờ mẫu |
| Họng tiếp nước | Theo lưu lượng bơm, không dưới DN80; cao 1,35 ± 0,15 m, khớp DN65. Sửa: `dn_tiep`, `TL_DN_TIEP` | TCVN 7336:2021 5.8.11. Vận tốc 7,5 m/s: đề xuất, khớp 3/3 tờ mẫu |
| Đẩy, góp, đường thử | Theo lưu lượng bơm ở 5 m/s; đẩy và góp không nhỏ hơn trục cấp, đường thử không dưới DN50. Sửa đường thử: `dn_thu`, `TL_DN_THU` | Đề xuất theo tờ mẫu; B.1.9 chỉ chặn 10 m/s |
| Hút; bù áp | Hút ≤ 2,8 m/s và không nhỏ hơn ống đẩy; bù áp không dưới DN50 | B.1.9; 6/9 tờ mẫu |
| Tuyến ra họng, mặt bằng chưa có ống | 5 m/s theo lưu lượng họng, không nhỏ hơn DN van họng | Đề xuất; H.2.7 chú thích 2 |
| Trục cấp của `so_do`, không khai và phiên tính không có | Vẽ một trục DN100, có cảnh báo | Đề xuất |
| Bể quá 1 000 m³ | Vẽ một bể, nhắc chia ít nhất hai bể | TCVN 7336:2021 5.7.13 |
| Bồn dầu | 3 giờ, lít = kW × 0,228 / 0,85 × giờ, quá 500 lít thì nhắc | 3 giờ: đề xuất, 7/9 công trình. 500 lít: 5.8.18 |
| Để nguyên trị số thường dùng | Mồi DN25, van an toàn DN50, bình 100 lít | Chưa có cách tính |

## Đổi ký hiệu, layer theo ý người dùng
File `MAU_SO_DO.dwg` (cạnh `PCCC_Blocks.dwg`, tự tạo lần vẽ đầu, KHÔNG commit) chứa mọi block `PCCC_SD_*` và layer của sơ đồ. Sửa bằng BEDIT / LAYER rồi lưu, hoặc `PCCC_MAUSODO` chọn block, layer ngay trên bản vẽ đang mở.
Bản plugin mới đổi hình gốc thì ký hiệu chưa ai sửa tự đổi theo, ký hiệu người dùng đã sửa giữ nguyên; bản trước cất cạnh đó, tên `MAU_SO_DO_cu_<ngày giờ>.dwg`.

## Soát lại khi sửa mã
In bằng máy in của AutoCAD ra PDF rồi so cạnh tờ mẫu; ảnh dựng từ DXF không cho thấy bảng và bề nét thật. Bản vẽ thử phải dùng file mẫu mới (`TKPCCC_MAU_SD` trỏ thư mục tạm), không thì block cũ trong file mẫu che mất phần vừa sửa.
