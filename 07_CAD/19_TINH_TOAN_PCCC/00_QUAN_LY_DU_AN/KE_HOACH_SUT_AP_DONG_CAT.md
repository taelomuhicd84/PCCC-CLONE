# Kế hoạch phép tính 19: sụt áp và thiết bị đóng cắt điện PCCC

Người dùng giao 25/12/2026: đọc bản vẽ điện "5. EL" của hồ sơ mẫu, làm hạng mục tính **sụt áp** và **thiết bị đóng cắt điện**, thêm vào plugin. Dặn thêm: "dùng nhiều agent nhất có thể nhưng không được crash máy, màn hình xanh, tràn ram"; phiên giao việc bật ultracode (chạy Workflow, effort max).
File này là nguồn sự thật của phép tính 19. Repo công khai: không ghi tên công trình, chủ đầu tư, đường dẫn hồ sơ; gọi là "hồ sơ mẫu người dùng gửi".

## 1. Trạng thái 25/12 14:45
- XONG: đọc hai tờ EL-01 (bảng tính), EL-02 (sơ đồ một sợi); dựng lại đúng công thức của bảng mẫu (mục 3); tra căn cứ (mục 7); thiết kế chi tiết (mục 8); worktree + kiểu dữ liệu chung.
- ĐANG: viết mã theo mục 8.
- Vật liệu ở máy ADMIN: `C:\TKPCCC_THU\el19\` (bản chép DWG `EL.dwg`, ảnh `p48.png` = EL-01, `p49.png` = EL-02, `t1`–`t7.png` = bảng EL-01 phóng to, `tm.txt` = chữ của thuyết minh). Không commit.
- Xuất DXF để đọc bằng `ezdxf`: kịch bản `C:\TKPCCC_THU\el19\x.scr`. Gọi accoreconsole từ Git Bash phải đặt `MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL='*'`, không thì `/i`, `/s` bị đổi thành đường dẫn, máy mở không có kịch bản và giữ khoá CAD chung tới hết hạn.
- Bảng EL-01 trong DWG là workbook Excel nhúng, đã bóc ra `goi2.xlsx` (đọc bằng `python -I doc_sheet.py "TÍNH TOÁN MCCB" 5 29 f 60`; trang "XLPE_Cable" là bảng cáp). Công thức gốc TRÙNG mục 3 và cho biết thêm: R ở 90 °C = 1,28·r20 cho mọi cỡ; X = 0,1 Ω/km tới 16 mm², 0,08 Ω/km từ 25 mm²; có cột số cáp song song n (Icp·n·K, ΔU chia n); Icp cột "Air" của cáp nhiều ruột = cách C, 3 ruột tải (22 30 40 52 71 96 119 147 179 229 278), trùng B2 hai ruột ở 1,5 / 2,5 / 4 mm².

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
- Kiểm: dòng 1 ra 5,5086 V; dòng 9 ra 8,4889 V. Công thức gốc trong workbook xác nhận 1,28 và 0,1; nguồn của từng số ở mục 7.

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

## 7. Căn cứ đã chốt (25/12 14:45)
Chữ các file nguồn đã bóc ở máy ADMIN: `C:\TKPCCC_THU\el19\web\*.txt` (không commit). Trị số nước ngoài ghi vào JSON với `nguon` = tên tài liệu + bảng + trang, `nguyen_van` = đúng dãy số của hàng đã dùng; giao diện gọi là "tham khảo", không gọi là quy chuẩn Việt Nam.

| Dùng cho | Trị số | Nguồn |
|---|---|---|
| Sụt áp | ≤ 5 % điện áp danh định | QCVN 12:2014/BXD 2.1.7 (`l12zk1.txt:583`) |
| Dây pha nhỏ nhất | chiếu sáng 1,5; động lực 2,5; tủ tầng tới tủ phòng 4; trục đứng 6 mm² | QCVN 12 2.1.5.1 (`l12zk1.txt:545-557`) |
| Trung tính | 1 pha: = dây pha; 3 pha ≤ 16 mm²: = dây pha; > 16: ≥ 50 % và ≥ 16 mm² | QCVN 12 2.1.5.2 (`:558-579`) |
| PE | S ≤ 16: S; 16 < S ≤ 35: 16; S > 35: S/2 | QCVN 12 2.2.5.1 e, Bảng 2 (`:796-818`) |
| Quá tải | IB ≤ In ≤ Iz, I2 ≤ 1,45·Iz | QCVN 12 2.6.3.1, đã có nguyên văn trong `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md` |
| Khả năng cắt | ≥ dòng ngắn mạch dự kiến tại chỗ đặt | QCVN 12 2.3.4.2, 2.6.5.4 a (cùng file) |
| Chỗ đặt | đầu đoạn dây bị giảm khả năng tải, tiết diện | QCVN 12 2.6.3.2 a, 2.6.5.2 a (cùng file) |
| Dịch vụ an toàn | quá tải không tự cắt nếu mất điện nguy hiểm hơn; quá dòng một mạch không ảnh hưởng mạch an toàn | QCVN 12 2.3.8.3, 2.3.8.5 (cùng file) |
| RCD | sơ đồ TT, TN-S phải có RCD chống chạm vỏ | QCVN 12 2.4.2.2 (`l12zk1.txt:1007`) |
| Khởi động | ≤ 15 %; 380/220 V; bơm chữa cháy hệ số yêu cầu 1 | TCVN 9206:2012 4.5, 4.3, 5.10 (`e69nwm.txt:285-306, 820`) |
| Cáp chống cháy cho tải PCCC | vỏ chống cháy | TCVN 9207:2012 5.3 (`khao_sat/C4_dien_bao_chay.md` mục 19.1) |
| Dòng cho phép Iz0 (Cu; XLPE, PVC; 2, 3 ruột tải; B1, B2, C, E, F, D) | bảng 8, bảng 15 | ABB Electrical installation handbook, Vol. 2, 4th ed. 2006, tr. 38–40, 50 (dẫn IEC 60364-5-52); đối chiếu bảng cáp IEC 60502-1 của hãng (`2awym0.txt`: cột E, D) và bảng mẫu (22/30/40 = B2 XLPE 2 ruột) |
| Hệ số nhiệt độ không khí, đất | bảng 4, bảng 10 | ABB Vol. 2 (`jpavig.txt:2270`, tr. 44) |
| Hệ số nhóm | bảng 5: BO, TUONG, MANG, THANG | ABB Vol. 2 tr. 34 |
| r20 | IEC 60228 lớp 2: 12,1 · 7,41 · 4,61 · 3,08 · 1,83 · 1,15 · 0,727 · 0,524 · 0,387 · 0,268 · 0,193 · 0,153 · 0,124 · 0,0991 · 0,0754 · 0,0601 | `2awym0.txt` (cáp IEC 60502-1, lớp 2) |
| 0,004 /°C | hệ số nhiệt của đồng, nhôm | Schneider Cahier technique 158 tr. 25 (`w27zda.txt:3714`, dẫn IEC 60909) |
| x | 0,1 Ω/km tới 16 mm², 0,08 từ 25 mm² | bảng cáp của workbook mẫu; Cahier 158 (`w27zda.txt:1508`): 0,08; ABB 0,075–0,118; ô DN_X gõ số thì dùng số gõ |
| uk | ≤ 630 kVA 4 %; ≤ 1250: 5; ≤ 2500: 6; ≤ 6300: 7 | IEC 60076-5 bảng 1, đọc qua IS 2026-5:2011 (`o65ax7.txt:217`) |
| c = 1,05 | hệ số điện áp khi tính ngắn mạch lớn nhất | Cahier 158 (`w27zda.txt:3524-3526`) |
| Ngắn mạch nhỏ nhất | 0,8·U/(1,5·ρ·Σ(…L/S)), ρ = 0,018 Ω·mm²/m | ABB Vol. 2 tr. 73 (`jpavig.txt:7641`) |
| Dải cắt từ | B 3–5, C 5–10, D 10–20 × In | BEAMA guide (EN 60898-1) mục 3.3.1 (`5kxw41.txt:524-531`) |
| Dãy In tới 125 A, dãy Icn | 6…125 A; 1,5…25 kA | BEAMA mục 3.2.1, 3.4.5 (`5kxw41.txt:498, 632`) |
| I2 | 1,45·In (MCB), 1,3·In (MCCB) | Siemens MCB primer (`8pkudg.txt:675-691, 1512`), ABB Vol. 1 (`xihwj1.txt:6214`) |
| Hệ số an toàn 1,2; cỡ khung AF; MCB/MCCB/ACB theo cỡ; cosφ khởi động 0,35; AT nhỏ nhất 10 A | | quy ước (theo hồ sơ mẫu), ô sửa được |

## 8. Thiết kế chi tiết (hợp đồng cho mọi agent)
Không gian tên `TKPCCC.TinhToan.Dien`. Kiểu dữ liệu chung ĐÃ VIẾT: `19_SUT_AP_DONG_CAT/cad/KieuDien.cs` (đọc file đó trước; thiếu trường thì báo trong phần trả về, đừng tự sửa, trừ agent LÕI).

### 8.1 File và người giữ
| Agent | File |
|---|---|
| LÕI | `cad/BangDien.cs` (tra JSON), `cad/TinhDien.cs` (công thức), `cad/PhienDien.cs` (phiên, tham số, `Tinh`, phép kiểm), `KieuDien.cs`, `03_DU_LIEU_TINH/dien_ha_ap.json`, `04_KIEM_THU_TINH/Thu19_Dien.cs` |
| XUẤT | `cad/XuatDien.cs` (bảng EL-01, hai bảng thuyết minh, bước tính), `Thu19_Xuat.cs` |
| ĐỌC | `cad/DocSoDoDien.cs`, thêm `ChuVn.VeUnicode` vào `05_NEN_TANG_TINH/cad/SoVn.cs`, `Thu19_DocSoDo.cs` |
| LỆNH | `cad/LenhDien.cs`, `cad/VeBangDien.cs`, `Lenh.cs` (`DS_LENH`), `PackageContents.xml`, `05_NEN_TANG/ui/PhanHe.cs`, nhóm `dn` trong `thu_cad_tinh.ps1` + `ThuCadTinh.cs` |
| TRANG | `ui/TrangDien.cs`, `CuaSoTinhToan.cs`, `trang/ThuTrangDn.cs`, `thu_trang.ps1` |
| TRI THỨC | `01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md`, `02_LUAT_TINH/LUAT.md`, `HUONG_DAN_SU_DUNG.md` 4.8, chép 2.1.5, 2.1.7, 2.2.5.1 + Bảng 2, 2.4.2.2 của QCVN 12 vào `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-dien-dich-vu-an-toan.md` (văn bản quy phạm pháp luật, chép nguyên văn được) |

### 8.2 Công thức (`TinhDien`, tĩnh, thuần, đơn vị trong tên tham số)
- `Idm(pttKw, u, cos, eta, baPha)` = Ptt·1000/(U·cosφ·η), 3 pha chia thêm √3. `Itt = DN_KAT·Idm`.
- `RNong(r20, theta)` = r20·[1 + 0,004·(θ − 20)]; θ = 90 °C (XLPE), 70 °C (PVC).
- `XCap(s)` = 0,1 tới 16 mm², 0,08 từ 25 mm²; DN_X có gõ thì dùng DN_X. Lộ có n cáp song song (cột SOI): Icp·n·K, r/n, x/n; trong Σ L/S của IkMin thay S bằng n·S.
- `SutAp(i, lM, r, x, cos, baPha)` = (2 hoặc √3)·I·L/1000·(r·cosφ + x·sinφ), V. Phần trăm chia U của lộ (220 hoặc 380).
- `XBienAp(sKva, ukPt, u20)` = uk/100·U20²/(S·1000), Ω, U20 = 1,05·DN_U3. Điện trở máy biến áp bỏ qua.
- `IkMax`: đi từ nguồn, cộng r20·L, x·L của dây pha và của trung tính. Tủ còn 3 pha từ nguồn: U20/(√3·√(ΣRpha² + (Xba + ΣXpha)²)). Tủ đã qua lộ 1 pha: (U20/√3)/√((ΣRpha + ΣRn)² + (Xba + ΣXpha + ΣXn)²).
- `IkMin`: có trung tính: 0,8·DN_U1/(1,5·0,018·Σ(L/S + L/N)); 3 pha không trung tính: 0,8·DN_U3/(1,5·0,018·2·Σ L/S). Σ kể mọi đoạn từ tủ nguồn; S ≥ 120 mm² nhân ksec.
- `NguongTu`: MCB: 5, 10, 20 × AT theo đặc tính B, C, D; MCCB, ACB: 1,2 × 10 × AT.
- Khởi động (chỉ khi gõ IST): ΔU cộng dồn lúc khởi động = của lộ với I = IST·Idm, cosφ = DN_COS_KD, cộng trên từng lộ phía trên: ΔU thường + ΔU của phần dòng thêm (IST − 1)·Idm.
- `K` = tích K1…K6. Cách D: K1–K4 lấy ô nhập, K5 = K6 = 1. Cách khác: K1–K4 = 1, K5 tra (DN_NHOM, số mạch), K6 tra (cách điện, DN_NHIET). Nhiệt độ, số mạch nằm giữa hai cột bảng ⇒ lấy cột bất lợi hơn; trên 9 mạch xếp một lớp ⇒ giữ trị của 9.

### 8.3 Trình tự `PhienDien.Tinh(lo, ts, banVe)`
1. Đọc ô: số bằng `SoVn.DocO`, miền ở `CotLo`; lỗi ghi `KqDien.Loi` dạng `Lộ TTBC, ô L: …`. DEN trống, trùng tên, TU = DEN, vòng kín, lộ 3 pha nhận điện từ lộ 1 pha ⇒ Loi. Có Loi ⇒ `So = null`.
2. Nối cây theo tên đã chuẩn hoá (`BangDien.KhoaTen`: bỏ dấu, chữ hoa, bỏ khoảng trắng và dấu câu: `TD-UT` = `TĐ-UT`). Tủ nguồn = DN_NGUON hoặc TBA, MBA, MSB, TRAM BIEN AP, TU DIEN TONG. Gốc khác tủ nguồn ⇒ `DuPhiaTren = false`.
3. Từ dưới lên: đoán LOAI (DEN: đèn, exit, EX, EM, chiếu sáng, thoát nạn, sự cố; DONG_CO: bơm, quạt, thang máy, motor; TU: có lộ con; còn lại DIEU_KHIEN), PHA (theo ô, CUC, LOI, lộ cấp; trống ⇒ 1), P trống ⇒ tổng Ptt lộ con, Idm, Itt, rồi TB, CUC, AF, AT.
   AT đề xuất = trị nhỏ nhất của dãy (6 10 16 20 25 32 40 50 63 80 100 125 160 200 250 315 400 500 630 800 1000 1250 1600 2000 2500 3200) thoả ≥ Itt, ≥ DN_AT_MIN, > AT lớn nhất của lộ con. AF = cỡ đầu ≥ AT trong 32 63 100 125 160 250 400 630 800 1000 1600 2000 2500 3200. TB: AT ≤ 63 MCB, ≤ 800 MCCB, lớn hơn ACB. CUC: 1 pha 2, 3 pha 3.
4. Từ trên xuống: LOI, CAP, CACH, S, N, PE, Icp, K, ΔU, cộng dồn, Ik.
   S đề xuất = cỡ nhỏ nhất thoả: ≥ nhỏ nhất theo loại (DEN 1,5; DIEU_KHIEN, DONG_CO 2,5; TU 4); Icp·K ≥ AT; ΔU cộng dồn ≤ DN_DU_MAX (lộ TU: ≤ DN_DU_TU) khi đã có L. Ô SOI trống: thử n = 1, hết cỡ của bảng mà chưa thoả thì n = 2 … 6 (DeXuat["SOI"]); vẫn không được ⇒ `Thieu` "không có cỡ dây nào đủ". Số mạch tự đếm (DN_SO_MACH trống) = tổng số cáp của các lộ, SOI trống kể 1. N: 1 pha = S; 3 pha động cơ 0; 3 pha khác theo 2.1.5.2. PE theo Bảng 2, lấy cỡ chuẩn kế trên.
   ICU đề xuất (khi biết máy biến áp) = trị nhỏ nhất của 6 10 16 25 36 50 65 85 100 150 kA ≥ Ik tại chỗ đặt.
5. Thiếu P (không có lộ con) hoặc thiếu L ⇒ `Thieu`, các số phụ thuộc = NaN, phần còn lại vẫn tính để trang hiện. `KqDien.Thieu` khác rỗng ⇒ không cho vẽ bảng, ghi thuyết minh.

### 8.4 Phép kiểm (mỗi loại MỘT `PhepKiem`: giá trị = lộ bất lợi nhất, `GhiChu` = tên mọi lộ không đạt; đồng thời ghi câu ngắn vào `KqLo.KhongDat` / `CanhBao`)
| Tên (hằng trong `PhienDien`) | Điều kiện | Mức | Căn cứ |
|---|---|---|---|
| KT_DONG | Idm ≤ AT không đạt; Idm ≤ AT < Itt cảnh báo | KHÔNG ĐẠT / CẢNH BÁO | QCVN 12 2.6.3.1 |
| KT_CAP | AT ≤ Icp·K (kéo theo I2 ≤ 1,45·Iz vì I2 ≤ 1,45·In) | KHÔNG ĐẠT | QCVN 12 2.6.3.1 |
| KT_SUT_AP | ΔU cộng dồn ≤ DN_DU_MAX | KHÔNG ĐẠT | QCVN 12 2.1.7 |
| KT_PHIA_TREN | có lộ cấp tới tủ đầu | CẢNH BÁO: cộng dồn chưa kể đoạn phía trên | QCVN 12 2.1.7 |
| KT_CAT | Icu ≥ Ik tại chỗ đặt (VT = CUOI: IkCuoi); chưa có DN_SBA ⇒ cảnh báo "chưa kiểm" | KHÔNG ĐẠT | QCVN 12 2.3.4.2, 2.6.5.4 a |
| KT_VI_TRI | VT ≠ CUOI | CẢNH BÁO: đầu đường dây chưa có thiết bị bảo vệ | QCVN 12 2.6.3.2 a, 2.6.5.2 a |
| KT_CUOI_DAY | IkMin ≥ NguongTu | CẢNH BÁO: không cắt tức thời khi chạm chập cuối tuyến; tăng tiết diện, chọn đặc tính B, hoặc thêm RCD | QCVN 12 2.6.5.4 b, 2.4.2.2; công thức ABB |
| KT_CHON_LOC | AT lộ cấp > AT lộ con | CẢNH BÁO | QCVN 12 2.3.8.5 |
| KT_TIET_DIEN | S ≥ nhỏ nhất theo loại | KHÔNG ĐẠT | QCVN 12 2.1.5.1 |
| KT_TRUNG_TINH | theo 2.1.5.2 | KHÔNG ĐẠT | QCVN 12 2.1.5.2 |
| KT_PE | theo Bảng 2; PE = 0 ⇒ cảnh báo "bản vẽ không ghi dây PE" | KHÔNG ĐẠT / CẢNH BÁO | QCVN 12 2.2.5.1 |
| KT_CAP_CHAY | tên cáp có FR, FRT, FIRE, MICA, "chống cháy" | CẢNH BÁO | TCVN 9207 5.3 |
| KT_TONG_P | P lộ tổng ≥ Σ Ptt lộ con | CẢNH BÁO | |
| KT_KHOI_DONG | có IST: ΔU khởi động ≤ DN_DU_KD ⇒ KHÔNG ĐẠT; ngưỡng cắt từ dưới (B 3, C 5, D 10 × AT; MCCB 8 × AT) > IST·Idm ⇒ CẢNH BÁO | | TCVN 9206 4.5 |
Loại DONG_CO: thêm câu lưu ý QCVN 12 2.3.8.3 vào `So.GhiChu`.

### 8.5 Tham số `DN_*` (mã, mặc định, miền)
DN_NGUON "Tủ điện tổng" · DN_U1 220 [100; 300] V · DN_U3 380 [200; 700] V · DN_COS 0,8 [0,1; 1] · DN_KAT 1,2 [1; 3] · DN_DU_MAX 5 [0,5; 15] % · DN_DU_TU 3 [0,5; 15] % · DN_DU0 0 [0; 10] % (sụt áp có sẵn từ máy biến áp tới tủ nguồn) · DN_DU_KD 15 [1; 40] % · DN_COS_KD 0,35 [0,1; 1] · DN_CAP "Cu/XLPE/PVC-FR" · DN_CACH_DIEN XLPE chọn XLPE, PVC · DN_CACH B2 chọn B1 B2 C E F D · DN_X trống = theo tiết diện (0,1 tới 16 mm², 0,08 từ 25 mm²) [0; 1] Ω/km · DN_NHOM THANG chọn THANG MANG TUONG BO RIENG · DN_SO_MACH trống = số lộ trong bảng [1; 100] · DN_NHIET 40 [10; 80] °C · DN_K1…DN_K4 1 [0,1; 2] · DN_AT_MIN 10 [1; 100] A · DN_DT C chọn B C D · DN_SBA trống [10; 10000] kVA (đọc từ sơ đồ) · DN_UK trống = tra bảng [1; 20] % · DN_L_CONG 0 [0; 500] m (cộng thêm mỗi tuyến khi đo: đoạn đứng, đấu nối).
API phiên y `PhienAcQuy`: `DU_LIEU`, `TRI_THUC`, `TEN` = "19 · Sụt áp, đóng cắt điện", `Lo`, `Ts`, `LuuY`, `BanVe`, `DauBanVe`, `ThuMucKq`, `LoDangDo` (tên DEN trang đang chọn để đo), `DamBaoThamSo`, `TaoMacDinh`, `Tim`, `DatQuet(banVe, KqDocSoDo)`, `KhacBanVe`, `Tinh()`, `Tinh(lo, ts, banVe)`, `KqJson`, `GhiThuyetMinh(kq, thuMuc)`, `DatChieuDai(string den, double met, bool cong)` (ghi L, đánh dấu Tay). Quét lại: khớp theo KhoaTen(TU)|KhoaTen(DEN); ô trong `Tay` giữ nguyên; lộ `ThemTay` giữ; lộ cũ có ô Tay mà bản vẽ không còn ⇒ giữ, ghi `LuuY`. DN_SBA chưa sửa tay thì lấy từ sơ đồ.

### 8.6 Bảng trên bản vẽ (`XuatDien.Bang(KqDien) → BangDn`), khuôn EL-01
4 hàng tiêu đề, 41 cột: NO. | Từ | Đến | Dây pha | Điện áp (V) | Công suất (kW) | Hệ số nhu cầu (%) | Công suất tính toán (kW) | cosφ | sinφ | Dòng điện định mức Idm (A) | Hệ số an toàn K | Dòng điện tính toán Itt (A) (mỗi ô gộp 4 hàng) · THIẾT BỊ ĐÓNG CẮT > {Loại, Pole, AF, AT, Icu (kA)} · THÔNG SỐ CÁP > {Loại, Số cáp, Lõi, SIZE (mm²) > {Pha, Trung tính, PE}, Icp (A)} · KIỂM TRA (DÒNG ĐỊNH MỨC) > {Cách lắp, K1, K2, K3, K4, K5, K6, K, Icp·K (A), Icp·K − AT (A), Kết luận} · KIỂM TRA SỤT ÁP (ΔU ≤ 5 %) > {L (m), ΔU (V), ΔU (%), Cộng dồn (%), Kết luận}. Số cột cuối cùng đếm theo mã, ca thử khoá lại.
Số in: P 3 số lẻ, dòng 2, ΔU 2, K 2 (K tổng 3), Icp·K 0. Kết luận "ĐẠT" / "KHÔNG ĐẠT" / "CẢNH BÁO". Ghi chú dưới bảng: ý nghĩa K1–K6, công thức ΔU, các lộ cảnh báo.
Thuyết minh HTML: bảng 1 dòng điện + thiết bị + cáp, bảng 2 sụt áp + ngắn mạch (mỗi bảng ≤ 14 cột); bước tính đủ công thức, thay số, căn cứ cho lộ có cộng dồn lớn nhất và các lộ phía trên nó; các lộ khác xem bảng.

### 8.7 Đọc sơ đồ (`DocSoDoDien.Doc(List<ChuBv>, List<NetBv>) → KqDocSoDo`)
- Chữ đưa vào đã đổi về Unicode (`ChuVn.VeUnicode(chu, tenFont)`: nhận TCVN3 `.Vn*`, `VNI-*`, chữ trộn; đã là Unicode thì giữ nguyên). So khớp trên bản bỏ dấu, chữ hoa.
- Nhận: thiết bị (`MCB|MCCB|ACB|RCBO|…`, một dòng "MCB 2P-10A-16kA" hoặc các dòng rời MCB / 2P / 10A / 16kA xếp dọc), "100AF/75AT", cáp (`(2CX2,5MM2)+e-2,5mm2`, `4x16+E16`, `3(1Cx50)+N25+E25`…), công suất `0,093 kW`, `2500kVA`, `L=50m`.
- Lộ = một cột dọc có công suất ở đuôi: gom chữ theo tâm X gần nhất; dòng đầu dạng mã (`TTBC`, `TTDKXF1`, `EX`) ⇒ DEN, các dòng sau ⇒ TEN; không có mã thì DEN = tên. Trên thanh cái (nét ngang dài) là lộ vào của tủ: thiết bị của nó nằm trong tủ nhận ⇒ VT = CUOI. Tên tủ: chữ `TD-UT`, `TĐ…`, `TỦ ĐIỆN…` cạnh thanh cái. Nguồn: TBA + kVA.
- Không phụ thuộc đơn vị bản vẽ: mọi khoảng cách tính theo cao chữ trung vị. Sơ đồ nằm ngang (lộ chạy theo X): quay 90° rồi đọc y vậy, chọn hướng ra nhiều lộ hơn. Hai tên trùng ⇒ thêm " 2", " 3".
- Không chắc ⇒ ghi `LuuY`, không đoán bừa. Cụm có tên mà không có công suất, thiết bị, cáp ⇒ chỉ ghi `LuuY`.
- Đáp án của EL-02 (`C:\TKPCCC_THU\el19\chu49.json`, y hướng xuống, đổi dấu y): TBA→TD-UT (MCB 2P 16A 16kA, 2C 4, PE 4, CUOI); TD-UT→TTBC 0,093; TTDKXF1 0,062; TTDKXF2 0,066; TTDKXF3 0,063; TTDKXF4 0,062; TGDKV 0,110 (đều MCB 2P 10A 16kA, 2C 2,5, PE 2,5); EX 0,051 (2C 1,5, PE 0); TBA→tủ điện không ưu tiên (ACB 3P 1600A 85kA)→đèn chiếu sáng sự cố 0,24; SBa 2500; TĐ-BCH chỉ lưu ý.

### 8.8 Lệnh, bảng CAD (theo `LenhAcQuy.cs`)
- Chữ thật của bản vẽ mẫu: TEXT kiểu chữ `.VnArialH` (mã TCVN3, hiện chữ hoa), MTEXT đổi font giữa dòng (`T{\\fArial;Ủ} {\\f.VnArialH;…}`): phải đọc từng mảnh chữ (`MText.ExplodeFragments`: chữ, tên font, vị trí), đổi mã từng mảnh theo font của nó rồi mới ghép dòng.
- `PCCC_TT_DIEN`: quét chọn vùng sơ đồ (Enter = cả model), đọc chữ (DBText, MText từng dòng, thuộc tính, trong block lồng tới 5 cấp) + nét ⇒ `DatQuet` ⇒ `TT_In(ed, "DIEN", "lo=9 kva=2500 thieu=… luuy=…")`, mở trang 19.
- `PCCC_TT_DIEN_L`: lộ = `PhienDien.LoDangDo`, trống thì hỏi tên; chọn line, polyline, arc, spline ở BẤT KỲ bản vẽ nào đang mở; mét = tổng dài × `HeSoMet` + DN_L_CONG; lộ đã có L thì hỏi Cộng thêm / Thay. `TT_In "DIEN_L", "lo=TTBC m=50"`.
- `PCCC_TT_DIEN_BANG`: hỏi điểm, vẽ `BangDn` bằng Table gộp ô (`VeBangDien.cs`, màu và lề theo `KhungCad.TT_VeBang`), layer `PCCC_TT_BANG`, xoá bảng cũ cùng dấu. Thiếu số liệu ⇒ từ chối, nói thiếu gì.
### 8.9 Trang (`ui/TrangDien.cs`, theo `TrangAcQuy.cs`)
Lưới lộ dựng từ `CotLo.Ds` + các cột kết quả chỉ đọc (Idm, Itt, Icp·K, ΔU %, cộng dồn, Ik đầu lộ kA, Kết luận). Ô trống hiện trị số máy chọn, chữ xanh nghiêng; ô người gõ chữ đen; thiếu số nền cam; không đạt nền đỏ. Xoá trắng ô = trả về máy chọn. Nút: Quét sơ đồ · Đo chiều dài (lộ đang chọn) · Thêm lộ · Xoá lộ · Tính · Vẽ bảng · Thuyết minh · ?. Dưới: `LuoiThamSo` (DN_*) và `LuoiKetQua`.
### 8.10 Đáp số tay cho ca thử
1. Chín dòng mục 2 gõ đủ ⇒ đúng Idm, Itt, Icp, Icp·K, ΔU V, ΔU %, cộng dồn tới 2 số lẻ. 2. Chín dòng chỉ gõ TU, DEN, P (lộ TĐ-UT để trống), L ⇒ máy tự ra AT 16/10, AF 32, 2P, S 4/2,5/1,5, PE = S, P tổng 0,507, mọi số như trên.
3. DN_SBA 2500 ⇒ uk 6, Ik nguồn 60 291 A, Ik tại TĐ-UT 124,9 A; MCB 16 kA đặt đầu lộ TĐ-UT ⇒ KHÔNG ĐẠT; VT = CUOI ⇒ khả năng cắt ĐẠT + cảnh báo vị trí. 4. IkMin: TĐ-UT 65,19; TTBC 46,56; EX 15,04; EM 19,56 A; ngưỡng C10 = 100 A.
5. Bơm 3 pha 37 kW, cosφ 0,85, η 0,9, L 60 m, một lộ, còn lại để trống ⇒ Idm 73,48; Itt 88,18; AT 100; cách E XLPE 3 ruột, K 0,91: 25 mm² (127·0,91 = 115,57 ≥ 100), ΔU 6,362 V = 1,674 %, IST 6 ⇒ 4,831 %, N 0, PE 16. Gõ DN_SO_MACH 8 ⇒ K 0,7098, 35 mm² (158·0,7098 = 112,15), ΔU 4,676 V = 1,230 %. Gõ DN_CACH B2 (tự ra BO, 1 mạch) ⇒ 35 mm² (128·0,91 = 116,48).
5b. Bơm 160 kW, cosφ 0,85, η 0,93, L 60 m, một lộ ⇒ Itt 369,02 A, AT 400, 1 cáp 185 mm² (456·0,91 = 414,96). Gõ DN_CACH B2, DN_NHOM THANG, DN_SO_MACH 8 ⇒ 3 cáp 70 mm² (194·3·0,7098 = 413,10). Gõ DN_CACH B2, DN_SO_MACH 8 (BO 0,52) ⇒ 4 cáp 95 mm² (233·4·0,4732 = 441,02).
6. K5: 8 mạch THANG 0,78, MANG 0,72, TUONG 0,71, BO 0,52; K6 ở 40 °C: XLPE 0,91, PVC 0,87. 7. Vòng kín, trùng tên, thiếu lộ cấp, thiếu L. 8. N, PE: 16 → 16/16; 25 → 16/16; 50 → 25/25.

### 8.11 Chỉnh sau lượt đối chứng (25/12 15:15): khác các mục trên thì theo mục này
1. **Cách lắp và cách xếp phải đi với nhau** (ABB Vol. 2 bảng 5 tr. 34). DN_CACH mặc định **E** (cáp nhiều ruột trên thang, máng: đúng cách lắp mà bảng mẫu ghi). DN_NHOM mặc định **TU DONG** = theo cách lắp của từng lộ: E, F ⇒ THANG; C ⇒ TUONG; B1, B2 ⇒ BO; D dùng K1–K4. Người dùng gõ cặp lệch (THANG, MANG với B1, B2, C; TUONG với B1, B2, E, F) ⇒ vẫn tính theo ô gõ, thêm phép kiểm `KT_XEP` CẢNH BÁO. BO, RIENG đi với mọi cách.
   Ca vàng của bảng mẫu (Icp 40/30/22, K 0,7098) gõ DN_CACH = B2, DN_NHOM = THANG, có cảnh báo KT_XEP. Với mặc định mới, bảng mẫu ra Icp 49/36/26, K vẫn 0,7098, kết luận chín dòng không đổi.
2. Thêm DN_NHIET_DAT "Nhiệt độ đất" 25 [10; 80] °C; DN_K1 mặc định TRỐNG = tra bảng 10 theo DN_NHIET_DAT và cách điện (25 °C XLPE 0,96, đúng số bảng mẫu).
3. cosφ của lộ TU để trống = gộp từ lộ con: ΣPi / √((ΣPi)² + (Σ Pi·tanφi)²), Pi = Ptt/η. Không có lộ con thì DN_COS. Đáp số: lộ con 37 kW (0,85; η 0,9) và 5 kW (0,95) ⇒ P 46,11 kW, cosφ 0,8620.
4. P tủ trống = Σ Ptt/η lộ con, không cộng động cơ dự phòng (LOAI = DONG_CO, DEN hoặc TEN chứa "DU PHONG"): TCVN 9206:2012 5.9 (`e69nwm.txt:814-819`). KT_TONG_P so với cùng tổng. Có lộ bị bỏ thì ghi lưu ý nêu tên.
5. N máy chọn cho lộ 3 pha không phải động cơ = S. Người dùng gõ N nhỏ hơn S mà vẫn đủ 50 % và 16 mm² ⇒ KT_TRUNG_TINH CẢNH BÁO, nêu ba điều kiện của 2.1.5.2 c.
6. PE máy chọn = max(Bảng 2; 2,5 mm²). Người dùng gõ PE đủ Bảng 2 nhưng dưới 2,5 ⇒ KT_PE CẢNH BÁO "chỉ được khi dây PE nằm chung vỏ cáp, chung ống với dây pha" (2.2.5.3).
7. TB trống mà Ik tại chỗ đặt > 25 kA ⇒ chọn MCCB (dãy Icn của MCB dừng ở 25 kA). Người dùng gõ MCB mà cần hơn 25 kA ⇒ thêm vào ghi chú KT_CAT.
8. `NguongTu` của MCCB = max(12·AT; 600 A): cỡ nhỏ có từ cố định 500 A ± 20 % (ABB Vol. 1, T1 160 TMD; đọc `xihwj1.txt` xác nhận rồi ghi nguồn). ACB 12·AT.
9. Phép kiểm mới `KT_KHUNG`: AT ≤ AF, KHÔNG ĐẠT.
10. KT_CUOI_DAY: câu khuyên = "tăng tiết diện hoặc chọn đặc tính B"; ngắn mạch pha – trung tính thì RCD không thấy, nên câu về RCD nói riêng: "chạm vỏ: phải có RCD (2.4.2.2)".
11. Số mạch tự đếm gồm cả cáp song song máy chọn: tính lại tới khi số cáp không đổi (tối đa 6 vòng).
12. IkMin: đoạn của chính lộ dùng kpar = 4(n − 1)/n (ABB Vol. 2 tr. 73), đoạn phía trên chia n·S.
13. Câu lưu ý thêm: SOI ≥ 3 ⇒ 2.6.5.3 b; SOI ≥ 4 ⇒ xét thanh dẫn (2.1.4.5); KT_CAT nêu ngoại lệ của 2.6.5.4 a; KT_TIET_DIEN: lộ TU dưới 6 mm² đạt khi không đi trục đứng; `So.GhiChu` một dòng "chưa kiểm năng lượng nhiệt cho qua (2.6.5.4 b, c), cần số I²t của nhà chế tạo".
14. Bước tính trong thuyết minh: (a) lộ cộng dồn lớn nhất trong các lộ nối được tới nguồn, kèm các lộ phía trên; (b) lộ chưa nối tới nguồn nếu cộng dồn lớn hơn (a); (c) động cơ có sụt áp khởi động lớn nhất nếu chưa nằm trong (a), (b). Mỗi lộ thêm dòng chọn N và PE.
15. `KqLo` thêm `Nhom` (cách xếp đã dùng cho lộ: THANG, MANG, TUONG, BO, RIENG) để bảng, bước tính, trang in ra.

### 8.12 Còn phải làm sau lượt so số (25/12 15:45, đã quyết; đã viết mã ở đợt 3)
1. Cách lắp D: DN_K4 mặc định TRỐNG = tra ABB Vol. 2 bảng 11 (cáp chôn đặt sát nhau) theo số mạch; gõ thì dùng số gõ. Lý do: hai bơm 200 kW đang ra 520 A, bảng 11 chỉ cho 312 A.
2. Phép kiểm mới KT_NHU_CAU: động cơ tên có BƠM mà gõ Kc dưới 100 % ⇒ CẢNH BÁO (TCVN 9206:2012 5.10).
3. PE máy chọn: cách lắp C, E, F (đi hở) ⇒ max(Bảng 2; 4 mm²); B1, B2, D ⇒ max(Bảng 2; 2,5 mm²) (QCVN 12 2.2.5.3). Người dùng gõ đủ Bảng 2 nhưng dưới mức đó ⇒ CẢNH BÁO như cũ.
4. TB = MCCB ⇒ AF máy chọn ≥ 100 A (quy ước).
5. Cách lắp B1, F ⇒ lõi máy chọn 1C.
6. Đổi tên một tủ ở ô Đến ⇒ ô Từ của các lộ con đổi theo (hàm trong `PhienDien`, trang gọi).
7. Giữ nguyên: ngưỡng MCCB nhỏ 600 A; dây sau thiết bị AT 1600 A phải chịu 1600 A dù tải nhỏ; một ô sai thì ẩn kết quả tới khi sửa.
Bản Python `C:\TKPCCC_THU\el19\doi_chung\tinh_lai.py` sửa theo điểm 1 đến 5 rồi chạy lại `chay_so.ps1` (lần cuối: 1066 ca, 5507 lộ, 386 654 phép so, lệch 0).

### 8.13 Quyết thêm sau đợt soát 3 (25/12 20:10, đã viết mã): khác các mục trên thì theo mục này
1. Số mạch đi chung đếm RIÊNG cáp chôn (cách lắp D) và cáp trong không khí; gõ `DN_SO_MACH` thì dùng cho cả hai. Số đã dùng ghi ở `KqLo.SoMach`. Bảng 11 hết ở 6 mạch: trên 6 cáp chôn thì báo thiếu, đòi gõ `DN_K4`.
2. Lộ thiếu hệ số vì số mạch vượt bảng: khi đếm lại vẫn kể số cáp đã chọn ở lượt trước. Lộ hết cỡ dây kể 6 cáp.
3. Tên tủ: `BangDien.KhoaTen` giữ dấu ngăn giữa hai chữ số ("TĐ-1.1" khác "TĐ-11"); bộ đọc sơ đồ dùng cùng hàm đó.
4. Chưa biết máy biến áp: từng lộ CẢNH BÁO "chưa kiểm khả năng cắt"; phép kiểm chung ghi một dòng, bảng trên bản vẽ ghi "(mọi lộ)".
5. Lộ quét về mà sơ đồ không ghi tủ cấp: ô Từ để trống, coi là CHƯA nối nguồn (CẢNH BÁO) tới khi người dùng gõ. Lộ thêm tay để trống ô Từ vẫn là tủ nguồn.
6. Động cơ dự phòng (TCVN 9206:2012 5.9): công suất tủ = số lớn hơn trong hai số: tổng các lộ chạy thường, lộ dự phòng lớn nhất.
7. Hệ số nhu cầu của bơm (5.10) xét ở mọi cấp phía trên bơm, không chỉ ở lộ động cơ.
8. Tủ 3 pha chỉ cấp đúng một tải 1 pha thì tính như 1 pha (`KqLo.MotPha`), khi ô P của tủ trống hoặc không lớn hơn tải đó.
9. Cách điện lấy theo tên cáp đang dùng (gõ ở lộ hay ở `DN_CAP`): XLPE, CXV, EPR ⇒ XLPE; PVC, CV, VV ⇒ PVC; tên không nói rõ thì theo `DN_CACH_DIEN` và CẢNH BÁO. Cáp nhôm (AL, AV, AXV, AVV, ABC, "nhôm") bị chặn.
10. Sụt áp cho phép gõ trên 5 %: căn cứ đổi thành "ngưỡng gõ tay, vượt mức 5 % của QCVN 12", lộ vượt 5 % ⇒ CẢNH BÁO.
11. Động cơ để trống Ikđ/Idm ⇒ CẢNH BÁO chưa kiểm khởi động. PE của cáp song song: nói rõ là của mỗi cáp.
12. Đo chiều dài xong thì lộ đang chọn hết hiệu lực, gõ lại lệnh là hỏi tên lộ. Quét ở bản vẽ khác mà bảng có số gõ tay ⇒ hỏi trước khi bỏ.
So C# với Python lần cuối: 1231 ca, 6966 lộ, 529 571 phép so, lệch 0 (so thêm `SoMach`, `LOI`, `K4`, `KhongCong`).

### 8.14 Quyết thêm ở đợt 4, 5 (25/12 21:30, đã viết mã): khác các mục trên thì theo mục này
1. Ik nhỏ nhất cuối lộ lấy không quá Ik lớn nhất ở đó; lộ không có trung tính lấy không quá √3/2 lần số đó (ngắn mạch hai pha), vì công thức ABB trang 73 bỏ trở kháng máy biến áp.
2. Chữ kVA: Stt, Sđ, Syc đứng trước số thì là công suất tải. Chữ không nói rõ là máy biến áp mà nằm ở đầu dây nguồn thì vẫn lấy, kèm Lưu ý. Quét lại không thấy chữ kVA thì giữ số lần trước, kèm Lưu ý.
3. Số đứng trước tên cáp một lõi là số DÂY ("2xCu/PVC 1x2.5" = một mạch hai dây), không phải số cáp song song. Chữ cáp còn số chưa hiểu thì luôn có Lưu ý.
4. Lộ trùng tên: bộ đọc ghi tên gốc vào `LoDien.DenGoc`, quét lại khớp theo trường đó; tên thật "QUẠT 2" không bị coi là số máy thêm. Lộ giữ lại mà trùng tên lộ vừa đọc thì đổi thành "TÊN (tủ)".
5. Câu báo cho người dùng gọi ô bằng tên trên màn hình (`TenO`), không nêu mã `DN_*`. Trang tô nền ô theo tên ô trong câu báo: đổi tên ô hoặc đổi câu thì chạy lại `thu_trang.ps1`.
6. Cáp nhôm nhận thêm ALU, ALUMINIUM, AXLPE; chữ FREE không phải ký hiệu chống cháy.
7. Trang của mọi phép tính nay chỉ ẩn khi đổi mục, không gỡ khỏi cửa sổ (`CuaSoTinhToan.Chon`): đổi kiểu màu tới được trang khuất.

## 9. VIỆC KẾ
1. Worktree `C:\TKPCCC_THU\Temp\wt_19`, nhánh `tinh-19` (đã có `KieuDien.cs`).
2. Workflow 2: đợt 1 LÕI, XUẤT, ĐỌC, TRI THỨC; đợt 2 LỆNH, TRANG. Luật agent: `C:\TKPCCC_THU\Temp\LUAT_AGENT_3PT.md`, khác một điểm: file dùng chung ghi ở 8.1 thì agent giữ được sửa.
3. Soát chéo: tính lại độc lập bằng Python; soát mã (`cad-review`); đọc thử DWG mẫu + hai sơ đồ khác. Sửa.
4. Cả bộ thử một lần, merge `tinh-19` vào `main`, dựng gói, ghi sổ, báo người dùng.

Máy 16 GB, nhiều phiên cùng chạy: việc nặng luôn qua `C:\TKPCCC_THU\canh\Cong.exe`; accoreconsole xếp hàng lâu nên làm việc khác trong lúc chờ.
