# Lịch sử TKPCCC

## 2026-10-31
- Lập kế hoạch 4 pha (plan `C:\Users\HP\.claude\plans\t-i-mu-n-thi-t-k-eager-giraffe.md`). Người dùng chốt: AutoCAD .NET, web nội bộ/LAN,
  MVP bóc KL + báo giá, block do tool tạo (attribute MA_VT, sửa hình được), đơn giá: tool tạo mẫu, gọi Claude không dùng API key.
- Pha 1: `03_DU_LIEU/vat_tu.json` (51 mã), plugin `PCCC_LIB/DAT/ONG/BOC`, runner (`/api/khoi-luong`, đơn giá mẫu Excel, báo giá Excel có công thức),
  web tab Khối lượng & Báo giá, `/api/claude` qua `claude -p`.
- Pha 2: tab Hướng dẫn B0–B7 (theo quy trình người dùng: B0, B1, B4, B5a, B5b, B6a, B6b, B6c, B7) đọc nguyên văn `01_TRI_THUC/**/*.md`,
  hỏi Claude theo tài liệu của bước; tab Khảo sát 8 mục (Claude gợi ý, xuất Word); báo giá sơ bộ theo m².
- Tham khảo LHB Block Scheduler (chỉ tính năng, DLL có khoá bản quyền nên không dịch ngược): thêm không đếm trùng, block lồng/MINSERT,
  bỏ XREF, tách theo tầng/khu (`PCCC_BOC` → sheet `TheoKhuVuc`), `PCCC_GAN` (gán block có sẵn → mã), `PCCC_BANG`, `PCCC_VUNGBV`.
- Rà lại với effort cao, sửa: runner sập khi lỗi sau khi gửi header, EPIPE stdin của claude; `eWrongDatabase` khi tạo thư viện;
  ký hiệu lệch tâm (DBText → MText); bảng thống kê bị đếm như thiết bị (Table kế thừa BlockReference); tỉ lệ block theo INSUNITS;
  ô số của trình duyệt hiểu "1.200" là 1,2. Thêm `07_CAD/test/chay_thu.ps1` (kiểm plugin trong accoreconsole), `docSoVN`, chuẩn hoá khảo sát.
- Tạo lại `PCCC_Blocks.dwg` (bản do plugin cũ tạo bị lệch tâm, cất ở `PCCC_Blocks_cu_20261031_151400.dwg`).
- git init (identity trantrongtien198); đẩy lên https://github.com/taelomuhicd84/PCCC-CLONE (nhánh `main`).
- Sắp xếp lại thư mục theo khung dự án mẫu PCCC_he_thong: `shared/src` (bao_gia, khao_sat) + `shared/test`, `runner/src`
  (server, xuat_xlsx, xuat_docx, engines/claude) + `runner/test`, `07_CAD/src/Lenh.cs` + `07_CAD/test`, `02_DIEU_KHOAN/` (MOD_*, SKILL_*, PHU_LUC_G
  chuyển từ 01_TRI_THUC/), `du_an/` → `12_KET_QUA/`; thêm `00_QUAN_LY_DU_AN/STRUCTURE.md`, `00_QUAN_LY_DU_AN/ROADMAP.md`, `chay.bat`, `.claude/launch.json`.
- Gom quy trình hay thành 3 skill dự án: `tkpccc-cad-console` (+ `scripts/in_png.ps1` in DWG ra PNG, đã chạy thử),
  `tkpccc-xong-dau-muc`, `tkpccc-tra-quy-chuan`. Người dùng dặn: xong mỗi đầu mục thì lưu tiến độ, push, xoá ngữ cảnh rồi làm tiếp.
- Pha 3 (bắt đầu): khảo sát lõi Python `D:\1_Claude\TestPCCC\PCCC` (chỉ đọc). Chốt đường chạy offline không API key: extract vector →
  rule engine YAML (26 luật QCVN 06:2022 + SĐ1:2023) → D/KD/XM (`consistency.py`) → PDF ghi chú; bỏ `info`/Gemini/DXF/Word.
  Danh sách file cần chép + kế hoạch 6 bước ghi ở cuối `00_QUAN_LY_DU_AN/TIEN_DO.md`. Dừng trước khi viết code vì usage 5 giờ chạm 85%.
- Pha 3: chạy thử CLI gốc TestPCCC (offline, vector) trên 1 bản vẽ PDF thật → ra report + PDF ghi chú (để trong `12_KET_QUA/`).
  Xác nhận đường chạy dùng được; chưa chép code vào TKPCCC, web chưa có tab Thẩm định.
- Pha 3: chạy thử lõi TestPCCC (bản sao thư mục tạm) trên PDF mẫu `make_sample_pdf.py` (4 KD + 1 XM đúng lỗi cài sẵn, PDF ghi chú đúng vị trí)
  và hồ sơ KS DA-14 18 trang (0 Đạt, 3 KD "không đọc được số liệu", 3 XM). Đề xuất hạ KD "không đọc được" xuống XM khi chép vào `06_THAM_DINH_PDF/`.

## 2026-11-01
- Clone dự án về máy mới `F:\1_ToolMMo\2_VibeCode\PCCCVIP`. Không có `D:\1_Claude\TestPCCC` → lấy lõi từ repo `taelomuhicd84/PCCC` (đúng commit ab546c7).
- Người dùng đưa thêm repo tham khảo `SKILL-PCCC-NEW`, `PcccVipPro` rồi mở công khai cả ba (đã báo: SKILL-PCCC-NEW có hồ sơ khách trong `12_KET_QUA/`).
- Pha 3 xong: `06_THAM_DINH_PDF/` (lõi Python, CLI `run`, dòng Đạt, "không đọc được" → XM, thiếu thông tin công trình → XM theo luật, sửa lỗi chiều cao
  ≥ 20 m bị coi là ước lượng, pytest), `runner/src/thamdinh.ts` + 4 route, web tab "Thẩm định PDF", "Claude xét" dòng XM (chạy thật 27 giây).
  Kiểm: npm test 39, pytest 2, trình duyệt (cả màn hình điện thoại). Chưa thử hồ sơ thật trên máy này; chưa chạy test CAD (máy không có AutoCAD).
- Người dùng dặn lại (ghi vào `CLAUDE.md` + bộ nhớ): gần hết usage thì dừng ngay, ghi `00_QUAN_LY_DU_AN/TIEN_DO.md` + `00_QUAN_LY_DU_AN/LICH_SU.md`, push — luôn tự làm.
- Pha 4a xong (người dùng chọn: tab web + xuất Excel mẫu): chép lõi thủy lực TCVN 7336 + test + Excel mẫu + script xuất từ SKILL-PCCC-NEW;
  `runner/src/thuy_luc.ts`, 4 route, tab web "Thủy lực". Đối chiếu Excel (Excel COM tính lại) với web phát hiện 2 lỗi của Excel mẫu/xuất:
  F106 lưu lượng hàng II dùng áp nút a (TCVN 7336 B.2.10.12 là nút b) và bảng nhánh phải giữ số cũ khi đối xứng → sửa lúc xuất; sau sửa
  Q sprinkler Excel 76,2816 / web 76,2801. Ghi lỗi 13 vào `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md`. Kiểm: npm test 56, pytest 2.
- Người dùng: tự sửa 2 lỗi Excel bên SKILL-PCCC-NEW; chốt luật họng "tối thiểu 2,5 (H.5/H.6), tính toán theo H.7 tra chiều cao tia đặc".
  Áp vào TKPCCC: Excel xuất D184 dùng I162 (H.7) thay H18; lõi `thuy_luc.ts` QBmin mặc định 2,5 (trước lấy lăng H.7) + cảnh báo lăng < tối thiểu;
  web thêm ô tối thiểu 1 tia; lỗi 14 trong sổ tri thức. Excel và web khớp (Q bơm 81,4816 / 81,4801). npm test 57.

## 2026-11-02
- Tư vấn thử hồ sơ thật (kết quả trong `12_KET_QUA/`, không commit): KS DA-14 (thiếu tờ), rồi Căn hộ DV DA-01 (kiến trúc + BCKS).
  Người dùng chỉ ra lỗi: tư vấn chung chung, không ghi note lên PDF, cao PCCC sai (14,7 → 18,4 m), coi vùng cơi nới là 2 phương án, bỏ sót
  chống sét, tủ phá dỡ, mặt nạ. Đổi form kết quả sang bảng. Người dùng dạy: tầng thượng đã xây kín tính 1 tầng; bản vẽ cải tạo (2 mặt bằng
  cùng tờ) xét theo mặt bằng cải tạo phía dưới; khảo sát ghi "1 thang" khi chưa thang nào đạt.
- Người dùng train quy trình đánh giá thang thoát nạn trong nhà (PDF có nét tím = PA1, xanh lá = PA2 đóng kín thang giữa, xanh dương = khoảng
  mép bậc tới tường; ảnh mẫu cung chiếu nghỉ CT1/FD1). Tra luật theo yêu cầu: 3.4.8b cho chiếu sáng nhân tạo khi không trổ được ô lấy sáng;
  3.4.3 chiếu ≥ bản thang, cánh cửa không làm giảm bề rộng tính toán; 4.23 + bảng cửa: cửa giếng thang máy E 30; 3.2.1b liệt kê "trực tiếp
  vào buồng thang bộ" (người dùng muốn được hỏi); thang loại 2 chờ người dùng train. Ghi vào `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`.
- Người dùng dặn (ghi vào `CLAUDE.md`): việc của Claude là báo cáo, chấp nhận hay không là việc người dùng (không hỏi chọn); kết quả tư vấn
  theo khung bảng đối chiếu chính thức (TT, Nội dung đối chiếu, Nội dung thiết kế, Quy định, Khoản Điều, Kết luận). `tu_van_thiet_ke.md` bản 5
  (27 dòng) và PDF sửa chữ thang đã gửi; khung PDF chưa đánh số theo TT. Dừng ở usage 5 giờ 86%.
- Người dùng sửa: thang ngoài nhà ở mặt tiền là PHƯƠNG ÁN 3 do mình đề xuất, không phải hạng mục đối chiếu. `tu_van_thiet_ke.md` bản 6
  (23 dòng): PA1, PA2, PA3 chuyển vào cột Kết luận; luật ghi vào `CLAUDE.md` và `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`.
- Người dùng train thang loại 2, phần đường thoát nạn: 3.3.2 bản sửa đổi (chép nguyên văn từ ảnh bản hợp nhất) đo trên tầng tới mép
  bậc đầu tiên của thang loại 2, đoạn trên thang lấy 3H. Người dùng xác nhận PHẢI CỘNG L1 + 3H + L3 rồi so Phụ lục G (ví dụ vẽ mặt bằng
  + mặt cắt: 19,0 + 10,8 + 3,0 = 32,8 m > 30 m). Ghi vào `02_DIEU_KHOAN/05_THOAT_NAN/MOD_tinh_toan_khoang_cach.md`, trỏ từ `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`
  bước 5 và `02_DIEU_KHOAN/05_THOAT_NAN/MOD_cau_thang_buong_thang.md`.
- Pha 5a (người dùng giao Claude tự quyết; dặn thêm giữa chừng: chừa đường thiết kế CAD qua MCP, mỗi module một skill để sửa đỡ tốn token):
  module `tkpccc-bang-doi-chieu` (chép 76 bảng A/B/KT từ SKILL-PCCC-NEW 24743f9 + khung KS; CLI chon, khung, dong, tim, lamviec, job, gop,
  kiem, xlsx, md), `tkpccc-ghi-chu-ban-ve` (annotation PDF thật: khung, callout, leader, nét, tường, cửa, chữ; trang xoay; neo theo chữ;
  ảnh lưới tọa độ), skill điều phối `tkpccc-khao-sat-tu-van`, `tkpccc-tham-dinh`, agent `pccc-xay-dung`, `pccc-he-thong`; thẻ skill cho
  module cũ (`tkpccc-thuy-luc`, `tkpccc-kiem-luat-pdf`, `tkpccc-bao-gia`, `tkpccc-huong-dan`, CAD trong `tkpccc-cad-console`); CLAUDE.md
  gọn lại (bảng module ↔ skill; quy tắc tư vấn chuyển vào skill). ROADMAP thêm Pha 5a, 5b, 6 (CAD qua MCP). Cài pytest trên máy này.
  Kiểm: npm test 57, pytest 9, CAD TAT CA DAT.
- Chạy trọn luồng khảo sát – tư vấn mới trên hồ sơ DA-01 (bản 7, kết quả trong `12_KET_QUA/canho`, không commit): bảng KS 26 dòng
  + 11a–11e, 68 annotation trên 5 trang, Excel. Sửa công cụ: dòng thông tin (`thong_tin`) lấy giá trị làm kết luận; một ghi chú cho nhiều
  dòng (`khung` là danh sách); khung phương án chỉ hiện nhãn PA. Tra thêm 4.28, 6.13, Bảng 14 chú thích 1), 3.3.6, 6.6, 6.7, D.2.
- Người dùng dặn: vẽ buồng thang bằng NÉT LIỀN KHÉP KÍN và vẽ ở TẤT CẢ các tầng (không chỉ tầng điển hình); hỏi lại cung vế thang (đã train,
  lần trước bỏ sót). Thêm kiểu `cung` vào `tkpccc-ghi-chu-ban-ve` (1/4 tròn tô nhạt, tâm đầu mép bậc sát giếng thang, R = bề rộng vế);
  ghi quy tắc vào SKILL.md và `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`. Hồ sơ DA-01: vẽ PA1/PA2 thang giữa + cung ở tầng 1, lửng,
  2–4, thượng; thang trái hiện có + cung; hầm: đóng kín buồng thang hầm + khoang đệm thang máy (4.28). Phát hiện thêm: cửa thang trái mở ra
  hành lang, ngược chiều thoát (3.2.10), đổi chiều thì quét vào cung vế; tầng 1 PA2 phải có lối ra theo 3.4.7. File mới
  `12_KET_QUA/canho/ban_ve_ghi_chu_moi_tang.pdf` (165 annotation; file cũ đang mở nên không ghi đè được).
- Người dùng sửa: ghi chú chiều cao PCCC phải đặt NGAY TẠI mép dưới cửa sổ tầng trên cùng (không trỏ cao độ sàn). Ghi quy tắc vào
  `tkpccc-ghi-chu-ban-ve` (quy tắc 1). Hồ sơ DA-01: nét xanh tại mép dưới cửa sổ tầng thượng (đo vector ≈ +18.200 = sàn
  +17.200 + 1,0 m), giữ 18,4 m theo BCKS; `12_KET_QUA/canho/ban_ve_ghi_chu_moi_tang_2.pdf` (167 annotation, file trước đang mở).
- Khảo sát thử BV layout Q.4 (căn hộ dịch vụ F1.2, 3 tầng + tum, bản scan không có chữ): bảng KS 33 dòng, 46 annotation (`12_KET_QUA/q4/`, không commit),
  điền thử form BCKS của người dùng (DA-03; sheet NOTE F10–F16, I10–I16). Kết quả: 1 CHƯA ĐẠT, 16 CẦN XÁC NHẬN, 8 KHÔNG ÁP DỤNG.
- Người dùng sửa: (a) tum đủ tiêu chí 1.4.24 (≤ 30% sàn mái, chỉ che thang) thì KHÔNG tính tầng, không hỏi xác nhận; chỉ hỏi khi thiếu số liệu thật;
  (b) khoảng cách thoát nạn L = L1 + 3H + L3 vượt Bảng G.1 (hoặc tính toán) ⇒ CHƯA ĐẠT (không đảm bảo), kèm phương án; Q.4 ≈ 34 m > 25 m.
  Đã ghi hai quy tắc vào skill `tkpccc-khao-sat-tu-van`.
- Còn thiếu: lệnh điền mẫu BCKS vào `tkpccc-bang-doi-chieu` (ROADMAP 5b; hiện dùng script tạm); chưa kiểm bản in form (máy không có LibreOffice).
- (khuya, máy PCCCVIP) Kéo các skill mới từ GitHub. Người dùng gửi BCKS DA-01 làm MẪU MẶC ĐỊNH cho báo cáo khảo sát ("sau này cứ mặc định
  cái này nếu không có up mẫu khác"): lưu mẫu trắng `03_DU_LIEU/mau_bao_cao/BCKS_mau.xlsx` (giữ logo + tiêu đề công ty, xoá nội dung và ảnh của
  khách, sửa "HỒ HƠ PHÁP LÍ" → "HỒ SƠ PHÁP LÝ"); thêm lệnh `bcks` (+ test) vào `tkpccc-bang-doi-chieu`, bước 5 trong `tkpccc-khao-sat-tu-van`.
  Bản in kiểm bằng Excel COM: Excel in hàng thấp hơn ≈ 7 % còn ảnh giữ cỡ, nên xếp ảnh theo 0,81 pt/px và tự thu nhỏ cho vừa 409 pt/hàng.
- Làm lại khảo sát Q.4 trên máy này (kết quả lần trước ở máy khác, không có ở đây): theo chữ QCVN 10:2025 1.4.24 CT1, tum có WC-07 không chỉ bao
  che thang nên tính 1 tầng (4 tầng, cao ≈ 11,6 m ước lượng) → nhà 1 lối (3.2.6.2a) phải dùng buồng thang; nếu bỏ WC tum (3 tầng, ≈ 8,2 m) được
  thang hở nhưng L ≈ 33 m > 25 m vẫn không đạt. Thang T1 một vế mỗi tầng, mặt bậc đo sơ ≈ 235 mm < 250; thang xoắn T2 không tính; T3 lên tum
  5 bậc chéo. Hệ thống: báo cháy (cho phép độc lập, Bảng A.1 mục 18), EX–EM, bình + phá dỡ + mặt nạ (Phụ lục E, F), chống sét; không bắt buộc
  họng nước, bể, sprinkler (Bảng B.1 mục 1.2).

### Lưu ý cho phiên sau (người dùng dặn ghi, 2026-11-02)
1. Kết quả tư vấn: MỘT bảng theo khung bảng đối chiếu chính thức (TT | Nội dung đối chiếu | Nội dung thiết kế | Quy định | Khoản Điều |
   Kết luận), gửi ĐẦY ĐỦ trong tin nhắn, không cắt dòng (người dùng phàn nàn khi thiếu dòng 1–7 thông tin công trình). Mẫu:
   `12_KET_QUA/da01_thu/tu_van_thiet_ke.md` (chỉ có trên máy này, không commit).
2. Mỗi dòng là hạng mục CÓ trên bản vẽ. Phương án mình đề xuất (PA1, PA2, PA3 thang ngoài nhà…) ghi trong cột Kết luận, không thành dòng.
   Thang hở (loại 2) cũng vậy: chỉ là kiến thức dùng để tư vấn (thang hiện có đủ điều kiện loại 2 thì ghi "được dùng thang hở theo điều …"
   trong Kết luận của dòng thang), không thành dòng riêng. Bảng bản 6 còn dòng 14 "Thang hở (loại 2)": phải bỏ.
3. Chỉ báo cáo; chấp nhận hay không là việc người dùng: không hỏi chọn, không đặt nút "chấp nhận / không". Thiếu kiến thức thì nhờ train.
4. Thang thoát nạn: làm đủ quy trình `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md` (nhận diện từng thang → đạt/không → phương án từng thang →
   kiểm khả thi trên mặt bằng → thang ngoài nhà → không có thì báo người dùng xem xét). Không loại thang vì thiếu ô lấy sáng (3.4.8b).
   Không có số trên bản vẽ thì ghi "phải đảm bảo ≥ …". Chỉ ghi "cửa chống cháy" khi bản vẽ có ký hiệu.
5. Bản vẽ cải tạo (2 mặt bằng cùng tờ) xét theo mặt bằng cải tạo phía dưới; tầng thượng xây kín hoặc vượt diện tích tum thì tính 1 tầng.
6. Đang chờ người dùng: train điều kiện thang loại 2 (3.2.6, 3.4.15, 3.4.16); duyệt bài học "Đối chiếu BCKS DA-01".
7. Việc kế: đánh số khung PDF trùng TT (`ve_khoanh.py`), gửi lại; dòng 16 (khoang đệm thang máy xuống hầm) còn "cần tra" điều khoản.
8. Máy này: `git push` chạy được ngay từ Bash (không cần tab Terminal). Kiểm `get_usage` sau mỗi việc lớn; ≥ 85% thì dừng, lưu, push.
9. NHẮC NGƯỜI DÙNG đầu phiên sau (người dùng dặn): thang hở (loại 2) chỉ là kiến thức tư vấn, không phải dòng đối chiếu (bỏ dòng 14 bảng
   bản 6); vẫn chờ người dùng train điều kiện thang loại 2.
10. Cửa thang máy E 30 CHỈ khi thang máy nằm NGOÀI buồng thang (PA1). Mở rộng buồng thang ra sảnh thang máy (PA2) thì thang máy nằm TRONG
   buồng thang: xét 3.4.6 (≤ 2 thang chở người, chỉ xuống tới tầng 1; thang máy DA-01 xuống hầm), không xét E 30 (người dùng sửa
   2026-11-02; đã sửa bảng bản 6 dòng 11, PDF, `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`).

## 2026-11-03
- (02/11 khuya → 03/11 sáng, máy PCCCVIP) Thử luồng THẨM ĐỊNH (skill `tkpccc-tham-dinh`) trên hồ sơ Q.4 để đo cỡ job: `cong_trinh` chép từ
  khảo sát + khoá mới `da_biet` (tóm tắt số liệu đã biết; `job` in kèm vào file giao việc nên các agent không lệch số với khảo sát); 7 job.
  Lượt 1 chạy 3 agent song song: A5 xong 29/29 dòng (16 phút, ≈ 324 nghìn token, 61 lệnh), KT7.1 idx 6–80 xong 55/55 (31 phút, ≈ 536 nghìn
  token, 104 lệnh), KT7.1 idx 81–151 chết giữa job vì hết hạn mức 5 giờ (gói Pro: 42 % → 100 %; tuần 48 % → 56 %). Sáng 03/11 cho agent đó
  làm tiếp (SendMessage) và giao B1, rồi người dùng dừng để làm tiếp ở máy khác: cả hai chưa ghi file phần. Kết quả dở ở `12_KET_QUA/q4_tham_dinh/`.
- Người dùng cho phép đưa `12_KET_QUA/q4`, `12_KET_QUA/q4_tham_dinh` lên repo (công khai) để làm tiếp ở máy khác ("up gì thì up, miễn sao chạy
  tiếp"), nhưng bộ lọc an toàn của Claude Code chặn lệnh đẩy hồ sơ khách lên repo công khai: chỉ đẩy skill, agent, tri thức, tiến độ;
  hai thư mục hồ sơ người dùng tự mang sang máy khác hoặc tự `git add -f` rồi đẩy.
- Ghi tư duy (người dùng dặn "update tư duy vào skill, agent, knowledge"): skill `tkpccc-tham-dinh` thêm bảng "Đo cỡ job", nhịp gói Pro
  (≤ 2 agent một lượt, kiểm usage giữa lượt, agent chết vì 429 thì SendMessage làm tiếp), ≤ 55 dòng một job, `da_biet`, chia vùng ô chữ
  chung theo job, quy tắc PHẢI CÓ khi chưa có bản vẽ hệ thống (CẦN XÁC NHẬN, chờ người dùng xác nhận), giáp ranh theo Bài học 30;
  agent `pccc-xay-dung`, `pccc-he-thong` thêm cách tiết kiệm token (đọc 8–10 dòng một lệnh, ghi JSON một lần bằng script); lệnh `job` tự tạo
  thư mục `phan/`; sửa `01_TRI_THUC/07_BAO_CHAY/chon-loai-dau-bao.md` (trần giả, sàn nâng là Bảng A.2 mục 7 QCVN 10:2025, không phải A.3); ghi lỗi cột
  Tra ở và ngưỡng khối tích cũ của bảng A5 vào skill `tkpccc-bang-doi-chieu`.
- (03/11 sáng, máy D:/1_Claude/TKPCCC, người dùng chép `12_KET_QUA/q4`, `12_KET_QUA/q4_tham_dinh` sang) Làm tiếp thẩm định Q.4: chạy lại KT7.1 idx
  81–151 từ đầu (52/52, 34 phút, 478 nghìn token, 100 lệnh; 9 CHƯA ĐẠT; vẽ PA1 đóng kín buồng thang T1 ở Trệt, Lầu 1, Lầu 2 và buồng T3 + cửa
  ra sân thượng ở tum; thấy mặt tiền Trệt có 2 ô cửa chứ không phải 1), B1 (48/48, 18 phút, 298 nghìn), B12 + B13 gộp một agent (42/42,
  14 phút, 250 nghìn). Cửa sổ 5 giờ 28 % → 85 % nên dừng, lưu, push; B14 và bước gộp, vẽ, báo cáo làm sau khi reset. Bảng "Đo cỡ job" của
  skill `tkpccc-tham-dinh` đã điền (bảng B ≈ 6 nghìn token một dòng, KT ≈ 9–10 nghìn).
- Người dùng train (03/11 trưa): (1) trỏ đúng việc yêu cầu, có hệ thống mới tra chi tiết; thông tin công trình một file `.md` rồi link tới
  (lệnh `job` nay ghi `cong_trinh.md` chung, job chỉ link; tác dụng chính là sửa một chỗ, agent nhiều job đọc một lần); (2) chưa có bản vẽ
  hệ thống = không có hệ thống: dòng PHẢI CÓ là CHƯA ĐẠT + phương án thiết kế, không lập bảng B cho hệ thống không có bản vẽ, rồi Claude vẽ
  hệ thống PCCC (skill vẽ người dùng train sau); (3) không trùng lắp, không làm việc thừa. Ghi vào `CLAUDE.md`, skill `tkpccc-tham-dinh`,
  agent `pccc-he-thong`, `pccc-xay-dung`. "Làm tiếp Q4" = làm tiếp thẩm định Q.4, chỉ chạy khi người dùng nói (bỏ hẹn giờ 12:10).
- Người dùng hỏi nạp knowledge vào NotebookLM rồi tra qua MCP: đo transcript agent thấy tốn nhất là số lượt × cỡ ngữ cảnh, không phải tra cứu;
  NotebookLM thêm lượt và diễn đạt lại (không nguyên văn) nên không dùng. Người dùng duyệt 3 cách: job gắn toàn văn dòng + điều khoản nguyên văn,
  brief `quy_tac_agent.md` trích từ skill, lệnh cắt ảnh vùng. Người dùng giao thêm: phân model + effort theo độ khó. Dừng 10:55 vì usage 5 giờ
  95 %: kế hoạch chi tiết ở TIEN_DO "ĐANG DỞ A, B".
- (03/11 chiều, sau khi cửa sổ 5 giờ reset) Làm 3 cách giảm token: `job` gắn toàn văn dòng + điều khoản nguyên văn (mỗi điều một lần,
  kèm file:dòng; ưu tiên dòng tiêu đề, chữ đậm trước gạch đầu dòng tóm tắt; không rõ văn bản thì không đoán), `quy_tac_agent.md`, lệnh `cat`.
  Tra tài liệu Claude Code: agent và SKILL.md đều có khoá `model`, `effort`; model của skill áp cho cả phần còn lại của lượt nên skill phụ trợ
  không đặt. Đặt model + effort theo độ khó. Người dùng dặn ghi nhớ mãi: gần hết usage thì lưu + push (đưa lên đầu CLAUDE.md).
  Sửa lỗi: heredoc của Bash đổi "\\" thành "\" làm script Python ghi ký tự backspace vào `bang_doi_chieu.py` (đã sửa; viết script bằng Write).
- Q4 thẩm định xong theo quy tắc mới (không có bản vẽ hệ thống = không có; bỏ bảng B): gộp KT7.1 + A5, `kiem` 0 lỗi, PDF 89 annotation, Excel.
  Người dùng mở phiên riêng làm sơ đồ node công việc.
- Người dùng gửi BCKS kho hoá chất làm chuẩn logic báo cáo khảo sát (BCKS Q4 trước đó "chưa được như tôi muốn"): mẫu mặc định nay 4 mục
  (THÔNG TIN, PHÁP LÝ, HỆ THỐNG, TƯ VẤN; mẫu 7 mục cũ giữ ở `BCKS_mau_7muc.xlsx`); lệnh `bcks` đọc hàng theo nhãn cột A của mẫu; Tư vấn là
  danh sách "+" việc CĐT phải làm, GHI CHÚ để trống. Ghi "LOGIC BCKS" vào skill `tkpccc-bang-doi-chieu`. Làm lại BCKS Q4 (`12_KET_QUA/q4/
  BCKS_CHDV_DA18_Q4_v2.xlsx/.pdf`, 1 trang). Cài Pillow trên máy này: test bcks chạy được.
- Người dùng sửa cách xét tầng thượng/tum: WC trong tum là phụ trợ, không làm tum thành tầng; xét có công năng không, có thì
  chiếm bao nhiêu % sàn mái, > 30% mới tính 1 tầng. Ghi vào skill `tkpccc-khao-sat-tu-van`, `KS.json` dòng 1, memory.
- Người dùng sửa: BCKS 4 mục vẫn PHẢI có ảnh ghi chú cắt từ PDF ở cột GHI CHÚ như bản cũ (đã ghi skill `tkpccc-bang-doi-chieu`,
  `tkpccc-khao-sat-tu-van`). Chưa làm lại BCKS Q4 v2 vì hết usage: việc kế tiếp, thêm `bcks.ghi_chu.tu_van.anh` (thang Trệt + xe máy,
  đường thoát nạn Lầu 2) rồi chạy lại `bcks`.
- Người dùng gửi `ban_ve_ghi_chu.pdf` Q.4 có vẽ tay đường thoát nạn nét xanh dương và train: đường thoát nạn đo từ vị trí xa nhất TRONG PHÒNG
  (không từ cửa phòng); cửa chống cháy ngay cửa phòng. Ghi vào `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`, skill khảo sát, `MOD_tinh_toan_khoang_cach.md`.
  L1 Q.4 Lầu 2 đúng ≈ 9,2 m (trước ghi 7,9 m đo từ cửa phòng). Chưa sửa hồ sơ Q.4 vì usage 99 %: việc làm tiếp ở TIEN_DO.

### Đo cỡ job (chuyển từ skill `tkpccc-tham-dinh` sang đây ngày 24/12) (hồ sơ Q.4 F1.2 4 tầng, đầu vào loại 1, agent sonnet, 02–03/11/2026)
| Job | Dòng | Thời gian | Token | Lệnh | Đủ dòng | Ghi chú |
|---|---|---|---|---|---|---|
| A5 | 29 | 16 phút | 324 nghìn | 61 | 29/29 | tự tạo `phan/` (nay `job` tạo); không có Edit nên sửa JSON bằng Python |
| KT7.1 idx 6–80 | 55 | 31 phút | 536 nghìn | 104 | 55/55 | lệnh bash quá dài lỗi ENAMETOOLONG → ghi script ra file rồi chạy |
| KT7.1 idx 81–151 | 52 | 34 phút | 478 nghìn | 100 | 52/52 | lần đầu chết giữa job (429), chạy lại từ đầu; vẽ PA1 đóng kín buồng thang 4 trang (36 ghi chú) |
| B1 | 48 | 18 phút | 298 nghìn | 59 | 48/48 | |
| B12 + B13 (1 agent) | 24 + 18 | 14 phút | 250 nghìn | 56 | 42/42 | gộp 2 job ngắn được: đọc thông tin công trình một lần |
| B14 | 44 | không chạy | | | | quy tắc 03/11: không lập bảng B khi hồ sơ không có bản vẽ hệ thống |
- Đo transcript (03/11, lọc trùng theo id phản hồi): KT 81–151 92 lượt, đọc lại ngữ cảnh 23 triệu token (≈ 258 nghìn/lượt), viết ra 281 nghìn.
  Tốn nhất là SỐ LƯỢT × CỠ NGỮ CẢNH, không phải tra cứu. Vì vậy (03/11): `job` gắn toàn văn dòng + điều khoản nguyên văn (KT Q4 tìm được
  37/49 và 29/40 điều), `quy_tac_agent.md` thay 3 SKILL.md (≈ 9,5 nghìn ký tự thay ≈ 60 nghìn), xem ảnh bằng `cat` vùng; chưa đo lại.
- KT ≈ 9–10 nghìn token, ≈ 35–40 giây một dòng; A5 ≈ 11 nghìn; bảng B ≈ 6 nghìn token, ≈ 20 giây một dòng. Agent xét đủ dòng, JSON đúng
  định dạng (agent tự kiểm: idx đủ, khung hai chiều, tọa độ trong trang).
- Gói Pro: lượt 3 agent song song (≈ 1,2 triệu token) đưa cửa sổ 5 giờ từ 42 % lên hết, tuần +8 %. 03/11: KT 81–151 + B1 + B12/B13
  (≈ 1 triệu token, phiên chính Opus) đưa cửa sổ 5 giờ 28 % → 85 %, tuần 60 % → 67 %. Một cửa sổ 5 giờ chạy được ≈ 1–1,2 triệu token agent:
  cả hồ sơ (≈ 270 dòng ≈ 2,1 triệu token) chia 2 cửa sổ, mỗi lượt ≤ 2 agent, mở agent tiếp ngay khi một agent xong nếu usage còn dưới ≈ 60 %.

## 2026-11-05
- Người dùng cập nhật Excel thủy lực mới (Smin/Stt, Qtt, Ω = Stt/ntt,tk, q1min). Ghi tư duy tính vào `tkpccc-thuy-luc/SKILL.md` và `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md`; script/bản đồ ô chưa đồng bộ (xem TIEN_DO).

## 2026-11-06 (toi)
- BCKS "Nha pho - Can ho dich vu 8m": doc xong 8 trang ban ve, nhan dien ghi trong 00_QUAN_LY_DU_AN/TIEN_DO.md; dung vi usage tuan 95 %, chua lap doi_chieu.json.
- 2026-11-06 toi: BCKS Can ho dich vu 8m xong (12_KET_QUA/canho8m/v7), nhieu bai hoc ve ve buong thang, BCKS he thong/be nuoc, ghi chu PDF du TT: da chep knowledge + skill. `bang_doi_chieu.py` them `_rich` (chu do dam trong o BCKS).

## 2026-11-09
- BCKS Khach san DA-05 (12_KET_QUA/tkcs_kientruc): xong, them thoat nan tang ham (2 loi, ~21 m, phan tan ~6,7 m < 11,5 m). ghi_chu_pdf.py them `quay` (xoay chu); bang_doi_chieu.py COT_I_PX 430. Con ap quy tac 3.2.8 hanh lang (MOD_tinh_toan_khoang_cach.md) cho khoang cach 2 thang.

## 2026-11-14
- CAD: quy trình vẽ 6 bước, palette `PCCC`, bản quyền, 3 giao diện, ảnh block nền đen — chi tiết `07_CAD/LICH_SU.md`.
- Web: tab "Dự án" (`runner/src/thong_ke_du_an.ts`, `GET /api/du-an/thong-ke`): thẻ tổng tệp/skill/agent/quy chuẩn, hạng mục theo bảng module
  (mỗi tệp một hạng mục, đường dẫn cụ thể nhất thắng), chip quy chuẩn trích dẫn, bảng skill/agent. Agent Sonnet.
- Skill `tkpccc-phoi-hop-model` + `scripts/goi_gemini.py`: Gemini CLI 0.68.0 (đã cài `npm i -g`) bóc PDF dài/scan ở thư mục tạm, chế độ plan, Claude đọc JSON nhỏ.
  CHƯA thử: người dùng chưa đăng nhập Google trong Gemini CLI.
- Gemini: Gemini CLI đăng nhập Google cá nhân bị từ chối (`IneligibleTierError`); chuyển `goi_gemini.py` sang Antigravity CLI `agy -p --output-format json --mode plan`
  (đăng nhập Google AI của người dùng). Agy không đọc PDF nếu không chạy shell ⇒ script đổi trang ra PNG 200 dpi, bảo dùng `view_file`. Thử `07_CAD/test/mau_kt.pdf`:
  hỏi "chữ in nguyên văn" đúng 10/10 nhịp (cả nhãn cố tình ghi sai), hỏi "nhịp mm" ở 150 dpi sai 2/10. Gemini Flash ≈ 10–25 nghìn token/trang.
- Đo phối hợp model (người dùng giao "Đo ngay"): `cong_trinh.pdf` trang 5 (MB báo cháy dưới trần T1), đáp án lấy từ chữ vector (`12_KET_QUA/cad_mau/do_token/`, không commit).
  Gemini 3.8 Flash qua `agy`: 43 327 token Gemini, 1 phút 51 giây; phía Claude chỉ đọc JSON 610 ký tự. Claude Sonnet (agent) tự đọc ảnh 200 dpi, cắt phóng: 79 290 token Claude, 53 giây.
  Chữ: cả hai đúng hết (12 trục 1, 1'', 1', 2…7; A–F; 11 kích thước trên + tổng 41000; 6 kích thước trái; tên bản vẽ; 4 zone). Đếm ký hiệu: Gemini sai (H 47/59, F 12/9), Claude đúng.
  Kết luận ghi vào skill `tkpccc-phoi-hop-model`: Gemini đọc chữ, không đếm ký hiệu; đếm bằng chữ vector khi PDF vector. Đáp án đầu tiên của tôi thiếu trục phụ 1', 1''... (sửa sau khi cả hai model cùng đọc ra).

## 2026-11-15
- Người dùng giao TỔNG RÀ SOÁT TOÀN DỰ ÁN (9 việc, xem đầu `00_QUAN_LY_DU_AN/TIEN_DO.md`): review bằng Fable 5.2, đầu não điều phối agent sửa, liên kết dữ liệu mọi mảng,
  `05_FRONTEND/` + `04_BACKEND/`, keygen theo seri ổ cứng, CAD vẽ mượt, lisp nạp DLL, UI palette (ảnh block màu layer), soát tư duy đọc PDF, bảng agent ↔ model.
  Luật mới: cửa sổ 5 giờ 85–95 % thì dừng ở task gần nhất, ghi tiến độ + lịch sử, tự chạy tiếp khi reset (lặp lại); ngữ cảnh > 50 % thì đẩy sang phiên nhánh.
- 02:10–03:00: mở 6 phiên nhánh review chỉ đọc (R1 đầu vào PDF, R2 liên kết dữ liệu, R3a CAD lõi vẽ, R3b CAD giao diện / nạp / bản quyền, R4 web, R5 máy kiểm luật);
  kết quả ở `12_KET_QUA/review_1115/` (không commit). "anti" = Antigravity CLI `agy`, "carbon" = `gemini-4-carbon-medium` (`agy models`).
  Bài học: phiên nhánh thừa hưởng model app ghi cho phiên mẹ (Opus 5.5), không phải Fable 5.2 ⇒ vòng 1 chạy Opus 5.5; đã `set_session_model` Fable 5.2 cho lượt sau.
  Sáu phiên song song tốn ≈ 78 % cửa sổ 5 giờ (20 % → 98 %) ⇒ mỗi đợt chỉ 2–3 phiên. Dừng ở 98 %, hẹn CronCreate 05:04 chạy tiếp.
- 05:00–10:00: Fable 5.2 soát vòng 2 cho R1, R5 (xong), R2 (chưa kịp): ba phiên Fable đốt hết cửa sổ 5 giờ, hạn mức Fable tuần 12 % → 42 %, tuần chung 51 % → 66 %.
  Bài học: phiên Fable ngữ cảnh lớn rất tốn; chỉ dùng Fable soát điểm quyết định kết quả PCCC. Vòng 2 có ích: hạ mức 2 lỗi R5 (luật EI 30 "đã gạch": NGHIÊM TRỌNG → VỪA), gạch 1 kịch bản sai của R1.
  Viết `07_CAD/module/lisp/TKPCCC.lsp` (nạp DLL thay NETLOAD, thử accoreconsole đạt) + `07_CAD/cai_dat.bat` (junction bundle vào ApplicationPlugins; sandbox Claude không đi qua / không xoá được junction,
  kiểm bằng tab Terminal: đúng đích, accoreconsole không tự nạp bundle). `agy` gemini-4-carbon-medium tra mạng 2 báo cáo (CAD mượt, UX palette) vào `12_KET_QUA/review_1115/`.
- 10:00–10:40: viết `00_QUAN_LY_DU_AN/KE_HOACH_TONG.md` (kết quả review, góp ý phát triển, sơ đồ + bảng agent ↔ model ↔ effort, hàng việc). App không cho mở phiên mới khi người dùng dùng Remote Control
  ⇒ giao việc sửa cho 4 phiên review sẵn có theo `12_KET_QUA/review_1115/VIEC.md`: R5 + R1 + R3b (Opus 5.5 high), R4 (Sonnet 5.5 medium). Hẹn CronCreate 15:05.
- 10:40–15:00 đợt 1 (thợ là các phiên review cũ): R1 tri thức 3 commit (chiều cao PCCC 1.4.9, QCVN 10 A.1 chú thích (2), checklist buồng thang); R5 máy kiểm luật + `bang_doi_chieu.py job` 2 commit
  (pytest 13 → 41 ca); R4 web 4 commit (sửa lỗi, tách `05_FRONTEND/` + `04_BACKEND/`, agent web; vitest 230 → 64 ca vì hết quét worktree); R3b CAD 2 commit (ảnh block màu layer, key theo seri ổ cứng + `keygen.py`).
  Đầu não chạy lại npm test 64 đạt, pytest 41 đạt; test CAD chưa chạy lại.
- 15:10 đợt 2: giao R3a (CAD lõi: phủ xuyên tường, khoang dầm, INSUNITS, vẽ mượt), R5 (bảng đối chiếu + lược đồ thông số công trình), R2 (`09_SCRIPTS/kiem_lien_ket.py`), R4 (xoá findings cũ). Tuần 77 %, dừng ở 85 %.
- 15:10–chiều đợt 2: R3a sửa 4 lỗi CAD NGHIÊM TRỌNG / CAO (55113c3); R5 bảng đối chiếu + lược đồ thông số công trình (5 commit, pytest 47 ca); R2 viết `09_SCRIPTS/kiem_lien_ket.py` (e1e8d60, 0 lỗi, 44 cảnh báo);
  R4 xoá kết quả thẩm định cũ trước khi chạy (fc75f95). Hạn mức tuần chạm 85 % ⇒ dừng. Chưa làm: CAD vẽ mượt, suy nhóm F, 44 cảnh báo liên kết, review cuối mốc, push.
- Tối 15/11 đợt 3: R3a vẽ mượt 2 mục đầu (072668a); R4 khối lượng theo từng DWG (16be16c); R5 nhóm F + cảnh báo liên kết (76fbd53); R1 tum, bãi đỗ xe, tên khách ở HEAD (2310bdf, b34830e, 7f1e09c).
  Người dùng hạ phiên đầu não xuống Opus 5.5 high, không dùng Fable nữa. 20:15 đầu não chạy lại cả 4 bộ test: đạt. Tuần 93 %: chỉ giao R3a tăng tốc `PhuKin`, còn lại để tuần sau.
  Tổng: 6 phiên nhánh, 5 đợt (review 6 phiên; Fable soát 3; sửa 4 + 4 + 4), 2 việc tra mạng bằng `agy`.

## 2026-11-25
- Đổi cây gốc thành cây ĐÁNH SỐ theo mẫu danh mục công việc DA-GT-2026-01 (người dùng giao): 00_QUAN_LY_DU_AN … 12_KET_QUA, giữ độ sâu mọi mảng.
  Nhận xét mẫu: tốt (số thứ tự, không dấu, theo vòng đời); dở: tên có dấu + ngoặc ở 00/04, BIM CDE ISO 19650 thừa với việc PCCC nhỏ, thiếu pha
  thẩm duyệt / nghiệm thu ⇒ cây hồ sơ dự án PCCC (`10_DRIVE/cay_du_an.json`) bỏ BIM, thêm 06_THAM_DUYET_NGHIEM_THU.
- Module mới `10_DRIVE` + skill `tkpccc-quan-ly-drive`: quét OneDrive + Google Drive (DriveFS) trên máy, lịch sử thay đổi, tìm, dựng cây hồ sơ,
  xếp file có hoàn tác, chia sẻ qua rclone. Kiểm: npm 68, pytest 54, CAD build + thu_mcp đạt; chay_thu 213 DAT + 1 LOI có sẵn (Karaoke 1 + 2).

## 2026-11-26
- Tri thức (`01_TRI_THUC/`) + điều khoản (`02_DIEU_KHOAN/`) xếp vào 12 hạng mục đánh số chung: 01_CHUNG_THUAT_NGU … 05_THOAT_NAN … 12_BAI_HOC_DU_AN.
  Giữ tên file; liên kết tương đối trong .md tính lại; mã tìm file đệ quy. Kiểm: npm 68, pytest 54, kiem_lien_ket 0 lỗi, build CAD đạt.

## 2026-12-17
- Ghi chú thẩm định theo mẫu "Ghi chú đối chiếu PCCC" (người dùng giao): `ve --the` thêm panel thẻ KN/ĐC dưới bản vẽ, nhãn mã, link hai chiều, thẻ bìa; panel vẽ vào trang (FreeText mất dấu tiếng Việt), cắt font Arial (40 MB → 2,3 MB), sửa ToUnicode gạch nối / khoảng trắng.

## 2026-12-17 (13_HSNT)
- Người dùng giao hạng mục 13_HSNT: từ 2 Excel (khối lượng, đơn vị) lập bộ hồ sơ nghiệm thu y mẫu HSNT Xưởng Bình Hòa. Chốt: PowerShell + Word/Excel COM, mẫu .docx có ô {{...}}, bỏ biên bản/O&M của hệ thống không có.
- Xong: quy_tac_mau.json, hsnt_chung.ps1, tao_mau.ps1 (18 mẫu), doc_chu.ps1. Bài học: Join-Path PSObject làm Word COM treo (ép [string]); $q trùng $Q; văn bản trộn Unicode dựng sẵn/tổ hợp. Chi tiết: 13_HSNT/00_QUAN_LY_DU_AN/TIEN_DO.md.
- Xong tiếp: 2 Excel mẫu (tao_excel_mau.ps1), lap_hsnt.ps1 (bỏ file theo hệ thống, khối {{#HE}}, bảng VLĐV cộng theo zone, khối ký 3 bên), chay_thu.ps1 2 ca ĐẠT, skill tkpccc-hsnt.

## 2026-12-18 (13_HSNT)
- Người dùng gửi form THỐNG KÊ THIẾT BỊ PCCC thật + yêu cầu lấy thông tin công trình từ PDF hoàn công. Đổi KHOI_LUONG_MAU sang form đó; thêm doc_ban_ve.ps1 (pdftotext: bìa + khung tên + bảng tính bình); lap_hsnt -BanVe. Chạy thử Bao Bì Anh Trị đạt; phát hiện ô TỔNG dòng Đèn báo phòng trong file người dùng thiếu cột F (8 thay vì 10). Sửa khối ký (lẹm lề, căn giữa, không tách trang). Chi tiết: 13_HSNT/00_QUAN_LY_DU_AN/TIEN_DO.md.

## 2026-12-24
- Người dùng giao rà `CLAUDE.md` và các skill, tìm luật cũ hoặc thừa (theo bài "Getting the most out of Opus 5.6"), dán thêm bốn dòng cách làm việc.
- `CLAUDE.md` gốc: QUY TẮC SỐ 1 từ 14 dòng cập nhật chồng nhau (31/10 tới 22/12) còn đúng luật đang dùng: ngữ cảnh 80 %, cửa sổ 5 giờ 95 %, reset thì tự làm tiếp. Các mức đã gỡ: 85 % (31/10), 90 % (11/11),
  50 % ngữ cảnh (15/11), 98 % và 40 % (02/12), 35–40 % (05/12), đổi phiên sau mỗi việc nhỏ (14/12). Thêm mục "Cách làm việc". Kiểm thử cả bộ chỉ chạy một lần ở cuối. 17,5 KB còn 12 KB; `07_CAD/CLAUDE.md` 7,7 còn 5,6 KB.
- Skill và agent: sửa mười ba file còn ghi mức cũ, model cũ, lệnh trái luật hiện hành: `tkpccc-xong-dau-muc` (bỏ `git add -A`, bỏ mở phiên mới sau mỗi đầu mục), `tkpccc-chia-phien` (3 file), `tkpccc-tham-dinh`,
  `tkpccc-khao-sat-tu-van`, `tkpccc-bang-doi-chieu`, `tkpccc-bao-gia`, `tkpccc-thuy-luc`, agent `cad-review` (đường dẫn `git diff` trỏ thư mục không còn, ra rỗng), `web-frontend`, `PHAN_VAI_MODEL.md` (gỡ mục 1, 3), `19_TINH_TOAN_PCCC/CLAUDE.md`.
- Để người dùng quyết, chưa sửa: cắt `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` (3.030 dòng, 510 KB, phiên nào cũng phải đọc); bỏ hẳn chế độ FABLE trong `PHAN_VAI_MODEL.md`; `tkpccc-cad-console` ghim Sonnet trong khi luật viết mã là Opus;
  phiên con có được mở Workflow không; `cad-kiem` soát sau mỗi bước hay hai lần; `build.bat` có chạy được khi AutoCAD đang mở không (hai chỗ ghi khác nhau).

## 2026-12-24 (máy ADMIN) — sửa 72 mục luật cũ hoặc thừa trong CLAUDE.md, skill, agent
Người dùng: "/doctor prompt-audit ... rà claude.md và các skill tìm luật cũ hoặc thừa", rồi "sửa hết, thiết cần mà sửa luôn plugin thì bạn sửa luôn nha".
- Căn cứ: hai bài của Anthropic ngày 16/12 và 21/12 về Opus 5.6. 84 đề xuất, một agent kiểm lại từng mục, bác bỏ 12. Bốn agent sửa ở nhánh `ra-luat`, hai agent soát nêu 31 điểm, đã xử lý.
- Đổi đáng chú ý: bỏ ghim model ở `tkpccc-xong-dau-muc`, `tkpccc-cad-console`, `tkpccc-tinh-toan-pccc` (model của skill áp cho cả phần còn lại của lượt); bỏ khối `rtk` ở `CLAUDE.md` gốc (máy ADMIN không cài);
  điều kiện xong việc CAD là "không thêm lỗi so với danh sách lỗi có sẵn" thay cho "ra TAT CA DAT"; `test_tong.ps1` chạy hai bộ thử lần lượt vì mỗi lúc một accoreconsole.
- Plugin `caveman`, `superpowers` tắt cho riêng dự án này bằng `.claude/settings.local.json` ở gốc repo (không commit); `ponytail` giữ.
- Thang bộ hở nối các tầng nổi: lời dặn 06/11 (là không gian thông tầng, phải hút khói) và 09/11 (không phải lỗ thông tầng) trái nhau; người dùng chốt 24/12 theo 06/11. Đã sửa skill `tkpccc-bang-doi-chieu` (mục NGĂN CHÁY) và `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`.

## 2026-12-25: Form và luật viết kết quả thẩm định
- Đọc 29 văn bản duyệt và 14 công văn của cơ quan thẩm định: hồ sơ thẩm duyệt điều chỉnh luôn có kiến trúc + hệ thống và dẫn giấy cũ, hồ sơ thẩm định theo NĐ 105 chỉ có hệ thống. Thành bước 0 của skill thẩm định.
- Bỏ mẫu thẻ `ve --the` và khoá `bia`, `ma_to`; thay bằng `ve --loi` + Word. Ghi chú Phụ lục III sửa theo NĐ 347/2026.
- Soát ngược bằng 2 agent độc lập bắt được lỗi thật: ghi "không có bình, đèn" khi bản vẽ có; dẫn sai dòng Bảng A.1 (nhà hỗn hợp); khoanh nhầm chữ. Vì vậy bước soát ngược là bắt buộc.
- Ô chữ trên PDF né cả bảng tính dán dạng ảnh (trước chỉ né chữ vector).
- Bài kiểm mù trên hồ sơ karaoke 40 trang: 4 agent làm, 2 agent soát ngược, 2 agent chấm so với công văn thật. Trúng 9/20 yêu cầu, một phần 4, sót 7; soát ngược thêm được 4 yêu cầu trúng.
  Lý do sót chính: ghi ĐẠT do suy đoán khi bản vẽ không thể hiện; không đi sàn lửng, phòng bơm, buồng thang từng tầng. Vì vậy thêm luật "ĐẠT phải có bằng chứng", khoá `di_phong`, 17 dòng danh mục soát.
- Vá máy kiểm: căn cứ viết cạnh chữ "Không thống nhất hồ sơ" trước đây không được kiểm nguyên văn và `luat` không in ra; 7 mục của hồ sơ thử dính lỗ hổng này, đọc lại đều đúng.

## 2026-12-25: Hướng dẫn nghiệp vụ C07, tra theo trường hợp
- Người dùng gửi 5 tài liệu nội bộ, dặn: hỏi, khảo sát hay thẩm định mà trúng trường hợp nào thì trích dẫn và gửi kèm file gốc. Bản gốc + bản chép để trong `01_TRI_THUC/<hạng mục>/goc/`, git bỏ qua vì repo công khai; bảng tra ở hạng mục 02.

## 2026-12-25 (tối): Soi lại hồ sơ thử theo danh mục mới, giao lại 2 file
- 10 agent soi theo phòng và theo hệ thống ra 31 mục, 2 agent soát ngược giữ 7, sửa 16, bỏ 8, thêm 1; phiên chính mở lại bản vẽ, bỏ thêm 1 và viết lại 1 mục agent hiểu sai
  (báo "sai chiều van", thật ra là ghi nhầm chú thích hai họng nước). Kết quả 40 kiến nghị, 6 khuyến cáo. Bài học đưa vào mục "Soát ngoài bảng" của SKILL `tkpccc-tham-dinh`.
- Vá `kiem`: trước đây kiến nghị có khung ở một trang thì các trang còn lại không được kiểm, nên bảng tóm tắt PDF trỏ tới trang không có trong file
  (hồ sơ thử lệch 9 chỗ, đã thêm khung và giao lại). Nay báo từng trang thiếu khung; test `test_moi_trang_cua_kien_nghi_phai_co_khung`.

## 2026-12-26
- **Thiết kế cơ sở (hạng mục 14):** chạy trọn hồ sơ mẫu ra PDF form thẩm định, Word, Excel. Soát ngược bác 11 điểm, nặng nhất: ngăn cháy phòng kho phải EI 45 (đã ghi EI 15), nhánh DN32 của xưởng nhóm 4.1 không bắt buộc thay, QCVN 06 không áp dụng cho kho hóa chất độc hại (Điều 1.1.5). Thêm nguyên văn Điều 1.1.4, 1.1.5, 1.1.10, A.1.3.8, A.1.3.9, Bảng E.2 QCVN 06; 5 bài học mới vào SKILL.
- Số hóa QCVN 06 Phụ lục C (hạng nguy hiểm cháy nổ), Điều A.1.2.7 (tấm che ngoài dễ bung), Điều 2.5.3 và Bảng 4; script thiết kế cơ sở thêm trang so hệ thống hiện hữu với yêu cầu mới.
- Thiết kế cơ sở: script tính sơ bộ bơm, bể, chất tạo bọt và danh mục phát sinh (`tinh_so_bo.py`, 13 test); hạng mục có điều kiện tách khỏi khối lượng báo giá chính. Bài học: agent tính chiều cao phòng theo đỉnh mái và thời gian bọt 60 phút, phiên chính đọc 2283/C07-P4 thì phải tính tới nóc gió và 25 / 15 / 10 phút.
- Thẩm định cải tạo hồ sơ kho, xưởng hoá chất (35 trang): lập xong kiến nghị, xuất nháp hai file, còn soát ngược độc lập và giao.
- Soát ngược xong và giao hai file. Bài học: Điều 5.6.7 TCVN 7336 (trễ 3–5 s) chỉ cho công tắc dòng chảy, không dùng bắt lỗi trễ sơ tán của van xả tràn (xem chú thích 3.18); đếm van báo động phải tách hiện hữu và lắp mới; hệ drencher mạng vòng phải soát van khóa chia đoạn (5.5.3).
- Mở hạng mục 14 Thiết kế cơ sở (người dùng giao): thư mục `14_THIET_KE_CO_SO/`, SKILL `tkpccc-thiet-ke-co-so`; đọc hồ sơ mẫu, lưu dữ kiện trên máy. Quyết định: PDF dùng lại nguyên lệnh `ve --loi`
  để form giống hệt thẩm định; chưa có script tính toán, chưa chạy thử quy trình, việc kế ở TIEN_DO.
- Hồ sơ gốc cho thấy văn bản nghiệm thu đóng dấu ngày 12: kiến nghị 2 của hồ sơ kho, xưởng hoá chất giao cùng ngày chỉ sai tờ phải sửa (tờ ghi ngày 12 mới đúng), chưa sửa lại file đã giao.
- PDF `ve --loi` bấm được như file mẫu người dùng đưa: liên kết GoTo đặt trên từng ký hiệu tờ trong ô ghi chú và trong bảng tóm tắt, chèn sau FreeText để nằm trên. Agent soát mã tìm ra, đã sửa kèm test:
  ký hiệu rỗng làm lệnh sập; bấm tờ không có trong file thì liên kết cả dòng đưa nhầm sang tờ khác (nay chừa cột Trang gốc, Ký hiệu); ký hiệu trùng ở hai trang; "CC-05.1"; ký hiệu toàn số; ký hiệu bị ngắt hai dòng.
  Kiểm bằng Chrome ẩn điều khiển qua DevTools: trình xem PDF trong ngăn trình duyệt của app không nhận cú bấm tự động, không dùng để kết luận được.
- Bài kiểm mù thẩm định thứ hai (nhà xưởng cho thuê 48 trang, công văn thật chưa mở): xong bước đối chiếu và soát ngược phần nước; dừng 15:10 vì hạn mức 5 giờ. Tìm qua mục lục Drive được khoảng 50 công văn PC07 chưa đọc, ba bộ có đủ bản vẽ để làm bài mù sau.

## 2026-12-31
- QUY TẮC SỐ 1 (`CLAUDE.md`), người dùng dặn: ngữ cảnh đạt 350k token mới chuyển phiên (trước là 80 %, khoảng 320k). Ghi tiến độ, lịch sử rồi TỰ mở phiên nhánh (Opus 5.6 max, ultracode), không hỏi. Cửa sổ 5 giờ vẫn 95 %, reset xong tự làm tiếp. Đã sửa các tệp nhắc lại con số cũ: `07_CAD/CLAUDE.md`, `PHAN_VAI_MODEL.md`, sổ tính toán, skill `tkpccc-chia-phien`, `tkpccc-xong-dau-muc`.
- Báo cháy trên CAD: chặn lăn chuột làm đổi layer dây ở tab ĐI DÂY, cài máy ADMIN. Chi tiết: `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`.

## 2027-01-01
- Người dùng dặn "ghi nhớ trong mọi lúc": mọi dữ liệu khi chạy dự án phải lưu trong thư mục dự án, vì làm ở cả máy nhà và máy công ty. Thêm mục "MỌI THỨ LƯU TRONG THƯ MỤC DỰ ÁN" vào `CLAUDE.md`; `dulieuthu/chep.py vao` nay lưu cả `C:\TKPCCC_THU`, `ra` lấy ra ở máy kia; skill `tkpccc-xong-dau-muc` có bước lưu.
- Đã định cho `C:\TKPCCC_THU` thành lối tắt trỏ thẳng vào dự án nhưng bỏ: dự án nằm trên ổ ảo của Google Drive (chế độ streaming, kiểu FAT32), đo được 62 MB mỗi phút, không tạo được junction trong đó, và bộ thử bóc khối lượng từng sập khi chạy ở đó (26/12).
- Học bản vẽ mẫu: xoá 596 tệp ngoài 5 nhóm (3,22 GB) theo lời người dùng. Chi tiết: `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`.
