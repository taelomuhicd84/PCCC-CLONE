# Mốc VUNG_MAU_NHAPHO — đối chiếu vùng mẫu người dùng vẽ tay với vùng plugin (lập 02/12/2026, máy HP)

**TRẠNG THÁI: ĐÃ DUYỆT 02/12 11:40 (prompt người dùng: "đây là 1 file vẽ vùng mẫu của tôi, nét vùng là nét layer 0 màu trắng. Hãy xem và đối
chiếu bạn sai gì, học được gì ở đây. Sử dụng opus thay fable"). CHẾ ĐỘ MODEL: OPUS. CÁCH CHẠY: TỰ ĐỘNG.**
Luật chung mọi phiên con: `.claude/skills/tkpccc-chia-phien/luat_phien_con.md` (runbook này thắng khi khác).
Sổ: `12_KET_QUA/VUNG_MAU_NHAPHO/SO_PHIEN.md`. Thư mục mốc: `12_KET_QUA/VUNG_MAU_NHAPHO/` (gọi tắt `VM/`; mỗi bước `P<n>_<tên>/`).
Thứ tự: P1 dữ liệu (Sonnet) → P2 đối chiếu + rút luật (Opus) → cổng người dùng: chốt luật đề xuất của P2 (≤ 5 câu, có đề xuất mặc định)
→ phiên điều phối ghi TIEN_DO + LICH_SU CAD, commit, push. Sửa plugin theo luật đã chốt là MỐC SAU (cấp 3, khung `PHIEN_TRUONGHOC.md`).

| Phiên | Chế độ FABLE | Chế độ OPUS (đang dùng) |
|---|---|---|
| P2 đối chiếu + rút luật | Fable 5.2 · high | Opus 5.5 · xhigh |
| P3 lý do có / không vùng + ghi luật | Fable 5.2 · high | Opus 5.5 · xhigh |

## A. Prompt từng phiên
P1 — Sonnet 5.5 · low:
```text
[P1 · Sonnet 5.5 · effort low · KHÔNG SỬA MÃ] Mốc VUNG_MAU_NHAPHO — dựng dữ liệu đối chiếu vùng mẫu người dùng (layer 0 trắng) với vùng plugin.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc .claude/skills/tkpccc-chia-phien/luat_phien_con.md, rồi mục "B" và "P1" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_VUNG_MAU_NHAPHO.md (grep tiêu đề, đọc đúng đoạn) và làm đúng. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Sonnet 5.5; sổ 12_KET_QUA/VUNG_MAU_NHAPHO/SO_PHIEN.md có dòng P0 XONG. Sai / thiếu thì dừng, báo. Dòng cuối của P1 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo + dòng sổ theo mẫu; trả lời ≤ 10 dòng, dòng đầu là chữ trạng thái.
```

P2 — Opus 5.5 · xhigh (chế độ OPUS; chế độ FABLE: Fable 5.2 · high):
```text
[P2 · Opus 5.5 · effort xhigh · KHÔNG SỬA MÃ] Mốc VUNG_MAU_NHAPHO — đối chiếu vùng plugin với vùng mẫu người dùng, tìm gốc từng chỗ sai, rút luật.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc .claude/skills/tkpccc-chia-phien/luat_phien_con.md, rồi mục "B" và "P2" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_VUNG_MAU_NHAPHO.md (grep tiêu đề, đọc đúng đoạn) và làm đúng. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model khớp CHẾ ĐỘ MODEL (dòng TRẠNG THÁI + bảng đầu runbook); sổ 12_KET_QUA/VUNG_MAU_NHAPHO/SO_PHIEN.md có P1 XONG. Sai / thiếu thì dừng, báo. Dòng cuối của P2 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo + dòng sổ theo mẫu; trả lời ≤ 10 dòng, dòng đầu là chữ trạng thái, kèm các câu cần người dùng chốt (mỗi câu một đề xuất mặc định).
```

## B. Riêng của mốc
**Việc.** Người dùng vẽ tay vùng rải đúng ý mình trên `07_CAD/04_KIEM_THU/file_cad_test/nha_pho_da_Ve_vung.dwg` (nét vùng: layer `0`, màu
trắng = màu 7 hoặc ByLayer). Plugin (mã HEAD, `26ff9ad` cho phần nhận vùng) trên bản `nha pho.dwg` ra 21 vùng
(`12_KET_QUA/NHAN_VUNG_30_11/nha_pho_02_12/buoc1_vung.kq.json`, ảnh `tang1_rai.png`, `tang_lung_rai.png` cùng thư mục). Người dùng thấy một số
mép vùng plugin CHƯA SÁT MẶT TƯỜNG. Cần: plugin sai ở đâu so với mẫu, vì sao (luật / hàm nào), học được luật gì.
**File người dùng: KHÔNG sửa** (`04_KIEM_THU/file_cad_test/*.dwg`): chép ra thư mục bước rồi mới thao tác.
**Được sửa.** P1: chỉ `VM/P1_du_lieu/`. P2: `VM/P2_doi_chieu/`, `07_CAD/01_TRI_THUC_VE/mau/hoc-vung-mau-nha-pho.md` (mới), một dòng bảng trong
`07_CAD/01_TRI_THUC_VE/mau/README.md`. **Không đụng.** Mã `07_CAD/**/*.cs`, `07_CAD/01_TRI_THUC_VE/nhan_dang/` (luật chỉ sửa sau khi người dùng chốt,
ở mốc sau), `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md` và thư mục mốc truonghoc, các file bẩn có sẵn trong `git status` (`11_TIEN_ICH/vscode-usage/*`,
`01_TRI_THUC/*` chưa theo dõi, `07_CAD/ai_vung_t1*.json`, `08_BANG_TINH/...xlsx`).
**Máy.** HP: `xem_01_12/chay.ps1` tự tìm AutoCAD 2021 (F:\ rồi C:\Program Files); không đặt SECURELOAD / registry.
**Công cụ có sẵn** (thư mục `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12/`, gọi bằng đường dẫn, không sửa bản gốc; cần đổi thì chép vào thư mục bước):
`build.ps1 -Out <thư mục>` (DLL từ cây hiện tại), `chay.ps1 -Dll <dll> -Dwg <dwg> -Spec <json> [-Luu <dwg ra>]` (accoreconsole, ra `<spec>.kq.json`),
`dump.ps1 -Dwg <dwg> -Out <txt> [-Hop "x0 y0 x1 y1"]` (dump nét / chữ / block), `ve2.py` (vẽ ảnh vùng trên nền dump). Spec `doc` `gi:"vung"`
`l:"0"` đọc polyline kín layer 0 kèm đỉnh + m²; `doc` `gi:"dt"` cho màu (`mau`, chỉ khi khác ByLayer). Máy không có shapely / ezdxf: dùng numpy +
`matplotlib.path`. Hộp cả hai tầng trong `nha pho.dwg`: `[-5000,-5000,75000,20000]` (tầng 1 bên trái, tầng lửng bên phải).
**QUY TẮC SỐ 1.** P1, P2, P3 chạm 98 % cửa sổ 5 giờ ⇒ ghi báo cáo + sổ "DỪNG — hạn mức", kết thúc lượt (không hẹn giờ); phiên điều phối ghi TIEN_DO +
LICH_SU CAD, commit, push (một chỗ ghi). P1, P2 không ghi TIEN_DO / LICH_SU, không push.
**Ngưỡng đối chiếu.** KHỚP: Hausdorff hai biên ≤ 50 mm. LỆCH MÉP: > 50 mm và IoU ≥ 0,8. KHÁC: IoU < 0,8, hoặc một vùng mẫu ứng nhiều vùng plugin
(hoặc ngược lại). THIẾU: vùng mẫu không có vùng plugin chồng ≥ 20 %. THỪA: vùng plugin không có vùng mẫu chồng ≥ 20 %.

## C. Việc từng phiên
### P1 · Sonnet 5.5 · low — DỮ LIỆU ĐỐI CHIẾU (≤ 40 phút) — thư mục `VM/P1_du_lieu/`
PHẠM VI: chỉ dựng số liệu + ảnh; không giải thích nguyên nhân, không sửa mã, không commit. Làm:
1. Chép `nha_pho_da_Ve_vung.dwg` vào thư mục bước. Đọc vùng mẫu: polyline KÍN layer `0` màu trắng trong hộp hai tầng (handle, m², đỉnh, màu).
   Nét vùng là LINE rời / polyline hở ⇒ ghép vòng kín nếu làm được trong 15 phút, không thì ghi sổ "DỪNG — vùng mẫu không kín" kèm số nét, dừng.
   Lọc bỏ thứ không phải vùng (khung tên, khung giấy, polyline quá nhỏ < 0,5 m²): ghi rõ đã bỏ gì.
2. Kiểm bản mẫu cùng hệ toạ độ với `nha pho.dwg` (so số đối tượng theo layer bằng `doc gi:"layer"`, hoặc toạ độ vài bóng trục). Ghi kết quả.
3. Chạy plugin bước 1 trên CHÍNH bản chép của mẫu sau khi xoá các nét vùng mẫu (`xoa` `h:[...]`, để plugin không coi nét vùng là tường):
   build DLL từ cây hiện tại (`build.ps1`), spec `xoa` → `rai_phong` `ma:"BC_KHOI"` `chi_vung:true` → `doc` `gi:"vung"`, cùng hộp. So danh sách m²
   với 21 vùng của `buoc1_vung.kq.json`; khác thì ghi rõ (mẫu không trùng bản gốc).
4. Ghép cặp vùng mẫu (U1…) với vùng plugin (P1…) theo diện tích chồng (raster ≤ 20 mm bằng numpy + `matplotlib.path`). Mỗi cặp: m² mẫu, m² plugin,
   chênh, IoU, Hausdorff (mm), loại theo ngưỡng mục B. Mỗi cạnh vùng mẫu lệch > 50 mm: toạ độ cạnh, plugin lệch vào trong / ra ngoài bao nhiêu mm,
   nét gần nhất (≤ 1 m, song song) ở phía cạnh plugin và phía cạnh mẫu: layer + loại + toạ độ (để P2 biết plugin dừng ở nét gì).
   Ghi `P1_du_lieu/doi_chieu.md` (bảng) + `doi_chieu.json` (đủ số cho P2 đọc lại).
5. Ảnh (`P1_du_lieu/anh/`): mỗi tầng một ảnh nền xám, vùng mẫu viền XANH LÁ dày, vùng plugin viền HỒNG mảnh, nhãn U/P + m²; mỗi chỗ LỆCH MÉP /
   KHÁC / THIẾU / THỪA một ảnh phóng (tên file theo mã cặp). Dựa `ve2.py` (chép vào thư mục bước rồi sửa).
Đạt khi: có bảng đủ mọi vùng mẫu + mọi vùng plugin, ảnh đủ, số đếm từng loại. Ghi sổ: XONG.

### P2 · Opus 5.5 · xhigh (chế độ OPUS) — ĐỐI CHIẾU + RÚT LUẬT (≤ 60 phút) — thư mục `VM/P2_doi_chieu/`
PHẠM VI: không sửa mã, không chạy accoreconsole; được chạy python trên dữ liệu của P1 (đo thêm). Đọc (một lượt): `P1_du_lieu/bao_cao.md`,
`doi_chieu.md`, ảnh của P1; `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` (mục "GIAN PHÒNG", "Luật vùng", "Plugin dựng phòng thế nào": grep
tiêu đề, đọc đúng đoạn), các mục liên quan trong `tuong_cot.md`, `cua_thang_khu.md`, `07_CAD/01_TRI_THUC_VE/mau/README.md`; quyết định cũ về nhà
phố trong `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/CHOT_NGUOI_DUNG.md` (grep "nha pho|nhà phố|30/11"); mã chỉ hàm cần để giải thích một chỗ sai
(grep tên hàm, đọc theo đoạn). Làm:
1. Mỗi chỗ LỆCH MÉP / KHÁC / THIẾU / THỪA: gốc (luật nào, hàm nào; bằng chứng: toạ độ, layer nét plugin dừng lại); xếp (A) plugin SAI so luật hiện có,
   (B) luật hiện có khác cách người dùng vẽ ⇒ cần luật mới / sửa luật, (C) mẫu có chỗ nghi (PHẢN BIỆN kèm bằng chứng, không mặc nhiên coi mẫu đúng).
2. Riêng "mép vùng chưa sát mặt tường" (người dùng nêu 02/12): từng chỗ đo khe plugin ↔ mặt tường trong, nét nào chặn (ngưỡng cửa, đồ đạc, thiết
   bị vệ sinh, hatch, kích thước, ô kỹ thuật…), luật kẹp mép về mặt tường trong.
3. Luật học được: mỗi luật điều kiện chính xác (giả mã ≤ 10 dòng), ca DƯƠNG + ca ÂM (hình học đủ để phiên code dựng ca chay_thu), bản vẽ mốc nào
   có thể đổi (khung 3–7, Karaoke, TESTVUNGBCHAY, nhà phố, truonghoc) + kỳ vọng. Nói rõ luật nào cùng gốc với mốc truonghoc (khép mặt,
   `TRUONGHOC_DXF.md` mục 3) để gộp hay tách mốc sửa.
4. Ghi `P2_doi_chieu/doi_chieu.md` (mục D + bảng mục 1 + "Luật đề xuất — chờ người dùng chốt" + đề xuất mốc sửa); ghi bằng chứng (quan sát + số đo
   + đường dẫn ảnh, ngày 02/12) vào `07_CAD/01_TRI_THUC_VE/mau/hoc-vung-mau-nha-pho.md` + một dòng bảng `mau/README.md`. KHÔNG sửa `nhan_dang/`.
5. Commit đúng 2 file trong `07_CAD/01_TRI_THUC_VE/mau/` (message `CAD VUNG_MAU_NHAPHO P2: ...`), không push.
Đạt khi: mọi chỗ khác của P1 có gốc + loại; luật có ca dương / âm; ≤ 5 câu chốt có đề xuất mặc định. Ghi sổ: XONG.

### P3 · Opus 5.5 · xhigh (chế độ OPUS) — LÝ DO CÓ / KHÔNG VÙNG + GHI LUẬT (≤ 60 phút) — thư mục `VM/P3_ly_do/`
Chạy tiếp trong phiên P2 (`vungmau-p2`, đã có ngữ cảnh đối chiếu); phiên điều phối dán nguyên mục này làm prompt. Người dùng chốt 02/12 ~12:35:
1. Ô X (thông tầng) KHÔNG có thang ⇒ tầng đó không có sàn ⇒ không vùng (P13, P19, P21). Plugin còn nhận sai hình P19: gộp ô X với dải sát ram dốc
   (vượt qua nét lan can) rồi khoét ram (22 → 19,68 m²).
2. Sảnh trước thang bộ lửng (P15) "có gì đâu" ⇒ không vùng riêng, cũng không gộp vào hành lang.
3. Thang hở: ô X thông tầng CÓ thang ⇒ ở tầng cao nhất vùng ôm toàn bộ ô X, cả thang (U14); tầng dưới của ô X đó không vùng.
4. P9 (tầng 1) mặt tiền hở, không cửa nào che chắn ⇒ ngoài nhà, không vùng. P20 (lửng, trên P9) cũng ngoài nhà, không vùng.
5. Gộp L1 + L2 (mép vùng theo mặt tường phía phòng, khép ô cửa phía phòng) vào mốc sửa truonghoc.
Người dùng muốn dùng plugin tối đa, hạn chế AI ⇒ mỗi luật là ĐIỀU KIỆN plugin đọc được từ bản vẽ (nét, lớp, block, chữ, cung cửa, bậc thang, nét X,
cạnh hở không tường / cửa / cửa sổ, diện tích), không phán đoán.
Việc:
1. `VM/P3_ly_do/ly_do_vung.md`: bảng MỌI ô của hai tầng (U1–U14, P1–P21 và ô không vùng ở cả hai bên: sân trước, thang, WC, phòng nhỏ dưới P13…):
   ô · có vùng? · lý do · dấu hiệu plugin đọc được · luật (mã L1–L6 hoặc luật cũ, file:mục) · plugin hiện làm gì · cần sửa gì.
2. Ghi luật đã chốt vào `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` (điều kiện → hành động, ca dương / âm; sửa luật cũ trái chốt: 28/11 "ô X là vùng"
   chỉ còn cho ô X có thang, L7 20/11 khoét thang, E46 tách sảnh thang bộ); cập nhật `mau/hoc-vung-mau-nha-pho.md`.
3. Chỗ vẫn chưa hiểu: không đoán, ghi "Cần người dùng chốt" kèm đề xuất mặc định.
Được sửa: `VM/P3_ly_do/`, `nhan_dang/phong_vung.md`, `mau/hoc-vung-mau-nha-pho.md`, một dòng `mau/README.md`. Không sửa mã. Commit file tri thức
(message không dấu `CAD VUNG_MAU_NHAPHO P3: ...`), không push. Báo cáo `VM/P3_ly_do/bao_cao.md` theo `luat_phien_con.md` mục 5.
