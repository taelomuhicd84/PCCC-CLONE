// Ống gió: chu vi, m² tôn của ống và phụ kiện, đổi khối ống gió đọc từ bản vẽ thành món khối lượng. File thuần .NET.
// m² = vỏ kín quanh hình của block mẫu HK_* (15_THU_VIEN_BLOCK/02_ONG_GIO/nguon/tao_ong_gio.lsp): 2 × mặt bằng + cao × vách bên, trừ các miệng nối.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.KhoiLuong
{
    /// Ngo: cỡ hoặc hệ do máy đoán. Nguon: câu cho cột Cách lấy, "" = theo block.
    public class KhoiGioDo : KhoiGio { public bool Ngo; public string Nguon = ""; }

    /// Cỡ của KhoiGio: côn 1 = vào, 2 = ra; tê 1 = vào, 2 = nhánh, 3 = ra thẳng (0 = như phía vào);
    /// thập 1 = vào, 2 và 3 = hai nhánh, 4 = ra thẳng (0 = như phía vào); chạc 1 = phía chung, 2 và 3 = hai nhánh. Cỡ 3 bỏ trống = như cỡ 2.
    /// VaiTro: "HK_VAN|MFD", "HK_CO|Vat 90" (tên block mẫu | trạng thái), hoặc thẳng một mã vật tư ("LOUVER", "VAN_XA_AP").
    public static class KlOngGio
    {
        const double CO_TE = 100, VAT_TE = 50; // mm: thân tê của block mẫu dài hơn nhánh 100 mỗi bên, cổ nhánh 150, chỗ vát 50 rồi 100 × 100

        /// Chu vi, mm. h = 0: ống tròn đường kính w.
        public static double ChuVi(int w, int h) { return h > 0 ? 2.0 * (w + h) : Math.PI * w; }

        /// m² tôn. Van, miệng, quạt, nối mềm: 0. Chưa biết cao ống (ThieuCo, H = 0): 0, không đoán.
        public static double M2(KhoiGio k)
        {
            if (k.W1 <= 0 || ThieuCao(k)) return 0;
            int h = Math.Max(Math.Max(k.H1, k.H4), Math.Max(k.H2, k.H3)); // hai phía khác cao: lấy cao lớn (quy ước), riêng côn tính đúng hai cao
            double w1 = k.W1, w2 = k.W2 > 0 ? k.W2 : k.W1;
            if (k.MatBang > 0 && h > 0) return (2 * k.MatBang + h * k.Vach) / 1e6;
            double s = 0;
            switch (k.Kieu)
            {
                case KieuGio.Ong: s = ChuVi(k.W1, k.H1) * k.Dai * 1000; break;
                case KieuGio.Co:
                    double g = Goc(k) * Math.PI / 180, r = k.BanKinh > 0 ? k.BanKinh * 1000 : w1 / 2; // block mẫu: bán kính trong = nửa bề rộng
                    // co vát 45 của block mẫu có chân dài gấp đôi chỗ cắt chéo
                    double tim = k.VaiTro.IndexOf("Vat", StringComparison.OrdinalIgnoreCase) >= 0 ? (Goc(k) <= 45 ? 2 : 1) * w1 * Math.Tan(g / 2) : g * (r + w1 / 2);
                    s = ChuVi(k.W1, h) * tim; break;
                case KieuGio.Con:
                    double d = k.Dai * 1000, h1 = k.H1, h2 = k.H2; if (k.ThieuCo || k.W2 <= 0) { if (h1 <= 0) h1 = h2; if (h2 <= 0) h2 = h1; }
                    s = h1 > 0 && h2 > 0 ? (w1 + w2) * Canh(d, (h2 - h1) / 2) + (h1 + h2) * Canh(d, (w2 - w1) / 2)
                        : (ChuVi(k.W1, (int)h1) + ChuVi((int)w2, (int)h2)) / 2 * Canh(d, (w2 - w1) / 2); // tròn, vuông tròn: chu vi trung bình
                    break;
                case KieuGio.Te:
                    double ra = k.W3 > 0 ? k.W3 : w1;
                    s = h > 0 ? (w2 + 2 * CO_TE) * (w1 + ra) / 2 + h * Canh(w2 + 2 * CO_TE, (ra - w1) / 2) + NuaTe(w1, ra, w2, h)
                        : Math.PI * (w1 * (w2 + 2 * CO_TE) + w2 * (CO_TE + VAT_TE)); break;
                case KieuGio.Thap:
                    double n3 = k.W3 > 0 ? k.W3 : w2, w4 = k.W4 > 0 ? k.W4 : w1;
                    s = h > 0 ? NuaTe(w1, w4, w2, h) + NuaTe(w1, w4, n3, h)
                        : Math.PI * (w1 * (Math.Max(w2, n3) + 2 * CO_TE) + (w2 + n3) * (CO_TE + VAT_TE)); break;
                case KieuGio.Chac:
                    double n = Math.Max(w2, k.W3);
                    s = h > 0 ? 2 * (n * (w1 + 300) + 150 * w1 + 10000) + h * (w1 + 500 + 200 * Math.Sqrt(2)) : Math.PI * (n * (w1 + 300) + w1 * 150); break;
            }
            return s / 1e6;
        }

        // nửa tê phía có nhánh: thân v (vào) sang r (ra), nhánh n nhô ra 150, góc vát 100 × 100 ở phía ra
        static double NuaTe(double v, double r, double n, double h)
        {
            return 2 * (CO_TE * v / 2 + n * (r / 2 + CO_TE + VAT_TE) + CO_TE * r / 2 + CO_TE * CO_TE / 2)
                + h * (CO_TE + Math.Abs((r - v) / 2 + CO_TE + VAT_TE) + VAT_TE + CO_TE * Math.Sqrt(2));
        }
        static double Canh(double a, double b) { return Math.Sqrt(a * a + b * b); }
        static double Goc(KhoiGio k) { return k.VaiTro.EndsWith("45", StringComparison.Ordinal) ? 45 : k.GocDo; }
        static bool ThieuCao(KhoiGio k) { return k.ThieuCo && k.H1 <= 0 && k.H2 <= 0 && k.H3 <= 0; }

        public static List<Mon> RaMon(IEnumerable<KhoiGio> ds, BoDuLieu d, List<string> canhBao)
        {
            List<Mon> kq = new List<Mon>(); List<KhoiGio> thieu = new List<KhoiGio>(), khongHe = new List<KhoiGio>(), khongMa = new List<KhoiGio>();
            foreach (KhoiGio k in ds)
            {
                bool laHe = k.He == "hut" || k.He == "bu" || k.He == "tang_ap", canHe = k.Kieu == KieuGio.Ong || k.Kieu == KieuGio.Mieng || k.Kieu == KieuGio.Quat;
                string ma = Ma(k, d);
                if (ma == "") { khongMa.Add(k); continue; }
                bool roMa = d.Tim(k.VaiTro) != null, ngoHe = canHe && !laHe && !roMa;
                bool haiCo = k.Kieu == KieuGio.Con || k.Kieu == KieuGio.Te || k.Kieu == KieuGio.Thap || k.Kieu == KieuGio.Chac;
                bool coThieu = k.ThieuCo || (k.Kieu != KieuGio.Quat && k.Kieu != KieuGio.NoiMem && k.W1 <= 0) || (haiCo && k.W2 <= 0) || ((k.Kieu == KieuGio.Ong || k.Kieu == KieuGio.Con) && !(k.Dai > 0));
                if (ngoHe) khongHe.Add(k);
                if (coThieu) thieu.Add(k);
                KhoiGioDo o = k as KhoiGioDo;
                kq.Add(new Mon { Ma = ma, QuyCach = QuyCach(k), Sl = k.Kieu == KieuGio.Ong ? k.Dai : 1, M2 = M2(k), X = k.X, Y = k.Y, Khu = k.Khu, Handle = k.Handle,
                    Cach = k.Kieu == KieuGio.Ong ? CachKl.OngGio : CachKl.Dem, Nguon = o != null && o.Nguon != "" ? o.Nguon : k.VaiTro != "" ? "block ống gió " + k.VaiTro : "block ống gió", Ngo = coThieu || ngoHe || o != null && o.Ngo });
            }
            if (thieu.Count > 0)
            {
                int khong = thieu.Count(k => k.W1 <= 0 || ThieuCao(k));
                canhBao.Add(thieu.Count + " khối ống gió không đọc đủ cỡ" + (khong > 0 ? ", trong đó " + khong + " khối chưa biết rộng hoặc cao nên chưa tính m²" : "") + ": m² đang thiếu hoặc là số ước, xem " + Ke(thieu) + ".");
            }
            if (khongHe.Count > 0) canhBao.Add(khongHe.Count + " ống, miệng, quạt chưa rõ hệ, tạm tính vào hút khói: xem " + Ke(khongHe) + ".");
            if (khongMa.Count > 0) canhBao.Add(khongMa.Count + " khối ống gió chưa rõ loại nên KHÔNG đếm (" + string.Join(", ", khongMa.Select(k => k.VaiTro == "" ? k.Kieu.ToString() : k.VaiTro).Distinct().ToArray()) + "): xem " + Ke(khongMa) + ".");
            return kq;
        }

        static string Ke(List<KhoiGio> ds) { return string.Join(", ", ds.Take(8).Select(k => k.Handle).ToArray()) + (ds.Count > 8 ? ", …" : ""); }

        static string Ma(KhoiGio k, BoDuLieu d)
        {
            if (d.Tim(k.VaiTro) != null) return k.VaiTro;
            int he = k.He == "bu" ? 1 : k.He == "tang_ap" ? 2 : 0;
            switch (k.Kieu)
            {
                case KieuGio.Ong: return new[] { "ONG_GIO_HK", "ONG_GIO_BK", "ONG_GIO_TA" }[he];
                case KieuGio.Mieng: return new[] { "MIENG_HUT", "MIENG_BU", "MIENG_CAP" }[he];
                case KieuGio.Quat: return new[] { "QUAT_HUT_KHOI", "QUAT_BU_KHI", "QUAT_TANG_AP" }[he];
                case KieuGio.Co: return "GIO_CO";
                case KieuGio.Te: return "GIO_TE";
                case KieuGio.Thap: return "GIO_THAP";
                case KieuGio.Chac: return "GIO_CHAC";
                case KieuGio.Con: return "GIO_CON";
                case KieuGio.NoiMem: return "NOI_MEM_GIO";
            }
            string loai = k.VaiTro.Substring(k.VaiTro.IndexOf('|') + 1).Trim();
            return new[] { "VAN_" + loai, "VAN_GIO_" + loai, loai }.FirstOrDefault(m => d.Tim(m) != null) ?? "";
        }

        /// "400x200 EI30"; phụ kiện nhiều cỡ "600x300-400x300 EI30"; ống tròn "D300"; chưa biết cao "400x?".
        static string QuyCach(KhoiGio k)
        {
            if (k.Kieu == KieuGio.Quat) return ""; // cỡ ở block quạt là cỡ ống nối vào, không phải cỡ quạt
            bool thieu = k.ThieuCo; string s = Co(k.W1, k.H1, thieu), c2 = Co(k.W2, k.H2, thieu), c3 = Co(k.W3, k.H3, thieu);
            if (k.Kieu == KieuGio.Con && c2 != "") s = (long)k.W1 * Math.Max(k.H1, 1) >= (long)k.W2 * Math.Max(k.H2, 1) ? s + "-" + c2 : c2 + "-" + s; // vẽ xuôi hay ngược là một loại côn
            if (k.Kieu == KieuGio.Te || k.Kieu == KieuGio.Thap || k.Kieu == KieuGio.Chac)
            {
                if (c2 != "") s += "-" + c2;
                if (c3 != "" && c3 != (k.Kieu == KieuGio.Te ? Co(k.W1, k.H1, thieu) : c2)) s += "-" + c3;
            }
            if (k.Kieu == KieuGio.Thap && k.W4 > 0 && k.W4 != k.W1) s += " ra " + Co(k.W4, k.H4, thieu);
            string ei = (k.Ei ?? "").Trim(); int so;
            if (ei != "" && k.Kieu != KieuGio.Mieng) s = (s + " " + (int.TryParse(ei, out so) ? "EI" + so : ei)).Trim();
            if (k.Kem != "") s += " + " + k.Kem;
            if (k.Kieu == KieuGio.Co && Math.Abs(Goc(k) - 90) > 5) s += " góc " + Math.Round(Goc(k)) + "°";
            return s;
        }
        static string Co(int w, int h, bool thieuCo) { return w <= 0 ? "" : h > 0 ? w + "x" + h : thieuCo ? w + "x?" : "D" + w; }
    }
}
