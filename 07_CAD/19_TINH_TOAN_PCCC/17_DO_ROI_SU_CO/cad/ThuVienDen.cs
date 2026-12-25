// Phép tính 17 — thư viện đèn sự cố (03_DU_LIEU_TINH/do_roi.json, khoá thu_vien): chọn mẫu thì điền số của hãng vào dòng đèn. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TKPCCC.TinhToan.DoRoi
{
    /// Một mẫu đèn theo trang của hãng; NaN = hãng không ghi.
    public class MauDen
    {
        public string Ten = "", Nguon = "", NgayXem = "", LuuY = "";
        public double Phi, Beta, I0, Pin;       // lm, độ, cd, min
        public bool LaSuCo;                     // hãng ghi rõ quang thông ở chế độ sự cố
        public bool HaiDau;                     // đèn hai đầu, hai mắt: mô hình một chùm không đúng
    }

    public static class ThuVienDen
    {
        static List<MauDen> ds;

        /// Các đèn chiếu sáng sự cố (không kể biển exit).
        public static List<MauDen> Ds()
        {
            if (ds != null) return ds;
            object[] tb = DocJson.Mang(DocJson.Lay(DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(PhienDoRoi.DU_LIEU))), "thu_vien")), "thiet_bi"));
            if (tb == null) throw new InvalidDataException("File " + PhienDoRoi.DU_LIEU + ": thiếu thu_vien.thiet_bi.");
            return ds = tb.Select(DocJson.Obj).Where(o => Chu(o, "loai") == "su_co").Select(o => new MauDen
            {
                Ten = Chu(o, "hang") + " " + Chu(o, "ma") + " (" + Chu(o, "ten") + ")", Nguon = Chu(o, "nguon"), NgayXem = Chu(o, "ngay_xem"), LuuY = Chu(o, "luu_y"),
                Phi = So(o, "quang_thong_lm"), Beta = So(o, "goc_do"), I0 = So(o, "i0_cd"), Pin = So(o, "pin_phut"), LaSuCo = Chu(o, "che_do_quang_thong") == "su_co", HaiDau = Equals(DocJson.Lay(o, "hai_dau"), true)
            }).ToList();
        }
        static string Chu(Dictionary<string, object> o, string k) { return DocJson.Chu(DocJson.Lay(o, k)); }
        static double So(Dictionary<string, object> o, string k) { return DocJson.So(DocJson.Lay(o, k)); }

        /// Mẫu đang chọn của một dòng đèn, nhận theo tên; null = không lấy từ thư viện.
        public static MauDen Tim(LoaiDen d) { return Ds().Find(m => m.Ten == d.Ten); }

        /// Tên của dòng đèn khi nạp số đã nhớ: mẫu đã chọn lần trước, mẫu không còn trong thư viện thì tên danh mục. Mất tên mẫu là mất cả nhắc nhở và pin của mẫu.
        public static string TenNho(string nho, string ten) { return Ds().Exists(m => m.Ten == nho) ? nho : ten; }

        /// Đổi mẫu của dòng đèn. Thay hết số quang học: số hãng mới không ghi thì để trống, không giữ số của đèn cũ. Tên ngoài thư viện: chỉ đổi tên.
        public static void Chon(LoaiDen d, string ten)
        {
            d.Ten = ten; MauDen m = Tim(d);
            if (m == null) return;
            d.Phi = Viet(m.Phi); d.Beta = Viet(m.Beta); d.I0 = Viet(m.I0); d.Bang = "";
        }
        static string Viet(double x) { return double.IsNaN(x) ? "" : SoVn.VietGon(x, 2); }

        /// "" hoặc câu nhắc khi quang thông đang dùng là số của hãng mà hãng không nói là chế độ sự cố. Người dùng gõ số khác thì hết nhắc.
        public static string CanhBao(LoaiDen d)
        {
            MauDen m = Tim(d);
            if (m == null || m.LaSuCo || double.IsNaN(m.Phi) || d.Phi.Trim() != Viet(m.Phi) || d.Bang.Trim().Length > 0 || d.I0.Trim().Length > 0) return "";
            return m.Ten + ": " + Viet(m.Phi) + " lm có thể là số của chế độ thường, hãng không nói rõ là chế độ sự cố (lúc mất điện thường thấp hơn). Hỏi hãng rồi sửa ô Φ.";
        }

        /// Pin ngắn nhất trong các mẫu đang chọn (min); NaN = chưa mẫu nào có số.
        public static double PinNganNhat(IEnumerable<LoaiDen> den) { return den.Select(Tim).Where(m => m != null && !double.IsNaN(m.Pin)).Select(m => m.Pin).DefaultIfEmpty(double.NaN).Min(); }
    }
}
