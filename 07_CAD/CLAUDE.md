# 07_CAD/ — dự án con AutoCAD của TKPCCC

Luật chung nằm ở `CLAUDE.md` gốc repo và vẫn áp dụng. File này chỉ thêm phần riêng của CAD.
Mở Claude Code tại gốc repo hay ngay tại `07_CAD/` đều làm việc được (`07_CAD/.mcp.json`, `07_CAD/.claude/`).

- **Phiên mới: đọc `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` trước.** Bản đồ thư mục và "sửa gì vào đâu": `07_CAD/README.md`. Kế hoạch tổng: `07_CAD/00_QUAN_LY_DU_AN/KE_HOACH.md`. Nhật ký: `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`.
- **Cập nhật 2026-12-22 (thắng các dòng dưới):** ngữ cảnh phiên đạt **80 %** (≈ 320k token) thì MỚI ghi 2 file tiến độ + lịch sử CAD, gom skill nhỏ, commit, push, chuyển phiên nhánh fresh; dưới 80 % thì xong việc nào TỰ chạy tiếp việc kế trong phiên, không hỏi. Luật đủ: `CLAUDE.md` gốc, QUY TẮC SỐ 1.
- **Cập nhật 2026-12-18 (mức 95 % giữ; mức 40 % thay bằng 80 % ở dòng trên):** chạm 95 % cửa sổ 5 giờ, hoặc xong một đầu việc mà ngữ cảnh gần 40 % ⇒ dừng task gần nhất, ghi 2 file tiến độ + lịch sử CAD, gom phần vừa làm thành 1 skill nhỏ, commit, push, sang phiên nhánh fresh (không hỏi); reset xong gom thành 1 skill rồi train tiếp. Xong task lớn (vd nhận diện gian phòng) ⇒ gộp các skill nhỏ vào skill chính, sửa cho hợp lý. Luật đủ: `CLAUDE.md` gốc, QUY TẮC SỐ 1.
- **Cập nhật 2026-12-05 (thắng các dòng dưới):** chạm 95 % cửa sổ 5 giờ thì dừng task gần nhất, ghi 2 file tiến độ + lịch sử CAD, commit, push; ngữ cảnh 35–40 % thì tự compact hoặc chuyển sang phiên nhánh; reset thì tự chạy tiếp không hỏi. Luật đủ: `CLAUDE.md` gốc, QUY TẮC SỐ 1.
- **Cập nhật 2026-12-02 (thay bằng dòng 05/12 ở trên):** chạm 98 % cửa sổ 5 giờ thì dừng task gần nhất, ghi 2 file tiến độ + lịch sử CAD, commit, push; reset thì tự chạy tiếp không hỏi; ngữ cảnh phiên / agent tới 40 % cửa sổ (hoặc 400k token) thì compact (app tự làm nhờ `CLAUDE_AUTOCOMPACT_PCT_OVERRIDE=40`). Luật đủ: `CLAUDE.md` gốc, QUY TẮC SỐ 1.
- Cập nhật 2026-11-16 (thắng dòng dưới): tới 95–98 % dừng task gần nhất, ghi `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` + `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`, commit; reset thì làm tiếp ở phiên nhánh ngữ cảnh sạch, không hỏi (luật đủ ở `CLAUDE.md` gốc).
- Tới 95 % hạn mức (người dùng dặn 2026-11-14, thay mức 90 % ngày 11/11; cấp toàn quyền tự làm tiếp): dừng, ghi `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` + `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`, commit, push, hẹn giờ tới lúc reset rồi TỰ làm tiếp việc trong `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`, không hỏi người dùng.
- Skill riêng của CAD ở `07_CAD/.claude/skills/`: `tkpccc-bao-chay` (báo cháy: nhận vùng, rải, dây, sơ đồ, sửa mã nhận vùng), `tkpccc-ve-cad` (vẽ qua MCP), `tkpccc-cad-console` (build, kiểm thử, thêm lệnh). Agent riêng ở `07_CAD/.claude/agents/`
  (model và effort ghi ở frontmatter từng file, nguồn duy nhất). Người dùng chốt tối 2026-11-11 (thay các lời dặn trước trong ngày): VIẾT CODE bằng Opus (`cad-lap-trinh`; effort do Claude chọn theo việc:
  high cho thuật toán và thao tác mới, medium cho sửa nhỏ); REVIEW, kiểm tra theo `07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md` (người dùng dặn 2026-12-22: mọi khâu trước đây dùng Fable 5.2 chạy Opus 5.6 effort max, kiểu ultracode; `cad-review` một lần cuối mỗi mốc); chạy dự án thật thì chia việc cho từng agent,
  model hợp công việc, hợp token mà vẫn giữ chính xác. Phiên chính chỉ điều phối:
  | Agent | Việc | Được làm |
  |---|---|---|
  | `cad-thiet-ke` | đọc nền, tra trị số theo `02_LUAT_VE/LUAT.md`, phân vùng, chia zone, lập spec cả tầng | đọc file, ghi spec + báo cáo vào thư mục dự án; không có công cụ vẽ |
  | `cad-ve` | chạy spec có sẵn qua `cad_chay`, sửa lỗi cú pháp nhỏ, báo số đếm | `cad_tt`, `cad_chay`, `cad_anh`, đọc file |
  | `cad-kiem` | soát bản vẽ sau khi vẽ: đếm, vùng hở, zone, đối chiếu luật | chỉ `doc`, `dem`, `anh`; ghi báo cáo kiểm |
  | `cad-lap-trinh` | sửa plugin C#, thêm thao tác spec và lệnh, chạy bộ test | sửa `07_CAD/05_NEN_TANG` … `15_THU_VIEN_BLOCK`, `07_CAD/04_KIEM_THU`, tài liệu CAD |
  | `cad-review` | review diff của một mốc + chạy lại test, báo CHẶN / NÊN SỬA / GHI CHÚ | chỉ đọc và chạy test, không sửa file |
- Việc nhiều bước (người dùng duyệt 2026-12-02): người dùng chỉ gõ MỘT prompt; phiên nhận làm phiên điều phối, tự mở phiên con đúng model + effort theo vai
  (skill `tkpccc-chia-phien`, `07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md` mục 6). Phiên điều phối: việc dùng plugin Opus 5.5 high; việc sửa mã Opus 5.6 max (người dùng dặn 2026-12-22, thay Fable 5.2).
- Cây thư mục ĐÁNH SỐ như gốc repo (người dùng giao 26/11), thêm gì thì đặt đúng chỗ và ghi 1 dòng vào `07_CAD/README.md`:
  `00_QUAN_LY_DU_AN/` tiến độ, nhật ký, kế hoạch · `01_TRI_THUC_VE/` ĐẦU NGUỒN tri thức vẽ cho mọi AI (`nhan_dang/` đọc bản vẽ, `ve/` vẽ + quy ước layer, `mau/` bằng chứng học từ bản mẫu; mục lục `01_TRI_THUC_VE/README.md`) · `02_LUAT_VE/` luật nối tới quy chuẩn · `03_DU_LIEU_VE/` dữ liệu vẽ · `04_KIEM_THU/` kiểm thử.
  Từ `05_NEN_TANG/` tới `15_THU_VIEN_BLOCK/`: MỖI SỐ MỘT HẠNG MỤC TÍNH NĂNG; mọi hạng mục riêng của PCCC gom trong nhóm `09_PCCC/` (`01_RAI_THIET_BI` … `05_THONG_KE`, người dùng giao 26/11 chiều; thư viện block `15_THU_VIEN_BLOCK` dùng chung mọi lĩnh vực) của plugin PCCC, bot chat (`12_BOT_CHAT/` chia 5 mục con), YouTube, Hub. Sửa tính năng nào chỉ đọc, chỉ sửa thư mục đó (bảng ở `07_CAD/README.md`).
  Tính năng mới lấy số kế tiếp (`16_...`; tính năng PCCC: `06_...` trong `09_PCCC/`; lĩnh vực mới như xây dựng, kiến trúc, LISP phụ trợ: nhóm `16_<LINH_VUC>/NN_*`), không chèn giữa; hàm mới của plugin để đúng hạng mục (`partial class Lenh`), không dồn vào `05_NEN_TANG/cad/Lenh.cs` (file đó chỉ giữ khởi động, đăng ký lệnh, `DS_LENH`, hàm dùng chung).
  Người dùng chốt 21/11: luật nhận dạng / vẽ chỉ ghi ở `07_CAD/01_TRI_THUC_VE/`; skill, agent, memory chỉ giữ quy trình và trỏ tới đó.
- Trị số quy chuẩn không chép vào `07_CAD/`: `02_LUAT_VE/LUAT.md` chỉ trỏ tới file nguyên văn trong `01_TRI_THUC/`, `02_DIEU_KHOAN/` gốc.
- Plugin chỉ C# 5, tham chiếu `acdbmgd` + `accoremgd` (cộng `System.Windows.Forms`, `System.Drawing` của .NET). Máy chủ MCP không chạy LISP hay lệnh tự do.
  Riêng `NN_*/ui/` (`TKPCCC.UI.dll`) được tham chiếu `acmgd`: chỉ chứa giao diện, mọi xử lý bản vẽ để ở `NN_*/cad/` (`TKPCCC.Cad.dll`) cho thử được trong accoreconsole.
- Trước khi báo xong việc CAD: `07_CAD\04_KIEM_THU\chay_thu.ps1` và `07_CAD\04_KIEM_THU\thu_mcp.ps1` phải ra `TAT CA DAT`.
  Sửa giao diện hoặc cầu nối thì chạy thêm `07_CAD\04_KIEM_THU\thu_gui.ps1` (tự mở AutoCAD thật 1–2 phút rồi tự tắt; chỉ khi không có AutoCAD nào đang mở).
