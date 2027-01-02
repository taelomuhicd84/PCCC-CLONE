# EXIT, EXIT chỉ hướng, đèn sự cố, sơ đồ chỉ dẫn

Thao tác `den_exit` (mã: `07_CAD/19_TINH_TOAN_PCCC/17_DO_ROI_SU_CO/cad/BoTriExit.cs`), gọi hai bước giống `chuong_nut_den` (`bao_chay/chuong_nut_den.md`).
Phần thói quen rút từ hồ sơ mẫu là ĐỀ XUẤT, người dùng chưa chốt: `07_CAD/01_TRI_THUC_VE/mau/hoc-5-loai-cong-trinh.md` mục 4. Trị số và căn cứ từng số ở `03_DU_LIEU/bo_tri_chuong_exit.json`, không chép vào đây.

## Luật chắc chắn (TCVN 13456:2022)
- EXIT trên cửa: mọi lối ra vào buồng thang thoát nạn, lối ra trên đường thoát nạn, mọi cửa của phòng có từ hai lối ra (5.2.1).
- EXIT chỉ hướng: chỗ không nhìn thấy lối ra (5.2.2); hai biển kề nhau không quá trị số của 5.2.6, không kể biển tầm thấp.
- Đèn sự cố: chỗ phải có ở 5.1.1; độ rọi ở 5.1.2, tính bằng lõi phép tính 17 khi có thông số đèn. Máy không tự điền quang thông.
- Sơ đồ chỉ dẫn `DEN_SO_DO`: 5.2.9. Máy chỉ đặt khi `"so_do":true`; tầng có từ hai lối ra mà không khai thì nhắc.

## Cách máy chọn
- Mọi quãng đường (mũi tên, chỗ cần biển, khoảng cách giữa các biển, các nút) đọc từ một lưới ô chung của cả tầng. Hai vùng hành lang, sảnh giáp nhau không có tường, cửa, kính chắn thì coi là thông nhau. Đi, nhìn biển và chiều mũi tên đều hỏi cùng lưới này.
- Nét đơn trên layer tường, vách, kính, lan can là vách, không đi qua, không nhìn qua. Nét đơn trên layer khác (kể cả layer 0) chỉ là vách khi chạy dọc giữa hai vùng hành lang, sảnh. Nền, trần, dầm, trục, thang, nội thất, nét đứt thì không. Nét đơn chắn ngang hành lang có cảnh báo kèm toạ độ: thật ra đi qua được thì đổi nét sang layer `NEN`. Layer của xref (`tệp$0$layer`, `tệp|layer`) chỉ xét phần tên sau tiền tố.
- Ô giữa hai đầu tường chỉ có vách kính hay một nét chắn suốt, không có ký hiệu cánh cửa: là vách cố định, không phải cửa, có cảnh báo. Là cửa thì vẽ cánh.
- Hành lang bên (bộ nhận vùng bỏ vì không rải đầu báo) vẫn là đường thoát nạn.
- Cánh cửa đọc từ cung + nét cánh, cung vẽ bằng nét gãy cũng nhận: khe giữa hai đoạn vách mà có cánh thì là cửa, đi qua được nhưng không nhìn qua. Thiết bị không gắn lên cánh đang mở; cửa sát tường bên mà bộ quét bỏ sót thì lấy theo ký hiệu này.
- Mép bậc thang không phải mặt tường: trong 0,36 m sau mặt chạm còn nét bậc thì không gắn thiết bị. Tường không tô hatch mà có bậc sát ngay sau lưng cũng bị loại, máy dời sang chỗ khác; tô hatch thì vẫn gắn được.
- Đường tới lối ra chỉ đi trong hành lang, sảnh. Chỉ khi từ chỗ đó mọi lối ra đều phải xuyên phòng thường thì mới tính xuyên phòng, kèm cảnh báo tên phòng.
- Mọi chỗ đứng trong hành lang phải thấy một biển chỉ đúng đường: trong cự ly 5.2.6, không nhìn quá xiên (`exit_goc_nhin`), và mũi tên không đưa người đứng đó qua lối ra rồi vào đầu cụt. Máy chọn dần chỗ gắn được nhiều chỗ đứng nhìn thấy nhất, thường là tường đối diện đầu hành lang ở chỗ rẽ; ngã ba có thể cần mỗi nhánh một biển. Xét mỗi 0,5 m một chỗ đứng; cách chỗ nhìn thấy biển 1,25 m trở xuống thì coi như thấy.
- Mũi tên: từ chân biển đi 1 m, 2 m theo chiều đó đều phải gần lối ra hẳn lên. Chỗ nào không chắc thì không đặt biển; chỗ đứng còn lại không thấy biển thì cảnh báo kèm toạ độ.
- Tường ngăn đâm vào giữa ô cửa lối ra: người hai phía tường đều ra được qua nửa cửa phía mình, biển trên cửa đó không tính là nhìn thấy, có cảnh báo kèm toạ độ.
- Hai khu không có đường đi nối nhau thì khoảng cách 5.2.6 kiểm riêng từng khu.
- Cửa ra chỗ trống chỉ trả `chac:true` khi tên mặt bằng nói chắc là tầng trệt: TRỆT, hoặc TẦNG 1 mà cả bản vẽ không có chữ TRỆT; tên nằm trong `hop` hay ngay dưới nó, không kèm tên tầng khác, không có LỬNG, GÁC, MÁI, SÂN THƯỢNG, BAN CÔNG, KỸ THUẬT. Tầng khác, hoặc không đọc được tên tầng (cần chữ MẶT BẰNG), thì có thể là ban công, sân thượng: trả `chac:false`, phải xác nhận rồi mới khai vào `loi_ra`.
- Buồng thang theo tên chỉ `chac:true` khi tên không có chữ nào khác ngoài tên, số, kiểu thang (THANG BỘ N1). THANG TRANG TRÍ, THANG NỘI BỘ là chưa chắc; kho, WC, phòng kỹ thuật ở gầm thang, cạnh thang không phải thang.
- Gọi lại: biển chỉ hướng có sẵn được đọc mũi tên và xét như biển mới. Biển không dẫn về lối ra nào đang khai, EXIT không nằm ở lối ra đã khai thì không tính và có cảnh báo kèm toạ độ. Khai y nguyên thì không vẽ thêm gì.
- `loi_ra` khai lệch giữa ô rộng (mặt kính có một cánh cửa): EXIT nằm đúng chỗ đã khai, sơ đồ tìm chỗ quanh đúng cửa đó, kèm cảnh báo.
- Vùng không tên mà hẹp dài thì máy đoán là hành lang, bước 1 liệt kê ở `hanh_lang_doan`. Thật ra là phòng thì khai `"la_phong":[[x,y],...]` ở cả hai bước.

## Chưa tự làm
Biển tầm thấp `DEN_EXIT_THAP` (5.2.3), EXIT chỉ hướng trong phòng lớn không có hành lang, đèn sự cố trong phòng lớn và buồng thang (xem phép tính 17).

Nguyên văn điều khoản: `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn13456-2022-nguyen-van.md`.
