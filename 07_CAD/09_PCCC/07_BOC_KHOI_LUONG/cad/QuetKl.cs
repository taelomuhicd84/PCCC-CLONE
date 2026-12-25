// Bóc khối lượng: quét bản vẽ ra Mon, layer lạ, block lạ. Bộ đếm là Duyet của 05_THONG_KE/cad/BocKhoiLuong.cs, ở đây chỉ móc vào đó rồi thêm phần
// máy đoán, bảng ký hiệu, ống gió, DN và phụ kiện theo bộ quét thủy lực. Không vẽ, không hỏi. Thiết kế: ../THIET_KE.md.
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
        /// Chữ và số đối tượng trong định nghĩa block. VanTay: cùng tên block mà khác vân tay là block khác.
        class RuotBlock { public string VanTay = ""; public List<string> Chu = new List<string>(); public int So; public bool Tron, CoChu; } // Tron: có vòng tròn (kể cả trong block con); CoChu: có chữ hay thuộc tính

        static RuotBlock KL_Ruot(BlockReference br, BoiCanh bc)
        {
            ObjectId dn = br.IsDynamicBlock ? br.DynamicBlockTableRecord : br.BlockTableRecord;
            RuotBlock r;
            if (bc.Ruot.TryGetValue(dn, out r)) return r;
            bc.Ruot[dn] = r = new RuotBlock();
            foreach (ObjectId id in (BlockTableRecord)bc.Tr.GetObject(dn, OpenMode.ForRead))
            {
                string loai = id.ObjectClass.DxfName;
                if (loai == "ATTDEF" && ((AttributeDefinition)bc.Tr.GetObject(id, OpenMode.ForRead)).Tag.ToUpperInvariant() == TAG_MA) continue; // KL_Khoi thêm vào block của người dùng: không được làm đổi vân tay
                r.So++;
                if (loai == "CIRCLE") r.Tron = true;
                if (loai == "ATTDEF") r.CoChu = true;
                if (loai == "INSERT") { RuotBlock con = KL_Ruot((BlockReference)bc.Tr.GetObject(id, OpenMode.ForRead), bc); r.Tron |= con.Tron; r.CoChu |= con.CoChu; }
                if (loai != "TEXT" && loai != "MTEXT") continue;
                r.CoChu = true;
                DBObject o = bc.Tr.GetObject(id, OpenMode.ForRead);
                string s = (o is DBText ? ((DBText)o).TextString : o is MText ? ((MText)o).Text : "").Trim();
                if (s != "" && !r.Chu.Contains(s)) r.Chu.Add(s);
            }
            r.Chu.Sort(StringComparer.Ordinal);
            r.VanTay = string.Join("/", r.Chu.Where(s => s.Length <= 6).ToArray()) + "#" + r.So.ToString(CultureInfo.InvariantCulture);
            return r;
        }

        class NetGom { public NetKl N; public Mon M; public LopLa L; public NguonMa Nguon; public bool Ngoai; public string Cha = ""; public bool Dan { get { return Cha != "" && (M.Ma == "" || Nguon == NguonMa.MayDoan); } } } // Cha: block ngoài cùng chứa nét. Dan: nét của hình dán, không cộng (KL_BoTrongBlock). Ngoai: nét nằm thẳng trong Model, bộ quét thủy lực đọc được
        class KhoiGom { public DiemKl D; public Mon M, Kem, Cho; public BlockLa B; public double[] Chen; }       // M null = chưa biết mã; Kem: món thứ hai của ký hiệu đôi; Cho: món chờ KL_DauPhun xét; Chen: điểm chèn, m
        class GioGom { public DiemKl D; public KhoiGio K; public string Nut = ""; public double[] Truc; }        // Nut: hệ|đoạn của phép 13; Truc: hai đầu tim ống, m
        class CoGom { public int R, C; public string Ei = ""; public double X, Y; }

        /// Gom kết quả một lần quét. Handle của NetKl, DiemKl là khoá riêng từng cái: nét, ký hiệu nằm trong block lớn thì thêm "#n", để loại một cái không kéo cả block.
        class GomKl
        {
            public BoiCanh Bc; public BoDuLieu D; public NhanDangKl Nd; public double M; // M: hệ số ra mét
            public readonly List<NetGom> Net = new List<NetGom>();
            public readonly List<KhoiGom> Khoi = new List<KhoiGom>(), La = new List<KhoiGom>(); // La: ký hiệu tròn chưa biết mã, có thể là đầu phun
            public readonly List<NetKl> Ong = new List<NetKl>();          // nét ống đã chốt DN, cho KlDay.ThemOng
            public readonly HashSet<GoiY> ChuaHuong = new HashSet<GoiY>(); // từ điển ghi SPR_DAU_?: là đầu phun, chưa rõ hướng
            public readonly List<GioGom> Gio = new List<GioGom>();
            public readonly List<ChuKl> Chu = new List<ChuKl>();
            public readonly List<string> CanhBao = new List<string>();
            public readonly Dictionary<string, LopLa> Lop = new Dictionary<string, LopLa>(StringComparer.OrdinalIgnoreCase);
            public readonly Dictionary<string, BlockLa> Block = new Dictionary<string, BlockLa>(StringComparer.OrdinalIgnoreCase);
            readonly List<CoGom> co = new List<CoGom>();
            readonly Dictionary<string, CoGom> coNut = new Dictionary<string, CoGom>();
            readonly Dictionary<string, GoiY> goiKhoi = new Dictionary<string, GoiY>(StringComparer.OrdinalIgnoreCase);
            readonly Dictionary<ObjectId, double[]> khung = new Dictionary<ObjectId, double[]>();
            Dictionary<string, string> vaiTro;
            int dem;

            string Khoa(Entity e) { string h = Bc.Goc.Handle.ToString(); return e.ObjectId == Bc.Goc ? h : h + "#" + ++dem; }

            // ----- máy đoán -----

            public LopLa LopCua(Entity e)
            {
                LopLa l;
                string khoa = KhoaNet(e);
                if (Lop.TryGetValue(khoa, out l)) return l;
                Lop[khoa] = l = new LopLa { Lop = e.Layer, Mau = e.ColorIndex, KieuNet = e.Linetype };
                // layer phụ của plugin (vùng, dấu soát, sơ đồ, kiến trúc) không phải ống, dây
                if (l.Lop.StartsWith(TIEN_TO_LAYER, StringComparison.OrdinalIgnoreCase) && !new[] { "ONG", "DAY", "CAP" }.Any(t => l.Lop.Substring(TIEN_TO_LAYER.Length).StartsWith(t, StringComparison.OrdinalIgnoreCase))) { l.GoiY.Loai = "bo"; return l; }
                LayerTableRecord lr = (LayerTableRecord)Bc.Tr.GetObject(e.LayerId, OpenMode.ForRead);
                l.GoiY = Nd.Lop(l.Lop, l.Mau == 256 ? lr.Color.ColorIndex : l.Mau, l.KieuNet.Equals("ByLayer", StringComparison.OrdinalIgnoreCase)
                    ? ((LinetypeTableRecord)Bc.Tr.GetObject(lr.LinetypeObjectId, OpenMode.ForRead)).Name : l.KieuNet) ?? new GoiY();
                return l;
            }

            GoiY GoiKhoi(string ten, string trangThai, RuotBlock r)
            {
                GoiY g; string khoa = ten + "|" + trangThai + "|" + r.VanTay;
                if (!goiKhoi.TryGetValue(khoa, out g)) 
                {
                    goiKhoi[khoa] = g = Nd.Block(ten, trangThai, r.Chu, r.So) ?? new GoiY();
                    if (g.Ma == "SPR_DAU_?")
                    {
                        string s = ChuVn.BoDau(ten + " " + trangThai).ToUpperInvariant();
                        g.Ma = RE_DAU_LEN.IsMatch(s) ? DAU_LEN : DAU_XUONG;
                        if (g.Chac >= 0.7) g.Chac = GoiY.NGUONG; // 0,7: chắc là đầu phun, chỉ thiếu hướng
                        if (g.Ma == DAU_XUONG && !RE_DAU_XUONG.IsMatch(s)) ChuaHuong.Add(g); // chốt ở KL_DauPhun, sau khi đọc hết chữ
                    }
                }
                return g;
            }

            public string Doan(Entity e)
            {
                BlockReference br = e as BlockReference;
                string ten = br == null ? "" : TenBlock(br, Bc.Tr);
                if (ten.StartsWith("*", StringComparison.Ordinal)) return null;
                GoiY g = br != null ? GoiKhoi(ten, ChungLoai(br) ?? "", KL_Ruot(br, Bc)) : LopCua(e).GoiY;
                VatTuKl v = g.Ma == "" || g.Chac < GoiY.NGUONG ? null : D.Tim(g.Ma);
                return v != null && v.Loai == (br != null ? "block" : "tuyen") ? v.Ma : null;
            }

            // ----- nhận món từ Duyet -----

            static void ThemHandle(List<string> ds, string h) { if (ds.Count == 0 || ds.Count < 5000 && ds[ds.Count - 1] != h) ds.Add(h); }

            public void Nhan(Mon mo, Entity e, Matrix3d tf, NguonMa nguon)
            {
                BlockReference br = e as BlockReference;
                if (br != null) { NhanKhoi(mo, br, tf, nguon); return; }
                LopLa l = LopCua(e);
                if (nguon == NguonMa.MayDoan && l.GoiY.Chac >= 1) { mo.Ngo = false; mo.Nguon = "layer " + l.Lop + " (tên theo bộ layer mẫu)"; }
                l.SoNet++; l.Met += mo.Sl; ThemHandle(l.Handle, mo.Handle);
                if (nguon != NguonMa.Khong && nguon != NguonMa.MayDoan && (mo.Ma != "" || nguon == NguonMa.GanTay)) l.DaGan = true;
                string ma = mo.Ma;
                if (ma == "" && nguon == NguonMa.GanTay && !D.GanLop.TryGetValue(l.Khoa, out ma)) ma = D.GanLop[l.Lop]; // gán vào mã không phải tuyến (ống gió)
                if (ma != "") l.Ma = ma == BoDuLieu.BO_QUA ? "" : ma;
                if (mo.Ma == "" && (l.DaGan || l.GoiY.Loai != "ong" && l.GoiY.Loai != "day" && l.GoiY.Loai != "ong_gio")) return;
                Net.Add(new NetGom { M = mo, L = l, Nguon = nguon, Ngoai = e.ObjectId == Bc.Goc, Cha = e.ObjectId == Bc.Goc ? "" : TenBlock((BlockReference)Bc.Tr.GetObject(Bc.Goc, OpenMode.ForRead), Bc.Tr),
                    N = new NetKl { Ma = mo.Ma, Handle = Khoa(e), Khu = mo.Khu, Lop = l.Lop, Dai = mo.Sl, P = Dinh((Curve)e, tf) } });
            }

            double[] Dinh(Curve c, Matrix3d tf)
            {
                List<Point3d> p = new List<Point3d>();
                if (c is Line) { p.Add(c.StartPoint); p.Add(c.EndPoint); }
                else if (c is Arc) { p.Add(c.StartPoint); p.Add(c.GetPointAtParameter((c.StartParam + c.EndParam) / 2)); p.Add(c.EndPoint); }
                else
                    try { for (int i = 0; i <= (int)Math.Round(c.EndParam); i++) p.Add(c.GetPointAtParameter(i)); }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { p.Clear(); p.Add(c.StartPoint); p.Add(c.EndPoint); } // có đỉnh trùng nhau
                return p.Select(x => x.TransformBy(tf)).SelectMany(x => new[] { x.X * M, x.Y * M }).ToArray();
            }

            void NhanKhoi(Mon mo, BlockReference br, Matrix3d tf, NguonMa nguon)
            {
                string ten = TenBlock(br, Bc.Tr);
                if (mo.Ma == "" && ten.StartsWith("*", StringComparison.Ordinal)) return;
                RuotBlock r = KL_Ruot(br, Bc);
                BlockLa b; string khoa = ten + "|" + mo.QuyCach + "|" + r.VanTay;
                if (!Block.TryGetValue(khoa, out b))
                {
                    Block[khoa] = b = new BlockLa { Ten = ten, TrangThai = mo.QuyCach, VanTay = r.VanTay, Chu = r.Chu, GoiY = GoiKhoi(ten, mo.QuyCach, r) };
                    if (nguon == NguonMa.MayDoan || nguon == NguonMa.Khong)
                    {
                        string cu = D.GanBlock.Keys.FirstOrDefault(k => k.StartsWith(b.Khoa + "|", StringComparison.OrdinalIgnoreCase));
                        if (cu != null) CanhBao.Add("Block " + ten + " bạn đã gán " + D.GanBlock[cu] + ", nhưng nét trong block ở bản vẽ này khác lúc gán nên chưa áp: xem ở thẻ Gán block rồi gán lại.");
                    }
                }
                b.So += (int)mo.Sl; ThemHandle(b.Handle, mo.Handle);
                if (mo.Ma != "" && mo.Ma != BoDuLieu.BO_QUA) b.Ma = mo.Ma;
                b.DaGan = nguon != NguonMa.MayDoan && nguon != NguonMa.Khong;
                if (mo.Ma == BoDuLieu.BO_QUA) return;
                bool dau = b.GoiY.Ma.StartsWith("SPR_DAU_", StringComparison.Ordinal);
                if (mo.Ma == "" && !b.DaGan && (dau || b.GoiY.Loai != "thiet_bi" && b.GoiY.Loai != "bo" && r.Tron && !r.CoChu && !RE_KHONG_DAU.IsMatch(ChuVn.BoDau(ten).ToUpperInvariant()) && Vuong(br)))
                {
                    Point3d p = br.Position.TransformBy(tf);
                    KhoiGom k = new KhoiGom { Cho = mo, B = b, D = Diem(br, tf, "", mo.QuyCach == "" ? ten : ten + "|" + mo.QuyCach), Chen = new[] { p.X * M, p.Y * M } };
                    La.Add(k); if (dau) Khoi.Add(k);
                    return;
                }
                if (mo.Ma == "" && b.GoiY.Loai != "thiet_bi") return;
                Mon kem = null;
                if (b.GoiY.Kem != "" && mo.Ma == b.GoiY.Ma && nguon != NguonMa.MaVt) kem = new Mon { Ma = b.GoiY.Kem, Sl = mo.Sl, X = mo.X, Y = mo.Y, Khu = mo.Khu, Handle = mo.Handle, Cach = mo.Cach, Ngo = mo.Ngo, Nguon = mo.Nguon + ", ký hiệu đôi" };
                Khoi.Add(new KhoiGom { M = mo.Ma == "" ? null : mo, Kem = kem, B = b, D = Diem(br, tf, mo.Ma, ten) });
            }

            /// Khung nhìn thấy của block theo WCS, mét: {tâm x, y, rộng, cao}.
            DiemKl Diem(BlockReference br, Matrix3d tf, string ma, string ten)
            {
                Point3d p = br.Position.TransformBy(tf);
                DiemKl d = new DiemKl { Ma = ma, Handle = Khoa(br), Khu = TenKhu(Bc, p), Ten = ten, X = p.X * M, Y = p.Y * M };
                double[] k = Khung(br);
                if (k == null) return d;
                Matrix3d t = tf * br.BlockTransform;
                List<Point3d> g = new[] { new Point3d(k[0], k[1], 0), new Point3d(k[2], k[1], 0), new Point3d(k[2], k[3], 0), new Point3d(k[0], k[3], 0) }.Select(x => x.TransformBy(t)).ToList();
                double x0 = g.Min(x => x.X), x1 = g.Max(x => x.X), y0 = g.Min(x => x.Y), y1 = g.Max(x => x.Y);
                d.X = (x0 + x1) / 2 * M; d.Y = (y0 + y1) / 2 * M; d.W = (x1 - x0) * M; d.H = (y1 - y0) * M;
                return d;
            }
            double[] Khung(BlockReference br)
            {
                double[] k;
                if (!khung.TryGetValue(br.BlockTableRecord, out k)) khung[br.BlockTableRecord] = k = TT_HkKhung(Bc.Tr, br.BlockTableRecord);
                return k;
            }

            /// Khung gần vuông như ký hiệu đầu phun; van, mũi tên thì dài.
            bool Vuong(BlockReference br) { double[] k = Khung(br); return k != null && k[2] - k[0] >= 0.8 * (k[3] - k[1]) && k[3] - k[1] >= 0.8 * (k[2] - k[0]); }

            // ----- vòng tròn vẽ rời, hay nằm trong một hình dán (trang PDF nhập vào rồi vẽ ống đè lên) -----

            const int SO_TRON_MAX = 20000;
            readonly Dictionary<ObjectId, List<KeyValuePair<string, double[]>>> tronTrong = new Dictionary<ObjectId, List<KeyValuePair<string, double[]>>>();
            /// Vòng tròn của một định nghĩa block, kể cả block con: layer → {x, y, bán kính} theo toạ độ định nghĩa.
            List<KeyValuePair<string, double[]>> TronTrong(ObjectId btr, int sau)
            {
                List<KeyValuePair<string, double[]>> kq;
                if (tronTrong.TryGetValue(btr, out kq)) return kq;
                tronTrong[btr] = kq = new List<KeyValuePair<string, double[]>>();
                BlockTableRecord b = (BlockTableRecord)Bc.Tr.GetObject(btr, OpenMode.ForRead);
                if (b.IsFromExternalReference || b.IsDependent) return kq;
                foreach (ObjectId id in b)
                {
                    string loai = id.ObjectClass.DxfName;
                    if (kq.Count > SO_TRON_MAX) break;
                    if (loai != "CIRCLE" && (loai != "INSERT" || sau >= SAU_TOI_DA)) continue;
                    Entity e = (Entity)Bc.Tr.GetObject(id, OpenMode.ForRead);
                    if (!e.Visible || Bc.Bo != null && Bc.Bo.Contains(e.LayerId)) continue;
                    Circle c = e as Circle; BlockReference br = e as BlockReference;
                    if (c != null) kq.Add(new KeyValuePair<string, double[]>(c.Layer, new[] { c.Center.X, c.Center.Y, c.Radius }));
                    else if (br != null) kq.AddRange(DoiTron(TronTrong(br.BlockTableRecord, sau + 1), br));
                }
                return kq;
            }
            static IEnumerable<KeyValuePair<string, double[]>> DoiTron(List<KeyValuePair<string, double[]>> ds, BlockReference br)
            {
                if (ds.Count == 0) return ds;
                Matrix3d t = br.BlockTransform; double f = Math.Abs(t.GetScale());
                return ds.Select(c => { Point3d p = new Point3d(c.Value[0], c.Value[1], 0).TransformBy(t); return new KeyValuePair<string, double[]>(c.Key, new[] { p.X, p.Y, c.Value[2] * f }); });
            }
            /// Ten của DiemKl: layer và bán kính, để KlLoaiTru.DauTrenOng gom nhóm.
            public readonly List<DiemKl> Tron = new List<DiemKl>();
            public void ThemTron(Entity e)
            {
                Circle c = e as Circle; BlockReference br = e as BlockReference;
                if (c == null && (br == null || br is Table) || !e.Visible || Bc.Bo != null && Bc.Bo.Contains(e.LayerId)) return;
                IEnumerable<KeyValuePair<string, double[]>> ds = c != null ? new[] { new KeyValuePair<string, double[]>(c.Layer, new[] { c.Center.X, c.Center.Y, c.Radius }) } : DoiTron(TronTrong(br.BlockTableRecord, 1), br);
                foreach (IGrouping<string, KeyValuePair<string, double[]>> g in ds.GroupBy(x => "vòng tròn R" + Math.Round(x.Value[2] * M * 1000).ToString(CultureInfo.InvariantCulture) + " layer " + x.Key))
                {
                    if (br != null && g.Count() < 8) continue; // ký hiệu lẻ có vòng tròn: xét theo block
                    foreach (double[] v in g.Select(x => x.Value)) Tron.Add(new DiemKl { Ten = g.Key, Handle = e.Handle + "#" + ++dem, Khu = TenKhu(Bc, new Point3d(v[0], v[1], 0)), X = v[0] * M, Y = v[1] * M, W = 2 * v[2] * M, H = 2 * v[2] * M });
                }
            }

            // ----- chữ -----

            public void ThemChu(Entity e)
            {
                if (!(e is DBText || e is MText || e is MLeader) || !e.Visible || Bc.Bo != null && Bc.Bo.Contains(e.LayerId)) return;
                string s = "";
                Point3d p = Point3d.Origin;
                if (e is DBText) { s = ((DBText)e).TextString; p = ((DBText)e).Position; }
                else if (e is MText) { s = ((MText)e).Text; p = ((MText)e).Location; }
                else if (((MLeader)e).ContentType == ContentType.MTextContent) using (MText t = ((MLeader)e).MText) { s = t.Text; p = t.Location; }
                if (string.IsNullOrWhiteSpace(s)) return;
                ChuKl c = new ChuKl { Chu = s.Trim(), X = p.X * M, Y = p.Y * M };
                if (!(e is MLeader)) // khung của MLeader gồm cả mũi chỉ
                    try { Extents3d x = e.GeometricExtents; c.X = (x.MinPoint.X + x.MaxPoint.X) / 2 * M; c.Y = (x.MinPoint.Y + x.MaxPoint.Y) / 2 * M; c.W = (x.MaxPoint.X - x.MinPoint.X) * M; c.H = (x.MaxPoint.Y - x.MinPoint.Y) * M; }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ rỗng khung: còn điểm chèn
                CoGom g = new CoGom { X = c.X, Y = c.Y };
                if (!Nd.CoGio(c.Chu, out g.R, out g.C, out g.Ei)) { Chu.Add(c); return; }
                Dictionary<string, string> xd = TT_DocXData(e);
                if (xd.ContainsKey("hkphu")) { coNut[TT_HkXd(xd, "hkphu") + "|" + TT_HkXd(xd, "nut")] = g; return; }
                Chu.Add(c);
                string loai; Nd.HeGio(c.Chu, out loai);
                if (loai == "ong") co.Add(g); // nhãn miệng gió, van cũng có cỡ nhưng không phải cỡ ống
            }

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

        /// Quét ids (đối tượng trong Model) ra phiên bóc: món, dòng, layer lạ, block lạ, cảnh báo. Không ghi gì vào bản vẽ (trừ INSUNITS khi KiemDonVi thấy sai).
        static PhienKl KL_Quet(Document doc, IEnumerable<ObjectId> ids, List<Khu> khu, TuyChonKl tc)
        {
            KiemDonVi(doc);
            Database db = doc.Database;
            BoDuLieu d = KL_DuLieu();
            PhienKl p = new PhienKl { BanVe = Path.GetFileName(doc.Name), DuongDan = doc.Name, DuAn = Path.GetFileNameWithoutExtension(doc.Name), Luc = DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                DonVi = TenDonVi(db), HeSoMet = HeSoMet(db), TuyChon = tc, Khu = khu.Select(k => new KhuKl { Ten = k.Ten, Handle = k.Handle }).ToList() };
            double m = p.HeSoMet;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), Khu = khu, HeSo = m, Kq = new KetQua() };
                GomKl g = new GomKl { Bc = bc, D = d, Nd = new NhanDangKl(d), M = m };
                bc.NhanMon = g.Nhan; bc.OngGio = g.OngGio;
                if (tc.MayDoan) bc.Doan = g.Doan;
                if (!tc.KeLayerTat)
                    bc.Bo = new HashSet<ObjectId>(((LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead)).Cast<ObjectId>().Where(id => { LayerTableRecord l = (LayerTableRecord)tr.GetObject(id, OpenMode.ForRead); return l.IsOff || l.IsFrozen; }));
                int dem = 0; List<string> hong = new List<string>();
                foreach (ObjectId id in ids)
                {
                    if (++dem % 200 == 0) KiemEsc();
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e == null) continue;
                    try { Duyet(e, Matrix3d.Identity, 0, 1, bc); g.ThemChu(e); if (tc.MayDoan) g.ThemTron(e); }
                    catch (Autodesk.AutoCAD.Runtime.Exception ex) { hong.Add(id.Handle + " " + ex.Message); } // một đối tượng hỏng không được làm hỏng cả lượt bóc
                }
                List<string> cb = g.CanhBao;
                if (hong.Count > 0) cb.Add("AutoCAD không đọc được " + hong.Count + " đối tượng, phần khối lượng của chúng chưa đủ (" + KL_Ke(hong) + "): chạy AUDIT rồi bóc lại.");
                if (tc.MayDoan) KL_DauPhun(g, tc);
                if (tc.BoBangKyHieu) KL_BoKyHieu(g);
                g.DienCo();

                foreach (KhoiGom k in g.Khoi) { if (k.M != null) p.Mon.Add(k.M); if (k.Kem != null) p.Mon.Add(k.Kem); }
                foreach (Mon x in KlOngGio.RaMon(g.Gio.Select(x => x.K), d, cb)) { x.X /= m; x.Y /= m; p.Mon.Add(x); }
                KL_BoTrongBlock(g);
                if (tc.BoBangKyHieu) KL_BoLap(g, tc);
                KL_TheoDn(db, tr, g, p.Mon, tc);
                KL_BaoBo(g, tc);

                p.Lop = g.Lop.Values.Where(l => l.SoNet > 0 && (l.DaGan || l.GoiY.Loai != "bo")).OrderByDescending(l => l.DaGan || l.Ma != "").ThenByDescending(l => l.GoiY.Loai == "ong" || l.GoiY.Loai == "day" || l.GoiY.Loai == "ong_gio").ThenByDescending(l => l.Met).ToList();
                p.Block = g.Block.Values.Where(b => b.So > 0).OrderByDescending(b => b.Ma != "").ThenByDescending(b => b.GoiY.Chac).ThenByDescending(b => b.So).ToList();
                klNet = g.Net.Where(n => n.M.Ma != "").Select(n => n.N).ToList(); klTb = g.Khoi.Where(k => k.M != null).Select(k => k.D).ToList();
                klOng = g.Ong;
                p.CanhBao.AddRange(cb);
                tr.Commit();
            }
            List<ThemKl> them = new List<ThemKl>();
            if (tc.CongThem) { them.AddRange(KlDay.Them(klNet, klTb, p.Khu, d, tc, p.CanhBao)); them.AddRange(KlDay.ThemOng(klOng, klTb, p.Khu, d, tc, p.CanhBao)); }
            p.Dong = KlTinh.Gop(p.Mon, them, p.Khu, d, tc, p.CanhBao);
            return p;
        }

        const string DAU_XUONG = "SPR_DAU_DOWN", DAU_LEN = "SPR_DAU_UP";
        static readonly Regex RE_DAU_LEN = new Regex(@"(HUONG|QUAY)\s+LEN|UPRIGHT"), RE_DAU_XUONG = new Regex(@"(HUONG|QUAY)\s+XUONG|PEND[AE]NT"), RE_KHONG_DAU = new Regex(@"PUMP|BOM\b|VALVE|\bVAN\b|GAUGE|SWITCH|STRAINER"), RE_LA_DAU = new Regex(@"PHUN|SPR?IN|\bK\s*=|UPRIGHT|PEND[AE]NT");

        /// Đầu phun chưa ai gán: ký hiệu tròn không chữ, hay vòng tròn rời, nằm đều trên ống (KlLoaiTru.DauTrenOng). Hướng theo chữ trong bản vẽ; không có, hoặc có cả hai, thì hướng xuống và nhắc.
        static void KL_DauPhun(GomKl g, TuyChonKl tc)
        {
            List<NetKl> ong = g.Net.Where(n => KL_LaOng(n, tc) && !n.Dan).Select(n => n.N).ToList();
            HashSet<string> nhan = KlLoaiTru.DauTrenOng(g.La.Select(k => k.D).ToList(), ong, g.Chu);
            List<KhoiGom> la = g.La.Where(k => nhan.Contains(k.D.Handle)).ToList();
            HashSet<string> ten = new HashSet<string>(la.Select(k => k.D.Ten), StringComparer.OrdinalIgnoreCase);
            // tâm khung lệch khỏi ống mà điểm chèn nằm trên ống
            nhan = KlLoaiTru.DauTrenOng(g.La.Where(k => !ten.Contains(k.D.Ten)).Select(k => new DiemKl { Ten = k.D.Ten, Handle = k.D.Handle, X = k.Chen[0], Y = k.Chen[1], W = k.D.W, H = k.D.H }).ToList(), ong, g.Chu);
            la.AddRange(g.La.Where(k => nhan.Contains(k.D.Handle))); ten.UnionWith(la.Select(k => k.D.Ten));

            HashSet<KhoiGom> giu = new HashSet<KhoiGom>(la);
            foreach (KhoiGom k in g.La.Where(k => ten.Contains(k.D.Ten) && !giu.Contains(k))) { k.B.So -= (int)k.Cho.Sl; g.Bc.Kq.Trung++; g.Khoi.Remove(k); }
            List<KhoiGom> chuaRo = g.Khoi.Where(k => k.M != null && g.ChuaHuong.Contains(k.B.GoiY)).ToList();
            foreach (KhoiGom k in la)
            {
                bool daCo = k.B.GoiY.Ma != ""; // từ điển biết là đầu phun nhưng chưa chắc: vị trí xác nhận, hướng theo từ điển
                k.M = k.Cho; k.M.Ma = k.D.Ma = daCo ? k.B.GoiY.Ma : DAU_XUONG; k.M.Ngo = true; k.M.Nguon = "block " + k.B.Ten + " (máy đoán: ký hiệu nằm trên ống)";
                if (!g.Khoi.Contains(k)) g.Khoi.Add(k);
                if (!daCo || g.ChuaHuong.Contains(k.B.GoiY)) chuaRo.Add(k);
            }
            // vòng tròn rời: bỏ cái trùng chỗ ký hiệu đã đếm (vòng tròn của chính block đó)
            List<DiemKl> dem = g.Khoi.Where(k => k.M != null).Select(k => k.D).ToList();
            nhan = KlLoaiTru.DauTrenOng(g.Tron, ong, g.Chu);
            List<DiemKl> tron = g.Tron.Where(t => nhan.Contains(t.Handle) && !dem.Any(k => Math.Abs(k.X - t.X) <= t.W / 2 && Math.Abs(k.Y - t.Y) <= t.H / 2)).ToList();
            foreach (IGrouping<string, DiemKl> x in tron.GroupBy(t => t.Ten))
            {
                // coi như một block tên "vòng tròn R…" để gán, bỏ được ở thẻ Gán block
                BlockLa b = g.Block[x.Key] = new BlockLa { Ten = x.Key, So = x.Count(), GoiY = new GoiY(), Handle = x.Select(t => t.Handle.Split('#')[0]).Distinct().Take(5000).ToList() };
                string gan; b.DaGan = g.D.GanBlock.TryGetValue(b.Khoa, out gan);
                if (gan == BoDuLieu.BO_QUA) continue;
                b.Ma = gan ?? DAU_XUONG;
                foreach (DiemKl t in x)
                {
                    t.Ma = b.Ma;
                    KhoiGom k = new KhoiGom { D = t, B = b, M = new Mon { Ma = t.Ma, Sl = 1, X = t.X / g.M, Y = t.Y / g.M, Khu = t.Khu, Handle = t.Handle.Split('#')[0], Cach = CachKl.Dem, Ngo = !b.DaGan, Nguon = x.Key + (b.DaGan ? " (gán tay)" : " (máy đoán: ký hiệu nằm trên ống)") } };
                    g.Khoi.Add(k); if (!b.DaGan) chuaRo.Add(k);
                }
            }
            if (tron.Count > 0) g.CanhBao.Add("Thấy " + tron.Count + " vòng tròn vẽ rời nằm trên ống, coi là đầu phun (" + KL_Ke(tron.Select(t => t.Ten)) + "). Không phải thì gán \"-\" ở thẻ Gán block.");
            if (chuaRo.Count == 0) return;

            List<string> chu = g.Chu.Select(c => c.Chu).Concat(g.Bc.Ruot.Values.SelectMany(r => r.Chu)).Select(s => ChuVn.BoDau(s).ToUpperInvariant()).Where(s => RE_LA_DAU.IsMatch(s)).ToList();
            bool len = chu.Any(s => RE_DAU_LEN.IsMatch(s)), xuong = chu.Any(s => RE_DAU_XUONG.IsMatch(s));
            string ma = len && !xuong ? DAU_LEN : DAU_XUONG;
            foreach (KhoiGom k in chuaRo) k.M.Ma = k.D.Ma = ma;
            foreach (IGrouping<BlockLa, KhoiGom> x in la.Concat(chuaRo).Distinct().GroupBy(k => k.B))
            {
                x.Key.Ma = x.First().M.Ma;
                x.Key.GoiY = new GoiY { Ma = x.Key.Ma, Chac = Math.Max(GoiY.NGUONG, x.Key.GoiY.Chac), Loai = "thiet_bi", LyDo = giu.Contains(x.First()) ? "ký hiệu tròn nằm đều trên ống" : x.Key.GoiY.LyDo };
            }
            if (len == xuong) g.CanhBao.Add(chuaRo.Sum(k => k.M.Sl) + " đầu phun (" + KL_Ke(chuaRo.Select(k => k.B.Ten)) + ") " + (len ? "chưa rõ hướng vì bản vẽ ghi cả hướng lên lẫn hướng xuống" : "chưa rõ hướng vì bản vẽ không ghi") + ": đang lấy hướng xuống. Là hướng lên thì gán SPR_DAU_UP ở thẻ Gán block.");
        }

        static bool KL_LaOng(NetGom n, TuyChonKl tc) { return n.M.Ma.StartsWith("ONG_DN", StringComparison.Ordinal) || n.M.Ma == "" && tc.MayDoan && n.L.GoiY.Loai == "ong"; }

        /// Nét ống trùng khít, mảnh ống chép ra chỗ khác (KlLoaiTru.NetLap).
        static void KL_BoLap(GomKl g, TuyChonKl tc)
        {
            HashSet<string> trung = new HashSet<string>(), roi = new HashSet<string>();
            KlLoaiTru.NetLap(g.Net.Where(n => KL_LaOng(n, tc)).Select(n => n.N).ToList(), trung, roi);
            foreach (HashSet<string> bo in new[] { trung, roi })
            {
                List<NetGom> ds = g.Net.Where(n => bo.Contains(n.N.Handle)).ToList();
                if (ds.Count == 0) continue;
                foreach (NetGom n in ds) { n.L.SoNet--; n.L.Met -= n.M.Sl; }
                g.Net.RemoveAll(n => bo.Contains(n.N.Handle));
                g.CanhBao.Add("Đã bỏ " + ds.Count + " nét ống dài " + So(ds.Sum(n => n.M.Sl)) + " m " + (bo == trung ? "trùng khít nét khác" : "chép y hệt từ chỗ khác mà không nối với ống nào, như bản nháp") + " (" + KL_Ke(ds.Select(n => n.L.Lop)) + "). Đếm cả chúng: tắt ô Bỏ bảng ký hiệu rồi bóc lại.");
            }
        }

        /// Bỏ ký hiệu trong bảng ký hiệu, dải nét mẫu layer; số đã bỏ vào cảnh báo.
        static void KL_BoKyHieu(GomKl g)
        {
            HashSet<string> bo = KlLoaiTru.BangKyHieu(g.Khoi.Select(k => k.D).Concat(g.Gio.Select(x => x.D).Distinct()).ToList(), g.Chu, g.Nd);
            List<KhoiGom> kh = g.Khoi.Where(k => bo.Contains(k.D.Handle)).ToList();
            int gio = g.Gio.RemoveAll(x => bo.Contains(x.D.Handle));
            foreach (KhoiGom k in kh) k.B.So -= k.M == null ? 1 : (int)k.M.Sl;
            g.Khoi.RemoveAll(k => bo.Contains(k.D.Handle));
            List<KhoiGom> dem = kh.Where(k => k.M != null).ToList();
            if (dem.Count + gio > 0)
                g.CanhBao.Add("Đã bỏ " + (dem.Sum(k => k.M.Sl) + gio) + " ký hiệu nằm trong bảng ký hiệu (" + string.Join(", ", dem.GroupBy(k => k.M.Ma).Select(x => x.Key + " " + x.Sum(k => k.M.Sl)).Concat(gio > 0 ? new[] { "ống gió, van, miệng gió " + gio } : new string[0]).ToArray())
                    + "). Đếm cả chúng: tắt ô Bỏ bảng ký hiệu rồi bóc lại.");

            HashSet<string> mau = KlLoaiTru.NetMauLayer(g.Net.Select(n => n.N).ToList());
            List<NetGom> nm = g.Net.Where(n => mau.Contains(n.N.Handle)).ToList();
            foreach (NetGom n in nm) { n.L.SoNet--; n.L.Met -= n.M.Sl; }
            g.Net.RemoveAll(n => mau.Contains(n.N.Handle));
            if (nm.Count > 0) g.CanhBao.Add("Đã bỏ " + nm.Count + " nét mẫu layer dài " + So(nm.Sum(n => n.M.Sl)) + " m (" + KL_Ke(nm.Select(n => n.L.Lop)) + ").");
        }

        /// Nét trong block mà mã do máy đoán: thường là sơ đồ, bản mẫu, trang in dán vào (một bản vẽ thật ra thừa 10 km ống vì vậy) nên không cộng; người dùng gán layer thì cộng.
        static void KL_BoTrongBlock(GomKl g)
        {
            List<NetGom> bo = g.Net.Where(n => n.Dan).ToList();
            if (bo.Count == 0) return;
            g.Net.RemoveAll(bo.Contains);
            g.CanhBao.Add("Chưa cộng " + So(bo.Sum(n => n.M.Sl)) + " m nét giống ống, dây nằm trong block, vì thường là sơ đồ hoặc hình dán: " + KL_TheoCha(bo) + ". Là tuyến thật thì gán layer của nó ở thẻ Layer.");
        }
        static string KL_TheoCha(List<NetGom> ds)
        {
            List<IGrouping<string, NetGom>> cha = ds.GroupBy(n => n.Cha).OrderByDescending(x => x.Sum(n => n.M.Sl)).ToList();
            return string.Join("; ", cha.Take(8).Select(x => x.Key + " " + So(x.Sum(n => n.M.Sl)) + " m").ToArray()) + (cha.Count > 8 ? "; và " + (cha.Count - 8) + " block khác" : "");
        }

        static string KL_Ke(IEnumerable<string> ten) { List<string> t = ten.Distinct(StringComparer.OrdinalIgnoreCase).ToList(); return string.Join(", ", t.Take(8).ToArray()) + (t.Count > 8 ? " và " + (t.Count - 8) + " tên khác" : ""); }

        /// Mét ống lấy từ nét, DN lấy từ bộ quét thủy lực (XData > chữ DN cạnh ống > layer); layer người dùng gán tay thì giữ mã gán. Rồi đếm phụ kiện trên đồ thị ống.
        static void KL_TheoDn(Database db, Transaction tr, GomKl g, List<Mon> mon, TuyChonKl tc)
        {
            Func<NetGom, bool> laOng = n => KL_LaOng(n, tc);
            Dictionary<string, Dictionary<int, double>> dn = new Dictionary<string, Dictionary<int, double>>();
            MangOng mang = null;
            if (g.Net.Any(laOng))
                try
                {
                    // layer đã biết là ống hay là dây thì nói cho bộ quét, khỏi đoán lại
                    Dictionary<string, string> nhan = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (LopLa l in g.Lop.Values.Where(x => x.DaGan || x.Ma != "")) nhan["L:" + l.Lop] = "khong";
                    foreach (NetGom n in g.Net.Where(laOng)) nhan["L:" + n.L.Lop] = "ong";
                    DuLieuQuet dq = TT_QuetMangOng(db, tr, new List<TangQuet> { new TangQuet { Ten = "Bản vẽ" } }, g.M, nhan);
                    Dictionary<string, NetGom> net = g.Net.Where(n => n.Ngoai && n.M.Ma.StartsWith("ONG_DN", StringComparison.Ordinal)).ToDictionary(n => n.M.Handle);
                    foreach (DoanTho o in dq.Doan)
                    {
                        NetGom n; int co;
                        if (!net.TryGetValue(o.Khoa.Split('#')[0], out n) || !int.TryParse(n.M.Ma.Substring(6), out co)) continue;
                        if (n.Nguon == NguonMa.GanTay) { o.DnGoc = o.Dn; o.NguonDnGoc = o.NguonDn; o.Dn = co; o.NguonDn = "nhap"; } // như số sửa tay ở thẻ Đoạn ống
                        else if (o.Dn == 0) { o.Dn = co; o.NguonDn = "layer"; }
                    }
                    mang = DungDoThi.Dung(dq, DauVaoMang.MacDinhQuet());
                    // các câu khác của bộ quét chỉ dùng cho tính thủy lực (K, nguồn cấp, đầu phun rời)
                    g.CanhBao.AddRange(dq.CanhBao.Concat(mang.CanhBao).Where(s => s.StartsWith("Cỡ ống ghi", StringComparison.Ordinal) || s.StartsWith("Lỗi dựng", StringComparison.Ordinal)).Distinct());
                    foreach (DoanMang o in mang.Doan)
                    {
                        if (o.Khoa == MangOng.KHOA_NGUON_AO || o.OngDung || o.NhanhHong) continue;
                        string h = o.Khoa.Split('#')[0];
                        if (!dn.ContainsKey(h)) dn[h] = new Dictionary<int, double>();
                        double l; dn[h].TryGetValue(o.Dn, out l); dn[h][o.Dn] = l + o.L;
                    }
                }
                catch (System.Exception ex)
                {
                    if (ex.Message.StartsWith("đã dừng", StringComparison.Ordinal) || ex.Message.StartsWith("gói spec", StringComparison.Ordinal)) throw; // KiemEsc
                    mang = null;
                    g.CanhBao.Add("Không dựng được mạng ống (" + ex.Message + "): cỡ ống lấy theo layer, chưa đếm phụ kiện.");
                }

            HashSet<string> ong = new HashSet<string>();
            Dictionary<string, double> lech = new Dictionary<string, double>(), chuaGan = new Dictionary<string, double>(), theoChu = new Dictionary<string, double>();
            foreach (NetGom n in g.Net)
            {
                Dictionary<int, double> co;
                double tong = 0;
                if (n.Ngoai && laOng(n) && dn.TryGetValue(n.M.Handle, out co)) tong = co.Values.Sum(); else co = null;
                if (tong <= 0)
                {
                    if (n.M.Ma == "") Cong(chuaGan, n.L.Lop, n.M.Sl); else mon.Add(n.M);
                    if (n.M.Ma != "" && laOng(n)) g.Ong.Add(n.N);
                    continue;
                }
                Dictionary<string, double> chia = new Dictionary<string, double>(); // mã → phần của nét
                foreach (KeyValuePair<int, double> c in co)
                {
                    VatTuKl v = c.Key > 0 ? g.D.Tim("ONG_DN" + c.Key) : null; // cỡ không có trong danh mục, chưa rõ cỡ: theo layer
                    string ma = v != null && n.Nguon != NguonMa.GanTay ? v.Ma : n.M.Ma;
                    if (ma != n.M.Ma && n.M.Ma != "") Cong(lech, n.L.Lop + " là " + n.M.Ma + ", cạnh ống ghi " + ma, n.M.Sl * c.Value / tong);
                    Cong(chia, ma, n.M.Sl * c.Value / tong);
                }
                // shortcut: một nét nhiều cỡ thì phần cộng thêm lấy cỡ dài nhất; tách theo từng đoạn khi có bản vẽ cần
                string lon = chia.OrderByDescending(c => c.Value).First().Key;
                if (lon != "") g.Ong.Add(new NetKl { Ma = lon, Handle = n.N.Handle, Khu = n.N.Khu, Lop = n.N.Lop, P = n.N.P, Dai = n.N.Dai });
                foreach (KeyValuePair<string, double> c in chia)
                {
                    if (c.Key == "") { Cong(chuaGan, n.L.Lop, c.Value); continue; }
                    ong.Add(n.M.Handle);
                    bool layer = c.Key == n.M.Ma;
                    if (n.M.Ma == "") Cong(theoChu, n.L.Khoa + "\t" + c.Key, c.Value);
                    mon.Add(new Mon { Ma = c.Key, Sl = c.Value, X = n.M.X, Y = n.M.Y, Khu = n.M.Khu, Handle = n.M.Handle, Cach = CachKl.Do, Ngo = n.M.Ngo || n.M.Ma == "",
                        Nguon = layer ? n.M.Nguon : "layer " + n.L.Lop + ", cỡ theo chữ cạnh ống" });
                }
            }
            foreach (IGrouping<string, KeyValuePair<string, double>> x in theoChu.GroupBy(x => x.Key.Split('\t')[0])) g.Lop[x.Key].GoiY.LyDo += " · đang đếm theo chữ DN cạnh ống: " + string.Join(", ", x.Select(y => y.Key.Split('\t')[1] + " " + So(y.Value) + " m").ToArray());
            if (lech.Count > 0) g.CanhBao.Add("Cỡ ống theo layer khác cỡ ghi cạnh ống, đang lấy cỡ cạnh ống (muốn theo layer thì gán layer ở thẻ Layer): " + string.Join("; ", lech.OrderByDescending(x => x.Value).Take(8).Select(x => "layer " + x.Key + " " + So(x.Value) + " m").ToArray()) + (lech.Count > 8 ? "; và " + (lech.Count - 8) + " trường hợp khác" : "") + ".");
            if (chuaGan.Count > 0) g.CanhBao.Add("Chưa cộng " + So(chuaGan.Values.Sum()) + " m nét giống ống, dây, ống gió vì chưa rõ mã: " + string.Join("; ", chuaGan.OrderByDescending(x => x.Value).Take(8).Select(x => x.Key + " " + So(x.Value) + " m").ToArray())
                + (chuaGan.Count > 8 ? "; và " + (chuaGan.Count - 8) + " layer khác" : "") + ". Gán ở thẻ Layer.");
            if (mang == null || ong.Count == 0) return;
            List<string> cbPk = new List<string>();
            List<Mon> pk = KlPhuKien.Dem(mang, cbPk);
            int ngoai = pk.RemoveAll(x => !ong.Contains(x.Handle)); // ống ngoài vùng chọn, ống không tính vào khối lượng
            Dictionary<string, string> khu = g.Net.Where(n => n.Ngoai).ToDictionary(n => n.M.Handle, n => n.M.Khu); // X, Y của phụ kiện theo hệ chung của mạng ống: khu lấy theo ống
            foreach (Mon x in pk) { x.X /= g.M; x.Y /= g.M; x.Khu = khu[x.Handle]; mon.Add(x); }
            if (ngoai == 0) g.CanhBao.AddRange(cbPk);
            else if (pk.Count(x => x.Ngo) > 0) g.CanhBao.Add(pk.Count(x => x.Ngo) + " phụ kiện ống cần xem lại (đầu cụt, thập, góc lẻ).");
        }

        /// Mọi thứ bộ đếm đã bỏ qua: mỗi loại một câu kèm số lượng.
        static void KL_BaoBo(GomKl g, TuyChonKl tc)
        {
            KetQua kq = g.Bc.Kq;
            List<string> cb = g.CanhBao;
            if (kq.LopBo.Count > 0) cb.Add("Đã bỏ " + kq.LopBo.Values.Sum() + " đối tượng trên " + kq.LopBo.Count + " layer đang tắt hoặc đóng băng (" + KL_Ke(kq.LopBo.OrderByDescending(x => x.Value).Select(x => x.Key)) + ").");
            if (kq.Xref.Count > 0) cb.Add(kq.Xref.Count + " xref không đọc vào trong (" + KL_Ke(kq.Xref) + "): thiết bị, ống nằm trong xref thì BIND rồi bóc lại.");
            if (kq.Kin.Count > 0) cb.Add("Đang cộng " + So(kq.Kin.Values.Sum()) + " m nét kín trên layer ống, dây (coi là mạch vòng): " + string.Join("; ", kq.Kin.OrderByDescending(x => x.Value).Take(8).Select(x => x.Key + " " + So(x.Value) + " m").ToArray()) + ". Là khung, ký hiệu vẽ nhờ layer ống thì chuyển layer rồi bóc lại.");
            if (kq.SuyBien > 0) cb.Add("Đã bỏ " + kq.SuyBien + " nét dài 0 trên layer ống, dây.");
            if (kq.BoHinh > 0) cb.Add("Đã bỏ " + kq.BoHinh + " vòng tròn, spline, mũi chỉ, nét kín trong block trên layer ống, dây.");
            List<NetGom> trong = g.Net.Where(n => n.Cha != "").ToList();
            if (trong.Count > 0) cb.Add("Đang cộng " + So(trong.Sum(n => n.M.Sl)) + " m tuyến nằm trong block: " + KL_TheoCha(trong) + ". Block nào là hình dán, sơ đồ thì gán mã \"-\" ở thẻ Gán block để bỏ.");
            if (kq.Trung > 0) cb.Add("Đã bỏ " + kq.Trung + " block trùng vị trí (bản copy đè).");
            if (kq.QuaSau > 0) cb.Add(kq.QuaSau + " block lồng sâu hơn " + SAU_TOI_DA + " tầng chưa được quét.");
            if (kq.NgoaiDanhMuc > 0) cb.Add(kq.NgoaiDanhMuc + " block mang mã không có trong danh mục vật tư.");
        }
    }
}
