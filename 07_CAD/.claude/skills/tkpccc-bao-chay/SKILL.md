---
name: tkpccc-bao-chay
description: Báo cháy trên CAD của TKPCCC, một chỗ duy nhất — AI dùng plugin nhận vùng gian phòng, soát vùng, rải đầu báo khói / nhiệt theo TCVN 7568-14, kiểm khoảng cách, đặt chuông, nút ấn, đèn, đi dây zone, sơ đồ nguyên lý; và cách sửa mã nhận vùng (KhoiCung.cs, NhanVung.cs, Rai.cs). Dùng khi người dùng nói "vẽ báo cháy", "rải đầu báo", "rải khói / nhiệt", "bố trí báo cháy", "rải theo tiêu chuẩn", "chia vùng", "chọn vùng gian phòng", "nhận diện gian phòng", "vùng này sai / thiếu / lòi", "hành lang bị tách", "hộp kỹ thuật", "hộp PCCC", "đi dây báo cháy", "chia zone", "chuông nút đèn", "sơ đồ nguyên lý báo cháy", "chạy tiếp báo cháy", "tiếp tục báo cháy", "tiếp tục sửa vùng", "train vùng", "PCCC_RAI", "BOUNDARY", "treo máy khi rải".
---

# Báo cháy trên CAD: nhận vùng, rải, đi dây, sơ đồ

Đường dẫn tính từ `07_CAD/`. File này chỉ giữ QUY TRÌNH. Luật nhận vùng: `01_TRI_THUC_VE/nhan_dang/luat_hien_hanh.md` (mỗi luật một dòng, đọc trước khi soát vùng).
Việc đang dở, số đo mới nhất: `00_QUAN_LY_DU_AN/TIEN_DO.md`, dòng "BÁO CHÁY" ở đầu tệp trỏ tới mục đang hiệu lực. Người dùng gõ "chạy tiếp báo cháy" ⇒ mở mục "CHẠY TIẾP" của tệp đó, làm ngay VIỆC KẾ ghi ở đầu mục, không hỏi lại.

## (a) Rải báo cháy cho một tầng bằng plugin

Mỗi bước là MỘT lần gọi `cad_chay` (công cụ MCP `cad`). Toạ độ là toạ độ thật của bản vẽ, mm. `hop` = [x trái, y dưới, x phải, y trên] ôm sát MỘT mặt bằng tầng, cả trục ngoài cùng, không lấy mặt bằng bên cạnh.
Trong các mẫu dưới, thay `[0,0,30000,15000]` và mọi toạ độ. Từ lượt hai thêm `"ban_ve":"<tên>"` lấy ở kết quả lượt một, để không vẽ nhầm sang bản khác.
AutoCAD không mở: chạy cùng gói đó bằng `.claude/skills/tkpccc-ve-cad/scripts/chay_spec.ps1 -Spec <file.json> -Dwg <bản chép.dwg>`; luôn làm trên bản chép, script lưu đè DWG.

**Bước 0. Tìm khung tầng.** Đọc tên mặt bằng, suy ra `hop` của tầng (chưa thấy đủ thì xem ảnh; vẫn không chắc thì nhờ người dùng quét khung).
Đơn vị bản vẽ phải là mm (`INSUNITS` 4). Bản vẽ ghi inch mà thực vẽ mm thì m² sai 645 lần: báo người dùng, sửa trên bản chép.
```json
{"ops":[{"op":"doc","gi":"chu"},{"op":"anh","rong":1600}]}
```
`doc` trả tối đa 40 dòng, phần dư ở `con`: thêm `hop` hoặc `l` (tên layer chữ) để thu hẹp.

**Bước 1. Vẽ vùng, chưa rải.** KHÔNG ghi `cach`: plugin tự dựng cả hai cách nhận vùng (khối cứng, cách cũ) rồi giữ cách hợp bản vẽ. `ma` bắt buộc cả ở bước này.
```json
{"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop":[0,0,30000,15000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[0,0,30000,15000],"du_dinh":true},{"op":"anh","hop":[0,0,30000,15000],"rong":1600}]}
```
Đọc kết quả: `buoc` phải là 1; `vung` = số vùng; `dong` = lý do từng phòng bị bỏ; `cach` + `cach_vi` = cách đã giữ và vì sao; `doc` cho `h` (handle), `m2`, đỉnh từng vùng.
`ghep_cum` (có thì mới in): các phòng plugin đã tự lấy theo cách kia vì chữ `S = … m²` hoặc tên phòng khớp hơn (`m² trước => m² sau@x,y vì …`; "vì thiếu … m² cùng phòng" = lối vào, ngách của chính phòng đó); chỉ cần liếc lại, không phải lỗi.
`cach_tang` (có thì mới in): quét nhiều tầng một lượt mà tầng này hợp cách này, tầng kia hợp cách kia; mỗi tầng ra y như quét riêng. Nhiều tầng thì ghi mỗi mặt bằng một khung `"hop":[[..],[..]]`; MỘT khung lớn trùm hai mặt bằng còn sai (24/12: tầng 1 Hoàng Anh 2 thiếu khoảng 99 m² hành lang và sảnh, không in `cach_tang`).
Hai danh sách phải soát TRƯỚC: `ten_khong_vung` (`chữ@x,y`: tên phòng chưa nằm trong vùng nào) và `can_soat` (`m²@x,y lý do`: "chữ S = …" = m² vùng lệch chữ `S` ghi trên bản vẽ, xem trước tiên; chỗ hai cách khác nhau; "bỏ trống một phần" = phòng chỉ có vùng ở một phần, thiếu đúng mảng m² đó; "hành lang có khu thang" = hành lang nhỏ có thang hở mà máy giữ lại, là buồng thang có cửa thì xoá vùng; "sảnh thang máy tính vào hành lang" = máy đã nhập sảnh vào vùng hành lang, giữa hai bên có cửa thì cắt ra; "sảnh thang máy mở ra hành lang: chưa có vùng" và "ô cạnh thang máy mở ra hành lang" = đúng là sảnh thì bấm vùng; "khu thang bỏ vì cạnh hành lang" = đúng là hành lang thì bấm vùng; "gian phụ hẹp cạnh hành lang" = gian rác, kho nhỏ máy cho vùng riêng, là ban công thì xoá vùng; "gian nhỏ sau gian phụ chưa có vùng" = cần rải thì bấm vùng; "chiếu nghỉ sát vế thang, không vùng" = là phòng thì bấm vùng; "vế thang rộng, không vùng" = máy đã nhận cụm thang có vế rộng 2,5–4 m và trừ khỏi vùng, là phòng thì bấm vùng; "dãy nét như vế thang rộng, còn vùng" = máy giữ vùng vì không thấy mũi tên hay nét cắt, là thang thì sửa ranh; "chưa đổi, phần thêm là thang, WC hoặc ban công": đứng sau "vì S=…" thì nhãn m² tính cả khu không vùng, thường để vậy, đứng sau "vì tên …" thì phòng mang tên đó CHƯA có vùng, bấm vùng; "phần thêm chỉ vào được qua cửa" = xem phòng sau cửa có vùng chưa; "đã gộp theo số m² ghi ở tên phòng" = trong vùng có ô vách và cửa riêng thì tách). Mỗi chỗ có một vòng tròn đánh số kèm lý do trên bản vẽ (layer `PCCC_SOAT`, không in, `dau_soat` = số dấu): chụp ảnh gửi người dùng thì giữ nguyên các dấu này, lượt chạy sau tự xoá. Chữ `S` có khi tính cả WC, quầy, bề dày tường nên lệch chưa chắc là sai. Dòng đầu `can_soat` ghi "chưa so được hai cách, quét từng tầng" (vòng tròn ở góc trên trái mặt bằng, m² là tổng các vùng) là một cách chạy quá giờ (khối cứng quá 30 giây, hoặc cách cũ hết giờ gói) nên máy CHƯA so: các dòng còn lại chỉ là chữ S, hatch, mái che, không có nghĩa là hết chỗ phải soát. Quét lại mỗi tầng một khung; vẫn quá giờ thì soi cả tầng theo bảng (b).
Sai nhiều phòng cùng lúc: xoá các vùng vừa vẽ, chạy lại bước 1 với cách kia (`"cach":"khoi"` hoặc `"cach":"cu"`), giữ bản đúng hơn rồi mới sửa từng phòng. `vung` = 0 mà `doc` vẫn ra vùng: trong `hop` đã có `PCCC_VUNG` từ trước nên máy không nhận lại; hỏi người dùng giữ hay xoá vùng cũ.
Luôn giữ `"chi_vung":true` ở bước này: bỏ nó mà trong `hop` đã có vùng thì máy rải luôn.

**Bước 2. Soát vùng.** Xem ảnh, đi hết bảng (b). Phòng thiếu hoặc sai thì dựng lại riêng phòng đó: `p` là một điểm trong phòng, xa tường và chữ. Vùng sai xoá theo `h` trước, cùng gói.
```json
{"ops":[{"op":"xoa","h":["1A2B"]},{"op":"vung_tu_dong","p":[[4200,3100]],"hop":[0,0,30000,15000]},{"op":"anh","hop":[0,0,30000,15000],"rong":1600}]}
```
Máy vẫn sai: đọc mặt tường quanh phòng (`{"op":"doc","gi":"dt","hop":[...],"cat":true}`) rồi vẽ tay `{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[x,y],...]}` theo đúng mặt tường. Chỉ làm cho vài phòng khó, không vẽ tay cả tầng.

**DỪNG. Gửi ảnh vùng, bảng vùng (tên phòng, m²), phòng bị bỏ kèm lý do, chỗ nghi. Chờ người dùng duyệt hoặc sửa tay trong CAD.** Không rải trong cùng lượt trả lời, dù vùng trông đúng.

**Bước 3. Rải.** Đọc lại vùng (người dùng có thể đã sửa), chọn loại đầu báo từng phòng theo `02_LUAT_VE/LUAT.md` BC-01, hỏi chiều cao trần `h` (m) nếu bản vẽ không ghi. KHÔNG truyền `s`: bỏ `s` thì plugin lấy trị số TCVN.
Cả tầng một loại đầu báo: `{"op":"rai_phong","ma":"BC_KHOI","hop":[0,0,30000,15000],"h":3.3}`. Tầng có hai loại: mỗi phòng một `rai`, `hop` lấy từ kết quả `doc` vùng, nới 10 mm mỗi phía (vùng phải nằm TRỌN trong `hop`; vùng khác nằm lọt trong hộp đó cũng bị rải, gặp thì thay `hop` + `l` bằng `vung` = các đỉnh):
```json
{"ops":[{"op":"doc","gi":"vung","hop":[0,0,30000,15000],"du_dinh":true},{"op":"rai","ma":"BC_KHOI","l":"PCCC_VUNG","hop":[-10,-10,6010,4510],"h":3.3,"kt":true},{"op":"rai","ma":"BC_NHIET","l":"PCCC_VUNG","hop":[6190,-10,12010,4510],"h":3.3,"kt":true},{"op":"dem"},{"op":"anh","hop":[0,0,30000,15000],"rong":1600}]}
```
Mã hay dùng: khói `BC_KHOI` (dưới trần), `BC_KHOI_TRAN` (trong khoang trần), nhiệt `BC_NHIET`; hệ địa chỉ `BC_KHOI_DC`, `BC_NHIET_DC`, `BC_HON_HOP_DC`, `BC_LUA_DC`, `BC_BEAM_DC`, nút `BC_NUTAN_DC` (trần hở, khoang trần chưa có mã địa chỉ riêng); nút `BC_NUTAN`, chuông `BC_CHUONG`, còi đèn kết hợp `BC_COI_DEN`, đèn báo phòng `BC_CHI_THI`, chỉ thị ngoài nhà chữ FIRE `BC_CHI_THI_NGOAI`, tủ `BC_TT`, điện trở cuối `BC_DTCD`. Mã khác tra `../03_DU_LIEU/vat_tu.json`.
Chạy lại thì đầu báo cũ KHÔNG tự mất: xoá đầu cũ theo handle trước (bước 4 đọc được handle).
Trần hở có dầm, mái kèo: đọc `01_TRI_THUC_VE/nhan_dang/dam_khoang.md` trước, dùng `rai_phong` với `loai_tran`.

**Bước 4. Kiểm tiêu chuẩn.** Trị số nằm ở `../03_DU_LIEU/khoang_cach_rai.json` (chép TCVN 7568-14:2025), không viết theo trí nhớ. Mỗi dòng kết quả `rai` phải đạt cả bốn:
`ho` = 0 (% diện tích hở) · `bx`, `by` ≤ bước tối đa · `tuong` nằm giữa mức tối thiểu và tối đa · `cheo` ≤ bán kính.
`m2` trong kết quả `rai` là diện tích một đầu báo phải gánh, KHÔNG phải diện tích phòng (diện tích phòng lấy ở `doc` vùng).
`rai_phong` chỉ trả `ho` = SỐ vùng hở, không có bảng từng vùng: muốn số từng phòng thì dùng `rai`. Vùng nào cũng phải có ít nhất một đầu; đầu nằm trong hộp kỹ thuật, trên đèn hoặc miệng gió thì nêu ra.
Đọc vị trí, handle đầu báo (để làm bước 5, 6; tầng quá 40 đầu thì đọc từng `hop` nhỏ):
```json
{"ops":[{"op":"doc","gi":"dt","l":"PCCC_BC","hop":[0,0,30000,15000]},{"op":"dem"}]}
```
Kiểm tay trong AutoCAD: người dùng gõ `PCCC_KT` (vùng mù, % mù từng phòng).

**Bước 5. Chuông, nút ấn, đèn, EXIT.** `chuong_nut_den` và `den_exit`, mỗi cái gọi HAI bước, cần `PCCC_VUNG` có sẵn. Luật: `01_TRI_THUC_VE/ve/bao_chay/chuong_nut_den.md`, `01_TRI_THUC_VE/ve/den-exit-su-co.md`; thói quen chưa được người dùng chốt ở `01_TRI_THUC_VE/mau/hoc-5-loai-cong-trinh.md` mục 4, khi báo người dùng ghi rõ "đề xuất".
Lần 1 không có `loi_ra`: máy chỉ trả các lối ra nó thấy. Mục nào `chac` false thì nhìn ảnh, nhận ra đâu là cửa thang, cửa ra ngoài nhà. Lần 2 kèm `loi_ra` đúng thì máy đặt. Xem ảnh, `sua` cái nào đè chữ hay đè đồ đạc.
```json
{"ops":[{"op":"chuong_nut_den","hop":[0,0,30000,15000]},{"op":"anh","hop":[0,0,30000,15000],"rong":1600}]}
```
```json
{"ops":[{"op":"chuong_nut_den","hop":[0,0,30000,15000],"loi_ra":[[14900,7600],[300,7600]]},{"op":"den_exit","hop":[0,0,30000,15000],"loi_ra":[[14900,7600],[300,7600]]},{"op":"anh","hop":[0,0,30000,15000],"rong":1600}]}
```

**Bước 6. Dây.** Chia zone trước (LUAT BC-04; người dùng: không quá 25 đầu báo một zone, zone theo khu vực, không lấn sang khu khác). Luật dây: `01_TRI_THUC_VE/ve/bao_chay/day_zone.md`.
Mỗi zone MỘT `day_bc`: `hop` (hoặc `h`) chọn đúng thiết bị của zone đó, `tu` = tủ hoặc điểm dây đi về, `he` "thuong" | "dia_chi", `ten`. Plugin tự đi vuông góc qua mọi thiết bị, né chỗ ngoài `PCCC_VUNG` (nên chạy trước bước 8; tường giữa hai phòng kề nhau vẫn đi xuyên), tự đặt `BC_DTCD` ở thiết bị xa tủ nhất, chuông một đường riêng.
Hệ địa chỉ: mạch vòng tủ → thiết bị, module → tủ. Đầu báo, nút thường cần `BC_ZM`; chuông, còi đèn thường cần `BC_CM`; chuông địa chỉ cần `BC_R2ML`: `dat` module trước, thiếu thì báo lỗi và không vẽ.
Đọc kết quả: `khong_noi` phải rỗng (trừ `BC_HOP_MODULE`: hộp không đấu dây), `canh_bao` thì nêu cho người dùng. Gọi lại thì dây cũ của chính nó được thay; gặp dây vẽ tay thì báo lỗi kèm handle để `xoa`. ZM không có thiết bị, hay quá `toi_da_zm` đầu báo (`03_DU_LIEU/so_do_dia_chi.json`) thì có `canh_bao`.
Nét đầu báo sang đèn báo phòng do `chuong_nut_den` vẽ sẵn; đặt đèn tay thì nối bằng `tuyen` `tia`, được đi xiên.
```json
{"ops":[{"op":"day_bc","hop":[0,0,15000,15000],"tu":[17000,7300],"he":"thuong","ten":"ZONE 1"},{"op":"chu","l":"PCCC_NHAN","p":[17100,7300],"t":"VỀ ZONE 1 TỦ TTBC","cao":250},{"op":"dem"},{"op":"anh","hop":[0,0,30000,15000],"rong":1600}]}
```
Người dùng gõ tay: lệnh `PCCC_DAYBC`, cùng lõi.

**Bước 7. Sơ đồ nguyên lý.** Hệ thường `he:"bc"`: `dem` của từng zone lấy từ mặt bằng, `toi_da` = số đầu báo tối đa một zone. Mẫu đủ trường: `01_TRI_THUC_VE/vi_du/so_do_bc.json`; cách vẽ: `01_TRI_THUC_VE/ve/so-do-nguyen-ly.md`. `p` đặt chỗ trống ngoài mặt bằng.
```json
{"ops":[{"op":"so_do","he":"bc","p":[60000,0],"tu":"BC_TT","toi_da":25,"zone":[{"ten":"ZONE 1","kv":"TẦNG 1","dt":120,"dem":{"BC_KHOI":8,"BC_NHIET":2,"BC_NUTAN":1,"BC_CHUONG":1}}]}]}
```
Hệ địa chỉ `he:"bc_dc"`: `tang` khai từ dưới lên, mỗi tầng `loop`, `dem` {mã: số} chép từ kết quả `dem` của tầng; đầu báo, nút thường (cả `BC_KHOI_TRAN`) khai ở `zm`; thiết bị ngoài và bộ có rơ le (`BC_CAP_NHIET`, `BC_KHI_GAS`, `BC_HUT`) khai ở `gs` (module giám sát), thiết bị cần điều khiển khai ở `dk` (dây chống cháy `CAP_DK_FR`). `cot` là số mm. Trả `so_loop`, `dia_chi` từng loop; `bo_qua`, `nhac` khác rỗng thì nêu cho người dùng. Chữ tắt thiết bị ngoài, số đầu tối đa một ZM: `../03_DU_LIEU/so_do_dia_chi.json`.
```json
{"ops":[{"op":"so_do","he":"bc_dc","p":[60000,0],"tang":[{"ten":"TẦNG 1","loop":1,"iso":1,"dem":{"BC_KHOI_DC":24,"BC_NUTAN_DC":2,"BC_COI_DEN":2},"gs":{"Van giám sát":2},"dk":{"Quạt hút khói":1}},{"ten":"TẦNG 2","loop":1,"dem":{"BC_NUTAN_DC":2},"zm":[{"BC_KHOI":20}]}]}]}
```

**Bước 8. Dọn.** Người dùng chốt vị trí đầu báo thì xoá vùng, chỉ trong tầng đó: `{"ops":[{"op":"xoa","l":"PCCC_VUNG","hop":[0,0,30000,15000]}]}`.

Lưu ý khi chạy: một tầng một gói. Hết giờ hoặc báo "đang chạy gói trước" thì CHỜ rồi đọc lại bản vẽ, KHÔNG gửi lại (gói cũ vẫn có thể đang chạy, gửi lại là chồng việc). `loi` khác rỗng: sửa đúng thao tác thứ `i`, gửi riêng nó.
Rải theo ý khác TCVN, thiếu chiều cao trần, chọn khói hay nhiệt khi công năng không rõ: hỏi, không tự đặt.

## (b) Bảng soát vùng

**Sảnh thông tầng, khu vực thông tầng: nhìn TRẦN** (người dùng 24/12). Đầu báo gắn trên trần, nên ở từng tầng chỉ hỏi một câu: ngay phía trên chỗ này có trần hay sàn không? Có thì có vùng, không thì thôi.
Khoang = ô dấu X + các vế thang chạy sát mép ô + chiếu nghỉ, chỉ ngăn bằng lan can, không có tường.
- Trên khoang là trần, mái (tầng cao nhất của khoang): MỘT vùng trọn khoang, ôm cả thang, không khoét. Ví dụ tầng 2 Hoàng Anh 2: 6,3 x 11,7 m = 73,71 m².
- Tầng dưới khoang (trên là lỗ): khoang không vùng, hành lang bên cạnh vẫn là vùng riêng.
- Phía trên còn một tầng có miếng sàn mà thang đi tiếp lên: tầng dưới = khoang trừ phần thang, tầng có miếng sàn thì đủ, không khoét.
- Không biết phía trên có gì (ô X không có thang, bản vẽ không có mặt bằng tầng trên): không vùng.
- Giữa ô dấu X và thang có vách hoặc cửa: đó là buồng thang riêng, không nối vào khoang. Lối đi sau thang vẫn là vùng.
Máy làm đúng vậy từ 24/12, in `khoang_thong_tang=` ("trừ thang" = tầng trên vẽ thang ở đúng chỗ đó; dải hẹp dưới 1 m cạnh khoang không thành vùng, ranh ở layer `PCCC_VUNG_BO`). Chi tiết: `01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md` mục "SẢNH THÔNG TẦNG CÓ THANG".

| Dấu hiệu | Thường do | Làm gì |
|---|---|---|
| Phòng có tên mà không có vùng | bị bộ lọc bỏ: đọc `dong` (`bo_khu_khong_bao`, `bo_phong_giat`, `bo_ban_cong`, `bo_wc_hinh`, `bo_mat_con_wc`, `bo_cum`, `bo_hanh_lang_ben`, `bo_ngoai_nha`, `bo_mat_hep`) | đối chiếu luật; bỏ sai thì `vung_tu_dong` bấm điểm trong phòng |
| m² lệch nhãn S= trên bản vẽ quá 1 m² | cầu khép sai chỗ, thiếu tường, nuốt WC | chồng ảnh, tìm cạnh không nằm trên mặt tường, dựng lại phòng đó |
| Hành lang bị chẻ, không có cửa ở chỗ chẻ | máy lấy khối cứng thì tự hợp (`dong`: `gop_hanh_lang=`); còn chẻ khi máy lấy cách cũ, bấm điểm từng phòng, nhánh dưới ba cửa không có chữ HÀNH LANG, có nét vẽ ngang miệng, hai nhánh khép vòng quanh một cột, hoặc bản vẽ còn vùng của lượt quét cũ (xoá vùng hành lang cũ rồi quét lại) | gộp: xoá các mảnh, vẽ một `net` `PCCC_VUNG` theo mặt tường. Hành lang nối nhau là MỘT vùng kể cả L, T, Z |
| Hộp kỹ thuật, hộp gen, hộp PCCC nằm trong vùng ("lòi") | máy lấy cách cũ (`cach`:"cu", cách này không biết hộp); hộp to hơn 0,65 × 0,87 m; hộp đứng rời giữa phòng | thử `vung_tu_dong` `"cach":"khoi"` cho riêng phòng đó; vẫn lòi thì vẽ lại, khoét theo mặt ngoài hộp |
| Cạnh vùng xiên hoặc cắt chéo góc phòng | hatch nổ thành nét, hoặc `doc` cắt còn 12 đỉnh | gọi lại `doc` có `"du_dinh":true` trước, rồi mới kết luận |
| Một vùng ôm hai phòng có cửa giữa | cửa không nhận ra, tường vẽ một nét | tách bằng hai `net`; người dùng có thể dùng `PCCC_TACHVUNG` |
| Hành lang, sảnh thiếu một khúc hoặc bị cắt chéo dọc một dải răng cưa | mây khoanh sửa đổi. Máy tự bỏ mây REVCLOUD (`dong`: `net_hinh … may=N`); mây vẽ tay hoặc nằm trong block co giãn lệch thì chưa nhận | xoá mây trên bản chép rồi chạy lại bước 1, hoặc vẽ tay khúc thiếu |
| Hai vùng trong một phòng trống | cầu giả từ góc chữ L | "không có gì" ở giữa thì là một vùng |
| Sảnh và hành lang thành hai vùng ở chỗ thang (`dong` có `khoet_thang=`) | thang chắn hết bề ngang: máy coi hai đầu là hai chỗ riêng (27/12) | đúng với bản vẽ thì để vậy; lối đi cạnh thang rộng thật mà bản vẽ vẽ lệch: gộp bằng một `net` |
| Dấu "dãy nét như vế thang rộng, còn vùng" | vế rộng 2,5–4 m không có mũi tên hay nét cắt: ghế băng, kệ, gạch lát cũng có dáng đó nên máy giữ vùng | là thang: sửa tay ranh vùng, trừ phần bậc và chiếu nghỉ; là đồ vật, gạch: bỏ qua |
| Vùng ở WC, buồng thang, giếng thang, ô X, tam cấp, ram dốc | thiết bị WC vẽ nét rời, chữ lệch, thang không nhận ra | xoá theo handle |
| Vùng phủ lên bậc thang trong phòng, có dấu "vùng phủ bậc thang" | vách lửng cạnh thang kéo tới tường sau, thang giữa phòng, vế hai của thang chữ L: máy chưa tách được | xoá vùng, vẽ lại một `net` `PCCC_VUNG` trừ phần bậc |
| Vùng có dấu "không tên, không cửa", "không tên, không cửa, không ô mở" | khoảng lõm ngoài nhà giữa hai phòng, ô sân: khối cứng thấy bốn mặt tường, cách cũ không có vùng; hoặc mảng kín ngoài nhà mà cả hai cách đều nhận (mái đón, bồn cây sát tường) | ngoài nhà thì xoá, trong nhà thì giữ |
| Dấu "đã bỏ vì chữ ban công, lô gia (hoặc phòng giặt) mà rộng như phòng" (trên bản vẽ: "đã bỏ theo chữ trong ô") | lô gia nông, vách ngăn chỉ có cửa đi và cửa sổ nên máy gộp với phòng ngủ thành một ô, rồi bỏ cả ô theo chữ; phòng trọ chỉ ghi số, góc phơi ghi GIẶT PHƠI cũng vậy | có phòng trong đó: `vung_tu_dong` bấm điểm trong phòng, chưa được thì vẽ tay phần phòng; cả ô là ban công: bỏ qua |
| Vùng ở sân thượng, sân, lô gia, ban công | máy chạy từng tầng, không thấy dấu X tầng trên; ô ban công không ghi chữ (có chữ BAN CÔNG, LÔ GIA thì máy tự bỏ, in `bo_ban_cong=`) | xem mặt bằng TẦNG TRÊN hoặc mái: có dấu X ở đó là hở trời, xoá |
| Dấu "hành lang nhỏ", "khúc hẹp nhiều cửa", "khúc hành lang đã nối lại" | khúc 2–8 m² trước thang có cửa từ hai phòng; ban công chung, lối bên hông cũng có dáng đó | trong nhà: giữ, hoặc bấm vùng nếu chưa có; ngoài trời: xoá; đã nối lại: xem ranh có đè lên hộp kỹ thuật không |
| Dấu "phòng hở, không khép được" | chữ tên phòng nằm chỗ tường vẽ thiếu một đoạn | vẽ tay một `net` `PCCC_VUNG` theo mặt tường |
| Dấu "phòng cạnh WC" | phòng không tên có WC riêng, khu rửa tay, sân sau, lô gia cạnh WC đều có dáng này | phòng ngủ, phòng khách sạn: giữ; còn lại: xoá |
| Dấu "bỏ vì cạnh WC", "bỏ vì chữ WC", "bỏ vì hình giống thiết bị WC" | ô không tên cạnh WC bị coi là khu rửa tay; phòng có chữ WC mà vách WC vẽ hở; ghế, đồ vật có hình giống bồn cầu | là phòng thì `vung_tu_dong` bấm điểm trong phòng; khu rửa tay, WC: bỏ qua |
| Dấu "bỏ như sảnh thang máy" | phòng tới 30 m², tối đa hai cửa, sát một ô dấu X cỡ giếng thang, không có chữ THANG | là phòng (cạnh hộp gen): `vung_tu_dong` bấm điểm trong phòng; là sảnh thang máy: bỏ qua |
| Dấu "bỏ vì chữ sân" | phòng trước, hành lang mở suốt ra sân là một mặt với sân | phần trong nhà: vẽ tay một `net` `PCCC_VUNG`; cả ô là sân: bỏ qua |
| Dấu "có hai nét chéo, đã bỏ" (trên bản vẽ: "ô dấu X: đã bỏ vùng"), "tầng trên có hai nét chéo" | máy ĐÃ bỏ vùng vì dấu X | đối chiếu mặt bằng tầng trên: là lỗ thông tầng thì bỏ qua, là phòng thì `vung_tu_dong` bấm điểm |
| Dấu "có hai nét chéo và cửa", "ô dấu X: chưa trừ khỏi vùng", "gồm ô X và thang", "có chữ bể, hố ga", "sân, sân thượng", "có chữ WC và số phòng" | máy GIỮ vùng nhưng nghi chỗ không đặt đầu báo | đúng là lỗ thông tầng, ngăn bể, sân hở trời, WC công cộng thì xoá vùng |
| Dấu "phòng thông với sân" | phòng có tên mở suốt ra sân, một mặt với sân | tách phần sân (`PCCC_TACHVUNG`) rồi chỉ xoá phần sân, giữ phòng |
| Dấu "coi là ram dốc" | hatch hai hướng như chữ V | sàn lát gạch xương cá: bấm vùng; ram dốc: bỏ qua |
| Sân thượng, sân trong, sảnh dưới lỗ thông tầng vẫn có vùng khi quét riêng một tầng | máy tự tìm mặt bằng tầng ngay trên (24/12), nhưng `dong` có `tang_tren=khong dung …`, hoặc không có dòng `tang_tren=` nào (máy không đọc được tên tầng của khung đang quét, hay bản vẽ không có tầng đó) | xoá vùng, chạy lại bước 1 với `"hop_tren":[x1,y1,x2,y2]` = khung mặt bằng tầng ngay trên (chỉ đọc dấu X, không vẽ gì ở đó); nhiều tầng một lượt: `"hop":[[..],[..]]`, mỗi khung có tên mặt bằng ghi số tầng |
| Vùng sảnh thông tầng khấc theo mép thang, bị khoét thang, hoặc chỉ phủ một phần khoang | `dong` không có `khoang_thong_tang=`: máy không nối được thang với ô dấu X (vế cách mép ô quá 80 mm, dưới 4 bậc, có nét tường hoặc cửa ở giữa, chữ THANG BỘ nằm trong ô); có chữ "trừ thang" thì xem mặt bằng tầng trên có vẽ thang ở đó thật không | trên khoang là trần: xoá vùng đó, vẽ một `net` `PCCC_VUNG` theo mặt tường và lan can quanh cả khoang |
| Ô dấu X lớn CÓ vùng (`dong` có `o_x_co_mai=`, dấu "ô dấu X coi là có mái") | ô từ 60 m², tường kín, có tường ngoài nhà, phòng quanh không lấy sáng từ ô: máy coi là gian cao dưới mái (người dùng 27/12 "Có rải") | hở trời, hoặc tầng trên còn dấu X: xoá vùng theo `h`. Là mái: giữ, đầu báo lắp dưới mái |
| Dấu "có nét giống cabin thang máy" | phòng nhỏ không tên có hai vòng lồng nhau, máy chưa chắc là giếng thang | là giếng: xoá vùng; là phòng (giường, bệ máy, trần giật cấp): bỏ qua |
| Ô dấu X lớn không có vùng (`dong` có `bo_o_x_lon=`, từ 60 m² có dấu "ô dấu X lớn không vùng") | không đủ dấu hiệu là có mái (lý do ở `can_soat`): trên là mái thì bấm vùng; sảnh nhìn xuống qua lan can, xưởng vách tôn mỏng máy chưa nhận | xem tầng trên, mặt cắt. Trên là MÁI hoặc trần (gian xưởng, sảnh cao): người dùng 27/12 "Có rải" ⇒ `vung_tu_dong` `p` giữa ô, đầu báo lắp dưới mái. Sân, giếng trời, hở trời: người dùng 23/12 "Không rải" ⇒ để vậy |
| `khep_dai` > 0 | cầu dài hơn 6 m | soi từng cầu, nêu cho người dùng |
| Vùng tràn ra ngoài nhà ở mặt kính | kính vẽ một nét, tường cong có ô cửa | vẽ tay theo mặt trong kính |
| Vùng rất lớn hoặc hai vùng chồng nhau | tường hở, `hop` ôm cả mặt bằng bên | xoá vùng vừa vẽ, thu `hop`, chạy lại bước 1 |

Không chắc một phòng: khoanh trên ảnh rồi hỏi MỘT câu ngắn, có hình; đừng tả bằng lời. Có luật ở `luat_hien_hanh.md` thì không hỏi lại điều người dùng đã trả lời.

## (c) Khi phải SỬA mã nhận diện

1. Đọc `luat_hien_hanh.md`, rồi `01_TRI_THUC_VE/nhan_dang/train_vung_khoi_cung.md` (các bẫy đã gặp), rồi VIỆC KẾ trong `TIEN_DO.md`. Lời người dùng mới: ghi nguyên văn kèm ngày vào file tri thức TRƯỚC khi viết mã.
2. Hai lõi, plugin tự chọn theo từng bản vẽ (`RaiTuChon`, `ChonKhoi` trong `Rai.cs`): KHỐI CỨNG (`KhoiCung.cs`, `HopDac.cs`) là chỗ sửa luật; CÁCH CŨ (dò nét, `NhanVung.cs`, `MiengPhong.cs`) giữ nguyên, vì nhiều bản vẽ đã duyệt đang đúng nhờ nó. Không thay lõi, không đưa `TraceBoundary` / `-BOUNDARY` vào lõi (một điểm có lần chạy 25,9 phút, không huỷ được). Không viết luật theo riêng một bản vẽ.
3. Đo trước và sau, cùng máy, cùng dữ liệu:
   - `node 07_CAD\04_KIEM_THU\cong_vung.cjs` từ gốc repo (≈ 90 giây; chấm theo cách máy tự chọn, đúng cái người dùng nhận; `--cach khoi` để ép khối cứng): nhóm `duyet` không được LỖI. `--dll <file>` để chấm bản build thử; `--ghi_chup` chỉ khi người dùng đã xem ảnh và chấp nhận. Không chỉnh ngưỡng hay đáp án cho khớp máy.
   - `04_KIEM_THU\chay_thu.ps1`: không thêm lỗi so với số mới nhất trong `TIEN_DO.md`; `04_KIEM_THU\thu_mcp.ps1`: `TAT CA DAT`; `thu_gui.ps1` chỉ khi sửa giao diện và không có AutoCAD đang mở.
   - Đầu báo kỹ sư đã đặt phải rơi vào đúng một vùng: `../12_KET_QUA/KHOI_CUNG_12_12/moc_T3/do_tang.py` (chỉ có trên máy này, không commit).
   - Sửa phần góc chữ L: bấm hai điểm hành lang trường học [230000,107000] và [240000,107000], phải không ra vùng.
4. Ca thử mới phải ĐỎ khi bỏ đúng điểm vừa sửa. Thử thêm hình xoay, lật, đổi thứ tự vẽ: đã có lỗi chỉ lộ khi đổi hướng. Cả bộ `chay_thu.ps1` đặt `TKPCCC_RAI_MOT_BUOC=1` (vẽ vùng xong rải luôn nên không còn dấu soát): ca kiểm layer `PCCC_SOAT` phải tạm bỏ biến này như ca No 37, chạy riêng không lộ.
5. Bẫy công cụ: trước khi chạy accoreconsole bằng tay phải bật nền `04_KIEM_THU/canh_may.ps1` (23/12 máy màn hình xanh vì accoreconsole kẹt ở chỗ hỏi điểm, bíp tới hết RAM); mỗi lúc MỘT accoreconsole trên cả máy; build, NETLOAD chỉ trong `C:\TKPCCC_THU` (thư mục tin cậy, Claude không tự đổi thiết lập này); gọi accoreconsole bằng PowerShell, không bằng Git Bash; log ghi bằng `*>` là UTF-16 nên `grep` không đọc được; chỉ in số đếm và dòng lệch.
6. Nhiều phiên dùng chung cây: agent viết mã NGOÀI cây, nộp bản vá; không stash, không reset, không commit file của phiên khác. Viết mã: agent `cad-lap-trinh`; cuối mốc: `cad-review` bằng agent mới. Quá hai vòng sửa vẫn còn lỗi chặn thì dừng, hỏi người dùng.
7. Đổi hành vi thao tác spec thì sửa `01_TRI_THUC_VE/TU_VUNG.md`, dòng tương ứng ở `luat_hien_hanh.md` và skill này trong cùng commit.

## (d) Cần gì đọc tệp nào

| Cần | Đọc |
|---|---|
| Cú pháp thao tác | `01_TRI_THUC_VE/TU_VUNG.md`, đúng dòng `rai_phong`, `rai`, `vung_tu_dong`, `tuyen`, `so_do` |
| Luật vùng, luật nào đã bỏ | `01_TRI_THUC_VE/nhan_dang/luat_hien_hanh.md`; nguyên văn ở `phong_vung.md` mục "GIAN PHÒNG = KHỐI CỨNG", `cua_thang_khu.md` mục "Thang, giếng, lỗ thông tầng" (cùng thư mục) |
| Cách rải trong vùng, dim | `01_TRI_THUC_VE/ve/bao_chay/rai_dau_bao.md` |
| Cách kỹ sư thật rải từng loại phòng | `01_TRI_THUC_VE/mau/hoc-cach-rai-khach-san.md` |
| Trị số, căn cứ | `02_LUAT_VE/LUAT.md` dòng BC-01 đến BC-05 (trỏ tới `../01_TRI_THUC/07_BAO_CHAY/`) |
| Vẽ nền, trục, tường, sprinkler, việc CAD chung | skill `tkpccc-ve-cad` |
| Build, thêm thao tác, bộ thử | skill `tkpccc-cad-console` |
| Mã | nhận vùng `07_KIEN_TRUC/cad/KhoiCung.cs`, `HopDac.cs`, `NhanVung.cs`, `CumThang.cs`, `ThietBiWc.cs`, `MiengPhong.cs`, `SanTamCap.cs`; rải `09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`; dây `09_PCCC/02_BAO_CHAY/cad/DayBc.cs`; sơ đồ `09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs` |
