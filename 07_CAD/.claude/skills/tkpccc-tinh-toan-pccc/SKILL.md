---
name: tkpccc-tinh-toan-pccc
description: Dự án con plugin AutoCAD TÍNH TOÁN PCCC (07_CAD/19_TINH_TOAN_PCCC) — khung chung 05_NEN_TANG_TINH, phép tính 10 thủy lực TCVN 7336 + sơ đồ không gian 3D (lệnh PCCC_TINHTOAN, PCCC_TT_*), runbook test tổng, merge nhánh worktree tinh-toan-pccc vào main, thêm phép tính mới 06–18. Dùng khi người dùng gõ "chạy tiếp tính toán" / "tiếp tính toán", khi sửa file trong 19_TINH_TOAN_PCCC, khi thêm phép tính (tải trọng cháy, hút khói, tăng áp, độ rọi, âm thanh...), khi chạy test tính toán hoặc merge nhánh tinh-toan-pccc.
model: opus
effort: high
---

# Tính toán PCCC (skill nhỏ 18/12, gộp vào khi xong đợt thủy lực)

Đường dẫn tính từ `07_CAD/19_TINH_TOAN_PCCC/` (gọi tắt `19/`). Luật: `19/CLAUDE.md` (5 lưu ý người dùng: số thứ tự, công thức + căn cứ nguyên văn,
nút ?, quét vùng thay nhập tay, dùng tri thức repo + kho FP). Bản đồ file: `19/README.md`.

## Đọc trước (không nạp cả repo)
1. `19/00_QUAN_LY_DU_AN/TIEN_DO.md` mục ▶ đầu file: đang ở đâu, việc kế.
2. Sửa thủy lực: `19/00_QUAN_LY_DU_AN/KE_HOACH_THUY_LUC.md` (≈ 1700 dòng, nguồn sự thật): đọc theo mục bằng `grep -n "^#"`, đừng đọc hết.
   Lỗi review + phần để lại: `REVIEW_THUY_LUC.md`.
3. Trị số quy chuẩn: chỉ lấy từ `19/03_DU_LIEU_TINH/*.json` (mỗi dòng có `nguon` + `nguyen_van`) hoặc file nguyên văn `01_TRI_THUC/` gốc; thiếu ⇒ "CHƯA CÓ NGUYÊN VĂN".

## Nơi viết mã
- Phiên khác sửa cây chính (báo cháy) ⇒ viết mã trong worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc`, có trên GitHub).
  Mất worktree: `git fetch origin; git worktree add 07_CAD/.claude/worktrees/tinh-toan-pccc tinh-toan-pccc` (máy khác: `git worktree repair`).
- Sổ sách (`19/CLAUDE.md`, `19/README.md`, `19/00_QUAN_LY_DU_AN/`, skill này) chỉ sửa ở CÂY CHÍNH.
- `NN_*/cad/*.cs` ⇒ `TKPCCC.Cad.dll` (chỉ `acdbmgd` + `accoremgd`); `NN_*/ui/*.cs` ⇒ `TKPCCC.UI.dll`. C# 5. Lõi tính thuần (không `Autodesk.*`) để file riêng.
  `build.bat` tự gom `??_*\??_*\cad|ui`: thêm phép tính = thêm thư mục, không sửa build.

## Test tổng (≈ 7 phút, chạy nền)
Một lệnh: `powershell -NoProfile -ExecutionPolicy Bypass -File 07_CAD\.claude\skills\tkpccc-tinh-toan-pccc\scripts\test_tong.ps1 -W <worktree> -Log %TEMP%\tt_test_tong_<ngày> -Main <gốc repo cây chính>`
(build, rồi `chay_thu` + `thu_mcp` SONG SONG, cuối in dòng LOI và số đếm). Trong lúc chờ không sửa file nào trong worktree.
Từ C5 (19/12) `07_CAD\04_KIEM_THU\chay_thu.ps1` tự gọi `thu_tinh_toan.ps1` + `thu_cad_tinh.ps1` của 19_ (dòng `DAT/LOI 19_TINH_TOAN_PCCC thu_*.ps1` cuối log).
Test tổng ở `<worktree>` với `$env:TKPCCC_DU_LIEU='<gốc repo cây chính>'`: `07_CAD\build.bat` (worktree tự bỏ `cai_dat`) · `chay_thu.ps1` · `thu_mcp.ps1` ·
`thu_gui.ps1` (chỉ khi sửa giao diện, không có AutoCAD nào mở) · rồi ở cây chính `python -I 09_SCRIPTS/kiem_lien_ket.py`. Chạy nền một script PowerShell gọi lần lượt,
mỗi bước `*>` một log trong `%TEMP%\tt_test_tong_<ngày>`. Sửa nhanh một phép tính: `19\04_KIEM_THU_TINH\thu_tinh_toan.ps1 -PhepTinh NN`.
Lỗi CÓ SẴN được chấp nhận (cập nhật mỗi lần đổi): đoạn "Lỗi CÓ SẴN" ở `TIEN_DO.md` mục ▶. Lỗi lạ: chạy cùng bộ ở `main` HEAD (worktree tạm) đối chứng; lỗi mới do mình ⇒ sửa tới khi đạt.

## Merge nhánh vào main (cách đã làm 18/12, không chạm file dở của phiên khác)
1. Kiểm: `git diff --stat $(git merge-base main tinh-toan-pccc) tinh-toan-pccc -- . ':!07_CAD/19_TINH_TOAN_PCCC'` phải rỗng; `git diff --cached` ở cây chính rỗng.
2. Trong worktree: `git merge --no-ff main` ⇒ chạy test tổng trên kết quả merge.
3. Đạt ⇒ ở cây chính: `git merge --ff-only tinh-toan-pccc` (chỉ cập nhật file của nhánh; file dở của phiên khác giữ nguyên) ⇒ push `main` + nhánh.
4. Rồi mới commit sổ sách ở cây chính, `git add` đúng đường dẫn `07_CAD/19_TINH_TOAN_PCCC/...` + skill này.
5. Push `main` bị từ chối (phiên khác vừa push) mà file dở của phiên khác trùng file upstream sửa: `git diff -- <file> > patch` (scratchpad),
   `git checkout -- <file>`, `git merge origin/main`, `git apply patch` — KHÔNG dùng stash (chung mọi phiên). Upstream mới ⇒ merge lại vào worktree, test lại bước biên dịch + `chay_thu` + `thu_mcp`.

## Thêm phép tính mới (06–18 theo `19/README.md`)
Thư mục `19/NN_TEN/{cad,ui}` · `01_TRI_THUC_TINH/NN_TEN.md` theo khuôn `00_MAU_TRI_THUC.md` (= nội dung nút ?) · bảng số `03_DU_LIEU_TINH/*.json` có nguyên văn ·
dòng `02_LUAT_TINH/LUAT.md` · ca thử `04_KIEM_THU_TINH/ThuNN_*.cs` (đáp số tay / ví dụ tiêu chuẩn) · bước tính dùng `SoTinh` (công thức, số thay vào, căn cứ, ĐẠT)
· thuyết minh `ThuyetMinhHtml` · quét bản vẽ theo mẫu `QuetMangOng` · lệnh `PCCC_TT_*`. Viết mã: agent `cad-lap-trinh`; review mốc: `cad-review`.

## Bài học
- Workflow nhiều agent hay chết 429 giữa chừng ⇒ việc sửa nhỏ giao 2 agent nền song song (bài giao rõ file sở hữu), phiên chính kiểm chứng + test tổng.
- Agent song song không commit; phiên chính commit mốc sau khi test tổng đạt.
- Tích hợp file chung XONG C5 19/12 (`KE_HOACH_THUY_LUC.md` 9.2): `20_Tinh_PCCC` KHÔNG vào build (lọc trong `build.bat`, 3 script thử `.ps1` và `cong_vung.cjs`); `build.bat` chép
  `01_TRI_THUC_TINH` + `03_DU_LIEU_TINH` vào `Contents\tinh_toan` (`TimDuLieu` đọc bản chép TRƯỚC repo ⇒ sửa tri thức xong phải build lại mới thấy trong AutoCAD).
- File chung có phần dở của phiên khác (vd `BangChinh.cs` `GhimPalette` 14/12) ⇒ commit riêng phần mình bằng blob: dựng file = `git show HEAD:<f>` + hunk của mình
  (script trong scratchpad), `git hash-object -w --path=<f> <tạm>`, `git update-index --cacheinfo 100644,<hash>,<f>`; phần dở để nguyên ngoài commit.
- `build.bat` chạy trong worktree TRƯỚC `9a815a2` (19/12) chiếm liên kết `%APPDATA%\Autodesk\ApplicationPlugins\TKPCCC*.bundle` (chốt `findstr` viết sai `\`). Build thử xong vẫn nên xem liên kết còn trỏ cây chính; lệch ⇒ chạy `07_CAD\cai_dat.bat /lai` ở CÂY CHÍNH.
- `sed -i` của Git Bash làm mất CRLF ⇒ sửa file CRLF bằng Edit, `perl -pi` (không đụng cuối dòng) hoặc Python `newline=''`.
- Đổi số vào ca mẫu / hệ số làm lệch ca vàng `Thu10_LoiTs` (generator tsx 08/12 đã mất, C1 18/12): chạy `thu_tinh_toan.ps1 -PhepTinh 10`, gom dòng `LOI … (thuc=, mong=)`,
  lấy số mới từ lõi TS bằng `node_modules/.bin/tsx` (script trong scratchpad, import đường dẫn TUYỆT ĐỐI tới `04_BACKEND/shared/src/thuy_luc.ts` (import bỏ đuôi .ts)), thay bằng script có kiểm
  |số mới − C#| < 1e-9; số mét (PB_m, HMin150, HMax0, cột PB_m C3) = số TS × 100/101,972 vì plugin 1 MPa = 100 m (web 101,972).
- File lõi THUẦN không được chứa chữ "Autodesk" ở bất cứ đâu, kể cả chú thích (`thu_tinh_toan.ps1` lọc file theo chữ đó ⇒ file bị bỏ, ca thử báo thiếu lớp).
  Bỏ dấu tiếng Việt trong mã thuần: `ChuVn.BoDau` (05_NEN_TANG_TINH/SoVn.cs), KHÔNG phải `SoVn.BoDau`; `Lenh.BoDau` (chữ thường) chỉ ở file CAD.
- Thêm lệnh CAD mới (`[CommandMethod]` trong `partial class Lenh`) ⇒ thêm dòng `DS_LENH` (`05_NEN_TANG/cad/Lenh.cs`), `PackageContents.xml`, thẻ `PhanHe.TINH_PCCC`
  (`05_NEN_TANG/ui/PhanHe.cs`) nếu cần nút trên palette, bảng 4.8 `00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md`; dòng in cho test theo khuôn
  `TT_In(ed, "<VIEC>", "k=v ...")` để `thu_cad_tinh.ps1` đọc bằng `Dong`/`Truong`. Ca accoreconsole cần thao tác phiên (không có ở dòng lệnh) ⇒ thêm ca phụ trong
  `ThuCadTinh.cs` (như `SUAK`, `HOPTHOAI`) đặt TRƯỚC đoạn xoá ModelSpace.
- `kiem_lien_ket` chạy TRONG worktree báo thêm 2 lỗi "đường dẫn worktree không tồn tại" của skill này: bỏ qua, chạy ở cây chính để đếm lỗi.
- Phiên mở ở GỐC repo không nạp agent `07_CAD/.claude/agents/*` (`cad-lap-trinh`, `cad-review` báo "not found") ⇒ dùng `general-purpose` (model opus, effort theo việc),
  prompt mở đầu "Vai: agent `cad-lap-trinh` — đọc và theo `07_CAD/.claude/agents/cad-lap-trinh.md`, TRỪ bước 6"; dặn rõ không sửa sổ sách, không commit, không stash.
- Log PowerShell `*>` là UTF-16: đọc bằng `iconv -f utf-16 -t utf-8 <log> | grep -a "LOI\|TAT CA DAT"`.
- Review mốc (21/12, đợt C): Workflow 4 góc song song theo commit (vai `cad-review`, `general-purpose` Opus effort max, CHỈ đọc + chương trình thử trong %TEMP%,
  KHÔNG chạy build / chay_thu / thu_mcp / thu_cad_tinh — phiên chính chạy test tổng nền một lần) + 1 kiểm chứng đối kháng; kết quả qua schema JSON. Chạm 429 ⇒ resume
  cùng run id (góc xong lấy cache). Lưu JSON + nguồn chương trình thử của reviewer vào `00_QUAN_LY_DU_AN/review_*` (scratchpad bị xoá) để phiên sửa dựng ca thử.
  `thu_tinh_toan.ps1` chạy song song an toàn (exe ở `%TEMP%\tkpccc_tt_<guid>`); `00_QUAN_LY_DU_AN/review_*` không có thư mục `cad`/`ui` nên build và test không gom các `.cs` thử đó.
- Sửa bộ giải (D1, 22/12), năm cách kiểm bắt được lỗi mà ca tính tay không thấy: (1) một tính chất độc lập trên mạng ngẫu nhiên (nhiều tủ: PB = lớn nhất khi chỉ để TỪNG tủ); (2) cùng bản vẽ,
  đổi thứ tự vẽ / đảo chiều / CẮT KHÚC / xoay / LẬT GƯƠNG / dời gốc ⇒ kết quả y nguyên (cắt khúc lộ mọi chỗ để nhiễu số thực chọn, lật gương lộ mọi chỗ "hoà nhau thì lấy theo toạ độ"; thử trên LƯỚI ĐỀU vét hết, mạng
  ngẫu nhiên ít khi hoà); (3) tính lại bằng cách khác hẳn (Python; cộng lại từ bảng đã in); (4) đột biến từng dòng mã mới, dòng nào hỏng mà test vẫn xanh ⇒ thêm ca;
  (5) TĂNG DẦN một số liệu vào (P lăng), xem PB có nhảy không: bắt được lỗi mà bốn cách kia bỏ sót. Bộ quét: `19/00_QUAN_LY_DU_AN/review_dot_d/quet/` (cách chạy: `REVIEW_THUY_LUC.md` mục 5).
- Bẫy của bộ giải: so hai phương án ở GIỮA đường (tại nút rẽ) rồi bỏ một thì sai khi phần cộng sau đó khác nhau (20 % cục bộ, cao độ nguồn) ⇒ mang cả hai tới bơm rồi mới so; "hoà nhau" phải so có dung sai rồi phân xử bằng tính chất của chính mạng
  (xa nguồn hơn, ống nhỏ hơn, `TrucHoa`), chỉ số nhỏ = toạ độ là bước cuối; gom phương án để bớt lần giải phải chứng minh tương đương trước; thử nhiều phương án thì tách cảnh báo từng phương án (`Rieng`) và lấy Qbom lớn nhất.
- Mạng vòng (C4, KE_HOACH 4.3b): mọi khối vòng quy về cung + đoạn tương đương ⇒ mạng thành cây; ca vòng đơn G9/G9c/G9d/G9f là CỔNG hồi quy — lệch số ⇒ mã sai, không sửa ca.
