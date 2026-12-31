# Mẫu runbook (phiên điều phối điền; chỉ giữ phần việc cần)

Chép khung dưới vào `PHIEN_<MOC>.md`, thay `<…>`. Phần chung KHÔNG chép: trỏ `.claude/skills/tkpccc-chia-phien/luat_phien_con.md`.
Runbook đủ cho cấp 3 (tham khảo cách viết cổng, phạm vi, tiêu chí đạt, việc khi duyệt): `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md`.

````text
# <Mốc> — runbook các phiên (lập <dd/mm/yyyy>, máy <HP | ADMIN>)

**TRẠNG THÁI: ĐÃ DUYỆT <dd/mm hh:mm> (prompt người dùng). CHẾ ĐỘ MODEL: OPUS (mặc định từ 22/12). CÁCH CHẠY: TỰ ĐỘNG.**
Luật chung mọi phiên con: `.claude/skills/tkpccc-chia-phien/luat_phien_con.md` (runbook này thắng khi khác).
Sổ: `12_KET_QUA/<mốc>/SO_PHIEN.md`. Thư mục mốc: `12_KET_QUA/<mốc>/` (mỗi bước `P<n>_<tên>/`).
Thứ tự: P1 <…> → P2 <…> → …; cổng người dùng: <sau bước nào, hỏi gì>.

| Phiên | Chế độ FABLE | Chế độ OPUS |        ← chỉ khi chuỗi có bước Fable
|---|---|---|
| P<n> <tên> | Fable 5.2 · <effort> | Opus 5.6 · max |

## A. Prompt từng phiên
P<n> — <model> · <effort>:
```text
[P<n> · <model> · effort <effort>] Mốc <mốc> — <việc của bước>.
Gốc repo = thư mục chứa 07_CAD (cd về đó trước mọi lệnh). Đọc .claude/skills/tkpccc-chia-phien/luat_phien_con.md, rồi mục "B" và "P<n>" trong <đường dẫn runbook> (grep tiêu đề, đọc đúng đoạn) và làm đúng. Không đọc cả TIEN_DO.md; không mở subagent / workflow<; riêng bước thiết kế, kiểm chéo, review: "ultracode: được mở workflow chỉ đọc, mỗi lúc một accoreconsole">.
Cổng: model phải là <model>; sổ 12_KET_QUA/<mốc>/SO_PHIEN.md có <bước trước> XONG<, người dùng đã duyệt …>. Sai / thiếu thì dừng, báo. Dòng cuối của P<n> là ĐANG CHẠY / DỪNG thì LÀM TIẾP.
Cuối phiên: báo cáo + dòng sổ theo mẫu; trả lời ≤ 10 dòng, dòng đầu là chữ trạng thái.
```

## B. Riêng của mốc
**Việc.** <mô tả; file vào; file của người dùng KHÔNG sửa>.
**Được sửa.** <file / thư mục>. **Không đụng.** <file của phiên khác, việc dở khác trong `git status`>.
**Máy.** <khác biệt máy nếu có>.
**Kiểm thử / tiêu chí đạt.** <lệnh, baseline, số cần đạt>.

## C. Việc từng phiên
### P<n> · <model · effort> — <TÊN> (≤ <thời lượng>) — thư mục `P<n>_<tên>/`
PHẠM VI: <…>. Làm: 1. <…> 2. <…>. Đạt khi: <…>. Ghi sổ: <chữ trạng thái>.
````

## Chuỗi mẫu cấp 1 — dùng plugin (vd phân vùng + rải thiết bị báo cháy một tầng)
Phiên điều phối: Opus 5.6 · high. Điều kiện: AutoCAD mở đúng bản vẽ, plugin đã nạp, MCP `cad` nối được (`cad_tt` trả ok).

| Bước | Model · effort | Vai | Việc | Cổng |
|---|---|---|---|---|
| P1 nhận vùng | Sonnet 5.6 · low | `cad-ve` | plugin bước 1 qua MCP `cad`: nhận vùng, vẽ `PCCC_VUNG`, chụp ảnh, liệt kê vùng + chỗ nghi | — |
| Người dùng | — | — | xem ảnh / AutoCAD, sửa tay vùng sai, trả lời "vùng đạt" | cổng người dùng |
| P2 thiết kế | Opus 5.6 · high | `cad-thiet-ke` | chia zone, loại đầu báo theo công năng phòng, khoảng cách theo `07_CAD/02_LUAT_VE/LUAT.md`, nút ấn + chuông, spec cả tầng | P1 XONG + vùng đạt |
| P3 vẽ | Sonnet 5.6 · low | `cad-ve` | chạy spec qua `cad_chay`, sửa lỗi cú pháp nhỏ, báo số đếm | P2 XONG |
| P4 soát | Sonnet 5.6 · medium | `cad-kiem` | đếm, vùng hở, zone, đối chiếu luật, ảnh gửi người dùng | P3 XONG |

Người dùng không sửa bản vẽ khi P1 / P3 đang vẽ. Vùng sai do plugin (không do bản vẽ): người dùng sửa tay để dự án chạy tiếp; phiên điều phối
đề nghị một mốc cấp 3 sửa plugin (thẻ đề xuất, không tự mở).

## Chuỗi mẫu cấp 2 — sửa / thêm tính năng mã vừa (không đụng lõi nhận dạng)
Phiên điều phối: Opus 5.6 · max (người dùng dặn 22/12, thay Fable 5.2).

| Bước | Model · effort | Vai | Việc | Cổng |
|---|---|---|---|---|
| P1 code | Opus 5.6 · high | `cad-lap-trinh` (phiên duy nhất, tự chạy test) | sửa gốc + ca test dương / âm, chạy bộ test | — |
| P2 kiểm chéo | Opus 5.6 · max | chỉ đọc | báo cáo + diff + ảnh, ≤ 2 lần chạy nhanh; ĐẠT / CHẶN n | P1 XONG không hồi quy |
| P1 lượt 2 → P2 kiểm lại | như trên | | chỉ khi CHẶN, tối đa một lượt (nhắn lại phiên P1, hoặc phiên mới cùng vai nếu P1 tới 350k token ngữ cảnh); còn CHẶN thì người dùng quyết | P2 CHẶN n |
| P3 đóng mốc | Sonnet 5.6 · medium | `tkpccc-xong-dau-muc` | đọc log test cuối của P1 (mã không đổi thì không chạy lại), TIEN_DO / LICH_SU, commit, push | P2 ĐẠT |

## Cấp 3 — sửa lõi / luật nhận dạng
Theo `07_CAD/00_QUAN_LY_DU_AN/PHIEN_TRUONGHOC.md`: P1 thiết kế ∥ P2 baseline → P3 sửa → P4 kiểm chéo → P5 sửa → P6 review mốc → (P7 sửa CHẶN →
P6 kiểm lại) → P8 đóng mốc. Phiên điều phối: Opus 5.6 · max (người dùng dặn 22/12, thay Fable 5.2).
