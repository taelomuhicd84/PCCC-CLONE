// Nền mô phỏng trên mặt bằng (phép tính 14, 17, 18): phòng, vách, tia bị chặn, lưới điểm, thống kê, đường đồng mức, thang màu. File THUẦN.
// Toạ độ mọi chỗ: mét, gốc cục bộ của mặt bằng (MatBangMp.GocX, GocY cộng vào thì ra WCS mét).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.MoPhong
{
    /// LoMo: ô trống không cửa, chỉ dùng ở CuaMp; không có vách loại này.
    [Flags]
    public enum LoaiVach { Tuong = 1, Cua = 2, Kinh = 4, LoMo = 8, TatCa = 7 }

    public class PhongMp
    {
        public string Ten = "", LyDoBo = "";                            // LyDoBo: khác rỗng = bộ nhận vùng xếp ngoài (buồng thang, giếng thang máy, WC, hộp kỹ thuật...)
        public List<double[]> Bien = new List<double[]>();              // {x, y}, không lặp đỉnh đầu
        public List<List<double[]>> Lo = new List<List<double[]>>();
        public bool HanhLang;                                           // theo tên hoặc theo hình
        public bool TenMay;                                             // tên "Buồng thang" do máy đặt theo hình, bản vẽ không ghi chữ nào
        public double RanhHo;                                           // m ranh không tựa vào tường, cửa, ô mở nào đọc được: tia đi qua chỗ đó như chỗ trống

        public double A() { return Math.Abs(DienTich(Bien)) - Lo.Sum(l => Math.Abs(DienTich(l))); }
        public bool Trong(double x, double y) { return TrongDaGiac(Bien, x, y) && !Lo.Exists(l => TrongDaGiac(l, x, y)); }
        public double ToiRanh(double x, double y) { double[] c; return ToiRanh(x, y, out c); }

        /// gan: {x, y, ux, uy} chỗ gần nhất trên ranh (kể cả ranh lỗ) và phương của cạnh đó.
        public double ToiRanh(double x, double y, out double[] gan)
        {
            double tot = double.MaxValue; gan = null;
            foreach (List<double[]> v in new List<List<double[]>>(Lo) { Bien })
                for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
                {
                    double dx = v[i][0] - v[j][0], dy = v[i][1] - v[j][1], l2 = dx * dx + dy * dy;
                    if (l2 < 1e-12) continue;
                    double t = Math.Max(0, Math.Min(1, ((x - v[j][0]) * dx + (y - v[j][1]) * dy) / l2)), px = v[j][0] + t * dx, py = v[j][1] + t * dy;
                    double d = Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
                    if (d < tot) { tot = d; double l = Math.Sqrt(l2); gan = new double[] { px, py, dx / l, dy / l }; }
                }
            return tot;
        }

        /// Thiết bị gắn tường hay vẽ ngay trên nét tường: dời vào trong phòng, cách ranh ít nhất cach, để tia không bị chính tường đó chặn.
        public double[] KeoVao(double x, double y, double cach)
        {
            double[] g;
            bool trong = Trong(x, y);
            if (ToiRanh(x, y, out g) >= cach && trong || g == null) return new double[] { x, y };
            foreach (int s in new int[] { 1, -1 })
            {
                double[] p = { g[0] - s * g[3] * cach, g[1] + s * g[2] * cach };
                if (Trong(p[0], p[1])) return p;
            }
            // Chỗ gần nhất là góc phòng: xoè quanh góc tìm hướng vào trong
            for (int k = 0; k < 16; k++)
            {
                double[] p = { g[0] + 1.5 * cach * Math.Cos(k * Math.PI / 8 + 0.2), g[1] + 1.5 * cach * Math.Sin(k * Math.PI / 8 + 0.2) };
                if (Trong(p[0], p[1])) return p;
            }
            return new double[] { x, y };
        }

        public static double DienTich(List<double[]> d)
        {
            double s = 0;
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++) s += d[j][0] * d[i][1] - d[i][0] * d[j][1];
            return s / 2;
        }

        public static bool TrongDaGiac(List<double[]> d, double x, double y)
        {
            bool trong = false;
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                if ((d[i][1] > y) != (d[j][1] > y) && x < d[i][0] + (y - d[i][1]) * (d[j][0] - d[i][0]) / (d[j][1] - d[i][1])) trong = !trong;
            return trong;
        }
    }

    /// Cửa, cửa sổ, ô trống giữa hai phòng hoặc ra ngoài.
    public class CuaMp
    {
        public LoaiVach Loai;                                           // Cua, Kinh (cửa sổ, vách kính), LoMo
        public double X, Y, Rong, Ux, Uy;                               // giữa ô, bề rộng thông thuỷ giữa hai má tường (m), phương dọc ô
        public int A = -1, B = -1;                                      // chỉ số phòng hai bên trong MatBangMp.Phong; -1 = ngoài mọi phòng
        public bool Chac = true;                                        // false: có nét chắn ngang nhưng không chắc là cửa, đang coi là cửa đóng
        public int MoVe = -2;                                           // cánh mở về phía phòng nào (chỉ số phòng, -1 = ra ngoài); -2 = không đọc được
        public double Canh = double.NaN;                                // m, cánh lớn nhất đọc được; nhỏ hơn hẳn Rong là cửa hai cánh
        public int BanLe;                                               // bản lề ở đầu nào của ô theo phương (Ux, Uy): 1, -1; 0 = không đọc được, hoặc cửa hai cánh
        public List<double[]> La = new List<double[]>();                // từng cánh đọc được chỗ đóng {bản lề, đầu cánh}: m dọc ô theo (Ux, Uy), tính từ giữa ô
    }

    /// Kin: đa giác có lỗ (dải tường, cột, ô cửa); không kín: đường gấp khúc (vách mỏng, cửa không má).
    public class Vach
    {
        public LoaiVach Loai; public bool Kin;
        public bool To;                                                 // tường, cột đọc từ hatch: chắc là khối đặc
        public List<List<double[]>> Vong = new List<List<double[]>>();
        public Vach() { }
        public Vach(LoaiVach loai, bool kin, params double[][] dinh) { Loai = loai; Kin = kin; Vong.Add(dinh.ToList()); }
    }

    /// Một lần tia đi qua vách: từ Vao tới Ra (m, tính từ đầu tia). Hai khối chạm nhau, chồng nhau cùng loại đã gộp làm một.
    public class CatVach { public LoaiVach Loai; public double Vao, Ra; }

    /// Mọi vách của một mặt bằng, tìm bằng lưới ô. Không dùng chung giữa nhiều luồng.
    public class CoVach
    {
        const double EPS = 0.001;                                       // m: cắt sát đầu tia thì không tính (nguồn, điểm đo nằm ngay mặt tường)
        const double LIEN = 0.02;                                       // m: hai khối tường hở nhau dưới thế là một bức tường
        public readonly List<Vach> Ds;
        readonly List<double[]> canh = new List<double[]>();            // {x1, y1, x2, y2}
        readonly List<int> cua = new List<int>();                       // cạnh -> vách
        readonly List<double[]> hop = new List<double[]>();             // hộp bao từng vách
        readonly double x0, y0, o = 1; readonly int nx, ny; readonly List<int>[] luoi; int[] dau; int luot;

        public CoVach(List<Vach> ds)
        {
            Ds = ds;
            double x1, y1; x0 = y0 = double.MaxValue; x1 = y1 = double.MinValue;
            for (int k = 0; k < ds.Count; k++)
            {
                double[] h = { double.MaxValue, double.MaxValue, double.MinValue, double.MinValue };
                foreach (List<double[]> v in ds[k].Vong)
                    for (int i = ds[k].Kin ? 0 : 1; i < v.Count; i++)
                    {
                        double[] a = v[i == 0 ? v.Count - 1 : i - 1], b = v[i];
                        canh.Add(new double[] { a[0], a[1], b[0], b[1] }); cua.Add(k);
                        h[0] = Math.Min(h[0], Math.Min(a[0], b[0])); h[1] = Math.Min(h[1], Math.Min(a[1], b[1])); h[2] = Math.Max(h[2], Math.Max(a[0], b[0])); h[3] = Math.Max(h[3], Math.Max(a[1], b[1]));
                    }
                hop.Add(h); x0 = Math.Min(x0, h[0]); y0 = Math.Min(y0, h[1]); x1 = Math.Max(x1, h[2]); y1 = Math.Max(y1, h[3]);
            }
            dau = new int[canh.Count];
            if (canh.Count == 0) { x0 = y0 = 0; luoi = new List<int>[0]; return; }
            o = Math.Max(1, Math.Sqrt((x1 - x0) * (y1 - y0) / 250000));
            nx = (int)((x1 - x0) / o) + 1; ny = (int)((y1 - y0) / o) + 1; luoi = new List<int>[nx * ny];
            for (int c = 0; c < canh.Count; c++)
            {
                double[] d = canh[c];
                for (int i = Cot(Math.Min(d[0], d[2])); i <= Cot(Math.Max(d[0], d[2])); i++)
                    for (int j = Hang(Math.Min(d[1], d[3])); j <= Hang(Math.Max(d[1], d[3])); j++) (luoi[j * nx + i] ?? (luoi[j * nx + i] = new List<int>())).Add(c);
            }
        }
        int Cot(double x) { return (int)Math.Max(0, Math.Min(nx - 1, Math.Floor((x - x0) / o))); }
        int Hang(double y) { return (int)Math.Max(0, Math.Min(ny - 1, Math.Floor((y - y0) / o))); }

        /// Gọi gap(cạnh, khoảng cách từ đầu tia) cho từng cạnh bị cắt; gap trả true thì dừng.
        void Tia(double ax, double ay, double bx, double by, LoaiVach loai, Func<int, double, bool> gap)
        {
            double dx = bx - ax, dy = by - ay, dai = Math.Sqrt(dx * dx + dy * dy);
            if (dai <= 2 * EPS || canh.Count == 0) return;
            luot++;
            int i1 = Cot(Math.Min(ax, bx) - EPS), i2 = Cot(Math.Max(ax, bx) + EPS);
            for (int i = i1; i <= i2; i++)
            {
                // Khoảng y của tia trong cột ô này
                double ya = Math.Min(ay, by), yb = Math.Max(ay, by);
                if (i2 > i1)
                {
                    double t1 = (x0 + i * o - EPS - ax) / dx, t2 = (x0 + (i + 1) * o + EPS - ax) / dx;
                    if (t1 > t2) { double z = t1; t1 = t2; t2 = z; }
                    t1 = i == (dx > 0 ? i1 : i2) ? 0 : Math.Max(0, Math.Min(1, t1)); t2 = i == (dx > 0 ? i2 : i1) ? 1 : Math.Max(0, Math.Min(1, t2));
                    ya = Math.Min(ay + t1 * dy, ay + t2 * dy); yb = Math.Max(ay + t1 * dy, ay + t2 * dy);
                }
                for (int j = Hang(ya - EPS); j <= Hang(yb + EPS); j++)
                {
                    List<int> ds = luoi[j * nx + i];
                    if (ds == null) continue;
                    foreach (int c in ds)
                    {
                        if (dau[c] == luot) continue;
                        dau[c] = luot;
                        if ((Ds[cua[c]].Loai & loai) == 0) continue;
                        double[] e = canh[c];
                        double s1 = dx * (e[1] - ay) - dy * (e[0] - ax), s2 = dx * (e[3] - ay) - dy * (e[2] - ax);
                        if ((s1 > 0) == (s2 > 0)) continue;             // nửa mở: đi qua đúng đỉnh chung chỉ tính một cạnh
                        double w = s1 / (s1 - s2), t = ((e[0] + w * (e[2] - e[0]) - ax) * dx + (e[1] + w * (e[3] - e[1]) - ay) * dy) / dai;
                        if (t > EPS && t < dai - EPS && gap(c, t)) return;
                    }
                }
            }
        }

        /// Tia có bị vách loại đó chặn không.
        public bool BiChan(double ax, double ay, double bx, double by, LoaiVach loai = LoaiVach.TatCa)
        {
            bool chan = false;
            Tia(ax, ay, bx, by, loai, (c, t) => chan = true);
            return chan;
        }

        /// Các vách tia đi qua, theo thứ tự từ a. Một bức tường nhiều khối, nhiều nét chỉ tính một lần.
        public List<CatVach> Cat(double ax, double ay, double bx, double by, LoaiVach loai = LoaiVach.TatCa)
        {
            SortedDictionary<int, List<double>> theo = new SortedDictionary<int, List<double>>();
            Tia(ax, ay, bx, by, loai, delegate(int c, double t)
            {
                List<double> l; if (!theo.TryGetValue(cua[c], out l)) theo[cua[c]] = l = new List<double>();
                l.Add(t); return false;
            });
            double dai = Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
            List<CatVach> tho = new List<CatVach>(), kq = new List<CatVach>();
            foreach (KeyValuePair<int, List<double>> p in theo)
            {
                List<double> l = p.Value; Vach v = Ds[p.Key]; l.Sort();
                if (!v.Kin) { foreach (double t in l) tho.Add(new CatVach { Loai = v.Loai, Vao = t, Ra = t }); continue; }
                double e = 2 * EPS / dai;                               // số lần cắt lẻ: một đầu tia nằm trong khối
                if (l.Count % 2 == 1) { if (Chua(v, ax + (bx - ax) * e, ay + (by - ay) * e)) l.Insert(0, 0); else l.Add(dai); }
                for (int i = 0; i + 1 < l.Count; i += 2) tho.Add(new CatVach { Loai = v.Loai, Vao = l[i], Ra = l[i + 1] });
            }
            foreach (CatVach c in tho.OrderBy(x => x.Vao))
            {
                CatVach t = kq.FindLast(x => x.Loai == c.Loai);
                if (t != null && c.Vao <= t.Ra + LIEN) t.Ra = Math.Max(t.Ra, c.Ra); else kq.Add(c);
            }
            return kq;
        }

        static bool Chua(Vach v, double x, double y) { bool k = false; foreach (List<double[]> d in v.Vong) if (PhongMp.TrongDaGiac(d, x, y)) k = !k; return k; }

        /// Điểm nằm trong ruột tường, cột; loai: tính cả ô cửa, ô kính.
        public bool TrongTuong(double x, double y, LoaiVach loai = LoaiVach.Tuong)
        {
            for (int k = 0; k < Ds.Count; k++)
                if (Ds[k].Kin && (Ds[k].Loai & loai) != 0 && x >= hop[k][0] && x <= hop[k][2] && y >= hop[k][1] && y <= hop[k][3] && Chua(Ds[k], x, y)) return true;
            return false;
        }

        /// Có nét vách nào cách điểm không quá r.
        public bool Gan(double x, double y, double r)
        {
            if (canh.Count == 0 || x < x0 - r || y < y0 - r || x > x0 + nx * o + r || y > y0 + ny * o + r) return false;
            for (int i = Cot(x - r); i <= Cot(x + r); i++)
                for (int j = Hang(y - r); j <= Hang(y + r); j++)
                    foreach (int c in luoi[j * nx + i] ?? new List<int>())
                    {
                        double[] e = canh[c]; double dx = e[2] - e[0], dy = e[3] - e[1], l2 = dx * dx + dy * dy;
                        double t = l2 < 1e-12 ? 0 : Math.Max(0, Math.Min(1, ((x - e[0]) * dx + (y - e[1]) * dy) / l2)), px = e[0] + t * dx - x, py = e[1] + t * dy - y;
                        if (px * px + py * py <= r * r) return true;
                    }
            return false;
        }
    }

    /// Thiết bị trên mặt bằng, dấu trên bản đồ.
    public class TbMp
    {
        public string Ma = "", Ten = "", Nhan = "";                     // Ten: chữ trong chú giải, rỗng thì ghi Ma
        public double X, Y;                                             // chỗ vẽ trên bản vẽ
        public double Xt, Yt;                                           // chỗ đem tính: đã kéo khỏi mặt tường vào trong phòng
        public int Phong = -1;                                          // chỉ số trong MatBangMp.Phong; -1 = không thuộc phòng nào
        public bool Ngo;                                                // nằm giữa tường hai phòng: không chắc thuộc phòng nào
        public int Kieu; public Color Mau = Color.Red;                  // hình trên ảnh: 0 tròn, 1 vuông, 2 tam giác, 3 dấu X (điểm xấu nhất; chỉ kiểu này vẽ thêm lên bản vẽ)
    }

    /// Một mặt bằng (một tầng) quét từ bản vẽ.
    public class MatBangMp
    {
        public string Ten = "", Chu = ""; public int SoTang = 1;        // Ten: "T3", "HAM1", "" = không đọc được; Chu: tên mặt bằng nguyên văn; SoTang: mặt bằng dùng cho mấy tầng
        public double GocX, GocY, M = 1;                                // gốc cục bộ (WCS, m); m trên một đơn vị bản vẽ
        public double[] H;                                              // cửa sổ {x0, y0, x1, y1}, WCS, đơn vị bản vẽ
        public List<PhongMp> Phong = new List<PhongMp>();
        public List<CuaMp> Cua = new List<CuaMp>();
        public CoVach Vach = new CoVach(new List<Vach>()), Bac = new CoVach(new List<Vach>()); // Bac: nét bậc thang, không phải mặt tường
        public List<Vach> Roi = new List<Vach>();                       // hình nhỏ không tô đứng rời giữa phòng: coi là bàn ghế, có thể là cột
        public List<TbMp> Tb = new List<TbMp>();
        public List<double[]> VeNgoai = new List<double[]>();            // {x, y}: giữa từng vế thang nằm ngoài mọi vùng
        public List<string> LuuY = new List<string>();
        /// Câu lúc quét (nền chung và lệnh của từng phép tính viết) nói có chỗ chưa tính hoặc đọc chưa chắc: còn câu nào thì không được kết luận ĐẠT. Chỉ kể câu người dùng sửa được: kiến trúc nằm trong block, cửa chưa chắc (đang coi là đóng, thiên an toàn) thì chỉ ghi ở lưu ý.
        static readonly Regex CHUA_TINH = new Regex(@"(chưa|không) tính\b(?! là tường)|chưa thuộc vùng nào|dựng thêm|nằm ngoài mọi phòng|không tựa vào tường|đã trừ \d+ buồng|chưa chắc là buồng thang|khối kề bậc thang", RegexOptions.IgnoreCase);
        public static List<string> ChuaTinh(IEnumerable<string> luuY) { return luuY.Where(s => CHUA_TINH.IsMatch(s)).ToList(); }
        public int PhongTai(double x, double y) { return Phong.FindIndex(p => p.Trong(x, y)); }

        /// Gán Phong, Ngo, Xt, Yt. Thiết bị ngoài mọi phòng quá xa (m) thì để Phong = -1. Điểm tính không ra khỏi được ruột tường, cột thì để nguyên: Vach.TrongTuong(Xt, Yt, TatCa) còn đúng, phải báo.
        public void GanPhong(TbMp t, double cach = 0.05, double xa = 0.5)
        {
            t.Xt = t.X; t.Yt = t.Y; t.Ngo = false; t.Phong = PhongTai(t.X, t.Y);
            if (t.Phong < 0)
            {
                double d1 = xa + 1e-9, d2 = double.MaxValue;
                for (int i = 0; i < Phong.Count; i++)
                {
                    double d = Phong[i].ToiRanh(t.X, t.Y);
                    if (d <= d1) { if (t.Phong >= 0) d2 = d1; d1 = d; t.Phong = i; } else d2 = Math.Min(d2, d);
                }
                if (t.Phong < 0) return;
                t.Ngo = d2 - d1 <= 0.05;
            }
            else t.Ngo = Vach.TrongTuong(t.X, t.Y, LoaiVach.TatCa) && Phong.Where((q, i) => i != t.Phong).Any(q => q.ToiRanh(t.X, t.Y) <= 0.025); // vùng vẽ theo tim tường, thiết bị ngay đường tim
            double[] p = Phong[t.Phong].KeoVao(t.X, t.Y, cach); t.Xt = p[0]; t.Yt = p[1];
            if (!Vach.TrongTuong(t.Xt, t.Yt, LoaiVach.TatCa)) return;
            // Ký hiệu lấn vào cột, vùng vẽ theo tim tường: ra chỗ trống gần nhất của phòng, cách mặt khối cach. 1 m: hơn nửa cạnh cột lớn nhất bộ nhận vùng nhận
            for (int r = 1; r <= 100; r++)
                for (int k = 0; k < 48; k++)
                {
                    double x = p[0] + r * 0.01 * Math.Cos(k * Math.PI / 24), y = p[1] + r * 0.01 * Math.Sin(k * Math.PI / 24);
                    if (!Phong[t.Phong].Trong(x, y) || Vach.Gan(x, y, cach - 1e-6) || Vach.TrongTuong(x, y, LoaiVach.TatCa)) continue;
                    t.Xt = x; t.Yt = y; return;
                }
        }

        /// Hàm "thiết bị i thấy điểm (x, y)" cho lõi tính: tia từ (Xt, Yt) không bị vách loại chan nào cắt.
        public Func<int, double, double, bool> Thay(IList<TbMp> tb, LoaiVach chan = LoaiVach.TatCa)
        {
            return (i, x, y) => !Vach.BiChan(tb[i].Xt, tb[i].Yt, x, y, chan);
        }

        /// Hàm "tổng suy giảm từ thiết bị i tới điểm (x, y) qua các vách" cho lõi tính. giam: suy giảm của một lần qua vách, dB; chặn hẳn thì trả dương vô cực. Không qua vách nào ⇒ 0.
        public Func<int, double, double, double> Giam(IList<TbMp> tb, Func<CatVach, double> giam)
        {
            return (i, x, y) => Vach.Cat(tb[i].Xt, tb[i].Yt, x, y).Sum(giam);
        }
    }

    /// Mảng tô cùng một bậc màu, m.
    public class OMau { public double X0, Y0, X1, Y1; public int Bac; }

    /// Lưới ô vuông của một phòng; điểm tính ở tâm ô, lưới cân giữa hộp bao phòng.
    public class LuoiDiem
    {
        const int DIEM_MAX = 40000, O_MAX = 400000;                     // điểm trong phòng; ô của hộp bao (chỉ để khỏi tốn RAM: hành lang chữ H, hành lang vòng phần lớn là ô trống)
        public PhongMp P; public double X0, Y0, Buoc; public int Nx, Ny;
        public bool[] Trong;                                            // ô j·Nx + i có tâm nằm trong phòng, ngoài ruột tường, cột
        public double[] Cach;                                           // m từ tâm ô tới ranh phòng (kể cả ranh lỗ)

        /// Phòng quá lớn thì tự nới bước cho không quá khoảng 40.000 điểm trong phòng, 400.000 ô hộp bao: đọc lại Buoc.
        public LuoiDiem(PhongMp p, double buoc, CoVach vach = null)
        {
            if (!(buoc > 0) || p.Bien.Count < 3) throw new ArgumentException("lưới điểm: bước phải lớn hơn 0, phòng phải có từ 3 đỉnh");
            P = p;
            double x0 = p.Bien.Min(q => q[0]), x1 = p.Bien.Max(q => q[0]), y0 = p.Bien.Min(q => q[1]), y1 = p.Bien.Max(q => q[1]);
            Buoc = Math.Max(buoc, Math.Sqrt(Math.Max(p.A() / DIEM_MAX, (x1 - x0) * (y1 - y0) / O_MAX)));
            Nx = Math.Max(1, (int)Math.Ceiling((x1 - x0) / Buoc - 1e-6)); Ny = Math.Max(1, (int)Math.Ceiling((y1 - y0) / Buoc - 1e-6));
            X0 = (x0 + x1 - Nx * Buoc) / 2; Y0 = (y0 + y1 - Ny * Buoc) / 2;
            Trong = new bool[Nx * Ny]; Cach = new double[Nx * Ny];
            for (int k = 0; k < Trong.Length; k++)
                if (Trong[k] = p.Trong(X(k), Y(k)) && (vach == null || !vach.TrongTuong(X(k), Y(k)))) Cach[k] = p.ToiRanh(X(k), Y(k));
        }
        public double X(int k) { return X0 + (k % Nx + 0.5) * Buoc; }
        public double Y(int k) { return Y0 + (k / Nx + 0.5) * Buoc; }

        /// f(x, y) ở mọi ô trong phòng; ngoài phòng NaN. f trả -vô cực được (không nghe thấy gì), không được trả NaN.
        public double[] Tinh(Func<double, double, double> f)
        {
            double[] g = new double[Trong.Length];
            for (int k = 0; k < g.Length; k++)
            {
                g[k] = Trong[k] ? f(X(k), Y(k)) : double.NaN;
                if (Trong[k] && double.IsNaN(g[k])) throw new ArithmeticException("mô phỏng: không ra số ở điểm (" + SoVn.Viet(X(k), 2) + "; " + SoVn.Viet(Y(k), 2) + ") của " + P.Ten);
            }
            return g;
        }

        double Kep(double[] g, int k) { return Math.Max(-1e6, Math.Min(1e6, g[k])); } // vô cực không nội suy được

        /// Đường đồng mức gia = muc, nội suy thẳng giữa tâm các ô (marching squares). Đường kín thì điểm cuối trùng điểm đầu; dừng cách ranh phòng tới một ô.
        public List<List<double[]>> DongMuc(double[] gia, double muc)
        {
            // Mỗi giao điểm nằm trên một cạnh lưới: 2k = cạnh k → k+1, 2k+1 = cạnh k → k+Nx
            Dictionary<int, double[]> diem = new Dictionary<int, double[]>(); Dictionary<int, List<int>> ke = new Dictionary<int, List<int>>();
            Func<int, int, int> cat = delegate(int a, int b)
            {
                int kh = 2 * a + (b == a + 1 ? 0 : 1);
                if (!diem.ContainsKey(kh)) { double u = Kep(gia, a), v = Kep(gia, b), t = (muc - u) / (v - u); diem[kh] = new double[] { X(a) + t * (X(b) - X(a)), Y(a) + t * (Y(b) - Y(a)) }; ke[kh] = new List<int>(); }
                return kh;
            };
            Action<int, int> noi = delegate(int a, int b) { ke[a].Add(b); ke[b].Add(a); };
            for (int j = 0; j + 1 < Ny; j++)
                for (int i = 0; i + 1 < Nx; i++)
                {
                    int a = j * Nx + i, b = a + 1, d = a + Nx, c = d + 1;
                    if (!Trong[a] || !Trong[b] || !Trong[c] || !Trong[d]) continue;
                    bool A = gia[a] >= muc, B = gia[b] >= muc, C = gia[c] >= muc, D = gia[d] >= muc;
                    List<int> g = new List<int>();
                    if (A != B) g.Add(cat(a, b)); if (B != C) g.Add(cat(b, c)); if (C != D) g.Add(cat(d, c)); if (D != A) g.Add(cat(a, d));
                    if (g.Count == 2) noi(g[0], g[1]);
                    else if (g.Count == 4)                              // yên ngựa: tâm ô cùng phía với góc a thì hai góc b, d đứng riêng
                    {
                        bool giua = (Kep(gia, a) + Kep(gia, b) + Kep(gia, c) + Kep(gia, d)) / 4 >= muc;
                        if (giua == A) { noi(g[0], g[1]); noi(g[2], g[3]); } else { noi(g[3], g[0]); noi(g[1], g[2]); }
                    }
                }
            List<List<double[]>> kq = new List<List<double[]>>(); HashSet<int> xong = new HashSet<int>();
            foreach (int dau in ke.Keys.OrderBy(k => ke[k].Count == 1 ? 0 : 1).ThenBy(k => k).ToList()) // đường hở đi từ đầu mút trước
            {
                if (xong.Contains(dau)) continue;
                List<double[]> l = new List<double[]>(); int o = dau;
                while (true)
                {
                    xong.Add(o); l.Add(diem[o]);
                    int sau = ke[o].FindIndex(k => !xong.Contains(k));
                    if (sau < 0) break;
                    o = ke[o][sau];
                }
                if (l.Count > 2 && ke[o].Contains(dau)) l.Add(diem[dau]);
                if (l.Count > 1) kq.Add(l);
            }
            return kq;
        }

        /// Mảng tô theo bậc của thang màu, chia mỗi ô thành chia × chia ở chỗ đổi bậc và sát ranh phòng, đã gộp thành hình chữ nhật.
        public List<OMau> MangMau(double[] gia, ThangMau thang, int chia = 4)
        {
            int[] bac = new int[Trong.Length];
            for (int k = 0; k < bac.Length; k++) bac[k] = Trong[k] ? thang.Bac(gia[k]) : -1;
            bool[] deu = new bool[bac.Length];
            for (int k = 0; k < bac.Length; k++)
            {
                int i = k % Nx, j = k / Nx;
                deu[k] = true;                                          // cả vùng quanh ô ngoài phòng (-1) cũng là đều: khỏi dò từng mảnh ô trống
                for (int dj = -1; dj <= 1 && deu[k]; dj++) for (int di = -1; di <= 1; di++) if ((i + di < 0 || j + dj < 0 || i + di >= Nx || j + dj >= Ny ? -1 : bac[k + dj * Nx + di]) != bac[k]) deu[k] = false;
            }
            List<OMau> kq = new List<OMau>(); double b = Buoc / chia; int n = Nx * chia;
            Dictionary<long, OMau> tren = new Dictionary<long, OMau>();
            for (int j = 0; j < Ny * chia; j++)
            {
                Dictionary<long, OMau> nay = new Dictionary<long, OMau>();
                for (int i = 0, dau = 0, mau = -1; i <= n; i++)
                {
                    int m = -1;
                    if (i < n) { int k = j / chia * Nx + i / chia; m = deu[k] ? bac[k] : BacNho(gia, thang, X0 + (i + 0.5) * b, Y0 + (j + 0.5) * b); }
                    if (m == mau && i < n) continue;
                    if (mau >= 0)
                    {
                        long kh = ((long)dau * (n + 1) + i) * 64 + mau; OMau x;
                        if (tren.TryGetValue(kh, out x)) x.Y1 = Y0 + (j + 1) * b;
                        else kq.Add(x = new OMau { X0 = X0 + dau * b, X1 = X0 + i * b, Y0 = Y0 + j * b, Y1 = Y0 + (j + 1) * b, Bac = mau });
                        nay[kh] = x;
                    }
                    dau = i; mau = m;
                }
                tren = nay;
            }
            return kq;
        }

        /// Bậc màu ở một điểm bất kỳ: nội suy bốn tâm ô quanh nó, bỏ ô ngoài phòng. Không có ô nào trong phòng ở gần ⇒ -1.
        int BacNho(double[] gia, ThangMau thang, double x, double y)
        {
            if (!P.Trong(x, y)) return -1;
            double fx = (x - X0) / Buoc - 0.5, fy = (y - Y0) / Buoc - 0.5, tong = 0, nang = 0;
            int i0 = (int)Math.Floor(fx), j0 = (int)Math.Floor(fy);
            for (int j = j0; j <= j0 + 1; j++)
                for (int i = i0; i <= i0 + 1; i++)
                {
                    if (i < 0 || j < 0 || i >= Nx || j >= Ny || !Trong[j * Nx + i]) continue;
                    double w = (1 - Math.Abs(fx - i)) * (1 - Math.Abs(fy - j)) + 1e-9;
                    tong += w * Kep(gia, j * Nx + i); nang += w;
                }
            return nang > 0 ? thang.Bac(tong / nang) : -1;
        }
    }

    public class ThongKe
    {
        public int SoDiem; public double Min = double.NaN, Tb = double.NaN, Max = double.NaN, XMin, YMin, XMax, YMax;

        /// Chỉ các điểm cách ranh phòng từ vien trở lên, và loc(x, y) đúng (nếu có). SoDiem = 0 (phòng hẹp hơn hai lần vien) ⇒ các số NaN: người gọi phải báo, không được coi là đạt.
        /// Dải còn lại sau khi bỏ viền mà hẹp hơn l.Buoc (hành lang rộng dưới 2·vien + Buoc) thì có thể không có tâm ô nào rơi vào: sót cả nhánh mà SoDiem vẫn lớn hơn 0. Người gọi phải thu bước hoặc tự thêm điểm trên trục.
        public ThongKe(LuoiDiem l, double[] gia, double vien = 0, Func<double, double, bool> loc = null)
        {
            double tong = 0;
            for (int k = 0; k < gia.Length; k++)
            {
                if (!l.Trong[k] || l.Cach[k] < vien - 1e-9 || loc != null && !loc(l.X(k), l.Y(k))) continue;
                if (SoDiem == 0 || gia[k] < Min) { Min = gia[k]; XMin = l.X(k); YMin = l.Y(k); }
                if (SoDiem == 0 || gia[k] > Max) { Max = gia[k]; XMax = l.X(k); YMax = l.Y(k); }
                tong += gia[k]; SoDiem++;
            }
            if (SoDiem > 0) Tb = tong / SoDiem;
        }
    }

    /// Bậc i: từ Nguong[i-1] (kể cả) tới dưới Nguong[i].
    public class ThangMau
    {
        public double[] Nguong; public Color[] Mau; public string DonVi = "";

        /// dat: ngưỡng phải đạt (là một trong các Nguong); dưới nó tô đỏ tới cam, từ nó trở lên vàng nhạt, xanh lá tới xanh dương. tran: từ ngưỡng này trở lên là quá mức cho phép, tô tím.
        public ThangMau(double[] nguong, double dat, string donVi, double tran = double.NaN)
        {
            Nguong = (double[])nguong.Clone(); Array.Sort(Nguong); DonVi = donVi;
            int n = Nguong.Length + 1, duoi = Nguong.Count(x => x <= dat + 1e-9), tren = n - duoi - Nguong.Count(x => x >= tran - 1e-9); // NaN: không có trần
            Mau = new Color[n];
            for (int i = 0; i < n; i++)
                Mau[i] = i < duoi ? Tron(duoi == 1 ? 0.4 : (double)i / (duoi - 1), Color.FromArgb(214, 69, 65), Color.FromArgb(253, 190, 130))
                    : i < duoi + tren ? Tron(tren == 1 ? 0.4 : (double)(i - duoi) / (tren - 1), Color.FromArgb(238, 245, 170), Color.FromArgb(120, 200, 130), Color.FromArgb(90, 160, 215))
                    : Color.FromArgb(180, 110, 200);
        }

        static Color Tron(double t, params Color[] c)
        {
            double v = t * (c.Length - 1); int i = Math.Min(c.Length - 2, (int)v); double u = v - i; Color a = c[i], b = c[i + 1];
            return Color.FromArgb((int)(a.R + (b.R - a.R) * u), (int)(a.G + (b.G - a.G) * u), (int)(a.B + (b.B - a.B) * u));
        }

        public int Bac(double v) { int i = 0; while (i < Nguong.Length && v >= Nguong[i] - 1e-9) i++; return i; }
        public string Ten(int i)
        {
            string dv = DonVi == "" ? "" : " " + DonVi;
            if (Nguong.Length == 0) return DonVi;
            return i == 0 ? "< " + SoVn.VietGon(Nguong[0], 3) + dv : i == Nguong.Length ? "≥ " + SoVn.VietGon(Nguong[i - 1], 3) + dv : SoVn.VietGon(Nguong[i - 1], 3) + " – " + SoVn.VietGon(Nguong[i], 3) + dv;
        }
    }

    /// Kết quả mô phỏng của một phòng.
    public class KqPhongMp { public LuoiDiem Luoi; public double[] Gia; public string Nhan; /* null = tên phòng; nhiều dòng cách bằng \n */ }

    /// Một bản đồ màu: cùng dữ liệu cho ảnh PNG (AnhMoPhong) và hình trên bản vẽ (Lenh.TT_MpVe).
    public class BanDoMp
    {
        public string Ten = ""; public MatBangMp Mb; public ThangMau Thang;
        public List<KqPhongMp> Kq = new List<KqPhongMp>();
        public List<TbMp> Tb = new List<TbMp>();                        // thiết bị cần hiện, gồm cả thiết bị đề xuất và dấu điểm xấu nhất
        public List<string> GhiChu = new List<string>();                // dòng chữ dưới chú giải

        /// Hộp bao {x0, y0, x1, y1} các phòng có kết quả.
        public double[] Hop()
        {
            List<double[]> d = (Kq.Count > 0 ? Kq.Select(k => k.Luoi.P) : Mb.Phong).SelectMany(p => p.Bien).ToList();
            if (d.Count == 0) throw new InvalidOperationException("bản đồ mô phỏng không có phòng nào");
            return new double[] { d.Min(p => p[0]), d.Min(p => p[1]), d.Max(p => p[0]), d.Max(p => p[1]) };
        }
    }
}
