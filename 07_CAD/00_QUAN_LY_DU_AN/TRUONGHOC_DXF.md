# truonghoc.dxf — nhận dạng vùng báo cháy: điều tra gốc xong, CHƯA SỬA MÃ (đọc CÙNG `TIEN_DO.md` + `LICH_SU.md`)

Người dùng 01/12/2026 ~23:30: **"không cần sửa. lưu tiến độ và history đi. lần sau tôi gọi rồi chạy thôi"**. Nên: mã KHÔNG đổi (cây sạch, không có commit mã mới sau `26ff9ad`); điều tra + workflow sửa đã soạn sẵn, chờ gọi.

## 0. LẦN SAU NGƯỜI DÙNG GỌI "tiếp tục sửa báo cháy" → LÀM THẾ NÀY (sửa 02/12: chia phiên tự động thay workflow)
1. Chạy runbook `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md` ở chế độ TỰ ĐỘNG (`PHAN_VAI_MODEL.md` mục 6, skill `tkpccc-chia-phien`): phiên nhận lệnh
   làm phiên điều phối (Fable 5.2 · high; chế độ OPUS: Opus 5.5 · max), runbook còn CHỜ DUYỆT thì hỏi người dùng "chốt theo đề xuất?" một lần,
   làm "Việc khi duyệt", rồi tự mở P1 ∥ P2 … P8. Các phiên đọc file này (mục 2–6) khi runbook bảo. Kiểm độc lập, ảnh, sổ sách, push: việc của P8.
2. Workflow CŨ dưới đây KHÔNG dùng nữa (BASE cũ, không có sổ / nhật ký để làm tiếp khi bị ngắt), chỉ giữ để nhớ: `Workflow({scriptPath: "12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/workflow_truonghoc.js"})` (đường dẫn tuyệt đối theo máy; bản gốc cũng ở
   `C:\Users\ADMIN\.claude\projects\...\workflows\scripts\truonghoc-dxf-sua-wf_74551ecc-080.js`). Trước khi chạy: đổi `GOC` nếu không phải máy ADMIN, đặt `BASE` = HEAD lúc đó, kiểm `git status` không có diff lạ trong `07_CAD/`.
   Workflow = 2 agent cad-lap-trinh (Opus, effort high) tuần tự → cad-review (Opus, max, một lần) → agent sửa CHẶN nếu có. Đã chạy thử ~6 phút (agent 1 mới đọc + vẽ vài ảnh soi `truonghoc_01_12/sua1/anh/soi/`), dừng bằng TaskStop theo lời người dùng, không sửa gì trong mã.
3. (Cũ, theo workflow) Sau workflow: phiên chính chạy lại độc lập chay_thu + thu_mcp (đặt `$env:ACAD_DIR='F:\Autodesk\AutoCAD 2021'` trong CÙNG lệnh), xem ảnh truonghoc, ghi lại TIEN_DO + LICH_SU + file này, commit đúng file, push.
4. Việc còn dở khác của vòng 1 (kiểm lại cad-review + soát ảnh, `build.bat`, `thu_gui.ps1`, ảnh gửi người dùng chốt) vẫn như đầu `TIEN_DO.md`.
- Máy ADMIN: SECURELOAD = 0 (người dùng đặt; Claude không đổi được) — **người dùng nhớ trả về "1" khi xong việc**.

## 1. Việc đã làm tối 01/12 (để nhớ)
- Người dùng giao: "hãy test vẽ vùng tầng 1, tầng 2 khung 6, copy sang dxf" → họ tự tạo `07_CAD/04_KIEM_THU/file_cad_test/truonghoc.dxf` (+ `truonghoc.dwg`, KHÔNG đụng hai file này) rồi "hãy vẽ vùng trên đây cho tôi xem".
- Chạy: DXF → DWG (`xem_01_12/dxf_sang_dwg.ps1`), `rai_phong BC_KHOI chi_vung`, dump, vẽ ảnh, xuất kết quả `file_cad_test/truonghoc_vung.dxf|dwg` (bản sao của tôi). Kết quả SAI (mục 2).
- Người dùng bảo "điều tra và sửa": tôi điều tra GỐC (mục 3) bằng DLL gỡ lỗi (log khép khe), so với bản DWG cũ cùng tầng, mô hình raster; soạn workflow sửa + đáp án tham chiếu + tiêu chí đạt. Người dùng đổi ý: không sửa bây giờ.
- Tạo trong `12_KET_QUA/NHAN_VUNG_30_11/` (OneDrive đồng bộ, KHÔNG commit): `truonghoc_01_12/DIEU_TRA_01_12.md` (điều tra đầy đủ + công cụ), `dap_an_tham_chieu_dwg_t2.txt`, `workflow_truonghoc.js`, `cong_cu/` (`patch_log.py`, `flood.py`, `leak.py`, `quanh.py`, `sosanh.py`, `vungs.py`),
  `xem_01_12/truonghoc/dbg/` (`logall.txt` 7 MB, `log_dwg.txt`, `src/NhanVung.cs` bản gỡ lỗi, `dll/`, ảnh `zoom_pc1.png`), `xem_01_12/truonghoc/anh/` (7 ảnh lỗi từ lượt trước), `xem_01_12/` (36 ảnh toàn cảnh + `INDEX.md`).

## 2. Kết quả máy trên truonghoc.dxf (mã `26ff9ad`)
File = bản kiến trúc GỐC một tầng (nguồn xref của `hoc_bao_chay.dwg`), mặt bằng = tầng 2 khung 6 dịch **DXF = DWG − (397875, −214928)**, mm, INSUNITS = 1 nhưng hình mm (máy tự đoán đúng). Không có tầng 1.
Máy ra **34 vùng, 6042,37 m²** (DWG cũ cùng tầng: 35 vùng, 2209,41 m²). SAI:
| # | Vùng máy ra | Nên là |
|---|---|---|
| 1 | 3349,49 = sân trong + hành lang nam + phòng học 1, 2 | hai phòng học 90,21 ×2 riêng; sân trong KHÔNG vùng (`bo_san_trong` ~2992 m²) |
| 2 | 689,95 = lỗ X 19×32 m + phòng 79,98 | lỗ X không vùng; phòng 79,98 riêng |
| 3 | phòng 78,31 [289663–298083 × 41872–51172] không ra vùng nào (rò ra ngoài nhà) | một vùng 78,31 (DWG cũ 77,25) |
| 4 | hành lang tây 83,96 / 9,43 / 57,48 thành vùng | hành lang bên: không vùng báo cháy |
| 5 | 135,50 = sảnh + thang + hành lang (mặt 140,74) | sảnh 77,14 tách khỏi thang (như DWG cũ) |
| 6 | 137,97 hai nhóm bàn (nghi vấn) | có thể đúng nếu bản vẽ không có tường ngăn |
Ảnh: `xem_01_12/truonghoc/anh/` (`01_vung_toan_bo.png`, `02`–`06_*`). Đáp án tham chiếu (vùng DWG cũ đổi sang hệ DXF, còn lỗi đã biết dải tây 10,85 / 39,25 = N1 / S11): `truonghoc_01_12/dap_an_tham_chieu_dwg_t2.txt`.

## 3. Nguyên nhân gốc đã tìm được (log khép khe `XA / GIU / CAUCUOI / MAT` + raster; toạ độ hệ DXF)
**Gốc chung:** DXF đã NỔ block ⇒ mất hộp cửa to theo tên block (DWG cũ: "Cửa kết hợp 1000 - 3300", "COT CAY LAU 1 2"...); chỉ còn cung cánh cửa r = 470 / 685 mm (`N-MANH`) + nét khung cửa / cửa sổ trên `N_THAY1/2/3`
(layer loại 1, không vào tập nét lượt "chỉ tường"). Trong cửa sổ cánh nam chỉ 2334 / 7343 đoạn thẳng trùng DWG cũ (±1 mm). Thêm ~4,5 nghìn đồ đạc `N-THIET BI`, 2,6 nghìn nét `N-MANH`.
1. **Phòng học 1 [254463–264163 × 41872–51172] và 2 [264363–274063] dính sân:** tường bắc (mặt hành lang, y = 51172 trong / 51372 ngoài) có ô mở 4,1 m (x 255213–259313; 269213–273313) = cửa đôi 1,0 m sát trụ + cửa sổ 3,1 m
   (nét `N_THAY3` y = 51172 x 256213–259313 thẳng hàng mặt tường; `N_THAY2` y = 51342 / 51372). Khe 4100 thuộc (ho = 3 m, hoCua = 12 m]; `CacMat` bước 1: mặt ngoài bị `dauXuyen` loại ("khe xuyên không gian liền", hộp cửa nới 0,3 m tính là
   "chạy tiếp"); mặt trong vào `giu` nhưng `cuaTrong` đòi hộp cửa phủ ≥ 25 % khe: 1000 / 4100 = **24,4 %**, không có khe song đôi (mặt ngoài đã bị loại) ⇒ `GIU ... cua=False songdoi=False -> BO` ⇒ không khép. (Nếu nét cửa sổ thẳng hàng được coi là tường thì khe còn 1,0 m ≤ ho: luôn nối.)
2. **Phòng 78,31 rò ra ngoài:** khe cửa ra ngoài 1,4 m ở tường nam (x 296413–297813, hai mặt y = 41672 / 41872, nét ngưỡng `N-THAY3` 1400 mm) bị `dauXuyen` loại; trong phòng có hai nét dọc x = 296413 / 297813 dài 9,3 m (thang bộ ra ngoài? ram?) — CHƯA xác định bản chất.
   `leak.py`: nút cổ chai x ≈ 296500–297600, y ≈ 41300–42150.
3. **Lỗ X dính phòng 79,98:** nét tường chung (x 242163–242363) dừng y = 43952, hộp 600×800 [241763–242363 × 43952–44752], nét tường kế tiếp bắt đầu y = 44772 (đoạn 242113–242413): **khe 20 mm** giữa đỉnh hộp (242363, 44752) và nét y = 44772 vượt dung sai
   chữ T của bước 1c (tol…5 tol = 2–10 mm) ⇒ mặt lỗ X thông phòng. Mặt không khớp ô X nên `OXKhongRai` (> 300 m²) không bỏ được.
4. **Hành lang tây [235263–237363 × 59992–99672] bị cắt 5 mảnh 18–26 m²:** `CAUCUOI` có cầu ngang 2100 mm tại y = 59372, 59992, 68772, 81272, 90072, 99672, 103772 (khe ≤ ho luôn nối; KHÔNG phải do ký hiệu cửa `coCua`); các khe 2099 mm tại y = 68272 / 68572, 77072 / 77372,
   85872 / 86172, 94672 / 94972 thì bị `dauXuyen` loại đúng. CHƯA rõ vì sao 7 khe kia không bị loại (nét ngang = mép tường phòng / trụ nhô ra hành lang?). DWG cũ: một dải 83,33 ⇒ `bo_hanh_lang_ben`.
5. **Sảnh + thang + hành lang 140,74:** chưa điều tra. **137,97:** nghi vấn (DWG cũ cùng chỗ: 108,12 + 34,09 + 34,77).
Ranh sân phía hành lang nam (lan can y = 54222–54372, 60,8 m, `N_MANH` / `N_THAY1` / `N_THAY3`) KHÔNG vào tập nét dựng mặt ở cả DXF lẫn DWG cũ: mặt "sân + hành lang" liền một khối, DWG cũ nhờ `bo_san_trong` tách sân (`tach 15,3 + 11,7 + 76,4 + ...`) sau;
DXF không tách được vì mặt còn dính hai phòng học + cửa chạm biên (`CuaCham`).

## 4. Hướng sửa đã soạn (đề xuất; agent được bác nếu có bằng chứng tốt hơn) + tiêu chí đạt + ràng buộc
- (a) Độ phủ khe tính bằng HỢP hộp cửa + nét thẳng hàng với khe (cửa sổ, ngưỡng cửa: layer thường, dài ≥ ~0,9 m, trên đường khe ± tolTh) thay vì riêng hộp cửa ≥ 25 %; hoặc coi nét cửa sổ thẳng hàng mặt tường như nét tường. Cần ca ÂM (khe rộng không cửa, không nét cửa sổ vẫn KHÔNG khép: KOCHAM 17/11, khung 6 lớp học 7,7 m, E41).
- (b) Dung sai chữ T / góc L (1c) nâng 10 mm → ≤ ~30–50 mm, có ca âm (hai nét song song cách 20–60 mm, vách 2 nét). (c) Làm rõ khe cửa ra ngoài 1,4 m phòng 78,31 trước khi chạm `dauXuyen` (luật Karaoke ABC 21/11). (d) Tìm đúng nguyên nhân 7 cầu cắt hành lang tây.
- Agent 2: phân loại (sân trong, lỗ X, hành lang bên, sảnh + thang, 137,97), ca `chay_thu` MỚI cho truonghoc.dxf (mở DXF / DWG đổi trong `file_cad_test`, thiếu file thì BO như quy ước), cập nhật `01_TRI_THUC_VE/nhan_dang/*.md`.
- **Tiêu chí đạt:** mỗi phòng học một vùng riêng khớp đáp án tham chiếu (lệch ≤ ~3 %); KHÔNG vùng: sân trong, lỗ X, hành lang tây, mặt chứa hai phòng thật; dòng log `bo_san_trong`, `o_x`, `bo_hanh_lang_ben` đúng chỗ.
- **Ràng buộc:** sửa GỐC dùng chung, không vá theo toạ độ; C# 5; mốc hiện có (khung 6 = 63 vùng 4446,32 m²; khung 5 / 7, Quyết Thắng, Karaoke, TESTVUNGBCHAY, nhà phố, 44 nhà thử) chỉ đổi khi luật giải thích. Baseline máy ADMIN: chay_thu 308 DAT + đúng 1 LOI thời gian có sẵn
  (khung 6 ~16,2 s > 15 s; KHÔNG sửa ngưỡng), thu_mcp 11 DAT. Mỗi luật mới có ca dương + ca âm.

## 5. Cách chạy lại công cụ (máy ADMIN, thư mục `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12`)
- Chạy nhận vùng trên bản chép: `powershell -File chay.ps1 -Dll <dll>\TKPCCC.Cad.dll -Dwg truonghoc\truonghoc.dwg -Spec truonghoc\th.json` (DLL: `build.ps1 -Out <thư mục> [-Src <thư mục .cs thay thế>]`); dump `dump.ps1`, ảnh `ve2.py`.
- DLL gỡ lỗi: `python ../truonghoc_01_12/cong_cu/patch_log.py <NhanVung.cs> <bản vá>` (chèn log vào CacMat), build `-Src`, đặt `$env:TKDBG_OUT=<file log>` (+ `$env:TKDBG_BOX="x0,y0,x1,y1"`) rồi chạy. Chỉ để điều tra, không đưa vào repo.
- Thử giả thiết nhanh (cần numpy + scipy): `python ../truonghoc_01_12/cong_cu/flood.py truonghoc/dbg/logall.txt` (vùng không gian từ DOAN + CAUCUOI; thêm nét giả định vào `extra`), `leak.py <log> px py qx qy` (nút cổ chai nối hai điểm). Raster 50 mm đóng khe ≤ 50 mm nên không thấy khe 20 mm.

## 6. Chưa kiểm / rủi ro
- Chưa sửa mã nên chưa chạy lại chay_thu cho việc này (baseline vòng 4/4 vẫn hiệu lực). Mục 3 (4), (5), (6) chưa rõ gốc; mục (2) chưa rõ bản chất dải trong phòng.
- Các điểm sẽ chọn theo luật + GIAN PHÒNG rồi đưa người dùng chốt cuối: cửa sổ / ngưỡng cửa thẳng hàng có là "tường" khi khép phòng không; dung sai chữ T; sảnh 135,50; 137,97; hai dải tây (N1 / S11).
- Rủi ro sửa: khép khe / nâng dung sai đổi mốc nhiều bản vẽ (khung 6, 7, Karaoke...): cần chạy đủ bộ + soát ảnh; `NhanVung.cs` 4100 dòng, hàm `CacMat` rất nhạy.
