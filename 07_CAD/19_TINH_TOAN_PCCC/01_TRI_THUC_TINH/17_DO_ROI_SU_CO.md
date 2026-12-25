# 17 — Độ rọi đèn chiếu sáng sự cố, biển chỉ dẫn thoát nạn (TCVN 13456:2022)

File này là nội dung nút **?** của hạng mục 17 trong bảng "Tính toán PCCC", nguồn công thức + căn cứ của mã `17_DO_ROI_SU_CO/cad/*.cs` và nguồn ca thử
`04_KIEM_THU_TINH/Thu17_DoRoi.cs` (mục 7). Trị số tiêu chuẩn: `03_DU_LIEU_TINH/do_roi.json` (mỗi khoá có `nguon` file:dòng và `nguyen_van`).
Trích dẫn ngắn: `[13456:n]` = `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md` dòng n. `[Cx]` = căn cứ mục 9.

---

## 1. Dùng khi nào
- Nhà, công trình phải có chiếu sáng sự cố và chỉ dẫn thoát nạn theo TCVN 13456 `[C1]`. Vị trí phải có đèn: `[C2]`.
- Ra: độ rọi trên sàn từng phòng, chỗ thiếu, đèn cần thêm, bề cao biển exit, bảng trên bản vẽ, bản đồ màu, thuyết minh.
- Không thay cho việc soát vị trí bắt buộc: chỗ chuyển hướng, nút giao, chỗ đổi cao độ, cửa thoát nạn phải có đèn kể cả khi độ rọi đã đủ `[C2]`.

## 2. Cách dùng trong AutoCAD
1. Gõ `PCCC_TT_DOROI` (hoặc `PCCC_TINHTOAN` → **17 · Độ rọi đèn sự cố, exit** → **Quét**), quét vùng mặt bằng.
   Đọc phòng, cửa, tường, block `DEN_SUCO`, `DEN_EXIT`, phương tiện PCCC, kể cả block lạ đã gán mã bằng `PCCC_GAN`. Đèn nằm trong block khác thì chèn riêng một bản của block đèn ra ngoài, gán mã rồi xoá: mã theo tên block.
   Block trên layer tắt hoặc đóng băng không đếm. Chỗ nào chưa tính được hoặc đọc chưa chắc thì báo ở "Lưu ý", và kết luận không thể là ĐẠT chừng nào còn chỗ đó. Câu chỉ để biết (bàn ghế không chắn sáng, đèn vẽ chồng) thì không kéo kết luận xuống.
2. Lưới **đèn**: nhập thông số theo catalogue, ở **chế độ sự cố** (không phải lúc có điện). Cột "Mẫu đèn" có sẵn một số mẫu tra từ trang của hãng (nguồn, ngày xem hiện khi rê chuột): chọn mẫu thì điền Φ, β và thời gian sáng, ô hãng không công bố để trống; đèn khác mẫu thì gõ tay. Máy nhớ mẫu đã chọn cho lần quét sau. Thông số chọn MỘT trong ba cách:
   bảng cường độ theo góc (đúng nhất) · cường độ I0 và góc chùm β · quang thông Φ và góc chùm β. Có nhiều cách thì lấy theo thứ tự đó.
3. Lưới **phòng**: soát cột Loại (máy chọn theo tên, hình dạng, khoảng cách tới lối ra) và bề rộng hành lang; sửa được từng phòng. Cột Loại ghi "Chưa rõ" thì phải chọn: máy chưa biết chỗ đó là giếng hay chỗ người đi.
4. **Đề xuất đèn**: plugin thêm đèn vào chỗ thiếu tới khi đạt, bỏ đèn thừa rồi dời đèn cho sáng đều. Phòng chưa đủ đèn mà lý do bỏ gộp hai loại chỗ ("thang máy, buồng thang", "ô hẹp, buồng đệm") thì máy không đặt đèn, vì có thể là giếng: chọn Loại phòng (loại nào cũng được, kể cả "Khoảng trống") rồi đề xuất lại. Đèn đề xuất chưa nằm trên bản vẽ tới khi bấm vẽ; soát vị trí trước (dầm, miệng gió, cửa).
5. **Vẽ** (`PCCC_TT_DOROI_VE`) · **Thuyết minh** (HTML, in ra PDF). Vẽ lại thì thay bản đồ, bảng cũ của đúng các mặt bằng đang quét; Enter giữ chỗ cũ, bấm điểm thì dời chú giải và bảng tới đó.
   Đèn đề xuất đã vẽ mà dời hoặc chép thêm thì phải quét lại trước khi vẽ: plugin từ chối vẽ để không xoá đèn đã sửa. Thuyết minh cũng vậy, kể cả khi đèn đã vẽ bị xoá bớt. Lệnh nào dừng giữa chừng thì lý do hiện màu đỏ ở đầu trang, tới khi sửa số hoặc bấm đề xuất.
Quét lại cùng bản vẽ: thông số đèn, tham số, loại phòng và bề rộng sửa tay giữ nguyên; đèn đề xuất cũ bị bỏ vì đèn đã vẽ nay đếm theo bản vẽ. Bản vẽ khác thì bắt đầu lại, có báo ở "Lưu ý".

## 3. Số liệu vào
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Căn cứ |
|---|---|---|---|---|---|---|
| `DR_DEN` | Bảng loại đèn (một dòng một mã) | — | — | bản vẽ | — | — |
| `DR_DEN_PHI` | Quang thông chế độ sự cố | Φ | lm | catalogue | không có | — |
| `DR_DEN_BETA` | Góc chùm: góc giữa hai phía mà cường độ còn một nửa | β | ° | catalogue | không có | — |
| `DR_DEN_I0` | Cường độ ngay dưới đèn, chế độ sự cố | I0 | cd | catalogue | không có | — |
| `DR_DEN_BANG` | Bảng cường độ theo góc, vd `0:120; 30:100; 60:40` (góc từ phương thẳng đứng : cd) | I(θ) | cd | catalogue | không có | — |
| `DR_DEN_CAO` | Cao lắp đèn so với sàn | H | m | nhập | 2,5 (quy ước) | `[C6]` |
| `DR_PHONG` | Bảng phòng | — | — | bản vẽ | — | `[C2]` |
| `DR_PHONG_LOAI` | Loại phòng: đường thoát nạn, khoảng trống, chỗ đặt phương tiện PCCC, không cần | — | — | máy chọn | — | `[C2]` |
| `DR_PHONG_RONG` | Bề rộng đường thoát nạn (trống = đo từ bản vẽ) | W | m | bản vẽ | — | `[C3]` |
| `DR_MF` | Hệ số duy trì (quy ước, chưa tra được trị số trong TCVN 13456) | MF | — | nhập | 0,8 | — |
| `DR_BUOC` | Bước điểm tính (quy ước) | — | m | nhập | 0,25 | — |
| `DR_RONG_HON` | Cách xét đường thoát nạn rộng hơn 2 m: chia dải, hoặc như khoảng trống | — | — | chọn | chia dải rộng không quá 2 m | `[C14]` |
| `DR_PIN` | Thời gian sáng khi mất điện, số nhỏ hơn giữa đèn và biển | t | min | catalogue; chưa gõ thì lấy số ngắn nhất của các mẫu đèn đang có trên bản vẽ | trống | `[C8]` |
| `DR_BIEN_Z` | Hằng số Z của biển | Z | — | chọn | 200 (chiếu sáng từ bên trong) | `[C9]` |
| `DR_BIEN_H` | Bề cao biển đã chọn | h_biển | mm | catalogue | trống | `[C9]` |
| `DR_BIEN_CAO` | Cao độ lắp biển | — | m | nhập | trống | `[C10]` |

## 4. Công thức từng bước
### Bước 1 — Cường độ sáng của đèn
- Có bảng của hãng: nội suy thẳng giữa hai góc; quá góc cuối coi như không có sáng, và CẢNH BÁO nếu bảng dừng trước 90° khi cường độ chưa về 0.
- Không có bảng: `I(θ) = I0·cos^m θ`, `m = −ln 2 / ln cos(β/2)`. β = 120° ⇒ m = 1.
- Chỉ có quang thông: `I0 = (m + 1)·Φ / (2π)` (cd). Coi mọi ánh sáng đều chiếu xuống dưới; đèn có phần hắt lên trần thì I0 bị tính cao, dùng I0 hoặc bảng của hãng.
Mô hình vật lý, không phải trị số tiêu chuẩn. Đèn coi như chiếu thẳng xuống, sáng đều quanh trục đứng.

### Bước 2 — Độ rọi tại một điểm trên sàn
`E = Σ I(θ)·cos θ·MF / D²`, `D² = H² + d²`, `cos θ = H / D` (lux; d là khoảng cách ngang từ chân đèn tới điểm, m).
Chỉ cộng đèn nhìn thấy điểm đó: tia qua tường, cửa thì bỏ (cửa coi như đóng); bậc thang, tam cấp là sàn, ánh sáng đi qua, còn vách giữa hai vế thang vẫn chắn.
Tường không tô hatch đứng sát bậc thang vẫn là tường: khối ở ngay ngoài đầu vế, khối kề bậc chỉ được coi là bậc khi dày bằng bậc (lệch không quá 2 cm) và không ngăn hai vùng phòng; có khối như vậy thì "Lưu ý" ghi số khối và toạ độ, kết luận là CẢNH BÁO: khối nào là tường thì tô hatch rồi quét lại (vùng máy tự nhận có thể đã gộp hai phòng qua khối đó). Không kể ánh sáng phản xạ, nên kết quả thiên an toàn.

### Bước 3 — Các điểm phải xét
- **Đường thoát nạn** `[C3]`: dựng tim đường từ hình phòng, chấm điểm dọc tim; dải giữa rộng W/2, chấm cả hai mép dải. Hai đầu đường có thêm điểm sát tường để bắt chỗ tối nhất; các điểm thêm này không vào số trung bình.
  Phần sàn phình ra ngoài mọi nhánh của tim (sảnh bên, đoạn rẽ ngắn hơn bề rộng của nó): xét như khoảng trống `[C4]`, mọi điểm cách ranh từ 0,5 m phải đạt 0,5 lux, và tỉ số 40:1 xét riêng cho phần đó. Góc ngoài của đường chữ L rộng cũng thuộc phần này.
- **Đường thoát nạn rộng hơn 2 m** `[C14]`: chọn ở ô `DR_RONG_HON`, kết quả in rõ đã dùng cách nào.
  Chia dải (mặc định, chặt hơn): chia bề rộng thành các dải bằng nhau không quá 2 m, mỗi dải là một đường riêng có tim và dải giữa của nó; số in ra là của dải thấp nhất, không gộp trung bình các dải.
  Như khoảng trống: xét theo dòng dưới, chỉ đòi 0,5 lux. Đường có nhánh rộng không quá 2 m thì luôn chia dải, vì nhánh đó bắt buộc theo 5.1.2.
  Bề rộng gõ tay khác số đo: số dải theo số gõ, các dải nằm trong phần đo được; ghi chú in cả hai số.
- **Khoảng trống** `[C4]`: mọi điểm lưới cách ranh phòng từ 0,5 m, cộng các điểm trên đường viền lõi (cách ranh đúng 0,5 m, kể cả góc) để bắt chỗ tối nhất; trung bình chỉ lấy điểm lưới.
  Không điểm nào nằm trong thân cột, tường.
- **Chỗ đặt phương tiện PCCC** `[C7]`: điểm sàn ngay dưới từng phương tiện, khi phòng không phải đường thoát nạn hay khoảng trống.

### Bước 4 — Biển chỉ dẫn
`h = L / Z` (m) `[C9]`. L là khoảng cách từ điểm xa nhất của phòng tới biển gần nhất nhìn thấy được. Nơi khói có thể tụ lại: biển nên thấp hơn trần từ 0,5 m, `[C15]`, không dùng biển chiếu sáng từ bên ngoài `[C14]` (chỉ nhắc). Khoảng cách hai biển đo theo lối đi ngắn nhất trong phòng giữa hai biển kề nhau `[C11]`: tiêu chuẩn không nói cách đo, lấy cách cho số lớn hơn. L là đường nhìn nên đo thẳng.

### Bước 5 — Đề xuất đèn
Mỗi lần thêm một đèn vào chỗ được phép bù được nhiều phần thiếu nhất, tới khi đạt cả ba yêu cầu (trung bình, nhỏ nhất, tỉ số); sau đó bớt dần từng đèn, dời các đèn còn lại, chừng nào vẫn đạt. Sau đó giữ số đèn, dời từng đèn tới chỗ làm các điểm tối sáng hơn, để đèn không dồn vào góc hay sát đèn khác; dời đều rồi thì thử bớt đèn lần nữa.
Phòng rất lớn (gara vài nghìn m²) thì phần bớt, dời đèn dừng khi hết 1.000.000 lượt thử chỗ đặt (quy ước), giữ bộ đèn đã đạt và ghi ở "Lưu ý": số đèn có thể bớt thêm được.
Phòng phải thêm đèn thì đèn đề xuất nhắm dư 10 % trên mức tối thiểu của từng điểm (quy ước), vì chỗ khuất hẹp giữa các điểm tính có thể tối hơn số in ra một chút.
Dừng khi không chỗ nào chiếu thêm được vào phần thiếu, hoặc quá 200 đèn một phòng, và nói rõ còn thiếu gì. Mỗi phòng chỉ dựa vào đèn đã có trên bản vẽ nên thứ tự phòng không ảnh hưởng.

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
| Kiểm | Điều kiện đạt | Khi không đạt | Căn cứ |
|---|---|---|---|
| Có đèn sự cố | phòng phải có đèn có ít nhất một đèn | KHÔNG ĐẠT; không đọc được lối ra của phòng ⇒ CẢNH BÁO | `[C2]` |
| Trung bình dọc tim | ≥ 1 lux; in kèm trị nhỏ nhất dọc tim. Đường chia dải: dải nào cũng phải đạt | KHÔNG ĐẠT | `[C3]` `[C14]` |
| Dải giữa rộng W/2 | mọi điểm ≥ 0,5 lux (50 % của mức 1 lux). Đường chia dải: của từng dải | KHÔNG ĐẠT | `[C3]` `[C14]` |
| Mọi điểm vùng lõi khoảng trống | trị nhỏ nhất ≥ 0,5 lux; trung bình chỉ in để tham khảo | KHÔNG ĐẠT; phòng hẹp không còn vùng lõi, đường thoát nạn không dựng được tim ⇒ luôn CẢNH BÁO | `[C4]` `[C14]` |
| Lớn nhất / nhỏ nhất | ≤ 40 | KHÔNG ĐẠT; phòng hẹp không còn vùng lõi, đường không dựng được tim ⇒ CẢNH BÁO; phòng không có chút sáng nào thì không xét | `[C5]` |
| Sàn chỗ đặt phương tiện PCCC | ≥ 5 lux | KHÔNG ĐẠT | `[C7]` |
| Lóa, chỗ sàn ngang | cường độ lớn nhất trong góc 60° – 90° (từ phương thẳng đứng hướng xuống) ≤ Bảng 1 theo H | KHÔNG ĐẠT; bảng cường độ dừng trước 90° ⇒ CẢNH BÁO | `[C6]` `[C14]` |
| Lóa, cầu thang bộ và đường dốc | cường độ lớn nhất ở mọi góc ≤ Bảng 1 theo H | KHÔNG ĐẠT | `[C6]` `[C14]` |
| Thời gian sáng | ≥ 120 min | KHÔNG ĐẠT; chưa nhập, có đèn không theo mẫu nào, hoặc mới có pin của mẫu đèn mà bản vẽ có biển ⇒ CẢNH BÁO | `[C8]` |
| Biển trên đường thoát nạn | có ít nhất một biển | KHÔNG ĐẠT | `[C12]` |
| Biển ở phòng có từ 2 lối ra | số biển trong phòng không ít hơn số lối ra | CẢNH BÁO (có trường hợp miễn) | `[C12]` |
| Biển ở lối vào thang bộ | có biển trong thang hoặc trong 2 m quanh cửa thang (quy ước) | CẢNH BÁO | `[C12]` |
| Từ chỗ xa nhất của đường thoát nạn tới biển gần nhất | ≤ 25 m theo lối đi | CẢNH BÁO (tiêu chuẩn chỉ nói khoảng cách giữa hai biển) | `[C11]` |
| Mẫu đèn hai đầu | mô hình một chùm không đúng | CẢNH BÁO | — |
| Phần chưa tính của lần quét | không còn chỗ chưa tính, đọc chưa chắc | CẢNH BÁO | — |
| Bề cao biển | ≥ L/Z | KHÔNG ĐẠT; chưa nhập ⇒ THÔNG TIN "cần ≥ …" | `[C9]` |
| Khoảng cách hai biển | ≤ 25 m | KHÔNG ĐẠT | `[C11]` |
| Cao độ lắp biển | 2 m đến 2,7 m | thấp hơn: KHÔNG ĐẠT; cao hơn: CẢNH BÁO (được khi lắp trên cửa cao hơn 2,7 m); chưa nhập ⇒ THÔNG TIN | `[C10]` |
| Tầm nhìn tới biển | mọi chỗ thấy ít nhất một biển | CẢNH BÁO | `[C13]` |

## 6. Cách đọc kết quả
- Độ rọi in ra đã làm tròn XUỐNG tới 0,01 lux, tỉ số làm tròn LÊN tới 0,1; chính số đó được đem so với ngưỡng.
- Bảng **ĐỘ RỌI TỪNG PHÒNG**: cột "Đèn thêm" là đèn plugin đề xuất, chưa có trên bản vẽ. Kết quả chỉ đúng khi các đèn đó được lắp; đầu thuyết minh có dòng nhắc.
- Dải giữa thiếu: chỗ giữa hai đèn quá xa. Trung bình thiếu: đèn yếu hoặc ít. Đường rộng hơn 2 m: cột "Rộng" ghi kèm "(2 dải)" hoặc "(như khoảng trống)". Tỉ số vượt 40: đèn lắp thấp, chùm hẹp hoặc đặt thưa.
- Chọn đèn góc chùm rộng thì khoảng cách giữa hai đèn xa hơn, nhưng xem lại phép kiểm lóa.

## 7. Ví dụ tính tay (dùng làm ca thử)
Đèn Φ = 100 lm, β = 120°, H = 2,5 m, MF = 1 (số giả định để thử, không phải số của hãng nào).
- `m = −ln 2 / ln cos 60° = 1`; `I0 = 2·100/(2π) = 31,831 cd`.
- Ngay dưới đèn: `E = 31,831/2,5² = 5,093 lux`. Cách ngang 2,5 m: `D² = 12,5`, `cos θ = 0,7071` ⇒ `E = 31,831·0,7071·0,7071/12,5 = 1,273 lux`.
- Hành lang 10 × 1,5 m, một đèn ở giữa: `E(d) = I0·H²/(H² + d²)²`; trung bình dọc tim `= (2/10)·∫₀⁵ E dd = 0,2·31,831·[5/(2·31,25) + atan(2)/(2·2,5)] = 1,919 lux` ⇒ ĐẠT.
  Mép dải giữa ở đầu hành lang, lùi vào 1 cm (4,99 m; 0,375 m): `D² = 31,2907` ⇒ `E = 31,831·6,25/31,2907² = 0,2032` ⇒ in 0,20 lux < 0,5 ⇒ KHÔNG ĐẠT, phải thêm đèn.
- Đường 10 × 3 m, cùng đèn đó ở giữa, chia hai dải 1,5 m: tim dải cách trục 0,75 m, `a² = 6,25 + 0,75² = 6,8125`; trung bình `= 0,2·31,831·6,25·[5/(2·a²·(a² + 25)) + atan(5/a)/(2·a³)] = 1,678 lux` ⇒ ĐẠT.
  Mép ngoài dải giữa lệch 1,125 m, ở đầu đường: `198,944/(6,25 + 4,99² + 1,125²)² = 0,189 lux` ⇒ KHÔNG ĐẠT.
- Phòng 8 × 8 m, cùng đèn ở giữa: góc lõi cách đèn (3,5; 3,5) m ⇒ `198,944/30,75² = 0,210 lux` < 0,5 ⇒ KHÔNG ĐẠT, dù trung bình vùng lõi trên 0,5.
- Lóa: đèn I0 = 1.800 cd, β = 120°, H = 2,5 m: ở 60° còn `1.800·cos 60° = 900 cd` ≤ 900 ⇒ ĐẠT ở hành lang; ở cầu thang bộ xét cả góc 0° là 1.800 cd ⇒ KHÔNG ĐẠT.
- Biển: L = 25 m, Z = 200 ⇒ `h = 0,125 m = 125 mm`.

## 8. Giới hạn, giả thiết
- **CHƯA ĐỐI CHIẾU BẢN CHÍNH THỨC** của TCVN 13456:2022, đang theo bản chép trên mạng `[C14]`: cách xét đường rộng hơn 2 m; hình A.2, A.3; góc áp dụng Bảng 1; ý không dùng biển chiếu sáng từ bên ngoài ở chỗ khói tụ. Có bản chính thức thì soát lại các điểm này trước.
- 5.1.3 nhắc cả "trung bình" lẫn "mọi điểm", chữ "lỗi" / "lõi" chưa chốt được: plugin so trị nhỏ nhất, là cách an toàn hơn.
- 5.1.2 nói trung bình, hình A.2 (tham khảo) ghi dọc tim không nhỏ hơn 1 lux: plugin kết luận theo trung bình và in kèm trị nhỏ nhất.
- Đường dốc nhận theo tên phòng ("đường dốc", "ram dốc", "dốc xe", "ramp"), thang bộ theo tên phòng. Đường dốc không biết có nằm trên đường thoát nạn không nên chỉ CẢNH BÁO: soát rồi chọn loại phòng. Tên khác thì phép kiểm lóa chỉ xét góc 60° – 90°, có dặn khi đèn vượt ở góc nhỏ hơn.
- Trường hợp miễn của nhà 1 tầng không quá 200 m² có lỗ hở lớn không tự xét: người dùng chọn loại "Không cần".
- 5.1.1 f cho phép chỉ lắp đèn trên đường thoát nạn bên trong gian phòng; plugin xét cả phòng như khoảng trống, dư an toàn.
- 5.1.1 f chỉ nói gian phòng có người làm việc: máy không biết phòng nào không có người nên coi như có; phòng không có người thì chọn "Không cần".
- Khoảng cách tới lối ra đo theo lối đi ngắn nhất trong ranh phòng (vòng qua góc tường), không kể đồ đạc.
- 5.1.2 "50 % giá trị đó" hiểu là 50 % của mức 1 lux, không phải 50 % của trung bình tính được.
- Tường, cửa chắn sáng xét trên mặt bằng. Ô trống không cánh coi như mở tới trần, nên sau ô trống thực tế tối hơn số tính vì có phần tường trên ô.
- Đèn, biển vẽ chồng nhau (cách dưới 5 cm, cùng loại) chỉ đếm một, có báo.
- Công trình đang thi công (QCVN 10 mục 2.2.3) có mức riêng, không nằm trong phép tính này.
- Hành lang cong không dựng được tim: tính như khoảng trống, có báo. Buồng thang tính như sàn phẳng.
- Vùng tự vẽ có vế thang mà không ghi tên: máy chỉ đặt tên "Buồng thang" khi có từ 8 bậc, không có hình hành lang, và bậc choán từ nửa vùng hoặc vùng gọn không quá 25 m² (quy ước). Còn lại giữ tên cũ và nhắc: ghi chữ BUỒNG THANG hay HÀNH LANG vào trong vùng rồi quét lại.
- Vách mỏng, khúc tường ngắn dưới khoảng 0,8 m vẽ đè lên nét bậc có khi không đọc được thành tường: tô hatch thì chắc chắn chắn sáng.
- Đèn lắp nghiêng, đèn chiếu lệch, đèn pha hai mắt: mô hình không đúng, dùng phần mềm của hãng. Mẫu hai đầu có trong danh sách thì tự cảnh báo; gõ tay thông số cho đèn như vậy thì máy không biết.
- Biển tầm thấp, độ chói biển, sơ đồ thoát nạn không nằm trong phép tính này. Ánh sáng của biển exit không được cộng, trừ khi thêm nó thành một dòng đèn có thông số.
- Hệ số duy trì 0,8, bước điểm 0,25 m, cao lắp 2,5 m là quy ước của plugin.

## 9. Căn cứ (trích nguyên văn, trừ `[C14]`)
`[13456:n]` = `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md`, dòng n (câu trích từ kho FP, đã kiểm bản chính; không phải toàn văn điều).

- `[C1]` QCVN 10:2025/BCA 2.2.1 — "Nhà, công trình phải trang bị phương tiện chiếu sáng sự cố và chỉ dẫn thoát nạn theo quy định tại TCVN 13456." — nguồn: `01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn10-2025-den-loa.md` mục 2.2.
- `[C2]` TCVN 13456:2022, 5.1.1 — "Đèn chiếu sáng sự cố phải được lắp đặt ... a) Cầu thang bộ thoát nạn; b) Đường thoát nạn và vị trí chuyển hướng thoát nạn, nút giao của hành lang; c) Vị trí trên đường thoát nạn có thay đổi về cao độ; d) Cửa, lối ra thoát nạn; e) Gara để xe; f) ...; g) Trong phòng đặt trạm biến áp, phòng máy phát điện, phòng kỹ thuật thang máy, gian lánh nạn; h) Trong phòng trực điều khiển chống cháy, phòng bơm chữa cháy và tại các vị trí trang bị phương tiện phòng cháy và chữa cháy khác."; điểm f — "f) Trong gian phòng có người làm việc và khoảng cách từ điểm xa nhất của gian phòng đến lối ra thoát nạn gần nhất lớn hơn 13 m. Trường hợp các gian phòng này có bố trí đường thoát nạn thì có thể chỉ lắp đặt đèn chiếu sáng sự cố tại đường thoát nạn đó;" — nguồn: `[13456:30]`, `[13456:35]`.
- `[C3]` 5.1.2 — "Đối với những đường thoát nạn có chiều rộng đến 2 m, thì độ rọi trung bình theo phương nằm ngang trên mặt sàn dọc theo tâm của đường thoát nạn phải lớn hơn hoặc bằng 1 lux và dải ở giữa với chiều rộng lớn hơn hoặc bằng một nửa chiều rộng của đường thoát nạn phải có được chiếu sáng tối thiểu 50 % giá trị đó" — nguồn: `[13456:45]`.
- `[C4]` 5.1.3 — "Độ rọi trung bình theo phương nằm ngang không được nhỏ hơn 0,5 lux tại mặt sàn tại mọi điểm lỗi của khoảng trống, không bao gồm đường viền 0,5 m theo chu vi khu vực" (chữ "lỗi" theo nguồn, có lẽ là "lõi") — nguồn: `[13456:53]`.
- `[C5]` 5.1.4 — "Tỉ lệ giữa độ rọi lớn nhất và độ rọi nhỏ nhất dọc theo đường tâm của đường thoát nạn và chiếu sáng khoảng trống (chống hoảng loạn) không được lớn hơn 40:1." — nguồn: `[13456:61]`.
- `[C6]` 5.1.5 — "Bảng 1 – Giới hạn gây lóa tạm thời: H < 2,5 → 500; 2,5 ≤ H < 3,0 → 900; 3,0 ≤ H < 3,5 → 1 600; 3,5 ≤ H < 4,0 → 2 500; 4,0 ≤ H < 4,5 → 3 500; 4,5 ≤ H → 5 000 (cd)" (dạng rút gọn; H là cao độ lắp đèn, m) — nguồn: `[13456:67]`.
- `[C7]` 5.1.6 — "Các tủ trung tâm báo cháy, nút ấn báo cháy và các phương tiện chữa cháy phải luôn được chiếu sáng đầy đủ ... và nếu không nằm trên đường thoát nạn hoặc không nằm trong một phạm vi khoảng trống thì phải được chiếu sáng tối thiểu 5 lux tại mặt sàn" — nguồn: `[13456:91]`.
- `[C8]` 4.5 — "Đèn chiếu sáng sự cố và biển báo an toàn có nguồn điện dự phòng phải đảm bảo thời gian hoạt động ổn định liên tục tối thiểu là 120 min khi có sự cố cháy, nổ." — nguồn: `[13456:16]`.
- `[C9]` 5.2.7 — "h – chiều cao nhỏ nhất của biển báo an toàn (m); L – khoảng cách quan sát (m); Z – hằng số, trong đó z bằng 100 cho các biển báo an toàn được chiếu sáng từ bên ngoài và bằng 200 cho các biển báo an toàn chiếu sáng từ bên trong." (dòng công thức h = L/Z: kho FP ghi ở trường giá trị) — nguồn: `[13456:160]`.
- `[C10]` 5.2.8 — "Biển báo an toàn (không bao gồm biển báo an toàn tầm thấp) phải lắp đặt ở độ cao từ 2 m đến 2,7 m so với mặt sàn, hoặc ngay trên cửa nếu cửa có chiều cao lớn hơn 2,7 m." — nguồn: `[13456:167]`.
- `[C11]` 5.2.6 — "Vị trí lắp đặt giữa các biển báo an toàn (không bao gồm biển báo an toàn tầm thấp) phải đảm bảo khoảng cách không lớn hơn 25 m." — nguồn: `[13456:152]`.
- `[C12]` 5.2.1 — "Lắp đặt biển báo chỉ dẫn lối ra thoát nạn ở tất cả các lối ra vào của cầu thang bộ thoát nạn, các đường thoát nạn trên tầng nhà và tất cả các lối ra của gian phòng có từ 02 lối ra thoát nạn trở lên;" — nguồn: `[13456:102]`.
- `[C13]` 5.2.2 — "Lắp đặt biển báo chỉ hướng thoát nạn trên đường thoát nạn, ở trong gian phòng và tất cả các vị trí mà tầm nhìn bị che khuất không thể phát hiện được các lối ra thoát nạn." — nguồn: `[13456:122]`.

- `[C14]` Theo bản chép trên mạng của TCVN 13456:2022 (xem ngày 25/12/2026), **chưa đối chiếu bản chính thức**, diễn đạt lại chứ không phải nguyên văn: chú thích 5.1.2, đường rộng hơn 2 m có thể xem là một số dải rộng 2 m hoặc xử lý như khoảng trống;
  hình A.2 (tham khảo), tim đường không nhỏ hơn 1 lux, dải giữa tối thiểu 0,5 lux; hình A.3 (tham khảo), vùng lùi 0,5 m từ biên tối thiểu 0,5 lux; 5.1.5, đường nằm ngang, gian phòng, chỗ có phương tiện PCCC chỉ xét góc 60° đến 90° từ phương thẳng đứng hướng xuống, đường thoát nạn khác xét mọi góc (đường dốc là cách hiểu của plugin);
  Bảng 1, H là chiều cao lắp đặt tính từ mặt sàn; 5.2.7, `h = L / Z`; 5.2.8, nơi khói có thể tích tụ không được dùng biển chiếu sáng từ bên ngoài.
- `[C15]` 5.2.8 — "Các khu vực không được bảo vệ chống khói khiến khói tích tụ có thể che khuất thì biển báo an toàn nên được gắn thấp hơn trần nhà tối thiểu 0,5 m" — nguồn: `[13456:171]`.

## 10. Đối chiếu Excel tham khảo
Không file nào trong 16 file tham khảo tính lux. Thuyết minh mẫu của đơn vị thiết kế dùng quang thông chế độ thường và phép chia sai (`00_QUAN_LY_DU_AN/khao_sat/C4_dien_bao_chay.md` mục 6): không dùng làm đối chứng.
