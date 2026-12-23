# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.

## ▶ CHẠY TIẾP TÍNH TOÁN (người dùng gõ "chạy tiếp tính toán" ⇒ làm theo mục này; ghi 18/12 tối, máy HP; C1 xong 18/12 khuya; C2 XONG 19/12 (`b4d8719` trên `main`); C3 XONG 19/12; C4 XONG 19/12 (`9ca01ab` trên `main`); C5 XONG 19/12 (`673630f` trên `main`); REVIEW CUỐI ĐỢT C XONG 21/12: 1 CHẶN + 11 NÊN SỬA ⇒ ĐỢT D; D1 XONG 22/12 (`626d3c3`), D2 XONG 22/12 (`ac8b4ad`), D3 XONG 22/12 (`7fd2345`, trên `main`) ⇒ D4 XONG 22/12 (`0c41141`) ⇒ VIỆC KẾ = REVIEW CUỐI ĐỢT D)

Quy trình (đọc trước, đủ dùng làm runbook): skill `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/SKILL.md`. Bản đồ file: `../README.md`.

**Đang ở đâu:** đợt THỦY LỰC + SƠ ĐỒ KHÔNG GIAN (`05_NEN_TANG_TINH` + `10_THUY_LUC`) **ĐÃ MERGE vào `main` 18/12 tối** (fast-forward tới `2cb964c`, 52 file trong 19_;
trước đó merge `main` vào nhánh trong worktree rồi test tổng). Mã viết xong, review 2 vòng, 0 CHẶN. Người dùng đã chốt 17 câu 9.3 (18/12 tối) ⇒ đợt C dưới.
- Mã: `main` `07_CAD/19_TINH_TOAN_PCCC/`. Worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc` = `b4d8719`) GIỮ để viết mã tiếp khi phiên
  báo cháy đang sửa cây chính; trước khi viết: trong worktree `git merge main`.
- Lệnh trong plugin (build `main` tự gom 19_): `PCCC_TINHTOAN`, `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG`, `PCCC_TT_SODOKG`,
  `PCCC_TT_GHIK` — đã khai `DS_LENH` + `PackageContents.xml`, có trang palette "Tính PCCC" (C5). `20_Tinh_PCCC` KHÔNG còn trong build.
- Test tổng 18/12 tối trên kết quả merge (log `%TEMP%\tt_test_tong_1812c`): `thu_tinh_toan` TAT CA DAT **1507 ca**; `bien_dich_thu` OK; `thu_cad_tinh` TAT CA DAT;
  `thu_mcp` TAT CA DAT; `chay_thu` 6 LOI; `kiem_lien_ket` 12 lỗi, 39 cảnh báo.
- **Lỗi CÓ SẴN được chấp nhận** (không do 19_): `chay_thu` đúng 6 LOI ca nhận vùng báo cháy — `hoc_bao_chay khung 7`, `hoc_bao_chay khung 6 SPRINKLER`,
  `TESTVUNGBCHAY quet tang 1 + lung`, `nha pho goc (INSUNITS 1)`, `nha pho: P.101 8,3`, `Khoi cung 9 (a)-(c)`; đối chứng: chạy ở `main` HEAD `c23eb5f` (chưa có 19_)
  ra y hệt 6 LOI. **Từ 22/12 (mốc D báo cháy đã vào nhánh) còn 5 LOI**: danh sách trên trừ `Khoi cung 9 (a)-(c)`. `kiem_lien_ket`: 12 lỗi đều ở skill phiên khác (`tkpccc-chon-vung` 6 đường dẫn chết + thiếu model/effort, `tkpccc-hsnt` 2, `tkpccc-ghi-chu-ban-ve` 1,
  `tkpccc-cad-console` `TKPCCC.Mcp.exe` 1). Lỗi mới ngoài danh sách này ⇒ sửa tới khi đạt.
  Lưu ý 21/12 chiều: phiên báo cháy (mốc D, `b13d397`) báo `chay_thu` 341 / 5 LOI ⇒ sau `git merge main` vào worktree danh sách LOI có sẵn đổi: đối chứng bằng `chay_thu` ở `main` HEAD, lấy danh sách đó.

**C1 XONG 18/12 khuya** (`4687bb0`, `main` + nhánh `tinh-toan-pccc`): A_1 = 0,01108 ở 2 JSON vi_du, Excel mẫu (I172, S228), test web, `CaMau`; `LoiTs.M_MPA` = 100;
lưu ý đầu thuyết minh + bước kiểm bơm in cả MPa và m; ca vàng PVT theo tsx lõi TS, số mét = số TS × 100/101,972; nút ? `10_THUY_LUC.md`. Test tổng (log `%TEMP%\tt_test_tong_1812d`):
1507 ca DAT, biên dịch OK, accoreconsole DAT, `thu_mcp` DAT, `npm test` 68/68, `chay_thu` đúng 6 LOI có sẵn; `kiem_lien_ket` cây chính 10 lỗi (đều skill phiên khác;
chạy TRONG worktree thêm 2 lỗi đường dẫn worktree của skill này — bỏ qua); pytest 1 FAIL = `test_kiem_lien_ket` (cùng các lỗi có sẵn đó).

**C2 XONG 19/12** (`868a0bd` + merge `b4d8719`, `main` + nhánh `tinh-toan-pccc`) — #12 + #17: nguyên văn có sẵn ở `01_TRI_THUC/08_CHUA_CHAY_NUOC/`
(`qcvn10-2025-nuoc-chua-chay.md` 2.3.1 diện = Phụ lục C, 2.3.2 miễn 400 m, Bảng C.1; `qcvn10-2025-phu-luc-h.md` H.1.3.3, H.1.5.3). Tham số mới `TL_NGOAI_DIEN` /
`TS_NGOAI_DIEN` (Có / Không, mặc định Không): Không ⇒ Q ngoài = 0 + CẢNH BÁO "KHÔNG cộng"; Có mà Q = 0 ⇒ CẢNH BÁO 2.3.2; Có, Q ≤ 20 l/s, t > 1 h ⇒ CẢNH BÁO H.1.3.3.
Kênh `TsSoLieu.CanhBaoVao`; #17 giữ `max(...) + Q_ng` theo H.1.5.3; nút ? `[C81]`–`[C85]`. Test: `thu_tinh_toan` **1516 ca** DAT, `thu_cad_tinh` DAT (log `%TEMP%\tt_test_tong_1812e`);
trên kết quả merge `main` mới (log `%TEMP%\tt_test_tong_1912a`): `bien_dich_thu` OK, `chay_thu` đúng 6 LOI có sẵn, `thu_mcp` DAT. `kiem_lien_ket` cây chính 12 lỗi đều skill phiên khác
(`tkpccc-chon-vung` 10, `tkpccc-hsnt` 2; lỗi `thuy_luc` của skill này đã sửa). Lưu ý: `chay_thu` có ca thời gian `Ban ve that test bao chay.dwg dung phong < 15 s` thỉnh thoảng
trượt sát ngưỡng (15006 ms lần 19/12 sáng; chạy lại DAT) — của báo cháy, không do 19_.

**C3 XONG 19/12** (#9 K đầu phun; nhánh `tinh-toan-pccc` ⇒ `main`, xem LICH_SU 19/12) — `KGhiChu.cs` (thuần): K đọc theo thứ tự sửa tay > XData `k` > thuộc tính
(tag K / K_FACTOR / HE_SO_K / K_GPM, hoặc tag khác có giá trị là nhãn K) > NHÃN chữ sát đầu ("K80", "K=5,6", "K 5.6 gpm", "K80 68°C"; ≤ 1 m, mỗi nhãn một đầu gần nhất)
> TÊN BLOCK ("SPRINKLER-K80") > GHI CHÚ CHUNG (DText/MText có sprinkler / SPK / đầu phun, trong hay ngoài khung; chỉ khi một giá trị) > `TL_K` + K11. Số nguyên trần < 8 ("K2")
không là K. Thẻ mới **Đầu phun (K)** (`TrangThuyLuc`): sửa K theo nhóm block / từng đầu, ô K theo đơn vị `TL_K_DV` hoặc kèm đơn vị, xoá trống = trả K bản vẽ, giữ khi
quét lại cùng bản vẽ (`PhienThuyLuc.KNhap`, `SuaK`); nút "Ghi K đã sửa vào bản vẽ" = lệnh MỚI **`PCCC_TT_GHIK`** (XData `k`, không dấu nhắc ⇒ 9.2 nay 8 lệnh).
Dòng QUET thêm `k_xdata= k_thuoc_tinh= k_chu= k_ten_block= k_ghi_chu= k_nhap= k_mac_dinh=`; thẻ Số quét được thêm dòng nguồn K; cảnh báo "K lấy mặc định" chỉ khi còn đầu
thiếu K. Chưa làm (để sau, chưa ai cần): MLeader / Leader chỉ vào đầu, nhiều K ghi chú chung tự khớp theo hướng đầu (hiện cảnh báo, sửa theo nhóm block).
Test (log `%TEMP%\tt_test_tong_1912b`): `thu_tinh_toan` 1565 ca DAT; `thu_cad_tinh` DAT (+6 ca K); `chay_thu` đúng 6 LOI có sẵn; `thu_mcp` DAT; `kiem_lien_ket` 12 lỗi phiên khác.
**C4 XONG 19/12** (#14; `9ca01ab`, nhánh `tinh-toan-pccc` ⇒ ff `main`, chi tiết LICH_SU 19/12 C4) — thiết kế `KE_HOACH_THUY_LUC.md` mục **4.3b**: mỗi khối vòng = cung S
(cây Steiner KMB nối điểm vùng) + đoạn tương đương n → x, `a_tđ = max(A_1, A_2)/4` (hai nửa = hai đường rời nút ít sức cản nhất); x ∈ S ⇒ cụt hai phía; mạng thành cây ⇒ giải
như CAY. `TL_PP_VONG` mặc định "½ Q mỗi nửa cho mọi cấu hình vòng"; `giai_mang` chỉ khi chọn "Giải mạng mọi trường hợp". Vòng đơn giữ số cũ (G9, G9c, G9d, G9f).
Test (log `%TEMP%\tt_test_tong_1912c`): `thu_tinh_toan` **1593 ca** DAT; `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `chay_thu` đúng 6 LOI có sẵn; `kiem_lien_ket` 12 lỗi phiên khác.
Chưa có ca thử: > 16 tổ hợp ứng viên, điểm vào lần 2 (vào S tại đầu phun), tủ trên hai nửa của khối dưới E; JSON phiên chưa xuất `KhoiVong`/`NutKhoi` — đưa vào bài review.
Review `cad-review` chưa chạy cho C1–C4: chạy MỘT lần cuối đợt C (sau C5); C4 là phần nặng nhất ⇒ review đọc kỹ `GiaiMang.QuyKhoi*`, `GiaiCay`, `GiaiCauHinh`.
**C5 XONG 19/12** (#13 + 9.2; `06ed59a`, `9a815a2`, `673630f` trên `main` + nhánh, chi tiết LICH_SU 19/12 C5) — phần tích hợp 20_ chưa commit 14/12 (10 file chung) SAO LƯU ở
`07_CAD/20_Tinh_PCCC/00_QUAN_LY_DU_AN/tich_hop_20_chua_commit_1412.patch` + `ban_sao_file_chung_1412/` (chưa track) rồi gỡ; `build.bat` + glob của `chay_thu`, `thu_mcp`,
`thu_ban_quyen`, `bien_dich_thu` lọc bỏ `20_Tinh_PCCC`; 8 lệnh vào `DS_LENH` + `PackageContents.xml`; trang "Tính PCCC" = lưới 8 thẻ (`PhanHe.TINH_PCCC`); `build.bat` chép
`Contents\tinh_toan\{01_TRI_THUC_TINH,03_DU_LIEU_TINH}`; `chay_thu.ps1` gọi `thu_tinh_toan.ps1` + `thu_cad_tinh.ps1`; `kiem_lien_ket` loại `04_KIEM_THU_TINH`, `20_Tinh_PCCC` vào SKIP;
`HUONG_DAN_SU_DUNG.md` 4.8. Sửa thêm lỗi CÓ SẴN của `build.bat`: chốt worktree / Temp viết `\.claude\worktrees\` mà `findstr` coi `\` là ký tự thoát ⇒ không bao giờ khớp,
build trong worktree đã trỏ liên kết `ApplicationPlugins\TKPCCC*.bundle` sang worktree (đã trả về cây chính bằng `cai_dat.bat /lai`; sửa thành `\\`, thử lại: không đụng liên kết).
Test (log `%TEMP%\tt_test_tong_1912d`, worktree = `main`): build OK; `chay_thu` 327 DAT / đúng 6 LOI có sẵn / 5 bỏ qua (+2 dòng 19_: 1593 ca DAT, `thu_cad_tinh` DAT); `thu_mcp` DAT;
`thu_gui` lần 1 LOI `cad_tt` đầu tiên (chập chờn), chạy lại TAT CA DAT (palette, PCCC_HELP 51 lệnh); `kiem_lien_ket` 12 lỗi đều skill phiên khác, 31 cảnh báo.
Người dùng chốt 21/12: (1) BỎ `GhimPalette` (`BangChinh.cs` trả về HEAD, bản cũ còn trong `ban_sao_file_chung_1412/`); (2) GỠ hẳn sửa cửa sổ 14/12 dùng `CuaSoCad20`
ở `BangTraCuu.cs`, `LenhBotChat.cs`, `LenhYoutube.cs` (không áp lại). Còn treo: (3) thử tay trang "Tính PCCC" trên AutoCAD thật (build `main` ở cây chính).

**REVIEW CUỐI ĐỢT C XONG 21/12** (workflow `wf_52de9a14-ef4`, 4 góc C4 / C3 / C1+C2 / C5 Opus max + 1 kiểm chứng đối kháng, mã `673630f`): **1 CHẶN, 11 NÊN SỬA
(kiểm chứng: cả 12 ĐÚNG), 19 GHI CHÚ ⇒ CHƯA chốt đợt C.** Bảng + nơi lưu chi tiết: `REVIEW_THUY_LUC.md` mục 4; đủ đầu vào / cách sửa / bằng chứng: `review_dot_c/review_dot_c.json`;
chương trình thử của reviewer: `review_dot_c/rv_*` (sửa `$S`/`$W` trong script rồi chạy). Test tổng cùng mã (log `%TEMP%\tt_test_tong_2112a`): build OK; `chay_thu` 327 DAT /
đúng 6 LOI có sẵn / 5 bỏ qua (19_: 1593 ca DAT, `thu_cad_tinh` DAT); `thu_mcp` DAT; liên kết ApplicationPlugins vẫn trỏ cây chính. C5-1 (`.gitignore` thiếu
`Contents/tinh_toan/`) đã sửa luôn ở cây chính khi ghi sổ.

**D1 XONG 22/12** (`5ca5dd2` D1, `776ea73` D1b, `3f975ea` D1c, `ed7f27d` D1d, `b3348c9` D1e, `ded44e5` D1f, `415bebf` D1g, cuối `626d3c3`; `main` + nhánh; chi tiết LICH_SU 22/12, `REVIEW_THUY_LUC.md` mục 5, `KE_HOACH_THUY_LUC.md` 4.2 bước 10,
4.3b, 4.7.1, 4.7.1c, 4.7.2, 4.7.3):
- C4-1 … C4-7 sửa hết. Tủ rẽ trong vùng: QVT lấy ra đúng nút rẽ trong giải mạng, so áp tại đó [KBT:25], [KBT:41] (không cần hỏi thêm người dùng).
- Ba vòng kiểm chứng tìm thêm lỗi CÓ TỪ TRƯỚC, sửa luôn: (1) tủ bất lợi = tủ cho PB lớn nhất, mỗi tủ là một trường hợp tính đủ với vùng riêng (trước chọn theo tổn thất riêng của họng, PB thấp
  8–19 %); (2) cột áp bơm so HAI ĐƯỜNG đi trọn tới bơm, mỗi đường 20 % của chính nó (trước so tại nút rẽ rồi bỏ một đường, PB thấp tới 8,9 %); (3) họng riêng nhiều mạch khác tầng chọn tủ theo PB_VT;
  (4) Qbom lớn nhất của mọi phương án; (5) vùng tự động: mọi vị trí nút n phải đủ Q_yc ⇒ số đầu không đổi theo P lăng; (6) K6 (cả họng riêng cùng bơm), K14, cảnh báo đúng phương án được chọn; phương án (b) lỗi ⇒ lỗi chặn;
  (7) khối nhiều vòng nối nhau (> 4 khối hai vị trí nút n): bộ phương án thử không theo P lăng; (8) hết "lỗi nội bộ: cân bằng khối lượng" ở bản vẽ cao độ gốc lớn; (9) thêm cảnh báo: tủ khai RIÊNG mà vẽ trên ống
  sprinkler (PB thấp 7–18 %), tủ rời nguồn bị bỏ, nhiều nguồn như nhau (hai block của một cụm van ≤ 3 m tính là một);
  (10) đa giác vùng bắt điểm đúng đầu phun từng bỏ sót IM LẶNG đầu trên cạnh (6/12 đầu); (11) nhiều đầu xa như nhau (nhà đối xứng) tính hết, lấy PB lớn nhất (trước chọn theo toạ độ: 0,108 thay vì 0,151);
  (12) họng RIÊNG cùng bơm: ống về bơm đánh dấu "cả Q" / "hút" mang Q_CT + QVT ở cả hai cột áp ⇒ người dùng phải đánh dấu ống chung hai mạch; (13) tủ ở đoạn vòng không có nước sprinkler: QVT đi đường ít sức
  cản nhất; (14) van báo động được chọn làm nguồn trước công tắc dòng chảy. Tốc độ: 80 tủ 5 tầng ≈ 1 s, 320 tủ 20 tầng ≈ 4,5 s.
- Xoá vẽ lại một ống đúng chỗ cũ, vẽ ngược chiều, vẽ liền hay cắt khúc, theo thứ tự khác, nhà xoay, lật gương, toạ độ VN2000 ⇒ kết quả không đổi (trước: ≈ 5 % mạng nhiều vòng đổi PB, chia khúc một ống của
  lưới đều 3 × 3 đổi PB ở 13 % số lưới). Ngoại lệ còn lại và số đo: `10_THUY_LUC.md` mục 4 bước 7.
- Test: `thu_tinh_toan` **1827 ca** DAT (132 đột biến: 128 đỏ, 4 không đổi kết quả); `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `chay_thu` đúng 5 LOI có sẵn (log `%TEMP%\tt_test_tong_2212d`).
- Cần nhớ khi trả lời người dùng: ½ Q (chốt 18/12 #14, giữ nguyên) lệch giải mạng cả hai phía; **HỆ LƯỚI (hàng nối cả hai ống góp) cao hơn 4–60 lần ⇒ nên chọn "Giải mạng mọi trường hợp"**.
  Số đo ở `01_TRI_THUC_TINH/10_THUY_LUC.md` mục 8, 8.1. Plugin cảnh báo ở K19 (D3).

**D2 XONG 22/12** (`ac8b4ad`, `main` + nhánh; chi tiết LICH_SU 22/12 D2, `REVIEW_THUY_LUC.md` mục 6) — K đầu phun, C3-1 … C3-7 sửa hết:
- Đi qua ô K không còn đổi nguồn K (so theo chữ đang hiện); K đoán gõ lại KÈM đơn vị = xác nhận. "K80" ở ô sửa, `PCCC_TT_GAN` và nhãn bản vẽ ra một K; đơn vị lạ ⇒ từ chối.
- Nhãn đo từ mép hình bao chữ; "K115 SPRINKLER" vừa là nhãn vừa là ghi chú chung; nhãn không gắn được ⇒ báo. K11 CẢNH BÁO khi có K đoán; bước P1 ghi nguồn K của đầu chủ đạo (`NutMang.NguonK`).
- Test: `thu_tinh_toan` **1910 ca** DAT (52 đột biến: 51 đỏ, 1 không đổi kết quả); `bien_dich_thu` OK; `thu_cad_tinh` DAT (+ ca đọc K từng đầu, thuộc tính block, XData GHIK); `thu_mcp` DAT; `chay_thu` đúng
  5 LOI có sẵn (log `%TEMP%\tt_test_tong_2212e`).

**D3 XONG 22/12** (`7fd2345`, `main` + nhánh; chi tiết LICH_SU 22/12 D3, `REVIEW_THUY_LUC.md` mục 7):
- K18 nước ngoài nhà (phép kiểm + dòng bảng TỔNG, chung câu nhắc hai chế độ, ngưỡng H.1.3.3 từ JSON); ống về bơm "cả Q" / "hút" mang thêm Q ngoài nhà.
- K19: ½ Q luôn so với giải mạng cùng vùng, cùng tủ; CẢNH BÁO khi thấp hơn quá 1 % hoặc áp sau bơm cao hơn quá 1,5 lần ⇒ người dùng chọn "Giải mạng mọi trường hợp". Vòng dài DN65, DN80 và hệ lưới hay gặp.
- Mạch họng riêng có vòng: mỗi nửa ½ QVT. GGA hết trường hợp không hội tụ. Excel mẫu: hết giá trị lưu sẵn cũ.
- Test: `thu_tinh_toan` **1927 ca** DAT (51 đột biến: 48 đỏ, 3 không đổi kết quả); `bien_dich_thu` OK; `thu_cad_tinh` DAT; `thu_mcp` DAT; `npm test` 68/68; `chay_thu` đúng 5 LOI có sẵn (log `%TEMP%\tt_test_tong_2212f`).

**D4 XONG 22/12** (`0c41141`, `main` + nhánh; `REVIEW_THUY_LUC.md` mục 8) — chỉ chữ: thẻ palette, trợ giúp lệnh, hướng dẫn, nút ? mục 2, README; `cong_vung.cjs` lọc 20_. `thu_gui` lần 1 một LOI (lần gọi đếm qua MCP trả rỗng, chập chờn như hôm trước), chạy lại TAT CA DAT (28).

**VIỆC KẾ = REVIEW CUỐI ĐỢT D** (một lần, < 5 agent, Opus max, vai `cad-review`): phần sửa từ D1g (`415bebf`), D2 (`ac8b4ad`), D3 (`7fd2345`), D4 (`0c41141`); D1–D1f đã có ba vòng kiểm chứng. Rồi sửa, test tổng, merge.

**ĐỢT D: SỬA THEO REVIEW CUỐI ĐỢT C** (mỗi Dn một task nhỏ, thứ tự dưới; mã 19_ trong worktree, `git merge main` trước; đọc dòng của mã đó trong
`review_dot_c/review_dot_c.json` (trường `dau_vao`, `cach_sua`, `bang_chung`) + kết luận kiểm chứng; viết mã: `general-purpose` opus "Vai: agent `cad-lap-trinh`"
effort high; xong: `thu_tinh_toan.ps1 -PhepTinh 10` + test tổng, merge như skill; review lại MỘT lần cuối đợt D, chỉ phần sửa):
- ~~D1 (CHẶN)~~ XONG 22/12 (xem trên).
- ~~D2~~ XONG 22/12 (xem trên).
- ~~D3~~ XONG 22/12 (xem trên). C12-7 còn lại: BÁO người dùng file chưa track `08_BANG_TINH/thuy_luc/mẫu 2 hàng ko cùng đặc tính.xlsx` còn A_1 = 0,001108 (I207, S263), không tự sửa.
- ~~D4~~ XONG 22/12 (xem trên).
Xong đợt D ⇒ "Sau đợt C" dưới. **ĐỢT C: sửa theo chốt người dùng 18/12 tối** (nguyên ý + cách làm: `KE_HOACH_THUY_LUC.md` cuối mục 9.3, khối "NGƯỜI DÙNG CHỐT 18/12 tối").
Mỗi task dưới = một task nhỏ (xong ⇒ test liên quan, ghi sổ, commit, push, sang phiên mới). Mã 19_ viết trong worktree (`git merge main` trước), merge như skill.
- ~~C1~~ XONG (xem trên) — #4 + #5: `A_1 0,001108 ⇒ 0,01108` ở `08_BANG_TINH/thuy_luc/vi_du/mat_bang_so_bo.json`, `so_lieu_nha_may_nhua.json`,
  `04_BACKEND/shared/test/thuy_luc.test.ts` (đáp số web theo; `npm test`), `19/04_KIEM_THU_TINH/Thu10_CaMau.cs`, ví dụ trong `19/01_TRI_THUC_TINH/10_THUY_LUC.md`.
  #5: `LoiTs.M_MPA` 101,972 ⇒ 100 (hệ số chung 1 MPa = 100 m như `HongBom.M_MPA`); bước KẾT QUẢ CUỐI (PB, cột áp bơm, H bơm 65 %/140 %) in cả MPa và m;
  sửa ca vàng `Thu10_LoiTs` (số m lệch web ≈ 2 %: ghi rõ trong ca + nút ?); không sửa web (#6).
- ~~C2~~ XONG (xem trên) — #12 + #17: tra NGUYÊN VĂN QCVN 10:2025/BCA (`01_TRI_THUC/` hoặc FP `laws_search` CSDL pccc) diện công trình phải có chữa cháy ngoài nhà và cách cộng Q ngoài
  vào Q bơm; plugin chỉ cộng `TL_Q_NGOAI` khi thuộc diện (tham số chọn "thuộc diện" + cảnh báo), nút ? ghi diện + căn cứ; thiếu nguyên văn ⇒ "CHƯA CÓ NGUYÊN VĂN".
- ~~C3~~ XONG (xem trên) — #9: `QuetMangOng` đọc K theo thuộc tính block (đã có: K, K_FACTOR, HE_SO_K, K_GPM) ⇒ thêm đọc từ GHI CHÚ (chữ "K80", "K=5,6", "K 5.6" gần đầu / trong
  chú thích) ⇒ không có thì `TL_K` 5,6 + cảnh báo (đã có). UI `TrangThuyLuc`: KHU SỬA K (theo đầu / theo nhóm block), ghi XData phiên; ca thử + accoreconsole.
- ~~C4~~ XONG (xem trên) — #14: mạch vòng chia ½ Q (B.2.12) cho MỌI cấu hình vòng (cả khối nhiều vòng, mỗi tầng một vòng + 2 ống đứng): đổi mặc định `TL_PP_VONG` + `GiaiMang` dạng B212
  mở rộng; thiết kế trước (đọc KE_HOACH mục 4 về GiaiMang / B212), agent `cad-lap-trinh` effort high, review `cad-review`.
- ~~C5~~ XONG (xem trên) — #13 bỏ `07_CAD/20_Tinh_PCCC` khỏi build + tích hợp file chung 9.2 của 19_ (FILE CHUNG, cây chính): phần sửa dở 14/12 CHƯA COMMIT tích hợp 20_ nằm trong
  `07_CAD/05_NEN_TANG/cad/Lenh.cs`, `05_NEN_TANG/ui/KhoiDongUi.cs`, `TKPCCC.bundle/PackageContents.xml`, `build.bat` (dòng 69–78 chép `tinh_pccc_20`), `07_CAD/README.md`,
  `00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md` (+ `TKPCCC.bundle/Contents/tinh_pccc_20/` chưa track). Cách: TRƯỚC HẾT sao lưu `git diff` các file đó ra patch trong
  `07_CAD/20_Tinh_PCCC/00_QUAN_LY_DU_AN/` (thư mục chưa track, giữ nguyên 20_ trên đĩa), chỉ gỡ khối liên quan 20_ (không đụng phần khác, vd `BangChinh.cs` 43 dòng không
  nhắc 20_), `build.bat` bỏ `20_*` khỏi vòng gom `??_*\??_*\cad|ui`; rồi làm 9.2 (DS_LENH 7 lệnh, PackageContents 7 lệnh, `build.bat` chép `tinh_toan`, `chay_thu.ps1`
  gọi `thu_tinh_toan.ps1`, nút "Tính PCCC" ⇒ `PCCC_TINHTOAN`, `kiem_lien_ket` loại `04_KIEM_THU_TINH`). Từ C3 là **8 lệnh**: thêm `PCCC_TT_GHIK`. Hỏi người dùng nếu phiên khác còn đang sửa các file đó.
  Đã soát 18/12: 19_ và 20_ KHÔNG trùng tên lệnh, không trùng thành viên `partial class Lenh` (namespace `TKPCCC.TinhToan*` vs `TKPCCC.TinhPccc20`).
- Còn treo, chờ người dùng: thử tay UI 7.6 trên AutoCAD thật; thao tác "Xác nhận DN" (REVIEW mục 3 (1)) có làm không.
- Sau đợt C: phép tính kế (Bước 2 tạm hoãn từ 07/12): soát `workflow/buoc2_phep_tinh.js` theo khung `05_NEN_TANG_TINH` thật, chạy TỪNG phép tính một (429).
Luật nhịp (22/12, `CLAUDE.md` gốc QUY TẮC SỐ 1): xong mỗi việc ⇒ ghi TIEN_DO + LICH_SU, commit, push rồi làm luôn việc kế trong cùng phiên; ngữ cảnh 80 % mới sang phiên mới.

## 23/12 (máy ADMIN) — CỘT ÁP QUẠT HÚT KHÓI: bảng tính Excel XONG, plugin chờ người dùng giao
`13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/`: `BANG_TINH_COT_AP_QUAT.xlsx` (hình thức theo mẫu người dùng, đã sửa lỗi của mẫu) + `README.md` (chỗ đã sửa, ô nhập, công thức từng cột).
Việc kế khi người dùng giao plugin: hỏi 2 điều còn chờ ở cuối `README.md` (số co / tê / côn, tính theo nhiệt độ nào), rồi viết mã ở `13_HUT_KHOI_BU_KHI/cad`, `ui`
(build chỉ gom hai cấp thư mục, `01_COT_AP_QUAT/cad` sẽ không được gom).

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
