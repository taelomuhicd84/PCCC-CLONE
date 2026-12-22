# Phân vai model + chia phiên cho việc CAD — người dùng duyệt 02/12/2026

**CẬP NHẬT 22/12/2026 (người dùng dặn: "Tôi chuyển đổi toàn bộ khâu nào liên quan fable 5.2 thì đổi sang opus 5.6 effort max ultracode nha"; THẮNG mọi chỗ còn ghi
Fable trong file này và trong runbook cũ).** CHẾ ĐỘ OPUS là mặc định: điều phối việc sửa mã, thiết kế luật, kiểm chéo, review mốc (`cad-review`) chạy Opus 5.6 · max,
kiểu ultracode (Workflow nhiều agent song song + bước bác bỏ; `accoreconsole` vẫn một tiến trình một lúc). Không chờ hạn mức "Weekly · Fable" nữa. Chỉ dùng Fable khi
người dùng nói "dùng lại fable".

Model + effort của từng agent: nguồn duy nhất vẫn là frontmatter `07_CAD/.claude/agents/*.md`. File này ghi CÁCH CHIA PHIÊN và lý do;
mục 3 đã áp 02/12. Đóng gói: skill `tkpccc-chia-phien` (`.claude/skills/tkpccc-chia-phien/`: luật chung phiên con, mẫu runbook). Runbook của mốc đang làm: `PHIEN_TRUONGHOC.md` (cùng thư mục).

## 1. Đánh giá cách "Fable effort max lập plan + điều phối → phiên Opus code → về lại Fable (giảm effort) kiểm chéo"
Đúng ở ý chính, nên dùng:
- Chia vai lập kế hoạch / viết mã / kiểm: model mạnh nhất cho phần ít token mà quyết định nhiều (thiết kế luật, phán đoán khi kiểm),
  model rẻ hơn cho phần tốn token (sửa mã, chạy test: một lượt sửa ở dự án này 29–40 phút, 86–275 lần gọi công cụ — TIEN_DO 01/12).
  Giá API mỗi triệu token (tài liệu Claude API, bản 03/11/2026): Fable 5.2 $8 / $40, Opus 5.5 $4 / $20, Sonnet 5.5 $2 / $10. Chỉ để so
  tương đối: gói Pro tính theo % hạn mức, Fable tiêu hao nhanh hơn Opus.
- Mỗi việc code một phiên MỚI, ngữ cảnh sạch (tránh vượt 350k token như các workflow trước).
- Người kiểm khác model người viết: ít bỏ sót cùng một kiểu lỗi.

Phải sửa 4 chỗ cho dự án này:
1. Không dùng effort max cho Fable. Hướng dẫn của Anthropic cho Fable 5.2 (cùng tài liệu trên): bắt đầu ở high; trên high lợi không đều;
   max chỉ để đo trần khả năng. Dùng high; xhigh chỉ khi muốn chắc hơn cho một bước thiết kế khó nhất (luật lõi `CacMat`).
2. Không "quay lại" một phiên Fable dài. Phiên Opus chạy 30–60 phút, bộ đệm prompt giữ tối đa 1 giờ, nên lượt Fable kế tiếp thường phải
   nạp lại cả hội thoại với giá Fable, và hội thoại dài thêm mỗi vòng. Dự án đã gặp: 12/11 02:35 một lượt gọi tốn 36 % cửa sổ 5 giờ
   + 14 % "Weekly · Fable" vì nạp lại ngữ cảnh 580 nghìn token (LICH_SU). Thay bằng: trạng thái nằm trên FILE (runbook + sổ phiên +
   `bao_cao.md` mỗi phiên); mỗi lần cần Fable thì mở phiên Fable MỚI, chỉ đọc báo cáo + diff + ảnh.
3. Không hạ effort ở khâu kiểm cuối. Ở dự án này khâu khó nhất là KIỂM: luật khép khe / dung sai trong `CacMat` (NhanVung.cs 4103 dòng)
   sửa đúng bản vẽ này dễ làm sai bản vẽ khác mà test vẫn qua. Review max trước tìm ra 2 CHẶN + 6 NÊN SỬA (`review/bao_cao.md`), soát ảnh
   11 SAI LUẬT S1–S11 (TIEN_DO 01/12, `soat/bao_cao.md`).
   Nên: kiểm chéo NHẸ sau mỗi phiên code (Fable medium, chỉ đọc: đúng ý "giảm effort") + MỘT review mốc (Fable high, có phá luật).
   Việc kiểm máy móc (chạy lại chay_thu / thu_mcp, so số) giao Sonnet, không tốn Fable.
4. Kế hoạch mốc truonghoc ĐÃ có (điều tra gốc, hướng sửa (a)–(d), tiêu chí đạt trong `TRUONGHOC_DXF.md`): bước Fable đầu chỉ duyệt
   + chốt thiết kế luật, không lập lại từ đầu.

Gói hiện tại (02/12, máy HP): Pro; `get_usage` chỉ có "5 giờ" và "tuần · mọi model" (tài khoản cũ có riêng "Weekly · Fable", từng chạm 92 %
ngày 11/11). Kiểm menu model có Fable 5.2 không; không có thì dùng chế độ OPUS (mục 2): thiết kế = Opus 5.5 xhigh, kiểm chéo = Opus 5.5 high,
review mốc = Opus 5.5 max (luật 12/11). Gói Pro hạn mức nhỏ: mở phiên Opus sửa mã ngay sau giờ reset cửa sổ 5 giờ; một phiên sửa có thể
vượt một cửa sổ (runbook xử lý bằng DỪNG + làm tiếp); ngân sách tuần: bỏ kiểm chéo nhẹ khi tuần ≥ 75 %, dừng khi ≥ 85 % (luật ở runbook).
Kiểm chứng 02/12: runbook đã thử bằng 2 agent đọc lạnh (Sonnet đóng vai phiên P3, Opus phản biện); đã sửa 3 CHẶN + các NÊN SỬA họ nêu.

## 2. Bảng phân vai (dự án 07_CAD)
| # | Việc | Phiên / agent | Model · effort | Vì sao |
|---|---|---|---|---|
| 1 | Phiên điều phối = prompt duy nhất của người dùng: xếp cấp, lập runbook + sổ, tự mở từng phiên con, đọc sổ, mở bước kế (mục 6); cấp 0 làm luôn | phiên điều phối (mở suốt chuỗi; chỉ đọc sổ + tóm tắt báo cáo) | bằng hoặc cao hơn mọi phiên con: việc dùng plugin Opus 5.5 · high; việc sửa mã Opus 5.6 · max | app chỉ cho mở phiên con có model + effort ≤ phiên mở nó; Sonnet dễ xếp sai cấp |
| 2 | Thiết kế luật nhận dạng / thuật toán trước khi code (giả mã, ca dương + âm, câu hỏi người dùng) | phiên thiết kế | Opus 5.6 · max | sai ở đây mất 1–2 phiên Opus |
| 3 | Điều tra gốc lỗi (DLL gỡ lỗi, log, raster), sửa mã C#, thêm ca chay_thu | `cad-lap-trinh` | Opus 5.5 · high (medium nếu sửa nhỏ) | nhiều lần gọi công cụ; Opus rẻ bằng nửa Fable |
| 4 | Kiểm chéo nhẹ sau mỗi phiên code (đọc báo cáo + diff + ảnh, tối đa 2 lần chạy nhanh) | phiên kiểm chéo | Opus 5.6 · max | cùng model người viết: phải là agent mới, tự đọc mã trước khi đọc báo cáo |
| 5 | Review mốc: phán đoán luật, soi mã, phá luật tối đa 3 ca | `cad-review` | Opus 5.6 · max | khâu khó nhất của dự án |
| 6 | Đo baseline, chạy lại chay_thu + thu_mcp độc lập, dựng lại bộ ảnh xem, build.bat, thu_gui | phiên kiểm máy | Sonnet 5.5 · low | máy móc, chạy lâu, ít suy luận |
| 7 | Ghi TIEN_DO / LICH_SU / sổ phiên, commit, push (`tkpccc-xong-dau-muc`) | phiên đóng mốc | Sonnet 5.5 · medium | cần đúng số, không cần suy luận sâu |
| 8 | Soát ảnh nhận diện theo luật | phiên soát ảnh (mốc nhỏ: gộp vào review mốc) | Opus 5.5 · high | đọc nhiều ảnh + luật |
| 9 | Lập spec bản vẽ dự án thật | `cad-thiet-ke` | Opus 5.5 · high | giữ nguyên |
| 10 | Chạy spec qua MCP | `cad-ve` | Sonnet 5.5 · low | giữ nguyên |
| 11 | Soát bản vẽ sau khi vẽ | `cad-kiem` | Sonnet 5.5 · medium | giữ nguyên |
| 12 | Tìm chỗ dùng hàm, liệt kê file, kiểm đường dẫn | phiên đang mở, hoặc Haiku 5.5 · low | | rẻ nhất |
| 13 | Đọc PDF dài / trang scan | Gemini CLI (`tkpccc-phoi-hop-model`) | — | tiết kiệm hạn mức Claude |

Chế độ OPUS (mặc định từ 22/12): mọi việc Fable chuyển sang Opus 5.6 · max vì người kiểm cùng model với người viết mã. "dùng lại fable" thì trở về. Runbook ghi chế độ đang
dùng ở dòng TRẠNG THÁI; prompt giữ nguyên, chỉ đổi model + effort (TỰ ĐỘNG: phiên điều phối đặt, mục 6; TAY: menu).

## 3. Đổi so với luật cũ (đã áp 02/12)
- `07_CAD/.claude/agents/cad-review.md`: `model: opus`, `effort: max` → `model: fable`, `effort: high` (lùi về opus / max khi không có Fable hoặc hết hạn mức).
- `07_CAD/CLAUDE.md`: câu "REVIEW, kiểm tra bằng Opus effort max (`cad-review` ...; người dùng dặn 2026-11-12 bỏ Fable)" → trỏ tới file này.
- Thêm vai "kiểm chéo nhẹ" (dòng 4) và "kiểm máy / đóng mốc" bằng Sonnet (dòng 6–7): phiên chính không chạy test lặp lại bằng Opus nữa.
- Không đổi: `cad-lap-trinh` (opus, high), `cad-thiet-ke` (opus, high), `cad-ve` (sonnet, low), `cad-kiem` (sonnet, medium).

## 4. Cách giao việc cho phiên con (chung cho chạy TỰ ĐỘNG ở mục 6 và chạy TAY)
1. Trạng thái nằm trên FILE, không nằm trong chat: runbook của mốc (`PHIEN_<MOC>.md`: luật chung + mục từng phiên + prompt dán sẵn),
   sổ phiên (một dòng mỗi phiên), `bao_cao.md` mỗi phiên theo MẪU (có mục "VIỆC CHO PHIÊN SAU").
2. Prompt gửi phiên con NGẮN (5–6 dòng): nhãn [phiên · model · effort], mục cần đọc trong runbook, cổng (sổ phiên phải có phiên trước XONG),
   việc cuối (báo cáo + sổ + in prompt kế tiếp). Chi tiết nằm trong runbook để sửa một chỗ.
3. Không bảo phiên mới đọc cả `TIEN_DO.md` (≈ 1500 dòng, ≈ 137 nghìn token): chỉ runbook + file runbook liệt kê.
4. Model + effort đặt TRƯỚC lượt đầu: TỰ ĐỘNG thì phiên điều phối đặt lúc mở phiên; TAY thì người dùng chọn trong menu rồi mới dán prompt.
   Phiên tự kiểm model (dòng "powered by" trong system prompt); sai thì dừng.
5. Phiên con tự làm việc của mình, không mở subagent / workflow / phiên khác (chỉ phiên điều phối mở phiên, để giữ đúng model + hạn mức).
6. Phiên bị ngắt (hạn mức, ngữ cảnh tới 40 %): ghi báo cáo + sổ "DỪNG"; gửi LẠI đúng prompt đó (TỰ ĐỘNG: phiên điều phối gửi; TAY: người dùng dán
   vào phiên mới): phiên đọc nhật ký + báo cáo + git diff làm tiếp.
7. Hai phiên chạy cùng lúc chỉ khi không đụng file nhau (vd phiên chỉ đọc ∥ phiên chỉ chạy test); phiên sửa mã luôn chạy một mình.
8. Chạy tự động bằng phiên điều phối (mục 6): mở phiên thật, người dùng thấy và can thiệp được từng phiên. Workflow nhiều agent (như
   `workflow_truonghoc.js`) chỉ còn cho việc cấp 4.

## 5. Đóng gói cho mọi task (duyệt 02/12)
P1–P8 là MỘT runbook cho MỘT mốc (sửa nhận vùng trên truonghoc.dxf); phạm vi khoá bằng mục B "Việc", "PHẠM VI" từng phiên và danh sách
"Không đụng". Không dùng nguyên 8 phiên cho mọi việc: việc nhỏ đi đủ 8 phiên thì tốn công dán prompt và hạn mức hơn làm thẳng.
Đóng gói CÁCH LÀM (trạng thái trên file, prompt ngắn, model theo vai, sổ + nhật ký, luật hạn mức, chế độ FABLE / OPUS); SỐ PHIÊN theo cấp việc:

| Cấp | Loại việc (ví dụ) | Chuỗi phiên |
|---|---|---|
| 0 | Hỏi nhanh, sửa nhỏ 1 file, đọc kết quả | làm thẳng trong phiên đang mở; không runbook |
| 1 | Dùng plugin / công cụ: phân vùng + rải thiết bị báo cháy một bản vẽ, chạy spec, bóc khối lượng | rải thiết bị: Sonnet low nhận vùng (plugin bước 1, `cad-ve`) → NGƯỜI DÙNG duyệt / sửa tay vùng → Opus high chia zone + lập spec (`cad-thiet-ke`) → Sonnet low vẽ (`cad-ve`) → Sonnet medium soát (`cad-kiem`). Vùng sai do plugin: sửa tay để dự án chạy tiếp + mở mốc cấp 3 sửa plugin. Điều kiện: AutoCAD mở bản vẽ, plugin đã nạp, MCP `cad` nối được |
| 2 | Sửa / thêm tính năng mã vừa, không đụng lõi nhận dạng | Opus high code → Opus 5.6 max kiểm chéo → Sonnet medium kiểm độc lập + đóng mốc |
| 3 | Sửa lõi / luật nhận dạng / thuật toán rủi ro cao | đủ P1–P8 như `PHIEN_TRUONGHOC.md` |
| 4 | Rà diện rộng: soát ảnh mọi bản vẽ mốc, review nhiều mốc, tra nhiều nguồn | một workflow ultracode nhỏ (≤ 5 agent), khi tuần còn nhiều |

Phát triển thêm (1–3 đã làm 02/12):
1. Skill `tkpccc-chia-phien` = phiên điều phối mục 6: nhận việc → xếp cấp → sinh runbook từ mẫu (chỉ viết phần riêng của việc) + sổ phiên →
   tự mở từng phiên. Lệnh: "<mốc> tới đâu rồi" (đọc sổ); "tiếp" (chạy lại chuỗi đang đứng); "fable thay bằng opus" / "dùng lại fable".
   Không đặt `model` / `effort` trong frontmatter skill: model phiên điều phối tuỳ việc (bảng mục 6), người dùng chọn trong menu.
2. Phần chung (vào phiên, nhật ký, sổ, hạn mức, git, chế độ model) ở MỘT file luật chung; runbook từng mốc chỉ trỏ tới + thêm phần riêng.
   Đã làm: `.claude/skills/tkpccc-chia-phien/luat_phien_con.md` + `mau_runbook.md`; `PHIEN_TRUONGHOC.md` lập trước nên giữ bản đủ đã kiểm.
3. Một runbook chạy được hai cách: TỰ ĐỘNG (mục 6, mặc định) hoặc TAY (người dùng dán prompt từng phiên; dùng ở VS Code, nơi không có công cụ
   mở phiên, hoặc khi muốn duyệt từng bước).
4. Sổ ghi % hạn mức mỗi phiên; sau 2–3 mốc xem P4 có bắt được lỗi không, phiên nào đáng, rồi chỉnh bảng cấp.
5. Việc ngoài CAD (thẩm định, khảo sát): giữ skill riêng (`tkpccc-tham-dinh`, `tkpccc-khao-sat-tu-van`), chỉ bọc thêm cấp + chế độ model + luật hạn mức.

Ultracode (Claude tự mở workflow nhiều agent cho mọi việc lớn, không tính token): KHÔNG bật thường trực trên gói Pro. Phiên lập runbook 02/12:
hai agent chỉ đọc + ngữ cảnh phiên lớn đã đẩy cửa sổ 5 giờ từ 4 % lên 31 %. Dùng theo từng việc (gõ chữ "ultracode" vào prompt của việc đó) khi:
(a) việc cấp 4; (b) review mốc lớn khi tuần < 50 %: 3 lăng kính (luật + GIAN PHÒNG, hồi quy mốc, phá luật) + phản biện, ≤ 5 agent;
(c) điều tra gốc nhiều giả thuyết song song, chỉ đọc. Chạy cả chuỗi lúc vắng không cần ultracode: dùng mục 6. Thời điểm tốt: ngay sau reset tuần.
Không dùng cho phiên sửa lõi (một người viết, tuần tự) và việc sổ sách.

Prompt đầu cho việc mới: mục 6 (một prompt duy nhất; model của phiên điều phối theo bảng mục 6; ultracode thường trực tắt).

## 6. Chạy TỰ ĐỘNG: một prompt, phiên điều phối tự mở từng phiên (duyệt 02/12)
Người dùng chỉ làm: mở MỘT phiên mới (thư mục `07_CAD` hoặc gốc repo), chọn model + effort theo bảng dưới, dán MỘT prompt; sau đó chỉ trả lời
khi phiên điều phối hỏi (cổng người dùng). Phiên con hiện ở thanh bên, lồng dưới phiên điều phối: mở xem, nhắn, dừng được bất cứ lúc nào.

**Model của phiên điều phối.** App chỉ cho mở phiên con có model + effort BẰNG hoặc THẤP hơn phiên mở nó (Haiku < Sonnet < Opus < Fable;
low < medium < high < xhigh < max); xin cao hơn thì app bỏ qua. Nâng sau bằng `set_session_model` / `set_session_effort` thì app hỏi người dùng
và chỉ áp từ lượt sau, nên không dùng. Vì vậy phiên điều phối phải bằng hoặc cao hơn mọi phiên con của chuỗi:

| Việc | Chế độ FABLE | Chế độ OPUS |
|---|---|---|
| Dùng plugin (phân vùng, rải thiết bị, vẽ, bóc khối lượng), hỏi nhanh: cấp 0–1 | Opus 5.5 · high | Opus 5.5 · high |
| Sửa / thêm mã plugin: cấp 2–3; hoặc chưa rõ cấp | Fable 5.2 · high | Opus 5.6 · max |

Prompt (nhãn đầu ghi đúng model + effort đã chọn, để phiên điều phối biết mức của mình):
```text
[Phiên điều phối · <model> · <effort>] Việc: <mô tả; file / bản vẽ; tầng, công năng, chiều cao trần nếu có>.
Chạy TỰ ĐỘNG theo 07_CAD/00_QUAN_LY_DU_AN/PHAN_VAI_MODEL.md mục 6: xếp cấp, lập runbook nếu cần, tự mở ngay phiên riêng cho từng bước (không cần thẻ hỏi) đúng model + effort, không hỏi tôi trừ cổng người dùng.
```
Muốn chạy TAY thì thay câu "Chạy TỰ ĐỘNG …" bằng "Chạy TAY: lập runbook, in prompt phiên đầu". Gọn hơn: `/tkpccc-chia-phien <việc>`
(vẫn chọn model + effort trong menu theo bảng trên; skill không đặt model).

**Phiên điều phối làm, theo thứ tự.**
1. `get_usage` (ToolSearch `select:mcp__ccd_session_mgmt__get_usage`). Xếp cấp (mục 5). Cấp 0: làm luôn, xong. Cấp 4: workflow (mục 5), không
   chia phiên. Không đọc cả `TIEN_DO.md` (chỉ khối đầu).
2. Cấp 1–3: dùng runbook có sẵn của mốc; chưa có thì lập `PHIEN_<MOC>.md` theo `.claude/skills/tkpccc-chia-phien/mau_runbook.md` (phần chung trỏ
   `luat_phien_con.md`; cấp 3 theo `PHIEN_TRUONGHOC.md`) + sổ phiên,
   dòng TRẠNG THÁI ghi "CÁCH CHẠY: TỰ ĐỘNG". Bước dùng plugin: prompt bảo phiên con đọc file vai `07_CAD/.claude/agents/<vai>.md` và làm đúng vai.
   Commit runbook (đúng file) trước khi mở phiên con, để phiên con không thấy cây bẩn.
3. So mức: bước nào cần model / effort cao hơn nhãn của mình ⇒ dừng, báo người dùng đổi model + effort CỦA PHIÊN ĐIỀU PHỐI trong menu rồi gõ "chạy".
4. Mở phiên con: `start_session` với `initiation: "user_asked"` (prompt người dùng đã yêu cầu tự mở), `context: "fresh"`, `use_worktree: false`,
   `model` + `effort` theo nhãn / bảng chế độ của runbook (id: `claude-fable-5-2`, `claude-opus-5-6`, `claude-opus-5-5`, `claude-sonnet-5-5`, `claude-haiku-5-5`;
   phiên con tự dừng ở cổng nếu sai model), `name` `<mốc>-p<n>`, `title` "P<n> <mốc> · <model> <effort>", `prompt` = NGUYÊN VĂN prompt mục A
   đọc lại từ file lúc mở (P1 có thể đã sửa; dòng trả lời câu hỏi P1: "theo đề xuất"), `background` = 2–3 câu: mốc, đường dẫn runbook, sổ.
   Bước song song (vd P1 ∥ P2) mở trong CÙNG một lượt. Ghi `<thư mục mốc>/dieu_phoi.md` một dòng mỗi lần mở / nhắn lại: giờ, bước, id phiên,
   model, effort.
5. Kết thúc lượt, chờ: app tự gọi lại khi các phiên con xong lượt (tin `<side-sessions-event>`). Không hỏi thăm định kỳ, không đọc bản ghi hội
   thoại phiên con.
6. Mỗi lần được gọi lại: đọc DÒNG CUỐI sổ của bước vừa xong + phần tóm tắt đầu `bao_cao.md` (≤ 30 dòng); tin của app chỉ là lời báo, sổ mới là
   bằng chứng. Đi tiếp theo cổng runbook: XONG / ĐẠT → bước kế; CHẶN n → P7 rồi P6 kiểm lại; BỎ P4 → P5; "DỪNG — hạn mức" → mục "Hạn mức"
   dưới; "DỪNG — ngữ cảnh" → phiên mới cùng prompt; DỪNG khác, thiếu dòng sổ, phiên lỗi → `SendMessage` lại đúng prompt cho CHÍNH phiên đó một
   lần (phiên đọc nhật ký làm tiếp); lần hai thì báo người dùng.
7. Trước mỗi lần mở: `get_usage`, áp luật ngân sách của runbook (vd tuần ≥ 75 % bỏ kiểm chéo nhẹ).
8. Giữ ngữ cảnh nhỏ: không đọc mã, log, ảnh; không làm hộ phiên con. Ngữ cảnh tới 40 % mà app chưa tự compact ⇒ ghi sổ, báo người dùng mở phiên điều phối mới bằng chính
   prompt đó (phiên mới đọc sổ + `dieu_phoi.md`, làm tiếp).
9. Hết chuỗi: báo người dùng ≤ 10 dòng (kết quả, commit, câu cần chốt gom từ các phiên); hỏi có lưu trữ (archive) các phiên con không, chỉ làm
   khi người dùng đồng ý.

**Cổng người dùng** (phiên điều phối dừng, hỏi MỘT câu, chờ trả lời):
- Cấp 1: duyệt vùng sau bước nhận vùng (plugin luôn chờ người dùng xác nhận vùng trước khi rải).
- "CHẶN n — CHỜ NGƯỜI DÙNG" (đã sửa một lượt mà còn chặn); phiên con lỗi hai lần; cần model / effort cao hơn phiên điều phối.
- Câu hỏi của bước thiết kế: KHÔNG dừng; dùng đề xuất mặc định, liệt kê câu + đáp án đã dùng trong tin nhắn; muốn đổi thì gõ vào phiên điều phối.

**Hạn mức và giới hạn của app** (theo luật app ghi cho phiên; chưa chạy thử thật):
- Lượt do giờ hẹn (CronCreate) đánh thức, và các lượt nối sau nó, KHÔNG được mở phiên mới; chỉ nhắn được phiên đã mở. Lượt người dùng gõ và các
  lượt "phiên con xong" nối liền sau đó thì mở được.
- Phiên con chạm 98 % cửa sổ 5 giờ: ghi "DỪNG — hạn mức", kết thúc lượt, KHÔNG tự hẹn giờ. Phiên điều phối hẹn CronCreate MỘT lần vài phút sau
  `resetsAt`; tới giờ `SendMessage` "làm tiếp" cho đúng phiên đó + `PushNotification` "Đã reset; gõ 'tiếp' vào phiên điều phối". Bước kế chờ
  tới khi người dùng gõ "tiếp" (một lần, chuỗi lại tự chạy).
- Tới lúc mở bước kế mà 5 giờ ≥ 90 % (mở phiên con tốn 10–25 %, sẽ chạm mức dừng 98 %): chưa mở, hẹn giờ + báo như trên. Tuần ≥ 85 %: chưa mở, báo giờ reset tuần.
- Nhiều lần tự gọi lại liền nhau mà người dùng không nhắn gì, hoặc lượt của phiên điều phối lỗi: app có thể giữ tin, chuỗi đứng. Không còn phiên
  con nào chạy mà chuỗi chưa xong ⇒ gõ "tiếp" vào phiên điều phối.
- Giờ hẹn và tin báo chỉ chạy khi app Claude mở và máy thức. Phiên con thừa hưởng chế độ quyền của phiên điều phối.

**Chạy TAY** (dự phòng; VS Code không có công cụ mở phiên): như mục 4, người dùng tự mở từng phiên, chọn model + effort theo nhãn, dán prompt mục A.
