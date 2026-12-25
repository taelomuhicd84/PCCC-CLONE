// Phần ống gió của lượt quét bóc khối lượng: block HK_*, miệng, quạt, block ống gió người dùng khai, điền cao ống theo chữ cỡ. Phần còn lại của GomKl ở QuetKl.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.KhoiLuong;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        partial class GomKl
        {
            // ----- ống gió -----

            /// Móc BoiCanh.OngGio. Block HK_* (kể cả block người dùng thay), miệng và quạt của phép 13, block ống gió người dùng khai.
            public bool OngGio(BlockReference br, Matrix3d tf, int nhan)
            {
                if (vaiTro == null)
                {
                    vaiTro = TT_HK_VAI_TRO.ToDictionary(v => v, v => v, StringComparer.OrdinalIgnoreCase);
                    foreach (KeyValuePair<string, string> x in TT_HkAnhXa()) vaiTro[x.Value] = x.Key;
                }
                string ten = TenBlock(br, Bc.Tr), vt;
                Dictionary<string, string> xd = TT_DocXData(br);
                bool hk = TT_HkXd(xd, "sodo") == "hutkhoi";
                if (!xd.TryGetValue("khoi", out vt) && !vaiTro.TryGetValue(ten, out vt)) vt = TT_HkXd(xd, "hk") == "mieng" ? "HK_MIENG" : TT_HkXd(xd, "hk") == "quat" ? "HK_QUAT" : "";
                BlockGioKl g = vt == "" ? D.BlockGio.FirstOrDefault(x => x.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase)) : null;
                if (vt == "" && g == null) return hk; // nhãn, vòng nút của phép 13: không phải khối lượng
                NguonMa nguon;
                string ma = MaKhoi(br, Bc, out nguon);
                if (ma != null && nguon != NguonMa.MayDoan && !ma.StartsWith("ONG_GIO_", StringComparison.Ordinal)) return false; // người dùng gán mã khác, hoặc bảo đừng đếm
                if (nhan == 0) return true;

                Point3d p = br.Position.TransformBy(tf);
                KhoiGio k = new KhoiGio { Handle = Bc.Goc.Handle.ToString(), Khu = TenKhu(Bc, p), X = p.X * M, Y = p.Y * M };
                GioGom gom = new GioGom { K = k, D = Diem(br, tf, "", ten) };
                double tl = Math.Abs(tf.GetScale());
                Func<string, double> so = t => t == "" ? double.NaN : TT_HkDocSo(br, t, M) * tl;
                Func<double, int> tron = x => double.IsNaN(x) ? 0 : (int)Math.Round(x);
                double dai = double.NaN;
                if (hk)
                {
                    string he = xd.ContainsKey("hkphu") ? xd["hkphu"] : TT_HkXd(xd, "hkten"), bo = BoDau(he);
                    k.He = bo.StartsWith("bk", StringComparison.Ordinal) || bo.Contains("bu khi") ? "bu" : "hut";
                    if (xd.ContainsKey("nut")) gom.Nut = he + "|" + xd["nut"];
                }
                else k.He = HeGio(nguon == NguonMa.GanTay ? ma : null, br, g);

                if (g != null)
                {
                    KieuGio kieu;
                    k.Kieu = Enum.TryParse(g.Kieu.Replace("_", ""), true, out kieu) ? kieu : KieuGio.Ong;
                    if (k.Kieu != KieuGio.Ong) k.VaiTro = g.Ma;
                    k.W1 = tron(so(g.Rong)); if (g.Cao != "chu") k.H1 = tron(so(g.Cao));
                    dai = g.Dai != "" ? so(g.Dai) : g.DaiCoDinh * Math.Abs(br.ScaleFactors.X) * tl * M * 1000;
                }
                else
                {
                    string kieu = vt == "HK_VAN" ? "Loai" : "Kieu", trangThai = TT_HkThamSo(br, kieu, "", x => Convert.ToString(x.Value));
                    k.VaiTro = trangThai == "" || vt == "HK_QUAT" ? vt : vt + "|" + trangThai;
                    int r = 0, c = 0;
                    switch (vt)
                    {
                        case "HK_ONG":
                            k.Kieu = KieuGio.Ong; k.W1 = tron(so("Rong")); dai = so("Dai");
                            if (Hk.DocCo(TT_HkXd(xd, "co"), out r, out c))
                            {
                                k.H1 = c; if (k.W1 == 0 || xd.ContainsKey("tam")) k.W1 = r;
                                if (gom.Nut != "" && !coNut.ContainsKey(gom.Nut)) coNut[gom.Nut] = new CoGom { R = r, C = c };
                            }
                            if (xd.ContainsKey("tam") || double.IsNaN(dai)) { double[] kh = Khung(br); dai = kh == null ? double.NaN : (kh[2] - kh[0]) * Math.Abs(br.ScaleFactors.X) * tl * M * 1000; } // block người dùng co giãn cho khít
                            break;
                        case "HK_CO": k.Kieu = KieuGio.Co; k.W1 = tron(so("Rong")); k.GocDo = trangThai.EndsWith("45", StringComparison.Ordinal) ? 45 : 90; break;
                        case "HK_TE": k.Kieu = KieuGio.Te; k.W1 = tron(so("Rong1")); k.W2 = tron(so("RongN")); k.W3 = tron(so("Rong2")); break;
                        case "HK_THAP": k.Kieu = KieuGio.Thap; k.W1 = tron(so("Rong1")); k.W2 = k.W3 = tron(so("RongN")); k.W4 = tron(so("Rong2")); break;
                        case "HK_CHAC": k.Kieu = KieuGio.Chac; k.W1 = tron(so("Rong")); k.W2 = k.W3 = tron(so("RongN")); break;
                        case "HK_CON": k.Kieu = KieuGio.Con; k.W1 = tron(so("Rong1")); k.W2 = tron(so("Rong2")); dai = so("Dai"); break;
                        case "HK_VAN": k.Kieu = KieuGio.Van; k.W1 = tron(so("Rong")); break;
                        default:
                            k.Kieu = vt == "HK_QUAT" ? KieuGio.Quat : KieuGio.Mieng;
                            if (TT_HkCoKhoi(br, xd, M, out r, out c)) { k.W1 = (int)Math.Round(r * tl); k.H1 = (int)Math.Round(c * tl); }
                            break;
                    }
                }
                k.Dai = double.IsNaN(dai) ? 0 : dai / 1000;
                gom.Truc = Truc(br, tf, k.Dai);
                for (int i = 0; i < nhan; i++) Gio.Add(gom);
                return true;
            }

            /// Hệ của ống gió: mã gán cho block > mã gán cho layer > tên layer > mã khai sẵn ở block_gio. "" = chưa rõ.
            string HeGio(string ma, BlockReference br, BlockGioKl g)
            {
                if (ma == null && !D.GanLop.TryGetValue(KhoaNet(br), out ma) && !D.GanLop.TryGetValue(br.Layer, out ma)) { GoiY y = LopCua(br).GoiY; ma = y.Chac >= GoiY.NGUONG ? y.Ma : ""; }
                if (!ma.StartsWith("ONG_GIO_", StringComparison.Ordinal)) ma = g == null ? "" : g.Ma;
                return ma == "ONG_GIO_HK" ? "hut" : ma == "ONG_GIO_BK" ? "bu" : ma == "ONG_GIO_TA" ? "tang_ap" : "";
            }

            /// Hai đầu tim ống, mét: qua tâm khung, dọc cạnh khung gần chiều dài nhất.
            double[] Truc(BlockReference br, Matrix3d tf, double dai)
            {
                double[] k = Khung(br);
                Matrix3d t = tf * br.BlockTransform;
                if (k == null) { Point3d p = br.Position.TransformBy(tf); return new[] { p.X * M, p.Y * M, p.X * M, p.Y * M }; }
                double x = (k[0] + k[2]) / 2, y = (k[1] + k[3]) / 2, f = Math.Abs(t.GetScale()) * M;
                bool ngang = dai <= 0 || Math.Abs((k[2] - k[0]) * f - dai) <= Math.Abs((k[3] - k[1]) * f - dai);
                Point3d a = new Point3d(ngang ? k[0] : x, ngang ? y : k[1], 0).TransformBy(t), b = new Point3d(ngang ? k[2] : x, ngang ? y : k[3], 0).TransformBy(t);
                return new[] { a.X * M, a.Y * M, b.X * M, b.Y * M };
            }

            const double CHU_CACH = 2; // m, quy ước máy: chữ cỡ ghi cách tim ống tới đây
            /// Điền cao ống: nhãn cùng đoạn của phép 13 > chữ cỡ gần nhất cùng bề rộng > ống chạm nhau cùng bề rộng. Không thấy thì ThieuCo, không đoán.
            public void DienCo()
            {
                List<GioGom> cho = Gio.Distinct().Where(g => g.K.Kieu != KieuGio.Mieng && g.K.Kieu != KieuGio.Quat).ToList(), thieu = new List<GioGom>();
                foreach (GioGom g in cho)
                {
                    CoGom c;
                    if (g.Nut != "" && coNut.TryGetValue(g.Nut, out c)) { if (g.K.H1 == 0) Dat(g.K, c.C); if (g.K.W1 == 0) g.K.W1 = c.R; g.K.Ei = c.Ei; }
                    if (g.K.H1 > 0 && g.K.W1 > 0) continue;
                    c = co.Where(x => g.K.W1 == 0 || Math.Abs(x.R - g.K.W1) <= 0.05 * g.K.W1).Select(x => new { C = x, L = KlLoaiTru.Cach(x.X, x.Y, g.Truc) }).Where(x => x.L <= CHU_CACH).OrderBy(x => x.L).Select(x => x.C).FirstOrDefault();
                    if (c == null) { thieu.Add(g); continue; }
                    if (g.K.W1 == 0) g.K.W1 = c.R;
                    if (g.K.H1 == 0) Dat(g.K, c.C);
                    g.K.Ei = c.Ei;
                }
                for (bool doi = true; doi; )
                {
                    doi = false;
                    foreach (GioGom g in thieu.Where(x => x.K.H1 == 0 || x.K.W1 == 0).ToList())
                    {
                        GioGom ke = cho.FirstOrDefault(x => x.K.H1 > 0 && x.K.W1 > 0 && (g.K.W1 == 0 || new[] { x.K.W1, x.K.W2, x.K.W3, x.K.W4 }.Contains(g.K.W1)) && x.K.He == g.K.He
                            && Math.Min(Math.Min(KlLoaiTru.Cach(g.Truc[0], g.Truc[1], x.Truc), KlLoaiTru.Cach(g.Truc[2], g.Truc[3], x.Truc)), Math.Min(KlLoaiTru.Cach(x.Truc[0], x.Truc[1], g.Truc), KlLoaiTru.Cach(x.Truc[2], x.Truc[3], g.Truc))) <= 0.3);
                        if (ke == null) continue;
                        if (g.K.W1 == 0) g.K.W1 = ke.K.W1;
                        if (g.K.H1 == 0) Dat(g.K, ke.K.H1);
                        if (string.IsNullOrEmpty(g.K.Ei)) g.K.Ei = ke.K.Ei;
                        doi = true;
                    }
                }
                foreach (GioGom g in cho) g.K.ThieuCo = g.K.H1 == 0 || g.K.W1 == 0;
            }
            /// Mọi phía cùng một chiều cao: cao phía vào và phía nhánh không ghi trên bản vẽ.
            static void Dat(KhoiGio k, int cao) { k.H1 = cao; if (k.W2 > 0) k.H2 = cao; if (k.W3 > 0) k.H3 = cao; if (k.W4 > 0) k.H4 = cao; }
        }
    }
}
