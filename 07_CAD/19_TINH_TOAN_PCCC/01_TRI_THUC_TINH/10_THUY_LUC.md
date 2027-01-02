# 10 — Thủy lực chữa cháy bằng nước (sprinkler TCVN 7336:2021 + họng nước QCVN 10:2025)

File này là nội dung nút **?** của hạng mục 10 trong bảng "Tính toán PCCC" (mỗi dòng bảng mục 3 là đích của nút ? một dòng lưới), nguồn công thức + căn cứ của mã
`10_THUY_LUC/cad/*.cs` và nguồn ca thử `04_KIEM_THU_TINH/Thu10_*.cs` (mục 7). Khuôn: `00_MAU_TRI_THUC.md`. Thiết kế: `00_QUAN_LY_DU_AN/KE_HOACH_THUY_LUC.md`.
Bảng số (Bảng 1, 2, 3, B.1, B.2, B.3, H.5, H.6, H.7, Kp, ngưỡng kiểm): `03_DU_LIEU_TINH/thuy_luc_7336.json` — mỗi dòng có `nguon` (file:dòng) và `nguyen_van`.

Trích dẫn ngắn trong file: `[7336:n]` = `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md` dòng n; `[PLH:n]` = `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md`
dòng n; `[4513:n]` = `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md` dòng n; `[KBT:n]` = `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md`
dòng n (QUY TẮC NGƯỜI DÙNG ĐÃ CHỐT, không phải văn bản pháp quy). `[Cx]` = căn cứ mục 9.

---

## 1. Dùng khi nào
- Tính thủy lực hệ thống chữa cháy tự động **sprinkler bằng nước** theo Phụ lục B TCVN 7336:2021 — "Phương pháp tính toán thủy lực ... được quy định trong Phụ lục B" `[C1]`,
  kèm **họng nước chữa cháy trong nhà** (họng vách tường) theo QCVN 10:2025/BCA Phụ lục H khi họng dùng chung hoặc riêng trạm bơm `[C60]`–`[C76]`.
- Ra: áp, lưu lượng từng đầu / nút / đoạn, Q hệ thống so Bảng 1–3 (B.3.1), cột áp và lưu lượng bơm (B.3.8, B.3.9), thể tích bể (B.3.15, B.3.16, H.2.9, H.1.3.3),
  vận tốc (B.1.9), áp lớn nhất (5.1.4, B.3.14, 5.2.23, H.2.6), sơ đồ không gian trục đo (B.1.7, B.1.8) + thuyết minh HTML.
- **Hai chế độ:**
  - **Theo bản vẽ** — quét mạng ống, đầu phun, tủ họng trong AutoCAD, dựng đồ thị, tự chọn vùng tính và đầu chủ đạo, giải mạng (cây / vòng đơn B.2.12 / giải mạng
    toàn cục), nhiều tầng tự nối ống đứng.
  - **Tính nhanh (bảng như web)** — không cần bản vẽ: lưới số liệu như tab Thủy lực của web (`04_BACKEND/shared/src/thuy_luc.ts`, Excel mẫu
    `08_BANG_TINH/thuy_luc/MAU_THUY_LUC_7336.xlsx`), cho số trùng web tới 1e-6 khi tắt "Sửa R4", trừ số mét và Q ngoài nhà (mục 4 bước 13).
- KHÔNG dùng cho: foam, pre-action, drencher chi tiết, kho giá kệ cao > 5,5 m (TCVN 14496), nhóm 4.2 (chỉ có trị số dung dịch chất tạo bọt), ống nhựa (sức cản theo
  hãng — B.2.7), Hazen-Williams (không có trong TCVN 7336). Xem mục 8.

## 2. Cách dùng trong AutoCAD
1. Gõ `PCCC_TINHTOAN` → cửa sổ "Tính toán PCCC" → mục **10 Thủy lực** → chọn **Theo bản vẽ** hoặc **Tính nhanh (bảng như web)**.
2. **Thẻ Tầng** (nhập trong hộp thoại): mỗi dòng một tầng — Tên | Cao sàn | Cao tim ống | Khung | Gốc. Nút **Chọn trên bản vẽ…** (lệnh `PCCC_TT_TANG`) hỏi 2 góc khung
   (Enter = cả bản vẽ) rồi **điểm gốc tầng = CÙNG MỘT giao trục trên mọi mặt bằng tầng** (để các tầng chồng đúng vị trí). Cao tim ống bắt buộc (ô cam khi thiếu).
3. **Quét bản vẽ** (lệnh `PCCC_TT_THUYLUC`, chỉ sáng khi mọi tầng đủ cao sàn, cao tim ống, và có từ 2 tầng thì tầng nào cũng có khung): đọc ModelSpace trong khung từng tầng; nguồn tự chọn, vùng tự động
   (đổi bằng **Nguồn…** `PCCC_TT_NGUON`, **Vùng…** `PCCC_TT_VUNG`, không cần quét lại). Gõ tay `PCCC_TT_THUYLUC` (hoặc trong .scr) thì lệnh hỏi
   7 câu tuần tự; lần quét đầu của bản vẽ hỏi lại từ đầu và ghi đè bảng tầng đã nhập trong cửa sổ.
4. Kiểm **Số quét được** (đầu thẻ có bảng layer, kiểu nét, block máy gặp: cột **Nhận là** cho biết máy đang coi nó là gì; sai hoặc quét ra 0 ống, 0 đầu phun thì chọn lại ở cột đó rồi bấm
   **Nhận và quét lại**; ô cam = máy đoán, chưa dùng), **Tham số** (cột Nguồn: Bản vẽ xanh / Nhập trắng / Mặc định xám / Thiếu cam — ô cam phải nhập, ô đỏ ngoài miền), **Đoạn ống** (sửa DN đoạn
   thiếu), **Ống theo DN** (hàng Bảng B.2), **Về bơm** (đoạn không vẽ trên bản vẽ) → **Tính**.
5. **Kết quả** (bảng NÚT / ĐOẠN / TỔNG tô màu), **3D** (xoay, zoom, nhấp nút/đoạn), **Lưu phương án** (nhiều vùng / nhóm ⇒ bơm lấy max), **Vẽ sơ đồ + bảng**
   (`PCCC_TT_SODOKG`: sơ đồ không gian 2D theo `TL_SD_KIEU`, mặc định trục đo đều 30°/30°, + 4 bảng hồ sơ dạng Table tại điểm chọn), **Thuyết minh** (HTML in ra PDF).
   Đổi tham số, đoạn về bơm hoặc hàng ống B.2 sau khi Tính thì phải **Tính** lại mới lưu phương án, lập thuyết minh được.
6. **Dòng trạng thái** (dưới hàng nút) nói lệnh vừa chạy trên bản vẽ đã làm gì; nền cam = lệnh chưa làm xong (đã huỷ, thiếu điều kiện hoặc lỗi), kèm lý do, số liệu cũ giữ nguyên. Làm việc khác thì câu đó hết hiện.

**Quy ước bản vẽ (plugin đọc được):**
- **Ống**: layer `PCCC_ONG_DN<xx>` (DN lấy từ tên layer) hoặc đúng `PCCC_ONG`; layer khác thì tên phải có một TỪ TRỌN ONG / PIPE / SPRINKLER / SPK (khoá `quet.layer_ong_co` trong JSON).
  Xét trước: tên có từ GIO, DUCT, THAI, XA, DIEN, CAP, LUON, THOAT, TT, SODO (`quet.layer_ong_bo`) ⇒ không phải ống. `PCCC_ONG_<chữ khác DN>` (vd `PCCC_ONG_SPK` của bản vẽ cũ) cũng không
  phải ống ⇒ CẢNH BÁO kèm số nét bị bỏ. Đọc Line, Polyline, Arc (cung tính theo độ dài cung).
- **DN** ưu tiên: sửa tay ở thẻ **Đoạn ống** (chỉ đổi đoạn đó: các đoạn khác giữ cỡ của bản vẽ, trừ đoạn bản vẽ để thiếu cỡ thì lấy theo số vừa nhập; giữ khi quét lại cùng bản vẽ; xoá trống = trả DN của bản vẽ) > XData `dn` (`PCCC_TT_GAN` Dn; gán sau thì bỏ số đang sửa tay của đoạn đó) > tên layer
  hoặc chữ "DN50" cạnh ống (chữ khác layer thì theo chữ + CẢNH BÁO; riêng chữ lẻ lệch layer từ 2 cấp thì giữ layer + CẢNH BÁO) > lan từ ống nối tiếp > Thiếu.
  - Chữ nhận cho ống song song với nó, gần nhất (cỡ layer của ống lệch chữ mỗi cấp thì tính như xa thêm 0,3 m). Cách ống tới 0,6 m (`TL_DS_CHU_DN`): nhận. Tới 0,95 m: chỉ nhận khi quanh chữ không có ống song song khác hợp cỡ. Tới 1,5 m: thêm điều kiện chữ đúng bằng
    cỡ layer của ống. Đổi `TL_DS_CHU_DN` thì hai ngưỡng xa đổi theo cùng tỉ lệ, tối đa 5 m.
    Chữ sát hơn và hợp cỡ hơn với ống của hệ khác (hoặc nét đã chọn bỏ) so với ống của mạng: là chữ của ống đó, không dùng + CẢNH BÁO; cách đều cũng vậy. Nét nằm trùng ngay trên ống của mạng thì không tính.
    Chữ cách đều nhiều ống của mạng: loại ống mà dãy của nó đã có chữ khác cỡ. Còn đúng một ống thì lấy cho ống đó, kèm CẢNH BÁO nếu ống bị loại ghi cỡ lớn hơn. Còn lại (không còn ống nào, còn từ hai ống,
    hoặc chữ lớn hơn cỡ đã ghi ở ống bị loại) thì không dùng + CẢNH BÁO. Chữ nhỏ kẹp giữa hai quãng lớn hơn từ 2 cấp của cùng một ống: coi là chữ của ống khác, bỏ + CẢNH BÁO.
  - Cỡ đọc từ chữ lan dọc dãy ống cùng kiểu nét (layer, màu, bề rộng): qua co, qua nhánh rẽ, tê và đầu phun khi ống đi thẳng. Dừng ở đoạn đã có chữ hoặc XData; ở nút có nhánh rẽ cỡ lớn hơn;
    khi đổi kiểu nét; ở góc sang nhánh cuối có nhánh song song ghi cỡ nhỏ hơn (không có nhánh nào để so thì vẫn lan + CẢNH BÁO).
    Cỡ ghi ở nhánh cuối không lan ngược qua góc khi ống chính, hoặc ống song song cùng kiểu nét với nó, đã ghi cỡ lớn hơn; ống chính vẽ chung polyline với nhánh mà không ghi cỡ thì vẫn lan + CẢNH BÁO.
    Cách đều hai chữ khác cỡ ⇒ tạm lấy cỡ nhỏ + CẢNH BÁO. Đoạn vẫn chưa có DN thì lấy theo ống nối tiếp dù khác kiểu nét, rồi theo cỡ của quá nửa số ống cùng kiểu nét + CẢNH BÁO.
    Cỡ do lan là ĐOÁN (tô cam ở thẻ Đoạn ống): kiểm lại, nhất là ống sau tê.
- **Đầu phun**: block mã `SPR_DAU_*` của thư viện TKPCCC, hoặc tên block có SPRINKLER / SPRINKLE / DAU PHUN / DAUPHUN / SPR.
- **K đầu phun** (người dùng chốt 18/12: "K lấy theo block (thuộc tính) HOẶC ghi chú; không có thì mặc định K 5,6 + cảnh báo"), thứ tự ưu tiên:
  1. Sửa tay ở thẻ **Đầu phun (K)** (`TL_SUA_K`); 2. XData `k` (`PCCC_TT_GAN` K hoặc nút "Ghi K đã sửa vào bản vẽ"). Block lạ được gán K thì lần quét sau tính là đầu phun; tủ họng, ống đứng,
     thiết bị khác của thư viện không nhận K;
  3. thuộc tính block K / K_FACTOR / HE_SO_K / K_GPM ("5,6gpm", "80lpm", "K80"), hoặc thuộc tính khác có giá trị là nhãn K;
  4. **nhãn chữ sát đầu**: chữ bắt đầu bằng "K" / "K-FACTOR" + số, đuôi sau đó tối đa 20 ký tự ("K80", "K=5,6", "K 5.6 gpm", "K80 68°C"), MÉP CHỮ cách tâm đầu ≤ 1 m, cùng tầng — mỗi nhãn gán cho MỘT
     đầu gần nhất (chữ dài nằm giữa hai đầu: hơi ưu tiên đầu phía điểm chèn). Nhãn cách mọi đầu > 1 m mà còn đầu không ghi K ⇒ cảnh báo kèm số nhãn;
  5. **tên block** có cụm K ("SPRINKLER-K80-DOWN", "DAU PHUN K5.6");
  6. **ghi chú chung**: chữ (DText / MText, trong hay ngoài khung tầng) có "sprinkler" / "SPK" / "đầu phun" và cụm K ("Đầu phun sprinkler K=5,6",
     "K115 SPRINKLER", "SPRINKLER K-FACTOR 5.6", "HỆ SỐ K ĐẦU PHUN = 5,6") — chỉ khi cả bản vẽ ghi MỘT giá trị K; nhiều giá trị khác nhau ⇒ cảnh báo, gán theo nhóm block ở thẻ Đầu phun (K);
  7. không có ⇒ `TL_K` (mặc định 5,6 gpm/psi^0,5) + CẢNH BÁO K11.
  Đơn vị: có "gpm" / "lpm" / "l/min" / "l/(min·bar^0,5)" / "lít/phút" / "l/(s·MPa^0,5)" ngay sau số (có hay không có dấu ngoặc) thì theo đó; số < 2 ghi "l/(s·MPa^0,5)" là K của B.2.2.
  Gõ tay còn nhận "TCVN", "TCVN B.2.2", "TCVN 7336" = K của B.2.2 (trên bản vẽ, "TCVN …" sau số là tên tiêu chuẩn, không phải đơn vị); gõ tay mà đơn vị khác các chữ này ⇒ từ chối.
  Không ghi đơn vị ("K80", thuộc tính "80"): < 2 ⇒ dạng TCVN B.2.2, 2…< 30 ⇒ gpm/psi^0,5, ≥ 30 ⇒ l/(min·bar^0,5). Số trần gõ ở ô K thì theo đơn vị đang chọn (`TL_K_DV`), gõ ở `PCCC_TT_GAN` là dạng lõi.
  Một K ghi hai hệ đơn vị ("K=8.0 (K115)", "K5.6 (K80)") là một K, lấy số nhỏ hơn (áp cần cao hơn). K đổi ra dạng lõi phải nằm trong [1; 30] l/(s·MPa^0,5) (quy ước plugin, để chặn nhầm đơn vị):
  ngoài miền thì chữ trên bản vẽ không coi là K, ô nhập tô đỏ và không cho tính. Số NGUYÊN trần < 8 ("K1", "K2") trên bản vẽ
  không coi là K (thường là tên phòng / mã; K catalogue nhỏ hơn 8 gpm đều có phần lẻ: 2,8 · 4,2 · 5,6). K đọc từ chữ (bước 4–6) là ĐOÁN: thẻ Đầu phun (K)
  tô cam, thuyết minh ghi nguồn K của đầu chủ đạo, K11 CẢNH BÁO; kiểm catalogue rồi nhập K ở thẻ Đầu phun (K) thì hết.
- **Tủ họng**: block mã `HVT_TU` hoặc tên có HVT / TU CHUA CHAY / HONG NUOC / TU PCCC; gắn vào ống trong `TL_DS_HONG`.
- **Ống đứng**: vẽ đường tròn trên layer `PCCC_TT_ONGDUNG` tại tâm ống đứng ở MỖI mặt bằng tầng + chữ tên (vd `OD1`) cùng layer trong 1 m; thiếu tên thì khớp theo
  vị trí tương đối với gốc tầng ≤ 0,5 m (`TL_DS_ONG_DUNG`). Cùng tên ở hai tầng kề ⇒ một đoạn đứng dài = chênh cao tim ống.
  Tầng có đầu phun mà thiếu ký hiệu: máy tự nối ống đứng từ đầu ống hở của tầng đó tới nguồn hoặc ống đứng gần nhất của mạng chính (≤ 3 m trên mặt bằng) + CẢNH BÁO kèm toạ độ, DN; xa hơn thì
  báo tầng chưa có đường cấp. DN sửa tay của ống đứng tự nối bị bỏ + CẢNH BÁO khi quét lại với bảng tầng đã đổi số tầng, khung hoặc gốc.
- **Cao độ**: z ống = cao sàn tầng + cao tim ống (thẻ Tầng); đoạn khác cao gán `PCCC_TT_GAN` Caodo (m so với SÀN). Tầng có đường nóc (`PCCC_TT_MAI`) thì theo mái thay cho cao tim ống
  của thẻ Tầng (khác nhau thì CẢNH BÁO): bề rộng = từ nóc tới đầu phun xa nhất; theo kèo = dốc đều từ cao nóc xuống cao mái hiên; giật cấp = từng cấp ngang, nối bằng đoạn đứng (chỉ có một
  cấp thì mọi ống ở cao mái hiên + CẢNH BÁO). Ống từ DN65 chạy theo chiều dốc nằm ngang ở chỗ thấp nhất của nó, trừ khi có đầu phun gắn thẳng vào. Ống có cao độ riêng giữ nguyên. Chưa ghi
  cao nóc thì lấy độ dốc 15 % (các số 15 %, DN65 là quy ước plugin). **Quy ước Z**: XData `z` (ống và đầu phun)
  LUÔN là cao độ SO VỚI SÀN tầng. Z thật của đối tượng (Position.Z / toạ độ đỉnh) mặc định cũng so với sàn; bản vẽ 3D ghi cao độ tuyệt đối ⇒ đặt `TL_Z_THAT` = Tuyệt đối
  (chỉ áp cho Z thật, không áp cho XData `z`; plugin cảnh báo khi Z thật ≥ 0,5 chiều cao tầng mà chưa đổi, cho cả ống và đầu phun).
- **Ống cắt nhau** cùng cao độ được nối thành tê chữ thập (`TL_NOI_GIAO` = Có); khác cao độ thì không nối.
- **Nguồn sprinkler** = cụm van (`SPR_VAN_BD`, `SPR_CTDC`) chạm mạng; không có ⇒ một đầu ống hở của mạng có nhiều đầu phun nhất, xét lần lượt: (1) gần chữ chỉ chỗ bơm cấp vào (≤ 10 m; các đầu còn lại như nhau thì lấy đầu gần chữ nhất, đầu kia coi là ống xả cặn hoặc ống cụt); (2) có ký hiệu ống đứng chắc chắn (cách ≤ 5 m đường ống); (3) cỡ ống lớn nhất theo bản vẽ (số DN sửa tay không dời nguồn; chỗ bản vẽ không cho biết cỡ mới theo số nhập); (4) có ký hiệu ống đứng do máy đoán, chỉ để phân xử giữa các đầu cùng cỡ, và cỡ tại đầu đó không phải cỡ đoán; (5) chỗ thấp hơn.
  Khi có ký hiệu do máy đoán, trong các đầu cùng cỡ thì đuôi ống vẽ dư (đầu hở không ký hiệu, cách tê hoặc đầu phun ≤ 0,5 m ống) xếp sau cùng.
  CẢNH BÁO kèm toạ độ khi bỏ một đầu hở: đầu có ký hiệu do máy đoán mà đầu khác cỡ lớn hơn hoặc rõ hơn (nguồn có ký hiệu chắc chắn thì không báo); đuôi ống vẽ dư nhường cho ký hiệu do máy đoán; đầu của họng tiếp nước xe chữa cháy (chỉ còn đầu này thì tạm lấy); đầu như nguồn nhưng xa chữ chỉ chỗ bơm hơn (là trục cấp thứ hai thì bấm **Nguồn…** chỉ cả hai chỗ).
  Đúng hai đầu như nhau mà không có chữ chỉ chỗ bơm phân xử, cùng có ký hiệu chắc chắn hoặc chạy sát song song (≤ 1 m) ⇒ lấy cả hai làm hai trục cấp + CẢNH BÁO. Còn lại nhiều chỗ như nhau ⇒ tạm lấy một chỗ + CẢNH BÁO, chọn lại bằng **Nguồn…** (van báo động và công tắc dòng chảy cách nhau ≤ 3 m tính là một chỗ). Nhiều cụm trên cùng mạng: van báo động trước công tắc dòng chảy (công tắc đặt sau van, lấy nó làm nguồn thì sót đoạn ống từ van tới nó), rồi chỗ thấp hơn. **Nguồn mạch họng riêng**: hỏi riêng (chỉ dùng cho
  tủ ở phần mạng không nối nguồn sprinkler). Mạch không nối tới nguồn họng đã bấm (vẽ hở ống, bấm lệch), hoặc nhiều mạch rời nhau mà chưa bấm nguồn, thì plugin lấy nguồn ở đầu ống hở của mạch đó
  và CẢNH BÁO kèm toạ độ: đoạn từ chỗ hở về bơm không được tính nên PB thấp hơn thật, phải nối lại ống hoặc chọn lại nguồn.
- **Ống nối ngoài bản vẽ** (ống góp, trục từ trạm bơm, ống hút): nhập ở thẻ **Về bơm** (DN, L, cả Q, hút) + `TL_VE_BOM_SO_TRUC` ("đếm số trục, không đoán" [KBT:24]).
- **Nhiều phương án** (vùng khác nhóm, khu cao hơn): Tính → **Lưu phương án** → đổi nhóm / vùng → Tính lại; bảng PHƯƠNG ÁN lấy max Qbom, max PB [KBT:58].

## 3. Số liệu vào
Nguồn: **Bản vẽ** (quét) · **Nhập** · **Mặc định** (ghi căn cứ) · **Tinh** (tra bảng; sửa được ⇒ Nhập) · **Thiếu** (bắt buộc, không cho tính). "CNNV" = CHƯA CÓ NGUYÊN VĂN.
Miền (quy ước plugin, ô ngoài miền tô đỏ): cao độ −50…300 m · chiều cao phòng / xếp / tia 0…60 m · chiều dài, dung sai 0…2 000 m · áp 0…2,5 MPa · lưu lượng 0…500 l/s ·
i 0…1 l/(s·m²) · diện tích 0…10 000 m² · K dạng lõi 1…30 · DN 15…350 · góc 0…90° · hệ số 0…10. Số nhập kiểu Việt Nam: "3,5" = 3,5; "1.200" = 1200. Ô đỏ ở bất kỳ thẻ nào cũng chặn nút Tính.
K "dạng lõi" = q = K·√P (l/(s·MPa^0,5)) = 10 × K của B.2.2.

### 3.1 Chế độ theo bản vẽ — tham số (mã `TL_*`)
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Miền | Căn cứ |
|---|---|---|---|---|---|---|---|
| TL_NHOM | Nhóm nguy cơ phát sinh cháy | — | — | Nhập (chọn 1 · 2 · 3 · 4.1 · 5 · 6 · 7) | Thiếu | danh sách | Phụ lục A `[C5]`; "phòng KHO trong cơ sở nhóm 1 lấy theo nhóm 2" (PL A CT3 `[C14]`); 4.2 ngoài đợt 1 (chỉ trị số bọt) |
| TL_HE_SO_PLA | Tải trọng cháy nhóm 2 | — | — | Nhập | "Không" (×1); "> 1400 MJ/m²" ×1,5; "> 2200 MJ/m²" ×2,5 — nhân vào i, Q | hệ số | PL A CT4 `[C15]` (JSON `pla_ct4`) |
| TL_CAO_PHONG | Chiều cao phòng | H | m | Nhập | rỗng = dưới 10 m (Bảng 1) | 0…60 | Bảng 1 CT4 `[C6]`: H < 10 ⇒ Bảng 1; 10 ≤ H ≤ 20 ⇒ Bảng 3 (nhóm 1–4.1); > 20 ⇒ nhập tay i, Q, S; nhóm 5–7 H > 10 ⇒ ×(1 + 0,1 mỗi 2 m) `[C10]` |
| TL_CAO_XEP | Chiều cao sắp xếp hàng | h_x | m | Nhập | Thiếu khi nhóm 5–7 | 0…60 (> 5,5 ⇒ lỗi) | Bảng 2 `[C9]`, CT5 `[C11]` |
| TL_I | Cường độ phun tối thiểu | i | l/(s·m²) | Tinh | tra Bảng 1/2/3 theo nhóm, H, h_x (× hệ số CT3 / PL A CT4) | 0…1 | Bảng 1 `[C5]`, Bảng 2 `[C9]`, Bảng 3 `[C12]` |
| TL_QMIN | Lưu lượng tối thiểu | Q_H | l/s | Tinh | như TL_I | 0…500 | Bảng 1, 2, 3; B.3.1 `[C30]` |
| TL_SMIN | Diện tích tính toán tối thiểu | S | m² | Tinh | Bảng 1 / Bảng 3 | 0…10 000 | Bảng 1 `[C5]`, Bảng 3 `[C12]` |
| TL_T | Thời gian phun tối thiểu | t | min | Tinh | Bảng 1; nhóm 7 "(10-25)⁽²⁾" ⇒ Thiếu (nhập) | 0…600 | Bảng 1 + CT1(2) `[C5]`, B.3.15 `[C46]` |
| TL_L_MAX | Khoảng cách tối đa giữa các đầu | L_max | m | Tinh | Bảng 1 (4 hoặc 3 m) | 0…2 000 | Bảng 1 `[C5]` |
| TL_CT5 | Giảm Q theo Stt/S khi vùng gồm mọi đầu | — | — | Nhập | "Có" | Có / Không | Bảng 1 CT5 `[C7]`, Bảng 3 CT4 `[C13]` ("có thể giảm") |
| TL_STT_THUC | Diện tích thực khu vực được bảo vệ (khi nhỏ hơn S) | S_tt | m² | Nhập | rỗng = theo vùng tính | 1…10 000 | Bảng 1 CT5 `[C7]`: giảm Q theo S_tt/S; không nhỏ hơn S ⇒ bỏ qua + cảnh báo |
| TL_K | K đầu phun không ghi K | K | theo TL_K_DV | Mặc định | 5,6 gpm/psi^0,5 (bản vẽ). Chế độ tính nhanh mặc định 8 gpm như web (`TS_K`) — HAI mặc định khác nhau. Gõ kèm đơn vị được ("80lpm") | 1…30 (dạng lõi) | B.2.2 "được lấy từ tài liệu kỹ thuật" `[C20]` ⇒ luôn CẢNH BÁO K11 kiểm catalogue |
| TL_K_DV | Đơn vị K | — | — | Nhập | gpm/psi^0,5 | gpm/psi^0,5 · l/(min·bar^0,5) · TCVN B.2.2 · l/(s·MPa^0,5) | đổi đơn vị mục 4 bước 1 (định nghĩa đơn vị, không phải điều khoản) |
| TL_Q1 | Lưu lượng đầu chủ đạo | q1 | l/s | Tinh | rỗng = Ω·i (q1min [KBT:14]) | 0…500 | B.2.2 `[C20]`; quy tắc 05/11 [KBT:14] |
| TL_CHENH_DAU | Độ lớn chênh cao tấm phun – tim ống | \|Δz_đ\| | m | Mặc định | 0; dấu theo hướng đầu: xuống −, lên +, ngang 0 | 0…2 000 | B.1.9 gạch 1 "cao độ của đầu phun" `[C18]` |
| TL_P_MIN_HANG | Áp tối thiểu theo hãng | P_min | MPa | Mặc định | 0,05 (catalogue / tập huấn C07 — CNNV trong TCVN) | 0…2,5 | B.1.9 gạch 4 "phù hợp với thông số theo tài liệu kỹ thuật của nhà sản xuất" `[C18]`; K7 |
| TL_OMEGA_MAX | Diện tích tối đa một đầu | Ω_max | m² | Mặc định | 12 (nhóm 1–3) / 9 (4.1–7) — quy tắc người dùng 05/11, tập huấn C07; CNNV trong TCVN | 0…10 000 | [KBT:13]; K4 |
| TL_VUNG | Cách chọn vùng tính | — | — | Bản vẽ (chỉ đọc) | Tự động (thứ tự C07) | Tudong / Dagiac / Chon | mục 4 bước 2; [KBT:23, 60] |
| TL_LOAI_ONG | Loại ống | — | — | Mặc định | "Đường ống thép dẫn khí và nước" (như lõi web); + "Ống thép hàn điện". DN không có ở loại đã chọn ⇒ hàng mặc định loại kia + CẢNH BÁO | danh sách | Bảng B.2 `[C25]` |
| TL_PP_TON_THAT | Công thức tổn thất | — | — | Mặc định | "Q²·L/(100·K_T) — Bảng B.2"; + "A·Q²·L/100 — Bảng B.1" | danh sách | B.2.5 `[C21]`, B.3.11 `[C43]` |
| TL_DO_NHAM | Độ nhám Bảng B.1 | — | — | Mặc định | "lớn nhất"; + "vừa", "nhỏ nhất" (ô "-" ở DN100–150 nhám nhỏ nhất ⇒ lỗi) | danh sách | Bảng B.1 `[C24]` |
| TL_CUC_BO | Tổn thất cục bộ | P_CB | — | Mặc định | "20 % dọc đường (B.3.13)"; + "Chi tiết (B.3.12)" | danh sách | B.3.13 `[C45]`, B.3.12 `[C44]` |
| TL_PP_VONG | Cách tính mạng vòng | — | — | Mặc định | "½ Q mỗi nửa cho mọi cấu hình vòng (B.2.12, quy ước [KBT:22] mở rộng)" (người dùng chốt 18/12); + "Giải mạng mọi trường hợp (phân lưu thật)" để so sánh | danh sách | B.2.12 `[C29]`; mục 4 bước 7 (ba dạng giải) |
| TL_P_CB1 | Tổng tổn thất cục bộ phụ kiện | ΣP_CB1 | MPa | Nhập | Thiếu khi TL_CUC_BO = Chi tiết | 0…2,5 | B.3.9 `[C41]`. Nhập MPa; hệ số catalogue theo m cột nước thì nhập m/100 |
| TL_P_CB2 | Tổn thất cục bộ bộ điều khiển (van báo động, van cổng) | P_CB2 | MPa | Nhập | Thiếu khi Chi tiết | 0…2,5 | B.3.12 `[C44]`: công thức B.3.12 cho kết quả **m** ⇒ nhập **MPa = m/100**; ξ lấy từ tài liệu kỹ thuật |
| TL_Z_BOM | Cao độ trục bơm so với ±0,000 | z_B | m | Mặc định | = cao độ sàn THẤP NHẤT đã quét, sửa cao sàn ở thẻ Tầng thì đổi theo (đã nhập tay thì giữ số nhập); còn mặc định ⇒ CẢNH BÁO "chưa nhập cao độ trục bơm" | −50…300 | B.3.9 "Z = H/100" `[C41]` |
| TL_Z_NUOC | Mực nước thấp nhất trong bể | z_n | m | Mặc định | = z_B (P_H = 0); còn mặc định ⇒ CẢNH BÁO "chưa nhập mực nước thấp nhất" | −50…300 | B.3.9 P_H `[C41]` |
| TL_NGOAI_DIEN | Thuộc diện cấp nước chữa cháy ngoài nhà | — | — | Mặc định | Không. Có = loại nhà + quy mô có trong Bảng C.1 và KHÔNG được miễn theo 2.3.2 (trụ / bến lấy nước trong 400 m, đủ lưu lượng). Không mà Q_ng > 0 ⇒ Q_ng KHÔNG cộng + CẢNH BÁO; Có mà Q_ng = 0 ⇒ CẢNH BÁO (K18) | Có / Không | 2.3.1 `[C81]`, 2.3.2 `[C82]`, Bảng C.1 `[C83]` (9.3 #12) |
| TL_Q_NGOAI | Lưu lượng chữa cháy ngoài nhà chung bơm | Q_ng | l/s | Mặc định | 0 | 0…500 | Q theo H.1.2 (Bảng H.2–H.4, `qcvn10-2025-phu-luc-h.md:12–90`). CHỈ tính khi TL_NGOAI_DIEN = Có: cộng vào Q bơm, và ống về bơm đánh dấu "cả Q" / "hút" mang thêm Q_ng — suy ra từ H.1.5.3 `[C84]` và B.3.8 `[C40]` (chung bơm; cột áp tuyến ngoài nhà KHÔNG tính, K18) |
| TL_T_NGOAI | Thời gian chữa cháy ngoài nhà | t_ng | h | Mặc định | 3 (JSON `nguong.t_ngoai_nha_h`). Ngoại lệ tự nhập: 2 h — bậc I, II, kết cấu VÀ lớp cách nhiệt từ vật liệu không cháy, có khu vực hạng D và E; 1 h — Q_ng đến 15 l/s (nhà F1–F4), đến 20 l/s (nhà F5), hoặc nhà trẻ, F4.1, F4.3 ở nông thôn, bậc I, II không cháy, không quá 3 tầng, đến 500 m²; kho hở chứa vật liệu từ gỗ: không nhỏ hơn 5 h. K18 nhắc khi t và Q_ng không hợp nhau | 0…72 | H.1.3.3 `[C60]`, `[C85]` |
| TL_VI_TRI_BDK | Vị trí bộ điều khiển (kiểm B.3.14) | — | — | Mặc định | "Tại trạm bơm" (áp sau bơm, thiên an toàn); + "Tại điểm nguồn quét" | danh sách | B.3.14 `[C45b]`; K8 |
| TL_BOM_Q | Q bơm chính chọn | Q_b | l/s | Nhập | rỗng = Q tính làm tròn lên 1 l/s | 0…500 | quy ước plugin theo hồ sơ mẫu của người dùng; nhỏ hơn Q tính ⇒ KHÔNG ĐẠT (K22) |
| TL_BOM_H | H bơm chính chọn | H_b | m | Nhập | rỗng = cột áp tính làm tròn lên bội 5 m | 0…300 | quy ước plugin theo hồ sơ mẫu của người dùng; nhỏ hơn cột áp tính ⇒ KHÔNG ĐẠT (K22) |
| TL_BU_Q | Q bơm bù áp chọn | Q_bù | l/s | Nhập | rỗng = 2 l/s | 0…500 | quy ước plugin theo hồ sơ mẫu của người dùng |
| TL_BU_H | H bơm bù áp chọn | H_bù | m | Nhập | rỗng = H bơm chính + 10 m | 0…300 | quy ước plugin theo hồ sơ mẫu của người dùng |
| TL_BE | Thể tích bể chọn | V_bể | m³ | Nhập | rỗng = thể tích tính làm tròn lên 1 m³ | 0…10 000 | quy ước plugin theo hồ sơ mẫu của người dùng; nhỏ hơn thể tích tính ⇒ KHÔNG ĐẠT (K23) |
| TL_BOM_BU | Có bơm bù áp | — | — | Mặc định | Tự động: hệ có đầu phun thì có; hệ chỉ có họng nước thì trạm 2 bơm, không bình tích áp | Tự động / Có / Không | 5.7.4; 3/12 sơ đồ mẫu |
| TL_BOM_DU_PHONG | Bơm dự phòng | — | — | Mặc định | Động cơ diesel | Động cơ diesel / Động cơ điện | QCVN 10:2025/BCA H.3.1, H.3.2: dự phòng bằng điện thì hai nguồn điện độc lập |
| TL_CHO_BE | Chỗ đặt bể so với bơm | — | — | Mặc định | Tự động = ngang bơm khi z_n > z_B | Tự động / Thấp hơn bơm / Ngang hoặc cao hơn bơm | TCVN 4513:1988 7.13: chỉ mồi nước khi bơm cao hơn mực nước thấp nhất |
| TL_HANG_NHA | Giờ phục hồi bể theo hạng nhà | — | — | Mặc định | Hạng A, B, C (24 h); D, E 36 h; khu dân cư đến 5 000 người, nông nghiệp 72 h (JSON `nguong.gio_phuc_hoi_*`) | danh sách | H.1.3.4 |
| TL_GIO_DAU | Bồn dầu diesel đủ cho bơm chạy | t_dầu | h | Mặc định | 3: ĐỀ XUẤT theo 7/9 công trình mẫu (2 công trình ghi 1 giờ), chưa có nguyên văn | 0,5…72 | TCVN 7336:2021 5.8.18 chỉ giới hạn bồn 500 lít |
| TL_KW_DIESEL | Công suất động cơ diesel | N_d | kW | Nhập | rỗng = không ghi số lít dầu | 1…1 000 | lít = kW × 0,228 / 0,85 × giờ (công thức của tờ mẫu) |
| TL_DN_CAP_BE | DN ống cấp nước vào bể | — | — | Mặc định | Tự động = cỡ nhỏ nhất đủ giờ phục hồi ở 2 m/s, không dưới DN40 | danh sách | H.1.3.4; vận tốc ĐỀ XUẤT theo tờ mẫu |
| TL_DN_TIEP | DN ống họng tiếp nước trạm bơm | — | — | Mặc định | Tự động = theo Q bơm ở 7,5 m/s, không dưới DN80 | danh sách | 5.8.11; vận tốc ĐỀ XUẤT |
| TL_DN_THU | DN đường thử bơm về bể | — | — | Mặc định | Tự động = theo Q bơm ở 5 m/s, không dưới DN50 | danh sách | ĐỀ XUẤT theo tờ mẫu |
| TL_HONG_CO | Có họng nước chữa cháy | — | — | Bản vẽ | Có nếu quét được tủ | Có / Không | H.2.1 `[C61]` |
| TL_HONG_MACH | Họng chung / riêng mạch sprinkler | — | — | Mặc định | Chung | Chung / Riêng | B.3.8 `[C40]`, 5.2.23 `[C4]`, H.2.15 `[C76]`; [KBT:25] |
| TL_HONG_SO_TIA | Số tia đồng thời | n_t | tia | Nhập (nút chọn dòng H.5/H.6) | Thiếu | 0…10 | Bảng H.5 `[C62]`, H.6 `[C64]`, H.5 CT1, CT2 `[C63]`, H.2.2 `[C65]`, H.2.4 `[C67]` |
| TL_HONG_Q_MIN | Lưu lượng tối thiểu một tia | q_min,tia | l/s | Mặc định | 2,5 (quy tắc người dùng 01/11) — dòng H.5/H.6 chọn sẽ ghi đè | 0…500 | Bảng H.5, H.6; [KBT:48] |
| TL_HONG_Q_THEM | Lưu lượng tăng thêm H.2.3 | Q_them | l/s | Mặc định | 0 (chọn dòng H.2.3 ⇒ 5; theo khối tích gạch 2) | 0…500 | H.2.3 `[C66]` (chỉ cộng vào bơm + bể) |
| TL_HONG_LOAI_NHA | Loại nhà theo H.2.7 | — | — | Mặc định | "Nhà ở / công cộng / sản xuất ≤ 50 m" (6 m); + "Nhà ở > 50 m" (8), "Công cộng, sản xuất > 50 m" (16), "Hầm đường bộ" (6) | danh sách | H.2.7 `[C69]` (JSON `h27`) |
| TL_HONG_DN | DN họng | DN_h | mm | Mặc định | 50 | 50 / 65 | Bảng H.7 `[C68]`; H.2.7 CT2 `[C71]` (q > 4 l/s ⇒ DN65) |
| TL_HONG_LANG | Đường kính đầu lăng | d_l | mm | Mặc định | 13 (thói quen người dùng [KBT:42]); dòng H.7 "-" ⇒ lăng kế 16, 19 + ghi chú | 13 / 16 / 19 | Bảng H.7 `[C68]` |
| TL_HONG_CAO_TIA | Chiều cao tia nước đặc | h_t | m | Tinh | max(12 [KBT:42], cao tia tối thiểu H.2.7, TL_CAO_PHONG) làm tròn LÊN dòng H.7 | 0…60 | H.2.7 `[C69]`, Bảng H.7 |
| TL_HONG_L_H7 | Chiều dài cuộn vòi theo cột H.7 | L_H7 | m | Mặc định | 20 | 10 / 15 / 20 | Bảng H.7 `[C68]`, H.2.7 CT1 `[C70]` |
| TL_HONG_Q_TIA | Lưu lượng lăng | q_t | l/s | Tinh | tra Bảng H.7 (DN, lăng, h_t) | 0…500 | Bảng H.7 `[C68]`; H.2.1 đoạn 2 `[C61]` |
| TL_HONG_P_LANG | Áp tại họng theo H.7 | P_l | MPa | Tinh | tra Bảng H.7 cột L_H7 | 0…2,5 | Bảng H.7 `[C68]` |
| TL_HONG_L_VOI | Chiều dài vòi thực | L_v | m | Mặc định | = L_H7 (bán kính phục vụ tủ trên bản vẽ nếu có) | 0…2 000 | [KBT:78], `[C80]` |
| TL_HONG_KP | Hệ số sức cản vòi | K_p | — | Tinh | theo DN họng: 50 ⇒ 0,012 (vòi 50 mm); 65 ⇒ 0,00385 (vòi 66 mm) | 0…10 | TCVN 4513 6.19 `[C80]` (JSON `kp_voi`) |
| TL_HONG_CACH_VOI | Cách tính tổn thất vòi | — | — | Mặc định | "Cộng toàn bộ (quy tắc người dùng)"; + "Chỉ phần vượt L_H7 (H.2.7 CT1)" | danh sách | H.2.7 CT1 `[C70]` (H.7 ĐÃ gồm vòi 10/15/20 m); quy tắc [KBT:78] |
| TL_HONG_CAO_VAN | Cao miệng họng so với sàn | z_v | m | Mặc định | 1,20 | 0…60 | H.2.12 "1,20 m ± 0,15 m" `[C75]` (JSON `h212_cao_van`) |
| TL_HONG_L_NHANH | Ống nhánh họng khi KHÔNG có tủ trên bản vẽ | L_nh | m | Mặc định | 0 (DN = TL_HONG_DN; tủ ảo đặt tại nguồn) | 0…2 000 | quy ước plugin |
| TL_HONG_DZ | Chênh cao họng bất lợi so với nguồn (khi không có tủ) | Δz_h | m | Mặc định | 0 | −50…300 | B.3.9 Z `[C41]` |
| TL_VE_BOM_SO_TRUC | Số trục cấp từ trạm bơm | — | trục | Mặc định | 1 ("đếm số trục, không đoán" [KBT:24]); 2 ⇒ dòng không đánh dấu "cả Q" / "hút" mang ½ Q | 1 / 2 | B.2.12 `[C29]`; [KBT:24] |
| TL_Z_THAT | Z thật trên bản vẽ là | — | — | Mặc định | "So với sàn tầng"; + "Tuyệt đối" | danh sách | quy ước plugin |
| TL_NOI_GIAO | Nối hai ống cắt nhau cùng cao độ | — | — | Mặc định | "Có"; + "Không" | Có / Không | quy ước plugin |
| TL_DS_NUT | Dung sai gộp nút | — | m | Mặc định | 0,05 | 0…2 000 | quy ước plugin |
| TL_DS_DAU | Dung sai gắn đầu phun vào ống | — | m | Mặc định | 0,30 | 0…2 000 | quy ước plugin |
| TL_DS_HONG | Dung sai gắn tủ họng vào ống | — | m | Mặc định | 1,0 | 0…2 000 | quy ước plugin |
| TL_DS_ONG_DUNG | Dung sai khớp ống đứng giữa các tầng | — | m | Mặc định | 0,5 | 0…2 000 | quy ước plugin |
| TL_DS_CHU_DN | Khoảng cách chữ DN tới ống | — | m | Mặc định | 0,6; kéo theo hai ngưỡng xa có điều kiện 0,95 m và 1,5 m (mục 2, "DN") cùng tỉ lệ, mỗi ngưỡng tối đa 5 m | 0…2 000 | quy ước plugin |
| TL_SD_KIEU | Kiểu sơ đồ không gian | — | — | Mặc định | "Trục đo đều 30°/30°" (như hồ sơ mẫu của người dùng); + "Trục đo xiên (góc α, hệ số k)" dùng TL_SD_GOC, TL_SD_HE_SO | danh sách | quy ước chọn được, CNNV (B.1.7 không quy định kiểu hình chiếu `[C16]`) |
| TL_SD_GOC | Góc trục y của sơ đồ trục đo | — | ° | Mặc định | 45 | 0…90 | quy ước chọn được, CNNV (B.1.7 chỉ yêu cầu "sơ đồ không gian (không bắt buộc phải theo tỷ lệ)" `[C16]`) |
| TL_SD_HE_SO | Hệ số biến dạng trục y | — | — | Mặc định | 0,5 | 0…10 | quy ước chọn được, CNNV |
| TL_SD_TI_LE | Mẫu số tỉ lệ in | — | — | Mặc định | rỗng = tự: tỉ lệ nhỏ nhất từ 1:100 mà mạng ống của sơ đồ không gian vừa 600 × 330 mm trên tờ A1 | 1…10 000 | quy ước plugin |
| TL_SD_XOAY | Góc xoay mặt bằng khi dựng sơ đồ | — | ° | Mặc định | rỗng = tự: ống nóc / cạnh dài chạy lên phía phải, nguồn nước ở góc dưới như hồ sơ mẫu | −360…360 | quy ước plugin |
| TL_SD_KQ | Ghi khu vực tính toán, tên nút lên sơ đồ không gian vẽ trong bản vẽ | — | — | Mặc định | Không (như hồ sơ mẫu); ảnh trong thuyết minh luôn ghi để đối chiếu bảng tính | danh sách | quy ước plugin |
| TL_SD_CAO_DO | Ghi cao độ ống chính (nằm ngang, từ DN65) cạnh chữ DN trên sơ đồ không gian: BOP = đáy ống, COP = tim ống, mét so với sàn tầng | — | — | Mặc định | Không | danh sách | quy ước plugin |
| TL_SD_CAO_CHU | Cao chữ in | — | mm | Mặc định | 2,5 | 0…2 000 | quy ước plugin |
| TL_SD_TACH_TANG | Khoảng tách tầng thêm trên sơ đồ | — | m | Mặc định | rỗng = tự (độ cao hình chiếu lớn nhất một tầng + 2 m) | 0…2 000 | quy ước plugin |

### 3.2 Chế độ theo bản vẽ — lưới (mã lưới + mã cột)
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Miền | Căn cứ |
|---|---|---|---|---|---|---|---|
| TL_TANG | Thẻ Tầng: mỗi dòng một tầng (Tên, Cao sàn, Cao tim ống, Khung, Gốc, Chọn trên bản vẽ…) | — | — | Nhập | "Tầng 1" = cả bản vẽ, gốc (0,0), cao sàn 0, cao tim ống Thiếu | — | mục 2 bước 2; nhiều tầng tự nối ống đứng |
| TL_TANG_CAO_SAN | Cao độ sàn tầng so với ±0,000 | z_s | m | Nhập | 0 (tầng 1); bắt buộc từ tầng 2 | −50…300 | B.3.9 Z `[C41]` |
| TL_TANG_CAO_ONG | Cao độ tim ống so với sàn tầng | z_o | m | Nhập | Thiếu (tầng 1); tầng sau = tầng trước | −50…300 | B.1.9 gạch 1 `[C18]` |
| TL_TANG_KHUNG | Khung quét của tầng (2 góc; Enter = cả bản vẽ) | — | — | Bản vẽ | cả bản vẽ | — | quy ước plugin (UCS khác World ⇒ cảnh báo) |
| TL_TANG_GOC | Điểm gốc tầng = cùng một giao trục trên mọi mặt bằng | — | — | Bản vẽ | góc dưới trái khung | — | quy ước plugin: các tầng chồng theo gốc |
| TL_DOAN_DN | Thẻ Đoạn ống: DN từng đoạn (gồm ống đứng, nhánh họng); đoạn thiếu / đoán tô cam. DN sửa tay giữ khi quét lại cùng bản vẽ; xoá trống = trả DN của bản vẽ | DN | mm | Bản vẽ / Nhập | Thiếu nếu không đọc được | 15…350 | B.2.5 `[C21]`; lỗi chặn "Đoạn thiếu DN" |
| TL_ONG_HANG_B2 | Thẻ Ống theo DN: hàng Bảng B.2 (OD × dày, K_T) cho mỗi DN có trong mạng | K_T | l⁶/s² | Mặc định | hàng `mac_dinh` của loại TL_LOAI_ONG; không có ⇒ loại kia (tô cam) | — | Bảng B.2 + chú thích "*" `[C25]` |
| TL_VE_BOM | Thẻ Về bơm: các đoạn từ nguồn quét về bơm KHÔNG vẽ trên bản vẽ (DN, L, cả Q, hút). Xoá trống các ô số của một dòng = bỏ dòng đó | — | — | Nhập | không có dòng | — | B.3.10 `[C42]`, B.3.11 `[C43]` |
| TL_VE_BOM_CA | Đoạn mang cả lưu lượng (ống góp sát bơm). Đoạn CHUNG nhiều mạch cùng bơm phải đánh dấu "cả Q" hoặc "hút": khi đó mang Q_CT + QVT của mạch họng riêng + Q_ng | — | — | Nhập | Không (khi 2 trục) | Có / Không | B.2.12 `[C29]`; [KBT:24] |
| TL_VE_BOM_HUT | Đoạn là ống hút: luôn mang cả lưu lượng như "cả Q", kiểm v ≤ 2,8 m/s | — | — | Nhập | Không | Có / Không | B.1.9 gạch 2 `[C18]` |
| TL_QUET | Thẻ Số quét được (theo tầng) | — | — | Bản vẽ | — | — | mục 2 |
| TL_QUET_DAU_LE | Đầu phun không nối ống (xa ống > TL_DS_DAU) | — | đầu | Bản vẽ | — | — | quy ước plugin: kiểm lại vị trí đầu hoặc tăng TL_DS_DAU |
| TL_QUET_ROI | Phần mạng không nối nguồn | — | đoạn | Bản vẽ | — | — | đầu trong vùng tính mà không nối nguồn ⇒ lỗi chặn |
| TL_SUA_K | Thẻ Đầu phun (K): K theo nhóm block (mặc định) hoặc từng đầu; ô K nhập số theo đơn vị `TL_K_DV`, hoặc kèm đơn vị ("5,6gpm", "80lpm"), hoặc như nhãn ("K80": đoán đơn vị theo độ lớn); K đoán mà đúng catalogue thì gõ lại kèm đơn vị để xác nhận; xoá trống = trả K đọc từ bản vẽ; giữ khi quét lại cùng bản vẽ; nút "Ghi K đã sửa vào bản vẽ" (lệnh `PCCC_TT_GHIK`) ghi XData `k` cho các đầu đã sửa. Dòng "Đầu phun theo nguồn K" ở thẻ Số quét được đếm số đầu mỗi nguồn | K | theo TL_K_DV | Bản vẽ / Nhập | theo thứ tự nguồn K ở "Quy ước bản vẽ"; không có ⇒ TL_K | 1…30 (dạng lõi) | B.2.2 "được lấy từ tài liệu kỹ thuật" `[C20]` ⇒ K đoán / mặc định tô cam, CẢNH BÁO K11 |
| TL_QUET_THIEU_DN | Số đoạn thiếu DN | — | đoạn | Bản vẽ | — | — | sửa ở thẻ Đoạn ống hoặc `PCCC_TT_GAN` Dn |
| TL_QUET_TRONG_BLOCK | Đầu phun nằm trong block lồng / Xref / MINSERT (bỏ qua) | — | đầu | Bản vẽ | — | — | quy ước plugin (đợt 1 không đọc block lồng nhiều cấp) |
| TL_PHUONG_AN | Bảng phương án đã lưu (nhóm / vùng khác nhau) | — | — | Kết quả | — | — | B.3.8, B.3.9 từng phương án; "bơm chọn = max" [KBT:58] |

### 3.3 Chế độ tính nhanh (mã `TS_*`, như ô web)
| Mã | Tên | Ký hiệu | Đơn vị | Lấy từ | Mặc định | Miền | Căn cứ |
|---|---|---|---|---|---|---|---|
| TS_K | K đầu phun | K | theo TS_K_DV | Nhập | 8 gpm/psi^0,5 (như web, KHÁC mặc định 5,6 của TL_K). Gõ kèm đơn vị được | 1…30 (dạng lõi) | B.2.2 `[C20]` |
| TS_K_DV | Đơn vị K | — | — | Nhập | gpm/psi^0,5 | gpm · l/(s·MPa^0,5) | mục 4 bước 1 |
| TS_Q1 | Lưu lượng đầu chủ đạo | q1 | l/s | Nhập | trống = Ω·i_min (Ω = Stt/n, hoặc a_n·a_d theo đoạn nhập); nút "q1 đạt Qmin" tự tìm | 0…500 | B.2.2 `[C20]`; [KBT:14] |
| TS_QMIN | Lưu lượng tối thiểu | Q_min | l/s | Nhập | trống + đã chọn nhóm 1–4.1 ⇒ tra Bảng 1 (phòng dưới 10 m); nhóm khác phải nhập | 0…500 | Bảng 1, 3; B.3.1 `[C30]` |
| TS_Z | Áp do chênh cao đầu – trục bơm | Z | MPa | Nhập | bắt buộc | −2,5…2,5 | B.3.9 "Z = H/100" `[C41]` |
| TS_PH | Áp đầu vào bơm | P_H | MPa | Nhập | 0 | −2,5…2,5 | B.3.9 `[C41]` |
| TS_NGOAI_DIEN | Thuộc diện cấp nước chữa cháy ngoài nhà | — | — | Nhập | Không (như TL_NGOAI_DIEN, cùng các CẢNH BÁO) | Có / Không | 2.3.1 `[C81]`, 2.3.2 `[C82]`, Bảng C.1 `[C83]` |
| TS_Q_NGOAI | Lưu lượng ngoài nhà chung bơm | Q_ng | l/s | Nhập | 0 | 0…500 | B.3.8 `[C40]`, H.1.5.3 `[C84]`; chỉ cộng khi TS_NGOAI_DIEN = Có. Không có ô thời gian: bể tính 3 h (tắt Sửa R4: 2 h như web), ngoại lệ H.1.3.3 `[C85]` thì CẢNH BÁO nhắc |
| TS_P_VAN | Tổn thất cụm van báo động | P_van | MPa | Nhập | rỗng | 0…2,5 | B.3.12 `[C44]` (catalogue); B.3.13 "bao gồm cả tổn thất trong bộ điều khiển" `[C45]` |
| TS_CONG_P_VAN | Cộng P_van ngoài 20 % (chỉ khi Sửa R4) | — | — | Nhập | Không | Có / Không | B.3.13 `[C45]`; tập huấn C07 HCB2 (CNNV) |
| TS_NHOM | Nhóm nguy cơ | — | — | Nhập | 1 · 2 · 3 · 4.1 (tra Bảng 1) · 5 · 6 · 7 (nhập tay Q_min, S, i); để trống được khi đã nhập các số đó | danh sách | Phụ lục A, Bảng 1 |
| TS_S | Diện tích tính toán tối thiểu | S | m² | Nhập | rỗng | 0…10 000 | Bảng 1 `[C5]` |
| TS_STT | Diện tích tính toán thực tế | Stt | m² | Nhập | rỗng | 0…10 000 | Bảng 1 CT5 `[C7]`; [KBT:11] |
| TS_N | Số đầu hoạt động theo thiết kế | n | đầu | Nhập | rỗng | 0…10 000 | B.3.2 `[C31]`; [KBT:13] |
| TS_IMIN | Cường độ phun tối thiểu | i | l/(s·m²) | Nhập | rỗng | 0…1 | Bảng 1 `[C5]` |
| TS_DOI_XUNG | Nhánh trái đối xứng nhánh phải | — | — | Nhập | tự nhận diện (cùng số đoạn, DN, \|ΔL\| < 0,05 m) | danh sách | B.2.10 / B.2.11 `[C26]`, `[C28]`; [KBT:20] |
| TS_MOT_PHIA | Nhánh một phía | — | — | Nhập | Không | Có / Không | [KBT:21] |
| TS_MANG | Mạng vòng / cụt | — | — | Nhập | vòng (như Excel mẫu) | vòng / cụt | B.2.12 `[C29]`; [KBT:22] |
| TS_VT_RIENG | Họng mạch riêng | — | — | Nhập | Không | Có / Không | [KBT:25] |
| TS_SUA_R4 | Sửa R4 (chọn số đầu theo bố trí, bể theo Bảng 1, không P_van) | — | — | Nhập | Có (tắt ⇒ khớp web 1e-6, trừ số mét và Q ngoài nhà) | Có / Không | mục 4 bước 13 |
| TS_HONG_SO_TIA | Số tia | n_t | tia | Nhập | rỗng = không họng | 0…10 | Bảng H.5, H.6 |
| TS_HONG_Q_TIA | Lưu lượng lăng (H.7) | q_t | l/s | Nhập | bắt buộc khi có họng | 0…500 | Bảng H.7 `[C68]` |
| TS_HONG_Q_TIA_H6 | Lưu lượng tối thiểu 1 tia (H.5/H.6) | q_min,tia | l/s | Nhập | 2,5 | 0…500 | Bảng H.5, H.6; [KBT:48] |
| TS_HONG_P_LANG | Áp tại họng (H.7) | P_l | MPa | Nhập | bắt buộc khi có họng | 0…2,5 | Bảng H.7 `[C68]` |
| TS_HONG_L_VOI | Chiều dài vòi | L_v | m | Nhập | 20 | 0…2 000 | [KBT:78] |
| TS_HONG_KP | K_p vòi | K_p | — | Nhập | 0,012 | 0…10 | TCVN 4513 6.19 `[C80]` |
| TS_HONG_L1 | Ống nhánh họng đoạn 1 | L_1 | m | Nhập | 0 | 0…2 000 | B.2.5 dạng A `[C21]` |
| TS_HONG_DN1 | DN ống nhánh họng đoạn 1 (A tra Bảng B.1 theo TS_DO_NHAM) | DN_1 | mm | Nhập | rỗng | 15…350 | Bảng B.1 `[C24]` (KHÔNG có ô gõ A) |
| TS_HONG_L2 | Ống nhánh họng đoạn 2 | L_2 | m | Nhập | 0 | 0…2 000 | B.2.5 `[C21]` |
| TS_HONG_DN2 | DN ống nhánh họng đoạn 2 | DN_2 | mm | Nhập | rỗng | 15…350 | Bảng B.1 `[C24]` |
| TS_DO_NHAM | Độ nhám tra A Bảng B.1 | — | — | Nhập | lớn nhất | danh sách | Bảng B.1 `[C24]` |
| TS_MB_NHOM | Sơ bộ: nhóm | — | — | Nhập | bắt buộc | 1 · 2 · 3 · 4.1 | Bảng 1, 3 |
| TS_MB_CAO | Sơ bộ: chiều cao phòng | H | m | Nhập | bắt buộc | 0…60 | Bảng 1 CT4 `[C6]` |
| TS_MB_K | Sơ bộ: K | K | gpm/psi^0,5 | Nhập | 8. Gõ kèm đơn vị được | 1…30 (dạng lõi) | B.2.2 |
| TS_MB_KC | Sơ bộ: khoảng cách đầu | a | m | Nhập | min(L_max, ⌊√Ω_max·10⌋/10) | 0…2 000 | Bảng 1; [KBT:30] |
| TS_MB_DAU_NHANH | Sơ bộ: số đầu mỗi nhánh | m | đầu | Nhập | 3 | 1…100 | quy ước lõi web |
| TS_MB_L_BOM | Sơ bộ: chiều dài ống chính về bơm | L | m | Nhập | bắt buộc | 0…2 000 | B.3.10 `[C42]` |
| TS_MB_Z | Sơ bộ: chênh cao đầu – trục bơm | H | m | Nhập | bắt buộc | −50…300 | B.3.9 `[C41]` |
| TS_MB_PH | Sơ bộ: áp đầu vào bơm | P_H | MPa | Nhập | 0 | −2,5…2,5 | B.3.9 |
| TS_MB_VONG | Sơ bộ: ống chính mạch vòng | — | — | Nhập | Không | Có / Không | B.2.12 `[C29]` |
| TS_DOAN_TRAI | Lưới đoạn nhánh trái (đầu xa nhất → nút; DN, L, KT ghi đè, cả Q, nhãn) | — | — | Nhập | — | — | B.2.10 `[C26]` |
| TS_DOAN_PHAI | Lưới đoạn nhánh phải (trống = đối xứng) | — | — | Nhập | — | — | B.2.11 `[C28]` |
| TS_DOAN_CHINH | Lưới ống chính giữa các hàng | — | — | Nhập | — | — | B.2.10.10–13 `[C27]` |
| TS_DOAN_VONG | Lưới vòng / ống về bơm | — | — | Nhập | — | — | B.2.12 `[C29]`, B.3.10 |
| TS_DOAN_L | Cột chiều dài đoạn | L | m | Nhập | — | 0…2 000 | B.2.5 `[C21]` |
| TS_DOAN_KT | Cột K_T ghi đè (trống = Bảng B.2 khí–nước theo DN) | K_T | l⁶/s² | Nhập | trống | — | Bảng B.2 `[C25]` |
| TS_DOAN_CA | Cột "cả Q" (đoạn vòng mang cả lưu lượng) | — | — | Nhập | Không | Có / Không | B.2.12; [KBT:24] |
| TS_MB | Lưới sơ bộ từ mặt bằng (các ô TS_MB_*) | — | — | Nhập | — | — | mục 4 bước 13 (F17 lõi web) |

## 4. Công thức từng bước
Đơn vị trong mọi bước: m, MPa, l/s, mm, K_T l⁶/s² (dùng thẳng số Bảng B.2), A s²/l⁶. Áp P (MPa) đo ở TIM ỐNG tại nút. Chiều đi: từ nút xa f về nút gần nguồn g.

### Bước 1 — Thông số thiết kế (tra bảng)
- Nhóm 1, 2, 3, 4.1: H rỗng hoặc < 10 m ⇒ Bảng 1 `[C5]`; 10 ≤ H ≤ 20 m ⇒ Bảng 3 `[C12]` theo dải (≤ 12 · ≤ 14 · ≤ 16 · ≤ 18 · ≤ 20), t và L_max vẫn Bảng 1
  (Bảng 1 CT4 `[C6]`); H > 20 m ⇒ lỗi "ngoài Bảng 3: nhập tay i, Q, S". Nhóm 4.2 ⇒ lỗi (chỉ có trị số dung dịch chất tạo bọt).
- Nhóm 5, 6, 7: S, t, L_max Bảng 1; i, Q (nước) Bảng 2 `[C9]` theo h_x (≤ 1 · ≤ 2 · ≤ 3 · ≤ 4 · ≤ 5,5); h_x > 5,5 ⇒ lỗi (Bảng 2 CT5 `[C11]`); nhóm 7 nước "-" ⇒ lỗi;
  nhóm 7 t "(10-25)" ⇒ nhập tay. H > 10 m: `hệ số = 1 + 0,1·⌈(H − 10)/2⌉` nhân vào i, Q (Bảng 2 CT3 `[C10]` "tăng 10% cho mỗi 2 m chiều cao tăng thêm";
  phần lẻ 2 m làm tròn LÊN — CẢNH BÁO chờ người dùng chốt). H > 20 m (cao độ cuối Bảng 3, lấy từ JSON) ⇒ lỗi "ngoài phạm vi 5.2.2: nhập tay i, Q"
  (5.2.2 "Các đầu phun được thiết kế cho các gian phòng có chiều cao không quá 20 m." — `tcvn-7336-2021-thuy-luc.md:290`).
- Nhóm 2 tải trọng cháy: i, Q × 1,5 (> 1400 MJ/m²) hoặc × 2,5 (> 2200 MJ/m²) — PL A CT4 `[C15]`.
- **Đổi K về dạng lõi** (q = K·√P, l/(s·MPa^0,5)) — định nghĩa đơn vị, KHÔNG phải điều khoản (JSON `k_dau_phun`):
  `K = K_gpm·0,0630902/√0,00689476` (1 gal/min = 0,0630902 l/s; 1 psi = 0,00689476 MPa) · `K = K_lpm/60/√0,1` (1 bar = 0,1 MPa) · `K = 10·K_B.2.2` (B.2.2 "q1 = 10 · K · √P" `[C20]`).
  Ví dụ K 5,6 gpm ⇒ 4,254910; K80 l/(min·bar^0,5) ⇒ 4,216370.

### Bước 2 — Vùng tính, Stt, n, Ω, q1, Q yêu cầu
- Ứng viên = đầu phun nối nguồn, cùng tầng với đầu khởi đầu h0. Bước đầu: `a_n` = trung vị bước giữa hai đầu kề dọc nhánh, `a_d` = trung vị khoảng cách giữa hai nhánh kề,
  góc = hướng trội của nhánh (nhánh ngang và nhánh dọc nhiều bằng nhau, như nhà chữ L ⇒ hướng nhánh của đầu chủ đạo; mỗi nhánh chỉ một đầu ⇒ hướng ống nối vào các đầu). Đầu cụt nối nhánh bằng ống ngắn ≤ 1 m (arm-over / ống xuống vẽ trên mặt bằng — quy ước plugin, KHÔNG phải trị số quy chuẩn)
  được ghép cặp qua nút rẽ của ống ngắn. Hai đầu kề lệch phía nhau qua ống có thể là đầu so le trên một nhánh, hoặc hai phòng hai bên hành lang. Máy phân biệt theo chỗ đặt đầu (quy ước plugin):
  - Có nhánh khác chạy song song cách 1–4,5 m, hoặc một trong hai đầu nằm ngay trên ống, mà không có đầu cùng phía nào cách ≤ 4,5 m ⇒ một nhánh, lấy khoảng giữa hai đầu vào a_n.
  - Đầu cùng phía cách nhau ≤ 4,5 m, không có nhánh song song ⇒ hai phòng, không lấy khoảng qua ống chính vào a_n. Có cả nhánh song song ⇒ vẫn lấy.
  - Đầu cùng phía cách hơn 4,5 m, đầu phía kia nằm xen giữa ⇒ một nhánh. Không có đầu cùng phía nào để so: cách nhau hơn 3 m thì giữ số đo, từ 3 m trở xuống thì coi là hai phòng. Các trường hợp còn lại ⇒ hai phòng.
  - Ống ngắn và nhánh một đầu ở hai phía cùng một tê, hai đầu cách nhau dưới 3 m ⇒ không lấy.
  Trừ kiểu đầu tiên, mỗi lần đọc như vậy đều có CẢNH BÁO nêu số cặp, đọc là gì, toạ độ một cặp ví dụ; đọc sai thì nhập TL_Q1 hoặc vẽ đa giác. Đầu đã đọc là của một phòng thì khoảng sang đầu cạnh nó dọc ống hành lang cũng bỏ. Không còn cặp nào thì a_n lấy tạm 3 m. a_n chỉ đo được ở dưới nửa số đầu ⇒ CẢNH BÁO.
  Đầu của hành lang nằm ngay trên ống chính, ống hai bên đều vuông góc với nhánh, không tính là một nhánh khi đo a_d và K13. Nhánh chỉ góp một đầu vào vùng, kể cả đầu trên ống ngắn, vẫn tính. Không đo được ⇒ tạm 3 m (quy ước plugin) + cảnh báo "Không đo được a_n / a_d … tạm 3 m" in vào thuyết minh và dòng KQ
  khi vùng Tự động (Stt, Ω, q1 dùng a_n·a_d); vùng Đa giác / Chọn không dùng a_n·a_d cho Stt nên không cảnh báo.
- **Tự động (thứ tự C07)**: đi từ h0 về nút rẽ ống chính; mỗi nút v trên đường gom MỌI đầu rẽ ra từ v (cả hai phía tê) thành một nhóm, trong nhóm lấy theo chiều dài
  ống từ v tăng dần (h0 đứng đầu) ⇒ hai phía tê xen kẽ, đầu GẦN NÚT ống chính trước ("hàng cuối chỉ lấy các đầu gần nút ống chính nhất" [KBT:23, 60]); hai đầu cách v như nhau ⇒ phía ống nhỏ trước.
  Cùng khoảng cách, cùng cỡ ống (hai phía chữ T, hai nửa vòng) ⇒ lấy đầu nào trước cũng đúng C07: khi vùng chỉ lấy một phần các đầu ngang nhau thì tính MỌI cách lấy, kể cả khi phải nới vùng thêm đầu,
  giữ PB lớn nhất và Qbom lớn nhất (Ghi chú "Hàng cuối của vùng chỉ lấy một phần các đầu ngang nhau"; đủ mọi cách khi có tới 8 đầu ngang nhau). Hai đường về nguồn bằng hệt nhau (h0 ở giữa cạnh xa của vòng) ⇒ đi CẢ HAI,
  nhóm theo khoảng cách từ h0 tới chỗ rẽ. n0 = số đầu nhỏ nhất để Stt ≥ S; tăng n tới khi Q_CT ≥ Q_yc (B.3.1 `[C30]`) hoặc hết đầu. Không tự tăng q1.
  Vòng có hai vị trí nút n (bước 7) ⇒ cả hai vị trí đều phải đủ Q_yc, nhờ vậy số đầu của vùng không đổi theo áp tại lăng. Họng chung mạch ⇒ mỗi tủ là một trường hợp
  tính riêng (bước 8), vùng có số đầu của riêng trường hợp đó.
  **Đa giác / Chọn**: vùng = đầu trong đa giác người dùng, kể cả đầu nằm đúng trên cạnh (lệch ≤ 1 mm: bắt điểm vào đầu phun), Stt = diện tích đa giác.
- TuDong: `Stt = diện tích HỢP các ô a_n × a_d tâm tại mỗi đầu` (m²) — "diện tích các đầu hoạt động bố trí trên bản vẽ" [KBT:11] (Smin ≠ Stt); đa giác khoanh trên sơ đồ chỉ để vẽ.
  DaGiac / Chọn: `Stt = ½·|Σ(x_i·y_{i+1} − x_{i+1}·y_i)|` của đa giác người dùng (thuyết minh liệt kê đỉnh, m, hệ chung).
- `n = số đầu trong vùng`; `Ω = Stt/n` (m², KẾT QUẢ [KBT:13]; B.3.2 "n ≥ S / Ω" `[C31]`); `q1 = TL_Q1` nếu nhập, ngược lại `q1 = Ω·i` (q1min [KBT:14]).
- `Q_yc = Q_H·hệ số CT5`; hệ số CT5 = Stt/S chỉ khi bật TL_CT5, vùng gồm MỌI đầu của tầng và Stt < S (Bảng 1 CT5 `[C7]`, Bảng 3 CT4 `[C13]` "có thể giảm"), còn lại 1.
  Có khai TL_STT_THUC nhỏ hơn S ⇒ hệ số = S_tt/S dù vùng tính lớn hay nhỏ hơn, và vùng tính phải phủ hết S_tt (K3).
  Thuyết minh ghi rõ có áp CT5 hay không. Q_sp so đạt = Q_H (Qmintt) — quy tắc người dùng 05/11 [KBT:15].

### Bước 3 — Đầu chủ đạo, áp P1 (B.2.2)
- `q1 = 10·K·√P` (B.2.2 `[C20]`) ⇒ dạng lõi `P1 = (q1/K)²` (MPa), q1 l/s, K dạng lõi.
- Đầu bất lợi nhất: ứng viên (a) đầu xa nhất theo chiều dài đường ống từ nguồn, (b) đầu cao nhất (B.1.9 gạch 1 `[C18]`; [KBT:58–59]); khác nhau ⇒ tính cả hai, lấy PB lớn.
  PB bằng nhau thì lấy vùng có PB_sp lớn hơn; bằng cả hai thì lấy vùng có nhiều khoảng cách đầu sai hơn ở K13.
  Xa hơn = đường ống dài hơn; dài bằng nhau ⇒ đường ống nhỏ hơn (Σ L/DN⁵ lớn hơn). Nhiều đầu ngang nhau cả hai mặt (nhà đối xứng) ⇒ tính từng đầu (tối đa 8), lấy PB lớn, Ghi chú nêu đủ.
  Trong một vùng, đầu chủ đạo h* = đầu có q_i/q1 NHỎ NHẤT sau khi giải (B.3.4 "đầu phun chủ đạo có áp suất thấp nhất" `[C34]`) — tự ra, không lặp đổi đầu.

### Bước 4 — Tổn thất đoạn ống, áp nút
- `ΔP = Q²·L/(100·K_T)` hoặc `ΔP = A·Q²·L/100` (MPa; Q l/s, L m, K_T l⁶/s² Bảng B.2, A s²/l⁶ Bảng B.1) — B.2.5 `[C21]`, B.3.11 `[C43]`.
- `P_g = P_f + ΔP + (z_f − z_g)/100` — B.2.8 "P2 = P1 + P1-2" `[C22]` + phần Z của B.3.9 "Z = H/100" `[C41]` tách theo đoạn. Tổng các (z_f − z_g)/100 từ đầu chủ đạo
  về bơm đúng bằng Z của B.3.9.
- Lưu lượng đầu tiếp theo: `q2 = 10·K·√P2` (B.2.9 `[C23]`), dạng lõi `q = K·√P`.
- Vận tốc: `v = 4·Q/1000/(π·(d/1000)²)` (m/s), d = OD − 2·dày của hàng Bảng B.2 đã chọn, hoặc d tính toán Bảng B.1; ≤ 10 m/s, ống hút ≤ 2,8 m/s (B.1.9 gạch 2 `[C18]`).

### Bước 5 — Nhánh bên: đặc tính B (B.2.10, B.2.11)
- Hàng đối xứng: `QI = 2·Q2-a` (B.2.10.6 `[C26]`); đặc tính hàng `Bp = QI²/Pa` (B.2.10.9); QI, QII chỉ là nước của đầu phun: tủ họng rẽ trong phần đã gom thì trừ QVT ra; hàng sau `QII = √(Bp·Pb)` với Pb = Pa + Pa-b (B.2.10.11, B.2.10.12 `[C27]`,
  dùng áp nút CỦA HÀNG đó [KBT:49]).
- Hàng bất đối xứng: hai nhánh tính riêng từ cùng P1; lấy áp lớn hơn Pa và điều chỉnh nhánh kia `Q = Q'·√(Pa/P'a)` (B.2.11.3 `[C28]`); `QI = Q_trái + Q_phải` (B.2.11.4).
- Viết chung mọi nhánh (cùng P0): đầu `B = K²`; qua đoạn sức cản a: `B' = B/(1 + a·B)`; hợp nhánh tại nút: `B = (Σ√B_i)²`; `Q = √(B·P)`. Khi có chênh cao (P0 ≠ 0):
  `q = K·√(P − P0)`, `P0 = (z_đầu − z_nút)/100` — đây là **DẪN XUẤT** từ B.2.8 + B.2.2 (áp ở tim ống cộng chênh cao), KHÔNG phải điều khoản riêng. Plugin dùng đặc tính đóng
  này để KIỂM CHÉO kết quả giải mạng (lệch ≤ 1e-9) và để viết thuyết minh theo đúng điều B.2.10/B.2.11; số in ra lấy từ bộ giải.

### Bước 6 — Chọn đầu chủ đạo (B.3.4)
`h* = argmin_i (q_i/q1)` trên mọi đầu hoạt động sau khi tìm áp nguồn sao cho min q_i/q1 = 1 (B.3.4 `[C34]`). h* khác h0 ⇒ THÔNG TIN "đầu bất lợi về thủy lực khác đầu xa nhất".
Kiểm K12: min q_i/q1 = 1 ± 1e-9.

### Bước 7 — Ba dạng giải (cây · vòng đơn B.2.12 · giải mạng)
Plugin tỉa nhánh không mang nước, tìm khối vòng (khối song liên) rồi phân dạng; `kq.CachGiai` ghi dạng đã dùng:
1. **CAY** — không còn khối vòng: tính như mạng cụt B.2.8–B.2.11 (bước 4–5).
2. **B212** — có khối vòng và TL_PP_VONG = mặc định (người dùng chốt 18/12: "mạch vòng là chia 1/2" cho MỌI cấu hình vòng):
   B.2.12 "tính toán tương tự như mạng lưới cụt, nhưng ở mức 50% lưu lượng nước tính toán cho mỗi nửa vòng" `[C29]`. Quy ước nút n [KBT:22]: "tính bình thường tới nút
   cuối vùng (n), sau n mỗi nửa vòng mang ½ lưu lượng"; hai nửa n → x: `P_x,k = P_n + Σ(a·(Q/2)² + dz)`, `P_x = max(P_x,1; P_x,2)` (nửa bất lợi quyết định).
   Cách làm cho mọi khối vòng (vòng đơn, khối nhiều vòng — mỗi tầng một vòng + 2 ống đứng —, hàng nối cả hai nhánh vòng Hình B.1 C/D, lưới):
   - **Cung** = cây cụt ngắn nhất trong khối nối các điểm vùng tính vào khối (đầu phun nằm trên khối, hoặc điểm rẽ nhánh mang đầu); trên cung tính như ống chính cụt (Q cộng dồn).
     Vòng đơn: cung = vòng bỏ khe dài nhất giữa hai điểm rẽ liên tiếp; hai khe dài bằng nhau ⇒ bỏ khe đi qua điểm cấp x, không có thì bỏ khe ít tổn thất hơn, rồi khe để lại nhánh cụt dài hơn (phía bất lợi).
     Khối nhiều vòng: hai cây dài bằng nhau ⇒ lấy cây xa nguồn hơn (không đi qua điểm cấp x, như vòng đơn), vẫn bằng ⇒ cây ống nhỏ hơn (phía an toàn), rồi theo hai trục của CHÍNH mạng: từ điểm cấp x
     về phía các điểm rẽ, và vuông góc với trục đó về phía khối nặng hơn.
     Vẫn bằng hẳn (khối đối xứng qua điểm cấp x, số đầu hai bên có thể khác nhau) ⇒ tính CẢ HAI cung, lấy PB lớn hơn (Ghi chú ghi "bỏ khe …" hoặc "cung phía đối xứng").
     Hai chiều dài lệch nhau cỡ sai số số thực coi là bằng nhau. Nhờ vậy xoá vẽ lại đúng chỗ cũ, vẽ ngược chiều hay theo thứ tự khác, vẽ liền hay cắt thành nhiều khúc, dời, xoay hay lật gương cả bản vẽ
     đều không đổi kết quả (bộ quét ngẫu nhiên 23/12: 0 lượt đổi). Ngoại lệ: từ ba đầu ống trở lên, hoặc hai chỗ rẽ, nằm sát nhau cỡ dung sai `TL_DS_NUT` (đầu nào gộp vào nút nào còn theo thứ tự vẽ,
     chiều dài ống lệch vài mm); ống vẽ chồng lên nhau (có cảnh báo "chồng"); vùng tự động có trên 8 đầu ngang nhau.
   - **Hai nửa** = hai đường KHÔNG chung nút (trừ hai đầu) từ điểm cấp x tới cung, tổng sức cản Σa nhỏ nhất; cung chạm hai nửa ở hai nút khác nhau a, b ⇒ thử n = a
     và n = b (nửa thứ hai đi ngược qua cung), lấy PB lớn hơn, Qbom lớn nhất của các ứng viên [KBT:58]. Vòng đơn: hai nửa chính là hai cung tròn của vòng (y như cách tay).
     Tới 16 tổ hợp (cung, n) của các khối ⇒ thử hết; nhiều hơn ⇒ đổi lần lượt từng khối tới khi không khá hơn nữa, làm riêng cho đường đầu phun, đường họng (PB lớn nhất) và Q_CT nhỏ nhất (đủ Q_yc). So với thử hết
     mọi tổ hợp, 300 lượt chuỗi ngẫu nhiên 6–8 vòng: PB, Qbom không lượt nào thấp hơn; Q_CT nhỏ nhất cao hơn thật ở 2 lượt, 0,04 %.
   - **Đoạn tương đương**: `P_x = P_n + max(A_1; A_2)·Q²/4 + Δz/100`, A_k = Σa trên nửa k ⇒ cả mạng thành mạng cụt; nhiều khối (vòng chuyển tiếp, vùng tách ở một nút
     phía trên các vòng) tính lần lượt như vậy.
   - Điểm cấp x nằm giữa vùng tính trên vòng ⇒ tính mạng cụt hai phía từ x, bỏ khe vòng xa nhất (thường thiên an toàn — giới hạn ở mục 8; THÔNG TIN trong thuyết minh).
   Khối nhiều vòng, hàng nối hai nhánh, lưới: cách chọn cung + hai nửa là QUY ƯỚC NGƯỜI DÙNG CHỐT 18/12 (#14), không phải điều khoản riêng (thuyết minh ghi rõ).
3. **GIAI_MANG** — chỉ khi chọn TL_PP_VONG = "Giải mạng mọi trường hợp" (phân lưu thật: cân bằng lưu lượng tại nút, mỗi nút một áp). **Câu căn cứ ghi trong thuyết minh:**
   "phương pháp số, người dùng chọn (TL_PP_VONG) thay cho 50 % lưu lượng mỗi nửa vòng của B.2.12; cùng công thức TCVN 7336:2021 B.2.2, B.2.5, B.3.9".
   Phương trình (cột áp H = P + z/100, MPa): mỗi đoạn u→v `H_u − H_v = a·Q·|Q|`; mỗi đầu mở `q_i = K_i·√max(0, H_i − z_đầu,i/100)`; mỗi nút `Σ Q vào = Σ Q ra + q_i + Q_cố định`.
   Giải bằng phương pháp gradient toàn cục (GGA, Todini–Pilati 1988, cách EPANET) — đây là PHƯƠNG PHÁP SỐ trên cùng công thức Phụ lục B, không phải điều khoản riêng.
   Kiểm mất cân bằng nút ≤ 1e-6 lần Q nguồn, lớn hơn ⇒ lỗi chặn. Áp nguồn tìm bằng chia đôi sao cho min q_i/q1 = 1. Sau 20 vòng lặp chưa xong thì ống gần như không tổn thất
   (2a·|Q| < 1e-8 MPa·s/l) tính tuyến tính: áp lệch không quá ½·1e-8·|Q| MPa mỗi đoạn, không thấy ở số in ra; phép kiểm chéo PB cộng đúng mức lệch đó vào dung sai (vòng DN250, DN300 có đoạn ngắn).
Cách ½ Q (dạng 2) lệch phân lưu thật về cả hai phía ⇒ plugin luôn giải mạng thêm, cùng vùng tính, để ĐỐI CHIẾU (K19, mục 5; số đo ở mục 8). Họng chung mạch: giải với TỪNG tủ, lấy áp lớn nhất, vì tủ
bất lợi theo giải mạng có khi là tủ khác. Số vào bơm vẫn là ½ Q.

### Bước 8 — Họng nước vách tường (H.7, TCVN 4513 6.19, so max tại nút)
- `QVT = n_t·q_t` (l/s) — q_t lăng tra Bảng H.7 theo chiều cao tia đặc, đường kính lăng, DN họng `[C68]` (H.2.1 "căn cứ vào chiều cao tia nước đặc và đường kính đầu lăng"
  `[C61]`); dùng cho ống, bơm, bể [KBT:42, 48]. `QH,min = n_t·q_min,tia` (Bảng H.5/H.6) chỉ để kiểm (K9) và vào Q bơm tối thiểu.
- `L_tính = L_v` (cộng toàn bộ, quy tắc người dùng [KBT:78]) hoặc `max(0, L_v − L_H7)` (H.2.7 CT1 `[C70]`: áp H.7 đã gồm tổn thất cuộn vòi 10/15/20 m).
- `PVT_tủ = P_l + K_p·q_t²·L_tính/100` (MPa) — `h = Kp · q² · l` (m) TCVN 4513 6.19 `[C80]`, chia 100 đổi m → MPa; K_p 0,012 (vòi 50 mm), 0,00385 (vòi 66 mm).
- Tủ bất lợi c*: họng CHUNG mạch ⇒ mỗi tủ nối nguồn là MỘT trường hợp tính đủ từ vùng tính tới bơm, lấy tủ cho PB LỚN NHẤT; bơm lấy Qbom lớn nhất, PB lớn nhất của
  mọi trường hợp [KBT:58] (PB, Qbom các tủ nặng nhất ghi ở Ghi chú thuyết minh). Không chọn theo tổn thất riêng của họng được: ống từ nút rẽ về nguồn mang Q_sprinkler + QVT.
  Họng RIÊNG mạch ⇒ tủ cho PB_VT lớn nhất: `R_c = PVT_tủ + Σ_{đường c→nguồn}(a·Q² + dz)` cộng cục bộ và cao độ nguồn của chính mạch đó (mỗi tầng có thể một mạch); Q = QVT ở
  ống một đường, ½ QVT trên mỗi nửa vòng (xem "Mạch họng riêng CÓ VÒNG" dưới).
  Tủ không nối nguồn nào trong khi tủ khác có nối ⇒ không được tính, CẢNH BÁO nêu tên.
  Cả n_t tia lấy ở c* (thiên an toàn — QUY ƯỚC đơn giản hoá so với H.2.11 CT2
  "Số tia nước từ mỗi tủ không được lớn hơn 2" và gạch 3 "2 tia phun từ 2 tủ chữa cháy khác nhau" `[C74]`).
- Họng CHUNG mạch: tại nút rẽ j, `P_j = max(P_sprinkler(j), P_họng(j))` — "Vì không thể có hai áp suất khác nhau tại một điểm, nên lấy giá trị áp suất lớn hơn" (B.2.11.3
  `[C28]`); áp nút lấy max, KHÔNG cộng [KBT:41]; từ j về nguồn `Q = Q_CT + QVT` (B.3.8 `[C40]`). Không có tủ trên bản vẽ ⇒ tủ ảo tại nguồn (TL_HONG_L_NHANH, TL_HONG_DZ).
  Thuyết minh in hai vế: `P_sprinkler(j)` và `P_họng(j) = P_VT + Σ(a·QVT² + Δz)` trên nhánh c* → j, rồi `P(j) = max`. Giải mạng: j = c*, `P_họng(j) = P_VT`.
  Tủ ảo: so tại nguồn, `P_họng = P_VT + a_nhánh·QVT² + Δz_nguồn`.
  **Cột áp bơm** so HAI ĐƯỜNG đi trọn tới bơm — từ đầu chủ đạo và từ tủ c* — "áp cột bơm theo max(đường sprinkler, đường họng)" [KBT:41] `[K7]`, mỗi đường cộng 20 % cục bộ
  trên tổn thất của CHÍNH NÓ (bước 10). Áp họng lớn hơn tại j chưa chắc quyết định bơm: đường từ đầu chủ đạo dài hơn thì phần 20 % của nó lớn hơn.
  **Tủ rẽ trong vùng sprinkler** (nút rẽ nằm dưới điểm hợp dòng E): nhánh họng = đường ÍT SỨC CẢN NHẤT (Σa) từ tủ tới một nút có nước sprinkler, mang cả QVT; nút đó là j (tủ đúng giữa
  hai nút ⇒ nút xa nguồn hơn, bằng nhau nữa ⇒ phía ống nhỏ). Từ j về nguồn mọi ống mang thêm QVT, qua vòng chia đôi [KBT:25] `[K11]`: QVT là lưu lượng lấy ra cố định tại j trong bài giải cân bằng nút của vùng (đặc tính đóng B không gộp được nên không có dòng kiểm chéo).
  j trên một nửa vòng ⇒ nửa đó mang `Q/2` từ n tới j, `Q/2 + QVT` từ j tới x; P_x lấy nửa lớn hơn (như nửa vòng chứa j trên trục).
  So áp tại j [KBT:41]: `ΔP_họng = max(0; P_họng(j) − P_sprinkler(j))` (j trên nửa vòng: cộng tổn thất j → x rồi so tại x). `ΔP_họng > 0` ⇒ mọi áp nút của
  vùng dời đều thêm ΔP_họng, lưu lượng đầu giữ nguyên (như giải mạng) — QUY ƯỚC plugin, không phải điều khoản: B.2.11.3 viết tiếp là tăng lưu lượng nhánh áp nhỏ hơn
  theo `√(Pa/P'a)`; plugin theo [KBT:41] `[K7]` (áp lấy max, lưu lượng họng cộng từ nút rẽ về bơm). K6 xét áp đầu đã cộng số lớn hơn trong ΔP_họng và PB − PB_sprinkler (họng riêng cùng bơm cũng vậy). Áp tại van c* (5.2.23) = `P(j) − Σ(a·QVT² + Δz)` trên nhánh c* → j.
- Họng RIÊNG mạch: ống sprinkler chỉ mang Q_CT, vùng tính và PB_sp y như khi không có họng; mạch họng tính riêng từ nguồn họng; PB = max(PB_sp; PB_VT) + CẢNH BÁO "nếu bơm riêng
  thì xét riêng cột áp". Khai RIÊNG mà tủ lại vẽ rẽ từ ống đang cấp đầu phun ⇒ CẢNH BÁO: ống đó thật ra mang cả hai lưu lượng [KBT:25], PB tính ra thấp hơn thật (mạng thử: thấp 7–18 %).
  **Mạch họng riêng CÓ VÒNG**: ống một đường mang QVT; qua khối vòng thì mỗi nửa mang ½ QVT, lấy nửa tổn thất lớn hơn (B.2.12 `[C29]`, cùng quy ước #14 với ống sprinkler; khối nhiều
  vòng: hai nửa = hai đường rời nút ít sức cản nhất, như bước 7). "Giải mạng mọi trường hợp" ⇒ lấy số giải mạng. Tủ bất lợi CHỌN THEO GIẢI MẠNG ở cả hai cách: theo ½ QVT thì tủ
  sát chỗ cấp của vòng lại nặng nhất, vì một nửa của nó dài gần trọn vòng. Khi đó bước R_c* ghi thêm "theo ½ QVT thì tủ … cần …, nhưng theo giải mạng không hơn tủ này" (vì vậy thêm một tủ ở xa có thể làm
  PB_VT in ra giảm chút ít). K19 lấy áp cần của mạch họng theo giải mạng để so. Với một tủ, ½ QVT không bao giờ thấp hơn giải mạng: phân lưu thật là cách chia tiêu hao ít nhất nên
  `ΔP_thật·QVT ≤ (A_1 + A_2)·(QVT/2)³`, tức `ΔP_thật ≤` trung bình cộng tổn thất hai nửa `≤` nửa lớn hơn. Lấy nước ở nhiều điểm (vùng sprinkler) thì không còn đúng — vì vậy có K19.

### Bước 9 — Đường về bơm (số trục)
Mỗi dòng thẻ Về bơm: `P += a·Q_d²` (chênh cao nguồn – bơm vào Z ở bước 10), `Q_nguồn` = lưu lượng tại nguồn quét (Q_CT, thêm QVT khi họng chung mạch):
- đoạn "cả Q" hoặc "hút" là đoạn CHUNG của mọi mạch cùng bơm ⇒ `Q_d = Q_nguồn + QVT (mạch họng riêng) + Q_ng`, như nhau trong PB_sp và PB_VT. Q_them của H.2.3 `[C66]` chỉ vào công suất
  bơm và bể, không vào ống;
- đoạn không đánh dấu ⇒ `Q_d = Q_nguồn` (1 trục) hoặc `Q_nguồn/2` (2 trục: "mỗi trục mang ½ lưu lượng ... chỉ đoạn ống góp sát bơm mang cả lưu lượng" [KBT:24]), tính riêng cho từng
  mạch (PB_sp: Q_CT; PB_VT: QVT), không mang Q_ng. Có mạch họng riêng hoặc Q_ng ⇒ CẢNH BÁO nhắc: ống nào dùng chung thì phải đánh dấu.

Dòng "hút" kiểm v ≤ 2,8 m/s. PJ = áp sau dòng cuối.

### Bước 10 — Cột áp bơm PB (B.3.9, B.3.13 / B.3.12)
- `PB = PDĐ1 + PDĐ2 + ΣPCB1 + PCB2 + PĐP + Z − PH` (B.3.9 `[C41]`), MPa:
  PDĐ1, PDĐ2 = tổng tổn thất dọc đường ngang, đứng của đường quyết định: họng chung mạch thì tính PB cho cả đường từ đầu chủ đạo và đường từ tủ c*, mỗi đường đủ mọi số hạng
  của nó, rồi lấy PB lớn hơn (bước "So cột áp hai đường" trong thuyết minh);
  `PCB = 0,2·(PDĐ1 + PDĐ2)` (B.3.13 "tổn thất cục bộ (bao gồm cả tổn thất trong bộ điều khiển) được giả định bằng 20% tổn thất dọc đường" `[C45]`; 20 % chỉ trên tổn thất DỌC
  ĐƯỜNG, không nhân P1 [KBT:45]) hoặc `ΣP_CB1 + P_CB2` nhập (Chi tiết, B.3.12 `[C44]`, không cộng 20 %);
  `PĐP = P1` (đường họng: PVT_tủ); `Z = (z_ĐP − z_B)/100` ("Z = H/100" `[C41]`); `PH = (z_n − z_B)/100` (áp đầu vào bơm; tổn thất ống hút đã ở dòng hút).
- `PB_m = 100·PB` (m cột nước; cùng quy ước Z = H/100) ở CẢ HAI chế độ: người dùng chốt 18/12 (9.3 #5) 1 MPa = 100 m; tính bên trong bằng MPa, bước kết quả cuối (PB, kiểm
  đường đặc tính bơm) in cả MPa và m. Lõi web dùng 101,972 ⇒ số mét plugin thấp hơn web ≈ 1,9 % (không sửa web, 9.3 #6).

### Bước 11 — Lưu lượng bơm (B.3.8 + QBmin)
`Qbom = max(Q_CT + QVT; Q_yc + QH,min) + Q_them + Q_ng` (l/s) — B.3.8 "Q = QCCTĐ + QTN" `[C40]`; quy tắc người dùng "QBmin = tổng; QTK = max(Qtt, QBmin)" [KBT:15, 25];
Q_them = H.2.3 `[C66]`. Nhiều phương án ⇒ bơm lấy max Qbom, max PB [KBT:58].
Vùng cần lưu lượng lớn nhất có thể KHÁC vùng cần cột áp lớn nhất (vùng gần nguồn nhiều nước hơn, vùng xa đòi áp cao hơn). Khi đó bước "Lưu lượng bơm", bảng chọn bơm và bảng bể thay số của vùng cho
lưu lượng và ghi rõ hai vùng (số đầu, Stt, Q_CT của mỗi vùng); bảng thủy lực, sơ đồ và cột áp vẫn là của vùng cho cột áp.

**Q_ng chỉ tính khi công trình THUỘC DIỆN** cấp nước chữa cháy ngoài nhà (người dùng chốt 18/12, 9.3 #12, #17): đối tượng theo Phụ lục C `[C81]`, Bảng C.1 `[C83]`; nhà ngoài bảng ⇒
không thuộc diện; được miễn khi trụ cấp nước / bến lấy nước trong bán kính 400 m đủ lưu lượng `[C82]`.
- Mục 1–9 của bảng xét TỪNG NHÀ, CÔNG TRÌNH `[C86]`: bệnh viện từ 5 tầng hoặc từ 3 000 m² sàn; chợ hạng 1, hạng 2, trung tâm thương mại; ga, cảng, đề-pô, trạm dừng nghỉ đúng loại và cấp ghi
  ở mục 3 (bến xe khách không có trong bảng)… Nhà sản xuất mục 9a, 9b, 9c nằm trong khu, cụm công nghiệp thì không yêu cầu (chú thích (3)).
- Mục 10 (khu dân cư, khu đô thị, khu công nghiệp…) là HẠ TẦNG của cả khu: trụ dọc đường, cách nhau tối đa 150 m `[C86]`. Nhà nằm trong khu đó không vì vậy mà thành thuộc diện.

Cách cộng: Q_ng cộng SAU max (= cộng vào cả hai nhánh) vì nước ngoài nhà cấp ĐỒNG THỜI với các hệ thống trong nhà. Đây là SUY RA: H.1.5.3 `[C84]` nói về thể tích bể ("bảo đảm: thực hiện
việc cấp nước chữa cháy từ trụ nước ngoài nhà và các hệ thống chữa cháy khác"), B.3.8 `[C40]` cho nguyên tắc cộng lưu lượng; không có câu nào nói riêng về lưu lượng bơm. K18 ghi rõ Q_ng đã
tính hay không, bể trữ mấy giờ, và nhắc cột áp tuyến ngoài nhà chưa tính. Chế độ tính nhanh tắt Sửa R4 giữ cách web (Q_ng chỉ ở nhánh Q_min, bể 2 h) để khớp ca vàng.

### Bước 12 — Thể tích bể
`W = 3,6·(t/60)·(Qbom − Q_ng) + 3,6·t_ng·Q_ng` (m³; t phút theo Bảng 1 — B.3.15 "phải tính thời gian chữa cháy theo Bảng 1" `[C46]`; họng cùng thời gian — B.3.16 `[C47]`,
H.2.9 `[C73]`; t_ng = 3 h, ngoại lệ tự nhập — H.1.3.3 `[C60]`, `[C85]`). Chỉ có họng (không sprinkler): t = 1 h (H.2.9). Bể coi như chỉ trữ nước chữa cháy (mục 8).

### Bước 12b — Áp lớn nhất ở điểm làm việc (cận trên)
Với MỌI tủ / MỌI đầu quét được nối nguồn: `P_max(e) = P_bơm + PH − (z_e − z_B)/100`, `P_bơm = max(PB; H bơm chọn/100)` (bỏ mọi tổn thất ⇒ cận trên, thiên an toàn). So 1 MPa (đầu, K6b — 5.1.4 `[C2]`), 0,4 MPa
(tủ chung mạch, K10 — 5.2.23 `[C4]`), 0,45 MPa (mọi tủ, K17 — H.2.6 câu cuối `[C72]`). Áp bộ điều khiển (K8, B.3.14 `[C45b]`): "Tại trạm bơm" ⇒ P_bơm + PH; "Tại điểm nguồn" ⇒ áp tại nguồn.
H bơm chọn = số nhập ở thẻ Tham số (`TL_BOM_H`), để trống thì là số plugin chọn ghi hồ sơ (PB làm tròn lên bội 5 m). Bơm lắp thật có H lớn hơn PB nên áp trong ống cũng lớn hơn: K6b, K8, K10, K17
tính theo H đó và ghi "theo H bơm chọn". PB và áp tại họng bất lợi không đổi.
Đây là áp ĐỘNG ở lưu lượng tính toán, KHÔNG phải áp thủy tĩnh tại Q = 0 của H.2.6 (cần đường đặc tính bơm — không làm).

### Bước 13 — Chế độ tính nhanh (thuật toán Excel mẫu, lõi web F1–F19)
1. K = TS_K đổi đơn vị; `P1 = (q1/K)²`. 2. Nhánh trái / phải từ đầu xa: `q_i = K·√P`, `Q += q_i`, `P += ΔP(Q, đoạn)`; đối xứng `QI = 2·Q`, bất đối xứng `QI = Q_t·√(PA/P_t) + Q_p·√(PA/P_p)`,
`PA = max`, `Bp = QI²/PA`. 3. Ống chính: `P += ΔP(Q, đoạn)` rồi `Q += √(Bp·P)` (áp nút sau đoạn). 4. Họng: `QVT = n_t·q_t`, `PVT = P_l + (L_v·q_t²·K_p + (A_1·L_1 + A_2·L_2)·q_t²)/100`.
5. Vòng: `Q_cấp = Q_sp + QVT` (chung), mỗi đoạn `P += ΔP(cả Q ? Q_cấp : Q_cấp/2)`; sau đoạn vòng ĐẦU, chung mạch: `P = max(P, PVT)`. PJ = P.
6. `PB = PJ + 0,2·(PJ − P1) + P_van + Z − PH`; `PB_m = 100·PB` (web 101,972, xem trên); `Qbom = max(Q_sp + QVT, Q_min + n_t·q_min,tia + Q_ng)`; bể `= Qbom·3,6 + Q_ng·2·3,6` (cách web).
**Sửa R4** (mặc định Có): chọn số đầu Ω từ bố trí (Stt/n, hoặc a_n·a_d, hoặc Ω_max + cảnh báo "cách cũ"); không cộng P_van trừ khi TS_CONG_P_VAN (B.3.13 đã gồm bộ điều khiển);
bơm chung = tổng lưu lượng từng hệ (B.3.8 `[C40]`, như chế độ bản vẽ): `Qbom_trong = max(Q_sp + QVT; Q_min + n_t·q_min,tia)`, `Qbom = Qbom_trong + Q_ng`;
bể `3,6·(t/60)·Qbom_trong + 3,6·t_ng·Q_ng` (t theo Bảng 1; t_ng = khoá JSON `nguong.t_ngoai_nha_h` = 3 h — H.1.3.3 `[C60]`).
Vận tốc xét mọi nhánh; nhánh nhẹ hơn của hàng bất đối xứng kiểm vận tốc theo lưu lượng đã nâng `√(PA/P)`.
**Tắt Sửa R4** (y web): Ω = 12/9 cố định, cộng P_van, Q_ng chỉ ở nhánh Q_min, bể 60 phút + ngoài nhà 2 h, vận tốc bỏ nhánh phải và không nâng lưu lượng.
Khối lưu ý in ở ĐẦU thuyết minh (ngay sau dòng "Chế độ", trước "1. Số liệu vào") ghi hai chỗ khác web ở cả hai lựa chọn (đổi 1 MPa = 100 m, web 101,972 ⇒ lệch ≈ 2 %; Q ngoài nhà chỉ tính khi
TS_NGOAI_DIEN = Có, web luôn cộng), rồi ghi đúng lựa chọn Sửa R4 đang dùng và chỗ khác chế độ bản vẽ (cục bộ 20 % trên PJ − P1).

## 5. Kiểm tra ĐẠT / KHÔNG ĐẠT
Bảng đầy đủ kèm hàm mã: `02_LUAT_TINH/LUAT.md`. Ngưỡng số đọc từ JSON khoá `nguong` (mỗi ngưỡng có nguyên văn).
| Kiểm | Điều kiện đạt | Căn cứ | Không đạt ⇒ |
|---|---|---|---|
| K1 Lưu lượng hệ | Q_CT ≥ Q_yc | B.3.1 `[C30]` | KHÔNG ĐẠT |
| K2 Cường độ trung bình vùng | Q_CT/Stt ≥ i | B.1.9 gạch 4 `[C18]` | KHÔNG ĐẠT |
| K3 Diện tích vùng | Stt ≥ S (khai TL_STT_THUC nhỏ hơn S ⇒ Stt ≥ diện tích đó), hoặc vùng gồm mọi đầu (áp CT5 khi bật) | Bảng 1 `[C5]` (phòng cao từ 10 m: Bảng 3 `[C12]`), CT5 `[C7]` | KHÔNG ĐẠT |
| K4 Ω = Stt/n | ≤ Ω_max | quy tắc người dùng 05/11 [KBT:13] (C07, CNNV TCVN) | CẢNH BÁO |
| K5 Vận tốc mọi đoạn có Q (cả về bơm) | v ≤ 10 m/s; ống hút ≤ 2,8 m/s | B.1.9 gạch 2 `[C18]` | KHÔNG ĐẠT |
| K6 Áp mọi đầu hoạt động (họng quyết định ⇒ đã cộng số lớn hơn trong ΔP_họng tại j và PB − PB_sprinkler, bước 8) | P ≤ 1 MPa | 5.1.4 `[C2]` | KHÔNG ĐẠT |
| K6b Áp lớn nhất mọi đầu quét được (cận trên bước 12b) | P_max ≤ 1 MPa | 5.1.4 `[C2]` | CẢNH BÁO (liệt kê đầu, "cần giảm áp / chia vùng") |
| K6c Tính nhanh: áp lớn nhất đầu trong vùng (cận trên P_vùng = áp nút hàng cuối) | P_vùng ≤ 1 MPa | 5.1.4 `[C2]` | CẢNH BÁO (cận trên, như K6b) |
| K7 Áp đầu chủ đạo | P1 ≥ P_min hãng | catalogue (CNNV) | CẢNH BÁO |
| K8 Áp bộ điều khiển | ≤ 1 MPa | B.3.14 `[C45b]` | KHÔNG ĐẠT ("trừ khi thông số kỹ thuật cho phép") |
| K9 Lăng họng | q_t ≥ q_min,tia | Bảng H.5/H.6 `[C62]`, `[C64]` | CẢNH BÁO |
| K10 Áp tại họng khi kết hợp (chung mạch): áp họng c* VÀ P_max mọi tủ | ≤ 0,4 MPa | 5.2.23 `[C4]` | CẢNH BÁO (liệt kê tủ "cần giảm áp") |
| K11 K đầu phun | không đầu hoạt động nào dùng TL_K hay K đoán từ chữ trên bản vẽ (nhãn, tên block, ghi chú chung) | B.2.2 "được lấy từ tài liệu kỹ thuật" `[C20]` | CẢNH BÁO |
| K12 Đầu chủ đạo đúng | min q_i/q1 = 1 ± 1e-9 | B.3.4 `[C34]` | THÔNG TIN |
| K13 Khoảng cách giữa các đầu trong vùng tính (dọc nhánh + giữa nhánh; đầu hành lang nằm trên ống chính không tính là nhánh) | ≤ L_max và ≥ 1,5 m | Bảng 1 `[C5]`, 5.2.22 `[C3]`; [KBT:13, 30] | KHÔNG ĐẠT |
| K14 Họng chung mạch: DN ống sprinkler mà TỪNG tủ rẽ vào (ống kế chỗ rẽ, về phía nguồn; kể cả ống cấp đầu ngoài vùng tính; rẽ đúng giữa vòng, hai phía dài bằng nhau ⇒ DN nhỏ hơn) | ≥ DN65 | H.2.15 `[C76]` | CẢNH BÁO (liệt kê tủ) |
| K15 Tia đặc họng | h_t ≥ max(cao tia tối thiểu H.2.7, cao phòng); DN50 mà q_t > 4 l/s ⇒ dùng DN65 | H.2.7 `[C69]`, CT2 `[C71]` | CẢNH BÁO |
| K16 Số tia ở một tủ | n_t ≤ 2 (plugin đặt cả n_t ở c*) | H.2.11 CT2 `[C74]` | CẢNH BÁO "đã quy ước đặt n tia ở một tủ (thiên an toàn)" |
| K17 Áp giữa van và đầu nối họng (P_max mọi tủ) | ≤ 0,45 MPa | H.2.6 câu cuối `[C72]` | CẢNH BÁO "giải pháp giảm áp lực dư" |
| K18 Nước chữa cháy ngoài nhà (chỉ hiện khi thuộc diện hoặc đã nhập Q_ng) | không có mức "đạt": luôn phải xem. Ghi Q_ng cộng hay KHÔNG cộng vào Q bơm; thuộc diện mà Q_ng = 0; bể trữ mấy giờ so với H.1.3.3; cột áp tuyến ngoài nhà chưa tính | 2.3.1 `[C81]`, 2.3.2 `[C82]`, H.1.3.3 `[C60]`, `[C85]`, H.1.5.3 `[C84]` | CẢNH BÁO |
| K19 ½ Q mỗi nửa vòng so với giải mạng (chỉ khi đang dùng cách ½ Q và mạng sprinkler hoặc mạch họng riêng có vòng). Áp sau bơm = PB + P_H, giải mạng lấy số lớn nhất qua mọi tủ; Q_CT so ở tủ đã chọn | áp sau bơm và Q_CT không thấp hơn giải mạng quá 1 %; áp sau bơm không cao hơn quá 1,5 lần | ½ Q: người dùng chốt 18/12 [KBT:22]; hai ngưỡng: quy ước plugin | CẢNH BÁO "chọn Giải mạng mọi trường hợp"; giải mạng không ra ⇒ THÔNG TIN |
| K20 Đối chiếu vùng gọn (chỉ hiện khi có vùng gọn đòi nhiều hơn). Vùng gọn = các đầu gần nhau nhất quanh một đầu, đo khoảng cách thẳng trên mặt bằng, cùng tầng, đủ S và đủ Q_yc | vùng gọn không đòi PB hoặc Qbom lớn hơn vùng lấy theo C07 | cách lấy vùng C07 [KBT:23, 60]; vùng gọn: quy ước plugin, không phải điều khoản | CẢNH BÁO, chỉ để đối chiếu: PB, Qbom của bơm giữ theo vùng C07 |
| K21 So đủ các vùng tính (chỉ hiện khi còn vùng chưa có kết quả: hết giới hạn số vùng hoặc thời gian, hoặc vùng đó tính lỗi) | mọi vùng có thể bất lợi nhất đều đã tính và so | bơm lấy số lớn nhất của các phương án [KBT:58]; giới hạn: quy ước plugin | Hết giới hạn: CẢNH BÁO (đầu xa nhất, đầu cao nhất luôn đã tính). Có vùng tính lỗi: KHÔNG ĐẠT. PB, Qbom có thể chưa phải lớn nhất |
| K22 Bơm đã chọn (chỉ hiện khi nhập TL_BOM_Q hoặc TL_BOM_H) | Q chọn ≥ Qbom; H chọn ≥ PB (m) | B.3.8 `[C40]`, B.3.9 `[C41]` | KHÔNG ĐẠT "KHÔNG ĐỦ: cần Q ≥ …, H ≥ …" (số cần in làm tròn lên), ghi cả ở bảng chọn bơm và khung thông số cụm bơm của sơ đồ |
| K23 Bể đã chọn (chỉ hiện khi nhập TL_BE) | V chọn ≥ W | B.3.15 `[C46]`, B.3.16 `[C47]`, H.2.9 `[C73]`, H.1.3.3 `[C60]` | KHÔNG ĐẠT "KHÔNG ĐỦ: cần ≥ …", ghi như K22 |

**Lưu ý:** K6b, K6c, K10, K17 là CẬN TRÊN ở điểm làm việc (áp động tại lưu lượng tính toán, bỏ mọi tổn thất) — KHÔNG phải áp thủy tĩnh H.2.6 (0,45 / 0,6 MPa tại Q = 0, cần đường
đặc tính bơm). **Lỗi chặn** (không ra số): i / Q / S / t không hợp lệ (nhóm thiếu, ngoài bảng); không có nguồn; vùng không có đầu; đầu vùng không nối nguồn; đoạn trong phần
tính thiếu DN; DN không có ở cả hai loại Bảng B.2 / không có trong B.1; ô "-" Bảng B.1 ở cột độ nhám đã chọn; lỗi nội bộ (không hội tụ, mất cân bằng nút, đặc tính đóng B lệch giải nút > 1e-9). K19 không chặn.

## 6. Cách đọc kết quả
- **Bảng NÚT**: Nút | Loại | z (m) | P (MPa) | q đầu (l/s) | Q nhánh bên vào (l/s) | Căn cứ. **Bảng ĐOẠN**: Đoạn | DN | d (mm) | L (m) | K_T hoặc A | Q | v | ΔP | Δz/100 |
  P xa → P gần | Ghi chú (½Q B.2.12, đứng, hút). **Bảng TỔNG**: Q_yc · Q_CT · Stt · n · Ω · q1 · i_tb · P_ĐP · PDĐ1 · PDĐ2 · PCB · Z · PH · PB_sp / PB_VT (khi có mạch họng riêng; các số hạng P_ĐP … PH là của đường sprinkler) · PB · PB (m) · Qbom (dòng "trong đó nước ngoài nhà" khi có K18) · W bể ·
  v_max · áp bộ điều khiển · áp họng · áp lớn nhất tủ / đầu. **Bảng PHƯƠNG ÁN** khi đã lưu ≥ 1 phương án.
- **Có mạch vòng**: xem K19 trước. "cao hơn nhiều" ⇒ bơm chọn theo số ½ Q dư nhiều, thường vì vòng dài mà ống nhỏ (DN65, DN80) hoặc hệ lưới; "THẤP hơn giải mạng" ⇒ bơm có thể thiếu.
  Cả hai ⇒ đặt TL_PP_VONG = "Giải mạng mọi trường hợp" rồi tính lại.
- **Họng chung mạch**: mục 6 thuyết minh, bước "So cột áp hai đường" cho biết đường đầu phun hay đường họng quyết định bơm; bảng thủy lực đi theo đúng đường đó nên áp cuối bảng là số đem cộng ra PB (bảng NÚT, ĐOẠN ghi áp lớn hơn trong hai đường); Ghi chú liệt kê PB, Qbom khi lấy nước ở từng tủ.
- **Màu**: xanh ĐẠT · vàng CẢNH BÁO · đỏ KHÔNG ĐẠT; cột Nguồn ở lưới tham số: xanh Bản vẽ, trắng Nhập, xám Mặc định, cam Thiếu.
- **Nhãn nút**: đầu chủ đạo là 1, các đầu phun tiếp theo trên đường từ đó về nguồn là 2, 3…; nút không phải đầu phun trên đường đó (chỗ nhập dòng, đổi ống, nguồn) đánh chữ A, B, C…; các nút còn lại của
  phần tính đánh số tiếp. Đoạn về bơm lấy chữ tiếp theo, chữ cuối là bơm. Tên TRÙNG giữa bảng, sơ đồ CAD và khung 3D; đoạn "<nút xa>-<nút gần>". Khung 3D: nhấp nút / đoạn phần tính ⇒ hiện P, Q, z, DN, v và tô dòng bảng NÚT / ĐOẠN; chọn dòng bảng ⇒ tô nút / đoạn trên 3D
  (đoạn nối theo nhãn đoạn; chữ "DN50" trên sơ đồ chỉ để vẽ). Sơ đồ trục đo: phần tính nét đậm, vùng tính khoanh nét liền dạng đám mây + ghi Stt, n tại đầu chủ đạo (B.1.8 `[C17]`). Trên mặt bằng, viền mây vuông góc theo hàng, cột đầu phun, chỉ ôm đầu có tính. Ống xả: đầu ống cạnh chữ XẢ VỀ HỐ GA trên mặt bằng (`cum_van` tự vẽ), không có thì rẽ ở phía mạng của cụm van, DN theo `nguong.dn_xa_min`. Họng tiếp nước, ống xả nhận cả chữ nằm ngoài khung tầng không quá 5 m.
- **KHÔNG ĐẠT thì sửa gì:**
  - v > 10 m/s ⇒ tăng DN đúng đoạn đó (thẻ Đoạn ống).
  - Q_CT < Q_yc ⇒ kiểm K đầu phun (catalogue), tăng q1 / áp đầu chủ đạo hoặc thêm đầu; tăng DN đường chính KHÔNG làm tăng lưu lượng [KBT:39].
  - PB > 1 MPa hoặc áp bộ điều khiển > 1 MPa ⇒ giảm áp, chia vùng, tăng DN đường về bơm.
  - Đoạn thiếu DN ⇒ thẻ Đoạn ống hoặc `PCCC_TT_GAN` Dn; đầu lẻ ⇒ kiểm vị trí đầu / TL_DS_DAU; phần mạng rời, tủ họng không nối nguồn ⇒ nối ống hoặc ống đứng (`PCCC_TT_ONGDUNG`).
  - K21 còn vùng chưa so ⇒ nút **Vùng…**, khoanh vùng bất lợi nhất (xa nguồn nhất, cao nhất) bằng đa giác, Tính lại; nghi nhiều chỗ thì lưu mỗi vùng một phương án, bơm lấy số lớn nhất.
  - K20 vùng gọn đòi nhiều hơn ⇒ không bắt buộc sửa; muốn thiên an toàn thì khoanh đúng các đầu đó bằng đa giác rồi Tính lại, hoặc chọn bơm có Q, H không nhỏ hơn số của vùng gọn.
  - K22, K23 ⇒ nhập lại TL_BOM_Q, TL_BOM_H, TL_BE không nhỏ hơn số cần, hoặc xoá trống để plugin tự chọn.
  - K6b, K8, K10, K17 ghi "theo H bơm chọn" ⇒ xem lại H bơm trước: chọn H sát PB hơn thì áp giảm theo.
  - Họng > 0,4 MPa (chung) / > 0,45 MPa ⇒ van giảm áp tại tủ hoặc tách mạch họng.

## 7. Ví dụ tính tay (dùng làm ca thử)
Số in 6 chữ số sau dấu phẩy; mỗi bước tính từ số CHƯA làm tròn của bước trước. K_T lấy Bảng B.2 "Đường ống thép dẫn khí và nước" (JSON `b2`).

### TT1 — hàng I đối xứng, mạng cụt, cùng cao độ (ca G4 của Thu10_MangOng)
Số vào: đầu 1 —DN25, 3 m— đầu 2 —DN25, 1,5 m— nút a; nhánh phải giống hệt; a —DN50, 10 m— nguồn; mọi ống cùng cao độ, đầu ngang (Δz_đ = 0);
K_T DN25 = 3,65, DN50 = 135 (Bảng B.2 `[C25]`); K = 5,6 gpm/psi^0,5; q1 = 1,2 l/s (nhập).
1. `K = 5,6·0,0630902/√0,00689476` = **4,254910** l/(s·MPa^0,5).
2. `P1 = (q1/K)² = (1,2/4,254910)²` = **0,079539** MPa (B.2.2).
3. `ΔP1-2 = Q²·L/(100·K_T) = 1,2²·3/(100·3,65)` = 0,011836 ⇒ `P2 = P1 + ΔP1-2` = **0,091375** MPa (B.2.5, B.2.8).
4. `q2 = K·√P2 = 4,254910·√0,091375` = **1,286186** l/s (B.2.9) ⇒ `Q2-a = q1 + q2` = 2,486186 l/s (B.2.10.1).
5. `ΔP2-a = 2,486186²·1,5/(100·3,65)` = 0,025402 ⇒ `Pa = P2 + ΔP2-a` = **0,116777** MPa (B.2.10.3, B.2.10.4).
6. `QI = 2·Q2-a` = **4,972372** l/s (B.2.10.6); `Bp = QI²/Pa` = **211,724332** (B.2.10.9). Kiểm chéo đặc tính đóng: B qua hai đoạn + hợp hai nhánh = 211,724332, `√(Bp·Pa)` = 4,972372.
7. `ΔPa-ng = 4,972372²·10/(100·135)` = 0,018314 ⇒ **P_nguồn = 0,135091** MPa (B.3.11).
8. Vận tốc (d DN25 = 33,5 − 2·2,8 = 27,9 mm; DN50 = 60 − 2·3,0 = 54 mm): v1-2 = 1,962831; v2-a = 4,066637; va-ng = 2,171132 m/s ⇒ ĐẠT K5.

### TT2 — như TT1, nguồn thấp hơn nút a 3,0 m (thêm ống đứng DN50 dài 3 m)
1. Ống đứng mang QI = 4,972372 l/s: `ΔP_đứng = 4,972372²·3/(100·135)` = 0,005494 MPa.
2. Chênh cao: `(z_a − z_ng)/100 = 3,0/100` = 0,030000 MPa (B.3.9 "Z = H/100").
3. `P_nguồn = 0,135091227 + 0,005494331 + 0,03` = **0,170586** MPa — tăng đúng 0,03 + ΔP_đứng = 0,035494 MPa so với TT1. Phần trên nút a (P1 … Pa, QI) không đổi.

### TT3 — họng nước DN50, lăng 16 mm, tia 6 m, vòi 20 m
1. Bảng H.7 DN50, tia 6 m, lăng 16 mm `[C68]`: q_t = **2,6** l/s; P_l (cột vòi 20 m) = **0,100** MPa.
2. Cộng toàn bộ vòi (mặc định, [KBT:78]): `h = K_p·q²·l = 0,012·2,6²·20` = 1,622400 m (TCVN 4513 6.19 `[C80]`) ⇒ `PVT = 0,100 + 1,6224/100` = **0,116224** MPa.
3. Chỉ phần vượt L_H7 (H.2.7 CT1 `[C70]`): L_tính = max(0; 20 − 20) = 0 ⇒ PVT = **0,100000** MPa.

### TT4 — Excel mẫu MAU (chế độ tính nhanh, tắt Sửa R4; = ca vàng T2 khảo sát F mục 2.1–2.2)
Số vào: K 8 gpm, q1 2,88, Q_min 60, Z 0,15, không đối xứng; nhánh trái (DN; L) = (32; 3), (40; 2,5), (40; 1,2); phải (32; 2,4), (40; 2), (40; 1);
ống chính (125; 3,55), (125; 4), (125; 3), (125; 3), (100; 3), (100; 2,5), (100; 0,75); họng 2 tia × 2,6 l/s, P_l 0,21, L_v 40, K_p 0,012, L_1 4,2, A_1 0,01108 (Bảng B.1 DN50; mẫu cũ ghi 0,001108 là gõ thiếu số 0 — người dùng chốt 18/12), L_2 20, A_2 8,623e-5;
vòng (125; 85), (125; 44,3), (125; 34), (125; 4; cả Q). K_T DN32 16,5 · DN40 34,5 · DN100 5205 · DN125 16940.
1. K = **6,078443**; P1 = (2,88/6,078443)² = **0,224492** MPa.
2. Nhánh trái q = 2,880000 / 2,975163 / 3,125615 ⇒ P nút **0,292469**, Q 8,980778. Nhánh phải q = 2,880000 / 2,956375 / 3,077296 ⇒ P'a 0,279333, Q' 8,913671;
   điều chỉnh (B.2.11.3) Q = 8,913671·√(0,292469/0,279333) = 9,120848.
3. PA = **0,292469**; QI = 8,980778 + 9,120848 = **18,101626** l/s; Bp = QI²/PA = **1120,354665**.
4. Hàng (Q; P): (18,101626; 0,292469) (36,224489; 0,293156) (54,442875; 0,296254) (72,821952; 0,301503) (91,485078; 0,310895) (111,543926; 0,359134)
   (133,207487; 0,418894) (155,522396; 0,444462) ⇒ **Q_sp = 155,522396** l/s, P_vùng 0,444462.
5. QVT = 5,2; `PVT = 0,21 + (40·2,6²·0,012 + (0,01108·4,2 + 8,623e-5·20)·2,6²)/100` = **0,245710** MPa; Q_cấp = 160,722396.
6. Vòng: sau đoạn 85 m (Q_cấp/2) P = 0,768502 (≥ PVT, giữ); 44,3 m ⇒ 0,937384; 34 m ⇒ 1,067000; 4 m cả Q ⇒ **PJ = 1,127995** MPa.
7. PB = 1,127995 + 0,2·(1,127995 − 0,224492) + 0 + 0,15 − 0 = **1,458696** MPa = 100·1,458696 = **145,87 m** (1 MPa = 100 m; web 101,972 ⇒ 148,75 m) (> 1 ⇒ cảnh báo B.3.14); Qbom = max(160,722396; 60 + 2·2,5) = **160,722396** l/s.
Đối chiếu: trùng Excel mẫu `MAU_THUY_LUC_7336.xlsx` qua lõi web (test TS: Qsp 155,4969 ± 0,05; PJ 1,1277 ± 0,005).

## 8. Giới hạn, giả thiết
- **Không làm (đợt 1):** Hazen-Williams; Hardy-Cross (thay bằng GGA); foam, pre-action, drencher chi tiết; kho giá kệ > 5,5 m; nhóm 4.2; ống nhựa; áp THỦY TĨNH H.2.6 (cần
  đường đặc tính bơm tại Q = 0 — chỉ kiểm cận trên ở điểm làm việc K6b/K10/K17); kiểm 150 % / 65 % / 140 % đường đặc tính bơm ở chế độ bản vẽ (CNNV, chỉ hiện ở chế độ
  tính nhanh như web); block lồng nhiều cấp, Xref (chỉ đếm, cảnh báo); chữ cote BOP / +x.xxx; hai nóc vuông góc trên một tầng (tách thành hai khung tầng); mặt cắt; sơ đồ cho chế độ tính nhanh; xuất Excel; vẽ 3D thật vào CAD.
- **Ba dạng giải** (mục 4 bước 7): mặc định MỌI khối vòng = cung cụt tới n + hai nửa ½ Q — QUY ƯỚC [KBT:22] cho B.2.12, mở rộng cho khối nhiều vòng / hàng nối hai nhánh /
  lưới theo người dùng chốt 18/12 (hai nửa = hai đường rời nút ít sức cản nhất; thường thiên an toàn so với phân lưu thật, không chứng minh cho mọi mạng ⇒ K19 so với giải mạng
  ở MỌI lượt tính có vòng. Quét mạng vòng ngẫu nhiên 22/12, PB thấp hơn giải mạng: lưới ống ô vuông 4 % số mạng, quá 1 % ở 0,3 % số mạng (họng rẽ trên trục 8 % và 0,3 %);
  cây ghép vòng đơn mỗi vòng một DN khoảng 10 % số mạng, quá 1 % ở hơn 1 % số mạng, nặng nhất thấp hơn 15 %, phần lớn là khối có điểm cấp x nằm giữa vùng tính).
  Phía ngược lại, **HỆ LƯỚI (hàng đầu phun nối cả hai ống góp)**: ½ Q dồn nước cả vùng qua một hàng nên PB cao hơn giải mạng NHIỀU LẦN (đo 22/12: hai ống góp DN100 cách
  30 m, 8 hàng × 9 đầu, vùng 16 đầu; hàng DN50: thường 4–6 lần, tới 13 lần; hàng DN40: thường 10–19 lần, tới 60 lần) ⇒ hệ lưới nên chọn "Giải mạng mọi trường hợp".
  Vòng đơn: hai cách chỉ gần nhau khi ống vòng đủ lớn — bảng 8.1. Kết quả lấy theo giải mạng chỉ khi chọn tuỳ chọn đó; giải mạng là PHƯƠNG PHÁP SỐ trên cùng công thức
  Phụ lục B, KHÔNG phải điều khoản riêng (câu căn cứ ở mục 4 bước 7).
- Đặc tính dạng P0 (`q = K·√(P − P0)`) khi đầu khác cao độ ống: DẪN XUẤT từ B.2.8 + B.2.2, không phải điều khoản.
- K1, K2 xét ở tủ được chọn (PB lớn nhất). Cũng bơm đó mà lấy nước ở tủ khác thì lưu lượng đầu phun thật thường cao hơn; quét 8 062 trường hợp ngẫu nhiên 22/12, thấp hơn Q_CT đã
  tính: giải mạng 3,5 % số trường hợp, thiếu nhiều nhất 1,8 %; cách B.2.12 2 % số trường hợp, thiếu quá 1 % ở 0,3 % số trường hợp, thiếu nhiều nhất 6 %.
- Cả n_t tia lấy ở một tủ bất lợi (khác H.2.11 CT2 / gạch 3 — thiên an toàn). Vòi cộng toàn bộ (mặc định, quy tắc người dùng) dù H.7 đã gồm vòi 10/15/20 m (H.2.7 CT1).
- Nước ngoài nhà: chỉ cộng lưu lượng; đường ống và cột áp tuyến ngoài nhà KHÔNG tính (K18). Bể coi như chỉ trữ nước chữa cháy: H.1.5.3 `[C84]` còn kể "lượng nước tối đa cho sinh hoạt và
  sản xuất trong suốt quá trình chữa cháy" ⇒ bể dùng chung thì tự cộng thêm.
- Mạch họng riêng: chỉ có áp cần tại nguồn họng R_c và PB_VT; ống của mạch đó không vào bảng ĐOẠN và không kiểm vận tốc K5.
- P_H: tổn thất hút đã ở dòng "hút" thẻ Về bơm, không trừ lại. PB_m = 100·PB ở cả hai chế độ (chốt 18/12); lõi web 101,972 (lệch ≈ 2 %).
- K không đơn vị ở thuộc tính block: < 2 ⇒ dạng TCVN, 2…< 30 ⇒ gpm/psi^0,5, ≥ 30 ⇒ l/(min·bar^0,5) (quy ước plugin, kiểm catalogue).
- Dung sai quét (TL_DS_*), z ống mặc định theo tầng, ống cắt nhau cùng cao độ nối thành tê: quy ước plugin, sửa được.
- **Bảng B.2 "K_T, x 10⁻⁶ l⁶/s²"**: plugin dùng THẲNG số trong bảng. Kiểm chéo với dạng A của B.2.5: A_DN125 (nhám lớn nhất) = 8,623e-5 ≈ 1/K_T
  (1/13190 = 7,58e-5; 1/16940 = 5,9e-5) ⇒ dùng thẳng là nhất quán; "x 10⁻⁶" coi là lỗi in (lập luận `00_QUAN_LY_DU_AN/khao_sat/F_loi_thuy_luc_port.md:405–406`).
- Stt = diện tích hợp các ô a_n × a_d (đa giác vẽ chỉ để khoanh). Hệ số CT3 Bảng 2: phần lẻ 2 m làm tròn LÊN (chờ người dùng chốt).
- Ω_max 12 / 9 m², P_min 0,05 MPa: tập huấn C07 / catalogue — CHƯA CÓ NGUYÊN VĂN trong TCVN 7336 (chỉ cảnh báo, không chặn).
- Kiểu chiếu sơ đồ (trục đo xiên 45°, hệ số 0,5), cỡ chữ: QUY ƯỚC chọn được (không có nguyên văn về hình chiếu trục đo; B.1.7 chỉ yêu cầu sơ đồ không gian).

### 8.1 Cách ½ Q cao hơn giải mạng bao nhiêu (đo 22/12, áp sau bơm ½ Q chia giải mạng)
Vòng chữ nhật 24–72 m × 12–24 m cấp ở một đầu, nhánh 3 đầu phun DN40/32/25 đặt dọc một cạnh dài cách nhau 3 m, vùng tính 4 hoặc 6 nhánh liền nhau dời dọc cạnh đó: 156 trường hợp mỗi cỡ ống.

| Ống vòng | Vòng đơn: giữa | Vòng đơn: lớn nhất | Quá 1,5 lần | Thêm 1 ống ngang: giữa | Thêm 3 ống ngang: giữa |
|---|---|---|---|---|---|
| DN100 | 1,14 | 1,48 | 0 % | 1,09 | 1,08 |
| DN80 | 1,46 | 2,83 | 44 % | 1,34 | 1,27 |
| DN65 | 1,86 | 4,98 | 79 % | 1,64 | 1,56 |

Lệch lớn khi vùng tính nằm gần chỗ cấp: nước thật đi gần hết qua nửa ngắn, cách ½ Q bắt một nửa lưu lượng đi vòng qua nửa dài. 13 003 mạng ngẫu nhiên: vòng đơn giữa 1,02, quá 1,5 lần
ở 6–7 % số mạng; khối nhiều vòng giữa 1,16, quá 1,5 lần ở 27–28 %; thấp hơn quá 1 %: áp 0–0,8 % số mạng, Q_CT 1–2 %.

## 9. Căn cứ (trích nguyên văn)
TCVN 7336:2021 — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md`; QCVN 10:2025/BCA Phụ lục H — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md`;
TCVN 4513:1988 6.19 — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md`. Số trong bảng: `03_DU_LIEU_TINH/thuy_luc_7336.json` (nguyên văn từng hàng).
- `[C1]` TCVN 7336:2021 5.1.5 — "Phương pháp tính toán thủy lực của các hệ thống các hệ thống chữa cháy tự động Sprinkler và Drencher bằng nước hoặc bọt và Sprinkler-Drencher được quy định trong Phụ lục B." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:246`
- `[C2]` TCVN 7336:2021 5.1.4 — "Áp suất tối đa của đầu phun nước và bọt không được vượt quá 1 MPa, trừ khi có quy định khác đối với đối tượng được bảo vệ cụ thể hoặc nhóm đối tượng tương tự bởi các tài liệu kỹ thuật." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:244`
- `[C3]` TCVN 7336:2021 5.2.22 — "Khoảng cách giữa các đầu phun không được nhỏ hơn 1,5 m (theo phương ngang)." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:358`
- `[C4]` TCVN 7336:2021 5.2.23 — "Khi kết hợp với hệ thống họng nước chữa cháy trong nhà thì áp suất tại họng nước không được vượt quá 0,4 MPa; trường hợp áp suất tại họng nước chữa cháy lớn hơn thì phải có giải pháp giảm áp bảo đảm theo yêu cầu." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:360`
- `[C5]` TCVN 7336:2021 Bảng 1 (+ CHÚ THÍCH 1 (2)) — "Bảng 1 - Các thông số của hệ thống chữa cháy tự động bằng nước, bọt" … "| 1 | 0,08 | - | 10 | - | 60 | 30 | 4 |" … "| 7 | Theo bảng 2 | Theo bảng 2 | Theo bảng 2 | Theo bảng 2 | 90 | (10-25)⁽²⁾ | 3 |" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:147,151,158` (đủ 8 hàng: JSON `bang1`)
- `[C6]` TCVN 7336:2021 Bảng 1 CHÚ THÍCH 4 — "Đối với hệ thống Sprinkler, các giá trị cường độ phun và lưu lượng nước hoặc dung dịch chất tạo bọt, được áp dụng cho các phòng cao dưới 10 m" … "Các thông số quy định của việc lắp đặt cho các phòng có chiều cao từ 10 đến 20 m được thực hiện theo các bảng 2, 3" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:168`
- `[C7]` TCVN 7336:2021 Bảng 1 CHÚ THÍCH 5 — "Nếu khu vực được bảo vệ thực tế (Stt) nhỏ hơn diện tích tính toán tổi thiểu (S) được quy định trong Bảng 1, thì lưu lượng thực tế có thể giảm theo hệ số K = Stt / S" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:170`
- `[C9]` TCVN 7336:2021 Bảng 2 — "Bảng 2 - Cường độ phun, lưu lượng của hệ thống chữa cháy tự động bằng nước, bọt cho các phòng trong các nhà kho thuộc nhóm nguy cơ phát sinh cháy 5, 6, 7" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:180` (15 hàng nước: JSON `bang2`)
- `[C10]` TCVN 7336:2021 Bảng 2 CHÚ THÍCH 3 — "Đối với nhà kho có chiều cao sắp xếp vật liệu, hàng hóa đến 5,5 m và chiều cao phòng hơn 10 m, lưu lượng và cường độ phun nước và dung dịch chất tạo bọt trong nhóm nguy cơ phát sinh cháy cháy nhóm 5, 6, 7 phải tăng 10% cho mỗi 2 m chiều cao tăng thêm của phòng." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:203`
- `[C11]` TCVN 7336:2021 Bảng 2 CHÚ THÍCH 5 — "Cho phép thiết kế hệ thống chữa cháy tự động với chiều cao sắp xếp vật liệu, hàng hóa hơn 5,5 m sau khi tiến hành các thử nghiệm xác nhận các thông số thiết kế chính" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:207`
- `[C12]` TCVN 7336:2021 Bảng 3 — "Bảng 3 - Các thông số của hệ thống chữa cháy tự động bằng nước, bọt cho các phòng có chiều cao từ 10 m đến 20 m" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:209` (20 hàng nước: JSON `bang3`)
- `[C13]` TCVN 7336:2021 Bảng 3 CHÚ THÍCH 4 — "nhỏ hơn diện tích tính toán tối thiểu (S) của hệ thống chữa cháy tự động Sprinkler, Sprinkler-Drecher được quy định trong Bảng 3, thì lưu lượng thực tế có thể giảm theo hệ số K = Stt/ S." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:242`
- `[C14]` TCVN 7336:2021 Phụ lục A CHÚ THÍCH 3 — "Các thông số của hệ thống chữa cháy bằng nước và bọt cho các phòng kho trong các tòa nhà, cơ sở thuộc nhóm nguy cơ phát sinh cháy nhóm 1 được lấy theo các phòng thuộc nhóm nguy cơ phát sinh cháy nhóm 2." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:501`
- `[C15]` TCVN 7336:2021 Phụ lục A CHÚ THÍCH 4 — "Đối với nhóm nguy cơ phát sinh cháy nhóm 2, lưu lượng và cường độ phun nước hoặc dung dịch chất tạo bọt phải được tăng lên" … "- 1,5 lần khi tải trọng cháy trên 1400 MJ/m2;" … "- 2,5 lần khi tải trọng cháy cụ thể trên 2200 MJ/m2." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:503,505,507`
- `[C16]` TCVN 7336:2021 B.1.7 — "Sơ đồ nguyên lý mạng đường ống và mặt bằng vị trí bố trí đầu phun để làm rõ và xác định mạng đường ống đến đối tượng được bảo vệ phải được thể hiện dưới dạng sơ đồ không gian (không bắt buộc phải theo tỷ lệ)." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:535`
- `[C17]` TCVN 7336:2021 B.1.8 — "Khu vực để tính toán của hệ thống phải được đánh dấu trên sơ đồ tại vị trí bố trí đầu phun chủ đạo." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:537`
- `[C18]` TCVN 7336:2021 B.1.9 (gạch 1, 2, 3, 4, 7) — "Áp suất yêu cầu tại đầu phun chủ đạo được xác định theo cường độ phun, cao độ của đầu phun trong mạng đường ống và khoảng cách giữa các đầu phun." … "không vượt quá 10 m/s và không quá 2,8 m/s trong ống hút" … "Phải tính toán lưu lượng của mỗi đầu phun trong khu vực tính toán của hệ thống" … "khi tổng lưu lượng và cường độ phun trong khu vực tính toán không nhỏ hơn thông số tại bảng 1, 2, 3 của tiêu chuẩn này" … "Cường độ phun và áp lực của đầu phun chủ đạo phải phù hợp với thông số theo tài liệu kỹ thuật của nhà sản xuất." … "cũng như các ổn thất cục bộ (bao gồm cả trong bộ điều khiển) trong mạng đường ống." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:541,543,545,547,553`
- `[C19]` TCVN 7336:2021 B.2.1 — "Các đầu phun trên đường ống phân phối của hệ thống chữa cháy thường được bố trí đối xứng, bất đối xứng, theo vòng đối xứng hoặc vòng không đối xứng (Hình B.1)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:563`
- `[C20]` TCVN 7336:2021 B.2.2 — "Lưu lượng nước chữa cháy (dung dịch chất tạo bọt) qua đầu phun chủ đạo nằm trong khu vực tính toán được xác định theo công thức:" … "q1 = 10 · K · √P" … "K - hệ số hiệu suất của đầu phun, được lấy từ tài liệu kỹ thuật, l/(s.MPa^0,5 );" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:571,573,579`
- `[C21]` TCVN 7336:2021 B.2.5 — "Tổn thất P1-2 ở đoạn L1-2 được xác định theo công thức:" … "P1-2 = Q²1-2 · L1-2 / (100 · K_T)   hoặc   P1-2 = A · Q²1-2 · L1-2 / 100" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:599,601`
- `[C22]` TCVN 7336:2021 B.2.8 — "Áp suất tại đầu phun 2:" … "P2 = P1 + P1-2" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:671,673`
- `[C23]` TCVN 7336:2021 B.2.9 — "Lưu lượng tại đầu phun 2:" … "q2 = 10 · K · √P2" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:675,677`
- `[C24]` TCVN 7336:2021 Bảng B.1 — "Bảng B.1- Sức cản đơn vị ở các mức độ nhám khác nhau của ống" … "| 100 | 105 | 0,0002674 | 0,000187 | - |" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:611,622` (10 hàng: JSON `b1`)
- `[C25]` TCVN 7336:2021 Bảng B.2 + CHÚ THÍCH — "Bảng B.2- Đặc tính thủy lực của đường ống" … "Đặc tính thủy lực của đường ống K_T, x 10⁻⁶ l⁶/s²" … "CHÚ THÍCH: Các ống có thông số được đánh dấu bằng" … "được sử dụng trong các mạng đường cấp nước bên ngoài." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:626,628,667` (34 hàng: JSON `b2`)
- `[C26]` TCVN 7336:2021 B.2.10.1, B.2.10.4, B.2.10.6 — "Q2-a = q1 + q2" … "Pa = P2 + P2-a" … "QI = 2 · Q2-a" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:683,695,701`
- `[C27]` TCVN 7336:2021 B.2.10.9–B.2.10.13 — "BpI = Q²I / Pa" … "Pb = Pa + Pa−b" … "QII = √( Bp1 · Pb )" … "Việc tính toán tất cả các hàng tiếp theo để có được lưu lượng nước tính toán (thực tế) và áp suất tương ứng được thực hiện tương tự như tính toán của hàng II." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:711,719,723,725`
- `[C28]` TCVN 7336:2021 B.2.11.3, B.2.11.4 — "Vì không thể có hai áp suất khác nhau tại một điểm, nên lấy giá trị áp suất lớn hơn Pa và xác định lưu lượng được điều chỉnh (đã điều chỉnh) cho nhánh phải Q3-a:" … "Q3-a = Q'3-a · √( Pa / P'a )" … "QI = Q2-a + Q3-a" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:733,735,739`
- `[C29]` TCVN 7336:2021 B.2.12 — "Tính toán mạng vòng đối xứng và bất đối xứng" … "Mạng vòng đối xứng và không đối xứng (Hình B.1, phần C và D) được tính toán tương tự như mạng lưới cụt, nhưng ở mức 50% lưu lượng nước tính toán cho mỗi nửa vòng." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:741,743`
- `[C30]` TCVN 7336:2021 B.3.1 — "Tính toán hệ thống chữa cháy tự động Sprinkler với điều kiện:" … "QH ≤ QC" … "QH- Lưu lượng cần thiết của hệ thống theo bảng 1, 2, 3 của tiêu chuẩn này;" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:749,751,755`
- `[C31]` TCVN 7336:2021 B.3.2 — "n ≥ S / Ω" … "Ω - khu vực tính toán theo thiết kế được bảo vệ bởi một đầu phun:" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:761,769`
- `[C32]` TCVN 7336:2021 B.3.3 + Bảng B.3 — "Đường kính của các phần riêng biệt của đường ống phân phối có thể được chọn theo số lượng đầu phun được lắp đặt trên nó." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:775` (bảng: JSON `b3`, dòng 779–782)
- `[C34]` TCVN 7336:2021 B.3.4 — "Do áp suất của mỗi đầu phun là khác nhau (đầu phun chủ đạo có áp suất thấp nhất), nên cần xem xét lưu lượng của mỗi đầu phun trong tổng số n đầu phun." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:784`
- `[C40]` TCVN 7336:2021 B.3.8 — "Đối với đường ống nước chữa cháy kết hợp (hệ thống họng nước chữa cháy trong nhà và hệ thống chữa cháy tự động), được phép lắp đặt chung cụm bơm, với điều kiện cụm bơm này có lưu lượng bằng tổng lưu lượng của từng hệ thống:" … "Q = QCCTĐ + QTN" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:810,812`
- `[C41]` TCVN 7336:2021 B.3.9 — "PB = PDĐ1 + PDĐ2 + Σ PCB1 + PCB2 + PĐP + Z − PH = PCT − PH" … "Z – Áp suất do chênh lệch độ cao giữa đầu phun với trục của bơm chữa cháy), MPa; Z = H/100" … "PH – áp suất ở đầu vào của máy bơm chữa cháy, MPa" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:818,834,836`
- `[C42]` TCVN 7336:2021 B.3.10 — "đến máy bơm chữa cháy (hoặc thiết bị cấp nước khác) tổn thất áp lực được tính toán theo chiều dài đường ống có tính đến tổn thất cục bộ, bao gồm các thiết bị điều khiển (van tín hiệu, van)." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:838`
- `[C43]` TCVN 7336:2021 B.3.11 — "Tổn thất áp lực trong đường ống chính được xác định bằng cách tính tổng tổn thất áp lực từng đoạn ống bằng các công thức:" … "∆Pi = Q² · Li / (100 · KT)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:840,842`
- `[C44]` TCVN 7336:2021 B.3.12 — "Tổn thất cục bộ tại các thiết bị điều khiển của hệ thống PCB2, m, được xác định theo công thức" … "PCB2 = ξCB2 · γ · Q² = (ξVTH + ξK) · γ · Q²" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:854,858`
- `[C45]` TCVN 7336:2021 B.3.13 — "Trong tính toán gần đúng, tổn thất cục bộ (bao gồm cả tổn thất trong bộ điều khiển) được giả định bằng 20% tổn thất dọc đường mạng lưới đường ống" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:872`
- `[C45b]` TCVN 7336:2021 B.3.14 — "Việc tính toán được thực hiện sao cho áp suất tại bộ điều khiển không vượt quá 1 MPa, trừ khi có quy định khác theo thông số kỹ thuật." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:874`
- `[C46]` TCVN 7336:2021 B.3.15 — "Đối với nhóm đối tượng bảo vệ (Phụ lục A), phải tính thời gian chữa cháy theo Bảng 1." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:876`
- `[C47]` TCVN 7336:2021 B.3.16 — "Thời gian làm việc của hệ thống họng nước chữa cháy trong nhà kết hợp với hệ thống chữa cháy tự động phải lấy bằng thời gian của hệ thống chữa cháy tự động." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-thuy-luc.md:878`
- `[C60]` QCVN 10:2025 H.1.3.3 — "Thời gian chữa cháy phải lấy là **3 h**, ngoại trừ những quy định dưới đây:" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:101`
- `[C61]` QCVN 10:2025 H.2.1 — "Nhà ở, nhà công cộng, nhà hành chính – phụ trợ của công trình công nghiệp phải lắp đặt hệ thống họng nước chữa cháy với lưu lượng nước tối thiểu để chữa cháy xác định theo Bảng H.5; đối với nhà sản xuất và nhà kho thì xác định theo Bảng H.6." … "Khi xác định lưu lượng nước chữa cháy cần thiết, phải căn cứ vào chiều cao tia nước đặc và đường kính đầu lăng phun chữa cháy xác định theo Bảng H.7." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:140,141`
- `[C62]` QCVN 10:2025 Bảng H.5 — "Bảng H.5 – Số tia phun chữa cháy và lưu lượng nước tối thiểu đối với hệ thống họng nước chữa cháy" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:145` (16 hàng: JSON `h5`)
- `[C63]` QCVN 10:2025 Bảng H.5 CHÚ THÍCH 1, 2 — "mỗi tia 5 L/s." … "khi thể tích khoang cháy từ 500 đến 5 000 m³: 2 lăng phun và 2,5 L/s cho một tia phun; khi thể tích khoang cháy lớn hơn 5 000 m³: 2 lăng phun và 5 L/s cho một tia phun." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:170,171` (JSON `h5_them`)
- `[C64]` QCVN 10:2025 Bảng H.6 — "Bảng H.6 – Số tia phun chữa cháy và lưu lượng nước tối thiểu cho chữa cháy trong nhà đối với nhà sản xuất và nhà kho" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:173` (10 hàng × 2 khối tích: JSON `h6`)
- `[C65]` QCVN 10:2025 H.2.2 — "đối với phần nhà nằm ở chiều cao PCCC trên 50 m phải lấy tương ứng là 4 tia, mỗi tia 2,5 L/s, đối với nhà nhóm F5 hạng nguy hiểm cháy nổ A, B, C có chiều cao PCCC trên 50 m lấy tương ứng là 4 tia, mỗi tia 5 L/s." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:207`
- `[C66]` QCVN 10:2025 H.2.3 — "lưu lượng nước tối thiểu để tính toán công suất máy bơm và lượng nước dự trữ cho chữa cháy xác định theo Bảng H.6 phải được tăng thêm tùy từng trường hợp như sau:" … "phải tăng thêm 5 L/s;" … "phải tăng thêm 5 L/s với nhà có khối tích đến 10 000 m³." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:208,209,210`
- `[C67]` QCVN 10:2025 H.2.4 — "Số tia phun chữa cháy cho mỗi điểm cháy lấy là 2 tia đối với các công trình có yêu cầu số tia phun bằng hoặc lớn hơn 2." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:211`
- `[C68]` QCVN 10:2025 Bảng H.7 — "Bảng H.7 – Lưu lượng nước chữa cháy phụ thuộc theo chiều cao tia nước đặc và đường kính đầu lăng phun chữa cháy" … "Mỗi ô là lưu lượng lăng phun (L/s), sau đó là áp suất (MPa) của họng nước chữa cháy với chiều dài cuộn vòi 10 m / 15 m / 20 m." … "| 6 | - | - | 2,6 | 0,092 / 0,096 / 0,100 | 3,4 | 0,088 / 0,096 / 0,104 |" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:186,187,189` (36 ô: JSON `h7`)
- `[C69]` QCVN 10:2025 H.2.7 — "Chiều cao tối thiểu và bán kính hoạt động của tia nước đặc chữa cháy phải bằng chiều cao của khu vực, tính từ sàn đến điểm cao nhất của xà (trần), nhưng không nhỏ hơn các giá trị sau:" … "có chiều cao PCCC đến 50 m không nhỏ hơn **6 m**;" … "Đối với nhà ở có chiều cao PCCC trên 50 m không nhỏ hơn **8 m**;" … "có chiều cao PCCC trên 50 m không nhỏ hơn **16 m**;" … "Đối với hầm đường bộ không nhỏ hơn **6 m**." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:214,215,216,217,218`
- `[C70]` QCVN 10:2025 H.2.7 CHÚ THÍCH 1 — "Áp suất của họng nước chữa cháy phải được tính toán tổn thất của cuộn vòi chữa cháy dài 10, 15 và 20 m." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:219`
- `[C71]` QCVN 10:2025 H.2.7 CHÚ THÍCH 2 — "Để nhận tia nước đặc lưu lượng đến 4 L/s thì sử dụng họng nước chữa cháy DN 50, đối với lưu lượng lớn hơn phải sử dụng họng DN 65." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:220`
- `[C72]` QCVN 10:2025 H.2.6 — "Áp suất thủy tĩnh trong hệ thống nước sinh hoạt – chữa cháy đo tại các thiết bị vệ sinh – kỹ thuật đặt ở mức nước thấp nhất không được vượt quá **0,45 MPa**." … "Khi áp suất giữa van và đầu nối của họng nước chữa cháy lớn hơn 0,45 MPa thì phải có giải pháp giảm áp lực dư." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:213`
- `[C73]` QCVN 10:2025 H.2.9 — "Đối với nhà, công trình chỉ trang bị hệ thống họng nước chữa cháy trong nhà thì thời gian làm việc của họng nước là **1 h**. Đối với hệ thống họng nước chữa cháy trong nhà của các nhà, công trình có trang bị hệ thống chữa cháy tự động bằng nước thì thời gian làm việc của họng nước lấy bằng thời gian làm việc của hệ thống chữa cháy tự động." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:222`
- `[C74]` QCVN 10:2025 H.2.11 gạch 3 + CHÚ THÍCH 2 — "nhà sản xuất và nhà công cộng có từ 2 tia nước tính toán trở lên cho mỗi điểm thì phải bố trí 2 tia phun từ 2 tủ chữa cháy khác nhau (2 ống đứng khác nhau)." … "CHÚ THÍCH 2: Số tia nước từ mỗi tủ không được lớn hơn 2." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:227,229`
- `[C75]` QCVN 10:2025 H.2.12 — "Các họng nước chữa cháy được lắp đặt sao cho miệng họng nằm ở độ cao **1,20 m ± 0,15 m** so với mặt sàn" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:231`
- `[C76]` QCVN 10:2025 H.2.15 — "Tại các khu vực được bảo vệ bằng hệ thống chữa cháy tự động, cho phép lắp đặt họng nước chữa cháy trong nhà trên các đường ống DN 65 hoặc lớn hơn, sau cụm van điều khiển của hệ thống sprinkler bằng nước." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:234`
- `[C80]` TCVN 4513:1988 6.19 — "`h = Kp · q² · l`" … "| 50 mm | 0,012 |" … "| 66 mm | 0,00385 |" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-muc-6-19.md:6,18,19` (JSON `kp_voi`)
- `[C81]` QCVN 10:2025/BCA 2.3.1 — "Đối tượng trang bị hệ thống cấp nước chữa cháy ngoài nhà được quy định tại Phụ lục C." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-nuoc-chua-chay.md:6`
- `[C82]` QCVN 10:2025/BCA 2.3.2 — "Cho phép không trang bị hệ thống cấp nước chữa cháy ngoài nhà khi nhà, công trình nằm trong bán kính **400 m** tính từ trụ cấp nước chữa cháy hoặc từ bến lấy nước của các nguồn nước tự nhiên hoặc nhân tạo … và lưu lượng/trữ lượng nước chữa cháy bảo đảm theo quy định." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-nuoc-chua-chay.md:7`
- `[C83]` QCVN 10:2025/BCA Bảng C.1 — "Bảng C.1 – Quy định về trang bị hệ thống cấp nước chữa cháy ngoài nhà" … "| 1 | Nhà khám, chữa bệnh, lưu trú bệnh nhân của bệnh viện | Cao từ 5 tầng trở lên hoặc tổng diện tích sàn từ 3 000 m² trở lên |" … "| 2 | Chợ hạng 1, chợ hạng 2, trung tâm thương mại | Không phụ thuộc vào quy mô |" … "| 3 | Nhà ga hành khách, nhà ga hàng hóa thuộc cảng hàng không; nhà kỹ thuật máy bay; cảng, bến thủy nội địa cấp đặc biệt, cấp I; bến cảng biển cấp đặc biệt, cấp I; cảng cá loại I, loại II; cảng cạn; nhà ga hành khách, nhà ga hàng hóa, đề-pô (depot) đường sắt; nhà ga hành khách, đề-pô (depot) đường sắt đô thị; trạm dừng nghỉ (1) | Không phụ thuộc quy mô |" … "| 10 | Khu dân cư trong đô thị và nông thôn; khu đô thị, khu nhà ở, khu công nghiệp, cụm công nghiệp, khu du lịch, khu nghiên cứu, đào tạo, khu thể dục, thể thao | Không phụ thuộc quy mô |" … "(3) Không yêu cầu đối với các nhà, công trình nằm trong các khu công nghiệp, cụm công nghiệp." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-nuoc-chua-chay.md:57–72` (đủ 13 dòng + 3 chú thích)
- `[C84]` QCVN 10:2025/BCA H.1.5.3 — "Thể tích nước chữa cháy trong bồn, bể phải được tính toán để bảo đảm: thực hiện việc cấp nước chữa cháy từ trụ nước ngoài nhà và các hệ thống chữa cháy khác; cung cấp cho các thiết bị chữa cháy chuyên dụng (sprinkler, drencher và tương tự) không có bể riêng; lượng nước tối đa cho sinh hoạt và sản xuất trong suốt quá trình chữa cháy." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:128`
- `[C85]` QCVN 10:2025/BCA H.1.3.3 (ngoại lệ) — "Đối với nhà bậc chịu lửa I, II với kết cấu và lớp cách nhiệt làm từ vật liệu không cháy có các khu vực thuộc hạng nguy hiểm cháy D và E lấy là 2 h;" … "Đối với công trình nhà trẻ, trường mẫu giáo, mầm non và cơ sở giáo dục mầm non khác theo quy định của pháp luật về giáo dục, nhà thuộc nhóm nguy hiểm cháy theo công năng F4.1, F4.3 ở khu vực nông thôn, có bậc chịu lửa I, II với kết cấu và lớp cách nhiệt làm từ vật liệu không cháy cao không quá 3 tầng, diện tích xây dựng đến 500 m² lấy là 1 h;" … "Đối với kho dạng hở chứa vật liệu từ gỗ – không nhỏ hơn 5 h;" … "Đối với các nhà có yêu cầu về lưu lượng cho cấp nước chữa cháy ngoài nhà quy định tại Bảng H.2, Bảng H.3, Bảng H.4 đến 15 L/s (cho nhà nhóm F1, F2, F3, F4) và đến 20 L/s (cho nhà nhóm F5) thì thời gian chữa cháy của chúng lấy là 1 h." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:102,103,105,106`
- `[C86]` QCVN 10:2025/BCA H.1.4.7 — "Các nhà, công trình được quy định tại mục 1 đến mục 9 Phụ lục C phải bố trí các trụ cấp nước chữa cháy bảo đảm bán kính phục vụ theo phương ngang không lớn hơn **400 m** tính đến mọi điểm của nhà." … "Các công trình được quy định tại mục 10 của Phụ lục C phải bố trí trụ cấp nước chữa cháy ngoài nhà dọc theo đường giao thông bảo đảm khoảng cách tối đa giữa các trụ là **150 m**." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:121,122`
- `[K1]` Quy tắc người dùng đã chốt (KHÔNG phải văn bản) — "H8 **Smin** (Bảng 1) và H9 **Stt** (diện tích tính toán THỰC TẾ = diện tích các đầu hoạt động bố trí trên bản vẽ) là hai số khác nhau" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:11`
- `[K2]` Quy tắc người dùng đã chốt — "H13 **Ω = Stt / ntt,tk** (công thức, diện tích bảo vệ thực tế của 1 đầu), phải ≤ 12 m² (nhóm 1–3) hoặc ≤ 9 m² (nhóm 4–7)" … "H15 **q1min = Ω × imin**" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:13,14`
- `[K3]` Quy tắc người dùng đã chốt — "**Qsp = Qmintt (H11)** (người dùng chốt 2026-11-05)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:15`
- `[K4]` Quy tắc người dùng đã chốt (mạch vòng) — "tính bình thường tới nút cuối vùng (n), sau n mỗi nửa vòng mang ½ lưu lượng về trạm bơm (gần đúng, tập huấn C07)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:22`
- `[K5]` Quy tắc người dùng đã chốt (vùng tính) — "các nhánh xa (chứa đầu chủ đạo) lấy đầy đủ, hàng cuối chỉ lấy các đầu gần nút ống chính nhất" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:23`
- `[K6]` Quy tắc người dùng đã chốt (trục cấp) — "công trình có sprinkler thường là 2 trục cấp, mỗi trục mang ½ lưu lượng tới mạng vòng" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:24`
- `[K7]` Quy tắc người dùng đã chốt (họng) — "tại nút họng rẽ ra, áp cần PVT = áp lăng + tổn thất cuộn vòi + tổn thất ống nhánh + Z; áp cột bơm theo max(đường sprinkler, đường họng)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:41`
- `[K8]` Quy tắc người dùng đã chốt (cục bộ) — "B.3.13 chỉ 20% tổn thất dọc đường → 20% × (PJ − P1)." — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:45`
- `[K9]` Quy tắc người dùng đã chốt (nhiều vị trí) — "kết quả chọn bơm lấy Q lớn nhất và H lớn nhất của hai trường hợp (bơm Qmax, Hmax)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:58`
- `[K10]` Quy tắc người dùng đã chốt (vòi) — "Kp (I166) = 0,012 cho vòi DN50 (TCVN 4513-1988 mục 6.19, như mẫu)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:78`
- `[K11]` Quy tắc người dùng đã chốt (họng chung mạch) — "CHUNG (tủ lấy nước từ ống vòng/cụt sprinkler) thì ống mang (Qsp + QVT), chia 2 nếu vòng, so áp PVT tại nút nối (lấy max)" — `01_TRI_THUC/08_CHUA_CHAY_NUOC/kiem-bang-tinh-thuy-luc-7336.md:25`

## 10. Đối chiếu Excel tham khảo
- **Excel mẫu dự án** `08_BANG_TINH/thuy_luc/MAU_THUY_LUC_7336.xlsx` (qua lõi web `04_BACKEND/shared/src/thuy_luc.ts`): chế độ tính nhanh chép nguyên lõi, ca TT4 trùng tới 1e-6
  (tắt Sửa R4). Đã sửa so với mẫu gốc: F106 dùng áp nút b (B.2.10.12, [KBT:49]); cục bộ 20 % trên (PJ − P1) [KBT:45]. Plugin khác lõi web ở: PB_m hệ số 100 ở cả hai chế độ (web 101,972; chốt 18/12); Q ngoài nhà chỉ cộng khi thuộc diện (web luôn cộng); chế độ bản vẽ còn khác ở:
  so áp họng tại NÚT RẼ trước đường về bơm (web: sau đoạn vòng đầu); bể theo t Bảng 1 + 3 h ngoài nhà (web: 60 phút + 2 h); chọn số đầu Ω theo bố trí (web: 12/9 cố định).
- **Plugin tham khảo `07_CAD/20_Tinh_PCCC` (khảo sát E mục 3.2)** — vì sao số khác: 20_ sinh ống giả thay mạng quét; ghi đè Stt = Smin; vùng tính đặt tâm tại đầu chủ đạo
  (C07: đi từ đầu chủ đạo về nguồn, hàng cuối lấy đầu gần nút); đầu chủ đạo theo Manhattan; Z trừ cốt sàn thấp nhất thay vì trục bơm; mạch vòng chia đôi cả đoạn về bơm;
  so áp họng sau đoạn cấp đầu bất kể họng nối ở đâu; hàng sau coi giống hàng I; kiểm 0,4 MPa bằng PB tại bơm; thời gian họng mạch riêng 1 h dù có sprinkler (trái H.2.9);
  bảng số viết cứng trong mã. Plugin 19_ sửa các điểm trên (giữ cách trình bày sổ bước + HTML).
- **Excel tham khảo ổ D** (`D:\$.4. QC - TCVN\8_TAILIEUHOCTAP\07_Bang tinh Excel`): chỉ đối chiếu, không phải căn cứ (kết quả soát: `00_QUAN_LY_DU_AN/khao_sat/C1_nuoc_bom.md`).
