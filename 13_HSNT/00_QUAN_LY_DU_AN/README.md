# 13_HSNT — Máy lập hồ sơ nghiệm thu PCCC

Đưa 2 file Excel ⇒ ra bộ hồ sơ nghiệm thu hoàn chỉnh, cây thư mục y mẫu:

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
1. Chép 2 file mẫu ở `02_DU_LIEU_VAO/`, điền số liệu công trình:
   - `THONG_TIN_CONG_TRINH_MAU.xlsx` — sheet `CONG_TRINH` (KHOA | GIA_TRI | GHI_CHU) và sheet `DON_VI`
     (VAI_TRO = CDT / TC / GS / TK | TEN_DON_VI | DIA_CHI | DANH_XUNG | NGUOI_DAI_DIEN | CHUC_VU).
     CĐT là cá nhân: để trống TEN_DON_VI. TK trống thì lấy như TC.
   - `KHOI_LUONG_MAU.xlsx` — sheet `KHOI_LUONG` (HE_THONG | VI_TRI | TEN_THIET_BI | DVT | SO_LUONG | ZONE | GHI_CHU).
     HE_THONG: `BAO_CHAY`, `DEN`, `BINH`, `VACH_TUONG`, `SPRINKLER`, `BOM`. Hệ thống không có dòng nào ⇒ bỏ biên bản / đoạn văn của nó.
     Số kiểu Việt Nam được ("1.200", "3,5"). SO_LUONG trống ⇒ chỉ vào câu zone, không vào bảng.
2. Chạy:
   ```
   powershell -ExecutionPolicy Bypass -File 13_HSNT\03_SCRIPTS\lap_hsnt.ps1 -KhoiLuong <KL.xlsx> -ThongTin <TT.xlsx>
   ```
   Kết quả: `12_KET_QUA/HSNT_<TEN_CT>/`. Thêm `-Ra <thư mục>` để ra chỗ khác.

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
| `02_DU_LIEU_VAO/` | 2 Excel mẫu (số liệu giả) |
| `03_SCRIPTS/` | `lap_hsnt.ps1`, `tao_mau.ps1`, `tao_excel_mau.ps1`, `hsnt_chung.ps1`, `quy_tac_mau.json` |
| `04_KIEM_THU/` | `chay_thu.ps1`, `doc_chu.ps1` |
