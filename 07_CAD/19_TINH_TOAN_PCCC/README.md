# 19_TINH_TOAN_PCCC/ — plugin AutoCAD tính toán PCCC

Dự án con của `07_CAD/` (người dùng giao 2026-12-01). Luật riêng: `CLAUDE.md`. Phiên mới đọc `00_QUAN_LY_DU_AN/TIEN_DO.md` trước.

## Cây thư mục (đánh số như `07_CAD/`)
`00`–`05` là quản lý, tri thức, luật, dữ liệu, kiểm thử, khung chung; từ `06` trở đi **mỗi số là MỘT phép tính** (sửa phép tính nào chỉ vào thư mục đó).
Trong một phép tính: `cad/` (quét vùng, lõi tính, vẽ kết quả; vào `TKPCCC.Cad.dll`), `ui/` (bảng nhập, nút ?; vào `TKPCCC.UI.dll`).
Công thức + căn cứ của phép tính `NN` nằm ở `01_TRI_THUC_TINH/NN_*.md` (cùng số), ca thử ở `04_KIEM_THU_TINH/`.
```
19_TINH_TOAN_PCCC/
├─ CLAUDE.md · README.md        luật riêng · bản đồ này
├─ 00_QUAN_LY_DU_AN/            TIEN_DO.md · LICH_SU.md · KE_HOACH.md · khao_sat/ (báo cáo khảo sát: kiến trúc plugin, API quét vùng, tri thức 4 nhóm, soát Excel)
├─ 01_TRI_THUC_TINH/            công thức + căn cứ từng phép tính (một file một số, nội dung nút ?), trỏ file nguyên văn ở 01_TRI_THUC/, 02_DIEU_KHOAN/ gốc
├─ 02_LUAT_TINH/                LUAT.md: phép tính ↔ điều khoản ↔ file nguyên văn ↔ tiêu chí ĐẠT / KHÔNG ĐẠT
├─ 03_DU_LIEU_TINH/             bảng số JSON plugin đọc (hệ số K, ống, nhiệt trị vật liệu, dB thiết bị, quang thông đèn...)
├─ 04_KIEM_THU_TINH/            ca thử có đáp số + thu_tinh_toan.ps1 (lõi tính chạy ngoài AutoCAD)
├─ 05_NEN_TANG_TINH/            khung chung: quét vùng, sổ căn cứ, bảng trên bản vẽ, biểu đồ, bản đồ màu, thuyết minh HTML, bảng Tính toán + nút ?
│
├─ 06_TAI_TRONG_CHAY/           tải trọng cháy, phân hạng nguy hiểm cháy (B1–B4), áp suất nổ (hạng A, B)
├─ 07_KHOANG_CACH_PCCC/         khoảng cách phòng cháy giữa các nhà, công trình, giáp ranh
├─ 08_GIAO_THONG_CHUA_CHAY/     đường, bãi đỗ xe chữa cháy, lối vào từ trên cao
├─ 09_THOAT_NAN/                số người, số lối ra, bề rộng, chiều dài đường thoát nạn, thời gian thoát nạn
├─ 10_THUY_LUC/                 sprinkler đầu kín, drencher đầu hở, pre-action, họng nước vách tường
├─ 11_BOT_FOAM/                 chữa cháy bằng bọt đầu kín / đầu hở, bội số nở thấp – trung – cao
├─ 12_BOM/                      công suất bơm, đường đặc tính, ghép song song / nối tiếp, điểm làm việc
├─ 13_HUT_KHOI_BU_KHI/          hút khói, bù khí, chọn quạt (lưu lượng + cột áp)
├─ 14_TANG_AP/                  tăng áp buồng thang, buồng đệm, giếng thang máy
├─ 15_THONG_GIO_TU_NHIEN/       thoát khói / thông gió tự nhiên
├─ 16_AC_QUY_BAO_CHAY/          dung lượng ắc quy dự phòng báo cháy
├─ 17_DO_ROI_SU_CO/             độ rọi đèn chiếu sáng sự cố, đèn exit (mô phỏng bản đồ lux + ảnh)
└─ 18_AM_THANH_BAO_CHAY/        mức âm thanh còi, loa báo cháy (mô phỏng bản đồ dB + ảnh)
   (phép tính sau này lấy số kế tiếp: 19_...)
```
Thư mục phép tính được tạo khi có mã; danh sách trên là kế hoạch (`00_QUAN_LY_DU_AN/KE_HOACH.md`).
