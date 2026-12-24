// Phép tính 13 hút khói — hệ số tổn thất cục bộ ASHRAE (03_DU_LIEU_TINH/hut_khoi_he_so.json), nội suy hai chiều, ngoài miền lấy mép. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;

namespace TKPCCC.TinhToan.HutKhoi
{
    /// Co trả về đã làm tròn 2 số lẻ; ghi = câu cho cột Ghi chú (tên bảng, số tra, "ngoài miền bảng, lấy mép").
    public static class BangCoHk
    {
        const string NGOAI = ", ngoài miền bảng, lấy mép", B53 = "ASHRAE 5-3, dòng nhập góp ";
        const double GOC_DOI_CO = 30, GOC_CON_RA = 45;   // độ, quy ước
        const double CUNG_CO = 1.001;                    // quy ước: hai tiết diện lệch dưới 0,1 % coi như bằng nhau

        internal class BangSo { public double[] Hang, Cot; public double[][] O; }
        static Dictionary<string, BangSo> nho;

        internal static BangSo Lay(string ten)
        {
            if (nho == null)
            {
                Dictionary<string, object> f = DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(PhienHutKhoi.HE_SO) ?? PhienHutKhoi.HE_SO)), "bang"));
                if (f == null) throw new InvalidDataException("File " + PhienHutKhoi.HE_SO + " thiếu mục \"bang\".");
                Dictionary<string, BangSo> d = new Dictionary<string, BangSo>();
                foreach (KeyValuePair<string, object> kv in f)
                {
                    Dictionary<string, object> o = DocJson.Obj(kv.Value);
                    BangSo b = new BangSo();
                    b.Hang = Day(DocJson.Lay(o, "hang")); b.Cot = Day(DocJson.Lay(o, "cot"));
                    b.O = Array.ConvertAll(DocJson.Mang(DocJson.Lay(o, "o")) ?? new object[0], new Converter<object, double[]>(Day));
                    if (b.Cot.Length < 2 || b.O.Length == 0 || b.O.Length != b.Hang.Length || !Array.TrueForAll(b.O, delegate(double[] h) { return h.Length == b.Cot.Length; }))
                        throw new InvalidDataException("File " + PhienHutKhoi.HE_SO + ", bảng \"" + kv.Key + "\": số hàng, số cột không khớp.");
                    d[kv.Key] = b;
                }
                nho = d;
            }
            BangSo kq;
            if (!nho.TryGetValue(ten, out kq)) throw new InvalidDataException("File " + PhienHutKhoi.HE_SO + " thiếu bảng \"" + ten + "\".");
            return kq;
        }
        static double[] Day(object o) { return Array.ConvertAll(DocJson.Mang(o) ?? new object[0], new Converter<object, double>(DocJson.So)); }

        /// Nội suy tuyến tính hai chiều, chưa làm tròn; bảng một hàng thì bỏ qua hang.
        public static double Tra(string bang, double hang, double cot, out bool ngoaiMien)
        {
            BangSo b = Lay(bang);
            double t, u;
            int j = ViTri(b.Cot, cot, out t);
            ngoaiMien = Ngoai(b.Cot, cot);
            if (b.Hang.Length == 1) return b.O[0][j] * (1 - t) + b.O[0][j + 1] * t;
            int i = ViTri(b.Hang, hang, out u);
            ngoaiMien |= Ngoai(b.Hang, hang);
            return (b.O[i][j] * (1 - t) + b.O[i][j + 1] * t) * (1 - u) + (b.O[i + 1][j] * (1 - t) + b.O[i + 1][j + 1] * t) * u;
        }
        static int ViTri(double[] d, double x, out double t)
        {
            x = Math.Min(Math.Max(x, d[0]), d[d.Length - 1]);
            int i = 0;
            while (i < d.Length - 2 && x > d[i + 1]) i++;
            t = (x - d[i]) / (d[i + 1] - d[i]);
            return i;
        }
        static bool Ngoai(double[] d, double x) { return x < d[0] - 1e-9 || x > d[d.Length - 1] + 1e-9; }
        static string V(double x) { return SoVn.VietGon(x, 2); }

        public static double CoCong(double rW, double hW, double goc, out string ghi)
        {
            bool n1, n2;
            double k = Tra("CR3-1-K", 0, goc, out n2), co = Hk.Tron2(Tra("CR3-1", rW, hW, out n1) * k);
            ghi = "CR3-1, r/W = " + V(rW) + ", H/W = " + V(hW) + (Math.Abs(goc - 90) < 0.5 ? "" : ", K góc = " + V(k)) + (n1 || n2 ? NGOAI : "");
            return co;
        }
        public static double CoVat(double goc, double hW, out string ghi)
        {
            bool n;
            double co = Hk.Tron2(Tra("CR3-6", goc, hW, out n));
            ghi = "CR3-6, H/W = " + V(hW) + (n ? NGOAI : "");
            return co;
        }
        /// qb = dòng nhập / dòng sau hợp lưu.
        public static double HopLuuThang(double qb, out string ghi)
        {
            bool n;
            double co = Hk.Tron2(Tra("5-3-MAIN", 0, qb, out n));
            ghi = B53 + SoVn.Viet(qb * 100, 0) + " %" + (n ? NGOAI : "");
            return co;
        }
        /// ab = diện tích nhánh / diện tích sau hợp lưu; bảng cho số âm thì trả 0.
        public static double HopLuuRe(double qb, double ab, out string ghi)
        {
            bool n;
            double co = Hk.Tron2(Tra("5-3-BRANCH", qb, ab, out n));
            ghi = B53 + SoVn.Viet(qb * 100, 0) + " %, A nhánh/A sau = " + V(ab) + (n ? NGOAI : "") + (co < 0 ? ", bảng cho −" + SoVn.Viet(-co, 2) + ", lấy 0" : "");
            return Math.Max(0, co);
        }
        /// Fitting 4-4, góc 30°, theo áp động đoạn VÀO.
        public static double DoiCo(double aVao, double aRa, out string ghi)
        {
            bool n;
            double co = Hk.Tron2(Tra("4-4", aVao / aRa, GOC_DOI_CO, out n));
            ghi = "ASHRAE 4-4, A vào/A ra = " + V(aVao / aRa) + (n ? NGOAI : "");
            return co;
        }

        // Diện tích cổ quạt, mm²; trống ⇒ bằng đúng diện tích ống.
        static double DienTichCo(double a1, ref double dCo, out string ghi)
        {
            ghi = double.IsNaN(dCo) ? ", cổ cùng tiết diện ống" : ", cổ Ø" + SoVn.VietGon(dCo, 0);
            if (double.IsNaN(dCo)) dCo = Math.Sqrt(4 * a1 / Math.PI);
            return Math.PI * dCo * dCo / 4;
        }
        /// dCo NaN = cổ quạt cùng tiết diện ống; Co đã quy về áp động ống.
        public static double ConVao(int rong, int cao, double q, double dCo, out string ghi)
        {
            string co;
            double a1 = (double)rong * cao, ao = DienTichCo(a1, ref dCo, out co);
            double re = CotApHk.HE_SO_RE * dCo * q / 3600 / (ao * 1e-6), b = (double)Math.Max(rong, cao) / Math.Min(rong, cao) * Math.Pow(ao / a1, 2);
            string bang = ao > CUNG_CO * a1 ? "4-6-LON" : "4-6-NHO";
            double[] hang = Lay(bang).Hang;
            int i = hang.Length - 1;
            while (i > 0 && hang[i] > re) i--;   // hàng Re nhỏ hơn liền kề, không nội suy: Co lớn hơn, thiên an toàn
            bool n;
            double c = Hk.Tron2(Tra(bang, hang[i], b, out n) * Math.Pow(a1 / ao, 2));
            ghi = "ASHRAE 4-6" + co + (n || Ngoai(hang, re) ? NGOAI : "");
            return c;
        }
        public static double ConRa(int rong, int cao, double dCo, out string ghi)
        {
            string co;
            double a1 = (double)rong * cao, ao = DienTichCo(a1, ref dCo, out co);
            bool n, lon = ao > CUNG_CO * a1;
            // 4-5 bắt đầu từ A1/Ao = 2: nhỏ hơn thì lấy hàng 2, là mức trên nên không ghi "ngoài miền"
            double c = lon ? Tra("4-4", ao / a1, GOC_CON_RA, out n) : Tra("4-5", Math.Max(a1 / ao, Lay("4-5").Hang[0]), GOC_CON_RA, out n);
            ghi = (lon ? "ASHRAE 4-4" : "ASHRAE 4-5") + co + (n ? NGOAI : "");
            return Hk.Tron2(c * Math.Pow(a1 / ao, 2));
        }
    }
}
