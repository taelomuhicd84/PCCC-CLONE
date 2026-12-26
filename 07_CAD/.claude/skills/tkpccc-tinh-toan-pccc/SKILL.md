---
name: tkpccc-tinh-toan-pccc
description: Dự án con plugin AutoCAD TÍNH TOÁN PCCC (07_CAD/19_TINH_TOAN_PCCC) — khung chung 05_NEN_TANG_TINH, phép tính 10 thủy lực TCVN 7336 + sơ đồ không gian 3D, phép tính 16 ắc quy báo cháy, phép tính 19 sụt áp và thiết bị đóng cắt điện (lệnh PCCC_TINHTOAN, PCCC_TT_*), runbook test tổng, merge nhánh worktree tinh-toan-pccc vào main, thêm phép tính mới 06–18. Dùng khi người dùng gõ "chạy tiếp tính toán" / "tiếp tính toán" / "làm tiếp tính toán thủy lực", khi sửa file trong 19_TINH_TOAN_PCCC, khi thêm phép tính (tải trọng cháy, hút khói, tăng áp, độ rọi, âm thanh...), khi chạy test tính toán hoặc merge nhánh tinh-toan-pccc.
---

# Tính toán PCCC

Đường dẫn tính từ `07_CAD/19_TINH_TOAN_PCCC/` (gọi tắt `19/`). Luật: `19/CLAUDE.md` (5 lưu ý người dùng: số thứ tự, công thức + căn cứ nguyên văn,
nút ?, quét vùng thay nhập tay, dùng tri thức repo + kho FP). Bản đồ file: `19/README.md`.

## Đọc trước (không nạp cả repo)
1. `19/00_QUAN_LY_DU_AN/TIEN_DO.md` mục ▶ đầu file: đang ở đâu, việc kế, lỗi có sẵn được chấp nhận.
2. Sửa thủy lực: `19/00_QUAN_LY_DU_AN/KE_HOACH_THUY_LUC.md` (≈ 1800 dòng, nguồn sự thật): đọc theo mục bằng `grep -n "^#"`, đừng đọc hết. Lỗi review + phần để lại: `REVIEW_THUY_LUC.md`.
3. Trị số quy chuẩn: chỉ lấy từ `19/03_DU_LIEU_TINH/*.json` (mỗi dòng có `nguon` + `nguyen_van`) hoặc file nguyên văn `01_TRI_THUC/` gốc; thiếu ⇒ "CHƯA CÓ NGUYÊN VĂN".

## Nơi viết mã
- Viết trong worktree riêng, xem `git worktree list` trước khi tạo mới; đường dẫn và nhánh của từng máy ghi ở `19/00_QUAN_LY_DU_AN/TIEN_DO.md`. Mất worktree: `git fetch origin; git worktree add <đường dẫn> <nhánh của máy>`.
- Sổ sách (`19/CLAUDE.md`, `19/README.md`, `19/00_QUAN_LY_DU_AN/` trừ `review_*/quet`, skill này) chỉ sửa ở CÂY CHÍNH.
- `NN_*/cad/*.cs` ⇒ `TKPCCC.Cad.dll` (chỉ `acdbmgd` + `accoremgd`); `NN_*/ui/*.cs` ⇒ `TKPCCC.UI.dll` (DLL khác: thứ giao diện dùng phải `public`). C# 5. `build.bat` tự gom `??_*\??_*\cad|ui`: thêm phép tính = thêm
  thư mục, không sửa build (đừng đặt tên thư mục thử là `cad` hay `ui`).
- Worktree đang bị review hoặc chạy test tổng ⇒ viết tiếp trong bản sao `git clone --shared` ở scratchpad, xong thì `git fetch <bản sao> <nhánh>` rồi merge.

## Test
- Đang sửa: chỉ chạy script của phần vừa sửa (`19/CLAUDE.md`, mục Cách làm); sửa nhiều phần thì chạy cùng lúc được (≈ 45 giây) vì chỉ `thu_cad_tinh.ps1` mở accoreconsole: `19/04_KIEM_THU_TINH/` `thu_tinh_toan.ps1 [-PhepTinh NN]` (lõi thuần), `bien_dich_thu.ps1`, `thu_cad_tinh.ps1` (accoreconsole), `thu_trang.ps1` (trang giao diện thật ngoài AutoCAD, desktop ẩn).
- Test tổng (chạy nền, hơn 8 phút vì hai bộ chạy lần lượt): `powershell -NoProfile -ExecutionPolicy Bypass -File 07_CAD\.claude\skills\tkpccc-tinh-toan-pccc\scripts\test_tong.ps1 -W <worktree> -Log %TEMP%\tt_test_tong_<ngày> -Main <gốc repo cây chính>`
  (máy còn dưới ~1,7 GB RAM trống: đặt `TKPCCC_RAM_MIN=0.5` trước, không thì `canh_may.ps1` tắt accoreconsole và ra hàng loạt LOI giả; build, `chay_thu` rồi `thu_mcp` lần lượt, in dòng LOI và số đếm; `chay_thu` tự gọi ba script `thu_tinh_toan`, `thu_cad_tinh`, `thu_trang`). Trong lúc chờ không sửa file nào trong worktree.
- Sửa giao diện ⇒ thêm `07_CAD\04_KIEM_THU\thu_gui.ps1` khi không có `acad.exe` nào mở; bước gọi MCP chập chờn, LOI thì chạy lại một lần.
- Rồi ở cây chính `python -I 09_SCRIPTS/kiem_lien_ket.py`. Lỗi lạ: chạy cùng bộ ở `main` HEAD đối chứng; lỗi mới do mình ⇒ sửa tới khi đạt.
- Sửa sơ đồ chữa cháy (`SoDoKg`, `HinhBom`, `MaiNha`, `MauSoDo`, `ky_hieu_sodo.json`) ⇒ `thu_tinh_toan.ps1 -PhepTinh 10` + nhóm `mau`, `sd` của `thu_cad_tinh.ps1`, rồi IN bằng AutoCAD ra PDF và so cạnh tờ mẫu (cách làm: `07_CAD/01_TRI_THUC_VE/ve/so-do-chua-chay.md`, mục cuối).
- Sửa bộ giải thủy lực ⇒ thêm `bash 19/00_QUAN_LY_DU_AN/review_dot_d/quet/quet_het.sh` (63 bộ, ≈ 3,5 phút): mọi số "doi", "sai", "loi" phải bằng 0.
- accoreconsole hết kịch bản mà còn dấu nhắc thì kêu bíp vô hạn, ăn hết RAM (sập một máy 23/12): script mới tự gọi accoreconsole thì bật `07_CAD/04_KIEM_THU/canh_may.ps1` (cách gọi ở đầu file).

## Nhiều agent cùng sửa (cách đã chạy 24/12, máy ADMIN 16 GB)
- Mỗi nhóm file một worktree ngoài Drive, cắt từ cùng một commit; agent không commit. Vòng: sửa (effort high, ca đỏ trước) → người khác soát (max) → sửa tiếp. Phiên chính commit từng nhánh, gộp, rồi mới thử.
- Thử nhẹ đi qua một cổng tối đa hai lượt cùng lúc, chờ khi RAM trống dưới 2,5 GB. accoreconsole giữ khoá `Global\TKPCCC_ACAD` (phiên CAD cũng dùng khoá này), mỗi lúc một tiến trình. Script của máy ADMIN: đường dẫn ở `TIEN_DO.md`.
- Phát hiện lưu thành JSON trong `00_QUAN_LY_DU_AN/review_*` để agent sửa tự đọc; phiên chính chỉ đọc bản gọn.
- Hai nhóm cần chung một trường dữ liệu: thêm trường đó vào commit gốc trước khi chia. Ca đỏ lạ: chạy lại đúng ca đó ở commit gốc và ở `origin/main` để biết lỗi của ai.

## Merge nhánh vào main (không chạm file dở của phiên khác)
1. `git diff --cached` ở cây chính rỗng. Trong worktree: `git merge main` ⇒ test tổng trên kết quả merge.
2. Đạt ⇒ ở cây chính: `git merge --ff-only <nhánh của máy>` (chỉ cập nhật file của nhánh) ⇒ commit sổ sách bằng `git add` đúng đường dẫn ⇒ push `main` + nhánh.
3. Push `main` bị từ chối (phiên khác vừa push): `git merge origin/main`; file dở của phiên khác trùng file upstream sửa ⇒ `git diff -- <file> > patch`, `git checkout -- <file>`, merge, `git apply patch`. KHÔNG dùng stash (chung mọi phiên).
4. Đóng gói cho người dùng = `07_CAD\build.bat` ở cây chính (gọi bằng đường dẫn đủ, AutoCAD đang mở vẫn được: DLL bị giữ thì đổi tên; người dùng phải tắt hẳn AutoCAD rồi mở lại). Kiểm gói: `scripts/thu_goi.ps1`. DLL trong bundle không commit. `TimDuLieu` đọc bản chép `Contents\tinh_toan` TRƯỚC repo ⇒ sửa tri thức xong phải build mới thấy trong AutoCAD.

## Thêm phép tính mới (06–18 theo `19/README.md`)
Thư mục `19/NN_TEN/{cad,ui}` · `01_TRI_THUC_TINH/NN_TEN.md` theo khuôn `00_MAU_TRI_THUC.md` (= nội dung nút ?) · bảng số `03_DU_LIEU_TINH/*.json` có nguyên văn · dòng `02_LUAT_TINH/LUAT.md` · ca thử `ThuNN_*.cs`
(đáp số tay / ví dụ tiêu chuẩn), ca trang trong `04_KIEM_THU_TINH/trang/` · bước tính dùng `SoTinh` (công thức, số thay vào, căn cứ, ĐẠT) · thuyết minh `ThuyetMinhHtml` · quét bản vẽ theo mẫu `QuetMangOng` · lệnh `PCCC_TT_*`.
Lệnh mới ⇒ thêm `DS_LENH` (`05_NEN_TANG/cad/Lenh.cs`), `PackageContents.xml`, thẻ `PhanHe.TINH_PCCC`, bảng 4.8 `00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md`; in cho test bằng `TT_In(ed, "<VIEC>", "k=v ...")`.
Viết mã: vai `cad-lap-trinh`; review một lần cuối: vai `cad-review`.

## Bài học
**Kiểm bộ giải** (ca tính tay không đủ):
- Năm phép thử: (1) tính chất độc lập trên mạng ngẫu nhiên (nhiều tủ: PB = lớn nhất khi chỉ để từng tủ); (2) cùng bản vẽ đổi thứ tự / chiều vẽ, cắt khúc, xoay, lật gương, dời gốc ⇒ kết quả y nguyên, thử cả nhà đối xứng mà tải
  hai bên LỆCH, đủ 8 hướng, hàng nghìn hạt (1 trong 6 000 vẫn lộ lỗi); (3) tính lại bằng cách khác (vét cạn bằng xoá bớt đầu trên bản vẽ, Python, cộng lại từ bảng in); (4) đột biến từng dòng mã mới; (5) tăng dần một số liệu vào, xem có nhảy.
- Ca chỉ so các bản xoay / lật với nhau không biết cả hai cùng sai: luôn kèm ít nhất một đáp số tay. Ca mới phải được thấy ĐỎ trên mã chưa sửa hoặc mã phá; bộ đột biến chạy bản gốc trước, bản gốc phải xanh.
- Đổi luật chọn (tủ, đầu, khe) ⇒ đổi luôn bất biến của bộ quét, không thì báo lệch giả.
- NaN: viết `!(Math.Abs(a - b) <= tol)`, không viết `Math.Abs(a - b) > tol`.
- Bản đối chứng viết theo cùng công thức chỉ bắt lỗi gõ, không bắt công thức sai. Hai số đem so với nhau phải cùng một giả thiết (15: lưu lượng khói yêu cầu tính ở đáy lớp khói Y, lưu lượng thoát lại tính khi khói đầy phòng: 4.200 ca vẫn khớp mà ĐẠT sai).

**Bẫy của bộ giải**
- Bằng nhau ⇒ tính MỌI cách, lấy bất lợi hơn; liệt kê theo TẬP, đừng theo vài cách xếp cố định. Phân xử bằng số hiệu nút, toạ độ, trục X là để kết quả theo cách vẽ. So "bằng nhau" phải có dung sai.
- So hai phương án ở giữa đường rồi bỏ một là sai khi phần cộng sau đó khác nhau (20 % cục bộ, cao độ) ⇒ mang cả hai tới bơm. Thử nhiều phương án thì tách cảnh báo từng phương án (`Rieng`), Qbom lấy lớn nhất.
- Plugin tự chọn (nguồn ở đầu hở, K đoán, tủ khác) thì PHẢI báo. Số in ra phải là số đem so.
- Mạng vòng (KE_HOACH 4.3b): ca vòng đơn G9 / G9c / G9d / G9f là cổng hồi quy, lệch ⇒ mã sai, không sửa ca.

**Phiên, giao diện, bản vẽ**
- Nhận bản vẽ bằng dấu trong `Document.UserData`, không bằng tên (Lưu tên khác đổi tên). Số người dùng sửa tay phải sống qua lần quét lại cùng bản vẽ; số vừa gán vào bản vẽ thì thắng.
- Ô không đọc được: đỏ, giữ chữ, báo tên ô, chặn Tính; không lặng lẽ dùng số cũ. Một đại lượng gõ được ở nhiều nơi ⇒ một hàm đọc; chặn theo miền vật lý để lộ nhầm đơn vị.
- Ô số chỉ nhận đúng một số: đọc bằng `SoVn.DocO` (đọc "số đầu tiên trong chữ" từng cho "12V 7Ah" = 12 Ah, ĐẠT).
- `DataGridView` `EditOnEnter`: bấm lướt qua ô cũng ra `CellEndEdit`; `Rows.Clear()` lúc đang gõ bắn `CellEndEdit` của lưới cũ ⇒ cờ "đang nạp" + `CancelEdit` trước khi nạp. Gỡ `TabPage` đang chọn hoặc nạp lưới kết quả thì
  con trỏ bị cướp khỏi ô đang nhập. Lệnh trên bản vẽ chạy khi còn ô đang gõ ⇒ cửa sổ `Deactivate` phải chốt ô.
- Ô chọn trong lưới: lăn chuột khi ô đang mở thì lựa chọn tự đổi, kết luận đổi theo ⇒ gọi `LuoiThamSo.ChanLan(g)` cho mọi lưới có ô chọn, ca thử `KtLan` ở `ThuTrangTl.cs`. Gõ lại đúng số cũ không ra `CellValueChanged` ⇒ bắt `CellParsing`. `thu_trang.ps1` chạy luồng MTA nên hộp chọn trống chữ: ca thử phải tự đặt `hop.Text` trước.
- Bảng trên bản vẽ: nền tô bằng màu thật (`Color.FromRgb`), màu ACI in qua `monochrome.ctb` thành đen đặc; lề ô của kiểu bảng là số tuyệt đối ⇒ đặt theo cao chữ. Ô mở đầu bằng "=" bị AutoCAD hiểu là công thức, in `####`. Sửa bảng thì in thử ra PNG bằng `monochrome.ctb` rồi XEM.
- `GeometricExtents` của MText là khung kéo, không phải chữ ⇒ `Explode`. Quét chọn kiểu cửa sổ trong accoreconsole cần `_.ZOOM _E` trước.
- Câu nói cùng một điều ở nhiều chỗ ⇒ một hằng. Đổi chữ cũng cần ca thử, ở mọi chế độ. Bảng trong tài liệu nên có ca so với mã (`Thu10_LoiTs` cột Miền).

**Công cụ**
- File lõi THUẦN không chứa chữ "Autodesk", kể cả chú thích (`thu_tinh_toan.ps1` lọc theo chữ đó). Bỏ dấu tiếng Việt trong mã thuần: `ChuVn.BoDau`.
- Sửa file CRLF bằng Edit hoặc Python `newline=''` (`sed -i` của Git Bash làm mất CRLF); `.ps1`, `.bat` chỉ ASCII; `.sh` cần `.gitattributes` `eol=lf`. Sửa Excel mẫu ở mức XML rồi so mọi ô khác (openpyxl ghi lại làm hỏng hình, công thức).
- Ca vàng `Thu10_LoiTs` lấy từ lõi TS: `node_modules/.bin/tsx`, import đường dẫn tuyệt đối `04_BACKEND/shared/src/thuy_luc.ts`; số mét = số TS × 100/101,972 (plugin 1 MPa = 100 m).
- PowerShell không phân biệt hoa thường tên biến (`$nhom = @()` xoá luôn `$NHOM`); script gom ca phải canh "đủ N lần chạy". Python `subprocess` + accoreconsole: cháu giữ ống dẫn thì treo ⇒ ghi ra file, `taskkill /T /F`.
- Ảnh trang giao diện: đặt `THU_ANH=<thư mục>` rồi chạy `thu_trang.ps1` (chụp ở 1280×800 và cỡ nhỏ nhất).
- Gộp nhánh xong: kiểm cú pháp mọi `.ps1` vừa trộn (`Parser::ParseFile`) và đếm số ca đạt; script hỏng cú pháp vẫn có thể trả mã 0.
- Log PowerShell `*>` là UTF-16: `iconv -f utf-16 -t utf-8`. `git … failed to delete .git/worktrees/wt*: Permission denied` vô hại.
- Commit phần mình trong file chung đang có phần dở của phiên khác: dựng blob (`git show HEAD:<f>` + hunk của mình), `git hash-object -w --path=<f>`, `git update-index --cacheinfo`.

**Agent**
- Phiên mở ở gốc repo không nạp `07_CAD/.claude/agents/*` ⇒ `general-purpose` (opus), mở đầu "Vai: agent `cad-lap-trinh` — đọc và theo `07_CAD/.claude/agents/cad-lap-trinh.md`"; dặn không sửa sổ sách, không commit, không stash.
- Review mốc: Workflow 3–4 góc Opus effort max, CHỈ đọc + chương trình thử trong `%TEMP%`, ghi `bao_cao.md` dần (429 thì không mất), kết quả qua schema, + 1 kiểm chứng đối kháng; phiên chính chạy test tổng. Lưu JSON + chương trình
  thử vào `00_QUAN_LY_DU_AN/review_*`. Chạm 429 ⇒ resume cùng run id.
