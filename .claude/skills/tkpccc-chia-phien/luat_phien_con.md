# Luật chung mọi phiên con (chạy theo runbook `PHIEN_<MOC>.md`)

Runbook của mốc ghi phần RIÊNG (việc, file, máy, kiểm thử, cổng từng bước); file này ghi phần CHUNG. Runbook khác file này thì runbook thắng.
Nguồn: skill `tkpccc-chia-phien` (người dùng duyệt 02/12/2026); quy trình đủ ở `07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md` mục 4–6.

## 1. Vào phiên (theo thứ tự)
1. `cd` về gốc repo (thư mục chứa `07_CAD`; cwd mặc định có thể là `07_CAD`). Mọi đường dẫn tính từ gốc repo.
2. Kiểm model (dòng "powered by" trong system prompt) khớp cổng của prompt (nhãn / bảng CHẾ ĐỘ MODEL của runbook). Sai ⇒ ghi sổ
   "DỪNG — sai model", dừng. Effort không tự kiểm được (phiên điều phối hoặc người dùng đặt).
3. Hạn mức: ToolSearch `select:mcp__ccd_session_mgmt__get_usage` rồi gọi; không có (VS Code) thì dựa vào thông báo hạn mức / lỗi 429.
   Đã ≥ 95 % cửa sổ 5 giờ ⇒ làm theo mục 4.
4. Sổ: trạng thái một bước = dòng CUỐI của bước đó. Kiểm cổng theo prompt; sai / thiếu ⇒ dừng, báo.
5. Dòng cuối của CHÍNH bước mình là ĐANG CHẠY hoặc DỪNG ⇒ LÀM TIẾP: đọc `nhat_ky.md` + `bao_cao.md` của bước (nếu có) + `git status` + `git diff`;
   diff trong file của mốc là của lượt trước (không phải CAY BAN); không làm lại bước đã ghi xong.
   Không thì: thêm dòng sổ ĐANG CHẠY, tạo `<thư mục bước>/nhat_ky.md` (ghi % 5 giờ + % tuần lúc vào).
6. Sau mỗi bước nhỏ xong: một dòng `nhat_ky.md`. Phiên bị cắt ngang (429, đóng cửa sổ) thì lượt sau dựa vào nhật ký này.

## 2. Cách làm
- Tự làm việc của bước mình; không mở subagent / workflow / phiên khác (kể cả khi ultracode bật thường trực; chỉ mở khi prompt có chữ "ultracode"
  và runbook cho phép).
- Bước có vai sẵn (`07_CAD/.claude/agents/<vai>.md`, `.claude/agents/<vai>.md`): đọc file vai, làm đúng vai và đúng giới hạn công cụ của vai; bỏ
  các câu trong file vai về "báo phiên chính" hay mở agent khác (báo cáo theo mục 5 ở đây).
- Không hỏi người dùng giữa chừng (chuỗi tự động không ai trả lời): điểm chưa chắc thì chọn cách đúng nhất theo luật, ghi vào "Cần người dùng
  chốt" kèm đề xuất mặc định. Ngoại lệ: cổng người dùng do runbook ghi rõ (phiên điều phối hỏi, không phải phiên con).
- PHẢN BIỆN: runbook, bước trước hay lời người dùng dẫn tới kết quả sai thì nói thẳng kèm bằng chứng (toạ độ, log, ảnh).
- Lệnh chạy lâu (> 2 phút): chạy nền, ghi log vào thư mục bước, đọc bằng grep; không đọc nguyên log.
- File lớn: grep tên hàm / tiêu đề rồi đọc theo đoạn. Không đọc cả `TIEN_DO.md`.
- Repo nằm trong thư mục đồng bộ (OneDrive hoặc Google Drive tuỳ máy): file vừa ghi có thể bị khoá vài giây ⇒ thử lại (cả sổ khi hai phiên cùng ghi).
- Báo cáo tiếng Việt, ngắn, số liệu cụ thể, đường dẫn ảnh; chưa chạy / chưa đạt thì nói rõ.

## 3. Git và an toàn
- Chỉ `git add` đúng file của mình (không `-A`, không `.`, không `commit -a`). Không commit `12_KET_QUA/`, `03_DU_LIEU/don_gia.json`, DLL build.
  Repo công khai: không đưa hồ sơ khách, token, đơn giá vào commit.
- Bước sửa mã: commit khi không hồi quy so baseline của mốc; message không dấu `<mảng> <mốc> P<n>: ...`. Push chỉ ở bước đóng mốc (trừ khi
  runbook nói khác).
- Có diff chưa commit trong vùng mình sửa mà không phải của mình (diff ở runbook + `PHAN_VAI_MODEL.md` không tính) ⇒ dừng, báo "CAY BAN".
- CAD: không đổi registry, SECURELOAD, TRUSTEDPATHS; không tắt acad.exe; không chạy `07_CAD\build.bat`, `thu_gui.ps1`, `cai_dat.bat` khi AutoCAD
  đang mở; chỉ MỘT phiên vẽ vào AutoCAD một lúc; không sửa file bản vẽ gốc của người dùng.

## 4. Hạn mức
- Cửa sổ 5 giờ ≥ 95 % hoặc ngữ cảnh tới 350k token (mức ở `CLAUDE.md` gốc, QUY TẮC SỐ 1) ⇒ dừng ở bước nhỏ gần nhất: commit CHỈ KHI không hồi quy (không thì để nguyên cây);
  báo cáo + sổ "DỪNG — hạn mức" / "DỪNG — ngữ cảnh" (dở ở đâu, bước tiếp cụ thể).
- CÁCH CHẠY: TỰ ĐỘNG (dòng TRẠNG THÁI runbook): KHÔNG tự hẹn giờ; kết thúc lượt, phiên điều phối lo chạy tiếp.
- CÁCH CHẠY: TAY: ngữ cảnh < 350k ⇒ CronCreate MỘT lần vài phút sau `resetsAt` trong CHÍNH phiên để làm tiếp (QUY TẮC SỐ 1); ≥ 350k ⇒ không hẹn,
  báo người dùng dán lại đúng prompt vào phiên mới.
- Tuần: theo runbook; mặc định ≥ 75 % bỏ bước kiểm chéo nhẹ, ≥ 85 % xong bước đang chạy thì dừng chờ reset tuần.
- QUY TẮC SỐ 1 trong chuỗi: runbook ghi đã duyệt ngoại lệ thì bước giữa chuỗi không ghi TIEN_DO / LICH_SU, không push (trạng thái ở sổ + nhật ký +
  báo cáo); bước đóng mốc ghi và push. Chưa duyệt ngoại lệ thì theo QUY TẮC SỐ 1 đủ.

## 5. Mẫu
Dòng sổ `SO_PHIEN.md` (thêm MỘT dòng khi vào / xong / dừng; không sửa dòng của phiên khác):
`| P<n> <tên> | <model> · <effort> | <máy> | dd/mm hh:mm → hh:mm | <trạng thái> | <commit> | <thư mục bước>/ | <kế tiếp> |`
Trạng thái dùng đúng các chữ: ĐANG CHẠY · DỪNG — <lý do> · XONG · XONG không hồi quy (<bộ test> a DAT / b LOI / c BO) · BỎ P<n> · ĐẠT ·
CHẶN n · CHẶN n — CHỜ NGƯỜI DÙNG · CHƯA ĐẠT.

Nhật ký `<thư mục bước>/nhat_ky.md`: mỗi bước nhỏ một dòng `hh:mm | bước | file đã sửa | lệnh đang chạy + file log`.

Báo cáo `<thư mục bước>/bao_cao.md` (phiên điều phối chỉ đọc 10 dòng đầu, nên kết quả để trên cùng):
```text
# P<n> <tên việc> — XONG | CHƯA XONG | DỪNG (<lý do>)
- Kết quả (1–3 dòng, chữ trạng thái như sổ):
- Model · effort · máy · giờ bắt đầu → xong · % 5 giờ / % tuần lúc xong:
- Commit: <hash ngắn, hoặc "không">
- Số liệu / kiểm thử: <bộ test: DAT / LOI / BO, file log>; <số liệu chính trước → sau>
- Cần người dùng chốt: (mỗi câu có đề xuất mặc định)
- Bảng mục: mục → đã làm (file:dòng, phép kiểm) | bác + lý do | chờ người dùng
- Đã làm khác:
- Ảnh: <đường dẫn + 1 câu>
- Chưa kiểm / rủi ro:
- VIỆC CHO PHIÊN SAU: (làm gì, đọc gì, tránh gì — cụ thể)
```
Cuối phiên trả lời ≤ 10 dòng, dòng đầu là chữ trạng thái của sổ (tin này được chuyển cho phiên điều phối, chỉ khoảng 400 ký tự đầu).
