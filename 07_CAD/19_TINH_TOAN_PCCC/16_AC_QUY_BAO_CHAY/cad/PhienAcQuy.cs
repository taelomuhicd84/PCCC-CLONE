// Phép tính 16 — ắc quy dự phòng của tủ trung tâm báo cháy: bảng thiết bị + tham số AQ_* ⇒ IQ, IA, C20, IC, IPSE, phép kiểm, thuyết minh.
// Công thức, căn cứ: 01_TRI_THUC_TINH/16_AC_QUY_BAO_CHAY.md; trị số TCVN: 03_DU_LIEU_TINH/ac_quy_7568_14.json. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.AcQuy
{
    /// Một dòng bảng thiết bị; giữ CHỮ như người dùng gõ (kiểu VN), đọc số lúc tính.
    public class TbAcQuy
    {
        public string Ma = "", Ten = "";
        public string Sl = "";      // số lượng (cái)
        public string SlBao = "";   // số cái cùng báo động; trống = tất cả (C.1.1 b "phụ tải toàn tải")
        public string Iq = "", Ia = ""; // dòng một cái theo catalogue: tĩnh (µA), báo cháy (mA, cả dòng lúc báo động chứ không phải phần tăng thêm)
    }

    public class KqAcQuy
    {
        public List<string> Loi = new List<string>();   // khác rỗng ⇒ không có số
        public double Iq = double.NaN, Ia = double.NaN, C20 = double.NaN, Ic = double.NaN, Ipse = double.NaN; // A, Ah
        public double CanC = double.NaN, CanNap = double.NaN, CanNguon = double.NaN; // C20 (Ah), IC, IPSE (A) làm tròn LÊN: số in ra và số đem so là một
        public SoTinh So;
    }

    public static class PhienAcQuy
    {
        public const string DU_LIEU = "ac_quy_7568_14.json", TRI_THUC = "16_AC_QUY_BAO_CHAY.md", TEN = "16 · Ắc quy báo cháy";
        public const string KHOA_IQ = "aq_iq_", KHOA_IA = "aq_ia_"; // khoá CaiDat + mã thiết bị: dòng điện đã gõ, nhớ cho lần quét sau
        public static readonly string[] MA_LUOI = { "AQ_TB", "AQ_TB_SL", "AQ_TB_SLBAO", "AQ_TB_IQ", "AQ_TB_IA" }; // neo nút ? của lưới thiết bị và các cột
        const string TC = "TCVN 7568-14:2025 ", PL = TC + "Phụ lục C (tham khảo), ";
        const string DV_IQ = "µA", DV_IA = "mA";
        const double IQ_MAX = 1e6, IA_MAX = 1e5;        // miền ô nhập (1 A tĩnh, 100 A báo cháy một thiết bị): bắt gõ nhầm, không phải trị số quy chuẩn

        // ----- phiên (một bản vẽ một lúc) -----
        public static readonly List<TbAcQuy> Tb = new List<TbAcQuy>();
        public static List<ThamSo> Ts = new List<ThamSo>();
        public static string BanVe = "", ThuMucKq = null;
        public static string DauBanVe = ""; // dấu riêng của lần quét, lệnh đặt cả vào Document.UserData (Lenh.TT_AcQuyCungBanVe)
        public static int SoTu;             // số tủ trung tâm trong vùng quét
        public static readonly List<string> LuuY = new List<string>(); // việc plugin tự làm ở lần quét gần nhất: in ở dòng lệnh và ở tóm tắt của trang
        static readonly Dictionary<string, string> slQuet = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // mã -> số đếm được ở lần quét gần nhất

        /// Tạo tham số mặc định nếu chưa có (đọc JSON ⇒ có thể ném lỗi thiếu file, báo người dùng).
        public static List<ThamSo> DamBaoThamSo() { if (Ts.Count == 0) Ts = TaoMacDinh(); return Ts; }

        /// Kết quả một lần quét: dòng gõ tay không mã giữ nguyên; dòng cũ cùng mã giữ Iq, Ia (và số báo động khi số lượng không đổi); số lượng theo bản vẽ,
        /// số lượng sửa tay chỉ còn khi bản vẽ vẫn đếm ra số như lần trước. Số sửa tay bị thay, dòng thêm lại, dòng bỏ: ghi vào LuuY.
        /// Bản vẽ khác bản vẽ quét lần trước ⇒ bỏ hết số liệu cũ (dòng gõ tay, tủ, ắc quy đã chọn là của công trình kia).
        public static void DatQuet(string banVe, List<TbAcQuy> quet, int soTu)
        {
            LuuY.Clear();
            if (KhacBanVe(banVe)) { Tb.Clear(); Ts.Clear(); slQuet.Clear(); }
            List<TbAcQuy> moi = new List<TbAcQuy>();
            List<string> nho = new List<string>(), bo = new List<string>();
            Dictionary<string, string> dem = new Dictionary<string, string>();
            foreach (TbAcQuy q in quet)
            {
                string truoc;
                bool daQuet = slQuet.TryGetValue(q.Ma, out truoc);
                dem[q.Ma] = q.Sl;
                TbAcQuy cu = Tb.Find(delegate(TbAcQuy t) { return t.Ma.Length > 0 && string.Equals(t.Ma, q.Ma, StringComparison.OrdinalIgnoreCase); });
                if (cu != null)
                {
                    if (cu.Iq.Length > 0) q.Iq = cu.Iq;
                    if (cu.Ia.Length > 0) q.Ia = cu.Ia;
                    double tay, may;
                    if (daQuet && DocSl(cu.Sl, out tay) == "" && DocSl(truoc, out may) == "" && tay != may)
                    {
                        if (q.Sl == truoc) q.Sl = cu.Sl;
                        else LuuY.Add(Ten(q) + ": số lượng sửa tay " + cu.Sl + " thay bằng số đếm " + q.Sl + " (lần quét trước đếm " + truoc + ").");
                    }
                    if (cu.Sl == q.Sl) q.SlBao = cu.SlBao;
                }
                else
                {
                    if (daQuet) LuuY.Add(Ten(q) + ": dòng đã xoá được thêm lại; không tính loại này thì gõ số lượng 0.");
                    if (q.Iq.Length + q.Ia.Length > 0) nho.Add(Ten(q));
                }
                moi.Add(q);
            }
            foreach (TbAcQuy t in Tb)
                if (t.Ma.Length == 0) moi.Add(t);
                else if (!dem.ContainsKey(t.Ma)) bo.Add(Ten(t));
            if (bo.Count > 0) LuuY.Add("Không có trong vùng quét, đã bỏ dòng: " + string.Join(", ", bo.ToArray()) + ".");
            if (nho.Count > 0) LuuY.Add("Dòng điện lấy theo lần gõ trước (nhớ theo mã thiết bị), khác hãng thì gõ lại: " + string.Join(", ", nho.ToArray()) + ".");
            Tb.Clear(); Tb.AddRange(moi);
            slQuet.Clear();
            foreach (KeyValuePair<string, string> p in dem) slQuet[p.Key] = p.Value;
            BanVe = banVe ?? ""; SoTu = soTu;
        }

        static string Ten(TbAcQuy t) { return t.Ten.Trim().Length > 0 ? t.Ten.Trim() : t.Ma.Length > 0 ? t.Ma : "(chưa đặt tên)"; }

        /// Số liệu đang giữ quét từ bản vẽ khác (số gõ tay chưa quét lần nào thì dùng được cho mọi bản vẽ).
        public static bool KhacBanVe(string banVe) { return BanVe.Length > 0 && !string.Equals(BanVe, banVe ?? "", StringComparison.OrdinalIgnoreCase); }

        public static KqAcQuy Tinh() { return Tinh(Tb, DamBaoThamSo(), SoTu, BanVe); }

        // ----- tham số -----
        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, NguonSo ng, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo();
            t.Ma = ma; t.Nhom = nhom; t.Ten = ten; t.KyHieu = ky; t.DonVi = dv; t.GiaTri = gt; t.GiaTriMacDinh = gt; t.Nguon = ng;
            t.Min = min; t.Max = max; t.CanCu = canCu; t.GhiChu = ghiChu;
            ds.Add(t);
            return t;
        }

        static double H(string khoa) { return HangSo.So(DU_LIEU, khoa); }
        static string V(double x) { return SoVn.VietGon(x, 6); }
        static string V3(double x) { return SoVn.VietGon(x, 3); }

        public static List<ThamSo> TaoMacDinh()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string TU = "Tủ (theo catalogue)", TG = "Thời gian, hệ số", CH = "Kiểm hàng đã chọn";
            O(d, "AQ_TEN", TU, "Tên tủ", "", "", "Tủ trung tâm báo cháy", NguonSo.MacDinh, double.NaN, double.NaN, "", "In ở tiêu đề bảng; mỗi tên một bảng trên bản vẽ");
            O(d, "AQ_IQ_TU", TU, "Dòng tĩnh của tủ", "I_tủ,q", "mA", "", NguonSo.Thieu, 0, IA_MAX, PL + "C.1.1 a", "Tủ tự tiêu thụ lúc thường trực, chưa kể thiết bị nối vào");
            O(d, "AQ_IA_TU", TU, "Dòng của tủ khi báo cháy", "I_tủ,a", "mA", "", NguonSo.Thieu, 0, IA_MAX, PL + "C.1.1 b", "Tủ tự tiêu thụ lúc báo cháy, chưa kể thiết bị nối vào");
            O(d, "AQ_IQ_PHU", TU, "Phụ trợ, thường trực", "IQANC", "mA", "0", NguonSo.MacDinh, 0, IA_MAX, TC + "5.13; Phụ lục C, công thức C.4", "Thiết bị khác ăn nguồn của tủ (bộ quay số, khoá từ, rơ le...)");
            O(d, "AQ_IA_PHU", TU, "Phụ trợ, báo cháy", "I_ANC,a", "mA", "0", NguonSo.MacDinh, 0, IA_MAX, TC + "5.13; Phụ lục C, C.1.1 b", "Thiết bị khác ăn nguồn của tủ, lúc báo cháy");
            O(d, "AQ_TQ", TG, "Thời gian thường trực", "TQ", "h", V(H("tq_h")), NguonSo.MacDinh, 0, 1000, TC + "5.13", "Ít nhất " + V(H("tq_h")) + " h");
            O(d, "AQ_TA", TG, "Thời gian báo cháy", "TA", "h", V(H("ta_h")), NguonSo.MacDinh, 0, 100, TC + "5.13", "Ít nhất " + V(H("ta_h")) + " h");
            O(d, "AQ_FC", TG, "Hệ số giảm dung lượng", "Fc", "", V(H("fc")), NguonSo.MacDinh, 1, 10, PL + "C.1.1 c", "Của ắc quy khi phóng điện ở IA. Trị điển hình " + V(H("fc")) + "; nhỏ hơn phải có số liệu hãng ắc quy");
            O(d, "AQ_HS", TG, "Hệ số hư hỏng ắc quy", "", "", V(H("hs")), NguonSo.MacDinh, double.NaN, double.NaN, PL + "công thức C.1", "Hằng số của công thức, không sửa").ChiDoc = true;
            O(d, "AQ_C_CHON", CH, "Dung lượng ắc quy chọn", "C_chọn", "Ah", "", NguonSo.MacDinh, 0, 1e5, PL + "C.1.1 d", "Trống = chỉ in trị số cần. Mắc nối tiếp ra 24 V: dung lượng Ah của một bình, không cộng");
            O(d, "AQ_I_NAP", CH, "Dòng nạp của tủ", "I_nạp", "A", "", NguonSo.MacDinh, 0, 1e4, PL + "C.2.3", "Trống = chỉ in trị số cần");
            O(d, "AQ_I_NGUON", CH, "Dòng ra nguồn chính", "I_nguồn", "A", "", NguonSo.MacDinh, 0, 1e4, PL + "C.3", "Trống = chỉ in trị số cần");
            return d;
        }

        public static ThamSo Tim(List<ThamSo> ds, string ma)
        {
            foreach (ThamSo t in ds) if (t.Ma == ma) return t;
            return null;
        }

        static double Lay(List<ThamSo> ts, string ma, bool batBuoc, List<string> loi)
        {
            ThamSo t = Tim(ts, ma);
            if (t == null) { loi.Add("thiếu tham số " + ma); return double.NaN; }
            string n = t.NgoaiMien();
            if (n.Length > 0) { loi.Add(n + " (" + ma + ")."); return double.NaN; }
            double x = t.So();
            if (double.IsNaN(x) && batBuoc) loi.Add("Thiếu: " + t.Ten + " (" + ma + ")" + (t.Nhom.IndexOf("catalogue", StringComparison.Ordinal) >= 0 ? " — lấy ở catalogue tủ." : "."));
            return x;
        }

        /// Đọc ô dòng điện: số kiểu VN; đơn vị ghi kèm phải là đơn vị của cột. Trả "" khi đọc được, ngược lại lý do.
        public static string DocDong(string s, string donVi, out double x)
        {
            x = double.NaN;
            string t = (s ?? "").Trim();
            if (t.Length == 0) return "thiếu (lấy ở catalogue; không đáng kể thì gõ 0)";
            string chu = Regex.Replace(t, @"[\d.,\s]", "").ToLowerInvariant().Replace('\u03BC', '\u00B5'); // chữ mu Hy Lạp ⇒ dấu micro
            if (chu == "ua") chu = "\u00B5a";
            if (chu.Length > 0 && chu != donVi.ToLowerInvariant()) return "\"" + t + "\": ô này nhập số theo " + donVi;
            double y = SoVn.DocSoNhap(t), max = donVi == DV_IQ ? IQ_MAX : IA_MAX;
            if (double.IsNaN(y)) return "\"" + t + "\" không phải số";
            if (y > max) return "\"" + t + "\" quá lớn, kiểm đơn vị (" + donVi + ")";
            x = y;
            return "";
        }

        public static string DocIq(string s, out double x) { return DocDong(s, DV_IQ, out x); }
        public static string DocIa(string s, out double x) { return DocDong(s, DV_IA, out x); }

        /// Số cái: số nguyên ≥ 0. Trả "" khi đọc được.
        public static string DocSl(string s, out double x)
        {
            x = SoVn.DocSoNhap(s);
            if (!double.IsNaN(x) && x >= 0 && x <= 1e6 && Math.Abs(x - Math.Round(x)) < 1e-9) return "";
            x = double.NaN;
            return "\"" + (s ?? "").Trim() + "\" không phải số nguyên";
        }

        // ----- tính -----
        class Dong { public string Ten; public double N, Nb, Iq, Ia; }

        public static KqAcQuy Tinh(List<TbAcQuy> tb, List<ThamSo> ts, int soTu, string banVe)
        {
            KqAcQuy kq = new KqAcQuy();
            List<Dong> ds = new List<Dong>();
            foreach (TbAcQuy t in tb)
            {
                if (t.Ma.Length == 0 && t.Ten.Trim().Length == 0 && t.Sl.Trim().Length == 0) continue; // dòng trống cuối lưới
                Dong d = new Dong();
                d.Ten = Ten(t);
                string l = DocSl(t.Sl, out d.N);
                if (l.Length > 0) { kq.Loi.Add(d.Ten + ": số lượng " + l + "."); continue; }
                if (d.N == 0) continue;
                d.Nb = d.N;
                if (t.SlBao.Trim().Length > 0)
                {
                    l = DocSl(t.SlBao, out d.Nb);
                    if (l.Length > 0) kq.Loi.Add(d.Ten + ": số báo động " + l + ".");
                    else if (d.Nb > d.N) kq.Loi.Add(d.Ten + ": số báo động " + V(d.Nb) + " lớn hơn số lượng " + V(d.N) + ".");
                }
                l = DocIq(t.Iq, out d.Iq);
                if (l.Length > 0) kq.Loi.Add(d.Ten + ": dòng tĩnh Iq " + l + ".");
                l = DocIa(t.Ia, out d.Ia);
                if (l.Length > 0) kq.Loi.Add(d.Ten + ": dòng báo cháy Ia " + l + ".");
                ds.Add(d);
            }
            double iqTu = Lay(ts, "AQ_IQ_TU", true, kq.Loi), iaTu = Lay(ts, "AQ_IA_TU", true, kq.Loi);
            double iqPhu = Lay(ts, "AQ_IQ_PHU", true, kq.Loi), iaPhu = Lay(ts, "AQ_IA_PHU", true, kq.Loi);
            double tq = Lay(ts, "AQ_TQ", true, kq.Loi), ta = Lay(ts, "AQ_TA", true, kq.Loi), fc = Lay(ts, "AQ_FC", true, kq.Loi);
            double cChon = Lay(ts, "AQ_C_CHON", false, kq.Loi), iNap = Lay(ts, "AQ_I_NAP", false, kq.Loi), iNguon = Lay(ts, "AQ_I_NGUON", false, kq.Loi);
            if (kq.Loi.Count > 0) return kq;

            double hs = H("hs"), hsNap = H("hs_nap"), tqNap = H("tq_nap_h"), taNap = H("ta_nap_h"), tNap = H("t_nap_h");
            double iqTb = 0, iaTb = 0; // mA
            List<string> thayIq = new List<string>(), thayIa = new List<string>(), donVi = new List<string>();
            bool motPhan = false;
            BangKq bTb = new BangKq();
            bTb.Ten = "THIẾT BỊ";
            bTb.Cot = new string[] { "Thiết bị", "Số lượng", "Số báo động", "Iq (µA/cái)", "Ia (mA/cái)", "Dòng tĩnh (mA)", "Dòng báo cháy (mA)" };
            foreach (Dong d in ds)
            {
                double q = d.N * d.Iq / 1000, a = d.Nb * d.Ia + (d.N - d.Nb) * d.Iq / 1000;
                iqTb += q; iaTb += a;
                thayIq.Add(V(d.N) + "·" + V(d.Iq));
                thayIa.Add(d.Nb < d.N ? "[" + V(d.Nb) + "·" + V(d.Ia) + " + " + V(d.N - d.Nb) + "·" + V(d.Iq) + "/1000]" : V(d.N) + "·" + V(d.Ia));
                if (d.Nb < d.N) motPhan = true;
                if (d.Ia * 1000 < d.Iq) donVi.Add(d.Ten);
                bTb.Them(MucDat.ThongTin, d.Ten, V(d.N), V(d.Nb), V(d.Iq), V(d.Ia), V3(q), V3(a));
            }
            bTb.Them(MucDat.ThongTin, "Tủ trung tâm", "", "", "", "", V3(iqTu), V3(iaTu));
            if (iqPhu > 0 || iaPhu > 0) bTb.Them(MucDat.ThongTin, "Phụ tải phụ trợ", "", "", "", "", V3(iqPhu), V3(iaPhu));
            double iqWs = iqTu + iqTb, iqT = iqWs + iqPhu, iaT = iaTu + iaPhu + iaTb; // mA
            bTb.Them(MucDat.ThongTin, "TỔNG (IQ, IA)", "", "", "", "", V3(iqT), V3(iaT));

            kq.Iq = iqT / 1000; kq.Ia = iaT / 1000;
            kq.C20 = TinhAcQuy.C20(kq.Iq, kq.Ia, tq, ta, fc, hs);
            kq.Ic = TinhAcQuy.DongNap(kq.Iq, kq.Ia, tqNap, taNap, tNap, hsNap);
            kq.Ipse = kq.Iq + kq.Ic;
            double canC = kq.CanC = TinhAcQuy.LamTronLen(kq.C20, 2);
            kq.CanNap = TinhAcQuy.LamTronLen(kq.Ic, 3); kq.CanNguon = TinhAcQuy.LamTronLen(kq.Ipse, 3);
            bool duC = cChon >= canC - 1e-9;

            SoTinh so = new SoTinh();
            kq.So = so;
            so.TieuDe = "Thuyết minh tính ắc quy dự phòng — " + Tim(ts, "AQ_TEN").GiaTri;
            so.HangMuc = TEN; so.BanVe = banVe; so.CheDo = string.IsNullOrEmpty(banVe) ? "Nhập tay" : "Theo bản vẽ";
            so.DsThamSo = ts;

            const string N1 = "Dòng điện", N2 = "Ắc quy và nguồn";
            so.ThemBuoc(N1, "Dòng tĩnh của thiết bị", "ΣIq = Σ n·Iq / 1000", "n: số lượng; Iq: dòng tĩnh một cái, µA (catalogue)",
                thayIq.Count == 0 ? "không có thiết bị" : "(" + string.Join(" + ", thayIq.ToArray()) + ")/1000", V3(iqTb), "mA", PL + "C.1.1 a");
            so.ThemBuoc(N1, "Dòng điện tổng ở tải trọng tĩnh", "IQ = IQWS + IQANC, IQWS = I_tủ,q + ΣIq", "IQWS: hệ thống báo cháy; IQANC: phụ tải phụ trợ, mA",
                "(" + V3(iqTu) + " + " + V3(iqTb) + ") + " + V3(iqPhu) + " = " + V3(iqT) + " mA", V(kq.Iq), "A", PL + "công thức C.4");
            so.ThemBuoc(N1, "Dòng điện tổng ở điều kiện báo cháy", "IA = I_tủ,a + I_ANC,a + Σ" + (motPhan ? " [n_b·Ia + (n − n_b)·Iq/1000]" : " n·Ia"),
                (motPhan ? "n_b: số cái cùng báo động; " : "") + "Ia: dòng một cái khi báo cháy, mA (catalogue)",
                V3(iaTu) + " + " + V3(iaPhu) + (thayIa.Count == 0 ? "" : " + " + string.Join(" + ", thayIa.ToArray())) + " = " + V3(iaT) + " mA", V(kq.Ia), "A", PL + "C.1.1 b");
            so.ThemBuoc(N2, "Dung lượng ắc quy, mức phóng điện 20 h", "C20 = " + V(hs) + "·[(IQ·TQ) + Fc·(IA·TA)]", "IQ, IA: A; TQ, TA: h; Fc: hệ số giảm dung lượng",
                V(hs) + "·[(" + V(kq.Iq) + "·" + V(tq) + ") + " + V(fc) + "·(" + V(kq.Ia) + "·" + V(ta) + ")]", SoVn.VietGon(kq.C20, 5), "Ah", PL + "công thức C.1");
            so.ThemBuoc(N2, "Dòng điện nạp nhỏ nhất", "IC = " + V(hsNap) + "·[(IQ·" + V(tqNap) + ") + (IA·" + V(taNap) + ")]/" + V(tNap), "nạp lại trong " + V(tNap) + " h đủ cho " + V(tqNap) + " h tĩnh + " + V(taNap) + " h báo cháy (C.2.1)",
                V(hsNap) + "·[(" + V(kq.Iq) + "·" + V(tqNap) + ") + (" + V(kq.Ia) + "·" + V(taNap) + ")]/" + V(tNap), SoVn.VietGon(kq.Ic, 4), "A", PL + "công thức C.2");
            so.ThemBuoc(N2, "Dòng điện tổng của nguồn chính", "IPSE = IQ + IC", "", V(kq.Iq) + " + " + SoVn.VietGon(kq.Ic, 4), SoVn.VietGon(kq.Ipse, 4), "A", PL + "công thức C.3");

            so.ThemKiem("Thời gian thường trực", "TQ ≥ " + V(H("tq_h")) + " h", V(tq) + " h", tq >= H("tq_h") - 1e-9, false, TC + "5.13");
            so.ThemKiem("Thời gian báo cháy", "TA ≥ " + V(H("ta_h")) + " h", V(ta) + " h", ta >= H("ta_h") - 1e-9, false, TC + "5.13");
            PhepKiem k = so.ThemKiem("Dung lượng ắc quy", "C_chọn ≥ C20 = " + V(canC) + " Ah", double.IsNaN(cChon) ? "chưa nhập" : V(cChon) + " Ah",
                duC, double.IsNaN(cChon), PL + "công thức C.1");
            if (double.IsNaN(cChon)) k.GhiChu = "Chọn ắc quy ≥ " + V(canC) + " Ah rồi nhập AQ_C_CHON.";
            KiemHang(so, "Dòng nạp của tủ", "I_nạp ≥ IC = ", kq.CanNap, iNap, PL + "C.2.3");
            KiemHang(so, "Dòng ra của bộ nguồn chính", "I_nguồn ≥ IPSE = ", kq.CanNguon, iNguon, PL + "C.3");
            if (fc < H("fc") - 1e-9)
                so.ThemKiem("Hệ số giảm dung lượng", "Fc ≥ " + V(H("fc")), V(fc), false, true, PL + "C.1.1 c").GhiChu = "Nhỏ hơn trị điển hình: phải có số liệu của hãng ắc quy ở dòng phóng IA.";
            if (motPhan)
                so.ThemKiem("Phụ tải toàn tải", "mọi thiết bị cùng báo động", "có thiết bị chỉ tính một phần", false, true, PL + "C.1.1 b").GhiChu = "C.1.1 b xác định IA ở phụ tải toàn tải: ghi rõ lý do vào hồ sơ.";
            if (donVi.Count > 0)
                so.ThemKiem("Đơn vị dòng điện", "Ia ≥ Iq", string.Join("; ", donVi.ToArray()), false, true, "").GhiChu = "Dòng báo cháy nhỏ hơn dòng tĩnh: kiểm lại đơn vị (Iq theo µA, Ia theo mA).";
            if (ds.Count == 0)
                so.ThemKiem("Thiết bị nối vào tủ", "có ít nhất một loại", "chưa có", false, true, "").GhiChu = "Mới tính dòng của riêng tủ: quét thiết bị hoặc thêm dòng.";
            if (soTu > 1)
                so.ThemKiem("Số tủ trung tâm trong vùng quét", "một tủ", soTu + " tủ", false, true, "").GhiChu = "Mỗi tủ có ắc quy riêng: quét lại vùng thiết bị của từng tủ, đặt tên tủ khác nhau.";

            BangKq bKq = new BangKq();
            bKq.Ten = "KẾT QUẢ (làm tròn lên)";
            bKq.Cot = new string[] { "Đại lượng", "Công thức", "Giá trị", "Đơn vị" };
            bKq.Them(MucDat.ThongTin, "Dung lượng ắc quy C20", "C20 = " + V(hs) + "[(IQ·TQ) + Fc(IA·TA)], TQ = " + V(tq) + " h, TA = " + V(ta) + " h, Fc = " + V(fc), V(canC), "Ah");
            bKq.Them(MucDat.ThongTin, "Dòng điện nạp IC", "IC = " + V(hsNap) + "[(IQ·" + V(tqNap) + ") + (IA·" + V(taNap) + ")]/" + V(tNap), V(kq.CanNap), "A");
            bKq.Them(MucDat.ThongTin, "Dòng nguồn chính IPSE", "IPSE = IQ + IC", V(kq.CanNguon), "A");
            MucDat kl = so.KetLuan();
            bKq.Them(k.Muc, "Kết luận", double.IsNaN(cChon) ? "Chọn ắc quy ≥ " + V(canC) + " Ah" : "Ắc quy chọn " + V(cChon) + (duC ? " Ah ≥ " : " Ah < ") + V(canC) + " Ah", SoTinh.ChuMuc(kl), "");
            so.Bang.Add(bTb); so.Bang.Add(bKq);

            so.GhiChu.Add("Bắt buộc theo 5.13: ắc quy đủ " + V(H("tq_h")) + " h thường trực và " + V(H("ta_h") * 60) + " min khi có cháy, được nạp tự động. Phụ lục C (công thức C.1–C.4) là phụ lục tham khảo.");
            so.GhiChu.Add("Dòng điện của tủ và thiết bị là số người dùng nhập theo catalogue; đổi hãng thì kiểm lại.");
            so.GhiChu.Add("Ắc quy đặt nơi ngoài khoảng 15 °C đến 30 °C: dùng thêm hệ số của nhà sản xuất ắc quy (C.1.2).");
            return kq;
        }

        // Thông số hãng: chưa nhập ⇒ THÔNG TIN "cần ≥ …" (không kéo kết luận); đã nhập ⇒ ĐẠT / KHÔNG ĐẠT.
        static void KiemHang(SoTinh so, string ten, string dieuKien, double can, double co, string canCu)
        {
            PhepKiem k = so.ThemKiem(ten, dieuKien + V(can) + " A", double.IsNaN(co) ? "chưa nhập" : V(co) + " A", co >= can - 1e-9, false, canCu);
            if (!double.IsNaN(co)) return;
            k.Muc = MucDat.ThongTin;
            k.GhiChu = "Đối chiếu catalogue tủ: cần ≥ " + V(can) + " A.";
        }

        // ----- xuất -----
        /// Một dòng JSON (số InvariantCulture) cho bộ thử và cho AI đọc dòng lệnh.
        public static string KqJson(KqAcQuy kq)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            o["iq_a"] = So6(kq.Iq); o["ia_a"] = So6(kq.Ia); o["c20_ah"] = So6(kq.C20); o["ic_a"] = So6(kq.Ic); o["ipse_a"] = So6(kq.Ipse);
            o["ket_luan"] = kq.So == null ? null : kq.So.KetLuan().ToString();
            o["loi"] = kq.Loi;
            return DocJson.Viet(o);
        }
        static object So6(double x) { return double.IsNaN(x) ? null : (object)Math.Round(x, 6); }

        public static string GhiThuyetMinh(KqAcQuy kq, string thuMuc)
        {
            string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(TRI_THUC));
            return ThuyetMinhHtml.Ghi(kq.So, md == null ? null : MdHtml.LayMuc(md, 9), thuMuc, "AC_QUY_BAO_CHAY");
        }
    }
}
