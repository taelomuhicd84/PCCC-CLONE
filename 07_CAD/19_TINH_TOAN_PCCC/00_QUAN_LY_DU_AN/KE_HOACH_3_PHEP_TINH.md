# Kế hoạch ba phép tính mới: 14 tăng áp – bù khí, 17 độ rọi exit / đèn sự cố, 18 âm thanh báo cháy – loa

Soạn 25/12/2026 (máy ADMIN) sau khi đọc khảo sát C2, C4, Phụ lục D QCVN 06, TCVN 13456, H.4 QCVN 10, 5.11.2 TCVN 7568-14 và khung `05_NEN_TANG_TINH`. Chưa có mã C# nào.

## 0. Lời giao và quyền
- Người dùng giao 25/12: "thêm tính năng và hạng mục tính toán bù khí-tăng áp (buồng thang, buồng đệm thang máy), thêm tính năng và hạng mục tính toán độ rọi exit-em, thêm tính năng và hạng mục cường độ âm thanh của thiết bị báo cháy và loa PCCC".
- Người dùng gửi một hồ sơ CAD làm tham khảo tính tăng áp – bù khí. Bản sao: `C:\TKPCCC_THU\ta_mau\goc.dwg`; phần đã bóc (số liệu, phương pháp, cách vẽ, bản vẽ thử): `12_KET_QUA/TANG_AP_MAU/BOC_TACH.md` (không commit). Bản vẽ khách: không đưa tên công trình vào repo.
- Người dùng cho phép (25/12): mở AutoCAD thật, gặp hộp thoại thì tự bấm OK / Yes. Vẫn chỉ mở bản sao và không đụng bản vẽ người dùng đang mở.

## 1. Quy ước chung cho cả ba
- Thư mục: `14_TANG_AP_BU_KHI/`, `17_DO_ROI_SU_CO/`, `18_AM_THANH_BAO_CHAY/`, mỗi cái `cad/` + `ui/`, theo mẫu phép tính 16 (gọn nhất) và 13 (quét vùng). Danh mục phần phải thêm: skill `tkpccc-tinh-toan-pccc`, mục "Thêm phép tính mới".
- Phiên 13 hút khói đang chạy ở worktree riêng: không sửa file nào của `13_HUT_KHOI_BU_KHI/`. Bù khí đặt ở 14 vì 13 ghi rõ "bảng này chưa tính"; 14 chỉ đọc lưu lượng hút từ `PhienHutKhoi` nếu có kết quả, không có thì người dùng gõ.
- `07_CAD/20_Tinh_PCCC` (âm thanh, exit) chỉ để tham khảo công thức, đã bị người dùng loại khỏi plugin (18/12 #13): không chép mã. Hai chỗ nó sai so với nguyên văn, đừng lặp lại: lấy 65 dBA của còi áp cho loa; đổi "độ rọi trung bình dọc tâm ≥ 1 lux" thành độ rọi nhỏ nhất.
- Plugin tự làm tối đa (dặn 24/12): một lệnh quét mặt bằng ⇒ tự nhận phòng, tự phân loại theo tên, tự lấy thiết bị ⇒ tính ⇒ đề xuất chỗ thiếu ⇒ người dùng soát, gõ đè. Số máy tự chọn phải in ra và ghi nguồn.
- Trị số quy chuẩn chỉ lấy từ JSON có `nguon` + `nguyen_van`. Trị số theo thông lệ thì để ô sửa được, nhãn "quy ước", không gọi là tiêu chuẩn. Thông số thiết bị (dB, lm, cd) chỉ vào thư viện khi có catalogue của hãng kèm nguồn; không có thì để trống bắt nhập.
- Đầu ra mỗi phép tính: bảng trên bản vẽ, thuyết minh HTML, nút ?; 17 và 18 thêm bản đồ màu trên bản vẽ và ảnh PNG trong thuyết minh.

## 2. Nền chung, làm trước rồi commit làm gốc cho ba nhánh (`05_NEN_TANG_TINH/cad`)
- `LuoiMoPhong` (thuần): lưới điểm trong đa giác có lỗ, bước sửa được; tia nguồn – điểm có cắt tường / cửa đóng không (chỉ mục ô lưới); nhỏ nhất, trung bình, lớn nhất; đường đồng mức; điểm xấu nhất; thang màu theo ngưỡng.
- `AnhMoPhong` (GDI+, dùng lại `VeGdi`): PNG bản đồ màu, viền phòng, tường, thiết bị, đường đồng mức, chú giải.
- `QuetPhongTinh` (CAD): từ vùng chọn ra danh sách phòng (đa giác, lỗ, tên, cửa, đoạn tường) bằng nhận vùng sẵn có; xem `QuetHk.cs`, `NhanVung.cs`, `KhoiCung.cs` để gọi, không viết lại. Phân loại theo tên dùng `PhanLoaiHk` nếu gọi được mà không sửa nó.
- `VeMoPhong` (CAD): bản đồ màu, đường đồng mức, chú giải trên layer riêng, có dấu XData để vẽ lại thì thay bản cũ.
- Ca thử nền: phòng chữ L có tường chắn, phòng có lỗ, hai nguồn đối xứng.

## 3. Phép tính 14: tăng áp – bù khí
Căn cứ: QCVN 06 Phụ lục D, D.10 – D.14.5 (`01_TRI_THUC/06_CHONG_KHOI/qcvn06-phu-luc-d.md`). Công thức rò khe: EN 12101-6 Phụ lục A, trích ở `khao_sat/C2_khoi_thong_gio.md` mục TA1 – TA4 (tham khảo, không thay QCVN).

| Hệ | Bắt buộc | Tính lưu lượng |
|---|---|---|
| Buồng thang N2 | D.10 c, D.11 b, D.12 | lấy lớn hơn: (1) cửa tầng cháy mở, (2) cửa ra ngoài trời mở, các cửa khác đóng |
| Khoang đệm, sảnh thang máy hầm, đệm thang máy chữa cháy | D.10 b, d, e, f, g, h, j, k, l, m; D.11 | cửa mở: v ≥ 1,3 m/s ở các chỗ D.11 nêu; cửa đóng: 20 – 50 Pa; chỉ cấp tầng cháy |
| Giếng thang máy | D.10 a, D.11 a, D.12 c | mọi cửa đóng trừ tầng dừng chính |
| Bù khí hành lang, gian phòng có hút khói | D.1.6, D.10 i, D.13 f, D.14.5 | theo lưu lượng hút, đổi qua khối lượng |

- Rò khe: `Q = 0,83·Ae·ΔP^(1/2)` (m³/s); song song `Ae = ΣAi`; nối tiếp `Ae = (Σ1/Ai²)^(−1/2)`. Khe cửa mặc định theo bảng A.3 EN (0,01; 0,02; 0,03; cửa thang máy 0,06 m²), sửa được.
- **Hai cách tính, chọn được cho từng hệ; bảng kết quả luôn in cả hai số để so.** Mặc định là cách B (người dùng chốt 26/12).
  - **Cách A, theo bảng tính nhúng trong hồ sơ mẫu người dùng gửi 25/12** (BS 5588-4 / EN 12101-6: cửa mở theo vận tốc, cửa đóng theo khe hở):
    - Buồng thang bộ (I.4 của bảng mẫu): `Q = n1·v·S + n2·1,5·Ae·0,83·√ΔP`; `Ae = Ae0·(chu vi khe cửa / 5,6)`. Số mẫu: n1 = 2 cửa mở, cửa 0,9 × 2,2 m (S = 1,98 m²), v = 1,3 m/s, n2 = 12 cửa đóng, Ae0 = 0,02 m², ΔP = 30 Pa ⇒ 5,148 + 1,800 = 6,948 m³/s.
    - Giếng thang máy (I.1): `Q = n_mở·v·S + n_đóng·1,5·Ae·0,83·√ΔP`. Số mẫu: 1 cửa mở, v = 2 m/s, S = 2 m², 26 cửa đóng, Ae = 0,06 m², ΔP = 30 Pa ⇒ 4 + 10,64 = 14,64 m³/s.
    - Phòng đệm, sảnh thang máy, khoang đệm N3 (I.2, I.3): `Q = Σ nᵢ·0,827·Sᵢ·√ΔP` (cửa mở vào, cửa mở ra, cửa thang máy). Số mẫu: 14 cửa 0,02 m² + 27 cửa thang máy 0,06 m² ở 30 Pa ⇒ 8,606 m³/s; 2 cửa 0,02 + 2 cửa 0,01 ⇒ 0,272 m³/s.
    - Bốn đáp số trên là ca thử hồi quy. Điểm phải báo cho người dùng: bảng mẫu gán 0,02 cho cửa mở VÀO vùng tăng áp và 0,01 cho cửa mở RA, ngược với bảng A.3 EN 12101-6 trong khảo sát C2; phòng đệm của bảng mẫu không tính cửa mở 1,3 m/s mà D.11 đòi.
  - **Cách B, theo chữ QCVN 06 D.11**: giữ 20 Pa khi cửa mở, `Q = 0,83·A_mở·√20 + rò cửa đóng`, hai trường hợp D.11 b lấy số lớn hơn.
  - Hệ nào D.11 đòi 1,3 m/s qua cửa mở thì cả hai cách đều phải kiểm; cửa hai cánh theo D.12 b.
- Van xả áp: lượng thừa khi mọi cửa đóng, `A = Q_thừa / (0,83·√50)`, vì D.12 a, d khống chế 50 Pa. Lực mở cửa theo EN A.26, giới hạn 100 N (tham khảo). Dự phòng rò ống 15 % (EN 15.2.12, ô sửa được).
- Áp theo tầng: chênh do nhiệt độ `Δρ·g·h`, chỉ xét khi người dùng gõ nhiệt độ trong / ngoài; để trống thì ghi rõ là không xét.
- Cột áp quạt: gọi lại phần tính tuyến ống của 13 (`CotApHk`) cho trục đứng + miệng tầng bất lợi nhất; thêm 50 Pa áp dư. Không gọi được mà không sửa 13 thì ghi nợ và cho gõ.
- Bù khí: `Ga = tỉ lệ·Gkhói`, `ρ = 353/(273+t)`; cửa bù tự nhiên `A ≥ La/6` (6 m/s, D.14.5 a, chỉ với lỗ người thoát qua), nằm dưới lớp khói; miệng cấp cách miệng hút ≥ 1,5 m theo phương đứng (D.13 f). Tỉ lệ 85 – 95 % là khuyến nghị G.7.1 TCVN 5687 cho không gian thể tích lớn: để ô sửa được, ghi rõ phạm vi.
- Kiểm D.13: cửa lấy gió cách cửa xả khói ≥ 5 m; cấp EI của ống và van theo hệ (chỉ nêu yêu cầu, không tự kết luận đạt).
- Quét: tên phòng (thang, đệm, sảnh thang máy, hành lang), cửa của phòng đó và bề rộng, diện tích; số tầng và cao tầng gõ hoặc đọc từ chữ trên khung. Vẽ: bảng kết quả + sơ đồ nguyên lý (trục đứng, quạt, miệng từng tầng, van xả áp) theo cách vẽ của hồ sơ mẫu.
- Lệnh: `PCCC_TT_TANGAP`, `PCCC_TT_TANGAP_VE`.
- Đối chứng: tính lại các hệ của hồ sơ mẫu; nêu chênh lệch và lý do.

## 4. Phép tính 17: độ rọi đèn sự cố, exit
Căn cứ: TCVN 13456:2022 (`01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md`), QCVN 10 mục 2.2.
- `E = Σ I(θ)·cosθ·MF / D²`, chỉ tia trực tiếp, tường chặn tia. `I(θ) = I0·cos^m θ`, `m = −ln2 / ln cos(β/2)`, `I0 = (m+1)·Φ / 2π`; có I0 hoặc bảng cường độ của hãng thì dùng thẳng. MF là quy ước, sửa được.
- Kiểm: đường thoát nạn rộng ≤ 2 m: trung bình dọc tâm ≥ 1 lux, dải giữa rộng nửa bề ngang ≥ 0,5 lux (5.1.2); khoảng trống trừ viền 0,5 m ≥ 0,5 lux (5.1.3); lớn nhất / nhỏ nhất ≤ 40 (5.1.4); chỗ đặt phương tiện PCCC ngoài đường thoát nạn ≥ 5 lux (5.1.6); chói theo Bảng 1 (5.1.5); pin ≥ 120 phút (4.5).
- Biển exit: `h = L/Z` (5.2.7), hai biển cách nhau ≤ 25 m (5.2.6), cao 2 – 2,7 m (5.2.8).
- Đường rộng hơn 2 m, góc áp dụng Bảng 1, chữ "lõi" ở 5.1.3: CHƯA CÓ NGUYÊN VĂN ⇒ chỉ cảnh báo, không kết luận KHÔNG ĐẠT.
- Quét block `DEN_SUCO`, `DEN_EXIT` (kể cả đã gán mã bằng `PCCC_GAN`), phương tiện PCCC trong phòng, đường tâm hành lang từ đa giác vùng. Đề xuất: thêm đèn vào điểm xấu nhất rồi tính lại tới khi đạt; vẽ bằng block thư viện, người dùng soát.
- Lệnh: `PCCC_TT_DOROI`, `PCCC_TT_DOROI_VE`.

## 5. Phép tính 18: âm thanh báo cháy, loa
Căn cứ: còi, chuông theo TCVN 7568-14:2025 5.11.2.1; loa theo QCVN 10:2025 Phụ lục H.4. Mỗi hệ kiểm riêng theo bộ của nó, không trộn.
- `L = Lref − 20·lg(r/rref) − ΣΔL`; loa: `Lref = L(1W/1m) + 10·lg P`; cộng nguồn `10·lg Σ10^(Li/10)`.
- Còi: ≥ 65 dBA, vượt ồn ≥ 10, ≤ 105; phòng ngủ ≥ 75, vượt ồn ≥ 15, cửa đóng. Loa: mức tổng (kể ồn nền) ≥ 75 ở cách 3 m, vượt ồn ≥ 15 đo cao 1,5 m, ≤ 120; phòng ngủ mức tổng ≥ 70; đỉnh loa tường ≥ 2,3 m, cách trần ≥ 0,15 m.
- Tường, cửa đóng: CHƯA CÓ NGUYÊN VĂN trị số suy giảm ⇒ mặc định chặn hẳn (mỗi phòng tự đạt), cho gõ ΔL. Ồn nền theo loại phòng là quy ước, sửa được, có nhãn. Ồn > 95 dBA ⇒ nhắc đèn chớp.
- Quét `BC_CHUONG*`, `BC_COI_DEN`, `BC_TOHOP`. Loa chưa có mã trong `03_DU_LIEU/vat_tu.json`: thêm mã và block (nguồn duy nhất cho cả báo giá; chạy `npm test` sau khi thêm). Nhắc khi công trình thuộc Bảng G.1 mà không thấy loa. Đề xuất chỗ thiếu như 17.
- Lệnh: `PCCC_TT_AMTHANH`, `PCCC_TT_AMTHANH_VE`.

## 6. Thứ tự và chia việc
1. Worktree `C:\TKPCCC_THU\Temp\wt_3pt`, nhánh `tinh-3-phep`, cắt từ `main` mới nhất.
2. Song song: một agent làm nền chung (mục 2); một agent tra nguồn (điều khoản còn thiếu ở mục 4, 5; catalogue còi, loa, đèn của hãng, ghi địa chỉ nguồn).
3. Đợt A, không chờ nền: mỗi phép tính một worktree (`wt_14`, `wt_17`, `wt_18`, nhánh `tinh-14`, `tinh-17`, `tinh-18`), một agent viết lõi thuần và một agent viết bộ đối chứng Python độc lập, rồi so hai bên. Đợt B, sau khi có nền: phần quét – vẽ – lệnh và phần giao diện của từng phép tính. Mỗi agent làm luôn tri thức, JSON, mã, ca thử có đáp số tay, trang giao diện; chỉ chạy script của phần mình. File dùng chung (`Lenh.cs` `DS_LENH`, `PackageContents.xml`, `PhanHe.TINH_PCCC`, hướng dẫn, `LUAT.md`, danh sách ca thử) để phiên chính ghép.
4. Soát một lượt, hạn 20 phút mỗi agent: một người tính lại bằng Python độc lập, một người đọc mã, một người thử quét trên bản vẽ thật. Lỗi không sai nhà thật thì ghi nợ.
5. Ghép, cả bộ test một lần, `thu_gui` (được phép mở AutoCAD), dựng gói, gửi ảnh cho người dùng.
- accoreconsole mỗi lúc một tiến trình, giữ mutex `Global\TKPCCC_ACAD`, gọi qua vỏ `C:\TKPCCC_THU\canh\acad`.
- Người dùng dặn 25/12: chạy nhiều agent nhất có thể nhưng không để máy treo, lag, tràn RAM, tràn CPU. Luật máy cho agent: `C:\TKPCCC_THU\Temp\LUAT_AGENT_3PT.md`; việc nặng đi qua cổng `C:\TKPCCC_THU\canh\Cong.exe` (hàng đợi 2 việc thường + 1 accoreconsole, trần RAM mỗi việc, ưu tiên thấp, 8 / 12 luồng).

## 7. Xong khi
- Mỗi phép tính: quét được trên một mặt bằng thật, ra số, ra bảng, ra thuyết minh; 17, 18 có bản đồ màu và PNG đã tự xem bằng mắt; 14 có bảng so với hồ sơ mẫu.
- Test không thêm lỗi so với danh sách chấp nhận ở `TIEN_DO.md`; gói plugin dựng lại; TIEN_DO, LICH_SU, README, skill cập nhật; đã push.

## 8. Chỗ plugin tự quyết, chờ người dùng chốt (đợt A, 25/12)
Tới khi người dùng nói khác, plugin làm như cột giữa.
| Phép tính | Plugin đang làm | Câu hỏi |
|---|---|---|
| 14 | **Người dùng chốt 26/12: mặc định cách B** (theo chữ D.11), cho cả buồng thang, giếng thang máy (giữ 20 Pa khi cửa mở) và khoang đệm (giữ áp khi cửa đóng, chỗ D.11 đòi thì thêm 1,3 m/s); cách A chọn tay. Ví dụ thang 14 tầng: A 7,956 m³/s còn 10,6 Pa; B 10,943 m³/s; giếng 27 cửa: A 14,64, B 13,21 m³/s | Còn hỏi: chọn tay cách A mà không đủ 20 Pa thì CẢNH BÁO hay KHÔNG ĐẠT? |
| 14 | Khe cửa một cánh theo EN 12101-6: mở vào vùng tăng áp 0,01 m², mở ra 0,02 m² | Bảng mẫu gán ngược (phòng đệm 8,606 so với 7,972 m³/s): theo EN? |
| 14 | Cộng 15 % rò ống, dù cửa đóng đã nhân 1,5 (6,948 thành 7,990 m³/s) | Giữ 15 % hay để 0? |
| 14 | Áp 1,3 m/s cho mọi sảnh thang máy tầng hầm; D.11 chỉ nêu gara ngầm | Giữ? |
| 14 | Khoang đệm thang máy chữa cháy (D.10 b) chỉ tính tầng cháy, cửa đóng: bản vẽ mẫu ra 1.726 m³/h | Bảng mẫu cộng rò mọi tầng cùng lúc (14 cửa + 27 cửa thang) ra 31.000 m³/h; D.11 chỉ đòi 1,3 m/s ở lối vào thang N2, N3, thang loại 2, sảnh thang máy hầm: theo chữ D.11 hay theo bảng mẫu? |
| 14 | D.12 d (50 Pa khi hút khói chạy cùng lúc) chỉ nhắc kỹ sư tự kiểm | Có cần ô độ âm của hành lang? |
| 17 | 13 m tới lối ra (5.1.1 f), 25 m giữa hai biển (5.2.6) đo theo lối đi ngắn nhất | Nguyên văn không nói cách đo |
| 17 | 5.1.3: so trị nhỏ nhất vùng lõi với 0,5 lux, một điểm thiếu là KHÔNG ĐẠT; trung bình chỉ in (đổi 25/12 chiều) | Nguyên văn nói cả "trung bình" lẫn "mọi điểm"; hình A.3 (bản chép trên mạng) ủng hộ cách này |
| 17 | Đường thoát nạn rộng hơn 2 m: chia thành các dải không quá 2 m, dải nào cũng phải đạt; đổi sang cách khoảng trống ở ô `DR_RONG_HON` | Chú thích 5.1.2 chỉ có ở bản chép, cho phép cả hai cách |
| 17 | Lóa (Bảng 1): sàn ngang chỉ xét góc 60° tới 90°, thang bộ và đường dốc xét mọi góc | Chỉ có ở bản chép và là chỗ duy nhất nhẹ hơn trước: có bản chính thức thì soát đầu tiên |
| 17 | Hành lang chữ L, T rộng không quá 2 m: trung bình dọc tim gộp mọi nhánh thành một số | Có tách từng nhánh? Nhánh sáng có thể che nhánh tối (trung bình 0,5 tới 1 lux) |
| 17 | 5.1.6: phương tiện nằm trên đường thoát nạn hoặc trong khoảng trống thì không đòi 5 lux | Hiểu chữ "hoặc" như vậy đúng chưa? |
| 18 | Vượt ồn, mốc 65 / 75, trần 105 so bằng mức riêng của còi, không cộng ồn nền; trần 105 áp cả phòng ngủ | Nguyên văn không nói rõ |
| 18 | Loa: 75 dBA ở cách 3 m xét từng loa, có cộng ồn nền | H.4 không nói có cộng loa khác |
| 18 | Tường, cửa, kính chặn hẳn âm nên phòng không có thiết bị là KHÔNG ĐẠT, trừ khi gõ ΔL cửa, ΔL tường | Có muốn đặt sẵn cả ΔL cửa và ΔL tường? Chỉ gõ ΔL cửa thì chỉ chỗ nhìn thẳng qua ô cửa mới nghe được |
| 18 | Còi kêu ngắt quãng: chỉ nhắc trong thuyết minh | Có cần ô tỉ lệ thời gian kêu? |

## 9. Nợ còn lại (25/12 16:10), xếp theo mức hại
1. **Nhận vùng:** `mb_den`: thang trên chia ba mảnh; hành lang dưới cắt đôi ở cửa thang (`TT_HkCuaO` của 13); P. Điện gộp khoảng trước cửa; tam cấp ở sảnh mang tên buồng thang. `mb_am`, `mb_loa`: 4 m hành lang trước thang dưới nằm trong buồng thang, đoạn 2,8 m² bên trái thành vùng riêng.
   Hai bản `_ks`, `tang_dh`: phòng chữ L 20 m² thành "Hành lang" vì `TT_HkGopHanhLang` (13) ghép hai mảnh. `mb_den_ks`: khúc ngoặt ba bậc của thang trên bên phải vẫn đọc thành khối tường 1,05 × 0,34 m, chỉ làm số tối hơn thật. Tên phòng tiếng Anh, tên có chữ "MM2" chưa thử. Chấm tay: `mb_den` 13/21 phòng đúng ranh, `mb_am`, `mb_loa` 16/21.
2. **14:** khoang đệm D.10 b lệch hồ sơ mẫu, chờ người dùng chốt ở mục 8. Cửa vẽ cung bằng polyline chỉ nhận khi tên block hoặc layer có CUA / DOOR.
   Tên mặt bằng máy chưa đọc trọn thì luôn có nhắc, không im lặng: ngày tháng sau chữ HẦM đọc thành "B25"; "8KG", "600X400", "EI 60" nhắc thừa; "TẦNG 3 - 7,20" đọc thành tầng 3 tới 7 và 20; khối mang mã hai chữ cái (CT1, CT2) không được coi là khối; số tầng viết bằng chữ ("TẦNG BA") không đọc. Gõ lại ô Tầng là hết.
3. **13 (phiên khác giữ):** `PCCC_TT_HK_TUDONG` nhìn như làm accoreconsole dừng hẳn trên `tang_dh.dwg` (25/12, 2/2 lần, không có dòng lỗi). Xem lại 02/01/2027: lệnh không dừng; accoreconsole ngừng ghi ra màn hình từ dòng dài quá khoảng 4.000 ký tự, mà dòng kết quả của bản vẽ này dài hơn thế. `TT_In` nay cắt dòng 2.000 ký tự. Thao tác spec `hut_khoi` ghi kết quả ra tệp nên không dính, chạy xong trong 10 giây. Hệ bù khí của 14 chưa thử trên bản vẽ thật. `TachHeHk.cs:21` đọc "TẦNG 2-12A" thành một tầng.
4. **17:** 21 trong 25 mẫu đèn hãng không ghi góc chùm, chọn xong vẫn phải gõ β.
5. **18:** thiết bị và phòng nhận bằng bản sao đã đổi tên block, chưa đi qua `PCCC_GAN`; danh sách block nghi ghi tên block lồng bên trong thay vì block ngoài; không có nút bỏ đề xuất. Hai hình cùng tầng khác loại ("MẶT BẰNG BÁO CHÁY TẦNG 2", "MẶT BẰNG LOA TẦNG 2") trong một cửa sổ: phải sửa `TT_HkTachTang` của 13.
   Tên có chỗ ngủ mà máy không nhận ra (PHÒNG CLUB DELUXE, GIA ĐÌNH, ICU) nằm ở "Phòng khác", đầu thuyết minh kê tên từng phòng; tên có KARAOKE thì phải gõ ồn nền. Tên không ai ngủ mà bị kiểm theo mức khu vực ngủ: SẢNH KHÁCH SẠN, BẾP KHÁCH SẠN, HÀNH LANG CĂN HỘ (nghiêng về an toàn, đổi được Loại phòng).
6. **Khung thử:** khung xem ảnh phóng, kéo viết ba lần (`KhungAnhDr`, trang 14, trang 18): gộp vào `05_NEN_TANG_TINH/ui`. Nhóm `at` của `thu_cad_tinh.ps1` ghi thêm ba block loa vào `PCCC_Blocks.dwg` của worktree (`TK_ThemBlockThieu`): chạy xong `git checkout` file đó.
7. `09_PCCC/05_THONG_KE/cad/BocKhoiLuong.cs:75`: `PCCC_GAN` không chọn được block nằm trong block khác (phiên khác giữ).
8. **Nền mô phỏng, tia qua bậc thang (lượt soát bốn, 25/12 21:00):** vách mỏng dưới 80 mm và khúc vách khoảng 700 × 200 không tô, vẽ đè lên nét bậc: `07_KIEN_TRUC/cad/KhoiCung.cs:1488` không dựng thành khối (phiên khác giữ), tia đi qua mà không nhắc.
   Tường không tô nằm giữa hai vế lưng tựa lưng mà máy gộp thành một vế: tia đi qua, không nhắc. Tường không tô dày đúng bằng bậc, dài tới 3 m, sát đầu vế: vùng máy tự nhận gộp hai phòng qua nó, có nhắc kèm toạ độ và kết luận là CẢNH BÁO. Cách tránh cho cả ba: tô hatch tường.
9. **17:** gara khoảng 6.000 m² bấm Đề xuất mất chừng 18 giây, trong lúc đó chưa bấm Esc được.
10. **18:** các câu nhắc còn lại của lần quét chỉ hiện ở cửa sổ và dòng lệnh, chưa chép hết vào thuyết minh; câu nào làm đổi kết luận thì đã chép.
11. **18:** ĐÃ SỬA 26/12 (`e0f210f`): bảng trên bản vẽ có dòng "Phải soát" như bảng của 17.
12. **14:** dòng "Buồng máy chưa xét" chỉ nằm trong thuyết minh; trên trang, chỗ đó nằm ở phần Lưu ý, kết luận từng hệ không đổi (hệ đã tính vẫn đúng).
13. **Dựng gói:** `07_CAD/build.bat` dòng 60, 117 ghi `nguon_vat_tu.txt` bằng bảng mã của máy, đường dẫn có chữ Việt thì hỏng dấu. Cách sửa dự kiến: `chcp 65001` trước hai dòng `echo`, thử lại cả build trên hai máy.
