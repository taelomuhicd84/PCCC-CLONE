# 07_CAD/ — dự án con AutoCAD của TKPCCC

Luật chung nằm ở `CLAUDE.md` gốc repo và vẫn áp dụng. File này chỉ thêm phần riêng của CAD.
Mở Claude Code tại gốc repo hay ngay tại `07_CAD/` đều làm việc được (`07_CAD/.mcp.json`, `07_CAD/.claude/`).

- **Phiên mới: đọc phần đầu `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` (tới hết mục mới nhất); mục cũ và GHI NHỚ KỸ THUẬT thì grep.** Bản đồ thư mục và "sửa gì vào đâu": `07_CAD/README.md`. Kế hoạch tổng: `07_CAD/00_QUAN_LY_DU_AN/KE_HOACH.md`. Nhật ký: `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`.
- Hạn mức và ngữ cảnh: theo QUY TẮC SỐ 1 ở `CLAUDE.md` gốc (350k token ngữ cảnh, 95 % cửa sổ 5 giờ, reset thì tự làm tiếp, không hỏi). Sổ của việc CAD là `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` + `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`.
- Skill riêng của CAD ở `07_CAD/.claude/skills/`, agent riêng ở `07_CAD/.claude/agents/` (model, effort ở frontmatter). Người dùng chốt 2026-11-11 và 2026-12-22: viết mã giao `cad-lap-trinh` (Opus),
  review giao `cad-review` (Opus 5.6 max) một lần cuối mỗi mốc; chạy dự án thật thì chia việc cho từng agent, model hợp công việc, hợp token mà vẫn giữ chính xác;
  cách chia phiên ở `07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md`. Phiên chính chỉ điều phối:
  | Agent | Việc | Được làm |
  |---|---|---|
  | `cad-thiet-ke` | đọc nền, tra trị số theo `02_LUAT_VE/LUAT.md`, phân vùng, chia zone, lập spec cả tầng | đọc file, ghi spec + báo cáo vào thư mục dự án; không có công cụ vẽ |
  | `cad-ve` | chạy spec có sẵn qua `cad_chay`, sửa lỗi cú pháp nhỏ, báo số đếm | `cad_tt`, `cad_chay`, `cad_anh`, đọc file |
  | `cad-kiem` | soát bản vẽ sau khi vẽ: đếm, vùng hở, zone, đối chiếu luật | chỉ `doc`, `dem`, `anh`; ghi báo cáo kiểm |
  | `cad-lap-trinh` | sửa plugin C#, thêm thao tác spec và lệnh, chạy bộ test | sửa các hạng mục có mã trong `07_CAD/`, gồm `19_TINH_TOAN_PCCC`, `07_CAD/04_KIEM_THU`, tài liệu CAD |
  | `cad-review` | review diff của một mốc + đọc log test (chưa có log đạt của đúng mã đó thì chạy), báo CHẶN / NÊN SỬA / GHI CHÚ | chỉ đọc và chạy test, không sửa file |
- Việc nhiều bước (người dùng duyệt 2026-12-02): người dùng chỉ gõ MỘT prompt; phiên nhận làm phiên điều phối, tự mở phiên con đúng model + effort theo vai
  (skill `tkpccc-chia-phien`, `07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md` mục 6). Model của phiên điều phối: `PHAN_VAI_MODEL.md` mục 6.
- Cây thư mục ĐÁNH SỐ như gốc repo (người dùng giao 26/11), bản đồ ở `07_CAD/README.md`: mỗi số một hạng mục tính năng, hạng mục riêng của PCCC trong `09_PCCC/`;
  sửa tính năng nào chỉ đọc, chỉ sửa thư mục đó; thêm gì thì ghi 1 dòng vào README.
  Tính năng mới lấy số kế tiếp chưa dùng (16–20 đã dùng, 16–18 là thư mục build không commit; trong `09_PCCC/` thì sau `06_DAM`), không chèn giữa;
  lĩnh vực mới (xây dựng, kiến trúc, LISP phụ trợ) là một nhóm `NN_<LINH_VUC>/NN_*`; hàm mới của plugin để đúng hạng mục (`partial class Lenh`), không dồn vào `05_NEN_TANG/cad/Lenh.cs` (file đó chỉ giữ khởi động, đăng ký lệnh, `DS_LENH`, hàm dùng chung).
  Người dùng chốt 21/11: luật nhận dạng / vẽ chỉ ghi ở `07_CAD/01_TRI_THUC_VE/`; skill, agent, memory chỉ giữ quy trình và trỏ tới đó.
- Trị số quy chuẩn không chép vào `07_CAD/`: `02_LUAT_VE/LUAT.md` chỉ trỏ tới file nguyên văn trong `01_TRI_THUC/`, `02_DIEU_KHOAN/` gốc.
- Plugin chỉ C# 5, tham chiếu `acdbmgd` + `accoremgd` (cộng `System.Windows.Forms`, `System.Drawing` của .NET). Máy chủ MCP không chạy LISP hay lệnh tự do.
  Riêng `NN_*/ui/` (`TKPCCC.UI.dll`) được tham chiếu `acmgd`: chỉ chứa giao diện, mọi xử lý bản vẽ để ở `NN_*/cad/` (`TKPCCC.Cad.dll`) cho thử được trong accoreconsole.
- Trước khi báo xong việc CAD: một lần `07_CAD\04_KIEM_THU\chay_thu.ps1`, không thêm lỗi so với lần chạy mới nhất ghi trong `TIEN_DO.md` của việc đó; `07_CAD\04_KIEM_THU\thu_mcp.ps1` ra `TAT CA DAT`.
  Sửa giao diện hoặc cầu nối thì chạy thêm `07_CAD\04_KIEM_THU\thu_gui.ps1` (tự mở AutoCAD thật 1–2 phút rồi tự tắt; chỉ khi không có AutoCAD nào đang mở).
