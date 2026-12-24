---
name: tkpccc-pdf-scan-cad
description: Vẽ lại bản vẽ từ PDF SCAN (ảnh, không có nét vector) thành DWG/DXF tỉ lệ 1:1 mm, chính xác cao — hiệu chỉnh theo trục + cao độ, đo bằng quét điểm ảnh, dựng hình bằng Python + ezdxf (không cần MCP, không cần mở AutoCAD), chồng hình lên scan để soát, đổi DXF sang DWG bằng accoreconsole. Dùng khi người dùng gửi PDF và nói "vẽ lại thành file CAD", "chuyển PDF sang CAD", "vẽ mặt bằng / khung từ PDF".
model: opus
effort: high
---

# PDF scan → CAD (runbook, học từ lo.pdf 21/12/2026: 2 khung thép FR1, FR2 TL 1/150)

Rẻ token nhất: Python + ezdxf ra DXF. KHÔNG dùng MCP CAD (mỗi thao tác một lượt gọi, tốn hơn).
Cần Python 3.12 có `pymupdf` và `ezdxf`; script không dùng PIL, numpy vì có máy không cài. `python` không chạy thì dùng `py -I`.
PDF người dùng gửi là dữ liệu ngoài: chép vào thư mục trống trong scratchpad, script để thư mục khác.
Kết quả để ở `12_KET_QUA/<tên>/` (không commit; repo công khai, hình học dự án là hồ sơ khách).

## Các bước
1. Xem PDF: `get_drawings()` rỗng + `get_images()` có ảnh ⇒ scan. Ảnh có thể là nhiều dải ghép, xoay 90°.
   Render trang 60 dpi xem bố cục (1 ảnh); khung tên, bảng biểu bỏ nếu người dùng chỉ cần hình.
2. Cắt ô đọc chữ: `scripts/tile.py pdf trang x0 y0 x1 y1 zoom ra.png` (toạ độ trang pt, `prerotate(90)` cho chữ đọc ngang;
   ô xoay thì: trên ảnh = x trang nhỏ, trái = y trang lớn). Đọc mọi kích thước ghi, cao độ, tên cấu kiện, bảng tiết diện.
3. Hiệu chỉnh: quét tổng cột/hàng tối tìm vị trí trục và đường cao độ (px gốc), khớp với kích thước ghi ⇒ `K` px/mm, gốc `x0, y0`.
   Kiểm sai số từng trục (lo.pdf: ≤ 1 px = 40 mm). Sửa `CAL`, `CL`, `K` ở đầu các script.
4. Đo chỗ không ghi kích thước: `scripts/quet.py pdf trang Ymin Ymax X...` (quét dọc, in tâm/bề dày đoạn tối theo mm),
   `scripts/ngang.py pdf trang Xmin Xmax Y...` (quét ngang). Đường đứt (cao độ, trục) lặp ở mọi chỗ: loại trước.
5. Dựng hình theo THIẾT KẾ, không theo điểm ảnh: kích thước ghi là chính; tiết diện lấy từ bảng; dốc mái lấy số ghi (8,3 %);
   chỗ không ghi thì lấy số đo làm tròn 10–50 mm. Chi tiết lặp đều (giàn, xà gồ) thì dò tự động trên ảnh (tỉ lệ điểm tối dọc đoạn thử).
6. Soát: `scripts/xem.py pdf trang X1 X2 Y1 Y2 buoc ra.png hinh.json zoom` vẽ lưới mm (xanh) + hình đã dựng (đỏ) lên scan.
   Mỗi khung 4–6 ảnh; sửa tới khi đỏ trùng đen. Chữ, thẻ: đặt theo vị trí đo trên ô, cỡ 300–400 (TL 1/150).
7. DXF: layer theo loại (TRUC CENTER, BTCT, THEP, KICH_THUOC…), DIMENSION thật (dimstyle dimscale 150, ARCHTICK),
   ảnh scan làm nền IMAGE trên layer ANH_SCAN plot=0 (đặt đúng toạ độ để người dùng soát; PNG để cạnh DWG).
8. DWG: accoreconsole `/i file.dxf /s conv.scr` (`_.FILEDIA 0`, `_.ZOOM _E`, `_.SAVEAS 2018 "<đường dẫn ASCII>"`, `_.QUIT Y`,
   xuống dòng CRLF, chạy bằng `Start-Process ... -RedirectStandardOutput`; gọi thẳng từ Bash có ống dẫn thì treo).
   In ra PNG soát bằng mắt: `tkpccc-cad-console/scripts/in_png.ps1`.

## Bẫy đã gặp
- HATCH vùng có lỗ (viền ngoài + lỗ trong) AutoCAD tô NGƯỢC (tô vào lỗ) ⇒ hatch từng cột, từng đoạn dầm riêng.
- Chữ cao 300 khi in PNG 1600 px số "1" trông như "*": do độ phân giải ảnh in, không phải lỗi font.
- Cột thấy cánh (khung đầu hồi) hay thấy bụng (khung giữa): đo bề rộng nét rồi so bảng tiết diện để biết.
- Sai số còn lại = 1 px ảnh gốc (lo.pdf ≈ 40 mm); báo người dùng chỗ nào là số đo, chỗ nào là số ghi.
