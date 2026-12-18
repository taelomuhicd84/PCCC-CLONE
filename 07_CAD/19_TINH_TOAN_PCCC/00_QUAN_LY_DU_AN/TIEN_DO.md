# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.

## ▶ CHẠY TIẾP TÍNH TOÁN (người dùng gõ "chạy tiếp tính toán" ⇒ làm theo mục này; ghi 18/12 tối, máy HP)

Quy trình (đọc trước, đủ dùng làm runbook): skill `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/SKILL.md`. Bản đồ file: `../README.md`.

**Đang ở đâu:** đợt THỦY LỰC + SƠ ĐỒ KHÔNG GIAN (`05_NEN_TANG_TINH` + `10_THUY_LUC`) **ĐÃ MERGE vào `main` 18/12 tối** (fast-forward tới `2cb964c`, 52 file trong 19_;
trước đó merge `main` vào nhánh trong worktree rồi test tổng). Mã viết xong, review 2 vòng, 0 CHẶN. Đang CHỜ NGƯỜI DÙNG chốt (việc 1 dưới).
- Mã: `main` `07_CAD/19_TINH_TOAN_PCCC/`. Worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc` = `2cb964c`) GIỮ để viết mã tiếp khi phiên
  báo cháy đang sửa cây chính; trước khi viết: trong worktree `git merge main`.
- Lệnh trong plugin (build `main` tự gom 19_): `PCCC_TINHTOAN`, `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG`, `PCCC_TT_SODOKG`
  (chưa khai `DS_LENH` / `PackageContents.xml`: việc tích hợp 9.2).
- Test tổng 18/12 tối trên kết quả merge (log `%TEMP%\tt_test_tong_1812c`): `thu_tinh_toan` TAT CA DAT **1507 ca**; `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT;
  `thu_mcp` TAT CA DAT; `chay_thu` 6 LOI; `kiem_lien_ket` 12 lỗi, 39 cảnh báo.
- **Lỗi CÓ SẴN được chấp nhận** (không do 19_): `chay_thu` đúng 6 LOI ca nhận vùng báo cháy — `hoc_bao_chay khung 7`, `hoc_bao_chay khung 6 SPRINKLER`,
  `TESTVUNGBCHAY quet tang 1 + lung`, `nha pho goc (INSUNITS 1)`, `nha pho: P.101 8,3`, `Khoi cung 9 (a)-(c)`; đối chứng: chạy ở `main` HEAD `c23eb5f` (chưa có 19_)
  ra y hệt 6 LOI. `kiem_lien_ket`: 12 lỗi đều ở skill phiên khác (`tkpccc-chon-vung` 6 đường dẫn chết + thiếu model/effort, `tkpccc-hsnt` 2, `tkpccc-ghi-chu-ban-ve` 1,
  `tkpccc-cad-console` `TKPCCC.Mcp.exe` 1). Lỗi mới ngoài danh sách này ⇒ sửa tới khi đạt.

**VIỆC KẾ (theo thứ tự):**
1. CHỜ NGƯỜI DÙNG (đã báo 18/12 tối): (a) 17 câu `KE_HOACH_THUY_LUC.md` mục 9.3 (đang chạy theo mặc định trong ngoặc); (b) GHI CHÚ để lại review vòng 2
   (`REVIEW_THUY_LUC.md` mục 3, nhất là thao tác "Xác nhận DN" khi DN đoán); (c) thử tay UI 7.6 trên AutoCAD thật (hộp thoại, nút ?, xem 3D; `thu_gui.ps1` chỉ khi không
   mở AutoCAD nào); (d) cho phép làm tích hợp file chung 9.2 khi phiên báo cháy rảnh (`DS_LENH`, `PackageContents.xml` 7 lệnh, `build.bat` chép `tinh_toan`,
   `chay_thu.ps1` gọi `thu_tinh_toan.ps1`, nút `BangChinh`, `kiem_lien_ket` loại `04_KIEM_THU_TINH`) — các file này đang có việc dở chưa commit của phiên khác.
2. Người dùng trả lời ⇒ sửa theo chốt trong worktree (agent `cad-lap-trinh`), test tổng, merge như skill, ghi sổ.
3. Người dùng gõ "chạy tiếp tính toán" mà chưa trả lời ⇒ giữ mặc định 9.3, sang phép tính kế (Bước 2 tạm hoãn từ 07/12): soát lại `workflow/buoc2_phep_tinh.js`
   theo khung `05_NEN_TANG_TINH` thật (khung 1F đã làm cùng thủy lực; script viết 01/12 theo khung dự kiến), chạy TỪNG phép tính một (không 12 chuỗi cùng lúc: 429).
Luật nhịp (14/12): xong mỗi task nhỏ ⇒ ghi TIEN_DO + LICH_SU, commit, push, sang phiên mới.

## 07/12 (máy HP) — VIỆC MỚI: THỦY LỰC + SƠ ĐỒ KHÔNG GIAN 3D (người dùng giao, thay thứ tự cũ)
- Người dùng 07/12: lấy hết kho FP (plugin, LISP, tri thức); làm TRƯỚC tính thủy lực (sprinkler TCVN 7336:2021 + họng nước vách tường) và
  SƠ ĐỒ KHÔNG GIAN TÍNH TOÁN 3D (vẽ luôn lên AutoCAD) trong `19_TINH_TOAN_PCCC`, tham khảo `07_CAD/20_Tinh_PCCC` (phiên khác làm 02–03/12, chưa commit).
  Cấu trúc như thư mục mẹ: thủy lực + 3D chỉ là MỘT hạng mục nhỏ ⇒ `10_THUY_LUC/` (theo bảng `../README.md`) trên khung chung `05_NEN_TANG_TINH/`.
- Bước cũ (Bước 1 K1–K4 + 1F với phép tính mẫu 16, Bước 2 12 phép tính) TẠM HOÃN; khung 1F làm cùng thủy lực (thủy lực là phép tính mẫu thay 16).
- Đang chạy: khảo sát 5 mảng (run `wf_e192ece1-633`, phiên VS Code 6b42f63e): R1 kho FP → `khao_sat/D_kho_fp.md`; R2 nguyên văn TCVN 7336:2021 →
  `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md` + `khao_sat/H_tcvn7336_nguon.md`; R3 đánh giá 20_ → `khao_sat/E_tham_khao_20.md`;
  R4 đặc tả chuyển lõi `thuy_luc.ts` sang C# → `khao_sat/F_loi_thuy_luc_port.md`; R5 API CAD → `khao_sat/G_api_cad_thuy_luc.md`.
- Tiếp theo: thiết kế `KE_HOACH_THUY_LUC.md` (+ phản biện) → viết mã trong worktree `tinh-toan-pccc` (cây chính có mã dở S1 báo cháy + 20_ chưa commit,
  không đụng) → review đối kháng + test → merge `main`, commit, push. Bị ngắt: xem file nào trong `khao_sat/` đã có, chạy lại phần thiếu.
- **Người dùng CHỐT 07/12 11:10 (thắng mọi mặc định trong thiết kế):** (1) plugin có màn XEM 3D RIÊNG; xuất ra CAD là TRỤC ĐO 2D (vẽ phẳng, trông 3D),
  KHÔNG vẽ 3D thật vào CAD; (2) mạng ống có đủ tuỳ chọn: nhánh cụt, mạng vòng (B.2.12), NHIỀU TẦNG TỰ NỐI ống đứng giữa các mặt bằng;
  (3) CÓ chế độ tính nhanh không cần bản vẽ (chép lõi `thuy_luc.ts` sang C#, ca vàng khớp web); (4) nhập liệu bằng HỘP THOẠI, mỗi dòng có nút "?".
  Thiết kế `wf_b503d8b7-25a` CHẾT lúc 11:08 (phiên bị nạp lại, chưa ghi file) ⇒ 11:35 chạy lại `wf_bad37df1-f24` đã kèm 4 điểm này
  (script `tt-thuy-luc-thiet-ke-v2.js` trong thư mục phiên); kế hoạch ghi dần vào `KE_HOACH_THUY_LUC.md`. Đừng nạp lại cửa sổ VS Code khi workflow đang chạy.
  11:51 kiến trúc sư chạm hạn mức (429) sau khi ghi xong mục 1; 15:35 chạy lại `wf_efab5105-ea4` (script `workflow/tt-thuy-luc-thiet-ke.js`, giữ mục 1, viết tiếp 2–9).
- 16:45 THIẾT KẾ XONG: `KE_HOACH_THUY_LUC.md` (141 KB, mục 1–10; 44 file chia W1–W6; 15 điểm mặc định ở 9.3 chờ người dùng chốt cuối đợt).
  2 phản biện lỗi 503 ⇒ chạy lại (resume `wf_efab5105-ea4`, thêm phản biện 3 "đầy đủ + người dùng + chia việc"), rồi bước sửa.
- Viết mã: script `workflow/tt-thuy-luc-viet-ma.js` (đã chạy thử với agent giả): sóng 1 W1∥W2∥W3∥W6 (bước 0 trước) → commit mốc → sóng 2 W4∥W5 → mốc →
  tích hợp + test (build worktree, chay_thu/thu_mcp/kiem_lien_ket với TKPCCC_DU_LIEU) → mốc → review 5 góc Opus max → kiểm chứng đối kháng → sửa, lặp tới
  khi hết lỗi (≤ 3 vòng) → chốt commit nhánh `tinh-toan-pccc`. Chạy: `Workflow({scriptPath: <script>, args: {chia_viec: <kết quả thiết kế>}})`;
  bị 429/503 thì resume `resumeFromRunId` (việc đã xong lấy từ cache). Sau đó phiên điều phối merge `main` (chỉ file 19_), sổ sách, push.
- 07/12 tối: 3 phản biện XONG (13 CHẶN, 41 NÊN SỬA): S1 sai (UI.dll ĐÃ có `[assembly: CommandClass]` ⇒ lệnh UI 19_ phải khai), `HangB2` khai 2 file,
  bộ giải "hàm mở" lồng nhau tăng theo hàm mũ (treo), mạng vòng chỉ một nút treo + μ ≥ 2 chặn nhà nhiều tầng, kiểm áp max đặt ở chỗ áp thấp nhất,
  nhập tầng bằng dòng lệnh trái chốt hộp thoại, `chonSoDau` C# còn Ω 12/9, bước 0 chưa đủ song song. Bước sửa chạm 429 (reset 20:30).
- 08/12 09:05: resume `wf_efab5105-ea4` chỉ chạy bước sửa (effort xhigh, gợi ý bộ giải toàn cục Newton cho vòng / nhiều tầng / nhiều cao độ + giữ B.2.10/B.2.12
  để trình bày và kiểm chéo). Xong ⇒ commit kế hoạch ⇒ chạy `workflow/tt-thuy-luc-viet-ma.js` với `args.chia_viec` của bước sửa.
- 08/12 09:25: thiết kế bản sửa 3 XONG + commit 9d13958 (push). ĐANG CHẠY viết mã `wf_3d558bda-4c8` (sóng 1 W1∥W2∥W3∥W6 → mốc → sóng 2 W4∥W5 → mốc →
  tích hợp → mốc → review 5 góc → sửa → chốt) trong worktree `tinh-toan-pccc`. Resume (429/503/phiên chết):
  `Workflow({scriptPath: "07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/workflow/tt-thuy-luc-viet-ma.js", resumeFromRunId: "wf_3d558bda-4c8", args: <nội dung
  workflow/tt-thuy-luc-chia-viec.json>})` — args PHẢI giống hệt để lấy cache. Phiên chết hẳn (khác phiên) thì xem `git -C <worktree> log` các commit mốc rồi chạy lại phần thiếu.
- 08/12 14:40: sóng 1 — W1 XONG (khung, `thu_tinh_toan.ps1 -PhepTinh 05` TAT CA DAT 130 ca), W2 XONG (1 lỗi còn: chờ W3 biên dịch; xin thêm
  `TsChonSoDau.CanhBao`, tham số `canhBao` cho `ThamSoTl.GhiDe`), W6 XONG (JSON thêm khoá `nguong` 13 ngưỡng có nguyên văn). W3 bị 429 lúc 09:52 (đã viết
  9 file, `GiaiMang.cs` 74 KB còn lỗi biên dịch) ⇒ 14:40 resume cùng run id + args (W1/W2/W6 lấy cache), ghi chú cho W3 ở `%TEMP%	t_W3ao_cao.md`.
- Luật mới 08/12 (người dùng): xong mỗi task nhỏ ⇒ ghi sổ + commit + push rồi để app auto compact (memory + CLAUDE.md gốc đã sửa).
- 08/12 chiều–tối: W3 xong ⇒ mốc `1b904b7` (sóng 1) ⇒ W4, W5 xong ⇒ mốc `89b88e8` (sóng 2) ⇒ TÍCH HỢP xong ⇒ mốc `07fcebf` (nhánh `tinh-toan-pccc`, chưa
  push/merge). Test tích hợp: `thu_tinh_toan.ps1` TAT CA DAT 1370 ca; `bien_dich_thu.ps1` OK (Cad.dll + UI.dll); `thu_cad_tinh.ps1` (accoreconsole quét → tính →
  vẽ) TAT CA DAT ca A–H; `thu_mcp.ps1` TAT CA DAT; `chay_thu.ps1` 2 LOI ca "nha pho" (07_KIEN_TRUC NhanVung — CÓ SẴN, dựng lại không có 19_ vẫn lỗi);
  `kiem_lien_ket.py` 1 LOI có sẵn (đường dẫn chết TKPCCC.Mcp.exe) + đúng 8 cảnh báo lệnh chưa khai (dự kiến). Còn: thử tay UI 7.6 trong AutoCAD thật;
  accoreconsole chưa phủ `PCCC_TT_VUNG` kiểu Chon và `PCCC_TT_NGUON`.
- Review vòng 1 (5 góc, Opus max) chạm 429 (reset 19:30 08/12) ⇒ 09/12 11:50 resume `wf_3d558bda-4c8` (cùng args): ĐANG CHẠY review → kiểm chứng → sửa → chốt.
  Sau chốt: phiên điều phối merge `tinh-toan-pccc` vào `main` (chỉ file 19_), cập nhật README 19_ (khối bản đồ W6 ghi trong báo cáo), sổ sách, push,
  báo người dùng 9 nhóm câu hỏi 9.3 + việc tích hợp file chung 9.2 + thử tay UI.
- 09/12 chiều: review vòng 1 XONG cả 5 góc (11 CHẶN + 27 NÊN SỬA; chặn tiêu biểu: Qbom chế độ tính nhanh khi Sửa R4, bảng phương án chụp trước khi Lưu,
  SuaTang ép cao sàn NaN → 0, đổi loại ống mất hàng đã chọn, thuyết minh thiếu "số thay vào" (TrinhBayTl/TrinhBayTs), Stt bước thuyết minh sai khi vùng đa giác,
  .scr tầng 1 Enter vẫn hỏi thêm tầng, tủ họng thiếu DN bị bỏ qua im lặng). Kiểm chứng chạm 429 (reset 16:40), mới xác nhận 1 lỗi.
- 14/12 10:20: resume `wf_3d558bda-4c8` (cùng args) ⇒ ĐANG CHẠY kiểm chứng → sửa → test → review vòng 2 → chốt. Nhánh worktree vẫn ở `07fcebf`, sạch.

- 14/12 10:55: DỪNG theo người dùng sau 4 nhóm sửa vòng 1 (bỏ bước test tổng vừa bắt đầu); mốc `0ba532b` (đã push nhánh). Việc kế: mục ▶ ở đầu file.

## 01/12 21:22 (máy ADMIN) — DỪNG THEO NGƯỜI DÙNG, BƯỚC 1 CHẠY DỞ
**Việc tiếp theo: chạy lại Bước 1 (cách ở dưới), xong thì chạy Bước 2 (script đã soạn sẵn).**
- Người dùng bảo dừng lúc 21:21; run Bước 1 `wf_d2f7fc89-8f0` (khởi chạy 21:10) đã dừng bằng TaskStop. Kết quả lúc dừng:
  - **K4 XONG** (kết quả trong journal của run): `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md` (223 dòng, CHƯA commit, chưa ai soát). FP không có mục văn bản
    `vb:tcvn-13456-2022`, nên chép từ khoảng 35 key `laws_get` CSDL pccc (verified). Còn 10 điểm cần PDF gốc (5.1.1 câu mở đầu + miễn, 5.1.2 đường > 2 m, 5.1.3 "lõi"/"lỗi",
    5.1.5 câu dẫn góc 60–90° + tiêu đề cột Bảng 1, 5.1.6, 5.2.1, 5.2.5 cả mục, 5.2.7 dòng h = L/Z, 5.2.9, ngày công bố). TCVN 7568-14:2025 C.2: FP
    `vb:tcvn-7568-14-2025#C.2.3` vẫn vỡ công thức (chưa chốt Fc có trong công thức không) ⇒ để nguyên `tcvn7568-14-2025.md:671`, cần PDF gốc.
  - **K3 DỞ**: `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` (170 dòng, chưa commit): H.1 + Bảng H.1 đủ, H.2 tới định nghĩa A, H.3 một phần; FP cắt cuối
    một số mục ("…"). File `tcvn-5687-2024-muc-7-g7.md` được nhắc nhưng CHƯA có; EN 12101-6, ASHRAE, QCVN 13, SP 7 chưa làm.
  - **K1** (TCVN 7336), **K2** (QCVN 06 PL C/E/D), **1F** (khung `05_NEN_TANG_TINH` + phép tính 16): chưa ra file nào (worktree vẫn 21a970c, sạch; chưa có `bao_cao/`).
- Chạy lại Bước 1:
  - Cùng phiên desktop `d33838ad` (máy ADMIN): `Workflow({scriptPath: "C:\Users\ADMIN\OneDrive\1_Claude\1_TKPCCC\07_CAD\19_TINH_TOAN_PCCC\00_QUAN_LY_DU_AN\workflow\buoc1_khung_tri_thuc.js", resumeFromRunId: "wf_d2f7fc89-8f0"})`
    (K4 lấy từ cache, các agent khác chạy lại từ đầu).
  - Phiên khác: sửa `workflow/buoc1_khung_tri_thuc.js` — bỏ K4 khỏi `VIEC_K`; thêm vào prompt K3: "file `tcvn-5687-2024-phu-luc-h.md` đã chép dở, đọc rồi chép TIẾP phần thiếu,
    không làm lại" — rồi `Workflow({scriptPath: ...})`. Ở máy HP: đổi `ROOT` về `C:\Users\HP\...`, `ACAD` về `C:\Program Files\Autodesk\AutoCAD 2021`, và có thể trả
    K1–K4 về nguồn PDF thư viện `D:\$.4. QC - TCVN` (khi đó chép luôn các điểm "cần PDF gốc" ở trên).
- Sau Bước 1: commit file 1K ở cây chính (chỉ đường dẫn mới), đọc `bao_cao/B1F_khung.md`, rồi chạy Bước 2:
  `Workflow({scriptPath: "<thư mục này>\workflow\buoc2_phep_tinh.js", args: {tri_thuc_moi: [file 1K], chua_chep: [phần 1K thiếu]}})` (đã chạy khô 5 tình huống, không treo;
  75–124 agent). Gồm: agent chuẩn bị (script test nhận phụ thuộc + chạy song song an toàn + quy ước `bao_cao/B2_0_quy_uoc.md`); 12 chuỗi (06–15, 17, 18): tri thức → soát
  2 góc (trích dẫn, toán) → sửa ≤ 2 vòng → mã (`cad-lap-trinh`) → review 2 góc (`cad-review`: mã / API, công thức / đột biến test) → sửa + xác nhận ≤ 2 vòng; 11, 12 chờ mã 10;
  14, 15 chờ mã 13; agent song song KHÔNG commit; cuối: hợp nhất (test toàn bộ, đề xuất khung, commit từng phép tính) → review cuối → sửa.
- Máy ADMIN: AutoCAD 2021 ở `F:\Autodesk\AutoCAD 2021` ⇒ mọi build / test đặt `ACAD_DIR=F:\Autodesk\AutoCAD 2021` (+ `TKPCCC_DU_LIEU` = gốc repo); `chay_thu.ps1` ở
  worktree với hai biến đó: TAT CA DAT (01/12 21:1x). KHÔNG có thư viện PDF `D:\$.4. QC - TCVN` (ở máy HP) ⇒ tri thức 1K lấy từ kho FP (`knowledge_search` mục
  `vb:<văn bản>#<mục>` + `knowledge_get`, `laws_*`); phần FP thiếu / chữ hỏng ghi "CHƯA CÓ NGUYÊN VĂN: cần PDF gốc".
- Worktree đã `git worktree repair` về đường dẫn ADMIN; về máy HP thì chạy lại `git worktree repair 07_CAD/.claude/worktrees/tinh-toan-pccc` từ gốc repo.
- Run `wf_301b8cee-67a` ở máy HP (mục 13:50 dưới) KHÔNG để lại gì.

## 01/12 13:50 (máy HP) — BƯỚC 0 XONG, BƯỚC 1 SẴN SÀNG CHẠY
- Bước 0 xong: 6 báo cáo khảo sát `khao_sat/` (A kiến trúc plugin, B API quét vùng, C1 nước + bơm, C2 khói, C3 công trình + thoát nạn, C4 điện + báo cháy).
  Thiết kế khung + thứ tự phép tính + điểm chờ người dùng chốt: `KE_HOACH.md`.
- Mã viết trong worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc`, tách từ 8cb5366). Test gốc ở worktree: `chay_thu.ps1` TAT CA DAT
  (3 phút 19 giây; đặt `TKPCCC_DU_LIEU` = gốc repo cây chính). Worktree đã có `01_TRI_THUC_TINH/00_MAU_TRI_THUC.md` (khuôn file tri thức = nội dung nút ?).
- **BƯỚC 1 ĐANG CHẠY từ 13:58** ở phiên desktop c8b026f8 (run `wf_301b8cee-67a`; phiên mới KHÔNG chạy lại kẻo hai agent cùng sửa worktree). Cùng phiên bị ngắt thì `Workflow({scriptPath: ..., resumeFromRunId: "wf_301b8cee-67a"})`. Lệnh gốc: `Workflow({scriptPath: "C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\19_TINH_TOAN_PCCC\00_QUAN_LY_DU_AN\workflow\buoc1_khung_tri_thuc.js"})`
  (đã chạy khô: 7 agent). 1F: `cad-lap-trinh` viết khung `05_NEN_TANG_TINH` + `04_KIEM_THU_TINH` + phép tính mẫu 16 → `cad-review` → sửa; song song 1K: 4 agent
  chép nguyên văn vào `01_TRI_THUC/` gốc (K1 TCVN 7336, K2 QCVN 06 PL C/E/D, K3 TCVN 5687 + EN 12101-6 + ASHRAE + QCVN 13 + SP 7, K4 TCVN 13456 + sửa C.2
  TCVN 7568-14). Báo cáo agent ghi `bao_cao/`. Bị ngắt: cùng phiên thì resume run id; phiên khác xem `bao_cao/`, `git -C <worktree> log`, file mới trong
  `01_TRI_THUC/`, sửa script bỏ phần đã xong rồi chạy lại.
- Sau Bước 1: phiên chính commit file tri thức 1K ở cây chính (chỉ đường dẫn mới), đọc `bao_cao/B1F_khung.md` (API khung) rồi viết workflow Bước 2
  (12 phép tính, mỗi phép tính: tri thức `01_TRI_THUC_TINH/NN.md` → `cad-lap-trinh` → `cad-review` → sửa; mỗi agent chỉ sửa thư mục phép tính của mình,
  kiểm bằng `bien_dich_thu.ps1 -PhepTinh NN` + `thu_tinh_toan.ps1 -PhepTinh NN`).
- Chưa hỏi người dùng các điểm chờ chốt (`KE_HOACH.md` mục cuối): làm trước bằng mặc định + tuỳ chọn trong bảng nhập, hỏi gộp khi báo kết quả.
- Lưu ý cây chính: phiên VS Code báo cháy (`830d4623`, workflow3 `wf_f1ab48f0-1ea`) hết hạn mức 5 giờ lúc 11:17, reset 14:10, sẽ tự chạy lại và sửa
  `07_KIEN_TRUC`, `09_PCCC`, `chay_thu.ps1`, `README.md` của 07_CAD. Không đụng các file đó; merge nhánh `tinh-toan-pccc` vào `main` ở Bước 3 khi họ đã commit.
- Phiên desktop c8b026f8 (gateway, không giới hạn 5 giờ) ở 31 % ngữ cảnh: phiên mới chỉ mở được khi người dùng nhắn (lượt tự động không được mở phiên),
  nên Bước 1 chạy tại đây; người dùng nhắn lần tới thì chuyển phiên mới ngữ cảnh sạch cho Bước 2.
