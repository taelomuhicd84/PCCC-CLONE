# Tiến độ dự án con 19_TINH_TOAN_PCCC

Phiên mới: đọc file này trước, rồi `KE_HOACH.md` (thiết kế đã chốt + các bước), `../README.md` (cây thư mục), `LICH_SU.md`. Luật riêng: `../CLAUDE.md`.
(Rút gọn 23/12; bản đủ có diễn biến từng ngày 01/12–22/12: `git show da979cc:07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/TIEN_DO.md`.)

## ▶ Lưới tham số dùng chung: dọn nợ T1, T3, T4 và `TrangAcQuy.cs:34` (29/12, ĐANG LÀM, nhánh `claude/optimistic-lewin-4ee79f`)
Phiên đọc mã chạm 80 % ngữ cảnh nên chuyển phiên trước khi sửa; chưa đổi dòng mã nào. Đã đọc ở `e23f50b`: chặn lăn chuột (T1) đã vào `main` 26/12 (`LuoiThamSo.ChanLan(g)`, `b0c83c5`, `cf71f43`), chỉ còn hai bản chép ở trang 15 và 19.
**VIỆC KẾ** (chỗ nào có ca thử thì viết ca trước, thấy đỏ trên mã cũ, rồi mới sửa; đường dẫn tính từ `19_TINH_TOAN_PCCC/`):
1. `19_SUT_AP_DONG_CAT/ui/TrangDien.cs`: hai dòng `EditingControlShowing += ChanLan` (88, 89) thay bằng một dòng `LuoiThamSo.ChanLan(g);` (lưới trong `luoi` đã tự chặn), bỏ hai hàm `ChanLan`, `NuotLan`. Bản chép này nuốt con lăn mà không cuộn bảng: ca `KtLan` với bảng lộ dài (`dai` = true) đỏ trên mã cũ.
2. `15_THONG_GIO_TU_NHIEN/ui/TrangThongGio.cs`: dòng 178 thay bằng `LuoiThamSo.ChanLan(g);`, bỏ hàm `LanChuot` (quanh dòng 323). Cách chạy y hệt bản chung, ca 4b của `ThuTrangTg.cs` giữ xanh.
3. T3, sửa ở gốc: `07_CAD/05_NEN_TANG/ui/GiaoDien.cs`, `DoiMau`, vòng duyệt hàng thêm `if (d.HasDefaultCellStyle) DoiKieu(d.DefaultCellStyle, nen, chu);`. Được lợi thêm: hàng nhóm của `TheKhoiLuong.cs:180`. Ca đỏ: `ThuTrangHk.cs`, `SoiHai`, bỏ `hk.MoLai()` sau `DatChuDe` (đang né đúng lỗi này) và câu chú thích của nó.
4. T4: `LuoiThamSo.VeDong`, chú giải của ô Tên mở đầu bằng tên đầy đủ (`ts.Ten + "\n" + tip`). Ca: mọi hàng tham số của một trang có chú giải mở đầu bằng tên.
5. `16_AC_QUY_BAO_CHAY/ui/TrangAcQuy.cs:34`: `delegate { if (!IsDisposed) MoLai(); }`. Ca theo mẫu "dong cua so khi … con cho" ở `ThuTrangDn.cs` mục 10.
6. `thu_trang.ps1`, rồi test tổng một lần trên worktree ở ổ C, vào `main`, `build.bat`, `thu_goi`, bỏ mục này và hai chỗ ghi nợ T3, T4, `TrangAcQuy.cs:34` ở mục phép tính 19, ghi `LICH_SU.md`, đẩy GitHub.

## ▶ Phép tính 15: thông gió (thoát khói) tự nhiên (26/12 10:22, XONG, đã vào `main` `f2354a9`, ĐÃ DỰNG GÓI). CHỜ NGƯỜI DÙNG THỬ
Mở: `PCCC_TINHTOAN` → "15 · Thông gió tự nhiên", hoặc `PCCC_TT_THONGGIO` (bấm trong phòng). Công thức, chỗ Excel sai, số đối chứng: `KE_HOACH_THONG_GIO.md`. File nào làm gì: `README.md`. Đồ nghề, ảnh, log: `C:\TKPCCC_THU\tg15` máy ADMIN; thử AutoCAD thật: `gui15.ps1` ở đó.
- **Tờ NFPA 204 đã đối chiếu từng mục với NFPA 204-2021 bản tiếng Việt** người dùng giao: `C:\Users\ADMIN\Downloads\NFPA 204 (Tiếng Việt).pdf` (không commit), chữ kèm số trang ở `C:\TKPCCC_THU\tg15\nfpa\nf_gon.txt`. Trị số, mục, trang PDF: `03_DU_LIEU_TINH/thong_gio.json` khoá `nf_*`; lý do từng chỗ sửa: tri thức 15, mục 10.
  - Công thức gốc đúng: 9 ca Bảng D.8 của tiêu chuẩn khớp dưới 1 %. Đã sửa: d đo tới tâm cửa thoát; thêm kiểm T ≤ 600 °C, Q ≤ 12.000·zs^2,5, một cửa ≤ 2d² (trước đây lặng lẽ cắt bớt diện tích); r đo từ điểm tường xa nhất, kể cả góc nhà; số mục của mp khi ngọn lửa chạm lớp khói.
  - **Số mẫu của Excel nay KHÔNG ĐẠT**: một cửa 3 × 42 = 126 m² > 2d² = 109,5 m². Đọc đúng chữ mục 5.4.1.1 "không được vượt quá"; giữ số mẫu, không tự đổi. Ví dụ đạt: 4 cửa 3 × 21 m.
  - Plugin chưa kiểm, thuyết minh in lời nhắc: rèm chặn khói, khu vực giữa các rèm, lối đi chống lan, vận tốc không khí tại cột khói, đường dẫn khí vào, lúc phát hiện cháy và mở cửa. Chưa xét: gió, nhà có sprinkler (dùng cách "Bằng áp suất" hoặc chương 11).
- **Ô "Cạnh dài đám cháy dãy kệ (Ws)" (26/12 sáng, người dùng: "Thêm ô")**, ngay dưới Af, để trống được. Gõ vào thì khói nhân `kdh = (4·Ws/zs)^(2/3)` khi zs < 4·Ws (mục 9.2.3.4, 9.2.3.5, trang PDF 30) và tờ tính thêm một dòng kdh dưới dòng 8. Trống thì mọi số như cũ. Ws < √Af là ô sai.
  - Số mẫu mà gõ Ws = 15 m: khói 84,6 → 623 kg/s, cửa bù khí mẫu 30 m² không đủ.
  - Tiêu chuẩn không cho tỉ lệ dài / rộng để biết khi nào là "dài, hẹp", nên người thiết kế tự xét, máy chỉ nhắc ở đầu thuyết minh và nút ?. Mốc duy nhất tìm được: ví dụ D.6 (trang PDF 122), cụm hai giá 9,75 × 4,8 m, tiêu chuẩn không nhân. Gõ Ws cho đám cháy gọn thì cửa ra lớn hơn cần, nhưng nhiệt độ khói ra thấp hơn thật.
  - Kiểm trên `872b0e4` (`f2354a9` chỉ thêm bộ cài plugin của phiên khác): `chay_thu` 867 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER); lõi 10030 ca; `thu_mcp` 17 DAT; npm 68 đạt; `pytest` 5 hỏng cũ. Gói cuối (`08ef1dc`, có cả bản sửa lăn chuột): GOI DAT, 416 ca. AutoCAD thật trên bản chép, plugin tự nạp: gõ Ws = 15 ra kdh 7,37, khói 622,99 kg/s, bảng vẽ và thuyết minh khớp; chạy lại: `C:\TKPCCC_THU\tg15\gui15c.ps1 … -Ws 15`.
- Mốc trước, `8795d29`: `chay_thu` 843 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER); lõi 9998 ca; `thu_mcp` 17 DAT; npm 68 đạt; `pytest` 5 hỏng cũ; `kiem_lien_ket.py` 7 lỗi cũ trong worktree (4 lỗi vì `goc/` không commit). Gói: `thu_goi` GOI DAT, 416 ca; đã chép vào chỗ AutoCAD tự nạp 26/12 02:19.
- AutoCAD 2021 thật trên bản chép, plugin tự nạp như máy người dùng: bấm trong phòng, tờ NFPA 204, vẽ bảng và hình, nút ?, nút Thuyết minh đều chạy, không hộp thoại lỗi. Chạy lại: `C:\TKPCCC_THU\tg15\gui15b.ps1 -W <worktree đã build> -Muc 15 -Diem "1011882,1669947"` qua `Cong.exe han=420 ram=3`. CHƯA chạy `thu_gui.ps1` (script tự dừng khi thấy plugin tự nạp).
- Nếu có phiên bản NFPA 204 tiếng Anh: so lại Bảng 9.2.4.2, bản tiếng Việt để trống hai ô Cd.
- Nhánh trộn `main` sau này (14, 17, 18, 19) chạm cùng chỗ với 15 ở `Lenh.cs` (`DS_LENH`), `PhanHe.cs`, `PackageContents.xml`, `HUONG_DAN_SU_DUNG.md`, `LUAT.md`, `CuaSoTinhToan.cs`, `trang/KhungGia.cs`, `ThuCadTinh.cs`, `thu_*.ps1`: giữ dòng của cả hai bên.
- Ghi nợ, chưa sửa, đều ở phần dùng chung:
  - `TT_VeBang` (`05_NEN_TANG_TINH/cad/KhungCad.cs`): ô mở đầu bằng "=" bị AutoCAD hiểu là công thức, in `####` (lệnh của 15 tự bỏ dấu "="). Bảng đỏ theo màu hiện hành: đã sửa, đã vào `main`.
  - `TT_HkTenPhong` (13) không đọc tên phòng nằm trong block của nền kiến trúc: phòng ra tên "Vùng 1", trang có nhắc đặt lại.
  - `TT_TgHoiVung` (15) chép vòng hỏi phòng của `TT_HutKhoi` (13): sửa cách nhận phòng thì sửa cả hai.
  - `07_CAD/cai_dat.bat /lai` (build.bat gọi): đúng lúc có phiên đang chạy `thu_gui.ps1` thì thư mục plugin mang tên tạm, lệnh không chép gì mà vẫn in "Xong". Chép xong phải so `TKPCCC.Cad.dll` hai bên.

## ▶ Phép tính 19: sụt áp, thiết bị đóng cắt điện (25/12 22:00, XONG, ĐÃ VÀO `main` `cadbc4cc`, ĐÃ DỰNG GÓI)
Người dùng giao 25/12: đọc bản vẽ "5. EL" của hồ sơ mẫu, thêm tính sụt áp và thiết bị đóng cắt vào plugin. Nguồn sự thật: `KE_HOACH_SUT_AP_DONG_CAT.md` (mục 8.14 thắng các mục trước). Báo cáo soát: `review_19/dot_1.md` đến `dot_5.md`. Cách dùng: nút ? của trang 19, `HUONG_DAN_SU_DUNG.md` 4.8.
- Lệnh: `PCCC_TT_DIEN` (quét sơ đồ một sợi), `PCCC_TT_DIEN_L` (đo chiều dài lộ), `PCCC_TT_DIEN_BANG` (vẽ bảng 41 cột theo mẫu EL-01).
- Kiểm trên `be4ea8b3` (sau đó chỉ thêm sổ): `chay_thu` 843 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER); `thu_mcp` 17 DAT; `thu_gui` 32 DAT; lõi 1360 ca; C# khớp bản Python độc lập 529 959 phép so; ba bản vẽ thật ra 10, 0, 79 lộ. Ở cây chính: npm 68 đạt, `pytest` 5 hỏng cũ, `kiem_lien_ket.py` 3 lỗi cũ.
- AutoCAD 2021 thật trên bản chép bản vẽ mẫu: quét, đo 30 m, Esc giữa chừng, Tính, Vẽ bảng, nút ? đều chạy (kịch bản `C:\TKPCCC_THU\el19\gui\gui19.ps1`, chạy bằng `gui\chay.sh 19`).
- Không làm: phần 1 của tờ EL-01 (công suất máy biến áp), ATS, máy phát, thanh cái, I²t của nhà chế tạo, xuất Excel. Bản thử `07_CAD/20_Tinh_PCCC` (lệnh `PCCC_TT20_DIENPCCC`) của phiên khác còn đó, chưa commit.
- Máy: file khoá cũ `.git/packed-refs.lock` (0 byte, 24/12) làm git báo lỗi "pack-refs", commit và push vẫn chạy.
**NỢ (hiếm hoặc không sai nhà thật):** hai tủ trùng tên mà bớt một tủ thì L của lộ con có thể sang nhầm (R4); đổi chéo tên hai tủ bằng tay (P7); cáp ghi "2x4xCu/XLPE/PVC 1x240" (R5), "MCB C4, 6kA" (R6) đọc sai, có hoặc thiên an toàn; vài ô in làm tròn trùng ngưỡng (R7, R8); tên lộ do máy đổi bị ghi như sửa tay (R9); sơ đồ ngẫu nhiên 3/1500 gắn nhầm thiết bị không báo (C8); nhóm `dn` chưa có ca block lật gương, layout, bản vẽ mét (A9), chưa có ca lệnh đo khi số cộng thêm ngoài 0–500 m (A7).
**Việc của phép tính khác, chỉ ghi lại:** lưới tham số dùng chung `LuoiThamSo.cs`: hàng tên nhóm giữ nền cũ khi đổi kiểu màu (T3), tên tham số bị cắt (T4); `TrangAcQuy.cs:34` gọi lại sau khi đóng cửa sổ.

## ▶▶ Ba phép tính 14 tăng áp – bù khí, 17 độ rọi đèn sự cố, 18 âm thanh (26/12 15:10, XONG, ĐÃ VÀO `main` `13511a9`, ĐÃ DỰNG GÓI). CHỜ NGƯỜI DÙNG THỬ
Thiết kế, căn cứ: `KE_HOACH_3_PHEP_TINH.md` (mục 8: chỗ plugin tự quyết, chờ người dùng chốt; mục 9: nợ). Cách dùng: nút ? của từng trang, `HUONG_DAN_SU_DUNG.md` 4.8. File nào làm gì: `README.md`.
- Lệnh: `PCCC_TT_TANGAP`, `PCCC_TT_DOROI`, `PCCC_TT_AMTHANH` (quét, trang tự mở); thêm `_VE` để vẽ kết quả lên bản vẽ.
- Luật chung của cả ba: lần quét còn phòng, thang, tầng máy chưa đọc được thì ra CẢNH BÁO, không ĐẠT.
- Kiểm trên `a7bb5fa` (sau đó chỉ thêm sổ): `chay_thu` 843 DAT, 2 LOI cũ (khung 7, khung 6 SPRINKLER); lõi 9964 ca; `thu_mcp` 17 DAT; npm 68 đạt; `pytest` 5 hỏng cũ; `kiem_lien_ket.py` 7 lỗi trong worktree, đều ở skill khác. Gói: `thu_goi` GOI DAT, 416 ca. Sáu bản vẽ thật không lỗi.
- AutoCAD 2021 thật trên bản chép, bằng DLL của gói (22:44): quét, đề xuất, vẽ đủ cả ba, không sập, không hộp thoại; ảnh `12_KET_QUA/BA_PHEP_TINH/autocad_that/`. Chạy lại: `C:\TKPCCC_THU\Temp\gui3\gui4.ps1 -W <worktree đã build> -Muc 14|17|18`, qua `Cong.exe han=400 ram=3`. CHƯA chạy `thu_gui.ps1`.
- Đồ thử: bản vẽ `C:\TKPCCC_THU\ba_pt\`, đáp án `12_KET_QUA/BA_PHEP_TINH/BAN_VE_THU.md`; hồ sơ mẫu tăng áp `12_KET_QUA/TANG_AP_MAU/BOC_TACH.md`, `C:\TKPCCC_THU\ta_mau\` (không commit: DWG còn dữ liệu cá nhân ẩn). Chạy nhiều bản vẽ thật một lượt: `bash /c/TKPCCC_THU/Temp/chay5.sh '<den,denks,am,loa,amks,ta>'`.
- Worktree `wt_tong`, `wt_14`, `wt_17`, `wt_18`, `wt_loa`, `wt_3pt` đã vào `main` hết, gỡ được. `wt_tong` có liên kết `node_modules` sang cây chính: gỡ riêng liên kết trước, không xoá đệ quy.
- 26/12 00:55: bảng trên bản vẽ của 18 có dòng "Phải soát" (`e0f210f`): lõi 18 1605 ca, trang, CAD, một bản vẽ thật đạt. Gói: `thu_goi` GOI DAT, 416 ca; đã chép vào chỗ AutoCAD tự nạp 01:04. Mở AutoCAD thật không `NETLOAD`, gõ `PCCC_TT_TANGAP` trên bản chép hồ sơ mẫu: trang mở, số đúng (`gui3\gui5.ps1`).
- Người dùng nạp plugin trên máy ADMIN: AutoCAD tự nạp bản chép ở `%APPDATA%\Autodesk\ApplicationPlugins\TKPCCC.bundle`. KHÔNG `NETLOAD` file trong thư mục Google Drive: DLL ở đó có dấu `Zone.Identifier` `ZoneId=3`, .NET từ chối nạp. Từ 26/12 `build.bat` ở cây chính tự chép bản mới sang (`cai_dat.bat /lai`); người dùng chỉ phải tắt hẳn AutoCAD rồi mở lại.
- `thu_goi_admin.ps1` chạy bộ vẽ chuông, loa trên kho khối thật của repo (lệnh vẽ tự thêm khối loa vào `PCCC_Blocks.dwg`); từ 26/12 script tự cất và trả lại file đó, trừ khi đang mở AutoCAD.
- 26/12: người dùng chốt phép tính 14 **mặc định cách B** (`13511a9`), một chỗ: ô `TA_CACH` trong `ThamSoTa.cs`. Cột Số cửa mở và ô Áp dư khi cửa đóng của thang, giếng chỉ còn tác dụng ở cách A, trang và thuyết minh có nói. Gõ nhiệt độ thì lúc cửa mở máy giải cân bằng lưu lượng từng tầng (`CongThucTa.CanBang`), không đặt áp ở giữa trục nữa. Cả bộ trên bản gộp: `chay_thu` 890 đạt, 2 lỗi cũ (khung 6, khung 7), `thu_mcp` 17 đạt, npm 68 đạt, pytest 95 đạt và 5 lỗi cũ (phải bỏ qua `tkpccc-thiet-ke-co-so/test/test_tinh_so_bo.py`: máy ADMIN không có `openpyxl`). Gói đã dựng, thử đạt, đã chép vào AutoCAD máy ADMIN. `thu_gui.ps1` 32 đạt. AutoCAD thật với plugin tự nạp: trang 14 chọn sẵn cách B, ba hệ của bản vẽ mẫu ra đúng số. Chưa bấm nút Vẽ kết quả trong AutoCAD thật ở bản này (bước vẽ đã thử bằng accoreconsole); chưa thử bù khí trên bản vẽ thật.
**VIỆC KẾ:** (1) Người dùng thử, báo lỗi thì sửa trước. (2) Các dòng còn lại ở mục 8 của kế hoạch: người dùng chốt dòng nào thì đổi mặc định theo dòng đó. (3) Nợ mục 9.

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
  `test_tong_admin.ps1 -W … -Main … -Chi build`, `nap_admin.sh <gốc cây chính>`, `thu_goi_admin.ps1 -Goc <gốc cây chính>`. Từ 26/12 chạy `build.bat` thẳng ở cây chính cũng được: `cai_dat.bat /lai` ở cuối ghi lại `nguon_vat_tu.txt` bằng UTF-8 (hết mất dấu tiếng Việt) và chép luôn bản mới sang chỗ AutoCAD tự nạp. Worktree và nhánh của đợt này đã gỡ hết: việc mới thì mở worktree mới từ `main`.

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
