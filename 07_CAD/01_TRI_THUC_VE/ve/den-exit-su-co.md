# EXIT, EXIT chỉ hướng, đèn sự cố, sơ đồ chỉ dẫn

Thao tác `den_exit` (mã: `07_CAD/19_TINH_TOAN_PCCC/17_DO_ROI_SU_CO/cad/BoTriExit.cs`) tự đặt theo các luật dưới đây. Trị số, căn cứ và đề xuất nằm ở `03_DU_LIEU/bo_tri_chuong_exit.json`.
**QC** = quy chuẩn (TCVN 13456:2022), **ĐX** = đề xuất rút từ 9 hồ sơ mẫu, người dùng sửa được. Hai bước gọi giống `chuong_nut_den` (`bao_chay/chuong_nut_den.md`).

- **EXIT trên cửa**: mỗi lối ra của tầng, cửa vào buồng thang, mỗi cửa của phòng có từ hai lối ra (QC: 5.2.1). `"moi_phong":true` thêm mọi cửa phòng.
  Ký hiệu ở phía người đi tới, sát tường, giữa ô cửa, chữ đọc được (ĐX).
- **EXIT chỉ hướng**: chỗ rẽ, ngã ba trong hành lang (QC: 5.2.2); chia đoạn dài để hai biển kề nhau không quá trị số của 5.2.6 (QC), kể cả biển trên cửa, không kể biển tầm thấp.
  Từ chỗ rẽ nhìn thấy ngay EXIT trên cửa thì không thêm (ĐX). Mũi tên theo quãng đường ngắn nhất; hai phía xấp xỉ nhau thì dùng biển hai hướng (ĐX).
  Block `DEN_EXIT_HUONG_TRAI`, `DEN_EXIT_HUONG_HAI` là biến thể hình của `DEN_EXIT_HUONG`, đếm chung một mã.
- **Đèn sự cố**: cạnh mỗi EXIT trên cửa; dọc hành lang, sảnh (QC chỗ phải có: 5.1.1). Có thông số đèn (`"den"`) thì chọn chỗ theo độ rọi (QC: 5.1.2, lõi phép tính 17);
  không có thì rải theo bước đề xuất và cảnh báo chưa tính độ rọi. Không tự điền quang thông.
- **Sơ đồ chỉ dẫn** `DEN_SO_DO`: chỉ khi `"so_do":true`, mỗi lối ra một cái trên tường cạnh cửa (QC khi nào phải có: 5.2.9; chỗ đặt: ĐX). Tầng có từ hai lối ra mà không khai thì máy nhắc.

Chưa tự làm: biển tầm thấp `DEN_EXIT_THAP`, EXIT chỉ hướng trong phòng lớn không có hành lang, đèn sự cố trong phòng lớn và buồng thang (xem phép tính 17).

Nguyên văn điều khoản: `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn13456-2022-nguyen-van.md`.
