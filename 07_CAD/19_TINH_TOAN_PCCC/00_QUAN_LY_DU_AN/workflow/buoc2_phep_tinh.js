export const meta = {
  name: 'tinh-toan-pccc-buoc2',
  description: 'Buoc 2 plugin tinh toan PCCC: 12 phep tinh, moi phep tinh tri thuc -> soat 2 goc -> ma -> review 2 goc -> sua -> xac nhan; cuoi hop nhat + test toan bo',
  phases: [
    { title: 'Chuan bi', detail: 'cad-lap-trinh: script test nhan phu thuoc, chay song song an toan, quy uoc B2_0' },
    { title: 'Tri thuc', detail: '01_TRI_THUC_TINH/NN_*.md + 03_DU_LIEU_TINH/NN_*.json, vi du tinh tay' },
    { title: 'Soat tri thuc', detail: '2 goc doc lap: trich dan nguyen van, toan + don vi; sua; soat lai' },
    { title: 'Ma', detail: 'cad-lap-trinh: Tinh*, Quet*, ve ket qua, ca thu' },
    { title: 'Review', detail: 'cad-review 2 goc: ma / API, cong thuc / do manh test; sua; xac nhan' },
    { title: 'Hop nhat', detail: 'bien dich + test toan bo, sua dung do giua phep tinh, de xuat khung, commit tung phep tinh, review cuoi' },
  ],
}

// Chay: Workflow({scriptPath: "<duong dan file nay>", args: {tri_thuc_moi: [...], chua_chep: [...]}}) sau khi Buoc 1 xong.
// args.tri_thuc_moi: file nguyen van Buoc 1K da chep (duong dan tuong doi goc repo); args.chua_chep: phan 1K chua chep duoc.
const ROOT = 'C:\\Users\\ADMIN\\OneDrive\\1_Claude\\1_TKPCCC'
const ACAD = 'F:\\Autodesk\\AutoCAD 2021'
const WT = ROOT + '\\07_CAD\\.claude\\worktrees\\tinh-toan-pccc'
const DA = '\\07_CAD\\19_TINH_TOAN_PCCC'
const WDA = WT + DA
const KS = ROOT + DA + '\\00_QUAN_LY_DU_AN\\khao_sat'
const BC = ROOT + DA + '\\00_QUAN_LY_DU_AN\\bao_cao'
const A = args || {}
const TT_MOI = (A.tri_thuc_moi || []).join(', ') || '(xem file mới trong 01_TRI_THUC/ gốc repo, ngày 01/12)'
const TT_THIEU = (A.chua_chep || []).join(' | ') || '(xem phần "chưa chép" ở đầu từng file 1K)'

const NGU_CANH = `Ngữ cảnh: plugin AutoCAD TÍNH TOÁN PCCC, dự án con ${ROOT}${DA} (luật riêng + 5 lưu ý của người dùng ở CLAUDE.md của dự án con, đã nạp sẵn).
Kế hoạch + thiết kế khung đã chốt: ${ROOT}${DA}\\00_QUAN_LY_DU_AN\\KE_HOACH.md. Khung chung đã làm ở Bước 1: đọc ${BC}\\B1F_khung.md (API, cách viết một phép tính mới)
và ${BC}\\B1F_review.md; phép tính mẫu hoàn chỉnh: ${WDA}\\16_AC_QUY_BAO_CHAY\\ + ${WDA}\\01_TRI_THUC_TINH\\16_AC_QUY_BAO_CHAY.md + ${WDA}\\04_KIEM_THU_TINH\\Thu16_*.cs.
Quy ước Bước 2 (THẮNG mọi chỗ prompt này nói khác về tên file, tên script, namespace, cách khai phụ thuộc): ${BC}\\B2_0_quy_uoc.md.
Tri thức nguyên văn mới chép ở Bước 1K (cây chính, chưa có trong worktree; trích dẫn ghi đường dẫn tương đối gốc repo): ${TT_MOI}. Phần 1K chưa chép được: ${TT_THIEU}.
Máy đang chạy: KHÔNG có thư viện PDF quy chuẩn D:\\$.4. QC - TCVN (ở máy HP) và không có thư mục Excel tham khảo; nguồn nguyên văn = file trong repo + kho FP
(nạp công cụ bằng ToolSearch "fp knowledge laws": mcp__fp__knowledge_search tìm mục "vb:<văn bản>#<mục>" kind official rồi mcp__fp__knowledge_get; mcp__fp__laws_search / laws_get CSDL pccc).
Không viết trị số quy chuẩn theo trí nhớ. Công thức vật lý (bảo toàn, Darcy, nghịch đảo bình phương...) được dùng nhưng ghi nhãn "dẫn xuất vật lý"; cách làm theo thói quen nghề
ghi nhãn "thông lệ (không phải quy chuẩn)". Ngữ cảnh của bạn vượt khoảng 350k token: dừng ở việc gần nhất, ghi báo cáo (dở ở đâu, bước tiếp cụ thể).`

const MOI_TRUONG = `Mọi lệnh build / test chạy với biến môi trường ACAD_DIR=${ACAD} (AutoCAD 2021 của máy này ở ổ F) và TKPCCC_DU_LIEU=${ROOT}. AutoCAD không mở trên máy;
KHÔNG chạy thu_gui.ps1 ở Bước 2.`

const LUAT_MA = (pt) => `${MOI_TRUONG}
Bạn sửa mã trong worktree ${WT} (nhánh tinh-toan-pccc). 11 agent khác đang làm 11 phép tính khác SONG SONG trong cùng worktree, nên:
- CHỈ tạo / sửa: ${WDA}\\${pt.ten}\\ (cad\\, ui\\, file phụ thuộc theo quy ước), ${WDA}\\01_TRI_THUC_TINH\\${pt.ten}.md, ${WDA}\\03_DU_LIEU_TINH\\${pt.so}_*.json,
  ${WDA}\\04_KIEM_THU_TINH\\Thu${pt.so}_*.cs (+ dữ liệu thử tên bắt đầu ${pt.so}_ nếu cần), báo cáo của mình trong ${BC}\\.
- KHÔNG sửa 05_NEN_TANG_TINH, script test chung, thư mục phép tính khác, file ở 07_CAD ngoài 19_TINH_TOAN_PCCC, cây chính. Cần khung thêm gì: làm tạm trong thư mục mình
  (tên riêng, không trùng) và ghi mục "ĐỀ XUẤT SỬA KHUNG" trong báo cáo; bước Hợp nhất sẽ gom.
- KHÔNG git commit / add (bước Hợp nhất commit từng phép tính). Không đụng file người khác đang sửa.
- Tên lớp, lệnh, layer theo quy ước B2_0 (namespace riêng của phép tính ${pt.so}); C# 5 (không $"", nameof, ?., =>, khởi tạo thuộc tính tự động, out var, tuple, is-pattern);
  Tinh*.cs thuần .NET (không Autodesk.*); cad\\ không dùng acmgd; giao diện chỉ trong ui\\.
- Kiểm bằng script theo quy ước B2_0 chỉ cho phép tính ${pt.so} (thu_tinh_toan.ps1 -PhepTinh ${pt.so}, bien_dich_thu.ps1 -PhepTinh ${pt.so}, thu_cad_tinh.ps1 -PhepTinh ${pt.so}):
  phải ra TAT CA DAT. KHÔNG chạy chay_thu.ps1 (bước Hợp nhất chạy).`

const PT = [
  { so: '06', ten: '06_TAI_TRONG_CHAY', mo_ta: 'tải trọng cháy riêng, phân hạng nguy hiểm cháy nổ gian phòng (C1–C4) và nhà (A–E), áp suất nổ dư (hạng A, B)',
    ks: 'C3_cong_trinh_thoat_nan.md mục 06.1, 06.2, 06.3, 4.1, 5',
    them: `06.3 (hạng nhà A–E theo tỉ lệ diện tích các gian phòng hạng A, B, C... theo QCVN 06 PL C) làm đủ. 06.1 (g = Q/S, nhiệt trị vật liệu) và 06.2 (ΔP theo SP 12.13130)
KE_HOACH ghi HOÃN vì chưa có nguyên văn: tìm lại trong kho FP + repo; có nguyên văn thì làm, không có thì chỉ dựng chỗ nhập (người dùng nhập g hoặc hạng gian phòng, ghi nguồn
họ dùng) và ghi CHƯA CÓ NGUYÊN VĂN, không đưa trị số vào mã. Quét: polyline phòng + chữ tên phòng (diện tích, công năng) trong vùng chọn, tổng diện tích tầng / nhà.` },
  { so: '07', ten: '07_KHOANG_CACH_PCCC', mo_ta: 'khoảng cách phòng cháy giữa các nhà, công trình và tới ranh giới khu đất',
    ks: 'C3_cong_trinh_thoat_nan.md mục 07.1, 07.2, 07.3, 5',
    them: `Bảng QCVN 06 PL E (E.1, E.2, E.3, E.4a, E.4b + chú thích) từ file 1K (01_TRI_THUC/03_GIAO_THONG_CUU_NAN/qcvn06-phu-luc-e.md nếu đã có); ô còn điểm nghi thì
không dùng ô đó (báo người dùng). Quét: polyline đường bao các nhà (chọn nhiều), đường ranh giới khu đất; đo khoảng cách nhỏ nhất giữa hai đa giác (hàm hình học của khung),
vẽ đoạn ngắn nhất + kích thước trên bản vẽ; nhập bậc chịu lửa, cấp nguy hiểm cháy kết cấu, hạng nhà (mặc định có căn cứ). 07.4 (thép không bọc R15) ngoài phạm vi.` },
  { so: '08', ten: '08_GIAO_THONG_CHUA_CHAY', mo_ta: 'đường cho xe chữa cháy, bãi đỗ xe chữa cháy, bãi quay xe / tránh xe, lối vào từ trên cao',
    ks: 'C3_cong_trinh_thoat_nan.md mục 08.1, 08.2, 08.3, 08.4',
    them: `Nguyên văn QCVN 06 Điều 6 có trong 01_TRI_THUC/ (tìm file qcvn06-dieu-6*). Quét: đường bao nhà, polyline / hatch đường xe, bãi đỗ, bãi quay; chiều cao PCCC của nhà
nhập (hoặc đọc chữ cao độ nếu quy ước có); kiểm bề rộng đường, khoảng cách mép đường tới tường nhà, kích thước bãi đỗ / bãi quay, khoảng cách các lối vào từ trên cao.` },
  { so: '09', ten: '09_THOAT_NAN', mo_ta: 'thoát nạn: số người, số lối ra, bề rộng lối ra / cửa / hành lang / bản thang, chiều dài đường thoát nạn, phân tán lối ra, hành lang dài',
    ks: 'C3_cong_trinh_thoat_nan.md mục 09.1–09.6 (09.7 thời gian thoát nạn HOÃN: chưa có tài liệu [5] của QCVN 06)',
    them: `QCVN 06 PL G (mật độ người), 3.2.8 (phân tán lối ra), các điều 3.2.x, 3.3.x, 3.4.x về số lối ra, bề rộng, chiều dài (nguyên văn trong 01_TRI_THUC / 02_DIEU_KHOAN / FP).
Quét: polyline phòng + chữ tên phòng (công năng → mật độ người), block cửa (bề rộng thông thủy), buồng thang; chiều dài đường thoát nạn đo theo đường đi qua hành lang
(mô tả thuật toán rõ: lưới / đồ thị trong đa giác sàn, hoặc người dùng chọn polyline đường đi), vẽ đường thoát nạn dài nhất lên bản vẽ.` },
  { so: '10', ten: '10_THUY_LUC', mo_ta: 'thủy lực chữa cháy nước: sprinkler đầu kín, drencher đầu hở, pre-action / khô, họng nước vách tường; lưu lượng, cột áp yêu cầu tại bơm, thể tích bể',
    ks: 'C1_nuoc_bom.md mục N01–N10, N13, 3 (lõi thuy_luc.ts, điểm nghi sai 3.2), 5, 6.2–6.4',
    them: `Chuyển lõi ${ROOT}\\04_BACKEND\\shared\\src\\thuy_luc.ts sang C# thuần (đọc cả test vitest của nó, dùng lại các ca thử làm ca thử C#; đọc skill ${ROOT}\\.claude\\skills\\tkpccc-thuy-luc\\SKILL.md);
sửa các điểm nghi sai ở C1 mục 3.2 theo nguyên văn TCVN 7336:2021 và ghi rõ chỗ khác lõi cũ để báo người dùng (lõi cũ do người dùng phát triển). Điểm chờ chốt 1 của
KE_HOACH.md: làm mặc định + tuỳ chọn đúng như đã ghi ở đó. Lõi thủy lực dùng chung cho 11 (bọt) và 12 (bơm): API public rõ ràng trong thư mục 10, ghi vào báo cáo
(mục "API cho phép tính khác"). Quét (C1 mục 6.2): block đầu phun (mã thiết bị), polyline ống + chữ DN, vùng tính toán (polyline), họng nước; chỗ không đọc được thì nhập.` },
  { so: '11', ten: '11_BOT_FOAM', mo_ta: 'chữa cháy bằng bọt đầu kín / đầu hở, bội số nở thấp – trung – cao (theo bề mặt và theo thể tích, Phụ lục C)', phu_thuoc: '10',
    ks: 'C1_nuoc_bom.md mục N11, N12, 4.4, 5',
    them: `Dùng lõi thủy lực của phép tính 10 (khai phụ thuộc theo quy ước B2_0; đọc báo cáo ${BC}\\B2_10_ma.md mục "API cho phép tính khác"). Cường độ, thời gian, lượng dung
dịch / chất tạo bọt theo TCVN 7336:2021 (file 1K). Quét: vùng bảo vệ (polyline), block đầu phun / lăng bọt; chiều cao phòng, loại chất cháy nhập (mặc định có căn cứ).` },
  { so: '12', ten: '12_BOM', mo_ta: 'bơm chữa cháy: công suất, đường đặc tính, ghép song song / nối tiếp, điểm làm việc, kiểm điểm đặc tính, bơm bù áp', phu_thuoc: '10',
    ks: 'C1_nuoc_bom.md mục B01–B06, N07, 4.3',
    them: `Dùng kết quả / lõi của phép tính 10 (lưu lượng + cột áp yêu cầu; khai phụ thuộc theo quy ước B2_0; đọc ${BC}\\B2_10_ma.md). Phần không có trong quy chuẩn (đường đặc tính,
điểm làm việc, ghép bơm) là vật lý: nhãn "dẫn xuất vật lý" / "thông lệ", không gán nhầm căn cứ; kiểm điểm 150 % / 65 % / 140 % chỉ làm nếu có nguyên văn, không thì ghi
CHƯA CÓ NGUYÊN VĂN. Đường đặc tính bơm nhập từ catalogue (3–5 điểm, ô vàng khi thiếu, không bịa); đồ thị H–Q bơm + mạng + điểm làm việc (PNG + polyline trên bản vẽ).` },
  { so: '13', ten: '13_HUT_KHOI_BU_KHI', mo_ta: 'hút khói, bù khí, gara; khối lượng khói, vùng khói, cửa thu khói, chọn quạt (lưu lượng + cột áp ống gió)',
    ks: 'C2_khoi_thong_gio.md mục HK1–HK9, 3, 5',
    them: `TCVN 5687:2024 PL H (H.1–H.3), mục 7, QCVN 06 PL D từ file 1K (K2, K3). Ống gió (HK9): ASHRAE nếu 1K đã chép được; thiếu thì Darcy–Weisbach + hệ số tổn thất cục bộ
người dùng nhập (nhãn "dẫn xuất vật lý"). Lõi khối lượng khói + tổn thất ống gió dùng chung cho 14, 15: API public rõ ràng trong thư mục 13, ghi vào báo cáo (mục
"API cho phép tính khác"). Quét: polyline phòng / hành lang / vùng khói, block cửa (kích thước cửa ra), polyline ống gió + chữ kích thước, block miệng hút / quạt.` },
  { so: '14', ten: '14_TANG_AP', mo_ta: 'tăng áp buồng thang N2, khoang đệm N3, giếng thang máy; lực mở cửa, van xả áp, kiểm áp từng tầng', phu_thuoc: '13',
    ks: 'C2_khoi_thong_gio.md mục TA1–TA5',
    them: `Dùng lõi ống gió của phép tính 13 (khai phụ thuộc; đọc ${BC}\\B2_13_ma.md). Điểm chờ chốt 2 của KE_HOACH.md: áp suất dư tối đa trên cửa mặc định 50 Pa (QCVN 06 D.12 d),
tuỳ chọn 150 Pa (TCVN 5687 7.14 d) — trích nguyên văn cả hai. Rò rỉ khe cửa / lực mở cửa / van xả áp theo EN 12101-6 PL A nếu 1K chép được; thiếu thì ghi CHƯA CÓ NGUYÊN VĂN,
không dùng hệ số theo trí nhớ. Quét: polyline buồng thang / khoang đệm, block cửa (kích thước), số tầng + chiều cao tầng nhập.` },
  { so: '15', ten: '15_THONG_GIO_TU_NHIEN', mo_ta: 'thoát khói / thông gió tự nhiên khi cháy: hành lang, gian phòng, buồng thang L1 L2, khoang đệm N1, thoát khói tự nhiên có tính toán, gara', phu_thuoc: '13',
    ks: 'C2_khoi_thong_gio.md mục TN1–TN6',
    them: `Dùng lõi khối lượng khói của phép tính 13 (khai phụ thuộc; đọc ${BC}\\B2_13_ma.md). Quét: polyline phòng / hành lang, cửa sổ / lỗ mở (block hoặc polyline + chữ kích thước),
chiều cao phòng / cao độ lỗ mở nhập; kiểm diện tích lỗ mở yêu cầu và khoảng cách tới lỗ mở.` },
  { so: '17', ten: '17_DO_ROI_SU_CO', mo_ta: 'độ rọi đèn chiếu sáng sự cố và đèn chỉ dẫn thoát nạn (EXIT), mô phỏng bản đồ lux',
    ks: 'C4_dien_bao_chay.md mục 4 (17.1–17.8), 7, 8',
    them: `BẮT BUỘC mô phỏng + hình (người dùng dặn): lưới điểm trong phòng / dọc đường thoát nạn, bản đồ màu Hatch trên bản vẽ + chú giải + ô không đạt, ảnh PNG trong thuyết minh.
TCVN 13456:2022 từ file 1K (K4). Cường độ sáng theo góc (cd) / quang thông (lm) là số catalogue: ô vàng khi thiếu, KHÔNG bịa; mô hình phân bố (vd Lambert) là giả định tính toán,
ghi nhãn. Hệ số duy trì HOÃN (EN 1838 / BS 5266 chưa có): để tham số nhập, mặc định 1 và ghi rõ. Quét: block đèn sự cố / exit (mã thiết bị), polyline phòng, đường thoát nạn.` },
  { so: '18', ten: '18_AM_THANH_BAO_CHAY', mo_ta: 'mức âm thanh còi, loa báo cháy, mô phỏng bản đồ dB',
    ks: 'C4_dien_bao_chay.md mục 3 (18.1–18.5), 7, 8',
    them: `BẮT BUỘC mô phỏng + hình như 17 (bản đồ dB Hatch trên bản vẽ + chú giải + PNG trong thuyết minh). Hai bộ tiêu chí (C4 mục 18.1): trích nguyên văn cả hai, áp theo loại
thiết bị / công năng phòng. Suy giảm qua tường / cửa HOÃN (BS 5839-1 chưa có): mô hình trường tự do, nhãn "dẫn xuất vật lý", có tuỳ chọn trừ suy giảm người dùng nhập.
Mức áp suất âm @ 1 m là số catalogue: ô vàng khi thiếu. Quét: block còi / loa (mã thiết bị), polyline phòng, chữ tên phòng (công năng → tiêu chí).` },
]

// ---------- schema ----------
const LOI = { type: 'object', properties: { muc: { type: 'string' }, van_de: { type: 'string' }, sua: { type: 'string' }, muc_do: { type: 'string', enum: ['CHAN', 'NEN_SUA'] } }, required: ['muc', 'van_de', 'sua', 'muc_do'] }
const SCHEMA_KIEM = { type: 'object', properties: { loi: { type: 'array', items: LOI }, ket_luan: { type: 'string' } }, required: ['loi', 'ket_luan'] }
const SCHEMA_TT = {
  type: 'object',
  properties: {
    file_tri_thuc: { type: 'string' },
    file_du_lieu: { type: 'array', items: { type: 'string' } },
    vi_du: { type: 'array', items: { type: 'object', properties: { ten: { type: 'string' }, dau_vao: { type: 'string' }, ket_qua: { type: 'string' } }, required: ['ten', 'ket_qua'] } },
    pham_vi: { type: 'string' },
    hoan: { type: 'array', items: { type: 'string' } },
    quet: { type: 'string' },
    tom_tat: { type: 'string' },
  },
  required: ['file_tri_thuc', 'file_du_lieu', 'vi_du', 'pham_vi', 'hoan', 'quet', 'tom_tat'],
}
const SCHEMA_MA = {
  type: 'object',
  properties: {
    bao_cao: { type: 'string' },
    files: { type: 'array', items: { type: 'string' } },
    test: { type: 'string', description: 'kết quả từng script test' },
    tom_tat: { type: 'string' },
    con_do: { type: 'array', items: { type: 'string' } },
    de_xuat_khung: { type: 'array', items: { type: 'string' } },
  },
  required: ['bao_cao', 'files', 'test', 'tom_tat', 'con_do', 'de_xuat_khung'],
}
const MUC = { type: 'object', properties: { file: { type: 'string' }, dong: { type: 'string' }, van_de: { type: 'string' }, sua: { type: 'string' } }, required: ['file', 'van_de', 'sua'] }
const SCHEMA_REVIEW = {
  type: 'object',
  properties: { bao_cao: { type: 'string' }, chan: { type: 'array', items: MUC }, nen_sua: { type: 'array', items: MUC }, ghi_chu: { type: 'array', items: { type: 'string' } }, test: { type: 'string' } },
  required: ['bao_cao', 'chan', 'nen_sua', 'ghi_chu', 'test'],
}

// ---------- prompt ----------
const FILE_TT = (pt) => `${WDA}\\01_TRI_THUC_TINH\\${pt.ten}.md`

const pTriThuc = (pt) => `${NGU_CANH}
VIỆC: TRI THỨC phép tính ${pt.so} — ${pt.mo_ta}.
Đọc: báo cáo khảo sát ${KS}\\${pt.ks}; khuôn ${WDA}\\01_TRI_THUC_TINH\\00_MAU_TRI_THUC.md; mẫu đã làm ${WDA}\\01_TRI_THUC_TINH\\16_AC_QUY_BAO_CHAY.md; API quét ${KS}\\B_api_quet_vung.md.
Lưu ý riêng: ${pt.them}
Làm (chỉ ghi các file nêu dưới; không sửa mã, không commit):
1. ${FILE_TT(pt)} theo khuôn (đây là nội dung nút ?): phạm vi (phép con làm / HOÃN kèm lý do); bảng tham số (mã, tên, ký hiệu, đơn vị, mặc định + căn cứ, nguồn: Bản vẽ — đọc
   từ đối tượng nào, lớp / block / chữ nào, bằng hàm quét nào / Nhập / Mặc định); các bước tính (công thức, ký hiệu + đơn vị, điều kiện áp dụng, căn cứ); phép kiểm ĐẠT /
   KHÔNG ĐẠT (yêu cầu, so sánh, căn cứ); đầu ra (cột bảng trên bản vẽ, bản đồ màu / đồ thị nếu có); cách đọc kết quả; ÍT NHẤT 2 ví dụ số (một ca thường, một ca KHÔNG ĐẠT
   hoặc biên) có đủ số thay vào và kết quả từng bước; mục căn cứ trích NGUYÊN VĂN đúng đoạn cần (đường dẫn tương đối gốc repo + dòng, hoặc FP id + confidence).
2. Bảng số (hệ số, bảng tra) vào ${WDA}\\03_DU_LIEU_TINH\\${pt.so}_<tên>.json: mỗi dòng có "nguon", "vi_tri", "nguyen_van" (hoặc "fp_id"); nội suy trong bảng chỉ khi văn bản cho phép.
3. Ví dụ số tính bằng Python: ghi script ${BC}\\B2_${pt.so}_vi_du.py (chạy được bằng python -I) + kết quả in ra; số trong file tri thức chép từ kết quả đó.
4. ${BC}\\B2_${pt.so}_luat.md: các dòng cho 02_LUAT_TINH/LUAT.md (phép kiểm ↔ điều khoản ↔ file nguyên văn ↔ tiêu chí ĐẠT / KHÔNG ĐẠT), Bước 3 gom.
5. ${BC}\\B2_${pt.so}_tri_thuc.md: tóm tắt, nguồn đã dùng, phần HOÃN / CHƯA CÓ NGUYÊN VĂN (cần văn bản gì, điều nào), câu hỏi cho người dùng (nếu có).
Trả về theo schema (vi_du: tên ca + đầu vào chính + kết quả chính có số).`

const pSoatTrich = (pt, tt) => `${NGU_CANH}
VIỆC: SOÁT ĐỘC LẬP tri thức phép tính ${pt.so} — GÓC TRÍCH DẪN. Chỉ đọc, KHÔNG sửa file nào (trừ báo cáo của bạn).
File: ${tt.file_tri_thuc}; dữ liệu: ${(tt.file_du_lieu || []).join(', ')}; báo cáo người viết ${BC}\\B2_${pt.so}_tri_thuc.md.
Mở TỪNG nguồn được trích (file:dòng trong repo ${ROOT}; FP id qua mcp__fp__knowledge_get / laws_get) và so từng chữ, từng con số của mọi đoạn trích + mọi dòng JSON.
Soát: (a) trích đúng nguyên văn, đúng điều / bảng / dòng; (b) văn bản hiện hành (bản thay thế, sửa đổi bổ sung) — dùng skill tra quy chuẩn của repo nếu cần; (c) điều kiện áp dụng
của điều khoản khớp phạm vi phép tính (không áp điều cho loại nhà khác); (d) BẤT KỲ trị số quy chuẩn nào không có nguồn nguyên văn ⇒ CHAN; (e) nhãn "dẫn xuất vật lý" /
"thông lệ" dùng đúng chỗ, không gán căn cứ quy chuẩn cho công thức không có trong văn bản; (f) phần HOÃN có lý do thật (tìm lại FP, nếu thấy nguyên văn thì báo).
Mặc định nghiêm: không chắc đúng ⇒ NEN_SUA kèm lý do. Ghi ${BC}\\B2_${pt.so}_soat_trich.md. Trả về theo schema (mỗi lỗi: mục / dòng, vấn đề, cách sửa, CHAN hay NEN_SUA).`

const pSoatToan = (pt, tt) => `${NGU_CANH}
VIỆC: SOÁT ĐỘC LẬP tri thức phép tính ${pt.so} — GÓC TOÁN + ĐƠN VỊ + KHẢ THI QUÉT. Chỉ đọc, KHÔNG sửa file nào (trừ báo cáo và script của bạn).
File: ${tt.file_tri_thuc}; dữ liệu: ${(tt.file_du_lieu || []).join(', ')}. Ví dụ người viết nêu: ${JSON.stringify(tt.vi_du || []).slice(0, 1500)}
Soát: (a) TỰ viết script Python riêng ${BC}\\B2_${pt.so}_soat_toan.py (KHÔNG dùng lại B2_${pt.so}_vi_du.py) tính lại mọi ví dụ từ đầu vào, so từng số trung gian; (b) thứ nguyên,
đổi đơn vị, ký hiệu khớp định nghĩa trong văn bản; (c) chiều so sánh ĐẠT / KHÔNG ĐẠT (≥ hay >, ngưỡng, làm tròn theo văn bản); (d) miền áp dụng công thức, chia cho 0, giá trị
âm, ngoài bảng; (e) ví dụ có phủ cả ca KHÔNG ĐẠT / biên; (f) cách lấy số từ bản vẽ khả thi với API quét có sẵn (${KS}\\B_api_quet_vung.md, ${BC}\\B1F_khung.md) và không
đòi người dùng nhập thứ đọc được từ bản vẽ. Mặc định nghiêm: không chắc đúng ⇒ NEN_SUA kèm lý do. Ghi ${BC}\\B2_${pt.so}_soat_toan.md. Trả về theo schema.`

const pSuaTriThuc = (pt, loi, vong) => `${NGU_CANH}
VIỆC: SỬA tri thức phép tính ${pt.so} theo soát độc lập (vòng ${vong}). File: ${FILE_TT(pt)}, ${WDA}\\03_DU_LIEU_TINH\\${pt.so}_*.json, ${BC}\\B2_${pt.so}_vi_du.py,
${BC}\\B2_${pt.so}_luat.md, ${BC}\\B2_${pt.so}_tri_thuc.md (chỉ sửa các file này). Báo cáo soát: ${BC}\\B2_${pt.so}_soat_*.md.
Danh sách lỗi: ${JSON.stringify(loi)}
Sửa mọi mục; mục không đồng ý thì ghi lý do + bằng chứng (nguồn nguyên văn) trong ${BC}\\B2_${pt.so}_tri_thuc.md mục "Sau soát vòng ${vong}", không bỏ qua im lặng.
Chạy lại script ví dụ, cập nhật số. Trả về theo schema (trạng thái sau sửa).`

const pSoatLai = (pt, tt, loi, vong) => `${NGU_CANH}
VIỆC: SOÁT LẠI tri thức phép tính ${pt.so} sau sửa vòng ${vong} (cả hai góc: trích dẫn nguyên văn + toán / đơn vị / khả thi quét). Chỉ đọc, không sửa file nào (trừ báo cáo, script của bạn).
File: ${FILE_TT(pt)}, dữ liệu ${WDA}\\03_DU_LIEU_TINH\\${pt.so}_*.json, giải trình ${BC}\\B2_${pt.so}_tri_thuc.md (mục "Sau soát vòng ${vong}").
Lỗi vòng trước: ${JSON.stringify(loi)}
Với từng lỗi: đã sửa đúng chưa (mở lại nguồn, tính lại bằng script của bạn); giải trình "không đồng ý" có bằng chứng thuyết phục không. Rồi soát nhanh chỗ mới sửa có sinh lỗi mới không.
Chỉ trả lỗi CÒN LẠI hoặc MỚI. Ghi ${BC}\\B2_${pt.so}_soat_lai_${vong}.md. Trả về theo schema.`

const pMa = (pt, tri) => `${NGU_CANH}
${LUAT_MA(pt)}
VIỆC: VIẾT MÃ phép tính ${pt.so} — ${pt.mo_ta}. Tri thức đã soát: ${FILE_TT(pt)} (thắng mọi chỗ khác về công thức / trị số); dữ liệu ${WDA}\\03_DU_LIEU_TINH\\${pt.so}_*.json;
ví dụ có đáp số: ${JSON.stringify(tri.tt.vi_du || []).slice(0, 2000)} (script ${BC}\\B2_${pt.so}_vi_du.py). Khảo sát: ${KS}\\${pt.ks}; API quét ${KS}\\B_api_quet_vung.md; kiến trúc ${KS}\\A_kien_truc_plugin.md.
Lưu ý riêng: ${pt.them}
Làm trong ${WDA}\\${pt.ten}\\ theo khung (B1F_khung.md) và quy ước (B2_0_quy_uoc.md), lấy 16 làm mẫu:
1. cad\\Tinh*.cs thuần: lớp con PhepTinh (số ${pt.so}, tên, file tri thức), ThamSoMacDinh() đủ tham số của tri thức (mã, ký hiệu, đơn vị, mặc định, nguồn, căn cứ), Tinh() →
   KetQuaTinh có từng BuocTinh (công thức, số thay vào, kết quả, căn cứ) và từng KiemTra ĐẠT / KHÔNG ĐẠT đúng tri thức; lưới mô phỏng / đồ thị nếu tri thức có.
2. cad\\Quet*.cs: quét chọn vùng lấy số liệu như mục "nguồn: Bản vẽ" của tri thức (dùng hàm quét của khung, không viết lại); không đọc được thì để ô nhập (vàng), có mặc định.
3. Vẽ kết quả: bảng trên bản vẽ + bản đồ màu / đồ thị / đường đo nếu tri thức có (dùng hàm vẽ của khung); thuyết minh HTML qua khung.
4. ui\\ chỉ khi bảng chung của khung không đủ (ghi lý do trong báo cáo).
5. ${WDA}\\04_KIEM_THU_TINH\\Thu${pt.so}_*.cs: MỌI ví dụ của tri thức (sai số tương đối ≤ 1e-6 hoặc theo làm tròn của văn bản), ca KHÔNG ĐẠT, ca biên / dữ liệu thiếu; ca accoreconsole
   (bản vẽ thử dựng bằng mã) kiểm quét đọc đúng số. Tự thử đột biến: đổi tạm một hệ số then chốt, test phải hỏng, rồi trả lại.
6. Chạy 3 script test của phép tính ${pt.so} tới khi TAT CA DAT. Ghi ${BC}\\B2_${pt.so}_ma.md: file, API (nếu phép tính khác dùng: mục "API cho phép tính khác"), test,
   ĐỀ XUẤT SỬA KHUNG, phần còn dở. Trả về theo schema.`

const pReviewMa = (pt, m) => `${NGU_CANH}
${MOI_TRUONG}
VIỆC: REVIEW phép tính ${pt.so} — GÓC MÃ + API AUTOCAD (chỉ đọc + chạy test; KHÔNG sửa file trong worktree). Mã: ${WDA}\\${pt.ten}\\, ${WDA}\\04_KIEM_THU_TINH\\Thu${pt.so}_*.cs
(file mới, chưa commit; 11 phép tính khác đang được viết song song: chỉ xét phép tính ${pt.so}). Báo cáo người viết: ${BC}\\B2_${pt.so}_ma.md. Tóm tắt: ${m ? m.tom_tat : '(không có)'}.
Soát: dùng khung đúng API (B1F_khung.md) + quy ước B2_0 (namespace, tên lệnh, layer, phụ thuộc); C# 5; Tinh*.cs không Autodesk; cad\\ không acmgd; giao dịch / khoá tài liệu / đơn vị
(HeSoMet) / block lồng / bản vẽ lớn; giao diện không chặn AutoCAD, đọc số kiểu Việt Nam; xử lý dữ liệu thiếu (ô vàng, không văng lỗi); trùng tên với khung hoặc phép tính khác có thể
xảy ra khi biên dịch chung; mã chết, trùng lặp hàm khung. Chạy lại 3 script test của phép tính ${pt.so} (theo quy ước B2_0). Ghi ${BC}\\B2_${pt.so}_review_ma.md
(CHẶN / NÊN SỬA / GHI CHÚ, mỗi mục file:dòng + cách sửa). Trả về theo schema.`

const pReviewCongThuc = (pt, m) => `${NGU_CANH}
${MOI_TRUONG}
VIỆC: REVIEW phép tính ${pt.so} — GÓC CÔNG THỨC + ĐỘ MẠNH TEST (chỉ đọc + chạy test; KHÔNG sửa file trong worktree; thử đột biến làm trong BẢN SAO ở thư mục tạm %TEMP%).
Mã: ${WDA}\\${pt.ten}\\; tri thức ${FILE_TT(pt)}; dữ liệu ${WDA}\\03_DU_LIEU_TINH\\${pt.so}_*.json; test ${WDA}\\04_KIEM_THU_TINH\\Thu${pt.so}_*.cs; báo cáo ${BC}\\B2_${pt.so}_ma.md.
Soát: từng công thức, hệ số, ngưỡng, chiều so sánh, làm tròn trong mã khớp tri thức (và nguồn nguyên văn); mặc định + căn cứ khớp; không có trị số quy chuẩn nào trong mã mà tri thức
không có nguồn; thuyết minh HTML in đủ công thức / số thay vào / căn cứ / kết luận; nút ? trỏ đúng file; bảng trên bản vẽ đủ cột. Test: mọi ví dụ của tri thức có mặt và kiểm số thật;
thử ≥ 3 đột biến (đổi hệ số, đảo chiều so sánh, bỏ một bước) trên bản sao — đột biến nào test KHÔNG bắt được ⇒ NÊN SỬA (hoặc CHẶN nếu là công thức chính).
Chạy lại 3 script test của phép tính ${pt.so}. Ghi ${BC}\\B2_${pt.so}_review_cong_thuc.md (CHẶN / NÊN SỬA / GHI CHÚ, file:dòng + cách sửa). Trả về theo schema.`

const pSuaMa = (pt, muc, vong) => `${NGU_CANH}
${LUAT_MA(pt)}
VIỆC: SỬA phép tính ${pt.so} theo review (vòng ${vong}). Báo cáo review: ${BC}\\B2_${pt.so}_review_*.md${vong > 1 ? `, ${BC}\\B2_${pt.so}_xac_nhan_${vong - 1}.md` : ''}.
Mục cần sửa (CHẶN + NÊN SỬA): ${JSON.stringify(muc)}
Sửa mọi mục; mục không đồng ý ghi lý do + bằng chứng trong ${BC}\\B2_${pt.so}_ma.md mục "Sau review vòng ${vong}", không bỏ qua im lặng. Sửa công thức thì sửa cả tri thức
(${FILE_TT(pt)}) cho khớp và ghi nguồn. Chạy lại 3 script test của phép tính ${pt.so} tới TAT CA DAT. Trả về theo schema.`

const pXacNhan = (pt, muc, vong) => `${NGU_CANH}
${MOI_TRUONG}
VIỆC: XÁC NHẬN SỬA phép tính ${pt.so} sau review vòng ${vong} (chỉ đọc + chạy test; KHÔNG sửa file trong worktree). Mục đã giao sửa: ${JSON.stringify(muc)}
Giải trình người sửa: ${BC}\\B2_${pt.so}_ma.md mục "Sau review vòng ${vong}". Với từng mục: đã sửa đúng chưa; giải trình không đồng ý có thuyết phục không. Soát nhanh chỗ mới sửa
có sinh lỗi mới (cả công thức lẫn API). Chạy lại 3 script test của phép tính ${pt.so}. Chỉ trả mục CÒN LẠI hoặc MỚI. Ghi ${BC}\\B2_${pt.so}_xac_nhan_${vong}.md. Trả về theo schema.`

const pHaTang = `${NGU_CANH}
${MOI_TRUONG}
VIỆC: CHUẨN BỊ BƯỚC 2 (bạn là agent DUY NHẤT sửa khung lúc này; 12 agent tri thức đang ghi file .md / .json trong worktree, không đụng file của họ).
Worktree ${WT} (nhánh tinh-toan-pccc), chỉ sửa trong ${WDA}\\05_NEN_TANG_TINH\\ và ${WDA}\\04_KIEM_THU_TINH\\ (script + khung test). Đọc ${BC}\\B1F_khung.md, ${BC}\\B1F_review.md.
1. Script test (thu_tinh_toan.ps1, bien_dich_thu.ps1, thu_cad_tinh.ps1): -PhepTinh nhận một số hoặc danh sách ("10,11"); tự gom phép tính phụ thuộc khai trong thư mục phép tính
   (đề xuất: file NN_*\\phu_thuoc.txt, mỗi dòng một số); CHẠY SONG SONG AN TOÀN (mỗi lần chạy thư mục tạm riêng, không ghi file chung, không khoá file của lần chạy khác;
   thử thật: chạy 2 bản cùng lúc); chỉ lấy Thu<NN>_*.cs của các phép tính được chọn; không có -PhepTinh thì chạy tất cả.
2. ${BC}\\B2_0_quy_uoc.md: quy ước cho 12 agent viết phép tính song song — namespace mỗi phép tính (vd TKPCCC.TinhToan.P10), tên lớp / tệp (Tinh*.cs, Quet*.cs...), tên lệnh
   và hàm trong partial class Lenh (tiền tố có số phép tính để không trùng), layer TT_<NN>_*, tên file dữ liệu 03_DU_LIEU_TINH\\NN_*.json, tên test Thu<NN>_*.cs, cách khai phụ thuộc,
   cách đăng ký phép tính (phản chiếu), cách dùng quét / vẽ / thuyết minh / nút ? (trỏ mục của B1F_khung.md, ví dụ lấy từ 16), lệnh chạy 3 script với ACAD_DIR, điều KHÔNG được làm.
3. Chạy lại test của 16 bằng script mới (đơn lẻ, danh sách, chạy song song 2 bản) + chay_thu.ps1 của worktree: TAT CA DAT. Commit CHỈ file bạn sửa
   (git -C "${WT}" commit -- <đường dẫn>), message ASCII bắt đầu "Tinh toan PCCC: ", dòng cuối "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>".
Trả về theo schema (bao_cao = ${BC}\\B2_0_quy_uoc.md).`

const pHopNhat = (tom) => `${NGU_CANH}
${MOI_TRUONG}
VIỆC: HỢP NHẤT BƯỚC 2 (giờ chỉ còn bạn sửa worktree ${WT}). Kết quả 12 chuỗi phép tính: ${JSON.stringify(tom).slice(0, 6000)}
Báo cáo từng phép tính: ${BC}\\B2_<NN>_*.md.
1. Chạy thu_tinh_toan.ps1, bien_dich_thu.ps1, thu_cad_tinh.ps1 KHÔNG -PhepTinh (tất cả) + ${WT}\\07_CAD\\04_KIEM_THU\\chay_thu.ps1 + thu_mcp.ps1. Sửa đụng độ giữa các phép tính
   (trùng tên, phụ thuộc thiếu, phép tính này phá phép tính kia) — sửa tối thiểu, đúng quy ước B2_0, không đổi công thức.
2. ĐỀ XUẤT SỬA KHUNG của các phép tính (báo cáo B2_<NN>_ma.md): làm những đề xuất mà ≥ 2 phép tính cần hoặc mà thiếu thì phép tính sai; khi đã có trong khung thì bỏ bản tạm trong
   thư mục phép tính cho gọn (test phải vẫn đạt). Đề xuất không làm: ghi lý do.
3. Commit TỪNG phép tính riêng (thư mục NN_*, 01_TRI_THUC_TINH\\NN_*.md, 03_DU_LIEU_TINH\\NN_*.json, 04_KIEM_THU_TINH\\Thu<NN>_*), rồi một commit khung; message ASCII
   "Tinh toan PCCC: phep tinh NN <ten> (...)", dòng cuối "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>". Phép tính bị bỏ / còn CHẶN: vẫn commit phần đã có nếu biên dịch
   được và ghi rõ trong message; không biên dịch được thì để ngoài và báo.
4. Ghi ${BC}\\B2_hop_nhat.md: test toàn bộ, đụng độ đã sửa, đề xuất khung đã làm / không làm, commit, việc còn lại cho Bước 3 (tích hợp Lenh.cs, BangChinh, build.bat, LUAT.md...).
Trả về theo schema.`

const pReviewCuoi = (hn) => `${NGU_CANH}
${MOI_TRUONG}
VIỆC: REVIEW CUỐI BƯỚC 2 — phần HỢP NHẤT (chỉ đọc + chạy test; không sửa mã). Báo cáo ${BC}\\B2_hop_nhat.md; tóm tắt: ${hn ? hn.tom_tat : '(không có)'}.
Xét các commit của bước hợp nhất (git -C "${WT}" log; phần sửa khung + sửa đụng độ): sửa khung có phá phép tính nào, có giữ C# 5 / tách cad-ui, bản tạm đã bỏ có còn chỗ gọi;
chạy lại test toàn bộ (3 script không -PhepTinh) + chay_thu.ps1 + thu_mcp.ps1. Ghi ${BC}\\B2_review_cuoi.md. Trả về theo schema.`

const pSuaCuoi = (rv) => `${NGU_CANH}
${MOI_TRUONG}
VIỆC: SỬA theo review cuối Bước 2 (${BC}\\B2_review_cuoi.md). Mục: ${JSON.stringify((rv.chan || []).concat(rv.nen_sua || []))}
Worktree ${WT}; sửa, chạy lại test toàn bộ + chay_thu.ps1 + thu_mcp.ps1, commit (message ASCII "Tinh toan PCCC: ...", dòng cuối Co-Authored-By như trên), cập nhật ${BC}\\B2_hop_nhat.md
mục "Sau review cuối". Mục không đồng ý ghi lý do. Trả về theo schema.`

// ---------- dieu phoi ----------
const LIEN = (r) => (r.chan || []).map(x => Object.assign({ muc_do: 'CHAN' }, x)).concat((r.nen_sua || []).map(x => Object.assign({ muc_do: 'NEN_SUA' }, x)))

const chuoiTriThuc = async (pt) => {
  let tt = await agent(pTriThuc(pt), { label: `${pt.so}_tri_thuc`, phase: 'Tri thuc', schema: SCHEMA_TT, effort: 'high' })
  if (!tt) return { tt: null, sach: false, loi: [] }
  let loi = []
  for (let vong = 1; vong <= 3; vong++) {
    const ks = vong === 1
      ? await parallel([
          () => agent(pSoatTrich(pt, tt), { label: `${pt.so}_soat_trich`, phase: 'Soat tri thuc', schema: SCHEMA_KIEM, effort: 'high' }),
          () => agent(pSoatToan(pt, tt), { label: `${pt.so}_soat_toan`, phase: 'Soat tri thuc', schema: SCHEMA_KIEM, effort: 'high' }),
        ])
      : [await agent(pSoatLai(pt, tt, loi, vong - 1), { label: `${pt.so}_soat_lai_${vong - 1}`, phase: 'Soat tri thuc', schema: SCHEMA_KIEM, effort: 'high' })]
    const ok = ks.filter(Boolean)
    if (!ok.length) { log(`${pt.so}: agent soat tri thuc loi, giu loi vong truoc`); break }
    loi = ok.flatMap(k => k.loi || [])
    if (!loi.length) return { tt, sach: true, loi: [], vong }
    if (vong === 3) break
    const sua = await agent(pSuaTriThuc(pt, loi, vong), { label: `${pt.so}_tri_thuc_sua_${vong}`, phase: 'Soat tri thuc', schema: SCHEMA_TT, effort: 'high' })
    if (sua) tt = sua
  }
  const chan = loi.filter(l => l.muc_do === 'CHAN')
  if (chan.length) log(`${pt.so}: tri thuc con ${chan.length} muc CHAN sau 2 vong sua -> bo qua phan ma`)
  return { tt, sach: chan.length === 0, loi }
}

const hatang = agent(pHaTang, { label: '00_chuan_bi', phase: 'Chuan bi', schema: SCHEMA_MA, agentType: 'cad-lap-trinh' })
const xongMa = {}
const choMa = {}
for (const so of ['10', '13']) choMa[so] = new Promise(r => { xongMa[so] = r })

const chuoiMa = async (pt, tri) => {
  try {
    if (!tri.tt || !tri.sach) return { bo_qua: true }
    await hatang
    if (pt.phu_thuoc) await choMa[pt.phu_thuoc]
    const m = await agent(pMa(pt, tri), { label: `${pt.so}_ma`, phase: 'Ma', schema: SCHEMA_MA, agentType: 'cad-lap-trinh' })
    if (xongMa[pt.so]) xongMa[pt.so](true)
    if (!m) return { m: null, con_lai: [] }
    const rv = (await parallel([
      () => agent(pReviewMa(pt, m), { label: `${pt.so}_review_ma`, phase: 'Review', schema: SCHEMA_REVIEW, agentType: 'cad-review' }),
      () => agent(pReviewCongThuc(pt, m), { label: `${pt.so}_review_cong_thuc`, phase: 'Review', schema: SCHEMA_REVIEW, agentType: 'cad-review' }),
    ])).filter(Boolean)
    let muc = rv.flatMap(LIEN)
    let cuoi = m
    for (let vong = 1; vong <= 2 && muc.length; vong++) {
      const s = await agent(pSuaMa(pt, muc, vong), { label: `${pt.so}_sua_${vong}`, phase: 'Review', schema: SCHEMA_MA, agentType: 'cad-lap-trinh' })
      if (s) cuoi = s
      const xn = await agent(pXacNhan(pt, muc, vong), { label: `${pt.so}_xac_nhan_${vong}`, phase: 'Review', schema: SCHEMA_REVIEW, agentType: 'cad-review' })
      if (!xn) break
      muc = LIEN(xn)
    }
    return { m: cuoi, con_lai: muc }
  } finally {
    if (xongMa[pt.so]) xongMa[pt.so](false)
  }
}

const ketQua = await parallel(PT.map(pt => async () => {
  try {
    const tri = await chuoiTriThuc(pt)
    const ma = await chuoiMa(pt, tri)
    return { pt, tri, ma }
  } finally {
    // chuoi 10 / 13 hong o bat ky dau thi 11, 12 / 14, 15 van chay tiep (khong treo)
    if (xongMa[pt.so]) xongMa[pt.so](false)
  }
}))
const hatangKq = await hatang

const tom = ketQua.map((k, i) => {
  if (!k) return { so: PT[i].so, loi: 'chuoi hong' }
  const t = k.tri || {}, m = (k.ma || {}).m || {}
  return {
    so: k.pt.so,
    tri_thuc: t.tt ? t.tt.file_tri_thuc : null,
    tri_thuc_sach: !!t.sach,
    loi_tri_thuc_con: (t.loi || []).map(l => `${l.muc_do}: ${String(l.van_de).slice(0, 160)}`),
    hoan: t.tt ? t.tt.hoan : [],
    bo_qua_ma: !!(k.ma && k.ma.bo_qua),
    test: String(m.test || '').slice(0, 300),
    con_lai_review: ((k.ma || {}).con_lai || []).map(x => `${x.muc_do}: ${x.file || ''} ${String(x.van_de).slice(0, 160)}`),
    de_xuat_khung: m.de_xuat_khung || [],
    con_do: m.con_do || [],
  }
})

phase('Hop nhat')
const hn = await agent(pHopNhat(tom), { label: 'hop_nhat', phase: 'Hop nhat', schema: SCHEMA_MA, agentType: 'cad-lap-trinh' })
const rvc = hn ? await agent(pReviewCuoi(hn), { label: 'review_cuoi', phase: 'Hop nhat', schema: SCHEMA_REVIEW, agentType: 'cad-review' }) : null
let suaCuoi = null
if (rvc && ((rvc.chan || []).length || (rvc.nen_sua || []).length)) {
  suaCuoi = await agent(pSuaCuoi(rvc), { label: 'sua_cuoi', phase: 'Hop nhat', schema: SCHEMA_MA, agentType: 'cad-lap-trinh' })
}
return {
  chuan_bi: hatangKq ? { test: String(hatangKq.test).slice(0, 400), tom_tat: String(hatangKq.tom_tat).slice(0, 600) } : null,
  phep_tinh: tom,
  hop_nhat: hn ? { test: String(hn.test).slice(0, 600), tom_tat: String(hn.tom_tat).slice(0, 1200), con_do: hn.con_do } : null,
  review_cuoi: rvc ? { chan: rvc.chan.length, nen_sua: rvc.nen_sua.length, test: String(rvc.test).slice(0, 300) } : null,
  sua_cuoi: suaCuoi ? { test: String(suaCuoi.test).slice(0, 400), con_do: suaCuoi.con_do } : null,
}
