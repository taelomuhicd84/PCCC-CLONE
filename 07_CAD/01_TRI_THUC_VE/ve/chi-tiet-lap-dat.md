# Tờ chi tiết lắp đặt và tờ ghi chú

Thao tác `chi_tiet`, `thuyet_minh` có `"to":true` (cú pháp ở `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`). Mã: `07_CAD/09_PCCC/08_CHI_TIET/`.
Hình do máy tự dựng bằng nét, không chép khối của đơn vị nào. Cách trình bày học từ 40 công trình mẫu: `07_CAD/01_TRI_THUC_VE/mau/hoc-to-in-chi-tiet.md`.

## Chọn hình

| Hình | Có khi bản vẽ có | Cho thấy |
|---|---|---|
| `TU_BC` | `BC_TT` | tủ trung tâm: khoảng cao của phần điều khiển, khoảng trống trước tủ, nguồn riêng, tiếp địa |
| `NUT_CHUONG` | nút ấn, chuông, đèn, tổ hợp, còi đèn | số cao, nửa cầu trống trước nút, cách cửa. Chỉ có còi đèn thì vẽ còi đèn thay chuông |
| `DAU_BAO` | đầu báo khói, nhiệt, hỗn hợp kiểu điểm | dưới sàn bê tông, dưới trần giả, bảng khoảng cách cảm biến tới trần |
| `DEN_PHONG` | `BC_CHI_THI` | đèn ngoài hành lang cạnh cửa, dây về đầu báo trong phòng; `"den":"tren_cua"` thì đặt trên cửa |
| `TU_CC` | `HVT_TU` | mặt ngoài, mặt trong, mặt bên; một cuộn hay hai cuộn vòi (`"so":{"cuon":2}`) |
| `DAU_PHUN` | `SPR_DAU_UP`, `SPR_DAU_DOWN` | đúng loại có trên bản vẽ; đai giữ cuối nhánh. Đầu phun gắn tường chưa có hình |
| `TREO_ONG`, `XUYEN_SAN`, `XUYEN_TUONG` | ống chữa cháy | ba kiểu giá, bảng khoảng cách; ống lồng, vật liệu chèn |
| `HONG_TIEP` | `NUOC_TIEP`, hoặc có đầu phun, tủ nước (kèm nhắc) | hai cửa, van một chiều, van xả, bệ |
| `EXIT_CUA`, `EXIT_TRAN`, `SU_CO` | `DEN_EXIT`, `DEN_EXIT_HUONG`, `DEN_SUCO` | cách treo, cấp điện, số cao |

## Trị số

Mọi trị số nằm ở `03_DU_LIEU/bo_tri_chuong_exit.json`, khoá `ct_*`, mỗi khoá ghi `can_cu` + `tep` (tệp nguyên văn: dòng) hoặc `de_xuat`.
Kích thước trên hình tự đo từ hình nên đổi số cao ở `so` thì các đoạn còn lại tự cộng lại.

Là đề xuất, chờ người dùng chốt: số cao chuông 2,4 m, đèn báo phòng 2,2 m, EXIT 2,4 m, đèn sự cố 2,6 m; cỡ tủ 400 × 600 × 200 và 800 × 1000 × 300; ống lồng thò 50 mm; kẹp ống luồn cách hộp 200, cách nhau 1000; bảng khoảng cách giá treo, cỡ ty.

## Tờ ghi chú

Lấy văn mẫu ở `mau-thuyet-minh-pccc.md`, ngắt hai cột theo đoạn; dòng đề mục ở chân cột theo đoạn của nó sang cột sau. Số liệu của công trình (lưu lượng, bể, bơm) chưa tự điền: đọc lại, sửa tay.
Văn mẫu báo cháy ghi nút ấn cao 1,5 m, hình mặc định 1,4 m: muốn khớp thì ghi `"so":{"nut":1.5}`.
