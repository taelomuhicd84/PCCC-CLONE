export const meta = {
  name: 'tinh-toan-pccc-buoc1',
  description: 'Buoc 1 plugin tinh toan PCCC: khung chung + phep tinh mau 16 (lap trinh, review, sua) song song chep nguyen van tri thuc K1-K4',
  phases: [
    { title: 'Khung chung', detail: 'cad-lap-trinh viet 05_NEN_TANG_TINH + 04_KIEM_THU_TINH + phep tinh 16, cad-review, sua' },
    { title: 'Tri thuc', detail: '4 agent chep nguyen van van ban con thieu vao 01_TRI_THUC goc (cay chinh)' },
  ],
}

// Chay: Workflow({scriptPath: "<duong dan file nay>"}). Moi duong dan la tuyet doi.
// May ADMIN (01/12 toi): AutoCAD 2021 o o F:, khong co thu vien PDF quy chuan D:\$.4. QC - TCVN (o may HP) -> tri thuc lay tu kho FP.
const ROOT = 'C:\\Users\\ADMIN\\OneDrive\\1_Claude\\1_TKPCCC'
const ACAD = 'F:\\Autodesk\\AutoCAD 2021'
const WT = ROOT + '\\07_CAD\\.claude\\worktrees\\tinh-toan-pccc'
const DA = '\\07_CAD\\19_TINH_TOAN_PCCC'
const KS = ROOT + DA + '\\00_QUAN_LY_DU_AN\\khao_sat'
const BC = ROOT + DA + '\\00_QUAN_LY_DU_AN\\bao_cao'
const QC = 'D:\\$.4. QC - TCVN'

const NGU_CANH = `Ngữ cảnh: người dùng (kỹ sư PCCC, nói tiếng Việt) giao làm plugin AutoCAD TÍNH TOÁN PCCC, dự án con ${ROOT}${DA}.
Đọc luật riêng ${ROOT}${DA}\\CLAUDE.md (5 lưu ý: thư mục đánh số; công thức + trích điều khoản nguyên văn; nút ? mỗi hạng mục; QUÉT CHỌN VÙNG trên AutoCAD
thay nhập tay; dùng tri thức repo + kho FP) và kế hoạch ${ROOT}${DA}\\00_QUAN_LY_DU_AN\\KE_HOACH.md (thiết kế khung đã chốt). Báo cáo khảo sát: ${KS}\\*.md.
Không viết trị số quy chuẩn theo trí nhớ. Nếu ngữ cảnh của bạn vượt khoảng 350k token: dừng ở việc gần nhất, ghi báo cáo (dở ở đâu, bước tiếp cụ thể).`

const MA = `Bạn là phiên DUY NHẤT sửa mã trong worktree ${WT} (nhánh git tinh-toan-pccc). Cây chính ${ROOT} có phiên khác đang sửa 07_KIEN_TRUC, 09_PCCC,
chay_thu.ps1, README: KHÔNG sửa file nào ở cây chính trừ file báo cáo được giao. Trong worktree chỉ tạo / sửa file dưới ${WT}${DA}\\ (không sửa Lenh.cs,
BangChinh.cs, build.bat, chay_thu.ps1, PackageContents.xml: việc tích hợp để Bước 3). Hàm có sẵn của plugin (07_KIEN_TRUC, 09_PCCC, 05_NEN_TANG...) chỉ GỌI, không sửa.
Commit trong worktree theo mốc nhỏ (git -C "${WT}" ...), message ASCII bắt đầu "Tinh toan PCCC: ", dòng cuối "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>".
Chạy chay_thu.ps1 trong worktree thì đặt biến môi trường TKPCCC_DU_LIEU=${ROOT} (bản vẽ thật không commit). Máy này cài AutoCAD 2021 ở ${ACAD} (không phải
C:\\Program Files): MỌI lệnh build / test (build.bat, chay_thu.ps1, thu_mcp.ps1, script mới) chạy với biến môi trường ACAD_DIR=${ACAD}; script mới viết phải đọc
$env:ACAD_DIR như chay_thu.ps1 dòng 4 (mặc định 'C:\\Program Files\\Autodesk\\AutoCAD 2021'). Bước 1 KHÔNG chạy thu_gui.ps1 (giao diện chỉ kiểm biên dịch; tích hợp ở Bước 3).`

const SCHEMA_MA = {
  type: 'object',
  properties: {
    bao_cao: { type: 'string' },
    commits: { type: 'array', items: { type: 'string' } },
    test: { type: 'string', description: 'kết quả từng script test: thu_tinh_toan, bien_dich_thu, thu_cad_tinh, chay_thu' },
    tom_tat: { type: 'string' },
    con_do: { type: 'array', items: { type: 'string' } },
  },
  required: ['bao_cao', 'commits', 'test', 'tom_tat', 'con_do'],
}
const MUC = { type: 'object', properties: { file: { type: 'string' }, dong: { type: 'string' }, van_de: { type: 'string' }, sua: { type: 'string' } }, required: ['file', 'van_de', 'sua'] }
const SCHEMA_REVIEW = {
  type: 'object',
  properties: {
    bao_cao: { type: 'string' },
    chan: { type: 'array', items: MUC },
    nen_sua: { type: 'array', items: MUC },
    ghi_chu: { type: 'array', items: { type: 'string' } },
    test: { type: 'string' },
  },
  required: ['bao_cao', 'chan', 'nen_sua', 'ghi_chu', 'test'],
}
const SCHEMA_TT = {
  type: 'object',
  properties: {
    files: { type: 'array', items: { type: 'string' } },
    tom_tat: { type: 'string' },
    chua_chep: { type: 'array', items: { type: 'string' } },
  },
  required: ['files', 'tom_tat', 'chua_chep'],
}

const VIEC_F = `${NGU_CANH}
${MA}
VIỆC 1F: KHUNG CHUNG + PHÉP TÍNH MẪU 16. Đọc trước: ${KS}\\A_kien_truc_plugin.md (cách thêm lệnh, giao diện, test, bẫy C# 5), ${KS}\\B_api_quet_vung.md
(hàm quét vùng có sẵn + 11 API đề xuất), mục ắc quy của ${KS}\\C4_dien_bao_chay.md, mẫu tri thức ${WT}${DA}\\01_TRI_THUC_TINH\\00_MAU_TRI_THUC.md.
Làm trong ${WT}${DA}\\ (đường dẫn dưới tính từ đây):
1. 05_NEN_TANG_TINH\\cad\\ (vào TKPCCC.Cad.dll, namespace TKPCCC.TinhToan cho mô hình; lệnh và bọc hàm cũ trong public partial class Lenh, tên bắt đầu TT_):
   - File Tinh*.cs THUẦN .NET (không Autodesk.*; được System.Drawing, System.Web.Extensions):
     TinhMoHinh.cs: PhepTinh trừu tượng (So, Ma, Ten, MoTa, FileTriThuc, ThamSoMacDinh(), Tinh(...)), ThamSo (mã, tên, ký hiệu, đơn vị, giá trị số / chữ / lựa chọn,
     mặc định, Nguon = BanVe | Nhap | MacDinh, CanCu), BangThamSo (cột + dòng, dùng cho danh sách thiết bị, phòng, điểm đường bơm...), BuocTinh (tên, công thức,
     số thay vào, kết quả, đơn vị, căn cứ), KiemTra (tên, yêu cầu, thực tế, Dat, căn cứ), CanCu (mã [C1], văn bản, điều, trích nguyên văn, nguồn file:dòng hoặc FP id),
     KetQuaTinh (bước, kiểm, lưới mô phỏng, đồ thị, kết luận), LuoiMoPhong, DoThi, DanhMucPhepTinh (tìm lớp con PhepTinh bằng phản chiếu, xếp theo số),
     SoVN (đọc số kiểu Việt Nam như docSoVN ở ${ROOT}\\04_BACKEND\\shared\\src\\bao_gia.ts: "1.200" = 1200, "3,5" = 3,5), DuLieuTinh (đọc JSON 03_DU_LIEU_TINH:
     biến môi trường TKPCCC_TT_DU_LIEU -> <thư mục DLL>\\tinh_toan\\ -> repo qua nguon_vat_tu.txt; cùng cách tìm file tri thức 01_TRI_THUC_TINH).
     TinhThuyetMinh.cs: KetQuaTinh -> HTML MỘT file in A4 được: bảng số liệu vào có cột Nguồn, các bước (công thức / thay số / kết quả / căn cứ), bảng kiểm
     ĐẠT / KHÔNG ĐẠT tô màu, hình base64, mục căn cứ trích nguyên văn, kết luận.
     TinhHinhAnh.cs: PNG bản đồ màu (lưới giá trị + đa giác phòng + điểm thiết bị + chú giải + ngưỡng + ô không đạt) và PNG đồ thị (nhiều đường, trục, nhãn, điểm làm việc).
     TinhHinhHoc.cs: diện tích, trọng tâm, điểm trong đa giác, khoảng cách điểm - đoạn, khoảng cách nhỏ nhất hai đa giác, giao đoạn, lưới điểm trong đa giác.
   - File Autodesk: QuetVung.cs (bọc API quét: QuetChon có lọc + pickfirst, PhongTaiDiem, PhongTrongVung kèm tên phòng là chữ bên trong, ThietBiTrongVung theo mã
     (MaThietBi / Duyet, cả block lồng), DemTrongVung, ChieuDaiTuyen, ChuTrongVung, KhoangCachDaGiac, GhiKetQua XData; đơn vị qua HeSoMet), VeKetQua.cs (Table kết quả
     theo mẫu BangMb.cs, bản đồ màu Hatch SOLID theo ô + chú giải, đồ thị polyline + chữ, layer TT_*), LenhTinhToan.cs (PCCC_TINHTOAN: có UI.dll thì mở bảng
     qua phản chiếu, không có thì chạy dòng lệnh; PCCC_TT_QUET, PCCC_TT_VE cho bảng giao diện gửi lệnh qua GiaoDien.GuiLenh và đọc biến tĩnh khi AutoCAD rảnh
     như BangBoTri.cs:345; PCCC_TT_THU <số> <file json> cho test: không hỏi, quét cả bản vẽ, tính bằng mặc định, ghi JSON kết quả). Bọc lệnh bằng Chay(...).
2. 05_NEN_TANG_TINH\\ui\\ (TKPCCC.UI.dll, được acmgd): BangTinhToan.cs (PaletteSet "Tính toán PCCC": thẻ từng phép tính nhóm theo số, nút Tính + nút ?),
   FormPhepTinh.cs (bảng chung, không chặn AutoCAD: lưới tham số có cột Nguồn + Căn cứ (tooltip), ô thiếu số tô vàng, tab bảng tham số, tab Kết quả tô màu
   ĐẠT / KHÔNG ĐẠT, tab Hình; nút Quét vùng, Tính, Ghi bảng, Mô phỏng, Thuyết minh, ?; nút Tính gọi BanQuyen.ChoChay()), XemHuongDan.cs (md -> HTML trong
   WebBrowser, mẫu BangTraCuu.cs). Widget và màu theo 05_NEN_TANG\\ui\\GiaoDien.cs. Thuyết minh lưu <thư mục DWG>\\TKPCCC_TinhToan\\ rồi mở.
3. 04_KIEM_THU_TINH\\ (KHÔNG đặt file .cs thử trong thư mục tên cad hay ui; .ps1 chỉ chữ ASCII):
   thu_tinh_toan.ps1 [-PhepTinh NN] (csc ra exe từ mọi Tinh*.cs + ChayThu.cs + Thu*.cs, in DAT / KHONG DAT từng ca, cuối "TAT CA DAT"), ChayThu.cs (tìm lớp Thu* có
   hàm Chay bằng phản chiếu), bien_dich_thu.ps1 [-PhepTinh NN] (biên dịch TKPCCC.Cad.dll + TKPCCC.UI.dll ra thư mục tạm từ glob như build.bat nhưng trong
   19_TINH_TOAN_PCCC chỉ lấy 05_NEN_TANG_TINH + phép tính NN: các agent làm song song không vấp mã dở của nhau), thu_cad_tinh.ps1 [-PhepTinh NN]
   (accoreconsole: nạp DLL + DLL thử riêng dựng bản vẽ thử bằng mã, chạy PCCC_TT_THU, so JSON với đáp số).
4. Phép tính mẫu 16_AC_QUY_BAO_CHAY: cad\\TinhAcQuy.cs (thuần) + cad\\QuetAcQuy.cs (đếm thiết bị báo cháy trong vùng chọn, lấy dòng thường trực / báo động từ
   03_DU_LIEU_TINH\\thiet_bi_ky_thuat.json, thiếu thì để người dùng nhập, ô tô vàng); 01_TRI_THUC_TINH\\16_AC_QUY_BAO_CHAY.md theo khuôn mẫu, NGUYÊN VĂN TCVN 7568-14:2025
   5.13 và Phụ lục C chép từ ${ROOT}\\01_TRI_THUC\\07_BAO_CHAY\\tcvn7568-14-2025.md (dòng 593, 647-673; công thức C.2 bị vỡ chữ: chỉ dùng C.1, ghi chú điều đó);
   đối chiếu lõi có sẵn ${ROOT}\\07_CAD\\09_PCCC\\04_SO_DO_NGUYEN_LY\\cad\\SoDo.cs:653-701 nhưng KHÔNG sửa SoDo.cs; 03_DU_LIEU_TINH\\thiet_bi_ky_thuat.json (khung theo
   mã vật tư: dòng thường trực, dòng báo động (mA), dB @ 1 m, cd, hệ số K...; giá trị để TRỐNG, "nguon": "chưa có catalogue" - không bịa số); 04_KIEM_THU_TINH\\Thu16_AcQuy.cs
   (ví dụ tính tay của báo cáo C4: 8,2057 Ah, thêm ca biên).
5. Kiểm: thu_tinh_toan.ps1, bien_dich_thu.ps1 -PhepTinh 16, thu_cad_tinh.ps1 -PhepTinh 16 và ${WT}\\07_CAD\\04_KIEM_THU\\chay_thu.ps1 phải ra TAT CA DAT.
6. Ghi báo cáo ${BC}\\B1F_khung.md: file đã tạo, API khung (chữ ký, cách một phép tính mới dùng khung: đủ để 12 agent sau viết phép tính mà không hỏi lại),
   test, commit, phần còn dở. Trả về theo schema.`

const reviewF = (f) => `${NGU_CANH}
VIỆC REVIEW 1F (chỉ đọc + chạy test, không sửa mã). Worktree ${WT} nhánh tinh-toan-pccc, khoảng commit 8cb5366..HEAD, thư mục ${WT}${DA}.
Báo cáo của người viết: ${BC}\\B1F_khung.md. Tóm tắt: ${f ? f.tom_tat : '(không có)'}.
Soát: đúng thiết kế đã chốt trong KE_HOACH.md; C# 5; cad/ không dùng acmgd; Tinh*.cs không Autodesk; lệnh PCCC_TT_* đúng mẫu A (Chay, khoá tài liệu, đơn vị
HeSoMet); giao diện không chặn AutoCAD, đọc số kiểu Việt Nam; công thức ắc quy khớp nguyên văn C.1 (đọc lại ${ROOT}\\01_TRI_THUC\\07_BAO_CHAY\\tcvn7568-14-2025.md);
trích dẫn trong 16_AC_QUY_BAO_CHAY.md đúng nguyên văn và đúng dòng; không có trị số bịa trong thiet_bi_ky_thuat.json; test thật sự kiểm (không phải luôn đạt);
API khung đủ cho 12 phép tính sau (bảng tham số, lưới mô phỏng, đồ thị, quét phòng / thiết bị / ống). Chạy lại thu_tinh_toan.ps1, bien_dich_thu.ps1 -PhepTinh 16,
thu_cad_tinh.ps1 -PhepTinh 16, chay_thu.ps1 (biến môi trường TKPCCC_DU_LIEU=${ROOT}, ACAD_DIR=${ACAD}: máy này cài AutoCAD 2021 ở ổ F). Ghi ${BC}\\B1F_review.md (CHẶN / NÊN SỬA / GHI CHÚ, mỗi mục file:dòng + cách sửa).`

const suaF = (rv) => `${NGU_CANH}
${MA}
VIỆC SỬA 1F theo review ${BC}\\B1F_review.md. Sửa mọi mục CHẶN và NÊN SỬA (danh sách: ${JSON.stringify((rv.chan || []).concat(rv.nen_sua || []))}).
Mục nào không đồng ý thì ghi lý do trong báo cáo, không bỏ qua im lặng. Chạy lại đủ 4 test, commit, cập nhật ${BC}\\B1F_khung.md (mục "Sau review").`

const TT_CHUNG = `${NGU_CANH}
VIỆC CHÉP NGUYÊN VĂN TRI THỨC (luật repo: tri thức chép nguyên văn vào ${ROOT}\\01_TRI_THUC\\<NN_HANG_MUC>\\, không viết theo trí nhớ, giữ tên file có sẵn).
Ghi file MỚI ở cây chính ${ROOT} (không commit: phiên chính commit sau). Không sửa file mã nào. Chỉ chép những điều, bảng, công thức, phụ lục CẦN cho plugin
(xem báo cáo khảo sát của nhóm), không chép cả văn bản. Tiêu chuẩn nước ngoài (EN, BS, NFPA, ASHRAE, SP): chỉ trích ngắn công thức, định nghĩa ký hiệu,
số điều + trang, bằng ngôn ngữ gốc kèm dịch nghĩa.
NGUỒN (máy đang chạy KHÔNG có thư viện PDF ${QC}: thư viện đó ở máy HP; báo cáo khảo sát nhắc tên file / trang PDF ở đó chỉ để biết cần mục nào). Thứ tự:
(1) kho FP (nạp công cụ bằng ToolSearch "fp knowledge laws"): mcp__fp__knowledge_search tìm mục văn bản (id dạng "vb:<mã văn bản>#<mục>", kind "official" =
chữ của văn bản) rồi mcp__fp__knowledge_get lấy đủ chữ từng mục; mcp__fp__laws_search / laws_get CSDL pccc (quote nguyên văn + confidence);
(2) file đã có trong repo ${ROOT}\\01_TRI_THUC, ${ROOT}\\02_DIEU_KHOAN, bản repo cũ D:\\1_Claude\\TKPCCC\\knowledge\\ (cũng là chép từ văn bản: ghi nguồn gốc của nó).
Bảng tính Excel ở Google Drive KHÔNG phải nguồn trị số. Mỗi đoạn chép ghi nguồn: FP id + confidence (hoặc file:dòng), số điều / bảng / trang nếu FP có.
Chữ hỏng trong nguồn (công thức vỡ, ký hiệu mất): KHÔNG đoán; ghi "[CHƯA CÓ NGUYÊN VĂN: cần PDF gốc, thư viện ${QC} ở máy HP, file + trang ...]" và đưa vào
chua_chep. Soát mọi con số hai lần với nguồn; hai nguồn lệch nhau thì ghi cả hai và chỗ lệch.
Đầu mỗi file: tiêu đề, văn bản + năm + hiệu lực (nếu biết), nguồn, phạm vi đã chép, phần chưa chép (cần PDF gốc). Trả về theo schema.`

const VIEC_K = [
  { key: 'K1_tcvn7336', prompt: `${TT_CHUNG}
K1: TCVN 7336:2021 (sprinkler, drencher, bọt): các điều 5.1–5.8, Bảng 1, Bảng 2, Phụ lục A (phân nhóm nguy cơ), Phụ lục B (tính thủy lực, gồm Bảng B.1–B.3),
Phụ lục C (bọt nở cao) — nguồn theo mục NGUỒN ở trên (báo cáo ${KS}\\C1_nuoc_bom.md ghi mục cần). Ghi vào ${ROOT}\\01_TRI_THUC\\08_CHUA_CHAY_NUOC\\tcvn-7336-2021-*.md
(chia file theo phần). Sửa đường dẫn hỏng "runner/cache" ở dòng 2 của ${ROOT}\\01_TRI_THUC\\08_CHUA_CHAY_NUOC\\kiem-bang-tinh-thuy-luc-7336.md trỏ sang file mới.` },
  { key: 'K2_qcvn06', prompt: `${TT_CHUNG}
K2: QCVN 06:2022/BXD + sửa đổi 1:2023: Phụ lục C (phân hạng nguy hiểm cháy nổ, Bảng C.1, ngưỡng tải trọng cháy C1–C4, hạng nhà A–E), Phụ lục E (khoảng cách
phòng cháy: Bảng E.1, E.2, E.3, E.4a, E.4b kèm chú thích), Phụ lục D (bảo vệ chống khói, nguyên văn đầy đủ D.1–D.12), điều 3.1.10, 3.4.8, 3.4.10 (kèm mô tả
Hình I.7, I.8). Nguồn theo mục NGUỒN ở trên, lấy bản ĐÃ hợp nhất sửa đổi 1:2023 (FP ghi bản nào thì ghi theo; lệch với file repo thì ghi cả hai).
Ba điểm nghi ở báo cáo ${KS}\\C3_cong_trinh_thoat_nan.md (Bảng E.4b ô "2.5", Bảng 16 hai hàng "1/4 chu vi", chú thích 3 Bảng E.2 bị cắt): đối chiếu FP, chưa chắc
thì để nguyên điểm nghi trong chua_chep (cần docx / PDF gốc ở máy HP).
Ghi: ${ROOT}\\01_TRI_THUC\\04_NGAN_CHAY_CHIU_LUA\\qcvn06-phu-luc-c.md, ${ROOT}\\01_TRI_THUC\\03_GIAO_THONG_CUU_NAN\\qcvn06-phu-luc-e.md,
${ROOT}\\01_TRI_THUC\\06_CHONG_KHOI\\qcvn06-phu-luc-d.md (nguyên văn, khác bản rút gọn 02_DIEU_KHOAN\\06_CHONG_KHOI\\MOD_chong_khoi_PL_D.md), điều 3.x vào file hợp hạng mục.` },
  { key: 'K3_khoi', prompt: `${TT_CHUNG}
K3: chống khói. TCVN 5687:2024 Phụ lục H (tính lưu lượng khói), G.7, mục 7 (7.1–7.14, đủ 7.8 a–c, 7.14 d–h) và 6.8.6 c–d: lớp chữ PDF hỏng, phải đọc ảnh / OCR;
ghi chỗ nghi lỗi in (công thức H.5 số hạng ρv², "γv = 4 N/m3"). BS EN 12101-6:2005 Phụ lục A (rò rỉ 0,83·Ae·ΔP^(1/R), lực mở cửa A.26, van xả áp A.25; ghi chỗ
in sai A.3, A.25). ASHRAE 2001 Fundamentals ch.34 (Darcy, Altshul–Tsal, Re, Dh = 4A/P; bảng hệ số cục bộ C0 chỉ trích các phụ kiện thường dùng: cút, tê, côn,
miệng hút, van). QCVN 13:2018/BXD phần hút khói gara. SP 7.13130.2013 các điều plugin cần (trích ngắn, tiếng Nga + dịch). Nguồn theo mục NGUỒN ở trên
(báo cáo ${KS}\\C2_khoi_thong_gio.md ghi mục cần; văn bản nước ngoài FP không có thì ghi đủ vào chua_chep, KHÔNG viết theo trí nhớ). Ghi vào ${ROOT}\\01_TRI_THUC\\06_CHONG_KHOI\\ (tcvn-5687-2024-*.md, en-12101-6-phu-luc-a.md, ashrae-2001-ch34-ong-gio.md, qcvn13-2018-hut-khoi.md, sp7-13130-2013-trich.md).` },
  { key: 'K4_den_bao_chay', prompt: `${TT_CHUNG}
K4: TCVN 13456:2022 (đèn chiếu sáng sự cố, đèn chỉ dẫn thoát nạn): mục 4.5, 4.6, 5.1.1–5.1.6, Bảng 1 kèm câu áp góc 60–90°, 5.2.1–5.2.9 và các mục độ rọi,
độ đồng đều, thời gian, khoảng cách nhìn biển — nguồn theo mục NGUỒN ở trên (FP knowledge vb:* + laws verified), ghi rõ nguồn là FP + chỗ lỗi chép ("lỗi" thay "lõi" ở 5.1.3).
Ghi ${ROOT}\\01_TRI_THUC\\09_DEN_LOA_SU_CO\\tcvn-13456-2022.md. Thêm: TCVN 7568-14:2025 Phụ lục C công thức C.2 (dòng nạp) bị vỡ chữ trong
${ROOT}\\01_TRI_THUC\\07_BAO_CHAY\\tcvn7568-14-2025.md: tìm bản lành trong FP; có thì sửa đúng chỗ (chỉ đoạn C.2, ghi nguồn FP id); không có thì để nguyên, ghi chua_chep (cần PDF gốc). Báo cáo ${KS}\\C4_dien_bao_chay.md có chi tiết.` },
]

const chuoiF = async () => {
  phase('Khung chung')
  const f = await agent(VIEC_F, { label: '1F_khung_lap_trinh', phase: 'Khung chung', schema: SCHEMA_MA, agentType: 'cad-lap-trinh' })
  if (!f) return { f: null }
  const rv = await agent(reviewF(f), { label: '1F_review', phase: 'Khung chung', schema: SCHEMA_REVIEW, agentType: 'cad-review' })
  if (!rv) return { f, rv: null }
  if (!(rv.chan || []).length && !(rv.nen_sua || []).length) return { f, rv, sua: null }
  const sua = await agent(suaF(rv), { label: '1F_sua', phase: 'Khung chung', schema: SCHEMA_MA, agentType: 'cad-lap-trinh' })
  return { f, rv, sua }
}

const kq = await parallel([
  chuoiF,
  ...VIEC_K.map(v => () => agent(v.prompt, { label: v.key, phase: 'Tri thuc', schema: SCHEMA_TT, effort: 'high' })),
])
return {
  khung: kq[0],
  tri_thuc: VIEC_K.map((v, i) => ({ viec: v.key, ...(kq[i + 1] || { files: [], tom_tat: 'AGENT LOI / BI BO', chua_chep: [] }) })),
}
