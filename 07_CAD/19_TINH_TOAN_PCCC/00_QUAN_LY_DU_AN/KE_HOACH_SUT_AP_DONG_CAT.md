# Kế hoạch phép tính 19: sụt áp và thiết bị đóng cắt điện PCCC

Người dùng giao 25/12/2026: đọc bản vẽ điện "5. EL" của hồ sơ mẫu, làm hạng mục tính **sụt áp** và **thiết bị đóng cắt điện**, thêm vào plugin. Dặn thêm: "dùng nhiều agent nhất có thể nhưng không được crash máy, màn hình xanh, tràn ram"; phiên giao việc bật ultracode (chạy Workflow, effort max).
File này là nguồn sự thật của phép tính 19. Repo công khai: không ghi tên công trình, chủ đầu tư, đường dẫn hồ sơ; gọi là "hồ sơ mẫu người dùng gửi".

## 1. Trạng thái 25/12 14:20
- XONG: đọc hai tờ EL-01 (bảng tính), EL-02 (sơ đồ một sợi) từ PDF của hồ sơ mẫu; dựng lại đúng công thức của bảng mẫu (mục 3), cả 9 dòng khớp tới 2 số lẻ.
- CHƯA: đọc DWG, tra căn cứ, thiết kế chi tiết, viết mã. Chưa có worktree, chưa có nhánh.
- Vật liệu ở máy ADMIN: `C:\TKPCCC_THU\el19\` (bản chép DWG `EL.dwg`, ảnh `p48.png` = EL-01, `p49.png` = EL-02, `t1`–`t7.png` = bảng EL-01 phóng to, `tm.txt` = chữ của thuyết minh). Không commit.
- Xuất DXF để đọc bằng `ezdxf`: kịch bản `C:\TKPCCC_THU\el19\x.scr`. Gọi accoreconsole từ Git Bash phải đặt `MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL='*'`, không thì `/i`, `/s` bị đổi thành đường dẫn, máy mở không có kịch bản và giữ khoá CAD chung tới hết hạn.
- Bảng EL-01 trong DWG có thể là đối tượng OLE Excel (PDF ra ảnh 4048 × 1541): bóc được workbook thì lấy luôn công thức gốc để so với mục 3.

## 2. Bảng mẫu EL-01 (khuôn bảng plugin phải vẽ ra)
Tiêu đề "2. TÍNH TOÁN CÁP CHÍNH, SỤT ÁP VÀ THIẾT BỊ BẢO VỆ". Cột theo thứ tự:
No · Từ · Đến · Dây pha (1Φ2W) · Điện áp (V) · Công suất (kW) · Hệ số nhu cầu (%) · Công suất tính toán (kW) · cosφ · sinφ · Dòng định mức Idm (A) · Hệ số an toàn K · Dòng tính toán Itt (A) ·
**Thiết bị đóng cắt MCCB/MCB:** Pole, AF, AT · **Thông số cáp:** Loại, Lõi (Cu, 1x, 1x, 2C), Phase (mm²), Trung tính (= 1/2 phase), PE (mm²), Icp (A) ·
**Kiểm tra dòng định mức:** Phương pháp lắp đặt (Air), K1…K6, K, Icp·K (A), Kết quả, Kiểm tra · **Kiểm tra sụt áp (ΔU ≤ 5 %):** Chiều dài L (m), ΔU (V), ΔU (%), ΔU cộng dồn (%), Kiểm tra.

| Từ → Đến | P (kW) | Idm | Itt | AF/AT | Cáp, PE (mm²) | Icp | Icp·K | Kết quả | L (m) | ΔU (V) | ΔU % | Cộng dồn % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Tủ điện tổng → TĐ-UT | 0,507 | 2,88 | 3,46 | 32/16 | 2C 4, PE 4 | 40 | 28 | 12 | 200 | 5,51 | 2,50 | 2,50 |
| TĐ-UT → TTBC | 0,093 | 0,53 | 0,63 | 32/10 | 2C 2,5, PE 2,5 | 30 | 21 | 11 | 50 | 0,40 | 0,18 | 2,69 |
| TĐ-UT → TTDKXF 1 | 0,062 | 0,35 | 0,42 | 32/10 | 2C 2,5, PE 2,5 | 30 | 21 | 11 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TTDKXF 2 | 0,066 | 0,38 | 0,45 | 32/10 | 2C 2,5, PE 2,5 | 30 | 21 | 11 | 50 | 0,29 | 0,13 | 2,63 |
| TĐ-UT → TTDKXF 3 | 0,063 | 0,36 | 0,43 | 32/10 | 2C 2,5, PE 2,5 | 30 | 21 | 11 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TTDKXF 4 | 0,062 | 0,35 | 0,42 | 32/10 | 2C 2,5, PE 2,5 | 30 | 21 | 11 | 50 | 0,27 | 0,12 | 2,63 |
| TĐ-UT → TGDKV | 0,11 | 0,63 | 0,75 | 32/10 | 2C 2,5, PE 2,5 | 30 | 21 | 11 | 50 | 0,48 | 0,22 | 2,72 |
| TĐ-UT → EX (đèn chỉ dẫn thoát nạn) | 0,051 | 0,29 | 0,35 | 32/10 | 2C 1,5, PE 1,5 | 22 | 16 | 6 | 250 | 1,80 | 0,82 | 3,32 |
| TĐ-KUT → EM (đèn sự cố) | 0,24 | 1,36 | 1,64 | 32/10 | 2C 1,5, PE 1,5 | 22 | 16 | 6 | 250 | 8,49 | 3,86 | 3,86 |

Mọi dòng: 220 V, hệ số nhu cầu 100 %, cosφ 0,8, sinφ 0,6, hệ số an toàn 1,20, 2P, cáp CXV-Fr, K1–K4 = 1,00, K5 = 0,78, K6 = 0,91, K = 0,710.
Chú thích của tờ: K1 nhiệt độ đất (B.52.15), K2 độ chôn sâu, K3 nhiệt trở đất (B.52.16), K4 nhóm mạch trong ống chôn (B.52.19), K5 nhóm mạch trên thang máng (B.52.17), K6 nhiệt độ không khí 40 °C (B.52.14: XLPE 0,91, PVC 0,87), đều ghi theo TCVN 7447-5-52.
Sụt áp tới tải ≤ 5 %, thường chia ≤ 3 % tới tủ, ≤ 2 % tới tải.

## 3. Công thức đã dựng lại (khớp cả 9 dòng, dùng làm ca thử)
- `Ptt = P·kc`; `Idm = Ptt·1000/(U·cosφ)` (1 pha), `/(√3·U·cosφ)` (3 pha); `Itt = 1,2·Idm`.
- `Kết quả = Icp·K − AT`, đạt khi ≥ 0 và `Itt ≤ AT`.
- `ΔU = 2·Idm·L/1000·(r·cosφ + x·sinφ)` với `r = r20·[1 + 0,004·(90 − 20)] = 1,28·r20`, `x = 0,1 Ω/km`; r20: 1,5 mm² 12,1; 2,5 mm² 7,41; 4 mm² 4,61 Ω/km. Sụt áp tính theo Idm, KHÔNG theo Itt. `ΔU% = ΔU/U`; cộng dồn = của lộ + của lộ cấp phía trên.
- Kiểm: dòng 1 ra 5,5086 V; dòng 9 ra 8,4889 V. 0,004, 0,1 và 1,2 là số suy ngược từ bảng, chưa có nguồn tiêu chuẩn.

## 4. Chỗ bảng mẫu thiếu hoặc sai, plugin phải làm đúng
1. Lộ TĐ-KUT → EM cộng dồn từ 0: bỏ mất sụt áp từ nguồn tới TĐ-KUT. Thiếu số liệu phía trên thì plugin phải báo, không im lặng coi là 0.
2. Khả năng cắt 16 kA, 85 kA chỉ ghi trên EL-02, không có phép tính. Phải tính dòng ngắn mạch tại chỗ đặt thiết bị từ máy biến áp (kVA, uk %) và cáp phía trên. Ví dụ 2500 kVA, uk 6 % (giả thiết), 0,4 kV cho khoảng 60 kA ở thanh cái.
3. Lộ rất dài, dây nhỏ (250 m × 1,5 mm²): dòng ngắn mạch nhỏ nhất cuối đường dây chỉ vài chục ampe, có thể thấp hơn ngưỡng cắt từ của MCB. Cần phép kiểm hoặc cảnh báo (sau khi có căn cứ).
4. Bơm chữa cháy: dòng khởi động, hiệu suất η, quá tải không được cắt mạch dịch vụ an toàn (QCVN 12:2014 mục 2.3.8.3, nguyên văn đã có ở `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md`).
5. EL-01 ghi lộ EX có PE 1,5 mm², EL-02 ghi cáp không có dây E: plugin so bảng với sơ đồ và báo lệch.

## 5. Sơ đồ EL-02 (thứ plugin phải đọc được)
- TBA 2500 kVA → (a) cáp 2Cx4 + E-4 → MCB 2P 16A 16kA → thanh cái tủ TD-UT → 7 lộ, mỗi lộ MCB 2P 10A 16kA; (b) ACB 3P 1600A 85kA → tủ không ưu tiên → đèn sự cố 0,24 kW; (c) tủ bơm (phần đã duyệt, chỉ có ký hiệu, không có số).
- Chữ một thiết bị là 4 chữ rời xếp dọc: `MCB` / `2p` / `10a` / `16ka`. Cáp là chữ xoay 90°: `Cu/CXV-FR (2CX2,5MM2)+e-2,5mm2`. Tên lộ gồm mã (`TTBC`) + 1–4 dòng tên + `0,093 kw`, cùng cột X với lộ.
- Font trộn ba bảng mã: Unicode, TCVN3 (.VnArial: `Tñ TRUNG GIAN`), VNI (`CHUÛ ÑAÀU TÖ`); chữ hoa thường lẫn. Tìm hàm đổi mã có sẵn trong `07_CAD/` trước khi viết. Tên tủ trên hai tờ viết khác nhau (`TD-UT` / `TĐ-UT`).
- Sơ đồ KHÔNG có chiều dài L: lấy từ tuyến dây trên mặt bằng (chọn polyline cho từng lộ, đo) hoặc gõ tay.

## 6. Phạm vi
- LÀM: bảng lộ (quét sơ đồ một sợi + sửa tay), dòng tính toán, chọn / kiểm thiết bị đóng cắt (số cực, AF, AT, khả năng cắt), chọn / kiểm cáp theo dòng cho phép, sụt áp từng lộ và cộng dồn, đo L trên mặt bằng, vẽ bảng theo khuôn mục 2, thuyết minh HTML, nút ?.
- KHÔNG LÀM (báo người dùng một dòng): phần 1 của tờ EL-01 "tính toán công suất trạm biến áp", máy phát, ATS.
- `07_CAD/20_Tinh_PCCC/12_DIEN_PCCC` là bản thử của dự án khác, chưa commit, nhiều trị số không có nguồn: chỉ đọc tham khảo, không chép mã, không sửa. Báo người dùng là hai bản cùng tồn tại.

## 7. Căn cứ cần tra (chưa có nguyên văn trong repo, trên máy cũng không có file)
Khảo sát cũ: `khao_sat/C4_dien_bao_chay.md` mục 5 (19.3, 19.4) đã nêu điều khoản: QCVN 12:2014/BXD 2.1.7 (sụt áp 5 %), 2.6.3.1 (`IB ≤ In ≤ Iz`, `I2 ≤ 1,45·Iz`); TCVN 9207:2012 5.3 (vỏ chống cháy), 10.8–10.10 + Bảng 9, 11 (K 1 pha cosφ 0,8: 1,5 mm² 24; 2,5 mm² 14,4; 4 mm² 9,1); TCVN 9206:2012 4.5 (khởi động 15 %).
Cần thêm: TCVN 7447-5-52:2010 bảng B.52.2–B.52.21 (Iz theo cách lắp, hệ số nhiệt, nhóm; Icp 22 / 30 / 40 A của bảng mẫu nghi là cách lắp B2, XLPE 2 ruột mang tải, phải đối chiếu); TCVN 7447-4-43:2010 điều 433, 434; TCVN 7447-5-54 (PE); TCVN 6612 / IEC 60228 (r20); dãy In, Icu theo TCVN 6434-1 (IEC 60898-1), TCVN 6592-2 (IEC 60947-2); công thức sụt áp TCVN 7447-5-52 Phụ lục G.
Nguồn mạng đã thấy: PDF ký số Thông tư 20/2014/TT-BXD (QCVN 12) ở `krongnang.daklak.gov.vn`; trang TCVN 9206, 9207 ở `caselaw.vn`; TCVN 7447-5-52:2010 ở `hethongphapluat.com`; `thuvienphapluat.vn` đòi đăng nhập.
Văn bản tải từ mạng: chỉ ghi trị số, số điều, đường dẫn và trích ngắn, không chép cả đoạn, cả bảng nguyên văn vào repo. Mỗi trị số đối chiếu hai nguồn độc lập; chưa chắc thì ô nhập, nhãn "CHƯA CÓ NGUYÊN VĂN".

## 8. Thiết kế khung (theo khuôn phép tính 16)
- Thư mục `19_SUT_AP_DONG_CAT/{cad,ui}`; lõi thuần (công thức), phiên (`PhienDien`: bảng lộ, tham số `DN_*`, phép kiểm, thuyết minh), quét sơ đồ (phần hiểu chữ + vị trí để THUẦN, nhận danh sách chữ có toạ độ, thử được ngoài AutoCAD), lệnh `PCCC_TT_DIEN` (quét), `PCCC_TT_DIEN_L` (đo chiều dài từ polyline), `PCCC_TT_DIEN_BANG` (vẽ bảng), trang giao diện.
- `03_DU_LIEU_TINH/dien_ha_ap.json`, `01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md` (nút ?), `04_KIEM_THU_TINH/Thu19_*.cs`, `trang/ThuTrangDn.cs`, nhóm ca CAD trong `thu_cad_tinh.ps1`.
- Người dùng muốn plugin tự suy luận tối đa: quét một lần ra đủ bảng lộ; thiếu gì tô cam; số sửa tay sống qua lần quét lại; cáp, AT chưa có thì plugin đề xuất, đã có trên bản vẽ thì kiểm.
- File chung phải ghép: `Lenh.cs` (`DS_LENH`), `PackageContents.xml`, `PhanHe.cs`, `CuaSoTinhToan.cs`, `LUAT.md`, `HUONG_DAN_SU_DUNG.md` mục 4.8, `thu_trang.ps1`, `thu_cad_tinh.ps1`. Nhánh `tinh-tong` (14, 17, 18, phiên khác giữ) cũng sửa các file này: cắt nhánh từ `main`, ghép sau, không sửa nhánh đó.

## 9. VIỆC KẾ
1. Worktree `C:\TKPCCC_THU\Temp\wt_19`, nhánh `tinh-19`, cắt từ `origin/main`.
2. Workflow 1, song song: đọc DXF (chữ, block, layer, OLE); tra căn cứ theo nhóm mục 7; một agent đối chiếu lại từng trị số.
3. Chốt thiết kế chi tiết vào file này (hợp đồng hàm, bảng trường, ca thử có đáp số tay). Ca bắt buộc: 9 dòng mục 2.
4. Workflow 2: lõi + ca thử; quét sơ đồ + lệnh + bảng; trang giao diện; tri thức + JSON. Mỗi agent một nhóm file, luật ở `C:\TKPCCC_THU\Temp\LUAT_AGENT_3PT.md`.
5. Soát chéo (một agent tính lại độc lập, `cad-review`), sửa, chạy trên bản chép DWG mẫu, xem ảnh bảng.
6. Cả bộ thử một lần, merge vào `main`, dựng gói, ghi sổ, báo người dùng.

Máy 16 GB, nhiều phiên cùng chạy: việc nặng luôn qua `C:\TKPCCC_THU\canh\Cong.exe`, accoreconsole xếp hàng có thể lâu nên làm việc khác trong lúc chờ. Hạn mức lúc ghi: 5 giờ 25 % (reset 18:40), tuần 76 % (reset 31/12).
