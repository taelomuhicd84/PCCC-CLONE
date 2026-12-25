# Phép tính 19, đợt viết mã 1 (25/12): báo cáo của năm agent

Chép nguyên phần trả về, để agent đợt 2 và lượt soát đọc. Đường dẫn file tính trong worktree `tinh-19`.

## TRI THỨC
**File:** `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md`, `07_CAD/19_TINH_TOAN_PCCC/01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md`, `07_CAD/19_TINH_TOAN_PCCC/02_LUAT_TINH/LUAT.md`, `07_CAD/00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md`

**Thử:** `thu_tinh_toan.ps1 -PhepTinh 05` qua Cong.exe: 195 ca, TẤT CẢ ĐẠT. Bộ này thử MdHtml và FileTriThuc, không đọc file 19. Không chạy 16.
QCVN 12: chép từ lượt trước, đã soát khớp `l12zk1.txt`; chỉ thêm 94 dòng ở cuối (183–276), dòng cũ không đổi.
File tri thức 19 có đủ mọi mã của `CotLo.Ds` và 26 mã DN_*.
Đáp số 8.10 mục 1, 3, 4, 5, 5b tính lại bằng Python độc lập, khớp hết; K5, K6 đọc lại từ ảnh bảng ABB.

**Lệch hợp đồng, API:** 1. Ca 5 và 5b chỉ ra K 0,7098 khi gõ DN_SO_MACH = 8. Để trống, bảng một lộ có K = 0,91, máy chọn 35 mm², không phải 50.
2. Ca 5 gõ sẵn 25 mm²: sụt áp đạt nhưng KT_CAP KHÔNG ĐẠT (74,5 < 100 A).
3. Cách C trùng cột "Air" chỉ với lộ 3 pha. Lộ 1 pha tra 2 ruột: 6 mm² ra 58, bảng mẫu 52. Tri thức mục 10 có bảng so.
4. IkMin thay S bằng n·S lạc quan từ 3 cáp: ABB tr. 73 dùng kpar 2; 2,7; 3; 3,2 cho 2–5 cáp. Agent LÕI nên cân nhắc.
5. Nguồn: Bảng 15 ở tr. 48, không phải 50. Hệ số 1,05 cho 380 V dẫn IS 13234 tr. 57; Cahier tr. 24 ghi 1 cho 230–400 V.
6. QCVN chép thêm 2.6.5.1, 2.6.5.2, 2.6.5.4 a, b vì kế hoạch dẫn mà file chưa có.
Mã căn cứ trong tri thức: [C1]–[C20].

**Chưa làm:** - LUAT.md mục 19 ghi tên hàm `TinhDien.*`, `BangDien`, `PhienDien.KT_*` theo hợp đồng; lúc viết các file đó chưa có, phải đối chiếu khi agent LÕI xong. Khoá JSON lấy từ `dien_ha_ap.json` đang có.
- Mục 2 (nút, lệnh, màu ô) viết theo 8.8, 8.9; chưa thấy giao diện thật.
- Chưa mở nút ? để xem file 19 hiện ra HTML.
- TCVN 9207:2012 5.3 CHƯA CÓ NGUYÊN VĂN trong repo, chỉ dùng để cảnh báo. TCVN 9206:2012 (4.3, 4.5, 5.10) trích từ bản chữ trên mạng, chưa chép vào repo.
- Máy không nhận ra trục đứng (QCVN 2.1.5.1 đòi 6 mm²), chỉ giữ 4 mm² cho lộ cấp tủ: đã ghi ở mục Giới hạn, chưa có phép kiểm.
- Bó trên 20 mạch: hợp đồng không nói cách lấy K5, tri thức cũng chưa ghi.

## LÕI
**File:** `07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/BangDien.cs`, `07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/TinhDien.cs`, `07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/PhienDien.cs`, `07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/KieuDien.cs`, `07_CAD/19_TINH_TOAN_PCCC/03_DU_LIEU_TINH/dien_ha_ap.json`, `07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/Thu19_Dien.cs`

**Thử:** Lệnh: thu_tinh_toan.ps1 -PhepTinh 19 -Chi <file thuần> -Thu Thu19_Dien, qua Cong.exe. Lần cuối: TẤT CẢ ĐẠT, 229 ca, 0 hỏng, biên dịch cùng XuatDien.cs thật. Đủ đáp số 8.10 (1 đến 8, 5b).
Thử đỏ: phá 13 chỗ cùng lúc trên bản chép tạm, 42 ca đỏ. Một chỗ phá không ca nào bắt: bỏ mức N tối thiểu 16 mm² (với dãy cỡ chuẩn, cỡ N máy chọn không đổi).
Bảng dòng cho phép: dò bằng kịch bản với chữ ABB, hai hàng chữ bị tách (E 2,5 mm² và F 25 mm², 3 ruột) lấy theo ảnh trang; cột E và D XLPE trùng bảng cáp IEC 60502-1 của hãng.

**Lệch hợp đồng, API:** 1. P tủ để trống = Σ Ptt/η (hợp đồng: Σ Ptt), KT_TONG_P cũng vậy.
2. IkMin: đoạn của chính lộ dùng kpar = 4(n−1)/n theo ABB; đoạn phía trên vẫn n·S. File tri thức bước 1, bước 9 cần sửa theo.
3. Hệ số 1,05 là điện áp không tải máy biến áp (Cahier 158 tr. 12); bảng c của Cahier ghi 1 cho 230–400 V.
4. Tên cáp ghi PVC / XLPE quyết định cách điện của lộ.
5. Loi thêm: cáp nhôm; 3 pha mà Pole < 3 hoặc 2C. Thieu thêm: cỡ dây, bó cáp, nhiệt độ ngoài bảng.
6. Phía trên đã quá giới hạn sụt áp: chọn dây theo dòng. Loa, tủ "sự cố" không coi là đèn.
7. Gốc chưa nối nguồn: Ik = NaN, cảnh báo.
API: KqLo.R, X đã chia số cáp; Icp của một cáp; thêm LoDien.KhoaQuet; DatChieuDai trả bool; XuatDien.Buoc chỉ gọi khi Thieu rỗng.

**Chưa làm:** Chưa chạy trong AutoCAD, chưa biên dịch vào DLL plugin, chưa chạy chung với Thu19_Xuat, Thu19_DocSoDo.
Giới hạn:
- Lộ 3 pha cấp tải 1 pha tính như chia đều ba pha (có ghi chú); tải lệch pha thì dòng và sụt áp thật lớn hơn.
- cosφ tủ để trống lấy DN_COS, không gộp từ các lộ con: con có cosφ dưới 0,8 thì phải gõ.
- Chưa kiểm năng lượng cho qua k²S² (QCVN 12 2.6.5.4 b), chỉ cảnh báo ngưỡng cắt tức thời.
- MCCB, ACB lấy ngưỡng từ 10·In, chưa theo catalogue.
- Bó cáp (BO) trên 20 mạch: ngoài bảng, báo thiếu, bắt gõ DN_SO_MACH.
- Đổi tên lộ thêm tay trùng lộ quét được thì báo trùng tên, người dùng tự xoá.

## XUẤT
**File:** `07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/XuatDien.cs`, `07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/Thu19_Xuat.cs`

**Thử:** Lệnh, chạy qua Cong.exe: `thu_tinh_toan.ps1 -PhepTinh 19 -Chi SoVn,SoTinh,TimDuLieu,HangSo,KieuDien,BangDien,TinhDien,XuatDien -Thu Thu19_Xuat`. Kết quả TAT CA DAT, 135 ca, 0 hỏng.
Ca thử bấm lại từng biểu thức thay số rồi so với kết quả đã in, và đo chữ Arial thật để khoá bề rộng cột.
Phá 7 chỗ trên bản chép tạm: 6 chỗ ra đỏ (7 lỗi); chỗ in Ptt 2 số lẻ thay vì 3 thì không ca nào bắt.
Chạy nháp nối với PhienDien thật trên bản chép (3 bảng lộ: cáp song song, bơm khởi động, cáp chôn, 1 pha dưới tủ 3 pha): 260 ca đạt, số bấm lại khớp PhienDien. Bản nháp này đã xoá, không nằm trong bộ thử.

**Lệch hợp đồng, API:** API: `XuatDien.Bang(KqDien)`, `XuatDien.Buoc(SoTinh, KqDien)`. Cả hai cần `So.DsThamSo` có các ô DN_*, thiếu thì ném lỗi nêu tên ô.
Cho agent LỆNH:
- `BangDn.Ten` không nằm trong `O`, phải tự vẽ dòng tên. Chữ xuống dòng bằng \n.
- `Rong` đã gồm hai lề 0,5 cao chữ. Tổng 242,5 cao chữ: A1 chữ 2,5 mm khoảng 606 mm; A3 phải dùng chữ khoảng 1,6 mm.
- Ghi chú dưới bảng nói ô máy chọn "khác màu": phải tô ô `DeXuat`.
Thêm ngoài hợp đồng:
- Ô "Đến" mang mức chung của lộ, vì hai cột kết luận không thể hiện lỗi N, tiết diện, PE nhỏ hơn quy định. Ô Icu đỏ khi thiếu khả năng cắt, ô PE vàng khi bằng 0.
- Số làm tròn che mất kết luận thì in thêm số lẻ (5,003 thay vì 5,00).
- Bảng thuyết minh 2 có cột "Kết luận chung của lộ".

**Chưa làm:** - Chưa vẽ bảng thật trong AutoCAD, chưa mở HTML thuyết minh để xem.
- Bước tính không có dòng riêng cho cỡ trung tính và PE; hai mục này chỉ nằm ở phép kiểm của PhienDien.
- Bước tính chỉ ghi cho lộ có sụt áp cộng dồn lớn nhất. Bơm có dòng khởi động mà không phải lộ đó thì phần khởi động chỉ hiện ở bảng 2, không có thay số.
- Bảng mẫu có lộ EM chưa nối tới nguồn nhưng cộng dồn lớn nhất (3,86 %), nên bước tính chỉ có một lộ, ghi rõ "CHƯA kể đoạn từ nguồn".
- TEN dài quá 22 chữ tự xuống dòng, hàng sẽ cao lên: agent LỆNH cần để Table tự giãn hàng.

## ĐỌC
**File:** `07_CAD/19_TINH_TOAN_PCCC/19_SUT_AP_DONG_CAT/cad/DocSoDoDien.cs`, `07_CAD/19_TINH_TOAN_PCCC/05_NEN_TANG_TINH/cad/SoVn.cs`, `07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/Thu19_DocSoDo.cs`, `07_CAD/19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/ca/19_so_do_mau.txt`

**Thử:** Trong C:/TKPCCC_THU/Temp/wt_19, qua Cong.exe: thu_tinh_toan.ps1 -PhepTinh 19 -Chi SoVn,SoTinh,TimDuLieu,KieuDien,DocSoDoDien -Thu Thu19_DocSoDo ⇒ TẤT CẢ ĐẠT, 94 ca. Lần chạy đầu 93 đạt, 1 hỏng (chữ thiết bị sát dây kế bên), đã sửa. Phá mã 5 kiểu trên bản chép: kiểu nào cũng có ca đỏ (1, 4, 14, 3, 2 lỗi). Bộ đọc chạy trên cả model EL.dxf (chữ, nét bóc bằng ezdxf): đủ 10 lộ đúng đáp án mục 8.7, SBa 2500, TĐ-BCH chỉ lưu ý.

**Lệch hợp đồng, API:** API: DocSoDoDien.Doc(chu, net); ChuVn.VeUnicode(chu, tenFont) nhận tên font hoặc tên file, font .Vn...H trả CHỮ HOA (0,093 KW).
Khác hoặc thêm so với hợp đồng:
- Ô N được điền: cáp 2C, 4C ghi N = S; 3C không ghi N ⇒ "0". Thiết bị 1–2 cực với cáp 3 lõi ⇒ 2C + PE, có lưu ý.
- VT chỉ ghi CUOI, đầu dây để trống. PHA, LOAI để trống cho LÕI đoán.
- Lộ không có mã: DEN = TEN = tên.
- Thanh cái không tên mà dây vào có thiết bị: đặt tạm "TỦ ĐIỆN 1", có lưu ý.
- "1.125 kW" đọc là 1,125, có lưu ý.
- Lộ dự phòng bị bỏ, có lưu ý.
Agent LỆNH: phải đưa cả nét trong block; Goc tính bằng độ, X, Y là TÂM khung chữ.

**Chưa làm:** - Chưa thử trên d2.dxf, d3.dxf (tới lúc xong chưa có file): bộ đọc mới gặp MỘT sơ đồ thật, các bố cục khác là sơ đồ tự dựng. Nên chạy hai file đó ở bước soát.
- Chưa thử với chữ, nét do LenhDien đọc trong AutoCAD.
- Chưa đọc: công suất trong bảng dưới sơ đồ chỉ ghi số (không có "kW"), công suất theo HP, sơ đồ xoay góc lẻ (không phải bội số 90°).
- Chữ Unicode gõ trong font .Vn mà cả dòng chỉ có ký tự trùng mã TCVN3 (ví dụ "THÔNG") sẽ bị đổi sai, không phân biệt được.
- Không có nét dây thì ghép theo cột chữ, không ra lộ vào tủ, có lưu ý.
- Nhiều máy biến áp khác công suất: lấy số lớn nhất, có lưu ý.

## ĐỐI CHỨNG
**File:** `C:/TKPCCC_THU/el19/doi_chung/tinh_lai.py`, `C:/TKPCCC_THU/el19/doi_chung/ca.json`

**Thử:** `python -I C:/TKPCCC_THU/el19/doi_chung/tinh_lai.py`: đạt hết tự kiểm (bảng số so với chữ của tài liệu gốc, chín dòng mẫu, đáp số tính 8.10, bất biến từng ca).
Sinh 366 ca, 1361 lộ. 318 ca không nhãn so thẳng với C# được. Có 13 ca sai cây hoặc sai ô, 16 ca thiếu số.
Kiểm chéo bằng hai script tạm viết cách khác, đều đạt: tính bằng số phức (16 447 phép so) và vét cạn phần máy chọn (1355 lộ).
Giữa chừng tôi sửa hai lỗi của mình: hệ số cáp song song không có tác dụng, và số ra chỉ có 9 số lẻ. Chỉ dùng `ca.json` ghi lúc 15:01 trở đi.

**Lệch hợp đồng, API:** Cố ý khác chữ hai chỗ (đặt `ETA_LEN_TU`, `KPAR_ABB` = False thì ra đúng chữ):
1. P tủ trống = Σ Ptt/η; cộng Ptt trần làm thiếu dòng lộ tổng.
2. IkMin đoạn chót có n ≥ 3 cáp dùng 4(n−1)/n theo ABB tr. 73; n·S lạc quan 12–80 %.

Mơ hồ, đã chọn: PHA trống dưới tủ 3 pha là 1 pha; gốc lạ tính Ik như nằm tại nguồn.

Sai kỹ thuật:
- Mặc định B2 + THANG: phải dùng BO, 8 mạch 0,52 chứ không 0,78.
- RCD không cắt chạm pha–trung tính.
- N < S cần tải cân pha và có bảo vệ N.
- Icn của MCB chỉ tới 25 kA.
- MCCB nhỏ (ABB T1, 16–40 A) cắt từ cố định 500 A.

Đúng: ΔU theo Idm, các công thức ngắn mạch còn lại, Icp, K5, K6, điều khoản QCVN 12.

Đủ danh sách trong `ca.json`: `cach_doc`, `cach_hieu` (22 nhãn), `soat_hop_dong` (17 điểm).

**Chưa làm:** - Chưa so với C#: đề cấm đọc các file .cs khác, và tôi không viết bộ so `ca.json` với C#.
- Hai script kiểm chéo dùng cùng cách hiểu hợp đồng của tôi, nên chỉ bắt được lỗi tính, không bắt được lỗi hiểu sai.
- Hợp đồng không nói cosφ của phần dòng khởi động thêm trên lộ phía trên. Tôi dùng DN_COS_KD, ghi ở `cach_doc`, không gắn nhãn. C# hiểu khác thì DuKd của mọi lộ có lộ cấp sẽ lệch hàng loạt.
- KT_KHOI_DONG KHÔNG ĐẠT chỉ có 2 lộ trong các ca không nhãn.
- `ca.json` không kiểm LOI đề xuất, câu chữ ghi chú, thứ tự lộ.
- Khi nạp vào `SoVn.DocO` phải đổi dấu chấm thành dấu phẩy, chỉ ở ô số.
