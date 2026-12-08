using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.4: đặc tính nhánh dạng ĐÓNG Q = √(B·(P − P0)) — kiểm chéo GGA + trình bày B.2.10/B.2.11 (TCVN 7336:2021).
    // Gộp cùng P0: B = (Σ√B_i)² (B.2.10.6, B.2.10.9, B.2.10.12, B.2.11.3 viết chung); qua đoạn: B' = B/(1 + a·B), P0' = P0 + dz.
    public sealed class DacTinh
    {
        readonly double b, p0;
        DacTinh(double b, double p0) { this.b = b; this.p0 = p0; }

        public static DacTinh Dau(double k, double p0) { return new DacTinh(k * k, p0); }

        public static DacTinh QuaDoan(DacTinh con, double a, double dz)
        {
            if (con == null) return null;
            return new DacTinh(con.b / (1 + a * con.b), con.p0 + dz);
        }

        public static DacTinh Gop(List<DacTinh> ds)
        {
            if (ds == null || ds.Count == 0) return null;
            double tong = 0, p = ds[0] == null ? 0 : ds[0].p0;
            foreach (DacTinh d in ds)
            {
                if (d == null || Math.Abs(d.p0 - p) >= 1e-12) return null;
                tong += Math.Sqrt(d.b);
            }
            return new DacTinh(tong * tong, p);
        }

        public double Q(double p) { return Math.Sqrt(b * Math.Max(0, p - p0)); }
        public double B() { return b; }
        public double P0() { return p0; }
    }
}
