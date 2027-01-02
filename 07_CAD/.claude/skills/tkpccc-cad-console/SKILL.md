---
name: tkpccc-cad-console
description: Build và kiểm thử plugin AutoCAD của TKPCCC (07_CAD/05_NEN_TANG/cad/Lenh.cs và mã từng hạng mục ở 07_CAD/NN_*/cad/) KHÔNG cần mở AutoCAD — biên dịch bằng csc.exe (C# 5), chạy kịch bản lệnh trong accoreconsole, đọc kết quả dòng lệnh, in bản vẽ ra PNG để xem bằng mắt. Dùng mỗi khi sửa/thêm lệnh PCCC_*, gặp lỗi plugin (eWrongDatabase, đếm sai, chữ lệch), cần chạy thử bản vẽ mẫu, hoặc người dùng nói "chạy thử plugin", "test CAD", "kiểm tra lệnh AutoCAD", kể cả khi AutoCAD đang mở trên máy.
---

# Kiểm thử plugin AutoCAD bằng accoreconsole
Đây cũng là thẻ của MODULE CAD: `07_CAD/05_NEN_TANG/cad/Lenh.cs` (khởi động, `DS_LENH`, hàm dùng chung); lệnh của từng tính năng ở `NN_*/cad/` (bảng ở `07_CAD/README.md`); `07_CAD/build.bat`, `07_CAD/04_KIEM_THU/chay_thu.ps1`,
`07_CAD/TKPCCC.bundle/PackageContents.xml`, `07_CAD/15_THU_VIEN_BLOCK/01_PCCC/PCCC_Blocks.dwg` + `block_alias.json` (người dùng sửa, có commit).

**MCP CAD (làm 2026-11-10, ROADMAP Pha 6; khi VẼ thì dùng skill `tkpccc-ve-cad`):** AI ↔ `07_CAD/18_MCP/TKPCCC.Mcp.exe` (`07_CAD/06_VE_TU_DONG_AI/mcp/Mcp.cs`, C#, stdio)
↔ hàng đợi file `%LOCALAPPDATA%\TKPCCC\cad` (`07_CAD/05_NEN_TANG/chung/HangDoi.cs`) ↔ `07_CAD/06_VE_TU_DONG_AI/cad/Cau.cs` (timer trên luồng chính, chỉ bật trong acad.exe;
cần thêm tham chiếu `System.Windows.Forms` của .NET, không phải `acmgd`) ↔ lệnh `PCCC_SPEC` (`07_CAD/06_VE_TU_DONG_AI/cad/Spec.cs`; từ vựng `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`).
Thêm thao tác spec: hàm `Op...` + 1 dòng trong `MotOp` + 1 dòng trong `TU_VUNG.md` + 1 dòng kiểm trong `07_CAD/04_KIEM_THU/chay_thu.ps1`.
Kiểm máy chủ MCP không cần mở AutoCAD: `07_CAD\04_KIEM_THU\thu_mcp.ps1`. Tiến độ và việc để lại của CAD: `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`, `07_CAD/00_QUAN_LY_DU_AN/KE_HOACH.md`.
Plugin vẫn theo ràng buộc C# 5 dưới đây.

AutoCAD 2021 có `accoreconsole.exe` (AutoCAD không giao diện): nạp được DLL .NET, chạy file kịch bản `.scr`, in ra dòng lệnh.
Nhờ vậy kiểm thử được plugin mà không đụng AutoCAD người dùng đang mở và không cần họ thao tác.

## Làm nhanh
- Kiểm thử hồi quy có sẵn (build ra thư mục tạm + kịch bản mẫu + kiểm số đếm):
  `powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\chay_thu.ps1` → không thêm lỗi so với lần chạy mới nhất ghi trong `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`.
- Cả máy mỗi lúc MỘT accoreconsole (khoá `Global\TKPCCC_ACAD`). `chay_thu.ps1 -Chi …`, `boc.ps1`, `nap.ps1`, `dung_thu_vien.ps1` tự giữ khoá, gọi thẳng; cả bộ `chay_thu.ps1`, `thu_mcp.ps1`, `thu_cad_tinh.ps1`, `chay_spec.ps1` thì bọc:
  `powershell -ExecutionPolicy Bypass -File 07_CAD\.claude\skills\tkpccc-cad-console\scripts\khoa.ps1 -Tep <kịch bản .ps1> -Doi "<đối số>"`. Bọc nhầm `-Chi` là tự khoá nhau.
- Build vào bundle thật: `07_CAD\build.bat` (chạy được khi AutoCAD đang mở: đổi tên DLL cũ thành `*.dll.cu*` vì Windows cho đổi tên
  DLL đang nạp nhưng không cho ghi đè; người dùng tắt hẳn AutoCAD rồi mở lại để nạp bản mới). Build xong tự cập nhật bản AutoCAD đang tự nạp (`cai_dat.bat /lai`).
  Sửa `cai_dat.bat`, `cai_dat.ps1` thì chạy `07_CAD\04_KIEM_THU\thu_cai_dat.ps1` (≈ 20 giây, không đụng plugin đang dùng).
- Thử trên AutoCAD có giao diện (bảng `PCCC_BLOCK`, cầu nối + máy chủ MCP thật, `-PLOT`, `-PDFIMPORT`): `powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_gui.ps1`
  sau `07_CAD\build.bat`. Script tự mở một AutoCAD, tự tắt, dùng thư mục tạm; từ chối chạy khi đang có AutoCAD mở.
- Sửa tính năng nào vào thư mục nào: bảng ở `07_CAD/README.md`. Bảng `PCCC_BLOCK`: phần xử lý bản vẽ ở `07_CAD/15_THU_VIEN_BLOCK/cad/Block.cs`.
- Đổi hình ký hiệu hoặc thêm mã trong `vat_tu.json`: sửa `scripts/ve_hinh.py` của skill này, chạy `python ve_hinh.py <ảnh nháp> ghi`, rồi `scripts/dung_thu_vien.ps1 -Dll <thư mục có TKPCCC.Cad.dll>` (1–2 phút, bản nháp ở ổ C,
  báo `DAT` mới chép `<Ra>\moi\PCCC_Blocks.dwg` vào `07_CAD/15_THU_VIEN_BLOCK/01_PCCC/`). Chạy `PCCC_LIB` trần không đủ: lệnh đó chỉ vẽ lại block còn là vòng tròn mặc định, không đổi block đã có hình.
- Mã có hình riêng cho sơ đồ (đầu phun): thêm khoá `<mã>_SD` trong `ve_hinh.py`; `ThuVien.cs` tạo block cùng tên với `MA_VT` là mã gốc, `SoDo.cs` tự lấy. Ký hiệu chú thích không đếm: `"chu_thich": true` trong `vat_tu.json`. Hình gốc ở chân chạm ống thì ghi vào `NEO` của `ve_hinh.py`.
- Xem bản vẽ kết quả bằng mắt: `powershell -ExecutionPolicy Bypass -File 07_CAD\.claude\skills\tkpccc-cad-console\scripts\in_png.ps1 <ban_ve.dwg> <ra.png>`
  rồi đọc ảnh PNG (Read). Dùng để kiểm hình block, chữ căn giữa, bảng, màu layer — những thứ đọc dòng lệnh không thấy.

## Ràng buộc biên dịch (vì sao)
- `csc.exe` của .NET Framework (`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319`) chỉ hiểu **C# 5**: không `$"..."`, `?.`, `nameof`,
  `out var`, `=>` cho thuộc tính, `default` không kiểu. Máy không có .NET SDK.
- Chỉ tham chiếu `acdbmgd.dll` + `accoremgd.dll`, dùng `Autodesk.AutoCAD.ApplicationServices.Core.Application`. Tham chiếu `acmgd.dll`
  (lớp giao diện) thì accoreconsole không nạp được.
- `/codepage:65001` vì mã nguồn có tiếng Việt. Gọi `Exception` phải ghi rõ `System.Exception` (trùng tên với `Autodesk.AutoCAD.Runtime`).

## Viết kịch bản .scr (dễ sai nhất)
Mỗi dòng = một câu trả lời cho một dấu nhắc; dòng trống = Enter. Sai một dấu nhắc là các dòng sau lệch hết, console có thể quay vòng
mãi ⇒ **luôn chạy với giới hạn thời gian** (`$p.WaitForExit(180000)`, quá giờ thì `Stop-Process`), bật `07_CAD/04_KIEM_THU/canh_may.ps1` ngay sau khi tạo thư mục thử (câu lệnh ở đầu file),
vì kịch bản kẹt ở chỗ hỏi điểm làm hết RAM trước khi hết giờ (sập máy 23/12), và đọc log để tìm dấu nhắc lệch. Mỗi lúc một accoreconsole trên cả máy.
accoreconsole sập thì AutoCAD bung bảng "AutoCAD Error Report" lên màn hình người dùng: `canh_may.ps1` tự đóng, không gửi báo cáo (người dùng dặn 26/12). Script đã có cách chặn kẹt riêng thì gọi với `-ChiDongBang`.
Để khỏi sập: đừng chạy bộ thử bóc khối lượng (`thu_kl.ps1`, `thu_kl_mau.ps1`) thẳng trên cây Google Drive. Đo 26/12 ở hai phiên: chạy tại chỗ lần nào cũng sập ở kịch bản `block`, chạy từ bản `git archive HEAD 07_CAD 03_DU_LIEU` giải ra ổ C thì đạt hết. Chưa tìm nguyên nhân.
- `MINSERT`: tên, điểm, tỉ lệ X, **tỉ lệ Y (dòng trống = theo X)**, góc, số hàng, số cột, khoảng hàng, khoảng cột.
- `TEXT` trong console kết thúc ngay sau 1 dòng chữ: KHÔNG thêm dòng trống (dòng trống sẽ lặp lại lệnh TEXT).
- Chọn đối tượng: console không chọn được bằng toạ độ điểm (`Nothing Selected`); dùng `L` (đối tượng vừa tạo), `W x1,y1 x2,y2`, hoặc Enter
  khi lệnh có nhánh "Enter = cả model space".
- Lưu bản vẽ (`_.SAVEAS 2018 "<tạm>\x.dwg"`) TRƯỚC `PCCC_BOC`: runner tắt thì plugin ghi `<bản vẽ>_KL.json` cạnh DWG; bản vẽ chưa lưu thì
  file rơi vào Documents của người dùng.
- Đặt `-WorkingDirectory` của accoreconsole vào thư mục tạm: lệnh PLOT ghi `plot.log` vào thư mục làm việc.

## Đọc kết quả
- Output dạng UTF-16LE: `(Get-Content -Raw -Encoding Unicode <tệp>) -replace "`0",""`; trong `chay_thu.ps1` dùng hàm `DocRa`. Không dùng `[IO.File]::ReadAllBytes`: vỏ `VoAcad` bị tắt thì accoreconsole thật
  còn giữ tệp 36–80 ms, lệnh đó báo lỗi và ngắt cả bộ (30/12).
- Số âm viết trần làm đối số hàm PowerShell là chuỗi (`"-2100" + 1000` ra `-21001000`): hàm vẽ hình thử phải khai `[int]`, `[double]` ở tham số.
- Lỗi plugin hiện dạng `[TKPCCC] Lỗi: ...` (mọi lệnh bọc `Chay(...)`). Tìm theo `Command: PCCC_<tên>` chứ không theo `PCCC_<tên>` trần
  (thông báo cũng có thể chứa tên lệnh).
- PowerShell không phân biệt hoa thường: `$a` đè `$A` — đặt tên biến khác hẳn nhau.

## Bẫy API AutoCAD đã gặp (đã sửa, đừng tái phạm)
- Tạo đối tượng trong database phụ (thư viện block) mà `HostApplicationServices.WorkingDatabase` vẫn trỏ bản vẽ hiện hành ⇒ `eWrongDatabase`.
  Tạm đặt `WorkingDatabase = db` trong `try/finally`.
- `DBText` căn giữa trong database phụ không tự `AdjustAlignment` ⇒ chữ lệch tâm. Dùng `MText` (`Attachment = MiddleCenter`).
- `Table` kế thừa `BlockReference`: quét block phải bỏ `Table`, không thì ký hiệu trong bảng thống kê bị đếm như thiết bị.
- `PromptKeywordOptions`/`PromptStringOptions` có mặc định tự nối `[A/B] <mặc định>` vào câu nhắc: đừng tự viết lại (sẽ lặp).
- Block thư viện vẽ theo mm: chèn bằng API phải tự nhân tỉ lệ `0.001 / HeSoMet(db)` theo `INSUNITS`.
- Đối tượng bọc tạo tạm (`ObjectIdCollection`, `DBObjectCollection`, `IdMapping`, `ResultBuffer`, `DynamicBlockReferencePropertyCollection`, `Color`) phải nằm trong `using`, kể cả khi là kết quả của lời gọi khác
  (`GetXDataForApplication`, `CreateFromCurves`). Để .NET tự dọn thì nó huỷ ở luồng khác, AutoCAD sập lúc có lúc không (gốc lỗi: commit `050fd5c`). Phép canh ở nhóm `hk` của `thu_cad_tinh.ps1` báo đỏ khi thiếu, nhưng không thấy `Color` và `CreateFromCurves`.
- Font SHX (`txt.shx`) không có dấu tiếng Việt: chữ tiếng Việt dùng kiểu chữ TrueType (`PCCC_ARIAL`).

## Khi thêm lệnh mới
Thêm `[CommandMethod]` bọc `Chay(...)` ở đúng hạng mục, thêm một dòng `DS_LENH` trong `07_CAD/05_NEN_TANG/cad/Lenh.cs` (`PCCC_HELP`, ô tìm, phím tắt đọc mảng này),
khai báo trong `07_CAD/TKPCCC.bundle/PackageContents.xml`, thêm bước vào kịch bản và một dòng kiểm
(`@('regex', 'mô tả')`) trong `07_CAD/04_KIEM_THU/chay_thu.ps1`, ca mới phải đạt; cuối việc chạy cả bộ một lần, không thêm lỗi.
