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
                if (nhan > 0 && RE_NGAT.IsMatch(ChuVn.BoDau(TenBlock(br, Bc.Tr)).ToUpperInvariant())) { Point3d q = br.Position.TransformBy(tf); ngat.Add(new[] { q.X * M, q.Y * M }); }
                if (vaiTro == null)
                {
                    vaiTro = TT_HK_VAI_TRO.ToDictionary(v => v, v => v, StringComparer.OrdinalIgnoreCase);
                    foreach (KeyValuePair<string, string> x in TT_HkAnhXa()) vaiTro[x.Value] = x.Key;
                }
                string ten = TenBlock(br, Bc.Tr), vt;
                Dictionary<string, string> xd = TT_DocXData(br);
                bool ta = xd.ContainsKey("tamb"), hk = ta || TT_HkXd(xd, "sodo") == "hutkhoi"; // tamb: hình của thao tác tang_ap
                if (!xd.TryGetValue("khoi", out vt) && !vaiTro.TryGetValue(ten, out vt)) vt = TT_HkXd(xd, "hk") == "mieng" ? "HK_MIENG" : TT_HkXd(xd, "hk") == "quat" ? "HK_QUAT" : "";
                BlockGioKl g = vt == "" ? D.BlockGio.FirstOrDefault(x => x.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase)) : null;
                if (vt == "" && g == null) return hk; // nhãn, vòng nút của phép 13: không phải khối lượng
                if (g != null && g.Mau != "") { vt = g.Mau; g = null; } // khai "mau": đọc như block HK_* đó
                NguonMa nguon;
                string ma = MaKhoi(br, Bc, out nguon);
                if (ma != null && nguon != NguonMa.MayDoan && !ma.StartsWith("ONG_GIO_", StringComparison.Ordinal)) return false; // người dùng gán mã khác, hoặc bảo đừng đếm
                if (nhan == 0 || ta && vt == "HK_QUAT") return true; // tang_ap mượn khối quạt vẽ trục đứng: không phải quạt

                Point3d p = br.Position.TransformBy(tf);
                KhoiGioDo k = new KhoiGioDo { Handle = Bc.Goc.Handle.ToString(), Khu = TenKhu(Bc, p), X = p.X * M, Y = p.Y * M };
                GioGom gom = new GioGom { K = k, D = Diem(br, tf, "", ten) };
                double tl = Math.Abs(tf.GetScale());
                Func<string, double> so = t => { if (t == "") return double.NaN; double x = TT_HkDocSo(br, t, M); return (double.IsNaN(x) ? SoGhi(xd, t) * Math.Abs(br.ScaleFactors.X) * M * 1000 : x) * tl; };
                Func<double, int> tron = x => double.IsNaN(x) ? 0 : (int)Math.Round(x);
                double dai = double.NaN;
                if (hk)
                {
                    string he = xd.ContainsKey("hkphu") ? xd["hkphu"] : TT_HkXd(xd, ta ? "tamb" : "hkten"), bo = BoDau(he);
                    k.He = bo.StartsWith("bk", StringComparison.Ordinal) || bo.Contains("bu khi") ? "bu" : ta ? "tang_ap" : "hut";
                    if (xd.ContainsKey("nut")) gom.Nut = he + "|" + xd["nut"];
                }
                else { k.He = HeGio(nguon == NguonMa.GanTay ? ma : null, br); if (k.He == "") { choHe[gom] = g == null ? "" : g.Ma; lopGio[gom] = br.Layer; } }

                if (g != null)
                {
                    KieuGio kieu;
                    k.Kieu = Enum.TryParse(g.Kieu.Replace("_", ""), true, out kieu) ? kieu : KieuGio.Ong;
                    if (k.Kieu != KieuGio.Ong) k.VaiTro = g.Ma;
                    k.W1 = tron(so(g.Rong)); if (g.Cao != "chu") k.H1 = tron(so(g.Cao));
                    dai = g.Dai != "" ? so(g.Dai) : g.DaiCoDinh * Math.Abs(br.ScaleFactors.X) * tl * M * 1000;
                    double[] kh = g.Dai != "" && k.Kieu == KieuGio.Ong && k.W1 > 0 ? Khung(br) : null;
                    if (kh != null)
                    {
                        // tham số kéo dài của block mẫu có khi lớn hơn thân ống vẽ ra (điểm gốc tham số lệch đầu ống): theo thân ống, cạnh kia là bề rộng
                        double f = Math.Abs(br.ScaleFactors.X) * tl * M * 1000, x = (kh[2] - kh[0]) * f, y = (kh[3] - kh[1]) * f, ve = Math.Abs(y - k.W1) <= Math.Abs(x - k.W1) ? x : y;
                        if (ve > 0 && ve < dai) dai = ve;
                    }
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
                            if (hk && vt == "HK_MIENG") k.Kem = "OBD"; // nhãn và bảng cột áp của phép 13 luôn là miệng + OBD
                            if (TT_HkCoKhoi(br, xd, M, out r, out c)) { k.W1 = (int)Math.Round(r * tl); k.H1 = (int)Math.Round(c * tl); }
                            break;
                    }
                }
                if (k.Kieu != KieuGio.Ong && xd.ContainsKey("so")) { double f = Math.Abs(br.ScaleFactors.X) * tl * M * 1000; k.MatBang = SoGhi(xd, "MatBang") * f * f; k.Vach = SoGhi(xd, "Vach") * f; }
                int rt, ct; string eiTen;
                if ((k.Kieu == KieuGio.Mieng || k.Kieu == KieuGio.Van) && k.H1 == 0 && Nd.CoGio(ten, out rt, out ct, out eiTen)) { k.W1 = rt; k.H1 = ct; k.Ei = eiTen; } // "GV400x200"
                k.Dai = double.IsNaN(dai) ? 0 : dai / 1000;
                if (br.ObjectId != Bc.Goc) { double cu; string cha = TenBlock((BlockReference)Bc.Tr.GetObject(Bc.Goc, OpenMode.ForRead), Bc.Tr); chua.Add(Bc.Goc); gioTrong.TryGetValue(cha, out cu); gioTrong[cha] = cu + (k.Kieu == KieuGio.Ong ? nhan * k.Dai : 0); }
                gom.Truc = Truc(br, tf, k.Dai);
                for (int i = 0; i < nhan; i++) Gio.Add(gom);
                return true;
            }

            /// Số trong dấu so của khối dựng từ nét (TT_HkChenNet), mm; không có ⇒ NaN.
            static double SoGhi(Dictionary<string, string> xd, string ten)
            {
                string s = TT_HkXd(xd, "so").Split(',').FirstOrDefault(x => x.StartsWith(ten + "=", StringComparison.Ordinal)); double v;
                return s != null && double.TryParse(s.Substring(ten.Length + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : double.NaN;
            }

            /// Hệ của ống gió theo mã gán cho block > mã gán cho layer > tên layer chắc chắn. "" = PhanHe xét sau khi đọc hết chữ.
            string HeGio(string ma, BlockReference br)
            {
                if (ma == null && !D.GanLop.TryGetValue(KhoaNet(br), out ma) && !D.GanLop.TryGetValue(br.Layer, out ma)) { GoiY y = LopCua(br).GoiY; ma = y.Chac >= GoiY.NGUONG ? y.Ma : ""; }
                return HeCuaMa(ma);
            }
            static string HeCuaMa(string ma) { return ma == "ONG_GIO_HK" ? "hut" : ma == "ONG_GIO_BK" ? "bu" : ma == "ONG_GIO_TA" ? "tang_ap" : ""; }

            static readonly Regex RE_NGAT = new Regex(@"BREAK|\bNGAT\b"), RE_QUAT = new Regex(@"M3\s*/\s*H|\bPA\b|\bKW\b|\bQUAT\b"), RE_MIENG = new Regex(@"GRILL|DIFFUSER|LOUV|MIENG"), RE_LOP_GIO = new Regex(@"\bONG[ -]?GIO\b");
            readonly List<double[]> ngat = new List<double[]>();                                // ký hiệu ngắt ống, m
            readonly Dictionary<GioGom, string> choHe = new Dictionary<GioGom, string>();       // chưa rõ hệ → mã khai sẵn ở block_gio
            readonly Dictionary<GioGom, string> lopGio = new Dictionary<GioGom, string>();      // ống máy tự nhận → layer
            readonly Dictionary<GioGom, ChuCoGio> chuGio = new Dictionary<GioGom, ChuCoGio>();  // ống hai nét → chữ cỡ của nó
            readonly HashSet<ObjectId> chua = new HashSet<ObjectId>();                          // block lớn (mặt bằng dán) có block ống gió bên trong
            readonly Dictionary<string, double> gioTrong = new Dictionary<string, double>();    // tên block lớn → mét ống gió trong nó
            readonly HashSet<GioGom> haiNet = new HashSet<GioGom>();
            static string Hoa(string s) { return ChuVn.BoDau(s).ToUpperInvariant().Replace('_', ' '); }
            static string MoiCach(string s) { return string.Join("|", NhanDangKl.DocHai(s)); } // tên layer gõ VNI, TCVN3 cũng đọc ra hệ

            /// Chữ nằm trong block lớn có chứa ống gió: ThemChu chỉ đọc chữ nằm thẳng trong Model.
            List<ChuKl> ChuTrongBlock()
            {
                List<ChuKl> kq = new List<ChuKl>();
                foreach (ObjectId id in chua) { BlockReference br = (BlockReference)Bc.Tr.GetObject(id, OpenMode.ForRead); ChuTrong(br.BlockTableRecord, br.BlockTransform, 1, kq); }
                return kq;
            }
            void ChuTrong(ObjectId btr, Matrix3d tf, int sau, List<ChuKl> kq)
            {
                foreach (ObjectId id in (BlockTableRecord)Bc.Tr.GetObject(btr, OpenMode.ForRead))
                {
                    string loai = id.ObjectClass.DxfName;
                    if (loai != "TEXT" && loai != "MTEXT" && (loai != "INSERT" || sau >= SAU_TOI_DA)) continue;
                    Entity e = (Entity)Bc.Tr.GetObject(id, OpenMode.ForRead);
                    if (!e.Visible || Bc.Bo != null && Bc.Bo.Contains(e.LayerId)) continue;
                    BlockReference br = e as BlockReference;
                    if (br != null) { if (!(br is Table)) ChuTrong(br.BlockTableRecord, tf * br.BlockTransform, sau + 1, kq); continue; }
                    string s = e is DBText ? ((DBText)e).TextString : ((MText)e).Text;
                    if (s.IndexOfAny(new[] { 'x', 'X', '×', '*' }) < 0) continue;
                    try
                    {
                        Extents3d k = GomKl.KL_HopChu(e); Point3d a = k.MinPoint.TransformBy(tf), b = k.MaxPoint.TransformBy(tf);
                        kq.Add(new ChuKl { Chu = s.Trim(), X = (a.X + b.X) / 2 * M, Y = (a.Y + b.Y) / 2 * M, W = Math.Abs(b.X - a.X) * M, H = Math.Abs(b.Y - a.Y) * M });
                    }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ rỗng khung
                }
            }

            /// Chữ thông số quạt; "PA 600x300", "800x400 - 12000 m3/h" là nhãn cỡ ống.
            bool LaThongSo(string chu) { int r, c; string ei; return RE_QUAT.IsMatch(Hoa(chu)) && (NhanDangKl.RE_MAY.IsMatch(Hoa(chu)) || !Nd.CoGio(chu, out r, out c, out ei)); }

            /// Ống gió vẽ hai nét trên layer ống gió: ghép mép ở KlOngGioNet, nét đã ghép không còn báo là nét chưa rõ mã.
            void OngHaiNet(List<ChuCoGio> chu)
            {
                List<NetGom> net = Net.Where(n => (n.L.DaGan || n.Cha == "" && Bc.Doan != null) && n.M.Ma == "" && (n.L.GoiY.Loai == "ong_gio" || n.L.Ma.StartsWith("ONG_GIO_", StringComparison.Ordinal)) && (n.L.DaGan || !RE_MIENG.IsMatch(Hoa(n.L.Lop))))
                    .Concat(NetLa.Where(n => Bc.Doan != null && RE_LOP_GIO.IsMatch(Hoa(n.L.Lop)))).ToList();
                if (net.Count == 0) return;
                List<double[]> daCo = Gio.Where(g => g.K.Kieu == KieuGio.Ong).Select(g => new[] { g.Truc[0], g.Truc[1], g.Truc[2], g.Truc[3], g.K.W1 / 1000.0 }).ToList();
                KqOngNet kq = KlOngGioNet.Ghep(net.Select(n => n.N).ToList(), chu, CHU_CACH, ngat, Chu.Where(c => LaThongSo(c.Chu)).Select(c => new[] { c.X, c.Y }).ToList(), daCo, new HashSet<string>(net.Where(n => n.L.DaGan).Select(n => n.L.Lop)));
                foreach (OngNet o in kq.Ong)
                {
                    double x = (o.Tim[0] + o.Tim[2]) / 2, y = (o.Tim[1] + o.Tim[3]) / 2;
                    KhoiGioDo k = new KhoiGioDo { Handle = o.Handle[0].Split('#')[0], Khu = TenKhu(Bc, new Point3d(x / M, y / M, 0)), X = x, Y = y, Dai = o.Dai, W1 = (int)Math.Round(o.RongVe * 1000), Ngo = true, Nguon = "ống hai nét, layer " + o.Lop };
                    if (o.Co != null) { k.W1 = o.Co.R; k.H1 = o.Co.C; k.Ei = o.Co.Ei; }
                    GioGom g = new GioGom { K = k, D = new DiemKl { Handle = o.Handle[0] + "#gio", X = x, Y = y }, Truc = o.Tim };
                    k.He = HeCuaMa(net.First(n => n.L.Lop == o.Lop).L.Ma);
                    if (k.He == "") choHe[g] = "";
                    lopGio[g] = o.Lop; haiNet.Add(g); if (o.Co != null) chuGio[g] = o.Co;
                    Gio.Add(g);
                }
                Net.RemoveAll(n => kq.Dung.Contains(n.N.Handle));
                if (kq.KyHieu > 0) CanhBao.Add("Đã bỏ " + So(kq.KyHieu) + " m ống gió mẫu nằm giữa hai dấu ngắt ống (bảng ký hiệu).");
                foreach (IGrouping<bool, OngNet> may in kq.KhongRo.GroupBy(o => o.ChuMay))
                    CanhBao.Add("Chưa đếm " + So(may.Sum(o => o.Dai)) + " m hai nét song song trên layer ống gió, vì " + (may.Key ? "giữa hai nét có chữ lưu lượng, cột áp hoặc công suất, giống khung thông số quạt: " : "cạnh nó không có chữ cỡ ống hoặc bề rộng không khớp chữ cỡ (cũng có thể là tường, hình chi tiết, sơ đồ): ")
                        + string.Join("; ", may.GroupBy(o => o.Lop).Select(x => x.Key + " " + So(x.Sum(o => o.Dai)) + " m, rộng " + string.Join(", ", x.Select(o => Math.Round(o.RongVe * 1000).ToString(CultureInfo.InvariantCulture)).Distinct().Take(6).ToArray()) + ", chỗ dài nhất tại " + So((x.First().Tim[0] + x.First().Tim[2]) / 2 / M) + "; " + So((x.First().Tim[1] + x.First().Tim[3]) / 2 / M)).ToArray())
                        + (may.Key ? ". Là ống thật thì đặt chữ cỡ ống vào giữa hai nét rồi bóc lại." : ". Là ống thật thì ghi chữ cỡ cạnh ống, hoặc gán layer đó ở thẻ Layer, rồi bóc lại."));
                if (kq.MotMep.Count > 0) CanhBao.Add("Ống gió chỉ thấy một mép, chưa đếm: " + string.Join("; ", kq.MotMep.Select(x => x.Key + " " + So(x.Value) + " m").ToArray()) + ".");
            }

            /// Hệ của ống máy tự nhận: chữ cạnh ống > tên layer > loại hồ sơ (KlOngGioNet.He). Ống điều hoà, gió tươi, thải không thuộc PCCC thì bỏ khỏi bảng, báo số mét.
            void PhanHe(List<ChuCoGio> chu)
            {
                if (choHe.Count == 0) return;
                Dictionary<GioGom, string> ten = choHe.Keys.Where(Gio.Contains).ToDictionary(g => g, g => lopGio[g]);
                HoSoGio hs = KlOngGioNet.HoSo(Chu.Select(c => Hoa(c.Chu)), Net.Select(n => n.L.Lop).Concat(ten.Values).Distinct().Select(MoiCach).ToList(), chu);
                HoSoGio hsHut = new HoSoGio { Hut = true, Bu = hs.Bu, Hoi = hs.Hoi, ThaiEi = hs.ThaiEi };
                Dictionary<string, double> ngoai = new Dictionary<string, double>(); HashSet<GioGom> bo = new HashSet<GioGom>();
                foreach (GioGom g in ten.Keys)
                {
                    ChuCoGio c; if (!chuGio.TryGetValue(g, out c) && !haiNet.Contains(g)) c = KlOngGioNet.TimChu(chu, g.Truc, g.K.W1 / 1000.0, CHU_CACH);
                    string he = KlOngGioNet.He(MoiCach(ten[g]), c, choHe[g] == "ONG_GIO_HK" ? hsHut : hs); // block khai sẵn là ống hút khói thì layer "thải" chung chung không đổi được
                    if (he == "") he = HeCuaMa(choHe[g]);
                    if (!KlOngGioNet.LaPccc(he)) { bo.Add(g); Cong(ngoai, "layer " + ten[g] + " (" + (he == "thai" ? "gió thải" : he == "tuoi" ? "gió tươi" : "điều hoà") + ")", Gio.Count(x => x == g) * (g.K.Kieu == KieuGio.Ong ? g.K.Dai : 0)); continue; }
                    g.K.He = he; ((KhoiGioDo)g.K).Ngo |= he != ""; // "" thì RaMon đã nhắc
                }
                Gio.RemoveAll(bo.Contains);
                foreach (GioGom g in ten.Keys.Where(g => haiNet.Contains(g) && !bo.Contains(g)))
                    foreach (LopLa l in Lop.Values.Where(l => l.Lop == lopGio[g] && l.Ma == "")) { l.Ma = g.K.He == "bu" ? "ONG_GIO_BK" : g.K.He == "tang_ap" ? "ONG_GIO_TA" : "ONG_GIO_HK"; l.GoiY.LyDo += (string.IsNullOrEmpty(l.GoiY.LyDo) ? "" : " · ") + "đang đếm ống gió vẽ hai nét"; }
                if (ngoai.Count > 0) CanhBao.Add("Không cộng " + So(ngoai.Values.Sum()) + " m ống gió không thuộc PCCC: " + string.Join("; ", ngoai.OrderByDescending(x => x.Value).Take(8).Select(x => x.Key + " " + So(x.Value) + " m").ToArray())
                    + ". Là ống hút khói, bù khí, tăng áp thì gán layer đó mã ONG_GIO_HK, ONG_GIO_BK, ONG_GIO_TA ở thẻ Layer.");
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
                List<ChuCoGio> chu = new List<ChuCoGio>();
                foreach (ChuKl t in Chu.Concat(ChuTrongBlock()))
                {
                    ChuCoGio x = new ChuCoGio { X = t.X, Y = t.Y, W = t.W, H = t.H }; string loai;
                    if (!Nd.CoGio(t.Chu, out x.R, out x.C, out x.Ei)) continue;
                    x.He = Nd.HeGio(t.Chu, out loai); if (loai == "ong") chu.Add(x);
                }
                if (Bc.Doan != null) // tên giống ống mà luật layer loại ra (LyDo): nói rõ, không bỏ im lặng
                    foreach (IGrouping<string, NetGom> x in NetLa.Where(n => n.L.GoiY.Loai == "" && n.L.GoiY.LyDo != "" && !n.L.DaGan).GroupBy(n => n.L.GoiY.LyDo))
                    {
                        List<IGrouping<string, NetGom>> lop = x.GroupBy(n => n.L.Lop).OrderByDescending(l => l.Sum(n => n.M.Sl)).ToList();
                        CanhBao.Add("Không cộng " + So(x.Sum(n => n.M.Sl)) + " m nét trên " + lop.Count + " layer, vì " + x.Key + ": " + string.Join("; ", lop.Take(8).Select(l => l.Key + " " + So(l.Sum(n => n.M.Sl)) + " m").ToArray()) + (lop.Count > 8 ? "; …" : "") + ". Là ống PCCC thì gán mã cho layer đó ở thẻ Layer rồi bóc lại.");
                    }
                OngHaiNet(chu); // tắt máy đoán thì chỉ ghép nét trên layer người dùng đã gán ống gió
                PhanHe(chu);
                List<GioGom> khoi = Gio.Distinct().Where(g => g.Nut == "" && g.K.Kieu == KieuGio.Ong && !haiNet.Contains(g)).ToList(); double chong = 0;
                for (int i = 0; i < khoi.Count; i++)
                    for (int j = i + 1; j < khoi.Count; j++)
                    {
                        if (khoi[i].K.W1 != khoi[j].K.W1 || khoi[i].K.He != khoi[j].K.He) continue;
                        double l = Math.Min(KlOngGioNet.ChongDau(khoi[i].Truc, khoi[j].Truc), khoi[j].K.Dai);
                        khoi[j].K.Dai -= l; chong += l;
                    }
                if (chong > 0) CanhBao.Add("Đã trừ " + So(chong) + " m ống gió là phần hai block ống cùng tim kéo chồng đầu nhau.");
                Dictionary<GioGom, int> ve = Gio.Distinct().Where(g => g.Nut == "" && g.K.Kieu == KieuGio.Ong).ToDictionary(g => g, g => g.K.W1); // bề rộng trên bản vẽ
                Dictionary<string, double> theoChu = new Dictionary<string, double>();
                List<GioGom> cho = Gio.Distinct().Where(g => g.K.Kieu != KieuGio.Mieng && g.K.Kieu != KieuGio.Quat).ToList(), thieu = new List<GioGom>();
                foreach (GioGom g in cho)
                {
                    CoGom c; ChuCoGio t;
                    if (g.Nut != "" && coNut.TryGetValue(g.Nut, out c)) { if (g.K.H1 == 0) Dat(g.K, c.C); if (g.K.W1 == 0) g.K.W1 = c.R; g.K.Ei = c.Ei; }
                    if (g.K.H1 > 0 && g.K.W1 > 0) continue;
                    if (ve.ContainsKey(g))
                    {
                        // Chữ khớp bề rộng, kể cả "300x600" vẽ rộng 600. Block phóng tỉ lệ hoặc để cỡ mặc định thì bề rộng vẽ không phải cỡ ống: theo chữ duy nhất dọc ống, rộng lẻ thì theo chữ gần nhất
                        t = g.K.W1 == 0 ? null : KlOngGioNet.TimChu(chu, g.Truc, g.K.W1 / 1000.0, CHU_CACH);
                        if (t == null && !haiNet.Contains(g))
                        {
                            List<ChuCoGio> gan = chu.Select(x => new { C = x, L = x.Cach(g.Truc) }).Where(x => x.L <= CHU_CACH).OrderBy(x => x.L).Select(x => x.C).ToList();
                            if (gan.Count > 0 && (g.K.W1 % 50 != 0 || g.K.W1 == 0 || gan.All(x => x.R == gan[0].R && x.C == gan[0].C)))
                            {
                                t = gan[0];
                                if (g.K.W1 > 0) { ((KhoiGioDo)g.K).Ngo = true; Cong(theoChu, "vẽ rộng " + g.K.W1 + ", chữ ghi " + t.R + "x" + t.C, g.K.Dai); }
                            }
                        }
                        if (t == null) thieu.Add(g); else { g.K.W1 = t.R; g.K.H1 = t.C; g.K.Ei = t.Ei; }
                        continue;
                    }
                    t = chu.Where(x => g.K.W1 == 0 || KlOngGioNet.Khop(x.R, g.K.W1 / 1000.0)).Select(x => new { C = x, L = x.Cach(g.Truc) }).Where(x => x.L <= CHU_CACH).OrderBy(x => x.L).Select(x => x.C).FirstOrDefault();
                    if (t == null) { thieu.Add(g); continue; }
                    if (g.K.W1 == 0) g.K.W1 = t.R;
                    if (g.K.H1 == 0) Dat(g.K, t.C);
                    g.K.Ei = t.Ei;
                }
                for (bool doi = true; doi; )
                {
                    doi = false;
                    foreach (GioGom g in thieu.Where(x => x.K.H1 == 0 || x.K.W1 == 0).ToList())
                    {
                        int rong, rongKe;
                        Func<GioGom, bool> cungVe = x => ve.TryGetValue(g, out rong) && ve.TryGetValue(x, out rongKe) && rong == rongKe;
                        GioGom ke = cho.FirstOrDefault(x => x.K.H1 > 0 && x.K.W1 > 0 && (g.K.W1 == 0 || cungVe(x) || new[] { x.K.W1, x.K.W2, x.K.W3, x.K.W4 }.Contains(g.K.W1)) && x.K.He == g.K.He
                            && Math.Min(Math.Min(KlLoaiTru.Cach(g.Truc[0], g.Truc[1], x.Truc), KlLoaiTru.Cach(g.Truc[2], g.Truc[3], x.Truc)), Math.Min(KlLoaiTru.Cach(x.Truc[0], x.Truc[1], g.Truc), KlLoaiTru.Cach(x.Truc[2], x.Truc[3], g.Truc))) <= 0.3);
                        if (ke == null) continue;
                        if (g.K.W1 == 0 || cungVe(ke)) g.K.W1 = ke.K.W1;
                        if (g.K.H1 == 0) Dat(g.K, ke.K.H1);
                        if (string.IsNullOrEmpty(g.K.Ei)) g.K.Ei = ke.K.Ei;
                        doi = true;
                    }
                }
                foreach (GioGom g in cho) g.K.ThieuCo = g.K.H1 == 0 || g.K.W1 == 0;
                if (gioTrong.Values.Sum() > 0) CanhBao.Add(So(gioTrong.Values.Sum()) + " m ống gió nằm trong block: " + string.Join("; ", gioTrong.OrderByDescending(x => x.Value).Take(8).Select(x => x.Key + " " + So(x.Value) + " m").ToArray()) + ". Block nào là hình dán, sơ đồ thì gán mã \"-\" ở thẻ Gán block để bỏ.");
                if (theoChu.Count > 0) CanhBao.Add(So(theoChu.Values.Sum()) + " m ống gió vẽ rộng khác chữ cỡ cạnh ống, đang lấy cỡ theo chữ: " + string.Join("; ", theoChu.OrderByDescending(x => x.Value).Take(8).Select(x => x.Key + ", " + So(x.Value) + " m").ToArray()) + ".");
            }
            /// Mọi phía cùng một chiều cao: cao phía vào và phía nhánh không ghi trên bản vẽ.
            static void Dat(KhoiGio k, int cao) { k.H1 = cao; if (k.W2 > 0) k.H2 = cao; if (k.W3 > 0) k.H3 = cao; if (k.W4 > 0) k.H4 = cao; }
        }
    }
}
