---
name: tkpccc-tham-dinh
description: THẨM ĐỊNH thiết kế PCCC từ bản vẽ PDF — nhận loại hồ sơ (thẩm định, thẩm duyệt điều chỉnh, thẩm định cải tạo) và diện thẩm định, xét phần XÂY DỰNG (bảng KT) và HỆ THỐNG PCCC (bảng A + B), viết kiến nghị đúng điều khoản, xuất 2 file giao là PDF chỉ các trang có lỗi + Word kiến nghị và hướng dẫn chỉnh sửa. Dùng khi người dùng nói thẩm định, thẩm duyệt, thẩm duyệt điều chỉnh, note thẩm định, đối chiếu hồ sơ PCCC, kiểm tra hồ sơ thiết kế PCCC.
model: opus
effort: high
---
# Thẩm định PCCC: xây dựng + hệ thống (điều phối)
Module dùng: `tkpccc-bang-doi-chieu`, `tkpccc-ghi-chu-ban-ve`, `tkpccc-tra-quy-chuan`, `tkpccc-kiem-luat-pdf` (máy đọc chữ + 26 luật thoát nạn,
dùng làm bước sàng lọc). Agent: `pccc-xay-dung` (bảng KT), `pccc-he-thong` (bảng A, B). Khảo sát – tư vấn nhanh là skill `tkpccc-khao-sat-tu-van`.

| File | Việc |
|---|---|
| `scripts/loai_ho_so.py` | đọc mọi PDF của hồ sơ: tờ kiến trúc hay hệ thống, văn bản duyệt cũ được nhắc, tên loại hồ sơ đề xuất |
| `scripts/xuat_word.mjs` | `doi_chieu.json` → `Kien_nghi_va_huong_dan_chinh_sua.docx` |
| `test/` | `python -m pytest .claude/skills/tkpccc-tham-dinh/test -q` |

## Bước 0: diện và loại hồ sơ (người dùng dặn 2026-12-25, rất quan trọng; làm trước mọi việc khác)
`python -X utf8 .claude/skills/tkpccc-tham-dinh/scripts/loai_ho_so.py <MỌI file PDF của hồ sơ>`: đọc `canh_bao`, xem bằng mắt các trang máy không đọc được, rồi chép khoá
`loai_ho_so` vào `doi_chieu.json` và điền `dien`, `thay_doi`. Luật nền: `01_TRI_THUC/02_PHAP_LY_THAM_DINH/nghi-dinh-tham-dinh-dieu-chinh.md`.

1. **Diện** (`dien`): công trình mới so quy mô với Phụ lục III (mục 2 của file trên, đọc cả Ghi chú); hồ sơ sửa đổi so TỪNG thay đổi với khoản 3 Điều 9 (Công an) và
   khoản 4 Điều 6 (cơ quan xây dựng). Không thuộc diện thì ghi ngay câu đầu của `dien` "KHÔNG THUỘC DIỆN…": năm 2026 PC07 đã trả 6 trên 14 hồ sơ vì lý do này.
2. **Tên loại hồ sơ**: tình trạng nghiệm thu của LẦN DUYỆT GẦN NHẤT quyết định.

| Bản vẽ cho thấy | Tên | Chuẩn áp dụng |
|---|---|---|
| Không nhắc hồ sơ cũ | THẨM ĐỊNH | hiện hành |
| Có Giấy chứng nhận thẩm duyệt, chưa nghiệm thu | THẨM DUYỆT ĐIỀU CHỈNH | phần điều chỉnh: hiện hành; phần giữ nguyên: theo hồ sơ đã duyệt (khoản 2 Điều 2 Thông tư 103/2025), không bắt lỗi vì còn trích TCVN 3890, TCVN 5738 |
| Đã nghiệm thu, nay cải tạo, mở rộng, đổi công năng | THẨM ĐỊNH CẢI TẠO | QCVN 10:2025 cho khu vực trực tiếp cải tạo (khoản 3 Điều 2 Thông tư 103/2025) |
| Đã có văn bản thẩm định theo NĐ 105/2025, chưa nghiệm thu | THẨM ĐỊNH ĐIỀU CHỈNH | hiện hành, chỉ phần điều chỉnh |
| Có nhắc hồ sơ cũ mà không rõ số, ngày, hoặc sau nghiệm thu còn lần duyệt chưa nghiệm thu | CẦN XÁC NHẬN | xét phần có, nêu cần giấy tờ nào để chốt tên |

3. **Phạm vi xét** theo thành phần bản vẽ (tờ TM, TT tổng thể không phải kiến trúc):
   - Chỉ có hệ thống ⇒ là thẩm định PCCC phần hệ thống: xét báo cháy, chữa cháy, đèn và loa, bình và dụng cụ, điện PCCC. KHÔNG lập bảng KT, KHÔNG ra kiến nghị kiến trúc;
     lỗi kiến trúc vô tình thấy thì ghi một dòng loại `NP` (chỉ hiện ở mục IV của file Word).
   - Kiến trúc + hệ thống ⇒ xét cả hai. Không thấy nhắc hồ sơ cũ thì vẫn báo người dùng "khả năng là thẩm duyệt điều chỉnh, đề nghị cung cấp Giấy chứng nhận thẩm duyệt nếu có".
4. **Bản vẽ có nhắc hồ sơ cũ ⇒ kiến nghị số 1** (`he_thong` "Hồ sơ pháp lý, thuyết minh") luôn là nộp: Giấy chứng nhận hoặc văn bản thẩm duyệt, thẩm định cũ (ghi số, ngày
   đọc được), bộ bản vẽ cũ đã đóng dấu, văn bản nghiệm thu nếu có; căn cứ "điểm c khoản 1 Điều 4 Nghị định 105/2025/NĐ-CP". Kèm 3 phép kiểm: số và ngày văn bản cũ giống nhau
   trên mọi tờ và khớp giấy cũ; mỗi mây REV ở kiến trúc có chỗ sửa tương ứng ở tờ hệ thống; phần không xin đổi phải giữ nguyên như hồ sơ đã duyệt.
5. Khung tên phải là thiết kế kỹ thuật hoặc thiết kế bản vẽ thi công (điểm a khoản 4 Điều 9, sửa bởi Điều 14 NĐ 347/2026), không phải thiết kế cơ sở.
6. **Dò trường hợp đã có hướng dẫn** ở `01_TRI_THUC/02_PHAP_LY_THAM_DINH/goc/tra-theo-truong-hop.md` theo mục "Dò trường hợp" của skill `tkpccc-tra-quy-chuan`: nhóm A, B ngay tại bước này
   (trúng thì ghi số văn bản, trang vào `dien`), nhóm C, D, E cho hệ thống có trên bản vẽ trước khi giao job (ghi vào `cong_trinh.da_biet`).

## Luật viết một kiến nghị (người dùng dặn 2026-12-25: chuẩn luật, không lan man)
Chỉ có 3 dạng kiến nghị (`loai` = `KN`):
1. **Trái quy định:** trị số trên bản vẽ so với trị số của điều khoản.
2. **Thiếu nội dung bắt buộc:** "Bổ sung…", "Thể hiện rõ…" + điều khoản buộc phải có.
3. **Không thống nhất:** tờ A ghi gì, tờ B ghi gì (hoặc hai chỗ trong một tờ, trích trong ngoặc kép). `can_cu` ghi "Không thống nhất hồ sơ", không gán điều luật không liên quan.

- `noi_dung` một câu, một việc: `<hiện trạng, tờ, trị số>. Đề nghị <việc> (<tờ>).` `can_cu` tới điều, điểm: "Điều 5.1.12 TCVN 7336:2021"; nhiều văn bản cách nhau bằng dấu ";".
  `sua` nói sửa tờ nào thành gì ("CC-04: sửa … thành ≥ 24"), chính là chữ hiện trong ô đỏ trên PDF nên viết ngắn. `mau`: câu ghi chú mẫu để chép vào bản vẽ (tuỳ chọn).
- Đọc ĐIỀU KIỆN ÁP DỤNG của điều (loại nhà, loại vách, chiều cao, diện tích) trước khi so trị số. Trị số đã đạt thì không ghi.
- `KC` (khuyến cáo): điều khoản có áp dụng nhưng bản vẽ thiếu số để kết luận; nêu cần số gì, ngưỡng bao nhiêu. `TB`: lỗi trình bày, chỉ hiện ở Word. `NP`: ngoài phạm vi, một dòng.
- Gom theo hệ thống (tên và thứ tự: `HE_THONG` trong `bang_doi_chieu.py`); cùng ý ở nhiều tờ thì gộp một mục, liệt kê đủ tờ và trang.
- Kết luận ĐẠT phải chỉ ra chữ, số hoặc nét vẽ ở tờ nào. Nội dung điều khoản buộc phải thể hiện (khoảng cách, ký hiệu, van, sơ đồ tính, mặt bằng thiết bị) mà hồ sơ không ghi
  thì là `KN` dạng 2 "Thể hiện rõ…"; không ghi ĐẠT hay KHÔNG ÁP DỤNG theo suy đoán (bài kiểm mù 25/12/2026: đây là lý do chính làm sót yêu cầu của cơ quan thẩm định).
- Không lan man: `KN` riêng chỉ dành cho lỗi trái điều khoản, thiếu nội dung bắt buộc, hoặc lệch thông số làm đổi thiết bị, đường kính, công suất. Lệch câu chữ, lệch nhỏ mà vẫn đạt thì dồn vào
  MỘT mục `TB` của hệ thống đó. Lỗi cùng gốc, sửa một số kéo theo các số kia (diện tích tính toán, lưu lượng, bơm, bể) thì một `KN`, liệt kê đủ tờ.
- Điều còn hai cách hiểu thì `KC` "Đề nghị làm rõ…". Người soát ngược không nâng `KC` thành `KN` khi chưa có thêm bằng chứng trên bản vẽ.
- KHÔNG ghi: căn cứ cả phụ lục hoặc cả tiêu chuẩn; văn bản hết hiệu lực; câu hỏi về vật không có trên bản vẽ; "có vẻ", "dường như", "có lẽ", "hay không", "kiểm tra tại hiện trường"; PA1/PA2.
- Lỗi đã gặp, đừng lặp: gán khoảng cách đầu phun tới tường theo 5.2.16 trong khi vách K0–K3 theo 5.2.22; đòi biển chỉ dẫn tầm thấp (5.2.3 TCVN 13456) cho nhà không phải khách sạn;
  bắt lỗi bể 23 m³ trong khi chỉ cần 12,5 l/s × 30 phút = 22,5 m³; sót mâu thuẫn trong cùng một tờ ("1 tia" nhưng lấy 2 × 2,5 l/s) và giữa sơ đồ với chi tiết (van DN125 / DN100).
- Trước khi viết "không có" hoặc "thiếu": xem hết các tờ của hệ thống đó, bảng ký hiệu, cả căn phòng trên mặt bằng, và bảng dán dạng ảnh (lệnh `cat`). Chữ trích không thấy chưa phải là thiếu.
- Đọc điểm miễn trừ của chính điều đó và quy định về khu vực được miễn trước khi đòi bổ sung thiết bị. Thiết bị đặt ngoài trời không áp yêu cầu dành cho trong nhà.
- Nhà từ 2 công năng: tính tỷ lệ diện tích từng công năng (mốc 70 %, Điều 1.5.8 QCVN 10:2025/BCA) trước khi chọn dòng Bảng A.1; nhà hỗn hợp thì đọc cả chú thích của bảng đó.
- Cách tính sai nhưng kết quả ghi trên bản vẽ vẫn vượt ngưỡng thì là `KC`. Số tự đo phải ghi "đo sơ bộ"; không đưa số mà bản vẽ không có. Hai kiến nghị không được trái nhau.

## Soát ngoài bảng (agent làm sau khi điền job, cho hệ thống mình phụ trách)
Bảng đối chiếu không bắt được ba loại lỗi này; thấy thì thêm `kien_nghi` + `ghi_chu`, không cần dòng bảng:
1. **So chéo số liệu** giữa thuyết minh, sơ đồ nguyên lý, mặt bằng, bảng thống kê, chi tiết: vị trí tủ, số thiết bị từng tầng, DN, số tia, lưu lượng, cột áp, số đầu phun, thể tích bể,
   thời gian, số và ngày văn bản cũ.
2. **Đi từng phòng** trên từng mặt bằng, kể cả sàn lửng, tầng kỹ thuật, phòng bơm và TỪNG buồng thang ở TỪNG tầng: ghi vào khoá `di_phong` của file phần phòng nào không có thiết bị của
   hệ thống đó, khoản miễn nào áp dụng, còn lại mới là thiếu. Phòng có đầu báo mà không có đầu phun (hoặc ngược lại), hoặc sàn lửng chỉ có mặt bằng của một hệ thống, thì phải giải thích được.
   Thiết bị vẽ trên mặt bằng phải có dây hoặc ống nối tới. Phòng không ghi công năng (phòng nhân viên, sàn lửng) mà công năng quyết định loại đầu báo thì yêu cầu ghi rõ, không tự cho là không có chỗ ngủ.
3. **Danh mục cơ quan thẩm định hay nêu**: `01_TRI_THUC/02_PHAP_LY_THAM_DINH/cong-van-pc07-huong-dan.md` mục 4.
- Hai tờ trái nhau: mở cả hai tờ, xác định tờ nào vẽ sai rồi mới viết cách sửa (25/12: agent báo "sai chiều van một chiều", mở lại thì một tờ ghi nhầm chú thích hai họng nước).
- Khu thông tầng: xem mặt bằng tầng trên trước khi nêu thiếu đầu báo, đầu phun. Hình không có chú thích: tìm tên ở mặt cắt, sơ đồ trước khi nêu.
- Tín hiệu giám sát bơm, van, mực nước thường nằm ở sơ đồ báo cháy, không ở sơ đồ trạm bơm: mở cả hai.
- Một lỗi ở nhiều vị trí trên một tờ: tối đa khoảng 4 vị trí một kiến nghị; nhiều hơn thì tách theo điểm của điều, vì mũi tên từ một ô sẽ chồng chéo.

## Nguyên tắc
1. Thông tin trước, kết luận sau: điền `cong_trinh` một lần, mỗi số liệu kèm `nguon` ("trang 5 mặt cắt A-A", "người dùng", "ước lượng");
   thiếu thì ghi `cong_trinh.thieu`. Sàn lửng, tầng kỹ thuật, tum: ghi công năng, diện tích từng chỗ; bản vẽ không ghi công năng thì là `KN` (Điều 1.4.24, 1.5.11 QCVN 10:2025/BCA)
   vì nó quyết định số tầng và phòng nào phải trang bị.
2. Bốn kết luận trong bảng: ĐẠT · CHƯA ĐẠT · CẦN XÁC NHẬN · KHÔNG ÁP DỤNG, lý do có số. Thiếu dữ liệu thì CẦN XÁC NHẬN, nêu cần gì; không đoán.
3. CHƯA ĐẠT phải có `KN` cùng số khung; CẦN XÁC NHẬN thành `KC` khi thiếu số liệu quyết định. Hướng dẫn sửa ưu tiên ít thay đổi thiết kế. Thẩm định KHÔNG vẽ phương án
   (tường, cửa mới, cung vế thang) lên PDF; việc đó thuộc skill khảo sát – tư vấn. Thang thoát nạn vẫn xét đủ quy trình `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`.
4. Chỉ trích điều khoản có trong `01_TRI_THUC/`, `02_DIEU_KHOAN/` hoặc cột Quy định của bảng chính thức; văn bản hết hiệu lực không làm căn cứ.
5. Chỉ báo cáo; không hỏi người dùng chọn cách sửa. Điểm luật không rõ: "cần người dùng xem xét" kèm căn cứ. Thiếu kiến thức: nhờ người dùng train.
6. Hồ sơ khách nằm trong `12_KET_QUA/<dự án>/`, không commit.

## Ba loại đầu vào
1. Kiến trúc chỉ có mặt bằng: chiều cao PCCC ước lượng (`01_TRI_THUC/11_KHAO_SAT_BAO_GIA/khao-sat-bao-gia.md`); mọi kết luận phụ thuộc chiều cao nằm hai bên ngưỡng
   (15, 21, 28, 50 m) là CẦN XÁC NHẬN; ghi `KC` "thiếu mặt đứng, mặt cắt".
2. Có mặt đứng, mặt cắt: đọc cao độ, số tầng, chiều cao PCCC (ghi phép cộng).
3. Hồ sơ gần đầy đủ (có bản vẽ hệ thống): phần hệ thống xét đủ bảng B theo thiết kế.
   CHƯA CÓ BẢN VẼ HỆ THỐNG = KHÔNG CÓ HỆ THỐNG (người dùng dặn 2026-11-03): dòng đối tượng PHẢI CÓ của bảng A là CHƯA ĐẠT, `ly_do`
   "không có <hệ thống>; phải trang bị (căn cứ có số)", kiến nghị "Bổ sung thiết kế <hệ thống>". KHÔNG lập bảng B cho hệ thống không có bản vẽ: bảng B chỉ
   đối chiếu hệ thống có trên bản vẽ (hoặc do Claude vẽ).
   Giáp ranh không ghi khoảng cách PCCC: CHƯA ĐẠT (`01_TRI_THUC/03_GIAO_THONG_CUU_NAN/giap-ranh-khoang-cach-pccc.md`, Bài học 30; khảo sát sơ bộ thì chỉ khoanh + hướng dẫn).

## Không trùng lắp, không làm thừa (người dùng dặn 2026-11-03)
- Một số liệu một chỗ: thông tin công trình nằm trong `cong_trinh` của `doi_chieu.json`, lệnh `job` ghi ra `cong_trinh.md` một file, job chỉ
  link tới. Số sai thì sửa `cong_trinh` rồi chạy lại `job`, không sửa từng file job.
- Chỉ giao agent dòng cần suy luận. Không lập job cho bảng hoặc dòng có kết luận biết trước (hệ thống không có bản vẽ, hạng mục không có
  trên bản vẽ như hầm, gara, thang máy chữa cháy): phiên chính điền hàng loạt bằng script, kèm căn cứ.
- Mỗi kết luận ghi một lần ở dòng gốc (vd đối tượng trang bị ở bảng A); dòng khác cùng ý ghi ngắn "như A5 #…", không chép lại lý do. Mỗi lỗi chỉ một mục `kien_nghi`.
- Agent không vẽ thử, không chạy gop/kiem/ve (phiên chính làm một lần); phiên chính không đọc lại cả file phần, chỉ kiểm bằng script.

## Quy trình
```
B=.claude/skills/tkpccc-bang-doi-chieu/scripts/bang_doi_chieu.py
G=.claude/skills/tkpccc-ghi-chu-ban-ve/scripts/ghi_chu_pdf.py
```
0. Chuẩn bị `12_KET_QUA/<dự án>/`: `ban_ve.pdf` (hồ sơ nhiều file thì ghép theo thứ tự kiến trúc, hệ thống); làm **Bước 0**; `luoi` từng trang (zoom 1.6) vào
   `anh/luoi_<trang>.png`; phân loại trang. Tuỳ chọn khi có kiến trúc: chạy máy kiểm luật (skill `tkpccc-kiem-luat-pdf`) lấy `findings.jsonl` làm gợi ý chỗ cần xem.
1. Thông tin công trình → `cong_trinh` (công năng + nhóm F, số tầng, chiều cao PCCC, diện tích, khối tích, bậc chịu lửa, cờ hệ thống); `ban_ve_goc` = tên file bản vẽ khách gửi.
2. `python -X utf8 $B chon --cong-nang "…" --cao … --co …` rồi `lamviec <chuỗi in ra> -o 12_KET_QUA/<dự án>/doi_chieu.json`; bỏ bảng KT khi hồ sơ không có kiến trúc,
   bỏ bảng B của hệ thống không có bản vẽ.
3. Giao việc: `job` cho từng bảng (bảng dài thì chia khoảng idx, ≤ 55 dòng một job) → subagent `pccc-xay-dung` cho KT, `pccc-he-thong`
   cho A, B: "Đọc <jobs/…md>, làm theo, ghi JSON vào <phan/…json>". Phần đã có file phan hợp lệ thì bỏ qua. Trước khi giao, thêm
   `cong_trinh.da_biet` (danh sách câu: số liệu đã biết, vd từ khảo sát; `job` ghi vào `cong_trinh.md`) để các agent không lệch số. Lời giao ghi thêm "không chạy gop/kiem/ve".
   Hai bảng B ngắn thì gộp một agent. Tốn token nhất là số lượt × cỡ ngữ cảnh nên gộp lệnh;
   lệnh bash quá dài thì ghi script ra file rồi chạy. Kiểm `get_usage` trước mỗi lượt; số agent một lượt chọn sao cho không vượt mức dừng
   ở QUY TẮC SỐ 1 của `CLAUDE.md` gốc; agent chết vì hết hạn mức (429) thì `SendMessage` cho nó làm tiếp, không mở agent mới.
4. `gop`; phiên chính gộp mục trùng và so chéo GIỮA các hệ thống (điện với bơm, báo cháy với bơm, thể tích bể với thời gian chữa cháy).
5. `kiem` tới khi 0 lỗi (máy bắt: thiếu loại hồ sơ, căn cứ không có nguyên văn, CHƯA ĐẠT chưa có kiến nghị, kiến nghị kiến trúc trong hồ sơ chỉ có hệ thống, thiếu kiến nghị nộp
   hồ sơ cũ, trùng, từ cấm, tách nhóm).
6. **Soát ngược BẮT BUỘC** trước khi xuất: `luat … -o 12_KET_QUA/<dự án>/soat_nguoc.md` in từng kiến nghị cạnh nguyên văn điều. Một agent độc lập (không phải agent đã viết mục đó; Opus)
   đọc file này + ảnh `cat` đúng chỗ khoanh, trả lời từng mục: hiện trạng đúng bản vẽ không, điều có áp dụng không, trị số đúng không. Không qua thì bỏ, sửa hoặc hạ xuống `KC`.
7. Xuất, mỗi hồ sơ đúng HAI file giao, cùng một cách đánh số (KN 1, 2, 3…; KC1…; TB1…):
   ```
   python -X utf8 $G ve 12_KET_QUA/<da>/ban_ve.pdf 12_KET_QUA/<da>/doi_chieu.json --loi -o "12_KET_QUA/<da>/<tên bản vẽ>_CHI_LOI.pdf" --anh 12_KET_QUA/<da>/anh/loi
   node .claude/skills/tkpccc-tham-dinh/scripts/xuat_word.mjs 12_KET_QUA/<da>/doi_chieu.json
   ```
   XEM ảnh từng trang: ô không che chữ, mũi tên đúng đối tượng. `xlsx` + `md > bang_doi_chieu.md` vẫn lập (đủ mọi dòng) nhưng để trong `12_KET_QUA`, chỉ gửi khi người dùng hỏi (chốt 2026-12-25).
8. Gửi hai file bằng SendUserFile, kèm file gốc của văn bản hướng dẫn đã trúng ở Bước 0 mục 6 (không tính vào hai file giao); chat trích nguyên văn đoạn trúng. Chat chỉ: loại hồ sơ + diện, số kiến nghị và khuyến cáo theo hệ thống, giấy tờ cần bổ sung, điểm cần người dùng xem xét. KHÔNG dán bảng vào chat.

## File phần (agent ghi, lệnh `gop` đọc)
```json
{"ma": "B6",
 "de_xuat_thong_so": [{"truong": "bac_chiu_lua", "gia_tri": "II", "nguon": {"trang": 2, "trich": "BẬC CHỊU LỬA: II",
                       "loai": "ban_ve_chu", "do_tin_cay": "cao", "xac_nhan": "claude"}}],
 "dong": [{"idx": 85, "thiet_ke": "Đầu phun thử nghiệm 12 đầu (CC-04, trang 33)", "ket_luan": "CHUA_DAT",
           "ly_do": "12 < 2 × 12 đầu trên diện tích tính toán (5.1.12)", "khung": [1], "nguon": "trang 33"}],
 "di_phong": [{"phong": "Phòng bơm", "to": "CC-08", "thieu": "đầu phun", "mien": ""}],
 "ghi_chu": [{"khung": 1, "trang": 33, "kieu": "khung", "hop": [775, 985, 870, 1110], "noi_dung": "bảng thống kê đầu phun thử nghiệm"}],
 "kien_nghi": [{"loai": "KN", "he_thong": "Chữa cháy bằng nước", "to": ["CC-04"], "trang": [33], "khung": [1],
                "noi_dung": "Đầu phun thử nghiệm ghi 12, nhỏ hơn 2 lần số đầu trên diện tích tính toán (12 đầu). Đề nghị tăng lên ≥ 24 (CC-04).",
                "can_cu": "Điều 5.1.12 TCVN 7336:2021", "sua": "CC-04: sửa bảng thống kê đầu phun thử nghiệm thành ≥ 24", "mau": ""}]}
```
- Chỉ ghi dòng đã xét (theo `idx` của job). Thông số công trình: KHÔNG ghi `cong_trinh`; chỉ đề xuất trường mới tìm được hoặc thấy lệch qua `de_xuat_thong_so` kèm nguồn (lược đồ `tkpccc-bang-doi-chieu/thong_so_cong_trinh.schema.json`; `gop` từ chối đề xuất thiếu trang/trích, lệch giá trị thì ghi xung đột). Tọa độ px theo zoom của ảnh `luoi` (1.6).
- `ghi_chu` của thẩm định chỉ để định vị: `khung` quanh ĐÚNG đối tượng sai (nhỏ, sát), hoặc `leader` có `den` trỏ vào đối tượng; chữ hiện trên PDF lấy từ `kien_nghi[].sua`.
  Lỗi ở nhiều tờ: mỗi tờ một mục `ghi_chu` cùng số khung. Mỗi `KN`, `KC` có `to` và `trang` cùng thứ tự.
- Số khung đánh từ 1 trong mỗi file phần; `gop` đánh lại nối tiếp toàn hồ sơ.
