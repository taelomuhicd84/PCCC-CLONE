---
name: tkpccc-ghi-chu-ban-ve
description: Ghi comment và vẽ phương án lên PDF bản vẽ PCCC bằng annotation thật (khung, callout, leader, nét, tường mới, cửa chống cháy, ô chữ), sửa/xoá được trong Foxit, Acrobat. Dùng khi khoanh vị trí không đạt, thiếu số liệu, nghi vấn trên bản vẽ; khi vẽ phương án (đóng kín buồng thang, vị trí cửa chống cháy, tường mới, đường thoát nạn); khi đánh số khung trùng cột TT/Khung của bảng đối chiếu; hoặc người dùng nói "ghi chú lên PDF", "khoanh bản vẽ", "comment bản vẽ", "vẽ phương án".
---
# Module: ghi chú + phương án lên PDF bản vẽ
Module này chỉ VẼ. Nội dung (kết luận, lý do, phương án) lấy từ bảng đối chiếu (skill `tkpccc-bang-doi-chieu`).
Phát triển module này: chỉ sửa trong thư mục này.

| File | Việc |
|---|---|
| `scripts/ghi_chu_pdf.py` | CLI `ve` (vẽ), `luoi` (ảnh trang có lưới tọa độ), `tim` (vị trí chữ để neo) |
| `test/test_ghi_chu_pdf.py` | `python -m pytest .claude/skills/tkpccc-ghi-chu-ban-ve/test -q` |

## Lệnh
```
S=.claude/skills/tkpccc-ghi-chu-ban-ve/scripts/ghi_chu_pdf.py
python -X utf8 $S luoi 12_KET_QUA/<da>/ban_ve.pdf --trang 3 --zoom 1.6 -o 12_KET_QUA/<da>/anh/luoi_3.png
python -X utf8 $S cat  12_KET_QUA/<da>/ban_ve.pdf --trang 3 --vung 400,300,900,700   # vùng px@1.6, phóng 2, lưới nhãn theo tọa độ 1.6
python -X utf8 $S tim  12_KET_QUA/<da>/ban_ve.pdf "CT1" --zoom 1.6
python -X utf8 $S ve   12_KET_QUA/<da>/ban_ve.pdf 12_KET_QUA/<da>/doi_chieu.json -o 12_KET_QUA/<da>/ban_ve_ghi_chu.pdf --anh 12_KET_QUA/<da>/anh/ra [--the]
```
`ve` đọc khoá `ghi_chu` (và `zoom`) của `doi_chieu.json`, hoặc một file chỉ có danh sách mục. Mục sai thì báo `ghi_chu[i]: …` cho từng mục và không ghi file.

## Mẫu thẻ `--the` (THẨM ĐỊNH, người dùng giao 2026-12-17)
Kết quả thẩm định PHẢI theo mẫu PDF trong `03_DU_LIEU/mau_note_thamdinh/` (hồ sơ khách, chỉ ở máy, không commit):
- Trang có ghi chú kéo dài xuống, dưới bản vẽ có panel "GHI CHÚ ĐỐI CHIẾU PCCC • <mã tờ> • TRANG nn/tt" + chú giải KN/ĐC, thẻ xếp 3 cột (A3 ngang).
- Mỗi số khung trên một trang = MỘT thẻ: "<mã> • <nhóm> • <tên>", rồi các đoạn "Vị trí …", "Rà soát …", "PA1: …", "Căn cứ …".
  Thẻ KN (đỏ #bd1c14) = CHƯA ĐẠT hoặc BỔ SUNG (cần xác nhận); thẻ ĐC (xanh đậm #1c4069) = đối chiếu, có điều kiện.
- Trên bản vẽ chỉ còn khung nét liền + nhãn mã nền vàng ("KN 5"); callout/leader thành mũi tên từ nhãn mã tới đối tượng; `chu` có số khung chỉ vào thẻ;
  hình phương án (`tuong`, `cua`, `net`, `cung`, khung có `phuong_an`) vẽ như thường. Bấm nhãn mã sang thẻ, bấm thẻ về chỗ khoanh.
- Kết luận, tên, căn cứ tự lấy từ dòng bảng đối chiếu cùng số khung (`ket_luan`, `noi_dung`, `khoan_dieu`); "Rà soát" = `noi_dung` các mục không phải phương án.
- Khoá gốc của `doi_chieu.json`: `bia` = danh sách `{"ten", "noi_dung", "trang"}` (thẻ tóm tắt theo chủ đề ở trang 1, như mẫu; `noi_dung` mở đầu "KN 5, trang 3."),
  `ma_to` = `{"3": "KT-03"}` (mã tờ đọc ở khung tên). Panel vẽ vào nội dung trang (annotation FreeText mất dấu tiếng Việt); sửa chữ thẻ thì sửa JSON rồi chạy lại `ve`.

## Đặc tả mục ghi chú
Tọa độ = px trên ảnh `luoi` ở `zoom` (khoá `zoom` gốc file, mặc định 1 = point PDF), đúng chiều NHÌN THẤY; trang có /Rotate tự đổi.
Trường chung: `trang` (từ 1), `kieu`, `mau`, `khung` (số = TT của bảng KS hoặc cột Khung khi thẩm định; danh sách = một ghi chú chung cho nhiều dòng), `noi_dung` (comment),
`phuong_an` ("PA1"), `nhan` (chữ ngắn hiện trên bản vẽ), `nhan_lech` [dx, dy], `zoom` (ghi đè cho riêng mục).
Cho thẻ `--the` (tuỳ chọn, ghi ở MỘT mục của khung; bỏ thì lấy từ bảng đối chiếu): `ten` (tên ngắn hạng mục), `vi_tri` (đối tượng nằm ở đâu
trên tờ), `can_cu` (điều khoản), `ma` ("KN 2.1": ghi đè mã KN/ĐC + số khung), `nhom` ("CÓ ĐIỀU KIỆN"). `noi_dung` viết gọn, đủ ý vì in nguyên vào thẻ.

| kieu | Trường riêng | Vẽ ra |
|---|---|---|
| `khung` | `hop` [x0,y0,x1,y1] hoặc `neo` {"chu": "CT1", "thu": 1, "le": 6}; `net_dut`; `may` (viền mây) | khung chữ nhật + số khung (khung có `phuong_an` chỉ hiện `nhan`); comment ở khung |
| `callout` | `hop` (ô chữ), `den` [x,y] (chỗ chỉ tới), `khuyu` (tuỳ chọn), `co` (cỡ chữ) | ô chữ "[khung] PA: nội dung" + đường chỉ có mũi tên |
| `leader` | `tu` (đuôi, chỗ ghi nhãn), `den` (mũi tên) | đường dẫn mũi tên + nhãn (mặc định "[khung]"); comment ở đường |
| `net` | `diem` [[x,y],…], `net_dut`, `mui_ten`, `day` | đường nét + comment: đường thoát nạn, kích thước đo, ranh giới |
| `tuong` | `diem`, `day` (mặc định 3,5) | tường mới của phương án (nét đậm) |
| `cua` | `tam` (bản lề), `den` (mép cánh khi đóng), `chieu` (1 hoặc -1), `loai` ("EI 60") | cánh mở 90° + cung quét + nhãn loại cửa |
| `cung` | `tam` (đầu mép bậc sát giếng thang), `den` (đầu mép bậc phía tường), `chieu` (1/-1, quay về phía chiếu nghỉ), `goc` (90) | cung vế thang: 1/4 tròn tô nhạt bán kính = bề rộng vế + đường bán kính; chiếu nghỉ phải chứa trọn cung, cánh cửa không quét vào (`01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md` bước 3) |
| `chu` | `hop`, `vien` | ô chữ tự do: tiêu đề trang, ghi chú chung |

Màu `mau`: `do` = CHƯA ĐẠT · `cam` = CẦN XÁC NHẬN, thiếu số liệu, nghi vấn · `xanh` = thông tin, yêu cầu · `tim` = PA1 · `xanh_la` = PA2, giải pháp đạt · `den`.

## Quy tắc ghi (người dùng dặn 2026-11-02)
1. Mỗi dòng CHƯA ĐẠT / CẦN XÁC NHẬN của bảng có ít nhất một mục cùng số `khung` đặt đúng chỗ trên bản vẽ.
   Ghi chú đặt NGAY TẠI đối tượng nó nói tới, mũi tên trỏ đúng đối tượng đó. Chiều cao PCCC (người dùng dặn 2026-11-02): trên mặt đứng
   hoặc mặt cắt vẽ `net` ngang tại MÉP DƯỚI CỬA SỔ tầng trên cùng + nhãn cao độ đo được, callout trỏ vào nét đó; không trỏ cao độ sàn.
2. Thiếu số liệu đầu vào: callout hoặc leader màu cam, ghi "Thiếu <số liệu>: phải đảm bảo ≥ … (điều)", đặt ở chỗ lẽ ra có số liệu
   (thang, cửa, mặt đứng, bảng thống kê). Nghi vấn: khung cam, comment nêu điều nghi và cần xác nhận gì.
3. Phương án điều chỉnh: vẽ bằng kiểu có nghĩa (`tuong`, `cua`, `net` đường thoát nạn), mỗi mục có `phuong_an` + `nhan`;
   mỗi phương án một màu (PA1 tím, PA2 xanh lá); comment ghi khả thi hay không và vì sao.
   Đóng kín buồng thang (người dùng dặn 2026-11-02): vẽ buồng thang bằng `tuong` NÉT LIỀN KHÉP KÍN (cả tường có sẵn lẫn tường mới) +
   `cua` (KHÔNG vẽ `cung` vế thang trừ khi người dùng bảo, 2026-11-06; chỉ note, xem `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`) ở mọi đầu vế giáp chiếu tầng, cho TẤT CẢ các tầng có thang (hầm, tầng 1, lửng, tầng điển hình, tầng thượng),
   không chỉ tầng điển hình. Ngoại lệ duy nhất: tầng nổi trên của nhà KHÔNG thuộc diện thẩm định có thang hở (mục "Checklist vẽ buồng thang" của `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md`).
4. Trang đầu có mục `chu`: "TƯ VẤN SƠ BỘ PCCC (ngày) – tham khảo, không phải kết luận thẩm định" hoặc "THẨM ĐỊNH SƠ BỘ PCCC (ngày)".
5. Luôn chạy `ve --anh` rồi XEM ảnh, sửa tọa độ tới khi khung trùng hạng mục và chữ không đè nét chính của bản vẽ.
6. Chỉ dùng annotation, không vẽ vào nội dung trang (draw_*, insert_text), để người dùng sửa, xoá được. Ngoại lệ duy nhất: panel thẻ của `ve --the`.

## Đường sang CAD qua MCP (sau này, ROADMAP Pha 6)
`tuong`, `cua`, `net` là ĐỐI TƯỢNG CÓ NGHĨA (loại, giới hạn chịu lửa, phương án), không phải nét trang trí. Module CAD qua MCP sẽ đọc
cùng các mục này, đổi tọa độ trang PDF sang mm bản vẽ bằng 2 điểm hiệu chỉnh, rồi vẽ bằng lệnh `PCCC_*`. Cần thêm dữ liệu cho CAD
(vd `gioi_han_chiu_lua`, `rong_mm`) thì thêm trường vào mục, không đổi kiểu sẵn có.

## Giới hạn đã biết
- Cỡ chữ ô callout ước lượng (thu tới 5 pt rồi kéo dài ô xuống): kiểm bằng ảnh.
- `neo` cần chữ vector; bản scan thì đọc tọa độ trên ảnh `luoi`.
- PyMuPDF: giữ biến doc và page khi đọc annot; đối tượng đã bị thu hồi thì Python sập (access violation).
- Viền mây làm khung to ra vài point.
- `--the`: trang có panel bị bỏ /Rotate và kéo dài (nội dung, annotation cũ giữ đúng chỗ nhìn thấy); font Arial lấy ở `C:/Windows/Fonts`
  (máy khác không có thì dùng font sẵn của MuPDF, dấu có thể lệch); font được cắt gọn (`subset_fonts`) để file không phình.

## Tường quây buồng thang (người dùng dặn 2026-11-06, trong MỌI tình huống)
Tường buồng thang vẽ cách mép bậc đầu tiên khoảng 900 mm (bằng bề rộng 1 vế, chừa chỗ đứng/mở cửa), KHÔNG sát bậc thang. Cửa EI ở đầu hai vế rộng ≈ 800 mm, mở VÀO buồng thang
và cánh quét trong khoảng 900 mm đó, không chạm bậc. Trên bản vẽ A3 1:75 zoom 1,6: 900 mm ≈ 38 px; hành lang: đặt tường ở y ≈ 374 khi bậc đầu ở y ≈ 412.
Đo khoảng bậc đầu trên từng bản vẽ trước khi đặt `tuong`/`cua`.
Tường tính riêng từng vế (bậc đầu mỗi vế có thể khác cao độ, tường bậc thang); cửa EI phía có phòng mở ra sảnh đặt sát mép để cửa phòng không va. Chi tiết: `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md` mục "Vẽ tường quây buồng thang".
Hầm, trệt, tầng nổi trên, thang máy (E30 hay khoang đệm 4.28): làm đúng mục "Checklist vẽ buồng thang" của `01_TRI_THUC/05_THOAT_NAN/nhan-dien-thang-thoat-nan.md` (nguồn duy nhất, đã gom các bài 06/11 và 09/11; đọc TRƯỚC khi đặt tuong/cua).
Cửa EI đề xuất cho phòng ở/căn hộ, KHÔNG cho WC: phóng to đọc nhãn phòng và cung cửa từng phòng trước khi khoanh (bài học trong 01_TRI_THUC/12_BAI_HOC_DU_AN/so-bo-thiet-ke.md).
