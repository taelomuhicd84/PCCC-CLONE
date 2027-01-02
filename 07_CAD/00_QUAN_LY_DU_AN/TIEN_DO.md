# Tiến độ CAD (riêng cho thư mục 07_CAD/)

Phiên mới làm việc CAD: đọc phần đầu file này (tới hết mục mới nhất, mục cũ thì grep), rồi `07_CAD/README.md` (cây thư mục, sửa gì vào đâu). Kế hoạch tổng G0–G9: `07_CAD/00_QUAN_LY_DU_AN/KE_HOACH.md`. Nhật ký: `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`. Luật riêng: `07_CAD/CLAUDE.md`.
Hạn mức, ngữ cảnh: QUY TẮC SỐ 1 ở `CLAUDE.md` gốc.
**BÁO CHÁY (nhận vùng, rải, dây, sơ đồ, sửa mã nhận vùng): người dùng nói "chạy tiếp" / "chạy tiếp báo cháy" / "tiếp tục báo cháy" / "tiếp tục sửa vùng" / "train vùng" ⇒ đọc skill `07_CAD/.claude/skills/tkpccc-bao-chay/SKILL.md`, rồi làm theo mục "CHẠY TIẾP" ngay dưới. Đây là chỗ trỏ DUY NHẤT.**
Các runbook cũ chỉ còn để tra: `07_CAD/00_QUAN_LY_DU_AN/PHIEN_LOIVUNG.md` (mốc 05/12), `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md` (02/12, tạm dừng 05/12 theo lời người dùng "không cần xem và sửa những chỗ cũ"), `07_CAD/00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md` (12/12).
Dự án con TÍNH TOÁN PCCC (người dùng giao 01/12): tiến độ + nhật ký RIÊNG ở `07_CAD/19_TINH_TOAN_PCCC/00_QUAN_LY_DU_AN/TIEN_DO.md`, `LICH_SU.md` (luật riêng `07_CAD/19_TINH_TOAN_PCCC/CLAUDE.md`); mã viết trong worktree nhánh `tinh-toan-pccc`, không đụng việc báo cháy dưới đây.

## CHẠY TIẾP: học bản vẽ mẫu (người dùng giao 01/01/2027)
**Người dùng nói "chạy tiếp cad PCCC" (dặn 02/01/2027), "chạy tiếp học bản vẽ" hoặc "học bản vẽ mẫu" ⇒ đọc mục này rồi làm ngay VIỆC KẾ, không hỏi lại.** Cần thêm thì đọc skill `07_CAD/.claude/skills/tkpccc-hoc-ban-ve/SKILL.md`, kế hoạch đã duyệt `12_KET_QUA/HOC_BAN_VE_MAU/KE_HOACH_DA_DUYET.md` (trên Google Drive). Việc báo cháy ở mục kế là việc khác.
Người dùng giao: học cách vẽ từ một thư mục OneDrive (hồ sơ thẩm duyệt thật), lấy block đẹp, block động, ống gió, đầu báo địa chỉ, module vào plugin; AI là đầu não, chỉ ra lệnh cho plugin vẽ, AI chỉ tự vẽ nét ở chi tiết đặc biệt.
- **MỐC BÁO CHÁY ĐỊA CHỈ: XONG 02/01/2027 (máy công ty), đã vào `main`.** Plugin có thêm thao tác `chen`, `day_bc`, `tach_vung`, `vong_bv`, `thoat_nan`, `thuyet_minh`, `so_do` `he:"bc_dc"`, `chuong_nut_den`, `den_exit` và lệnh `PCCC_NAPBLOCK`; thư viện thêm 39 hình chốt, 10 mã. Bộ thử cuối: `chay_thu.ps1` 1.699 đạt, 1 ca đỏ vì trị mong đợi cũ (ký hiệu chuông đã vẽ lại), sửa ca đó rồi chạy lại nhóm đạt hết; `thu_mcp.ps1` 20, `thu_cad_tinh.ps1` 417, `npm test` 68 đạt, 0 lỗi; pytest 96 đạt, 5 ca đọc Excel không chạy được vì máy công ty thiếu openpyxl; `kiem_lien_ket.py` 0 lỗi. Thử trọn một tầng văn phòng thật: 12 đầu báo, 3 nút, 3 còi đèn, 5 đèn báo phòng, 2 đèn FIRE, 6 module, dây nối hết.
- **MỐC CHỮA CHÁY NƯỚC: XONG 02/01/2027 tối (máy công ty), đã vào `main`, đã cài ở máy công ty.** Plugin có thêm: `tuyen` kiểu `spr` (cả mạng ống từ khung + điểm nguồn), `hong_nuoc`, `duong_voi`, `cum_van`, `vong_bv` có `cuon`, `so_do` he `spr` trọn bộ, `bang` loại `dau_phun`, `so_do_chua_chay` khoanh mây khu tính + cao độ BOP/COP; 11 ký hiệu vẽ lại, 10 mã mới. Bộ thử cuối: `chay_thu.ps1` 1.840 đạt, 1 ca lỗi vì bảng ký hiệu nay có thêm dòng tên (đã sửa số mong đợi 2 thành 3, kiểm lại trên kết quả đã ghi, không chạy lại cả bộ); `thu_mcp.ps1` 20, `thu_cad_tinh.ps1` 417, `thu_tinh_toan.ps1` 10.188, `npm test` 68 đều đạt; pytest 96 đạt, 5 ca cần openpyxl không chạy được ở máy công ty.
  Bài học `mau/hoc-chua-chay-nuoc.md`; bản thiết kế, kết quả soát, ảnh ở `12_KET_QUA/HOC_BAN_VE_MAU/chua_chay_nuoc/`. Vẽ lại hai tờ thật để so: chép nền sạch (`cc_ong\n093.dwg` thành `cc_gop\nx11.dwg`, `thu_tron\v2\nen_b2.dwg` thành `cc_gop\vp8.dwg`) rồi chạy `C:\TKPCCC_THU\cc_gop\chay.sh`.
  Hỏi người dùng khi báo kết quả (không chặn): đầu phun chủ đạo tính theo Ω·i ra dưới áp tối thiểu 0,05 MPa thì máy tự nâng q1 rồi báo (nhập `TL_Q1` để giữ số khác) · `cum_van` kiểu `fs`: van báo động nằm ở trạm bơm, mỗi nhánh tầng một van OS&Y và một công tắc dòng chảy · tủ đặt bằng `dat` mà đè ống hay chưa áp tường, cột thì máy tự dời, xoay rồi báo · trục bơm chưa nhập thì lấy ±0.000, có quét tầng hầm thì lấy sàn hầm.
  Chờ người dùng duyệt (không chặn): hình `NUOC_BON_MOI`; cỡ ống chính khép vòng theo số đầu phun (DN80 tới 100 đầu, DN100 tới 200, trên nữa DN125) và các trị số ghi "đề xuất" trong `03_DU_LIEU/ong_nhanh_dn.json`, `bo_tri_chuong_exit.json`; 13 luật ở `mau/hoc-chua-chay-nuoc.md` mục 7.
  Nợ (chỉ sửa khi gặp): máy nhắc một đoạn ống gánh quá 5 họng (H.2.17) mà chưa tự đặt van chia vòng · `nhom` do spec khai, khu ghi KHO mà khai nhóm thấp thì máy không nhắc · nét dầm không tô bị nhận là tường (mới tránh cho tủ cạnh cột) · chữ ĐẦU PHUN CHỦ ĐẠO đè tường, nút A đè BOP, DN25 đè tên khu, chữ DN50 đè tường thang ở chỗ chật · nét hồng `PCCC_VUNG` còn in · cụm van chưa có hình chi tiết cạnh mặt bằng, chỗ đặt do `nguon` trong spec · `so_do` `spr` khai bơm bằng tay thì không báo cỡ ống máy chọn · người dùng chép hơn nửa mạng ống trong cùng `hop` rồi gọi lại thì bản chép bị thay · `hong_nuoc`, `cum_van` chưa thử trên bản vẽ mét, UCS xoay · ca "bản vẽ khác bản đã tính" không thử được trong accoreconsole.
  `07_CAD/README.md` KHÔNG sửa (thuộc bản vá lăn chuột `lc3112`): các dòng cần thêm để ở `chua_chay_nuoc/readme_07cad_cho_ap.diff`, áp sau bản vá đó.
- **VIỆC KẾ: đợt HÚT KHÓI, TĂNG ÁP, BÙ KHÍ** (người dùng dặn 02/01/2027: dùng nhiều agent nhất có thể cho nhanh, nhưng không được làm máy treo, lag, tràn RAM, CPU, GPU ⇒ mỗi lúc một AutoCAD, việc nặng qua `C:\TKPCCC_THU\canh\Cong.exe`, bật `Canh.exe`). Không viết mã trên ổ D.
  1. Bài học XONG: `mau/hoc-hut-khoi-tang-ap.md` (mục 9: 11 luật đề xuất; mục 6: trị số và dòng nguyên văn). Nhật ký đọc từng tờ, ảnh, công cụ: `12_KET_QUA/HOC_BAN_VE_MAU/hoc3/` (`gio/doc_*.md`, `to.py` xem chữ, khối, lớp của một tờ, `LUAT_AGENT.md`), chạy ở `C:\TKPCCC_THU\hoc3`.
  2. Ba gói việc, đề bài từng gói ở `hoc3/gio/goi_viec.json` (`bom/`, `to/` cũng có tệp này), cài thẳng, không qua bản thiết kế riêng; mỗi gói một cây trong `C:\TKPCCC_THU\Temp\b5\`, ba nhánh đã đẩy GitHub, chưa vào `main`: (1) mặt bằng hút khói, cây `e`, nhánh `gio-mb`: XONG lượt sửa 20:20 (6c03fe59), lõi 13 đạt 1169, nhóm `hk` 117, `thu_kl` 153, đã xem hình bốn mặt bằng thật, dùng được; phòng trên 3.000 m² tự chia vùng khói theo D.7. Nợ: ranh vùng khói in ra nét liền (xem trong AutoCAD thật), vát tê cố định 100 mm, ống 4200x700 vẫn 6:1 (có cảnh báo), hộp nối bằng nét nên bộ bóc không đếm, chưa bóc thử khối lượng e3, d4, chưa thử bỏ từng luật xem ca có đỏ; (2) bù khí, tăng áp `tang_ap {cua_so, dat, truc}`, cây `g`, nhánh `gio-ta`: XONG lượt sửa 20:40 (a8597893), nhóm `ta` 32, lõi 14 đạt; trục nằm trong khoang đệm hoặc phòng kề, ngoài nhà là bước cuối; nợ: khoang đệm hầm chưa vẽ được vì trục vuông vướng cột (cho trục dẹt tới 2,5:1), MFD nhánh bù khí 2200x300 quá dẹt (tới 3:1, cao theo miệng), nhãn còn đè tường, ca "gọi tang_ap một lần là đủ" chưa đỏ khi bỏ luật, khoảng 5 m tới cửa xả trên mái chưa thử; (3) sơ đồ nguyên lý `so_do he:"gio"`, cây `h`, nhánh `gio-sodo`: bản đầu XONG 19:45 (4489575c), ba nhóm ca 105 đạt, đã xem hình, dùng được (ảnh, spec ở `12_KET_QUA/HOC_BAN_VE_MAU/hut_khoi/`); nợ: chưa vẽ van xả áp, quạt hầm xả ngay trong khung nhà, miệng, lam, quạt mái còn vẽ bằng nét. Bản gộp cả ba: cây `tong`, nhánh `gio-gop` (đã đẩy, gồm `gio-ta` bản sửa), thêm ống kho, xưởng cao tới 1.500 thay vì dẹt 6:1; nhóm `hk` + `ta` 149, ba nhóm sơ đồ 105, lõi 13 đạt 1173; đã vẽ thử xưởng và khách sạn bằng bản gộp. Nợ chung của 13 và 14: louver, lam, OBD vẽ bằng nét nên bóc khối lượng không đếm (xưởng thiếu 4 louver), cần thành khối có mã. Từ 22:20 ngày 02/01 chạy song song (luật chung cho agent cài: `hoc3/LUAT_CAI.md`, mọi cây tạo từ `gio-gop` a7e14742):
     - Trả nợ hút khói, ba agent: cây `e` nhánh `gio-khoi` (louver, lam, OBD thành khối bóc được, vát tê, miệng sát quạt), cây `g` nhánh `gio-ta` (trục dẹt, MFD 3:1, nhãn, mái thật), cây `h` nhánh `gio-sodo` (van xả áp, quạt hầm xả ra ngoài nhà, so tờ thật).
     - Soát mã ba gói hút khói xong 23:03: 42 lỗi, agent bác bỏ không gạt được lỗi nào (19 nặng, 20 nên sửa, 3 ghi chú). Danh sách: `12_KET_QUA/HOC_BAN_VE_MAU/hut_khoi/soat/soat_{HK,TA,SD}.json` (bản chạy ở `C:/TKPCCC_THU/hk_soat/`). Đã giao sửa: HK cho cây `e`, TA cho cây `g`, SD cho cây `h`. Chưa gộp, chưa cài trước khi các lỗi nặng đã sửa. Đã chốt: ống đứng hút khói hành lang EI 45 (D.9 b); khoang đệm chung thang máy và thang N2 lấy lưu lượng lớn hơn của hai loại (D.11); cửa xả trên tường cách ô cửa từ 5 m (D.9 d); `tang_ap` không bao giờ xoá vùng có sẵn.
     - Sáu gói mới, workflow `wf_3ad31f0c-813`, mỗi gói cài, soát, sửa: cây `f` nhánh `gio-mai` (quạt gắn mái), `i` `bom-tram` (sơ đồ rồi mặt bằng trạm bơm), `j` `khi-bot`, `k` `to-in`, `l` `binh-thoat`, `m` `chi-tiet`.
     - Xong thì: gộp bốn nhánh gió vào `gio-gop` trước, cả bộ một lần (`khep2.sh tong` + `thu_tinh_toan.ps1`), quét tên khách, đẩy `main`, cài, gửi ảnh; rồi tới trạm bơm, khí bọt, tờ in, bình, chi tiết cùng cách đó. Phiên khác tiếp việc thì xem `git log` từng cây để biết tới đâu.
  3. Cài từng gói ở cây riêng tách từ `main` (`C:\TKPCCC_THU\Temp\b5\e`, `f`, `h`), mã có sẵn: `19_TINH_TOAN_PCCC/13_HUT_KHOI_BU_KHI/cad`, `14_TANG_AP_BU_KHI/cad`, thao tác `hut_khoi`, block ống gió `15_THU_VIEN_BLOCK/02_ONG_GIO`. Rồi như đợt nước: gộp, thử trọn hai tờ thật, người khác chê ảnh, soát + dựng lại để bác bỏ, `bash C:/TKPCCC_THU/Temp/b5/khep2.sh <cây>` một lần (22 phút), đẩy `main`, kéo về ổ D, dựng plugin trong tab Terminal (`cmd /c .\build.bat`, `ACAD_DIR` đã đặt, không có AutoCAD nào mở).
  4. Sau đó: trạm bơm, khí, bọt (bài học XONG `mau/hoc-tram-bom-khi-bot.md`, chưa thiết kế); bìa, khung tên, tờ in, chi tiết lắp đặt (bài học XONG `mau/hoc-to-in-chi-tiet.md`, chưa thiết kế): cùng workflow, `chu_de` = `bom` | `to`, `thiet_ke` = 2.
  Chờ người dùng chốt ở ba bài mới (không chặn): mục "trái bài, trái lời dạy" của từng bài, gồm dây MFD về tủ quạt hay tủ báo cháy; phòng bơm đứng riêng có cần đầu báo khói, nhiệt không; dầu điezen dự trữ 1 giờ hay 3 giờ; họng tiếp nước cao 0,6–1,25 m hay 1,20–1,50 m.
- **Chờ người dùng chốt (không chặn việc kế):** tên module (mẫu: MM = giám sát, RM = rơ le; người dùng gọi RM là giám sát ngoại vi) · nút ấn thường có ZM riêng hay chung dây với đầu báo · `so_do` có cấp 24 V cho ZM, I/O không · chuông, còi địa chỉ không có R2ML: `so_do` rẽ 24 V thẳng về tủ, `day_bc` lại đòi R2ML, chọn một · luật đề xuất ở `mau/hoc-5-loai-cong-trinh.md` mục 4 · góc nhìn EXIT tối thiểu 4° (`exit_goc_nhin`).
- **Nợ của mốc báo cháy (chỉ sửa khi gặp ở bản vẽ thật; chi tiết `12_KET_QUA/HOC_BAN_VE_MAU/thu_dang_do/soat_cuoi_0201.json`):**
  - Lõi nhận vùng (`LocNetMp.cs`, `LopBoKhoi` trong `KhoiCung.cs`) còn so cả tên tệp xref trong tên layer: tệp có chữ "cốt", "tường" thì vùng không khoét bậc thang. `chuong_nut_den`, `den_exit` đã bỏ tiền tố; còi, đèn báo phòng chưa có luật tránh bậc thang như nút ấn. Thang 2 bậc chưa chắc được nhận.
  - Nhận vùng bỏ qua vách kính; cửa kính lùa không có cung quét không được nhận là cửa; chưa có thao tác gộp vùng (xoá rồi vẽ lại bằng `net`). Cửa sổ hai nét trên layer không tên kính trông y như tường không tô hatch: phải soát ảnh.
  - Bản vẽ xoay khung nhìn: chữ trong ký hiệu, kích thước, sơ đồ đọc ngược. `chuong_nut_den`, `den_exit` không né chữ trong khối và trong kích thước. `vong_bv` không đếm thiết bị trong khối lồng. `so_do` vẽ dây nguồn màu vàng, mặt bằng màu xanh.
  - EXIT: hành lang 70 m ra 3 biển, hơn tối thiểu 1; hành lang vẽ thành một vùng rất lớn thì nhiều cảnh báo hết chỗ tường; góc giữa hai vùng hành lang chưa tính cho đèn sự cố; cửa nằm giữa hai phòng đều có từ hai lối ra thì có EXIT cả hai mặt.
  - `day_bc`: thiết bị thẳng hàng với tủ thì đoạn về trùng đoạn đi; nhà xoay so với trục thì dây thành bậc; gọi lại cho một phần module thì nhánh nguồn của module khác có thể mất điểm rẽ T, nên chọn cả zone. `DP_BAO_DONG` thiếu trạng thái đèn FIRE, plugin không tự cho đèn FIRE một CM riêng.
  - `PCCC_NAPBLOCK`: layer không in sẽ in, tỉ lệ nét không đổi, không xử lý FIELD, độ trong suốt, cỡ chữ tuyệt đối trong thuộc tính nhiều dòng. `MauKl.cs` (`PCCC_CUA_TOI`) mất thứ tự vẽ; `MauKl.cs`, `BlockHk.cs`, `HangDoi.cs` còn dùng `File.Replace`. `cu_ly` trong `khoang_cach_rai.json` chưa có mã `_DC`.
  - `DocMText` trong `19_SUT_AP_DONG_CAT/cad/LenhDien.cs` đọc sai tên lộ gõ font TCVN3 khi máy thiếu `.VnArialH`. `build.bat` ghi hỏng đường dẫn có dấu vào `nguon_vat_tu.txt`, chạy `cai_dat.bat` ngay sau đó thì đúng.
  - `07_CAD/README.md` chưa có hàng cho `ChuongNutDen.cs`, `BoTriExit.cs`, `BoTriTuong.cs`, `NapBlock.cs`, `ChenBlock.cs`, `SoDoDiaChi.cs`: tệp đó thuộc bản vá lăn chuột `lc3112`, áp bản vá xong thì thêm.
- **Bàn thử dùng lại (ổ C, gói trong `dulieuthu/goi_0201/`; máy khác mở bằng `python dulieuthu/goi_0201/goi.py mo`):** `Temp\b5\doi_chieu_cay.sh <cây>` chạy lại mọi bản vẽ soát của nút, còi, đèn và EXIT (11 phút), `so_cay.py nut` / `exit` so với mốc; `thu_tron\chay.sh` thử trọn một tầng (`thu_tron\v3`). Ba nhánh `hoc-ban-ve-b5`, `-nut`, `-exit` đã gộp hết vào `main`.
- **Bẫy `.git` chung trên Google Drive (02/01):** một máy khác bật lên từng đẩy bản cũ đè `.git` và `TIEN_DO.md`. Trước khi dùng git ở ổ D: chờ Drive yên, so `git rev-parse HEAD` với `git ls-remote origin main`. HEAD bị lùi mà tệp vẫn mới: `git fetch`, `git add` các tệp đã trùng `origin/main`, rồi `git merge --ff-only origin/main`; không reset. Ref có đuôi `(1)` làm `git fetch` hỏng: so mã trùng rồi cất ra ngoài `.git`.
- Bẫy khác: `build.bat` cần `ACAD_DIR`, thiếu thì xoá mất DLL cũ. Cách giữ khoá AutoCAD: skill `tkpccc-cad-console`. Gọi từ Git Bash thì dùng `-File` và viết đường dẫn bằng `/`. Máy công ty không có PIL, openpyxl: 5 ca pytest đọc Excel không chạy được ở đó. Ở máy ADMIN đừng chạy `chep.py vao` trước khi dọn `C:\TKPCCC_THU\tkpccc_*` (khoảng 60 nghìn tệp kết quả thừa).
- **Đã chốt:** lưu đủ bộ DWG trong `07_CAD/03_DU_LIEU_VE/mau/file_cad_mau/` · **CHỈ DÙNG 5 NHÓM `02.` Karaoke, `04.` Phòng khám, `07.` Nhà xưởng (thư mục con từ số 50), `08.` Cơ sở lưu trú, `10.` Trường học (người dùng nhắn đêm 01/01, dặn ghi nhớ); nhóm khác bỏ hẳn, kể cả PDF cây xăng, LPG, trạm biến áp, hạ tầng của kế hoạch cũ** · **báo cháy địa chỉ trước** · không dừng chờ duyệt giữa chừng: gửi bảng hình rồi làm tiếp · toàn quyền, không hỏi quyền (vẫn hỏi trước khi xoá hẳn dữ liệu hoặc đổi cài đặt bảo mật).
- **Bước 1 XONG 01/01:** tải đủ, thiếu 0. Phạm vi 5 nhóm: 1.116 DWG, 3,38 GB, 1.060 tệp khác nhau, thêm 9 PDF trường học và 1 gói rar (bên trong là kiến trúc, kết cấu: không bóc). Git không thấy tệp nào. 5 tệp `07/077/{004,008,009,011,019}.dwg` không phải DWG (4 tệp bị mã hoá, 1 tệp Office đổi đuôi): bỏ. 596 tệp nhóm khác (3,22 GB, tải trước lúc thu hẹp phạm vi) đã xoá 01/01, người dùng đồng ý.
- **Bước 2, 3, 4 XONG 01–02/01:** đọc thẳng DWG bằng .NET trong một accoreconsole (`scripts/BocMau.cs`, `boc.ps1`), 1.052/1.060 bản vẽ, 8 tệp hỏng ở `hong.txt`, tổng 64 công trình. Thư viện thêm 39 hình chốt và 10 mã mới; kho `PCCC_SUU_TAM.dwg` 94 hình (không lên GitHub). Hai bài `mau/hoc-*.md` tính đủ 64 công trình. Kết quả bóc: gói `hocmau_boc.zip` trong `dulieuthu/goi_0201/`.
- **Bẫy:** link chia sẻ KHÔNG ghi vào tệp được commit (để ở `file_cad_mau/nguon.txt`, danh sách PDF ở `pdf_can.txt` cùng chỗ) · không ghi tên công trình của khách vào tệp commit · mỗi lúc một accoreconsole, mọi kịch bản phải lấy khoá `Global\TKPCCC_ACAD` · AutoCAD ở `F:\Autodesk\AutoCAD 2021` nên phải đặt `ACAD_DIR` · chỉ mở BẢN CHÉP trên ổ C · đầu `TU_VUNG.md` chỉ còn 7 ký tự trống · không sửa 22 tệp của bản vá lăn chuột (danh sách: dòng `+++` của `12_KET_QUA/PHEP_THU_CAD/lc3112/ban2.diff`, có `BangBlock.cs` và `07_CAD/README.md`, nên dòng README của skill mới để lại sau) · máy này đang nạp plugin cũ 03/12 · `C:\TKPCCC_THU\canh`, `lc3112` không có trên máy này, bản chép ở `12_KET_QUA/PHEP_THU_CAD/`.

## CHẠY TIẾP: báo cháy (cập nhật 31/12/2026, máy ADMIN)
**Người dùng nói "chạy tiếp" hoặc "chạy tiếp báo cháy" ⇒ đọc hết mục này rồi làm ngay VIỆC KẾ dưới đây, không hỏi lại. Xong VIỆC KẾ thì KHÔNG còn việc tự làm: nói ngắn cho người dùng biết đang chờ họ chọn (ba câu bên dưới, hoặc một lỗi trong danh sách CHƯA sửa); họ chọn câu nào thì làm ngay câu đó. Các nợ khác chỉ sửa khi gặp ở bản vẽ thật.** Lời người dùng 29/12: "hãy ghi lại những thứ cần thiết cho việc làm tiếp theo. tôi mang sang acc khác mở phiên mới và vẫn hiểu là đang làm tới gì. TÔi chỉ cần nói chạy tiếp là chạy thôi".

**VIỆC KẾ (31/12 tối, máy ADMIN): đưa bản chặn lăn chuột ở mọi ô chọn, thanh kéo còn lại vào cây chính. Người dùng đã duyệt ("Sửa nốt"). Mã XONG trên bản chép, CHƯA vào cây D:, CHƯA chạy cả bộ, CHƯA cài. Làm ngay, không hỏi lại**
- Có sẵn trong `C:\TKPCCC_THU\lc3112\`: `cay` (bản sửa), `cay0` (gốc, đúng commit `0b88e6a`), `ban2.diff` (22 tệp, có tệp mới `04_KIEM_THU/ThuLanChuot.cs`; áp bằng `patch --binary -p1`; bản chép ở `12_KET_QUA/PHEP_THU_CAD/lc3112/`).
- Cách sửa: lớp `OKhongLan` dời sang `05_NEN_TANG/ui/GiaoDien.cs`, thêm `ThanhKhongLan` (thanh kéo); mọi `new ComboBox()` thành `new OKhongLan()`; `LuoiThamSo.ChanLan` chặn thêm lăn ngang cho ô chọn trong lưới (gắn lại khi hộp dựng lại cửa sổ), bảng layer ở trang Cài đặt nay cũng gọi.
- Đã kiểm: ba khung thử không cần AutoCAD đạt hết (`thu_trang_cai_dat` 53, `thu_trang` 745, `thu_kl_trang` 165), mã cũ LOI 6, 35, 1; biên dịch 0 lỗi, 0 cảnh báo. Hai `cad-review`: 1 điểm chặn (trang Thông gió tự nhiên còn đổi khi lăn ngang), 3 điểm nên sửa về phép thử, đã sửa cả bốn. AutoCAD thật trên bản đang cài: `gui_lan.ps1 cu` ra 10 điều khiển còn đổi.
1. `cmp` từng tệp có trong `ban2.diff` giữa cây D: và `cay0`; trùng thì chép từ `cay` sang (chép nhị phân, giữ CRLF, BOM). Tệp nào đã khác thì ghép tay.
2. Cả bộ một lần trên `cay`, chạy nền: bật `C:\TKPCCC_THU\canh\Canh.exe 3`, rồi `bash bo.sh nho`, `bash bo.sh lon` trong `lc3112` (hai lượt nối nhau, mỗi lúc một accoreconsole); `npm test` và pytest chạy cùng lúc được. Mốc máy ADMIN: `chay_thu` 1331 đạt, 2 LOI (khung 7, khung 6 SPRINKLER), `thu_mcp` 17, `cad_tinh` 417.
3. Đo nốt một điểm chưa rõ: qua 120 vòng mở đóng, số USER handle tăng 67, 95, 126. Đo cùng chương trình `soat_ds\SoatDs.cs` trên `cay0`: cũng tăng thì có từ trước, chỉ ghi sổ; không tăng thì do `ChanNgang`, phải sửa.
4. Commit đúng các tệp đó, đẩy. Không có AutoCAD nào mở: tab Terminal `cmd /c .\build.bat`, rồi `gui_lan.ps1 moi` (lệnh ở đầu tệp, mã thoát phải 0) và `thu_gui.ps1` (32 đạt; LOI "AutoCAD chưa mở" ở `cad_anh` là lỗi MCP đã ghi dưới đây, chạy lại). `gui_lan.ps1` không mở cửa sổ Tính toán: nói rõ khi báo.
5. Sổ: bỏ dòng "Lăn chuột vẫn đổi các ô chọn khác" dưới đây, sửa chỗ ghi lớp nằm ở `BangBoTri.cs`, bỏ mục VIỆC KẾ này; `LICH_SU.md`; một dòng ở skill `tkpccc-cad-console`: ô chọn mới dùng `OKhongLan`, thanh kéo dùng `ThanhKhongLan`, lưới có ô chọn gọi `LuoiThamSo.ChanLan`. Dọn `lc3112` (đều do phiên 31/12 tạo), giữ kịch bản và log. Báo người dùng.

**Đang ở đâu**
- **29/12 (máy HQP-MRTIEN): VIỆC A XONG, mốc gop30, mã `79fdbc7`, đã đẩy GitHub. Đã cài máy này, đã quét thử `cc1_t4`, `th1_t1`, `th1_t2`, `th1_t3` trong AutoCAD thật: vùng trùng kết quả đo (bước rải chưa thử có giao diện).** Vế thang rộng 2,5–4 m nay là thang khi có mũi tên thật hoặc nét cắt gãy khúc; không dấu thì giữ vùng, ghi dấu soát. Hồ sơ mốc: `C:\TKPCCC_THU\moc_T3\gop30\` (`GIAO_3.md`, `soat/BAO_CAO.md`).
  Trường học: `th1_t2` thừa 10 còn 7, `th1_t3` thừa 7 còn 6, sót 0. `th1_t1`: thang giữa sảnh vẫn nằm trong vùng (vùng không khoét được lỗ giữa, luật 27/12), nay có dấu "vùng phủ bậc thang".
- **30/12 (máy HQP-MRTIEN): VIỆC B, VIỆC C XONG, mốc gop31, mã `3470b6e`, đã đẩy GitHub, đã cài máy này.** Đã quét thử `cc1_t3`, `cc1_t4`, `vp1_lung`, `th1_t3` trong AutoCAD thật bằng bản cài: vùng trùng kết quả đo (chưa thử bước rải có giao diện). Việc đã làm và bài học ở `LICH_SU.md` mục 2026-12-30; hồ sơ mốc `C:\TKPCCC_THU\moc_T3\gop31\`.
- **30/12 (máy HQP-MRTIEN): mốc gop32 XONG, mã `f7e6819`, đã đẩy GitHub, đã cài máy này, đã quét thử `cc1_t3`, `cc1_t4` trong AutoCAD thật bằng bản cài: vùng trùng kết quả đo (chưa thử bước rải có giao diện).** Chung cư tầng 3: phòng ngủ cạnh WC đủ lối vào, 15,56 thành 18,35 m²; hành lang tới sát cửa phòng, tầng 3 8,8 thành 10,2 m², tầng 4–6 7,2 thành 8,6 m². Bẫy 137. Hồ sơ mốc nằm chung `C:\TKPCCC_THU\moc_T3\gop31\` (`ghep_d32`, `src_31` là mã gop31).
- **31/12 (máy HQP-MRTIEN): ĐÃ SỬA ba lỗi làm bộ thử CAD lúc đạt lúc LOI ("Sửa luôn", mã `d58e559`), lỗi hai nơi cùng lưu cài đặt thì mất các cài đặt khác ("Sửa nốt", mã `ace157f`) và ba lỗi cài đặt có từ trước ("Sửa tiếp", mã `6279d31`, `05e58a1`, `8a421c2`); đã đẩy GitHub, ĐÃ CÀI máy này 31/12 16:35. Máy khác: tắt hết AutoCAD rồi chạy `07_CAD\build.bat` (cả ba DLL một lượt; bản cũ chạy cạnh bản mới thì xoá mất các đường dẫn đã lưu). Cài xong người dùng chọn lại một lần: thư mục dự án, thư mục gắn kèm, chỗ chứa skill của bot chat; xem lại 9 ô dây ở tab ĐI DÂY.** Phần plugin: bảng layer vừa lưu là dùng ngay; palette PCCC, bot chat, YouTube đọc và ghi `cai_dat.json` cùng qua `05_NEN_TANG/cad/CaiDat.cs`, mỗi lúc một nơi (mutex đặt tên theo đường dẫn tệp), đọc không được thì không ghi đè; đường dẫn lưu giữ đủ dấu `\`; đổi tên layer dây thì dây đã chọn theo tên mới; trang Cài đặt không ghi đè bảng layer vừa đổi ở nơi khác; mỗi khung bot chat giữ dự án của mình, thư mục mất thì báo chứ không chạy chỗ khác. Nhận vùng, rải không đổi. Cách làm, số đo: `LICH_SU.md` ba mục 2026-12-31. Giao diện thật: `thu_gui.ps1` 32 đạt, 0 LOI.
- **31/12 tối (máy ADMIN): ĐÃ CHẶN lăn chuột làm đổi layer dây ở 9 ô chọn dây, trang Báo cháy, tab ĐI DÂY (mã `43e1eb5`), đã đẩy GitHub, ĐÃ CÀI máy ADMIN; máy ADMIN trước đó còn bản 29/12, nay có đủ gop30, gop31, gop32 và các bản sửa cài đặt 31/12. Máy HQP-MRTIEN CHƯA có bản này: tắt hết AutoCAD rồi chạy `07_CAD\build.bat`.** Danh sách đóng thì lăn dọc hay lăn ngang đều không đổi ô, không lưu; danh sách đang mở thì lăn vẫn cuộn danh sách; con trỏ nằm trên ô thì trang không cuộn, như trước (riêng giữ Shift hoặc Ctrl rồi lăn thì trước cuộn trang, nay không). Lớp `OKhongLan` trong `BangBoTri.cs`. Thử trên AutoCAD thật máy ADMIN, cùng một kịch bản: bản cũ lăn dọc đổi 17 lần, lăn ngang 16 lần, lưu 9 khoá `day_*`; bản vừa cài 0 lần đổi, 0 khoá bị lưu, phím mũi tên vẫn chọn được. `thu_gui.ps1` chạy hai lượt: lượt đầu 31 đạt, 1 LOI (MCP báo nhầm AutoCAD chưa mở sau một gói dài: lỗi có từ trước, ghi ở danh sách CHƯA sửa), lượt hai 32 đạt, 0 LOI. Kịch bản thử trên AutoCAD thật: `C:\TKPCCC_THU\lc3112\gui_day.ps1`, bản chép ở `12_KET_QUA/PHEP_THU_CAD/lc3112/`.
- **Thấy lúc soát cài đặt 31/12, đều có từ trước, CHƯA sửa:**
  - Lăn chuột vẫn đổi các ô chọn khác (soát mã 31/12 tối). Cách sửa: đổi `new ComboBox()` thành `new OKhongLan()`; lớp này đang nằm trong `BangBoTri.cs`, tệp khác dùng thì dời sang `05_NEN_TANG/ui/`. Đổi rồi LƯU ngay, không báo: loại trần ở tab KHOANG DẦM (`BangBoTri.cs`, `loaiTran`; "Không trần" thành "Có trần" thì rải như trần phẳng, bỏ chia khoang dầm), kiểu dim ở trang Cài đặt (`BangChinh.cs`, `CaiDim`). Đổi, chưa lưu, nhưng ăn vào bản vẽ hoặc số tính khi bấm nút: công năng ở tab RẢI ĐẦU BÁO (`congNang`, tự nhảy sang loại đầu báo khác), thanh mức tối ưu k (`TrackBar`, mỗi nấc 3 đơn vị; không phải ComboBox nên phải chặn riêng), số trục cấp từ trạm bơm của thủy lực (`TrangThuyLuc.cs`, `cbSoTruc`; 1 thành 2 thì áp bơm tính ra thấp hơn), DimStyle của trang dim tự động (`BangAdim.cs`). Nhẹ: tên preset, hệ hút khói, hệ đề xuất âm thanh, cột Nhóm và ô "Layer trong bản vẽ" ở bảng layer. Ô "Cách vùng" mới chặn lăn dọc, lăn ngang còn đổi.
  - Gói spec chạy quá 6 giây rồi gọi tiếp ngay (trong khoảng 2 giây) thì MCP báo nhầm "AutoCAD chưa mở hoặc chưa nạp plugin": nhịp `song.json` ghi trên luồng chính nên đứng yên lúc gói chạy (`Cau.cs`, `Nhip`), máy chủ chỉ chờ 0,8 giây rồi kết luận (`Mcp.cs`, `ConSong`). Gặp ở `thu_gui.ps1` máy ADMIN 31/12, lượt đầu sau khi cài (gói đầu 6,7 giây); nguyên nhân suy từ mã và số đo, chưa dựng phép thử riêng. Hướng sửa: `ConSong` chờ thêm một nhịp, khoảng 3 giây, rồi mới kết luận. Tới lúc sửa: gặp câu đó ngay sau một gói dài thì chờ 3 giây rồi gọi lại.
  - Bấm Lưu ở trang Cài đặt mà không ghi được tệp vẫn báo "Đã lưu" (`BangChinh.cs`, `BangLopDay`).
  - Thẻ Layer: trả một mã về tên gốc khi mã đó có hai dòng trong bảng thì báo "không ghi được bảng layer" dù đã ghi và mất một dòng (`LopKl.cs`, `KL_ApLop`, biến `veGoc`). Hướng sửa: còn dòng khác cùng mã thì giữ dòng, đừng bỏ.
  - Trang Báo cháy đang hiện mà bảng layer đổi ở nơi khác thì ô chọn dây còn tên cũ tới khi mở lại trang. Sửa thử được: `DropDown` gọi `NapChonDay`.
  - Bot chat: hai AutoCAD cùng gắn thư mục thì bên lưu trước mất; dự án là gốc ổ (`D:\`) thì nút dự án trống chữ (`DuAnSkill.cs`); chỗ chứa skill trần nằm trên thư mục mạng không nạp được (`PhienAi.cs`, `CoSkill`); nối phiên cũ mà thư mục của phiên đã mất thì không báo (`LichSu.cs`, `Link`); lúc gửi mà ném lỗi (vd `mcp.json` đang bị khoá) thì mất câu vừa gõ (`BotChat.cs`, `GuiNhap`).
  - Hiếm: chương trình lạ khoá tệp đúng lúc đọc thì `DocTatCa` trả trị số mặc định, bảng layer mặc định có thể bị ghi đè lên bảng riêng (sửa thử sẵn: `C:\TKPCCC_THU\luu3112\soat\phan_bien\CaiDat_nho.cs`); AutoCAD bị tắt ngang đúng 0,14 ms đang ghi thì để lại tệp rỗng (sửa thử sẵn: `CaiDat_tam.cs` cùng chỗ; đừng dùng `File.Replace`, tắt ngang mất hẳn tệp 4/100).
  - `19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/thu_cad_tinh.ps1` (dòng 331, 654, 706, 860, 1078) còn đọc tệp ra bằng `ReadAllBytes`, chỉ hỏng khi accoreconsole bị tắt giữa chừng; nhánh `origin/tinh-toan-pccc` còn 3 commit chưa gộp có đụng tệp này nên gộp xong hãy sửa.
- Trước đó: mốc gop29 đã khép: mã `1328383`, sổ `e23f50b`, đã đẩy GitHub, đã cài máy ADMIN, đã thử bước nhận vùng trong AutoCAD thật. Bước RẢI chưa thử trong AutoCAD có giao diện, mới thử bằng accoreconsole.
- 29/12 phiên khác sửa lưới tham số của `19_TINH_TOAN_PCCC` rồi dựng và cài lại plugin (`e5c3024`): mã nhận vùng, rải, bộ thử không đổi, bản cài trùng bản cây chính.
- Số để so, kết quả ở `C:\TKPCCC_THU\moc_T3\gop31\` (`ra_r8`, `duyet_r8`, `khung_r8`, bản dựng `dll28`): 41 mặt bằng 510 đầu báo sót 3, vùng thừa 88, hở 1; 17 mặt bằng duyệt 714 đầu sót 4, thừa 12, hở 0; cổng vùng duyệt 5 đạt, 0 lỗi, chụp giữ 7, đổi 5 (đều như gop31; ở 41 mặt bằng chỉ `cc1_t3` đến `cc1_t6` đổi); 49 khung chỉ `hb_1` khác lượt trước, vì khung này sát trần giờ: lần này cách cũ kịp chạy xong nên máy chọn cách cũ, ra đúng 66 vùng như lượt `q2` của gop29 (khối cứng vẫn 92 vùng). `chay_thu` (31/12): máy ADMIN 1331 đạt, 2 LOI (khung 7, khung 6 SPRINKLER); máy HQP-MRTIEN 1329 đạt, 5 LOI: khung 6 (sát trần giờ, lúc đạt lúc LOI), khung 7, khung 6 SPRINKLER, `HK bang cot ap`, dòng tổng `thu_trang`; `thu_mcp` 17 đạt; `cad_tinh` 417 đạt. Ba đầu báo còn sót ở 41 mặt bằng (`ct1_ham` 2, `cc1_st` 1) đều có dấu soát gần đó.
- 282 hình ngược (`hinh31.sh v28 dll28`): không hình nào đổi so với `v27`; gói mới phải so với `v28`.

**Đọc gì trước, theo thứ tự (đừng đọc cả repo):** mục này ⇒ skill `tkpccc-bao-chay` phần (c) ⇒ `01_TRI_THUC_VE/nhan_dang/luat_hien_hanh.md` (mọi điều người dùng đã chốt) ⇒ `train_vung_khoi_cung.md` bẫy số 108, 109 và mục "Cách sửa đã thử và bỏ". Mục (w) và dòng "VIỆC KẾ" trong phần "24/12: VÙNG MÁY THEO BẢN VẼ ĐÃ DUYỆT" bên dưới là bản đầy đủ.

**VIỆC A (vế thang rộng trường học): XONG 29/12**, luật ở `luat_hien_hanh.md` dòng "Vế thang nét rời rộng 2,5–4 m", bẫy 108, 109, 131, 132. Còn nợ, đều có dấu soát hoặc hiếm: nắn mép 0,6 m khoét lố khoảng 1,8 m² ra sảnh khi góc tường sát bậc cuối; buồng thang kín vế rộng còn vùng ở phần trước thang; thang vế rộng có tường giữa hai vế còn hai nửa chiếu nghỉ; vách mỏng 20 mm khối cứng không thấy; khung lớn `hb_1`, `hb_3` chạy sát trần giờ nên máy bận thì lật sang khối cứng.

**VIỆC gop32 (lối vào phòng ngủ cạnh WC, khúc cuối hành lang chung cư): XONG 30/12.** Luật ở `luat_hien_hanh.md` (dòng "Khúc hẹp trước thang", dòng "Phòng cạnh WC lấy lại từ khối cứng"), bẫy 137, ca OXLOI, OXLOIV, OXCUOI và ba hình ngược OXLOIG, OXLOIX, OXCUOIG. Nhật ký ở `LICH_SU.md` mục 2026-12-30 (gop32). **Không có VIỆC KẾ tự làm.**

**VIỆC B, VIỆC C: XONG 30/12.** Luật ở `luat_hien_hanh.md` (tìm "29/12", "30/12"), bẫy 133–136. Không sửa: tầng lửng nhà xưởng (bẫy 133). Còn nợ, đều có dấu soát hoặc chỉ thấy ở hình thử: máy chưa tự tách phòng ngủ khỏi lô gia sâu 0,7 m (chỉ ghi dấu "rộng như phòng"); hốc có hốc con cạnh hộp gen hụt khoảng 1,5 m²; cửa căn hộ sát góc hốc, bản lề cách 50 mm thì khối cứng bỏ hai mảnh 5,9 m² (máy tự chọn cách cũ nên vẫn đúng); layer tường chỉ có vài MLINE, còn lại vẽ layer khác thì cách cũ có thể mất phòng (chưa gặp); khung 6 trường học, `hb_1`, `hb_3` sát trần giờ. Đã xem ảnh 51 vùng thừa không dấu của 41 mặt bằng: sân gỗ, hồ bơi, mái kỹ thuật không có chữ nào để dựa, không làm; vùng chữ THÔNG TẦNG `cc1_t2` 11,6 m² đúng luật "nhìn trần" 24/12.

**Ba câu đang chờ người dùng (đã hỏi, KHÔNG hỏi lại; người dùng trả lời câu nào thì làm câu đó trước)**
1. Quét một khung lớn trùm nhiều mặt bằng (22): "Sửa thêm một vòng" ⇒ làm theo dòng "VIỆC KẾ của (22)" bên dưới; "Dùng bản này luôn" ⇒ ghép bản hiện có ở `gop14`. Xong mới tới (29).
2. Năm tầng đổi vùng, hình `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/nam_tang_doi_2412.png`: nhận ⇒ chạy cổng vùng `--ghi_chup`, commit `04_KIEM_THU/cong_vung/dap_an.json`.
3. Phòng kỹ thuật nước, hình `hoi_phong_kt_nuoc_2612.png` cùng thư mục: "Bỏ vùng" ⇒ thêm luật theo tên như phòng giặt; "Giữ vùng" ⇒ sửa phòng thứ tư quanh (856599, -151592) đang bị nhận nhầm là sảnh thang.

**Cách làm một mốc (gop32 làm ngay trong `gop31`; mốc mới chép `gop31` sang `gop33`, gốc là `src` và `dll28`, đổi tên trong kịch bản; Git Bash, trong thư mục mốc, `export PYTHONUTF8=1` trước; kịch bản đã chép, sửa sẵn cho gop31 và chạy thử 29/12, trừ `do30.sh`, `bo30.sh`, `gui30.ps1` mới kiểm cú pháp hoặc chưa chạy)**
(`gop31` có đủ công cụ như `gop30`: `mk.py`, `ca/`, `hinh31.sh`, `do31.sh`, `do31_phan.sh`, `mat_hinh.py`, `so_hinh.py`, `anhk.py`, `gui31.ps1`, `../ghep_d31.py`, `../bo31.sh`. Bản mới nhất của các kịch bản: `../ghep_d32.py`, `../bo32.sh`, `chuoi8.sh` (đo trọn rồi chạy cả bộ, khoảng 1 giờ). Bản để so: hình ngược `v28`, hồ sơ `gop31` lượt `r8`; so hai lượt từng vùng, từng dấu: `soat/so_nhanh.py`; hình thử viết tay: `soat/ca/viet_*.py`, chạy `soat/chay_ca.py`. Gói hình `u1`, `u2` ở `gop27/soat3/py`, cần tệp `nk_u1.txt`, `nk_u2.txt` trong thư mục dll. Khung chạy sát trần giờ thì ép `"cach":"cu"` rồi so, xem bẫy 132.)
1. Bật canh máy ở nền trước mọi lần chạy CAD: `C:/TKPCCC_THU/canh/Canh.exe 3` (3 là số giờ).
2. Sửa mã trong `gop31\src` (KHÔNG sửa thẳng cây D:). Dựng: `python mk.py dll1 src`, mỗi lần một tên dll mới; `dll0` là bản nền.
3. Ca thử thêm ở `src/07_CAD/04_KIEM_THU/chay_thu.ps1`; chạy một nhóm: `bash ca/q.sh ../dll1 <tên lượt mới> mp,sm,gp,vk,gl,tc,cs,w1,w6,w7,cp`. Bỏ đúng điểm vừa sửa thì ca phải ĐỎ. Mỗi lần chạy riêng nhóm `cp` mất dưới nửa phút, 43 ca.
4. Hình ngược: `bash hinh30.sh v10 dll1`, khoảng 2 phút, rồi `python so_hinh.py v9 v10` (v9 là bản đang cài, đã chạy sẵn đủ 20 gói).
5. Chấm nhanh vài tầng, mỗi tầng lớn khoảng 1 phút, đứng ở `gop24`: `python cham24.py chay C:/TKPCCC_THU/moc_T3/gop31/dll1 C:/TKPCCC_THU/moc_T3/gop31/ra_x1 tu th1_t2 th1_t3`. Đo trọn, khoảng 20 phút: `bash do30.sh r1 dll1`, kết quả `log/r1_*.txt`, tự so với gop29. Đọc TỪNG DÒNG `kiem_hop`, không chỉ đọc tổng; đủ 41, 17, 49 tệp `.kq.json`.
6. Ghép vào cây D: `python ../ghep_d30.py` (xem), cả bộ thử trên bản ghép `bash ../bo30.sh nho` và `bash ../bo30.sh lon`, đạt thì `python ../ghep_d30.py ghi`.
7. Commit, đẩy GitHub, cài bằng `build.bat` trong tab Terminal (nó tự chép sang bản cài), rồi quét thử AutoCAD thật bằng `gui30.ps1` như `gop29\log\gui_cai.txt`. AutoCAD đang mở không phải do mình mở thì chờ, không đụng.
8. Chép dữ liệu mốc vào dự án: thêm mốc mới vào `NEN` trong `dulieuthu/chep.py` rồi `python dulieuthu/chep.py vao`.
9. Sửa nhỏ, không đụng nhận vùng thì khỏi mở mốc: chép cây ra ổ C (`git archive`), vá trên đó, chạy cả bộ `chay_thu.ps1` một lần ở nền (máy ADMIN khoảng 22 phút, máy HQP-MRTIEN khoảng 27 phút); không chạy thẳng trên Google Drive, không chạy `build.bat` trong bản chép. Kịch bản mẫu: `C:\TKPCCC_THU\lc3112\bo.sh` (máy ADMIN), `C:\TKPCCC_THU\ba3112\bo6.sh` (máy HQP-MRTIEN); máy khác lấy mọi kịch bản, phép thử ở `12_KET_QUA/PHEP_THU_CAD/` (Google Drive), chép về `C:\TKPCCC_THU\`, đổi tên cây, bật `Canh.exe` trước.

**Luật an toàn:** mỗi lúc một accoreconsole trên cả máy; tên lượt chạy không được trùng (hỏi đè tệp là kẹt); việc quá 2 phút chạy nền, không `sleep`; không `find /`, không quét cả `C:\TKPCCC_THU`; tệp mã trên D: phần lớn là CRLF, có BOM, `sed -i` làm mất CR nên ghi bằng python; plugin chỉ C# 5. Cây D: dùng chung: chỉ commit đúng tệp của mình (`git commit -- <tệp>`), không stash, không reset, không đổi nhánh; các tệp `??` và ` M` có sẵn (`11_TIEN_ICH/vscode-usage`, `20_Tinh_PCCC`, `08_BANG_TINH`, `ai_vung_t1*`, `chay2.sh`, `.rtk`) là của phiên khác. Repo công khai: không đưa bản vẽ, tên khách lên.

**Người dùng đã dặn:** hạn mức 5 giờ mở lại thì tự chạy tiếp, không hỏi (24/12, 26/12); được mở AutoCAD trên bản chép và tự bấm Allow, Yes, OK (25/12, 26/12); đừng làm lâu, đừng tự đo hiệu năng, thấy việc khác thì ghi ra (24/12); hỏi thì kèm hình, một câu ngắn.

**Mở ở máy khác:** bản vẽ, dữ liệu đo, kịch bản có bản chép ở `dulieuthu/` tại gốc dự án (người dùng giao 29/12, chỉ trên Google Drive, không lên GitHub). Không thấy `C:\TKPCCC_THU\moc_T3` thì làm theo `dulieuthu/README.md`: `python dulieuthu/chep.py ra`, và nhờ người dùng thêm thư mục tin cậy trong AutoCAD một lần. Máy không có AutoCAD 2021 thì chỉ sửa được tài liệu: báo một câu rồi dừng.

## 01/01/2027: phụ kiện ống gió theo ASHRAE cho cột áp quạt + 5 block — XONG, không có việc kế tự làm
Người dùng giao: đọc các fitting trong sách để làm block, bổ sung vào phần tính cột áp quạt hút khói, tăng áp, bù khí.
- **Tính toán:** 24 bảng và 5 hằng số ở `19_TINH_TOAN_PCCC/03_DU_LIEU_TINH/hut_khoi_he_so.json` (ASHRAE 2001 chương 34, chỉ số và mã). Hút khói (13): tê nhập ống chữ nhật dùng ER5-3 thay 5-3, thêm đuôi én ER5-4, co có cánh hướng, đổi cỡ một cạnh ER4-1, ô phụ kiện thêm. Tăng áp, bù khí (14): rẽ khỏi trục tra SR5-13 / SR5-1 từng tầng, tính cả tổn thất đi thẳng SR5-5. Cách tính: tri thức `13_HUT_KHOI.md` bước 7, `14_TANG_AP_BU_KHI.md`.
- **Cột áp đổi:** ca hút khói mẫu 616,5 → 617,3 Pa; ca đổi đầu 492,4 → 481,8; ca lớn nhất 600,8 → 601,1; tầng hầm 203,8 không đổi. Tăng áp 14 tầng × 3.000 m³/h, trục 1000x1000: 219,3 → 257,3 Pa (+38), vì trước đây chỉ có một hệ số chung cho chỗ rẽ. **Hồ sơ tăng áp đã tính bằng bản cũ nên tính lại.**
- **Block:** `PCCC_DONG.dwg` nay 42 block, thêm `DG_CO_CANH`, `DG_CO_Z`, `DG_DUOI_EN`, `DG_VAN_NHIEU_LA`, `DG_LUOI`; khai `block_gio`, mã vật tư mới `GIO_LUOI`. Cách dùng: `HUONG_DAN_SU_DUNG.md` mục 5.1. **Máy nào cài plugin phải chạy lại `07_CAD\build.bat`.**
- Mốc kiểm: `chay_thu` 1300 đạt, 6 ca trượt đều trượt y hệt trên mã gốc hoặc đã biết (2 `DN`, 1 `HK bang cot ap cuon`, 3 `CS`); `thu_mcp` đạt hết; `npm test` 68; pytest chỉ trượt ca liên kết cũ.
- Biết trước: SR5-13-S, SR5-14, SR5-1 với As/Ac 0,5 và 0,75 đã có số nhưng máy chưa tự dùng; côn ở quạt vẫn 4-6, 4-5; miệng hút gắn thẳng trên ống vẫn 5-3; vài ô sách nghi in sai (CR6-1, SR4-1, ER5-3), cách xử lý ghi ở `LICH_SU.md`. Chưa thử cửa sổ trong AutoCAD thật. `cad-review` chưa chạy (hạn mức tuần 94 %).
- Skill `tkpccc-block-dong` CHƯA ghi bài học Array / Chain / kéo chéo (chế độ tự động chặn sửa tệp trong `.claude/`); tạm đọc ở `LICH_SU.md` 2027-01-01.

## 01/01/2027: block động ống gió CÓ MỐI NỐI BÍCH — XONG, không có việc kế tự làm
- Bộ block lúc đó có 37 block (nay 42). Thêm `DG_ONG` (mối nối TDC mỗi 1110, nẹp C mỗi 1180, tự thêm khi kéo dài), `DG_CO`, `DG_TE`, `DG_THAP`, `DG_CHAC`, `DG_CON`; mối nối bích dày 40 ở mọi miệng, thêm cả vào `DG_LECH`, `DG_VUONG_TRON`, `DG_BIT`, `DG_CHAN_RE`, `DG_TIEU_AM`, `DG_NOI_MEM`, `DG_VAN_*`. `HK_*` không đổi. Cách dùng: `HUONG_DAN_SU_DUNG.md` mục 5.1.
- Bóc khối lượng: `block_gio` có khoá mới `mau` (`HK_CO`, `HK_TE`, `HK_THAP`, `HK_CHAC`, `HK_CON`, viết đúng chữ hoa): block được đọc y như block mẫu đó, đủ các cỡ; các khoá khác của dòng bị bỏ qua. **Máy nào cài plugin phải chạy lại `07_CAD\build.bat`**, bản cũ không hiểu khoá này.
- Quy cách nhà sản xuất: 1110 (TDC) đúng ở trangiame.vn và bkvietnam.vn (bkvietnam có chỗ ghi 1100); 1180 (nẹp C) đúng ở bkvietnam.vn, trangiame.vn ghi 1185 cho "bích C"; 1120 cho TDF 35 không trang nào ghi. Hai trang còn lại không ghi chiều dài.
- Biết trước, chưa sửa: ống dài hơn bội số của bước vài mm thì hai mối nối cuối đè lên nhau (vd 1111); `DG_CON` kiểu thu một bên: chấm kéo `Rong2` nằm lệch khỏi miệng, gõ số thì đúng.

## 31/12: BỘ BLOCK ĐỘNG PCCC (`15_THU_VIEN_BLOCK/01_PCCC/PCCC_DONG.dwg`) — XONG, không có việc kế tự làm
- 31 block: 12 `DP_*` thiết bị (98 trạng thái, mỗi trạng thái lồng một block theo mã của `PCCC_Blocks.dwg`), cửa ngăn cháy, vòng bán kính, 17 `DG_*` phụ kiện ống gió mà `HK_*` chưa có. Sinh lại bằng `nguon/tao_pccc_dong.lsp` (skill `tkpccc-block-dong`). Cách dùng, cách thay hình: `HUONG_DAN_SU_DUNG.md` mục 5.1.
- Đếm khối lượng: 98 khoá trạng thái + `DP_CUA_NGAN_CHAY` ở `block_alias.json`, 16 dòng `block_gio` ở `03_DU_LIEU/khoi_luong.json`. Không sửa mã plugin. Máy nào đang cài plugin thì chạy `07_CAD\build.bat` để nhận hai file này.
- Chưa có: nút chèn thẳng `PCCC_DONG.dwg` từ bảng `PCCC_BLOCK` (nay mở file rồi chép sang, hoặc `ADCENTER`); chiều cao ống gió phải ghi chữ `400x200` cạnh block.

## 26/12: THỬ BÓC KHỐI LƯỢNG trên một hồ sơ cơ điện thật (1 hầm + 7 tầng) — XONG, đã giao bảng
- Người dùng giao: xem hồ sơ và bóc khối lượng cả hệ PCCC, coi như bài thử tính năng; nhiều agent nhất có thể, không làm nặng máy. Hồ sơ của khách, chỉ có trên máy ADMIN: đọc `C:\TKPCCC_THU\Temp\ht3\VIEC.md` (nguồn, công cụ, nơi để bảng giao); bảng nằm trong `12_KET_QUA/`, không commit.
- Kết quả: Excel 398 dòng, 6 trang (tổng hợp, theo tầng, điểm cần xem, cách tính, so với bảng thiết kế, plugin bóc thử). Bốn đợt agent: bóc lượt đầu 30, soát và gộp 24, so với bảng thiết kế 12, soát cuối 6. So với bảng khối lượng có sẵn của thiết kế: 65 / 254 dòng khớp; chỗ lệch lớn đã đo lại trên bản in. Cách làm: skill `tkpccc-boc-khoi-luong` mục "Bóc một bộ hồ sơ thật".
- **Plugin sai ở đâu (chưa sửa, chờ người dùng quyết):**
  1. Chia cột theo tầng xét ĐIỂM CHÈN của block. Hồ sơ này hàng trăm block có điểm chèn cách hình trên 3 m nên rơi sai tầng (70 / 215 đầu báo khói, 14 / 242 đèn, 5 miệng gió ra ngoài khu). Phải xét tâm hình.
  2. Gán một layer ống vào mã `ONG_DN…` thì mã đó đè cả đoạn đã có nhãn DN riêng. Chỉ nên áp cho đoạn không có nhãn.
  3. Tên block có chữ Upright / Pendant mà vẫn đoán hướng theo hình (353 đầu quay lên bị đọc thành quay xuống); nút nối tên `Point` bị từ điển riêng đếm thành đầu phun.
  4. Khung vẽ (một hình chữ nhật kín lặp y hệt ở nhiều tầng) bị báo là "ống chưa rõ cỡ" 2.582 m.
  5. Bảng ký hiệu của chính bản vẽ có hình + chữ nhưng máy chưa đọc để gán block; người dùng phải gán tay.
  Gán ký hiệu xong thì đếm đúng hết: đầu phun, cụm van, quả cầu bột, nút, chuông, EOL, exit, loa; mét ống tầng 2–7 so với số đã soát: DN100 +0,3 %, DN25 +5 %, DN50 −9,5 %, DN32 −21 %, DN40 −26 % (tổng năm cỡ −2 %: máy nhận nhầm cỡ ở đoạn đầu nhánh, không sót ống).

## 25/12: BÓC KHỐI LƯỢNG (`09_PCCC/07_BOC_KHOI_LUONG`) — XONG, đã vào `main` và bản AutoCAD tự nạp (26/12 04:10)
- Người dùng giao 25/12: bóc đủ hệ PCCC trong plugin (thiết bị, dây chống cháy và thường, ống, van, quạt, ống gió), kèm thư viện block mẫu + layer mẫu đổi tên được, thay bằng block của họ; phát triển từ block mẫu đã có; "chạy nhiều agent nhất có thể" nhưng không làm lag, tràn RAM.
- Chỗ làm: cây chính (nhánh `boc-khoi-luong` đã ghép). Thiết kế: `THIET_KE.md`; runbook: skill `tkpccc-boc-khoi-luong`; luật chung cho agent: `C:\TKPCCC_THU\Temp\LUAT_AGENT_BKL.md`. Bản vẽ, bảng khối lượng thật và công cụ so (chỉ máy ADMIN): `C:\TKPCCC_THU\Temp\bkl\` (`that.ps1`, `gon.py`, `thuc_te\`, `banve\`).
- **Đã có, đã commit:** lệnh `PCCC_KHOILUONG`, `PCCC_KL_EXCEL`, `PCCC_KL_BANG`, `PCCC_KL_BLOCK`, `PCCC_KL_LAYER`, thao tác spec `boc`, cửa sổ 5 thẻ, Excel 4 trang, 79 ký hiệu mới, 175 mã vật tư mới. Bộ thử riêng, agent chạy ở cuối đợt 3: `thu_kl_thuan` 400 ca, `thu_kl` 100, `thu_kl_trang` 133, đều đạt; `thu_kl_mau` 75 (đợt 2).
- **Đã thử trong AutoCAD 2021 thật** trên bản chép hai hồ sơ (gói dựng riêng, `bkl\gui\kl_gui.ps1`): mở cửa sổ, 5 thẻ, nút Xem chọn đúng 46 đầu báo, Xuất Excel, đổi và đóng bản vẽ không văng. Chưa thử tay: Chọn vùng, Chèn bảng, Gửi web, Thay hết trên bản vẽ.
- **Đợt 2, 3 so bảng thật của người dùng:** k4 đủ ống + 153 đầu phun; k9 đầu phun 134, bình 9, DN25 266,6 (bảng 270), DN32 122,1 (126), thêm dòng "chưa rõ cỡ (layer fire)" 169,25 m đúng phần DN80 của bảng; k7 DN32 549 (552), DN40 137 (144), "Fire Pipe" 533 m thành dòng chưa rõ cỡ; k5 exit 8, sự cố 10.
  Ống gió hai nét: i1 134,75 m, h2 34,06 m, c1 921,8 m, đo tay từng đoạn khớp trong 2 %. Dây layer "day BC": e1 1.686 m, d1 1.267 m. Báo cáo: `bkl\dot2_ket_qua.json`, `bkl\dot3_ket_qua.json`.
- **Soát đợt 3 (hai `cad-review`, một agent bác bỏ): 28 lỗi, cả 28 có thật**, 7 CHẶN: ống luồn đã vẽ bị suy ra thêm lần nữa; dòng gõ tay bị ẩn khi gộp; đổi bản vẽ làm quên bóc lại; đổi tên layer mất khoá gán có màu và kiểu nét; gán ở lưới còn tên cũ; Excel sửa tay mất sau hai lần xuất; block trùng tên khác hình bị đếm nhầm.
- **Đợt 4 (25/12 21:00–21:46) xong, đã ghép, bốn bộ thử riêng đạt** (508 + 150 ca và hai bộ accoreconsole; log `bkl\bon_bo\`). Sửa cả 28 lỗi, mỗi lỗi một ca thử. Thêm: phần gõ tay cất trong NOD của bản vẽ (`TKPCCC_KHOI_LUONG`); `Chon` bấm hai góc, `Doituong` chọn từng cái; Excel đã sửa tay được cất `_cu_<ngày>_<giờ>`; block trùng tên khác hình không đếm;
  không đếm trên tờ sơ đồ, chi tiết, mặt cắt (`KlTo.cs`), nhắc cụm thiết bị lặp nguyên bố cục, dãy ký hiệu mẫu; mã mới `FOAM_DAU`, `DEN_FIRE`. k4 hết 5 ký hiệu thừa; k9, k7, k6 không đổi. Báo cáo: `bkl\dot4_ket_qua.json`.
  Đã nhìn bằng mắt: b1, f1, c1, h1 không có tờ mặt bằng nào bị bỏ oan; ống DN50, DN100, DN150 của b1 đúng là nằm ở sơ đồ trạm bơm.
- **Bóc lại 30 bản vẽ thật (25/12 21:55):** các dòng khớp bảng thật ở k4, k5, k6, k7, k8, k9 giữ nguyên. b2 treo quá 170 s, n1 mất 42 s: do `KL_BoTrongBlock` (RemoveAll trên List, 270.000 nét trong block) và `KlLoaiTru.Trung` (cỡ n mũ 4). Đã vá ở `956f9c9`: b2 17 s, n1 9 s, b1 4 s, kết quả y nguyên.
- **Soát cuối phần quét (`bkl\soat6_quet.json`), 12 lỗi (ĐÃ SỬA Q2, Q3 `956f9c9`; Q4, Q5, Q7, Q9, Q11 `4c16be4`; CÒN Q1, Q6, Q8, Q10, Q12):** Q1 ống thật trên layer tên có COT, TRUC, TUONG, DAU PHUN bị bỏ im lặng (b1 mất 4.632 m); Q2 `NetLap` bậc hai, 20.000 nét là treo; Q3 `Trung`, có bản vá; Q4 ô "KÍ HIỆU.BV" của khung tên bị coi là tên tờ nên bỏ cả mặt bằng tên lạ;
  Q5 "SƠ ĐỒ BỐ TRÍ, ĐI DÂY, TUYẾN ỐNG" bị coi là sơ đồ nguyên lý; Q6 hai lối bỏ ống gió không báo; Q7 nét bao nhà tỉ lệ 1,41 bị coi là khung tờ; Q8 mạch vòng ô lưới bị coi là khung bảng; Q9 thiết bị gần chữ CHI TIẾT, GHI CHÚ bị bỏ; Q10 hai mép tường, băng tải (PRODUCTION) thành ống gió; Q11 tờ MẶT CẮT vẫn đếm vì nhãn có tên tầng; Q12 mặt bằng dán lại ở tỉ lệ khác không được nhắc. Phần phiên, mẫu, tính: `soat_phien` của workflow `wf6_soat.js`.
- **Soát cuối phần phiên, layer mẫu, tính (`bkl\soat6_phien.json`), 12 lỗi T1–T12:** ĐÃ SỬA HẾT `88f294e`, chạy lại 15 ca của người soát (`bkl\soat6_phien\chay.ps1`, kết quả `moi.txt`) đều ra số đúng.
- **Bóc lại 30 bản vẽ bằng mã đã sửa T1–T12 (25/12 22:46):** các dòng khớp bảng thật giữ nguyên; tờ sơ đồ, mặt cắt ở b2, l1, g1, c1, d1, j1 giờ không đếm. Ra ba việc: a1 mặt cắt phòng bơm bị đếm lại (`KlTo.Loc` xét từng cụm rời, phải xét hợp các cụm dưới cùng một tiêu đề);
  k10 cộng thừa khoảng 1.000 m vì năm khung "CHÚ THÍCH" không còn bị bỏ; bơm thừa ở 11 bản do từ điển block riêng gán nhầm van thành bơm.
- **Soát từ điển block riêng bằng hình (25/12 23:05):** 639 mục đoán theo chữ cạnh ký hiệu, soi bảng hình + nhãn thấy 26 mục sai, đã sửa trong `tu_dien_block.json` của worktree (git bỏ qua; lệnh sửa `bkl\soi_td\sua_td.py`, bản cũ `bkl\soi_td\td.json`). Còn 3 ký hiệu của h1 chưa chắc (van 19 cái, trụ 9 cái, ký hiệu một chữ cái 9 cái): xem hình khi bóc lại.
- **25/12 23:10–23:18:** xong a1, k10, Q8 (`8c3f4bb`), luật tên layer của Q1 (`dc55f3d`: "ỐNG TRỤC ĐỨNG DN100" là ống; ống luồn, ống gió, ống thoát nước không thành ống chữa cháy), hàm `KlLoaiTru.OngTheoDau`, `NgoaiOng`, `DauTrenNet` kèm ca thử (`a688392`, CHƯA nối vào `QuetKl`). `thu_kl_thuan` 568 ca đạt.
  Bóc lại 12 bản: bơm giả hết ở cả 11 bản, k10 còn đúng 4.539 m ống thật, bảng kẻ của 8 bản kia giữ nguyên số nét bỏ.
- **25/12 23:25, Q1 đã nối vào bộ quét (`11fea67`), bóc lại đủ 30 bản:** ống vẽ lẫn trên layer cột, layer `0`, `DIM` nay được nhận theo đầu phun nằm trên nét: b2 thêm 7.719 m ống và 2.906 đầu phun, b1 4.354 m, f1 631 m, c1 552 m, d1 352 m, b3 216 m, g1 190 m. 23 bản kia không đổi vì việc này; k4, k5, k6, k7, k8, k9 (khớp bảng thật) y nguyên. Kết quả: `bkl\do\that\co_td`, bản trước `bkl\do\truoc3`.
- **25/12 23:29:** ca thử bản vẽ cho Q1 xong (`cot.dwg` trong `thu_kl.ps1`, `bd0d81c`, bộ `thu_kl` đạt hết). Đầu phun lẻ ở b3, c1, n1, h1, j1 là của mặt bằng chỉ có đầu phun, không vẽ ống (bản chép, tờ bố trí): câu nhắc đúng, không phải lỗi. Q6, Q10 đã sửa: nhãn ống có luôn m3/h vẫn là ống, ống hai nét bắt chéo ống block là hai ống,
  layer không có chữ cỡ nào thì hai nét song song chỉ báo chứ không đếm (trừ layer đã gán), PRODUCTION và tên buồng thang không thành ống gió. `thu_kl_thuan` 580 ca đạt; CHƯA dựng lại, CHƯA bóc lại 30 bản với phần ống gió này.
- **25/12 23:33, DỪNG vì cửa sổ 5 giờ chạm 95 %** (reset 00:50 ngày 26/12, hẹn chạy lại 00:54). `build.bat` 7/7 OK với mã `cf0eff5`; bóc lại đủ 30 bản bằng mã đó, chỉ hai bản đổi: k11 ống gió không có chữ cỡ 59,5 m → 0 và h1 1 m → 0, nay chỉ nằm trong câu báo; i1, h2, c1, d1, l1 và các bản khớp bảng thật y nguyên. CHƯA soi hình k11 xem 59,5 m đó có phải ống gió thật không.
- **26/12 01:08:** Q12 xong (`ea3ca15`): mặt bằng dán lại ở tỉ lệ khác nay có câu nhắc kèm "cỡ vẽ gấp mấy lần" (h1: 33 đầu phun ở bản phóng 2 lần), mặt bằng dán đè lên tờ chi tiết vẫn đếm đủ. Ca `KL_THU4` đã vào `ThuKl.cs` thành `THU_KL_DOAN`. k11: 59,5 m là ống gió cấp thật (ống chính rộng 1500 → 800) kèm khung miệng gió,
  layer không có chữ cỡ nào nên chỉ báo, câu báo đã nói đúng lý do và cách tính (ghi chữ cỡ hoặc gán layer). `8946173`: mặt bích có chữ "Fire Hydrant System" ở đuôi tên Revit không còn là trụ nước. `thu_kl_thuan` 590 ca, `thu_kl` đạt hết.
  Từ điển block riêng: các mục còn nghi (`DV`, `TRU CC`, `B` ở h1, khối bình 6 bản) đều nằm trên tờ đã bỏ, không ảnh hưởng số, thôi không soi nữa.
  Đang chạy workflow `wf_b93c900f-9c4` (3 agent soát phần sửa sau cùng, 1 agent viết tài liệu trong worktree: HUONG_DAN, THIET_KE, chú thích KlKieu.cs, SKILL, TU_VUNG). Gộp thử `origin/main` ở `C:\TKPCCC_THU\Temp\wt_ghep`: chỉ xung đột `hinh_bc.json`, gỡ bằng `python bkl\ghep_hinh.py <worktree>`; dựng 7/7, 586 ca đạt.
- **26/12 01:27:** soát xong, 36 lỗi có ca chạy hỏng thật (`bkl\soat7_kq.json`: khoá `to` 15, `gio` 10, `phien` 11; bản chép có ca thử của người soát ở `bkl\soat7\<khoá>`), 11 lỗi CHẶN, gồm tường dính ống thành ống, tên sơ đồ thường gặp không nhận nên cả tờ bị đếm, ống gió tăng áp trên layer có chữ THANG mất hẳn, đổi vùng bóc trong mặt bằng dán thành block mà số gõ cũ vẫn áp.
  Tài liệu đã viết xong (5 file). Đang sửa bằng 4 agent, mỗi agent một nhóm file, làm trong bản chép `bkl\sua7\<ten|loai|gio|phien>`: xong thì chép đúng các file được giao về worktree.
- **26/12, đợt sửa 7:** bốn agent đã sửa đủ 36 lỗi (`bkl\sua7_kq.json`: cách sửa, ca thử, rủi ro từng lỗi), đã chép vào worktree bằng `bkl\ghep7.py chep`; đang chạy bốn bộ `thu_kl*` (`bkl\bon_bo.sh`, log `bkl\bon_bo\`).
- **26/12 03:10, đợt sửa 8** (`3988e9a` đợt 7, `fab9587` mấy chỗ nhỏ đã đẩy): lượt soát cuối (hai agent, `bkl\soat8_kq.json`) ra 20 lỗi, đã sửa 17, ca thử nằm ở `Thu07_CaSoat.cs`: ống mỗi cỡ một màu đổi cỡ ở đầu phun không mất; nét chạm ống xét từng chùm (`NhanChum`) thay cho ngưỡng cả nhóm; bảng có hàng gộp nhiều dòng vẫn là bảng;
  nét ngoài mạng giữ ở `DoanNgoai` để chữ DN không nhảy sang ống bên cạnh (b3); tờ có tên hệ thống to gấp đôi tên sơ đồ thì vẫn đếm; ống gió có vạch bích và chữ lưu lượng vẫn đếm; ống cấp nước vách tường, PHÒNG VÀ CHỮA CHÁY, ống nước tăng áp, TĂNG ÁP MÁI (còn dấu) nhận đúng hệ. `thu_kl_thuan` 1.228 ca đạt.
  Thử thuật toán ống theo đầu phun trên nét của 7 bản vẽ thật ngoài AutoCAD: `bkl\otd\otd.ps1` (dữ liệu `bkl\do\dbg\otd`), kết quả trùng khít bản trước.
- **26/12 03:30, sửa tiếp sau khi bóc lại 30 bản:** ống chính vòng khép kín nhận theo chữ cỡ (b1 hai vòng DN125, b3 một vòng DN80); nhãn thiết bị, tên công ty không còn bị hiểu là tên mặt bằng; ba chi tiết máy bơm dán thành một block thì bỏ; bảng ký hiệu có hai ký hiệu trong một ô thì bỏ cả hai (a1 tủ 8 cái, k2, b1, f1, e1, j1 bình), ký hiệu nhỏ vẽ lệch cột cũng bỏ (h1 8 đầu phun, j1 20).
  b3 module 3 còn 1 là đúng: hai cái kia là van điều tiết của điều hoà. `thu_kl_thuan` 1.241, `thu_kl_trang` 164, `thu_kl` 149, `thu_kl_mau` 89, đều đạt. Thử nhận tờ, nhận bảng ký hiệu trên dữ liệu xuất sẵn của 30 bản, vài giây, không cần AutoCAD: `bkl\to\to.ps1`, `bkl\to\bkh.ps1` (dữ liệu `bkl\do\dbg\`).
- **26/12 03:31, bóc lại đủ 30 bản bằng mã cuối (`46be78e`), mọi chỗ khác đều giải thích được:** k4–k9 (khớp bảng thật) và 11 bản khác y nguyên. Bớt vì là ký hiệu của bảng ký hiệu, tờ chi tiết, mặt cắt: a1 (tủ 5, van, khớp mềm của mặt cắt phòng bơm), b1, d1, e1, f1, k2 (bảng nội quy), h1 (trụ 4, một tủ, nét đường bao 232 m), j1 (chín bảng ký hiệu), m2, n1, c1 (mặt cắt tăng áp). Thêm vì là ống thật: b1 DN125 368 → 644 m, b3 DN80 204 → 353 m.
  Đã trộn `origin/main` vào nhánh (`d2119d7`), dựng 7/7; `npm test` 68 đạt; `pytest` 91 đạt, 7 hỏng đều do máy và bản chép (thiếu `openpyxl`, `node_modules`, thư mục `goc/` không commit), không file nào của mục này.
- **26/12 04:10, XONG, đã vào `main` và vào bản AutoCAD tự nạp.** Cả bộ thử CAD 847 đạt, 2 LOI cũ (khung 7, khung 6 SPRINKLER), `thu_mcp` đạt, `thu_gui` 32 mục đạt. Thử AutoCAD 2021 thật trên bản chép hồ sơ karaoke, cả gói dựng riêng lẫn đúng bản đã cài: năm thẻ, Xem, Xuất Excel, Chèn bảng, Chọn vùng, Gửi web khi không có máy chủ (báo lỗi, không văng), Thay hết trên bản vẽ (12 đèn exit của người dùng thành ký hiệu mẫu), đổi và đóng bản vẽ.
  `PCCC_Blocks.dwg`: thêm 94 ký hiệu, 13 ký hiệu vòng tròn mặc định đổi thành hình thật; block đã sửa giữ nguyên. Đã chép `tu_dien_block.json` sang cây chính.
- **VIỆC KẾ:** chờ người dùng dùng thử và báo chỗ sai; chưa có việc nào đang dở. Nợ xếp dưới đây.
- Nợ của đợt 8: hai ống gió song song chỉ có chữ lưu lượng ghi ở khe, layer đã gán, thì khe được đếm thay hai ống (U1); khe cạnh ống gió block mượn chữ cỡ của block (V5); layer "TANG AP MAI" gõ không dấu bị loại mà không nói lý do.
- Quyết định đã chốt: nét kín nằm thẳng trong Model trên layer ống thì cộng (mạch vòng), nét trong block do máy đoán mã thì không cộng mà báo số mét; layer ống, dây đổi tên khỏi `PCCC_` vẫn được nhận vùng, hút khói bỏ qua (`CaiDat.LopPlugin`); hao hụt mặc định theo bảng của người dùng (ống 20 %, dây 10 %), nút chuyển sang TT 38/2026;
  ống, dây đo được mà không rõ cỡ, loại thì thành dòng riêng, không hao hụt, không gửi web; không chắc một tờ là sơ đồ thì vẫn đếm.
- Ghi nhớ kỹ thuật: tham số `Distance1` của block ống gió động không phải chiều dài ống (dài hơn khoảng 1 m × tỉ lệ), phải lấy khung hình vẽ; `Distance2` đã nhân tỉ lệ nên ra bề rộng lẻ, cỡ thật nằm ở chữ. Cổng `Cong.exe acad` dùng chung một khoá với phiên khác, có lúc chờ 15–20 phút.
- Nợ, để sau: co ở cuối nhánh xuống đầu phun chưa đếm; bảng ký hiệu chỉ hai hàng chưa tự loại; web hiện quy cách; ống gió tròn, ống mềm, ống trong xref chưa đọc; cỡ từng đoạn ống gió c1 lấy theo chữ gần nhất, chưa đối chiếu; cao lắp chờ người dùng chốt: thiết bị chỉ thị, đầu báo lửa, tia chiếu, loa nén, đèn exit tầm thấp, tủ loa, tủ hiển thị phụ.

## 24/12: VÙNG MÁY THEO BẢN VẼ ĐÃ DUYỆT — XONG, đã vào plugin
- Người dùng 24/12: "chỗ nào có đầu báo thì mới có vùng rải, nếu mà bạn nhận diện sai thì kiểm tra lại". Đáp án đọc từ hồ sơ thẩm duyệt của chính các bản vẽ đang thử: 12 mặt bằng, 401 đầu báo (quét theo 15 khung = 552 lượt đầu báo).
  Công cụ (chỉ trên máy ADMIN, không commit): `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/duyet/so_duyet.py` (`chay <thư mục DLL> <ra> [tu|khoi|cu] [khung]`, `so <ra>`), đáp án `dau_duyet.json`; trang so hình `duyet/so_ban_duyet.html`.
  SÓT = đầu báo duyệt ngoài vùng; THỪA = vùng không có đầu báo duyệt; HỞ = mảng ≥ 12 m² của vùng mà không đầu báo nào phủ.
- Kết quả 15 khung, bản cũ `e339a05` so bản mới: sót 35 còn 6, thừa 26 còn 11, hở 4 còn 0; khớp hẳn 5 lên 10 khung (câu "12 trong 15" ở lời commit `bd1d345` là đếm nhầm). Tính theo 12 mặt bằng: sót 29 còn 3, thừa 20 còn 8, hở 3 còn 0.
  Khớp hẳn: Hoàng Anh 2 tầng 1, 2; Tân Tường Khang tầng 1, 2; Hoàng Gia tầng 1, 2; ba nhà Vân Hồng. Trường Nguyễn Huệ tầng 2 đủ 141/141 đầu báo, thừa năm ô 4,5–15,2 m² (vùng thứ sáu là P. DỤNG CỤ VỆ SINH, đúng nhà thật).
  Căn hộ Hoàng Văn Thụ: sửa ở vòng 24/12 tối, xem dòng dưới.
- **24/12 tối, vòng căn hộ Hoàng Văn Thụ (`nha pho.dwg`) + phòng giặt — XONG, đã vào plugin.** 15 khung nay sót 3 đầu báo, thừa 6 vùng, hở 0 (trước vòng này, chấm theo đáp án đã bỏ P.giặt: 6 / 14 / 0); khớp hẳn 12 khung. Theo mẫu người dùng vẽ tay 02/12 cộng đầu báo duyệt: khớp 42, sai 1 (trước: khớp 27, gần khớp 6, sai 10, vùng lạ 8).
  Còn lệch: ô dấu X 17 m² tầng lửng và dải 1,2 m ngay dưới nó khi quét hai tầng (bản duyệt có đầu báo, mẫu vẽ tay và câu "Không rải" thì không vùng: CHỜ NGƯỜI DÙNG, câu (d) dưới); sáu vùng thừa ở Trường Nguyễn Huệ tầng 2 như cũ (một là P. DỤNG CỤ VỆ SINH, đúng nhà thật).
  Đã vào mã: phòng có chữ tên GIẶT không vùng (`bo_phong_giat=`; "MÁY GIẶT" là nhãn máy, "K.GIẶT" tầng hầm vẫn có vùng vì bản duyệt có đầu báo nhiệt); ô X có thang ở tầng cao nhất đã quét là một vùng trọn ô, ô X không thang cỡ nào cũng không vùng; ban công, lô gia chỉ có lan can hoặc tường thấp không vùng (`LanCanHinh`);
  lối đi hẹp có cửa hoặc ô mở sang phòng thành vùng riêng (`loi_di_hep`), dải hẹp dính một phòng thì gộp (`gop_dai_hep`), mặt hẹp bị bỏ phải in (`bo_mat_hep`); góc tường có cửa không bắc cầu cắt phòng, nên P.M01 26,76 và P.M02 21,45 mỗi phòng một vùng; buồng thang hai vế không vùng; dãy ô chữ nhật bằng nhau kề nhau là bậc thang, không sinh cầu (`OBac`);
  tự chọn cách nhận vùng đếm cả mảng bị bỏ trống một phần (`ChonKhoi`, `MangBoTrong` trong `Rai.cs`): căn hộ này tầng 1 đổi sang khối cứng, Karaoke 123 tầng 2 giữ cách cũ. Vùng 6,6 m² không phải máy vẽ thừa: đó là một ngách của sảnh trước, nay nằm trong vùng sảnh 18,65 m².
  Kiểm: `chay_thu.ps1` 745 đạt, 2 LOI cũ (khung 7; khung 6 SPRINKLER, số cũ của người dùng chưa ghi lại); `thu_mcp.ps1` TAT CA DAT; cổng vùng duyệt 5 / 5 theo đáp án mới, nhóm chụp GIU 7, DOI 5 (câu (e) dưới); căn hộ quét lại trên bản đã xoá 14 khung người dùng vẽ tay ở layer 0 của `nha pho.dwg` cho kết quả y hệt (khung vẽ tay không giúp máy).
  46 khung thật so bản trước: 31 y nguyên, 15 đổi (10 khung là chính căn hộ này ở các bản chép), đã xem hình; trường học `hb_1` thêm SẢNH CHUNG 386,9 m² vì khối cứng nay kịp 30 giây nên so được hai cách. Chữ S 205 chữ, khớp 200, y bản trước. 2.918 nhà ngẫu nhiên y bản trước (2.364 đúng trọn). Soát hai lượt bằng agent riêng: lượt một 1 CHẶN, 7 NÊN SỬA (sau bước bác bỏ), lượt hai 1 CHẶN, 3 NÊN SỬA; đã sửa hết các mục đó. Năm chỗ sửa cuối chỉ thử bằng ca trích và cả bộ thử, không soát lại lần ba.
- **24/12 tối, phần còn lại của mốc B (soát vùng nhanh) — XONG, đã vào plugin.** Palette Báo cháy: ô "Cách vùng" (Tự chọn / Khối cứng / Cách cũ, nhớ lựa chọn) ngay trên nút BỐ TRÍ; danh sách "Chỗ cần soát" dưới dòng kết quả, bấm một dòng thì khung nhìn phóng tới chỗ đó (`DocDauSoat`, `PhongToi` trong `LoaiTru.cs`).
  Vùng có chỗ nghi vẽ màu cam (30). Phòng máy bỏ (WC, buồng thang, ngoài nhà…) có ranh xám kèm lý do trên layer `PCCC_VUNG_BO`: không in, không bước nào đọc lại, tự xoá khi rải, khoá trả về `vung_bo`. Thêm chỗ bỏ phòng mới thì gọi `GhiBo` cạnh dòng in `bo_*=`. `thu_gui.ps1` trong AutoCAD thật TAT CA DAT (32 phép, có bốn phép mới: ô "Cách vùng", lăn chuột không đổi lựa chọn, bấm dòng thì phóng tới, đổi bản vẽ thì danh sách đọc lại).
- **24/12 khuya, SẢNH THÔNG TẦNG CÓ THANG bao trọn khoang; quét nhiều tầng một lượt ra như quét từng tầng — XONG, đã vào plugin.** Lời người dùng (nguyên văn, luật (a), (b)): `01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md` mục "SẢNH THÔNG TẦNG CÓ THANG". Nhìn TRẦN: trên khoang là trần thì một vùng trọn khoang, ôm cả thang; còn tầng trên có sàn mà thang đi tiếp thì tầng dưới trừ thang, tầng có sàn đủ.
  Tầng 2 Hoàng Anh 2 (`b2`) và bản chép Karaoke 123 (`hbk`) nay 73,71 m² ở cả ba cách, quét một hay hai tầng (trước 70,29 / 69,03 / 61,78 / 55,86). Mã: `KhoangOX`, `PhanTangX` tham số `tren` (`NhanVung.cs`), `xKhoang`, `xLen`, `thangSan`, `CatTheoMat` (`Rai.cs`), in `khoang_thong_tang=`.
  `RaiTuChon` chấm và chọn cách riêng cho từng tầng (`HopTang`), in `cach_tang=`, spec trả khoá `cach_tang`: `b2` hai tầng = 13 vùng 431,1 + 14 vùng 504,8, trùng từng đỉnh với hai lượt quét riêng.
  Kèm theo, nợ (11) và (16): ô có chữ BAN CÔNG, LÔ GIA, LOGIA, LOGGIA không vùng (`LaTenBanCong`, in `bo_ban_cong=`); phòng có tên mà trong phòng có thang hai vế thì chỉ khoét thang và chiếu nghỉ sau thang, không mất cả phòng.
  Kiểm: 15 khung bản duyệt sót 3, thừa 6, hở 0 (y trước); căn hộ khớp 42 / 43 (y trước); 46 khung thật: 44 y nguyên, hai khung đổi là chính Karaoke 123 (tầng 2 nay một hành lang vòng 119,73 và sảnh 73,71); cổng vùng duyệt 5 / 5, chụp GIU 7, DOI 5 (y trước). `chay_thu.ps1` 843 DAT, 2 LOI (hai lỗi cũ: khung 7 học báo cháy, khung 6 SPRINKLER; chạy trên `f87af98` + bản này, 25/12 00:10). `thu_mcp.ps1` TAT CA DAT.
  Soát độc lập (hai `cad-review`, một agent bác bỏ): 21 điểm, không điểm nào bị bác. Sửa 10: lối đi sau thang mất vùng; buồng thang không tên thành vùng khi một đầu dài; khoang vượt qua cửa; quét riêng tầng 1 ra khác quét hai tầng (cách cũ); chiếu nghỉ của phòng có tên; khoang dựng lại vùng đã bỏ vì chữ thang; khoang lố vào tường; vùng thò ra ngoài khung; ca thử Karaoke 1 + 2 đạt nhờ trùng số; tài liệu. Hai điểm chữ sửa kèm, còn lại ở nợ (23)–(25). Đo lại 15 khung, 46 khung, cổng vùng sau khi sửa: 46 / 46 khung và 15 khung duyệt trùng lần đo trước khi sửa. Chưa kiểm: `thu_gui.ps1` (không sửa giao diện), quét tay trong AutoCAD thật, luật (b) trên bản vẽ thật (mới thử trên hình tự vẽ), sprinkler.
- Đã vào mã (luật: `phong_vung.md` khối cứng (n)–(s), `cua_thang_khu.md`, mục lục `luat_hien_hanh.md`):
  hộp, gờ nhô cạnh cửa không làm mất dải trước cửa (`KhoiCung.cs` `NhoNgan`, `goTrong`, `haiTen`); buồng thang xoay không vùng (`ThangXoay.cs`); so vùng với chữ S (`SoChuS`); dấu soát đánh số trên layer `PCCC_SOAT` và từ khoá `Them` (`LoaiTru.cs`, `Rai.cs`);
  tự tìm mặt bằng tầng ngay trên để đọc dấu X (`TangTren.cs`, tắt bằng `"hop_tren": false`); hiên trước bậc tam cấp, mái che ngoài nhà (`BoNgoaiNha`); hatch chỉ phủ một phần thì giữ vùng (`MatKhongRai`); hành lang bên quanh sân, sân ở tầng khác, cửa sổ nhìn ra giếng trời (`SanTamCap.cs` `GiapMo`);
  tường tựa cột, khe lún (`KheCot`, `TuongTuaCot`); sảnh trước thang máy (`SanhThangMay`); bỏ nét trên layer tắt in; luật chọn cách nhận vùng không còn thưởng cho cách gộp sảnh với hành lang (`RanhSanhMat`), tên KHO tràn ô nhỏ vẫn tính là tên phòng (`TenThuoc`).
- Kiểm: `chay_thu.ps1` 682 đạt, 4 lỗi (đúng bốn lỗi cũ, xem NỢ (9)); `thu_mcp.ps1` TAT CA DAT; cổng vùng duyệt 5/5; 17 tầng: người dùng duyệt 72/72, giữ 109/115; ba điểm trường học không ra vùng; 2.918 nhà ngẫu nhiên đúng trọn 2.364, y bản trước.
  Sáu phòng không giữ là đáp án máy tự chụp 22/12, không phải người dùng duyệt: hai phòng 16,4 Hoàng Gia (đã biết), hai buồng thang xoay karaoke SV tầng 2, 3 (nay đúng là không vùng), hai phòng ăn thêm khoảng lối vào cạnh cửa (Hoàng Gia tầng 2 19,89 lên 22,34; Hưng Hoà 27,71 lên 29,65).
- Soát độc lập: bốn lượt trên bản ghép (mỗi lượt hai người, có bước bác bỏ bằng chạy thật), lượt cuối 0 lỗi CHẶN; mục NÊN SỬA đã sửa hoặc ghi ở NỢ. Lượt sửa nhỏ cuối (R: thứ tự dòng soát, sân tầng khác, chữ SẢNH, cách cũ hết giờ, ca khung 6) không có người soát riêng: phiên điều phối đọc diff rồi chạy cả bộ.
- 46 khung thật so bản cũ: 27 y nguyên, 19 đổi, đã xem hình, đều đúng hướng. Chữ S: 163 chữ, bản cũ khớp 156 (95,7 %), bản mới 159 (97,5 %); bốn chỗ còn lệch ghi ở `phong_vung.md` (m).
- Máy ADMIN từng nghẽn hết bộ nhớ vì accoreconsole kêu bíp vô tận khi hết đầu vào (23/12, sáng 24/12). Nay ba kịch bản thử mở accoreconsole qua vỏ `04_KIEM_THU/VoAcad.cs` (giữ đầu vào mở, tắt vỏ là tắt luôn accoreconsole), không cần làm gì thêm.
- NỢ (chưa sửa, không cái nào làm sai mặt bằng đã duyệt ngoài các chỗ "còn lệch" ở trên):
  (1) mất vùng im lặng, có từ bản cũ: hành lang vòng kín xoay 30°; sảnh bao quanh lõi rời (vành khăn 336 m²) không tên;
  (2) mất vùng có dòng in: hành lang nhìn ra giếng trời qua cửa sổ bệ nhô 60 mm hoặc tường giữa các ô < 0,6 m (cách khối cứng); phòng nhỏ sâu dưới 2,5 m không tên không cửa cánh áp tường nhà bị coi là mái che (bếp sau cửa lùa, nhà xe, ki-ốt đầu hồi cửa cuốn hai nét); kho hoặc nhà tập không tên cùng cỡ sân trong, có hành lang nối, bị coi là sân của tầng khác (ba kiểu này đều có dấu soát trên bản vẽ); khoảng để xe 1,5 m sau cửa cuốn (cách cũ); phòng tên HỘI TRƯỜNG bị nét chéo cắt góc;
  (3) thừa vùng: buồng thang xoay karaoke SV tầng 1 (20,2 m², thang chỉ vẽ tới nét cắt); khoảng 1,5 m² giữa hai cửa ở karaoke SV tầng 2; trường học ở cách khối cứng có dải 242 m² phía đông (`hb_1`); `tbc_bon_khung` bốn vùng lệch, sảnh lớn chưa nhận được (cả bản cũ);
  (4) hai phòng KHÔNG tên ngăn bằng gờ vẫn gộp; cửa ≤ 1,2 m không vẽ ký hiệu nhìn vào giữa tường dài vẫn mất dải trước cửa; `CungGian` coi cùng tên là cùng gian, ngược với `haiTen` (phải chốt một nghĩa); `haiTen` coi nhãn đồ đạc (LOA, SOFA) là tên phòng nên cách khối cứng cắt mất dải trước cửa;
  (5) tầng trên: hai nhà trùng tên xếp đối xứng A1 B1 B2 A2 có thể lấy nhầm; bản vẽ có bảng danh mục ghi lại tên mặt bằng thì không tự tìm; không đọc tên trong block lồng, xref, chữ VNI;
  (6) chữ S trong block chưa đọc; ban công có chữ S bị báo; buồng thang tên "CAU THANG"; `can_soat` trường học ra 458 dòng ô lưới vụn;
  (7) bản vẽ một block 298 × 1172 m (`test báo cháy.dwg`) chạy 70–90 giây, sát hoặc quá hạn gói 75 giây; nay cách cũ hết giờ thì lấy khối cứng (28 vùng) chứ không mất hết vùng nữa; muốn so được hai cách phải làm cách cũ nhanh hơn;
  (8) XONG 24/12 tối (tài liệu đã nhắc `Doicach`, `Them`, dấu soát, `"hop_tren": false`, các tệp mới); còn `20_Tinh_PCCC/…/QuetBanVe20.cs` (~4747, phiên khác) đọc cả chữ của dấu soát;
  (9) bốn ca `chay_thu.ps1` hỏng từ trước 24/12, đáp án chưa ai soát lại: khung 7 (máy 117 vùng / 2086,71, ca chờ 115 / 2077,99); khung 6 SPRINKLER (111 / 6472,64 hoặc 110 / 6085,75 tuỳ khối cứng có kịp 30 giây, ca chờ 109 / 6069,33); hai ca nhà phố đã xong 24/12 tối (hỏng vì bản vẽ được sửa 02/12 14:43, không phải vì mã; đáp án lấy theo mẫu vẽ tay và bản duyệt);
  (10) block cửa lồng nhau hoặc block nhỏ chứa cả cánh cửa lẫn tên phòng: tên bị coi là nhãn cửa ở luật sảnh thang bộ (L6); số ranh sảnh – hành lang đếm cả ranh hành lang với hành lang;
  (11) (phần chữ BAN CÔNG / LÔ GIA: XONG 24/12 khuya) giếng trời không dấu X, không chữ kẹp giữa hai phòng vẫn có vùng (dải hẹp có chữ GIẾNG TRỜI, THÔNG TẦNG, HỘP KỸ THUẬT, GEN thì không); giếng rộng từ 2 m chỉ có chữ, không dấu X, cũng còn vùng;
  (12) phòng chữ L có nhánh hẹp chạy dọc tường ngoài: mất nhánh đó, chỉ in `bo_mat_hep`; bậc thang tô hatch, tường nhìn thẳng vào dãy bậc vẽ ô kín chưa được coi là thang;
  (13) Hưng Hoà tầng 1: dãy buồng nhỏ không chữ, không thiết bị vệ sinh vẫn có vùng (nay 9,76 m², trước 6,53);
  (14) nền đã có sẵn dây, ký hiệu báo cháy trên layer không phải `PCCC_*`: dây bị đọc như nét tường. Mặt bằng báo cháy tầng lửng Hoàng Văn Thụ (`hbc_k3lung`) vì vậy thiếu sảnh thang máy 2,86, ô X có thang và 5,5 m² của P.M01; trên mặt bằng kiến trúc sạch thì đủ. Tắt layer báo cháy cũ trước khi quét;
  (15) `MangBoTrong` chưa có ca thử cho mảng là ban công và cho lúc phép trừ vùng hỏng;
  (16) XONG 24/12 khuya, cả phòng không tên (ca W4Sanh 9,6 thành 5,6 m²); còn: phòng có tên mà sau thang còn một phần nhà dài hơn 0,65 bề ngang thì vế thang thứ hai vẫn nằm trong vùng (phải tách phòng làm hai);
  (17) hành lang quanh lỗ thông tầng mà các phòng chỉ vào bằng cửa lùa bị coi là lô gia, không vùng (có dòng in); lô gia có lan can ngoài trời vẽ từ 3 nét như khung kính thì còn vùng;
  (18) hành lang lát kín gạch vẽ từng ô kín: cách khối cứng mất hành lang, máy tự chọn vẫn đúng nhờ cách cũ; dấu X trên layer 0, ô 2,4 × 3,6 m có bậc chạm tường: cách khối cứng ra 5,4 m² thay vì 8,64;
  (19) phòng giặt có thêm chữ: ghi chú mở đầu bằng số, DT, FFL, COS, CỐT, CAO ĐỘ, TRẦN, GẠCH, LÁT, ỐP, SÀN, CỬA, CHỐNG THẤM, hoặc mã kiểu D3, DW1 thì vẫn là phòng giặt; chữ khác thì tính là tên phòng thứ hai, giữ vùng, có dấu soát. Tên viết liền số, tối đa ba chữ cái ("KHO1", "NGU1") chung mặt với chữ GIẶT bị coi là mã;
  (20) phòng máy bỏ mà chưa vẽ được ranh lên `PCCC_VUNG_BO`: `bo_khoang_thang`, `bo_duoi_lo`, `bo_vun`, `bo_ve_thang`, một phần `bo_tam_cap` (mã chỉ giữ toạ độ), và WC, giếng thang máy không in dòng `bo_*` nào; danh sách "Chỗ cần soát" không tự đọc lại sau `PCCC_RAI` gõ tay hoặc khi xoá dấu bằng tay (đổi tab hoặc đổi bản vẽ thì đọc lại); cách khối cứng bỏ sảnh thang bộ tầng 1 Hoàng Văn Thụ (28400,59200 của `TESTVUNGBCHAY.dwg`) đúng luật L6 mà không in dòng nào;
  (21) bản vẽ mm gần trống, chỉ có hai thiết bị cách nhau 1 m: cả bản vẽ dài dưới 2 m nên plugin đoán là mét và đổi `INSUNITS` 4 thành 6 (thấy khi chạy `thu_gui.ps1`, có từ trước);
  (22) ĐANG LÀM 25/12: quét MỘT khung lớn trùm nhiều mặt bằng (cách kéo cửa sổ thường dùng trong AutoCAD). Thử 12 nhà bằng bản vừa cài: mỗi mặt bằng một khung thì ra như quét riêng (trừ hai chỗ phải xem hình), một khung lớn thì chỉ `lv_12` đúng. Ba nguyên nhân: khung tên, bảng ghi chú giữa hai tờ thành vùng và làm hỏng luật chọn cách; không đọc tầng ngay trên; `demU` không đếm chữ SẢNH nằm ngoài vùng (b2 tầng 1 mất sảnh đón + hành lang 117 m²).
       **26/12 04:55: hết hai vòng sửa, DỪNG chờ người dùng trả lời một câu: cho sửa thêm một vòng, hay dùng bản này luôn.** Mã `C:\TKPCCC_THU\moc_T3\gop14\src` (gốc so `067f931`), chưa commit. Quét từng mặt bằng: 46 / 46 y bản đang cài. Một khung lớn: đúng 17 / 23, bản đang cài 8 / 23.
       Soát lần cuối ra sáu lỗi CHẶN, người thứ tư thử bác: cả sáu đúng thật, chỉ gặp trên hình tự vẽ (chữ của 11 bản vẽ thật không có câu "XEM MẶT BẰNG TẦNG"). Ba lỗi tệ hơn bản đang cài: (A1) quét MỘT tầng, phòng có ghi chú "XEM MẶT BẰNG TẦNG 2" thì mất phòng; (A2) khung lớn, xưởng có tên hình ghi bên trong thì mất, không báo; (C1) tầng trên vách chỉ tô hatch thì phòng tầng dưới bị cắt vụn. Ba lỗi kia (nhà phụ, nhà bảo vệ, tum nhỏ dưới 20 % mặt bằng lớn nhất) bản đang cài cũng mất phòng nhưng có in toạ độ, bản mới im lặng.
       Cách sửa cả sáu đã dựng thử: cây `gop14\soat3\bac\thu`, DLL `gop14\dll_b`, nhóm ca `kl` 45 đạt, khung lớn vẫn 17 / 23, 46 mặt bằng đang đo (`gop14\log\do14b.txt`). Từng lỗi: `gop14\log\soat3_bac.json`.
       VIỆC KẾ của (22) khi người dùng đồng ý sửa thêm: `cad-lap-trinh` làm theo `gop14\DE_SUA3.md` trên nền `soat3\bac\thu` cộng `va_bang.py`; đo lại một lần (`do14.sh`, `to_do.py`, `to_la.py`); một `cad-review` mới; `ghep_d14.py` (12 tệp); cả bộ thử `bo14b.sh`; `ghi_so_d14.py ghi`; commit; cài bản chép; `gui_khung.ps1` quét thử trong AutoCAD thật (người dùng cho phép, tự bấm Allow / Yes). Tạm: mỗi mặt bằng một khung. Đọc tiếp `gop14\SO_TAY.md`;
  (23) quét RIÊNG tầng có miếng sàn (không quét tầng dưới): thang giữa sảnh vẫn bị khoét, vì máy không biết khoang bên dưới; quét cùng tầng dưới thì đúng;
  (24) khoang thông tầng, hình hiếm: thang chỉ nằm TRONG ô dấu X mà tầng trên vẽ thang đi tiếp thì vẫn trọn ô, chưa trừ thang; tầng trên có một thang KHÁC đứng trên sàn che khoang thì tầng dưới vẫn trừ thang; giếng thang máy hay hộp kỹ thuật nằm giữa ô X lớn bị khoang phủ luôn; dấu X nét LIỀN vẽ lố ≥ 0,1 m vào tường thì không nhận là ô X; lỗ thông từ ba tầng trở lên, tầng đáy chưa thử; ép cách cũ: thang chữ U dọc cạnh ô thành vùng riêng;
  (25) chọn cách theo tầng: một khung có hai khối cùng số tầng thì chung một cách; `cach_tang` in số thô (TRỆT là "tầng 0.9", MÁI là "tầng 1000"); chưa có ca thử cho trường hợp cách chính là cách cũ mà một tầng lấy khối cứng (người soát đã chạy tay, đúng);
  (26) nhận dạng thang: chữ CẦU THANG, SẢNH THANG, THANG THOÁT HIỂM chưa nằm trong `KHU_KHONG_BAO` (buồng có chữ đó chỉ nhận theo hình); `ThangRoi` có thể nhận lam, sọc song song cách đều 0,2–0,4 m là bậc (đọc mã, chưa chạy).
  (27) đối tượng AutoCAD tạo tạm còn để .NET tự dọn, tức vẫn còn đường sập: `Color` đọc ra hoặc tạo tạm ở `NhanVung.cs` 227, 232, `Block.cs`, `BangMb.cs`, `DayBc.cs`, `KhungCad.cs`, `MauSoDo.cs`, `QuetMangOng.cs`; `GetSplitCurves(new DoubleCollection(...))` ở `KienTruc.cs` 150; bản sao trong `moi` ở `MauSoDo.cs` (~373) khi ném lỗi trước `AppendEntity`; `HinhBac`, `ChuDam`, `TT_DocHinh` ném lỗi giữa vòng lặp thì sót phần tử đang xử lý (sửa gọn: `foreach (DBObject x in con) using (x) {...}`). Phép canh không thấy `Color`, `GetSplitCurves`, `CreateFromCurves`, và chưa quét 06, 08, 11 (muốn quét 06 thì tách `Spec.cs` 391 thành hai `using` trước);
  (28) XONG 26/12: vách kính có đố khung là ranh của vùng. Hội trường Hoàng Gia tầng 2 hết tràn ra ban công (524,1 thành 407,7 m²). Luật: `luat_hien_hanh.md`, dòng "Vách kính là ranh của vùng"; mã `ToiHetDo`, `RanhKinh`, vòng dựng lại trong `DungNenKhoi` (`KhoiCung.cs`), `boDung`, `nuot`, dòng `can_soat` lan can kính (`Rai.cs`); ca thử nhóm "Vach kinh" trong `chay_thu.ps1`.
       Kiểm: 46 mặt bằng thật, 46 y nguyên số vùng và m²; cả bộ 867 đạt, 2 LOI cũ (khung 7; khung 6 SPRINKLER); `npm test` 68 đạt; `pytest` 93 đạt, 5 hỏng không do mốc này (4 vì máy thiếu `openpyxl`, 1 vì ba đường dẫn chết trong skill `tkpccc-hsnt` và `tkpccc-pdf-scan-cad`). Đã cài vào bản AutoCAD tự nạp 26/12 08:13 (`69d4bc7`); quét thử trong AutoCAD thật tầng 2 Hoàng Gia: 10 vùng / 543,6 m², hội trường 407,74, 15 giây (`gop14\gui_khung.ps1 cai b5_t2`). Ba cách đã thử rồi bỏ, đừng làm lại: tấm kính thành KHỐI tường (che góc phòng, máy bắc cầu 9 m chém đôi phòng); bắt buộc thấy tấm kính hai nét (mất vách kính ba nét); bắt buộc dải nối tới tường hoặc cột (không chữa được phòng kính dựng giữa bốn cột). Hình thử, số đo: `C:\TKPCCC_THU\moc_T3\gop15` (`DE_SUA15d.md`, `soat\d\hinh_d.py`, `soat\bac_v`, `soat\bac_r`);
  (29) quét MỘT tầng mà cửa sổ trùm cả khung tên: bản đang cài ra 1–8 vùng rác ở 6 / 7 tờ. Đề bài: `C:\TKPCCC_THU\moc_T3\gop16\DE_BAI.md`, làm sau (22);
  (30) còn lại của khung lớn, chưa sửa trong (22): trùm trọn tờ giấy thì Hoàng Anh 2, karaoke SV mỗi nhà một tầng chọn cách khác quét riêng; chợ Tân Tường Khang: tên tầng 2 nằm ngoài khung quét 2,8 m thì không chia, không báo; `b0_01` mười ô bảng kê thành phòng (đã có `gop14\va_bang.py`); `hbc_k3` quét chung khác quét riêng; gõ tay ở năm tầng Hoàng Gia lấy ít hơn spec 4 đối tượng và thừa một vùng 155,5 m² tầng 4; hai mặt bằng cách nhau dưới 3 m gộp một cụm; tên gõ mã VNI, "MẶT BẰNG LỬNG" không có chữ TẦNG, tên chỉ nằm trong khung tên: không ghép được tầng; khoảng trống giữa hai mặt bằng cùng hàng bị khối cứng coi là phòng;
  (31) lẻ, thấy khi làm (22): hai vùng 8,96 và 2,10 m² cạnh thang tầng 2 karaoke SV (nên cho người dùng xem); vùng đổi theo khung rộng hay hẹp ở tầng 5 Hoàng Gia; chữ "S = .." đứng riêng trong block chưa đọc; `demU` bỏ qua chữ SẢNH; `TuDongHk.cs` 602 theo luật giờ của spec dù gõ tay; ép cách `khoi` / `cu` thì nhật ký in hai lần.
  (32) vách kính, còn hở sau (28), không xấu hơn trước trừ điểm (b): (a) chưa thành ranh: kính một nét, hai nét trơn không đố, khung mà mọi khe giữa hai nét dưới 50 mm (0, 45, 55, 100); (b) món ba nét mỏng dưới 0,2 m (hộp rèm, máng đèn, kệ) chắn hết một ô mở giữa tường và cột thì chẻ đôi phòng, vì hình học trùng vách kính ba nét; (c) hành lang vòng quanh cụm phòng TOÀN KÍNH ra một vùng vòng, chưa cắt tại góc như quanh phòng gạch. Đã thử tính dải kính vào cụm rồi bỏ: văn phòng quanh phòng họp kính bị chém năm mảnh, hành lang có tấm kính gắn tường mất 18,9 m² (`soat\v\hinh_v.py`, hình OF1c, FI1); (d) giếng trời, ô thông tầng quây lan can kính tựa tường: khối cứng tách thêm một vùng nhỏ (6,25; 8,41 m² trên hình tự vẽ), không dấu soát; máy tự chọn giữ một vùng, có dấu; (e) vách kính có cửa ở giữa, xoay 30 độ: không tách hai phòng; (f) hai tên phòng chung một vùng ở cách cũ trong khi khối cứng đã tách: máy tự chọn vẫn lấy cách cũ, có dấu soát; (g) ban công, hành lang bên có lan can kính vẽ như vách kính thì thành vùng, chỉ có dòng `can_soat`; ô có chữ SÂN PHƠI, CỤC NÓNG hoặc nằm trong hàng rào kín thì không có cả dòng đó; phòng thật hẹp tới 3 m, mặt ngoài kính, nhãn P201 bị nhắc nhầm;
  (33) phòng chỉ ghi số (201, P201) thông với ban công (kính vẽ một nét): bỏ trọn phòng, chỉ in `bo_ban_cong`; có chữ VÁCH trong ô thì có `can_soat`, không có thì không;
  (34) kệ nhiều nét sau vách lửng thông với phòng bị nhận là buồng thang (mất 26,6 m² trên hình tự vẽ, có dấu soát); phòng để trống hẳn vẫn bị tính điểm khi chọn cách dù đó là buồng thang;
  (35) nhóm ca "Vach kinh" chưa canh: `CauMo` / `CauDai` của dải kính, giới hạn bề dày trong `ToiHetDo`, luật một nửa trong `nuot`;
  (36) XONG 26/12, vách kính đợt hai. Năm chỗ hở của (28) đã sửa: (a) ba, bốn cửa hàng sau mặt tiền kính, vách kính trong nhà khối cứng chưa nhận: ranh vách mỏng giữa hai phòng có tên riêng bị gộp mất thì tính điểm (`gopKinh`, `NganMong` trong `Rai.cs`); vách lửng, bậc, chữ tên không tính, đúng luật 30/11; (b) cửa lùa giữa hai ô kính cố định là ranh khi cánh vẽ hai mặt và các cánh che hết khoảng (`RanhKinh`): phòng ngủ 34 về 28, phòng khách 42,75 về 34,2, hội trường 145,2 về 120 m²; (c) khoang thang đo lại sau khi bỏ dải kính; (d) khoang thang dưới thông tầng, buồng có chữ THANG BỘ được trừ khi so m² hai cách (`MatKhoang`, `boDung`), tác dụng cả ở bản vẽ không có kính; (e) khung hai lớp kính (0, 10, 90, 100), đố sâu 200 xen giữa các đố 100 vẫn giữ ranh.
       Kiểm: 46 mặt bằng thật: 44 y nguyên, hai khung trường học quá giờ lúc máy bận nên mất sảnh, như bản đang cài (nợ 37); bản ngay trước lần vá cuối, đo lúc máy rảnh, y nguyên cả 46; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; `thu_mcp` 17 đạt, bộ tính toán 416 đạt; cả bộ 883 đạt, 2 LOI cũ (khung 7; khung 6 SPRINKLER). Kiểm chéo lượt cuối (hai người soát, một người bác bỏ, 234 hình): không lỗi chặn, còn nợ (40)–(42). Hình thử: `C:\TKPCCC_THU\moc_T3\gop17\soat`, `gop15\soat\e3`.
  (37) XONG 26/12, mặt bằng rất lớn quá giờ (trường học, khung 286 × 128 m, 2.588 đối tượng): khối cứng từ 30–36 giây còn 20–22 giây, đo lúc máy chậm hơn bình thường; sảnh 387 m² có lại ở cả hai khung. Tra khối theo ô lưới thay vì quét cả danh sách (`NenKhoi.KhoiO`), mỗi cầu đo có cửa một lần (`CauCoCua`), phép đo nào tới lượt mới tính (`HopDac.cs`); luật nhận vùng không đổi. Vẫn quá hạn thì bản vẽ có một vòng tròn gần góc trên trái và dòng đầu `can_soat` "chưa so được hai cách, quét từng tầng". Đừng làm lại: dùng chung `ThuNet` cho hai cách (danh sách nét bị sửa sau khi thu, và khối cứng chạy trước nên không bớt được hạn 30 giây). Còn lại: máy chậm thêm khoảng 1,4 lần nữa thì vẫn quá hạn; mã sau này thay khối tại chỗ sau `ThangMatCat` mà số khối không đổi thì `KhoiO` đọc chỉ mục cũ.
       Kiểm: 46 mặt bằng thật: 46 y nguyên, đo lúc máy bận; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; cả bộ 890 đạt, 2 LOI cũ (khung 7; khung 6 SPRINKLER). Lượt cả bộ ra 889 đạt, 3 LOI: LOI thứ ba là ca No 37 quên bỏ biến `TKPCCC_RAI_MOT_BUOC`; sửa ca, chạy lại riêng đúng điều kiện cả bộ thì đạt. `thu_mcp` 17 đạt, `thu_cad_tinh` 416 đạt. Kiểm chéo (hai người soát, một người bác bỏ, khoảng 310 hình): không lỗi chặn, ba chỗ nên sửa đã sửa trong một vòng và đo lại đúng. Hình thử: `C:\TKPCCC_THU\moc_T3\gop18\soat`;
  (38) vách kính, còn hở sau (36), không xấu hơn bản cài sáng 26/12: (a) chưa có ranh: cửa lùa một cánh vẽ đúng bằng khoảng giữa, cánh vẽ một nét, cửa lùa nằm giữa ô kính và tường; dãy từ bảy cửa hàng sau một mặt kính vẫn gộp (điều "m² lớn hơn 10 %" xét trước); (b) ban công, hành lang bên không ghi chữ, ngăn bằng cửa lùa thì phòng đã đúng nhưng chính ban công đó thành vùng riêng, không dấu soát: người dùng xoá tay; (c) ba văn phòng vách kính vẽ kiểu khung liền khối cứng chưa nhận vẫn ra một vùng 214 m²; (d) phòng lấy theo cách cũ bị cắt ở hàng cột: 35,15 thay vì 39,1 m²; (e) sảnh hai chữ tên có khe lún vẽ hai nét cách 30 mm chạy suốt thì bị chia, có dấu soát; bản cài sáng 26/12 không chia; (f) LỖI CŨ, không dấu soát, trái luật "không chia ở vách lửng, bậc": vách gạch lửng chạm hẳn mặt kính, chừa lỗ 3,6 m (70,8 + 53,3 thay vì một vùng) và bậc có mũi 30 mm (71,5 + 50,7); (g) LỖI CŨ, không dấu soát: quầy có mặt đá nhô 50 mm bị chia đôi (77 + 47,9 thay vì 126 m²); nhô 12–30 mm thì đúng; (h) nhà phố có chữ BẾP nằm ngoài mặt khoang thang: vùng mất khoang đó (32,5 thay vì 46,85 m²), có dấu soát; (i) hành lang trong nhà nằm giữa mặt kính ngoài và vách kính có cửa lùa: phòng tách đúng nhưng hành lang không vùng, vì bị coi là mái che (có dấu soát) hoặc ô hẹp 1,0–1,2 m (chỉ có ranh xám); (k) LỖI CŨ, không dấu soát: mặt kính mà mọi đố đều sâu từ 200 mm, nhô hai phía: ban công lọt vào phòng (60,8 thay vì 48 m²). Hướng: `ToiHetDo` (`KhoiCung.cs`) kéo dải tới mép ngoài đố nhưng giữ bề dày của nét kính;
  (39) nhà 72 × 12 m kính cả hai mặt dài: khối cứng ra 0 vùng, máy tự lấy cách cũ (30 và 120 phòng), cả bản trước lẫn bản mới; chỉ thấy trên hình tự vẽ, chưa tìm nguyên nhân;
  (40) XONG 26/12: trong khoang thang dưới thông tầng, tên ngắn, tên có số thứ tự kèm dấu ngăn ("ĂN", "PK", "PN1", "2. BẾP") là tên phòng (`LaTenKhoang`), khoang được giữ; LÊN, XUỐNG, CẦU THANG, số bậc, cao độ, mã cửa, "21 CỔ BẬC", "2 BẾP" (không dấu ngăn) thì không;
  (41) XONG 26/12: sảnh thang máy mở thẳng ra hành lang thuộc hành lang (62,6 thay vì 41,6 m²). Khi so m² hai cách chỉ trừ (`LaChoBoDung`): giếng thang máy, buồng có nét bậc, khu ghi THANG BỘ mà không thấy nét bậc rời, sảnh thang máy sau vách kính. Hai cách khác nhau về khu thang, sảnh thang máy thì luôn có một dấu soát;
  (42) nhỏ, gặp thì làm: (a) hiên có lan can, khi khối cứng thắng thì thành vùng riêng 7,14 m² mà không có dấu soát; (b) xong 26/12; (c) đầu phun: khoang thang dưới thông tầng không tên nay cũng không vùng như báo cháy, cần người dùng chốt có áp cho sprinkler không; (d) chưa đo cửa đi khuôn kép sâu 200 có ô kính bên;
  (43) khu thang, sảnh thang máy, lỗi lộ ra khi soát (37), (40), (41). (a), (b) XONG 26/12, mốc gop19: mặt từ 60 m² trở xuống có khu thang hở mà là hành lang (chữ HÀNH LANG, hoặc cửa mở vào từ 3 phòng khác nhau: có nét bậc, hay trên 30 m² mà không ghi THANG BỘ) thì giữ, chỉ khoét bậc (53,26 m² thay vì mất trọn), luôn có dấu soát "hành lang có khu thang"; mặt chỉ ghi THANG MÁY mà kề ô dấu X, không chứa X, là sảnh, không phải giếng (62,6 thay vì 41,6 m²). Buồng thang có cửa, buồng đệm, WC vẫn bỏ như cũ.
       Kiểm: 46 mặt bằng thật y nguyên; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; cả bộ 895 đạt, 2 LOI cũ (khung 7; khung 6 SPRINKLER). `thu_mcp` 17 đạt, `thu_cad_tinh` 416 đạt. Kiểm chéo hai lượt (năm người, khoảng 460 hình): không lỗi chặn. Trên 532 hình chấm được, bản này đúng 361, bản trước đúng 270; 16 hình bản trước đúng mà nay sai (chữ HÀNH LANG lọt vào buồng thang) đều có dấu soát. Hình thử: `C:\TKPCCC_THU\moc_T3\gop19\soat`.
       (c), (d), (m), (n), (p) XONG 26/12, mốc gop20: sảnh thang máy thông ra hành lang qua ô mở không cửa, không kính thì nhập vào hành lang, rộng bao nhiêu cũng nhập, kể cả nhà có mặt kính (71 thay vì 50 m²), luôn có dấu soát; làm sau mọi phép lọc nên hành lang bên vẫn không vùng; WC nhỏ cũng đếm là phòng (sảnh thang nhà ống hai phòng một WC không còn mất); buồng thang mở sang hành lang có chữ mà chưa tới ba phòng khác thì bỏ, có dấu soát; mặt có chữ SẢNH, TIẾP TÂN và thang hở thì giữ dù chỉ hai phòng kề, chỉ trừ bậc (nhà phố trước mất cả sảnh 14,76 m², không dấu); sảnh thang máy ghi HIỆN HỮU không nhập; quét riêng một tầng thì dấu soát không còn rơi sang tầng trên; P.KT NƯỚC của hb_2: bản duyệt không đặt đầu báo ở đó, chờ người dùng quyết có bỏ theo tên không.
       Kiểm gop20: 46 mặt bằng thật y nguyên; cổng vùng duyệt DAT 5, LOI 0, chụp GIU 7, DOI 5 như trước; cả bộ 905 đạt, 2 LOI cũ. `thu_mcp` 17 đạt, `thu_cad_tinh` 416 đạt. Kiểm chéo hai lượt (năm người, khoảng 95 hình mới): lượt 1 ra hai lỗi chặn (mất cả hành lang), đã sửa; lượt 2 không còn lỗi chặn. Trên 576 hình cũ chấm được, bản này đúng 399, bản trước 379; bốn hình bản trước đúng mà nay sai (cửa cuốn ở miệng sảnh, WC nhỏ cạnh buồng thang) đều có dấu soát, ghi nợ (q), (s). Hình thử: `C:\TKPCCC_THU\moc_T3\gop20\soat`. CHƯA có bản vẽ thật nào chạm tới các luật này.
       CÒN: (e) ghi chú không có số trong khoang thang ("TỦ ĐIỆN", "CỔ BẬC", "TAY VỊN", "CHIẾU NGHỈ", LÊN gõ mã VNI, TCVN3) bị coi là tên phòng nên vùng đè khoang thang, không dấu soát; "CẤP CỨU", "THANG + KHO" thì ngược lại, có dấu soát; (f) cách cũ chỉ khoét một trong hai vế nét rời khi cạnh thang còn sàn trống (57 thay vì 53,2 m²), có dấu soát. Hình `gop18\soat\x2`, `x3`, `s2`; (g) luật `sanh` (21/11, "≤ 2 cửa") cũng đếm cửa phòng bên nên buồng đệm không chữ, cửa hai phòng bên sát góc, ra vùng 20 m² (`gop19\soat\ve_d.py` sm-5-dxk); (h) hành lang chữ L có khu thang tách riêng ra 34,8 m² (đúng 39,93 / 43,06); chiếu nghỉ sau bậc vẽ ô kín mất, không dấu soát (`gop19\BAO_CAO1.md`); (i) hành lang từ 60 m² trở xuống có khu thang hở vẫn mất, không dấu soát, khi không ghi HÀNH LANG mà: bậc vẽ ô kín và khu thang ghi THANG BỘ; chỉ có hai phòng (ghi SẢNH thì từ gop20 đã giữ; LỐI ĐI, H.LANG, CORRIDOR vẫn không cứu được); ô cửa để trống hoặc nét ngưỡng trên layer TUONG chạy ngang ô cửa (`gop19\log\soat19_x2.md`); (k) chữ có HÀNH LANG lọt vào buồng thang một cửa ("CỬA RA HÀNH LANG") thì buồng thang có vùng, có dấu soát; kho gầm thang, buồng thang ghi "CẦU THANG" hoặc không chữ có vùng, không dấu (`gop19\log\soat19_x1.md`); (l) CHƯA CÓ BẢN VẼ THẬT nào trong 46 mặt bằng có hành lang nhỏ kèm khu thang hở: luật này mới đúng trên hình thử; (q) miệng sảnh thang máy có cửa cuốn vẽ hai nét khuất: sảnh bị nhập vào hành lang (70,6 thay vì 50 m²), dấu soát nói "có cửa ngăn thì trừ ra"; coi mọi cặp nét khuất là cửa thì hỏng miệng trống có dầm phía trên, cần bản vẽ thật có cửa cuốn; (r) sảnh có cả thang máy lẫn thang bộ hở, sảnh ghi LIFT LOBBY cạnh giếng chỉ ghi chữ: mất, không dấu soát; (s) hành lang không ghi chữ, WC nhỏ làm phòng thứ ba: buồng thang có cửa được giữ nhầm 13 m², có dấu soát; (t) sân trong tường rào kín thành vùng (280–630 m²), không dấu nào nói về sân; (u) có cột giữa miệng sảnh, hay hành lang chữ U ôm sảnh: chưa ghép được, có dấu soát; (x) khung cửa chỉ dày nửa tường ngăn thì vùng lấn 0,1 m vào tường ngăn (`gop20\log\soat20b_r.md` R-5) (`gop20\log\soat20_bac.md`, `BAO_CAO2.md`).
  (44) nhà ở xã hội (hb_2), chấm theo bản báo cháy đã duyệt (tầng 1: 78 đầu, tầng 2: 84 đầu; đáp án `hb_T1`, `hb_T2` trong `duyet/dau_duyet.json`). XONG 26/12, mốc gop21: gian rác cạnh hành lang (hẹp, không chữ, có cửa có cánh) là vùng riêng, có dấu soát; chiếu nghỉ bị mép tay vịn vẽ sát bậc đầu cắt rời khỏi buồng thang nay bỏ ở mức mặt, có dấu soát (không xoá nét nào nên vách kho gầm thang còn nguyên); hốc trước cửa căn hộ nhập vào hành lang chữ L; hốc có bậc thang, thiết bị WC, lan can lô gia thì không nhập, kể cả hành lang thẳng (trước đó đầu báo rơi giữa bậc); lối vào, ngách trong căn hộ mà cách cũ bỏ vì hẹp nay lấy theo khối cứng (`ghep_cum` "vì thiếu … m² cùng phòng"); đọc số m² ghi kèm tên phòng ("P. Hội đồng" / "139m2") để chọn cách, phần thêm là thang, WC, ban công thì không đổi và còn dấu soát.
       Số đo: tầng 2 quét riêng SÓT 2 ⇒ 1, THỪA 5 ⇒ 3; tầng 1 SÓT 0, THỪA 3 như cũ; quét chung hai tầng SÓT 4 ⇒ 2, THỪA 5 như cũ (hai đầu còn sót ở hai gian rác: lượt đó máy lấy cách cũ nên gian rác chưa có vùng, gian ngoài có dấu soát, gian trong không); trường học P. Sinh hoạt đoàn 53,72 ⇒ 68,93 (nhãn 68,25), P. Hội đồng 108,12 ⇒ 138,55 (nhãn 139).
       Kiểm: 46 mặt bằng thật 43 y nguyên, ba khung đổi đúng chỗ cần sửa (hb_1, hb_2, hb_3), hai khung nhà phố bớt một dòng soát thừa; cổng vùng DAT 5 LOI 0, GIU 7 DOI 5 như bản trước; cả bộ 969 đạt, 2 LOI cũ. Ba lượt soát, mỗi lượt hai người, thêm một lượt đọc nhanh phần vá cuối: không còn lỗi chặn. Hình thử: `C:\TKPCCC_THU\moc_T3\gop21\{x,y}\soat`, `gop21\soat2`, `soat3`, chạy lại bằng `hinh_3.sh`, chấm bằng `cham3.py`.
       CÒN: (a) gian rác phía trong 2,17 m², rộng 0,8 m (dưới ngưỡng 0,9 m) chưa có vùng, có dấu soát khi quét riêng tầng; (b) dải 0,71 x 2,6 m dưới hộp gen trong phòng ngủ TM-02: phòng thiếu 1,8 m², KHÔNG dấu soát (sửa ở cách cũ thì mất cả phòng khi dải có chữ LÔ GIA, đã rút); (c) XONG 27/12, mốc gop23: hành lang thẳng có lô gia mở kề bên giữ vùng, có dấu soát (`NoHanhLangBen`); (d) XONG 27/12, mốc gop23: phòng có thang cạnh vách lửng, vùng đã trừ bậc (`TruThangVach`), không trừ được thì có dấu soát; (e) tay vịn giữa vẽ hai nét cách 50 mm cắt đôi buồng thang, nửa buồng thành vùng, không dấu; (f) sảnh thang máy có thùng rác, chậu cây mất khỏi hành lang, không dấu; (g) ban công chung lan can hai nét 100 mm trên bản vẽ tường không hatch thành vùng (có dấu nhắc ban công); ban công không chữ sau cửa cánh có vùng, không dấu; (h) lô gia 0,7 m trong căn dựng lại bằng vách hai nét: phòng ngủ mất vùng khi có chữ LÔ GIA, không dấu; (i) "DT 144m2", "(144m2)", số m² nằm trên tên phòng chưa đọc; cánh cửa lùa vẽ trên layer không có chữ CUA chưa nhận ra nên ô nhỏ sau nó bị gộp khi nhãn m² khớp cả khu, ô mở không cửa cũng gộp theo nhãn (kể cả WC không chữ mà máy không nhận ra thiết bị): gộp từ hai vùng thì có dấu soát "đã gộp theo số m²", phần thêm trước đó chưa có vùng nào (16 ⇒ 20 m²) thì KHÔNG dấu; (k) danh sách `can_soat` chỉ in, chỉ vẽ 30 dòng đầu; (l) hộp gen dấu X mặt trước một nét bị nhập vào hành lang; hành lang vòng quanh lõi bị cắt bốn mảnh; hốc hành lang tường panel hai nét 75 mm tách vùng riêng ở cách khối cứng; buồng đệm trước thang rộng 1,8 m vẫn là vùng 4,86 m²; (m) vùng thừa còn lại ở nhà ở xã hội: hai ô 3,0 m² @812214,-141430 và @809514,-115630, ô 3,6 m² @864064,-227448, ba phòng kỹ thuật nước (chờ người dùng); (n) XONG 27/12, mốc gop22: hành lang nối hành lang qua chỗ không cửa, không tường, không nét vẽ là MỘT vùng, miệng rộng hay lệch mép cũng vậy (người dùng 22/12). Quét riêng tầng 2: 47,74 + 118,34 + 30,36 ⇒ 196,43 m². Máy nhớ miệng nối ở bước lọc mặt (`MiengHanhLang`), chỉ hợp hai vùng sau khi đã lọc và chọn cách xong (`HopHanhLang`), nên mỗi vùng mới là vùng của bản trước hoặc hợp của các vùng đó, không vùng nào mất. Dòng in: `gop_hanh_lang=`. Kiểm: 46 mặt bằng y nguyên từng vùng (đo bằng bản ngay trước chỗ vá quét lại; chỗ đó chỉ chạy khi bản vẽ đã có `PCCC_VUNG`); 17 khung có bản duyệt chỉ tầng 2 nhà ở xã hội đổi (64 ⇒ 62 vùng), sót 4, thừa 12, hở 0 như trước; cổng vùng 5/5 đạt; cả bộ 1000 đạt, 2 LOI cũ. Bốn lượt soát, mỗi lượt hai người độc lập: 3, 4, 0, 0 lỗi chặn; chỗ vá sau lượt cuối kiểm bằng 8 ca thử có bản đối chứng đỏ và 19 ca quét lại trên tầng thật, chưa có người thứ hai đọc. Công cụ kiểm: `C:\TKPCCC_THU\moc_T3\gop22\kiem_hop.py`.
       Còn có thể tách khi: máy lấy cách cũ cho mặt bằng đó (phép hợp mới không chạy, cách cũ gộp theo luật riêng: quét chung hai tầng vẫn ra một vùng 196,5); bấm điểm từng phòng; nhánh dưới ba cửa mà không có chữ HÀNH LANG; hành lang không có chữ HÀNH LANG mà có ghi chú HỘP CỨU HỎA, TỦ ĐIỆN, EXIT; hai nhánh khép vòng quanh một cột (vòng quanh khối phòng nay là một vùng chữ C, miệng cuối còn hở dải 0,2 m); hành lang đang chia khoang dầm; nét trục vẽ nét liền ngang miệng; toạ độ lệch dưới 0,5 mm làm phép hợp của AutoCAD bỏ mặt (nhà ở xã hội tầng 1 ép khối cứng: 103,67 + 26,13 ⇒ 131,15, còn hai nhánh 9,3 và 9,55 m²; cách thử `gop22\soat2\that\va_p3.py` có tác dụng phụ, làm mốc riêng).
       Tên SẢNH, KHU CHỜ, P.101 ghi bằng thuộc tính block: hết hợp nhầm từ mốc gop23 (27/12, `GomChuThuoc`). Còn HỢP NHẦM, không dấu soát: nét liền dài hơn mười lần bề rộng miệng có thể không được coi là vật chắn; miệng có cột đứng giữa.
       Quét lại khi layer vùng đang tắt: khúc hành lang đã có vùng vẽ sẵn phủ quá nửa thì không vẽ chồng, khúc chưa có vẫn vẽ (người dùng cắt bỏ quá nửa một nhánh thì nhánh đó được vẽ lại). Quét lại mà đổi sang cách cũ thì vẫn vẽ chồng như trước. Bản vẽ còn vùng của bản cũ (ba khúc) thì giữ ba khúc: xoá vùng hành lang cũ rồi quét lại mới ra một vùng.
       Chưa có ca thử: cách cũ quá giờ, khoang dầm, sai số nối 1e-6 m, ba bộ lọc coLo / conTach / sanhThang; khúc thò ngoài khung quét không hợp; quét lại bằng cách khác lần đầu (khối cứng rồi cách cũ) vẫn vẽ chồng; (o) chỗ nhỏ người soát nêu, chỉ có trên hình hay do đọc mã: chiếu nghỉ có hai cửa cánh vẫn là vùng, không dấu; cửa sổ mỏng nằm ngang đầu ranh hai mảnh bị đọc như cánh lùa nên không gộp theo m² (có dấu); lô gia dưới 2,5 m² mở thẳng ra hành lang chữ L vẫn bị nhập vào hành lang theo luật mảnh nhỏ (hình 1,8 x 1,2 m: 40,68 thay 38,52; bản trước cũng vậy, KHÔNG dấu), lan can vẽ từ bốn nét bị đọc là cửa sổ; dấu "ô cạnh thang máy mở ra hành lang" còn in cả khi ô đó đã thuộc hành lang.
       (p) XONG 27/12, mốc gop23: bốn chỗ sai không có dấu soát: 44 c, 44 d, tên phòng bằng thuộc tính block, và phòng khách sạn mất lối vào khi đối diện cửa có đầu tường (17,55 ⇒ 21,10 m², `NhapLoiVao`). Kiểm: 17 khung có bản duyệt y nguyên (sót 4, thừa 12, hở 0); 46 mặt bằng thật: 44 y nguyên, hai khung trường học cùng một phòng bớt 0,32 m² (dải ô mở 3,2 × 0,1 m trong vách); cổng vùng 5/5; 36 mặt bằng của 6 hồ sơ khác: vá sau lượt soát không đổi vùng nào; cả bộ 1076 đạt, 2 LOI cũ. Hai người soát độc lập trên bản ghép: một lỗi chặn trên hình tự vẽ (khoảng lõm ngoài nhà giữa hai phòng bị phủ, không dấu) hạ xuống vì 46 mặt bằng thật không có chỗ nào như vậy, đã thêm dấu soát; buồng thang và sân sau cạnh WC từng bị nhập vào phòng, đã sửa và có ca thử. Cả bộ chạy một lần: hai LOI mới là đáp số đổi có chủ ý (trường học 4900,35 ⇒ 4900,03 m²; ca chọn cách thêm một dòng soát), sửa đáp số rồi xét lại trên đúng kết quả đó. Cả bốn lỗi mới thấy trên hình tự vẽ, chưa gặp ở 46 mặt bằng thật. Thêm dấu soát "không tên, không cửa: ngoài nhà thì xoá" cho khoảng lõm ngoài nhà bị phủ.
       Còn, KHÔNG dấu soát: phòng chỉ ghi số ("201") hoặc không tên, dưới 20 m², sát WC, có đầu tường ở lối vào thì mất cả phòng; phòng ngủ chính trong căn hộ (cửa mở từ P.KHÁCH) vẫn thiếu lối vào; khúc hành lang không chữ sát WC bị bỏ; khu rửa tay cạnh một buồng WC mà không vẽ lavabo bị nhập vào phòng; lô gia không chữ mở vào lối vào bị nhập; ban công ở đầu hành lang nhập vào hành lang; hành lang một bên phòng, tường ngoài có băng cửa sổ vẽ trên layer 0 mất vùng; dải nối đầu cạnh sân lớn còn là vùng; nét gạch lát cách 300 sau vách lửng bị trừ như bậc thang.
       Còn, CÓ dấu soát: vách kéo tới tường sau thang, thang giữa phòng, vế hai của thang chữ L chưa trừ được bậc; nhà xoay 30 hoặc 45 độ, thang chữ U: khối cứng bỏ cả nửa phòng có thang; thẻ EXIT, DKT nằm trong nhánh hành lang không có chữ HÀNH LANG làm hai nhánh thôi hợp. Thêm từ lượt soát 27/12, KHÔNG dấu: lô gia chung mở suốt vào giữa hành lang khách sạn bị phủ 5,4 m²; hốc rửa tay có lavabo giữa hai WC mở ra hành lang bị nhập vào hành lang; phòng BẾP cuối nhà phố ghi tên bằng thuộc tính block mất cả phòng; sân sau không chữ, không dấu X cạnh bếp bị nhập vào bếp; hai vùng chồng nhau 0,48 m² ở dải ô mở (`NhapDaiMo`); lan can vẽ hai nét bị cộng hai lần nên ngưỡng 50 % thành 25 % (`NoHanhLangBen`); bản vẽ đơn vị mét: khối cứng chẻ một phòng họp làm hai; hành lang trong thông thẳng ra hành lang ngoài thì phủ cả hành lang ngoài; phòng giặt có thang hở kèm vách lửng: phần thang mất cả phòng; chữ mặc định của thuộc tính trong block thẻ (ATTDEF, từ 3 chữ cái) bị đọc như tên phòng. CÓ dấu: phòng khách sạn hai tầng có thang và vách lửng mất dải 4 m² trước và sau thang; dòng "vùng phủ bậc thang" có thể thừa khi bước sau đã bỏ vùng đó.
       (q) ĐÃ CÀI 27/12 05:17 (`4f90ee3`), quét thử AutoCAD thật: nhà ở xã hội tầng 2 y nguyên; Hoàng Gia tầng 2 lộ một chỗ sai cũ: vùng HỘI TRƯỜNG phủ cả buồng thang ST-C sau cửa EI60 (bản mới trừ được một vế, hai vế kia có dấu soát). Gốc: đoạn tường cạnh cửa dài 100 mm nên không thành đầu tường, còn ranh theo đường cửa (`DoanCua`, `KhoiCung.cs`) thì trượt sát mặt cột lệch 1,3 mm. Đã vá trên cây riêng `C:\TKPCCC_THU\moc_T3\gop24\d` (thử lại lệch 5 mm mỗi bên): hội trường 407,74 ⇒ 388,74 m², buồng thang trừ trọn; ca thử `CL` đỏ trên bản cũ. XONG 27/12, đã ghép cùng mốc gop24; bộ đo thường kỳ nay 49 mặt bằng (thêm hai tầng Hoàng Gia và hầm Karaoke SV).
       (r) XONG 27/12, mốc gop24: chấm máy trên 41 mặt bằng của 7 hồ sơ PCCC thật máy chưa từng thấy (510 đầu báo kỹ sư đặt; tệp ở `C:\TKPCCC_THU\moc_T3\gop24`, chỉ có trên máy này). Sót 79 ⇒ 33, vùng thừa 118 ⇒ 113; đầu báo sót mà không có dấu soát nào gần đó 64 ⇒ 16 (12 nằm trong một gian xưởng có dấu X, luật "Không rải"). 17 mặt bằng đã duyệt (714 đầu báo) sót 4, thừa 12 như cũ; cả bộ 1132 đạt, 2 LOI cũ. Đã sửa: ba mặt bằng không ra vùng nào vì một kích thước góc ẩn trong block cửa (`HopBao`); hành lang nhỏ trước thang, thang máy và khúc bị hộp kỹ thuật cắt (`ThemHanhLangNho`); phòng ngủ, phòng trọ, buồng bệnh cạnh WC và phòng chỉ ghi số (`phongRieng`, `KhuWcMoi`, `SoPhong`); ô dấu X vẽ lệch hoặc bằng polyline (`OXMat`); bể nước, hầm phân, sân sau, sân mái, ram dốc hai hatch (`LaTenBe`, `RamHatch`); chọn cách không tính sân và chỗ dưới ô X. Phòng có tên mà hở một chỗ: có dấu soát. Ba người soát đầu thấy 4 lỗi chặn, đã sửa hết và có ca thử đỏ trên bản trước vá; hai lượt soát phần vá sau đó không thấy lỗi chặn, chỗ còn lại ghi ở VIỆC KẾ (3b)
       Còn, KHÔNG dấu soát: phòng không tên hở ở mặt đứng kính; vùng ngoài trời của sân thượng, mái không chữ, không dấu X; hành lang bên có lan can xây; ram vẽ hatch có khe 200 mm; ô chỉ có chữ GIẾNG TRỜI, THÔNG TẦNG, HIÊN vẫn là vùng; buồng thang một vế cạnh KHO thành vùng; hành lang nhỏ có ô X nhỏ ở cuối mất cả hành lang; dấu X vẽ to hơn phòng làm phòng có cửa mất vùng; ram chữ V mà một cánh gần thẳng đứng do nhà xoay, chữ V hẹp trong dải rộng, hoặc hai vế ngược chiều vẫn là vùng; phòng 16 m² có 3 bậc cạnh WC mất vùng; khu rửa tay từ 6 m² mang số trần cạnh WC thành vùng; chữ số nhận nhầm hoặc bỏ sót (nhầm: 341, 1205, P=2200, PN10 của ống; sót: A101, 1.01, 110, 151 tới 199); nhãn KHU WC, PHÒNG WC, PH.WC, GV WC, HS NAM WC chưa phải chữ WC có tiền tố; mặt cạnh WC bỏ mà không dấu khi máy nhận nhầm đồ đạc là thiết bị WC; hai mặt bằng cách nhau 7 m thì khoảng trống ở giữa thành vùng và ô X tầng trên không chiếu xuống; ô X khớp đúng góc bỏ không dấu (gạch lát chéo khớp góc, gian xưởng 425 m²), buồng thang cạnh ô đó bị gộp theo; vùng chữ L 54,3 m² quanh máy phát ngoài sân.
       Còn, CÓ dấu soát: Hoàng Gia tầng 1 sảnh café 586,3 m² bị cầu 13 m cắt đôi; thang chữ U hở quanh thang máy ở khách sạn 12 tầng bị phủ trọn; chung cư tầng 4: khúc hành lang trước thang bộ hở mất vùng, hành lang thành hai mảnh; mái hiên hai cột 14 m² trước nhà văn phòng Quyết Thắng thành vùng khi quét trần phẳng (có từ trước mốc này); phòng trọ, phòng ngủ không tên cạnh WC ghi "WC" mà cửa vẽ cung rời thì bỏ; nhà mặt cong (hai phòng 77 m²). Ngoài nhận vùng: accoreconsole sập ngẫu nhiên giữa lượt đo (27/12 `acdb24.dll` 0xc0000409; các lượt khác cùng tầng đều chạy được; ép gom rác dày 3 vòng x 3 tầng với bản cũ và bản mới đều không sập lại), chưa rõ gốc, sập nữa thì bật lưu bản chụp bộ nhớ trước khi chạy. Danh sách đủ: `BAO_CAO.md` của từng nhánh, `gop24\c\LOAI_TRU.md`, `gop24\bvtk\GHI_CHU.md`.
       NGƯỜI DÙNG TRẢ LỜI 27/12 15:48 câu "Gian xưởng 425 m² có dấu X, phía trên là mái: có rải đầu báo không?": "Có rải". Đã ghi nguyên văn ở `phong_vung.md` 8a (6), `luat_hien_hanh.md`; mã XONG ở mốc gop26, mục (t).
       (s) XONG 27/12, mốc gop25 (tệp ở `C:\TKPCCC_THU\moc_T3\gop25`): layer tường tên "KIEN TRUC" không còn bị coi là layer trục (`BoKienTruc`; CẤU TRÚC vẫn bỏ như trục vì "DẦM CẦU TRỤC" bỏ dấu cũng ra chuỗi đó; riêng mốc trục vẫn khớp chữ TRUC, bỏ thì tiệc cưới tầng 2 mất khu soạn chia); bồn cầu bệ thuôn góc bo nhỏ nhận được theo hình (`VongThuon`), nhà vệ sinh trường học tầng 2, 3 hết vùng thừa; chọn cách không tính WC đã nhận đúng là "ít m² hơn", và WC cũng không tự làm một cách thắng (`wcBo`, `ChonKhoi`); bốn chỗ bỏ vùng im lặng ở mục (3b) cũ, phòng mất vùng chỉ vì hình giống thiết bị WC, phòng bỏ như sảnh thang máy mà không có chữ THANG, ô dấu X có cửa có cánh nay có dấu soát, chữ SÂN, MÁI CHE không còn báo "phòng hở", ba lời ngắn trên bản vẽ sửa đúng nghĩa. 41 mặt bằng hồ sơ thật 510 đầu báo: sót 33 như trước, vùng thừa 113 còn 106, hở 3; 17 bản duyệt 714 đầu báo: sót 4, thừa 12 như trước; 49 khung thường kỳ y nguyên; cổng vùng DAT 5 LOI 0, GIU 7 DOI 5 như trước (bản cuối đo lại đủ 41 khung và 2 khung bị ảnh hưởng; 64 khung còn lại và cổng vùng đo ở bản ngay trước, chỉ khác đúng một điều kiện về ô dấu X đã rút); cả bộ 1160 đạt, 2 LOI cũ. Ba lượt soát bác bỏ: lượt một 1 lỗi chặn, lượt hai 3 lỗi chặn, đều đã sửa hoặc rút; lượt ba không còn lỗi chặn.
       Còn, KHÔNG dấu soát, có từ trước mốc này: vùng ở bồn cây trước trường học (184 m²), sân vườn, sân thượng có hồ bơi ở chung cư.
       Còn, chỉ gặp trên hình thử của người soát, nay có dấu soát: ghế ô tô bo góc lớn (từ 70 mm) có lưng tựa vẫn bị nhận là bồn cầu nên cả gara mất vùng (C3, `gop25/soat/thu`, có từ trước mốc này); ghế vẽ trên layer 0 mà lưng tựa là hình chữ nhật kín mỏng, cách tường dưới 1 m, thì lưng tựa bị coi là mẩu tường, phòng mất dải 4–5 m² sau ghế, chỉ in `bo_mat_hep` (có từ trước).
       Còn sau mốc này: trường học tầng 1 vẫn lấy cách cũ (hơn 10 % m²), 14 vùng thừa; bồn cầu bệ thuôn đặt xoay lệch trục bản vẽ, két vẽ hình rời, hoặc có nắp lùi đều bốn phía (bồn KSNB), tiểu nam nét chữ nhật nhỏ, lavabo chữ nhật góc nhỏ chưa nhận; mặt 15–60 m² chỉ ghi P.WC, M.WC mà có thiết bị vẫn bỏ không dấu; phòng sát hộp gen có dấu X vẫn bị bỏ như sảnh thang máy (nay có dấu; lọc theo cỡ ô X từ 1,5 m² đã thử và rút, vì tiệc cưới tầng 1, 2 và khách sạn tầng 1 thành vùng thừa); đọc mặt bằng tầng trên của trường học tầng 2 hay quá hạn 25 giây nên lượt này khác lượt kia; tiệc cưới tầng 1 một vùng thừa 8,5 còn 7,7 m² bị cắt xiên góc, chưa rõ vì sao; vùng phủ vế thang dưới ở trường học tầng 2 (có dấu); chung cư tầng 3 hai nửa phòng 7,4 và 9,7 m² bỏ "vì cạnh WC" (có dấu).
       (t) XONG 27/12, mốc gop26 (tệp ở `C:\TKPCCC_THU\moc_T3\gop26`): 41 mặt bằng hồ sơ thật 510 đầu báo: sót 33 còn 11, vùng thừa 106 còn 97, vùng hở 3 (như trước); 17 bản duyệt 714 đầu (sót 4, thừa 12) và 49 khung cũ không đổi vùng nào; cổng vùng DAT 5 LOI 0, GIU 7 DOI 5; cả bộ 1207 đạt, 2 LOI cũ. Mỗi nhánh có một người soát riêng: ô dấu X 4 lỗi chặn, ghép tầng 2 lỗi chặn, đã sửa hết và chạy lại đủ hình của người soát. Cả bộ thử lần đầu ra 2 lỗi mới (vùng lấn 0,1 m vào khung cửa do `CoCuaO`), đã sửa trong mã, không sửa đáp án; đoạn sửa cuối này đo đủ ba bộ hồ sơ và cả bộ thử nhưng chưa có người thứ hai đọc
       Đã vào mã: ô dấu X từ 60 m² mà đủ dấu hiệu có MÁI thì có vùng (`ChuaRoMai`, `SanTamCap.cs`, in `o_x_co_mai=`, luôn kèm dấu soát; điều kiện ở `phong_vung.md` 8a (6)); không đủ thì vẫn không vùng nhưng luôn có dấu soát. Ghép tầng theo tên trục khi cả lưới trục là MỘT block (`NhanTrucLong`: nổ block làm mất ATTRIBUTE của bóng trục bên trong), bóng cách nhà tới 15 m; số phòng, thẻ cửa vẽ trong vòng tròn và bóng của tầng thứ ba bên cạnh không còn bị đọc thành tên trục. Ô X nhỏ ghi "THÔNG TẦNG" là lỗ thông tầng. Mỗi dải chữ V là một ram. Mảnh dưới lỗ thông tầng còn lọt ô 1,5 m thì giữ. Block cửa có hộp bao to gấp đôi cửa không còn chắn ngang hành lang (`CuaDong`); khúc hành lang giáp tường WC nối lại khi cả hai đầu là hành lang. Giếng thang máy vẽ cabin bằng nét, không dấu X (`DauCabin`, `bo_gieng_cabin=`): đủ vách hai nét, đối trọng, ray cách tường tới 0,1 m mới bỏ, thiếu dấu thì giữ vùng và ghi dấu soát.
       Tốc độ: bản ghép đầu làm hai mặt bằng trường học lớn (`hb_1`, `hb_3`) quá hạn 75 giây, ra 0 vùng, vì `ThemHanhLangNho` lọc mặt hẹp hai lần, dò lan can và nét chéo quét cả tầng cho từng mặt; nay chỉ xét phần ở gần, vùng y nguyên, nhanh hơn bản cũ (58 còn 50 giây, 64 còn 54 giây).
       Đã thử và KHÔNG ghép: loại khoảng ngoài trời khỏi phép so hai cách (nhánh b): 107 mặt bằng không đổi vùng nào, trường học tầng 1 vốn đúng ở cách cũ (ép khối cứng sót 2 đầu báo), mà phòng thật mặt kính lại hợp điều kiện nên có thể mất vùng.
       Còn: luật có mái mới dựa vào HAI ô có mái thật, riêng chỗ "ô trên 300 m² được có cửa sổ trên vách ngăn 100 mm" (văn phòng trong xưởng) chỉ dựa vào MỘT; sảnh thông tầng, xưởng có lửng nhìn xuống qua lan can, xưởng vách tôn dưới 80 mm và gian ba tường ngoài không cửa sổ vẫn bỏ, có dấu soát; sân khép kín mà phòng quanh không vẽ cửa sổ ra sân, sân thượng giữa hai tum mà tên mặt bằng chỉ ghi "TẦNG 5" có thể ra vùng nhầm, có dấu soát; hành lang hẹp dưới 1,2 m chung mặt với ô thì nhập vào vùng của ô; dấu X nét liền lệch, trên 300 m² máy không nhận ra dấu X (có vùng, không dấu, như trước). Tầng lửng nhà xưởng lấy nhầm tên "VỊ TRÍ TRẦN TẦNG LỬNG" (gần khung hơn tên thật) nên không tìm được tầng trên. Chung cư 2 tầng 4: căn hộ trục 1–2 khối cứng không khép được, sót 2 đầu, có dấu soát. Block gồm cửa và một ô mở khác sau trụ tường: vùng lấn 0,2 m vào bề dày tường ở ô thứ hai (chỉ gặp trên hình thử). Hộp gen có dấu X 0,7 x 0,5 m cạnh hành lang chung cư 2 vẫn nằm trong vùng hành lang; phòng khách thông bếp và phòng ngủ chữ L ôm WC (sáu chỗ ở hai hồ sơ chung cư) máy chia hai vùng theo luật góc chữ L, bản duyệt chỉ đặt một đầu báo: đã hỏi người dùng 27/12, chưa trả lời thì giữ như máy, không hỏi lại.
       (u) XONG 28/12, mốc gop27 (tệp ở `C:\TKPCCC_THU\moc_T3\gop27`): đo 107 mặt bằng bằng bản cuối: 41 mặt bằng hồ sơ PCCC thật 510 đầu báo, sót 11, thừa 95 (trước 97), hở 3, chỉ đổi 4 mặt bằng (buồng thang tầng trệt chung cư, khu thang hầm và tầng 8 khách sạn, buồng thang tầng lửng xưởng), đều đúng hơn; 17 bản đã duyệt 714 đầu báo, sót 4, thừa 12, hở 0, vùng y nguyên; 49 khung cũ chỉ đổi một mảng buồng thang 5,0 còn 4,31 m²; cổng vùng 5 đạt, 0 lỗi, nhóm chụp y bản trước; cả bộ 1218 (chạy trọn: 1203 đạt, 15 ca thang chắn ngang còn đáp án cũ "chưa trừ được bậc", tính lại bằng tay rồi chạy lại riêng hai nhóm đó, 134 ca) đạt, 2 LOI cũ. Soát ba lượt, mỗi lượt một người mới: hai lượt đầu còn lỗi chặn nên rút phần thang rộng; lượt cuối bốn lỗi chặn, chỉ có ở hình thử, sửa bằng thu hẹp luật và thêm dấu soát. Chạy lại 113 + 125 hình của người soát: chỗ nào mất vùng cũng có dấu soát, trừ chính bậc thang và phòng tắm dưới 8 m².
       Đã vào mã: chữ TẮM là WC (kèm THAY ĐỒ, HƠI, NẮNG thì là phòng khác). Bậc vẽ nét khuất, kể cả mũi bậc hai nét, là thang khi có đường đi hoặc nét cắt; phòng có tên dưới gầm thang vẫn giữ vùng; bỏ từ 1 m² thì có dấu soát. Thang chắn hết bề ngang vùng: mỗi đầu một vùng, chiếu nghỉ bỏ theo thang, có dấu soát (`TachBoiThang`); chỉ tách theo vế đọc từ nét bậc, hộp bao của block thì giữ dấu soát "vùng phủ bậc thang" như trước. So hai cách nhận vùng luôn trừ phần cách kia phủ lên bậc và chiếu nghỉ đã bỏ.
       ĐÃ THỬ VÀ RÚT: vế thang nét rời rộng 2,5–4 m, giếng thang tới 0,8 m, tay vịn và ký hiệu cắt không làm vách, khe chân thang dưới 0,6 m. Trường học đúng hơn (tầng 2 và 3: thừa 17 còn 13 vùng), 107 mặt bằng không hỏng, nhưng hai vòng sửa vẫn còn hình thử mất trọn phòng, không dấu soát: kho kệ di động, phòng ghế băng, phòng gạch 300x1200 vẽ nét rời. Mã đầy đủ ở `gop27\src_dll10`; 14 gói hình ngược chạy bằng `gop27\hinh_chay.sh`; bài học ở `train_vung_khoi_cung.md` dòng 108, 109. Nợ 44 e vì vậy vẫn còn. Cũng rút: tách vùng theo HỘP BAO của block thang (hầm chung cư, hầm khách sạn đúng hơn, nhưng hộp đó rộng hơn thang khi có nét chỉ dẫn thò ra hay nhà xoay, hình thử mất lối đi cạnh thang).
       Còn: vế thang trường học 2,75 m nằm trong vùng, không dấu soát; thang block mà máy không đọc ra đủ vế (hầm chung cư 13,2 m², hầm khách sạn) còn nằm trong vùng, có dấu soát; khu WC trường học và khách sạn tầng 7 thừa vùng (10 chỗ, ngăn WC không chữ, không thiết bị nhận ra); phòng khách thông bếp và phòng ngủ ôm WC ở hai chung cư chia hai vùng, bản duyệt một đầu báo (đã hỏi người dùng 27/12, chưa trả lời thì giữ hai vùng); 51 vùng thừa ngoài trời phần lớn đã có dấu soát.
       (v) XONG 28/12, mốc gop28 (tệp ở `C:\TKPCCC_THU\moc_T3\gop28`), chữa các đầu báo còn sót của 41 mặt bằng: 41 mặt bằng hồ sơ thật (510 đầu báo) sót 11 còn 4, vùng thừa 95 thành 97, vùng hở 3 như trước; 17 bản đã duyệt (714 đầu báo) sót 4, thừa 12, hở 0 y như trước; 49 khung chỉ 4 khung lệch dưới 0,5 m², không thêm hay mất vùng nào; cổng vùng DAT 5, LOI 0; 246 hình ngược của mốc trước không đổi; cả bộ 1232 đạt, 2 LOI cũ. Hai lượt soát độc lập, 282 hình. Lượt một 3 CHẶN: thẻ phòng đè tường, bồn hoa nối hai cột, kệ và quầy kê liền nhau đều thành tường, chia đôi phòng; đã chữa cả ba. Lượt hai 0 CHẶN, 1 NÊN SỬA (ghi ở phần còn). Sau lượt hai tôi tự tìm ra và sửa thêm hai chỗ (cửa sổ mỏng `QuaCuaSo`, đầu hành lang cạnh WC `ThongRong`): đã chạy lại hình của người soát và các mặt bằng liên quan, chưa có người thứ hai đọc. Bộ thử cũ bắt thêm một luật sai (vùng nghi ban công không tính điểm), đã gỡ.
       Đã vào mã: đọc nét kính trong block cửa sổ, cửa lùa, kể cả block có mã cửa (`DaiCuaSo`), còn thẻ phòng, kệ có thuộc tính thì không thành tường; cửa sổ mỏng là ranh kính, đầu tường không bắc cầu tới nó hay xuyên qua nó (`QuaCuaSo`); mảng hatch ôm cột (không nhận bồn hoa, dải đá); mặt ngoài cong thoải; mẩu tường giữa hai ô cửa sổ (cả dãy phải tới khối thật ở hai phía) và khe góc sau cột; dải trên sáu nét lòng là rãnh, sàn gỗ, không phải kính; trừ chỗ dưới ô X không còn xoá oan cả vùng (`TruVung`); cách cũ thắng mà bỏ oan phòng cạnh WC (không phải đầu hành lang thông rộng, `ThongRong`) thì lấy lại phòng đó, có dấu soát. Luật ở `luat_hien_hanh.md`, bài học ở `train_vung_khoi_cung.md` dòng 112–120. Ca thử: nhóm "28/12 O CUA SO" của `chay_thu.ps1`; phòng cạnh WC, `TruVung`, `NghiLoGia` chỉ có số đo trên hồ sơ thật, chưa có ca thử riêng.
       Còn: 4 đầu báo sót (chung cư 2 tầng hầm 2 đầu, chung cư 1 tầng 3 và tầng sân thượng mỗi nơi 1: khúc hành lang, sảnh trước thang chưa thành vùng). Nợ mới: (45 a) WC thật không chữ, máy không nhận ra thiết bị, kề WC có chữ: khi cách cũ thắng thì `phongWc` cho vùng, luôn kèm dấu soát; (45 b) sàn gỗ ngoài trời sau cửa kính vẫn thành vùng (chung cư 2 tầng 4, 5, 6); (45 c) cửa sổ ba lớp kính (trên sáu nét lòng) và mã cửa ghi TRONG khung dày 200 mm chưa đọc được, phòng mất vùng như bản trước; (45 d) ô tô viền đôi chia gara, chữ không dấu `P.TAM`, `KHU RUA TAY` chưa nhận là WC; (45 e) `LocNetMp.cs` của phần tính toán vẫn coi cửa sổ có mã cửa là chú thích; (45 f) điều kiện mẩu tường không tựa vào ô kính của chính nó (`DauToi`) và lượt trừ thứ ba của `TruVung` chưa có ca canh riêng.
- **25/12, XONG, đã vào plugin (gói nạp 15:19, mở lại AutoCAD mới dùng bản mới): trả ngay đối tượng AutoCAD tạo tạm (`using`) để bớt sập ngẫu nhiên.** 11 tệp mã, trong đó `NhanVung.cs` 11 chỗ (người dùng cho vá luôn, không chờ nợ (22)). Phép canh ở nhóm `hk` của `thu_cad_tinh.ps1` nay quét mã `cad` của 05, 07, 09, 10, 15, 19: tạo bộ đối tượng tạm hay đọc XData mà thiếu `using` thì đỏ (trước khi vá 25 chỗ, nay 0). Luật viết: skill `tkpccc-cad-console`, mục "Bẫy API".
  Kiểm: cả bộ 843 đạt, đúng 2 LOI cũ (khung 7; khung 6 SPRINKLER); `thu_mcp.ps1` TAT CA DAT; số vùng, m² mọi ca nhận vùng y log mốc 25/12 00:10; soát độc lập 0 CHẶN. Ép .NET dọn bộ nhớ khi nhận vùng (5 bản vẽ, 6 lượt): bản cũ sập 0 lượt, bản vá sập 0 lượt, từng vùng trùng nhau. Bản cố ý bỏ trả Region cũng không sập, nên phép đo này KHÔNG chứng minh được bản vá có tác dụng ở phần nhận vùng; căn cứ vẫn là phép tính 13, cùng loại lỗi: bản cũ sập 2 / 6, sửa xong 0 / 6. Số đo, cách chạy lại: `C:\TKPCCC_THU\using\gc\KET_QUA.md` (máy ADMIN).
  Khi ghép nhánh khác: nợ (22) ghép bằng `ghep_d14.py` như thường (thử ghép ba chiều `NhanVung.cs`: 0 chỗ đè nhau, chưa biên dịch bản ghép); nhánh `tinh-tong` đè nhau đúng ở phép canh của `thu_cad_tinh.ps1`: lấy phép canh của `main`, giữ mọi dòng khác của nhánh.
- CHƯA KIỂM: phím Esc thật, sprinkler ở phần mới, UCS khác World, bản vẽ đơn vị mét ở phần mới, đổi bản vẽ trong một phiên.
- NGƯỜI DÙNG CẦN CHỐT: (a) XONG 24/12: người dùng xem trang 12 tầng và trả lời "Nhận cả 12", đã ghi làm chuẩn nhóm chụp của `cong_vung.cjs` (nay phải GIU 12); trong chuẩn còn ba chỗ biết là thừa (buồng thang xoay 20,2 m² karaoke SV tầng 1, mảnh 1,5 m² karaoke SV tầng 2, năm ô ở trường học), sửa được thì cổng báo DOI là đúng; (b) XONG 24/12: phòng giặt KHÔNG vùng (người dùng: "phòng giặt không lấy vùng nha", đổi lại sau câu "Giữ vùng"); đó chính là phòng 3,33 m² trong mẫu duyệt 02/12 (`nha pho.dwg` tầng 1) (đã vào mã, đã bỏ khỏi đáp án `nhapho T1` của `cong_vung.cjs`);
  (c) hành lang vòng quanh khối phòng (Hoàng Yến, karaoke HA1) một hay nhiều vùng, máy đang theo đáp án đã duyệt;
  (d) ô dấu X 17 m² tầng lửng Hoàng Văn Thụ không có thang (hình `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/hoi_o_x_17m2.png`): bản duyệt có một đầu báo ở giữa ô và một ở dải 1,2 m ngay dưới, mẫu vẽ tay không có vùng. Máy đang để không vùng. Theo lời 24/12 khuya "trên nó là 1 cái trần rồi" thì luật chung là: ô X mà tầng ngay trên có sàn che thì có vùng; máy đã làm vậy khi quét được hoặc tự tìm được mặt bằng tầng trên. Bản vẽ căn hộ này không có mặt bằng tầng 2 nên máy không biết, để không vùng, có dòng `bo_o_x_lon=`;
  (e) năm tầng nhóm chụp khác bản đã nhận "cả 12" (hình `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/nam_tang_doi_2412.png`, đỏ = cũ, xanh = mới): tầng lửng Hoàng Văn Thụ nay đúng mẫu vẽ tay; Hoàng Gia tầng 2 bớt 0,75 m² chân thang; karaoke SV tầng 1 hai vùng chạm nhau giữa khe; trường học tầng 2 và Hưng Hoà tầng 1 mỗi tầng một vùng thừa có sẵn to thêm 3,3 và 3,2 m². Cổng báo DOI cho tới khi người dùng nhận (`--ghi_chup`); đáp án duyệt `nhapho T1` (đợt cũ) còn tách bếp 5,43 và P.102 15,00, mẫu vẽ tay 02/12 là một vùng 20,44: máy theo mẫu vẽ tay, người dùng nhận thì sửa đáp án;
       (w) XONG 28/12/2026, mốc gop29 (tệp ở `C:\TKPCCC_THU\moc_T3\gop29`), theo lời duyệt 28/12 "Một vùng thôi, rồi tự rải ... chưa bao hết vùng": 41 mặt bằng hồ sơ thật (510 đầu báo): sót 5 (trước 4), vùng thừa 93 (trước 97), hở 3; 17 mặt bằng đã duyệt (714 đầu báo): sót 4, thừa 12, hở 0, như trước; 49 khung: 5 khung đổi, đã soi; cổng vùng nhóm duyệt 5 đạt 0 lỗi, nhóm chụp giữ 7 đổi 5 như trước; cả bộ 1247 đạt, 2 LOI cũ.
       Đã vào mã: hai phần của một PHÒNG thông nhau quá 1,5 m, giữa trống, là một vùng (`NapTuong.Rong`, `GopMieng` lượt hai); hông hành lang giữ luật cũ (`hongHanhLang`); khoảng bên cạnh SẢNH / HÀNH LANG giữa hai tường dài thẳng hàng vẫn hai vùng (Hoàng Yến tầng 1); vùng ôm hốc trước WC, vách kính lồi, hốc tường (`gopHoc` hai lần, `CoKinh`, `TraHoc`, `BoGo`); chỗ hở thông ra ngoài nhà vẫn khép (`HoRong`); rải: phòng tới 100 m² mà một đầu thấy mọi góc, phủ kín thì một đầu, không cắt mảnh (`LuoiTach`). Đổi đáp án: E, F, G, J, K, L, AE (chỗ hở 2,0–3,9 m nay một vùng), CX, CY (vùng ôm thêm hốc giữa hai cột mặt tiền), trường học khung 6 (ô góc 4,1 m² gộp với khúc hành lang bên rồi bỏ chung; vùng và tổng m² không đổi); hình `HlWc27` thêm hai đầu tường nhỏ để lối vào còn 1,45 m.
       Đã cài máy ADMIN 28/12 19:18, thử AutoCAD thật trên bản chép (`gop29\gui29.ps1`): nhà ở xã hội tầng 2 40 vùng 606,4 m², Hoàng Gia tầng 2 10 vùng 524,4 m² như bản trước; chung cư 1 tầng 4 có phòng ngủ 19,42 m² một vùng, chung cư 2 tầng 3 có phòng khách thông bếp 21,88 m² một vùng. Bản ghép khác bản đã đo trọn đúng một chỗ: dòng `bo_tam_cap` in mỗi dải một lần.
       Nợ (46): a) góc phòng bo tròn R300 đối góc (ca S) vẫn bị khép; b) ngách hẹp dưới 1,5 m không tên, không cửa (1,4 x 2,0 m) không có vùng; c) hốc 4,5 x 1,2 m bên hông hành lang không có vùng dù 14/12 dặn thuộc hành lang; d) sân thượng có bồn cây (chung cư 2 tầng 5): hai cách nhận vùng trước hoà điểm, cách cũ ôm thêm hốc 0,36 m² nên máy đổi sang cách cũ, sót 1 đầu báo ở lối đi trong căn hộ (máy có khoanh dấu soát "chỉ khối cứng có vùng"); e) hai phần mang hai tên (P. KHÁCH / BẾP) thông nhau quá 1,5 m: cách cũ giữ hai vùng, khối cứng một vùng; f) vùng nằm giữa các cánh lam ngoài mặt tiền trường học vốn sai, nay rộng thêm.
- VIỆC KẾ: (1) (22) khung lớn: chờ người dùng trả lời, câu hỏi ghi ở đó; (2) câu (e) ở mục trên: người dùng nhận năm tầng đổi thì `--ghi_chup`; (3) CHỜ người dùng: phòng kỹ thuật nước có bỏ vùng như phòng giặt không (bản duyệt nhà ở xã hội không đặt đầu báo ở đó; hỏi 26/12, chưa trả lời thì giữ vùng như máy); (3b) XONG 30/12 (gop30: thang rộng trường học; gop31: ghế ô tô, sảnh thang máy có thùng rác, lô gia 0,7 m chỉ ghi dấu; tầng lửng nhà xưởng xét rồi không sửa); (4) (29), sau (22); (5) thang bị xén (phần D, đã bỏ khỏi lượt 24/12 vì làm Hoàng Anh 2 tầng 2 mất một đầu báo đúng); (6) các nợ còn lại (12)–(46), chỉ làm khi gặp ở bản vẽ thật.

## 23/12: PLUGIN TỰ CHỌN CÁCH NHẬN VÙNG — mốc D XONG, mốc B XONG (phần palette xong 24/12 tối), mốc E XONG (skill `tkpccc-bao-chay`)
- Vì sao: đổi hẳn mặc định sang khối cứng làm sai vùng người dùng đã duyệt theo cách cũ (khung 5–7 `hoc_bao_chay`, Karaoke 123, Quyết Thắng); giữ cách cũ thì khách sạn Hoàng Gia thiếu vùng, chẻ hành lang, lòi hộp kỹ thuật.
  Nay bước 1 của `rai_phong` / `PCCC_RAI` dựng cả hai cách rồi giữ một theo từng bản vẽ (`RaiTuChon`, `ChonKhoi` trong `Rai.cs`; luật `phong_vung.md` khối cứng (m)). Đổi tay: từ khoá `Doicach`, spec `"cach"`, cài đặt `cach_vung`.
- Kèm theo: hộp PCCC, hộp kỹ thuật, hộp gen là tường (`HopDac.cs`); hành lang L, T, chữ thập một vùng; góc chữ L so le một vùng; vách kính cong; chữ tên theo hộp chữ; cắt dải khi rải (`CatNgang`); máy in `can_soat`, `ten_khong_vung`.
- Kết quả trên cây: Hoàng Gia đối chiếu 118 đầu báo kỹ sư đã đặt: T3 phòng đúng 20 / 20 (trước 12), T4 17 / 17 (trước 12), T5 4 / 4, không đầu báo nào ngoài vùng; máy rải thử BC_NHIET theo TCVN 7568-14: T3 32, T4 31, T5 11 (17 trước khi có luật ô dấu X), mọi vùng đạt khoảng cách.
  Năm tầng người dùng đã duyệt 5 / 5 (`cong_vung.cjs`); bộ 23 khung thật: khung nào có đáp án duyệt cũng chọn đúng cách. `chay_thu.ps1` 447 DAT, chỉ còn 5 LOI cũ (khung 7; khung 6 SPRINKLER; TESTVUNGBCHAY tầng 1 + lửng ô X lệch trục; nhà phố gốc INSUNITS 1; nhà phố P.101); `thu_mcp.ps1` 14 DAT, TAT CA DAT; người soát độc lập 0 CHẶN.
- **Ô dấu X lớn (23/12 chiều, người dùng "Không rải")**: quét MỘT tầng, ô X không có thang ⇒ không vùng, không đầu báo; in `bo_o_x_lon=N m2=..` kèm cỡ, toạ độ, chữ nằm trong ô. Có thang (tâm hộp thang trong ô, hoặc từ 4 nét bậc chạm ô hay cách mép ô ≤ 80 mm) vẫn một vùng ôm cả ô.
  Hành lang, sảnh, phòng dính ô qua lan can một nét chỉ bị trừ phần ô, kể cả hành lang 1,0 m và dấu X vẽ lệch mép tường tới 2 mm (`TruVung`: so diện tích trước và sau, Region hỏng thì trừ lại; vẫn hỏng thì giữ nguyên vùng và in "chưa trừ được").
  Chữ PHÒNG / P. / KHO nằm trong ô thì giữ phòng. Hai nét chia giữa phòng (dấu cộng) không phải dấu X. Quét nhiều tầng không đổi.
  Kết quả: Hoàng Gia T5 từ 8 vùng 17 đầu còn 7 vùng 11 đầu, 211,7 m², phòng đúng 4 / 4; T3, T4 y nguyên (32, 31 đầu). 23 khung + 15 khung lạ: chỉ mất đúng ô X không thang, trừ một khung: TESTVUNGBCHAY tầng 1 quét riêng đổi từ `khoi` sang `cu`, ra 11 vùng = 12 vùng ghi sổ 30/11 bớt ô X 14,31;
  so với bản 15:06 thì có thêm dải trước cửa 6,66 m², mất phòng kín 5,30 m² @15848,56890 (in ở `can_soat`).
  `chay_thu.ps1` 472 DAT, 5 LOI cũ; `thu_mcp.ps1` 14 DAT, TAT CA DAT. Ba lượt soát độc lập: lượt 2 ra 3 chỗ làm mất vùng, đã sửa; lượt 3 (17:07) chạy lại 127 hình cũ, thêm 12 hình mới, 19 khung thật: 0 lỗi chặn.
  Nợ của luật này: thang XOAY trong ô X không được nhận là thang nên ô bị bỏ; phòng tên HỘI TRƯỜNG, BẾP... bị nét chéo cắt góc thì bị bỏ (xem chữ trong `[ ]` của `bo_o_x_lon`); hai tầng mà tên mặt bằng không ghi số tầng bị coi là một tầng; lan can polyline kín quanh ô X, hoặc dấu X vẽ thụt 0,3 m đủ bốn phía, thì không nhận ra ô (như cũ);
  hai ô X rời giữa cùng một sảnh: nhánh "chưa trừ được" chưa hình nào chạy tới;
  luật hoà của `ChonKhoi` (`Rai.cs`) đã đổi 24/12 tối; chỗ 26,3 m² chỉ `khoi` có ở `hbk` khung 0 là vùng giả ngoài nhà, không phải phòng bị thiếu (`OBac`).
- **Ghép theo cụm (23/12 tối)**: chọn xong một cách cho cả khung, máy so từng cụm vùng chồng nhau; cụm nào cách kia khớp chữ `S = … m²` hơn (sai ≤ 25 % và ít hơn trên 5 %), hoặc ôm được tên phòng (kể cả SẢNH) mà cách đang giữ bỏ ngoài, thì lấy cụm đó theo cách kia
  (`GhepCum`, `ChuDienTich` trong `Rai.cs`; in `ghep_cum=N: …`). Không đổi khi vùng đưa vào gộp từ hai vùng, làm mất trên 15 % m², đè vùng giữ lại hay đang chia khoang; chỗ hết vùng vì đổi cụm và cụm không đổi đều ghi `can_soat`. Chữa hai tầng tự chọn nhầm:
  Hoàng Gia T1 7 vùng 150,1 m² (lễ tân 10,6 thành 23,1; kho 1,8 thành 3,0; phòng 12,8 thành 14,6); karaoke SV T3 14 vùng 274,2 m² (66 tách thành hành lang 46,1 + phòng 16,4); Hoàng Anh 2 T1 14 vùng 466,8 m² (10 phòng về đúng mép tường, trước 441,9).
- **Sân hở trời (23/12 tối)**: ô dấu X lớn không thang ở tầng CAO NHẤT đã quét cũng không vùng và vẫn chiếu xuống tầng dưới; `rai_phong` nhận `"hop_tren"` (khung tầng ngay trên, chỉ đọc dấu X) và `"hop"` nhiều khung; phòng có tên dưới dấu X trùm thêm mặt khác thì giữ (`mai_rieng=`).
  Hoàng Gia T4 kèm `hop_tren` T5: 17 vùng, phòng đúng 17 / 17, P.KT 20,69 còn, sân 155,48 m² hết vùng. Ô X lớn mà chỉ một cách nhận ra và bỏ thì cách kia cũng bỏ (nhà phố TESTVUNGBCHAY T1 + lửng: `cu`, 19 vùng, 230,64 m²).
  Kiểm trên cây ghép: `chay_thu.ps1` 513 DAT, 4 LOI cũ (khung 7; khung 6 SPRINKLER; nhà phố gốc INSUNITS 1; nhà phố P.101; ca TESTVUNGBCHAY ô X lệch trục nay đạt theo luật ô X); `thu_mcp.ps1` 14 DAT, TAT CA DAT; soát độc lập hai lượt ra bốn chỗ chặn (đổi cụm gộp phòng hoặc bỏ trống phòng mà không báo; phòng nhỏ dính dải hẹp mất vùng không báo; tầng trên hay tầng giữa hết vùng thì thôi chiếu ô X xuống), đều đã sửa kèm ca thử. Rải thử BC_NHIET: Hoàng Gia T1 10 đầu, T3 32, T4 kèm T5 25, T5 11, karaoke SV T3 20, Hoàng Anh 2 T1 22; không đầu báo nào ngoài vùng, mọi vùng đạt khoảng cách.
- **Mây khoanh sửa đổi (23/12 tối)**: polyline REVCLOUD (từ 8 cung 110° cùng chiều, đỉnh mũi nhọn) không phải tường dù nằm layer tường; bỏ ở cả hai cách, kể cả trong block; in `net_hinh … may=N` (`MayKhoanh` trong `NetHinh.cs`).
  Hoàng Anh 2 T1: hành lang trên 18,83 + 11,67 thành một vùng 66,96 m², sảnh hết cắt chéo, 13 vùng 505,3 m² (trước 14 vùng 466,8). Karaoke SV T3 buồng thang xoay 17,97 thành 18,27. Khung không có mây y nguyên (đo 46 khung thật).
  Kèm theo: cùng số vùng thì khối cứng thắng, trừ khi có cách để trống một phòng (ban công để trống là đúng luật, `LaBanCong`); `can_soat` thêm dòng "bỏ trống một phần" khi phòng chỉ còn vùng ở một phần (28 dòng mới ở 14 / 46 khung).
  Kiểm trên cây ghép: `chay_thu.ps1` 534 DAT, 4 LOI cũ; `thu_mcp.ps1` 14 DAT, TAT CA DAT; `cong_vung.cjs` duyệt 5 / 5, chụp DOI 12; người soát độc lập ba lượt, lượt cuối 0 lỗi chặn. Rải thử BC_NHIET: Hoàng Anh 2 T1 26 đầu báo, không đầu nào ngoài vùng, mọi vùng đạt khoảng cách.
  Nợ: luật "cùng số vùng" mới dựa một khung thật (Hoàng Anh 2 T2); tường 110 hai nét không hatch, mặt kính cũng khớp hình ban công (chỉ lệch điểm chọn, vẫn in `can_soat`); mây trong block tỉ lệ X khác Y, Polyline2d cũ, mây vẽ tay chưa nhận;
  ép `"cach":"khoi"` ở Hoàng Anh 2 T1 vẫn 11 vùng 314,2 m² (tường hở, không do mây); phòng mà Region không cắt được (Quyết Thắng) thì `can_soat` chỉ in một dòng cho nhiều mảng trống, m² cộng gộp (`may/soat3.md`);
  sảnh Hoàng Anh 2 T1 (124,10 m²) còn phủ cả kho và thang CT3: hai vế chỉ có 4–6 nét bậc liền, phần còn lại vẽ nét đứt hoặc dài ngắn khác nhau nên `ThangRoi` (cần ≥ 6 nét dài bằng nhau) không nhận.
- Chưa kiểm: `thu_gui.ps1`, AutoCAD có giao diện, phím Esc thật giữa lúc dựng, câu hỏi mặt bao ngoài nhà (Co / Khong).
- CỔNG HỒI QUY: nhóm duyệt 5 / 5, nhóm chụp GIU 0, DOI 12 (`cong_vung.cjs` vẫn thoát mã 1 vì bản chụp cũ là của cách cũ, chưa ai duyệt). Hai tầng tự chọn nhầm (Hoàng Gia T1, karaoke SV T3) đã chữa bằng ghép theo cụm: đo ra mỗi cách chỉ đúng một phần ở hai tầng đó nên không đổi được cả khung.
  Các tầng còn khác bản chụp: gửi ảnh, người dùng nhận rồi mới `--ghi_chup`. Đo lại: `node 12_KET_QUA/KHOI_CUNG_12_12/moc_T3/tuchon/phu_chup.cjs <dap_an.json> <thư mục tkpccc_cong_vung>` (dưới 1 giây, in GOP / MAT / THEM từng tầng).
- QUÁ GIỜ TRÊN BẢN VẼ LỚN (phiên tính toán chạy test tổng ở máy HP 23/12 19:10, mã `2141d86`; chỉ đo, chưa sửa): ca `chay_thu` `Ban ve that test bao chay.dwg` (`07_CAD/04_KIEM_THU/file_cad_test/`, hai block, khung 298 × 1172 m; thư mục không commit,
  máy nào không có bản vẽ thì ca tự bỏ qua) nay LOI: `PCCC_RAI` mặc định chạm hạn 75 giây, chạy riêng một mình cũng vậy. Bỏ hạn (`TKPCCC_HAN_RAI_GIAY=270`) thì xong sau khoảng 95 giây và tự chọn khối cứng, 26 vùng 3 380,2 m² (cách cũ 1 vùng 12,7 m²).
  Cả lượt, gồm mở bản vẽ: khối cứng (gõ `Doicach` ở bước 1) 30 giây; cách cũ (`cach_vung=cu`) 77 giây, trong đó dựng phòng 14 giây, rải 0,1 giây, khoảng 45 giây nằm giữa mốc in `dung_phong` và mốc `rai` (22 134 mặt). Dựng cả hai cách thì quá hạn.
  Gợi ý, CHƯA thử: cách cũ cũng có hạn riêng như `HAN_KHOI_S` trong `RaiTuChon` (`Rai.cs`), quá hạn thì giữ khối cứng thay vì báo lỗi cả lệnh. Tới khi sửa: bản vẽ lớn thì quét từng tầng hoặc gõ `Doicach`.
- NỢ đã biết, chưa sửa (tên ca và số ở `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/tuchon/bao_cao.md`, `chot/bao_cao.md`):
  (1) quét riêng Hoàng Gia T4 thì sân thượng vẫn có vùng 155,48 m²: thêm `"hop_tren"`; dấu X trùm hai phòng đều có tên thì cả hai giữ vùng; `hop` nhiều khung cần tên mặt bằng ghi số tầng; sân T5 trục C–D có mái còn thiếu vùng;
  (2) hành lang lệch trục, rộng nối hẹp, vòng quanh khối phòng: xong cho khối cứng 27/12, xem (44)(n); sảnh mở hết bề ngang ra hành lang bị nhập; cột to hơn tường ở miệng hành lang mở ra sảnh thì nhập;
  (3) trường học ba vùng sai như cũ (278,83; 15,23; 166,03), chiếu nghỉ 9,95; tiền phòng 2,45 m² Hoàng Gia T2; phòng lát kín gạch vẽ polyline không ra vùng; hai tủ 1000 / 1200 sát tường bị khoét ở 4 / 8 hướng;
  (4) bản vẽ lớn quá 30 giây (khung 6) lấy cách cũ, không có `can_soat`; nhà phố `TESTVUNGBCHAY` quét riêng tầng 1 để trống dải 6,66 m² (có trong `can_soat`);
  (4b) khung quét cắt ngang nhà thì `can_soat` có thể thiếu hoặc chỉ sai chỗ (vùng thò ra ngoài khung không được so): luôn quét trọn nhà;
  (5) hộp đứng rời giữa gian rộng: vùng không khoét được lỗ, xem lại đầu báo quanh hộp (Hoàng Gia T5);
  (6) `HUONG_DAN_SU_DUNG.md` mục 3.1 và `07_CAD/README.md` đã nhắc `Doicach`, `can_soat`, skill mới (24/12 tối). Cách người dùng tự chạy BOUNDARY bằng tay:
      zoom sát phòng, `-BOUNDARY` > Advanced > Boundary set > New (chọn nét quanh phòng), Island detection No, bấm MỘT điểm; vài giây không ra thì vẽ polyline kín, đưa sang layer `PCCC_VUNG` rồi `PCCC_RAI`.
  (7) Dựng và cài plugin trên máy ADMIN (viết lại 26/12): chạy `07_CAD\build.bat` ở cây chính là đủ, AutoCAD đang mở cũng được (đã chạy thật, 11 giây). Cuối lần dựng nó gọi `cai_dat.bat /lai`: dự án trên Google Drive thì lệnh này CHÉP gói sang
      `%APPDATA%\Autodesk\ApplicationPlugins\TKPCCC.bundle` (`cai_dat.ps1`); tắt hẳn AutoCAD rồi mở lại là có bản mới. Dựng bằng `nap_plugin.sh`, `nap_admin.sh` (chỉ thay file trong gói) thì chạy thêm `07_CAD\cai_dat.bat /lai`. Thấy in "CHUA XONG" là chép chưa hết, chạy lại (mã thoát của `build.bat` vẫn là 0).
      Vì sao chép, không liên kết: DLL trên Google Drive có lúc mang dấu `Zone.Identifier` `ZoneId=3`, .NET từ chối nạp ("load an assembly from a network location"). Dấu này đến muộn (dựng xong hơn 10 phút chưa có) nên `cai_dat.bat` nhận Google Drive bằng luồng `user.drive.id`.
      DLL chưa ký, `SECURELOAD` = 1 nên mỗi bản mới AutoCAD hỏi hộp "Security - Unsigned Executable File" cho từng DLL. Máy ADMIN hết hỏi từ 26/12: người dùng cho thêm đường dẫn đầy đủ của `%APPDATA%\Autodesk\ApplicationPlugins\TKPCCC.bundle\Contents`
      vào `TRUSTEDPATHS` (`SECURELOAD` vẫn 1). DLL hay LISP nào nằm trong đúng thư mục đó cũng được nạp không hỏi, nên không để file lạ vào. Máy khác còn hỏi thì bấm Always Load cả hai.
      Bản dựng ở cây khác không đè lên bản đang dùng; đổi tên thư mục dự án thì lần dựng sau tự theo. Thử: `04_KIEM_THU\thu_cai_dat.ps1` (thư mục giả, 25 giây). Thử trên AutoCAD thật bằng kịch bản tự NETLOAD bản khác thì đổi tên tạm thư mục đó (bỏ đuôi `.bundle`), xong đổi lại;
      `thu_gui.ps1` tự làm việc này (chạy qua `Cong.exe` thì đặt lại `ACAD_DIR` về thư mục AutoCAD thật).
      Hub (`16_HUB_CAI_DAT\TKPCCC.Hub.exe`) theo cùng cách này từ 26/12: dự án trên Google Drive thì Cài / Gỡ gọi `cai_dat.ps1` cho đúng gói được chọn, giữ phím tắt; Kiểm báo riêng bản chép đúng, cũ, của dự án khác. Ổ thường vẫn liên kết. Thử: `04_KIEM_THU\thu_hub.ps1` (41 ca).
      Còn lại, chưa sửa: `cai_dat.bat /go` không ghi lại `nguon_vat_tu.txt` trước khi gỡ, nên file đó sai (dựng dừng giữa chừng) thì có thể in "Da go" mà bản chép còn nguyên; Hub không mắc lỗi này.
      Thử cây ghép: phải có đủ `01_TRI_THUC`, và đặt `TEMP` vào `C:\TKPCCC_THU` (accoreconsole không nạp DLL từ thư mục tạm của Windows trên máy này), không thì phần tính toán PCCC báo 21 LOI giả;
- Hỏi người dùng kèm ảnh, chưa hỏi: hành lang vòng quanh khối phòng (Hoàng Yến, karaoke HA1) một hay nhiều vùng; hai đoạn hành lang có bậc hoặc chữ tên ở giữa; lệnh đo diện tích có theo khối cứng không.
- VIỆC KẾ: xem mục 24/12 ở trên. Còn lại của mục này:
  (2) Mục (2) của "VIỆC KẾ (22/12 ~17:50)" dưới: bản vá viết sẵn cho lỗi bản vẽ thật (`moc_D3/sau_D/`), chấm lại trên mã mới trước khi nhận, nhiều bản đã có trong bản 23/12.
  (3) Phần còn lại của mốc B: ô "Cách vùng" và danh sách chỗ cần soát trên palette `BangBoTri.cs`; vùng nghi tô màu khác; phòng bị lọc vẽ lên `PCCC_VUNG_BO` kèm lý do; nhận polyline kín bất kỳ (`Them` ở bước 2 xong 24/12);
  `NhanLai` cảnh báo xoá cả vùng sửa tay.

## 18/12: SOÁT cách chọn vùng gian phòng (người dùng giao) — XONG soát + kế hoạch ĐÃ DUYỆT; mốc A (chặn treo) XONG 18/12 ~13:55 (review 0 CHẶN, NỢ 5 NÊN SỬA); mốc C (cổng hồi quy đa giác) XONG 19/12 ~10:20 (cổng đã siết, review lần 2 0 CHẶN; mục "19/12 ~10:20" dưới); nợ mốc A (f) 1 khung ± 30 m XONG MÃ + KIỂM 19/12 ~10:45 (mục "19/12 ~10:45" dưới); nợ (f) 2–5 XONG, review 0 CHẶN 19/12 ~12:55; 3 NÊN SỬA của review XONG 19/12 ~15:40; nợ (f) 1 đã vá 2 ca (sảnh, hành lang vòng), review lần 3 ra CHẶN K6 (khoang sau cầu `Dai8c`) ĐÃ ĐÓNG 19/12 ~16:15 (`ceb6efa`); review lần 4 CÒN 1 CHẶN (K7C / K7A: khung lọc mất thứ LÀM NÊN vòng) + 1 NÊN SỬA (N2 / N3) ⇒ DỪNG vá từng ca; NGƯỜI DÙNG CHỌN 21/12 cách (2) "vá theo láng giềng" (mục "21/12 ~09:05" dưới), vá XONG `6666fe7`; đo bản thật ra biến thể thứ 6 ⇒ NGƯỜI DÙNG CHỌN 21/12 ~10:00 cách (1) cảnh báo; **nợ mốc A — XONG 21/12 ~10:50** (trường `canh_bao`, 3 bộ thử đạt, review lần 5 0 CHẶN; mục "21/12 ~10:50" dưới); VIỆC KẾ: D ⇒ B ⇒ E
(Từ 23/12 chỗ trỏ là dòng đầu tệp; skill cũ `tkpccc-chon-vung` đã gộp vào `tkpccc-bao-chay`. (5b), (6) của mục 16/12 tối là mốc D.)
- Người dùng 18/12: "review bữa giờ làm sao tôi sai chọn vùng gian phòng, có người dùng boundary; xem lại skill + tính năng để chọn vùng đúng,
  chính xác nhất; tránh treo máy". Chốt (AskUserQuestion): tự động ~90 %, người chỉ soát một ít, cùng lắm sửa gian khó, KHÔNG bấm tay từng phòng;
  treo gặp ở BOUNDARY / HATCH gốc và `PCCC_RAI` / rải mọi phòng.
- Soát (workflow 8 agent đọc + 1 phản biện, chỉ đọc mã, CHƯA đo thời gian thật), kết luận đủ ở skill: (1) người dùng vẫn chạy CÁCH CŨ, khối cứng không
  có nút bật, skill / agent / `18_MCP/TU_VUNG.md` không nhắc `"cach":"khoi"`; (2) 7 đường chọn vùng, 4 lõi dựng; (3) không cổng hồi quy đa giác, đáp án
  + công cụ so nằm ngoài repo; (4) cầu khép 15 m không cần bằng chứng cửa; (5) máy không báo chỗ nghi, `NhanLai` xoá vùng sửa tay.
  Treo: `KhoiCung.cs` 0 `KiemEsc`, thiếu `hop` đọc cả model space, khung chỉ lọc cấp ngoài, lệnh gõ tay không hạn giờ, nút "SP" gửi `_.BOUNDARY` trần.
- SỬA SỔ: lần thử BOUNDARY 08/12 không treo vô hạn mà là MỘT điểm chạy 25,9 phút rồi vẫn ra biên (`12_KET_QUA/THU_DIEM_NUT_07_12/tb/kq_boundary_nhapho.txt:2`);
  9/16 điểm không ra biên, 1 điểm lệch 9,5 m²; chưa thử boundary set / tắt dò đảo. Vẫn KHÔNG đưa `TraceBoundary` vào lõi.
- Quyết: giữ khối cứng làm đường tự động, không đổi lõi; thêm chặn treo, cổng hồi quy, bước soát nhanh (`tin_cay`, `PCCC_VUNG_BO`, `Them`), rồi mới
  đổi mặc định sang khối cứng. Lời dặn mới 18/12 (đã ghi `CLAUDE.md` gốc QUY TẮC SỐ 1): gần 40 % ngữ cảnh ⇒ ghi sổ, gom skill nhỏ, phiên nhánh; xong
  task lớn gộp skill.
- Chưa biết: thời gian thật của khối cứng có khung; máy người dùng đang chạy cách nào (máy này không có `%APPDATA%\TKPCCC`).
- Sổ mốc (chi tiết từng mốc ở các mục dưới; D, E và phần mặc định của B XONG 23/12, xem mục "23/12: PLUGIN TỰ CHỌN" đầu tệp): **A chặn treo — XONG: mã đã commit, bộ thử tới hết file không hồi quy, review 0 CHẶN; NỢ 5 NÊN SỬA của review — xem mục "18/12 ~13:55 (lượt 4)" dưới** (18/12 ~13:55; nợ 2–5 + 3 NÊN SỬA XONG 19/12 ~15:40; nợ 1: CHẶN K6 của review lần 3 ĐÃ ĐÓNG 19/12 ~16:15, review lần 4 CÒN 1 CHẶN K7C / K7A + 1 NÊN SỬA ⇒ nợ 1 CHƯA XONG; người dùng CHỌN 21/12 cách (2) vá theo láng giềng: mục "21/12 ~09:05" dưới; 21/12 ~09:50 vá láng giềng XONG MÃ `6666fe7` + 3 bộ thử đạt, NHƯNG đo bản thật ra biến thể thứ 6 (`truonghoc` 93,78 | 92,12, có sẵn từ `ceb6efa`) ⇒ nợ 1 VẪN CHƯA XONG, DỪNG vá, mục "21/12 ~09:50" dưới; NGƯỜI DÙNG CHỌN 21/12 ~10:00 cách (1) cảnh báo: mục "21/12 ~10:00" dưới; **nợ mốc A — XONG 21/12 ~10:50**: thiếu `hop` mà khung còn lọc đối tượng ⇒ `canh_bao`, 3 bộ thử đạt, review lần 5 0 CHẶN, mục "21/12 ~10:50" dưới) · C cổng hồi quy đa giác —
  **C — XONG** (19/12 ~10:20: cổng đã siết, review lần 1 3 CHẶN đã sửa, review lần 2 0 CHẶN; lệnh `node 07_CAD\04_KIEM_THU\cong_vung.cjs` mã thoát 0; mục "19/12 ~10:20" dưới) · D = (5b) + (6) mục 16/12 tối — DỞ (21/12 ~12:00: (5b) soát xong, mã plugin không sửa, 7 / 8 chỗ ĐÚNG, chỗ (a) hành lang trường học 55,4 CHỜ NGƯỜI DÙNG; (6) CHƯA; mục "21/12 ~12:00" dưới; 21/12 ~14:00: người dùng CHỐT (a) "Không cần vùng", `cad-review` 1 CHẶN / 3 NÊN SỬA ⇒ CHƯA XONG, DXF vòng 4 + (k)–(p) CHƯA, mục "21/12 ~14:00" dưới; 21/12 ~15:15: CHẶN 1 sửa MỘT PHẦN (cầu góc chữ L 2,62 m hết, mã `OGocL`, 3 bộ thử đạt; còn cầu giả thứ hai 3,87 m dạng khác; review hẹp CHƯA vì tuần Fable 96 %) ⇒ CHƯA XONG, mục "21/12 ~15:15" dưới) · B mặc định khối cứng + soát nhanh — CHƯA · E sửa skill / agent / tài liệu + gộp skill nhỏ — CHƯA.
- Mốc A 18/12 (`cad-lap-trinh`): bản vá `12_KET_QUA/KHOI_CUNG_12_12/moc_A/moc_A.patch` (7 file, +120 / −10, KHÔNG đụng `Lenh.cs`; `git apply --check` trên
  HEAD `4e769d3` đạt; C# 5 biên dịch `Cad.dll` + `UI.dll` exit 0), báo cáo đủ `moc_A/moc_A_bao_cao.md`. Sửa: `KhoiCung.cs`, `NhanVung.cs` (`KiemEsc` theo bộ
  đếm), `Rai.cs` (khung bắt buộc, hạn giờ, in "N đối tượng, khung W × H", ngưỡng), `10_TIEN_ICH/cad/TienIch.cs` (`PCCC_DIENTICH` từ khoá `Vung`),
  `10_TIEN_ICH/ui/BangTienIch.cs` (nút SP gửi `PCCC_DIENTICH\nVung\n`, thôi `_.BOUNDARY`), `06_VE_TU_DONG_AI/cad/Cau.cs` (bận ⇒ "AutoCAD đang chạy gói
  trước, chờ"), `04_KIEM_THU/chay_thu.ps1` (ca (a) không `hop` = có `hop`, ca (b) hạn giờ nhỏ ⇒ "quá giờ"). Ngưỡng `PCCC_RAI` gõ tay tạm chốt 25 000 đối
  tượng, cạnh khung 250 m (lớn nhất 8 bản theo `kq.json` 16p: trường học 7712 đối tượng, khung 87 × 97 m).
- **CHẶN (chờ người dùng)**: máy này (C:\Users\ADMIN, repo trên Google Drive D:) accoreconsole KHÔNG nạp được DLL nào ("Unable to load ... assembly"):
  profile AutoCAD 2021 `SECURELOAD = 1`, `TRUSTEDPATHS = D:\TOOL\lisp`, bộ thử NETLOAD từ `%TEMP%\tkpccc_thu_*`. Đây là thiết lập an ninh: Claude KHÔNG
  tự đổi, không đi đường vòng. **Người dùng CHỌN 18/12: THƯ MỤC TIN CẬY** — người dùng tự gõ trong AutoCAD `TRUSTEDPATHS` =
  `D:\TOOL\lisp;C:\TKPCCC_THU\...` (KHÔNG đặt `SECURELOAD 0`); Claude sửa bộ thử build vào `C:\TKPCCC_THU` thay `%TEMP%` (`chay_thu.ps1` dòng 11 `$T`,
  `thu_mcp.ps1`, `thu_gui.ps1`, `12_KET_QUA/KHOI_CUNG_12_12/b4/chay.ps1`, `moc_A/chay8.sh`). Phiên làm tiếp: đọc registry (chỉ đọc) xem TRUSTEDPATHS đã có
  `C:\TKPCCC_THU` chưa; chưa có thì nhắc người dùng MỘT lần rồi dừng chờ, không tự ghi registry. Máy cũng KHÔNG có Python: `ban.py` đã viết lại bằng node (`moc_A/ban.js`, `moc_A/chay8.sh`); pytest của gốc repo không chạy được ở máy này.
- CHƯA có: `chay_thu.ps1`, `thu_mcp.ps1`, `thu_gui.ps1`, 8 bản train (số 16p, karaoke L1 14/14), bảng ms trước / sau, review `cad-review`. Chưa biết lọc
  khung trong block có đổi số vùng không; ca (b) chưa thử thứ tự dấu nhắc; đường `MatKhoiCung` chọn không quét khung chưa có ca riêng.
- 18/12 ~11:15 (phiên điều phối mốc A; giờ theo commit `f8cf8a9` 11:16), phần KHÔNG cần cổng đã xong: (a) bộ thử build vào `C:\TKPCCC_THU\tkpccc_*` thay `%TEMP%` (một dòng `$T` ở
  `chay_thu.ps1`, `thu_mcp.ps1`, `thu_gui.ps1`); (b) bản vá ĐÃ ÁP vào cây chung (`git apply` sạch trên `84cf11d`), CHƯA commit; `Cad.dll` + `UI.dll`
  biên dịch exit 0 trên cây chung (kể cả 22 file `20_Tinh_PCCC/*/cad` chưa commit của phiên khác: `chay_thu.ps1` build cả chúng); (c) công cụ 8 bản:
  `sh moc_A/chay8.sh <tên> [gốc cây mã]` chép `ban.js`, `build.ps1`, `ref16p/` (số chuẩn 16p), `b4/chay.ps1`, `PCCC_Blocks.dwg` vào `C:\TKPCCC_THU\b4`
  rồi build + chạy ở đó, ghi `moc_A/<tên>_8ban.txt` (`b4/chay.ps1` không phải sửa: `$T = $PSScriptRoot`); (d) hai bản mã để đo, là ảnh chụp
  `84cf11d` bằng `git archive 84cf11d -- ':(glob)07_CAD/**/*.cs' 03_DU_LIEU/vat_tu.json 03_DU_LIEU/khoang_cach_rai.json | tar -x -C <thư mục>` (không
  worktree, không đụng `.git`): "trước" = ảnh + `node moc_A/truoc.js <thư mục>` (CHỈ Stopwatch `thu_net`, `nen_khoi`), "sau" = ảnh +
  `git apply --exclude='*.ps1' moc_A.patch`; cả hai biên dịch đạt; (e) CỔNG vẫn đóng ~11:10: registry `TRUSTEDPATHS = D:\TOOL\lisp`, NETLOAD
  `C:\TKPCCC_THU\b4\TKPCCC.Cad.dll` trong accoreconsole ⇒ "Unable to load ... assembly". Đã nhắc người dùng MỘT lần, dừng chờ.
- 18/12 ~11:30 (phiên điều phối mốc A, lượt 2; commit `be405cc` 11:31), ĐÃ XONG: (a) CỔNG MỞ: registry `TRUSTEDPATHS = "= D:\TOOL\lisp;C:\TKPCCC_THU\..."`, `SECURELOAD = 1`;
  accoreconsole NETLOAD `C:\TKPCCC_THU\b4\TKPCCC.Cad.dll` đạt (`PCCC_HELP` in đủ lệnh). (b) ĐO 8 bản (17 tầng, có khung `hop`, chạy một mình):
  bản vá "Y HET" số 16p 8/8 (karaoke L1 14/14 giữ nguyên); bản "trước" (HEAD `84cf11d` + chỉ Stopwatch) và bản "sau" (bản vá) cho vùng + log Y HỆT nhau
  (so file `moc_A/truoc_8ban.txt` với `moc_A/sau_8ban.txt`, bỏ dòng `thoi_gian`). Lọc khung ở mọi cấp block KHÔNG đổi số vùng ⇒ giữ nguyên, không phải
  nới lề. Bảng ms (trước / sau; `KiemEsc` theo bộ đếm không làm chậm, lệch ±2–3 % là nhiễu; bảng 17 tầng ở `12_KET_QUA/KHOI_CUNG_12_12/moc_A/bang_ms.md`):
  | Bản (số tầng) | Đối tượng lớn nhất / tầng | `ThuNet` ms | `DungNenKhoi` ms | Dựng phòng tổng ms |
  |---|---|---|---|---|
  | nhapho (2) | 446 | 177 / 161 | 312 / 298 | 669 / 621 |
  | hoanganh2 (2) | 616 | 271 / 274 | 3364 / 3433 | 3797 / 3862 |
  | hoangyen (1) | 453 | 196 / 189 | 351 / 347 | 677 / 660 |
  | karaoke (2) | 495 | 304 / 318 | 761 / 753 | 1215 / 1225 |
  | truonghoc (1) | 7712 | 663 / 635 | 1347 / 1399 | 2427 / 2427 |
  | hoanggia (5) | 968 | 611 / 651 | 1688 / 1766 | 2500 / 2632 |
  | karaokesv (3) | 479 | 176 / 193 | 954 / 1011 | 1281 / 1360 |
  | hunghoa (1) | 445 | 88 / 105 | 282 / 296 | 499 / 540 |
  | Cộng 17 tầng | | 2486 / 2526 | 9059 / 9303 | 13065 / 13327 |
  Ngưỡng `PCCC_RAI` gõ tay GIỮ 25 000 đối tượng, cạnh khung 250 m: bản lớn nhất (trường học 7712 đối tượng, khung 87 × 97 m) dựng 2,4 s; gấp 3,2 lần số
  đối tượng thì phần O(n²) (`DungNenKhoi` 1,4 s) ước ≈ 15 s, còn dưới hạn 75 s. Chưa có bản vẽ nào > 8000 đối tượng để đo thật.
- **CHẶN MỚI 18/12 (bộ thử, không phải mã mốc A)**: máy này KHÔNG có Python (`python` chỉ là lối tắt Microsoft Store) mà `04_KIEM_THU/chay_thu.ps1` gọi
  `python -I ... pdf_ti_le.py` / `tao_pdf_mau.py` (cần PyMuPDF) ở dòng 173, 212, 501; `$ErrorActionPreference = 'Stop'` ⇒ bộ thử DỪNG ở dòng 173
  ("Cannot index into a null array") sau 28 ca ĐẠT / 0 LỖI. Baseline 322 ĐẠT / 6 LỖI là số của máy có Python. `thu_mcp.ps1`, `thu_gui.ps1` không gọi Python.
- 18/12 ~12:40 (phiên điều phối mốc A, lượt 3; `cad-lap-trinh` sửa + chạy bộ thử) — mốc A CHƯA ĐẠT, bộ thử lộ HỒI QUY ca kb5:
  (a) `chay_thu.ps1` chạy được trên máy không Python: đầu file dò `python -I -c "import fitz"` ⇒ cờ `$coPy`; không có thì 5 ca PDF in
  `BO QUA (khong co Python) <tên>` (`pdf_ti_le.py ti le PDF mau 1:200`, `pdf_ti_le.py trang 0`, `pdf nhap truc 1-7 = 41000`, `pdf nhap lan hai PDF2_*`,
  `pdf chi khoa sua / co mat khau / hong`), `pdf.json` / `pdf2.json` / `pdf_mk.json` thay bằng gói `dem` để `kb2.scr` giữ thứ tự, cuối file in
  `BO QUA n ca`. Nhánh "có Python" chỉ soát bằng đọc mã. (b) `thu_mcp.ps1` `TAT CA DAT` (11 ĐẠT); `thu_gui.ps1` `TAT CA DAT` (28 ĐẠT, AutoCAD tự tắt).
  (c) Ba lần chạy `chay_thu.ps1` (log + bảng ở `12_KET_QUA/KHOI_CUNG_12_12/moc_A/`: `thu_truoc.log`, `thu_sau.log`, `thu_va.log`, `so_ca.md`):
  | Lần | Mã | ĐẠT / LỖI / BỎ QUA | Tới hết file | Ghi chú |
  |---|---|---|---|---|
  | trước | ảnh HEAD, đường dẫn ASCII | 315 / 6 / 5 | KHÔNG | dừng ở ca mốc A (b) `accoreconsole qua 3 phut (moc A chong treo)`: mã cũ treo đúng chỗ mốc A sửa |
  | sau | cây chung | 285 / 1 / 5 | KHÔNG | dừng `accoreconsole qua 5 phut (ban ve that): ...\kb5.out.txt`; kb5 + 34 ca sau nó (gồm 2 ca mốc A) không chạy |
  | vá | ảnh HEAD + `moc_A.patch`, dữ liệu BỎ `test báo cháy.dwg` | 318 / 6 / 5 | có | 6 LỖI y hệt "trước"; ca mốc A (a), (b) ĐẠT; ca bản vẽ thật không chạy |
  (d) **HỒI QUY do mã mốc A (CHẶN)**: ca kb5 (`test báo cháy.dwg`, `PCCC_RAI` chọn 2 block `Factory 1A4- 1st`) HEAD rải xong 9,8 s; mã mốc A từ chối
  ("Vùng chọn quá lớn (> 25000 đối tượng hoặc cạnh khung > 250 m)", `Rai.cs:1520`, hằng `RAI_TAY_MAX_KHUNG_M = 250` dòng 1575), lệnh thoát sớm nên các
  dòng còn lại của kịch bản rơi vào vòng hỏi "Mã thiết bị cần rải", không tới `_.QUIT` ⇒ quá 5 phút. Chạy riêng kb5 bằng DLL lần "vá" cũng treo ⇒ không
  do file phiên khác. Ngưỡng cạnh khung 250 m chốt từ 8 bản train (lớn nhất 87 × 97 m) SAI cho nhà xưởng; cạnh khung không quyết định thời gian.
  CHƯA đọc số N và W × H thật của kb5.
  (e) 1 ca đổi trạng thái KHÔNG do mã: `pdf trang 99 va trang 0: bao loi, khong goi -PDFIMPORT; loi xep theo i` ĐẠT ở "trước", LỖI ở "sau": bộ thử ghi
  spec bằng `Set-Content -Encoding ascii`, đường dẫn repo có dấu thành `1.PH?NG THI?T K?` (plugin báo "không thấy file"); trên đường dẫn ASCII ca này ĐẠT.
  (f) CHƯA kiểm: 34 ca sau kb5 trên cây chung (kể cả ảnh hưởng 22 file `20_Tinh_PCCC/*/cad` của phiên khác); 5 ca PDF; `cad-review` chưa chạy. Mã mốc A +
  3 file bộ thử vẫn CHƯA commit. Còn thư mục tạm `C:\TKPCCC_THU\kb5_va_566878292` (xoá được).
- VIỆC KẾ mốc A (lượt 4, phiên nhánh fresh; mã giao `cad-lap-trinh`, lệnh AutoCAD chạy MỘT MÌNH, tuần tự):
  (1) Đọc `kb5.out.txt` (dòng "N đối tượng, khung W × H") lấy số thật của kb5, ghi vào đây. Sửa `Rai.cs`: đề xuất BỎ điều kiện cạnh khung khỏi phép chặn
  `PCCC_RAI` gõ tay (giữ 25 000 đối tượng + hạn giờ + Esc + dòng in "N đối tượng, khung W × H", sửa câu báo cho khớp); nếu số đo cho thấy kb5 vượt cả
  ngưỡng đối tượng thì chốt lại ngưỡng theo số đo. Ca kb5 phải rải lại như HEAD (≈ 10 s, cùng số thiết bị).
  (2) Ca `pdf trang 99`: ghi spec bằng mã hoá giữ được dấu (nếu plugin đọc được) HOẶC chứng minh HEAD cũng LỖI y vậy khi chạy từ đường dẫn có dấu
  (khi đó là lỗi có sẵn của bộ thử: ghi sổ, không tính cho mốc A).
  (3) Chạy lại `chay_thu.ps1` trên cây chung tới HẾT file: không ca nào "trước" ĐẠT mà "sau" LỖI (script so `so_ca.ps1`, bảng `so_ca.md`), 2 ca mốc A
  ĐẠT, kb5 ĐẠT. Lỗi lạ ở 34 ca sau kb5 ⇒ nghi file phiên Tính PCCC: tách bằng ảnh HEAD + bản vá với dữ liệu ĐỦ (`TKPCCC_DU_LIEU` = gốc repo).
  (4) Đổi `Rai.cs` ⇒ chạy lại `sh 12_KET_QUA/KHOI_CUNG_12_12/moc_A/chay8.sh sau` (8/8 "Y HET") và `thu_mcp.ps1` (`TAT CA DAT`); `thu_gui.ps1` chỉ chạy lại
  khi đổi `ui/` hoặc `Cau.cs` (và `Get-Process acad` rỗng). Làm lại `moc_A.patch` cho khớp cây.
  (5) `cad-review` MỘT lần trên diff mốc A (6 file mã + `chay_thu.ps1`), sửa điểm CHẶN, chạy lại phần bị ảnh hưởng.
  (6) Ghi "A — XONG" ở sổ mốc, mục LICH_SU, bài học skill; commit CHỈ file mốc A (6 file mã + `chay_thu.ps1`, `thu_mcp.ps1`, `thu_gui.ps1` + sổ + skill;
  KHÔNG commit, stash, reset file phiên Tính PCCC: `Lenh.cs`, `05_NEN_TANG/ui/*`, `BangTraCuu.cs`, `LenhBotChat.cs`, `LenhYoutube.cs`, `build.bat`,
  bundle, `20_Tinh_PCCC/`, `README.md`, `HUONG_DAN_SU_DUNG.md`), `git push origin main`. (7) Phiên nhánh fresh làm mốc C. Kiểm nào không đạt thì ghi
  nguyên văn dòng lỗi, không ghi "XONG". Ảnh mã "trước" đủ cây: `C:\Users\ADMIN\AppData\Local\Temp\claude\s\938030967256\scratchpad\head_truoc`
  (mất thì `git archive HEAD -- 07_CAD 03_DU_LIEU | tar -x -C <thư mục>`), script so ca cạnh đó `so_ca.ps1`.
- 18/12 ~13:55 (lượt 4; `cad-lap-trinh` bước 1–4, `cad-review` một lần) — **mốc A XONG: 0 CHẶN, bộ thử tới hết file, không hồi quy; NỢ 5 NÊN SỬA (f)**:
  (a) kb5 thật: "2 đối tượng, khung 298 × 1172 m" (N = 2) ⇒ BỎ điều kiện cạnh khung + hằng `RAI_TAY_MAX_KHUNG_M` khỏi phép chặn `PCCC_RAI` gõ tay
  (`Rai.cs`): chỉ còn > 25 000 đối tượng (+ hạn giờ, Esc, dòng in "N đối tượng, khung W × H"). Thay mọi chỗ ghi "cạnh khung 250 m" ở trên và trong
  `LICH_SU.md`. kb5 nay: dựng phòng 9353 ms (HEAD 9835), `mat` 22134 = HEAD, rải 1 đầu báo khói / 1 phòng = HEAD.
  (b) Ca `pdf trang 99`: plugin đọc spec `File.ReadAllText(f, Encoding.UTF8)` ⇒ `chay_thu.ps1` ghi 3 spec chứa `$pdfMau` (`pdf.json`, `pdf_sai.json`,
  `pdf2.json`) bằng `-Encoding utf8` (có BOM); ca ĐẠT trên đường dẫn có dấu. `pdf.json`, `pdf2.json` thuộc ca PDF: CHƯA kiểm trên máy có Python.
  (c) `chay_thu.ps1` cây chung lần 4 (`12_KET_QUA/KHOI_CUNG_12_12/moc_A/thu_sau2.log`, 3,5 phút): **319 ĐẠT / 6 LỖI / 5 BỎ QUA, tới hết file**;
  `cad-review` tự chạy lại ra đúng số đó. Không ca nào ĐẠT ⇒ LỖI; 6 LỖI trùng tên 6 LỖI của HEAD (hoc_bao_chay khung 7; khung 6 SPRINKLER;
  TESTVUNGBCHAY quét tầng 1 + lửng; nhà phố gốc INSUNITS 1; nhà phố P.101; Khối cứng 9 (a)–(c)). "Moc A (a)" (thiếu `hop` = có `hop`, 20,65), "Moc A (b)"
  (quá giờ, 55 / 55 đối tượng), kb5 ĐẠT. **5 ca PDF KHÔNG kiểm được (máy không Python).**
  (d) `chay8.sh sau` 8/8 "Y HET"; `thu_mcp.ps1` `TAT CA DAT` (11); `thu_gui.ps1` không chạy lại (lượt 4 không đổi `ui/`, `Cau.cs`; lượt 3: 28 ĐẠT).
  (e) ĐÍNH CHÍNH bảng lượt 3: lần "trước" dừng ở ca (b) KHÔNG phải "mã cũ treo": HEAD dựng `tga.dwg` 219 ms; HEAD chưa có câu hỏi hạn giờ nên kịch
  bản hết câu trả lời ở dấu nhắc "Bấm điểm" (review chạy lại xác nhận).
  (f) **NỢ mốc A — 5 NÊN SỬA của `cad-review`, CHƯA sửa (đề xuất làm ngay sau mốc C: có cổng hồi quy rồi mới đụng khung)**:
  1. `NhanVung.cs:4320-4322` `vung_tu_dong` `cach:"khoi"` thiếu `hop`: tường cách mọi điểm bấm > 30 m bị lọc ⇒ phòng 80 × 80 m báo "không có mặt kín
  bao điểm" (có `hop` ra 6336,16 m²; HEAD đọc cả model space ra vùng). Đúng runbook ± 30 m nhưng ĐỔI kết quả phòng lớn. Sửa: khung tự đặt không ra
  mặt thì nới khung thử lại; ít nhất câu lỗi ghi "thiếu hop: chỉ đọc ± 30 m quanh điểm, thêm hop".
  2. `NhanVung.cs:355`, `405-410`: `KiemEsc()` ném giữa đệ quy `ThuNet`, đối tượng `Explode` trong `con` không `Dispose` (rủi ro sập khi finalizer
  chạy; 3 lần thử chưa sập). Sửa: try/finally Dispose hết `con`.
  3. `Cau.cs:65-73` + `06_VE_TU_DONG_AI/mcp/Mcp.cs:203,207`: gói chiếm luồng UI (đúng ca treo) thì `Timer` không kêu, MCP vẫn trả "AutoCAD đang
  bận..." / "Quá thời gian chờ...", việc gửi lại chạy ngay sau gói trước ⇒ yêu cầu "MCP hết giờ trả 'AutoCAD đang chạy gói trước'" CHƯA đạt ở ca đó
  (theo đọc mã, chưa thử AutoCAD thật). Sửa: `Mcp.cs` thấy file trong `HangDoi.Dang` thì trả câu đó + 1 ca `thu_mcp.ps1`.
  4. `chay_thu.ps1:2583-2607`: 2 ca mới kiểm lỏng ((b) hạn −1 dừng ở `KiemEsc` có sẵn từ HEAD `NhanVung.cs:3680`: bỏ 7 điểm dừng mới ca vẫn ĐẠT;
  (a) không chứng minh khung có lọc). Chưa có ca cho lọc trong block (`KhoiCung.cs:926-932`), ngưỡng > 25 000 (`Rai.cs:1520`), từ khoá `Vung`
  (`TienIch.cs:266-289`). Sửa: lượt hạn 0,05 s, ca block lồng có phần xa khung, kịch bản `PCCC_DIENTICH` + `Vung` rồi `doc` `PCCC_VUNG`, ca vượt ngưỡng.
  5. `chay_thu.ps1:11`, `thu_mcp.ps1:10`, `thu_gui.ps1:33` viết cứng `C:\TKPCCC_THU` (thư mục tin cậy người dùng chọn cho máy này): đổi sang biến
  môi trường + 1 dòng tài liệu.
  GHI CHÚ review (xét cùng lúc): `Rai.cs:1564-1570` quá hạn rồi thì mọi lỗi (cả Esc, lỗi thật) thành "quá giờ"; `Rai.cs:1506-1526` phép chặn
  > 25 000 nên đặt ngay sau khi chọn (dòng 1334), ngưỡng đếm thô (tầng đã explode > 25 000 bị từ chối); nút SP `VungTaiDiem` chưa khung / hạn giờ
  (mốc B); `chay_thu.ps1:17` có Python mà hỏng PyMuPDF cũng thành `BO QUA` rồi `TAT CA DAT`; tài liệu chưa ghi `hop` / ± 30 m
  (`01_TRI_THUC_VE/TU_VUNG.md:48`, `18_MCP/TU_VUNG.md:48`) và từ khoá `Vung` / nút SP (`HUONG_DAN_SU_DUNG.md:142`, `README.md:87`: mốc E). CHƯA kiểm:
  nhánh `Cau.cs` trên AutoCAD thật, lọc trong block xoay / tỉ lệ lệch, các pha `DungNenKhoi` không điểm dừng (`KhoiCung.cs:92-105`).
- VIỆC KẾ (18/12 ~13:55; cửa sổ 5 giờ 99 %, reset 15:00 giờ máy ⇒ phiên nhánh fresh hẹn 15:05): **mốc C** (cổng hồi quy đa giác; runbook skill
  `tkpccc-chon-vung`; máy không Python ⇒ script so IoU bằng node hoặc PowerShell) ⇒ NỢ mốc A (f) 1–5 ⇒ D ⇒ B ⇒ E.
- 18/12 ~16:05 (phiên điều phối mốc C; `cad-lap-trinh` một lượt ≈ 16 phút) — **mốc C CHƯA XONG: cổng chạy được, mã đã commit; CÒN siết cổng, dòng
  `README.md`, `cad-review`** (dừng vì ngữ cảnh phiên 46 %, luật 40 %):
  (a) Baseline sau lần gộp `0d33572` (16 commit phiên Tính toán PCCC), TRƯỚC khi sửa: `chay_thu.ps1` 319 dòng ĐẠT / 6 LỖI / 5 BỎ QUA, tới hết file; 6 tên
  LỖI y hệt `moc_A/thu_sau2.log` (log `12_KET_QUA/KHOI_CUNG_12_12/moc_C/thu_truoc.log`; đếm dòng có chữ `DAT`, agent đếm cách khác ra 318).
  (b) Thêm `04_KIEM_THU/cong_vung.cjs` (`.cjs` vì `package.json` gốc đặt `"type":"module"`; tự build như `chay_thu.ps1` vào
  `C:\TKPCCC_THU\tkpccc_cong_vung`, mỗi DWG một accoreconsole; cờ `--tu_thu`, `--dll <file>`, `--ghi_chup`) và `04_KIEM_THU/cong_vung/dap_an.json`
  (ngưỡng IoU 0,9; nhóm `duyet` 5 ca, đích giữ nguyên như nguồn `train/dich.py` + `vung_mau_nguoi_dung.json`; nhóm `chup` 12 tầng còn lại của 8 bản =
  kết quả máy 18/12, CHƯA ai xem). Sửa `06_VE_TU_DONG_AI/cad/Spec.cs`: `doc gi:"vung"` thêm cờ `du_dinh:true` (trả đủ đỉnh; mặc định vẫn 12, bị cắt
  thì nay thêm `dinh` = tổng số đỉnh), `01_TRI_THUC_VE/TU_VUNG.md` dòng `doc`, `chay_thu.ps1` ca "doc vung 16 dinh" (ca `cat:true` cũ đổi chỉ số
  `doc` 3 ⇒ 5). KHÔNG đổi lõi nhận vùng. Báo cáo agent: `12_KET_QUA/KHOI_CUNG_12_12/moc_C/bao_cao.md`.
  (c) Lệnh cổng (từ gốc repo): `node 07_CAD\04_KIEM_THU\cong_vung.cjs`. Phiên điều phối tự chạy lại ~16:00: 78 giây, mã thoát 0, `TONG duyet: DAT 5
  LOI 0 BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0`. Bảng `duyet`: karaoke T1 14/14, L1 14/14, Hoàng Yến T1 23/26 (3 LỆCH IoU 0,512 / 0,794 / 0,822),
  **HA2 T2 14/14 (đích runbook 13/14)**, nhà phố T1 7/9 (LỆCH bếp 0,264, P.102 0,736; THỪA máy 5,30 m²).
  (d) **KHÁC ĐÍCH runbook, chưa coi là đạt "bảng đúng đích"**: đích 14 / 14 / 23 / 13 / 7 của sổ đo bằng tiêu chí cũ (|m²| ≤ 0,05 + hộp bao ≤ 60 mm), không
  phải IoU. KHÔNG có ngưỡng IoU chung nào ra đúng 5 số đó: HA2 13/14 cần ngưỡng > 0,985 (khu X 74,93 / 73,71), nhà phố 7/9 cần ≤ 0,933. IoU tốt nhất
  từng vùng đích chia hai cụm ≤ 0,822 và ≥ 0,933 ⇒ agent đặt 0,9. HA2 ra 14 vì khu X IoU 0,985 (người dùng 15/12 đã chốt khu X máy đúng). Nhà phố
  7/9 TRÙNG SỐ nhưng khác nghĩa: tiêu chí cũ trên máy nay ra **6/9**; cổng đếm P.giặt (đích 3,71 / máy 3,46, IoU 0,933) là KHỚP dù đây là lệch đã
  biết (mốc D). CHƯA tra vì sao 16/12 ghi 7/9 mà nay tiêu chí cũ ra 6. Yếu điểm: ngưỡng 0,9 ⇒ vùng hỏng < 10 % không bị bắt, kể cả nhóm `chup`
  ⇒ CHƯA đủ nhạy để làm cổng hồi quy.
  (e) Kiểm sau sửa (agent chạy, phiên điều phối đếm lại log): `chay_thu.ps1` 320 dòng ĐẠT / 6 LỖI / 5 BỎ QUA (`moc_C/thu_sau.log`; +1 = ca mới, 6 tên
  LỖI như trước); `thu_mcp.ps1` `TAT CA DAT` (`moc_C/thu_mcp.log`); tự thử IoU 5/5; nhánh `BO QUA` (thiếu DWG) và `LOI` (nâng `dich`) đã thử bằng sửa
  tạm đáp án. CHƯA: `cad-review`, `build.bat`, `thu_gui.ps1` (không đổi `ui/`), 5 ca PDF (máy không Python), polyline có cung (so như dây cung).
  (f) Thứ tự sau mốc C: phiên `local_78184fe9` ("CAD mốc A: chặn treo") chuyển lời 18/12: nó hỏi "Sửa nợ khung ± 30 m sau mốc C ... hay sửa ngay
  trước C?", người dùng trả lời nguyên văn "Sau mốc C" TRONG PHIÊN ĐÓ (transcript phiên đó có tin riêng "Sau mốc C"; người dùng không gõ ở phiên
  mốc C; phiên `local_b96f9fcc` nói trong phiên nó người dùng chưa trả lời). ⇒ C ⇒ nợ A (nợ 1 khung ± 30 m trước) ⇒ D ⇒ B ⇒ E.
- VIỆC KẾ (18/12 ~16:05, phiên nhánh fresh; mã giao `cad-lap-trinh`, lệnh AutoCAD MỘT MÌNH; đọc skill `tkpccc-chon-vung` mục "Bài học mốc C"):
  1. Siết cổng, chỉ sửa `cong_vung.cjs` + `dap_an.json` (không đổi plugin): nhóm `chup` GIỮ khi số vùng bằng nhau và mọi vùng IoU ≥ 0,995, không
  thì `DOI`; nhóm `duyet` mỗi vùng đích lưu `iou` đo 18/12, nay tụt > 0,005 ⇒ dòng `TUT` + ca `LOI` (mã thoát 1), tăng > 0,005 ⇒ `TANG` (báo cập
  nhật đáp án); lưu số vùng THỪA từng ca, nhiều hơn ⇒ `LOI`; vùng khớp IoU < 0,99 in `KHOP YEU` (P.giặt, khu X). Thử nhánh `TUT` bằng sửa tạm.
  Tra nhà phố: in 9 vùng đích (m² đích / máy / IoU), so `moc_A/ref16p/ban_nhapho.md` và mục 16/12 để biết vì sao tiêu chí cũ 7 ⇒ 6; ghi đích
  cuối cùng kèm lý do, không sửa đích cho khớp máy.
  2. Thêm 1 dòng `07_CAD/README.md` cho `04_KIEM_THU/cong_vung.cjs` + `cong_vung/` (README đang có diff phiên khác: chỉ commit phần mình bằng
  `git apply --cached`). Skill mục "Kiểm trước khi báo xong" thêm lệnh cổng.
  3. `cad-review` MỘT lần (diff các file mốc C từ `0d33572`): 0 CHẶN ⇒ ghi "C — XONG" ở Sổ mốc + `LICH_SU.md`; đổi plugin thì chạy lại
  `chay_thu.ps1` (320 / 6 / 5) + `thu_mcp.ps1`.
  4. Rồi NỢ mốc A (f) 1–5 (nợ 1 trước) ⇒ D ⇒ B ⇒ E.
- 19/12 ~10:20 (phiên điều phối làm nốt mốc C; `cad-lap-trinh` 2 lượt, `cad-review` 2 lượt) — **mốc C XONG: cổng đã siết, review lần 2 0 CHẶN**:
  (a) Siết cổng: chỉ sửa `04_KIEM_THU/cong_vung.cjs` (nay 211 dòng) + `04_KIEM_THU/cong_vung/dap_an.json`; plugin và lõi nhận vùng KHÔNG đổi; đa giác đích y hệt
  `41a3b4c` (so sâu, bỏ khoá `iou` / `thua` / `n_may` / `ghi_chu`). Nhóm `chup`: `GIU` khi số vùng bằng nhau và mọi vùng ghép một-một IoU ≥ 0,995, không
  thì `DOI` + mã thoát 1. Nhóm `duyet`: mỗi vùng đích lưu `iou` (đo 19/12), tụt > 0,005 ⇒ `TUT` + ca `LOI` (mã thoát 1); tăng > 0,005 ⇒ `TANG` + dòng
  `NHAC`; lưu `thua` (vùng máy ngoài mọi đích) + `n_may` (số vùng máy), nhiều hơn ⇒ `LOI`; khớp (≥ 0,9) mà < 0,99 ⇒ `KHOP YEU`. Ngưỡng CHUNG mọi ca.
  Cờ mới `--ghi_iou` (ghi lại `iou` / `thua` / `n_may` sau khi người xem); `--ghi_*` từ chối ghi khi lượt chạy có ca hỏng.
  (b) Review lần 1 (`12_KET_QUA/KHOI_CUNG_12_12/moc_C/review.md`): 3 CHẶN / 4 NÊN SỬA / 4 GHI CHÚ, cả 3 CHẶN ở `cong_vung.cjs`: (1) không có `kq.json`
  (accoreconsole lỗi, NETLOAD hỏng) ra `BO QUA` mã thoát 0; (2) bước quét `BUOC = 20` mm làm IoU sai hơn ngưỡng 0,005 (lọt cạnh dời 19 mm, báo giả khi
  dời 1 mm); (3) không bắt vùng máy THÊM chạm đích (17 vùng thay 14 vẫn `DAT`). Đã sửa mục 1–9 (`BUOC = 1`, `n_may`, hàm `ketQua` đọc `loi` / `con`,
  thiếu `iou` ⇒ `LOI`, `r.status !== 0` + xoá DLL cũ trước build, NaN ⇒ 0); `--ghi_iou` lại sau `BUOC = 1`: `iou` đổi tối đa 0,003. KHÔNG làm mục 10
  (8 DWG mẫu nằm ngoài repo ⇒ máy khác 17 ca `BO QUA`, mã thoát 0; thư mục chạy `C:\TKPCCC_THU\tkpccc_cong_vung` cố định, hai lượt cùng lúc ghi đè nhau)
  và mục 11 (`chay_thu.ps1` chưa gọi `--tu_thu`). Review lần 2 (`moc_C/review_2.md`, chỉ soát phần sửa, cùng agent): **0 CHẶN** / 1 NÊN SỬA / 3 GHI
  CHÚ. NÊN SỬA (`--dll` trỏ đúng file trong thư mục chạy thì bị xoá trước khi chép) phiên điều phối đã sửa (xoá chỉ ở nhánh build) + chạy thử mã thoát 0;
  2 ghi chú tài liệu (README, `ghi_chu`) đã sửa. CÒN 2 GHI CHÚ chưa sửa: ca `chup` không kết quả đếm vào cột `DOI` của dòng `TONG` (dòng ca vẫn in
  `LOI`, mã thoát đúng); spec lỗi cả gói in "khong co ket qua", mất `ly_do`.
  (c) Bảng cổng 19/12 (phiên điều phối tự chạy sau lần sửa cuối, `moc_C/cong_cuoi.log`, 93 giây, mã thoát 0; `--tu_thu` 36 phép đạt):
  `karaoke T1: KHOP 14/14 KHOP YEU 0 LECH 0 THUA 0 MAY 14` · `karaoke L1: KHOP 14/14 KHOP YEU 0 LECH 0 THUA 0 MAY 14` · `hoangyen T1: KHOP 23/26 KHOP
  YEU 0 LECH 3 THUA 0 MAY 26` · `hoanganh2 T2: KHOP 14/14 KHOP YEU 1 LECH 0 THUA 0 MAY 14` · `nhapho T1: KHOP 7/9 KHOP YEU 1 LECH 2 THUA 1 MAY 9` ·
  `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0`. Thử lỗi: `--dll <file rác>` ⇒ mã thoát 1 (`duyet LOI 5`, `chup DOI 12`,
  `moc_C/cong_dll_rac.log`); agent thử nâng `iou` lưu ⇒ `TUT` mã 1, hạ `n_may` / bỏ `iou` ⇒ `LOI` mã 1, hụt vùng chụp 100 mm ⇒ `DOI` mã 1.
  (d) So đích sổ 14 / 14 / 23 / 13 / 7: karaoke T1 14, L1 14, Hoàng Yến 23 TRÙNG (3 LỆCH Hoàng Yến IoU 0,512 / 0,794 / 0,825). **HA2 T2 cổng 14/14,
  sổ 13**: khu X đích 74,93 / máy 73,71 IoU 0,985 ≥ 0,9 nên cổng đếm khớp và in `KHOP YEU`; tiêu chí cũ (|m²| ≤ 0,05 + hộp bao ≤ 60 mm) vẫn ra 13/14
  (cổng in kèm dòng "tieu chi cu"); người dùng 15/12 đã chốt khu X máy đúng. **Nhà phố T1 cổng 7/9 nhưng khác nghĩa sổ**: 7 của cổng gồm P.giặt (đích
  3,71 / máy 3,46, IoU 0,933, `KHOP YEU`); tiêu chí cũ ra 6/9. Đã tra: "7/9" ngày 16/12 là ĐẾM TAY (9 trừ bếp + P.102, coi P.giặt khớp vì lệch đã
  biết), không phải máy chấm; P.giặt chưa lần nào qua tiêu chí cũ (máy 2,73 ⇒ 3,26 ở `d1d5900` ⇒ 3,46 ở `a92b36a`) ⇒ KHÔNG hồi quy, 16/12 theo tiêu
  chí cũ cũng là 6/9. Đích giữ nguyên 9 vùng, không sửa cho khớp máy. Còn LỆCH (việc mốc D): bếp IoU 0,266 (máy 20,42 m², đích 5,43), P.102 0,736,
  THỪA 1 vùng máy 5,30 m².
  (e) Cung: đích 642 đỉnh đều bulge 0; `doc gi:"vung"` không trả bulge, m² máy (`pl.Area`) lệch diện tích dây cung tối đa 0,0052 trên 260 vùng ⇒ chưa có
  cung. Script ghi `shortcut:` + dòng `CUNG?` tự báo khi lệch > 0,02 (lúc đó mới thêm bulge vào `doc`, tức đổi plugin).
  (f) Kiểm: `chay_thu.ps1` (`cad-review` chạy 19/12 9:51, phiên điều phối đếm lại `moc_C/thu_review.log`): 320 dòng ĐẠT / 6 LỖI / 5 BỎ QUA, tới hết
  file, 6 tên LỖI y hệt `moc_C/thu_sau.log`; `thu_mcp.ps1` `TAT CA DAT` (`moc_C/thu_mcp_review.log`). Sau 2 lượt đó chỉ đổi `cong_vung.cjs`,
  `dap_an.json`, `README.md` (plugin không đổi). CHƯA kiểm: chạy thật các nhánh `kq.loi` / `con` / hết giờ 400 s / `csc.exe` hỏng (chỉ phép tự thử +
  đọc mã); `--ghi_chup` chưa chạy thật; `build.bat`, `thu_gui.ps1` (không đổi `ui/`); 5 ca PDF (máy không Python). Nhóm `chup` 12 ca vẫn CHƯA ai xem.
  `iou` lưu đo bằng DLL build từ cây làm việc chung (HEAD `41a3b4c` + diff chưa commit của phiên khác; lõi nhận vùng không có diff).
  (g) Skill `tkpccc-chon-vung` CHƯA cập nhật: auto mode của app CHẶN lệnh sửa `07_CAD/.claude/skills/tkpccc-chon-vung/SKILL.md` (không nêu lý do; phiên
  này không lách). Bài học ghi tạm ở đây, mốc E gộp vào skill (hoặc khi người dùng cho phép sửa): (1) bước quét IoU phải ≪ ngưỡng × chiều cao phòng:
  `BUOC` 20 mm sai tới 20 / H mỗi cạnh ngang, dùng 1 mm (17 ca chỉ 2,2 giây); (2) cổng hồi quy: "không có kết quả" = `LOI`, chỉ thiếu DWG = `BO QUA`;
  so cả SỐ vùng máy, không chỉ vùng thừa ngoài đích; lệnh ghi đáp án từ chối khi lượt chạy có ca hỏng; (3) số "khớp" trong sổ có thể là đếm tay:
  trước khi coi là hồi quy, in từng vùng và chấm lại đúng tiêu chí trên commit cũ; (4) soát lại phần sửa CHẶN bằng `SendMessage` tới CÙNG agent review
  (giữ ngữ cảnh, không chạy lại `chay_thu.ps1` khi plugin không đổi) rẻ, và đã bắt 1 lỗi mới do phần sửa; (5) skill mục "Kiểm trước khi báo xong" còn
  ghi baseline 322, đúng là 320 dòng ĐẠT / 6 LỖI / 5 BỎ QUA; thêm lệnh cổng: sửa lõi nhận vùng thì `node 07_CAD\04_KIEM_THU\cong_vung.cjs` phải mã
  thoát 0, không `TUT` / `DOI`; (6) phiên điều phối: 2 lượt viết mã + 2 lượt review đưa ngữ cảnh 29 % ⇒ 44 %, cửa sổ 5 giờ 0 % ⇒ 37 %.
- VIỆC KẾ (19/12 ~10:20, phiên nhánh fresh; mã giao `cad-lap-trinh`, lệnh AutoCAD MỘT MÌNH): NỢ mốc A (f) 1–5 theo mục "18/12 ~13:55 (lượt 4)" (nợ 1
  khung ± 30 m trước) ⇒ D ⇒ B ⇒ E. Mỗi lần đổi lõi nhận vùng: chạy `node 07_CAD\04_KIEM_THU\cong_vung.cjs` (mã thoát 0; có `TANG` / `NHAC` thì người
  xem rồi mới `--ghi_iou`) + `chay_thu.ps1` (320 / 6 / 5) + `thu_mcp.ps1`. Việc nhỏ còn treo của mốc C: 2 GHI CHÚ review lần 2, mục 10 / 11 review lần
  1, cập nhật skill (g).
- 19/12 ~10:45 (phiên điều phối nợ mốc A; `cad-lap-trinh` một lượt ≈ 13 phút) — **nợ (f) 1 khung ± 30 m: XONG MÃ + KIỂM, CHƯA review; nợ (f) 2–5 CHƯA làm**:
  (a) Mã: hàm mới `NenKhoiQuanhDiem(db, tr, xem, ps, out leM)` (`07_KIEN_TRUC/cad/KhoiCung.cs` ~352–365): khung = các điểm bấm ± 30 m, dựng nền một
  lần; còn điểm ra đúng lý do "không có mặt kín" (hằng mới `KHONG_MAT_KHOI`, chữ giữ nguyên) thì nới ± 60 / 120 / 240 m, dừng sớm khi
  `NenKhoi.NgoaiKhung == 0` (trường mới: đếm đối tượng bị lọc khung ở 2 chỗ lọc của `DocKhoi`, cấp ngoài + trong block; không dùng EXTMIN / EXTMAX vì
  dễ cũ trong accoreconsole). `OpVungTuDong` (`NhanVung.cs` ~4318–4333) gọi hàm này CHỈ khi `cach:"khoi"` thiếu `hop`; vẫn còn điểm không mặt mà khung
  chưa trùm hết ⇒ câu lỗi thêm `; thiếu "hop": chỉ đọc ± 240 m quanh các điểm, thêm "hop" bao cả tầng`. Ca thường (± 30 m đủ mặt) không thêm lần
  dựng; có `hop` / `cach:"cu"` y cũ; điểm trong tường / ô cửa không nới. Không thêm hạn giờ riêng: mọi lần dựng chung `hanChot` của gói + `KiemEsc`
  trong `DocKhoi`.
  (b) Rà chỗ khác: `MatKhoiCung` (`KhoiCung.cs` ~301) khung theo hộp tập chọn; `PCCC_DIENTICH` từ khoá `Vung` (`TienIch.cs:281`) gọi `VungTaiDiem`
  (`NhanVung.cs:3528`, không khung ± 30 m, tự nới 10 ⇒ 100 m ở `:3543-3572`); `Rai.cs` ~1498 khung theo tập chọn ⇒ không sửa. Chỉ `OpVungTuDong` lấy
  khung theo điểm bấm.
  (c) Ca mới `chay_thu.ps1` "No moc A (f) 1" (file `kc80`, ngay sau khối Moc A): phòng 80 × 80 m, 4 tường `tuong` rời dày 200; không `hop` = có `hop`
  = 6368,04 m²; điểm cách phòng 360 m ⇒ 1 lỗi có "240 m quanh ... "hop"", layer vẫn 1 vùng. Phép bỏ điểm sửa (bản chép mã ở scratchpad, `return n`
  ngay lần đầu): ca LỖI ("không có mặt kín ... chỉ đọc ± 30 m") ⇒ ca bắt đúng điểm sửa. **KHÁC sổ**: không ra 6336,16 của review (= tường dày 400):
  agent báo tường dày 400 vẽ bằng `tuong` / `net` kín KHÔNG thành khối cứng kể cả có `hop` (phòng 8 m dày 400 cũng hỏng) — CHƯA xem nguyên nhân, chưa
  đối chiếu cách review dựng ca 6336,16 (`moc_A` review); giao `cad-review` soát.
  (d) Kiểm (agent chạy, log `12_KET_QUA/KHOI_CUNG_12_12/no_A/`; phiên điều phối KHÔNG tự chạy lại): cổng `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup:
  GIU 12 DOI 0 BO QUA 0 | 92 giay`, mã thoát 0, không dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY` (`cong.log`); `chay_thu.ps1` 321 dòng ĐẠT
  (320 + ca mới) / 6 LỖI / 5 BỎ QUA tới hết file, 6 tên LỖI trùng `moc_C/thu_review.log` (`thu.log`); `thu_mcp.ps1` `TAT CA DAT` 11 ca (`mcp.log`).
  CHƯA: `cad-review`; đo thời gian nới khung trên bản thật nhiều tờ (xấu nhất 4 lần dựng nền, chặn bởi hạn 75 s của gói); ca thật cho việc điểm đã có
  mặt ở ± 30 m bị dựng lại trên nền rộng khi điểm khác phải nới; 5 ca PDF (máy không Python); `build.bat`, `thu_gui.ps1` (không đổi `ui/`).
  (e) Dừng ở đây theo QUY TẮC SỐ 1: ngữ cảnh phiên 39 % (mở phiên đã 29 %; đọc sổ + một lượt agent = +10 %), cửa sổ 5 giờ 48 % (reset 14:20). Bài học
  (chờ gộp vào skill `tkpccc-chon-vung`, xem (g) mục 19/12 ~10:20): (1) "khung đã trùm hết bản vẽ" lấy bằng bộ đếm đối tượng bị lọc, không EXTMIN /
  EXTMAX; (2) phép "bỏ điểm sửa thì ca LỖI" làm trên BẢN CHÉP mã ngoài cây chung, không sửa tạm cây chung; (3) số m² trong sổ review phải ghi kèm cách
  dựng ca (dày tường, lệnh vẽ) mới tái hiện được; (4) script thử nhanh chép ở `12_KET_QUA/KHOI_CUNG_12_12/no_A/`: `thu80.ps1 <gốc>` (build + chạy
  riêng ca 80 m), `thu_spec.ps1 <T> <tên> <spec>` (chạy một spec trên DLL đã build); (5) baseline `chay_thu.ps1` máy này NAY 321 / 6 / 5; (6) 19/12 ~10:50 auto mode
  của app LẠI chặn lệnh sửa `07_CAD/.claude/skills/tkpccc-chon-vung/SKILL.md` (không nêu lý do; không lách) ⇒ skill vẫn ghi baseline 322, chưa có
  lệnh cổng: cần người dùng gõ cho phép sửa file skill đó; (7) 19/12 ~11:00 auto mode cũng chặn `start_session` tự mở phiên ("Destructive or Unwanted
  Actions"; không lách) ⇒ đã để THẺ phiên "CAD nợ mốc A (f) 2–5 + review" (brief đủ) chờ người dùng bấm; push lần đầu bị từ chối vì phiên Tính toán
  PCCC vừa đẩy 5 commit (chỉ `19_TINH_TOAN_PCCC/`) ⇒ `git merge --no-edit origin/main` (`7a8660c7`) rồi push được. Baseline 321 / 6 / 5 đo TRƯỚC merge
  đó: lượt sau so TÊN ca LỖI; (8) sau merge còn sót `.git/index.lock` 0 byte (10:45:05) làm `git add` thoát mã 128: kiểm `Get-CimInstance
  Win32_Process -Filter "Name='git.exe'"` chỉ còn các `git diff <commit>` treo của app (không ghi index), khoá không đổi sau 3 phút ⇒ khoá chết, xoá
  file khoá rồi commit lại. Đừng `2>/dev/null` lệnh `git add`: mất câu báo lỗi.
- VIỆC KẾ (19/12 ~10:45, phiên nhánh fresh; mã giao `cad-lap-trinh`, `cad-review` MỘT lần cuối cho cả nợ 1–5 = diff `76bbcb5`..HEAD của
  `07_KIEN_TRUC/cad/KhoiCung.cs`, `NhanVung.cs`, `04_KIEM_THU/*`, `06_VE_TU_DONG_AI/*`): nợ (f) 2 (`ThuNet` try/finally `Dispose` `con`) ⇒ 3 (`Mcp.cs`
  thấy file trong `HangDoi.Dang` trả "AutoCAD đang chạy gói trước" + 1 ca `thu_mcp.ps1`) ⇒ 4 (siết 2 ca Moc A; ca block lồng có phần xa khung,
  `PCCC_DIENTICH` + `Vung` rồi `doc` `PCCC_VUNG`, vượt ngưỡng 25 000) ⇒ 5 (`C:\TKPCCC_THU` viết cứng ở `chay_thu.ps1:11`, `thu_mcp.ps1:10`,
  `thu_gui.ps1:33`, cả `cong_vung.cjs` ⇒ biến môi trường, mặc định `C:\TKPCCC_THU`, + 1 dòng tài liệu KHÔNG đặt ở `07_CAD/README.md` vì file đó có diff
  phiên khác); xét cùng lúc 2 GHI CHÚ `Rai.cs` (quá hạn nuốt mọi lỗi thành "quá giờ"; phép chặn > 25 000 đặt muộn): vài dòng và an toàn thì sửa, không
  thì ghi lý do. Mốc mã đã dò: `KiemEsc` / `hanChot` `05_NEN_TANG/cad/Lenh.cs:119-130` (KHÔNG sửa file này), lọc khung `DocKhoi` `KhoiCung.cs:937-949`,
  `VungTaiDiem` `NhanVung.cs:3528`. Xong khi: cổng mã thoát 0, `chay_thu.ps1` không thêm lỗi so 321 / 6 / 5 (ca mới +ĐẠT), `thu_mcp.ps1` `TAT CA
  DAT`, đổi `thu_gui.ps1` thì chạy nó khi không có AutoCAD mở, review 0 CHẶN, ghi sổ, commit, push ⇒ D ⇒ B ⇒ E.
- 19/12 ~12:55 (phiên điều phối nợ mốc A lượt 2; `cad-lap-trinh` một lượt ≈ 40 phút, bị ngắt 11:51 vì phiên tắt rồi `SendMessage` làm tiếp; `cad-review`
  MỘT lần) — **nợ (f) 2–5 + 2 ghi chú `Rai.cs`: XONG MÃ + KIỂM, review 0 CHẶN; nợ (f) 1: review ra 1 CHẶN (xem (e), (g))**:
  (a) Nợ 2 (`07_KIEN_TRUC/cad/NhanVung.cs` ~405-420 `ThuNet`): vòng duyệt đối tượng `Explode` nằm trong try/finally, finally `Dispose` cái chưa
  `IsDisposed` và trả lại `ChiCua` / `TrongCua`; kết quả nhận vùng không đổi. Nợ 3 (`06_VE_TU_DONG_AI/mcp/Mcp.cs` ~195-212): MCP hết giờ mà
  `HangDoi.Dang` còn `*.json` thì trả "AutoCAD đang chạy gói trước, chưa xong. Chờ nó xong (...) rồi mới gọi lại; đừng gửi lại ngay."; KHÔNG đụng
  `Cau.cs`; +1 ca `thu_mcp.ps1` ~105-118. Nợ 5: biến môi trường `TKPCCC_THU` (không đặt = `C:\TKPCCC_THU`) ở `chay_thu.ps1:12`, `thu_mcp.ps1:10`,
  `thu_gui.ps1:33`, `cong_vung.cjs:13,17`; tài liệu = chú thích ASCII `chay_thu.ps1:11` (không có `04_KIEM_THU/README.md`).
  (b) Nợ 4 (`chay_thu.ps1` mục "No moc A (f) 4", giữ ca (a), (b) cũ, thêm 4 ca): (a') lọc khung trong block lồng; (b') điểm dừng MỚI của mốc A —
  KHÔNG dùng hạn 0,05 s như sổ yêu cầu (điểm dừng cũ đầu `MatChon` bắt trước) mà block 6 cấp 3·10^7 nét + hạn 3 s, ≈ 30 s; (c') `PCCC_DIENTICH` +
  `Vung` rồi `doc` `PCCC_VUNG` (1 vùng 96,04 m²); (d') `PCCC_RAI` chọn 25 001 đối tượng bị từ chối. Phép bỏ điểm sửa trên bản chép
  `C:\TKPCCC_THU\noA2_bo_*`: cả 4 ca + ca `thu_mcp` đều LỖI khi bỏ (log `12_KET_QUA/KHOI_CUNG_12_12/no_A2/bo_*.log`, `mcp_bo_m.log`; script
  `bo_diem_sua.ps1`, `thu_ca.ps1`, `chep_goc.ps1`, `build_goc.ps1`, `chay_bo.ps1` cùng thư mục).
  (c) 2 ghi chú `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs` ĐÃ sửa: ~1565-1570 chỉ lỗi hạn giờ của `KiemEsc` ("gói spec chạy quá...") mới đổi thành "quá
  giờ", Esc + lỗi thật giữ nguyên câu; ~1334-1341 phép chặn > 25 000 lên ngay sau `GetSelection`. Ngưỡng VẪN đếm đối tượng cấp ngoài (đếm trong block
  phải đọc cả block, chậm): giữ, lý do ghi ở chú thích mã.
  (d) Kiểm (agent chạy, `cad-review` tự chạy lại, hai lần giống nhau; log `no_A2/`): cổng mã thoát 0 `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup: GIU 12
  DOI 0 BO QUA 0` (98 giây / 89 giây), không dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY`; `chay_thu.ps1` 325 ĐẠT / 6 LỖI / 5 BỎ QUA (≈ 5
  phút; 6 tên LỖI trùng `no_A\thu.log`; +4 ca mới); `thu_mcp.ps1` `TAT CA DAT` 12 ca; `thu_gui.ps1` (agent chạy lúc không có `acad.exe`) `TAT CA DAT`
  28 — chạy bằng bundle CŨ (không `build.bat`) nên chỉ kiểm đường dẫn nợ 5, CHƯA kiểm `Mcp.exe` mới trên AutoCAD thật. **Baseline máy này NAY 325 / 6 /
  5, `thu_mcp` 12 ca.** CHƯA kiểm: `TKPCCC_THU` khác mặc định; nhánh "lỗi thật sau khi hết hạn" của `Rai.cs`; lọc block xoay / tỉ lệ; 5 ca PDF.
  (e) `cad-review` (chi tiết `12_KET_QUA/KHOI_CUNG_12_12/no_A2/review.md`): **CHẶN 1 (nợ 1)** `KhoiCung.cs:362` `NenKhoiQuanhDiem` chỉ nới khung khi
  điểm KHÔNG có mặt ⇒ mặt có nhưng SAI: sảnh 100 × 10 m (`tuong` `kin`), vách `[[60000,100],[60000,9900]]`, `vung_tu_dong` `p:[[10000,5000]]`
  `cach:"khoi"` không `hop` ra 978,04 m² `ok:true`; đúng là 586,04 (có `hop`; mã trước mốc A `a92b36ad` cũng 586,04; `76bbcb5` ra 978,04) = hồi quy
  của mốc A. Sửa: mặt có hộp bao không nằm trọn trong khung co 15 m (`KC_CAU_MAX_M`) thì cũng nới + 1 ca bằng spec này. **NÊN SỬA**: (2) `Mcp.cs:199`
  mọi `*.json` trong `dang` đều tính, không ai dọn `dang` ⇒ AutoCAD tắt giữa gói thì mọi lần hết giờ sau báo "đang chạy gói trước" mãi; (3)
  `Mcp.cs:211` việc đã nhận quá hạn + 30 s: file trong `dang` là CHÍNH gói này mà câu bảo "chờ rồi gọi lại" ⇒ AI gửi lại, vẽ hai lần (theo đọc mã); (4)
  ca (b') chỉ bắt điểm dừng `NhanVung.cs:355`, 6 điểm dừng `KhoiCung.cs` (`:390`, `:923`, `:1472`, `:1521`, `:1952`, `:1974`) bỏ cả vẫn ĐẠT (ca chạy
  `cach_vung` = `"cu"`) ⇒ thêm lượt `cach_vung = khoi`. **GHI CHÚ** (8 mục trong file): `Rai.cs:1515-1524` + đầu `RaiLoi` trước hạn giờ chỉ 15–47 ms
  (không phải chỗ chậm; lệnh dừng 7,3 s sau khi vào `MatChon` dù hạn 3 s, chưa xác định dòng); `KhoiChuThich` `NhanVung.cs:401` chạy trước `try`
  (lỗi thật ở đó vẫn rò); ca "Moc A (b)" in "khung 0 × 0 m" mà regex vẫn ĐẠT; (b') phụ thuộc tốc độ máy (sai về phía LỖI); `TU_VUNG.md:48` (2 bản)
  chưa có `hop` / ± 30–240 m (mốc E).
  (f) Soát thêm nợ 1: (1) CÓ đổi — điểm `[10000,5000]` một mình 978,04, gói cùng điểm buộc nới ± 60 m ra 586,04 (nền rộng mới đúng = CHẶN 1). (2)
  ĐÍNH CHÍNH sổ: không hồi quy; `d:400` / `d:350` lỗi "không có mặt kín" kể cả có `hop`, giống nhau ở cây làm việc, `76bbcb5`, `a92b36ad` — luật 12/12
  `KC_DAY_MAX_M = 0.35` (`KhoiCung.cs:17`); 6336,16 = 79,6² là phòng 80 m tính MÉP NGOÀI tường dày 200 (hoặc `cach:"cu"`), câu "(= tường dày 400)" ở
  mục 18/12 (f) 1 và 19/12 ~10:45 (c) SAI. Thời gian nới khung đo 1 bản thật (`hoanganh2/ha.dwg`): 15,9 s so với 10,3 s, không quá hạn.
  (g) DỪNG 13:00 theo QUY TẮC SỐ 1: cửa sổ 5 giờ 98 % (reset 14:20 giờ máy; riêng `cad-review` Fable tự chạy lại cả bộ thử + dựng bản chép mã tốn
  ≈ 33 % cửa sổ, không phải ≈ 10 %), ngữ cảnh phiên 46 %. Lượt sửa CHẶN 1 + NÊN SỬA 2–4 vừa giao `cad-lap-trinh` thì dừng agent (`TaskStop`): nó mới
  kịp sửa 9 dòng `KhoiCung.cs:362` (điều kiện nới: mọi đỉnh mặt phải nằm trong khung co `KC_CAU_MAX_M`), CHƯA build, CHƯA kiểm ⇒ ĐÃ GỠ khỏi cây chung,
  lưu bản vá `12_KET_QUA/KHOI_CUNG_12_12/no_A3/chan1_do.patch` (`git apply` từ gốc repo, đã `--check` áp lại được). Mã nợ 2–5 đã commit `f909f81` +
  merge `775c6d9`, đã push. Hạn mức hết ~13:00 trước khi kịp commit sổ; reset xong người dùng gõ "tiếp tục" ⇒ làm
  tiếp CÙNG phiên (app chặn tự mở phiên nhánh).
- VIỆC KẾ (19/12 ~13:00; sau reset 14:20): (1) agent `cad-lap-trinh` MỚI (agent cũ ngữ cảnh 250k, cache hết hạn ⇒ mở mới rẻ hơn), brief = (e) CHẶN 1 +
  NÊN SỬA 2–4 ở trên + `no_A2/review.md` + bản vá dở `no_A3/chan1_do.patch` (xét rồi mới dùng); ca mới cho CHẶN 1 = spec sảnh 100 × 10 m ở (e) (không
  `hop` = có `hop` = 586,04; bỏ điểm sửa trên bản chép ⇒ 978,04 = LỖI); ca thường KHÔNG thêm lần dựng nền; kiểm đủ cổng / `chay_thu.ps1` (baseline 325
  / 6 / 5) / `thu_mcp.ps1` (12 ca), log `no_A3/`; cổng có `TANG` / `NHAC` / `DOI` thì báo nguyên dòng chờ người xem. (2) `cad-review` soát lại CHỈ phần
  sửa (diff từ `f909f81`), đọc log agent, chỉ chạy ca mới (KHÔNG chạy lại cả bộ thử: đỡ hạn mức); 0 CHẶN ⇒ ghi "nợ mốc A — XONG" ở Sổ mốc +
  `LICH_SU.md`, commit, push. (3) Thẻ phiên nhánh fresh mốc D ((5b) + (6) mục "16/12 tối") ⇒ B ⇒ E.
  Bài học lượt này (chờ gộp skill `tkpccc-chon-vung`; app vẫn chặn sửa file skill): (1) kiểm `get_usage` TRƯỚC và NGAY SAU review; cửa sổ 5 giờ ≥ 60 %
  thì ghi sổ + commit TRƯỚC khi mở review, brief review nói rõ "đọc log, chỉ chạy lại cổng" nếu cần tiết kiệm; (2) phiên tắt giữa lượt agent:
  `SendMessage` tới agentId là nó làm tiếp, lần chạy cuối (log 0 byte) chạy lại; (3) dừng agent giữa chừng: xem `git status` phạm vi, mã chưa build
  thì lưu `.patch` ra `12_KET_QUA/` rồi gỡ khỏi cây chung (phiên khác build cả cây); (4) "khung tự đặt" phải thử ca MẶT CÓ NHƯNG SAI (vách ngoài
  khung), không chỉ ca không có mặt; (5) số m² ghi sổ kèm cách đo (mép ngoài / tim, dày tường); (6) baseline NAY `chay_thu.ps1` 325 / 6 / 5,
  `thu_mcp.ps1` 12 ca.
- 19/12 ~15:40 (cùng phiên sau reset 14:20; `cad-lap-trinh` MỚI 2 lượt ≈ 32 + 12 phút, `cad-review` MỚI lần 2 + lần 3 phạm vi hẹp) — **3 NÊN SỬA của
  review lần 1: XONG, ĐẠT; nợ (f) 1: đã đóng 2 ca (sảnh, hành lang vòng) + báo lỗi ở ± 240 m, review lần 3 CÒN 1 CHẶN (K6 khoang phụ sau cầu `Dai8c`)
  ⇒ nợ (f) 1 CHƯA chốt**:
  (a) Lượt sửa 1 (commit `3ca3810`): `KhoiCung.cs` `NenKhoiQuanhDiem` nới tiếp khi mặt có đỉnh trong dải `KC_CAU_MAX_M` (15 m) sát mép khung (dùng bản
  vá dở sau khi soát `n.Khung`, `HeSoMet`); sảnh 100 m không `hop` = có `hop` = 586,04; ca mới "No moc A (f) 1 (CHAN 1)". `Mcp.cs` ~197-206 chỉ tính
  file `dang` ghi ≤ 10 phút; ~217-223 quá hạn + 30 s mà `dang\<gói này>` còn ⇒ "Gói này AutoCAD đã nhận và còn đang chạy... KHÔNG gửi lại"; +2 ca
  `thu_mcp.ps1`. Ca (b'') `chay_thu.ps1`: `cach_vung = khoi`, 3000 INSERT × 1000 nét, hạn 2 s, ≈ 4,4 s; bỏ 6 `KiemEsc` `KhoiCung.cs` ⇒ LỖI; 4 điểm
  `:399`, `:1530`, `:1961`, `:1983` không dựng được ca riêng (dựng nền 180 000 cặp tường chỉ 851 ms) = nợ kiểm thử mức GHI CHÚ.
  (b) Lượt sửa 2 (commit `e031afa`): `NenKhoi.MatGoc` (mặt trước `CatVongHanhLang`, chỉ giữ thêm), `MatNhoNhat` (tách nguyên vòng tìm mặt của
  `VungKhoiTaiDiem`, review xác nhận y cũ), `MatTrongKhungCo`: mặt của điểm VÀ mặt gốc chứa điểm phải nằm trọn trong khung co 15 m (`KhoiCung.cs`
  ~380-392); `NhanVung.cs` ~4338-4344: tới ± 240 m mà mặt còn chạm mép và `NgoaiKhung > 0` ⇒ LỖI điểm đó ("mặt kín chạm mép khung tự đặt..." + `thiếu
  "hop"...`), không vẽ. Ca mới K5 (hành lang vòng 200 × 12 m: không `hop` = có `hop` = 694,44; bỏ điểm sửa ⇒ 44,85), K1 (sảnh 600 m: chưa vách
  5878,04; thêm vách ⇒ lỗi "240 m"; có `hop` 2938,04).
  (c) Kiểm (agent + `cad-review` tự chạy lại, giống nhau; log `12_KET_QUA/KHOI_CUNG_12_12/no_A3/`, `no_A4/`): cổng mã thoát 0 `TONG duyet: DAT 5 LOI 0
  BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0` (82–84 giây), không dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY`; `chay_thu.ps1` 329 ĐẠT / 6 LỖI cũ
  (trùng tên) / 5 BỎ QUA; `thu_mcp.ps1` `TAT CA DAT` 14 ca. **Baseline NAY 329 / 6 / 5, `thu_mcp` 14 ca.** `truonghoc.dwg` hành lang 62 m không `hop`
  280,32 m² = có `hop`, 2,6–4,5 s. CHƯA: `thu_gui.ps1` / `Mcp.exe` mới trên AutoCAD thật (chưa `build.bat`), UCS khác World, thời gian trên
  `hoanganh2`, 5 ca PDF.
  (d) **CHẶN CÒN LẠI (review lần 3, `no_A4/review3.md`, spec đủ ở đó)** `KhoiCung.cs:361-368` + `:112-121`: khoang phụ ngăn với dải đầu khối bằng cầu
  bóng `Dai8c` là một mặt gốc RIÊNG (không phải mảnh của mặt vòng) ⇒ phép soát `MatGoc` không che. Ca K6 = spec K5 + khoang phụ `x 100..3900, y
  -5000..-600` + đầu tường cụt `[[0,-600],[1600,-600],[1600,-400],[0,-400]]`, điểm `[2000,-3000]`: không `hop` 63,93 m² `ok:true`; có `hop` 16,72.
  Cách sửa review ("đóng cả loại"): `CatVongHanhLang` ghi lại các mặt vòng đã sinh đường cắt / hộp `Dai8c`; `MatTrongKhungCo` trả sai khi có mặt vòng
  không nằm trọn trong khung co mà hộp bao của nó (nới 15 m) giao hộp bao của mặt điểm; + ca K6 (không `hop` = có `hop` = 16,72). GHI CHÚ cùng họ
  (chỉ đọc mã): tia cắt vòng không dừng ở `DsCua` / `RanhThang` / `RanhBac` (`KhoiCung.cs:250-270`). Theo đọc mã, mã trước lượt này cũng sai K6 (gốc
  là khung ± 30 m của mốc A, không phải do lượt sửa).
  (e) GHI CHÚ để dành: gói > 10 phút (thao tác không `KiemEsc`) thì lời gọi khác nhận "AutoCAD đang bận" (không vẽ hai lần);
  `05_NEN_TANG/ui/BangChinh.cs:216` cũng đọc file cũ trong `dang` (nhãn "đang vẽ"; file phiên khác) ⇒ sửa một chỗ cho cả hai: plugin xoá `dang\*.json`
  lúc khởi động; lỗi ± 240 m chặn nhầm phòng thật dài > 225 m trong bản nhiều tờ (gỡ bằng `hop`); cùng hình vòng, tường vẽ `tuong` `kin` có `hop` ra
  369,68 còn `net` ra 694,44 (chưa phân tích); op `vung_tu_dong` chạy sau trong CÙNG gói đọc polyline vùng của op trước trên layer `KC_A` như nét kiến
  trúc (`truonghoc` 275,86 thay 280,32; có từ trước; ca `kc80`, `kcs` của `chay_thu.ps1` đang nằm trên hành vi này).
  (f) DỪNG 15:40 theo QUY TẮC SỐ 1: ngữ cảnh phiên 61 % (quá mức 40 %; 2 agent cũng > 200k token) ⇒ ghi sổ, commit, push, thẻ phiên nhánh fresh.
  **`main` CỤC BỘ đang SAU `origin/main`**: origin (phiên Tính toán PCCC, `5cad9ae`) đổi 6 file đang có diff CHƯA commit của phiên khác trên cây chung
  (`05_NEN_TANG/cad/Lenh.cs`, `05_NEN_TANG/ui/BangChinh.cs`, `README.md`, `TKPCCC.bundle/PackageContents.xml`, `build.bat`,
  `00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md`) ⇒ `git merge origin/main` thường bị từ chối. Phiên này đẩy bằng gộp KHÔNG đụng cây làm việc: `git
  merge-tree --write-tree --name-only HEAD origin/main` (xung đột `LICH_SU.md` vì hai bên cùng thêm cuối file: lấy blob có dấu xung đột, bỏ 3 dòng
  dấu giữ cả hai mục, `git hash-object -w`, `GIT_INDEX_FILE` tạm + `read-tree` + `update-index --cacheinfo` + `write-tree`) ⇒ `git commit-tree <tree>
  -p HEAD -p origin/main` ⇒ `git push origin <commit>:main`. CẦN chủ các diff đó (người dùng / phiên Tính PCCC) xử lý thì `main` cục bộ mới gộp
  thường được; cây chung hiện chạy `chay_thu.ps1` / `thu_mcp.ps1` bản thiếu phần origin vừa thêm (số ĐẠT sau khi gộp có thể lệch).
- VIỆC KẾ (19/12 ~15:40, phiên nhánh fresh; `cad-lap-trinh` MỚI + `cad-review` MỚI phạm vi hẹp, brief review ghi "đọc log + chạy lại 3 bộ thử, không
  dựng bản chép trừ khi nghi"): (1) đóng CHẶN K6 theo (d) + ca K6. Nếu review còn ra biến thể "mặt có nhưng sai" nữa thì ĐỔI tiêu chí thay vì vá từng
  ca: thiếu `hop` ⇒ dựng thêm một cỡ khung và so kết quả điểm (khung N = khung 2N mới trả), chấp nhận +1 lần dựng nền khi thiếu `hop` (đề xuất của
  phiên điều phối, CHƯA thử, cần đo thời gian trên bản thật). (2) Review 0 CHẶN ⇒ ghi "nợ mốc A — XONG" ở Sổ mốc + `LICH_SU.md`, commit, push (cách đẩy
  ở (f)). (3) Mốc D ((5b) + (6) mục "16/12 tối") ⇒ B ⇒ E.
  Bài học lượt này: (1) review phạm vi hẹp + agent mới ≈ 10 % cửa sổ 5 giờ mỗi vòng sửa + soát, rẻ hơn nhiều so với review cả mốc (33 %); (2) khung
  TỰ ĐẶT là heuristic: mỗi vòng review ra một biến thể (không mặt ⇒ mặt chạm mép ⇒ mặt bị cắt vòng ⇒ khoang sau cầu `Dai8c`) ⇒ sau 2 vòng vá phải
  cân nhắc đổi tiêu chí; (3) đo có / không `hop` trong CÙNG gói phải vẽ lên layer không phải nét kiến trúc (`PCCC_VUNG`), không thì op sau đọc vùng
  của op trước; (4) agent bị `TaskStop` vài giây sau khi nhận việc vẫn kịp sửa file: luôn `git status` phạm vi sau khi dừng; (5) `.git/index.lock` 0
  byte cũ > 1 giờ, không tiến trình `git.exe` nào sinh trước nó còn sống ⇒ khoá chết, xoá rồi commit.
- 19/12 ~16:15 (phiên nhánh fresh; `cad-lap-trinh` MỚI 1 lượt ≈ 11 phút, `cad-review` MỚI lần 4 phạm vi hẹp ≈ 11 phút) — **CHẶN K6 ĐÃ ĐÓNG; review
  lần 4 CÒN 1 CHẶN (K7C / K7A) + 1 NÊN SỬA (N2 / N3), cùng loại "không `hop` ≠ có `hop`, im lặng" ⇒ nợ (f) 1 CHƯA chốt; DỪNG vá từng ca, CHỜ NGƯỜI
  DÙNG CHỌN cách ở (e)**:
  (a) Sửa (commit `ceb6efa`): `KhoiCung.cs:70` trường `NenKhoi.VongGoc`; `:175`, `:277` `CatVongHanhLang` ghi mặt vòng (mặt TRƯỚC cắt) đã sinh đường
  cắt hoặc dải `Dai8c`; `:363-371` `MatTrongKhungCo` trả sai khi có mặt vòng không nằm trọn khung co mà hộp bao của nó (nới 15 m) giao hộp bao mặt
  điểm. `chay_thu.ps1:2653-2679` ca K6 (so chuỗi chặt). `NhanVung.cs` không đổi.
  (b) Kiểm (agent + `cad-review` tự chạy lại, giống nhau; log `12_KET_QUA/KHOI_CUNG_12_12/no_A5/`): K6 không `hop` | có `hop` = 16,72 | 16,72 (trước
  63,93 | 16,72); bỏ điểm sửa trên bản chép ngoài cây ⇒ K6 LỖI (`bo_g.log`); K5 694,44, K1, sảnh 586,04, `truonghoc` 280,32 (2,6 s) không đổi. Cổng
  mã thoát 0 `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0` (83–84 giây), không dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG
  MAY`; `chay_thu.ps1` 330 ĐẠT / 6 LỖI cũ (trùng tên `no_A4\thu.log`) / 5 BỎ QUA; `thu_mcp.ps1` `TAT CA DAT` 14 ca. **Baseline NAY 330 / 6 / 5.**
  CHƯA: `thu_gui.ps1`, `build.bat`, UCS khác World, thời gian trên `hoanganh2`, 5 ca PDF.
  (c) **CHẶN CÒN LẠI (review lần 4, `no_A5/review4.md`; dựng lại các ca bằng `no_A5/rv4_do.ps1`)** `KhoiCung.cs:371`: điều kiện mới chỉ xét vòng mà
  bản dựng TRONG KHUNG đã nhận; khung lọc mất thứ LÀM NÊN vòng thì `VongGoc` rỗng, không nới. K7C (K6 bỏ 2 vách x = 120 m, tường đầu xa hành lang x
  199,9..200,1 m là đối tượng riêng; điểm `[2000,-3000]`): không `hop` 16,72 `ok:true`, có `hop` 63,93. K7A (làn 3,3 m, vòng chỉ nhận nhờ chữ `HANH
  LANG` ở `[100000,1500]`): 16,72 | 63,93. NÊN SỬA `KhoiCung.cs:453-465` `NhapDaiMo` (dải ô mở nhập hay không tuỳ mặt bên kia cầu): N2 400 | 400,4;
  N3 400,4 | 400 (lệch 0,4 m²). Theo đọc mã, lỗi có từ mốc A, không phải hồi quy của lượt này (chưa chạy trên `e031afa`). GHI CHÚ: lỗi ± 240 m thêm
  một ca hợp lệ bị báo thiếu `hop` (phòng cách hành lang vòng thật ≤ 15 m, vòng vươn > 225 m; chưa dựng ca); K7B (khối giữa vẽ 3 đối tượng) CÓ `hop`
  ra 16,72 thay 63,93 (ngoài nợ này, chưa truy nguyên nhân).
  (d) Vì sao DỪNG vá: 4 vòng review ra 5 biến thể (không mặt ⇒ mặt chạm mép ⇒ mặt bị cắt vòng ⇒ khoang sau cầu `Dai8c` ⇒ vòng không được nhận).
  Gốc: kết quả vùng phụ thuộc thứ KHÔNG cục bộ (hành lang có khép vòng không, chữ tên gian, diện tích phòng kề), khung tự đặt nào cũng có ca lệch.
  Tiêu chí "khung N = khung 2N" (đề xuất ở mục 15:40) theo hình học KHÔNG che K7C / K7A: vật quyết định ở 100–200 m, khung ± 30 và ± 60 m cùng
  không thấy ⇒ hai kết quả bằng nhau ⇒ vẫn trả 16,72; chỉ che N2 / N3 (vật ở 50–60 m). Lập luận trên số đo của review, CHƯA chạy.
  (e) **Các cách, người dùng chọn**: (1) [phiên điều phối khuyên] giữ khung như nay, bỏ "im lặng": thiếu `hop` mà còn đối tượng bị lọc (`NgoaiKhung
  > 0`) ⇒ kết quả kèm cảnh báo "khung tự đặt N m, có `hop` có thể ra khác"; nơi gọi tự động (mốc B, lệnh giao diện) luôn truyền `hop` = tờ / tầng;
  vài dòng mã, không thêm thời gian chạy; không bảo đảm bằng nhau. (2) Vá theo láng giềng (review 4): `MatTrongKhungCo` soát mặt gốc bên kia mọi cầu
  trên biên mặt điểm, `null` hoặc ra ngoài khung co ⇒ nới; che K6, K7C, K7A, N2, N3; giá: phòng có cửa ra hành lang dài nới khung thường xuyên (chậm
  hơn, dễ gặp lỗi ± 240 m ở bản nhiều tờ), phải đo trên bản thật trước; còn hở lý thuyết (cầu cách mặt điểm một mặt trung gian). (3) "N = 2N": + 1
  lần dựng nền mỗi lần thiếu `hop`, không che K7C / K7A. (4) Thiếu `hop` ⇒ báo lỗi, buộc nơi gọi truyền `hop` (đúng tuyệt đối, đổi hành vi nơi gọi).
  (f) Git: `main` cục bộ vẫn SAU `origin/main`, đẩy như mục 15:40 (f).
- VIỆC KẾ (19/12 ~16:15): (1) người dùng chọn cách ở (e) ⇒ phiên nhánh fresh làm theo (`cad-lap-trinh` MỚI + `cad-review` MỚI phạm vi hẹp; ca K7C,
  K7A, N2, N3 lấy từ `no_A5/rv4_do.ps1`, thêm vào `chay_thu.ps1`); đạt mới ghi "nợ mốc A — XONG" ở Sổ mốc + `LICH_SU.md`. (2) Mốc D ((5b) + (6) mục
  "16/12 tối") ⇒ B ⇒ E.
  Bài học lượt này: (1) một lượt sửa + review hẹp tốn 12 % cửa sổ 5 giờ (45 ⇒ 57 %), ngữ cảnh phiên điều phối 28 ⇒ 37 %; (2) brief review hỏi thẳng
  "còn biến thể nào, nghi thì dựng ca chạy thật" ⇒ 11 phút ra 4 ca có số đo; (3) trước khi nhận một tiêu chí mới, thử nó trên giấy với các ca review
  vừa ra ("N = 2N" rớt K7C ngay từ hình học, khỏi tốn một lượt agent).
- 21/12 ~09:05 (cùng phiên; ngữ cảnh 47 % ⇒ chỉ ghi sổ rồi chuyển phiên nhánh fresh) — **NGƯỜI DÙNG CHỌN cách (2) của mục "19/12 ~16:15" (e):
  "Vá theo láng giềng"; CHƯA sửa mã.** `KhoiCung.cs`, `NhanVung.cs`, `chay_thu.ps1` chưa đổi gì từ `ceb6efa`; origin thêm `e7a40e1` (Tính toán
  PCCC, không đụng 3 file này). `main` cục bộ vẫn SAU `origin/main`, đẩy như mục 15:40 (f).
- VIỆC KẾ (21/12 ~09:05, phiên nhánh fresh; `cad-lap-trinh` MỚI + `cad-review` MỚI phạm vi hẹp; lệnh AutoCAD MỘT MÌNH):
  (1) ĐO TRƯỚC trên mã `ceb6efa` (chưa sửa): thời gian + m² của `vung_tu_dong` `cach:"khoi"` không `hop` và có `hop` trên bản thật, mỗi op một lần
  mở bản vẽ: `truonghoc.dwg` điểm `[227514,53000]` (nay 280,32 m², 2,6 s không `hop`), `hoanganh2/ha.dwg` (mục "19/12 ~10:45": 15,9 s khi nới,
  10,3 s không nới), thêm 3–5 điểm là phòng có cửa ra hành lang dài (ca dễ bị nới nhất). Khuôn đo: `no_A4/do_truonghoc.ps1`.
  (2) Sửa `MatTrongKhungCo` (`KhoiCung.cs` ~360–375) theo `no_A5/review4.md` CHẶN 1: với mỗi cầu có cạnh dài nằm trên biên mặt điểm `d`, lấy mặt
  gốc bên kia cầu (`MatNhoNhat(n.MatGoc, điểm bên kia)`); mặt đó `null` hoặc không nằm trọn khung co ⇒ trả sai (nới khung). K6 / K5 / K1 / sảnh
  100 m phải giữ số cũ.
  (3) Thêm 4 ca vào `chay_thu.ps1` (so chuỗi chặt như ca K6; spec dựng sẵn ở `no_A5/rv4_do.ps1`): K7C, K7A không `hop` = có `hop` = 63,93; N2
  = 400,4; N3 = 400. Bỏ điểm sửa trên bản chép ngoài cây chung ⇒ các ca đó LỖI.
  (4) ĐO SAU cùng các điểm ở (1), ghi bảng trước / sau. Có điểm bản thật rơi vào lỗi ± 240 m, quá hạn thời gian của op, hoặc m² không `hop` ≠ có
  `hop` ⇒ DỪNG, báo người dùng số đo; không tự chỉnh ngưỡng, không thêm heuristic.
  (5) 3 bộ thử: cổng mã thoát 0 (`DAT 5`, `GIU 12`), `chay_thu.ps1` 334 / 6 LỖI cũ / 5 (baseline 330 / 6 / 5), `thu_mcp.ps1` `TAT CA DAT` 14 ca ⇒
  `cad-review` hẹp (diff từ `ceb6efa`; hỏi thẳng "còn biến thể nào, nghi thì dựng ca"). 0 CHẶN ⇒ ghi "nợ mốc A — XONG" ở Sổ mốc + dòng tiêu đề
  mục 18/12 + `LICH_SU.md`, commit, push. Review còn ra biến thể "không `hop` ≠ có `hop`" nữa ⇒ ghi sổ, hỏi người dùng chọn cách (1) cảnh báo hoặc
  (4) buộc `hop`; KHÔNG vá tiếp.
  (6) Mốc D ((5b) + (6) mục "16/12 tối") ⇒ B ⇒ E.
- 21/12 ~09:50 (phiên nhánh fresh; `cad-lap-trinh` MỚI 1 lượt ≈ 14 phút; 3 bộ thử phiên điều phối tự chạy; CHƯA mở `cad-review`) — **vá theo láng giềng
  XONG MÃ (commit `6666fe7`) + 3 bộ thử ĐẠT; NHƯNG đo bản thật ra biến thể THỨ 6 "không `hop` ≠ có `hop`, im lặng" ⇒ nợ (f) 1 CHƯA XONG; DỪNG vá
  theo luật ở VIỆC KẾ 09:05 (4), CHỜ NGƯỜI DÙNG CHỌN cách (1) cảnh báo hoặc (4) buộc `hop` (mô tả ở mục "19/12 ~16:15" (e))**:
  (a) Sửa: `KhoiCung.cs:372-386` `MatTrongKhungCo` (sau phép kiểm `VongGoc`): mỗi cầu có trung điểm cạnh dài nằm trên biên mặt điểm `d` (≤ 0,005 m,
  cùng cách tính với `NhapDaiMo`) ⇒ `MatNhoNhat(n.MatGoc, điểm bên kia)`; `null` hoặc không nằm trọn khung co ⇒ trả sai (nới khung). `NhanVung.cs`
  KHÔNG đổi. `chay_thu.ps1:2680-2722` 4 ca mới (so chuỗi chặt, vùng vẽ lên `PCCC_VUNG`).
  (b) Kiểm (log `12_KET_QUA/KHOI_CUNG_12_12/no_A6/`): K7C, K7A `63.93@100,-5000,3901,11900` cả hai op; N2 `400.4@0,0,20200,20000` cả hai; N3
  `400@0,0,20000,20000` cả hai. Bản chép bỏ điểm sửa (`C:\TKPCCC_THU\no_A6_bo`, đã xoá) ⇒ cả 4 LỖI (`bo.log`: K7C, K7A 16,72 | 63,93; N2 400 | 400,4;
  N3 400,4 | 400). Ca cũ giữ số: K6 16,72 | 16,72; K5 694,44; K1 5878,04 | 2938,04 + lỗi `i = 3`; sảnh 100 m 586,04; phòng 80 m 6368,04. Cổng mã thoát 0
  `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0 | 94 giay`, không dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY`;
  `chay_thu.ps1` 334 ĐẠT / 6 LỖI cũ (trùng tên `no_A4\thu.log`, Compare-Object rỗng) / 5 BỎ QUA, mã thoát 1; `thu_mcp.ps1` `TAT CA DAT` 14 ca.
  **Baseline NAY 334 / 6 / 5.** Chạy lại 3 bộ: `no_A6/run3.ps1`.
  (c) Đo bản thật trước ⇒ sau (mỗi op một lần mở bản vẽ; m² không `hop` | có `hop`; ms không `hop`; các lần dựng nền):
  `truonghoc` `[227514,53000]` 280,32 | 280,32, 2905 ⇒ 2915 ms, 30/60/120 không đổi · `[278133,113091]` 70,25 | 70,25, 762 ⇒ 2850 ms, 30 ⇒ 30/60/120 ·
  `[305278,71042]` 68,93 | 68,93, 782 ⇒ 2759 ms, 30 ⇒ 30/60/120 · **`[259363,46522]` 93,78 | 92,12, 683 ⇒ 686 ms, 30 không đổi** · `hoanganh2`
  `[2055700,-467000]` lỗi không mặt cả hai (có sẵn, 30..240, 8200 ⇒ 8482 ms) · T2 `[2148506,-473978]` 24,3 | 24,3, 3774 ⇒ 3978 ms, 30/60 · T2
  `[2175506,-460078]` 27,3 | 27,3, 3925 ⇒ 4156 ms, 30/60 · `hoangyen` T1 3 điểm: lỗi không mặt cả khi có `hop` (≈ 4,5–5,5 s; điểm chọn chưa đúng
  phòng, chưa chọn lại). Không lỗi ± 240 m MỚI, không op nào gần hạn 75 s (dài nhất 8,5 s). Giá của bản vá: phòng cạnh hành lang dài chậm thêm ≈ 2 s.
  (d) **Biến thể thứ 6 (bản thật, có sẵn từ `ceb6efa`, bản vá không gây, không che):** `truonghoc.dwg` `[259363,46522]` (phòng 92,12 m² cạnh hành
  lang 279,8 m²): không `hop` `93.78@251312,41671,264363,51572`, có `hop` `92.12@254362,41671,264363,51372`, `ok:true` cả hai. Khung ± 30 m chỉ
  dựng 1 nền, `MatTrongKhungCo` trả đúng ⇒ không nới. Nguyên nhân CHƯA truy (đoán của agent, chưa chạy: mảnh ≈ 1,66 m² của phòng kề nhập vào theo
  luật 6 mảnh < 2,5 m² `ChuManh` hoặc `NhapDaiMo` — đúng mục "Chưa kiểm" của `review4.md`).
  (e) CHƯA: `cad-review` lần 5 (không mở: câu hỏi chính "còn biến thể nào" đã có trả lời là CÒN; đỡ hạn mức), nguyên nhân (d), `thu_gui.ps1`,
  `build.bat`, UCS khác World, ca cầu cách `d` một mặt trung gian.
  (f) Python: phiên "Vẽ Cad Báo cháy" báo 21/12 máy đã cài Python 3.12.10 + pymupdf + pytest (`C:\Users\ADMIN\AppData\Local\Programs\Python\Python312\`,
  người dùng duyệt). Shell của app còn PATH cũ tới khi khởi động lại app ⇒ lượt này vẫn `BO QUA 5 ca (khong co Python)`. Sau khi app khởi động lại
  baseline sẽ đổi (5 BỎ QUA thành ĐẠT hoặc LỖI): KHÔNG tính là hồi quy của bản vá, ghi số mới; ca PDF LỖI vì `FutureWarning` của PyMuPDF thì báo riêng.
  (g) Hạn mức lượt này: cửa sổ 5 giờ 5 ⇒ 41 % (gồm cả phiên khác đang chạy), tuần Fable 71 ⇒ 80 %, ngữ cảnh phiên điều phối 30 ⇒ 41 %.
  (h) Git: mã `6666fe7`; `main` cục bộ vẫn SAU `origin/main`, đẩy như mục 15:40 (f).
- VIỆC KẾ (21/12 ~09:50): (1) NGƯỜI DÙNG CHỌN: cách (1) [phiên điều phối khuyên] giữ khung + bản vá láng giềng, thiếu `hop` mà còn đối tượng bị lọc
  (`NgoaiKhung > 0`) ⇒ kết quả kèm cảnh báo, nơi gọi tự động (mốc B, lệnh giao diện) luôn truyền `hop` = tờ / tầng; HOẶC cách (4) thiếu `hop` ⇒ báo
  lỗi, buộc nơi gọi truyền `hop` (đúng tuyệt đối; phải sửa các ca thử và nơi gọi đang không truyền `hop`; khung tự đặt + bản vá thành mã thừa, gỡ).
  Chọn xong ⇒ phiên nhánh fresh (`cad-lap-trinh` MỚI + `cad-review` MỚI hẹp, diff từ `ceb6efa`); đạt mới ghi "nợ mốc A — XONG" ở Sổ mốc + dòng
  tiêu đề mục 18/12 + `LICH_SU.md`. KHÔNG vá thêm từng ca. (2) Mốc D ((5b) + (6) mục "16/12 tối") ⇒ B ⇒ E: theo thứ tự người dùng duyệt thì SAU
  nợ mốc A; muốn làm song song thì phiên mới tự xác nhận (5b), (6) không đụng khung tự đặt.
  Bài học lượt này: (1) "đo bản thật TRƯỚC khi sửa" ra ngay biến thể có sẵn mà 4 vòng review trên ca dựng không thấy ⇒ lần sau đo 5–10 điểm bản
  thật không `hop` | có `hop` TRƯỚC khi nhận một tiêu chí vá; (2) lệch im lặng còn lại cỡ 1–2 % diện tích (1,66 / 92 m²), các ca 16,72 ↔ 63,93 đã che.
- 21/12 ~10:00 (cùng phiên; ngữ cảnh 48 % ⇒ chỉ ghi sổ rồi chuyển phiên nhánh fresh) — **NGƯỜI DÙNG CHỌN cách (1), nguyên văn: "Cách (1) cảnh
  báo"; CHƯA sửa mã.** Giữ khung tự đặt + bản vá láng giềng `6666fe7`; bỏ "im lặng" bằng cảnh báo. Thẻ đề xuất mốc D của phiên này đã rút (mốc D
  làm nối tiếp sau khi đóng nợ, đúng thứ tự đã duyệt).
- VIỆC KẾ (21/12 ~10:00, phiên nhánh fresh; `cad-lap-trinh` MỚI + `cad-review` MỚI phạm vi hẹp; lệnh AutoCAD MỘT MÌNH):
  (1) Cảnh báo: `vung_tu_dong` `cach:"khoi"` THIẾU `hop` mà khung tự đặt còn lọc đối tượng (`NgoaiKhung > 0` ở lần dựng nền CUỐI) ⇒ kết quả op kèm
  cảnh báo nêu cỡ khung N m, số đối tượng ngoài khung và cách gỡ (truyền `hop` = tờ / tầng); `ok`, m², `hop` vùng, vùng vẽ KHÔNG đổi. Có `hop`,
  hoặc thiếu `hop` mà không đối tượng nào bị lọc ⇒ KHÔNG cảnh báo. Tên trường theo quy ước cảnh báo có sẵn của kết quả op (grep trước, không đặt
  quy ước mới); cảnh báo phải tới được nơi gọi MCP (`cad_chay`) và dòng lệnh.
  (2) Nơi gọi: liệt kê mọi nơi gọi `cach:"khoi"` không truyền `hop` (lệnh giao diện, `rai_phong`, bot chat, tài liệu MCP). Nơi nào ở file được sửa và
  đã có sẵn hộp tờ / tầng ⇒ truyền `hop`. Nơi ở file phiên khác đang có diff (`Lenh.cs`, `05_NEN_TANG/ui/*`, `BangTraCuu.cs`, `12_BOT_CHAT`) hoặc chưa
  có cách lấy hộp tờ / tầng ⇒ KHÔNG sửa, ghi danh sách vào sổ làm yêu cầu của mốc B.
  (3) Ca thử `chay_thu.ps1` (so chuỗi chặt): (a) thiếu `hop` + có đối tượng ngoài khung ⇒ CÓ cảnh báo; (b) cùng spec có `hop` ⇒ KHÔNG; (c) thiếu
  `hop`, bản vẽ nhỏ không gì bị lọc ⇒ KHÔNG. Bản chép bỏ điểm sửa ngoài cây ⇒ (a) LỖI. Bản thật: `truonghoc` `[259363,46522]` thiếu `hop` ⇒ 93,78 KÈM
  cảnh báo; các điểm còn lại của bảng (c) mục 09:50 giữ m² và thời gian (± nhiễu).
  (4) 3 bộ thử (`no_A6/run3.ps1` chép sang thư mục log mới): cổng mã thoát 0 (`DAT 5`, `GIU 12`), `chay_thu.ps1` 334 + số ca mới / 6 LỖI cũ / 5 (hoặc
  ca PDF đổi nếu app đã khởi động lại), `thu_mcp.ps1` `TAT CA DAT` ⇒ `cad-review` hẹp (diff từ `ceb6efa`; hỏi thẳng "còn đường nào thiếu `hop` ra
  khác có `hop` mà KHÔNG có cảnh báo, nghi thì dựng ca"). 0 CHẶN ⇒ ghi "nợ mốc A — XONG" ở Sổ mốc + dòng tiêu đề mục 18/12 + `LICH_SU.md`, commit,
  push. Review ra đường lệch không cảnh báo ⇒ sửa ĐIỀU KIỆN cảnh báo (không vá hình học), tối đa 1 lượt nữa rồi hỏi người dùng.
  (5) Mốc D ((5b) + (6) mục "16/12 tối") ⇒ B ⇒ E.
- 21/12 ~10:50 (phiên nhánh fresh; `cad-lap-trinh` MỚI 1 lượt ≈ 14 phút + `cad-review` MỚI hẹp 1 lượt ≈ 20 phút; 3 bộ thử phiên điều phối tự chạy) —
  **nợ mốc A (f) 1 — XONG theo cách (1) cảnh báo; nợ mốc A — XONG**:
  (a) Sửa: `NhanVung.cs:4362-4365` dựng chuỗi khi `leM > 0 && nk.NgoaiKhung > 0` (`nk` = nền lần dựng CUỐI, sau mọi lần nới); `NhanVung.cs:4383` gắn
  `kq["canh_bao"]` vào vùng đầu của op (`i == 0`, cùng chỗ `khoi`). `Spec.cs:133-136` (`07_CAD/06_VE_TU_DONG_AI/cad/`): sau dòng `[TKPCCC] SPEC ...` thêm
  dòng `[TKPCCC] canh_bao vung_tu_dong: <chuỗi>` (tới dòng lệnh `PCCC_SPEC` và `ChayNen`); tới `cad_chay` qua `.kq.json` (`Mcp.cs:188-193` trả nguyên
  JSON). `KhoiCung.cs` KHÔNG đổi; không vá hình học, không đổi ngưỡng. Tên trường `canh_bao` (kết quả op chưa có quy ước cảnh báo nào ngoài `loi`;
  lấy theo `CanhBao` / `canh_bao` của 19_TINH_TOAN_PCCC). Chuỗi: `thiếu "hop": khung tự đặt ± N m quanh các điểm, K đối tượng ngoài khung không được
  đọc, m² có thể lệch; truyền "hop" = khung tờ / tầng để chắc chắn`.
  (b) Ca thử `chay_thu.ps1:2722-2740` (so `-ceq` nguyên chuỗi): `No moc A canh bao (a)` thiếu `hop` + tường ngoài khung ⇒ có cảnh báo `± 30 m, 1 đối
  tượng`; `(b)` có `hop` ⇒ không; `(c)` thiếu `hop`, không gì bị lọc ⇒ không; cả 3 `96.04@100,100,9900,9900`. Bản chép bỏ điểm sửa (ngoài cây, đã xoá)
  ⇒ (a) LỖI, (b) (c) ĐẠT (`no_A7/bo.log`).
  (c) Bản thật (`no_A7/do_sau.log`; m² không `hop` | có `hop`): `truonghoc` `[259363,46522]` 93,78 | 92,12, thiếu `hop` CÓ cảnh báo `± 30 m, 7567 đối
  tượng`; `[227514,53000]` 280,32, `[278133,113091]` 70,25, `[305278,71042]` 68,93: bằng nhau, không cảnh báo; `hoanganh2` T2 `[2148506,-473978]`
  24,3 và `[2175506,-460078]` 27,3: bằng nhau, CÓ cảnh báo (`± 60 m`, 33015 / 33120 đối tượng); điểm lỗi không mặt như cũ. Có `hop` ⇒ không điểm nào
  cảnh báo. Không điểm nào đổi m²; thời gian trong nhiễu (dài nhất ≈ 3,8 s).
  (d) 3 bộ thử (`no_A7/`, `exit.txt` `cong 0 / thu 1 / mcp 0`): cổng `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0 | 94 giay`, không
  dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY`; `chay_thu.ps1` 337 ĐẠT (334 + 3 ca mới) / 6 LỖI cũ (Compare-Object với `no_A4\thu.log` rỗng) /
  5 BỎ QUA (shell app vẫn chưa có Python trong PATH); `thu_mcp.ps1` `TAT CA DAT` 14 ca. **Baseline NAY 337 / 6 / 5.**
  (e) `cad-review` lần 5 (`no_A7/review5.md`, script + log `rv5_*`): **0 CHẶN · 2 NÊN SỬA · 4 GHI CHÚ**. Lệch mà im lặng: 0 / 74 gói bản thật (`truonghoc`
  38 gói: 26 bằng nhau không cảnh báo, 10 bằng nhau có cảnh báo, 2 lệch đều CÓ cảnh báo; `karaokesv` T2 14 / 14, `hoanggia` T3 22 / 22 bằng nhau, có
  cảnh báo) + 0 / 10 gói tự dựng. Có `hop` mà ra `canh_bao`: 0 / 85 op. Khung chỉ lọc ở `KhoiCung.cs:992`, `:999`, cả hai đều đếm `NgoaiKhung`. Op 2
  điểm: cảnh báo ở vùng 0. Không file nào phân tích dòng `[TKPCCC] SPEC`; 87 `.kq.json` hợp lệ; `csc` C# 5 mã thoát 0. Điểm lệch MỚI (có cảnh báo):
  `truonghoc` `[269213,46372]` 95,04 | 93,38, `± 30 m, 7435 đối tượng`.
  NÊN SỬA (CHƯA làm, chuyển mốc B): (1) `07_CAD/01_TRI_THUC_VE/TU_VUNG.md:48` + `07_CAD/18_MCP/TU_VUNG.md:48` chưa ghi `hop` cho `cach:"khoi"`, khung tự
  đặt, trường `canh_bao`; (2) 3 ca mới đều op một điểm ⇒ bỏ `i == 0 &&` ở `NhanVung.cs:4383` vẫn ĐẠT: thêm một ca op 2 điểm.
  GHI CHÚ: cảnh báo gần như LUÔN bật trên bản vẽ nhiều tờ dù m² đúng (một vòng tròn cách 200 m cũng gây) ⇒ chỉ hết khi nơi gọi truyền `hop`;
  `Spec.cs:174` đuôi ` (bản vẽ nền …)` nay nằm sau dòng cảnh báo cuối (chỉ đọc mã).
  (f) CHƯA kiểm: hatch ngoài khung (chưa có ca riêng), UCS khác World, `INSUNITS` 0 / inch; `ChayNen` và `cad_chay` qua máy chủ MCP thật (chỉ đọc mã);
  `thu_gui.ps1`, `build.bat`; bản thật mới quét 3 / 17 tầng của `dap_an.json`; nguyên nhân hình học của lệch 1,66 m² (không truy, theo cách (1)).
  (g) Hạn mức lượt này: cửa sổ 5 giờ 48 ⇒ 61 %, tuần Fable 82 ⇒ 85 % (reset 24/12 ~01:00), ngữ cảnh phiên điều phối 30 ⇒ 39 % ⇒ chuyển phiên nhánh.
- VIỆC KẾ (21/12 ~10:50, phiên nhánh fresh):
  (1) Mốc D = (5b) + (6) mục "16/12 tối" ⇒ B ⇒ E.
  (2) YÊU CẦU CỦA MỐC B (từ nợ mốc A): nơi gọi tự động (lệnh giao diện, nút bật khối cứng) LUÔN truyền `hop` = tờ / tầng và hiện `canh_bao` cho người
  dùng. Hiện KHÔNG có mã C# nào tự sinh op `vung_tu_dong` (`rai_phong` / `PCCC_RAI` không đi qua `NenKhoiQuanhDiem`) ⇒ chưa có nơi gọi nào phải sửa;
  tài liệu chưa nhắc `hop` + `canh_bao`: `07_CAD/01_TRI_THUC_VE/TU_VUNG.md:48`, `07_CAD/18_MCP/TU_VUNG.md:48`,
  `07_CAD/01_TRI_THUC_VE/nhan_dang/train_vung_khoi_cung.md:25`, `:134`, `07_CAD/.claude/skills/tkpccc-ve-cad/SKILL.md:34`, `:43` (file skill: auto mode
  của app chặn sửa `.claude/skills`, người dùng sửa tay hoặc cấp quyền). Thêm ca op 2 điểm (NÊN SỬA (2) ở trên).
  (3) Tuần Fable 85 %: mỗi lượt `cad-lap-trinh` + `cad-review` ≈ 13 % cửa sổ 5 giờ, ≈ 3 % tuần ⇒ mốc D chia lượt nhỏ, tới 95 % thì dừng theo QUY TẮC SỐ 1.
  Bài học lượt này: (1) cách "cảnh báo" đóng trong MỘT lượt mã + MỘT lượt review (4 vòng vá hình học trước đó không đóng được) ⇒ lệch còn lại cỡ
  1–2 % mà nơi gọi tránh được bằng tham số thì báo, đừng vá; (2) review quét bản thật theo `dap_an.json` (74 gói) ra thêm điểm lệch mà ca dựng không
  thấy ⇒ lần review hình học nào cũng nên quét ≥ 1 tầng bản thật không `hop` | có `hop`; (3) script review ghi `.scr` thiếu xuống dòng cuối làm
  accoreconsole kẹt ở `_.QUIT` ⇒ `.scr` luôn kết thúc bằng dòng trống.
- 21/12 ~12:00 (phiên nhánh fresh; `cad-lap-trinh` MỚI 1 lượt ≈ 26 phút; 3 bộ thử phiên điều phối tự chạy) —
  **mốc D (5b) SOÁT XONG, mã plugin KHÔNG sửa; chỗ (a) CHỜ NGƯỜI DÙNG; (6) CHƯA ⇒ mốc D CHƯA XONG**:
  (a) Đo NAY (`12_KET_QUA/KHOI_CUNG_12_12/moc_D/`: báo cáo `bao_cao_5b.md`, công cụ `do.ps1`, `thu.ps1`, `so.cjs`, `ve.cjs`, `anh.ps1`, `sua.ps1`; DLL bản
  chép `C:\TKPCCC_THU\moc_D\` nay / kg / kb / sua, chạy lại bằng tham số `nobuild`): `truonghoc` 37 vùng; tắt 9 (g) trên bản chép ⇒ 40 vùng ⇒ toàn bộ
  chênh 40 ⇒ 37 do 9 (g) (`DauVui`), 9 (h) không đổi gì ở bản này; 3 bản lẻ mỗi bản khác đúng 1 phòng.
  (SỬA 22/12: "40 ⇒ 37" là số vùng `doc vung` trả; `rai_phong` VẼ 43 ⇒ 38. P. Chuẩn bị cũ đã có vùng 14,75, nay 15,07.)
  (b) Kết luận từng chỗ (của `cad-lap-trinh` theo ảnh in nền + hình học; phiên điều phối CHƯA xem ảnh, `cad-review` CHƯA, người dùng CHƯA xem):
  hành lang 55,4 MẤT (x 225960..247740 × y 105720..109940) — **CẦN NGƯỜI DÙNG**: muốn về 55,4 phải bật lại CẢ HAI nắp (góc chữ L tường 2 nét ở
  x 234762, không phải đầu tường; và trụ của buồng thang); chỉ thu hẹp ở góc L thì 55,4 vẫn không về; bỏ hai cầu giả thì hành lang thông sảnh nhỏ, qua
  nét bậc `N-THAY1` rồi ra ngoài nhà (ảnh `moc_D/a_can_nguoi_dung.png`: đỏ cũ, xanh mới, thoi tím = nắp `nap_vui`) ·
  buồng thang 3,05 + 5,41 MẤT — ĐÚNG (trụ 100 × 200 giữa cặp nét `net thay 1` đọc là tường; cầu cũ 1,65 m và 2,28 m là cầu giả) ·
  Phòng Bộ môn Lý 1 66,05 + 32,25 ⇒ 92,12 — ĐÚNG (một phòng, không có tường ở x 260923; cầu cũ do trụ áp tường x 263982..264542) ·
  hành lang trên 242,47 ⇒ 279,8 — ĐÚNG (đầu tường ngăn x 274062 tựa tường hành lang; cầu cũ 3 m cắt ngang hành lang, không có tường) ·
  P. Chuẩn bị thêm 15,07 — ĐÚNG (phòng có tên, tường, cửa) ·
  nhà phố T1 P.giặt 3,26 ⇒ 3,46 — ĐÚNG (hốc 250 × 796 giữa hai hộp, không có tường ở x 13966; đích TRAIN 3,71 cũng chứa hốc) ·
  Hoàng Gia T3 85,74 ⇒ 86,02 — ĐÚNG (khấc tường 100 / 200, vùng nay tới mặt tường thật) · karaoke SV T1 19,7 ⇒ 20,19 — ĐÚNG (khấc 200 × 100).
  (c) Sửa DUY NHẤT: `07_CAD/04_KIEM_THU/chay_thu.ps1` ca "Khoi cung 9 (a)-(c) nha pho T1" 3,26 ⇒ 3,46 + 2 dòng chú thích ASCII. `KhoiCung.cs`, `NhanVung.cs`
  KHÔNG đổi ⇒ không ca thử mã mới, không đo điểm thiếu `hop` | có `hop` (không tiêu chí mới nào cần nhận).
  (d) 3 bộ thử (`moc_D/`, `exit.txt` `cong 0 / thu 1 / mcp 0`): cổng `TONG duyet: DAT 5 LOI 0 BO QUA 0 | chup: GIU 12 DOI 0 BO QUA 0 | 92 giay`, không dòng
  `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY`; `chay_thu.ps1` 338 ĐẠT / 5 LỖI cũ (Compare-Object với `no_A4\thu.log`: chỉ MẤT đúng ca nhà phố T1,
  không lỗi mới) / 5 BỎ QUA (shell app vẫn chưa có Python trong PATH); `thu_mcp.ps1` `TAT CA DAT`. **Baseline NAY 338 / 5 / 5.**
  (e) CHƯA kiểm: `truonghoc` dãy phòng phải 68,72–69,38 ⇒ 68,93–69,59 (mới xem một ảnh `z_f.png`, dải 130 mm cạnh cột chưa kết luận), 110,01 ⇒ 111,68,
  164,23 ⇒ 166,02, 15,22 ⇒ 15,54, 5,41 ⇒ 5,79; vì sao `rai_phong` bỏ vùng hành lang 59,32 khi chỉ mở góc L; karaoke L1 / T1, Hoàng Yến, Hưng Hoá không
  chạy lại (mã không đổi; ca karaoke L1 trong `chay_thu.ps1` ĐẠT); DLL đo dựng từ cây làm việc, gồm `Lenh.cs` chưa commit của phiên khác; mã 9 (g)–(h)
  của 16/12 CHƯA TỪNG qua `cad-review`.
  (f) Hạn mức lượt này: cửa sổ 5 giờ 63 ⇒ 69 % (trước khi chạy bộ thử), tuần Fable 86 ⇒ 87 %, ngữ cảnh phiên điều phối 29 ⇒ ≈ 40 % ⇒ chuyển phiên nhánh.
- VIỆC KẾ (21/12 ~12:00, phiên nhánh fresh):
  (1) HỎI NGƯỜI DÙNG chỗ (a), gửi kèm `moc_D/a_can_nguoi_dung.png`: hành lang trường học x 225960..247740 × y 105720..109940 có cần vùng đầu báo không?
  CÓ ⇒ kết thúc ở nét bậc y 105721 hay ở mép buồng thang (đây là LUẬT MỚI, không phải nới 9 (g); ghi `phong_vung.md` trước rồi mới sửa mã);
  KHÔNG ⇒ coi là hành lang bên hở một mép (agent dẫn QCVN 10 1.5.11, CHƯA tra nguyên văn: tra bằng skill `tkpccc-tra-quy-chuan` trước khi ghi luật).
  (2) (6) mục "16/12 tối": MỘT `cad-review` MỚI, phạm vi = diff mốc D từ `853ce33` (chỉ số ca nhà phố T1) + mã 9 (g)–(h) của 16/12 (`DauVui`,
  `CatVongHanhLang`, mốc `ee48eb8`..commit 16/12 tối, chưa từng review) + soát lại bằng ảnh các kết luận ĐÚNG ở (b) và các chỗ CHƯA kiểm ở (e) + quét
  ≥ 1 tầng bản thật theo `dap_an.json`; báo cáo `moc_D/review.md`. Rồi xuất DXF train vòng 4, gom câu hỏi (k)–(p) KÈM ẢNH KHOANH (`hoi_vong3/khoanh.py`)
  hỏi người dùng MỘT lần cùng câu (a).
  (3) Đủ: người dùng trả lời (a) + `cad-review` 0 CHẶN + 3 bộ thử đạt ⇒ ghi "D — XONG" ở Sổ mốc + dòng tiêu đề mục 18/12 + `LICH_SU.md`. Rồi mốc B (kèm
  yêu cầu ở VIỆC KẾ (2) mục "21/12 ~10:50") ⇒ E.
  Bài học lượt này: (1) soát "đổi số vùng" bằng cách TẮT luật nghi ngờ trên bản chép DLL rồi so từng chỗ ⇒ biết chắc luật nào gây, một lượt agent là
  xong; (2) chỗ muốn "về số cũ" mà phải bật lại cầu giả thì không vá: đó là câu hỏi luật cho người dùng; (3) ca thử ghi số cũ chỉ sửa khi hình học
  chứng minh số mới (ghi bằng chứng ngay trong chú thích ca).
- 21/12 ~14:00 (phiên nhánh fresh; MỘT `cad-review` MỚI ≈ 17 phút, 243k token; không file repo nào đổi ngoài hai file sổ) —
  **mốc D: người dùng CHỐT (a) "Không cần vùng"; `cad-review` 1 CHẶN / 3 NÊN SỬA / 6 GHI CHÚ ⇒ mốc D CHƯA XONG; DXF vòng 4 + (k)–(p) CHƯA**:
  (a) Người dùng trả lời 21/12 (ở phiên điều phối (5b), phiên đó chuyển lại bằng tin nhắn phiên), nguyên văn: "Không cần vùng" cho hành lang trường học
  x 225960..247740 × y 105720..109940 ⇒ giữ không vùng, KHÔNG bật lại cầu giả để về 55,4. Người dùng CHỈ chốt "không cần vùng": lý do "hành lang bên
  hở một mép" + QCVN 10 1.5.11 là lời agent, CHƯA tra nguyên văn ⇒ CHƯA ghi thành luật ở `phong_vung.md` (muốn ghi thì tra bằng skill
  `tkpccc-tra-quy-chuan` trước; không khớp thì chỉ ghi quyết định của người dùng cho đúng hình này, không dẫn điều khoản).
  (b) Review: `12_KET_QUA/KHOI_CUNG_12_12/moc_D/review.md` (nháp `rv_*` cùng thư mục). **CHẶN 1** `07_KIEN_TRUC/cad/KhoiCung.cs:2075` (nhánh góc lõm
  của `DauVui`, liên quan `:2029`): góc chữ L tường 2 nét có ô góc hở, hai nhánh dày khác nhau (`truonghoc`, góc P. DỤNG CỤ, nhánh 100 / 200): 9 (g) bỏ
  cầu của nắp nhánh mỏng nhưng nắp nhánh dày `234762.6,105621.9 → 234962.6,105621.9` (u = +y) VẪN bắc cầu 2,62 m ngang hành lang ở x 234763..234963,
  nơi không có tường. DLL `nay`: `vung_tu_dong` [230000,107000] trả 20,99 m², hộp [225962,105721,234763,108242]; DLL `kg` cùng điểm thuộc 55,4. Đây là
  chính chỗ (a); `bao_cao_5b.md` mô tả thiếu cầu giả này. Chưa biết mảnh 20,99 có phải số 21,3 trong `bo_khu_khong_bao` của `rai_phong` không.
  NÊN SỬA: (1) "40 ⇒ 37" là số `doc vung` trả, `rai_phong` VẼ 43 ⇒ 38; `doc` thiếu 63,39 + 3,05 + 14,75 (`kg`) và 63 (`nay`) ⇒ câu "P. Chuẩn bị cũ
  không vùng" SAI (cũ đã vẽ 14,75 ⇒ nay 15,07), ô X 3,05 của thang phải cũng mất, vùng 63,39 ⇒ 63 chưa ai xem (chưa biết ở đâu); (2) `KhoiCung.cs:2071`
  `tuong` nhận MỌI khối Loai 1 trong khi `phong_vung.md:116` ghi "chỉ xét tường" (`truonghoc`: khối kề là khối 2 nét layer `net thay 1` (lan can) và
  khối 360 × 130 không có đối tượng tường; kịch bản làm sai vùng chưa tái hiện); (3) 9 (g)–(h) chỉ có MỘT ca bản thật (karaoke L1), không ca dựng
  cho từng nhánh.
  (c) Kiểm lại độc lập: 7 / 7 kết luận ĐÚNG của (5b) được đồng ý về KẾT QUẢ (tự đo lại 5 chỗ bằng DLL `kb`: Lý 1, dãy phòng phải, nhà phố, Hoàng Gia
  T3, karaoke SV T1, số cũ đều về đúng); hai lời giải thích sai: P. Chuẩn bị (như NÊN SỬA 1), hành lang trên 242,47 ⇒ 279,8 cơ chế là góc lõm ở nút
  chữ T hở, không phải hai góc phẳng. Buồng thang: hai mảnh cũ là mảnh giả, nhưng mặt nửa vế thang trái vẫn kín (`vung_tu_dong` 5,25) mà `rai_phong`
  không vẽ. Chỗ (e) của mục 12:00: dãy phòng phải ĐỒNG Ý (tới đúng mặt tường y 75192, ăn 50 × 550 mm vào block cột do làm gọn; mới soát một ranh
  75k, bốn ranh kia chưa); 110,01 ⇒ 111,68, 164,23 ⇒ 166,02, 15,22 ⇒ 15,54 ĐỒNG Ý phần mép (tới nét `N_TUONG`); 5,41 ⇒ 5,79 (x 290403) KHÔNG KẾT
  LUẬN ĐƯỢC (mảnh nửa vế thang, mép phải x 292423 không có nét nào). Hành lang (a): đoạn x 234963..237363 không có tường, chỉ hai nét bậc `N-THAY1`
  y 105722 / 105742, cầu giả cũ chạy đúng trên hai nét đó.
  (d) Quét bản thật: karaoke L1 14 / 14 điểm bằng nhau (đáp án = thiếu `hop` = có `hop`); `truonghoc` T 37 điểm, 2 lệch thiếu | có `hop` (Lý 1
  93,78 | 92,12; Lý 2 95,04 | 93,38), cả hai có `canh_bao`; 12 điểm `vung_tu_dong` lệch đa giác đáp án 0,23–0,54 m², giống nhau ở hai chế độ (do
  `rai_phong` nhập dải, có sẵn). Bộ thử kiểm THEO LOG `moc_D/` (không chạy lại): `exit.txt` cong 0 / thu 1 / mcp 0; `thu.log` 338 ĐẠT / 5 LỖI cũ /
  5 BỎ QUA, so `no_A4` chỉ thiếu đúng ca nhà phố T1; `cong.log` DAT 5, GIU 12, không dòng cảnh báo; `mcp.log` `TAT CA DAT`; diff `chay_thu.ps1` ASCII,
  vẫn so khớp đúng 3,46. Review CHƯA làm: ca dựng / đột biến (không được build), 9 (h) chỉ đọc mã + karaoke L1, đơn vị khác mm, UCS khác World.
  (e) Hạn mức: cửa sổ 5 giờ 74 ⇒ 94 % (reset 21/12 14:00), tuần Fable 88 ⇒ 93 % (MỘT `cad-review` ≈ 5 % tuần Fable; reset 24/12 ~01:00), ngữ
  cảnh phiên điều phối 29 ⇒ 36 % ⇒ ghi sổ, chuyển phiên nhánh.
- VIỆC KẾ (21/12 ~14:00, phiên nhánh fresh; KHÔNG hỏi lại câu (a)):
  (1) MỘT `cad-lap-trinh` MỚI sửa CHẶN 1 (đọc `moc_D/review.md` trước): ghi luật TRƯỚC ở `phong_vung.md` 9 (g) (góc chữ L hai nhánh dày khác nhau,
  ô góc hở: nắp nhánh DÀY cũng không bắc cầu; luật theo hình, không theo bản vẽ) rồi mới sửa `DauVui`; thêm ca dựng cho từng nhánh 9 (g) (NÊN SỬA 3)
  và xử lý NÊN SỬA 2 (`:2071` chỉ xét tường, HOẶC sửa câu ở `phong_vung.md:116` cho khớp mã: chọn cách không đổi số bản thật). Đo trước | sau 5–10
  điểm bản thật thiếu `hop` | có `hop`: DỰ KIẾN chỉ đổi `truonghoc` [230000,107000] 20,99 ⇒ không vùng (khớp "Không cần vùng" — đây là suy ra của
  phiên điều phối, hành lang hết cầu giả thì thông ra ngoài nhà qua nét bậc); karaoke L1 giữ 14 / 14, Hoàng Yến V4 giữ; điểm nào khác đổi m² thì DỪNG,
  báo số đo. Trả lời luôn: mảnh 20,99 có phải 21,3 của `bo_khu_khong_bao` không, vùng 63,39 ⇒ 63 ở đâu.
  (2) Phiên điều phối chép `moc_D/run3.ps1` sang `12_KET_QUA/KHOI_CUNG_12_12/moc_D2/`, chạy nền (≈ 25 phút, đọc `exit.txt`): cổng mã thoát 0 (nguyên
  dòng `TONG` + mọi dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY`); `chay_thu.ps1` 338 + ca mới ĐẠT / 5 LỖI cũ (Compare-Object với
  `no_A4\thu.log`) / 5 BỎ QUA; `thu_mcp.ps1` `TAT CA DAT`.
  (3) Review HẸP lần sửa (1) bằng MỘT `cad-review` MỚI, brief nhỏ (chỉ diff lần sửa + 5–10 điểm đo; tuần Fable 93 %: quá 95 % thì hẹn sau reset
  24/12 ~01:00, không đổi model review khi người dùng chưa cho).
  (4) SAU khi (1)–(2) đạt (vùng `truonghoc` có thể đổi): MỘT `cad-lap-trinh` MỚI, không sửa mã plugin: xuất DXF train vòng 4 (cách vòng trước:
  `12_KET_QUA/KHOI_CUNG_12_12/dxf/README.md`, `ra_dxf.py`, mục 6 file train) + ẢNH KHOANH câu (k)–(p) (`hoi_vong3/khoanh.py`), ra
  `moc_D/hoi_vong4/` kèm `cau_hoi.md`. Gom thêm câu từ review: mảnh nửa vế thang 5,41 ⇒ 5,79 (x 290403, mép phải x 292423 không nét) và mặt nửa
  vế thang trái kín 5,25 mà `rai_phong` không vẽ (có cần vùng ở vế thang không). Hỏi người dùng MỘT lần, gửi ảnh bằng SendUserFile.
  (5) Đủ `cad-review` 0 CHẶN + 3 bộ thử đạt ((a) đã có trả lời) ⇒ ghi "D — XONG" ở Sổ mốc + dòng tiêu đề mục 18/12 + `LICH_SU.md`; rồi mốc B (kèm
  VIỆC KẾ (2) mục "21/12 ~10:50": `TU_VUNG.md:48` hai bản + ca thử op 2 điểm cho `canh_bao`) ⇒ E.
  Bài học lượt này: (1) báo cáo soát của agent viết mã phải qua review ĐỘC LẬP có tự đo: 7 / 7 kết quả đúng nhưng 2 lời giải thích sai và sót một
  cầu giả ngay chỗ đang hỏi người dùng; (2) đếm vùng phải nói rõ nguồn (`doc vung` 37 khác `rai_phong` vẽ 38); (3) một `cad-review` Fable đủ 4 phần
  tốn ≈ 5 % tuần Fable, ≈ 20 % cửa sổ 5 giờ: tuần còn < 10 % thì chỉ giao review hẹp.
- 21/12 ~15:15 (phiên nhánh fresh; HAI `cad-lap-trinh` Opus ≈ 28 + 32 phút, 218k + 204k token; phiên điều phối không viết mã) —
  **mốc D: CHẶN 1 sửa MỘT PHẦN (cầu góc chữ L 2,62 m hết; còn cầu giả thứ hai 3,87 m dạng khác) ⇒ mốc D CHƯA XONG; 3 bộ thử ĐẠT; review hẹp CHƯA
  (tuần Fable 96 %); DXF vòng 4 + (k)–(p) CHƯA**:
  (a) Lần 1 DỪNG, mã gỡ về HEAD (bản vá thử `12_KET_QUA/KHOI_CUNG_12_12/moc_D2/sua_ma_thu.diff`): luật "nắp chung đỉnh với nắp vui vuông góc ⇒ cầu
  chỉ dài bằng bề ngang nắp mỏng" khớp 21 nắp `truonghoc` ⇒ đổi ngoài dự kiến: Lý 1 93,78 / 92,12 ⇒ 67,95 (`rai_phong` 66,05 + 34,57), Lý 2
  `rai_phong` 93,38 ⇒ 95,84, hành lang trên 279,8 ⇒ 278,39, vùng lạ 698,26.
  (b) Lần 2, mã GIỮ (`moc_D2/l2_sua_ma.diff`; gỡ thì gỡ tay theo file đó): `07_KIEN_TRUC/cad/KhoiCung.cs` `:1997` danh sách `vui`, `:2013` ghi nắp vui,
  `:2033–2034` cắt cầu khi `OGocL` > 0, `:2084–2112` hai hàm `OGocL` + `NetDen`. Luật ghi TRƯỚC ở `01_TRI_THUC_VE/nhan_dang/phong_vung.md:118–128`
  (bẫy 71 ở `train_vung_khoi_cung.md:123`, ghi "sửa một phần"): nắp chung đỉnh với một nắp vui vuông góc, hai nét ngoài cùng DỪNG ở đỉnh góc lồi
  (khép ô góc ⇒ ô là tường), ngoài cạnh góc lồi không có khối ⇒ cầu chỉ lấp ô góc. Agent thu hẹp hai lần: loại cầu hành lang trên (cặp nét giả áp
  mặt ngoài góc; cắt thì hành lang +0,24 m²) và ngã ba 200 / 200 ở x 233313 (nét chạy tiếp qua góc; cắt thì hai khu không đầu báo 21,3 + 17,2 gộp
  39,4). Biến thể "theo hình nét, không cần nắp vui" quá rộng (`truonghoc` đổi 9 vùng, Hoàng Gia 3): BỎ.
  (c) Đo thật, trước (DLL `C:\TKPCCC_THU\moc_D\nay`) | sau, thiếu `hop` | có `hop`: mọi điểm phải giữ TRÙNG số (Lý 1 93,78 / 92,12; Lý 2 95,04 /
  93,38; hành lang trên 279,8 theo `rai_phong`; karaoke L1 14 / 14; nhà phố T1 P.giặt 3,46; Hoàng Gia T3 86,02; karaoke SV T1 20,19; Hoàng Yến 26
  vùng `rai_phong`); `rai_phong` `truonghoc` 75 dòng không lệch dòng nào, `bo_khu_khong_bao` không đổi; cầu `truonghoc` 928 | 928, chỉ 3 cầu đổi
  (cầu góc 2,62 m + hai dải 1,8 m dưới ô lam hoa, không đổi m² nào; ảnh hai dải này CHƯA xem). Điểm ĐỔI: `truonghoc` [230000,107000] 20,99 ⇒
  **22,9**, hộp [225962,104371,235163,108242] ⇒ KHÔNG về "không vùng" như phiên trước suy ra. Lý do (đo bằng `doc`): cầu giả THỨ HAI 3,87 m ở
  x 235163..235263, y 104372..108242, dựng từ đỉnh mẩu tường 100 cạnh cột COT CT; có sẵn từ trước, bị cầu góc che. Hình: đầu mẩu tường có "tai" 100,
  nét 9C04 / 9C05 khép ô góc nhưng tai không ghép thành khối 2 nét nên không có nắp vui ⇒ dạng KHÁC luật ô góc; agent DỪNG, không thêm luật thứ
  hai. Hướng chưa thử: cho tai ghép thành khối trong `Ghep2Net`.
  (d) Hai câu review hỏi: mảnh 20,99 KHÔNG phải 21,3 của `bo_khu_khong_bao` (21,3 ở hộp [229963,112542,237863,115242], phía trên hành lang; 20,99
  không có trong danh sách; vì sao `rai_phong` không vẽ mảnh 20,99 CHƯA truy). Vùng 63,39 ⇒ 63 là PHÒNG HỌC LOẠI 2 cánh phải, hộp
  [292252.6 ⇒ 292422.6,105941.9,314202.6,115242.1], mép trái lùi 170 mm.
  (e) NÊN SỬA 2: sửa câu tài liệu (`phong_vung.md:116` + bẫy 69) thành "chỉ xét khối dải", mã `:2071` không đổi. NÊN SỬA 3: 3 ca dựng ở
  `04_KIEM_THU/chay_thu.ps1:2593–2616` (A góc lõm, B hai góc phẳng, C góc chữ L ô góc hở; A, B LỖI với DLL `kg`, C LỖI với DLL HEAD ⇒ ca bắt được
  lỗi). NÊN SỬA 1 (sổ ghi "40 ⇒ 37" theo `doc`, `rai_phong` vẽ 43 ⇒ 38) đã sửa câu ở mục "21/12 ~12:00" ngày 22/12.
  (f) 3 bộ thử với mã lần 2 (log `12_KET_QUA/KHOI_CUNG_12_12/moc_D2/`, `exit.txt` cong 0 / thu 1 / mcp 0): cổng `TONG duyet: DAT 5 LOI 0 BO QUA 0 |
  chup: GIU 12 DOI 0 BO QUA 0 | 94 giay`, không dòng `TUT` / `TANG` / `DOI` / `NHAC` / `SO VUNG MAY`; `chay_thu.ps1` 341 ĐẠT (338 + 3 ca mới,
  không ca ĐẠT nào mất) / 5 LỖI cũ (Compare-Object với `no_A4\thu.log`: không lỗi mới) / BỎ QUA y như `moc_D\thu.log`; `thu_mcp.ps1` `TAT CA DAT`.
  (g) Hạn mức 15:15: cửa sổ 5 giờ 12 % (reset 19:00), tuần Fable 96 % (reset 24/12 ~01:00) ⇒ review hẹp DỜI sau reset; ngữ cảnh phiên điều phối
  43 % ⇒ ghi sổ, chuyển phiên nhánh. Skill nhỏ không ghi (auto mode chặn sửa `07_CAD/.claude/skills/**`): runbook là mục này. Báo cáo đủ của hai
  agent: `moc_D2/bao_cao_sua.md` (mục "Lần 2" có bảng 21 nắp).
- VIỆC KẾ (21/12 ~15:15; KHÔNG hỏi lại câu (a)):
  (1) MỘT `cad-lap-trinh` MỚI (Opus) xử lý cầu giả thứ hai 3,87 m (đọc `moc_D2/bao_cao_sua.md` mục "Lần 2" trước; công cụ `moc_D2/dung.ps1`,
  `ca.ps1`, `go2.ps1`, `rv2.ps1`): chẩn đoán hình "tai" ở mẩu tường 100 cạnh cột COT CT, ghi luật TRƯỚC ở `phong_vung.md`, thử hướng `Ghep2Net`;
  đo lại ĐỦ các điểm giữ ở (c). Đích: cầu 3,87 m hết + điểm giữ không đổi; [230000,107000] ra gì thì ghi số ĐO (đừng suy ra "không vùng"). Đổi điểm
  khác thì DỪNG. Không ra sau MỘT lần ⇒ hỏi người dùng MỘT câu: nhận cầu giả này làm nợ đã biết (`rai_phong` vốn không vẽ vùng ở hành lang đó) hay
  sửa tiếp.
  (2) 3 bộ thử (`run3.ps1` chép sang `moc_D3/`): cổng mã thoát 0, 341 + ca mới ĐẠT / 5 LỖI cũ, `TAT CA DAT`.
  (3) Review HẸP bằng MỘT `cad-review` MỚI, SAU reset tuần Fable 24/12 ~01:00 (không đổi model review khi người dùng chưa cho): diff
  `f1a1fde..HEAD -- 07_CAD/07_KIEN_TRUC/cad/KhoiCung.cs 07_CAD/04_KIEM_THU/chay_thu.ps1` + luật 9 (g) ở `phong_vung.md` + tự đo 3–5 điểm; tin trả
  về ≤ 15 dòng; báo cáo `moc_D2/review_hep.md`. Có CHẶN thì lặp tối đa 2 vòng rồi hỏi người dùng.
  (4) SAU (1)–(2): DXF train vòng 4 + ảnh khoanh (k)–(p) + hai câu vế thang (y như VIỆC KẾ (4) mục "21/12 ~14:00"), ra `moc_D/hoi_vong4/` +
  `cau_hoi.md`; hỏi người dùng MỘT lần, gửi ảnh bằng SendUserFile.
  (5) Đủ review 0 CHẶN + 3 bộ thử ⇒ "D — XONG" (Sổ mốc + tiêu đề mục 18/12 + `LICH_SU.md`), kèm sửa GHI CHÚ 2 của review (`phong_vung.md:50`, bẫy 69
  còn ghi "CHƯA soát") + NÊN SỬA 1; rồi mốc B (kèm VIỆC KẾ (2) mục "21/12 ~10:50") ⇒ E.
  Bài học lượt này: (1) "dự kiến về không vùng" là suy đoán SAI: bỏ một cầu giả làm lộ cầu giả khác bị nó che ⇒ đích của một lần sửa phải là "cầu X
  hết + điểm giữ không đổi", không phải m² suy ra; (2) điều kiện hình "chung đỉnh" quá rộng (21 nắp): luật ô góc phải kèm bằng chứng nét khép ô;
  (3) chẩn đoán trước (liệt kê nắp khớp + cầu cũ khép cái gì) rồi mới thu hẹp ⇒ lần 2 không đổi điểm giữ nào.
- 22/12 ~12:00 (phiên điều phối `43741421`, ultracode) — **mốc D CHƯA XONG: cầu giả 3,87 m HẾT nhưng soát thêm ra CHẶN C1, đang sửa**:
  (a) `OGocNet` (`KhoiCung.cs`, CHƯA commit) cắt cầu 3,87 m; 3 bộ thử đạt (cong 0 / 342 ĐẠT, 5 LỖI cũ / TAT CA DAT), 6 bản đo lại không đổi vùng, [230000,107000] không có mặt kín. Báo cáo `12_KET_QUA/KHOI_CUNG_12_12/moc_D3/bao_cao.md`. Tên `Ghep2Net` ở mục 21/12 là SAI, hàm thật là `ThemTuong2Net`.
  (b) Soát thêm bằng Opus (`moc_D3/soat_opus.md`, không thay `cad-review`), chạy 13 ca bằng DLL thật (`moc_D3/soat_*.kq.json`, `so_soat.cjs`): **C1 có thật, là hồi quy từ `b13d397` (đã ở `origin/main`)**: ô mở giữa hai góc chữ L không khép, hai phòng nhập một (K1–K4, K12); N2 (vách kính / mép bậc nối từ góc, K7, K8) và N6 (K9) cũng thật; N1 (K5) BỊ BÁC. 6 bản thật chưa vùng nào sai. Gốc: 9 (g) cắt cầu trước khi hỏi luật 4.
  (c) Đang chạy workflow `wf_8d4fbdeb-458`: một `cad-lap-trinh` sửa C1 (báo cáo `moc_D3/bao_cao_2.md`), hai bộ đề mù `moc_D3/mu1`, `mu2` (`cham.cjs`).
  (d) Câu (k)–(r): chỉ còn hỏi (m) và câu góc chữ L nhìn sang mặt tường (`moc_D/hoi_vong4/goc_l.png`); (n), (o), (p), (q)+(r) người dùng ĐÃ chốt, là LỖI MÁY chưa sửa (`moc_D/hoi_vong4/nhap_cau_hoi.md` mục 2, 3). `TU_VUNG.md:48` đã thêm `hop`, `canh_bao`.
- 22/12 ~14:20 (cùng phiên) — **mốc D CHƯA XONG: bản sửa C1 KHÔNG ĐỦ, đang thiết kế lại luật góc chữ L**:
  (a) Người dùng dặn 22/12 ~14:10: mọi khâu Fable 5.2 chạy Opus 5.6 max kiểu ultracode, được dùng nhiều agent. `cad-review` KHÔNG chờ 24/12 nữa (`PHAN_VAI_MODEL.md` đoạn CẬP NHẬT 22/12).
  (b) Bản sửa C1 (DLL nhãn `cuoi2`, CHƯA commit): hai đề mù đúng 273 / 394 và 296 / 366 (f1a1: 189, 281), không ca nào f1a1 đúng mà nó sai. Nhưng workflow phản biện `wf_7aded285-60a` dựng 60 ca nhắm chỗ yếu, chạy bằng DLL thật: f1a1 đúng 51, `cuoi` 11, `cuoi2` 5 (`moc_D3/soat2/hinh/de.json`, `cham.cjs`); `soat2/kt/ca_tru.json` thêm 8 ca. Góc chữ L đối diện mẩu tường ngắn, cột ở góc, trụ giữa hai cửa, ốp, khung bao, tường bo, góc L polyline kín, kính hở 10 mm, cửa có cánh: máy gộp hai phòng. Gốc: mốc D đảo mặc định thành "không khép, trừ khi nhận ra bằng chứng", mà danh sách bằng chứng không bao giờ đủ. Lỗi cùng họ có ở `origin/main` từ `b13d397`. Tóm tắt 5 agent: `moc_D3/soat2/ket_qua.json`.
  (c) KHÔNG hỏi câu "góc chữ L nhìn sang mặt tường" nữa: người dùng đã trả lời 15/12 ("Không tách, gộp một vùng", `phong_vung.md:85`) và 01/12; riêng hành lang mở ra sảnh thì tách (26/11, 10/12, 14/12). Chỉ còn hỏi (m).
  (d) Đang chạy `wf_c9a7f4f1-d4d`: hai thiết kế độc lập `moc_D3/tk1` (quyết định lúc bắc cầu), `tk2` (bắc như f1a1 rồi bỏ cầu theo mặt kín), và đề mù `moc_D3/mu3`. Hợp đồng H1–H7 nằm trong kịch bản workflow. Xong thì chấm hai DLL bằng AutoCAD thật, chọn một, đưa vào cây.
  (e) `chay_thu.ps1`: đã thêm ca `canh_bao` (d) một op hai điểm; bỏ `i == 0 &&` ở `NhanVung.cs` thì ca này LỖI.
  (f) Lỗi có sẵn ở bản vẽ thật, làm sau mốc D: nhà phố tầng lửng P.M01, P.M02 bị cắt trái vùng người dùng đã chốt (`kq5`: 26,76 và 21,46; máy 21,73 và 14,26 + 6,60); cầu từ góc hộp WC / tủ PCCC làm mất vùng ở Hoàng Gia T3 (khoảng 56 m²), T4 (khoảng 35), trường học (khoảng 17 + 33). Nhóm `chup` của cổng chụp luôn vùng sai: sửa đúng thì cổng đỏ, phải cho người dùng xem rồi mới chụp lại.
- 22/12 ~16:10 (cùng phiên, ultracode; Opus 5.6) — **mốc D: LUẬT GÓC CHỮ L VIẾT LẠI, mốc D CHƯA XONG (luật mới đã vào mã, 3 bộ thử đạt; soát bằng hình còn 3 lỗi, đang sửa)**:
  (a) Vì sao viết lại: từ `b13d397` góc chữ L chỉ lấp ô góc ở MỌI hình nên mất cả cầu thật. Hai đề mù đầu không lộ ra; đề nhắm chỗ yếu (60 ca) lộ:
  bản trước khi hỏng (`f1a1fde`) đúng 51, `b13d397` + vá 21/12 đúng 11, bản vá sáng 22/12 đúng 5. Hai agent thiết kế độc lập, chấm bằng AutoCAD thật
  trên cùng bộ đề, chọn bản đúng nhiều hơn và mã ngắn hơn, rồi ghép hai thứ của bản kia (góc vát 0,12 m; dò má 0,6 m).
  (b) Luật mới (9 (g) `phong_vung.md`, mã `KhoiCung.cs` từ `DungCau`): mặc định KHÉP. Chỉ không bắc cầu ở góc chữ L khi mép xa là mặt tường chạy qua
  cả hai bên VÀ dải trống hẳn (người dùng 15/12 "Không tách, gộp một vùng"); trừ miệng hành lang dài từ 3 lần bề rộng mở ra gian rộng hơn thì tách.
  (c) Điểm (số nhà đúng; trước khi hỏng / sáng 22/12 / bản mới): đề nhắm 60 ca 51 / 5 / 53; đề mù 1 (394) 189 / 273 / 274; đề mù 2 (366) 281 / 296 / 326;
  đề mù 3 (395, soạn sau cùng, không ai chỉnh theo) 145 / 171 / 214. 17 tầng thật: giữ 115 / 115 vùng đang đúng, 72 / 72 vùng người dùng duyệt, sửa thêm
  3 chỗ sai cũ (bếp Hưng Hòa 36,63 + 13,22 ⇒ 49,84; Hoàng Gia T5 28,03 ⇒ 31,92 và bỏ vùng giả 7,03 ở sân thượng); hai cầu giả trường học 2,62 m, 3,87 m không quay lại.
  (d) Cổng `cong_vung.cjs`: duyệt `DAT 5 LOI 0`; nhóm chụp ĐỔI 2 tầng (Hưng Hòa T1, Hoàng Gia T5) nên mã thoát 1. Đây là sửa ĐÚNG, đáp án chụp giữ vùng sai cũ:
  chờ người dùng xem ảnh (câu 1 `cau_hoi.md`) rồi mới `--ghi_chup` hai tầng đó.
  (e) Ca M, N của `chay_thu.ps1` (thêm sáng 22/12) có đáp án SAI (hình là hành lang 4,85 lần miệng, theo lời người dùng phải tách): đã đổi hình.
  (f) Bộ thử: chay_thu 368 đạt, đúng 5 lỗi cũ; thu_mcp TAT CA DAT; cổng duyệt 5 / 5, nhóm chụp đổi 2 tầng chờ người dùng xem. Review: agent phá luật bằng hình ra 3 CHẶN (ở hình tự dựng, không ở 17 tầng thật); cad-review chưa trả lời lúc ghi.
  (g) Công cụ (`12_KET_QUA/KHOI_CUNG_12_12/moc_D3/`, không commit): `cham_het.sh <nhãn> <dll> [gói]` chấm mọi đề + 17 tầng trong ≈ 4 phút; `cham_that/cham_that.cjs`
  (236 đích trên 17 tầng); `cham_that/hinh_doi.py` vẽ ảnh trước / sau; `run3.ps1` chạy 3 bộ thử.
  (h) Nợ của luật góc chữ L (đã có từ trước, không phải hồi quy): hai góc chữ L vẽ polyline kín đối nhau; tường đúng 350 mm; mẩu tường ngắn dưới 0,3 m giữa góc
  và cửa (cửa phòng vệ sinh cách góc 100–300 mm: đề mù 3 sai 31 / 38); cửa vẽ cung bằng nhiều đoạn thẳng không nhận là cửa; hai phòng thông nhau qua trụ 400 (ca Q), cột ở góc phòng (ca P).
  (i) Soát mã còn lộ kết quả đổi theo HƯỚNG VẼ / THỨ TỰ VẼ, đã sửa: hai nhánh dày bằng nhau (`DauVui` trả 3), cửa sát góc (ô cửa tính trước, không theo cầu đã
  bắc), bước dò 0,047 m không trùng khoảng cách chẵn. 7 nhà x 8 hướng: đúng 56 / 56 (trước khi sửa sai 26). So `f1a1`: +196 / −9 dòng; cổng 91 giây (f1a1 92).
- 22/12 ~17:20 (cùng phiên, ultracode; Opus 5.6) — **mốc D CHƯA ĐÓNG: đã quá hai vòng sửa – soát, DỪNG, chờ người dùng quyết đóng mốc hay sửa thêm một vòng**:
  (a) Review lượt 1 (`cad-review` + 208 nhà tự dựng + soát 17 tầng) ra 4 CHẶN, đều ở hình tự dựng, đã sửa: sảnh có cột trên trục vách hành lang (`DungCau`: cầu dọc vách chiếm ô góc của miệng hành lang thì bỏ, bắc lại
  từ đầu; KHÔNG cho miệng hành lang bắc trước, cách đó hỏng hành lang có ô mở từ 2,0 m ở vách bên); tường hết ở cột nhô (`MatChayQua` gặp cột thì dò tiếp); cửa xếp zic zắc (`DaiTrong` đếm cả nét xiên); cửa vẽ bằng polyline rời (`CungCanh`).
  (b) Bản sửa đó (nhãn `cuoi5`) làm vùng giả 59,32 m² ở hành lang trường học quay lại (bấm [230000,107000], [240000,107000]; 17 tầng và cổng KHÔNG lộ): vá hẹp theo nét mép sàn (`cuoi6`, ca AN), chưa ai soát chéo.
  (c) Review lượt 2 (`moc_D2/review_hep_2.md`) ra 1 CHẶN do bản sửa sinh ra: hành lang bẻ góc có cột ở tường đối diện bị chẻ đôi. Bản vá 8 dòng của người soát (`C:\TKPCCC_THU\moc_D3\rv2\rv2.diff`) chữa được, đã ghép: `cuoi7`.
  (d) Sinh ngẫu nhiên 2.918 nhà x 4 biến thể (`moc_D3/sinh_nha.md`, ngoài AutoCAD), nhà đúng trọn: trước mốc D 17, `cuoi3` (3b1a9cb) 1.496, `cuoi5` 1.580. Còn nhóm B (CHẶN theo H4, `cuoi3` cũng sai): tường đối diện miệng hành lang có cửa phòng đúng
  trục góc thì hành lang nhập vào sảnh; nhóm C cùng gốc (nhìn xuyên ô mở sang đồ vật phòng bên). Sửa thử `C:\TKPCCC_THU\moc_D3\fz\lay_thu.cs`, `pha3.cs`: 1.773, nhưng 3 nhà xấu đi, chưa rút gọn, chưa AutoCAD.
  (e) `cuoi7` (mã trong cây), AutoCAD thật: 60 nhà nhắm chỗ yếu đúng 53; đề mù 274 / 394, 326 / 366, 218 / 395; 17 tầng giữ 115 / 115, duyệt 72 / 72, 258 vùng; hai điểm trường học sạch.
  (f) Bộ thử: chay_thu 375 đạt, đúng 5 lỗi cũ; thu_mcp TAT CA DAT; cổng duyệt 5 / 5, nhóm chụp đổi 2 tầng (sửa đúng, chờ người dùng xem ảnh).
  (g) 22/12 ~17:50: soát chéo lượt 3 phần vá cuối (`moc_D2/review_hep_3.md`, ngoài AutoCAD) ra **2 CHẶN MỚI do `rv2` sinh ra, ĐANG nằm trong mã đã commit (020201f)**; `cuoi5` không có hai lỗi này:
  (D) `toiCot`: cột ĐỨNG RIÊNG cách đầu tường tới 3 m bị coi là tường chạy tiếp ⇒ hai gian nhập làm một (22 nhà 20/20 ⇒ 0/20, 3 nhà trước mốc D cũng đúng); (E) `oTrongVach`: phòng / sảnh mở hết bề ngang ra hành lang,
  má bên kia là một khối chữ L ⇒ hành lang bị chẻ (18 nhà). 17 tầng thật: 0 tầng có hình này. Sửa thử 3 chỗ `C:\TKPCCC_THU\moc_D3\rv3\src_wdc` chữa cả hai, chưa AutoCAD, chưa ai soát. Mảnh đo cạnh cột (`HanhLang`) đứng vững.
  (h) 2.918 nhà ngẫu nhiên: `cuoi7` đúng trọn 1.752, không nhà nào kém `cuoi5` (máy của người soát, 2.810 nhà: 9 nhà kém, đều do (D)). Sửa nhóm A, B, C đo lại trên `cuoi7`: chép thẳng bản sửa cũ thì hỏng 781 nhà;
  sửa lại (`gop\fz7\lay_thu8.cs`) thì 1.939, 3 nhà xấu đi. Số và cách làm: `moc_D3/nhom_ABC.md`.
  (i) Thêm 10 ca AO..AX, bỏ mảnh nào thì đúng ca của mảnh đó đỏ (AutoCAD thật; cuối `moc_D3/bao_cao_5.md`). Bộ thử trên cây này: chay_thu 385 đạt, đúng 5 lỗi cũ; thu_mcp TAT CA DAT; cổng duyệt 5 / 5, nhóm chụp vẫn đổi 2 tầng chờ người dùng.
  (j) Đã xuất 8 DXF vòng 4 bằng `cuoi7` và gửi người dùng ba câu + ảnh lúc 17:28 (`moc_D/hoi_vong4/cau_hoi.md`, `dxf/`). Chưa trả lời.
  (k) Ba lượt sửa, lượt nào cũng sinh lỗi chặn mới (4 ⇒ 1 ⇒ 2): luật đang là tia dò + nhiều ngoại lệ. Trước khi vá tiếp nên thử cách ít ngoại lệ hơn: khép hết ô cửa / ô tới cột TRƯỚC, rồi mới đo nắp góc chữ L theo khối + cầu đã khép
  (tia gặp ô đã khép thì dừng, khỏi cần `oCua`, `toiCot`, `oTrongVach` riêng). Mới là ý, CHƯA thử; vướng đã biết: thứ tự bắc cầu (điều 5 của 9 (g)).
- 22/12 ~20:20 (phiên `08311ee3`, vòng sửa 4; ultracode, Opus 5.6 max) — **mốc D: NGƯỜI DÙNG CHỌN "SỬA THÊM MỘT VÒNG" và trả lời ba câu; đang chạy hai workflow**:
  (a) Câu 1 "đúng": bếp Hưng Hòa một vùng 49,84, Hoàng Gia T5 31,92 ⇒ `--ghi_chup` hai tầng đó khi mã vòng 4 đã vào cây. Câu 3 "hai vùng": hai góc chữ L lệch nhau thì tách ở chỗ hở (H3b).
  Câu 2 (nét khuất đầu thang): CHƯA trả lời, người dùng bảo xem bản vẽ thiết kế khách sạn Hoàng Gia trước (PDF 95 trang ở thư mục hồ sơ của họ, mặt bằng báo cháy trang 41–45), học cách họ rải từng vùng, không hiểu thì hỏi ngay.
  (b) Đề bài chung cho mọi agent, hợp đồng H1–H7, mức CHẶN / NÊN SỬA: `12_KET_QUA/KHOI_CUNG_12_12/moc_D4/brief.md`. Bộ đo gộp ngoài AutoCAD, khoảng một phút: `C:\TKPCCC_THU\moc_D3\v4\cham_chung.sh <bộ riêng> <src> <nhãn>`.
  (c) Workflow `wf_aa24df2b-87e`: c1 (vá tiếp), c2 (khép ô thật trước rồi mới đo góc chữ L), mỗi cách một agent khác tìm cách phá; kết quả ở `moc_D4/c1`, `c2`, `pha_c1`, `pha_c2`. Workflow `wf_b02da679-568`: đọc PDF, kết quả `moc_D4/pdf_hoang_gia/`.
  (d) ~20:40 PDF đọc XONG, đã bác bỏ: bài học ở `01_TRI_THUC_VE/mau/hoc-cach-rai-khach-san.md`. Đã hỏi người dùng ba câu (TRẢ LỜI ~21:00, xem (f)): khu thang không đặt đầu báo dù phía trên trống hay sàn kín, nét khuất chỉ để tìm ranh phòng, đúng không
  (thay câu 2); sân thượng T4 trục 5–7 bỏ vì hở trời hay vì không công năng; lối 1,0 m bên phải thang T5 có vẽ sót 2 đầu không (sơ đồ ghi 19, mặt bằng 17). Câu (p) đã có lời đáp: ô 1,3 × 1,9 m thuộc phòng 22,34 m².
  (e) Thước đo mới cho sau mốc D: đầu báo người dùng đặt mà không nằm trong vùng máy nào ở Hoàng Gia (cuoi7): T3 16/68, T4 12/50, T5 11/39, T2 1/14.
  (f) ~21:00 người dùng TRẢ LỜI cả ba câu, luật ở `cua_thang_khu.md` mục Thang (hai gạch đầu): khu thang bỏ ở mọi tầng thang đi qua, tầng cao hơn rải như thường (câu (m) khép, nét khuất không phải bằng chứng);
  sân tầng 4 trục 5–7 bỏ vì HỞ TRỜI, nhận bằng dấu X ở mặt bằng tầng trên, mặt cắt, mặt đứng; lối phải tầng 5 hở ngoài trời, sơ đồ ghi 19 là nhầm. Luật 11/12 ở `vung_diem_nut.md` coi sân đó là phòng ngủ: đã sửa.
  NỢ MÃ mới (sau mốc D): khối cứng chạy từng tầng nên không thấy dấu X tầng trên, đang vẽ thừa 146,44 m² ở sân tầng 4 Hoàng Gia (đa giác thứ ba của T4 trong `dap_an.json`, nhóm `chup`), và thiếu vùng ở sân tầng 5 trục C–D có mái (8 đầu báo).
  (g) ~21:15 hai cách đã nộp, đều NGOÀI cây mã, chưa cách nào vào plugin. Số đo ngoài AutoCAD (cuoi7 đang commit: 1.752 / 2.918 nhà ngẫu nhiên, 628 / 842 nhà vẽ tay):
  c1 (vá tiếp, viết lại `DungCau`): 1.943 và 679; hành lang tây Hoàng Gia T3, T4 thành một vùng 24,4 (đúng hơn); ca AD phải đổi đáp thành một vùng 44,5. c2 (khép ô thật trước): 2.048 và 668; hành lang tây T3, T4 vẫn bị chẻ.
  Cả hai giữ 17 tầng thật như cuoi7. Báo cáo, luật viết sẵn, ca thử, bản vá: `12_KET_QUA/KHOI_CUNG_12_12/moc_D4/c1`, `c2`; mã và DLL: `C:\TKPCCC_THU\moc_D3\v4\c1`, `c2`.
  Đang chạy: hai agent tìm cách phá (`moc_D4/pha_c1`, `pha_c2`, tới khoảng 21:45); chấm AutoCAD thật `moc_D4/cham_acad.sh c1 c2` ⇒ `moc_D4/cham_acad.log`, nhãn `v4c1`, `v4c2`.
  Chọn cách nào: trước hết không có lỗi CHẶN, rồi tới ít nhà sai, rồi ít ngoại lệ. Sau đó làm bước 2–4 của "Sửa thêm" ở VIỆC KẾ (0) ngay dưới.
  (h) ~21:30 phần còn lại của mốc D ở phiên nhánh "CAD mốc D vòng 4" (bàn giao `moc_D4/ban_giao.md`, sổ `moc_D4/dieu_phoi.md`). Người dùng chốt HỘP PCCC LÀ TƯỜNG (9 (g) `phong_vung.md`).
  AutoCAD thật: c1, c2 đều giữ 115/115, duyệt 72/72, cổng duyệt 5/5; hai điểm trường học không ra vùng. Nhóm chụp đổi 5 tầng mỗi cách (`moc_D3/cong_v4c1.txt`, `cong_v4c2.txt`); c1 thêm vùng giả 45,51 ở trường học.
  (i) NỢ MỚI, làm ngay sau mốc D: người dùng hỏi vì sao Hoàng Gia T3 thiếu vùng. Lý do từng phòng, bằng chứng, cách sửa: `moc_D4/T3_thieu_vung.md` (ảnh `pdf_hoang_gia/T3_ly_do_thieu.png`).
  Bốn gốc: cầu giả từ góc WC / hộp PCCC; vách kính không thành khối (`ThemTuong2Net` chỉ xét nét gần nhất, `ARC` bị đọc là cánh cửa); chữ WC / KHO xét theo điểm chèn; bàn có nửa vòng tròn bị nhận là lavabo.
  (h) ~21:45 (phiên nhánh của `08311ee3`): hai báo cáo phá đều còn CHẶN, mỗi cách sáu lỗi. Chạy chéo 1.786 nhà phá của cả hai bên: cuoi7 đúng 1.255, c1 937, c2 bỏ `HopBocCot` 948; hai cách CÙNG hỏng trụ giữa hai cửa
  và hai góc chữ L thẳng hàng có ô sát góc, là chỗ cuoi7 đúng. **CHỌN c1 làm gốc**: sáu lỗi của nó đều có bản vá đã thử (154 / 158 nhà đúng lại, nhà ngẫu nhiên 1.941, 17 tầng y hệt); c2 có một lỗi chưa ai vá được và
  dời mép vùng đã duyệt (Hoàng Gia T5 31,92 thành 32,40; nhà phố T2 6,60 thành 7,20). AutoCAD thật: c1, c2, c2 bỏ `HopBocCot` đều giữ 115 / 115, duyệt 72 / 72, cổng duyệt 5 / 5.
  Bỏ `HopBocCot` thì hành lang tây Hoàng Gia T3, T4 thành một vùng 25,10 (người dùng đã duyệt: hộp PCCC là tường) nhưng trường học THÊM vùng giả 45,51 m² ở (286843..298083, 38972..54222): phải hết trước khi vào cây.
  Đang ở VÒNG SỬA CUỐI, ngoài cây: đề bài `moc_D4/c1s/brief_sua.md`, lượt phá `c1s/brief_pha.md`. **Bàn giao đủ, phiên mới chỉ cần đọc `12_KET_QUA/KHOI_CUNG_12_12/moc_D4/ban_giao_2.md`.** Còn CHẶN sau vòng này thì dừng, hỏi người dùng.
  Đóng mốc D xong làm `moc_D4/T3_thieu_vung.md` trước mục (2) ở dưới.
(i) 22/12 ~22:15, người dùng xem ảnh Hoàng Gia T3 rồi giao thẳng (thắng thứ tự cũ "xong mốc D mới sửa T3"): hai góc so le "1 vùng hết đi"; vùng 6 (KHO) phải theo mặt tường, khoét hộp kỹ thuật;
hành lang không được tách vùng riêng; rải thử theo tiêu chuẩn cho xem; gom mọi train báo cháy về MỘT skill và plugin. Lời + cách hiểu: 9 (g) `phong_vung.md`, hai dòng 22/12 ~22:00.
- Thước mới (AutoCAD thật): `12_KET_QUA/KHOI_CUNG_12_12/moc_T3/do_tang.py <thư mục DLL> T3 T4 T5` so vùng máy với 68 + 50 đầu báo kỹ sư đã tự đặt. Mốc c1: T3 đúng 12/20 phòng, 16 đầu ngoài vùng; T4 12/17, 12 đầu.
  `cong17.sh` = cổng 17 tầng + danh sách vùng đổi. Cả hai giữ khoá "một accoreconsole" (`acad1.ps1`, `khoa.ps1`).
- Kết quả tới 23:45 (AutoCAD thật; mỗi bản riêng trên gốc c1, đều giữ duyệt 5/5, người dùng duyệt 72/72). Bản nộp: `moc_T3/<tên>/bao_cao.md`.
  `rai`: rải thử T3 trên 20 vùng đúng vẽ tay: 32 đầu nhiệt, 20/20 vùng đạt TCVN 7568-14 (`rai/kiem_rai.py`); ảnh `rai/rai_sau.png` đã gửi người dùng 23:36, chờ ý kiến. Sửa đầu lẻ sát tường, hàng hụt, số dim đè.
  `hop`: hành lang T3 72,82, T4 73,02, mỗi tầng MỘT vùng, lòng hộp ra khỏi vùng; mã `HopDac.cs` 260 dòng, ngưỡng lòng hộp ≤ 0,65 × 0,87 m chỉnh theo 17 tầng (người phá phải thử hai phía).
  T5 49,10 + 19,02 thành 71,18: chấp nhận, vì bản PDF của kỹ sư là hành lang 34,6 + sảnh 34,8, bản cũ cắt sai chỗ. T4 sân thượng 146,44 thành 155,48: không mái, kỹ sư không đặt đầu báo; máy chưa biết chỗ nào có mái, ghi nợ.
  `nhan`: KHO T3 3,06 m², 6 đỉnh, khoét ô kỹ thuật (đúng vùng 6 người dùng chỉ); KHO T1 3,00; chữ đọc theo hộp chữ thay điểm chèn. `net`: phòng 17 và 28,58 có vùng, góc kính cong.
  `goc`: 22,6; 27,6 một vùng, hành lang karaoke SV liền. `c1s` CHỐT 23/12 00:05 (`V4/c1s/snap/33_chot3d.cs`, báo cáo `moc_D4/c1s/`): 0 nhà hồi quy so cuoi7 (chạy chéo 1.499 / 1.786; cuoi7 1.327), hết lỗi karaoke SV T1;
  AutoCAD thật 5/5, 115/115, 72/72. CÒN một vùng MỚI so cuoi7: trường học 33,76 m² ở (286843, 51172), hành lang hở trước phòng HỌC PHẨM; bản `goc` làm plugin tự loại nó, bản ghép phải KHÔNG còn vùng này (so bằng `so_vung.py cuoi7 <nhãn>`).
  `gom`: nháp skill `tkpccc-bao-chay`, `luat_hien_hanh.md`, danh sách chỗ trỏ tên cũ; CHƯA chép vào repo, nhãn [CHỜ GHÉP] gỡ khi mã vào cây.
- GHÉP XONG 23/12 00:20 (`moc_T3/gop/bao_cao.md`, `cay.diff` áp vào cây bằng `patch -p1 --binary`, DLL `C:/TKPCCC_THU/moc_T3/gop`), AutoCAD thật: T3 20/20 phòng, T4 17/17, T5 4/4, 0 đầu báo của kỹ sư nằm ngoài vùng;
  hành lang 72,82 / 73,02 m² mỗi tầng một vùng; KHO 3,06; duyệt 5/5, 72/72, giữ 113/115 (hai ca phòng 16,4 nay tới đúng mặt kính, đáp án cũ do máy chụp); so cuoi7 không vùng giả mới, vùng 33,76 trường học đã hết đúng lý do.
  Đã có trong bản này: khối cứng là MẶC ĐỊNH (`cach_vung` = `cu` để quay về), dòng `ten_khong_vung`. Ảnh rải bằng vùng máy tự nhận `gop/T3_rai.png` đã gửi người dùng 00:25.
  Nợ: ca BB (sảnh mở hết bề ngang ra hành lang bị `nhap_dai` nhập lại), ba vùng trường học sai như cũ (278,83; 15,23; 166,03), trường học dựng chậm gấp đôi (6,1 s), 10 nhà thử P13a kém.
- TÌM LỖI XONG 23/12 03:30 (620 hình thử, AutoCAD thật; `gop/bac_bo.md`, `gop/pha1_ca.json`, `pha2_ca.json`): hai lỗi CHẶN, đều ở lệnh ĐO DIỆN TÍCH, không ở rải: (P2-1) bấm điểm ở bản vẽ có vật cách hơn 240 m thì báo lỗi oan (Hoàng Anh 2 T1 9/9 lần bấm);
  (P2-2) `PCCC_DIENTICH` tách ở vách lửng, trái lời "Mặc định gộp đi". Bộ test cũ chạy trên bản ghép lộ thêm: WC 3,6 m² của `TESTVUNGGIANPHONG.dwg` thành vùng; một mảnh 2,0 m² ở ca `kcrv`.
- `rai2` XONG: hành lang dưới T3 một dãy 2475 - 4950 - 4950 - 2475 chạy suốt qua ngã ba; hành lang T5 một dãy ba đầu; mọi vùng T2–T5 ĐẠT, số đầu không tăng (`moc_T3/rai2/`, chỉ đổi `Rai.cs`). Karaoke 123 T1 hành lang vòng 116,83 m² rải 8 đầu khói thay 7 (ô góc thuộc đoạn dài nhất, luật 30/11): nhận.
- MÁY SẬP 23/12 04:57 (màn hình xanh `0xEF`, hết RAM), workflow `wf_633e65a1-dcb` dừng giữa chừng; mã đang sửa còn nguyên trên đĩa. Gốc đã tái hiện: `accoreconsole` hết kịch bản mà còn đứng ở chỗ hỏi điểm
  thì kêu bíp liên tục, mỗi tiếng bíp `taskhostw` (âm thanh hệ thống) mở một luồng, 12 giây = 35.000 luồng, 2,4 GB. Trước MỌI đợt chạy accoreconsole: bật nền `moc_T3/canh_may.ps1` (tắt accoreconsole thử khi
  `taskhostw` > 1500 luồng hoặc RAM trống < 1,2 GB; đã thử, tắt sau 2,8 giây). Bản dùng chung cho repo `07_CAD/04_KIEM_THU/canh_may.ps1` do agent `thu` viết, vào cây cùng `chay_thu.diff`.
- CHẠY TIẾP từ 23/12 09:40: workflow `wf_bc604aaa-86d`, phần dở và luật chạy AutoCAD ở `moc_T3/tiep.md`; lại bị ngắt thì mở agent mới với đúng tệp đó + đề bài dưới đây.
- VÒNG SỬA CUỐI XONG 23/12 10:45 (`moc_T3/chot/bao_cao.md`, bộ test `moc_T3/thu/bao_cao.md`): hai lỗi CHẶN của lệnh đo diện tích hết; T3 20/20, T4 17/17, T5 4/4; bộ test bản chép 427 DAT, 6 LOI (5 cũ + một đáp án phải đổi vì KHO có tên là phòng).
  Lộ ra: đổi HẲN mặc định sang khối cứng làm sai vùng người dùng đã duyệt theo cách cũ ở khung 5–7 `hoc_bao_chay`, Karaoke 123, Quyết Thắng (`thu/bao_cao.md` mục (c)). KHÔNG đổi hẳn mặc định.
- QUYẾT 23/12 12:15: plugin TỰ CHỌN cách theo từng bản vẽ (`cach_vung` = `tu`): dựng cả hai cách, lấy cách không trống, không xé vụn gấp 3 lần, sót ít tên phòng hơn, phủ thêm trên 10 % sàn, ít mảnh hơn; hoà thì khối cứng. Thử trên 23 khung thật:
  đúng 17/19 khung có đáp án; khung 5 và Karaoke 123 T2 còn lệch 7 và 3 ô nhỏ (`C:/TKPCCC_THU/moc_T3/dieu_phoi/chon/luat.py`; luật dựng từ chính các khung này, cần thử khung lạ). Đang viết: workflow `wf_fc8a946c-db8`, đề bài `moc_T3/tuchon/de_bai.md`;
  song song một người soát lại bản `chot` (`wf_bc604aaa-86d`, nộp `chot/pha3_ca.json`). Xong cả hai, hết CHẶN: áp `tuchon/cay.diff` + `tuchon/test.diff` vào cây, chạy bộ test, rải thử gửi ảnh, gom skill (nháp ở `moc_T3/gom/`), ghi `LICH_SU.md`.
- Việc của workflow này (lượt đầu `wf_633e65a1-dcb` 03:42, nay `wf_bc604aaa-86d`): vòng sửa DUY NHẤT `moc_T3/chot/` (đề bài `chot/de_bai.md`, mục A1–A9, B1–B5), bộ test mặc định mới `moc_T3/thu/`, rồi một người phá hẹp (`chot/pha3_ca.json`). Còn CHẶN thì dừng, hỏi người dùng. CHƯA áp gì vào cây mã.
- VIỆC KẾ sau khi `gop` nộp: (1) hai agent phá + tự bác bỏ theo `moc_D4/c1s/brief_pha.md` trên bản ghép (thêm: hốc tường thật bị coi là hộp, vách kính, chữ tên); (2) `cad-lap-trinh` áp `gop/cay.diff` vào cây, ca thử vào `chay_thu.ps1`
  (đặt `{"cach_vung":"cu"}` trong `cai_dat.json` của bộ test cho ca cũ), `chay_thu.ps1` chỉ còn 5 lỗi cũ, `thu_mcp.ps1` đạt; (3) `cad-review`; (4) ảnh rải thử T3, T4 bằng vùng máy tự nhận gửi người dùng;
  (5) chép skill + `luat_hien_hanh.md`, xoá `tkpccc-chon-vung`, sửa chỗ trỏ theo `gom/thay_tham_chieu.md`; (6) khép mốc D + B.
- Câu để hỏi người dùng kèm ảnh, chưa hỏi: hành lang vòng quanh khối phòng (Hoàng Yến, karaoke HA1) giữ nhiều vùng như bản đã duyệt hay một vùng; hai đoạn hành lang có bậc hoặc chữ tên ở giữa; ô thông tầng 61,78 m² karaoke 123 T2 (đã rõ 24/12: trọn khoang 73,71, không hỏi nữa).

- VIỆC KẾ (22/12 ~17:50; đọc các mục trên trước):
  (0) CHỜ NGƯỜI DÙNG: đóng mốc D hay sửa thêm một vòng (đã hỏi 17:28 và ~17:50; đề xuất: sửa thêm, vì hai lỗi ở (g) là do bản vá). KHÔNG sửa mã khối cứng trước khi có câu trả lời.
  "Sửa thêm" ⇒ 1. workflow 2 agent làm NGOÀI cây, mỗi agent một cách: vá tiếp (`wdc` + A + B, C của `lay_thu8.cs`) và cách (k); chấm cùng bộ đo dưới. 2. Chọn một, `cad-lap-trinh` ghi luật rồi viết vào mã, thêm ca BA, BB (`rv3/ca_BA.json`, `ca_BB.json`) + ca cho A, B, C.
  3. `cham_het.sh <nhãn> <dll>` + bấm hai điểm trường học + `run3.ps1`. 4. `cad-review` bằng agent MỚI, không phải người viết bản vá. Còn CHẶN thì lại dừng hỏi.
  "Đóng mốc" ⇒ vẫn áp `wdc` (hai lỗi ở (g) là hồi quy) rồi làm 3, 4; ghi "D — XONG" vào Sổ mốc (dòng 28) + tiêu đề (dòng 11); A, B, C và phần còn lại thành nợ.
  Bộ đo ngoài AutoCAD: `C:\TKPCCC_THU\moc_D3\gop\fz7\so7.py` (2.918 nhà, khoảng 40 giây một đợt; cách chạy ở `nhom_ABC.md`); `C:\TKPCCC_THU\moc_D3\rv3` (nhà nhắm từng mảnh, mu1, mu3, ca kcgm; cách chạy ở cuối `review_hep_3.md`).
  (1) Ba câu ở `cau_hoi.md`: câu 1 "đúng" ⇒ chạy `cong_vung.cjs --ghi_chup` cho hai tầng Hưng Hòa T1, Hoàng Gia T5 (đọc đầu file đó), "sai" ⇒ đổi điều 2 của 9 (g); câu 2 = câu (m) thang nhà phố: ĐÃ trả lời 22/12 ~21:00, xem mục 22/12 ~20:20 (f), mốc D không đổi mã vì câu này;
  câu 3 "hai vùng" ⇒ `moc_D3/cuoi5/hai_goc_lech.diff` (`patch -F3 --binary -p1`), "một vùng" ⇒ bỏ diff. KHÔNG hỏi lại hành lang trái trường học (người dùng đã nói không cần vùng).
  (2) Bản vá viết sẵn cho lỗi ở BẢN VẼ THẬT, ghép bằng `C:\TKPCCC_THU\moc_D3\gop\gop.sh <cây src> <nhãn> <bản vá…>` (thứ tự p n o5 A C t1 t2 g1 g2 g4 g5a g5b; g1 phải ghép tay một đoạn cuối `HanhLang`; cùng chỗ `rv2` sửa). p, o, A, C đã chấm riêng: ĐÚNG; n phải đi kèm t1; t2 có thể khép
  hành lang trái trường học (không cần vùng): xem trước khi nhận; g2 phải đi kèm g4. Mô tả: `moc_D3/sau_D/va.md`, `tuong_ngan.md`, `goc_dac.md`. Mỗi bản: `cham_het.sh <nhãn> <dll>` (≈ 4 phút) + hai điểm trường học ⇒ không ca nào từ đúng thành sai ⇒ vào mã ⇒ 3 bộ thử ⇒ commit.
  (3) Hành lang bẻ góc rồi mở ra sảnh, đoạn cuối dưới 3 lần (`n1_hanh_lang_be_goc.png`): theo lời 10/12 là vùng riêng ⇒ đo theo cả lối đi. Phòng học 5, KHXH chờ khe lún 20 mm. Nợ khác: CÒN NỢ của 9 (g). Rồi mốc B ⇒ E.

## 16/12 tối: SỬA MÃ khối cứng vòng 3 — (5) karaoke L1 14/14 (luật 9 (g)–(h)); trường học đổi 40 ⇒ 37 vùng (đã soát 21/12); VIỆC KẾ (5b), (6) bên dưới
- Nguyên nhân L1 (soát bằng `b4_diag` đủ đỉnh + `diem.py`): HAI cầu giả, không phải luật 4 ở cột như sổ cũ ghi. (1) Tường VIP 14 / 15 là một khối hatch lớn chạy
  xuống y 37371.7 xuyên qua tường hành lang (khối riêng x 153759..157259), nắp nằm đúng trên mặt dưới khối kia ⇒ cầu 1,8 m cắt ngang hành lang trên x 156859..157059,
  vòng hành lang thành chữ C nên `CatVongHanhLang` không cắt. (2) Mẩu tường 100 × 200 x 148059..148159 (giữa cột 147859..148059 và cửa) bị đọc như dải đứng, nắp
  y 27571.7 (mặt tường ngang ở góc trong chữ L) bắn cầu 9,8 m dọc mặt tường trái ⇒ chẻ dải trái (12,18 + nửa vào V1). Cạnh xiên dài trong ảnh cũ = `doc` cắt 12 đỉnh.
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`; luật ghi trước `phong_vung.md` khối cứng 9 (g)–(h); bẫy 69–70 file train): `DauVui` (trong `DungCau`, sau `TuaMat`): góc nắp
  LÕM (sát cạnh bên, ngay ngoài nắp có tường khác chạy tiếp ≥ max(bề ngang nắp, 0,15 m)) hoặc HAI góc PHẲNG (hai cạnh bên ngay sau nắp đều trong tường khác) ⇒ không
  bắc cầu (`xem` ghi `nap_vui`); chỉ khối Loai 1; Hoàng Yến V4 (phẳng + lồi) giữ. `CatVongHanhLang`: bề rộng dải đầu khối đo thêm ở giữa hai làn hành lang, có làn
  < 3 m thì không phải sảnh 8c (L1: tia giữa xuyên khe hai cột vào khoang 2,1 m = 4 m). Ca mới `chay_thu.ps1` karaoke L1 (14 vùng, 44,1 / 34,56 / 23,96 / 17,33).
- Số (`12_KET_QUA/KHOI_CUNG_12_12/buoc16p_8ban.txt` so `g2_16k`; đa giác cũ / mới so HEAD d84d7af: `so_cu_moi.txt` — DLL HEAD `b4_old/` (`build_old.ps1`), chạy
  `sh chay_so.sh`, so `so_cu_moi.py <ten>`, ảnh đỏ cũ / xanh mới `phu_cm.py <ten> <idx tang> <png> x0 y0 x1 y1 <ra>`; `ban1.py <ten> --tang=T1` chạy một tầng):
  karaoke L1 12 ⇒ 14 vùng KHỚP mẫu 14/14 (366,87), T1 14/14; Hoàng Yến y hệt; HA2 chỉ log T1 `bo_cum` 2 ⇒ 3 phòng. Hưng Hoá 8 phòng nở 30–100 mm về mặt tường
  (VIP 4 22,8 ⇒ 23,4 = nhãn S=23,4, ĐÃ soát ảnh: ĐÚNG). CHƯA soát ảnh: karaoke SV T1 phòng 19,7 ⇒ 20,19 (= phòng cùng mẫu, nghi đúng); nhà phố P.giặt 3,26 ⇒ 3,46
  (x tới 14220; đích TRAIN 3,71 gồm hộp gen, câu (n)); Hoàng Gia T3 85,74 ⇒ 86,02 (cùng hộp); trường học 40 ⇒ 37: MẤT 55,4 (x 225960..247740 × y 105720..109940),
  3,05 + 5,41 (x 245960..249760 × y 111980..117090); 66,05 + 32,25 gộp 92,12 (x 254360..264360 × y 41670..51370); 242,47 ⇒ 279,8 (tới x 286560); thêm 15,07
  (x 274160..277460 × y 46570..51170); lớp dãy phải 68,72–69,38 ⇒ 68,93–69,59; 110,01 ⇒ 111,68; 164,23 ⇒ 166,02; 15,22 ⇒ 15,54; 5,41 ⇒ 5,79.
- Bộ thử (`sh b4/thu_wt.sh buoc16p`, một mình; worktree nay ở scratchpad phiên này): `chay_thu.ps1` 322 ĐẠT (gồm ca karaoke L1 mới) / 6 LỖI = 5 lỗi cũ + ca
  "Khoi cung 9 (a)-(c) nha pho T1" (P.giặt nay 3,46, ca ghi 3,26: soát ở (5b), đúng thì sửa số ca); `thu_mcp.ps1` TẤT CẢ ĐẠT.
- DỪNG 16/12 ~15:30 THEO LỜI NGƯỜI DÙNG ("lưu tiến độ và history. tạm dừng tại task gần nhất, khi tôi bảo tiếp tục báo cháy ở phiên mới thì hẳn làm tiếp ...
  Để tôi train tiếp ở phiên tiếp"): KHÔNG tự chạy sau reset; chờ người dùng gõ "tiếp tục báo cháy" ở phiên mới rồi làm (5b). Bài học vòng này đã ghi vào
  file train (bẫy 69–70, mục 2 bước 9, mục 3 "tìm cầu giả"). Mốc CHƯA review.
- VIỆC KẾ (phiên mới khi người dùng gõ "tiếp tục báo cháy", Opus 5.5 max; công cụ như mục 14/12 tối (2) + dòng "Số" trên):
  (5b) soát trường học trước (ảnh `phu_cm.py`, in nền `b4/in_cs.ps1 -Dwg <truonghoc.dwg> -Png .. -x0 ..`; `diem.py truonghoc <khung> <x y>` đọc dòng `nap_vui` trong
       `hatch_bo`): vùng 55,4 mất, gộp 92,12, vùng 242,47 nở. 9 (g) bắt sai chỗ nào thì THU HẸP theo hình (vd hai góc phẳng phải cùng MỘT khối tường xuyên qua;
       góc lõm phải là tường chạy tiếp ≥ 0,5 m) rồi chạy lại: `sh b4/chay_8g2.sh <ten>` + so `g3_16n`, `sh chay_so.sh` (đa giác so HEAD), karaoke L1 phải giữ 14/14.
       Soát nốt nhà phố P.giặt, Hoàng Gia T3, karaoke SV T1 bằng ảnh. Xong (5b): chép md mới vào `b4/g4_16p/`, bộ thử một mình, ghi sổ, commit, push.
  (6) như dưới: `thu_mcp`, review `cad-review` mốc `ee48eb8`..HEAD, DXF train vòng 4, hỏi (k)–(p) KÈM ẢNH KHOANH.

## 16/12 chiều (2): SỬA MÃ khối cứng vòng 3 — XONG (4z) soát ảnh + 3 sửa (khung cửa, gộp dải qua cửa, chữ tên nhiều dòng); VIỆC KẾ (5), (6) bên dưới
- Soát ảnh (4z), kết luận: Hoàng Gia T1 dải 15,39 mất = mảnh SẢNH CAFE 586 m² (phần lớn ngoài khung T1) cắt bằng cầu dài 9,6 m, nay `bo_cum` bỏ: ĐÚNG.
  T2 hành lang 16,7 ⇒ 14,43: dừng ở cửa D2 cuối hành lang (8e) ĐÚNG; kho 1,3 × 1,9 = 2,66 m² sau cửa không vùng do ngưỡng `PhongThat` (< 3 m², 2A/P 0,81):
  câu (p) mới. T3 43,34 ⇒ 26,38 + 17,03 + 8: phòng 26,4 tách khỏi hành lang nhờ đường cửa block động ĐÚNG (đường xiên trong ảnh = `doc` cắt 12 đỉnh,
  bẫy 40; hành lang dưới tách ở vách hộp PCCC 50 mm theo luật 4). T4 vẫn 43,34: `GopMatNho` (b) gộp "hai dải" qua ranh cửa (phòng chữ L 2A/P 2,26 bị coi
  là dải) ⇒ sửa (e). Karaoke SV hành lang +0,26 (ranh cửa 2 cánh qua bản lề) ⇒ theo (d) về 21,18 / 21,48 / 21,48 như trước, sảnh trái T3 12. Nhà phố T2
  3,34 mất = SẢNH THANG MÁY kín trước giếng (luật 16–17/11 "sảnh thang máy thì không") ĐÚNG; 14,46 ⇒ 14,26, 21,93 ⇒ 21,73 = dải ô cửa sổ tường ngoài
  không nhập (9 (a), luật 2 05/12) ĐÚNG. Hoàng Yến V16 +0,17 = hốc lấn ngưỡng cửa WC Dw (cánh mở vào WC, bản lề 264075, ngưỡng 263985..264075; khung Train
  dừng 263982) SAI ⇒ sửa (d). Trường học −1,14 = 2 phòng học −0,56 dải cửa sổ tường trên (9 (a)) ĐÚNG (+ −0,01).
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`, `NhanVung.cs`; luật ghi trước `phong_vung.md` khối cứng 9 (d)–(f); bẫy 66–68 file train): (d) `GomDuongCua` thêm
  đường thứ hai ở mặt khung / ngưỡng phía không mở (phần block lùi sau đường bản lề 20–250 mm trong bề rộng cánh): khung cửa không thuộc vùng nào;
  (e) `GopMatNho` (b) mọi cặp không gộp qua ô cửa có ký hiệu (`cauCua`; trước chỉ xét ô nhỏ không phải dải); (f) `GomChuKhu` chữ dài > 30 ký tự xét dòng đầu
  có chữ (nhãn Hoàng Gia 4 dòng, dòng đầu mã VNI); tâm MText theo `ActualHeight` + điểm bám khi khung cao cố định (khung 15,2 m, tâm hộp lệch 6,5 m).
- Số (`12_KET_QUA/KHOI_CUNG_12_12/buoc16n_8ban.txt` so `b4/g2_16k/`; md mới `b4/g3_16n/`): nhà phố (chỉ 2 dòng log nội bộ), HA2, karaoke, trường học, Hưng Hoá
  Y HỆT; Hoàng Yến V16 91,36 (khớp Train); Hoàng Gia T2 14,32, T3 16 ⇒ 21 vùng (+6 phòng ngủ 15,57–17,38; 18,33 ⇒ 15,75, đầu hành lang 3 m² thành sảnh thang
  vụn), T4 16 ⇒ 20 (43,34 ⇒ 26,38 + 17,03, +5 phòng ngủ, P.KỸ THUẬT 3,06 = nhãn 3, bỏ dải sai 7,21), T5 thêm sảnh + hành lang phải 49,1 (trước mất) và
  hành lang trái 18,2 ⇒ 19,02; karaoke SV hành lang −0,26 ×3. Train: nhà phố 7/9 + (j), HA2 13/14 (g), Hoàng Yến 23/26, karaoke T1 14/14, L1 10/14 = như cũ.
- Bộ thử (`sh b4/thu_wt.sh buoc16n`, một mình, 4,6 phút; worktree nay ở scratchpad phiên này): `chay_thu.ps1` 322 ĐẠT / 5 LỖI = đúng 5 lỗi cũ (ca 9 (a)–(c)
  nhà phố ĐẠT); `thu_mcp.ps1` TẤT CẢ ĐẠT. Công cụ mới: `b4/chay_8g2.sh <ten>` (8 bản so `g2_16k`, không bộ thử), `b4/phu_mau.py` (máy đỏ + mẫu tay
  karaoke xanh), `b4_diag/` (DLL `doc` trả ĐỦ đỉnh: `powershell -File build_diag.ps1` rồi `python ban.py <ten> --khong_anh` trong thư mục đó).
- Còn mất phòng ở bản không train (CHƯA soát, việc sau, không thuộc (4z)): Hoàng Gia T1 SẢNH KHÁCH SẠN 56,85 (bấm điểm ra, `rai_phong` không), T3/T4 phòng ngủ
  S=22,6 / 17,45 / 28,58 / 27 / 28,4 (hai dải sai 10,29 / 11,03), S=16,5 có dải sai 7,95; karaoke SV PHÒNG ĐỂ ĐỒ 4 20,18 chỉ 11,46 (cầu từ má cửa chẻ phòng).
- VIỆC KẾ (cùng phiên nếu ngữ cảnh còn, không thì phiên nhánh mới Opus 5.5 max; công cụ như mục 14/12 tối (2); 8 bản `sh b4/chay_8g2.sh <ten>` rồi so
  thêm `b4/g3_16n/`): (5) karaoke L1 V1 106,45 = vòng hành lang trên + dải phải 17,33 + hành lang dưới + nửa dải trái (đường xiên dải phải, bẫy 25: nắp
  nằm đúng trên cạnh khối khác dựng cầu giả, vòng thành chữ C nên 8c không cắt); dải trái 12,18 tách ở cột x 147559 (luật 4) còn mẫu gộp 23,96 (8c).
  (6) như mục dưới + hỏi (k)–(p) KÈM ẢNH KHOANH.

## 16/12 chiều: SỬA MÃ khối cứng vòng 3 — XONG (4) nhà phố T1 (trừ hộp gen P.giặt, V6: thành câu (n), (o)); VIỆC KẾ (4z), (5), (6) bên dưới (phiên nhánh mới)
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`; luật ghi trước ở `phong_vung.md` khối cứng 9 (a)–(c); bẫy 61–65 file train): (a) `LaCuaSo` trong `CoCuaO`: ô nối
  2 đầu tường thẳng hàng (CauMo) có ≥ 3 vị trí nét liền song song trong bề dày ô, mỗi vị trí phủ ≥ 30 % ⇒ như ô có cửa (cửa sổ `*U69`, `*U73`);
  (b) `Bac3Net` (gọi trong `ThemTuong2Net`): đúng 3 nét bậc cách đều 0,2–0,35 m, hai đầu chạm khối ⇒ không ghép tường, ranh `n.RanhBac` ở nét ngoài thẳng
  hàng mặt tường (đúng một nét như vậy mới áp); (c) `DocKhoi`: block layer nội thất (`LopNoiThat`) vẫn đọc hatch + nét layer tường (`LopTuong`) bên trong
  (thang máy), `QuetCua` bỏ entity ẩn (block động), `GomDuongCua` ranh qua bản lề, `DoanCua` nối đường cửa 2 cánh; `xem` thêm `ds_duong_cua`.
- Số (`12_KET_QUA/KHOI_CUNG_12_12/buoc16k_8ban.txt`, bản md ở `b4/g2_16k/`; so `b4/g1_15ea9ab/`): nhà phố T1 9 vùng [3,26 5,3 8,3 8,96 9,85 15,5
  19,18 20,42 21,11] = 7/9 khớp + bếp + P.102 20,42 (đích (j) 20,43; `dich.py` còn đọc 2 vùng cũ nên báo LECH); P.giặt 3,26 / 3,71 (thiếu dải 0,45 x 13966..14216:
  hộp gen không in, câu (n)); V6 5,30 thừa (câu (o)). HA2 T2 13/14, Hoàng Yến 23/26, karaoke T1 14/14, L1 10/14 = như cũ; Hưng Hoá, HA2, karaoke y hệt.
  CHƯA SOÁT ẢNH (đổi do đường cửa block động nay nhận được; tắt sửa bẫy 61 thì Hoàng Gia về y hệt): Hoàng Gia T1 mất dải 15,39 (x -131390..-129794 ×
  y 193225..202865), T2 16,7 ⇒ 14,43 (mất 1,9 m đầu dưới, x -46075..-44675), T3 43,34 ⇒ 26,38 + 17,03 (x 17166..30867 × y 191711..203611) + vùng mới 8
  (x 10766..17166 × y 196911..198211), T4 thêm 8 (x 90360..96760 × y 196520..197820); karaoke SV hành lang +0,26, sảnh trái T3 12,29 ⇒ 12 (ranh cửa 2 cánh
  về bản lề, bẫy 64: đúng theo `*U49`); nhà phố T2 8 ⇒ 7 vùng (mất 3,34; 14,46 ⇒ 14,26; 21,93 ⇒ 21,73: nghi cửa sổ); Hoàng Yến V16 91,36 ⇒ 91,53
  (không do cửa sổ / bậc / block động: còn bản lề hoặc block thiết bị); trường học 2210,63 ⇒ 2209,49 (vài lớp −0,01…−0,56).
- Bộ thử (`sh b4/thu_wt.sh buoc16k`, một mình; `buoc16k_chay_thu.txt`, `buoc16k_thu_mcp.txt`): `chay_thu.ps1` 321 ĐẠT / 5 LỖI = đúng 5 lỗi cũ (như `buoc16i`); `thu_mcp.ps1` TẤT CẢ ĐẠT (chạy lúc 11:22–11:30, TRƯỚC khi thêm ca mới dưới).
  Ca mới chưa chạy: `chay_thu.ps1` trong ca 8(i) nhà phố thêm kiểm 9 (a)–(c) (P.103 21,11 / bếp + P.102 20,42 / P.giặt 3,26 / hành lang phải 8,96 / trái 15,5).
  Dọn worktree báo "failed to delete .git/worktrees/wt_kc9: Permission denied" ⇒ chạy `git worktree prune`. DỪNG 16/12 ~11:35 theo lời người dùng (5 giờ
  96 %, reset 14:00); phiên nhánh mới hẹn tự chạy sau reset. Mốc CHƯA review `cad-review`.
- VIỆC KẾ (phiên nhánh mới, Opus 5.5 max; công cụ như mục 14/12 tối (2); `ban.py` / `diem.py` gọi từ `b4/`; `diem.py` nay in được `ds_duong_cua` qua kq):
  (4z) soát ẢNH mọi thay đổi ở dòng "CHƯA SOÁT ẢNH" trên (in `b4/in_cs.ps1 -Dwg b4/<ten>.dwg` sau `python ban.py <ten>`, phủ `phu.py`), sửa nếu sai;
       Hoàng Gia trước (đổi lớn nhất). Cửa nay ra ranh ở nhiều chỗ hơn: soát hành lang bị cửa chẻ / sảnh thang bị tách.
  (5) karaoke L1 V1 106,45 méo + hành lang dưới 34,56 mất (bẫy 25). (6) như mục 16/12 sáng (8 bản không lùi số so `b4/g2_16k/` sau khi soát (4z),
  bộ thử một mình, `thu_mcp`, review `cad-review` mốc `ee48eb8`..HEAD, DXF train vòng 4) + hỏi (k), (l), (m), (n), (o) KÈM ẢNH KHOANH (`hoi_vong3/khoanh.py`).

## 16/12 trưa: SỬA MÃ khối cứng vòng 3 — XONG (3) luật 8(i) nhà phố P.101 8,30; VIỆC KẾ (4)–(6) bên dưới (phiên nhánh mới)
- Nguyên nhân P.101 mất: đường đi thang (y 12692) + mép vế (12342 / 13042) cách 350 mm thành 2 tường 2 nét giả, cầu từ đầu "tường" x 23722 cắt ngang
  P.101; mặt P.101 + khoang thang tới x 27441 vượt khung đo (`ban.py` khung tới x 25222) nên `doc` không trả dù log "Đã vẽ 8 vùng" (bẫy 60).
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`, `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`; luật `phong_vung.md` khối cứng 8 (i) "Cách máy áp" = ĐỀ XUẤT, chờ câu (m)):
  `VeThang` (vế = dãy bậc dài 0,3–3 m) + `NetDocVe` (nét dọc vế cách đầu bậc ≥ 0,15 m, không quá đầu vế 1 m: không ghép tường 2 nét); `KhoangThang`
  (mũi tên một đầu = đầu trên, nét bậc đầu trên kéo tới hai tường ≤ 6 m, phía ngoài sàn trống, MỘT nét đứt mép sàn ≤ 0,5 m phủ ≥ 80 % ranh, khoang
  ba mặt tường không dấu X) ⇒ ranh vào `n.RanhThang`, mặt khoang bỏ ở `MatKhoiCung` (log `bo_khoang_thang=N m2=..@x,y`; bấm điểm vẫn ra khoang);
  `n.NetDut` thu nét đứt; `LopBoKhoi` bỏ `DEFPOINTS` (máy giặt / tủ lạnh 600 × 600 thành cột, khấc P.101 7,58). xem thêm `khoang_thang`, `ds_ve`,
  `ds_doc_ve`, `ds_ranh_thang`. Bẫy 56–60 file train; câu (m) mục 6. Ca thử mới `chay_thu.ps1` (nhà phố khung phủ khoang: P.101 8,3, khoang bỏ).
- Số đo (`12_KET_QUA/KHOI_CUNG_12_12/buoc16i_8ban.txt`, so `b4/g1_15ea9ab/`): nhà phố T1 thêm P.101 8,3 (KHỚP 3/9); 6 bản y hệt; trường học chỉ đổi
  thứ tự m² trong dòng `bo_khu_khong_bao`. Lượt giữa lộ 3 lỗi đã sửa: Hoàng Gia T1 23,09 ⇒ 80,36 (dãy nét hành lang 18,5 m thành "bậc", bẫy 57), HA2
  T1 bỏ khoang 3,91 (bậc vẽ khuất trên kho dưới thang CT3, bẫy 58), karaoke L1 đổi lý do bỏ vùng (tay vịn 50 mm). Bộ thử (`sh b4/chay_8h.sh buoc16i`,
  một mình; `buoc16i_chay_thu.txt`): `chay_thu.ps1` 321 ĐẠT (gồm ca 8(i) mới) / 5 LỖI = đúng 5 lỗi cũ; `thu_mcp.ps1` TẤT CẢ ĐẠT. Mốc CHƯA review.
- VIỆC KẾ (phiên nhánh mới, Opus 5.5 max; công cụ như mục 14/12 tối (2); đo `sh b4/chay4.sh nhapho`, 8 bản `sh b4/chay_8h.sh <ten_ra>` so
  `b4/g1_15ea9ab/` (nhà phố T1 nay có thêm 8,3 là đúng), bộ thử `sh b4/thu_wt.sh <ten>` MỘT MÌNH; `ban.py` / `diem.py` gọi từ `b4/`):
  (4) nhà phố còn lại — ĐÃ SOÁT bằng đa giác (kq `doc` + khung TRAIN qua `train/dich.py` `dich_deep`), chưa sửa:
  (4a) bếp + P.102 20,64 / 20,43: thừa đúng dải ô cửa sổ trượt `*U69` x 23716..23816 × y 6242..8442 (0,22 m²): block có khung 40 mm (nét x 23716,
       23756, 23776, 23816), không cung cánh nên `CoCuaO` không coi là cửa ⇒ `NhapDaiMo` (luật 5) nhập dải vào P.102 (bên kia là mặt khác). Hướng:
       `CoCuaO` thêm "cửa sổ / vách kính" = ≥ 3 vị trí nét song song phương ô nằm trong bề dày cầu, mỗi vị trí phủ ≥ 30 % bề rộng ô (luật 2 05/12: ô
       cửa sổ khép phía phòng); ghi luật vào `phong_vung.md` trước; chạy 8 bản soát cửa sổ nội bộ bản khác.
  (4f) P.103 21,24 / 21,11: thừa dải ô x 4116..4216 × y 6042..7342 (0,13) ở tường trái sang V6 (nét xanh trong ảnh: cửa trượt?) — nghi cùng (4a).
  (4b) P.giặt 2,73 / 3,71: thiếu dải bậc x 12936..13966 × y 10442..10962 (0,54: 3 nét bậc thành tường 2 nét ⇒ dải hở, không thuộc vùng nào; L8 (a):
       bậc là ranh, dải bậc thuộc ô nhỏ, ranh ở nét bậc thẳng mặt tường hành lang y 10442) + dải x 13966..14216 × y 11542..13342 (0,45: soát khối).
  (4c) hành lang trái 17,77 / 15,52: gồm khoang vế phải thang 2 vế x 3216..4166 × y 10942..13242; cửa `*U49` (bản lề 3266,10942, cánh mở xuống tới
       y 10142, khung 50 × 100 hai bên x 3216..3266 và 4066..4116 × y 10942..11042, pl 50 × 100 x 4116..4166 không thành khối) chưa thành ranh
       (`DoanCua`) ⇒ soát `xem` `ds_cua` / `ds_hop_cua`; khoang trên ranh có bậc ⇒ `bo_buong_thang_bac` sẽ bỏ. Đích có đường xiên tay (9167 ⇒ 9117).
  (4d) hành lang phải 8,96 mất (đích x 16816..23716 × y 9043..10342): bấm điểm (20266, 9693) xem mặt gộp với gì (`bo_wc_hinh` 5,4?).
  (4e) V6 5,30 thừa (x 2116..4116 × y 5542..8192, người dùng không vùng): soát mép trái x 2016..2116 có tường không (nghi ngoài nhà / lô gia L7 (c));
       không rõ thì thêm câu hỏi ở (6).
  (5) karaoke L1 V1 106,45 méo + hành lang dưới 34,56 mất (bẫy 25). (6) như mục 16/12 sáng; thêm ảnh câu (m) (`hoi_vong3/khoanh.py` mục 'm', cửa sổ
  như 'i': x 19500..28800 × y 7800..15240, vòng quanh ranh x 23722 + khoang).

## 16/12 sáng: SỬA MÃ khối cứng vòng 3 — XONG (2b) thu hẹp luật 8(h); VIỆC KẾ (3)–(6) bên dưới (phiên nhánh mới)
- (2b): 2 thay đổi lạ của 8(h) đều SAI luật: Hoàng Anh 2 T1 vùng 9,85 = buồng thang CT2 (vế phủ trọn bề ngang 1,6 m, cửa D3, nét đứt phía trên đường
  cắt, bên trái mép sàn); nhà phố +0,11 = khu thang 2 vế (máy mở dải tường giữa hai vế trên đường cắt). Sửa `ThangMatCat`: chỉ áp khi phòng ở SƯỜN
  thang (một bên vế ở 1/4, 1/2, 3/4 dãy bậc có ≥ 0,6 m sàn trống, bỏ qua cốn, rồi chạm tường ≤ 15 m); không áp thì đường cắt vẫn vào nét như cũ.
  `Rai.cs`: chỉ bỏ bước khoét L7 cho hộp vế có mặt cắt, luật buồng thang ≥ 50 % vẫn chạy. Bẫy 55 file train.
- Số đo (`b4/chay_8h.sh buoc15h2` ⇒ `12_KET_QUA/KHOI_CUNG_12_12/buoc15h2_8ban.txt`): 8 bản Y HỆT số trước 8(h) (`b4/g1_15ea9ab/`), trừ karaoke T1
  13 ⇒ 14/14 (`ban_karaoke.md` không ghi tầng này: đo bằng `train/dich.py`, `sh b4/chay4.sh karaoke`). Bộ thử (`buoc15h2_thu.txt`): `chay_thu.ps1`
  320 ĐẠT / 5 LỖI = đúng 5 lỗi cũ; `thu_mcp.ps1` TẤT CẢ ĐẠT. Mốc CHƯA review `cad-review` (để cuối mốc, việc (6)).
- VIỆC KẾ (phiên nhánh mới, Opus 5.5 max; công cụ như mục 14/12 tối (2); đo `sh b4/chay4.sh`, 8 bản `sh b4/chay_8h.sh <ten_ra>` (so `b4/g1_15ea9ab/`
  = trước 8(h), nay cũng là số chốt trừ karaoke T1), bộ thử `sh b4/thu_wt.sh <ten>` MỘT MÌNH; gọi `ban.py` LUÔN từ thư mục `b4/`):
  (3) 8(i) nhà phố T1 P.101 8,30 = x 20716..23722 × y 10442..13204; khoang thang + gầm x 23722..27441 = 10,27 không vùng. Thang nhà phố = block
      `A$C45e069d5` layer `NA_02. NET THAY` (xoay 270, x 23722..27416 × y 12163..13042), KHÔNG có đường cắt zigzag, mũi tên "<" ở x 23722..23860,
      nét khuất `NA_04. NET KHUAT` x 23816 (y 10442..13242) = mép sàn lửng. Đề xuất tiêu chí (ghi `phong_vung.md` trước rồi sửa mã): phòng mở thẳng
      ra khoang thang (3 mặt tường) + có nét khuất mép sàn lửng / thông tầng trên khoang ⇒ ranh ở nét bậc gần phòng nhất kéo tới hai tường, khoang bỏ
      (L5 (b)); chưa chắc thì làm theo tiêu chí này và gom câu (m) hỏi người dùng KÈM ẢNH KHOANH ở việc (6).
  (4) nhà phố còn lại: bếp + P.102 20,64 / 20,43 (hốc cửa sổ, luật 2 05/12), P.giặt 2,73 / 3,71, hành lang trái 17,77 (khối cứng gồm cả dải vế phải
      khu thang 2 vế x 3216..4166; người dùng cắt ở y 10942 ⇒ 15,52, khu thang không vùng), hành lang phải 8,96 mất, V6 5,30 thừa, P.103 21,24 / 21,11.
  (5) karaoke L1 V1 106,45 méo + hành lang dưới 34,56 mất (bẫy 25).
  (6) cuối mốc: 8 bản không lùi số, bộ thử một mình, review `cad-review`, xuất DXF train vòng 4, hỏi (k), (l), (m) + câu mới KÈM ẢNH KHOANH gom một lần.

## 15/12 chiều (2): SỬA MÃ khối cứng vòng 3 — XONG (2) luật 8(h) thang có mặt cắt (karaoke T1 14/14); VIỆC KẾ (2b) soát 2 thay đổi lạ, rồi (3)–(6)
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`, `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`): `DuongCatThang` (ở `GomPlKhoi`: polyline hở ≥ 5 đỉnh, đoạn đầu / cuối
  ≥ 0,2 m nằm trên dây cung 0,6–6 m, đỉnh giữa lệch 30–400 mm) ⇒ `n.CatThang`, không vào nét. `ThangMatCat` (`DungNenKhoi`, trước `ThemTuong2Net`):
  vế = dãy `BacThang` (nét rời ≥ 0,3 m + cạnh khối pl mỏng 0,2–0,35 m) có bậc cách đường cắt ≤ 0,36 m; hộp vế = bề dài bậc × từ đường cắt tới bậc xa;
  bỏ khối pl mỏng, chấm ≤ 0,3 m, nét rời trong hộp, nét cốn dọc vế chạm đường cắt; cốn là đuôi dải tường (cạnh đầu trên đường cắt) xén bán đảo về đầu
  xa; mép bậc đầu xa (chân thang) thành ranh mặt `n.RanhThang` (bẫy 54: thiếu nó phòng tràn lên dải chân thang 15,5); hộp ⇒ `n.ThangCat`, `Rai.cs` L7
  bỏ qua hộp `ThangBo` chồng ≥ 1/2 với hộp đó (không khoét, KHÔNG bỏ buồng). Tóm tắt khối (`xem`) thêm `thang_cat`. Bẫy 53–54 file train.
- Số đo: karaoke T1 13 ⇒ 14/14 (phòng KT nước 9,52 khớp; bấm điểm trong phòng và trên thang đều ra 9,52 4 đỉnh); L1 10/14 như cũ. 8 bản so số trước
  (`b4/g1_15ea9ab/ban_*.md` = DLL 15ea9ab; kết quả `12_KET_QUA/KHOI_CUNG_12_12/buoc15h_8ban.txt`): Hoàng Yến y hệt; nhà phố một vùng 17,77 ⇒ 17,88
  (hành lang trái, đích 15,52: lùi 0,11, CHƯA rõ vì sao: nhà phố không có đường cắt ở thang; tìm polyline zigzag khác trong khung T1);
  Hoàng Anh 2 T1 thêm vùng 9,85 (x 2060018..2061618 × y -468778..-462528, 1,6 × 6,25 m; nut18 có 9,72): nghi buồng thang 1 vế có mặt cắt nay
  được giữ do L7 bỏ qua; luật 16/11 "buồng thang không đầu báo" ⇒ nếu hộp vế ≥ 1/2 vùng thì phải vẫn bỏ buồng (sửa `Rai.cs`: chỉ `continue` khi
  dtVe(h) < 0,5 dtZ, còn lại để logic buồng thang chạy); Hoàng Gia T? một vùng 14,01 ⇒ 14 (−0,01); karaoke, trường học, karaoke SV, Hưng Hoá y hệt.
  Bộ thử `thu_wt.sh buoc15h` (một mình; `12_KET_QUA/KHOI_CUNG_12_12/buoc15h_thu.txt`): `chay_thu.ps1` 320 ĐẠT / 5 LỖI = đúng 5 lỗi cũ;
  `thu_mcp.ps1` TẤT CẢ ĐẠT. (Dọn worktree báo "failed to delete .git/worktrees/wt_kc6: Permission denied": thư mục meta cũ, chạy `git worktree prune`.)
  Mốc CHƯA review `cad-review` (cuối mốc, việc (6)). Dừng 15/12 ~11:50 vì 5 giờ 100 %; hẹn tự chạy tiếp sau reset 14:30.
- Thang nhà phố (i): block `A$C45e069d5` layer `NA_02. NET THAY` (xoay 270, x 23722..27416 × y 12163..13042), KHÔNG có đường cắt zigzag; mũi tên "<"
  ở x 23722..23860; nét khuất `NA_04. NET KHUAT` x 23816 (y 10442..13242) = mép sàn lửng ⇒ (h) không chạm thang này; (i) cần tiêu chí riêng
  (gợi ý: phòng mở ra khoang thang 3 mặt tường + nét khuất mép sàn lửng / thông tầng ⇒ ranh ở nét bậc gần nhất, khoang bỏ; P.101 8,30 = x 20716..23722
  × y 10442..13204, khoang thang + gầm x 23722..27441 = 10,27 không vùng). Ảnh crop `hoi_vong3/i_nen.png` vùng x 20500..27800.
- VIỆC KẾ (phiên mới / sau reset 5 giờ, Opus 5.5 max; công cụ như mục 14/12 tối (2); đo `sh b4/chay4.sh`, 8 bản `sh b4/chay_8h.sh` (ghi
  `buoc15h_*`: đổi tên ra trước khi chạy lại), bộ thử `sh b4/thu_wt.sh <ten>` MỘT MÌNH):
  (2b) soát 2 thay đổi lạ ở trên bằng ảnh (`ban.py <ten>` có ảnh, `diem.py` bấm điểm), sửa nếu sai; (3)–(6) như mục "15/12 chiều" dưới (trừ (2) đã xong).

## 15/12 chiều: SỬA MÃ khối cứng vòng 3 — XONG (1) luật 8(g) làm gọn không lấp tường; VIỆC KẾ (2)–(6) bên dưới (phiên mới)
- Mã: `07_KIEN_TRUC/cad/NhanVung.cs` `LamGon` / `LamGonGoc` / `BoCotLoi` thêm tham số `cam` (điểm cấm; null = cách cũ y nguyên): không gộp hai cạnh
  song song về đường ngoài khi phủ khối dải / cầu (`LapCam`), bậc giữ thì nối vuông góc ở đầu cạnh NGOÀI (cạnh trong kéo thẳng qua khấc cột), góc giao
  rơi vào tường thì giữ chuỗi, khấc là tường thì `BoCotLoi` bỏ qua; `KhoiCung.cs` `LamGonKhoi` (cam = khối Loai 1 + cầu, hợp với mặt gốc) dùng ở
  `vung_tu_dong` khối, `NhapDaiMo` (so diện tích), `Rai.cs` bước làm gọn khi khối cứng. Bẫy 52 file train.
- Số đo (`b4/chay4.sh`, kết quả `12_KET_QUA/KHOI_CUNG_12_12/buoc14_g1_chay4.txt`; trước: `buoc14_goc_chay4.txt`): karaoke T1 12 ⇒ 13/14 (dải phải 17,33
  khớp; còn phòng KT nước 6,12 / 9,52 = (2)); nhà phố T1 1 ⇒ 2/9 (gen 9,85 khớp; P.103 21,48 ⇒ 21,24 / 21,11; bếp + P.102 20,83 ⇒ 20,64 / đích MỚI 20,43);
  karaoke L1 10/14 (V1 106,38 ⇒ 106,45); HA2 T2 13/14 (khu X 73,71 = đích mới, coi như 14/14); Hoàng Yến 23/26 798,13 y hệt. `dich.py` vẫn đọc khung
  Train cũ: so tay HA2 khu X và bếp + P.102.
- 4 bản không train (`b4/ban_<ten>.md`; số trước ở `b4/goc_54ce561/`): Hưng Hoá y hệt; karaoke SV −0,09…−0,11 mỗi phòng (T1 251,38 ⇒ 251,09); Hoàng Gia
  T3 310,85 ⇒ 310,00, T4 383,55 ⇒ 382,68 (đa số giảm 0,04–0,48, một vùng 7,74 ⇒ 8,04), T5 18,27 ⇒ 18,2; trường học 2219,63 ⇒ 2210,63 (các lớp −0,2…−0,4,
  vùng 57,96 ⇒ 55,40 và 94,98 ⇒ 93,23 lớn nhất). Hướng giảm = không lấp dải tường (8g) nhưng CHƯA soát ảnh: việc (6) in ảnh (`ban.py <ten>` có ảnh)
  soát trước hết 2 vùng trường học lệch > 1,5 m² và vùng tăng 7,74 ⇒ 8,04 Hoàng Gia.
- Bộ thử (`b4/thu_wt.sh`, nay chép thêm `NhanVung.cs`, worktree ở scratchpad phiên này): `thu_mcp.ps1` TẤT CẢ ĐẠT; `chay_thu.ps1` 319 ĐẠT / 6 LỖI = 5 cũ
  + ca 8d review 15/12 (`buoc14g_chay_thu.txt`): hành lang lấp dải tường lệch 70 mm, ĐÚNG luật 8g ⇒ đổi số mong đợi 22,41 ⇒ 21,99, 57,47 ⇒ 57,05.
  Chạy lại (`buoc14g2_chay_thu.txt`): ca 8d ĐẠT; 6 LỖI = 5 cũ + ca thời gian "test bao chay dựng phòng 24,8 s > 15 s" (chạy song song 4 bản `ban.py`;
  lần 1 ĐẠT: chập chờn theo tải, cuối mốc chạy bộ thử một mình); `thu_mcp.ps1` TẤT CẢ ĐẠT. Mốc CHƯA review `cad-review` (để cuối mốc, việc (6)).
- VIỆC KẾ (phiên MỚI, Opus 5.5 max, công cụ như mục 14/12 tối (2); đo: `sh b4/chay4.sh`, bộ thử `sh b4/thu_wt.sh <ten>`):
  (2) 8(h) karaoke T1 phòng KT nước 6,12 ⇒ 9,52 (thang CT2, x 82711..83861 × y 29761..30992; chẩn đoán xong, bẫy 53 file train): đường cắt = LWPOLYLINE
      hở 96932 (82711,29761)…(83861,30400): 2 đoạn dài thẳng hàng + zigzag giữa; bậc = pl kín 9692E / 9692F (900 × 250) + pl hở 96930 / 96931 (chỉ 3
      nét rời nên `BacThang` không bắt, thành cặp 2 nét 30242..30492); cốn 100 mm = đuôi của hatch tường trên x 82761..82861 tới y 29788 (đầu cắt chéo
      nằm trên đường cắt), cầu "82761,29789 82861,29844 82861,27593 82761,27593" từ đầu cốn xuống tường dưới; mảnh gầm 82861..83761 × 27592..30242 =
      2,39 bị bỏ. Hướng sửa (KhoiCung.cs `DungNenKhoi`, trước `ThemTuong2Net`): ghi đường cắt ở `GomPlKhoi`; bậc gần / chạm đường cắt (khối pl mỏng
      0,2–0,35 m xếp chồng + nét rời song song) bỏ khỏi khối / nét; khối có cạnh trên đường cắt: cắt dải cốn (bề rộng đầu cắt) tới đầu kia hộp bậc
      (`BoolVung` trừ); nét rời trong hộp bậc + dải cốn bỏ; L7 khoét / `bo_buong_thang_bac` bỏ qua hộp thang có mặt cắt (giữ hộp ở biến như `bacKc`).
  (3) 8(i) nhà phố P.101 8,30 (x 20716..23722): phòng ở ĐẦU thang mở thẳng ra khoang thang (x 23722..27441, 3 mặt tường) ⇒ cắt ở nét bậc gần nhất
      x 23722, khoang thang bỏ. Phân biệt với (h) (phòng ở SƯỜN thang, tường bao kín): xem thang nhà phố có đường cắt zigzag không (ảnh `hoi_vong3/i.png`
      thấy dấu "<" ở x ≈ 23750); chưa chắc thì làm theo tiêu chí đầu / sườn thang và hỏi câu (m) kèm ảnh khoanh (file train mục 6).
  (4) nhà phố còn lại: bếp + P.102 20,64 / 20,43 (hốc cửa sổ, luật 2 05/12), P.giặt 2,73 / 3,71, hành lang trái 17,05 (nay một vùng 17,77 tâm 8666,10768
      ≥ 12 đỉnh: soát bằng ảnh) / 15,52, hành lang phải 8,96 mất, V6 5,30 thừa, P.103 21,24 / 21,11. (5) karaoke L1 V1 106,45 méo + hành lang dưới (bẫy 25).
  (6) Cuối mốc: 8 bản (4 bản không train đo ở `b4/ban_<ten>.md`, số trước 8g lưu `b4/goc_54ce561/`), `thu_wt.sh`, review `cad-review`, DXF train vòng 4,
      hỏi (k), (l), (m) KÈM ẢNH KHOANH gom một lần. Bài học mới ghi file train (người dùng dặn 15/12: ghi vào "bộ skill mới", đóng gói skill thì gộp).

## 15/12 trưa: TRAIN vùng khối cứng vòng 3 — người dùng CHỐT (g)–(j) (hỏi kèm ảnh khoanh); VIỆC KẾ: SỬA MÃ theo luật 8 (f)–(j)
- Người dùng đòi "khoanh vào hình rồi hỏi lại": ảnh `12_KET_QUA/KHOI_CUNG_12_12/hoi_vong3/g.png` … `j.png` (công cụ `hoi_vong3/khoanh.py`, cách làm
  ở file train mục 2 bước 8). Trả lời nguyên văn: file train mục 6; luật: `01_TRI_THUC_VE/nhan_dang/phong_vung.md` khối cứng điểm 8 (f)–(j).
- Đích đổi: HA2 T2 khu X 73,71 (máy đúng ⇒ HA2 T2 14/14); nhà phố bếp 5,43 + P.102 15,00 = MỘT vùng 20,43 (máy 20,83 đúng cách, lệch 0,40 ở hốc
  cửa sổ phải / dưới P.102). `train/dich.py` vẫn đọc khung Train cũ nên báo LỆCH 2 chỗ này: so tay theo đích mới.
- VIỆC KẾ (phiên MỚI, sửa mã Opus 5.5 max theo `PHAN_VAI_MODEL.md` mục 6; công cụ như mục 14/12 tối (2) dưới):
  (1) 8(g) làm gọn không lấp tường có hatch: karaoke T1 dải phải 17,98 ⇒ 17,33; soát hốc cửa sổ P.102 nhà phố 20,83 ⇒ 20,43 (luật 2 05/12).
  (2) 8(h) thang có mặt cắt nằm trong phòng thì không khoét: karaoke T1 phòng KT nước 6,12 ⇒ 9,52 (thang CT2).
  (3) 8(i) phòng mở ra khu thang dưới tầng lửng: ranh = nét gần nhất của mũi tên thang, khu thang tầng 1 bỏ theo L5 (b): nhà phố P.101 8,30.
  (4) (d) nhà phố còn lại (mục 14/12 tối (2)): tường gen, P.giặt, hành lang trái / phải, V6 5,30, P.103. (5) (e') karaoke L1 V1 méo + hành lang dưới.
  (6) Cuối mốc: 8 bản + bộ thử + review + xuất DXF train vòng 4; hỏi (k), (l) (file train mục 6) và câu mới KÈM ẢNH KHOANH, gom MỘT lần cùng DXF.

## 15/12: khối cứng luật 8 — XONG (0) sửa 3 CHẶN + 4 NÊN SỬA review mốc 9a835a0, MỐC CHỐT (review vòng 2 không CHẶN); VIỆC KẾ bên dưới
- Mã (`KhoiCung.cs`, `Rai.cs`): lan can = cặp 2 nét mỏng ở BIÊN khu ô X (bên kia không tên phòng, không ngăn bằng cửa, kể cả ô X đứng riêng) ⇒
  `n.LanCan`, dải 8a cắt theo đoạn chung (`DoanChung`); vách WC / thạch cao 50–80 mm giữa hai phòng là tường. `GopKhuX8d`: gốc không tên, không
  hành lang, ≥ 1/2 trong hộp ô (phép trừ); không nối qua cầu có cửa, không gom qua cặp mỏng khi hai vùng có ô có cửa giữa nhau; dải nối cắt theo
  đoạn chung; vùng hai bên dải thử 10 / 50 / 90 %; ô X thứ hai trong khu không khoét. `DsCua` dựng lại sau bỏ cầu 8c; `Rai.cs` sảnh thang theo điểm trong.
- Ca: A1 35,28 + 18 (0,24 = dải ô mở sang buồng thang, câu (l)), A2 45,24 + buồng bỏ, B 18,51 + 10,91; 7 ca review 15/12 (`04_KIEM_THU/ca_khoi_cung_8d.json`).
- `chay4.sh`: 4 bản train y hệt từng vùng so DXF 9a835a0 (nhà phố 1/9, HA2 T2 13/14, Hoàng Yến 23/26 798,13, karaoke T1 12/14, L1 10/14).
  Trường học 2220,83 ⇒ 2219,63 (7 lớp hết lấn vách mỏng, về số HEAD 2657b30), Hoàng Gia T3 / T4 / T5 −0,04…−0,30; karaoke SV, Hưng Hoá y hệt.
- Bộ thử (`b4/thu_wt.sh buoc13`, worktree tạm + 4 file): `chay_thu.ps1` 320 ĐẠT / 5 LỖI cũ (thêm `kc8`, `kc9`), `thu_mcp.ps1` TẤT CẢ ĐẠT.
- Review `cad-review` (`12_KET_QUA/KHOI_CUNG_12_12/review_15_12.md`): vòng 1 thêm 1 CHẶN (buồng thang vách mỏng có cửa) + 3 NÊN SỬA, đã sửa;
  vòng 2 không CHẶN, 5 GHI CHÚ đọc mã (quaCua theo thứ tự duyệt; cửa sát góc benDai null; dải noi không nở khi DoanChung null; DoanChung min/max;
  kc9 chưa kiểm hộp chống lấn tường — nên thêm rv4 CA2 `hop[1] = 100`).
- DXF 8 bản xuất lại (`12_KET_QUA/KHOI_CUNG_12_12/dxf/`, ảnh soát `dxf/_tam/*.png` 15/12 09:56; bản 9a835a0 ở `dxf/cu_9a835a0/`, so nhãn: `dxf/so_nhan.py`).
- VIỆC KẾ: (d) nhà phố T1, (e') karaoke L1 như mục dưới; (f) gửi DXF cho người dùng train vòng 3 kèm câu (g)–(l) ở file train mục 6 (mới: (k)
  vách mỏng giữa khu X và phòng có tên = tường?, (l) dải ô mở phòng ↔ buồng thang về phòng?).

## 14/12 tối (2): khối cứng luật 8 — XONG (c) 8d khu ô X + lan can, bậc thang, (e) karaoke T1 dải trái / phải; VIỆC KẾ bên dưới
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`, `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`): (1) `BacThang`: dãy ≥ 4 nét song song cách đều 0,2–0,35 m không
  thành tường 2 nét (bẫy 31), giữ ở `n.Bac`; (2) `GopKhuX8d` (luật 8d, chạy trước nhập dải): vùng chứa tâm ô X vùng riêng + vùng kề qua cầu / vách
  mỏng, ≥ 1/2 trong hộp ô hoặc có nét bậc, không tên phòng, không hành lang, cùng dải nối; vùng đó không khoét thang (L7), `KhoetOX` bỏ ô đã gom;
  (3) `KhoiRan.Mong` (cặp 2 nét < 80 mm) = dải 8a: lan can giữa 2 vùng về vùng nhỏ hơn; (4) khối cứng BC: hộp nét bậc ≥ 1/2 vùng = buồng thang
  bỏ (`bo_buong_thang_bac`); (5) `NhapDaiMo`: khe < 0,25 m lối vào ngắn (2 lớp tường ngoài, khung cửa sổ) không nhập; (6) 8c: cầu bóng chạy
  dọc bề rộng dải đầu khối, nằm trong hộp dải (`Dai8c`) thì bỏ; (7) `TimNap` / `DungCau`: thử ngoài mép XA NHẤT của chuỗi nắp (khấc cong khung
  cửa). Bẫy 39–45 + câu hỏi (g)–(j) ở file train mục 4, 6. `train/dich.py` so bằng `m2` + `hop` (doc trả ≤ 12 đỉnh, bẫy 40).
- Số đo (`b4/chay4.sh`, DLL cuối): HA2 T2 13/14 (hành lang chữ U 59,92 khớp; khu X 73,71 / 74,93 = dải hatch 200 mm y -464528..-464328 người
  dùng ôm, máy dừng ở mặt tường: câu (g)); Hoàng Yến 23/26 798,13 (3 vùng lệch do khung Train chưa có 8c, như cũ); karaoke T1 12/14 (dải trái
  66,88 khớp; dải phải 17,98 / 17,33 + phòng KT 6,12 / 9,52 đã tách, còn lệch do làm gọn 16/11 + L7 khoét thang: câu (h)); karaoke L1 10/14
  (V1 106,38 méo, bẫy 25, chưa sửa); nhà phố T1 1/9 (P.101 nay MẤT: mặt hở sang khu thang, câu (i); các lỗi (d) khác chưa sửa).
- 4 bản không train, so DLL HEAD 2657b30 (`b4_head/`: build 2 file theo HEAD, `ban.py <ten> --khong_anh`): trường học 40 vùng 2036,60 ⇒ 2220,83
  (thêm hành lang dọc sân 165,05 + hành lang phải 119,03 trước mất; vùng 242,47 ôm phòng ngoại ngữ có từ HEAD 252,96; vùng 9,8 ở thang trái trên
  cần soát); Hoàng Gia T2 một vùng 14,64 ⇒ 19,52 (nghi ôm vế thang), T3 / T4 vài vùng −0,04…−1,7, buồng thang 22 m² bỏ; karaoke SV, Hưng Hoá y hệt HEAD.
- Bộ thử (worktree tạm HEAD + 2 file, `b4/thu_wt.sh buoc11`): `chay_thu.ps1` 318 ĐẠT / 5 LỖI = đúng 5 lỗi cũ (dòng LỖI y hệt `buoc9`), ca `kcrv` ĐẠT
  (`12_KET_QUA/KHOI_CUNG_12_12/buoc11_chay_thu.txt`); `thu_mcp.ps1` TẤT CẢ ĐẠT (`buoc11_thu_mcp.txt`).
- VIỆC KẾ (phiên mới, theo thứ tự; công cụ như mục dưới):
  (0) [XONG 15/12, mục trên] MỐC 9a835a0 CHƯA CHỐT — review `cad-review` (Fable high): 3 CHẶN đã chạy thử xác nhận, báo cáo `12_KET_QUA/KHOI_CUNG_12_12/review_14_12_toi2.md`,
      ca thử `b4_review/` (`chay_moi.ps1 <dll> <ten>`, `rv.json` ca A1, `rv_abc.json` ca A2 + B). Sửa trước mọi việc khác:
      CHẶN 1 `Mong` = MỌI cặp 2 nét 50–80 mm (vách WC, vách thạch cao) thành dải 8a, vùng nhỏ lấn vách + tường đầu (ca B 10,91 ⇒ 11,15): chỉ lan can
      giáp khu ô X / thông tầng (vd tập lan can kề khu gom ở `GopKhuX8d`), dải cắt theo đoạn chung; CHẶN 2 `GopKhuX8d` gốc `f0` phải không tên phòng,
      không hành lang, ≥ 1/2 trong hộp ô (ca A1 phòng có ô X nét đơn + buồng thang ⇒ 90,72 một vùng, đúng: 35,04 + 18); CHẶN 3 bỏ cầu có cửa
      (`CoCuaO`) khỏi `dai` của `GopKhuX8d` (ca A2 ô X nhập buồng thang sau cửa ⇒ 90,66). NÊN SỬA: `iSanh` chỉ số lệch sau bước đổi danh sách
      (`Rai.cs` ~2046 / 2111), `n.DsCua = DoanCua(n)` sau khi bỏ cầu 8c, dải 8d xét 10 % / 90 % cạnh như `Dai8a`, thêm ca A1 / A2 / B + 8c + bậc thang
      vào `chay_thu.ps1`. GHI CHÚ 8–12 trong báo cáo (trongKhu dùng trừ thay giao, hai ô X một khu, docstring lệch). Sửa xong: `b4/chay4.sh`
      (không lùi số mục này), `b4/thu_wt.sh <ten>`, review lại, commit, push.
  (d) nhà phố T1 (`train/dich.py nhapho`, ảnh phủ đích: `train/phu_dich.py <ten> <png in tu b4/<ten>.dwg bang b4/in_cs.ps1> x0 y0 x1 y1 <ra.png>`; bộ thử trên worktree tạm: `b4/thu_wt.sh <ten_ra>`): tường gen (10,17 / 9,85: tường bao hộp gen
      100–200 mm không thành khối), P.giặt 2,73 / 3,71, hành lang trái 17,05 / 15,52 (người dùng cắt ở y 10942), hành lang phải 8,96 mất
      (`bo_wc_hinh` 5,4), V6 5,30 thừa, P.103 21,48 / 21,11 (làm gọn lấn khấc); P.101 + cửa *U83 chờ câu (i), (j).
  (e') karaoke L1 V1 106,38 méo + hành lang dưới 34,56 mất (bẫy 25).
  (f) DXF 8 bản ĐÃ xuất 14/12 tối (`12_KET_QUA/KHOI_CUNG_12_12/dxf/<ten>_khoi_cung.dxf`, mã 9a835a0; bản vòng 2 sao ở `dxf/vong2_may/`; DWG
      người dùng sửa vòng 2 không đụng): gửi người dùng train vòng 3 kèm câu (g)–(j) ở file train mục 6. Review vai `cad-review` mốc 9a835a0:
      xong, xem (0).

## 14/12 tối: khối cứng luật 8 — XONG (a) ca `kcrv`, (b) 8b hốc + ranh cửa không má; VIỆC KẾ (c)–(f) bên dưới
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`, `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`): (1) `NhapDaiMo` / `Dai8a` xét dải ô mở theo biên GỐC `d0` (ca `kcrv` 1:
  A nhập tiền phòng rồi lấy luôn dải của B ⇒ hai vùng chồng 0,18 m²; nay lại 18,42 / 20,02); (2) `NgoaiKhoi`: cặp 2 nét chỉ bỏ PHẦN nằm trong khối có
  sẵn (Hoàng Yến vách WC chạy tiếp ra ngoài hatch); (3) ranh cửa không má `GomDuongCua` + `DoanCua` (đường cánh đóng ở mép khung sau bản lề, kéo hai
  đầu tới khối / cầu ≤ 0,45 m, bỏ cửa trong ô đã có cầu; xem: `ranh_cua`, `ds_cua`, `ds_hop_cua`); `CoCuaO` bỏ hộp cửa có đường cửa lệch phương ô
  > 20°; (4) luật 8b `Hoc8b` (miệng không cửa ≤ 3 m, mở trọn một phía, không chữ, chỉ mở ra hành lang đó, ở `rai_phong` không là phần vùng khác lớn
  hơn), luật 5 lấn 1 mm như 8a; (5) `Rai.cs` bỏ vùng bị vùng khác nhập trọn ở bước nhập dải (vùng kia lớn thêm ≥ 90 %). Bẫy 32–38 file train.
- `chay_thu.ps1`: ca `kcrv` 2 đổi số theo 8c (44,85 ×2 / 62,16 ×2 / 62,64 ×2), ca 1 giữ 18,42 / 20,02.
- Số đo (`b4/chay4.sh`, DLL sau sửa): Hoàng Yến 23/26, tổng 798,11 = tổng đích (V16 91,36 = 89,06 theo 8c + hốc 1,27 + 1,03; khung Train chưa có 8c
  nên `dich.py` vẫn báo LECH V3 / V16 / dải phải); HA2 T2 12/14 (472,01); karaoke T1 11/14 (363,27), L1 10/14 (305,27); nhà phố T1 1/9 (99,51;
  P.103 21,48, trước 21,35 — soát ở (d)). Không lùi số vùng khớp so với c9a4b73.
- Bộ thử (worktree tạm HEAD + 3 file, bẫy 30): `chay_thu.ps1` 318 ĐẠT / 5 LỖI = đúng 5 lỗi cũ baseline, ca `kcrv` ĐẠT (`12_KET_QUA/KHOI_CUNG_12_12/buoc9_chay_thu.txt`); `thu_mcp.ps1` TẤT CẢ ĐẠT (`buoc9_thu_mcp.txt`).
- 14/12 ~14:20: phiên (c)–(f) mở, usage 5 giờ 92 % nên dừng trước khi sửa mã; build lại + `chay4.sh hoanganh2` xác nhận baseline HA2 T2 12/14 (59,51 / 59,94; 35,15 + 6,14 / 74,93). Reset 14:50 tự chạy tiếp từ (c).
- VIỆC KẾ (phiên mới, theo thứ tự; công cụ như mục dưới):
  (c) 8d HA2 T2 (tầng trên cùng): máy ra ô X 35,15 [x 2165606..2171906, y -472607..-467028] + 23,08 [y -476468..-472607] + 2 mảnh sảnh thang vụn
      2,2 (`sanh_thang_bo_vun` y -465248), log `thong_tang=1 m2=64.3(6.3x10.2)@2168756,-471128`; đích 74,93 = x 2165606..2171906 × y -476228..-464334
      (X + thang + chiếu nghỉ một vùng). Chạy từng tầng nên chưa biết "tầng trên cùng": luật 7 cũ ở `Rai.cs` `PhanTangX` (~dòng 1729, chỉ khi quét
      nhiều tầng) — chọn cách (cờ spec / quét 2 tầng một khung) rồi gộp mặt ô X + thang kề + mảnh vụn. Sau đó lan can 60 mm x 2165546..2165606 về
      hành lang chữ U (59,51 ⇒ 59,94; luật 8a "Hoàng Anh 2 thì về hành lang").
  (d) nhà phố T1 (`dich.py nhapho`): bậc thang 2 nét (bẫy 31, P.101 5,52 / 8,30), tường gen (10,17 / 9,85), cửa *U83 (ô 5,43 gộp P.102 20,83): *U83 là cửa
      ở TƯỜNG TRÊN (y 8942, bản lề x 19166, đóng về phải tới 19966, hộp 19116..20016 × 8142..9042, đã có cầu nên `DoanCua` bỏ đúng); ranh người dùng là
      đường x 19116 từ góc tường (19116, 7393) lên má trái cửa (19116, 8942) — cần luật "kéo má cửa xuống góc tường đối diện", hỏi người dùng nếu
      không rõ; `diem.py nhapho 12000 4000 26000 14000 17366 8167`), P.giặt 2,73 / 3,71, hành lang trái 14,30 / 15,52, hành lang phải
      mất, V6 5,30 thừa, P.103 21,48 / 21,11.
  (e) karaoke T1 dải trái 47,52 + 19,28 chưa thành 66,88 (8c), phải 17,33 + 9,52 gộp 24,10; L1 V1 méo 46,17, hành lang dưới 34,56 mất.
  (f) chạy 8 bản `b4/ban.py`, `chay_thu.ps1` + `thu_mcp.ps1` (worktree tạm), review vai `cad-review`, xuất DXF `dxf/ra_dxf.py` cho người dùng train vòng 3.

## 14/12 chiều: SỬA MÃ khối cứng theo luật 8 — XONG một phần (8a bóng đầu tường, 8c, 8e nội thất / khấc / ngoài trục); việc kế: mục 14/12 tối ở trên
- Mã (`07_KIEN_TRUC/cad/KhoiCung.cs`, `NhanVung.cs`, `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`): (1) layer chứa THIET BI / NOI THAT / FURN không đọc khối;
  (2) `TuaMat`: nắp LÒI 0,5–10 mm khỏi cạnh dài hơn của khối hatch / pl khác không phải đầu tường; (3) khối cứng không áp `bo_ngoai_truc`;
  (4) `CatVongHanhLang` 8c: dải đầu khối ≥ 3 m thì cắt theo đường đầu cụm (lối nối < 3 m cắt như cũ); (5) `Dai8a` + `CauMo`: bóng đầu tường (cầu
  không nối 2 đầu tường thẳng hàng, hoặc ô > 3 m) giữa 2 vùng về vùng NHỎ hơn (chỉ ở `rai_phong` / PCCC_RAI); (6) `vung_tu_dong` nhận `"hop"` (đọc khối
  trong hộp), `ds_khoi` khi xem lọc theo hộp.
- Đo bằng `12_KET_QUA/KHOI_CUNG_12_12/train/dich.py <ten>` (so vùng máy với khung Train / mẫu tay), chạy nhanh 4 bản `b4/chay4.sh` (≈ 1 phút, không ảnh):
  Hoàng Yến 23/26 (V4 31,45 khớp; V3 106,87, V16 89,06, dải phải 95,46 theo 8c — khung Train chưa có 8c; còn hốc 8b); HA2 T2 12/14 (8d, lan can chưa);
  karaoke T1 11/14 (hành lang trên 36,18 + dưới 26,61 khớp; dải trái ra 47,88 + 18,92 chưa thành 66,88; 17,33 + 9,52 gộp 24,10; thừa 4,60 ở 84640,43055);
  karaoke L1 10/14 (V1 107,36 méo còn — bẫy 25); nhà phố T1 1/9 (P.104 khớp; P.103 21,35 / 21,11 do LamGon kéo ra mặt khấc; còn bậc thang, gen, cửa không má…).
- Bộ thử (worktree tạm HEAD + 3 file, bẫy 30): `chay_thu.ps1` 317 ĐẠT / 6 LỖI = 5 cũ + ca `kcrv` (`12_KET_QUA/KHOI_CUNG_12_12/buoc8_chay_thu.txt`):
  ca 2 (hành lang vòng 3,8 m) ra `44.85,44.85,62.16,62.16,62.64,62.64` đúng luật 8c (cũ 23,55 ×2 + 83,47 ×2) ⇒ sửa số mong đợi; ca 1 ra `18.42,20.2`
  (cũ 20,02: +0,18 = một dải 0,1 × 1,8 m vào vùng 20,02) ⇒ soát: 8a đúng hay đụng luật 6 mảnh nhỏ. `thu_mcp.ps1` TẤT CẢ ĐẠT (`buoc8_thu_mcp.txt`).
- TIẾP (phiên mới, theo thứ tự): (a) soát ca `kcrv` 1 rồi sửa số mong đợi 2 ca trong `chay_thu.ps1`; (b) 8b hốc Hoàng Yến V16 (2 hốc 1,27 + 1,03,
  x 1533033..1534031): cần ranh theo cửa không má (cửa WC ở y 263982 và 261339, bản lề ở x 1534031) rồi mặt không tên chỉ có một miệng không cửa
  ra hành lang thì nhập hành lang; (c) 8d HA2 T2 khu thang + X 74,93, rồi lan can 60 mm (vách 2 nét mỏng) về hành lang; (d) nhà phố: bậc thang 2 nét
  (bẫy 31, P.101 5,52 / 8,30), tường gen (10,17 / 9,85), cửa *U83 không má (5,43 gộp P.102), P.giặt 2,73 / 3,71, hành lang trái 14,30 / 15,52, hành lang
  phải mất (`bo_wc_hinh` 5,4), V6 5,30 thừa, P.103 LamGon lấn khấc 0,24; (e) karaoke T1 dải trái + phải, L1 V1 méo; (f) chạy 8 bản `b4/ban.py`,
  `chay_thu.ps1` + `thu_mcp.ps1`, review `cad-review`, xuất DXF `dxf/ra_dxf.py` cho người dùng train vòng 3. Không đổi mặc định PCCC_RAI.

## 14/12: TRAIN vùng khối cứng vòng 2 — ĐỌC XONG 4 bản + người dùng CHỐT luật; việc kế: SỬA MÃ
- Người dùng sửa `12_KET_QUA/KHOI_CUNG_12_12/dxf/{hoangyen,nhapho,hoanganh2}_khoi_cung.dwg` (khung "Train"/"TRAIN"; trường học có khung nhưng chưa sửa).
  Kết quả đọc từng bản + số đích: `01_TRI_THUC_VE/nhan_dang/train_vung_khoi_cung.md` mục 6. Luật mới: `phong_vung.md` khối cứng điểm 8 (a)–(e).
  Bộ đọc / so: `12_KET_QUA/KHOI_CUNG_12_12/train/` (`doc.ps1` đọc DWG lỗi ErrorStatus=53, `so.py` / `pt.py` so khung Train, `hop.py` liệt kê nét trong hộp,
  `ve.py` ảnh phủ đỏ máy / xanh người dùng; dump `*.deep.txt`; ảnh `hy_*_ss.png`, `np_t1_ss.png`, `ha2_t2_ss.png`). Chưa sửa mã.
- TIẾP: sửa `07_KIEN_TRUC/cad/KhoiCung.cs` + `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs` theo `phong_vung.md` khối cứng 8, mỗi lỗi tìm nguyên nhân bằng
  `vung_tu_dong` `"cach":"khoi"` `"xem":true` trên bản sao (quy trình + bẫy: file train mục 2, 4):
  (1) 8a cắt hành lang một đường, dải hẹp về hành lang / vùng nhỏ hơn (Hoàng Yến V4 31,45; HA2 hành lang chữ U 59,94 lấy bề dày lan can 60 mm);
  (2) 8b hốc không cửa ở miệng thuộc hành lang (Hoàng Yến V16 + 2 hốc trước WC, x 1533033..1534031);
  (3) 8c dải đầu khối phòng 1 vùng, hành lang dừng ở mép khối (karaoke T1 dải trái 66,88; Hoàng Yến V3 / V16 dừng ở x 1552981, dải phải = V20 + 2 đầu);
  (4) 8d tầng trên cùng ô X + thang 1 vùng (HA2 T2 74,93; hiện chạy từng tầng nên luật 7 chưa áp);
  (5) 8e lỗi: nội thất `THIET BI` thành tường (nhà phố P.104 / P.101 / P.giặt), khấc tường P.103 bị khép, tường gen 100–200 mm (ô 9,85), cửa không má
      (ô 5,43 gộp P.102), `bo_ngoai_truc` khung trục sai (karaoke T1), karaoke L1 V1 107,36 méo + hành lang dưới mất; nhà phố V6 5,30 không tên bên
      trái P.103 người dùng không vùng (chưa rõ lý do: tìm trước, không rõ thì hỏi).
  Đích: nhà phố T1 = 9 NUT18_VUNG khung TRAIN (107,05); HA2 T2 = 14 KC_VUNG khung TRAIN (506,09); karaoke = mẫu tay; Hoàng Yến theo 8a–8c.
  Rồi chạy lại 8 bản (`b4/ban.py`), `chay_thu.ps1` (baseline 5 lỗi cũ) + `thu_mcp.ps1`, review `cad-review`, xuất DXF mới cho người dùng train vòng 3.
  Việc sau (người dùng hỏi 14/12): `rai` hành lang nối tiếp qua ô giao (đầu ở ô giao dùng chung, chia đều dọc tim) cho báo cháy + sprinkler.

## 12/12 (MÁY HP): GIAN PHÒNG = KHỐI CỨNG — kế hoạch DUYỆT, bước 0–3 XONG, bước 4 (bản thật) đang làm
- Người dùng gửi `04_KIEM_THU/file_cad_test/TESTVUNGGIANPHONG.dwg` (KARAOKE V18 + WC chép từ Hoàng Yến, 2 bản cửa D1 / ô trống; vùng đúng
  20,66 m² mỗi bản) và giải thích gian phòng (tường dải 100–200 hatch ANSI, cột SOLID có khi lồi, lối vào là cửa / ô trống / cửa cuốn). Máy cũ
  (nut18) ra V18 = 21,58 vì dựng từ nét: nét mặt trong hở đầu ở má D1, cầu dựng theo mặt ngoài, dải tường trên + phải vào vùng.
- Người dùng chọn "nhận khối cứng trước" và chốt khép: khép hết đầu tường thẳng hàng (mọi độ rộng); đầu tường nhìn sang mặt tường vuông góc luôn
  khép; dải ô mở cùng gian nhập 1 vùng, phòng – hành lang chia như hình C. Luật: `01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục GIAN PHÒNG = KHỐI CỨNG.
  Kế hoạch + dữ liệu file mẫu (handle, toạ độ má cửa, vùng đúng, điểm thử): `00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md`.
- Bước 1: baseline `chay_thu.ps1` trên cây hiện tại (có S1 dở + diff phiên Tính PCCC) ghi `12_KET_QUA/KHOI_CUNG_12_12/baseline_chay_thu.txt`
  (HEAD ở `baseline_head.txt`; file có dòng `EXIT` cuối là chạy xong).
- Bước 1 XONG: baseline 313 ĐẠT / 6 LỖI có sẵn (test báo cháy dựng phòng 19 s > 15 s; hoc_bao_chay khung 7 + khung 6; TESTVUNGBCHAY tầng 1 + lửng;
  nhà phố gốc × 2) — `12_KET_QUA/KHOI_CUNG_12_12/baseline_chay_thu.txt`.
- Bước 2 XONG (12/12 ~11:50): `07_KIEN_TRUC/cad/KhoiCung.cs` + `vung_tu_dong` `"cach":"khoi"` (`OpVungTuDong`; `CacMat` thêm cờ `chiDung`
  bỏ khép khe cũ). Nhận theo HÌNH: dải hatch (bề dày từ A, P coi như chữ nhật, gộp vòng hatch ghép sát bằng `HopVongCham`), polyline kín dải,
  tường 2 nét nối mạng (`ThemTuong2Net`), cột SOLID / polyline kín 120–1200 mm; bỏ block cửa (cung ARC / ELLIPSE / cung polyline 60–120°,
  0,4–1,6 m), block chú thích (chữ, ≤ 2 m), layer tắt / PCCC_*. Má cửa = chuỗi nắp 1–4 cạnh (gồm khấc khung cửa, nắp xiên); cầu ngắn xét trước,
  cầu đã có chặn cầu sau; tia xuất phát từ mép ngoài cùng của nắp. Ca file mẫu `chay_thu.ps1` ĐẠT: 2 × 20,65 (20,655) m², 4 đỉnh, trùng
  PCCC_VUNG 3D6 / 466 ≤ 1 mm. Bộ chạy lại: 315 ĐẠT / 5 LỖI (cùng 5 lỗi baseline, ca 19 s lần này qua) — `buoc2_chay_thu.txt`. Ảnh
  `12_KET_QUA/KHOI_CUNG_12_12/file_mau_khoi_cung.png`.
- Bước 3 phần 1 XONG (12/12 ~12:10): `NhapDaiMo` (cầu không ký hiệu cửa, hai bên cùng gian ⇒ nhập dải vào vùng lớn; hành lang theo chữ HÀNH LANG /
  SẢNH / CORRIDOR hoặc dải hẹp ≤ 3 m, dài ≥ 3 lần; khác tên phòng ⇒ khác gian), `HopCua` (block cửa + cung rời), chữ phòng `Chu`; làm gọn
  (`LamGon`) TRƯỚC rồi mới nhập dải (không thì khấc 200 mm bị kéo ra mặt ngoài tường); tường 2 nét: nhóm cặp chạm nhau nhận khi chạm khối có sẵn
  HOẶC tổng dài ≥ 4 m (nhà vẽ toàn 2 nét). Ca A–D tổng hợp trong `chay_thu.ps1` ĐẠT: A 47,04 / 47,04 · B 21,24 / 68,44 · C 116,44 (nhập dải) / 75,24 ·
  C' 114,84 / 35,64 · D 48,46 (nhập dải) / 37,24, có `khep_dai`. Ảnh `12_KET_QUA/KHOI_CUNG_12_12/ca_A_D.png`. Bộ thử rút gọn 2 ca khối cứng ĐẠT;
  chưa chạy lại cả `chay_thu.ps1` sau phần này.
- Bước 3 XONG (12/12 ~12:15): `rai_phong` `"cach":"khoi"`, lệnh gõ tay `PCCC_RAI` theo khoá cài đặt `cach_vung` = `khoi` (không thêm dấu nhắc, kịch bản
  test cũ không lệch): `TuyChonRai.KhoiCung` → cờ `matKhoiCung` quanh `MatChon` → `MatKhoiCung` (KhoiCung.cs) thay `CacMat` của nét; mặt trong khối /
  cầu bỏ, chỉ giữ mặt trong khung chọn; các bước gộp / phân loại WC, thang, ô X của PCCC_RAI chạy tiếp như cũ. Dải ô mở cùng gian CHƯA nhập ở
  đường này. Ca file mẫu thêm kiểm `rai_phong` khối cứng: 2 × 20,655, WC không vùng. Bộ chạy: `chay_thu.ps1` 317 ĐẠT / 5 LỖI (đúng 5 lỗi baseline,
  `buoc3_chay_thu.txt`); `thu_mcp.ps1` TẤT CẢ ĐẠT (`thu_mcp.txt`).
- Bước 4 BẮT ĐẦU (ghi chú đủ ở `12_KET_QUA/KHOI_CUNG_12_12/buoc4_ghi_chu.md`): Hoàng Yến V18 `vung_tu_dong` khối cứng = **20,66 m², 4 đỉnh**
  (cách cũ 13,39). `rai_phong` cả mặt bằng: khối cứng 22 vùng 487,99 (cũ 28 vùng 775,54); phần lớn phòng khớp nhãn S= (VIP 15 26,27, cũ 24,46) nhưng
  THIẾU hành lang + sảnh (một mặt thông nhau 462,69 m² khi bấm điểm, mất ở `rai_phong`), quầy lên món, VIP 08 (nhãn 33,25), bếp ?.
  Còn: tìm bước bỏ mặt lớn; chia hành lang theo luật đã train; nhập dải ô mở ở đường `rai_phong`; các bản thật khác (Hoàng Anh 1 vùng tay
  `sửa vùng karaoke.dwg`, nhà phố, truonghoc, Hưng Hòa, Hoàng Anh 2, Karaoke SV, KS Hoàng Gia) — số vùng, diện tích, ảnh gửi người dùng;
  người dùng OK mới đổi mặc định. Bước 5: review `cad-review`.
- Bước 4 Hoàng Yến XONG (12/12 chiều, phiên nhánh `khoi-cung` tiếp): 26 vùng 794,95 m² — hành lang trên 129,61, dưới 112,81, sảnh 48,98, lối nối 13,09,
  VIP 08 33,25 (= nhãn), quầy 6,94, WC không vùng. Mã: `CatVongHanhLang` (hành lang vòng quanh khối phòng, luật VONG), vách 50 mm, `CoCuaO`, luật 6 trong
  `NhapDaiMo`, `rai_phong` nhập dải / mảnh sau làm gọn (Rai.cs), MiengPhong không gộp qua đường cắt; luật ghi `phong_vung.md` mục khối cứng số 7.
  Ảnh `12_KET_QUA/KHOI_CUNG_12_12/b4/hoangyen_khoi_cung_v2_vung.png`. `chay_thu.ps1` 316 ĐẠT / 6 LỖI = bộ lỗi baseline (`buoc4_chay_thu.txt`).
- Bản thật: bộ chạy `12_KET_QUA/KHOI_CUNG_12_12/b4/` (`build.ps1` build DLL vào đó; `python ban.py <ten>` chạy rai_phong khối cứng mọi tầng + ảnh phủ
  vùng + so nut18 / mẫu ⇒ `ban_<ten>.md`, `<ten>_<tầng>_vung.png`; tên: karaoke nhapho truonghoc hunghoa hoanganh2 karaokesv hoanggia hoangyen;
  khung = hộp vùng nut18 ± 1,5 m). Đã chạy karaoke Hoàng Anh 1 (đa số phòng khớp mẫu 0,01 m²; T1 mất hành lang trên + phòng góc vì `bo_ngoai_truc`
  (khung trục sai y 26951..35796, luật cũ 17/11), L1 hành lang trên + dải 6 gộp 107,36 có cạnh xiên, hành lang dưới mất) và nhà phố (T1 8 vùng 80,91 /
  nut18 9 vùng 107,30; T2 7 vùng 94,86 / nut18 103,24) — CHƯA soát nguyên nhân.
- Bản thật XONG lượt chạy (12/12 chiều): cả 8 bản có ảnh + bảng `12_KET_QUA/KHOI_CUNG_12_12/b4/TONG_HOP.md` (đã gửi người dùng). Sửa thêm: vách 2 nét
  mỏng 50–80 mm chỉ nhận khi cùng phương tường dày (ngưỡng chung 50 mm làm nhà phố P.104 ra cạnh xiên), `rai_phong` khối cứng chỉ đọc khối trong khung
  chọn ± 15 m (Hoàng Anh 2 / Hoàng Gia quá 75 s). Kết quả: Hưng Hòa 26 / 705,60 (nut18 706,07); karaoke HA1 phòng khớp mẫu 0,01 m² nhưng T1 mất hành
  lang trên do luật cũ "ngoài trục" (khung trục sai), L1 hành lang lệch; nhà phố hành lang chính T1 mất; trường học −620 m²; Hoàng Gia / SV / HA2 T1 lệch
  số vùng, CHƯA soát từng chỗ (danh sách trong TONG_HOP.md).
- Bộ thử sau các sửa: `chay_thu.ps1` 317 ĐẠT / 5 LỖI cũ (`buoc5_chay_thu.txt`), `thu_mcp.ps1` TẤT CẢ ĐẠT.
- Bước 5 XONG (12/12 ~15:10): review mốc (vai `cad-review`, Fable high; báo cáo `12_KET_QUA/KHOI_CUNG_12_12/review_buoc4.md`): 1 CHẶN (mảnh < 2,5 m²
  nhập vào MỌI phòng kề ⇒ vùng chồng) + 5 NÊN SỬA. Đã sửa: mảnh chỉ nhập phòng kề lớn nhất (`ChuManh`), hợp mảnh gốc; chỉ chữ SẢNH không đủ để cắt vòng
  (phải dải ≤ 3 m); tia cắt bỏ qua cột; `CoCuaO` hợp đoạn chiếu (cửa 2 cánh); ca hồi quy `kcrv` trong `chay_thu.ps1`. Hoàng Yến giữ 26 / 794,95.
  Bộ thử: `chay_thu.ps1` 317 ĐẠT / 6 LỖI = 5 cũ + ca đo 15,97 s > 15 s chập chờn (`buoc5b_chay_thu.txt`), `thu_mcp.ps1` TẤT CẢ ĐẠT.
  Để lại (GHI CHÚ review): sảnh lớn có kho giữa (không phải hành lang) chưa ra vùng (mặt chứa phòng bị PhongThat bỏ, cần luật vùng có lỗ); `nenKhoiRai`
  chưa bọc try/finally (lượt PCCC_RAI sau tự xoá); khung ± 15 m có thể cắt phòng dài; luật 6 có thể nuốt kho nhỏ cửa trượt không ký hiệu.
- 12/12 tối: DXF cho người dùng train: `12_KET_QUA/KHOI_CUNG_12_12/dxf/<bản>_khoi_cung.dxf` (8 bản / 17 tầng, layer `KC_VUNG` đỏ + `KC_CHU` m²,
  `NUT18_*` tím, `MAU_*` xanh dương, nền chỉ trong khung tầng), `README.md` bảng số. 8 bản chạy lại bằng DLL sau bước 5 (Trường học 1448,36; HA2 T2 15 vùng).
  Tạo lại: `python ra_dxf.py <bản> ...` rồi `--readme` (accoreconsole sập khi mở DXF ⇒ ảnh soát in từ bản DWG giống DXF, `dxf/_tam/`).
- TIẾP: chờ người dùng mở DXF (`dxf/README.md`) chỉ chỗ sai để train (đã thấy: trường học vùng cạnh xiên / tam giác, Hoàng Gia T3 V3 xiên) + chốt chỗ lệch (karaoke HA1 khung trục, nhà phố hành lang, trường học, Hoàng Gia / SV /
  HA2); người dùng duyệt mới đổi mặc định sang khối cứng.

## 07/12 ~14:50 (MÁY HP): thử CÁCH ĐIỂM NÚT (người dùng đề xuất) — nhà phố T1 vòng 4, chờ người dùng OK
- Luật chốt 07/12: `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục 8a. Bản thử Python `12_KET_QUA/THU_DIEM_NUT_07_12/nut4.py` (deep dump
  `deep.lsp` → nút / cầu / mặt phẳng → luật), ảnh `8_nhapho_T1_vong4.png` (9 vùng). Chưa sửa plugin.
- 07/12 ~15:20: thêm vách kính → tường vuông góc (V5 9,83), ô tắm kính thuộc WC, chạy cả tầng 2 (lửng) với ô X tầng dưới (luật 7: X mọi tầng
  bỏ, tầng cao nhất có X giữ vùng ôm X + thang). Ảnh chỉ vùng `10_tang1.png` (9 vùng), `11_tang2.png` (7 vùng). Lệnh chạy (trong thư mục bản thử,
  `deep.txt` = dump `deep.lsp` của bản sao `nha pho.dwg`): T1 `nut4.py deep.txt kq_t1 1500 3000 34500 14500 "NA_01\.TUONG" 46500 -35000 79500 -24500 -45358 39196`;
  T2 `nut4.py deep.txt kq_t2 46500 -35000 79500 -24500 "NA_01\.TUONG" 0 0 0 0 0 0 1500 3000 34500 14500 45358 -39196`.
  Nghi chưa xử lý: T2 sảnh trước thang máy 2,86 còn vùng (L6?), ô X trục 1–2 dưới và khối mặt tiền trục 7–8 chưa ra vùng (vòng hở).
- 07/12 ~15:40 người dùng góp ý tầng 2 (ghi ở `phong_vung.md` 8a (5)–(8)): ô X không có sàn tầng trên ⇒ không vùng và phải tách khỏi phòng
  (V1 ở vách kính trục 6, V4 phần thông tầng, V6 ô X nhỏ); V7 sảnh thang máy giữ; khối mặt tiền không vùng; V2 (trục 2) và V4 chưa sát tường
  (gấp khúc không có nét). SỬA trong `nut4.py` (bản trong `12_KET_QUA/THU_DIEM_NUT_07_12/`, chạy từ thư mục có `deep.txt` + bản sao dwg,
  dump lại bằng `12_KET_QUA/VUNG_LOIVUNG_05_12/dieu_tra/deep.lsp` nếu mất): ô X tầng này khi không có TREN ⇒ cắt bỏ; bám cạnh hộp X vào
  kính / lan can / tường gần; tìm nguyên nhân gấp khúc V2 trục 2. Rồi gửi lại 2 ảnh chỉ vùng.
- 07/12 tối: XONG vòng 5, bản `12_KET_QUA/THU_DIEM_NUT_07_12/nut5.py` (lệnh chạy như nut4; `ve.ps1` + `loc.py` cùng thư mục vẽ bản sao chỉ vùng).
  Ảnh `12_tang1.png` (9 vùng, chỉ đổi 9,83 → 9,85 vì cột SOLID kẻ thẳng), `13_tang2.png` (7 vùng: P.M01 26,76; P.M02 21,46; P.M03 21,12; hành lang
  12,49; phòng cạnh ô X 9,85; P.101 8,70; sảnh thang máy 2,86). Sửa: ô X không có tầng trên ⇒ cắt bỏ, cạnh hộp X bám nét gần ≤ 150 rồi đi ra ngoài qua
  dải nét song song cách ≤ 120 (kính / lan can) và lấy dải đó làm ranh; gốc gấp khúc V2 = ô hatch ANSI31 gạch chéo tường bị nhận là cột ⇒ cột chỉ hatch
  SOLID; cột 200 cũng kẻ thẳng. Mới thêm (chờ người dùng chốt): chiếu nghỉ 2,3 m² trước vế thang trục 4 (khe trống nhìn ra vế thang) ⇒ bỏ như sảnh trước thang (L6).
  Đã gửi 2 ảnh, CHỜ người dùng OK.
- 07/12 tối (góp ý "ô kính là block"): `deep.txt` ĐÃ đi sâu block (nét kính có trong dữ liệu). Chỗ hụt thật: cửa kính lùa trục 6 lửng (block `*U88`)
  chỉ có 2 nét khung dài (layer NET KHU) + ô tường 3,2 m > khe 3 m ⇒ không nối. Sửa `nut5.py`: `kinh_cua` = 2 nét song song cách 40–150, phủ ≥ 70 % khe,
  thuộc layer CUA hoặc block có nét CUA ⇒ kính; khe 3–6 m chỉ nối bằng bằng chứng này (thử nới cho mọi nét thì bắt nhầm tủ bếp, lan can lô gia). Lửng
  P.101: ranh là lan can thang (layer NET THANG, không phải block); ô X 2,2 x 1,1: cửa sổ block `*U66` đã nhận từ trước. Số vùng 2 tầng KHÔNG đổi; ảnh soi
  `14_soi_V1_truc6.png`, `15_soi_P101.png`, `16_soi_V6_oX.png` (đỏ = cầu kính, hồng = hộp ô X cắt). Sửa thêm: `lam_gon` xét cả góc cột ở đầu danh sách đỉnh.
- 07/12 tối: người dùng chốt (1) chiếu nghỉ 2,3 trước vế thang bỏ ĐÚNG, (2) khấc P.102 là tường ⇒ đi theo tường (đang đúng). Giao test `truonghoc.dwg`:
  dump `12_KET_QUA/THU_DIEM_NUT_07_12/truonghoc/dump.ps1` (bản sao, deep.lsp), chạy `nut5.py deep.txt kq_all 205000 5000 330000 125000 "N[-_]TUONG"`
  (~12 phút, Python O(n²)). Sửa `nut5.py` (nhà phố vẫn 9 / 7 vùng): cung cửa 400–1300 có tỷ lệ block (cửa 2 cánh 1000 cánh 470); khe 3–6 m nối khi phủ ≥ 90 %
  bằng cánh cửa đóng + đoạn ≥ 2 nét song song khác độ lệch (không layer thiết bị / thang / mảnh); vế thang không lấy nét THIET BI (bàn ghế); WC theo tên
  (VE SINH / WC / VS, trừ DUNG CU) hoặc ≥ 3 ellipse; tên "SAN" ⇒ sân ngoài nhà bỏ; mảnh < 2,5 m² bỏ. Kết quả 43 vùng 2600,27 m², ảnh `truonghoc/20–22`.
  Còn: P. học phẩm toàn trường chưa ra vùng (hở về sân); hành lang cánh trái chia mảnh 19,23 theo từng lớp; khối X lớn góc dưới trái (không tầng trên) bỏ.
- 07/12 tối (2): người dùng góp ý truonghoc: (1) hành lang một vùng liền, trừ chỗ gấp khúc, và đây là HÀNH LANG BÊN phải tự nhận; (2) P. học phẩm là phòng
  kín có cửa; (3) khối X lớn bỏ ĐÚNG; (4) sảnh giữa P. ngoại ngữ và P. bộ môn KHXH phải có vùng; (5) thang hở ngoài trời xét theo luật + xuất DXF.
  Lý do cũ: mặt "SÂN" lan qua dải X dầm facade, hành lang nam, sảnh và P. học phẩm (cửa 2 cánh chỉ 1 cánh có cung, khe 5,2 m phủ 86 % < 90 %) rồi bỏ cả.
  Sửa (`12_KET_QUA/THU_DIEM_NUT_07_12/nut12.py`, chạy nhanh phần sau dựng mặt: `nut10.py ... LUU` rồi `chay_tu.py nut12.py kq.pkl OUT`): cánh cửa vẽ
  khung 30 mm (cặp nét vuông góc 500–1300 cách 0,6–2,6 m) tính là cửa; khe XUYÊN (dauXuyen 21/11: cả hai đầu chữ T, kể dải trụ 700) không khép ⇒
  hành lang liền; tách sân bằng nét lan can / mép sàn (≥ 2 m có nét song song 20–300 phủ ≥ 80 %, kéo tới viền ≤ 0,6 m, bỏ nét trùng viền); mảnh phía
  sân (tường < 20 % chu vi, không cung cửa, không chữ) bỏ theo sân; hành lang bên = mép ≥ 8 m mở ra sân / ngoài nhà (thử 0,4 + 0,9 m, < 40 % trên
  tường) + mép tường phòng song song cách 0,7–3,3 m ⇒ bỏ dải, cắt theo mặt tường trong; phần nở hẹp (2A/P ≤ 3,2 m) bỏ, rộng hơn giữ (sảnh 45,66);
  chữ MText cách viền ≤ 0,3 m hoặc có điểm kia ở mặt khác không tính; thang hở của hành lang bên (≤ 80 m², gần vế ≤ 0,6 m, chung cạnh hở) bỏ (30/11).
  Kết quả 34 vùng 2097,09 m² (8 dải hành lang bên, 5 chiếu nghỉ thang hở bỏ); nhà phố vẫn 9 / 7. DXF `truonghoc/truonghoc_vung.dxf` (layer PCCC_VUNG,
  PCCC_VUNG_BO + lý do), ảnh `truonghoc/30_vung_tong.png`, `31_canh_nam_sanh.png`. CHỜ người dùng soát DXF.
- 07/12 tối (3): người dùng soát DXF: mép vùng giật cấp ở cửa (phòng học loại 1 so với loại 2), góc V17 cánh phải, P. học phẩm. Nguyên nhân: cầu ô cửa
  chỉ dựng ở mặt tường ngoài (vùng lấn bề dày tường 200 ở ô cửa); trụ áp tường / cột không hatch SOLID bị coi là tường. Sửa `nut13.py` `duoi()`: khấc
  sâu ≤ 0,4 m trên ô mở (cạnh xa nằm trên cầu) dài ≤ 6 m ⇒ kẻ thẳng theo mặt tường; khấc LỒI vào phòng dài ≤ 1,2 m (trụ), hoặc mỏng ≤ 0,15 m dài
  ≤ 2,5 m sát cột ⇒ kẻ thẳng; hốc LÕM / tường dày thêm không sát cột ⇒ theo tường (P.102 80 mm giữ). Truonghoc 34 vùng 2093,72 m² (22 chữ nhật);
  nhà phố đổi 4 vùng ở ô cửa / trụ: tầng 1 21,11 → 21,35, 15,92 → 15,68, 3,71 → 4,05; tầng 2 21,46 → 21,69 (`kq13_t1/t2.json`; chuẩn cũ `kq5_*`).
- 08/12 sáng: người dùng chốt V26 truonghoc (sảnh 45,66 m² giữa P. ngoại ngữ và P. bộ môn KHXH, trước đó người dùng bảo "có vùng" là hướng nhầm):
  không có tường bao phía hành lang ⇒ KHÔNG vùng (giải luôn C5 "sảnh mở ra hành lang bên rộng > 3,2 m giữ hay bỏ" ở `cua_thang_khu.md` 01/12).
  Lý do bản cũ giữ: điểm chèn MText "PHÒNG BỘ MÔN KHXH" lọt vào V26 nên tưởng có tên. Sửa `nut14.py`: `co_ten()` bỏ chữ có điểm kia ở mặt khác;
  mặt ≤ 250 m², không tên, không gần vế thang, cạnh hở (không tường / cửa / kính / vách) kề hành lang bên đã bỏ dài ≥ 3 m và ≥ 80 % bề rộng mặt
  theo phương đó ⇒ bỏ "sảnh mở trọn một phía ra hành lang bên". Truonghoc 33 vùng 2047,97 m² (chỉ V26 đổi); nhà phố 9 / 7 giống `kq13`. DXF mới
  `truonghoc/truonghoc_vung_0812.dxf` (file cũ đang mở nên không ghi đè). CHƯA ghi luật vào `01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md` (ngoài
  phạm vi phiên thử Python): làm khi đưa vào plugin (`SanTamCap.cs` `NoHanhLangBen`).
- 08/12 trưa: người dùng CHỐT nhà phố = bản cũ `kq5` (khấc ở 4 vùng là tường có hatch tường, không duỗi). Bộ tham khảo
  `12_KET_QUA/thamkhao/` (ROOM_DETECTION_SPEC: NTS + .NET 8, viết lại từ đầu) đối chiếu ở `thamkhao/DOI_CHIEU.md`; người dùng giao thử ý A + B.
  `nut16.py` (cùng thư mục `12_KET_QUA/THU_DIEM_NUT_07_12/`; dump mới `deep2.lsp` thêm kiểu căn lề MTEXT 71/42/43, TEXT 11/72/73):
  (1) `duoi()` KHÔNG duỗi khấc có hatch tường (vòng hatch không SOLID, mảnh 2A/P ≤ 0,6 m, phủ ≥ 20 % túi khấc; hatch sàn ZIGZAG cả tầng loại);
  (2) ý A: khấc ô cửa chỉ kẻ thẳng khi đường mới nối HAI MÁ tường (mặt tường chạy tiếp ≤ 1 m hoặc gặp cột ở cả hai đầu); khấc góc không
  dùng luật ô cửa; khấc lồi có cầu cửa / kính / bậc bên trong không duỗi; ngưỡng mỏng sát cột 150 → 160 (V17 dày 150,003);
  (3) ý B: tâm chữ thật theo kiểu căn lề (thay điểm chèn + tâm ước); tâm rơi vào mặt đã có tên khác mà đầu chữ ở mặt khác ⇒ lấy đầu chữ;
  `ten_that()` dùng chung (WC theo tên, thang hở, phần nở, sảnh mở); chữ PHÒNG chỉ chặn hành lang bên khi nằm TRONG dải; cảnh báo
  `nhieu_ten` / `chu_lot_bien_bo_qua` trong json (trường `co`). Kết quả: nhà phố 9 / 7 GIỐNG `kq5`; truonghoc 34 vùng 2074,19 m² = bản trước
  + 1 mặt 26,22 m² cạnh WC nam (không tên, không thiết bị; trước bị bỏ "WC theo tên" do điểm chèn chữ lọt) — CHỜ người dùng xem.
  DXF `truonghoc/truonghoc_vung_0812b.dxf`, `nhapho/nhapho_vung_0812.dxf`. TraceBoundary: `-BOUNDARY` KHÔNG chạy trong accoreconsole (lệnh
  rỗng, cần AutoCAD có màn hình); AutoCAD người dùng đang mở nên không mở thêm. Soạn sẵn `THU_DIEM_NUT_07_12/tb/thu_boundary_*.lsp`
  (lệnh TBNP / TBTH, 16 / 34 điểm gieo, ghi diện tích + ms) + bản sao dwg, CHỜ người dùng chạy hoặc cho phép chạy trong AutoCAD đang mở.
  Chưa ghi luật vào `01_TRI_THUC_VE/` (ngoài phạm vi phiên thử Python).
- 08/12 trưa (2): người dùng cho thử TraceBoundary trong AutoCAD ĐANG MỞ (COM `tb/tb_com.ps1` scratchpad: mở bản sao, nạp LISP, chạy lệnh).
  Kết quả nhà phố: để mọi layer ⇒ 16/16 điểm KHÔNG ra đường bao, 13–60 s mỗi điểm (210 s cả lượt); cô lập layer *TUONG*,*CUA*,*COT* ⇒
  điểm 1 ra 21,65 m² trong 47–78 ms (vùng Python 21,11: BOUNDARY đi mặt tường ngoài ở ô cửa), nhưng điểm 2 của lượt đủ TREO AutoCAD
  > 15 phút (từ chối COM, RPC_E_CALL_REJECTED) — đúng lỗi người dùng gặp 14/11. Dừng thử, chưa chạy truonghoc. Kết luận: KHÔNG dùng
  TraceBoundary làm đường chính; giữ dựng mặt tự viết. File: `12_KET_QUA/THU_DIEM_NUT_07_12/tb/`.
- 08/12 chiều: thử nut16 trên bản vẽ lạ `file_cad_test/BẢN VẼ KIÊN TRÚC KARAOKE HOÀNG ANH 1 20-12.dwg` (bản sao, dump deep2 mất 9 phút).
  Bản vẽ lộn xộn: tường MB cải tạo là LWPOLYLINE layer `0` (+ đầu tường layer `tuong`), không có cánh cửa (cửa = khe), tên phòng MTEXT
  layer `_TEXT` có mã định dạng chứa `;` ⇒ tiền xử lý `tien_xu.py` (đổi layer TEN PHONG, làm sạch chữ). Chạy regex tường `^(0|tuong)$`:
  tầng trệt (khung 58000,23000–88000,47000) 13 vùng; lầu 1 (146000,21500–174500,44500) 11 vùng. Hạn chế thấy được: lầu 1 HÀNH LANG
  mất vùng (đầu hành lang hở 2 m ra thang thoát nạn ngoài nhà, không cửa, khe vuông góc không thẳng hàng nên không nối); tầng trệt
  P.KỸ THUẬT NƯỚC không vùng (thiếu nét tường phía phải); 2 WC tầng trệt gộp 1 vùng 34,61. DXF nét vùng 0,35 (370 . 35):
  `12_KET_QUA/THU_DIEM_NUT_07_12/karaoke/karaoke_vung_0812.dxf` + ảnh `01_tang_tret.png`, `02_lau1.png`. Chờ người dùng xem.
- 08/12 tối: người dùng góp ý karaoke (V12 T1 là sảnh ngoài nhà; V13 trong buồng thang; vùng đi vòng ô cửa; WC không vùng; mất P.KỸ THUẬT NƯỚC;
  mất sảnh sau; lầu 1 hành lang KHÔNG hở; hành lang lầu 1 phải chia: hành lang trên E-D, hành lang dưới C-B, đoạn trái, đoạn phải).
  `nut17.py` (sinh từ `nut16.py` bằng `patch17.py`, cả hai ở scratchpad `kr\` + bản chép `12_KET_QUA/THU_DIEM_NUT_07_12/karaoke/`):
  PHU=<regex> layer chung (0.10-140) chỉ là tường khi có nét song song cách 60–350 mm; bỏ nét phụ vẽ chồng tường chính (≤ 5 mm);
  GỘP nét thẳng hàng chồng nhau (nét chồng không sinh giao điểm ⇒ mat() đi vòng sai — gốc lỗi "mất hành lang lầu 1", không phải hở);
  cờ BAC (cụm ≥ 3 nét song song đều 150–400 = bậc thang), LA (hình chữ nhật mảnh 15–60 mm dài 500–1300 = cánh cửa ⇒ hết khấc cửa,
  co_cua nhận cánh này), COTX (khung + dấu X ≤ 1,5 m = cột), VONG (hành lang vòng/chữ U: kéo cạnh khối giữa theo hướng chủ đạo,
  cắt tại góc lõm có cạnh khối ≥ 3 m tính cả khấc ≤ 300; tia chỉ tới biên gần nhất, lệch 1 mm). Tiền xử lý `tien_xu.py` thêm chữ WC/VS mọi layer.
  Lệnh: `nut17.py deep3.txt kq_t1 58000 23000 88000 47000 "^(0|tuong)$" "PHU=^0\.10-140$" LA BAC COTX VONG` (lầu 1: 144500 21500 174500 44500).
  Kết quả: T1 14 vùng (buồng thang, sảnh ngoài, WC bỏ; P.KT nước 8,85; hành lang chia 4), lầu 1 14 vùng (hành lang trên 44,8 / dưới 34,6 /
  trái 23,85 / phải 30,9). DXF `karaoke_vung_0812b.dxf` (nét 0,35). Còn: hành lang trên lầu 1 lố 1 m × 0,35 m vào ô mở dải phải; T1 sảnh
  trái bị cắt ngang theo khối giữa (trên dính hành lang trên). Nhà phố giữ nguyên kq5 (lệch 1 mm). Không cờ: truonghoc xem dòng dưới.
  Bài học: chưa cờ thì truonghoc đổi (mất phòng 80,26, tổng 2074,19 → 2003,03) ⇒ luật GOP/LA/BAC/COTX/VONG để CỜ, chưa tổng quát.
  Lệnh karaoke đủ cờ: `... "PHU=^0\.10-140$" GOP LA BAC COTX VONG`. Không cờ: nhà phố GIONG kq5; truonghoc 34 vùng trùng kq16 + 1 mảnh
  8,8 m² "phần nở cạnh hành lang bên" (30080,10319) — đang chạy lại nut16 (`th\cmp16c.txt`) xem do nut17 hay nut16 không ổn định.
  TIẾP: người dùng xem `karaoke_vung_0812b.dxf`; tìm luật tổng quát thay cờ (nhận layer tường theo hình cho mọi bản vẽ).
  Kiểm thêm: nut16 chạy lại truonghoc vẫn 34 vùng ⇒ mảnh 8,8 m² (30080,10319) là do nut17 (phần luôn bật), chưa tìm ra.
- 10/12 (người dùng TRAIN karaoke, vùng đúng tay vẽ ở `07_CAD/04_KIEM_THU/file_cad_test/sửa vùng karaoke.dwg`, KHÔNG sửa file đó):
  đã bóc 28 vùng mẫu (layer PCCC_VUNG) ra `12_KET_QUA/THU_DIEM_NUT_07_12/karaoke/vung_mau_nguoi_dung.json` ({T1: 14, L1: 14}, đã dời
  về tọa độ bản vẽ gốc: file sửa lệch (+49365, +13427); `nhan_cu` = chữ vùng cũ của máy nằm trong vùng mẫu). Dump đủ file sửa: scratchpad `kr\sua\deep2.txt`.
  Góp ý cần thành luật (so từng vùng máy `kr\kq_t1.json`, `kq_t2.json` với vùng mẫu):
  T1: (1) VIP 6 chưa bó sát tường. (2) HÀNH LANG = dải hẹp dài, tường 1 hoặc 2 bên; hành lang D-E và B-C KHÔNG được lấn sang sảnh lớn,
  phải sát mép tường. (3) Sảnh lớn là vùng riêng, tách khỏi hành lang (mẫu: sảnh 66,88 m² một khối). (4) T1 V6 (đoạn phải + sảnh sau) lố
  qua cửa ra ngoài: ngoài cửa là thềm bậc tam cấp ⇒ dừng vùng ở cửa. (5) P.KỸ THUẬT NƯỚC: cầu thang có NÉT CẮT (ảnh người dùng: nét gãy
  zigzag trên vế thang) mà bên dưới có gian phòng ⇒ bao gian phòng như phòng thường (phòng dưới gầm thang); mẫu 9,52 m².
  L1: (6) L1 V8 (đoạn trái) là một cái sảnh, không được gấp khúc lấn vào hành lang. (7) Hành lang B-C, D-E như luật (2).
  (8) L1 V4 (đoạn phải): có cửa ⇒ dừng vùng ở cửa; ngoài cửa là ngoài trời (ban công nếu có chữ BAN CONG), không vùng.
  Gợi ý người dùng: chú thích cửa (thẻ FD1/D1/D3/W..., layer A-Win-Tags / MTEXT layer 0, có ghi kích thước cửa) giúp biết đâu là cửa gian
  phòng ⇒ dùng thẻ cửa làm bằng chứng cửa (gần khe nào thì khe đó là cửa).
  TIẾP: so vùng máy với mẫu (diện tích, lệch biên), viết luật vào nut18 (cờ như nut17, lệnh karaoke có `GOP LA BAC COTX VONG`), đạt ≈ mẫu
  cả 2 tầng; hồi quy nhà phố (`dn\so_np17.sh` ⇒ GIONG) + truonghoc (13 phút, chạy nền); xuất DXF nét 0,35 (`kr\ra_dxf2.py` + `ve.ps1`).
- 10/12 XONG vòng train karaoke: `nut18.py` (thư mục `12_KET_QUA/THU_DIEM_NUT_07_12/karaoke/lam/`, sinh từ nut17, 6 cờ mới) ⇒ T1 14/14 vùng
  IoU tb 0,997, L1 14/14 IoU tb 0,999 so với vùng mẫu (đo bằng `lam/so.py`, raster 50 mm). Lệnh: `nut18.py deep3.txt k_t1 58000 23000 88000 47000
  "^(0|tuong)$" "PHU=^0\.10-140$" GOP LA BAC COTX VONG VONG2 HEP THEM MAY NAP CAT` (L1: `k_t2 144500 21500 174500 44500`); `lam/r1.sh`, `r2.sh` chạy + so.
  Cờ: MAY = polyline toàn cung lồi (ĐÁM MÂY SỬA ĐỔI, layer 0.10-140) không phải tường — gốc của nhiều lệch (dây cung mây ôm tường làm mép
  vùng hụt 200, hành lang B-C mất 3 m²); NAP = nét phụ ngắn ≤ 400 nối 2 đầu tường giữ lại (jog 100 mm); BAC sửa: bậc phải ≥ 3 vị trí nét KHÁC
  nhau (tường vẽ trùng 2 lần bị tưởng bậc); VONG2 = hành lang vòng: cạnh dài khối giữa kéo thẳng qua ô mở ≤ 2,5 m (cửa vào sảnh sau), ô mở
  rộng (sảnh) thì cắt vuông góc ở đầu khối ⇒ sảnh 66,80 một khối (mẫu 66,88); HEP = đầu tường có nắp cách tường vuông góc ≤ 450 (đầu tự do
  ≤ 150) ⇒ nối (khe không lọt người; sảnh sau hết lọt ra thềm); THEM = vùng < 15 m² không tên, ngoài một cạnh ≥ 1 m có ≥ 3 nét bậc đều
  150–450 ⇒ bỏ "thềm tam cấp ngoài cửa"; CAT = nét cắt zigzag trên vế thang (2 nét ngắn song song ngược chiều) ⇒ bỏ nét bậc / cầu cách
  zigzag ≤ 400 ⇒ P.KT nước 9,52 = mẫu. Thẻ cửa (góp ý 8) CHƯA cần dùng. Còn lệch nhỏ: T1 sảnh sau 18,08 / mẫu 17,33; L1 đoạn phải 17,31 / 17,33.
  Nhà phố thử từng cờ: VONG2, MAY, NAP vẫn GIONG (tổng quát được); HEP, THEM, CAT làm đổi ⇒ chỉ để cờ. Không cờ: nhà phố t1 9/9, t2 7/7
  GIONG (`lam/nhapho/so_np17.sh` đã đổi sang nut18); truonghoc: 34 vùng 2074,19 m² GIỐNG kq16 (`lam/truonghoc/kq18.json`); mảnh dư 8,8 m² của nut17 đã hết: nut17 dùng lại tên `moi` cho bước VONG, ghi đè danh sách phần nở của hành lang bên ⇒ luật "phần nở hẹp" không chạy (nut18 đổi thành `moi_v`).
  DXF `karaoke/karaoke_vung_1012.dxf` (nét 0,35) + ảnh `01_tang_tret_1012.png`, `02_lau1_1012.png` đã gửi người dùng.
  TIẾP: người dùng xem DXF; đưa luật vào plugin (mốc VUNG_LOIVUNG): MAY, NAP, VONG2 trước (tổng quát), HEP / THEM / CAT cần thêm điều kiện.
- 10/12 chiều: người dùng giao test bản vẽ lạ `D:\1.DRIVE CÔNG TY\...\2. KARAOKE HƯNG HÒA\file cad\New folder\BVTD KARAOKE HƯNG HÒA 20-02-2025.dwg`
  (karaoke 1 tầng; dặn "quét tổng thể để biết khu nào giáp sân thì không rải vùng"). Bộ làm việc `12_KET_QUA/THU_DIEM_NUT_07_12/hunghoa/`
  (bản sao `hh.dwg`, dump `deep2.txt` 6 phút). Bản vẽ XIÊN 17,78° ⇒ `xoay.py` xoay cả dump (nhân ma trận f[7]) về thẳng, chạy, rồi xoay
  vùng về (+17,78°) khi xuất DXF. Tường layer `0`; cửa là block tên "cua mo 2 canh…/cua 2 canh…" (layer xref, chữ V, không cung) ⇒ cờ mới
  CUAB (nét block cửa chạm giữa khe, hai đầu là má tường có nắp / đầu tự do, không phải ngã ba qua hành lang). VONG2 thêm cho nhánh "chữ U":
  ô mở > 2,5 m (sảnh) thì cắt vuông góc ở góc khối (cả hai cạnh ≥ 3 m), bỏ đường cắt chạy sát mép (lát mỏng làm mất mảnh hành lang).
  Lệnh (trong `hunghoa/`): `nut18.py deep3.txt h1 -272000 -228000 -199000 -196000 "^(0|tuong)$" "PHU=^0\.10-140$" GOP LA BAC COTX VONG VONG2
  HEP THEM MAY NAP CAT CUAB`. Kết quả 29 vùng: 20 phòng (VIP, bếp 57,2, kỹ thuật, nghỉ nhân viên, trực PCCC 12,0), sảnh tiếp tân 57,6,
  hành lang chia đoạn (19,12 / 20,72 / 13,6 / 13,6), lối giữa khối 9,13 / 8,56, lối vào WC 6,55 / 6,15; sân trước, sân sau, trạm bơm, bể nước
  không vùng. DXF `hunghoa/hunghoa_vung_1012.dxf` + ảnh `hunghoa_tang_tret_1012.png` đã gửi. CHƯA có vùng mẫu người dùng để so.
  Hồi quy sau sửa: karaoke T1 0,997 / L1 0,999; nhà phố GIONG; truonghoc 34 vùng 2074,19 GIỐNG kq16.
- 10/12 tối: người dùng góp ý Hưng Hòa: (a) trong bếp có gian kho nhỏ phải tách; (b) hành lang / lối đi THẲNG một đường thì KHÔNG tách,
  chỉ tách chỗ gấp khúc / nhánh rẽ. Sửa nut18: gian kho vẽ vách mỏng layer `xref` ⇒ `PHU=^(0\.10-140|xref)$` + cờ PHUL (nét phụ nằm trong
  block thì không xét tường); CUAB thêm "cánh cửa mở 90° vẽ 1 nét" (la_cua, vách đơn nối tới 1,5 m) và chặn cầu cắt ngang tường; VONG2 nhánh
  chữ U viết lại: ở mỗi góc lõm chỉ kéo mép nào chạm đúng mép chạy tiếp thẳng hàng phía bên kia miệng (dải thẳng dài nhất), không thì mép
  dài hơn qua ô mở ≤ 2,5 m. Lệnh: `... "PHU=^(0\.10-140|xref)$" GOP LA BAC COTX VONG VONG2 HEP THEM MAY NAP CAT CUAB PHUL`. Kết quả 26 vùng:
  bếp 49,79 + kho 7,37, hành lang chính 53,19 liền, 2 lối giữa dãy 12,96 / 12,15 liền, sảnh 57,6, đoạn hành lang trái 19,12 (sau cửa ngăn).
  DXF `hunghoa/hunghoa_vung_1012b.dxf` + ảnh `..._1012b.png` đã gửi. Hồi quy: karaoke 0,997 / 0,999, nhà phố GIONG, truonghoc 34 vùng 2074,19 GIỐNG kq16.
- TIẾP: người dùng OK vòng 5 ⇒ HỎI "đưa luật nối khe (mục 8a) vào bước S2 báo cháy không?" rồi chạy tiếp mốc VUNG_LOIVUNG (S1 vòng 3 còn dở,
  Người dùng xác nhận: đoạn hành lang trái 19,12 có cửa ngăn ⇒ để riêng là đúng (cửa ngăn = ranh vùng).
- 10/12 TIẾP (người dùng giao): test `D:\1.DRIVE CÔNG TY\My Drive\1.PHÒNG THIẾT KẾ\1. HỒ SƠ THẨM DUYỆT\9. Năm 2025\1.Karaoke\2. Karaoke Hoàng Anh 2\FILE CAD THIẾT KẾ\KARAOKE HOANG ANH 2 (KIEN TRUC) FINAL 1.dwg`.
  QUY TRÌNH người dùng: quét TỔNG THỂ + MẶT BẰNG để nhận khu nào thông thoáng với sân ⇒ không rải vùng; RẢI VÙNG trên MẶT BẰNG (từng tầng),
  KHÔNG rải trên tổng mặt bằng. Đã chép bản sao `12_KET_QUA/THU_DIEM_NUT_07_12/hoanganh2/ha.dwg` + công cụ (nut18.py, deep2.lsp, dump2.ps1,
  xoay.py, tien_xu.py, doc_chu.py, vl.py, pv.py, ct.py, ra_dxf2.py, ve.ps1). Bước: dump (`powershell -File dump2.ps1`, chạy nền ~6 phút) ⇒
  `doc_chu.py deep2.txt "M.T B.NG|T.NG|L.U|S.N"` tìm khung tổng thể + từng mặt bằng; đo góc tường (xiên thì `xoay.py`) ⇒ `tien_xu.py` ⇒
  `nut18.py deep3.txt <ra> x1 y1 x2 y2 "^(0|tuong)$" "PHU=^(0\.10-140|xref)$" GOP LA BAC COTX VONG VONG2 HEP THEM MAY NAP CAT CUAB PHUL LUU`
  (chọn regex tường theo layer bản vẽ) ⇒ `pv.py` xem ⇒ xoay vùng về + `ra_dxf2.py` + `ve.ps1` xuất DXF (nét 0,35) gửi người dùng.
  Hồi quy sau mỗi lần sửa nut18: karaoke `karaoke/lam/r1.sh k VONG2 HEP THEM MAY NAP CAT` (0,997) + `r2.sh` (0,999), nhà phố `lam/nhapho/so_np17.sh`
  (GIONG), truonghoc `lam/truonghoc` (34 vùng 2074,19, 13 phút, chạy nền); chép nut18 mới vào các thư mục đó.
- 10/12 test Hoàng Anh 2 (`12_KET_QUA/THU_DIEM_NUT_07_12/hoanganh2/`, dump 128k dòng, bản THẲNG không xoay). File không có tờ "mặt bằng
  kiến trúc" riêng: dùng tờ "MẶT BẰNG NGĂN CHÁY HÀNH LANG TẦNG 1 / 2" (khung T1 `2057000 -478000 2105000 -456000`, T2 `2141000 -477500 2187000 -456500`,
  T2 → T1 dx −83988 dy 0); áp mái BTCT (sàn kín, không X) `1494000 -486000 1539000 -462000` dx 648206 dy 7372; tổng mặt bằng x≈0,62–0,72 triệu (chỉ
  nhận sân). Tường `01 - TUONG` + cột `04 - COT`; tên phòng `_TEXT` + `14 -TEXT` (KHO, SẢNH ĐÓN, THÔNG TẦNG, WC1..9), bỏ chữ "TỈ LỆ CỬA TRÊN TƯỜNG
  NGĂN CHÁY" (`tien_xu.py` bản riêng). Công cụ mới: `tim.py` (chữ theo tọa độ thế giới), `tq.py` (ảnh tổng quan), `ro.py` (loang raster tìm rò).
  Lệnh (QUÉT KÈM TẦNG TRÊN cho luật 7): T1 `nut18.py deep3.txt t1 <khung T1> "^(01 - TUONG|04 - COT)$" "PHU=^(0\.10-140|xref)$" <khung T2> -83988 0 <cờ>`,
  T2 `... t2 <khung T2> ... <khung áp mái> 648206 7372 <cờ>`, cờ `GOP LA BAC COTX VONG VONG2 HEP MAY NAP PHUL WCSO SANH CHONG CUAR XD LUU`
  (KHÔNG CUAB, CAT, THEM: CUAB làm cầu cửa có cung bị xét "khe xuyên" rồi bỏ; CAT bắt 39 "zigzag" giả ở tường vẽ trùng rồi xoá mọi cầu cửa cùng
  đường; THEM nhận dải hành lang cạnh thang CT3 là thềm). Cờ mới (vá bằng `va_sanh.py`, `va_wc.py`, `va_chong.py`, `va_cuar.py`, `va_xd.py`, `va_xt.py`):
  WCSO = tên WC có số + WC theo tâm block thiết bị (LAVAB / WASH / TOILET / BỒN CẦU / XÍ BỆT) trong vùng < 10 m²; SANH = vùng tên SẢNH ≥ 40 m²: tia từ
  đỉnh lõm 0,5–2,8 m = miệng dải hẹp ⇒ cắt, mảnh ≥ 6 m²; CHONG = `mat()` tách nút ở đoạn thẳng hàng chồng nhau (2 cầu cửa chồng ở cửa D3 tầng 2 làm
  vòng hành lang rò ra ngoài); CUAR = cầu cửa từ cung chỉ khi khe ≈ bán kính cánh (±25 %) hoặc ≈ 2 bán kính + cung thứ 2 ở đầu kia (cánh FD1 mở 90°
  dọc khe đầu vách WC làm cầu dọc 1,5 m cắt tiền phòng khỏi phòng hát); XD = vùng chứa ô X "tầng trên có sàn" giữ vùng trước luật L7 / luật 6.
  Vòng 1 (gửi `hoanganh2_vung_1012.dxf`) người dùng góp ý: ô X thông tầng phải có vùng ở TẦNG 2, tầng 1 dưới X không vùng (đã train 23/11, 25/11,
  luật 7); tiền phòng sau cửa FD1 là một phần phòng hát (vùng kẹp mép tường); sảnh đón sai so với train. Vòng 2 (gửi `hoanganh2_vung_1012b.dxf` +
  `hoanganh2_tang1_1012b.png`, `_tang2_1012b.png`): T1 16 vùng: 11 phòng hát 21,9–40,37 (đã gồm tiền phòng), hành lang trên 57,24, dưới 30,8, trái 9,72,
  dải phải (giữa phòng 5 và ô X) 19,09, kho gầm thang CT3 4,61; dưới ô X tầng 2 (sảnh đón) 61,69 BỎ. T2 16 vùng: 11 phòng hát, thông tầng + thang
  CT3 70,69 (luật 7, mái có sàn), hành lang trên 60,01, dưới 35,32, trái 9,68, dải cạnh thông tầng 13,45. Sân / lối vào phía đông, mái sảnh ngoài
  cửa D3, thang ngoài CT1 / CT2: không vùng. Khu nhà nhân viên + phòng bơm + máy phát (hạng mục khác) CHƯA rải.
  Vòng 3 (người dùng gửi minh hoạ `07_CAD/04_KIEM_THU/file_cad_test/vungHA2Train.dwg`, 2 đường PCCC_VUNG): tầng 2 thông tầng + thang CT3 = VÙNG 1
  tách biệt hành lang kế bên; tầng 1 cả khoang bên dưới (sảnh đón + CT3 + kho) BỎ VÙNG. Cờ mới XT=<kq tầng trên>.json (`va_xt.py`): chiếu vùng
  thông tầng tầng trên xuống ⇒ kho 4,61 bỏ. So minh hoạ (dời dx 2051056 T1 / 2050919 T2): bề ngang khoang trùng; mép dưới T2 máy thấp hơn 350 mm
  (bám nét kính ngoài W1). Kết quả T1 15 vùng (dải hành lang 19,09 giữa phòng 5 / phòng 1 và khoang = đúng minh hoạ), T2 16 vùng.
  Gửi `hoanganh2_vung_1012c.dxf` + `hoanganh2_tang1_1012c.png`, `_tang2_1012c.png`. Người dùng giao "làm 1 bộ logic train từ đó tới giờ" ⇒
  `07_CAD/01_TRI_THUC_VE/nhan_dang/vung_diem_nut.md` (gộp luật 07/12–10/12 + bộ cờ theo bản vẽ + hồi quy; thêm dòng README) đã gửi.
  Hồi quy (cờ mới đều có điều kiện): karaoke 0,997 / 0,999, nhà phố GIONG, Hưng Hòa 26 vùng 706,07 như cũ, truonghoc 34 vùng 2074,19 GIỐNG kq18 (bản cuối có XT).
  Đã gửi `hoanganh2_2matbang_1012.dxf` (chỉ 2 mặt bằng + vùng; lọc đối tượng theo tâm điểm mã 10/11 vì accoreconsole không có vla). Người dùng
  train NHẬN CẦU THANG (thang = dấu chấm + đường chỉ dẫn mũi tên, một khối liền, máy cắt riêng cụm bậc là sai): `hoanganh2/thang.py` nhận T1 CT3
  (2085416–2087921 × −467030…−464527, đến đỉnh mũi tên; bên trái là gầm = kho), T2 CT3 chữ L (2165606–2171906 × −467378…−464528), CT2 hai tầng;
  CT1 không dấu → không nhận. Người dùng DUYỆT ⇒ cờ KT (`va_kt.py`, module `thang_kt.py` cạnh nut18): khối thang thay "bậc thang hở"; chạm
  khoang thông tầng có sàn trên ⇒ ôm vào vùng; khác ⇒ bỏ cả khối. T2 thông tầng 75,37 (trọn khoang + CT3), T1 cả khoang bỏ; T1 15 / T2 16 vùng.
  Gửi `hoanganh2_2matbang_1012d.dxf` (vùng + PCCC_THANG) + ảnh `_tang1_1012d.png`, `_tang2_1012d.png`. Luật ghi `vung_diem_nut.md` mục 4. Cờ Hoàng Anh 2 thêm KT.
  Hồi quy KT: karaoke 0,997 / 0,999, nhà phố GIONG, Hưng Hòa 26, truonghoc 34 vùng 2074,19 GIỐNG.
- 11/12 (người dùng giao, CHUYỂN PHIÊN NHÁNH vì ngữ cảnh 46 %): "test các file này xem vẽ đúng ý vùng gian phòng không" — 4 bản vẽ:
  (a) `D:\1.DRIVE CÔNG TY\My Drive\1.PHÒNG THIẾT KẾ\1. HỒ SƠ THẨM DUYỆT\8. Năm 2024\1. KARAOKE\KARAOKE HOÀNG YẾN\KT HOÀNG YẾN.dwg`;
  (b) `07_CAD/04_KIEM_THU/file_cad_test/KIEN TRUC KS HOÀNG GIA (3).dwg`; (c) `07_CAD/04_KIEM_THU/file_cad_test/KTKC KARAOKE SV GĐ 110122.dwg`;
  (d) `D:\...\9. Năm 2025\19.NOXH BICONSI\1.CAD THIẾT KẾ\final\FINAL KIẾN TRÚC KẾT CẤU BICONSI\FINAL KIẾN TRÚC PCCC BICONSI 04-02.dwg`.
  CÁCH LÀM (mỗi file một thư mục `12_KET_QUA/THU_DIEM_NUT_07_12/<ten>/`, chép bản sao `ha.dwg` + công cụ từ `hoanganh2/`: dump2.ps1, deep2.lsp,
  tien_xu.py (bản gốc ở hunghoa/ nếu không cần lọc chữ TỈ LỆ), tim.py, tq.py, vl.py, pv.py, ve_vung.py, ct.py, ro.py, thang_kt.py, thang.py, nut18.py, ra_dxf2.py, ve.ps1, ve2mb_d.lsp mẫu;
  KHÔNG sửa file gốc): dump nền (6–10 phút) → `tq.py` tổng quan + `tim.py` tìm "MAT BANG|TANG|LAU" ⇒ tổng mặt bằng (chỉ nhận sân) + mặt bằng từng tầng
  + mái / áp mái; `vl.py` xem layer tường / cửa; đo dx dy giữa các tầng (so hộp phòng giống nhau); chạy nut18 từng tầng KÈM TẦNG TRÊN, bộ cờ khởi
  đầu như Hoàng Anh 2 (`vung_diem_nut.md` mục 8), bật / tắt cờ theo bản vẽ (CUAB khi cửa là block không cung; CAT/THEM dễ bắt nhầm); soi `pv.py`/`ct.py`
  theo luật `vung_diem_nut.md` (phòng kẹp mép tường gồm tiền phòng; WC bỏ; hành lang thẳng không tách; sảnh riêng; thông tầng + thang 1 vùng ở tầng trên,
  khoang dưới bỏ; thang theo dấu + mũi tên). Lệch thì thêm luật dưới CỜ mới + hồi quy 4 bản (karaoke r1/r2, nhà phố so_np17, Hưng Hòa 26 vùng,
  truonghoc 34 vùng 2074,19 ~15 phút nền). Xuất DXF CHỈ các mặt bằng + vùng (mẫu `hoanganh2/ve2mb_d.lsp`: entmake vùng + lọc theo tâm mã 10/11 +
  DXFOUT tên mới) + ảnh, gửi người dùng; báo số vùng từng tầng, chỗ nghi. Hạn mức tuần 84 % (reset 11/12 22:00): chạm 95 % thì ghi sổ, dừng.
  11/12 SÁNG (phiên nhánh): dump xong cả 4 (`<ten>/deep2.txt`: hoangyen, hoanggia, karaokesv, biconsi). Công cụ chung mới ở `THU_DIEM_NUT_07_12/`:
  `tien_xu2.py deep2 deep3 <layer tên phòng> [hmin]` (lọc chữ phụ: số bậc, S =, TẬP TRUNG…), `ra_mb.py out.lsp out.dxf "khung;khung" T1=t1.json …
  [@xoay=góc,cx,cy]` (vùng + xoá ngoài khung + DXFOUT; chạy bằng `<ten>/ve.ps1 mb.lsp ve_mb.dwg`).
  (c) Karaoke SV XONG, ĐÃ GỬI `karaokesv/karaokesv_vung_1112.dxf` + ảnh `karaokesv_{th,t1,t2,t3,tm}_1112.png`: tờ "MẶT BẰNG CÔNG NĂNG" (hàng y −206000…−191500;
  hầm 118000–160000, T1 175000–218000, T2 236000–273000, T3 294000–331000, áp mái 351000–388000; dời tầng trên→dưới theo trục: T2→T1 −59627, T3→T2 −58097,
  AM→T3 −57144, T1→hầm −57487), tường `^(WALL|tuong)$`, tên phòng layer `TEXT`; tổng mặt bằng (x 0–100000, y −280000…−210000, nhà xiên) chỉ có mái kính
  lấy sáng trên thang, không sân. Cờ = bộ Hoàng Anh 2 + `HOC SOBAC` (luật mới, `vung_diem_nut.md` mục 4 + 5). Kết quả: hầm 3 vùng (173,56 / 106,4 / 35,03),
  T1 11 (tiếp tân + phòng soạn 70,19 chung một mặt mở; hành lang 29,32 liền; sảnh trái cạnh thang 13,94), T2 11, T3 11, áp mái 11.
  NGHI / HỎI người dùng: áp mái "phòng ở nhân viên 2" nối sảnh thang qua ô 0,9 m KHÔNG vẽ cánh ⇒ máy gộp 41,2 m² (thang xoắn chưa trừ); hầm dải trên
  x 146–157 (dốc / lối vào?) gộp vào V2 106,4; T1 tiếp tân + phòng soạn 1 vùng. Hồi quy nut18 mới: karaoke 0,997 / 0,999, nhà phố GIỐNG (Hưng Hòa,
  truonghoc không chạy lại: 2 cờ mới đều có điều kiện). nut18 mới đã chép `karaoke/lam/` (+ `nhapho/`).
  (b) KS Hoàng Gia ĐÃ GỬI (CHƯA ĐẠT, chờ người dùng chỉ ý) `hoanggia/hoanggia_vung_1112.dxf` + ảnh `hoanggia_t{1..5}_1112.png`: tờ "MẶT BẰNG TẦNG 1..5,
  MÁI, MÁI TUM" hàng trên (y ≈ 187000–218000; khung + dời trong `hoanggia/chay.sh`, dời theo lưới trục `Truc - DMC`), tên phòng `tien_xu2 … "^(0\.10-140|Text.*|TEXT.*)$" 130`.
  Cờ thêm XLC (ô X tầng trên có chữ LAN CAN = sân thượng). Kết quả T1 11, T2 8, T3 19, T4 13, T5 4, mái 1, mái tum 0 vùng.
  LỖI CÒN (hỏi người dùng): T1 sảnh thoát nạn ~457 m² (vách kính + cửa kính mặt tiền) không khép; T2 sảnh lớn bên trái + ban công không khép;
  T3 phòng góc dưới trái rò, phòng V3 34,84 dính dải hành lang dưới; T5 sân thượng + phòng P2 vách kính gộp 229,42 (sân thượng phải bỏ, phòng giữ).
  Cần train: vách kính (2 nét song song layer cửa) là tường; cửa kính trượt / xoay (ký hiệu thoi) là cửa.
  (a) Karaoke Hoàng Yến ĐÃ GỬI `hoangyen/hoangyen_vung_1112.dxf` + `hoangyen_karaoke_1112.png`: "MẶT BẰNG KARAOKE" (1 tầng, mái tôn) khung
  1528000 254000 1564000 286500, tường `^(tuong|YQ_DIM)$` (nằm trong block), tên phòng `tien_xu2 … "^(_TEXT|TEXT|1-text|\. TEXT|chu.*|text.*)$" 150`.
  Cờ thêm WCL. 22 vùng: 17 phòng (21–38,6 m²) + phòng 6,94 + hành lang trên 108,58, sảnh + hành lang phải 126,93, hành lang dưới 108,53, lối giữa 13,07.
  NGHI: 2 WC trái mở cửa ra hành lang dưới bị gộp vào 108,53; nhà ở / nhà xe / mái che (tờ khác) CHƯA rải (theo ý "chỉ rải karaoke" ở Hoàng Anh 2, hỏi lại).
  Hồi quy sau WCL: karaoke 0,997 / 0,999, nhà phố GIỐNG.
  (d) NOXH Biconsi CHƯA LÀM ĐƯỢC: `deep2.lsp` dump cả bản (41 MB) quá 30 phút rồi quá 2 giờ (dừng ở 331k dòng `biconsi/deep2.txt`, có tờ kết cấu,
  "MẶT BẰNG HÚT KHÓI – BÙ KHÍ TẦNG 1..4, MÁI" ở x ≈ −1,27 triệu nhưng KHÔNG có nền kiến trúc ở đó). Không có xref; chữ tiêu đề nằm trong block.
  LISP nhanh `biconsi/tieude.lsp` (TEXT/MTEXT cấp ngoài) và `ins.lsp` (INSERT cấp ngoài) đều ra file RỖNG dù load xong (`ssget "_X" '((0 . …)(410 . "Model"))`
  trả nil?) — điều tra trước: thử `(ssget "_X")` không lọc, đếm theo mã 0; tìm block / vị trí tờ "MẶT BẰNG KIẾN TRÚC TẦNG ĐIỂN HÌNH"; rồi sửa `deep2.lsp`
  chỉ dump INSERT / đối tượng trong khung tờ đó (`ssget "_C"`), làm tầng điển hình trước. Hoặc hỏi người dùng xuất riêng tờ kiến trúc ra file nhỏ.
  11/12 người dùng CHỐT Hoàng Yến: "Tách WC, bỏ nhà ở" ⇒ 2 WC trái (x 1529500–1534500, y 260200–265000, mở cửa ra hành lang dưới) phải là
  khu WC riêng (bỏ vùng), hành lang dưới không gồm WC; nhà ở / nhà xe / mái che KHÔNG rải (đúng như bản đã gửi). DỪNG ở đây vì hạn mức tuần 95 %
  (reset 11/12 22:00). VIỆC TIẾP NGAY: soi `hoangyen/` bằng `python ct.py t1.pkl t1.json X 1528500 259500 1541000 266000 c1.png` (đã tạo c1.png) xem vì sao
  cửa WC không khép (cánh cửa / vách WC trên layer nào), thêm luật dưới cờ mới, chạy lại `nut18` (lệnh trong mục Hoàng Yến ở trên, cờ + WCL), xuất lại
  `ra_mb.py` + `ve.ps1`, gửi `hoangyen_vung_1112b.dxf` + ảnh, hồi quy karaoke r1/r2 + nhà phố.
  TIẾP: người dùng soát (a)(b)(c), trả lời các chỗ nghi; (b) Hoàng Gia cần train vách kính / cửa kính; (d) Biconsi như trên. Hạn mức tuần 90 % (reset 11/12 22:00).
  TIẾP (cũ): người dùng xem `hoanganh2_vung_1012c.dxf` + `vung_diem_nut.md`; (người dùng chốt 10/12: CHỈ rải karaoke, khu nhà nhân viên + phòng bơm + máy phát KHÔNG rải); đưa bộ logic vào plugin (VUNG_LOIVUNG).

  mã S1 chưa commit trên cây làm việc; Workflow `wf_34b9cf5a-97d`, xem Sổ mốc `PHIEN_LOIVUNG.md`).

## 05/12 16:15 (MÁY HP): mốc VUNG_LOIVUNG — bước 1 XONG, S1 dở vòng 3; DỪNG hạn mức (5 giờ 96 %, reset 18:50), hẹn 18:55 tự chạy tiếp
- Bước 1 đáp án: `12_KET_QUA/VUNG_LOIVUNG_05_12/dap_an/` (`dap_an.json` nguồn chuẩn; T1 3 vùng 124,49 m²; T2 3 vùng 123,89 m², B5B cách A;
  TH 17 vùng 562,40 m²); ảnh + câu hỏi B5B đã gửi người dùng (chưa trả lời; đang theo cách A).
- S1 (phân loại nét theo hình) CHƯA commit, nằm trên cây làm việc: `07_KIEN_TRUC/cad/NetHinh.cs` (mới), `NhanVung.cs`, `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`,
  `04_KIEM_THU/chay_thu.ps1` (E89 A–E), `01_TRI_THUC_VE/nhan_dang/phong_vung.md`. Vòng 2: chay_thu 313 ĐẠT / 5 LỖI, khung 5, 6 về như HEAD;
  loivungBC T1 8 vùng / T2 7 / TH 22 (16 phòng TH đúng m²; phần thừa thuộc S2–S4). Báo cáo `12_KET_QUA/VUNG_LOIVUNG_05_12/S1/bao_cao.md`, `kiem.md`.
- Kiểm độc lập vòng 2 còn 2 lỗi S1: hồi quy khung 7 tầng 2 (vùng 13,35 → 9,84 m², cắt ở x 855498, nghi `Kinh()` NetHinh.cs:137-181);
  khung 6 SPRINKLER 6069,33 → 6070,81 chưa định vị.
- TIẾP: CronCreate 18:55 resume Workflow `wf_34b9cf5a-97d` (args `{"tu":5,"lan":2}`, script ghi trong Sổ mốc `PHIEN_LOIVUNG.md`) ⇒ S1 vòng 3 → kiểm →
  commit S1 → S2…S5 → review → ca cũ. Phiên khác / mất script: làm S1 vòng 3 theo 2 lỗi trên rồi tiếp runbook.

## 05/12 ~10:45 (MÁY HP): mốc VUNG_LOIVUNG — kế hoạch DUYỆT, bước 0 XONG; bước 1 (đáp án + S1–S5) chạy sau reset 5 giờ 13:50 ở phiên nhánh mới
- Gốc lỗi + luật người dùng chốt 05/12: `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục LUẬT 05/12; điều tra `12_KET_QUA/VUNG_LOIVUNG_05_12/dieu_tra/` (không commit).
- Runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_LOIVUNG.md`: đáp án tham chiếu loivungBC (T1 ≈ 3, TH ≈ 17 vùng; NGHI B5B T2 hỏi kèm ảnh) → S1 phân loại nét theo hình (`07_KIEN_TRUC/cad/NetHinh.cs` mới) → S2 hatch + khép khe → S3 ngoài nhà / ban công / phòng kín → S4 thang + ô X → S5 mép thông thủy → review + ca cũ cập nhật số + ảnh.
- Luật hạn mức mới (05/12): 95 % dừng + lưu + push; ngữ cảnh 35–40 % compact / phiên nhánh; reset tự chạy (`CLAUDE.md` gốc).
- Cây làm việc vẫn có diff của phiên Tính PCCC (`05_NEN_TANG/cad/Lenh.cs`, `ui/*`, `build.bat`, bundle, `README.md`...): KHÔNG commit hộ.
- TIẾP: phiên nhánh (Opus 5.5 high) CronCreate sau 13:50 rồi chạy Workflow theo runbook; DỪNG hạn mức thì ghi file này + LICH_SU, commit, push, hẹn reset.

## 03/12 ~16:50 (MÁY HP, Antigravity): VUNG_TRUONGHOC_NHAPHO — P3 lượt 3 (L1 + L2) TẠM DỪNG ở `dll_l12` theo lời người dùng, đã xuất ảnh demo
TH = `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/` (sổ `SO_PHIEN.md`, nhật ký `dieu_phoi.md`, báo cáo `TH/P3_sua1/bao_cao.md`, bản vá `TH/P3_sua1/p3_l1l2_do_1650.patch`).
- P3 lượt 3 (13:28 → 16:50, Gemini 4 Carbon high): đã cài đặt gốc **L2** (`KhepDoiOCua` bước 1e) và **L1** (`DoiMepL1`, `TaoChanGopLamGon`, `MoRongTuongBaoOX`, `LamGonGoc` giữ khấc ≥ 0,3 m × > 1,2 m, đọc `Polyline2d` cửa sổ `*U87`), thêm ca `E89–E97` trong `chay_thu.ps1` và cập nhật `phong_vung.md`; đã gỡ hồi quy Khung 5 (`31/723,75`), Khung 7 (`115/2066,37`), lan can Karaoke, `KhoetOX` và hiệu năng `Polyline2d` nhà xưởng (`dll_l12` biên dịch sạch `CSC_OK`).
- Kết quả đo trên `dll_l12`: **nhà phố 2 tầng** (`np_goc_bak.dwg` & `TESTVUNGBCHAY.dwg`) khớp trọn các ô L1/L2 (`U1=13,13`, `U2=21,11`, `U4=9,85`, `U8=21,12`, `U9=21,46`, `U11=9,85`, `P15=2,50`, 6 vùng khớp cũ giữ nguyên; tổng 21 vùng trước khi lọc chọn vùng L3–L7 ở P5); **`truonghoc.dxf`** `37 vùng / 2293,94 m²` (2 phòng học `90,21`, `78,31` kín, `79,98` tách lỗ X); **Khung 6** `64 vùng / 4445,58 m²`; `thu_mcp` `11 DAT`.
- Tạm dừng lúc `16:50` theo lời người dùng ngay trước lượt chạy chốt `chay_thu.ps1` của `dll_l12`: 4 file P3 (`NhanVung.cs`, `Rai.cs`, `chay_thu.ps1`, `phong_vung.md`) giữ nguyên trên cây làm việc (CHƯA commit mã), sao lưu ở `TH/P3_sua1/p3_l1l2_do_1650.patch`; diff riêng của `20_Tinh_PCCC` + `vscode-usage` giữ nguyên không đụng.
- Bộ ảnh demo trước / sau đã xuất tại `TH/P3_sua1/anh_gui/` (`01`–`08`: `truonghoc`, `khung 6`, `nha pho` tầng 1 & lửng).
- TIẾP: (1) chạy lại `chay_thu.ps1` trên cây hiện tại (`dll_l12`, ~10 phút) → commit 4 file P3 (`CAD vung TH-NP P3-L1L2`); (2) người dùng chốt CỔNG ẢNH 1 + khôi phục `nha pho.dwg` từ `.bak`; (3) chạy chuỗi **P5** (`P5-L3` gộp L4 → `P5-L8` → `P5-L8B` → `P5-L5` → `P5-L6` → `P5-L7` → `P5-TH`) để hoàn tất **chọn vùng & tách/gộp vùng chuẩn** (đưa nhà phố từ 21 về đúng 14 vùng mẫu).

## 02/12 ~18:50 (MÁY HP): VUNG_TRUONGHOC_NHAPHO — P3 (a) (b) XONG `60b539b`, L1 L2 chưa; chuỗi chờ reset TUẦN 20:00 (tuần 88 %, 5 giờ 33 %)
TH = `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/` (sổ `SO_PHIEN.md`, nhật ký điều phối `dieu_phoi.md`).
- P3 lượt 2 (18:06 → 18:48, Opus high, `thnp-p3`): (a) khép ô cửa (nét cửa sổ + cung cánh cửa đi, hoặc nét hai mặt tường), (b) khe 10–30 mm theo tia từ
  mọi đầu nét; commit `60b539b` (chỉ `NhanVung.cs`, `chay_thu.ps1`, `phong_vung.md`). chay_thu 312 DAT / 2 LOI / 0 BO, thu_mcp 11 DAT. truonghoc 34 → 37
  vùng 2296,58 (đáp án DWG 35 / 2209,41); khung 6 63 → 64 vùng (kỳ vọng chay_thu đã đổi, chờ người dùng duyệt ở CỔNG ẢNH 1). Báo cáo
  `TH/P3_sua1/bao_cao.md`, ảnh `TH/P3_sua1/anh_gui/`.
- 2 LOI = ca `nha pho goc`, `nha pho: P.101`: file người dùng `07_CAD/04_KIEM_THU/file_cad_test/nha pho.dwg` bị LƯU LẠI 02/12 14:43:53 (424500 → 474934 B;
  P2 xác nhận không lưu; nghi AutoCAD của người dùng, PID 7124, lúc đóng). Mọi DLL trên bản mới ra 12 vùng 149,22; bản `.bak` 30/11 vẫn 21 vùng 260,36
  (bản chép `TH/P3_sua1/np_goc_bak.dwg`). CHỜ người dùng: khôi phục từ `.bak` (đề xuất, cất bản 14:43 vào TH trước) hay giữ bản mới.
- Cây làm việc có diff của phiên khác (Tính PCCC: `20_Tinh_PCCC/`, `05_NEN_TANG/cad/Lenh.cs`, `ui/BangChinh.cs`, `ui/KhoiDongUi.cs`, `build.bat`, `README.md`,
  bundle, `HUONG_DAN_SU_DUNG.md`): không commit hộ; P3 test trên cây đó (điều phối cho phép 18:06).
- TIẾP: 20:05 giờ hẹn của phiên điều phối nhắn P3 lượt 3 (L1 + L2). P3 xong ⇒ tuần ≥ 75 % nên sổ "BỎ P4" ⇒ CỔNG ẢNH 1 (`TH/P3_sua1/anh_gui/`) ⇒ P5-L3.
  Lượt giờ hẹn không mở được phiên mới: người dùng gõ "tiếp" (hoặc trả lời cổng ảnh) vào phiên điều phối thì chuỗi mở tiếp P5.

## 02/12 ~14:57 (MÁY HP): VUNG_TRUONGHOC_NHAPHO — P1, P2 XONG; P3 đang chạy; chuỗi chờ reset 5 giờ 18:00 (5 giờ 96 %, tuần 83 %)
- P1 XONG 14:51 (Opus xhigh): thiết kế `TH/P1_thiet_ke/thiet_ke.md`; runbook `02607b4` gộp P5-L4 vào P5-L3 ⇒ thứ tự P5: L3 (gộp L4) → L8 → L8B → L5
  → L6 → L7 → TH. 5 câu chốt của P1 chạy "theo đề xuất" (thiet_ke.md mục "Cần người dùng chốt"); người dùng muốn đổi thì gõ vào phiên điều phối.
- P2 XONG 14:46 (Sonnet low): baseline HEAD 7488e33 chay_thu 309 DAT / 0 LOI, thu_mcp 11 DAT; truonghoc 34 vùng 6042,37 m²; ảnh trước
  `TH/P2_baseline/anh_truoc/` (`INDEX.md`).
- P3 (Opus high, `thnp-p3`) mở 14:52, ĐANG CHẠY: sửa (a) nét ô cửa phủ khe + (b) chữ T 30 mm, đang chạy lại truonghoc / khung 6 / nhà phố; mã sửa dở
  CHƯA commit trong cây làm việc (phiên khác không commit hộ). Tới 98 % P3 tự ghi sổ "DỪNG — hạn mức".
- Phiên điều phối `thnp-dieuphoi` hẹn 18:05 nhắn P3 làm tiếp + báo người dùng. Tuần ≥ 75 % ⇒ cuối P3 ghi "BỎ P4", cổng ảnh 1 dùng `TH/P3_sua1/anh_gui/`.
- TIẾP: sau 18:05 người dùng gõ "tiếp" vào phiên điều phối MỘT lần (lượt do giờ hẹn đánh thức không được mở phiên mới); phiên điều phối đã đóng thì
  phiên mới đọc sổ + `dieu_phoi.md`, làm tiếp bước đang đứng. Tuần reset 20:00.

## 02/12 ~14:05 (MÁY HP): mốc sửa plugin VUNG_TRUONGHOC_NHAPHO — runbook gộp truonghoc + luật nhà phố L1–L8 (95abc48, 6d30528), ĐÃ DUYỆT 14:35, chuỗi chạy (chế độ OPUS)
- Runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md` (giữ tên file): P1 thiết kế (Opus xhigh) ∥ P2 baseline + ảnh trước (Sonnet low) → P3 sửa khép
  mặt truonghoc + L1 + L2 (Opus high) → P4 kiểm chéo (Opus high) → CỔNG ẢNH 1 → P5 mỗi luật một phiên L3 → L8 → L8B → L4 → L5 → L6 → L7 → TH (Opus high;
  L4, L6 medium) → P6 review + soát ảnh (Opus max) → (P7) → CỔNG ẢNH 2 → P8 đóng mốc (Sonnet medium). Phiên điều phối: Opus 5.5 max.
- Ca chay_thu lấy hình ở `12_KET_QUA/VUNG_MAU_NHAPHO/P3_ly_do/ly_do_vung.md`. Kỳ vọng đổi biết trước: nhà phố gốc 10,17 → 9,84 (L1); ô X lửng 19,68
  thành không vùng (L5); sảnh 2,5 không vùng + E46 (L6; hình E46 không có cửa cánh hành lang–sảnh ⇒ P1 chốt ca dương hay âm); P.giặt ≈ 3,87 (L8 a, d);
  E65, E80, E18, Karaoke 123 tầng 2 (L8 b: mọi hành lang gấp khúc tách đoạn, bước riêng P5-L8B).
- Cổng ảnh: khung 3–7 (4, 5 là Karaoke), TESTVUNGBCHAY / nhà phố, truonghoc có thể đổi ⇒ người dùng duyệt ảnh trước / sau sau P4 và sau P6.
- Lúc lập: 5 giờ 29 %, tuần 74 % (reset tuần 20:00 hôm nay). `get_usage` báo phiên desktop tự compact ở 97 % (env 40 % chưa có tác dụng) ⇒ phiên con
  tự dừng ở 40 % ngữ cảnh.
- 3 câu L8 người dùng đã chốt (5ed9b9a): chữ tên phòng tạo ranh vùng rải, mọi hành lang gấp khúc tách đoạn, diện tích gộp gian; runbook đã cập nhật.
  Ngưỡng nhánh nhô 1,5 m (L8 b) là đề xuất của Claude, chưa chốt.
- 14:35 người dùng "Chốt theo đề xuất": gộp review vòng 1 KHÔNG (tuần 79 %), ngoại lệ QUY TẮC SỐ 1 duyệt, S11 / N1 / N2 mốc sau. Phiên lập runbook
  (ngữ cảnh 36 %) giao điều phối cho phiên mới `thnp-dieuphoi` (Opus 5.5 max, ngữ cảnh sạch); phiên đó mở P1 ∥ P2 rồi chạy chuỗi, cổng ảnh hỏi người dùng
  trong phiên đó.
- TIẾP: chờ P1 ∥ P2; tiến độ ở sổ `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md` + `dieu_phoi.md`.

## 02/12 ~14:06 (MÁY HP): VUNG_MAU_NHAPHO ĐÓNG — P3 xong, luật L1–L8 trong phong_vung.md; luật hạn mức 98 %, compact 40 %
- Chốt: ô X không thang ⇒ không vùng (P13, P19, P21; plugin còn gộp sai P19 qua lan can sang ram); sảnh thang bộ lửng P15 không vùng, không gộp; ô X có
  thang ⇒ tầng cao nhất vùng ôm toàn bộ (U14); P9, P20 mặt tiền hở ⇒ ngoài nhà; gộp L1 + L2 vào mốc sửa truonghoc. Chi tiết: runbook
  `07_CAD/00_QUAN_LY_DU_AN/PHIEN_VUNG_MAU_NHAPHO.md` mục P3.
- Người dùng yêu cầu: hiểu lý do từng ô có / không vùng thành điều kiện plugin đọc được (dùng plugin tối đa, hạn chế AI).
- Luật mới (người dùng dặn 02/12; `CLAUDE.md` gốc QUY TẮC SỐ 1, `07_CAD/CLAUDE.md`, skill `tkpccc-chia-phien`, hai runbook): dừng ở 98 % cửa sổ 5 giờ
  (thay 90 %), reset thì tự chạy tiếp; ngữ cảnh 40 % (hoặc 400k) ⇒ compact. Máy HP đã đặt env `CLAUDE_AUTOCOMPACT_PCT_OVERRIDE=40` trong
  `~/.claude/settings.json` (máy ADMIN chưa đặt).
- P3 XONG 13:11 → 13:26 (Opus xhigh, commit 9bb92a7): bảng `12_KET_QUA/VUNG_MAU_NHAPHO/P3_ly_do/ly_do_vung.md` (14 vùng mẫu + 36 ô không vùng: lý do,
  dấu hiệu plugin đọc được, luật, plugin làm gì, cần sửa), ảnh mã ô `o_tang1.png`, `o_lung.png`; luật L1–L7 vào `nhan_dang/phong_vung.md` mục VÙNG MẪU
  NHÀ PHỐ (L1 mép theo mặt tường phía phòng, L2 ô cửa khép phía phòng, L3 gian phòng, L4 thiết bị bếp không là WC, L5 ô X / thang hở, L6 sảnh thang có
  cửa, L7 ngoài nhà); dòng trỏ L5 / L6 trong `nhan_dang/cua_thang_khu.md`.
- ĐÓNG 02/12 ~14:06: người dùng chốt hết — lô gia ngoài nhà (L7 (c)); bậc, chữ tên phòng, hành lang gấp khúc chia vùng rải, diện tích gộp gian (L8; b677cc1,
  5ed9b9a). Mốc sửa plugin: `VUNG_TRUONGHOC_NHAPHO` (runbook `PHIEN_TRUONGHOC.md` 95abc48, phiên `sua-vung-dieu-phoi`) chờ người dùng duyệt.
## 02/12 ~11:50 (MÁY HP): mốc VUNG_MAU_NHAPHO — đối chiếu vùng mẫu người dùng vẽ tay với vùng plugin, P1 + P2 XONG, CHỜ NGƯỜI DÙNG CHỐT 5 CÂU (chế độ OPUS)
- Người dùng gửi `07_CAD/04_KIEM_THU/file_cad_test/nha_pho_da_Ve_vung.dwg` (vùng mẫu = polyline layer 0 trắng): "xem và đối chiếu bạn sai gì,
  học được gì ... Sử dụng opus thay fable". Runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_VUNG_MAU_NHAPHO.md` (df06e4a), sổ + nhật ký điều phối
  `12_KET_QUA/VUNG_MAU_NHAPHO/`. `PHIEN_TRUONGHOC.md` đổi CHẾ ĐỘ MODEL: OPUS theo cùng lời dặn.
- P1 (Sonnet low) XONG 11:40: mẫu 14 vùng, plugin 21 (trùng hệt mốc 30/11): KHỚP 6, LỆCH MÉP 5, KHÁC 3 (U1/P1+P5, U5/P7 hụt 5,25 m²,
  U14/P18 hụt 2,72 m²), THỪA 6 (P9 7,64, P13 2,48, P15 2,5, P19 19,68, P20 11,13, P21 9,4), THIẾU 0. Bảng + ảnh `P1_du_lieu/`.
- P2 (Opus 5.5 xhigh) XONG 11:48, commit a34ccf6: gốc 14 chỗ = A 7 (mép theo mặt XA của tường ở ô cửa / tường kín / lòng hộp X: U2, U4, U8,
  U9 x2, U11; GIAN PHÒNG chưa áp cho mặt bằng thường: U1, U5 bếp mở), B 4 (thang hở U14 bị khoét, ô X lửng P13 / P19 / P21, sảnh thang lửng P15),
  C 2 (P9, P20 chưa rõ). Luật L1–L5 + ca dương / âm: `12_KET_QUA/VUNG_MAU_NHAPHO/P2_doi_chieu/doi_chieu.md`; bằng chứng
  `07_CAD/01_TRI_THUC_VE/mau/hoc-vung-mau-nha-pho.md`.
- TIẾP: người dùng chốt 5 câu (mặc định: ô X lửng không vùng; sảnh thang lửng không vùng riêng; thang hở < 50 % phòng thì ôm, không khoét;
  P9 / P20 mặt tiền = ngoài nhà, không vùng; gộp L1 + L2 với mốc sửa truonghoc) ⇒ ghi luật đã chốt vào `01_TRI_THUC_VE/nhan_dang/phong_vung.md`
  ⇒ mốc sửa plugin cấp 3 (khung `PHIEN_TRUONGHOC.md`, chế độ OPUS). Chuỗi dừng 12:00 ở cổng người dùng, 5 giờ 88 % (reset 13:00).

## 02/12 (MÁY HP): DUYỆT chia phiên theo model + chạy TỰ ĐỘNG một prompt; đóng gói skill `tkpccc-chia-phien`
- Người dùng duyệt 02/12: (1) chia phiên theo vai + model (`07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md`; review mốc Fable 5.2 high, chế độ OPUS
  Opus 5.5 max; `cad-review` đổi fable / high); (2) chỉ gõ MỘT prompt, phiên nhận làm phiên điều phối, tự mở phiên con đúng model + effort (mục 6);
  (3) đóng gói cho mọi task: skill `tkpccc-chia-phien` (`.claude/skills/tkpccc-chia-phien/`: `SKILL.md`, `luat_phien_con.md`, `mau_runbook.md`).
- Mốc truonghoc: runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md` (P1–P8) + sổ `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md`, CHƯA chạy.
  Quyết định riêng của mốc (gộp review vòng 1, ngoại lệ QUY TẮC SỐ 1 cho P1–P7, S11 / N1 / N2 để mốc sau) duyệt bằng prompt chạy ("Chốt theo đề xuất").
- 👤 Prompt chạy (chọn Fable 5.2 · high trong menu; nên dán sau reset tuần 20:00 02/12, lúc ghi tuần đang 63 %):
  `[Phiên điều phối · Fable 5.2 · high] Chốt theo đề xuất. Mốc truonghoc.dxf: chạy TỰ ĐỘNG theo 07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md mục 6, runbook 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (làm "Việc khi duyệt" trước): tự mở ngay phiên riêng cho từng bước (không cần thẻ hỏi) đúng model + effort, không hỏi tôi trừ cổng người dùng.`
- Chưa kiểm: chuỗi tự động chưa chạy thật; giới hạn app (phiên con model + effort ≤ phiên điều phối; lượt giờ hẹn không mở phiên mới ⇒ sau reset
  người dùng gõ "tiếp") đọc từ mô tả công cụ của app.

## 01/12 ~23:30 (MÁY ADMIN): truonghoc.dxf ĐÃ ĐIỀU TRA GỐC, CHƯA SỬA MÃ — người dùng: "không cần sửa. lưu tiến độ và history đi. lần sau tôi gọi rồi chạy thôi"
- **LẦN SAU (sửa 02/12, thay workflow):** chạy theo dòng 5: runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md`, chế độ TỰ ĐỘNG. Workflow
  `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/workflow_truonghoc.js` KHÔNG dùng nữa (BASE cũ; runbook thay). Nguyên nhân gốc, tiêu chí đạt, cách chạy lại công cụ: `TRUONGHOC_DXF.md`.
- **ĐÃ LÀM tối nay (để nhớ):** test truonghoc.dxf (34 vùng SAI, 6042,37 m²); điều tra GỐC bằng DLL gỡ lỗi (log khép khe `XA / GIU / CAUCUOI / MAT`), so với DWG cũ cùng tầng, mô hình raster `flood.py` / `leak.py`; soạn đáp án tham chiếu
  `truonghoc_01_12/dap_an_tham_chieu_dwg_t2.txt` + `DIEU_TRA_01_12.md` + workflow. GỐC: DXF đã nổ block (mất hộp cửa to), ô mở 4,1 m (cửa đôi + cửa sổ) hộp cửa chỉ phủ 24,4 % < 25 % ⇒ hai phòng học dính sân; khe chữ T 20 mm > dung sai 10 mm
  ⇒ lỗ X dính phòng 79,98; khe cửa ra ngoài 1,4 m phòng 78,31 bị `dauXuyen` loại ⇒ rò ra ngoài; 7 cầu 2,1 m cắt hành lang tây. Còn chưa rõ: cầu cắt hành lang tây, dải trong phòng 78,31, sảnh 135,50, 137,97.
- **TRẠNG THÁI CÂY:** KHÔNG đổi mã (HEAD mã vẫn `26ff9ad`); workflow `wf_74551ecc-080` chạy ~6 phút rồi dừng bằng TaskStop theo lời người dùng (agent 1 mới đọc + vẽ ảnh soi `truonghoc_01_12/sua1/anh/soi/`); cây sạch, không còn accoreconsole mồ côi.
- Việc dở của vòng 1 (kiểm lại cad-review + soát ảnh, `build.bat`, `thu_gui.ps1`, S11 / N1 / N2, chờ chốt C5...) và mục máy ADMIN / SECURELOAD ở dưới vẫn còn hiệu lực: **người dùng nhớ đặt SECURELOAD về "1" khi xong việc.**

## 01/12 ~21:45 (MÁY ADMIN, phiên mới): "tiếp tục làm báo cháy sửa 4/4. Xong rồi thì dừng task này tôi hỏi xíu nha" — SỬA 4/4 XONG (S8–S10), ĐÃ DỪNG THEO LỜI NGƯỜI DÙNG
- **TRẠNG THÁI:** commit `26ff9ad` (SanTamCap.cs +47 hàm `NoHanhLangBen`, Rai.cs +8, chay_thu.ps1 ca E82 + mốc khung 6, cua_thang_khu.md +8). Báo cáo
  `12_KET_QUA/NHAN_VUNG_30_11/sua_khung6/bao_cao.md`, ảnh trước / sau `sua_khung6/anh/`. Phiên chính chạy LẠI độc lập: chay_thu 308 DAT, 1 LOI, 0 BO (309 phép = 308 cũ + E82),
  thu_mcp 11 DAT, npm test 68 đạt. LOI DUY NHẤT: thời gian dựng phòng bản vẽ thật `test bao chay.dwg` 16,16 s (ngưỡng 15 s) — CÓ SẴN TỪ TRƯỚC sửa 4/4: chạy cả chay_thu trên mã cũ
  `2166310` cùng máy rảnh ra 307 DAT + đúng LOI này 16,22 s (agent đo riêng: mã cũ 13,8 s, mã mới 13,7–14,1 s). Máy ADMIN chậm hơn HP khoảng 1,3 lần (HP ≈ 12 s ở 5793370) nên ngưỡng 15 s
  cố định LOI ở máy ADMIN từ sau sửa 1/4–3/4: cần ngưỡng theo máy (người dùng quyết; KHÔNG sửa ngưỡng cho đạt). `kiem_lien_ket.py`: 1 LỖI CÓ SẴN (`CLAUDE.md:18` nhắc tên file chung
  `bao_cao.md` bị coi là đường dẫn chết), 31 cảnh báo cũ.
- **Đã sửa (khung 6, chỉ khi rải báo cháy):** S8 ô góc 4,1 / 4,9 / 4,9, S9 dải hành lang đông T2 73,6 (cả đoạn đầu bắc), S10 ô 33,62 giữa hai cột trước tam cấp ⇒ bỏ theo hành lang bên.
  Luật `NoHanhLangBen`: mặt không chữ tên, hẹp (rộng TB 2A/P ≤ 3,2 m), thông hành lang bên đã bỏ qua cạnh ảo ≥ 0,9 m ở ≥ 2 phía, hoặc là dải; chỉ chạy khi có hành lang bên (trong bộ test chỉ khung 6:
  44 nhà thử, khung 3 / 4 / 5 / 7, Karaoke, nhà phố không đổi). Khung 6 báo cháy 68 → 63 vùng, 4567,44 → 4446,32 m² (sprinkler 109 / 5994,01 không đổi). Ca âm E82 (phòng không chữ chỉ thông MỘT phía
  qua lỗ mở 1 m: giữ vùng). Agent PHẢN BIỆN mã dở 15:52 (bỏ cả sảnh T1 51,35 và góc 77,14): nay GIỮ vì rộng TB > 3,2 m và luật 26/11 (1) chưa chốt. N4 BÁC: KHO 8,36 đã đúng luật 23/11.
- **CHƯA LÀM (cố ý dừng; cùng gốc ở lõi dựng mặt `NhanVung.cs`, sửa sẽ đổi mốc nhiều bản vẽ):** S11 (39,25 và 36,13 lấn ra nét lam, cạnh xiên), N1 (dải tây 1,4 m T2 là lô gia ngoài kính, phải không vùng),
  N2 (mép đông T1 lệch 0,3 m ≈ 1 m² / phòng, không đổi số đầu báo). Đề nghị của agent (`sua_khung6/bao_cao.md` mục "Chưa làm"): nét lam (đoạn xiên ngắn lặp đều ngoài mặt tường, layer N_THAY*) không vào tập nét
  dựng mặt; tường kính không có nét mặt trong thì kẹp mép vùng về đường kính / trục cột. NGƯỜI DÙNG QUYẾT: sửa lõi (phải chạy lại chay_thu + soát ảnh mọi khung) hay sửa tay ở bước 1 vẽ vùng.
- **CHỜ NGƯỜI DÙNG CHỐT (mới; ảnh `sua_khung6/anh/`):** C5a góc 77,14 [633138,−169956,644288,−160656] đang GIỮ (góc hành lang bên + khoảng 6,5 x 6,2 m tường ba phía, 2 cửa lớp); C5b đầu bắc dải 73,6
  (y −160156 → −169000, kề phòng 78,31) đang BỎ cùng dải; sảnh T1 51,35 [576899,−167950,583399,−160050] đang GIỮ (mở 7,4 m hai đầu); N4 KHO 8,36 giữ (nếu KHO thật nằm gầm vế trên thì phải vẽ tường ngăn);
  N1 xác nhận dải tây là lô gia. Danh sách chờ chốt cũ (mục MÁY HP bên dưới) vẫn còn hiệu lực.
- **BỘ ẢNH XEM NHẬN DIỆN (người dùng 01/12 ~22:00: "show ra tất cả bằng ảnh tôi xem bạn nhận diện đúng không đã"):** `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12/` (`INDEX.md`, `index.html`,
  `anh/` 36 ảnh: khung 3–7, sprinkler khung 6, nhà phố, TESTVUNGBCHAY, P.M01, 44 hình thử, các điểm phóng to + 10 ảnh trước / sau của sửa 4/4; dựng bằng mã `26ff9ad`, chú thích kèm số liệu "KHÔNG vùng" lấy từ log máy).
  Chạy lại sau khi đổi mã: `sh xem_01_12/chay_het.sh` (≈ 3 phút, tự build DLL; máy không phải ổ F: thì đặt `ACAD_DIR`) rồi `python xem_01_12/ve_het.py` (≈ 15 s). Người dùng đang xem ảnh để chốt (đợi câu trả lời).
- **TEST `truonghoc.dxf` (người dùng 01/12 ~22:36: "hãy vẽ vùng trên đây cho tôi xem"; kết quả SAI; gốc ĐÃ điều tra 23:00–23:30, chưa sửa mã: xem `TRUONGHOC_DXF.md`):** `07_CAD/04_KIEM_THU/file_cad_test/truonghoc.dxf` (+ `truonghoc.dwg` người dùng lưu cùng lúc, tôi không đụng).
  File chỉ có MỘT tầng (≈ khung 6 tầng 2: cùng phòng 72,21 / 71,38 / 91,18 / 110,67 / 15,18 m²), KHÔNG phải bản xref của `hoc_bao_chay.dwg`: lớp sạch (`N-TUONG`, `N_THAY*`...), thêm ~4,5 nghìn đối tượng đồ đạc
  (`N-THIET BI`, `N_THIET BI`) + lớp `N-MANH`; INSUNITS = 1 (inch) nhưng hình mm (máy đoán đúng đơn vị). Máy ra 34 vùng, 6042,37 m² (bản DWG cũ cùng tầng: 35 vùng, 2209,41): SAI — sân trong 3349,49 m² dính luôn 2 phòng học
  dãy nam; lỗ thông tầng dấu X + 1 phòng học thành một vùng 689,95; sảnh + thang + hành lang thành vùng 135,50; hành lang trái 83,96 / 57,48 / 9,43 vẫn thành vùng (chỉ nhận 1 dải hành lang bên 73,6, không nhận sân trong);
  nghi 137,97 (hai nhóm bàn, chỉ có đoạn tường ngắn ở mép phải). Nét tường phía bắc hai phòng dính VẪN có (46 m nằm ngang trong 19,5 m) nên không phải thiếu tường: nghi cửa đôi / khe hở vượt ngưỡng khép, hoặc sân trong
  không nhận khi mặt dính phòng. ĐÃ ĐIỀU TRA (23:00–23:30, `TRUONGHOC_DXF.md` mục 3): ô mở 4,1 m cửa đôi + cửa sổ chỉ được hộp cửa phủ 24,4 % < 25 % nên không khép; khe chữ T 20 mm > dung sai 10 mm; khe cửa ra ngoài 1,4 m bị `dauXuyen` loại;
  7 cầu 2,1 m cắt hành lang tây; DXF đã nổ block mất hộp cửa to. Khi sửa xong đưa `truonghoc.dxf` vào chay_thu làm ca thật (workflow soạn sẵn đã giao việc này).
  Ảnh + kết quả: `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12/truonghoc/` (`anh/`, `th.kq.json`, `truonghoc_vung.dxf` / `.dwg`; bản sao cạnh file gốc: `file_cad_test/truonghoc_vung.dxf|dwg`). Chạy lại:
  `xem_01_12/dxf_sang_dwg.ps1` (DXF → DWG + phạm vi) rồi `chay_bo.sh` với spec `truonghoc/th.json` (hộp [212000,0,323500,125500]), `dump.ps1`, `ve2.py`.
- **CHƯA LÀM của vòng 1:** kiểm lại cad-review + soát ảnh lại (người dùng dặn dừng sau sửa 4/4), `07_CAD\build.bat`, `thu_gui.ps1`, gửi ảnh `soat2/anh_gui/` cho người dùng chốt. Khi người dùng bảo "tiếp": lời giao việc
  `pKiem`, `pSoat` ở `12_KET_QUA/NHAN_VUNG_30_11/hp_01_12/workflow3.js` (đổi `GOC` và đường dẫn máy; thêm `26ff9ad` vào danh sách "ĐÃ XONG"); đề nghị cắt gọn còn nguyên: MỘT review effort high thay kiểm lại max + soát ảnh.
- Máy ADMIN: AutoCAD `F:\Autodesk\AutoCAD 2021` (đặt `$env:ACAD_DIR` trong CÙNG lệnh khi chạy chay_thu / thu_mcp); SECURELOAD đang = 0 (người dùng đặt từ trước, Claude không đổi được): **XONG VIỆC PHẢI TRẢ VỀ "1"** (nhắc người dùng).
- Việc đã làm lúc mở phiên: áp lại phần dở từ stash (nay đã XOÁ stash; bản vá còn `sua_khung6/sua4_do_1552.patch`); gỡ lệnh "PHẦN 4/4 dừng ngay" trong `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/CHOT_NGUOI_DUNG.md`;
  sửa công cụ `sua_khung6/{build,chay,dump}.ps1, chay44.sh, chay_bo.sh, dump_bo.sh` tự nhận máy (ACAD_DIR, ổ F:, gốc repo theo thư mục script): chạy được cả trên máy HP.
- Workflow `wf_484883b9-06e` (XONG; script `C:\Users\ADMIN\.claude\projects\c--Users-ADMIN-OneDrive-1-Claude-1-TKPCCC\e489f0fd-9594-4fb0-b925-8691255619bd\workflows\scripts\bao-chay-sua-4-4-admin-wf_484883b9-06e.js`, có lời giao việc 4/4):
  MỘT agent cad-lap-trinh (Opus, effort high), 29 phút, 86 lần gọi công cụ (các lượt sửa 1–3: 30–40 phút, 170–275 lần).

## 01/12 09:15 (MÁY HP, phiên mới): "tiếp tục làm báo cháy" — WORKFLOW 3 — DỪNG 15:52 SAU SỬA 3/4 THEO LỜI NGƯỜI DÙNG
- **CẬP NHẬT 01/12 tối (máy ADMIN):** sửa 4/4 đã xong phần S8–S10 (`26ff9ad`); các dòng "Sửa 4/4 (khung 6) DỞ", "CHƯA LÀM của vòng 1: sửa 4/4" và "LÀM TIẾP (1)(2)(3)" bên dưới đã CŨ — xem mục MÁY ADMIN ngay trên.
- **TRẠNG THÁI 15:52:** người dùng dặn "chạy xong sửa 3/4 hoặc 4/4 thì ngưng lại, lưu history và tiến độ" ⇒ đã dừng workflow (task whbk3zapn) ngay khi
  sửa 3/4 xong. Cây sạch = `5793370`: chay_thu 308 DAT, 0 LOI, 0 BO, TAT CA DAT; thu_mcp 11 DAT; bản vẽ thật dựng phòng ≈ 12 s. CHƯA build.bat, thu_gui.
  - Sửa 1/4 `09bbbef` (mục review 1–7, 9, 10, 12–14; báo cáo `12_KET_QUA/NHAN_VUNG_30_11/sua/bao_cao.md`).
  - Sửa 2/4 `8cc87c7` (S1, S2, S5: hành lang chữ L / vòng chữ O / chữ thập một vùng; `sua_hanh_lang/bao_cao.md`).
  - Sửa 3/4 `5793370` (S3, S4, S6: giếng thang máy X trong cabin, buồng thang 2 vế bỏ cả buồng, WC căn TM-10 tách; bác phòng rác 5,69 + N5; `sua_khung7/bao_cao.md`).
  - Mốc mới: Karaoke T2 16 → 14 vùng, T1+T2 30 → 26 (hành lang 116,83); E18 28,8; E74 41,49 + 3,36; khung 6 68 vùng 4567,44 (sprinkler 109 vùng 5994,01);
    khung 7 124 → 115 vùng 2077,99 m².
  - **Sửa 4/4 (khung 6) DỞ 15 phút (15:37–15:52), CHƯA biên dịch / chưa test:** cất ở `git stash` "sua 4/4 khung 6 do ..." + bản vá
    `12_KET_QUA/NHAN_VUNG_30_11/sua_khung6/sua4_do_1552.patch` (SanTamCap.cs +45, Rai.cs +8).
- **CHƯA LÀM của vòng 1:** sửa 4/4 (S8–S11, N1, N2, N4), kiểm lại (review) + soát ảnh lại, build.bat, thu_gui, gửi ảnh người dùng chốt.
- **NGƯỜI DÙNG HỎI 15:2x "sao chạy lâu, tốn token, có hiệu quả không"** — đã trả lời: mỗi agent sửa 30–40 phút, 170–275 lần gọi công cụ, mỗi lần đọc
  lại ngữ cảnh ~250k token (file mã lớn: NhanVung.cs 301 KB, Rai.cs 204 KB, chay_thu.ps1 295 KB) ⇒ 27–67 triệu token đọc cache / agent; ~45 % token đến
  15:16 mất vì sửa 2/4 chạy 3 lần (Claude Code thoát 10:27, hết hạn mức 11:13). ĐỀ NGHỊ CẮT GỌN (CHỜ người dùng đồng ý): sửa 4/4 chỉ S8–S10 (mép 0,3–0,5 m
  N1, N2, N4, S11 để người dùng sửa tay ở bước 1 vẽ vùng); một review effort high (chay_thu + ảnh chỗ vừa sửa) thay kiểm lại max + soát ảnh; agent đọc file lớn theo đoạn.
- **LÀM TIẾP (khi người dùng bảo):** (1) XOÁ mục "01/12 ~15:20 ... PHẦN 4/4 DỪNG NGAY" trong `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/CHOT_NGUOI_DUNG.md`
  (không thì agent 4/4 tự dừng); (2) sửa `pSua4` / `pKiem` / `pSoat` trong `12_KET_QUA/NHAN_VUNG_30_11/hp_01_12/workflow3.js` theo cách người dùng chọn
  (không sửa CHUNG / pSua1–3 để giữ cache); báo agent 4/4 có phần dở trong stash / bản vá; (3) cùng phiên `830d4623`: resume `wf_f1ab48f0-1ea` (1/4–3/4 lấy cache);
  phiên khác: bỏ 3 lời gọi sửa đầu trong script (lấy kết quả từ 3 bao_cao.md) rồi chạy.
- CHỜ NGƯỜI DÙNG CHỐT (gom từ 3 lượt sửa, ảnh ở `sua/anh/`, `sua_hanh_lang/anh/`, `sua_khung7/anh/`): sprinkler có bỏ hành lang bên + thang hở (QCVN 10:2025
  1.5.11); sân trong vs lỗ thông tầng quên X (cần dấu hiệu lộ thiên?); phòng có tên chỉ có lavabo (PHÒNG Y TẾ 39,4) giữ vùng như bếp?; bếp + WC chung mặt
  (giữ vùng, in `wc_hinh_nghi`); GIAN PHÒNG có thắng 28/11 (4) / 26/11 (1) / 27/11 mục 6 không (C1 ô 14,58 → 120,60; C2 sảnh thông hành lang); phòng nhỏ
  kín không chữ trong căn (WC TM-10, 3,24 / 3,36) có coi là WC; phòng rác 5,69 (nét chân thùng trên layer tường: đổi layer hay thêm luật); kho kín không cửa
  có hình chéo ≥ 40 % bị bỏ; hộp gen < 0,2 m² không khoét (hạ ngưỡng?); tiền phòng căn khung 7 T2 [858398..862598] còn hụt dải 0,6 m (chưa sửa).
- Nhận từ máy ADMIN: workflow2 `wf_f87e45d4-c09` xong D, E1, E2, review max (`12_KET_QUA/NHAN_VUNG_30_11/review/bao_cao.md`: 2 CHẶN, 6 NÊN SỬA,
  6 GHI CHÚ) ∥ soát ảnh (`soat/bao_cao.md`: 11 SAI LUẬT S1–S11, 6 NGHI, 5 chờ chốt C1–C5). Bước SỬA vòng 1 bị ngắt ~04:13: không báo cáo, chưa commit,
  phần dở nằm trong cây (SanTamCap.cs, Rai.cs; chưa biên dịch được vì `nhanThem.ChuBep` chưa có).
- **SECURELOAD MÁY ADMIN VẪN = 0** (workflow2 chưa trả về 1): lần tới mở máy ADMIN phải đặt lại "1". Máy HP SECURELOAD = 0 sẵn (không đổi).
- Máy HP: AutoCAD ở `C:\Program Files\Autodesk\AutoCAD 2021` (mặc định của chay_thu). Script bản HP: `12_KET_QUA/NHAN_VUNG_30_11/hp_01_12/`
  (build.ps1, chay.ps1, soat_cong_cu/), script workflow chép ở `hp_01_12/workflow3.js`.
- Workflow 3: sửa vòng 1 chia 4 agent TUẦN TỰ — (1) mục review, làm tiếp phần dở (`sua/`); (2) hành lang chia ở chỗ không tường / cửa S1, S2, S5
  (`sua_hanh_lang/`); (3) khung 7 giếng thang máy X, chiếu nghỉ, phòng rác, căn 26,88 bao WC S3, S4, S6 (`sua_khung7/`); (4) khung 6 hành lang bên,
  mép lam S8–S11 (`sua_khung6/`) → cad-review max kiểm lại (`kiem_lai/`) ∥ soát ảnh lại + ảnh gửi người dùng (`soat2/`, `soat2/anh_gui/`) → còn lỗi thì
  sửa vòng 2, 3. Chờ chốt (C1, C2, review 11: GIAN PHÒNG ngược luật 26/11 (1), 27/11 mục 6, 28/11 (4)) giữ hành vi, gom hỏi người dùng.
- **NGƯỜI DÙNG 10:20: "vòng 1 xong thì dừng lại và ghi tiến độ và history"** ⇒ script chỉ chạy VÒNG 1 (`n <= 1`), xong thì phiên chính ghi file này + LICH_SU,
  commit, push, báo người dùng; KHÔNG tự chạy vòng 2 (mục cùng tên trong `admin_30_11/CHOT_NGUOI_DUNG.md` dặn agent vòng 2 dừng ngay).
- Diễn biến run `wf_f1ab48f0-1ea`: 09:56 sửa 1/4 XONG (09bbbef: sân trong đếm cửa theo hộp, thang hở phải hở ra hành lang bên, tam cấp phải hở ra ngoài,
  chậu bếp giữ vùng, rai_phong tự chặn hai bước `buoc`, lọc WC + sân / tam cấp cho sprinkler; E69 sửa, E69s E70s E73s E75–E79; khung 6 sprinkler 119 → 109
  vùng 5986,96; chay_thu máy HP 295 DAT, thu_mcp 11 DAT; báo cáo `sua/bao_cao.md`). Sửa 2/4 (hành lang) bị ngắt HAI lần: ~10:27 tiến trình Claude Code
  thoát; ~11:13 hết hạn mức 5 giờ (reset 14:10). Phần dở CHƯA commit trong cây (MiengPhong.cs +229, NhanVung.cs +77, Rai.cs, chay_thu.ps1 +44 ca E80,
  phong_vung.md, cua_thang_khu.md, README.md; Karaoke T1 hành lang 116,83, T2 106,02 đã đúng ở DLL thử `sua_hanh_lang/dll2`); file làm việc `sua_hanh_lang/`.
- 14:2x nối lại (cùng run, sửa 1/4 lấy cache, sửa 2/4 làm tiếp từ diff). Lệnh nối lại cùng phiên (scriptPath phải nằm trong repo):
  `Workflow({scriptPath: "c:\Users\HP\OneDrive\1_Claude\1_TKPCCC\12_KET_QUA\NHAN_VUNG_30_11\hp_01_12\workflow3.js", resumeFromRunId: "wf_f1ab48f0-1ea"})`;
  phiên khác đọc `git log` + các `bao_cao.md`, sửa `hp_01_12/workflow3.js` bỏ bước đã xong rồi chạy. Lịch kiểm 2 giờ :47 chỉ sống trong phiên `830d4623`.
- Song song (cùng máy HP): phiên desktop `c8b026f8` chạy dự án con Tính toán PCCC (worktree `07_CAD/.claude/worktrees/tinh-toan-pccc`, ghi file mới vào
  `01_TRI_THUC/` gốc, chạy accoreconsole): hai bên không đụng file của nhau; phép đo thời gian bản vẽ thật có thể chậm khi hai bên cùng chạy.
- Xong: phiên chính `07_CAD\build.bat`, `thu_gui.ps1` (khi không mở AutoCAD; D đổi giao diện mà chưa thử), gửi ảnh `soat2/anh_gui/` cho người dùng chốt, LICH_SU, commit, push.

## 30/11 23:20 (MÁY ADMIN, PHIÊN MỚI sau khi người dùng đổi tài khoản): "làm tiếp báo cháy đang dở" — WORKFLOW 2 ĐANG CHẠY (từ 01/12 ~00:20)
- **01/12 02:39 TRẠNG THÁI:** D XONG (1ae79fb, chay_thu 278 DAT), E1 XONG (c84fca1, chay_thu 282 DAT; khung 6 68 vùng / 4560,39 m²), E2 hỏng 429
  lúc bắt đầu (chưa sửa gì). Qua giờ reset ⇒ nối lại `Workflow({scriptPath: "c:\Users\ADMIN\OneDrive\1_Claude\1_TKPCCC\12_KET_QUA\NHAN_VUNG_30_11\admin_30_11\workflow2.js", resumeFromRunId: "wf_f87e45d4-c09"})`
  (D, E1 lấy cache). Lịch kiểm mỗi 2 giờ (chỉ sống trong phiên này) tự nối lại sau mỗi lần 429. Báo cáo `lap_trinh_D|E1/bao_cao.md`; điểm chờ chốt: D 4, E1 5 (journal + báo cáo).
- Phiên chính quyết theo luật (02:45, ghi `CHOT_NGUOI_DUNG.md`): sân lộ thiên + tam cấp ngoài trời KHÔNG vùng cho cả báo cháy lẫn sprinkler (ngoài trời);
  hành lang bên + thang hở với sprinkler giữ như cũ, đưa người dùng chốt (QCVN 10:2025 1.5.11 miễn cả hai hệ). Bước sửa làm.
- **01/12 ~00:10 NGƯỜI DÙNG:** "cho claude mọi quyền ... không cần hỏi tôi"; "chạy 1 lần. Tôi sẽ chốt"; câu C ĐÃ CHỐT: tiền phòng WC 2,52 m² không phải
  phòng riêng ("gian phòng ... phải có tường hoặc vách hoặc cửa đi qua, còn vị trí đó có gì? không có gì cả. Gộp lại vùng cho tôi"), ghi vào tri thức +
  skill + plugin; hỏi thêm: vùng phòng 2 căn TM-21 có bao hết phòng 2 không (sai thì phản biện); muốn có QUY TRÌNH + test đủ một vòng rồi mới báo.
  Nguyên văn + cách hiểu ở `admin_30_11/CHOT_NGUOI_DUNG.md` mục "CÂU TRẢ LỜI MỚI"; script đã sửa (E2 mục 5, 5b; review / soát phản biện; tối đa 3 vòng sửa).
- **SECURELOAD = 0 lúc ~00:15 01/12** (Claude đặt, người dùng cho toàn quyền); thử NETLOAD: `lap_trinh_D/thu_d.ps1` 8 DAT, thu_mcp TAT CA DAT.
  XONG hoặc DỪNG PHẢI TRẢ VỀ "1".
- Bị ngắt giữa chừng: cùng phiên thì resume run id của workflow2 (`Workflow({scriptPath, resumeFromRunId})`); phiên khác thì đọc `git log` + các
  bao_cao.md, sửa `workflow2.js` để bước đã xong lấy kết quả từ báo cáo (như đã làm với B, C), chạy tiếp phần còn lại.
- Phiên mới không resume được `wf_653cb7c0-902` (chỉ cùng phiên). B, C lấy NGUYÊN VĂN kết quả từ journal
  `C:\Users\ADMIN\.claude-fp\projects\c--Users-ADMIN-OneDrive-1-Claude-1-TKPCCC\8421eedf-8ca2-49d6-8652-98db5007706b\subagents\workflows\wf_653cb7c0-902\journal.jsonl`
  chép vào script mới `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/workflow2.js` (B, C KHÔNG chạy lại). Chạy khô với agent giả: 7 lời giao việc dựng đủ.
- workflow2: D làm tiếp từ git diff (lời giao việc có trạng thái D cũ đọc từ transcript agent D) → E1 khung 6 (tam cấp, hành lang bên + thang hở +
  phòng gầm thang, sân trong tự nhận) → E2 khung 7 (tách WC vẽ hở 4 căn, TM-04, phòng trái TM-03, ảnh trước / sau cho người dùng chốt)
  → cad-review max ∥ soát ảnh → sửa → kiểm lại (≤ 2 vòng). D, E1, E2 chưa xong hoặc chưa TAT CA DAT thì workflow dừng để phiên chính xem.
  Báo cáo `12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_D|lap_trinh_E1|lap_trinh_E2|review|soat|sua|kiem_lai/bao_cao.md`.
- Lời người dùng đã chốt (nguyên văn 20:50 + 22:05) gom ở `admin_30_11/CHOT_NGUOI_DUNG.md`: mọi agent đọc lúc bắt đầu và trước khi commit;
  câu trả lời mới (vd câu C) phiên chính ghi vào mục cuối file đó, agent sau tự làm theo.
- Trạng thái D lúc dừng 21:15: mã đủ 4 việc trong cây (= `lap_trinh_D/d_do_2116.patch`), 8 phép kiểm D đạt riêng (dll2); chay_thu đủ lần 1 (trước khi
  siết ngưỡng khép khe vách 3 → 1,5 m) có LOI Ca 15, E41, E46, bản vẽ thật 16,1 s, khung 5 (31 thay 33 vùng), khung 6 (8323,28), khung 7; chưa chạy lại.
- **23:20 BỊ CHẶN:** bộ phân loại chế độ tự động của Claude Code KHÔNG cho Claude đổi SECURELOAD (thiết lập an ninh), dù mục dưới ghi người dùng
  đã cho. SECURELOAD đang = 1 ⇒ accoreconsole từ chối NETLOAD, mọi phép kiểm hỏng. Chờ người dùng tự đặt 0 (PowerShell:
  `Set-ItemProperty -LiteralPath 'HKCU:\Software\Autodesk\AutoCAD\R24.0\ACAD-4101:409\Profiles\<<Unnamed Profile>>\Variables' -Name SECURELOAD -Value '0' -Type String`)
  hoặc cho phép rõ trong chat. Có = 0 thì phiên chính chạy `Workflow({scriptPath: "c:\Users\ADMIN\OneDrive\1_Claude\1_TKPCCC\12_KET_QUA\NHAN_VUNG_30_11\admin_30_11\workflow2.js"})`.
- Đã trả lời người dùng (23:20): hành lang bên (luật 23/11 `cua_thang_khu.md` + QCVN 10:2025 mục 1.5.11); câu C nói lại + ảnh làm lại
  `admin_30_11/cauC_tien_phong_wc.png` (đề xuất: ô mở thông sang phòng thì gộp vào phòng đó, như luật 27/11 "AI vẽ vùng" mục 5; kín cửa 4 phía thì vùng riêng).
- Xong workflow: phiên chính `07_CAD\build.bat` (ACAD_DIR), gửi ảnh E1 / E2 cho người dùng chốt, LICH_SU, commit, push, SECURELOAD về 1.

## 30/11 tối (MÁY ADMIN, từ 19:15): CHẠY TIẾP BÁO CHÁY — WORKFLOW MỚI (workflow HP `wf_9d5b3803-174` không resume được ở máy khác) — DỪNG 21:16 GIỮA BƯỚC D
- **21:16 DỪNG NGAY theo lời người dùng** ("dừng ngay và lưu vào history"): workflow dừng giữa bước D (task wirow72a0). SECURELOAD ĐÃ TRẢ VỀ 1.
- **Trạng thái D:** chưa commit. 15 file sửa vẫn nằm trong cây làm việc; bản sao `12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_D/d_do_2116.patch`.
  KHÔNG commit, KHÔNG build.bat từ cây này trước khi D làm xong.
- **LÀM TIẾP** (người dùng gõ "chạy tiếp báo cháy"):
  1. Đặt SECURELOAD tạm 0 (người dùng đã cho cho việc này; trả về 1 khi dừng hoặc xong).
  2. Cùng phiên này: resume `wf_653cb7c0-902` bằng đúng args trong `admin_30_11/workflow_args_that.json`. B, C lấy cache; D chạy lại và tự làm tiếp từ git diff.
  3. Phiên khác: sửa `admin_30_11/workflow.js` để B, C lấy kết quả từ `lap_trinh_B|C/bao_cao.md` (không chạy lại), rồi chạy D → review ∥ soát → sửa → kiểm lại.
- **~21:30 NGƯỜI DÙNG TRẢ LỜI (chưa giao agent; người dùng đổi tài khoản nên dừng):**
  - (3) Dải 0,6 m khung 6 là BẬC TAM CẤP (chấm tròn + mũi tên = ký hiệu bậc thang; nằm ngoài nhà) ⇒ KHÔNG vùng (ngoài trời).
    Hành lang bên và thang hở của hành lang bên cũng KHÔNG vùng. Đây chính là ca 23/11 trong `cua_thang_khu.md`
    ("buồng thang hở dính hành lang bên + KHO 10,57 dưới gầm thang", ghi CHƯA LÀM): KHO là vùng riêng; thang + chiếu nghỉ + hành lang bên + tam cấp bỏ.
  - (A) Sân trong giữa mặt bằng khung 6 tầng 2 (ảnh `lap_trinh_C/r7/anh/a_san_1.png`, đúng là sân giữa): BỎ, không rải. Người dùng quên đánh X và ghi chữ sân,
    nên plugin phải tự nhận. Hành lang quanh sân là hành lang bên, thang của chúng là thang hở: KHÔNG vùng.
  - (B) 4 căn khung 7 tầng 1 vách WC hở: TÁCH WC ra (WC không vùng, không đầu báo / đầu phun). Làm xong gửi ảnh trước / sau để người dùng chốt.
    Ảnh khoanh vị trí `admin_30_11/cauB_khung7_tang1.png`: 1–4 đỏ; 5 = TM-04 mất vùng; 6 = phòng trên-trái TM-03 nghi mất vùng (cùng lỗi).
  - (C) Tiền phòng WC 2,52 m²: người dùng VẪN CHƯA HIỂU, cần khoanh + nói cụ thể. Ảnh đã làm, chưa gửi, chưa soát: `admin_30_11/cauC_tien_phong_wc.png`.
    - TM-03: tiền phòng thông ra phòng khách.
    - TM-21: tiền phòng nằm giữa 2 phòng + WC.
    - Đề xuất: thông ra phòng khách không qua cửa ⇒ gộp vào phòng khách; kín cửa bốn phía ⇒ vùng riêng. CHỜ người dùng chốt.
  - Người dùng hỏi "có hiểu hành lang bên không": CHƯA trả lời. Trả lời theo luật 23/11 `cua_thang_khu.md`:
    hành lang chỉ có phòng một phía, phía kia là cột + lan can mở ra sân / ngoài nhà; plugin `HanhLangBen`, `bo_hanh_lang_ben`.
  - KẾ HOẠCH: giữ prompt D (D làm tiếp từ diff). Thêm bước E (cad-lap-trinh high) sau D: tam cấp + thang hở / KHO, sân trong + hành lang bên quanh sân, tách WC (B).
    Review ∥ soát nhận thêm các câu đã chốt này; chỉ còn C chờ. Script workflow CHƯA sửa phần E.
- Người dùng gõ "tiếp tục làm báo cháy" trên máy ADMIN. OneDrive kéo về đủ commit HP (HEAD f57f267 = GitHub main), thêm b3e1461 (dưới).
- Máy ADMIN: AutoCAD 2021 ở `F:\Autodesk\AutoCAD 2021` ⇒ build / test phải đặt `$env:ACAD_DIR='F:\Autodesk\AutoCAD 2021'`.
  SECURELOAD máy này = 1 làm accoreconsole từ chối NETLOAD (mọi phép kiểm LOI); người dùng cho TẠM = 0 (registry
  `HKCU\Software\Autodesk\AutoCAD\R24.0\ACAD-4101:409\Profiles\<<Unnamed Profile>>\Variables`, giá trị String). **XONG VIỆC PHẢI TRẢ VỀ "1"** (phiên nào làm tiếp cũng kiểm).
- b3e1461: `chay_thu.ps1` biến `$DL` → `$GOC_DL` (`$dl` dòng ~711 ghi đè vì PowerShell không phân biệt hoa thường; từ d853751, 5 ca bản vẽ thật bị BO im lặng).
  Baseline b3e1461 máy này (chạy dở, phiên bị ngắt sau ca Karaoke T1+T2): 237 DAT, 2 LOI do B dở — E50 (luật (e) gộp qua khe có cửa 2 cánh: 22,8 thay 7,8 + 15)
  và Karaoke T1+T2 (`m2=122.08 bo_duoi_lo=61.63`, kỳ vọng 122,22 / 61,7x); khung 5/6/7, TESTVUNGBCHAY, nhà phố chưa chạy tới. thu_mcp 11 DAT.
- Workflow `wf_653cb7c0-902` chạy từ 19:17 (script chép ở `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/workflow.js` + `workflow_args.json`): B làm tiếp từ mục 4 + 2 LOI trên → C WC khung 5–7 (`block_long_wc/bao_cao.md`)
  → cad-review max ∥ soát ảnh → sửa → kiểm lại (tối đa 2 vòng). Báo cáo `12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_B|lap_trinh_C|review|soat|sua|kiem_lai/bao_cao.md`;
  agent commit cục bộ, không sửa file này. Bị ngắt: cùng phiên thì resume workflow; phiên khác thì đọc `git log` + các bao_cao.md, chạy lại workflow.js
  bỏ các bước đã có báo cáo xong. Xong: phiên chính `07_CAD\build.bat` (ACAD_DIR; AutoCAD người dùng đang mở thì DLL đổi tên), LICH_SU, push, trả SECURELOAD = 1, báo người dùng.
- 20:00 B XONG, commit 22b826c: E50 về 7,8 + 15 (cauCua cộng cả 2 cánh); hết treo khung 5/6/7 (EXPLODE "" thừa trong chay_thu); hốc chỉ gộp vào phòng, không vào hành lang;
  thang 2 vế / thang xoay / giếng X đạt; E57–E60; luật `phong_vung.md` mục "Phòng không vuông vức". chay_thu 266 DAT, thu_mcp 11 DAT, 44 nhà 27 → 41/44.
  Mốc đổi: Karaoke T1+T2 122,08 / 61,6x (chừa mũi bậc thang xoắn); khung 6 8360,22 (74 vùng); khung 7 1440,46 (79 vùng); nhà phố 22 → 21 (P.M01 một vùng 26,77, luật 7b);
  TESTVUNGBCHAY lửng 11 → 10, 2 tầng 22 → 21, sprinkler 29 → 28. CHỜ NGƯỜI DÙNG: hành lang L/U/Z một vùng còn chữ T hai vùng (A: luôn một vùng, B: mỗi đoạn một vùng);
  vách lửng hở 1 m (một vùng ôm vách hay tách); dải 0,6 x 3,8 m khung 6 vào sảnh thang (ngưỡng hốc 0,6 m). Báo cáo `lap_trinh_B/bao_cao.md`.
- 20:09 C hỏng vì hết hạn mức (429, reset ~20:50), chưa sửa mã. 20:25 người dùng bảo chạy tiếp: resume `wf_653cb7c0-902` (B lấy cache, C chạy lại).
- 20:52 C XONG, commit 11ad019: mặt nuốt WC có tên căn / phòng không bỏ cả mặt, dựng lại bằng vách hai nét; LamGon giữ gốc; chữ VNI; trụ tay vịn thang xoắn không là lavabo;
  E61–E64. chay_thu 270 DAT, thu_mcp 11 DAT. Mốc: khung 7 79 → 117 vùng, 1440,46 → 2060,81 m²; khung 6 bo_wc_hinh 6 → 4 (74 vùng, 8360,22 không đổi). Báo cáo `lap_trinh_C/bao_cao.md`.
  C CHỜ NGƯỜI DÙNG: (A) sân trong khung 6 tầng 2 đang một vùng 3352,52 m² (ảnh `lap_trinh_C/r7/anh/a_san_1.png`): bỏ hay giữ + cảnh báo;
  (B) 4 căn khung 7 tầng 1 vách WC không khép: giữ vùng cả căn (bao WC, đang làm) hay bỏ cả căn; (C) tiền phòng WC 2,52 m² (TM-03, TM-21) vùng riêng hay gộp phòng kề.
  C chưa làm: giếng thang máy tầng 2 khung 7 X trong cabin layer thường vẫn có vùng 6,81; chiếu nghỉ có vùng; phòng rác 5,69 bị nét chân thùng cắt; căn TM-04 mất vùng.
- 20:50 NGƯỜI DÙNG CHỐT 3 câu của B (nguyên văn trong script workflow, promptD):
  (1) Hành lang mọi hình (L / U / Z / T) MỘT vùng; chỉ chia khi có vách / tường hoặc cửa (cửa đi, cửa trượt) cắt ngang hành lang.
  (2) Vách lửng hở 1 m: VÙNG BÁO CHÁY tách HAI vùng; TÍNH DIỆN TÍCH thì MỘT vùng → thêm lệnh "Diện tích phòng" vào phân hệ Tiện ích.
  (3) Chưa hiểu câu dải 0,6 x 3,8 m khung 6: đã gửi ảnh giải thích `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/cau3_khung6_hoc.png`, CHỜ trả lời (giữ mã).
  (4) Plugin rải HAI bước: nhận vùng, vẽ PCCC_VUNG rồi DỪNG chờ người dùng xác nhận / sửa tay, rồi mới rải báo cháy / sprinkler (PCCC_RAI, nút BỐ TRÍ, Bot chat).
- 20:55 dừng workflow lúc review ∥ soát vừa chạy 3 phút (thư mục dở đổi tên `review_ngat_20h55`), chèn bước D (cad-lap-trinh high: 4 việc trên) TRƯỚC review để review
  một lần cho B + C + D; review / soát nhận thêm danh sách đã chốt + mục chờ (ngưỡng hốc, A / B / C của C). ~21:00 resume `wf_653cb7c0-902` (task wirow72a0):
  B, C lấy cache, D chạy (báo cáo `lap_trinh_D/bao_cao.md`). Script đã sửa chép ở `admin_30_11/workflow.js`; chạy tiếp dùng đúng args trong `admin_30_11/workflow_args_that.json`.

## 30/11 tối: DỰNG LẠI NHẬN DIỆN VÙNG (người dùng giao `04_KIEM_THU/file_cad_test/nha pho.dwg`) — ĐANG LÀM (từ khoá: "Chạy tiếp báo cháy")
- Người dùng dặn 30/11 tối: tới 95 % hạn mức 5 giờ thì dừng ở task gần nhất, ghi file này + LICH_SU, commit, push; khi gõ lại "Chạy tiếp báo cháy"
  thì dặn thêm: "reset usage 5h thì chạy tiếp không cần hỏi" ⇒ dừng xong thì hẹn giờ (CronCreate một lần, vài phút sau giờ reset) tự làm tiếp.
- 30/11 tối (lần chạy tiếp): workflow `wf_9d5b3803-174` (7 agent, tuần tự trên cây mã): A đơn vị + ghép tầng → B phòng L/T/đa giác → C WC / khung 5–7 →
  cad-review (effort max) song song soát ảnh → sửa → kiểm lại. Mỗi agent commit CỤC BỘ (chưa push); báo cáo ở `12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_A|B|C`,
  `review`, `soat`, `sua`, `kiem_lai`. Bị ngắt (hết hạn mức): phiên Claude Code cùng máy chạy lại
  `Workflow({scriptPath: "C:\Users\HP\.claude-fp\projects\c--Users-HP-OneDrive-1-Claude-1-TKPCCC\75955a88-e53e-42a8-bfc8-abbc20d4eddc\workflows\scripts\nhan-vung-bao-chay-30-11-wf_9d5b3803-174.js", resumeFromRunId: "wf_9d5b3803-174"})`
  (agent dở tự đọc `git diff -- 07_CAD` làm tiếp); không resume được thì xem `git log` + các bao_cao.md, làm tiếp phần chưa có commit theo BƯỚC TIẾP dưới.
  Xong workflow: phiên chính chạy `07_CAD\build.bat`, ghi LICH_SU, push, báo người dùng (gồm: 7 ô nhỏ khung 5 không có thiết bị WC thì vẫn khoanh theo luật 30/11).
- 16:25 A XONG: commit `f03fc04` (DonVi.cs đoán đơn vị theo cửa có cánh; dauXuyen; DoiTangKhung dự phòng theo trục có tên / attribute; E-a..E-f, E56,
  nhà phố gốc 22 vùng; chay_thu 262 DAT, thu_mcp DAT; báo cáo `lap_trinh_A/bao_cao.md`; CÒN: ô X lửng trục 1–2/A–B cần người dùng chốt).
  16:30 thử chạy song song bằng worktree (`wf_847bcd75-e0c`) hỏng ngay (công cụ từ chối worktree vì ổ `c:` chữ thường), chưa sửa gì, đã dọn;
  người dùng chốt: chạy TUẦN TỰ trên cây chính rồi review song song, sửa, kiểm lại; hết hạn mức thì dừng để resume ⇒ RESUME `wf_9d5b3803-174`
  (A lấy từ cache, chạy tiếp B → C → review max ∥ soát ảnh → sửa → kiểm lại; lệnh resume ở trên). chay_thu đọc DWG thật qua `TKPCCC_DU_LIEU` (commit `d853751`).
- **16:52 NGƯỜI DÙNG BẢO DỪNG GIỮA B** (B chạy 20 phút). Đã dừng workflow, commit tạm phần dở `28d09bf` (biên dịch được, CHƯA chạy chay_thu / thu_mcp, chưa build.bat):
  - Xong: (1) LamGon.diff (giữ vát góc, tường cong, hốc); (2) luật (e) miệng phòng + hốc, file mới `07_KIEN_TRUC/cad/MiengPhong.cs` (GopMatNho gọi `NhanMieng`,
    in `mieng_phong=`; hành lang không xét đếm cửa); (3) P.M01 lửng TESTBCHAY = 1 vùng 26,77 m² (tầng lửng 22 → 21 vùng). 44 nhà thử: HEAD 26/44 đúng → 37/44.
  - DỞ (4): Rai.cs có `doiVe` (thang 2 vế xét 50 % trên tổng), khoét thang xoay theo 4 góc `ThangXoay`, chú thích giếng X layer thường; chưa thử 3 ca
    hl_L_thang_goc, thang_ho_x30, gieng_X_x0 (còn sai cùng hl_U, hl_T, can_ho_vach_lung, can_ho_vach_ho1m).
  - Chưa: (5) hành lang L/U/Z, bảng 44 nhà, test chay_thu, chay_thu + thu_mcp, dòng MiengPhong.cs trong README. File làm việc `12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_B/`.
  - **"Chạy tiếp báo cháy" ⇒** resume đúng lệnh ở trên (scriptPath + `resumeFromRunId: "wf_9d5b3803-174"`): A lấy cache, B chạy lại nhưng lời giao việc trong
    script ĐÃ GHI phần dở (đọc `git show 28d09bf`, làm tiếp từ mục 4, không làm lại), rồi C → review max ∥ soát ảnh → sửa → kiểm lại. Không resume được
    (máy khác / mất script) thì giao cad-lap-trinh làm tiếp B theo các dòng trên, rồi C theo BƯỚC TIẾP dưới.
- Người dùng: "build lại việc nhận diện vùng báo cháy (vùng 1 gian phòng, hành lang); phòng không vuông vức (chữ L, đa giác) cần cách nhận diện; áp dụng + cải
  tiến skill và plugin như đã train (sảnh thông tầng, WC, lỗ thông tầng...)".
- Soi nhanh: `nha pho.dwg` = nhà TESTVUNGBCHAY dời về gốc (dx −12731,5, dy −50022). (1) INSUNITS = INCH mà vẽ mm: rai_phong ra 69 vùng rác (bậc thang 80 m²,
  `don_vi=in`); `KiemDonVi` (Lenh.cs ~300) chỉ đổi khi khổ > 2 km (nhà 75 m x 0,0254 = 1,9 km lọt). (2) Ép INSUNITS 4 trên bản chép: 23 vùng nhưng
  `ghep_tang=1/1.5?` (DoiTang không khớp: P.M02 lửng 21,7 thay 21,34) nên luật nhiều tầng không áp (tầng 1 còn ô X dưới ram 14,31, dải 6,66, phòng 10,79,
  hành lang 12,54 chưa cắt). (3) Ca chữ L thật: P.M01 lửng TESTBCHAY chẻ ở trục 5 (mục Bot chat dưới, `phong_vung.md` 7b).
- Workflow soi 4 hướng (chỉ đọc, KHÔNG sửa repo) — NGƯỜI DÙNG BẢO DỪNG 30/11 ~15 h, đã dừng giữa chừng. Báo cáo dở ở `12_KET_QUA/NHAN_VUNG_30_11/<hướng>/bao_cao.md`
  (máy này, không commit; journal `12_KET_QUA/NHAN_VUNG_30_11/journal_soi.jsonl`):
  - hinh_phong XONG (`hinh_phong/ket_qua.json`, 9 lỗi): 44 nhà thử (`gen*.py`), 30 đúng (L chân 0,6–2,5 m kể cả xoay 30°, U, thang xiên, vát góc, lục / ngũ giác,
    tường cong, hành lang L/U/Z/xiên, cột lồi), 13 sai — chính: phòng chữ T miệng 2,8 m (< 3 m) bị CacMat khép khe thành 2 vùng... (đọc file). Ca P.M01
    TESTBCHAY lửng (gửi thêm giữa chừng): agent đang làm "luật (e) trong GopMatNho" thì bị dừng — CHƯA xong.
  - don_vi DỞ: đã rõ gốc (KiemDonVi Lenh.cs:300-319 chỉ đổi khi khổ > 2 km; Spec.cs:217 cùng ngưỡng; PCCC_RAI Rai.cs:1156, DayBc.cs:519, Dam.cs:208 gọi; lệnh
    khác chỉ HeSoMet); thiết kế đoán theo hình + bảng kiểm mọi DWG chưa xong.
  - ghep_tang GẦN XONG phần đọc + thử (bản chép np.dwg, tv.dwg, m_q*.dwg; DLL tạm dll2 đề xuất sửa, patch 1 dòng `sua_dauXuyen_dll2.patch` — gốc lệch 100 mm
    là bước dauXuyen; dll3 phương án 2); soát nha pho theo luật có trong báo cáo.
  - block_long_wc DỞ: CHẶN 1 (WC căn 12 khung 7) KHÔNG phải do block lồng (dump đoạn tường k7 / k7x / k7y giống hệt) — nguyên nhân khác, xem báo cáo.
  BƯỚC TIẾP (khi người dùng gõ "Chạy tiếp báo cháy"): đọc 4 bao_cao.md + hinh_phong/ket_qua.json → chạy lại phần dở (don_vi: thiết kế + bảng kiểm; block_long_wc:
  CHẶN 1/2, sân trong, ThietBiWc nhận nhầm; hinh_phong: ca P.M01 luật (e)) → cad-lap-trinh (Opus high) sửa → cad-review (Opus max) + soát ảnh (nha pho,
  TESTVUNGBCHAY, TESTBCHAY lửng, hình thử, hoc_bao_chay 3–7) → sửa lại → commit + push. Phần "WC theo hình thiết bị" đã commit tạm c89dbff (chưa cad-review).

## 30/11 chiều (Bot chat): P.M01 TẦNG LỬNG TESTBCHAY BỊ CHẺ Ở TRỤC 5 — (a) SỬA TAY XONG, (b) SỬA PLUGIN CHƯA LÀM (Bot chat không có shell build/test)
- Người dùng vẽ phòng mẫu (hộp [222014,-83327,233414,-78528], vùng 253D8/253D9; luật ghi `01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục 7b).
  (a) Bản vẽ thật: xoá 24E00 (5,45) + 24DFC, vẽ 253DA 26,76 m² chữ L. Soát: P.M02 cạnh phải 218567 và cạnh trái 212368 ĐÃ ĐÚNG mặt trong (không sửa).
- (b) CHẨN ĐOÁN (chưa thử accoreconsole): không có nét nào dọc trục 5 giữa y -39692,7 và -41293,5. Khe 1,6 m bị khép ở bước 1 nối khe (`07_KIEN_TRUC/cad/NhanVung.cs` ~2048–2241,
  "khe ≤ ho luôn nối") giữa: đầu trên = nắp 100 mm (x 227368, y -39692,7..-39592,7) của tường NGANG 22B64 (227143..227368, vẽ khúc rời nên `napDau`
  hụt điều kiện dai > 1,2 m) và đầu dưới = góc lồi trên-phải tường WC 22B06 (mặt x 227368 chạy xuống, góc rẽ trái theo mặt trên WC -41293,5); mặt x 227268
  (dải TL 22B90 100x100 – mặt trái tường WC) song đôi. Hướng sửa: khe không cửa mà một đầu là nắp tường VUÔNG GÓC khe (thân tường chạy ngang, mặt chạy
  tiếp > 0,6 m tính cả khúc thẳng hàng rời) và đầu kia là góc lồi rẽ CÙNG phía = cạnh hở của hốc, không khép. Thêm test E55 (phòng 4,6 x 4,6 m + nhánh
  3,5 x 1,7 m phía trên WC, như mẫu) + kiểm bản chép TESTBCHAY lửng: P.M01 một vùng ~26,8 m². Script dựng sẵn: `%TEMP%\tk_dbg\chay.ps1` (build + chạy chép).

## 28/11: DỰNG VÙNG "ENTER MỌI PHÒNG" THEO LUẬT 28/11 (TESTVUNGBCHAY) — ĐÃ CHỐT MỐC 30/11 (cad-review lần 3: 0 CHẶN), commit 04ee31f + sổ
**cad-review LẦN 3** (`scratchpad/review3_30_11.md`): 0 CHẶN; chay_thu 249 DAT, thu_mcp 11 DAT; mốc cũ giữ (Quyết Thắng 25/57, Karaoke T2 16, T1+T2 30 / 49,88,
bản vẽ thật 10,1 s; TESTVUNGBCHAY lửng 11, 2 tầng 22, tầng 1 12, sprinkler 29; hoc_bao_chay 26/30/30/26/79). Mọi phát hiện lần 2 sửa đúng gốc.
**30/11 tối cad-lap-trinh — NHẬN WC THEO HÌNH THIẾT BỊ: XONG MÃ + TEST + build.bat (chưa commit, chưa cad-review)** (bước (1)–(4) dưới XONG; còn (5)):
  - Mới `07_KIEN_TRUC/cad/ThietBiWc.cs`: `GomNetNho` (trong `ThuNet`, mọi nét ≤ 0,9 m, cả trong block, cả layer tường) + `ThietBiWc` (chuỗi nét nối đầu mút →
    lòng chậu cong có lòng con / lỗ thoát / két nước; khung tiểu có lỗ thoát + chữ V). Ngưỡng: `phong_vung.md` (6) (thay dòng "CHƯA có mã").
    Rai.cs lọc `bo_wc_hinh=N m2=.. tb=bon_cau:a,lavabo:b,tieu_nam:c` sau `bo_khu_khong_bao`, mọi cỡ tới 150 m² (`WC_HINH_MAX_M2`, lớn hơn in `wc_hinh_phong_lon=`),
    cả phòng có tên "P.xxx". `GopMatNho` không gộp mặt có thiết bị ở (a), (b). Biến `TKPCCC_GO_WC=1` in vị trí từng thiết bị (soát bằng ảnh).
  - Dải hẹp: `GopMatNho` (a) ô qua cửa chỉ thành vùng riêng khi `RongHepNhat` ≥ 0,9 m (dải 0,7–0,8 m trong bề dày tường ngoài có block cửa sổ bị `GomCua`
    coi là cửa: khung 6 mất 5 vùng sai 4, 4, 4, 2,59, 2,26).
  - hoc_bao_chay 7 khung (`rai_phong chi_vung`, bản chép; trước = HEAD 14c7809 → sau): khung 3 26 → 26, khung 4 30 → 30, Karaoke T1+T2 30 → 30 (m² trùng khít),
    khung 5 33 → 33 (7 ô 2,59–2,75 KHÔNG có thiết bị, không chữ: chỉ tường + hatch + block cửa → vẫn khoanh theo luật 30/11; ghi tri thức), khung 6 84 → 74
    (−5 dải hẹp; −5 phòng khối WC không chữ 12,92 x 2, 13,67 x 2, 80,24 có bồn cầu / lavabo / tiểu: `bo_wc_hinh=6`, 200 thiết bị soát ảnh đúng), khung 7
    (chép nổ 2 block xuống 250 m, quét 2 tầng) 79 → 79 (WC Ban quản lý đã bỏ nhờ block TOILET; nay nhận cả bồn cầu + lavabo chữ D lỗ thoát bát giác).
    TESTVUNGBCHAY lửng 11, 2 tầng 22 (bồn cầu, lavabo, bồn tắm nhận; chậu bếp chữ nhật, bếp gas không).
  - Test: E55 (lavabo nét rời, bồn cầu BLOCK tên vô nghĩa, tiểu nam nét rời, "P.105" + bồn cầu, chậu bếp + bếp tròn, phòng trống → bo_wc_hinh=4, còn 2 x 24);
    chay_thu thêm khung 5 / 6 / 7 hoc_bao_chay kiểm số vùng + tổng m² (723,75 / 8357,94 / 1447,87) + WC Ban quản lý không vùng. COPY trong chay_thu đổi sang
    "_D" (máy đổi COPYMODE = 0 làm Karaoke T1+T2 treo 5 phút).
  - Kiểm: chay_thu 253 DAT TAT CA DAT (249 + E55 + 3 phép khung 5 / 6 / 7); thu_mcp 11 DAT TAT CA DAT; build.bat 7/7 OK. Mốc: Quyết Thắng 25/57, Karaoke T2 16, T1+T2 30 (49,88), bản vẽ thật 10,6–11,2 s, TESTVUNGBCHAY 11 / 22 / 12 / 29.
  - CÒN: (5) cad-review Opus max một lần (đổi luật WC + dải hẹp) rồi commit + push; người dùng xem khung 5 (7 ô trống vẫn vùng) và khung 7 (WC căn hộ bị vùng
    căn hộ nuốt vì tường WC nằm trong block lồng cấp 3: lỗi riêng, chưa sửa); khung 7 thang máy / chiếu nghỉ thành vùng, phòng 5,78 bị nét trục cắt (chưa sửa).
**VIỆC TIẾP (phiên sau làm ngay, không hỏi; cad-lap-trinh Opus effort medium làm a + e, rồi cad-review Opus max một lần vì e đổi luật lọc WC):**
  **30/11 chiều NGƯỜI DÙNG XEM KHUNG 5, 6, 7 (từ khoá phiên sau: "Chạy tiếp báo cháy"):** các ô / dải mới thêm ở khung 5, 6 (và 7) là WC: người dùng gửi
  ảnh mẫu lavabo, tiểu nam, bồn cầu, dặn "phán đoán NGAY và LUÔN là WC". Luật hình nhận ghi `phong_vung.md` (6) "NGƯỜI DÙNG 30/11". VIỆC ĐẦU TIÊN phiên
  sau (cad-lap-trinh Opus high): nhận WC theo 3 hình thiết bị (block hoặc nét nổ rời, mọi cỡ phòng, cả phòng có tên) thay chỗ lọc `bo_wc_trong_phong`
  đã bỏ; soát ô khung 5 (7 ô), khung 6 (5 dải), khung 7 có thiết bị WC → không vùng; ô trống KHÔNG thiết bị vẫn khoanh. Rồi làm BƯỚC TIẾP (1)–(5) dưới.
  Commit tạm 14c7809 (a + e, chưa test). Hẹn tự chạy 13:56 đã huỷ: chờ người dùng gõ từ khoá.
  **30/11 chiều cad-lap-trinh (đã commit tạm 14c7809) — DỪNG 95 % hạn mức:** a XONG; e: mã + test + tài liệu XONG, ĐÃ so mốc (DLL tạm), CHƯA chạy chay_thu / thu_mcp,
  CHƯA build.bat. BƯỚC TIẾP (phiên sau, không hỏi): (1) chạy `07_CAD_KIEM_THU\chay_thu.ps1` + `thu_mcp.ps1` (phải TAT CA DAT; E34 kỳ vọng 24 + 1,8,
  E35 hai ô 3,6, E51 3 vùng, E54 bo_ram_doc=6); (2) soát 5 vùng mới khung 6 (dưới: dải hẹp 0,7–0,8 m, nghi không phải phòng); (3) build.bat;
  (4) báo người dùng danh sách vùng đổi; (5) cad-review Opus max một lần (e đổi luật lọc WC); commit + push.
  So mốc e (trước a+e cũ → sau, hoc_bao_chay bản chép, spec 7 khung `rai_phong chi_vung`): 26/30/30/26/79 → 26/30/30/33/84.
    - Khung 5 (hộp [386638,-68000,449075,-18000]) +7 vùng: 6 ô 2,59 m² (1,4 x 1,85 m) ở x 408072–409472, 417572–418972, 427172–428572,
      y −46174..−44324 và −44124..−42274 (ô nhỏ cạnh phòng, trước bị bo_wc_trong_phong); 1 ô 2,75 m² x 430470–432970, y −39374..−38274.
    - Khung 6 (hộp [461967,-218000,747884,-90000]) +5 vùng: 3 dải 4 m² (0,8 x 5 m) x 498059–498859, y −195750..−190750 / −189750..−184750 /
      −183750..−178750; 2,59 m² x 644888–648588 y −173756..−173056 (3,7 x 0,7 m); 2,26 m² x 640958–644188 y −173756..−173056 (3,2 x 0,7 m).
      NGHI: dải 0,7–0,8 m không qua PhongThat; trước bị wcTrong bỏ "nhờ" luật WC → phải xem vì sao chúng có trong pt (phong_ten / o_nho_qua_cua?).
    - Khung 3, 4, Karaoke T1+T2 không đổi; TESTVUNGBCHAY lửng 11, 2 tầng 22, tầng 1 12, sprinkler 29 không đổi (khỏi làm lại PNG).
    - Quyết Thắng, Karaoke T2: chưa chạy (nằm trong chay_thu).
  - e XONG mã: bỏ lọc `bo_wc_trong_phong` (Rai.cs `wcTrong`): ô nhỏ không chữ, không thiết bị là vùng; WC chỉ nhận qua chữ / block (bo_khu_khong_bao) hoặc
    thiết bị nét rời (bo_wc_thiet_bi). E34 1 → 2 vùng (+ ô 1,8), E35 thêm ô 3,6. phong_vung.md (6)(a), dòng shortcut kho nhỏ, mục 28/11 sửa. Mọi "cách hiểu
    của Claude" về phần dưới ô X (mã, dòng in, chay_thu, cua_thang_khu.md) đổi thành "người dùng chốt 30/11".
  - a XONG `NhanVung.cs` nhãn DỐC: số sau "i=" xét cùng ngưỡng < 5 % ("i=0,02" không % = 2 %), "i=" không số = thoát nước. R10a "DOC i=15%", R10b "DOC LEN i=12%"
    → ram (trước không); R10c "DOC i=1%", R10f "DOC VE PHEU" không ram. E51 thêm "DOC i=2%", "DOC i=" (3 vùng); E54 thêm 2 nhãn (bo_ram_doc=6). cua_thang_khu.md sửa.
  a. NÊN SỬA `NhanVung.cs` ~578: "i=" đang coi là nhãn thoát nước KHÔNG xét số → "DỐC i=15%", "DỐC LÊN i=12%" không còn là ram (HEAD 79982ea là ram).
     Lấy số sau "i=" áp cùng ngưỡng % < 5; "i=" không kèm số mới là thoát nước. Thêm 2 nhãn vào E54 / E51; sửa `cua_thang_khu.md` ~129. Ca: `scratchpad/r3/thu_review5.ps1`.
  b. GHI CHÚ (chờ người dùng chốt danh sách): nhãn thoát nước không có % / i= / PHỄU ("DỐC VỀ GA", "DỐC THOÁT NƯỚC") vẫn là ram, bỏ cả phòng ≤ 150 m²
     (HEAD cũng vậy): đề xuất thêm từ VỀ, THOÁT, RÃNH, GA.
  c. GHI CHÚ ~1440–1447 `ChieuThongTang`: chỉ có số dời PhanTangX cho 2 tầng liền nhau; cặp tầng cách nhau (1/3) tính lại trên vùng đã khoét, có thể lệch;
     chưa có ca 3 tầng → truyền số dời ghép từ các cặp liền nhau, thêm ca 3 tầng.
  d. Mốc riêng sau: bộ lọc tên layer chỉ xét phần sau `$n$` / `|` (mục 10 lần 1; R5b trục DASHED; R9 khung tên 5 x 2 m cách 9 m).
  e. NGƯỜI DÙNG CHỐT 30/11 (đã ghi tri thức): (1) phòng dưới ô X không vùng = ĐÚNG (sửa chú thích mã / test / dòng in "cách hiểu của Claude" thành
     "người dùng chốt 30/11"); (2) phòng trống nhỏ ≤ 5 m² có cửa mở vào phòng khác VẪN KHOANH → SỬA MÃ: `bo_wc_trong_phong` (Rai.cs, `wcTrong`) chỉ bỏ ô
     có chữ WC / thiết bị WC, ô trống không chữ không thiết bị thì là vùng; sửa E35 / E36 và ca review "phòng trống 1,5 x 2 m" cho khớp, kiểm mốc cũ
     (Quyết Thắng, Karaoke, khung 3–6) và báo số vùng đổi; phong_vung.md (6)(a) + dòng shortcut "kho nhỏ ≤ 5 m²" sửa theo; (3) sảnh thang bộ tầng 1
     trục 4–5: KHÔNG cần dựng, giữ dòng báo; (4) ngưỡng dốc 5 % = ĐÚNG (bỏ `shortcut:` chờ chốt); (5) mảnh 1,62 m² trục 7–8 bỏ = ĐÚNG.
  Còn chờ người dùng: dải khe 0,39 m giữa ô X và tường; danh sách từ thoát nước (mục b).
  Chưa kiểm: AutoCAD thật + thu_gui (AutoCAD đang mở: tắt hẳn rồi mở lại để nạp DLL mới); quét ≥ 3 tầng / nhiều cụm cùng số tầng.
(Lịch sử lần 1: giao cad-lap-trinh sửa theo cad-review 28/11 dưới đây: CHẶN 1, NÊN SỬA 2–9 — ĐÃ XONG 30/11.)
**30/11 cad-lap-trinh SỬA THEO REVIEW (chưa commit):** XONG 1–9, 11b, 13, 14 (mã + tài liệu + test), build.bat OK, ảnh + 2 DWG bản chép `12_KET_QUA/TESTVUNGBCHAY/` cập nhật.
  **30/11 cad-review LẦN 2** (`scratchpad/review2_30_11.md`, 1 CHẶN + 4 NÊN SỬA): cad-lap-trinh đang sửa, xong mỗi mục ghi dưới đây.
  - R2-1 XONG (CHẶN): `KhoetOX` dải khe 0,5 → 1 m (= rongMin PhongThat): đuôi 0,55 m (R7b) 1 vùng 14,33 → 14,33 + 7,32. Test E49b.
  - R2-2 XONG `ChieuThongTang`: tầng tính theo cụm gồm cả ô X. TESTVUNGBCHAY 2 tầng báo cháy: dải 6,66 giữ → bỏ (5,04 dưới ô lửng + 1,62 vụn), như sprinkler;
    2 tầng 23 → 22 vùng. Phép kiểm dải chay_thu đổi theo, ghi "chờ người dùng chốt".
  - R2-3 XONG nhãn ram: DỐC là ram trừ nhãn có "i=", "PHỄU" hoặc % < 5 (shortcut ngưỡng 5 %, chờ người dùng). "DỐC LÊN", "DỐC 15%" lại là ram. E54 (phép kiểm dương: DOC 1:8, RAM DOC, DOC LEN, DOC 15%).
  - R2-4 XONG TIEN_DO: sửa 2,2 m² (ô lệch 21,76 @74960,57275), cơ chế cụm NaN, số DAT lần 1 = 247.
  - R2-5 XONG: `ChieuThongTang` dùng dời tầng của `PhanTangX` (khoá "tầng dưới/tầng trên"; sprinkler sảnh 12,11 → 12,12 vì dời +617 thay +667);
    dòng `chieu_thong_tang` thêm `bo_vun=` (mảnh vụn PhongThat bỏ, giữ nguyên bo_duoi_lo cho phép kiểm cũ); dòng `thong_tang=` ghi rõ quét nhiều tầng xem o_x_nhieu_tang.
    Không làm (bài giao): trục DASHED (mốc lọc layer), ô khung tên 5 x 2 m cách 9 m (R9 vẫn 10 + 24), dải khe 0,39 m.
  - Kiểm lần 2: chay_thu 249 DAT TAT CA DAT (+E49b, E54); thu_mcp 11 DAT TAT CA DAT; bản vẽ thật 9,6 s; Quyết Thắng 25/57; Karaoke T2 16, T1+T2 30 (49,88);
    TESTVUNGBCHAY lửng 11, 2 tầng 22, tầng 1 12, sprinkler 29; hoc_bao_chay 25/30/30/26/79 → 26/30/30/26/79 (khung 3 thêm dải 6,66 khi quét một tầng).
    build.bat OK; 2 DWG + 3 PNG `12_KET_QUA/TESTVUNGBCHAY/` làm lại (ảnh tầng 1 2 tầng: dải trục 7–8 không vùng). Chưa commit; tiếp: cad-review lần 3.
  **BƯỚC TIẾP (cũ, sau khi xong review lần 2):** `cad-review` (Opus effort max) chạy lại một lần trên diff so 79982ea; đạt thì commit + push (cad-lap-trinh KHÔNG commit). Mục 10 (bộ lọc layer xref) mốc riêng.
  CHỜ NGƯỜI DÙNG: (a) dải trước cửa 2 cánh tầng 1 trục 7–8 dưới ô X lửng (dưới); (b) luật 26/11 hay 28/11 (2) cho phòng trống nhỏ (mục 7); (c) cách hiểu
  "phần dưới ô X không vùng" (E31, Karaoke 30 vùng); (d) sảnh thang bộ tầng 1 trục 4–5 (mục 13).
  - 1 XONG: `KhoetOX` mảnh ≥ 1 m² bị `PhongThat` bỏ thì trừ dải khe ≤ 0,5 m (`DaiKhe`, hàm chung mới `TruDai`) rồi xét lại, lấy kết quả giữ nhiều m² hơn.
    TESTVUNGBCHAY tầng 1 trục 7–8: quét 1 tầng 22,21 → 6,66 + ô 14,31 (trước chỉ ô); quét 2 tầng → 6,66 (ô X không vùng, mai_ram; lần 2 dải bỏ, xem R2-2); 2 tầng 22 → 23 vùng; lửng 11.
    Test: E49 (phòng chữ L + X 0,39 m) + 2 phép kiểm bản chép (quét tầng 1 thêm vào tvb.json, điểm 44900,61000 có m²).
  - 2 XONG `CacMat`: có ký hiệu cửa trong khe (`cuaTrong`, nới 50 mm) thì luật `napDau` (hai nắp) và `giuaMat` (nắp tới giữa mặt) không áp: E50 (E41 + cửa 2 cánh) 22,8 → 7,8 + 15.
  - 3 XONG chữ ram: "DỐC" chỉ nhận khi đứng riêng hoặc kèm tỉ lệ "1:n" ("DỐC 1%" không); "RAM…" như cũ. E51 1 → 2 vùng.
  - 4 XONG `NetKhuat`: không gom nét kiểu gạch chấm (`NetTruc`: có chấm hoặc gạch dài ngắn lệch > 1,5 lần: CENTER, DASHDOT, PHANTOM, ISO 04…). E53 nhà xoay 45° 0 → 2 x 312,51.
  - 5 XONG L8 (`bo_ngoai_truc`, `CumChinh`): chỉ mặt có chữ tên VÀ tự qua `PhongThat` mới được giữ (`coTenL8`, Rai.cs); ô khung tên "P. GIAM DOC" 2 x 0,8 m bỏ. E52 2 → 1 vùng.
  - 6 XONG `PhanTangX` thêm tham số `ram` (Rai.cs truyền `RamDoc` chỉ khi BC). TESTVUNGBCHAY sprinkler 2 tầng: mai_ram 1 → 0, sảnh tầng 1 trục 7–8 có vùng 12,12
    (14,31 trừ 2,19 m² dưới ô X lửng LỆCH 21,76 m² @74960,57275; sửa theo review lần 2, trước ghi nhầm ô 13 m²). Phép kiểm mới (tvb.json thêm lượt SPR_DAU_DOWN s 3,6).
    Dải 6,66 m² trước cửa 2 cánh tầng 1 nằm ~5 m² DƯỚI ô X thông tầng lửng 13 m² @80251,60497 (dời tầng thật −36113, +617). Lần 1 báo cháy 2 tầng giữ dải
    là do dải tách thành cụm riêng không tên tầng (NaN: bỏ ô X 14,31 mai_ram làm hộp dải cách vùng tầng 1 gần nhất 2,15 m > 2 m), KHÔNG phải "cột lỗ tiếp"
    như lần 1 ghi; sprinkler (ô X là vùng nối dải vào cụm tầng 1) thì bỏ. Đã sửa ở R2-2 dưới: hai hệ cùng bỏ dải (cách hiểu của Claude, chờ người dùng).
  - 7, 8 XONG tài liệu `phong_vung.md`: luật 28/11 (2) chỉ làm ca lửng trục 3–4, phòng trống ≤ 5 m² cửa mở vào phòng vẫn bỏ như WC riêng (luật 26/11 hay 28/11 (2)
    thắng: CHỜ NGƯỜI DÙNG); luật 9f thêm "THAY 28/11" trỏ `tuong_cot.md`. `cua_thang_khu.md` ghi các sửa 1–4, 6, 14.
  - 9 XONG `chay_thu.ps1`: P.giặt 3–4 m², ô X lệch lửng 19,5–19,9, ô lửng 6–7/B–C 6,8–7,2, ô 3–4 2,3–2,6, E47 thông tầng 24,2 + 1 vùng, Karaoke T1+T2 49,88 đúng.
  - 11b XONG: chú thích `ChieuThongTang`, dòng in `chieu_thong_tang`, E31 / Karaoke trong chay_thu ghi "cách hiểu của Claude 28/11, chờ người dùng chốt".
  - 13 GHI RÕ (chỗ lùi so HEAD 3e7f9fc): tầng 1 trục 4–5 sảnh thang bộ HEAD có vùng 1,2 m² (27148–28348 x 59225–60225, `o_nho_qua_cua`); nay KHÔNG vùng, chỉ in
    `sanh_thang_bo_vun=` 1,9 m² @28275,59725 (sảnh bị khe khép ngang cắt vụn). Người dùng duyệt ảnh rồi vẽ tay `PCCC_VUNG` hoặc giao sửa riêng.
  - 14 XONG `DoiTang`: nhánh phụ (cặp đưa hộp phủ ≥ 80 %) lấy trung vị như nhánh chính; nhánh "dời theo tâm hộp" ghi vào `cua_thang_khu.md`.
  - Kiểm (lần 1): chay_thu 247 DAT TAT CA DAT (review lần 2 đếm lại; E49–E53 + 4 phép kiểm bản chép mới); thu_mcp 11 DAT TAT CA DAT; bản vẽ thật 10,1 s; Quyết Thắng 25/57; Karaoke T2 16,
    T1+T2 30; TESTVUNGBCHAY lửng 11, 2 tầng 23 (22 → 23: dải 6,66 trục 7–8), quét tầng 1 12.
    hoc_bao_chay 7 khung (`rai_phong chi_vung`, bản chép): trước 25/30/30/26/79, nay 26/30/30/26/79; khác duy nhất khung 3 thêm dải 6,66 (mục 1); m² các khung khác
    trùng khít. Dòng in `mat_bang_tang=` / `chieu_thong_tang=` sửa chữ cho khớp cách hiểu 28/11. Chưa kiểm: AutoCAD thật, thu_gui (AutoCAD đang mở).
**cad-review 28/11** (chay_thu 239 DAT, thu_mcp 11 DAT; bản vẽ thật 12,2 / 11,7 s, HEAD 11,5 / 10,1 s; dòng dauXuyen Karaoke ABC 21/11 giống HEAD):
  1. CHẶN `NhanVung.cs` ~1595 `KhoetOX`: khoét ô X xong, mảnh phòng còn lại có đuôi hẹp (2A/P < 1 m) bị `PhongThat` bỏ cả, không dòng báo. TESTVUNGBCHAY
     tầng 1 trục 7–8, hop [10000,48000,48000,68000]: HEAD 1 vùng chữ L 22,21 m²; mã mới chỉ còn ô 14,31, dải 1,5 x 4,4 m trước cửa 2 cánh cạnh thang
     (x 44223–45748) mất vùng; quét 2 tầng mất cả 22,21. Sửa: trừ dải khe ≤ 0,5 m (`DaiKhe`) rồi xét lại `PhongThat`, hoặc giữ mảnh; thêm phép kiểm
     điểm tầng 1 (44900,61000).
  2. NÊN SỬA `NhanVung.cs` ~2155 `napDau` (+ `giuaMat` ~2165): khe giữa hai nắp không khép cả khi có ký hiệu cửa trong khe, trái luật 14/11 "có cửa thì khép".
     Hình E41 + cửa 2 cánh 1,3 m trong khe 2,6 m: HEAD 2 vùng (7,8 + 15), mới 1 vùng 22,8. Sửa: thêm `!cua.Any(cuaTrong…)` như dòng ~2154.
  3. NÊN SỬA `NhanVung.cs` ~555 + `Rai.cs` ~1907: nhãn dốc thoát nước "DỐC 1%" bị coi là ram, bỏ cả phòng. Không nhận nhãn có "%" / "i="; chỉ "RAM…",
     "DỐC" đứng riêng hoặc kèm tỉ lệ "1:n".
  4. NÊN SỬA `NhanVung.cs` ~349 `NetKhuat`: gom cả nét trục CENTER trên layer TRUC (nhà vuông xoay 45° cạnh 25 m, 2 trục giữa CENTER: mới 0 vùng, HEAD 2 vùng
     312,5). Chỉ gom layer loai ≥ 1, hoặc bỏ kiểu nét CENTER / DASHDOT / PHANTOM.
  5. NÊN SỬA `Rai.cs` ~1642 `phong_ten` + `NhanVung.cs` ~697 luật "P.": ô khung tên ghi "P. GIAM DOC" (2 x 0,8 m, layer 0) thành vùng 1,6 m², L8 giữ qua
     `bo_ngoai_truc` / `bo_cum`. Không cho mặt `phong_ten` hưởng miễn trừ L8, hoặc chỉ nhận khi gần phòng thật.
  6. NÊN SỬA `NhanVung.cs` ~1525, ~1537 `PhanTangX`: luật ram áp mọi hệ (SPR_DAU_DOWN cũng mất sảnh lối vào tầng 1); truyền hệ vào, chỉ xét ram khi BC.
  7. NÊN SỬA `phong_vung.md` ~49 + `Rai.cs` ~1716: tài liệu ghi luật (2) "phòng trống nhỏ vẫn khoanh" ĐÃ LÀM nhưng `wcTrong` vẫn bỏ phòng trống nhỏ mở
     vào phòng lớn (1,5 x 2 m: `bo_wc_trong_phong=1`; HEAD cũng vậy). Sửa tài liệu đúng phạm vi đã làm; luật 26/11 hay 28/11 thắng → hỏi người dùng.
  8. NÊN SỬA `phong_vung.md` ~124 luật 9f vẫn ghi "cột lồi ≤ 150 mm", trái `tuong_cot.md` 28/11: thêm ghi chú "THAY 28/11" tại 9f.
  9. NÊN SỬA `chay_thu.ps1` ~1563, ~1659–1665 kiểm lỏng: P.giặt chỉ đòi "có vùng chứa điểm" (gộp vào hành lang 17,18 vẫn DAT); ô X lửng và E47 không kiểm m²;
     thiếu điểm tầng 1 trục 7–8. Kiểm m2.
  10. GHI CHÚ `NhanVung.cs` ~231 `LoaiLop` (cả ~471, 493, 519, 859): bộ lọc tên layer xét cả TÊN FILE xref (`xref_FRASER_ARC_TRUC$0$NA_01A. COT BTCT` bị
      bỏ vì "TRUC") → nên chỉ xét phần sau `$n$` / `|`. Review thử bản tạm: chay_thu 238/239 (sảnh thang bộ lửng vụn, cột 6 → 63, P.giặt gộp hành lang);
      P.104 một vùng cả khi tắt `giuaMat`. MỐC RIÊNG sau.
  11–12. (a) `mai_ram` ĐÚNG: người dùng chốt 28/11 "không rải" ô X tầng 1 14,31 m² @43108,57314 dưới ram lửng (ghi `cua_thang_khu.md`). Nhưng dải 1,5 x 4,4 m
      trước cửa 2 cánh (x 44223–45748) ngoài ô X vẫn phải có vùng riêng (CHẶN 1), cả khi quét 2 tầng. Sửa mục 6: truyền hệ, ram chỉ áp BC. (b) tầng sàn lỗ bỏ phần dưới ô X là "cách hiểu của Claude" (`cua_thang_khu.md` ~79) nhưng chú thích mã / test
      ghi là luật người dùng: sửa chú thích cho khớp.
  13. GHI CHÚ: tầng 1 trục 4–5 HEAD có vùng sảnh 1,2 m², mã mới không (chỉ `sanh_thang_bo_vun`): ghi rõ là chỗ lùi.
  14. GHI CHÚ `NhanVung.cs` ~1289–1291 `DoiTang`: nhánh "dời theo tâm hộp" chưa có trong tài liệu; nhánh phụ còn lấy trung bình (nhánh chính trung vị).
  Chưa kiểm: AutoCAD thật, thu_gui; `PhanTangX` khi một lần quét nhiều cụm cùng số tầng (2 nhà / bản BC + CC) nghi gán sai tầng.
- Sửa `07_KIEN_TRUC/cad/NhanVung.cs` + `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs` (luật ở `01_TRI_THUC_VE/nhan_dang/` cua_thang_khu, phong_vung, tuong_cot, dòng
  "Plugin ĐÃ LÀM 28/11"). Kết quả tầng lửng (bản chép, quét [40000,50000,82000,68000]): 11 vùng.
  1. WC sau khu rửa: ô cửa chữ T cạnh đầu tường có NẮP nay khép (`CacMat` 1b `chiNap`); P.M03 25,07 → 21,76, WC 3,2 m² bỏ (`bo_wc_thiet_bi`). E40.
  2. P.101 16,02 → 9,02: dấu X nét khuất (`OXKhuat`) + `KhoetOX` khoét ô X khỏi phòng kề. E42.
  3. Phòng trống trục 3–4/A–B một vùng 10,17 m² (trước 5,95 chẻ ở x 63060): khe giữa hai NẮP đầu tường ≥ 0,6 m không khép (`napDau`). E41.
  4. Ram dốc trục 7–8/A–B (13,36 m²) không vùng: chevron (`RamDoc`) hoặc chữ RAM/DỐC, in `bo_ram_doc=`; phòng 6–7/A–B 22 → 19,68 (khoét phần ram lấn). E43.
  5. Quét 2 tầng: `PhanTangX` (cột lỗ, giếng, lỗ nhỏ trên phòng có cửa), `ChieuThongTang` bỏ phần dưới ô X (thay 25/11). Ô lửng trục 6–7/B–C vùng 7 m²,
     trục 3–4 vùng 2,48 m²; tầng 1 dưới ô 6–7/B–C: 17,83 → 8,3. Soát lần 2: ô X lửng trục 6–7/A–B vẽ LỆCH nay nhận theo mặt (`OXMat`, E47) → tầng 1
     dưới đó: phòng 10,79 m² bỏ, hành lang 12,54 → 7,64. Quét 2 tầng 22 → 21 vùng. Karaoke 123 T1+T2: 31 → 30 vùng (bỏ 61,77). E31 đổi kỳ vọng, E44.
  6. Cột lồi: `LamGon` vốn bỏ khấc < 1 m; thêm `BoCotLoi` cho cột cỡ ≤ 1,2 m sâu ≥ 1 m. E45.
  7. Hành lang 15,73 → 12,48 + sảnh thang bộ 2,5 m² chung cạnh (`GopMatNho` sảnh đầu hành lang sát thang, `NoiSanhThang`). E46.
     Tầng 1 trục 4–5: sảnh thang bộ bị khe khép ngang cắt vụn → CHƯA dựng vùng, chỉ báo `sanh_thang_bo_vun=` (1,9 m² @28275,59725); sảnh thang máy
     tầng 1 mở thẳng ra hành lang giữ trong hành lang 8,96 (luật 21/11 căn hộ 441: chỉ bỏ sảnh thang máy trong buồng đệm).
  8. Soát lần 3 (tầng 1): P.104 12,04 (+ 7,1 bị bỏ như WC vì bếp) → MỘT vùng 19,18 m²: cột trục 3 nằm trên layer trục nên tường hở đúng chỗ cột; khe
     2,8 m từ NẮP tường ngoài tới điểm GIỮA mặt tường hành lang (vuông góc khe) không khép nữa (`CacMat` `giuaMat`, E48). Tên "P.xxx" là tên phòng
     (`GomChuKhu`): bếp / bồn rửa trong phòng có tên không làm phòng thành WC. P.giặt (1,4 x 2,4 m, hẹp, 2 bậc ở đáy) → vùng 3,33 m²: mặt kín nhỏ nhất
     chứa tên phòng là phòng dù `PhongThat` bỏ (`phong_ten=`, Rai.cs). Quét 2 tầng 21 → 22 vùng; quét lửng không đổi; khung 4–6 không đổi.
- Kiểm: `chay_thu.ps1` 239 DAT, TAT CA DAT (gồm 9 ca E40–E48, 8 phép kiểm bản chép TESTVUNGBCHAY lửng + 2 tầng, Karaoke T1+T2 hết LOI);
  `thu_mcp.ps1` TAT CA DAT. Mốc cũ: Quyết Thắng 25/57, Karaoke T2 16 vùng, bản vẽ thật < 15 s giữ; khung 4, 5 giữ nguyên; khung 6 giữ 79 vùng
  (2 vùng đổi diện tích: 614,4 → 608 không còn ăn dải tường 200 mm, 10,81 → 10,85 cột lồi); khung 3 (cùng nhà TESTVUNGBCHAY) đổi đúng theo 7 lỗi.
- Ảnh: `12_KET_QUA/TESTVUNGBCHAY/anh/vung_lung_28_11.png`, `vung_2tang_t1_28_11.png`, `vung_2tang_lung_28_11.png` (+ 2 DWG bản chép cạnh đó).
- build.bat OK 7/7 (AutoCAD đang mở: tắt hẳn rồi mở lại để nạp). CÒN: sửa theo cad-review (đầu mục), người dùng duyệt vùng lửng / 2 tầng (ảnh dưới).
  Chưa làm: hatch mẫu chevron không nổ (ram) chưa nhận; quét một tầng thì ô X cỡ giếng không vùng (như cũ); tầng 1 vùng ô X ở ram (14,31 m²) khi quét
  khung 3 hoc_bao_chay không có tên mặt bằng: rải như thông tầng (luật một tầng).

## 27/11 tối: MCP CHẠY ĐƯỢC PCCC_RAI (spec `rai_phong`) — XONG MÃ + TEST + BUILD, CHỜ MỞ LẠI AUTOCAD
- Người dùng: "máy chủ MCP phải chạy được các tool và plugin" (AI tự `vung_tu_dong` từng điểm thì sai quy trình, vùng khác plugin).
  `Rai.cs`: tách lõi `RaiLoi(TuyChonRai)` khỏi phần hỏi của `RaiTay` (hỏi điểm / mặt bao qua delegate, dòng lệnh qua `GhiDong`);
  op `rai_phong` (`OpRaiPhong`): hop | chon, chi_vung, h, k, loai_tran (KhongTran cần dầm có thông số), p, xem, mat_bang; trả n, vung, phong, m2, dong.
  build.bat: bỏ `call set` (PATH máy người dùng có c:\HVAC15\SET.BAT làm gom rỗng), dùng delayed expansion.
- Test chay_thu "spec rai_phong" DAT (1 LOI cũ Karaoke T1+T2); thu_mcp TAT CA DAT; build.bat OK. TU_VUNG.md + SKILL tkpccc-ve-cad bước 0.
- CÒN: người dùng tắt hẳn AutoCAD rồi mở lại → chạy trên TESTBCHAY_20_11: dọn PCCC_VUNG/PCCC_BC của AI (theo handle), `rai_phong` chi_vung hop [274269,-66406,378115,-36783],
  chụp ảnh, người dùng duyệt, rồi `rai_phong` h 3.5. Lệnh khác chưa có op: PCCC_DAYBC (đi dây), PCCC_KT (kiểm), PCCC_TACHVUNG... làm tiếp cùng cách. `cad-review` mốc.

## 27/11 chiều: LAN CAN THÌ VÙNG CHẠM SẢNH (thay luật 23/11) — XONG MÃ + TEST, CHƯA BUILD vào AutoCAD đang mở
- Người dùng chốt: "vách thì chạm tới mép vách, lan can thì chạm tới sảnh luôn". `GopMatNho` bước (d) (`07_KIEN_TRUC/cad/NhanVung.cs`, tham số mới
  `thongTang` truyền từ `Rai.cs`): lòng lan can rộng TB 0,03–0,09 m, ≥ 2 cạnh trên nét LanCan, gộp vào mặt kề hẹp nhất không phải ô thông tầng.
  Test đổi kỳ vọng: E23 26,55; E27 18 (sảnh 13,2); bản chép Karaoke 123 T2 35,64. chay_thu 219 DAT, 1 LOI cũ (Karaoke T1+T2 vung=30, HEAD cũng LOI); thu_mcp TAT CA DAT.
- Tri thức: `phong_vung.md` mục "AI vẽ vùng" luật 9 (kẹp mặt tường phía vùng, bảng cạnh khi người dùng báo hở; 9e) + luật 10 (vách / lan can); `tuong_cot.md` lan can.
- TESTBCHAY_20_11: vùng T1 (AI vẽ, 15) + T2 (người dùng chạy PCCC_RAI bản cũ, 16); hành lang C–B T2 sửa tay tới x 356715. Người dùng chưa duyệt để rải.
- CÒN: build.bat (tắt AutoCAD) để plugin đang chạy có bước (d); `cad-review` mốc; skill `tkpccc-ve-cad` thêm dòng trỏ luật 9–10 (bị chặn quyền ghi `.claude/`).

## 27/11 trưa: MÉP VÙNG KẸP SÁT TƯỜNG + DẦM CÓ THÔNG SỐ (PCCC_DAM, PCCC_GANDAM) — XONG MÃ, build 7/7, CHƯA THỬ TRONG AUTOCAD
- Người dùng (TESTBCHAY T1 trục 2–3, "chưa kẹp sát mép tường", nhiều phòng): đầu tường cụt + má cửa WC thẳng hàng cách 1,5 m bị khép như ô cửa, mặt tường thật
  cách 50 mm. Sửa `CacMat` (`07_KIEN_TRUC/cad/NhanVung.cs`, hàm `khGia`): cầu có nét thật song song 10–150 mm phủ ≥ 90 % khe, bên kia không có cầu song đôi
  (ô cửa tường dày) thì bỏ. Test E37 (28,2 m², trước 28,13). Áp cả `PCCC_RAI` lẫn `vung_tu_dong`.
- Người dùng duyệt phương án dầm (1, 2, 3 = ok): `09_PCCC/06_DAM/cad/Dam.cs` mới: `PCCC_DAM` (b x h, bấm tim; dầm bẹt hỏi Giu/DaoNguoc), `PCCC_GANDAM`
  (gán cỡ cho line / polyline có sẵn), XData `TKPCCC_DAM`, nhãn "D bxh" layer `PCCC_DAM_NHAN`, thao tác spec `dam`, `doc` trả `dam`.
  `PCCC_RAI`: dầm có cỡ không bao giờ làm tường; KhongTran / HonHop chia khoang theo mép dầm sâu (d = h − dày sàn > 0,3 m), không hỏi nét mẫu; `lech_dam`
  khi cỡ gán khác nhãn bản vẽ cạnh dầm. Không mặt bằng dầm: Enter = CoTran (trần phẳng) như cũ. Test E38 (2 khoang), E39 (gán bẹt, spec dam + doc).
- Tri thức: `01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục "AI vẽ vùng qua spec phải KHỚP plugin" (luật 1–8), `dam_khoang.md` (dầm có thông số); TU_VUNG `dam`.
- Test: chay_thu 219 DAT, 1 LOI cũ (Karaoke tầng 1 + 2 vung=30, HEAD cũng LOI); thu_mcp TAT CA DAT; build.bat OK. CHƯA: thu_gui, cad-review; thử trong AutoCAD
  thật (tắt hẳn AutoCAD, mở lại): PCCC_DAM / PCCC_GANDAM, PCCC_RAI lại TESTBCHAY xem phòng T1 trục 2–3 hết hở.
- Để lại: `07_CAD/.claude/skills/tkpccc-ve-cad/SKILL.md` thêm 1 dòng trỏ mục "AI vẽ vùng ... KHỚP plugin" (bị từ chối quyền ghi); thao tác spec `vung_tang`
  (gọi đúng "Enter mọi phòng" của PCCC_RAI cho AI) đã đề xuất, chờ người dùng.

## 27/11: BOT CHAT NHƯ CLAUDE CODE (EFFORT + ULTRACODE, MENU "/", CHÉP TỪNG TIN, TÀI KHOẢN PRO/FP, /usage) — XONG MÃ, build 7/7, CHƯA THỬ TRONG AUTOCAD
- Người dùng (đêm 26/11, làm tiếp sáng 27/11): bot chat như Claude Code: menu effort như ảnh (Low…Max, Medium "Recommended", xhigh = "Extra") + Ultracode;
  bấm một tin rồi Ctrl+A / Ctrl+C chép riêng tin đó; gõ "/" hiện menu lệnh, skill, plugin, help, usage.
- Menu model (`02_MAY_AI_MODEL/MayAi.cs`): nhóm Effort có dòng mô tả; mục Ultracode (`chat_ultracode`: thêm công cụ Agent + từ khoá "ultracode" đầu lời nhắn);
  nhóm Tài khoản Claude (`chat_tk` tu_dong | pro | fp; Pro lỗi đăng nhập / hết hạn mức thì tự chạy lại bằng cổng FP một lần; "Đăng nhập Claude Pro…" chạy `claude auth login --claudeai` ngầm).
  Đếm token, chi phí, giới hạn 5 giờ / tuần (rate_limit_event) cho `/usage`.
- Menu "/" (`04_DU_AN_SKILL/LenhGach.cs` mới, thay `MenuSkill`): bảng nổi trên khung soạn, lọc theo chữ gõ, lên/xuống/Enter/Tab/Esc; nhóm Lệnh bot
  (/help /clear /new /resume /model /effort /ultracode /usage /cost /status /login /account /mcp /skills /plugins /stop /copy), Lệnh Claude Code
  (/compact /init /review /security-review gửi nguyên văn), Skill (dự án, 07_CAD, chỗ chứa skill, plugin:skill + mô tả từ SKILL.md).
- Chép tin (`01_KHUNG_CHAT/GiaoDienChat.cs`, `BotChat.cs` `ChuyenPhim`): bấm tin = chọn (viền), Ctrl+A chọn hết tin đó, Ctrl+C chép phần chọn / cả tin; chuột phải "Chọn hết tin này"; lăn chuột trên chữ cuộn khung.
  Thêm: Ctrl+X ô trống gửi ngay lời nhắn đang xếp hàng; bấm ảnh đính kèm = xem, ✕ = bỏ; thu nhỏ AutoCAD không còn xếp tin lặp (đơ).
- Kết quả build dời `bin/` → `16_HUB_CAI_DAT/` (Hub), `17_KEYGEN/`, `18_MCP/` (máy chủ MCP); `.mcp.json`, build.bat, test, tài liệu đổi theo. Hub nút "Cài tất cả còn thiếu".
- Test: build.bat 7/7; thu_bot, thu_hub TAT CA DAT. CHƯA: thu_gui (cần tắt AutoCAD), thử menu "/", Ctrl+A/C, Ultracode trong AutoCAD thật (tắt hẳn AutoCAD, mở lại, TKBOTCHAT).
- Chưa commit (phiên khác, để nguyên): `Cau.cs`, `Spec.cs`, `NhanVung.cs`, `11_TIEN_ICH/vscode-usage/`, `ai_vung_t1*.json`, file Excel thủy lực.

## 26/11 chiều (tiếp 4): BLOCK PCCC VÀO `15_THU_VIEN_BLOCK/01_PCCC/` — XONG, build 7/7
- Người dùng: mọi thứ liên quan block PCCC vào thư mục PCCC trong thư viện block; sau này thêm kiến trúc, xây dựng (`02_KIEN_TRUC/`, `03_XAY_DUNG/` cùng kiểu).
- `01_PCCC/`: `cad/ThuVien.cs` (PCCC_LIB), `cad/DatThietBi.cs` (PCCC_DAT, PCCC_ONG), `ui/BangChonVatTu.cs`, `hinh_bc.json` (từ `03_DU_LIEU_VE/ky_hieu/`; build.bat, chay_thu, hinh_tu_pdf.py, kiem_lien_ket đổi theo).
  Phần chung ở gốc `15_THU_VIEN_BLOCK/`: `cad/Block.cs` (PCCC_THEMBLOCK, ảnh xem trước), `ui/BangBlock.cs` (3 tab).
- Test: build.bat 7/7; thu_mcp TAT CA DAT; chay_thu chỉ 1 LOI cũ (Karaoke 123); kiem_lien_ket 0 lỗi. Đã push 100bb45.
- (tiếp 5, người dùng "chuyển luôn") `PCCC_Blocks.dwg`, `block_alias.json` dời từ `TKPCCC.bundle/Contents` sang `15_THU_VIEN_BLOCK/01_PCCC/`.
  `Lenh.ThuMucBlockPccc` (`05_NEN_TANG/cad/Lenh.cs`) suy `<repo>/07_CAD/15_THU_VIEN_BLOCK/01_PCCC` từ `nguon_vat_tu.txt`; không có thì dùng cạnh DLL (bản phát hành, bộ test).
  `FileThuVien`, `FileAlias` (`BocKhoiLuong.cs`), bản cất `PCCC_Blocks_cu_*` (`ThuVien.cs`) dùng thư mục đó. build.bat chép 2 file cạnh DLL (gitignore bản chép).
  Build 7/7; đã kiểm đường dẫn suy ra trên máy này đúng. Test: thu_mcp TAT CA DAT; chay_thu chỉ 1 LOI cũ (Karaoke 123); kiem_lien_ket 0 lỗi. CHƯA thử trong AutoCAD thật: tắt hẳn AutoCAD, mở lại, `PCCC_BLOCK` / `PCCC_LIB` phải thấy đủ block.

## 26/11 chiều (tiếp 3): THƯ VIỆN BLOCK RA NGOÀI `15_THU_VIEN_BLOCK/` (3 MENU KIẾN TRÚC · XÂY DỰNG · PCCC) + DỌN GỐC 07_CAD — XONG, đã push b06c986
- Người dùng: thư viện block dùng chung cho 3 lĩnh vực, nay chỉ PCCC có block; bỏ thứ không dùng; bản vẽ test vào hạng mục Test.
- `09_PCCC/06_THU_VIEN_BLOCK` → `15_THU_VIEN_BLOCK` (nhóm PCCC còn 01–05). Lĩnh vực mới: nhóm `16_<LINH_VUC>/NN_*`; tính năng PCCC mới: `09_PCCC/06_...`.
- Bảng `PCCC_BLOCK` (`15_THU_VIEN_BLOCK/ui/BangBlock.cs`): hàng tab KIẾN TRÚC · XÂY DỰNG · PCCC (mặc định PCCC), lọc theo trường mới `linh_vuc` của `VatTu`
  (`05_NEN_TANG/cad/Lenh.cs`; trống = PCCC, nên `vat_tu.json` không phải sửa). Tab chưa có block hiện dòng hướng dẫn thêm mã.
  Chưa làm: `PCCC_THEMBLOCK` / nút "Thêm từ bản vẽ" vẫn ghi mã mới vào PCCC (chưa theo tab đang chọn).
- Gốc 07_CAD: `file_cad_test/` → `04_KIEM_THU/file_cad_test/` (.gitignore, `chay_thu.ps1`, tài liệu đổi theo); `thamkhao_plugincad/`, `hardcopy.log`, `plot.log` vào Thùng rác;
  `07_CAD/12_KET_QUA/TESTBCHAY` (kết quả lạc chỗ) → `12_KET_QUA/TESTBCHAY` gốc repo. Giữ ở gốc vì AutoCAD, MCP của các AI, Hub trỏ đúng đường dẫn: `bin/`, 3 `*.bundle/`, `build.bat`, `cai_dat.bat`, `.mcp.json`, `.claude/`, `CLAUDE.md`, `README.md`.
- Test: build.bat 7/7 OK; thu_mcp TAT CA DAT; chay_thu chỉ 1 LOI cũ (Karaoke 123), ca bản vẽ thật ở `04_KIEM_THU/file_cad_test` DAT. Bảng block 3 tab chưa thử trong AutoCAD thật (thu_gui cần tắt AutoCAD).

## 26/11 chiều (tiếp 2): GOM HẠNG MỤC PCCC VÀO NHÓM `09_PCCC/` — XONG, build 7/7, đã push 36e5d3b
- Người dùng: tách hạng mục theo lĩnh vực để sau thêm xây dựng, kiến trúc, LISP phụ trợ; mọi thứ PCCC (rải thiết bị, báo cháy, chữa cháy, sơ đồ nguyên lý...) vào một thư mục PCCC có số.
- Cây mới: `09_PCCC/` = `01_RAI_THIET_BI` · `02_BAO_CHAY` · `03_CHUA_CHAY` · `04_SO_DO_NGUYEN_LY` · `05_THONG_KE` · `06_THU_VIEN_BLOCK` (cũ 09–14);
  đánh số lại `15_TIEN_ICH`→`10_TIEN_ICH`, `16_BAN_QUYEN`→`11`, `17_BOT_CHAT`→`12`, `18_YOUTUBE`→`13`, `19_HUB`→`14`. Giữ chung (không riêng PCCC): `07_KIEN_TRUC`, `08_KICH_THUOC`, `10_TIEN_ICH`.
- `build.bat`, `chay_thu.ps1`, `thu_mcp.ps1`, `thu_ban_quyen.ps1` gom thêm một cấp nhóm (`NN_*\NN_*\cad`, `\ui`); `Hub.cs` đường dẫn `13_YOUTUBE\webview2`; đường dẫn trong tài liệu, skill, agent, chú thích mã đổi theo (trừ LICH_SU).
- Lĩnh vực mới về sau: nhóm `15_<LINH_VUC>/NN_*` cùng kiểu; tính năng PCCC mới: `09_PCCC/07_...`.
- Còn để ý: `10_TIEN_ICH/cad/TienIch.cs` còn vài lệnh riêng PCCC (`PCCC_KT` vùng mù đầu báo, `PCCC_THOATNAN`, `PCCC_DOIDN`), chưa tách sang `09_PCCC/`.
- Test: build.bat 7/7 OK; thu_ban_quyen, thu_hub, thu_bot, thu_brave TAT CA DAT; kiem_lien_ket 0 lỗi; thu_mcp TAT CA DAT; chay_thu chỉ 1 LOI cũ (Karaoke 123 tầng 1 + 2, vung=30, có từ trước).

## 26/11 chiều (tiếp): CÁCH NHẬN WC — KHO 6,9 m² CÓ VÙNG, WC CÓ THIẾT BỊ KHÔNG VÙNG — XONG MÃ + TEST E36 (chưa build.bat, chưa push)
- Người dùng: ô 2,5 x 2,75 m trục 8 (phòng 8–9 dãy dưới) "khá to, có thể là kho nên phải bao vùng"; rồi chốt "phòng rất nhỏ, hoặc ghi chữ WC, hoặc có
  thiết bị WC thì coi là WC". Bản vẽ: đã chạy `b4a_vung.json` (25 vùng) + vẽ thêm vùng kho [437180,-51889]–[439670,-54639] (đã thêm vào file spec, nay 26 vùng).
- `Rai.cs`: `bo_wc_trong_phong` ngưỡng 8 → 5 m²; lọc mới `bo_wc_thiet_bi=` (phòng ≤ 8 m², không chữ tên, chứa `VatDung` nét rời). Tri thức `phong_vung.md` mục (5), (6).
- Test: E36 mới DAT; thu_mcp TAT CA DAT; chay_thu còn 1 LOI cũ (Karaoke 1 + 2, vung=30; HEAD cũng LOI).
- Tiếp theo: build.bat (AutoCAD tắt), người dùng duyệt vùng rồi rải đầu báo; `cad-review` mốc.

## 26/11 tối: BOT CHAT — TAB CŨ VẪN CHẠY KHI NGƯỜI DÙNG THAO TÁC TAB KHÁC — XONG, thu_gui TAT CA DAT (28/28), chưa push
Người dùng: "ra lệnh tại tab đó, qua tab khác thao tác, tab cũ vẫn thực thi lệnh". Gốc: `06_VE_TU_DONG_AI/cad/Cau.cs` `Nhip` thấy tab đang hiện dở lệnh
(`CMDACTIVE`) là dừng CẢ hàng đợi, nên việc khoá bản vẽ tab cũ (chạy nền từ 19/11) đứng tới khi người dùng xong lệnh; quá 60 s máy chủ MCP báo "đang bận".
- Sửa `Nhip`: duyệt hàng đợi; việc của tab đang hiện vẫn chờ lệnh người dùng; việc khoá bản vẽ khác chạy nền ngay (`Lenh.ChayNen`), chỉ chờ khi chính bản đó
  `CommandInProgress`. Không chạy lồng: `Lenh.DangSpec` (gói spec đang chạy) hoặc lệnh `PCCC*` đang chạy ở tab hiện thì chờ. Người dùng đang dở lệnh thì không in chữ vào dấu nhắc.
- `anh` trên bản nền vẫn từ chối (PlotEngine, `acedTrans` cần bản đang hiện); câu lỗi nay bảo AI kiểm bằng `doc` / `dem` rồi làm tiếp (`Spec.cs` `CanDangHien`, `TU_VUNG.md`).
- Test: `thu_gui.ps1` thêm ca bản vẽ 2 dở lệnh LINE, việc khoá bản 1 phải vẽ trong < 20 s. build.bat 7/7 OK; thu_mcp, thu_bot TAT CA DAT; chay_thu 215 DAT, 1 LOI cũ (Karaoke tầng 1 + 2, vung=30).
- thu_gui TAT CA DAT trên AutoCAD 2021 thật: bản vẽ 2 dở LINE (`IsQuiescent` false), việc khoá Drawing1 chạy nền 0 s. Sửa bộ test: (1) build.bat
  (`cai_dat /lai`) để lại liên kết bundle trong ApplicationPlugins nên AutoCAD của lần thử tự nạp bundle thật trước bản chép (lỗi PHX + ảnh xem trước 0 file):
  thu_gui gỡ tạm 3 liên kết, trả lại trong finally (bị ngắt thì đầu lần sau trả, file `%TEMP%\tkpccc_gui_lien_ket.txt`); (2) gửi LINE MỘT lần từ tiến trình riêng.
- Giới hạn: gói nền chạy trên luồng chính, gói lớn (rải cả tầng) làm tab đang thao tác khựng vài giây trong lúc chạy.
- Mã 26/11 của phiên khác chưa commit (`Cau.cs` TatTietKiemDien, `BotChat.cs`, `GiaoDienChat.cs`) để nguyên, không gộp vào commit này.

## 26/11 chiều: VÙNG BÁO CHÁY TESTBCHAY_20_11 + LUẬT "CỬA CHIA VÙNG" — XONG MÃ + TEST E34 (chưa review `cad-review`, chưa push)
- Bot chat, `07_CAD/04_KIEM_THU/file_cad_test/TESTBCHAY_20_11.dwg` (trục 1–9 / A–F): vẽ tay 31 vùng `PCCC_VUNG` bằng spec `12_KET_QUA/TESTBCHAY_20_11/cad/skills/b4a_vung.json`
  (chạy lại = xoá vùng cũ + vẽ lại). `vung_tu_dong` không dùng được ở bản này (block cửa `A$C…` trên layer `tuong`: cạnh vùng bám cung cánh).
  Hai lần đầu vùng mất giữa các lượt (Undo hoặc bản vẽ mở lại chưa lưu): đã nhắc người dùng Ctrl+S.
- Người dùng chốt: sảnh vào tách khỏi hành lang; hành lang có cửa ngang thì tách; ô nhỏ thông với phòng qua ô cửa có cánh là vùng riêng. Ghi ở
  `01_TRI_THUC_VE/nhan_dang/phong_vung.md` (mục Luật vùng + 2b). Plugin: (1), (2) đúng sẵn; (3) sửa `GopMatNho` (`cauCua`: hộp cung cánh phủ ≥ 80 % cầu
  thì không gộp, ô thành vùng riêng, in `o_nho_qua_cua=`), test E34. Karaoke 123 T2 vẫn 16 vùng (sảnh WC cánh tự do phủ 59 %: vẫn gộp).
- Chạy `PCCC_RAI` Enter mọi phòng trên bản chép TESTBCHAY: 34 vùng, khớp vùng tay; khác: buồng xí 1,4 x 1,85 m sau cửa (không vẽ bồn cầu) cũng ra vùng.
- Ca "Karaoke 123 tầng 1 + 2" vẫn LOI vung=30 — bản HEAD chưa sửa cũng ra 30, vùng trùng khớp: lỗi có sẵn, chưa xử lý.
- Lượt sau (người dùng: "vùng wc nhỏ trong phòng này, không được bao phòng này… tư duy lên"): WC nhỏ trong phòng KHÔNG VÙNG. Plugin: lọc
  `bo_wc_trong_phong=` (Rai.cs), `CungCua` nhận cánh polyline cung; test E35, E34 đổi kỳ vọng. Bản chép TESTBCHAY: 25 vùng, bỏ 8 ô WC.
  Gói vùng tay `b4a_vung.json` còn 25 vùng (bỏ 6 vùng ô WC + sảnh khối WC) — CHƯA chạy lên bản vẽ: TESTBCHAY không mở lúc đó; chạy lại file khi mở.
- Tiếp theo: chờ người dùng duyệt vùng TESTBCHAY rồi rải đầu báo; `cad-review` mốc này; build.bat (AutoCAD tắt) để plugin đang dùng có bản sửa.

## 26/11: CÂY 07_CAD ĐÁNH SỐ THEO HẠNG MỤC TÍNH NĂNG — XONG (build 7/7, test đạt trừ ca cũ bên dưới; chưa push)
Người dùng: "điều chỉnh danh mục theo thứ tự như folder lớn ở ngoài… kiểm soát từng tính năng trong plugin và bot chat (mỗi mục là 1 hạng mục tính năng)".
- `00_QUAN_LY_DU_AN/` (file này, LICH_SU, KE_HOACH, HUONG_DAN_SU_DUNG, `viec/` = `tien_do/` cũ) · `01_TRI_THUC_VE/` (= `skills/`) · `02_LUAT_VE/` (= `rule/`) · `03_DU_LIEU_VE/` (= `data/`) · `04_KIEM_THU/` (= `test/`).
- `module/` bỏ, chia thành 15 hạng mục `05_NEN_TANG` … `14_HUB` (bảng đủ ở `07_CAD/README.md`). Mỗi hạng mục: `cad/` -> TKPCCC.Cad.dll, `ui/` -> TKPCCC.UI.dll; `build.bat` và `chay_thu.ps1`, `thu_mcp.ps1`, `thu_ban_quyen.ps1` tự gom `??_*\cad\*.cs`, `??_*\ui\*.cs`.
- File nhiều tính năng tách theo ranh giới hàm (không sửa thân hàm): `Rai.cs` -> + `KhoangDam.cs`, `Tia.cs`, `LoaiTru.cs` (09), `DimRai.cs` (08), `Tuyen.cs` (11), `DayTay.cs` (10);
  `Lenh.cs` -> + `ThuVien.cs`, `DatThietBi.cs` (14), `BocKhoiLuong.cs` (13), `VungBaoVe.cs` (11); `Spec.cs` -> + `Truc.cs` (07); `BangBlock.cs` -> + `KhoiDongUi.cs` (05);
  `BotChat.cs` thành `partial class` -> `12_BOT_CHAT/` 5 mục con: `01_KHUNG_CHAT`, `02_MAY_AI_MODEL` (`MayAi.cs`, `DanhMucModel.cs` tách từ `GiaoDienChat.cs`), `03_PHIEN_LICH_SU` (`LichSu.cs`, `PhienAi.cs`), `04_DU_AN_SKILL` (`DuAnSkill.cs`, `ChonThuMuc.cs`), `05_DINH_KEM` (`DinhKem.cs`).
- Đường dẫn lúc chạy đã đổi: `Hub.cs` (WebView2 ở `13_YOUTUBE\webview2`), `Mcp.cs` (`..\01_TRI_THUC_VE\TU_VUNG.md`). Bundle, `bin/`, `build.bat`, `cai_dat.bat` giữ ở gốc 07_CAD (liên kết AutoCAD trỏ tới; build đã gọi `cai_dat /lai`).
- Tham chiếu cũ trong tài liệu, skill, agent, `09_SCRIPTS/kiem_lien_ket.py`, `00_QUAN_LY_DU_AN/STRUCTURE.md` gốc đã viết lại; `LICH_SU.md` (gốc + CAD) giữ nguyên đường dẫn cũ vì là nhật ký.
- Kiểm: build.bat 7/7 OK; chay_thu 1 LOI (ca Karaoke tầng 1 + 2, vung=30 — đã LOI từ trước, ghi ở mục 25/11 dưới); thu_mcp, thu_bot, thu_hub, thu_ban_quyen TAT CA DAT; kiem_lien_ket 0 lỗi; npm test 68/68; pytest 54/54. Chưa chạy thu_gui (AutoCAD thật).
- Việc dở của phiên "Điều chỉnh bot chat" (Hub.cs, cai_dat.bat, BotChat.cs, GiaoDienChat.cs, Lenh.cs, NhanVung.cs, Spec.cs chưa commit) đi kèm theo file sang chỗ mới.

## 25/11 (phiên gốc): CÂY REPO ĐỔI TÊN — `cad/` thành `07_CAD/`
Repo gốc đổi sang cây đánh số (`00_QUAN_LY_DU_AN/STRUCTURE.md`): `cad` → `07_CAD`, `data` → `03_DU_LIEU`, `knowledge` → `01_TRI_THUC`, `skills` gốc → `02_DIEU_KHOAN`,
`ket_qua` → `12_KET_QUA`, `file_cad_test` → `07_CAD/04_KIEM_THU/file_cad_test`. Cây bên trong `07_CAD/` giữ nguyên. Bản sao D: phải commit việc dở rồi `git pull`.
`.mcp.json` gốc trỏ `07_CAD/bin/TKPCCC.Mcp.exe` (đã build lại). Ca chay_thu "Karaoke 123 tầng 1 + 2" đang LOI (vung=30, cần 31) trên bản OneDrive.

## VIỆC 25/11 — QUÉT NHIỀU TẦNG: Ô X THÔNG TẦNG TẦNG TRÊN CHIẾU XUỐNG TẦNG NGAY DƯỚI: XONG MÃ + TEST (chưa push, chưa review `cad-review`)
- Người dùng (Bot chat, `hoc_bao_chay.dwg`, Karaoke 123 tầng 1 x 274–322 m + tầng 2 x 335–376 m ở y −100 m; tầng 2 là bản chép CHƯA LƯU của tầng 2 y −50 m,
  dời dy −49 390,8): tầng trên có X lỗ thông tầng, tầng dưới không có X thì vùng tầng dưới ở đó như tầng trên; (A-B)/4 tầng 1 bao sai.
- MÃ: `NhanVung.cs` `GomTenTang`/`SoTang` (tên mặt bằng, cả thuộc tính block), `CumPhong`, `TangCum`, `DoiTang`, `BoolVung`/`MatRegion`, `ChieuThongTang`;
  `Rai.cs` in `mat_bang_tang=`, khung trục chỉ áp cho cụm có phòng trong khung khi ≥ 2 tên tầng (trước: bỏ hết 16 phòng tầng 2), chiếu sau `LamGon`.
  Luật: `07_CAD/01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md` (gạch 25/11). Test E31 + phép kiểm bản chép Karaoke tầng 1 + 2 (tự dựng tầng 2 + tên như trên).
  `chay_thu` 212 phép + `thu_mcp` TAT CA DAT; bundle build (AutoCAD đang mở: tắt hẳn, mở lại mới nạp). Bản vẽ người dùng đã sửa bằng spec.
- 25/11 trưa (người dùng soát lại, Bot chat): (1) phòng (A-B)/3'-4 tầng 1 phải ôm sảnh trước WC: cánh cửa WC polyline 40 x 690 trên layer tường làm
  2A/P sảnh 0,49 < 0,5 → `GopMatNho` (a) lấy thêm bề rộng theo hộp bao (E33); (2) hành lang bám sát tường như người dùng sửa (49,88 m²): `ChieuThongTang`
  không `LamGon` lại mảnh; (3) "dim nhảy tùm lum": vùng chữ L rải một lưới theo hộp bao → `TachChuNhat` / `LuoiTach` / `VungDim` (`Rai.cs`) rải + dim từng
  mảnh chữ nhật (E32, `manh=`); dim thao tác `rai` gán kiểu như `PCCC_RAI`. Bản vẽ người dùng đã sửa (spec theo mảnh, xoá dim thừa 2F9AF, dim sảnh vẽ lại).
- CÒN: thang tầng 1 Karaoke (nét rời, vế cong) chưa nhận là thang bộ; mặt bằng xoay / không tên tầng thì không chiếu (shortcut). Chưa thêm 1 dòng vào
  skill `tkpccc-ve-cad` (ghi `07_CAD/.claude/` chưa được cấp quyền). BƯỚC TIẾP: `cad-review` (Opus max) mốc 23/11 (3) + 25/11, rồi push từ tab Terminal.

## VIỆC 23/11 (3) — HÀNH LANG BÊN, WC CÓ CHỮ > 60 m², MẶT CON WC, THANG NÉT RỜI: XONG MÃ + TEST (chưa push, chưa review `cad-review`); CÒN BUỒNG THANG HỞ
- Người dùng soát trường học khung 6 (bản chép `12_KET_QUA/HOC_BAO_CHAY/cad/hoc_bao_chay.dwg`, x 495–590 m): rải nhầm vào hành lang bên quanh sân,
  dải 1,65 m ngoài dãy văn phòng, buồng thang, WC. Đã sửa tay bản chép (spec `12_KET_QUA/HOC_BAO_CHAY/cad/skills/bo_hl_ben_thang_wc.json`).
  Người dùng: "plugin phải nhận diện được việc này". Luật + cách plugin làm: `07_CAD/01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md` (các gạch 23/11).
- MÃ: `Rai.cs` `HanhLangBen` (`bo_hanh_lang_ben=`), `TiLeDai`, mặt con WC (`bo_mat_con_wc=`), WC theo chữ tới 150 m²; `NhanVung.cs` `KhuChu`, `KhuWc`,
  nhãn "VS..." ngắn = WC, `ThangRoi` (thang nét rời). Test E28, E29, E30; `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; `build.bat` xong.
- Chạy lại `PCCC_RAI` khung 6 (accoreconsole, `12_KET_QUA/HOC_BAO_CHAY/cad/go_khung.ps1 -P1 490000,-205000 -P2 595000,-90000 -Xoa`): 58 -> 31 đầu báo;
  bo_hanh_lang_ben=15 (đủ), WC thêm 8,1 + 2 mặt con 6,8 / 16,8. (Dãy trên y > −111 m nằm ngoài khung trục nên lần chạy này không xét.)
- BƯỚC TIẾP: (1) buồng thang hở (2 chỗ cánh phải, vùng 35 m² = đoạn hành lang + chiếu nghỉ + vế thang + P. THIẾT BỊ / KHO dưới gầm thang;
  bản vẽ chỉ vẽ vế dưới): mô hình vế + vế đối xứng qua tay vịn + chiếu nghỉ tới tường; cắt dải hành lang bên khỏi mặt gộp theo đường mép trong
  của chuỗi; tách phòng có chữ tên theo khấc tường gần chữ. Dự kiến test E31. (2) `cad-review` (Opus max) cho mốc này rồi push.

## VIỆC 23/11 (2) — VÙNG DỪNG Ở NÉT ĐẦU TIÊN CỦA LAN CAN: XONG MÃ 23/11 chiều (phiên Claude Code, chưa push)
KẾT QUẢ: `LanCanKin` nhận lan can polyline kín dày 40–90 mm (cạnh ≥ 1,2 m); `GopMatNho` (c) gộp dải mặt cột – nét lan can kề MỘT phòng
(`NhanThem.LanCan`). Karaoke T2 hành lang dưới 35,53 m² (x tới 356655), 16 vùng / 20 ĐB; test E27 + kiểm 35,53 ở ca bản chép T2. Khung 3–6, QT
giữ số (k6 112 / 204; thử dày 20–300 mm thì k6 còn 98). Bot chat: mở PowerShell (`--tools ... PowerShell`), ảnh đã gửi hiện thu nhỏ trong bong
bóng, bấm mở ảnh gốc (`BongBong`, cả tin nạp từ lịch sử). Chưa chạy `thu_gui.ps1` (AutoCAD đang mở). Ô 14,58 m² (2C3D6) giữ tới 356715: chỗ đó
chỉ có mặt cột + nét 25E48 x 356715, không có nét ở 356615 (356615 là tâm cột).
DIM 23/11 chiều (người dùng: "dim hành lang không nằm ngang bằng đầu báo / đầu phun, trên hoặc dưới một khoảng vừa phải"): `KtLuoi` chuỗi dọc
hành lang 1 hàng lệch 1/4 bề rộng (tối đa 2 cỡ chữ; 1,8 m lệch 0,45 m). E25 đổi kỳ vọng. Luật `07_CAD/01_TRI_THUC_VE/ve/bao_chay/rai_dau_bao.md`.
Người dùng 23/11 (Bot chat, `hoc_bao_chay.dwg`): hành lang dưới Karaoke 123 T2 "hơi lố", vùng phải dừng ở nét đầu tiên của lan can / tường.
ĐÃ LÀM: xoá vùng 2C34D (x tới 356715 = nét ngoài lan can 25EC1) + 2 ĐB + 5 dim, vẽ lại vùng x 336915..356655, `rai BC_KHOI kt:true`: 2 ĐB 4945 | 9850 | 4945.
Luật: `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục 8; nguyên nhân + cách sửa: `07_CAD/01_TRI_THUC_VE/nhan_dang/tuong_cot.md` mục lan can.

## VIỆC 23/11 — KARAOKE 123 T2: SẢNH THÔNG TẦNG VÙNG RIÊNG + DIM HÀNH LANG: XONG 23/11 tối (phiên nhánh, chưa push)
KẾT QUẢ: (1) đường bao bản HEAD đã bám tường / ôm sảnh WC / chừa buồng xí, soát lại trên bản chép T2 không còn cạnh băng ngang (không sửa mã).
(2) Ô thông tầng: dấu X vẽ trên layer trục `19- TIM TRUC` (bị bỏ) + góc cửa kính hở nên trước đây không có vùng. Nay nhận dấu X cả trên layer bỏ
và layer thường lượt chỉ-tường (`NetBo`); `OXKhongRai`: ô X cỡ giếng (cạnh ≤ 4 m, ≤ 12 m²), dài hẹp (≥ 4 lần: khe QT 41,4 x 5 m), > 300 m² (khung 6
ô 19 x 32 m mẫu trống) vẫn không rải; còn lại = thông tầng, rải như vùng thường, in `thong_tang=N m2=..(dài x rộng)@tâm` + nhắc lắp ở ĐỈNH sảnh.
Ô không thành mặt kín thì `MatThongTang` dựng từ khung X + nét trong ô, khấc theo mép thang: Karaoke T2 61,78 m², 1 ĐB; tổng 16 vùng / 20 ĐB.
Dấu X từ nguồn mới chỉ nhận khi là thông tầng (khung 6 có 40 block ống thoát nước có X ~1 m). (3) Hàng hành lang đã đúng giữa (970 | 970, 900 | 900);
`KtLuoi`: vùng 1 hàng ≥ 2 thiết bị rộng ≤ 3 m thì chuỗi dọc đi ngay trên hàng; chuỗi ngang 1 lần ở cột thiết bị mà đường dim không qua cột (`TachCot`).
(4) Test E24, E25; mốc Karaoke T2 15 → 16 vùng (+ thông tầng). `chay_thu` + `thu_mcp` TAT CA DAT; bundle đã build. Khung 3–6 giữ số vùng như trước
(k5 26, k3 14 / 13, k4 T1 14, k6 112 / 204 ĐB), QT 25 / 57.
SỬA THÊM 23/11 trưa (người dùng xem trong AutoCAD: "nét hành lang chưa fix, xiên xẹo"; "rectang còn hở 1 khúc"):
- Hành lang trên lấn 140 mm vào tường suốt 33 m: `LamGon` gộp cạnh lan can thang hở 6,3 m về đường ngoài. Nay hai cạnh song song đều ≥ 3 m, lệch ≥ 0,1 m
  mà cạnh ngoài ngắn hơn cạnh trong thì GIỮ bậc (bám mặt tường, chỉ đoạn thang khấc ra mép lan can); bước tường / hốc trần 16/11 (cạnh ngoài dài hơn) vẫn
  gộp ra ngoài. E23 đổi kỳ vọng 27,16 → 26,15 m2 (cũ lấn tường).
- Ô 12,5 m2 hở với hành lang trên / dưới 2 dải 0,2 m (chỉ cầu khép khe đầu tường – cột): `GopMatNho` bước (c), SAU (b): dải ≤ 0,35 m, dài ≥ 1,5 m, không
  ký hiệu cửa, nối HAI phòng qua cầu → gộp vào phòng kề nhỏ nhất. Ô nay 14,58 m2 (2,7 x 5,4), khớp vùng tay người dùng 21/11 (354015..356615 x −54972..−49572).
  Làm trước (b) thì trường học khung 6 còn 98 vùng (gộp dây chuyền), nay giữ 112. Test E26: ĐÃ GỠ 23/11 chiều — nét vách x 7,2 hở đầu (cầu y 5 không khép
  vì đầu cột chạm nét ngoài thành chữ T xuyên) bị bỏ như nhánh cụt; `CacMat` bước 1d bịt đầu vách 2 nét → ô 14,56. Khung 3–6, QT, T2 giữ số.
- Khung 3–6 + QT giữ số vùng; chay_thu + thu_mcp TAT CA DAT; bundle build lại. ĐÃ rải lại tầng 2 trong AutoCAD người dùng (bundle mới, 13:20):
  16 vùng / 20 ĐB / 68 dim, toạ độ vùng khớp bản test.
- Lỗi cầu nối gặp lúc 13:20: sau `rai.ps1` (COM SendCommand) plugin chuyển việc vào `dang/` nhưng `SendStringToExecute("PCCC_SPEC ...")` không chạy,
  MCP báo quá giờ; COM `SendCommand("PCCC_SPEC\r<file dang>\r")` vẫn chạy được. Người dùng mở lại AutoCAD thì hết. Chưa tìm gốc (`plugin/Cau.cs` `Nhip`).
CÒN: push từ tab Terminal. Hành lang chữ L / lệch chưa có ca thử. Cầu nối kẹt sau SendCommand COM (trên).
(Kế hoạch gốc, để tham khảo:)
Ảnh người dùng: `12_KET_QUA/HOC_BAO_CHAY/anh/k4t2_nguoidung_23_11.png` (mặt bằng tầng 2, chạy bằng plugin CŨ trong AutoCAD: ô giao còn vùng riêng — đã sửa
bằng `GopMatNho` f49f1fd), `k4t2_truc_23_11.png` (tên trục F, E, D, 1, 1'', 1'). Luật đã ghi: `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục 7,
`07_CAD/01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md` mục Thang, giếng, lỗ thông tầng, `07_CAD/01_TRI_THUC_VE/ve/bao_chay/rai_dau_bao.md` mục Dim. Việc phải làm, theo thứ tự:
1. Soát lại đường bao phòng theo đường đỏ (bám tường, ôm sảnh WC, chừa buồng xí) trên bản chép tầng 2 (x 334000..379000, y −62500..−41500): bản hiện tại
   đã ra 15 vùng khớp vùng người dùng vẽ tay 21/11; so ảnh mới, chỗ nào còn kẻ băng ngang thì sửa.
2. Sảnh thông tầng (ô thang hở + khoảng trống bên phải x > 356515 ≈ trục giữa, y −62500..−49700; trong bản vẽ có dấu X lớn, nhưng log không có `o_x=`
   và hiện KHÔNG có vùng nào ở đó): dựng thành VÙNG RIÊNG, đường bao bám mép thang hở (đường đỏ khấc theo vế thang) + đường thẳng ranh với hành lang /
   ô x 354015..356515 (đường xanh dương). Hành lang dưới (35,28 m²) và ô 12,5 m² vẫn là vùng riêng như hiện tại (2 vòng đỏ người dùng = đầu báo ở đó).
   Ô X / lỗ thông tầng không còn "không rải" (chỉ giếng thang máy giữ không rải): rải như vùng thường + in một dòng nhắc "đầu báo / đầu phun lắp ở đỉnh
   sảnh thông tầng". Kiểm lại các ca thử ô X cũ trong `chay_thu.ps1` (o_x) và khung 3 (căn hộ 441: mẫu có 2 đầu báo ở khu thang + thông tầng).
3. Hành lang hẹp một hàng: đặt hàng đầu báo đúng giữa bề rộng (hiện đặt sát mức 0,5 m tới một tường — CÒN TỒN cũ ở `rai_dau_bao.md`); dim ngang
   tường–đầu báo–tường MỘT lần cho cả hành lang; không dim đè số, không dim vào tường / cột. Mã dim: `KtLuoi` (`Rai.cs`), `kt_gom`.
4. Ca thử cho 2, 3 trong `chay_thu.ps1`; `chay_thu` + `thu_mcp` TAT CA DAT (phép kiểm bản chép QT 25/57, Karaoke T2 15 vùng phải giữ — số vùng T2
   đổi vì thêm vùng thông tầng thì sửa mốc); build bundle; ghi file này + `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`; commit (không push).

## VIỆC 20/11 (3) — GOM TRI THỨC CAD THÀNH MỘT ĐẦU NGUỒN `07_CAD/01_TRI_THUC_VE/` (NHẬN DẠNG / VẼ / MẪU): XONG 21/11 (4 lô commit, chưa push)
KẾT QUẢ 21/11: `07_CAD/01_TRI_THUC_VE/`, `07_CAD/layer/` đã dời hết vào `07_CAD/01_TRI_THUC_VE/` (mục lục `07_CAD/01_TRI_THUC_VE/README.md`; `nhan_dang/` 7 file luật viết mới từ memory + hành vi mã;
`ve/` quy ước + layer, trục tường cửa, `bao_chay/` rải đầu báo, chuông nút đèn, dây zone; `mau/` 8 file bằng chứng). Mọi đường dẫn cũ đã sửa (build.bat, test,
kiem_lien_ket.py, chú thích .cs, ky_hieu.json, agent, SKILL, README, CLAUDE.md, 00_QUAN_LY_DU_AN/STRUCTURE.md). Skill `tkpccc-ve-cad` chỉ còn quy trình + trỏ tới nguồn.
14 memory luật CAD còn một dòng trỏ tới file mới (xoá memory bị chặn); memory mới `luat-cad-o-cad-skills`. Luật mới từ nay ghi vào `07_CAD/01_TRI_THUC_VE/`, không tạo memory.
Chưa có mã: vùng kẹp mặt tường bỏ cột lồi, bỏ nội thất lớn (ghi ở `07_CAD/01_TRI_THUC_VE/nhan_dang/tuong_cot.md`). Vị trí điện trở cuối (xa tủ hay cạnh đầu ra) còn hai nguồn mâu thuẫn:
`07_CAD/01_TRI_THUC_VE/ve/bao_chay/day_zone.md`, chốt khi làm VIỆC 20/11 (2) mục 4.
(Kế hoạch gốc 20/11, để tham khảo:)
Người dùng 20/11 tối: "đưa các data skill hay knowledge trong folder cad thành 1 đầu nguồn: nhận diện trục, vẽ trục, nhận diện tường cột, vẽ cột, vẽ đầu báo...
quy cách, kiến thức nhận diện và vẽ lại ... sau này phát triển MCP CAD vẽ PDF thành bản vẽ AutoCAD thì gọi chung skill. Gom folder hợp lí (folder skill nhận dạng,
folder skill vẽ cad), phân tầng chi tiết từng folder để sau vào thẳng đó sửa cho đỡ tốn token." Làm sau VIỆC 20/11 (2)? KHÔNG: làm việc này TRƯỚC (người dùng giao mới nhất),
rồi quay lại khung Karaoke.
Kiểm kê 20/11 (dòng): `07_CAD/01_TRI_THUC_VE/` 11 file ≈ 1 100 dòng (mau-thuyet-minh-pccc 447, hoc-ban-ve-mau-dwg 239, mau-ban-ve-pccc 81, so-do-nguyen-ly 80,
tu-duy-di-day-di-ong 53, di-day-bao-chay 39, hoc-video 35, tham-khao-mcp-hub 33, mau-rai-khoang-dam 27, mau-so-do-that 23, quy-uoc-ban-ve 16) + `01_TRI_THUC_VE/hoc/` 2 file;
`07_CAD/01_TRI_THUC_VE/TU_VUNG.md` 82 + `vi_du/`; `07_CAD/02_LUAT_VE/LUAT.md` 26; `07_CAD/layer/` 2; skill Claude `tkpccc-ve-cad` 64, `tkpccc-cad-console` 69; 5 agent; cộng ~25 file memory
của Claude (luật dây zone, khoang dầm, vùng, xoá vùng...) CHƯA có trong repo -> chép vào nguồn mới (memory chỉ còn 1 dòng trỏ tới).
Cây đề xuất (`07_CAD/01_TRI_THUC_VE/` = đầu nguồn duy nhất, mọi AI, skill Claude, agent, Bot chat, MCP trỏ vào; mỗi thư mục có README.md mục lục 1 dòng / file):
  07_CAD/01_TRI_THUC_VE/README.md            mục lục "việc gì -> mở file nào"
  07_CAD/01_TRI_THUC_VE/TU_VUNG.md           giữ chỗ (build.bat, Mcp.cs, test trỏ tới)
  07_CAD/01_TRI_THUC_VE/nhan_dang/           ĐỌC bản vẽ (DWG hoặc PDF) ra dữ liệu: truc.md · tuong_cot.md (2 nét, hatch, cột chữ I, cột lồi -> kẹp mặt tường) ·
                                  cua_thang.md (cửa, thang bộ, thang máy, ô X, WC) · phong_vung.md (dựng phòng, khu không rải, hiên, mái che, nội thất) ·
                                  dam_khoang.md (dầm, khoang, mái kèo) · ky_hieu.md (block thiết bị có sẵn, tên lạ) · pdf.md (tỉ lệ, nhập, kiểm tỉ lệ)
  07_CAD/01_TRI_THUC_VE/ve/                  VẼ: quy_uoc.md (layer, cỡ chữ, màu; gộp quy-uoc-ban-ve + layer/) · truc.md · tuong_cot_cua.md ·
                                  bao_chay/ (rai_dau_bao.md, khoang_dam.md, day_zone.md, chuong_nut_den.md, so_do.md) · chua_chay/ (sprinkler, ống) · thuyet_minh.md
  07_CAD/01_TRI_THUC_VE/mau/                 BẰNG CHỨNG học từ bản mẫu (hoc-*, mau-*): chỉ ghi quan sát + số liệu, luật rút ra thì chuyển lên nhan_dang/ hoặc ve/
  07_CAD/01_TRI_THUC_VE/vi_du/               giữ
  07_CAD/02_LUAT_VE/LUAT.md, 07_CAD/03_DU_LIEU_VE/     giữ (luật nối quy chuẩn; dữ liệu máy đọc). 07_CAD/01_TRI_THUC_VE/ -> xoá sau khi chuyển hết, sửa mọi chỗ trỏ tới.
Chỗ phải sửa khi dời file (git grep 20/11): build.bat (mau-thuyet-minh-pccc.md, TU_VUNG.md), test chay_thu.ps1, 09_SCRIPTS/kiem_lien_ket.py, .gitignore,
chú thích trong 07_CAD/module/plugin/*.cs (DayBc, BangMb, Lenh, Rai, TienIch, SoDo, Spec, KienTruc), Mcp.cs, 03_DU_LIEU_VE/ky_hieu/ky_hieu.json, agent cad-*, 2 SKILL.md,
07_CAD/README.md, 07_CAD/CLAUDE.md, 00_QUAN_LY_DU_AN/STRUCTURE.md, 00_QUAN_LY_DU_AN/KE_HOACH_TONG.md. Kiểm xong: `python 09_SCRIPTS/kiem_lien_ket.py`, chay_thu + thu_mcp TAT CA DAT.
BƯỚC TIẾP: tạo cây + README; tách nội dung từng file cũ vào đúng file mới (không bỏ sót dòng, chép nguyên văn phần quy chuẩn); chép luật từ memory;
sửa đường dẫn; kiểm; commit (không push). Làm theo lô nhỏ, mỗi lô một commit, để dừng kịp khi hết hạn mức.

## VIỆC 20/11 (2) — HỌC RẢI BÁO CHÁY THEO BẢN MẪU (07_CAD/04_KIEM_THU/file_cad_test/TESTBCHAY_20_11.dwg): KHUNG 5 XONG; KHUNG 3, 4, 6 XONG (LỖI 4–10, E15–E21); TẠM DỪNG theo lời người dùng; còn KHUNG 7, 8
Người dùng (20/11, chép ý): mỗi khung rectang = 1 công trình mẫu vẽ báo cháy đã thẩm định, là CHUẨN, phải tư duy như nó.
1. Copy các block mặt bằng mẫu ra chỗ trống (KHÔNG sửa bản gốc), explode, rồi vẽ vùng rải báo cháy.
2. Vùng kẹp sát mặt tường: tường 200 có cột 300 lồi ra 100 thì vùng chạy thẳng theo mặt tường 200, không bao phần cột lồi.
   Nội thất trong phòng: không bao (hoặc bao rồi nhận ra nội thất thì xoá), chỉ bao tường phòng.
3. Rải thử đầu báo, chuông, nút nhấn; đối chiếu bản mẫu (bản gốc có sẵn thiết bị). Không khớp: ghi lý do, rút logic, sửa logic vùng / rải cho đúng.
4. Xong mục 3 mới sang dây báo cháy: vẽ thử, đối chiếu mẫu, học logic. Điện trở cuối đặt xa tủ TTBC (tiết kiệm dây).
Luật riêng việc này: 5 giờ tới 95 % thì ghi file này + `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`, commit, KHÔNG push, tự làm tiếp sau reset không hỏi.
Ngữ cảnh phiên > 40–45 % thì làm xong task đang dở rồi chuyển sang phiên nhánh ngữ cảnh sạch. Có gì không hiểu thì hỏi người dùng.
ĐÃ LÀM (20/11 tối): bản đồ 8 khung, cách chép / explode / chạy PCCC_RAI qua COM, kết quả khung 5: `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md` (ĐỌC TRƯỚC).
- Lỗi 1 đã sửa: layer tên tường chỉ chứa block cửa -> "Enter mọi phòng" ra 0 vùng (`NhanVung.cs` MatChon lùi về mọi nét); test `chay_thu.ps1` ca 15.
  Bundle chưa build lại (AutoCAD đang mở bản chép; `build.bat` đổi tên DLL cũ được, AutoCAD mở lại mới nạp).
- Khung 5 sau sửa: 30 vùng, 50 đầu báo nhiệt; mẫu 62. 21 / 30 vùng khớp số; mẫu dày hơn ở phòng hẹp (bước ≈ 4–4,5 m, cách tường ≤ ≈ 2,5 m).
NGƯỜI DÙNG CHỐT 20/11 tối: giữ TCVN 7568-14:2025; bản mẫu chỉ là chuẩn tham khảo cách rải + cách chia vùng (không rải dày theo 5738).
ĐÃ LÀM 21/11 sáng: (1) build bundle xong. (2) Lỗi 2 hành lang vỡ vùng ĐÃ SỬA (không phải nét `xref`: khe ngang hành lang giữa tường ngăn thẳng hàng
hai bên + má cửa phòng; cánh cửa vẽ bằng ELIP chưa nhận là cửa): `CacMat` bỏ "khe xuyên", `GomCua` nhận elip; test E12, E13; luật ở
`07_CAD/01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md`; kết quả + lệch còn lại ở `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md`. Khung 5 nay 26 vùng, 50 đầu báo; hành lang tây
1 vùng, 2 lối phía nam có vùng. Bản chép đang có vùng + đầu báo plugin của lần chạy cuối (xoá: `xoa l "PCCC_*" hop [386000,-49000,450000,-25000]`).
Gỡ lỗi bằng accoreconsole trên bản lưu: kịch bản mẫu ghi trong `hoc-bao-chay-ban-mau.md` mục Cách làm.
(2b) XONG 21/11: khung 5 chuông / nút / đèn / điện trở cuối đã đếm + đối chiếu vùng (quan sát ở `07_CAD/01_TRI_THUC_VE/ve/bao_chay/chuong_nut_den.md`, số liệu
`hoc-bao-chay-ban-mau.md`). Plugin chưa tự đặt chuông, nút, đèn: chờ thêm khung để tách luật chung. Script đếm thiết bị mẫu theo vùng plugin:
`12_KET_QUA/HOC_BAO_CHAY/cad/tb_khung.ps1` (hộp khung 5 viết cứng trong script, sửa toạ độ khi sang khung khác; cột `cach_mep` tính sai, đừng dùng);
`go_k5.ps1` = gỡ lỗi PCCC_RAI khung 5 trong accoreconsole.
BƯỚC TIẾP: (3) lần lượt khung 3, 4, 6, 7, 8 (khung 2 đã học): chép + explode block mặt bằng ra y −50 m (`chep_no.ps1`), PCCC_RAI Enter mọi phòng, đối chiếu
vùng + số đầu báo + chuông / nút / đèn với mẫu; kiểm luật kẹp tường bỏ cột lồi + nội thất trên khung có cột (trường học, nhà ở XH);
rút luật chung chuông / nút / đèn rồi mới làm lệnh tự đặt; (4) mục 4 dây + điện trở cuối.
21/11 trưa (người dùng khoanh đỏ 2 chỗ thiếu góc): LỖI 3 ĐÃ SỬA — nét trong block cửa (khuôn, cánh) không làm tường nữa (cờ `TrongCua`, test E14);
lối trục 3 đủ tới tường đáy, hành lang đông đủ từ vách cửa x 433170. Khung 5 nay 26 vùng, 51 đầu báo (bản chép đã lưu với kết quả này).
Người dùng 21/11: vùng + cách dim báo cháy để đầu phun DÙNG KÉ, không tốn thêm lần gọi: spec `rai` `kt:true` nay dim theo trang Cài đặt như `PCCC_RAI`
(một nguồn: mặc định chuỗi, không chéo); `kt:"cheo"` ép chéo góc. Đã thử khung 5: 1 lệnh `rai SPR_DAU_DOWN l PCCC_VUNG hop ... kt:true` ra 82 đầu phun / 26 vùng, 451 ms.
Chưa làm: bảng TCVN 7336 nguyên văn chưa có trong `01_TRI_THUC_VE/` nên đầu phun vẫn phải truyền `s`, `dt`; phòng bị bỏ khi rải báo cháy (WC, thang, sảnh thang)
không có vùng: NGƯỜI DÙNG CHỐT 21/11 không cần vùng đầu phun cho các phòng này (giữ nguyên, không dựng thêm).
(3) KHUNG 3 CĂN HỘ 441 TẦNG 1 XONG 21/11 chiều (phiên nhánh "Báo cháy (tt)"): LỖI 4 ĐÃ SỬA — block xref gom mọi cửa của tầng (layer `...NA_09. CUA`, hộp cả
mặt bằng) bị coi là MỘT cửa ⇒ mọi khe 3–12 m "có cửa trong khe", khép giả cắt phòng (8 vùng vụn). `GomCua`: hộp rộng cả hai chiều > 3,5 m không lấy (test E15).
Nay 12 vùng / 13 đầu báo khói, mẫu 10. Lệch còn lại + quan sát thiết bị: `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md` mục Khung 3. Tầng lửng: 11 / mẫu 9; NGƯỜI DÙNG CHỐT 21/11: sảnh thang máy chỉ không rải khi trong buồng đệm / buồng thang, còn lại rải theo mẫu: ĐÃ SỬA `Rai.cs` (≤ 2 cửa hoặc chứa thang bộ),
test E16. Khung 3 nay tầng 1 13 vùng / 14 ĐB (mẫu 10), tầng lửng 12 / 12 (mẫu 9), thừa do lệch đã ghi. Người dùng 21/11: dừng ở 98 % hạn mức 5 giờ, tự làm tiếp sau reset.
Chép khung 3: T1 = block `T1` handle 50D0 (48 đối tượng, phải nổ thêm block kiến trúc lồng `A$Ca48bff2d`: `no.ps1`), T2 = 50D1; đã chép ra y −50 m.
Script mới trong `12_KET_QUA/HOC_BAO_CHAY/cad/`: `go_khung.ps1` (PCCC_RAI 1 khung trong accoreconsole, in log, plot PNG khung; `-Src` thư mục mã tạm có log gỡ lỗi,
`-Hop` ghi cầu khép khe trong hộp), `rai.ps1` (PCCC_RAI qua COM, có ZOOM trước: không zoom thì chọn cửa sổ ra 0 vùng), `tim_block.ps1`, `no.ps1`, `luu.ps1`.
(3) E16 XONG 21/11 15:10: lỗi ở ca thử (cung thứ 3 quét 270°, không phải cánh cửa ⇒ sảnh chỉ 2 cửa = buồng đệm, bị bỏ). Mốc thời gian bản vẽ thật nâng 15 s
(chạy riêng 9,7–9,9 s; cả bộ test máy bận 11–13 s; sau `BoHatchNo` còn 7,8 s).
(3) KHUNG 4 Karaoke 123 XONG 21/11 chiều: 3 lỗi vùng đã sửa (chi tiết `07_CAD/01_TRI_THUC_VE/mau/hoc-bao-chay-ban-mau.md` mục Khung 4): LỖI 5 hatch tường đã nổ thành nét 45°
(`BoHatchNo`, E17), LỖI 6 ô giao hành lang ≤ 2 x 1,8 m bị `PhongThat` bỏ im lặng (E18), LỖI 7 lan can / mép sàn 2 nét layer thường quanh buồng thang hở (`LanCan`, E19).
Người dùng nhắc lại 21/11: "sảnh thang máy thì không, sảnh tiếp tân hoặc sảnh thì có" ⇒ phòng có chữ SẢNH (không THANG) / TIẾP TÂN / LỄ TÂN luôn rải (E20).
Tầng 1 15 vùng / 20 ĐB, tầng 2 17 vùng / 20 ĐB (BC_KHOI); mọi đầu báo + đèn của mẫu nằm trong vùng plugin. Đầu phun 1 lần gọi: 69 + 63 đầu. Bản chép tầng 1 nguyên
(còn hatch nổ) ở y −100 m. Bundle CHƯA build lại (AutoCAD đang mở `hoc_bao_chay.dwg`, chưa lưu kết quả rải GUI cũ ở y −100 m: xoá `PCCC_*` hộp đó trước khi rải lại).
(3) KHUNG 6 TRƯỜNG HỌC XONG phần vùng 21/11 tối (chi tiết `hoc-bao-chay-ban-mau.md` mục Khung 6): LỖI 8 chữ PHÒNG BỘ MÔN khớp PHÒNG BƠM (E21),
LỖI 9 `CumChinh` bỏ nhà thi đấu (cụm trong khung trục nay giữ; CHƯA có ca thử riêng), LỖI 10 lan can polyline hở (`LanCan`). 110 vùng, mọi đầu báo + điện trở
cuối của mẫu nằm trong vùng; đầu phun 1 lần gọi 891 đầu. Bản chép khung 6 ở y −200 m (KHÔNG dùng −50 m: block kéo xa, đè khung 7–8).
NGƯỜI DÙNG DẶN 21/11: làm xong trường học thì TẠM DỪNG (không tự sang khung 7, 8). Người dùng trả lời: phần y 60–102 m của khung 6 (mẫu không có thiết bị) là NGOÀI PHẠM VI; không sửa mã (quét chọn đúng phạm vi).
KHI LÀM TIẾP (người dùng bảo): ca thử cho LỖI 9; khung 7 (nhà ở XH: tìm block bằng `tim_block.ps1 -Min 50`, tên `MB TẦNG 1`, `A$Cbe9093c8`), 8 (Karaoke 991:
`A$C1b64d7a5`, `A$C473f3ffb`). Trước khi chép: lấy hộp bao block (COM `GetBoundingBox`), chọn độ dời không đè khung khác. Quy trình: `chep_no.ps1` → lưu →
`go_khung.ps1 -P1 -P2 -Ten kN -Build` → `xuat.ps1` (đặt `XUAT_X0/X1/Y0/Y1`) + `khop.py file,x0,x1,dy,y0,y1` → `go_khung -Diem` gỡ chỗ thiếu vùng →
ca thử tái hiện → sửa → `chay_thu` + `thu_mcp`. Bundle CHƯA build lại (AutoCAD đang mở `hoc_bao_chay.dwg`).
XONG 23/11 (việc dở dưới): `GopMatNho` + `GomVatDung` (`NhanVung.cs`, gọi ở `Rai.cs` sau `PhongThat`; luật bước 2b `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md`).
Tầng 2 Karaoke 123 (accoreconsole, bản chép y −50 m, xoá PCCC_* trước: `go_khung.ps1 -Xoa`): 15 vùng = số vùng người dùng vẽ; dãy giữa 32,00 + 32,00, dãy dưới
28,12 + 27,23, phòng góc phải 32,56 m² khớp vùng người dùng (lệch ≤ 0,1 m²); hành lang trên 1 vùng 64,58 m² (người dùng 59,4: vẽ chữ nhật đơn giản); lối dọc trái
9,72 + hành lang dưới 35,28 riêng như người dùng. Dãy trên (người dùng chưa sửa tay) nay cũng bao sảnh WC: 27,5 / 28,1 / 27,3 / 25,1 / 27,3 m². Buồng xí phòng góc phải
(bồn cầu nổ rời, không tên WC) nhận bằng hình kín cỡ bồn cầu, không gộp. Test E22, E22B, E23 mới, E18 đổi kỳ vọng (ô giao gộp vào hành lang: 18 m²);
`chay_thu` + `thu_mcp` TAT CA DAT; bundle đã build (AutoCAD đang mở: tắt hẳn rồi mở lại để nạp). E23 chưa tái hiện được cầu cắt hành lang giữa 2 mặt cột
(chỉ xảy ra khi plugin nhận cột một phía), luật gộp hành lang kiểm trên Karaoke thật.
CHẠY LẠI CÁC KHUNG 23/11 (người dùng bảo), bản trước gộp (b650704) → bản mới: khung 5 26 → 26 vùng (gộp 10 sảnh), khung 3 T1 14 → 14, T2 13 → 13,
Karaoke 123 T1 15 → 14, T2 17 → 15, trường học khung 6 110 → 112 (hành lang nối thành dải dài; đèn mẫu ngoài vùng bớt 4, đầu báo nhiệt ngoài vùng không đổi).
Quyết Thắng (`kb9.scr` → `qt_maikeo_9.dwg`) phát hiện HỒI QUY CÓ TỪ TRƯỚC: 12 vùng / 20 ĐB thay vì 25 / 57, do commit 1bd93ea (21/11, khe xuyên) tính vạch
đầu tường 0,2 m là chữ T. ĐÃ SỬA (`dauXuyen`: nét chữ T ≥ 0,15 m mỗi phía), QT lại 25 / 57. `chay_thu.ps1` thêm 2 phép kiểm trên bản chép (chỉ chạy khi máy có
file trong `12_KET_QUA/`): Quyết Thắng 25 vùng / 57 ĐB, Karaoke 123 tầng 2 15 vùng. Script so khung: scratchpad phiên (`chay_khung.ps1`), không lưu repo.
VIỆC DỞ ĐẦU TIÊN (21/11 tối, người dùng tắt máy; XONG 23/11, xem trên): người dùng chỉ cách rải tầng 2 Karaoke 123 (luật mục 6 "Soát" trong `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md`):
(a) gộp mặt nhỏ bị `PhongThat` bỏ (sảnh trước cửa WC, ≤ ~6 m², KHÔNG chứa bồn cầu) vào phòng kề chung cạnh là cầu khép khe / cửa (không phải nét tường thật);
(b) vùng nhỏ ≤ 4 m² (ô giao hành lang) chung cạnh cầu với vùng lớn: gộp vào vùng lớn nhất. Gộp đa giác: chèn đỉnh lên cạnh của nhau, bỏ cặp cạnh ngược chiều trùng nhau,
nối lại. Cần kiểm bồn cầu trong buồng xí nhận được không (block xref tên lạ). Ca thử mới rồi chạy lại tầng 2 (bản chép y −50 m, x 334000..379000, y −62500..−41500)
so ảnh người dùng. Bundle ĐÃ build bản d4ac42e + nạp; `hoc_bao_chay.dwg` đã lưu có 17 vùng tầng 2 (người dùng tự sửa vùng dãy giữa + dưới trên AutoCAD).
Lỗi chưa sửa (khung 3, ghi ở file mẫu): khe 2,8 m giữa 2 nắp tường ở cột trục 3 (cột = khe hở tường) khép
ngang P.104; WC block xref tên vô nghĩa không nhận; ô X lỗ thông tầng lẫn dải bồn cây không bỏ.

## VIỆC 20/11 — DẠY PLUGIN PHÂN VÙNG NHƯ AI (xưởng mái kèo): MÃ L1, L2, L5, L5b, L6, L7, L8: BUILD + TEST ĐẠT + COMMIT (chưa push); BẢN CHÉP 25 VÙNG = ĐÁP ÁN, 57 / 55 ĐB
LƯỢT 9 (20/11 tối, phiên nhánh tự chạy sau reset): L7. `NhanVung.cs` `GomKhu`: block tên THANG BỘ / STAIR, hoặc `HinhBac` (≥ 6 đoạn song song dài bằng nhau 0,6–2,5 m,
cách đều 0,2–0,4 m; hộp 0,8–8 m, ≤ 50 m²; nhớ theo định nghĩa block + tỉ lệ + góc) → hộp bao vào `NhanThem.ThangBo`. Thang Quyết Thắng là block tên vô nghĩa `fsdff`
(bậc 250 mm, layer "3H"). `Rai.cs` sau `LamGon`, chỉ hệ BC: hộp chứa tâm trong vùng, cạnh cách cạnh vùng ≤ 0,3 m nắn ra sát tường (`NanHop`), trừ bằng Region (`KhoetHop`,
trừ xong không còn đúng 1 vòng thì không khoét) (`khoet_thang=`); hộp ≥ 50 % phòng = buồng thang, bỏ cả phòng (`bo_buong_thang=`). Ca 14 thêm block thang 9 bậc trong phòng
làm việc (kiểm `khoet_thang=1 m2=2.2`, vùng 45,8 m²). build + `chay_thu` + `thu_mcp` TAT CA DAT (bản vẽ thật dựng phòng 9,5 s, như trước). Bản chép (`kb6.scr` →
`qt_maikeo_6.dwg`, ảnh `anh/so_dap_an_1.png`): `khoet_thang=1 m2=7.3`, phòng giữa nhà văn phòng 2 còn 45,8 m², 8 đỉnh vuông góc trùng đáp án AI; vẫn 25 vùng, 57 ĐB.
BƯỚC TIẾP: `cad-review` (Opus max) diff `bc88a99^..HEAD`, sửa mục CHẶN; người dùng push từ tab Terminal. Sau đó VIỆC 20/11 (2).
LƯỢT 10 (20/11 tối, cùng phiên nhánh): `cad-review` (Opus max, agent general-purpose đọc `07_CAD/.claude/agents/cad-review.md` vì agent CAD không nạp từ gốc repo) xong:
chay_thu 174 phép TAT CA DAT, thu_mcp 11 TAT CA DAT; **4 CHẶN, 5 NÊN SỬA, 7 GHI CHÚ** (báo cáo đủ, có hình học từng ca thử: `12_KET_QUA/QUYET_THANG/cad/thu_maikeo/review_L1_L8.md`,
không commit). DỪNG vì hạn mức TUẦN 95 % (reset 21/11 05:00 giờ máy), chưa sửa CHẶN nào. CHẶN (sửa theo thứ tự, mỗi mục thêm ca thử vào `chay_thu.ps1`):
1. L1 `NhanVung.cs` CacMat (khoảng dòng 910, 922, 984; `TachCot` 530–549): khe có một đầu là nét cột không còn khép → phòng hở, mất hẳn, MỌI loại trần.
   E1: xưởng 18 x 24 m, cột 400 x 400 hai tường dọc bước 6 m (mặt ngoài cột = mặt ngoài tường), tường 2 nét 200 giữa cột, khoang cửa cuốn 6 m tường nam để trống,
   CoTran: trước mốc 424,8 m² / 6 ĐB, nay `vung=0` (có block CUA_CUON trong khe thì vẫn đúng). E8: tường nam 5 trụ polyline kín 1000 x 220, cửa sổ 1,5 m trống,
   3 tường còn lại polyline hở 2 nét: trước 56,53 m², nay 0. Sửa: chỉ chặn khép khe nét cột khi khe KHÔNG thẳng hàng nét tường thường nào (ô giả giữa lòng xưởng);
   khe trên đường tường (tường–cột–khe–cột–tường) khép như cũ; ứng viên cột thêm tỉ lệ cạnh (trụ 1000 x 220 không phải cột). Phải giữ E2 CoTran đúng 40 / 42 m².
2. L6 `Rai.cs` (khoảng 1860–1869): không xét "mép ngoài không có tường" → phòng / hành lang hẹp có cột trong tường ngoài bị bỏ. E2: văn phòng 20 x 8 m tường 1 nét,
   hành lang 2 m dọc tường nam, 3 phòng 7 x 6, 7 x 6, 6 x 6 m phía bắc, cột 300 x 300 trên tường nam và bắc bước 5 m; MaiKeo h 3,5: `bo_hien=2 m2=35.9,39.8` (CoTran 4 phòng 5 ĐB).
   Sửa: chỉ bỏ khi mép ngoài giữa các cột không có nét song song cách 0,1–0,4 m (tường) hoặc có chữ HIÊN; còn lại chỉ báo `hien_nghi=`. E2 làm ca âm.
3. L5 theo khoang `Rai.cs` (khoảng 1967–1974, cùng gốc 1844): bỏ cả khoang chạy hết bề rộng xưởng vì có chữ mái che. E3: xưởng 24 x 48 m, cột x = 0, 20, 24 m bước 6 m,
   dải mái che x 20–24 m không tường ngăn, chữ "MAI CHE" tại (20,8; 21) m, MaiKeo h 9: `bo_khoang_khu_ten=1 m2=144` (120 m² là xưởng, mất 3 ĐB). Sửa: chỉ bỏ khoang chứa chữ
   khi là khoang đầu / cuối theo phương chia và hẹp hơn khoang trung vị, còn lại giữ + báo; ngưỡng bỏ cả phòng 500 m² (dòng 1844) thêm điều kiện hình dải hoặc hạ.
4. `Rai.cs` (khoảng 1522) nhánh MaiKeo đặt `khoangDam = true` → phòng < 9 m² sát nhau gom như khoang dầm nhỏ, rải chung 1 lưới, ĐB nằm trên tường chung, dấu X sai.
   E5: hai phòng 2,8 x 3 m chung tường 1 nét, MaiKeo h 9: 1 ĐB tại x 2,8 m (CoTran 2 ĐB). Sửa: bỏ `khoangDam = true` ở nhánh MaiKeo (hoặc chỉ gom khoang của `khoangChia`).
NÊN SỬA (để sau CHẶN): L8 `TenPhong` giữ phòng có chữ PHÒNG trong hình chi tiết (lỗi 16/11 quay lại); `DuongViKeo` mượn hàng cột xưởng bên cắt phòng họp 15 x 15 m;
L5 bỏ phòng bơm nằm trong nhà (luật chỉ nói phòng bơm đứng riêng); L5b bỏ kho có chữ "KHO" và lan sang kho không sát mái che; L1 `khongNoi` không có phép kiểm nào.
Chưa kiểm: `HinhBac` nhận nhầm block khác (chỉ suy từ mã). Commit 7cbb70e (phiên khác, MatChon dựng lại bằng mọi nét liền) không thuộc mốc review.
BƯỚC TIẾP (tự làm sau 21/11 05:00, không hỏi): `get_usage` (tuần < 95 %, 5 giờ < 95 %) → sửa CHẶN 4 → 2 → 3 → 1 (nhẹ tới nặng), mỗi mục build + `chay_thu` + `thu_mcp`
TAT CA DAT; chạy lại bản chép (`kb6.scr` chép thành `kb7.scr`, DWG ra `qt_maikeo_7.dwg`) phải còn 25 vùng / 57 ĐB; ghi LƯỢT 11, commit, KHÔNG push.
LƯỢT 11 (21/11 sáng, cron tự chạy sau reset tuần): SỬA XONG 4 CHẶN. build + `chay_thu` (thêm bản vẽ kb7 6 ca review, mỗi ca một dấu mốc `==Ex==`) + `thu_mcp`
TAT CA DAT; bản vẽ thật dựng phòng 9,7 s (ngưỡng 10 s, trước 9,5–9,6 s). Bản chép `kb7.scr` → `qt_maikeo_7.dwg`: 25 vùng, 57 ĐB như trước, ảnh `anh/so_dap_an_1.png`.
- CHẶN 4 `Rai.cs` khoang dầm: MaiKeo chỉ gom khoang vì kèo (`khoangChia`) dưới ngưỡng, phòng nhỏ rải riêng. Ca E5: 2 phòng 2,8 x 3 m → 2 ĐB.
- CHẶN 2 `Rai.cs` `MepHien`: hiên phải có mép trong (sát phòng thật, không tính dải hẹp khác) là tường nét đôi ≥ 50 %, mép ngoài nét đôi ≤ 80 % (QT viền mái
  2 nét phủ 34–50 %, mép trong 54–99 %); không đạt thì `hien_nghi=`, vẫn rải. Cần `NhanThem.Doan` (nét đã dựng mặt). Ca E2 (tường 1 nét, cột trong tường ngoài):
  đủ 4 phòng. Ca 14: nhà văn phòng thêm tường trong (tường 2 nét), số L7 đổi thành `khoet_thang=1 m2=1.8`, vùng 40,76 m².
- CHẶN 3 `Rai.cs`: phòng có chữ khu chỉ bỏ khi ≤ 100 m² hoặc ≤ 500 m² hình dải (2A/P ≤ 6 m); MaiKeo chỉ bỏ khoang đầu / cuối theo phương chia nhỏ hơn
  0,9 x diện tích khoang trung vị (QT khoang mái che 75,9 m² hình chữ L dài 10,3 m theo phương chia, nên không đo theo bề rộng), còn lại `chu_khu_khoang_giua=`. Ca E3.
- CHẶN 1 `NhanVung.cs` `CacMat`: nét cột thẳng hàng VÀ chạm (≤ 50 mm) nét tường thường thì khép khe như tường (lần đầu tra theo toạ độ toàn bản vẽ thì QT
  lại ra ô giả: 39 vùng / 70 ĐB, nên phải xét chạm); khe có đầu là nét cột làm "khe song đôi" (`capCot`) cho khe tường; `GhiCotUng` bỏ hộp cạnh dài > 2,5 x cạnh ngắn.
  Ca E1 (cửa cuốn 5,2 m để trống giữa 2 cột, tường 2 nét): 415,36 m²; E8 (trụ polyline kín 1000 x 220): 58,71 m²; E2 CoTran giữ 40 / 42 m².
LƯỢT 12 (21/11 trưa, người dùng "Sửa lỗi đi"): SỬA XONG 5 NÊN SỬA review L1–L8 (commit cùng lượt, chưa push).
- L8 `CumChinh(..., giu, ganTen)`: phòng có tên chỉ giữ khi hộp bao cách cụm lớn ≤ `TEN_PHONG_GAN_M` 10 m (ca 14 văn phòng cách 4 m giữ; E4 chi tiết cách 20 m bỏ);
  chữ "PHÒNG CHÁY" không là tên phòng.
- `DuongViKeo`: phòng có `TenPhong` không chia; lượt mượn chỉ đếm cột trong bề ngang phòng nới thêm một bề ngang (E9 không chia; E9B xưởng kề bên vẫn mượn được).
- L5 phòng bơm: chỉ bỏ khi không thuộc cụm mặt bằng chính (cụm tính không kể phòng có chữ khu khác); trong nhà thì `phong_bom_trong_nha`, vẫn rải (E10).
- L5b: `NhanThem.TenChu` (chữ ≥ 3 chữ cái, điểm chèn) chặn bỏ theo mái che: KHO 1 / KHO 2 giữ (E11); kho không chữ (ca 14) vẫn bỏ.
- Test: kb7 thêm E4, E7 (L7: khoét, buồng thang, thang giữa phòng không khoét), E9, E9B, E10, E11. thu_mcp TAT CA DAT.
  chay_thu 187 phép TAT CA DAT (lần cuối bản vẽ thật 9,7 s; hai lần trước 10,0–10,07 s, bản HEAD đo xen kẽ cũng 9,9–10,0 s: ngưỡng 10 s sát biên, do máy).
- Bản chép QT (`kb8.scr`, đầu vào `qt_maikeo.dwg` → `qt_maikeo_8.dwg`): dòng lệnh y hệt kb7, 25 vùng / 57 ĐB.
CÒN: `HinhBac` nhận nhầm block khác chưa thử; ngưỡng 10 s của phép đo bản vẽ thật sát biên (lúc trượt lúc đạt).
BƯỚC TIẾP: người dùng push từ tab Terminal; rồi việc người dùng giao.
LƯỢT 5 (người dùng "Làm L6"): `Rai.cs` khối Enter mọi phòng, sau L5: hiên = dải hẹp (rộng TB 2A/P ≤ 3 m, ≤ 200 m²) có ≥ 2 cột (`nhanThem.Cot`) nằm trong / cách viền
≤ 0,6 m mà cột đó không sát phòng khác còn lại → bỏ (`bo_hien=`). CHỈ chạy với `LoaiTran MaiKeo`: chạy mọi chế độ thì `test báo cháy.dwg` (CoTran, 506 cột) còn đúng 1 phòng
hẹp 12,7 m² sát cột bị bỏ nốt, ca kiểm "rải được" hỏng (phòng kề đã bị bỏ ngoài trục nên không loại được cột). build + `chay_thu` + `thu_mcp` TAT CA DAT.
Bản chép (`kb4.scr` → `qt_maikeo_4.dwg`, ảnh `anh/so_dap_an_1.png`): `bo_hien=3 m2=35.3,34.3,23.2`, **28 vùng/khoang, 62 ĐB** (đáp án 25 / 55); nhà văn phòng 2 còn đúng 4 phòng / 4 ĐB.
CÒN: vùng 63,55 m² mái che tây nam cạnh trạm điện (3 ĐB, không có chữ khu bên trong, không có cột); L7 thang bộ; test tổng hợp mái kèo + hiên trong `chay_thu.ps1`; hiên không vẽ cột chưa nhận.
LƯỢT 6 (người dùng "Viết test"): `chay_thu.ps1` ca 14 (kịch bản kb6): xưởng 20 x 48 m cột 400 x 400 hai tường dọc bước 6 m, dải mái che 3,4 m có chữ không tường ngăn,
phần lồi đầu hồi 8 x 2 m, nhà văn phòng cách xưởng 4 m có hiên 2,4 m + 3 cột mép ngoài; kiểm `mai_keo cot=21 phong_chia=1 khoang=8`, `bo_khoang_khu_ten=1`, `bo_hien=1`.
Ca 13 nay cắt tới trước lời nhắc LoaiTran của ca 14. TAT CA DAT.
LƯỢT 7 (người dùng "Làm dải xiên"): soát lại, KHÔNG phải lỗi, không sửa mã. Dải xiên sát tường phải xưởng 1 đã là vùng riêng 37,41 m² (đáp án 35,2 m²).
Khoang 2 xưởng 1 (giữa tường đầu hồi và hàng cột thứ hai, kéo tới tường xiên vì chỗ đó không có vách, như đáp án) rộng ≈ 30,8 m (lưới 4 x 7,7 m) > 3 x 10,2 = 30,6 m:
3 đầu báo thì đầu ngoài cùng cách tường > 5,1 m, nên 4 là đúng TCVN 7568-14; khoang đáp án cùng chỗ rộng 30,9 m cũng vượt. Chênh 62 / 55 còn lại: khu nam xưởng 1
(6 ĐB, khoang 514 m²/ĐB tính theo lưới 3 x 2), vùng mái che tây nam 63,55 m² + 2 phòng nhỏ cạnh trạm điện (5 ĐB) — cần người dùng xác nhận khu đó có rải hay không.
LƯỢT 8 (người dùng trả lời "Không rải" khu mái che tây nam cạnh trạm điện): L5b ở `Rai.cs` khối MaiKeo: phòng ≤ 100 m² không có chữ "PHÒNG", không phải khoang xưởng,
cách khoang đã bỏ vì chữ mái che / không có công năng (hoặc phòng vừa bỏ theo luật này) ≤ 0,3 m thì bỏ theo (`mai_keo bo_ke_mai_che=`). Ca 14 thêm kho 4 x 2,9 m sát dải mái che.
build + `chay_thu` + `thu_mcp` TAT CA DAT. Bản chép (`kb5.scr` → `qt_maikeo_5.dwg`): `bo_ke_mai_che=3 m2=63.5,15.9,4.4`, **25 vùng (= đáp án), 57 ĐB** (đáp án 55;
khoang 2 xưởng 1 cần 4 vì rộng 30,8 m, xem LƯỢT 7; khu nam xưởng 1 6 ĐB chưa so kỹ).
BƯỚC TIẾP (cũ, xem LƯỢT 9): L7 → `cad-review` → push từ tab Terminal người dùng.
LƯỢT 4 (Claude Code, người dùng "Sửa tiếp"): đã sửa lỗi 1–3 của lượt 3. `DuongViKeo`: hàng vì kèo cần ≥ 2 cột nằm trong bề ngang chính phòng (± 0,6 m),
không có hàng nào mới mượn cột gần 6 m; hàng cách biên hộp bao < nửa bước vì kèo (trung vị) bỏ, dải đó gộp vào khoang kề. `Rai.cs` khối MaiKeo: sau chia, khoang ≤ 500 m²
chứa tâm chữ khu (L5) bỏ (`mai_keo bo_khoang_khu_ten=`). build + `chay_thu` + `thu_mcp` TAT CA DAT. Chạy lại bản chép (`kb3.scr` → `qt_maikeo_3.dwg`, ảnh `anh/so_dap_an_1.png`):
**32 vùng/khoang, 68 ĐB** (đáp án 25 / 55). Xưởng 2: 8 khoang / 16 ĐB = đáp án; dải mái che nam 75,9 m² bỏ; xưởng 1 + khu nam + phòng 5: 32 ĐB (đáp án 33), khoang đầu gộp phần lồi.
CÒN: hiên quanh nhà văn phòng 2 (L6, phần lớn số thừa); vùng 63,55 m² mái che tây nam cạnh trạm điện (3 ĐB, không có chữ khu bên trong); khoang 2 xưởng 1 ra 4 ĐB
(bước 7,7 m) vì dải xiên sát tường phải chưa tách thành vùng riêng như đáp án; L7 thang bộ; chưa có test tổng hợp cho luật mái kèo trong `chay_thu.ps1`.
BƯỚC TIẾP: L6 → dải xiên → L7 → test tổng hợp → `cad-review` → push từ tab Terminal người dùng.
LƯỢT 3 (Claude Code, 20/11 chiều): `build.bat` đạt (không lỗi C# 5), `chay_thu.ps1` TAT CA DAT, `thu_mcp.ps1` TAT CA DAT. Bundle đã build lại: AutoCAD đang mở phải tắt hẳn, mở lại mới nạp bản mới.
Thử trên bản chép (`12_KET_QUA/QUYET_THANG/cad/thu_maikeo/qt_maikeo_2.dwg`, không commit; kịch bản `kb2.scr`, log `kb2.out.utf8.txt`, ảnh so đáp án đỏ `anh/so_dap_an_1.png`):
`PCCC_RAI BC_KHOI LoaiTran MaiKeo 9 Khong`, quét C 1305000,-1655000 → 1397000,-1575000, Enter mọi phòng: 68 s, `cot=100 mai_keo phong_chia=2 khoang=21`,
**36 vùng/khoang, 80 ĐB** (đáp án 25 vùng / 55 ĐB). ĐÚNG: cột chữ I không còn thành tường ảo (hết ô giả dọc cột); phòng bơm 11,4 m² + mái che 187,2 m² bỏ (L5);
2 phòng văn phòng góc phải có vùng (L8); ô X, hiện hữu bỏ; khoang 6 m giữa hàng vì kèo đúng ở thân hai xưởng. CÒN SAI (sửa theo thứ tự):
1. Xưởng 2 thừa 3 khoang mỏng đầu bắc (16; 18,5; 25,5 m²): `DuongViKeo` (`NhanVung.cs` khoảng dòng 482–492, `VI_KEO_GAN_M = 6`) mượn cột nhà văn phòng 2 / hiên
   cách hộp bao ≤ 6 m làm hàng vì kèo. Sửa: hàng phải có ≥ 2 cột nằm trong khoảng ngang (dọc) của chính phòng (± 1 m), cột nhà khác không tạo hàng.
2. Xưởng 1 thừa dải mỏng 23 m² (4 ĐB) giữa phần lồi tường đầu hồi phía bắc và hàng cột đầu: dải < nửa bước vì kèo (≈ 3 m) phải gộp vào khoang kề.
3. Xưởng 2 nuốt dải "KHU VỰC MÁI CHE" phía nam (không có tường ngăn, phòng 1029,6 m² chỉ báo `chu_khu_trong_phong_lon`) → khoang cuối 4 ĐB thay vì 2.
4. Hiên quanh nhà văn phòng 2 vẫn thành nhiều vùng (L6 chưa làm); khu mái che tây nam cạnh trạm điện còn vùng 63,55 m² (3 ĐB).
BƯỚC TIẾP: sửa 1 → 2 → 3, L6, L7; thêm test tổng hợp (mục Thử trong file kiến thức); chạy lại `kb2.scr` (đổi tên DWG ra) so ảnh với đáp án; `cad-review`; push từ tab Terminal người dùng.
LƯỢT 2 (phiên Bot chat thứ hai, không có Bash/PowerShell; người dùng: "điều chỉnh tư duy vùng rải đầu báo của plugin giống với AI"): sửa `07_KIEN_TRUC/cad/NhanVung.cs`,
`09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`, `09_PCCC/02_BAO_CHAY/ui/BangBoTri.cs` (mục "Mái kèo"), `04_KIEM_THU/chay_thu.ps1` (chuỗi dò LoaiTran), `HUONG_DAN_SU_DUNG.md`. Chi tiết + rủi ro:
`01_TRI_THUC_VE/mau/phan-vung-xuong-mai-keo.md` mục "Đã viết mã 20/11".
BƯỚC TIẾP (Claude Code có shell, tắt AutoCAD): (1) `build.bat`, sửa lỗi biên dịch C# 5 nếu có; (2) `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; (3) thêm test tổng hợp (mục Thử
trong file kiến thức) vào `chay_thu.ps1`; (4) thử trên bản chép "BEAM QUYẾT THẮNG.dwg" mặt bằng dưới: `PCCC_RAI BC_KHOI LoaiTran MaiKeo 9`, so với đáp án 25 vùng / 55 ĐB;
(5) L6 hiên, L7 thang bộ; (6) `cad-review` một lần cuối; (7) commit + push.
LƯỢT 1:
Người dùng (Bot chat, ảnh): "Vẽ báo cháy ở mặt bằng vùng trên, rồi đối chiếu mặt bằng vùng trên và vùng dưới (phân vùng bằng plugin và rải đầu báo bằng plugin).
Từ đó train cho plugin phân vùng và rải được như AI, train vào plugin dự án. Để không có AI mà tôi vẫn dùng được bằng plugin".
- XONG (phiên Bot chat, không có Bash): mặt bằng trên vẽ 25 vùng theo bộ đã duyệt 19/11 + rải 55 BC_KHOI (vùng còn giữ để người dùng so); plugin (mặt bằng dưới) 35 vùng / 69 ĐB.
  Bảng đối chiếu: `12_KET_QUA/QUYET_THANG/cad/so_sanh/so_sanh_ai_plugin.md`; đáp án vùng `ai_vung_tren.json` (không commit).
  Luật + chỗ sửa + test: `01_TRI_THUC_VE/mau/phan-vung-xuong-mai-keo.md` (L1–L8).
- Nguyên nhân chính: cột thép chữ I (layer tên ống `$.2.9DN25`) bị coi là tường 2 nét rồi bắc cầu sang cột kế bên thành tường ảo; chưa có luật khoang vì kèo,
  từ khoá MÁI CHE / PHÒNG BƠM / SÂN, hiên; 2 phòng văn phòng góc ngoài bị bỏ sót.
- BƯỚC TIẾP (cần Claude Code có Bash, AutoCAD tắt khi build): agent `cad-lap-trinh` (Opus high) sửa `07_KIEN_TRUC/cad/NhanVung.cs` theo L1 → L8 (thứ tự: L1 cột, L8 sót phòng,
  L5 từ khoá, L6 hiên, L7 thang, L2 khoang vì kèo + lựa chọn kết cấu MaiKeo ở `PCCC_RAI` / palette Khoang dầm), thêm test tổng hợp vào `04_KIEM_THU/chay_thu.ps1`,
  thử cục bộ trên bản chép của bản vẽ thật so với đáp án; `cad-review` (Opus max) một lần cuối; sửa `HUONG_DAN_SU_DUNG.md`, `README.md` nếu thêm từ khoá / lựa chọn.

## VIỆC 19/11 — RẢI KHÔNG ĐỂ THIẾT BỊ NGOÀI / SÁT NÉT VÙNG: XONG MÃ + TEST (nhánh `claude/cad-rai-trong-vung-18cb55`, đã gộp vào main 19/11)
Người dùng (2 ảnh): "có 1 số đầu báo khói rải lệch ra ngoài polyline vùng, chắc do rải theo hàng cột đều nhau ... rải chuẩn (dù cho không cùng hàng, cột)".
- Nguyên nhân: (1) lưới chia theo hộp bao, chỉ lọc điểm ngoài đa giác: dải hẹp cạnh xiên (V5 XUONG) giữ cột ở giữa hộp bao, điểm trên cùng cách cạnh xiên 1 mm;
  (2) `PhuKin` lượt 2 bỏ điều kiện cách tường: hành lang nhánh hẹp (V3e HL, rộng 1500) chỉ còn vị trí thử trên nét vùng.
- Sửa ở `LuoiVung` (dùng chung `rai` spec + `PCCC_RAI`): `DoiVao` dời điểm cách cạnh < `tuong_min` vào trong (kẹp theo hàng hoặc cột, lấy bước dời ít hơn,
  hoà thì theo hàng; góc lõm đẩy ra xa đường bao; khe hẹp hơn 2 lần thì đặt giữa khe) TRƯỚC khi phủ kín; `PhuKin` dời vị trí thử sát tường vào chứ không bỏ.
  Mã chưa có `tuong_min` (đầu phun) dùng `CACH_TUONG_MIN_M` = 0,1 m (không phải trị số quy chuẩn). Phòng chữ nhật không đổi. Không đụng luồng khoang dầm (đầu báo trên dầm).
- Test mới `rai_hep` (dải xiên, chữ L nhánh 1500, chữ L theo_hang) + `rai_xien` kiểm thêm cách cạnh ≥ 500; sửa hàm kiểm khoảng cách PowerShell (`[math]::Min(1, x)` chọn overload int).
  chay_thu 171 DAT / 0 LOI (1 BO: bản vẽ thật không có trong worktree), thu_mcp TAT CA DAT. Ảnh: thư mục ghi chú phiên `rai_vung_hep_19_11.png`.
CÒN: chưa thử trên bản vẽ thật của người dùng (AutoCAD đang mở, chưa chạy thu_gui); hành lang hẹp đặt sát mức tối thiểu (0,5 m tới một tường) chứ không canh giữa;
dịch ra ngoài ống gió (`DichRaNgoai`) chưa kiểm cách tường.

## VIỆC 18/11 — BOT CHAT NHƯ VS CODE (ẢNH + VÙNG CHỌN CAD) · BRAVE CÓ TAB, TOÀN MÀN HÌNH TRONG KHUNG: XONG MÃ + TEST, CHỜ NGƯỜI DÙNG THỬ TRONG AUTOCAD
Người dùng: "điều chỉnh bot chat giống như VS code và claude code, có thể paste ảnh vào, quét chọn vùng trên cad và ra lệnh cho bot chat sửa ... YouTube vừa lướt web
bằng brave vừa xem youtube, thêm tab mới trong trình duyệt brave"; giữa chừng: "ấn fullscreen trên youtube bằng brave thì nhảy full màn, chỉ muốn full viền (cửa sổ) đã fix cứng".
- Bot chat (`12_BOT_CHAT/`): Enter gửi, Shift+Enter xuống dòng; Ctrl+V / menu Dán (`ONhap` bắt WM_PASTE) / kéo thả / "+ Ảnh" đính kèm ảnh (chép vào
  `%LOCALAPPDATA%\TKPCCC\botchat\anh`, dọn > 7 ngày; lời nhắn ghi đường dẫn, `--add-dir` thư mục đó, AI xem bằng Read). Thẻ vùng chọn: đối tượng đang chọn
  (pickfirst, `ImpliedSelectionChanged`) hoặc nút "⬚ Quét vùng CAD" = lệnh mới `TKBOTCHON` (giữ cả khi bỏ chọn). Gửi kèm: tên bản vẽ, số đối tượng, hộp bao,
  thành phần (loại DXF + tên block + layer, 15 nhóm), ≤ 200 handle + cách sửa. Ảnh, vùng đi theo một lời nhắn, gửi xong thì bỏ.
- Spec (`06_VE_TU_DONG_AI/cad/Spec.cs`, `01_TRI_THUC_VE/TU_VUNG.md`): lọc `h` [handle] cho `xoa`, `doc`; `doc gi:"dt"` (từng đối tượng: h, loai, l, mau, hop, p/c/r/t/ten);
  thao tác mới `sua` (chọn h | l | hop; tl, xoay quanh tam, doi, l_moi, mau, t), kết quả `sua`. Test: mục "sua (Bot chat)" trong `chay_thu.ps1`.
- Brave (`13_YOUTUBE/BangYoutube.cs` `MoBrave`): hồ sơ riêng `%LOCALAPPDATA%\TKPCCC\Brave` (tiến trình riêng nên cờ luôn có hiệu lực), cửa sổ THƯỜNG có tab +
  thanh địa chỉ (bỏ `--app`), link sau mở thành tab mới; lần đầu áp mép phải AutoCAD rộng 480, sau đó Brave nhớ vị trí người dùng chỉnh.
  Toàn màn hình: extension `13_YOUTUBE/brave_khung/` (MV3, content script world MAIN thay requestFullscreen / fullscreenElement: phần tử phủ khung trang,
  Esc thoát), build.bat chép cạnh DLL, nạp bằng `--load-extension`. ĐÃ THỬ Brave 1.99 (Chromium 157) headless: YouTube bấm nút toàn màn hình → player phủ đúng 500 x 675 khung trang.
- Sửa test: `chay_thu.ps1` còn tham chiếu `module\ui\webview2` (đã dời sang `13_YOUTUBE\webview2` lúc tách plugin) nên dừng ngay ở bước biên dịch UI.
LƯỢT 2 (người dùng: "browser brave phải mở trong cad, khi đó tôi thao tác trong cad vẫn hiển thị ở bên cad"): `13_YOUTUBE/GanBrave.cs` gán cửa sổ AutoCAD làm
CHỦ (owner, SetWindowLongPtr GWLP_HWNDPARENT) cho mọi cửa sổ trình duyệt của Brave hồ sơ riêng (timer 0,8 s tới khi Brave tắt; brave.exe chỉ chuyển link thì dò Brave
chính bằng WMI); AutoCAD BeginQuit thì trả về độc lập. Không nhúng bằng SetParent (khung tab tự vẽ của Chromium hỏng). Rủi ro: Brave treo thì AutoCAD đứng theo
(hàng đợi nhập nối khi chủ khác tiến trình). Test mới `04_KIEM_THU/thu_brave.ps1` (+ `ThuBrave.cs`, hồ sơ Brave tạm, cửa sổ nhỏ hiện vài giây): TAT CA DAT.
LƯỢT 3 (người dùng gửi ảnh khung chat mẫu: "link với vs code hoặc claude code hoặc anti, cho phép chọn vị trí chứa skill hay folder dự án"):
- `12_BOT_CHAT/03_PHIEN_LICH_SU/PhienAi.cs` (`KhoPhien`): phiên Claude Code ở `~/.claude/projects/*/*.jsonl` (cwd, entrypoint -> VS Code / Claude Code / Desktop / Bot chat, tên custom-title > ai-title > câu đầu);
  hội thoại Antigravity đọc thô SQLite `~/.gemini/antigravity/conversation_summaries.db` + `-wal` (header bản ghi, cột id/title/preview/giờ/thư mục; khớp Python sqlite3).
- Bot chat: ô "Dự án" = thư mục làm việc CLI (`chat_du_an`, gần đây `chat_du_an_ds`), khác 07_CAD\ thì `--add-dir` 07_CAD\; MCP cấu hình tuyệt đối `%LOCALAPPDATA%\TKPCCC\botchat\mcp.json`;
  bỏ `--disable-slash-commands`, thêm công cụ `Skill`. "+ Skill" (`chat_skill`): `.claude\skills` -> `--add-dir`, `skills\` -> `--plugin-dir`, thư mục skill trần -> lớp bọc junction
  `%LOCALAPPDATA%\TKPCCC\botchat\skill\<tên>\skills` + `--plugin-dir` (dò 18/11 bằng dòng init của claude 2.1.326 với model giả: không tốn hạn mức). Menu "/ Skill".
  "Lịch sử / Link": Claude `--resume <id> --fork-session` lần đầu (phiên gốc giữ nguyên), Antigravity `--conversation <id>`. Bong bóng tin (RichTextBox canh phải/trái + nền),
  dòng trạng thái "✻ Claude đang … m:ss · effort". Ảnh chụp giao diện ngoài AutoCAD (Form thường, DLL AutoCAD nạp từ thư mục cài): đạt. Test mới `04_KIEM_THU/thu_bot.ps1`: TAT CA DAT.
LƯỢT 4 (người dùng: hộp "Browse For Folder" chậm, "thả link folder để nhảy tới nhanh nhất"; "copy luôn kiểu cách khung chat mẫu, model có nhiều đời Opus 5.5 / 5 / 4.8, Gemini flash 3.8, argon, carbon"):
- `ChonThuMuc.cs`: hộp chọn thư mục kiểu Explorer (IFileOpenDialog + FOS_PICKFOLDERS, dán đường dẫn Ctrl+L); clipboard có đường dẫn thư mục thì mở sẵn tới đó;
  lỗi COM thì về FolderBrowserDialog. Nút dự án: thả thư mục từ Explorer, mục "Dùng đường dẫn đã copy".
- Giao diện viết lại theo ảnh mẫu (`BotChat.cs` + `GiaoDienChat.cs`): thanh đầu (dự án giữa, mới / lịch sử / cài đặt, biểu tượng font Segoe MDL2 Assets), bong bóng tự vẽ
  (chuột phải Sao chép), dòng trạng thái trên khung soạn, khung soạn bo góc: chip, ô nhập, + / model / gửi tròn. Model: Claude theo bảng Anthropic (Opus 5.5, 5, 4.8, 4.7, 4.6;
  Sonnet 5.5, 5, 4.6; không Haiku / Fable), Antigravity đọc `agy models` nền (lưu `agy_models`, gom gốc-mức). Khoá cũ model "opus"/"sonnet" đổi sang claude-opus-5-5 / claude-sonnet-5-5.
  Ảnh chụp ngoài AutoCAD (Form ngoài màn hình + PrintWindow): khớp bố cục mẫu.
LƯỢT 5 (19/11, ảnh: bot trả lời "phiên này tắt mọi công cụ sửa file"; hộp "Plot Job Progress" kẹt không tự tắt; "như VS Code: vừa chat, vừa xuống hàng, vừa gửi ảnh"):
- Bot chat Claude: thêm Edit/Write + `--permission-mode acceptEdits` (tự duyệt trong thư mục dự án + --add-dir; không mở Bash). Kiểm bằng dòng init (model giả).
- Enter khi bot đang chạy = xếp hàng (gửi khi xong lượt), nút đỏ mới dừng (dừng thì bỏ hàng chờ). Phím gõ ở ô nhập: `Application.PreTranslateMessage`
  chuyển thẳng WM_KEYDOWN/KEYUP/CHAR cho ô nhập (AutoCAD không giữ Ctrl+V = PASTECLIP, Enter); `PaletteSet.KeepFocus` bật khi ô nhập có focus.
- `InAnh` (`06_VE_TU_DONG_AI/cad/Spec.cs`, thao tác `anh` / `cad_anh`): bỏ lệnh -PLOT, in bằng PlotEngine (hộp tiến trình null: không hiện "Plot Job Progress"),
  khổ theo tên chuẩn, cửa sổ WCS -> DCS bằng acedTrans, đang có việc in khác thì báo lỗi ngay. chay_thu ca anh đạt, ảnh test đúng vùng.
- Việc rải đầu báo lệch ra ngoài polyline vùng (vùng cạnh xiên V5, hành lang chữ L V3e): phiên nhánh `cad-rai-trong-vung` sửa (mục VIỆC 19/11 RẢI bên trên),
  đã gộp vào main 19/11.
LƯỢT 6 (19/11, ảnh: gõ "chiếu" bằng Unikey ra "chiẤu"; "làm giống ảnh 2" = khung chat mẫu gõ đúng chữ Việt): `ChuyenPhim` gọi `DispatchMessage` khai báo thiếu
  CharSet nên P/Invoke lấy bản ANSI (DispatchMessageA) -> WM_CHAR Unicode bị đổi sang mã ANSI (ế 1EBF thành 00BF). Sửa: `CharSet.Unicode` (DispatchMessageW).
  Tái hiện ngoài AutoCAD bằng TextBox + WM_CHAR: bản cũ ra 00BF, bản mới 1EBF.
LƯỢT 7 (19/11, người dùng: "dùng bot chat ở tab vẽ này, qua tab file khác vẫn làm được, không nhận diện sai file"): trước đây cầu nối luôn chạy trên tab đang hiện,
  spec có `ban_ve` mà người dùng đã đổi tab thì cả gói bị từ chối. Nay: Bot chat gắn bản vẽ đang hiện lúc GỬI (Document.Name) vào env `TKPCCC_CAD_BAN_VE` của máy chủ MCP
  (mcp.json, `KhoPhien.FileMcp`; dò 19/11: Claude Code gộp env này với env hệ thống) + báo AI một dòng "Bản vẽ của lời nhắn này" khi hội thoại mới / đổi bản vẽ.
  `Mcp.cs` ghi đè `ban_ve` của gói bằng env. `Cau.cs`: gói có `ban_ve` thì tìm bản vẽ đang mở khớp (`Lenh.TimBanVe`: đường dẫn, rồi tên file); đang hiện thì PCCC_SPEC
  như cũ, không hiện thì `Lenh.ChayNen` (LockDocument có tên lệnh = 1 bước Undo của bản đó, WorkingDatabase tạm trỏ bản đó), không còn mở thì trả lỗi.
  `pdf`, `anh` cần bản vẽ đang hiện (báo lỗi rõ). TU_VUNG.md + skill tkpccc-ve-cad sửa nghĩa `ban_ve`. Test: thu_mcp (env ghi đè ban_ve), thu_gui (COM mở bản vẽ 2,
  việc khoá bản 1 vẽ nền đúng file, anh bị từ chối, cad_tt = bản đang hiện, bản không mở bị từ chối). chay_thu 172 DAT, thu_mcp, thu_bot TAT CA DAT.
  thu_gui TAT CA DAT trên AutoCAD 2021 thật (Drawing1 vẽ nền khi Drawing2 đang hiện, anh bị từ chối, bản không mở bị từ chối).
LƯỢT 8 (19/11, người dùng: "bot chat như cửa sổ Claude Code và VS Code, tuỳ chọn trong setting link với VS Code hay Claude Code"; "đang chạy prompt 1, Ctrl+X gửi liền
  prompt 2 để tích hợp chung prompt 1, không nhấn thì để hàng chờ"; hỏi lại: "link" = NỐI PHIÊN CHUNG):
- Gửi gấp Ctrl+X (`GuiGap`): Claude chạy `--input-format stream-json`, stdin mở suốt lượt; Ctrl+X ghi thêm lời nhắn vào stdin, Claude nhận ở chỗ nghỉ kế tiếp
  giữa hai bước công cụ và làm tiếp gộp với yêu cầu trước (dò 19/11 trên claude 2.1.326 bằng Haiku: đọc f1, nhận "bỏ f4–f6", ra một lượt một result).
  Có dòng result thì đóng stdin (`DongVao`) cho claude thoát; lời nhắn gấp tới sát lúc đó claude đã đọc thì chạy thêm một lượt. Ctrl+X khi có bôi đen = Cắt như thường;
  bot không chạy = gửi như Enter; Antigravity / lượt đang kết thúc = xếp hàng. Lời nhắn gấp gửi lúc đang xem bản vẽ khác: báo AI cad vẫn làm trên bản của lượt.
  Enter khi đang chạy vẫn xếp hàng như cũ. Đã dò: lệnh `/skill` vẫn chạy khi gửi qua stream-json. Luôn `--add-dir` thư mục ảnh (ảnh của lời nhắn gấp đọc được).
- Cài đặt "Nối phiên chung" (`chat_noi`: "" / "vscode" / "claude"): chọn VS Code hoặc Claude Code thì phiên chọn ở Lịch sử ghi thẳng vào phiên gốc (không --fork-session),
  trừ phiên vừa ghi trong 2 phút (có thể đang chạy nơi khác: vẫn tách nhánh). Lịch sử xếp phiên của bên đó lên trước. "Mở hội thoại này trong …" (menu cài đặt, hoặc bấm
  chip link): VS Code = `code <thư mục phiên>` rồi 3 s sau `vscode://anthropic.claude-code/open?session=<id>` (extension 2.1.327); Claude Code = `claude://resume?session=<id>`
  (app nhập phiên CLI, dò trong app.asar 6.6395). Dựng dòng stream-json chung: `KhoPhien.DongNguoiDung` (PhienAi.cs).
- Test: thu_bot mục 4 (claude thật, model giả không tốn hạn mức, `--replay-user-messages`: nhận đúng chữ có \, ngoặc kép, xuống dòng, chữ Việt; result rồi đóng stdin thì thoát).
  chay_thu, thu_mcp, thu_bot TAT CA DAT. thu_gui lần 1 lỗi 2 mục (`cad_anh` ngay sau gói pdf + plot báo "AutoCAD chưa mở": song.json trễ > 6 s lúc AutoCAD bận; đếm
  BC_KHOI rỗng theo đó), chạy lại TAT CA DAT: chập chờn của test, không do mã sửa.
  CHƯA thử bằng tay: Ctrl+X trong palette thật với model thật; mở phiên sang VS Code / app Claude Code (cần người dùng bấm thử).
CHƯA: thử trong AutoCAD có giao diện (AutoCAD người dùng đang mở: tắt hẳn, mở lại để nạp bản mới; `thu_gui.ps1` chưa chạy); chưa gửi câu Bot chat thật (tốn hạn mức);
Ctrl+V trong palette có thể bị AutoCAD giữ làm PASTECLIP (khi đó dùng chuột phải → Paste hoặc "+ Ảnh"); WebView2 trong CAD chưa có tab (người dùng hỏi tab ở Brave).

## VIỆC 17/11 (8) — TÁCH 3 PLUGIN (PCCC · YOUTUBE · BOT CHAT), BOT CHAT CHỌN EFFORT, YOUTUBE CỬA SỔ CO GIÃN: XONG, ĐÃ THỬ TRONG AUTOCAD
Người dùng: "tách riêng plugin youtube, plugin TKPCCC-PCCC và plugin bot chat ra riêng làm 3 plugin ... bot chat cho chọn model và effort ... Youtube thu nhỏ lại,
kéo giãn lên xuống trái phải được ... tự động chạy không cần hỏi quyền".
- 3 bundle: `TKPCCC.bundle` (PCCC, như cũ) · `TKPCCC_YouTube.bundle` (`TKPCCC.YouTube.dll` + 3 DLL WebView2, lệnh `TKYOUTUBE`) · `TKPCCC_BotChat.bundle`
  (`TKPCCC.BotChat.dll`, lệnh `TKBOTCHAT`). Mã: `13_YOUTUBE/`, `12_BOT_CHAT/`, giao diện chung tối thiểu `05_NEN_TANG/chung/GiaoDienNho.cs` (cùng `cai_dat.json`,
  cùng kiểu màu) → 2 plugin riêng KHÔNG cần DLL PCCC. Palette PCCC bỏ nút YouTube, Bot chat; thẻ "Sơ đồ nguyên lý" gọi `TKBOTCHAT` (khoá `bot_mau_cho`), chưa cài thì chỉ Hub.
- YouTube: Form riêng `ShowModelessDialog` (AutoCAD nhớ vị trí, kích thước), thu nhỏ / phóng to / kéo giãn 4 cạnh, đóng thì dừng video.
- Bot chat: ô effort. Claude `--effort low|medium|high|xhigh|max` (`chat_effort`); Gemini mức nằm trong tên model agy (`gemini-4-argon-high`): model = gốc + "-" + mức.
- Hub: mục `plugin` (PCCC), `plugin_bot` (nhóm Bot chat), `plugin_yt` (nhóm YouTube) cài / gỡ riêng; DLL WebView2 chép vào bundle YouTube. `kiem_lien_ket.py` đọc mọi `07_CAD/*.bundle/PackageContents.xml`.
- Test: `chay_thu`, `thu_mcp`, `thu_hub` (15 mục, gỡ riêng YouTube), `thu_gui` (AutoCAD thật: TKYOUTUBE cửa sổ CanResize + CanMinimize, TKBOTCHAT mở palette) đều TAT CA DAT.
- Máy người dùng: đã chạy Hub `/cai plugin_yt,plugin_bot` (2 liên kết mới trong ApplicationPlugins). Mở lại AutoCAD là có 3 plugin.
CÒN: chưa gửi thử một câu Bot chat thật với effort (tốn hạn mức; cờ đã kiểm bằng `claude --help`, `agy models`).

## VIỆC 17/11 (7) — KHOANG DẦM: 6 TRƯỜNG HỢP + 3 LOẠI TRẦN: XONG MÃ + TEST, CÒN CHẠY THỬ FILE "test vùng báo cháy.dwg"
Người dùng dạy quy trình: (1) vẽ mặt bằng mô tả từng trường hợp 5.9.1.1.6 để xem hiểu đúng không; đầu báo lắp trên dầm phải nằm GIỮA bề rộng dầm.
(2) Mặt bằng dầm sàn block lại, chép đè lên mặt bằng tầng; đọc cỡ dầm để biết trường hợp. Có trần: rải như tiêu chuẩn. Không trần: xác định trường hợp,
vẽ vùng rồi mới rải; mép dầm chính coi như tường để dim (khi phải rải trong khoang ≥ 4 / ≥ 9 m²). Vừa có vừa không: người dùng vẽ tay vùng + dầm. Thêm list chọn 3 trường hợp.
Đã làm (Rai.cs, NhanVung.cs, ui/BangBoTri.cs):
- `PCCC_RAI` từ khoá `LoaiTran` [CoTran/KhongTran/HonHop] ở dấu nhắc trần (`Dam` cũ = KhongTran, ẩn); palette tab Khoang dầm có ô chọn "LOẠI TRẦN" (`kd_loai_tran`).
  HonHop: bỏ bước nét dầm mẫu, chọn thẳng line dầm vẽ tay (TungDam) + b x h; bắt buộc có polyline PCCC_VUNG. Line ở tim dầm tự dời ra hai mép ± b/2 (`MepDam`).
- Tim dầm (`TimDam`): ghép cặp mép dầm song song cách 0,1–1,6 m. Khoang nhỏ hơn ngưỡng (c, e): đầu báo dời về tim dầm gần nhất (`DatLenDam`), phủ bù trên tim dầm (`PhuBuDam`), dòng lệnh `len_dam=`.
- Dim chung các khoang (`kt_gom`) thêm mốc mép dầm (đầu báo trong khoang: mép dầm = tường). Trần < 2 m không đánh X khoang.
- SỬA LỖI: `ChiaKhoang` bỏ mọi ô < 1 m rộng TB (ô 1,8 x 1,8 m = 0,9 m) nên khoang nhỏ không bao giờ chia được; nay ngưỡng 0,5 m² / 0,4 m, lòng dầm bỏ theo tim dầm.
- Hình minh hoạ 6 trường hợp a–f do plugin tự rải: `12_KET_QUA/cad_test/2026-11-17/khoang_dam_6th/` (3 PNG + DWG, đã gửi người dùng). Sinh lại: `scratchpad` `tao_6th.py` (đã chép vào thư mục kết quả).
- Test ca 13 (chay_thu kb6): 24 khoang 1,8 x 1,8 m, `len_dam=2`. Loi 6 nới ≤ 10 dim (thêm mốc mép dầm).
ĐÃ CHẠY THỬ file test (13:46): block mặt bằng dầm (DAM_T7) dời (-30858, +750) khớp trục; khung C cả mặt bằng (cần lấy cả ký hiệu trục, khung hẹp thì trục ngang thành tường) → 1 vùng 270,82 m² (8 đỉnh), 2 khoang theo dầm sâu 700X250: 28,4 + 230,8 m² (≥ 9 m²), dầm 400X250 d = 0,28 bỏ, 7 đầu báo. Ảnh + DWG: `12_KET_QUA/cad_test/2026-11-17/khoang_dam_file_test/` (đã gửi, CHỜ DUYỆT).
SỬA thêm: dầm trong block mặt bằng dầm chép đè (block ngoài cùng chứa nét dầm mẫu) nhận theo LAYER, mọi màu (`NenVung.LopKhoiDam`), chỉ khi còn khối/tường khác được chọn.
Mẹo console: nét dầm mẫu cách trục 100 mm, bấm phải zoom trong suốt (`'_.ZOOM W`) kẻo trúng trục.
Cũ (đã làm xong):
1. Chạy thử trên bản chép `07_CAD/04_KIEM_THU/file_cad_test/test vùng báo cháy.dwg` (người dùng đang mở, KHÔNG sửa gốc): mặt bằng tầng = block "2333" (trục dọc x 711176 / 715376 / 726551,
   trục ngang y 403864 / 411264 / 418564 / 425964); mặt bằng dầm tầng 7 ở x 739000–761000, y 400000–427000 (dầm = hình chữ nhật kín layer AAP-TUONG, nhãn "DS 400X250"
   ghi ngược kiểu KOCHAM, layer AAP-TEXT). Chép đè: block phần mặt bằng dầm, dời (-30858, +750). Rồi `PCCC_RAI BC_KHOI LoaiTran KhongTran DaySan 120 4.5`, khung C phần
   bên phải lõi + lõi, bấm nét dầm mẫu (AAP-TUONG trong block dầm). Lưu ý: layer dầm là AAP-TUONG (tên tường) — xem có bị dựng làm tường không. Vẽ vùng + khoang, gửi ảnh, CHỜ DUYỆT mới rải.
   Phần trái mặt bằng có hatch BT-DA1X2 (4 hatch, layer AAP-HATCH 50): chưa rõ nghĩa (có thể là phần sân thượng / không thuộc phạm vi) → hỏi người dùng nếu plugin nhận làm vùng.
2. Chưa thử palette trong AutoCAD có giao diện (AutoCAD người dùng đang mở; `thu_gui.ps1` chỉ chạy khi tắt AutoCAD).

## VIỆC 17/11 (8) — PALETTE: THU GỌN THANH DỌC + YOUTUBE BẰNG BRAVE: XONG MÃ + TEST, CHỜ NGƯỜI DÙNG XEM TRONG AUTOCAD
ĐÃ LÀM (13:45): (1) nút ☰ góc phải đầu palette (`BangChinh.DauTrang`, `MenuPhanHe`): "Thu gọn thanh dọc" / "Hiện thanh dọc" (nhớ `ben_an`) + danh sách
phân hệ để chuyển khi thanh dọc ẩn. (2) Tab YouTube nút "Xem bằng Brave" / "Xem trong CAD" (nhớ `yt_trinh_duyet`): chế độ Brave bỏ WebView2, Enter/Trang chủ
chạy `brave.exe --app=<url> --window-position --window-size` rộng 480 px áp mép phải trong cửa sổ AutoCAD; chưa có Brave thì mở trang tải. Tìm brave.exe:
`HangDoi.TimBrave` (Program Files, x86, LOCALAPPDATA). (3) Hub nhóm YouTube thêm mục `brave` (13 mục); `thu_hub.ps1` kiểm 13 mục + trang brave.com/download.
Kiểm: build.bat OK, chay_thu / thu_mcp / thu_hub TAT CA DAT. CHƯA xem tận mắt (palette ngoài AutoCAD không chụp được: không viết harness; AutoCAD người dùng đang mở).
CÒN: người dùng tắt hẳn AutoCAD, mở lại, gõ PCCC, thử ☰ và Brave; hỏi có muốn ẩn hẳn thanh dọc không. Brave đang mở sẵn có thể bỏ qua vị trí cửa sổ (shortcut ghi trong `BangYoutube.MoBrave`).
YÊU CẦU GỐC:
Người dùng 17/11 (ảnh palette đang xem YouTube, khoanh đỏ cả thanh biểu tượng dọc bên trái):
1. "Build pallet sao cho ẩn mấy hàng tôi khoanh" = thanh dọc phân hệ (`ben` trong `05_NEN_TANG/ui/BangChinh.cs`). Ẩn hẳn thì mất đường chuyển phân hệ,
   nên làm: nút thu gọn / hiện thanh dọc (nhớ trạng thái trong cài đặt, vd khoá `ben_an`); thu gọn vẫn chuyển phân hệ được (vd menu ☰ ở đầu trang).
   Làm xong hỏi người dùng có muốn ẩn hẳn không.
2. "Dùng Brave để lướt YouTube thay WebView được không": Brave KHÔNG nhúng vào palette được (không có SDK nhúng). Làm: cài đặt chọn trình xem
   YouTube = WebView2 (trong palette, như hiện tại) | Brave (cửa sổ riêng `brave.exe --app=<url>`, đặt sát cạnh phải cửa sổ AutoCAD). Tab YouTube ở chế độ
   Brave: ô link/từ khoá + nút mở trong Brave. Brave ở `C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe` (tìm cả LOCALAPPDATA).
   Hub (`14_HUB/Hub.cs`, nhóm YouTube): thêm mục "Brave (tuỳ chọn)": kiểm có/không, Cài = mở https://brave.com/download/.
3. Người dùng dặn: làm ở lần reset 5 giờ kế, compact (phiên nhánh ngữ cảnh sạch) rồi mới làm.

## VIỆC 17/11 (6) — HUB BẢN 2: MỌI BỘ CÀI CHIA THEO TÍNH NĂNG: XONG, CHỜ NGƯỜI DÙNG DÙNG THỬ
Người dùng (ảnh MCP Hub Pro): gom mọi bộ cài vào Hub, phân rõ từng loại. Hub thành bảng 12 mục, 4 nhóm, nút lọc theo nhóm, ô chọn, "Chọn mục còn thiếu", "Cài / Gỡ mục đã chọn" (một hộp xác nhận liệt kê từng việc), "Quét lại máy". Nền tảng: AutoCAD, .NET 4.8 (registry Release ≥ 528040), Plugin tự nạp · MCP cad: máy chủ + 4 AI · Bot chat: `claude`, `agy` (--version) · YouTube: WebView2 Runtime (registry EdgeUpdate pv), 3 DLL (Cài = chép từ module/ui/webview2). Phần mềm hãng khác: chỉ mở trang tải chính thức. `thu_hub.ps1` 17/17 DAT. Máy người dùng: 7/12 xong; chưa: 4 AI ← MCP cad.
LƯU Ý 17/11: build.bat lúc đó hỏng ở `Rai.cs` (phiên khác đang sửa dở) → bundle mất TKPCCC.Cad.dll, đã chép lại bản 10:32 (TKPCCC.Cad.dll.cu1372).

## VIỆC 17/11 (5) — G8 TAB YOUTUBE: XONG, CHỜ XEM TRONG AUTOCAD
Người dùng chọn WebView2 (Chromium có sẵn của AutoCAD 2021 `AcCef` là bản 77, YouTube không chạy). Tải gói NuGet Microsoft.Web.WebView2 1.0.2903.40 (được người dùng cho phép), lấy 3 DLL net462 + win-x64 (chữ ký Microsoft hợp lệ) vào `module/ui/webview2/`; build.bat chép cạnh TKPCCC.UI.dll khi thiếu.
`module/ui/BangYoutube.cs`: phân hệ "YouTube" (nút ▶ thanh dọc): ô link / từ khoá, Lùi, Trang chủ, Mở bằng trình duyệt; dữ liệu trình duyệt `%LOCALAPPDATA%\TKPCCC\WebView2`; dừng video khi rời tab; nhớ link cuối `yt_cuoi`. Thử thật ngoài AutoCAD: Chrome 157, tìm ra 16 video.
CHƯA thử trong AutoCAD (đang mở): rủi ro nạp DLL WebView2 từ thư mục bundle (đã gắn AssemblyResolve + SetLoaderDllFolderPath).

## VIỆC 17/11 (4) — G7 HUB CÀI MCP: XONG BẢN ĐẦU, CHỜ NGƯỜI DÙNG BẤM CÀI
`14_HUB/Hub.cs` → `bin/TKPCCC.Hub.exe` (build.bat). Mục: AutoCAD 2021–2024 (registry, đang mở, plugin đang nối theo song.json) · Plugin tự nạp (junction như cai_dat.bat; Gỡ chỉ bỏ liên kết, thư mục thật thì từ chối) · MCP cad (bắt tay initialize) · Claude Code (`claude mcp add -s user`) · Claude Desktop (`%APPDATA%\Claude\claude_desktop_config.json`) · Gemini CLI (`~/.gemini/settings.json`) · Antigravity (`agy mcp add`). JSON: sao lưu `.tkpccc_<giờ>.bak`, giữ khoá khác. Test `04_KIEM_THU/thu_hub.ps1` (nhà giả, CLI chỉ ghi lệnh) 14/14 DAT.
Máy người dùng 17/11: AutoCAD 2021 mở + plugin nối, bundle đã liên kết, MCP bắt tay được; 4 AI CHƯA có cad (Claude chưa tự bấm: sửa cấu hình máy là việc người dùng).
CÒN: VS Code / Codex chưa có mục; bot chat chạy Gemini ở `--mode plan` nên dù agy có cad vẫn chưa vẽ (cần thử quyền gọi MCP ở chế độ in); G8 YouTube chưa làm.

## VIỆC 17/11 (3) — BOT CHAT CHỌN CLAUDE/GEMINI + THẺ THƯ MỤC DỰ ÁN: XONG MÃ, CHỜ XEM TRONG AUTOCAD
Người dùng gửi ảnh khung chat FP AI: chọn model Claude hay Gemini, gắn thẻ thư mục dự án làm ngữ cảnh. Bot chat tách ra `module/ui/BotChat.cs`:
đầu khung chọn máy AI + model (bỏ ô model ở trang Cài đặt), hàng thẻ "+ Thư mục dự án" (`--add-dir` cho CLI + danh sách ở đầu lời nhắn, lưu `chat_thu_muc`).
Gemini = `agy -p ... --output-format stream-json --mode plan` (chỉ đọc), nói tiếp bằng `--conversation`. Đã chạy thật ngoài AutoCAD: Gemini đọc đúng file
trong thư mục gắn thẻ; Claude CLI trên máy báo "OAuth session expired" (người dùng gõ `claude` rồi `/login`). CHƯA xem trong AutoCAD (đang mở nên chưa chạy thu_gui.ps1).
CÒN: (a) Gemini vẽ CAD cần đăng ký MCP cad cho agy (`agy mcp add cad <repo>\cad\bin\TKPCCC.Mcp.exe`, sửa cấu hình máy: hỏi người dùng; `--settings` không nhận mcpServers)
và cho phép công cụ MCP ở chế độ in; (b) G7 Hub (`14_HUB/`) CHƯA làm; (c) G8 tab YouTube (WebView2) CHƯA làm.

## VIỆC 17/11 (2) — TỰ NHẬN VÙNG RẢI KHỚP VÙNG NGƯỜI DÙNG VẼ: XONG MÃ + TEST, CHỜ NGƯỜI DÙNG XEM
Người dùng gửi 2 ảnh: ảnh 1 = plugin tự nhận vùng (nhiều vùng vụn), ảnh 2 = người dùng vẽ lại (1 vùng văn phòng chữ L, bỏ lõi thang, sảnh, WC).
Chạy lại `PCCC_RAI BC_KHOI Dam DaySan 120 4.5`, khung C cả sàn, Enter mọi phòng trên `t8_mat_bang_dam.dwg` (kịch bản `scripts/kb_tu_nhan.txt`):
TRƯỚC: 4 vùng (văn phòng bị dầm 700 cắt 30,1 + 231,4 m²; WC dưới 8,9 m² vì dầm cắt WC ra mảnh không có block có tên WC; sảnh 6,1 m²).
SAU: 1 vùng 271,7 m² 8 đỉnh, trùng vùng người dùng vẽ (`t8_vung_tu_nhan_TRUOC_sua.png`, `t8_vung_tu_nhan_SAU_sua.png`).
Sửa: (1) `MatChon` không đưa dầm vào dựng phòng, trả `damSau`; `PCCC_RAI` chia khoang trong phòng đã chọn (`ChiaKhoang`), vẽ phòng lên `PCCC_VUNG`,
khoang lên `PCCC_KHOANG_M2`; (2) block thang máy (tên/layer THANG MAY, LIFT, ELEVATOR, hộp ≤ 20 m²) thành ô X; phòng ≤ 30 m² cách ô X ≤ 0,6 m = sảnh
thang, đầu báo bỏ (`bo_sanh_thang=`). Test ca 10, 11 `chay_thu.ps1`.
LƯỢT 2 (cùng ngày): ảnh 1 chạy trên file người dùng "PHƯƠNG ÁN KT-KC-HT KOCHAM" (tìm thấy bản tự lưu .sv$ của AutoCAD, thử trên bản chép trong scratchpad,
không lưu vào repo). Người dùng dặn: "ngoài đường trục thì không được phân vùng khi không được tôi cho phép" (memory `vung-trong-duong-truc`).
File đó: cả hồ sơ là block "2333" trên layer `AAP-HATCH 50`, trục + mặt dựng là polyline layer 0 → dựng bằng mọi nét liền, trục cắt văn phòng; đọc cả tờ
khác (vùng lặp, vùng dưới X-1, 9,5 s); cung nắp bồn cầu (= "cửa") làm khép khe 11 m; 2 khe song song (mặt cột + mặt vách lõi) khép khe 11 m. Sửa:
(3) quét khung thì chỉ đọc nét trong khung nới 5 m, chỉ giữ phòng có điểm trong trong khung; (4) ký hiệu trục (block TRUC/AXIS/GRID, vòng có chữ) → khung
trục; nét ≥ 3 m trùng trục bỏ khi dựng bằng mọi nét; Enter mọi phòng bỏ phòng ngoài khung trục (`bo_ngoai_truc=`); (5) hộp cửa phải phủ ≥ 25 % khe mới
khép; hai khe song song chỉ khép khi ≤ 6 m. Kết quả file người dùng: 1 vùng 270,8 m² 8 đỉnh (= ảnh 2). Test ca 12.

## VIỆC 17/11 — TẦNG 8 KOCHAM TRẦN 4,5 M, SÀN 120 (ĐỀ XUẤT LẦN 2 ĐÃ DUYỆT): ĐÃ RẢI, CHỜ NGƯỜI DÙNG NHẬN XÉT
Người dùng duyệt đề xuất vùng lần 2 (d = h dầm − dày sàn; không cho số sàn, dùng 120: 100–150 kết quả như nhau). Plugin: từ khoá `DaySan` ở dấu nhắc
trần (đầu báo) và bước S (sprinkler), giuDam/TungDam/cỡ chung so d − dày sàn > 0,3; test ca 8 `chay_thu.ps1`. Kịch bản `scripts/tao_dam.py` (kb_bc3, kb_spr3):
`t8_bc_tran45.dwg/.png`: 2 khoang (231,3 m² lưới 2 x 3 bước 5,4 x 7,2 m; 29,2 m² 1 đầu) + hành lang 1 = 8 đầu, KT mù 0 %, dây 54,6 m.
`t8_spr_tran45.dwg/.png`: 21 + 4 + sảnh 1 = 26 đầu lên, 5 đầu xuống (WC, hành lang), nhánh TuDong 94,5 m.
GHI CHÚ: hàng đầu báo khoang 1 nằm sát dầm 400 (cách tim 0,1–0,2 m) — đúng luật (dầm nông coi trần phẳng) nhưng lắp dưới đáy dầm; nếu người dùng muốn
tránh dầm nông thì thêm bước dịch hàng/cột ra giữa ô (như mẫu: lề cố định tới dầm). Lưới chung cho nhiều khoang (bài học mẫu) chưa làm trong plugin.
17/11 người dùng sửa: dầm nhãn "DS 1400X250" qua sảnh thang máy thật là RỘNG 1400, CAO 700 (công trình ghi h x b ngược đời). d = 0,58 m vẫn sâu; dầm nằm
ở sảnh/lõi (không rải đầu báo) nên kết quả không đổi. ĐÃ SỬA PLUGIN (người dùng "sửa luôn"): từ khoá `SuaDam` ở dấu nhắc "Bấm nét dầm màu khác"
= bấm nét dầm, nhập cỡ thật b x h, thắng nhãn; cỡ gõ tay (SuaDam, TungDam, cỡ chung) đọc đúng thứ tự rộng x cao (`DocBxh(s, true)`); test ca 9 `chay_thu.ps1`.
`kb_bc3`/`kb_spr3` thêm SuaDam nét y 30773 (x 32143–35418) = 1400x700: d 0,7, vẫn sâu, kết quả y như cũ (8 đầu báo, dây 54,58 m; 26 + 5 đầu phun, 94,5 m).
Thử 300x250 trên cùng nét: dam_sau 83 → 82, chứng tỏ bấm trúng nét dầm. Chưa làm: vẽ bề rộng thật của dầm bẹt (bản kết cấu đã vẽ viền dầm, plugin dùng các nét đó).

## VIỆC 16/11 TỐI (5) — SỬA 6 LỖI PLUGIN LỘ RA Ở TẦNG 8 KOCHAM: XONG MÃ + TEST, CHƯA XEM TRONG AUTOCAD CÓ GIAO DIỆN
Người dùng dặn 16/11 tối: "Sửa 3 vấn đề về plugin đi" (1–3), cộng 3 lỗi lộ ra khi thiết kế theo dầm (4–6). Test mới: mục "Sua 6 loi" trong
`07_CAD/04_KIEM_THU/chay_thu.ps1` (một bản vẽ, 6 ca). `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; bundle đã build (AutoCAD đang mở thì tắt hẳn rồi mở lại).
1. Gộp lõi thang: block lõi "CORE" đặt trên layer "HANA FURNITURE" (nội thất = bỏ) nên tường `AAP-TUONG` bên trong bị bỏ. `ThuNet` (`NhanVung.cs`): nét lồng
   có layer RIÊNG là tường vẫn lấy dù block cha trên layer bỏ; `DocDs` (vung_tu_dong) không bỏ block trên layer bỏ. Tầng 8: 293,19 → 271,72 m²
   (vung_tu_dong 269,35; lệch 2,4 m² = bề dày tường trái dải trên vì mép trong tường vẽ trên layer `0`, chế độ chỉ-tường không thấy).
2. `PCCC_ONG` (`Lenh.cs` `VeOng`): tự hỏi điểm (GetPoint vòng lặp, thêm đỉnh dần), không còn `SendStringToExecute("_.PLINE")`; in `PCCC_ONG <mã> doan= m=`.
3. `PCCC_TUYEN` (`Rai.cs` `LocDauPhun`): nhóm đầu phun theo (cụm vùng `PCCC_VUNG` hộp bao cách ≤ 0,6 m, mã thiết bị), nối nhóm đông nhất, in `tuyen_loc`.
   Tầng 8 khung W: bỏ 5 đầu hướng xuống (WC, hành lang), giữ 31 đầu hướng lên (cả 1 đầu sảnh, vùng sảnh sát văn phòng).
4. `Dam` + vùng vẽ sẵn (`MatChon` → `ChiaKhoang`): chia vùng theo nét dầm sâu (kéo dài mỗi đầu 0,4 m: nét dầm sơ đồ dừng cách dầm biên 200 mm),
   bỏ dải lòng dầm (`PhongThat`), vẽ nét khoang trên `PCCC_KHOANG_M2`, in `chia_khoang=`. Nhãn dầm ghép với nét cùng phương chữ trước (trước: nhãn dầm
   cắt ngang gần hơn làm dầm sâu thành nông, 2 cặp khoang gộp). Tầng 8: 20 khoang, 20 đầu báo (+ sảnh, hành lang = 22).
5. `PCCC_DAYBC` (`DayBc.cs` `LuoiDay`, `NeLoi`): có vùng `PCCC_VUNG` (≤ 10 m quanh thiết bị) thì đoạn gãy góc phải nằm trong vùng, hoặc khe giữa HAI vùng
   ≤ 0,5 m (qua tường), hoặc ≤ 1 m quanh điểm dừng; không được thì thử góc gãy kia, rồi Dijkstra lưới ô 0,25 m (rẽ phạt 2 m). In `ne_loi=`. Tầng 8: dây
   sảnh → dải trên đi qua văn phòng (x 36020), không cắt lõi.
6. Dim: khoang chia từ một vùng vẽ sẵn dim chung trên vùng đó sau vòng rải (`kt_gom`). Tầng 8: 80 dim → 15. Thêm từ khoá `Dam` cho sprinkler ở dấu nhắc S
   (chia khoang, dim chung như đầu báo).
Chạy lại: `scripts/tao_dam.py` (S = thư mục scripts) sinh `kb_bc3.txt`, `kb_spr3.txt` chạy trên `t8_mat_bang_dam.dwg` → `t8_bc_dam_sua.dwg/.png`,
`t8_spr_dam_sua.dwg/.png` (ket_qua, gitignore). Sprinkler: 31 đầu hướng lên vì khoang đo theo nét dầm sơ đồ rộng 200 (thật 250) ra 12,1–12,4 m² > 12 m².
THÊM 16/11 tối (người dùng đồng ý làm cả hai): (d) Enter = mọi phòng của đầu báo tự bỏ phòng ≤ 60 m² có dấu hiệu lõi thang, buồng thang, WC
(`GomKhu` trong `NhanVung.cs`: tên block/layer, chữ phòng), in `bo_khu_khong_bao= m2=`; tầng 8 bỏ 2 WC (10,7; 13 m²), hành lang không tách được phòng
(gộp với buồng thang, giới hạn dò phòng có từ trước); (c) dây đi vòng: ô lưới cách mép vùng ≤ 0,4 m phạt x4, tầng 8 dây từ x 36020 sang 36520
(cách mép lõi 0,55 m). Test: ca 7 + kiểm dây cách mép trong mục "Sua 6 loi" của `chay_thu.ps1`.
CÒN LẠI (chưa làm): (a) khoang vẽ tay từng polyline `PCCC_VUNG` (không qua `Dam`) vẫn dim từng khoang — không phân biệt được khoang với phòng;
(b) lọc đầu phun không tách được hai phòng cùng loại đầu phun sát nhau qua một tường; (e) độ rộng dầm lấy theo nét vẽ, chưa theo nhãn.

## VIỆC 16/11 TỐI (4) — ỐP MẶT BẰNG DẦM VÀO KIẾN TRÚC + VẼ KHOANG DẦM: XONG
`12_KET_QUA/cad_test/2026-11-16/cong_trinh_drive/t8_mat_bang_dam.dwg`: mặt bằng tầng 8 + dầm chép nguyên nét từ file kết cấu (tờ "MẶT BẰNG DẦM TẦNG 7"), đổi layer
`AAP-TUONG`→`KC_DAM`, `AAP-TEXT`→`KC_DAM_CHU`, `AAP-TRUC`→`KC_TRUC`... (để không lẫn tường), dời khớp trục dx −1106627, dy −366924 (`scripts/tach_dam.lsp`,
chèn `-INSERT *kc_dam_t8.dwg`). 20 khoang K1–K20 polyline `PCCC_VUNG` theo mép trong dầm + chữ m² layer `PCCC_KHOANG_M2` (`scripts/tao_khoang.py`).
Dùng file này làm bản thử cho lỗi 4 bên dưới. Nhãn dầm của bộ kết cấu này ghi ngược `DS hXb` (`DS 400X250` = b 250, h 400, theo mặt cắt cùng tờ).
ĐÃ SỬA 16/11 (người dùng chốt): quy tắc vẫn là b x h (rộng x cao), nhưng `DocBxh` (Rai.cs) lấy số LỚN làm h nên đọc đúng cả nhãn ngược;
test `chay_thu.ps1` vùng C dùng nhãn `DS 700X300`. Giới hạn: dầm bẹt (rộng > cao) sẽ bị đọc thành dầm cao — gặp thì thêm lựa chọn.

## VIỆC 16/11 TỐI (2) — THIẾT KẾ LẠI TẦNG 8 BẰNG LỆNH GÕ TAY + HƯỚNG DẪN SỬ DỤNG: XONG
Người dùng muốn thấy plugin thiết kế bằng chính lệnh `PCCC_*`, báo cáo từng bước dùng lệnh nào, và file hướng dẫn dùng plugin.
Kịch bản lệnh chạy trong accoreconsole (`kb_bc2.txt`, `kb_spr2.txt`), kết quả `t8_bc_lenh.dwg`, `t8_spr_lenh.dwg`, `BAO_CAO_QUY_TRINH_LENH_PLUGIN.pdf`
(trong `12_KET_QUA/cad_test/2026-11-16/cong_trinh_drive/`, gitignore). Hướng dẫn: `07_CAD/00_QUAN_LY_DU_AN/HUONG_DAN_SU_DUNG.md` (repo) → `HUONG_DAN_SU_DUNG_PLUGIN.pdf`.
VIỆC ĐỂ LẠI (lỗi lộ ra khi chạy lệnh): (a) `PCCC_RAI` dò phòng theo khung chọn (`MatChon`) gộp lõi thang máy + sảnh vào văn phòng (293 m²) trong khi
`vung_tu_dong` ra đúng 269 m² — hai đường dò phải cho cùng kết quả; (b) `PCCC_ONG` mở PLINE bằng `SendStringToExecute` nên không chạy được trong
file .scr (toạ độ bị đọc thành lệnh); (c) `PCCC_TUYEN` chọn đầu phun bằng khung dễ dính phòng bên cạnh: nên lọc đầu phun theo vùng `PCCC_VUNG`.

## VIỆC 16/11 TỐI — THIẾT KẾ THỬ TẦNG 8 KOCHAM (BÁO CHÁY + SPRINKLER): XONG, CHỜ NGƯỜI DÙNG NHẬN XÉT ĐỂ TRAIN TIẾP
Người dùng gửi DWG Drive "TKTD KOCHAM FINAL 16-12.dwg" (hồ sơ thẩm duyệt điều chỉnh tầng 8 văn phòng, ~30 tờ), bảo xoá thiết bị PCCC, tự rải báo cháy,
chữa cháy, đi dây, đi ống, báo cáo "hiểu tới đâu". Kết quả ở `12_KET_QUA/cad_test/2026-11-16/cong_trinh_drive/` (gitignore, hồ sơ khách): gốc `goc/`,
mặt bằng sạch `t8_mat_bang.dwg`, `t8_bao_chay.dwg`, `t8_sprinkler.dwg`, spec `01_TRI_THUC_VE/b4_bao_chay.json`, `01_TRI_THUC_VE/b5_sprinkler.json`, báo cáo `bao_cao_thiet_ke_thu_t8.pdf`.
- Mặt bằng mọi tờ PCCC là một block "2333" chèn lệch xa tờ (dò bằng LISP `ssget "C"` trong accoreconsole); tách bằng xoá phần còn lại + EXPLODE + MOVE.
- Báo cháy: 8 đầu khói (gốc 18: gốc vẽ khung từng đầu, nghi khoang dầm), tổ hợp, EOL, dây 47 m. Sprinkler nhóm 1: 31 đầu (= gốc 28 + 3), ống DN65/50/32/25.
VIỆC ĐỂ TRAIN (điểm yếu plugin lộ ra, chưa sửa): (a) `vung_tu_dong` gộp hành lang với buồng thang; (b) `rai` vùng chữ L thêm đầu "phủ kín" ngay trên tường
(sprinkler không có cách tường tối thiểu); (c) `tuyen noi_tiep` đi chéo cắt lõi thang, chưa né tường; (d) chưa đọc mặt bằng dầm để chia khoang đầu báo;
(e) `bang ky_hieu` sprinkler dư cột "KÝ HIỆU" trống; nhãn DN đè ký hiệu đầu phun. Chờ người dùng trả lời: cao độ trần, dầm, hộp kỹ thuật thật, WC có đầu báo không.

## VIỆC 16/11 ĐÊM — RẢI NHANH, BỎ PHÒNG RÁC, THEO VÙNG VẼ SẴN, DIM THEO MẪU: XONG MÃ + TEST, CHƯA XEM TRONG AUTOCAD
Gốc: người dùng dán lỗi `PCCC_RAI` (mặt 763 079 m², "bước quá nhỏ"), mặt bằng phải rải đứng máy, "vừa dở vừa lag"; gửi ảnh mẫu dim (`12_KET_QUA/cad_test/2026-11-16/dim_mau.png`).
1. Nhanh (`NhanVung.cs` `CacMat`): dựng phòng block "Factory 1A4- 1st" 74 s → 2,9–4 s, giữ 57 phòng / 112 đầu như cũ. Đo từng bước: nối khe thẳng hàng ≤ 3 m
   nối MỌI đoạn cùng hàng (không chỉ đoạn gần nhất) sinh cầu chồng nhau, 23 triệu điểm cắt; HashSet<long> khoá cặp đỉnh băm hi ^ lo trùng hàng loạt
   (bước đỉnh 15 s, đi mặt 34–51 s); bước khe chữ T có cửa quét cả 30 nghìn đoạn mỗi đầu (15–19 s). Sửa: chỉ nối khe gần nhất ở cả hai đầu,
   bộ băm `KhoaLong`, lưới ô `LuoiDoan` cho bước 1b.
2. "Dở" (`Rai.cs` nhánh Enter mọi phòng + `NhanVung.cs`): (a) quét chọn cả block tờ thì nhận cả phòng trong hình chi tiết, mặt cắt (7 cụm, 18 phòng ngoài mặt bằng):
   `CumChinh` bỏ cụm (hộp bao cách ≤ 2 m) có tổng diện tích < 20 % cụm lớn nhất, báo `bo_cum=`; (b) polyline PCCC_VUNG người dùng vẽ sẵn (nét xanh hướng dẫn) không
   được dùng, plugin dựng phòng rồi vẽ chồng: `TheoVungCoSan` vùng vẽ sẵn nằm trong một phòng tự dựng (≤ 1,3 lần diện tích phòng) thay phòng đó, không vẽ lại,
   báo `theo_vung_co_san=`. Mặt bằng phải còn 39 phòng / 91 đầu, không còn đầu rơi ngoài mặt bằng.
3. Dim (`KtLuoi`, `Rai.cs`) theo mẫu người dùng: MỘT chuỗi ngang dọc hàng đông nhất (trên cùng), MỘT chuỗi đứng dọc cột đông nhất (gần giữa vùng), đường dim
   cách 2 x cao (sát thiết bị, trước đặt ngoài mép vùng); hàng / cột lệch lưới ≥ 2 thiết bị (so le) một chuỗi cho cả hàng; thiết bị lẻ: tường gần – thiết bị – lưới gần nhất.
Test mới `chay_thu.ps1`: cụm chi tiết + vùng vẽ sẵn (2 phòng x 4 đầu, 6 dim/phòng); thời gian dựng phòng trên `07_CAD\04_KIEM_THU\file_cad_test\test báo cháy.dwg` < 10 s (có file mới chạy).
`chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT; bundle đã build.
CHƯA: người dùng tắt hẳn AutoCAD mở lại để nạp bản mới, thử lại mặt bằng phải; chữ dim chuỗi đứng có thể đè chữ chuỗi ngang chỗ hai chuỗi cắt nhau (chưa né chữ);
ngưỡng cụm 2 m / 20 % cố định (nhà nhỏ tách rời bị bỏ thì bấm điểm trong phòng). Bước nối khe (`noi`) còn ~1,3 s, chưa tối ưu.

## VIỆC 16/11 (phiên nhánh, đã gộp vào main) — THỐNG KÊ BLOCK ĐỘNG THEO VISIBILITY: XONG MÃ + TEST, CHƯA XEM TRONG AUTOCAD
Học tư duy từ LHBBlockScheduler v9.7 (chỉ đọc tài liệu, không có mã nguồn, không chạy DLL): "chủng loại" = trạng thái Visibility; không có Visibility thì
tham số chữ có danh sách (Lookup); độ dài, góc, lật không làm chủng loại. Đã làm (`05_NEN_TANG/cad/Lenh.cs`, `Spec.cs`):
- `ChungLoai(br)`: Visibility (tên `Visibility*`) > Lookup chữ. `PCCC_BOC` thêm dòng `+ chủng loại "..."` dưới mã; tổng theo mã KHÔNG đổi (web, sơ đồ, PCCC_BLOCK đọc như cũ).
- `PCCC_BANG`: block động mỗi chủng loại một dòng, thêm cột "Chủng loại" (chỉ khi có block động); dòng lệnh `[TKPCCC] PCCC_BANG dong= chung_loai=`.
- Gán mã riêng từng trạng thái: `block_alias.json` khoá `"tên block|trạng thái"`; `PCCC_GAN` chọn block động thì hỏi Rieng/Chung. Spec `dem` thêm `dem_loai`.
- Test: `04_KIEM_THU/ThuBlockDong.cs` (DLL chỉ cho test) chèn block động từ bản vẽ mẫu Autodesk `Sample\en-us\Dynamic Blocks` (không đưa bản vẽ khách vào repo).
Việc sau (chưa làm):
1. Web báo giá / Excel chưa có cột chủng loại: JSON `PCCC_BOC` gửi web vẫn chỉ `{ma, sl}` (server `sach` lọc trường lạ). Thêm `chung_loai` vào `dong` + cột Excel
   là việc của module web (`04_BACKEND/src/server.ts`, xuất báo giá).
2. Tách theo kích thước (tham số độ dài) như ô "Tách theo kích thước" của LHB: chưa làm, mặc định không tách là đúng với đầu báo tia chiếu.
3. Ký hiệu trong ô bảng của dòng chủng loại vẫn là block thư viện theo mã (trạng thái mặc định), chưa vẽ đúng hình trạng thái.
4. Thử `PCCC_GAN` (Rieng/Chung) và `PCCC_BANG` trong AutoCAD thật trên bản chép `07_CAD/04_KIEM_THU/file_cad_test/BEAM_Quyetthang.dwg` (BÌNH CHỮA CHÁY 4 trạng thái, ĐÈN EXIT 5 trạng thái).

## VIỆC 16/11 TỐI (TIẾP) — GHI m² KHOANG + ỐNG NHÁNH TỰ CHỌN DN: XONG MÃ + TEST, CHƯA XEM TRONG AUTOCAD
1. `PCCC_RAI` khoang dầm (Dam, đầu khói): ghi "x,x m²" dưới tâm mỗi khoang, dấu X hồng ở khoang dưới ngưỡng 4 / 9 m², khoang < 1 m² bỏ ghi; layer `PCCC_KHOANG_M2`;
   tắt ở tab Khoang dầm (khoá `kd_ghi_m2`). Dòng lệnh `ghi_khoang= dau_x= bo_nho_1m2=`.
2. `PCCC_TUYEN` gõ `TuDong` thay mã ống: hỏi mức áp suất Den05 (đến 0,5 MPa, mặc định) / Tren05; ống góp cắt tại từng hàng, nhánh cắt tại từng đầu phun,
   mỗi đoạn DN nhỏ nhất có "số đầu tối đa" ≥ số đầu phun phía sau (bảng người dùng gửi 16/11: `03_DU_LIEU/ong_nhanh_dn.json`; DN70 = ONG_DN65; ONG_DN20 chưa có
   trong vat_tu.json nên lấy DN25 và báo); chữ DN ở đoạn đầu mỗi tuyến và chỗ đổi cỡ (layer PCCC_NHAN). Thẻ "DN≤", "DN>" ở trang Chữa cháy.
Test mới trong `chay_thu.ps1` (phòng 4 x 4 đầu: 20 đoạn, DN25 = 8, DN32 = 4, DN40 = 5, DN50 = 1, DN65 = 2) đạt, cả bộ TAT CA DAT.
CHƯA: in ảnh xem chữ DN, chữ m² đặt có đẹp không (dừng ở 81 % hạn mức 5 giờ); thu_gui.ps1; spec MCP `tuyen` chưa có TuDong.

## VIỆC 16/11 TỐI — GIAO DIỆN MỚI THEO 3 VIDEO PLUGIN (VPTTOOL, HTS_DESIGN): XONG MÃ + TEST, CHƯA XEM TRONG AUTOCAD
Người dùng gửi 3 video TikTok, dặn: lấy tư duy hay, nhanh, tự động, không phụ thuộc AI, giao diện đẹp như mẫu. Phân tích + việc chưa làm: `07_CAD/01_TRI_THUC_VE/mau/hoc-video-plugin-16-11.md`.
Đã làm (chỉ `module/ui/` + 1 hàm đọc ở `DayBc.cs`): thanh dọc thành ô biểu tượng màu; widget `NutIcon`, `ThanhTab`, `TieuDeNhom`, `KhungTrangThai` (`GiaoDien.cs`);
trang Báo cháy 4 tab RẢI ĐẦU BÁO · KHOANG DẦM (ranh giới, Tra cứu TCVN, h trần, rải `PCCC_RAI BC_KHOI Dam h`) · KIỂM TRA · ĐI DÂY, khung TRẠNG THÁI cuối mỗi tab
(`Lenh.DemVung` đếm PCCC_VUNG / PCCC_LOAITRU); lưới Tiện ích / Chữa cháy / Thống kê: tab viên thuốc + vòng tròn màu ghi mã tắt, palette hẹp thì 1 cột;
`BangTraCuu.cs` (bảng 5.9.1.1.6 đọc từ `02_DIEU_KHOAN/07_BAO_CHAY/MOD_dau_bao_khoi_khoang_dam.md`, build.bat chép cạnh DLL).
Xem thử ngoài AutoCAD: dựng exe giả lập lớp AutoCAD (scratchpad, không commit), chụp tab tối + sáng: đạt. `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT, bundle đã build.
CHƯA: `thu_gui.ps1` (AutoCAD đang mở bản vẽ của người dùng); người dùng tắt hẳn AutoCAD mở lại để nạp, xem tận mắt.
VIỆC KẾ (chờ người dùng chọn, xem mục 3 file kiến thức): 1 ghi m² từng khoang + đánh dấu ô nhỏ + bấm tay đặt giữa dầm; 2 ống nhánh tự chọn DN theo số đầu phun
(cần người dùng chốt bảng DN); 3 bước nhảy 100 mm + rải so le; 5 rải bằng block mẫu lấy trên bản vẽ.

## VIỆC 16/11 CHIỀU — SỬA "NHẬN SAI VÙNG, RẢI LINH TINH" (ảnh người dùng trên `test báo cháy.dwg`): XONG MÃ + TEST
Nguyên nhân 1: file để INSUNITS 1 (inch) mà vẽ mm → plugin coi 1 m = 39 đơn vị (khe cửa không khép, lòng tường thành phòng, bước 0,4 m): 8 837 đầu trong 684 "phòng".
Sửa: `KiemDonVi` (`Lenh.cs`, gọi đầu `PCCC_RAI`, `PCCC_DAYBC`): khổ EXTMIN–EXTMAX theo INSUNITS > 2 km (hoặc < 2 m) mà theo mm (m) ra 5 m – 2 km thì đặt lại INSUNITS, báo `don_vi_doi=`.
Nguyên nhân 2: vùng xanh lá bên phải (PCCC_VUNG) vẽ về đúng điểm đầu nhưng Closed = 0 → không được coi là vùng. Sửa: `KinPl` (`Rai.cs`) cho mọi chỗ đọc vùng.
Chạy lại trên bản chép file mẫu: rải đúng 2 vùng xanh, mỗi vùng 15 đầu, lưới 3 × 5 bước 7,9 × 9,4 m (ảnh `12_KET_QUA/cad_test/2026-11-16/rai_xanh.png`).
`chay_thu.ps1` 147/147, `thu_mcp.ps1` đạt, bundle build lại. CHƯA: người dùng tắt hẳn AutoCAD mở lại để nạp, thử lại trên máy.

## VIỆC 16/11 — 5 YÊU CẦU BÁO CHÁY (người dùng gửi `07_CAD\04_KIEM_THU\file_cad_test\test báo cháy.dwg`: trái hệ địa chỉ, phải hệ thường): XONG MÃ + TEST
Bản chép, dump, ảnh ở `12_KET_QUA/cad_test/2026-11-16/` (gitignore). Kiến thức đọc từ mẫu: `07_CAD/01_TRI_THUC_VE/ve/bao_chay/day_zone.md`.
1. Phân vùng: vùng tự dựng bám khấc cột, cung cửa (44–53 đỉnh) → `LamGon` (`NhanVung.cs`, ngưỡng 1 m): bỏ khấc nhỏ ra đường ngoài, giữ khấc lớn (lõi thang);
   đa giác của mẫu ra 8 đỉnh, 1 029 m² (vùng anh vẽ tay 1 041 m²). Áp cho `PCCC_RAI` và `vung_tu_dong`.
2. Dim: `PCCC_RAI` tự dim sau khi rải (`KtLuoi`, `KtSauRai` trong `Rai.cs`): mọi cột một chuỗi X, mọi hàng một chuỗi Y, hai đầu tới mép vùng; spec `rai` `kt` dùng chung.
3. Trang Cài đặt: kiểu dim (DimStyle bản vẽ hoặc PCCC_KT), cách dim (chuỗi / chuỗi + chéo góc / không), layer dim; lưu `cai_dat.json` qua `CaiDat.cs` (plugin + palette dùng chung).
4. `PCCC_DAYBC` (`DayBc.cs`): hệ thường một đường vuông góc, điện trở cuối ở thiết bị xa tủ nhất, chuông xương cá; hệ địa chỉ mạch vòng tủ → module / thiết bị địa chỉ → tủ,
   đầu báo + nút nhấn thường về ZM gần nhất, chuông thường về CM, chuông địa chỉ về R2ML. Nhận block lạ theo chữ (ZM, CM, RM/R2ML, NUT NHAN, CHUONG). Mã mới trong
   `03_DU_LIEU/vat_tu.json`: BC_KHOI_DC, BC_NHIET_DC, BC_NUTAN_DC, BC_CHUONG_DC, BC_ZM, BC_CM, BC_R2ML. Chạy trên bản chép file mẫu: 0 đoạn xéo (ảnh `12_KET_QUA/cad_test/2026-11-16/daybc.png`).
5. Bảng layer dây / ống ở trang Cài đặt (thêm, xoá, lấy layer có sẵn trong bản vẽ, Lưu); trang Báo cháy mục 6 chọn dây cho 9 loại thiết bị + nút ĐI DÂY.
Kèm: `PCCC_DAT` gõ đúng cả tên ("dau bao nhiet") nhận mã đó dù tên khác chứa nó. `chay_thu.ps1` 145/145, `thu_mcp.ps1`, `npm test` 68/68 đạt; `build.bat` đã build vào bundle.
CHƯA: `thu_gui.ps1` (AutoCAD đang mở lúc làm, không chạy được), xem tận mắt trang Cài đặt + Báo cháy mục 6 trong AutoCAD; dây khác layer còn chồng nhau trên cùng đoạn
(chưa dời song song); mạch vòng địa chỉ đi đường ngắn, chưa bám chu vi như mẫu. File mẫu để INSUNITS 1 (inch) mà vẽ theo mm: đặt INSUNITS 4 trước khi chạy plugin.
VIỆC KẾ: chờ người dùng thử, báo lỗi thì sửa theo bảng "Sửa gì vào đâu" của `07_CAD/README.md`.

## VIỆC 15/11 — LUẬT DẦM (người dùng bổ sung): XONG
Khoang dầm phải xét cả độ sâu dầm d (b x h) lẫn chiều cao trần h (5.9.1.1.6). `PCCC_RAI` từ khoá Dam: bấm nét DẦM mẫu (tách khỏi nét tường, `NenVung.BoMau`);
d lấy từ ký hiệu "b x h" (vd `B1 (400x600)`, chữ trong block cũng đọc) gần nhất trong 10 m; không có ký hiệu thì hỏi một cỡ cho cả mặt bằng hoặc `TungDam`
(chọn line dọc dầm rồi nhập b x h từng nhóm); dầm d ≤ 0,3 m bỏ (trần phẳng, khoản a); dầm không ký hiệu gần, không cỡ chung: coi là sâu.
Test `chay_thu.ps1`: 3 phòng có ký hiệu (sâu / nông / lưới nhỏ), 1 phòng hỏi cỡ chung, 1 phòng TungDam: TAT CA DAT.

## VIỆC 15/11 RẠNG SÁNG — 7 VIỆC PLUGIN CÒN THIẾU SO VỚI BẢN VẼ MẪU: XONG (người dùng chọn làm hết; dặn tới 95 % ghi tiến độ, không push, đợi reset 5:00 tự làm tiếp)
1–2 `PCCC_KYHIEU`, `PCCC_QUYDINH` + spec `bang` (`09_PCCC/05_THONG_KE/cad/BangMb.cs`); 3 dim bước tia beam (`KtTia`, layer `PCCC_BC_TIA_KT`, thông báo `kt=`);
4 `PCCC_DAY` hỏi tên zone (nhãn "VỀ TỦ TTBC - ZONE n" + diện tích vùng PCCC_VUNG), điện trở cuối dây ở mút mạch hở dây báo cháy;
5 `PCCC_RAI` từ khoá Dam với đầu khói: khoang ≥ 9 m² (trần ≥ 4 m) / 4 m² (2–4 m) rải từng khoang, khoang nhỏ gom rải như trần phẳng (5.9.1.1.6 c–f);
6 `PCCC_THOATNAN` (hatch ANSI31 layer PCCC_THOAT_NAN; luật gạch chéo hiện hữu bỏ qua layer PCCC_*), `PCCC_VUNGBV` mã hệ HVT: vòng nét đứt in được;
7 `PCCC_THUYETMINH` (văn mẫu `07_CAD/01_TRI_THUC_VE/ve/mau-thuyet-minh-pccc.md`, build.bat chép cạnh DLL). `chay_thu.ps1`, `thu_mcp.ps1` TAT CA DAT.
CHƯA: thu_gui (không đổi giao diện), nút trên palette cho 4 lệnh mới (đang chỉ có ở trang Lệnh); xem tận mắt trong AutoCAD. VIỆC KẾ: chờ người dùng.

## VIỆC 14/11 KHUYA — HỌC BỘ BẢN VẼ PCCC MẪU (DWG): XONG
Người dùng đưa `07_CAD/04_KIEM_THU/file_cad_test/` (đã thêm vào `.gitignore`) + thư mục hồ sơ một xưởng trên Drive; dặn KHÔNG đụng file gốc, cần thì save as riêng.
Đã chép sang `12_KET_QUA/cad_test/hoc_mau/` (gitignore), dump bằng `dump2.lsp` (MTEXT đủ đoạn mã 3), in PNG vài tờ. Kết quả:
`07_CAD/01_TRI_THUC_VE/mau/hoc-ban-ve-mau-dwg.md` (bộ tờ, quy ước, beam, zone, sprinkler; mục 6 = 7 việc plugin còn thiếu so với mẫu) và
`07_CAD/01_TRI_THUC_VE/ve/mau-thuyet-minh-pccc.md` (27 đoạn thuyết minh chép nguyên văn, đã bỏ tên khách, địa chỉ, số GCN). VIỆC KẾ: chờ người dùng chọn làm việc nào ở mục 6.

## VIỆC 14/11 ĐÊM — RẢI THỬ BẢN VẼ THẬT "BEAM QUYẾT THẮNG.dwg" + THUYẾT MINH: XONG 19h40, ĐANG CHỜ NGƯỜI DÙNG DUYỆT (không làm thêm)
KẾT QUẢ (12_KET_QUA/cad_test/2026-11-14/quyet_thang/, gitignore): `BEAM_QUYET_THANG_rai.dwg`, `thuyet_minh.md`, `rai_ket_qua.png` đã gửi người dùng.
5 bộ `BC_BEAM` (xưởng 1: 3 tia, xưởng 2: 2 tia) + 27 `BC_KHOI`, 7 zone (5.7.2.1: tách mái che dọc, phòng bơm, trạm vì không có lối vào từ trong nhà), `PCCC_KT` mù 0 %.
Rải trên tờ "THUYẾT MINH CÔNG TRÌNH" (block `A$Cbcabb6d6` chèn tại 1076601.6, 218732.6); kịch bản `final.scr` (tạo bằng python, điểm bấm phòng ở `phong_diem.json`).
Luật mới trong `NhanVung.cs` (test `chay_thu.ps1` ca 4300000–4477000): ô X → `TachOX` (bỏ 2 chéo, vùng loại trừ, `o_x=`);
hatch ANSI31–36 / User 45° → `gach_cheo=`, Enter mọi phòng thì bỏ vùng (`bo_phong=`); khe 3–12 m (`HO_CUA_MAX_M`) khép khi có ký hiệu cửa
(`GomCua`: cung 60–120° r 0,4–3 m, block tên/layer CUA/DOOR) hoặc tường 2 nét cùng hở (`SongDoi`); khe chữ T có cửa (tia từ đầu tường); chữ T / góc L hụt 2–10 mm tự nối.
Bài học chạy accoreconsole trên bản vẽ khách: PICKBOX mặc định 13 px ≈ 1,8 m ở zoom cả tờ → bấm nét mẫu trượt sang nét khác; đặt `PICKBOX 2` rồi trả `13`;
bấm nét mẫu xa thiết bị / tia vừa vẽ; SAVEAS tên đã có thì hỏi ghi đè, treo kịch bản (xoá file trước).
VIỆC KẾ: chờ người dùng xem `thuyet_minh.md` mục 5 (7 điểm cần duyệt), chốt hoặc tự sửa; KHÔNG tự làm thêm.
File gốc (hồ sơ khách, KHÔNG commit, KHÔNG sửa file gốc): `D:\1.DRIVE CÔNG TY\My Drive\1.PHÒNG THIẾT KẾ\1. HỒ SƠ THẨM DUYỆT\10. Năm 2026\1. Xưởng\XƯỞNG BAO BÌ QUYẾT THẮNG\BEAM QUYẾT THẮNG.dwg`.
Làm trên bản chép ở `12_KET_QUA/cad_test/2026-11-14/quyet_thang/` (gitignore), chạy accoreconsole, in PNG kiểm. Cả tờ là MỘT block (không có nét rời).
Màu nét: xanh lá = nhà văn phòng, phòng 2; xanh dương = 2 xưởng, mái che; hồng = cửa; đỏ đứt = ranh đất; gạch chéo = công trình hiện hữu.
Người dùng chốt (14/11 đêm):
1. Ô có dấu X (hai đường chéo) = LỖ THÔNG TẦNG: không bố trí → plugin nhận ô X (2 đoạn cắt nhau gần trung điểm, 4 đầu mút là 4 góc) thành vùng loại trừ, bỏ 2 đường chéo khỏi dựng phòng.
2. Mái che không công năng: VẪN RẢI (người dùng tự xoá nếu thấy không ổn).
3. Công trình hiện hữu (gạch chéo): KHÔNG rải.
4. CỬA: người dùng chốt (14/11 đêm, sau khi nghe giải thích ngưỡng `HO_CUA_M` 3 m) "cứ có cửa mình khép lại 1 vùng": khe tường có ký hiệu cửa (cung cánh,
   block cửa, kể cả cửa cuốn xưởng > 3 m) thì khép vùng qua khe cửa, không phụ thuộc bề rộng; khe không có cửa vẫn theo ngưỡng 3 m.
   XONG việc rải + thuyết minh thì DỪNG, chờ người dùng xem, chốt duyệt hoặc tự chỉnh tiếp; không làm thêm việc khác.
5. Phân vùng: 2 xưởng riêng (tách bởi lỗ thông tầng); có tường ngăn cháy thì tách; dính nhau thì rải chung; phòng cách bởi tường / vách → vùng riêng,
   gom zone báo cháy theo TCVN 7568-14:2025 5.7.2.1 (người dùng gửi ảnh): zone ≤ 2000 m², kích thước ≤ 100 m, một tầng; phòng không liền kề gom một zone
   khi lối vào cách nhau ≤ 10 m và nhìn thấy nhau; 5.7.2.3 không gian che kín ≤ 500 m² gộp được nếu tổng đầu báo ≤ 40; 5.7.2.5 một vùng phát hiện thuộc một vùng báo động.
6. Rải luôn + viết thuyết minh công trình (bảng phòng, m², loại đầu báo, số lượng, zone, căn cứ). Tên file "BEAM": xưởng cao dùng đầu báo tia chiếu `BC_BEAM` (vẽ tia), văn phòng đầu khói điểm.
Bước: (1) dump layer/màu/hình trong block bằng LISP; (2) thêm luật ô X (NhanVung.cs + test); (3) PCCC_RAI trên bản chép (bấm nét mẫu xanh lá + xanh dương);
(4) gom zone, viết `thuyet_minh.md` ở thư mục kết quả, gửi người dùng; (5) ghi file này + LICH_SU, commit, push.
(Lịch sử) DỞ Ở ĐÂU (14/11 ~16h30, hạn mức 93 %, dừng theo luật; 19h03 đã làm tiếp xong — xem KẾT QUẢ ở trên):
- Đã chép file gốc thành `12_KET_QUA/cad_test/2026-11-14/quyet_thang/goc.dwg`; `dump.lsp` + `dump.scr` (accoreconsole /i goc.dwg /s dump.scr) ghi `dump.txt`:
  dòng `L|layer|màu|nét`, `M|...` đối tượng model space, `B:<block>|...` nội dung block (kiểu|layer|màu|truecolor|nét|tên block|p10|p11|...).
  Tóm tắt bằng python đọc mã `mbcs`. INSUNITS 4 (mm). Model space 5 500 đối tượng (1 607 sprinkler `*U313`, 197 đầu khói, ống DN…), 99 block; bản vẽ nhiều tờ.
- Chữ "XƯỞNG 1", "XƯỞNG 2" của ảnh người dùng: MTEXT model space màu 9 tại (1583239, -126826), (1552172, -124044).
- Ứng viên block nền (ảnh: nét xanh dương + xanh lá): `A$Cbcabb6d6` (243 đối tượng: màu 7: 67, xanh lá 3: 62, 8: 36, 9: 13, 5: 10), chèn 5 lần trên layer
  `0.10-140` (màu 140 xanh dương: nét layer 0 ByLayer trong block ăn màu này), ví dụ điểm chèn (1080015, -559902), (1076602, -176384). CHƯA xác nhận lần chèn nào
  phủ vùng ảnh (tính khung bao block ra số lạ, có thể block chứa đối tượng ở xa).
- BƯỚC KẾ: in PNG cửa sổ quanh chữ XƯỞNG bằng PCCC_SPEC `{"ops":[{"op":"anh","hop":[1480000,-200000,1680000,-50000],"rong":1600}]}` trong accoreconsole
  (NETLOAD bundle\Contents\TKPCCC.Cad.dll), xem ảnh, xác định block + 2 điểm nằm trên nét xanh lá, xanh dương (bấm nét mẫu); rồi luật ô X, PCCC_RAI, zone, thuyết minh.

## VIỆC 14/11 TỐI — HỢP NHẤT ADDIN MẪU (video + spec người dùng): ĐANG LÀM, danh sách việc `07_CAD/00_QUAN_LY_DU_AN/viec/viec_video_addin.md`
Người dùng dặn: làm HẾT theo spec `PROMPT_HOP_NHAT_PLUGIN_PCCC_CAD.md` (ngoài repo, đường dẫn trong file việc), không tra TCVN 7568 (trị số đã có trong
`03_DU_LIEU/khoang_cach_rai.json`), KHÔNG review giữa chừng: xong toàn bộ người dùng tự cho Fable kiểm. Đợt 1 xong (trang Báo cháy `PCCC_BOTRI`, `PCCC_RAI` HeSo/Dam/XemTruoc,
BC_BEAM vẽ tia, `PCCC_DAY` dây loop, cự ly 45 m). Đợt 2 xong (trang Tiện ích `PCCC_TIENICH` 27 thẻ, 8 lệnh mới `plugin/TienIch.cs`): `chay_thu.ps1` 109/109,
`thu_gui.ps1` TAT CA DAT. Đợt 3 xong (vùng loại trừ `PCCC_LOAITRU`, xem trước vẽ tạm, `PCCC_KT` vùng mù, Bố trí nhanh, preset): `chay_thu.ps1` 113/113.
Đợt 4 xong (trang con ADIM 5 bước, `PCCC_ADIM` lọc Mline): `chay_thu.ps1` 114/114, `thu_mcp`, `thu_gui` đạt.
Luật hạn mức (người dùng dặn 14/11): tới 95 % thì ghi 2 file này + push; 19h reset thì TỰ làm tiếp, toàn quyền. Đợt 5 xong (thanh dọc 9 phân hệ, thêm Chữa cháy, Thống kê; Bố trí nhanh đa giác đều). Sau đó: TZ `PCCC_TACHVUNG`, MZ `PCCC_KHUVUC`, vòng tròn PCCC_VUNG / PCCC_LOAITRU làm vùng (Bố trí nhanh "Tròn"): `chay_thu.ps1` 117/117,
`thu_gui` đạt. Thêm: trang ADIM bấm trước 2 mép tường (`PCCC_ADIMMOC`, hiện toạ độ), trang Báo cháy hiện kết quả kiểm vùng mù: 118/118.
Bước "Công năng" của trang Báo cháy đọc `01_TRI_THUC/07_BAO_CHAY/chon-loai-dau-bao.md`; ống gió (layer ONG_GIO / DUCT) dịch đầu báo: `chay_thu.ps1` 119/119.
ĐÃ XONG HẾT danh sách spec làm được (file việc, mục "Còn lại" chỉ còn việc của người dùng). VIỆC KẾ: người dùng mở AutoCAD xem, cho Fable kiểm toàn dự án;
lỗi họ báo thì sửa theo `07_CAD/README.md` bảng "Sửa gì vào đâu". Người dùng tự mở AutoCAD xem và cho Fable kiểm.

## VIỆC 14/11 CHIỀU — PCCC_RAI TREO CAD: XONG MÃ + TEST (chi tiết `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md` 14/11 chiều)
`PCCC_RAI` mới: mã → (trần | S, m², cách tường) → theo hàng → QUÉT CHỌN mặt bằng → bấm NÉT PHÂN VÙNG MẪU (mỗi màu một lần, bấm được nét trong block; Enter = tự nhận từ tường)
→ "Bấm điểm trong phòng cần rải, Enter = mọi phòng [TatCa]" → vẽ vùng `PCCC_VUNG` rồi rải. Polyline kín layer `PCCC_VUNG` trong vùng chọn dùng thẳng.
Hết treo: chỉ đọc đối tượng đã chọn, dựng mặt một lần (`MatChon`, `CacMat`), bỏ `VungBam` + `TraceBoundary`. Enter = mọi phòng (`PhongThat`): bỏ mặt 2A/P < 1 m hoặc < 1 m², bỏ mặt CHỨA phòng khác
(khung giấy, vòng tường ngoài; sảnh có lõi thang ở giữa thì bấm điểm). `chay_thu.ps1` 96/96 (thêm: bản vẽ 1 block + nét xanh/đỏ ra đúng 3 vùng; khung giấy chứa 2 phòng ra 2 phòng),
`thu_mcp.ps1` TAT CA DAT, `build.bat` đã build vào bundle. Đổi model 14/11: `cad-ve` Sonnet, Gemini mặc định `gemini-4-argon-medium`.
CÒN: người dùng tắt hẳn AutoCAD, mở lại, thử trên `PCCC HOÁ CHẤT.dwg` và bản vẽ xưởng bao bì (ảnh `12_KET_QUA/cad_test/2026-11-14/`); chưa biết nét xanh/đỏ thật là màu ACI hay
true color, ByLayer hay đặt riêng (khoá so khớp = layer + màu thật). Mẫu chỉ lấy nét liền (nét đứt đỏ ranh đất bị bỏ), không lấy hatch. Review Opus max chưa làm.

## VIỆC 14/11 — XONG PHẦN MÃ, đã gộp vào `main` (kế hoạch, hợp đồng key: `07_CAD/00_QUAN_LY_DU_AN/viec/viec_14_11.md`; nhật ký `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`)
Quy trình vẽ 6 bước + `tuong`/`cua`/`kt_chuoi` + `PCCC_TRUC/TUONG/CUA/ADIM/CDIM`; palette `PCCC` (bot chat, Cài đặt 3 giao diện); ảnh block nền đen;
bản quyền (`PCCC_BANQUYEN`, KeyGen, Apps Script). Test tự động đạt hết. VIỆC KẾ, theo thứ tự:
1. XONG 14/11 10:40: `thu_gui.ps1` 12/12 trên AutoCAD thật (palette `PCCC`, 8 thẻ quy trình, Thư viện 43 block ảnh nền đen, Lệnh 20 lệnh, MCP thật); palette hẹp:
   khung Hành động xuống đáy, ẩn cột phụ. CÒN xem tận mắt: đổi giao diện tại chỗ, bot chat chạy cùng cầu nối,
   `PCCC_BANQUYEN`, chặn lệnh ở bản `phat_hanh` (giả định `GlobalCommandName` có "#" khi lệnh kết thúc chưa thử). Bot chat cần `claude` CLI đăng nhập lại (`claude` → `/login`; 14/11 báo OAuth hết hạn).
2. Review Opus max (`cad-review`) cho mốc 13/11 + 14/11 (`git diff 4ba0ba7..HEAD -- cad`).
3. Người dùng làm 1 lần theo `07_CAD/11_BAN_QUYEN/HUONG_DAN.md` (tạo khoá, Sheet, Apps Script, web app, URL vào `07_CAD/03_DU_LIEU_VE/ban_quyen/cau_hinh_ban_quyen.json`), rồi thử Apps Script thật.
4. Rủi ro gói A: tường giao chữ T còn nét thò qua mặt tường; `cua` chỉ cắt tường hai nét thẳng; CDIM nhớ chuỗi cho cả phiên. Gói B: phân hệ Lệnh (bảng 880 px) chật trong palette 400 px;
   nút Dừng bot chỉ tắt `claude.cmd`, không tắt tiến trình con; chưa có block màu để thử nhánh ByLayer/ByBlock/true color.
5. Để sau (ý của file tham khảo): phân hệ Báo cháy có thanh trượt k % + KPI, xem trước TransientGraphics, hoàn tác lượt bố trí, tiện ích đánh số / kiểm trùng / kiểm layer.
6. XONG 14/11 14:35 (người dùng yêu cầu): gõ `?` ở dấu nhắc mã (`PCCC_RAI`, `PCCC_DAT`, `PCCC_TUYEN`, `PCCC_VUNGBV`, `PCCC_GAN`) mở bảng chọn
   `ui/BangChonVatTu.cs` (ký hiệu, tên, mã, tìm không dấu, Enter/bấm đúp chọn) thay cho in dòng lệnh; gõ chữ khớp nhiều mã cũng mở bảng lọc sẵn.
   `thu_gui.ps1` 19/19 trên AutoCAD thật (kịch bản `PCCC_DAT ?`: 43 dòng, lọc 'dau bao khoi' 3 dòng, bấm Chọn đặt 2 BC_KHOI); `chay_thu.ps1` 96/96, `thu_mcp.ps1` đạt.
   Bài học test: gửi lệnh qua COM chập chờn (`RPC_E_CALL_REJECTED`); UIA `RootElement` không thấy hộp thoại modal mở từ kịch bản, phải `EnumWindows` + `WM_SETTEXT`/`BM_CLICK`;
   phím tắt (`PHX`) gửi lệnh bất đồng bộ nên để cuối kịch bản. CÒN: review Opus max cùng mốc 14/11.
7. Gemini (skill `tkpccc-phoi-hop-model` gốc repo): CHẠY ĐƯỢC 14/11 qua Antigravity CLI `agy` (Gemini CLI bị Google từ chối tài khoản cá nhân);
   thử PDF mẫu đúng 10/10. CÒN: đo token trước/sau trên
   `12_KET_QUA/cad_mau/drive_goc/cong_trinh.pdf` (bóc trục, kích thước trang mặt bằng), ghi `LICH_SU.md`.

## NGƯỜI DÙNG TEST 13/11 — 4 VIỆC LÀM SONG SONG VỚI VIỆC DỞ Ở PHIÊN SAU (dặn: chỉ ghi nhận, phiên reset 5 giờ kế tiếp mới làm)
**XONG CẢ 4 VIỆC (13/11 chiều)**: 3 phiên song song trên 3 nhánh, đã gộp vào `main` (sửa tay xung đột `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`, `07_CAD/04_KIEM_THU/chay_thu.ps1`;
phép kiểm `vung_tu_dong` dời sang gốc x 2600000). Sau gộp: build đạt, `chay_thu.ps1` + `thu_mcp.ps1` TAT CA DAT. Chi tiết, việc còn lại từng mục: `07_CAD/00_QUAN_LY_DU_AN/viec/viec1.md`,
`viec2.md`, `viec3_4.md`. CHƯA: review Opus max cho mốc này; xem dim chéo góc và `vung_tu_dong` trên DWG thật của người dùng; `thu_gui.ps1` sau gộp chưa chạy lại.
Ảnh người dùng gửi: `12_KET_QUA/cad_test/2026-11-13/` (không commit). Làm song song = chia agent theo file không chồng nhau (Rai.cs / module/ui / SoDo.cs), mỗi lúc chỉ một agent sửa một file.
1. RẢI SAI KHOẢNG CÁCH (`1_rai_6771.png`): vùng đa giác lồi lõm, người dùng đặt bước tối đa 10,5 m, cách tường tối đa 1/2 bước (5,25 m), nhưng có đầu báo cách tường 6771 mm
   (đo theo phương đứng tới cạnh xiên dưới). Sửa `rai` / `PCCC_RAI` để mọi điểm của vùng (kể cả góc nhọn, cạnh xiên) nằm trong bán kính phủ theo bước và cách tường; thêm phép kiểm với chính đa giác đó.
   Kèm: KHÔNG hỏi người dùng khoảng cách hay m². Nối với tiêu chuẩn báo cháy (skill `tkpccc-tra-quy-chuan`, `01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md`, `07_CAD/02_LUAT_VE/LUAT.md`): lấy bước, cách tường,
   diện tích bảo vệ tối đa theo loại đầu báo + chiều cao trần (và sprinkler theo TCVN 7336) rồi tự thiết kế. Trị số vẫn đọc từ file luật/knowledge, không viết cứng trong mã C#.
   Kèm (dặn 13/11, ảnh `5_dim_cheo_goc_7m2.png`): đầu báo GẦN GÓC phòng phải có kích thước CHÉO (aligned) từ đầu báo tới góc tường, ví dụ 7,2 m; KHÔNG vẽ vòng tròn bán kính.
   Khoảng cách chéo góc tối đa lấy theo tiêu chuẩn báo cháy (skill `tkpccc-tra-quy-chuan` / `01_TRI_THUC_VE/`), không viết cứng. Ảnh mẫu còn ghi kích thước bước (10,2) và cách tường (5,1) theo hai phương.
2. TỰ NHẬN DIỆN TRỤC / TƯỜNG (`2_mat_bang_khong_polyline.png`): người dùng rải trên mặt bằng kiến trúc thật mà không vẽ polyline kín thì plugin báo lỗi. Phải tự phân biệt đâu là trục
   (nét chấm gạch, layer trục), đâu là tường (cặp nét song song, layer tường, cột), tự dựng polyline vùng từng phòng; người dùng CLICK vào một vùng là rải theo mục 1.
3. GIAO DIỆN PANEL BLOCK (`4_panel_block_hien_tai.png` bị chê xấu, đơn điệu): tham khảo GIAO DIỆN (không chép tính năng) của `3_mau_ux_thong_ke_block.png`:
   bảng có cột ảnh ký hiệu lớn, tên đậm, cột đơn vị, số lượng tô màu, nút thao tác tròn màu ở đầu dòng; khung "Hành động" bên phải với nút xanh đậm bo góc, ô chọn, ảnh xem trước,
   ô tổng số nổi bật; thanh tìm kiếm trên đầu; tiêu đề nhóm nền xanh. File `07_CAD/15_THU_VIEN_BLOCK/ui/BangBlock.cs`; sửa xong chạy `thu_gui.ps1` (chỉ khi không có AutoCAD nào mở).
4. `PCCC_HELP` THÀNH PANEL: bảng danh sách mọi lệnh (tên lệnh, việc làm, cách dùng ngắn), tìm kiếm được, SỬA ĐƯỢC PHÍM TẮT (alias) ngay trong panel, lưu lại cho lần sau
   (gợi ý: ghi alias vào file cạnh DLL hoặc acad.pgp của người dùng, có sao lưu; hỏi người dùng nếu phải sửa file cấu hình AutoCAD). Panel để ở `module/ui/`, cùng kiểu với panel Block mới.

## GHI 13/11 CUỐI NGÀY (tuần của người dùng còn ~5 %, dừng, chưa làm thêm)
- Chuỗi agent `cad-thiet-ke` → `cad-ve` → `cad-kiem` CHƯA chạy thử: cần AutoCAD có plugin. Nối tự động đã thử ĐƯỢC (không đổi cấu hình): PowerShell
  `[Runtime.InteropServices.Marshal]::GetActiveObject("AutoCAD.Application").ActiveDocument.SendCommand('(command "_.NETLOAD" "D:/1_Claude/TKPCCC/cad/TKPCCC.bundle/Contents/TKPCCC.Cad.dll") ')`
  rồi `cad_tt` ra `ok`. Lúc thử AutoCAD mở `PCCC HOÁ CHẤT.dwg` của người dùng (KHÔNG vẽ vào); chạy chuỗi trên bản chép `12_KET_QUA/cad_mau/cad/t1_spr.dwg`.
- G7 Hub (người dùng muốn "cài MCP một lần, sau mở CAD là có"): làm `14_HUB/` → `TKPCCC.Hub.exe` bản đầu gồm (1) autoload plugin: registry HKCU
  `Software\Autodesk\AutoCAD\R24.0\<ACAD-id>\Applications\TKPCCC` (LOADER, MANAGED=1, LOADCTRLS=2), có lệnh gỡ; (2) ghi `mcpServers` cho Claude Code/Desktop, sao lưu trước; (3) chẩn đoán + thử bắt tay MCP.
  Chạy thử trên thư mục giả trước; ghi registry/cấu hình máy thật phải hỏi người dùng. Việc nhỏ hơn có thể làm trước: cho `TKPCCC.Mcp.exe` tự NETLOAD qua COM như trên (Bước 6).

## TRẠNG THÁI (cập nhật 2026-11-13, 09:30) — ĐỌC TRƯỚC KHI LÀM TIẾP
- 13/11: `so_do` `bc` LÀM LẠI giống quy cách trang 11 hồ sơ thật (commit `b0af585`, `f07433c`): bảng ký hiệu (mẫu nét theo layer dây), ghi chú, bảng tính nguồn phụ lục C
  TCVN 7568-14:2025 (hệ số, dòng tĩnh/báo cháy từ spec; ra đúng 4081 mA, 8,20568 Ah), tủ có đèn zone, điện thoại, tiếp địa, nguồn 220 V/24 V, bó dây FR có elip, zone giám sát van,
  cột còi đèn, zone dự phòng, liên động ngang, tiêu đề. Nhãn zone 3 dòng: khu vực có tầng / DIỆN TÍCH BẢO VỆ: x M² / ZONE n (zone theo tầng lấy từ trang 5–8).
  Ký hiệu: block có sẵn trong bản vẽ được GIỮ (NapBlock không ghi đè, riêng PCCC_LIB cập nhật); bộ mặc định lấy từ nét PDF (`07_CAD/15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json`, script
  `07_CAD/.claude/skills/tkpccc-cad-console/scripts/hinh_tu_pdf.py`). Mã mới: `BC_CHI_THI`, `BC_CHI_THI_HL`, `BC_COI_DEN`, `BC_DIEN_THOAI`, `DAY_BC_10`, `DAY_BC_10_FR`, `DAY_NGUON_15`, `DAY_NGUON_15_FR`.
  Review Opus max (`12_KET_QUA/cad_review/review_2026-11-13.md`): 0 CHẶN, 3 NÊN SỬA, 9 GHI CHÚ, 14 chỗ khác trang 11. ĐÃ SỬA 3 NÊN SỬA + cỡ thiết bị chỉ thị (tỉ lệ 1,47), dây nối nét đứt;
  `chay_thu.ps1` 78/78, `thu_mcp.ps1` 9/9.
  VIỆC KẾ: (1) XONG 13/11: mã `BC_KHOI_TRAN` (đầu báo khói trên trần, hình S khung vuông từ PDF), bảng ký hiệu có dòng này, ví dụ zone 4, 9 dùng mã này; (2) XONG 13/11: zone có chỉ thị HL cách hàng trên ≥ 60 pt
  (phép kiểm chỉ đo zone 4 vì `doc chu` trả tối đa 40 chữ; zone 9 chưa kiểm, chưa xem ảnh); (3) XONG 13/11 cuối phiên: cột đầu bảng tính nguồn rộng gấp 1,7 cột số (chưa xem ảnh; BUNDLE CHƯA BUILD LẠI sau sửa này: đầu phiên chạy `caduild.bat`); (4) các chỗ khác trang 11 còn lại trong review 13/11 (hàng zone không cách đều như bản gốc, ký hiệu theo cột cố định, cột bảng tính rộng đều); sinh sơ đồ từ MẶT BẰNG CAD
  báo cháy (đọc `dem` theo zone + diện tích vùng); hỏi người dùng kiểu sơ đồ sprinkler (không gian trục đo hay nguyên lý phẳng); đọc trang 46, 58, 63 khi làm sơ đồ âm thanh, hút khói, cấp điện.

## TRẠNG THÁI (cập nhật 2026-11-12, 19:05) (cũ)
- 19:05 ngày 12/11: G5 `so_do` đã có 2 hệ: `he`:"spr" (sơ đồ nguyên lý phẳng sprinkler) và `he`:"bc" (báo cháy hệ thường). Thiết bị trên layer `PCCC_SODO*` không vào `dem`/`PCCC_BOC`.
  Review Opus max (`12_KET_QUA/cad_review/review_2026-11-12d.md`) 0 CHẶN; 4 NÊN SỬA đã sửa (commit `24b876f`), `chay_thu.ps1` 70/70, `thu_mcp.ps1` 9/9. 6 GHI CHÚ của review 12/11d chưa sửa.
  Lưu ý agent sửa báo: `bc` tự tăng `h` khi nhỏ mà không báo; `MaSoDo` vẫn nạp block thừa vì `DAY_BC`.
- HỒ SƠ THẬT người dùng gửi 12/11 (PDF 63 trang, có sơ đồ nguyên lý): `12_KET_QUA/cad_mau/drive_goc/cong_trinh.pdf` (không commit). Mục lục tên bản vẽ từng trang: `12_KET_QUA/cad_mau/drive_goc/muc_luc.txt`
  (người dùng dặn: quét tên bản vẽ trước, cần gì thì chỉ đọc đúng trang đó). Đã đọc trang 11 (nguyên lý báo cháy) và 22 (không gian sprinkler), ghi ở `07_CAD/01_TRI_THUC_VE/mau/mau-so-do-that.md`.
- VIỆC KẾ (ngày 13/11), theo thứ tự:
  1. XONG tối 12/11 (19:30): `so_do` `bc` theo trang 11 (bỏ vạch tầng, zone xếp trên tủ, bó dây trái, số dưới ký hiệu, `kv` + `dt` diện tích bảo vệ, zone giám sát van,
     `du_phong`, `lien_dong`); ảnh `12_KET_QUA/cad_mau/cad/so_do/anh/so_do_bc_2.png`, chưa review. CÒN: bảng ký hiệu, bảng tính ắc quy, nguồn/tiếp địa/điện thoại,
     cột còi đèn riêng; mũi tên liên động đang đi xuống (bản gốc đi ngang). Làm tiếp các phần này rồi review Opus max cho G5.
  1b. NGƯỜI DÙNG DẶN 13/11: sơ đồ nguyên lý phải GIỐNG 100% quy cách trang 11 của hồ sơ thật (ký hiệu thật lấy từ nét PDF, bó dây FR, cột còi đèn, liên động ngang,
     nguồn + tiếp địa + điện thoại, bảng ký hiệu, bảng tính ắc quy, ghi chú, tiêu đề); bản đơn giản bị chê "quá đơn điệu". Áp dụng cả khi người dùng có MẶT BẰNG CAD BÁO CHÁY:
     đọc mặt bằng (`dem` theo zone, diện tích vùng) lấy số thiết bị, khu vực, diện tích từng zone rồi sinh sơ đồ. Nhãn cuối zone 3 dòng: Khu vực bảo vệ / Diện tích bảo vệ / Zone.
     KÝ HIỆU thiết bị tuỳ người, tuỳ bản vẽ (dặn 13/11): sơ đồ dùng đúng block của bản vẽ/mặt bằng hoặc thư viện người dùng; "giống 100%" là bố cục, bảng, chữ, dây. Bảng ký hiệu
     trên sơ đồ in lại chính các block đó. Ký hiệu lấy từ nét PDF mẫu chỉ làm bộ mặc định trong `PCCC_Blocks.dwg`.
     DÂY tín hiệu, dây nguồn cũng vậy (dặn 13/11): mỗi loại dây một layer riêng (nét, màu) theo bản vẽ người dùng; sơ đồ vẽ dây đúng layer đó, bảng ký hiệu in mẫu nét theo layer đó.
  2. HỎI NGƯỜI DÙNG: sơ đồ sprinkler vẽ kiểu không gian trục đo như hồ sơ thật (việc lớn) hay giữ nguyên lý phẳng.
  3. Đọc thêm trang 46 (âm thanh), 58 (hút khói), 63 (cấp điện) khi làm các sơ đồ đó; trang 23 (không gian vách tường).
  4. GHI CHÚ còn lại của review 12/11c, 12/11d; `thu_gui.ps1` + thử `cad-ve`/`cad-kiem` khi AutoCAD có giao diện.
- PUSH: các commit từ `f22d98b` trở đi CHƯA lên GitHub (push trong tab Terminal kẹt ở đăng nhập Git Credential Manager). Đầu phiên mai chạy `git push origin main` trong Terminal.
- 18:20 ngày 12/11: CHỐT MỐC Bước 5 phần mã. Review cuối bằng Opus max (`12_KET_QUA/cad_review/review_2026-11-12c.md`): 0 CHẶN, 0 NÊN SỬA, 6 GHI CHÚ;
  `chay_thu.ps1` 58/58, `thu_mcp.ps1` 9/9, `npm test` 57/57. Tầng 1 bản mẫu vẽ lại ở `12_KET_QUA/cad_mau/cad/lan4/`: 64/64 đầu phun, 2 OS&Y DN100, 2 công tắc dòng chảy, trục xả DN50,
  2 van xả khí (lệch mẫu dưới 60 mm); mã mới `SPR_VAN_OSY_DN65`..`DN150`, `SPR_VAN_XK` trong `03_DU_LIEU/vat_tu.json`. Đo token một lần vẽ: 70 nghìn token (chi tiết `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`).
  CÒN của Bước 5 (không phải mã, cần AutoCAD có giao diện): chạy thử `cad-ve` / `cad-kiem` qua MCP; `thu_gui.ps1`. Chưa có mã: van xả trên ống xả, đồng hồ cụm van xả khí; block van chưa vẽ hình thật.
  GHI CHÚ của review 12/11c để lại (sửa nhỏ, gộp vào lượt mã kế): `cot` so điểm nối dung sai 1e-6 nên dùng `saiSo`; thiếu phép kiểm cho `Rai.cs:189` và câu trả lời `Co` của `PCCC_RAI`;
  `cot` nối hình quạt dư ống; `theo_hang` hở góc khoét to hơn (có báo `ho`).
  VIỆC KẾ: theo `KE_HOACH.md` G5 `so_do` (sơ đồ nguyên lý), hoặc lệnh nạp dữ liệu người dùng (mục "NẠP DỮ LIỆU NGƯỜI DÙNG QUA PLUGIN").
- 17:10 ngày 12/11: XONG `PCCC_RAI` gõ tay hỏi thêm `le` + `theo_hang` (phép kiểm phòng 14 × 10 m, S 4, `le` 1,5 ra 4 × 3, bước 3650 × 3500); thử HL1 `s` 3500 ở
  `12_KET_QUA/cad_mau/cad/lan4/`: HL1 10/10, tổng 64/64 như mẫu. `chay_thu.ps1` + `thu_mcp.ps1` TAT CA DAT, bundle build lại.
  VIỆC KẾ: trục xả DN50, van OS&Y, công tắc dòng chảy, van xả khí; đo token một lần vẽ; review cuối mốc Bước 5 bằng `cad-review` Opus max.
- 15:05 ngày 12/11: XONG 2 NÊN SỬA + GHI CHÚ `TU_VUNG.md` của review 12/11b (agent `cad-lap-trinh` Opus medium): `theo_hang` phòng chữ L có `dt` 12 ra 5 đầu; `cot` với `truc` chữ Z ra 6 đoạn 12,77 m.
  `chay_thu.ps1` + `thu_mcp.ps1` TAT CA DAT, bundle build lại. Dừng ở cửa sổ 5 giờ 87 % (người dùng dặn chạy tới 95 % rồi ghi, push; việc kế cần một agent nữa, dễ vượt 95 %).
  VIỆC KẾ: phần còn lại của Bước 5 (mục "Bước 5" dưới): vẽ trục xả DN50, van OS&Y, công tắc dòng chảy, van xả khí; thử HL1 `s` 3500 (tính tay ra 10/10);
  `PCCC_RAI` gõ tay thêm `le`/`theo_hang`; đo token một lần vẽ. Review cuối mốc bằng `cad-review` Opus max.
- 15:00 ngày 12/11: CHỐT MỐC Bước 5 phần a–f (commit `1c20265`). Review lại hẹp bằng Opus max (`12_KET_QUA/cad_review/review_2026-11-12b.md`): 0 CHẶN, 2 NÊN SỬA, 2 GHI CHÚ;
  6 lỗi của review 12/11 chạy lại đúng đầu vào cũ đều đã hết; `chay_thu.ps1` 54/54, `thu_mcp.ps1` 9/9. Dừng ở cửa sổ 5 giờ 82 % (reset 17:30).
  VIỆC KẾ (giao `cad-lap-trinh` Opus, effort medium):
  (1) NÊN SỬA `Rai.cs:191`: `theo_hang` có `dt` thừa đầu ở phòng chữ L vì nMin = ceil(số cột × w / W) (phòng 10 × 6 m khoét WC 3 × 3 m: có `dt` 12 ra 6, không `dt` ra 5; Python: 14,6 % phòng chữ L thừa);
  (2) NÊN SỬA `Rai.cs:525-530`: `cot` với `truc` bậc chữ Z gộp các đoạn nối thành một đoạn chéo, một nhánh không nối vào đâu (9,61 m, đúng 12,77 m);
  (3) GHI CHÚ: cập nhật `TU_VUNG.md` cho `theo_hang`. Mỗi lỗi một phép kiểm trong `chay_thu.ps1`. Rồi phần còn lại của Bước 5 (trục xả, van, đo token).
- 14:45 ngày 12/11: agent `cad-lap-trinh` (Opus) SỬA XONG review 12/11 (`12_KET_QUA/cad_review/review_2026-11-12.md`): 1 CHẶN (`pdf` với PDF có mật khẩu, chỉ khoá chống sửa, file hỏng:
  báo lỗi, không gọi `-PDFIMPORT`) + 5 NÊN SỬA (`cot` nối chồng, `xuong_ca`/`cot` đè ống chính khi `truc` có đỉnh thẳng hàng, `theo_hang` theo `s` thừa thiết bị, `theo_hang` theo `buoc` vượt `dt` không báo,
  phép kiểm phá hoà). 5 GHI CHÚ để nguyên. `chay_thu.ps1` 54/54, `thu_mcp.ps1` 9/9, bundle build lại 14:45. CHƯA commit.
  VIỆC KẾ: review lại HẸP bằng `cad-review` (Opus max) chỉ các sửa này (`git diff` của `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`, `Spec.cs`, `04_KIEM_THU/`), rồi chốt mốc Bước 5 (commit); sau đó phần còn lại của Bước 5.
- 14:05 ngày 12/11: agent `cad-lap-trinh` (Opus) XONG Bước 5 mục c, d, e (`tuyen` `cot`; `rai` `le` cùng `s` + `theo_hang`; `rai` theo `tim`). `chay_thu.ps1` 47/47, `thu_mcp.ps1` 9/9, bundle build lại 13:55.
  Vẽ lại tầng 1 ở `12_KET_QUA/cad_mau/cad/lan3/`: 63/64 đầu phun (HL1 9/10, HL2 6/6), lệch vị trí trung bình 546 → 412 mm; chi tiết `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`. CHƯA commit.
  VIỆC KẾ: review cả hai lượt (a, b, f + CHẶN/NÊN SỬA, rồi c, d, e) bằng `cad-review` (Opus max), rồi phần còn lại của Bước 5 (đo token, trục xả, van).
- 13:50 ngày 12/11: agent `cad-lap-trinh` (Opus) XONG lượt sửa lỗi: CHẶN + 12 NÊN SỬA của `12_KET_QUA/cad_review/review_2026-11-11.md`, Bước 5 mục a, b, f, các GHI CHÚ loại tài liệu cũ
  (chi tiết + GHI CHÚ còn để nguyên ở `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`). `chay_thu.ps1` 42/42, `thu_mcp.ps1` 9/9, bundle build lại 13:44. CHƯA commit (phiên điều phối commit).
  Chạy lại `t1_spr.json` trên bản chép nền `12_KET_QUA/cad_mau/cad/lan2/t1_spr.dwg`: ống góp P01 hết hở (ảnh `lan2/anh/t1_spr_2.png`), 62 đầu phun, ống như cũ.
  VIỆC KẾ: review mốc này (`cad-review`, Opus max) rồi Bước 5 mục c, d, e.
- 07:35 ngày 12/11: cửa sổ 02:30 đã dùng hết 100 % lúc khoảng 02:50 (phiên chính ngữ cảnh 600 nghìn token + review Fable max), review bị ngắt giữa chừng, CHƯA có báo cáo.
  07:30 hạn mức reset, đã gọi agent review làm tiếp và bảo nó ghi báo cáo ngay (`12_KET_QUA/cad_review/review_2026-11-11.md`). Fable tuần đã 66 % (reset 05:00 ngày 14/11):
  mỗi lượt gọi "nguội" của phiên chính 11/11 tốn khoảng 35 % cửa sổ 5 giờ và 10 % Fable tuần. VIỆC SỬA MÃ (review + mục a–f của Bước 5) NÊN LÀM Ở PHIÊN MỚI, giao Opus theo `cad-lap-trinh.md`.
- 02:35 ngày 12/11: lần chạy hẹn giờ bắt đầu, phiên chính chỉ điều phối. Đang chạy song song 2 subagent, cả hai KHÔNG sửa mã:
  (1) review Fable effort max cho mã tối 11/11 (`git diff 24109da..HEAD -- cad`), báo cáo ở `12_KET_QUA/cad_review/review_2026-11-11.md`;
  (2) Opus effort high làm Bước 5: XONG 02:47 (62 đầu phun, mẫu 64; xem mục "Bước 5"), kết quả ở `12_KET_QUA/cad_mau/cad/skills/` (`t1_vung.json`, `t1_spr.json`, `t1_spr.md`).
  Việc sau đó (chờ review xong mới làm, vì mỗi lúc chỉ một agent sửa mã): giao Opus (theo `cad-lap-trinh.md`) sửa các phát hiện CHẶN / NÊN SỬA của review cùng các mục a–f của Bước 5, rồi `07_CAD\build.bat`,
  chạy lại `t1_spr.json` để thấy ống góp P01 hết hở. Phiên chết giữa chừng thì xem `12_KET_QUA/cad_review/` để biết review tới đâu.
- 22:05: XONG Bước 1b (`cad_anh`), 1c (`rai` + `dt`, `tuyen` `tia`, `PCCC_TUYEN`), 2 (PDF → CAD), 3 (bảng block `PCCC_BLOCK`, `PCCC_THEMBLOCK`) và 4 (agent). VIỆC KẾ: Bước 5.
- ĐÃ THỬ TRÊN AUTOCAD CÓ GIAO DIỆN bằng `07_CAD\04_KIEM_THU\thu_gui.ps1` (script tự mở AutoCAD thật rồi tự tắt, 7/7 đạt): NETLOAD, cầu nối + máy chủ MCP thật (`cad_tt`, `cad_chay`, `cad_anh`),
  `pdf`, `rai`, `tuyen`, `anh` (`-PLOT` trong AutoCAD thật), bảng `PCCC_BLOCK` hiện 31 dòng + 2 nút. Máy người dùng `SECURELOAD` = 0, nạp plugin bằng NETLOAD tay (bundle không nằm trong ApplicationPlugins).
- XONG Bước 3: `15_THU_VIEN_BLOCK/cad/Block.cs` (lệnh `PCCC_THEMBLOCK`, ảnh xem trước 64 px tự vẽ vào `Contents\anh_block`) + `15_THU_VIEN_BLOCK/ui/BangBlock.cs` → `TKPCCC.UI.dll` (lệnh `PCCC_BLOCK`).
  NETLOAD một file `TKPCCC.Cad.dll` là đủ: nó tự nạp `TKPCCC.UI.dll` khi chạy trong `acad.exe`. `chay_thu.ps1` 33/33, `thu_mcp.ps1` 9/9.
- XONG Bước 4 (22:15): 4 agent trong `07_CAD/.claude/agents/` (`cad-thiet-ke`, `cad-ve`, `cad-kiem`, `cad-lap-trinh`), bảng việc ở `07_CAD/CLAUDE.md`. CHƯA chạy thử agent nào trên việc thật;
  chưa kiểm Claude Code có nạp agent của thư mục con khi mở ở gốc repo không (README cũ ghi chỉ nạp khi mở tại `07_CAD/`).
- Hạn mức: người dùng tự reset khoảng 21:40 (mọi cửa sổ về 0 %) và bảo làm tiếp. 22:20 chốt ở mốc Bước 4: cửa sổ 5 giờ 72 % (reset 02:30 ngày 2026-11-12), tuần Fable 20 %, không đủ chỗ cho Bước 5.
  Đã hẹn `CronCreate` một lần lúc 02:33 ngày 2026-11-12 trong phiên đang mở để tự làm Bước 5 (đóng ứng dụng thì mất hẹn: phiên mới đọc file này rồi làm).
  Phiên 11/11 đã dài 520 nghìn token ngữ cảnh nên mỗi lượt gọi tốn khoảng 1,2 % cửa sổ 5 giờ; phiên mới rẻ hơn nhiều lần.
  22:35 làm thêm bước con 1 của Bước 5 rồi dừng hẳn ở khoảng 85 % cửa sổ 5 giờ.
- MODEL (người dùng chốt khoảng 23:00 ngày 11/11, thay các lời dặn trước trong ngày): viết code bằng Opus (agent `cad-lap-trinh`; effort Claude chọn: high cho thuật toán và thao tác mới,
  medium cho sửa nhỏ); review và kiểm tra bằng Opus effort max (`cad-review`, một lần cuối mỗi mốc; người dùng dặn 2026-11-12 bỏ Fable, thay lời dặn 11/11); chạy dự án thật thì chia agent theo bảng ở `07_CAD/CLAUDE.md`.
  Phiên chính chỉ điều phối. Mã viết tối 11/11 (commit `24109da`..HEAD, do Fable viết) CHƯA qua review: là việc đầu tiên của lần chạy 02:33.
- Người dùng dặn 22:45 cho lần chạy 02:33 ngày 12/11: chạy HẾT usage 5 giờ của cửa sổ đó (không dừng ở 90 %), xong tự ghi file này + `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md` và commit, KHÔNG push.
  Vì chạy tới hết hạn mức: ghi tiến độ + commit sau MỖI bước con.
- PUSH: các commit từ `f3d354f` (Bước 1b, 19:30 ngày 11/11) trở đi CHƯA lên GitHub. Người dùng dặn 22:45: Claude không push nữa, sáng 12/11 họ tự chạy `git push origin main`.
  (Lệnh push thử lúc 19:30 kẹt ở Git Credential Manager; máy không có `gh`.)
- XONG Bước 2: thao tác spec `pdf` (`Spec.cs`, hàm `NhapPdf`, lệnh `-PDFIMPORT`) + `07_CAD/.claude/skills/tkpccc-ve-cad/scripts/pdf_ti_le.py` (tính `tl` từ chuỗi kích thước).
  `chay_thu.ps1` 29/29 (PDF thử 1:200: `tl` 200,0, trục 1–7 đo lại 41000,0), `thu_mcp.ps1` 9/9. PDF mẫu thật `12_KET_QUA/cad_mau/test_HA2.pdf` trang 3: `tl` 285,0, nhập 39 056 đối tượng trong 8 giây,
  trục 1–7 lệch −0,09 % (đạt ± 1 %). Tỉ lệ 4 trang: 260,3 / 285,2 / 285,0 / 249,6.
- XONG Bước 1c: `rai` nhận `dt` (m² tối đa một thiết bị) và trả `m2`; `tuyen` kiểu `tia`; lệnh `PCCC_TUYEN` (chọn đầu phun, chọn ống chính, bấm vị trí ống góp); `PCCC_RAI` hỏi thêm diện tích bảo vệ.
  `chay_thu.ps1` 27/27, `thu_mcp.ps1` 9/9, bundle build lại 20:05. CHƯA thử trên AutoCAD có giao diện: `PCCC_TUYEN` (chọn bằng chuột, bấm điểm) và dấu nhắc mới của `PCCC_RAI`.
- XONG Bước 1b: thao tác spec `anh` (`06_VE_TU_DONG_AI/cad/Spec.cs`, hàm `InAnh`) + công cụ MCP `cad_anh` (`06_VE_TU_DONG_AI/mcp/Mcp.cs`). In Model ra PNG bằng `-PLOT` qua `Editor.Command`,
  chạy SAU khi commit gói nên vẽ + chụp trong một lần gọi được. `chay_thu.ps1` 24/24, `thu_mcp.ps1` 9/9; bundle đã build lại 19:45 (tắt mở AutoCAD và Claude Code để nạp).
  Trên AutoCAD có giao diện: đạt (PNG 800 và 640 px có nét).
- XONG: MCP CAD (G0–G2), `07_CAD/` thành dự án con, thử thật với AutoCAD đang mở (`luoi_truc`, `dat`, `ong`, `chu`, `dem`, `doc` đều đúng).
  Lưu ý khi vẽ thật: `cad_chay` vẽ vào bản vẽ đang hiện (đổi tab giữa chừng là vẽ sang bản khác); `doc` `vung` chỉ đọc layer `PCCC_VUNG`; `hop` chỉ lấy đối tượng nằm trọn trong hộp.
- XONG Bước 1 (G3): thao tác `rai`, `tuyen` (3 kiểu `noi_tiep`, `xuong_ca`, `nhanh`), lệnh `PCCC_RAI`. Mã ở `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`, ví dụ `01_TRI_THUC_VE/vi_du/rai.json`,
  từ vựng trong `01_TRI_THUC_VE/TU_VUNG.md`. `chay_thu.ps1` 21/21, `thu_mcp.ps1` 7/7. CHƯA thử trên AutoCAD có giao diện: nhánh bấm điểm trong phòng của `PCCC_RAI`
  (`Editor.TraceBoundary`) chỉ chạy được ở đó; DLL trong bundle chưa build lại (chạy `07_CAD\build.bat`, tắt mở AutoCAD).
- Thư mục `07_CAD/layer/` để chứa chuẩn layer; người dùng sẽ nạp qua lệnh plugin (mục "NẠP DỮ LIỆU NGƯỜI DÙNG QUA PLUGIN").
- **ĐANG LÀM (người dùng giao 2026-11-11, giai đoạn dựng khung làm bằng Fable): vẽ được bản vẽ PCCC như bản mẫu.** Việc kế: Bước 5 dưới đây.
- Chỉ MỘT phiên được sửa mã trong `07_CAD/` tại một thời điểm (14:29 ngày 2026-11-11 hai phiên ghi đè nhau).
- Hẹn giờ: người dùng bảo "xoá hết mọi hẹn giờ, tự động chạy lại tại phiên này" (2026-11-11 15:20), scheduled task `tkpccc-cad-lam-tiep` đã xoá.
  Claude hiểu là: hẹn làm tiếp bằng `CronCreate` một lần ngay trong phiên đang làm, không tạo scheduled task mở phiên mới (chưa hỏi lại người dùng có áp dụng cho mọi lần không).
- Push: shell của Claude không lấy được đăng nhập Git thì chạy `git push origin main` trong tab Terminal của người dùng.

## VIỆC LÀM TIẾP, THEO THỨ TỰ (tự làm, không cần hỏi người dùng)
Mỗi bước xong: `07_CAD\04_KIEM_THU\chay_thu.ps1` + `07_CAD\04_KIEM_THU\thu_mcp.ps1` ra `TAT CA DAT`, ghi file này + `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`, commit, push. Kiểm `get_usage` giữa các bước.

### Bước 1b. XONG 2026-11-11 (khoá `ban_ve` 15:20, `cad_anh` 19:45; chi tiết ở `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`)
Skill `tkpccc-ve-cad` đã nhắc ghi `ban_ve` khi vẽ nhiều lượt và cách thêm `anh` vào cuối gói.

### Bước 1c. XONG 2026-11-11 20:00 (sửa theo trả lời của người dùng 11/11; chi tiết ở `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`)
Quy trình vùng (vẽ polyline `PCCC_VUNG` trước, người dùng kiểm, rồi `rai` theo `l`) đã ghi vào skill `tkpccc-ve-cad`; luật chia zone, đi dây, bước rải ở `02_LUAT_VE/LUAT.md` (BC-04, BC-05, SP-02).
Còn lại của các ý này: agent `cad-thiet-ke` (Bước 4) và `so_do` hệ địa chỉ (G5) dùng các luật đó. `01_TRI_THUC_VE/` gốc chưa có bản nguyên văn bảng khoảng cách đầu phun của TCVN 7336.

### Bước 2. PDF → CAD (G4). XONG 2026-11-11 21:50 (chi tiết ở `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`; cách dùng ở skill `tkpccc-ve-cad`, mục "Nền kiến trúc từ PDF")
Còn lại của G4:
- Chữ font VNI trong PDF nhập vào bị sai dấu (vd "TAÛI TROÏNG"): chưa chuyển mã. `06_THAM_DINH_PDF/pccc_checker/pdf/` có sẵn `vni_to_unicode`, `is_vni_font` để tham khảo khi làm.
- Nền nhập vào giữ màu của PDF; bản mẫu muốn nền kiến trúc xám nhạt, nét mảnh: làm cùng lúc có file chuẩn layer.
- Nhận phòng tự động chưa có: AI xem ảnh (`anh`) rồi đưa hộp từng phòng lên `PCCC_VUNG`, hoặc người dùng bấm phòng bằng `PCCC_RAI`.
- Tờ PDF chỉ có ảnh quét thì `pdf` báo lỗi: khi gặp mới làm đường `PDFATTACH` (gắn làm nền, không thành nét).

### Bước 3. Bảng block trong AutoCAD. XONG 2026-11-11 22:05 (chi tiết ở `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`)
Người dùng cần tự xem và báo lại (máy không kiểm được):
- Hình thức bảng `PCCC_BLOCK`: cỡ cột, ảnh 40 px, chữ; bấm đúp một dòng có ra `PCCC_DAT <mã>` và con trỏ về vùng vẽ không; nút "Thêm từ bản vẽ" (gọi `PCCC_THEMBLOCK`, xong thì bảng tự nạp lại).
- `PCCC_THEMBLOCK` với block ĐỘNG thật (accoreconsole chỉ thử được block thường): chèn ra bằng `PCCC_DAT`, đổi trạng thái, rồi `PCCC_BOC` có đếm không.
Giới hạn bản này (ghi `shortcut:` trong mã):
- Chỉ thêm mã MỚI. Đổi hình cho mã đã có: sửa trong `PCCC_Blocks.dwg` hoặc `PCCC_GAN`. Block phải vẽ theo mm như thư viện.
- Ảnh xem trước do plugin tự vẽ từ nét (không hatch, không xoay chữ, block động theo trạng thái đang lưu). Ảnh cũ hơn `PCCC_Blocks.dwg` thì `PCCC_LIB`, `PCCC_BLOCK` tự vẽ lại.
- Mã mới ghi vào `vat_tu.json` cạnh DLL và vào `03_DU_LIEU/vat_tu.json` của repo (đường dẫn do `build.bat` để ở `Contents\nguon_vat_tu.txt`); bundle chép đi máy khác không có file đó thì chỉ ghi bản cạnh DLL và báo.

### Bước 4. Agent, model, effort. XONG 2026-11-11 22:15 (file ở `07_CAD/.claude/agents/`, bảng việc ở `07_CAD/CLAUDE.md`)
Còn lại: chạy thử cả chuỗi `cad-thiet-ke` → `cad-ve` → `cad-kiem` trên một tầng của bản mẫu (gộp vào Bước 5), rồi sửa lời giao việc theo chỗ agent làm sai.
Người dùng dặn 2026-11-11: lúc dựng khung và viết thuật toán thì dùng Fable; về sau chỉ dùng Opus trở xuống. Bảng lúc lập kế hoạch:
| Agent | Việc | Quyền | Model, effort |
|---|---|---|---|
| `cad-thiet-ke` | Đọc nền kiến trúc, lấy trị số theo `02_LUAT_VE/LUAT.md`, chia zone, chọn vị trí ống chính, lập spec cho cả tầng | đọc file, ghi spec vào thư mục dự án; không gọi `cad_chay` | opus, high |
| `cad-ve` | Chạy spec đã có qua `cad_chay`, đọc kết quả, sửa lỗi nhỏ của spec | `cad_tt`, `cad_chay`, đọc file | sonnet, low |
| `cad-kiem` | Soát bản vẽ sau khi vẽ: đếm, vùng hở, đối chiếu luật | `cad_chay` chỉ với `doc`, `dem`; đọc file | sonnet, medium |
| `cad-lap-trinh` | Sửa plugin C#, thêm thao tác spec, chạy bộ test | sửa `07_CAD/05_NEN_TANG` … `14_HUB`, `07_CAD/04_KIEM_THU`; Bash | opus, high |
Skill `tkpccc-ve-cad` giữ sonnet/low (vẽ theo spec có sẵn).

### Bước 5. Vẽ lại một tầng của bản mẫu, đo token (XONG phần mã 2026-11-12 18:20, xem TRẠNG THÁI)
- XONG từ các bước trước: dòng README cho `mau-ban-ve-pccc.md`, `02_LUAT_VE/LUAT.md`, ví dụ `rai` + `tuyen` trong skill.
- Vẽ lại tầng 1 sprinkler của bản mẫu (`12_KET_QUA/cad_mau/test_HA2.pdf` trang 3, `tl` 285,0), không cần AutoCAD có giao diện (chạy `PCCC_SPEC` trong accoreconsole như `chay_thu.ps1`):
  1. XONG 22:35: nền đã nhập vào `12_KET_QUA/cad_mau/cad/t1_spr.dwg` (39 056 đối tượng, `tl` 285,0); ảnh mặt bằng 1600 px ở `12_KET_QUA/cad_mau/cad/skills/anh/t1_nen_1.png`
     (vùng [28000, 31000, 72500, 54800], 27,8 mm mỗi px), CHƯA đọc ảnh. Chạy tiếp vào đúng DWG đó bằng
     `07_CAD\.claude\skills\tkpccc-ve-cad\scripts\chay_spec.ps1 -Spec <spec.json> -Dwg 12_KET_QUA\cad_mau\cad\t1_spr.dwg` (nhánh mở DWG có sẵn của script chưa thử).
     Điểm đặt chữ nhãn trục ở `tl` 285,0 (lệch tim trục vài trăm mm): trục 1 → 7 tại x = 29291, 36578, 43781, 50767, 57270, 64208, 70253; A → F tại y = 33429, 38327, 40114, 45530, 47314, 52213.
     Dãy phòng dưới A–B (sâu 4900), hành lang B–C, khối giữa C–D (5400), hành lang D–E, dãy phòng trên E–F (4900).
  2–4. XONG 02:47 ngày 12/11 (subagent Opus effort high theo `cad-thiet-ke.md`: 11,6 phút, 235 nghìn token, chạy accoreconsole 2 lần, không phải chạy lại). 15 vùng trên `PCCC_VUNG`
     (11 phòng P01–P11, 4 hành lang HL1–HL4); tim trục và mép tường lấy từ nét vector của PDF (PyMuPDF + ma trận xoay trang), hộp khớp tường ngay lần đầu.
     Rải `s` 4000, `dt` 12 (hai số ghi trên bảng thông số của tờ mẫu) ra 62 đầu phun, mẫu 64: 11 phòng đủ 4 đầu như mẫu; hành lang thiếu 2 (HL1 9/10, HL2 5/6).
     Ống: DN100 56,91 m, DN80 20,54 m, DN50 130,79 m. Spec `t1_vung.json`, `t1_spr.json`, báo cáo `t1_spr.md`, ảnh `anh/t1_spr_1..5.png`, `anh/t1_vung_1..4.png` trong `12_KET_QUA/cad_mau/cad/skills/` (không commit).
     Phiên chính đã xem ảnh tổng `t1_spr_1.png`: hộp vùng, đầu phun, ống nằm đúng trên nền.
  CHỖ PLUGIN VẼ KHÁC KỸ SƯ (toạ độ và đầu vào cụ thể ở mục 3, 4 của `t1_spr.md`); a–f XONG 12/11 (c, d, e lúc 14:05, kết quả vẽ lại ở `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`):
  a. XONG 12/11 (chạy lại: P01 ống góp x 34894 nối vào DN100). LỖI `tuyen` `xuong_ca`: chân ống góp rơi ra ngoài đoạn ống chính mà `loi` vẫn rỗng (P01: ống góp (31444, 47459)–(31444, 51196), ống chính bắt đầu ở x 32965, hở 1521 mm).
     Sửa: chỉ chọn cột có chân nằm trong đoạn; không cột nào được thì nối thêm dọc ống chính hoặc đưa vào `loi`.
  b. XONG 12/11 (hoà: cột x nhỏ hơn rồi y nhỏ hơn; `qua` nhiều điểm, mỗi điểm cho vùng chứa nó). `xuong_ca` chọn cột khi hoà phụ thuộc chiều vẽ `truc` (trái → phải ra cột trái, ngược lại ra cột phải): cần quy tắc phá hoà cố định, và `qua` theo TỪNG vùng (hiện một `qua` áp cho mọi vùng).
  c. XONG (`tuyen` `cot`). Ống chính chạy sát hoặc qua phòng (P06, hàng đầu phun cách ống chính 330 mm): `xuong_ca` ra một nhánh song song ống chính. Kỹ sư đi mỗi cột một nhánh vuông góc: thêm kiểu `cot`.
  d. XONG (`le` cùng `s`, `theo_hang`). `rai` theo `s` luôn để cách tường nửa bước; kỹ sư dàn bước gần `s`, sát tường hơn, và xếp từng hàng theo bề rộng trống (phòng chữ L có WC). Vì thế theo phương dài lệch 0,2–1,4 m
     (phương ngắn lệch dưới 25 mm). Đề xuất: cho `le` dùng cùng `s`; tuỳ chọn xếp theo từng hàng.
  e. XONG (`rai` `tim`; HL1 còn 9/10 vì mẫu dày hơn `s`). Hành lang: kỹ sư đặt đầu ở các góc giao hành lang, bước 3000–4000 xen nhau; `rai` chia đều nên thiếu 2 đầu. Đề xuất: rải theo đường tim có điểm bắt buộc.
  f. XONG 12/11 (bỏ chữ khi gần đó đã có chữ cùng nội dung, kể cả chữ nền PDF). `nhan` ghi trùng chữ DN50 ở chỗ ống góp gặp nhánh.
  NGƯỜI DÙNG ĐÃ DUYỆT 2026-11-12 (chốt): 15 hộp vùng (`anh/t1_vung_*.png`), nhất là ranh giới tự đặt ở chỗ không có tường (HL1 / HL3 / P06; HL4 phía sảnh thông tầng, x 51056); vị trí ống góp từng phòng.
  Chưa vẽ: trục xả DN50, van OS&Y, công tắc dòng chảy, van xả khí. Chưa thử `cad-ve`, `cad-kiem` (cần AutoCAD mở để gọi MCP).
- Đo số token một lần vẽ (`claude -p --output-format json`), ghi vào `07_CAD/00_QUAN_LY_DU_AN/LICH_SU.md`.
- Sau đó theo `KE_HOACH.md`: G5 `so_do`, G6 chat trong CAD (bảng `PCCC_BLOCK` là tab đầu của G6).

### Bước 6. Việc ưu tiên 2 và 3 từ `01_TRI_THUC_VE/mau/tham-khao-mcp-hub.md` (chi tiết từng việc ở file đó)
- Ưu tiên 2: bảng layer `03_DU_LIEU_VE/ky_hieu/layer.json` cho `DamBaoLayer` (màu, kiểu đường, độ dày; dây báo cháy ra nét đứt);
  thao tác `dan` (mũi tên + chữ); thao tác `in_pdf`, `luu` (chung đường `-PLOT` với `cad_anh`).
- Ưu tiên 3, sau Bước 2–4: `doc` thêm `gi`:"block"; `cung`, `hatch` khi vẽ lại nền cần tới; `TKPCCC.Mcp.exe` tự `NETLOAD` qua COM + thời gian chờ bằng biến môi trường;
  bộ ký hiệu van của bản mẫu khi làm `so_do`; đoạn cấu hình mẫu cho AI khác và 4–5 câu lệnh mẫu PCCC trong `07_CAD/README.md`.
- Đưa vào skill `tkpccc-ve-cad`: vẽ theo giai đoạn (nền + trục → rải → tuyến → ghi chú), hết mỗi giai đoạn gọi `cad_anh` và báo số đếm; chỉ dừng chờ duyệt khi người dùng yêu cầu.

## NẠP DỮ LIỆU NGƯỜI DÙNG QUA PLUGIN (người dùng dặn 2026-11-12, thay mục "nhắc đầu phiên" của 11/11)
Chuẩn layer, block động thiết bị, catalog ống + phụ kiện, catalog bơm: người dùng KHÔNG gửi file cho Claude; sau này plugin có chức năng để họ tự thêm vào trong CAD.
Không cần nhắc đầu phiên nữa. Việc của Claude: làm các lệnh nạp đó (block đã có `PCCC_THEMBLOCK`, cần kiểm với block động thật; còn thiếu lệnh nạp chuẩn layer, catalog ống + phụ kiện, catalog bơm),
xếp sau Bước 5 hoặc gộp vào G6 (bảng trong CAD). Trong lúc chưa có, plugin vẫn dùng layer và block mặc định.

## NGƯỜI DÙNG ĐÃ TRẢ LỜI 2026-11-11 (đầy đủ: `07_CAD/01_TRI_THUC_VE/ve/tu-duy-di-day-di-ong.md`)
1. Dây báo cháy hệ thường: nét thẳng, rắn bò, phòng nối tiếp phòng trong cùng zone, không rẽ chữ T, cuối zone có điện trở cuối dây. Có đèn báo phòng thì mỗi đầu báo trong phòng một nét kéo ra đèn.
2. Chia zone: theo giới hạn m² của TCVN VÀ không quá 25 đầu báo một zone (hệ thường), chạm giới hạn nào trước thì dừng. Zone là khu vực: không lấn sang khu vực khác, không để một khu vực thành hai zone lẻ tẻ. Hệ địa chỉ: ZM, CM, RM và mạch vòng, xem knowledge.
3. Ống góp sprinkler: người dùng tự bấm chọn vị trí trong CAD (lệnh của plugin).
4. Bước rải: theo quy chuẩn, tính từ diện tích bảo vệ một đầu phun (TCVN 7336: 12 m² hoặc 9 m²). Trước khi rải phải vẽ polyline phân khu vực theo tường, dầm sàn, vì kèo.
5. Nhận phòng: AI đưa hộp từng phòng, người dùng kiểm lại rồi bấm vào phòng.
6. Chuẩn layer, block động, catalog: để sau, làm sườn trước, phải nhắc (mục trên).

## CHƯA KIỂM
- Skill trong `07_CAD/.claude/skills/` có hiện khi mở Claude Code ở gốc repo không (Claude Code nạp skill của thư mục con khi làm việc với file trong thư mục đó). Không hiện thì vẫn vẽ được nhờ hướng dẫn máy chủ MCP gửi lúc kết nối; cần thì đặt bản trỏ ở `.claude/skills/` gốc.
- `07_CAD/.mcp.json` (mở Claude Code ngay tại `07_CAD/`) chưa thử.
- `07_CAD/02_LUAT_VE/LUAT.md` lập theo tên file, chưa mở từng file căn cứ để đối chiếu phạm vi.

## VIỆC ĐỂ LẠI (thứ tự theo `KE_HOACH.md`)
- (G3, G4 đang làm, xem trên) · G5 `so_do` · G6 bảng trong CAD + chat + `cad_anh` · G7 Hub · G8 YouTube · G9 bản quyền (trước đó chuyển repo sang riêng tư).
- Dữ liệu chờ người dùng cấp (xem `07_CAD/03_DU_LIEU_VE/README.md`): block động co/tê, catalog ống + phụ kiện, catalog bơm, bản vẽ mẫu + khung tên.

## GHI NHỚ KỸ THUẬT
- `rai`: trường `goc` là góc xoay LƯỚI (phòng nghiêng), không phải góc xoay block; `kt` chỉ vẽ khi `goc` = 0. `le` mặc định bước / 4 (với `buoc`); với `s` thì `le` là cách tường tối thiểu, bước dàn tới `s`. Trần 5000 thiết bị một vùng.
- `theo_hang` (12/11): mỗi hàng chia như lưới chung (nMin = số cột lưới × bề rộng hàng / bề rộng vùng, cùng ba lần thử bỏ `chan`, bỏ `le`, thêm thiết bị khi ô hàng vượt `dt`): hàng rộng bằng vùng ra đúng lưới chung.
  `m2` = ô lớn nhất của các hàng; với `buoc` ô đó vượt `dt` thì báo lỗi như lưới chung. `nx`, `bx`, `tuong` vẫn là của lưới chung (GHI CHÚ review 12/11 chưa sửa).
- `tuyen` `xuong_ca`/`cot`: chân ống góp/nhánh "ngoài" khi cách CẢ polyline `truc` (hàm `ChanTruc`), đoạn nối vẽ tới điểm gần nhất của polyline; `cot` gom các chân cùng điểm nối cùng phía, chỉ vẽ đoạn nối từ chân xa nhất.
- `pdf`: `SoTrangPdf` = 0 (bộ đọc underlay không mở được: PDF có mật khẩu kể cả chỉ khoá sửa, file hỏng) thì báo lỗi, không gọi `-PDFIMPORT` (lệnh sẽ hỏi lại tên file mãi). `tao_pdf_mau.py <thư mục>` tạo 3 file thử.
- `theo_hang` làm cột các hàng lệch nhau: `xuong_ca` vẫn một ống góp nhưng nhánh hàng dài hơn (tầng 1: DN50 +15 m). `tim` không dùng đa giác vùng: `qua` của `tuyen` sau nhận mọi điểm.
- Xuất toạ độ block để so với mẫu: accoreconsole `/i <bản chép dwg> /s` một dòng LISP `ssget "X"` `((0 . "INSERT") (2 . "SPR_DAU_DOWN"))` ghi ra file; đầu phun mẫu = vòng tròn đường kính 160–200 mm trong PDF (PyMuPDF `get_drawings`).
- `rai` + `dt`: lấy số cột × số hàng ÍT thiết bị nhất mà ô lưới không vượt `dt`, hoà thì lấy ô vuông hơn (16 × 16 m, `s` 4 m, `dt` 12 ra 4 × 6 = 24 đầu, không phải 5 × 5).
  `m2` = Sx × Sy, mỗi phương S = số lớn hơn giữa bước và 2 lần cách tường; làm tròn bước theo `chan` mà đẩy `m2` vượt `dt` thì bỏ làm tròn.
- Kịch bản accoreconsole: `GetSelection` có `SingleOnly` kết thúc ngay sau `L` (không thêm dòng trống); chọn bằng `W x1,y1 x2,y2` được sau khi `_.ZOOM _E`; `GetEntity` thì không trả lời được.
- `tuyen` `noi_tiep` nối MỌI vùng của `rai` trước đó thành một đường; muốn mỗi phòng một đường thì gọi `rai` + `tuyen` từng phòng.
- Thêm thao tác spec: hàm `Op...` trong `06_VE_TU_DONG_AI/cad/Spec.cs` + 1 dòng `MotOp` + 1 dòng `01_TRI_THUC_VE/TU_VUNG.md` + 1 phép kiểm trong `04_KIEM_THU/chay_thu.ps1`.
- Thao tác phải chạy LỆNH AutoCAD (`anh` dùng `-PLOT`, `pdf` dùng `-PDFIMPORT`): không đặt trong `MotOp`. `ThucHienSpec` gom chúng rồi gọi `Editor.Command` ngoài transaction
  (`anh` sau commit). `Editor.Command` chạy được trong accoreconsole. Toạ độ gõ cho lệnh thêm dấu `*` đằng trước để tính theo WCS.
- Giao diện: chỉ `module/ui/` được tham chiếu `acmgd.dll` (+ `AdWindows`, `PresentationCore`, `WindowsBase`, `System.Xaml` vì `PaletteSet` kéo theo WPF). DLL này không xử lý bản vẽ:
  gọi `Lenh.DanhMucBlock` của lõi và gửi lệnh bằng `SendStringToExecute`. Trong AutoCAD, điều khiển WinForms chỉ hiện là "Pane" với UI Automation:
  `thu_gui.ps1` tìm khung theo tên rồi đếm dòng bằng thông điệp `LVM_GETITEMCOUNT`. `thu_gui.ps1` chép DLL ra thư mục tạm rồi mới NETLOAD để không đụng thư viện block thật.
- Thứ tự dấu nhắc `-PDFIMPORT` (AutoCAD 2021): F, tên file, số trang, điểm chèn, tỉ lệ, góc xoay. Ở tỉ lệ 1 thì 1 đơn vị bản vẽ = 1 inch giấy, KHÔNG theo `INSUNITS`
  (plugin nhân 25,4 × `tl`). Trang có `/Rotate` vào đúng chiều đang hiển thị. Layer mặc định `PDF_Geometry`, `PDF_Text`, `PDF_Solid Fills`. Lệnh không trả danh sách đối tượng:
  đếm đối tượng mới theo handle ≥ `Handseed` trước lệnh.
- Kịch bản accoreconsole: điểm GÕ cho `GetPoint` vẫn bị OSNAP bắt vào đối tượng gần (bấm 65000,2000 ra x 64200 của đầu phun): đặt `OSMODE` 0 trước lệnh cần điểm chính xác.
- Số trang PDF đọc được bằng `UnderlayHost.PdfHost.GetFile(f, "").Items.Count` (có trong `acdbmgd`, chạy được trong accoreconsole). Lần nhập PDF thứ hai vào layer `PDF2_*`.
- `chay_spec.ps1` làm trên bản chép spec + DWG trong thư mục tạm rồi chép về: kết quả `<spec>.kq.json` và DWG chỉ đổi khi chạy xong.
- `pdf_ti_le.py`: `get_text("words")` của PyMuPDF trả toạ độ trang CHƯA xoay (trang `/Rotate 90` thì chuỗi ngang trên màn hình là chuỗi đứng trong toạ độ này); script xét cả hai phương nên không sao.
  Số kích thước ghi trên bản vẽ có thể lệch nét vẽ (bản mẫu: nhịp ghi 1700, vẽ 1785; tổng ghi 18800 nhưng các nhịp cộng lại 18600): vì vậy lọc hai vòng 1 % rồi 0,5 %.
- Phần đầu `01_TRI_THUC_VE/TU_VUNG.md` đang dài 1893 / 1900 ký tự (12/11): thêm thao tác nữa phải rút gọn các dòng cũ.
- Thứ tự dấu nhắc `-PLOT` ra PNG (AutoCAD 2021): Y, Model, `PublishToWeb PNG.pc3`, khổ giấy, L, N, W + 2 góc (hoặc E), F, C, Y, `.`, Y, Enter, tên file, N, Y.
  File đã có thì lệnh hỏi ghi đè (lệch dấu nhắc): luôn đặt tên mới. Thiết bị này chỉ có khổ định sẵn (640–1600 px), không nhận cỡ tuỳ ý.
- Phần đầu `01_TRI_THUC_VE/TU_VUNG.md` (trước dòng `---`) gửi cho AI lúc kết nối: giữ dưới 1900 ký tự (`thu_mcp.ps1` có kiểm).
- Lệnh Bash của Claude làm mất một dấu gạch chéo ngược khi viết hai dấu liền nhau trong heredoc: script Python có đường dẫn Windows thì dùng `chr(92)`, hoặc ghi script ra file rồi chạy.
- `build.bat` đổi tên DLL/exe đang bị khoá thành `*.cu*` rồi build bản mới. Build hỏng giữa chừng thì bundle tạm không có DLL: sửa lỗi rồi chạy lại `build.bat`.
- PDF người dùng gửi là dữ liệu chưa tin: script đọc PDF chạy bằng `python -I`, script đặt ở thư mục khác với PDF.
- Lệnh Bash dài quá khoảng 8000 ký tự bị cắt (báo thiếu dấu nháy): nội dung dài thì ghi ra file bằng công cụ Write rồi mới chạy lệnh ngắn.
- Region AutoCAD: giao hai đa giác TRÙNG MÉP khít (dời tầng đúng tới mm) hay ra rỗng (`MatRegion` không khép vòng); phép trừ vẫn đúng. Diện tích phần chung
  tính bằng phòng trừ phần còn lại (`ChieuThongTang`). Hộp lệch mặt tường 0,1 mm: phép trừ ra GAI mỏng dọc cạnh (2A/P tụt, `PhongThat` bỏ cả phòng): `BoGai`.
- PowerShell 5.1: hàm trả MỘT PSCustomObject thì `.Count` là `$null` (không phải 1): bọc `@(...)` mọi lời gọi trả danh sách (chay_thu `VungTai`).
- Regex trong `"$(...)"` của PowerShell không viết được `[^(]`: dùng `[^\x28]`.
- Gỡ lỗi dựng vùng không sửa mã repo: file `Dbg.cs` (partial class Lenh, lệnh TKDBG gọi `MatChon` rồi ghi OX / TT / CUA / THANG / mặt ra file) build
  chung nguồn vào DLL tạm ở scratchpad; dump nét bản vẽ bằng LISP `ssget` + `entget` (accoreconsole không có `vla-*`), nổ block bằng `_.EXPLODE` từng cái.
