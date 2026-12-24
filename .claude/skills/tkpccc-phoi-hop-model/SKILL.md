---
name: tkpccc-phoi-hop-model
description: Phối hợp Gemini + Claude để tiết kiệm hạn mức Claude — giao việc ĐỌC NHIỀU (PDF dài, trang scan, ảnh mặt bằng, mục lục hồ sơ) cho Gemini CLI chạy không giao diện, Claude chỉ đọc file JSON kết quả nhỏ rồi lập kế hoạch, kết luận, kiểm. Dùng khi phải đọc PDF trên khoảng 10 trang, trang scan không có chữ vector, cần bóc trục / kích thước / tên phòng / thông số công trình từ bản vẽ, hoặc người dùng nói "dùng Gemini", "tiết kiệm token", "phối hợp model".
---

# Phối hợp Gemini + Claude (người dùng duyệt 14/11)

Nguyên tắc: model đắt chỉ đọc bản đã rút gọn. Thứ tự ưu tiên khi cần bóc số liệu:
1. **Script** (0 token, đúng nhất): chữ vector PDF (`06_THAM_DINH_PDF/`, `ghi_chu_pdf.py tim`), `07_CAD/.claude/skills/tkpccc-ve-cad/scripts/pdf_ti_le.py`,
   đọc tên bản vẽ ở khung tên từng trang trước rồi chỉ mở trang cần.
2. **Gemini** (`scripts/goi_gemini.py`): phần script không làm được — trang scan, đọc hình (tường, cửa, phòng), tóm hồ sơ dài.
3. **Claude** đọc ảnh trang: chỉ đúng trang đang cần xét, sau khi 1–2 đã thu hẹp.

| Việc | Ai làm |
|---|---|
| Bóc PDF dài: mục lục, thông số công trình, chữ trên trang scan | script → Gemini |
| CAD bước 1–3 (trục, tường, cửa, tên phòng) từ PDF | `pdf_ti_le.py` + Gemini bóc toạ độ thô → Claude lập spec |

Model của phiên điều phối: `07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md` mục 6. Model của từng agent xem frontmatter; người dùng dặn 14/11 không dùng Haiku cho `cad-ve`, `cad-kiem`.
Khâu kết luận chỉ đọc bản tóm có trích nguyên văn.

## Gọi Gemini
```
python .claude/skills/tkpccc-phoi-hop-model/scripts/goi_gemini.py --kiem
python .claude/skills/tkpccc-phoi-hop-model/scripts/goi_gemini.py --file <pdf> --trang 3-5 --json --out 12_KET_QUA/<dự án>/gemini_<việc>.json --yeu-cau "<trường cần lấy>"
```
- Công cụ: **Antigravity CLI** `%LOCALAPPDATA%\agy\bin\agy.exe` (đăng nhập Google AI của người dùng; `agy models` liệt kê model), dự phòng Gemini CLI (cần `GEMINI_API_KEY`).
- Script đổi các trang PDF cần (`--trang`) ra PNG (`--dpi`, mặc định 200) trong thư mục tạm, chạy `agy -p ... --mode plan` (chỉ đọc) ở đó: không thấy repo.
  Lời nhắn bảo rõ "dùng view_file, KHÔNG dùng run_command" (thiếu câu này agy đòi chạy lệnh shell, bị chặn, trả rỗng). KHÔNG dùng `--dangerously-skip-permissions`.
- Kết quả ghi vào `12_KET_QUA/<dự án>/` (không commit). Claude đọc file đó, KHÔNG dán PDF vào hội thoại.
- Model (người dùng dặn 14/11): KHÔNG dùng Gemini 3.8 Flash; chỉ dòng Gemini 4 từ Argon trở lên. Script mặc định `gemini-4-argon-medium` (bóc đơn giản);
  việc khó: `gemini-4-carbon-high` hoặc `gemini-4-hydrogen-high` (`agy models` liệt kê).
- Thử 14/11 trên `07_CAD/04_KIEM_THU/mau_kt.pdf` (có đáp án, một nhãn cố tình ghi sai): 150 dpi + hỏi "nhịp mm" sai 2/10 (tự "sửa" nhãn); 200 dpi + hỏi "chữ in nguyên văn" đúng 10/10.
  ⇒ luôn hỏi CHỮ IN NGUYÊN VĂN, không hỏi số đã suy ra.
- Gemini đọc chữ (trục, kích thước, tên phòng, ghi chú), KHÔNG đếm ký hiệu: thử 14/11 đếm sai (trên Flash, chưa thử lại trên Argon; số đo ở
  `00_QUAN_LY_DU_AN/LICH_SU.md`). PDF vector đếm bằng chữ vector, PDF scan thì Claude đếm.

## Mẫu yêu cầu bóc (luôn đòi trích nguồn để kiểm)
`--yeu-cau` liệt kê trường cần lấy, mỗi giá trị kèm `trang` và `trich` (chữ nguyên văn trên bản vẽ), không đọc được thì `null`. Ví dụ CAD bước 1:
"Trả JSON {truc_x:[{ten, trang, trich}], nhip_x_mm:[...], truc_y:[...], nhip_y_mm:[...], ti_le_ghi:'1:100'|null}".

## Luật
- Số Gemini bóc ra là CHƯA KIỂM: trước khi vào bảng đối chiếu, spec CAD hay kết luận phải đối chiếu bằng script (chữ vector, tỉ lệ) hoặc Claude xem ảnh đúng trang đó. Trị số quy chuẩn vẫn lấy nguyên văn từ `01_TRI_THUC/`, `02_DIEU_KHOAN/`, không lấy từ Gemini.
- Hồ sơ khách: gói miễn phí của Google có thể dùng nội dung để cải thiện sản phẩm. Chỉ gửi trang cần thiết (`--trang`); người dùng chịu trách nhiệm về điều khoản tài khoản.
- Gemini lỗi đăng nhập / hết hạn mức: quay về bước 3 (Claude đọc đúng trang), không chờ.
- 14/11: Gemini CLI với đăng nhập Google cá nhân bị từ chối (`IneligibleTierError`, Google bảo chuyển Antigravity) ⇒ dùng `agy`.
