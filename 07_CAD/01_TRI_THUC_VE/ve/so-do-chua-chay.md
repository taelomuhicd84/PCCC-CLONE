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
- Van xả khí ở cuối ống nóc. Họng tiếp nước vẽ ở đầu ống có chữ chỉ trên mặt bằng (mỗi chữ một đầu ống), không có chữ thì ở đầu ống chính của mạng tủ; có van một chiều. Đường từ phòng bơm tới mạng ghi cỡ đã khai ở bảng Về bơm, chưa khai thì lấy cỡ ống sát nguồn. Họng tiếp nước trạm bơm và họng lấy nước nằm trên ống DN80 ra từ phòng bơm.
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
Từ ống góp: đường xả về bể + van an toàn, cụm van báo động từng trục, tuyến họng riêng (nếu có) qua van cổng, bình tích áp, công tắc áp lực, ống DN80 ra họng tiếp nước và họng lấy nước.
Kèm bể ngầm + mồi nước + cấp bể, tủ điều khiển và cáp, bảng ký hiệu góc trên phải, bảng thông số bơm góc dưới trái.

## Đổi ký hiệu, layer theo ý người dùng
File `MAU_SO_DO.dwg` (cạnh `PCCC_Blocks.dwg`, tự tạo lần vẽ đầu, KHÔNG commit) chứa mọi block `PCCC_SD_*` và layer của sơ đồ. Sửa bằng BEDIT / LAYER rồi lưu, hoặc `PCCC_MAUSODO` chọn block, layer ngay trên bản vẽ đang mở.
Bản plugin mới đổi hình gốc thì ký hiệu chưa ai sửa tự đổi theo, ký hiệu người dùng đã sửa giữ nguyên; bản trước cất cạnh đó, tên `MAU_SO_DO_cu_<ngày giờ>.dwg`.

## Soát lại khi sửa mã
In bằng máy in của AutoCAD ra PDF rồi so cạnh tờ mẫu; ảnh dựng từ DXF không cho thấy bảng và bề nét thật. Bản vẽ thử phải dùng file mẫu mới (`TKPCCC_MAU_SD` trỏ thư mục tạm), không thì block cũ trong file mẫu che mất phần vừa sửa.
