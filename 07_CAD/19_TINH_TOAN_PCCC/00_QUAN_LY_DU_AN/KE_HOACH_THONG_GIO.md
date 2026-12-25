# Kế hoạch phép tính 15: thông gió (thoát khói) tự nhiên

Nguồn sự thật của phép tính 15. Người dùng giao 25/12/2026, nguyên văn: "Hãy thêm tính năng tính toán thông gió tự nhiên bằng NFPA 204 và thông gió tự nhiên bằng áp suất của file hút khói tự nhiên 2025 vip pro.xlsx. Bạn hãy xem và điều chỉnh hợp lí, form hãy làm gọn gàng giống vậy. Làm plugin nha".

## 1. File nguồn
| File | Dùng làm gì |
|---|---|
| `8_TAILIEUHOCTAP/07_Bang tinh Excel/hút khói tự nhiên 2025 vip pro.xlsx` | phương pháp A (áp suất, mặt phẳng cân bằng) và **hình thức form** |
| `.../Bảng Tính Thoát Khói Tự Nhiên NFPA 204 (1).xlsx` | phương pháp B (NFPA 204) |
| Bản bóc ô + công thức, hình mặt cắt mẫu, bản đối chứng Python | `C:\TKPCCC_THU\tg15\` máy ADMIN: `vip.txt`, `nfpa.txt`, `image9.png`, `doi_chung.py` |
| ASHRAE Fundamentals 2021 SI, QCVN 02:2022, một thuyết minh thoát khói mẫu | cùng thư mục: `ashrae2021.pdf`, `qcvn02.pdf`, `tk1.pdf`; tìm chữ bằng `tim.py <pdf> <từ trang> <đến trang, 0 = hết> <regex> <số ký tự>` |

## 2. Chỗ Excel sai hoặc phải chỉnh
| Phương pháp | Excel | Chỉnh trong plugin | Ảnh hưởng ở số mẫu |
|---|---|---|---|
| A | H1 = H / (1 + (A1/A2)²): cân bằng thể tích | cân bằng KHỐI LƯỢNG: nhân thêm ρ0/ρ1 | H1 3,72 → 3,30 m; z0 4,22 → 3,80 m |
| A | V2 (khói ra) chia cho ρ0 không khí ngoài | chia cho ρ1 của khói | V2 2,46 → 4,23 m/s |
| A | Q = A × V, không có hệ số lưu lượng | Q = Cd × A × V, Cd = 0,65 (ASHRAE 2021 chương 16); gõ 1 thì ra như không có Cd | khói ra 5,46 m³/s, không khí vào 2,99 m³/s, cùng 3,37 kg/s |
| A | lưu lượng thoát tính như khói lấp đầy từ cửa bù khí lên cửa thoát, còn lưu lượng yêu cầu tính cho lúc đáy lớp khói ở cao độ Y: hai giả thiết khác nhau, có thể báo ĐẠT sai | giữ 22 dòng như Excel, thêm dòng 23: lưu lượng thoát khi đáy lớp khói ở Y (Q2k), lực đẩy chỉ trên đoạn z2 − Y | mới có Q2k 4,04 m³/s. F = 70 m², chất cháy rắn, Phòng, Y = 2,5 m: Q2tt 7,47 ≥ 5,85 nhưng Q2k 5,52 < 5,85, KHÔNG ĐẠT |
| A | "Đảm bảo 4.22m > 2m" gõ cứng số | so bằng số tính; ghi rõ mặt phẳng cân bằng không phải là biên dưới lớp khói | |
| A | Q khói yêu cầu 3 000 m³/h gõ tay | lấy từ lõi phép tính 13 (`LuuLuongHk`, TCVN 5687 H.1, H.2) hoặc gõ số; hút tự nhiên có sprinkler thì nhân Ks = 1,2 | |
| A | bù khí yêu cầu Q1yc = 85 % THỂ TÍCH khói nóng | G.7.1 nói 85 % tới 95 % LƯỢNG khói: Q1yc = 0,85·Q2yc·ρ1/ρ0. Theo thể tích thì cửa thoát vừa đủ Q2yc vẫn bị báo thiếu bù khí | Q1yc 0,71 → 0,39 m³/s |
| B | công thức D.7a đưa lưu lượng THỂ TÍCH (201,6 m³/s) vào chỗ của lưu lượng KHỐI LƯỢNG (84,6 kg/s) | dùng kg/s | Ava 28,4 → 11,5 m² (T0 = 283 K) |
| B | hệ số M không bình phương tỉ số diện tích, lấy diện tích cửa bù = 1,5 cố định | giải đúng phương trình dòng qua cửa với diện tích cửa bù thật (mục 3B) | Av cần 183 → 22,7 m² (T0 = 283 K) |
| B | lực đẩy tính tới nóc gió | d đo tới TÂM cửa thoát (NFPA 204 Hình 5.4.2(b)): d = H − hv − zs, dùng cho cả lực đẩy lẫn giới hạn 2d² | d 8 → 7,4 m; ở 40,6 °C: Av cần 25,5 → 26,8 m² |
| B | ΔT > 383 mới "thoả thông gió tự nhiên": 383 K là 110 °C + 273, nhưng ΔT là HIỆU nhiệt độ | ngưỡng ΔT ≥ 110 K, chỉ CẢNH BÁO | |
| B | T0 = 10 °C; ρ0 = 1,2 cố định | T0 là nhiệt độ cao nhất ở địa phương (bất lợi, D.8); ρ0 tính theo T0 | |
| B | diện tích thực tế = diện tích TỐI ĐA cho phép 2d² mỗi cửa | Av có = số cửa × rộng × dài; kiểm riêng một cửa ≤ 2d² (mục 5.4.1.1) | số mẫu: một cửa 126 > 109,5 m², KHÔNG ĐẠT |
| B | nhãn "2.8Hv" in 4Hv; π = 3,14 | sửa nhãn; dùng π | |
| B | G của TCVN 5687 chia 1 600 rồi nhân diện tích xưởng; bù khí 85 % của số đó | bỏ; bù khí bằng chính khối lượng khói thoát ra, kiểm v ≤ 6 m/s | |

## 3. Công thức chốt (T do K = °C + 273 như Excel; R = 287,05; P = 101 325 Pa; g = 9,81)
**A. Bằng áp suất.** ρ = P/(R·T). A_hh = n·rộng·cao·k (k = 0,85, quy ước của Excel, chưa có nguồn). H = z2 − z1 (tâm hai cửa).
H1 = H / (1 + (ρ0/ρ1)·(A1/A2)²); H2 = H − H1; z0 = z1 + H1; P1 = (ρ0 − ρ1)·g·H1; P2 = −(ρ0 − ρ1)·g·H2; V1 = √(2P1/ρ0); V2 = √(2|P2|/ρ1);
m = Cd·A1·ρ0·V1 = Cd·A2·ρ1·V2 (in cả hai, tự kiểm bằng nhau); Q1 = m/ρ0; Q2 = m/ρ1.
Dòng 23: Q2k = Cd·A2·√(2·(ρ0 − ρ1)·g·H2k/ρ1), H2k = (z2 − Y)·r/(1 + r), r = (ρ0/ρ1)·(A1k/A2)², A1k = phần A1 nằm dưới Y; hành lang, sảnh lấy Y = 2 m; z2 ≤ Y hoặc A1k = 0 thì Q2k = 0.
Kiểm: Y ≥ 2 m (D.1.2, D.8); Q2k ≥ Q2yc; z0 ≥ 2 m (điều kiện của bảng Excel, không phải D.8); mép dưới cửa thoát > z0 và mép trên cửa bù < z0 (không thì dòng hai chiều, CẢNH BÁO); Cd·V1 = Q1tt/A1 ≤ 6 m/s (vận tốc trung bình qua cửa như cách B; D.14.5 a, chỉ khi có người thoát nạn qua cửa bù khí); Q2 ≥ Q2yc; Q1 ≥ Q1yc = 0,85·Q2yc·ρ1/ρ0 (G.7.1, theo khối lượng); ΣA2 hữu hiệu ≥ 2,5 % diện tích sàn và mép dưới cửa thoát ≥ 2,2 m (D.2 CHÚ THÍCH 4).
Q2k thiếu thì câu ghi chú nêu A2 cần (với A1k và đoạn z2 − Y thay cho A1 và H): A2 = m·A1·√(ρ0 / (Cd²·A1²·K − m²·ρ1)), K = 2ρ0ρ1(ρ0 − ρ1)gH, m = Q2yc·ρ1; mẫu ≤ 0 thì nói "phải tăng cửa bù khí hoặc chiều cao H".

**B. NFPA 204.** Q = Af·q"; D = √(4Af/π); Qc = 0,7Q; d = H − hv − zs; L = −1,02D + 0,235Q^0,4; zv = 0,083Q^0,4 − 1,02D.
L ≥ zs: mp = 0,0056·Qc·zs/L; L < zs: mp = 0,071·Qc^(1/3)·(zs − zv)^(5/3)·(1 + 0,027·Qc^(2/3)·(zs − zv)^(−5/3)).
T = T0 + K·Qc/(cp·mp), K = 0,5, cp = 1,0. Ava = mp / √(2ρ0²·g·d·T0·ΔT/T²). Hàm `Nfpa204` nhận h là cao độ TÂM cửa thoát, nên bảng đối chứng dưới đây ứng với hv = 0.
x = (Ava/(Cdi·Ai))²·T0/T; x ≥ 1 ⇒ KHÔNG ĐẠT "cửa bù khí quá nhỏ, tăng cửa thoát cũng không đủ"; còn lại M = 1/√(1 − x), Av cần = M·Ava/Cdv. (Suy từ m = Cdv·Av·√(2ρ0²gd·T0ΔT/T²) / √(1 + (Cdv·Av)²/(Cdi·Ai)²·T0/T) cho m = mp.)
Kiểm: n·rộng·dài ≥ Av cần, chỉ đếm cửa trong khu vực đang tính; một cửa ≤ 2d²; T ≤ 600 °C và Q ≤ 12.000·zs^2,5 (quá thì NFPA 204 không áp dụng); S ≤ 4Hv; r ≤ 2,8Hv (Hv = H − hv); zs ≥ 2 m; v bù = mp/(ρ0·Ai) ≤ 6 m/s; ΔT ≥ 110 K (CẢNH BÁO).

**Số đối chứng** (`doi_chung.py`, viết riêng, không nhìn mã C#). Đầu vào A: A1 = 0,85, A2 = 1,989, H = 4,4, z1 = 0,5, T1 = 573, T0 = 313,6. Đầu vào B: Af = 45, q" = 3 000, H = 11, zs = 3, Cdv = Cdi = 0,55, Ai = 30.
| Ca | Kết quả |
|---|---|
| A, Cd 0,65 | ρ0 1,1256; ρ1 0,61603; H1 3,2991; z0 3,7991; P1 16,492; P2 −5,5031; V1 5,4132; V2 4,2269; m 3,3664; Q1 2,9908; Q2 5,4647 |
| B, T0 283 | mp 84,553; T 841,82; Ava 11,454; M 1,0924; Av cần 22,749; v bù 2,2596 |
| B, T0 313,6 | T 872,42; Ava 12,495; M 1,1224; Av cần 25,499; v bù 2,5039 |
| Tờ B ở số mẫu (hv 0,6), T0 313,6 | Ava 12,992; M 1,1344; Av cần 26,80 |
| B, Af 5, q" 500, T0 313,6 (L < zs) | L 2,7997; zv −0,67578; mp 10,845; ΔT 80,679 (cảnh báo); Av cần 3,4846 |
| B, Ai 12, T0 313,6 | x 1,2884 ⇒ cửa bù khí quá nhỏ; v bù 6,2598 > 6 |

## 4. Form (giống Excel "vip pro", gọn)
Một trang "15 · Thông gió tự nhiên", hai thẻ **Bằng áp suất** và **NFPA 204**. Mỗi thẻ là MỘT bảng như tờ Excel, không tách lưới nhập và lưới kết quả:
- Dải tên trên cùng "THÔNG GIÓ TỰ NHIÊN", dòng "Cụ thể: <tên khu vực>"; cột **TT | Thông số | Giá trị | Đơn vị | Ghi chú**; dòng nhóm I, II.
- Thứ tự dòng của thẻ A theo đúng 22 dòng Excel (g, T1, T0, R, ρ0, ρ1, A1, A2, H, H1, H2, z1, z0, z2, P1, P2, Q1yc, Q2yc, V1, V2, Q1tt, Q2tt), thêm dòng 23 Q2k; kích thước cửa là MỘT dòng con ngay dưới A1, A2, gõ "2x1,3x1,8" (số lượng × rộng × cao). Danh sách dòng đủ của cả hai thẻ: `PhienThongGio.cs`.
- Hai thẻ độc lập như hai file Excel. Số mẫu của Excel làm số mặc định, ghi "số mẫu, sửa theo công trình" tới khi sửa. Dòng cuối là KẾT LUẬN.
- Ô nhập nền vàng nhạt, ô tính chỉ đọc; tính lại sau mỗi ô sửa; ô sai nền đỏ kèm lý do. Ghi chú in công thức và căn cứ ngắn; dòng có kiểm thì in câu "Đảm bảo ..." xanh hoặc "KHÔNG ĐẠT ..." đỏ kèm hai con số, như cột Ghi chú của Excel.
- Bên phải: hình mặt cắt như `image9.png` (sàn, mái, hai cửa, mũi tên vào / ra, z1, z0, z2, H1, H2, H) vẽ theo số đang tính. Thẻ B: hình lớp khói (H, zs, d, cột khói, nóc gió, cửa bù).
- Hàng nút: **Chọn vùng** (bấm polyline hoặc bấm trong phòng: lấy diện tích, tên phòng), **Vẽ bảng** (bảng + hình mặt cắt lên bản vẽ), **Thuyết minh** (HTML), **?**.

## 5. File và hợp đồng
Một danh sách dòng dùng chung cho ba nơi (lưới, bảng trên bản vẽ, HTML), một danh sách nét + chữ dùng chung cho hình (màn hình, PNG, bản vẽ): không viết ba lần. Mẫu làm theo: phép tính 16 (`TinhAcQuy`, `PhienAcQuy`, `LenhAcQuy`, `TrangAcQuy`).
| File | Nội dung |
|---|---|
| `15_THONG_GIO_TU_NHIEN/cad/TinhThongGio.cs` | thuần: `ApSuat(...)`, `Nfpa204(...)` đúng mục 3 |
| `15_THONG_GIO_TU_NHIEN/cad/KieuTg.cs`, `HinhTg.cs` | thuần: kiểu một dòng của tờ tính; hình mặt cắt (màn hình, PNG, bản vẽ dùng chung) |
| `15_THONG_GIO_TU_NHIEN/cad/PhienThongGio.cs` | thuần: tham số `TGA_*`, `TGB_*` (`ThamSo`, mặc định, miền), `Tinh()` trả `SoTinh` + danh sách dòng, thuyết minh; số sửa tay sống qua lần chọn vùng lại |
| `15_THONG_GIO_TU_NHIEN/cad/LenhThongGio.cs` | `PCCC_TT_THONGGIO` (chọn vùng), `PCCC_TT_THONGGIO_BANG` (vẽ); dùng `TT_VeBang`, `TT_HoiDiem`, `TT_In`, hàm lấy vùng của `QuetHk` |
| `15_THONG_GIO_TU_NHIEN/ui/TrangThongGio.cs` | form mục 4 |
| `01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md` | nội dung nút ?, khuôn `00_MAU_TRI_THUC.md` |
| `03_DU_LIEU_TINH/thong_gio.json` | trị số kèm `nguon`, `nguyen_van` |
| `04_KIEM_THU_TINH/Thu15_ThongGio.cs`, `trang/`, nhóm `tg` của `ThuCadTinh.cs` | bảng số đối chứng mục 3, ca biên, ca trang, ca lệnh |
| `DS_LENH`, `PackageContents.xml`, `PhanHe.TINH_PCCC`, `HUONG_DAN_SU_DUNG.md` 4.8, `02_LUAT_TINH/LUAT.md` | khai lệnh, thẻ, luật |

## 6. Căn cứ
| Ý | Nguồn | Nguyên văn |
|---|---|---|
| Lưu lượng do chênh nhiệt độ, Cd = 0,65 khi dòng một chiều | ASHRAE Fundamentals 2021 SI, chương 16, công thức (38); PDF trang 434. Bản 2001: công thức (30), PDF trang 515 | có |
| Áp suất ống khói (ρ0 − ρ1)·g·(H_NPL − H); p = ρV²/2 | ASHRAE 2021, công thức (24) tr. 16.7 và (8) tr. 21.2 (ảnh trong Excel) | có |
| T0 mặc định 40,6 °C | QCVN 02:2022/BXD Bảng A.5, trạm 136 Đồng Phú (Đồng Xoài), tháng 3; PDF trang 131 | có |
| T1 theo loại chất cháy 300 / 450 / 600 °C; H.1, H.2; Ks | `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md` dòng 99–104, 181, `hut_khoi.json` | có |
| Bù khí 85 % tới 95 % lượng khói (G.7.1, cho không gian thể tích lớn) | `khao_sat/C2_khoi_thong_gio.md` dòng 127, TCVN 5687:2024 trang in 71 | câu trích trong C2, chưa có ở `01_TRI_THUC` |
| Biên dưới lớp khói ≥ 2 m; D.2 CHÚ THÍCH 4; D.8; D.14.5 a) | `01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md` dòng 21, 83, 123–129, 269 | có |
| L, zv, mp, T, K, cp, Cdv, Cdi, 2d², 4H, 2,8H, 110 K, 600 °C, Qmax | NFPA 204-2021 bản tiếng Việt: từng mục, trang PDF ghi ở `03_DU_LIEU_TINH/thong_gio.json` khoá `nf_*` và `[C9]` của file tri thức | có, đối chiếu 26/12/2026; 9 ca Bảng D.8 của tiêu chuẩn khớp dưới 1 % |

Bản NFPA 204 tiếng Việt (176 trang, có lớp chữ, không commit): máy ADMIN `C:\Users\ADMIN\Downloads\NFPA 204 (Tiếng Việt).pdf`; OneDrive máy HP `Clip PCCC/QC và TCVN/1.file excell/2.thong gió TN/`.
Phạm vi: chương 4 tới 10 chỉ cho nhà không có sprinkler (mục 1.1.1). Bảng Excel mẫu lại có sprinkler (Pf = 12 m, Ks = 1,2): nhà như vậy dùng cách A, hoặc phân tích riêng theo chương 11.
Chưa xét: gió, cửa lấy gió ngược hướng, sprinkler làm nguội khói (in ở mục lưu ý).

## 7. Trạng thái
Đã vào `main` 25/12/2026; tờ NFPA 204 sửa theo bản gốc 26/12/2026. Trạng thái, ghi nợ, điều chờ người dùng: `TIEN_DO.md`, mục "Phép tính 15". Cách tính in cho người dùng (nút ?): `01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md`.
