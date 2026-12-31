---
name: tkpccc-chia-phien
description: Chia một việc nhiều bước của TKPCCC thành các phiên con đúng model + effort và TỰ mở từng phiên — người dùng chỉ gõ MỘT prompt; phiên nhận prompt làm phiên điều phối (xếp cấp việc, lập runbook + sổ phiên, mở phiên con, đọc sổ, mở bước kế, chỉ hỏi người dùng ở cổng bắt buộc). Dùng khi người dùng giao việc nhiều bước và nói "chạy tự động", "tự chia phiên", "tự mở phiên", "/tkpccc-chia-phien"; khi hỏi "<mốc> tới đâu rồi"; khi nói "fable thay bằng opus" / "dùng lại fable"; hoặc gõ "tiếp" trong phiên điều phối đang đứng.
---

# Chia phiên tự động: một prompt, phiên điều phối mở từng phiên con

Người dùng duyệt 02/12/2026. Luật gốc ở MỘT chỗ, không chép lại đây: `07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md` mục 5 (cấp việc 0–4, chuỗi
phiên theo cấp), mục 6 (chạy TỰ ĐỘNG: model phiên điều phối, 9 bước, cổng người dùng, hạn mức và giới hạn app), mục 2 (vai + model).
Grep tiêu đề, đọc đúng 3 mục đó rồi làm.

Skill này KHÔNG đặt `model` / `effort` ở frontmatter: phiên điều phối phải bằng hoặc cao hơn mọi phiên con (app không cho mở phiên con cao
hơn), người dùng chọn trong menu theo việc (bảng mục 6); model của skill sẽ ghi đè cả lượt.

## File của skill
- `luat_phien_con.md`: luật chung MỌI phiên con (vào phiên, cách làm, git, hạn mức, mẫu sổ / nhật ký / báo cáo). Runbook mới trỏ tới, không chép.
- `mau_runbook.md`: khung runbook mới + chuỗi mẫu cấp 1 (dùng plugin) và cấp 2 (sửa mã vừa). Cấp 3: theo `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md`.

## Người dùng nói → làm
| Người dùng nói | Làm |
|---|---|
| Việc mới (kèm "chạy tự động" hoặc gọi skill) | mục 6 từ bước 1. Thiếu số liệu đầu vào bắt buộc (file, tầng, công năng…) thì hỏi MỘT lần trước khi mở phiên |
| "<mốc> tới đâu rồi" | đọc sổ của mốc (dòng cuối mỗi bước) + `12_KET_QUA/<mốc>/dieu_phoi.md`; báo ≤ 10 dòng; không mở phiên |
| "tiếp" | đọc sổ: phiên con đang chạy thì chờ; DỪNG thì nhắn làm tiếp; bước kế chưa mở thì mở |
| "fable thay bằng opus" / "dùng lại fable" | sửa CHẾ ĐỘ MODEL ở dòng TRẠNG THÁI runbook, commit runbook; phiên Fable đang chạy: nhắn xong bước hiện tại rồi dừng, mở lại bước đó bằng model mới; mức phiên điều phối thiếu thì báo người dùng đổi trong menu |
| "chạy tay" | lập runbook + sổ, in prompt phiên đầu, không mở phiên |

## Chỗ đặt
- Runbook: việc CAD `07_CAD/00_QUAN_LY_DU_AN/PHIEN_<MOC>.md`; việc khác `00_QUAN_LY_DU_AN/PHIEN_<MOC>.md`. Commit runbook trước khi mở phiên con.
- Thư mục mốc (không commit): sổ `12_KET_QUA/<mốc>/SO_PHIEN.md`, nhật ký điều phối `12_KET_QUA/<mốc>/dieu_phoi.md`, mỗi bước một thư mục
  `12_KET_QUA/<mốc>/P<n>_<tên>/` (nhật ký, báo cáo, log, ảnh).
- Nhật ký điều phối: mỗi lần mở / nhắn lại phiên con một dòng `hh:mm | bước | id phiên | model · effort | mở / nhắn lại | ghi chú`; phiên điều phối
  mới (khi phiên cũ tới 350k token ngữ cảnh) đọc nó + sổ để làm tiếp.
- Tên `<MOC>`: chữ in không dấu, ngắn, nói rõ việc + bản vẽ (vd `RAI_BC_T2_NHAPHO`).

## Việc ngoài CAD
Thẩm định, khảo sát, bảng đối chiếu…: phiên con làm đúng skill của module (`tkpccc-tham-dinh`, `tkpccc-khao-sat-tu-van`…); agent của module giữ
model ở frontmatter. Runbook chỉ thêm cấp, model theo vai, sổ và luật hạn mức. Đa số việc này là cấp 0–1.

## Không làm
- Không thay phiên con bằng subagent / workflow (trừ cấp 4, mục 5, và trừ bước runbook ghi ultracode); không tự làm phần việc của phiên con; không đọc mã, log, ảnh của phiên con.
- Không lách luật app: lượt do giờ hẹn đánh thức không mở phiên mới (mục 6 "Hạn mức"); không mở sẵn phiên chờ để né luật đó.
- Không đọc cả `TIEN_DO.md` (chỉ khối đầu).
