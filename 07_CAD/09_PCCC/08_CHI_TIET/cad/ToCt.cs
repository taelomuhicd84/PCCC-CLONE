// Tờ chi tiết lắp đặt: chọn hình theo thiết bị có trên bản vẽ, chia ô, ghi chú. File THUẦN.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;

namespace TKPCCC.ChiTiet
{
    public class HinhMot { public string Ma, He, Ten; public Action<ButCt, SoCt> Ve; }
    /// Một tờ: các hình xếp trái sang phải, trên xuống; ô thừa gộp thành ô ghi chú.
    public class ToCt { public string He, Ten; public List<HinhMot> Hinh = new List<HinhMot>(); public int Cot, Hang; }

    public static class BoCucCt
    {
        public const double RONG = 115, CAO = 135, DAI = 11; // ô hình; dải tên nằm trong ô, sát đáy (mm giấy)
        /// Nhóm tờ: mã, tên hệ trên tờ, các hệ của danh mục vật tư gọi nó.
        public static readonly string[][] HE = { new[] { "BC", "HỆ THỐNG BÁO CHÁY" }, new[] { "CC", "HỆ THỐNG CHỮA CHÁY BẰNG NƯỚC", "SPR", "HVT", "NUOC" }, new[] { "DEN", "ĐÈN EXIT, ĐÈN SỰ CỐ" } };
        public static string[] TimHe(string ma) { return HE.FirstOrDefault(h => h[0] == ma || h.Skip(2).Contains(ma)); }
        public static HinhMot TimHinh(string ma) { return HinhCt.DS.FirstOrDefault(h => h.Ma == ma); }
        public static string DsMa { get { return string.Join(", ", HinhCt.DS.Select(h => h.Ma)); } }

        static readonly string[][] CHON = {
            new[] { "^BC_TT$", "TU_BC" }, new[] { "^BC_(TOHOP|NUTAN|CHUONG|DEN|COI_DEN)(_DC)?$", "NUT_CHUONG" }, new[] { "^BC_(KHOI|KHOI_TRAN|NHIET|HON_HOP)(_DC)?$", "DAU_BAO" }, new[] { "^BC_CHI_THI$", "DEN_PHONG" },
            new[] { "^HVT_TU$", "TU_CC" }, new[] { "^SPR_DAU_(UP|DOWN)$", "DAU_PHUN" }, new[] { "^ONG_", "TREO_ONG", "XUYEN_SAN", "XUYEN_TUONG" }, new[] { "^NUOC_TIEP$", "HONG_TIEP" },
            new[] { "^DEN_EXIT$", "EXIT_CUA" }, new[] { "^DEN_EXIT_HUONG$", "EXIT_TRAN" }, new[] { "^DEN_SUCO$", "SU_CO" } };
        /// Hình cần có theo mã thiết bị đếm được. Có đầu phun hay tủ nước mà chưa thấy ống, họng tiếp nước thì vẫn kèm hình và nhắc.
        public static List<HinhMot> Chon(ICollection<string> co, List<string> bao)
        {
            HashSet<string> ma = new HashSet<string>(CHON.Where(c => co.Any(x => Regex.IsMatch(x, c[0]))).SelectMany(c => c.Skip(1)));
            if (ma.Contains("TU_CC") || ma.Contains("DAU_PHUN"))
            {
                if (ma.Add("HONG_TIEP")) bao.Add("Chưa thấy họng tiếp nước xe chữa cháy (NUOC_TIEP) trên bản vẽ, vẫn vẽ chi tiết: kiểm lại mặt bằng (QCVN 10:2025/BCA, H.2.13).");
                if (ma.Add("TREO_ONG")) { ma.Add("XUYEN_SAN"); ma.Add("XUYEN_TUONG"); bao.Add("Chưa thấy ống chữa cháy trên bản vẽ, vẫn vẽ chi tiết treo ống, ống xuyên sàn, xuyên tường."); }
            }
            if (co.Contains("SPR_DAU_SIDE")) bao.Add("Chưa có hình chi tiết cho đầu phun gắn tường (SPR_DAU_SIDE).");
            return HinhCt.DS.Where(h => ma.Contains(h.Ma)).ToList();
        }

        /// Chia hình của một hệ ra tờ: tối đa 6 hình một tờ A3; 1, 2 hình thì một hàng (nửa tờ), 3 hình thì 2 x 2, còn lại 3 x 2.
        public static List<ToCt> Chia(string[] he, List<HinhMot> hinh)
        {
            List<ToCt> kq = new List<ToCt>(); int so = (hinh.Count + 5) / 6;
            for (int i = 0; i < so; i++)
            {
                ToCt t = new ToCt(); t.He = he[0]; t.Hinh = hinh.Skip(i * 6).Take(6).ToList(); t.Hang = t.Hinh.Count <= 2 ? 1 : 2; t.Cot = t.Hinh.Count == 1 || t.Hinh.Count == 3 ? 2 : 3;
                t.Ten = "CHI TIẾT LẮP ĐẶT " + he[1] + (so > 1 ? " (" + (i + 1) + "/" + so + ")" : ""); kq.Add(t);
            }
            return kq;
        }

        public static HinhPhang VeTo(ToCt t, SoCt so, bool ghiChu)
        {
            ButCt b = new ButCt(); double w = ghiChu ? 345.0 / t.Cot : RONG;
            for (int i = 0; i < t.Hinh.Count; i++)
            {
                double x = i % t.Cot * w, y = (t.Hang - 1 - i / t.Cot) * CAO; b.Goc(x, y); b.KinGiay(ButCt.KHUNG, 0, 0, w, 0, w, CAO, 0, CAO); b.NetGiay(ButCt.KHUNG, 0, DAI, w, DAI);
                b.ChuGiay(w / 2, DAI / 2, t.Hinh[i].Ten, Math.Min(2.8, 2.8 * (w - 6) / HinhPhang.RongChu(t.Hinh[i].Ten, 2.8)), 0);
                b.Goc(x + (w - RONG) / 2, y + DAI); t.Hinh[i].Ve(b, so);
            }
            int thua = t.Cot * t.Hang - t.Hinh.Count; if (!ghiChu || thua <= 0) return b.H;
            double w1 = thua * w; b.Goc(345 - w1, 0); b.KinGiay(ButCt.KHUNG, 0, 0, w1, 0, w1, CAO, 0, CAO); b.ChuGiay(w1 / 2, CAO - 9, "GHI CHÚ", 3.5, 0);
            double v = CAO - 19, c = 2.2; int n = 0;
            foreach (string g in GhiChu(t, so))
            {
                n++; List<string> dong = Ngat(g, w1 - 22, c); if (v - dong.Count * 4.1 < 2) throw new Exception("ghi chú dài hơn ô");
                b.ChuGiay(9, v, n + ".", c, -1); foreach (string d in dong) { b.ChuGiay(14, v, d, c, -1); v -= 4.1; } v -= 1.8;
            }
            return b.H;
        }

        /// Ngắt dòng theo từ cho vừa bề rộng.
        public static List<string> Ngat(string chu, double rong, double cao)
        {
            List<string> kq = new List<string>(); string d = "";
            foreach (string t in chu.Split(' ')) { string m = d == "" ? t : d + " " + t; if (d != "" && HinhPhang.RongChu(m, cao) > rong) { kq.Add(d); d = t; } else d = m; }
            kq.Add(d); return kq;
        }

        static IEnumerable<string> GhiChu(ToCt t, SoCt so)
        {
            yield return "Kích thước ghi bằng milimét; số cao tính từ mặt sàn hoàn thiện.";
            if (t.He == "BC")
            {
                yield return "Tủ trung tâm báo cháy đặt nơi có người trực suốt ngày đêm; nơi không có người trực thì tủ phải truyền được tín hiệu báo cháy, báo sự cố đến nơi có người trực (TCVN 7568-14:2025, điều 5.12.2).";
                yield return "Tủ có hai nguồn độc lập: 220 V xoay chiều và ắc quy dự phòng. Tủ được tiếp đất bảo vệ (điều 5.13, 5.13.1).";
                yield return "Hai tủ đặt cạnh nhau cách nhau không nhỏ hơn " + ButCt.Mm(so.So("ct_tu_nhau")) + " (điều 5.12.6).";
                yield return "Số cao chuông " + ButCt.Mm(so.Cao("chuong")) + " và đèn báo phòng " + ButCt.Mm(so.Cao("den_phong")) + " là trị số thiết kế chọn trong giới hạn của tiêu chuẩn.";
                yield return "Hình dáng thiết bị là hình minh hoạ; lỗ bắt vít, hộp đế theo tài liệu của nhà sản xuất thiết bị được duyệt.";
            }
            else if (t.He == "CC")
            {
                yield return "Ống gắn bằng giá đỡ vào thẳng kết cấu của nhà, không dùng ống để đỡ bộ phận khác (TCVN 7336:2021, điều 5.5.19).";
                yield return "Chỗ ống xuyên bộ phận ngăn cháy chèn kín bằng vật liệu chống cháy bảo đảm giới hạn chịu lửa của bộ phận đó (điều 5.5.25).";
                yield return "Họng chờ tiếp nước đặt ngoài nhà, có van một chiều (QCVN 10:2025/BCA, điều H.2.13).";
                yield return "Hình dáng thiết bị là hình minh hoạ; cỡ tủ, cỡ giá đỡ kiểm lại theo thiết bị được duyệt.";
            }
            else
            {
                yield return "Biển báo an toàn dọc đường thoát nạn cách nhau không quá " + ButCt.M(so.So("exit_cach")) + " m (TCVN 13456:2022, điều 5.2.6).";
                yield return "Biển lắp cao " + ButCt.Mm(so.Day("ct_exit_cao")[0]) + " đến " + ButCt.Mm(so.Day("ct_exit_cao")[1]) + " so với mặt sàn, hoặc ngay trên cửa nếu cửa cao hơn " + ButCt.Mm(so.Day("ct_exit_cao")[1]) + " (điều 5.2.8).";
                yield return "Khu vực không được bảo vệ chống khói: biển gắn thấp hơn trần ít nhất " + ButCt.Mm(so.So("ct_exit_khoi")) + ", không dùng biển chiếu sáng từ bên ngoài (điều 5.2.8).";
                yield return "Chiều cao mặt biển chọn theo khoảng cách nhìn (điều 5.2.7).";
                yield return "Mũi tên chỉ đúng hướng lối ra gần nhất trên mặt bằng thoát nạn; kiểm lại hướng của từng biển trước khi bắt đèn.";
                yield return "Số cao đèn sự cố " + ButCt.Mm(so.Cao("su_co")) + " là trị số thiết kế chọn.";
                yield return "Hình dáng đèn là hình minh hoạ; lỗ bắt vít theo tài liệu của nhà sản xuất.";
            }
        }
    }
}
