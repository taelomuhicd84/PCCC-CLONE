# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.
(Rút gọn 23/12; bản đủ có diễn biến từng ngày 01/12–22/12: `git show da979cc:07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/TIEN_DO.md`.)

## ▶ Phép tính 15: thông gió (thoát khói) tự nhiên (25/12 16:05, ĐÃ SỬA THEO SOÁT, CHỜ CẢ BỘ THỬ)
Người dùng giao 25/12: thêm tính thông gió tự nhiên bằng NFPA 204 và bằng áp suất theo file "hút khói tự nhiên 2025 vip pro.xlsx", xem và điều chỉnh hợp lí, form gọn gàng giống file đó, làm plugin.
Nguồn sự thật: `KE_HOACH_THONG_GIO.md`; nội dung nút ? trong nhánh: `01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md`. Đồ nghề, PDF, ảnh, log thử: `C:\TKPCCC_THU\tg15` máy ADMIN (`log\`, `anh\`).
- XONG: mã + sửa theo soát đã commit, push trên nhánh `tinh-15` (worktree `C:\TKPCCC_THU\Temp\wt_15`, `c4407031`, rồi trộn `main` tới `3571284d`). Trên mã đó, từng bộ riêng đều đạt: `thu_tinh_toan -PhepTinh 15` 397 ca, `thu_trang` 347, `thu_cad_tinh -Chi tg` 16/16, `bien_dich_thu`.
- Soát hai góc: 2 CHẶN, 9 NÊN SỬA, đã sửa hết (`C:\TKPCCC_THU\Temp\review_15_loi.md`, `review_15_giao_dien.md`). Đổi so với kế hoạch: thêm dòng 23 "Q2 khi đáy lớp khói ở Y (Q2k)", lực đẩy chỉ trên z2 − Y (trước báo ĐẠT sai); NFPA tính tới tâm cửa thoát (d − hv);
  6 m/s so bằng vận tốc trung bình Cd·V1; hệ số gõ tay không dẫn tiêu chuẩn; z1 chưa gõ thì theo cửa bù khí sát sàn; T1 cao hơn H.3 thì cảnh báo; khoá vẽ lại bảng thêm tâm vùng; lăn chuột không đổi ô chọn.
- Số mẫu, Excel → plugin: A: H1 3,72 → 3,30 m; z0 4,22 → 3,80 m; V2 2,46 → 4,23 m/s; Q1tt 4,89 → 2,99; Q2tt 4,89 → 5,46 m³/s; mới có Q2k 4,04. B: Av cần 183 → 26,8 m². Lý do từng dòng: mục 10 của `01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md`.
- **VIỆC KẾ:** (1) xem ảnh `anh\form_ap_suat_cuoi.png`, `form_nfpa.png`; (2) trong worktree `git merge main`, rồi `C:\TKPCCC_THU\log_tl\test_tong_admin.ps1 -W C:\TKPCCC_THU\Temp\wt_15 -Main <gốc cây chính>` lần lượt `-Chi build`, `-Chi cad`, `-Chi nhe`;
  (3) `git merge --ff-only tinh-15` ở cây chính, dựng gói (`nap_admin.sh`, `thu_goi_admin.ps1`); (4) AutoCAD thật trên bản chép, chỉ khi không có `acad.exe` nào mở: `C:\TKPCCC_THU\tg15\gui15.ps1 -W <cây đã dựng> -Muc 15 -Diem "1011882,1669947"` qua `Cong.exe` (điểm này đã thử, ra sảnh 93,16 m²), xem ảnh;
  (5) sửa `KE_HOACH_THONG_GIO.md` theo mục SOÁT ở trên, ghi `README.md`, `LICH_SU.md`, push `main` + `tinh-15`; (6) tin kết cho người dùng: cách mở, bảng ngắn số Excel và số plugin kèm lý do, điều chưa kiểm được, nhắc gửi NFPA 204 tiếng Việt.
- Ghi nợ, không sửa trong đợt này: lưới dùng chung `05_NEN_TANG_TINH/ui/LuoiThamSo.cs` (phép tính 10, 13, 16) bị lăn chuột đổi ô chọn, chép `LanChuot` của `TrangThongGio.cs` sang; `TT_VeBang` (`05_NEN_TANG_TINH/cad/KhungCad.cs`) để ô mở đầu bằng "=" thì AutoCAD hiểu là công thức, in `####` (lệnh của 15 đã tự bỏ dấu "="); `TT_HkTenPhong` (13) không đọc tên phòng nằm trong block của nền kiến trúc; `TT_TgHoiVung` chép vòng hỏi phòng của `TT_HutKhoi`, sửa cách nhận phòng thì sửa cả hai.
- Chờ người dùng (không chặn): bản NFPA 204 tiếng Việt chỉ có ở OneDrive máy HP; có file đó thì đối chiếu các trị số NFPA ở mục 6 của kế hoạch.

## ▶ Phép tính 19: sụt áp, thiết bị đóng cắt điện (25/12 15:45, MÃ ĐÃ GHÉP, CÒN SOÁT)
Người dùng giao 25/12: đọc bản vẽ "5. EL" của hồ sơ mẫu, thêm tính sụt áp và thiết bị đóng cắt vào plugin; "dùng nhiều agent nhất có thể nhưng không được crash máy, màn hình xanh, tràn ram". Nguồn sự thật: `KE_HOACH_SUT_AP_DONG_CAT.md` (8.11, 8.12 thắng các mục trước). Báo cáo agent: `review_19/dot_1.md`, `review_19/dot_2.md`.
- XONG: lõi tính, bảng, thuyết minh, bộ đọc sơ đồ, ba lệnh `PCCC_TT_DIEN`, `PCCC_TT_DIEN_L`, `PCCC_TT_DIEN_BANG`, trang 19, tri thức. Đã ghép vào nhánh `tinh-19` (`444149c9`, đã đẩy; worktree `C:\TKPCCC_THU\Temp\wt_19`).
- ĐÃ THỬ trên bản ghép: `thu_tinh_toan.ps1 -PhepTinh 19` 855 ca đạt; `thu_trang.ps1` đạt. Trước khi ghép: nhóm CAD `dn` 14 ca đạt, bản vẽ mẫu đọc đủ 10 lộ và vẽ được bảng; C# khớp bản Python độc lập 5507 lộ.
- CHƯA THỬ: nhóm `dn` trên bản ghép, các nhóm CAD khác, AutoCAD thật có giao diện, cả bộ thử.
- ĐANG CHẠY đợt 3 từ 15:55 (Workflow, run `wf_87407267-37c`): việc 1 và 2 dưới đây, sửa trong `wt_19` (đã merge `main`, `c0d4d80b`), chưa commit; `wt_19l` là bản chụp đứng yên cho người soát. Dừng giữa chừng: `git status`, `git diff` trong `wt_19` rồi giao lại phần thiếu.
**VIỆC KẾ:**
1. Làm mục 8.12 (một agent sửa C# và ca thử, một agent sửa bản Python, rồi so lại), cập nhật tri thức.
2. Merge `main` vào `tinh-19`. Soát mã một lần (`cad-review`), nhiều góc: công thức so với nguồn, lệnh CAD, trang, bộ đọc; sửa. Xem ảnh `C:\TKPCCC_THU\el19\anh\bang.png` và `trang_*.png`.
3. Cả bộ thử một lần (skill `tkpccc-tinh-toan-pccc`, mục Test); `thu_gui.ps1` khi không có AutoCAD nào mở.
4. Merge vào `main`, `07_CAD\build.bat`, ghi `README.md`, sổ này, `LICH_SU.md`, push; gỡ hai worktree `wt_19l`, `wt_19t`.
Báo người dùng khi xong: Icp ra 49/36/26 thay cho 40/30/22 của bảng mẫu và vì sao; không làm phần 1 của tờ EL-01 (công suất máy biến áp); bản thử `07_CAD/20_Tinh_PCCC` cùng tồn tại; file khoá cũ `.git/packed-refs.lock` (0 byte, 24/12) làm git báo lỗi "pack-refs" nhưng commit, push vẫn chạy.

## ▶▶ NGƯỜI DÙNG GIAO 25/12: BA PHÉP TÍNH MỚI (14 tăng áp – bù khí, 17 độ rọi exit / đèn sự cố, 18 âm thanh báo cháy – loa)
**Thiết kế, căn cứ, chia việc: `KE_HOACH_3_PHEP_TINH.md` (đọc trước khi làm).** Phép tính 13 hút khói do phiên khác làm song song, không sửa file của nó.
- XONG 25/12 04:50: khảo sát, chốt thiết kế; worktree `C:\TKPCCC_THU\Temp\wt_3pt` (nhánh `tinh-3-phep`, cắt từ `a3bfdb4`).
- Hồ sơ CAD tham khảo tăng áp của người dùng đang được bóc, kết quả ghi ở `12_KET_QUA/TANG_AP_MAU/BOC_TACH.md` (không commit); bản sao DWG và bản vẽ thử ở `C:\TKPCCC_THU\ta_mau\`.
- Người dùng cho phép (25/12) mở AutoCAD thật và tự bấm OK / Yes khi hiện hộp thoại; chỉ mở bản sao, không đụng bản vẽ người dùng đang mở.
- **XONG 09:20 (đợt A), đã commit trên nhánh, chưa vào `main`:** lõi 14 (`tinh-14`), 17 (`tinh-17`), 18 (`tinh-18`), mỗi lõi đã so với một bộ đối chứng viết độc lập (14: 650 ca đạt; 17: 476; 18: 1314). Mã loa + block loa (`tinh-loa`), nền mô phỏng (`tinh-3-phep`) đã trộn vào cả ba nhánh.
  Hàm của từng lõi (hợp đồng cho phần quét, giao diện): `C:\TKPCCC_THU\Temp\hop_dong_14.md`, `_17.md`, `_18.md`. Bản vẽ thử 17, 18 và đáp án: `C:\TKPCCC_THU\ba_pt\`, `12_KET_QUA/BA_PHEP_TINH/BAN_VE_THU.md`. Bóc hồ sơ mẫu: `12_KET_QUA/TANG_AP_MAU/BOC_TACH.md` (DWG trong `ta_mau` không commit: còn dữ liệu cá nhân ẩn).
- **XONG 09:45 (đợt B), đã commit trên nhánh, chưa vào `main`:** quét bản vẽ, vẽ kết quả, lệnh, trang nhập của 14 (`cd51a75`), 17 (`bd33889`), 18 (`803266a`). Ca riêng từng phần đạt; CHƯA chạy cả bộ, CHƯA mở trong AutoCAD thật, chưa `cad-review`.
  Báo cáo đủ của từng agent (dòng cần ghép, nợ, ảnh): `C:\TKPCCC_THU\Temp\dot_b_14.md`, `_17.md`, `_18.md`. Ảnh: `12_KET_QUA/BA_PHEP_TINH/{14,17,18}/`. Nợ gộp lại: `KE_HOACH_3_PHEP_TINH.md` mục 9.
- **NHÁNH GỘP: `tinh-tong` ở `C:\TKPCCC_THU\Temp\wt_tong`** (14 + 17 + 18 + loa + nền + `main` lúc 13:40), CHƯA vào `main`. Thử trên `4ac6cba9`: `thu_tinh_toan` 7266 ca đạt; `thu_trang` 452 đạt; `thu_cad_tinh` nhóm hk, mp, mp2, mpl, ta, dr, at đạt.
  Sau đó thêm: cửa thang mở từ phòng không tên là cửa vào (nhóm `ta` đạt 14:40), `LUAT.md` mục 14, 18, `README.md`, mục "Bổ sung 25/12" trong `tcvn-13456-2022.md` (tóm ý bản chép, chưa đối chiếu bản chính thức).
  Chạy thử xong thì `git checkout` file `PCCC_Blocks.dwg` của worktree: lệnh vẽ tự thêm ba block loa vào thư viện, không commit bản đó.
- **Đã mở AutoCAD thật trên bản chép (14:02):** 17 và 18 quét, đề xuất, vẽ được, không sập; ảnh `12_KET_QUA/BA_PHEP_TINH/autocad_that/`. 14 chạy tới trang, chưa thử vẽ (lúc đó buồng thang không tính được, nay đã sửa). Bộ thử: `C:\TKPCCC_THU\Temp\gui3\gui4.ps1 -W <worktree đã build> -Muc 14|17|18`, chạy qua `Cong.exe han=400 ram=3`.
- **Nhận vùng (xong 10:11, `05_NEN_TANG_TINH/cad/LocNetMp.cs`):** kiến trúc nằm trong một block thì bỏ nét rời của tuyến thoát nạn, dây, ống (giữ tường có nét song song, cửa, tên phòng), dựng mặt sàn từ tường + cửa để tách vùng gộp, tách buồng thang, thêm phần sàn sót. Thiết bị ngoài phòng ở `mb_den` 15 còn 0 / 39, bốn bản kia 0.
  Ảnh trước / sau: `12_KET_QUA/BA_PHEP_TINH/vung/`. Chỗ còn sai: `KE_HOACH_3_PHEP_TINH.md` mục 9, dòng 1.
- Kết quả soát nền, hợp đồng hàm mới: `C:\TKPCCC_THU\Temp\dot_b_nen.md`. Nợ của nền: cột vẽ polyline kín không tô hatch, đứng rời, nay không chắn tia (có lưu ý kèm toạ độ); hộp kỹ thuật lòng 1,0 × 0,8 m tường 100 bộ nhận vùng chung không thấy (`KhoiCung.cs`, phiên khác giữ).
- Luật cho agent: `C:\TKPCCC_THU\Temp\LUAT_AGENT_3PT.md`; việc nặng qua cổng `C:\TKPCCC_THU\canh\Cong.exe` (người dùng dặn: nhiều agent nhất có thể, không để máy lag, tràn RAM, CPU).
- **SOÁT HAI LƯỢT XONG, ĐÃ SỬA HẾT, ĐÃ GỘP (25/12 16:30).** `tinh-tong` (`6cd8a52`, đã đẩy, worktree `C:\TKPCCC_THU\Temp\wt_tong`) = nền + 14 + 17 + 18 + `main` lúc 16:08. Không còn agent nào chạy. Phát hiện của hai lượt: `C:\TKPCCC_THU\Temp\rv3\`, `rv4\`; báo cáo sửa của 14, 18: file kết quả workflow `w84qb1i7q`, `w1nfaw08m`.
  Thử trên bản gộp: 05 256 ca, 17 698, 18 1564, trang dr, at, nhóm CAD mp, mp2, mpl, dr, at, at2 đều đạt; năm bản vẽ thật của 17, 18 chạy lại đạt (ảnh `C:\TKPCCC_THU\Temp\that6\<tên>\ban_ve.png`).
- **VIỆC KẾ, theo thứ tự:**
  (1) XONG 16:35: 14 trên bản gộp đạt (898 ca, trang, CAD). AutoCAD thật chạy cả 14, 17, 18, quét và vẽ được; ảnh `12_KET_QUA/BA_PHEP_TINH/autocad_that/` đã gửi người dùng. Sáu bản vẽ thật chạy lại không lỗi, đã xem ảnh (`denks` 9 đèn còn 8, hết cặp đèn kẹt ở góc).
  (2) Cả bộ thử chạy nền từ 16:31 trên `tinh-tong` `e520f8c`: đọc `C:\TKPCCC_THU\Temp\ca_bo.kq` (script `ca_bo.sh`), log `C:\TKPCCC_THU\log_tl\tong\`. Mốc so: `chay_thu` 2 LOI cũ, `thu_mcp` 15 DAT, `npm test` 68, `pytest` 5 hỏng cũ. Xong thì trả `PCCC_Blocks.dwg` của worktree.
  (2b) Sửa một dòng, CHƯA LÀM: bảng kết quả lấy màu hiện hành của bản vẽ (bản vẽ đang để đỏ thì cả bảng đỏ, thấy ở `mb_den`, `mb_loa`; in ra vẫn đen). Chỗ sửa: `05_NEN_TANG_TINH/cad/KhungCad.cs`, `TT_DungBang`, ngay sau dòng đặt `LayerId` thêm `t.ColorIndex = 256;` (layer của bảng đã là màu 7). Ca đỏ trước: khối `MPSO` của `ThuCadTinh.cs` đang đặt sẵn màu hiện hành đỏ, vẽ thêm một bảng ở đó rồi in màu; `Kiem` cạnh "MP chu giai mau 7". Chạy `thu_cad_tinh.ps1` nhóm `mp`, `dr`. Đây là file nền, 10, 13, 16 cũng dùng.
  (3) `main` đi tiếp (phiên 15, 19 cũng thêm phép tính) thì `git merge main` vào `tinh-tong`: xung đột kiểu cộng dồn ở `Lenh.cs`, `PhanHe.cs`, `LUAT.md`, `CuaSoTinhToan.cs`, script thử; có mã mới thì chạy lại cả bộ thử.
  (4) Cây chính: cất bản `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md` chưa commit (là phần đầu của bản trong nhánh, so lại trước), `git merge --ff-only tinh-tong`, dựng gói (`nap_admin.sh`, `thu_goi_admin.ps1`), `thu_gui` khi không có AutoCAD nào mở.
  (5) Sổ, `README.md` (số ca), push; báo người dùng cách thử, chỗ plugin tự quyết (mục 8 kế hoạch), việc của phiên khác. Skill `tkpccc-tinh-toan-pccc`: đề xuất với người dùng vì phiên bị chặn sửa.

## ▶▶ NGƯỜI DÙNG GIAO 24/12, LÀM TRƯỚC MỌI VIỆC DƯỚI: PHÉP TÍNH 13 HÚT KHÓI
**TỰ ĐỘNG TỪ VÙNG + BLOCK THAY ĐƯỢC: đã vào `main` (`8aae18d`) và gói plugin máy ADMIN 25/12 09:22. CHỜ NGƯỜI DÙNG thử.** Thiết kế: `KE_HOACH_HUT_KHOI_TU_DONG.md`. Cách tạo lại block: skill `tkpccc-block-dong`.
- Người dùng gọi: `PCCC_TT_HK_TUDONG` (bấm hai góc quanh các mặt bằng, một lần quét nhiều tầng) hoặc nút "Tự động từ vùng"; thẻ "Vùng tự động" bật tắt từng vùng, đổi ô công trình. Kéo sửa ống, miệng, quạt rồi chạy lại: máy giữ chỗ đã sửa, chỉ tính lại.
  `PCCC_TT_HK_THAYBLOCK` hoặc nút "Thay block": lấy block trên bản vẽ thay, hoặc trả về mẫu. AI gọi: thao tác `hut_khoi` (`TU_VUNG.md`).
- **Chỗ đặt quạt, đã sửa sau khi gửi demo lần đầu:** bản `f87af98` (gói 24/12 23:46) chọn điểm giữa khúc ranh giáp mặt ngoài nên quạt đè lên cửa thoát nạn cuối hành lang và cửa sổ. Nay lấy mẫu 5 cm dọc ranh, chỉ nhận mảng tường đặc:
  không có ký hiệu cửa, nét kính, cột, vách mỏng, bậc thang ngoài nhà; mảng từ 1 m trước, rồi từ 0,5 m; ống rộng hơn mảng tường thì máy vẽ quạt quay đứng, cạnh thấp dọc tường, có côn chuyển; không có mảng nào thì đặt tạm và nhắc dời quạt.
  Kéo quạt đi chỗ khác rồi chạy lại: máy giữ chỗ, đo lại mảng tường ở đó (lệch khỏi mặt tường tới 0,5 m vẫn đo được), không thấy mảng tường thì nhắc tự soát. Bản vẽ chạy bằng gói cũ còn quạt đè cửa thì máy GIỮ quạt đó: phải xoá quạt rồi chạy lại.
  Trên mặt bằng thật, tầng 1 ra đúng mảng tường mà bản đã duyệt đặt quạt. Nợ: chiếu nghỉ thang ngoài nhà; cửa cuốn, lối mở chỉ vẽ hai nét khi bản vẽ không tô hatch tường; mẩu tường tô hatch đứng lẻ dài tới 1,2 m bị coi là cột.
- Kiểm: lõi phép tính 13: 1.026 ca; `chay_thu` 843 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER), trong đó nhóm `hk` 117 ca (mọi ca chạy kèm luồng ép dọn bộ nhớ); `thu_mcp` 17 DAT; `thu_gui` (AutoCAD thật có giao diện) và trang giao diện đạt hết; web 68 đạt; Python 50 đạt, 5 hỏng cũ (hai bộ này chạy ở `10aab82`, từ đó chỉ đổi C# của phép tính 10, 13); liên kết 4 lỗi cũ. Đã xem ảnh in, thuyết minh, mở Excel bằng Excel thật (0 ô lỗi).
- Chạy thật trên một mặt bằng hai tầng có hồ sơ đã duyệt: một lượt ra hai hệ hành lang, bảng, HTML, Excel. AutoCAD 2021 thật, bấm nút trên trang và gõ toạ độ: tự động hai tầng, kéo bề rộng ống rồi Quét lại tuyến, thay block miệng rồi trả về mẫu, dời quạt, Đề xuất tuyến, Thuyết minh, Excel đều đạt.
  Chưa thử: quét hai góc bằng chuột thật, Esc giữa lượt bằng phím thật (phím gửi ngầm AutoCAD không thấy), hết 75 giây.
- Số quy ước thêm của phần tự động, chưa có nguyên văn: cao tầng 3,6 m, ống xả lên mái = chiều cao phía trên + 2 m và 2 co, cánh cửa 0,9 m khi không đọc được. Các số còn lại như bản bấm tay ở dưới.
- **Chờ người dùng quyết:** (1) sảnh thông tầng phải hút (D.2 e) nhưng máy chưa dựng được hệ hút đồng thời nhiều tầng, đang để tắt kèm cảnh báo; (2) hành lang dài trên 60 m đang tính MỘT đoạn kèm cảnh báo;
  (3) nhiều phòng chung một quạt đang cộng lưu lượng, có thể đổi sang lớn nhất + khí rò; (4) "hơn 1 người trên 1 m² sàn": karaoke, hội trường từ 50 m² (bảng G.9 cho đúng bằng 1) đang tính là phải hút;
  (5) bình bột treo tự kích hoạt có được miễn theo D.3 b không: chưa có nguyên văn; (6) γ và vùng khói của gara: chưa có nguyên văn.
- Nợ, nhận vùng và xếp loại: "TẦNG HẦM 1-2" chưa đọc thành hai tầng; ngược lại "TẦNG 2, 3 PHÒNG HÁT" và "TẦNG 2 – 03" bị đọc thành hai tầng (có câu báo); mặt bằng không tên cạnh tầng có số thì chỉ cảnh báo; hai mảnh hành lang chung cạnh đúng tại cửa không có má tường vẫn bị gộp; lệnh bấm tay `PCCC_TT_HUTKHOI` vẫn ra hai vùng ở ngã ba qua ô mở;
  cột chọn làm lỗ bị coi là vòng khép kín; ca theo số người, hút gián tiếp qua hành lang, nhắc bù khí chưa có.
- Nợ, vẽ và sửa tay: hệ vẽ trước bản này, hoặc bản copy có xoay, thì copy rồi quét bị coi là sửa tay; số gõ theo vùng không theo sang bản copy; đổi `Kieu` quạt trên block mà không dời thì lượt sau mất; SCALE ống là block TĨNH của người dùng không đổi cỡ;
  block của người dùng có thuộc tính (ATTDEF) không hiện chữ; nhánh đúng 45° có thể đổi loại theo làm tròn; vài chỗ quạt H cao hơn 35 tới 60 Pa vì tuyến tránh hai chỗ rẽ sát nhau; HTML, Excel của hệ xong trước lúc Esc vẫn nằm trên đĩa;
  nhãn cỡ ống có chỗ đè chữ MFD, số nút lệch tim ống khoảng 1 m; miệng rộng hơn ống nhánh cần hộp nối, máy chưa vẽ; van có thể đè mép miệng ở tuyến tự vẽ; bấm lại 1 Quét mặt bằng khi tuyến còn trên bản vẽ thì ảnh trong hồ sơ mất chữ "ống đứng" tới lần vẽ sau;
  bấm Esc ở câu hỏi điểm quạt của nút 3 khi vừa sang bản vẽ khác thì số gõ của bản vẽ kia đã bỏ (có báo);
  hai vùng trùng tên thì câu "máy đo cánh cửa" của vùng này mất theo ô đã gõ của vùng kia.
- Kiểu viết từng làm AutoCAD sập (đối tượng AutoCAD tạo tạm mà không trả ngay) còn ở mã nhận vùng, dầm, bóc khối lượng, thư viện block, tiện ích, thủy lực: phiên "Vá các chỗ còn có thể làm AutoCAD sập ngẫu nhiên" (mở 25/12) đang làm, phiên khác đừng sửa chồng.
- Đường dẫn bản vẽ thử, ảnh, kịch bản: máy ADMIN `C:\TKPCCC_THU\hk2` (không commit; repo công khai nên không ghi tên công trình).

**Bản bấm tay: đã vào `main` (`53af2d6`) và gói plugin ở máy ADMIN tối 24/12. CHỜ NGƯỜI DÙNG thử trên AutoCAD thật.** Lệnh `PCCC_TT_HUTKHOI`, `PCCC_TT_HK_DEXUAT`, `PCCC_TT_HK_TUYEN`, `PCCC_TT_HK_VE`. Công thức, số đối chứng, thiết kế: `KE_HOACH_HUT_KHOI.md`.
- Kiểm trên bản đã trộn phần nhận vùng mới của báo cháy: `chay_thu` 747 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER), trong đó lõi 4.737 ca; nhóm `hk` 39 DAT; `thu_mcp` 15 DAT; `npm test` 68; `pytest` 50 đạt, 5 hỏng cũ; gói plugin `GOI DAT` (166 ca).
  Chạy thử trên một công trình thật có hồ sơ đã duyệt, Excel mở bằng Excel thật 0 ô lỗi, một agent tính lại độc lập cả tuyến lệch 1,3 %.
- Số quy ước, chưa có nguyên văn: V ống 12 m/s, V miệng 8 m/s, 5.000 m³/h một miệng, cao ống ≤ 500 mm, rộng / cao ≤ 4, hiệu suất 0,5, miệng 30 Pa, van 30 Pa, phần ngoài mặt bằng 5 m + 1 co vát, hệ số xả 1,0, cao cửa 2,1 m.
  Khí rò qua van khói đóng: công thức chưa có nguyên văn nên chỉ có ô gõ số (`HK_QRO`). Loại "thư viện, kho lưu trữ γ = 7" bỏ vì repo chưa có nguyên văn điều 7.7, dùng γ = 5 (lưu lượng lớn hơn).
- Chưa thử: cửa sổ AutoCAD thật; UCS xoay, bản vẽ theo mét, polyline 2D / 3D kiểu cũ; tên phòng nằm trong block, Xref (ra "Vùng 1", sửa ở ô Tên vùng).
- Nợ: hai nhánh đâm đầu vào nhau rồi rẽ vào ống chung đang tra bảng 5-3 (Co 0,88), số thật có thể cao hơn, cần nguyên văn hệ số chạc đối đầu; lõi thang bấm điểm chỉ trừ lòng, không trừ bề dày tường; máy không tự trừ cột;
  hành lang có lỗ nhỏ bị coi là vòng khép kín (đòi 20 m một miệng); mục KẾT LUẬN của thuyết minh không nhắc số tạm tính (bảng CỘT ÁP có nhắc).
- Việc khác thấy, chưa sửa: `LuoiKetQua` cắt tên cột hai dòng; `GiaoDien.DoiMau` không đổi màu hàng nhóm của `LuoiThamSo`; phụ lục số liệu của thuyết minh lộ cột mã (TL_, AQ_, HK_).

## ▶ CHẠY TIẾP TÍNH TOÁN (người dùng gõ "chạy tiếp tính toán" ⇒ làm theo mục này)

**ĐANG Ở ĐÂU (24/12 16:05, máy ADMIN): đợt sửa thủy lực sau đợt D đã vào `main` (`c393fb8`, thêm K22, K23 ở `83efd73`, K21 ở `7cd354e`) và vào gói plugin ở cây này. CHỜ NGƯỜI DÙNG thử trên AutoCAD thật.** Mục "Đang ở đâu (23/12 tối)" bên dưới là trạng thái trước đó.
- Đợt này lấy `tinh-toan-pccc` (`a8416f6`, máy HP), nối phần dở (`VungQ`, K20, K21, `HTinhMax`, `CauLenh`), sửa 49 rồi 43 phát hiện. Người dùng xác nhận 24/12: máy HP không còn mã nào chưa đẩy, nên chỉ máy ADMIN làm tiếp.
- Phát hiện, bằng chứng, cách sửa: `review_dot_e/` (`review_dot_e.json` 49 điểm, `soat_cuoi.json` 43 điểm, `soat_sua_43.json` 12 điểm của lượt soát phần sửa: 8 đã sửa, 4 ghi nợ).
- Test tổng 24/12 14:49 ở `08843cb` (mã y như `c393fb8`): build đạt; `chay_thu` 682 đạt, 4 LOI nhận vùng có sẵn (trong đó `thu_tinh_toan` 4238 ca, `thu_cad_tinh` 127 ca, `thu_trang` đều đạt); `thu_mcp` TAT CA DAT; `npm test` 68 đạt;
  `pytest` 50 đạt, 5 hỏng (4 vì máy ADMIN không có `openpyxl`, 1 là bộ soát liên kết: 4 đường dẫn chết ở skill khác). Hai bộ `thu_cad_tinh`, `thu_mcp` chạy lại sau khi sửa thư mục thử và phần đầu `TU_VUNG.md`; phần còn lại của `chay_thu` chạy ở `4480d2d`.
- 25/12 16:15 ở `37dc652`, máy HP: `thu_trang` 269 đạt, 1 LOI "HK bang cot ap cuon toi cot cuoi: con thay ten dong" (`04_KIEM_THU_TINH/trang/ThuTrangHk.cs` dòng 158); chạy riêng khi máy rảnh vẫn LOI.
  Lần đạt gần nhất ghi trong sổ là 24/12 trên máy ADMIN. CHƯA tìm nguyên nhân, chưa sửa.
- Người dùng chốt 24/12: bơm, bể đã chọn nhỏ hơn số tính thì KHÔNG ĐẠT (K22, K23); còn vùng chưa thử vì hết giới hạn thì chỉ CẢNH BÁO, có vùng tính lỗi mới KHÔNG ĐẠT (K21). Sau khi đổi: `chay_thu` 682 đạt, đúng 4 LOI có sẵn; `thu_mcp` TAT CA DAT.
- Gói plugin dựng lại từ `7cd354e`: `thu_goi.ps1` GOI DAT (127 ca trên chính DLL của gói), đủ 54 lệnh, không còn lệnh `PCCC_TT20*`. Chưa chạy `thu_gui`, chưa thử bản vẽ thật.
- 10 file `07_CAD` sửa dở từ 14/12 (tích hợp `20_Tinh_PCCC`, `GhimPalette`) đã trả về HEAD theo lời chốt 21/12; bản lưu `07_CAD/20_Tinh_PCCC/00_QUAN_LY_DU_AN/tich_hop_20_chua_commit_1412.patch` (chưa track), `git apply` dựng lại được y nguyên.
- Dựng gói trên máy ADMIN: `build.bat` hỏng vì đường dẫn cây chính có dấu cách, nên dựng ở worktree rồi thay sản phẩm vào cây chính. `git worktree add --detach C:\TKPCCC_THU\Temp\wt_test main`, rồi ba script ở `C:\TKPCCC_THU\log_tl` (không commit):
  `test_tong_admin.ps1 -W … -Main … -Chi build`, `nap_admin.sh <gốc cây chính>`, `thu_goi_admin.ps1 -Goc <gốc cây chính>`. Worktree và nhánh của đợt này đã gỡ hết: việc mới thì mở worktree mới từ `main`.

**VIỆC KẾ của đợt này**
1. Người dùng thử, báo lỗi ⇒ sửa trước (mục VIỆC KẾ số 1 bên dưới).
2. **SƠ ĐỒ CHỮA CHÁY THEO BẢN MẪU: XONG, đã vào `main` (`469650b`) và gói plugin tối 24/12. CHỜ NGƯỜI DÙNG thử trên AutoCAD thật.** (Người dùng giao 24/12 19:00: vẽ giống bản mẫu, ký hiệu là block giống bản mẫu; xưởng đi ống theo kèo hoặc giật cấp;
   ống mang cao độ ẩn để dựng 3D; block + layer mẫu có nút thay; plugin tự làm tối đa, AI chỉ gọi lệnh.)
   - Người dùng gọi: `PCCC_TT_SDNL` (một bước: quét ống, đặt mái, tính, vẽ cả sơ đồ không gian lẫn sơ đồ bơm), `PCCC_TT_MAI` (đường nóc, kèo / giật cấp), `PCCC_MAUSODO` (nút "Mẫu block, layer": thay ký hiệu, layer). AI gọi: một thao tác `so_do_chua_chay`.
     Quy ước vẽ: `07_CAD/01_TRI_THUC_VE/ve/so-do-chua-chay.md`; khoá spec: `TU_VUNG.md`; mã: bảng ở `../README.md`.
   - Chạy thật trên bản sao mặt bằng của hồ sơ mẫu, in bằng máy in của AutoCAD: theo kèo 1.065 đầu phun, 30 tủ, 3.541,1 m ống, Q 65 l/s, H 80 m, bể 232 m³; giật cấp 3.691 m ống, Q 66 l/s, H 80 m, bể 236 m³.
   - Kiểm: `chay_thu` 747 đạt, 2 lỗi cũ (khung 7, khung 6 SPRINKLER), lõi tính 5.016 ca; `thu_mcp` 15 đạt; `npm test` 68 đạt; `pytest` 50 đạt, 5 hỏng cũ; gói plugin đạt (200 ca).
   - `thu_gui` (AutoCAD có giao diện) đạt lúc 22:36. Chưa bấm thử tay ba nút mới trong cửa sổ Tính toán, chưa thử `PCCC_MAUSODO` khi AutoCAD đang mở file mẫu. Khác bản mẫu: bảng thông số bơm vẽ bằng nét và chữ, không phải đối tượng Table; DN đường xả, mồi nước, cấp bể, họng tiếp nước và dung tích bình tích áp là trị số thường dùng, chưa tính (có ghi chú trên hình).
   - Nợ: tờ họng khác cỡ khung với tờ sprinkler mà hệ họng đi ống riêng song song có thể bị dời nhầm (quét 1.620 mặt bằng tự sinh sai 14, đều ở nhà rộng 18 m, nhánh tủ 6 m); có câu "dời tờ này" trong cảnh báo.
   - Đường dẫn bản mẫu, số đo bóc được: `12_KET_QUA/SDNL_CHUA_CHAY/BAN_GIAO.md` (không commit; repo công khai nên không ghi tên công trình, tên khách ở đây).

**Nợ biết trước** (không mở lượt soát mới; người dùng gặp trên bản vẽ thật thì sửa)
- Đầu cấp nước vẽ ngắn ≤ 0,5 m trước tê đầu có thể bị coi là đuôi vẽ dư, nguồn nhảy sang ký hiệu máy đoán ở cuối nhánh (có câu báo kèm toạ độ). Đầu phun đã EXPLODE mà ống cắt ở mép vòng tròn thì chưa đếm, không báo.
  Mũi chỉ chạm mép block ống đứng lớn hơn 0,4 m không có vòng tròn: cỡ vào ống chính. Câu "cỡ nhánh lan ngược sang ống chính" có thể gọi nhầm chân trục cấp nước. (S1.5 đến S1.8)
- Ống rẽ dài hơn 2 m giữa nhánh cuối thì mất câu báo lan cỡ. Nhánh vẽ khác polyline với ống chính không ghi cỡ: cỡ nhánh lan ngược, không báo (đọc mã, chưa thử).
- a_n có thể nhỏ hơn thật khi đầu hành lang cuối cùng nối qua khuỷu sang phòng cuối (chỉ có câu "có thể nhỏ hơn thật"). Phòng hai bên hành lang so le: a_n lấy tạm 3 m, PB có thể thấp hơn bản cũ (150 mặt bằng tự sinh: 10 mặt bằng, nặng nhất 0,440 xuống 0,348 MPa), có câu báo.
- Lưới rất lớn không thử hết vùng trong giới hạn (K21 CẢNH BÁO, PB có thể thấp hơn thật, đo tệ nhất 2,3 %). `MoiTu` chọn tủ bất lợi so PB không dung sai (chỉ đổi tên tủ).
- Vẽ sơ đồ, bảng và sơ đồ bơm vẫn chạy khi tham số đã đổi mà chưa Tính: bảng in số của lần Tính trước, chỉ nhắc ở dòng trạng thái.
- Hai ngưỡng máy đặt, chưa người dùng duyệt: nét ngoài cách tim ống ≤ 0,15 m là nét của chính ống đó; nét lạ ngắn hơn 2 m không xét khi báo chữ DN.

Quy trình (đọc trước, đủ dùng làm runbook): skill `07_CAD/.claude/skills/tkpccc-tinh-toan-pccc/SKILL.md`. Bản đồ file: `../README.md`.

**Đang ở đâu (23/12 tối, máy HP): NGƯNG THEO LỜI NGƯỜI DÙNG, chờ người dùng thử plugin** ("chạy xong là chạy xong tính toán thuỷ lực là ngưng rồi đóng plugin cho tôi test trước nha").
- XONG trên `main` và đã đóng vào plugin (`07_CAD\build.bat` ở cây chính, DLL 23/12 19:13): khung chung `05_NEN_TANG_TINH`; phép tính `10_THUY_LUC` (thủy lực, sơ đồ không gian: đợt C 18/12, đợt D 23/12, `REVIEW_THUY_LUC.md` mục 9);
  phép tính `16_AC_QUY_BAO_CHAY` (23/12). KHÔNG tự làm phép tính kế khi người dùng chưa bảo làm tiếp.
- Mã viết trong worktree `07_CAD/.claude/worktrees/tinh-toan-pccc` (nhánh `tinh-toan-pccc`, có trên GitHub); trước khi viết: `git merge main` trong worktree. Sổ sách sửa ở cây chính.
- Lệnh: `PCCC_TINHTOAN`, `PCCC_TT_THUYLUC`, `PCCC_TT_TANG`, `PCCC_TT_GAN`, `PCCC_TT_NGUON`, `PCCC_TT_VUNG`, `PCCC_TT_SODOKG`, `PCCC_TT_GHIK`, `PCCC_TT_ACQUY`, `PCCC_TT_ACQUY_BANG`; trang palette "Tính PCCC". `20_Tinh_PCCC` không vào build.
- Test tổng gần nhất trên mã đã đóng gói (log `%TEMP%\tt_test_tong_dong_goi`): build OK; `chay_thu` 475 DAT, 6 LOI đều ở phần nhận vùng báo cháy (danh sách ngay dưới), trong đó `thu_tinh_toan` 2291 ca, `thu_cad_tinh`, `thu_trang` DAT; `thu_mcp` TAT CA DAT; `npm test` 68 DAT; `pytest` 54 DAT, 1 LOI có sẵn (bộ soát liên kết, tài liệu phiên khác).
- Chưa kiểm: `thu_gui` (AutoCAD của người dùng đang mở); mã phép tính 16 sau khi sửa theo review chưa có người soát độc lập lần hai (thay bằng 86 đột biến, chỉ 2 không bắt được vì không đổi kết quả).
- Máy HP thường chỉ còn 1–1,5 GB RAM trống: `canh_may.ps1` (mặc định 1,2 GB) tắt mọi accoreconsole của `chay_thu`, `thu_mcp` ⇒ đặt biến `TKPCCC_RAM_MIN=0.5` rồi mới chạy.

**VIỆC KẾ**
1. Người dùng báo lỗi khi thử ⇒ sửa trước: tái hiện thành ca `thu_cad_tinh` / `thu_trang`, sửa ở worktree, test tổng, merge, build lại.
2. Người dùng bảo làm tiếp ⇒ PHÉP TÍNH 18 (âm thanh báo cháy, có bản đồ màu + PNG). Đã tra sẵn, chưa viết mã:
   - Căn cứ: còi TCVN 7568-14:2025 5.11.2.1 (`01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md` dòng 517–549); loa QCVN 10:2025 H.4 (`01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn10-2025-den-loa.md` dòng 24–31); khảo sát `khao_sat/C4_dien_bao_chay.md` mục 3, `khao_sat/B_api_quet_vung.md`.
   - Mô hình: L = Lref − 20·log10(r/rref), cộng năng lượng các nguồn, lưới 0,5 m. Mức âm của thiết bị, suy giảm qua tường / cửa, ồn nền: người dùng nhập (CHƯA CÓ NGUYÊN VĂN).
3. Sau đó theo thứ tự `KE_HOACH.md`: 09 thoát nạn, 08 giao thông chữa cháy, rồi 11, 12, 07, 06, 13, 14, 15, 17. Mỗi lần MỘT phép tính: tri thức nguyên văn → mã + ca thử → review một lần → test tổng → merge → ghi sổ → push.

**Lỗi CÓ SẴN được chấp nhận** (không do 19_; lỗi khác danh sách này ⇒ sửa tới khi đạt):
- `chay_thu` đúng 4 LOI nhận vùng báo cháy (24/12, từ `f21231a`; trước đó 6): `hoc_bao_chay khung 7`, `hoc_bao_chay khung 6 SPRINKLER`, `nha pho goc (INSUNITS 1)`, `nha pho: P.101 8,3`. Phiên báo cháy đổi mã thì đối chứng bằng `chay_thu` ở `main` HEAD.
- `kiem_lien_ket`: 4 lỗi, 42 cảnh báo, đều ở skill / tài liệu phiên khác. `thu_gui`: bước gọi MCP thỉnh thoảng trả rỗng, chạy lại một lần.

**Cần nhớ khi trả lời người dùng**
- ½ Q mỗi nửa vòng (người dùng chốt 18/12 #14) lệch giải mạng cả hai phía; hệ LƯỚI cao hơn 4–60 lần, vòng dài DN65–DN80 tới 5 lần ⇒ nên chọn "Giải mạng mọi trường hợp". Plugin cảnh báo ở K19. Số đo: `../01_TRI_THUC_TINH/10_THUY_LUC.md` mục 8.
- Ống chung của mạch họng riêng và sprinkler (hút, ống góp) phải đánh dấu "cả Q" / "hút" ở thẻ Về bơm.

**Còn treo, chờ người dùng**
1. Thử tay trang "Tính PCCC" trên AutoCAD thật (`KE_HOACH_THUY_LUC.md` 7.6), gồm hai bản vẽ cùng mở, sơ đồ không gian, thẻ Đầu phun (K), trang 16 Ắc quy. ĐANG CHỜ (23/12).
2. Thao tác "Xác nhận DN" (`REVIEW_THUY_LUC.md` mục 3 (1)) có làm không.
3. File của người dùng `08_BANG_TINH/thuy_luc/mẫu 2 hàng ko cùng đặc tính.xlsx` (chưa track) còn A_1 = 0,001108 ở I207, S263 (đúng là 0,01108): không tự sửa.
4. Năm điểm cuối `KE_HOACH.md` (lõi thủy lực (a), áp suất dư trên cửa, văn bản thiếu, catalogue thiết bị, mẫu thuyết minh): làm trước bằng mặc định + tuỳ chọn.
5. Cột áp quạt hút khói: hết treo 24/12 (co, hợp lưu lấy từ tuyến; tính theo khí tiêu chuẩn như mẫu), xem `KE_HOACH_HUT_KHOI.md`.

**Phép tính 16: chỗ biết mà để lại** (nhỏ, không sai số): chép bảng `PCCC_TT_ACQUY_BANG` sang chỗ khác rồi vẽ lại cùng tên tủ thì bản chép cũng bị thay; tên tủ quá 249 ký tự; bấm Esc ở dòng mới còn lại một dòng trống;
chuyển bản vẽ khi cửa sổ đang mở thì dòng tóm tắt đổi ở lần bấm kế.

## 23/12 (máy ADMIN) — CỘT ÁP QUẠT HÚT KHÓI: bảng tính Excel XONG, plugin chờ người dùng giao
`13_HUT_KHOI_BU_KHI/01_COT_AP_QUAT/`: `BANG_TINH_COT_AP_QUAT.xlsx` (hình thức theo mẫu người dùng, đã sửa lỗi của mẫu) + `README.md` (chỗ đã sửa, ô nhập, công thức từng cột).
Việc kế khi người dùng giao plugin: hỏi 2 điều còn chờ ở cuối `README.md` đó, rồi viết mã ở `13_HUT_KHOI_BU_KHI/cad`, `ui` (build chỉ gom hai cấp thư mục, `01_COT_AP_QUAT/cad` sẽ không được gom).
Đã áp bảng cho một tầng hầm thật (file ở `12_KET_QUA/`, không commit); hệ số phụ kiện đã tra ghi ở `README.md`. Người dùng chốt giữ lưu lượng bản vẽ 2 000 m³/h; còn chờ ống xả, catalogue miệng và van.

## Tri thức nguyên văn còn thiếu cho các phép tính sau (từ Bước 1K, 01/12)
- `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md` (223 dòng, CHƯA commit, chưa soát): còn 10 điểm phải đối chiếu PDF gốc (5.1.1, 5.1.2, 5.1.3, 5.1.5 + Bảng 1, 5.1.6, 5.2.1, 5.2.5, 5.2.7, 5.2.9, ngày công bố) ⇒ phép tính 17.
- `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` (170 dòng, CHƯA commit): H.1 đủ, H.2, H.3 dở; chưa có mục 7, G.7, EN 12101-6, ASHRAE ⇒ phép tính 13–15.
- QCVN 06: Phụ lục C, E chưa có trong repo (⇒ phép tính 06, 07); Phụ lục D chỉ có bản tóm (`02_DIEU_KHOAN/06_CHONG_KHOI/MOD_chong_khoi_PL_D.md`), chưa có nguyên văn (⇒ 13, 14); Phụ lục G đủ
  (`02_DIEU_KHOAN/05_THOAT_NAN/PHU_LUC_G_QCVN06.md`, ⇒ 09). 3.1.10, 3.4.8, 3.4.10: soát lại khi làm 07, 14.
- Nguồn PDF: thư viện `D:\$.4. QC - TCVN` ở máy HP; kho FP (`knowledge_search`, `laws_search` CSDL `pccc`). Máy ADMIN không có thư viện PDF, AutoCAD ở `F:\Autodesk\AutoCAD 2021` (`ACAD_DIR`).
- Script `workflow/buoc2_phep_tinh.js` (Bước 2, soạn 01/12) viết trước khi có khung thật: soát lại trước khi dùng, chạy từng phép tính một (chạy 12 chuỗi cùng lúc sẽ chạm 429).

Luật nhịp (22/12, `CLAUDE.md` gốc QUY TẮC SỐ 1): xong mỗi việc ⇒ ghi TIEN_DO + LICH_SU, commit, push rồi làm luôn việc kế trong cùng phiên; ngữ cảnh 80 % mới sang phiên mới.
