# Mốc VUNG_TRUONGHOC_NHAPHO — sửa nhận vùng: truonghoc.dxf + luật vùng mẫu nhà phố L1–L8 — runbook các phiên (lập 02/12/2026, máy HP)

**TRẠNG THÁI: ĐÃ DUYỆT 02/12 14:35 (người dùng "Chốt theo đề xuất"); gộp review vòng 1: KHÔNG (tuần 79 % lúc duyệt); ngoại lệ QUY TẮC SỐ 1: duyệt;
S11 / N1 / N2: mốc sau. CHẾ ĐỘ MODEL: OPUS (người dùng 02/12 11:35 "Sử dụng opus thay fable"). CÁCH CHẠY: TỰ ĐỘNG.**

Gộp 02/12 chiều (người dùng chốt "L1 + L2 gộp vào mốc truonghoc", "Lập runbook ngay"; plugin tự làm tối đa, hạn chế dùng AI): runbook truonghoc.dxf
lập sáng 02/12 (chưa chạy) nhận thêm luật vùng mẫu nhà phố L1–L8 (`07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục "VÙNG MẪU NHÀ PHỐ", rút ở mốc
`PHIEN_VUNG_MAU_NHAPHO.md`). L1 + L2 cùng gốc khép ô cửa với truonghoc ⇒ sửa chung ở P3; L3–L8 mỗi luật một bước P5 riêng. Tên file giữ
`PHIEN_TRUONGHOC.md` vì nhiều chỗ trỏ tới.

Cách chạy TỰ ĐỘNG (mặc định): người dùng dán MỘT prompt vào phiên điều phối (model ở bảng dưới), theo `PHAN_VAI_MODEL.md` mục 6. Phiên điều phối làm
"Việc khi duyệt" dưới đây, rồi tự mở từng phiên con, gửi nguyên văn prompt mục A, đọc sổ, mở bước kế, dừng ở hai CỔNG ẢNH. Cách chạy TAY (dự phòng):
người dùng mở phiên mới, chọn model + effort theo bảng, dán prompt mục A. Phiên con đọc mục B, mục của mình ở C và mục D; không đọc file nào khác ngoài
danh sách. Sổ phiên: `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md`; nhật ký điều phối: `dieu_phoi.md` cùng thư mục. Điều tra gốc truonghoc:
`TRUONGHOC_DXF.md`. Vì sao chia model thế này: `PHAN_VAI_MODEL.md`.

**Việc khi duyệt** (phiên điều phối làm trước khi mở P1 ∥ P2; người dùng nói "chốt theo đề xuất" = nhận mọi mặc định dưới đây):
0. (xong 02/12 chiều) L8 vào `phong_vung.md` ở `b677cc1`; ba câu lượt 3 người dùng chốt ở `5ed9b9a`: L8 (b) mọi hành lang gấp khúc tách đoạn khi rải,
   (c) diện tích gộp theo gian, (d) chữ tên phòng một mình cũng tạo ranh vùng rải.
1. Dòng TRẠNG THÁI: "ĐÃ DUYỆT <ngày giờ>"; "gộp review vòng 1: CÓ" (tuần ≥ 75 % lúc duyệt thì KHÔNG); "ngoại lệ QUY TẮC SỐ 1: duyệt";
   "S11 / N1 / N2: mốc sau"; giữ CHẾ ĐỘ MODEL, CÁCH CHẠY.
2. `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/CHOT_NGUOI_DUNG.md`: thêm ở cuối mục "02/12": duyệt runbook gộp (truonghoc + nhà phố L1–L8) + chia phiên,
   ngoại lệ QUY TẮC SỐ 1 cho phiên con P1–P7, runbook này thay workflow 3 và `truonghoc_01_12/workflow_truonghoc.js`.
3. (đã trỏ 02/12; kiểm lại) Khối đầu `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` và mục 0 `TRUONGHOC_DXF.md` trỏ sang runbook này + `PHAN_VAI_MODEL.md` mục 6;
   chỉ sửa đúng các dòng đó.
4. Sổ: dòng "P0 duyệt … XONG". Commit đúng các file đã sửa ngoài `12_KET_QUA/` (không `-A`) + push (chỉ tài liệu).

Thứ tự (sổ ghi đúng tên bước):
**P1** thiết kế ∥ **P2** baseline + ảnh trước → **P3** sửa khép mặt (truonghoc + L1 + L2) → **P4** kiểm chéo → **CỔNG ẢNH 1** →
**P5-L3 (gộp L4) → P5-L8 → P5-L8B → P5-L5 → P5-L6 → P5-L7 → P5-TH** (P1 sửa 02/12: L4 gộp vào P5-L3, lý do `TH/P1_thiet_ke/thiet_ke.md` mục 5; mỗi bước MỘT phiên; L8 ngay sau L3 vì L8 cắt GIAN của L3 thành vùng rải;
L8 (b) hành lang gấp khúc tách riêng P5-L8B vì đổi nhiều mốc; P1 được đổi thứ tự / gộp khi có phụ thuộc, sửa bảng mục P5) →
**P6** review mốc + soát ảnh → (có CHẶN: **P7** → **P6** kiểm lại) → **CỔNG ẢNH 2** → **P8** kiểm độc lập + đóng mốc.
P4 có CHẶN ⇒ nhắn phiên P3 lượt SỬA LẠI → P4 KIỂM LẠI → cổng 1. P8 thấy LOI / BO mới → P7 → P6 kiểm lại (ảnh đổi thì hỏi lại cổng 2) → P8.
Mỗi nguồn lỗi (P4, P6, P8, mỗi cổng) tối đa MỘT lượt sửa; còn sai thì người dùng quyết.

**CỔNG ẢNH** (luật mới có thể đổi kết quả TESTVUNGBCHAY = nhà phố, khung 3–7 `hoc_bao_chay` (khung 4, 5 là Karaoke), truonghoc ⇒ người dùng duyệt ảnh
trước / sau): phiên điều phối gửi ảnh `TH/P4_kiem1/anh_gui/` (cổng 1; sổ "BỎ P4": `TH/P3_sua1/anh_gui/`) hoặc `TH/P6_review/anh_gui/` (cổng 2) bằng
SendUserFile kèm bảng mốc đổi ≤ 10 dòng (chép từ báo cáo), hỏi MỘT câu "Duyệt ảnh trước / sau?", chờ. "duyệt" ⇒ sổ "CỔNG ẢNH n ĐẠT", mở bước kế.
Người dùng chỉ chỗ sai ⇒ chép nguyên văn vào `TH/cong_anh_<n>.md`, sổ "CỔNG ẢNH n CHƯA ĐẠT"; cổng 1: nhắn phiên P3 lượt SỬA LẠI rồi phiên P4 lượt
KIỂM LẠI; cổng 2: P7 → P6 lượt KIỂM LẠI; xong thì hỏi lại cổng đó.

**Model theo chế độ** (dòng TRẠNG THÁI ghi chế độ đang dùng; chỉ phiên điều phối, P1, P4, P6 đổi theo chế độ):

| Phiên | Chế độ FABLE | Chế độ OPUS (đang dùng) |
|---|---|---|
| Phiên điều phối | Fable 5.2 · high | Opus 5.5 · max |
| P1 thiết kế | Fable 5.2 · high | Opus 5.5 · xhigh |
| P2 baseline + ảnh trước | Sonnet 5.5 · low | Sonnet 5.5 · low |
| P3 sửa khép mặt (truonghoc + L1 + L2) | Opus 5.5 · high | Opus 5.5 · high |
| P4 kiểm chéo + ảnh cổng 1 | Fable 5.2 · medium | Opus 5.5 · high |
| P5-L3, P5-L8, P5-L8B, P5-L5, P5-L7, P5-TH | Opus 5.5 · high | Opus 5.5 · high |
| P5-L6 (sửa nhỏ; P1 sửa 02/12: P5-L4 gộp vào P5-L3) | Opus 5.5 · medium | Opus 5.5 · medium |
| P6 review mốc + soát ảnh + ảnh cổng 2 | Fable 5.2 · high | Opus 5.5 · max |
| P7 sửa chặn | Opus 5.5 · high | Opus 5.5 · high |
| P8 kiểm độc lập + đóng mốc | Sonnet 5.5 · medium | Sonnet 5.5 · medium |

Chế độ OPUS tăng một nấc effort ở P1, P4, P6 vì người kiểm cùng model với người viết mã. Người dùng nói "fable thay bằng opus" (hoặc "dùng lại fable"),
hoặc menu model không có Fable ⇒ phiên nhận lời sửa "CHẾ ĐỘ MODEL" ở dòng TRẠNG THÁI, commit riêng runbook, báo người dùng model + effort các
phiên còn lại. Phiên Fable đang chạy thì xong bước hiện tại, ghi sổ "DỪNG — đổi chế độ"; dán lại đúng prompt đó vào phiên Opus là làm tiếp.
TỰ ĐỘNG: người dùng nói với phiên điều phối; phiên điều phối sửa dòng, commit, nhắn phiên Fable đang chạy dừng như trên, rồi mở lại bước đó bằng
Opus. Chế độ OPUS cần phiên điều phối Opus 5.5 · max (vì P6 max): thấp hơn thì báo người dùng đổi trong menu rồi gõ "chạy".

## A. Prompt từng phiên (TỰ ĐỘNG: phiên điều phối gửi nguyên văn, đặt model + effort lúc mở theo bảng trên, P5 thay `<bước>` bằng tên bước; TAY: chọn model + effort TRƯỚC khi dán)

P1 — thiết kế, model theo bảng (mở cùng lúc với P2):
```text
[P1 · thiết kế · model + effort theo bảng chế độ đầu runbook · KHÔNG SỬA MÃ, chỉ được sửa runbook] Mốc VUNG_TRUONGHOC_NHAPHO (nhận vùng báo cháy: truonghoc.dxf + luật vùng mẫu nhà phố L1–L8) — duyệt hướng sửa + thiết kế luật.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P1" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model khớp CHẾ ĐỘ MODEL (bảng đầu runbook; dòng TRẠNG THÁI); sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng P0 duyệt XONG và dòng TRẠNG THÁI runbook đã duyệt. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P1 trong sổ là ĐANG CHẠY / DỪNG thì LÀM TIẾP (mục B "Vào phiên").
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: kết luận, câu cần tôi chốt (kèm đề xuất mặc định), prompt phiên kế tiếp.
```

P2 — Sonnet 5.5 · low (mở cùng lúc với P1):
```text
[P2 · Sonnet 5.5 · effort low · KHÔNG SỬA MÃ] Mốc VUNG_TRUONGHOC_NHAPHO — đo baseline chay_thu + thu_mcp ở HEAD trên máy này + ảnh TRƯỚC mọi bản vẽ mốc.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P2" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Sonnet 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng P0 duyệt XONG. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P2 trong sổ là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 6 dòng + prompt phiên kế tiếp.
```

P3 — Opus 5.5 · high (sau khi P1, P2 xong; nên mở ngay sau giờ reset cửa sổ 5 giờ):
```text
[P3 · Opus 5.5 · effort high] Mốc VUNG_TRUONGHOC_NHAPHO — SỬA KHÉP MẶT: khép ô cửa truonghoc (CacMat, khe, dung sai) + L1 mép theo mặt tường phía phòng + L2 ô cửa khép phía phòng.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P3" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Opus 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có P1 XONG và P2 XONG. Sai / thiếu thì dừng, báo tôi. Dòng cuối của P3 trong sổ là ĐANG CHẠY / DỪNG thì LÀM TIẾP (mục B "Vào phiên"), không làm lại.
Tôi trả lời các câu của P1: theo đề xuất
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: kết quả, cần tôi chốt, prompt phiên kế tiếp.
```
(Muốn trả lời khác đề xuất của P1 thì thay chữ "theo đề xuất" bằng câu trả lời.)

P4 — kiểm chéo, model theo bảng (bỏ nếu sổ ghi "BỎ P4"):
```text
[P4 · kiểm chéo · model + effort theo bảng chế độ đầu runbook · KHÔNG SỬA MÃ] Mốc VUNG_TRUONGHOC_NHAPHO — KIỂM CHÉO việc của P3 (khép mặt + L1 + L2) + chọn ảnh CỔNG ẢNH 1. Lượt này: KIỂM
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P4" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model khớp CHẾ ĐỘ MODEL (bảng đầu runbook; dòng TRẠNG THÁI); sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có P3 XONG, không hồi quy (lượt KIỂM LẠI: dòng cuối của P3 là "XONG — sửa theo P4" hoặc "XONG — sửa theo cổng ảnh 1"). Sai / thiếu thì dừng, báo tôi. Dòng cuối của P4 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: ĐẠT hay CHẶN, cần tôi chốt, prompt phiên kế tiếp.
```
(Lượt kiểm lại: đổi cuối dòng đầu thành "Lượt này: KIỂM LẠI sau P3 sửa lại".)

P5 — Opus 5.5 · high (P5-L6: medium); mỗi bước một phiên, theo thứ tự bảng mục P5:
```text
[P5 · Opus 5.5 · effort theo bảng chế độ đầu runbook] Mốc VUNG_TRUONGHOC_NHAPHO — SỬA TỪNG LUẬT. Bước: <bước>
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P5" (phần chung + đúng dòng của bước này trong bảng; bước P5-TH đọc thêm mục "P5-TH") và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Opus 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có "CỔNG ẢNH 1 ĐẠT", và dòng cuối của bước đứng ngay TRƯỚC bước này trong bảng mục P5 là XONG không hồi quy (bước đầu bảng: thay bằng dòng cuối của P4 là ĐẠT, hoặc sổ có "BỎ P4"). Sai / thiếu thì dừng, báo tôi. Dòng cuối của bước này là ĐANG CHẠY / DỪNG thì LÀM TIẾP (mục B "Vào phiên"), không làm lại.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: kết quả, mốc đổi, cần tôi chốt, prompt phiên kế tiếp.
```

P6 — review mốc, model theo bảng:
```text
[P6 · review mốc · model + effort theo bảng chế độ đầu runbook · KHÔNG SỬA MÃ] Mốc VUNG_TRUONGHOC_NHAPHO — REVIEW MỐC + SOÁT ẢNH + chọn ảnh CỔNG ẢNH 2. Lượt này: REVIEW MỐC
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P6" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model khớp CHẾ ĐỘ MODEL (bảng đầu runbook; dòng TRẠNG THÁI); sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng cuối của bước CUỐI bảng mục P5 (mặc định P5-TH) là XONG, không hồi quy (lượt KIỂM LẠI: P7 XONG). Sai / thiếu thì dừng, báo tôi. Dòng cuối của P6 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng: ĐẠT hay số CHẶN, cần tôi chốt, prompt phiên kế tiếp.
```
(Sau P7, dán lại prompt này nhưng đổi cuối dòng đầu thành "Lượt này: KIỂM LẠI sau P7".)

P7 — Opus 5.5 · high (chỉ khi P6 có CHẶN, P8 CHƯA ĐẠT, hoặc cổng ảnh 2 CHƯA ĐẠT):
```text
[P7 · Opus 5.5 · effort high] Mốc VUNG_TRUONGHOC_NHAPHO — SỬA CHẶN của review P6, lỗi P8 tìm ra, hoặc chỗ sai người dùng chỉ ở CỔNG ẢNH 2.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P7" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Opus 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng cuối của P6 là "CHẶN n", HOẶC dòng cuối của P8 là "CHƯA ĐẠT", HOẶC dòng cuối về cổng 2 là "CỔNG ẢNH 2 CHƯA ĐẠT". Thiếu cả ba thì dừng, báo tôi. Dòng cuối của P7 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi ≤ 10 dòng + prompt phiên kế tiếp (P6 lượt KIỂM LẠI).
```

P8 — Sonnet 5.5 · medium:
```text
[P8 · Sonnet 5.5 · effort medium] Mốc VUNG_TRUONGHOC_NHAPHO — KIỂM ĐỘC LẬP + ĐÓNG MỐC (chạy lại test, sổ sách, commit, push).
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc mục "B. LUẬT CHUNG", mục "P8" và mục "D" trong 07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md (grep tiêu đề, đọc đúng đoạn) rồi làm đúng theo đó. Không đọc cả TIEN_DO.md; không mở subagent / workflow.
Cổng: model phải là Sonnet 5.5; sổ 12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/SO_PHIEN.md có dòng cuối của P6 là ĐẠT và sau đó dòng "CỔNG ẢNH 2 ĐẠT". Sai / thiếu thì dừng, báo tôi. Dòng cuối của P8 là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo theo mục D, dòng sổ, trả lời tôi: số liệu trước → sau, ảnh, câu cần tôi chốt gom từ mọi phiên.
```

## B. LUẬT CHUNG (mọi phiên P1–P8)
**Việc.** Một mốc, hai nguồn:
- truonghoc: plugin nhận vùng báo cháy SAI trên `07_CAD/04_KIEM_THU/file_cad_test/truonghoc.dxf` (bản kiến trúc gốc một tầng, đã nổ block; KHÔNG sửa
  file này và `truonghoc.dwg` cạnh nó — của người dùng): máy ra 34 vùng 6042,37 m²; bản DWG cũ cùng mặt bằng (khung 6 tầng 2) ra 35 vùng 2209,41 m².
  Điều tra gốc đã xong: `07_CAD/00_QUAN_LY_DU_AN/TRUONGHOC_DXF.md` mục 2–6 + `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/DIEU_TRA_01_12.md`;
  đáp án tham chiếu `truonghoc_01_12/dap_an_tham_chieu_dwg_t2.txt`.
- nhà phố: người dùng vẽ tay vùng mẫu trên `07_CAD/04_KIEM_THU/file_cad_test/nha_pho_da_Ve_vung.dwg` (cùng mặt bằng `nha pho.dwg` và `TESTVUNGBCHAY.dwg`;
  TESTVUNGBCHAY toạ độ khác). Luật đã chốt L1–L8: `07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md` mục "VÙNG MẪU NHÀ PHỐ" (+ mục GIAN PHÒNG ngay trên).
  Bảng mọi ô hai tầng (hộp toạ độ bản nhà phố, mẫu / plugin, lý do, dấu hiệu đọc được, luật, plugin đang làm, cần sửa): `NP/ly_do_vung.md`
  (`NP/` = `12_KET_QUA/VUNG_MAU_NHAPHO/P3_ly_do/`; grep cột Luật, vd `| L3`); ảnh mã ô `NP/o_tang1.png`, `NP/o_lung.png`, lưới 1 m `NP/tang1_luoi.png`,
  `NP/lung_luoi.png`; bằng chứng `07_CAD/01_TRI_THUC_VE/mau/hoc-vung-mau-nha-pho.md`.
- PLUGIN TỰ LÀM (người dùng 02/12: dùng plugin tối đa, hạn chế AI): mỗi luật là ĐIỀU KIỆN plugin đọc được từ bản vẽ (nét, layer, block, chữ, cung cánh,
  bậc, dấu X, cạnh hở, diện tích) trong hàm dùng chung của `PCCC_RAI` / `rai_phong`; không nhờ AI hay spec vẽ hộ, không toạ độ riêng bản vẽ.
Thư mục làm việc của mốc: `12_KET_QUA/NHAN_VUNG_30_11/truonghoc_01_12/` (gọi tắt `TH/`); mỗi phiên ghi vào `TH/<Pn_ten>/` (tên ở mục C). Mọi lệnh và
đường dẫn trong runbook tính từ GỐC repo.

**Vào phiên (mọi phiên, theo thứ tự).**
1. `cd` về gốc repo (thư mục chứa `07_CAD`; cwd mặc định có thể là `07_CAD`).
2. Kiểm model (dòng "powered by" trong system prompt) khớp cổng của prompt (P1, P4, P6 theo bảng CHẾ ĐỘ MODEL). Effort không tự kiểm
   được: phiên điều phối đặt lúc mở (TỰ ĐỘNG) hoặc người dùng chọn trong menu (TAY).
3. Hạn mức: ToolSearch `select:mcp__ccd_session_mgmt__get_usage` rồi gọi; không có công cụ này (VS Code) thì dựa vào thông báo hạn mức / lỗi 429.
4. Sổ phiên: trạng thái một phiên = dòng CUỐI của phiên đó trong sổ. Kiểm cổng theo prompt.
5. Dòng cuối của CHÍNH phiên mình là ĐANG CHẠY hoặc DỪNG ⇒ LÀM TIẾP: đọc `TH/<Pn_ten>/nhat_ky.md` + `bao_cao.md` (nếu có) + `git status`
   + `git diff -- 07_CAD`; diff nằm trong file mã / test / tri thức của mốc là của lượt trước (không phải CAY BAN); không làm lại bước đã ghi xong.
   Không thì: thêm dòng sổ trạng thái ĐANG CHẠY, tạo `TH/<Pn_ten>/nhat_ky.md` (ghi % 5 giờ + % tuần lúc vào).
6. Sau mỗi bước xong: một dòng vào `nhat_ky.md` (giờ, bước, file đã sửa, lệnh test đang chạy + file log). Phiên bị cắt ngang (429, đóng cửa sổ)
   thì lượt sau dựa vào nhật ký này.

**Người dùng đã chốt.** `12_KET_QUA/NHAN_VUNG_30_11/admin_30_11/CHOT_NGUOI_DUNG.md`, chỉ đọc: "NGUYÊN TẮC GIAN PHÒNG" (trong mục 01/12 ~00:10;
một gian phòng phải được bao bởi tường, vách hoặc cửa đi), "QUY TẮC CHẠY", "PHIÊN CHÍNH QUYẾT THEO LUẬT", và mục "02/12" nếu có.
BỎ QUA hai mục "01/12 ~10:20" và "01/12 ~15:20" (lệnh dừng vòng 2 / 3 và phần 4/4 của workflow 3: không áp cho P1–P8). Trong "QUY TẮC CHẠY",
câu "commit chỉ khi TAT CA DAT" và "trả xong=false / NGU CANH" là định dạng workflow: P1–P8 theo runbook này (commit khi không hồi quy so
bước trước; báo cáo mục D).
Nhà phố chốt 02/12 (nguyên văn ở `phong_vung.md` mục VÙNG MẪU NHÀ PHỐ, L1–L8, THẮNG luật cũ trái nó): ô X không thang không vùng; ô X có thang: tầng cao
nhất vùng ôm cả ô X + thang; sảnh trước thang có cửa: không vùng, không gộp; mặt tiền hở + lô gia giặt phơi: ngoài nhà; bếp mở gộp gian phòng, thiết bị
bếp không là WC; vùng rải còn chia ở bậc (đổi cao độ), chữ tên phòng (kề hành lang / mặt tên khác; cả sprinkler) và mọi chỗ gấp khúc hành lang
(U, L, Z, T, chữ thập, O) dù không tường / cửa; riêng chức năng diện tích cộng gộp m² theo gian (L3). Ngưỡng nhánh nhô 1,5 m ở L8 (b) là đề xuất của
Claude, chưa chốt: chỉnh theo ca, ghi vào "Cần người dùng chốt".
Luật nhận dạng: `07_CAD/01_TRI_THUC_VE/nhan_dang/` (`phong_vung.md`, `cua_thang_khu.md`, `tuong_cot.md`): grep, không đọc cả file.

**Mã.** `07_CAD/07_KIEN_TRUC/cad/NhanVung.cs` (4103 dòng; `ThuNet` 345, `CacMat` 2540–3104, `MatChon` 3389 / 3406; `CacMat` rất nhạy), `SanTamCap.cs`,
`MiengPhong.cs` (cùng thư mục); `07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs`; L8 diện tích: `07_CAD/10_TIEN_ICH/cad/TienIch.cs` (`PCCC_DIENTICH`).
Tên hàm theo từng luật: `thiet_ke.md` của P1. File lớn: `grep -n` tên hàm rồi đọc theo đoạn (`sed -n 'a,bp'`).
Gốc mã của mốc: BASE = `26ff9ad` (kiểm 02/12 chiều: các commit sau đó chỉ đổi tài liệu, tri thức, agent). Diff mã của mốc:
`git diff 26ff9ad..HEAD -- 07_CAD ':(exclude)07_CAD/00_QUAN_LY_DU_AN' ':(exclude)07_CAD/19_TINH_TOAN_PCCC'`.

**Máy.** Máy HP (`C:\Users\HP\...`): AutoCAD ở `C:\Program Files\Autodesk\AutoCAD 2021` (mặc định của chay_thu, không cần `ACAD_DIR`), SECURELOAD = 0 sẵn.
Máy ADMIN (`C:\Users\ADMIN\...`): đặt `$env:ACAD_DIR='F:\Autodesk\AutoCAD 2021'` trong CÙNG lệnh PowerShell chạy chay_thu / thu_mcp (công cụ
`xem_01_12/` tự nhận ổ có AutoCAD). KHÔNG đổi registry, SECURELOAD, TRUSTEDPATHS hay thiết lập an ninh nào; NETLOAD bị từ chối ⇒ dừng, báo "SECURELOAD".
Người dùng có thể đang mở AutoCAD (acad.exe), kể cả `nha pho.dwg`, `nha_pho_da_Ve_vung.dwg` (có file `.dwl`): không tắt acad.exe; chỉ đọc bản vẽ
người dùng qua bản chép (chay_thu, `xem_01_12/chay.ps1` tự chép); không chạy `07_CAD\build.bat`, `thu_gui.ps1`, `cai_dat.bat` (chỉ P8, khi AutoCAD
đã tắt; chay_thu tự biên dịch DLL tạm nên không cần build.bat). accoreconsole mồ côi của chính phiên mình thì tắt được.

**Kiểm thử.**
- Cả bộ: `powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\chay_thu.ps1` (≈ 5–15 phút, 309 phép, cuối in "TAT CA DAT" hoặc thoát mã 1)
  và `...\thu_mcp.ps1` (11 phép). Chạy NỀN, ghi log vào `TH/<Pn_ten>/`, đọc bằng grep / Select-String (`DAT`, `LOI`, `BO`, `TAT CA DAT`, thời gian
  bản vẽ thật); không đọc nguyên log. chay_thu biên dịch DLL vào thư mục tạm lúc bắt đầu: sửa `.cs` sau bước đó không ảnh hưởng lần chạy đang chạy.
  Không chạy chồng chay_thu với bộ ảnh hay bản vẽ nặng khác (chay_thu có ngưỡng thời gian).
- "Không hồi quy" = so log của bước XONG ngay trước (P3: baseline P2 `TH/P2_baseline/bao_cao.md`): không thêm LOI / BO nào; mọi kỳ vọng mốc bị đổi
  nằm trong "Mốc đổi" của báo cáo kèm luật. LOI có sẵn ở baseline (vd thời gian dựng phòng khung 6 > 15 s ở máy chậm: KHÔNG sửa ngưỡng) thì không
  tính, nhưng không được làm chậm thêm (báo thời gian trước / sau).
- Mốc bản vẽ thật trong chay_thu (khung 3–7 hoc_bao_chay (khung 4, 5 = Karaoke), Quyết Thắng, TESTVUNGBCHAY, nhà phố gốc, 44 nhà thử; truonghoc
  khi P5-TH thêm) chỉ đổi khi luật giải thích; ghi "trước → sau + luật". Khung 6 hiện: báo cháy 63 vùng 4446,32 m², sprinkler 109 vùng 5994,01 m².
  Nhà phố gốc hiện (ca `nha pho goc`): 21 vùng `2.48,2.5,3.33,7,7.64,8.3,8.96,9.02,9.3,9.4,10.17,11.13,12.48,13.39,15.19,19.18,19.68,21.34,21.34,21.76,26.77`;
  đích = vùng mẫu (`NP/ly_do_vung.md` cột Mẫu / plugin, mục Đếm).
- Ca mới cho luật nhà phố: hình lấy ở `NP/ly_do_vung.md` (hộp toạ độ, nét, layer, block, cung cánh, bậc của đúng ô mã), dựng lại bằng lệnh trong kịch bản
  như các ca E (không mở file người dùng); mỗi luật ca DƯƠNG + ca ÂM; cộng kiểm trên `nha pho.dwg` thật (ca `nha pho goc`: danh sách vùng + `DtTai x y`).
  Kỳ vọng biết trước (grep trong chay_thu.ps1): L1: ca `nha pho goc` 10,17 → 9,84 (hộp X lửng). L5 (a): ca `o X lech truc 6-7` (ô X không thang lửng
  19,68, nay có vùng) đảo thành không vùng. L6: ca `TESTVUNGBCHAY lung` … `sanh thang bo` (sảnh 2,5 m², cửa 900 từ hành lang) thành không vùng, không
  gộp + bỏ 2,5 khỏi danh sách nhà phố gốc; E46 (sảnh 2,2 x 1,2 m ngăn hành lang bằng trụ + khe 0,4 m, KHÔNG cửa cánh; kỳ vọng cũ `sanh_thang_bo=1`,
  12 + 2,64) đổi theo L6: P1 chốt thành ca dương (thêm cửa cánh ⇒ chỉ vùng 12) hay ca âm (giữ hình ⇒ gộp 14,64 theo L3). L7 (c): lô gia giặt phơi lửng
  vốn đã không vùng, chỉ đổi dòng báo thành `bo_lo_gia=`. L8 (a) + (d): P.giặt tầng 1 3,33 → ≈ 3,87 (dải bậc về P.giặt); P.M01 lửng vẫn một vùng 26,77
  (phần không tên gộp mặt có tên). L8 (b): E65, E80, E18, mốc Karaoke 123 tầng 2 (14 vùng, tách lại), nhà thử `12_KET_QUA/NHAN_VUNG_30_11/hinh_phong/`
  (hl_T 28,44 + 12,6 hai vùng): mọi hành lang gấp khúc tách đoạn khi rải.
- Chạy nhanh MỘT bản vẽ (không cả bộ), thư mục `12_KET_QUA/NHAN_VUNG_30_11/xem_01_12/`: `build.ps1 -Out <thư mục> [-Src <thư mục .cs>]`,
  `chay.ps1 -Dll <dll> -Dwg <dwg> -Spec <json> [-Pre <txt>]`, `dump.ps1`, `ve2.py`. Spec trong `xem_01_12/s/` (sinh bởi `lap_spec.py`): khung 3–7 `k3.json`
  … `k7.json` (+ `k6spr.json`; k7 cần `-Pre s/pre_k7.txt`) trên `12_KET_QUA/HOC_BAO_CHAY/cad/hoc_bao_chay.dwg`; nhà phố `np2t.json` trên
  `07_CAD/04_KIEM_THU/file_cad_test/nha pho.dwg`; TESTVUNGBCHAY `tv2t.json`; truonghoc: `truonghoc/truonghoc.dwg` + `truonghoc/th.json`.
  Bộ ảnh mọi bản vẽ mốc: `sh chay_het.sh` rồi `python ve_het.py` (tự build DLL từ cây hiện tại; GHI ĐÈ `xem_01_12/anh/` + `INDEX.md` ⇒ chép ngay
  sang thư mục của phiên). DLL gỡ lỗi (`TH/cong_cu/patch_log.py`) + `flood.py` / `leak.py`: TRUONGHOC_DXF.md mục 5.
- PowerShell: ghi file UTF-8; accoreconsole ghi UTF-16 (đọc bằng `[Text.Encoding]::Unicode`). Git Bash đổi `/s`, `/i` thành đường dẫn: gọi
  accoreconsole qua PowerShell.

**Mã + git.**
- C# 5 (không `$""`, `?.`, `nameof`, `out var`); `NN_*/cad/` chỉ tham chiếu acdbmgd + accoremgd; `.ps1` / `.bat` chỉ chữ ASCII.
- Sửa GỐC trong hàm dùng chung; CẤM vá theo toạ độ hay ngưỡng riêng truonghoc.dxf / nhà phố; ngưỡng mới có chú thích lý do + ghi tri thức, không viết
  cứng trị số quy chuẩn. Mỗi luật mới có ca DƯƠNG + ca ÂM trong chay_thu.
- Chỉ `git add` đúng file của mình (không `-A`, không `.`, không `commit -a`); không commit `12_KET_QUA/` (kể cả DLL / bản gỡ lỗi); không push
  (P8 push; phiên điều phối push khi dừng hạn mức, mục "Hạn mức"); message không dấu: `CAD vung TH-NP <bước>: ...` (vd `CAD vung TH-NP P5-L3: ...`).
- Không đụng (của người dùng / phiên khác): `07_CAD/04_KIEM_THU/file_cad_test/*` (bản vẽ người dùng), `12_KET_QUA/VUNG_MAU_NHAPHO/` (chỉ đọc),
  `07_CAD/00_QUAN_LY_DU_AN/PHIEN_VUNG_MAU_NHAPHO.md`, `11_TIEN_ICH/vscode-usage/*`, `07_CAD/ai_vung_t1*.json`, `08_BANG_TINH/thuy_luc/*.xlsx`,
  `01_TRI_THUC/06_CHONG_KHOI/tcvn-5687-2024-phu-luc-h.md`, `01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn-13456-2022.md`, `07_CAD/19_TINH_TOAN_PCCC/`,
  `07_CAD/.claude/worktrees/`; `TIEN_DO.md`, `LICH_SU.md` (chỉ P8 ghi; lúc duyệt và lúc dừng hạn mức phiên điều phối ghi). Diff ở
  `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md`, `PHAN_VAI_MODEL.md` không phải CAY BAN (P0, P1, P8 sửa). Có diff chưa commit khác trong `07_CAD/` mà
  không phải của mình (xem "Vào phiên" bước 5) ⇒ dừng, báo "CAY BAN".

**Cách làm.**
- Mỗi phiên tự làm, không mở subagent / workflow (kể cả khi ultracode đang bật thường trực; chỉ mở khi prompt có chữ "ultracode" và
  mục của phiên cho phép). Không hỏi người dùng giữa chừng: điểm chưa chắc thì chọn cách đúng nhất theo luật +
  NGUYÊN TẮC GIAN PHÒNG, ghi vào "Cần người dùng chốt".
- PHẢN BIỆN: thấy runbook, thiết kế P1, lời người dùng hay phiên trước dẫn tới kết quả sai thì nói thẳng kèm bằng chứng (toạ độ, log, ảnh).
- Repo nằm trong OneDrive: file vừa ghi có thể bị khoá vài giây ⇒ thử lại (cả sổ phiên khi hai phiên cùng ghi).
- Báo cáo tiếng Việt, ngắn, số liệu cụ thể, đường dẫn ảnh; chưa chạy / chưa đạt thì nói rõ.

**Hạn mức.** Cửa sổ 5 giờ ≥ 98 % hoặc ngữ cảnh tới 40 % cửa sổ mà app chưa tự compact (xem `autoCompactsAtPercent` của `get_usage`: 02/12 máy HP là 97
⇒ app KHÔNG tự compact ở 40 %, phiên tự dừng) ⇒ dừng ở bước gần nhất: commit CHỈ KHI không hồi quy (không thì để nguyên cây), báo cáo + sổ
"DỪNG — hạn mức" / "DỪNG — ngữ cảnh" (dở ở đâu, bước tiếp cụ thể). Chạy TỰ ĐỘNG (dòng TRẠNG THÁI): KHÔNG tự hẹn giờ, kết thúc lượt; phiên điều phối
hẹn giờ rồi nhắn làm tiếp (hạn mức) hoặc mở phiên mới cùng prompt (ngữ cảnh). Chạy TAY: ngữ cảnh < 40 % thì CronCreate MỘT lần, vài phút sau
`resetsAt`, trong CHÍNH phiên này để làm tiếp (QUY TẮC SỐ 1); ngữ cảnh ≥ 40 % thì không hẹn, báo người dùng dán lại đúng prompt vào phiên mới.
NGOẠI LỆ QUY TẮC SỐ 1 cho phiên con P1–P7 (chờ người dùng duyệt, xem TRẠNG THÁI): không ghi TIEN_DO / LICH_SU, không push; trạng thái nằm ở sổ + nhật ký
+ báo cáo (OneDrive đồng bộ). Phiên điều phối giữ QUY TẮC SỐ 1 cho cả chuỗi: chuỗi dừng vì hạn mức (5 giờ ≥ 98 %, tuần ≥ 85 %) ⇒ ghi khối TIEN_DO + mục
LICH_SU CAD, commit đúng file, push (đẩy luôn commit cục bộ của các bước, mỗi commit đã không hồi quy). P8 ghi khi đóng mốc.
Ngân sách tuần (gói Pro tính theo % hạn mức, không theo giá API): ghi % tuần vào sổ ở P2, P3 và mỗi bước P5. Cuối P3 mà tuần ≥ 75 % ⇒ ghi sổ "BỎ P4",
cổng 1 dùng ảnh của P3, prompt kế tiếp là bước P5 đầu bảng; P6 làm luôn phần kiểm của P4 và coi "gộp review vòng 1: KHÔNG". Tuần ≥ 85 % ⇒ xong phiên đang
chạy thì dừng, chờ reset tuần.

## C. Việc từng phiên

### P1 — THIẾT KẾ: duyệt hướng sửa + thiết kế luật (không sửa mã, ≤ 75 phút) — thư mục `TH/P1_thiet_ke/`
Không chạy accoreconsole / test, không sửa mã. Được sửa mục C (P3–P8, gồm bảng P5) của runbook nếu thấy sai / thiếu: ghi "(P1 sửa 02/12: ...)" cạnh chỗ
sửa, soát lại mục A cho khớp (cổng, thư mục, thứ tự bước P5), commit riêng file runbook TRƯỚC khi ghi sổ XONG.
Đọc:
- truonghoc: TRUONGHOC_DXF.md mục 2–6; DIEU_TRA_01_12.md; `dap_an_tham_chieu_dwg_t2.txt`; CHOT_NGUOI_DUNG.md (các mục ở mục B); tri thức grep (khép khe,
  dung sai, chữ T, cửa sổ, hành lang bên, sân trong, ô X, dauXuyen); mã: `CacMat` (`sed -n '2540,3104p' NhanVung.cs`, đọc theo đoạn) + chỗ xử lý khe /
  cửa (`cuaTrong`, `dauXuyen`, bước 1c nối đầu hở, `CuaCham`); 7 ảnh `xem_01_12/truonghoc/anh/`.
- nhà phố: `phong_vung.md` mục GIAN PHÒNG + VÙNG MẪU NHÀ PHỐ (L1–L8) + các mục L8 trỏ tới ("Phòng không vuông vức" (3) (6) (7), "Diện tích phòng");
  `NP/ly_do_vung.md` (cả file) + `NP/o_tang1.png`, `NP/o_lung.png`;
  `mau/hoc-vung-mau-nha-pho.md`; mã: grep tên hàm / dòng log mỗi luật nêu (`TachVachHai`, `PhongThat`, `GopMatNho`, `phong_ten`, `bo_wc_thiet_bi`, `o_x`,
  `HinhBac`, `bo_duoi_lo`, `khoet_thang`, `PhanTangX`, `sanh_thang_bo`, `bo_ram_doc`, `bo_san_trong`, `bo_hanh_lang_ben`; `Rai.cs` hành lang `tim`;
  `PCCC_DIENTICH`), đọc theo đoạn.
LÀM:
1. truonghoc: từng chỗ sai (TRUONGHOC_DXF mục 2, #1–#6) và hướng sửa (a)–(d): đồng ý / sửa lại / bác, lý do từ mã + luật. Chọn MỘT cách cho (a) (độ phủ
   khe tính bằng hợp hộp cửa + nét thẳng hàng, hay coi nét cửa sổ thẳng hàng mặt tường như nét tường) và cho (b) (dung sai chữ T bao nhiêu,
   vì sao không nối nhầm vách hai nét).
2. L1 + L2 chung một thiết kế với (a) / (b): đoạn khép ô cửa nằm trên mặt tường PHÍA PHÒNG (L2); mép vùng dời về mặt tường phía phòng (L1) — làm ở bước
   dựng mặt (`CacMat`) hay hậu xử lý, điều kiện chính xác, giữ khấc thật, cột lồi; ca dương + âm (dòng có L1 / L2 trong `NP/ly_do_vung.md`).
3. Mỗi luật L3–L8: hàm nào, điều kiện chính xác (giả mã ≤ 10 dòng), ca DƯƠNG + ca ÂM (mã ô `NP/ly_do_vung.md` + hình đủ để dựng: hộp, nét, layer,
   block, cung cánh, bậc), kỳ vọng chay_thu đổi (gồm E46: chốt ca dương hay ca âm, mục B "Kiểm thử"), bản vẽ mốc có thể đổi + kỳ vọng. Mỗi bước
   một mục riêng trong `thiet_ke.md` (tiêu đề `## P5-L3` …) để phiên bước đó chỉ đọc mục của mình.
4. Gán từng mục phân loại truonghoc (sân trong, hành lang bên / hành lang tây, lỗ thông tầng X 19 × 32 m, sảnh + thang 140,74, 137,97, dải tây 13,24,
   cầu hành lang tây) vào ĐÚNG MỘT bước (L5 / L6 / L7 … hoặc P5-TH), không làm hai lần.
5. Thứ tự + phụ thuộc các bước P5 (mặc định L3 → L8 → L8B → L4 → L5 → L6 → L7 → TH: L3 dựng GIAN, L8 cắt gian thành vùng rải (bậc, chữ tên) +
   diện tích gộp theo gian, L8B cắt hành lang gấp khúc; L4 sau L3): đổi / gộp thì sửa bảng P5 (hàng xếp đúng thứ tự chạy) + mục A, ghi lý do.
6. Gốc chưa rõ (#4 bảy cầu 2,1 m cắt hành lang tây, #5 sảnh + thang 140,74, #6 137,97, hai nét dọc 9,3 m trong phòng 78,31): giả thuyết xếp
   theo khả năng + cách P3 kiểm (lệnh / log cụ thể).
7. Việc để mốc sau S11 / N1 (nét lam xiên `N_THAY*`, lô gia ngoài kính): thiết kế (a) không được làm khó việc đó.
8. Câu cần người dùng chốt: tối đa 5 (cả hai nguồn), mỗi câu có ĐỀ XUẤT MẶC ĐỊNH (người dùng trả "theo đề xuất" là các bước sau làm theo).
RA: `TH/P1_thiet_ke/thiet_ke.md` (mục D + các phần trên).

### P2 · Sonnet 5.5 · low — BASELINE + ẢNH TRƯỚC (không sửa mã; chạy song song P1 được) — thư mục `TH/P2_baseline/`
1. `git status --short` (chỉ được có các file "không đụng" ở mục B + diff runbook do P1 sửa); ghi HEAD, tên máy, acad.exe có đang chạy không.
2. Chạy nền lần lượt chay_thu.ps1 rồi thu_mcp.ps1 (máy ADMIN: `ACAD_DIR` trong cùng lệnh), log vào `TH/P2_baseline/`.
3. Sau khi hai bộ test xong (không chạy chồng): ảnh TRƯỚC — trong `xem_01_12/` chạy `sh chay_het.sh` rồi `python ve_het.py`, chép `xem_01_12/anh/` +
   `INDEX.md` sang `TH/P2_baseline/anh_truoc/`; truonghoc chạy riêng (`chay.ps1` + `truonghoc/th.json`, `ve2.py`; cách ở TRUONGHOC_DXF.md mục 5), ảnh vào
   cùng thư mục. Ghi bảng: ảnh → bản vẽ, tầng, số vùng, tổng m².
4. Báo cáo: tổng DAT / LOI / BO; tên từng LOI / BO + dòng log; thời gian dựng phòng bản vẽ thật (khung 6 ... s, ngưỡng 15 s); thu_mcp; bảng ảnh;
   % 5 giờ + % tuần lúc xong (ghi cả vào sổ).
Không sửa gì, không commit.

### P3 · Opus 5.5 · high — SỬA KHÉP MẶT: truonghoc + L1 + L2 — thư mục `TH/P3_sua1/`
Vai: `07_CAD/.claude/agents/cad-lap-trinh.md`. Bạn là phiên DUY NHẤT đang sửa mã 07_CAD (P1, P2, P4, P6 không sửa mã), không cần hỏi lại.
Bỏ bước 6 của file vai (build.bat, TIEN_DO, LICH_SU); thêm file mã mới thì ghi vào báo cáo để P8 thêm dòng README.
Đọc trước (một lượt): `TH/P1_thiet_ke/thiet_ke.md` (phần truonghoc + L1 + L2 + câu trả lời người dùng trong prompt), `TH/P2_baseline/bao_cao.md`,
DIEU_TRA_01_12.md mục 1–3, `phong_vung.md` L1 + L2, các dòng có L1 / L2 trong `NP/ly_do_vung.md`, bảng "Sửa gì thì vào đâu" trong `07_CAD/README.md`
(grep tiêu đề), `07_CAD/.claude/skills/tkpccc-cad-console/SKILL.md`, mục "GHI NHỚ KỸ THUẬT" của TIEN_DO.md (grep -n tiêu đề, đọc từ đó tới hết file).
Ảnh soi của lần chạy thử 01/12 ở `TH/sua1/anh/soi/` dùng lại được.
MỤC TIÊU:
- truonghoc: sau `CacMat` (log MAT của DLL gỡ lỗi) MỌI phòng của truonghoc.dxf là MẶT KÍN RIÊNG như bản DWG cũ (toạ độ hệ DXF):
  phòng học 1 [254463,41872,264163,51172], phòng học 2 [264363,41872,274063,51172]; phòng 78,31 [289663,41872,298083,51172] (nay rò ra ngoài nhà);
  phòng 79,98 [242363,41872,250963,51172] TÁCH khỏi lỗ thông tầng X [223163,12772,242163,44772]; hành lang tây [235263..237363 × 59992..99672]
  KHÔNG bị cắt ngang (cầu 2,1 m).
- nhà phố: mọi dòng có L1 / L2 trong `NP/ly_do_vung.md` ra đúng mẫu (vd phòng 21,34 → 21,12 ở hai tầng, hộp X lửng 10,17 → 9,84, khấc 9,30 → 9,85,
  mép cuối hành lang tầng 1 dừng x 14198); 6 vùng đã khớp mẫu không đổi; cột 200 lồi 100 trong tường vẫn trong vùng; cửa đi cắt ngang hành lang vẫn
  tách hai vùng.
Không làm mất khép đúng ở chỗ khác.
HƯỚNG SỬA: theo `thiet_ke.md`. P1 không chọn được một cách cho (a) / (b) thì chọn theo bằng chứng (log, ảnh) và ghi lý do. Được BÁC thiết kế
nếu có bằng chứng tốt hơn (ghi rõ). Bốn ràng buộc:
- (b) dung sai mới chỉ áp cho khe từ ĐẦU NÉT tới thân nét kia (chữ T, góc L); hai nét SONG SONG cách 20–60 mm là bề dày vách, không nối thành mặt.
- (c) chạm `dauXuyen` thì không làm hỏng luật Karaoke ABC 21/11 (hành lang thẳng hàng): xem lại ca Karaoke trong chay_thu.
- (d) gốc bảy cầu hành lang tây: tìm tối đa khoảng 45 phút; không ra thì ghi giả thuyết đã loại + bằng chứng, chuyển P5-TH / người dùng, KHÔNG vá.
- (e) L1 + L2: một cách khép / dời mép cho mọi ô cửa và mọi bản vẽ, không nhánh riêng cho nhà phố.
QUY TRÌNH:
1. Build DLL gỡ lỗi từ cây hiện tại (`TH/cong_cu/patch_log.py` → bản vá trong `TH/P3_sua1/` → `xem_01_12/build.ps1 -Src ... -Out ...`), chạy
   truonghoc + log, thử giả thiết bằng `flood.py` / `leak.py` trước khi sửa C#. Bản gỡ lỗi KHÔNG vào repo.
2. Sửa mã THẬT trong repo (gốc dùng chung).
3. Sau MỖI lần sửa: chạy lại truonghoc (log MAT, ảnh), khung 6 (63 vùng 4446,32 m²) VÀ nhà phố gốc (`s/np2t.json`): khung 6 không đổi nếu không có lý do luật.
4. Ca DƯƠNG + ca ÂM trong chay_thu cho từng luật khép mới và L1, L2 (hình theo `NP/ly_do_vung.md`, mục B "Kiểm thử"); sửa kỳ vọng ca `nha pho goc` theo
   mẫu. Ca âm tối thiểu: khe rộng không cửa, không nét cửa sổ vẫn KHÔNG khép (KOCHAM 17/11, khung 6 lớp học 7,7 m, E41); hai nét song song cách 20–60 mm
   không nối thành mặt.
5. Cuối: chay_thu + thu_mcp không hồi quy so baseline P2; thời gian khung 6 trước / sau; ảnh TRƯỚC / SAU các chỗ sửa (`xem_01_12/ve2.py` hoặc
   `12_KET_QUA/NHAN_VUNG_30_11/sua_khung6/ve.py`) vào `TH/P3_sua1/anh/`; ảnh SAU toàn cảnh mọi bản vẽ mốc (như P2 bước 3) vào `TH/P3_sua1/anh_sau/`;
   ghép ≤ 8 cặp trước (`TH/P2_baseline/anh_truoc/`) / sau chỗ đổi đáng xem vào `TH/P3_sua1/anh_gui/` + `chu_thich.md` (một dòng mỗi ảnh: bản vẽ, tầng,
   đổi gì, luật); tri thức: dưới L1, L2 trong `phong_vung.md` ghi "Mã: <hàm> (ca chay_thu <tên>)", luật khép khe mới vào tri thức như cũ; đọc lại
   CHOT_NGUOI_DUNG.md (các mục ở mục B) rồi commit cục bộ (chỉ file của mình); % tuần vào sổ (luật "BỎ P4" ở mục B).
PHẠM VI: dừng ở "mặt kín đúng + L1 + L2 + không hồi quy + ca âm / dương". Phân loại mặt (sân trong, hành lang bên, lỗ X, sảnh + thang) và L3–L8 là việc
P5: thấy lỗi thì ghi vào "VIỆC CHO PHIÊN SAU", không sửa.
Lượt SỬA LẠI (phiên điều phối nhắn sau P4 "CHẶN n" hoặc "CỔNG ẢNH 1 CHƯA ĐẠT"): chỉ sửa đúng CHẶN (+ NÊN SỬA rõ ràng) trong `TH/P4_kiem1/bao_cao.md`
hoặc chỗ người dùng chỉ trong `TH/cong_anh_1.md`; chạy lại như bước 5 (cập nhật `anh_gui/`); ghi `TH/P3_sua1/sua_lai.md`; sổ "XONG — sửa theo P4" /
"XONG — sửa theo cổng ảnh 1".

### P4 — KIỂM CHÉO + ẢNH CỔNG 1 (không sửa mã, ≤ 40 phút) — thư mục `TH/P4_kiem1/`
Đọc: `thiet_ke.md` (P1, phần truonghoc + L1 + L2), `TH/P3_sua1/bao_cao.md`, diff mã từ BASE tới commit của P3 (lệnh ở mục B; tri thức đọc lướt), ảnh
`TH/P3_sua1/anh/`, `anh_gui/`, baseline P2. Số chay_thu lấy từ LOG của P3 bằng grep, không lấy từ chữ báo cáo.
KIỂM: (1) sửa đúng gốc, không vá theo toạ độ, ngưỡng có lý do; (2) luật mới khớp NGUYÊN TẮC GIAN PHÒNG, L1, L2 và thiết kế P1 (lệch thì lệch đúng hay
sai?); (3) ca ÂM đủ chặn bắt nhầm chưa: nghĩ 3 hình dễ bị bắt nhầm nhất, chay_thu đã có ca tương ứng chưa; (4) mốc đổi có lý do luật;
(5) chay_thu / thu_mcp so baseline; (6) ẢNH: so `TH/P2_baseline/anh_truoc/` với `TH/P3_sua1/anh_sau/` từng bản vẽ mốc: chỗ đổi nào `anh_gui` chưa có,
đổi có theo luật không, nhà phố khớp mẫu chưa; (7) bước P5 cần biết gì.
Không chạy cả bộ test; được chạy nhanh truonghoc / khung 6 / nhà phố bằng `xem_01_12` tối đa 2 lần để xác nhận một nghi vấn. Không sửa mã, không commit.
RA: `TH/P4_kiem1/bao_cao.md`: ĐẠT / CHẶN (P3 sửa lại trước cổng 1) / NÊN SỬA / GHI CHÚ, mỗi mục có bằng chứng + "VIỆC CHO PHIÊN SAU";
`TH/P4_kiem1/anh_gui/` = bộ ảnh cuối cho CỔNG ẢNH 1 (≤ 8 cặp: chép từ P3 + chỗ P3 bỏ sót) + `chu_thich.md`.
Lượt KIỂM LẠI (sau P3 sửa lại): chỉ kiểm chỗ sửa + cập nhật `anh_gui/`; ghi `TH/P4_kiem1/kiem_lai.md`; còn CHẶN ⇒ sổ "CHẶN n — CHỜ NGƯỜI DÙNG".

### P5 · Opus 5.5 · high (P5-L6: medium) — SỬA TỪNG LUẬT, mỗi bước MỘT phiên — thư mục `TH/P5_<bước>/` (vd `TH/P5_L3/`)
Vai: như P3 (phiên DUY NHẤT sửa mã; bỏ bước 6 của file vai). Bước đầu bảng làm trước NÊN SỬA rõ ràng P4 chuyển sang (thấy P4 sai thì phản biện có
bằng chứng).
Đọc: mục `## P5-<bước>` trong `TH/P1_thiet_ke/thiet_ke.md`; luật của bước trong `phong_vung.md` mục VÙNG MẪU NHÀ PHỐ (+ GIAN PHÒNG); các dòng có luật
đó trong `NP/ly_do_vung.md` (grep cột Luật); báo cáo bước XONG ngay trước (số liệu + "VIỆC CHO PHIÊN SAU"); P5-TH đọc thêm mục "P5-TH" dưới.
LÀM:
1. Build DLL từ cây hiện tại; chạy nhà phố gốc (`s/np2t.json`), TESTVUNGBCHAY (`s/tv2t.json`) và bản vẽ mốc bảng ghi ⇒ số + ảnh TRƯỚC chỗ sẽ đổi.
2. Sửa GỐC trong hàm dùng chung theo thiết kế; điều kiện chỉ dùng dấu hiệu đọc được (mục B "Việc"); in dòng log đếm (vd `o_x_khong_thang=N m2=..`).
3. Ca chay_thu DƯƠNG + ÂM dựng theo hình `NP/ly_do_vung.md` (mục B "Kiểm thử"); sửa kỳ vọng các ca bảng ghi, mỗi chỗ ghi "trước → sau (luật)".
4. Sau MỖI lần sửa: chạy lại nhà phố gốc + khung 6 (+ bản vẽ bảng ghi); mốc khác đổi mà luật không giải thích ⇒ sửa lại mã, không đổi kỳ vọng cho qua.
5. Cuối: chay_thu + thu_mcp không hồi quy so bước XONG ngay trước; thời gian khung 6; ảnh trước / sau chỗ đổi vào `TH/P5_<bước>/anh/`; tri thức:
   dưới luật trong `phong_vung.md` ghi "Mã: <hàm> (ca chay_thu <tên>)", đổi cách gọi thì `07_CAD/01_TRI_THUC_VE/TU_VUNG.md` / SKILL `tkpccc-ve-cad`;
   đọc lại CHOT_NGUOI_DUNG.md (các mục ở mục B); commit cục bộ (chỉ file của mình); % tuần vào sổ.
PHẠM VI: chỉ luật của bước (+ mục truonghoc P1 gán cho bước). Lỗi của luật / bước khác: ghi "VIỆC CHO PHIÊN SAU", không sửa.

Hàng xếp đúng thứ tự chạy (cổng prompt P5 dựa vào đây).

| Bước | Luật (`phong_vung.md`) | Ca mẫu (`NP/ly_do_vung.md`) | Kỳ vọng chay_thu biết trước (grep) | Chỗ mã gợi ý (P1 chốt) |
|---|---|---|---|---|
| P5-L3 | L3 gian phòng cho mọi mặt bằng: hai mặt kề không tường / vách / cửa cánh ⇒ một GIAN, gộp trước `PhongThat`, `GopMatNho`, lọc WC; chữ tên không tạo ranh GIAN (ranh vùng rải: L8 (d), làm ngay ở bước này như ngoại lệ gộp) + L4 thiết bị bếp không làm WC (P1 sửa 02/12: gộp P5-L4 vào đây) | dòng có L3, L4 (U1, U5 …) | `nha pho goc`: phòng + dải bếp 15,19 → 20,44; hốc trước thang trái gộp hành lang; P.giặt vẫn tách (`phong_ten` giữ, L8 (d)); dòng `bo_wc_thiet_bi` hết `m2=5.3`; 10 buồng WC vẫn bỏ | `GopGianPhong` mở ra mọi mặt (gọi ngay sau `CacMat`, trước `PhongThat`), cầu có nhãn từ `CacMat`; lọc `bo_wc_thiet_bi` |
| P5-L8 | L8 (a) bậc trong nhà là ranh vùng rải; (d) chữ tên phòng kề hành lang / mặt tên khác là ranh vùng rải (cả sprinkler; phần không tên gộp mặt có tên); (c) `PCCC_DIENTICH` theo gian, cộng gộp mảnh | dòng có L8 | P.giặt 3,33 → ≈ 3,87; P.M01 lửng vẫn 26,77; diện tích gian hành lang tầng 1 ≈ 19,7 | cắt gian sau L3, `phong_ten`; `TienIch.cs` (`PCCC_DIENTICH`) |
| P5-L8B | L8 (b) mọi hành lang gấp khúc (L, U, Z, T, chữ thập, O) tách đoạn thẳng khi rải: cắt ở góc lõm theo mặt tường kéo dài, ô góc / ô giao thuộc đoạn dài nhất; nhánh nhô < 1,5 m gộp đoạn kề (ngưỡng đề xuất, chưa chốt) | âm: hốc trước thang trái tầng 1 | E65, E80, E18; Karaoke 123 tầng 2 (14 vùng, tách lại); nhà thử `hinh_phong` hl_T 28,44 + 12,6 | chỗ gộp hành lang của luật (6) 30/11; `Rai.cs` (`tim` hành lang) |
| P5-L5 | L5 ô X: (a) không thang ⇒ không vùng, (b) có thang ⇒ tầng cao nhất ôm cả ô X + thang, (c) lan can layer cửa là biên; + truonghoc lỗ thông tầng X 19 x 32 m không vùng (P1 gán 02/12) | dòng có L5 | `nha pho goc`: bỏ 2,48 / 19,68 / 9,4, ô X có thang lửng 7 → 9,72; `o X lech truc 6-7` đảo; E24, E31 theo L5 (soát Karaoke T2 61,78 trước) | `o_x`, `HinhBac`, `bo_duoi_lo`, `khoet_thang`, `PhanTangX` |
| P5-L6 | L6 sảnh / buồng đệm trước thang có cửa cánh ⇒ không vùng, không gộp | dòng có L6 | `sanh thang bo` ca TESTVUNGBCHAY lửng; bỏ 2,5 ở `nha pho goc`; E46 theo P1 | `sanh_thang_bo`, `sanh_thang_bo_vun` |
| P5-L7 | L7 ngoài nhà: (a) cạnh hở ≥ 1 m kề tam cấp / sân / ngoài đường bao, (b) tầng trên chồng ≥ 50 % không cửa, (c) lô gia mép ngoài không tường / cửa sổ | dòng có L7 (P9, P20, lô gia) | `nha pho goc`: bỏ 7,64, 11,13; dòng `bo_lo_gia=` | `PhanTangX`, `SanTamCap.cs`, `bo_ram_doc`, `bo_san_trong` |
| P5-TH | truonghoc: mục phân loại P1 gán cho bước này + ca chay_thu truonghoc + sprinkler | — | ca truonghoc mới | mục P5-TH dưới |

#### P5-TH — truonghoc còn lại + ca test truonghoc
Đọc thêm: DIEU_TRA_01_12.md mục 4–5, `dap_an_tham_chieu_dwg_t2.txt`, báo cáo P3.
1. Build DLL từ cây hiện tại, chạy truonghoc (`rai_phong BC_KHOI chi_vung`, `xem_01_12/truonghoc/th.json`), so TỪNG vùng với đáp án tham chiếu
   bằng ảnh phóng đúng chỗ. Đáp án tham chiếu còn lỗi đã biết (dải tây 10,85 / 39,25 = N1 / S11, KHO 8,36 = N4): so trên luật, không chép lỗi cũ.
2. Mục P1 gán cho P5-TH (và mục truonghoc bước L5–L7 chưa giải quyết): tìm gốc rồi sửa gốc — sân trong (dòng `bo_san_trong`; DWG cũ tách sân ~2992 m²;
   mặt 3349 gồm hành lang nam + sân: cần điều kiện gì khi có hành lang nam bao quanh), lỗ thông tầng X 19 × 32 m (603 m², `o_x`, không vùng), hành lang
   tây = hành lang bên (không vùng báo cháy; nét lan can ranh sân y = 54222–54372 không vào tập nét — DIEU_TRA), sảnh + thang + hành lang (mặt 140,74 →
   vùng 135,50; DWG cũ sảnh 77,14 tách khỏi thang), 137,97 (bản vẽ không có tường ngăn thì ĐÚNG là một vùng — ghi, không sửa), dải tây 13,24, và gốc
   bảy cầu nếu P3 chuyển sang. Cái nào theo luật là đúng hoặc chưa chốt: giữ + ghi "Cần người dùng chốt" kèm ảnh.
3. Chạy SPRINKLER trên truonghoc (mã `SPR_DAU_DOWN`, `s` 3,6; đã chốt: sân trong, tam cấp, WC không vùng; hành lang bên + thang hở còn vùng,
   chờ người dùng chốt) và kiểm không sai.
4. Phép kiểm MỚI trong `07_CAD/04_KIEM_THU/chay_thu.ps1` cho truonghoc.dxf theo quy ước các ca bản vẽ thật (file nguồn ở `file_cad_test`,
   gitignore; mở DXF bằng accoreconsole `/i *.dxf` hoặc bản DWG đổi qua `xem_01_12/dxf_sang_dwg.ps1`; thiếu file thì dòng "BO ... khong co"):
   khoá số vùng, tổng m², m² hai phòng học PHẢI có, KHÔNG vùng ≥ 300 m², dòng `bo_san_trong` / `o_x` / `bo_hanh_lang_ben`.
5. Tri thức `07_CAD/01_TRI_THUC_VE/nhan_dang/*.md` cho mọi luật mới / đổi của truonghoc (cả của P3 nếu chưa ghi): nguồn "người dùng 01/12 truonghoc.dxf",
   lý do, ca thử.
6. Cuối: như phần chung bước 5.

### P6 — REVIEW MỐC + SOÁT ẢNH + ẢNH CỔNG 2 (không sửa mã) — thư mục `TH/P6_review/`
Vai: `07_CAD/.claude/agents/cad-review.md` (cách báo CHẶN / NÊN SỬA / GHI CHÚ), nhưng BỎ bước chạy cả bộ chay_thu + thu_mcp của file vai
(P8 chạy độc lập); model + effort theo runbook, không theo frontmatter. Chỉ ghi vào `TH/P6_review/`, không commit, không sửa mã.
PHẠM VI: diff mã của mốc (lệnh ở mục B; commit P3, P5-*, P7). Dòng TRẠNG THÁI đầu file có đúng chuỗi "gộp review vòng 1: CÓ" và sổ không có
"BỎ P4" ⇒ thêm `git diff ec84bd0..26ff9ad -- 07_CAD ':(exclude)07_CAD/00_QUAN_LY_DU_AN' ':(exclude)07_CAD/19_TINH_TOAN_PCCC'` (sửa 1/4–4/4:
`09bbbef`, `8cc87c7`, `5793370`, `26ff9ad`; báo cáo `12_KET_QUA/NHAN_VUNG_30_11/sua|sua_hanh_lang|sua_khung7|sua_khung6/bao_cao.md`; review +
soát ảnh trước đó: `review/bao_cao.md`, `soat/bao_cao.md`). Không thấy đúng chuỗi đó ⇒ coi là KHÔNG, ghi vào báo cáo. Sổ có "BỎ P4" ⇒ làm
luôn các mục kiểm của P4 cho phần P3.
Đọc: báo cáo P3, P4, mọi bước P5 (+ P7); baseline P2; `thiet_ke.md` (P1).
KIỂM (theo thứ tự):
1. Số chay_thu / thu_mcp lấy từ LOG của bước sửa mã cuối (P5 cuối / P7) bằng grep (`DAT|LOI|BO|TAT CA DAT|giay`), không lấy từ chữ báo cáo. Đọc
   `git diff 26ff9ad..HEAD -- 07_CAD/04_KIEM_THU/chay_thu.ps1`: mọi kỳ vọng mốc bị đổi (khung 3–7, Karaoke, Quyết Thắng, nhà phố, 44 nhà thử,
   TESTVUNGBCHAY, truonghoc) phải có luật giải thích ⇒ BẢNG MỐC ĐỔI bắt buộc.
2. Chạy độc lập: bộ ảnh mọi bản vẽ mốc MỘT lần (`sh chay_het.sh` + `python ve_het.py`, chép `anh/` sang `TH/P6_review/anh_sau/`) + truonghoc (báo cháy
   `BC_KHOI chi_vung` + sprinkler); thêm tối đa 2 lần chạy nhanh bằng `xem_01_12` để xác nhận nghi vấn.
3. Soi mã: toạ độ / ngưỡng viết cứng riêng truonghoc hay nhà phố (CẤM); mỗi luật L1–L8 chỉ dùng dấu hiệu đọc được; ngưỡng mới có chú thích lý do;
   C# 5; ngoại lệ; hiệu năng (thời gian khung 6 P2 → cuối); ca âm + dương; tri thức khớp mã.
4. PHÁ luật mới: dựng tối đa 5 ca nhỏ (spec / script trong `TH/P6_review/`) cố ý để luật BẮT NHẦM hoặc BỎ SÓT: khép khe / dung sai (phòng rộng nối nhau
   qua ô mở có nét lạ thẳng hàng; hai phòng cách vách mỏng 30–60 mm; khe không cửa 4 m giữa hai tường), L3 (hai phòng nối qua lối không cửa nhưng có
   lan can / vách lửng), L5 (3 nét song song trong ô X không phải thang), L7 (phòng có cửa sổ kề sân); báo ca nào sai.
5. SOÁT ẢNH (thay phiên soát ảnh riêng, theo CÁCH LÀM 01/12): mọi vùng truonghoc ở bước 2 so luật + NGUYÊN TẮC GIAN PHÒNG + đáp án tham chiếu; nhà phố
   từng ô so mẫu (`NP/ly_do_vung.md` cột Mẫu); mọi bản vẽ mốc trước (`TH/P2_baseline/anh_truoc/`) / sau (`anh_sau/`). Bảng SAI LUẬT riêng.
RA: `TH/P6_review/bao_cao.md`: kết luận ĐẠT / CHƯA ĐẠT; CHẶN / NÊN SỬA / GHI CHÚ, mỗi mục có bằng chứng (file:dòng hoặc ca chạy); bảng mốc đổi;
bảng SAI LUẬT; số truonghoc + nhà phố chạy độc lập; `TH/P6_review/anh_gui/` = bộ ảnh CỔNG ẢNH 2 (≤ 12 cặp trước / sau; mỗi bản vẽ mốc có đổi ít nhất
một ảnh toàn cảnh + chỗ đổi lớn) + `chu_thich.md` (một dòng mỗi ảnh: bản vẽ, tầng, đổi gì, luật). Dòng sổ: "ĐẠT" hoặc "CHẶN n".
Lượt KIỂM LẠI (sau P7): chỉ kiểm các CHẶN / lỗi P7 đã sửa + chạy lại truonghoc / khung 6 / nhà phố; cập nhật `anh_gui/` chỗ P7 đổi; ghi
`TH/P6_review/kiem_lai.md`. Vẫn còn CHẶN ⇒ KHÔNG mở P7 lần hai: sổ "CHẶN n — CHỜ NGƯỜI DÙNG", liệt kê CHẶN + đề xuất (sửa tiếp / chấp nhận / lùi
commit), người dùng quyết.

### P7 · Opus 5.5 · high — SỬA CHẶN CỦA P6 / LỖI CỦA P8 / CỔNG ẢNH 2 — thư mục `TH/P7_sua_chan/`
Vai: như P3 (phiên DUY NHẤT sửa mã; bỏ bước 6 của file vai). Nguồn lỗi: dòng cuối của P6 là "CHẶN n" ⇒ đọc `TH/P6_review/bao_cao.md` (CHẶN,
NÊN SỬA, GHI CHÚ); dòng cuối của P8 là "CHƯA ĐẠT" ⇒ đọc `TH/P8_dong/bao_cao.md`, chỉ sửa LOI / BO P8 nêu; "CỔNG ẢNH 2 CHƯA ĐẠT" ⇒ đọc
`TH/cong_anh_2.md` (lời người dùng nguyên văn), chỉ sửa đúng chỗ đó. Đọc thêm báo cáo bước P5 liên quan.
Sửa đúng gốc từng lỗi; NÊN SỬA làm nếu rõ và an toàn; cập nhật ca chay_thu + tri thức nếu đổi luật; không làm lại phần đã đúng, không đổi chỗ
nguồn lỗi không nêu. Cuối: như P3 bước 5 (thư mục `TH/P7_sua_chan/`, ảnh chỗ đổi); prompt kế tiếp: P6 lượt KIỂM LẠI.

### P8 · Sonnet 5.5 · medium — KIỂM ĐỘC LẬP + ĐÓNG MỐC — thư mục `TH/P8_dong/`
1. `git status`, `git log --oneline 26ff9ad..HEAD`: đủ commit của P3, mọi bước P5 (P7); cây không có diff lạ.
2. Chạy nền chay_thu + thu_mcp; so baseline P2 và số của bước sửa mã cuối. Rồi ở gốc repo: `npm test` và
   `python -m pytest 06_THAM_DINH_PDF/test .claude/skills 10_DRIVE/test -q` (lỗi có sẵn từ trước thì ghi rõ, không sửa).
   Có LOI / BO mới ⇒ DỪNG: báo cáo liệt kê lỗi, sổ "CHƯA ĐẠT", báo người dùng dán prompt P7; không ghi sổ sách, không push.
3. Ảnh: dùng `TH/P6_review/anh_gui/` (đã qua cổng 2), không chạy lại bộ xem.
4. Không có acad.exe đang chạy: `07_CAD\build.bat` (máy ADMIN: `ACAD_DIR`) rồi `07_CAD\04_KIEM_THU\thu_gui.ps1`; AutoCAD còn mở thì ghi
   "chưa build.bat / thu_gui (AutoCAD đang mở)".
5. Sổ sách, đọc ít: `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md` thêm mục MỚI ngay SAU khối tiêu đề (đọc 60 dòng đầu; chèn trước mục `## ` đầu tiên;
   ≤ 15 dòng: kết quả, số liệu, cần chốt, việc tiếp) và sửa dòng trỏ "tiếp tục sửa báo cháy" trong khối tiêu đề về trạng thái sau mốc;
   `LICH_SU.md` thêm mục ở CUỐI (đọc 40 dòng cuối); `TRUONGHOC_DXF.md` cập nhật mục 0 + 6; `phong_vung.md` mục VÙNG MẪU NHÀ PHỐ: câu "CHƯA CÓ MÃ
   (mốc sửa sau …)" đổi thành "CÓ MÃ: mốc VUNG_TRUONGHOC_NHAPHO (<commit đầu>..<commit cuối>)"; dòng TRẠNG THÁI đầu runbook này; sổ phiên.
   Thêm dòng README cho file mã mới nếu báo cáo P3 / P5 / P7 có nêu.
6. Commit đúng file (không `-A`), push (`git push`; lỗi đăng nhập thì báo người dùng chạy trong tab Terminal).
7. Trả lời người dùng: số liệu trước → sau, ảnh (`TH/P6_review/anh_gui/`), câu cần chốt gom từ mọi báo cáo; máy ADMIN thì nhắc trả SECURELOAD về "1".

## D. MẪU báo cáo, nhật ký, dòng sổ
Báo cáo `TH/<Pn_ten>/bao_cao.md`:
```text
# Pn <tên việc> — XONG | CHƯA XONG | DỪNG (<lý do>)
- Model · effort · máy · giờ bắt đầu → xong · % 5 giờ / % tuần lúc xong:
- Commit: <hash ngắn, hoặc "không">
- Bảng mục (P3, P5, P7): mục (a)–(e) / #1–#6 / luật Lx / CHẶN → đã sửa (file:dòng, phép kiểm) | bác + lý do | chờ người dùng
- Đã làm khác: (gạch đầu dòng)
- Số liệu: chay_thu <DAT / LOI / BO, LOI nào, file log>; thu_mcp <...>; truonghoc <số vùng, tổng m², tiêu chí đạt / chưa>; nhà phố gốc <danh sách vùng>; khung 6 <...>; thời gian khung 6 <...>
- Mốc đổi: <ca: trước → sau (luật)>
- Ảnh: <đường dẫn + 1 câu>
- Cần người dùng chốt: (mỗi câu có đề xuất mặc định)
- Chưa kiểm / rủi ro:
- VIỆC CHO PHIÊN SAU: (làm gì, đọc gì, tránh gì — cụ thể)
```
Nhật ký `TH/<Pn_ten>/nhat_ky.md`: mỗi bước xong một dòng `hh:mm | bước | file đã sửa | lệnh test đang chạy + file log`.
Dòng sổ: `| Pn | model · effort | máy | dd/mm hh:mm → hh:mm | trạng thái | commit | TH/<Pn_ten>/ | kế tiếp |` (bước P5 ghi đúng tên, vd `P5-L3`).
Trạng thái dùng đúng các chữ: ĐANG CHẠY, DỪNG, XONG, XONG không hồi quy (chay_thu a DAT / b LOI / c BO), XONG — sửa theo P4, XONG — sửa theo cổng ảnh 1,
BỎ P4, ĐẠT, CHẶN n, CHẶN n — CHỜ NGƯỜI DÙNG, CHƯA ĐẠT, CỔNG ẢNH n ĐẠT, CỔNG ẢNH n CHƯA ĐẠT; kèm % tuần ở P2, P3, mỗi bước P5.
