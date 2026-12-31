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
        internal class MucPk { public string Ma, Ten, HangTen, CotTen; public double Co = double.NaN; }   // Co NaN = tra bảng cùng mã
        static Dictionary<string, BangSo> nho;
        static List<MucPk> nhoPk;

        internal static BangSo Lay(string ten)
        {
            if (nho == null)
            {
                Dictionary<string, object> f = DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(PhienHutKhoi.HE_SO) ?? PhienHutKhoi.HE_SO)), "bang"));
                if (f == null) throw new InvalidDataException("File " + PhienHutKhoi.HE_SO + " thiếu mục \"bang\".");
                Dictionary<string, BangSo> d = new Dictionary<string, BangSo>();
                List<MucPk> pk = new List<MucPk>();
                foreach (KeyValuePair<string, object> kv in f)
                {
                    Dictionary<string, object> o = DocJson.Obj(kv.Value);
                    BangSo b = new BangSo();
                    b.Hang = Day(DocJson.Lay(o, "hang")); b.Cot = Day(DocJson.Lay(o, "cot"));
                    b.O = Array.ConvertAll(DocJson.Mang(DocJson.Lay(o, "o")) ?? new object[0], new Converter<object, double[]>(Day));
                    if (b.Cot.Length < 2 || b.O.Length == 0 || b.O.Length != b.Hang.Length || !Array.TrueForAll(b.O, delegate(double[] h) { return h.Length == b.Cot.Length; }))
                        throw new InvalidDataException("File " + PhienHutKhoi.HE_SO + ", bảng \"" + kv.Key + "\": số hàng, số cột không khớp.");
                    d[kv.Key] = b;
                    if (DocJson.Lay(o, "them") != null) pk.Add(new MucPk { Ma = kv.Key, Ten = DocJson.Chu(DocJson.Lay(o, "ten")), HangTen = DocJson.Chu(DocJson.Lay(o, "hang_ten")), CotTen = DocJson.Chu(DocJson.Lay(o, "cot_ten")) });
                }
                foreach (KeyValuePair<string, object> kv in DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(PhienHutKhoi.HE_SO) ?? PhienHutKhoi.HE_SO)), "hang_so")))
                    pk.Add(new MucPk { Ma = kv.Key, Ten = DocJson.Chu(DocJson.Lay(DocJson.Obj(kv.Value), "ten")), Co = DocJson.So(DocJson.Lay(DocJson.Obj(kv.Value), "co")) });
                nho = d; nhoPk = pk;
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
        /// Miệng hút gắn trên ống; nhánh ống thì NhapThang. qb = dòng nhập / dòng sau hợp lưu.
        public static double HopLuuThang(double qb, out string ghi)
        {
            bool n;
            double co = Hk.Tron2(Tra("5-3-MAIN", 0, qb, out n));
            ghi = B53 + SoVn.Viet(qb * 100, 0) + " %" + (n ? NGOAI : "");
            return co;
        }
        /// Khí qua miệng vào đầu ống; nhánh ống thì NhapRe. ab = diện tích nhánh / diện tích sau hợp lưu; bảng cho số âm thì trả 0.
        public static double HopLuuRe(double qb, double ab, out string ghi)
        {
            bool n;
            double co = Hk.Tron2(Tra("5-3-BRANCH", qb, ab, out n));
            ghi = B53 + SoVn.Viet(qb * 100, 0) + " %, A nhánh/A sau = " + V(ab) + (n ? NGOAI : "") + (co < 0 ? ", bảng cho −" + SoVn.Viet(-co, 2) + ", lấy 0" : "");
            return Math.Max(0, co);
        }
        // ---- Tê, chạc ống chữ nhật (ASHRAE 2001, chương 34). Số âm (dòng kia hút theo) lấy 0. ----
        const double AB_ER53 = 0.5, SAI_AB = 0.05, QS_ER53 = 0.2;   // A nhánh/A sau mà bảng ER5-3 lập, sai lệch coi như đúng bảng; Qs/Qc nhỏ nhất còn dùng
        static double KhongAm(double co, ref string ghi)
        {
            co = Hk.Tron2(co);
            if (co < 0) ghi += ", bảng cho −" + SoVn.Viet(-co, 2) + ", lấy 0";
            return Math.Max(0, co);
        }
        /// Ống chính đi thẳng qua tê nhập ER5-3; qs = dòng trước / dòng sau. Bảng theo áp động TRƯỚC tê (As = Ac), trả về theo áp động SAU hợp lưu.
        public static double NhapThang(double qs, out string ghi)
        {
            bool n;
            double q = Math.Max(qs, QS_ER53), c = Tra("ER5-3-S", 0, q, out n);   // ô 0,1 nghi lỗi in: dưới 0,2 giữ tổn thất của ô 0,2
            ghi = "ASHRAE ER5-3, dòng thẳng " + SoVn.Viet(qs * 100, 0) + " %, Cs = " + V(c) + " quy về sau hợp lưu" + (n || qs < QS_ER53 ? NGOAI : "");
            return Hk.Tron2(c * q * q);
        }
        /// Nhánh nhập ER5-3, theo áp động ỐNG NHÁNH. Bảng chỉ lập cho ab = 0,5: tỉ lệ khác thì so với 5-3 (có biến ab, theo áp động sau hợp lưu), lấy số lớn hơn.
        public static double NhapRe(double qb, double ab, out string ghi)
        {
            bool n;
            double c = Tra("ER5-3-B", 0, qb, out n);
            string kem = "";
            if (Math.Abs(ab - AB_ER53) > SAI_AB)
            {
                bool n2;
                double tron = Tra("5-3-BRANCH", qb, ab, out n2) * Math.Pow(ab / qb, 2);
                kem = ", so với 5-3";
                if (tron > c) { c = tron; n = n2; kem = ", lấy theo 5-3 vì lớn hơn"; }
            }
            ghi = "ASHRAE ER5-3, dòng nhập góp " + SoVn.Viet(qb * 100, 0) + " %, A nhánh/A sau = " + V(ab) + kem + (n ? NGOAI : "");
            return KhongAm(c, ref ghi);
        }
        /// Chạc đuôi én nhập, hai nhánh bằng nhau, theo áp động ỐNG NHÁNH.
        public static double NhapDuoiEn(double ab, out string ghi)
        {
            bool n;
            double co = Hk.Tron2(Tra("ER5-4", 0, ab, out n));
            ghi = "ASHRAE ER5-4, A nhánh/A sau = " + V(ab) + (n ? NGOAI : "");
            return co;
        }
        /// Nhánh chia từ ống không đổi cỡ, theo áp động ỐNG NHÁNH. chacCong: SR5-1, không thì tê vát 45° SR5-13.
        public static double ChiaRe(bool chacCong, double qb, double ab, out string ghi)
        {
            bool n;
            double c = Tra(chacCong ? "SR5-1-B-1" : "SR5-13-B", ab, qb, out n);
            ghi = "ASHRAE " + (chacCong ? "SR5-1" : "SR5-13") + ", nhánh lấy " + SoVn.Viet(qb * 100, 0) + " %, A nhánh/A trục = " + V(ab) + (n ? NGOAI : "");
            return KhongAm(c, ref ghi);
        }
        /// Ống không đổi cỡ đi thẳng qua chỗ chia, theo áp động SAU chỗ chia. SR5-13 chỉ có As < Ac nên tê dùng dòng thẳng của SR5-5 (As = Ac).
        public static double ChiaThang(bool chacCong, double qs, double ab, out string ghi)
        {
            bool n;
            double c = chacCong ? Tra("SR5-1-S-1", ab, qs, out n) : Tra("SR5-5-S", 0, qs, out n);
            ghi = "ASHRAE " + (chacCong ? "SR5-1" : "SR5-5") + ", dòng đi thẳng " + SoVn.Viet(qs * 100, 0) + " %" + (n ? NGOAI : "");
            return KhongAm(c, ref ghi);
        }

        /// Co vuông 90°: canh 0 = không cánh (CR3-6), 1 tới 3 = CANH_HUONG.
        public static readonly string[] CANH_HUONG = { "CR3-9", "CR3-12", "CR3-15" };
        public static double CoVuong(int canh, double hW, out string ghi)
        {
            if (canh <= 0) return CoVat(90, hW, out ghi);
            Lay("CR3-6");   // nạp file
            ghi = "ASHRAE " + CANH_HUONG[canh - 1] + ", có cánh hướng";
            return nhoPk.Find(delegate(MucPk m) { return m.Ma == CANH_HUONG[canh - 1]; }).Co;
        }

        /// Ô "Phụ kiện thêm": "MÃ [số] [số] [xN]; ...", theo áp động ống đặt nó. Bảng có hàng H/W mà gõ một số thì H/W lấy của ống. Lỗi ⇒ loi khác rỗng, trả danh sách rỗng.
        public static List<DongCotAp> PhuKienThem(string chu, double hW, double re, out string loi)
        {
            List<DongCotAp> kq = new List<DongCotAp>();
            loi = "";
            Lay("CR3-6");
            foreach (string muc in (chu ?? "").Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                List<string> o = new List<string>(muc.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                if (o.Count == 0) continue;
                string ma = o[0].ToUpperInvariant(), dau = "\"" + muc.Trim() + "\": ";
                MucPk m = nhoPk.Find(delegate(MucPk x) { return x.Ma == ma; });
                if (m == null) { loi = dau + "không có mã " + ma + ". Dùng được: " + string.Join(", ", nhoPk.ConvertAll(delegate(MucPk x) { return x.Ma; }).ToArray()); return new List<DongCotAp>(); }
                DongCotAp d = new DongCotAp { Loai = LoaiDong.PhuKien, Ten = m.Ten, SoLuong = 1 };
                int soLuong;
                if (o.Count > 1 && (o[o.Count - 1][0] == 'x' || o[o.Count - 1][0] == 'X'))
                {
                    if (!int.TryParse(o[o.Count - 1].Substring(1), out soLuong) || soLuong < 1 || soLuong > 100) { loi = dau + "số lượng gõ dạng x2"; return new List<DongCotAp>(); }
                    d.SoLuong = soLuong; o.RemoveAt(o.Count - 1);
                }
                List<double> so = new List<double>();
                for (int i = 1; i < o.Count; i++)
                {
                    string l;
                    double x = SoVn.DocO(o[i], "", out l);
                    if (l.Length > 0 || double.IsNaN(x)) { loi = dau + "không đọc được số \"" + o[i] + "\""; return new List<DongCotAp>(); }
                    so.Add(x);
                }
                bool hang = double.IsNaN(m.Co), tuOng = hang && m.HangTen == "H/W" && so.Count == 1;
                if (tuOng) so.Insert(0, hW);
                if (so.Count != (hang ? 2 : 0)) { loi = dau + (hang ? "cần " + (m.HangTen == "H/W" ? "" : m.HangTen + " rồi ") + m.CotTen : "mã này không cần số"); return new List<DongCotAp>(); }
                if (!hang) { d.Co = m.Co; d.GhiChu = "ASHRAE " + ma; kq.Add(d); continue; }
                BangSo b = Lay(ma);
                if (Ngoai(b.Cot, so[1]) || !tuOng && Ngoai(b.Hang, so[0]))
                {
                    loi = dau + m.HangTen + " từ " + V(b.Hang[0]) + " tới " + V(b.Hang[b.Hang.Length - 1]) + ", " + m.CotTen + " từ " + V(b.Cot[0]) + " tới " + V(b.Cot[b.Cot.Length - 1]);
                    return new List<DongCotAp>();
                }
                bool n, n2;
                double kr = ma == "CR3-17" ? Tra("CR3-17-KR", 0, re / 1000, out n2) : 1;
                d.Co = Hk.Tron2(Tra(ma, so[0], so[1], out n) * kr);
                d.GhiChu = "ASHRAE " + ma + ", " + m.HangTen + " = " + V(so[0]) + ", " + m.CotTen + " = " + V(so[1]) + (n ? NGOAI : "");
                kq.Add(d);
            }
            return kq;
        }

        /// Góc 30°, theo áp động đoạn VÀO. motCanh: chỉ một cạnh đổi, hai mặt kia song song (ER4-1); hai cạnh cùng đổi thì 4-4.
        public static double DoiCo(double aVao, double aRa, out string ghi, bool motCanh = false)
        {
            bool n;
            string ma = motCanh ? "ER4-1" : "4-4";
            double co = Hk.Tron2(Tra(ma, aVao / aRa, GOC_DOI_CO, out n));
            ghi = "ASHRAE " + ma + ", A vào/A ra = " + V(aVao / aRa) + (n ? NGOAI : "");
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
