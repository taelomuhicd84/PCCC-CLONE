---
name: tkpccc-bang-doi-chieu
description: Bảng đối chiếu PCCC chính thức (A1–A26 hệ thống theo công năng, B1–B14 theo hệ thống, KT kiến trúc theo công năng + chiều cao, KS khảo sát – tư vấn) — chọn bảng, đọc từng dòng không nạp cả file, lập file kết quả doi_chieu.json, giao job cho agent, gộp, kiểm, xuất Excel và markdown. Dùng mỗi khi lập hoặc điền bảng đối chiếu cho khảo sát, tư vấn hay thẩm định, khi cần biết công trình dùng bảng nào, hoặc người dùng nói "bảng đối chiếu", "xuất bảng", "ô Kết luận".
---
# Module: bảng đối chiếu
Phát triển module này: chỉ sửa trong thư mục này.

| File | Việc |
|---|---|
| `data/A*.json`, `data/B*.json`, `data/KT*.json`, `data/index.json` | bảng gốc chép từ SKILL-PCCC-NEW 24743f9 (`03_DU_LIEU/bang`): A, B theo mẫu chính thức Đồng Nai; KT dựng từ bộ bảng cũ theo công năng + chiều cao |
| `data/KS.json` | khung khảo sát – tư vấn của TKPCCC (người dùng chốt 2026-11-02) |
| `scripts/bang_doi_chieu.py` | CLI: danhmuc, chon, khung, dong, tim, lamviec, job, gop, kiem, luat, xlsx, md, bcks |
| `03_DU_LIEU/mau_bao_cao/BCKS_mau.xlsx` (gốc repo) | mẫu báo cáo khảo sát MẶC ĐỊNH (từ BCKS kho hoá chất, chốt 2026-11-06): 8 hạng mục, xem LOGIC BCKS; mẫu cũ `BCKS_mau_4muc.xlsx`, `BCKS_mau_7muc.xlsx` |
| `test/test_bang_doi_chieu.py` | `python -m pytest .claude/skills/tkpccc-bang-doi-chieu/test -q` |

## Chọn bảng
- Khảo sát – tư vấn: `KS`.
- Thẩm định XÂY DỰNG: một bảng `KT` theo công năng + chiều cao PCCC. Thẩm định HỆ THỐNG PCCC: một bảng `A` theo công năng +
  các bảng `B` theo cờ hệ thống (B12 bình + dụng cụ, B13 đèn sự cố + loa, B14 điện PCCC luôn xét; B1 báo cháy, B5 họng nước, B6 sprinkler xét cả khi chưa rõ có hay không).
- `chon --cong-nang "<công năng thực tế + nhóm F>" --cao <m | a-b> --co bao_chay=1,sprinkler=0,…` in bảng + lý do + chuỗi cho `lamviec`.
  `--cao` nhận số ("18,4") hoặc khoảng ước lượng ("15-21"). Thiếu chiều cao, hoặc khoảng vắt mốc (28, 50, 75 m) thì bảng KT có mốc
  KHÔNG được chọn: `xay_dung.ma = null`, `can_chon` liệt kê các bảng, `thieu: ["chieu_cao_pccc_m"]` → xác định chiều cao rồi chạy lại.
  Cờ: bao_chay, bao_chay_dia_chi, tram_bom, ngoai_nha, hong_nuoc, sprinkler, bot_co_dinh, khi_hoa_long, khi_nen, khi, sol_khi (1 có, 0 không, bỏ trống = chưa rõ).

## Lệnh
```
B=.claude/skills/tkpccc-bang-doi-chieu/scripts/bang_doi_chieu.py
python -X utf8 $B khung KT7.1 --tu 60 --den 90          # danh sách dòng ngắn: #idx, TT, nội dung, khoản điều, tra ở
python -X utf8 $B dong KT7.1 "#85"                      # toàn văn một dòng (Quy định, gợi ý, tra ở)
python -X utf8 $B tim KT7.1 "hành lang"
python -X utf8 $B lamviec KT7.1,A5,B1,B12 -o 12_KET_QUA/<da>/doi_chieu.json     # tạo/bổ sung file kết quả
python -X utf8 $B job 12_KET_QUA/<da>/doi_chieu.json KT7.1 --tu 0 --den 70      # -> jobs/KT7.1_0-70.md (toàn văn dòng + điều khoản nguyên văn trích từ 01_TRI_THUC/, 02_DIEU_KHOAN/) + cong_trinh.md, quy_tac_agent.md chung
python -X utf8 $B gop 12_KET_QUA/<da>/doi_chieu.json 12_KET_QUA/<da>/phan/*.json   # số khung đánh lại nối tiếp; KS dùng --giu-so
python -X utf8 $B kiem 12_KET_QUA/<da>/doi_chieu.json      # lỗi (thoát 1) + cảnh báo + đếm theo kết luận
python -X utf8 $B luat 12_KET_QUA/<da>/doi_chieu.json -o 12_KET_QUA/<da>/soat_nguoc.md   # thẩm định: từng kiến nghị cạnh nguyên văn điều, để soát ngược
python -X utf8 $B xlsx 12_KET_QUA/<da>/doi_chieu.json      # -> doi_chieu.xlsx: sheet Tóm tắt + mỗi bảng một sheet
python -X utf8 $B md 12_KET_QUA/<da>/doi_chieu.json --ma KS [--chi-loi] [--cat 300]   # bảng markdown ra file, gửi file (không dán vào chat)
python -X utf8 $B bcks 12_KET_QUA/<da>/doi_chieu.json -o 12_KET_QUA/<da>/BCKS_<tên>.xlsx [--mau <mẫu khác>.xlsx]   # báo cáo khảo sát theo mẫu
```

## Báo cáo khảo sát theo mẫu (`bcks`)
Mặc định điền `03_DU_LIEU/mau_bao_cao/BCKS_mau.xlsx`; người dùng gửi mẫu khác thì truyền `--mau`. Hàng của từng mục đọc theo nhãn cột A của mẫu
(`BCKS_NHAN`); mục có nội dung mà mẫu không có thì lệnh trả về `muc_mau_khong_co` (đưa ý đó vào Tư vấn).

### LOGIC BCKS (người dùng sửa 2026-11-06, thay logic 4 mục 2026-11-03)
Mẫu mặc định `BCKS_mau.xlsx` có 8 hạng mục dưới đây (mẫu 4 mục cũ: `BCKS_mau_4muc.xlsx`). BCKS là bản TÓM GỌN: mỗi mục 1–3 câu, kết luận trước,
không dẫn điều khoản, không giải thích dài; nội dung đầy đủ (lý do, số đo, phương án, căn cứ) để ở ghi chú trên bản vẽ và bảng đối chiếu.
Mỗi ý một dòng, không dồn một đoạn (người dùng dặn 2026-11-09). Mọi ô cùng MỘT font, cỡ như ô mẫu, không lẫn cỡ chữ (người dùng dặn 2026-11-06, áp mãi mãi);
dòng bắt đầu bằng "!" được `bcks` ghi đỏ đậm (hàm `_rich`), dùng cho "!=> Chưa đảm bảo …" và dòng bể nước.
- THÔNG TIN CÔNG TRÌNH: "Quy mô: …", "- Công năng", "- Diện tích sàn điển hình", "- Chiều cao PCCC", "- Chiều cao". Tên khách "Quý khách", địa điểm chung
  ("TP.HCM") khi người dùng chưa cung cấp; không ghi địa chỉ, tên chủ trên bản vẽ.
- HỒ SƠ PHÁP LÝ: một dòng so ngưỡng có số "=> … thuộc / không thuộc diện thẩm định".
- KHOẢNG CÁCH PCCC: nhà không thuộc diện thẩm định (người dùng dặn 2026-11-06, áp mãi mãi; dòng KS #7 kết luận ĐẠT), hoặc khoảng lùi tới ranh đất đạt Bảng E.3,
  thì chỉ ghi "- Đảm bảo"; có mặt giáp ranh < 3 m không đạt thì ghi "- Các mặt công trình giáp với ranh đất <3m cần xây tường cao tới mái và không trổ ô cửa sổ".
  Cách hiểu (2026-11-10): "khoảng lùi 6 m" là khoảng từ tường nhà tới RANH ĐẤT; công trình lân cận ít nhất sát ranh nên cách tường nhà ≥ khoảng lùi ⇒ so Bảng E.3
  (≥ 3 m theo ranh) rồi KẾT LUẬN đạt/không, không ghi "chưa có khoảng cách tới công trình lân cận".
- GIAO THÔNG: nhà không thuộc diện thẩm định thì ghi thẳng "-Đảm bảo" (người dùng dặn 2026-11-06, áp mãi mãi; dòng KS #8 kết luận ĐẠT). Nhà còn lại: "-Đảm bảo" hoặc việc
  phải làm, ngắn; khoảng lùi đủ chỗ thì không ghi "chưa đảm bảo" chung chung.
  Cao PCCC > 15 m (2026-11-10): ghi "Cần bố trí bãi đỗ xe chữa cháy: rộng ≥ 6 m, dài ≥ … m" (Bảng 14 rộng; Bảng 15 dài theo diện tích sàn tổng và chu vi:
  2.000–4.000 m² chưa sprinkler toàn nhà = 1/4 chu vi, có sprinkler = 1/6 chu vi, ≥ 15 m).
  Riêng nhà cao > 15 m đến 28 m xét trước chú thích 1) Bảng 14 (sửa 2026-11-15; `01_TRI_THUC/03_GIAO_THONG_CUU_NAN/qcvn06-dieu-6.md`, nguyên văn: "Không yêu cầu có bãi đỗ xe chữa cháy đối với nhà có số người sử dụng trên mỗi tầng, tính theo Bảng G.9 (Phụ lục G), không vượt quá 50 người và khoảng cách từ đường cho xe chữa cháy đến họng tiếp nước vào nhà không được lớn hơn 18 m."):
  đủ cả hai ⇒ không yêu cầu bãi đỗ; thiếu số người/tầng hoặc khoảng cách tới họng tiếp nước ⇒ CẦN XÁC NHẬN, không tự miễn, không tự bắt buộc.
- THOÁT NẠN (người dùng chỉnh 2026-11-10): dòng đầu "Công trình có N thang bộ thoát nạn, mỗi tầng có M lối", rồi MỖI nhóm tầng một dòng "+ Tầng …: <lỗi ngắn>"
  (vd "+ Tầng hầm 1, hầm 2: hai cửa lối ra thang quá gần nhau"), cuối "!=> Chưa đảm bảo …"; không ghi chung "tất cả các tầng" (khó hiểu), không số đo, không số vế/bậc, không ngoặc chú thích.
  Nêu loại thang khi có rẽ quạt, bậc chéo (khi đó đây là lỗi chính); việc cần làm ghi ngắn: "đóng kín buồng thang bằng tường gạch và cửa chống cháy".
  Phần đã đạt (thang thẳng, không rẽ quạt, không bậc chéo, quây kín, khoang đệm) và số đo khoảng cách hai lối KHÔNG ghi vào BCKS: để ở bảng KS và ghi chú PDF.
  CÓ TẦNG HẦM (người dùng dặn 2026-11-09, khách sạn DA-05, áp mãi mãi): bảng KS và ghi chú PDF trang hầm PHẢI xét thoát nạn hầm: số thang/lối ra, quãng đường từ điểm xa nhất
  tới cửa thang, phân tán hai lối (3.2.8, ⅓D nếu sprinkler), lối lên tầng 1, ram xe không tính lối thoát người.
- NGĂN CHÁY (người dùng sửa 2026-11-09, chốt lại phần thang hở 2026-12-24): chỉ ghi khi bản vẽ có lỗ, sảnh thông tầng, giếng trời thật hoặc thang bộ hở nối các tầng nổi (tính là thông tầng), hoặc có ngăn công năng riêng; quây buồng thang, cửa EI,
  khoang đệm hầm xử lý ở THOÁT NẠN, không lặp ở đây. Không có thì xoá khoá `ngan_chay` ở `muc` và `ghi_chu` (`bcks` tự ẩn dòng); không chép từ dự án khác, không viết "hầm xe ngăn cháy với
  tầng trên" cho đủ dòng.
  Có thì áp `01_TRI_THUC/06_CHONG_KHOI/hut-khoi-thong-tang.md`, câu mẫu: "Công trình có <lỗ giếng trời lấy sáng (lỗ thông tầng)> => Cần đóng kín bằng tường hoặc kính chống cháy
  hoặc kính cường lực dày 6mm có trang bị đai Sprinkler", thêm "nếu không đóng kín phải có màn ngăn khói E45 và hút khói đồng thời các tầng thông nhau".
  Sảnh thông tầng đã ngăn bằng kính cường lực chống cháy (hoặc đóng kín) ⇒ KHÔNG cần hút khói đồng thời; chỉ ghi hút khói cho hành lang > 15 m, hầm (2026-11-10).
- HỆ THỐNG PCCC: "Các hệ thống PCCC cần trang bị:" + "- …" chỉ tên hệ thống, không ngoặc, không số căn cứ. Người dùng dặn 2026-11-06 (áp mãi mãi):
  (a) "họng nước chữa cháy" mặc định gọi là "Hệ thống chữa cháy vách tường (+ bơm)"; (b) sprinkler tầng hầm ghi "tầng hầm để xe" khi là hầm xe;
  (c) CÓ chữa cháy vách tường hoặc sprinkler thì BẮT BUỘC thêm dòng bể nước, chữ đỏ đậm: `!- Bể nước PCCC: 126m3 (hầm để xe)` hoặc `9m3 (hầm kỹ thuật)`;
  không có hai hệ thống đó thì KHÔNG ghi bể.
- TƯ VẤN: "+ …" 4–6 việc ngắn của CĐT, chỉ việc quan trọng (2026-11-10): thoát nạn (đóng kín buồng thang, cửa chống cháy các gian phòng tiếp giáp sảnh, số người ≤ 20/tầng
  nếu 1 thang), lắp hệ thống PCCC như đã yêu cầu, bơm và bể, hút khói, tường giáp ranh; bỏ GHCL, bổ sung bản vẽ, bậc chịu lửa.

### Ảnh BCKS (người dùng dặn 2026-11-03, chốt lại 2026-11-10)
- BẮT BUỘC có ảnh note ở cột GHI CHÚ của các mục liên quan (thoát nạn, ngăn cháy…), khoá `bcks.ghi_chu.<mục>.anh`; không để `ghi_chu: {}`.
- Ảnh cắt từ bản riêng `ban_ve_bcks.pdf`: lọc `ghi_chu` chỉ còn `net`, `leader` và `chu` gắn với leader rồi chạy `ve`, ảnh khai `"pdf": "ban_ve_bcks.pdf"`. Trong ảnh KHÔNG có
  khung note khác. Bản vẽ ghi chú thì khoanh nhiều, mỗi nét có ô comment, phương án (tường, cửa) vẽ như các lần train.
- Khoanh CỤ THỂ từng đối tượng sai: mỗi thang, mỗi chỗ một nét `net` đỏ khép kín (điểm đầu lặp lại ở cuối); chỉ khoanh chung khi chính khoang đệm/cụm đó có vấn đề. Chỗ chưa đạt
  không vẽ được phương án (hai cửa thang gần nhau, hành lang/hầm cần hút khói, vị trí bãi đỗ xe chữa cháy) cũng khoanh như vậy.
- Rồi `leader` mũi tên từ ô note (khung = TT) tới nét khoanh. Ô note ngắn, dễ hiểu, xếp hàng ở lề dưới, chữ vừa ô (rút ngắn, kiểm ảnh); mũi tên không kéo dài qua bản vẽ;
  người dùng đã vẽ mẫu thì không tự vẽ thêm `tuong`, `cua`, `net` (người dùng dặn 2026-11-09).
- Mặt bằng xoay trong trang thì thêm `"quay": 90`. Mẫu: `12_KET_QUA/tkcs_kientruc/dien.py` (hàm `khoanh`; đổi toạ độ trang xoay: x = Y nhìn thấy, y = H − X nhìn thấy).

### Khoá `bcks`
Nội dung lấy từ khoá `bcks` của `doi_chieu.json`, viết theo văn phong mẫu (gạch đầu dòng "- …", kết luận "=> …", số có đơn vị):
```json
"bcks": {"tieu_de": {"ten_cong_trinh": "", "khach_hang": "", "dia_diem": ""},
         "muc": {"thong_tin": "Quy mô: … \n- Công năng: …", "phap_ly": "", "khoang_cach": "", "giao_thong": "", "thoat_nan": "",
                 "ngan_chay": "", "he_thong": "", "tu_van": ""},
         "ghi_chu": {"thoat_nan": {"chu": "- Tầng trệt: …", "anh": [{"trang": 1, "hop": [x0, y0, x1, y1], "rong": 620, "pdf": "ban_ve_bcks.pdf"}]}}}
```
- `ghi_chu.<mục>.anh`: vùng cắt từ file ở khoá `pdf` (mục "Ảnh BCKS"; bỏ trống thì lệnh lấy `ban_ve_ghi_chu.pdf`, chưa có thì `ban_ve.pdf`), tọa độ như mục ghi chú PDF (px ảnh lưới ở `zoom`);
  `rong` px (mặc định 620 khi 1 ảnh, 305 khi nhiều ảnh). Ảnh tự thu nhỏ cho vừa ô (Excel tối đa 409 pt mỗi hàng).
- Chiều cao hàng ước theo số dòng chữ; luôn xuất PDF bằng Excel (ExportAsFixedFormat) rồi XEM ảnh trước khi gửi.
Không mở cả file JSON bảng gốc (tới 160 KB): đọc bằng `khung`, `dong`, `tim`.

## doi_chieu.json (file kết quả, `12_KET_QUA/<dự án>/`, không commit)
```json
{"loai": "khao_sat|tham_dinh", "ban_ve": "ban_ve.pdf", "zoom": 1.6,
 "cong_trinh": {"ten": "", "cong_nang": "", "nhom_f": "", "so_tang_noi": null, "so_tang_ham": null, "chieu_cao_pccc_m": null,
                "dien_tich_san_m2": null, "khoi_tich_m3": null, "bac_chiu_lua": "", "cap_s": "", "he_thong": {},
                "nguon": {"chieu_cao_pccc_m": {"trang": 5, "trich": "+17.200 (mặt cắt A-A) + bậu 1,0 + 0,2", "loai": "do_hinh",
                                               "do_tin_cay": "vua", "xac_nhan": "chua"}},
                "thieu": ["mặt đứng", "cao độ đường"], "xung_dot": []},
 "bang": [{"ma": "KS", "ten": "…", "phan": "khao_sat|xay_dung|he_thong", "dong": [
   {"idx": 13, "tt": "11", "noi_dung": "…", "quy_dinh": "…", "khoan_dieu": "…", "tra_o": "…", "nhom": false, "xet": true,
    "thiet_ke": "Rẽ quạt, chưa đóng kín (trang 3)", "ket_luan": "CHUA_DAT", "ly_do": "nhà cao 18,4 m > 15 m (3.4.4)",
    "phuong_an": ["xem ghi chú khung 11"], "khung": [11], "nguon": "trang 3"}]}],
 "ghi_chu": [ … mục của skill tkpccc-ghi-chu-ban-ve … ],
 "ban_ve_goc": "<tên file khách gửi>", "loai_ho_so": { … }, "kien_nghi": [ … ]}
```
- `loai_ho_so`, `kien_nghi` chỉ có khi thẩm định, là nguồn DUY NHẤT của hai file giao (PDF `ve --loi`, Word `xuat_word.mjs`): `loai_ho_so` = {ten, can_cu, dien, thanh_phan, ho_so_cu, thay_doi:
  [{noi_dung, cu, moi, to, tham_dinh_lai}]} (skill `tkpccc-tham-dinh`, Bước 0); mỗi `kien_nghi` = {loai KN|KC|TB|NP, he_thong, to, trang, khung, noi_dung, can_cu, sua, mau} (mục "Luật viết một
  kiến nghị" của skill đó). Có khoá `kien_nghi` thì `kiem` bắt thêm các lỗi viết kiến nghị; `gop` nhận `kien_nghi` trong file phần, đánh lại số khung, xếp theo hệ thống.
- `cong_trinh` theo lược đồ `thong_so_cong_trinh.schema.json` (gốc thư mục skill): trường bắt buộc (`bat_buoc`) có giá trị hoặc ghi tên trường vào `thieu`; trường có giá trị phải có `nguon` {trang, trich nguyên văn, loai, do_tin_cay, xac_nhan} (nguồn chuỗi cũ chỉ cảnh báo); còn `xung_dot` thì lỗi. `kiem` báo lỗi theo luật này; file phần của agent đề xuất qua `de_xuat_thong_so`, `gop` kiểm trước khi ghi.
- `job` chỉ trích nguyên văn từ file của ĐÚNG văn bản ghi ở cột Khoản Điều (`VAN_BAN` trong script); cột Tra ở trỏ file văn bản khác thì bỏ; văn bản chưa có file nguyên văn (QCVN 01, 13, TCVN 6396…) thì ghi "Không tìm thấy nguyên văn: <số> (<văn bản>)", không trích điều cùng số của văn bản khác.
- `ket_luan`: `DAT` · `CHUA_DAT` · `CAN_XAC_NHAN` · `KHONG_AP_DUNG` (rỗng = chưa xét). Khác ĐẠT phải có `ly_do` có số; CHƯA ĐẠT phải có `phuong_an` (khảo sát) hoặc `kien_nghi` cùng số khung (thẩm định);
  CHƯA ĐẠT, CẦN XÁC NHẬN phải có `khung` và mục `ghi_chu` cùng số (lệnh `kiem` kiểm cả hai chiều).
- NGẮN GỌN (người dùng dặn 2026-11-06): bảng đối chiếu chỉ đối chiếu những mục CẦN, mỗi ô Kết luận một câu ngắn đủ hiểu, kiểu "không đảm bảo
  <mục abc>" hoặc "thang rẽ quạt, chưa đóng kín"; `ly_do` ≤ 1 câu, không chép điều khoản, không số đo dài. TOÀN BỘ nội dung chi tiết (số đo, lý do đầy đủ,
  phương án PA1/PA2, khả thi, căn cứ, kiến thức tư vấn như thang hở loại 2) ghi thành NOTE TRÊN BẢN VẼ (mục `ghi_chu`, khung số = TT), không nhồi vào ô Kết luận.
  Bảng KS (điền thẳng vào `doi_chieu.json`, khung = TT): `phuong_an` của dòng CHƯA ĐẠT ghi "xem ghi chú khung N", nội dung phương án nằm ở mục `ghi_chu`.
  File phần của thẩm định: không ghi `phuong_an`, hướng dẫn sửa nằm ở `kien_nghi[].sua`; không viết số khung vào chữ, vì `gop` đánh lại số khung mà không sửa chữ.
  Cả hai loại: dòng CHƯA ĐẠT/CẦN XÁC NHẬN vẫn phải có `khung` và mục `ghi_chu` cùng số (`kiem` kiểm hai chiều).
  Ô Kết luận khi xuất = nhãn + lý do ngắn. Phương án, kiến thức tư vấn không thành dòng riêng.
- Dòng thông tin (`thong_tin`: số tầng, chiều cao PCCC, công năng, khối tích, diện thẩm định của KS): ghi giá trị vào `ly_do`, để trống
  `ket_luan` (ô Kết luận hiện giá trị, `kiem` đếm là "xac_dinh"); số liệu chưa chắc thì dùng CẦN XÁC NHẬN.
- Ghi chú chung cho nhiều dòng (vd hệ thống chưa thể hiện trên bản vẽ): `"khung": [19, 20, 21]` trong một mục `ghi_chu`.

## Cột "Tra ở" → file TKPCCC
| Ghi trong bảng | Mở |
|---|---|
| `MOD_<tên>` (vd MOD_loi_ra_va_cua, MOD_hanh_lang) | `02_DIEU_KHOAN/**/MOD_<tên>*.md` |
| `SKILL_ngan_chay`, `SKILL_thoat_nan` | `02_DIEU_KHOAN/04_NGAN_CHAY_CHIU_LUA/SKILL_ngan_chay_cong_nang.md`, `02_DIEU_KHOAN/05_THOAT_NAN/SKILL_thoat_nan.md` |
| `chưa nạp: đọc cột quy định của bảng`, `bảng hệ thống B34–B50` | cột Quy định của chính dòng; kết luận theo đó, nguồn ghi "bảng đối chiếu chính thức" |
| `01_TRI_THUC/…`, `02_DIEU_KHOAN/…` (bảng KS) | đúng file đó; chọn file quy chuẩn theo skill `tkpccc-tra-quy-chuan` |
Đối tượng trang bị hệ thống (báo cháy, chữa cháy…): TKPCCC đã có QCVN 10:2025 (`01_TRI_THUC/**/qcvn10-2025-*.md`), dùng thay tiêu chuẩn trang bị cũ.

## Lưu ý dữ liệu
- Bảng KT dựng từ bộ bảng cũ: đầu bảng còn liệt kê NĐ 136/2020, TCVN cũ. Khi trích căn cứ chỉ dùng văn bản hiện hành (skill `tkpccc-tra-quy-chuan`).
- A5 (thấy khi thẩm định Q.4, 02/11): cột Tra ở lệch nội dung ở dòng idx 15, 21, 38 (ghi MOD_loi_ra_va_cua) và 27 (MOD_vat_lieu); cột Quy định
  còn ngưỡng khối tích cũ (báo cháy 2.500/5.000 m³) khác QCVN 10:2025 Bảng A.1 mục 18 (≥ 3 tầng hoặc ≥ 700 m² sàn): xét theo QCVN 10:2025.
- Sửa bảng gốc: sửa `data/<mã>.json`, giữ nguyên `idx`, ghi `00_QUAN_LY_DU_AN/LICH_SU.md`; muốn đồng bộ về SKILL-PCCC-NEW thì báo người dùng.
- Mẫu Word chính thức của bảng A, B (`03_DU_LIEU/mau/*.docx` ở SKILL-PCCC-NEW) chưa chép: xuất Word theo mẫu là việc sau (ROADMAP Pha 5b).
