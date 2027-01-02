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

        class NetGom { public NetKl N; public Mon M; public LopLa L; public NguonMa Nguon; public bool Ngoai, Kin, Nen; public string Cha = ""; public bool Dan { get { return Cha != "" && !(L.DaGan && L.Ma != "") && (M.Ma == "" || Nguon == NguonMa.MayDoan); } } } // Cha: block ngoài cùng chứa nét. Dan: nét của hình dán, không cộng (KL_BoTrongBlock). Ngoai: nét nằm thẳng trong Model, bộ quét thủy lực đọc được
        class KhoiGom { public DiemKl D; public Mon M, Kem, Cho; public BlockLa B; public double[] Chen; }       // M null = chưa biết mã; Kem: món thứ hai của ký hiệu đôi; Cho: món chờ KL_DauPhun xét; Chen: điểm chèn, m
        class GioGom { public DiemKl D; public KhoiGio K; public string Nut = ""; public double[] Truc; }        // Nut: hệ|đoạn của phép 13; Truc: hai đầu tim ống, m
        class CoGom { public int R, C; public string Ei = ""; public double X, Y; }

        /// Gom kết quả một lần quét. Handle của NetKl, DiemKl là khoá riêng từng cái: nét, ký hiệu nằm trong block lớn thì thêm "#n", để loại một cái không kéo cả block.
        partial class GomKl
        {
            public BoiCanh Bc; public BoDuLieu D; public NhanDangKl Nd; public double M; // M: hệ số ra mét
            public readonly List<NetGom> Net = new List<NetGom>(), NetLa = new List<NetGom>(); // NetLa: nét nằm thẳng trong Model, tên layer không nói gì; KL_OngChinh xét
            public readonly List<KeyValuePair<Curve, NetGom>> Nen = new List<KeyValuePair<Curve, NetGom>>(); // nét trong Model trên layer kiến trúc, chữ, thiết bị: chưa lấy đỉnh, KL_OngTheoDau xét khi có đầu phun chưa nằm trên ống
            public readonly HashSet<string> NgoaiMang = new HashSet<string>(); // handle nét cùng layer với ống KL_OngTheoDau nhận mà chưa nhận (tường, đường dẫn chữ DN): không đưa vào mạng ống
            public readonly List<KhoiGom> Khoi = new List<KhoiGom>(), La = new List<KhoiGom>(); // La: ký hiệu tròn chưa biết mã, có thể là đầu phun
            public readonly List<NetKl> Ong = new List<NetKl>();          // nét ống đã chốt DN, cho KlDay.ThemOng
            public readonly HashSet<GoiY> ChuaHuong = new HashSet<GoiY>(); // từ điển ghi SPR_DAU_?: là đầu phun, chưa rõ hướng
            public readonly List<GioGom> Gio = new List<GioGom>();
            public readonly List<ChuKl> Chu = new List<ChuKl>();
            public readonly List<string> CanhBao = new List<string>();
            public readonly Dictionary<string, LopLa> Lop = new Dictionary<string, LopLa>(StringComparer.OrdinalIgnoreCase);
            public readonly Dictionary<string, BlockLa> Block = new Dictionary<string, BlockLa>(StringComparer.OrdinalIgnoreCase);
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
                bool gio = l.DaGan && l.Ma.StartsWith("ONG_GIO_", StringComparison.Ordinal); // gán ống gió: nét để KlOngGioNet ghép hai mép
                bool la = !gio && mo.Ma == "" && l.GoiY.Loai != "ong" && l.GoiY.Loai != "day" && l.GoiY.Loai != "ong_gio";
                if (mo.Ma == "" && l.DaGan && !gio || la && e.ObjectId != Bc.Goc) return;
                bool nen = la && l.GoiY.Loai != "";
                if (nen && (!(e is Line || e is Polyline) || l.Lop.StartsWith(TIEN_TO_LAYER, StringComparison.OrdinalIgnoreCase))) return;
                NetGom net = new NetGom { Kin = ((Curve)e).Closed, M = mo, L = l, Nguon = nguon, Ngoai = e.ObjectId == Bc.Goc, Cha = e.ObjectId == Bc.Goc ? "" : TenBlock((BlockReference)Bc.Tr.GetObject(Bc.Goc, OpenMode.ForRead), Bc.Tr),
                    N = new NetKl { Ma = mo.Ma, Handle = Khoa(e), Khu = mo.Khu, Lop = l.Lop, Dai = mo.Sl, P = nen ? new double[0] : Dinh((Curve)e, tf) } };
                if (nen) Nen.Add(new KeyValuePair<Curve, NetGom>((Curve)e, net)); else (la ? NetLa : Net).Add(net);
            }

            public double[] Dinh(Curve c, Matrix3d tf)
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
                int rg, cg; string ei;
                if (mo.QuyCach == "" && RE_MA_GIO.IsMatch(mo.Ma) && Nd.CoGio(ten, out rg, out cg, out ei)) mo.QuyCach = (rg + "x" + cg + " " + ei).Trim();
                Khoi.Add(new KhoiGom { M = mo.Ma == "" ? null : mo, Cho = mo.Ma == "" ? mo : null, Kem = kem, B = b, D = Diem(br, tf, mo.Ma, ten) });
            }

            static readonly Regex RE_MA_GIO = new Regex("^(MIENG_|LOUVER$|VAN_(MFD|FD|OBD|VCD|GIO_1C|XA_AP)$)");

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
                    try { Extents3d x = KL_HopChu(e); c.X = (x.MinPoint.X + x.MaxPoint.X) / 2 * M; c.Y = (x.MinPoint.Y + x.MaxPoint.Y) / 2 * M; c.W = (x.MaxPoint.X - x.MinPoint.X) * M; c.H = (x.MaxPoint.Y - x.MinPoint.Y) * M; }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ rỗng khung: còn điểm chèn
                CoGom g = new CoGom { X = c.X, Y = c.Y };
                if (!Nd.CoGio(c.Chu, out g.R, out g.C, out g.Ei)) { Chu.Add(c); return; }
                Dictionary<string, string> xd = TT_DocXData(e);
                if (xd.ContainsKey("hkphu")) { coNut[TT_HkXd(xd, "hkphu") + "|" + TT_HkXd(xd, "nut")] = g; return; }
                Chu.Add(c);
            }

            // ----- khung tờ, chữ nằm trong block (KlTo) -----

            /// Hình chữ nhật kín {x0,y0,x1,y1}, m: nằm thẳng trong Model và trong block.
            public readonly List<double[]> KhungTo = new List<double[]>();
            public readonly List<ChuKl> ChuKhoi = new List<ChuKl>(); // chữ, thuộc tính nằm trong block; Khoi = block ngoài cùng
            readonly Dictionary<ObjectId, List<KeyValuePair<string, double[]>>> hinhTrong = new Dictionary<ObjectId, List<KeyValuePair<string, double[]>>>();
            /// Khung chữ nhìn thấy. GeometricExtents của MText là khung kéo lúc vẽ: chữ "DN80" cao 0,3 m có khi mang khung 15 × 7 m, tâm lệch xa ống của nó.
            public static Extents3d KL_HopChu(Entity e)
            {
                if (!(e is MText)) return e.GeometricExtents;
                Extents3d k = new Extents3d(); foreach (Point2d p in HopChu(e)) k.AddPoint(new Point3d(p.X, p.Y, 0));
                return k;
            }
            static double[] HopCua(Extents3d x) { return new[] { x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y }; }
            // shortcut: khung vẽ bằng bốn nét rời hay Polyline2d thì không thấy, tờ đó vẫn đếm; gặp bản vẽ như vậy thì ghép nét
            static bool LaKhung(Polyline p)
            {
                if (p.NumberOfVertices < 4 || p.NumberOfVertices > 5 || !p.Closed && p.GetPoint2dAt(0).GetDistanceTo(p.GetPoint2dAt(p.NumberOfVertices - 1)) > 1e-6 * p.Length) return false;
                double[] k = HopCua(p.GeometricExtents);
                return p.Area > 0.99 * (k[2] - k[0]) * (k[3] - k[1]);
            }
            /// Khung (Key null) và chữ của một định nghĩa block, kể cả block con, theo toạ độ định nghĩa.
            List<KeyValuePair<string, double[]>> HinhTrong(ObjectId btr, int sau)
            {
                List<KeyValuePair<string, double[]>> kq;
                if (hinhTrong.TryGetValue(btr, out kq)) return kq;
                hinhTrong[btr] = kq = new List<KeyValuePair<string, double[]>>();
                foreach (ObjectId id in (BlockTableRecord)Bc.Tr.GetObject(btr, OpenMode.ForRead))
                {
                    string loai = id.ObjectClass.DxfName;
                    if (kq.Count > SO_TRON_MAX) break;
                    if (loai != "LWPOLYLINE" && loai != "TEXT" && loai != "MTEXT" && (loai != "INSERT" || sau >= SAU_TOI_DA)) continue;
                    Entity e = (Entity)Bc.Tr.GetObject(id, OpenMode.ForRead);
                    if (!e.Visible || Bc.Bo != null && Bc.Bo.Contains(e.LayerId)) continue;
                    try
                    {
                        if (e is Polyline) { if (LaKhung((Polyline)e)) kq.Add(new KeyValuePair<string, double[]>(null, HopCua(e.GeometricExtents))); }
                        else if (e is BlockReference) kq.AddRange(HinhCua((BlockReference)e, sau + 1));
                        else { string s = (e is DBText ? ((DBText)e).TextString : ((MText)e).Text).Trim(); if (s != "") kq.Add(new KeyValuePair<string, double[]>(s, HopCua(KL_HopChu(e)))); }
                    }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ rỗng khung
                }
                return kq;
            }
            IEnumerable<KeyValuePair<string, double[]>> HinhCua(BlockReference br, int sau)
            {
                List<KeyValuePair<string, double[]>> kq = new List<KeyValuePair<string, double[]>>();
                if (br is Table) return kq;
                Matrix3d t = br.BlockTransform; Vector3d vx = Vector3d.XAxis.TransformBy(t); bool thang = Math.Min(Math.Abs(vx.X), Math.Abs(vx.Y)) <= 1e-3 * vx.Length; // xoay lẻ thì khung không còn thẳng trục
                foreach (KeyValuePair<string, double[]> h in HinhTrong(br.BlockTableRecord, sau))
                {
                    if (h.Key == null && !thang) continue;
                    double[] k = h.Value; Extents3d x = new Extents3d(new Point3d(k[0], k[1], 0), new Point3d(k[2], k[3], 0)); x.TransformBy(t);
                    kq.Add(new KeyValuePair<string, double[]>(h.Key, HopCua(x)));
                }
                foreach (ObjectId id in br.AttributeCollection)
                {
                    AttributeReference a = (AttributeReference)Bc.Tr.GetObject(id, OpenMode.ForRead);
                    if (a.Invisible || a.TextString.Trim() == "") continue;
                    try { kq.Add(new KeyValuePair<string, double[]>(a.TextString.Trim(), HopCua(a.GeometricExtents))); } catch (Autodesk.AutoCAD.Runtime.Exception) { }
                }
                return kq;
            }
            // vùng phòng, khu, tường, dầm, dấu soát do plugin vẽ: chữ nhật nào cũng có mà không phải khung tờ. Sơ đồ, bảng của plugin thì vẫn là khung
            static readonly Regex RE_LOP_VUNG = new Regex("^PCCC_(TT_)?(VUNG|ZONE|KHU(?!NG)|KHOANG|DIEN_TICH|TUONG|DAM|CUA|RAI|XEM|KIEM|SOAT|LOAITRU|THOAT_NAN)", RegexOptions.IgnoreCase);
            public void ThemHinh(Entity e)
            {
                Polyline p = e as Polyline; BlockReference br = e as BlockReference;
                if (p == null && br == null || !e.Visible || Bc.Bo != null && Bc.Bo.Contains(e.LayerId)) return;
                if (p != null) { if (!RE_LOP_VUNG.IsMatch(p.Layer) && LaKhung(p)) KhungTo.Add(HopCua(p.GeometricExtents).Select(v => v * M).ToArray()); return; }
                foreach (KeyValuePair<string, double[]> h in HinhCua(br, 1))
                {
                    double[] k = h.Value.Select(v => v * M).ToArray();
                    if (h.Key == null) KhungTo.Add(k); else ChuKhoi.Add(new ChuKl { Chu = h.Key, X = (k[0] + k[2]) / 2, Y = (k[1] + k[3]) / 2, W = k[2] - k[0], H = k[3] - k[1], Khoi = e.Handle.ToString() });
                }
            }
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
                    try { Duyet(e, Matrix3d.Identity, 0, 1, bc); g.ThemChu(e); if (tc.BoBangKyHieu) g.ThemHinh(e); if (tc.MayDoan) g.ThemTron(e); }
                    catch (Autodesk.AutoCAD.Runtime.Exception ex) { hong.Add(id.Handle + " " + ex.Message); } // một đối tượng hỏng không được làm hỏng cả lượt bóc
                }
                List<string> cb = g.CanhBao; cb.AddRange(bc.KhacHinh);
                if (hong.Count > 0) cb.Add("AutoCAD không đọc được " + hong.Count + " đối tượng, phần khối lượng của chúng chưa đủ (" + KL_Ke(hong) + "): chạy AUDIT rồi bóc lại.");
                if (tc.MayDoan) { KL_OngChinh(g); KL_OngTheoDau(g, tc); KL_DauPhun(g, tc); }
                if (tc.BoBangKyHieu) { KL_BoKyHieu(g); KL_BoTo(g); KL_BoHangMau(g, db); KL_BoLeLoi(g, db); }
                g.DienCo();

                foreach (KhoiGom k in g.Khoi) { if (k.M != null) p.Mon.Add(k.M); if (k.Kem != null) p.Mon.Add(k.Kem); }
                foreach (Mon x in KlOngGio.RaMon(g.Gio.Select(x => x.K), d, cb)) { x.X /= m; x.Y /= m; p.Mon.Add(x); }
                KL_BoTrongBlock(g);
                if (tc.BoBangKyHieu) KL_BoLap(g, tc);
                KL_BoNetNgan(g);
                KL_TheoDn(db, tr, g, p.Mon, tc);
                if (tc.MayDoan) KL_RoLoai(g, p.Mon);
                KL_BaoBo(g, tc);

                p.Lop = g.Lop.Values.Where(l => l.SoNet > 0 && (l.DaGan || l.GoiY.Loai != "bo")).OrderByDescending(l => l.DaGan || l.Ma != "").ThenByDescending(l => l.GoiY.Loai == "ong" || l.GoiY.Loai == "day" || l.GoiY.Loai == "ong_gio").ThenByDescending(l => l.Met).ToList();
                p.Block = g.Block.Values.Where(b => b.So > 0 && (b.DaGan || b.Ma != "" || b.GoiY.Loai != "bo")).OrderByDescending(b => b.Ma != "").ThenByDescending(b => b.GoiY.Chac).ThenByDescending(b => b.So).ToList();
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

            // cùng tên với đầu phun trong từ điển mà hình khác: từng cái phải nằm trên ống, không nhận theo cả nhóm
            List<KhoiGom> ngo = la.Where(k => k.B.GoiY.Ma != "" && k.B.GoiY.Chac < GoiY.NGUONG).ToList();
            HashSet<string> tren = KlLoaiTru.TrenOng(ngo.Select(k => k.D).Concat(ngo.Select(k => new DiemKl { Handle = k.D.Handle, X = k.Chen[0], Y = k.Chen[1], W = k.D.W, H = k.D.H })).ToList(), ong);
            HashSet<KhoiGom> ngoaiOng = new HashSet<KhoiGom>(ngo.Where(k => !tren.Contains(k.D.Handle)));
            la.RemoveAll(ngoaiOng.Contains);
            HashSet<KhoiGom> giu = new HashSet<KhoiGom>(la.Concat(ngoaiOng));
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

        /// Ống chính vẽ trên layer tên không nói gì ("fire"): nhận theo các ống nhánh đấu vào (KlLoaiTru.OngChinh). Cỡ vẫn đọc ở chữ cạnh ống, không có thì thành dòng chưa rõ cỡ.
        static void KL_OngChinh(GomKl g)
        {
            Dictionary<string, int> lop = KlLoaiTru.OngChinh(g.NetLa.Select(n => n.N).ToList(), g.Net.Where(n => n.M.Ma.StartsWith("ONG_DN", StringComparison.Ordinal) && !n.Dan).Select(n => n.N).ToList());
            foreach (NetGom n in g.NetLa.Where(n => lop.ContainsKey(n.L.Lop)))
            {
                n.L.GoiY = new GoiY { Loai = "ong", Chac = 0.7, LyDo = lop[n.L.Lop] + " đầu ống đấu vào nét của layer này" };
                g.Net.Add(n);
            }
            g.NetLa.RemoveAll(n => lop.ContainsKey(n.L.Lop)); // còn ở đây thì KL_OngTheoDau nhận lần nữa
        }

        /// Đầu phun đã đếm, hoặc từ điển gợi ý mà chưa chắc, không nằm trên ống nào.
        static List<DiemKl> KL_DauNgoaiOng(GomKl g, TuyChonKl tc, List<DiemKl> dau)
        {
            dau.AddRange(g.Khoi.Where(k => (k.M != null ? k.M.Ma : k.B.GoiY.Ma).StartsWith("SPR_DAU_", StringComparison.Ordinal)).Select(k => k.D));
            return KlLoaiTru.NgoaiOng(dau, g.Net.Where(n => KL_LaOng(n, tc)).Select(n => n.N).ToList());
        }

        /// Ống vẽ lẫn trên layer kiến trúc, layer 0, layer kích thước: nhận theo đầu phun chưa nằm trên ống nào (KlLoaiTru.OngTheoDau). Cỡ đọc ở chữ cạnh ống như KL_OngChinh. Phần còn lại của nhóm nét thì nói ra.
        static void KL_OngTheoDau(GomKl g, TuyChonKl tc)
        {
            List<DiemKl> dau = KL_DauNgoaiOng(g, tc, new List<DiemKl>());
            if (dau.Count < 6) return; // ba nét, mỗi nét hai đầu
            foreach (KeyValuePair<Curve, NetGom> c in g.Nen) c.Value.N.P = g.Dinh(c.Key, Matrix3d.Identity);
            Dictionary<NetKl, NetGom> cua = g.NetLa.Concat(g.Nen.Select(c => c.Value)).ToDictionary(n => n.N);
            Dictionary<string, TheoDauKl> phan = new Dictionary<string, TheoDauKl>();
            Dictionary<string, List<NetKl>> nhan = KlLoaiTru.OngTheoDau(cua.Values.GroupBy(n => n.L.Khoa).ToDictionary(n => n.Key, n => n.Select(a => a.N).ToList()), dau, phan);
            bool ngoai; List<ChuKl> chuCo = g.Chu.Where(c => c.W > 0 && TKPCCC.TinhToan.ThuyLuc.NhanDang.DnTuChu(c.Chu, out ngoai) > 0).ToList();
            List<NetKl> ongBiet = g.Net.Where(n => KL_LaOng(n, tc)).Select(n => n.N).Concat(nhan.Values.SelectMany(n => n)).ToList();
            foreach (KeyValuePair<string, TheoDauKl> x in phan)
            {
                LopLa l = g.Lop[x.Key]; TheoDauKl t = x.Value; string ten = "Layer " + l.Lop + (l.Mau == 256 ? "" : " màu " + l.Mau) + ": ";
                if (!nhan.ContainsKey(x.Key))
                {
                    g.CanhBao.Add(ten + So(t.DaCoOng) + " m nét đi qua tâm " + t.SoDau + " đầu phun, nhưng các đầu phun đó đã nằm trên ống ở layer khác nên coi là trục hay nét kiến trúc, không đếm. Là ống thì gán cỡ cho layer đó ở thẻ Layer.");
                    continue;
                }
                List<NetKl> coChu = KlLoaiTru.CoChuCo(cua.Values.Where(n => n.L.Khoa == x.Key).Select(n => n.N).Except(nhan[x.Key]).ToList(), ongBiet, chuCo); double metChu = coChu.Sum(n => n.Dai), motDau = t.MotDau.Except(coChu).Sum(n => n.Dai);
                nhan[x.Key].AddRange(coChu);
                double con = l.Met - t.CoDau - t.Theo - motDau - metChu;
                l.GoiY = new GoiY { Loai = "ong", Chac = 0.7, LyDo = "nét đi qua tâm " + t.SoDau + " đầu phun" };
                foreach (NetKl n in nhan[x.Key]) { cua[n].Nen = true; g.Net.Add(cua[n]); }
                g.CanhBao.Add(ten + "nhận " + So(t.CoDau + t.Theo + metChu) + " m là ống, gồm " + So(t.CoDau) + " m nét đi qua tâm " + t.SoDau + " đầu phun" + (t.Theo > 0 ? " và " + So(t.Theo) + " m nét không có đầu phun nhưng nối vào các nét đó" : "") + (metChu > 0 ? " và " + So(metChu) + " m nét có chữ cỡ ống đặt dọc thân" : "")
                    + (motDau > 0 ? "; chưa đếm " + So(motDau) + " m nét chạm ống nhưng khép kín thành ô hoặc dài hơn cả phần có đầu phun nên giống tường, trục hơn" : "") + (con >= 1 ? "; còn " + So(con) + " m cùng layer không nối vào ống đó, chưa đếm" : "")
                    + ". Không phải ống thì gán \"-\" cho layer đó ở thẻ Layer." + (motDau > 0 ? " Trong phần chưa đếm có ống cấp, ống chính thì chuyển các nét đó sang layer ống rồi bóc lại." : ""));
            }
            HashSet<string> lop = new HashSet<string>(nhan.Keys.Select(k => g.Lop[k].Lop), StringComparer.OrdinalIgnoreCase);
            g.NgoaiMang.UnionWith(cua.Values.Where(n => !n.Nen && lop.Contains(n.L.Lop)).Select(n => n.M.Handle));
            g.NetLa.RemoveAll(n => n.Nen);
        }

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
            // bảng ký hiệu dán thành block: chữ của nó nằm trong block
            HashSet<string> khoi = new HashSet<string>(g.Khoi.Select(k => k.D.Handle).Concat(g.Gio.Select(x => x.D.Handle)).Where(h => h.IndexOf('#') > 0).Select(h => h.Split('#')[0]));
            HashSet<string> bo = KlLoaiTru.BangKyHieu(g.Khoi.Select(k => k.D).Concat(g.Gio.Select(x => x.D).Distinct()).ToList(), g.Chu.Concat(g.ChuKhoi.Where(c => khoi.Contains(c.Khoi))).ToList(), g.Nd);
            List<KhoiGom> kh = g.Khoi.Where(k => bo.Contains(k.D.Handle)).ToList();
            int gio = g.Gio.RemoveAll(x => bo.Contains(x.D.Handle));
            foreach (KhoiGom k in kh) k.B.So -= k.M == null ? 1 : (int)k.M.Sl;
            g.Khoi.RemoveAll(k => bo.Contains(k.D.Handle));
            List<KhoiGom> dem = kh.Where(k => k.M != null).ToList();
            if (dem.Count + gio > 0)
                g.CanhBao.Add("Đã bỏ " + (dem.Sum(k => k.M.Sl) + gio) + " ký hiệu nằm trong bảng ký hiệu (" + string.Join(", ", dem.GroupBy(k => k.M.Ma).Select(x => x.Key + " " + x.Sum(k => k.M.Sl)).Concat(gio > 0 ? new[] { "ống gió, van, miệng gió " + gio } : new string[0]).ToArray())
                    + "). Đếm cả chúng: tắt ô Bỏ bảng ký hiệu rồi bóc lại.");

            HashSet<string> mau = KlLoaiTru.NetMauLayer(g.Net.Where(n => !n.Dan).Select(n => n.N).ToList());
            List<NetGom> nm = g.Net.Where(n => mau.Contains(n.N.Handle)).ToList();
            foreach (NetGom n in nm) { n.L.SoNet--; n.L.Met -= n.M.Sl; }
            g.Net.RemoveAll(n => mau.Contains(n.N.Handle));
            if (nm.Count > 0) g.CanhBao.Add("Đã bỏ " + nm.Count + " nét mẫu layer dài " + So(nm.Sum(n => n.M.Sl)) + " m (" + KL_Ke(nm.Select(n => n.L.Lop)) + ").");

            HashSet<string> khung = KlLoaiTru.KhungBang(g.Net.Where(n => !n.L.DaGan && !n.Dan).Select(n => n.N).ToList(), g.Khoi.Concat(g.La).Select(k => k.D).ToList(), g.Chu, g.Nd);
            List<NetGom> nk = g.Net.Where(n => khung.Contains(n.N.Handle)).ToList();
            foreach (NetGom n in nk) { n.L.SoNet--; n.L.Met -= n.M.Sl; }
            g.Net.RemoveAll(nk.Contains);
            if (nk.Count > 0) g.CanhBao.Add("Đã bỏ " + nk.Count + " nét khung bảng kẻ dài " + So(nk.Sum(n => n.M.Sl)) + " m vẽ trên layer ống, dây (" + KL_Ke(nk.Select(n => n.L.Lop)) + "). Đếm cả chúng: tắt ô Bỏ bảng ký hiệu rồi bóc lại.");
        }

        /// Bỏ ký hiệu, nét nằm trên tờ, hình không phải mặt bằng (KlTo); rồi nhắc mặt bằng chép ra nhiều chỗ (KlLoaiTru.BanChep).
        static void KL_BoTo(GomKl g)
        {
            List<ChuKl> chu = g.Chu.Concat(g.ChuKhoi).ToList();
            List<DiemKl> kh = g.Khoi.Where(k => k.M != null).Select(k => k.D).ToList();
            Func<NetGom, DiemKl> giua = n => { double[] x = n.N.P.Where((v, i) => i % 2 == 0).ToArray(), y = n.N.P.Where((v, i) => i % 2 == 1).ToArray(); return new DiemKl { Handle = n.N.Handle, X = (x.Min() + x.Max()) / 2, Y = (y.Min() + y.Max()) / 2 }; };
            List<ToKl> nghi = new List<ToKl>(); Func<ToKl, string> cho = t => t.Ten + " (" + So(t.X0 / g.M) + "; " + So(t.Y0 / g.M) + ")";
            Dictionary<string, ToKl> bo = KlTo.Loc(g.KhungTo, chu, g.Khoi.Select(k => k.D).Concat(g.Gio.Select(x => x.D).Distinct()).Concat(g.Net.Concat(g.NetLa).Where(n => n.N.P.Length > 1).Select(giua)).ToList(), nghi);
            List<DiemKl> dem0 = kh.Concat(g.Gio.Select(x => x.D)).Concat(g.Net.Where(n => !n.Dan && n.N.P.Length > 1).Select(giua)).ToList(); // tờ chỉ có ống, dây, ống gió cũng phải nhắc
            nghi.RemoveAll(t => !dem0.Any(k => k.X >= t.X0 && k.X <= t.X1 && k.Y >= t.Y0 && k.Y <= t.Y1));
            if (nghi.Count > 0) g.CanhBao.Add("Vẫn đếm trên " + nghi.Count + " tờ, hình mang tên sơ đồ, chi tiết, mặt cắt hay ghi chú nhưng chưa chắc: " + KL_Ke(nghi.Select(cho)) + ". Không phải mặt bằng thì bấm Chọn vùng, bóc riêng các mặt bằng.");
            HashSet<string> daBo = new HashSet<string>(bo.Keys);
            List<KhoiGom> boKh = g.Khoi.Where(k => bo.ContainsKey(k.D.Handle)).ToList(); List<NetGom> boNet = g.Net.Where(n => bo.ContainsKey(n.N.Handle)).ToList(); List<GioGom> boGio = g.Gio.Where(x => bo.ContainsKey(x.D.Handle)).ToList();
            if (bo.Count > 0 && boKh.Count(k => k.M != null) == kh.Count && boNet.Count == g.Net.Count && boGio.Count == g.Gio.Count)
            {
                g.CanhBao.Add("Mọi ký hiệu, ống đều nằm trên tờ sơ đồ, chi tiết (" + KL_Ke(bo.Values.Select(t => t.Ten)) + "), không có mặt bằng nào: vẫn đếm.");
                return;
            }
            foreach (KhoiGom k in boKh) k.B.So -= k.M == null ? 1 : (int)k.M.Sl;
            foreach (NetGom n in boNet) { n.L.SoNet--; n.L.Met -= n.M.Sl; }
            g.Khoi.RemoveAll(k => bo.ContainsKey(k.D.Handle)); g.Gio.RemoveAll(x => bo.ContainsKey(x.D.Handle));
            g.Net.RemoveAll(n => bo.ContainsKey(n.N.Handle)); g.NetLa.RemoveAll(n => bo.ContainsKey(n.N.Handle));
            List<KhoiGom> dem = boKh.Where(k => k.M != null).ToList(); List<GioGom> ongGio = boGio.Where(x => x.K.Kieu == KieuGio.Ong).ToList();
            double met = boNet.Where(n => !n.Dan).Sum(n => n.M.Sl) + ongGio.Sum(x => x.K.Dai);
            if (dem.Count + boGio.Count > 0 || met > 0)
            {
                List<string> ten = dem.Select(k => bo[k.D.Handle]).Concat(boGio.Select(x => bo[x.D.Handle])).Concat(boNet.Select(n => bo[n.N.Handle])).Distinct().Select(cho).ToList();
                g.CanhBao.Add("Không đếm trên " + ten.Count + " tờ, hình không phải mặt bằng (" + KL_Ke(ten) + "): " + (dem.Sum(k => k.M.Sl) + boGio.Count - ongGio.Count) + " ký hiệu"
                    + (dem.Count == 0 ? "" : " (" + string.Join(", ", dem.GroupBy(k => k.M.Ma).OrderByDescending(x => x.Sum(k => k.M.Sl)).Take(8).Select(x => x.Key + " " + x.Sum(k => k.M.Sl)).ToArray()) + ")") + ", " + So(met) + " m ống, dây. Đếm cả chúng: tắt ô Bỏ bảng ký hiệu rồi bóc lại.");
                // van, chuông nước hay chỉ vẽ ở sơ đồ trục đứng: có thật mà mặt bằng không có
                HashSet<string> con = new HashSet<string>(g.Khoi.Where(k => k.M != null).Select(k => k.M.Ma));
                foreach (GopTachKl t in KL_DuLieu().GopTach) if (con.Contains(t.MaGop)) con.UnionWith(t.MaTach); else if (t.MaTach.Any(con.Contains)) con.Add(t.MaGop); // tổ hợp chuông, nút, đèn đã gồm nút ấn
                List<string> mat = dem.GroupBy(k => k.M.Ma).Where(x => !con.Contains(x.Key)).Select(x => x.Key + " " + x.Sum(k => k.M.Sl)).ToList();
                if (mat.Count > 0) g.CanhBao.Add("Chỉ có ký hiệu trên sơ đồ, chi tiết, không thấy ký hiệu trên mặt bằng: " + string.Join(", ", mat.ToArray()) + ". Các ký hiệu này chưa đếm; bảng có dòng đó là do quy tắc suy ra. Có lắp thật thì bấm Chọn vùng, bóc riêng sơ đồ đó.");
            }

            List<LapKl> lap = KlLoaiTru.BanChep(kh, chu, daBo);
            if (lap.Count > 0) g.CanhBao.Add("Có thể đang đếm lặp, vì bố cục giống hệt nhau ở nhiều chỗ: " + string.Join("; ", lap.OrderByDescending(l => l.So * (l.Cho.Count - 1)).Take(6).Select(l => l.Ma + " " + l.So + " cái ở " + string.Join(" và ", l.Cho.Take(4).Select(c =>
                (c.Key == "" ? "" : c.Key + " ") + "(" + So(c.Value[0] / g.M) + "; " + So(c.Value[1] / g.M) + ")").ToArray()) + (l.Cho.Count > 4 ? " và " + (l.Cho.Count - 4) + " chỗ khác" : "")).ToArray()) + (lap.Count > 6 ? "; và " + (lap.Count - 6) + " loại khác" : "")
                + ". Là một mặt bằng chép ra (bản báo cháy và bản đèn, phương án cũ và mới) thì bấm Chọn vùng, bóc riêng một chỗ.");
        }

        /// Dãy ký hiệu mẫu không tiêu đề nằm ngoài mặt bằng (KlLoaiTru.HangMau).
        static void KL_BoHangMau(GomKl g, Database db)
        {
            HashSet<string> bo = KlLoaiTru.HangMau(g.Khoi.Where(k => k.M != null).Select(k => k.D).ToList(), (h, day) =>
            {
                HashSet<string> chinh = new HashSet<string>(day.Select(x => x.Split('#')[0]));
                foreach (ObjectId id in (BlockTableRecord)g.Bc.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = g.Bc.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e == null || e is DBText || e is MText || chinh.Contains(e.Handle.ToString())) continue;
                    try { Extents3d x = e.GeometricExtents; if (e is BlockReference && Math.Max(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y) * g.M <= 2) continue; /* ký hiệu khác máy không biết, đứng chung dãy */ if (x.MinPoint.X * g.M <= h[2] && x.MaxPoint.X * g.M >= h[0] && x.MinPoint.Y * g.M <= h[3] && x.MaxPoint.Y * g.M >= h[1]) return true; }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ rỗng, đường vô hạn: không có khung
                }
                return false;
            });
            List<KhoiGom> ds = g.Khoi.Where(k => bo.Contains(k.D.Handle)).ToList();
            if (ds.Count == 0) return;
            foreach (KhoiGom k in ds) k.B.So -= (int)k.M.Sl;
            g.Khoi.RemoveAll(ds.Contains);
            g.CanhBao.Add("Đã bỏ " + ds.Count + " ký hiệu mẫu xếp thành dãy, mỗi loại một cái, nằm ngoài mặt bằng (" + string.Join(", ", ds.Select(k => k.M.Ma).ToArray()) + ", tại " + So(ds[0].M.X) + "; " + So(ds[0].M.Y) + "). Đếm cả chúng: tắt ô Bỏ bảng ký hiệu rồi bóc lại.");
        }

        /// Van chưa rõ cỡ lấy DN của ống nó nằm trên; bơm, quạt chưa rõ loại lấy theo chữ cạnh ký hiệu.
        static void KL_RoLoai(GomKl g, List<Mon> mon)
        {
            foreach (KhoiGom k in g.Khoi.Where(k => k.M == null && k.Cho != null && !k.B.DaGan))
            {
                string tho = g.Nd.ThoCuaBlock(k.B.Ten, g.Bc.Ruot.Values.Where(r => r.VanTay == k.B.VanTay).Select(r => r.So).FirstOrDefault()); if (tho == "") continue;
                bool van = tho.EndsWith("_DN?", StringComparison.Ordinal); string ong = van ? KlLoaiTru.OngDuoi(k.D, g.Ong) : "";
                string ma = !van ? g.Nd.LoaiTheoChu(tho, k.D, g.Chu) : ong.StartsWith("ONG_DN", StringComparison.Ordinal) ? tho.Replace("DN?", ong.Substring(4)) : "";
                if (g.D.Tim(ma) == null) continue;
                k.M = k.Cho; k.M.Ma = k.D.Ma = ma; k.M.Ngo = true; k.M.Nguon = "block " + k.B.Ten + (van ? ", cỡ theo ống nó nằm trên" : ", loại theo chữ cạnh ký hiệu");
                if (k.B.Ma == "") k.B.Ma = ma;
                mon.Add(k.M);
            }
        }

        const double QUANH_KH = 50; // m, quy ước nhận dạng: thiết bị thật luôn nằm trong một mặt bằng
        /// Ký hiệu rơi ở chỗ trống: trong Model quanh nó QUANH_KH không có đối tượng nào khác. Cả bản vẽ chỉ có những ký hiệu như vậy thì giữ.
        static void KL_BoLeLoi(GomKl g, Database db)
        {
            List<KhoiGom> co = g.Khoi.Where(k => k.M != null).ToList();
            List<KhoiGom> le = co.Where(k => k.D.Handle == k.M.Handle && !co.Any(b => b != k && Math.Abs(b.D.X - k.D.X) <= QUANH_KH && Math.Abs(b.D.Y - k.D.Y) <= QUANH_KH)).ToList();
            if (le.Count == co.Count) return;
            foreach (ObjectId id in (BlockTableRecord)g.Bc.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                if (le.Count == 0) return;
                Entity e = g.Bc.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null) continue;
                string h = e.Handle.ToString();
                try
                {
                    Extents3d x = e.GeometricExtents;
                    le.RemoveAll(k => k.M.Handle != h && x.MinPoint.X * g.M <= k.D.X + QUANH_KH && x.MaxPoint.X * g.M >= k.D.X - QUANH_KH && x.MinPoint.Y * g.M <= k.D.Y + QUANH_KH && x.MaxPoint.Y * g.M >= k.D.Y - QUANH_KH
                        && (!(e is Curve) || CachNgang((Curve)e, k.D.X / g.M, k.D.Y / g.M) * g.M <= QUANH_KH)); // nét kéo dài hàng trăm km có khung trùm cả bản vẽ: đo tới chính nét
                }
                catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ rỗng, đường vô hạn: không có khung
            }
            if (le.Count == 0) return;
            foreach (KhoiGom k in le) k.B.So -= (int)k.M.Sl;
            g.Khoi.RemoveAll(le.Contains);
            g.CanhBao.Add("Đã bỏ " + le.Sum(k => k.M.Sl) + " ký hiệu nằm lẻ ở chỗ trống, quanh nó " + QUANH_KH + " m không có nét, chữ nào (" + string.Join(", ", le.Select(k => k.M.Ma + " block " + k.B.Ten + " tại " + So(k.M.X) + "; " + So(k.M.Y)).Take(8).ToArray()) + "). Đếm cả chúng: tắt ô Bỏ bảng ký hiệu rồi bóc lại.");
        }

        static double CachNgang(Curve c, double x, double y)
        {
            try { Point3d p = c.GetClosestPointTo(new Point3d(x, y, 0), Vector3d.ZAxis, false); return Math.Sqrt((p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y)); }
            catch (Autodesk.AutoCAD.Runtime.Exception) { return 0; } // không đo được: coi như ở gần, giữ ký hiệu
        }

        const double NET_NGAN = 2; // m, quy ước nhận dạng, đo ở hồ sơ thật: ký hiệu vẽ tay trung bình 0,27 m mỗi nét, dây thật 14,8 m
        /// Layer chỉ ghi "báo cháy" (mã dây là tạm lấy, chắc đúng bằng ngưỡng) hay chứa cả ký hiệu vẽ tay: nhóm layer|màu|kiểu nét toàn nét ngắn thì không phải dây. Tên đã ghi rõ dây, tín hiệu thì tin tên.
        static void KL_BoNetNgan(GomKl g)
        {
            List<string> ke = new List<string>(); double met = 0;
            foreach (IGrouping<LopLa, NetGom> x in g.Net.Where(n => n.Nguon == NguonMa.MayDoan && n.L.GoiY.Loai == "day" && n.L.GoiY.Ma == "DAY_BC_10" && n.L.GoiY.Chac == GoiY.NGUONG && !RE_GHI_DAY.IsMatch(ChuVn.BoDau(n.L.Lop).ToUpperInvariant().Replace('_', ' '))).GroupBy(n => n.L).ToList())
            {
                double tong = x.Sum(n => n.M.Sl);
                if (tong >= NET_NGAN * x.Count()) continue;
                x.Key.Ma = ""; met += tong; ke.Add(x.Key.Lop + " màu " + x.Key.Mau + ": " + So(tong) + " m, trung bình " + So(tong / x.Count()) + " m mỗi nét");
                HashSet<NetGom> bo = new HashSet<NetGom>(x); g.Net.RemoveAll(bo.Contains);
            }
            if (ke.Count > 0) g.CanhBao.Add("Chưa cộng " + So(met) + " m nét ngắn trên layer chỉ ghi báo cháy, giống ký hiệu vẽ tay hơn là dây (" + string.Join("; ", ke.Take(8).ToArray()) + "). Là dây thì gán layer ở thẻ Layer.");
        }

        static readonly Regex RE_GHI_DAY = new Regex(@"\bDAY\b|TIN ?HIEU"), RE_CAP_DIEN = new Regex(@"\bCAP\b|CABLE|TRAY|\bMANG\b|TRUNKING|POWER"), RE_BAO_CHAY = new Regex(@"BAO ?CHAY|TIN ?HIEU|\bBC\b|\bFA\b|FIRE|\bF-");
        /// Nét biết là ống, dây mà không ra cỡ, loại: một dòng cho mỗi layer (ChuaRo). null = ống gió, cáp điện, máng cáp: chỉ báo số mét.
        static Mon KL_MonChuaRo(NetGom n, double met, TuyChonKl tc)
        {
            string ten = ChuVn.BoDau(n.L.Lop).ToUpperInvariant().Replace('_', ' '); bool ong = n.L.GoiY.Loai == "ong";
            if (!tc.MayDoan || !ong && (n.L.GoiY.Loai != "day" || RE_CAP_DIEN.IsMatch(ten) && !RE_BAO_CHAY.IsMatch(ten))) return null;
            return new Mon { Ma = ong ? ChuaRo.ONG : ChuaRo.DAY, Muc = ong ? "ONG" : "BAO_CHAY", QuyCach = n.L.Lop, Sl = met, X = n.M.X, Y = n.M.Y, Khu = n.M.Khu, Handle = n.M.Handle, Cach = CachKl.Do, Ngo = true,
                Nguon = "layer " + n.L.Lop + (n.L.GoiY.LyDo == "" ? "" : ", " + n.L.GoiY.LyDo) + ": gán " + (ong ? "cỡ" : "loại") + " ở thẻ Layer" };
        }

        /// Nét trong block mà mã do máy đoán: thường là sơ đồ, bản mẫu, trang in dán vào (một bản vẽ thật ra thừa 10 km ống vì vậy) nên không cộng; người dùng gán layer thì cộng.
        static void KL_BoTrongBlock(GomKl g)
        {
            List<NetGom> bo = g.Net.Where(n => n.Dan).ToList();
            if (bo.Count == 0) return;
            g.Net.RemoveAll(n => n.Dan);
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
                    foreach (NetGom n in g.Net.Where(laOng))
                    {
                        string khoa = "L:" + n.L.Lop;
                        if (n.Nen) // layer cột có ống màu 1: chỉ màu 1 là ống. Màu tính như bộ quét (màu RGB, màu của layer)
                        {
                            Entity e = (Entity)tr.GetObject(db.GetObjectId(false, new Handle(Convert.ToInt64(n.M.Handle, 16)), 0), OpenMode.ForRead);
                            khoa = "M:" + n.L.Lop + "|" + TT_Mau(e.Color, TT_Mau(((LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead)).Color, 7));
                        }
                        nhan[khoa] = "ong";
                    }
                    DuLieuQuet dq = TT_QuetMangOng(db, tr, new List<TangQuet> { new TangQuet { Ten = "Bản vẽ" } }, g.M, nhan);
                    Predicate<DoanTho> ngoaiMang = o => g.NgoaiMang.Contains(o.Khoa.Split('#')[0]);
                    dq.DoanNgoai.AddRange(dq.Doan.FindAll(ngoaiMang)); dq.Doan.RemoveAll(ngoaiMang); // vẫn giữ để chữ DN cạnh các nét này không nhảy sang ống bên cạnh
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
            Action<NetGom, double> chuaRo = (n, met) => { if (n.L.DaGan && n.L.Ma != "") return; /* gán ống gió: OngHaiNet đã báo phần không ghép được */ Mon x = KL_MonChuaRo(n, met, tc); if (x == null) Cong(chuaGan, n.L.Lop, met); else mon.Add(x); };
            foreach (NetGom n in g.Net)
            {
                Dictionary<int, double> co;
                double tong = 0;
                if (n.Ngoai && laOng(n) && dn.TryGetValue(n.M.Handle, out co)) tong = co.Values.Sum(); else co = null;
                if (tong <= 0)
                {
                    if (n.M.Ma == "") chuaRo(n, n.M.Sl); else mon.Add(n.M);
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
                    if (c.Key == "") { chuaRo(n, c.Value); continue; }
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
            // côn thu vẽ bằng block trong 1 m quanh chỗ đổi cỡ và côn thu suy ra ở đó là một cái: giữ cái suy ra vì có cỡ
            foreach (Mon x in pk.Where(x => x.Ma == "PK_CON_THU"))
                mon.Remove(mon.Where(y => y.Ma == "PK_CON_THU" && !pk.Contains(y) && Math.Max(Math.Abs(y.X - x.X), Math.Abs(y.Y - x.Y)) * g.M <= 1).OrderBy(y => Math.Abs(y.X - x.X) + Math.Abs(y.Y - x.Y)).FirstOrDefault());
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
            Dictionary<string, double> kin = new Dictionary<string, double>(); // chỉ nét kín còn được cộng: khung bảng, ký hiệu vẽ tay đã bỏ ở trên
            foreach (NetGom n in g.Net.Where(n => n.Kin && kq.Kin.ContainsKey(n.L.Lop))) Cong(kin, n.L.Lop, n.M.Sl);
            if (kin.Count > 0) cb.Add("Đang cộng " + So(kin.Values.Sum()) + " m nét kín trên layer ống, dây (coi là mạch vòng): " + string.Join("; ", kin.OrderByDescending(x => x.Value).Take(8).Select(x => x.Key + " " + So(x.Value) + " m").ToArray()) + ". Là khung, ký hiệu vẽ nhờ layer ống thì chuyển layer rồi bóc lại.");
            List<DiemKl> dau = new List<DiemKl>(), le = KL_DauNgoaiOng(g, tc, dau);
            if (le.Count >= 5 && le.Count >= 0.1 * dau.Count) cb.Add(le.Count + " trong " + dau.Count + " đầu phun không nằm trên ống nào đã đếm: ống ở đó có thể vẽ trên layer khác, nằm trong xref, hoặc chưa vẽ. Có vẽ thì gán layer ở thẻ Layer.");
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
