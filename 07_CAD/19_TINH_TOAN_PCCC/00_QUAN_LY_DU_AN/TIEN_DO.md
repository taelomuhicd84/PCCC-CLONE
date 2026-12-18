# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.

## ▶ CHẠY TIẾP TÍNH TOÁN (người dùng gõ "chạy tiếp tính toán" ⇒ làm theo mục này; ghi 18/12, máy HP)

**Đang ở đâu:** hạng mục THỦY LỰC + SƠ ĐỒ KHÔNG GIAN (`10_THUY_LUC` trên khung `05_NEN_TANG_TINH`) đã viết mã, tích hợp, review vòng 1, sửa vòng 1,
18/12 sửa 4 con_loi (việc 2, `9aa6ff2`); **18/12 chiều review vòng 2 + sửa XONG (việc 3, mốc `8436eff`, test tổng ĐẠT)** ⇒ **VIỆC KẾ = việc 4 (merge vào `main`)**.

**MÃ NẰM Ở ĐÂU (chưa merge vào `main`):**
- Worktree: `C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\.claude\worktrees\tinh-toan-pccc` — nhánh `tinh-toan-pccc` (ĐÃ push GitHub `origin/tinh-toan-pccc`).
  Máy khác / worktree mất: `git fetch origin` rồi `git worktree add 07_CAD/.claude/worktrees/tinh-toan-pccc tinh-toan-pccc`.
- Commit trên nhánh: `1b904b7` sóng 1 · `89b88e8` sóng 2 · `07fcebf` tích hợp (test TAT CA DAT) · `0ba532b` sửa review vòng 1 (test tổng 15/12 ĐẠT) · `9aa6ff2` sửa 4 con_loi (18/12) · **`8436eff` chốt review vòng 2 (mới nhất, 18/12 chiều, test tổng ĐẠT, đã push nhánh)**.
- Trong worktree, thư mục `07_CAD/19_TINH_TOAN_PCCC/`:
  | Thư mục | Nội dung |
  |---|---|
  | `05_NEN_TANG_TINH/cad` | khung chung thuần: `SoVn` (số VN), `SoTinh` (tham số / bước / kiểm ĐẠT), `MdHtml`, `ThuyetMinhHtml`, `TimDuLieu`, `MoHinh3D` (+ `PhepChieu` trục đo), `VeGdi` (ảnh PNG), `KhungCad` (helper `TT_*` AutoCAD) |
  | `05_NEN_TANG_TINH/ui` | `CuaSoTinhToan` (lệnh `PCCC_TINHTOAN`, có `[assembly: CommandClass]`), `CuaSoTroGiup` (nút ?), `LuoiThamSo`, `LuoiKetQua`, `KhungXem3D` (xem 3D GDI+) |
  | `10_THUY_LUC/cad` | `Bang7336`, `KieuTs`, `LoiTs` (lõi web chép sang C#, chế độ tính nhanh), `ThamSoTs`, `ThamSoTl`, `TrinhBayTs`; mạng ống: `MangOng`, `DungDoThi`, `DacTinh`, `GiaiLuoi` (GGA), `GiaiMang` (3 dạng CAY / B212 / GIAI_MANG), `VungTinh`, `HongBom`, `TrinhBayTl`, `MoHinhThuyLuc`; CAD: `PhienThuyLuc`, `QuetMangOng`, `LenhThuyLuc` (`PCCC_TT_THUYLUC`, `_TANG`, `_GAN`, `_NGUON`, `_VUNG`), `VeSoDoKg` (`PCCC_TT_SODOKG`, trục đo 2D + 3 Table) |
  | `10_THUY_LUC/ui` | `TrangThuyLuc` (hộp thoại theo bản vẽ: thẻ Tầng, Số quét, Tham số, Đoạn ống, Về bơm, Kết quả, 3D), `TrangTinhNhanh` (tính nhanh như web) |
  | `01_TRI_THUC_TINH/10_THUY_LUC.md` · `02_LUAT_TINH/LUAT.md` · `03_DU_LIEU_TINH/thuy_luc_7336.json` | nội dung nút ? · luật trỏ nguyên văn · bảng tra TCVN 7336 / QCVN 10 PL H (mỗi dòng có nguồn + nguyên văn) |
  | `04_KIEM_THU_TINH` | `thu_tinh_toan.ps1` (exe thuần, ~1370 ca), `bien_dich_thu.ps1` (biên dịch cả Cad.dll + UI.dll), `thu_cad_tinh.ps1` + `ThuCadTinh.cs` + `ca/*.json` (accoreconsole ca A–H), `Thu05_Khung`, `Thu10_LoiTs`, `Thu10_MangOng`, `Thu10_CaMau`, `Thu10_Phien` |
- Ở cây chính (`main`) CHỈ có sổ sách: `00_QUAN_LY_DU_AN/KE_HOACH_THUY_LUC.md` (thiết kế 1663 dòng, nguồn sự thật), `REVIEW_THUY_LUC.md` (lỗi review vòng 1 +
  việc 4 nhóm sửa đã làm + **15 lỗi còn lại `con_loi`**), `workflow/*.js` (script workflow cũ), `khao_sat/`.

**VIỆC KẾ (theo thứ tự; làm trong worktree, KHÔNG sửa file chung 07_CAD, KHÔNG đụng việc dở của phiên khác ở cây chính):**
1. ✅ 15/12 — Test tổng trên `0ba532b`: `thu_tinh_toan.ps1` TAT CA DAT **1452 ca**; `bien_dich_thu.ps1` OK (Cad.dll + UI.dll); `thu_cad_tinh.ps1` TAT CA DAT
   (ca A–H + C0, E mới); `chay_thu.ps1` chỉ 2 LOI có sẵn ca "nha pho"; `thu_mcp.ps1` TAT CA DAT; `kiem_lien_ket.py` 1 LOI có sẵn (`TKPCCC.Mcp.exe`) + đúng 8 cảnh báo
   lệnh chưa khai (29 cảnh báo khác nằm ngoài 19_, có sẵn: nhánh chỉ đổi 51 file trong 19_). Chạy lại sau mỗi lần sửa — lệnh (≈ 5 phút, chạy TUẦN TỰ, log `%TEMP%\tt_test_tong`):
   trong `<worktree>\07_CAD\19_TINH_TOAN_PCCC\04_KIEM_THU_TINH`: `thu_tinh_toan.ps1` (không tham số), `bien_dich_thu.ps1`, `thu_cad_tinh.ps1`; rồi ở `<worktree>` với
   `$env:TKPCCC_DU_LIEU='C:\Users\HP\OneDrive\1_Claude\1_TKPCCC'`: `07_CAD\04_KIEM_THU\chay_thu.ps1`, `thu_mcp.ps1`, `python -I 09_SCRIPTS/kiem_lien_ket.py`.
   Lỗi CÓ SẴN được chấp nhận: đúng các lỗi vừa kể; lỗi mới ⇒ sửa tới khi đạt.
2. ✅ 18/12 — 4 con_loi còn thật (`REVIEW_THUY_LUC.md` mục 2a) sửa bằng 2 agent song song (bài giao: `workflow/tt-thuy-luc-con-loi.js`, hằng LUAT + mảng VIEC;
   workflow `wf_d4943bc0-4f9` 15/12 chết vì 429 trước khi sửa gì): A `SoTinh.LuuYDau` (ghi chú tính nhanh in ĐẦU thuyết minh), `Net3.Ma` + hàm thuần `VeGdi.TimGan`
   (bấm đoạn trên khung 3D ⇒ dòng bảng ĐOẠN), tài liệu bước 13; B `DauTho.NguonZ` (XData z của đầu phun luôn so với sàn), `KetQuaMang.PSpNutRe` / `PHongNutRe`
   (thuyết minh "So áp tại nút rẽ" in đủ 2 vế), ca accoreconsole C2. 12 ca mới LỖI trên mã cũ rồi ĐẠT. Phiên chính áp 2 yêu cầu tài liệu của B (`10_THUY_LUC.md`
   quy ước Z + bước 8) và cập nhật `KE_HOACH_THUY_LUC.md` (hợp đồng 3.1 / 3.3 / 3.4, mục 3.0 XData z, 4.1 LaLayerOng, 4.2 bước 4 + 6, 4.10, 4.11, 5.4, 5.5, 7.3, 7.4).
   Test tổng (log `%TEMP%\tt_test_tong_1812`): `thu_tinh_toan` TAT CA DAT **1500 ca**; `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT; `chay_thu` chỉ 2 LOI có sẵn "nha pho";
   `thu_mcp` TAT CA DAT; `kiem_lien_ket` "1 lỗi, 37 cảnh báo" như cũ. Mốc `9aa6ff2` (20 file trong 19_), đã push nhánh.
   Giới hạn biết trước (đưa vào review vòng 2): dòng thứ hai đoạn vòng (hậu tố `/2`) và đoạn về bơm B1… không tô được trên 3D; UI khung 3D chỉ mới kiểm bằng biên dịch.
3. ✅ 18/12 chiều — Review vòng 2 trên `07fcebf..9aa6ff2`: 2 agent nền (tiêu chuẩn + thuật toán; AutoCAD/C# + UI), 0 CHẶN, 7 NÊN SỬA + 11 GHI CHÚ; phiên chính
   kiểm chứng rồi sửa 7 NÊN SỬA + 3 GHI CHÚ (chi tiết, phần để lại, chưa kiểm được: `REVIEW_THUY_LUC.md` mục 3). Test tổng (log `%TEMP%\tt_test_tong_1812b`):
   `thu_tinh_toan` TAT CA DAT **1507 ca**; `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT; `chay_thu` chỉ 2 LOI có sẵn; `thu_mcp` TAT CA DAT; `kiem_lien_ket` như cũ. Mốc `8436eff`, đã push nhánh.
   **⇒ VIỆC KẾ = mục 4.**
4. Merge nhánh vào `main` CHỈ file `07_CAD/19_TINH_TOAN_PCCC/` (cây chính có việc dở phiên khác, chỉ add đúng đường dẫn); cập nhật `19_TINH_TOAN_PCCC/README.md`
   (bản đồ 05_NEN_TANG_TINH + 10_THUY_LUC), TIEN_DO, LICH_SU; commit, push.
5. Báo người dùng: GHI CHÚ để lại của review vòng 2 (`REVIEW_THUY_LUC.md` mục 3, nhất là thao tác "Xác nhận DN" đoán); 9 nhóm câu hỏi mục 9.3 của `KE_HOACH_THUY_LUC.md` (vòng B.2.12 vs giải mạng, loại ống mặc định, cục bộ 20 %, vòi, A_1, MPa↔m, sửa lõi web,
   họng, nhóm 5–7 > 10 m, bơm nhiều phương án, số phận 20_); việc tích hợp file chung 9.2 (DS_LENH, PackageContents 7 lệnh, build.bat chép `tinh_toan`,
   kiem_lien_ket loại 04_KIEM_THU_TINH); thử tay UI 7.6 (hộp thoại, nút ?, xem 3D) trên AutoCAD thật (`thu_gui.ps1` chỉ khi không mở AutoCAD nào).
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
