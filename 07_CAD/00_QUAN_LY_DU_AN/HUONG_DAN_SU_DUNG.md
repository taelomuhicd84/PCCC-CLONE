# HƯỚNG DẪN SỬ DỤNG PLUGIN TKPCCC CHO AUTOCAD

Plugin thiết kế PCCC cho AutoCAD 2021 trở lên: rải đầu báo cháy, đầu phun sprinkler theo tiêu chuẩn, đi dây, đi ống, dim, kiểm tra vùng mù, bóc khối lượng, chèn bảng ký hiệu và bảng thống kê. Mọi lệnh bắt đầu bằng `PCCC_`. Bảng lệnh đầy đủ nằm trong mảng `DS_LENH` (`07_CAD/05_NEN_TANG/cad/Lenh.cs`); gõ `PCCC_HELP` trong AutoCAD để xem bản mới nhất.

## 1. Cài đặt

1. Yêu cầu: AutoCAD 2021 (2021–2024 đều được), Windows.
2. Build plugin một lần: chạy `07_CAD\build.bat`. Kết quả: `07_CAD\TKPCCC.bundle\Contents\TKPCCC.Cad.dll` và `TKPCCC.UI.dll`.
3. Cài bằng Hub (khuyên dùng): mở `07_CAD\16_HUB_CAI_DAT\TKPCCC.Hub.exe`. Bảng liệt kê mọi thứ cần cài, chia theo tính năng:
   - Nền tảng (bắt buộc): AutoCAD 2021–2024, .NET Framework 4.8, Plugin tự nạp.
   - MCP cad (AI ngoài CAD vẽ vào bản vẽ): máy chủ MCP + ghi cấu hình cho Claude Code, Claude Desktop, Gemini CLI, Antigravity.
   - Plugin Bot chat (cài riêng, lệnh `TKBOTCHAT`): lệnh `claude` (Claude Code CLI), lệnh `agy` (Antigravity, Gemini).
   - Plugin YouTube (cài riêng, lệnh `TKYOUTUBE`): Microsoft Edge WebView2 Runtime, 3 DLL WebView2 cạnh plugin; Brave (tuỳ chọn, chỉ khi muốn xem YouTube bằng Brave).
   Bấm "Chọn mục còn thiếu" rồi "Cài mục đã chọn". Phần mềm của hãng khác: Hub chỉ mở trang tải chính thức, anh tự cài rồi bấm "Quét lại máy". Mỗi lần cài đều hỏi lại; file cấu hình được sao lưu trước khi sửa; nhật ký ở `%APPDATA%\TKPCCC\hub.log`.
   Hoặc cách cũ: chạy `07_CAD\cai_dat.bat`. File này đưa plugin vào `%APPDATA%\Autodesk\ApplicationPlugins` (tạo liên kết; dự án nằm trên Google Drive thì chép sang), các lần build sau tự cập nhật. Gỡ: `07_CAD\cai_dat.bat /go`.
4. Tắt hẳn AutoCAD rồi mở lại. Dòng lệnh báo `[TKPCCC] Đã nạp plugin PCCC`. Không tự nạp thì gõ `NETLOAD` và chọn `TKPCCC.Cad.dll`.
5. Bản quyền: gõ `PCCC_BANQUYEN`, nhập email, bấm Đăng ký (hoặc dán key) rồi Kích hoạt.
6. Sau mỗi lần build lại: tắt hẳn AutoCAD rồi mở lại để nạp bản mới. AutoCAD hiện hộp "Security - Unsigned Executable File" cho từng DLL mới thì bấm Always Load.

## 2. Bắt đầu

- `PCCC`: mở palette chính. Thanh dọc trái chọn phân hệ: Quy trình vẽ, Tiện ích, Báo cháy, Chữa cháy, Thống kê, Tính PCCC, Thư viện, Lệnh, Cài đặt. Nút ☰ góc phải đầu palette: menu chuyển phân hệ và "Thu gọn thanh dọc" / "Hiện thanh dọc" (nhớ cho lần sau).
- **3 plugin riêng** (17/11): PCCC (palette `PCCC`), YouTube (`TKYOUTUBE`), Bot chat (`TKBOTCHAT`). Cài / gỡ từng cái ở Hub (`07_CAD\16_HUB_CAI_DAT\TKPCCC.Hub.exe`); thiếu plugin nào thì các plugin khác vẫn chạy.
- YouTube (`TKYOUTUBE`): cửa sổ riêng, thu nhỏ (nút _), phóng to, kéo giãn 4 cạnh; AutoCAD nhớ vị trí, kích thước. Xem video bằng Edge WebView2. Dán link hoặc gõ từ khoá rồi Enter; "Mở bằng trình duyệt" mở video đang xem ra ngoài; đóng cửa sổ thì video tự dừng. Lần sau mở lại đúng trang cuối. Nút "Xem bằng Brave": link / từ khoá mở thành tab mới trong cửa sổ Brave riêng của TKPCCC (hồ sơ riêng, có tab + thanh địa chỉ: lướt web, thêm tab như Brave thường; Brave không nhúng được vào cửa sổ). Cửa sổ Brave này thuộc về AutoCAD như hộp thoại của CAD: thao tác trên bản vẽ nó vẫn hiện bên trên, thu nhỏ AutoCAD thì ẩn theo. Lần đầu cửa sổ áp mép phải AutoCAD, chỉnh vị trí / cỡ một lần là Brave nhớ. Nút toàn màn hình của YouTube (và mọi trang) trong cửa sổ đó chỉ phủ khung cửa sổ, Esc hoặc bấm lại để thoát. "Xem trong CAD" để quay lại. Lựa chọn được nhớ.
- Bot chat (`TKBOTCHAT`, palette riêng neo trái / phải): đầu khung chọn máy AI (Claude: đọc + vẽ CAD qua MCP; Gemini: chỉ đọc + trả lời), model và effort (mức suy nghĩ: low → max; Gemini: low / medium / high, Hydrogen có xhigh); "+ Thư mục dự án" gắn thẻ thư mục cho AI đọc hồ sơ (bấm thẻ để bỏ). Như VS Code / Claude Code (18/11): Enter gửi, Shift+Enter xuống dòng; Ctrl+V dán ảnh chụp màn hình (hoặc kéo thả file ảnh, nút "+ Ảnh"), ảnh hiện thành thẻ nhỏ trên ô nhập. Quét chọn đối tượng trên bản vẽ (hoặc nút "⬚ Quét vùng CAD" = lệnh `TKBOTCHON`) thì hiện thẻ "N đối tượng đang chọn": gõ yêu cầu (vd "dời nhóm này sang phải 2 m", "đổi sang layer PCCC_BC", "xoá các đầu báo trùng") là Claude đọc và sửa đúng phần đó (thao tác `sua`, `xoa` theo handle). Ảnh và vùng chọn đi kèm một lời nhắn, gửi xong thì bỏ. Bố cục như khung chat Claude (18/11): thanh đầu có nút dự án ở giữa, ＋ (mới), lịch sử, cài đặt; tin dạng bong bóng; khung soạn có chip (Link, Vùng CAD, thư mục, skill, ảnh), nút + (ảnh, vùng CAD, thư mục gắn kèm, chỗ chứa skill, câu mẫu), nút / (skill), nút model "Opus 5.5 High ▾" (Claude: Opus 5.5 / 5 / 4.8 / 4.7 / 4.6, Sonnet 5.5 / 5 / 4.6; Antigravity: Gemini 4 Hydrogen / Argon / Carbon, Gemini 3.8 Flash, Orchestrator... đọc từ `agy models`; dưới cùng là mức effort), nút gửi tròn (đang chạy thành nút dừng; Enter lúc đang chạy thì lời nhắn xếp hàng, gửi khi xong lượt). Claude ghi / sửa được file trong thư mục dự án và thư mục gắn kèm (không chạy lệnh máy). Đổi thư mục nhanh: copy đường dẫn ở thanh địa chỉ Explorer rồi bấm nút dự án → "Dùng đường dẫn đã copy", hoặc kéo thư mục thả vào nút dự án; hộp chọn thư mục là hộp kiểu Explorer, dán được đường dẫn (Ctrl+L). Nút dự án (18/11): AI làm việc trong thư mục đó (đọc CLAUDE.md, dùng skill trong `.claude\skills`; thư mục cad của TKPCCC vẫn được gắn kèm để vẽ CAD); "Chọn thư mục dự án…" để thêm. Mỗi AutoCAD giữ dự án của mình; không thấy thư mục (rút ổ, mất mạng) thì khung báo và giữ lời nhắn, không chạy ở chỗ khác. "+ Skill": thêm chỗ chứa skill (thư mục skills như `C:\Users\<tên>\.claude\skills`, plugin có thư mục `skills`, hoặc dự án có `.claude\skills`); nút "/ Skill" chèn lệnh skill vào lời nhắn. "Lịch sử / Link": nối tiếp một phiên Claude Code (VS Code, CLI, Claude Desktop, Bot chat) hoặc hội thoại Antigravity: khung hiện vài tin cuối, thẻ "Link · …". Với Claude, lời nhắn kế chạy tiếp ngữ cảnh phiên đó ở nhánh mới (phiên gốc trong VS Code không bị ghi đè); với Antigravity, ghi tiếp vào đúng hội thoại. "＋ Mới" = hội thoại mới. Claude cần `claude` đăng nhập (`claude` rồi `/login`), Gemini cần Antigravity CLI `agy` đã đăng nhập.
- `PCCC_HELP`: bảng mọi lệnh. Gõ chữ vào ô tìm để lọc. Sửa ô Phím tắt rồi Enter là lưu (file `phim_tat.txt`, mỗi dòng `PHIMTAT=LENH`).
- Khi lệnh hỏi mã thiết bị: gõ `?` để mở bảng chọn, hoặc gõ một phần tên hay mã để tìm.
- Đơn vị bản vẽ: plugin đọc `INSUNITS`. Bản vẽ mm (khuyên dùng) thì nhập khoảng cách theo m khi lệnh hỏi m.
- Mọi lệnh có thể dừng bằng Esc; lệnh dài dừng giữa chừng thì bản vẽ không đổi.

## 3. Quy trình thiết kế trên mặt bằng kiến trúc có sẵn

Đây là quy trình đã chạy thật cho tầng 8 văn phòng KOCHAM (16/11/2026).

| Bước | Việc | Lệnh |
|---|---|---|
| 1 | Chép bản làm, không sửa file gốc. Xoá thiết bị PCCC cũ (theo layer hoặc theo block) | lệnh AutoCAD |
| 2 | Phân vùng: để plugin tự dò tường, hoặc vẽ tay polyline kín layer `PCCC_VUNG` cho phòng dò sai | `PCCC_RAI` (tự dò), `PLINE`, `PCCC_TACHVUNG`, `PCCC_KHUVUC` |
| 3 | Rải đầu báo cháy theo TCVN 7568-14:2025 | `PCCC_RAI` mã `BC_KHOI` / `BC_NHIET` |
| 4 | Kiểm vùng mù | `PCCC_KT` |
| 5 | Đặt nút ấn, chuông, tổ hợp, module | `PCCC_DAT` |
| 6 | Đi dây báo cháy (hệ thường hoặc địa chỉ) | `PCCC_DAYBC` (hoặc `PCCC_DAY`) |
| 7 | Rải đầu phun sprinkler (S, m² theo nhóm nguy cơ, TCVN 7336) | `PCCC_RAI` mã `SPR_DAU_UP` / `SPR_DAU_DOWN` |
| 8 | Vẽ ống chính, ống cấp | `PCCC_ONG` |
| 9 | Ống nhánh xương cá, cỡ ống tự động theo số đầu phun | `PCCC_TUYEN` (`TuDong`) |
| 10 | Đặt van, công tắc dòng chảy, van kiểm tra | `PCCC_DAT` |
| 11 | Dim bổ sung, dóng hàng dim | `PCCC_ADIM`, `PCCC_CDIM`, `PCCC_CANDIM` |
| 12 | Bảng ký hiệu, quy định lắp đặt, thống kê, thuyết minh | `PCCC_KYHIEU`, `PCCC_QUYDINH`, `PCCC_KHOILUONG`, `PCCC_THUYETMINH` |

### 3.1. Phân vùng (bước 2)

- **`PCCC_RAI` chạy HAI BƯỚC** (30/11): không bao giờ rải ngay sau khi tự nhận vùng.
  - Lần 1: quét chọn mặt bằng CHƯA có vùng `PCCC_VUNG` → plugin nhận phòng, vẽ vùng hồng `PCCC_VUNG` rồi DỪNG ("Đã vẽ N vùng ... CHƯA RẢI").
  - Kiểm tra, sửa tay: kéo đỉnh vùng, tách bằng `PCCC_TACHVUNG`, xoá vùng thừa, vẽ thêm polyline kín layer `PCCC_VUNG`.
  - Lần 2: chạy lại `PCCC_RAI` (hoặc bấm BỐ TRÍ lần nữa), quét chọn CẢ các vùng: plugin hỏi "Có N vùng PCCC_VUNG ... [Rai/NhanLai/Them] <Rai>": Enter = rải theo
    đúng các vùng đó (kể cả vùng đã sửa, vẽ tay); `NhanLai` = xoá các vùng đó, nhận lại từ đầu (lại dừng sau khi vẽ vùng);
    `Them` = giữ nguyên các vùng đó, bấm điểm trong từng phòng còn thiếu vùng để vẽ thêm, Enter = xong (cũng dừng, chưa rải).
  - Plugin tự chọn cách nhận vùng hợp bản vẽ (dòng `cach_vi=` nói vì sao). Thấy sai nhiều phòng thì xoá vùng, chạy lại, ở dấu nhắc "Bấm điểm trong phòng cần rải" gõ `Doicach` để đổi cách cho riêng lượt đó.
  - **Soát chỗ nghi** (24/12): vẽ vùng xong, chỗ máy không chắc có vòng tròn đánh số kèm lý do trên layer `PCCC_SOAT` (không in, tự xoá khi rải); dòng lệnh in `can_soat=`, `ten_khong_vung=` (tên phòng chưa có vùng). Soát mấy chỗ đó trước.
    - Vùng có chỗ nghi vẽ màu cam (30), vùng khác theo màu layer.
    - Trang Báo cháy, dưới dòng kết quả có danh sách "Chỗ cần soát": bấm một dòng thì khung nhìn phóng tới chỗ đó. Danh sách đọc lại khi rải xong, khi mở trang, khi đổi tab.
    - Phòng máy bỏ (WC, buồng thang, ngoài nhà...) có ranh xám kèm lý do trên layer `PCCC_VUNG_BO` (không in, tự xoá khi rải). Bỏ nhầm thì chạy lại `PCCC_RAI`, `Them`, bấm vào phòng đó.
  - **Cách vùng** (ô chọn ngay trên nút BỐ TRÍ): Tự chọn (mặc định), Khối cứng, Cách cũ. Lựa chọn được nhớ và áp cho cả `PCCC_RAI` gõ tay; muốn đổi riêng một lượt thì dùng `Doicach`.
  - **Tầng ngay trên** (24/12): quét khung MỘT tầng mà bản vẽ có mặt bằng tầng ngay trên (tên mặt bằng ghi số tầng) thì plugin tự đọc dấu X ở đó để bỏ chỗ hở trời, chỗ dưới lỗ thông tầng; không vẽ gì ở tầng trên. Dòng `tang_tren=` nói đã dùng mặt bằng nào, hoặc vì sao không dùng.
  - Áp cho đầu báo, sprinkler (cùng lệnh), nút BỐ TRÍ / RẢI của trang Báo cháy. Bot chat: AI dựng vùng (`rai_phong` `chi_vung`), chờ bạn duyệt rồi mới rải.
- `PCCC_RAI` tự dựng phòng từ nét tường trong khung chọn (bỏ trục, nét khuất, cửa, nội thất, chữ, dim). Khe cửa nhỏ hơn 3 m được nối.
- Hành lang (30/11): mọi hình (thẳng, L, U, Z, T) là MỘT vùng; chỉ chia ở vách / tường hoặc cửa đi, cửa trượt cắt ngang hành lang. Cửa trượt nhận khi
  cánh là polyline kín mỏng trên layer cửa (`CUA`, `DOOR`).
- Vách lửng hở (đầu vách tự do, khe tới tường đối diện ≤ 1,5 m, không cánh): vùng báo cháy tách HAI vùng ở vách. Tính diện tích phòng (`PCCC_DIENTICH`) thì vẫn MỘT phòng.
- Tường nằm trong block (vd block lõi thang đặt trên layer nội thất) vẫn được nhận nếu nét bên trong nằm trên layer tường (`TUONG`, `WALL`...).
- Phòng dò sai (gộp lõi thang, gộp buồng thang, phòng hở): vẽ tay polyline kín trên layer `PCCC_VUNG` rồi chạy lại. Có polyline `PCCC_VUNG` kín trong khung chọn thì `PCCC_RAI` dùng luôn các vùng đó, không dò tường và không hỏi điểm phòng.
- Vùng vẽ sẵn nằm trong một phòng tự dựng (diện tích không quá 1,3 lần phòng đó) thì thay cho phòng đó, không vẽ chồng.
- Phòng chữ L rải sprinkler: nên chia 2 vùng chữ nhật (`PCCC_TACHVUNG` hoặc vẽ 2 polyline). Chia thì đầu phun không bị thêm sát tường ở góc trong.
- Nét phân vùng màu (bản vẽ cả tờ là block, vùng kẻ nét xanh, đỏ): khi `PCCC_RAI` hỏi "Bấm một nét phân vùng mẫu", bấm một nét mỗi màu rồi Enter. Plugin rải theo mọi vùng cùng màu đó.

### 3.2. Rải đầu báo cháy (bước 3)

Dấu nhắc của `PCCC_RAI` với đầu báo khói, nhiệt:

1. Mã thiết bị: `BC_KHOI` (khói điểm), `BC_KHOI_TRAN`, `BC_NHIET`, `BC_BEAM` (tia chiếu: vẽ tia nối hai tường).
2. Chiều cao trần (m), Enter = không xét. Từ khoá: `HeSo` = mức tối ưu k 50–100 % (rải dày hơn tiêu chuẩn); `Dam` = trần có dầm sâu hơn 0,3 m (xét từng khoang dầm; `DaySan` = nhập chiều dày sàn mm, độ sâu dầm d = h dầm − dày sàn, dầm còn d ≤ 0,3 m thì bỏ; đọc cỡ `b x h` = rộng x cao trên mặt bằng dầm hoặc nhập cỡ; nhãn ghi ngược như `DS 400X250` vẫn đúng vì plugin lấy số lớn làm chiều cao; nhãn sai hẳn, vd dầm bẹt ghi `DS 1400X250` mà thật rộng 1400 cao 700: ở dấu nhắc "Bấm nét dầm màu khác" gõ `SuaDam`, bấm từng nét dầm đó rồi nhập cỡ thật `1400x700`, cỡ nhập tay thắng nhãn; cỡ gõ tay luôn đọc đúng thứ tự rộng x cao); `XemTruoc` = chỉ đếm, không vẽ.
- **Loại trần** (17/11): ở dấu nhắc chiều cao trần gõ `LoaiTran` rồi chọn `CoTran` (rải như trần phẳng, bỏ dầm), `KhongTran` (khối mặt bằng dầm chép đè lên mặt bằng tầng; plugin đọc b x h, chia khoang theo mép dầm) hoặc `HonHop` (vừa có vừa không trần: vẽ polyline kín `PCCC_VUNG` quanh từng vùng, vẽ line dọc dầm — tim dầm hoặc hai mép — ở vùng không trần; khi rải chọn các line dầm và nhập b x h). Palette tab Khoang dầm có ô LOẠI TRẦN. Khoang nhỏ hơn ngưỡng (khoản c, e): đầu báo đặt ở tim bề rộng dầm (`len_dam=`); khoang đủ ngưỡng (d, f): mỗi khoang ít nhất 1 đầu báo, dim lấy mép dầm làm mốc như tường.
- **Mái kèo** (20/11, `LoaiTran` → `MaiKeo`): xưởng mái kèo, xà gồ không chia khoang. Plugin nhận cột theo hình (polyline kín nhỏ 0,1–1,2 m cùng cỡ, lặp thẳng hàng ≥ 3 cái, layer nào cũng được), không lấy nét cột khép khe tường; phòng ≥ 200 m² chia khoang giữa hai hàng vì kèo (tim hàng cột), chạy hết bề rộng xưởng; xưởng không vẽ cột mượn hàng cột cách ≤ 6 m. Dòng lệnh `cot=`, `mai_keo phong_chia= khoang=`. Không cần bấm nét dầm.
- **Khu không rải theo chữ** (20/11, đầu báo, Enter = mọi phòng): phòng ≤ 500 m² chứa chữ MÁI CHE, KHÔNG CÓ CÔNG NĂNG, SÂN, HIỆN HỮU, PHÒNG BƠM (trạm bơm, nhà bơm) bị bỏ (`bo_khu_ten=`); phòng lớn hơn chỉ báo `chu_khu_trong_phong_lon`. Phòng có chữ "PHÒNG" (văn phòng...) không bị bỏ vì nằm ngoài trục hay ở cụm nhỏ. Cần rải phòng bị bỏ thì bấm điểm trong phòng đó.
3. Mỗi hàng chia lại theo bề rộng thật của hàng? Enter = Không (Co cho phòng chữ L có WC).
4. Quét chọn mặt bằng (tường các phòng hoặc các vùng `PCCC_VUNG`), Enter.
5. Chưa có vùng: bấm nét phân vùng mẫu, Enter = tự nhận từ tường (lần 1: chỉ vẽ vùng rồi dừng, mục 3.1). Đã có vùng: `Rai` (Enter) = rải theo vùng, `NhanLai` = nhận lại.
6. Enter = mọi phòng, hoặc bấm điểm trong từng phòng rồi Enter. Enter = mọi phòng với đầu báo: plugin tự bỏ phòng ≤ 60 m² có block hoặc layer thang máy, thang bộ, thiết bị vệ sinh (`THANG MAY`, `LIFT`, `THANG BO`, `STAIR`, `TOILET`, `LAVABO`, `BON CAU`, `XI BET`...) hoặc chữ tên phòng `WC`, `VỆ SINH`, `THANG MÁY`, `THANG BỘ` (kể cả "SẢNH THANG MÁY": sảnh thang máy không đặt đầu báo), in `bo_khu_khong_bao= m2=`. Phòng nằm ngoài đường trục ngoài cùng (nhận trục từ block ký hiệu trục hoặc vòng tròn có chữ) không phân vùng, in `bo_ngoai_truc=`; nét liền trùng đường trục không coi là tường (`bo_net_truc=`); quét khung thì chỉ đọc nét trong khung. Bản vẽ không ghi chữ sảnh: phòng ≤ 30 m² sát giếng thang máy (block thang máy, ô có dấu X, cách ≤ 0,6 m) coi là sảnh thang, bỏ, in `bo_sanh_thang= m2=`. Phòng bị bỏ nhầm thì bấm điểm trong phòng đó.

Không cần nhập khoảng cách: bước tối đa, cách tường, chéo góc lấy từ `03_DU_LIEU/khoang_cach_rai.json` (chép nguyên văn TCVN 7568-14:2025; khói điểm: bước 10,2 m, cách tường 5,1 m, bán kính 7,2 m). Dòng lệnh in kết quả từng vùng: `n`, lưới, bước, m², số dim.

Sau khi rải, plugin tự dim theo trang Cài đặt (mặc định "chuỗi"): một chuỗi ngang dọc hàng đông nhất, một chuỗi đứng dọc cột đông nhất, đặt sát thiết bị. Hàng trùng toạ độ chỉ dim một lần, thiết bị lệch lưới mới dim thêm.

Trần hở có dầm (`Dam`), vùng tự dựng: vùng vẽ lên `PCCC_VUNG` là PHÒNG dựng từ tường (dầm không cắt phòng), dầm sâu chỉ chia khoang bên trong như dưới. Vùng `PCCC_VUNG` vẽ sẵn (vd vẽ một đường bao văn phòng): plugin tự chia vùng theo các dầm sâu hơn 0,3 m thành khoang (`chia_khoang=`), vẽ nét khoang và m² trên layer `PCCC_KHOANG_M2`, rải từng khoang, dim chung trên cả vùng (`kt_gom`). Nét dầm sơ đồ dừng cách dầm biên vài trăm mm vẫn khép khoang (plugin nối dài nét dầm 0,4 m). Bấm nét dầm mẫu đúng nét dầm, không bấm vào chữ nhãn (phóng to sát nét dầm trước khi bấm).

### 3.3. Đi dây báo cháy (bước 6)

`PCCC_DAYBC`: chọn `Thuong` (hệ thường) hoặc `DiaChi` (hệ địa chỉ, gồm module ZM, CM, R2ML). Quét chọn thiết bị của MỘT zone (đầu báo, nút ấn, chuông; có tủ thì chọn luôn), Enter, rồi bấm vị trí tủ trung tâm hoặc điểm dây đi về tủ. Plugin đi dây vuông góc, nối tiếp không rẽ chữ T, tự thêm điện trở cuối dây và dây nguồn chuông, layer theo trang Báo cháy. Có vùng `PCCC_VUNG` thì dây đi trong các vùng (qua tường ở khe giữa hai vùng kề nhau); đoạn nào cắt ra ngoài vùng (lõi thang máy, buồng thang) thì tự đi vòng (`ne_loi=` số đoạn đã đi vòng; đoạn đi vòng tránh bám mép vùng, cách tường khoảng 0,4–0,5 m). Kết quả in số tín hiệu, mét dây.

`PCCC_DAY` (đi tay hơn): mã dây, chọn thiết bị, bấm điểm đầu (tủ), điểm cuối (Enter = dừng ở thiết bị cuối, `Vong` = về điểm đầu), tên zone.

Mỗi zone một lần `PCCC_DAYBC`. Hệ thường: zone không quá 25 đầu báo (người dùng dặn) và không lấn sang khu vực khác.

### 3.4. Rải đầu phun sprinkler (bước 7)

`PCCC_RAI` với `SPR_DAU_UP` (hướng lên, trần hở), `SPR_DAU_DOWN` (hướng xuống, trần giả), `SPR_DAU_SIDE` (gắn tường):

1. Bước tối đa S (m) theo tiêu chuẩn áp dụng. TCVN 7336:2021 Bảng 1, nhóm 1 đến 4.1: 4 m. Từ khoá `Dam` (gõ `Dam` rồi mới nhập S): trần hở, dầm cao hơn 300 mm thì đầu phun đặt trong từng khoang dầm; chia khoang như mục 3.2 (bấm nét dầm mẫu sau bước chọn).
2. Diện tích bảo vệ tối đa một đầu (m²): nhóm 1–3: 12; nhóm 4–7: 9. Enter = không xét.
3. Khoảng cách tới tường (m), Enter = chia đều (tối đa S/2).
4. Chia lại theo hàng (Enter = Không).
5. Quét chọn, nét mẫu, phòng: như mục 3.2.

Plugin chọn số cột × số hàng ÍT đầu nhất mà ô lưới không vượt m² cho phép (vd phòng 16 × 12 m, S 4 m, 12 m² ra 4 × 4, không phải 4 × 3), bước làm tròn xuống 50 mm.

### 3.5. Ống sprinkler (bước 8, 9)

- `PCCC_ONG`: nhập mã ống (`ONG_DN65`...), bấm điểm đầu rồi các điểm tiếp theo, Enter = xong; plugin vẽ polyline trên layer `PCCC_ONG_DN65` (đặt luôn layer hiện hành) và in số đoạn, mét. Chạy được cả trong file kịch bản `.scr`. Ống, dây đếm khối lượng theo layer `PCCC_<mã>`.
- `PCCC_TUYEN`: mã ống nhánh, hoặc `TuDong` (rồi `Den05` = đầu phun áp đến 0,5 MPa, `Tren05`) để cỡ ống theo số đầu phun phía sau (`03_DU_LIEU/ong_nhanh_dn.json`: DN25 ≤ 2 đầu, DN32 ≤ 3, DN40 ≤ 5, DN50 ≤ 10, DN65 ≤ 20...). Chọn các đầu phun của MỘT phòng, chọn ống chính, bấm vị trí ống góp (Enter = cột đầu phun gần giữa phòng). Kết quả: ống góp vuông góc ống chính tới hàng xa nhất (cả hai phía), mỗi hàng một nhánh.
- Chọn dính đầu phun phòng khác: plugin nhóm đầu phun theo (cụm vùng `PCCC_VUNG` kề nhau, loại đầu phun) và chỉ nối nhóm đông nhất, in `tuyen_loc giu= bo=`. Đầu phun hướng xuống ở WC, hành lang lọt vào khung chọn văn phòng sẽ bị bỏ. Phòng bên cạnh cùng loại đầu phun và vùng sát nhau (qua một tường) vẫn bị gộp: khi đó chọn bằng `WP` theo đường bao phòng, chừa mép rộng hơn bán kính ký hiệu.
- `PCCC_DOIDN`: đổi cỡ một đoạn ống đã vẽ.

### 3.6. Thống kê và hồ sơ (bước 12)

- `PCCC_KYHIEU`: bảng ký hiệu chỉ gồm thiết bị, ống, dây có trên tờ. Chọn mặt bằng (Enter = cả bản vẽ), bấm góc trên trái, cao chữ.
- `PCCC_QUYDINH`: bảng quy định lắp đặt đầu báo theo TCVN 7568-14:2025.
- `PCCC_KHOILUONG`: bóc khối lượng đủ hệ (thiết bị, dây, ống, phụ kiện, van, quạt, ống gió) rồi mở bảng 5 thẻ. Bản vẽ không vẽ bằng plugin vẫn đọc được: block, layer chưa có mã thì máy đoán và ghi rõ, bạn nhận hoặc gán lại một lần, các bản vẽ sau tự nhớ. Số nào cũng gõ đè được; đọc hết ô Cảnh báo dưới bảng trước khi dùng số. Xuất Excel 4 trang bằng nút trong bảng hoặc `PCCC_KL_EXCEL`; trang CANH_BAO ghi lại các câu đó.
  - Bóc ở đâu: `Tatca` cả bản vẽ; `Chon` bấm hai góc của vùng (nhiều vùng cũng được, Enter là xong, Enter ngay từ đầu là lấy vùng lần trước), bóc lại thì thấy cả đối tượng vẽ thêm trong vùng; `Khu` theo đường bao từng tầng; `Doituong` chọn từng đối tượng, vẽ thêm thì phải chọn lại. Ống, dây thuộc vùng chứa điểm giữa của nó. Dòng "Bóc lúc" trên bảng và trong Excel ghi rõ khi chỉ bóc một phần bản vẽ.
  - Đổi vùng bóc thì số gõ đè ở cột Dùng bị bỏ, ô Cảnh báo kê lại tên hàng, số, đơn vị; dòng thêm tay, ghi chú, hao hụt sửa riêng vẫn giữ.
  - Lưu ngay trong bản vẽ: số gõ đè, hao hụt sửa riêng, ghi chú, dòng thêm tay, khu, các ô bật tắt, gộp tách dòng và cao tuyến cả công trình ở thẻ Quy ước, vùng bóc. Lưu DWG, mở lại rồi bóc là còn nguyên; không lưu bản vẽ thì mất. Chưa gõ, chưa chia khu, chưa đổi ô nào thì vùng bóc cũng không được lưu, lần mở sau phải chọn lại.
  - Dùng chung cho mọi bản vẽ trên máy: mã đã gán cho block, layer, block và layer mẫu của bạn, các số ở bảng Số quy ước, bật tắt từng quy tắc suy ra.
  - Thêm dòng: dòng bạn thêm luôn đứng riêng và được cộng vào số máy đo, kể cả khi trùng mã (ống trục đứng, phần không vẽ trên mặt bằng). Trùng mã thì có câu nhắc; bản vẽ đã vẽ phần đó rồi thì xoá dòng thêm tay. Nút Xoá dòng chỉ xoá dòng thêm tay; muốn bỏ một dòng máy đo thì gõ 0 ở cột Dùng.
  - Gán block, đổi layer mẫu xong thì mọi bản vẽ đã bóc tự bóc lại khi bạn mở thẻ Khối lượng, xuất Excel, chèn bảng hay gửi web. `PCCC_KL_EXCEL`, `PCCC_KL_BANG` luôn bóc lại trước khi xuất.
  - Mỗi bản vẽ một file Excel và một bảng: bóc vùng khác rồi xuất thì ghi đè đúng file đó, chèn thì thay đúng bảng đó. Cần giữ cả hai vùng thì đổi tên file trước khi xuất lần sau, hoặc bóc theo `Khu` để có đủ cột. File bạn đã sửa và lưu trong Excel thì được cất thành `<tên>_KHOI_LUONG_cu_<ngày>_<giờ>.xlsx`, không bao giờ bị ghi đè.
  - Sửa số tủ, mét dây ở cột Dùng thì cuộn vòi, lăng, ống luồn suy ra đổi theo ngay. Xoá trống ô Dùng hoặc ô Hao hụt là về số máy.
  - Hao hụt chỉ nhân vào cột Đặt hàng, có hai bộ, đổi bằng một nút ở thẻ Quy ước: "Theo bảng của bạn" (ống 20 %, dây 10 %, cáp 5 %) và "Theo định mức TT 38/2026" (ống 0,5 %, dây 1 %, ống luồn nhựa 2 %). Sửa tay một số thì thẻ hiện "Số bạn sửa".
  - Gửi web: gửi đúng số ở cột Dùng, theo khu có cả phần cộng thêm; dòng tự gõ tên không có mã thì không gửi và được nêu tên. Số gõ đè của dòng có nhiều khu nằm ở cột "CÔNG TRÌNH" vì máy không biết số đó của khu nào.
  - Lấy block của bạn thay mẫu (`PCCC_KL_BLOCK`, Thay): điểm chèn nằm ngoài hình (hay gặp ở block `A$C...`) thì lệnh hỏi "Đặt gốc về giữa hình", Enter = Có. Plugin làm trên bản chép tên `<tên>_GIUA`, block gốc trên bản vẽ giữ nguyên và vẫn được đếm.
- Mặt bằng nhiều tầng đặt cạnh nhau: chọn Khu khi bóc để tách cột theo tầng và để đoạn dây về tủ không đo ngang qua hai mặt bằng. Cao sàn, cao tuyến gõ theo mét, viết như chữ cao độ trên bản vẽ cũng được: `3,6` hoặc `+3.600`.
- Một mặt bằng chép ra nhiều chỗ (bản báo cháy và bản đèn, phương án cũ và mới, bản dán lại ở tỉ lệ khác): máy vẫn đếm đủ các chỗ, chỉ nhắc "Có thể đang đếm lặp" kèm toạ độ. Bấm Chọn vùng, bóc riêng một chỗ.
- Tờ sơ đồ nguyên lý, không gian, chi tiết, mặt cắt, ghi chú: không đếm, ô Cảnh báo kê tên tờ, số ký hiệu, số mét. Máy chưa chắc thì vẫn đếm và nói rõ. Muốn đếm cả các tờ đó thì tắt ô "Bỏ bảng ký hiệu, tờ sơ đồ, chi tiết, nét vẽ lặp" ở thẻ Quy ước rồi bóc lại (bảng ký hiệu, nét lặp cũng được đếm theo); chỉ cần một tờ thì bấm Chọn vùng, bóc riêng tờ đó.
- Ống, dây nằm trong block (sơ đồ, hình dán) mặc định không cộng, có câu báo số mét; là tuyến thật thì gán layer ở thẻ Layer. Nét kín trên layer ống, dây được cộng (mạch vòng), cũng có câu báo.
- Ống vẽ lẫn trên layer cột, layer 0: máy nhận là ống khi có nhiều nét đi qua tâm các đầu phun, rồi lấy tiếp các nét nối hai ống với nhau, các nét có chữ cỡ ống (DN80) đặt dọc theo. Nét chạm ống mà khép kín thành ô như tường, hoặc rẽ nhánh dài hơn cả phần ống có đầu phun, thì không lấy; ống cấp chạy tới mép tường thì lấy tới đó. Câu báo ghi riêng số mét đã nhận, số mét chưa đếm. Không phải ống thì chọn layer đó ở thẻ Layer, bấm Không đếm.
- Câu "đầu phun không nằm trên ống nào": ống ở đó có thể nằm trên layer khác, trong xref hoặc chưa vẽ. Có vẽ thì gán layer ở thẻ Layer rồi bóc lại.
- Ống gió vẽ hai nét: máy ghép hai mép và đọc cỡ ở chữ cạnh ống. Chưa có chữ cỡ hoặc chữ không khớp bề rộng thì chưa đếm, chỉ báo số mét và bề rộng; ghi chữ cỡ cạnh ống, hoặc gán layer đó là ống gió ở thẻ Layer, rồi bóc lại. Ống gió thải, gió tươi, điều hoà không cộng, có câu báo số mét.
- `PCCC_BOC`: bóc nhanh để gửi web (chọn vùng, Enter = cả bản vẽ; tách theo tầng, khu nếu muốn), gửi web báo giá. Rồi `PCCC_BANG`: chèn bảng thống kê (bấm điểm, cao chữ). Block động có Visibility tách dòng theo chủng loại.
- `PCCC_THUYETMINH`: chèn thuyết minh văn mẫu theo các hệ có trên bản vẽ.

## 4. Danh sách lệnh

### 4.1. Vẽ nền kiến trúc

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_TRUC` | Vẽ lưới trục | Nhập nhịp X (vd 6000,6000,4500), nhịp Y, bấm điểm gốc |
| `PCCC_TUONG` | Vẽ tường theo tim, vách ngăn | Nhập dày, bấm chuỗi điểm như PLINE; Vach = vách ngăn, Dong = khép kín |
| `PCCC_CUA` | Cửa đi trên tường đã vẽ | Bấm tâm cửa trên tường, nhập rộng, bấm phía cánh mở vào |
| `PCCC_THOATNAN` | Hatch đường thoát nạn | Chọn polyline kín các lối thoát nạn (layer `PCCC_THOAT_NAN`) |

### 4.2. Vùng, rải, đặt thiết bị

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_RAI` | Rải thiết bị theo lưới trong phòng | Mục 3.2, 3.4 |
| `PCCC_BOTRI` | Bố trí báo cháy từ palette (chọn thiết bị theo TCVN, trần, k) | Phân hệ Báo cháy; nút BỐ TRÍ gửi `PCCC_RAI` điền sẵn |
| `PCCC_DAT` | Đặt thiết bị theo mã vật tư | Nhập mã, bấm các điểm đặt, Enter = xong |
| `PCCC_TACHVUNG` | Tách một vùng `PCCC_VUNG` thành 2 vùng trở lên | Chọn vùng, bấm 2 điểm đường tách; vùng có cạnh cong thì lệnh báo và giữ nguyên, vẽ lại ranh bằng đoạn thẳng |
| `PCCC_KHUVUC` | Đặt tên vùng, ghi m² | Bấm điểm trong vùng, gõ tên, Enter = xong |
| `PCCC_DIENTICH` | Diện tích phòng (Tiện ích, thẻ DT): ranh theo tường + cửa, vách lửng / khe hở không chia | Bấm điểm trong từng phòng, Enter = xong: vẽ ranh layer `PCCC_DIEN_TICH` + chữ "xx,xx m²", dòng lệnh in từng phòng và tổng |
| `PCCC_VUNGBV` | Vẽ vùng bảo vệ bán kính R | Nhập mã, R; báo thiết bị đứng lẻ |
| `PCCC_BLOCK` | Bảng block PCCC (chỉ AutoCAD có giao diện) | Bấm đúp hoặc nút xanh để đặt, nút cam để rải |

### 4.3. Dây, ống

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_DAYBC` | Đi dây báo cháy tự động (thường / địa chỉ) | Mục 3.3 |
| `PCCC_DAY` | Dây nối tiếp thiết bị | Mục 3.3 |
| `PCCC_ONG` | Vẽ ống, dây trên layer `PCCC_<mã>` | Nhập mã, bấm các điểm |
| `PCCC_TUYEN` | Ống nhánh sprinkler xương cá | Mục 3.5 |
| `PCCC_DOIDN` | Đổi cỡ ống | Chọn đoạn ống, nhập mã mới |

### 4.4. Dim

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_ADIM` | Dim tự động cả lưới thiết bị | Lọc Block / Line / Pline, quét cửa sổ, 2 mốc tường (Enter bỏ qua), bấm điểm đặt đường dim |
| `PCCC_CDIM` | Dim tiếp chuỗi ADIM vừa tạo | Bấm các điểm tiếp theo |
| `PCCC_ADIMMOC` | Bấm trước mép tường / trục cho ADIM | Nhập 1 (đầu) hoặc 2 (cuối), bấm điểm |
| `PCCC_CANDIM` | Dóng hàng đường kích thước | Chọn các dim, bấm điểm đường dim đi qua |

### 4.5. Kiểm tra, hiệu chỉnh

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_KT` | Kiểm vùng mù đầu báo | Quét phòng + thiết bị (Enter = cả bản vẽ): % mù từng phòng, khoanh đỏ điểm mù trên `PCCC_KIEM_MU` |
| `PCCC_TRUNG` | Thiết bị đặt trùng | Quét vùng: cùng mã cách ≤ 10 mm thì khoanh đỏ |
| `PCCC_LOPCHUAN` | Kiểm, áp layer chuẩn thiết bị | Quét vùng; Co = chuyển về `PCCC_<hệ>`, Khong = khoanh đỏ |
| `PCCC_DANHSO` | Đánh số thiết bị | Chọn thiết bị, tiền tố, số bắt đầu, thứ tự XY hoặc YX |
| `PCCC_XOAY` | Xoay từng block quanh điểm chèn | Chọn block, nhập góc thêm |
| `PCCC_TYLE` | Tỉ lệ từng block | Chọn block, nhập hệ số |
| `PCCC_DOIBLOCK` | Đổi block, giữ điểm, góc, tỉ lệ | Chọn block, nhập mã mới |
| `PCCC_TIENICH` | 27 tiện ích trong 6 nhóm | Phân hệ Tiện ích của palette |

### 4.6. Thống kê, hồ sơ

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_KYHIEU` | Bảng ký hiệu thiết bị có trên tờ | Chọn mặt bằng, bấm góc trên trái, cao chữ |
| `PCCC_QUYDINH` | Bảng quy định lắp đặt đầu báo | Bấm góc trên trái, cao chữ |
| `PCCC_KHOILUONG` | Bóc khối lượng đủ hệ, mở bảng sửa được | Cả bản vẽ, vùng hai góc, theo khu hoặc từng đối tượng |
| `PCCC_KL_EXCEL` | Xuất bảng khối lượng ra Excel 4 trang | Luôn bóc lại rồi ghi đè file cạnh bản vẽ; chưa bóc lần nào thì lấy vùng đã lưu trong bản vẽ, không có thì cả bản vẽ |
| `PCCC_KL_BANG` | Chèn bảng khối lượng vào bản vẽ | Bấm góc trên trái, cao chữ; luôn bóc lại, thay bảng cũ |
| `PCCC_BOC` | Bóc nhanh, gửi web báo giá | Chọn vùng (Enter = cả bản vẽ) |
| `PCCC_BANG` | Chèn bảng thống kê (theo lần `PCCC_BOC` gần nhất) | Bấm điểm chèn, cao chữ |
| `PCCC_THUYETMINH` | Thuyết minh văn mẫu theo hệ | Bấm góc trên trái, cao chữ |

### 4.7. Thư viện, cài đặt, tự động hoá

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_LIB` | Nạp, cập nhật block từ `PCCC_Blocks.dwg` | Gõ lệnh; Taomoi = tạo lại thư viện mặc định. Thư viện từ 01/2027 chèn `SPR_VAN_XK`, `VAN_AN_TOAN`, `NUOC_LAY` bằng chân: bản vẽ cũ nạp lại thì dời các ký hiệu này cho chân chạm ống |
| `PCCC_THEMBLOCK` | Thêm block của bạn (kể cả block động) vào thư viện | Chọn block, nhập mã, tên, hệ, đơn vị |
| `PCCC_NAPBLOCK` | Nạp hàng loạt block từ bản vẽ mẫu vào `PCCC_SUU_TAM.dwg` | Nhập đường dẫn tệp JSON danh sách block do `gom.py nap` lập; cách lập: bước 9 của `07_CAD/.claude/skills/tkpccc-hoc-ban-ve/SKILL.md` |
| `PCCC_GAN` | Gán block có sẵn trong bản vẽ vào mã vật tư | Chọn block, nhập mã (Rieng / Chung cho từng trạng thái Visibility) |
| `PCCC_KL_BLOCK` | Block mẫu: thay bằng block của bạn, gán mã | Gan, Nhanhet, Thay, Doiten, Trave, Thaybanve; Gan: chọn block rồi nhập mã, Thay: nhập mã rồi chọn block |
| `PCCC_KL_LAYER` | Layer mẫu: đổi tên, tạo, gán layer của bạn | Gan, Nhanhet, Doiten, Tao, Boten (cả bộ tên `$.`), Trave |
| `PCCC_SPEC` | Chạy file spec JSON (như Claude gọi `cad_chay`) | Nhập đường dẫn .json; kết quả `<tên>.kq.json` |
| `PCCC_BANQUYEN` | Bản quyền | Email, Đăng ký hoặc dán key, Kích hoạt |

### 4.8. Tính toán PCCC (`19_TINH_TOAN_PCCC`, phân hệ "Tính PCCC" trên palette)

Công thức, căn cứ nguyên văn: nút `?` trong cửa sổ (`19_TINH_TOAN_PCCC/01_TRI_THUC_TINH/`). Bản đồ file: `19_TINH_TOAN_PCCC/README.md`.

| Lệnh | Việc | Cách dùng |
|---|---|---|
| `PCCC_TINHTOAN` | Cửa sổ tính toán: thủy lực TCVN 7336 (sprinkler + họng nước), sơ đồ không gian 3D, hút khói, tăng áp và bù khí, thông gió tự nhiên, ắc quy báo cháy, độ rọi đèn sự cố, âm thanh còi và loa, sụt áp và thiết bị đóng cắt điện | Chọn hạng mục, quét bản vẽ, sửa tham số, xem kết quả + thuyết minh |
| `PCCC_TT_THUYLUC` | Quét mạng ống để tính thủy lực | Khung từng tầng (Enter = cả bản vẽ), cao độ, nguồn, vùng tính; quét xong cửa sổ tự mở, bấm Tính. Lần quét đầu của bản vẽ hỏi lại từ đầu và ghi đè bảng tầng đã nhập ở cửa sổ: đã nhập ở đó thì bấm **Quét bản vẽ** trong cửa sổ |
| `PCCC_TT_TANG` | Thêm một tầng vào bảng tầng của cửa sổ | 2 góc khung, điểm gốc = giao trục chung; cao sàn, cao tim ống nhập ở thẻ Tầng. Sửa tầng đã có: nút **Chọn trên bản vẽ…** trong cửa sổ |
| `PCCC_TT_GAN` | Gán dữ liệu còn thiếu cho ống, đầu phun | Chọn đối tượng, Caodo / Dn / K / Ongdung / Bo / Xoa, giá trị. K chỉ ghi cho đầu phun (gõ kèm đơn vị được: `80 lpm`, `5,6 gpm`; số trần là l/(s·MPa^0,5)), bỏ qua tủ họng, ống đứng, thiết bị khác |
| `PCCC_TT_GHIK` | Ghi K đã sửa (thẻ Đầu phun (K)) vào bản vẽ | Không hỏi |
| `PCCC_TT_NGUON`, `PCCC_TT_VUNG` | Đổi nguồn cấp / vùng tính, không quét lại | Bấm điểm nguồn (Enter = giữ nguồn đang dùng); vùng Tudong / Dagiac / Chon |
| `PCCC_TT_SODOKG` | Vẽ sơ đồ không gian (trục đo 2D + 3 bảng) | Bấm **Tính** trong cửa sổ trước (chưa tính thì chỉ vẽ mạng, không số nút, không bảng), rồi bấm điểm đặt |
| `PCCC_TT_ACQUY` | Tính ắc quy dự phòng của tủ trung tâm báo cháy (TCVN 7568-14:2025, 5.13 và Phụ lục C) | Quét vùng thiết bị của MỘT tủ (Enter = cả model space); cửa sổ tự mở, nhập dòng tĩnh / dòng báo cháy theo catalogue (nhớ theo mã thiết bị), kết quả tính lại ngay |
| `PCCC_TT_ACQUY_BANG` | Vẽ hai bảng THIẾT BỊ, KẾT QUẢ của phép tính ắc quy (layer `PCCC_TT_BANG`) | Bấm góc trên trái, cao chữ; vẽ lại cùng tên tủ thì thay bảng cũ |
| `PCCC_TT_THONGGIO` | Chọn khu vực để tính thông gió (thoát khói) tự nhiên: bằng áp suất, hoặc theo NFPA 204 cho nhà xưởng, kho một tầng hoặc tầng trên cùng, không có sprinkler, có cửa thoát khói trên mái | Bấm vào từng phòng (gõ `C` để chọn polyline kín), Enter; nhiều phòng thì cộng diện tích, nối tên. Tên và diện tích vào thẻ đang mở của cửa sổ, cửa sổ tự mở. Enter ngay câu đầu = chỉ mở cửa sổ |
| `PCCC_TT_THONGGIO_BANG` | Vẽ bảng tính của thẻ đang mở và hình mặt cắt bên phải bảng | Bấm góc trên trái, cao chữ; vẽ lại cùng cách tính, cùng vùng, cùng tên khu vực thì thay hình cũ, có báo. Còn ô sai thì in lỗi, không vẽ |
| `PCCC_TT_DIEN` | Tính sụt áp, chọn aptomat và cáp cho điện PCCC (QCVN 12:2014/BXD): đọc sơ đồ một sợi ra bảng lộ | Quét vùng sơ đồ (Enter = cả model space); cửa sổ tự mở. Soát lại bảng lộ và mục "Lưu ý" trước khi dùng số. Ô trống thì máy chọn (chữ xanh nghiêng), gõ đè là theo bạn; thiếu chiều dài L thì ô nền cam. Mặc định cáp đi trên thang, máng; đi trong ống, sát tường, chôn đất thì đổi ô Cách lắp. Muốn số ra y bảng Excel mẫu: nút `?`, mục 10 |
| `PCCC_TT_DIEN_L` | Đo chiều dài cáp L của một lộ trên mặt bằng | Mở bản vẽ mặt bằng trước, chọn lộ trong bảng rồi bấm **Đo chiều dài** (hoặc gõ lệnh rồi gõ tên lộ), chọn line, polyline, arc, spline; lộ đã có L thì hỏi cộng thêm hay thay. Đoạn đứng, đấu nối: gõ ở ô **Cộng thêm mỗi tuyến khi đo** (0 tới 500 m) |
| `PCCC_TT_DIEN_BANG` | Vẽ bảng TÍNH TOÁN CÁP CHÍNH, SỤT ÁP VÀ THIẾT BỊ BẢO VỆ (layer `PCCC_TT_BANG`) | Bấm góc trên trái, gõ chiều cao chữ (Enter = mặc định); vẽ lại thì thay bảng cũ. Còn thiếu số liệu (công suất, chiều dài...) thì máy từ chối và nói thiếu gì, ở lộ nào |
| `PCCC_TT_HK_TUDONG` | Hút khói tự động từ vùng: nhận vùng, chọn vùng phải hút theo QCVN 06 phụ lục D, tách hệ, đặt quạt, đi ống, tính, vẽ, ghi thuyết minh + Excel. Chỉ để tham khảo | Bấm hai góc cửa sổ quanh các mặt bằng (Enter = cửa sổ lần trước), không hỏi gì nữa. Bật tắt vùng, đổi ô công trình ở thẻ **Vùng tự động** của cửa sổ rồi chạy lại. Kéo sửa tuyến, dời quạt, dời miệng hay kéo cỡ ống rồi chạy lại thì máy giữ chỗ đã sửa, chỉ tính lại; muốn máy đi ống lại từ đầu thì bấm **Đề xuất tuyến**. Esc để dừng |
| `PCCC_TT_HK_THAYBLOCK` | Thay block phụ kiện ống gió (ống, co, tê, van, quạt...) bằng block của bạn, hoặc trả về mẫu | Bấm nút **Thay block** ở cửa sổ Hút khói cho dễ. Gõ tay: vai trò (`HK_CO`, `HK_TE`...), `Chon` hoặc `Mau`, rồi chọn một block |
| `PCCC_TT_HUTKHOI` | Quét mặt bằng để tính hút khói: lưu lượng Q, cột áp H, ống tham khảo (TCVN 5687:2024 phụ lục H, QCVN 06 phụ lục D) | Bấm vào từng phòng (gõ `C` để chọn polyline kín), Enter, bấm điểm đặt quạt; cửa sổ tự mở. Enter ngay câu đầu = chỉ mở cửa sổ. Tổn thất phụ kiện tra theo ASHRAE 2001: ô **Cánh hướng trong co vuông 90°**, **Hai nhánh đối đầu nhập một ống** (tê vát hay đuôi én), **Phụ kiện thêm ở ống sát quạt** (gõ mã, số tra, số lượng, cách nhau dấu chấm phẩy; vd `CR9-6 x2; CR6-1 1 0,7` = hai van chặn lửa và một lưới) |
| `PCCC_TT_HK_DEXUAT` | Vẽ tuyến ống hút khói máy đề xuất, chỉ để tham khảo | Quét mặt bằng và xem lưu lượng trước; đã có tuyến thì hỏi trước khi thay. Nét bạn vẽ không bị xoá |
| `PCCC_TT_HK_TUYEN` | Quét lại tuyến sau khi kéo sửa, hoặc nhận tuyến tự vẽ | Enter = tuyến đã có của hệ đang mở; tự vẽ thì chọn tim ống (Line, Polyline, Arc) và miệng hút (polyline kín, block). Sửa cỡ ống: sửa chữ ở nhãn, vd `600x300` |
| `PCCC_TT_HK_VE` | Vẽ nhãn cỡ ống, số nút, hai bảng CỘT ÁP QUẠT, ĐOẠN ỐNG THAM KHẢO. Thuyết minh và Excel ghi bằng nút trong cửa sổ | Bấm góc trên trái của bảng (Enter = chỗ cũ); vẽ lại thì thay bản cũ |
| `PCCC_TT_TANGAP` | Quét mặt bằng các tầng để tính tăng áp buồng thang, giếng thang máy, khoang đệm và bù khí (QCVN 06 phụ lục D) | Bấm hai góc cửa sổ quanh các mặt bằng (Enter = cửa sổ lần trước). Thiếu hệ thì bấm vào phòng rồi chọn `Thang` / `Gieng` / `Dem`; bấm vào hệ đã nhận để bỏ; Enter là xong. Loại cửa, chiều mở sửa được trong cửa sổ. Cửa sổ có hai mặt bằng của cùng một tầng thì lệnh dừng, nêu tên hai cái: chọn lại cho mỗi tầng một mặt bằng. Chỗ rẽ từ trục: ô **Kiểu rẽ nhánh từ trục**, máy tra hệ số theo từng tầng; ô **Hệ số rẽ nhánh gõ đè** để trống là tra bảng |
| `PCCC_TT_TANGAP_VE` | Vẽ sơ đồ nguyên lý và các bảng kết quả tăng áp | Bấm góc trên trái, Enter nhận cỡ chữ mặc định; vẽ lại thì thay bản cũ |
| `PCCC_TT_DOROI` | Tính độ rọi đèn sự cố, kiểm biển exit, đề xuất chỗ thêm đèn (TCVN 13456:2022) | Gán mã đèn sự cố, biển exit bằng `PCCC_GAN` trước (không gán sơ đồ thoát nạn, mũi hướng). Bấm hai góc cửa sổ; cửa sổ tự mở, chọn mẫu đèn hoặc nhập quang thông, góc chiếu |
| `PCCC_TT_DOROI_VE` | Vẽ bản đồ độ rọi, đèn đề xuất, bảng kết quả | Bấm góc trên trái của chú giải và bảng (Enter = bên phải mặt bằng, từ lần sau là chỗ cũ); vẽ lại thì thay bản cũ. Đèn đề xuất đã vẽ mà dời hoặc chép thêm thì quét lại trước khi vẽ |
| `PCCC_TT_AMTHANH` | Tính mức âm của chuông, còi, loa trong từng phòng, đề xuất chỗ thêm thiết bị | Xem dòng nhắc block chưa có mã, gán bằng `PCCC_GAN` rồi quét lại. Bấm hai góc cửa sổ (Enter = cửa sổ lần trước) |
| `PCCC_TT_AMTHANH_VE` | Vẽ bản đồ mức âm, thiết bị đề xuất, bảng kết quả | Bấm điểm đặt bảng ở chỗ trống, chú giải nằm dưới bảng; vẽ lại thì thay bản cũ. Thiết bị đề xuất đã vẽ mà dời, xoá, chép thêm thì quét lại trước khi vẽ |

## 5. Mã vật tư thường dùng

Nguồn duy nhất: `03_DU_LIEU/vat_tu.json`.

| Hệ | Mã |
|---|---|
| Báo cháy thường | `BC_KHOI`, `BC_NHIET`, `BC_HON_HOP`, `BC_LUA`, `BC_BEAM`, `BC_KHI_GAS`, `BC_HUT`, `BC_CAP_NHIET`, `BC_TOHOP` (nút ấn + chuông + đèn), `BC_NUTAN`, `BC_CHUONG`, `BC_COI_DEN`, `BC_DEN`, `BC_CHI_THI` (đèn báo phòng), `BC_CHI_THI_NGOAI` (chỉ thị ngoài nhà, chữ FIRE), `BC_DTCD` (điện trở cuối dây), `BC_TT` (tủ) |
| Báo cháy địa chỉ | `BC_KHOI_DC`, `BC_NHIET_DC`, `BC_HON_HOP_DC`, `BC_LUA_DC`, `BC_BEAM_DC`, `BC_NUTAN_DC`, `BC_CHUONG_DC`, `BC_COI_DEN_DC`, `BC_TOHOP_DC`; module `BC_MODULE`, `BC_ZM`, `BC_CM`, `BC_IO`, `BC_R2ML`, `BC_ISO` (cách ly); dây loop `DAY_LOOP`, `DAY_LOOP_FR` |
| Sprinkler | `SPR_DAU_UP`, `SPR_DAU_DOWN`, `SPR_DAU_SIDE`, `SPR_VAN_OSY_DN65`…`DN150`, `SPR_CTDC`, `SPR_VAN_KT`, `SPR_VAN_XK`, `SPR_VAN_BD` |
| Họng nước | `HVT_TU`, `HVT_VAN_CHAN`, `HVT_VAN_1C`, `HVT_GIAM_AP`, `HVT_HONG_KHO` (họng khô DN65) |
| Van, trạm bơm | `VAN_CONG`, `VAN_BUOM`, `VAN_BI`, `VAN_GIAM_AP`, `VAN_AN_TOAN`, `VAN_THUONG_DONG`, `VAN_DIEN_TU`, `VAN_DONG_CO`, `KHOP_MEM`, `KINH_QUAN_SAT`, `PK_CON_THU`, `PK_RAC_CO`, `NUOC_BAO_MUC`, `NUOC_BON_MOI` (bồn nước mồi), `NUOC_TU_DK`, `NUOC_TU_HT` (tủ hiển thị bơm ở phòng trực), `NUOC_LAY` |
| Chú thích, không đếm khối lượng | `NUOC_MUI_TEN` (chiều nước, có số), `NUOC_TRUC_DUNG` (trục ống đứng; bộ tính thủy lực nhận là ống đứng) |
| Ống | `ONG_DN25` … `ONG_DN150` |
| Dây | `DAY_BC` (2x1,5 chống cháy), `DAY_BC_10` (2x1,0), `DAY_BC_10_FR`, `DAY_NGUON_15`, `DAY_NGUON_15_FR`, `ONG_LUON` |
| Thoát nạn | `DEN_EXIT`, `DEN_SUCO` |

Block của bạn: `PCCC_THEMBLOCK` (thêm mã mới) hoặc `PCCC_GAN` (gán block có sẵn vào mã), lưu trong `block_alias.json`.

### 5.1. Bộ block động `15_THU_VIEN_BLOCK/01_PCCC/PCCC_DONG.dwg`
Mở file, chọn block, Ctrl+C rồi Ctrl+V sang bản vẽ (hoặc `ADCENTER`). Bấm vào block: mũi tên xuống = đổi loại, mũi tên ngang = kéo cỡ, hoặc gõ số ở bảng Properties. Vẽ theo mm, `PCCC_BOC` và `PCCC_KHOILUONG` đếm đúng loại đang hiện.
- `DP_*` thiết bị (đầu báo, báo động, tủ và module, loa, đầu phun, van, trạm bơm, họng nước, bình, đèn, chữa cháy khí): đổi loại ở ô `Loai`. `DP_CUA_NGAN_CHAY`: `Rong`, 1 hoặc 2 cánh. `DP_BAN_KINH`: vòng bán kính bảo vệ, trị số bạn tự đặt theo tiêu chuẩn.
- `DG_*` ống gió, miệng nối ống có vẽ mối nối bích dày 40 mm (đổi cỡ ống thì mối nối giữ nguyên bề dày):
  - `DG_ONG` ống thẳng: `Dai`, `Rong`, `Noi` = `TDC` (mối nối mỗi 1110 mm) hoặc `Nep C` (mỗi 1180 mm). Kéo dài thì mối nối tự thêm, đốt cuối tự cắt ngắn.
  - `DG_CO`: `Rong`, `Kieu` (cong 90, vát 90, cong 45, vát 45). `DG_TE`, `DG_THAP`: `Rong1` vào, `Rong2` ra, `RongN` nhánh. `DG_CHAC`: `Rong` ra, `RongN` hai nhánh. `DG_CON`: `Rong1`, `Rong2`, `Dai`, `Kieu` (thu đều, thu một bên).
  - Nối hai block: bắt điểm vào giữa miệng (vạch giữa của mối nối), hai mối nối trùng khít nhau.
  - `DG_CO_CANH` co vuông có cánh hướng: `Rong`. `DG_CO_Z` co chữ Z: `Rong`, `Lech` (khoảng cách hai tim ống, từ `Rong` trở lên). `DG_DUOI_EN` chạc đuôi én: `Rong` ống chính, `Ty le` = `0.5` (mỗi nhánh rộng nửa ống chính) hoặc `1` (nhánh rộng bằng ống chính). `DG_VAN_NHIEU_LA`: `Rong`, `Kieu` lá song song hoặc đối nhau, đếm là van VCD. `DG_LUOI` lưới chắn: `Rong`.
  - Còn lại: lệch tim, vuông tròn, bịt, chân rẽ, tiêu âm, nối mềm, box, trục đứng, van FD / một chiều / xả áp, miệng cấp, miệng bù, louver, quạt hút / tăng áp / bù khí. Van MFD / OBD / VCD: dùng `HK_*` ở `02_ONG_GIO/ONG_GIO.dwg`.
  - Hút khói, tăng áp hay bù khí: máy đọc theo tên layer của block, ví dụ `ONG GIO TANG AP`.
- **Thay hình mẫu:** ruột của `DP_*` là block mang tên mã (`BC_KHOI`, `VAN_CONG`...). `BEDIT` block mã đó, sửa hình, lưu: mọi `DP_*` trong bản vẽ đổi theo. Giữ nguyên tên block và tên trạng thái thì khối lượng vẫn đếm đúng.
- Ống gió chỉ có bề rộng trên mặt bằng: ghi chữ cỡ (`400x200`) cạnh block để máy đọc chiều cao, không thì m² bị thiếu và có câu nhắc.

## 6. Layer plugin tạo

| Layer | Nội dung |
|---|---|
| `PCCC_VUNG` | Vùng (phòng) để rải, polyline kín |
| `PCCC_DIEN_TICH` | Ranh phòng + chữ m² của `PCCC_DIENTICH` (không dùng để rải) |
| `PCCC_BC`, `PCCC_SPR`... | Thiết bị theo hệ (đổi tên được bằng `PCCC_KL_LAYER`) |
| `PCCC_ONG_DN25` … | Ống theo cỡ; dây `PCCC_DAY_BC`... (đổi được ở trang Cài đặt hoặc `PCCC_KL_LAYER`) |
| `PCCC_KT` | Dim sau khi rải (đổi ở trang Cài đặt) |
| `PCCC_KIEM`, `PCCC_KIEM_MU` | Khoanh đỏ của lệnh kiểm tra |
| `PCCC_NHAN` | Chữ DN, nhãn |
| `PCCC_TT_ONGDUNG` | Vòng tròn đánh dấu ống đứng (bạn vẽ) cho phần tính thủy lực |
| `PCCC_TT_SD_*` | Sơ đồ không gian và bảng của `PCCC_TT_SODOKG`, vẽ lại thì thay |
| `PCCC_TT_BANG` | Bảng của `PCCC_TT_ACQUY_BANG`, `PCCC_TT_DIEN_BANG`, `PCCC_TT_HK_VE`, `PCCC_TT_HK_TUDONG`, `PCCC_TT_THONGGIO_BANG`, `PCCC_TT_TANGAP_VE`, `PCCC_TT_DOROI_VE`, `PCCC_TT_AMTHANH_VE`; vẽ lại cùng tên tủ, tên hệ, tên bảng, tên khu vực (thông gió tự nhiên: cả cùng vùng) thì thay |
| `PCCC_TT_TG_*` | Hình mặt cắt của `PCCC_TT_THONGGIO_BANG`, vẽ lại thì thay |
| `PCCC_TT_TA_*` | Sơ đồ nguyên lý tăng áp, bù khí của `PCCC_TT_TANGAP_VE`, vẽ lại thì thay |
| `PCCC_TT_HK_TUYEN` | Tim ống hút khói: máy đề xuất hoặc bạn vẽ, kéo sửa được; lệnh `PCCC_TT_HK_TUYEN` đọc lại |
| `PCCC_TT_HK_MIENG` | Miệng hút và quạt, đều là block; kéo cỡ miệng là đổi cỡ, dời quạt là đổi chỗ đặt quạt |
| `PCCC_TT_HK_ONG` | Ống và phụ kiện (co, tê, côn...) bằng block, vẽ lại thì thay; kéo bề rộng ống là đổi cỡ đoạn đó |
| `PCCC_TT_HK_VAN` | Van chặn lửa, vẽ lại thì thay |
| `PCCC_TT_HK_NHAN` | Nhãn cỡ ống (sửa chữ được), lưu lượng, số nút, vòng đỏ báo lỗi tuyến; vẽ lại thì thay |
| `PCCC_TT_HK_VUNG` | Ranh vùng hút khói đã quét |
| `PCCC_TT_MP_MAU`, `PCCC_TT_MP_NET` | Bản đồ màu và đường mức của phép tính độ rọi, âm thanh; vẽ lại thì thay |
| `PCCC_TT_AT_COI`, `PCCC_TT_AT_LOA` | Bản đồ mức âm của chuông, còi và của loa. Hai bản đồ nằm chồng nhau: xem bản đồ loa thì đóng băng `PCCC_TT_AT_COI`, mở `PCCC_TT_AT_LOA` |

## 7. Lưu ý đã gặp khi thiết kế thật

1. Tự dò tường có thể gộp lõi thang máy, buồng thang vào phòng bên cạnh (cửa sát lõi, tường lõi vẽ trên layer không phải layer tường). Đã sửa trường hợp tường lõi nằm trong block đặt trên layer nội thất. Xem vùng `PCCC_VUNG` vẽ ra; sai thì xoá, vẽ tay polyline kín rồi rải lại. Mép trong tường vẽ trên layer `0` thì vùng có thể lấy mép ngoài tường (lệch bằng bề dày tường).
2. Có sẵn vùng `PCCC_VUNG` trong khung chọn thì `PCCC_RAI` không hỏi điểm phòng: muốn dò tường cho phòng khác thì chọn khung không chứa vùng có sẵn.
3. Phòng chữ L rải sprinkler: chia 2 vùng chữ nhật, nếu không có thể có đầu phun thêm sát tường ở góc trong.
4. `PCCC_TUYEN`: plugin bỏ đầu phun khác loại hoặc ở vùng tách rời (mục 3.5); phòng cùng loại đầu phun nằm sát nhau vẫn phải chọn bằng `WP`.
5. Chưa tự xét dầm khi không bật `Dam`; trần có dầm sâu hơn 0,3 m thì bật `Dam` (đầu báo và sprinkler) và cho cỡ dầm. Nhãn dầm được ghép với nét dầm cùng phương chữ trước. Nét dầm sơ đồ hẹp hơn dầm thật (vd vẽ 200, thật 250) thì khoang đo được lớn hơn thật: khoang sát 12 m² có thể thành 2 đầu phun.
6. Cỡ ống `TuDong` là theo số đầu, chưa phải tính thủy lực: kiểm lại bằng module thủy lực (web TKPCCC, tab Thủy lực).
7. Hình dim, chữ có thể đè nhau ở chỗ hai chuỗi cắt nhau: dời bằng `PCCC_CANDIM` hoặc kéo tay.
8. Khung chọn `W` chỉ lấy đối tượng nằm trọn trong khung: nét dầm thò ra ngoài khung bị bỏ, khoang không khép. Quét khung ôm trọn nét dầm.

## 8. Dùng cùng Claude (MCP)

Khi AutoCAD đang mở, Claude gọi được `cad_tt` (trạng thái bản vẽ), `cad_chay` (chạy gói spec: vẽ, rải, đi tuyến, đếm, chụp ảnh), `cad_anh` (in PNG). Mỗi lần `cad_chay` là một bước Undo (gõ `U` để hoàn tác). Từ vựng spec: `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`.
