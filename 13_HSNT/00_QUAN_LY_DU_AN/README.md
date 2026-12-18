# 13_HSNT — Máy lập hồ sơ nghiệm thu PCCC

Đưa bảng thống kê thiết bị (Excel) + bản vẽ hoàn công PDF (hoặc Excel thông tin) ⇒ ra bộ hồ sơ nghiệm thu hoàn chỉnh, cây thư mục y mẫu:

```
HSNT_<tên công trình>/
  1. BBNT VLĐV/                    nghiệm thu vật liệu đưa vào sử dụng (1.1 đèn, 1.2 báo cháy, 1.3 bình, 1.4 vách tường, 1.5 sprinkler, 1.6 bơm)
  2. BBNT LẮP ĐẶT/                 2.1 báo cháy + đèn, 2.2 bình, 2.3 chữa cháy
  3. BBNT ĐƠN ĐỘNG/
  4. BBNT LIÊN ĐỘNG/               4.1 có tải, 4.2 không tải
  5. NT HOÀN THÀNH/                báo cáo KQ, BB kiểm tra, PC18, NT hoàn thành công trình
  6. BẢN VẼ HOÀN CÔNG/             để trống — tự bỏ file vào
  7. TÀI LIỆU HƯỚNG DẪN VẬN HÀNH/  O&M FA (khi có báo cháy), O&M FF (khi có chữa cháy)
```

## Cách dùng
1. **Khối lượng** — chép `02_DU_LIEU_VAO/KHOI_LUONG_MAU.xlsx` (form "THỐNG KÊ THIẾT BỊ PCCC"), điền số:
   `HẠNG MỤC | STT | TÊN THIẾT BỊ | <các khu: NHÀ XƯỞNG, NHÀ PHỤ TRỢ, …> | TỔNG`.
   - Cột khu (giữa TÊN THIẾT BỊ và TỔNG) thêm / bớt / đổi tên tùy công trình; mỗi khu thành một "Vị trí" trong bảng VLĐV và một dòng câu báo cháy.
   - HẠNG MỤC: `BÁO CHÁY`, `EXIT-EM`, `BÌNH CHỮA CHÁY`, `CHỮA CHÁY` (gộp ô dọc được). Trong CHỮA CHÁY máy tự xếp theo tên thiết bị:
     có SPRINKLER / ĐẦU PHUN ⇒ sprinkler; có BƠM / BỂ NƯỚC / TỦ ĐIỀU KHIỂN ⇒ trạm bơm; còn lại ⇒ vách tường.
   - Số lấy theo các cột khu; cột TỔNG chỉ để đối chiếu (lệch thì máy cảnh báo). Hệ thống không có số nào ⇒ bỏ biên bản / đoạn văn của nó.
2. **Thông tin công trình** — một trong hai:
   - `-BanVe <BVHC.pdf>`: máy đọc bìa + khung tên bản vẽ hoàn công (tên CT, địa điểm, CĐT / thi công / giám sát / thiết kế, người ký,
     địa chỉ, diện tích sàn từ bảng tính bình, bể nước, ống chính) và ghi ra `THONG_TIN_TU_BAN_VE.xlsx` trong thư mục kết quả.
     Cần `pdftotext` (có sẵn trong Git for Windows); PDF scan không có lớp chữ thì không đọc được.
   - `-ThongTin <xlsx>`: file theo mẫu `THONG_TIN_CONG_TRINH_MAU.xlsx` — sheet `CONG_TRINH` (KHOA | GIA_TRI | GHI_CHU) và sheet `DON_VI`
     (VAI_TRO = CDT / TC / GS / TK | TEN_DON_VI | DIA_CHI | DANH_XUNG | NGUOI_DAI_DIEN | CHUC_VU). CĐT là cá nhân: để trống TEN_DON_VI. TK trống thì lấy như TC.
   Ô mô tả để trống (TU_BAO_CHAY, MO_TA_BAO_CHAY, MO_TA_TRAM_BOM, MO_TA_CC_TRONG_NHA, QUY_MO) máy tự lập từ bảng thống kê.
   NGAY_NT trống ⇒ ngày / tháng để chấm "...." điền tay.
3. Chạy:
   ```
   powershell -ExecutionPolicy Bypass -File 13_HSNT\03_SCRIPTS\lap_hsnt.ps1 -KhoiLuong <THONG_KE.xlsx> -BanVe <BVHC.pdf>
   ```
   Kết quả: `12_KET_QUA/HSNT_<TEN_CT>/`. Soát `THONG_TIN_TU_BAN_VE.xlsx` (danh xưng Ông/Bà, chức vụ, ngày NT, quy mô),
   sửa rồi chạy lại với `-ThongTin <file đó>`. Thêm `-Ra <thư mục>` để ra chỗ khác.
## Sửa mẫu
Mỗi hạng mục 1 thư mục trong `01_MAU_BIEN_BAN/`: mở `.docx` bằng Word, sửa chữ, giữ các ô:
- Công trình: `{{TEN_CT}}`, `{{TEN_CT_HOA}}`, `{{DIA_DIEM}}`, `{{DIA_DIEM_HOA}}`, `{{TINH_TP}}`, `{{NGAY}}`, `{{THANG}}`, `{{NAM}}`, `{{GIO_BD}}`, `{{GIO_KT}}`,
  `{{GIO_BD_CHU}}`, `{{SO_PC18}}`, `{{QUY_MO}}`, `{{TU_BAO_CHAY}}`, `{{MO_TA_BAO_CHAY}}`, `{{MO_TA_TRAM_BOM}}`, `{{MO_TA_BE_NUOC}}`, `{{MO_TA_CC_TRONG_NHA}}`, `{{ONG_CHINH}}`
  (mọi khóa thêm vào sheet CONG_TRINH đều dùng được làm ô).
- Đơn vị (X = `CDT`, `TC` thi công, `GS` giám sát, `TK` thiết kế): `{{X_TEN}}`, `{{X_TEN_HOA}}`, `{{X_XUNG}}`, `{{X_DAI_DIEN}}`, `{{X_CHUC_VU}}`, `{{X_DIA_CHI}}`,
  `{{X_KY_DON_VI}}` (tên đơn vị in hoa ở khối ký).
- Từ khối lượng: `{{DS_BAO_CHAY}}`, `{{DS_DEN}}`, `{{DS_BINH}}`, `{{DS_CHUA_CHAY}}` ("03 đầu báo…, 83 …"), `{{DS_ZONE}}` (mỗi zone 1 dòng),
  `{{HM_CHUA_CHAY}}`, `{{HM_CHUA_CHAY_C}}`, `{{HM_BAO_CHAY_DEN_C}}`, `{{GIAI_PHAP_HT}}`; bảng thiết bị VLĐV `{{BANG_IV}}`, `{{BANG_V}}`.
- Đoạn chỉ giữ khi có hệ thống: bọc `{{#BAO_CHAY}} … {{/BAO_CHAY}}` (tên: BAO_CHAY, DEN, BINH, VACH_TUONG, SPRINKLER, BOM, CHUA_CHAY, nối `|` = hoặc).
  Thẻ nằm trong ô bảng ⇒ bỏ cả dòng bảng, đánh lại STT.

Bộ mẫu sinh từ hồ sơ thật bằng `03_SCRIPTS/tao_mau.ps1 -Goc <thư mục HSNT>` theo luật `03_SCRIPTS/quy_tac_mau.json`.
O&M (thư mục 7) là tài liệu hãng: chỉ giữ trên máy, không đẩy GitHub.

## Thư mục
| Thư mục | Nội dung |
|---|---|
| `00_QUAN_LY_DU_AN/` | README (file này), TIEN_DO |
| `01_MAU_BIEN_BAN/` | mẫu .docx theo cây 1.→7. |
| `02_DU_LIEU_VAO/` | 2 Excel mẫu (số liệu giả): form thống kê thiết bị, thông tin công trình |
| `03_SCRIPTS/` | `lap_hsnt.ps1`, `doc_ban_ve.ps1`, `tao_mau.ps1`, `tao_excel_mau.ps1`, `hsnt_chung.ps1`, `quy_tac_mau.json` |
| `04_KIEM_THU/` | `chay_thu.ps1 [-BanVe <pdf>]`, `doc_chu.ps1` |
