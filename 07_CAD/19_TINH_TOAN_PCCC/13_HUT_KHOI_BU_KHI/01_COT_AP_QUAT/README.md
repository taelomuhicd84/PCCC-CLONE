# 13_HUT_KHOI_BU_KHI / 01_COT_AP_QUAT — tính cột áp quạt hút khói

Hạng mục con của phép tính 13 (người dùng giao 2026-12-23). Hiện có bảng tính Excel; plugin làm sau, khi người dùng giao.
`BANG_TINH_COT_AP_QUAT.xlsx` lập từ file mẫu người dùng gửi (`BẢNG TÍNH CỘT ÁP QUẠT.xlsx`): giữ nguyên 135 công thức, định dạng, ô chữ công thức, ảnh trích ASHRAE và số liệu ví dụ.

Khác mẫu đúng 5 chỗ: ô B29 "CẤP KHÍ TƯƠI" thành "HÚT KHÓI"; ô A45 "Lưu lượng cấp" thành "Lưu lượng hút"; tên sheet bỏ mã quạt của công trình;
tỉ lệ in 66 % thành 59 % (mức lớn nhất còn gọn bề ngang một trang A4; ở 66 % hai cột cuối sang trang khác); mở file ở đầu trang và bỏ đường dẫn máy cũ lưu trong file.

## Ô nhập
| Ô | Nội dung |
|---|---|
| B, C, D, F | tên đoạn / phụ kiện, rộng (mm), cao (mm), số lượng |
| E, G, N | đoạn ống: chiều dài L (m), lưu lượng (m³/h), độ nhám ε (mm, Bảng 1 ASHRAE trong ảnh bên phải; tôn tráng kẽm 0,09) |
| T | miệng gió, van: tổn thất một cái (Pa), theo catalogue |
| A45, U46 | gõ tay: dòng lưu lượng quạt và cột áp chọn (Pa) |

Trong mẫu, G34:G42 là công thức "đoạn trước trừ 3 100 m³/h" (mỗi miệng 3 100); lưu lượng miệng khác thì sửa số đó.
Thêm đoạn ống: chép nguyên một dòng ống và chèn vào giữa bảng, rồi kiểm lại vùng cộng của U43, U44 và cột G của dòng ngay dưới (dòng đó vẫn trừ từ dòng cũ, chưa nối vào dòng mới).

## Công thức từng cột (dòng ống)
| Cột | Công thức | Ghi trong mẫu |
|---|---|---|
| H | `Q(l/s) = G/3,6` | đổi đơn vị |
| I, J | `A = C·D`; `P = 2(C + D)` | mm², mm |
| K | `V = Q/A` | m/s |
| L | `Dh = 4A/P` | CT 24 |
| M | `Re = 66,4·Dh·V` | CT 23 |
| O, P | `f' = 0,11(ε/Dh + 68/Re)^0,25`; `f = f'` khi `f' ≥ 0,018`, ngược lại `f = 0,85f' + 0,0028` | CT 21 |
| Q | `Pv = 1,204·V²/2` | CT 8 |
| U (ống) | `ΔPf = 1000·f·L·1,204·V²/(2·Dh)` | CT 19 |
| S | `U/E` | Pa/m |
| U (miệng, van) | `T·F` | catalogue |
| U43, U44 | an toàn `10 %·ΣU30:U35`; tổng `ΣU30:U43` | |

Đối chứng: số ví dụ ra U44 = 495,08 Pa (Excel tính lại và tính độc lập ngoài Excel bằng nhau).

## Chỗ của mẫu cần người dùng chốt trước khi làm plugin (Excel đang giữ nguyên)
1. Chưa tính co, tê, côn: Co (cột R) = 1,55 ở mọi dòng ống nhưng không công thức nào dùng, và bảng không có dòng phụ kiện nào theo CT 30 (`ΔPj = Co·Pv`). Đây là chỗ ảnh hưởng lớn nhất:
   ở đoạn đầu (V = 23,9 m/s, Pv = 344 Pa) một co cong 90° (Co = 0,21, CR3-1) thêm 72 Pa, một co vát 90° (Co = 1,18, CR3-6) thêm 406 Pa, vượt cột áp chọn 750 Pa.
   Theo tiêu đề cột T, dòng phụ kiện sẽ là `T = R·Q`, `U = T·F`.
2. U43 lấy 10 % của `U30:U35`, bỏ sót 7 đoạn U36:U42. Lấy đủ `U30:U42` thì U44 = 499,30 Pa, thêm 4,22 Pa.
3. A45 ghi 60 000 m³/h nhưng đoạn đầu G32 là 31 000 m³/h; U46 = 750 Pa gõ tay. Cả hai không nối với bảng tính.
4. Khối lượng riêng 1,204 kg/m³ và `Re = 66,4·Dh·V` là của không khí tiêu chuẩn. Khói nóng nhẹ hơn nên ở cùng vận tốc tổn thất nhỏ hơn; cần chốt tính theo khí nguội hay
   theo nhiệt độ khói, và G là lưu lượng ở nhiệt độ nào (`00_QUAN_LY_DU_AN/khao_sat/C2_khoi_thong_gio.md`, mục HK9).
5. Cột F (số lượng) không nhân vào tổn thất dòng ống, chỉ nhân ở miệng gió và van.
6. Phần chữ ghi "ASHRAE 2021 (chương 34)", nhưng số công thức 19, 21, 23, 24 khớp bản 2001, chương 34 (cùng file C2). Ảnh trích trộn hai bản, có ảnh Darcy là (18), có ảnh là (19),
   nên A10 ghi 18 còn ô công thức và cột U ghi 19. Số trang 34.x chưa đối chiếu được với bản gốc.
7. Bảng Cp gõ tay ngoài vùng in không khớp ảnh ASHRAE CR3-1: AM54:AX59 sai 49/55 ô, AH73:AS78 sai 15/55 ô (r/W từ 0,75, H/W từ 3 tới 6). Tra Co thì dùng ảnh.
8. B30 ghi miệng gió 1000x500 nhưng C30, D30 là 500 × 500 (không ảnh hưởng kết quả).
