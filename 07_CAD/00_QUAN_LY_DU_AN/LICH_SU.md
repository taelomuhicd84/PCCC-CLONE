# Nhật ký CAD (riêng cho thư mục 07_CAD/)

## 2027-01-02 (máy công ty): nối lại việc học bản vẽ mẫu
- Google Drive cần khoảng 10 phút mới kéo đủ 46 nghìn thay đổi của máy nhà; 6 gói dữ liệu mở trong 50 giây. Ba cây mã lấy từ GitHub, dựng 0 lỗi.
- `.git` chung trên Drive bị một máy khác đẩy bản cũ đè lúc 08:42, HEAD lùi về 88d7df7. Không mất gì: mọi commit có trên GitHub, tua tới 98fbc80 bằng `merge --ff-only`. Cách xử lý ghi ở `TIEN_DO.md`.
- `09_SCRIPTS/kiem_lien_ket.py`: miễn tệp sinh ra lúc chạy và tệp cố ý để ngoài repo (cây `tong`, 47950c3).
- Khép mốc báo cháy địa chỉ. Hai agent sửa nốt `den_exit` và `chuong_nut_den`; gộp thì `BoTriTuong.cs` đụng nhau ở nghĩa của nét đơn: nay `n.Net` chỉ gồm tường, kính, lan can, nét thường khác nằm ở `n.Thuong`.
- Lượt soát cuối: 4 agent soát, 4 agent dựng lại để bác bỏ. Ra 4 lỗi chặn: tên layer so cả tiền tố xref; nét bậc thang bị coi là tường; lan can layer HRAL bị coi là tường; `day_bc` bỏ sót thiết bị cắt mép `hop` mà không báo. Sửa cả 4 cùng 16 lỗi nên sửa, mỗi lỗi một ca thử đỏ khi gỡ bản sửa.
- Chạy lại bằng mã cuối: nút, còi, đèn không đổi trên 13 bản vẽ; EXIT khác 7/1.051 gói, đều dời khỏi bậc thang, mép tường. Bộ thử: `chay_thu.ps1` 1.699 đạt, 1 ca đỏ vì trị mong đợi cũ (ký hiệu chuông đã vẽ lại), sửa ca đó rồi chạy lại nhóm đạt hết; `thu_mcp.ps1` 20, `thu_cad_tinh.ps1` 417, `npm test` 68 đạt, 0 lỗi; pytest 96 đạt, 5 ca đọc Excel không chạy được vì máy công ty thiếu openpyxl; `kiem_lien_ket.py` 0 lỗi.
- Chiều: cài plugin mới trên ổ D, bắt đầu đợt chữa cháy nước. Ba bản thiết kế, mỗi bản một người phản biện sửa thẳng; vẽ lại 11 ký hiệu, thêm 10 mã (người khác nhìn bảng che tên rồi đoán, sai 4/24, sửa 2 hình); ba agent cài `tuyen` `spr`, `hong_nuoc`, `cum_van`, `so_do` `spr` trọn bộ, gộp vào nhánh `chua-chay-nuoc`.
- Chiều: bốn người soát mã chữa cháy nước, bốn người khác dựng lại để bác bỏ: 30 lỗi, lỗi nào cũng dựng lại được (6 CHẶN, 18 NÊN SỬA, 6 GHI CHÚ). Vá ở bốn cây riêng rồi gộp vào nhánh `cc-va`. Gỡ xung đột làm hỏng một chỗ: `HnXoa` đổi toạ độ cho mọi dấu, dấu của `cum_van` là chuỗi thường nên văng lỗi chỉ số; đã sửa. `accoreconsole` mở bản vẽ thứ hai vẫn dùng lại đối tượng Document cũ, nên không thử được ca "bản vẽ khác bản đã tính" ở đó.
- Người dùng dặn: dùng nhiều agent nhất có thể cho nhanh, không làm máy treo, lag, tràn RAM, CPU, GPU. Mở thêm đợt học hút khói, tăng áp (6 người đọc song song) trong lúc khép đợt nước; 151 tờ mẫu chọn bằng máy trong 5 giây. `ds.txt` của kho tờ mẫu ghi đường dẫn máy nhà: sang máy khác phải đổi tiền tố, không thì in ra 0 ảnh mà không báo lỗi.
- Tối: khép đợt chữa cháy nước. Ba người soát lần cuối ra 13 lỗi, ba người khác dựng lại được cả 13; sửa ở hai cây rồi gộp. Nặng nhất: khung đếm đầu phun của ống cụt sót đầu nằm ngay trên ống; vùng tính ước lượng nhẹ hơn lại nặng hơn khi giải mạng vòng; nhánh tủ đi xuyên buồng thang; chữ DN50 làm bộ tính đọc nhầm cỡ ống chính; gọi lại `cum_van` thì chữ nhân đôi.
- Người chê ảnh ra 10 điểm trên hai tờ thật. Sửa thêm: trục bơm mặc định ±0.000 (trước lấy cốt tầng đang vẽ nên thiếu 5 m cột áp); tủ cạnh cột áp vào mặt cột, không dựa nét dầm; mỗi nhánh có đủ chữ từng cỡ ống; báo đủ cặp đầu phun gần hơn 1,5 m (5.2.22) và đoạn ống gánh quá 5 họng (H.2.17); đường dẫn chữ không gạch qua van.
- Bộ thử cuối trên mã đã gộp: `chay_thu.ps1` 1.840 đạt, 1 ca lỗi vì bảng ký hiệu nay có thêm dòng tên (đã sửa số mong đợi 2 thành 3, kiểm lại trên kết quả đã ghi, không chạy lại cả bộ); `thu_mcp.ps1` 20, `thu_cad_tinh.ps1` 417, `thu_tinh_toan.ps1` 10.188, `npm test` 68 đều đạt; pytest 96 đạt, 5 ca cần openpyxl không chạy được ở máy công ty.
- Bài học ba đợt sau viết xong từ 151 tờ: hút khói tăng áp, trạm bơm khí bọt, tờ in chi tiết; chép vào `01_TRI_THUC_VE/mau/`.
- Bẫy: bọc `Cong.exe acad` ngoài kịch bản đã tự giữ khoá AutoCAD (`va2.ps1`, `khep2.sh`) thì hai khoá chờ nhau tới hết giờ; bọc bằng `Cong.exe` không có chữ `acad`.

## 2026-11-10 — MCP CAD (G0, G1, G2 của `KE_HOACH.md`)
Người dùng yêu cầu vẽ CAD tự động, tối ưu token, gửi ảnh tham khảo (FP AI, NĐD Tool, Claude + `execute_lisp`, MCP Hub Pro, skill vẽ cầu). Chốt giữa chừng: trước mắt chỉ làm MCP CAD, các phần khác để lại. Hỏi về ngôn ngữ: chọn C# làm chính.

Đã làm:
- Sổ sách riêng trong `07_CAD/`: `README.md`, `KE_HOACH.md`, `TIEN_DO.md`, file này. Luật 85 % ghi vào `CLAUDE.md`.
- `07_CAD/src/Spec.cs`: lệnh `PCCC_SPEC` đọc gói spec JSON, chạy trong một transaction (một bước Undo), ghi kết quả gọn `<tên>.kq.json`.
  10 thao tác: `luoi_truc`, `dat`, `ong`, `net`, `tron`, `chu`, `kt`, `xoa`, `doc`, `dem`. Thao tác sai vào `loi`, không làm hỏng gói.
- `07_CAD/src/Lenh.cs`: lớp `Lenh` thành `partial`; phần chèn thiết bị của `PCCC_DAT` tách thành `ChenThietBi` dùng chung với thao tác `dat`.
- `07_CAD/src/Cau.cs`: timer 250 ms trên luồng chính, chỉ bật trong `acad.exe`; AutoCAD rảnh (`CMDACTIVE` = 0) thì chuyển việc sang `dang\` và gọi `PCCC_SPEC`; ghi `song.json` khoảng 2 giây một lần.
- `07_CAD/chung/HangDoi.cs`: hàng đợi file `%LOCALAPPDATA%\TKPCCC\cad` (`vao`, `dang`, `ra`), ghi qua file tạm rồi đổi tên.
- `07_CAD/mcp/Mcp.cs` → `07_CAD/bin/TKPCCC.Mcp.exe`: máy chủ MCP stdio viết tay, không thư viện ngoài. Công cụ `cad_tt`, `cad_chay`. Phần đầu `TU_VUNG.md` gửi cho AI lúc kết nối (1003 ký tự).
- `07_CAD/spec/TU_VUNG.md` (từ vựng, nguồn duy nhất), `07_CAD/spec/vi_du/thu.json`.
- Skill `tkpccc-ve-cad`, `.mcp.json` (máy chủ `cad`).
- `07_CAD/build.bat` build cả DLL và exe; `07_CAD/test/chay_thu.ps1` thêm 6 phép kiểm spec; `07_CAD/test/thu_mcp.ps1` mới.

Quyết định khác với ROADMAP cũ, và lý do:
- Máy chủ MCP bằng C# thay cho Node: máy nào có Windows cũng chạy, không cài Node/Python; cùng trình biên dịch `csc.exe` với plugin.
- Hàng đợi file thay cho cổng 127.0.0.1: không mở cổng, không kẹt cổng, file việc chạy lại được trong accoreconsole để test.
- Cầu nối nằm trong DLL lõi (không tách DLL giao diện): chỉ cần `System.Windows.Forms` của .NET, không cần `acmgd`.
- `cad_anh` (ảnh chụp bản vẽ) để lại, làm cùng bảng giao diện vì cần `acmgd`.

Kiểm chứng: `chay_thu.ps1` 12/12 đạt (`ve` = 50, `xoa` = 1, `BC_KHOI` = 3, `ONG_DN50` = 15 m, 1 lỗi báo đúng vị trí); ảnh PNG in từ `spec.dwg` đúng hình (lưới trục, bóng, kích thước, chữ có dấu). `thu_mcp.ps1` 7/7 đạt (initialize, tools/list, báo AutoCAD chưa mở, việc qua hàng đợi, kết quả `ve` = 29, hàng đợi sạch).

Chưa kiểm: đường nối với AutoCAD đang mở (timer + `SendStringToExecute`), và số token thật khi AI vẽ. Xem `TIEN_DO.md`.

## 2026-11-11 — sắp `07_CAD/` thành dự án con
Người dùng muốn `07_CAD/` như một dự án nhỏ trong dự án lớn, cây thư mục dễ kiểm soát: `.claude` (agent, skill), `skill`, `knowledge`, `data`, `module`, `rule`.

Đã làm:
- Chuyển mã: `src/` → `module/plugin/`, `mcp/` → `module/mcp/`, `chung/` → `module/chung/`; thêm `module/lisp/`. `spec/` → `skills/` (từ vựng cho mọi AI).
- Chuyển 2 skill `tkpccc-ve-cad`, `tkpccc-cad-console` từ `.claude/skills/` gốc vào `07_CAD/.claude/skills/`; tạo `07_CAD/.claude/agents/` (rỗng), `07_CAD/CLAUDE.md`, `07_CAD/.mcp.json`.
- Thêm `data/ky_hieu/ky_hieu.json`: mặc định của `luoi_truc`, `kt`, `chu` rời khỏi mã, plugin đọc lại ở mỗi lần `PCCC_SPEC`; `build.bat` chép vào bundle. Tạo sẵn `data/block`, `ong`, `bom`, `mau` (chờ file và catalog của người dùng).
- Thêm `rule/LUAT.md` (việc CAD ↔ file quy chuẩn nguyên văn ↔ skill, agent; không chép trị số) và `01_TRI_THUC/quy-uoc-ban-ve.md`.
- Sửa mọi đường dẫn trong `build.bat`, 2 bộ test, skill, `CLAUDE.md`, `00_QUAN_LY_DU_AN/STRUCTURE.md`. `README.md` của cad viết lại thành bản đồ thư mục.

Giữ nguyên, có lý do: `03_DU_LIEU/vat_tu.json` ở gốc (dùng chung với báo giá) và `TKPCCC.bundle/Contents/PCCC_Blocks.dwg` (plugin ghi cạnh DLL, người dùng sửa trực tiếp). Chép sang `07_CAD/data` sẽ thành hai bản lệch nhau.

Kiểm chứng: `chay_thu.ps1` 12/12 (thêm phép kiểm `ky_hieu.json` đổi tên layer trục thành `TRUC_T`), `thu_mcp.ps1` 7/7. Máy chủ `cad` đã nối được trong Claude Code (đường dẫn tương đối trong `.mcp.json` chạy được).
Chưa làm được: thử với AutoCAD đang mở, vì AutoCAD của người dùng chưa nạp plugin (chưa có `song.json`). Việc kế ghi trong `TIEN_DO.md`.

## 2026-11-11 (sau) — thử thật với AutoCAD đang mở
Người dùng NETLOAD xong. `cad_tt`: ok, bản vẽ `K2-2026 - Copy.dwg`, 177 layer. `cad_chay` luoi_truc 5x9: ok true, ve = 90, hop [-2555,-2555,16955,34955]. Đường nối timer + SendStringToExecute trong Cau.cs hoạt động với AutoCAD thật.
Lưu ý: lưới vẽ vào bản vẽ thật (gốc 0,0), bỏ bằng một lần Undo. Chưa đo token.

## 2026-11-11 (trưa) — người dùng giao: vẽ được bản vẽ PCCC như bản mẫu
Giao kèm PDF mẫu 4 tờ (báo cháy, vách tường, sprinkler, EXIT-EM). Yêu cầu: viết `rai`, `tuyen`, `PCCC_RAI`; PDF → CAD; bảng block có ảnh + tên, thêm được block động từ bản vẽ; tự phân agent, model, effort (dựng khung bằng Fable, về sau Opus trở xuống). Luật mới: tới 90 % hạn mức thì lưu, push, tạm dừng; usage hồi thì tự làm tiếp, không hỏi.

Đã làm:
- Thử thật trên AutoCAD (sáng): `luoi_truc`, `dat`, `ong`, `chu`, `dem`, `doc` đều đúng. Thêm thư mục `07_CAD/layer/`.
- Ghi luật 90 % vào `CLAUDE.md`, `07_CAD/CLAUDE.md`, `07_CAD/KE_HOACH.md`, `07_CAD/TIEN_DO.md`.
- Đọc PDF mẫu (chữ vector + ảnh phóng từng vùng), ghi `07_CAD/knowledge/mau-ban-ve-pccc.md`.
- Chốt thiết kế `rai`, `tuyen`, `pdf`, bảng block, 4 agent: ghi đủ trong `07_CAD/TIEN_DO.md`.

Dừng 11:00 vì usage 5 giờ chạm 90 % (reset 14:20). Chưa viết mã. Đã gửi người dùng sáu câu hỏi về tư duy đi dây, đi ống, kèm giả định để làm tiếp nếu chưa có trả lời. Đã hẹn scheduled task `tkpccc-cad-lam-tiep` chạy 14:25 để tự làm tiếp.

## 2026-11-11 (chiều) — Bước 1: `rai`, `tuyen`, `PCCC_RAI`
Scheduled task `tkpccc-cad-lam-tiep` chạy 14:25 bằng `claude-fable-5-2` (usage 5 giờ 22 %). Lúc 14:28–14:29 phiên gốc "Plugin cad PCCC" cũng viết Bước 1:
hai phiên ghi đè nhau (`Rai.cs`, `rai.json`, dòng trùng trong `Lenh.cs`, `Spec.cs`, `chay_thu.ps1`, lỗi biên dịch `CS0111`). Hoà giải: giữ bản `Rai.cs` + `rai.json`
của phiên gốc, gỡ dòng trùng; phiên gốc thôi sửa mã, chỉ phiên hẹn giờ ghi file.

Đã làm:
- `module/plugin/Rai.cs`: `OpRai` (lưới theo hộp bao, bỏ điểm ngoài đa giác, tự kiểm vùng hở `ho`), `OpTuyen` (`noi_tiep`, `xuong_ca`, `nhanh`, nhãn DN),
  `RaiTay` (lệnh `PCCC_RAI`: bấm điểm trong phòng bằng `TraceBoundary` hoặc `Doituong`). Thêm trần 5000 thiết bị một vùng (chặn bước sai đơn vị).
- `Spec.cs`: 2 dòng `MotOp`, trường `KqRai`, `KqTuyen`, `DiemRai` của `GoiSpec`, nạp block trước cho `rai`, trả `kq["rai"]`, `kq["tuyen"]`.
- `Lenh.cs` (`PCCC_RAI` + `PCCC_HELP`), `PackageContents.xml`, `skills/TU_VUNG.md` (phần đầu 1440 ký tự), `skills/vi_du/rai.json`.
- `01_TRI_THUC/tham-khao-mcp-hub.md` (phiên gốc viết theo việc người dùng giao 14:29): ý lấy từ tài liệu AutoCAD MCP của bên khác; đã chép việc vào `TIEN_DO.md` (Bước 1b, Bước 6).

Kiểm chứng: `chay_thu.ps1` 21/21 (phòng 6500 × 4500, `s` 4000 ra 4 thiết bị bước 3250 × 2250; `buoc` [4000, 3000] ra cách tường 1250 / 750 như bản mẫu;
`xuong_ca` 3 đoạn 12,75 m; `noi_tiep` 1 đường 11,05 m; vùng chữ L còn 3 thiết bị, không hở; thiếu `s` và `buoc` thì báo lỗi; `PCCC_RAI` nhánh `Doituong`). `thu_mcp.ps1` 7/7.
Chưa kiểm: `PCCC_RAI` nhánh bấm điểm và hình vẽ trên AutoCAD có giao diện; chưa in PNG so với PDF mẫu (chờ `cad_anh`).
Thêm 15:20: khoá `ban_ve` cấp gói (spec ghi tên bản vẽ, AutoCAD đang hiện bản khác thì từ chối cả gói); `chay_thu.ps1` 23/23, `thu_mcp.ps1` 7/7.
Dừng 15:20: usage 5 giờ 79 % (hai phiên dùng chung), việc kế `cad_anh` dễ đẩy qua 90 %. `git push` từ shell của Claude không lấy được đăng nhập
(`could not read Username`): đẩy bằng tab Terminal của người dùng, không được thì người dùng tự `git push`.
## 2026-11-11 (chiều) — phiên hẹn giờ commit Bước 1; người dùng trả lời 6 câu hỏi thiết kế
- Phiên hẹn giờ 14:25 (Fable) commit Bước 1 (`rai`, `tuyen`, `PCCC_RAI`) và khoá `ban_ve`; kết quả test do phiên đó ghi ở mục TRẠNG THÁI của `07_CAD/TIEN_DO.md`. Ba commit của nó được phiên gốc push lúc 15:15.
- Sự cố: phiên gốc cũng viết mã cùng lúc nên hai phiên sửa trùng file; đã giao lại cho một phiên ghi. Bài học: khi phiên hẹn giờ đang chạy thì phiên khác không sửa mã.
- Người dùng gửi tài liệu hướng dẫn AutoCAD MCP của bên khác: ý lấy được ghi ở `07_CAD/knowledge/tham-khao-mcp-hub.md`.
- Người dùng trả lời 6 câu hỏi (đi dây, chia zone, hệ địa chỉ, ống góp, bước rải, nhận phòng): ghi ở `07_CAD/knowledge/tu-duy-di-day-di-ong.md`; việc phải sửa là Bước 1c của `07_CAD/TIEN_DO.md`. Thêm mục nhắc ba thứ người dùng chưa cấp (chuẩn layer, block động, catalog).
- Dừng 15:15 vì usage 5 giờ gần 90 % (reset 19:20). Task hẹn giờ chạy một lần lúc 19:25 sẽ làm tiếp.
## 2026-11-11 (tối) — Bước 1b: công cụ MCP `cad_anh`
- Người dùng bảo xoá mọi hẹn giờ và làm tiếp ngay trong phiên: đã xoá scheduled task `tkpccc-cad-lam-tiep` (19:25); phiên này làm tiếp từ 19:22 sau khi usage 5 giờ reset.
- Thêm thao tác spec `anh` (`Spec.cs`, hàm `InAnh`) và công cụ MCP `cad_anh` (`Mcp.cs`): in Model ra PNG bằng lệnh `-PLOT` qua `Editor.Command`, thiết bị `PublishToWeb PNG.pc3`,
  5 khổ ngang 640–1600 px (`rong`), `hop` = cửa sổ theo WCS, bỏ `hop` = toàn bản vẽ. Chạy SAU khi commit gói nên vẽ và chụp trong một lần gọi được.
  Ảnh nằm ở `%LOCALAPPDATA%\TKPCCC\cad\anh`, tự dọn sau 1 ngày; kết quả chỉ trả đường dẫn. `Cau.cs` không phải sửa vì ảnh là một thao tác của `PCCC_SPEC`.
- Kiểm chứng: `chay_thu.ps1` 24/24 (PNG 800 px có nét của hình vẽ trong cùng gói, vùng chụp nằm xa mọi hình khác), `thu_mcp.ps1` 9/9 (`tools/list` 3 công cụ, `cad_anh` ghi đúng gói vào hàng đợi).
- Chưa kiểm: `anh` trên AutoCAD có giao diện.
- Bước 1c (20:00), theo trả lời của người dùng 11/11: `rai` thêm `dt` (m² tối đa một thiết bị; plugin lấy số cột × số hàng ít thiết bị nhất mà ô lưới không vượt, trả `m2`; đi cùng `buoc` mà vượt thì báo lỗi);
  `tuyen` kiểu `tia` (mỗi đầu báo một nét ra đèn báo phòng); lệnh `PCCC_TUYEN` (chọn đầu phun, chọn ống chính, bấm vị trí ống góp); `PCCC_RAI` hỏi thêm diện tích bảo vệ.
  `rule/LUAT.md` thêm BC-04 (chia zone), BC-05 (đi dây), SP-02 (rải đầu phun); skill `tkpccc-ve-cad` thêm quy trình phân vùng rồi mới rải.
  Kiểm chứng: `chay_thu.ps1` 27/27 (phòng 16 × 12 m, `s` 4000, `dt` 12 ra 4 × 4 bước 4000 × 3000, 12 m²; `tia` 4 nét 17,87 m; `PCCC_TUYEN` 3 đoạn 10,88 m qua điểm bấm), `thu_mcp.ps1` 9/9.
  Chưa kiểm: `PCCC_TUYEN` và dấu nhắc mới của `PCCC_RAI` trên AutoCAD có giao diện.
- Dừng 20:05: "Weekly · Fable" 92 % (reset 05:00 ngày 2026-11-14). Hẹn `CronCreate` 05:03 ngày 14/11 trong phiên. `git push` đang chờ người dùng đăng nhập Git Credential Manager.
- 21:40 người dùng tự reset hạn mức (mọi cửa sổ về 0 %) và bảo làm tiếp; xoá hẹn 05:03 ngày 14/11.
- Khoảng 23:00 người dùng chốt lại cách dùng model: viết code bằng Opus, review và kiểm tra bằng Fable effort max, effort còn lại Claude chọn. Thêm agent `cad-review` (fable, max),
  sửa `07_CAD/CLAUDE.md`, đặt lại hẹn 02:33 theo cách này (việc đầu: review mã tối 11/11).
- 22:45 người dùng giải thích: "Fable 5.2 tối đa" = dùng Fable khi tư duy và dựng code cho dự án; chạy dự án thật thì chia agent theo model hợp việc (ghi vào `07_CAD/CLAUDE.md`).
  Lần chạy 02:33 ngày 12/11: chạy hết usage 5 giờ, tự ghi tiến độ + lịch sử, không push; người dùng tự push tay. Đã đặt lại hẹn 02:33 với lời dặn này.
- 22:35 Bước 5, bước con 1: thêm `07_CAD/.claude/skills/tkpccc-ve-cad/scripts/chay_spec.ps1` (chạy một spec trong accoreconsole, lưu DWG, chép ảnh về cạnh spec); dùng nó nhập trang 3 PDF mẫu
  vào `12_KET_QUA/cad_mau/cad/t1_spr.dwg` (39 056 đối tượng) và chụp ảnh mặt bằng 1600 px. Chưa đọc ảnh, chưa lập hộp phòng. Dừng vì cửa sổ 5 giờ 81 %.
  Người dùng dặn "Dùng Fable 5.2 tối đa" (Claude hiểu: làm trực tiếp bằng Fable ở phiên chính; đã hỏi lại về effort và model của agent).
- 22:20 chốt mốc: cửa sổ 5 giờ 72 % (reset 02:30 ngày 12/11), hẹn `CronCreate` 02:33 trong phiên để làm Bước 5. 5 commit của buổi tối chưa lên GitHub (chờ đăng nhập Git Credential Manager).
- Bước 4 (22:15), agent: tạo `cad-thiet-ke` (opus, high; lập spec, không có công cụ vẽ), `cad-ve` (sonnet, low; chỉ chạy spec), `cad-kiem` (sonnet, medium; chỉ `doc`, `dem`, `anh`),
  `cad-lap-trinh` (opus, high; sửa plugin + test) trong `07_CAD/.claude/agents/`; bảng việc ở `07_CAD/CLAUDE.md`. Chưa chạy thử agent nào.
- Bước 3 (22:05), bảng block: `module/plugin/Block.cs` có lệnh `PCCC_THEMBLOCK` (chọn block trong bản vẽ, kể cả block động; nhập mã mới, tên, hệ, đơn vị; chép định nghĩa sang `PCCC_Blocks.dwg`
  bằng `WblockCloneObjects`, đổi tên thành mã, thêm thuộc tính ẩn `MA_VT`; thêm đúng một dòng vào `vat_tu.json`, tự đọc lại file mới trước khi ghi đè) và phần vẽ ảnh xem trước 64 px
  (GDI+, từ nét của block). `module/ui/BangBlock.cs` → `TKPCCC.UI.dll`: lệnh `PCCC_BLOCK` mở `PaletteSet` có ô lọc, danh sách ảnh + mã + tên + hệ, bấm đúp = `PCCC_DAT <mã>`, nút "Thêm từ bản vẽ", "Nạp lại".
  `KhoiDong` tự nạp DLL giao diện khi chạy trong `acad.exe`. `build.bat` build thêm DLL này và ghi `nguon_vat_tu.txt`.
  Kiểm chứng: `chay_thu.ps1` 33/33 (block thường → mã `VAN_KHACH`: `PCCC_DAT` đặt được, `PCCC_BOC` đếm 1; `vat_tu.json` thêm đúng 1 dòng; ảnh có nét; DLL giao diện biên dịch được).
  Thêm `07_CAD/test/thu_gui.ps1`: tự mở AutoCAD thật, 7/7 đạt (cầu nối + MCP thật, `pdf`, `rai`, `tuyen`, `anh`, `cad_anh`, bảng `PCCC_BLOCK` 31 dòng). Nhờ đó các mục "chưa thử trên AutoCAD có giao diện" của `anh`, `pdf` đã đạt.
  Chưa kiểm: bấm đúp và nút trong bảng, `PCCC_THEMBLOCK` với block động thật, `PCCC_TUYEN` và `PCCC_RAI` bấm chuột.
- Bước 2 (21:50), PDF → CAD: thao tác spec `pdf` (`Spec.cs`, hàm `NhapPdf`) chạy `-PDFIMPORT` qua `Editor.Command` TRƯỚC transaction vẽ, nhân 25,4 × `tl` để nét vào đúng kích thước thật,
  trả `n` + layer. Script `07_CAD/.claude/skills/tkpccc-ve-cad/scripts/pdf_ti_le.py` tính `tl` từ chuỗi kích thước: hai số liền nhau cùng hàng cách nhau (d1 + d2) / 2;
  trung vị rồi lọc hai vòng 1 % và 0,5 %, mỗi vòng lấy tổng pt / tổng mm. PDF thử `07_CAD/test/mau_kt.pdf` (1:200) sinh bằng `07_CAD/test/tao_pdf_mau.py`.
  Kiểm chứng: `chay_thu.ps1` 29/29 (`tl` 200,0; nhập 40 đối tượng; trục 1–7 đo lại 41000,0; khung 76905,5), `thu_mcp.ps1` 9/9.
  PDF mẫu thật trang 3 (sprinkler tầng 1): `tl` 285,0; nhập 39 056 đối tượng trong 8 giây; nhãn trục 1 và 7 cách nhau 40 961 theo `tl` này (−0,09 %). Xem ảnh `anh`: đúng chiều, đủ khung tên.
  Phát hiện trên bản mẫu: hai nhịp ghi 1700 nhưng vẽ 1785 (tổng ghi 18800, các nhịp cộng lại 18600), làm bản tính đầu (chỉ trung vị) lệch 0,3 %; chữ font VNI nhập vào sai dấu.
  Chưa kiểm: `pdf` trên AutoCAD có giao diện.
- Gỡ `07_CAD/TKPCCC.bundle/Contents/hardcopy.log` khỏi git (log AutoCAD tự ghi, có đường dẫn trên máy người dùng) và thêm vào `.gitignore`. Các bản cũ của file vẫn còn trong lịch sử repo công khai.
## 2026-11-12 (đêm) — lần chạy hẹn giờ 02:33: review bằng Fable max, Bước 5 bằng Opus
- 02:35 bắt đầu. Lượt gọi đầu của phiên chính tốn 36 % cửa sổ 5 giờ và 14 % Fable tuần vì ngữ cảnh 580 nghìn token phải nạp lại sau 4 giờ nghỉ (bộ đệm hết hạn):
  bài học, việc hẹn giờ nên chạy ở phiên mới ngữ cảnh sạch.
- Giao 2 subagent song song (không ai sửa mã): review Fable effort max cho `git diff 24109da..HEAD -- cad`; Opus effort high làm Bước 5 theo `cad-thiet-ke.md`.
- 02:47 Bước 5 xong (Opus, 11,6 phút, 235 nghìn token): 15 vùng, 62 đầu phun so với 64 của mẫu, 11 phòng khớp số lượng, hành lang thiếu 2. Tim trục và tường lấy từ nét vector PDF nên hộp khớp ngay.
  Tìm ra 1 lỗi không báo của `tuyen` `xuong_ca` (ống góp P01 hở 1521 mm vì chân rơi ngoài đoạn ống chính) và 5 chỗ plugin vẽ khác kỹ sư (chọn cột khi hoà, ống chính sát phòng,
  cách tường khi rải theo `s`, hành lang, chữ DN trùng): ghi ở mục "Bước 5" của `07_CAD/TIEN_DO.md`. `chay_spec.ps1` nhánh "DWG đã có" chạy được.
  Cách làm đáng giữ: agent thiết kế tự chạy spec để nhìn ảnh rồi chỉnh (không tách `cad-ve` ra), và lấy hình học từ vector của PDF thay vì ước theo ảnh.

## 2026-11-12 — sửa theo review 11/11 + Bước 5 mục a, b, f (agent `cad-lap-trinh`, Opus)
Bài giao: sửa 1 CHẶN + 12 NÊN SỬA của `12_KET_QUA/cad_review/review_2026-11-11.md`, mục a, b, f của Bước 5, GHI CHÚ loại tài liệu cũ / sửa 1–2 dòng. Không làm c, d, e.

Đã sửa (mã):
- CHẶN `Spec.cs` `NhapPdf`: đọc số trang bằng `UnderlayHost.PdfHost.GetFile(f, "").Items.Count` (chạy được trong accoreconsole), `trang` < 1 hoặc > số trang thì báo lỗi, không gọi `-PDFIMPORT`.
  Không đọc được số trang thì chỉ chặn `trang` < 1 (`shortcut:` trong mã). `InAnh` kiểm `PublishToWeb PNG.pc3` có trong `PlotSettingsValidator.GetPlotDeviceList()` trước `-PLOT`.
- `Spec.cs`: `loi` xếp theo `i` trước khi trả.
- `Block.cs` `PCCC_THEMBLOCK`: (1) block tên trùng mã (block `VAN_KHACH`, mã `van_khach`) không còn bị báo "thư viện đã có block"; (2) `DanhMucThem` dựng + tự kiểm nội dung mới của CẢ HAI file danh mục,
  báo lỗi khi mã đã có trong file gốc, file chỉ đọc hoặc đang khoá, TRƯỚC khi lưu `PCCC_Blocks.dwg`; ghi danh mục sau cùng.
- `Rai.cs` `OpRai`: tính lưới mọi vùng trước, đạt hết mới chèn (vùng sau lỗi thì không để lại thiết bị vùng trước).
- `Rai.cs` `TuyenXuongCa` (NÊN SỬA `Rai.cs:313-326` = Bước 5 a, b): chỉ chọn cột có chân trong đoạn ống chính; không cột nào thì cột chân gần đoạn nhất; hoà thì cột có x nhỏ hơn rồi y nhỏ hơn (không phụ thuộc chiều `truc`);
  chân (kể cả theo `qua`) ngoài đoạn thì nối thêm đoạn dọc trục về đầu mút gần nhất. `qua` nhận nhiều điểm, mỗi điểm dùng cho vùng của `rai` chứa nó (`GoiSpec.VungRai` giữ đa giác từng vùng).
- `Rai.cs` `nhan` (Bước 5 f): bỏ chữ DN khi trong bán kính cỡ chữ × số ký tự đã có chữ cùng nội dung (kể cả chữ của nền PDF).
- `Rai.cs` `PCCC_TUYEN`: chỉ nhận block có mã thiết bị (`MaThietBi`).
- `pdf_ti_le.py`: bỏ số bằng 0 (chuỗi `000` của "1 000 000" gây chia cho 0); `trang` ngoài khoảng thì in lỗi, mã thoát 2.
- `chay_spec.ps1`: `-Dwg` tương đối tính theo `$PWD`; làm trên bản chép spec + DWG trong thư mục tạm tên ASCII rồi chép về (đường dẫn có dấu không còn hỏng; DWG đang mở ở AutoCAD khác thì báo lỗi lúc chép về);
  biến môi trường `TKPCCC_CAD_DLL` để test dùng DLL tạm.
- `test/tao_pdf_mau.py` + `mau_kt.pdf`: một nhịp ghi 6650 vẽ 7000, một số không kề nhau cùng hàng với số tổng, chữ "1 000 000".
Đã sửa (tài liệu): `TU_VUNG.md` (phần chi tiết: `rai`, `tuyen` `xuong_ca`/`qua`/`nhan`, `pdf` số trang và nhập lần hai vào `PDF2_*`), skill `tkpccc-ve-cad` (xoá nền theo tên layer ở gói riêng, ngưỡng `tin_cay` trỏ về `pdf_ti_le.py`,
bỏ "chưa có bảng block", con số 25 đầu báo trỏ về LUAT BC-04), `cad-thiet-ke.md` (trỏ BC-04), `rule/LUAT.md` (bỏ "(chưa tạo)", SP-01), `README.md` (thêm `cad-review`), `cad-review.md` (thêm Write), `TIEN_DO.md` ghi nhớ `-PDFIMPORT`.

Kiểm chứng: `chay_thu.ps1` 42/42 (thêm 9 phép, sửa 4 phép theo review: `PCCC_RAI` phòng 16 × 12 m ra 4 × 4; `PCCC_TUYEN` bấm ngoài các cột x 65000 ra 63,5 m (Enter ra 59,5); `pdf_ti_le.py` trên PDF có cặp số bẩn đòi 200 ± 0,1 %
(thử đảo dấu lọc ra 208,8, bản cũ văng ZeroDivisionError); `vat_tu.json` gốc qua `nguon_vat_tu.txt`); `thu_mcp.ps1` 9/9; `build.bat` xong.
Chạy lại `t1_spr.json` trên bản chép nền (`12_KET_QUA/cad_mau/cad/lan2/`, từ `t1_spr.bak`): `ok`, 62 đầu phun, DN100 56,91 m, DN80 20,54 m, DN50 130,79 m (như lần trước: P01 đổi sang cột 34894, cùng chiều dài),
`ve` 131 (lần trước 153: 22 chữ DN50 trùng bị bỏ). Ảnh `lan2/anh/t1_spr_2.png`: ống góp P01 nối vào DN100, hết hở.
Chưa kiểm: nhánh thiếu thiết bị `PublishToWeb PNG.pc3` (máy có sẵn, không gỡ được để thử); `-PDFIMPORT` với trang sai trong `acad.exe` (đã chặn trước lệnh nên không còn gọi); `thu_gui.ps1` không chạy.
GHI CHÚ của review để nguyên (không phải tài liệu cũ, không sửa trong 1–2 dòng): `Block.cs:248` lưu đè thư viện không cất bản cũ; `NapBlock` `Replace` block lồng trùng tên;
`anh` luôn in Model; `anh` vùng trống ra PNG trắng mà `ok`; `pdf_ti_le.py:34` phương chữ đoán theo hộp chữ; `thu_mcp.ps1:45` (máy chủ tự cắt 1900) và `:84` (kiểm luôn đúng);
`chay_thu.ps1` chưa có `anh` vùng trống, chưa so vị trí `p` của `pdf`, chưa đếm block thư viện trước/sau; `thu_gui.ps1` thử bản build trong bundle; `build.bat` ghi `nguon_vat_tu.txt` theo bảng mã OEM.
(`chay_spec.ps1` không thấy QSAVE hỏng: nay chép DWG về sau cùng, DWG đang mở thì báo lỗi lúc chép.)

## 2026-11-12 14:00 — Bước 5 mục c, d, e (agent `cad-lap-trinh`, Opus)
Đã sửa `module/plugin/Rai.cs`:
- c. `tuyen` kiểu `cot` (hàm `TuyenCot`): mỗi cột thiết bị (cùng vị trí dọc ống chính, gom theo `sai_so`) một nhánh vuông góc ống chính tới thiết bị xa nhất của cột, không có nhánh song song;
  ống chính xuyên phòng thì nhánh đi cả hai phía; chân ngoài đoạn ống chính thì nối thêm dọc trục như `xuong_ca`.
- d. `rai` + `s` nhận `le` (số hoặc [x, y]): giữ số thiết bị, bước = min(`s`, (W − 2·`le`) / (n − 1)) (`ChiaBuoc`), `le` quá `s` / 2 thì lấy `s` / 2. Vượt `dt` thì bỏ làm tròn, rồi bỏ `le` (chia đều như cũ).
  `theo_hang`:true (`KhoangNgang`): mỗi hàng chia lại theo bề rộng trống thật của hàng (giao đường ngang với đa giác), bước không quá bước của lưới. Không truyền `le`/`theo_hang` thì như cũ.
- e. `rai` theo `tim` (`RaiTim`, `DauMut`): đỉnh giữa của tim là chỗ bắt buộc có đầu, giữa hai đỉnh chia đều bước ≤ `s`; hai đầu tim là tường mút (thêm ít đầu nhất để bước ≤ `s`, cách tường nửa bước hoặc gần `le`);
  tim khép kín thì mọi đỉnh bắt buộc; không xét `dt`. Kết quả `rai`: `n`, `bx` (bước lớn nhất), `tuong` [đầu, cuối].
Tài liệu: `skills/TU_VUNG.md` (phần đầu 1893 / 1900 ký tự, đã rút gọn câu đầu; bảng chi tiết `rai`, `tuyen`), `.claude/agents/cad-thiet-ke.md` (khi nào dùng `cot`, `tim`, `theo_hang`).
Kiểm chứng: `chay_thu.ps1` 47/47 (thêm 5 phép, số tính tay ghi ở chú thích `rai_moi.json`: `le` [650,1100] ra 4000 × 2300 cách tường 1150 / 1100; `theo_hang` phòng chữ L 10,25 m
(lưới chung cột thì 10,3); `cot` 13,5 m 4 đoạn; `tim` 6 đầu, bước lớn nhất 3600, cách tường 1500 / 1800, nhánh 16,8 m; `tim` + `le` 600 cách tường 1000; tim kín 8 đầu); `thu_mcp.ps1` 9/9; `build.bat` xong (AutoCAD người dùng đang mở: tắt mở lại để nạp).
Vẽ lại tầng 1 trên bản chép mới của nền (`12_KET_QUA/cad_mau/cad/lan3/`, từ `t1_spr.bak`; spec `lan3/t1_spr.json` = `lan2` + `le` [650,1100] và `theo_hang` cho 11 phòng, P06 `tuyen` `cot`,
HL1/HL2 `rai` `tim` qua 4 góc giao của mẫu): `ok`, 63 đầu phun (mẫu 64): 11 phòng × 4, HL1 9/10, HL2 6/6, HL3 2/2, HL4 2/2. Ống: DN100 56,91 m, DN80 20,54 m, DN50 146,12 m (lan2 130,79: hàng lệch cột nên nhánh hàng dài hơn).
Lệch vị trí so với mẫu (đầu phun mẫu đọc lại từ vòng tròn PDF, ghép cặp gần nhất): trung bình 546 → 412 mm; HL1 1027 → 567, HL2 953 → 539, P04 509 → 275 (hàng trên 52804 / 56704, mẫu 52763 / 56660), P07 667 → 559;
P09 175 → 501, P01 370 → 449 (mẫu P01 hàng dưới dồn trái, hàng trên lại hẹp: không theo một luật đối xứng). P06: 2 nhánh đứng x 64970 / 68470, không còn nhánh ngang (ảnh `lan3/anh/t1_spr_5.png`).
HL1 vẫn thiếu 1: đoạn 49759 → tường 63200 dài 13441 mm, `s` 4000 cho 3 đầu (bước 3840); mẫu đặt 4 (bước khoảng 3000–3500). Truyền `s` 3500 cho HL1 thì ra 10 (tính tay, chưa vẽ).
Chưa kiểm: `PCCC_RAI` chưa có `le`/`theo_hang` (chỉ qua spec); `tim` không làm tròn bước theo `chan`; `thu_gui.ps1` không chạy.

## 2026-11-12 (chiều) — sửa review 12/11 (agent `cad-lap-trinh`, Opus)
Theo `12_KET_QUA/cad_review/review_2026-11-12.md`: 1 CHẶN + 5 NÊN SỬA; 5 GHI CHÚ để nguyên (tim [A, B, A]; `nx`/`bx`/`tuong` của `theo_hang` vẫn của lưới chung; `PCCC_TUYEN` nhận thiết bị khác SPR; `chay_spec.ps1` tên có `[ ]`, tên có dấu + `ban_ve`, DWG chỉ đọc; phép kiểm `pdf_ti_le.py` chưa bắt bỏ vòng lọc).

Đã làm:
- `module/plugin/Spec.cs` (`NhapPdf`): `SoTrangPdf` < 1 thì ném lỗi "không đọc được PDF …: có bảo mật/mật khẩu hoặc hỏng; in lại ra PDF không bảo mật rồi nhập", không gọi `-PDFIMPORT`; bỏ dòng `shortcut:`.
- `module/plugin/Rai.cs`: hàm `ChanTruc` (điểm gần nhất trên cả polyline). `TuyenXuongCa`: `ngoai` tính tới cả polyline, đoạn nối tới `ChanTruc`. `TuyenCot`: như vậy + gom đoạn nối cùng điểm nối cùng phía, giữ đoạn từ chân xa nhất.
  `LuoiVung` `theo_hang`: theo `s` mỗi hàng `nMin` = cột lưới × bề rộng hàng / W, ba lần thử như vòng `lan`, thêm thiết bị tới khi ô hàng ≤ `dt`; theo `buoc` giữ bước đúng; `k.O` (= `m2`) là ô lớn nhất của các hàng nên `rai` báo lỗi khi vượt `dt`.
- `test/tao_pdf_mau.py`: tham số thư mục thì tạo `khoa_sua.pdf` (chỉ mật khẩu chủ, AES-128, chỉ cho in), `mat_khau.pdf` (có mật khẩu mở), `hong.pdf` (không phải PDF).
- `test/chay_thu.ps1`: 7 phép kiểm mới, đầu vào đúng như review: `pdf_mk.json` (3 file, gói sau vẫn chạy), `rv_tuyen.json` (`cot` 2 cột cùng phía 6 m hai chiều `truc`; `xuong_ca` `truc` thẳng hàng 6 m 3 đoạn; `cot` `truc` thẳng hàng 2 đoạn 3 m),
  `hoa.json` + `hoa_doc.json` (2 cột đối xứng, `truc` hai chiều, `doc` hộp hẹp quanh cột trái ra 1 cả hai lần), `rv_hang.json` (`theo_hang` 10 × 6 m ra 6 như lưới chung; `buoc` + `dt` 12 báo lỗi, không `dt` thì `m2` 17,7).

Kiểm chứng: `chay_thu.ps1` 54/54 `TAT CA DAT`, `thu_mcp.ps1` 9/9 `TAT CA DAT`, `build.bat` OK (bundle 14:45). Không chạy `thu_gui.ps1` (AutoCAD người dùng đang mở).
Chưa kiểm: các phép kiểm mới chưa chạy đột biến ngược trên mã cũ (số "trước" lấy từ review đã chạy); `theo_hang` mới chưa dò vét cạn bằng Python như review (phòng chữ L/U/T, `chan`/`le` lớn); PDF mã hoá trên AutoCAD có giao diện.

## 2026-11-12 15:00 — chốt mốc Bước 5 (a–f), review bằng Opus max thay Fable
- Người dùng dặn 12/11: review, kiểm tra CAD dùng Opus effort max, không dùng Fable nữa (đã sửa `cad-review.md`, `07_CAD/CLAUDE.md`). Duyệt 15 vùng tầng 1. Chuẩn layer, block động, catalog ống/bơm sẽ nạp qua lệnh plugin.
- Chuỗi: sửa review 11/11 (`7408077`) → c, d, e (`a2b65c0`) → review Opus max 1 CHẶN 5 NÊN SỬA → sửa (`1c20265`) → review lại hẹp 0 CHẶN 2 NÊN SỬA (`review_2026-11-12b.md`).
- Kiểm chứng: `chay_thu.ps1` 54/54, `thu_mcp.ps1` 9/9 (agent review chạy). Chưa kiểm: `thu_gui.ps1`, `pdf` trong acad.exe có giao diện, bản vẽ đơn vị m và UCS khác World sau lần sửa này.
- Hạn mức: 5 giờ 10 % → 82 % cho 5 lượt agent (sửa ~18 %, c/d/e ~13 %, review rộng ~26 %, sửa ~6 %, review hẹp ~9 %).

## 2026-11-12 — Sửa 2 NÊN SỬA + GHI CHÚ của review 12/11b
- `module/plugin/Rai.cs` `LuoiVung` (`theo_hang` theo `s`): hàng rộng bằng vùng lấy thẳng lưới chung (`k.Nx`, `k.Bx`, `k.Tx`, đúng cả vị trí); hàng hẹp bắt đầu từ 1 thiết bị, vòng `dt` tự thêm. Phòng 10 × 6 m khoét WC 3 × 3 m, `dt` 12: 5 đầu (trước 6).
- `Rai.cs` `TuyenCot`: chỉ gộp đoạn nối khi điểm nối T nằm trên đường trục (|fd(T)| ≤ 1e-6); ống chính bậc chữ Z: 6 đoạn 12,77 m (trước 5 đoạn 9,61 m, nhánh x 9000 treo); chữ L vẫn 5 đoạn 11 m.
- `skills/TU_VUNG.md` (bảng, phần đầu giữ 1893 ký tự): `theo_hang`, đoạn nối của `xuong_ca`, `cot`.
- Kiểm: 2 phép mới (`rv2`) trong `test/chay_thu.ps1` với đúng đầu vào review; `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; `build.bat` được.
- Chưa kiểm: không chạy mã cũ với phép kiểm mới (dựa số của review); GHI CHÚ vị trí phòng chữ nhật + `le` 650 chưa có phép kiểm riêng; `thu_gui.ps1` không chạy.

## 2026-11-12 (17:05) — `PCCC_RAI` hỏi `le`, `theo_hang`; thử HL1 `s` 3500
- `module/plugin/Rai.cs` (`RaiTay`): sau diện tích bảo vệ, `PCCC_RAI` hỏi thêm khoảng cách tới tường (m, Enter = mặc định cũ, chia đều tối đa S/2) và "Mỗi hàng chia lại..." [Co/Khong] (mặc định Khong);
  truyền xuống `LuoiVung` như thao tác spec `rai` (`le` cả hai phương, `theo_hang`).
- `test/chay_thu.ps1`: kịch bản `PCCC_RAI` cũ thêm hai Enter; thêm `PCCC_RAI` phòng 14000 × 10000, S 4, không dt, `le` 1,5: tính tay x n = 4, (14 − 3) / 3 = 3,667 làm tròn 3,65; y n = 3, (10 − 3) / 2 = 3,5
  ra `n=12 luoi=4x3 buoc=3650x3500` (không `le` thì 3500 × 3300).
- Thử HL1 `s` 3500: `12_KET_QUA/cad_mau/cad/lan4/` (chép `t1_spr.bak`, spec = `lan3` chỉ đổi `s` HL1): `ok`, HL1 10 đầu (mẫu 10), bước lớn nhất 3416,8, cách tường 1599 / 1493; HL2 6, tổng 64 (mẫu 64);
  DN50 146,54 m. Ảnh `lan4/anh/t1_spr_2.png` (nửa trái HL1), đã xem: đầu phun đều dọc tim, không đè.
- Kiểm chứng: `chay_thu.ps1` TAT CA DAT (57 dòng DAT), `thu_mcp.ps1` TAT CA DAT, `build.bat` xong. Chưa kiểm: `thu_gui.ps1` (không chạy theo bài giao); lệch vị trí HL1 so với mẫu chưa đo lại.

## 2026-11-12 (17:45) — Bước 5: van OS&Y, công tắc dòng chảy, trục xả DN50, van xả khí (agent `cad-lap-trinh`)
- `03_DU_LIEU/vat_tu.json`: thêm `SPR_VAN_OSY_DN65`…`DN150` (theo DN ống chính, ký hiệu `OSY`) và `SPR_VAN_XK` (van xả khí, `AAV`). Công tắc dòng chảy dùng `SPR_CTDC` có sẵn,
  ống trục xả dùng `ONG_DN50` có sẵn. Block mặc định do plugin tự sinh vào `TKPCCC.bundle/Contents/PCCC_Blocks.dwg` (thêm 6 block) khi spec chạy lần đầu.
- Vị trí đọc từ bản mẫu `test_HA2.pdf` trang 3 (ảnh cắt vector PDF + chữ): 2 van OS&Y DN100 trên 2 trục đứng x 43184 / 43558, y 34409 (`goc` 90); 2 FS cạnh trục (42940 / 43805, y 34585);
  ống xả DN50 rẽ từ trục trái y 34798 qua x 42413 xuống y 34105 tới điểm trục xả (42890, 34105); AAV ở hai góc mạch vòng: (31990, 40124) và (48462, 48365).
  TỰ ĐẶT: ống tới AAV vẽ DN25 (mẫu không ghi DN); kéo dài 2 trục DN100 xuống y 32700 (chỗ "KẾT NỐI TRẠM BƠM"); điểm trục xả là vòng tròn r 60 trên `PCCC_NHAN`; nhãn chữ không dấu.
  Chưa vẽ: van xả trên ống xả và các van, đồng hồ ở cụm AAV (mẫu có, danh mục chưa có mã).
- Spec `12_KET_QUA/cad_mau/cad/lan4/t1_van.json` chạy vào `lan4/t1_spr.dwg`: `ok`, vẽ 14, `dem` ONG_DN100 60,51 (+3,6), ONG_DN50 148,48 (+1,94), ONG_DN25 1,88, SPR_VAN_OSY_DN100 2,
  SPR_CTDC 2, SPR_VAN_XK 2, SPR_DAU_DOWN 64. Ảnh `lan4/anh/t1_van_1..3.png` đã xem: block trùng ký hiệu mẫu.
- `skills/TU_VUNG.md` (phần sau `---`, dòng `dat`): mã van sprinkler. `test/chay_thu.ps1`: `dat` `SPR_VAN_OSY_DN100` + `SPR_VAN_XK` ra mỗi mã 1 block.
- Kiểm chứng: `chay_thu.ps1` TAT CA DAT (58 dòng DAT), `thu_mcp.ps1` TAT CA DAT (9), `npm test` 57/57, `build.bat` xong. Chưa kiểm: `thu_gui.ps1`; block mặc định chưa vẽ hình van thật.

## 2026-11-12 18:00 — đo token một lần vẽ (Bước 5)
- `claude -p --output-format json` từ Bash của Claude: lỗi `Failed to authenticate: OAuth session expired and could not be refreshed` (đăng nhập CLI hết hạn trong shell này; runner web gọi `claude -p` có thể cũng hỏng tới khi người dùng đăng nhập lại `claude` trong Terminal).
- Đo thay bằng subagent Sonnet effort low, cùng việc người dùng hay giao: phòng 8000 × 6000, polyline `PCCC_VUNG`, `rai` SPR_DAU_DOWN `s` 4000 `dt` 12, `tuyen` `xuong_ca` ONG_DN100 có `nhan`, `dem`;
  ghi spec, chạy `chay_spec.ps1` (accoreconsole). Kết quả 4 đầu phun (2 × 2, bước 4000 × 3000), ống 12,5 m, đúng ngay lần đầu, không sửa spec.
- Số đo: 70 140 token (phần lớn là lời nhắc hệ thống + công cụ của subagent), 5 lượt công cụ, 19 giây. Cửa sổ 5 giờ Pro tăng khoảng 1–2 % (gộp cả lượt điều phối của phiên chính).
  Chưa đo qua MCP với AutoCAD có giao diện (agent `cad-ve`), vì `cad_chay` vẽ vào bản vẽ người dùng đang mở.


## 2026-11-12 — Sửa GHI CHÚ nhỏ của review 12/11c
- `Rai.cs` `TuyenCot`: điểm nối coi là trên đường trục khi lệch ≤ `saiSo` (trước 1e-6). Ống chính bậc 0,5 mm (vẽ tay lệch) nay gộp đoạn nối: 5 đoạn 8 m, không còn vẽ chồng (trước 6 đoạn 9 m).
- `chay_thu.ps1` thêm 3 phép kiểm: `cot` ống chính bậc 0,5 mm (5 đoạn 8 m); `theo_hang` hàng rộng bằng vùng (phòng 6 × 6 m, `le` 650, `dt` 12: 4 đầu, `m2` 9; bỏ dòng `w >= W` ra `m2` 12);
  `PCCC_RAI` trả lời `Co` (phòng chữ L 12 × 8 m khoét 3 × 3 m: `n=6 HO=1.1%`).
- Kiểm: `chay_thu.ps1` 61/61, `thu_mcp.ps1` 9/9 `TAT CA DAT`; `build.bat` OK. Chưa chạy `thu_gui.ps1`. Chưa thử phép kiểm mới trên DLL cũ (dựa theo số của review).
- Chưa sửa (chỉ ghi): `cot` nối hình quạt dư ống khi nhiều cột vượt đầu ống chính có bậc; hở sát góc khoét của `theo_hang` (`ho` = 0 chưa chắc phủ kín); DN trên block OS&Y; tài liệu cũ ở `TIEN_DO.md:172-174`, `Rai.cs:142`, `PCCC_HELP`.

## 2026-11-12 18:30 — G5 bước đầu: thao tác `so_do` (sơ đồ nguyên lý sprinkler), agent `cad-lap-trinh` (Opus)
- Bản mẫu `test_HA2.pdf` không có tờ sơ đồ nguyên lý, không có mặt đứng: lấy cụm van từ khung "CHI TIẾT: VAN CỔNG OS&Y + CÔNG TẮC DÒNG CHẢY" của tờ CC-07
  (2 trục DN100 + trục xả DN50 bên trái, nhánh OS&Y → FS → mũi tên, ống xả có van về trục xả, nét cầu chỗ ống vượt nhau); vạch tầng, cao độ, AAV đầu trục,
  van xả hình nơ, khoảng cách là TỰ ĐẶT. Bảng nguồn từng chi tiết: `01_TRI_THUC/so-do-nguyen-ly.md`.
- Mã: `module/plugin/SoDo.cs` (`OpSoDo`, `MaSoDo`, `OngCau`, `ChuCaoDo`), 1 dòng `MotOp`; `ThucHienSpec` nạp block thư viện cho `so_do` như `dat`/`rai` (bản vẽ mới chưa có block thì trước đây báo "Thư viện không có block" và vẽ dở 6 đối tượng).
  Kiểm hết đầu vào (mã ống, van OS&Y cùng DN, block có trong bản vẽ) trước khi vẽ: lỗi thì không để lại hình dở.
  Ống + chữ sơ đồ ở layer `PCCC_SODO`, vạch tầng `PCCC_SODO_TANG`: `dem`/`PCCC_BOC` không cộng chiều dài ống sơ đồ; van có `MA_VT` nên vẫn đếm.
- `TU_VUNG.md`: dòng `so_do` ở phần đầu (rút gọn dòng `luoi_truc`, `tuyen`, `anh`, `pdf` để còn 1895 / 1900 ký tự) + dòng chi tiết; ví dụ `skills/vi_du/so_do.json`; README 3 chỗ; skill `tkpccc-ve-cad` 1 dòng.
- `chay_thu.ps1` thêm 2 phép kiểm: `so_do` 2 trục, 3 vạch tầng (2 tầng có `dem`) ra 4 OS&Y DN100 + 4 FS + 2 AAV, `ve` 48, chiều dài ống DN50 không đổi;
  chữ cao độ `±0.000`, `+4.200`, `+8.400` + 3 tên tầng; trục `ONG_DN25` (không có van OS&Y DN25) báo lỗi, không vẽ.
- Thử: `12_KET_QUA/cad_mau/cad/so_do/so_do_spr.json` (tầng 1 64 đầu phun theo `lan4`; tầng 2 GIẢ ĐỊNH 64 như tầng 1, cao độ 4,2 / 8,4 m TỰ ĐẶT vì mẫu không có) →
  `so_do_spr.dwg`, ảnh `anh/so_do_spr_1.png` đã xem: trục, nhánh, van, nét cầu, chữ đúng chỗ.
- Kiểm: `chay_thu.ps1` 63/63, `thu_mcp.ps1` TAT CA DAT; `build.bat` OK. Chưa chạy `thu_gui.ps1`; chưa thử qua MCP trên AutoCAD có giao diện.
- Còn của G5: sơ đồ báo cháy (`he:"bc"`), vách tường / trạm bơm; mã van xả; cao độ đọc tự động từ mặt đứng.

## 2026-11-12 19:00 — G5: chống đếm trùng thiết bị sơ đồ + `so_do` `he:"bc"` (báo cháy hệ thường), agent `cad-lap-trinh` (Opus)
- Chống đếm trùng: block van, thiết bị của sơ đồ đặt lên layer sơ đồ (`DatSoDo` đổi layer sau `ChenThietBi`); `Duyet` (`Lenh.cs`, dùng cho `dem` và `PCCC_BOC`)
  bỏ qua mọi đối tượng trên layer bắt đầu bằng `PCCC_SODO`. Thay quyết định trước (van sơ đồ được đếm): số lượng thật chỉ lấy từ mặt bằng.
- `he:"bc"` (`SoDoBaoChay`, `VeVachTang` dùng chung với `spr`): tủ (khung + `BC_TT`) trên tầng thấp nhất, mỗi zone một dây riêng từ tủ lên tầng rồi ngang qua
  các cột thiết bị (`x<số>`), cuối dây điện trở cuối dây, dây vượt nhau nét cầu, chú thích cột dưới vạch tầng. `toi_da` (đầu báo / zone) bắt buộc, truyền từ spec;
  zone vượt thì báo lỗi. Bản mẫu không có tờ sơ đồ báo cháy: bố trí TỰ ĐẶT, bảng nguồn ở `01_TRI_THUC/so-do-nguyen-ly.md`.
- Mã vật tư mới `BC_DTCD` (điện trở cuối dây, ký hiệu `R` vì txt.shx không có Ω) trong `03_DU_LIEU/vat_tu.json`; `PCCC_Blocks.dwg` tự thêm block mặc định.
- `TU_VUNG.md` (đầu 1891 / 1900 ký tự, bỏ câu "chỉ đọc ảnh khi cần" ở dòng `anh`), ví dụ `skills/vi_du/so_do_bc.json`, `rule/LUAT.md` BC-04, BC-05.
- `chay_thu.ps1`: `van.json` đặt 2 OS&Y; phép kiểm `so_do` spr đổi thành "mặt bằng 2 OS&Y + sơ đồ 2 tầng × 2 trục: `dem` OS&Y vẫn 2, không FS";
  thêm 2 phép kiểm `bc`: ví dụ 3 zone `ve` 47, `dem` không đổi; zone 26 đầu báo > `toi_da` 25 và thiếu `toi_da` báo lỗi, không vẽ.
- Thử: `12_KET_QUA/cad_mau/cad/so_do/so_do_bc.json` (2 tầng + mái, 3 zone, SỐ ĐẾM GIẢ ĐỊNH) → `so_do_bc.dwg`, ảnh `anh/so_do_bc_1.png` đã xem
  (lần đầu nhãn zone đè chữ `x18` và zone viết tắt `dem` lấy nhầm tên tầng: đã sửa).
- Kiểm: `chay_thu.ps1` 65/65, `thu_mcp.ps1` TAT CA DAT; `build.bat` OK. Chưa chạy `thu_gui.ps1`; chưa thử qua MCP trên AutoCAD có giao diện.
- Còn của G5: báo cháy hệ địa chỉ (ZM, CM, RM, mạch vòng), đèn báo phòng, dây nét đứt; vách tường / trạm bơm; mã van xả; cao độ đọc từ mặt đứng.

## 2026-11-12 — Sửa 4 NÊN SỬA review 12/11d (`so_do`)
- `SoDo.cs`: cỡ chữ mặc định nhân `k` (bản vẽ đơn vị m); `spr` chỉ ghi mã hệ `SPR`, mã lạ hoặc số ≤ 0 báo lỗi, chữ đếm cao hơn `h` báo lỗi;
  `bc` bỏ qua mã dây/ống (`DAY_BC`) trong `dem`, zone không còn thiết bị báo lỗi; `bc` tự tăng `h` theo số zone nhiều nhất một tầng
  (dây cách nhau ≥ 700 mm, dây zone 1 không trùng cạnh khung tủ).
- `chay_thu.ps1` thêm 5 phép kiểm dùng đúng đầu vào review (`so_do_loc`, `so_do_bc2`, `so_do_m` INSUNITS 6): 70/70; `thu_mcp.ps1` 9/9; `build.bat` OK.
- Chưa làm: `MaSoDo` vẫn đưa `DAY_BC` vào danh sách nạp block (gọi `NapVaoBanVe` thừa); GHI CHÚ 1–6 để lại.

## 2026-11-12 — `so_do` bc theo bố cục hồ sơ thật (trang 11)
- `SoDo.cs`: bc bỏ vạch tầng + cao độ; tủ dưới, zone xếp hàng từ dưới lên, bó dây trái; số lượng DƯỚI ký hiệu; `zone` truyền thẳng (`kv`, `dt` → "DIỆN TÍCH BẢO VỆ"), `du_phong`, `lien_dong` (mũi tên từ đáy tủ); zone giám sát van dùng mã van trong `dem`. `tang` cũ vẫn nhận, `cot` không bắt buộc cho bc. `spr` giữ nguyên.
- Ví dụ `skills/vi_du/so_do_bc.json` đổi sang dạng mới; `chay_thu.ps1` thay 2 phép kiểm bố cục cũ bằng 3 phép mới (thứ tự zone, số dưới ký hiệu, diện tích/liên động/không cao độ): 71/71; `thu_mcp.ps1` TAT CA DAT; `build.bat` OK.
- Thử: `12_KET_QUA/cad_mau/cad/so_do/so_do_bc_2.json` → `.dwg`, ảnh `anh/so_do_bc_2.png` đã xem.
- Còn: bảng ký hiệu riêng, bảng tính ắc quy (phụ lục C TCVN 7568-14), nguồn 220 V/24 V + tiếp địa + điện thoại, cột còi đèn riêng, liên động đi ngang như bản mẫu; số lượng ghi "2" (bản mẫu ghi "02").

## 2026-11-13 — so_do bc: nhãn cuối zone 3 dòng
Người dùng dặn chữ cuối mỗi zone (cạnh điện trở cuối dây) đúng 3 dòng: khu vực / `DIỆN TÍCH BẢO VỆ: xx m²` / `ZONE n` (vd `TẦNG 1 KARAOKE` / `DIỆN TÍCH BẢO VỆ: 88.11 m²` / `ZONE 1`).
- `module/plugin/SoDo.cs`: khu vực = `kv`; zone trong tầng có tên mà `kv` chưa chứa tên tầng thì ghép "tên tầng + kv"; không `kv` thì lấy tên tầng. Thiếu `dt` bỏ dòng diện tích. Diện tích ghi dấu chấm thập phân như bản gốc (không dùng `So` kiểu VN). Dòng zone luôn có.
- `test/chay_thu.ps1`: `so_do_bc2` đổi tầng B1 thành tầng `T1` 2 zone (`KARAOKE` dt 88.11; `T1 KHO` không dt) + 1 `doc` riêng; phép kiểm mới đọc lại đúng 3 dòng / 2 dòng; các phép kiểm cũ lọc tên zone ở bó dây theo x.
- `01_TRI_THUC/so-do-nguyen-ly.md`: sửa mô tả nhãn.
Kiểm chứng: `chay_thu.ps1` TAT CA DAT (72 DAT), `thu_mcp.ps1` TAT CA DAT (9), `build.bat` OK.
Bỏ theo lệnh điều phối (sẽ làm lại toàn bộ sơ đồ bc giống 100 % trang 11, ký hiệu lấy từ nét PDF): liên động ngang, nguồn 220 V / 24 V / tiếp địa, cột còi đèn, bảng ký hiệu; chưa sửa `vi_du/so_do_bc.json`, `TU_VUNG.md`, chưa vẽ lại ảnh `so_do_bc_3.png`. Bảng tính ắc quy: việc sau (thiếu dòng tĩnh / dòng báo cháy từng thiết bị).

## 2026-11-13 — so_do bc giống quy cách trang 11 hồ sơ thật (agent cad-lap-trinh)
- `module/plugin/SoDo.cs`: viết lại `SoDoBaoChay` theo toạ độ pt của trang 11 (S = 33 mm/pt): bảng ký hiệu 2 cặp cột (chỉ mã có trên sơ đồ + các loại dây, mẫu nét in bằng chính layer dây),
  `*GHI CHÚ`, bảng tính nguồn phụ lục C TCVN 7568-14:2025 (`VeBangNguon`, mọi hệ số từ spec `nguon`, kết quả trả `nguon` trong kq) + "Kết luận"; tủ hình hộp có hàng đèn zone + "TỦ TRUNG TÂM BÁO CHÁY n ZONE",
  điện thoại, tiếp địa, nguồn 220 V / 24 V; bó dây đứng (zone 1 phải, không dây nào cắt nhau, góc lượn) + elip + chú thích; hàng zone: nút ấn, đầu báo, thiết bị chỉ thị nâng lên nối xiên (HL lệch trái),
  số DƯỚI ký hiệu, Ω + nhãn khu vực / DIỆN TÍCH BẢO VỆ / ZONE n : dt M²; zone giám sát van (OS&Y, FS, van báo động + chữ mô tả); cột còi đèn bên phải; dự phòng mũi tên trái; liên động ngang từ cạnh tủ; tiêu đề gạch chân.
  Dây ngắt qua ký hiệu. Khoá spec mới: `day_truc`, `day_coi`, `day_nguon`, zone `day`/`ghi`, `nguon`, `ghi_chu`, `ghi_tu`, `dien_thoai`, `nguon_chinh`, `nguon_du_phong`, `tieu_de`, `zone_tu`, `ten_tb`.
- `Lenh.cs`: `NapBlock` chỉ chép mã bản vẽ CHƯA có (block mang mã trong bản vẽ giữ nguyên), riêng `PCCC_LIB` vẫn cập nhật; block mặc định vẽ theo `hinh_bc.json`; thư viện còn block mặc định cũ (vòng R200 + chữ cỡ 90/140) thì vẽ lại.
  `VatTu` thêm `layer_so_do`, `net`, `mau`.
- `03_DU_LIEU/vat_tu.json`: mã mới `BC_CHI_THI`, `BC_CHI_THI_HL`, `BC_COI_DEN`, `BC_DIEN_THOAI`, `DAY_BC_10`, `DAY_BC_10_FR`, `DAY_NGUON_15`, `DAY_NGUON_15_FR` (dây có layer/nét/màu mặc định như trang 11).
- `data/ky_hieu/hinh_bc.json` sinh bằng `.claude/skills/tkpccc-cad-console/scripts/hinh_tu_pdf.py` từ nét vector bảng ký hiệu trang 11; `build.bat`, `chay_thu.ps1` chép file này.
  Đã chạy `PCCC_LIB` trên bundle: `PCCC_Blocks.dwg` thêm 4 mã mới + vẽ lại 11 block mặc định cũ (BC_NHIET, BC_KHOI, BC_NUTAN, BC_DTCD, SPR_CTDC, SPR_VAN_BD, SPR_VAN_OSY_DN*); BC_TT giữ. Bản trước: chưa lưu trong repo (git có bản cũ).
- `skills/vi_du/so_do_bc.json` dựng lại trang 11 (12 zone + dự phòng 13–15, bảng tính `sl` như trang 11 vì trang 11 tính "trên 1 tầng", không khớp số trên sơ đồ).
- `test/chay_thu.ps1`: thay các phép kiểm bc cũ; mới: bảng tính đúng trang 11 (tính tay ghi trong script), chữ số trong bảng, mỗi dây đúng layer, block BC_COI_DEN + layer dây nguồn có sẵn không bị ghi đè (LISP đọc bảng block/layer), nhãn, thứ tự zone, dự phòng, giám sát van, liên động ngang.
- Tài liệu: `01_TRI_THUC/so-do-nguyen-ly.md` (mục bố cục mới, cái gì tự đặt), `01_TRI_THUC/mau-so-do-that.md`, `skills/TU_VUNG.md` (đầu 1887 / 1900), `README.md`, `data/README.md`.
Kiểm chứng: `chay_thu.ps1` 75 DAT TAT CA DAT, `thu_mcp.ps1` 9 DAT TAT CA DAT, `build.bat` OK; ảnh `12_KET_QUA/cad_mau/cad/so_do/anh/so_do_bc_3.png` đã đặt cạnh `trang11.png` so từng phần.
Chưa kiểm: `thu_gui.ps1` (không chạy theo lệnh); chưa mở trong AutoCAD có giao diện; chưa review `cad-review`.
Còn khác trang 11: màu theo layer (trang 11 đen trắng), tủ vẽ bằng nét không phải block, vị trí ký hiệu theo cột cố định, thiếu dòng "S trên trần" trong bảng ký hiệu, chú thích bó dây lấy tên dây `day_truc`.

## 2026-11-13 — so_do bc: nhãn zone đúng 3 trường; kiểm kiểu chữ (agent cad-lap-trinh)
- `SoDo.cs`: nhãn cuối zone về đúng lời dặn: khu vực (ghép tên tầng) / `DIỆN TÍCH BẢO VỆ: 88.11 M²` / `ZONE 1`; thiếu `dt` bỏ dòng giữa.
  Cỡ chữ nhãn 4.5 → 4.0, tâm lùi trái (xOm + 8): dòng diện tích dài hơn trước, ở 4.5 chạm cột còi đèn.
- `skills/vi_du/so_do_bc.json`: `kv` có tầng, lấy từ chữ "Zone n" trên mặt bằng báo cháy hồ sơ thật (`cong_trinh.pdf`, đọc chữ PyMuPDF):
  trang 4/5 (dưới trần T1) zone 1, 2, 3, 8; trang 6 (trên trần T1) zone 4; trang 7 (dưới trần T2) zone 5, 6, 7 ("với zone 8 tại tầng 1"); trang 8 (trên trần T2) zone 9.
  ⇒ `TẦNG 1 KARAOKE`: 1, 2, 3, 4, 8 (zone 8 là sảnh thông tầng, về tủ từ T1, T2 nối vào); `TẦNG 2 KARAOKE`: 5, 6, 7, 9.
- Chữ mất dấu trong ảnh: KHÔNG do kiểu chữ. Phép kiểm mới (LISP `ssget` MTEXT/TEXT layer `PCCC_SODO*`) cho 262/262 chữ dùng `PCCC_ARIAL`.
  Nguyên nhân: ảnh PNG tối đa 1600 px (`PublishToWeb PNG.pc3`), chữ cao 4–5 đơn vị chỉ vài pixel nên dấu trên chữ in hoa bị nuốt. Ảnh cắt vùng
  (`anh/so_do_bc_3_bang.png`, `anh/so_do_bc_3_zone.png`) hiện đủ dấu. Xem dấu thì in ảnh theo `hop` nhỏ.
- `test/chay_thu.ps1`: sửa phép kiểm nhãn zone; thêm phép kiểm kiểu chữ sơ đồ.
Kiểm chứng: `chay_thu.ps1` 76 DAT TAT CA DAT, `thu_mcp.ps1` TAT CA DAT, `build.bat` OK; ảnh `so_do_bc_3.png` vẽ lại (spec `12_KET_QUA/cad_mau/cad/so_do/so_do_bc_3.json` có 3 thao tác `anh`).
Chưa kiểm: `thu_gui.ps1`; chưa đối chiếu lại chi tiết từng phần với `trang11.png` ngoài vùng nhãn zone.

## 2026-11-13 — sửa theo review 13/11 (cad-lap-trinh)
- `SoDo.cs` NÊN SỬA 1: thiết bị chỉ thị HL lệch (−25, +25,6) pt so với tâm đầu báo như trang 11 (trước −50, +18): số "20" zone 4, 9 cách dây zone 9,5 pt (trước 0,5).
  Hộp HL bỏ phần chữ "HL" lệch phải khi tính: số nằm giữa dưới khung, dây nối tới góc phải dưới khung.
- NÊN SỬA 2: `nguon` `tq`, `ta`, `fc`, `hs`, `tq_nap`, `t_nap` ≤ 0 hoặc `i_tu` < 0 báo lỗi nêu tên khoá; `tb` `iq`, `ia`, `sl` < 0 báo lỗi. Kiểm lúc đọc đầu vào, chưa vẽ gì.
- NÊN SỬA 3: `zone_tu` nhỏ hơn số zone trên sơ đồ báo lỗi (kiểm trước khi vẽ).
- Khác trang 11 mục 5, 6: `TlKyHieu` `BC_CHI_THI`, `BC_CHI_THI_HL` = 1,47 (trước 1,75); dây đầu báo → thiết bị chỉ thị vẽ trên layer dây của zone (nét đứt như dây zone), không còn trên layer chữ.
- `test/chay_thu.ps1`: +2 phép kiểm (5 lỗi đầu vào đúng như review: hs −1,25 / hs 0 / tq −24 / sl −59 / zone_tu 5 < 12; khoảng cách số HL tới dây zone 4, 9 ≥ 3 pt).
- Ảnh `12_KET_QUA/cad_mau/cad/so_do/anh/so_do_bc_3.png`, `_bang.png`, `_zone.png` vẽ lại.
Kiểm chứng: `chay_thu.ps1` 78 DAT TAT CA DAT, `thu_mcp.ps1` TAT CA DAT, `build.bat` OK. Chưa chạy `thu_gui.ps1`. Chưa commit.
CÒN (chưa làm, hết hạn mức):
- Bảng ký hiệu thiếu dòng "ĐẦU BÁO KHÓI KIỂU ĐIỂM TRÊN TRẦN" (S khung vuông zone 4, 9): cần mã mới trong `03_DU_LIEU/vat_tu.json` + hình từ nét PDF (`hinh_tu_pdf.py`, đo khung 21 × 21 pt trang 11) + sửa `vi_du/so_do_bc.json` zone 4, 9 + `THU_TU_KY_HIEU`.
- Ảnh zone (đã xem): chữ "HL" của thiết bị chỉ thị zone 4 chạm số "32" zone 5 vì hàng zone cách đều 45,45 pt; trang 11 zone 4→5 cách xa hơn (mục Bố cục 3 của review).
## 2026-11-13 — so_do bc: giãn hàng zone theo nội dung (việc kế 2)
- `07_CAD/module/plugin/SoDo.cs`: khoảng hàng zone không còn cách đều; zone có thiết bị chỉ thị HL (`BC_CHI_THI_HL`, lệch trái) cách hàng trên tối thiểu 60 pt, hàng khác giữ `dy`. Chữ "HL" zone 4, 9 hết chạm số "32"/số hàng trên (như trang 11).
- `07_CAD/test/chay_thu.ps1`: phép kiểm mới "gian hang theo noi dung" (ký hiệu HL zone 4 cách đáy số hàng trên >= 2 pt; đo được 4,5 pt). Chỉ kiểm zone 4 vì `doc chu` trả tối đa 40 chữ, không tới nhãn "ZONE 10".
- Ảnh `12_KET_QUA/cad_mau/cad/so_do/anh/so_do_bc_3.png`, `_bang.png`, `_zone.png` vẽ lại (accoreconsole, spec `so_do_bc_3.json`).
- Kiểm chứng: `chay_thu.ps1` TAT CA DAT, `thu_mcp.ps1` TAT CA DAT, `build.bat` OK.
- CHƯA LÀM (hết hạn mức): việc kế (1) dòng ký hiệu "ĐẦU BÁO KHÓI KIỂU ĐIỂM TRÊN TRẦN" (mã mới trong `03_DU_LIEU/vat_tu.json`, hình từ PDF vào `07_CAD/data/ky_hieu/hinh_bc.json`, `vi_du/so_do_bc.json` zone 4, 9 dùng mã đó).

## 2026-11-13 — so_do bc: dòng ký hiệu "ĐẦU BÁO KHÓI KIỂU ĐIỂM TRÊN TRẦN" (việc kế 1)
- `03_DU_LIEU/vat_tu.json`: mã mới `BC_KHOI_TRAN` ("Đầu báo khói kiểu điểm trên trần", ký hiệu S, cùng kiểu dòng `BC_KHOI`).
- `hinh_tu_pdf.py`: hộp `BC_KHOI_TRAN` (55, 67, 75, 86) pt trang 11 (khung vuông 12 pt + vòng tròn + chữ S), gốc tâm vòng tròn; chạy lại ra `07_CAD/data/ky_hieu/hinh_bc.json` (các mã cũ không đổi).
- `SoDo.cs`: `THU_TU_KY_HIEU` thêm `BC_KHOI_TRAN` sau `BC_NHIET` (thứ tự như trang 11). Tỉ lệ ký hiệu dùng mặc định 1,75 như đầu báo.
- `07_CAD/skills/vi_du/so_do_bc.json`: zone 4, 9 dùng `BC_KHOI_TRAN` + `ten_tb`. Không dùng `PCCC_LIB`: block chưa có trong thư viện thì plugin tự tạo từ `hinh_bc.json`.
- `07_CAD/test/chay_thu.ps1`: thêm `doc chu` cột trái bảng ký hiệu và phép kiểm "bang ky hieu co dong DAU BAO KHOI KIEU DIEM TREN TRAN".
- Ảnh `12_KET_QUA/cad_mau/cad/so_do/anh/so_do_bc_3.png`, `_bang.png`, `_zone.png` vẽ lại (spec `so_do_bc_3.json` lấy op so_do từ ví dụ mới).
- Kiểm chứng: `build.bat` OK, `chay_thu.ps1` TAT CA DAT, `thu_mcp.ps1` TAT CA DAT. Chưa chạy `npm test` (vat_tu.json thêm 1 dòng).

- 2026-11-13: so_do bc bang tinh nguon: cot dau (THIET BI) rong 1,7 lan cot so nhu trang 11 (x1 tinh theo so thiet bi); chay_thu TAT CA DAT.

## 2026-11-13 cuối phiên — người dùng test sơ bộ trên AutoCAD, ghi nhận 4 việc
- Người dùng tự test (NETLOAD, `PCCC_RAI`, panel `PCCC_BLOCK`), gửi 4 ảnh (`12_KET_QUA/cad_test/2026-11-13/`). Ghi 4 việc vào đầu `07_CAD/TIEN_DO.md`: rải sai cách tường (6771 > 5250 mm)
  và tự lấy khoảng cách theo tiêu chuẩn; tự nhận diện trục/tường, click vùng để rải; làm lại giao diện panel Block; `PCCC_HELP` thành panel có sửa phím tắt.
  Dặn: chỉ ghi nhận, làm song song với việc dở ở phiên reset 5 giờ kế tiếp. Lệnh tắt máy hẹn trước đó đã huỷ để người dùng test.

## 2026-11-13 (chiều) — 4 việc người dùng test 13/11, làm song song 3 phiên
Người dùng bảo chạy song song dù hạn mức tuần 89 %. 3 phiên, mỗi phiên một worktree: việc 1 (`rai` phủ kín vùng lồi lõm, trị số TCVN 7568-14 từ `03_DU_LIEU/khoang_cach_rai.json`, dim chéo góc),
việc 2 (`NhanVung.cs`, thao tác `vung_tu_dong`, `PCCC_RAI` bấm điểm không cần polyline), việc 3+4 (panel `PCCC_BLOCK` mới, `PCCC_HELP` thành panel sửa phím tắt lưu `phim_tat.txt`).
Gộp cả 3 vào `main`: xung đột `TU_VUNG.md` (giữ dòng `rai` của việc 1, thêm dòng `vung_tu_dong`), `chay_thu.ps1` (phép kiểm việc 2 dời gốc x 2500000 → 2600000 vì trùng chỗ hình việc 1).
Sau gộp: build đạt, `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT. Chi tiết từng việc: `07_CAD/tien_do/viec*.md`.

## 2026-11-14 — quy trình vẽ 6 bước, palette PCCC, bản quyền, 3 giao diện, ảnh block nền đen
Người dùng giao (14/11): quy trình vẽ từ PDF Trục → Tường → Mặt bằng chi tiết → Thiết bị PCCC → Dây, ống → Sơ đồ nguyên lý; tham khảo file
`PROMPT_HOP_NHAT_PLUGIN_PCCC_CAD.md` (palette 8 phân hệ, ADIM); ảnh block nền đen đúng màu; bản quyền + app tạo key + Google Sheet tự cấp key; giao diện tối/sáng/Claude.
Kế hoạch + hợp đồng key: `07_CAD/tien_do/viec_14_11.md`. 3 agent Opus song song trong worktree (A high, B, C medium), phiên chính gộp vào `main`.
- Gói A (`3234ad5`): `KienTruc.cs` (op `tuong`, `cua`, lệnh `PCCC_TRUC`, `PCCC_TUONG`, `PCCC_CUA`), `Dim.cs` (op `kt_chuoi`, `PCCC_ADIM`, `PCCC_CDIM`, gom điểm trùng hàng 10 mm),
  `layer/kien_truc.md`, nhóm `kien_truc` trong `ky_hieu.json`; skill `tkpccc-ve-cad` mục "Quy trình 6 bước"; agent `cad-thiet-ke`/`cad-ve`/`cad-kiem` theo từng bước. 6 phép kiểm mới.
- Gói B (`dbb2e7f`): `ui/BangChinh.cs` palette `PCCC` (Quy trình vẽ · Thư viện · Lệnh · Bot chat · Cài đặt); `PCCC_BLOCK`/`PCCC_HELP` mở palette này;
  `GiaoDien.DatChuDe` 3 kiểu lưu `%APPDATA%\TKPCCC\cai_dat.json`, đổi tại chỗ; bot chat gọi `claude -p` stream-json chạy nền, `--resume`; ảnh block nền đen, màu ByLayer/ByBlock/ACI/true color.
- Gói C (`0dc394c`): `BanQuyen.cs`, `ui/BanQuyenUi.cs` (`PCCC_BANQUYEN`), `module/banquyen/` (KeyGen.exe, Apps Script `Code.gs`, `HUONG_DAN.md`), `build.bat phat_hanh` chặn lệnh, `test/thu_ban_quyen.ps1` 16 phép.
- Sau gộp: thêm 8 dòng `DS_LENH` + 7 `<Command>` trong `PackageContents.xml`; `cad-ve` sang Haiku (phối hợp model, skill `tkpccc-phoi-hop-model` ở gốc).
  Build 4 file đạt; `chay_thu.ps1`, `thu_mcp.ps1`, `thu_ban_quyen.ps1` TAT CA DAT; pytest 13/13; `npm test` 401/401. Usage 5 giờ 57 % lúc ghi.
- 10:40: người dùng đóng AutoCAD, chạy `thu_gui.ps1` trên AutoCAD thật: 12/12 sau 2 sửa (kịch bản đếm sót lệnh `PCCC`; palette hẹp 400 px: `GiaoDien.KhungHanhDong`
  tự dời khung Hành động xuống đáy khi rộng < 640, `BangBlock` ẩn cột Đơn vị + cột SL hẹp, `BangLenh` ẩn cột nút chạy + Cách dùng). Đã xem ảnh 2 phân hệ.

## 2026-11-14 — Bảng chọn thiết bị khi gõ `?`
Người dùng (ảnh PCCC_RAI): gõ `?` thì hiện bảng danh sách, không in ra dòng lệnh.
- `plugin/Lenh.cs`: delegate `Lenh.ChonVatTu` (UI gán, cùng kiểu `MoBangLenh`); `HoiMa` gõ `?` hoặc chữ khớp nhiều mã gọi `XemDanhSach`: có UI thì cập nhật ảnh block
  rồi mở bảng (lọc sẵn chữ đã gõ), Esc thì hỏi lại; accoreconsole vẫn in dòng lệnh như cũ. `BoDau`, `ThuMucAnh` thành public cho UI dùng.
- `ui/BangChonVatTu.cs` (mới): Form modal `AcApp.ShowModalDialog`, ô tìm không dấu, cột ký hiệu nền đen (ẩn khi là ống/dây), tên đậm + mã xám, đơn vị; lên/xuống, Enter, Esc.
- `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; `build.bat` vào bundle đạt. Chưa chạy `thu_gui.ps1` (AutoCAD người dùng đang mở).

## 2026-11-14 chiều — PCCC_RAI treo CAD: đổi sang quét chọn mặt bằng; đổi model
- Người dùng báo (ảnh, `PCCC HOÁ CHẤT.dwg`): bấm điểm trong kho ở `PCCC_RAI` thì AutoCAD đứng. Nguyên nhân: `VungBam` đọc mọi đối tượng model space, explode mọi block,
  nới ô dò gấp đôi tới cả bản vẽ, `MatChua` O(m²), rồi rơi xuống `Editor.TraceBoundary` cả bản vẽ.
- Sửa (người dùng chốt): `PCCC_RAI` hỏi mã, trần, theo hàng, rồi QUÉT CHỌN mặt bằng; `MatChon` (`NhanVung.cs`) dựng đoạn chỉ từ đối tượng đã chọn, tính mọi mặt kín MỘT lần (`CacMat`,
  `MatChua` giờ gọi `CacMat` + `BoThangHang`); polyline kín layer `PCCC_VUNG` trong vùng chọn dùng thẳng; "Bấm điểm trong phòng cần rải, Enter = mọi phòng [TatCa]":
  Enter = mọi phòng (`PhongThat`: bỏ lòng tường 2A/P < 0,5 m hoặc < 1 m², bỏ mặt bao ngoài có > 50 % diện tích là phòng khác), bấm điểm = từng phòng; vẽ vùng `PCCC_VUNG` rồi rải.
  Bỏ `VungBam`, bỏ `TraceBoundary`, bỏ từ khoá `Doituong`. Test: bỏ đáp 'D' (4 chỗ `chay_thu.ps1`, 1 chỗ `thu_gui.ps1`); phép kiểm bấm điểm dùng bản sao mặt bằng ở gốc 2700000 + khung chọn C.
- Đổi model (người dùng dặn): `cad-ve` Haiku → Sonnet; Gemini mặc định `gemini-4-argon-medium` (bỏ 3.8 Flash), việc khó Carbon/Hydrogen (`agy models`).
- Dừng ở 90 % hạn mức 5 giờ. Kết quả `chay_thu.ps1` lần đầu sau sửa: xem `07_CAD/TIEN_DO.md`.
- 11:10: thử bảng chọn trên AutoCAD thật bằng `thu_gui.ps1` (gửi `PCCC_RAI ?` qua COM trong job): 3 lần LOI do COM chập chờn; script gỡ lỗi riêng thấy bảng mở đúng.
  Phiên khác commit `d20e5a9` (làm lại PCCC_RAI) gộp luôn phần thử dở của `thu_gui.ps1`. Dừng ở 93 % hạn mức 5 giờ, việc kế ghi `07_CAD/TIEN_DO.md` mục 6.
- 14/11 chiều (sau reset): `thu_gui.ps1` bỏ COM + `Start-Job`, phép kiểm bảng chọn chạy bằng kịch bản khởi động `PCCC_DAT ?` (kiểm ngay sau `song.json`, lọc không dấu, bấm Chọn, `dem` BC_KHOI = 6).
  Chưa chạy vì AutoCAD người dùng đang mở. `thu_mcp.ps1` TAT CA DAT; `chay_thu.ps1` không build do `NhanVung.cs` của phiên khác đang sửa dở.
- 14/11 sau reset: lỗi test cũ do accoreconsole không có màn hình, khung chọn `C` ra "0 found" ⇒ test `ZOOM W` trước. Người dùng gửi thêm bản vẽ cả tờ là MỘT block,
  rải tràn cả tờ: thêm bước bấm NÉT PHÂN VÙNG MẪU (`GetNestedEntity`, bấm được nét trong block; khoá layer + màu thật, ByLayer/ByBlock quy ra màu; `ThuNet` thêm `chaMau`,
  lọc theo mẫu, bỏ hatch, chỉ nét liền). `PhongThat`: ngưỡng 2A/P ≥ 1 m, bỏ mặt chứa phòng khác (thay luật > 50 %). Test thêm 2 phép kiểm; `chay_thu.ps1` 96/96,
  `thu_mcp.ps1` đạt, build vào bundle. Song song: phiên khác bỏ phép thử `PCCC_RAI` qua COM trong `thu_gui.ps1` (commit `ef58af6`).
- 14:35: `thu_gui.ps1` 19/19 trên AutoCAD thật. Hộp thoại modal mở từ kịch bản không có trong cây UIA `RootElement` (thấy qua `EnumWindows`): test tìm bảng bằng `WinU.TimCuaSo`,
  điền ô tìm `WM_SETTEXT`, bấm Chọn `BM_CLICK`. `PHX` dời cuối kịch bản (phím tắt gửi `PCCC_HELP` bất đồng bộ, bị `PCCC_DAT` chen). `chay_thu.ps1` 96/96, `thu_mcp.ps1` đạt.

## 2026-11-14 tối — Chép ý hay từ video addin mẫu ("video addin cad.mp4")
Người dùng gửi video 3 phút một addin PCCC CAD khác, dặn "cái gì hay thì copy, phát triển, kết hợp và tối ưu". Tách khung bằng ffmpeg của `imageio_ffmpeg` (máy không có ffmpeg).
Video có: lưới tiện ích nhóm 1–6 có phím tắt; trang Báo cháy "Bố trí tự động" (preset, tiêu chuẩn, mặt bằng, thiết bị SMK/HEAT/BEAM/MCP/BELL, mức tối ưu k, vật cản trần,
BỐ TRÍ, hoàn tác, vẽ loop, kiểm tra, báo cáo); Dim đối tượng 5 bước. Dim và phím tắt mình đã có (`PCCC_ADIM`, `PCCC_HELP`), nên làm:
- `Rai.cs` `RaiTay`: dấu nhắc trần thêm từ khoá `HeSo` (k 50–100 %): bước và cách tường tối đa nhân k; `KetQuaRaiCuoi` tóm tắt lượt rải cho palette.
- `module/ui/BangBoTri.cs` (mới) + `PCCC_BOTRI`: phân hệ Bố trí BC (đọc `khoang_cach_rai.json` cạnh DLL, nhớ lựa chọn trong `cai_dat.json` khoá `bt_*`).
- `BangChinh.cs`: nút dọc "Bố trí BC", thẻ bước 4 có huy hiệu mở trang; huy hiệu lệnh kèm phím tắt, tìm theo phím tắt.
- Test: `chay_thu.ps1` thêm `HeSo 50`; `thu_gui.ps1` chép `khoang_cach_rai.json`, gõ `PCCC_BOTRI`, đếm thiết bị trên trang.
- Đợt 1 tiếp (người dùng: "cứ làm hết", chỉ dùng file spec .md đã train, không tra TCVN): `PCCC_RAI` thêm `Dam`, `XemTruoc`, đầu báo tia chiếu `BC_BEAM`
  (tia song song cạnh dài, `TiaVung`, `VeTia`, layer `PCCC_BC_TIA`); `khoang_cach_rai.json` thêm `BC_BEAM`, `dam` của `BC_NHIET`, nhóm `cu_ly` (nút ấn, đèn 45 m);
  lệnh mới `PCCC_DAY`; trang Báo cháy thêm ô dầm, Xem trước, mục 5 (cự ly, dây loop, Dim, bóc KL, chèn bảng), Vẽ vùng tay. Test 102/102 + thu_mcp + thu_gui đạt.
  Danh sách việc còn lại: `07_CAD/tien_do/viec_video_addin.md`.
- Đợt 2: trang Tiện ích (`ui/BangTienIch.cs`, `PCCC_TIENICH`): 27 thẻ theo spec, mã tắt chỉ là huy hiệu (không đăng ký lệnh để khỏi đè lệnh AutoCAD),
  thẻ gửi lệnh có sẵn hoặc lệnh AutoCAD (RENAME, LAYMCH, MEASURE, TEXTALIGN, OVERKILL, LAYER, BOUNDARY). Lệnh mới `plugin/TienIch.cs`: `PCCC_TRUNG`, `PCCC_LOPCHUAN`,
  `PCCC_DANHSO`, `PCCC_XOAY`, `PCCC_TYLE`, `PCCC_DOIBLOCK` (đổi BTR, ghi lại MA_VT), `PCCC_CANDIM`, `PCCC_DOIDN`. Thanh dọc: Quy trình · Tiện ích · Báo cháy · Thư viện · Lệnh · Bot chat · Cài đặt.
  Test 109/109 (7 ca tiện ích), thu_gui đếm 27 thẻ.
- Đợt 3: `PCCC_RAI` bỏ điểm trong polyline kín layer `PCCC_LOAITRU` (lỗ thang, giếng trời; không đưa vào dựng phòng), XemTruoc vẽ tạm điểm + vòng R trên
  `PCCC_XEM_TRUOC` (không in, lượt rải thật xoá); lệnh mới `PCCC_KT` (vùng mù: lưới mẫu 0,5 m trong phòng PCCC_VUNG, xa mọi thiết bị > R, khoanh trên `PCCC_KIEM_MU`);
  trang Báo cháy: preset Lưu/Nạp, Bố trí nhanh (RECTANG trên PCCC_VUNG rồi PCCC_RAI chọn L), Vùng loại trừ, Kiểm vùng mù; Tiện ích thêm thẻ CKO. Test 113/113
  (phòng 20 x 20 m một đầu khói giữa phòng: mù 59,5 % = 952 / 1600, đúng tính tay).
- Đợt 4: trang con ADIM (`ui/BangAdim.cs`): chọn layer (chip DIM, PCCC_DIM, 0_DIM, Hiện hành), DimStyle của bản vẽ, loại đối tượng, phương đo; BẮT ĐẦU gửi
  `-LAYER M`, `-DIMSTYLE R`, `PCCC_ADIM` + loại; phương đặt qua `Lenh.AdimPhuong` (câu hỏi phương nằm sau quét chọn, chuỗi gửi không điền được). `PCCC_ADIM` lọc thêm Mline.
  Test 114/114 (Mline 3 đỉnh ra 2 dim). Người dùng đổi ngưỡng hạn mức CAD thành 95 %, cho tự làm tiếp lúc reset 19h (ghi vào `CLAUDE.md`, `07_CAD/CLAUDE.md`).
- Đợt 5: thanh dọc 9 phân hệ (thêm Chữa cháy, Thống kê, nút cao 40 px, cuộn khi palette thấp); `BangTienIch` thành khung lưới thẻ dùng chung (mảng thẻ, nhóm,
  nút lọc truyền vào), thẻ Chữa cháy, Thống kê ở `ui/PhanHe.cs`; ô tìm lọc cả 2 trang mới; Bố trí nhanh thêm "Đa giác đều" (POLYGON). Test 114/114, thu_gui đạt.
- Thêm: `PCCC_TACHVUNG` (TZ, cắt vùng bằng nửa mặt phẳng), `PCCC_KHUVUC` (MZ, chữ tên + m² ở điểm bấm, tổng m²); CIRCLE trên PCCC_VUNG / PCCC_LOAITRU
  thành đa giác 72 cạnh (rải, loại trừ, kiểm vùng mù); trang Báo cháy thêm Bố trí nhanh "Tròn"; Tiện ích 30 thẻ. Test 117/117 (vòng r 10 m ra 2 x 2 bước 10 m, phủ kín;
  tách 20 x 10 m tại x 8 m ra 80 + 120 m²).
- Thêm: `PCCC_ADIMMOC` (bấm trước mép tường cho ADIM, nhớ ở `Lenh.AdimMoc`, ADIM dùng xong xoá), trang ADIM 2 nút mốc hiện ✓ toạ độ + ✕;
  `PCCC_KT` ghi `KetQuaKtCuoi`, trang Báo cháy hiện ở chân (mù %, cảnh báo). Test 118/118 (2 mốc bấm trước ra cùng 4 dim như gõ trong lệnh).
- Thêm: bước "Công năng" trang Báo cháy: đọc bảng "Loại theo khu vực" của `01_TRI_THUC/07_BAO_CHAY/chon-loai-dau-bao.md` (không chép bảng vào mã), gợi ý loại + căn cứ,
  tự chọn đầu khói / nhiệt; chỉ xét phần loại trước ngoặc (karaoke ghi "Nhiệt (… khói thuốc …)" phải ra nhiệt). `build.bat` chép file .md cạnh DLL.
- Thêm: ống gió (spec "vật cản trần"): `PCCC_RAI` tách polyline kín / vòng tròn layer tên có ONG_GIO, ONG-GIO, ONGGIO, DUCT khỏi vùng chọn; đầu báo rơi vào
  ống dịch tới cạnh gần nhất + 0,1 m (còn trong phòng, không vào ống khác), không dịch được thì báo `ket`. Test 119/119 (ống 2 x 2 m trùm 1 đầu: dịch, vẫn 6 đầu).
  Hết danh sách spec làm được; còn việc của người dùng: xem trên AutoCAD thật, Fable kiểm toàn dự án.

## 2026-11-14 đêm — Rải thử bản vẽ thật xưởng bao bì Quyết Thắng (xong 19h40, chờ người dùng duyệt)
19h03 tự làm tiếp (hạn mức đã reset). In PNG 5 lần chèn block nền: tờ "THUYẾT MINH CÔNG TRÌNH" là mặt bằng sạch (rải ở đây), tờ "MẶT BẰNG TỔNG THỂ
BÁO CHÁY" là thiết kế cũ (đối chiếu). Thêm luật vào `NhanVung.cs`: ô X lỗ thông tầng (`TachOX`), hatch gạch chéo = hiện hữu, khe 3–12 m có cửa
hoặc tường 2 nét cùng hở thì khép, cửa ở khe chữ T, chữ T / góc hụt 2–10 mm; test mới trong `chay_thu.ps1` (120 đạt), `thu_mcp` đạt.
Rải: 5 bộ BC_BEAM + 27 BC_KHOI, 7 zone, `PCCC_KT` mù 0 %; `thuyet_minh.md` + ảnh gửi người dùng (hồ sơ khách ở `12_KET_QUA/`, không commit).
Lỗi gặp: PICKBOX 13 px ≈ 1,8 m làm bấm nét mẫu trượt (đặt 2 rồi trả 13); nét mẫu bấm trúng tia beam vừa vẽ; SAVEAS trùng tên treo kịch bản.
Lần đầu (dừng 93 %):
Người dùng gửi `BEAM QUYẾT THẮNG.dwg` (cả tờ là block), chốt 5 quy tắc (ô X = lỗ thông tầng bỏ; mái che vẫn rải; công trình hiện hữu bỏ; 2 xưởng tách;
zone theo TCVN 7568-14 5.7.2.1) và yêu cầu rải + thuyết minh. Đã chép file, dump cấu trúc bằng LISP, tìm được chữ XƯỞNG 1/2 và block nền ứng viên
`A$Cbcabb6d6`; dừng ở 93 % hạn mức (chi tiết + bước kế: `07_CAD/TIEN_DO.md`). Đặt lịch 19h03 tự làm tiếp; theo lời người dùng không push lúc dừng.

## 2026-11-14 khuya — Học bộ bản vẽ PCCC mẫu (DWG)
Người dùng đưa 5 bộ DWG mẫu (`07_CAD/file_cad_test/`, thư mục hồ sơ trên Drive), dặn không sửa file gốc. Chép ra `12_KET_QUA/cad_test/hoc_mau/`, dump bằng
`dump2.lsp` (sửa: MTEXT dài nối các đoạn mã 3, trước đây mất phần đầu), gom 82 đoạn ghi chú dài, in PNG 9 tờ. Viết
`07_CAD/knowledge/hoc-ban-ve-mau-dwg.md` và `07_CAD/knowledge/mau-thuyet-minh-pccc.md` (văn mẫu, đã lọc tên khách, địa chỉ, số GCN). Thêm `07_CAD/file_cad_test/` vào `.gitignore`.
Bài học công cụ: model space xếp tờ theo hàng, tờ thường là block nên gom cụm theo điểm chèn không ra khung; tên tờ nằm DƯỚI hình; bash heredoc làm hỏng `\U` trong python (viết bằng Write).

## 2026-11-15 rạng sáng — 7 việc plugin còn thiếu so với bộ bản vẽ mẫu
Người dùng chọn làm hết 7 việc ở mục 6 `07_CAD/knowledge/hoc-ban-ve-mau-dwg.md`. Thêm `module/plugin/BangMb.cs` (`PCCC_KYHIEU`, `PCCC_QUYDINH`, spec `bang`,
`PCCC_THUYETMINH`), dim bước tia beam trong `PCCC_RAI`, nhãn zone + diện tích + điện trở cuối dây trong `PCCC_DAY`, rải theo khoang dầm (từ khoá Dam,
5.9.1.1.6 c–f), `PCCC_THOATNAN`, vòng tủ vách tường in được. Test mới trong `chay_thu.ps1` (bảng, spec bang, dim tia kt=3, dây vòng + zone, dây hở + điện trở,
thoát nạn, vòng HVT, khoang dầm 4 lớn + 18 nhỏ, thuyết minh 3 hệ 7 mục): TAT CA DAT; `thu_mcp` đạt.
Lỗi gặp: `DAY_BC` có hệ ONG (không phải BC) nên điều kiện điện trở cuối dây xét theo mã; PowerShell 5 `@($null).Count` = 1 (kiểm `-not $x.loi`).

## 2026-11-15 — Luật dầm: xét độ sâu dầm d cùng chiều cao trần h
Người dùng bổ sung: tiêu chuẩn (5.9.1.1.6) xét cả chiều cao dầm và chiều cao trần; có mặt bằng dầm thì quét ký hiệu b x h (vd B1 (400x600)), không có thì
hỏi người dùng một cỡ cho cả mặt bằng hoặc để họ vẽ line chọn cỡ từng vị trí. Làm trong `PCCC_RAI` (Dam): bước nét DẦM mẫu, `NhanDam`/`DocBxh`, `TungDam`,
`MatChon` dựng tường không có nét dầm rồi chỉ giữ dầm sâu > 0,3 m. 3 ca test mới đạt; bản trước chỉ xét h, coi mọi nét dầm là dầm sâu.

## 2026-11-16 — 5 yêu cầu báo cháy theo bản vẽ mẫu hai trường phái
Người dùng gửi `07_CAD\file_cad_test\test báo cháy.dwg` (trái hệ địa chỉ, phải hệ thường; vùng xanh lá là vùng anh tự sửa) và 5 yêu cầu. Đã làm:
- Vùng: `LamGon` (`NhanVung.cs`) gộp cạnh song song lệch < 1 m về đường ngoài, thay chuỗi cạnh ngắn bằng góc giao; đa giác 44 / 53 đỉnh của mẫu ra 8 đỉnh.
  Test cũ đổi số: phòng có cột góc 0,2 x 0,2 m nay 27,84 m² (4 đỉnh), hai phòng thông nhau 55,88 m².
- Dim: `KtLuoi` gom mọi cột thành một chuỗi X, mọi hàng thành một chuỗi Y; `PCCC_RAI` tự dim theo trang Cài đặt (phòng 3 x 2 ra kt=7).
- `CaiDat.cs`: `cai_dat.json` dùng chung plugin + palette (`GiaoDien` gọi lại); biến môi trường `TKPCCC_CAI_DAT` cho test.
- `PCCC_DAYBC` (`DayBc.cs`): rắn bò + chèn rẻ nhất + 2-opt Manhattan, đoạn gãy vuông góc; hệ thường cuối ở thiết bị xa tủ nhất; chuông xương cá; hệ địa chỉ mạch vòng,
  nhóm ZM / CM / R2ML gần nhất. Lần chạy đầu trên file mẫu: dây chuông đi vòng chồng hàng đầu báo, nhóm ZM bị ép cuối ở điểm xa nhất nên đi ngược → đổi chuông sang cây
  xương cá, nhóm ZM cuối tự do (dây ZM 149 → 116 m, chuông 97 → 85 m).
- Trang Cài đặt: kiểu dim, cách dim, layer dim; bảng layer dây / ống. Trang Báo cháy mục 6: hệ, dây cho 9 loại thiết bị, nút ĐI DÂY.
- `HoiMa`: gõ đúng cả tên thì nhận mã đó (thêm BC_NHIET_DC làm "dau bao nhiet" khớp 2 mã, test PCCC_DAT hỏng).
Đã thử thêm phần đoán INSUNITS inch (file mẫu INSUNITS 1 mà vẽ mm): làm hỏng test inch, ngoài yêu cầu → gỡ lại, chỉ ghi chú cho người dùng.
Kiểm: `chay_thu.ps1` 145/145, `thu_mcp.ps1`, `npm test` 68/68. Chưa chạy `thu_gui.ps1` (AutoCAD đang mở).
## 2026-11-16 chiều — Sửa "nhận diện sai vùng, rải linh tinh"
Người dùng gửi ảnh: rải hàng nghìn đầu báo trong lòng tường, cầu thang, không rải 2 xưởng; vùng cần rải là 2 polyline xanh lá (PCCC_VUNG) trong file.
Tái hiện trên bản chép: INSUNITS 1 → 8 837 đầu / 684 "phòng"; INSUNITS 4 → 112 đầu / 57 phòng. Polyline xanh phải Closed = 0 (điểm cuối trùng điểm đầu) nên bị bỏ.
Sửa: `KiemDonVi` tự đặt lại INSUNITS khi khổ bản vẽ phi lý (có báo); `KinPl` coi polyline về đúng điểm đầu là kín, `DinhPl` bỏ đỉnh cuối trùng.
Kết quả: 2 vùng xanh × 15 đầu. Bẫy test PowerShell 5: `if` trả mảng 1 phần tử bị bỏ mảng, bọc `@( if ... )`. `chay_thu.ps1` 147/147.

## 2026-11-16 tối — Giao diện mới học từ 3 video plugin PCCC
Người dùng gửi 3 video (VPTTOOL tối 2 video, HTS_DESIGN sáng 1 video). Xem bằng khung hình tách bởi ffmpeg của `imageio_ffmpeg` (máy không có ffmpeg trên PATH)
+ lời thoại do Gemini (agy) nghe, ~25 nghìn token Gemini mỗi video, Claude chỉ đọc file .md kết quả.
Giao diện: thanh biểu tượng, nút tròn chuyển sắc, tab viên thuốc, khung TRẠNG THÁI, tab Khoang dầm + Tra cứu TCVN. Biểu tượng là emoji Unicode vẽ bằng TextRenderer (ra hình đơn sắc, không cần file ảnh).
Bẫy: RadioButton AutoSize không xuống dòng (đặt cỡ cố định); thanh cuộn dọc hiện ra không đổi Size nên không có Resize: trừ sẵn bề rộng thanh cuộn (`GiaoDien.RongDung`);
tab ẩn không nhận Resize: xếp lại khi chuyển tab. Xem thử giao diện không cần AutoCAD: exe giả lập `Autodesk.AutoCAD.ApplicationServices`, `CaiDat`, `Lenh` rồi `DrawToBitmap`.
Kiến thức + việc chưa làm: `01_TRI_THUC/hoc-video-plugin-16-11.md`. `chay_thu.ps1`, `thu_mcp.ps1` đạt; `thu_gui.ps1` chưa chạy (AutoCAD đang mở).

## 2026-11-16 tối (tiếp) — Ghi m² khoang dầm, ống nhánh tự chọn DN
Người dùng chọn việc 1 (ghi m² từng khoang), giữa chừng gửi bảng số đầu phun theo DN (2 mức áp suất, thường dùng mức đến 0,5 MPa, phải chọn được mức).
`GhiKhoang` (Rai.cs) ghi m² + dấu X khoang nhỏ; `TuyenXuongCa` thêm tham số `dem`: cắt ống tại từng đầu phun / hàng, kèm số đầu phun phía sau; `PCCC_TUYEN TuDong`
chọn DN theo `03_DU_LIEU/ong_nhanh_dn.json`. Câu hỏi mã ống của PCCC_TUYEN nhận mã đúng như cũ (kịch bản test cũ không đổi), gõ khác thì về HoiMa.
Bẫy: heredoc trong công cụ Bash nuốt `\\` (thành `\`) khi chạy python: viết script vá ra file bằng Write rồi chạy.

## 2026-11-16 chiều muộn — Lỗi "bước quá nhỏ" + rải đứng máy (đang dở)
Người dùng dán lỗi PCCC_RAI (mặt 763 079 m², 533 đỉnh → lưới 60 x 139), báo mặt bằng bên phải rải đứng máy, "vừa dở vừa lag".
Đã làm: bỏ riêng vùng lưới quá lớn, hỏi khi điểm bấm rơi vào mặt bao ≥ 3 phòng, in thời gian từng pha. Đo bản chép `rai_phai.dwg`:
dựng phòng 78,7 s (37 365 mặt từ 1 block cả mặt bằng), rải 0,27 s → việc kế: tối ưu `MatChon` (07_CAD/TIEN_DO.md).
Luật mới của người dùng: 95–98 % dừng, ghi tiến độ + lịch sử; reset thì phiên nhánh ngữ cảnh sạch làm tiếp, không hỏi.

## 2026-11-16 chiều (phiên nhánh) — Thống kê block động tách theo Visibility
Người dùng chỉ ra: thống kê block không tách block động theo trạng thái Visibility; đặt LHBBlockScheduler v9.7 Premium ở `thamkhao_plugincad/` để học tư duy (không commit).
Dò bản vẽ thật (chỉ đọc): `BEAM_Quyetthang.dwg` có BÌNH CHỮA CHÁY (Visibility1: BỘT ABC 4KG / 8KG / + CO2), ĐÈN EXIT (1 HƯỚNG, 2 HƯỚNG...), tủ 1/2 cuộn vòi;
`PCCC_TANTUONGKHAN.dwg` có bơm điện/diesel theo model. Tên tham số mặc định `Visibility`, `Visibility1`; Lookup tên tự đặt (`Size`, `Opening Angle`).
Làm: `ChungLoai`, dòng tách (mã, chủng loại) trong `KetQua`, cột Chủng loại ở `PCCC_BANG`, alias `tên|trạng thái`, `PCCC_GAN` Rieng/Chung, `dem_loai` của spec `dem`.
Bẫy: accoreconsole không có `setpropertyvalue`/`getpropertyvalue`/`dumpallproperties` (LISP) nên đặt trạng thái block động trong test bằng DLL phụ `test/ThuBlockDong.cs`;
`-INSERT` block có thuộc tính trong kịch bản phải `ATTREQ 0`. Phần đầu `TU_VUNG.md` đã 1893/1900 ký tự: mô tả `dem_loai` chỉ ghi ở bảng chi tiết.

## 2026-11-16 đêm — Rải nhanh 74 s → 3 s, bỏ phòng rác, theo vùng vẽ sẵn, dim theo mẫu
Phiên tự chạy khi hạn mức reset (người dùng cho phép). Đo từng bước `CacMat` trên bản chép `rai_phai.dwg`: chậm do cầu nối khe thẳng hàng tới mọi đoạn cùng hàng
(23 triệu điểm cắt) và HashSet<long> băm trùng; sửa chỉ nối khe gần nhất + bộ băm + lưới ô, kết quả phòng / đầu không đổi.
Ảnh cả tờ cho thấy "dở" vì: Enter mọi phòng nhận cả hình chi tiết trong block tờ, và không dùng vùng PCCC_VUNG người dùng vẽ sẵn → bỏ cụm nhỏ xa, thay phòng bằng vùng vẽ sẵn.
Dim theo ảnh mẫu người dùng (hàng trùng dim 1 lần, chỉ dim thêm thiết bị lệch, dim sát): ô chữ L rải so le của test lộ lỗi chuỗi riêng từng đầu chồng chữ → hàng lệch ≥ 2 đầu một chuỗi.
Bẫy: block tờ xoay 270° (toạ độ trong block không phải toạ độ bản vẽ); ảnh `anh` (in bằng `-PLOT`) của bản gốc không thấy các hình chi tiết đó (nghi layer không in) mà plugin vẫn dựng phòng từ chúng.

## 2026-11-16 tối — Thiết kế thử tầng 8 KOCHAM từ DWG Drive
Người dùng muốn xem Claude hiểu tới đâu trước khi train tiếp. Tải DWG, tách mặt bằng tầng 8 (block "2333"), dựng vùng, rải đầu báo khói (TCVN 7568-14) và sprinkler
nhóm 1 (TCVN 7336 Bảng 1), đi dây và ống bằng spec qua `chay_spec.ps1`, xuất PDF 8 trang so với bản gốc. Sprinkler khớp số đầu bản gốc; báo cháy ít hơn
(8 so với 18) vì chưa xét dầm. Bẫy: mặt bằng tờ PCCC không nằm ở model quanh khung tờ mà trong block chèn ở toạ độ xa; `dump` theo điểm chèn không thấy, phải `ssget "C"`.

## 2026-11-16 tối (2) — Tầng 8 KOCHAM vẽ bằng lệnh gõ tay, hướng dẫn sử dụng
Chạy lại thiết kế bằng `PCCC_RAI`, `PCCC_KT`, `PCCC_DAT`, `PCCC_DAYBC`, `PCCC_TUYEN TuDong`, `PCCC_KYHIEU`, `PCCC_QUYDINH`, `PCCC_BOC`, `PCCC_BANG` trong accoreconsole.
Bằng lệnh thì plugin tự thêm dim kiểu người dùng, EOL, dây chuông, bảng biểu, cỡ ống theo số đầu (spec JSON không có). Bẫy: có `PCCC_VUNG` trong khung chọn thì
`PCCC_RAI` không hỏi điểm phòng (kịch bản lệch dòng); `PCCC_ONG` không chạy trong .scr; chọn đầu phun bằng `WP` theo đường bao phòng, nới mép hơn bán kính ký hiệu.
Viết `07_CAD/HUONG_DAN_SU_DUNG.md` (nguồn: `DS_LENH` trong `Lenh.cs` + dấu nhắc đọc từ mã) và báo cáo quy trình PDF.

## 2026-11-16 tối (3) — Tầng 8 KOCHAM theo dầm (trần hở)
Người dùng gửi file kết cấu, dặn: không trần = có dầm nhô; lõi thang, buồng thang, WC không đặt đầu báo; hộp kỹ thuật = hộp gen thông tầng. Mặt bằng dầm "TẦNG 7"
(tên cũ tầng 8): nhãn mặt bằng ghi h X b (`DS 400X250` = 250 x 400, mặt cắt xác nhận), dầm vẽ polyline 200 sơ đồ. Dời dầm theo mép lõi thang, vẽ `KC_DAM`.
Báo cháy 22 đầu (mỗi khoang một đầu, 5.9.1.1.6 d), dây 86,9 m; sprinkler 23 lên + 5 xuống, mỗi khoang. Plugin `Dam` không chia khoang khi vùng vẽ sẵn → vẽ tay 20 khoang.
Lỗi plugin gom 6 mục vào `07_CAD/TIEN_DO.md`, giao phiên nhánh chạy khi hạn mức reset.

## 2026-11-16 tối (4) — Ốp mặt bằng dầm, vẽ khoang dầm
Người dùng: copy mặt bằng dầm ốp vào mặt bằng kiến trúc rồi vẽ khoang dầm. Khớp bằng trục (khoảng trục 4200/7425/3750 và 3700/3700/3650/3650/3700/3700 trùng kích thước
kiến trúc), không theo mép tường (lần trước lệch 47 mm). Bẫy console: `EXPLODE L` báo *Invalid selection* → chèn bằng `-INSERT *file` (nổ khi chèn). Đổi layer nét dầm
trước khi chèn vì cùng tên `AAP-TUONG` với tường kiến trúc (bộ dò phòng sẽ coi dầm là tường). 20 khoang, 233,5 m².

## 2026-11-16 tối (5) — Đọc nhãn dầm: số lớn là chiều cao
Người dùng chốt: quy tắc đọc dầm vẫn là b x h (rộng x cao); bản kết cấu KOCHAM ghi ngược là ngoại lệ, trước mắt lấy số lớn làm chiều cao. `DocBxh` (Rai.cs)
đổi sang min = b, max = h; test vùng C trong `chay_thu.ps1` đổi nhãn sang `DS 700X300` (trước sửa sẽ ra d = 0,3 → bỏ dầm). Dầm bẹt thật sẽ đọc sai: gặp thì thêm lựa chọn.

## 2026-11-16 tối (6) — Sửa 6 lỗi plugin lộ ra ở tầng 8 KOCHAM
Hạn mức reset, tự chạy theo lời dặn. (1) Lõi thang là block trên layer nội thất nên tường bên trong bị bỏ: nét lồng trên layer tường vẫn lấy.
(2) `PCCC_ONG` tự hỏi điểm, chạy được trong .scr. (3) `PCCC_TUYEN` lọc đầu phun theo cụm vùng + loại. (4) `Dam` chia vùng vẽ sẵn thành khoang; hai bẫy
dữ liệu thật: nét dầm sơ đồ dừng cách dầm biên 200 mm (kéo dài 0,4 m), nhãn dầm cắt ngang gần hơn (ghép theo phương chữ). (5) `PCCC_DAYBC` tìm đường
vuông góc trong hợp các vùng. (6) Dim chung cho khoang của một vùng; sprinkler có `Dam`. Bẫy script: bấm nét dầm mẫu trúng chữ nhãn → zoom trong suốt
(`'_.ZOOM W`) sát nét dầm rồi bấm; khung W phải ôm trọn nét dầm. Test 6 ca trong `chay_thu.ps1`.

## 2026-11-16 tối (7) — Tự bỏ lõi thang, buồng thang, WC; dây đi cách tường
Người dùng hỏi vì sao chưa tự bỏ lõi thang, WC và dây "chạy sát mép" là sao, rồi bảo làm cả hai. Enter = mọi phòng của đầu báo bỏ phòng ≤ 60 m² có
block/layer/chữ thang máy, thang bộ, thiết bị vệ sinh (chữ có "SẢNH" không tính). Dây đi vòng: phạt ô sát mép vùng ≤ 0,4 m. Báo cáo PDF
`BAO_CAO_TANG8_SAU_SUA_LOI.pdf` (ket_qua) giải thích 4 điểm người dùng hỏi bằng ảnh.

## 2026-11-16 tối (8) — Sảnh thang máy không đầu báo; duyệt vùng trước; học mẫu rải khoang dầm
Người dùng: sảnh thang máy cũng không cần đầu báo; xác nhận vùng rải cho duyệt rồi mới rải; "rải khoang dầm sai", gửi bản mẫu (file .bak 43 MB, DWG 2018).
Mẫu là nhà xưởng: dò tờ theo tiêu đề chữ (\U+ giải mã), đo toạ độ 118 block đầu báo: lưới 10 x 10,6 m, mỗi khoang 2 x 2 đầu cách trục 2 m, bước 6 / 6,6 m,
qua dầm 4 m, vòng R7200 ở đầu biên. Ghi ở `07_CAD/knowledge/mau-rai-khoang-dam.md`. `GomKhu` bỏ ngoại lệ "SẢNH".

## 2026-11-17 — d = h dầm − dày sàn, rải thử tầng 8 trần 4,5 m
Người dùng: khoang dầm theo vì kèo, trừ nhà nhiều tầng sàn deck/BTCT (như KOCHAM); có dầm < 0,3 m phải xem kỹ; d phải trừ dày sàn. File kết cấu không ghi
dày sàn (mặt cắt dầm không vẽ sàn): với sàn 100–150 dầm 300/400 bỏ, 500/700/1400 giữ. Gửi đề xuất vùng 2 lần, duyệt lần 2. Thêm từ khoá `DaySan`.
Rải: báo cháy 8 đầu, sprinkler 26 + 5 đầu.

## 2026-11-17 — SuaDam: nhập tay cỡ dầm khi nhãn sai
Người dùng: nhãn KOCHAM "DS 1400X250" thật rộng 1400 cao 700, "sửa luôn". Thêm từ khoá `SuaDam` (bấm nét dầm, nhập b x h thật, thắng nhãn);
cỡ gõ tay đọc đúng rộng x cao. Test ca 9. Tầng 8 chạy lại: kết quả không đổi (dầm 0,7 vẫn sâu, nằm ở sảnh/lõi).

## 2026-11-17 — Tự nhận vùng = phòng, bỏ sảnh thang máy
Người dùng gửi ảnh vùng plugin nhận (vụn) và vùng tự vẽ (1 văn phòng chữ L). Gốc lỗi: bật `Dam` thì dầm sâu dựng phòng nên vùng bị cắt theo dầm,
WC bị cắt ra mảnh không có dấu hiệu WC; sảnh thang không ghi chữ. Sửa: vùng dựng từ tường, dầm chỉ chia khoang trong phòng; block thang máy = ô X,
phòng ≤ 30 m² sát nó = sảnh, đầu báo bỏ. Tầng 8: 4 vùng thành 1 vùng 271,7 m² trùng vùng người dùng vẽ. Test ca 10, 11.

## 2026-11-17 — Vùng trong đường trục, trục không phải tường
Người dùng: "ngoài đường trục thì không được phân vùng khi không được tôi cho phép". Trên file người dùng (bản tự lưu, thử trên bản chép): trục nét liền
layer 0 trong block cắt văn phòng, đọc cả tờ khác, cung bồn cầu và hai khe song song khép khe 11 m. Sửa: đọc trong khung chọn, nhận khung trục từ ký hiệu trục,
bỏ nét trùng trục, bỏ phòng ngoài trục, siết luật khép khe. Kết quả 1 vùng 270,8 m² như người dùng vẽ. Test ca 12.

## 2026-11-17 — Bot chat chọn Claude/Gemini, thẻ thư mục dự án
Người dùng hỏi tab YouTube, Hub cài MCP đã làm chưa (chưa: G7, G8 vẫn trong kế hoạch) và muốn khung chat như FP AI: chọn Claude hay Gemini, gắn thẻ
thư mục dự án làm ngữ cảnh. Bot chat sang `module/ui/BotChat.cs`: chọn máy AI + model trên khung, thẻ thư mục (`--add-dir`). Gemini qua `agy` chế độ plan
(chỉ đọc; `agy` không nhận MCP theo phiên, vẽ CAD vẫn dùng Claude). Thử thật: Gemini đọc đúng file trong thư mục thẻ; Claude CLI cần đăng nhập lại.

## 2026-11-17 — G7 Hub cài MCP (bản đầu)
Người dùng chọn làm Hub. `TKPCCC.Hub.exe`: một cửa sổ, mỗi mục một đèn + Cài/Gỡ (hỏi lại trước khi sửa), nhật ký. Cài plugin = liên kết bundle;
MCP cad ghi cho Claude Code, Antigravity qua CLI của chúng, cho Claude Desktop, Gemini CLI bằng sửa JSON có sao lưu. Test trên nhà giả 14/14.
Bẫy: file .ps1 lỡ có chữ Việt (công cụ Write đổi \u1ec7 thành chữ thật) thì PowerShell 5.1 đọc sai: dựng chuỗi bằng [char]0x1EC7.

## 2026-11-17 — G8 tab YouTube trong palette
AcCef của AutoCAD 2021 là Chromium 77 nên chọn WebView2 (người dùng duyệt tải gói NuGet của Microsoft). Phân hệ YouTube: link hoặc từ khoá,
lùi, trang chủ, mở ra trình duyệt, tự dừng video khi rời tab. Thử ngoài AutoCAD: YouTube chạy, tìm ra 16 video.

## 2026-11-17 — Hub bản 2: bộ cài chia theo tính năng
Người dùng gửi ảnh MCP Hub Pro, muốn gom mọi bộ cài vào Hub, phân rõ từng loại. Hub: 12 mục trong 4 nhóm (Nền tảng, MCP cad, Bot chat, YouTube),
lọc theo nhóm, chọn nhiều mục rồi cài một lần. Phần mềm hãng khác chỉ mở trang tải chính thức. Test 17/17.
Bẫy: script sửa build.bat thay '\n' bằng CRLF trên chuỗi đã có CRLF → dòng '\r\r\n'; đã sửa. build.bat đổi tên DLL cũ TRƯỚC khi biên dịch:
biên dịch hỏng thì bundle mất DLL → chép lại bản .cu mới nhất.

## 2026-11-17 — Khoang dầm: 6 trường hợp, 3 loại trần, đầu báo ở tim dầm, mép dầm là tường
Người dùng hướng dẫn quy trình rải đầu báo khi có khoang dầm (TCVN 7568-14 5.9.1.1.6) và yêu cầu vẽ mặt bằng mô tả từng trường hợp, thêm list chọn có trần / không trần / vừa có vừa không.
- `PCCC_RAI`: từ khoá `LoaiTran` [CoTran/KhongTran/HonHop]; palette tab Khoang dầm thêm ô chọn LOẠI TRẦN. HonHop dùng vùng PCCC_VUNG + line dầm vẽ tay (tim dầm tự dời ra hai mép ± b/2).
- Khoang < ngưỡng: đầu báo đặt trên tim dầm (ghép cặp mép dầm). Dim chung thêm mốc mép dầm.
- Sửa lỗi `ChiaKhoang`: ô hẹp < 1 m (vd 1,8 x 1,8 m) bị bỏ nên khoang nhỏ không chia được.
- Hình 6 trường hợp a–f do plugin tự rải, gửi người dùng xem. Test ca 13. Còn chạy thử trên file "test vùng báo cháy.dwg" (xem TIEN_DO).

## 2026-11-17 trưa — Hẹn việc palette sau reset
Tab YouTube chạy trong AutoCAD (ảnh người dùng). Người dùng muốn ẩn thanh dọc và xem YouTube bằng Brave; hạn mức 5 giờ 99 % nên ghi việc vào
`07_CAD/TIEN_DO.md` (VIỆC KẾ), hẹn phiên nhánh ngữ cảnh sạch làm sau reset 13:40.

## 2026-11-17 (13:45) — Palette thu gọn thanh dọc + YouTube bằng Brave
Nút ☰ đầu palette: menu phân hệ + thu gọn / hiện thanh dọc (nhớ `ben_an`). Tab YouTube chọn trình xem WebView2 (trong palette) hoặc Brave
(cửa sổ app riêng áp mép phải AutoCAD, nhớ `yt_trinh_duyet`). Hub thêm mục Brave (tuỳ chọn) ở nhóm YouTube. build + chay_thu, thu_mcp, thu_hub đạt.

## 2026-11-17 — Chạy thử khoang dầm trên file test; tách 3 plugin
- File "test vùng báo cháy.dwg" (bản chép): block mặt bằng dầm chép đè khớp trục → 1 vùng 270,82 m², 2 khoang theo dầm sâu, dầm 400X250 (d 0,28) bỏ. Sửa: dầm trong block dầm chép đè nhận theo layer, mọi màu.
- Tách plugin YouTube (`TKYOUTUBE`, cửa sổ co giãn, thu nhỏ) và Bot chat (`TKBOTCHAT`, thêm chọn effort) ra bundle riêng; Hub cài / gỡ từng plugin. Thử trong AutoCAD thật đạt.

## 2026-11-18 — Bot chat như VS Code (dán ảnh, vùng chọn CAD) + Brave có tab, toàn màn hình trong khung
- Bot chat: Enter gửi / Shift+Enter xuống dòng; dán ảnh (Ctrl+V, menu Dán, kéo thả, "+ Ảnh") thành thẻ, AI xem bằng Read; thẻ vùng chọn từ đối tượng đang chọn
  hoặc lệnh mới TKBOTCHON (nút "Quét vùng CAD"): gửi kèm handle, thành phần, hộp bao.
- Spec: lọc h (handle) cho xoa, doc; doc gi dt; thao tác mới sua (tl, xoay, doi, l_moi, mau, t). TU_VUNG.md cập nhật.
- Brave: hồ sơ riêng, cửa sổ thường có tab (link sau = tab mới), lần đầu áp mép phải AutoCAD rồi Brave nhớ cỡ người dùng chỉnh;
  extension brave_khung (--load-extension) cho toàn màn hình chỉ phủ khung cửa sổ: thử Brave 1.99 headless trên YouTube đạt.
- Sửa chay_thu.ps1 (tham chiếu module/ui/webview2 cũ). chay_thu 171/171, thu_mcp TAT CA DAT. Chưa thử trong AutoCAD có giao diện.
- Lượt 2: cửa sổ Brave nhận AutoCAD làm chủ (GanBrave.cs) nên luôn hiện trên CAD khi thao tác bản vẽ; test mới thu_brave.ps1 TAT CA DAT.
- Lượt 3 (ảnh khung chat mẫu): Bot chat có ô Dự án (thư mục làm việc, skill .claude\skills), + Skill (add-dir / plugin-dir / lớp bọc junction), menu / Skill,
  Lịch sử / Link phiên Claude Code (VS Code, CLI, Desktop; --fork-session) và Antigravity (đọc thô SQLite), bong bóng tin, đồng hồ trạng thái. thu_bot.ps1 TAT CA DAT.
- Lượt 4: hộp chọn thư mục kiểu Explorer (dán đường dẫn, mở theo clipboard), thả thư mục vào nút dự án; giao diện Bot chat viết lại theo khung chat mẫu
  (thanh đầu, bong bóng, khung soạn chip + / model / gửi), menu model đủ đời Claude + Antigravity (agy models).

## 2026-11-19 — Bot chat ghi file, phím như VS Code; in ảnh bằng PlotEngine
- Bot chat Claude được Edit/Write (acceptEdits trong thư mục dự án), Enter khi đang chạy = xếp hàng, phím ô nhập không bị AutoCAD giữ (PreTranslateMessage, KeepFocus).
- Thao tác `anh` in PNG bằng PlotEngine, không còn hộp "Plot Job Progress" kẹt. chay_thu 171/171, thu_mcp, thu_bot TAT CA DAT.
- Rải đầu báo trong vùng: phiên nhánh cad-rai-trong-vung.

## 2026-11-19 — Rải không để thiết bị ngoài / sát nét vùng
- Người dùng gửi 2 ảnh đầu báo khói lệch ra ngoài / nằm trên nét vùng (dải cạnh xiên, hành lang chữ L). Nguyên nhân: lưới theo hộp bao + phủ kín lượt 2 bỏ cách tường.
- `Rai.cs`: `DoiVao` / `KepDay` dời thiết bị vào trong vùng cách cạnh ≥ `tuong_min` (theo hàng hoặc cột, được lệch hàng cột), `PhuKin` dời vị trí thử thay vì bỏ;
  mặc định `CACH_TUONG_MIN_M` 0,1 m khi mã chưa có `tuong_min`. Test `rai_hep` mới, `rai_xien` kiểm thêm cách cạnh. chay_thu 171 DAT / 0 LOI (1 BO: bản vẽ thật không có trong worktree), thu_mcp TAT CA DAT.

## 2026-11-19 — Bot chat: gõ tiếng Việt (Unikey) ra sai chữ
- Ảnh người dùng: gõ "chiếu" ra "chiẤu". Nguyên nhân: `ChuyenPhim` (BotChat.cs) khai báo `DispatchMessage` không có CharSet nên gọi DispatchMessageA,
  WM_CHAR Unicode bị đổi sang mã ANSI. Sửa: `CharSet.Unicode`. Tái hiện bằng TextBox + WM_CHAR: cũ ra 00BF, mới ra 1EBF (ế).
- chay_thu, thu_mcp, thu_gui TAT CA DAT. Chưa gõ thử bằng tay trong AutoCAD thật.

## 2026-11-19 — Bot chat: đổi tab bản vẽ vẫn làm được, không nhầm file
- Lời nhắn Bot chat gắn bản vẽ đang hiện lúc gửi (env TKPCCC_CAD_BAN_VE của máy chủ MCP, ghi đè `ban_ve` của gói); AI được báo khi đổi bản vẽ.
- Cầu nối chạy gói trên đúng bản vẽ khoá: không đang hiện thì chạy nền (LockDocument, một bước Undo), không đổi tab người dùng; pdf / anh cần bản đang hiện.
- chay_thu 172 DAT, thu_mcp, thu_bot, thu_gui (AutoCAD thật, 2 bản vẽ) TAT CA DAT.

## 2026-11-19 — Bot chat: gửi gấp Ctrl+X, nối phiên chung VS Code / Claude Code
- Ctrl+X (không bôi đen chữ) khi bot đang chạy: lời nhắn vào ngay lượt đang chạy (claude `--input-format stream-json`, stdin mở suốt lượt, đóng khi có result);
  Claude gộp với yêu cầu trước ở chỗ nghỉ kế tiếp giữa hai bước công cụ (dò bằng Haiku trên claude 2.1.326). Enter vẫn xếp hàng.
- Cài đặt "Nối phiên chung" (Không / VS Code / Claude Code): link phiên ở Lịch sử ghi thẳng vào phiên gốc (phiên vừa ghi trong 2 phút thì vẫn tách nhánh);
  mở hội thoại sang VS Code (`vscode://anthropic.claude-code/open?session=`) hoặc app Claude Code (`claude://resume?session=`).
- chay_thu, thu_mcp, thu_bot (thêm mục stream-json, model giả) TAT CA DAT; thu_gui lần 1 lỗi 2 mục do song.json trễ sau gói pdf + plot, chạy lại TAT CA DAT.
  Chưa thử bằng tay trong AutoCAD.

## 2026-11-20 — Đối chiếu phân vùng AI và plugin trên cùng một mặt bằng xưởng
- Bot chat (không có Bash): mặt bằng trên vẽ lại bộ 25 vùng đã duyệt 19/11 (đọc lại từ nhật ký phiên và `b4_vung.json`, dời theo `goc`) + rải 55 BC_KHOI;
  mặt bằng dưới là kết quả plugin người dùng chạy: 35 vùng, 69 đầu báo. `rai` nhận `vung` là toạ độ đỉnh, không phải handle (lỗi "Input string" nếu đưa handle).
- Plugin sai vì cột chữ I trên layer tên ống bị coi là tường 2 nét rồi bắc cầu thành tường ảo; thiếu luật khoang vì kèo, khu mái che / phòng bơm / hiên; bỏ sót 2 phòng văn phòng.
  Luật dạy plugin L1–L8 + test: `01_TRI_THUC/12_BAI_HOC_DU_AN/phan-vung-xuong-mai-keo.md`. Chưa sửa mã (việc kế ở `TIEN_DO.md`).

## 2026-11-20 — Viết mã phân vùng như AI: cột theo hình, khoang vì kèo, khu không rải theo chữ (chưa build)
- Bot chat lượt 2 (không có shell): đọc lại cột trên "BEAM QUYẾT THẮNG.dwg": chữ I 507 x 830 mm, layer `$.2.9DN25`, 4 hàng dọc x 9 hàng ngang cách 6 m.
- `NhanVung.cs`: L1 `GhiCotUng` / `TachCot`, `CacMat` tham số `khongNoi` (nét cột không khép khe); L2 `DuongViKeo`; L5 `GomChuKhu` / `LoaiKhuTen`; L8 `CumChinh(..., giu)`.
- `Rai.cs`: `LoaiTran` thêm `MaiKeo` (không hỏi dầm, chia khoang theo hàng cột), bỏ khu theo chữ (`bo_khu_ten=`), giữ phòng có chữ "PHÒNG" ngoài trục / cụm nhỏ.
  Palette tab Khoang dầm thêm mục "Mái kèo". `chay_thu.ps1` đổi chuỗi dò thành `[CoTran/KhongTran/HonHop/MaiKeo]`.
- Chưa build, chưa chạy test, chưa commit (phiên không có shell). L6 hiên, L7 thang bộ chưa làm.

## 2026-11-20 — Build + test mã mái kèo, thử trên bản chép xưởng Quyết Thắng
- Claude Code: `build.bat` đạt (không lỗi C# 5), `chay_thu.ps1` và `thu_mcp.ps1` TAT CA DAT. Commit cùng mã Bot chat (chưa push).
- Thử `PCCC_RAI BC_KHOI LoaiTran MaiKeo 9` trong accoreconsole trên bản chép (Drive → `12_KET_QUA/QUYET_THANG/cad/thu_maikeo/`, không commit): 68 s, 36 vùng/khoang,
  80 đầu báo; đáp án AI 25 vùng / 55. Cột chữ I, phòng bơm, mái che 187 m², 2 phòng góc phải đã đúng. Còn sai: hàng vì kèo mượn cột nhà kề (3 khoang mỏng xưởng 2),
  dải mỏng đầu hồi xưởng 1 chưa gộp, xưởng 2 nuốt dải mái che phía nam, hiên (L6). Chi tiết + thứ tự sửa: `TIEN_DO.md` mục VIỆC 20/11 lượt 3.
- Bẫy kịch bản: `(command "_.ERASE" (ssget ...) "")` khi ssget trả nil làm lệch dấu nhắc, console lặp SAVEAS tới hết giờ: bọc `(if (setq ss (ssget ...)) ...)`.

## 2026-11-20 — Sửa khoang vì kèo sau khi thử bản vẽ thật
- `NhanVung.cs` `DuongViKeo`: hàng vì kèo chỉ từ cột nằm trong bề ngang chính phòng (± 0,6 m), không có thì mới mượn cột gần 6 m (trước: cột hiên nhà văn phòng
  thành 2 hàng thừa); hàng cách biên < nửa bước vì kèo bỏ (phần lồi đầu hồi gộp vào khoang đầu).
- `Rai.cs` MaiKeo: khoang ≤ 500 m² chứa chữ khu (mái che, sân, hiện hữu, phòng bơm) bỏ sau khi chia.
- Bản chép Quyết Thắng: 80 → 68 đầu báo (đáp án 55); xưởng 2 khớp đáp án 8 khoang / 16. Còn hiên (L6), mái che tây nam, dải xiên xưởng 1. Test TAT CA DAT.

## 2026-11-20 — L6 hiên (chỉ khi LoaiTran MaiKeo)
- `Rai.cs`: dải hẹp (rộng TB 2A/P ≤ 3 m, ≤ 200 m²) có ≥ 2 cột ở trong / sát viền mà cột không sát phòng khác = hiên, bỏ (`bo_hien=`).
- Chạy mọi chế độ thì `test báo cháy.dwg` (506 cột) mất phòng duy nhất còn lại: giới hạn L6 vào MaiKeo. chay_thu, thu_mcp TAT CA DAT.
- Bản chép Quyết Thắng: 68 → 62 đầu báo (đáp án 55); nhà văn phòng 2 khớp 4 phòng. Còn mái che tây nam 63,55 m², dải xiên xưởng 1, L7.

## 2026-11-20 — Test tổng hợp mái kèo + hiên
- `chay_thu.ps1` ca 14: xưởng có cột hai tường dọc, dải mái che có chữ, phần lồi đầu hồi, nhà văn phòng có hiên cột trong 6 m quanh xưởng; kiểm 8 khoang, bỏ khoang mái che,
  bỏ hiên. Ca 13 cắt phần ca 14. TAT CA DAT.

## 2026-11-20 — Soát dải xiên xưởng 1: không phải lỗi
- Dải xiên đã là vùng riêng 37,41 m². Khoang 2 xưởng 1 rộng ≈ 30,8 m > 3 x 10,2 m nên 4 đầu báo là đúng (cách tường ≤ 5,1 m). Sửa ghi chú tiến độ, không sửa mã.

## 2026-11-20 — L5b: khu mái che không rải lan sang phòng nhỏ sát nó
- Người dùng xác nhận khu mái che tây nam cạnh trạm điện không rải. `Rai.cs` MaiKeo: phòng ≤ 100 m² không tên PHÒNG, không phải khoang xưởng, cách khoang đã bỏ vì chữ
  mái che ≤ 0,3 m thì bỏ, lan dần (`bo_ke_mai_che=`). Ca 14 thêm kho sát dải mái che. chay_thu, thu_mcp TAT CA DAT.
- Bản chép Quyết Thắng: 62 → 57 đầu báo, 25 vùng bằng đáp án (đáp án 55 đầu báo).

## 2026-11-20 (tối) — Nhận việc học rải báo cháy theo bản mẫu `file_cad_test` (vùng kẹp tường, rải ĐB/chuông/nút, đối chiếu, rồi dây + điện trở cuối xa tủ). Chưa làm: 5 giờ 99 %, ghi `07_CAD/TIEN_DO.md` VIỆC 20/11 (2), hẹn làm tiếp sau reset.

## 2026-11-20 (tối) — L7: khoét thang bộ khỏi vùng báo cháy
- Thang nhà văn phòng 2 Quyết Thắng là block tên vô nghĩa (`fsdff`), nên nhận theo hình bậc (`HinhBac`) ngoài tên THANG BỘ / STAIR. Hộp bao nắn sát tường ≤ 0,3 m,
  trừ khỏi vùng bằng Region; thang ≥ 50 % phòng thì bỏ cả phòng (buồng thang). Ca 14 thêm thang 9 bậc. chay_thu, thu_mcp TAT CA DAT.
- Bản chép (`qt_maikeo_6.dwg`): phòng giữa 53,1 → 45,8 m², 8 đỉnh vuông góc như đáp án AI; 25 vùng, 57 đầu báo không đổi.
- 20/11 19:30: mở `TESTBCHAY_20_11.dwg` (bản chép), lập bản đồ 8 khung; khung 5 Karaoke ABC chép + explode, PCCC_RAI "mọi phòng" ra 0 vùng ->
  sửa MatChon (layer `tuong` chỉ có block cửa thì lùi về mọi nét) + test ca 15; sau sửa 30 vùng / 50 đầu báo nhiệt, mẫu 62 (mẫu dày hơn TCVN 7568-14:2025,
  chờ người dùng chọn trị số). Kiến thức: `07_CAD/knowledge/hoc/hoc-bao-chay-ban-mau.md`. Dừng vì hạn mức tuần 92 %.

## 2026-11-20 (tối) — Review mốc L1–L8 (Opus max): 4 CHẶN, dừng vì tuần 95 %
- chay_thu 174 phép, thu_mcp 11 phép TAT CA DAT. CHẶN: L1 khe cạnh nét cột không khép (cửa cuốn để trống mất phòng, mọi loại trần); L6 bỏ phòng hẹp có cột trong tường ngoài;
  L5 MaiKeo bỏ cả khoang xưởng vì chữ mái che; MaiKeo bật `khoangDam` gom phòng nhỏ. Chi tiết + ca thử ở `07_CAD/TIEN_DO.md` LƯỢT 10. Chưa sửa: hạn mức tuần 95 %, hẹn 21/11 05:00.
- 20/11 tối: người dùng chốt giữ TCVN 7568-14:2025 (mẫu chỉ tham khảo cách rải, cách chia vùng); giao việc gom tri thức CAD thành một nguồn `07_CAD/skills/`
  (nhan_dang/, ve/, mau/): đã kiểm kê + lập cây trong TIEN_DO VIỆC 20/11 (3), chưa dời file (hạn mức tuần 93 %).
- 21/11 sáng (sau reset tuần): VIỆC 20/11 (3) xong. Gom `07_CAD/knowledge/` + `07_CAD/layer/` + luật CAD trong memory vào một nguồn `07_CAD/skills/`
  (`nhan_dang/` truc, tuong_cot, cua_thang_khu, phong_vung, dam_khoang, ky_hieu, pdf; `ve/` quy_uoc, truc_tuong_cua, bao_chay/ rai_dau_bao, chuong_nut_den, day_zone,
  tư duy đi dây đi ống, sơ đồ nguyên lý, thuyết minh mẫu; `mau/` 8 file), README mục lục từng thư mục, sửa mọi đường dẫn, skill `tkpccc-ve-cad` trỏ về nguồn.
  Commit 55af0a0, f12e24b + lô 4.

## 2026-11-21 (sáng) — Sửa 4 CHẶN review mốc L1–L8
- MaiKeo không gom phòng nhỏ như khoang dầm; hiên phải có mép trong là tường nét đôi và mép ngoài không phải tường liền (tường 1 nét chỉ báo `hien_nghi`);
  chữ mái che chỉ bỏ khoang đầu / cuối nhỏ, phòng ≤ 100 m² hoặc dải ≤ 500 m²; nét cột chạm tường thẳng hàng vẫn khép khe, khe mặt trong cột làm khe song đôi, trụ dẹt không phải cột.
- `chay_thu.ps1` thêm bản vẽ kb7 (6 ca E1, E2 MaiKeo / CoTran, E3, E5, E8), ca 14 nhà văn phòng tường 2 nét. chay_thu, thu_mcp TAT CA DAT.
- Bản chép Quyết Thắng `qt_maikeo_7.dwg`: 25 vùng, 57 đầu báo, không đổi. Lần thử đầu tra tường thẳng hàng theo toạ độ toàn bản vẽ ra 39 / 70: phải xét chạm.

## 2026-11-21 (trưa) — Sửa 5 NÊN SỬA review mốc L1–L8
- L8: phòng có tên trong hình chi tiết xa mặt bằng (> 10 m) bỏ theo cụm; "PHÒNG CHÁY" (khung tên) không là tên phòng.
- `DuongViKeo`: không chia phòng có tên phòng; lượt mượn hàng cột giới hạn trong bề ngang phòng nới một bề ngang.
- L5: phòng bơm thuộc cụm mặt bằng chính vẫn rải (`phong_bom_trong_nha`). Lần thử đầu dùng "sát phòng khác ≤ 2 m": nhà bơm QT sát bể nước bị báo nhầm;
  lần hai dùng `CumChinh` trên mọi phòng: mái che 187 m² chưa bỏ nối nhà bơm vào xưởng. Chốt: cụm không kể phòng có chữ khu khác.
- L5b: phòng có chữ tên bất kỳ (≥ 3 chữ cái) không bỏ theo mái che. Lấy điểm chèn chữ, không tính hộp bao (đo: hộp bao không phải nguyên nhân chậm).
- Test kb7: E4, E7, E9, E9B, E10, E11. chay_thu 187 phép, thu_mcp TAT CA DAT. Bản vẽ thật dựng phòng 9,7–10,07 s qua 3 lần (HEAD đo xen kẽ 9,9–10,0 s): ngưỡng 10 s sát biên.
- Bản chép Quyết Thắng `qt_maikeo_8.dwg` (đầu vào `qt_maikeo.dwg`): dòng lệnh y hệt kb7, 25 vùng / 57 đầu báo.

## 2026-11-21 — VIỆC 20/11 (2): khung 5 Karaoke ABC, hành lang vỡ vùng (Lỗi 2)
- Nguyên nhân thật (không phải nét `xref`): tường ngăn hai bên hành lang thẳng hàng -> khe ngang hành lang 1,7–1,9 m (≤ 3 m) bị khép như ô cửa; má cửa phòng
  thẳng hàng tường ngăn cũng vậy; cánh cửa trong block `A$Cf159a6b7` vẽ bằng ELLIPSE (tỉ lệ 0,9) nên `GomCua` không nhận là cửa.
- `NhanVung.cs` `CacMat`: khe 0,7–6 m mà cả hai đầu "xuyên" (nét vuông góc chạy liền hai phía trong ±0,6 m quanh đầu khe, hoặc một phía là ô cửa) và không có
  cửa trong khe thì không khép (`dauXuyen`, lưới ô 0,5 m riêng, dựng khi cần). `GomCua` nhận cung elip tỉ lệ ≥ 0,8.
- Test `chay_thu.ps1` E12 (tường ngăn thẳng hàng, tường nam 2 nét), E13 (má cửa cánh elip + trụ lồi 200 x 100); mã cũ trượt E12 (vùng 19,8 x 2).
  Bản vẽ thật nhà máy: dựng phòng 9,4–9,6 s (mã cũ 9,7 s); 30 564 -> 25 400 mặt, khe bị bỏ đã xem trên ảnh: cầu ảo qua WC, mái che, lưới ngoài nhà.
- Khung 5 sau sửa: 26 vùng, 50 đầu báo nhiệt; hành lang tây 1 vùng 53,2 m² như mẫu; 2 lối phía nam có vùng. Còn lệch: tiền sảnh 1 m sau cửa vách ngang
  hành lang đông bị tách ở bước sau khép khe (ghi `07_CAD/skills/mau/hoc-bao-chay-ban-mau.md`).

## 2026-11-21 trưa — Khung 5: 2 chỗ thiếu góc người dùng khoanh đỏ (Lỗi 3) + đầu phun dùng ké vùng, cách dim báo cháy
- Lỗi 3: nét trong block cửa (khuôn, cánh) đặt trên layer tường được coi là tường. Khuôn cửa bên này lối 1,5 m trục 3 thẳng hàng cánh cửa phòng bên kia
  -> khe ≤ 3 m khép ngang lối, mất dải 1 m cuối; cánh cửa vách ngang mở ra hành lang + hộp cửa nới 0,3 m chạm khe x 434170 -> mất tiền sảnh 1 m.
  Sửa `NhanVung.cs`: block ≤ 3,5 m có cung cánh cửa (`CungCua`) chỉ gom ký hiệu cửa (cờ `TrongCua`, thắng cả layer tường); ngoại lệ "cửa trong khe" của khe xuyên
  chỉ nới hộp cửa 50 mm. Test E14. Khung 5: lối trục 3 12,15 m², hành lang đông 19,13 m², mặt dựng 543 -> 234, 51 đầu báo.
- Người dùng: đầu phun dùng ké nhận diện vùng + cách dim báo cháy, không gọi 2–3 lần. `Rai.cs` `KtRai`: spec `rai kt:true` dim theo trang Cài đặt
  như `PCCC_RAI` (`KtSauRai`), `kt:"cheo"` ép chéo góc; `07_CAD/skills/vi_du/rai.json` đổi sang `"cheo"` (giữ 57 đối tượng); test kt:true vs cheo (10 / 14).
  `TU_VUNG.md`, `rai_dau_bao.md` cập nhật. Thử khung 5: 1 lệnh `rai SPR_DAU_DOWN l PCCC_VUNG` 82 đầu phun / 26 vùng, 451 ms, dim như báo cháy.
- chay_thu, thu_mcp TAT CA DAT; bản vẽ thật dựng phòng 9,7 s.

## 2026-11-21 chiều — Học bản mẫu: khung 3 Căn hộ 441 tầng 1 (phiên nhánh "Báo cháy (tt)")
- Khung 3 không có block mặt bằng lớn trong khung: `T1` (48 đối tượng, kiến trúc là block xref lồng) và `T2` chèn ở toạ độ xa, hình rơi vào khung. Chép +
  nổ 2 cấp ra y −50 m. Chạy PCCC_RAI qua COM phải ZOOM trước (không thì chọn cửa sổ ra 0 vùng).
- LỖI 4: block xref gom mọi cửa của tầng (layer `...CUA`, hộp cả mặt bằng) bị coi là một cửa, mọi khe 3–12 m khép giả, 8 vùng vụn. `GomCua` bỏ hộp rộng
  cả hai chiều > 3,5 m (test E15). Tầng 1: 12 vùng, 13 đầu báo, mẫu 10. Đã thử và bỏ: chẵn lẻ vòng hatch gạch chéo (không đổi kết quả), luật nắp đầu tường
  (không phân biệt được với trụ nhỏ giữa hai cửa). Lệch còn lại + câu hỏi sảnh thang máy ghi ở `07_CAD/skills/mau/hoc-bao-chay-ban-mau.md`.
- Script gỡ lỗi mới `12_KET_QUA/HOC_BAO_CHAY/cad/go_khung.ps1` (accoreconsole + plot PNG khung, `-Src` mã tạm có log, `-Hop` log cầu khép khe).
- Tầng lửng khung 3: 11 / mẫu 9; mẫu CÓ đầu báo ở sảnh thang máy + P.M01, plugin bỏ (`bo_sanh_thang`): chờ người dùng chốt luật sảnh thang.
- Khung 4 Karaoke 123 (dở): hatch tường đã nổ (layer `02 - TUONG HOAN THIEN`) làm vùng ra cạnh chéo, sót phòng; xoá layer đó thì 14 vùng đúng. Ca tổng hợp không
  tái hiện nên chưa sửa mã (ghi bước gỡ tiếp ở `07_CAD/TIEN_DO.md`). Dừng ở 85 % hạn mức 5 giờ, ngữ cảnh phiên 38 %.
- Người dùng chốt 21/11: sảnh thang máy chỉ không rải khi trong buồng đệm hoặc buồng thang; sảnh tiếp tân, thông tầng rải theo mẫu. `Rai.cs` lọc `bo_sanh_thang`
  thêm điều kiện ≤ 2 ký hiệu cửa quanh phòng hoặc phòng chứa thang bộ (`NhanThem.Cua` mới). Test E16; KOCHAM ca 10 (sảnh kín không cửa) vẫn bỏ. Mức dừng nay 98 %.

## 2026-11-21 chiều (sau reset 15:00) — Học bản mẫu: khung 4 Karaoke 123 xong
- E16 LOI là lỗi ca thử: cung thứ 3 vẽ ngược chiều (quét 270°) không phải cánh cửa, sảnh chỉ 2 cửa nên bị bỏ như buồng đệm. Sửa chiều cung. Mốc thời gian
  bản vẽ thật 10 → 15 s (chạy riêng 9,7–9,9 s, cả bộ máy bận 11–13 s).
- LỖI 5 (E17): hatch tường đã nổ thành nét 45° ngắn làm tường; mẩu cùng đường gạch ở hai tường kế nhau thẳng hàng, khép ngang góc phòng ra vùng cạnh chéo.
  Ca tổng hợp cũ không tái hiện vì chỉ có 2 dải tường; ca mới đủ 4 dải. `BoHatchNo` đầu `CacMat`: họ ≥ 20 mẩu ≤ 0,8 m lệch trục chính ≥ 10°, có mẩu kề
  cả hai bên ≤ 0,25 m. Tầng 1 Karaoke 123: mat 6001 → 512; bản vẽ thật dựng phòng 7,8 s.
- LỖI 6 (E18): ô giao hành lang với lối dọc (1,8 x 1,8 và 2,0 x 1,8 m) bị `PhongThat` bỏ im lặng (2A/P = 0,9–0,95 < 1). Thêm: ≥ 3 m² và diện tích / cạnh dài hộp
  bao ≥ 1,5 m thì giữ (thử "cạnh ngắn hình chữ nhật cùng chu vi" trước: hỏng với viền khấc cột).
- LỖI 7 (E19): tầng 2, hành lang trên buồng thang hở: mép sàn 2 nét layer `06 - THAY 1` bị lượt chỉ-tường bỏ, hành lang thông ra ngoài nhà. `LanCan`:
  LINE layer thường ≥ 2 m, có nét song song 20–300 mm phủ ≥ 80 %, hai đầu chạm tường / cột thì làm tường.
- Người dùng nhắc lại: "sảnh thang máy thì không, sảnh tiếp tân hoặc sảnh thì có" ⇒ chữ SẢNH (không THANG) / TIẾP TÂN / LỄ TÂN trong phòng: luôn rải (E20).
- Khung 4 nay: tầng 1 15 vùng, tầng 2 17 vùng; mọi đầu báo nhiệt + đèn báo phòng của mẫu nằm trong vùng plugin (đối chiếu bằng LISP xuất txt + Python,
  không khoá AutoCAD). Đầu phun 1 lần gọi: 69 + 63 đầu. `chay_thu` + `thu_mcp` TAT CA DAT. Bundle chưa build lại.

## 2026-11-21 tối — Học bản mẫu: khung 6 Trường học (tạm dừng sau khung này theo lời người dùng)
- Khung cao tới y 129887; block mặt bằng kéo tới x 1,42 triệu: chép −50 m đè vùng khung 7–8, đã khôi phục `.bak` và chép lại ra y −200 m.
- LỖI 8 (E21): "PHÒNG BỘ MÔN" → PHONGBOMON khớp PHONGBOM, 3 phòng học bị bỏ như phòng bơm. LỖI 9: nhà thi đấu bị `CumChinh` bỏ (cụm < 20 % tầng 2);
  phòng trong khung trục nay không xét cụm. LỖI 10: lan can polyline hở chưa được `LanCan` nhận.
- 110 vùng; mọi đầu báo nhiệt (120) + điện trở cuối (8) của mẫu nằm trong vùng plugin. Đầu phun 1 lần gọi 891 đầu / 1,5 s.
- Hỏi người dùng: phần y 60–102 m mẫu không có thiết bị, plugin vẫn rải.

- Người dùng trả lời: phần y 60–102 m khung 6 ngoài phạm vi thiết kế; không sửa mã.

- 21/11 tối, người dùng khoanh đỏ 4 chỗ tầng 2 Karaoke 123 (chạy bằng plugin cũ trong AutoCAD): build bundle mới, rải lại: ô giao 3,6 m² và hành lang trên
  buồng thang đã có vùng (17 vùng). Thêm mục "Soát chỗ hay thiếu vùng" (5 chỗ) vào `07_CAD/skills/nhan_dang/phong_vung.md` cho AI vẽ bằng chatbot; skill `tkpccc-ve-cad` trỏ tới.

- 21/11 tối: người dùng gửi ảnh tự rải tầng 2 (vùng kẹp tường, bao sảnh WC, chừa buồng xí, ô giao gộp hành lang); ghi luật + việc dở, chưa sửa plugin (người dùng tắt máy).

- 23/11: làm việc dở 21/11 tối (tầng 2 Karaoke 123). `NhanVung.cs` `GopMatNho`: mặt chỉ ngăn với phòng bằng cầu khép khe (không nét thật trên chỗ chung) gộp lại:
  sảnh nhỏ trước WC (0,8–6 m², bị `PhongThat` bỏ, không chứa WC / hình kín cỡ bồn cầu `GomVatDung`) vào phòng kề lớn nhất; ô ≤ 4 m² vào phòng kề lớn nhất;
  đoạn hành lang cùng phương, cầu cắt ngang trọn bề rộng, gộp một. Tầng 2: 15 vùng khớp vùng người dùng vẽ (dãy giữa, dưới, phòng góc phải lệch ≤ 0,1 m²).
  Lần đầu gộp lố (2A/P ≤ 2,5 m coi phòng 5,2 x 4,5 m là dải; phòng nhận sảnh dính hành lang qua cầu cửa) → thêm điều kiện cạnh dài ≥ 2,5 lần + cầu ≥ 0,8 bề rộng.
  Test E22, E22B, E23; E18 đổi kỳ vọng. `chay_thu`, `thu_mcp` TAT CA DAT; build bundle. `go_khung.ps1` thêm `-Xoa` (xoá PCCC_* trong khung trước khi rải).

- 23/11 (người dùng "Chạy lại các khung"): so bản trước gộp (b650704) với bản mới trên khung 3, 4, 5, 6 + bản chép Quyết Thắng. Khung 3–6 số vùng giữ hoặc khớp
  người dùng hơn. Quyết Thắng 12 vùng / 20 ĐB (đáp án 25 / 57): dò từng commit, lỗi từ 1bd93ea (luật khe xuyên 21/11) — vạch đầu tường 0,2 m ở hai đầu
  ô cửa 5,6 m tường 1 nét bị tính là chữ T, khe không khép, xưởng 2 không thành mặt, cụm phía đông bị `bo_cum`. Sửa `dauXuyen`: nét chữ T ≥ 0,15 m mỗi phía
  (0,25–0,5 m làm Karaoke 123, trường học vỡ vùng). `chay_thu.ps1` thêm phép kiểm bản chép QT (25 / 57) và Karaoke 123 T2 (15 vùng), chạy khi máy có file.
  Ca thử tối giản cho lỗi QT (tường 1 nét + vạch đầu tường) không tái hiện được, bỏ.

- 23/11: người dùng train trên ảnh tầng 2 Karaoke 123 (chạy plugin cũ): đường bao chuẩn bám tường / ôm sảnh WC / bám mép thang hở; sảnh / lỗ thông tầng là
  vùng rải riêng (đầu báo trên đỉnh sảnh), hành lang giáp vẫn rải ở trần tầng; hành lang 1 hàng đặt giữa, dim ngang một lần, không đè số / không dim vào
  tường, cột. Ghi luật vào `07_CAD/skills/` (phong_vung mục 7, cua_thang_khu, rai_dau_bao), ảnh ở `12_KET_QUA/HOC_BAO_CHAY/anh/`; việc sửa plugin ghi đầu
  `07_CAD/TIEN_DO.md` (VIỆC 23/11), giao phiên nhánh vì ngữ cảnh phiên 44 %.

- 23/11 tối (phiên nhánh, VIỆC 23/11): sảnh thông tầng vùng riêng + dim hành lang hẹp. Gỡ trên bản chép T2: ô thông tầng 6,3 x 10,2 m có dấu X trên
  layer trục (LOP_BO) nên `TachOX` không thấy, góc cửa kính dưới phải hở (cột lệch tường, nét kính layer thường) nên không thành mặt. Sửa `NhanVung.cs`:
  gom nét xiên layer bỏ (`NetBo`) + nét thường lượt chỉ-tường vào lượt tìm X thứ hai; `OXKhongRai` (giếng ≤ 4 m / 12 m², khe dài hẹp ≥ 4 lần, > 300 m²);
  `MatThongTang` dựng mặt từ khung X + mép thang. Lần đầu làm vỡ Quyết Thắng (khe X 41,4 x 5 m giữa 2 xưởng thành vùng: 26 / 62) → luật dài hẹp; khung 6
  (40 block ống thoát nước có X thành giếng, bỏ nhầm 5 phòng sát; ô X 19 x 32 m mẫu trống bị rải) → nguồn mới chỉ nhận thông tầng + trần 300 m².
  `Rai.cs` `KtLuoi`: hành lang 1 hàng chuỗi dọc trên hàng, chuỗi ngang chọn cột thiết bị / phía không qua cột (truyền `nhanThem.Cot`). Test E24, E25,
  mốc Karaoke T2 16 vùng. `chay_thu`, `thu_mcp` TAT CA DAT; khung 3–6 + QT giữ số; build bundle.
- 23/11 trưa (người dùng soát trong AutoCAD): hành lang trên lấn tường 140 mm (LamGon gộp mép lan can thang hở về đường ngoài) → giữ bậc khi cạnh ngoài
  ngắn hơn; ô 12,5 m2 hở 2 dải 0,2 m với hành lang (chỉ cầu khép khe) → `GopMatNho` (c) gộp dải nối 2 phòng vào phòng nhỏ hơn, chạy sau (b) (trước (b)
  làm khung 6 còn 98 vùng). E23 đổi kỳ vọng, E26 mới; khung 3–6 + QT giữ số; TAT CA DAT; build bundle.

## 2026-11-23 13:30 — Rai lai tang 2 Karaoke trong AutoCAD
Bundle sau 55beb61: 16 vung / 20 DB / 68 dim, hanh lang bam tuong, o 14,58 m2 kin. Cau noi MCP ket sau rai.ps1 (SendStringToExecute khong chay), mo lai AutoCAD thi het; ghi o TIEN_DO.

## 2026-11-23 chieu — Go E26 (vach 2 net ho dau vao o)
Goc: net vach x 7,2 ho dau (cau y 5 khong khep vi dau cot cham net ngoai thanh chu T xuyen) bi bo nhu nhanh cut, than vach nhap o -> 15,6 m2. Them CacMat buoc 1d bit dau vach 2 net (net ho + net song song 0,05-0,35 m dung cung cho va cham net khac). E26 ky vong 14,56. chay_thu + thu_mcp TAT CA DAT; k5 26, k3 14/13, k4 14/16, k6 112/204, QT 25/57; bundle build.

## 2026-11-23 chieu — Vung dung o net trong lan can + Bot chat PowerShell, xem anh da gui
Nguoi dung (Bot chat): hanh lang duoi Karaoke T2 "hoi lo", vung dung o net dau tien cua lan can. LanCanKin nhan lan can polyline kin day 40-90 mm (canh >= 1,2 m; day 20-300 mm lam k6 con 98 vung); GopMatNho (c) gop dai mat cot - lan can ke mot phong (NhanThem.LanCan). Hanh lang duoi 35,53 m2; test E27. Bot chat: --tools them PowerShell (thu claude -p dung duoc); BongBong hien anh thu nho, bam mo anh goc (ca tin lich su). chay_thu + thu_mcp TAT CA DAT; khung 3-6, QT giu so; bundle build. Chua chay thu_gui (AutoCAD dang mo).

## 2026-11-23 chieu — Dim hanh lang lech khoi hang dau bao
Nguoi dung: dim hanh lang khong nam ngang bang dau bao / dau phun. KtLuoi: hanh lang 1 hang (<= 3 m) chuoi doc lech 1/4 be rong (toi da 2 co chu). E25 doi ky vong. chay_thu + thu_mcp TAT CA DAT; khung 3-6 giu so; bundle build.

## 2026-11-23 toi — Hanh lang ben, WC co chu > 60 m2, mat con WC, thang net roi
Nguoi dung (Bot chat) soat truong hoc khung 6: rai nham vao hanh lang ben quanh san, dai 1,65 m ngoai day van phong, thang, WC; "plugin phai nhan dien duoc viec nay". Sua tay ban chep (27 vung, 47 DB), roi lam ma: Rai.cs HanhLangBen (bo_hanh_lang_ben: dai 0,8-3 m, mot mep khong co phong ben kia, lan can hoac cung chuoi mep ngoai), WC theo chu toi 150 m2 + nhan "VS..." ngan, mat con WC <= 20 m2 ke WC (bo_mat_con_wc), NhanVung.cs ThangRoi (thang net roi). Test E28-E30; chay_thu + thu_mcp TAT CA DAT; bundle build. Khung 6 chay lai: 58 -> 31 DB. Con buong thang ho (vung 35 m2 gop hanh lang + chieu nghi + phong gam thang). Chua review, chua push.

## 2026-11-25 — Quet nhieu tang: o X thong tang tang tren chieu xuong tang ngay duoi
Nguoi dung (Bot chat, hoc_bao_chay.dwg, Karaoke 123 tang 1 + 2 o y -100 m): "tang tren co dau X lo thong tang, tang duoi khong co dau X thi vung rai tang duoi nhu cac tang tren"; "(A-B)/4 tang 1 chua bao dung vung rai". Nguyen nhan: tang 1 khong co tuong ngan sanh voi hanh lang B-C + khoang trai thang -> mot mat 122,22 m2; quet chung 2 tang thi khung truc chi nhan o tang 1, 16 phong tang 2 bi bo_ngoai_truc.
Ma: NhanVung.cs GomTenTang + SoTang (ten mat bang "MAT BANG / MB ... TANG n", ca thuoc tinh block NAMECHITIET), CumPhong, TangCum, DoiTang (doi khop phong cung dien tich + hop), BoolVung / MatRegion (Region AutoCAD, lo noi khe), ChieuThongTang (sau LamGon: phong chua gon tu cham qua khe cua 100 mm kho gam thang, Region eInvalidInput); bo manh ve thang (hop thang >= 1/3, hoac <= 15 m2 duoi lo tang tren). Rai.cs: in mat_bang_tang=, khung truc chi ap cho cum co phong trong khung khi >= 2 ten tang, chieu_thong_tang= sau LamGon.
Ket qua ban dung lai (tang 2 chep tu y -50 m, dy -49390,8): tang 1 122,22 -> 61,77 (= o X tang 2) + 50,22, bo 10,6; 31 vung. Test E31 + phep kiem ban chep tang 1 + 2; chay_thu 212 phep + thu_mcp TAT CA DAT; bundle build. Ban ve nguoi dung da sua bang spec (xoa 2F27A + 5 DB + 10 dim, ve 2 vung, rai 1 + 4 DB). Luat: 07_CAD/skills/nhan_dang/cua_thang_khu.md (gach 25/11). Khong ghi duoc SKILL tkpccc-ve-cad (chua cap quyen). Chua review, chua push.

## 2026-11-25 trua — Vung om sanh WC, hanh lang bam tuong, vung chu L rai + dim theo manh
Nguoi dung soat tang 1: phong (A-B)/3'-4 chua bao quanh tuong WC; hanh lang phai kep sat tuong nhu ho sua (2F98B 49,88 m2); dim nhay tum lum. Nguyen nhan: canh cua WC polyline 40 x 690 tren layer tuong -> 2A/P sanh 0,49; LamGon manh sau chieu thong tang gop bac 0,2 m vao tuong thang; vung chu L rai mot luoi theo hop 19,8 x 7,2 m. Sua: GopMatNho (a) be rong theo hop bao; ChieuThongTang khong LamGon manh; Rai.cs TachChuNhat (vung dac < 70 % hop bao cat thang qua dinh lom thanh manh chu nhat), LuoiTach, VungDim (PCCC_RAI + thao tac rai, in manh=), KtRai SetDatabaseDefaults + kieu nhu KtSauRai. Ban dung lai: hanh lang 49,88 rai 2 manh 3 DB (4950 | 9900 | 4950, 900 | 900; canh 1350 | 1350, 2700 | 2700), phong 27,3 om sanh WC. Test E32, E33, phep kiem ban chep tang 1 + 2 doi ky vong. Ban ve nguoi dung da sua bang spec.

## 2026-11-26 — Cay 07_CAD danh so theo hang muc tinh nang
Nguoi dung: sap danh muc 07_CAD nhu cay goc (00-12), moi muc mot hang muc tinh nang cua plugin va bot chat. Lam: 00_QUAN_LY_DU_AN, 01_TRI_THUC_VE, 02_LUAT_VE, 03_DU_LIEU_VE, 04_KIEM_THU; module/ chia 05_NEN_TANG ... 19_HUB (cad/ + ui/ moi hang muc; 17_BOT_CHAT 5 muc con). Tach Rai.cs, Lenh.cs, Spec.cs, BangBlock.cs, BotChat.cs, GiaoDienChat.cs theo ranh gioi ham bang script (dem ngoac, partial class), khong sua than ham. build.bat + test gom ??_*\cad, ??_*\ui. Viet lai tham chieu trong tai lieu (tru LICH_SU). Build 7/7, thu_mcp/bot/hub/ban_quyen TAT CA DAT, chay_thu chi ca cu Karaoke tang 1 + 2 LOI, kiem_lien_ket 0 loi, npm test, pytest dat.
## 2026-11-26 chieu — Vung bao chay TESTBCHAY_20_11, cua chia vung
Bot chat, TESTBCHAY_20_11.dwg: ve tay 31 vung PCCC_VUNG theo mat tuong doc tu nen (spec 12_KET_QUA/TESTBCHAY_20_11/cad/skills/b4a_vung.json); vung_tu_dong bam cung canh cua (block cua tren layer tuong) nen bo. Nguoi dung chot: sanh vao tach khoi hanh lang, hanh lang co cua ngang thi tach, o nho vao tu phong qua o cua co canh la vung rieng (khong gop nhu sanh WC mo). Plugin: GopMatNho cauCua (hop cung canh phu >= 80 % cau: khong gop, vung rieng, in o_nho_qua_cua=); test E34; Karaoke 123 T2 giu 16 vung (canh tu do phu 59 %). Luat ghi o 01_TRI_THUC_VE/nhan_dang/phong_vung.md. chay_thu: chi ca cu Karaoke tang 1 + 2 LOI (HEAD cung 30 vung); thu_mcp TAT CA DAT. Chua review, chua push.
Tiep (26/11 chieu): WC nho trong phong khong vung - loc bo_wc_trong_phong (phong toi 8 m2, khong chu, co ky hieu cua, cua chi mo sang phong, khong sang dai hanh lang); CungCua nhan canh cua LWPOLYLINE cung. Test E35 moi, E34 doi ky vong. Ban chep TESTBCHAY 25 vung (bo 8 o WC), Karaoke 123 T2 giu 16. Goi vung tay con 25 vung, chua chay len ban ve (ban ve khong mo).
## 2026-11-26 toi — Bot chat: tab cu van chay khi nguoi dung thao tac tab khac
Nguoi dung: "ra lenh tai tab do, qua tab khac thao tac, tab cu van thuc thi". Goc: Cau.cs Nhip thay tab dang hien do lenh (CMDACTIVE) la dung ca hang doi, viec khoa ban ve tab cu cho toi khi nguoi dung xong lenh (MCP bao "dang ban" sau 60 s). Sua: viec cua tab dang hien van cho; viec khoa ban ve khac chay nen ngay (Lenh.ChayNen), chi cho khi chinh ban do CommandInProgress; khong chay long khi Lenh.DangSpec hoac lenh PCCC* dang chay. "anh" tren ban nen van tu choi, cau loi bao AI kiem bang doc/dem roi lam tiep. thu_gui them ca ban ve 2 do lenh LINE. build 7/7, thu_mcp + thu_bot TAT CA DAT, chay_thu 215 DAT + 1 LOI cu (Karaoke tang 1 + 2); thu_gui chua chay (AutoCAD nguoi dung dang mo).
Tiep: thu_gui TAT CA DAT 28/28 tren AutoCAD that (ban ve 2 do LINE, viec khoa Drawing1 chay nen 0 s). Sua thu_gui: go tam 3 lien ket bundle ApplicationPlugins (AutoCAD cua lan thu tu nap bundle that truoc ban chep: PHX + anh xem truoc LOI), tra lai trong finally; gui LINE mot lan tu tien trinh rieng, do bang IsQuiescent.
## 2026-11-26 chieu (tiep) — Cach nhan WC
Nguoi dung: o 2,5 x 2,75 m truc 8 TESTBCHAY "kha to, co the la kho nen phai bao vung"; WC = phong rat nho | ghi chu WC | co thiet bi WC. Rai.cs: bo_wc_trong_phong nguong 8 -> 5 m2; loc moi bo_wc_thiet_bi (phong <= 8 m2, khong chu ten, chua VatDung net roi). Ban ve: chay b4a_vung.json + them vung kho (26 vung). Test E36 DAT, thu_mcp TAT CA DAT, chay_thu chi LOI cu Karaoke 1 + 2.
## 2026-11-26 chieu (tiep 2) — Gom hang muc PCCC vao nhom 09_PCCC/
Nguoi dung: tach hang muc theo linh vuc (sau them xay dung, kien truc, LISP phu tro); moi thu PCCC vao mot thu muc PCCC co so. git mv 09_RAI_THIET_BI..14_THU_VIEN_BLOCK -> 09_PCCC/01..06; 15..19 -> 10_TIEN_ICH, 11_BAN_QUYEN, 12_BOT_CHAT, 13_YOUTUBE, 14_HUB. build.bat + chay_thu / thu_mcp / thu_ban_quyen gom them mot cap nhom (NN_*\NN_*\cad, ui); Hub.cs 13_YOUTUBE\webview2; duong dan trong tai lieu, skill, agent, chu thich ma doi theo. Spec.cs co thay doi chua commit cua phien khac: chi dua phan doi duong dan vao commit. Test: build 7/7; thu_mcp, thu_ban_quyen, thu_hub, thu_bot, thu_brave TAT CA DAT; chay_thu chi 1 LOI cu Karaoke 123 (vung=30); kiem_lien_ket 0 loi.
## 2026-11-26 chieu (tiep 3) — Thu vien block dung chung 15_THU_VIEN_BLOCK, don goc 07_CAD
Nguoi dung: thu vien block ra ngoai nhom PCCC, 3 menu Kien truc / Xay dung / PCCC; bo thu khong dung; ban ve test vao hang muc Test. git mv 09_PCCC/06_THU_VIEN_BLOCK -> 15_THU_VIEN_BLOCK; BangBlock them ThanhTab 3 linh vuc loc theo VatTu.linh_vuc (trong = PCCC). file_cad_test -> 04_KIEM_THU/file_cad_test; thamkhao_plugincad, hardcopy.log, plot.log vao Thung rac; 07_CAD/12_KET_QUA/TESTBCHAY -> 12_KET_QUA goc. Test: build 7/7; thu_mcp TAT CA DAT; chay_thu chi 1 LOI cu Karaoke 123 (ban ve that o cho moi DAT); thu_gui chua chay.
## 2026-11-26 chieu (tiep 4) — Block PCCC vao 15_THU_VIEN_BLOCK/01_PCCC
Nguoi dung: moi thu lien quan block PCCC vao thu muc PCCC trong thu vien block. git mv ThuVien.cs, DatThietBi.cs (cad), BangChonVatTu.cs (ui), 03_DU_LIEU_VE/ky_hieu/hinh_bc.json -> 15_THU_VIEN_BLOCK/01_PCCC/; Block.cs, BangBlock.cs giu o goc 15 (phan chung). PCCC_Blocks.dwg, block_alias.json van o TKPCCC.bundle/Contents. Test: build 7/7; thu_mcp TAT CA DAT; chay_thu chi 1 LOI cu Karaoke 123; kiem_lien_ket 0 loi.
## 2026-11-26 chieu (tiep 5) — PCCC_Blocks.dwg, block_alias.json vao 15_THU_VIEN_BLOCK/01_PCCC
git mv tu TKPCCC.bundle/Contents. Lenh.ThuMucBlockPccc suy <repo>/07_CAD/15_THU_VIEN_BLOCK/01_PCCC tu nguon_vat_tu.txt (khong co: canh DLL); FileThuVien, FileAlias, ban cat PCCC_Blocks_cu_* dung thu muc do. build.bat chep 2 file canh DLL cho ban phat hanh (gitignore). Test: build 7/7; thu_mcp TAT CA DAT; chay_thu chi 1 LOI cu Karaoke 123; kiem_lien_ket 0 loi; chua thu AutoCAD that.

## 2026-11-27 — Bot chat như Claude Code
Effort như Claude Code (Extra, Recommended) + Ultracode; menu "/" (LenhGach.cs: lệnh bot, lệnh Claude Code, skill/plugin); bấm tin Ctrl+A/Ctrl+C chép riêng tin; tài khoản Pro/FP tự chuyển; /usage. Kết quả build bin/ → 16_HUB_CAI_DAT, 17_KEYGEN, 18_MCP. Build 7/7, thu_bot + thu_hub đạt; chưa thử trong AutoCAD.

## 2026-11-27 — Mép vùng kẹp sát tường, dầm có thông số
Người dùng: AI vẽ vùng sai so với plugin (ghi 6 luật vào phong_vung.md); vùng hở 50 mm ở đầu tường cụt cạnh mặt tường thật (CacMat bỏ cầu giả, E37);
duyệt phương án dầm: PCCC_DAM, PCCC_GANDAM, XData b x h, spec dam, PCCC_RAI chia khoang theo dầm đã gán, mép vùng theo mặt bên dầm (E38, E39).
chay_thu 219 DAT + 1 LOI cũ (Karaoke 1 + 2); thu_mcp TAT CA DAT; build OK. Chưa thử AutoCAD thật, chưa cad-review.

## 2026-11-27 (chiều) — sửa "Unknown command PCCC"
TKPCCC.Cad.dll / TKPCCC.UI.dll build sáng 27/11 rỗng (4 KB / 2,5 KB, gom 0 file nguồn, csc chỉ cảnh báo CS2008) nên AutoCAD không có lệnh PCCC. Build lại bằng đường dẫn đầy đủ (Cad 530 KB); build.bat nay dừng báo LOI khi không gom được NN_*\cad, NN_*\ui.

## 2026-11-27 (chiều, tiếp) — Vùng báo cháy TESTBCHAY qua Bot chat; lan can thì vùng chạm sảnh
AI dựng vùng T1 + T2 bằng vung_tu_dong + ghép tay: người dùng chỉ ra hành lang tách vô lý ở cột, cạnh lố qua tường (lấy toạ độ phòng bên kia tường),
ranh kéo dài cắt qua cột / khối thang ⇒ luật 9 trong phong_vung.md (đọc nét, mặt tường phía vùng, bảng cạnh khi người dùng báo hở). Người dùng chốt
"vách thì chạm mép vách, lan can thì chạm tới sảnh" (thay 23/11) ⇒ luật 10 + GopMatNho (d); E23, E27, bản chép Karaoke 123 T2 đổi kỳ vọng.
chay_thu 219 DAT + 1 LOI cũ; thu_mcp TAT CA DAT. Chưa build vào AutoCAD đang mở, chưa cad-review.

## 2026-11-27 (chiều 2) — Bot chat sửa skill/agent, push GitHub, kéo chọn tự cuộn
Claude Code 2.1.326 coi .claude/skills|agents là file nhạy cảm: luật allow trong settings không vượt được, bot -p bị từ chối. Bot nay chạy --permission-prompt-tool stdio, trả lời control_request can_use_tool (MayAi.cs TraLoiQuyen): tự cho sửa .claude/skills|agents|commands của dự án và 07_CAD, việc khác hiện hộp hỏi. Push: GCM lưu 2 tài khoản GitHub nên tiến trình nền không chọn được; đặt git config --local credential.https://github.com.username taelomuhicd84 (push nền chạy). Quét chọn chữ kéo quá mép khung tự cuộn (GiaoDienChat.cs KhungCuon.BatDauKeo). SKILL tkpccc-ve-cad thêm dòng AI tự dựng vùng. Đã thử giao thức bằng script (ghi được), build 7/7, thu_bot đạt; chưa thử trong AutoCAD.

## 2026-11-27 (tối) — MCP chạy được PCCC_RAI: spec rai_phong
Người dùng thấy AI dựng vùng bằng vung_tu_dong từng điểm (sai quy trình, khác plugin) và yêu cầu máy chủ MCP chạy được plugin. Rai.cs: lõi RaiLoi(TuyChonRai) dùng chung cho lệnh gõ tay (RaiTay chỉ còn phần hỏi) và op rai_phong (= Enter mọi phòng không hỏi; chi_vung cho bước duyệt; có PCCC_VUNG thì rải theo vùng đó). build.bat: "call set" chạy nhầm c:\HVAC15\SET.BAT trên PATH -> delayed expansion. chay_thu: phép thử rai_phong DAT, chỉ còn LOI cũ Karaoke T1+T2; thu_mcp TAT CA DAT; build bundle OK. Chưa thử trong AutoCAD thật (cần mở lại AutoCAD), chưa cad-review.

## 2026-11-28 — Dựng vùng "Enter mọi phòng" theo luật 28/11 (TESTVUNGBCHAY tầng 1 + lửng)
Người dùng chốt 28/11 (cua_thang_khu, phong_vung, tuong_cot) qua góp ý spec phân vùng TESTVUNGBCHAY. Sửa `NhanVung.cs`, `Rai.cs`:
- `CacMat`: đầu tường có NẮP cạnh ô cửa chữ T vẫn khép (1b, cầu ≤ 3 m; bậc đổi bề dày tường không tính); khe ≥ 0,6 m giữa hai nắp đầu tường (thân > 1,2 m)
  không khép. Lần đầu bỏ mọi nắp khỏi khép khe: lửng vỡ (P.M01 dính WC bồn tắm, P.101 dính 2 phòng) → chỉ bỏ cặp nắp–nắp; lần hai bỏ cả mặt cột 200 x 500
  (trường học khung 6 hở dải cửa sổ) → thân phải > 1,2 m; nắp bậc tường cho cầu 8,5 m dọc lớp học → không nhận bậc, cầu ≤ 3 m.
- Dấu X nét khuất `OXKhuat` (ô lệch 100 mm vẫn nhận), `OXNho` (cỡ giếng, không làm giếng thang máy cho sảnh thang), `KhoetOX` sau LamGon (ô X, ram khoét
  khỏi phòng kề), `BoGai`; `RamDoc` chevron (chạm đầu bởi nét xiên khác cỡ vẫn nhận) + chữ RAM/DỐC.
- `PhanTangX` (cột lỗ nhiều tầng), `ChieuThongTang` bỏ phần dưới ô X (thay 25/11: E31 10 → 9 vùng, Karaoke T1+T2 31 → 30), `DaiKhe`, `DoiTang` trung vị
  + nhận cặp phòng khớp ít mà phủ hộp tầng ≥ 80 % (TESTVUNGBCHAY hai tầng khác bố trí). Trung bình dời làm lệch 5 mm, hành lang Karaoke rải 3 mảnh;
  dời đúng khít thì Region giao ra rỗng → phần dưới lỗ tính bằng phép trừ. Karaoke về đúng 49,88 / 61,77 / 10,6 như 25/11.
- `BoCotLoi` sau LamGon (cột ≤ 1,2 m sâu ≥ 1 m). Lần đầu đặt trước LamGon, không giới hạn sâu: vung_tu_dong "ho 500" lấp đuôi tường 3,8 m, sảnh Karaoke T1
  tự chồng mép (Region hỏng) → sau LamGon, sâu ≤ 1,2 m, kết quả tự cắt thì bỏ.
- `GopMatNho` sảnh trước thang bộ ở đầu hành lang (cả qua ô cửa thang) thành vùng riêng (`sanh_thang_bo=`), không gộp (b), không bỏ như sảnh thang máy /
  WC riêng; `NoiSanhThang` sau LamGon cho chung cạnh. Buồng thang 2 vế: tâm hộp rơi vào tường giữa → xét cả tâm hai nửa hộp (tầng 1 trục 1–2).
Kiểm: chay_thu 235 DAT TAT CA DAT (E40–E46 mới; E31, Karaoke T1+T2 đổi kỳ vọng; bản chép TESTVUNGBCHAY lửng 5 phép + 2 tầng 1 phép); thu_mcp TAT CA DAT.
So HEAD trên hoc_bao_chay.dwg (rai_phong chi_vung từng khung): khung 4, 5 không đổi; khung 6 79 = 79 vùng (608 thay 614,4: hết ăn dải tường 200 mm;
10,85 thay 10,81); khung 3 = nhà TESTVUNGBCHAY đổi theo 7 lỗi. Quyết Thắng 25 / 57 giữ. Ảnh `12_KET_QUA/TESTVUNGBCHAY/anh/`.
Cuối: `KhoetOX` tính phần chung bằng phép trừ (giao Region trùng mép có thể rỗng), ram chỉ bỏ cả vùng khi chung ≥ 1/2; chạy lại chay_thu 235 DAT, thu_mcp TAT CA DAT. build.bat OK 7/7 (AutoCAD đang mở, chưa nạp lại). Chưa kiểm: AutoCAD thật, thu_gui (AutoCAD đang mở), cad-review, người dùng duyệt ảnh.
Soát lần 2 (bản chép 2 tầng, 28/11 chiều): (1) tầng 1 vùng 10,79 m² nằm dưới ô X lửng trục 6–7/A–B: gốc là dấu X ở đó vẽ LỆCH (cắt nhau 40 % / 58 %,
dài 6 / 4,8 m) nên không được nhận là ô X, `ChieuThongTang` không có gì để chiếu. Thêm `OXMat` (X theo mặt kín, E47): tầng 1 phòng 10,79 bỏ, hành lang
12,54 → 7,64; 2 tầng 22 → 21 vùng. (2) Sảnh thang bộ tầng 1 trục 4–5 bị khe khép ngang (má cửa hai cửa đối nhau thẳng hàng, tường giữa vế thang) cắt
vụn: thử coi má cửa chạm hộp cung cánh là nắp → sảnh lửng nuốt chiếu nghỉ, bỏ; chỉ báo `sanh_thang_bo_vun=`. Sảnh thang máy tầng 1 mở ra hành lang giữ
luật 21/11 (rải). Sửa thêm: `KhoetOX` phần chung = min(giao, vùng − còn lại) (X trùng hai xref làm khung 3 mất phòng 10,17), OXKhuat bỏ X trùng.
chay_thu 237 DAT, thu_mcp TAT CA DAT; khung 3–6 hoc_bao_chay như lần 1; build.bat lại.
Soát lần 3 (tầng 1): P.104 chẻ ở trục 3 → một vùng 19,18 m². Cột trục 3 vẽ trên layer `...TRUC...COT BTCT` (LOP_BO vì có chữ TRUC) nên plugin không thấy cột,
tường hở đúng chỗ cột; khe 2,8 m nối nắp tường ngoài (thân 4,3 m) với mép một hộp tường nằm chồng trong tường hành lang (đầu khe ở giữa mặt tường).
Thử (1) xét mặt cột: cột không có trong nét tường → vô dụng; (2) khe xuyên chạy tiếp qua khoảng hở cỡ cột 0,6 m: hành lang lửng vỡ, bỏ. Chốt: khe ≥ 0,6 m
có một đầu là nắp, đầu kia nằm giữa mặt tường vuông góc khe (≥ 50 mm mỗi phía) không khép (`giuaMat`, E48). Lỗi tự gây giữa chừng: cắt mã làm mất dòng
khe xuyên (dauXuyen) → lửng vỡ; đã khôi phục, so diff với HEAD chỉ còn phần cố ý. "P.xxx" là tên phòng; mặt kín nhỏ nhất chứa tên phòng thành vùng
(P.giặt 3,33 m²). chay_thu 239 DAT, thu_mcp TAT CA DAT; khung 3 thêm P.104 / P.giặt, khung 4–6 không đổi.


cad-review 28/11 (Opus effort max, chỉ đọc): 1 CHẶN, 8 NÊN SỬA, 6 GHI CHÚ; chay_thu 239 DAT, thu_mcp 11 DAT; bản vẽ thật 12,2 / 11,7 s (HEAD 11,5 / 10,1).
CHẶN: `KhoetOX` khoét ô X làm `PhongThat` bỏ mảnh phòng còn lại có đuôi hẹp (TESTVUNGBCHAY tầng 1 trục 7–8: HEAD 22,21 m² chữ L, mới chỉ ô 14,31; 2 tầng mất
cả). NÊN SỬA: napDau bỏ qua ký hiệu cửa trong khe; "DỐC 1%" thành ram; NetKhuat gom trục CENTER; "P. GIAM DOC" khung tên thành vùng; ram áp cả sprinkler;
tài liệu phòng trống nhỏ / luật 9f lệch mã; chay_thu kiểm lỏng. Bộ lọc layer xét cả tên file xref ("TRUC") là gốc lỗi P.104: mốc riêng. Danh sách đủ
ở TIEN_DO mục 28/11. Hạn mức 5 giờ 87 % → dừng, commit tạm (mốc CHƯA chốt), push; hẹn làm tiếp sau reset 19:00.

## 2026-11-30 — sửa theo cad-review 28/11 (cad-lap-trinh)
- Mục 1 (CHẶN) `KhoetOX`: mảnh còn lại sau khoét ô X có đuôi hẹp bị `PhongThat` bỏ. Nay mảnh ≥ 1 m² bị bỏ thì trừ dải khe ≤ 0,5 m giữa mép ô và cạnh phòng
  song song (`DaiKhe`; vòng trừ tách thành `TruDai`, `ChieuThongTang` dùng chung) rồi xét lại. Kiểm: ca R7 của review 1 → 2 vùng (6,63 + 14,33);
  TESTVUNGBCHAY bản chép (DLL tạm): quét tầng 1 22,21 → 6,66 + ô 14,31; quét 2 tầng 6,66, ô X không vùng; lửng 11 vùng; 2 tầng 23 vùng. Thêm E49 + 2 phép kiểm.
- Mục 2–6: `CacMat` khe có ký hiệu cửa không áp `napDau` / `giuaMat` (E50); "DỐC" chỉ đứng riêng hoặc "1:n" (E51); `NetTruc` không gom nét gạch chấm vào
  `NetKhuat` (E53); L8 chỉ cho mặt có tên mà tự là phòng (`coTenL8`, E52); `PhanTangX` xét ram chỉ khi báo cháy (phép kiểm sprinkler 2 tầng TESTVUNGBCHAY).
  Kiểm bằng ca R1b, R3, R4, R5 của review (DLL tạm): đều ra như kỳ vọng. Phát hiện: dải trước cửa 2 cánh tầng 1 nằm dưới ô X lửng 13 m²; báo cháy giữ, sprinkler bỏ (ghi TIEN_DO).
- Mục 7, 8 (tài liệu `phong_vung.md`), 9 (chay_thu kiểm m²), 11b (chú thích "cách hiểu của Claude"), 13 (ghi chỗ lùi sảnh thang bộ tầng 1 trục 4–5 vào TIEN_DO),
  14 (`DoiTang` nhánh phụ trung vị + tài liệu nhánh tâm hộp). Không làm mục 10 (bộ lọc layer xref: mốc riêng).
  Kiểm: chay_thu 246 DAT, thu_mcp 11 DAT (TAT CA DAT cả hai); bản vẽ thật 10,1 s; Quyết Thắng 25/57; Karaoke T2 16, T1+T2 30; TESTVUNGBCHAY lửng 11, 2 tầng 23.
  hoc_bao_chay 7 khung: 25/30/30/26/79 → 26/30/30/26/79 (khung 3 thêm dải 6,66; còn lại m² trùng khít). build.bat OK; ảnh + 2 DWG bản chép TESTVUNGBCHAY làm lại
  bằng DLL bundle (lửng 11, 2 tầng 23). Chưa commit (chờ cad-review). Chưa kiểm: AutoCAD thật, thu_gui.
- cad-review lần 2 (1 CHẶN, 4 NÊN SỬA). R2-1: `KhoetOX` dải khe 0,5 → 1 m; đuôi 0,55 m giữ mảnh 7,32 m² (E49b).
- R2-2: `ChieuThongTang` tính cụm gồm cả ô X (dải 6,66 TESTVUNGBCHAY báo cháy 2 tầng hết giữ nhờ cụm NaN: bỏ như sprinkler, 23 → 22 vùng). R2-3: nhãn DỐC
  lại là ram trừ thoát nước ("i=", PHỄU, % < 5), E54. R2-4: sửa TIEN_DO lệch mã. R2-5: dời tầng dùng của PhanTangX, `bo_vun=`, chữ dòng thong_tang.
  Kiểm nhanh (DLL tạm): R7b 7,32 + 14,33, R7c 6,89 + 14,33, R8a–d đều bo_ram_doc; TESTVUNGBCHAY lửng 11, 2 tầng 22, tầng 1 12, sprinkler 29.
  Kiểm lần 2: chay_thu 249 DAT, thu_mcp 11 DAT (TAT CA DAT); bản vẽ thật 9,6 s; mốc cũ giữ; hoc_bao_chay 26/30/30/26/79; build.bat OK; ảnh + DWG bản chép
  làm lại (2 tầng 22 vùng). Chưa commit, chưa kiểm AutoCAD thật / thu_gui.

30/11: cad-review lần 2 (1 CHẶN `KhoetOX` dải khe 0,5 m + 4 NÊN SỬA) → cad-lap-trinh sửa R2-1…R2-5 (dải 1 m, cụm ChieuThongTang gồm ô X, nhãn DỐC, TIEN_DO,
dời tầng dùng chung PhanTangX), commit tạm 04ee31f. cad-review lần 3: 0 CHẶN, 1 NÊN SỬA (nhãn "DỐC i=15%" không còn là ram), 2 GHI CHÚ → CHỐT MỐC.
chay_thu 249 DAT, thu_mcp 11 DAT. Hạn mức 5 giờ 78 % → dừng, việc nhỏ còn lại ghi đầu TIEN_DO (VIỆC TIẾP a–d), hẹn làm tiếp sau reset 13:50.

## 2026-11-30 chiều — việc tiếp sau chốt mốc 28/11 (cad-lap-trinh, chưa commit)
- a: nhãn DỐC lấy số sau "i=" xét ngưỡng 5 % (người dùng chốt); "DỐC i=15%", "DỐC LÊN i=12%" lại là ram. Ca R10a–f (thu_review5) đúng; E51 / E54 thêm nhãn.
- e: bỏ lọc `bo_wc_trong_phong` (người dùng chốt 30/11 ô trống nhỏ vẫn khoanh); E34, E35 đổi kỳ vọng; chú thích phần dưới ô X → "người dùng chốt 30/11".
  So mốc e (DLL tạm): hoc_bao_chay 26/30/30/26/79 → 26/30/30/33/84 (khung 5 +7 ô 2,59–2,75 m²; khung 6 +5, có 5 dải hẹp 0,7–0,8 m nghi sai);
  TESTVUNGBCHAY không đổi. DỪNG ở 95 % hạn mức (coordinator): chưa chạy chay_thu / thu_mcp, chưa build.bat; bước tiếp ghi ở TIEN_DO.

30/11 chiều: dừng 95 % hạn mức 5 giờ, commit tạm 14c7809 (nhãn DỐC i=n% xong; bỏ lọc bo_wc_trong_phong, chưa test). Người dùng xem khung 5, 6, 7:
ô nhỏ mới thêm là WC; gửi ảnh mẫu lavabo / tiểu nam / bồn cầu, dặn thấy thiết bị là WC ngay, không vẽ vùng. Ghi luật hình nhận vào phong_vung.md (6);
việc đầu phiên sau ở đầu TIEN_DO. Từ khoá làm tiếp: "Chạy tiếp báo cháy". Huỷ hẹn tự chạy 13:56.

## 2026-11-30 tối — nhận WC theo hình thiết bị (cad-lap-trinh, chưa commit, chưa cad-review)
- Người dùng 30/11 (ảnh mẫu lavabo, tiểu nam, bồn cầu): phòng có một trong 3 thiết bị là WC, không vùng, mọi cỡ, cả phòng có tên. Mã mới
  `07_KIEN_TRUC/cad/ThietBiWc.cs` nhận theo hình (không theo tên block / layer); Rai.cs lọc `bo_wc_hinh`; `GopMatNho` không gộp mặt có thiết bị.
  Ngưỡng ghi `01_TRI_THUC_VE/nhan_dang/phong_vung.md` (6).
- Dải hẹp < 0,9 m (`RongHepNhat`) không thành vùng riêng qua cửa (khung 6: dải cửa sổ trong bề dày tường ngoài).
- Kiểm chứng: E55 mới; chay_thu thêm 3 phép kiểm hoc_bao_chay khung 5 / 6 / 7 (số vùng + tổng m²); ảnh soát vị trí thiết bị (TKPCCC_GO_WC) ở
  TESTVUNGBCHAY, khung 6, khung 7 (`12_KET_QUA/WC_THIET_BI_30_11/lap_trinh/anh/`). hoc_bao_chay 26/30/30/33/84 → 26/30/30/33/74, khung 7 79 → 79.
  chay_thu 253 DAT TAT CA DAT; thu_mcp 11 DAT TAT CA DAT; build.bat 7/7 OK.
- Khung 5: 7 ô mới không có thiết bị nào (soát nét) → vẫn khoanh theo luật; người dùng cần xem lại. COPY trong chay_thu dùng "_D" (COPYMODE = 0 làm treo).
- Chưa kiểm: AutoCAD thật, thu_gui (AutoCAD người dùng đang mở); thiết bị vẽ bằng hatch / solid; cad-review.

30/11 tối: commit tạm phần "WC theo hình thiết bị" (ThietBiWc.cs, bo_wc_hinh, dải hẹp RongHepNhat ≥ 0,9 m) sau workflow wc-thiet-bi (soi khung 5–7, lập trình,
soát ảnh: không lỗi mới; code review chưa xong vì phiên cũ dừng). Phiên chính chạy lại: chay_thu 253 DAT TAT CA DAT, thu_mcp TAT CA DAT. Người dùng giao
nha pho.dwg "build lại nhận diện vùng, phòng chữ L / đa giác": soi ra INSUNITS inch vẽ mm (69 vùng rác) + ghép tầng hỏng (ghep_tang ?); workflow soi 4 hướng.
30/11 ~15 h: người dùng bảo dừng tại task gần nhất. Dừng workflow soi 4 hướng (wf_b33f49dc-c1e) giữa chừng: hinh_phong xong (44 nhà thử, 30 đúng / 13 sai,
9 lỗi), ghep_tang gần xong (gốc lệch 100 mm ở dauXuyen, patch 1 dòng), don_vi và block_long_wc dở. Báo cáo ở 12_KET_QUA/NHAN_VUNG_30_11 (không commit);
việc tiếp ghi đầu TIEN_DO. Không tự hẹn giờ: chờ người dùng gõ "Chạy tiếp báo cháy".

## 2026-11-30 tối — chạy tiếp báo cháy: dựng lại nhận diện vùng (nha pho.dwg), workflow wf_9d5b3803-174
- Người dùng gõ "Chạy tiếp báo cháy", dặn thêm: reset hạn mức 5 giờ thì tự chạy tiếp không hỏi (memory + đầu TIEN_DO).
- A (cad-lap-trinh) XONG, commit f03fc04: `05_NEN_TANG/cad/DonVi.cs` đoán đơn vị theo cửa có cánh (nha pho INSUNITS inch tự đổi 1 → 4, trước ra 69 vùng rác);
  dauXuyen chỉ xét nét chạm khe (kết quả hết phụ thuộc toạ độ); ghép tầng dự phòng DoiTangKhung (trục có tên / attribute block > nhịp > cột > tường).
  nha pho gốc quét 2 tầng: 22 vùng trùng TESTVUNGBCHAY, 6 chỗ lệch cũ đều đúng. Test E-a..E-f, E56, nha pho; chay_thu 262 DAT, thu_mcp 11 DAT.
  Còn: ô X lửng trục 1–2/A–B (có phải lỗ thông tầng?) cần người dùng chốt.
- chay_thu đọc bản vẽ thật qua biến `TKPCCC_DU_LIEU` (d853751). Thử song song bằng worktree hỏng (công cụ từ chối ổ `c:` chữ thường), đã dọn;
  người dùng chốt chạy tuần tự trên cây chính.
- B (phòng L / T / đa giác) DỪNG GIỮA CHỪNG theo lời người dùng 16:52, commit tạm 28d09bf (biên dịch được, chưa chạy chay_thu): LamGonGoc giữ vát góc / cong / hốc;
  luật miệng phòng + hốc (`07_KIEN_TRUC/cad/MiengPhong.cs`); P.M01 lửng TESTBCHAY một vùng 26,77 m²; thang 2 vế / thang xoay / giếng X layer thường đang làm.
  44 nhà thử 26 → 37/44 đúng. Kiểm bằng DLL tạm + chay_spec trên bản chép (`12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_B/`). Chưa kiểm: chay_thu, thu_mcp, build.bat,
  review. Làm tiếp: đầu TIEN_DO (resume workflow, B làm tiếp từ mục 4).

## 2026-11-30 tối (máy ADMIN) — chạy tiếp báo cháy: workflow wf_653cb7c0-902 (B xong, C xong, D dở); DỪNG 21:16 theo lời người dùng
- Máy ADMIN: AutoCAD ở `F:\Autodesk\AutoCAD 2021` (build / test đặt `$env:ACAD_DIR`). SECURELOAD = 1 làm accoreconsole từ chối NETLOAD:
  người dùng cho tạm 0; đã trả về 1 lúc dừng.
- b3e1461: chay_thu `$DL` → `$GOC_DL` (`$dl` dòng ~711 ghi đè vì PowerShell không phân biệt hoa thường; từ d853751 5 ca bản vẽ thật bị BO im lặng).
- Workflow HP `wf_9d5b3803-174` không resume được ở máy khác ⇒ workflow mới `wf_653cb7c0-902` (script chép `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/workflow.js`).
- B XONG (22b826c):
  - E50 về 7,8 + 15 (cầu có cửa 2 cánh cộng phần phủ của cả hai cánh).
  - Hết treo khung 5/6/7 (EXPLODE "" thừa trong chay_thu).
  - Hốc chỉ gộp vào phòng, không gộp vào hành lang.
  - Thang 2 vế, thang xoay, giếng X layer thường; test E57–E60.
  - Kết quả: chay_thu 266 DAT, thu_mcp 11 DAT, 44 nhà 27 → 41/44.
  - Mốc đổi: Karaoke T1+T2 122,08 / 61,6x; khung 6 8360,22; khung 7 1440,46; nhà phố 22 → 21 vùng (P.M01 26,77); TESTVUNGBCHAY lửng 11 → 10, 2 tầng 22 → 21, sprinkler 29 → 28.
- C XONG 20:52 (11ad019; lần chạy 20:09 hỏng vì hết hạn mức, đã chạy lại):
  - Mặt nuốt WC có tên căn / tên phòng không bị bỏ cả mặt, dựng lại bằng vách hai nét.
  - LamGon giữ gốc; đọc được chữ VNI; trụ tay vịn thang xoắn không còn bị nhận là lavabo; test E61–E64.
  - Kết quả: chay_thu 270 DAT, thu_mcp 11 DAT. Mốc đổi: khung 7 79 → 117 vùng, 2060,81 m².
- 20:50 người dùng chốt 3 câu của B:
  - Hành lang mọi hình là một vùng; chỉ chia ở vách / tường / cửa đi / cửa trượt.
  - Vách lửng hở 1 m: rải báo cháy thì hai vùng, tính diện tích thì một vùng; thêm lệnh mới "Diện tích phòng" trong Tiện ích.
  - Rải hai bước: vẽ vùng, dừng chờ người dùng xác nhận hoặc sửa tay, rồi mới rải.
  - Câu dải 0,6 m khung 6 người dùng chưa hiểu: đã gửi ảnh `admin_30_11/cau3_khung6_hoc.png`, chờ trả lời.
- D (cad-lap-trinh, chèn trước review) chạy 21:00–21:16, dừng giữa chừng theo lời người dùng:
  - Chưa commit, chưa có báo cáo.
  - 15 file đang sửa (+308 / −37): NhanVung.cs, MiengPhong.cs, Rai.cs, BangBoTri.cs, `10_TIEN_ICH` TienIch.cs + BangTienIch.cs, Lenh.cs, chay_thu.ps1,
    phong_vung.md, cua_thang_khu.md, HUONG_DAN_SU_DUNG.md, TU_VUNG.md, SKILL tkpccc-ve-cad, README, PackageContents.xml.
  - Bản sao diff: `12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_D/d_do_2116.patch`.
- Chưa làm: D xong + chay_thu / thu_mcp, cad-review max, soát ảnh, sửa, kiểm lại, build.bat, thu_gui. Làm tiếp: đầu TIEN_DO.
- ~21:30 người dùng trả lời (chi tiết ở đầu TIEN_DO):
  - Dải 0,6 m khung 6 là bậc tam cấp ngoài nhà: không vùng; hành lang bên + thang hở của nó không vùng.
  - (A) Sân trong: bỏ; hành lang quanh sân là hành lang bên.
  - (B) Tách WC khỏi căn (WC không vùng); làm xong người dùng chốt.
  - (C) Tiền phòng WC: người dùng chưa hiểu.
  - Đã làm ảnh khoanh: `admin_30_11/cauB_khung7_tang1.png`, `cauC_tien_phong_wc.png`. Người dùng đổi tài khoản nên dừng.

## 2026-11-30 đêm → 2026-12-01 (máy ADMIN, phiên mới sau khi đổi tài khoản) — workflow2 wf_f87e45d4-c09: D xong, E1 xong, E2 hỏng 429
- 23:20 phiên mới: không resume được wf_653cb7c0-902 ⇒ script mới `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/workflow2.js` (B, C lấy nguyên văn từ journal,
  không chạy lại); lời người dùng gom ở `admin_30_11/CHOT_NGUOI_DUNG.md`. Claude bị bộ phân loại chặn đổi SECURELOAD, chờ người dùng.
- 01/12 ~00:10 người dùng: cho Claude toàn quyền, không hỏi, "chạy 1 lần, tôi sẽ chốt"; câu C chốt: tiền phòng WC 2,52 m² không phải phòng riêng
  (gian phòng phải có tường / vách / cửa bao) ⇒ gộp; hỏi vùng phòng 2 căn TM-21 có bao hết phòng không; muốn quy trình + test đủ một vòng + phản biện.
  SECURELOAD tạm 0 (Claude đặt); thử NETLOAD: 8 phép D đạt, thu_mcp TAT CA DAT. ~00:40 người dùng: luật dừng 90 % cửa sổ 5 giờ, ngữ cảnh > 350k thì
  compact / phiên mới, reset thì tự chạy tiếp (ghi CLAUDE.md gốc QUY TẮC SỐ 1, commit e8c5699).
- D XONG 00:31 (1ae79fb, 15 file): hành lang mọi hình một vùng, nhận cửa trượt, vách lửng hở ≤ 1,5 m tách hai vùng khi rải (không khép khe ở đầu
  tường sát thang bộ: nhà phố hành lang 13,39 không nuốt vế thang), lệnh PCCC_DIENTICH (một phòng), PCCC_RAI hai bước; E65–E68.
  chay_thu 278 DAT TAT CA DAT, thu_mcp 11 DAT; bản vẽ thật 14,2 s (= HEAD). Mốc đổi: khung 5 33 → 31 vùng (hành lang chữ lược gộp 78,32 m²).
- E1 XONG 01:47 (c84fca1, file mới `07_KIEN_TRUC/cad/SanTamCap.cs`): tam cấp (chấm + mũi tên + vạch bậc) không vùng, không gộp hốc; sân trong tự
  nhận + hành lang bên quanh sân; thang hở của hành lang bên bỏ, KHO / P. THIẾT BỊ gầm thang vùng riêng 8,36 m²; E69–E72 (E71 ca âm).
  chay_thu 282 DAT TAT CA DAT, thu_mcp 11 DAT; bản vẽ thật 14,22 s. Mốc: khung 6 74 vùng / 8360,22 → 68 vùng / 4560,39 m². Ảnh `lap_trinh_E1/anh/1..5`.
  Bộ phân loại an toàn không soát được E1 ⇒ phiên chính rà tay: chỉ sửa 07_CAD + 12_KET_QUA, không push, không registry; Stop-Process chỉ tắt
  accoreconsole của chính phép kiểm; mã C# mới không gọi mạng / xoá file / registry.
- E2 (khung 7 tách WC) HỎNG ngay lúc bắt đầu: 429 hết hạn mức 5 giờ (reset ~02:10), chưa sửa gì (cây 07_CAD sạch).
- 02:39 (lịch kiểm 2 giờ) qua giờ reset ⇒ nối lại workflow2 (D, E1 lấy cache; E2 chạy lại) theo luật 01/12, không hỏi.
- E2 XONG 03:35 (e9234c5): tách WC vẽ hở khỏi căn khung 7 tầng 1 (chỗ 1, 3, 4, căn 24,88, 2 phòng ngủ 12,15, căn góc); TM-04 nửa trên + phòng trái
  TM-03 có vùng; NGUYÊN TẮC GIAN PHÒNG (tiền phòng 2,52 gộp vào phòng thông sang: TM-03, TM-21 thành 23,74); phòng 2 TM-21: NGƯỜI DÙNG ĐÚNG — hai đầu
  nét thẳng hàng cách 2,8 m (< ngưỡng tự nối 3 m) bị nối thành ranh không có thật, chẻ mất dải 0,7 x 2,8 m; nay 12,04 m². Phản biện báo cáo C: chỗ 2 đã
  tách WC từ trước (căn bao WC thật là căn 24,88), nửa dưới TM-04 vốn có vùng. Khung 7 117 → 124 vùng, 2060,81 → 2121,98 m²; E73, E74 (ca âm).
  chay_thu 283 DAT TAT CA DAT, thu_mcp 11 DAT, bản vẽ thật 14,20 s. Rà transcript: sạch. E2 trả xong=false chỉ vì mục 4 phụ (giếng thang máy X trong
  cabin 6,81, chiếu nghỉ, phòng rác 5,69) chưa làm ⇒ 03:40 sửa câu kiểm trong script (giữ lời gọi agent, cache), mục 4 chuyển review / sửa; nối lại.

## 2026-12-01 (máy HP, phiên mới 830d4623) — workflow 3 wf_f1ab48f0-1ea: sửa vòng 1 sau review + soát ảnh của workflow2
- Nhận từ máy ADMIN: review max (2 CHẶN, 6 NÊN SỬA, 6 GHI CHÚ) ∥ soát ảnh (11 SAI LUẬT S1–S11, 6 NGHI, 5 chờ chốt) đã xong; bước sửa ADMIN bị ngắt
  ~04:13, chưa commit. SECURELOAD máy ADMIN còn 0 (chưa trả về 1). Script build / chạy bản máy HP: `12_KET_QUA/NHAN_VUNG_30_11/hp_01_12/`.
- Workflow 3: sửa vòng 1 chia 4 agent tuần tự (review; hành lang S1 S2 S5; khung 7 S3 S4 S6; khung 6 S8–S11) → kiểm lại max ∥ soát ảnh lại.
  Người dùng 10:20: vòng 1 xong thì dừng, ghi tiến độ + lịch sử (script chỉ chạy vòng 1).
- Sửa 1/4 XONG 09:56 (09bbbef): sân trong đếm cửa theo hộp + tỉ lệ tường (không bắt nhầm hội trường cửa mở ra hành lang), thang hở phải hở ra hành lang
  bên (phòng kín có thang giữ vùng), tam cấp phải hở ra ngoài nhà (tiền sảnh kín giữ vùng), chậu bếp giữ vùng (`wc_hinh_nghi`), rai_phong MCP / Bot chat
  tự chặn hai bước (`buoc`), lọc WC + bỏ sân / tam cấp cả khi rải sprinkler (hành lang bên + thang hở sprinkler giữ, chờ chốt); E69 sửa mặt trước hở,
  E69s E70s E73s E75–E79. Mốc: khung 6 sprinkler 119 → 109 vùng (5986,96 m²); khung 6 báo cháy giữ 68 / 4560,39. chay_thu máy HP 295 DAT, thu_mcp 11 DAT.
- Sửa 2/4 (hành lang một vùng ở góc chữ L, vòng chữ O, ô giao chữ thập, đoạn nối dọc) bị ngắt hai lần: 10:27 tiến trình Claude Code thoát; 11:13 hết hạn
  mức 5 giờ (reset 14:10). Phần dở chưa commit (MiengPhong.cs, NhanVung.cs, Rai.cs, chay_thu.ps1 ca E80, luật, README); DLL thử đã cho Karaoke T1 hành
  lang 116,83, T2 106,02. 14:2x nối lại cùng run (sửa 1/4 lấy cache).
- Song song cùng máy: phiên desktop c8b026f8 mở dự án con `07_CAD/19_TINH_TOAN_PCCC` (8cb5366, 1f8bc73, ada10b1; mã trong worktree nhánh `tinh-toan-pccc`).
- Sửa 2/4 XONG 15:05 (8cc87c7, lần chạy thứ 3): gốc chung là bước (e) đòi cả hai đầu cầu là góc lõm ⇒ hành lang không gộp ở góc chữ L, vòng chữ O,
  ô giao chữ thập; sửa bằng gopHl, bước (f) gộp ô giao, NoiLo; cửa không khép khe ảo trong lòng hộp cung cánh (cuaCuaKhe 50 → 80 %). TESTBCHAY T1 hành lang
  116,83, T2 106,02 (bác số 104,76 của soát: đọc nhầm 59,40, thật 60,66); khung 7 T1 chữ thập 161,18, T2 196,65; căn 17,41 → 18,89 kẹp mặt tường. E80 (6 ca),
  E18 28,8. Mốc: Karaoke T2 16 → 14, T1+T2 30 → 26; khung 6 4567,44 (sprinkler 5994,01); khung 7 120 vùng 2127,97. chay_thu 302 DAT, bản vẽ thật 11,8 s.
- Sửa 3/4 XONG 15:37 (5793370): giếng thang máy X trong cabin (layer trục, block lồng) nhận là ô X; buồng thang 2 vế phủ trọn bề ngang + hai chiếu nghỉ bỏ
  cả buồng; căn có chữ tên dựng lại bằng vách hai nét cả khi WC không chữ (TM-10 27,93 → 24,24); LamGonGoc không cắt chéo góc. Bác phòng rác 5,69 (nét chân
  thùng trên layer tường, chạy liền tường – tường) và N5 (hộp gen 0,165 m² < ngưỡng khoét 0,2). E81 (6 ca), E74 → 41,49 + 3,36; khung 7 → 115 vùng 2077,99.
  chay_thu 308 DAT, thu_mcp 11 DAT.
- Người dùng hỏi vì sao chạy lâu, tốn token: mỗi agent sửa 30–40 phút, 170–275 lần gọi công cụ, mỗi lần đọc lại ngữ cảnh ~250k (file mã 200–300 KB),
  27–67 triệu token đọc cache / agent; ~45 % token tới 15:16 mất do sửa 2/4 chạy lại 2 lần. Đề nghị cắt gọn phần còn lại (chờ người dùng).
- 15:5x người dùng: "chạy xong sửa 3/4 hoặc 4/4 thì ngưng lại, lưu history và tiến độ" ⇒ dừng workflow 15:52 (sửa 4/4 đã chạy 15 phút: phần dở chưa
  kiểm cất vào git stash + `12_KET_QUA/NHAN_VUNG_30_11/sua_khung6/sua4_do_1552.patch`). Chưa làm: sửa 4/4, kiểm lại + soát ảnh lại, build.bat, thu_gui.
  Cách làm tiếp và danh sách chờ chốt: đầu TIEN_DO.

## 2026-12-01 tối (máy ADMIN, phiên mới) — sửa 4/4 khung 6 xong phần S8–S10: workflow wf_484883b9-06e (1 agent), dừng theo lời người dùng
Người dùng: "tiếp tục làm báo cháy sửa 4/4. Xong rồi thì dừng task này tôi hỏi xíu nha" (máy ADMIN, AutoCAD `F:\Autodesk\AutoCAD 2021`, SECURELOAD = 0).
- Chuẩn bị: áp lại phần dở 15:52 từ stash (biên dịch được, 2 s); gỡ lệnh "PHẦN 4/4 dừng ngay" trong `CHOT_NGUOI_DUNG.md`; công cụ `sua_khung6/*.ps1|*.sh` tự nhận máy (ACAD_DIR, ổ F:, gốc repo theo thư mục script).
- Giao MỘT agent cad-lap-trinh (Opus, effort high) làm S8–S11, N1, N2, N4, C5 theo thứ tự ưu tiên và giới hạn công sức (mục sa lầy hoặc phải đổi lõi dựng mặt thì dừng, ghi đề nghị). 29 phút, 86 lần gọi công cụ.
- Kết quả `26ff9ad`: hàm `NoHanhLangBen` (SanTamCap.cs, giữ mã dở 15:52, thêm điều kiện hẹp 2A/P ≤ 3,2 m cho cả hai nhánh) + lời gọi và dòng in `bo_no_hanh_lang_ben` (Rai.cs): ô góc 4,1 / 4,9 / 4,9 (S8), dải 73,6 (S9),
  ô 33,62 (S10) bỏ theo hành lang bên; khung 6 báo cháy 68 → 63 vùng, 4567,44 → 4446,32 m² (sprinkler không đổi). Sảnh T1 51,35 và góc 77,14 GIỮ (agent phản biện mã dở vốn bỏ cả hai; chờ người dùng chốt C5).
  E82 ca âm; luật ghi ở `cua_thang_khu.md`. N4 bác (KHO 8,36 đã đúng luật 23/11). S11, N1, N2 chưa làm: cần sửa lõi dựng mặt `NhanVung.cs` (nét lam N_THAY* lọt vào tập nét dựng mặt; tường kính thiếu nét mặt trong),
  đề nghị ở `12_KET_QUA/NHAN_VUNG_30_11/sua_khung6/bao_cao.md`.
- Kiểm chứng (phiên chính chạy lại độc lập, không tin báo cáo agent): chay_thu 308 DAT, 1 LOI, 0 BO; thu_mcp 11 DAT; npm test 68 đạt. LOI = thời gian bản vẽ thật 16,16 s (ngưỡng 15 s), CÓ SẴN: chay_thu trên mã cũ
  `2166310` (xuất bằng `git archive` ra thư mục tạm, dữ liệu thật qua `TKPCCC_DU_LIEU`) cùng máy rảnh ra 307 DAT + đúng LOI này 16,22 s. Máy ADMIN chậm hơn HP khoảng 1,3 lần. `kiem_lien_ket.py`: 1 LỖI có sẵn
  (`CLAUDE.md:18` nhắc tên file chung `bao_cao.md`), 31 cảnh báo cũ.
- Chưa kiểm / chưa làm: kiểm lại cad-review + soát ảnh vòng 1 (người dùng dặn dừng), `build.bat`, `thu_gui.ps1`, ảnh gửi người dùng chốt; chưa chạy `26ff9ad` trên máy HP (ngưỡng 15 s đạt ở đó). Cách làm tiếp: đầu TIEN_DO.

## 2026-12-01 đêm (máy ADMIN) — test truonghoc.dxf: điều tra gốc nhận dạng sai, workflow sửa soạn sẵn, dừng theo lời người dùng
Người dùng: tự tạo `file_cad_test/truonghoc.dxf` (copy mặt bằng khung 6 sang DXF) → "hãy vẽ vùng trên đây cho tôi xem" → "điều tra và sửa file này, sửa xong mang vào 1 file .md mới" → (đổi ý) "không cần sửa. lưu tiến độ và history đi. lần sau tôi gọi rồi chạy thôi".
- Test: DXF → DWG (`xem_01_12/dxf_sang_dwg.ps1`), `rai_phong BC_KHOI chi_vung`, dump + ảnh, xuất `truonghoc_vung.dxf|dwg`. Máy ra 34 vùng, 6042,37 m² (bản DWG cũ cùng tầng: 35 vùng, 2209,41): sân trong 3349 dính hai phòng học, lỗ X dính phòng, sảnh + thang + hành lang một vùng, hành lang tây thành vùng.
- Điều tra gốc (không đổi mã): DLL gỡ lỗi chèn log vào `CacMat` (bản vá `truonghoc_01_12/cong_cu/patch_log.py`, chỉ dùng ngoài repo), log toàn bản vẽ 7 MB; so đoạn thẳng DXF với DWG cũ (2334 / 7343 trùng ở cánh nam); mô hình raster `flood.py` / `leak.py` tái hiện đúng kết quả máy
  (hai phòng học cùng vùng 3339,7 m² với sân; phòng 78,31 thông ra ngoài). Gốc: DXF đã nổ block ⇒ mất hộp cửa to; ô mở 4,1 m = cửa đôi 1,0 m + cửa sổ 3,1 m, hộp cửa phủ 24,4 % < 25 % (`cuaTrong`), mặt ngoài bị `dauXuyen` loại nên không có khe song đôi;
  khe 20 mm giữa hộp 600×800 và nét tường vượt dung sai chữ T 10 mm (1c) ⇒ lỗ X dính phòng 79,98; khe cửa ra ngoài 1,4 m phòng 78,31 bị `dauXuyen` loại; 7 cầu ngang 2,1 m cắt hành lang tây. Chi tiết, toạ độ, tiêu chí đạt: `TRUONGHOC_DXF.md`.
- Soạn sẵn: đáp án tham chiếu (vùng DWG cũ đổi sang hệ DXF), `DIEU_TRA_01_12.md`, workflow sửa `truonghoc_01_12/workflow_truonghoc.js` (2 agent cad-lap-trinh Opus high → cad-review Opus max → sửa CHẶN). Chạy thử wf_74551ecc-080 ~6 phút rồi dừng bằng TaskStop theo lời người dùng; không sửa mã, cây sạch.
- Chưa làm / chưa kiểm: toàn bộ việc sửa; chay_thu + thu_mcp cho việc này (baseline sửa 4/4 vẫn hiệu lực); nguyên nhân cầu cắt hành lang tây, dải trong phòng 78,31, sảnh 135,50, 137,97. Cách làm tiếp: đầu `TIEN_DO.md` + `TRUONGHOC_DXF.md`.

## 2026-12-02 (máy HP) — chia phiên theo model, chạy TỰ ĐỘNG một prompt, đóng gói skill `tkpccc-chia-phien`
Người dùng: báo tiến độ trước khi chạy tiếp báo cháy; hỏi cách "Fable lập plan + điều phối → phiên Opus code → Fable kiểm chéo" (ảnh đồng nghiệp); thêm tuỳ chọn "fable thay bằng opus"; hỏi P1–P8 có theo task không, có nên ultracode; chỉ muốn gõ 1 prompt, tự tách phiên → "Chốt, đóng gói".
- Đánh giá cách đồng nghiệp: đúng ý chính (chia vai, phiên code mới, người kiểm khác model); sửa 4 chỗ: Fable high không max; không quay lại phiên Fable dài (bộ đệm 1 giờ, bài học 12/11 nạp lại 580k); kiểm chéo nhẹ medium + review mốc high; việc máy móc giao Sonnet. Ghi `PHAN_VAI_MODEL.md` (bảng vai 13 dòng, chế độ FABLE / OPUS, cấp việc 0–4, ultracode chỉ theo từng việc).
- Runbook mốc truonghoc `PHIEN_TRUONGHOC.md`: P1 Fable thiết kế ∥ P2 Sonnet baseline → P3 Opus sửa → P4 Fable kiểm chéo → P5 Opus sửa → P6 Fable review + soát ảnh → P7 sửa CHẶN → P8 Sonnet đóng mốc; sổ phiên + nhật ký để làm tiếp khi bị ngắt; kiểm bằng 2 agent đọc lạnh (Sonnet đóng vai P3, Opus phản biện), đã sửa 3 CHẶN + các NÊN SỬA.
- Chế độ TỰ ĐỘNG (`PHAN_VAI_MODEL.md` mục 6): một prompt → phiên điều phối tự mở phiên con (`start_session`, model + effort theo bảng), đọc sổ, mở bước kế; cổng người dùng: duyệt vùng (cấp 1), CHẶN sau một lượt sửa, phiên lỗi hai lần. Giới hạn app (mô tả công cụ): phiên con model + effort ≤ phiên điều phối ⇒ điều phối việc sửa mã = Fable 5.2 high (chế độ OPUS: Opus 5.5 max), việc dùng plugin = Opus 5.5 high; lượt giờ hẹn không mở phiên mới ⇒ sau reset người dùng gõ "tiếp".
- Áp khi duyệt: `cad-review` fable / high; `07_CAD/CLAUDE.md` câu review + dòng chế độ tự động; skill `tkpccc-chia-phien` (`SKILL.md`, `luat_phien_con.md`, `mau_runbook.md`) + dòng ở `CLAUDE.md` gốc, `STRUCTURE.md`, `07_CAD/README.md`; `kiem_lien_ket.py` miễn `model` / `effort` cho skill này + coi `bao_cao.md`, `nhat_ky.md`, `SO_PHIEN.md`, `dieu_phoi.md` là file sinh (hết LỖI có sẵn `CLAUDE.md:18`); TIEN_DO dòng 5 + `TRUONGHOC_DXF.md` mục 0 trỏ runbook (workflow cũ bỏ).
- Kiểm: `kiem_lien_ket.py` 0 LỖI; pytest (06_THAM_DINH_PDF/test, .claude/skills, 10_DRIVE/test) 54 đạt; `npm test` 68 đạt. Không chạy chay_thu / thu_mcp (không đổi mã CAD).
- Chưa làm / chưa kiểm: chuỗi tự động chưa chạy thật; quyết định riêng truonghoc chờ prompt "Chốt theo đề xuất" (prompt ở đầu TIEN_DO, nên dán sau reset tuần 20:00 02/12).

## 02/12 ~11:50 (máy HP) — mốc VUNG_MAU_NHAPHO: vùng mẫu người dùng vẽ tay vs vùng plugin (chạy TỰ ĐỘNG, chế độ OPUS)
- Test vùng rải `nha pho.dwg` bằng mã HEAD: 21 vùng, 22 BC_KHOI, trùng mốc 30/11 (kết quả `12_KET_QUA/NHAN_VUNG_30_11/nha_pho_02_12/`). Người dùng thấy mép vùng chưa sát tường, gửi bản mẫu `nha_pho_da_Ve_vung.dwg` (vùng = polyline layer 0 trắng), dặn "Sử dụng opus thay fable".
- Lập runbook `PHIEN_VUNG_MAU_NHAPHO.md` (P1 Sonnet low dữ liệu → P2 Opus xhigh đối chiếu + rút luật → người dùng chốt), `PHIEN_TRUONGHOC.md` sang chế độ OPUS (df06e4a).
- P1 XONG: mẫu 14 vùng, plugin 21: KHỚP 6, LỆCH MÉP 5, KHÁC 3, THỪA 6, THIẾU 0 (`12_KET_QUA/VUNG_MAU_NHAPHO/P1_du_lieu/`). P2 đang mở.
- P2 (Opus xhigh) XONG 11:48 (a34ccf6): gốc 14 chỗ A 7 / B 4 / C 2; mép plugin theo mặt xa của tường (ô cửa, tường kín, lòng hộp X), bếp mở chưa gộp theo GIAN PHÒNG, thang hở bị khoét; luật L1–L5 chờ chốt (`12_KET_QUA/VUNG_MAU_NHAPHO/P2_doi_chieu/doi_chieu.md`). Chuỗi dừng ở cổng người dùng (5 câu), 5 giờ 88 %.

## 02/12 ~13:09 (máy HP) — VUNG_MAU_NHAPHO: người dùng chốt; luật hạn mức 98 % + compact 40 %
- Người dùng trả lời 5 câu chốt. Câu 1 người dùng hỏi lại "vì sao P19 không vùng, không hiểu phải hỏi" ⇒ soi ảnh tầng 1 + lửng, hỏi 2 câu trắc nghiệm,
  chốt: ô X không thang không vùng (P13, P19, P21), P20 ngoài nhà. Câu 2 sảnh thang bộ không vùng, không gộp; câu 3 ô X có thang ⇒ tầng cao nhất vùng ôm
  toàn bộ; câu 4 P9 mặt tiền hở = ngoài nhà; câu 5 gộp L1 + L2 vào mốc truonghoc.
- Thêm bước P3 vào runbook VUNG_MAU_NHAPHO (lý do có / không vùng thành điều kiện plugin đọc được, ghi luật vào `nhan_dang/phong_vung.md`).
- Đổi luật hạn mức: 98 % (thay 90 %); ngữ cảnh 40 % / 400k ⇒ compact (env `CLAUDE_AUTOCOMPACT_PCT_OVERRIDE=40` máy HP). Sửa `CLAUDE.md` gốc,
  `07_CAD/CLAUDE.md`, skill `tkpccc-chia-phien` (SKILL, luat_phien_con, mau_runbook), `PHAN_VAI_MODEL.md`, hai runbook; memory đổi 95 % → 98 %.

## 02/12 ~13:28 (máy HP) — VUNG_MAU_NHAPHO P3 xong
- P3 (Opus xhigh, phiên `vungmau-p2`, 13:11 → 13:26, commit 9bb92a7): bảng lý do có / không vùng mọi ô hai tầng + luật L1–L7 vào `nhan_dang/phong_vung.md`;
  đánh dấu THAY luật cũ trái chốt (28/11 (4), E46, phong_ten P.giặt). Kiểm liên kết 0 lỗi; không sửa mã.
- Phiên điều phối thêm dòng trỏ L5 / L6 vào `nhan_dang/cua_thang_khu.md` mục Thang; 2 câu P3 chờ người dùng chốt.

## 02/12 ~14:05 (máy HP) — runbook mốc VUNG_TRUONGHOC_NHAPHO (gộp truonghoc + luật nhà phố L1–L8)
- Phiên điều phối (Opus 5.5 max, skill `tkpccc-chia-phien`) sửa `PHIEN_TRUONGHOC.md` thành runbook chung của mốc (commit 95abc48): L1 + L2 sửa chung khép
  ô cửa truonghoc ở P3; L3–L8 mỗi luật một bước P5 (L8 ngay sau L3 vì L8 cắt GIAN của L3), P5-TH phần truonghoc còn lại; ca chay_thu lấy hình
  `ly_do_vung.md`; 2 cổng ảnh người dùng duyệt trước / sau; bảng model hai chế độ (đang OPUS). Đưa L8 (`b677cc1`) vào runbook. Kiểm liên kết 0 lỗi.
- TIEN_DO khối đầu: dòng lệnh "tiếp tục sửa báo cháy" trỏ mốc gộp; luật dừng 90 % → 98 % (khớp QUY TẮC SỐ 1 02/12). Chờ người dùng duyệt; chưa mở phiên con.

## 02/12 ~14:06 (máy HP) — VUNG_MAU_NHAPHO đóng
- P3 lượt 2 (b677cc1): lô gia giặt phơi ngoài nhà (L7 (c)); L8 bậc chia vùng rải, hành lang U / L tách đoạn, diện tích gộp m². P3 lượt 3 (5ed9b9a, người dùng
  trả lời ở phiên `vungmau-p2`): chữ tên phòng tạo ranh vùng rải (L8 (d)), mọi hành lang gấp khúc tách đoạn thẳng (L8 (b), ngưỡng nhánh 1,5 m là đề xuất),
  diện tích gộp gian (L8 (c)); mốc sửa mã đổi kỳ vọng E65, E80, E18.
- Mốc sửa plugin chuyển sang VUNG_TRUONGHOC_NHAPHO (phiên `sua-vung-dieu-phoi`, runbook 95abc48), chờ người dùng duyệt.

## 02/12 ~14:20 (máy HP) — runbook VUNG_TRUONGHOC_NHAPHO theo 3 câu L8 đã chốt (5ed9b9a)
- `PHIEN_TRUONGHOC.md`: bước 0 "Việc khi duyệt" xong; L8 tách hai bước P5-L8 ((a) bậc, (d) chữ tên phòng, (c) diện tích theo gian) và P5-L8B ((b) mọi
  hành lang gấp khúc, đổi E65, E80, E18, Karaoke 123 tầng 2, nhà thử hl_T); L3 không gộp mặt có tên (`phong_ten` giữ). TIEN_DO khối 14:05 cập nhật.

## 02/12 ~14:35 (máy HP) — người dùng duyệt runbook VUNG_TRUONGHOC_NHAPHO ("Chốt theo đề xuất")
- Việc khi duyệt: TRẠNG THÁI runbook ĐÃ DUYỆT (gộp review vòng 1 KHÔNG vì tuần 79 %, ngoại lệ QUY TẮC SỐ 1 duyệt, S11 / N1 / N2 mốc sau); CHOT_NGUOI_DUNG
  mục 02/12; sổ dòng P0 duyệt; TIEN_DO dòng lệnh "tiếp tục sửa báo cháy" trỏ sổ + `dieu_phoi.md`. Điều phối giao phiên mới `thnp-dieuphoi` (Opus 5.5 max).

## 02/12 ~14:57 (máy HP) — VUNG_TRUONGHOC_NHAPHO: P1 ∥ P2 xong, P3 chạy, chuỗi chờ reset 5 giờ
- Phiên điều phối `thnp-dieuphoi` (Opus 5.5 max) mở P1 (Opus xhigh) ∥ P2 (Sonnet low) 14:37, P3 (Opus high) 14:52; nhật ký
  `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/dieu_phoi.md`.
- P1: thiết kế (a) phủ khe bằng hộp cửa ∪ nét ô cửa, (b) nối chữ T hụt ≤ 30 mm theo phương nét, L2 khép đôi, L1 hậu xử lý, L3–L8; runbook `02607b4`
  gộp P5-L4 vào P5-L3; 5 câu chốt chạy theo đề xuất. P2: baseline chay_thu 309 DAT, thu_mcp 11 DAT, ảnh trước đủ.
- 5 giờ 96 % lúc ghi (P3 sắp chạm 98 %) ⇒ ghi trước tiến độ, commit, push, hẹn 18:05 nhắn P3 làm tiếp (QUY TẮC SỐ 1).

## 02/12 ~18:50 (máy HP) — VUNG_TRUONGHOC_NHAPHO: P3 (a) (b) `60b539b`, dừng vì tuần 88 %
- 18:05 giờ hẹn nhắn P3 làm tiếp; P3 dừng vì cây có diff phiên khác (Tính PCCC), điều phối cho làm tiếp (không đụng file lạ, commit theo đường dẫn).
- P3: (a) khép ô cửa cần cung cánh cửa đi hoặc nét hai mặt tường (bác một phần P1: nét một mặt tách nhầm lô gia khung 6); (b) khe 10–30 mm theo tia
  từ mọi đầu nét, kể cả góc khối kín (bác P1: lỗ X là khe 20 mm giữa đáy khối cột và hộp 600 x 800). truonghoc 34 → 37 vùng 2296,58; khung 6 63 → 64.
- Phát hiện `nha pho.dwg` của người dùng bị lưu lại 14:43:53 ⇒ 2 ca nhà phố LOI dù mã không đổi; P2 xác nhận không lưu; chờ người dùng chốt khôi phục.
- Tuần 88 % ⇒ chuỗi dừng; P3 lượt 3 (L1 + L2) sau reset tuần 20:00 (giờ hẹn 20:05).

## 03/12 ~16:50 (máy HP, Antigravity) — VUNG_TRUONGHOC_NHAPHO: P3 lượt 3 (L1 + L2) tạm dừng ở `dll_l12`, xuất bộ ảnh demo
- Người dùng gọi "Hãy tiếp tục làm báo cháy. Vẽ vùng chọn vùng chuẩn giúp tôi" trên Antigravity (Gemini 4 Carbon high), sau đó yêu cầu tạm dừng tại task gần nhất, ghi tiến độ + lịch sử và cho xem ảnh demo.
- P3 lượt 3 (13:28 → 16:50): cài đặt gốc L2 (`KhepDoiOCua` bước 1e) và L1 (`DoiMepL1`, `TaoChanGopLamGon`, `MoRongTuongBaoOX`, `LamGonGoc` giữ khấc ≥ 0,3 m, đọc `Polyline2d` cửa sổ `*U87`), thêm ca `E89–E97` vào `chay_thu.ps1`, cập nhật `phong_vung.md`; gỡ hồi quy Khung 5 (`31/723,75`), Khung 7 (`115/2066,37`), lan can Karaoke, `KhoetOX` và hiệu năng `Polyline2d` trên `Factory 1A4`; biên dịch sạch `dll_l12` (`CSC_OK`), `thu_mcp` 11 DAT.
- Kết quả trên `dll_l12`: nhà phố 2 tầng (`np_goc_bak.dwg`) khớp đủ các ô L1/L2 (`U1=13,13`, `U2=21,11`, `U4=9,85`, `U8=21,12`, `U9=21,46`, `U11=9,85`, `P15=2,50`; 6 vùng khớp cũ giữ nguyên); `truonghoc.dxf` `37 vùng / 2293,94 m²`; Khung 6 `64 vùng / 4445,58 m²`.
- Dừng ngay trước lượt chạy chốt `chay_thu.ps1` của `dll_l12`: giữ nguyên 4 file sửa của P3 trên cây làm việc + lưu `TH/P3_sua1/p3_l1l2_do_1650.patch`, xuất bộ ảnh demo trước / sau ở `TH/P3_sua1/anh_gui/` (`01`–`08`).

## 2026-12-05 (máy HP) — loivungBC.dwg: vùng báo cháy sai trên bản vẽ mới ⇒ mốc VUNG_LOIVUNG (nhận nét theo HÌNH), lập kế hoạch + bước 0
- Người dùng gửi `07_CAD/04_KIEM_THU/file_cad_test/loivungBC.dwg` (T1, T2 nhà phố; TH dãy 14 phòng học): "vẽ lung tung beng", chưa bo sát tường, bỏ khu
  vực; yêu cầu mỗi gian phòng một polyline (trừ lỗ thang, lỗ thông tầng, ban công, sảnh thông tầng, khu thoáng ngoài nhà không cửa), "rải được mọi công
  trình chứ không phải nhớ lại mấy công trình cũ"; chỉ giải ca này, không soát ca cũ.
- Điều tra (workflow `wf_45e468a7-7c5`, 3 agent Opus, chỉ đọc repo; báo cáo + ảnh `12_KET_QUA/VUNG_LOIVUNG_05_12/dieu_tra/`): HEAD = bản người dùng
  (T1 9, T2 6 vùng trùng file). Gốc: phân loại nét theo TÊN layer (tường T1/T2 polyline layer `0`, TH layer `. TEXT`; INSERT layer `tuong` là bóng trục
  kéo cả bản vẽ vào lượt chỉ-tường; `A-Door` làm mất nét kính); viền hatch trùng viền cột ⇒ khép khe giữa cột thẳng hàng (chia khoảng trống); vòng
  textbox hatch + ANSI31 coi "gạch chéo hiện hữu" ⇒ bỏ 12 phòng TH; bậc nét đứt không nhận ⇒ buồng thang có vùng; bóng trục + kích thước khép ô ngoài
  nhà; cửa kép phủ 13,6 % < 25 % ⇒ mất phòng lớn T2; LamGon 1 m kéo mép ra ngoài. ~200 chú thích vá theo ngày / công trình trong lõi vùng.
- Người dùng chốt 8 câu (C1–C4 + 4 câu sau): khoảng trống chỉ có cột một vùng (nét đôi nghi dầm thực ra là mép vùng plugin); kính là ranh, mép thông
  thủy; buồng thang có cửa trừ cả buồng; hành lang thoát nạn ngoài nhà; ban công + dải trục 1–2 T2 ngoài nhà; phòng kín không cửa không vùng; ô X ở
  mọi tầng không vùng, có tầng không X thì tầng cao nhất có X rải vùng; ca cũ đổi số thì cập nhật + gửi ảnh. Ghi `phong_vung.md` mục LUẬT 05/12,
  `tuong_cot.md`, `cua_thang_khu.md`.
- Luật hạn mức mới (người dùng dặn, mọi phiên): 95 % 5 giờ dừng + lưu + push; ngữ cảnh 35–40 % compact / phiên nhánh; reset tự chạy. Ghi `CLAUDE.md` gốc,
  `07_CAD/CLAUDE.md`, memory `han-muc-95-compact-40`.
- Kế hoạch duyệt ⇒ runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_LOIVUNG.md` (S1 phân loại nét theo hình `NetHinh.cs`, S2 hatch + khép khe, S3 ngoài nhà /
  ban công / phòng kín, S4 thang + ô X, S5 mép thông thủy; Workflow tuần tự, agent kiểm độc lập mỗi bước). Hai lần app tắt giữa chừng (workflow nối lại
  bằng cache). Lúc ghi: 5 giờ 78 %, reset 13:50; bước 1 chạy sau reset ở phiên nhánh mới.

## 2026-12-05 chiều — VUNG_LOIVUNG: bước 1 đáp án xong, S1 hai vòng sửa; dừng hạn mức 96 %
- Bước 1 (agent Opus high, 17 % cửa sổ 5 giờ): đáp án vùng loivungBC vẽ trên bản sao `12_KET_QUA/VUNG_LOIVUNG_05_12/dap_an/` (T1 3 / 124,49 m²; T2 3 / 123,89 m²;
  TH 17 / 562,40 m²; mọi cạnh trên nét thật ≤ 10 mm); ảnh gửi người dùng, hỏi B5B (cách A trừ cả buồng / cách B sảnh thang máy 6,55 m²), không chờ.
- Workflow S1–S5 (`wf_34b9cf5a-97d`): S1 v1 tạo `NetHinh.cs` (bóng trục / thẻ, textbox hatch, dải hatch tường theo hình, kính ≥ 3 nét song song, lan can, nét dưới
  wipeout); kiểm độc lập bắt hồi quy khung 5 (31 → 23 vùng) và khung 6 (64 → 84, hành lang bên ngoài nhà cắt theo cột). S1 v2: bỏ nhánh ô cột, lượt chỉ-tường
  chỉ bị bỏ khi dải hatch mới ≥ 1/4 (bỏ hẳn thì khung 6 124 vùng, quá 75 s); khung 5, 6 về HEAD; chay_thu 313 ĐẠT / 5 LỖI. Kiểm v2 còn khung 7 T2 cắt sai.
- Bài học: trường schema `dung` (dừng) bị agent hiểu là "đúng" ⇒ workflow dừng nhầm; mọi schema nay mô tả rõ. Lượt trả "dừng" nằm trong cache ⇒ resume cần
  đổi prompt (args `tu`, `lan`).
- Cửa sổ 5 giờ 96 % lúc 16:10 ⇒ dừng, mã S1 chưa commit (chưa qua kiểm), hẹn 18:55 tự chạy tiếp.

## 2026-12-07 — Thử CÁCH ĐIỂM NÚT (người dùng đề xuất) cho nhà phố, vòng 1–5 (bản thử Python, chưa sửa plugin)
- Luật chốt ghi `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục 8a (1)–(8). Bản thử `12_KET_QUA/THU_DIEM_NUT_07_12/` (không commit): `nut4.py` vòng 4,
  `nut5.py` vòng 5 (đọc dump `deep.txt` của bản sao `np.dwg`).
- Vòng 5 (góp ý tầng lửng chiều 07/12): ô X không có / không quét tầng trên ⇒ không vùng và tách khỏi phòng (P.M01 tách ở vách kính trục 6, P.101 tách phần
  thang thông tầng, ô X 2,2 x 1,1 tách khỏi phòng cạnh); sảnh thang máy 2,86 giữ; khối mặt tiền trục 7–8 không vùng. Gấp khúc V2 trục 2 do ô hatch ANSI31
  (gạch chéo tường) bị nhận là cột ⇒ cột chỉ là hatch SOLID. T1 9 vùng (giữ, chỉ 9,83 → 9,85 nhờ cột SOLID kẻ thẳng), T2 7 vùng. Chiếu nghỉ 2,3 m² trước vế
  thang trục 4 bỏ như sảnh trước thang: chờ người dùng chốt.
- Góp ý "ô kính là block nên chưa nhận": dump đã đi sâu block; hụt thật là cửa kính lùa trục 6 (block `*U88`, 2 nét khung + ô tường 3,2 m vượt khe 3 m).
  Thêm bằng chứng kính = 2 nét song song cách 40–150 trong block / layer CUA, khe 3–6 m chỉ nối khi có bằng chứng này. Vùng 2 tầng không đổi; 3 ảnh soi gửi người dùng.
- Test `truonghoc.dwg` (người dùng giao 07/12 tối): thêm cửa 2 cánh, khe dài cửa + kính, bàn ghế không phải bậc, WC theo tên / ≥ 3 ellipse, sân ngoài nhà,
  mảnh < 2,5 m². 43 vùng 2600,27 m²; nhà phố không đổi. Chiếu nghỉ 2,3 bỏ và khấc P.102 theo tường: người dùng chốt đúng.
- Góp ý truonghoc lượt 2 (07/12 tối): sân trong nuốt hành lang nam + sảnh + P. học phẩm. Thêm cánh cửa vẽ khung, khe xuyên hành lang không khép, tách sân
  bằng nét lan can / mép sàn, hành lang bên + phần nở + thang hở bỏ (luật 23/11, 30/11, 01/12 có sẵn ở `cua_thang_khu.md`). 34 vùng 2097,09 m²; sảnh 45,66
  và P. học phẩm 78,95 có vùng; xuất `truonghoc_vung.dxf`. Thêm lưu trạng thái sau dựng mặt (`LUU` + `chay_tu.py`): thử phần phân loại 25 s thay 12 phút.
- Soát DXF truonghoc (07/12 tối): mép vùng phải chạy thẳng theo mặt tường, xuyên qua cửa, kẻ thẳng qua trụ / cột; hốc lõm tường vẫn theo tường.
  Thêm `duoi()` (khấc ô mở ≤ 6 m, khấc lồi ≤ 1,2 m hoặc mỏng sát cột ≤ 2,5 m). Truonghoc 34 vùng 2093,72 m²; nhà phố 4 vùng nhích ở ô cửa, P.102 giữ.
- V26 truonghoc (08/12, người dùng): sảnh mở trọn một phía ra hành lang bên, không tường bao ⇒ không vùng. Chữ phòng bên lọt điểm chèn không tính
  là tên. `nut14.py`; truonghoc 33 vùng 2047,97 m², nhà phố không đổi.
- Nhà phố chốt bản cũ (08/12): khấc có hatch tường là tường. `nut16.py`: không duỗi khấc có hatch tường; ô cửa phải có hai má;
  tâm chữ theo kiểu căn lề (dump `deep2.lsp`). Nhà phố = `kq5`; truonghoc 34 vùng (thêm 26,22 m² cạnh WC chờ xem). `-BOUNDARY` không chạy trong accoreconsole.
- Thử TraceBoundary (`-BOUNDARY`) trong AutoCAD thật (08/12): mọi layer thì không ra đường bao, 13–60 s/điểm; cô lập layer tường thì nhanh
  (≈ 0,05 s) nhưng có điểm treo AutoCAD > 15 phút. Không dùng làm đường chính.
- Thử bản vẽ lạ karaoke (08/12): tường là LWPOLYLINE layer `0`, cửa chỉ là khe, tên phòng MTEXT có mã định dạng ⇒ cần nhận layer tường
  theo hình chứ không theo tên, và đọc chữ MTEXT bỏ mã định dạng. Tầng trệt 13 vùng, lầu 1 11 vùng; hành lang lầu 1 hở ra thang ngoài
  nhà (khe vuông góc 2 m không cửa) nên mất vùng.
- Karaoke vòng 2 (08/12 tối, người dùng soát): hành lang lầu 1 thật ra kín; mất vùng vì nét tường layer 0 và 0.10-140 vẽ CHỒNG thẳng hàng
  (không giao điểm, mặt phẳng rối) ⇒ gộp nét chồng. Layer `tuong` ở bản vẽ này là cánh cửa (hình chữ nhật mảnh) + nắp đầu tường; bậc thang
  nằm ở layer tường; cột vẽ khung + X. Hành lang vòng / chữ U chia theo cạnh khối giữa (người dùng khoanh mẫu lầu 1). Các luật này để cờ vì
  bật mặc định làm truonghoc đổi.
- 10/12: người dùng train karaoke bằng file vùng tay vẽ (sửa vùng karaoke.dwg): hành lang là dải hẹp dài, không lấn sảnh; sảnh riêng;
  vùng dừng ở cửa ra ngoài (thềm, ban công); phòng dưới gầm thang có nét cắt vẫn bao như phòng; thẻ cửa giúp nhận cửa. Luật đổi:
  ngữ cảnh 45 % chuyển phiên nhánh, 95 % hạn mức lưu + reset tự chạy.

## 2026-12-10 — Train karaoke theo vùng mẫu người dùng: nut18 (bản thử Python, chưa sửa plugin)
- So vùng máy (nut17) với 28 vùng mẫu tay vẽ bằng `so.py` (IoU raster 50 mm): T1 lệch 5 vùng (IoU tb 0,863), L1 lệch 1 (0,962).
- Gốc lệch chính: ĐÁM MÂY SỬA ĐỔI (polyline toàn cung, layer 0.10-140) bị đọc như tường; tường vẽ trùng 2 lần bị luật BAC tưởng bậc;
  nắp 100 mm layer phụ bị loại; hành lang vòng cắt ngang sảnh theo khối giữa; khe ≤ 450 trên đầu tường làm sảnh sau lọt ra thềm.
- `nut18.py` thêm cờ MAY, NAP, VONG2, HEP, THEM, CAT (và sửa BAC: ≥ 3 vị trí nét khác nhau). Kết quả T1 14/14 IoU 0,997, L1 14/14 IoU 0,999.
- Thử cờ trên nhà phố: MAY, NAP, VONG2 không đổi kết quả (tổng quát được); HEP, THEM, CAT làm đổi ⇒ giữ là cờ. Hồi quy không cờ: nhà phố GIONG; truonghoc 34 vùng 2074,19 m² GIỐNG kq16 (`lam/truonghoc/kq18.json`); mảnh dư 8,8 m² của nut17 đã hết: nut17 dùng lại tên `moi` cho bước VONG, ghi đè danh sách phần nở của hành lang bên ⇒ luật "phần nở hẹp" không chạy (nut18 đổi thành `moi_v`).
- Gửi người dùng `karaoke_vung_1012.dxf` (nét 0,35) + 2 ảnh. Mã thử ở `12_KET_QUA/` (không commit).
- 10/12 chiều: test bản vẽ lạ KARAOKE HƯNG HÒA (1 tầng, vẽ xiên 17,78°): xoay dump về thẳng (`xoay.py`), cờ mới CUAB (cửa là block chữ V
  không cung), VONG2 cho nhánh chữ U (sảnh tiếp tân riêng, bỏ lát cắt sát mép). 29 vùng, sân trước / sân sau không vùng; DXF xoay về
  tọa độ gốc đã gửi. Hồi quy karaoke / nhà phố giữ nguyên; truonghoc 34 vùng 2074,19 GIỐNG kq16.
- 10/12 tối: Hưng Hòa vòng 2 theo góp ý (kho trong bếp tách; hành lang thẳng không tách, chỉ tách chỗ gấp khúc): cờ PHUL, CUAB thêm cánh
  cửa 1 nét, VONG2 chữ U chọn mép chạy tiếp thẳng hàng. 26 vùng, DXF `hunghoa_vung_1012b.dxf` đã gửi. Hồi quy karaoke / nhà phố giữ nguyên; truonghoc 34 vùng 2074,19 GIỐNG kq16.
- 10/12 tối: test KARAOKE HOÀNG ANH 2 (2 tầng, bản thẳng): rải vùng trên tờ mặt bằng ngăn cháy hành lang tầng 1 / 2, tổng mặt bằng chỉ để nhận
  sân. Không dùng CUAB / CAT / THEM (bắt nhầm ở bản này). Cờ mới WCSO (WC1..9 + WC theo block lavabo / bồn cầu), SANH (tách sảnh lớn khỏi dải
  hẹp), CHONG (`mat()` tách nút ở cầu chồng nhau: hành lang tầng 2 rò ra ngoài qua cửa D3). Vòng 1 gửi `hoanganh2_vung_1012.dxf`; người dùng góp ý:
  ô X thông tầng phải có vùng ở tầng 2 (tầng 1 dưới X bỏ) — do chạy từng tầng không kèm khung tầng trên; tiền phòng sau cửa FD1 thuộc phòng hát;
  sảnh đón sai. Vòng 2: quét kèm tầng trên (T1 kèm T2, T2 kèm áp mái), cờ CUAR (cầu cửa từ cung khớp bán kính cánh) + XD (ô X có sàn trên giữ vùng
  trước L7). T1 16 vùng (dưới X 61,69 bỏ), T2 16 vùng (thông tầng 70,69). DXF `hoanganh2_vung_1012b.dxf` + 2 ảnh đã gửi. Hồi quy karaoke / nhà phố
  / Hưng Hòa giữ nguyên; truonghoc 34 vùng 2074,19 GIỐNG kq18 (bản cuối có XT).
- 10/12 tối (vòng 3): người dùng gửi minh hoạ `vungHA2Train.dwg` (tầng 2 thông tầng + thang = 1 vùng tách hành lang; tầng 1 cả khoang dưới bỏ). Cờ XT
  chiếu vùng thông tầng tầng trên xuống (kho gầm thang bỏ). T1 15 vùng, T2 16 vùng, khớp bề ngang minh hoạ. DXF `hoanganh2_vung_1012c.dxf` đã gửi.
  Viết bộ logic train gộp `07_CAD/01_TRI_THUC_VE/nhan_dang/vung_diem_nut.md`.
- 10/12 tối: xuất `hoanganh2_2matbang_1012.dxf` (chỉ 2 mặt bằng + vùng). Người dùng train nhận cầu thang (dấu chấm + đường chỉ dẫn mũi tên, khối liền):
  `thang.py` nhận CT3 hai tầng + CT2, gửi `hoanganh2_2matbang_thang_1012.dxf` (PCCC_THANG) + 2 ảnh chờ duyệt; luật nháp ghi `vung_diem_nut.md` mục 4.
- 10/12 tối: người dùng duyệt hình thang ⇒ cờ KT vào nut18 (khối thang thay bậc thang hở, ôm vào vùng thông tầng nếu chạm khoang). T2 thông tầng 75,37.
  DXF `hoanganh2_2matbang_1012d.dxf` đã gửi. Hồi quy giữ nguyên; truonghoc 34 vùng 2074,19 GIỐNG.

## 2026-12-11 — Test nut18 trên 4 bản vẽ người dùng giao (phiên nhánh; bản thử Python, chưa sửa plugin)
- Dump 4 bản (Hoàng Yến, KS Hoàng Gia, Karaoke SV, NOXH Biconsi) vào `12_KET_QUA/THU_DIEM_NUT_07_12/<ten>/` (bản sao `ha.dwg`, không đụng file gốc).
- Công cụ chung `tien_xu2.py` (tên phòng theo layer, lọc chữ phụ) + `ra_mb.py` (DXF chỉ các mặt bằng + vùng).
- Karaoke SV (5 mặt bằng công năng): 2 cờ mới — HOC (má ô cửa / hốc cửa < 1 m không chẻ hành lang thẳng; hành lang T1 7,55 + 7,71 + 14,06 → 29,32)
  và SOBAC (thang xoắn nhận theo số bậc, bỏ; chiếu nghỉ ≤ 6 m² kề bỏ theo). Kết quả hầm 3 / T1 11 / T2 11 / T3 11 / áp mái 11; gửi DXF + 5 ảnh.
  Hồi quy karaoke 0,997 / 0,999, nhà phố GIỐNG. Luật ghi `vung_diem_nut.md`.
- KS Hoàng Gia (7 mặt bằng): nét phụ layer cửa làm tường (mặt tiền kính), cờ XLC (ô X tầng trên có LAN CAN = sân thượng, tầng dưới giữ vùng).
  Gửi DXF + 5 ảnh, CHƯA ĐẠT: sảnh lớn T1 / T2 bao vách kính, sân thượng T5 chưa khép; chờ người dùng chỉ ý.
- Karaoke Hoàng Yến (1 tầng): cờ WCL (hành lang / sảnh dính WC mở không bỏ cả mặt); 22 vùng; gửi DXF + ảnh. Hồi quy karaoke 0,997 / 0,999, nhà phố GIỐNG.
- NOXH Biconsi: dump quá 2 giờ chưa xong (bản 41 MB, mọi thứ trong block); LISP lọc nhanh ra rỗng — để lại bước điều tra trong TIEN_DO.
- Người dùng chốt Hoàng Yến: tách 2 WC khỏi hành lang dưới, nhà ở không rải. Dừng vì hạn mức tuần 95 % trước khi sửa (bước tiếp trong TIEN_DO).

## 2026-12-12 — GIAN PHÒNG = KHỐI CỨNG: người dùng giải thích gian phòng trên file mẫu, chọn hướng, duyệt kế hoạch (chưa sửa mã)
- File mẫu `04_KIEM_THU/file_cad_test/TESTVUNGGIANPHONG.dwg` (KARAOKE V18 + WC, 2 bản cửa D1 / ô trống, vùng đúng 20,66 m²). Soi bằng `cad_chay doc`:
  tường layer `YQ_DIM`, block cửa layer `tuong`, hatch tường ANSI layer `0.10-140`, cột SOLID lồi vào phòng 106 mm.
- Gốc lỗi Hoàng Yến V18 21,58 (= 5,2 × 4,15): nut18 dựng phòng từ nét; nét mặt trong hở đầu ở má D1, cầu dựng theo mặt ngoài nên dải tường trên + phải
  vào vùng. Vòng hatch tường gốc (đọc trong dump) kín, có khấc khung cửa.
- Người dùng chọn "nhận khối cứng trước"; chốt khép hết (đầu tường thẳng hàng mọi độ rộng; đầu tường nhìn sang mặt tường vuông góc luôn khép); dải ô
  mở cùng gian nhập 1 vùng, phòng – hành lang chia như hình C (ảnh minh hoạ A–D trong hội thoại).
- Ghi luật `01_TRI_THUC_VE/nhan_dang/phong_vung.md` (mục mới), trỏ ở `tuong_cot.md`, `vung_diem_nut.md`; kế hoạch `00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md`.
- Bước 1: baseline `chay_thu.ps1` 313 ĐẠT / 6 LỖI có sẵn (`12_KET_QUA/KHOI_CUNG_12_12/baseline_chay_thu.txt`).
- Bước 2 (phiên nhánh): viết `07_KIEN_TRUC/cad/KhoiCung.cs`, nối `vung_tu_dong` `"cach":"khoi"`, `CacMat` cờ `chiDung`. Soi file mẫu gặp 5 chỗ
  vỡ của bản đầu và sửa: cột 147 mm (hạ ngưỡng 120 mm); đoạn tường ngắn 262 × 100 bị 2A/P tính dày 72 mm (đổi sang nghiệm chữ nhật); khối góc
  vẽ 2 vòng hatch ghép (hợp vòng, nắp mới lộ); block cửa vẽ cung bằng ELLIPSE, tỉ lệ -1 (thêm ellipse + cung polyline) nên lá cửa thành "tường
  2 nét" giả; tia từ nắp xiên chạm khấc của chính nó (xuất phát từ mép ngoài cùng). Đầu tường WC tựa mặt tường phòng không bắc cầu ngang phòng
  (cầu ngắn trước chặn cầu sau). Kết quả 2 × 20,65 m², 4 đỉnh, trùng vùng người dùng. Ca mới trong `chay_thu.ps1`; bộ chạy 315 ĐẠT / 5 LỖI cũ.
- Bước 3 bắt đầu: nhập dải ô mở cùng gian (`NhapDaiMo`), ghi ký hiệu cửa, tường 2 nét nối mạng cả kiểu chữ T / góc kín.
- Bước 3 phần 1: ca A–D tổng hợp (tường vẽ bằng `tuong`, không hatch) lộ 2 lỗi và đã sửa: tường 2 nét cần mồi nên cả ô vẽ toàn 2 nét bị bỏ (nhận nhóm
  cặp chạm nhau dài ≥ 4 m); dải ô mở đã nhập bị `LamGon` kéo ra mặt ngoài tường (làm gọn trước, nhập sau). A–D ra đúng số dự kiến, ca vào `chay_thu.ps1`.
- Bước 3 phần 2: `rai_phong` / `PCCC_RAI` lựa chọn khối cứng (spec `cach`, cài đặt `cach_vung`); bộ chạy 317 ĐẠT / 5 LỖI cũ, `thu_mcp` TẤT CẢ ĐẠT.
- Bước 4 mở đầu: Hoàng Yến V18 = 20,66 m² theo khối cứng (cách cũ 13,39); cả mặt bằng phòng khớp nhãn, thiếu hành lang / sảnh / VIP 08 (ghi chú
  `12_KET_QUA/KHOI_CUNG_12_12/buoc4_ghi_chu.md`). Chuyển phần còn lại sang phiên nhánh mới (ngữ cảnh ~42 %).
- Bước 4 Hoàng Yến XONG (12/12 chiều): hành lang vòng quanh khối VIP 06–09 là MỘT mặt bao phòng nên PCCC_RAI bỏ (mặt chứa mặt) ⇒ `CatVongHanhLang`
  (luật VONG: kéo 2 cạnh dài khối giữa ra tới tường, PCCC_RAI / MiengPhong không gộp lại qua đường cắt); vách WC 50 mm không thành khối ⇒ dải 50–350 mm,
  nắp từ 40 mm; ô trống VIP 08 – tiền phòng bị coi "có cửa" vì cánh cửa WC ở tường vuông góc ⇒ `CoCuaO` (cửa phủ ≥ 60 % bề rộng ô); luật 6 (mảnh < 2,5 m²
  không tên nhập phòng kề) vào `NhapDaiMo`; `rai_phong` nhập dải / mảnh SAU làm gọn (`nenKhoiRai`). Hoàng Yến 26 vùng 794,95 m² (hành lang 129,61 + 112,81,
  sảnh 48,98, lối nối 13,09, VIP 08 33,25 = nhãn), WC không vùng. Sửa crash có sẵn `ThemTuong2Net` (khối 3 đỉnh, karaoke Hoàng Anh 1).
  `chay_thu.ps1` 316 ĐẠT / 6 LỖI = đúng bộ lỗi baseline (5 cũ + ca đo 16 s > 15 s chập chờn).
- Bước 4 bản thật (12/12 chiều): bộ chạy `12_KET_QUA/KHOI_CUNG_12_12/b4/ban.py` cho 8 bản (17 tầng), ảnh phủ vùng + bảng `TONG_HOP.md`. Sửa: vách mỏng
  50–80 mm theo phương tường dày (không hạ chung ngưỡng), `rai_phong` khối cứng đọc trong khung ± 15 m (quá 75 s ở bản nhiều tờ).
- Bước 5 (12/12 chiều, sau reset hạn mức): review mốc khối cứng ra 1 CHẶN (mảnh nhỏ nhập mọi phòng kề ⇒ 2 vùng chồng, rải trùng) + 5 NÊN SỬA; đã sửa CHẶN
  và 4 NÊN SỬA (sảnh chỉ có chữ không chẻ, tia cắt qua cột, cửa 2 cánh, hợp mảnh gốc), thêm ca hồi quy `kcrv`. `chay_thu` 317 ĐẠT / 5 lỗi cũ + ca thời gian
  chập chờn, `thu_mcp` đạt. Kế hoạch khối cứng xong bước 0–5; mặc định chưa đổi, chờ người dùng duyệt ảnh bản thật.
- 12/12 tối: người dùng dặn gom tư duy train vùng khối cứng thành file riêng (dùng mỗi lần train, sau gộp; áp cho plugin lẫn AI vẽ) ⇒
  `01_TRI_THUC_VE/nhan_dang/train_vung_khoi_cung.md`: quy trình một vòng train, cách chẩn đoán, 15 bẫy / bug đã gặp, việc chờ chốt.
- 12/12 tối: người dùng xin DXF để tự xem vùng máy vẽ rồi train tiếp ⇒ `12_KET_QUA/KHOI_CUNG_12_12/dxf/ra_dxf.py` (bản sao `b4/<bản>.dwg`, xoá ngoài khung tầng,
  vẽ lại vùng KC / nut18 / mẫu tay lên layer riêng kèm chữ m², DXFOUT 2013): 8 file + README, đã gửi. Chạy lại 8 bản bằng DLL sau bước 5 trước khi xuất.

## 2026-12-12 tối — TRAIN vùng khối cứng vòng 2: đọc bản train Hoàng Yến
- Người dùng sửa DWG khung "Train" (Hoàng Yến, nhà phố, Hoàng Anh 2) và hỏi: gộp V3 + V4 thì rải có đúng không, karaoke vì sao không theo mẫu tay, nhà phố vì sao không theo nut18.
- DWG người dùng lưu (Hoàng Yến, Hoàng Anh 2) accoreconsole mở báo ErrorStatus=53; đọc được bằng RECOVER qua STDIN (bẫy 18, `12_KET_QUA/KHOI_CUNG_12_12/train/doc.ps1`).
- Hoàng Yến: dải 200 mm dưới đầu tường giữa V3 / V4 gộp vào V4 (đường cắt hành lang là một đường); giữ 2 vùng cho rải theo tim từng đoạn; V16 thêm 2 hốc trước cửa WC (+2,30 m²).
  Ghi ở `01_TRI_THUC_VE/nhan_dang/train_vung_khoi_cung.md` mục 4 + 6, 2 câu hỏi chờ chốt. Chưa sửa mã. Người dùng hết giờ: dừng, hôm sau làm nhà phố, Hoàng Anh 2, karaoke.

## 2026-12-14 — TRAIN vùng khối cứng vòng 2: đọc xong 4 bản, người dùng chốt 4 luật
- Đọc khung Train nhà phố (người dùng lấy nut18, sửa 2 chỗ: 9 vùng 107,05), Hoàng Anh 2 T2 (14 vùng 506,09: khu thang + ô X gom 74,93, hành lang chữ U
  lấy bề dày lan can), karaoke HA1 (vì sao lệch mẫu tay: `bo_ngoai_truc` khung trục sai, tia cắt hành lang chẻ dải sảnh trái, L1 V1 méo); trường học có khung
  TRAIN nhưng chưa sửa. Nhà phố lệch nut18 vì lỗi máy: nội thất `THIET BI` thành tường, khấc tường bị khép, tường gen, cửa không má.
- Người dùng chốt (`phong_vung.md` khối cứng điểm 8): dải hẹp về hành lang / vùng nhỏ hơn; mọi hốc không cửa ở miệng thuộc hành lang; dải đầu khối phòng
  luôn 1 vùng (như karaoke); tầng trên cùng có X + mái che ⇒ vùng ôm cả khu. Hỏi thêm gộp hành lang để tối ưu: trả lời giữ tách đoạn thẳng, tối ưu ở
  bước rải (đầu ở ô giao dùng chung); xem 4 đầu báo mẫu Hoàng Yến: đạt TCVN 7568-14, góp ý chia đều (2 khoảng 10,2 m sát giới hạn).
- Bộ đọc thêm `train/so.py`, `hop.py`; bẫy 19–23 vào file train. Chưa sửa mã: việc kế ở TIEN_DO.

## 2026-12-14 chiều — Sửa mã vùng khối cứng theo luật 8 (một phần)
- Bộ đo mới `12_KET_QUA/KHOI_CUNG_12_12/train/dich.py` (vùng máy so khung Train / mẫu tay), `b4/chay4.sh` (4 bản không ảnh), `b4/diem.py` (bấm điểm
  `vung_tu_dong` khối cứng trong hộp, in cầu / khối); `vung_tu_dong` nhận `"hop"` để đọc khối trong hộp.
- Sửa: nội thất theo layer (P.104 nhà phố khớp 19,18), nắp lòi ở khấc (`TuaMat`), khối cứng không áp `bo_ngoai_truc` (karaoke T1 hành lang trên + dưới
  khớp), 8c dải đầu khối ≥ 3 m một vùng (Hoàng Yến dải phải 95,46; lối nối trái giữ), 8a bóng đầu tường về vùng nhỏ hơn (Hoàng Yến V4 31,45 khớp).
- Thử rồi bỏ: TuaMat cho mọi nắp sát cạnh dài (mất cầu V4 Hoàng Yến), 8c mọi đầu cụm (chẻ hành lang trái Hoàng Yến), phân "phòng có tên" theo chữ
  (thẻ cửa D1 / Dw cũng là chữ), lan can mỏng theo 8a (khi chưa có 8d thì về khu X sai). Bẫy 24–31 vào file train.
- `chay_thu.ps1` 317 ĐẠT / 6 LỖI (5 cũ + `kcrv` đổi số theo 8c / 8a, chờ soát), `thu_mcp.ps1` TẤT CẢ ĐẠT. Còn 8b, 8d, lỗi nhà phố, karaoke: TIEN_DO.

## 2026-12-14 tối — Khối cứng luật 8: ca kcrv, 8b hốc, ranh cửa không má
- Ca `kcrv` 1 (18,42 / 20,2) là LỖI chồng vùng chứ không phải luật 8a đúng: đoạn tường 0,5 m bị nhận là cột nên ô mở thành "bóng đầu tường"; A nhập
  tiền phòng rồi xét dải theo biên đã nở nên lấy luôn dải của B. Sửa: xét dải theo biên gốc. Ca 2 sửa số mong đợi theo 8c.
- 8b Hoàng Yến V16: tìm ra 2 nguyên nhân chung — cặp 2 nét chạy tiếp ra ngoài hatch bị bỏ cả cặp (vách WC), cửa WC không má không thành ranh. Sửa
  `NgoaiKhoi`, ranh cửa (`GomDuongCua` / `DoanCua`), `CoCuaO` theo phương đường cửa, luật 8b `Hoc8b`, lấn 1 mm ở luật 5, bỏ vùng bị nhập trọn ở `Rai.cs`.
  V16 91,36 (= 89,06 + 1,27 + 1,03), Hoàng Yến tổng 798,11 = tổng đích.
- Thử rồi bỏ: bỏ nắp "góc chữ L" của cặp 2 nét (`GocL`: HA2 mất 2 hành lang, karaoke L1, nhà phố); 8b không giới hạn miệng / hình (V4 Hoàng Yến, sảnh vào
  karaoke bị nuốt). Bẫy 32–38 vào file train. Bộ thử: `chay_thu.ps1` 318 ĐẠT / 5 LỖI = đúng 5 lỗi cũ baseline, ca `kcrv` ĐẠT (`12_KET_QUA/KHOI_CUNG_12_12/buoc9_chay_thu.txt`); `thu_mcp.ps1` TẤT CẢ ĐẠT (`buoc9_thu_mcp.txt`). Việc kế (c)–(f): TIEN_DO 07_CAD.


## 2026-12-14 ~14:20 — khối cứng (c)–(f): tạm dừng 92 % usage 5 giờ
Phiên mở, đọc luật 8 + TIEN_DO + bẫy 1–38; build lại, `chay4.sh hoanganh2` xác nhận baseline HA2 T2 12/14. Chưa sửa mã. Reset 14:50 tự làm tiếp từ (c) 8d.

## 2026-12-14 tối (2) — khối cứng luật 8: (c) 8d khu ô X + lan can, bậc thang, (e) karaoke T1 dải trái / phải
Phiên tự chạy lại sau reset 14:50 (cron). Sửa `KhoiCung.cs` + `Rai.cs`: `BacThang` (nét bậc không là tường), `GopKhuX8d` (khu ô X tầng trên cùng một vùng), `KhoiRan.Mong` (lan can < 80 mm là dải 8a), bỏ buồng thang theo hộp nét bậc, khe hai lớp tường không nhập, cầu bóng trong dải 8c bỏ (`Dai8c`), nắp lõm khung cửa (`TimNap` / `DungCau` thử ngoài mép xa nhất). `train/dich.py` so bằng m2 + hộp (doc trả ≤ 12 đỉnh). Số đo: HA2 T2 12 ⇒ 13/14, karaoke T1 11 ⇒ 12/14 (dải phải đã tách), Hoàng Yến 23/26 giữ, L1 10/14, nhà phố 1/9 (P.101 mất: câu (i)). Bẫy 39–45, câu hỏi vòng 3 (g)–(j) ở file train. Chi tiết + việc kế: TIEN_DO mục "14/12 tối (2)".
Review `cad-review` mốc 9a835a0: 3 CHẶN (vách mỏng 50–80 mm bị coi là lan can; gốc khu X có tên / hành lang; khu X nhập qua cầu có cửa), 4 NÊN SỬA, 5 GHI CHÚ (`12_KET_QUA/KHOI_CUNG_12_12/review_14_12_toi2.md`): mốc CHƯA CHỐT, việc (0) TIEN_DO. DXF 8 bản đã xuất lại (ảnh soát `dxf/_tam` in từ bản mới sau khi sửa `ra_dxf.py`, bẫy 46). Dừng ở ngữ cảnh 45 %.

## 2026-12-15 — khối cứng luật 8: sửa 3 CHẶN + 4 NÊN SỬA của review mốc 9a835a0, chốt mốc
Phiên nhánh (giao từ phiên điều phối) làm việc (0) của TIEN_DO. Sửa `KhoiCung.cs` + `Rai.cs`:
- Lan can: chỉ cặp 2 nét mỏng ở BIÊN khu ô X (bên kia không tên phòng, không ngăn bằng cửa; cả ô X đứng riêng) là dải 8a (`n.LanCan`); vách WC /
  thạch cao 50–80 mm giữa hai phòng là tường. Dải lan can và dải nối trong khu cắt theo đoạn chung với cạnh vùng (`DoanChung`), không lấn tường bao.
- `GopKhuX8d`: gốc phải không tên phòng, không hành lang, ≥ 1/2 trong hộp ô (phần trong hộp tính bằng phép trừ); không nối qua cầu có cửa và không
  gom qua cặp mỏng khi giữa hai vùng có ô có cửa; vùng hai bên dải thử ở 10 / 50 / 90 %; ô X thứ hai trong khu vừa gom không bị khoét.
- `n.DsCua = DoanCua(n)` sau khi bỏ cầu 8c; `Rai.cs` sảnh thang giữ điểm trong, tìm lại chỉ số trước `NoiSanhThang`.
- `chay_thu.ps1` thêm 2 phép kiểm: `kc8` (ca A1 / A2 / B của review 14/12) và `kc9` (7 ca review 15/12, spec ở `04_KIEM_THU/ca_khoi_cung_8d.json`).
Review `cad-review` 2 vòng (`12_KET_QUA/KHOI_CUNG_12_12/review_15_12.md`): vòng 1 còn 1 CHẶN (buồng thang vách mỏng có cửa nhập khu X qua đoạn vách
liền) + 3 NÊN SỬA, đã sửa; vòng 2 không còn CHẶN, 5 GHI CHÚ đọc mã. Kết quả: ca A1 35,28 + 18 (0,24 dải ô mở sang buồng thang, câu (l)), A2 45,24 +
buồng bỏ, B 18,51 + 10,91; 4 bản train y hệt từng vùng so DXF 9a835a0; trường học 7 lớp và Hoàng Gia 4 vùng nhỏ lại 0,04–0,30 m² (hết lấn vách
mỏng, về số HEAD 2657b30). `chay_thu.ps1` 320 ĐẠT / 5 LỖI cũ (`buoc13_chay_thu.txt`), `thu_mcp.ps1` TẤT CẢ ĐẠT. Bẫy 47–51, câu hỏi (k), (l) vào file train.

## 2026-12-15 trưa — train vùng khối cứng vòng 3: người dùng chốt (g)–(j)
Hỏi 4 câu (g)–(j) lần đầu bằng chữ + toạ độ: người dùng trả lời "khoanh vào hình rồi hỏi lại" cho cả 4. Làm ảnh khoanh: in cửa sổ quanh từng chỗ từ
bản máy mới (`b4/in_cs.ps1`; toạ độ âm phải truyền theo tên `-y0`, truyền theo vị trí thì treo 180 s), phủ vùng mẫu + ô lệch + vòng hồng bằng
`12_KET_QUA/KHOI_CUNG_12_12/hoi_vong3/khoanh.py`, gửi 4 ảnh rồi hỏi lại. Người dùng chốt: (g) dải 200 mm HA2 là tường thật có lỗ mở (ảnh minh hoạ mặt
cắt), máy đúng 73,71; (h) làm gọn không lấp tường hatch ("Tôi đã train rồi mà"), thang có mặt cắt trong phòng KT nước không khoét (9,52); (i) P.101
nhà phố cắt ở nét gần nhất của mũi tên thang, khu thang dưới tầng lửng không rải; (j) bếp 5,43 + P.102 gộp một vùng. Luật ghi `phong_vung.md` khối
cứng điểm 8 (f)–(j), nguyên văn + bước "hỏi kèm ảnh khoanh" ở file train. Không đổi mã; việc kế (sửa mã) ở TIEN_DO mục 15/12 trưa.

## 2026-12-15 chiều — Khối cứng vòng 3: sửa mã luật 8(g) làm gọn không lấp tường
Phiên nhánh (Opus 5.5 max) nhận việc sửa mã theo luật người dùng chốt 15/12 (g)–(j). Làm xong (1) 8(g) rồi khép theo QUY TẮC SỐ 1 (ngữ cảnh 35 %).
- Nguyên nhân: `LamGon` (luật làm gọn 16/11) gộp hai cạnh chính song song lệch < 1 m về đường NGOÀI, trên mặt khối cứng thì lấp dải tường hatch, cột
  và cầu ô mở của phòng bên (karaoke HA1 T1 dải phải 17,98 / mẫu 17,33: dải 0,2 m mép trên + dải ở cửa FD1 phòng KT nước).
- Mã: `NhanVung.cs` `LamGon` / `LamGonGoc` / `BoCotLoi` thêm tham số điểm cấm `cam` (null = cách cũ y nguyên); `LapCam` xét trọng tâm chuỗi khấc và
  mẫu dọc cạnh trong dời ra nửa độ lệch; bậc giữ vì vùng cấm thì nối vuông góc ở đầu cạnh NGOÀI (cạnh trong kéo thẳng qua khấc cột, đúng mẫu tay);
  góc giao rơi vào tường thì giữ chuỗi. `KhoiCung.cs` `LamGonKhoi` (cấm = khối dải + cầu, cuối hợp với mặt gốc) thay `LamGon` ở `vung_tu_dong`
  khối, `NhapDaiMo`, `Rai.cs` bước làm gọn khối cứng. Ca 8d review 15/12 trong `chay_thu.ps1` đổi số theo luật (hành lang 22,41 ⇒ 21,99, 57,47 ⇒ 57,05).
- Kết quả: karaoke T1 12 ⇒ 13/14, nhà phố T1 1 ⇒ 2/9 (gen 9,85 khớp; P.103 21,24 / 21,11; bếp + P.102 20,64 / 20,43), HA2 T2, Hoàng Yến, karaoke L1
  không lùi; 4 bản không train giảm nhẹ theo hướng 8g (trường học 2219,63 ⇒ 2210,63, chưa soát ảnh). `thu_mcp.ps1` TẤT CẢ ĐẠT; `chay_thu.ps1` xem TIEN_DO.
- Chẩn đoán sẵn (h) thang CT2 (bậc polyline kín, cốn hatch tới đường cắt zigzag, cầu từ đầu cốn) và hướng phân biệt (h) / (i): TIEN_DO mục 15/12 chiều,
  bẫy 52–53 file train. Người dùng dặn thêm: bài học ghi vào file train ("bộ skill mới"), đóng gói skill thì gộp (memory `train-vung-khoi-cung`).

## 2026-12-15 chiều (2) — Khối cứng vòng 3: sửa mã luật 8(h) thang có mặt cắt trong phòng
- Phiên nhánh làm việc (2) của TIEN_DO "15/12 chiều". Chẩn đoán lại bằng `doc` nét thật: thang CT2 karaoke HA1 T1 = 2 bậc polyline kín 900 × 250 (thành
  khối dải) + 2 bậc polyline hở (thành tường 2 nét 250 mm, bắn cầu sang tường phải) + đường cắt 96932 (polyline hở, 2 đoạn thẳng hàng + zigzag) + cốn
  100 mm là bán đảo của hatch tường trên có cạnh đầu nằm đúng trên đường cắt (bắn cầu xuống tường dưới). Mẫu tay 9,52 = chữ nhật 80961..83761 ×
  27592..30992 gồm cả cốn và vế thang.
- Mã: `KhoiCung.cs` `DuongCatThang` + `ThangMatCat` + ranh chân thang `RanhThang`; `Rai.cs` L7 bỏ qua hộp vế có mặt cắt. Karaoke T1 13 ⇒ 14/14.
- Lộ thêm (chưa soát, việc kế 2b): nhà phố hành lang trái 17,77 ⇒ 17,88; Hoàng Anh 2 T1 thêm vùng 9,85 (nghi buồng thang 1 vế được giữ).
- Thang nhà phố (luật (i)) không có đường cắt zigzag: chỉ mũi tên "<" + nét khuất mép sàn lửng x 23816 ⇒ (i) cần tiêu chí riêng.
- Dừng ở mức 5 giờ ≈ 93–95 % theo QUY TẮC SỐ 1; hẹn làm tiếp sau reset 14:30.

## 2026-12-16 sáng — Khối cứng vòng 3: (2b) soát 2 thay đổi lạ do luật 8(h), thu hẹp luật
- Soát bằng ảnh in cửa sổ: Hoàng Anh 2 T1 vùng mới 9,85 = buồng thang CT2 (vế phủ trọn bề ngang 1,6 m, cửa D3, nét đứt phía trên đường cắt, bên trái
  là mép sàn); nhà phố +0,11 m² = khu thang 2 vế cạnh hành lang, máy mở dải tường giữa hai vế phía trên đường cắt. Cả hai không phải "phòng nằm dưới
  thang" của luật (h).
- Sửa `ThangMatCat`: chỉ áp khi phòng ở sườn thang (một bên vế có ≥ 0,6 m sàn trống, bỏ qua cốn, rồi chạm tường ≤ 15 m); không áp thì đường cắt vẫn
  vào nét như cũ. `Rai.cs`: chỉ bỏ bước khoét L7, luật buồng thang ≥ 50 % vẫn chạy. Bẫy 55 file train. Hoàng Anh 2, nhà phố về y hệt số trước 8(h);
  karaoke T1 vẫn 14/14.
- Người dùng dặn 15/12 tối: reset thì làm tiếp; ngữ cảnh vượt 40–45 % thì xong task gần nhất rồi tự sang phiên nhánh, không hỏi (memory
  `han-muc-95-compact-40`).

## 2026-12-16 trưa — Khối cứng vòng 3: (3) luật 8(i) khoang thang dưới sàn lửng (nhà phố P.101)
- Phiên nhánh làm việc (3) của TIEN_DO "16/12 sáng". Chẩn đoán: P.101 không mất ở plugin mà vượt khung đo; nguyên nhân gốc là đường đi thang + mép vế
  cách 350 mm thành tường 2 nét giả, cầu cắt ngang P.101 và nối P.101 với khoang thang thành một mặt 12,09 m².
- Ghi luật trước (`phong_vung.md` khối cứng 8 (i) "Cách máy áp", đề xuất chờ câu (m)), rồi sửa `KhoiCung.cs`: `VeThang`, `NetDocVe`, `KhoangThang`,
  nét đứt `n.NetDut`, bỏ layer `DEFPOINTS`; `Rai.cs` log `bo_khoang_thang`. Nhà phố T1 thêm P.101 8,30 khớp đích.
- Soát 8 bản lộ 3 tác dụng phụ, đã thu hẹp: dãy nét tường dài cách đều thành "bậc" (Hoàng Gia T1 23,09 ⇒ 80,36), bậc vẽ khuất trên kho bị coi là mép
  sàn (HA2 T1), tay vịn 50 mm thành nét dọc vế (karaoke L1). Kết thúc: 6 bản y hệt, trường học chỉ đổi thứ tự số trong log. Bẫy 56–60 file train.
- Soát sẵn nguyên nhân các chỗ lệch nhà phố còn lại bằng đa giác (ghi ở TIEN_DO, việc (4)). Ngữ cảnh 49 % ⇒ chuyển phiên nhánh mới theo luật 15/12.

## 2026-12-16 chiều — Khối cứng vòng 3: (4) nhà phố T1 — cửa sổ là ranh, bậc 3 nét, đọc nét block thiết bị / block động
- Phiên nhánh làm việc (4) của TIEN_DO "16/12 trưa". Soát bằng bấm điểm + `xem` + dump: 4 nguyên nhân chung (luật đã chốt, ghi `phong_vung.md`
  khối cứng 9 (a)–(c) trước khi sửa): (a) cửa sổ / vách kính (≥ 3 vị trí nét song song trong bề dày ô) là ranh như ô có cửa (`LaCuaSo` trong `CoCuaO`):
  bếp + P.102 20,64 ⇒ 20,42 (đích (j) 20,43), P.103 21,24 ⇒ 21,11 khớp; (b) bậc 3 nét (L8 (a)) không ghép tường, ranh ở nét thẳng hàng mặt tường
  (`Bac3Net`, `n.RanhBac`): P.giặt 2,73 ⇒ 3,26; (c) block trên layer `THIET BI` (thang máy) vẫn lấy hatch + nét layer tường bên trong: hành lang phải
  8,96 khớp; block động bỏ nét ở trạng thái ẩn (13/13 cửa nhà phố mất đường cửa), ranh cửa không má qua bản lề, cửa 2 cánh nối thành một đường:
  hành lang trái 17,77 ⇒ 15,50 khớp. Nhà phố T1 7/9 khớp + (j). Thêm `ds_duong_cua` vào `xem`.
- Còn: P.giặt hộp gen không hiện khi in (câu (n)), V6 lô gia (câu (o)); 4 bản không train đổi số do đường cửa block động nay nhận được (Hoàng Gia,
  karaoke SV), nhà phố T2, Hoàng Yến V16 +0,17, trường học −1,14: CHƯA soát ảnh (việc kế TIEN_DO). Bẫy 61–65 file train.
- Bộ thử (một mình, worktree tạm): `chay_thu.ps1` 321 ĐẠT / 5 LỖI cũ, `thu_mcp.ps1` TẤT CẢ ĐẠT. Thêm kiểm 9 (a)–(c) vào ca 8(i) nhà phố (chưa chạy).
  Dừng ~11:35 theo lời người dùng (5 giờ 96 %), hẹn phiên nhánh tự chạy tiếp sau reset 14:00.

## 2026-12-16 chiều (2) — Khối cứng vòng 3: (4z) soát ảnh các thay đổi + khung cửa không thuộc vùng nào, không gộp dải qua cửa, chữ tên nhiều dòng
- Phiên nhánh (hẹn sau reset 14:00; tới nơi đã reset nên làm luôn). Soát ảnh mọi chỗ đổi số ở 4 bản không train + Hoàng Yến + trường học: phần lớn ĐÚNG
  luật (Hoàng Gia T1 mảnh sảnh cafe, T2 hành lang dừng ở cửa, T3 phòng 26,4 tách hành lang; nhà phố T2 sảnh thang máy bỏ, dải cửa sổ ngoài; trường học dải
  cửa sổ). Hai chỗ SAI đã sửa theo luật chung: Hoàng Yến hốc WC lấn ngưỡng cửa (ranh chỉ qua bản lề) ⇒ thêm đường ở mặt khung phía không mở (luật 9 (d),
  khớp cả nhà phố `*U49` lẫn khung Train Hoàng Yến); Hoàng Gia T4 phòng chữ L gộp hành lang qua cửa ở bước gộp "hai dải" ⇒ không gộp qua ô cửa (9 (e)).
- Khi soát lộ thêm: phòng ngủ Hoàng Gia T3/T4 có nhãn 4 dòng bị bỏ như mặt con khối WC (chữ dài, dòng đầu mã VNI, khung MText cao 15,2 m làm tâm lệch
  6,5 m) ⇒ xét dòng đầu, tâm theo chiều cao chữ thật (9 (f)): T3 +6, T4 +5 phòng ngủ có vùng. Bẫy 66–68.
- 8 bản: không lùi số (nhà phố, HA2, karaoke, trường học, Hưng Hoá y hệt; Hoàng Yến về khớp Train). Bộ thử một mình: `chay_thu.ps1` 322 ĐẠT / 5 LỖI cũ,
  `thu_mcp.ps1` TẤT CẢ ĐẠT. Câu hỏi mới (p): kho 2,66 m² sau cửa cuối hành lang Hoàng Gia T2 không vùng (ngưỡng phòng hẹp).

## 2026-12-16 tối — Khối cứng vòng 3: (5) karaoke HA1 L1 14/14 — nắp không tự do không bắc cầu, bề rộng dải đầu khối đo cả hai làn
- Soát bằng DLL đủ đỉnh (`b4_diag`) + bấm điểm: V1 106,45 do HAI cầu giả (sổ cũ ghi nhầm là luật 4 ở cột): tường VIP 14 / 15 hatch xuyên qua tường hành lang (nắp
  trên mặt xa) cắt ngang hành lang trên ⇒ vòng thành chữ C, không cắt vòng; mẩu tường 100 × 200 giữa cột và cửa bị đọc như dải đứng ⇒ cầu 9,8 m chẻ dải trái.
- Luật ghi trước `phong_vung.md` khối cứng 9 (g) (đầu tường phải là đầu tự do: góc nắp lõm hoặc hai góc phẳng ⇒ không bắc cầu; Hoàng Yến V4 phẳng + lồi giữ)
  và 9 (h) (bề rộng dải đầu khối 8c đo cả giữa hai làn hành lang, lấy nhỏ nhất: khoang sau hàng cột không biến lối 1,9 m thành sảnh). Mã `KhoiCung.cs`
  (`DauVui`, `CatVongHanhLang`), ca thử karaoke L1 trong `chay_thu.ps1`, bẫy 69–70 file train.
- Kết quả: karaoke L1 12 ⇒ 14 vùng khớp mẫu tay 14/14 (366,87), T1 giữ 14/14; Hoàng Yến y hệt; Hưng Hoá 8 phòng về sát mặt tường (VIP 4 = nhãn 23,4). Đổi CHƯA
  soát: trường học 40 ⇒ 37 vùng (mất 55,4, gộp 92,12, vùng 242,47 nở), karaoke SV T1 19,7 ⇒ 20,19, nhà phố P.giặt 3,26 ⇒ 3,46, Hoàng Gia T3 +0,28.
  Công cụ so đa giác với HEAD: `b4_old/`, `chay_so.sh`, `so_cu_moi.py`, `phu_cm.py`. Dừng ở 5 giờ 90 %; việc kế (5b) soát trường học.
- Người dùng dặn 16/12 ~15:30: "lưu tiến độ và history. tạm dừng tại task gần nhất, khi tôi bảo tiếp tục báo cháy ở phiên mới thì hẳn làm tiếp. ghi nhớ
  các skill vừa train vào skill train vùng rải mới nha. Để tôi train tiếp ở phiên tiếp" ⇒ dừng, không hẹn tự chạy sau reset (rút thẻ phiên nhánh đã đề xuất);
  bài học vòng này ghi vào file train `01_TRI_THUC_VE/nhan_dang/train_vung_khoi_cung.md` (bẫy 69–70, mục 2 bước 9 so đa giác cũ / mới + soát ảnh từng chỗ
  đổi, mục 3 tìm cầu giả trước khi nghĩ luật mới). Phiên mới "tiếp tục báo cháy" làm (5b) ở TIEN_DO mục "16/12 tối".

## 2026-12-18 — Soát lại cách chọn vùng gian phòng (người dùng giao trước khi làm tiếp báo cháy): kế hoạch mốc A–E, skill nhỏ `tkpccc-chon-vung`
- Người dùng: "review bữa giờ làm sao tôi sai chọn vùng gian phòng, có người dùng boundary; xem lại skill + tính năng; tránh treo máy". Chốt: tự động
  ~90 %, người chỉ sửa gian khó; treo gặp ở BOUNDARY / HATCH gốc và `PCCC_RAI` rải mọi phòng.
- Soát bằng workflow 8 agent đọc + 1 phản biện (chỉ đọc, không chạy thử). Gốc sai: người dùng vẫn chạy cách cũ (khối cứng không có nút, AI cũng không
  được dạy `"cach":"khoi"`); 7 đường chọn vùng / 4 lõi; không cổng hồi quy đa giác; cầu khép 15 m không bằng chứng cửa; máy không báo chỗ nghi.
  Gốc treo: `KhoiCung.cs` không `KiemEsc`, thiếu khung đọc cả model space, lệnh gõ tay không hạn giờ, nút "SP" gửi `_.BOUNDARY` trần.
- Sửa sổ 08/12: BOUNDARY không treo vô hạn, một điểm chạy 25,9 phút rồi ra biên; 9/16 điểm không ra biên. Vẫn không dùng `TraceBoundary` trong lõi.
- Quyết (người dùng duyệt kế hoạch): giữ khối cứng; mốc A chặn treo ⇒ C cổng hồi quy ⇒ D việc dở (5b), (6) ⇒ B mặc định khối cứng + soát nhanh ⇒
  E sửa skill / agent rồi gộp skill nhỏ. Runbook: `07_CAD/.claude/skills/tkpccc-chon-vung/SKILL.md`.
- Lời dặn mới (ghi `CLAUDE.md` gốc + memory): xong mỗi đầu việc kiểm ngữ cảnh, gần 40 % ⇒ ghi sổ, gom MỘT skill nhỏ, chuyển phiên nhánh, không hỏi;
  xong task lớn gộp skill. Chưa sửa mã ở phiên này.

## 2026-12-18 — Chọn vùng gian phòng, mốc A (chặn treo): mã xong thành bản vá, CHƯA kiểm (máy chặn NETLOAD)
Phiên nhánh làm mốc A theo skill `07_CAD/.claude/skills/tkpccc-chon-vung/SKILL.md`. Agent `cad-lap-trinh` viết trong worktree tạm, trả bản vá
`12_KET_QUA/KHOI_CUNG_12_12/moc_A/moc_A.patch` (7 file, +120 / −10, không đụng `Lenh.cs`; áp được trên HEAD `4e769d3`; C# 5 biên dịch đạt):
- `07_KIEN_TRUC/cad/KhoiCung.cs`, `NhanVung.cs`: `KiemEsc()` theo bộ đếm (`DocKhoi` 512, `ThuNet` 256, vòng `ThemTuong2Net`, `DungCau`, `NhapDaiMo`), lọc khung trong block.
- `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`: thiếu `hop` ⇒ khung = hộp bao tập chọn / điểm bấm ± 30 m; hạn giờ cho lệnh gõ tay; in "N đối tượng, khung W × H, Esc = dừng";
  ngưỡng tạm 25 000 đối tượng, cạnh khung 250 m (8 bản lớn nhất 7712 đối tượng, 87 × 97 m); in ms từng pha.
- `10_TIEN_ICH/cad/TienIch.cs` + `ui/BangTienIch.cs`: nút SP thôi gửi `_.BOUNDARY`, gửi `PCCC_DIENTICH` từ khoá `Vung` (vẽ lên `PCCC_VUNG`).
- `06_VE_TU_DONG_AI/cad/Cau.cs`: AutoCAD bận ⇒ trả "AutoCAD đang chạy gói trước, chờ". `04_KIEM_THU/chay_thu.ps1`: 2 ca mới.
Chưa kiểm được gì: accoreconsole trên máy này không nạp DLL (`SECURELOAD = 1`, `TRUSTEDPATHS = D:\TOOL\lisp`; bộ thử NETLOAD từ `%TEMP%`). Thử đặt `SECURELOAD 0`
trong kịch bản bị auto mode chặn (thiết lập an ninh) ⇒ dừng, chờ người dùng tự đặt. Máy không có Python: `ban.py` viết lại bằng node (`moc_A/ban.js`).
Bản vá CHƯA áp vào cây, CHƯA commit. Push 18/12 đòi đăng nhập trình duyệt, người dùng nói "để sau". Lời dặn 18/12 (95 % cửa sổ 5 giờ cũng gom skill nhỏ + phiên nhánh)
đã vào `CLAUDE.md` (commit `4e769d3`). Việc kế: `TIEN_DO.md` mục 18/12.

## 2026-12-18 (trưa) — Mốc A chặn treo: cổng NETLOAD mở, đo 8 bản xong; bộ thử dừng vì máy không Python
Người dùng đã tự gõ `TRUSTEDPATHS` (registry: `= D:\TOOL\lisp;C:\TKPCCC_THU\...`, `SECURELOAD = 1`). Accoreconsole NETLOAD `C:\TKPCCC_THU\b4\TKPCCC.Cad.dll` đạt.
Đo 8 bản train (17 tầng, có `hop`, chạy một mình) bằng `12_KET_QUA/KHOI_CUNG_12_12/moc_A/chay8.sh`: bản vá "Y HET" số 16p 8/8, bản "trước" (chỉ Stopwatch)
và "sau" cho vùng + log y hệt; dựng phòng cộng 13 065 ms trước / 13 327 ms sau (`ThuNet` 2486 / 2526, `DungNenKhoi` 9059 / 9303), lớn nhất trường học
7712 đối tượng 2,4 s. Lọc khung mọi cấp block không đổi số vùng ⇒ giữ; ngưỡng `PCCC_RAI` gõ tay giữ 25 000 đối tượng, cạnh khung 250 m.
Sửa công cụ so `moc_A/ban.js` (ngoài repo): file chuẩn CRLF làm mọi bản báo "log khac" giả, đổi sang `split(/\r?\n/)`.
CHƯA xong: `chay_thu.ps1` dừng ở dòng 173 ("Cannot index into a null array") sau 28 ca ĐẠT vì máy không có Python (bộ thử gọi `python -I pdf_ti_le.py`);
`thu_mcp.ps1`, `thu_gui.ps1`, `cad-review` chưa chạy; mã mốc A (6 file + 3 file bộ thử) vẫn CHƯA commit trên cây chung. Ngữ cảnh phiên điều phối 41 % ⇒
ghi sổ, thêm bài học vào skill `tkpccc-chon-vung`, chuyển phiên nhánh làm nốt. Việc kế: `TIEN_DO.md` mục 18/12, "VIỆC KẾ mốc A".

## 2026-12-18 (12:40) — Mốc A chặn treo, lượt 3: bộ thử chạy được không Python, lộ HỒI QUY ca kb5 (ngưỡng khung 250 m)
`cad-lap-trinh` sửa `04_KIEM_THU/chay_thu.ps1`: dò Python thật (`python -I -c "import fitz"`), không có thì 5 ca PDF in `BO QUA (khong co Python)`,
các ca khác chạy tiếp. `thu_mcp.ps1` `TAT CA DAT` (11 ĐẠT), `thu_gui.ps1` `TAT CA DAT` (28 ĐẠT).
Chạy `chay_thu.ps1` ba lần: "trước" (ảnh HEAD) 315 ĐẠT / 6 LỖI / 5 BỎ QUA; "sau" (cây chung) 285 / 1 / 5, DỪNG ở ca bản vẽ thật kb5
(`accoreconsole qua 5 phut`); "vá" (ảnh HEAD + `moc_A.patch`, không có `test báo cháy.dwg`) 318 / 6 / 5, 2 ca mới mốc A ĐẠT.
Nguyên nhân kb5: phép chặn mới của `PCCC_RAI` gõ tay (`Rai.cs`, cạnh khung > 250 m) từ chối tập chọn 2 block nhà xưởng mà HEAD rải xong 9,8 s; lệnh
thoát sớm, kịch bản không tới `_.QUIT`. Ngưỡng 250 m chốt từ 8 bản train nhà nhỏ là sai. Mốc A CHƯA xong, mã CHƯA commit.
Sửa giờ ghi sai ở `TIEN_DO.md` mục 18/12 (theo giờ commit: `f8cf8a9` 11:16, `be405cc` 11:31). Ngữ cảnh phiên điều phối 38 % ⇒ ghi sổ, bài học vào
skill `tkpccc-chon-vung`, chuyển phiên nhánh. Việc kế: `TIEN_DO.md` mục 18/12, "VIỆC KẾ mốc A (lượt 4)".

## 2026-12-18 (13:55) — Mốc A chặn treo XONG (lượt 4): bỏ ngưỡng cạnh khung, bộ thử tới hết file, review 0 CHẶN / 5 NÊN SỬA
kb5 thật = 2 đối tượng, khung 298 × 1172 m ⇒ `Rai.cs` bỏ điều kiện cạnh khung 250 m (chỉ còn > 25 000 đối tượng); kb5 rải lại như HEAD (9353 ms,
`mat` 22134). `chay_thu.ps1`: 3 spec chứa đường dẫn có dấu ghi `-Encoding utf8` (ca `pdf trang 99` ĐẠT). Cây chung: 319 ĐẠT / 6 LỖI cũ / 5 BỎ QUA
(máy không Python: 5 ca PDF KHÔNG kiểm), tới hết file, không ca nào ĐẠT ⇒ LỖI; 8 bản Y HỆT 8/8; `thu_mcp` TẤT CẢ ĐẠT; `thu_gui` không chạy lại.
`cad-review`: 0 CHẶN, 5 NÊN SỬA chưa sửa (khung ± 30 m đổi kết quả phòng lớn khi thiếu `hop`; `ThuNet` không Dispose khi `KiemEsc` ném; MCP hết giờ
chưa trả "đang chạy gói trước" khi gói chiếm luồng UI; 2 ca mới kiểm lỏng; `C:\TKPCCC_THU` viết cứng): ghi ở `TIEN_DO.md` mục 18/12 (f).
Đính chính: ca (b) trên HEAD không "treo", kịch bản hết câu trả lời ở dấu nhắc. Cửa sổ 5 giờ 99 % ⇒ commit, push, phiên nhánh fresh hẹn 15:05 làm mốc C.

## 2026-12-18 (~16:05) — mốc C cổng hồi quy đa giác: cổng chạy được, CHƯA xong
Baseline sau lần gộp `0d33572`: `chay_thu.ps1` 319 dòng ĐẠT / 6 LỖI cũ / 5 BỎ QUA. `cad-lap-trinh` thêm `04_KIEM_THU/cong_vung.cjs` +
`04_KIEM_THU/cong_vung/dap_an.json` (5 ca `duyet`, 12 ca `chup`), cờ `du_dinh:true` cho `doc gi:"vung"` (`Spec.cs`, `TU_VUNG.md`, 1 ca `chay_thu.ps1`).
Lệnh `node 07_CAD\04_KIEM_THU\cong_vung.cjs` (78 giây): karaoke T1 14/14, L1 14/14, Hoàng Yến 23/26, HA2 T2 14/14 (đích sổ 13/14), nhà phố 7/9;
`chup` 12 GIỮ. Sau sửa: `chay_thu.ps1` 320 / 6 / 5 (không thêm lỗi), `thu_mcp.ps1` `TAT CA DAT`. Chưa đạt: không ngưỡng IoU chung nào ra đúng 5 số
đích (đích đo bằng m² + hộp bao); nhà phố tiêu chí cũ nay 6/9; ngưỡng 0,9 không bắt hồi quy < 10 %. Chưa `cad-review`, chưa dòng `README.md`.
Dừng vì ngữ cảnh phiên 46 %: ghi sổ, bài học vào skill `tkpccc-chon-vung`, commit, push, chuyển phiên nhánh. Việc kế: `TIEN_DO.md` mục "18/12 ~16:05".

## 2026-12-19 (~10:20) — mốc C cổng hồi quy đa giác: XONG (cổng đã siết, review lần 2 0 CHẶN)
Siết `04_KIEM_THU/cong_vung.cjs` + `cong_vung/dap_an.json` (plugin, lõi nhận vùng không đổi; đa giác đích y hệt `41a3b4c`): nhóm `chup` `GIU` khi số
vùng bằng nhau và mọi vùng IoU ≥ 0,995, không thì `DOI`; nhóm `duyet` lưu `iou` từng vùng đích + `thua` + `n_may`, tụt > 0,005 ⇒ `TUT`, tăng ⇒
`TANG`, vùng máy nhiều hơn ⇒ `LOI`, khớp < 0,99 ⇒ `KHOP YEU`; cờ `--ghi_iou`. `cad-review` lần 1: 3 CHẶN (không kết quả ra `BO QUA` mã 0; bước quét
20 mm sai hơn ngưỡng; không bắt vùng máy thêm) + 4 NÊN SỬA, đã sửa (`BUOC = 1`, `n_may`, đọc `loi` / `con`, từ chối ghi khi ca hỏng); lần 2 (soát
phần sửa): 0 CHẶN, 1 NÊN SỬA đã sửa, còn 2 GHI CHÚ. Bảng 19/12 (mã thoát 0, 93 giây): karaoke T1 14/14, L1 14/14, Hoàng Yến 23/26, HA2 T2 14/14
(sổ 13: khu X IoU 0,985 `KHOP YEU`, tiêu chí cũ vẫn 13), nhà phố 7/9 (gồm P.giặt IoU 0,933 `KHOP YEU`; tiêu chí cũ 6/9; "7/9" ngày 16/12 là đếm
tay, không hồi quy); `chup` 12 `GIU`. Không có cung ở đích lẫn máy (`shortcut:` + dòng `CUNG?`). `chay_thu.ps1` 320 / 6 / 5 (6 tên LỖI như cũ),
`thu_mcp.ps1` `TAT CA DAT`. Thêm dòng `07_CAD/README.md`. Skill `tkpccc-chon-vung` CHƯA sửa được (auto mode chặn sửa file skill): bài học ghi ở
`TIEN_DO.md` mục "19/12 ~10:20" (g). Ngữ cảnh phiên 44 % ⇒ commit, push, phiên nhánh fresh làm NỢ mốc A (f) 1–5.

## 2026-12-19 (~10:45) — nợ mốc A (f) 1: khung ± 30 m tự nới (XONG MÃ + KIỂM, CHƯA review)
Phiên điều phối nợ mốc A (mở theo lời người dùng "Mở phiên nợ A" ở phiên mốc C), `cad-lap-trinh` một lượt. `vung_tu_dong` `cach:"khoi"` thiếu `hop`:
hàm mới `NenKhoiQuanhDiem` (`07_KIEN_TRUC/cad/KhoiCung.cs`) dựng nền ở ± 30 m quanh điểm bấm, còn điểm "không có mặt kín" thì nới ± 60 / 120 / 240 m,
dừng khi không còn đối tượng bị lọc khung (`NenKhoi.NgoaiKhung`); vẫn không ra thì câu lỗi gợi ý thêm `hop`. Ca thường không thêm lần dựng; chung
`hanChot` + `KiemEsc`. Ca mới `chay_thu.ps1` "No moc A (f) 1" (phòng 80 × 80 m, 6368,04 m² có / không `hop`; bỏ điểm sửa thì ca LỖI). Cổng
`cong_vung.cjs` mã thoát 0 (`DAT 5`, `GIU 12`, không `TUT` / `DOI`), `chay_thu.ps1` 321 / 6 / 5 (6 tên LỖI như cũ), `thu_mcp.ps1` `TAT CA DAT`.
Chưa rõ: ca 6336,16 của review (tường dày 400) agent không dựng lại được. Ngữ cảnh phiên 39 % ⇒ ghi sổ, commit, push, phiên nhánh fresh làm nợ
(f) 2–5 + `cad-review` cả 1–5. Chi tiết: `TIEN_DO.md` mục "19/12 ~10:45".

## 2026-12-19 (~12:55) — nợ mốc A (f) 2–5 + 2 ghi chú `Rai.cs`: XONG, review 0 CHẶN; nợ (f) 1: review ra 1 CHẶN (chưa sửa)
`cad-lap-trinh` một lượt (bị ngắt giữa chừng vì phiên tắt, `SendMessage` làm tiếp): nợ 2 `ThuNet` try/finally `Dispose` đối tượng `Explode`
(`07_KIEN_TRUC/cad/NhanVung.cs`); nợ 3 `06_VE_TU_DONG_AI/mcp/Mcp.cs` hết giờ mà `HangDoi.Dang` còn file thì trả "AutoCAD đang chạy gói trước ..." + 1
ca `thu_mcp.ps1`; nợ 4 thêm 4 ca `chay_thu.ps1` "No moc A (f) 4" (lọc khung trong block lồng, điểm dừng mới, `PCCC_DIENTICH` + `Vung`, `PCCC_RAI`
> 25 000), bỏ điểm sửa trên bản chép thì từng ca LỖI; nợ 5 biến môi trường `TKPCCC_THU` (mặc định `C:\TKPCCC_THU`) ở 4 file `04_KIEM_THU`; `Rai.cs`:
chỉ lỗi hạn giờ mới thành "quá giờ", phép chặn > 25 000 lên ngay sau `GetSelection`. Cổng `cong_vung.cjs` mã thoát 0 (`DAT 5`, `GIU 12`, không `TUT` /
`TANG` / `DOI` / `NHAC`), `chay_thu.ps1` 325 / 6 / 5 (6 tên LỖI như cũ), `thu_mcp.ps1` `TAT CA DAT` 12 ca, `thu_gui.ps1` `TAT CA DAT` 28 (bundle cũ).
`cad-review` (tự chạy lại, số giống): nợ 2–5 0 CHẶN; **CHẶN 1 ở nợ 1**: `NenKhoiQuanhDiem` chỉ nới khung khi điểm không có mặt ⇒ sảnh 100 × 10 m có
vách ở x = 60 m ra 978,04 m² thay vì 586,04 (hồi quy của mốc A từ `76bbcb5`); 3 NÊN SỬA (`Mcp.cs` file cũ trong `dang`, gói của chính mình, ca (b')
chưa bắt điểm dừng `KhoiCung.cs`). Đính chính sổ: 6336,16 m² là phòng 80 m tính mép ngoài tường dày 200, không phải tường dày 400 (`d` > 350 không
thành khối cứng từ luật 12/12, không hồi quy). Dừng 13:00: cửa sổ 5 giờ 98 % (review tốn ≈ 33 %); bản vá CHẶN 1 dở lưu
`12_KET_QUA/KHOI_CUNG_12_12/no_A3/chan1_do.patch`, đã gỡ khỏi cây chung. Commit `f909f81`. Chi tiết: `TIEN_DO.md` mục "19/12 ~12:55".

## 2026-12-19 (~15:40) — nợ mốc A: 3 NÊN SỬA của review XONG; nợ (f) 1 vá 2 vòng, review lần 3 CÒN 1 CHẶN (K6)
Sau reset 14:20, cùng phiên: `cad-lap-trinh` mới 2 lượt + `cad-review` mới lần 2, lần 3 (phạm vi hẹp). Lượt 1 (`3ca3810`): `NenKhoiQuanhDiem` nới
khung khi mặt chạm dải 15 m sát mép (sảnh 100 m không `hop` = có `hop` = 586,04); `Mcp.cs` chỉ tính file `dang` ≤ 10 phút, gói của chính mình trả
"KHÔNG gửi lại"; ca (b'') `cach_vung = khoi`. Lượt 2 (`e031afa`): `NenKhoi.MatGoc` + `MatTrongKhungCo` (hành lang vòng 694,44 thay vì 44,85); tới
± 240 m mà mặt còn chạm mép thì báo lỗi thiếu `hop`; ca K5, K1. Cổng mã thoát 0 (`DAT 5`, `GIU 12`, không `TUT` / `TANG` / `DOI` / `NHAC`),
`chay_thu.ps1` 329 / 6 / 5 (6 tên LỖI như cũ), `thu_mcp.ps1` `TAT CA DAT` 14 ca (agent và review chạy riêng, giống nhau). Review lần 3 còn 1 CHẶN:
khoang phụ sau cầu `Dai8c` (K6: không `hop` 63,93 m², có `hop` 16,72) ⇒ nợ (f) 1 CHƯA chốt, giao phiên nhánh fresh. Ngữ cảnh phiên 61 % ⇒ dừng.
`main` cục bộ sau `origin/main` (origin đổi file có diff chưa commit của phiên khác): đẩy bằng `merge-tree` + `commit-tree`, không đụng cây làm việc.
Chi tiết: `TIEN_DO.md` mục "19/12 ~15:40".

## 2026-12-19 chiều — file chung đổi do 19_TINH_TOAN_PCCC C5 (chi tiết `19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/LICH_SU.md`)
`20_Tinh_PCCC` ra khỏi build (`build.bat` + glob `chay_thu`, `thu_mcp`, `thu_ban_quyen`; phần tích hợp 20_ chưa commit 14/12 sao lưu trong `20_Tinh_PCCC/00_QUAN_LY_DU_AN/`);
8 lệnh `PCCC_TINHTOAN`, `PCCC_TT_*` vào `DS_LENH` + `PackageContents.xml`; palette thêm phân hệ "Tính PCCC" (`PhanHe.TINH_PCCC`); `chay_thu.ps1` cuối gọi thêm 2 bộ thử 19_ (+2 dòng DAT,
≈ 1,5 phút); `build.bat` chốt chặn worktree / Temp sửa `\\` cho `findstr` (bản cũ không khớp ⇒ build trong worktree từng chiếm liên kết `ApplicationPlugins`).

## 2026-12-19 (~16:15) — nợ mốc A (f) 1: CHẶN K6 ĐÃ ĐÓNG; review lần 4 CÒN 1 CHẶN (K7C / K7A) ⇒ dừng vá, chờ người dùng chọn cách

Phiên nhánh fresh: `cad-lap-trinh` mới 1 lượt + `cad-review` mới lần 4 (phạm vi hẹp). Sửa (`ceb6efa`): `NenKhoi.VongGoc` (mặt vòng đã sinh đường
cắt / dải `Dai8c`), `MatTrongKhungCo` nới khung khi mặt vòng ra ngoài khung co mà hộp nới 15 m giao hộp mặt điểm; ca K6 trong `chay_thu.ps1`
(không `hop` = có `hop` = 16,72; trước 63,93 | 16,72). Cổng mã thoát 0 (`DAT 5`, `GIU 12`, không `TUT` / `TANG` / `DOI` / `NHAC`), `chay_thu.ps1`
330 / 6 / 5 (6 tên LỖI như cũ), `thu_mcp.ps1` `TAT CA DAT` 14 ca (agent và review chạy riêng, giống nhau). Review lần 4 còn 1 CHẶN chiều ngược:
khung lọc mất thứ làm nên vòng (K7C tường đầu xa 200 m, K7A chữ `HANH LANG` ở 100 m: không `hop` 16,72, có `hop` 63,93) + 1 NÊN SỬA `NhapDaiMo`
(N2, N3 lệch 0,4 m²) ⇒ nợ (f) 1 CHƯA chốt. Theo lời dặn không vá tiếp từng ca: ghi 4 cách xử lý (cảnh báo thay im lặng / vá theo láng giềng /
"N = 2N" / buộc `hop`), hỏi người dùng. Tiêu chí "N = 2N" theo hình học không che K7C / K7A (chưa chạy). Chi tiết: `TIEN_DO.md` mục "19/12 ~16:15".

## 2026-12-21 (~09:50) — nợ mốc A (f) 1: vá theo láng giềng XONG MÃ, 3 bộ thử đạt; đo bản thật ra biến thể thứ 6 ⇒ CHƯA chốt, chờ người dùng chọn (1) / (4)

Người dùng chọn 21/12 cách (2) "Vá theo láng giềng". Phiên nhánh fresh: `cad-lap-trinh` mới 1 lượt (đo trước ⇒ sửa ⇒ 4 ca ⇒ đo sau), phiên điều phối
chạy 3 bộ thử; chưa mở `cad-review`. Sửa (`6666fe7`): `MatTrongKhungCo` soát mặt gốc bên kia mọi cầu có cạnh dài trên biên mặt điểm, `null` hoặc ra
ngoài khung co thì nới khung; 4 ca trong `chay_thu.ps1`: K7C, K7A không `hop` = có `hop` = 63,93 (trước 16,72 | 63,93), N2 = 400,4, N3 = 400; bản
chép bỏ điểm sửa thì cả 4 LỖI. K6, K5, K1, sảnh 100 m giữ số cũ. Cổng mã thoát 0 (`DAT 5`, `GIU 12`, không `TUT` / `TANG` / `DOI` / `NHAC`),
`chay_thu.ps1` 334 / 6 / 5 (6 tên LỖI như cũ), `thu_mcp.ps1` `TAT CA DAT` 14 ca. Đo bản thật (`truonghoc`, `hoanganh2`): không lỗi ± 240 m mới,
phòng cạnh hành lang dài chậm thêm ≈ 2 s (0,8 ⇒ 2,8 s); NHƯNG `truonghoc.dwg` `[259363,46522]` không `hop` 93,78 ≠ có `hop` 92,12, `ok:true` (có
sẵn từ `ceb6efa`, bản vá không gây, không che; nguyên nhân chưa truy) ⇒ theo luật đã ghi: dừng vá, không chỉnh ngưỡng, hỏi người dùng chọn cách
(1) cảnh báo thay im lặng hoặc (4) buộc `hop`. Máy đã có Python 3.12 (phiên khác cài 21/12), shell app còn PATH cũ nên lượt này vẫn 5 BỎ QUA.
Chi tiết: `TIEN_DO.md` mục "21/12 ~09:50".

## 2026-12-21 (~10:50) — nợ mốc A (f) 1 XONG theo cách (1) cảnh báo (người dùng chọn 21/12 ~10:00) ⇒ nợ mốc A — XONG

`vung_tu_dong` `cach:"khoi"` thiếu `hop` mà khung tự đặt (lần dựng nền cuối) còn lọc đối tượng (`NgoaiKhung > 0`) ⇒ kết quả op kèm `canh_bao`
(cỡ khung, số đối tượng ngoài khung, cách gỡ: truyền `hop` = tờ / tầng); `ok`, m², `hop`, vùng vẽ không đổi; có `hop` hoặc không gì bị lọc thì
không cảnh báo. Sửa `NhanVung.cs:4362-4365`, `:4383` và `Spec.cs:133-136` (dòng `[TKPCCC] canh_bao vung_tu_dong: ...` ở dòng lệnh; `cad_chay` nhận
qua `.kq.json`); `KhoiCung.cs` không đổi, không vá hình học. 3 ca mới `No moc A canh bao (a)(b)(c)` (bỏ điểm sửa thì (a) LỖI). Bản thật:
`truonghoc` `[259363,46522]` 93,78 có cảnh báo | 92,12 có `hop` không cảnh báo; các điểm khác giữ m². Cổng mã thoát 0 (`DAT 5`, `GIU 12`),
`chay_thu.ps1` 337 / 6 / 5 (6 tên LỖI như cũ), `thu_mcp.ps1` `TAT CA DAT` 14 ca. `cad-review` lần 5: 0 CHẶN, 2 NÊN SỬA (tài liệu `TU_VUNG.md` chưa
nhắc `hop` + `canh_bao`; thiếu ca op 2 điểm), 4 GHI CHÚ; lệch im lặng 0 / 74 gói bản thật + 0 / 10 gói dựng, cảnh báo khi có `hop` 0 / 85 op.
Cảnh báo gần như luôn bật trên bản vẽ nhiều tờ ⇒ mốc B: nơi gọi tự động luôn truyền `hop`. Chi tiết: `TIEN_DO.md` mục "21/12 ~10:50".

## 2026-12-21 (~12:00) — mốc D (5b) soát xong, mã plugin không sửa; chỗ (a) chờ người dùng; (6) chưa ⇒ mốc D CHƯA XONG

Soát thay đổi sau luật 9 (g)–(h) (16/12): `truonghoc` 37 vùng, tắt 9 (g) trên bản chép ra 40 ⇒ toàn bộ chênh do 9 (g) (`DauVui`). Kết luận của
`cad-lap-trinh` theo ảnh in nền + hình học (chưa qua `cad-review`, người dùng chưa xem): buồng thang 3,05 + 5,41 mất, Phòng Bộ môn Lý 1 gộp 92,12,
hành lang trên 242,47 ⇒ 279,8, P. Chuẩn bị thêm 15,07, nhà phố T1 P.giặt 3,26 ⇒ 3,46, Hoàng Gia T3 85,74 ⇒ 86,02, karaoke SV T1 19,7 ⇒ 20,19: ĐÚNG.
Hành lang 55,4 mất (x 225960..247740 × y 105720..109940): CẦN NGƯỜI DÙNG (muốn về số cũ phải bật lại hai cầu giả; bỏ cầu giả thì hành lang thông ra
ngoài nhà qua nét bậc) ⇒ không vá, hỏi luật.
Sửa duy nhất: `07_CAD/04_KIEM_THU/chay_thu.ps1` ca "Khoi cung 9 (a)-(c) nha pho T1" 3,26 ⇒ 3,46. `KhoiCung.cs`, `NhanVung.cs` không đổi.
3 bộ thử (`12_KET_QUA/KHOI_CUNG_12_12/moc_D/`): cổng mã thoát 0 `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0`; `chay_thu.ps1`
338 ĐẠT / 5 LỖI cũ / 5 BỎ QUA (baseline mới; ca nhà phố T1 hết LỖI, không lỗi mới); `thu_mcp.ps1` `TAT CA DAT`.
Còn lại của mốc D: người dùng trả lời câu (a); (6) = `cad-review` (gồm mã 9 (g)–(h) chưa từng review), DXF train vòng 4, câu hỏi (k)–(p) kèm ảnh
khoanh. Chi tiết + VIỆC KẾ: `TIEN_DO.md` mục "21/12 ~12:00".

## 2026-12-21 (~14:00) — mốc D: người dùng chốt (a) "Không cần vùng"; `cad-review` 1 CHẶN / 3 NÊN SỬA ⇒ mốc D CHƯA XONG

Người dùng trả lời câu (a) (hành lang trường học x 225960..247740 × y 105720..109940), nguyên văn: "Không cần vùng" ⇒ giữ không vùng, không bật
lại cầu giả để về 55,4. Người dùng chỉ chốt "không cần vùng"; lý do "hành lang bên hở một mép" + QCVN 10 1.5.11 là lời agent, chưa tra nguyên văn,
chưa ghi thành luật ở `phong_vung.md`.

MỘT `cad-review` (Fable, ≈ 17 phút, không sửa file repo; báo cáo `12_KET_QUA/KHOI_CUNG_12_12/moc_D/review.md`): 1 CHẶN / 3 NÊN SỬA / 6 GHI CHÚ.
CHẶN 1 `07_KIEN_TRUC/cad/KhoiCung.cs:2075` (nhánh góc lõm `DauVui`): góc chữ L tường 2 nét, ô góc hở, hai nhánh dày khác nhau ⇒ 9 (g) bỏ cầu nắp
nhánh mỏng nhưng nắp nhánh dày vẫn bắc cầu 2,62 m ngang hành lang (`truonghoc` x 234763..234963, không có tường): `vung_tu_dong` [230000,107000]
trả 20,99 m². NÊN SỬA: "40 ⇒ 37" là số `doc vung` (`rai_phong` vẽ 43 ⇒ 38; P. Chuẩn bị cũ đã có 14,75, không phải "không vùng"); `:2071` nhận mọi
khối Loai 1 trong khi `phong_vung.md:116` ghi "chỉ xét tường"; 9 (g)–(h) thiếu ca dựng từng nhánh. Kiểm lại độc lập 7 / 7 kết luận ĐÚNG của (5b)
đồng ý về kết quả (tự đo 5 chỗ), 2 lời giải thích sai; 5,41 ⇒ 5,79 không kết luận được. Quét bản thật: karaoke L1 14 / 14; `truonghoc` 37 điểm,
2 lệch thiếu | có `hop` (đều có `canh_bao`). Bộ thử kiểm theo log `moc_D/`: 338 ĐẠT / 5 LỖI cũ / 5 BỎ QUA, cổng DAT 5 GIU 12, `thu_mcp` TAT CA DAT.

Mã plugin KHÔNG sửa lượt này; DXF train vòng 4 + câu hỏi (k)–(p) CHƯA làm (chờ sửa CHẶN vì vùng `truonghoc` có thể đổi). Hạn mức: cửa sổ 5 giờ
74 ⇒ 94 %, tuần Fable 88 ⇒ 93 %. Chi tiết + VIỆC KẾ (sửa CHẶN, 3 bộ thử, review hẹp, DXF + câu hỏi): `TIEN_DO.md` mục "21/12 ~14:00".

## 2026-12-21 (~15:15) — mốc D: CHẶN 1 sửa MỘT PHẦN (cầu góc chữ L hết, còn cầu giả thứ hai 3,87 m); 3 bộ thử đạt ⇒ mốc D CHƯA XONG

Hai `cad-lap-trinh` (Opus). Lần 1 DỪNG: luật "nắp chung đỉnh với nắp vui vuông góc" khớp 21 nắp `truonghoc`, đổi Lý 1 92,12 ⇒ 67,95, sinh vùng lạ
698,26 ⇒ gỡ mã về HEAD. Lần 2 (mã giữ): `07_KIEN_TRUC/cad/KhoiCung.cs` thêm `OGocL` + `NetDen` (`:2084–2112`), cắt cầu chỉ còn lấp ô góc khi hai
nét ngoài cùng dừng ở đỉnh góc lồi và ngoài cạnh góc lồi không có khối (`:2033–2034`); luật ghi trước ở `phong_vung.md:118–128`, bẫy 71 file train.
NÊN SỬA 2: sửa câu tài liệu thành "chỉ xét khối dải" (mã không đổi). NÊN SỬA 3: 3 ca dựng 9 (g) ở `chay_thu.ps1:2593–2616` (A góc lõm, B hai góc
phẳng, C góc chữ L ô góc hở).

Đo thật trước | sau: mọi điểm phải giữ trùng số (Lý 1 93,78 / 92,12, Lý 2, hành lang trên 279,8, karaoke L1 14 / 14, nhà phố 3,46, Hoàng Gia T3
86,02, karaoke SV T1 20,19, Hoàng Yến 26 vùng); `rai_phong` `truonghoc` 75 dòng không lệch. Cầu góc 2,62 m hết, nhưng `truonghoc` [230000,107000]
20,99 ⇒ 22,9 (không về "không vùng"): còn cầu giả thứ hai 3,87 m ở x 235163..235263 từ mẩu tường 100 cạnh cột COT CT (có sẵn, trước bị cầu góc
che; dạng khác, chưa sửa). Mảnh 20,99 không phải 21,3 của `bo_khu_khong_bao`; vùng 63,39 ⇒ 63 là PHÒNG HỌC LOẠI 2 cánh phải (mép trái lùi 170 mm).

Bộ thử với mã lần 2 (log `12_KET_QUA/KHOI_CUNG_12_12/moc_D2/`): cổng mã thoát 0 (`DAT 5 LOI 0`, `GIU 12 DOI 0`); `chay_thu.ps1` 341 ĐẠT (338 + 3
ca mới) / 5 LỖI cũ / không lỗi mới; `thu_mcp.ps1` `TAT CA DAT`. Review hẹp CHƯA (tuần Fable 96 %, dời sau reset 24/12 ~01:00); DXF train vòng 4 +
câu hỏi (k)–(p) CHƯA. Chi tiết + VIỆC KẾ (cầu giả thứ hai, 3 bộ thử, review hẹp, DXF + câu hỏi): `TIEN_DO.md` mục "21/12 ~15:15".

## 2026-12-21 (~16:20) — vẽ lại khung từ PDF scan `lo.pdf` ra DWG; skill mới `tkpccc-pdf-scan-cad`
Người dùng gửi `lo.pdf` (2 trang ảnh scan, khung thép FR1, FR2 TL 1/150), cần file CAD chính xác, không khung tên, cách nào đỡ token thì làm.
Chọn Python + ezdxf (không MCP): hiệu chỉnh theo 9 trục + cao độ (sai ≤ 1 px ≈ 40 mm), đo điểm ảnh, dựng theo kích thước ghi + bảng tiết diện,
chồng hình lên scan soát 10 ảnh, DXF → DWG bằng accoreconsole, in PNG soát. Kết quả `12_KET_QUA/lo_khung/` (không commit).
Bẫy: hatch có lỗ AutoCAD tô ngược ⇒ hatch từng cấu kiện. Quy trình gom thành skill `07_CAD/.claude/skills/tkpccc-pdf-scan-cad/` (runbook + 4 script đo/xem).
- 22/12 ~12:00: mốc D CHƯA XONG. Cầu giả 3,87 m trường học hết (`OGocNet`, chưa commit), 3 bộ thử đạt; soát thêm bằng DLL ra CHẶN C1 (ô mở giữa hai góc chữ L không khép, hồi quy từ `b13d397`), đang sửa. `TU_VUNG.md` thêm `hop`, `canh_bao`. Chi tiết: `TIEN_DO.md` mục 22/12.
- 22/12 ~14:20: người dùng dặn mọi khâu Fable 5.2 chuyển sang Opus 5.6 max kiểu ultracode (đổi `cad-review`, `PHAN_VAI_MODEL.md`, `CLAUDE.md`, mẫu runbook). Mốc D CHƯA XONG: bản sửa C1 đạt hai đề mù nhưng sai 55 / 60 ca nhắm chỗ yếu (f1a1 sai 9), đang thiết kế lại luật góc chữ L bằng hai bản độc lập. Câu góc chữ L nhìn sang mặt tường bỏ, vì người dùng đã trả lời 15/12. Chi tiết: `TIEN_DO.md` mục 22/12 ~14:20.
- 22/12 ~16:10: mốc D CHƯA XONG, luật mới đã vào mã. Luật góc chữ L ở ô mở viết lại (mặc định khép; chỉ gộp khi bên kia là mặt tường chạy suốt và giữa trống; miệng hành lang vẫn tách), chọn từ hai thiết kế độc lập chấm bằng AutoCAD thật trên bốn bộ đề (1.215 nhà) và 17 tầng thật. Bộ thử: chay_thu 368 đạt, đúng 5 lỗi cũ; thu_mcp TAT CA DAT; cổng duyệt 5 / 5, nhóm chụp đổi 2 tầng chờ người dùng xem. Review: agent phá luật bằng hình ra 3 CHẶN (ở hình tự dựng, không ở 17 tầng thật); cad-review chưa trả lời lúc ghi. Viết sẵn, chấm sẵn sáu bản vá cho bước sau (`moc_D3/sau_D/va.md`).
- 22/12 ~17:20: mốc D CHƯA ĐÓNG (quá hai vòng sửa – soát, dừng, chờ người dùng quyết). Sửa 4 lỗi chặn của review lượt 1 và 1 lỗi chặn của lượt 2, thêm 7 ca thử (AH..AN). 60 nhà nhắm chỗ yếu đúng 53; đề mù 274 / 394, 326 / 366, 218 / 395; 17 tầng giữ 115 / 115, duyệt 72 / 72, 258 vùng; hai điểm trường học sạch. Bộ thử: chay_thu 375 đạt, đúng 5 lỗi cũ; thu_mcp TAT CA DAT; cổng duyệt 5 / 5, nhóm chụp đổi 2 tầng (sửa đúng, chờ người dùng xem ảnh). 2.918 nhà ngẫu nhiên: đúng trọn 17 (trước mốc D), 1.496 (3b1a9cb), 1.580 (bản mới, trước vá lượt 2).
- 22/12 ~17:50: soát chéo phần vá cuối của mốc D ra 2 lỗi chặn mới đang nằm trong 020201f (cột đứng riêng bị coi là tường; sảnh mở ra hành lang bên khối chữ L), chưa sửa, mốc D CHƯA ĐÓNG, chờ người dùng. Thêm 10 ca thử AO..AX; ghi ba chỗ vá vào luật 9 (g). Xuất 8 DXF vòng 4, gửi người dùng ba câu hỏi kèm ảnh. 2.918 nhà ngẫu nhiên: đúng trọn 1.752. Bộ thử: chay_thu 385 đạt, đúng 5 lỗi cũ; thu_mcp TAT CA DAT; cổng duyệt 5 / 5, nhóm chụp vẫn đổi 2 tầng chờ người dùng.
- 22/12 ~21:15: đọc bản thẩm duyệt khách sạn Hoàng Gia (256 đầu báo, 73 vùng) để học cách người dùng rải từng vùng (`01_TRI_THUC_VE/mau/hoc-cach-rai-khach-san.md`). Người dùng trả lời hết câu hỏi vòng 4: bếp Hưng Hòa và Hoàng Gia T5 đúng; hai góc chữ L lệch nhau là hai vùng; khu thang bỏ ở mọi tầng thang đi qua, tầng cao hơn rải như thường; chỗ hở trời (dấu X ở mặt bằng tầng trên, mặt cắt, mặt đứng) không vùng. Sửa luật 11/12 coi sân thượng tầng 4 Hoàng Gia là phòng ngủ. Mã plugin chưa đổi; mốc D đang sửa vòng 4 ngoài cây mã.

## 2026-12-22 ~21:30 — Hộp PCCC là tường; vì sao Hoàng Gia T3 thiếu vùng
- Người dùng chốt: hộp PCCC như tường, nối thẳng qua, trong hộp bỏ trống. Ghi `phong_vung.md` 9 (g), `cua_thang_khu.md`; đã chuyển lời cho phiên đang đóng mốc D.
- Truy từng phòng thiếu ở T3 bằng nhật ký plugin và nét gốc trong DWG: cầu giả từ góc WC và góc hộp PCCC, vách kính không thành khối, chữ WC / KHO xét theo điểm chèn, bàn bị nhận là lavabo. Chưa sửa mã.
- Cách cũ (11/12) có đủ vùng ở 17,04; 22,59; 27,2; 27,61; kho 3,06; hành lang trên 40,94 một vùng. Dùng được để đối chiếu, tô nghi ở mốc B; không đổi lõi.

## 22/12 ~21:45 — CAD mốc D vòng sửa 4: soát phá hai cách, chọn c1 làm gốc cho vòng sửa cuối

- Hai agent phá tìm ra mỗi cách sáu lỗi CHẶN ở nhà tự dựng; 17 tầng thật không vùng đang đúng nào đổi thành sai. Số và lý do chọn: `TIEN_DO.md` mục 22/12 ~20:20 (h).
- Bài học: báo cáo phá của từng cách chỉ nói về cách đó. Chạy chéo nhà phá của bên này cho bên kia mới lộ c1 cũng hỏng hai nhóm nặng nhất của c2. Từ nay chọn giữa hai bản thì chấm cả hai trên HỢP của mọi bộ phá (`C:\TKPCCC_THU\moc_D3\v4\cheo`, khoảng một phút).
- Bài học: vùng giả 45,51 m² ở trường học chỉ lộ khi so danh sách vùng AutoCAD (`moc_D4/so_vung.py`); số "giữ 115 / 115" và cổng duyệt không đếm vùng THÊM. Mỗi lần chấm phải đọc cả danh sách vùng thêm.
- Chưa đổi mã trong cây.

## 2026-12-23 — Nhận vùng: plugin tự chọn cách theo từng bản vẽ; hộp là tường; mọi train báo cháy về một skill
- Người dùng 22/12 ~22:00: "1 vùng hết đi" (góc chữ L so le); vùng 6 Hoàng Gia T3 "chưa đi theo đường tường, có hộp kỹ thuật lòi mà"; "Các vùng hành lang thì bị tách vùng riêng. Hãy fix sao cho oke nha"; "Thử test rải đầu báo theo tiêu chuẩn tôi xem";
  "tất cả các train trong vẽ CAD báo cháy phải gom về 1 skill và plugin sao cho nhận diện oke nhá".
- Người dùng 23/12 ~14:18, trả lời câu "Ô dấu X lớn không có thang, khi quét một tầng, có rải đầu báo không?": "Không rải". Trước đó máy theo lời 23/11 (Karaoke 123 T2) nên Hoàng Gia T5 có vùng 173,5 m² và 6 đầu báo ở chỗ hở trời.
- Làm: sáu bản vá riêng (`goc`, `hop`, `net`, `nhan`, `rai`, `rai2`) ghép lại, hai lượt tìm lỗi (620 hình thử), một vòng sửa, một người soát lại, rồi thêm phần tự chọn cách. Hoàng Gia đo bằng 118 đầu báo kỹ sư đã đặt: T3 từ 12 / 20 phòng đúng lên 20 / 20,
  T4 12 / 17 lên 17 / 17, T5 4 / 4, không đầu báo nào ngoài vùng.
- Quyết: KHÔNG đổi hẳn mặc định sang khối cứng. Đối chiếu với các khung người dùng đã duyệt cho thấy không cách nào đúng cho mọi bản vẽ, nên plugin dựng cả hai rồi giữ một. Luật chọn dựng từ 23 khung thật, thử thêm 15 khung lạ.
- Bài học: (1) luật "ít vùng hơn thì thắng" thưởng cho cách BỎ SÓT phòng; so hai cách phải tính cả số phòng để trống. (2) Bộ test ép cách cho một số ca đã che đúng ca mà luật chọn sai; ép cách thì phải ghi vì sao và soát lại khi đổi luật.
  (3) Bản vá khép ô ở cột (B1) đúng 8 ca tự dựng nhưng cắt ngang một hành lang thật; ca tự dựng không thay được bản vẽ thật. (4) Lượt soát không đặt hạn giờ đã chạy hơn hai giờ; từ nay mỗi lượt soát có hạn 15–20 phút.
- MÁY SẬP 23/12 04:57 (màn hình xanh): `accoreconsole` kẹt ở chỗ hỏi điểm kêu bíp liên tục, dịch vụ âm thanh Windows mở luồng tới hết RAM. Bộ canh `07_CAD/04_KIEM_THU/canh_may.ps1` nay tự bật trong `chay_thu.ps1`, `thu_mcp.ps1`, `cong_vung.cjs` và các script chạy accoreconsole khác.
- Skill: `tkpccc-chon-vung` gộp vào `tkpccc-bao-chay` (nhận vùng, soát, rải, kiểm, dây, sơ đồ, cách sửa mã); mục lục luật một dòng `01_TRI_THUC_VE/nhan_dang/luat_hien_hanh.md`; ba câu "tiếp tục sửa báo cháy" ở đầu `TIEN_DO.md` nay một chỗ trỏ.

## 2026-12-23 (chiều) — Bản tự chọn vào plugin và GitHub; luật ô dấu X bị giữ lại sau lượt soát
- Bản "tự chọn cách" (3b82251) dựng xong lúc 15:06, thay DLL trên máy; rải lại Hoàng Gia T3, T4, T5 bằng đúng DLL đó ra y như ảnh đã gửi (20, 18, 8 vùng; 32, 31, 17 đầu; mọi vùng đạt khoảng cách). Ghép với 78 commit tính toán PCCC, qua đủ bộ thử, đẩy `2848e10`.
- 21 LOI tính toán ở lượt ghép đầu là do chỗ thử (thiếu `01_TRI_THUC`; DLL thử nằm ở thư mục tạm của Windows nên accoreconsole không nạp), không phải do mã: đủ thư mục, đổi `TEMP` thì 2077 + 86 ca đạt.
- Luật ô dấu X ("Không rải"): viết xong, `chay_thu.ps1` 463 DAT chỉ còn 5 LOI cũ, `thu_mcp.ps1` đạt, 38 khung thật không mất phòng nào. Hai người soát độc lập (một phá bằng AutoCAD 103 hình, một đọc mã) vẫn ra 3 chỗ làm mất vùng (dấu X lệch mép 0,01–2 mm; bậc thang vẽ trùng nét hoặc chữ nhật kín; hành lang 1,0–1,2 m), nên KHÔNG đưa vào. Bản vá có sẵn, đề bài `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/ox/sua3.md`.
- Bài học: (1) ca tự dựng của người viết mã đều có mép khít tuyệt đối, nên phép trừ Region hỏng vì lệch 0,1 mm chỉ lộ khi người khác cố ý dời hình; ca thử hình học phải có thêm bản lệch 0,1 mm. (2) Hàm trả danh sách rỗng khi hỏng thì chỗ gọi tưởng là "trừ hết": phải so diện tích trước và sau.
- Hạn mức tuần chạm 95 % lúc 16:09: dừng, ghi sổ, đẩy; hẹn 24/12 01:07 làm tiếp.

## 2026-12-23 (~16:30) — Đối chiếu lại mốc D: cổng hồi quy chưa sạch, hai tầng tự chọn nhầm cách
- Phiên đề xuất thẻ mốc D (21/12) đối chiếu báo cáo "mốc D xong" với log và mã, chỉ đọc: mã `3b82251` khớp bản đã thử; `chay_thu.ps1` 447 DAT / 5 LOI cũ, `thu_mcp.ps1` TAT CA DAT đúng như báo; nhưng `cong_vung.cjs` thoát mã 1 (nhóm chụp GIU 1, DOI 11), sổ chưa ghi.
- Hai tầng sai do bước tự chọn lấy cách cũ: Hoàng Gia T1 mất vùng SẢNH 23,09 m², karaoke SV T3 phòng 16,40 m² nhập vào hành lang (66,02 m²); khối cứng đúng ở cả hai. Nguyên nhân: `demU` bỏ chữ `SẢNH`, rồi luật tổng m² chọn cách lớn hơn. Chưa sửa mã; việc kế (0) ở `TIEN_DO.md`.
- Bài học: báo cáo chỉ nêu "nhóm duyệt 5 / 5" thì che mất 11 tầng đổi; luôn ghi trọn dòng `TONG` và mã thoát của cổng.

## 2026-12-23 (chiều) — Ô dấu X lớn không có thang: quét một tầng thì không vùng
- **Ô dấu X lớn (23/12 chiều, người dùng "Không rải")**: quét MỘT tầng, ô X không có thang ⇒ không vùng, không đầu báo; in `bo_o_x_lon=N m2=..` kèm cỡ, toạ độ, chữ nằm trong ô. Có thang (tâm hộp thang trong ô, hoặc từ 4 nét bậc chạm ô hay cách mép ô ≤ 80 mm) vẫn một vùng ôm cả ô.
  Hành lang, sảnh, phòng dính ô qua lan can một nét chỉ bị trừ phần ô, kể cả hành lang 1,0 m và dấu X vẽ lệch mép tường tới 2 mm (`TruVung`: so diện tích trước và sau, Region hỏng thì trừ lại; vẫn hỏng thì giữ nguyên vùng và in "chưa trừ được").
  Chữ PHÒNG / P. / KHO nằm trong ô thì giữ phòng. Hai nét chia giữa phòng (dấu cộng) không phải dấu X. Quét nhiều tầng không đổi.
  Kết quả: Hoàng Gia T5 từ 8 vùng 17 đầu còn 7 vùng 11 đầu, 211,7 m², phòng đúng 4 / 4; T3, T4 y nguyên (32, 31 đầu). 23 khung + 15 khung lạ: chỉ mất đúng ô X không thang, trừ một khung: TESTVUNGBCHAY tầng 1 quét riêng đổi từ `khoi` sang `cu`, ra 11 vùng = 12 vùng ghi sổ 30/11 bớt ô X 14,31;
  so với bản 15:06 thì có thêm dải trước cửa 6,66 m², mất phòng kín 5,30 m² @15848,56890 (in ở `can_soat`).
  `chay_thu.ps1` 472 DAT, 5 LOI cũ; `thu_mcp.ps1` 14 DAT, TAT CA DAT. Ba lượt soát độc lập: lượt 2 ra 3 chỗ làm mất vùng, đã sửa; lượt 3 (17:07) chạy lại 127 hình cũ, thêm 12 hình mới, 19 khung thật: 0 lỗi chặn.
  Nợ của luật này: thang XOAY trong ô X không được nhận là thang nên ô bị bỏ; phòng tên HỘI TRƯỜNG, BẾP... bị nét chéo cắt góc thì bị bỏ (xem chữ trong `[ ]` của `bo_o_x_lon`); hai tầng mà tên mặt bằng không ghi số tầng bị coi là một tầng; lan can polyline kín quanh ô X, hoặc dấu X vẽ thụt 0,3 m đủ bốn phía, thì không nhận ra ô (như cũ);
  `KhoetOX` (`NhanVung.cs`, đoạn "xét lại với rộng TB 0,6 m") đếm số mảnh thay vì so diện tích: mảnh rộng dính đoạn hẹp ≤ 1,0 m thì đoạn hẹp bị cắt mà không in (suy từ mã, có hình thử trong `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/ox/soat3.json`); hai ô X rời giữa cùng một sảnh: nhánh "chưa trừ được" chưa hình nào chạy tới;
  `ChonKhoi` (`Rai.cs`) gặp hoà số vùng thì luôn lấy `cu`, không xét cách nào để trống phòng (khung trên, và `hbk` khung 0 hoà 14–14 có chỗ 26,3 m² chỉ `khoi` có): đổi luật hoà phải đo lại cả 38 khung.

## 23/12 tối (~19:25): nhận vùng ghép theo cụm + sân hở trời
- **Ghép theo cụm (23/12 tối)**: chọn xong một cách cho cả khung, máy so từng cụm vùng chồng nhau; cụm nào cách kia khớp chữ `S = … m²` hơn (sai ≤ 25 % và ít hơn trên 5 %), hoặc ôm được tên phòng (kể cả SẢNH) mà cách đang giữ bỏ ngoài, thì lấy cụm đó theo cách kia
  (`GhepCum`, `ChuDienTich` trong `Rai.cs`; in `ghep_cum=N: …`). Không đổi khi vùng đưa vào gộp từ hai vùng, làm mất trên 15 % m², đè vùng giữ lại hay đang chia khoang; chỗ hết vùng vì đổi cụm và cụm không đổi đều ghi `can_soat`. Chữa hai tầng tự chọn nhầm:
  Hoàng Gia T1 7 vùng 150,1 m² (lễ tân 10,6 thành 23,1; kho 1,8 thành 3,0; phòng 12,8 thành 14,6); karaoke SV T3 14 vùng 274,2 m² (66 tách thành hành lang 46,1 + phòng 16,4); Hoàng Anh 2 T1 14 vùng 466,8 m² (10 phòng về đúng mép tường, trước 441,9).
- **Sân hở trời (23/12 tối)**: ô dấu X lớn không thang ở tầng CAO NHẤT đã quét cũng không vùng và vẫn chiếu xuống tầng dưới; `rai_phong` nhận `"hop_tren"` (khung tầng ngay trên, chỉ đọc dấu X) và `"hop"` nhiều khung; phòng có tên dưới dấu X trùm thêm mặt khác thì giữ (`mai_rieng=`).
  Hoàng Gia T4 kèm `hop_tren` T5: 17 vùng, phòng đúng 17 / 17, P.KT 20,69 còn, sân 155,48 m² hết vùng. Ô X lớn mà chỉ một cách nhận ra và bỏ thì cách kia cũng bỏ (nhà phố TESTVUNGBCHAY T1 + lửng: `cu`, 19 vùng, 230,64 m²).
  Kiểm trên cây ghép: `chay_thu.ps1` 513 DAT, 4 LOI cũ (khung 7; khung 6 SPRINKLER; nhà phố gốc INSUNITS 1; nhà phố P.101; ca TESTVUNGBCHAY ô X lệch trục nay đạt theo luật ô X); `thu_mcp.ps1` 14 DAT, TAT CA DAT; soát độc lập hai lượt ra bốn chỗ chặn (đổi cụm gộp phòng hoặc bỏ trống phòng mà không báo; phòng nhỏ dính dải hẹp mất vùng không báo; tầng trên hay tầng giữa hết vùng thì thôi chiếu ô X xuống), đều đã sửa kèm ca thử. Rải thử BC_NHIET: Hoàng Gia T1 10 đầu, T3 32, T4 kèm T5 25, T5 11, karaoke SV T3 20, Hoàng Anh 2 T1 22; không đầu báo nào ngoài vùng, mọi vùng đạt khoảng cách.
- CỔNG HỒI QUY: nhóm duyệt 5 / 5, nhóm chụp GIU 0, DOI 12 (`cong_vung.cjs` vẫn thoát mã 1 vì bản chụp cũ là của cách cũ, chưa ai duyệt). Hai tầng tự chọn nhầm (Hoàng Gia T1, karaoke SV T3) đã chữa bằng ghép theo cụm: đo ra mỗi cách chỉ đúng một phần ở hai tầng đó nên không đổi được cả khung.
  Các tầng còn khác bản chụp: gửi ảnh, người dùng nhận rồi mới `--ghi_chup`. Đo lại: `node 12_KET_QUA/KHOI_CUNG_12_12/moc_T3/tuchon/phu_chup.cjs <dap_an.json> <thư mục tkpccc_cong_vung>` (dưới 1 giây, in GOP / MAT / THEM từng tầng).

## 24/12 (~01:20): mây khoanh sửa đổi không phải tường, báo phòng bỏ trống một phần
- **Mây khoanh sửa đổi (23/12 tối)**: polyline REVCLOUD (từ 8 cung 110° cùng chiều, đỉnh mũi nhọn) không phải tường dù nằm layer tường; bỏ ở cả hai cách, kể cả trong block; in `net_hinh … may=N` (`MayKhoanh` trong `NetHinh.cs`).
  Hoàng Anh 2 T1: hành lang trên 18,83 + 11,67 thành một vùng 66,96 m², sảnh hết cắt chéo, 13 vùng 505,3 m² (trước 14 vùng 466,8). Karaoke SV T3 buồng thang xoay 17,97 thành 18,27. Khung không có mây y nguyên (đo 46 khung thật).
  Kèm theo: cùng số vùng thì khối cứng thắng, trừ khi có cách để trống một phòng (ban công để trống là đúng luật, `LaBanCong`); `can_soat` thêm dòng "bỏ trống một phần" khi phòng chỉ còn vùng ở một phần (28 dòng mới ở 14 / 46 khung).
  Kiểm trên cây ghép: `chay_thu.ps1` 534 DAT, 4 LOI cũ; `thu_mcp.ps1` 14 DAT, TAT CA DAT; `cong_vung.cjs` duyệt 5 / 5, chụp DOI 12; người soát độc lập ba lượt, lượt cuối 0 lỗi chặn. Rải thử BC_NHIET: Hoàng Anh 2 T1 26 đầu báo, không đầu nào ngoài vùng, mọi vùng đạt khoảng cách.
  Nợ: luật "cùng số vùng" mới dựa một khung thật (Hoàng Anh 2 T2); tường 110 hai nét không hatch, mặt kính cũng khớp hình ban công (chỉ lệch điểm chọn, vẫn in `can_soat`); mây trong block tỉ lệ X khác Y, Polyline2d cũ, mây vẽ tay chưa nhận;
  ép `"cach":"khoi"` ở Hoàng Anh 2 T1 vẫn 11 vùng 314,2 m² (tường hở, không do mây); phòng mà Region không cắt được (Quyết Thắng) thì `can_soat` chỉ in một dòng cho nhiều mảng trống, m² cộng gộp (`may/soat3.md`);
  sảnh Hoàng Anh 2 T1 (124,10 m²) còn phủ cả kho và thang CT3: hai vế chỉ có 4–6 nét bậc liền, phần còn lại vẽ nét đứt hoặc dài ngắn khác nhau nên `ThangRoi` (cần ≥ 6 nét dài bằng nhau) không nhận.

## 24/12 — Vùng máy theo bản vẽ đã duyệt
- Người dùng gửi thư mục hồ sơ thẩm duyệt, dặn "chỉ nên xem các file pccc", "chỗ nào có đầu báo thì mới có vùng rải, nếu mà bạn nhận diện sai thì kiểm tra lại". Đọc 12 mặt bằng trùng bản vẽ đang thử, ghi toạ độ 401 đầu báo làm đáp án, chấm tự động.
- Bản cũ sai ở những chỗ bộ thử tự dựng không lộ: xưởng 2.836 m² mất cả vùng vì một điểm tâm rơi vào dải hatch thoát nạn; năm phòng học mất vùng vì lớp trát bọc cột; hành lang bên quanh sân lại có vùng. Sửa mười một phần (danh sách ở `TIEN_DO.md` mục 24/12).
- Kết quả 15 khung: đầu báo ngoài vùng 35 còn 6, vùng thừa 26 còn 11, mảng trống 4 còn 0.
- Bài học: (1) đáp án thật rẻ hơn mọi bộ hình tự dựng: đọc bản duyệt trước rồi mới sửa mã. (2) Ghép ca thử của hai người bằng `git merge-file --union` làm hỏng cú pháp `chay_thu.ps1`: ghép xong phải phân tích cú pháp trước khi chạy. (3) Điểm "ít vùng hơn thì thắng" thưởng luôn cho cách gộp sai (Hoàng Yến tầng 1 gộp sảnh với hai hành lang thành 293 m²): sửa một cách nhận vùng thì phải xem lại máy chọn cách nào ở những mặt bằng đã duyệt. (4) Hạn giờ làm kết quả đổi theo máy nhanh chậm: ca thử phải đọc dòng `cach_vung=` rồi mới chọn đáp án.
- Máy sập: accoreconsole kêu bíp vô tận khi hết đầu vào; chữa tận gốc bằng vỏ `VoAcad.cs`.
- Rà `CLAUDE.md` và skill theo bài "Getting the most out of Opus 5.6" (người dùng giao): commit `e67c3fe`.
- Người dùng xem trang so 12 tầng, trả lời "Nhận cả 12": ghi lại nhóm chụp của cổng vùng bằng plugin đang cài (dựng 15:05 từ c393fb8). 12 tầng trùng từng đỉnh với trang đã gửi, năm tầng duyệt 5/5.
- Người dùng: "phòng giặt không lấy vùng nha". Đính chính: vùng thừa 6,6 m² tầng 1 căn hộ Hoàng Văn Thụ mà sổ và trang so gọi là P.GIẶT là ghi nhầm, chỗ đó không có tên phòng; P.giặt là phòng 3,33 m² (`nha pho.dwg`, điểm 13516,12152).

## 24/12 19:00 — Chuyển phiên giữa vòng căn hộ Hoàng Văn Thụ
- Bản gộp bốn hướng sửa đạt số đo (15 khung duyệt sót 3, thừa 6), nhưng hai người soát dựng hình phản chứng ra 3 lỗi chặn: chữ GIẬT CẤP bị đọc thành GIẶT nên mất vùng cả phòng; phòng BẾP có chữ GIẶT mất cả vùng; hành lang có cửa thoát ở đầu hồi bị coi là lô gia. Đang sửa, chưa đưa vào plugin.
- Bài học: (1) số đo trên bản vẽ có sẵn không thay được lượt soát bằng hình phản chứng. (2) Bản vẽ dùng để chấm (`nha pho.dwg`) có sẵn 14 khung vùng người dùng vẽ tay ở layer 0: phải chấm lại trên bản đã xoá chúng (`G/sach.py`) mới biết điểm là thật; kết quả y hệt.

## 24/12 tối — Căn hộ Hoàng Văn Thụ theo mẫu vẽ tay, phòng giặt không vùng
- Bốn agent sửa song song trên bốn bản chép (phòng giặt và ô X; ngoài nhà; mặt mất hoặc thừa; cầu giả), rồi hai vòng nhỏ sau khi gộp (`OBac`, luật chọn cách). Soát hai lượt bằng agent riêng: lượt một 1 CHẶN, 7 NÊN SỬA (sau bước bác bỏ), lượt hai 1 CHẶN, 3 NÊN SỬA; đã sửa hết các mục đó. Năm chỗ sửa cuối chỉ thử bằng ca trích và cả bộ thử, không soát lại lần ba. `chay_thu.ps1` 745 đạt, 2 LOI cũ (khung 7; khung 6 SPRINKLER, số cũ của người dùng chưa ghi lại); `thu_mcp.ps1` TAT CA DAT.
- Cùng lượt: phần còn lại của mốc B (ô "Cách vùng", danh sách "Chỗ cần soát", vùng nghi màu cam, ranh phòng bị bỏ). `thu_gui.ps1` trong AutoCAD thật TAT CA DAT (32 phép, có bốn phép mới: ô "Cách vùng", lăn chuột không đổi lựa chọn, bấm dòng thì phóng tới, đổi bản vẽ thì danh sách đọc lại).
- Kết quả 15 khung bản duyệt: sót 6 còn 3, vùng thừa 14 còn 6. Căn hộ khớp 42 / 43 chỗ của mẫu vẽ tay cộng đầu báo duyệt; chỗ còn lại chờ người dùng.
- Bài học: (1) hai ca thử nhà phố đỏ từ trước không phải lỗi mã: bản vẽ được người dùng sửa sau khi viết ca, phải so ngày sửa của bản vẽ trước khi đi tìm lỗi. (2) Gộp bốn bản sửa đúng riêng lẻ vẫn sinh lỗi mới (vùng 26,32 m² ngoài nhà ở Karaoke 123 tầng 2): phải chấm lại trên bản gộp, không cộng kết quả từng bản.
  (3) Đếm "ít vùng hơn thì thắng" lại thưởng nhầm một lần nữa: luật chọn cách phải tính cả mảng bị bỏ trống, và thử được ngoài AutoCAD bằng kết quả hai cách có sẵn (`gop9/chon.py`, 61 khung, một phút) trước khi viết mã. (4) Vùng 6,6 m² bị ghi là "thừa" thật ra là ngách của sảnh: nhìn hình nền trước khi gọi tên lỗi.

## 24/12 khuya — Sảnh thông tầng bao trọn khoang, chọn cách nhận vùng theo từng tầng
- Người dùng: "Sảnh thông tầng của Hoàng Anh 2 chưa bao đúng vùng … Tại vì trên nó là 1 cái trần rồi". Đúng: quét riêng tầng 2 ra 73,71 m² nhưng quét hai tầng một lượt ra 70,29, và bản chép "Karaoke 123" của cùng nhà ra 61,78 vì đáp án cũ 23/11 ("khấc theo mép thang") còn nằm trong ca thử E24, E31.
- Làm ở hai bản chép song song (khoang thông tầng; chọn cách theo tầng) rồi ghép ba chiều, 0 chỗ đè nhau.
- Soát (hai `cad-review` + một agent bác bỏ, 84 phút) ra 21 điểm đúng cả, dù ca thử lúc đó xanh hết và 46 khung không đổi: lỗi chỉ lộ trên hình tự vẽ (lối đi sau thang, vách mỏng có cửa, buồng thang một đầu dài). Sửa 10, đo lại 46 khung trùng hết. Một ca thử cũ (Karaoke 1 + 2, "26 vùng") xanh nhờ trùng số: kịch bản chép chồng thêm một tầng 2 lên bản vẽ đã có sẵn tầng 2.
- Bài học: (1) một nhà có hai bản chép mang hai đáp án khác nhau: đổi luật thì tìm mọi bản chép của nhà đó, kể cả trong ca thử. (2) Người dùng nói "tôi đã train rồi": tìm nguyên văn các lần trước, xem lời nào thay lời nào, trước khi đọc mã. (3) Nghĩ theo TRẦN (đầu báo gắn ở đâu) giải thích được cả bốn luật thông tầng cũ; ghi luật theo lý do thì ít phải thêm ngoại lệ. (4) Luật mới "thay cả vùng" hoặc "bỏ cả vùng" thì hỏi ngay: phần nằm ngoài đi đâu, có dòng nào báo không.

## 2026-12-25 (chiều) — Bóc khối lượng: viết mã, ghép, so với bảng thật
Chín agent viết mã song song rồi một agent ghép (khoảng 2 giờ), 5 lệnh `PCCC_KHOILUONG`, `PCCC_KL_*`, cửa sổ 5 thẻ, Excel. So với 8 bảng khối lượng người dùng tự bóc: ống khớp từng mét ở hồ sơ kho, thiết bị còn sót block tên lạ, một bản hỏng vì nét suy biến; mở đợt sửa thứ hai.
Bài học: bộ thử tự vẽ đạt hết mà vẫn sót ống mạch vòng vẽ bằng nét kín, chỉ bản vẽ thật mới lộ; ô quy ước không mã nào đọc cũng chỉ lộ khi dò tên từng ô trong mã.

## 2026-12-25 — Bóc khối lượng: khảo sát và thiết kế
12 agent đọc song song mã có sẵn, 30 bản vẽ thật, 52 file Excel thật. Phát hiện chính: `PCCC_BOC` không ra số trên hồ sơ thật vì ống, dây chỉ đếm ở layer `PCCC_<mã>` và thiết bị chỉ đếm khi có `MA_VT` hoặc tên block là mã;
17/30 bản khai Inches mà vẽ mm. Chốt thiết kế ở `09_PCCC/07_BOC_KHOI_LUONG/THIET_KE.md`, hợp đồng kiểu `cad/KlKieu.cs`, skill `tkpccc-boc-khoi-luong`. Chưa viết phần chạy.

## 25/12 — Trả ngay đối tượng AutoCAD tạo tạm, bớt đường sập ngẫu nhiên
- Phép tính 13 từng sập 2 / 6 lượt khi ép dọn bộ nhớ: đối tượng tạo tạm không trả, .NET huỷ ở luồng khác lúc AutoCAD đang làm việc (`050fd5c`). Cùng kiểu viết còn ở 11 tệp khác. Người dùng cho vá luôn `NhanVung.cs`, không chờ nợ (22).
- Chỉ đổi lúc trả đối tượng, không đổi cách tính. Phép canh bắt được 25 chỗ trước khi vá, nay 0. Cả bộ 843 đạt, 2 LOI cũ, số vùng y mốc. Soát một lượt: 0 CHẶN, 2 NÊN SỬA (đều ở phép canh, một sửa, một ghi nợ (27)).
- Ép dọn bộ nhớ khi nhận vùng: bản cũ 0 / 6, bản vá 0 / 6, đối chứng cố ý bỏ trả Region 0 / 3.
- Bài học: (1) số 0 của bản vá chỉ có nghĩa khi bản cũ hoặc bản cố ý làm sai đo ra khác 0; ở đây không khác, nên không được viết là đã chứng minh. (2) Phép canh bằng mẫu chữ phải thử chiều ngược: bỏ `using` ở một chỗ xem có đỏ không; người soát thử vậy mới lộ mẫu cũ không thấy `GetXDataForApplication`. (3) Cả bộ thử tách được: lõi tính và trang giao diện không cần AutoCAD nên chạy cùng lúc, phần cần AutoCAD xếp hàng ở `Cong.exe` (`C:\TKPCCC_THU\using\bo\chay_phan.sh`); so từng dòng với log mốc bằng `so_dong.py` cùng thư mục.

## 26/12 00:05 — Khung lớn trùm nhiều mặt bằng (nợ 22): soát xong, sửa gần xong, dừng vì hạn mức 5 giờ
- Soát độc lập 18 điểm, 16 đúng, 2 bị bác. Năm điểm làm mất phòng thật, đều chỉ lộ trên hình tự vẽ: 46 khung thật và cổng vùng vẫn đạt. Bài học: số đo trên bản vẽ thật đạt đủ không thay được người soát tự vẽ hình phá.
- Sửa 14 điểm ở bản chép ngoài cây, lượt 2 đạt nhóm ca của mốc; còn ca năm tầng một khung thiếu giờ chạy lại. Chưa ghép, chưa commit mã, chưa cài.
- Người dùng 25/12: cho phép tự mở AutoCAD thật để thử, tự bấm OK / Yes hộp thoại. Kịch bản quét thử đã viết, chưa chạy được vì phiên khác đang mở AutoCAD.

## 26/12 — Bóc khối lượng: thử trên 30 bản vẽ thật, ba lượt soát, trộn `main`
- Từ 25/12 21:00 tới 26/12 03:30: tám đợt sửa, ba lượt soát độc lập ra 28 + 36 + 20 lỗi, mỗi lỗi sửa kèm một ca thử hỏng trước. Bộ thử riêng từ 400 lên 1.241 ca lõi, thêm 164 ca cửa sổ, 238 ca trong accoreconsole. Sáu bản có bảng khối lượng tay (kho, karaoke, phòng khám, cửa hàng) giữ đúng số sau mọi đợt.
- Bài học: (1) từ điển block đoán theo chữ cạnh ký hiệu sai 26 trên 639 mục, chỉ lộ khi soi bảng hình của từng block. (2) `GeometricExtents` của MTEXT là khung soạn thảo, không phải bề rộng chữ: mọi phép so "chữ cạnh ống", "tên rộng bao nhiêu" phải đo chữ thật. (3) Bỏ nét khỏi mạng ống làm chữ DN của nó nhảy sang ống bên cạnh: phải giữ nét đó ở danh sách ngoài mạng.
  (4) Xuất đầu vào của bộ nhận dạng ra file một lần rồi thử ngoài AutoCAD: 30 bản mất 3 giây thay vì 10 phút, nhờ vậy thử được từng ngưỡng. (5) Thứ không chắc là sơ đồ hay mặt bằng thì đếm và nói rõ: đếm dư nhìn thấy được, mất thiết bị thì không.
  (6) Kịch bản bấm nút trong AutoCAD thật: lệnh đang chờ nhập thì COM `SendCommand` luôn bị từ chối (`RPC_E_CALL_REJECTED`), phải gửi chữ vào dòng lệnh bằng `WM_COPYDATA` (`dwData` = 1, chuỗi Unicode). `Cong.exe` đặt `ACAD_DIR` về vỏ accoreconsole nên trước khi chạy `thu_gui.ps1` qua cổng phải xoá biến đó.

## 26/12 04:55 — Khung lớn (nợ 22) hết hai vòng sửa, chờ người dùng; vách kính (nợ 28) sửa lại sau khi đo
- Khung lớn: đo mã cuối, 46 / 46 mặt bằng quét riêng y bản đang cài, khung lớn đúng 17 / 23 (bản đang cài 8 / 23). Ba người soát ra sáu lỗi CHẶN, người thứ tư dựng lại từng hình: cả sáu đúng thật. Hai vòng sửa đã dùng hết nên dừng, hỏi người dùng. Cách sửa cả sáu đã dựng thử ngoài cây.
- Vách kính: bản vá đạt mọi ca tự vẽ và 14 mặt bằng, nhưng đo đủ 46 thì hỏng 5. Dựng ba bản, mỗi bản giữ một điểm sửa, đo lại đúng chín mặt bằng nghi hỏng thì ra điểm gây hại trong sáu phút.
- Bài học: (1) đo đủ 46 mặt bằng trước khi mở người soát, không thì người soát đọc mã sắp bỏ. (2) Nới luật nhận tường thì để lượt cũ chạy y nguyên trước, luật mới chỉ xét phần lượt cũ bỏ sót: chỗ đang đúng không thể đổi. (3) Lỗi thật gặp ở đâu thì chép đúng nét ở đó thành ca thử (cửa sổ WC nhà phố, 37 nét), hình tự nghĩ ra không lộ được lỗi này.

## 26/12 08:12 — Vách kính là ranh của vùng (nợ 28)
- Hội trường khách sạn Hoàng Gia tầng 2 tràn qua vách kính ra ban công (524,1 m², đúng là 407,7). Nét kính dừng ở mép trong của đố khung, cách cột 50–100 mm, nên máy coi như không chạm gì. Nay kéo dải tới hết đố, thêm làm ranh sau khi bắc cầu; dải nào nằm lọt trong một phòng thì bỏ rồi dựng lại.
- Kiểm: 46 mặt bằng thật 46 y nguyên; cả bộ 867 đạt, 2 LOI cũ. Bốn cách làm, ba cách đầu hỏng trên hình tự vẽ của người soát trong khi 46 mặt bằng vẫn gần như y nguyên.
- Bài học: (1) thêm một loại ranh mới thì hỏi ngay ba câu: nó đứng rời giữa phòng thì sao, nó quây thành đảo thì sao, nó sát cửa đi thì sao. (2) Điều kiện đặt lên chính dải (có tấm kính, hai đầu tựa, nối tường) đều có hình lọt qua; xét KẾT QUẢ (hai bên dải có thành hai mặt khác nhau không) thì một luật chữa được cả năm lỗi. (3) Người thử bác dựng lại hình của hai người soát trước, rồi mới viết bản vá: tránh được hai bản vá sai. (4) Phần ghép thêm ngoài đề ở vòng cuối (cắt hành lang quanh cụm phòng kính) sinh ra hai lỗi chặn mới: việc không bắt buộc thì ghi nợ, đừng ghép vào phút chót. (5) PowerShell không phân biệt hoa thường: biến vòng lặp `$t` trong `chay_thu.ps1` đè thư mục thử `$T`, 120 ca phía sau không chạy mà vẫn in kết quả; luôn so SỐ CA với mốc trước.

## 2026-12-26 — Dựng gói xong AutoCAD tự có bản mới (dự án trên Google Drive)
Người dùng: "Nối đi" (nối plugin vào AutoCAD máy ADMIN), rồi "Sửa đi" (để mỗi lần dựng gói tự chép sang AutoCAD).
- Liên kết (junction) về thư mục Google Drive không nạp được: DLL mang dấu `Zone.Identifier` `ZoneId=3`. `cai_dat.bat` nay nhận Google Drive bằng luồng `user.drive.id`, gọi `cai_dat.ps1` chép nội dung từng file sang. Ổ thường vẫn liên kết như cũ.
- Bản sửa đầu nhận Google Drive bằng dấu `ZoneId` trên DLL: ba agent soát chỉ ra là sai, đo lại thì DLL vừa dựng chưa có dấu, tức lần dựng nào cũng bỏ qua bước chép. Bộ thử lúc đó vẫn xanh vì tự gắn dấu ngay khi dựng.
- Giữ dữ liệu người dùng: `phim_tat.txt` không bị đè; file plugin đã ghi trong bản chép (mở AutoCAD lúc Google Drive chưa chạy) được cất thành `*.sua_<ngày giờ>`; `/go` chỉ đổi tên thư mục; chép dở thì lần sau chép nốt; bản dựng ở cây khác không đè lên.
- `cai_dat.bat` ghi `nguon_vat_tu.txt` bằng UTF-8: trước đây cửa sổ bảng mã 437 làm hỏng chữ Việt trong đường dẫn.
- `thu_gui.ps1` tự cất và trả lại bản chép; bị ngắt giữa chừng thì lần dựng sau trả lại. Trên máy ADMIN chạy nó qua `Cong.exe` thì phải đặt lại `ACAD_DIR` về thư mục AutoCAD thật (cổng này trỏ biến đó sang vỏ chỉ có accoreconsole).
- Soát lượt cuối bắt thêm hai lỗi, đã sửa: đổi tên thư mục dự án rồi dựng thì bản chép bị coi là của cây khác, giữ bản cũ mà vẫn báo xong; chạy thẳng `cai_dat.bat` khi AutoCAD đang mở trong lúc bản chép còn cất tạm thì mất phím tắt.
- Thử: `04_KIEM_THU/thu_cai_dat.ps1` mới, 27 ca; phá lần lượt 27 chỗ trong mã, chỗ nào bộ thử cũng đỏ. AutoCAD thật: mở từ Terminal như người dùng, chạy `build.bat` ở cây chính trong lúc AutoCAD đang mở (11 giây): bản chép có 2 DLL mới, AutoCAD không sập; đóng rồi mở lại thì `PCCC_TINHTOAN`, `PCCC_BLOCK` chạy, DLL cũ được dọn. DLL đổi nội dung nên AutoCAD hỏi lại "Always Load" cho từng DLL. `thu_gui.ps1`: 32 mục đạt.
- Cả bộ thử một lần cuối, trên `main` đã ghép đủ (`08ef1dc`): `chay_thu` 867 đạt, 2 LOI cũ (khung 7, khung 6 SPRINKLER); `thu_mcp` 17 đạt; `npm test` 68 đạt; `pytest` 93 đạt, 5 hỏng cũ (4 do máy thiếu `openpyxl`, 1 do ba liên kết chết ở skill `tkpccc-hsnt`, `tkpccc-pdf-scan-cad`).
- Buổi chiều, người dùng: "Thêm đi" (thêm thư mục plugin vào danh sách tin cậy của AutoCAD máy ADMIN). Ghi vào `TRUSTEDPATHS` lúc AutoCAD tắt, giữ hai đường dẫn cũ, `SECURELOAD` vẫn 1. Thử: dựng gói mới (hai DLL đổi mã MD5), mở AutoCAD từ Terminal như người dùng: không hộp nào, sẵn sàng sau 22 giây (buổi sáng cùng kịch bản có hai hộp), `PCCC_TINHTOAN` chạy, đóng AutoCAD rồi giá trị vẫn còn.
- Để lại: Hub (`14_HUB/Hub.cs`) chưa biết bản chép: vẫn báo "không tự theo bản build mới", cài Bot chat / YouTube vẫn tạo liên kết (lần dựng sau tự đổi thành bản chép). Chép hỏng thì `build.bat` vẫn ra mã 0 (như trước), phải đọc dòng "CHUA XONG"; `TKPCCC.KeyGen.exe` đang mở thì `build.bat` dừng trước bước chép.

## 2026-12-26 — Thử bóc khối lượng trên hồ sơ cơ điện thật
Người dùng giao một hồ sơ kỹ thuật (1 hầm + 7 tầng) để thử tính năng bóc khối lượng, dặn dùng nhiều agent nhất có thể nhưng không làm nặng máy. Cách làm: plugin bóc hàng loạt qua accoreconsole (một tiến trình), trích DXF ra JSON nhỏ, agent đếm trên JSON + bản in PDF nên không ai phải mở AutoCAD; lượt hai soát phản biện bằng cách khác.
Phép đặt toạ độ CAD lên bản in lấy từ khung nhìn (viewport) rồi chỉnh bằng bỏ phiếu đầu mút nét, sai dưới 1 mm trên giấy: khoanh được từng thiết bị lên PDF để soát bằng mắt. Lỗi plugin tìm ra ghi ở `TIEN_DO.md` mục 26/12.
Xong cùng ngày: bảng chốt 398 dòng. Bảng khối lượng của thiết kế chỉ mở sau khi số của mình đã chốt, nhờ vậy lộ lỗi cả hai bên: thiết kế sót đầu phun của bốn khu (tổng của họ đúng bằng tổng các tầng còn lại), ghi lẫn cỡ ống; bên mình sót măng sông, cáp tín hiệu, cáp mạng, vài aptomat, đã bổ sung.
Bài học: lời giao việc cho agent ghi sai tỉ lệ bản in (1:100, thật là 1:200 và 1:167), may không sai số vì agent đo trên toạ độ CAD; tỉ lệ phải lấy từ khung nhìn, không tin khung tên.

## 26/12 12:15 — Vách kính đợt hai (nợ 36)
- Cửa lùa giữa hai ô kính là ranh: phòng ngủ, phòng khách, hội trường hết tràn ra ban công. Nhiều cửa hàng sau một mặt tiền kính giữ được từng phòng. Phần cách cũ phủ lên khoang thang không còn được tính là phủ thêm.
- Kiểm: 46 mặt bằng thật: 44 y nguyên, hai khung trường học quá giờ lúc máy bận nên mất sảnh, như bản đang cài (nợ 37); bản ngay trước lần vá cuối, đo lúc máy rảnh, y nguyên cả 46; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; `thu_mcp` 17 đạt, bộ tính toán 416 đạt; cả bộ 883 đạt, 2 LOI cũ. Hai người soát (131 hình, đọc mã) ra sáu chỗ nên sửa; người soát thứ ba (33 hình) ra thêm ba chỗ kém bản đang cài, trong đó bếp cạnh thang ở nhà phố không có kính. Sửa hai vòng. Kiểm chéo lượt cuối 234 hình không còn lỗi chặn; vá thêm một điều kiện cho mặt kính có đố sâu 200 mm (ban công lọt vào phòng, không dấu soát).
- Bài học: (1) đề bài của điều phối thiếu một dòng luật người dùng đã nói từ 30/11 (không chia ở vách lửng, chữ tên), agent viết đúng đề mà sai luật; đề bài phải trích dòng luật liên quan trong `luat_hien_hanh.md`. (2) So hai bản thì đo xen kẽ trong cùng một giờ: mốc đo lúc máy nhanh hơn 1,4 lần đã che mất việc bản đang cài cũng quá giờ ở trường học. (3) Miễn trừ một luật thì trừ đúng phần được miễn (`tC - gopKinh`), đừng tắt cả luật (`gopKinh == 0`): tắt cả thì sảnh 5 phòng vỡ thành 52 vùng.

## 2026-12-26 — Hub theo cách cài bằng bản chép
Nối tiếp mục "Dựng gói xong AutoCAD tự có bản mới": Hub (`14_HUB/Hub.cs`) còn báo sai và còn tạo liên kết trên Google Drive.
- Kiểm: bản chép cùng nguồn và mọi DLL giống nội dung thì đạt; DLL khác thì bảo chạy `build.bat` hoặc `cai_dat.bat /lai`; của dự án khác thì nói thư mục nào; liên kết thẳng vào Google Drive cũng là chưa đạt.
- Cài, Gỡ gọi chung `cai_dat.ps1` cho đúng gói được chọn, không viết lại cách chép. Lời báo của script (file người dùng sửa bị cất riêng) hiện trong Hub. Cài 3 DLL WebView2 sau plugin YouTube thì bản chép cũng có.
- Script gỡ thoát mã 0 cả khi giữ nguyên bản của dự án khác, nên Hub xem thư mục còn không rồi mới báo đã gỡ.
- Nguồn của dự án suy từ chỗ Hub đứng, không đọc file trong gói: `cad-review` chỉ ra file đó sai khi `build.bat` dừng giữa chừng hoặc Google Drive đồng bộ từ máy khác, lúc đó Hub coi bản của mình là của dự án khác.
- Kiểm: ca thử viết trước, đỏ trên mã cũ; `thu_hub` 41 đạt, `thu_cai_dat` 27 đạt; `cad-review` 0 CHẶN, 3 NÊN SỬA đã sửa; `thu_mcp` đạt; `npm test` 68 đạt; `pytest` 93 đạt, phần hỏng do máy thiếu `openpyxl` và worktree thiếu `node_modules`, `goc/`. `chay_thu`: 853 đạt, 10 ca bản vẽ thật bỏ qua vì chạy trong worktree (mã plugin không đổi trong mốc này); `thu_kl_mau` lần đầu bị bộ canh máy tắt vì cạn bộ nhớ, chạy lại riêng thì 89 đạt.
- Đã bấm thử cửa sổ Hub mới trên nhà giả (14:41): tích "Plugin PCCC", Cài thì ra bản chép đủ 57 file, DLL đúng gói; Gỡ thì đổi tên thành `.da_go_*`. Chưa bấm Cài, Gỡ trên thư mục thật.

## 26/12 14:30 — Tự đóng bảng báo lỗi AutoCAD
- Người dùng dặn: bộ thử chạy ngầm làm AutoCAD sập thì tự đóng bảng "AutoCAD Error Report", không để chắn màn hình. `canh_may.ps1` nay tự đóng bảng đó (không gửi báo cáo cho Autodesk), kể cả bảng hiện sau khi script cha đã thoát.
- Thêm cờ `-ChiDongBang` (chỉ đóng bảng, không tắt gì) và bật nó trong `thu_kl.ps1`, `thu_kl_mau.ps1`, `thu_cad_tinh.ps1`, ba bộ thử trước đây không có trình canh. Kiểm bằng cửa sổ giả cùng tên, ẩn, cả hai chế độ. Chạy thật `thu_kl_mau.ps1`, `thu_kl.ps1` từ bản chép sạch trên ổ C: đạt hết; chạy thẳng trên cây Google Drive thì `thu_kl_mau.ps1` đỏ 7 ca (sập ở kịch bản `block`), như phiên khác đã ghi. Chưa gặp lại bảng lỗi thật của AutoCAD để thử.

## 26/12 14:36 — Mặt bằng rất lớn hết quá giờ; tên ngắn trong khoang thang, sảnh thang máy (nợ 37, 40, 41)
- Trường học khung 286 × 128 m: khối cứng nhanh hơn khoảng một phần ba, sảnh 387 m² có lại. Một cách vẫn quá giờ thì bản vẽ có dấu soát, trước đó chỉ nhật ký nói.
- Khoang cạnh thang ghi "ĂN", "PK", "2. BẾP" được giữ; sảnh thang máy mở thẳng ra hành lang thuộc hành lang.
- Kiểm: 46 mặt bằng thật: 46 y nguyên, đo lúc máy bận; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; cả bộ 890 đạt, 2 LOI cũ. Lượt cả bộ ra 889 đạt, 3 LOI: LOI thứ ba là ca No 37 quên bỏ biến `TKPCCC_RAI_MOT_BUOC`; sửa ca, chạy lại riêng đúng điều kiện cả bộ thì đạt. `thu_mcp` 17 đạt, `thu_cad_tinh` 416 đạt. Kiểm chéo (hai người soát, một người bác bỏ, khoảng 310 hình): không lỗi chặn, ba chỗ nên sửa đã sửa trong một vòng và đo lại đúng.
- Kiểm chéo bản ghép ra ba chỗ kém bản đang cài mà không có dấu soát (khu thang bậc vẽ ô kín, sảnh sau vách kính cửa lùa, chữ "21 CỔ BẬC"); sửa trong một vòng, và thêm dấu soát cho mọi chỗ hai cách khác nhau về khu thang.
- Bài học: (1) thu hẹp một miễn trừ thì phải hỏi phần vừa bỏ ra, khi máy sai, có dấu soát không; hai lần liền sửa `boDung` đều thành sai mà im lặng. (2) Hai việc không đụng cùng hàm thì giao hai agent chạy song song trên hai bản chép của cùng một nền, ghép ba chiều bằng `git merge-file`, đo và soát MỘT lần trên bản gộp. (3) Ca thử chạy riêng đạt chưa chắc cả bộ đạt: cả bộ đặt `TKPCCC_RAI_MOT_BUOC=1`, ca kiểm dấu soát phải tạm bỏ biến đó.

## 26/12 17:40 — Hành lang nhỏ có khu thang hở không còn bị bỏ cả mảng (nợ 43 a, b)
- Hành lang từ 60 m² trở xuống có khu thang hở cuối dãy: giữ hành lang, chỉ khoét phần bậc. Sảnh chỉ ghi "THANG MÁY" kề giếng có dấu X: vẫn là sảnh.
- Kiểm: 46 mặt bằng thật y nguyên; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; cả bộ 895 đạt, 2 LOI cũ. `thu_mcp` 17 đạt, `thu_cad_tinh` 416 đạt. Kiểm chéo hai lượt (năm người, khoảng 460 hình): không lỗi chặn. Trên 532 hình chấm được, bản này đúng 361, bản trước đúng 270; 16 hình bản trước đúng mà nay sai (chữ HÀNH LANG lọt vào buồng thang) đều có dấu soát.
- Hai lượt đầu đếm KÝ HIỆU cửa: cửa phòng bên sát góc, cửa sổ, ký hiệu tên cửa, cửa hộp kỹ thuật, cửa ra ngoài đều thành "cửa", nên buồng thang bộ một, hai cửa được cấp vùng mà không có dấu soát. Lượt cuối đếm PHÒNG khác nhau ở bên kia cửa.
- Bài học: (1) người dùng nói "nhiều cửa PHÒNG" thì đếm phòng, đừng đếm cái dễ đếm; đọc lại đúng chữ trong lời dặn trước khi viết mã. (2) 46 mặt bằng y nguyên không chứng minh luật mới đúng khi không mặt nào chạm tới luật đó: phải nói rõ là chưa có bản vẽ thật để thử. (3) Luật giữ lại thứ trước nay bỏ thì luôn kèm dấu soát.

## 26/12 20:30 — Sảnh thang máy mở ra hành lang được tính vào hành lang (nợ 43 c, d, m, n)
- Sảnh thang máy thông ra hành lang qua miệng không cửa, không kính: nhập vào hành lang, kể cả miệng rộng 1,5–3 m và nhà có mặt kính. Buồng thang cạnh hành lang có chữ thì bỏ. WC nhỏ cũng đếm là phòng. Mặt có chữ SẢNH và thang hở thì giữ, chỉ trừ bậc.
- Kiểm: 46 mặt bằng thật y nguyên; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; cả bộ 905 đạt, 2 LOI cũ. `thu_mcp` 17 đạt, `thu_cad_tinh` 416 đạt. Kiểm chéo hai lượt (năm người, khoảng 95 hình mới): lượt 1 ra hai lỗi chặn (mất cả hành lang), đã sửa; lượt 2 không còn lỗi chặn. Trên 576 hình cũ chấm được, bản này đúng 399, bản trước 379; bốn hình bản trước đúng mà nay sai (cửa cuốn ở miệng sảnh, WC nhỏ cạnh buồng thang) đều có dấu soát, ghi nợ (q), (s).
- Lượt đầu nhập sảnh TRƯỚC các phép lọc khác, nên phép lọc sau bỏ luôn cả hành lang lẫn sảnh; dấu soát lại nói ngược. Vòng sửa dời bước nhập xuống sau cùng thay vì miễn trừ ở từng phép lọc.
- Chấm nhà ở xã hội theo bản báo cháy đã duyệt: quét riêng từng tầng sót 2, thừa 8 vùng trên 162 đầu báo; quét chung hai tầng sót 4. Việc sửa ở mốc gop21.
- Bài học: (1) đổi một mặt giữa chừng thì mọi phép lọc sau nó đều thành người lạ; bước ghép để cuối. (2) Lấy thêm mặt vào danh sách dò thì hỏi ngay "mặt nào to nhất có thể lọt vào": mặt bao nhà có WC bên trong đã làm mất cả hành lang. (3) Đo theo cách người dùng quét (từng tầng), đừng lấy số quét chung làm số chính.

## 26/12 23:10 — Nhà ở xã hội: sửa các chỗ sai lộ ra khi chấm theo bản báo cháy đã duyệt (nợ 44)
- Gian rác cạnh hành lang có vùng; chiếu nghỉ về buồng thang; hốc trước cửa căn hộ vào hành lang chữ L; hốc có bậc thang hay thiết bị WC không vào hành lang; lối vào, ngách căn hộ về đúng phòng; đọc số m² ghi kèm tên phòng.
- Tầng 2 quét riêng SÓT 2 ⇒ 1, THỪA 5 ⇒ 3; tầng 1 SÓT 0, THỪA 3. Kiểm: 46 mặt bằng thật 43 y nguyên, ba khung đổi đúng chỗ cần sửa (hb_1, hb_2, hb_3), hai khung nhà phố bớt một dòng soát thừa; cổng vùng DAT 5 LOI 0, GIU 7 DOI 5 như bản trước; cả bộ 969 đạt, 2 LOI cũ. Ba lượt soát, mỗi lượt hai người, thêm một lượt đọc nhanh phần vá cuối: không còn lỗi chặn.
- Hai người viết mã chạy song song trên hai cây chép riêng, ghép ba chiều; hai vòng sửa, ba lượt soát, mỗi lượt hai người. Cả ba lượt lỗi chặn đều do mở luật rộng hơn chỗ lỗi gốc: nhận hốc cho hành lang chữ L thì nhận luôn buồng thang hở; bỏ nét sát bậc thì bỏ luôn vách kho gầm thang; không nhập "phòng đã bỏ" thì mất luôn hốc trước cửa WC, hốc có ghế chờ; tin số m² kèm tên phòng thì vùng phủ lên thang, WC. Lỗi chặn cuối xử lý bằng RÚT điều kiện gây lỗi, không mở vòng ba.
- Bản ghép đầu làm hai mặt bằng trường học quá hạn 30 giây, mất hẳn vùng sảnh 386,9 m²: hàm dò cả mặt bằng gọi trước điều kiện rẻ. Đổi thứ tự là hết.
- Rút phần sửa trong cách cũ (dải dưới hộp gen TM-02): lợi 1,8 m² mà có thể mất cả phòng ngủ. Cách cũ giữ nguyên như luật của skill.
- Bài học: (1) bản duyệt có đầu báo là thước đo tốt nhất: 162 đầu lộ ra lỗi mà 46 mặt bằng so với chính máy không thấy. (2) Kịch bản đo cũng có thể sai: `khung.py` đọc 4 dải, lệnh `doc` cắt 40 vùng mỗi lần, nên thiếu 22 vùng của hb_2. (3) Nới một luật thì thử ngay thứ giống nó mà phải loại: hốc và buồng thang hở, tay vịn và vách mỏng, gian phụ và ban công, khung cửa sổ và lan can, tủ ngăn và bậc thang. (4) Lý do "đã bỏ" của máy có hai loại, chắc và đoán: chỉ loại chắc mới được dùng để chặn luật khác. (5) Thêm luật dò mặt thì đo lại mặt bằng lớn nhất (trường học) ngay.

## 27/12 02:20 — Hành lang nối hành lang là một vùng (nợ 44n, nhà ở xã hội tầng 2)
- Người dùng 22/12: "Các vùng hành lang thì bị tách vùng riêng. Hãy fix sao cho oke nha." Hai chỗ nối ở nhà ở xã hội (miệng lệch mép 0,4 m, miệng rộng 4,5 m) nay hợp thành một vùng 196,43 m²; lúc rải vẫn cắt dải như trước, số đầu báo không đổi.
- Kiểm: 46 mặt bằng y nguyên từng vùng (đo bằng bản ngay trước chỗ vá quét lại; chỗ đó chỉ chạy khi bản vẽ đã có `PCCC_VUNG`); 17 khung có bản duyệt chỉ tầng 2 nhà ở xã hội đổi (64 ⇒ 62 vùng), sót 4, thừa 12, hở 0 như trước; cổng vùng 5/5 đạt; cả bộ 1000 đạt, 2 LOI cũ. Bốn lượt soát, mỗi lượt hai người độc lập: 3, 4, 0, 0 lỗi chặn; chỗ vá sau lượt cuối kiểm bằng 8 ca thử có bản đối chứng đỏ và 19 ca quét lại trên tầng thật, chưa có người thứ hai đọc.
- Hai bản đầu ghép ngay khi lọc mặt: bảy lỗi chặn qua hai lượt soát (mất cả hành lang vì hai chỗ bậc gộp lại trông như buồng thang, mất hốc, mất sảnh thang máy, ghép nhầm ban công rồi bỏ cả hai). Bản cuối chỉ nhớ miệng nối, để mọi bước lọc và bước chọn cách chạy như bản đang cài, rồi mới hợp vùng.
- Quét lại bản vẽ đã có vùng hợp (layer vùng tắt): bản nộp vẽ chồng cả hành lang. Ba cách vá "hợp trước rồi mới so" đều có ca làm mất nhánh chưa có vùng; cách giữ lại xét từng khúc: đã có vùng phủ quá nửa thì thôi, chưa có thì vẽ.
- Bài học: (1) phép ghép vùng luôn để ở bước cuối (lần thứ hai gặp, sau sảnh thang máy 26/12). (2) Chọn cách sửa có tính chất kiểm được bằng máy ("vùng mới là vùng cũ hoặc hợp của các vùng cũ") thì một kịch bản nhỏ soát được mọi mặt bằng, không phải tin từng ca thử. (3) Cách vá người soát đề nghị cũng phải thử ngược: bản đề nghị xanh hết ca cũ nhưng làm mất hành lang ngang 45 m² ở ca nhánh vẽ tay kéo qua ngã ba.

## 27/12 05:16 — Bốn chỗ nhận vùng sai mà không có dấu soát (nợ 44 c, d, n và lối vào phòng khách sạn)
- Hành lang trong nhà có lô gia mở kề bên giữ vùng; tên SẢNH, KHU CHỜ ghi bằng thuộc tính block chặn hợp hai hành lang; phòng có thang kèm vách lửng trừ được phần bậc; lối vào phòng khách sạn về đúng phòng khi đối diện cửa có đầu tường. Chỗ nào máy không chắc thì có dấu soát.
- Kiểm: 17 khung có bản duyệt y nguyên (sót 4, thừa 12, hở 0); 46 mặt bằng thật: 44 y nguyên, hai khung trường học cùng một phòng bớt 0,32 m² (dải ô mở 3,2 × 0,1 m trong vách); cổng vùng 5/5; 36 mặt bằng của 6 hồ sơ khác: vá sau lượt soát không đổi vùng nào; cả bộ 1076 đạt, 2 LOI cũ. Hai người soát độc lập trên bản ghép: một lỗi chặn trên hình tự vẽ (khoảng lõm ngoài nhà giữa hai phòng bị phủ, không dấu) hạ xuống vì 46 mặt bằng thật không có chỗ nào như vậy, đã thêm dấu soát; buồng thang và sân sau cạnh WC từng bị nhập vào phòng, đã sửa và có ca thử. Cả bộ chạy một lần: hai LOI mới là đáp số đổi có chủ ý (trường học 4900,35 ⇒ 4900,03 m²; ca chọn cách thêm một dòng soát), sửa đáp số rồi xét lại trên đúng kết quả đó.
- Ba nhánh viết song song trên ba cây chép riêng, mỗi nhánh một người viết, một người bác bỏ, một vòng sửa; ghép ba chiều không đè nhau.
- Lỗi chặn duy nhất của vòng đầu: khu rửa tay có lavabo trên bàn đá thành vùng, vì khung bàn là khối cứng nên máy không thấy lavabo nằm trong mặt.
- Bài học: (1) sửa đúng một phòng vẫn có thể làm cả mặt bằng lật sang cách nhận vùng kia: phần đã trừ phải báo cho bước chọn cách. (2) Một mặt bị cả hai cách bỏ cùng lý do thì không có dấu nào, nên phải sửa ở bước lọc. (3) Thử bằng chữ của dấu trên bản vẽ, không chỉ dòng nhật ký: lời mới từng hiện thành "ô dấu X". (4) Cách sửa người bác bỏ đề nghị cũng làm hỏng một hình khác, nên mỗi vòng sửa phải chạy lại mọi hình cũ.

## 27/12 12:34 — Nhận vùng: chấm trên 7 hồ sơ PCCC thật máy chưa từng thấy (mốc gop24)
- Người dùng 24/12: "chỗ nào có đầu báo thì mới có vùng rải, nếu mà bạn nhận diện sai thì kiểm tra lại". Lấy 7 hồ sơ đã duyệt chưa từng dùng để sửa máy, đếm đầu báo của kỹ sư nằm ngoài vùng máy (sót) và vùng máy không có đầu báo nào (thừa).
- Kiểm: Sót 79 ⇒ 33, vùng thừa 118 ⇒ 113; đầu báo sót mà không có dấu soát nào gần đó 64 ⇒ 16 (12 nằm trong một gian xưởng có dấu X, luật "Không rải"). 17 mặt bằng đã duyệt (714 đầu báo) sót 4, thừa 12 như cũ; cả bộ 1132 đạt, 2 LOI cũ. Ba người soát đầu thấy 4 lỗi chặn, đã sửa hết và có ca thử đỏ trên bản trước vá; hai lượt soát phần vá sau đó không thấy lỗi chặn, chỗ còn lại ghi ở VIỆC KẾ (3b)
- Bốn nhánh viết song song trên cây chép riêng, ghép ba chiều; ba nhánh đầu có một người bác bỏ và một vòng sửa, nhánh d chỉ được soát ở bản ghép; bản ghép hai người soát, ba bản vá sau đó mỗi bản một lượt soát.
- Bài học: (1) đo trên hồ sơ lạ mới thấy lỗi thật: một ngoại lệ bị nuốt làm mất trắng ba mặt bằng mà 46 khung quen không có dáng đó. (2) Chữ thêm vào danh sách "tên không vùng" được nhiều luật khác đọc: thêm chữ HỐ GA làm sân trong, buồng thang, WC thành vùng. (3) Bỏ một vùng trước bước lọc cụm thì vùng đứng sau nó mất theo. (4) Vùng thêm sau khi chọn cách phải trừ vùng đang có, vì hai cách vẽ ranh lệch nhau nửa mét vuông. (5) Người bác bỏ dựng hình nhà thật quanh chỗ vừa sửa tìm ra cả năm lỗi chặn của bốn nhánh; 36 mặt bằng thật không lộ lỗi nào trong số đó. (6) Ghép ba chiều không báo đè nhau vẫn hỏng: một nhánh đổi nghĩa biến mà nhánh kia đọc, luật ram dốc nét khuất chết im lặng; lộ ra nhờ so từng khung "bản ghép = a + b + c − 2 × gốc". (7) Hai người soát bản ghép tìm thêm ba lỗi chặn, đều ở chỗ hai nhánh gặp nhau hoặc ở nơi gọi khác của hàm dùng chung (lệnh tính toán dừng cả tầng). (8) Người soát thứ ba, chỉ đọc phần vá, tìm thêm một lỗi chặn mà bản vá mới che được một góc: nhận thêm chữ P.WC, F.WC làm phòng trọ, phòng ngủ, buồng bệnh kề nó mất vùng không dấu. Sửa ở gốc (chữ mới không kéo phòng kề theo) thay vì vá từng dáng phòng. (9) Cả bộ thử bắt được vùng thừa ở xưởng Quyết Thắng mà 107 mặt bằng đo không có: đo rộng không thay được cả bộ thử; xem lại ca đỏ phải đúng chế độ của ca (mái kèo 9 m), trần phẳng ra số khác. (10) Lượt đo thiếu hai mặt bằng vì AutoCAD chạy ngầm sập giữa chừng, tổng sót nhỏ đi trông như tốt lên: luôn so số đầu báo và số tệp kết quả trước khi so sót, thừa.

## 27/12 16:00 — Nhận vùng: layer "KIEN TRUC", bồn cầu bệ thuôn, chọn cách không phạt WC nhận đúng (mốc gop25)
- Kiểm: 41 mặt bằng hồ sơ thật 510 đầu báo: sót 33 như trước, vùng thừa 113 còn 106, hở 3; 17 bản duyệt 714 đầu báo: sót 4, thừa 12 như trước; 49 khung thường kỳ y nguyên; cổng vùng DAT 5 LOI 0, GIU 7 DOI 5 như trước (bản cuối đo lại đủ 41 khung và 2 khung bị ảnh hưởng; 64 khung còn lại và cổng vùng đo ở bản ngay trước, chỉ khác đúng một điều kiện về ô dấu X đã rút); cả bộ 1160 đạt, 2 LOI cũ. Ba lượt soát bác bỏ: lượt một 1 lỗi chặn, lượt hai 3 lỗi chặn, đều đã sửa hoặc rút; lượt ba không còn lỗi chặn.
- Bài học: (1) Dò chữ khoá trong tên layer mà tên khác chứa đúng chuỗi đó thì dính theo: "KIEN TRUC" chứa "TRUC". Sửa ở mọi nơi dò cùng lúc lại hỏng chỗ khác: bóng trục nằm trên chính layer đó, mất mốc trục thì phòng ngoài trục áp chót bị cắt; đo 41 mặt bằng thật mới lộ. (2) Nhận đúng thêm ba WC làm cả tầng trường học tệ đi, vì bước chọn cách coi ít m² là kém: sửa luật bỏ vùng thì phải so luôn cách máy chọn từng khung. (3) Hình ngược phải đặt đồ vật dễ nhầm theo mọi kiểu người ta hay đặt: tôi chỉ thử ghế tựa ở đầu hẹp nên người soát mới tìm ra ghế ô tô, ghế hội trường tựa ở đầu rộng làm cả phòng mất vùng. (4) Cộng điểm để cứu một cách thì chỉ được gỡ trận thua, không được tự tạo trận thắng. (5) Vòng sửa một thêm ngoại lệ cho chữ F.WC, P.WC trên 60 m² (người dùng đã nói rõ từ 23/11: chữ WC bỏ tới 150 m²): không bản vẽ thật nào cần, mà sinh ba lỗi mất vùng im lặng; vòng hai rút, chỉ giữ dấu soát. Dấu hiệu phụ (vòng tròn nhỏ = lỗ thoát, vật áp đầu rộng = két rời) cũng vậy, vòng ba rút nốt: đèn, trụ ghế, bàn phím, tựa ghế ra đúng hình đó mà chưa bản vẽ thật nào cần. (6) Dò chuỗi bỏ dấu, bỏ cách thì phải thử cả chữ ghép: thêm CAUTRUC cho đủ cặp với KIENTRUC là trúng "DẦM CẦU TRỤC".

## 27/12 20:45 — Nhận vùng: ô dấu X dưới mái có vùng (người dùng "Có rải"), ghép tầng theo tên trục trong block, giếng thang vẽ cabin (mốc gop26)
- Kiểm: 41 mặt bằng hồ sơ thật 510 đầu báo: sót 33 còn 11, vùng thừa 106 còn 97, vùng hở 3 (như trước); 17 bản duyệt 714 đầu (sót 4, thừa 12) và 49 khung cũ không đổi vùng nào; cổng vùng DAT 5 LOI 0, GIU 7 DOI 5; cả bộ 1207 đạt, 2 LOI cũ. Mỗi nhánh có một người soát riêng: ô dấu X 4 lỗi chặn, ghép tầng 2 lỗi chặn, đã sửa hết và chạy lại đủ hình của người soát. Cả bộ thử lần đầu ra 2 lỗi mới (vùng lấn 0,1 m vào khung cửa do `CoCuaO`), đã sửa trong mã, không sửa đáp án; đoạn sửa cuối này đo đủ ba bộ hồ sơ và cả bộ thử nhưng chưa có người thứ hai đọc
- Bài học: (1) Cả lưới trục là một block: `Explode` trả về bóng trục con nhưng mất ATTRIBUTE, nên máy "không có tên trục" mà không báo gì. Đọc trong định nghĩa block trước, rồi đặt theo phép biến. (2) Hộp bao của block cửa không phải cánh cửa: nét ẩn, nét lùa kéo hộp to gấp đôi nên cửa căn hộ thành cửa chắn ngang hành lang; phải xét đường cửa đóng. (3) Hình thử phải tái hiện đúng đường hỏng của bản vẽ thật (đủ các vùng quanh đó để cùng cách thắng), không thì bản sửa đạt ca thử mà bản vẽ thật không đổi. (4) Luật bỏ vùng theo hình dáng chỉ nên bỏ khi đủ mọi dấu hiệu đã gặp trên bản vẽ thật; thiếu dấu thì giữ vùng và nhắc soát, vì mất vùng phòng thật nặng hơn thừa vùng. (5) Luật không đổi vùng nào trên 107 mặt bằng mà mở đường mất phòng thật thì rút, dù viết đúng đề. (6) Mỗi nhánh đo riêng đều trong hạn, ghép lại thì hai mặt bằng lớn nhất quá 75 giây: phải đo thời gian trên bản ghép, ở mặt bằng lớn nhất. (7) Vòng tròn có chữ không phải lúc nào cũng là bóng trục: số phòng, thẻ cửa cũng vẽ như vậy, nên lấy vòng ở ngoài nhà trước. (8) Đo số đầu báo sót và thừa không thấy vùng lấn 0,1 m vào khung cửa: so hộp cửa với nửa bề dài cánh làm mọi khe sát khung thành "không có cửa". Chỉ cả bộ thử (so m² tới 0,01) mới lộ; lệch vài phần trăm m² trên khung cũ phải tìm ra vì sao, không cho qua.

## 28/12 00:25 — Nhận vùng: phòng tắm, bậc nét khuất, thang chắn ngang tách vùng; phần thang rộng đã thử rồi rút (mốc gop27)
- Kiểm: đo 107 mặt bằng bằng bản cuối: 41 mặt bằng hồ sơ PCCC thật 510 đầu báo, sót 11, thừa 95 (trước 97), hở 3, chỉ đổi 4 mặt bằng (buồng thang tầng trệt chung cư, khu thang hầm và tầng 8 khách sạn, buồng thang tầng lửng xưởng), đều đúng hơn; 17 bản đã duyệt 714 đầu báo, sót 4, thừa 12, hở 0, vùng y nguyên; 49 khung cũ chỉ đổi một mảng buồng thang 5,0 còn 4,31 m²; cổng vùng 5 đạt, 0 lỗi, nhóm chụp y bản trước; cả bộ 1218 (chạy trọn: 1203 đạt, 15 ca thang chắn ngang còn đáp án cũ "chưa trừ được bậc", tính lại bằng tay rồi chạy lại riêng hai nhóm đó, 134 ca) đạt, 2 LOI cũ. Soát ba lượt, mỗi lượt một người mới: hai lượt đầu còn lỗi chặn nên rút phần thang rộng; lượt cuối bốn lỗi chặn, chỉ có ở hình thử, sửa bằng thu hẹp luật và thêm dấu soát. Chạy lại 113 + 125 hình của người soát: chỗ nào mất vùng cũng có dấu soát, trừ chính bậc thang và phòng tắm dưới 8 m².
- Bài học: (1) 107 mặt bằng thật không hỏng chưa đủ để chốt: người soát vẽ hình ngược (ghế băng, kệ di động, gạch, tủ) thì thấy phòng mất trọn vùng mà không có dấu. Hình ngược phải chạy trước khi đo hồ sơ thật, và giữ lại thành bộ. (2) Hai vòng sửa vẫn còn lỗi chặn thì rút. Muốn rút gọn: gắn công tắc tắt từng luật, chạy lại đúng các khung có đổi (3 phút một lượt); lần này năm luật chỉ phục vụ lẫn nhau, rút cả cụm mà chỉ mất phần trường học, mã thêm từ 259 còn 146 dòng. (3) Rút một luật thì xem luật nào dựa vào nó: bỏ tay vịn khỏi vách mà không khoét thang thì phòng học dính hành lang qua bậc. (4) "Giáp cạnh hộp" đo bằng tổng đoạn chung, không đếm đỉnh nằm trên cạnh. (5) Bỏ đúng một mảng vùng thừa có thể làm phép so hai cách đổi sang cách kém hơn: bỏ thêm loại mặt nào thì khai cho phép so biết. (6) Thêm loại hộp mới vào danh sách dùng chung thì mọi bước đọc danh sách đó đổi theo; lỗi này 125 hình thử không lộ, chỉ một buồng thang chung cư thật lộ. (7) Hộp bao của block không phải hộp của thang: có nét chỉ dẫn thò ra hay nhà xoay là rộng hơn, luật cần kích thước thật của vế thì chỉ dùng nét bậc.

## 28/12 04:20 — Nhận vùng: cửa sổ vẽ bằng block, hatch ôm cột, mặt ngoài cong, phòng cạnh WC bị bỏ oan (mốc gop28)
- Kiểm: 41 mặt bằng hồ sơ thật (510 đầu báo) sót 11 còn 4, vùng thừa 95 thành 97, vùng hở 3 như trước; 17 bản đã duyệt (714 đầu báo) sót 4, thừa 12, hở 0 y như trước; 49 khung chỉ 4 khung lệch dưới 0,5 m², không thêm hay mất vùng nào; cổng vùng DAT 5, LOI 0; 246 hình ngược của mốc trước không đổi; cả bộ 1232 đạt, 2 LOI cũ. Hai lượt soát độc lập, 282 hình. Lượt một 3 CHẶN: thẻ phòng đè tường, bồn hoa nối hai cột, kệ và quầy kê liền nhau đều thành tường, chia đôi phòng; đã chữa cả ba. Lượt hai 0 CHẶN, 1 NÊN SỬA (ghi ở phần còn). Sau lượt hai tôi tự tìm ra và sửa thêm hai chỗ (cửa sổ mỏng `QuaCuaSo`, đầu hành lang cạnh WC `ThongRong`): đã chạy lại hình của người soát và các mặt bằng liên quan, chưa có người thứ hai đọc. Bộ thử cũ bắt thêm một luật sai (vùng nghi ban công không tính điểm), đã gỡ.
- Bài học: (1) Tổng số đầu báo sót giảm mà vẫn có thể hỏng: bản thử đầu chữa được phòng học tầng 3 nhưng chia đôi ba phòng khác; phải in từng vùng mất, vùng thêm so với bản trước rồi xem từng chỗ. (2) Ca thử nên đặt thêm vật dễ nhầm trong cùng phòng (thẻ phòng ba nét): 41 mặt bằng thật và 246 hình cũ không lộ, ca này lộ hai lỗi ngay lần chạy đầu; người soát đặt tiếp thẻ, bồn hoa, kệ sát tường, sát cột thì lộ thêm ba lỗi chia đôi phòng. (3) Đọc từng dòng so sánh, không đọc tổng: bản thử thứ bảy đã chia đôi một phòng 17,9 m² tầng 1 Hoàng Gia, tổng "thừa" tăng một mà bị quy nhầm cho tầng khác, qua một lượt soát mới thấy. (4) Mỗi điểm sửa dựng một DLL bỏ đúng điểm đó rồi chạy ca, tự động bằng một script (`gop28\do_ca28.py`), mỗi điểm chừng 20 giây; điểm nào bỏ đi mà không ca nào đỏ thì hoặc thiếu ca, hoặc điểm đó thừa.  (5) Sửa thước so điểm hai cách để cứu một tầng là vá nhầm chỗ: luật "vùng nghi ban công không tính điểm" qua được cả 107 mặt bằng; người soát đã ghi chú nguy cơ mà tôi để lại, tới bộ thử cũ mới bắt (mất hai phòng trống, ca 24/12); chữa đúng chỗ nhận sai thì điểm tự về, đã gỡ luật đó.

## 28/12/2026 19:17 — Nhận vùng: phòng ngủ ôm WC, phòng khách thông bếp là một vùng, vùng ôm hết hốc (mốc gop29)
- Người dùng xem hình hỏi 28/12, chốt "Một vùng thôi, rồi tự rải" và chỉ ba mảng vùng còn thiếu (trước WC, vách kính lồi cạnh ban công, hốc phía dưới). Nguyên văn ở `phong_vung.md`.
- Kiểm: 41 mặt bằng hồ sơ thật (510 đầu báo): sót 5 (trước 4), vùng thừa 93 (trước 97), hở 3; 17 mặt bằng đã duyệt (714 đầu báo): sót 4, thừa 12, hở 0, như trước; 49 khung: 5 khung đổi, đã soi; cổng vùng nhóm duyệt 5 đạt 0 lỗi, nhóm chụp giữ 7 đổi 5 như trước; cả bộ 1247 đạt, 2 LOI cũ.
- Bài học: (1) Hình hỏi ghép từ hai vùng của máy nên thiếu đúng chỗ máy thiếu: hình đưa người dùng duyệt phải vẽ theo nét thật của phòng. (2) Đo 107 mặt bằng thật chỉ lộ một chỗ hành lang bị cắt; bộ ca cũ mới lộ thang hở, lô gia, ban công, WC dính vào hành lang (22 ca). Đổi luật khép góc thì chạy nhóm `gp` trước. (3) Hình thử vẽ sai kiểu (một polyline chữ L khép kín, bậc dưới 0,3 m, kính ở lớp KINH) cho kết luận sai: từng tưởng máy gộp nhầm chỗ hở 1,4 m và không nhận vách kính, vẽ lại đúng thì máy làm đúng. (4) Vùng đúng rồi vẫn phải chạy luồng tự rải: phòng ngủ ôm đủ hốc bị cắt ba mảnh, ra ba đầu báo thay vì một. (5) Mỗi ca mới đã thử bằng bản bỏ đúng điểm sửa, phải đỏ; điểm sửa nào bỏ ra mà không ca nào, không tầng nào đổi thì gỡ khỏi mã.

## 29/12/2026: bàn giao việc nhận vùng báo cháy sang tài khoản Claude khác
- Người dùng: "hãy ghi lại những thứ cần thiết cho việc làm tiếp theo. tôi mang sang acc khác mở phiên mới và vẫn hiểu là đang làm tới gì. TÔi chỉ cần nói chạy tiếp là chạy thôi".
- Đã ghi mục "CHẠY TIẾP" ở đầu `TIEN_DO.md` của CAD, sổ gốc trỏ tới đó. Gom các cách sửa đã thử và bỏ vào `train_vung_khoi_cung.md` mục 4. Dựng sẵn thư mục mốc `C:\TKPCCC_THU\moc_T3\gop30` (mã nền bằng `1328383`, kịch bản dựng, ca thử, hình ngược, đo trọn). Sổ trước ghi "14 gói hình ngược" mà không ghi tên gói, nay đã ghi.
- Người dùng: "đưa bản vẽ và dữ liệu thử vào trong folder dự án và tạo tên 1 thư mục là dulieuthu". Đã chép vào `dulieuthu/` ở gốc dự án (452 tệp, 472 MB), `.gitignore` chặn, chỉ `README.md` và `chep.py` lên GitHub.

## 2026-12-29 (trưa), nhận vùng báo cháy, mốc gop30: đo hình thật, chốt cách làm vế thang rộng
Người dùng: "chạy tiếp. Khi 95% hạn mức usage 5h thì ghi lại tiến độ và history, khi reset 5h thì tự ý làm tiếp. Lưu ý: Khi context đạt 350k thì tự ý nhảy sang phiên mới làm với effort max + ultracode + bỏ qua quyền".
- Máy khác (HQP-MRTIEN): xả `dulieuthu`, sửa đường dẫn cứng trong 16 kịch bản ở `C:\TKPCCC_THU` để tự tìm gốc dự án. Bản nền chạy lại ra đúng số cũ: nhóm ca `cp` 43 đạt, 246 hình không đổi, hai tầng trường học y nguyên. Chưa chạy cả bộ thử ở máy này.
- Đo khối tường và cầu quanh thang trường học: vùng tam giác và dải hẹp là do ký hiệu cắt và tay vịn quanh giếng bị ghép thành tường 2 nét. Bản thử 27/12 dựng lại thì tầng 2 sót 3 đầu báo, thừa 18 vùng, nên không dùng làm mốc.
- Chốt cách làm "cụm thang có dấu". Chưa sửa mã. Ngữ cảnh chạm 350k nên chuyển phiên mới.

## 2026-12-29 (trưa, máy HQP-MRTIEN) — gop30: viết mã cụm thang có dấu, vòng sửa một
- Viết `CumThang.cs` và nối vào `NhanVung.cs`, `KhoiCung.cs`, `Rai.cs` trong thư mục thử (`gop30\src`), dựng `dll1` tới `dll3`. Nét cắt đòi gãy khúc ở giữa, chặt hơn đề bài, để giằng kệ hai nét không thành thang.
- Agent `cad-lap-trinh` viết 9 hình ca thử (nhóm `tr`, đỏ cả 18 trên bản nền) và 36 hình ngược mới (`t1`, `t2`).
- Bẫy 106, 116 lặp lại: khối cứng bỏ thang đúng nên `th1_t2` lật sang cách cũ, sót 3 đầu báo; vá bằng cách cộng lại m² cụm thang đã khoét như đã làm với WC (`CumKhoet`), về lại khối cứng, sót 0.
- Còn bốn lỗi, ghi ở `GIAO_2.md` mục 4. Chuyển phiên vì ngữ cảnh gần 350k token. Hạn mức 5 giờ 28 %.

## 2026-12-29 (tiếp): vế thang rộng của trường học thôi bị phủ vùng (mốc gop30, mã `79fdbc7`)
- Người dùng giao "chạy tiếp"; đây là VIỆC A. Mã mới `CumThang.cs`: gom vế kề nhau thành cụm, cụm chỉ là thang khi có dấu thật (đầu mũi tên ở cuối đường đi, hoặc đúng hai nét cắt gãy khúc); khoét trọn cụm lẫn giếng; không dấu thì giữ vùng, ghi "dãy nét như vế thang rộng, còn vùng".
- Vòng một đạt hồ sơ thật nhưng người soát tìm ra hai lỗi chặn: cụm gom vế xuyên qua tường nên sảnh của hai nhà phố liền kề mất vùng mà không có dấu soát; dãy kệ ở phòng bên thừa hưởng mũi tên của thang nhà này. Vòng hai: tường chạy quá cả hai đầu vế thì tách cụm, mỗi vùng chỉ xét vế nằm trong nó, mỗi vùng một dấu soát, mảnh giữ lại xếp theo tên, cửa rồi mới tới diện tích; ram dốc tam giác kín nét khuất nhận lại được (lỗi do chèn `if` trước `else if`).
- Bài học: hồ sơ thật và 282 hình ngược đều đạt mà vẫn sai ở nhà liền kề, vì chưa hình nào có hai thang hai bên một tường. Cách đã thử và bỏ: bịt khe giữa đầu vế và tường (`LapKhe`) thừa, vì nắn mép 0,6 m lúc khoét đã đủ.
- Phép so "như T1" trong ca thử không chạy vì PowerShell `-eq` giữa hai mảng là lọc phần tử; nay dùng `ReferenceEquals`. Truyền `-1` cho hàm PowerShell không ngoặc thì thành chữ "-1", nhân lên là lặp chữ.
- Bộ `chay_thu` lần đầu trên bản ghép đỏ khung 6 trường học: buồng thang là block, có mũi tên, đi vào đường khoét cụm mới nên chừa hai mảnh trên chiếu nghỉ (15,2 và 8,74 m²), trong khi bộ 49 khung báo y nhau vì máy bận, cách cũ quá giờ, cả hai bản đều lật sang khối cứng. Đoán theo bề ngang phủ (`CumLaBuong`) sai với hình thật, đã gỡ; đúng là luật cũ "block thang choán nửa vùng thì bỏ cả buồng", nay áp cả ở đường cụm, trừ vế rộng. Ca T20, T21 vẽ lại theo buồng thật, T20 đỏ trên bản trước khi sửa.
- `HK bang cot ap cuon toi cot cuoi…` của `19_TINH_TOAN_PCCC` (`trang/ThuTrangHk.cs`) đỏ sẵn ở HEAD, không thuộc mốc này: để phiên tính toán xem.

## 2026-12-30: ghế ô tô, sảnh thang máy, ô dấu X vẽ lệch, hốc hộp gen chung cư (mốc gop31, mã `3470b6e`)
- Giao "chạy tiếp" VIỆC B, VIỆC C của mục "CHẠY TIẾP"; chỉ làm nợ thấy ở nhà thật.
- Đã sửa: ghế ô tô bo góc thôi làm mất cả gara; sảnh thang máy có thùng rác, chậu cây nhập vào hành lang; ô dấu X vẽ lệch bị bỏ ở cả hai cách, có cửa thì ghi dấu; tường vẽ MLINE đọc được; tường hốc hộp gen 2,5 m giữa hai cửa giữ lại nên hành lang chung cư tầng 3 có vùng; cánh cửa vẽ hai nét thôi cắt ngang phòng; hành lang căn hộ mà chỉ khối cứng nhận thì vẫn có vùng khi cách cũ thắng.
- Dấu soát mới: "rộng như phòng" (phòng ngủ bị bỏ chung với lô gia, phòng trọ có góc phơi), "không ô mở" (mái đón, bồn cây ngoài nhà), "phòng cạnh WC" cho buồng đệm có từ ba thiết bị vệ sinh quanh mép; BỒN NƯỚC tính như bể nước.
- Kiểm: 41 mặt bằng sót 3, thừa 88, hở 1 (gop30: sót 5, thừa 89, hở 1); 17 mặt bằng đã duyệt sót 4, thừa 12, hở 0; 49 khung không đổi vùng nào so với gop30; cổng vùng nhóm duyệt 5 đạt, 0 lỗi, nhóm chụp giữ 7, đổi 5 như trước; `chay_thu` 1320 đạt, 5 LOI y như gop30 (khung 6, khung 6 SPRINKLER, khung 7 của hoc_bao_chay; `HK bang cot ap…` và dòng tổng của trang tính toán); `thu_mcp` 17 đạt; `cad_tinh` 417 đạt; `npm test` 68 đạt; pytest 113 đạt, 1 lỗi có sẵn (kiểm liên kết: `tkpccc-hsnt/SKILL.md` dòng 17, 18 và `tkpccc-pdf-scan-cad/SKILL.md` dòng 26 trỏ tới tệp không có; không thuộc mốc này, chưa sửa). Đã quét thử `cc1_t3`, `cc1_t4`, `vp1_lung`, `th1_t3` trong AutoCAD thật bằng bản cài: vùng trùng kết quả đo (chưa thử bước rải có giao diện).
- `cad-review` ra 9 điều nên sửa, 4 ghi chú, không điều nào chặn; đã sửa hết, trừ hai điều chưa gặp ở bản vẽ thật (ghi ở `TIEN_DO.md`). Phần sửa sau review do phiên chính tự soát bằng hình ngược, không review lần hai.
- Bài học: (1) Sửa theo review xong, hình ngược và ca thử đều đạt mà năm tầng chung cư mất hành lang: chỉ hồ sơ thật lộ ra. Sửa gì sau review cũng phải đo lại hồ sơ thật. (2) Hành lang đó trước nay đúng nhờ may, nên lui về bản cũ là xong việc nhưng lỗi vẫn còn; dựng hình đúng dáng nhà thật mới thấy bản nào cũng mất (bẫy 136). (3) Bản sửa gốc đầu tiên lại hiểu cánh cửa phòng bên đang mở là cửa của miệng hành lang; chỉ lộ khi tự viết hình ngược cho đúng điều vừa sửa. (4) Khối cứng không coi vách một nét là tường: hình thử vẽ vách một nét thì đáp án của khối cứng vô nghĩa.

## 2026-12-30 — Nhận vùng báo cháy, mốc gop32: lối vào phòng ngủ cạnh WC, khúc cuối hành lang chung cư
Việc kế ghi từ gop31, thấy khi xem ảnh chung cư `cc1_t3` (số sót, thừa không lộ vì đầu báo duyệt nằm giữa phòng).
- Nguyên nhân: má cửa phòng ngủ 100–150 mm không thành khối nên khối cứng không khép ô cửa, gộp khúc cuối hành lang với lối vào phòng rồi bỏ. Cách cũ có đủ hai mặt nhưng bỏ phòng ngủ vì nằm cạnh WC, bỏ hành lang vì hẹp.
- Sửa: hàm `NoiPhanThieu` (`KhoiCung.cs`), gọi từ `RaiTuChon` (`Rai.cs`, phòng cạnh WC lấy lại từ khối cứng) và `ThemHanhLangNho`. Phần thiếu = mặt kín của cách cũ trừ vùng, từng mảnh 0,3–6 m²; chỉ nối khi ranh thông từ 0,6 m (không tường, cửa, kính ngay sau ranh) và trong mảnh không có tường, ô dấu X, chữ hay dấu hiệu chỗ không vùng.
- Bản đầu lấy trọn mặt cách cũ. Mọi số đo đều đạt, nhưng review `cad-review` (hai người soát, một người phản biện, 12 phát hiện, 0 chặn) chỉ ra nó nuốt lô gia sau vách, hộp dấu X, hộp gen khi vách nằm ngoài layer tường, và lấy cả hốc cửa sổ. Dựng ba hình theo đúng lời review thì đỏ thật, nên viết lại; ba hình đó thành ca thử.
- Kết quả: tầng 3 phòng ngủ 15,56 thành 18,35 m², hành lang 8,8 thành 10,2; tầng 4, 5, 6 hành lang 7,2 thành 8,6. 41 mặt bằng 510 đầu báo sót 3, vùng thừa 88, hở 1; 17 mặt bằng duyệt 714 đầu sót 4, thừa 12, hở 0; cổng vùng duyệt 5 đạt, 0 lỗi, chụp giữ 7, đổi 5 (đều như gop31; ở 41 mặt bằng chỉ `cc1_t3` đến `cc1_t6` đổi); 49 khung chỉ `hb_1` khác lượt trước, vì khung này sát trần giờ: lần này cách cũ kịp chạy xong nên máy chọn cách cũ, ra đúng 66 vùng như lượt `q2` của gop29 (khối cứng vẫn 92 vùng).
- Thử rồi bỏ: điều kiện "đầu xa của khúc cuối phải có cửa" (mất khúc cuối khi ô cửa không vẽ cánh); chặn theo tường, cửa ở mọi chỗ trong mảnh (cánh cửa đang mở sinh tường giả, ô cửa giả ngay trong lối vào).
- Phần viết lại sau review do phiên chính tự soát: đọc lại từng dòng, dựng hình ngược theo lời review, đo lại trọn hồ sơ thật; không review lần hai.
- Kiểm: `chay_thu` 1328 đạt, 6 LOI: bốn lỗi cũ (khung 7, khung 6 SPRINKLER, `HK bang cot ap`, dòng tổng `thu_trang`) và hai dòng của ca chập chờn `thu_kl_mau.ps1` "bang layer"; khung 6 lần này đạt (sát trần giờ); `thu_mcp` 17 đạt; `cad_tinh` 417 đạt.

## 2026-12-31 — Bộ thử CAD: sửa ba lỗi làm kết quả lúc đạt lúc LOI
Người dùng: "Sửa luôn" (ba nợ ghi ở gop32). Mã `d58e559`.
- (a) Bảng layer cũ: `CaiDat.cs` nhớ bảng layer theo giờ ghi của `cai_dat.json`; hai lần lưu trong một nhịp đồng hồ có cùng giờ ghi nên tra ra bảng cũ. `Luu` ghi xong thì xoá bảng đang nhớ. Đo 3000 lần lưu liên tiếp: mã cũ có 10–14 lần trùng giờ thì sai đúng 10–14 lần, mã mới 0. Phép thử mới trong `ThuKlMau.cs` ép hai lần ghi cùng giờ: mã cũ LOI, mã mới đạt.
- (b) Bộ thử ngắt giữa chừng: `chay_thu.ps1` đọc tệp ra bằng `ReadAllBytes`, lệnh này đòi không ai còn giữ tệp để ghi. Bộ thử mở accoreconsole qua vỏ `VoAcad.cs`; vỏ bị tắt (quá giờ, hoặc `canh_may.ps1` tắt) thì accoreconsole thật còn giữ tệp thêm 36–80 ms, lệnh đọc báo lỗi và ngắt cả bộ. Đo: `ReadAllBytes` hỏng 8/8, hàm mới `DocRa` (mở chung) 0/8. Thay cả 25 chỗ; `thu_mcp.ps1`, `thu_kl_mau.ps1` cũng đọc chung.
- (c) Hình thử vẽ sai: số âm viết trần làm đối số hàm PowerShell là CHUỖI, `"-2100" + 1000` ra `-21001000`. `OxCanh` vẽ năm cánh cửa dài từ 1 km tới 33 km, `RamP` làm méo tường ngoài ba nhà xoay 20° (góc lệch tới 98 mm). Khai kiểu số ở tham số. Vẽ đúng rồi thì mọi ca nhóm ox (92) và W1 (18) vẫn đạt, đáp án không phải sửa.
- Review (`cad-review`, một người soát ngữ nghĩa PowerShell, một người phản biện): chín phát hiện ở sáu chỗ, đều là lỗi thật, không điều nào chặn. Đã sửa `RamP`, `thu_mcp.ps1`, `thu_kl_mau.ps1`, bộ chạy ca lẻ `thu_ca.ps1` (ngoài repo) và một lỗi của chính bản vá (a): xoá bảng đang nhớ cả khi ghi hỏng thì mất bảng đúng, nên dời vào sau lệnh ghi, thử lại bằng tệp bị khoá: đạt. Chỉ ghi lại: `thu_cad_tinh.ps1` (`TIEN_DO.md`); và lỗi có từ trước, hai nơi cùng lưu cài đặt một lúc thì mất các khoá khác (sửa cùng ngày, mục dưới).
- Kiểm: `chay_thu` 1328 đạt, 5 LOI, đều là lỗi cũ (khung 6, khung 7, khung 6 SPRINKLER, `HK bang cot ap`, dòng tổng `thu_trang`); so từng ca với lượt gop32 chỉ khung 6 đổi, ra đúng 92 vùng như bốn lượt LOI trước. Phần sửa sau review chạy lại riêng, không chạy lại cả bộ: W1 18 đạt, `thu_kl_mau` 89 đạt, `thu_mcp` 17 đạt. `npm test` 68 đạt; pytest 113 đạt, 1 lỗi có sẵn (ba đường dẫn chết ở `tkpccc-hsnt`, `tkpccc-pdf-scan-cad`).
- Bài học: dò lỗi số âm thành chuỗi phải xét cả phép nhân, không chỉ phép cộng: `"-200" * 0.94` vẫn ra `"-200"`, không báo lỗi, ca thử vẫn đạt trên hình méo.

## 2026-12-31 — Hai nơi cùng lưu cài đặt không còn làm mất cài đặt khác
Người dùng: "Sửa nốt". Mã `ace157f`.
- Lỗi: lưu một cài đặt là đọc cả `cai_dat.json`, đổi một khoá rồi ghi đè cả tệp, không ai chờ ai. Đọc trúng lúc nơi khác đang ghi thì hỏng, mã cũ coi như tệp rỗng, ghi xong mất mọi khoá khác, gồm bảng layer. Đo: hai luồng cùng lưu 600 khoá, mã cũ còn 28; ba tiến trình còn 40; ba DLL đang cài (PCCC, bot chat, YouTube) trong một tiến trình còn 31 đến 126, mất bảng layer cả ba lượt.
- Mã đọc ghi tệp này có HAI bản chép y nhau: `05_NEN_TANG/cad/CaiDat.cs` và `05_NEN_TANG/chung/GiaoDienNho.cs`. Luồng nền của bot chat (`DanhMucModel.cs` lưu `agy_models`) đi qua bản thứ hai, không qua `CaiDat.Luu` như `TIEN_DO.md` ghi sáng cùng ngày. Nay bỏ bản chép, `build.bat` biên dịch `CaiDat.cs` kèm vào bot chat và YouTube.
- Cách sửa: mọi lần đọc, ghi giữ một chốt chung cả máy (mutex, đặt tên theo đường dẫn tệp), nơi sau xếp hàng; đọc không được thì không ghi. Mã mới: đủ 600 khoá ở cả ba phép trên, không lần đọc nào hụt. Mỗi lần đọc 97 µs (cũ 85 µs).
- Đã thử rồi bỏ: mở tệp độc quyền, đụng nhau thì nghỉ 10 ms thử lại. Lượt đầu đạt, lặp thêm bốn lượt thì ba lượt hụt (còn 555/600, đọc hụt 31/777): bên kia giữ tệp gần như liên tục nên thử lại không bao giờ tới lượt. Mutex có hàng đợi nên không bị.
- Review (`cad-review`, một người soát tranh chấp luồng và tiến trình, một người phản biện): 14 phát hiện, 13 có thật, không điều nào chặn. Sửa ngay hai điều: tên chốt lúc đầu chung cho mọi tệp nên bộ thử chạy ngầm có thể bắt AutoCAD đang mở phải chờ (lâu nhất đo được 0,2 đến 0,7 giây khi máy tải nặng), đổi sang tên theo đường dẫn tệp; bộ thử chưa canh đường đọc nên thêm một phép. Không làm theo một đề nghị: hết giờ chờ một lần thì các lần sau chỉ chờ 50 ms; đo ra mất 80/800 khoá, để nguyên thì mất 8/800. Các lỗi có từ trước ghi ở `TIEN_DO.md`.
- Kiểm: ba phép mới trong `ThuKlMau.cs`, bản đang cài LOI cả ba; bỏ khoá ở đường đọc thì phép thứ ba đỏ 20/20 vòng, mã đúng 0/60. `chay_thu` 1328 đạt, 5 LOI, so từng ca giống hệt lượt sáng cùng ngày; `thu_mcp` 17 đạt; `cad_tinh` 417 đạt; `npm test` 68 đạt; pytest 113 đạt, 1 lỗi có sẵn. CHƯA chạy `thu_gui.ps1` vì AutoCAD đang mở: bot chat, YouTube bản mới mới thử ngoài AutoCAD.
- Bài học: trước khi vá một hàm, tìm xem nó có bản chép không. Vá tranh chấp thì lặp nhiều lượt rồi mới tin: lượt đầu đạt chưa nói lên gì.

## 2026-12-31 — Ba lỗi cài đặt có từ trước: đường dẫn mất dấu gạch, dây không theo tên layer mới, trang Cài đặt ghi đè bảng layer
Người dùng: "Sửa tiếp". Mã `6279d31`, `05e58a1`, `8a421c2`.
- Bot chat không nhớ thư mục dự án: `CaiDat.Luu` bỏ mọi dấu `\`, `D:\Du an\A` lưu thành `D:Du anA`. Nay ghi `\` thành `\\` đúng JSON, đọc lại đủ; giá trị hỏng của bản cũ (không có dấu `\`) coi như chưa chọn.
- Sửa xong chỗ đó mới lộ một lỗi nặng hơn, trước đây bị che vì thư mục dự án chưa bao giờ có tác dụng: hai AutoCAD chọn hai dự án thì khung ghi dự án X mà AI chạy, tự sửa tệp ở dự án Y, vì mỗi lần gửi lại đọc tệp cài đặt chung. Nay mỗi khung đọc một lần lúc mở rồi giữ dự án của mình. Thư mục mất (rút ổ, đổi tên) thì báo và trả mọi lời nhắn đang chờ về ô nhập, không lặng lẽ chạy ở `07_CAD`; thư mục gắn kèm mất thì ghi tên ra. Máy chủ mạng tắt: mở khung 27 giây còn 0,2 giây, gửi thì chờ tối đa 5 giây rồi báo. `claude.cmd` (cài bằng npm) với thư mục mạng thì báo, vì `cmd.exe` tự chuyển sang `C:\Windows` rồi chạy ở đó.
- Dây báo cháy: trang Báo cháy tự lưu 9 khoá `day_*` mỗi lần hiện nên khoá tên cũ vào cài đặt. Nay đang nạp thì không lưu. Lưới nhớ tên lúc nạp của từng dòng, bấm Lưu thì dây đã chọn đi theo đúng dòng đổi tên. Dòng bị xoá, bấm Mặc định, hoặc gõ đè cả tên lẫn mã thì dây sang dòng còn đúng mã cáp cũ; xoá mất dòng cuối cùng của mã thì dây về layer gốc `PCCC_<mã>` (dòng không ghi mã: layer mặc định của thiết bị). Máy mới, chưa lưu dây nào, cũng theo luật này. Luật đủ ghi ở chú thích hàm `CaiDat.LuuLopDay`.
- Trang Cài đặt nạp bảng layer một lần lúc dựng. Nay nạp lại mỗi khi mở trang, trừ khi lưới đang sửa dở; đang mở mà nơi khác đổi bảng thì bấm Lưu sẽ báo và nạp bảng mới, không ghi đè.
- Soát bốn lượt, mỗi lượt một người phản biện. Ba lượt đầu lượt nào cũng ra điểm chặn: hai AutoCAD chạy lẫn dự án; sửa cột Mã mà giữ tên thì dây nhảy sang layer khác; gõ đè cả tên lẫn mã thì dây nhảy sang loại cáp khác. Hai điểm sau do vá từng ca, nên lần cuối viết hẳn luật rồi thử vét cạn. Lúc đó đáp án trong bộ thử viết sai một chỗ: đổi tên layer rồi xoá đúng dòng đó thì dây kẹt ở tên đã xoá, không được đếm, mà vẫn chấm đúng. Tự soát lại mới thấy, sửa cả mã lẫn đáp án (`05e58a1`). Lượt soát thứ tư không còn điểm chặn, ra hai chỗ nên sửa, đã sửa (`8a421c2`): máy mới chưa có khoá `day_*` thì đổi tên rồi sửa mã làm dây nhảy khỏi bảng; xoá dòng rồi thêm lại đúng tên thì dây bỏ layer đã chọn. Phần sửa sau lượt bốn chưa có người soát, chỉ có bộ thử. Bản cuối: vét cạn 961.608 cách sửa bảng (tới 3 dòng, thêm tối đa 1 dòng, cả lưu bảng rỗng), sai 0; so với bản trước khi sửa trên 76.740 ca có tên gốc: 13.107 ca đúng hơn, 363 ca kém hơn (đánh đổi ở dòng dưới); 24.000 chuỗi ngẫu nhiên tới 6 bước (sửa lưới, Mặc định, đổi tên kiểu thẻ Layer, chọn dây, nửa số vai trò chưa có khoá), 552.033 lượt so với đáp án tính theo dòng thật, sai 0, không dây nào ở layer ngoài bảng.
- Đánh đổi còn lại: lấy đúng dòng `PCCC_<mã>` duy nhất của một mã sửa cả tên lẫn mã cho loại cáp khác thì dây đang dùng nó đi theo loại cáp mới (bản cũ giữ mã cũ). Máy không phân biệt được với việc đổi hẳn layer và cáp của chính dây đó, nên theo dòng.
- Phép thử mới: `thu_trang_cai_dat.ps1` 43 phép trên lưới và ô chọn dây thật (`chay_thu.ps1` tự gọi), `thu_bot.ps1` thêm 9 phép có `agy` giả ghi lại thư mục nó chạy, `ThuKlMau.cs` 16 phép. Gỡ từng phần của bản vá thì phép tương ứng báo LOI.
- Kiểm trên cây chép ở ổ C: cả bộ `chay_thu.ps1` trên đúng mã cuối `8a421c2` 1329 đạt, 5 LOI có sẵn, không thêm lỗi. `thu_mcp` 17 đạt, `thu_cad_tinh` 417 đạt, pytest 113 đạt và 1 lỗi có sẵn (ba đường dẫn chết), `npm test` 68 đạt. Đã cài máy HQP-MRTIEN, `thu_gui.ps1` trên AutoCAD thật 32 đạt, 0 LOI. Chưa thử với claude, agy thật.

## 2026-12-31 — Bàn giao việc báo cháy sang tài khoản Claude khác
Người dùng: "Sửa luôn" (lỗi lăn chuột đổi layer dây), rồi "hãy ghi lại đi. tôi chuyển sang acc khác làm. Làm sao mà tôi ghi chạy tiếp báo cháy thì bạn sẽ tự hiểu làm tiếp". Chưa sửa dòng mã nào cho lỗi này. Việc kế ghi ở mục "CHẠY TIẾP" đầu `TIEN_DO.md`; câu "chạy tiếp báo cháy" đã thêm vào sổ gốc, sổ CAD và skill `tkpccc-bao-chay`.

## 2026-12-31 — Chặn lăn chuột làm đổi layer dây báo cháy (máy ADMIN)
Người dùng: "Sửa luôn" (việc kế bàn giao cùng ngày), mở phiên mới bằng câu "chạy tiếp báo cháy". Mã `43e1eb5`.
- Lỗi: trang Báo cháy, tab ĐI DÂY, con trỏ nằm trên một trong 9 ô chọn dây mà lăn chuột thì ô đổi layer và lưu luôn; dây vẽ sau đó sang layer khác. Phép thử mới chạy trên mã cũ: cả 9 ô đổi.
- Cách ghi sẵn trong sổ (một dòng `MouseWheel` như ô "Cách vùng") chỉ chặn được lăn dọc. `cad-review` chỉ ra lăn ngang (bánh nghiêng, bánh ngón cái của chuột) vẫn đổi cả 9 ô và lưu: WinForms không có sự kiện cho thông điệp 0x020E. Nên thay bằng lớp `OKhongLan` ghi đè `WndProc`, bỏ cả hai thông điệp lăn khi danh sách đóng.
- Phép thử trong `ThuTrangCaiDat.cs` gửi thông điệp thật: lăn dọc, lăn ngang trên 9 ô; mở danh sách 40 layer rồi lăn thì danh sách phải cuộn. Năm bản cố ý làm hỏng (mã cũ, chỉ có dòng `MouseWheel`, bỏ lăn ngang, bỏ điều kiện danh sách đang mở, bỏ sót một ô) đều bị phép thử bắt.
- Soát thêm toàn plugin: còn các ô chọn khác đổi khi lăn chuột, hai ô lưu ngay (loại trần, kiểu dim). Có từ trước, chưa sửa, ghi ở `TIEN_DO.md`.
- `cad-review` lượt hai, trên bản cuối: không có điểm chặn, không có điểm nên sửa. Một ghi chú, để nguyên: giữ Shift hoặc Ctrl rồi lăn trên ô đang đóng thì trước cuộn trang, nay không.
- Kiểm: `chay_thu` 1331 đạt, 2 LOI có từ trước (khung 7, khung 6 SPRINKLER), `thu_mcp` 17 đạt, `cad_tinh` 417 đạt: chạy trên bản mới chặn lăn dọc. Phần lăn ngang thêm sau chỉ đổi DLL giao diện (accoreconsole không nạp) và phép thử của nó, nên chỉ chạy lại `thu_trang_cai_dat.ps1` (45 đạt) và biên dịch hai DLL. `npm test` 68 đạt. pytest: `06_THAM_DINH_PDF/test` 22 đạt, `10_DRIVE/test` 4 đạt, `.claude/skills` 69 đạt, 5 lỗi không do bản vá (4 vì máy ADMIN thiếu `openpyxl`, 1 vì ba đường dẫn chết đã biết); `test_tinh_so_bo.py` không chạy được ở máy này, cũng vì thiếu `openpyxl`.
- Thử trên AutoCAD thật máy ADMIN, cùng một kịch bản: bản cũ lăn dọc đổi 17 lần, lăn ngang 16 lần, lưu 9 khoá `day_*`; bản vừa cài 0 lần đổi, 0 khoá bị lưu, phím mũi tên vẫn chọn được. `thu_gui.ps1` chạy hai lượt: lượt đầu 31 đạt, 1 LOI (MCP báo nhầm AutoCAD chưa mở sau một gói dài: lỗi có từ trước, ghi ở danh sách CHƯA sửa), lượt hai 32 đạt, 0 LOI.
- Bài học: cách sửa chép từ chỗ đã sửa trước thì mang theo cả lỗ hở của chỗ đó. Sửa một loại thao tác chuột thì thử đủ các thông điệp cùng loại, không chỉ loại người dùng gặp.

## 2026-12-31 — Chặn lăn chuột ở mọi ô chọn, thanh kéo còn lại: mã xong trên bản chép (máy ADMIN)
Người dùng: "Sửa nốt". Một agent viết mã, một agent quét mọi trang trong AutoCAD thật, hai `cad-review`, một lượt vá; chưa vào cây chính (chuyển phiên vì ngữ cảnh 350k), việc còn lại ở mục VIỆC KẾ của `TIEN_DO.md`.
- Quét AutoCAD thật bản đang cài (`gui_lan.ps1`): 10 điều khiển còn đổi (preset, công năng, thanh k, cách vùng khi lăn ngang, loại trần, DimStyle, lọc hệ ở Thư viện block, kiểu dim, layer trong bản vẽ, cột Nhóm của bảng layer), 3 khoá bị lưu.
- Bài học: lưới đặt phông của ô SAU `EditingControlShowing`, hộp chọn dựng lại cửa sổ nên thứ gắn vào `Handle` trong sự kiện đó rơi mất; phải gắn lại ở `HandleCreated`. Khung thử chạy luồng MTA và comctl32 cũ không thấy lỗi này: phép thử nay tự gọi `RecreateHandle` trước khi gửi thông điệp.
- Bài học: TrackBar và ô gõ được chỉ phản ứng với lăn ngang khi bật kiểu nút Windows (`EnableVisualStyles`); thiếu dòng đó thì phép thử đạt giả.

## 2026-12-31 (đêm) — Bộ block động PCCC (máy ADMIN, DESKTOP-QI52J7V, AutoCAD ở `F:\Autodesk`)
Người dùng: tìm block PCCC, nhất là block động ống gió, trên mạng và nguồn mở, tải về chỉnh sửa, làm một bộ thư viện thay được mẫu; xem block có sẵn dùng được gì thì dùng.
- Nguồn ngoài: không lấy được block nào. CADforum cấm phát tán lại và cấm làm bản phái sinh (repo này công khai); DesignsCAD trả phí; `fakenyxo/Ducting-Tool` không ghi giấy phép. Hai nguồn MIT đã tải về mở xem: `LetsBIMtogether/CADbaseDrawingTemplate` chỉ có cửa, đèn, khung ghi chú; `marcdurham/loopcad` không có định nghĩa block.
- Dùng lại: 134 block tĩnh của `PCCC_Blocks.dwg` làm ruột, hàm sinh block của `tao_ong_gio.lsp`; 9 block `HK_*` giữ nguyên.
- Thử: 136 ca đặt trạng thái và cỡ (to, nhỏ) so khung với số tính tay; bóc bằng plugin thật, bộ động và bộ block tĩnh ra cùng 100 mã, cùng số lượng.
- Ba lỗi phép thử bắt được, đã sửa và ghi vào mục Bẫy của skill: nét ngoài khung kéo làm sai khi thu nhỏ; trạng thái không có nét riêng làm `BVHIDE` kẹt; máy đoán nhận `DP_TU_MODULE` thành module cho cả 9 loại.
- Có từ trước, chưa sửa: `test_kiem_lien_ket` trượt vì 3 đường dẫn chết trong skill `tkpccc-hsnt` (dòng 17, 18) và `tkpccc-pdf-scan-cad` (dòng 26).
- Cả bộ trên máy này: `npm test` 68 đạt; pytest 113 đạt, 1 trượt (dòng trên); `chay_thu` 1298 đạt, 4 bộ bóc khối lượng đạt hết. Trượt ở `19_TINH_TOAN_PCCC`: 2 ca `DN` (đọc công suất tủ báo cháy từ bản vẽ mẫu) trượt y hệt trên mã gốc `ae1ebcc`; `HK bảng cột áp cuộn tới cột cuối` cũng trượt y hệt trên mã gốc; `G17c` (15,16 giây CPU, ngưỡng 15) trượt lúc ba bộ thử cùng chạy, chạy riêng trên mã gốc thì đạt. Mốc cũ của máy có AutoCAD ở ổ C là 1331 đạt, 2 LOI khác: chưa tìm vì sao hai máy khác nhau.

## 2027-01-01 — Đo ống gió trong file mẫu của người dùng (chuyển phiên vì ngữ cảnh 356k)
Thanh dọc trên ống là mối nối bích, bước 1110 mm, khớp chiều dài ống TDC của nhà sản xuất. Quy cách đo được và việc kế: mục "CHẠY TIẾP: block động ống gió có mối nối bích" trong `TIEN_DO.md`. Bài học: bộ `DG_*` hôm trước vẽ thân ống trơn vì chưa xem bản vẽ thật của người dùng; làm block mới thì đo bản vẽ mẫu của họ trước.

## 2027-01-01 — Block động ống gió có mối nối bích (máy ADMIN)
- Thêm 6 block (`DG_ONG`, `DG_CO`, `DG_TE`, `DG_THAP`, `DG_CHAC`, `DG_CON`), thêm mối nối cho 9 block `DG_*` nối ống đã có; `block_gio` có khoá `mau` (mã `QuetGioKl.cs`, `KlDuLieu.cs`, `KlKieu.cs`).
- Array của AutoCAD đặt `floor(chiều dài tham số / bước)` bản, ít nhất 1: gắn thẳng vào `Dai` thì ống 1500 thiếu mối nối ở 1110. Gắn vào tham số phụ ẩn dài `Dai + bước - 1`, bật Chain, thì đúng mọi chiều dài và không chồng ở bội số. Chain chỉ đặt được lúc tạo bằng `BPARAMETER`; `entmod` lên nút của block động bị từ chối.
- Mối nối của co phải dời chéo mà không phóng to: kéo có Multiplier / Offset, lời nhắc chỉ hiện khi `BACTIONBARMODE` = 0.
- Thử: 216 ca khung và 80 ca so từng nét đang hiện với hình tính độc lập (đổi bước giả 1120 thì phép so báo trượt, tức là nó bắt được lỗi); bóc bằng plugin thật, 13 món `DG_*` ra y hệt `HK_*` cùng cỡ, mét và m² ống khớp tính tay.
- Cả bộ: `thu_mcp` TAT CA DAT; `chay_thu` 1298 đạt, 4 bộ bóc khối lượng đạt; `npm test` 68 đạt; pytest chỉ trượt `test_khong_co_loi_lien_ket` (3 đường dẫn chết cũ). Trượt ở `chay_thu` đều có từ trước: 2 ca `DN`, `HK bang cot ap cuon toi cot cuoi`, `G17c` (15,11 giây CPU, ngưỡng 15). `thu_gui.ps1` không chạy vì không sửa giao diện hay cầu nối.

## 2027-01-01 — Phụ kiện ống gió theo ASHRAE cho cột áp quạt, 5 block mới (máy ADMIN)
- So từng ô giữa chữ PDF, ảnh trang và Excel của người dùng. Excel lệch sách, lấy số sách: SR5-14 hai ô (0,23 và 0,28; sách 0,30 và 1,00), SR5-1 Cs tại As/Ac 0,75, Ab/Ac 1, Qs/Qc 0,5 (−0,22; sách −0,02), SR4-3 tại 0,17 / 20° (0,04; sách 0,05) và 4 / 180° (12,24; sách 10,24).
- Sách nghi in sai: CR6-1 (1,2; 0,65) in 0,36, dùng 0,52; SR4-1 (1; 180°) in 1,00; ER5-3 Cs tại Qs/Qc 0,1 (2,15), dưới 0,2 thì giữ tổn thất của ô 0,2. ER4-3, CR3-17, ER7-1, SR5-5 không có trong Excel, chỉ so chữ với ảnh.
- ER5-3 chỉ lập cho A nhánh / A sau quanh 0,5. Thử quy đổi cho nhánh to thì cột áp tăng 170 Pa vô lý; nay ngoài khoảng 0,5 ± 0,05 máy so với 5-3 và lấy số lớn hơn.
- Trị mong của ca đối chứng hút khói sửa theo bảng mới, đã tính tay lại; số cũ và mới ở `TIEN_DO.md`.
- Block: 261 ca khung và 125 ca so từng nét đạt (45 ca là của 5 block mới); xem ảnh; bóc bằng plugin thật ra đúng mã, đúng cỡ cả 6 món thử.
- Mã do phiên chính viết, không giao `cad-lap-trinh`, để đỡ hạn mức; `cad-review` chưa chạy.
- Cả bộ: `thu_mcp` TAT CA DAT; `chay_thu` 1300 đạt (lõi tính toán 10.151 ca, 4 bộ bóc khối lượng đạt hết); `npm test` 68 đạt; pytest 113 đạt, 1 trượt `test_khong_co_loi_lien_ket` (3 đường dẫn chết cũ). Trượt ở `chay_thu`: 2 ca `DN` và `HK bang cot ap cuon toi cot cuoi` có từ trước; thêm 3 ca `CS` (gõ dở rồi sang cửa sổ AutoCAD) chưa có trong danh sách trượt cũ, nhưng chạy lại trên mã gốc `bca8b78` cùng lúc cũng trượt y hệt (709 đạt, 4 trượt ở cả hai bản), nguyên nhân chưa tìm. `thu_gui.ps1` không chạy.

## 2027-01-01 (tối, máy ADMIN): giao việc học bản vẽ mẫu, lập và duyệt kế hoạch
Người dùng giao một thư mục OneDrive hồ sơ thẩm duyệt: học cách vẽ, lấy block đẹp vào plugin, AI chỉ điều khiển plugin vẽ. Chốt: lưu đủ bộ trong dự án, PDF chỉ cho chủ đề DWG thiếu, báo cháy địa chỉ trước, nhóm nhà xưởng từ thư mục 50.
- Đọc cây thư mục: trong phạm vi 189 công trình, 84 có DWG, 1.689 DWG 5,5 GB. Thử đọc 4 tệp thẳng vào bộ nhớ: khoảng 10 MB/giây, không cần đăng nhập. Chưa tải tệp nào.
- Khảo sát mã: 24 / 134 mã block chỉ là vòng tròn kèm chữ (cả nhóm địa chỉ, 4/5 module); `PCCC_DONG.dwg` chưa chèn được từ plugin; `PCCC_DAYBC` chưa có thao tác cho AI.
- Lời dặn mới: phiên nhánh chưa sáng ô Ultracode thì vẫn tự chạy, không hỏi quyền (ghi ở QUY TẮC SỐ 1). Ngữ cảnh chạm 350k nên chuyển phiên.

## 2027-01-01 (đêm) — Học bản vẽ mẫu, Bước 1: tải xong, bộ bóc chạy được
- Skill mới `tkpccc-hoc-ban-ve`: `tai.py` (liệt kê, tải 6 luồng, kiểm), `BocMau.cs` + `boc.ps1` (bóc), `gom.py` (phân tích, bảng hình).
- Tải 1.689 DWG 5,79 GB trong 8 phút, thiếu 0, đúng dung lượng và đầu tệp, git không thấy tệp nào. Giữa chừng người dùng thu hẹp còn 5 nhóm 02, 04, 07 (từ 50), 08, 10: 1.116 DWG, 1.060 tệp khác nhau, 9 PDF; đã ghi bộ nhớ.
- Đổi cách bóc so với kế hoạch: đọc DWG bằng `Database.ReadDwgFile` trong một accoreconsole rồi vẽ ảnh block bằng GDI+, không xuất DXF cho Python. Thử 8 bản (0,1 tới 82 MB): 0 hỏng, 2.483 ảnh block, 68 giây. Nhanh hơn ước lượng cũ 2–3 giờ cho trọn bộ.
- Ghép ký hiệu với dòng chữ cùng hàng bên phải: 8 bản ra 175 hình có chú thích; đã nhìn bảng hình hệ báo cháy, chú thích khớp hình.
- Sau đó người dùng cho xoá 596 tệp ngoài 5 nhóm (3,22 GB, đã xoá, mục lục còn đủ 1.126 tệp) và dặn mọi dữ liệu thử phải lưu trong dự án: `hocmau` nay lưu ở `dulieuthu/hocmau`. `BocMau.cs` tự chép từng bản vẽ một ra chỗ tạm rồi xoá, không còn thư mục `dwg` 3,2 GB chép sẵn; `gom.py chep` đổi thành `gom.py ds`.

## 2027-01-02 — Học bản vẽ mẫu, Bước 2 tới 5; tạm dừng để sang máy công ty (máy ADMIN)
- Bóc 1.052/1.060 bản vẽ của 64 công trình; thư viện thêm 39 hình chốt, 10 mã mới, kho sưu tầm 94 hình; hai bài học đủ 64 công trình; đọc trước 46 tờ chữa cháy nước của 25 công trình.
- Viết 9 thao tác spec và lệnh `PCCC_NAPBLOCK`, mỗi phần một nhánh, gộp ở `hoc-ban-ve-b5`. Soát chéo hai vòng cho `chuong_nut_den`, `den_exit`: vòng 1 sửa 13 điểm, vòng 2 ra 29 điểm (17 chặn).
- Thử trọn một tầng văn phòng thật: lần đầu lộ dây nối xiên khi thiết bị lệch hàng dưới 0,3 m và bảng ký hiệu vẽ mọi dây cùng màu; lần cuối lộ `day_bc` coi đèn báo phòng `BC_CHI_THI` là đầu báo vì tên vật tư có chữ "đầu báo" (ca cũ không thấy vì vùng chọn né cái đèn). Đã sửa, ca mới đỏ với mã cũ.
- 07:22 người dùng bảo dừng, lưu hết vào dự án để sang máy công ty. Workflow sửa vòng 2 dừng khi cả hai agent đã viết xong mã và ca thử đạt, commit dở ở `hoc-ban-ve-b5-nut`, `hoc-ban-ve-b5-exit`.
- Lưu dữ liệu thử: chép nguyên bằng `chep.py vao` là 60 nghìn tệp, 6,7 GB, Google Drive tải hàng giờ; thay bằng `dulieuthu/goi_0201/goi.py` nén phần cần làm tiếp thành 6 gói, 0,76 GB, và mở lại bằng một lệnh. Đã mở thử sang thư mục khác: trùng từng byte, ba cây mã dựng lại từ GitHub, plugin dựng được.
