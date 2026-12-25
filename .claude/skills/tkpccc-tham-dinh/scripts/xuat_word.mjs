// Xuất "Kien_nghi_va_huong_dan_chinh_sua.docx" từ doi_chieu.json (khoá loai_ho_so, kien_nghi), form theo file mẫu người dùng giao 2026-12-25.
//   node xuat_word.mjs <doi_chieu.json> [-o ra.docx]
import { readFileSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { AlignmentType, BorderStyle, Document, Packer, PageOrientation, Paragraph, ShadingType, Table, TableCell, TableLayoutType, TableRow, TextRun, WidthType } from "docx";

const [file, ...them] = process.argv.slice(2);
if (!file) throw new Error("Cách dùng: node xuat_word.mjs <doi_chieu.json> [-o ra.docx]");
const ra = them[0] === "-o" ? them[1] : join(dirname(file), "Kien_nghi_va_huong_dan_chinh_sua.docx");
const dc = JSON.parse(readFileSync(file, "utf8"));
const hs = dc.loai_ho_so, ds = dc.kien_nghi;
if (!hs?.ten || !Array.isArray(ds)) throw new Error("doi_chieu.json thiếu loai_ho_so hoặc kien_nghi: chạy `bang_doi_chieu.py kiem` trước");

const chu = (text, x = {}) => new TextRun({ text, ...x });
const p = (children, x = {}) => new Paragraph({ spacing: { after: 60 }, ...x, children: [].concat(children).map((c) => (typeof c === "string" ? chu(c) : c)) });
const muc = (nhan, text) => p([chu(`${nhan}: `, { bold: true }), text]);
const tieuDe = (text) => p(chu(text, { bold: true, size: 24 }), { spacing: { before: 200, after: 80 }, keepNext: true });
const vien = { style: BorderStyle.SINGLE, size: 4, color: "000000" };
const bang = (rong, dau, dong) => {
  const hang = (o, dauBang) => new TableRow({
    tableHeader: dauBang, cantSplit: true,
    children: o.map((t, i) => new TableCell({
      width: { size: rong[i], type: WidthType.DXA }, margins: { top: 40, bottom: 40, left: 80, right: 80 },
      borders: { top: vien, bottom: vien, left: vien, right: vien },
      shading: dauBang ? { type: ShadingType.CLEAR, fill: "D9D9D9", color: "auto" } : undefined,
      children: String(t ?? "").split("\n").map((d) => p(chu(d, { bold: dauBang }), { spacing: { after: 0 }, alignment: dauBang ? AlignmentType.CENTER : undefined })),
    })),
  });
  return new Table({ width: { size: rong.reduce((a, b) => a + b), type: WidthType.DXA }, columnWidths: rong, layout: TableLayoutType.FIXED, rows: [hang(dau, true), ...dong.map((d) => hang(d, false))] });
};

const viTri = (m) => (m.to.length === m.trang.length ? m.trang.map((t, i) => `Tr. ${t} – ${m.to[i]}`).join("\n") : `Tr. ${m.trang.join(", ")} – ${m.to.join(", ")}`);
const nhom = (loai) => ds.filter((m) => m.loai === loai).map((m, i) => [`${loai === "KN" ? "" : loai}${i + 1}`, m]);
const COT = ["TT", "Trang gốc – Ký hiệu tờ", "Hệ thống", "Nội dung kiến nghị", "Căn cứ", "Hướng dẫn chỉnh sửa", "Ghi chú / thuyết minh mẫu"];
const phan = (ten, loai) => {
  const d = nhom(loai);
  return d.length ? [tieuDe(ten), bang([640, 1650, 1474, 4451, 2000, 3123, 1800], COT, d.map(([so, m]) => [so, viTri(m), m.he_thong, m.noi_dung, m.can_cu, m.sua, m.mau]))] : [];
};

const kt = hs.thanh_phan.includes("kien_truc"), ht = hs.thanh_phan.includes("he_thong");
const CONG_AN = "cơ quan Công an xét việc trang bị, bố trí, lắp đặt báo cháy, chữa cháy, đèn sự cố và loa, dụng cụ, điện PCCC (khoản 2 Điều 9 Nghị định 105/2025/NĐ-CP)";
const XAY_DUNG = "cơ quan chuyên môn về xây dựng thẩm định (Điều 6), công trình không thuộc thẩm quyền của cơ quan này thì chủ đầu tư tự thẩm định (khoản 1 Điều 8 Nghị định 105/2025/NĐ-CP)";
const phamVi = hs.ten === "THẨM DUYỆT ĐIỀU CHỈNH"
  ? "các nội dung điều chỉnh, cơ quan Công an xét theo khoản 3 Điều 46 Nghị định 105/2025/NĐ-CP. Phần không đề nghị điều chỉnh giữ nguyên theo hồ sơ đã duyệt (khoản 2 Điều 2 Thông tư 103/2025/TT-BCA)."
  : [ht && `phần hệ thống: ${CONG_AN}`, kt && `phần kiến trúc: ${XAY_DUNG}`].filter(Boolean).join("; ")
    + (kt ? "." : ". Hồ sơ không có bản vẽ kiến trúc nên không xét kiến trúc.")
    + (hs.ten === "THẨM ĐỊNH CẢI TẠO" ? " Chỉ xét khu vực trực tiếp cải tạo (khoản 3 Điều 2 Thông tư 103/2025/TT-BCA)." : "");
const TEN_CU = { tham_duyet: "thẩm duyệt", tham_dinh: "thẩm định", nghiem_thu: "nghiệm thu", gop_y: "góp ý" };
const cu = (hs.ho_so_cu ?? []).map((h) => `${TEN_CU[h.loai] ?? h.loai} số ${h.so}${h.ngay ? ` ngày ${h.ngay.split("-").reverse().join("/")}` : " (chưa đọc được ngày)"}`);
const np = nhom("NP");

const con = [
  p(chu("DANH SÁCH KIẾN NGHỊ VÀ HƯỚNG DẪN CHỈNH SỬA BẢN VẼ PCCC", { bold: true, size: 28 }), { alignment: AlignmentType.CENTER }),
  p(`Ngày lập: ${new Date().toLocaleDateString("vi-VN")} · Tổng số: ${nhom("KN").length} kiến nghị, ${nhom("KC").length} khuyến cáo`, { alignment: AlignmentType.CENTER }),
  muc("Bản vẽ đã đọc", `${dc.ban_ve_goc ?? dc.ban_ve ?? ""}`),
  muc("Loại hồ sơ", hs.ten + (hs.can_cu ? ` (${hs.can_cu})` : "") + (hs.vi_sao ? `. ${hs.vi_sao}` : "")),
  muc("Diện thẩm định", hs.dien),
  muc("Phạm vi xét", phamVi),
  muc("Hồ sơ đã duyệt nhắc trên bản vẽ", cu.length ? `${cu.join("; ")}.` : "không có."),
  p(chu("Kết quả do AI hỗ trợ rà soát, chỉ để tham khảo chỉnh sửa trước khi nộp hồ sơ; kỹ sư thiết kế chịu trách nhiệm kiểm tra lại.", { italics: true })),
  ...(hs.thay_doi?.length ? [tieuDe("NỘI DUNG THAY ĐỔI SO VỚI HỒ SƠ ĐÃ DUYỆT"),
    bang([567, 3000, 3600, 3600, 1571, 2800], ["TT", "Nội dung thay đổi", "Theo hồ sơ đã duyệt", "Theo bản vẽ mới", "Tờ", "Phải thẩm định lại theo, tại"],
      hs.thay_doi.map((t, i) => [i + 1, t.noi_dung, t.cu, t.moi, t.to, t.tham_dinh_lai]))] : []),
  ...phan("I. KIẾN NGHỊ CHỈNH SỬA", "KN"),
  ...phan("II. KHUYẾN CÁO – CẦN TỰ KIỂM TRA LẠI TRÊN BẢN VẼ (KC)", "KC"),
  ...phan("III. GÓP Ý TRÌNH BÀY (tham khảo)", "TB"),
  ...(np.length ? [tieuDe("IV. NGOÀI PHẠM VI THẨM ĐỊNH, CHỦ ĐẦU TƯ LƯU Ý"), p(`Các điểm về kiến trúc, xây dựng do ${XAY_DUNG}.`),
    bang([800, 2000, 8938, 3400], ["TT", "Trang gốc – Ký hiệu tờ", "Nội dung", "Căn cứ"], np.map(([so, m]) => [so, viTri(m), m.noi_dung, m.can_cu]))] : []),
];

const doc = new Document({
  styles: { default: { document: { run: { font: "Times New Roman", size: 22 } } } },
  sections: [{ properties: { page: { size: { width: 11906, height: 16838, orientation: PageOrientation.LANDSCAPE }, margin: { top: 850, bottom: 850, left: 850, right: 850 } } }, children: con }],
});
try {
  writeFileSync(ra, await Packer.toBuffer(doc));
} catch (e) {
  throw new Error(`không ghi được ${ra}: ${e.message}. File đang mở trong Word thì đóng lại hoặc dùng -o tên khác`);
}
console.log(JSON.stringify({ ok: true, docx: ra, kien_nghi: nhom("KN").length, khuyen_cao: nhom("KC").length, trinh_bay: nhom("TB").length, ngoai_pham_vi: np.length }));
