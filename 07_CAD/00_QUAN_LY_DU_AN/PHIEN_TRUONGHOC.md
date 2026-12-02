# Mốc truonghoc.dxf — runbook các phiên (lập 02/12/2026, máy HP)

**TRẠNG THÁI: CHỜ NGƯỜI DÙNG DUYỆT. CHẾ ĐỘ MODEL: OPUS (người dùng 02/12 11:35 "Sử dụng opus thay fable"). CÁCH CHẠY: TỰ ĐỘNG.** Khi duyệt, dòng này ghi: ngày duyệt; đúng một trong hai chuỗi
"gộp review vòng 1: CÓ" / "gộp review vòng 1: KHÔNG"; ngoại lệ QUY TẮC SỐ 1 (mục B) có duyệt không; S11 / N1 / N2 để mốc sau hay không.

Cách chạy TỰ ĐỘNG (mặc định): người dùng dán MỘT prompt vào phiên điều phối (Fable 5.2 · high; chế độ OPUS: Opus 5.5 · max), theo
`PHAN_VAI_MODEL.md` mục 6. Phiên điều phối làm "Việc khi duyệt" dưới đây, rồi tự mở từng phiên con, gửi nguyên văn prompt mục A, đọc sổ, mở
bước kế. Cách chạy TAY (dự phòng): người dùng mở phiên mới, chọn model + effort theo nhãn, dán prompt mục A. Phiên con đọc mục B, mục của mình
ở C và mục D; không đọc file nào khác ngoài danh sách. Sổ phiên: `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md`. Điều tra gốc:
`TRUONGHOC_DXF.md`. Vì sao chia model thế này: `PHAN_VAI_MODEL.md`.

**Việc khi duyệt** (phiên điều phối làm trước khi mở P1 ∥ P2; người dùng nói "chốt theo đề xuất" = nhận mọi mặc định dưới đây):
1. Dòng TRẠNG THÁI: "ĐÃ DUYỆT <ngày giờ>"; "gộp review vòng 1: CÓ" (tuần ≥ 75 % lúc duyệt thì KHÔNG); "ngoại lệ QUY TẮC SỐ 1: duyệt";
   "S11 / N1 / N2: mốc sau"; giữ CHẾ ĐỘ MODEL, CÁCH CHẠY.
2. `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/CHOT_NGUOI_DUNG.md`: thêm ở cuối mục "02/12": duyệt runbook + chia phiên, ngoại lệ QUY TẮC SỐ 1
   cho P1–P7, runbook này thay workflow 3 và `truonghoc_01_12/workflow_truonghoc.js`.
3. (02/12 đã trỏ; kiểm lại) Khối đầu `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` (dòng lệnh "tiếp tục sửa báo cháy", dòng 4–5) và mục 0 `TRUONGHOC_DXF.md`: trỏ sang runbook
   này + `PHAN_VAI_MODEL.md` mục 6 (phiên nhận lệnh làm phiên điều phối) thay workflow cũ; chỉ sửa đúng các dòng đó.
4. Nếu chưa áp: `PHAN_VAI_MODEL.md` mục 3 (`07_CAD/.claude/agents/cad-review.md`; một câu trong `07_CAD/CLAUDE.md`); bỏ chữ "ĐỀ XUẤT …, CHỜ
   NGƯỜI DÙNG DUYỆT" ở các tiêu đề của `PHAN_VAI_MODEL.md`.
5. Sổ: dòng "P0 duyệt … XONG". Commit đúng các file đã sửa ngoài `12_KET_QUA/` (không `-A`) + push (chỉ tài liệu).

Thứ tự: **P1** Fable thiết kế ∥ **P2** Sonnet baseline → **P3** Opus sửa 1/2 → **P4** Fable kiểm chéo → **P5** Opus sửa 2/2 →
**P6** Fable review mốc + soát ảnh → (có CHẶN: **P7** Opus sửa CHẶN → **P6** kiểm lại) → **P8** Sonnet kiểm độc lập + đóng mốc.
P8 thấy LOI / BO mới → P7 → P6 kiểm lại → P8. Mỗi nguồn (P6, P8) tối đa MỘT lượt P7; còn lỗi thì người dùng quyết.
**Chế độ model** (dòng TRẠNG THÁI ghi chế độ đang dùng; chỉ P1, P4, P6 đổi, các phiên khác giữ nguyên):

| Phiên | Chế độ FABLE (mặc định) | Chế độ OPUS ("fable thay bằng opus") |
|---|---|---|
| P1 thiết kế | Fable 5.2 · high | Opus 5.5 · xhigh |
| P4 kiểm chéo | Fable 5.2 · medium | Opus 5.5 · high |
| P6 review mốc | Fable 5.2 · high | Opus 5.5 · max |

Chế độ OPUS tăng một nấc effort vì người kiểm cùng model với người viết mã. Người dùng nói "fable thay bằng opus" (hoặc "dùng lại fable"),
hoặc menu model không có Fable ⇒ phiên nhận lời sửa "CHẾ ĐỘ MODEL" ở dòng TRẠNG THÁI, commit riêng runbook, báo người dùng model + effort các
phiên còn lại. Phiên Fable đang chạy thì xong bước hiện tại, ghi sổ "DỪNG — đổi chế độ"; dán lại đúng prompt đó vào phiên Opus là làm tiếp.
TỰ ĐỘNG: người dùng nói với phiên điều phối; phiên điều phối sửa dòng, commit, nhắn phiên Fable đang chạy dừng như trên, rồi mở lại bước đó bằng
Opus. Chế độ OPUS cần phiên điều phối Opus 5.5 · max (vì P6 max): thấp hơn thì báo người dùng đổi trong menu rồi gõ "chạy".
Nhãn prompt mục A ghi theo chế độ FABLE; chế độ OPUS thì đặt model + effort theo bảng này, prompt giữ nguyên.

## A. Prompt từng phiên (TỰ ĐỘNG: phiên điều phối gửi nguyên văn, đặt model + effort lúc mở; TAY: chọn model + effort TRƯỚC khi dán)

P1 — Fable 5.2 · high (mở cùng lúc với P2):
```text
[P1 · Fable 5.2 · effort high · KHÔNG SỬA MÃ, chỉ được sửa runbook] Mốc truonghoc.dxf (nhận vùng báo cháy) — duyệt hướng sửa + thiết kế luật.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P1" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model khớp CHẾ ĐỘ MODEL (bảng đầu mục A; dòng TRẠNG THÁI); sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng P0 XONG và dòng TRẠNG THÁI runbook đã duyệt. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P1 trong sổ là ĐANG CHẠY / DỪNG thì LÀM TIẾP (mục B "Vào phiên").
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: kết luận, câu cần tôi chốt (kèm đề xuất mặc định), prompt phiên kế tiếp.
```

P2 — Sonnet 5.5 · low (mở cùng lúc với P1):
```text
[P2 · Sonnet 5.5 · effort low · KHÔNG SỬA MÃ] Mốc truonghoc.dxf — đo baseline chay_thu + thu_mcp ở HEAD trên máy này.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P2" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Sonnet 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng P0 XONG. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P2 trong sổ là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 6 dòng + prompt phiên kế tiếp.
```

P3 — Opus 5.5 · high (sau khi P1, P2 xong; nên mở ngay sau giờ reset cửa sổ 5 giờ):
```text
[P3 · Opus 5.5 · effort high] Mốc truonghoc.dxf — SỬA 1/2: khép mặt đúng (CacMat, khe, dung sai).
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P3" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Opus 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có P1 XONG và P2 XONG. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P3 trong sổ là ĐANG CHẠY / DỪNG thì LÀM TIẾP (mục B "Vào phiên"), không làm lại.
Tôi trả lời các câu của P1: theo đề xuất
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: kết quả, cần tôi chốt, prompt phiên kế tiếp.
```
(Muốn trả lời khác đề xuất của P1 thì thay chữ "theo đề xuất" bằng câu trả lời.)

P4 — Fable 5.2 · medium (bỏ nếu sổ ghi "BỎ P4"):
```text
[P4 · Fable 5.2 · effort medium · KHÔNG SỬA MÃ] Mốc truonghoc.dxf — KIỂM CHÉO việc của P3 (sửa 1/2).
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P4" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model khớp CHẾ ĐỘ MODEL (bảng đầu mục A; dòng TRẠNG THÁI); sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có P3 XONG, không hồi quy. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P4 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: ĐẠT hay CHẶN, cần tôi chốt, prompt phiên kế tiếp.
```

P5 — Opus 5.5 · high:
```text
[P5 · Opus 5.5 · effort high] Mốc truonghoc.dxf — SỬA 2/2: phân loại mặt + ca chay_thu truonghoc + tri thức (CHẶN của P4 làm trước).
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P5" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Opus 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có P3 XONG (không hồi quy) và P4 XONG hoặc "BỎ P4". Sai / thiếu thì dừng, báo tôi. Dòng cuối của P5 là ĐANG CHẠY / DỪNG thì LÀM TIẾP, không làm lại.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: kết quả, cần tôi chốt, prompt phiên kế tiếp.
```

P6 — Fable 5.2 · high:
```text
[P6 · Fable 5.2 · effort high · KHÔNG SỬA MÃ] Mốc truonghoc.dxf — REVIEW MỐC + SOÁT ẢNH. Lượt này: REVIEW MỐC
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P6" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model khớp CHẾ ĐỘ MODEL (bảng đầu mục A; dòng TRẠNG THÁI); sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có P5 XONG, không hồi quy (lượt KIỂM LẠI: P7 XONG). Sai / thiếu thì dừng, báo tôi. Dòng cuối của P6 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: ĐẠT hay số CHẶN, cần tôi chốt, prompt phiên kế tiếp.
```
(Sau P7, dán lại prompt này nhưng đổi cuối dòng đầu thành "Lượt này: KIỂM LẠI sau P7".)

P7 — Opus 5.5 · high (chỉ khi P6 có CHẶN, hoặc P8 CHƯA ĐẠT):
```text
[P7 · Opus 5.5 · effort high] Mốc truonghoc.dxf — SỬA CHẶN của review P6 hoặc lỗi P8 tìm ra.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P7" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Opus 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng cuối của P6 là "CHẶN n", HOẶC dòng cuối của P8 là "CHƯA ĐẠT". Thiếu cả hai thì dừng, báo tôi. Dòng cuối của P7 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng + prompt phiên kế tiếp (P6 lượt KIỂM LẠI).
```

P8 — Sonnet 5.5 · medium:
```text
[P8 · Sonnet 5.5 · effort medium] Mốc truonghoc.dxf — KIỂM ĐỘC LẬP + ĐÓNG MỐC (chạy lại test, ảnh, sổ sách, commit, push).
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P8" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Sonnet 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng cuối của P6 là ĐẠT. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P8 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi: số liệu trước → sau, ảnh, câu cần tôi chốt gom từ mọi phiên.
```

## B. LUẬT CHUNG (mọi phiên P1–P8)
**Việc.** Plugin nhận vùng báo cháy SAI trên `07_CAD/04_KIEM_THU/file_cad_test/truonghoc.dxf` (bản kiến trúc gốc một tầng, đã nổ block; KHÔNG sửa
file này và `truonghoc.dwg` cạnh nó — của người dùng): máy ra 34 vùng 6042,37 m²; bản DWG cũ cùng mặt bằng (khung 6 tầng 2) ra 35 vùng 2209,41 m².
Điều tra gốc đã xong: `07_CAD/00_QUAN_LY_DU_AN/TRUONGHOC_DXF.md` mục 2–6 + `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/DIEU_TRA_01_12.md`;
đáp án tham chiếu `truonghoc_01_12/dap_an_tham_chieu_dwg_t2.txt`. Thư mục làm việc của mốc: `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/`
(gọi tắt `TH/`); mỗi phiên ghi vào `TH/<Pn_ten>/` (tên ở mục C). Mọi lệnh và đường dẫn trong runbook tính từ GỐC repo.

**Vào phiên (mọi phiên, theo thứ tự).**
1. `cd` về gốc repo (thư mục chứa `07_CAD`; cwd mặc định có thể là `07_CAD`).
2. Kiểm model (dòng "powered by" trong system prompt) khớp cổng của prompt (P1, P4, P6 theo bảng CHẾ ĐỘ MODEL). Effort không tự kiểm
   được: phiên điều phối đặt lúc mở (TỰ ĐỘNG) hoặc người dùng chọn trong menu (TAY).
3. Hạn mức: ToolSearch `select:mcp__ccd_session_mgmt__get_usage` rồi gọi; không có công cụ này (VS Code) thì dựa vào thông báo hạn mức / lỗi 429.
4. Sổ phiên: trạng thái một phiên = dòng CUỐI của phiên đó trong sổ. Kiểm cổng theo prompt.
5. Dòng cuối của CHÍNH phiên mình là ĐANG CHẠY hoặc DỪNG ⇒ LÀM TIẾP: đọc `TH/<Pn_ten>/nhat_ky.md` + `bao_cao.md` (nếu có) + `git status`
   + `git diff -- 07_CAD`; diff nằm trong file mã / test / tri thức của mốc là của lượt trước (không phải CAY BAN); không làm lại bước đã ghi xong.
   Không thì: thêm dòng sổ trạng thái ĐANG CHẠY, tạo `TH/<Pn_ten>/nhat_ky.md` (ghi % 5 giờ + % tuần lúc vào).
6. Sau mỗi bước xong: một dòng vào `nhat_ky.md` (giờ, bước, file đã sửa, lệnh test đang chạy + file log). Phiên bị cắt ngang (429, đóng cửa sổ)
   thì lượt sau dựa vào nhật ký này.

**Người dùng đã chốt.** `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/CHOT_NGUOI_DUNG.md`, chỉ đọc: "NGUYÊN TẮC GIAN PHÒNG" (trong mục 01/12 ~00:10;
một gian phòng phải được bao bởi tường, vách hoặc cửa đi), "QUY TẮC CHẠY", "PHIÊN CHÍNH QUYẾT THEO LUẬT", và mục "02/12" nếu có.
BỎ QUA hai mục "01/12 ~10:20" và "01/12 ~15:20" (lệnh dừng vòng 2 / 3 và phần 4/4 của workflow 3: không áp cho P1–P8). Trong "QUY TẮC CHẠY",
câu "commit chỉ khi TAT CA DAT" và "trả xong=false / NGU CANH" là định dạng workflow: P1–P8 theo runbook này (commit khi không hồi quy so
baseline P2; báo cáo mục D).
Luật nhận dạng: `07_CAD/01_TRI_THUC_VE/nhan_dang/` (`phong_vung.md`, `cua_thang_khu.md`, `tuong_cot.md`): grep, không đọc cả file.

**Mã.** `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs` (4103 dòng; `ThuNet` 345, `CacMat` 2540–3104, `MatChon` 3389 / 3406; `CacMat` rất nhạy), `SanTamCap.cs`,
`MiengPhong.cs` (cùng thư mục); `07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`. File lớn: `grep -n` tên hàm rồi đọc theo đoạn (`sed -n 'a,bp'`).
Gốc mã của mốc: BASE = `26ff9ad` (các commit sau đó tới lúc lập runbook chỉ là sổ sách). Diff mã của mốc:
`git diff 26ff9ad..HEAD -- 07_CAD ':(exclude)07_CAD/00_QUAN_LY_DU_AN' ':(exclude)07_CAD/19_TINH_TOAN_PCCC'`.

**Máy.** Máy HP (`C:\Users\HP\...`): AutoCAD ở `C:\Program Files\Autodesk\AutoCAD 2021` (mặc định của chay_thu, không cần `ACAD_DIR`), SECURELOAD = 0 sẵn.
Máy ADMIN (`C:\Users\ADMIN\...`): đặt `$env:ACAD_DIR='F:\Autodesk\AutoCAD 2021'` trong CÙNG lệnh PowerShell chạy chay_thu / thu_mcp (công cụ
`xem_01_12/` tự nhận ổ có AutoCAD). KHÔNG đổi registry, SECURELOAD, TRUSTEDPATHS hay thiết lập an ninh nào; NETLOAD bị từ chối ⇒ dừng, báo "SECURELOAD".
Người dùng có thể đang mở AutoCAD (acad.exe): không tắt acad.exe; không chạy `07_CAD\build.bat`, `thu_gui.ps1`, `cai_dat.bat` (chỉ P8, khi
AutoCAD đã tắt; chay_thu tự biên dịch DLL tạm nên không cần build.bat). accoreconsole mồ côi của chính phiên mình thì tắt được.

**Kiểm thử.**
- Cả bộ: `powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\chay_thu.ps1` (≈ 5–15 phút, 309 phép, cuối in "TAT CA DAT" hoặc thoát mã 1)
  và `...\thu_mcp.ps1` (11 phép). Chạy NỀN, ghi log vào `TH/<Pn_ten>/`, đọc bằng grep / Select-String (`DAT`, `LOI`, `BO`, `TAT CA DAT`, thời gian
  bản vẽ thật); không đọc nguyên log. chay_thu biên dịch DLL vào thư mục tạm lúc bắt đầu: sửa `.cs` sau bước đó không ảnh hưởng lần chạy đang chạy.
- "Không hồi quy" = so baseline P2 (`TH/P2_baseline/bao_cao.md`): không thêm LOI / BO nào. LOI có sẵn ở baseline (vd thời gian dựng phòng
  khung 6 > 15 s ở máy chậm: KHÔNG sửa ngưỡng) thì không tính, nhưng không được làm chậm thêm (báo thời gian trước / sau).
- Mốc bản vẽ thật trong chay_thu (khung 5 / 6 / 7 hoc_bao_chay, Quyết Thắng, Karaoke, TESTVUNGBCHAY, nhà phố, 44 nhà thử) chỉ đổi khi luật
  giải thích; ghi "trước → sau + luật". Khung 6 hiện: báo cháy 63 vùng 4446,32 m², sprinkler 109 vùng 5994,01 m².
- Chạy nhanh MỘT bản vẽ (không cả bộ), thư mục `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12/`: `build.ps1 -Out <thư mục> [-Src <thư mục .cs>]`,
  `chay.ps1 -Dll <dll> -Dwg <dwg> -Spec <json>`, `dump.ps1`, `ve2.py`. truonghoc: `truonghoc/truonghoc.dwg` + `truonghoc/th.json`; khung 6:
  `s/k6.json` trên `12_KET_QUA/HOC_BAO_CHAY/cad/hoc_bao_chay.dwg`. DLL gỡ lỗi (`TH/cong_cu/patch_log.py`) + `flood.py` / `leak.py`: TRUONGHOC_DXF.md mục 5.
- PowerShell: ghi file UTF-8; accoreconsole ghi UTF-16 (đọc bằng `[Text.Encoding]::Unicode`). Git Bash đổi `/s`, `/i` thành đường dẫn: gọi
  accoreconsole qua PowerShell.

**Mã + git.**
- C# 5 (không `$""`, `?.`, `nameof`, `out var`); `NN_*/cad/` chỉ tham chiếu acdbmgd + accoremgd; `.ps1` / `.bat` chỉ chữ ASCII.
- Sửa GỐC trong hàm dùng chung; CẤM vá theo toạ độ hay ngưỡng riêng truonghoc.dxf; ngưỡng mới có chú thích lý do + ghi tri thức, không viết
  cứng trị số quy chuẩn. Mỗi luật mới có ca DƯƠNG + ca ÂM trong chay_thu.
- Chỉ `git add` đúng file của mình (không `-A`, không `.`, không `commit -a`); không commit `12_KET_QUA/` (kể cả DLL / bản gỡ lỗi); không push
  (P8 push); message không dấu: `CAD vung truonghoc Pn: ...`.
- Không đụng (của phiên khác): `11_TIEN_ICH/vscode-usage/*`, `07_CAD/ai_vung_t1*.json`, `08_BANG_TINH/thuy_luc/*.xlsx`,
  `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md`, `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md`, `07_CAD/19_TINH_TOAN_PCCC/`,
  `07_CAD/.claude/worktrees/`; `TIEN_DO.md`, `LICH_SU.md` (chỉ P8 ghi; lúc duyệt phiên điều phối sửa dòng trỏ ở khối đầu TIEN_DO). Diff ở `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md`, `PHAN_VAI_MODEL.md`
  không phải CAY BAN (P0, P1, P8 sửa). Có diff chưa commit khác trong `07_CAD/` mà không phải của mình (xem "Vào phiên" bước 5) ⇒ dừng, báo "CAY BAN".

**Cách làm.**
- Mỗi phiên tự làm, không mở subagent / workflow (kể cả khi ultracode đang bật thường trực; chỉ mở khi prompt có chữ "ultracode" và
  mục của phiên cho phép). Không hỏi người dùng giữa chừng: điểm chưa chắc thì chọn cách đúng nhất theo luật +
  NGUYÊN TẮC GIAN PHÒNG, ghi vào "Cần người dùng chốt".
- PHẢN BIỆN: thấy runbook, thiết kế P1, lời người dùng hay phiên trước dẫn tới kết quả sai thì nói thẳng kèm bằng chứng (toạ độ, log, ảnh).
- Repo nằm trong OneDrive: file vừa ghi có thể bị khoá vài giây ⇒ thử lại (cả sổ phiên khi hai phiên cùng ghi).
- Báo cáo tiếng Việt, ngắn, số liệu cụ thể, đường dẫn ảnh; chưa chạy / chưa đạt thì nói rõ.

**Hạn mức.** Cửa sổ 5 giờ ≥ 98 % hoặc ngữ cảnh tới 40 % cửa sổ mà app chưa tự compact ⇒ dừng ở bước gần nhất: commit CHỈ KHI không hồi quy (không thì để nguyên cây),
báo cáo + sổ "DỪNG — hạn mức" / "DỪNG — ngữ cảnh" (dở ở đâu, bước tiếp cụ thể). Chạy TỰ ĐỘNG (dòng TRẠNG THÁI): KHÔNG tự hẹn giờ, kết thúc
lượt; phiên điều phối hẹn giờ rồi nhắn làm tiếp (hạn mức) hoặc mở phiên mới cùng prompt (ngữ cảnh). Chạy TAY: ngữ cảnh < 40 % thì CronCreate MỘT
lần, vài phút sau `resetsAt`, trong CHÍNH phiên này để làm tiếp (QUY TẮC SỐ 1); ngữ cảnh ≥ 40 % thì không hẹn, báo người dùng dán lại đúng prompt
vào phiên mới.
NGOẠI LỆ QUY TẮC SỐ 1 cho P1–P7 (chờ người dùng duyệt, xem TRẠNG THÁI): không ghi TIEN_DO / LICH_SU, không push; trạng thái nằm ở sổ + nhật ký
+ báo cáo (OneDrive đồng bộ). Chỉ P8 ghi sổ sách + push.
Ngân sách tuần (gói Pro tính theo % hạn mức, không theo giá API): ghi % tuần vào sổ ở P2 và P3. Cuối P3 mà tuần ≥ 75 % ⇒ ghi sổ "BỎ P4",
prompt kế tiếp là P5; P6 làm luôn phần kiểm của P4 và coi "gộp review vòng 1: KHÔNG". Tuần ≥ 85 % ⇒ xong phiên đang chạy thì dừng, chờ reset tuần.

## C. Việc từng phiên

### P1 · Fable 5.2 · high — DUYỆT HƯỚNG SỬA + THIẾT KẾ LUẬT (không sửa mã, ≤ 45 phút) — thư mục `TH/P1_thiet_ke/`
Không chạy accoreconsole / test, không sửa mã. Được sửa mục C (P3–P8) của runbook nếu thấy sai / thiếu: ghi "(P1 sửa 02/12: ...)" cạnh chỗ sửa,
soát lại mục A cho khớp (cổng, thư mục), commit riêng file runbook TRƯỚC khi ghi sổ XONG.
Đọc: TRUONGHOC_DXF.md mục 2–6; DIEU_TRA_01_12.md; `dap_an_tham_chieu_dwg_t2.txt`; CHOT_NGUOI_DUNG.md (các mục ở mục B); tri thức grep (khép khe,
dung sai, chữ T, cửa sổ, hành lang bên, sân trong, ô X, dauXuyen); mã: `CacMat` (`sed -n '2540,3104p' NhanVung.cs`, đọc theo đoạn) + chỗ xử lý khe /
cửa (`cuaTrong`, `dauXuyen`, bước 1c nối đầu hở, `CuaCham`); 7 ảnh `xem_01_12/truonghoc/anh/`.
LÀM:
1. Từng chỗ sai (TRUONGHOC_DXF mục 2, #1–#6) và hướng sửa (a)–(d): đồng ý / sửa lại / bác, lý do từ mã + luật. Chọn MỘT cách cho (a) (độ phủ
   khe tính bằng hợp hộp cửa + nét thẳng hàng, hay coi nét cửa sổ thẳng hàng mặt tường như nét tường) và cho (b) (dung sai chữ T bao nhiêu,
   vì sao không nối nhầm vách hai nét).
2. Mỗi luật sẽ đổi: hàm nào, điều kiện chính xác (giả mã ≤ 10 dòng), ca DƯƠNG + ca ÂM (tên + hình học đủ để P3 dựng), bản vẽ mốc nào có thể
   đổi + kỳ vọng.
3. Gốc chưa rõ (#4 bảy cầu 2,1 m cắt hành lang tây, #5 sảnh + thang 140,74, #6 137,97, hai nét dọc 9,3 m trong phòng 78,31): giả thuyết xếp
   theo khả năng + cách P3 kiểm (lệnh / log cụ thể).
4. Việc để mốc sau S11 / N1 (nét lam xiên `N_THAY*`, lô gia ngoài kính): thiết kế (a) không được làm khó việc đó.
5. Câu cần người dùng chốt: tối đa 5, mỗi câu có ĐỀ XUẤT MẶC ĐỊNH (người dùng trả "theo đề xuất" là P3 làm theo).
RA: `TH/P1_thiet_ke/thiet_ke.md` (mục D + các phần trên).

### P2 · Sonnet 5.5 · low — BASELINE máy này (không sửa mã; chạy song song P1 được) — thư mục `TH/P2_baseline/`
1. `git status --short` (chỉ được có các file "không đụng" ở mục B + diff runbook do P1 sửa); ghi HEAD, tên máy, acad.exe có đang chạy không.
2. Chạy nền lần lượt chay_thu.ps1 rồi thu_mcp.ps1 (máy ADMIN: `ACAD_DIR` trong cùng lệnh), log vào `TH/P2_baseline/`.
3. Báo cáo: tổng DAT / LOI / BO; tên từng LOI / BO + dòng log; thời gian dựng phòng bản vẽ thật (khung 6 ... s, ngưỡng 15 s); thu_mcp;
   % 5 giờ + % tuần lúc xong (ghi cả vào sổ).
Không sửa gì, không commit.

### P3 · Opus 5.5 · high — SỬA 1/2: KHÉP MẶT ĐÚNG — thư mục `TH/P3_sua1/`
Vai: `07_CAD/.claude/agents/cad-lap-trinh.md`. Bạn là phiên DUY NHẤT đang sửa mã 07_CAD (P1, P2, P4, P6 không sửa mã), không cần hỏi lại.
Bỏ bước 6 của file vai (build.bat, TIEN_DO, LICH_SU); thêm file mã mới thì ghi vào báo cáo để P8 thêm dòng README.
Đọc trước (một lượt): `TH/P1_thiet_ke/thiet_ke.md` (thiết kế + câu trả lời người dùng trong prompt), `TH/P2_baseline/bao_cao.md`,
DIEU_TRA_01_12.md mục 1–3, bảng "Sửa gì thì vào đâu" trong `07_CAD/README.md` (grep tiêu đề), `07_CAD/.claude/skills/tkpccc-cad-console/SKILL.md`,
mục "GHI NHỚ KỸ THUẬT" của TIEN_DO.md (grep -n tiêu đề, đọc từ đó tới hết file). Ảnh soi của lần chạy thử 01/12 ở `TH/sua1/anh/soi/` dùng lại được.
MỤC TIÊU: sau `CacMat` (log MAT của DLL gỡ lỗi) MỌI phòng của truonghoc.dxf là MẶT KÍN RIÊNG như bản DWG cũ (toạ độ hệ DXF):
- phòng học 1 [254463,41872,264163,51172], phòng học 2 [264363,41872,274063,51172];
- phòng 78,31 [289663,41872,298083,51172] (nay rò ra ngoài nhà);
- phòng 79,98 [242363,41872,250963,51172] TÁCH khỏi lỗ thông tầng X [223163,12772,242163,44772];
- hành lang tây [235263..237363 × 59992..99672] KHÔNG bị cắt ngang (cầu 2,1 m).
Không làm mất khép đúng ở chỗ khác.
HƯỚNG SỬA: theo `thiet_ke.md`. P1 không chọn được một cách cho (a) / (b) thì chọn theo bằng chứng (log, ảnh) và ghi lý do. Được BÁC thiết kế
nếu có bằng chứng tốt hơn (ghi rõ). Ba ràng buộc:
- (b) dung sai mới chỉ áp cho khe từ ĐẦU NÉT tới thân nét kia (chữ T, góc L); hai nét SONG SONG cách 20–60 mm là bề dày vách, không nối thành mặt.
- (c) chạm `dauXuyen` thì không làm hỏng luật Karaoke ABC 21/11 (hành lang thẳng hàng): xem lại ca Karaoke trong chay_thu.
- (d) gốc bảy cầu hành lang tây: tìm tối đa khoảng 45 phút; không ra thì ghi giả thuyết đã loại + bằng chứng, chuyển P5 / người dùng, KHÔNG vá.
QUY TRÌNH:
1. Build DLL gỡ lỗi từ cây hiện tại (`TH/cong_cu/patch_log.py` → bản vá trong `TH/P3_sua1/` → `xem_01_12/build.ps1 -Src ... -Out ...`), chạy
   truonghoc + log, thử giả thiết bằng `flood.py` / `leak.py` trước khi sửa C#. Bản gỡ lỗi KHÔNG vào repo.
2. Sửa mã THẬT trong repo (gốc dùng chung).
3. Sau MỖI lần sửa: chạy lại truonghoc (log MAT, ảnh) VÀ khung 6 (63 vùng 4446,32 m²): khung 6 không đổi nếu không có lý do luật.
4. Ca DƯƠNG + ca ÂM trong chay_thu cho từng luật khép mới. Ca âm tối thiểu: khe rộng không cửa, không nét cửa sổ vẫn KHÔNG khép (KOCHAM 17/11,
   khung 6 lớp học 7,7 m, E41); hai nét song song cách 20–60 mm không nối thành mặt.
5. Cuối: chay_thu + thu_mcp không hồi quy so baseline P2; thời gian khung 6 trước / sau; ảnh TRƯỚC / SAU các chỗ sửa (`xem_01_12/ve2.py` hoặc
   `12_KET_QUA/NHAN_VUNG_30_11/sua_khung6/ve.py`) vào `TH/P3_sua1/anh/`; đọc lại CHOT_NGUOI_DUNG.md (các mục ở mục B) rồi commit cục bộ (chỉ file
   của mình); % tuần vào sổ (luật "BỎ P4" ở mục B).
PHẠM VI: dừng ở "mặt kín đúng + không hồi quy + ca âm / dương". Phân loại mặt (sân trong, hành lang bên, lỗ X, sảnh + thang) là việc P5:
thấy lỗi phân loại thì ghi vào "VIỆC CHO PHIÊN SAU", không sửa.

### P4 · Fable 5.2 · medium — KIỂM CHÉO 1 (không sửa mã, ≤ 30 phút) — thư mục `TH/P4_kiem1/`
Đọc: `thiet_ke.md` (P1), `TH/P3_sua1/bao_cao.md`, diff mã từ BASE tới commit của P3 (lệnh ở mục B; tri thức đọc lướt), ảnh trước / sau trong
`TH/P3_sua1/anh/`, baseline P2. Số chay_thu lấy từ LOG của P3 bằng grep, không lấy từ chữ báo cáo.
KIỂM: (1) sửa đúng gốc, không vá theo toạ độ, ngưỡng có lý do; (2) luật mới khớp NGUYÊN TẮC GIAN PHÒNG và thiết kế P1 (lệch thì lệch đúng hay
sai?); (3) ca ÂM đủ chặn bắt nhầm chưa: nghĩ 3 hình dễ bị bắt nhầm nhất, chay_thu đã có ca tương ứng chưa; (4) mốc đổi có lý do luật;
(5) chay_thu / thu_mcp so baseline; (6) P5 cần biết gì.
Không chạy cả bộ test; được chạy nhanh truonghoc / khung 6 bằng `xem_01_12` tối đa 2 lần để xác nhận một nghi vấn. Không sửa mã, không commit.
RA: `TH/P4_kiem1/bao_cao.md`: ĐẠT / CHẶN (P5 phải sửa trước) / NÊN SỬA / GHI CHÚ, mỗi mục có bằng chứng + "VIỆC CHO PHIÊN SAU".

### P5 · Opus 5.5 · high — SỬA 2/2: PHÂN LOẠI + CA TEST + TRI THỨC — thư mục `TH/P5_sua2/`
Vai: như P3 (phiên DUY NHẤT sửa mã; bỏ bước 6 của file vai). Đọc: `TH/P3_sua1/bao_cao.md`, `TH/P4_kiem1/bao_cao.md` (nếu không "BỎ P4"),
`thiet_ke.md` phần phân loại, DIEU_TRA_01_12.md mục 4–5, `dap_an_tham_chieu_dwg_t2.txt`.
LÀM:
0. CHẶN + NÊN SỬA rõ ràng của P4 làm TRƯỚC (thấy P4 sai thì phản biện có bằng chứng).
1. Build DLL từ cây hiện tại, chạy truonghoc (`rai_phong BC_KHOI chi_vung`, `xem_01_12/truonghoc/th.json`), so TỪNG vùng với đáp án tham chiếu
   bằng ảnh phóng đúng chỗ. Đáp án tham chiếu còn lỗi đã biết (dải tây 10,85 / 39,25 = N1 / S11, KHO 8,36 = N4): so trên luật, không chép lỗi cũ.
2. Còn sai thì tìm gốc rồi sửa gốc: sân trong (dòng `bo_san_trong`; DWG cũ tách sân ~2992 m²; mặt 3349 gồm hành lang nam + sân: cần điều kiện
   gì khi có hành lang nam bao quanh), lỗ thông tầng X 19 × 32 m (603 m², `o_x`, không vùng), hành lang tây = hành lang bên (không vùng báo cháy;
   nét lan can ranh sân y = 54222–54372 không vào tập nét — DIEU_TRA), sảnh + thang + hành lang (mặt 140,74 → vùng 135,50; DWG cũ sảnh 77,14
   tách khỏi thang), 137,97 (bản vẽ không có tường ngăn thì ĐÚNG là một vùng — ghi, không sửa), dải tây 13,24, và gốc bảy cầu nếu P3 chuyển sang.
   Cái nào theo luật là đúng hoặc chưa chốt: giữ + ghi "Cần người dùng chốt" kèm ảnh.
3. Chạy SPRINKLER trên truonghoc (mã `SPR_DAU_DOWN`, `s` 3,6; đã chốt: sân trong, tam cấp, WC không vùng; hành lang bên + thang hở còn vùng,
   chờ người dùng chốt) và kiểm không sai.
4. Phép kiểm MỚI trong `07_CAD/04_KIEM_THU/chay_thu.ps1` cho truonghoc.dxf theo quy ước các ca bản vẽ thật (file nguồn ở `file_cad_test`,
   gitignore; mở DXF bằng accoreconsole `/i *.dxf` hoặc bản DWG đổi qua `xem_01_12/dxf_sang_dwg.ps1`; thiếu file thì dòng "BO ... khong co"):
   khoá số vùng, tổng m², m² hai phòng học PHẢI có, KHÔNG vùng ≥ 300 m², dòng `bo_san_trong` / `o_x` / `bo_hanh_lang_ben`.
5. Tri thức `07_CAD/01_TRI_THUC_VE/nhan_dang/*.md` cho mọi luật mới / đổi (cả của P3 nếu chưa ghi): nguồn "người dùng 01/12 truonghoc.dxf",
   lý do, ca thử. `07_CAD/01_TRI_THUC_VE/TU_VUNG.md` / SKILL `tkpccc-ve-cad` nếu thao tác đổi.
6. Cuối: như P3 bước 5 (thư mục `TH/P5_sua2/`).

### P6 · Fable 5.2 · high — REVIEW MỐC + SOÁT ẢNH (không sửa mã) — thư mục `TH/P6_review/`
Vai: `07_CAD/.claude/agents/cad-review.md` (cách báo CHẶN / NÊN SỬA / GHI CHÚ), nhưng BỎ bước chạy cả bộ chay_thu + thu_mcp của file vai
(P8 chạy độc lập); model + effort theo runbook, không theo frontmatter. Chỉ ghi vào `TH/P6_review/`, không commit, không sửa mã.
PHẠM VI: diff mã của mốc (lệnh ở mục B; commit P3, P5, P7). Dòng TRẠNG THÁI đầu file có đúng chuỗi "gộp review vòng 1: CÓ" và sổ không có
"BỎ P4" ⇒ thêm `git diff ec84bd0..26ff9ad -- 07_CAD ':(exclude)07_CAD/00_QUAN_LY_DU_AN' ':(exclude)07_CAD/19_TINH_TOAN_PCCC'` (sửa 1/4–4/4:
`09bbbef`, `8cc87c7`, `5793370`, `26ff9ad`; báo cáo `12_KET_QUA/NHAN_VUNG_30_11/sua|sua_hanh_lang|sua_khung7|sua_khung6/bao_cao.md`; review +
soát ảnh trước đó: `review/bao_cao.md`, `soat/bao_cao.md`). Không thấy đúng chuỗi đó ⇒ coi là KHÔNG, ghi vào báo cáo. Sổ có "BỎ P4" ⇒ làm
luôn các mục kiểm của P4 cho phần P3.
Đọc: báo cáo P3, P4, P5 (+ P7); baseline P2.
KIỂM (theo thứ tự):
1. Số chay_thu / thu_mcp lấy từ LOG của P5 / P7 bằng grep (`DAT|LOI|BO|TAT CA DAT|giay`), không lấy từ chữ báo cáo. Đọc
   `git diff 26ff9ad..HEAD -- 07_CAD/04_KIEM_THU/chay_thu.ps1`: mọi kỳ vọng mốc bị đổi (khung 5 / 6 / 7, Karaoke, Quyết Thắng, nhà phố, 44 nhà thử,
   TESTVUNGBCHAY) phải có luật giải thích ⇒ BẢNG MỐC ĐỔI bắt buộc.
2. Chạy độc lập (≤ 3 lần, bằng `xem_01_12`): truonghoc (báo cháy `BC_KHOI chi_vung` + sprinkler) và khung 6.
3. Soi mã: toạ độ / ngưỡng viết cứng riêng truonghoc (CẤM); ngưỡng mới có chú thích lý do; C# 5; ngoại lệ; hiệu năng (thời gian khung 6 P2 → P5);
   ca âm + dương; tri thức khớp mã.
4. PHÁ luật mới: dựng tối đa 3 ca nhỏ (spec / script trong `TH/P6_review/`) cố ý để luật khép khe / dung sai mới BẮT NHẦM (phòng rộng nối nhau
   qua ô mở có nét lạ thẳng hàng; hai phòng cách vách mỏng 30–60 mm; khe không cửa 4 m giữa hai tường) hoặc BỎ SÓT; báo ca nào sai.
5. SOÁT ẢNH (thay phiên soát ảnh riêng, theo CÁCH LÀM 01/12): mọi vùng truonghoc ở bước 2 so luật + NGUYÊN TẮC GIAN PHÒNG + đáp án tham chiếu;
   ảnh trước / sau của P3, P5. Bảng SAI LUẬT riêng.
RA: `TH/P6_review/bao_cao.md`: kết luận ĐẠT / CHƯA ĐẠT; CHẶN / NÊN SỬA / GHI CHÚ, mỗi mục có bằng chứng (file:dòng hoặc ca chạy); bảng mốc đổi;
bảng SAI LUẬT; số truonghoc chạy độc lập. Dòng sổ: "ĐẠT" hoặc "CHẶN n".
Lượt KIỂM LẠI (sau P7): chỉ kiểm các CHẶN / lỗi P7 đã sửa + chạy lại truonghoc / khung 6; ghi `TH/P6_review/kiem_lai.md`. Vẫn còn CHẶN ⇒ KHÔNG
mở P7 lần hai: sổ "CHẶN n — CHỜ NGƯỜI DÙNG", liệt kê CHẶN + đề xuất (sửa tiếp / chấp nhận / lùi commit), người dùng quyết.

### P7 · Opus 5.5 · high — SỬA CHẶN CỦA P6 / LỖI CỦA P8 — thư mục `TH/P7_sua_chan/`
Vai: như P3 (phiên DUY NHẤT sửa mã; bỏ bước 6 của file vai). Nguồn lỗi: dòng cuối của P6 là "CHẶN n" ⇒ đọc `TH/P6_review/bao_cao.md` (CHẶN,
NÊN SỬA, GHI CHÚ); dòng cuối của P8 là "CHƯA ĐẠT" ⇒ đọc `TH/P8_dong/bao_cao.md`, chỉ sửa LOI / BO P8 nêu. Đọc thêm báo cáo P5.
Sửa đúng gốc từng lỗi; NÊN SỬA làm nếu rõ và an toàn; cập nhật ca chay_thu + tri thức nếu đổi luật; không làm lại phần đã đúng, không đổi chỗ
nguồn lỗi không nêu. Cuối: như P3 bước 5 (thư mục `TH/P7_sua_chan/`); prompt kế tiếp: P6 lượt KIỂM LẠI, rồi P8.

### P8 · Sonnet 5.5 · medium — KIỂM ĐỘC LẬP + ĐÓNG MỐC — thư mục `TH/P8_dong/`
1. `git status`, `git log --oneline 26ff9ad..HEAD`: đủ commit của P3, P5 (P7); cây không có diff lạ.
2. Chạy nền chay_thu + thu_mcp; so baseline P2 và số của P5 / P7. Rồi ở gốc repo: `npm test` và
   `python -m pytest 06_THAM_DINH_PDF/test .claude/skills 10_DRIVE/test -q` (lỗi có sẵn từ trước thì ghi rõ, không sửa).
   Có LOI / BO mới ⇒ DỪNG: báo cáo liệt kê lỗi, sổ "CHƯA ĐẠT", báo người dùng dán prompt P7; không ghi sổ sách, không push.
3. Ảnh: chạy lại bộ xem `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12/` (`sh chay_het.sh` rồi `python ve_het.py`; cách dùng trong `INDEX.md`) và ảnh
   truonghoc; chép 6–10 ảnh trước / sau đáng xem vào `TH/P8_dong/anh_gui/` kèm một dòng chú thích mỗi ảnh.
4. Không có acad.exe đang chạy: `07_CAD\build.bat` (máy ADMIN: `ACAD_DIR`) rồi `07_CAD\04_KIEM_THU\thu_gui.ps1`; AutoCAD còn mở thì ghi
   "chưa build.bat / thu_gui (AutoCAD đang mở)".
5. Sổ sách, đọc ít: `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` thêm mục MỚI ngay SAU khối tiêu đề (đọc 60 dòng đầu; chèn trước mục `## ` đầu tiên;
   ≤ 15 dòng: kết quả, số liệu, cần chốt, việc tiếp) và sửa dòng trỏ "tiếp tục sửa báo cháy" trong khối tiêu đề về trạng thái sau mốc;
   `LICH_SU.md` thêm mục ở CUỐI (đọc 40 dòng cuối); `TRUONGHOC_DXF.md` cập nhật mục 0 + 6; dòng TRẠNG THÁI đầu runbook này; sổ phiên.
   Thêm dòng README cho file mã mới nếu báo cáo P3 / P5 / P7 có nêu.
6. Commit đúng file (không `-A`), push (`git push`; lỗi đăng nhập thì báo người dùng chạy trong tab Terminal).
7. Trả lời người dùng: số liệu trước → sau, gửi ảnh (SendUserFile), câu cần chốt gom từ mọi báo cáo; máy ADMIN thì nhắc trả SECURELOAD về "1".

## D. MẪU báo cáo, nhật ký, dòng sổ
Báo cáo `TH/<Pn_ten>/bao_cao.md`:
```text
# Pn <tên việc> — XONG | CHƯA XONG | DỪNG (<lý do>)
- Model · effort · máy · giờ bắt đầu → xong · % 5 giờ / % tuần lúc xong:
- Commit: <hash ngắn, hoặc "không">
- Bảng mục (P3, P5, P7): mục (a)–(d) / #1–#6 / CHẶN → đã sửa (file:dòng, phép kiểm) | bác + lý do | chờ người dùng
- Đã làm khác: (gạch đầu dòng)
- Số liệu: chay_thu <DAT / LOI / BO, LOI nào, file log>; thu_mcp <...>; truonghoc <số vùng, tổng m², tiêu chí đạt / chưa>; khung 6 <...>; thời gian khung 6 <...>
- Mốc đổi: <ca: trước → sau (luật)>
- Ảnh: <đường dẫn + 1 câu>
- Cần người dùng chốt: (mỗi câu có đề xuất mặc định)
- Chưa kiểm / rủi ro:
- VIỆC CHO PHIÊN SAU: (làm gì, đọc gì, tránh gì — cụ thể)
```
Nhật ký `TH/<Pn_ten>/nhat_ky.md`: mỗi bước xong một dòng `hh:mm | bước | file đã sửa | lệnh test đang chạy + file log`.
Dòng sổ: `| Pn | model · effort | máy | dd/mm hh:mm → hh:mm | trạng thái | commit | TH/<Pn_ten>/ | kế tiếp |`.
Trạng thái dùng đúng các chữ: ĐANG CHẠY, DỪNG, XONG, XONG không hồi quy (chay_thu a DAT / b LOI / c BO), BỎ P4, ĐẠT, CHẶN n,
CHẶN n — CHỜ NGƯỜI DÙNG, CHƯA ĐẠT; kèm % tuần ở P2, P3.
