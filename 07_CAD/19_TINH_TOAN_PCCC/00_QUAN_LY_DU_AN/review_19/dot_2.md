# Phép tính 19, đợt viết mã 2 (25/12): báo cáo của tám agent

Chép nguyên phần trả về, để lượt soát đọc. Đường dẫn file tính trong worktree của từng nhánh.

## LÕI
**File:** `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/PhienDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/BangDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/TinhDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/KieuDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/03_DU_LIEU_TINH/dien_ha_ap.json`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/Thu19_Dien.cs`

**Thử:** `thu_tinh_toan.ps1 -PhepTinh 19 -Chi <file thuần> -Thu Thu19_Dien`, qua Cong.exe, biên dịch cùng XuatDien.cs đang sửa trong worktree.
- Trước khi sửa mã: 99 ca đỏ, 217 đạt.
- Lần cuối: 313 đạt, 3 đỏ. Cả ba do file tri thức 19 chưa cập nhật: thiếu dòng DN_NHIET_DAT; mặc định còn ghi DN_CACH = B2, DN_NHOM = THANG.

So với `ca.json` của agent ĐỐI CHỨNG bằng chương trình tạm (không nằm trong bộ thử): khớp 316/318 ca, bỏ 48 ca (có nhãn hoặc có động cơ dự phòng). Hai ca lệch là lộ thiếu P: C# hiện SOI = 1, chưa tính Ik đầu lộ.
Phép so này gõ sẵn B2, THANG, K1 = 1, cosφ tủ, N, PE, TB, và ép cách điện theo DN_CACH_DIEN. Vì vậy nó không kiểm các mặc định mới của 8.11; phần đó chỉ có ca tính tay.

**Lệch hợp đồng, API:** API cũ giữ nguyên. Thêm `KqLo.DuPhong`, `BangDien.KNhietDat`, `KT_KHUNG`, `KT_XEP`, `KT_DU_SO` (thiếu số liệu ⇒ CẢNH BÁO), ô DN_NHIET_DAT.
Khác hợp đồng:
- Điểm 4: tủ chỉ cấp động cơ dự phòng thì vẫn cộng.
- Điểm 7: gõ MCB mà cần trên 25 kA, Icu đủ ⇒ CẢNH BÁO.
- Điểm 11: không chặn 6 vòng; số mạch chỉ tăng nên chắc chắn dừng.
- KT_XEP cũng cảnh báo khi số cáp nhiều hơn DN_SO_MACH gõ tay.
Lỗi cũ đã sửa:
- Lộ con dưới lộ chưa có dây ra Ik sai (3086 A), nay để trống.
- Lộ 3C cấp tủ có tải 1 pha phía sau không báo thiếu trung tính.
- Quét lại: ô sửa tay nhảy sang lộ khác; đổi tên tủ sinh hai lộ. Nay khớp thêm theo ô Đến.
- AT quá mọi cỡ khung bị bỏ qua phép kiểm.
- "Tủ chiếu sáng" bị coi là đèn.
- Lỗi pha nêu sai tên ô.

**Chưa làm:** Agent TRI THỨC cần sửa file tri thức: DN_NHIET_DAT, DN_K1 trống, DN_CACH = E, DN_NHOM = TU DONG, công thức cosφ, N, PE.
Chưa thử trong AutoCAD, chưa build DLL, chưa chạy lại Thu19_Xuat và Thu19_DocSoDo.
Rủi ro:
- Ngưỡng 600 A lấy theo ABB Vol. 1 tr. 52 (500 A). Tr. 53 có đường cong T1 160 khác, 630 A, tức chắc chắn cắt ở 756 A.
- Tủ nhánh sau tủ đã sụt gần 3 %: DN_DU_TU làm máy chọn dây rất lớn hoặc báo thiếu. Giữ theo hợp đồng; câu báo nay nêu giới hạn.
- Cách lắp F, B1 (cáp một ruột): ô Lõi máy vẫn đề xuất 2C, 3C.
- Số mạch tự đếm gồm cả cáp chôn, thiên an toàn.
- QCVN 2.2.5.3 chưa chép vào repo; JSON ghi số điều, không có số dòng.

## XUẤT
**File:** `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/XuatDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/Thu19_Xuat.cs`

**Thử:** `thu_tinh_toan.ps1 -PhepTinh 19 -Chi SoVn,SoTinh,TimDuLieu,HangSo,KieuDien,BangDien,TinhDien,XuatDien -Thu Thu19_Xuat` qua Cong.exe: TẤT CẢ ĐẠT, 196 ca. Ca bấm lại siết còn lệch tối đa 1 đơn vị ở chữ số cuối.
Phá 7 chỗ cùng lúc trên bản chép: 11 lỗi. Lớp thử dừng giữa chừng ở ca N/PE, nên ba chỗ chưa thấy ca đỏ riêng: động cơ dự phòng, Bảng 2 PE trên 35 mm², câu năng lượng nhiệt.
Nối với PhienDien lúc 15:20 (LÕI đang sửa): 3 bảng lộ, 162 ca đạt; đã xoá, không nằm trong bộ thử.
Thuyết minh HTML (chín dòng mẫu + bơm): đã xem ảnh 1400 px và vài trang PDF A4. Chữ không tràn, bảng vừa khổ, dấu và số kiểu Việt Nam đúng.

**Lệch hợp đồng, API:** API công khai không đổi. Thêm ngoài hợp đồng:
- Tủ để trống cosφ có hai bước Q và cosφ gộp.
- Số thay vào có 6 chữ số có nghĩa (trước là 5); dòng ngắn mạch từ 1000 A in số nguyên.
- Bảng thuyết minh 1 gộp "Trung tính / PE", thêm cột "Cách lắp", vẫn 14 cột.
- Bảng bản vẽ thêm ghi chú giải nghĩa cách xếp; tổng rộng 247,5 cao chữ (trước 242,5).

Agent LÕI cần giữ:
- Mức của bước chọn N, PE lấy từ câu trong `KqLo.KhongDat` / `CanhBao` có chữ "trung tính", "PE". Câu khác không được chứa hai chữ này.
- Câu ở `So.GhiChu` phải có chữ "năng lượng nhiệt" thì bảng bản vẽ mới in.
- Phải gán `KqLo.Nhom` và `KqLo.DuPhong`; bước tính P, cosφ dùng `DuPhong` để bỏ động cơ dự phòng.

**Chưa làm:** - Lúc nối thử, PhienDien chưa gán `Nhom`, `DuPhong`, chưa có câu năng lượng nhiệt, cosφ gộp, mức PE 2,5 mm². Các phần này mới thử bằng KqDien dựng tay: cần chạy chung Thu19_Dien + Thu19_Xuat khi LÕI xong.
- Sau lần xem ảnh cuối có thêm hai cụm chữ ngắn ("n: số cáp song song", "không kể động cơ dự phòng"), chưa chụp lại.
- Chưa vẽ bảng trong AutoCAD, chưa biên dịch vào DLL plugin.
- Bước K5 không ghi số mạch đi chung, vì `KqLo` không có trường đó.
- Bước chọn PE nhắc 2.2.5.3; lúc 15:14 file QCVN 12 trong worktree chưa có nguyên văn điều này, agent TRI THỨC cần chép.
- Ngoài phần của tôi: thuyết minh luôn in mục "2. Sơ đồ (không có sơ đồ)" do ThuyetMinhHtml dùng chung.

## ĐỌC
**File:** `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/DocSoDoDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/Thu19_DocSoDo.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/ca/19_so_do_giong_cap.txt`

**Thử:** Thu19_DocSoDo (qua cổng, -Chi 5 file thuần): 132 ca, TẤT CẢ ĐẠT. Trên mã cũ, bộ ca lúc đó (129 ca) đỏ 22.

| Tờ | Lộ thật | Đúng | Sai | Bỏ |
|---|---|---|---|---|
| 1 EL-02 (DXF và PDF) | 10 | 10 | 0 | 0 |
| 2 d2, sơ đồ khối không trị số | 0 | – | 0 | – |
| 3 d3, 10 tủ | 79 | 79 | 0 | 0 |
| 48 trang PDF còn lại | 0 | – | 0 | – |
| 3 DWG báo cháy, chữa cháy, thoát nạn | 0 | – | 0 | – |
| 12 sơ đồ tự dựng | 53 | 53 | 0 | 0 |
| 5 tờ giả không phải sơ đồ điện | 0 | – | 0 | – |

Tờ 3 lúc đầu ra 81 lộ: 2 lộ giả, 4 lộ cáp 8 mm² đọc thành 1 mm², phần lớn thiếu cáp. Đáp án tờ 3 ghi tay từ ảnh; số thứ tự của tên trùng ghi theo kết quả đọc. PDF phần lớn không có chữ điện (chữ là nét) nên phép thử lộ giả ở đó yếu; vì vậy tôi xuất thêm 3 DWG cùng thư mục ra DXF.

**Lệch hợp đồng, API:** API không đổi. `VeUnicode` không phải sửa: quét chữ các tờ, chỉ còn 1 chữ font `hoatbif.shx` chưa đổi được.
Cách đọc mới, agent LỆNH và TRANG cần biết:
- Phải đưa cả nét CHÉO ngắn: gạch chéo trên đường gióng quyết định cáp thuộc dây nào.
- Có nét trong vùng quét mà không ra lộ thì trả 0 lộ; chỉ ghép theo cột chữ khi không có nét nào.
- Dây chỉ có công suất, hoặc chỉ có cáp, không dính thiết bị hay máy biến áp: không phải lộ.
- "BƠM DỰ PHÒNG" là lộ thật; tên chỉ ghi "DỰ PHÒNG" thì bỏ, có lưu ý.
- Cỡ lạ (8 mm²) giữ đúng số, có lưu ý.
- Hai tủ trùng tên: thêm " 2", lộ con theo đúng tủ.
- Hai nguồn qua hộp ATS: lấy nhánh máy biến áp, `VT` trống.
- "TỪ TỦ DB....." ⇒ ô Từ trống.

**Chưa làm:** - Chưa thử với chữ, nét do lệnh AutoCAD đọc; bề dài chữ từ DXF của tôi là ước lượng.
- Mới có hai sơ đồ thật có trị số; các bố cục khác chỉ thử trên hình tự dựng.
- ATS vẽ không có hộp: không nối được lộ vào tủ, thiết bị nhánh nguồn chỉ nằm trong lưu ý.
- Đường gióng cắt nhiều dây mà không gạch chéo: bỏ cáp, có lưu ý.
- Tên dài, neo mỗi chỗ một kiểu, dây sát nhau: có thể ghép nhầm tên sang dây kế mà không có lưu ý. Đây là rủi ro đọc sai còn lại, người dùng nên soát lại bảng.
- Cả bản vẽ dùng chung một cao chữ trung vị và một hướng: sơ đồ khác tỉ lệ nhiều hoặc vừa dọc vừa ngang thì nên quét từng vùng.
- Chưa đọc tải ghi kVA, sơ đồ xoay góc lẻ.
- Chưa chạy cả bộ thử, chưa biên dịch vào DLL plugin.

## ĐỐI CHỨNG
**File:** `C:/TKPCCC_THU/el19/doi_chung/tinh_lai.py`, `C:/TKPCCC_THU/el19/doi_chung/ca.json`

**Thử:** `python -I tinh_lai.py`: mã thoát 0, chạy hai lần ra ca.json trùng hash. Bảng 5, bảng 10, I3 của T1 160, đáp số 8.10, chín dòng mẫu và các bất biến đều đạt.
ca.json: 545 bộ, 2236 lộ; 358 bộ không nhãn, 139 bộ chỉ có nhãn mềm, 14 bảng lỗi cây, 25 bộ thiếu số. Phủ đủ 36/36 cặp cách lắp × cách xếp, 44 nhiệt độ đất cho cách D, 129 tủ có lộ con khác cosφ, 15 động cơ dự phòng, 84 lộ máy chọn từ 2 cáp, 50 bảng phải đếm lại số mạch, 104 MCCB vì Ik trên 25 kA, KT_XEP 277, KT_KHUNG 10.
Kiểm chéo bằng bản viết khác (số phức, vét cạn cỡ dây): 510 bộ, 71 418 phép so, lệch 0. Script này chỉ nằm trong thư mục nháp.

**Lệch hợp đồng, API:** 19 điểm ở `soat_hop_dong`. Nặng nhất:
1. Mục 11: vòng đếm dao động. Bơm 400 kW, B2: dừng sai lượt thì báo ĐẠT, thực chỉ 636 A < 1000 A. Bản tôi đếm lộ hết cỡ là 6 cáp.
2. Cách D: số mạch không vào K4. Hai bơm 200 kW báo 520 A, bảng 11 chỉ cho 312 A.
3. PE rời trên thang hở phải 4 mm², không phải 2,5.
4. Thiếu phép kiểm KC < 100 cho bơm chữa cháy (TCVN 9206 5.10).
5. MCCB chọn vì Ik vẫn mang AF 32; gõ MCB cần trên 25 kA vẫn ĐẠT.
6. Tủ toàn động cơ dự phòng: P = 0, cosφ 0/0.
7. PVC mâu thuẫn tên cáp XLPE: chưa nói bên nào thắng.
ca.json thêm: `nhan_chi_dung`, `SoMach`, `Vong`; mỗi lộ có `Nhom`, `Cos`, `K1`, `K5`, `K6`, `DuPhong`. `ts` không có DN_CACH, DN_NHOM nghĩa là mặc định.

**Chưa làm:** Chưa so với bản C#: đề bài cấm đọc file .cs khác.
35 bộ chưa kiểm chéo (14 bảng lỗi cây, còn lại mang nhãn mà bản kiểm chéo không theo). Bản kiểm chéo dùng chung bảng số với tinh_lai.py; bảng đó chỉ được so với chữ tài liệu gốc.
Bộ mang nhãn cứng chỉ để tham khảo; nhãn mềm thì bỏ các trường ghi ở `nhan_chi_dung` khi so.
ca.json không kiểm câu chữ: ghi chú, lưu ý, bước tính (mục 10, 13, 14 của 8.11).
Đường cong T1 160 loại 630 A mới đọc từ lớp chữ, chưa xem ảnh. Nếu dùng loại này thì ngưỡng cắt là 756 A, cao hơn 600 A của hợp đồng.

## LỆNH
**File:** `wt_19l/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/LenhDien.cs`, `wt_19l/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/VeBangDien.cs`, `wt_19l/07_CAD/05_NEN_TANG/cad/Lenh.cs`, `wt_19l/07_CAD/05_NEN_TANG/ui/PhanHe.cs`, `wt_19l/07_CAD/TKPCCC.bundle/PackageContents.xml`, `wt_19l/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/thu_cad_tinh.ps1`, `wt_19l/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/ThuCadTinh.cs`, `C:/TKPCCC_THU/el19/anh/bang.png`

**Thử:** `thu_cad_tinh.ps1 -Chi dn` qua cổng acad: TẤT CẢ ĐẠT, 14 ca. Log: C:/TKPCCC_THU/el19/ct/dn.log.
Phá 9 chỗ trên DLL tạm: số đo sai theo ở cả 9 chỗ. Các ca chi tiết không chạy vì lệch số dòng; tôi đọc log để đối chiếu.
EL.dwg: đủ 10/10 lộ như đáp án 8.7, 2500 kVA, vẽ bảng 41 cột × 16 hàng, 0 ô sai.
d2.dwg: 1 lộ (ATS), 8 lưu ý, không lỗi. d3.dwg: 80 lộ, đọc và hiểu khoảng 3 giây, không lỗi.
Hai file này chỉ chạy PCCC_TT_DIEN, chưa đo L, chưa vẽ bảng.
Đã xem ảnh bảng: chữ không tràn, tiêu đề gộp đúng, 623 × 208 mm với chữ 2,5 mm, vừa A1. AutoCAD in ra PDF A1, rồi tôi đổi sang PNG.

**Lệch hợp đồng, API:** 1. DIEN_KQ in thành nhiều dòng, mỗi dòng 3.000 ký tự: một dòng quá khoảng 4.000 ký tự làm accoreconsole nuốt mọi dòng sau. Người đọc phải ghép lại.
2. Ghi chú là hàng cuối của cùng Table, để dời bảng thì ghi chú đi theo.
3. PCCC_TT_DIEN_BANG hỏi thêm cao chữ, như phép tính 16. Phiên quét từ bản vẽ khác thì từ chối vẽ; đo L thì vẫn cho.
4. DN_L_CONG cộng cho mỗi lần đo, kể cả khi chọn "Cong" (đúng tri thức mục DN_L_CONG).
5. Bộ đọc bỏ qua mọi Table, nên quét lại không đọc nhầm bảng đã vẽ.
API cho TRANG: `Lenh.TT_DienCungBanVe(Document)`; ba lệnh; quét và đo xong gọi `TT_MoUi("19")`; `PhienDien.LoDangDo` là tên DEN.

**Chưa làm:** - Chưa thử trong AutoCAD có giao diện: mở trang 19, thẻ palette, đo L khi mở hai file thật. Ca "bản vẽ khác" chỉ giả lập bằng cách đổi tên phiên.
- Chưa chạy chung với mã mới của agent LÕI, XUẤT. Ca dn tự đặt B2, THANG; ghép xong phải chạy lại nhóm dn. Ảnh bảng in với DN_CACH = E, DN_NHOM = THANG đặt tay.
- Chưa chạy các nhóm khác của thu_cad_tinh.ps1 sau khi sửa ThuCadTinh.cs.
- L của tủ không ưu tiên không có ở mục 2: tôi tự lấy 30 m.
- Tủ đó AT 1600 A nên máy chọn 4 cáp 300 mm² dù tải 0,24 kW. Với B2 thì báo không có cỡ dây nào đủ.
- d2: bộ đọc chỉ nhận ra ATS, 6 chữ MCCB không gắn được vào lộ. d3: 155 chỗ thiếu số, 66 lưu ý. Tôi chưa đối chiếu hai kết quả này với bản vẽ.
- Chưa đọc: MLeader, Polyline2d kiểu cũ, chữ trong Table.

## TRANG
**File:** `wt_19t/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/ui/TrangDien.cs`, `wt_19t/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/trang/ThuTrangDn.cs`, `wt_19t/07_CAD/19_TINH_TOAN_PCCC/05_NEN_TANG_TINH/ui/CuaSoTinhToan.cs`, `wt_19t/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/thu_trang.ps1`, `wt_19t/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/trang/ThuTrangTl.cs`, `C:/TKPCCC_THU/el19/anh/trang_*.png`

**Thử:** Chạy qua Cong.exe.
- `thu_trang.ps1` cả năm phần (tl, hk, aq, dn, xem): TẤT CẢ ĐẠT, 346 ca. Sau đó tôi sửa nhỏ `TrangDien.cs` (bỏ một đoạn thừa, đổi câu báo) và chỉ chạy lại phần dn: 76 ca đạt.
- `bien_dich_thu.ps1` (biên dịch với DLL AutoCAD thật): OK.
- Phá 9 chỗ cùng lúc trên bản chép: 17 ca đỏ. Chỗ thứ chín (chốt ô trước khi bấm nút) không ca nào bắt, vì WinForms tự chốt; đã xoá đoạn mã đó.
- Đã mở xem ảnh 1280×800 và 800×500, nền tối và sáng. Từ ảnh đã sửa: tiêu đề cột bị cắt, ô Từ dòng đầu trống khi nạp lại, lộ ghi ĐẠT khi lộ cấp phía trên còn thiếu L.

**Lệch hợp đồng, API:** - Sửa thêm hai dòng `ThuTrangTl.cs` (nơi gọi từng phần thử), đề bài không nêu.
- Tính lại ngay sau mỗi ô sửa. Nút Tính tính lại rồi báo chỗ thiếu.
- Lộ không đạt: đỏ ở ô Đến (đứng yên) và ô Kết luận, không đỏ cả hàng.
- Kết luận có thêm THIẾU SỐ (cam), CẢNH BÁO (vàng), ĐẠT (xanh).
- Ô trống đang gõ để trống thật; trị máy chọn hiện thành chữ mờ.
- Đang mở bản vẽ khác: chỉ ghi chú, không chặn, vì phải đo L trên mặt bằng.
- Trang không gọi hàm nào của `LenhDien.cs`, chỉ gửi ba tên lệnh.

Agent LÕI giữ nguyên hai dạng câu trang đang đọc: `Lộ X, ô <CotLo.Ten>: …` trong `KqDien.Loi`; `thiếu P` trong `KqLo.Thieu`.

**Chưa làm:** - Chưa thử trong AutoCAD thật, chưa ghép với ba lệnh của agent LỆNH; phần gửi lệnh mới thử bằng khung giả.
- Chưa có ca thử nút Thuyết minh lúc đủ số (ghi HTML, mở trình duyệt); mới thử lúc bị chặn.
- Ảnh chụp với kiểu nút Windows bật bằng manifest tạm; `thu_trang.ps1` thường ra nút kiểu cũ.
- Một ô sai làm mất số và chữ máy chọn của mọi lộ tới khi sửa, vì lõi trả `So = null`.
- Đổi tên một tủ ở ô Đến không tự đổi ô Từ của các lộ con.
- Nhảy thẳng từ cột đầu tới cột Kết luận bằng mã thì lưới không tự cuộn; đi từng cột thì cuộn đúng. Chưa thử phím End.
- Sau khi gộp phần đổi mặc định của lõi phải chạy lại phần dn.

## SO SỐ
**File:** `C:/TKPCCC_THU/el19/doi_chung/SoCa.cs`, `C:/TKPCCC_THU/el19/doi_chung/chay_so.ps1`, `C:/TKPCCC_THU/el19/doi_chung/tinh_lai.py`, `C:/TKPCCC_THU/el19/doi_chung/ca.json`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/PhienDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/XuatDien.cs`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/Thu19_Dien.cs`

**Thử:** Lần đầu: 545 ca, 2236 lộ, 159 286 phép so; lệch 463 chỗ ở 82 ca, gom được 17 nguyên nhân.
- C# sai 8: ksec dây trung tính; bỏ DN_DU0 ở tủ chưa nối nguồn; chưa có dây thì mất Ik đầu lộ, Icu; hiện SOI = 1 khi chưa có dây; lộ hết cỡ đếm 1 cáp; lộ con thiếu P mà tủ vẫn ra cosφ, AT; "EM 4 …" không nhận là đèn; cảnh báo cắt nhầm bị nuốt.
- Python sai hoặc theo cách kém an toàn 9: bơm 1 pha dưới tủ 3 pha; N = 0; Ik trên 150 kA; gõ MCB trên 25 kA; cỡ trên 300 mm²; IkMin cỡ lạ; pha lộ cấp; KT_XEP; DuPhong.
Thêm bảng ngẫu nhiên hỏng ô: lộ 2 lỗi Python nữa.
Cuối: 1066 ca, 5507 lộ, 386 654 phép so, lệch 0.
`thu_tinh_toan.ps1 -PhepTinh 19`: TẤT CẢ ĐẠT, 855 ca. Ca mới cho 8 lỗi C# và cho XuatDien đã thấy đỏ trước.

**Lệch hợp đồng, API:** Chỗ hợp đồng mơ hồ, nay cả hai bản theo:
- ksec lấy theo dây pha, áp cho cả vòng (ABB tr. 73).
- DN_DU0 cộng cho cả tủ chưa nối nguồn.
- Lộ hết cỡ dây đếm 6 cáp.
- Lộ con thiếu P: cosφ và AT của tủ để trống. Tôi đã đổi ca thử cũ của người viết lõi (trước lấy tạm DN_COS).
- Động cơ 1 pha dưới lộ cấp 3 pha: phần dòng thêm tính 2·I·L·z trên điện áp pha.
- Ô Pha của lộ cấp trống mà có lộ con 3 pha: hiểu là 3 pha.
- N = 0 ở mạch cần trung tính: KHÔNG ĐẠT, Ik tính như N = S.
- KT_KHOI_DONG có thể ghi cả KHÔNG ĐẠT lẫn CẢNH BÁO cho một lộ.

Đã sửa 4 dòng trong XuatDien.cs (file của agent XUẤT) để bước thay số Σ(L/S + L/N) khớp ksec mới. API công khai không đổi. Trang: ô SOI, cosφ, AT đề xuất có thể trống khi thiếu số.

**Chưa làm:** Khớp chỉ nghĩa là hai bản hiểu giống nhau; chỗ cả hai cùng hiểu sai thì không lộ ra. Tôi sửa cả hai bản nên phần vừa sửa kém độc lập hơn.

Không so: ô LOI, câu chữ, thứ tự lộ, bước tính, các lỗi nhập chỉ C# bắt (cáp nhôm, 3 pha mà 2 cực). Chưa thử trong AutoCAD, chưa build DLL.

Hai bản khớp nhưng tôi thấy còn thiếu, chưa sửa vì ngoài đề bài, cần phiên chính quyết:
1. Cách D nhiều mạch: K4 vẫn 1, không cảnh báo. Hai bơm 200 kW báo 520 A, ABB bảng 11 chỉ cho 312 A (kém an toàn).
2. Bơm chữa cháy gõ KC dưới 100 % không bị cảnh báo (TCVN 9206 5.10).
3. PE đi rời trên thang hở phải 4 mm² (2.2.5.3 b), máy chọn 2,5.
4. MCCB chọn vì Ik vẫn mang AF 32.
5. Cách F vẫn đề xuất lõi 2C, 3C.

## TRI THỨC
**File:** `wt_19/01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md`, `wt_19/07_CAD/19_TINH_TOAN_PCCC/02_LUAT_TINH/LUAT.md`, `wt_19/07_CAD/00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md`

**Thử:** `thu_tinh_toan.ps1 -PhepTinh 19` (cả bộ 19, qua Cong.exe): TẤT CẢ ĐẠT, 853 ca, 0 hỏng. Ba ca DN-MD từng đỏ nay đạt. Sau lần chạy đó tôi sửa thêm hai chỗ nhỏ trong file tri thức (một dòng trống, một câu ở mục 10), chưa chạy lại bộ này.

Script tạm (đã xoá):
- Đủ 27 mã DN_*, 24 mã cột, 17 tên KT_*; khoá JSON trong LUAT.md đều có thật. Phần này đã chạy lại sau hai chỗ sửa.
- 13 đoạn QCVN 12 chép thêm khớp chữ với `l12zk1.txt`.
- Mọi điều khoản mã, JSON, tri thức dẫn đều đã có nguyên văn; riêng 2.6.4 chỉ nằm trong câu trích của 2.6.3.2 a.
- Đáp số 8.10 tính lại bằng Python, khớp. Bấm lại 75 phép tính ở mục 7 và 10: 74 đúng, 1 báo lệch chỉ do đổi đơn vị A sang kA.

**Lệch hợp đồng, API:** - 8.10 điểm 8 ghi N 16, 25 cho dây 25, 50 mm²: đó là mức nhỏ nhất. Máy chọn N = S (8.11 điểm 5). Mục 7.8 ghi cả hai.
- Ví dụ 7.1–7.4 theo mặc định mới (E, THANG, Icp 49/36/26). Số của bảng mẫu nằm ở mục 10.
- Chép thêm 2.6.5.4 c vì mã có dẫn. Phần sau của điểm c, có công thức (5), chưa chép; đã ghi rõ trong file.
- Hệ số 1,05: sửa trang Cahier 158 từ 14 thành 12, đúng số trang in.
- Tên phép kiểm trong tri thức và LUAT.md nay trùng chữ trong mã.
- LUAT.md bỏ khoá `i2_iz` (JSON không có), thêm KT_KHUNG, KT_XEP, KT_DU_SO.
- Căn cứ mới `[C21]`: cáp song song.

Agent LÕI nên sửa `nguon` trong JSON: `pe_roi` → dòng 284, `pe_roi_ho` → dòng 286 của file QCVN 12.

**Chưa làm:** - Chưa mở nút ? để xem file tri thức hiện ra HTML.
- Chưa có mã lệnh và trang. Mục 2 tri thức và ba dòng PCCC_TT_DIEN* ở HUONG_DAN viết theo kế hoạch 8.8, 8.9; phải đối chiếu khi agent LỆNH, TRANG xong.
- TCVN 9207:2012 5.3 vẫn CHƯA CÓ NGUYÊN VĂN. TCVN 9206:2012 (4.3, 4.5, 5.9, 5.10) trích từ bản chữ trên mạng, chưa chép vào repo.
- Lộ 1 pha từ 6 mm² không có cách lắp nào ra y bảng mẫu; B2 gần nhất, bằng hoặc nhỏ hơn. Đã ghi ở mục 10.
- Ngưỡng 600 A của MCCB nhỏ theo ABB Vol. 1 tr. 52. Tr. 53 có đường cong khác, chắc chắn cắt ở 756 A: tri thức có ghi, mã chưa xét.
