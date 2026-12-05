# Runbook mốc VUNG_LOIVUNG — vùng báo cháy nhận theo HÌNH, chạy mọi công trình (người dùng duyệt 05/12 ~10:40)

## Context
Người dùng gửi `07_CAD/04_KIEM_THU/file_cad_test/loivungBC.dwg` (T1, T2 nhà phố; TH dãy 14 phòng học). Plugin dựng `PCCC_VUNG` sai:
chia khoảng trống chỉ có cột, vùng ngoài nhà, ôm buồng thang, bỏ sót phòng lớn, gộp qua kính / cửa kép, mép không bám mặt trong tường, TH gần
như không vùng. Gốc chung (điều tra 3 agent, HEAD = bản người dùng đang chạy): plugin phân loại nét theo TÊN LAYER và ~200 bản vá theo ngày /
công trình cũ. Mục tiêu: mỗi gian phòng một polyline kín bám mặt TRONG tường (thông thủy), trừ lỗ thang, lỗ / sảnh thông tầng, ban công,
khu thoáng ngoài nhà; nhận nét theo HÌNH để chạy đúng bản vẽ mới. Chỉ giải ca này, không soát lại ca cũ (ca cũ đổi số thì cập nhật + gửi ảnh).

## Luật người dùng chốt 05/12 (ghi vào tri thức ở bước 0)
1. Khoảng trống chỉ có cột = MỘT vùng; không suy dầm từ cột thẳng hàng. Dầm thật = nét đứt/liền + tên / kích thước dầm + mặt cắt (chỉ dùng chia khoang khi rải).
2. Vách kính / cửa sổ giữa hai không gian = ranh vùng; mép vùng lấy mặt trong (thông thủy), không phủ bì.
3. Buồng thang bộ có cửa ⇒ trừ cả buồng. Thang hở giữa sảnh ⇒ trừ phần bậc.
4. Hành lang thoát nạn / lối đi quanh nhà không tường bao (TH chữ L, cos +0.000) ⇒ ngoài nhà, không vùng.
5. Ban công (lan can + mặt nhà, cửa từ phòng mở ra) ⇒ không vùng. Dải trên-trái T2 (thang xuống, cửa xếp ra ngoài) ⇒ ngoài nhà.
6. Phòng kín không cửa ⇒ phòng không sử dụng, không vùng (mọi cỡ).
7. Ô X: X ở MỌI tầng tại vị trí đó ⇒ không vùng; có tầng không X ⇒ tầng CAO NHẤT có X rải vùng (ôm ô X). Thay luật 23/11, L5 (a)(b) 02/12.
   Chỉ quét một tầng (không biết tầng khác): coi như tầng cao nhất có X ⇒ có vùng + ghi cảnh báo trong kq.
8. Ca cũ trong `chay_thu.ps1` đổi số ⇒ cập nhật số mới, lập danh sách + ảnh trước / sau gửi người dùng; không vá riêng cho ca cũ.
9. Giữ: WC không vùng; L8 (chia vùng rải theo bậc / chữ / gấp khúc, 02/12, chưa có mã) để ngoài mốc này.

## Đáp án tham chiếu loivungBC (bước 1 vẽ chính xác + cổng ảnh không chặn)
- T1 ≈ 3 vùng: khoảng trống chung (trục 2 → tường phải, trừ buồng thang có cửa, giếng thang máy, P.Trực, Phòng bơm, bể nước hatch, WC, ram dốc,
  dải trục 1–2 kín không cửa, khe 100 mm cạnh giếng thang máy), P.Trực PCCC, Phòng bơm PCCC. Không vùng ngoài nhà B67.
- T2: phòng ngủ trái, phòng ngủ phải, sảnh chung dưới (phòng lớn trái + sảnh giữa + phòng phải gộp vì chỉ có cột, trừ thang (4) và buồng thang (3) sau
  cửa kép). Không vùng: ban công, dải trên-trái, ô X, WC, giếng thang máy. NGHI cần ảnh: sảnh trước thang (1) + thang máy (B5B) là buồng thang hay sảnh.
- TH ≈ 17 vùng: phòng 01–14, BẾP 01, BẾP 02, hành lang giữa + 2 sảnh (thông nhau không cửa) một vùng; miệng hành lang trục 1–2 khép theo đường kéo dài
  mặt tường hai dãy. Không vùng: WC NỮ, WC NAM, hành lang thoát nạn, thềm / bậc ngoài sảnh.

## Cách làm (thứ tự theo dòng chảy `MatChon` → `CacMat` → lọc → làm gọn; NV = `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs`, Rai = `07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`)
- **S1 Phân loại nét theo hình** — file mới `07_CAD/07_KIEN_TRUC/cad/NetHinh.cs` (`partial class Lenh`), gọi trong `ThuNet` (NV:345) trước `CacMat`.
  Dấu hiệu (bảng D1–D14 báo cáo C): tường = dải 2 nét song song cách 80–300, dài ≥ 3× dày, có hatch phủ dải, không hatch thì dải nối mạng tường (D1b);
  cột = đa giác 150–1000 có hatch; kính = ≥ 3 nét song song cách 20–70 trên đường mặt tường (ranh); lan can = cặp 30–120 không hatch / nét đơn ở biên;
  bỏ: DIMENSION, chữ, vòng textbox hatch (cờ biên textbox), phần dưới WIPEOUT, đối tượng ẩn trong block cửa, block bóng trục (vòng 0,2–1 m + chữ ≤ 3),
  nét trục kiểu không liền. Tên layer (`LOP_BO`/`LOP_TUONG` NV:49-50, `LoaiLop` NV:272) chỉ còn là gợi ý phụ; bỏ lượt `ChiTuong` chấp nhận khi ≥ 1 phòng
  (NV:3553-3562, :3723). Tái dùng `TachCot` (NV:910), `GomCua` (NV:534), `GomTruc` (NV:973), `HinhBac`/`ThangRoi` (NV:678/:732), `ThietBiWc`.
- **S2 Hatch + khép khe**: `VongHatch`/`LaGachCheo` (NV:1044-1066) bỏ vòng textbox, gạch chéo "hiện hữu" chỉ khi hatch phủ cả mặt (không phải dải tường);
  NV:454-471 không đưa vòng hatch trùng viền polyline vào tập nét (khử trùng lặp) ⇒ sửa CHẶN 1 (NV:2548-2578) để cột thẳng hàng KHÔNG khép khe khi không
  có tường / kính / cửa giữa (E1, E7); `chiNap` (NV:2962-2999) đếm nắp sau khử trùng (E8); ô cửa (đơn, kép, xếp) khép bằng đoạn nối hai đầu tường ở mặt
  phía phòng, bỏ ngưỡng phủ 25 % (`cuaTrong` NV:2691, `dauXuyen` NV:2884) khi có cung cửa tâm ở đầu tường (E5).
- **S3 Ngoài nhà / ban công / phòng kín**: vỏ nhà = mạng tường + kính + cửa; mặt nối ra khung bao không qua tường / kính / cửa = ngoài nhà; miệng hở của
  hành lang giữa hai dãy khép theo đường kéo dài mặt tường; ban công = mặt ngoài vỏ bao bởi lan can + mặt nhà (luật chung, thay luật hiên chỉ MaiKeo Rai:1899-1913);
  hành lang bên / lối đi quanh nhà tái dùng `HanhLangBen` (Rai:210), `NoHanhLangBen` (`SanTamCap.cs:200`); chữ (BAN CÔNG, LÔ GIA, SÂN, HÀNH LANG THOÁT NẠN)
  chỉ là gợi ý phụ, đọc theo HỘP chữ thấy được (MText căn giữa lệch 3–4 m); phòng kín không cửa (không ô cửa, không cung, không kính tới phòng khác) ⇒ bỏ.
  Bỏ ô khép bởi bóng trục + kích thước (E2): `bo_ngoai_truc` (Rai:1728) chạy với vỏ nhà.
- **S4 Thang + ô X**: nhận bậc cả nét đứt / polyline kín bậc, ≥ 4 bậc bước đều 200–350 (`NetLien` NV:434, `ThangRoi` NV:762/:770); buồng thang có cửa ⇒
  bỏ cả buồng (Rai:2089-2168 thay ngưỡng 50 %); thang hở ⇒ khoét hộp bậc; ô X theo luật 7 qua `PhanTangX` (Rai:1720, NV:1793), thay `ThongTang`
  vùng riêng (Rai:1661) và L5 (b).
- **S5 Mép thông thủy**: `LamGon`/`LamGonGoc` (NV:3239, :3313) không được đẩy mép ra ngoài mặt trong tường / kính; chỉ bỏ cung cửa, khấc cột ≤ ngưỡng L1,
  gai rộng < 0,3 m (E4). Thêm phép kiểm tự động: mọi cạnh vùng nằm trên mặt trong tường / kính / đoạn khép cửa trong 10 mm.
- Bản vá cũ mâu thuẫn luật 05/12 thì gỡ (ghi danh sách trong báo cáo); bản vá không mâu thuẫn giữ nguyên.

## Thực thi
- **Bước 0 (phiên này, ngay khi duyệt):** luật hạn mức mới vào `CLAUDE.md` gốc QUY TẮC SỐ 1 + `07_CAD/CLAUDE.md` + memory (`chay-tiep-bao-chay.md`,
  memory mới `han-muc-95-compact-40.md`): chạm 95 % 5 giờ ⇒ dừng task gần nhất, ghi TIEN_DO + LICH_SU, commit, push; ngữ cảnh 35–40 % ⇒ compact hoặc
  sang phiên nhánh; reset ⇒ tự chạy tiếp không hỏi (CronCreate một lần vài phút sau `resetsAt`). Chép 3 báo cáo điều tra + ảnh `hoi_*.png`, `head_*.png`
  vào `12_KET_QUA/VUNG_LOIVUNG_05_12/dieu_tra/`. Ghi luật 05/12 vào `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` (mục mới "LUẬT 05/12"), `cua_thang_khu.md`,
  `tuong_cot.md` (đánh dấu luật bị thay). Ghi `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` (mục đầu) + `LICH_SU.md`, commit, push.
- **Bước 1 → S1…S5 → kiểm:** một phiên nhánh MỚI ngữ cảnh sạch (Opus 5.5, effort high; brief trỏ file kế hoạch này chép vào
  `07_CAD/00_QUAN_LY_DU_AN/PHIEN_LOIVUNG.md`) chạy Workflow tuần tự: (1) đáp án tham chiếu loivungBC (spec vẽ polyline đáp án ra bản sao, ảnh gửi người dùng,
  không chờ); mỗi S1–S5: agent `cad-lap-trinh` (Opus high) sửa + chạy loivungBC + `chay_thu.ps1` → agent kiểm độc lập so ảnh với đáp án, phản biện →
  commit từng S; cuối: `cad-review` (Opus max) + soát ảnh. Mỗi agent gọi `get_usage` đầu việc và giữa các bước: ≥ 95 % ⇒ ghi `bao_cao.md` "DỪNG — hạn mức"
  + bước tiếp, trả về sớm; phiên nhánh ghi TIEN_DO + LICH_SU, commit, push, hẹn CronCreate sau `resetsAt`, resume workflow.
- Lúc lập: 5 giờ 78 % (reset 13:50), tuần 11 % ⇒ bước 1 trở đi chạy sau reset 13:50.

## Kiểm (trước khi báo xong)
- Ca mới trong `07_CAD/04_KIEM_THU/chay_thu.ps1`: loivungBC T1 / T2 / TH (số vùng, m² từng vùng theo đáp án, không vùng ngoài nhà / ban công / thang / WC),
  phép đơn vị cho từng dấu hiệu S1 (tường không tên layer, kính, lan can, textbox hatch, bóng trục) và S3 (phòng kín không cửa, miệng hành lang).
- `powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\chay_thu.ps1` và `thu_mcp.ps1` ⇒ `TAT CA DAT` (ca cũ đổi số: cập nhật theo luật 8, danh sách +
  ảnh trước / sau `12_KET_QUA/VUNG_LOIVUNG_05_12/ca_cu/`); `npm test`; pytest theo `CLAUDE.md` gốc.
- Ảnh cuối 3 mặt bằng (in thật bằng accoreconsole) gửi người dùng; `07_CAD\build.bat` sau khi xong; TIEN_DO + LICH_SU CAD, commit, push.

## Phiên nhánh chạy mốc (đọc mục này trước khi làm)
- Bước 0 XONG ở phiên lập kế hoạch (luật 05/12 trong `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục LUẬT 05/12, `tuong_cot.md`, `cua_thang_khu.md`;
  luật hạn mức 95 % trong `CLAUDE.md` gốc). Điều tra + ảnh: `12_KET_QUA/VUNG_LOIVUNG_05_12/dieu_tra/` (`A_tai_hien_goc_loi.md` gốc từng lỗi E1–E12 có
  file:line; `B_ban_do_quy_trinh.md` sơ đồ bước + kê khai heuristic; `C_dac_trung_ban_ve.md` bảng dấu hiệu D1–D14 + tọa độ; `anh/`; công cụ
  `in_cua_so.ps1` (in một cửa sổ bản sao: `<dwg> <png> "x1,y1" "x2,y2"`), `dump2.lsp`, `deep.lsp` (dump đi sâu block, accoreconsole KHÔNG có vla-*)).
- Hộp 3 mặt bằng: T1 [2500,700,24000,14000], T2 [29500,2500,51500,14500], TH [74000,0,137000,27000]. Bản vẽ người dùng:
  `07_CAD/04_KIEM_THU/file_cad_test/loivungBC.dwg` (thư mục không commit; chỉ chạy trên BẢN SAO).
- Build DLL thử + chạy spec trên bản sao: `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12/build.ps1 -Out <thư mục>`, `chay.ps1 -Dll -Dwg -Spec -Luu`
  (spec chỉ vùng: `{"ops":[{"op":"xoa","l":"PCCC_*","hop":[..]},{"op":"rai_phong","ma":"BC_KHOI","hop":[..],"chi_vung":true}]}`).
- Thực thi bằng Workflow tuần tự (ultracode): (1) đáp án tham chiếu (polyline đáp án vẽ ra bản sao, ảnh gửi người dùng, không chờ; mục NGHI B5B hỏi kèm ảnh);
  (2) S1 → S2 → S3 → S4 → S5, mỗi bước: agent `cad-lap-trinh` sửa + chạy loivungBC 3 hộp + `chay_thu.ps1` → agent kiểm độc lập (phản biện, so ảnh
  với đáp án) → còn lỗi thì sửa lại tối đa 2 vòng → commit riêng từng S (chỉ file của mốc; cây làm việc có diff của phiên Tính PCCC, KHÔNG commit hộ);
  (3) `cad-review` + soát ảnh; (4) ca cũ đổi số: cập nhật `chay_thu.ps1`, danh sách + ảnh trước / sau `12_KET_QUA/VUNG_LOIVUNG_05_12/ca_cu/`.
- Mỗi agent: `get_usage` (ToolSearch `select:mcp__ccd_session_mgmt__get_usage`) đầu việc và giữa các bước; ≥ 95 % ⇒ ghi `bao_cao.md` "DỪNG — hạn mức"
  + bước tiếp, trả về ngay. Phiên nhánh thấy DỪNG ⇒ ghi TIEN_DO + LICH_SU CAD, commit, push, CronCreate một lần vài phút sau `resetsAt`, rồi
  resume workflow (`resumeFromRunId`). Ngữ cảnh phiên nhánh 35–40 % ⇒ compact hoặc giao tiếp cho phiên nhánh mới (brief trỏ file này + TIEN_DO).
- Mốc cũ VUNG_TRUONGHOC_NHAPHO tạm dừng: P3 lượt 3 (03/12, Antigravity, commit f8cc2b8 chỉ sổ sách) đã viết L1 (mép theo mặt tường phía phòng,
  `DoiMepL1`) + L2 (khép ô cửa phía phòng, `KhepDoiOCua`) trong bản vá `TH/P3_sua1/p3_l1l2_do_1650.patch` CHƯA commit; bản vá KHÔNG có trên máy HP
  lúc lập runbook (05/12). S5 tự làm; tìm thấy bản vá thì đọc tham khảo, không áp nguyên.
- Agent đọc file mã lớn theo đoạn (NhanVung.cs ~4200 dòng, Rai.cs ~2500, chay_thu.ps1 ~2400): Grep trước, Read offset/limit.

## Sổ mốc
- 05/12 ~10:40 bước 0 xong; chờ reset 5 giờ 13:50 để chạy bước 1.
- 05/12 13:11 phiên nhánh chạy mốc nhận việc; 5 giờ 92 % (reset 13:50) ⇒ hẹn CronCreate một lần 13:55, rồi làm bước 1.
- 05/12 ~13:55 reset (5 giờ 0 %) ⇒ bước 1 chạy (agent đáp án, ra `12_KET_QUA/VUNG_LOIVUNG_05_12/dap_an/`); S1–S5 chạy bằng Workflow sau khi có đáp án.
- 05/12 ~14:25 bước 1 XONG (T1 3 vùng 124,49 m²; T2 3 vùng 123,89 m², B5B cách A; TH 17 vùng 562,40 m²; ảnh đã gửi, hỏi B5B không chờ); 5 giờ 17 %.
  Workflow S1→S5 → review → ca cũ: run `wf_34b9cf5a-97d`, script `C:\Users\HP\.claude\projects\C--Users-HP-OneDrive-1-Claude-1-TKPCCC\26d96d58-83a8-4df2-8253-76396efbad00\workflows\scripts\vung-loivung-s1-s5-wf_34b9cf5a-97d.js`
  (dừng hạn mức ⇒ resume bằng `resumeFromRunId`; máy khác / phiên khác không có script ⇒ chạy lại từ bước S đầu chưa có commit "CAD VUNG_LOIVUNG Sx").
- 05/12 15:37 S1 v1 sửa xong (CHƯA commit: NetHinh.cs mới, NhanVung.cs, Rai.cs, chay_thu.ps1, phong_vung.md); kiểm độc lập: CHƯA ĐẠT — hồi quy khung 5, 6
  hoc_bao_chay (VongTuongCot/OCot cho lượt ChiTuong ≥ 1 phòng chấp nhận, NhanVung.cs:3779), xem `12_KET_QUA/VUNG_LOIVUNG_05_12/S1/kiem.md`.
  Workflow dừng nhầm (agent kiểm hiểu `dung` = "đúng"; đã sửa schema), 5 giờ 74 % ⇒ resume, chạy S1 v2.
- 05/12 16:15 S1 v2 xong (khung 5, 6 về HEAD; chay_thu 313 ĐẠT / 5 LỖI); kiểm v2 CHƯA ĐẠT (khung 7 T2 13,35 → 9,84 cắt ở x 855498; khung 6 SPRINKLER
  +1,48 m² chưa định vị); S1 v3 DỪNG hạn mức (5 giờ 96 %, reset 18:50). Hẹn 18:55: resume `wf_34b9cf5a-97d` với args `{"tu":5,"lan":2}`
  (lượt gọi thứ 5 = S1 sửa v3; đuôi prompt đổi để không trúng cache "dừng").
