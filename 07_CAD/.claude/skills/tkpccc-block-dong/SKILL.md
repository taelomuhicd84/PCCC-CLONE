---
name: tkpccc-block-dong
description: Tạo hoặc sửa BLOCK ĐỘNG của AutoCAD bằng kịch bản (không vẽ tay) — tham số thẳng, kéo giãn, phóng tỉ lệ, trạng thái nhìn thấy — bằng một AutoCAD thật chạy LISP, rồi kiểm bằng .NET trong accoreconsole. Dùng khi cần sinh lại hoặc thêm block ở 07_CAD/15_THU_VIEN_BLOCK/02_ONG_GIO (ống gió, co, tê, chạc ba, côn, miệng, van, quạt), hoặc người dùng nói "block động", "thêm block ống gió", "sửa block mẫu", "dynamic block".
---

# Block động bằng kịch bản

`accoreconsole` không có `BEDIT`; .NET không tạo được tham số, chỉ đặt được giá trị. Nên TẠO bằng AutoCAD thật, DÙNG và THỬ bằng accoreconsole.

## Chạy
1. Không có `acad.exe` nào đang mở. Chạy nền `scripts/mo_acad.ps1 -Phut 15` (giữ khoá `Global\TKPCCC_ACAD`, mở một AutoCAD chạy vòng chờ `may_chu.lsp`, quá giờ thì tắt đúng PID mình mở).
   Sẵn sàng khi `C:\TKPCCC_THU\hk2\bd\kq.txt` có dòng `SANSANG`. Thư mục này phải nằm trong TRUSTEDPATHS (máy ADMIN đã có `C:\TKPCCC_THU\...`); không đổi SECURELOAD.
2. Giao việc: `scripts/viec.ps1 -F <file.lsp>`; trong LISP gọi `(mc-ghi "...")` để in ra file kết quả đó. Lời nhắc của từng lệnh nằm trong log mới nhất ở `bd\log`.
3. Sinh lại thư viện ống gió: file việc hai dòng `(load ".../02_ONG_GIO/nguon/tao_ong_gio.lsp")`, `(mc-ghi (vl-princ-to-string (tao-ong-gio "C:/.../ONG_GIO.dwg")))`; đúng thì in `TAO XONG`, khoảng 20 giây.
4. Xong: `scripts/dong_acad.ps1` (đóng êm qua COM; kịch bản khởi động không tự chạy tiếp `QUIT` sau `SAVEAS`).

## Thêm một block
Thêm đoạn `(mo "TEN") ... (luu)` trong `og-block` và một dòng `*og-ds*`. Hàm có sẵn: `net`, `cung`, `tron`, `chu` (nét ở layer 0), `ts` (tham số thẳng; `T` cuối = gốc ở giữa, giãn đều hai bên), `keo` (kéo giãn trong khung chữ nhật),
`keocp` (khung đa giác), `tile` (phóng quanh một điểm), `tthai` (trạng thái nhìn thấy). Tạo hết tham số trước, hành động sau; đưa điểm bấm của tham số khác vào danh sách `keo` thì chấm của nó đi theo.

## Bẫy
- Trong Block Editor `entlast` trả nil và `entget` tham số trả nil: chọn tham số bằng ĐIỂM trên đường kích thước của nó, sau `ZOOM E`.
- Phóng tỉ lệ theo tham số có gốc ở giữa thì lệch tâm: phải kiểu gốc Independent, mà lời nhắc đó chỉ có khi `BACTIONBARMODE` = 0.
- Một đỉnh thuộc hai khung thì chịu cả hai hành động (đúng ý ở góc tê); đỉnh không muốn dời thì dùng `keocp` chừa ra.
- `GeometricExtents` và `getboundingbox` tính CẢ nét đang ẩn của trạng thái khác: đo khung bằng entity `Visible` trong BTR vô danh.
- `CMDACTIVE` có bit 4 khi kịch bản khởi động chưa hết dòng: xét còn lệnh dở bằng `(logand 3 (getvar "CMDACTIVE"))`, không so với 0.
- Sinh lại lần hai trong cùng phiên AutoCAD: `ERASE ALL` + `PURGE` trước, không thì block cũ còn chèn trong ModelSpace nên không xoá được.
- Thử: chèn, đặt mọi tham số, so khung với số tính tay, in PNG xem. Đặt 19 block mất 28 ms.
