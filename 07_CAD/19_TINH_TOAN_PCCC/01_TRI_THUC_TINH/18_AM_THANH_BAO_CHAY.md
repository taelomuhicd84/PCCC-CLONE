# 18 — Mức âm thiết bị báo cháy (còi, chuông) và loa thông báo, hướng dẫn thoát nạn

File này là nội dung nút **?** của hạng mục 18 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `18_AM_THANH_BAO_CHAY/cad/*.cs` và nguồn ca thử
`04_KIEM_THU_TINH/Thu18_AmThanh.cs` (mục 7). Trị số quy chuẩn, ồn nền, thư viện: `03_DU_LIEU_TINH/am_thanh.json`.
Trích dẫn ngắn: `[7568:n]` = `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md` dòng n; `[qc10:n]` = `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn10-2025-den-loa.md` dòng n. `[Cx]` = căn cứ mục 9.

---

## 1. Dùng khi nào
- Mọi hệ thống báo cháy có còi, chuông: tín hiệu phải nghe rõ ở **tất cả các vị trí** `[C1]`. Công trình thuộc Bảng G.1 thì còn phải có hệ thống loa `[C8]`, thiết kế theo H.4 `[C3]` đến `[C7]`.
- Ra: mức âm nhỏ nhất, lớn nhất, phần vượt ồn nền của từng phòng; chỗ thiếu; đề xuất thêm thiết bị, đổi nấc công suất loa; bản đồ màu; thuyết minh.
- **Hai hệ, hai bộ yêu cầu, không trộn:**

| Yêu cầu | Còi, chuông `[C1]` | Loa `[C3]` `[C4]` `[C5]` |
|---|---|---|
| Mức tối thiểu | 65 dBA ở mọi vị trí, là mức của **tín hiệu** | 75 dBA ở **cách loa 3 m**, là mức **tổng kể cả ồn nền** |
| Vượt ồn nền, mọi vị trí | 10 dBA | 15 dBA, đo cao 1,5 m |
| Khu vực ngủ | 75 dBA, vượt ồn 15 dBA, mọi cửa đóng | mức tổng 70 dBA, vượt ồn 15 dBA, đo ngang đầu người ngủ |
| Lớn nhất | 105 dBA | 120 dBA, mức tổng, ở bất kỳ vị trí nào |
| Chỗ lắp | không nêu | gắn tường: đỉnh loa cách sàn ≥ 2,3 m, cách trần ≥ 0,15 m `[C6]` |
| Ồn trên 95 dBA | thêm đèn chớp `[C2]` | thêm đèn chớp `[C7]` |

## 2. Cách dùng trong AutoCAD
1. Mở `PCCC_TINHTOAN` → **18 · Âm thanh còi, chuông, loa** → **Quét bản vẽ**: chọn mặt bằng. Mặt bằng báo cháy và mặt bằng loa của cùng tầng vẽ riêng thì quét riêng từng cái. Plugin nhận phòng, tên phòng, tường, cửa và block còi, chuông, tổ hợp, còi đèn, loa. Thiết bị trên layer tắt, đóng băng không được tính, có câu báo.
2. Đọc ô tóm tắt từ trên xuống: block nghi là chuông, loa mà chưa có mã, số còn thiếu, phòng chưa rõ loại, cao trần mặc định, rồi phần "Lưu ý": mẫu thiết bị lấy sẵn, phòng không kiểm, thiết bị ngoài phòng. Lệnh vừa bấm mà bị dừng thì lý do nằm ở dòng đầu.
3. Bảng **thiết bị**: chọn đúng mẫu của hãng, hoặc gõ mức âm và khoảng cách đo theo catalogue. Ô chỉ nhận một số.
4. Bảng **phòng**: loại phòng nhận theo tên (tên ghép có chỗ ngủ, như "KHO + PHÒNG NGỦ", thì xét như phòng ngủ); sửa loại, ồn nền, cao trần, khu vực ngủ, bỏ hoặc bật kiểm khi cần. Tên không cho biết loại thì xếp vào "Phòng khác" và không coi là khu vực ngủ; đầu thuyết minh kê tên các phòng này: phòng nào có người ngủ thì đổi Loại phòng. Phòng bị xếp ngoài mà bạn đã tự soát: đánh dấu rồi bỏ dấu ô Kiểm, plugin hết nhắc và ghi vào thuyết minh. Phòng karaoke, bar chưa có số ồn nền có nguồn: phải nhập.
5. Kết quả từng phòng ĐẠT / KHÔNG ĐẠT kèm lý do. Bấm **Đề xuất thêm thiết bị** cho hệ đang thiếu: thiết bị đề xuất được tính ngay vào kết quả, xem ở thẻ Bản đồ màu rồi bấm **Vẽ kết quả** để chèn vào bản vẽ. Chưa vẽ mà quét lại thì đề xuất bị bỏ. Vẽ rồi mà dời, xoá, chép thêm thì quét lại trước khi vẽ lần nữa: plugin giữ chỗ bạn dời. Bấm Đề xuất lần nữa: số cao lắp, công suất bạn đã gõ được chép sang thiết bị cùng mã, cùng chỗ (lệch tới 0,3 m); cái nào không chép được thì nêu ở Lưu ý.
6. Quét lại cùng bản vẽ: số gõ ở mọi bảng giữ nguyên (thiết bị nhận theo block, phòng nhận theo chỗ và diện tích), kể cả khi vừa quét mặt bằng khác của bản vẽ đó. Thiết bị đã xoá khỏi bản vẽ thì số riêng của nó bị bỏ, báo một lần. Bản vẽ khác thì bắt đầu lại.

## 3. Số liệu vào
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `AT_TB` | Bảng thiết bị (một dòng một mã block) | — | — | quét bản vẽ | mẫu lấy sẵn trong thư viện mục 3.1 | — |
| `AT_TB_DB` | Còi, chuông: mức âm. Loa: độ nhạy 1 W ở 1 m | Lref, S | dB | catalogue | theo mẫu | số của hãng |
| `AT_TB_R` | Khoảng cách hãng đo mức âm | rref | m | catalogue | theo mẫu | số của hãng |
| `AT_TB_NAC` | Các nấc công suất của loa, cách nhau dấu ; | — | W | catalogue | theo mẫu | số của hãng |
| `AT_TB_P` | Nấc công suất đang dùng (sửa riêng từng loa được) | P | W | nhập, đề xuất | nấc nhỏ nhất | — |
| `AT_TB_CAO` | Cao đỉnh thiết bị gắn tường; gắn trần để trống = cao trần | h_lắp | m | nhập | 2,5 (quy ước); tổ hợp có nút ấn: 1,4 | loa: `[C6]`; nút ấn: `[C11]` |
| `AT_TB_GAN` | Gắn tường hay trần | — | — | theo mẫu | — | — |
| `AT_PHONG` | Bảng phòng | — | — | quét bản vẽ | — | — |
| `AT_PHONG_LOAI` | Loại phòng | — | — | theo tên phòng | — | quy ước |
| `AT_PHONG_ON` | Ồn nền riêng của phòng | Ln | dBA | đo, nhập | theo loại phòng | quy ước |
| `AT_PHONG_NGU` | Khu vực ngủ | — | — | theo loại phòng | — | `[C1]` `[C5]` |
| `AT_PHONG_TRAN` | Cao trần riêng của phòng | H | m | nhập | `AT_TRAN` | — |
| `AT_PHONG_KIEM` | Có kiểm phòng này không | — | — | bộ nhận vùng | có | — |
| `AT_TEN` | Tên bảng | — | — | nhập | Mức âm báo cháy | — |
| `AT_HDO` | Cao điểm đo | h_đo | m | nhập | 1,5 | loa `[C4]`; còi: quy ước |
| `AT_HNGU` | Cao điểm đo ở phòng ngủ | h_ngủ | m | nhập | 0,7 (quy ước) | `[C5]` "ngang với đầu của người đang ngủ", không cho trị số |
| `AT_TRAN` | Cao trần chung | H | m | nhập | 3 (quy ước) | — |
| `AT_DL_CUA` | Suy giảm qua cửa đóng | ΔL_cửa | dB | nhập | trống = chặn hẳn | CHƯA CÓ NGUYÊN VĂN |
| `AT_DL_TUONG` | Suy giảm qua tường, vách đặc | ΔL_tường | dB | nhập | trống = chặn hẳn | CHƯA CÓ NGUYÊN VĂN |
| `AT_DL_KINH` | Suy giảm qua vách kính, cửa sổ | ΔL_kính | dB | nhập | trống = chặn hẳn | CHƯA CÓ NGUYÊN VĂN |
| `AT_DX_COI` | Thiết bị dùng để đề xuất, hệ còi | — | — | chọn | BC_CHUONG | — |
| `AT_DX_LOA` | Thiết bị dùng để đề xuất, hệ loa | — | — | chọn | BC_LOA_TRAN | — |
| `AT_CT_LOAI` | Loại công trình theo Bảng G.1 | — | — | chọn; có phòng karaoke, buồng bệnh thì tự chọn | chưa chọn | `[C8]` |
| `AT_CT_TANG` | Số tầng nổi | — | tầng | nhập | — | `[C8]` |
| `AT_CT_HAM` | Số tầng hầm | — | tầng | nhập | — | `[C8]` |
| `AT_CT_NGUOI` | Số người trên một tầng, tầng đông nhất | — | người | nhập | — | `[C8]` |
| `AT_CT_DT` | Tổng diện tích sàn nhà sản xuất | — | m² | nhập | — | `[C8]` |
| `AT_CT_XE` | Tổng diện tích sàn nhà để xe dạng kín | — | m² | nhập | trống = không có | `[C8]` |
| `AT_CT_DAI` | Chiều dài hầm đường bộ | — | m | nhập | — | `[C8]` |
| `AT_ON_NHAC` | Karaoke, vũ trường, bar | Ln | dBA | quy ước, sửa được | không có, phải nhập | CHƯA CÓ NGUỒN, phải nhập |
| `AT_ON_BENH` | Buồng bệnh, nội trú (khu vực ngủ) | Ln | dBA | quy ước, sửa được | 50 | `[C10]` Institutional |
| `AT_ON_NGU` | Phòng ngủ, căn hộ, phòng lưu trú (khu vực ngủ) | Ln | dBA | quy ước, sửa được | 35 | `[C10]` Residential |
| `AT_ON_MAY` | Phòng máy, phòng bơm | Ln | dBA | quy ước, sửa được | 85 | `[C10]` Mechanical rooms |
| `AT_ON_SX` | Nhà sản xuất, xưởng | Ln | dBA | quy ước, sửa được | 80 | `[C10]` Industrial |
| `AT_ON_YTE` | Khám chữa bệnh, y tế | Ln | dBA | quy ước, sửa được | 50 | `[C10]` Institutional |
| `AT_ON_HOC` | Phòng học, thư viện | Ln | dBA | quy ước, sửa được | 45 | `[C10]` Educational |
| `AT_ON_XE` | Nhà để xe, tầng hầm | Ln | dBA | quy ước, sửa được | 40 | `[C10]` Underground structures and windowless buildings |
| `AT_ON_BAN` | Cửa hàng, siêu thị | Ln | dBA | quy ước, sửa được | 40 | `[C10]` Mercantile |
| `AT_ON_KHO` | Kho | Ln | dBA | quy ước, sửa được | 30 | `[C10]` Storage |
| `AT_ON_DONG` | Hội trường, phòng họp, nhà hàng, sảnh | Ln | dBA | quy ước, sửa được | 55 | `[C10]` Places of assembly |
| `AT_ON_NHAO` | Phòng khách, bếp nhà ở | Ln | dBA | quy ước, sửa được | 35 | `[C10]` Residential |
| `AT_ON_VP` | Văn phòng, hành lang, phụ trợ | Ln | dBA | quy ước, sửa được | 55 | `[C10]` Business (hành lang, phụ trợ: gán theo quy ước) |
| `AT_ON_KHAC` | Phòng khác, chưa rõ | Ln | dBA | quy ước, sửa được | 55 | `[C10]` lấy bằng văn phòng, quy ước |

Ồn nền là **quy ước**, không phải trị số quy chuẩn Việt Nam. Karaoke, vũ trường, bar không có dòng nào trong bảng gốc nên để trống: nhập mức ồn thật lúc báo cháy (nhạc có tự ngắt khi báo cháy hay không là do thiết kế).

### 3.1 Thư viện thiết bị (số của hãng, xem ngày 25/12/2026)
| Mẫu | Loại | Mức âm hoặc độ nhạy | Nấc (W) | Mức nguồn | Địa chỉ |
|---|---|---|---|---|---|
| Horing Lih NQ618 | chuông 6 inch 24 VDC | 90 dB ở 1 m | — | trang hãng | https://www.horinglih.com/en/product/detail/10001945 |
| Horing Lih NQ418 | chuông 4 inch 24 VDC | 90 dB ở 1 m | — | trang hãng | https://www.horinglih.com/en/product/detail/10001953 |
| Horing Lih AH-0218 | chuông 6 inch 24 VDC | 93 dB ở 1 m | — | trang hãng | https://www.horinglih.com/en/product/detail/10001960 |
| Horing Lih NQ1318 | chuông 6 inch vỏ nhôm 24 VDC | 75 dB ở 3 m | — | trang hãng | https://www.horinglih.com/en/product/detail/10006230 |
| Horing Lih AH-03127-BS | còi đèn 24 VDC, 32 âm | 101 dB(A) ở 1 m | — | trang hãng | https://www.horinglih.com/en/product/detail/10001876 |
| Horing Lih AH-03127-S | còi 24 VDC, 32 âm | 101 dB(A) ở 1 m | — | trang hãng | https://www.horinglih.com/en/product/detail/10001842 |
| Hochiki FBB-150I | chuông 6 inch trong nhà 24 VDC | 90 dB ở 1 m | — | trang hãng | https://www.hochikiasiapacific.com/fbb-150i |
| Hochiki FBB-150JW | chuông 6 inch ngoài trời 24 VDC | 90 dB ở 1 m | — | trang hãng | https://www.hochikiasiapacific.com/fbb-150jw |
| Hochiki CHQ-WSB2/RL | còi đèn địa chỉ gắn tường | 90 dB(A) ở 1 m | — | tài liệu hãng do bên khác đăng | https://www.hunters-wholesalers.co.uk/image/descriptions/CHQ-WSB2-WL.pdf |
| Nohmi FBM023 | chuông 24 VDC | 90 dB ở 1 m | — | tài liệu hãng do bên khác đăng | https://tpgfirealarm.com/wp-content/uploads/2024/10/FBM023Z-D.pdf |
| Nittan EV-AV2 | còi đèn địa chỉ, 12 âm | 73 dB(A) ở 1 m | — | tài liệu hãng do bên khác đăng | https://wmestore.co.uk/cdn/shop/files/EV-AV2-06_Datasheet.pdf |
| GST I-9403 / I-9404 | còi đèn / còi địa chỉ | 85 dB ở 3 m | — | tài liệu hãng do bên khác đăng | https://nhatnam.com.vn/images/vn/I-94036.pdf |
| TOA PC-658R | âm trần | 90 dB ở 1 m | 1; 3; 6 | trang hãng | https://www.toa.eu/products/pc-658r |
| TOA PC-648R | âm trần | 90 dB ở 1 m | 1; 3; 6 | trang hãng | https://www.toa.eu/products/pc-648r |
| TOA PC-1860 | âm trần | 94 dB ở 1 m | 0,8; 1,5; 3; 6 | trang hãng | https://www.toaelectronics.com/en-us/products/detail/pc1860 |
| TOA BS-678 | hộp gắn tường | 94 dB ở 1 m | 0,8; 1,5; 3; 6 | trang hãng | https://www.toa.eu/products/bs-678/ |
| TOA BS-1030B | hộp gắn tường 2 đường tiếng | 90 dB ở 1 m | 5; 10; 15; 20; 30 | trang hãng | https://www.toa.eu/products/bs-1030b-eu/ |
| TOA SC-610M | nén | 110 dB ở 1 m | 1; 3; 5; 10 | trang hãng | https://www.toa.eu/products/sc-610m-eu |
| TOA SC-615M | nén | 112 dB ở 1 m | 3; 5; 10; 15 | trang hãng | https://www.toa.eu/products/sc-615m-eu/ |
| TOA SC-630M | nén | 113 dB ở 1 m | 2,5; 5; 7,5; 15; 30 | trang hãng | https://www.toa.eu/products/sc-630m-eu/ |
| Bosch LHM 0606/10 | âm trần | 84 dB ở 1 m | 1,5; 3; 6 | tài liệu hãng do bên khác đăng | https://www.slideshare.net/slideshow/mkt-bosch-lhm060603datasheetissue-01/14993532 |
| Bosch LB1-UM06E-1 | hộp kim loại gắn tường | 86 dB ở 1 m | 0,75; 1,5; 3; 6 | tài liệu hãng do bên khác đăng | https://www.slideshare.net/slideshow/data-sheet-enus1900219147/14380707 |
| Bosch LBC 3482/00 | nén tròn 25 W | 107 dB ở 1 m | 6,25; 12,5; 25 | tài liệu hãng do bên khác đăng | https://www.slideshare.net/slideshow/data-sheet-enus1933714827/14598958 |

Hãng ghi một dải thì lấy đầu thấp. Mẫu chỉ có số do đại lý ghi thì không đưa vào thư viện. Đối chiếu lại catalogue của mẫu sẽ dùng trước khi nộp hồ sơ.

## 4. Công thức từng bước
### Bước 1 — Mức âm của nguồn
Còi, chuông: `Lref` ở `rref` theo catalogue. Loa: `L₁ = S + 10·lg P` (dB, ở 1 m), S là độ nhạy 1 W ở 1 m, P là nấc công suất (W).

### Bước 2 — Khoảng cách từ thiết bị tới điểm đo
`r = √(Δx² + Δy² + (h_lắp − h_đo)²)` (m). Tai người coi như không ở gần thiết bị hơn 0,5 m (quy ước).

### Bước 3 — Mức âm tại điểm đo
`L = Lref − 20·lg(r / rref) − ΣΔL` (dBA). `20·lg` là định luật nghịch đảo bình phương của nguồn điểm; ΣΔL là tổng suy giảm của các vách mà tia đi qua, mọi cửa coi như đóng.

### Bước 4 — Cộng các nguồn cùng hệ
`L = 10·lg Σ 10^(Lᵢ/10)` (dBA).

### Bước 5 — So với ồn nền và mức tổng
Vượt ồn `ΔLn = L − Ln`. Mức tổng (chỉ hệ loa) `L_tổng = 10·lg(10^(L/10) + 10^(Ln/10))`, vì H.4 định nghĩa mức tổng là "mức âm thanh của tiếng ồn thường xuyên cùng với âm thanh từ các tín hiệu cảnh báo tạo ra" `[C3]`.

### Bước 6 — Mức tổng ở cách loa 3 m
`L₃ = L₁ − 20·lg 3`, cộng ồn nền như bước 5. Xét riêng từng loa, không cộng loa khác.

### Bước 7 — Làm tròn
Mức nhỏ nhất làm tròn XUỐNG, mức lớn nhất làm tròn LÊN tới 0,1 dBA; chính số đã làm tròn đem so và in ra.

### Bước 8 — Đề xuất
1. Loa có sẵn chưa đủ mức ở 3 m thì nâng tới nấc nhỏ nhất đủ; phòng còn thiếu thì nâng cả phòng từng nấc, đạt rồi trả loa nào về nấc cũ được thì trả.
2. Còn thiếu thì thêm thiết bị: mỗi lượt chọn chỗ kéo được nhiều điểm thiếu lên nhất, không để chỗ nào vượt trần; đủ rồi bỏ cái thừa. Loa thử mọi nấc, lấy nấc cần ít loa nhất, bằng nhau thì nấc nhỏ.
3. Dừng ở 60 thiết bị một phòng, hoặc khi không còn chỗ đặt nào giúp được: báo tên phòng, lý do, không đề xuất dở dang.

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|
| Còi: mức âm ở mọi vị trí | ≥ 65 dBA; khu vực ngủ ≥ 75 dBA | KHÔNG ĐẠT | `[C1]` |
| Còi: vượt ồn nền | ≥ 10 dBA; khu vực ngủ ≥ 15 dBA | KHÔNG ĐẠT | `[C1]` |
| Còi: mức lớn nhất | ≤ 105 dBA | KHÔNG ĐẠT | `[C1]` |
| Loa: vượt ồn nền | ≥ 15 dBA, cao đo 1,5 m | KHÔNG ĐẠT | `[C4]` |
| Loa: mức tổng trong phòng ngủ | ≥ 70 dBA | KHÔNG ĐẠT | `[C5]` |
| Loa: mức tổng lớn nhất | ≤ 120 dBA | KHÔNG ĐẠT | `[C3]` `[C5]` |
| Loa: mức tổng ở cách loa 3 m | ≥ 75 dBA | KHÔNG ĐẠT | `[C3]` |
| Loa gắn tường: cao đỉnh, cách trần | ≥ 2,3 m; ≥ 0,15 m | KHÔNG ĐẠT | `[C6]` |
| Đèn chớp ở phòng ồn trên 95 dBA | có còi đèn hoặc đèn báo cháy trong phòng | KHÔNG ĐẠT | `[C2]` `[C7]` |
| Ồn nền lớn tới mức không mức âm nào vừa đủ vừa không quá trần | — | CẢNH BÁO nếu đã có đèn chớp; chưa có thì KHÔNG ĐẠT | `[C1]` `[C2]` |
| Trang bị loa theo Bảng G.1 | có loa, hoặc công trình không thuộc bảng | CẢNH BÁO; thiếu số liệu công trình ⇒ THÔNG TIN | `[C8]` |
| Phòng chưa có điểm đo | — | CẢNH BÁO: giảm bước lưới | — |
| Phòng bộ nhận vùng xếp ngoài mà có thể có người: WC, buồng thang, ban công...; phòng có tên bị bỏ vì gạch chéo, ô dấu X, ngoài đường trục, cụm nhỏ | được kiểm, hoặc người dùng ghi đã tự soát (bỏ dấu ô Kiểm) | CẢNH BÁO, nêu tên phòng | `[C1]` "ở tất cả các vị trí" |
| Lần quét còn chỗ chưa tính hoặc đọc chưa chắc: phòng có tên nằm ngoài mọi vùng, thiết bị ngoài mọi phòng, ranh phòng hở, khối kề bậc thang máy đang coi là bậc... | không còn câu nào như vậy | CẢNH BÁO, chép nguyên câu của lần quét | `[C1]` "ở tất cả các vị trí" |
| Loa dùng công suất không có trong các nấc của hãng | đúng một nấc | CẢNH BÁO | catalogue |
| Hai mặt bằng cùng tên tầng, một cái chỉ có còi, chuông, một cái chỉ có loa, quét chung | quét riêng | CẢNH BÁO, nêu mặt bằng không kiểm; mỗi mặt bằng chỉ kiểm hệ vẽ trên nó. Chỉ xét thiết bị có thật, và mặt bằng kia phải còn phòng được kiểm; không thì kiểm đủ hai hệ | — |
| Mặt bằng có còi, chuông hoặc có loa mà không phòng nào được kiểm | có phòng được kiểm | CẢNH BÁO, nêu mặt bằng, phòng bị xếp ngoài | — |

## 6. Cách đọc kết quả
- Bảng **theo phòng**: số nhỏ nhất quyết định đủ nghe, số lớn nhất quyết định quá to. "không nghe" = không thiết bị nào truyền tới được điểm đó.
- Mặc định tường và cửa chặn hẳn, nên phòng không có thiết bị trong phòng là KHÔNG ĐẠT. Chỉ gõ ΔL cửa thì chỉ chỗ nhìn thẳng qua ô cửa nghe được, phần còn lại vẫn bị tường chặn nên phòng vẫn KHÔNG ĐẠT; muốn tính âm từ hành lang cho cả phòng phải gõ cả ΔL cửa và ΔL tường.
- KHÔNG ĐẠT vì thiếu: nâng nấc loa, thêm thiết bị (nút Đề xuất thêm thiết bị), chọn mẫu mạnh hơn. KHÔNG ĐẠT vì quá trần: giảm nấc, dời khỏi chỗ người đứng gần, chọn mẫu nhỏ hơn và chia nhiều cái.
- Bản quét chỉ có loa thì không kiểm hệ còi, thuyết minh và ô tóm tắt có ghi; bản quét không có thiết bị nào thì kiểm hệ còi (mọi phòng thiếu).

## 7. Ví dụ tính tay (dùng làm ca thử)
Văn phòng 10 × 8 m, ồn nền 55 dBA, một chuông 90 dB ở 1 m, gắn cao 2,5 m, giữa phòng; đo cao 1,5 m, điểm gần góc nhất cách hai tường 0,25 m.
- `r = √(4,75² + 3,75² + 1²) = √37,625 = 6,134 m`
- `L = 90 − 20·lg 6,134 = 90 − 15,755 = 74,245` ⇒ 74,2 dBA ≥ 65: đạt; vượt ồn `74,2 − 55 = 19,2` ≥ 10: đạt.
- Ngay dưới chuông `r = 1 m` ⇒ 90 dBA ≤ 105: đạt.

Loa 82 dB, 1 W, phòng ồn 72 dBA: ở 3 m `82 − 9,542 = 72,458`; mức tổng `10·lg(10^7,2458 + 10^7,2) = 75,24` ⇒ 75,2 dBA ≥ 75: đạt nhờ tính cả ồn nền, đúng chữ `[C3]`. Nhưng vượt ồn 15 dBA `[C4]` vẫn phải kiểm riêng ở mọi điểm.

## 8. Giới hạn, giả thiết
- Suy giảm qua tường, cửa, kính: CHƯA CÓ NGUYÊN VĂN trị số trong tiêu chuẩn Việt Nam. Tham khảo để gõ: hướng dẫn thiết kế của hãng Cooper (theo BS 5839-1:2002) ghi cửa thường đóng khoảng 20 dB(A), cửa chống cháy khoảng 30 dB(A), https://www.slideshare.net/1234marvin/cc1608-fire-systems-design-guide. ΔL lớn là phía an toàn.
- Chỉ tính âm truyền thẳng, một tia, tường cao tới trần. Bỏ qua phản xạ (thực tế trong phòng cứng, mức xa nguồn cao hơn số tính): an toàn cho mức nhỏ nhất, KHÔNG an toàn cho mức lớn nhất.
- Bỏ qua hướng phát: loa có góc phát hẹp thì mức ở rìa thấp hơn số tính. Loa nén, loa trần cao phải kiểm thêm bằng phần mềm của hãng hoặc đo.
- `[C1]` nói mức trung bình trong 60 s; số của hãng là lúc còi đang kêu. Âm báo có quãng nghỉ dài thì trung bình thấp hơn.
- Phần lớn hãng ghi chuông theo dB, không nói trọng số A: coi như dBA.
- `[C3]` không nói rõ mức 75 dBA ở 3 m có miễn cho loa trong phòng ngủ không: plugin áp cho MỌI loa.
- `[C1]` không nêu cao đo của còi: dùng chung 1,5 m của H.4. Phòng ngủ: mức nhỏ nhất đo ở đầu giường, mức lớn nhất vẫn đo ở 1,5 m.
- Mức lớn nhất tính cho người đứng ngay dưới thiết bị, tai ở cao đo 1,5 m. `[C3]` viết "ở bất kỳ vị trí nào" mà không cho khoảng cách nhỏ nhất: ghé sát loa công suất lớn thì có thể quá 120 dBA dù bảng ghi ĐẠT.
- Cao lắp là đỉnh thiết bị (theo `[C6]`) và cũng lấy làm cao của tâm âm: lệch nửa chiều cao thiết bị, không đáng kể so với khoảng cách.
- Đèn chớp chỉ xét theo ồn nền trên 95 dBA. 5.11.3.1.1 còn yêu cầu ở hành lang, lối ra thoát nạn, nơi người khiếm thính thường ở, khu vực hạn chế âm thanh `[7568:537]` đến `[7568:543]`: soát trên bản vẽ.
- Không kiểm: dải tần 200 – 5 000 Hz, độ rõ lời nói, đồng bộ tín hiệu, bệnh viện theo 5.11.2.2 `[7568:529]`; thuyết minh có nhắc.
- Bảng G.1 xét theo số người dùng nhập; "thuộc diện quản lý về phòng cháy, chữa cháy" ở mục 1 coi như đúng.
- Mỗi phòng đề xuất riêng, chưa tận dụng âm lọt từ thiết bị đề xuất của phòng bên: có thể dư khi đã gõ ΔL.
- Đèn báo cháy (BC_DEN) coi như đèn chớp; thuyết minh nhắc đối chiếu loại đèn. Cao trần chưa gõ thì lấy 3 m; thuyết minh nêu tên phòng có thiết bị gắn trần, số hiệu loa gắn tường (phép kiểm cách trần).
- Khu vực ngủ nhận theo tên: ngủ, PN, căn hộ, khách sạn, lưu trú, trọ, nhà nghỉ, phòng nghỉ (kể cả nghỉ trưa), KTX, ký túc xá, twin, phòng n giường, phòng bệnh. Tên có lắp ráp, showroom, sản xuất, trưng bày, control, ô zôn, ngoại ngữ, hoặc bắt đầu bằng kho, phòng kho thì không coi là khu vực ngủ.
- Lưới đo 0,25 m; phòng trên 250 m² lưới giữa phòng thưa hơn (khoảng 4.000 điểm), hàng điểm dọc ranh vẫn 0,25 m.

## 9. Căn cứ (trích nguyên văn)
- `[C1]` TCVN 7568-14:2025, 5.11.2.1 — "Mức cường độ âm thanh được tính toán trung bình trong khoảng thời gian 60 s, mức cường độ âm ở tất cả các vị trí đảm bảo lớn hơn độ ồn của môi trường xung quanh ít nhất là 10 dBA, mức cường độ âm thanh không nhỏ hơn 65 dBA và không lớn hơn 105 dBA. Tín hiệu báo động bằng âm thanh đối với các khu vực ngủ phải lớn hơn độ ồn của môi trường xung quanh ít nhất 15 dBA (với điều kiện các cửa ra vào đều đóng) và không nhỏ hơn 75 dBA." — nguồn: `[7568:525]`, `[7568:527]`.
- `[C2]` TCVN 7568-14:2025, 5.11.3.1.1, chỗ phải lắp thiết bị báo cháy bằng ánh sáng — "Nơi có tiếng ồn xung quanh vượt quá 95 dBA;" — nguồn: `[7568:541]`.
- `[C3]` QCVN 10:2025/BCA, H.4 — "Tín hiệu âm thanh của hệ thống loa thông báo và hướng dẫn thoát nạn phải đảm bảo mức âm thanh tổng thể (mức âm thanh của tiếng ồn thường xuyên cùng với âm thanh từ các tín hiệu cảnh báo tạo ra) **không thấp hơn 75 dBA** ở khoảng cách 3 m từ tín hiệu cảnh báo, nhưng **không quá 120 dBA** ở bất kỳ vị trí nào." — nguồn: `[qc10:25]`.
- `[C4]` QCVN 10:2025/BCA, H.4 — "Tín hiệu âm thanh phải tạo ra mức âm thanh **cao hơn ít nhất 15 dBA** so với mức âm thanh của tiếng ồn thường xuyên tại gian phòng. Việc đo mức âm thanh được thực hiện ở độ cao **1,5 m** tính từ sàn nhà." — nguồn: `[qc10:26]`.
- `[C5]` QCVN 10:2025/BCA, H.4 — "Trong phòng ngủ, tín hiệu âm thanh phải có mức âm thanh cao hơn ít nhất 15 dBA so với mức âm thanh của tiếng ồn thường xuyên trong phòng, nhưng mức âm thanh tổng thể **không nhỏ hơn 70 dBA** và không quá 120 dBA. Việc đo mức âm thanh được thực hiện ở vị trí ngang với đầu của người đang ngủ." — nguồn: `[qc10:27]`.
- `[C6]` QCVN 10:2025/BCA, H.4 — "Thiết bị loa cảnh báo cháy và điều khiển thoát nạn gắn trên tường phải được bố trí sao cho phần trên của chúng cách mặt sàn ít nhất **2,3 m** và cách trần tối thiểu phải là **0,15 m**." — nguồn: `[qc10:28]`.
- `[C7]` QCVN 10:2025/BCA, H.4 — "Trong các phòng được bảo vệ, nơi có người ở trong các thiết bị chống ồn, cũng như trong các phòng có mức ồn trên 95 dBA, hệ thống loa thông báo và hướng dẫn thoát nạn phải kết hợp với cảnh báo bằng ánh sáng. Việc sử dụng thiết bị cảnh báo nhấp nháy bằng ánh sáng được cho phép." — nguồn: `[qc10:29]`.
- `[C8]` QCVN 10:2025/BCA, 2.2.4 — "Nhà, công trình phải trang bị hệ thống loa thông báo và hướng dẫn thoát nạn được quy định tại Phụ lục G." — nguồn: `[qc10:9]`. Bảng G.1 (tên bảng, cột STT, Đối tượng, Quy mô):

| STT | Đối tượng | Quy mô |
|---|---|---|
| 1 | Chung cư, nhà và công trình công cộng thuộc diện quản lý về phòng cháy, chữa cháy | Cao trên 10 tầng hoặc có từ 2 tầng hầm trở lên |
| 2 | **Nhà sử dụng với mục đích kinh doanh dịch vụ karaoke, vũ trường thuộc cơ sở kinh doanh dịch vụ karaoke, vũ trường và nhà có công năng sử dụng tương tự; nhà hát; rạp chiếu phim; bệnh viện; nhà dưỡng lão** | **Từ 50 người trên 1 tầng trở lên** |
| 3 | Nhà để xe ô tô, xe máy dạng kín (bao gồm cả nhà để xe độc lập và trong nhà có chức năng khác) | Tổng diện tích sàn từ 18 000 m² trở lên |
| 4 | Nhà sản xuất | Tổng diện tích sàn từ 18 000 m² trở lên và có từ 300 người trên 1 tầng trở lên |
| 5 | Hầm giao thông đường bộ (hầm đường ô tô) | Chiều dài từ 500 m trở lên |
| 6 | Nhà ga hành khách thuộc cảng hàng không; nhà ga hành khách, đề-pô (depot) đường sắt; nhà ga hành khách, đề-pô (depot) đường sắt đô thị | Không phụ thuộc quy mô |

- `[C9]` Mức âm giảm theo 20·lg khoảng cách, cộng năng lượng nhiều nguồn: vật lý âm học (nguồn điểm, trường tự do), không phải điều khoản tiêu chuẩn.
- `[C10]` Ồn nền — NFPA 72:2002, Bảng A.7.4.2 (phụ lục tham khảo), theo bản in lại trong sổ tay Tyco: https://audio.manualsonline.com/manuals/mfg/tyco/579769.html?p=44 (xem 25/12/2026). THAM KHẢO, không phải quy chuẩn Việt Nam; bản NFPA 72 mới có đổi trị số.
- `[C11]` TCVN 7568-14:2025, 5.10.4 — "5.10.4 Hộp nút ấn báo cháy phải được lắp đặt ở chiều cao (1,4 ± 0,2) m tính từ mặt đường đi lại và có một không gian trống dạng nửa hình cầu bán kính 0,6 m xung quanh mặt trước của hộp nút ấn báo cháy." — nguồn: `[7568:511]`.

## 10. Đối chiếu Excel tham khảo
Không file nào trong 16 file tham khảo tính mức âm (`00_QUAN_LY_DU_AN/khao_sat/C4_dien_bao_chay.md` mục 6). Hai chỗ hay làm sai: lấy 65 dBA của còi áp cho loa; coi 75 dBA của loa là mức phải có ở mọi điểm, trong khi H.4 nói ở cách loa 3 m.
