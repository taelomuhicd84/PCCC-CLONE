# TKPCCC — hướng dẫn cho Claude Code

Bộ công cụ thiết kế PCCC: plugin AutoCAD 2021 + runner Node + web nội bộ + skill Claude. Người dùng là kỹ sư PCCC, giao tiếp **tiếng Việt**.
**Phiên mới: đọc `00_QUAN_LY_DU_AN/TIEN_DO.md` trước** (việc đang làm, việc tiếp theo). Cấu trúc thư mục: `00_QUAN_LY_DU_AN/STRUCTURE.md`. Các pha: `00_QUAN_LY_DU_AN/ROADMAP.md`. Nhật ký: `00_QUAN_LY_DU_AN/LICH_SU.md`.
Người dùng nói "chạy tiếp cad PCCC" (dặn 02/01/2027): làm ngay mục "CHẠY TIẾP: học bản vẽ mẫu" ở đầu `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`, không hỏi lại.
**Cây gốc đánh số** (người dùng giao 2026-11-25, theo mẫu danh mục công việc DA-GT-2026-01), xem `00_QUAN_LY_DU_AN/STRUCTURE.md`: mảng mới lấy số kế tiếp, không chèn giữa.
Gốc chỉ giữ file công cụ bắt buộc (`CLAUDE.md`, `README.md`, `.claude/`, `.mcp.json`, `package.json`, `vitest.config.ts`, `chay.bat`).
Trong `.claude/skills/<skill>/` vẫn là `scripts/`, `data/`, `test/` riêng của skill.

## QUY TẮC SỐ 1, ÁP DỤNG MÃI MÃI: gần hết usage thì lưu và đẩy GitHub, không chờ nhắc
(người dùng dặn 31/10, 01/11, 03/11 "ghi nhớ mãi mãi"; mức đang dùng: 95 % từ 05/12, 350k từ 31/12. Các mức cũ đã gỡ ngày 24/12, tra ở `00_QUAN_LY_DU_AN/LICH_SU.md` và git.)
- **Ngữ cảnh phiên đạt 350k token** (cửa sổ 400k): ghi tiến độ + lịch sử, kèm mục "VIỆC KẾ" đủ để phiên mới làm ngay; gom phần vừa làm thành một skill nhỏ
  (`.claude/skills/tkpccc-<tên>/SKILL.md`, dùng luôn làm runbook); commit, push; TỰ mở phiên nhánh `start_session` "fresh" (Opus 5.6 max, ultracode), không hỏi (người dùng dặn 31/12), brief trỏ TIEN_DO + skill đó.
  Ô Ultracode: khoá `"ultracode": true` ở `07_CAD/.claude/settings.local.json`; phiên nhánh chưa bật được thì vẫn tự chạy tiếp, không hỏi quyền, không chờ duyệt (người dùng dặn 01/01/2027). Chế độ quyền thì phiên nhánh nhận theo phiên mẹ, Claude không tự nâng.
  **Dưới 350k:** xong mỗi đầu mục thì ghi sổ, commit, push bằng skill `tkpccc-xong-dau-muc` (người dùng dặn 31/10), rồi TỰ làm việc kế đã ghi trong TIEN_DO.md ngay trong phiên,
  không hỏi, trừ khi TIEN_DO.md ghi đang chờ người dùng.
- **Cửa sổ 5 giờ chạm 95 %:** dừng ở task gần nhất (workflow đang chạy thì dừng, phần làm dở để nguyên cây làm việc), ghi tiến độ + lịch sử, commit, push, hẹn CronCreate MỘT lần
  vài phút sau `resetsAt`. Reset xong TỰ làm tiếp, không hỏi, không xin quyền (người dùng cấp toàn quyền); lặp lại tới khi xong.
- Kiểm `get_usage` (ccd_session_mgmt) đầu phiên, sau mỗi việc lớn, trước khi mở agent. Việc sắp làm có thể vượt 95 % (mỗi agent ≈ 10–25 % cửa sổ 5 giờ) thì lưu + push TRƯỚC.
  Phiên VS Code không có `get_usage`: dựa vào thông báo hạn mức và lỗi 429.
- Workflow chạy nền chỉ resume được trong cùng phiên: chờ nó xong rồi mới chuyển phiên. Phiên nhánh thừa hưởng model của phiên mẹ: cần model khác thì `set_session_model`
  TRƯỚC khi gửi việc. Mỗi đợt chỉ mở 2–3 phiên.
- Xong task lớn (vd "nhận diện gian phòng"): gộp các skill nhỏ thành một, bỏ chỗ trùng, lỗi thời (ghi LICH_SU).
- Việc CAD (`07_CAD/`, dự án con): tiến độ và nhật ký lưu RIÊNG ở `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`, `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md` (`00_QUAN_LY_DU_AN/TIEN_DO.md` gốc chỉ
  trỏ tới); luật riêng `07_CAD/CLAUDE.md`, bản đồ thư mục `07_CAD/README.md`, skill và agent riêng trong `07_CAD/.claude/`.

## MỌI THỨ LƯU TRONG THƯ MỤC DỰ ÁN (người dùng dặn 2027-01-01: "ghi nhớ điều này trong mọi lúc")
Người dùng làm ở cả máy nhà và máy công ty, đồng bộ bằng Google Drive; phiên ở máy nào cũng phải hiểu dự án đang làm gì.
- Thứ gì phiên tạo ra hay tải về (dữ liệu thử, bản vẽ, kết quả, log, ảnh, kịch bản, ghi chú bàn giao) đều phải lưu trong thư mục dự án, thiếu chỗ thì tạo thư mục con. Không để lại ở Temp, scratchpad.
- Dữ liệu thử: CHẠY ở `C:\TKPCCC_THU\<việc>\` (ổ ảo của Google Drive ghi chậm, AutoCAD từng sập khi chạy ở đó), LƯU ở `dulieuthu/<việc>/` (bị chặn khỏi git).
  Lưu: `python dulieuthu/chep.py vao`, xong mỗi đầu mục, trước khi commit, trước khi dừng phiên (chạy nền). Máy thiếu dữ liệu: `python dulieuthu/chep.py ra`.
- Điều người dùng dặn ghi nhớ thì ghi cả vào CLAUDE.md hoặc sổ, vì bộ nhớ riêng của Claude không sang máy kia.

## Cách làm việc (người dùng dặn 2026-12-24)
- Test phần vừa sửa một lần, cuối cùng chạy cả bộ một lần.
- Đừng tự đo hiệu năng hay chạy lại test đã qua.
- Thấy việc khác thì ghi ra, đừng tự làm.
- Lỗi khó hoặc thay đổi rủi ro thì cứ kiểm tra kỹ.

## Mỗi module là một skill (người dùng dặn 2026-11-02: sửa module nào thì chỉ vào đó, đỡ tốn token)
Làm module nào: đọc `.claude/skills/<skill>/SKILL.md` của module đó và các file nó liệt kê; không đọc cả repo.
| Module | Skill | Agent |
|---|---|---|
| Web nội bộ: giao diện `05_FRONTEND/` (6 tab) và server + lõi `04_BACKEND/` | `tkpccc-bao-gia`, `tkpccc-thuy-luc`, `tkpccc-huong-dan` | `web-frontend`, `web-backend` |
| Khảo sát – tư vấn PCCC (bảng KS + comment, phương án trên PDF) | `tkpccc-khao-sat-tu-van` | |
| Thẩm định PCCC: xây dựng (bảng KT) + hệ thống (bảng A, B) | `tkpccc-tham-dinh` | `pccc-xay-dung`, `pccc-he-thong` |
| Bảng đối chiếu A/B/KT/KS: chọn, lập, gộp, kiểm, xuất Excel | `tkpccc-bang-doi-chieu` | |
| Ghi chú + vẽ phương án lên PDF (annotation thật) | `tkpccc-ghi-chu-ban-ve` | |
| Máy kiểm luật PDF (`06_THAM_DINH_PDF/`, tab Thẩm định PDF) | `tkpccc-kiem-luat-pdf` | |
| Thủy lực TCVN 7336 | `tkpccc-thuy-luc` | |
| Khối lượng, báo giá, tab Khảo sát web | `tkpccc-bao-gia` | |
| Hướng dẫn thiết kế B0–B7 | `tkpccc-huong-dan` | |
| Plugin AutoCAD: build, kiểm thử, thêm lệnh và thao tác spec | `tkpccc-cad-console` (ở `07_CAD/.claude/skills/`) | |
| Block động AutoCAD tạo bằng kịch bản (thư viện ống gió `07_CAD/15_THU_VIEN_BLOCK/02_ONG_GIO`) | `tkpccc-block-dong` (ở `07_CAD/.claude/skills/`) | |
| Học bản vẽ mẫu (tải OneDrive, bóc hàng loạt DWG, bảng hình block, đưa block đẹp vào thư viện) | `tkpccc-hoc-ban-ve` (ở `07_CAD/.claude/skills/`) | |
| Vẽ CAD tự động qua MCP CAD (`cad_tt`, `cad_chay`, spec ngắn) | `tkpccc-ve-cad` (ở `07_CAD/.claude/skills/`) | |
| Báo cháy trên CAD, một chỗ duy nhất: nhận vùng gian phòng, rải đầu báo, chuông nút đèn, dây zone, sơ đồ; sửa mã nhận vùng | `tkpccc-bao-chay` (ở `07_CAD/.claude/skills/`) | |
| Plugin AutoCAD tính toán PCCC (`07_CAD/19_TINH_TOAN_PCCC`: thủy lực + sơ đồ không gian, phép tính 06–19) | `tkpccc-tinh-toan-pccc` (ở `07_CAD/.claude/skills/`) | |
| Vẽ lại bản vẽ từ PDF scan ra DWG/DXF 1:1 (Python + ezdxf, đo điểm ảnh, chồng hình soát) | `tkpccc-pdf-scan-cad` (ở `07_CAD/.claude/skills/`) | |
| Bóc khối lượng PCCC trên CAD (`07_CAD/09_PCCC/07_BOC_KHOI_LUONG`: `PCCC_KHOILUONG`, `PCCC_KL_*`, block và layer mẫu, Excel) | `tkpccc-boc-khoi-luong` (ở `07_CAD/.claude/skills/`) | |
| Tra quy chuẩn (chọn file, chỉ văn bản hiện hành) | `tkpccc-tra-quy-chuan` | |
| Khép đầu mục: kiểm → TIEN_DO/LICH_SU → commit → push | `tkpccc-xong-dau-muc` | |
| Việc nhiều bước: người dùng gõ MỘT prompt, phiên điều phối tự mở phiên con đúng model + effort (cấp việc, runbook, sổ phiên) | `tkpccc-chia-phien` | |
| Phối hợp Gemini + Claude: Gemini CLI bóc PDF dài/scan, Claude đọc JSON nhỏ | `tkpccc-phoi-hop-model` | |
| Quản lý Google Drive / OneDrive: file đã up, lịch sử, chia sẻ, cây hồ sơ, xếp file (`10_DRIVE/`) | `tkpccc-quan-ly-drive` | |
| Hồ sơ nghiệm thu PCCC từ 2 Excel (khối lượng, đơn vị) ra bộ biên bản y mẫu (`13_HSNT/`) | `tkpccc-hsnt` | |
| Thiết kế cơ sở: hồ sơ cũ + đổi công năng ra diện thẩm định, đánh giá hệ thống hiện hữu, bơm và bể, danh mục phát sinh (`14_THIET_KE_CO_SO/`) | `tkpccc-thiet-ke-co-so` | |
- Model + effort (người dùng dặn 2026-11-03: việc phức tạp cần tỉ mỉ, chính xác cực cao → Opus effort high; việc nhẹ → Sonnet effort thấp)
  ghi trong frontmatter `model:`, `effort:` của SKILL.md và agent; nguồn duy nhất là frontmatter. Skill gọi giữa luồng,
  vừa dùng vừa sửa mã, hoặc để điều phối (người dùng chọn model theo việc, duyệt 2026-12-02) thì KHÔNG đặt model, effort, vì model của skill áp cho cả
  phần còn lại của lượt; danh sách: `phu_tro` ở `09_SCRIPTS/kiem_lien_ket.py`.
- Module mới: tạo `.claude/skills/tkpccc-<tên>/` (`SKILL.md`; module chỉ Claude dùng thì để luôn `scripts/`, `data/`, `test/` trong đó), thêm 1 dòng
  vào bảng trên và `00_QUAN_LY_DU_AN/STRUCTURE.md`. Code chạy trong web vẫn ở `04_BACKEND/` (gồm `04_BACKEND/shared/`), `05_FRONTEND/`, `06_THAM_DINH_PDF/`, `07_CAD/` nhưng `SKILL.md` của module phải liệt kê.
- Quy trình nào lặp lại và hay thì gom thành skill (người dùng dặn 2026-10-31).

## Quy tắc chung
- Khảo sát LUÔN ra BẢNG ĐỐI CHIẾU (người dùng dặn 2026-11-03): file `bang_doi_chieu.md` + Excel ĐỦ dòng, gửi bằng
  SendUserFile; KHÔNG dán bảng vào chat (tốn token output, người dùng dặn 2026-11-03, thay luật 2026-11-02). Chat chỉ: đường dẫn file,
  đếm theo kết luận, điểm cần người dùng xem xét, số liệu cần bổ sung.
- Thẩm định giao ĐÚNG HAI FILE (người dùng chốt 2026-12-25): PDF tóm tắt + chỉ các trang có lỗi, và Word kiến nghị + hướng dẫn chỉnh sửa; bảng đối chiếu vẫn lập nhưng để trong
  `12_KET_QUA`, chỉ gửi khi hỏi. Trước tiên phải nhận đúng loại hồ sơ (thẩm định, thẩm duyệt điều chỉnh, thẩm định cải tạo) và diện thẩm định; bản vẽ nhắc hồ sơ đã duyệt thì
  kiến nghị số 1 là nộp hồ sơ cũ. Mỗi kiến nghị có hiện trạng, điều khoản đã đọc nguyên văn, cách sửa: skill `tkpccc-tham-dinh`.
- Hỏi đáp PCCC, khảo sát, thẩm định: LUÔN dò `01_TRI_THUC/02_PHAP_LY_THAM_DINH/goc/tra-theo-truong-hop.md`; trúng trường hợp nào thì trích nguyên văn và gửi kèm file gốc
  (người dùng dặn 2026-12-25; cách làm ở skill `tkpccc-tra-quy-chuan`). Thư mục `goc/` là tài liệu nội bộ, không commit.
- Tư vấn, thẩm định: Claude chỉ BÁO CÁO (tư vấn: nhận diện, đánh giá, phương án, khả thi, căn cứ; thẩm định: kiến nghị, căn cứ, hướng dẫn sửa), không hỏi người dùng chọn; luôn ghi chú lên PDF.
  Chi tiết và các bài học đã train nằm trong skill `tkpccc-khao-sat-tu-van`, `tkpccc-tham-dinh`.
- Không trùng lắp, không làm việc thừa (người dùng dặn 2026-11-03): một số liệu một chỗ rồi link tới; chỉ làm, chỉ tra phần công việc
  yêu cầu và đối tượng có thật (không có hệ thống thì không tra chi tiết hệ thống đó); kết luận biết trước thì điền hàng loạt, không giao agent.
- Tri thức/điều khoản chép nguyên văn vào `01_TRI_THUC/<NN_HANG_MUC>/` hoặc `02_DIEU_KHOAN/<NN_HANG_MUC>/` (12 hạng mục, số chung, danh sách ở
  `00_QUAN_LY_DU_AN/STRUCTURE.md`), không viết theo trí nhớ; giữ tên file.
- Gọi Claude **không dùng API key**: `04_BACKEND/src/engines/claude.ts` spawn `claude -p` bằng đăng nhập CLI, chỉ công cụ đọc, không nạp hook/plugin cá nhân.
- `03_DU_LIEU/vat_tu.json` là nguồn DUY NHẤT của danh mục vật tư (plugin + báo giá).
- Số người dùng nhập kiểu Việt Nam ("1.200" = 1200, "3,5" = 3.5): đọc bằng `docSoVN` (`04_BACKEND/shared/src/bao_gia.ts`).
- Plugin AutoCAD: **chỉ C# 5**, chỉ tham chiếu `acdbmgd` + `accoremgd` (chi tiết skill `tkpccc-cad-console`).
- Chạy cả bộ MỘT lần ở cuối việc, trước khi báo xong: `npm test`, `python -m pytest 06_THAM_DINH_PDF/test .claude/skills 10_DRIVE/test -q` và
  `powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\chay_thu.ps1` (không cần mở AutoCAD, nhưng máy phải cài AutoCAD 2021).
- Repo tham khảo (công khai từ 2026-11-01): `taelomuhicd84/SKILL-PCCC-NEW` (web thẩm định theo bảng đối chiếu A/B/KT, agent m01–m18,
  thủy lực), `taelomuhicd84/PcccVipPro` (module `pccc`: agent thẩm định, `tools/thuy_luc.py`, `thoat_nan.py`), `taelomuhicd84/PCCC`
  (lõi Python gốc). Clone vào thư mục tạm khi cần, không sửa các repo đó, không chạy code của chúng.
- Không commit `12_KET_QUA/`, `03_DU_LIEU/don_gia.json`, DLL build. `PCCC_Blocks.dwg`, `block_alias.json` (người dùng sửa) ĐƯỢC commit.
- File `.bat`/`.ps1` chỉ dùng chữ ASCII; `.ps1` buộc có chữ Việt thì lưu UTF-8 có BOM (như `09_SCRIPTS/chen_hang_cuoi.ps1`).

## Git / GitHub
- Remote: https://github.com/taelomuhicd84/PCCC-CLONE (nhánh `main`, repo **công khai**: không đưa hồ sơ khách, token, đơn giá vào repo).
- Push từ Bash / PowerShell của Claude (kể cả Bot chat CAD, người dùng cho phép 27/11) chạy được khi Git Credential Manager đã lưu đăng nhập; báo lỗi đăng nhập thì chạy `git push` trong tab Terminal của người dùng.
