// Tờ chi tiết lắp đặt (thao tác "chi_tiet"): bút vẽ, trị số và cách chia ô. File THUẦN, không đụng AutoCAD: thử ở 04_KIEM_THU/thu_ct_thuan.ps1.
// Mọi hình tự dựng bằng mã (ChiTietBc.cs, ChiTietCc.cs), không chép khối của đơn vị nào. Toạ độ giấy: mm khi in, gốc ở góc dưới trái ô hình.
// Hình dựng trong hệ toạ độ thật (mm) qua Dat(): số kích thước đọc từ chính hình vẽ nên số với hình không lệch nhau.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TKPCCC.TinhToan;

namespace TKPCCC.ChiTiet
{
    /// Trị số của tờ chi tiết (m): khoá ct_* ở 03_DU_LIEU/bo_tri_chuong_exit.json; ô "so" của spec đè lên các khoá cho đổi.
    public class SoCt
    {
        readonly Func<string, double[]> lay; readonly double[][] treo; readonly Dictionary<string, double> doi;
        public int Cuon = 1; public bool CoiDen, TrenCua, Len = true, Xuong = true;
        public SoCt(Func<string, double[]> lay, double[][] treo, Dictionary<string, double> doi) { this.lay = lay; this.treo = treo; this.doi = doi ?? new Dictionary<string, double>(); Kiem(); }
        public double[] Day(string khoa) { return lay(khoa); }
        public double So(string khoa) { return lay(khoa)[0]; }

        /// Bảng giá treo ống: cỡ ống, khoảng cách, ty. treo = [DN nhỏ, DN lớn, m, mm].
        public string[][] Treo() { return treo.Select(t => new[] { "DN" + t[0] + (t[1] > t[0] ? "÷" + t[1] : ""), ButCt.M(t[2]), "M" + t[3] }).ToArray(); }

        /// Số cao kỹ sư đổi được: tên ô, khoá trị mặc định, khoá khoảng cho phép, điều khoản.
        static readonly string[][] DOI = {
            new[] { "nut", "ct_nut_cao", "sai", "TCVN 7568-14:2025 điều 5.10.4" }, new[] { "chuong", "ct_chuong_dat", "ct_chuong_min", "TCVN 7568-14:2025 điều 5.11.3.1.2" },
            new[] { "den_phong", "ct_chi_thi_dat", "ct_chi_thi_max", "TCVN 7568-14:2025 điều 5.11.3.2.1" }, new[] { "exit", "ct_exit_dat", "ct_exit_cao", "TCVN 13456:2022 điều 5.2.8" },
            new[] { "su_co", "ct_suco_dat", "", "" }, new[] { "hong", "ct_hong_cao", "sai", "QCVN 10:2025/BCA điều H.2.12" }, new[] { "tiep", "ct_tiep_cao", "sai", "TCVN 7336:2021 điều 5.8.11" } };
        public static string TenDoi { get { return string.Join(", ", DOI.Select(d => d[0])); } }
        static string[] Dong(string ten) { return DOI.FirstOrDefault(d => d[0] == ten); }
        public double Cao(string ten) { double v; return doi.TryGetValue(ten, out v) ? v : So(Dong(ten)[1]); }

        void Khoang(string[] d, out double a, out double b)
        {
            a = 0; b = 10; if (d[0] == "chuong") b = 3.5; if (d[2] == "") return;
            double[] q = lay(d[2] == "sai" ? d[1] : d[2]);
            if (d[2] == "sai") { a = q[0] - q[1]; b = q[0] + q[1]; }
            else if (q.Length == 2) { a = q[0]; b = q[1]; }
            else if (d[2].EndsWith("_min")) a = q[0]; else b = q[0];
        }
        void Kiem()
        {
            foreach (KeyValuePair<string, double> p in doi)
            {
                string[] d = Dong(p.Key); if (d == null) throw new Exception("\"so\" không có ô \"" + p.Key + "\"; các ô: " + TenDoi);
                double a, b; Khoang(d, out a, out b);
                if (!(p.Value >= a - 1e-9 && p.Value <= b + 1e-9)) throw new Exception("\"so\": " + p.Key + " = " + ButCt.M(p.Value) + " m ngoài khoảng " + ButCt.M(a) + " đến " + ButCt.M(b) + " m" + (d[3] == "" ? "" : " (" + d[3] + ")"));
            }
        }
    }

    public class ButCt
    {
        public const string LOP = "PCCC_SODO_CT", KC = LOP + "_KC", GACH = LOP + "_GACH", TB = LOP + "_TB", PK = LOP + "_PK", KT = LOP + "_KT", CHU = LOP + "_CHU", TRUC = LOP + "_TRUC", KHUNG = LOP + "_KHUNG";
        public const double C = 1.8; // cao chữ chú dẫn, kích thước trên giấy
        public readonly HinhPhang H = new HinhPhang();
        double ox, oy, s = 1, gx, gy;

        public ButCt()
        {
            Lop(KC, 8, 30, false); Lop(GACH, 8, 9, false); Lop(TB, 1, 35, false); Lop(PK, 5, 18, false); Lop(KT, 3, 9, false); Lop(CHU, 7, 13, false); Lop(TRUC, 8, 9, true); Lop(KHUNG, 7, 25, false);
        }
        void Lop(string ten, short mau, int net, bool dut) { LopPhang l = new LopPhang(); l.Mau = mau; l.Net = net; l.Dut = dut; H.Lop[ten] = l; }

        /// Góc ô hình trên tờ (mm giấy).
        public void Goc(double x, double y) { gx = x; gy = y; Dat(0, 0, 1); }
        /// Hệ toạ độ hình: gốc (mm giấy trong ô), s = mm giấy trên một mm thật.
        public void Dat(double x, double y, double ti) { ox = x; oy = y; s = ti; }
        public double X(double x) { return ox + x * s; }
        public double Y(double y) { return oy + y * s; }
        public static string M(double m) { return m.ToString("0.###", CultureInfo.GetCultureInfo("vi-VN")); }
        public static string Mm(double m) { return Math.Round(m * 1000).ToString("0", CultureInfo.InvariantCulture); }

        // ---------- nét ----------
        NetPhang Them(string lop, bool kin, IList<double> q, bool giay)
        {
            NetPhang n = new NetPhang(); n.Lop = lop; n.Kin = kin;
            for (int i = 0; i + 1 < q.Count; i += 2) n.Dinh.Add(new double[] { gx + (giay ? q[i] : X(q[i])), gy + (giay ? q[i + 1] : Y(q[i + 1])), 0 });
            H.Net.Add(n); return n;
        }
        public NetPhang Net(string lop, params double[] q) { return Them(lop, false, q, false); }
        public NetPhang Kin(string lop, params double[] q) { return Them(lop, true, q, false); }
        public NetPhang To(string lop, params double[] q) { NetPhang n = Them(lop, true, q, false); n.To = true; return n; }
        public NetPhang NetGiay(string lop, params double[] q) { return Them(lop, false, q, true); }
        public NetPhang KinGiay(string lop, params double[] q) { return Them(lop, true, q, true); }
        /// Nét có bề dày (mm giấy).
        public void NetDay(string lop, double day, params double[] q) { Them(lop, false, q, false).Day = day; }
        public NetPhang Hop(string lop, double x0, double y0, double x1, double y1) { return Kin(lop, x0, y0, x1, y0, x1, y1, x0, y1); }
        public NetPhang HopTo(string lop, double x0, double y0, double x1, double y1) { return To(lop, x0, y0, x1, y0, x1, y1, x0, y1); }
        public NetPhang Tron(string lop, double x, double y, double r) { NetPhang n = Kin(lop, x - r, y, x + r, y); n.Dinh[0][2] = n.Dinh[1][2] = 1; return n; }
        public void TronTo(string lop, double x, double y, double r) { Tron(lop, x, y, r).To = true; }
        /// Cung ngược chiều kim đồng hồ từ góc a0 tới a1 (độ).
        public void Cung(string lop, double x, double y, double r, double a0, double a1)
        {
            double a = a0 * Math.PI / 180, b = a1 * Math.PI / 180;
            Net(lop, x + r * Math.Cos(a), y + r * Math.Sin(a), x + r * Math.Cos(b), y + r * Math.Sin(b)).Dinh[0][2] = Math.Tan((b - a) / 4);
        }
        /// Hai nét song song của ống đi qua các điểm (gấp khúc vuông góc), bề rộng d.
        public void Ong(string lop, double d, params double[] q)
        {
            int n = q.Length / 2; List<double> a = new List<double>(), b = new List<double>();
            for (int i = 0; i < n; i++)
            {
                double ux = 0, uy = 0, vx = 0, vy = 0;
                if (i > 0) Huong(q, i - 1, out ux, out uy); if (i + 1 < n) Huong(q, i, out vx, out vy); if (i == 0) { ux = vx; uy = vy; } if (i + 1 == n) { vx = ux; vy = uy; }
                double k = d / 2 / (1 + ux * vx + uy * vy), dx = -(uy + vy) * k, dy = (ux + vx) * k;
                a.Add(q[2 * i] + dx); a.Add(q[2 * i + 1] + dy); b.Add(q[2 * i] - dx); b.Add(q[2 * i + 1] - dy);
            }
            Net(lop, a.ToArray()); Net(lop, b.ToArray());
        }
        static void Huong(double[] q, int i, out double x, out double y) { x = q[2 * i + 2] - q[2 * i]; y = q[2 * i + 3] - q[2 * i + 1]; double l = Math.Sqrt(x * x + y * y); x /= l; y /= l; }
        /// Ống mềm: hai nét lượn giữa hai điểm, có gân ngang.
        public void OngMem(string lop, double d, double x0, double y0, double x1, double y1, double lech)
        {
            List<double> a = new List<double>(), b = new List<double>(); int n = 24; Func<double, double> lx = t => lech * 1.5 * Math.Sin(2 * Math.PI * t) * Math.Pow(Math.Sin(Math.PI * t), 2); // hai đầu ống thẳng trục
            for (int i = 0; i <= n; i++)
            {
                double t = i / (double)n, x = x0 + (x1 - x0) * t + lx(t), y = y0 + (y1 - y0) * t, dx = x1 - x0 + (lx(t + 1e-4) - lx(t - 1e-4)) / 2e-4, dy = y1 - y0, l = Math.Sqrt(dx * dx + dy * dy);
                double nx = -dy / l * d / 2, ny = dx / l * d / 2; a.Add(x + nx); a.Add(y + ny); b.Add(x - nx); b.Add(y - ny);
                if (i > 0 && i < n) Net(lop, x + nx, y + ny, x - nx, y - ny);
            }
            Net(lop, a.ToArray()); Net(lop, b.ToArray());
        }

        // ---------- kết cấu ----------
        /// Gạch hình chữ nhật: "bt" bê tông (cặp nét xiên), "gach" tường xây (nét xiên đều), "chen" vật liệu chèn (nét chéo hai chiều).
        public void Gach(string kieu, double x0, double y0, double x1, double y1)
        {
            double a = X(x0), b = Y(y0), w = X(x1) - a, h = Y(y1) - b, buoc = kieu == "bt" ? 3.2 : kieu == "gach" ? 1.5 : 0.8;
            for (double c = -h + buoc / 2; c < w; c += buoc)
                foreach (double e in kieu == "bt" ? new[] { 0, 0.6 } : new[] { 0.0 })
                    foreach (bool lat in kieu == "chen" ? new[] { false, true } : new[] { false })
                    {
                        double k = c + e, t0 = Math.Max(0, -k), t1 = Math.Min(h, w - k); if (t1 - t0 < 0.15) continue;
                        NetGiay(GACH, a + k + t0, lat ? b + h - t0 : b + t0, a + k + t1, lat ? b + h - t1 : b + t1);
                    }
        }
        /// Đầu cắt của sàn, tường: nét gãy giữa hai điểm.
        public void Gay(double x0, double y0, double x1, double y1)
        {
            double a = X(x0), b = Y(y0), c = X(x1), d = Y(y1), l = Math.Sqrt((c - a) * (c - a) + (d - b) * (d - b)), ux = (c - a) / l, uy = (d - b) / l, t = Math.Min(0.9, l / 5);
            double mx = (a + c) / 2, my = (b + d) / 2, du = 0.9;
            NetGiay(KC, a - ux * du, b - uy * du, mx - ux * t, my - uy * t, mx - ux * t / 2 - uy * 1.3, my - uy * t / 2 + ux * 1.3, mx + ux * t / 2 + uy * 1.3, my + uy * t / 2 - ux * 1.3, mx + ux * t, my + uy * t, c + ux * du, d + uy * du);
        }
        /// Sàn bê tông nằm ngang, hai đầu cắt; b0..b1 là chỗ ống xuyên, bỏ trống nét gạch.
        public void San(double x0, double x1, double y0, double y1, double b0 = 0, double b1 = 0) { foreach (double y in new[] { y0, y1 }) if (b1 > b0) { Net(KC, x0, y, b0, y); Net(KC, b1, y, x1, y); } else Net(KC, x0, y, x1, y); if (b1 > b0) { Gach("bt", x0, y0, b0, y1); Gach("bt", b1, y0, x1, y1); } else Gach("bt", x0, y0, x1, y1); Gay(x0, y0, x0, y1); Gay(x1, y0, x1, y1); }
        /// Tường đứng; catTren: đầu trên cắt.
        public void Tuong(double x0, double x1, double y0, double y1, bool catTren) { Net(KC, x0, y0, x0, y1); Net(KC, x1, y0, x1, y1); Gach("gach", x0, y0, x1, y1); if (catTren) Gay(x0, y1, x1, y1); }
        public void TranGia(double x0, double x1, double y) { Net(KC, x0, y, x1, y); Net(KC, x0, y + 0.9 / s, x1, y + 0.9 / s); }
        /// Mặt sàn hoàn thiện: tam giác cao độ kèm chữ (mm giấy).
        public void MatSan(double x, double y, string chu) { double a = X(x), b = Y(y); KinGiay(KT, a, b, a - 1.1, b + 1.7, a + 1.1, b + 1.7); NetGiay(KT, a - 1.1, b + 1.7, a + 1.1 + HinhPhang.RongChu(chu, C), b + 1.7); ChuGiay(a + 1.3, b + 1.7 + 0.5 + C / 2, chu, C, -1); }

        // ---------- chữ, kích thước, chú dẫn ----------
        public void ChuGiay(double x, double y, string chu, double cao, int can) { ChuGiay(x, y, chu, cao, can, 0, CHU); }
        void ChuGiay(double x, double y, string chu, double cao, int can, double goc, string lop)
        {
            ChuPhang t = new ChuPhang(); t.U = gx + x; t.V = gy + y; t.Chu = chu; t.Cao = cao; t.Can = can; t.Goc = goc; t.Lop = lop; H.Chu.Add(t);
        }
        public void TenHinh(double x, string chu) { ChuGiay(x, 13.2, chu, 2.1, 0); double w = HinhPhang.RongChu(chu, 2.1) / 2; NetGiay(CHU, x - w, 11.5, x + w, 11.5); }
        public void CanCu(params string[] dong) { for (int i = 0; i < dong.Length; i++) ChuGiay(3, 2.6 + 3 * (dong.Length - 1 - i), dong[i], C, -1); }

        void Vach(double x, double y) { NetGiay(KT, x - 0.6, y - 0.6, x + 0.6, y + 0.6); }
        /// Kích thước đứng: đường ở x = xp (mm giấy), đo y0..y1 (mm thật), đường gióng từ xe. chu null = số đo thật; lech: dời chữ dọc đường (mm giấy).
        public void KtDung(double xp, double y0, double y1, double xe, string chu, double lech = 0)
        {
            KtGiay(xp, Y(y0), Y(y1), X(xe), chu ?? Math.Round(y1 - y0).ToString("0"), lech);
        }
        /// Như trên, mọi số theo mm giấy: dùng khi hình cắt bớt một đoạn nên số ghi không đo được trên hình.
        public void KtGiay(double xp, double a, double b, double e, string chu, double lech = 0)
        {
            double h = e > xp ? 1 : -1; NetGiay(KT, xp, a - 1, xp, b + 1); foreach (double y in new[] { a, b }) { NetGiay(KT, e - h * 0.8, y, xp - h, y); Vach(xp, y); }
            ChuGiay(xp - 0.6 - C / 2, (a + b) / 2 + lech, chu, C, 0, Math.PI / 2, KT);
        }
        public void KtNgang(double yp, double x0, double x1, double ye, string chu, double lech = 0)
        {
            double a = X(x0), b = X(x1), e = Y(ye), h = e > yp ? 1 : -1;
            NetGiay(KT, a - 1, yp, b + 1, yp); foreach (double x in new[] { a, b }) { NetGiay(KT, x, e - h * 0.8, x, yp - h); Vach(x, yp); }
            ChuGiay((a + b) / 2 + lech, yp + 0.6 + C / 2, chu ?? Math.Round(x1 - x0).ToString("0"), C, 0, 0, KT);
        }
        /// Bán kính: mũi tên từ tâm theo góc, chữ nằm ngang cạnh giữa nét.
        public void BanKinh(double x, double y, double r, double goc, string chu, double dx, double dy)
        {
            double a = goc * Math.PI / 180, c = Math.Cos(a), n = Math.Sin(a), u = X(x + r * c), v = Y(y + r * n); NetGiay(KT, X(x), Y(y), u, v);
            Them(KT, true, new double[] { u, v, u - 1.8 * c - 0.5 * n, v - 1.8 * n + 0.5 * c, u - 1.8 * c + 0.5 * n, v - 1.8 * n - 0.5 * c }, true).To = true; ChuGiay((X(x) + u) / 2 + dx, (Y(y) + v) / 2 + dy, chu, C, 0, 0, KT);
        }
        /// Chú dẫn: nét từ bộ phận (mm thật) tới đầu gần nhất của gạch dưới chữ; chữ bắt đầu ở x, gạch ở y (mm giấy); đầu nét có chấm nhỏ.
        public void Dan(double tx, double ty, double x, double y, params string[] chu)
        {
            double a = X(tx), b = Y(ty), w = chu.Max(c => HinhPhang.RongChu(c, C)); NetGiay(CHU, a, b, Math.Abs(a - x) <= Math.Abs(a - x - w) ? x : x + w, y); NetGiay(CHU, x, y, x + w, y);
            NetPhang n = KinGiay(CHU, a - 0.3, b, a + 0.3, b); n.Dinh[0][2] = n.Dinh[1][2] = 1; n.To = true;
            for (int i = 0; i < chu.Length; i++) ChuGiay(x, y + 0.7 + C / 2 + 2.7 * (chu.Length - 1 - i), chu[i], C, -1);
        }
        /// Số trong vòng, nối bằng nét mảnh tới bộ phận (mm thật); vòng ở (ex, ey) mm giấy.
        public void So(double tx, double ty, double ex, double ey, int so)
        {
            double a = X(tx), b = Y(ty), l = Math.Sqrt((ex - a) * (ex - a) + (ey - b) * (ey - b)); if (l > 2) NetGiay(CHU, a, b, ex - (ex - a) / l * 1.9, ey - (ey - b) / l * 1.9); VongSo(ex, ey, so);
        }
        public void VongSo(double x, double y, int so) { NetPhang n = KinGiay(CHU, x - 1.9, y, x + 1.9, y); n.Dinh[0][2] = n.Dinh[1][2] = 1; ChuGiay(x, y, so.ToString(), C, 0); }
        /// Bảng kẻ ô: góc trên trái (mm giấy), bề rộng cột, cao hàng; hàng ít ô hơn số cột thì ô cuối trải hết.
        public void Bang(double x, double y, double[] rong, double cao, params string[][] hang)
        {
            double w = rong.Sum(); for (int i = 0; i <= hang.Length; i++) NetGiay(KHUNG, x, y - i * cao, x + w, y - i * cao);
            NetGiay(KHUNG, x, y, x, y - hang.Length * cao); NetGiay(KHUNG, x + w, y, x + w, y - hang.Length * cao);
            for (int i = 0; i < hang.Length; i++)
            {
                double a = x;
                for (int j = 0; j < hang[i].Length; j++)
                {
                    double b = j == hang[i].Length - 1 ? x + w : a + rong[j], v = y - (i + 0.5) * cao; if (b < x + w - 1e-9) NetGiay(KHUNG, b, v + cao / 2, b, v - cao / 2);
                    ChuGiay((a + b) / 2, v, hang[i][j], Math.Min(C, C * (b - a - 1) / Math.Max(1e-6, HinhPhang.RongChu(hang[i][j], C))), 0); a = b;
                }
            }
        }
    }
}
