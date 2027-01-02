# Sơ đồ nguyên lý (thao tác spec `so_do`, G5)

Mã: `07_CAD/09_PCCC/04_SO_DO_NGUYEN_LY/cad/` (`SoDo.cs` chung và `bc`, `SoDoCcNuoc.cs` `spr`, `SoDoDiaChi.cs` `bc_dc`, `SoDoGio.cs` `gio`). Từ vựng: `07_CAD/01_TRI_THUC_VE/TU_VUNG.md` (dòng `so_do`). Ví dụ: `07_CAD/01_TRI_THUC_VE/vi_du/so_do.json` (chữa cháy nước), `07_CAD/01_TRI_THUC_VE/vi_du/so_do_bc.json` (báo cháy).
Có hệ CHỮA CHÁY BẰNG NƯỚC (`he:"spr"`), BÁO CHÁY HỆ THƯỜNG (`he:"bc"`) và BÁO CHÁY ĐỊA CHỈ (`he:"bc_dc"`), HÚT KHÓI, BÙ KHÍ, TĂNG ÁP (`he:"gio"`, mục cuối). Vạch tầng + cao độ có ở `spr` và `bc_dc` (tên tầng, cao độ ghi trên vạch); `bc` không vẽ tầng (theo hồ sơ thật).

## Chữa cháy bằng nước (`he:"spr"`)
Hình dựng ở `19_TINH_TOAN_PCCC/10_THUY_LUC/cad/HinhTang.cs` (phần tầng, trục) nối vào `HinhBom.cs` (trạm bơm), cùng bộ ký hiệu `PCCC_SD_*` và layer `PCCC_TT_SD_*` với sơ đồ bơm, sơ đồ không gian: người dùng thay ký hiệu ở `MAU_SO_DO.dwg` thì ba sơ đồ đổi theo.
Không dùng block `SPR_*` của thư viện mặt bằng để số lượng trên sơ đồ không lẫn vào khối lượng.

| Chi tiết | Nguồn |
|---|---|
| Hai trục cấp, mỗi tầng một mạch vòng nối cả hai trục; một trục thì cảnh báo | TCVN 7336:2021 5.2.24 |
| Mỗi trục vào tầng: van giám sát, công tắc dòng chảy | TCVN 7336:2021 5.1.15 + hồ sơ mẫu |
| Van báo động ở trạm; ở nhánh tầng khi mọi tầng có đầu phun đều có `SPR_VAN_BD` | theo mặt bằng; số đầu một cụm: 5.2.3 (`cc_cum`, `cc_cum_ctdc`) |
| Tủ lấy nước từ vòng khi vòng từ DN65, nhỏ hơn thì từ trục cuối | QCVN 10:2025/BCA H.2.15 (`hn_ong_min`) |
| Họng chờ tiếp nước ngoài nhà, có van một chiều, khi có tủ | QCVN 10:2025/BCA H.2.13 |
| Van giảm áp trước tủ khi cột áp bơm quá 40 m hoặc mặt bằng có `HVT_GIAM_AP` | như sơ đồ cụm bơm (`SoLieuBom.CanGiamAp`) |
| Van xả khí đầu trục, trục xả DN50 về hố ga, tối đa bốn đầu phun và "....." mỗi cạnh, tối đa ba tủ, cột số lượng bên phải, các tầng cách đều | đề xuất, rút từ hồ sơ mẫu đã thẩm duyệt |

Trị số quy chuẩn ở `03_DU_LIEU/bo_tri_chuong_exit.json` (khoá `cc_*`, `hn_ong_min`). Đầu vào, kết quả: `TU_VUNG.md`.
- Số lượng mỗi tầng đếm trong `hop` của tầng. Block có gốc đặt xa hình (quá hai lần cỡ hình) thì xét theo tâm hình. Ống tính trọn cho khung chứa điểm giữa của nét.
- Máy không chắc thì cảnh báo: mặt bằng thiếu van, thiếu cỡ ống (ghi `DN?`), đầu phun ngoài mọi khung, hệ chưa vẽ được (màng nước, van tràn, trụ ngoài nhà).
- Đầu vào sai (hai khung đè nhau, sơ đồ đè lên khung, quá hai trục, mã lạ) báo lỗi trước khi vẽ, hình cũ giữ nguyên.

## Khối lượng (chống đếm trùng)
Sơ đồ `bc`, `bc_dc` nằm trên layer bắt đầu bằng `PCCC_SODO`, hàm `Duyet` (dùng cho `dem` và `PCCC_BOC`) bỏ qua các layer đó. Sơ đồ `spr` có dấu XData `sodo`, cũng bị bỏ qua khi đếm và khi quét ống tính thủy lực. Số lượng thật chỉ lấy từ mặt bằng.
Hệ quả: van chỉ vẽ trên sơ đồ (không có trên mặt bằng) thì không vào khối lượng, phải đặt trên mặt bằng hoặc cộng tay.
Kiểm: `07_CAD/04_KIEM_THU/ca_so_do_cc.ps1`.

## Báo cháy hệ thường (`he:"bc"`)
`{"op":"so_do","he":"bc","p":[x,y],"tu":"BC_TT","day":"DAY_BC","toi_da":25,"h":3000,"tang":[{"ten":"TẦNG 1","cot":0,"zone":[{"ten":"ZONE 1","dem":{"BC_KHOI":12,"BC_NUTAN":1}},...]},{"ten":"TẦNG 2","cot":4200,"dem":{...}},{"ten":"MÁI","cot":8400}]}`
- `toi_da` bắt buộc, truyền từ spec (giới hạn đầu báo một zone theo `07_CAD/02_LUAT_VE/LUAT.md` BC-04; người dùng dặn không quá 25). Zone vượt thì báo lỗi, không vẽ.
  Plugin chỉ kiểm số đầu báo (vật tư có tên bắt đầu "Đầu báo"), KHÔNG kiểm giới hạn m² (việc của AI thiết kế khi chia zone).
- `zone` mỗi tầng một hay nhiều; tầng chỉ có `dem` = một zone. `dem` lấy từ kết quả `dem` của từng zone trên mặt bằng.
- Không có tờ sơ đồ báo cháy trong bộ mẫu `test_HA2.pdf`, nên bố trí TỰ ĐẶT; ký hiệu lấy theo mẫu mặt bằng (`mau-ban-ve-pccc.md` mục 2):

| Chi tiết | Nguồn |
|---|---|
| Mỗi zone một dây riêng về tủ, cuối zone điện trở cuối dây; nhãn "Zone n" | bản mẫu (mặt bằng báo cháy: "Zone 1 về tủ TTBC", điện trở cuối dây ký hiệu Ω) + lời dạy người dùng (`tu-duy-di-day-di-ong.md` mục 1, 2) |
| Ký hiệu đầu báo S, H, nút ấn N, chuông C, đèn DL, tủ TT | block thư viện `PCCC_Blocks.dwg` (chữ trong vòng tròn như mẫu) |
| Điện trở cuối dây: mã MỚI `BC_DTCD`, block mặc định chữ `R` | TỰ ĐẶT (font txt.shx không có Ω) |
| Tủ = khung chữ nhật + block `BC_TT` trên tầng thấp nhất, bó dây zone đứng cạnh nhau cách 300 | TỰ ĐẶT |
| Dây zone đi đứng từ tủ lên tầng của zone, rẽ ngang qua thiết bị; dây vượt nhau vẽ nét cầu | TỰ ĐẶT |
| Mỗi loại thiết bị một cột (thứ tự như danh mục), trên ký hiệu ghi `x<số>`; chú thích tên cột dưới vạch tầng thấp nhất; tên tủ + tên dây dưới tủ | TỰ ĐẶT |
| Dây zone trong tầng ở 0,4 h đến 0,85 h trên vạch sàn, chia đều theo số zone | TỰ ĐẶT (plugin tự tăng `h` cho dây cách nhau đủ chữ `x<số>` + ký hiệu, dây thấp nhất không chạm khung tủ) |
| Dây vẽ nét liền (mẫu mặt bằng vẽ nét đứt) | TỰ ĐẶT, chưa đổi loại đường |

Vẽ thử: `12_KET_QUA/cad_mau/cad/so_do/so_do_bc.json` (2 tầng + mái, 3 zone, SỐ ĐẾM GIẢ ĐỊNH), ảnh `anh/so_do_bc_1.png`.

## Còn lại của G5
- Sơ đồ địa chỉ: van xả tràn và kiểu đấu riêng của từng thiết bị ngoại vi (người dùng sẽ bổ sung); mã riêng cho đầu báo khói địa chỉ trên trần giả; ký hiệu module giám sát khác ký hiệu module điều khiển.
- Chữa cháy nước: màng nước (drencher), van tràn, trụ ngoài nhà, chia vùng áp lực theo chiều cao (nhà từ 17 tầng) chưa vẽ, máy cảnh báo.
- Cao độ tầng đọc tự động từ mặt đứng PDF (hiện người/AI nhập `cot`).

### Bố cục `bc` giống quy cách trang 11 hồ sơ thật (làm lại 2026-11-13, người dùng dặn "giống 100 %")
Nguồn: `12_KET_QUA/cad_mau/drive_goc/trang11.png` (PDF gốc `cong_trinh.pdf` trang 11, đọc nét vector bằng PyMuPDF), mô tả `mau-so-do-that.md`.
Ví dụ dựng lại đúng số liệu trang 11: `07_CAD/01_TRI_THUC_VE/vi_du/so_do_bc.json`. Ảnh so sánh: `12_KET_QUA/cad_mau/cad/so_do/anh/so_do_bc_3.png`.
- Toạ độ trong `SoDo.cs` viết theo pt của trang 11 (A3), đổi ra bản vẽ bằng S = 33 mm/pt × k (vòng H của bảng ký hiệu 12,12 pt = 400 mm như block thư viện).
  Gốc `p` = góc dưới trái mặt tủ. Hàng zone cách `h` (mặc định 1500 mm, tối thiểu 38 pt). Phần bên phải bó dây cố định theo tủ; bảng ký hiệu đặt ở đỉnh trang hoặc cao hơn nếu nhiều zone.
- Ký hiệu (quy tắc người dùng): dùng block mang mã thiết bị đã có trong bản vẽ, KHÔNG ghi đè bằng thư viện (`NapBlock` chỉ chép mã bản vẽ chưa có; riêng lệnh `PCCC_LIB` vẫn cập nhật).
  Hình block mặc định các mã báo cháy lấy từ nét vector bảng ký hiệu trang 11: `07_CAD/15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json`, sinh bằng `07_CAD/.claude/skills/tkpccc-cad-console/scripts/hinh_tu_pdf.py`
  (H, S, thiết bị chỉ thị + HL, OS&Y, FS, van báo động); nút ấn, điện trở cuối dây, còi đèn, điện thoại và các mã khác vẽ ở `ve_hinh.py` cùng thư mục. Thư viện cũ còn block mặc định vòng tròn + chữ thì `PCCC_LIB` vẽ lại; block người dùng đã sửa giữ nguyên.
  Trên sơ đồ ký hiệu phóng so với bảng ký hiệu theo `TlKyHieu` (đo trang 11: đầu báo 1,75; nút ấn 1,95; còi 1,83; FS 1,35, trước là 1,65 khi gốc còn ở tâm; OS&Y 1,43; Ω 0,87).
- Dây: mỗi mã dây một layer (`layer_so_do`, `net`, `mau` trong `03_DU_LIEU/vat_tu.json`): `DAY_BC_10` tín hiệu 2C×1,0 Cu-PVC nét đứt (DASHED), `DAY_BC_10_FR` 2C×1 Cu-PVC/FR nét có chữ FR
  (loại đường `PCCC_FR` tạo trong mã), `DAY_NGUON_15` nguồn 2C×1,5 Cu-PVC nét gạch chấm (DASHDOT), `DAY_NGUON_15_FR` nguồn 2C×1,5 Cu-PVC/FR nét liền. Bản vẽ có sẵn layer thì giữ nét/màu người dùng.
  Bảng ký hiệu in mẫu nét bằng chính layer đó. Dây ngắt qua ký hiệu (trang 11 ký hiệu che dây); ký hiệu chỉ chạm dây bằng chân (FS, đầu phun) thì dây đi liền.
- Bảng tính nguồn theo phụ lục C TCVN 7568-14:2025 (công thức C.1, C.2, C.3 ở `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md`): C20 = hs[(IQ×TQ)+FC(IA×TA)], IC = hs[(IQ×tq_nap)+(IA×ta_nap)]/t_nap (`ta_nap` không ghi = 0,5 h: 30 min của C.2.1, không đổi theo TA), IPSE = IQ+IC;
  IQ, IA cộng dòng tủ `i_tu`. Mọi hệ số và dòng từng loại thiết bị truyền từ spec; số lượng cộng từ zone, `sl` ghi đè được (trang 11 tính "trên 1 tầng": 59 H, 24 S, 28 còi, 3 nút, 11 đèn —
  KHÔNG khớp số trên sơ đồ, nên ví dụ ghi `sl`). Kiểm tay: IA 4081 mA, IQ 103,481 mA, C20 8,20568 Ah, IC 0,133 A, IPSE 0,24 A.
- Tự đặt / khác trang 11: tủ vẽ bằng nét trong mã (số đèn zone theo `zone_tu`), không phải block; vị trí ký hiệu theo cột cố định (nút ấn 697 pt, đầu báo từ 763 pt) trong khi trang 11 đặt tay xê dịch;
  chữ mô tả zone giám sát mặc định = tên các thiết bị + (khu vực), muốn y hệt trang 11 thì ghi `ghi`; bảng ký hiệu thiếu dòng "đầu báo khói kiểu điểm trên trần" (chưa có mã riêng);
  màu theo layer (trang 11 in đen trắng); ghi chú bó dây lấy tên dây `day_truc`.

## Báo cháy địa chỉ (`he:"bc_dc"`)
Mã: `07_CAD/09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDoDiaChi.cs`. Chữ viết tắt thiết bị ngoài và số đầu báo tối đa một ZM: `03_DU_LIEU/so_do_dia_chi.json` (người dùng sửa được). Ca thử: `07_CAD/04_KIEM_THU/ca_so_do_dc.ps1`.
`{"op":"so_do","he":"bc_dc","p":[x,y],"du_phong":1,"tang":[{"ten":"TẦNG 1","loop":1,"dem":{"BC_KHOI_DC":12,"BC_NUTAN_DC":2,"BC_COI_DEN":2},"zm":[{"BC_NHIET":19,"BC_NUTAN":2}],"gs":{"Van giám sát":1},"dk":{"Thang máy":1}}]}`
- `p` = đầu trái vạch sàn thấp nhất. `tang` khai từ dưới lên; mọi tầng có `cot` thì xếp theo `cot`. Tầng có nhiều loop: nhiều phần tử cùng `ten`, mỗi phần tử một loop.
- Bố cục theo sơ đồ mẫu nhà nhiều tầng: mỗi tầng một hộp kỹ thuật ở trục đứng, từ hộp ra một vòng chữ nhật (đường đi ở trên, đường về ở dưới); ký hiệu nằm trên đường dưới, số lượng ngay trên ký hiệu, cột thẳng hàng qua các tầng.
  Thứ tự: bộ cách ly, CM, R2ML, chuông địa chỉ, nút ấn và tổ hợp địa chỉ, module giám sát, ZM, khói, nhiệt, mã địa chỉ khác và `BC_IO`, module điều khiển.
- Đấu dây theo `tu-duy-di-day-di-ong.md` mục 2: đầu báo, nút thường về ZM (cuối nhánh có điện trở cuối dây); chuông, đèn thường (cả đèn chỉ thị ngoài nhà `BC_CHI_THI_NGOAI`) về CM; van, thiết bị cần giám sát về module giám sát (ghi chữ GS);
  module điều khiển (ghi chữ ĐK), CM, R2ML và tổ hợp địa chỉ `BC_TOHOP_DC` đấu T vào đường nguồn 24 V về tủ. Module giám sát và điều khiển dùng chung ký hiệu `BC_MODULE` nên phải ghi thêm chữ.
- Chuông địa chỉ, còi đèn địa chỉ (`BC_CHUONG_DC`, `BC_COI_DEN_DC`): vòng có R2ML thì lấy 24 V từ R2ML, R2ML về tủ (`bao_chay/day_zone.md`); vòng không có R2ML thì đấu T thẳng vào đường 24 V về tủ.
- Phân loại mã giống `day_bc` của mặt bằng: `BC_KHOI_TRAN` là đầu báo thường, phải qua ZM (loại địa chỉ dùng `BC_KHOI_DC`). `BC_CAP_NHIET`, `BC_KHI_GAS`, `BC_HUT` (bộ có đầu ra rơ le) khai ở `gs`. `BC_HOP_MODULE` bỏ qua.
- Dây từ module điều khiển tới thiết bị ngoài: khoá `day_dk`, mặc định `CAP_DK_FR` (TCVN 7568-14:2025, 5.14.6). Nhánh ZM và giám sát: `day_zone`.
- Có cả `iso` lẫn `BC_ISO` trong `dem` thì lấy `iso`, lệch nhau thì có dòng `nhac`. `ghi_chu` là chuỗi hoặc mảng chuỗi.
- Mỗi thiết bị ở `gs`, `dk` một module. Tầng có chuông thường thì một CM; nhiều hơn thì ghi `BC_CM` trong `dem`.
- Thứ tự dây ở trục đứng (loop lớn ngoài cùng bên trái, 24 V bên phải) và lối ra đáy hộp kỹ thuật làm cho không dây nào cắt nhau, nên sơ đồ không cần nét cầu (ca thử kiểm số chỗ cắt bằng 0).
- Dây loop mặc định `DAY_LOOP` (chống nhiễu): TCVN 7568-14:2025, 5.14.10.2 cho phép không chống cháy khi nối mạch vòng; muốn chống cháy thì `"day":"DAY_LOOP_FR"`.
- Bộ cách ly chỉ vẽ khi khai `iso`. Không có điều nào trong bản chép TCVN 7568-14 của repo quy định số lượng, vị trí: lấy theo hãng tủ.
- Kết quả trả số địa chỉ từng loop (mỗi thiết bị địa chỉ, mỗi module một địa chỉ; bộ cách ly không tính) để đối chiếu sức chứa loop của hãng tủ. Plugin không kiểm sức chứa.

## Hút khói, bù khí, tăng áp (`he:"gio"`)
Mã: `07_CAD/09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDoGio.cs` (đọc khai báo, lấy số), `SoDoGioVe.cs` (vẽ). Trị số, điều khoản: `03_DU_LIEU/bo_tri_chuong_exit.json` (khoá `gio_*`) và dữ liệu phép tính 14. Ca thử: `07_CAD/04_KIEM_THU/ca_so_do_gio.ps1`.
Đã chạy `hut_khoi`, `tang_ap` trên bản vẽ đang mở: `{"op":"so_do","he":"gio","p":[x,y]}`. Có `quat` thì chỉ vẽ những hệ được khai. Chưa tính thì khai từng hệ:
`{"op":"so_do","he":"gio","p":[x,y],"tang":["TẦNG 1","TẦNG 2","TẦNG MÁI"],"quat":[{"loai":"hut","ten":"SEF-01","tang":["TẦNG 1"],"q":20000,"pa":400,"ong":"800x400","nhanh":"800x200","mieng":"500x500","so_mieng":2},{"loai":"lam","mieng":"1000x1200"}]}`

| Chi tiết | Nguồn |
|---|---|
| Vạch sàn cách đều 42 mm trên giấy, tên tầng 3,5 mm trên vạch ở đầu trái, chữ nhãn 1,8 mm; cao độ chỉ ghi khi khai `cot` | đề xuất, đo trên hồ sơ mẫu |
| Ống một nét, mỗi hệ một cột, quạt nhìn ngang trong khung, bảng tên quạt + m³/h + Pa; nhiều quạt giống nhau vẽ một, ghi `x4` | hồ sơ mẫu |
| Nhánh tầng của hệ hút có trục đứng: một van MFD sát trục; van EI 30 (hành lang), 45 (phòng), 60 (gara) | QCVN 06:2022/BXD, D.9 c |
| Ống đứng hút khói EI 45 (cả hành lang), nhánh ngang EI 30, gara kín EI 60; lấy từ phép tính 13 thì theo ô Giới hạn chịu lửa của ống | QCVN 06:2022/BXD, D.9 b |
| Nhánh bù khí, nhánh khoang đệm có van MFD; EI khoang đệm theo `diem` | QCVN 06:2022/BXD, D.13 b, d |
| Hệ chỉ một khoang đệm không có van; buồng thang mỗi tầng một miệng, không van | QCVN 06:2022/BXD, D.13 e; hồ sơ mẫu |
| Giếng thang máy một miệng ở đỉnh, van xả áp ở chân giếng; quạt đặt dưới cùng thì đổi đầu | miệng: hồ sơ mẫu; chỗ van: đề xuất |
| Van xả áp trên vách mỗi khoang đệm, cỡ theo phép tính 14 (`xa_ap`); trong lòng buồng ghi 20Pa~50Pa | QCVN 06:2022/BXD, D.11; hồ sơ mẫu |
| Quạt đặt tại tầng nổi thổi qua louver ở tường ngoài; quạt tầng hầm: ống qua tường ngoài lên trên cốt đất, đầu ống có lưới chắn | hồ sơ mẫu |
| Tường ngoài hai nét suốt chiều cao nhà, cốt đất có gạch chéo; hàng thấp nhất từ tầng 2 trở lên thì không vẽ cốt đất | đề xuất |
| Lam bù khí ở phần thấp của tường; tầng được hút mà không có bù khí thì cảnh báo; bù khí mà không có hệ hút cũng cảnh báo | QCVN 06:2022/BXD, D.14.5, D.1.6 |
| Quạt hút chịu nhiệt 300 °C / 2 giờ | đề xuất theo hồ sơ mẫu; nhiệt độ tính toán: D.9 a |
| Mỗi quạt một cáp chống cháy riêng về tủ, lồng nhau không cắt; cáp cắt ống đứng thì nhảy cung | quy ước theo hồ sơ mẫu |
| Tủ quạt ở hàng thấp nhất: điện lưới, máy phát, tín hiệu báo cháy, nút tay ở phòng trực | quy ước theo hồ sơ mẫu |

- Lấy số ở phép tính 13, 14: cỡ trục, nhánh, miệng, lam, van xả áp, lưu lượng quạt tăng áp đã in trên mặt bằng thì ghi đúng chữ đó; khác số tính lại thì báo ở `canh_bao`. Tầng của hệ hút lấy theo tên phòng, rồi tên mặt bằng, rồi tên hệ.
- Mặt bằng dùng cho nhiều tầng mà quạt hút ở tường ngoài: chỉ vẽ tầng đầu, báo các tầng còn lại. Hệ vừa có vùng bù bằng lam vừa có vùng bù bằng quạt: chỉ vẽ quạt, có báo.
- Mỗi nhánh vẽ tối đa 4 miệng, nhiều hơn thì ghi số miệng. `mfd`, `mieng`, `xa_ap` trong kết quả đếm theo tầng thật, không theo hàng đã gộp.
- Dây của van MFD chưa vẽ: chưa chốt đấu về tủ điều khiển quạt hay tủ báo cháy. Kết quả luôn nhắc số van.
- Quạt đặt tại một tầng (`dat`) và hệ chỉ phục vụ tầng đó thì không có trục đứng, không có van MFD, trừ khi khai `mfd` hoặc mặt bằng có van.
- Quạt gắn mái, nắp thoát khói chỉ vẽ khi khai `mai`, `nap`.
- Thư viện chưa có ký hiệu nhìn ngang của miệng hút, miệng cấp, quạt gắn mái, đầu ống ngoài trời có lưới, mũi tên gió: mã vẽ bằng nét.
- Chưa kiểm vận tốc trong ống (phép tính 13, 14 kiểm).
