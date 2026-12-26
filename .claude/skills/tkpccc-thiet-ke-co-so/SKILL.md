---
name: tkpccc-thiet-ke-co-so
description: THIẾT KẾ CƠ SỞ PCCC khi có bản vẽ kiến trúc hoặc hồ sơ thẩm duyệt cũ cùng yêu cầu đổi công năng, cải tạo — xét diện thẩm định PCCC và thẩm định xây dựng theo NĐ 105/2025 sửa bởi NĐ 347/2026, đánh giá hệ thống hiện hữu còn đảm bảo không, tính sơ bộ bơm và bể nước, lập danh mục hệ thống phát sinh để báo giá, xuất PDF kiến nghị đúng form thẩm định. Dùng khi người dùng nói thiết kế cơ sở, TKCS, đổi công năng nhà xưởng, tận dụng hệ thống cũ, "hệ thống cũ có đủ không", "phát sinh những gì".
model: opus
effort: high
---
# Thiết kế cơ sở PCCC (điều phối)
Thư mục người dùng xem: `14_THIET_KE_CO_SO/`. Kết quả: `12_KET_QUA/<dự án>_TKCS/` (không commit). Hồ sơ mẫu đã chạy trọn: `12_KET_QUA/TKCS_MAU_01/`.

| Cần | Skill |
|---|---|
| Loại hồ sơ, diện thẩm định, luật viết kiến nghị, Word | `tkpccc-tham-dinh` (Bước 0, "Luật viết một kiến nghị", `xuat_word.mjs`) |
| Điều khoản, trường hợp C07 đã hướng dẫn | `tkpccc-tra-quy-chuan` |
| Đối tượng phải trang bị (bảng A), kiến trúc (bảng KT), lệnh `kiem`, `luat` | `tkpccc-bang-doi-chieu` |
| Lưu lượng, cột áp | `tkpccc-thuy-luc` |
| Vẽ PDF kiến nghị | `tkpccc-ghi-chu-ban-ve` (`ve --loi`) |
| Mã vật tư, báo giá về sau | `tkpccc-bao-gia` |

## Nguyên tắc
1. PDF giao dùng đúng lệnh `ve --loi` của thẩm định, không viết mã vẽ thứ hai: sửa form thẩm định thì module này tự theo.
2. Hồ sơ cũ là mốc so sánh. Văn bản duyệt sau thay văn bản duyệt trước (công suất bơm, số kênh báo cháy); lấy số của văn bản nghiệm thu, ghi rõ nguồn.
3. Mỗi hệ thống hiện hữu có một kết luận: GIỮ NGUYÊN, SỬA, THAY, THÊM MỚI, hoặc CHƯA ĐỦ SỐ LIỆU, kèm con số nhu cầu và con số hiện có.
4. Hạng nguy hiểm cháy là số liệu đầu vào quyết định. Có chất lỏng cháy thì lập bảng nhiệt độ bùng cháy, khối lượng lớn nhất cùng lúc; chưa có tính toán hạng thì không tự ghi hạng C.
   Hồ sơ cũ ghi "không bố trí hạng A, B" mà hàng mới có dung môi thì đó là kiến nghị hàng đầu.
5. Không có số liệu thì ghi cần số gì, ngưỡng bao nhiêu. Khối lượng ước lượng phải ghi cách ước.

## Quy trình
1. **Đọc hồ sơ:** văn bản pháp lý trước, bản vẽ sau. Bản scan phải xem ảnh. Ghi `12_KET_QUA/<dự án>_TKCS/DU_KIEN.md`: từng số liệu kèm file, trang.
2. **Bản vẽ nền** `ban_ve.pdf`: chỉ ghép tờ có khu vực thay đổi (kiến trúc, từng hệ thống, trạm bơm, mặt bằng máy móc), không ghép cả bộ.
3. **Diện thẩm định:** chạy `loai_ho_so.py`, rồi so TỪNG thay đổi với khoản 4 Điều 6 (cơ quan xây dựng) và khoản 3 Điều 9 (cơ quan Công an), so quy mô với Phụ lục III.
   Dò `01_TRI_THUC/02_PHAP_LY_THAM_DINH/goc/tra-theo-truong-hop.md`. Ghi hai kết luận riêng: thẩm định PCCC, thẩm định xây dựng về PCCC.
4. **Yêu cầu mới:** công năng, hạng, chiều cao xếp hàng ⇒ hệ thống phải có, nhóm nguy cơ phát sinh cháy, chất chữa cháy, cường độ, diện tích, thời gian.
5. **Tính sơ bộ:** lưu lượng tự động cộng họng nước cộng ngoài nhà (nếu phải có), cột áp, thể tích bể, chất tạo bọt; so với bơm, bể hiện hữu dùng chung.
6. **Kết luận từng hệ thống** theo nguyên tắc 3, rồi lập danh mục phát sinh: mã ở `03_DU_LIEU/vat_tu.json`, đơn vị, số lượng, cách ước, căn cứ.
7. **Kiến nghị:** `doi_chieu.json` (`loai_ho_so`, `kien_nghi`, `ghi_chu`), viết theo luật của `tkpccc-tham-dinh`; `sua` nói phải thêm hoặc đổi gì ở tờ nào. `kiem` tới 0 lỗi.
8. **Soát ngược** bằng một agent độc lập với file `luat`, rồi xuất PDF, Word, Excel và XEM ảnh từng trang.

## Lệnh (chạy từ gốc repo)
```
H=12_KET_QUA/<dự án>_TKCS; B=.claude/skills/tkpccc-bang-doi-chieu/scripts/bang_doi_chieu.py; G=.claude/skills/tkpccc-ghi-chu-ban-ve/scripts/ghi_chu_pdf.py
python -X utf8 $H/lap.py                                              # ban_ve.pdf, yeu_cau.json, phat_sinh.json, doi_chieu.json
python -X utf8 $B kiem $H/doi_chieu.json                              # tới 0 lỗi
python -X utf8 $B luat $H/doi_chieu.json -o $H/soat_nguoc.md          # cho agent soát ngược
python -X utf8 $G ve $H/ban_ve.pdf $H/doi_chieu.json --loi -o "$H/<tên>_CHI_LOI.pdf" --anh $H/anh/loi
node .claude/skills/tkpccc-tham-dinh/scripts/xuat_word.mjs $H/doi_chieu.json
python -X utf8 .claude/skills/tkpccc-thiet-ke-co-so/scripts/tinh_so_bo.py $H/yeu_cau.json $H/phat_sinh.json --ghi-de
```
- `12_KET_QUA/<dự án>_TKCS/lap.py`: chép từ hồ sơ mẫu rồi thay số liệu, một file dựng cả bốn đầu vào nên sửa số một chỗ. PDF gốc nằm trên Google Drive thì chép ra ổ cứng trước, truyền thư mục đó làm tham số.
- `tinh_so_bo.py` ra Excel 4 trang: hệ thống hiện hữu (khoá `he_thong` của file yêu cầu), bơm và bể, phát sinh, nguồn số liệu; và file khối lượng sơ bộ cho tab báo giá. Mỗi phương án là một đám cháy.
- `tinh_trang` bắt đầu bằng "CÓ ĐIỀU KIỆN" thì không vào khối lượng báo giá chính. Mã hệ bọt: `FOAM_*`, tháo dỡ ống `THAO_ONG`.

## Bài học đã kiểm nguyên văn (kho, xưởng có dung môi)
1. Chiều cao phòng của nhà xưởng mái chữ A có nóc gió tính tới điểm cao nhất khói tích tụ, không phải đỉnh mái (2283/C07-P4 trang 5). Trên 10 m thì cường độ, lưu lượng tăng 10 %.
2. Thời gian phun bọt: kho chất lỏng cháy nhóm 7 là 25 phút; phòng hạng A, B, C1 là 15 phút; C2, C3 là 10 phút (chú thích 1(2) Bảng 1 TCVN 7336:2021; 2283/C07-P4 trang 3). Không lấy 60 phút của nước.
3. Nhóm nguy cơ: xét tải trọng cháy trước, công năng sau. Sơn, keo dùng dung môi là nhóm 4.1; trên 2.200 MJ/m² là 4.2. Kho dung môi là nhóm 7, chỉ có trị số cho bọt nên đổi hàng là đổi chất chữa cháy.
4. Một gian hạng A hoặc B rộng trên 1.000 m² kéo cả nhà lên hạng đó dù có chữa cháy tự động (C.2.1, C.2.2 QCVN 06). Phương án giảm hệ quả: ngăn riêng khu dung môi, tổng không quá 1.000 m².
5. Đủ lưu lượng chưa phải là đủ bơm, đủ ống. Nhánh sprinkler cũ DN32 phải thử với nhiều số đầu phun mở (từ diện tích tính toán chia diện tích một đầu trở lên) rồi mới kết luận thay:
   mở ít đầu thì mỗi đầu xả nhiều, vượt 10 m/s; mở nhiều đầu thì vận tốc và cột áp giảm. Hồ sơ mẫu: kho nhóm 7 vượt với mọi số đầu, xưởng nhóm 4.1 đạt khi mở nhiều đầu.
   Chưa có tổn thất bộ định lượng và đường đặc tính bơm thì kết luận cột áp là CHƯA ĐỦ SỐ LIỆU.
6. Phòng tủ điện, văn phòng nối chung mạng sprinkler: rẽ nhánh trước bộ định lượng, vì bọt không thích hợp với thiết bị mang điện (Bảng 2 QCVN 10:2025/BCA).
7. Số liệu quyết định do agent đưa ra thì phiên chính đọc lại nguyên văn trước khi dùng: hồ sơ mẫu có hai số sai theo cách này (thời gian bọt, chiều cao phòng).
8. QCVN 06:2022/BXD không áp dụng cho kho dầu mỏ, sản phẩm dầu mỏ, nhà sản xuất hoặc kho hóa chất độc hại (Điều 1.1.5). Hỏi phân loại từng hóa chất, ghi vào số liệu cần bổ sung:
   mọi kiến nghị dẫn QCVN 06 phụ thuộc câu trả lời này.
9. Đổi một gian xưởng thành kho làm phát sinh ngăn cháy phòng kho trong nhà sản xuất: vách EI 45, cửa EI 30, sàn REI 45 (Điều A.1.3.9), không lấy trị số của văn phòng đặt trong xưởng.
10. Trước khi viết "không có" tín hiệu hay liên động, xem cả tờ sơ đồ nguyên lý và thuyết minh, không chỉ mặt bằng: hồ sơ mẫu suýt báo thiếu tín hiệu van trong khi tờ chi tiết đã có.
11. Một chiều cao phòng dùng chung cho sprinkler và họng nước: tính tới nóc gió cho sprinkler thì tia đặc của họng cũng theo số đó (Điều H.2.7, Bảng H.7 QCVN 10:2025/BCA).
12. Nhà lên hạng A, B thì xét lại cả vùng quanh nhà và trên mái: khoảng cách tới nhà xe, nhà inverter, trạm điện (Bảng E.2) và tấm pin mặt trời nằm trên vùng tấm che dễ bung (Điều A.1.2.7).
