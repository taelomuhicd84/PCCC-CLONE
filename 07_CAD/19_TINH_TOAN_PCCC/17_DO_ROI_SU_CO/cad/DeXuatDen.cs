// Phép tính 17 — xét các điểm của một phòng theo ngưỡng, và đề xuất thêm đèn: thêm dần chỗ bù được nhiều nhất tới khi đạt, bỏ đèn thừa, rồi dời đèn cho sáng đều. File THUẦN. C# 5.
// shortcut: chọn tham lam rồi bớt từng đèn bằng cách dời các đèn còn lại, không bảo đảm số đèn ít nhất.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.DoRoi
{
    /// Một điểm trên sàn đem xét.
    public class DiemXet
    {
        public double X, Y;
        public double Can;                       // lux phải đạt ở chính điểm này; 0 = không đòi
        public bool Tim;                         // nằm trên tim đường: vào số trung bình
        public int Dai;                          // số thứ tự dải của đường rộng, từ 1; 0 = đường không phải chia dải. Mỗi dải một số trung bình riêng
        public bool Deu;                         // vào tỉ số lớn nhất / nhỏ nhất
        public bool Mep;                         // thêm ở đường viền lõi để bắt chỗ thấp nhất: không vào trung bình vùng lõi
        public bool Phinh;                       // phần đường thoát nạn phình ra ngoài mọi nhánh của tim (sảnh bên, đoạn rẽ ngắn): xét như khoảng trống
    }

    /// Kết quả xét. Các số đã làm tròn về phía bất lợi, là số đem in và đem so.
    public class KqXet
    {
        public double Tb = double.NaN;           // trung bình dọc tim; đường chia nhiều dải: của dải thấp nhất
        public double[] TbDai;                   // trung bình từng dải (chỉ số = DiemXet.Dai), chưa làm tròn; NaN = dải không có điểm
        public int DaiXau;                       // dải có trung bình Tb
        public double Min = double.NaN;          // nhỏ nhất trong các điểm có đòi độ rọi
        public double TySo = double.NaN;         // lớn nhất / nhỏ nhất; +vô cực = có chỗ 0 lux; NaN = không xét, hoặc cả phòng tối (0/0)
        public double EMax = double.NaN, EMin = double.NaN; // hai số của tỉ số, chưa làm tròn
        public double[] MaxPhan = { double.NaN, double.NaN }, MinPhan = { double.NaN, double.NaN }; // tỉ số xét riêng từng phần: 0 = tim đường hoặc vùng lõi, 1 = phần phình; EMax, EMin, TySo là của phần xấu hơn
        public bool TyPhinh;                     // phần xấu hơn là phần phình
        public int IMin = -1, SoTim, SoThieu;    // điểm xấu nhất (chỉ số trong Diem); số điểm tim; số điểm dưới ngưỡng
        public bool DatTb = true, DatMin = true, DatTySo = true;
        public bool Dat { get { return DatTb && DatMin && DatTySo; } }
    }

    public class KqDeXuat
    {
        public List<int> Chon = new List<int>(); // chỉ số trong danh sách vị trí được phép, tăng dần
        public bool Dat;
        public string LyDo = "";                 // khác rỗng khi không đạt được
        public int Luot;                         // số lượt đã thử một chỗ đặt đèn khi bớt, dời đèn
        public bool DungSom;                     // hết LUOT_MAX trước khi bớt, dời xong: giữ bộ đèn đã đạt
    }

    /// Bài toán của một phòng.
    public class BaiDen
    {
        public List<DiemXet> Diem = new List<DiemXet>();
        public double CanTb = double.NaN;        // trung bình dọc tim phải ≥ (NaN = không xét)
        public int SoDai = 1;                    // số giá trị của DiemXet.Dai
        public double TySoMax = double.NaN;      // lớn nhất / nhỏ nhất phải ≤ (NaN = không xét)
        public bool PhaiCoDen;                   // phòng bắt buộc có đèn mà chưa có cái nào: đề xuất ít nhất một

        /// e: độ rọi ở từng điểm của Diem.
        public KqXet Xet(double[] e)
        {
            KqXet k = new KqXet(); double xau = double.MaxValue; double[] tong = new double[SoDai]; int[] dem = new int[SoDai];
            for (int i = 0; i < e.Length; i++)
            {
                DiemXet d = Diem[i];
                if (d.Tim) { tong[d.Dai] += e[i]; dem[d.Dai]++; k.SoTim++; }
                if (d.Deu) { int f = d.Phinh ? 1 : 0; k.MaxPhan[f] = double.IsNaN(k.MaxPhan[f]) ? e[i] : Math.Max(k.MaxPhan[f], e[i]); k.MinPhan[f] = double.IsNaN(k.MinPhan[f]) ? e[i] : Math.Min(k.MinPhan[f], e[i]); }
                if (!(d.Can > 0)) continue;
                if (e[i] / d.Can < xau) { xau = e[i] / d.Can; k.IMin = i; k.Min = TinhDoRoi.Xuong(e[i], 2); }
                if (TinhDoRoi.Xuong(e[i], 2) < d.Can - 1e-9) k.SoThieu++;
            }
            k.DatMin = k.SoThieu == 0;
            k.TbDai = tong.Select((t, i) => dem[i] > 0 ? t / dem[i] : double.NaN).ToArray();
            if (k.SoTim > 0)
            {
                k.DaiXau = Array.IndexOf(k.TbDai, k.TbDai.Where(t => !double.IsNaN(t)).Min());
                k.Tb = TinhDoRoi.Xuong(k.TbDai[k.DaiXau], 2); k.DatTb = double.IsNaN(CanTb) || k.Tb >= CanTb - 1e-9;
            }
            k.TyPhinh = double.IsNaN(k.MaxPhan[0]) || k.MaxPhan[1] > 0 && !(k.MaxPhan[1] * k.MinPhan[0] <= k.MaxPhan[0] * k.MinPhan[1]); // max1 / min1 > max0 / min0, không chia cho 0
            k.EMax = k.MaxPhan[k.TyPhinh ? 1 : 0]; k.EMin = k.MinPhan[k.TyPhinh ? 1 : 0];
            if (k.EMax > 0 && !double.IsNaN(TySoMax)) { k.TySo = k.EMin > 0 ? TinhDoRoi.Len(k.EMax / k.EMin, 1) : double.PositiveInfinity; k.DatTySo = k.TySo <= TySoMax + 1e-9; }
            return k;
        }
    }

    public static class DeXuatDen
    {
        const int DIEM_MAX = 500, VI_TRI_MAX = 200, LUOT_MAX = 1000000; // cỡ bảng tính trước khi chọn; xét đạt hay không luôn trên mọi điểm

        /// e0: độ rọi do đèn đang có, theo thứ tự b.Diem. viTri: chỗ được phép đặt đèn {x, y}. eCua(i, x, y): độ rọi đèn đặt ở viTri[i] gây ra tại (x, y), bị chắn thì 0. soMax: số đèn thêm tối đa.
        public static KqDeXuat Tim(BaiDen b, double[] e0, List<double[]> viTri, Func<int, double, double, double> eCua, int soMax)
        {
            KqDeXuat kq = new KqDeXuat(); double[] e = (double[])e0.Clone(); int n = e.Length;
            List<int> vt = Thua(viTri, VI_TRI_MAX), xet = Thua(b.Diem.Select(d => new double[] { d.X, d.Y }).ToList(), DIEM_MAX);
            Dictionary<int, double[]> bang = new Dictionary<int, double[]>(); // vị trí -> độ rọi tại các điểm trong xet
            Dictionary<int, double[]> du = new Dictionary<int, double[]>();   // vị trí đã thử đặt -> độ rọi tại mọi điểm
            foreach (int v in vt) bang[v] = xet.Select(i => eCua(v, b.Diem[i].X, b.Diem[i].Y)).ToArray();
            Func<int, double[]> ca = v => { double[] t; if (!du.TryGetValue(v, out t)) du[v] = t = b.Diem.Select(d => eCua(v, d.X, d.Y)).ToArray(); return t; }; // mỗi chỗ chỉ dò tia một lần
            KqXet k = b.Xet(e); int lan = 0;
            while (!k.Dat || b.PhaiCoDen && kq.Chon.Count == 0)
            {
                if (vt.Count == 0) { kq.LyDo = "không có chỗ nào được phép đặt đèn"; break; }
                if (kq.Chon.Count >= soMax) { kq.LyDo = "đã thêm " + soMax + " đèn vẫn chưa đạt"; break; }
                int chon = -1; double tot = 0;
                foreach (int v in vt)
                {
                    if (kq.Chon.Contains(v)) continue;
                    double loi = Loi(b, k, e, xet, bang[v]);
                    if (loi > tot * (1 + 1e-9) + 1e-9) { tot = loi; chon = v; } // bằng nhau: giữ chỗ đứng trước theo toạ độ
                }
                if (chon < 0)
                {
                    // Điểm thiếu có thể nằm ngoài các điểm đã lấy thưa: thêm vào rồi chọn lại
                    if (++lan > 4 || !ThemDiem(b, k, e, eCua, vt, xet, bang)) { kq.LyDo = "còn " + ConThieu(b, k, e) + " mà không chỗ đặt đèn nào được phép chiếu thêm tới"; break; }
                    continue;
                }
                double[] g = ca(chon);
                for (int i = 0; i < n; i++) e[i] += g[i];
                kq.Chon.Add(chon); k = b.Xet(e);
            }
            kq.Dat = kq.LyDo.Length == 0;
            // Bỏ đèn thừa: đèn góp ít nhất trước
            bool bo = kq.Dat;
            while (bo)
            {
                bo = false;
                if (b.PhaiCoDen && kq.Chon.Count == 1) break;
                foreach (int v in kq.Chon.OrderBy(v => Math.Round(du[v].Sum(), 6)).ThenBy(v => viTri[v][0]).ThenBy(v => viTri[v][1]).ToList())
                {
                    double[] t = Cong(e0, kq.Chon.Where(x => x != v), ca);
                    if (!b.Xet(t).Dat) continue;
                    kq.Chon.Remove(v); bo = true; break;
                }
            }
            // Bớt thêm: bỏ một đèn rồi dời từng đèn còn lại tới chỗ bù được nhiều nhất; đủ thì giữ, không đủ thì trả lại bộ cũ.
            // Hết bớt được thì dời cho sáng đều rồi thử bớt lại: xuất phát từ bộ đã đều có khi bỏ thêm được đèn
            for (bool deu = false; kq.Dat; )
            {
                List<int> it = null; // thử bỏ từng đèn trong mấy đèn góp ít nhất: mỗi cách bỏ cho một bộ xuất phát khác
                for (int bo1 = 0; bo1 < BO_MAX && bo1 < kq.Chon.Count && kq.Chon.Count > 1 && it == null; bo1++) it = Bot(b, e0, kq, bo1, viTri, eCua, ca, vt, xet, bang);
                if (it == null && (deu || kq.DungSom)) break;
                kq.Chon = it ?? Trai(b, e0, kq, ca, vt, xet, bang); deu = it == null;
            }
            kq.Chon.Sort();
            return kq;
        }

        /// Giữ số đèn, dời từng đèn tới chỗ làm các điểm tối sáng hơn. Không có bước này thì trong mọi chỗ cùng đạt, đèn rơi vào chỗ đứng đầu theo toạ độ: góc phòng, sát đèn đã có.
        static List<int> Trai(BaiDen b, double[] e0, KqDeXuat kq, Func<int, double[]> ca, List<int> vt, List<int> xet, Dictionary<int, double[]> bang)
        {
            List<int> ds = kq.Chon.ToList(); bool doi = true;
            for (int vong = 0; vong < VONG_MAX && doi; vong++)
            {
                doi = false;
                for (int i = 0; i < ds.Count && !Het(kq, vt.Count); i++)
                {
                    double[] nen = Nen(e0, xet, bang, ds, i); double nay = Kem(b, xet, nen, bang[ds[i]]);
                    foreach (int v in vt)
                    {
                        if (ds.Contains(v)) continue;
                        double t = Kem(b, xet, nen, bang[v]);
                        if (t > nay * (1 + 1e-6)) { nay = t; ds[i] = v; doi = true; }
                    }
                }
            }
            return b.Xet(Cong(e0, ds, ca)).Dat ? ds : kq.Chon; // xet chỉ là các điểm lấy thưa
        }

        /// Ghi thêm n lượt thử; true = hết trần, phải dừng.
        static bool Het(KqDeXuat kq, int n) { if (kq.Luot + n > LUOT_MAX) kq.DungSom = true; else kq.Luot += n; return kq.DungSom; }

        /// Độ rọi ở các điểm xet do đèn có sẵn và mọi đèn của ds, trừ đèn thứ tru.
        static double[] Nen(double[] e0, List<int> xet, Dictionary<int, double[]> bang, List<int> ds, int tru)
        {
            double[] nen = xet.Select(j => e0[j]).ToArray();
            for (int m = 0; m < ds.Count; m++) if (m != tru) { double[] g = bang[ds[m]]; for (int j = 0; j < nen.Length; j++) nen[j] += g[j]; }
            return nen;
        }

        /// Điểm chấm một chỗ đặt đèn g trên nền e, lớn là tốt; 0 = còn ngưỡng nào đó chưa đủ. Cộng mọi điểm, điểm càng tối càng nặng: chỉ chấm theo điểm tối nhất thì đèn không với tới điểm đó đứng yên, hai đèn kẹt cạnh nhau.
        static double Kem(BaiDen b, List<int> xet, double[] e, double[] g)
        {
            if (Thieu(b, xet, e, g, 1e-9) > 1e-9) return 0;
            double toi = 0;
            for (int j = 0; j < xet.Count; j++) { double can = b.Diem[xet[j]].Can; if (can > 0) toi += Math.Pow(can / (e[j] + g[j]), 4); }
            return 1 / toi;
        }

        /// Thêm vào xet các điểm đang thiếu mà chưa có; không còn điểm nào ⇒ false.
        static bool ThemDiem(BaiDen b, KqXet k, double[] e, Func<int, double, double, double> eCua, List<int> vt, List<int> xet, Dictionary<int, double[]> bang)
        {
            HashSet<int> da = new HashSet<int>(xet);
            List<int> thieu = Enumerable.Range(0, e.Length).Where(i => !da.Contains(i) && e[i] < Can(b, k, i) - 1e-9).ToList();
            List<int> them = Thua(thieu.Select(i => new double[] { b.Diem[i].X, b.Diem[i].Y }).ToList(), DIEM_MAX / 2).Select(j => thieu[j]).ToList();
            if (them.Count == 0) return false;
            xet.AddRange(them);
            foreach (int v in vt) bang[v] = bang[v].Concat(them.Select(i => eCua(v, b.Diem[i].X, b.Diem[i].Y))).ToArray();
            return true;
        }

        const int VONG_MAX = 15, BO_MAX = 5;     // số lượt dời tối đa cho mỗi lần bớt một đèn; số cách chọn đèn để bỏ

        /// Bộ ít hơn một đèn (bỏ đèn góp ít thứ boThu, đếm từ 0) mà vẫn đạt; không tìm được ⇒ null.
        static List<int> Bot(BaiDen b, double[] e0, KqDeXuat kq, int boThu, List<double[]> viTri, Func<int, double, double, double> eCua, Func<int, double[]> ca, List<int> vt, List<int> xet, Dictionary<int, double[]> bang)
        {
            List<int> ds = kq.Chon.OrderBy(v => Math.Round(bang[v].Sum(), 6)).ThenBy(v => viTri[v][0]).ThenBy(v => viTri[v][1]).ToList();
            ds.RemoveAt(boThu);
            double con = double.MaxValue;
            for (int vong = 0; vong < VONG_MAX; vong++)
            {
                double truoc = con;
                for (int i = 0; i < ds.Count; i++)
                {
                    if (Het(kq, vt.Count)) return null;
                    double[] nen = Nen(e0, xet, bang, ds, i);
                    con = Thieu(b, xet, nen, bang[ds[i]], double.MaxValue);
                    foreach (int v in vt)
                    {
                        if (ds.Contains(v)) continue;
                        double t = Thieu(b, xet, nen, bang[v], con);
                        if (t < con * (1 - 1e-9) - 1e-9) { con = t; ds[i] = v; }
                    }
                }
                if (con <= 1e-9)
                {
                    double[] e = Cong(e0, ds, ca);
                    KqXet k = b.Xet(e);
                    if (k.Dat) return ds;
                    if (!ThemDiem(b, k, e, eCua, vt, xet, bang)) return null;
                    con = double.MaxValue; continue;
                }
                if (!(con < truoc * (1 - 1e-6))) return null;
            }
            return null;
        }

        /// Tổng phần thiếu ở các điểm xet khi có nền e và thêm đèn g; 0 = đủ mọi ngưỡng. Đã vượt tran thì thôi cộng tiếp.
        static double Thieu(BaiDen b, List<int> xet, double[] e, double[] g, double tran)
        {
            double thieu = 0; double[] max = { 0, 0 }; double[] tong = new double[b.SoDai]; int[] tim = new int[b.SoDai];
            for (int j = 0; j < xet.Count; j++) { DiemXet d = b.Diem[xet[j]]; if (d.Deu) max[d.Phinh ? 1 : 0] = Math.Max(max[d.Phinh ? 1 : 0], e[j] + g[j]); }
            for (int j = 0; j < xet.Count && thieu < tran; j++)
            {
                DiemXet d = b.Diem[xet[j]]; double x = e[j] + g[j];
                thieu += Math.Max(0, Math.Max(d.Can, d.Deu && !double.IsNaN(b.TySoMax) ? max[d.Phinh ? 1 : 0] / b.TySoMax : 0) - x);
                if (d.Tim) { tong[d.Dai] += x; tim[d.Dai]++; }
            }
            if (thieu < tran && !double.IsNaN(b.CanTb)) for (int d = 0; d < tim.Length; d++) thieu += Math.Max(0, tim[d] * b.CanTb - tong[d]);
            return thieu;
        }

        static double[] Cong(double[] e0, IEnumerable<int> ds, Func<int, double[]> ca)
        {
            double[] t = (double[])e0.Clone();
            foreach (int v in ds) { double[] g = ca(v); for (int i = 0; i < t.Length; i++) t[i] += g[i]; }
            return t;
        }

        /// Lux nên có ở điểm i: ngưỡng của điểm, và mức kéo tỉ số lớn nhất / nhỏ nhất về trong giới hạn.
        static double Can(BaiDen b, KqXet k, int i) { return Math.Max(b.Diem[i].Can, b.Diem[i].Deu && !k.DatTySo ? k.MaxPhan[b.Diem[i].Phinh ? 1 : 0] / b.TySoMax : 0); }

        /// Phần thiếu được bù khi thêm đèn có độ rọi g tại các điểm xet.
        static double Loi(BaiDen b, KqXet k, double[] e, List<int> xet, double[] g)
        {
            double loi = 0, tong = 0; double[] them = new double[b.SoDai]; int[] tim = new int[b.SoDai];
            for (int j = 0; j < xet.Count; j++)
            {
                int i = xet[j]; double can = Can(b, k, i);
                loi += Math.Max(0, Math.Min(can, e[i] + g[j]) - e[i]); tong += g[j];
                if (b.Diem[i].Tim) { tim[b.Diem[i].Dai]++; them[b.Diem[i].Dai] += g[j]; }
            }
            if (!k.DatTb) for (int d = 0; d < tim.Length; d++) if (tim[d] > 0) loi += Math.Min(them[d], tim[d] * Math.Max(0, b.CanTb + 0.01 - TinhDoRoi.Xuong(k.TbDai[d], 2)));
            return k.Dat ? tong : loi;           // đã đạt mà vẫn vào đây: phòng bắt buộc có đèn, lấy chỗ sáng nhất
        }

        static string ConThieu(BaiDen b, KqXet k, double[] e)
        {
            return !k.DatMin ? k.SoThieu + " điểm dưới ngưỡng" : !k.DatTySo ? "tỉ số lớn nhất / nhỏ nhất vượt giới hạn" : !k.DatTb ? "trung bình dọc tim dưới ngưỡng" : "phòng chưa có đèn";
        }

        /// Lấy thưa tới không quá nMax điểm: mỗi ô vuông một điểm gần tâm ô nhất. Trả chỉ số xếp theo toạ độ, không phụ thuộc thứ tự đưa vào.
        public static List<int> Thua(List<double[]> ds, int nMax)
        {
            List<int> xep = Enumerable.Range(0, ds.Count).ToList();
            xep.Sort((a, b) => TinhDoRoi.SoDiem(ds[a], ds[b]));
            if (ds.Count <= nMax) return xep;
            double x0 = ds.Min(p => p[0]), y0 = ds.Min(p => p[1]), rong = ds.Max(p => p[0]) - x0, cao = ds.Max(p => p[1]) - y0, o = Math.Max(Math.Sqrt(rong * cao / nMax), Math.Max(rong, cao) / nMax / 2);
            if (!(o > 0)) return xep.Take(1).ToList(); // mọi điểm trùng nhau
            while (true)
            {
                Dictionary<long, int> giu = new Dictionary<long, int>(); Dictionary<long, double> xa = new Dictionary<long, double>();
                foreach (int i in xep)
                {
                    long cx = (long)((ds[i][0] - x0) / o), cy = (long)((ds[i][1] - y0) / o), kh = cy * 1000003 + cx;
                    double d = Math.Round(TinhDoRoi.Cach(ds[i], new double[] { x0 + (cx + 0.5) * o, y0 + (cy + 0.5) * o }), 9), cu;
                    if (!xa.TryGetValue(kh, out cu) || d < cu) { xa[kh] = d; giu[kh] = i; }
                }
                if (giu.Count <= nMax) return xep.Where(new HashSet<int>(giu.Values).Contains).ToList();
                o *= 1.15;
            }
        }
    }
}
