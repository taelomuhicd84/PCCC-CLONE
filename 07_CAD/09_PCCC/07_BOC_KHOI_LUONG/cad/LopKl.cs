// Layer mẫu của bóc khối lượng: bảng đang dùng (bản gốc khoi_luong.json chồng bảng lop_day của CaiDat), đổi tên, tạo vào bản vẽ, đổi cả bộ tên; lệnh PCCC_KL_LAYER. C# 5.
// Mã là khoá, tên layer đổi thoải mái. Tên cũ khác PCCC_<mã> ghi vào BoDuLieu.GanLop để bản vẽ cũ vẫn đếm; PCCC_<mã> thì lúc nào cũng được nhận.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.KhoiLuong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_KL_LAYER")] public void LenhKlLayer() { Chay(KL_LenhLayer); }

        /// Layer phụ của plugin (vùng, nhãn, kích thước, sơ đồ…): nhiều lệnh tìm theo đúng tên, không cho đổi tên, không cho đặt trùng, không cho gán mã.
        static readonly Regex KL_LOP_PHU = new Regex(@"^(0|Defpoints|PCCC_(VUNG.*|LOAITRU|XEM_TRUOC|SOAT|KT|NHAN|BC_TIA|KHOANG_M2|DAM.*|BANG|SO|ZONE|THOAT_NAN|KIEM.*|SODO.*|TT_.*))$", RegexOptions.IgnoreCase);
        static bool KL_LopPhu(string lop) { return KL_LOP_PHU.IsMatch(lop) || lop.Equals(CaiDat.DimLop(), StringComparison.OrdinalIgnoreCase); }

        static bool KL_CungMa(string a, string b) { return CaiDat.BoHe(a).Equals(CaiDat.BoHe(b), StringComparison.OrdinalIgnoreCase); }
        static bool KL_Cung(string a, string b) { return a.Equals(b, StringComparison.OrdinalIgnoreCase); }

        /// Bảng layer mẫu đang dùng, mỗi mã một dòng (bản sao, sửa thoải mái rồi đưa KL_LuuLopMau).
        public static List<LopMauKl> KL_DsLopMau()
        {
            List<string[]> bang = CaiDat.LopDay();
            return KL_DuLieu().LopMau.Select(delegate(LopMauKl g)
            {
                string[] r = bang.FirstOrDefault(x => KL_CungMa(x[5], g.Ma));
                return new LopMauKl { Ma = g.Ma, Nhom = g.Nhom, GhiChu = g.GhiChu, BoTen = g.BoTen, Ten = r != null ? r[0] : g.Ten, Mau = r != null ? r[1] : g.Mau, KieuNet = r != null ? r[2] : g.KieuNet };
            }).ToList();
        }

        /// {tên, màu, kiểu nét} của layer mẫu theo tên; null = không phải layer mẫu, hoặc thiếu khoi_luong.json (lệnh vẽ vẫn chạy như trước).
        static string[] KL_DongLopMau(string ten)
        {
            try { return KL_DsLopMau().Where(l => KL_Cung(l.Ten, ten)).Select(l => new[] { l.Ten, l.Mau, l.KieuNet }).FirstOrDefault(); }
            catch (System.IO.IOException) { return null; }
        }

        /// Ghi các dòng đã sửa vào bảng layer và áp ngay vào bản vẽ đang mở (đổi tên, màu, kiểu nét của layer có sẵn). Dòng không có trong ds giữ nguyên.
        public static string KL_LuuLopMau(List<LopMauKl> ds) { return KL_ApLop(ds, false); }

        /// caMau: đổi cả bộ, trả về gốc: layer trong bản vẽ lấy màu, nét của bảng dù bảng không đổi màu (PCCC_ONG tạo layer màu khác bảng); không thì giữ màu bản vẽ.
        static string KL_ApLop(List<LopMauKl> ds, bool caMau)
        {
            List<string[]> daDoi = new List<string[]>(); // {tên cũ, tên mới} của layer có trong bản vẽ
            string loi = KL_Lam(delegate(Document doc, Transaction tr)
            {
                Database db = doc.Database;
                BoDuLieu d = KL_DuLieuGhi();
                List<LopMauKl> cu = KL_DsLopMau();
                List<LopMauKl> moi = cu.Select(c => ds.FirstOrDefault(x => KL_CungMa(x.Ma, c.Ma)) ?? c).ToList();
                List<int> doi = Enumerable.Range(0, cu.Count).Where(i => moi[i].Ten != cu[i].Ten || moi[i].Mau != cu[i].Mau || !KL_Cung(moi[i].KieuNet, cu[i].KieuNet)).ToList();
                if (doi.Count == 0) return "Layer mẫu không có gì đổi.";
                List<string[]> bang = CaiDat.LopDay();
                foreach (int i in doi)
                {
                    KL_KiemLop(moi[i], cu[i], cu, moi, bang);
                    if (!KL_Cung(moi[i].Ten, cu[i].Ten)) KL_KiemGan(d.GanLop, cu[i].Ten, moi[i].Ten, moi[i].Ma, KL_LopCu(d, moi[i]), "layer");
                }

                List<string> thieuNet = new List<string>(); int doiTen = 0, gop = 0; bool sua = false;
                foreach (int i in doi)
                {
                    LopMauKl m = moi[i], c = cu[i];
                    LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
                    bool daCo = !KL_Cung(m.Ten, c.Ten) && lt.Has(m.Ten);
                    if (lt.Has(c.Ten))
                    {
                        if (m.Ten != c.Ten) daDoi.Add(new[] { c.Ten, m.Ten });
                        if (daCo) { KL_ChuyenLop(db, tr, lt[c.Ten], lt[m.Ten]); gop++; }
                        else
                        {
                            LayerTableRecord l = (LayerTableRecord)tr.GetObject(lt[c.Ten], OpenMode.ForWrite);
                            if (m.Ten != c.Ten) { l.Name = m.Ten; doiTen++; }
                            if (caMau || m.Mau != c.Mau) l.Color = Color.FromColorIndex(ColorMethod.ByAci, short.Parse(m.Mau));
                            if (caMau || !KL_Cung(m.KieuNet, c.KieuNet)) l.LinetypeObjectId = KL_Net(db, tr, m.KieuNet, thieuNet);
                        }
                    }
                    string[] r = bang.FirstOrDefault(x => KL_CungMa(x[5], m.Ma));
                    if (r == null) { r = new[] { "", "", "", m.Nhom, m.GhiChu, m.Ma }; bang.Add(r); }
                    r[0] = m.Ten; r[1] = m.Mau; r[2] = m.KieuNet; r[5] = m.Ma;
                    LopMauKl g = d.LopMau.First(x => x.Ma == m.Ma);
                    bool veGoc = m.Ten == g.Ten && m.Mau == g.Mau && KL_Cung(m.KieuNet, g.KieuNet) && !CaiDat.LOP_MAC_DINH.Any(x => KL_Cung(x[0], m.Ten)); // y bản gốc: khỏi giữ dòng riêng
                    bang.RemoveAll(x => KL_Cung(x[0], m.Ten) && (x != r || veGoc));
                    if (KL_Cung(m.Ten, c.Ten)) continue;
                    foreach (string[] v in CaiDat.VAI_TRO) if (KL_Cung(CaiDat.Doc("day_" + v[0], ""), c.Ten)) CaiDat.Luu("day_" + v[0], m.Ten); // dây theo vai trò (trang Báo cháy) lưu tên layer
                    KL_MangKhoa(d.GanLop, c.Ten, m.Ten, m.Ma, KL_LopCu(d, m)); sua = true; // gán riêng theo màu, kiểu nét và Không đếm đi theo tên mới
                    string gan;
                    if (d.GanLop.TryGetValue(m.Ten, out gan) && gan == m.Ma) d.GanLop.Remove(m.Ten); // tên đang dùng thì bảng layer mẫu đã biết mã
                    if (m.Ma.StartsWith("he:", StringComparison.Ordinal)) continue; // thiết bị đếm theo block, không theo layer
                    if (!KL_Cung(c.Ten, TIEN_TO_LAYER + m.Ma) && !d.GanLop.ContainsKey(c.Ten)) d.GanLop[c.Ten] = m.Ma;
                }
                if (sua) d.LuuRieng();
                CaiDat.LuuLopDay(bang);
                List<LopMauKl> sau = KL_DsLopMau(); // CaiDat.Luu nuốt lỗi ghi: đọc lại cho chắc
                if (doi.Any(i => sau[i].Ten != moi[i].Ten || sau[i].Mau != moi[i].Mau)) throw new System.Exception("không ghi được bảng layer vào " + CaiDat.FileCaiDat);
                return "PCCC_KL_LAYER sua=" + doi.Count + " doi_ten=" + doiTen + " gop=" + gop + KL_CauThieuNet(thieuNet)
                    + (gop > 0 ? ". Bản vẽ có sẵn layer trùng tên mới: đã chuyển nét sang, layer tên cũ để trống" : "");
            });
            PhienKl p = loi == "" ? KL_Phien() : null;
            if (p == null) return loi;
            // Phiên đang mở theo tên mới: cửa sổ gán tiếp ở lưới dưới thì ghi đúng khoá.
            foreach (LopLa l in p.Lop) { string[] x = daDoi.FirstOrDefault(y => KL_Cung(y[0], l.Lop)); if (x != null) l.Lop = x[1]; }
            foreach (IGrouping<string, LopLa> g in p.Lop.GroupBy(l => l.Khoa, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).ToList())
                foreach (LopLa l in g.Skip(1).ToList()) { LopLa dau = g.First(); dau.SoNet += l.SoNet; dau.Met += l.Met; dau.Handle.AddRange(l.Handle); p.Lop.Remove(l); }
            return loi;
        }

        /// m.Ten là tên trước đây của chính mã này (tên gốc, hoặc tên đã nhớ khi đổi).
        static bool KL_LopCu(BoDuLieu d, LopMauKl m)
        {
            string gan;
            return KL_Cung(m.Ten, TIEN_TO_LAYER + CaiDat.BoHe(m.Ma)) || d.LopMau.Any(x => x.Ma == m.Ma && KL_Cung(x.Ten, m.Ten)) || d.GanLop.TryGetValue(m.Ten, out gan) && gan == m.Ma;
        }

        /// "" = bản vẽ đang mở có layer này; không thì câu lỗi.
        static string KL_ThieuLop(string lop)
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return "Chưa mở bản vẽ nào.";
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                bool co = ((LayerTable)tr.GetObject(doc.Database.LayerTableId, OpenMode.ForRead)).Has(lop);
                tr.Commit();
                return co ? "" : "Layer \"" + lop + "\" không còn trong bản vẽ (đã đổi tên hoặc xoá): bấm Bóc lại rồi gán lại.";
            }
        }

        static void KL_KiemLop(LopMauKl m, LopMauKl c, List<LopMauKl> cu, List<LopMauKl> moi, List<string[]> bang)
        {
            short mau;
            if (!short.TryParse(m.Mau, out mau) || mau < 1 || mau > 255) throw new System.Exception("layer " + m.Ten + ": màu phải là số 1–255 (đang là \"" + m.Mau + "\")");
            if (string.IsNullOrEmpty(m.KieuNet)) m.KieuNet = "Continuous";
            if (KL_Cung(m.Ten, c.Ten)) return;
            try { SymbolUtilityServices.ValidateSymbolName(m.Ten, false); }
            catch (System.Exception) { throw new System.Exception("tên layer \"" + m.Ten + "\" không hợp lệ (trống hoặc có ký tự < > / \\ \" : ; ? * | , = `)"); }
            if (KL_LopPhu(m.Ten)) throw new System.Exception("\"" + m.Ten + "\" là layer riêng của plugin hoặc của AutoCAD: đặt tên khác");
            string khac = cu.Concat(moi).Where(x => !KL_CungMa(x.Ma, m.Ma) && KL_Cung(x.Ten, m.Ten)).Select(x => x.Ma)
                .Concat(bang.Where(r => r[5] != "" && !KL_CungMa(r[5], m.Ma) && KL_Cung(r[0], m.Ten)).Select(r => r[5])).FirstOrDefault();
            if (khac != null) throw new System.Exception("tên \"" + m.Ten + "\" đang là layer của " + khac + ": đổi tên dòng đó trước");
        }

        /// Kiểu nét theo tên, chưa có thì nạp acadiso.lin; không có ở đâu thì nét liền và ghi tên vào thieu.
        static ObjectId KL_Net(Database db, Transaction tr, string net, List<string> thieu)
        {
            ObjectId id = TT_KieuNet(db, tr, net);
            if (!KL_Cung(((LinetypeTableRecord)tr.GetObject(id, OpenMode.ForRead)).Name, net) && !thieu.Contains(net)) thieu.Add(net);
            return id;
        }
        static string KL_CauThieuNet(List<string> thieu)
        {
            return thieu.Count == 0 ? "" : ". Bản vẽ và acadiso.lin không có kiểu nét " + string.Join(", ", thieu) + ": layer đó tạm dùng nét liền, nạp kiểu nét bằng LINETYPE rồi chọn lại";
        }

        /// Chuyển mọi đối tượng (kể cả trong block, thuộc tính) từ layer cu sang moi.
        static void KL_ChuyenLop(Database db, Transaction tr, ObjectId cu, ObjectId moi)
        {
            foreach (ObjectId bid in (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead))
            {
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(bid, OpenMode.ForRead);
                if (b.IsFromExternalReference || b.IsFromOverlayReference || b.IsDependent) continue;
                foreach (ObjectId id in b)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e == null) continue;
                    BlockReference br = e as BlockReference;
                    if (br != null)
                        foreach (ObjectId aid in br.AttributeCollection)
                            if (((Entity)tr.GetObject(aid, OpenMode.ForRead)).LayerId == cu) ((Entity)tr.GetObject(aid, OpenMode.ForWrite, false, true)).LayerId = moi;
                    if (e.LayerId == cu) ((Entity)tr.GetObject(id, OpenMode.ForWrite, false, true)).LayerId = moi; // mở được cả trên layer khoá
                }
            }
        }

        /// Đổi tên layer mẫu của mã trong bảng và trong bản vẽ đang mở.
        public static string KL_DoiTenLop(string ma, string ten)
        {
            return KL_SuaLop(delegate(LopMauKl l, LopMauKl goc) { if (!KL_CungMa(l.Ma, ma)) return false; l.Ten = (ten ?? "").Trim(); return true; }, "không có mã dây, ống " + ma, false);
        }

        /// Sửa bảng đang dùng rồi lưu. sua: (dòng đang dùng, dòng gốc) ⇒ có thuộc phần phải sửa không.
        static string KL_SuaLop(Func<LopMauKl, LopMauKl, bool> sua, string khongCo, bool caMau)
        {
            List<LopMauKl> ds;
            try
            {
                List<LopMauKl> goc = KL_DuLieu().LopMau;
                ds = KL_DsLopMau().Where(l => sua(l, goc.First(g => g.Ma == l.Ma))).ToList();
            }
            catch (System.Exception ex) { return ex.Message; }
            return ds.Count == 0 ? khongCo : KL_ApLop(ds, caMau);
        }

        static bool KL_VeGoc(LopMauKl l, LopMauKl goc) { l.Ten = goc.Ten; l.Mau = goc.Mau; l.KieuNet = goc.KieuNet; return true; }

        /// Đổi cả bộ tên: "PCCC_" = bản gốc; bộ khác ("$.") theo BoTen của từng mã, mã không có tên trong bộ đó thì giữ nguyên.
        public static string KL_BoTen(string bo)
        {
            if (bo == TIEN_TO_LAYER) return KL_SuaLop(KL_VeGoc, "", true);
            return KL_SuaLop(delegate(LopMauKl l, LopMauKl goc)
            {
                string s;
                if (!goc.BoTen.TryGetValue(bo, out s)) return false;
                string[] f = s.Split('|');
                l.Ten = f[0]; l.Mau = f[1]; l.KieuNet = f[2];
                return true;
            }, "không có bộ tên layer \"" + bo + "\"", true);
        }

        /// Tạo mọi layer mẫu bản vẽ chưa có; layer có sẵn giữ nguyên màu, nét của bản vẽ.
        public static string KL_TaoLop()
        {
            return KL_Lam(delegate(Document doc, Transaction tr)
            {
                Database db = doc.Database; int n = 0, co = 0; List<string> thieuNet = new List<string>();
                foreach (LopMauKl l in KL_DsLopMau())
                {
                    if (((LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead)).Has(l.Ten)) { co++; continue; }
                    ObjectId id = DamBaoLayer(db, tr, l.Ten, short.Parse(l.Mau));
                    ((LayerTableRecord)tr.GetObject(id, OpenMode.ForWrite)).LinetypeObjectId = KL_Net(db, tr, l.KieuNet, thieuNet);
                    n++;
                }
                return "PCCC_KL_LAYER tao=" + n + " co_san=" + co + KL_CauThieuNet(thieuNet);
            });
        }

        // ---------- lệnh PCCC_KL_LAYER ----------

        static void KL_LenhLayer()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            string viec = KL_HoiTuKhoa(ed, "Layer mẫu", "Gan", "Nhanhet", "Doiten", "Tao", "Boten", "Trave");
            if (viec == null) return;
            if (viec == "Tao") KL_Nem(KL_TaoLop());
            else if (viec == "Boten")
            {
                string bo = HoiChu(ed, "Bộ tên layer, gõ " + string.Join(" hoặc ", KL_DuLieu().LopMau.SelectMany(l => l.BoTen.Keys).Concat(new[] { TIEN_TO_LAYER }).Distinct()), false);
                if (!string.IsNullOrEmpty(bo)) KL_Nem(KL_BoTen(bo.Equals(TIEN_TO_LAYER, StringComparison.OrdinalIgnoreCase) ? TIEN_TO_LAYER : bo));
            }
            else if (viec == "Nhanhet")
            {
                int n = 0;
                foreach (LopLa l in KL_PhienCo().Lop.Where(x => !x.DaGan && x.GoiY.Chac >= GoiY.NGUONG && KL_DuLieu().Tim(x.GoiY.Ma) != null).ToList()) { KL_Nem(KL_GanLop(l, l.GoiY.Ma)); n++; }
                ed.WriteMessage("\n[TKPCCC] PCCC_KL_LAYER nhan=" + n);
            }
            else if (viec == "Gan") KL_GanLopChon(doc);
            else
            {
                string ma = HoiChu(ed, viec == "Trave" ? "Mã cần trả về tên, màu gốc (Enter = tất cả)" : "Mã của layer cần đổi tên (vd ONG_DN25, DAY_BC, he:BC)", false);
                if (ma == null || ma == "" && viec == "Doiten") return;
                if (viec == "Trave") { KL_Nem(ma == "" ? KL_BoTen(TIEN_TO_LAYER) : KL_SuaLop((l, goc) => KL_CungMa(l.Ma, ma) && KL_VeGoc(l, goc), "không có mã dây, ống " + ma, true)); return; }
                string ten = HoiChu(ed, "Tên layer mới (đang là \"" + CaiDat.TenLop(ma) + "\")", true);
                if (!string.IsNullOrEmpty(ten)) KL_Nem(KL_DoiTenLop(ma, ten));
            }
        }

        static void KL_GanLopChon(Document doc)
        {
            ObjectId[] chon = KL_Chon(doc.Editor, "Chọn nét ống, dây trên các layer cần gán mã", "LINE,ARC,LWPOLYLINE,POLYLINE");
            if (chon == null) return;
            FileDanhMuc dm = DocDanhMuc();
            Dictionary<string, LopLa> ds = new Dictionary<string, LopLa>(StringComparer.OrdinalIgnoreCase);
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in chon)
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    LopLa l = new LopLa { Lop = e.Layer, Mau = e.ColorIndex, KieuNet = e.Linetype };
                    if (!ds.ContainsKey(l.Khoa)) ds[l.Khoa] = l;
                    ds[l.Khoa].SoNet++;
                }
                tr.Commit();
            }
            foreach (LopLa l in ds.Values)
            {
                if (KL_LopPhu(l.Lop)) { doc.Editor.WriteMessage("\n[TKPCCC] Bỏ qua layer \"" + l.Lop + "\": layer riêng của plugin hoặc của AutoCAD, không gán mã."); continue; }
                VatTu v = HoiMa(doc.Editor, dm, "tuyen", "Mã dây, ống cho layer \"" + l.Lop + "\"" + (l.Mau == 256 ? "" : " màu " + l.Mau));
                if (v == null) continue;
                KL_Nem(KL_GanLop(l, v.ma));
                doc.Editor.WriteMessage("\n[TKPCCC] PCCC_KL_LAYER gan \"" + l.Khoa + "\" = " + v.ma);
            }
        }
    }
}
