---
name: tkpccc-chon-vung
description: Chọn / nhận vùng gian phòng cho rải báo cháy trong plugin AutoCAD TKPCCC sao cho đúng và KHÔNG treo máy — kết quả soát 18/12 (vì sao sai lặp lại, vì sao treo, vì sao không dùng BOUNDARY gốc) và runbook các mốc A–E (chặn treo, cổng hồi quy đa giác, việc dở khối cứng, tự động 90 % + soát nhanh, sửa skill). Dùng khi người dùng nói "tiếp tục báo cháy", "tiếp tục sửa vùng", "chọn vùng gian phòng", "nhận diện gian phòng", "BOUNDARY", "treo máy khi rải", hoặc khi sửa `KhoiCung.cs`, `NhanVung.cs`, phần chọn vùng của `Rai.cs`.
---

# Chọn vùng gian phòng: đúng, không treo (skill nhỏ 18/12, gộp khi xong task lớn "nhận diện gian phòng")

Đường dẫn tính từ `07_CAD/`. Đọc trước: `00_QUAN_LY_DU_AN/TIEN_DO.md` (mốc đang đứng), `01_TRI_THUC_VE/nhan_dang/train_vung_khoi_cung.md` (70 bẫy),
`01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục "GIAN PHÒNG = KHỐI CỨNG". Luật nhận dạng chỉ ghi ở `01_TRI_THUC_VE/`; file này chỉ giữ quy trình.

## Người dùng chốt 18/12
- Tự động ~90 %, người chỉ soát một ít, cùng lắm sửa gian khó. KHÔNG bấm tay từng phòng.
- Treo gặp ở: lệnh BOUNDARY / HATCH gốc, và `PCCC_RAI` / rải mọi phòng.
- Giữ KHỐI CỨNG làm đường tự động. Không đổi lõi lần nữa. Không đưa `TraceBoundary` / `-BOUNDARY` vào lõi.

## Vì sao sai lặp lại (soát 18/12, chỉ đọc mã, CHƯA đo thời gian thật)
1. Người dùng vẫn chạy CÁCH CŨ: mặc định mọi nơi là cách cũ (`09_PCCC/01_RAI_THIET_BI/cad/Rai.cs:1061, :1511`, `07_KIEN_TRUC/cad/NhanVung.cs:4312`,
   `05_NEN_TANG/cad/CaiDat.cs:39`); khối cứng chỉ bật bằng spec `"cach":"khoi"` hoặc khoá `cach_vung` trong `%APPDATA%\TKPCCC\cai_dat.json`, không có nút.
   Skill, agent, `18_MCP/TU_VUNG.md` không nhắc `cach` nên AI cũng chạy cách cũ.
2. 7 đường chọn vùng, 4 lõi dựng: `PCCC_RAI` mọi phòng (`MatChon`), bấm điểm trong `PCCC_RAI` (`Rai.cs:2029`), `VungTaiDiem` (`NhanVung.cs:3527`, lệnh
   `vung_tu_dong`, `PCCC_DIENTICH`), khối cứng (`KhoiCung.cs`), nút "SP" gửi `_.BOUNDARY` (`10_TIEN_ICH/ui/BangTienIch.cs:20`). Cùng phòng, ranh khác nhau.
3. Sửa bản này vỡ bản kia: không có cổng hồi quy theo đa giác người dùng duyệt; đáp án + công cụ so (`so.py`, `dich.py`, `so_cu_moi.py`) nằm ở
   `12_KET_QUA/KHOI_CUNG_12_12/` (không commit), chạy tay; `chay_thu.ps1` có 5–6 lỗi cũ thường trực.
4. Gốc hình: cầu khép bắn từ mọi đầu tường tới 15 m không cần bằng chứng cửa (`KhoiCung.cs:1897-1947`, luật 4 "khép hết"); nội thất thành tường / cột.
   70 bẫy = 33 nhận hình, 22 nghiệp vụ (hành lang, thang, ô X, sảnh: luật đổi 3–6 lần), 15 lỗi công cụ đo.
5. Người dùng không thấy chỗ máy nghi: vùng không có độ tin cậy / lý do; phòng bị bộ lọc bỏ chỉ ghi dòng lệnh; khung quét cắt phòng im lặng
   (`NhanVung.cs:3630, :3835`); `NhanLai` xoá cả vùng đã sửa tay (`Rai.cs:1345-1355`); một vùng `PCCC_VUNG` sót làm cả lượt nhảy bước 2 (`Rai.cs:1335-1341`).

## BOUNDARY gốc: không dùng trong lõi
- Thử 08/12 (`12_KET_QUA/THU_DIEM_NUT_07_12/tb/`): một điểm chạy 25,9 phút rồi vẫn ra biên (không phải treo vô hạn); mọi layer 13–60 s / điểm;
  cô lập layer tường 50 ms nhưng 9/16 điểm không ra biên, 1 điểm lệch 9,5 m². Không huỷ được, không chạy trong accoreconsole (không kiểm thử tự động).
  Chưa thử: boundary set, tắt dò đảo.
- Người dùng muốn tự chạy BOUNDARY tay: zoom sát phòng, `-BOUNDARY` > Advanced > Boundary set > New (chọn nét quanh phòng), Island detection No,
  bấm MỘT điểm; vài giây không ra thì vẽ polyline kín bằng tay; đưa polyline sang layer `PCCC_VUNG` rồi `PCCC_RAI`.
- Hợp đồng vùng của plugin = polyline kín / vòng tròn trên `PCCC_VUNG` (`NhanVung.cs:3638-3662`, `Rai.cs:1164`); có vùng thì không dựng từ tường.

## Vì sao plugin treo
- Mọi lệnh chạy trên luồng UI, chỉ dừng được ở chỗ có `KiemEsc`. `KhoiCung.cs` có 0 `KiemEsc`. Hạn 75 s (`hanChot`) chỉ ở gói spec
  (`05_NEN_TANG/cad/Lenh.cs:119-129`); lệnh gõ tay không hạn.
- Thiếu khung (`hop`) thì khối cứng đọc CẢ model space (`KhoiCung.cs:301`); khung chỉ lọc cấp ngoài cùng (`:911-916`; `HopWcs` có sẵn ở `:881`).
- `ThuNet` Explode block đệ quy, lặp 2–4 lượt, không kiểm Esc (`NhanVung.cs:383`); ghép cặp tường 2 nét O(n²) (`KhoiCung.cs:1485`); cách khối cứng
  trong `PCCC_RAI` vẫn chạy trọn lượt đọc cách cũ trước (`NhanVung.cs:3676-3681, :3797`).
- MCP chờ 60 s < hạn 75 s; hết giờ AI gọi lại chồng lên việc đang chạy (`06_VE_TU_DONG_AI/cad/Cau.cs:59-101`).
- Máy chậm do phiên Claude: bộ thử + 8 bản chạy MỘT MÌNH, không chạy song song agent khác.

## Runbook (mỗi mốc = một task nhỏ: kiểm ⇒ TIEN_DO + LICH_SU CAD ⇒ commit ⇒ push ⇒ phiên nhánh mới; mã do `cad-lap-trinh`, review `cad-review` cuối mốc)
**Mốc A — chặn treo (không đổi kết quả vùng)**
- `KhoiCung.cs`: `KiemEsc()` theo bộ đếm trong `DocKhoi` (mỗi 512 đối tượng, cả đệ quy), vòng cặp `ThemTuong2Net`, `DungCau`, `NhapDaiMo`;
  `ThuNet` (`NhanVung.cs:383`) bộ đếm mỗi 256 lần. Dùng `KiemEsc` có sẵn.
- Khung bắt buộc: thiếu `hop` ⇒ khung = hộp bao tập chọn / các điểm bấm ± 30 m (`KhoiCung.cs:301`, `Rai.cs:1498`); lọc khung ở mọi cấp block (`HopWcs`).
- Lệnh gõ tay dùng lại `hanChot`; trước khi dựng in "N đối tượng, khung W × H, Esc = dừng"; vượt ngưỡng (đo rồi chốt) ⇒ dừng, báo "quét từng tầng",
  bản vẽ không đổi. In ms từng pha (`ThuNet`, `DungNenKhoi`).
- Nút SP (`BangTienIch.cs:20`): thôi gửi `_.BOUNDARY`, gọi lõi bấm điểm của plugin vẽ lên `PCCC_VUNG`.
- MCP hết giờ: trả "AutoCAD đang chạy gói trước" (`Cau.cs:59-101`).
- Kiểm: ca mới khối cứng không `hop` = có `hop`; hạn giờ rất nhỏ ⇒ "quá giờ", bản vẽ không đổi; 8 bản `sh b4/chay_8g2.sh` y hệt số 16p.

**Mốc C — cổng hồi quy (trước (5b))**: đáp án đa giác người dùng duyệt (JSON) + MỘT script so IoU vào `04_KIEM_THU/`; một lệnh in bảng khớp / lệch
(đích: karaoke T1 14/14, L1 14/14, Hoàng Yến 23/26, HA2 13/14, nhà phố 7/9); DWG khách không commit, thiếu file thì bỏ qua ca; tách ca "người dùng
duyệt" khỏi ca chụp trạng thái. ĐANG DỞ 18/12: lệnh `node 07_CAD\04_KIEM_THU\cong_vung.cjs` (từ gốc repo, 78 giây) chạy được; còn siết + review,
xem "Bài học mốc C" và `TIEN_DO.md` mục "18/12 ~16:05".

**Mốc D — việc dở (5b), (6)**: `00_QUAN_LY_DU_AN/TIEN_DO.md` mục "16/12 tối" (trường học 40 ⇒ 37, P.giặt, Hoàng Gia T3, karaoke SV T1; review mốc
`ee48eb8`..HEAD).

**Mốc B — tự động 90 % + soát nhanh (sau D)**
- Mặc định khối cứng ở 3 chỗ đọc (mục 1) + ô "Cách vùng" trên palette `09_PCCC/02_BAO_CHAY/ui/BangBoTri.cs`; ca cũ `chay_thu.ps1` ghi `"cach":"cu"`.
- Bước 1: mỗi vùng thêm `tin_cay` + `ly_do` (cầu dài không cửa, chạm khung, mặt nhỏ, nhiều tên), vùng nghi tô màu khác, phòng bị lọc vẽ lên
  `PCCC_VUNG_BO` kèm lý do, in "N vùng, M nghi, K bỏ theo lý do, số cắt vì khung". Hình vùng không đổi.
- Bước 2: `Them` (bấm điểm phòng thiếu ⇒ `VungTaiDiem` + `n.Hop` + hạn giờ), nhận polyline kín bất kỳ (chép sang `PCCC_VUNG`), `NhanLai` cảnh báo
  xoá hết, câu xác nhận "chỉ rải N vùng này".

**Mốc E — skill / tài liệu rồi gộp**: `tkpccc-ve-cad/SKILL.md`, agent `cad-thiet-ke`, `cad-ve`, `cad-kiem`, `cad-lap-trinh`, `18_MCP/TU_VUNG.md`,
`01_TRI_THUC_VE/nhan_dang/README.md`, `00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md`: `"cach":"khoi"` + `hop` sát tầng, không tự vẽ polyline, DỪNG ở `buoc:1`
+ ảnh vùng, hết giờ không gọi lại, cấm `TraceBoundary`, quy trình BOUNDARY tay, phép soát vùng cho `cad-kiem`. Gộp các skill nhỏ của A–D vào đây
(hoặc `tkpccc-ve-cad`), thêm dòng bảng skill `CLAUDE.md` gốc + `07_CAD/README.md`.

## Bài học mốc A (18/12)
- Trước khi giao viết mã: chạy thử MỘT lệnh NETLOAD trong accoreconsole. Máy mới thường `SECURELOAD = 1`, `TRUSTEDPATHS` không có `%TEMP%` ⇒ mọi bộ thử
  CAD báo "Unable to load ... assembly" (không nói lý do). Đây là thiết lập an ninh của người dùng: Claude không tự đổi, không chép DLL vào thư mục tin
  cậy có sẵn; báo người dùng tự đặt rồi mới chạy.
- Máy không có Python: công cụ 8 bản dùng bản node `12_KET_QUA/KHOI_CUNG_12_12/moc_A/ban.js` + `chay8.sh`.
- Cây chung nhiều phiên: agent viết mã trong worktree tạm, trả BẢN VÁ (`git apply --check` trước khi áp), phiên điều phối áp + commit sau khi kiểm đạt.
- Thử cổng NETLOAD (18/12): đọc registry `HKCU:\Software\Autodesk\AutoCAD\R24.0\ACAD-*\Profiles\*\Variables` (`TRUSTEDPATHS`, `SECURELOAD`), rồi chạy
  accoreconsole với kịch bản một dòng NETLOAD (`C:\TKPCCC_THU\b4\cong.scr`). Gọi accoreconsole bằng PowerShell `Start-Process`; gọi từ Git Bash thì
  `/s`, `/l` bị đổi thành đường dẫn, chỉ in "Usage". Bộ thử build vào `C:\TKPCCC_THU\tkpccc_*` (thư mục tin cậy người dùng chọn), không còn `%TEMP%`.
- Công cụ 8 bản: `sh 12_KET_QUA/KHOI_CUNG_12_12/moc_A/chay8.sh <tên> [gốc cây mã]` (tự chép kit vào `C:\TKPCCC_THU\b4`, số chuẩn `moc_A/ref16p/`,
  mọi bản phải "Y HET"). Đo trước / sau: hai ảnh chụp mã bằng `git archive <commit> -- ':(glob)07_CAD/**/*.cs' 03_DU_LIEU/... | tar -x -C <thư mục>`
  (không worktree, không đụng `.git` cây chung; `git apply` chạy được ngoài repo), "trước" = ảnh + `node moc_A/truoc.js` (chỉ Stopwatch).
- `chay_thu.ps1` trên cây chung build cả mã chưa commit của phiên khác (mẫu `??_*\??_*\cad`; riêng `20_Tinh_PCCC` đã lọc từ 19/12): ra lỗi lạ thì chạy lại trên ảnh chụp
  commit (biến `TKPCCC_DU_LIEU` = gốc repo để lấy bản vẽ thật) trước khi kết luận lỗi do mốc mình.
- Số đo 18/12 (8 bản, 17 tầng, có `hop`): bản vá Y HỆT số 16p 8/8, trước = sau; dựng phòng cộng 13,1 s / 13,3 s (`ThuNet` 2,5 s, `DungNenKhoi` 9,1–9,3 s),
  lớn nhất trường học 7712 đối tượng 2,4 s. `KiemEsc` theo bộ đếm và lọc khung mọi cấp block không đổi số vùng, không làm chậm. Bảng ở `TIEN_DO.md` mục 18/12.
- `ban.js` báo "KHAC ... log khac" ở MỌI bản mà danh sách m² khớp ⇒ nghi công cụ trước: file chuẩn `ref16p/*.md` xuống dòng CRLF, tách dòng phải
  `split(/\r?\n/)` (đã sửa 18/12). Luôn chạy cả bản "trước" (chỉ Stopwatch): trước = sau mà cùng "KHAC" thì lỗi ở công cụ so, không ở bản vá.
- `chay_thu.ps1` cần Python + PyMuPDF (dòng 173, 212, 501: `pdf_ti_le.py`, `tao_pdf_mau.py`); máy không Python thì DỪNG ở dòng 173 sau 28 ca. Baseline
  322 ĐẠT / 6 LỖI là của máy có Python: máy không Python phải so "trước" (ảnh HEAD) với "sau" trên CÙNG máy. Không tự cài Python (hỏi người dùng).
- Đọc kết quả công cụ: chỉ in số đếm + dòng lệch đã cắt ngắn (`grep -c`, `cut -c1-160 | head`), không `cat` cả file `*_8ban.txt` (một lần in ≈ 10 % ngữ cảnh).
- Nút SP: lõi bấm điểm có sẵn là `PCCC_DIENTICH` (thêm từ khoá `Vung` vẽ lên `PCCC_VUNG`), không cần lệnh mới.
- Lượt 3 (18/12 12:40): `chay_thu.ps1` đã tự dò Python (cờ `$coPy`); không có thì 5 ca PDF in `BO QUA (khong co Python)`, không còn dừng ở dòng 173.
- Ngưỡng chặn MỚI phải thử trên các ca bản vẽ thật của `chay_thu.ps1` (kb5: nhà xưởng `test báo cháy.dwg`, 2 block `Factory 1A4- 1st`) trước khi chốt,
  không chỉ 8 bản train nhà nhỏ: ngưỡng cạnh khung 250 m của `PCCC_RAI` từ chối kb5 (HEAD rải 9,8 s). Cạnh khung không phải thước đo thời gian.
- Lệnh thoát sớm giữa kịch bản `.scr` ⇒ các dòng trả lời còn lại rơi vào lệnh / vòng hỏi khác, không tới `_.QUIT`, accoreconsole treo tới khi bộ thử
  báo `accoreconsole qua N phut`. Gặp dòng đó: đọc `<thư mục build>\<ca>.out.txt` tìm lệnh thoát sớm trước khi nghi vòng lặp trong mã.
- So "trước" / "sau" phải cùng loại đường dẫn và cùng dữ liệu: ảnh HEAD ở đường dẫn ASCII còn cây chung có dấu ⇒ ca `pdf trang 99` lệch giả (bộ thử
  ghi spec `-Encoding ascii`); ảnh thiếu `test báo cháy.dwg` thì mọi ca bản vẽ thật bị bỏ, không chứng minh được gì cho chúng.
- Ca thử "mã cũ treo" làm lần chạy "trước" dừng tại đó (bộ thử `throw` khi quá giờ): so ca chỉ tới ca đó, phần sau lấy từ lần "vá".
- Agent nền bị ngắt vì phiên tắt: kiểm log 0 byte + không còn tiến trình `accoreconsole` / `powershell chay_thu`, rồi `SendMessage` tới agentId để nó
  làm tiếp với ngữ cảnh cũ (rẻ hơn mở agent mới).
- Lượt 4 (18/12 13:55, mốc A XONG): kb5 = 2 đối tượng, khung 298 × 1172 m ⇒ phép chặn `PCCC_RAI` gõ tay chỉ còn > 25 000 đối tượng, KHÔNG chặn theo
  cạnh khung. Baseline `chay_thu.ps1` máy không Python: 319 ĐẠT / 6 LỖI cũ / 5 BỎ QUA, tới hết file (máy có Python: 5 ca PDF phải chạy thật).
- Spec chứa đường dẫn repo có dấu: bộ thử ghi `-Encoding utf8` (plugin đọc `Encoding.UTF8`, nhận BOM); `-Encoding ascii` biến dấu thành `?`.
- Đính chính dòng "mã cũ treo" ở trên: ca "Moc A (b)" trên HEAD dừng vì kịch bản hết câu trả lời ở dấu nhắc (HEAD chưa có câu hỏi hạn giờ), không phải
  mã treo. Ca thử mới phải bắt được đúng điểm sửa: thử bằng cách bỏ điểm sửa xem ca có LỖI không (review 18/12: bỏ 7 điểm `KiemEsc` mới ca vẫn ĐẠT).
- Khung tự đặt ± 30 m khi thiếu `hop` ĐỔI kết quả với phòng có tường cách điểm bấm > 30 m (review 18/12): "không đổi kết quả" phải thử cả phòng lớn,
  không chỉ 8 bản train. `KiemEsc` ném giữa vòng có đối tượng `Explode` ⇒ phải try/finally `Dispose`. Nợ review mốc A: `TIEN_DO.md` mục 18/12 (f).
- Review cuối mốc (Opus 5.6 max từ 22/12, thay Fable; tự chạy lại bộ thử) tốn ≈ 10 % cửa sổ 5 giờ, agent viết mã ≈ 3 %: cửa sổ ≥ 85 % thì ghi sổ + commit TRƯỚC khi mở review.

## Bài học mốc C (18/12, mốc còn dở)
- Cổng: `04_KIEM_THU/cong_vung.cjs` + `04_KIEM_THU/cong_vung/dap_an.json` (nhóm `duyet` = đích người dùng, nhóm `chup` = máy 18/12 chưa ai xem). Đuôi
  `.cjs` vì `package.json` gốc đặt `"type":"module"`. Thiếu DWG ⇒ `BO QUA`. Cờ `--tu_thu`, `--dll <file>`, `--ghi_chup`.
- `doc gi:"vung"` chỉ trả 12 đỉnh: so đa giác phải gọi `du_dinh:true` (`Spec.cs`), không thì IoU sai với vùng nhiều đỉnh.
- Số đích trong sổ (14 / 14 / 23 / 13 / 7) đo bằng tiêu chí cũ của `train/dich.py` (|m²| ≤ 0,05 + hộp bao ≤ 60 mm), KHÔNG phải IoU: không có ngưỡng IoU
  chung nào tái hiện đủ 5 số. Đừng chỉnh ngưỡng cho trúng số, đừng sửa đích cho khớp máy: báo nguyên số + khoảng hở IoU.
- Số khớp trùng đích chưa chắc cùng nghĩa: nhà phố 7/9 ở ngưỡng 0,9 có tính P.giặt (IoU 0,933, lệch đã biết), tiêu chí cũ nay ra 6/9. Phải in từng vùng.
- Ngưỡng lỏng (0,9) không bắt hồi quy < 10 %: cổng hồi quy phải lưu IoU từng vùng đã đo và báo khi tụt (> 0,005), nhóm `chup` so chặt (≥ 0,995).
- Phiên điều phối mở đã 31 % ngữ cảnh (công cụ + luật nạp sẵn); một lượt agent + đọc `ban.js`, `dich.py`, đuôi `*_8ban.txt` đưa lên 46 %. Giao agent tự
  dò công cụ cũ, phiên điều phối chỉ đọc sổ + skill; không in đuôi file `*_8ban.txt`.
- Phiên khác thuật lời người dùng: ghi sổ kèm phiên nguồn, kiểm bằng `search_session_transcripts` (tìm nguyên văn câu); không ghi "người dùng duyệt"
  như thể gõ ở phiên mình.
- Log `chay_thu.ps1` ghi bằng `*>` của PowerShell là UTF-16: đếm bằng `Get-Content | Select-String -CaseSensitive '\bDAT\b'`, `grep` không đọc được.

## Không làm
`TraceBoundary` trong lõi; đổi lõi; luật mới theo riêng một bản vẽ; đổi hình cầu khép (chỉ gắn cờ nghi); commit file của phiên khác đang dở trên cây
(`05_NEN_TANG/cad/Lenh.cs`, `ui/*`, `build.bat`, bundle, `20_Tinh_PCCC/`, `11_TIEN_ICH/vscode-usage`, `13_HSNT`): sửa trúng file đó thì chỉ commit
phần của mình (`git apply --cached` bản vá riêng), không stash / reset.

## Kiểm trước khi báo xong
`04_KIEM_THU\chay_thu.ps1` (baseline 322 ĐẠT / 6 LỖI cũ, không thêm lỗi), `04_KIEM_THU\thu_mcp.ps1` TẤT CẢ ĐẠT; sửa giao diện thêm `thu_gui.ps1`
(chỉ khi không có AutoCAD đang mở).
