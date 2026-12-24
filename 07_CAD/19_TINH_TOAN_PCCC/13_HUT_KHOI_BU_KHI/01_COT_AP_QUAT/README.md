# 13_HUT_KHOI_BU_KHI / 01_COT_AP_QUAT — tính cột áp quạt hút khói

Hạng mục con của phép tính 13 (người dùng giao 2026-12-23). Hiện có bảng tính Excel; plugin làm sau, khi người dùng giao.
`BANG_TINH_COT_AP_QUAT.xlsx` lập từ file mẫu người dùng gửi (`BẢNG TÍNH CỘT ÁP QUẠT.xlsx`), giữ hình thức trình bày; cùng ngày người dùng cho sửa lỗi có sẵn của mẫu.
Bản y mẫu, chưa sửa lỗi: commit `19b394f`.

## Đã sửa so với mẫu
| Chỗ | Mẫu | Bảng này |
|---|---|---|
| U46 (an toàn 10 %) | `SUM(U30:U35)`, sót 7 đoạn ống | cộng từ U30 tới ô ngay trên nó, chèn dòng vẫn đủ: tổng từ 495,08 lên 499,30 Pa |
| G33 | gõ tay 31 000 như G32 | `= G32`: đổi lưu lượng ở G32 thì cả tuyến đổi theo |
| Dòng 43–45 | không có dòng phụ kiện | co cong, co vát, tê / côn theo CT 30; **số lượng để 0, người dùng điền theo bản vẽ**. Có số lượng mà thiếu Co thì tổng báo #N/A; ống không vuông thì V43, V44 nhắc tra lại Co |
| R32:R42, V32:V42 | Co = 1,55 không công thức nào dùng; ghi "Theo Catalog" | bỏ Co (ống thẳng không có); ghi "Theo CT 19" |
| U, S dòng ống | không nhân số lượng F | có nhân F; F = 1 thì kết quả không đổi |
| A48 | gõ tay 60,000 m³/h | lấy lưu lượng lớn nhất cột G (31 000) |
| V49 | "pa" | "pa - KHÔNG ĐỦ" khi cột áp chọn U49 nhỏ hơn tổng U47 (hoặc U49 là chữ) |
| C30 | 500, trái tên "Miệng gió 1000x500" | 1 000 (không vào phép tính) |
| A8, A10 | ASHRAE 2021, công thức 18 | ASHRAE 2001, công thức 19 (chương 34 và số công thức là của bản 2001: `00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md`, mục HK9) |
| C23, N21, N25 | Re đơn vị mm, Pv,o đơn vị m/s | Re không đơn vị, Pv,o là Pa |
| Bảng Cp ngoài vùng in | sai 49/55 và 15/55 ô | theo ảnh ASHRAE CR3-1 |

Trình bày: B29 "CẤP KHÍ TƯƠI" thành "HÚT KHÓI", A48 "Lưu lượng cấp" thành "Lưu lượng hút", tên sheet bỏ mã quạt của công trình, tỉ lệ in 66 % thành 59 % (mức lớn nhất còn gọn
bề ngang một trang A4), bỏ đường dẫn máy cũ lưu trong file.

## Ô nhập
| Ô | Nội dung |
|---|---|
| B, C, D, F | tên đoạn / phụ kiện, rộng (mm), cao (mm), số lượng |
| E, G, N | đoạn ống: chiều dài L (m), lưu lượng (m³/h), độ nhám ε (mm, Bảng 1 ASHRAE trong ảnh bên phải; tôn tráng kẽm 0,09) |
| T30, T31 | miệng gió, van: tổn thất một cái (Pa), theo catalogue |
| F43:F45, R43:R45 | phụ kiện: số lượng và Co, tra ảnh CR3-1 (co cong), CR3-6 (co vát) theo H/W |
| U49 | cột áp quạt chọn (Pa) |

- C, D, G của dòng phụ kiện khoá theo đoạn đầu (dòng 32, lưu lượng lớn nhất); phụ kiện nằm trên đoạn khác thì sửa lại cho trỏ về dòng đó. Cỡ ống đổi thì tra lại Co, rồi gõ đè ghi chú ở cột V.
- G34:G42 là "đoạn trước trừ 3 100 m³/h" (mỗi miệng 3 100); lưu lượng miệng khác thì sửa số đó.
- Thêm dòng: chép nguyên một dòng cùng loại, chèn giữa bảng hoặc ngay trên dòng an toàn, U46 và U47 tự cộng đủ. Riêng dòng ống: kiểm cột G của dòng ngay dưới (dòng đó vẫn trừ từ dòng cũ).

## Công thức từng cột
| Cột | Công thức | Căn cứ ghi trong bảng |
|---|---|---|
| H | `Q(l/s) = G/3,6` | đổi đơn vị |
| I, J | `A = C·D`; `P = 2(C + D)` | mm², mm |
| K | `V = Q/A` | m/s |
| L | `Dh = 4A/P` | CT 24 |
| M | `Re = 66,4·Dh·V` | CT 23 |
| O, P | `f' = 0,11(ε/Dh + 68/Re)^0,25`; `f = f'` khi `f' ≥ 0,018`, ngược lại `f = 0,85f' + 0,0028` | CT 21 |
| Q | `Pv = 1,204·V²/2` | CT 8 |
| U (ống) | `ΔPf = 1000·f·L·1,204·V²/(2·Dh)·F` | CT 19 |
| S | `U/(E·F)` | Pa/m |
| T, U (phụ kiện) | `T = Co·Pv`; `U = T·F` | CT 30 |
| U (miệng, van) | `T·F` | catalogue |
| U46, U47 | an toàn `10 %·Σ(U30 tới ô ngay trên)`; tổng `ΣU30:U46` | |

Đối chứng (Excel và tính riêng ngoài Excel bằng nhau): chưa có phụ kiện U47 = 499,30 Pa; 2 co cong ở đoạn đầu 658,43 Pa; thêm 1 co vát 1 105,51 Pa, V49 báo "KHÔNG ĐỦ".

## Hệ số phụ kiện đã tra (23/12, khi áp bảng cho công trình đầu tiên)
"ASHRAE" ở đây là phụ lục Fitting Loss Coefficients của sách Principles of HVAC, 9th Ed. (https://xp20.ashrae.org/SupplementalFiles/PHVAC9/Fitting_Loss_Coefficients.pdf); đã xem ảnh trang.
| Phụ kiện | Co | Nguồn |
|---|---|---|
| Hợp lưu 90° tại miệng hút gắn trên ống, tính cho ống chính, theo áp động sau hợp lưu | 0,53 khi miệng góp 1/2 lưu lượng; 0,41 khi góp 1/3 | ASHRAE 5-3, bảng Main (tê ống tròn, As = Ac) |
| Khí rẽ vào đầu ống tại miệng cuối | 1,1 | ASHRAE 5-3, bảng Branch, Qb/Qc = 1, Ab/Ac = 1 |
| Côn chữ nhật sang tròn, vào quạt | 0,11 theo áp động phía tròn | ASHRAE 4-6, Re = 10^5, L/D = 1 |
| Côn tròn sang chữ nhật, ra quạt | 0,33 theo áp động phía tròn (mức trên) | ASHRAE 4-5, 45°, A1/Ao = 2 là nhỏ nhất của bảng |
| Xả thẳng ra trời | 1,0 | ASHRAE 2-1, vận tốc đều |
| Van chặn lửa 400x200, mở hết | 1,041 | Mandik FDMA, TPM 018/01, bảng 11.1.1 |

- Côn: đổi về áp động của ống thì nhân Co với (A ống / A cổ quạt)².
- Miệng hút 400x200 ở 667 m³/h: khoảng 18 Pa khi OBD mở hết, 45 Pa khi mở một nửa (Grada G-170); khoảng 31 Pa (Holyoake RL25, không ghi có OBD). Mức 30 Pa của mẫu dùng tạm được.
- Tuyến ít hơn 11 đoạn ống: chép A43:V43 đè lên các dòng ống thừa để làm dòng phụ kiện, khỏi xoá hay chèn dòng.

## Hai điểm từng chờ trước khi làm plugin (đã rõ 24/12: lấy số co, hợp lưu từ tuyến ống; tính theo khí tiêu chuẩn như mẫu; xem `00_QUAN_LY_DU_AN/KE_HOACH_HUT_KHOI.md`)
1. Số lượng và loại co, tê, côn trên tuyến bất lợi nhất: chưa điền thì tổng 499,30 Pa còn thiếu phần này.
2. Tính theo khí tiêu chuẩn (1,204 kg/m³, `Re = 66,4·Dh·V`) như mẫu hay theo nhiệt độ khói. Giữ như mẫu thì G phải là lưu lượng thể tích ở nhiệt độ khói (cùng file C2, mục HK9).
