// BangDien.cs — phép tính 19: tra bảng trị số điện hạ áp trong 03_DU_LIEU_TINH/dien_ha_ap.json (mỗi dãy có nguồn, dãy số nằm trong "nguyen_van"), chuẩn hoá tên tủ.
// File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.Dien
{
    public static class BangDien
    {
        public const string DU_LIEU = "dien_ha_ap.json";
        static Dictionary<string, object> goc;
        static readonly Dictionary<string, double[]> nho = new Dictionary<string, double[]>();

        /// Trị số đơn ở mục hang_so.
        public static double H(string khoa) { return HangSo.So(DU_LIEU, khoa); }

        static Dictionary<string, object> Muc(string muc, string khoa)
        {
            if (goc == null) goc = DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(DU_LIEU) ?? DU_LIEU));
            Dictionary<string, object> d = DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Lay(goc, muc)), khoa));
            if (d == null || DocJson.Chu(DocJson.Lay(d, "nguon")).Length == 0) throw new InvalidDataException("File " + DU_LIEU + " thiếu \"" + muc + " / " + khoa + "\" hoặc nguồn của nó.");
            return d;
        }

        /// Một dãy số của bảng: Day("day", "at"), Day("icp", "B2 XLPE 2"), Day("nhom", "THANG")…
        public static double[] Day(string muc, string khoa)
        {
            double[] a;
            if (nho.TryGetValue(muc + "/" + khoa, out a)) return a;
            string[] s = DocJson.Chu(DocJson.Lay(Muc(muc, khoa), "nguyen_van")).Split(' ');
            a = new double[s.Length];
            for (int i = 0; i < s.Length; i++) a[i] = double.Parse(s[i], NumberStyles.Float, CultureInfo.InvariantCulture);
            return nho[muc + "/" + khoa] = a;
        }

        /// Trị số đầu tiên của dãy tăng dần không nhỏ hơn x; NaN khi vượt cả dãy.
        public static double ToiThieu(double[] day, double x)
        {
            foreach (double v in day) if (v >= x - 1e-9) return v;
            return double.NaN;
        }

        /// Cỡ dây chuẩn, mm² (1,5 đến 300).
        public static double[] CoDay() { return Day("day", "s"); }

        /// Điện trở một chiều ở 20 °C của ruột đồng, Ω/km; NaN khi không phải cỡ chuẩn.
        public static double R20(double s)
        {
            int i = Array.IndexOf(CoDay(), s);
            return i < 0 ? double.NaN : Day("day", "r20")[i];
        }

        /// Dòng cho phép của một cáp đồng trước hệ số, A; ruot = số ruột tải (1 pha 2, 3 pha 3). NaN khi bảng không có cỡ đó (B1, B2 tới 120 mm², F từ 25 mm²).
        public static double Icp(string cach, string cachDien, int ruot, double s)
        {
            string khoa = cach + " " + cachDien + " " + ruot;
            double[] day = Day("icp", khoa);
            int i = Array.IndexOf(CoDay(), s) - Array.IndexOf(CoDay(), DocJson.So(DocJson.Lay(Muc("icp", khoa), "tu")));
            return Array.IndexOf(CoDay(), s) < 0 || i < 0 || i >= day.Length ? double.NaN : day[i];
        }

        /// Hệ số nhiệt độ không khí (bảng gốc ở 30 °C). Giữa hai cột lấy cột nóng hơn; NaN khi nóng hơn cả bảng (PVC trên 60 °C, XLPE trên 80 °C).
        public static double KNhiet(string cachDien, double doC) { return TraNhiet("nhiet", 30, cachDien, doC); }

        /// Hệ số nhiệt độ đất (bảng gốc ở 20 °C), tra cùng cách; NaN khi PVC trên 60 °C, XLPE trên 80 °C.
        public static double KNhietDat(string cachDien, double doC) { return TraNhiet("nhiet_dat", 20, cachDien, doC); }

        // bảng không có cột của nhiệt độ gốc (hệ số 1); cột liền trước nó thấp hơn 5 °C
        static double TraNhiet(string bang, double goc, string cachDien, double doC)
        {
            double[] cot = Day("day", bang), k = Day(bang, cachDien);
            if (doC > goc - 5 && doC <= goc) return 1;
            for (int i = 0; i < k.Length; i++) if (doC <= cot[i]) return k[i];
            return double.NaN;
        }

        /// Hệ số nhóm cáp. Giữa hai cột lấy cột nhiều mạch hơn; xếp một lớp trên 9 mạch giữ trị của 9; bó (BO) trên 20 mạch ngoài bảng ⇒ NaN.
        public static double KNhom(string nhom, double soMach)
        {
            if (nhom == "RIENG") return 1;
            double[] cot = Day("day", "mach"), k = Day("nhom", nhom);
            for (int i = 0; i < k.Length; i++) if (soMach <= cot[i]) return k[i];
            return nhom == "BO" ? double.NaN : k[k.Length - 1];
        }

        /// Hệ số nhóm của cáp chôn thẳng trong đất, đặt sát nhau; NaN khi trên 6 mạch (ngoài bảng).
        public static double KNhomDat(double soMach)
        {
            if (soMach <= 1) return 1;
            double[] cot = Day("day", "mach_dat"), k = Day("nhom_dat", "SAT");
            for (int i = 0; i < k.Length; i++) if (soMach <= cot[i]) return k[i];
            return double.NaN;
        }

        /// Điện áp ngắn mạch nhỏ nhất thường gặp của máy biến áp, %.
        public static double Uk(double kva)
        {
            double[] cot = Day("day", "uk_kva");
            for (int i = 0; i < cot.Length; i++) if (kva <= cot[i]) return Day("day", "uk")[i];
            return double.NaN;
        }

        /// Hệ số kể điện kháng của cáp từ 120 mm² khi tính ngắn mạch nhỏ nhất.
        public static double KSec(double s)
        {
            double[] cot = Day("day", "ksec_s"), k = Day("day", "ksec");
            double r = 1;
            for (int i = 0; i < cot.Length; i++) if (s >= cot[i]) r = k[i];
            return r;
        }

        /// Dây trung tính nhỏ nhất của lộ có trung tính (QCVN 12:2014/BXD 2.1.5.2), mm², chưa làm tròn lên cỡ chuẩn.
        public static double NMin(double s, bool baPha)
        {
            return !baPha || s <= H("n_bang_pha") ? s : Math.Max(H("n_min"), H("n_ty_le") * s);
        }

        /// Dây PE đồng nhỏ nhất (QCVN 12:2014/BXD Bảng 2), mm², chưa làm tròn lên cỡ chuẩn.
        public static double PeMin(double s)
        {
            return s <= H("pe_bang_pha") ? s : s <= H("pe_toi") ? H("pe_giua") : H("pe_ty_le") * s;
        }

        /// Tên để so khớp: "TĐ-UT", "TD UT", "tđ.ut" ⇒ "TDUT". Dấu nằm giữa hai chữ số thì giữ thành một dấu chấm: DB-1.1 khác DB-11.
        public static string KhoaTen(string s)
        {
            return Regex.Replace(Regex.Replace(ChuVn.BoDau(s).ToUpperInvariant(), "(?<=[0-9])[^A-Z0-9]+(?=[0-9])", "."), @"[^A-Z0-9.]|(?<![0-9])\.|\.(?![0-9])", "");
        }

        /// Cách điện mà tên cáp nói ra: XLPE, PVC; "" khi tên không cho biết.
        public static string CachDienTen(string cap)
        {
            string t = ChuVn.BoDau(cap).ToUpperInvariant();
            return Regex.IsMatch(t, "XLPE|CXV|EPR") ? "XLPE" : Regex.IsMatch(t, "PVC|CV|VV") ? "PVC" : "";
        }

        /// Tên cáp ruột nhôm: AL, ALU, AV đứng riêng, ALUMINIUM, AXLPE, AXV, AVV, ABC, chữ "nhôm". Không dấu mà theo sau là A, B, C đứng riêng thì là "nhóm A" của cáp chống cháy.
        public static bool CapNhom(string cap)
        {
            return Regex.IsMatch(ChuVn.BoDau(cap).ToUpperInvariant(), "(?<![A-Z])(AL|ALU|AV)(?![A-Z])|ALUMIN|(?<![A-Z])AXLPE|AXV|AVV|ABC")
                || Regex.IsMatch((cap ?? "").Normalize(), @"nhôm|nhom(?!\s*[ABC](?!\p{L}))", RegexOptions.IgnoreCase);
        }

        /// Tên cáp có ghi loại chống cháy; FREE (halogen free) thì không phải FR.
        public static bool CapChongChay(string cap) { return Regex.IsMatch(ChuVn.BoDau(cap).ToUpperInvariant(), "FR(?!EE)|FIRE|MICA|CHONG CHAY"); }

        /// Tủ TU là nguồn của cả bảng: tên ở ô DN_NGUON, máy biến áp, tủ điện tổng.
        public static bool LaNguon(string khoaTu, string tenNguon)
        {
            return khoaTu == KhoaTen(tenNguon) || Regex.IsMatch(khoaTu, "^((TBA|MBA|TRAMBIENAP|MAYBIENAP).*|MSB|TUDIENTONG)$");
        }
    }
}
