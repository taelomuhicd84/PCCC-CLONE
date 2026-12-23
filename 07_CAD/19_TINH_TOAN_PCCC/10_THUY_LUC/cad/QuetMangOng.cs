// Quét ModelSpace ⇒ DuLieuQuet (mục 4.1 KE_HOACH_THUY_LUC): ống (layer / XData / chữ DN), đầu phun, tủ họng, ống đứng, cụm van, chữ DN,
// chữ K (nhãn sát đầu / ghi chú chung, 9.3 #9 — gán bằng KGhiChu.Gan cuối lần quét).
// Đọc theo khung từng tầng (không dùng selection của Editor ⇒ chạy được trong accoreconsole). Không duyệt block lồng, không đọc Xref.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_LAYER_ONGDUNG = "PCCC_TT_ONGDUNG";
        static readonly int[] TT_DN_HOP_LE = { 15, 20, 25, 32, 40, 50, 65, 70, 80, 90, 100, 125, 150, 200, 250, 300 };
        static readonly Regex TT_RE_LAYER_PCCC = new Regex(@"^PCCC_ONG_DN(\d+)", RegexOptions.IgnoreCase);
        static readonly Regex TT_RE_LAYER_DN = new Regex(@"(?:^|[^A-Z0-9])(?:DN|D|Ø|PHI)\s*(\d{2,3})(?![0-9])");
        static readonly Regex TT_RE_CHU_DN = new Regex(@"^\s*(?:DN|Ø|%%[cC]|D|PHI)\s*(\d{2,3})\s*(?:mm)?\s*$", RegexOptions.IgnoreCase);

        static DuLieuQuet TT_QuetMangOng(Database db, Transaction tr, List<TangQuet> tang, double heSo)
        {
            DuLieuQuet dq = new DuLieuQuet();
            dq.HeSoMet = heSo;
            foreach (TangQuet t in tang)
            {
                TangQuet c = new TangQuet();
                c.Chi = dq.Tang.Count; c.Ten = t.Ten; c.GocX = t.GocX; c.GocY = t.GocY; c.CaoSan = t.CaoSan; c.CaoOng = t.CaoOng;
                c.Khung = t.Khung == null ? null : (double[])t.Khung.Clone();
                dq.Tang.Add(c);
            }
            BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), HeSo = heSo };
            TT_QuyUoc qu = TT_DocQuyUoc();

            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);
            Dictionary<ObjectId, bool> bang = new Dictionary<ObjectId, bool>();
            HashSet<string> daBao = new HashSet<string>(StringComparer.Ordinal);
            int dem = 0, soSpline = 0, soPl2d = 0;
            foreach (ObjectId id in ms)
            {
                if (++dem % 500 == 0) KiemEsc();
                Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                if (e == null) continue;
                bool dongBang;
                if (!bang.TryGetValue(e.LayerId, out dongBang))
                {
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                    dongBang = l.IsFrozen;
                    bang[e.LayerId] = dongBang;
                }
                if (dongBang) continue;
                string layer = e.Layer ?? "";
                if (layer.StartsWith("PCCC_TT_SD", StringComparison.OrdinalIgnoreCase) || layer.StartsWith("PCCC_SODO", StringComparison.OrdinalIgnoreCase)) continue;
                Dictionary<string, string> xd = TT_DocXData(e);
                if (xd.ContainsKey("sodo")) continue;

                if (e is Polyline2d) { if (xd.Count > 0 || TT_LaLayerOng(layer, qu)) soPl2d++; continue; }
                if (e is Spline) { if (xd.Count > 0 || TT_LaLayerOng(layer, qu)) soSpline++; continue; }
                if (e is Line || e is Polyline || e is Polyline3d || e is Arc)
                {
                    TT_QuetDuong(e, xd, layer, dq, qu, tr);
                    continue;
                }
                if (e is Table) continue; // Table kế thừa BlockReference
                BlockReference br = e as BlockReference;
                if (br != null) { TT_QuetKhoi(br, xd, layer, dq, qu, bc, tr, daBao); continue; }
                if (e is Circle || e is DBPoint)
                {
                    if (!string.Equals(layer, TT_LAYER_ONGDUNG, StringComparison.OrdinalIgnoreCase) && !xd.ContainsKey("dung")) continue;
                    Point3d c = e is Circle ? ((Circle)e).Center : ((DBPoint)e).Position;
                    int t = TT_TimTang(dq, c);
                    if (t < 0) continue;
                    OngDungTho o = new OngDungTho();
                    o.Handle = e.Handle.ToString(); o.Tang = t; TT_HeChung(dq, t, c, out o.X, out o.Y);
                    string v; o.Ten = xd.TryGetValue("dung", out v) ? v.Trim() : "";
                    o.Dn = TT_DnXd(xd);
                    dq.OngDung.Add(o);
                    continue;
                }
                if (e is DBText || e is MText)
                {
                    string chu; Point3d p;
                    if (e is DBText) { chu = ((DBText)e).TextString; p = ((DBText)e).Position; }
                    else { chu = ((MText)e).Text; p = ((MText)e).Location; }
                    bool laDn = TT_RE_CHU_DN.IsMatch(chu ?? "");
                    bool laDung = string.Equals(layer, TT_LAYER_ONGDUNG, StringComparison.OrdinalIgnoreCase);
                    bool laK = !laDn && !laDung && !double.IsNaN(KGhiChu.DocNhan(chu));
                    bool laKChung = !laDn && !laDung && KGhiChu.DocChung(chu).Count > 0; // "K115 SPRINKLER": vừa nhãn vừa ghi chú chung
                    if (!laDn && !laDung && !laK && !laKChung) continue;
                    int t = TT_TimTang(dq, p);
                    if (t < 0 && !laKChung) continue; // ghi chú chung (chú thích, ghi chú chung) thường nằm ngoài khung tầng
                    ChuTho ch = new ChuTho();
                    ch.Tang = t; if (t >= 0) TT_HeChung(dq, t, p, out ch.X, out ch.Y); ch.Chu = (chu ?? "").Trim();
                    ch.Loai = laDn ? "dn" : laDung ? "ongdung" : laK ? "k" : "k_chung";
                    if (laK && t >= 0) ch.Hop = TT_HopChu(dq, t, e);
                    dq.Chu.Add(ch);
                }
            }
            if (soPl2d > 0) dq.CanhBao.Add(soPl2d + " polyline kiểu cũ (Polyline2d) trên layer ống bị bỏ qua: dùng lệnh CONVERT rồi quét lại.");
            if (soSpline > 0) { dq.SoBoQua += soSpline; dq.CanhBao.Add(soSpline + " spline trên layer ống bị bỏ qua: vẽ lại bằng Line / Polyline."); }
            if (dq.SoCung > 0) dq.CanhBao.Add(dq.SoCung + " cạnh cong (Arc / bulge) tính là một đoạn mút–mút, chiều dài = độ dài cung.");
            if (dq.SoXref > 0) dq.CanhBao.Add(dq.SoXref + " Xref không đọc (chỉ đếm): ống / đầu phun trong Xref phải BIND hoặc vẽ lại.");
            if (dq.SoMInsert > 0) dq.CanhBao.Add(dq.SoMInsert + " MINSERT bị bỏ qua: EXPLODE rồi quét lại.");
            if (dq.SoOngKhac > 0) dq.CanhBao.Add(dq.SoOngKhac + " nét trên layer PCCC_ONG_<khác DN> không coi là ống nước (chỉ nhận PCCC_ONG hoặc PCCC_ONG_DN..): đổi layer hoặc gán XData dn rồi quét lại.");
            if (dq.SoOngTrongBlock > 0) dq.CanhBao.Add(dq.SoOngTrongBlock + " block nằm trên layer ống (nét bên trong không đọc): EXPLODE nếu là ống.");
            if (dq.SoKSai > 0) dq.CanhBao.Add(dq.SoKSai + " đầu phun có K trong XData / thuộc tính block không đọc được hoặc ngoài miền " + KGhiChu.MIEN
                + ": bỏ số đó, K lấy theo nguồn kế tiếp — kiểm ở thẻ Đầu phun (K).");
            KGhiChu.Gan(dq);
            return dq;
        }

        class TT_QuyUoc { public HashSet<string> OngCo, OngBo; public string[] KhoiDau, KhoiTu, KhoiDung; }

        static TT_QuyUoc TT_DocQuyUoc()
        {
            TT_QuyUoc qu = new TT_QuyUoc();
            qu.OngCo = new HashSet<string>(Bang7336.QuyUocQuet("layer_ong_co"), StringComparer.Ordinal);
            qu.OngBo = new HashSet<string>(Bang7336.QuyUocQuet("layer_ong_bo"), StringComparer.Ordinal);
            qu.KhoiDau = Bang7336.QuyUocQuet("khoi_dau_phun");
            qu.KhoiTu = Bang7336.QuyUocQuet("khoi_tu_hong");
            qu.KhoiDung = Bang7336.QuyUocQuet("khoi_ong_dung");
            return qu;
        }

        static void TT_QuetDuong(Entity e, Dictionary<string, string> xd, string layer, DuLieuQuet dq, TT_QuyUoc qu, Transaction tr)
        {
            bool laOng = xd.ContainsKey("dn") || xd.ContainsKey("z") || xd.ContainsKey("kt") || TT_LaLayerOng(layer, qu);
            if (!laOng) { if (TT_LaLayerOngKhac(layer, qu)) dq.SoOngKhac++; return; }
            if (xd.ContainsKey("bo")) { dq.SoBoQua++; return; }
            // cạnh: {điểm đầu, điểm cuối, độ dài cung (NaN = thẳng)}
            List<Point3d> p1 = new List<Point3d>(), p2 = new List<Point3d>(); List<double> cung = new List<double>();
            if (e is Line) { Line l = (Line)e; p1.Add(l.StartPoint); p2.Add(l.EndPoint); cung.Add(double.NaN); }
            else if (e is Arc) { Arc a = (Arc)e; p1.Add(a.StartPoint); p2.Add(a.EndPoint); cung.Add(a.Length); }
            else if (e is Polyline)
            {
                Polyline pl = (Polyline)e;
                int n = pl.NumberOfVertices, soCanh = pl.Closed ? n : n - 1;
                for (int i = 0; i < soCanh; i++)
                {
                    Point3d a = pl.GetPoint3dAt(i), b = pl.GetPoint3dAt((i + 1) % n);
                    double bu = pl.GetBulgeAt(i);
                    p1.Add(a); p2.Add(b); cung.Add(Math.Abs(bu) > 1e-12 ? TT_DaiCung(a.DistanceTo(b), bu) : double.NaN);
                }
            }
            else
            {
                Polyline3d p3 = (Polyline3d)e;
                List<Point3d> dinh = new List<Point3d>();
                foreach (ObjectId vid in p3)
                {
                    PolylineVertex3d v = tr.GetObject(vid, OpenMode.ForRead) as PolylineVertex3d;
                    if (v != null && v.VertexType != Vertex3dType.ControlVertex) dinh.Add(v.Position);
                }
                int soCanh = p3.Closed ? dinh.Count : dinh.Count - 1;
                for (int i = 0; i < soCanh && dinh.Count > 1; i++) { p1.Add(dinh[i]); p2.Add(dinh[(i + 1) % dinh.Count]); cung.Add(double.NaN); }
            }
            if (p1.Count == 0) return;
            int t = TT_TimTang(dq, new Point3d((p1[0].X + p2[0].X) / 2, (p1[0].Y + p2[0].Y) / 2, 0));
            if (t < 0) return;
            double zXd = TT_SoXd(xd, "z"), kt = TT_SoXd(xd, "kt");
            int dn = TT_DnXd(xd); string nguonDn = dn > 0 ? "xdata" : "";
            if (dn == 0) { dn = TT_DnTuLayer(layer); if (dn > 0) nguonDn = "layer"; }
            string h = e.Handle.ToString();
            for (int i = 0; i < p1.Count; i++)
            {
                DoanTho d = new DoanTho();
                d.Khoa = h + "#" + i; d.Tang = t; d.Layer = layer;
                TT_HeChung(dq, t, p1[i], out d.X1, out d.Y1); TT_HeChung(dq, t, p2[i], out d.X2, out d.Y2);
                if (!double.IsNaN(zXd)) { d.Z1 = zXd; d.Z2 = zXd; d.NguonZ = "xdata"; }
                else if (Math.Abs(p1[i].Z) > 1e-9 || Math.Abs(p2[i].Z) > 1e-9) { d.Z1 = p1[i].Z * dq.HeSoMet; d.Z2 = p2[i].Z * dq.HeSoMet; d.NguonZ = "z"; }
                d.Dn = dn; d.NguonDn = nguonDn; d.KtGhiDe = kt;
                if (!double.IsNaN(cung[i])) { d.LCung = cung[i] * dq.HeSoMet; dq.SoCung++; }
                dq.Doan.Add(d);
            }
        }

        // cung từ dây c và bulge b = tan(θ/4): θ = 4·atan|b|, r = c / (2·sin(θ/2)), L = r·θ
        static double TT_DaiCung(double c, double bulge)
        {
            double th = 4 * Math.Atan(Math.Abs(bulge));
            double s = Math.Sin(th / 2);
            return s < 1e-12 ? c : c / (2 * s) * th;
        }

        static void TT_QuetKhoi(BlockReference br, Dictionary<string, string> xd, string layer, DuLieuQuet dq, TT_QuyUoc qu, BoiCanh bc,
                                Transaction tr, HashSet<string> daBao)
        {
            BlockTableRecord btr = (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
            if (btr.IsFromExternalReference || btr.IsDependent) { dq.SoXref++; return; }
            if (br is MInsertBlock) { dq.SoMInsert++; return; }
            Point3d p = br.Position;
            int t = TT_TimTang(dq, p);
            if (t < 0) return;
            string ma = TT_MaKhoi(br, bc);
            string tenGoc = TenBlock(br, tr);
            string ten = BoDau(tenGoc).ToUpperInvariant();
            if (ma == "SPR_VAN_BD" || ma == "SPR_CTDC")
            {
                double x, y; TT_HeChung(dq, t, p, out x, out y);
                dq.UngVienNguon.Add(new double[] { x, y, t, ma == "SPR_CTDC" ? 1 : 0 });
                return;
            }
            if (TT_LaDau(ma, ten, qu) || (xd.ContainsKey("k") && TT_NhanK(br, xd, bc, qu) == 0))
            {
                DauTho d = new DauTho();
                d.Handle = br.Handle.ToString(); d.Tang = t; TT_HeChung(dq, t, p, out d.X, out d.Y); d.Ma = ma ?? ""; d.Ten = tenGoc ?? "";
                double z = TT_SoXd(xd, "z");
                if (!double.IsNaN(z)) { d.Z = z; d.NguonZ = "xdata"; }
                else if (Math.Abs(p.Z) > 1e-9) { d.Z = p.Z * dq.HeSoMet; d.NguonZ = "z"; }
                string m = (ma ?? "").ToUpperInvariant();
                d.Huong = m.EndsWith("_UP", StringComparison.Ordinal) ? 1 : m.EndsWith("_SIDE", StringComparison.Ordinal) ? 2 : 0;
                double k = KGhiChu.TrongMien(TT_SoXd(xd, "k"));
                bool saiK = xd.ContainsKey("k") && double.IsNaN(k); // bản trước 23/12 có thể đã ghi "80 lpm" thành 80 dạng lõi
                if (!double.IsNaN(k)) { d.K = k; d.NguonK = "xdata"; }
                else
                {
                    double kNhan = double.NaN; // thuộc tính tag khác mà giá trị là nhãn K ("K80"): dùng khi không có tag K
                    foreach (ObjectId aid in br.AttributeCollection)
                    {
                        AttributeReference ar = tr.GetObject(aid, OpenMode.ForRead) as AttributeReference;
                        if (ar == null) continue;
                        string tag = ar.Tag.ToUpperInvariant();
                        if (tag != "K" && tag != "K_FACTOR" && tag != "HE_SO_K" && tag != "K_GPM")
                        {
                            if (double.IsNaN(kNhan)) kNhan = KGhiChu.DocNhan(ar.TextString);
                            continue;
                        }
                        double kk = KGhiChu.DocThuocTinh(tag, ar.TextString);
                        if (!double.IsNaN(kk)) { d.K = kk; d.NguonK = "thuoc_tinh"; break; }
                        if (ar.TextString.Trim() != "") saiK = true;
                    }
                    if (d.NguonK == "" && !double.IsNaN(kNhan)) { d.K = kNhan; d.NguonK = "thuoc_tinh"; }
                    if (d.NguonK == "") { double kt = KGhiChu.DocTen(tenGoc); if (!double.IsNaN(kt)) { d.K = kt; d.NguonK = "ten_block"; } }
                }
                if (saiK) dq.SoKSai++;
                dq.Dau.Add(d);
                return;
            }
            if (TT_LaTu(ma, ten, qu))
            {
                HongTho h = new HongTho();
                h.Handle = br.Handle.ToString(); h.Tang = t; TT_HeChung(dq, t, p, out h.X, out h.Y); h.Dn = TT_DnXd(xd);
                dq.Hong.Add(h);
                return;
            }
            if (TT_LaDung(layer, xd, ten, qu))
            {
                OngDungTho o = new OngDungTho();
                o.Handle = br.Handle.ToString(); o.Tang = t; TT_HeChung(dq, t, p, out o.X, out o.Y);
                string v; o.Ten = xd.TryGetValue("dung", out v) ? v.Trim() : "";
                o.Dn = TT_DnXd(xd);
                dq.OngDung.Add(o);
                return;
            }
            if (TT_LaLayerOng(layer, qu)) { dq.SoOngTrongBlock++; return; }
            if (ma == null && CoThietBi(br.BlockTableRecord, bc))
            {
                dq.SoDauTrongBlock++;
                if (daBao.Add(tenGoc)) dq.CanhBao.Add("Block \"" + tenGoc + "\" chứa thiết bị (có thể đầu phun) — không đọc bên trong: EXPLODE rồi quét lại.");
            }
        }

        static string TT_MaKhoi(BlockReference br, BoiCanh bc) { try { return MaThietBi(br, bc); } catch (System.Exception) { return null; } }

        static bool TT_LaDau(string ma, string ten, TT_QuyUoc qu)
        {
            return ma != null ? ma.StartsWith("SPR_DAU_", StringComparison.OrdinalIgnoreCase) : TT_TenKhop(ten, qu.KhoiDau);
        }

        static bool TT_LaTu(string ma, string ten, TT_QuyUoc qu) { return ma != null ? ma == "HVT_TU" : TT_TenKhop(ten, qu.KhoiTu); }

        static bool TT_LaDung(string layer, Dictionary<string, string> xd, string ten, TT_QuyUoc qu)
        {
            return string.Equals(layer, TT_LAYER_ONGDUNG, StringComparison.OrdinalIgnoreCase) || xd.ContainsKey("dung") || TT_TenKhop(ten, qu.KhoiDung);
        }

        /// Đối tượng nhận K (PCCC_TT_GAN, lúc quét): 1 = đầu phun; 0 = block lạ, có XData k thì quét là đầu phun; -1 = không nhận: không phải block, Xref,
        /// MINSERT, tủ họng, ống đứng, thiết bị khác, block chứa thiết bị.
        static int TT_NhanK(Entity e, Dictionary<string, string> xd, BoiCanh bc, TT_QuyUoc qu)
        {
            BlockReference br = e as BlockReference;
            if (br == null || br is Table || br is MInsertBlock || ((BlockTableRecord)bc.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)).IsFromExternalReference) return -1;
            string ma = TT_MaKhoi(br, bc), ten = BoDau(TenBlock(br, bc.Tr)).ToUpperInvariant();
            if (TT_LaDau(ma, ten, qu)) return 1;
            return ma != null || TT_LaTu(ma, ten, qu) || TT_LaDung(br.Layer ?? "", xd, ten, qu) || CoThietBi(br.BlockTableRecord, bc) ? -1 : 0;
        }

        /// Tầng đầu tiên có khung chứa điểm (khung null = cả bản vẽ); không có ⇒ −1.
        static int TT_TimTang(DuLieuQuet dq, Point3d p)
        {
            for (int i = 0; i < dq.Tang.Count; i++)
            {
                double[] k = dq.Tang[i].Khung;
                if (k == null || (p.X >= k[0] && p.X <= k[2] && p.Y >= k[1] && p.Y <= k[3])) return i;
            }
            return -1;
        }

        /// WCS (đơn vị bản vẽ) ⇒ hệ chung (m) của tầng t.
        static void TT_HeChung(DuLieuQuet dq, int t, Point3d p, out double x, out double y)
        {
            TangQuet tq = dq.Tang[t];
            x = (p.X - tq.GocX) * dq.HeSoMet; y = (p.Y - tq.GocY) * dq.HeSoMet;
        }

        /// Hình bao chữ, song song trục, hệ chung (m); AutoCAD không tính được (chữ rỗng, thiếu font) ⇒ null.
        /// MText: GeometricExtents là KHUNG kéo lúc vẽ, thường rộng hơn chữ ⇒ tách tạm thành từng dòng chữ (Explode, không ghi bản vẽ) rồi lấy bao chung.
        static double[] TT_HopChu(DuLieuQuet dq, int t, Entity e)
        {
            DBObjectCollection dong = new DBObjectCollection();
            try
            {
                Extents3d h = new Extents3d();
                if (e is MText) { e.Explode(dong); foreach (DBObject o in dong) h.AddExtents(((Entity)o).GeometricExtents); }
                else h = e.GeometricExtents;
                double[] k = new double[4];
                TT_HeChung(dq, t, h.MinPoint, out k[0], out k[1]); TT_HeChung(dq, t, h.MaxPoint, out k[2], out k[3]);
                return k;
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { return null; }
            finally { foreach (DBObject o in dong) o.Dispose(); }
        }

        static double TT_SoXd(Dictionary<string, string> xd, string khoa)
        {
            string v; double x;
            if (!xd.TryGetValue(khoa, out v)) return double.NaN;
            return double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out x) ? x : double.NaN;
        }

        static int TT_DnXd(Dictionary<string, string> xd)
        {
            double x = TT_SoXd(xd, "dn");
            return double.IsNaN(x) || x <= 0 ? 0 : (int)Math.Round(x);
        }

        /// "PCCC_ONG_DN50" hoặc chữ DN/D/Ø/PHI + số trong tên layer (đã bỏ dấu, hoa); chỉ nhận DN hợp lệ (70 ⇒ 65).
        static int TT_DnTuLayer(string layer)
        {
            Match m = TT_RE_LAYER_PCCC.Match(layer ?? "");
            if (!m.Success) m = TT_RE_LAYER_DN.Match(BoDau(layer ?? "").ToUpperInvariant());
            if (!m.Success) return 0;
            int dn = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            if (Array.IndexOf(TT_DN_HOP_LE, dn) < 0) return 0;
            return dn == 70 ? 65 : dn;
        }

        /// Layer ống: không token nào thuộc layer_ong_bo (so token, không so chuỗi con), rồi: đúng "PCCC_ONG" hoặc tiền tố "PCCC_ONG_DN";
        /// layer plugin "PCCC_ONG_<mã khác>" (PCCC_ + mã vat_tu.json, vd ONG_LUON ống luồn dây) KHÔNG là ống nước; còn lại theo token layer_ong_co.
        static bool TT_LaLayerOng(string layer, TT_QuyUoc qu)
        {
            string l = BoDau(layer ?? "").ToUpperInvariant();
            bool co = false;
            foreach (string tk in Regex.Split(l, "[^A-Z0-9]+"))
            {
                if (tk.Length == 0) continue;
                if (qu.OngBo.Contains(tk)) return false;
                if (qu.OngCo.Contains(tk)) co = true;
            }
            if (l == "PCCC_ONG" || l.StartsWith("PCCC_ONG_DN", StringComparison.Ordinal)) return true;
            if (l.StartsWith("PCCC_ONG", StringComparison.Ordinal)) return false;
            return co;
        }

        /// "PCCC_ONG_<khác DN>" không có token bỏ xét (vd PCCC_ONG_SPK của bản vẽ cũ): TT_LaLayerOng loại ⇒ đếm để cảnh báo, không bỏ im lặng.
        static bool TT_LaLayerOngKhac(string layer, TT_QuyUoc qu)
        {
            string l = BoDau(layer ?? "").ToUpperInvariant();
            if (!l.StartsWith("PCCC_ONG_", StringComparison.Ordinal) || l.StartsWith("PCCC_ONG_DN", StringComparison.Ordinal)) return false;
            foreach (string tk in Regex.Split(l, "[^A-Z0-9]+")) if (qu.OngBo.Contains(tk)) return false;
            return true;
        }

        /// ten (đã bỏ dấu, hoa) chứa một cụm trong ds như từ nguyên (biên là ký tự ngoài [A-Z0-9] hoặc đầu / cuối).
        static bool TT_TenKhop(string ten, string[] ds)
        {
            foreach (string c in ds)
            {
                if (string.IsNullOrEmpty(c)) continue;
                if (Regex.IsMatch(ten, "(?:^|[^A-Z0-9])" + Regex.Escape(c.ToUpperInvariant()) + "(?:$|[^A-Z0-9])")) return true;
            }
            return false;
        }
    }
}
