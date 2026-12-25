---
name: tkpccc-khao-sat-tu-van
description: Lập BÁO CÁO KHẢO SÁT – TƯ VẤN PCCC khi khách gửi bản vẽ PDF hoặc thông tin bằng chữ — bảng đối chiếu KS có ô Kết luận và phương án, comment + vẽ phương án lên chính PDF (đóng kín buồng thang, cửa chống cháy, tường mới…), xuất Excel, gửi file bảng đối chiếu. Dùng khi người dùng nói khảo sát, tư vấn, sơ bộ thiết kế PCCC, đánh giá nhanh công trình, hoặc gửi bản vẽ hỏi "có đạt không, sửa thế nào" mà không yêu cầu thẩm định đầy đủ.
model: opus
effort: high
---
# Khảo sát – tư vấn PCCC (điều phối)
Dùng các module: `tkpccc-bang-doi-chieu` (bảng KS, xuất), `tkpccc-ghi-chu-ban-ve` (PDF), `tkpccc-tra-quy-chuan` (trích điều khoản).
Không đọc cả `01_TRI_THUC/`: mở file theo cột "Tra ở" của từng dòng. Thẩm định đầy đủ (xây dựng + hệ thống) là skill `tkpccc-tham-dinh`.

## Bài học đã train (người dùng nhắc 2026-11-01: phải áp phần đã train và GHI NOTE LÊN PDF)
- Trước khi viết: đọc `01_TRI_THUC/12_BAI_HOC_DU_AN/so-bo-thiet-ke.md` (bài học: thang bậc chéo, thang ngoài nhà loại 3, sân thượng, số người…),
  `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md` (phóng to từng thang xem chiếu nghỉ; quy trình nhận diện → đạt/không → phương án từng thang
  → kiểm khả thi → không có thì báo cần người dùng xem xét; thang loại 2 và khoảng cách 3.3.2), lọc `03_DU_LIEU/mau_giai_phap/thoat_nan.json`
  theo F, cao PCCC, số tầng, diện tích, người (lọc tay theo trường `loc`).
- Bản vẽ cải tạo (2 mặt bằng cùng tờ: trên = xin phép, dưới = cải tạo): xét theo mặt bằng CẢI TẠO phía dưới. Tầng thượng đã xây kín tính 1 tầng.
- Kết quả là MỘT bảng theo khung bảng đối chiếu chính thức (người dùng dặn 2026-11-02, gốc SKILL-PCCC-NEW `skills/SKILL_quy_trinh_tham_dinh.md`):
  TT | Nội dung đối chiếu | Nội dung thiết kế | Quy định | Khoản Điều | Kết luận (ĐẠT / CHƯA ĐẠT / CẦN XÁC NHẬN / KHÔNG ÁP DỤNG + lý do có số + giải pháp).
  Mỗi dòng là hạng mục CÓ trên bản vẽ; phương án mình đề xuất (PA1, PA2, thang ngoài nhà…) và kiến thức dùng để tư vấn (vd thang hở loại 2)
  ghi thành NOTE TRÊN BẢN VẼ (khung số = TT), không thành dòng riêng và không nhồi vào ô Kết luận: ô Kết luận chỉ một câu ngắn kiểu "không đảm bảo <mục>" (người dùng dặn 2026-11-06, chi tiết skill `tkpccc-bang-doi-chieu`). Mẫu: `12_KET_QUA/canho/tu_van_thiet_ke.md` (bản 6, chỉ có trên máy người dùng).
- Bảng ĐẦY ĐỦ ra FILE (`bang_doi_chieu.md` + Excel), không dán vào chat (người dùng dặn 2026-11-03). File phải đủ dòng, kể cả dòng 1–7 thông tin công trình.
- Khoanh và ghi chú lên CHÍNH PDF bản vẽ, khung đánh số trùng TT. Không chỉ trả văn bản chung chung.
- Việc của Claude là BÁO CÁO (nhận diện, đánh giá, phương án, khả thi, căn cứ); chấp nhận hay không là việc người dùng: không hỏi người dùng
  chọn, kể cả câu hỏi cuối lượt; điểm luật không rõ thì ghi "cần người dùng xem xét". Thiếu kiến thức thì nhờ người dùng train.
- Chỉ CẦN XÁC NHẬN khi thiếu số liệu thật (người dùng dặn 2026-11-02). Tum đủ tiêu chí thì ghi thông tin, không hỏi.
  Tum không tính tầng (sửa 2026-11-15, một cách đọc duy nhất): căn cứ chính là nguyên văn QCVN 10:2025 mục 1.4.24 chú thích (1) (`01_TRI_THUC/01_CHUNG_THUAT_NGU/qcvn10-2025-chung.md`):
  "Tầng tum không tính vào số tầng khi chỉ có chức năng bao che lồng cầu thang bộ/giếng thang máy và che chắn thiết bị kỹ thuật, diện tích mái tum không vượt quá 30 % diện tích sàn mái."
  ⇒ KHÔNG tính tầng khi ĐỦ HAI: (a) chỉ che thang bộ, giếng thang máy, thiết bị kỹ thuật; (b) diện tích mái tum ≤ 30 % diện tích sàn mái. Ghi số đo cả hai điều kiện.
  Ghi chú áp dụng (người dùng dặn 2026-11-03): WC, kho nhỏ trong tum là phụ trợ, không làm tum có "công năng" ở điều kiện (a); không viết "có WC nên tính 1 tầng", không đưa 2 phương án chiều cao.
  Tum có phòng sử dụng (ngủ, làm việc, kinh doanh…) mà mái tum ≤ 30 %, hoặc tum chỉ thang + WC mà mái tum > 30 %: nguyên văn và cách xét cũ của người dùng ("phần công năng > 30 % mới tính") cho kết quả khác nhau ⇒ dòng số tầng là CẦN XÁC NHẬN, nêu cả hai căn cứ và số đo.
  Khoảng cách thoát nạn tính ra (hoặc Bảng G) vượt giới hạn ⇒ CHƯA ĐẠT + phương án, không để CẦN XÁC NHẬN.
- Đường thoát nạn đo từ ĐIỂM XA NHẤT TRONG PHÒNG (không từ cửa phòng), vẽ nét xanh có mũi tên đầu trong phòng; cửa chống cháy đặt ngay cửa
  phòng (người dùng dặn 2026-11-03; chi tiết và lỗi Q.4 7,9 m → ≈ 9,2 m: `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`).
- Cung vế thang và cánh cửa (người dùng dặn 2026-11-06): kiểm vùng quét cánh cửa không giao cung vế (cả hai vế; cửa trái/phải tự phán đoán theo ký hiệu), ghi vào ô Kết luận và ghi chú bằng chữ, KHÔNG vẽ cung lên PDF trừ khi người dùng bảo; chi tiết `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md` bước 3.
- Cửa PHÒNG mở vào trong phòng thì KHÔNG bao giờ vướng cung vế thang/đường thoát nạn: không ghi "kiểm cung cánh cửa phòng" (người dùng dặn 2026-11-06). Chỉ kiểm cánh cửa của buồng thang (cửa EI mở ra sảnh) có chắn đường thoát nạn của các phòng tiếp giáp không: chắn thì ghi "bề rộng đường thoát nạn không đảm bảo, công trình không thuộc diện thẩm định nên tạm chấp nhận".
- Thang hở nhiều tầng, nhà không thuộc diện thẩm định (người dùng dặn 2026-11-06): hầm và trệt BẮT BUỘC quây kín thang (tường + cửa EI); các tầng trên có thể thay bằng cửa chống cháy EI cho từng phòng/căn hộ mở vào thang, hành lang.
- Không có số trên bản vẽ thì ghi "phải đảm bảo ≥ …". Chỉ ghi "cửa chống cháy" khi bản vẽ có ký hiệu.
- Thẻ bản vẽ mẫu đã thẩm duyệt (`03_DU_LIEU/ban_ve_mau`, 36 MB, repo SKILL-PCCC-NEW) chưa chép sang: clone repo đó vào thư mục tạm khi cần tra.

## Đầu vào
1. Bản vẽ PDF (mặt bằng; có thể kèm mặt đứng, mặt cắt): làm đủ quy trình dưới.
2. Chỉ thông tin bằng chữ: bỏ bước PDF; dòng cần bản vẽ (số lối, thang, khoảng cách) là CẦN XÁC NHẬN và nêu yêu cầu theo quy chuẩn.
   Chiều cao không có thì ước lượng theo `01_TRI_THUC/11_KHAO_SAT_BAO_GIA/khao-sat-bao-gia.md` mục "Ước lượng chiều cao", có nhãn "ước lượng".

## Quy trình
```
B=.claude/skills/tkpccc-bang-doi-chieu/scripts/bang_doi_chieu.py
G=.claude/skills/tkpccc-ghi-chu-ban-ve/scripts/ghi_chu_pdf.py
```
0. `12_KET_QUA/<dự án>/` (không commit): chép PDF thành `ban_ve.pdf`. Render từng trang có lưới: `python -X utf8 $G luoi … --trang N --zoom 1.6 -o …/anh/luoi_N.png`,
   xem ảnh, ghi trang nào là mặt bằng tầng nào, mặt đứng, mặt cắt.
1. `python -X utf8 $B lamviec KS -o 12_KET_QUA/<dự án>/doi_chieu.json`, điền `cong_trinh` (mỗi số liệu kèm `nguon`; thiếu ghi vào `thieu`).
   Có thông tin công trình thì dò `01_TRI_THUC/02_PHAP_LY_THAM_DINH/goc/tra-theo-truong-hop.md` theo mục "Dò trường hợp" của skill `tkpccc-tra-quy-chuan`; trúng thì ghi số văn bản, trang vào `ly_do` của dòng liên quan,
   báo cáo trong chat trích nguyên văn và gửi kèm file gốc. Người dùng gửi báo cáo khảo sát có sẵn để hỏi thì cũng dò như vậy.
2. Điền từng dòng KS: `thiet_ke` (có số, ghi trang), `quy_dinh` + `khoan_dieu` (nguyên văn từ file ở cột Tra ở), `ket_luan`, `ly_do`,
   `phuong_an`, `khung` = [TT]. Thang: mỗi thang một dòng (11a, 11b…).
3. Ghi chú lên PDF: thêm mục vào `ghi_chu` của cùng file theo quy tắc của skill `tkpccc-ghi-chu-ban-ve` (khung số = TT; thiếu số liệu màu cam;
   phương án vẽ bằng `tuong`, `cua`, `net`; trang 1 có ô tiêu đề "TƯ VẤN SƠ BỘ PCCC…").
4. Kiểm và xuất: `kiem` (0 lỗi; xử lý cảnh báo), `xlsx`, `ve … --anh`, XEM ảnh và sửa tọa độ.
5. BÁO CÁO KHẢO SÁT theo mẫu MẶC ĐỊNH `03_DU_LIEU/mau_bao_cao/BCKS_mau.xlsx` (người dùng dặn 2026-11-02: luôn dùng mẫu này nếu không gửi mẫu
   khác; gửi mẫu khác thì `--mau`): viết khoá `bcks` trong `doi_chieu.json` theo "LOGIC BCKS" của skill `tkpccc-bang-doi-chieu`
   (8 hạng mục TÓM GỌN, kết luận trước, không dẫn điều khoản, người dùng sửa 2026-11-06; nội dung đầy đủ ghi chú lên bản vẽ và bảng đối chiếu; cột GHI CHÚ có ảnh cắt từ `ban_ve_bcks.pdf`, mục "Ảnh BCKS" của skill đó), chạy `bcks … -o 12_KET_QUA/<dự án>/BCKS_<tên>.xlsx`,
   xuất PDF bằng Excel (ExportAsFixedFormat) và XEM ảnh bản in. Cách viết khoá: skill `tkpccc-bang-doi-chieu` mục `bcks`.
6. Trả lời: gửi file `bang_doi_chieu.md` (`md --ma KS`, đủ dòng) + đường dẫn `BCKS_<tên>.xlsx`, `doi_chieu.xlsx` và `ban_ve_ghi_chu.pdf`; tóm tắt 3–5 dòng
   các điểm CHƯA ĐẠT, phương án, số liệu cần khách bổ sung.
