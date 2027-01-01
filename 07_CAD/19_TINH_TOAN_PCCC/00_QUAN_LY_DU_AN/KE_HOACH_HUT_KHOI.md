# Kế hoạch phép tính 13: hút khói, từ mặt bằng ra Q, H, cỡ ống và bảng cột áp

Người dùng giao 2026-12-24 (nguyên văn, đã sửa lỗi gõ): "Bạn hãy làm 1 tính năng trong plugin tính toán PCCC. Đưa tư duy tính toán cột áp hút khói vào tính toán hút khói luôn nha.
Tôi muốn từ 1 mặt bằng có thể ra được tính toán công suất quạt Q và H, đưa ra thông số tham khảo của đường ống, và 1 bảng tính toán cột áp cụ thể như trong phiên này đã train.
Hãy dùng nhiều agent để giải quyết vấn đề hết sức có thể. Tránh việc lag máy nặng và tràn RAM hay CPU hay GPU hay là màn hình xanh nha."

File này ghi đề bài và những gì đã train ngày 23/12. Chưa khảo sát mã, chưa chốt giao diện lập trình: đó là việc của bước 1 và 2 ở mục 7.

## 1. Kết quả phải có
1. Lệnh `PCCC_TT_HUTKHOI` mở trang "Hút khói" trong cửa sổ "Tính PCCC", có nút **?**.
2. **Quét mặt bằng**: bấm vào phòng hoặc chọn polyline kín ⇒ diện tích A, tên phòng. Chọn được nhiều vùng. Chọn điểm đặt quạt (hoặc trục đứng).
3. **Q quạt** theo TCVN 5687:2024 phụ lục H, có từng bước, số thay vào, căn cứ. Người dùng được gõ đè Q; gõ đè thì in rõ "Q do người dùng nhập" kèm số tính, không chặn.
4. **Tuyến ống tham khảo**: hai cách cho cùng một mô hình tuyến.
   - Máy tự đề xuất: ống chính theo trục dài của vùng, miệng hút chia đều, nối về quạt bằng đoạn vuông góc, nằm trong vùng.
   - Người dùng vẽ hoặc sửa polyline tim ống rồi bấm quét lại. Tuyến máy vẽ ra cũng quét lại được sau khi người dùng kéo sửa.
5. **Bảng ống tham khảo** cho từng đoạn: Q, rộng x cao, V, Pa/m, chiều dài, độ dày tôn và EI (chỉ khi có nguyên văn), số miệng và cỡ miệng.
6. **Bảng cột áp** đúng các cột của `../13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/BANG_TINH_COT_AP_QUAT.xlsx`, cho tuyến bất lợi nhất ⇒ H cần, H chọn, ĐẠT / KHÔNG ĐỦ. Thêm công suất động cơ tham khảo.
7. **Xuất**: tuyến + nhãn + số nút + bảng lên bản vẽ; thuyết minh HTML; file Excel đúng mẫu, còn công thức sống.

## 2. Tính Q (kiểm lại nguyên văn trước khi viết mã)
Nguồn: `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` (gốc repo; chưa track, lớp chữ công thức H.3 bị vỡ, phải đối chiếu ảnh trang), `02_DIEU_KHOAN/06_CHONG_KHOI/MOD_chong_khoi_PL_D.md`, `khao_sat/C2_khoi_thong_gio.md`.
- Phòng: `G = 678,8·Pf·y^1,5·Ks` (kg/h). `Pf = 0,38·√A`, chặn 4 ≤ Pf ≤ 12 m. Có sprinkler thì Pf = 12 m.
- `L = G/ρ`, `ρ = γ/9,81`. γ = 5 N/m³ (450 °C) cho vật cháy rắn; γ = 6 N/m³ (300 °C) cho vật cháy dạng sợi và khói từ hành lang, sảnh.
- **Lỗi hay gặp, không được lặp lại:** 1.600 m² là ngưỡng chia bể khói, không phải mẫu số. Phòng dưới 1.600 m² dùng thẳng công thức. Phòng lớn hơn thì chia thành số NGUYÊN bể khói, mỗi bể ≤ 1.600 m².
  Bản vẽ thật ngày 23/12 nhân G với A/1.600 = 0,08 nên ra nhỏ hơn 12 lần. Pf đã kể diện tích, nhân nữa là trừ hai lần.
- Hành lang: công thức riêng H.1, H.2 của cùng phụ lục (làm nếu có đủ nguyên văn; thiếu thì ghi "CHƯA CÓ NGUYÊN VĂN" và để lại).
- Cảnh báo cần có khi đủ căn cứ: gara kín thì ống và van EI 60 (D.9, có ngoại lệ ở CHÚ THÍCH 4); trường hợp miễn hút khói (D.3); bù khí (D.14.5); vị trí xả (D.9 d).

## 3. Tính H (đã train, công thức từng cột ở `README.md` của `01_COT_AP_QUAT`)
- Khí tiêu chuẩn 1,204 kg/m³ như mẫu. Độ nhám mặc định 0,09 mm. An toàn 10 % trên tổng.
- Chiều dài lấy tim tới tim. Lưu lượng mỗi đoạn = tổng các miệng phía trước nó. Miệng chia đều nếu bản vẽ không ghi.
- Tính cho mọi miệng rồi lấy tuyến lớn nhất, không mặc nhiên lấy miệng xa nhất.
- Thứ tự dòng của ca đã làm: miệng hút + OBD, van MFD, ống xả, các đoạn ống từ quạt ra miệng xa, khí rẽ vào đầu ống, co, hợp lưu từng miệng, côn vào quạt, côn ra quạt, co đầu ống xả, xả ra trời, an toàn 10 %, tổng.
- Hệ số: bảng "Hệ số phụ kiện đã tra" ở `README.md` đó (hợp lưu 5-3, đầu ống 1,1, côn 4-5 và 4-6, xả 2-1, van Mandik) và hai bảng CR3-1 (co cong), CR3-6 (co vát) có sẵn trong file Excel mẫu.
  Co trong mặt bằng: W là cạnh nằm ngang nên H/W = cao/rộng. Co đứng thì ngược lại. Hợp lưu 5-3 lập cho ống tròn, ghi rõ trong ghi chú.
- Côn: hệ số tính theo áp động cổ quạt, đổi về ống bằng (A ống / A cổ)².
- Miệng hút + OBD và van: mặc định 30 Pa theo mẫu, người dùng sửa theo catalogue. Mọi số tạm tính tô vàng và ghi "TẠM TÍNH".
- Ống xả thường không có trên mặt bằng: hỏi chiều dài, số co, kiểu đầu xả. In thêm "ống xả dài nhất mà quạt còn đủ cột áp".
- Vận tốc khuyến nghị để chọn cỡ ống: tìm nguyên văn; không có thì là tham số người dùng sửa được, ghi "quy ước". Tương tự với độ dày tôn, hiệu suất quạt.

## 4. Số đối chứng (mọi ca thử phải đạt)
| Ca | Đầu vào | Đáp số |
|---|---|---|
| Mẫu, chưa phụ kiện | 11 đoạn 600x600, 31.000 m³/h ở đoạn đầu, trừ 3.100 mỗi miệng (chiều dài trong Excel mẫu) | 499,30 Pa |
| Mẫu + 2 co cong ở đoạn đầu | Co 0,21 | 658,43 Pa |
| Như trên + 1 co vát | Co 1,18 | 1.105,51 Pa |
| Tầng hầm thật | 400x200, Q = 2.000 m³/h, 3 miệng; dài 1,40 · 2,68 · 1,61 · 5,00 · 2,46 m, ống xả 5 m; Co: 1,1 · 2×0,36 · 0,53 · 0,41 · 0,16 · 0,48 · 1,07 · 1,0; miệng 30, van 30 | 203,764 Pa; ống xả dài nhất 25,318 m |
| Q tầng hầm đó | A = 134,42 m², y = 2,5 m, Ks = 1, γ = 6 | Pf = 4,406 m; G = 11.821 kg/h; L = 19.316 m³/h (γ = 5: 23.194) |

Toạ độ tim ống của ca tầng hầm (mm, gốc ở nút 1, X sang trái): 1 (0; 0), 2 (1.398; 0), 3 (1.398; 2.682), 4 (3.011; 2.682), 5 (8.015; 2.682), quạt (10.475; 2.682). Miệng hút ở nút 1, 4, 5.

## 5. Ràng buộc mã
- Theo `../CLAUDE.md` và skill `tkpccc-tinh-toan-pccc` (mục "Thêm phép tính mới"): thư mục `13_HUT_KHOI_BU_KHI/{cad,ui}` (build chỉ gom hai cấp), C# 5, lõi thuần tách file riêng, tri thức `01_TRI_THUC_TINH/13_*.md`,
  bảng số `03_DU_LIEU_TINH/*.json` có `nguon` + `nguyen_van`, lệnh mới khai đủ chỗ.
- Mẫu gần nhất để bắt chước: phép tính 16 (`16_AC_QUY_BAO_CHAY`), nhỏ và mới nhất. Dùng lại khung `05_NEN_TANG_TINH`; không đụng mã `10_THUY_LUC`.
- Nhận vùng phòng: dùng hàm sẵn có của phần kiến trúc / báo cháy, không viết lại. Xem `khao_sat/B_api_quet_vung.md`.
- Excel: sửa XML của mẫu bằng thư viện nén có sẵn của .NET (không gọi Excel, không thêm thư viện). Dòng thừa thì ẩn và xoá công thức, để khỏi chèn dòng.
- Chính plugin cũng không được treo AutoCAD: mọi vòng lặp dò tuyến có chặn số bước, bản vẽ lớn không quét toàn bộ nếu người dùng đã chọn vùng.

## 6. Luật chống lag, tràn RAM, màn hình xanh (người dùng dặn, bắt buộc cho mọi agent)
- Máy ADMIN 16 GB, thường có phiên báo cháy chạy song song. Trước mỗi việc nặng xem RAM trống; dưới 3 GB thì chờ.
- Agent chỉ đọc: tối đa 4 cùng lúc. Agent viết mã: tối đa 3 cùng lúc. Biên dịch và ca thử thuần đi qua cổng hai lượt cùng lúc của máy ADMIN (đường dẫn ở `TIEN_DO.md`).
- accoreconsole: MỘT tiến trình, chỉ phiên điều phối chạy, giữ khoá `Global\TKPCCC_ACAD`, mở qua vỏ VoAcad và bật Canh.exe. Khoá đang có phiên khác giữ thì chờ, không chen, không tắt tiến trình của phiên khác.
- Không mở AutoCAD thật, không dùng GPU, không chạy hai bộ test tổng cùng lúc. Lệnh dài chạy nền, có hạn giờ. Ảnh lớn thu nhỏ trước khi đọc.
- Worktree, bản dựng và file tạm chạy ở `C:\TKPCCC_THU\`, không chạy trên Google Drive; lưu vào dự án bằng `dulieuthu/chep.py vao`.

## 7. Các bước và cách chia agent
1. **Khảo sát** (5 agent chỉ đọc, chạy 4 cùng lúc): (a) nguyên văn tính Q và các điều D; (b) số hoá CR3-1, CR3-6, 5-3, côn co mở ASHRAE, có người đọc lại lần hai; (c) khung mã, phép tính 16, cách khai lệnh và trang;
   (d) quét vùng, nhận phòng, đọc polyline và block, vẽ lại bản vẽ; (e) cấu trúc XML của Excel mẫu.
2. **Thiết kế** (3 phương án + 1 người chấm): mô hình tuyến, thuật toán đề xuất tuyến, bố cục trang. Phiên điều phối chốt, ghi vào mục 8 của file này, viết sẵn lớp dữ liệu chung vào commit gốc rồi mới chia nhóm.
3. **Viết mã** (4 nhóm file tách nhau): lõi Q + cỡ ống + cột áp + ca thử; quét + tuyến + vẽ; trang giao diện + trợ giúp; thuyết minh + Excel + tri thức + JSON.
4. **Soát** một lần, hạn 20 phút mỗi lượt: 3 góc (công thức và căn cứ; hình học và bản vẽ xấu; giao diện và xuất file) + 1 người phản biện. Sửa rồi thử lại phần đã sửa.
5. **Khép**: test tổng một lần, ghép `main`, dựng gói plugin, ảnh trang và ảnh bản vẽ mẫu, hướng dẫn dùng ngắn, ghi sổ, push. Chưa có AutoCAD thật thử thì nói rõ.

Hai điểm từng để chờ ở `README.md` của `01_COT_AP_QUAT` nay đã rõ: số co, hợp lưu lấy từ tuyến; tính theo khí tiêu chuẩn như mẫu ("như trong phiên này đã train").
Tuyến máy đề xuất chỉ là tham khảo: kỹ sư kéo sửa rồi quét lại. Câu này phải có trên trang và trong thuyết minh.

## 8. Thiết kế đã chốt
Bản đủ (363 dòng) nằm ngoài repo, máy ADMIN: `C:\TKPCCC_THU\hk\thiet_ke\CHOT.md`. Phần còn hiệu lực đã nằm trong mã, trong `../01_TRI_THUC_TINH/13_HUT_KHOI.md` và `../02_LUAT_TINH/LUAT.md` mục 13.
- Lõi thuần: `HutKhoiKieu` (kiểu, hằng), `ThamSoHk` (ô nhập), `LuuLuongHk` (Q), `BangCoHk` (Co ASHRAE), `CotApHk` (chọn cỡ, tuyến bất lợi, H, phép kiểm), `DungTuyenHk` (hình thô thành cây), `DeXuatHk` (đề xuất tuyến), `PhienHutKhoi` (phiên), `TrinhBayHk` (bảng, hình, thuyết minh), `ExcelHk` (mẫu Excel).
- Bản vẽ: `QuetHk` (đọc), `VeHk` (vẽ), `LenhHutKhoi` (bốn lệnh). Dấu XData `sodo=hutkhoi`, `hk`, `hkten`, `hkphu`. Trang: `TrangHutKhoi`.
- Sửa Q ở `LuuLuongHk`, cột áp ở `CotApHk`, hệ số ở `../03_DU_LIEU_TINH/hut_khoi_he_so.json`, trị số quy chuẩn ở `hut_khoi.json`. Thử: `thu_tinh_toan.ps1 -PhepTinh 13`, `thu_trang.ps1`, `thu_cad_tinh.ps1 -Chi hk` (hk tới hk6).
  Sửa nhận vùng thì chạy thêm một mặt bằng thật. Sửa Excel thì mở bằng Excel thật, đếm ô lỗi.
