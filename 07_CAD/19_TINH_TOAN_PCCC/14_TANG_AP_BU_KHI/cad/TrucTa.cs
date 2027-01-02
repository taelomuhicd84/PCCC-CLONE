// Phép tính 14 tăng áp – bù khí — trục, miệng, van xả áp của buồng thang, giếng, khoang đệm qua các tầng: thao tác spec "tang_ap" (MatBangTa.cs). C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;

namespace TKPCCC
{
    public partial class Lenh
    {
        // ---------- tăng áp ----------

        static void TT_TaVeAp(KqTa k, List<TT_TangTa> ds, Func<TT_TangTa, TT_VeTa> lay, Dictionary<string, object> r, List<string> luuY, List<object> dsDo, List<TT_HutTa> hut, object chot)
        {
            r["q"] = k.QQuat; r["h"] = k.HChon; r["truc"] = Hk.VietCo(k.Rong, k.Cao); r["mieng"] = Hk.VietCo(k.RongMieng, k.CaoMieng); List<object> hinh = new List<object>(); r["hinh"] = hinh;
            string ma = k.He.Khoa; double[] truc = null; int[] co0 = { k.RongMieng, k.CaoMieng, k.RongNhanh, k.CaoNhanh }; // truc: {tim, phương, hai cạnh} ở toạ độ chung của mọi tầng
            if (chot != null)
            {
                foreach (TT_TangTa t in ds) { double[] p = truc == null ? TT_TaChot(lay(t), chot) : null; if (p != null) truc = new double[] { p[0] + t.Dx, p[1] + t.Dy, 1, 0, 0, 0 }; }
                if (truc == null) luuY.Add(k.Ten() + ": không mặt bằng nào có lưới trục hay toạ độ ghi ở \"truc\", máy tự chọn chỗ.");
            }
            double soTang = Math.Max(k.Tang.Count, double.IsNaN(Hk.So(k.He.Ts, "TA_TANG")) ? 0 : Hk.So(k.He.Ts, "TA_TANG"));
            bool dem = k.He.Loai == LoaiHe.KhoangDem, van = dem && soTang > 1;
            if (dem && TinhTa.Kieu(k).Diem == "b, h") luuY.Add(k.Ten() + ": vừa trước thang máy vừa trên lối vào buồng thang nên lấy lưu lượng lớn hơn của hai loại, có 1,3 m/s qua cửa mở (D.11, đoạn sau điểm c); cấp chịu lửa van, ống theo thang máy chữa cháy (D.13 b, d).");
            if (dem && !van) luuY.Add(k.Ten() + ": máy chỉ thấy MỘT khoang đệm nên không vẽ MFD (D.13 e). Hệ còn phục vụ tầng khác thì quét cả các tầng đó, hoặc đặt TA_TANG.");
            if (!dem && ds.Count == 1 && ds[0].Mb.SoTang == 1 && soTang <= 1) luuY.Add(k.Ten() + ": cửa sổ chỉ có một tầng, lưu lượng " + SoVn.Viet(k.QQuat, 0) + " m³/h là của MỘT tầng. Quét cả các tầng buồng này đi qua thì mới đủ.");
            List<TT_TangTa> daVe = new List<TT_TangTa>(); Action xa = null; // xa: van xả áp của buồng thang, giếng, vẽ ở tầng trên cùng
            foreach (TT_TangTa t in ds)
                foreach (TT_PhTa p in t.Ph.Where(x => x.Loai == k.He.Loai && ttTaNho.Exists(n => n.Cha == "" && n.Khoa == ma && Math.Abs(n.X - x.X - t.Mb.GocX) + Math.Abs(n.Y - x.Y - t.Mb.GocY) < 0.01)))
                {
                    TT_VeTa v = lay(t); List<double[]> bien = p.P.Bien; v.He = k.Ten(); v.Neo = new double[] { p.X, p.Y };
                    Dictionary<string, object> kq = new Dictionary<string, object>(); kq["tang"] = t.Ten; kq["buong"] = v.Cho(v.Neo); hinh.Add(kq);
                    Predicate<KheTa> ngoai = TT_TaNgoai(v, bien);
                    if (k.He.Loai != LoaiHe.GiengThang && !p.Pa)        // D.11, D.12 a; buồng đã có chữ này thì thôi
                    {
                        string he = v.He; double[] neo = v.Neo, hb = { p.X - p.W / 2, p.Y - p.H / 2, p.X + p.W / 2, p.Y + p.H / 2 }; string ap = HangSo.So(PhienTangAp.DU_LIEU, "dp_min") + "Pa~" + HangSo.So(PhienTangAp.DU_LIEU, "dp_max") + "Pa";
                        v.Nhan.Insert(0, delegate { v.He = he; v.Neo = neo; double w = HinhPhang.RongChu(ap, v.Cao); double[] q = TimChoTa.Nhan(hb, w, 1.4 * v.Cao, v.Cao, true, v.Chan, v.Net, (x, y) => 0); TT_TaChu(v, q[0], q[1], ap, TT_TA_AP); v.Chan.Add(new double[] { q[0] - w / 2, q[1] - v.Cao, q[0] + w / 2, q[1] + v.Cao, 60 }); });
                    }
                    if (!dem && k.AVan > 0)
                    {
                        TT_TangTa t1 = t; TT_PhTa p1 = p; double[] neo = v.Neo; // giếng, buồng thang: áp dư thoát ra ngoài trời, không sang phòng khác
                        xa = delegate { TT_VeTa v1 = lay(t1); v1.He = k.Ten(); v1.Neo = neo; TT_TaVeXa(k, v1, p1.P.Bien, ngoai, i => -1, neo, kq, luuY); if (kq.ContainsKey("xa_ap")) r["xa_ap"] = kq["xa_ap"]; };
                    }
                    if (TT_TaKhoaTang(t).Intersect(k.TangMieng).Any())
                    {
                        double[] co = truc == null ? null : new double[] { truc[0] - t.Dx, truc[1] - t.Dy, truc[2], truc[3], truc[4], truc[5] }; TT_TaCo(k, co0);
                        ChoTa c = TT_TaChon(v, k, bien, van, co, ngoai, s => 0, dem ? p.I : -1, ds.Skip(ds.IndexOf(t) + 1));
                        if (c == null)
                        {
                            kq["chua_ve"] = co == null ? "không có chỗ đặt trục" : "trục đã chốt không tới được buồng";
                            luuY.Add(k.Ten() + ", " + TangTa.Goi(t.Ten) + ", buồng ở " + v.Cho(v.Neo) + ": " + (co == null ? "không có hộp kỹ thuật, góc buồng, phòng bên, tường ngoài nào lọt trục " + Hk.VietCo(k.Rong, k.Cao) + " và miệng (đã thử hẹp tới 300, cao tới " + TimChoTa.CAO_MIENG + " mm) mà còn lối đi " + SoVn.VietGon(TimChoTa.LOI_DI, 1) + " m: CHƯA VẼ trục, miệng. Kiến trúc chừa hộp, hoặc gõ TA_CO, TA_MIENG nhỏ hơn."
                                : "trục đã chốt (ở tầng dưới, hoặc ô truc) không nối thẳng vào được tường buồng này: CHƯA VẼ nhánh, miệng."));
                            if (co != null) { daVe.Add(t); List<double[]> g4 = TT_TaGoc(co, k); TT_TaNet(v, TT_TA_VAN, true, g4); TT_TaGiu(v, g4.ToArray()); TT_TaNhanTruc(v, k, g4, TT_TaEi(k, v, c, "")); }
                        }
                        else
                        {
                            daVe.Add(t); if (c.Dam) luuY.Add(TT_TaCauDam(v, c, k));
                            TT_TaVeTruc(v, k, c, van, TT_TaEi(k, v, c, ""), k.MiengTang); kq["tai"] = v.Cho(c.Tam()); kq["truc_tai"] = TT_TaViTri(v, c.Tam()); kq["kieu"] = c.Kieu; kq["mieng"] = Hk.VietCo(k.RongMieng, k.CaoMieng); kq["nhanh"] = Hk.VietCo(k.RongNhanh, k.CaoNhanh); r["truc"] = Hk.VietCo(k.Rong, k.Cao); r["h"] = k.HChon;
                            if (truc == null || truc[4] == 0) { double[] x = c.Tam(); truc = new double[] { x[0] + t.Dx, x[1] + t.Dy, -c.Khe.Ny, c.Khe.Nx, c.A, c.B }; luuY.Add(TT_TaCauTruc(v, c, k)); }
                            if (k.MiengTang > 1) luuY.Add(k.Ten() + ": mỗi tầng " + k.MiengTang + " miệng, máy chỉ vẽ một, nhãn ghi số lượng.");
                            if (dem) TT_TaVeXa(k, v, bien, ngoai, i => TT_TaBen(t, i, false), new double[] { c.Khe.X, c.Khe.Y }, kq, luuY);
                        }
                    }
                }
            if (xa != null) xa();
            // Tầng đặt quạt: mái (hoặc tầng thấp nhất khi ô Vị trí quạt chọn dưới cùng), có trong cửa sổ thì vẽ
            if (truc == null) return;
            bool duoi = Hk.Chon(k.He.Ts, "TA_QUAT") == 1;
            TT_TangTa tq = duoi ? ds.Find(t => TT_TaKhoaTang(t).Contains(k.Tang[0])) : ds.LastOrDefault(t => TangTa.ThuTu(TT_TaKhoaTang(t)[0]) >= 997);
            double[] tr4 = truc; Func<TT_TangTa, List<double[]>> gocO = t => TT_TaGoc(new double[] { tr4[0] - t.Dx, tr4[1] - t.Dy, tr4[2], tr4[3], tr4[4], tr4[5] }, k);
            // Tầng trục chỉ đi qua: vẫn phải có hình trục để chừa lỗ sàn
            int dau = daVe.Count == 0 ? ds.Count : ds.IndexOf(daVe[0]), cuoi = tq == null ? ds.Count : ds.IndexOf(tq);
            for (int i = duoi ? Math.Max(0, cuoi + 1) : dau + 1; i < (duoi ? dau : cuoi); i++)
            {
                TT_TangTa t = ds[i]; if (daVe.Contains(t) || !t.Khop) continue;
                TT_VeTa v = lay(t); TT_TaCo(k, co0); List<double[]> g4 = gocO(t); double[] hb = TimChoTa.Hop(g4), tam = { (hb[0] + hb[2]) / 2, (hb[1] + hb[3]) / 2 }; v.He = k.Ten(); v.Neo = tam;
                bool de = v.Ban.Exists(x => TimChoTa.De(x, hb, -0.05)) || g4.Concat(new List<double[]> { tam }).Any(p => v.Mb.Vach.TrongTuong(p[0] + 0.1 * (tam[0] - p[0]), p[1] + 0.1 * (tam[1] - p[1]), LoaiVach.TatCa)) || v.Mb.PhongTai(tam[0], tam[1]) >= 0 && t.Ph[v.Mb.PhongTai(tam[0], tam[1])].Loai != null;
                TT_TaHinhTruc(v, k, g4);
                luuY.Add(k.Ten() + ", " + TangTa.Goi(t.Ten) + ": trục đi qua ở " + v.Cho(tam) + (de && !v.Hop.Exists(x => TimChoTa.De(x, hb, -0.05)) ? ", ĐÈ tường, cột, buồng thang hoặc hình đã vẽ: chốt chỗ khác bằng \"truc\"." : ": chừa lỗ sàn."));
            }
            if (tq == null) { r["quat"] = "tầng đặt quạt không có trong cửa sổ"; return; }
            // Hình trục ở tầng quạt vẽ ngay, quạt để sau: quạt hệ này không được đè trục hệ kia
            TT_VeTa vq = lay(tq); TT_TaCo(k, co0); List<double[]> g4q = gocO(tq); double[] b = TimChoTa.Hop(g4q);
            if (!duoi && ds.Count > 1 && vq.Nk.Khoi.Where(x => x.Loai == 1).Sum(x => Math.Max(x.X1 - x.X0, x.Y1 - x.Y0)) * vq.M < 10) vq.Duoi = lay(ds[ds.IndexOf(tq) - 1]); // mái chỉ có lưới trục, không vẽ tường
            vq.He = k.Ten(); vq.Neo = new double[] { (b[0] + b[2]) / 2, (b[1] + b[3]) / 2 };
            if (!daVe.Contains(tq) && !vq.Ban.Exists(x => TimChoTa.De(x, b, -0.05))) TT_TaHinhTruc(vq, k, g4q);
            if (duoi) { r["quat"] = "chưa vẽ"; luuY.Add(k.Ten() + ": quạt đặt dưới cùng, " + TangTa.Goi(tq.Ten) + ": CHƯA VẼ quạt " + SoVn.Viet(k.QQuat, 0) + " m³/h và ống lấy gió. Cửa lấy gió phải ở tường ngoài (D.10), cách cửa xả khói từ " + HangSo.So(PhienTangAp.DU_LIEU, "cach_xa") + " m (D.13 c): kỹ sư chọn phòng quạt."); return; }
            vq.Quat.Add(delegate { TT_TaVeQuat(k, vq, b, hut, ds, r, luuY, dsDo); });
        }

        static void TT_TaHinhTruc(TT_VeTa v, KqTa k, List<double[]> g) { TT_TaNet(v, TT_TA_VAN, true, g); TT_TaNet(v, TT_TA_VAN, false, new double[][] { g[0], g[2] }); TT_TaGiu(v, g.ToArray()); TT_TaNhanTruc(v, k, g, TT_TaEi(k, v, null, "")); }

        /// Van xả áp cần của hệ, m² và cỡ, theo kết quả phép tính 14; 0 = không cần. Khoang đệm: của các tầng khoa; buồng thang, giếng thang: một van cho cả hệ. Sơ đồ nguyên lý dùng chung.
        static double TT_TaCoXa(KqTa k, ICollection<string> khoa, out int rong, out int cao)
        {
            double a = k.He.Loai != LoaiHe.KhoangDem ? k.AVan : k.Dem.Where(d => d.Khoa == "" || khoa.Contains(d.Khoa)).Select(d => d.AVan).DefaultIfEmpty(0).Max(), chon = Hk.So(k.He.Ts, "TA_AVAN"); rong = cao = 0;
            if (!(a > 0)) return 0;
            if (!double.IsNaN(chon)) a = Math.Max(a, chon);
            CotApHk.ChonCo(3600 * a, 1, TT_TA_CAO_XA, 0, 0, out rong, out cao); return a;
        }

        /// Van xả áp trên vách buồng. ben: giá xả sang phòng bên, âm = cấm; mieng: chỗ miệng cấp, van đặt xa ra.
        static void TT_TaVeXa(KqTa k, TT_VeTa v, List<double[]> bien, Predicate<KheTa> ngoai, Func<int, double> ben, double[] mieng, Dictionary<string, object> kq, List<string> luuY)
        {
            bool dem = k.He.Loai == LoaiHe.KhoangDem; int rong, cao, phong; double a = TT_TaCoXa(k, TT_TaKhoaTang(v.T), out rong, out cao);
            if (a <= 0) return;
            KheTa s = TimChoTa.XaAp(v.Mb, bien, rong / 1000.0, s0 => !v.Ham && ngoai(s0), ben, v.Ban, mieng, out phong); // tường hầm giáp đất: không xả qua đó
            if (s == null) { luuY.Add(k.Ten() + ", " + TangTa.Goi(v.T.Ten) + ", buồng ở " + v.Cho(v.Neo) + ": cần van xả áp thoáng " + SoVn.VietGon(a, 3) + " m² (" + Hk.VietCo(rong, cao) + ") mà " + (dem ? "vách đệm không có mảng tường đặc nào đủ rộng, không vướng miệng cấp: CHƯA VẼ." : "buồng không có mảng tường ngoài nào đủ rộng: CHƯA VẼ. Đặt van ở trần hoặc tường trên cùng, xả ra ngoài trời; không có van thì áp khi mọi cửa đóng vượt " + HangSo.So(PhienTangAp.DU_LIEU, "dp_max") + " Pa (D.12 a, d).")); return; }
            double b = rong / 2000.0; double[][] kh = { s.Ra(0, -b), s.Ra(0, b), s.Ra(s.Day, b), s.Ra(s.Day, -b) };
            TT_TaNet(v, TT_TA_VAN, true, kh);
            for (double y = -b + 0.05; y < b - 0.05; y += 0.1) TT_TaNet(v, TT_TA_VAN, false, new double[][] { s.Ra(s.Day * 0.2, y), s.Ra(s.Day * 0.8, Math.Min(b, y + 0.07)) });
            TT_TaMuiTen(v, s, -0.1, s.Day + 0.55, 0, TT_TA_VAN);
            double[][] ca = { s.Ra(-0.1, -b), s.Ra(-0.1, b), s.Ra(s.Day + 0.55, b), s.Ra(s.Day + 0.55, -b) }; TT_TaGiu(v, ca);
            TT_TaNhan(v, TimChoTa.Hop(ca.ToList()), new List<string> { "VAN XẢ ÁP " + Hk.VietCo(rong, cao) }, true, false); kq["xa_ap"] = Hk.VietCo(rong, cao);
            if (phong >= 0) luuY.Add(k.Ten() + ", " + TangTa.Goi(v.T.Ten) + ": van xả áp ở " + v.Cho(new double[] { s.X, s.Y }) + " xả vào " + (v.Mb.Phong[phong].Ten == "" ? "phòng bên" : v.Mb.Phong[phong].Ten) + " vì vách đệm không giáp ngoài nhà: soát vách ngăn cháy chỗ đó, có lối xả ra ngoài trời thì dời.");
        }
    }
}
