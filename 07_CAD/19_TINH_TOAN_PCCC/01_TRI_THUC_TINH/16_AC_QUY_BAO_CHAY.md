# 16 — Ắc quy dự phòng của tủ trung tâm báo cháy (TCVN 7568-14:2025)

File này là nội dung nút **?** của hạng mục 16 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `16_AC_QUY_BAO_CHAY/cad/*.cs` và nguồn ca thử
`04_KIEM_THU_TINH/Thu16_AcQuy.cs` (mục 7). Trị số tiêu chuẩn: `03_DU_LIEU_TINH/ac_quy_7568_14.json` (mỗi khoá có `nguon` file:dòng và `nguyen_van`).
Trích dẫn ngắn: `[7568:n]` = `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md` dòng n. `[Cx]` = căn cứ mục 9.

---

## 1. Dùng khi nào
- Mọi hệ thống báo cháy tự động: trung tâm phải có hai nguồn độc lập, một nguồn là ắc quy dự phòng đủ **ít nhất 24 h thường trực và 30 min khi có cháy** `[C1]`. Đây là phần BẮT BUỘC.
- Ra: dung lượng ắc quy C20 (Ah), dòng nạp nhỏ nhất IC (A), dòng nguồn chính IPSE (A), bảng tính trên bản vẽ, thuyết minh.
- Cách tính theo **Phụ lục C, là phụ lục THAM KHẢO** `[C2]`: được dùng phương pháp khác nếu vẫn chứng minh đủ thời gian ở `[C1]`.
- Mỗi tủ trung tâm (hoặc mỗi bộ nguồn phụ có ắc quy riêng) tính một lần, chỉ với thiết bị ăn nguồn của nó.

## 2. Cách dùng trong AutoCAD
1. Gõ `PCCC_TT_ACQUY` (hoặc `PCCC_TINHTOAN` → **16 · Ắc quy báo cháy** → **Quét thiết bị**), quét vùng thiết bị do MỘT tủ quản lý; Enter = cả model space.
   Đọc block thư viện TKPCCC nhóm báo cháy (`BC_*`) và block lạ đã gán mã bằng `PCCC_GAN`. Tủ `BC_TT` chỉ đếm để nhắc khi vùng quét có từ hai tủ.
2. Lưới **thiết bị**: nhập dòng tĩnh Iq (µA) và dòng báo cháy Ia (mA) của MỘT cái theo catalogue. Ô cam = còn thiếu, ô đỏ = gõ sai (rê chuột xem lý do); thiết bị tiêu thụ không đáng kể thì gõ 0.
   Số đã gõ được nhớ theo mã thiết bị cho lần sau, kể cả sang công trình khác: đổi hãng thì gõ lại. Thêm dòng ở cuối lưới cho thiết bị không có trên bản vẽ; loại không ăn nguồn của tủ thì gõ số lượng 0.
   Quét lại cùng bản vẽ (kể cả sau khi lưu tên khác): dòng điện, dòng thêm tay, số liệu tủ giữ nguyên; số lượng theo bản vẽ, số lượng sửa tay chỉ còn khi bản vẽ vẫn đếm ra số như lần trước.
   Việc plugin tự làm (thay số sửa tay, thêm lại dòng đã xoá, lấy dòng điện nhớ sẵn) ghi ở "Lưu ý" trong ô tóm tắt. Quét bản vẽ khác thì bắt đầu lại từ đầu.
3. Lưới **tham số**: nhập dòng của tủ (thường trực, báo cháy) theo catalogue. Đã chọn ắc quy thì nhập dung lượng để kiểm; chưa chọn thì để trống, kết quả ghi "chọn ≥ …".
4. Kết quả tính lại ngay sau mỗi ô sửa, bên phải: tóm tắt, Kiểm tra, THIẾT BỊ, KẾT QUẢ → **Vẽ bảng** (`PCCC_TT_ACQUY_BANG`: hai bảng tại điểm bấm; vẽ lại cùng tên tủ thì thay bảng cũ) · **Thuyết minh** (HTML, in ra PDF).

## 3. Số liệu vào
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `AQ_TB` | Bảng thiết bị (một dòng một loại) | — | — | quét bản vẽ, thêm tay | — | `[C3]` `[C4]` |
| `AQ_TB_SL` | Số lượng | n | cái | bản vẽ | — | — |
| `AQ_TB_SLBAO` | Số cái cùng báo động (trống = tất cả) | n_b | cái | nhập | tất cả | `[C4]` "phụ tải toàn tải" |
| `AQ_TB_IQ` | Dòng tĩnh một cái | Iq | µA | catalogue | không có | `[C3]` |
| `AQ_TB_IA` | Dòng một cái khi báo cháy (cả dòng lúc báo động, không phải phần tăng thêm) | Ia | mA | catalogue | không có | `[C4]` |
| `AQ_TEN` | Tên tủ, in ở tiêu đề | — | — | nhập | Tủ trung tâm báo cháy | — |
| `AQ_IQ_TU` | Dòng tĩnh của tủ (chưa kể thiết bị nối vào) | I_tủ,q | mA | catalogue tủ | không có | `[C3]` |
| `AQ_IA_TU` | Dòng của tủ khi báo cháy (chưa kể thiết bị nối vào) | I_tủ,a | mA | catalogue tủ | không có | `[C4]` |
| `AQ_IQ_PHU` | Phụ tải phụ trợ ăn nguồn tủ, lúc thường trực | IQANC | mA | catalogue | 0 | `[C1]` `[C8]` |
| `AQ_IA_PHU` | Phụ tải phụ trợ ăn nguồn tủ, khi báo cháy | I_ANC,a | mA | catalogue | 0 | `[C1]` `[C4]` |
| `AQ_TQ` | Thời gian thường trực | TQ | h | nhập | 24 | `[C1]` |
| `AQ_TA` | Thời gian báo cháy | TA | h | nhập | 0,5 | `[C1]` |
| `AQ_FC` | Hệ số giảm dung lượng khi phóng ở IA | Fc | — | hãng ắc quy | 2 | `[C5]` |
| `AQ_HS` | Hệ số hư hỏng ắc quy (hằng số của công thức) | — | — | — | 1,25 | `[C6]` |
| `AQ_C_CHON` | Dung lượng ắc quy chọn | C_chọn | Ah | catalogue ắc quy | trống | `[C6]` |
| `AQ_I_NAP` | Dòng nạp của tủ | I_nạp | A | catalogue tủ | trống | `[C7]` |
| `AQ_I_NGUON` | Dòng ra của bộ nguồn chính | I_nguồn | A | catalogue tủ | trống | `[C8]` |

TCVN không cho dòng điện của thiết bị; plugin không tự điền số nào cho Iq, Ia, dòng tủ.

## 4. Công thức từng bước
### Bước 1 — Dòng điện tổng ở tải trọng tĩnh
`IQ = IQWS + IQANC`, `IQWS = I_tủ,q + Σ n·Iq / 1000` (mA, đổi ra A ở bước 3). Căn cứ `[C3]` `[C8]`. Tải thay đổi trong ngày: Iq lấy trị trung bình trong 24 h `[C3]`.

### Bước 2 — Dòng điện tổng ở điều kiện báo cháy
`IA = I_tủ,a + I_ANC,a + Σ [n_b·Ia + (n − n_b)·Iq/1000]` (mA). Mặc định `n_b = n` ⇒ `Σ n·Ia`: toàn tải `[C4]`. Nhập `n_b < n` thì phần không báo động vẫn ăn dòng tĩnh
(vật lý mạch điện), và có CẢNH BÁO vì `[C4]` nói "phụ tải toàn tải".

### Bước 3 — Dung lượng ắc quy
`C20 = 1,25·[(IQ·TQ) + Fc·(IA·TA)]` (Ah; IQ, IA theo A; TQ, TA theo h). Căn cứ `[C6]`, công thức C.1. Dung lượng ở mức phóng điện 20 h, 15 °C đến 30 °C.
Hai ắc quy 12 V mắc nối tiếp ra 24 V: dung lượng Ah giữ nguyên, KHÔNG cộng.

### Bước 4 — Dòng điện nạp nhỏ nhất
`IC = 1,25·[(IQ·5) + (IA·0,5)]/24` (A). Căn cứ `[C7]`, công thức C.2: nạp lại trong 24 h đủ cho 5 h thường trực và 30 min báo cháy.
Phần "Trong đó" của C.2.3 có kể Fc nhưng công thức in trong tiêu chuẩn KHÔNG có Fc: plugin tính theo công thức.

### Bước 5 — Dòng điện tổng của nguồn chính
`IPSE = IQ + IC` (A). Căn cứ `[C8]`, công thức C.3. Nguồn chính gánh cả phụ tải phụ trợ `[C1]`.

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|
| Thời gian thường trực | TQ ≥ 24 h | KHÔNG ĐẠT | `[C1]` |
| Thời gian báo cháy | TA ≥ 0,5 h | KHÔNG ĐẠT | `[C1]` |
| Dung lượng ắc quy | C_chọn ≥ C20 | KHÔNG ĐẠT; chưa nhập C_chọn ⇒ CẢNH BÁO "chọn ≥ …" | `[C6]` |
| Dòng nạp của tủ | I_nạp ≥ IC | KHÔNG ĐẠT; chưa nhập ⇒ THÔNG TIN "cần ≥ …" | `[C7]` |
| Dòng ra bộ nguồn chính | I_nguồn ≥ IPSE | KHÔNG ĐẠT; chưa nhập ⇒ THÔNG TIN "cần ≥ …" | `[C8]` |
| Hệ số giảm dung lượng | Fc ≥ 2 | CẢNH BÁO: phải có số liệu hãng ắc quy | `[C5]` |
| Phụ tải toàn tải | mọi thiết bị cùng báo động | CẢNH BÁO | `[C4]` |
| Đơn vị dòng điện | Ia ≥ Iq (cùng đổi ra mA) | CẢNH BÁO: dấu hiệu gõ nhầm đơn vị | — |
| Số tủ trong vùng quét | một tủ | CẢNH BÁO: quét lại vùng của từng tủ | — |
| Thiết bị nối vào tủ | có ít nhất một loại | CẢNH BÁO: mới tính dòng của riêng tủ | — |

## 6. Cách đọc kết quả
- Bảng **THIẾT BỊ**: dòng tĩnh và dòng báo cháy từng loại, của tủ, phụ tải phụ trợ, tổng IQ và IA (mA).
- Bảng **KẾT QUẢ**: C20, IC, IPSE và kết luận. Các trị số này làm tròn LÊN (Ah tới 0,01; A tới 0,001) và chính số đã làm tròn được đem so ở mục Kiểm tra; chọn ắc quy thương mại có dung lượng lớn hơn hoặc bằng.
- KHÔNG ĐẠT dung lượng: chọn ắc quy lớn hơn (kiểm chỗ đặt và dòng nạp của tủ) hoặc tách còi, đèn sang bộ nguồn phụ có ắc quy riêng.

## 7. Ví dụ tính tay (dùng làm ca thử)
Bảng nguồn của sơ đồ nguyên lý mẫu `07_CAD/01_TRI_THUC_VE/vi_du/so_do_bc.json` (dòng điện là số của một hồ sơ, không phải số tiêu chuẩn): tủ 100 mA cả hai chế độ; 59 đầu nhiệt
(35 µA, 40 mA); 24 đầu khói (59 µA, 40 mA); 28 còi đèn (0; 14,5 mA); 3 nút ấn (0; 30 mA); 11 đèn báo (0; 15 mA).
- `IQ = 100 + (59·35 + 24·59)/1000 = 103,481 mA = 0,103481 A`
- `IA = 100 + 59·40 + 24·40 + 28·14,5 + 3·30 + 11·15 = 4 081 mA = 4,081 A`
- `C20 = 1,25·[(0,103481·24) + 2·(4,081·0,5)] = 1,25·(2,483544 + 4,081) = 8,20568 Ah` ⇒ chọn ≥ 8,21 Ah; ắc quy 9 Ah: ĐẠT.
- `IC = 1,25·[(0,103481·5) + (4,081·0,5)]/24 = 1,25·2,557905/24 = 0,133224 A`
- `IPSE = 0,103481 + 0,133224 = 0,236705 A`

## 8. Giới hạn, giả thiết
- Không có danh mục ắc quy hay catalogue thiết bị kèm theo: số của hãng do người dùng nhập.
- Bộ nguồn phụ có ắc quy riêng (nguồn còi, module cấp nguồn): TCVN không có điều riêng; áp lại phép tính này cho thiết bị của bộ nguồn đó là SUY LUẬN, ghi rõ trong hồ sơ.
- Không kiểm sụt áp đường dây khi chạy ắc quy: mục 5.14.5 TCVN 7568-14:2025 yêu cầu chọn tiết diện theo "độ sụt áp cho phép" nhưng không cho trị số.
- Nhiệt độ đặt ắc quy ngoài 15 °C đến 30 °C: phải dùng thêm hệ số của nhà sản xuất `[C9]`; plugin không tính thay.
- Công tắc dòng chảy, công tắc giám sát van (mã `SPR_*`) là tiếp điểm, không đếm; loại nào có tiêu thụ điện thì thêm dòng tay.

## 9. Căn cứ (trích nguyên văn)
- `[C1]` TCVN 7568-14:2025, 5.13 — "Trung tâm của hệ thống báo cháy phải có hai nguồn điện độc lập: Một nguồn 220 V xoay chiều và một nguồn là ắc quy dự phòng. Dung lượng của ắc quy dự phòng phải bảo đảm ít nhất 24 h cho thiết bị hoạt động ở chế độ thường trực và 30 min khi có cháy. Khi sử dụng ắc quy làm nguồn điện, ắc quy phải được nạp điện tự động (Phụ lục C đưa ra các tính toán dùng làm ví dụ về dung lượng của ác quy, dòng điện nạp và nguồn cấp điện khi tính toán công suất của nguồn cấp điện, công suất này phải bao gồm bất cứ các phụ tải phụ trợ vào được cấp điện bởi thiết bị cấp điện)." — nguồn: `[7568:593]`.
- `[C2]` Phụ lục C — "Phụ lục C (tham khảo) Tính toán nguồn diện" — nguồn: `[7568:647]`.
- `[C3]` C.1.1 a — "Xác định dòng điện ở tải trọng tĩnh, IQ. Khi tải trọng có thể thay đổi, phải sử dụng dòng điện trung bình trong trường hợp xảy ra sự cố trong bất cứ khoảng thời gian 24 h." — nguồn: `[7568:653]`.
- `[C4]` C.1.1 b — "Xác định dòng điện ở phụ tải toàn tải, IA." — nguồn: `[7568:655]`.
- `[C5]` C.1.1 c — "Xác định hệ số giảm dung lượng Fe của ắc quy khi được phóng điện ở IA, có tính đến điện áp làm việc nhỏ nhất của hệ thống báo cháy." (Fe là Fc, lỗi đọc chữ của bản trích); "CHÚ THÍCH: Hệ số giảm dung lượng điển hình là 2." — nguồn: `[7568:657]`, `[7568:659]`.
- `[C6]` C.1.1 d — "C20 = 1,25[(IQ x TQ) + Fc(IA x TA)] (C.1) Trong đó: 1,25 Là hệ số gây hư hỏng ắc quy; IQ Là dòng điện tổng ở tải trọng tĩnh; TQ Là thời gian của nguồn điện dự phòng ở tải trọng tĩnh (thường là 24 h); Fc Là hệ số giảm dung lượng của ắc quy ở lA; IA Là dòng điện tổng ở điều kiện báo cháy; TA Là thời gian của nguồn điện dự phòng ở phụ tải toàn tải (thường là 0,5 h)." — nguồn: `[7568:661]`.
- `[C7]` C.2.1 — "Dòng điện nạp của ắc quy nên nạp lại cho ắc quy đã phóng điện trong 24 h để có đủ dung lượng duy trì hệ thống báo cháy trong 5 h với tải trọng tĩnh bình thường, theo sau là 30 min ở điều kiện báo cháy."; C.2.3 — "IC = 1,25[(IQ x 5) + (IA x 0,5)]/24 (C.2)" (chép từ ảnh trang 38 PDF gốc) — nguồn: `[7568:667]`, `[7568:671]`.
- `[C8]` C.3 — "IPSE = IQ+ IC (C.3) IQ = IQWS + IQANC (C.4)"; "IQWS là dòng cao nhất ở tải trọng tĩnh của hệ thống báo cháy; IQANC là dòng ở tài trọng tĩnh của phụ tải bất kỳ." — nguồn: `[7568:673]`.
- `[C9]` C.1.2 — "Khi nhiệt độ trung bình của ắc quy vượt ra ngoài phạm vi 15 °C đến 30 °C, phải sử dụng dữ liệu của nhà sản xuất ắc quy để xác định bất cứ các hệ số giảm dung lượng bổ sung thêm nào được áp dụng." — nguồn: `[7568:663]`.

## 10. Đối chiếu Excel tham khảo
Không file nào trong 16 file tham khảo tính ắc quy báo cháy (`00_QUAN_LY_DU_AN/khao_sat/C4_dien_bao_chay.md` mục 6). Bảng nguồn của sơ đồ nguyên lý (thao tác spec `so_do`, `09_PCCC/04_SO_DO_NGUYEN_LY`) dùng chung công thức với phép tính này.
