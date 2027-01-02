// Thao tác spec "chi_tiet" (tờ chi tiết lắp đặt) và tờ ghi chú của "thuyet_minh" ("to":true). Hình, chữ ở ButCt.cs, ChiTietBc.cs, ChiTietCc.cs, ToCt.cs (thuần);
// file này chỉ đếm thiết bị, kiểm chỗ đặt, vẽ. Lớp PCCC_SODO_CT_* nên bộ đếm và bóc khối lượng bỏ qua.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.ChiTiet;
using TKPCCC.TinhToan;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double CT_RONG = 345, CT_CAO = 270, CT_KHE = 105; // khối hình một tờ A3, khe giữa hai tờ (mm giấy)

        static string[] CtMang(object v, string ten) { return (v is string ? new object[] { v } : DS(v, ten).Cast<object>()).Select(x => Convert.ToString(x, CultureInfo.InvariantCulture).Trim().ToUpperInvariant()).ToArray(); }

        static SoCt CtSo(Dictionary<string, object> o)
        {
            Dictionary<string, double> doi = new Dictionary<string, double>(); int cuon = 1; object v = Lay(o, "so");
            if (v != null)
            {
                Dictionary<string, object> d = v as Dictionary<string, object>; if (d == null) throw new System.Exception("\"so\" phải là {\"nut\":1.4, ...}; các ô: cuon, " + SoCt.TenDoi);
                foreach (KeyValuePair<string, object> p in d) if (p.Key == "cuon") cuon = (int)LaySo(d, "cuon", 1); else doi[p.Key] = LaySo(d, p.Key, 0);
            }
            if (cuon != 1 && cuon != 2) throw new System.Exception("\"so\": cuon là 1 hoặc 2");
            SoCt so = new SoCt(k => { object t = BtTri(k); IList l = t as IList; return l == null ? new[] { D(t) } : l.Cast<object>().Select(D).ToArray(); },
                ((IList)BtTri("ct_treo")).Cast<IList>().Select(x => x.Cast<object>().Select(D).ToArray()).ToArray(), doi);
            so.Cuon = cuon; string den = LayChu(o, "den", "canh_cua"); if (den != "canh_cua" && den != "tren_cua") throw new System.Exception("\"den\" là \"canh_cua\" hoặc \"tren_cua\""); so.TrenCua = den == "tren_cua";
            return so;
        }

        /// chi_tiet: he (bỏ = hệ có thiết bị), ds (chỉ các hình này), p (góc dưới trái), cao (chữ 2,5 mm trên giấy), so {số cao, cuon}, den.
        static void OpChiTiet(GoiSpec g, Dictionary<string, object> o)
        {
            BtNapDuLieu(); List<string> bao = new List<string>(); SoCt so = CtSo(o); object vDs = Lay(o, "ds"), vHe = Lay(o, "he");
            if (vDs != null && vHe != null) throw new System.Exception("ghi \"he\" hoặc \"ds\", không ghi cả hai");
            HashSet<string> co = new HashSet<string>(MaDaDem(DemTrongVung(g.Db, g.Tr, g.Ms.Cast<ObjectId>().ToList(), g.Dm), g.Dm));
            List<ToCt> to = new List<ToCt>();
            if (vDs != null)
            {
                ToCt t = new ToCt(); string[] ma = CtMang(vDs, "ds").Distinct().ToArray(), la = ma.Where(m => BoCucCt.TimHinh(m) == null).ToArray();
                if (ma.Length == 0 || la.Length > 0) throw new System.Exception("\"ds\" " + (ma.Length == 0 ? "đang rỗng" : "không có hình " + string.Join(", ", la)) + "; các hình: " + BoCucCt.DsMa);
                t.Hinh = ma.Select(BoCucCt.TimHinh).ToList(); t.Cot = Math.Min(3, ma.Length); t.Hang = (ma.Length + 2) / 3; t.Ten = ma.Length == 1 ? t.Hinh[0].Ten : "CÁC CHI TIẾT LẮP ĐẶT"; to.Add(t);
            }
            else
            {
                List<HinhMot> chon = BoCucCt.Chon(co, bao); string[][] he = BoCucCt.HE;
                if (vHe != null)
                {
                    string[] ma = CtMang(vHe, "he"), la = ma.Where(m => BoCucCt.TimHe(m) == null).ToArray();
                    if (ma.Length == 0 || la.Length > 0) throw new System.Exception("\"he\" " + (ma.Length == 0 ? "đang rỗng" : "không có hệ " + string.Join(", ", la)) + "; các hệ: BC, CC (SPR, HVT, NUOC), DEN");
                    he = ma.Select(BoCucCt.TimHe).Distinct().ToArray();
                }
                foreach (string[] h in he)
                {
                    List<HinhMot> hinh = chon.Where(x => x.He == h[0]).ToList();
                    if (hinh.Count == 0 && vHe != null) { hinh = HinhCt.DS.Where(x => x.He == h[0]).ToList(); bao.Add("Bản vẽ chưa có thiết bị của " + h[1] + ": vẽ đủ bộ hình, bỏ hình không dùng bằng \"ds\"."); }
                    to.AddRange(BoCucCt.Chia(h, hinh));
                }
                if (to.Count == 0) throw new System.Exception("bản vẽ chưa có thiết bị nào có hình chi tiết: ghi rõ \"he\" (BC, CC, DEN) hoặc \"ds\" (" + BoCucCt.DsMa + ")");
            }
            so.CoiDen = co.Any(m => m.StartsWith("BC_COI_DEN")) && !co.Any(m => Regex.IsMatch(m, "^BC_(CHUONG|TOHOP)"));
            if (co.Contains("SPR_DAU_UP") != co.Contains("SPR_DAU_DOWN")) { so.Len = co.Contains("SPR_DAU_UP"); so.Xuong = !so.Len; }
            if (to.Any(t => t.Hinh.Any(h => h.Ma == "TU_CC")) && !(Lay(o, "so") is Dictionary<string, object> && ((Dictionary<string, object>)Lay(o, "so")).ContainsKey("cuon"))) bao.Add("Tủ chữa cháy vẽ loại một cuộn vòi; tủ hai cuộn thì ghi \"so\":{\"cuon\":2}.");
            CtVe(g, o, "ct", "chi_tiet", to.Select(t => new KeyValuePair<string, HinhPhang>(t.Ten, BoCucCt.VeTo(t, so, vDs == null))).ToList(), to.Select(t => t.Hinh.Select(h => h.Ma).ToList()).ToList(), bao, null);
        }

        /// Đặt các tờ thành hàng từ p sang phải, thay đúng tờ cũ cùng chỗ, trả "to":[{ten, hop, hinh}]. them(i, góc dưới trái, u, dấu): vẽ thêm đối tượng của tờ i.
        static void CtVe(GoiSpec g, Dictionary<string, object> o, string dauKhoa, string op, List<KeyValuePair<string, HinhPhang>> to, List<List<string>> hinh, List<string> bao, Action<int, Point3d, double, Dictionary<string, string>> them)
        {
            double u = CtMm(g, o), mm = HeSoMet(g.Db) * 1000; Point3d p0 = CtP(g, o);
            string khoa = dauKhoa + ";" + Math.Round(p0.X * mm).ToString("0", CultureInfo.InvariantCulture) + ";" + Math.Round(p0.Y * mm).ToString("0", CultureInfo.InvariantCulture);
            List<double[]> hop = new List<double[]>(); double x = p0.X;
            foreach (KeyValuePair<string, HinhPhang> t in to) { double[] b = t.Value.Hop(); hop.Add(new[] { x, p0.Y, x + b[2] * u, p0.Y + b[3] * u }); x += (b[2] + CT_KHE) * u; }
            double[] hv = { p0.X, p0.Y, hop[hop.Count - 1][2], hop.Max(h => h[3]) }, dm = CcDeSoDo(g, hv, khoa);
            if (dm != null) throw new System.Exception("tờ (" + CcChuHop(g, hv) + ") đè sơ đồ, bảng tính đã vẽ (" + CcChuHop(g, dm) + "): đặt \"p\" ở [" + CcTron(dm[2] + CT_KHE * u - g.Gx) + "," + CcTron(p0.Y - g.Gy) + "]");
            int de = CcDemDe(g, hv, khoa); if (de > 0)
            {
                double phai = g.Ms.Cast<ObjectId>().Select(id => g.Tr.GetObject(id, OpenMode.ForRead) as Entity).Where(e => e != null).Select(HopBao).Where(b => b.HasValue).Max(b => b.Value.MaxPoint.X);
                bao.Add("Tờ (" + CcChuHop(g, hv) + ") đè lên " + de + " đối tượng có sẵn; chỗ trống bên phải bản vẽ: \"p\":[" + CcTron(phai + CT_KHE * u - g.Gx) + "," + CcTron(p0.Y - g.Gy) + "].");
            }
            Dictionary<string, string> dau = new Dictionary<string, string> { { "sodo", "phang" }, { "phang", khoa } }; List<object> ra = new List<object>();
            using (Transaction tr = g.Db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(g.Db, tr); g.Xoa += TT_XoaTheoDau(g.Db, tr, "phang", khoa);
                for (int i = 0; i < to.Count; i++)
                {
                    Extents3d e; to[i].Value.PhongTo(u * HeSoMet(g.Db)); Point3d p = new Point3d(hop[i][0], hop[i][1], 0);
                    g.Ve += TT_VeHinhPhang(g.Db, tr, to[i].Value, p, 2.5 * u, dau, out e, new double[] { 0, 0 }); MoHop(g, e);
                    Dictionary<string, object> t = new Dictionary<string, object> { { "ten", to[i].Key }, { "hop", new[] { Math.Round(hop[i][0] - g.Gx, 2), Math.Round(hop[i][1] - g.Gy, 2), Math.Round(hop[i][2] - g.Gx, 2), Math.Round(hop[i][3] - g.Gy, 2) } } };
                    if (hinh != null) t["hinh"] = hinh[i]; ra.Add(t);
                }
                tr.Commit();
            }
            if (them != null) for (int i = 0; i < to.Count; i++) them(i, new Point3d(hop[i][0], hop[i][1], 0), u, dau);
            Dictionary<string, object> kq = new Dictionary<string, object> { { "op", op }, { "to", ra } }; if (bao.Count > 0) kq["canh_bao"] = bao; g.KqDoc.Add(kq);
        }
        /// Một mm giấy ra đơn vị bản vẽ, theo "cao" (chữ 2,5 mm).
        static double CtMm(GoiSpec g, Dictionary<string, object> o)
        {
            double u = LaySo(o, "cao", 0.001 / HeSoMet(g.Db) * LaySo(NhomKyHieu("chu"), "cao", 250)) / 2.5; if (!(u > 0)) throw new System.Exception("\"cao\" phải > 0"); return u;
        }
        static Point3d CtP(GoiSpec g, Dictionary<string, object> o) { return Lay(o, "p") == null ? new Point3d(g.Gx, g.Gy, 0) : P(g, Lay(o, "p"), "p"); }

        /// Tờ ghi chú ("thuyet_minh" có "to":true): mỗi hệ một hay nhiều tờ A3, văn mẫu ngắt hai cột theo từng đoạn.
        static List<string> CtToGhiChu(GoiSpec g, Dictionary<string, object> o, Dictionary<string, string> mau, HashSet<string> he)
        {
            const double LE = 8, COT = 161, DAU = 22; double u = CtMm(g, o), cao = (CT_CAO - DAU - LE) * u; List<string> da = new List<string>();
            ObjectId kieu = DamBaoKieuChu(g.Db, g.Tr), lop = DamBaoLayer(g.Db, g.Tr, "PCCC_THUYET_MINH", 7);
            List<KeyValuePair<string, HinhPhang>> to = new List<KeyValuePair<string, HinhPhang>>(); List<List<string>> cot = new List<List<string>>();
            foreach (string[] dong in MUC_THEO_HE)
            {
                if (!he.Contains(dong[0])) continue;
                string[] doan = dong.Skip(1).Where(x => mau.ContainsKey(x)).SelectMany(x => (mau[x].Replace("\r", "") + "\n").Split('\n')).ToArray(); if (doan.Length == 0) continue;
                List<string> cs = new List<string>(); string dang = ""; double dung = 0;
                foreach (string d in doan)
                {
                    if (d.Trim() == "" && dang == "") continue;
                    double c = CtCaoChu(g, d == "" ? " " : d, kieu, COT * u, 2.5 * u);
                    if (dung + c > cao && dang != "") {
                        int n0 = dang.LastIndexOf('\n'); string cuoi = n0 > 0 && dang.EndsWith(":") ? dang.Substring(n0 + 1) : ""; // dòng đề mục ở chân cột theo đoạn của nó sang cột sau
                        cs.Add(cuoi == "" ? dang : dang.Substring(0, n0)); dang = cuoi; dung = cuoi == "" ? 0 : CtCaoChu(g, cuoi, kieu, COT * u, 2.5 * u); if (d.Trim() == "" && cuoi == "") continue;
                    }
                    dang += (dang == "" ? "" : "\n") + d; dung += c;
                }
                if (dang.Trim() != "") cs.Add(dang);
                int n = (cs.Count + 1) / 2; da.Add(dong[0]);
                for (int i = 0; i < n; i++)
                {
                    string ten = "GHI CHÚ HỆ THỐNG " + Convert.ToString(g.Dm.he[dong[0]]).ToUpper(CultureInfo.GetCultureInfo("vi-VN")) + (n > 1 ? " (" + (i + 1) + "/" + n + ")" : ""); ButCt b = new ButCt(); b.Goc(0, 0);
                    b.KinGiay(ButCt.KHUNG, 0, 0, CT_RONG, 0, CT_RONG, CT_CAO, 0, CT_CAO); b.ChuGiay(CT_RONG / 2, CT_CAO - 10, ten, 4, 0); if (cs.Count > 2 * i + 1) b.NetGiay(ButCt.KHUNG, CT_RONG / 2, LE, CT_RONG / 2, CT_CAO - DAU);
                    to.Add(new KeyValuePair<string, HinhPhang>(ten, b.H)); cot.Add(cs.Skip(2 * i).Take(2).ToList());
                }
            }
            if (to.Count == 0) return da;
            CtVe(g, o, "gc", "thuyet_minh", to, null, new List<string> { "Văn mẫu: đọc lại, sửa số liệu, điều khoản cho đúng công trình." }, delegate(int i, Point3d p, double k, Dictionary<string, string> dau)
            {
                for (int j = 0; j < cot[i].Count; j++)
                {
                    MText t = CtChu(g, cot[i][j], kieu, COT * k, 2.5 * k); t.LayerId = lop; t.Location = new Point3d(p.X + (LE - 2 + j * CT_RONG / 2) * k, p.Y + (CT_CAO - DAU) * k, 0);
                    g.Ms.AppendEntity(t); g.Tr.AddNewlyCreatedDBObject(t, true); TT_GhiXData(g.Db, g.Tr, t, TT_KemHandle(t, dau)); g.Ve++;
                }
            });
            return da;
        }
        static MText CtChu(GoiSpec g, string chu, ObjectId kieu, double rong, double cao) { MText t = new MText(); t.SetDatabaseDefaults(g.Db); t.Attachment = AttachmentPoint.TopLeft; t.TextStyleId = kieu; t.Width = rong; t.TextHeight = cao; t.Contents = E(chu); return t; }
        /// Chiều cao một đoạn khi ngắt dòng trong cột: số dòng x bước dòng (5/3 cao chữ).
        static double CtCaoChu(GoiSpec g, string doan, ObjectId kieu, double rong, double cao) { using (MText t = CtChu(g, doan, kieu, rong, cao)) return (Math.Round((t.ActualHeight - cao) / (cao * 5 / 3)) + 1) * cao * 5 / 3; }
    }
}
