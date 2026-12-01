# Kế hoạch dự án con 19_TINH_TOAN_PCCC

Bản nháp 01/12 12:35, chốt lại sau khảo sát (`khao_sat/`). Yêu cầu và 5 lưu ý: `../CLAUDE.md`. Danh sách phép tính: `../README.md`.

## Các bước
| Bước | Việc | Xong khi |
|---|---|---|
| 0 | Khảo sát: kiến trúc plugin, API quét vùng, tri thức + công thức 4 nhóm, soát 16 Excel tham khảo | 6 báo cáo trong `khao_sat/` |
| 1 | Khung chung `05_NEN_TANG_TINH` + sổ căn cứ + dữ liệu + test lõi | 1 phép tính mẫu chạy trọn: quét → tính → bảng → thuyết minh → nút ? |
| 2 | Các phép tính 06–18 (mỗi số một agent, song song, chỉ sửa thư mục của mình) | mỗi phép tính có ca thử có đáp số, `thu_tinh_toan.ps1` đạt |
| 3 | Review từng phép tính (công thức ↔ nguyên văn, đơn vị, C# 5, API AutoCAD) + sửa | không còn CHẶN |
| 4 | Tích hợp: lệnh trong `Lenh.cs` + `DS_LENH`, trang palette, `HUONG_DAN_SU_DUNG.md`, build chép dữ liệu, `chay_thu.ps1` gọi test | `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; merge `main` |

## Thiết kế sơ bộ khung chung (chốt sau khảo sát)
- Mỗi phép tính = lớp con của `PhepTinh` (số, mã, tên, file hướng dẫn) với 3 phần: tham số vào (mã, tên, ký hiệu, đơn vị, mặc định, nguồn: bản vẽ / nhập /
  mặc định theo căn cứ), `QuetVung` (đọc bản vẽ → tham số + dữ liệu quét), `Tinh` (thuần toán → các bước tính + các phép kiểm ĐẠT / KHÔNG ĐẠT, mỗi
  bước và phép kiểm mang căn cứ). Khung tìm các lớp con bằng phản chiếu: thêm phép tính không sửa file chung.
- Đầu ra dùng chung: bảng trên bản vẽ, biểu đồ (đường đặc tính bơm), bản đồ màu (lux, dB) vẽ lên bản vẽ + ảnh PNG, thuyết minh HTML (công thức, số thay
  vào, căn cứ, kết luận, hình) lưu cạnh file DWG.
- Giao diện: trang / bảng "Tính toán PCCC" liệt kê phép tính, mỗi phép tính có nút Tính và nút ?; bảng nhập chung (lưới tham số có cột nguồn + căn cứ,
  nút Quét vùng, Tính, Ghi bảng, Thuyết minh, Mô phỏng, ?). Nút ? hiện `01_TRI_THUC_TINH/NN_*.md`.
- File `Tinh*.cs` là thuần .NET (không `Autodesk.*`) để `04_KIEM_THU_TINH/thu_tinh_toan.ps1` biên dịch thành exe chạy ca thử ngoài AutoCAD.
