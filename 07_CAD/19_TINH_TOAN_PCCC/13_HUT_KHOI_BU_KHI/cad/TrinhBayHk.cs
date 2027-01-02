// Phép tính 13 hút khói — bảng, ghi chú, hình mặt bằng tuyến cho trang, bản vẽ, thuyết minh. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class TrinhBayHk
    {
        const string LOP_BAT_LOI = "BATLOI";                            // chỉ để in PNG, bản vẽ bỏ

        public static string TenHe(KqHk kq) { string t = Hk.Chu(kq.Ts, "HK_TEN"); return t.Length > 0 ? t : "HK-01"; }

        /// "Q quạt = 19.328 m³/h…", kèm số tính khi người dùng gõ đè.
        public static string CauLuuLuong(KqHk kq)
        {
            string ro = kq.QRo > 0 ? ", gồm " + SoVn.Viet(kq.QRo, 0) + " m³/h khí rò qua van đóng" : "";
            if (Hk.Chu(kq.Ts, "HK_Q").Length == 0) return "Q quạt = " + SoVn.Viet(kq.QQuat, 0) + " m³/h, theo số tính" + ro;
            return "Q do người dùng nhập: " + SoVn.Viet(kq.QQuat, 0) + (double.IsNaN(kq.QTinh) ? " m³/h; chưa có Q tính vì chưa quét vùng" : "; Q tính: " + SoVn.Viet(kq.QTinh, 0) + " m³/h" + ro);
        }

        /// "Lớn nhất": tuyến bất lợi có thể là của vùng có Q nhỏ hơn Q quạt; khi đó nói bảng cột áp tính cho vùng nào. Không phải ca này ⇒ "".
        public static string CauKichBan(KqHk kq)
        {
            if (kq.Dong == null || kq.Tuyen == null) return "";
            double q = kq.Dong.Find(delegate(DongCotAp d) { return d.Loai == LoaiDong.Ong; }).Q;
            if (!(q < kq.QQuat * (1 - 1e-6))) return "";
            NutHk dau = kq.Tuyen.Nut.Find(delegate(NutHk n) { return n.So == 1; });
            int m = dau.Mieng.Find(delegate(int x) { return Math.Abs(kq.Vung[kq.Tuyen.Mieng[x].Vung].Q * kq.QQuat / kq.QKhoi() - q) <= 1e-6 * q; });   // hai miệng đối diện có thể thuộc hai vùng
            return "Cột áp tính khi chỉ hút " + kq.Vung[kq.Tuyen.Mieng[m].Vung].Ten() + ", " + SoVn.Viet(q, 0) + " m³/h; quạt chọn theo Q = " + SoVn.Viet(kq.QQuat, 0) + " m³/h";
        }

        /// "ĐẠT, còn 5 số tạm tính (*)". Số tạm tính không đổi mức.
        public static string KetLuan(KqHk kq)
        {
            return SoTinh.ChuMuc(kq.So.KetLuan()) + (kq.SoTam() > 0 ? ", còn " + kq.SoTam() + " số tạm tính (*)" : "");
        }

        /// du = true: bảng cột áp đủ cột như Excel (trang); false: bảng gọn (bản vẽ, thuyết minh).
        public static List<BangKq> Bang(KqHk kq, bool du)
        {
            List<BangKq> ds = new List<BangKq>();
            if (kq.Dong != null && kq.Tuyen != null)
            {
                List<int> thuTu = new List<int>();
                List<DongCotAp> ong = new List<DongCotAp>();
                for (int i = 0; i < kq.Tuyen.Nut.Count; i++) thuTu.Add(i);
                thuTu.Sort(delegate(int a, int b) { return kq.Tuyen.Nut[a].So.CompareTo(kq.Tuyen.Nut[b].So); });
                foreach (int i in thuTu)
                {
                    NutHk n = kq.Tuyen.Nut[i];
                    DongCotAp d = new DongCotAp();
                    d.Loai = LoaiDong.Ong; d.Rong = n.Rong; d.Cao = n.Cao; d.Q = n.Q; d.Nham = Hk.So(kq.Ts, "HK_NHAM");
                    d.L = i == 0 ? Hk.Tron2(Hk.So(kq.Ts, "HK_LX")) : n.L; d.Tam = i == 0 && d.L > 0 && Hk.Tam(kq.Ts, "HK_LX");
                    ong.Add(d);
                }
                double x, y;
                CotApHk.Cong(ong, out x, out y);                        // V, Pa/m của MỌI đoạn, kể cả đoạn ngoài tuyến bất lợi
                ds.Add(BangCotAp(kq, du));
                ds.Add(BangDoan(kq, thuTu, ong));
                if (!du) ds.Add(BangMaSat(kq, thuTu, ong));
            }
            if (kq.Vung.Count > 0) ds.Insert(Math.Min(2, ds.Count), BangVung(kq));
            return ds;
        }

        static BangKq Moi(string ten, params string[] cot) { BangKq b = new BangKq(); b.Ten = ten; b.Cot = cot; return b; }
        static string Sao(string s, bool tam) { return tam ? s + " *" : s; }
        static string Co(int rong, int cao) { return rong > 0 ? Hk.VietCo(rong, cao) : "—"; }

        static BangKq BangCotAp(KqHk kq, bool du)
        {
            BangKq b = Moi("CỘT ÁP QUẠT — " + TenHe(kq), du
                ? new string[] { "TT", "Hạng mục", "Rộng\n(mm)", "Cao\n(mm)", "L (m)", "SL", "Q\n(m³/h)", "Q\n(l/s)", "A\n(mm²)", "P\n(mm)", "V\n(m/s)", "Dh\n(mm)", "Re", "ε\n(mm)", "f'", "f", "Pv\n(Pa)", "Co", "Pa/m", "ΔP một cái\n(Pa)", "ΔP\n(Pa)", "Ghi chú" }
                : new string[] { "TT", "Hạng mục", "Cỡ (mm)", "SL", "L (m)", "Q (m³/h)", "V (m/s)", "Co", "ΔP (Pa)", "Ghi chú" });
            b.HoSo = !du;
            for (int i = 0; i < kq.Dong.Count; i++)
            {
                DongCotAp d = kq.Dong[i];
                bool ong = d.Loai == LoaiDong.Ong, pk = d.Loai == LoaiDong.PhuKien, tb = !ong && !pk;
                string tt = (i + 1).ToString(), sl = d.SoLuong.ToString(), q = tb ? "" : SoVn.Viet(d.Q, 0), v = tb ? "" : SoVn.Viet(d.V, 2);
                string l = ong ? Sao(SoVn.Viet(d.L, 2), d.Tam) : "", co = pk ? Sao(SoVn.Viet(d.Co, 2), d.Tam) : "", dp = SoVn.Viet(d.U, 2);
                if (!du) b.Them(d.Tam ? MucDat.CanhBao : MucDat.ThongTin, tt, d.Ten, Co(d.Rong, d.Cao), sl, l, q, v, co, Sao(dp, tb && d.Tam), d.GhiChu);
                else
                    b.Them(d.Tam ? MucDat.CanhBao : MucDat.ThongTin, tt, d.Ten, d.Rong > 0 ? d.Rong.ToString() : "—", d.Rong > 0 ? d.Cao.ToString() : "—", l, sl, q, tb ? "" : SoVn.Viet(d.Q / 3.6, 1),
                        tb ? "" : SoVn.Viet(d.A, 0), ong ? SoVn.Viet(d.P, 0) : "", v, ong ? SoVn.Viet(d.Dh, 1) : "", ong ? SoVn.Viet(d.Re, 0) : "", ong ? SoVn.VietGon(d.Nham, 3) : "",
                        ong ? SoVn.Viet(d.F1, 4) : "", ong ? SoVn.Viet(d.F, 4) : "", tb ? "" : SoVn.Viet(d.Pv, 2), co, ong ? SoVn.Viet(d.PaM, 2) : "",
                        ong ? "" : Sao(SoVn.Viet(d.T, 2), tb && d.Tam), dp, d.GhiChu);
            }
            int n = kq.Dong.Count, cotSo = b.Cot.Length - 2;
            Action<string, double, MucDat, string> Cuoi = delegate(string ten, double x, MucDat m, string ghi)
            {
                string[] o = new string[b.Cot.Length];
                for (int c = 0; c < o.Length; c++) o[c] = "";
                o[0] = (++n).ToString(); o[1] = ten; o[cotSo] = SoVn.Viet(x, 2); o[cotSo + 1] = ghi;
                b.Them(m, o);
            };
            Cuoi("An toàn " + SoVn.Viet(Hk.AN_TOAN * 100, 0) + " %", kq.AnToan, MucDat.ThongTin, "trên tổng các dòng trên");
            Cuoi("Tổng tổn thất", kq.Tong, MucDat.ThongTin, "cột áp cần");
            Cuoi("Cột áp quạt chọn", kq.HChon, kq.HChon >= kq.HCan ? MucDat.Dat : MucDat.KhongDat, Hk.Chu(kq.Ts, "HK_H").Length > 0 ? "theo số nhập" : "gợi ý, chưa chọn quạt");
            b.Them(kq.So.KetLuan() == MucDat.KhongDat ? MucDat.KhongDat : MucDat.Dat, (++n).ToString(), "Kết luận", KetLuan(kq));
            if (Hk.Chu(kq.Ts, "HK_Q").Length > 0 || kq.QRo > 0) b.Them(MucDat.ThongTin, (++n).ToString(), "Lưu lượng quạt", CauLuuLuong(kq));
            string kichBan = CauKichBan(kq);
            if (kichBan.Length > 0) b.Them(MucDat.ThongTin, (++n).ToString(), "Lưu lượng tính cột áp", kichBan);
            if (kq.SoTam() > 0) b.Them(MucDat.CanhBao, "(*)", "Số tạm tính", "Thay bằng số catalogue hoặc số đo thật.");
            return b;
        }

        static BangKq BangDoan(KqHk kq, List<int> thuTu, List<DongCotAp> ong)
        {
            BangKq b = Moi("ĐOẠN ỐNG THAM KHẢO — " + TenHe(kq), "Đoạn", "Q (m³/h)", "Cỡ (mm)", "V (m/s)", "Pa/m", "L (m)", "Chịu lửa", "Miệng ở\nđầu đoạn", "Tuyến\nbất lợi");
            b.HoSo = true;
            for (int k = 0; k < thuTu.Count; k++)
            {
                NutHk n = kq.Tuyen.Nut[thuTu[k]];
                List<string> co = new List<string>(), mieng = new List<string>();
                foreach (int m in n.Mieng) co.Add(kq.Tuyen.Mieng[m].Rong > 0 ? Hk.VietCo(kq.Tuyen.Mieng[m].Rong, kq.Tuyen.Mieng[m].Cao) : "chưa rõ cỡ");
                for (int i = 0; i < co.Count; i++) if (co.IndexOf(co[i]) == i) mieng.Add(co.FindAll(delegate(string s) { return s == co[i]; }).Count + " × " + co[i]);
                DongCotAp d = ong[k];
                b.Them(d.Tam ? MucDat.CanhBao : MucDat.ThongTin, kq.Tuyen.Doan(thuTu[k]) + (thuTu[k] == 0 ? " (ống xả)" : ""), SoVn.Viet(d.Q, 0), Co(d.Rong, d.Cao), SoVn.Viet(d.V, 2), SoVn.Viet(d.PaM, 2),
                    Sao(SoVn.Viet(d.L, 2), d.Tam), thuTu[k] == 0 ? PhienHutKhoi.EiXa(kq.Ts) : Hk.Chu(kq.Ts, "HK_EI"), string.Join(", ", mieng.ToArray()), n.BatLoi || thuTu[k] == 0 ? "x" : "");
            }
            return b;
        }

        static BangKq BangMaSat(KqHk kq, List<int> thuTu, List<DongCotAp> ong)
        {
            BangKq b = Moi("MA SÁT", "Đoạn", "A (mm²)", "P (mm)", "Dh (mm)", "Re", "ε (mm)", "f'", "f", "Pv (Pa)", "Pa/m");
            for (int k = 0; k < thuTu.Count; k++)
            {
                DongCotAp d = ong[k];
                b.Them(MucDat.ThongTin, kq.Tuyen.Doan(thuTu[k]), SoVn.Viet(d.A, 0), SoVn.Viet(d.P, 0), SoVn.Viet(d.Dh, 1), SoVn.Viet(d.Re, 0), SoVn.VietGon(d.Nham, 3),
                    SoVn.Viet(d.F1, 4), SoVn.Viet(d.F, 4), SoVn.Viet(d.Pv, 2), SoVn.Viet(d.PaM, 3));
            }
            return b;
        }

        static readonly string[] GAMMA = { "gamma_ran", "gamma_soi", "gamma_long_khi", "gamma_hanh_lang", "gamma_hanh_lang" };  // theo thứ tự Hk.LOAI_VUNG

        static BangKq BangVung(KqHk kq)
        {
            BangKq b = Moi("LƯU LƯỢNG VÙNG", "Vùng", "Loại", "A (m²)", "Số bể", "Pf (m)\nhoặc B × n", "G (kg/h)", "Q (m³/h)", "Số miệng cần\ntheo Q, A");
            foreach (VungHk v in kq.Vung)
            {
                int loai = Hk.Chon(v.Ts, "HK_VLOAI");
                string pf;
                if (v.HanhLang())
                {
                    bool ngoai;
                    double rong = Hk.So(v.Ts, "HK_VB");
                    pf = SoVn.VietGon(rong, 2) + " × " + SoVn.Viet(BangCoHk.Tra("H1", loai == Hk.LOAI_CONG_CONG ? 1 : 0, rong, out ngoai), 2);
                }
                else pf = SoVn.Viet(Hk.Chon(v.Ts, "HK_VSPK") == 1 ? H("pf_sprinkler") : Math.Min(H("pf_max"), Math.Max(H("pf_min"), H("pf_he_so") * Math.Sqrt(v.A / v.SoBe))), 2);
                double g = v.Q * H(GAMMA[Math.Max(0, loai)]) / 9.81;     // đổi ngược từ Q: luôn khớp số của lõi
                b.Them(MucDat.ThongTin, v.Ten(), Hk.Chu(v.Ts, "HK_VLOAI"), SoVn.Viet(v.A, 2), v.SoBe.ToString(), pf, SoVn.Viet(g, 0), SoVn.Viet(v.Q, 0), v.SoMieng.ToString());
            }
            return b;
        }
        static double H(string khoa) { return HangSo.So(PhienHutKhoi.DU_LIEU, khoa); }

        /// Điền So.TieuDe, HangMuc, LuuYDau, Bang (gọn), GhiChu.
        public static void Dien(KqHk kq)
        {
            SoTinh so = kq.So;
            so.TieuDe = "Tính lưu lượng và cột áp quạt hút khói, hệ " + TenHe(kq);
            so.HangMuc = Hk.TEN; so.TenAnh = "MẶT BẰNG TUYẾN ỐNG";
            List<string> tam = new List<string>();
            if (kq.Dong != null) foreach (DongCotAp d in kq.Dong) if (d.Tam) tam.Add(d.Ten);
            so.LuuYDau = Hk.THAM_KHAO + (tam.Count > 0 ? "\nCòn " + tam.Count + " số tạm tính (*): " + string.Join("; ", tam.ToArray()) + "." : "")
                + (Hk.Chu(kq.Ts, "HK_Q").Length > 0 || kq.QRo > 0 ? "\n" + CauLuuLuong(kq) + "." : "") + (kq.Dong != null && Hk.So(kq.Ts, "HK_LX") > 0 ? "\n" + PhienHutKhoi.CAU_EI_XA : "");
            so.ChuThichAnh = "Mặt bằng tuyến ống. Nét đỏ: tuyến bất lợi nhất; số trong vòng tròn: số nút; vòng tròn không số: quạt. Ống xả, trục đứng không có trên mặt bằng.";
            so.Bang = Bang(kq, false);
            so.GhiChu.AddRange(new string[] {
                "Phụ lục H của TCVN 5687:2024 là phụ lục tham khảo. Cột áp tính theo khí tiêu chuẩn như bảng mẫu. H cần là cột áp toàn phần: catalogue ghi áp tĩnh thì cộng áp động ở cửa ra quạt rồi mới so.",
                "Hệ số co cong, co vát (ASHRAE CR3-1, CR3-6) không kèm hiệu chỉnh Reynolds.",
                "Chưa kể lọt khí " + (kq.QRo > 0 ? "" : "qua van đóng và ") + "qua thành ống, tổn thất hộp góp ở quạt.",
                "Trường hợp được miễn hút khói: xem QCVN 06, D.3. Gara kín tự lái xe vào chỗ đỗ không được miễn theo đoạn a, b.",
                "Giới hạn chịu lửa của ống, van: QCVN 06, D.9 b, c. Ống được miễn khi nằm trong kênh, giếng kỹ thuật có bao che ngăn cháy với giới hạn chịu lửa tương đương (CHÚ THÍCH 1), hoặc khi đủ cả ba điều kiện ở CHÚ THÍCH 4 (chiều dày thép, sprinkler trên và dưới ống, giá treo đỡ); van thì không được miễn.",
                "Chỗ đặt quạt: QCVN 06, D.9. Trong gian phòng riêng có kết cấu bao che chịu lửa không thấp hơn yêu cầu của ống dẫn khói đi xuyên qua nó, hoặc ngay trong gian phòng mà quạt bảo vệ; trên mái, ngoài nhà thì phải có bao che không cho người lạ tiếp cận; trên tường ngoài thì phải đáp ứng D.9 d.",
                "Bù khí: phải thiết kế cấp không khí vào theo QCVN 06, D.14.5; bảng này chưa tính.",
                "Vị trí xả khói: QCVN 06, D.9 d (khoảng cách tới cửa hút không khí, ô cửa, mặt đất)." });
        }

        // ===== Hình mặt bằng =====

        /// Khung chữ nhật xoay: chữ, vòng số, nét ống (cao 0). W, H = nửa cạnh.
        class Khung
        {
            public double X, Y, C, S, W, H;
            public Khung(double x, double y, double goc, double w, double h) { X = x; Y = y; C = Math.Cos(goc); S = Math.Sin(goc); W = w; H = h; }
            public static bool De(Khung a, Khung b)
            {
                double dx = b.X - a.X, dy = b.Y - a.Y, r = a.W + a.H + b.W + b.H;
                if (Math.Abs(dx) >= r || Math.Abs(dy) >= r) return false;
                foreach (double[] n in new double[][] { new double[] { a.C, a.S }, new double[] { -a.S, a.C }, new double[] { b.C, b.S }, new double[] { -b.S, b.C } })
                    if (Math.Abs(dx * n[0] + dy * n[1]) >= a.Ban(n) + b.Ban(n) - 1e-9) return false;
                return true;
            }
            /// Lọt hẳn trong một vùng (bốn góc và tâm).
            public bool Lot(List<VungHk> vung)
            {
                return vung.Exists(v => new double[][] { new double[] { 0, 0 }, new double[] { 1, 1 }, new double[] { 1, -1 }, new double[] { -1, 1 }, new double[] { -1, -1 } }
                    .All(d => DungTuyenHk.TrongVung(v, X + d[0] * W * C - d[1] * H * S, Y + d[0] * W * S + d[1] * H * C)));
            }
            double Ban(double[] n) { return W * Math.Abs(C * n[0] + S * n[1]) + H * Math.Abs(-S * n[0] + C * n[1]); }
        }

        /// Đặt chữ ở chỗ đầu tiên không đè gì; không có thì chỗ đè ít nhất (đè chữ nặng hơn đè nét). boDuoc: hết chỗ thì thôi, trả false. trong: chữ thò ra khỏi các vùng này cũng tính là đè.
        static bool Dat(HinhPhang h, List<Khung> chu, List<Khung> net, ChuPhang t, double w, double cao, IEnumerable<double[]> cho, bool boDuoc, List<VungHk> trong = null)
        {
            int it = int.MaxValue;
            Khung tot = null;
            foreach (double[] p in cho)
            {
                Khung k = new Khung(p[0], p[1], t.Goc, w / 2, cao / 2);
                int n = 0;
                foreach (Khung x in chu) if (Khung.De(k, x)) n += 10;
                foreach (Khung x in net) if (Khung.De(k, x)) n++;
                if (trong != null && !k.Lot(trong)) n += 3;
                if (n < it) { it = n; tot = k; }
                if (n == 0) break;
            }
            if (tot == null || (boDuoc && it > 0)) return false;
            t.U = tot.X; t.V = tot.Y;
            h.Chu.Add(t); chu.Add(tot);
            return true;
        }

        static ChuPhang ChuMoi(string chu, double cao, double goc, string lop) { ChuPhang t = new ChuPhang(); t.Chu = chu; t.Cao = cao; t.Goc = goc; t.Lop = lop; return t; }
        static void Net(HinhPhang h, string lop, bool kin, params double[][] dinh) { NetPhang n = new NetPhang(); n.Lop = lop; n.Kin = kin; n.Dinh.AddRange(dinh); h.Net.Add(n); }
        static void Lop(HinhPhang h, string ten, short mau, int net) { LopPhang l = new LopPhang(); l.Mau = mau; l.Net = net; h.Lop[ten] = l; }
        static void Tron(HinhPhang h, string lop, double x, double y, double r) { Net(h, lop, true, new double[] { x - r, y, 1 }, new double[] { x + r, y, 1 }); }

        const double GAN_QUAT = 5;                                      // m, quy ước: nhãn của đoạn cách quạt chừng này thì được đưa ra ngoài nhà
        const double LAP_NHAN = 10;                                     // m, quy ước: ống thẳng cứ chừng này ghi lại cỡ một lần

        /// Mét, hệ cục bộ; dùng cho PNG và cho bản vẽ. Chu[i − 1] là nhãn cỡ của Nut[i], ngay sau đó là nhãn lặp; lap[j] = {nút của Chu[j], nút mang nhãn in của khúc ống đó}. Chưa có bảng cột áp ⇒ chỉ ranh và tên vùng.
        public static HinhPhang Hinh(KqHk kq, double caoChu, List<int[]> lap = null)
        {
            HinhPhang h = new HinhPhang();
            lap = lap ?? new List<int[]>();
            Lop(h, Hk.LOP_VUNG, 2, 0); Lop(h, Hk.LOP_TUYEN, 30, 0); Lop(h, Hk.LOP_MIENG, 4, 0); Lop(h, Hk.LOP_NHAN, 7, 0); Lop(h, Hk.LOP_SOAT, 8, 0); Lop(h, LOP_BAT_LOI, 1, 50);
            List<Khung> chu = new List<Khung>(), net = new List<Khung>();
            foreach (VungHk v in kq.Vung)
            {
                Net(h, Hk.LOP_VUNG, true, v.Bien.ToArray());
                foreach (List<double[]> lo in v.Lo) Net(h, Hk.LOP_VUNG, true, lo.ToArray());
            }
            if (kq.Tuyen != null && kq.Dong != null) VeTuyen(h, kq, caoChu, chu, net, lap);
            foreach (NetPhang n in h.Net)                               // tên vùng tránh cả ranh, lỗ
                if (n.Lop == Hk.LOP_VUNG)
                    for (int i = 0; i < n.Dinh.Count; i++)
                    {
                        double[] p = n.Dinh[i], q = n.Dinh[(i + 1) % n.Dinh.Count];
                        double dx = q[0] - p[0], dy = q[1] - p[1];
                        net.Add(new Khung((p[0] + q[0]) / 2, (p[1] + q[1]) / 2, Math.Atan2(dy, dx), Math.Sqrt(dx * dx + dy * dy) / 2, 0));
                    }
            foreach (VungHk v in kq.Vung)
            {
                ChuPhang t = ChuMoi(v.Ten(), 1.2 * caoChu, 0, Hk.LOP_SOAT);
                Dat(h, chu, net, t, HinhPhang.RongChu(t.Chu, t.Cao), 1.5 * t.Cao, ChoTrongVung(v), false);
            }
            return h;
        }

        static void VeTuyen(HinhPhang h, KqHk kq, double cao, List<Khung> chu, List<Khung> net, List<int[]> lap)
        {
            HinhHk ve = kq.Ve;
            List<NutHk> nut = kq.Tuyen.Nut;
            double[] goc = new double[nut.Count];                       // góc đọc xuôi của đoạn i, trong (−90°; 90°]
            for (int i = 1; i < nut.Count; i++)
            {
                NutHk a = nut[i], b = nut[a.Cha];
                double g = Math.Atan2(b.Y - a.Y, b.X - a.X), dai = Dai(a, b);
                Net(h, Hk.LOP_TUYEN, false, new double[] { a.X, a.Y }, new double[] { b.X, b.Y });
                if (a.BatLoi) Net(h, LOP_BAT_LOI, false, new double[] { a.X, a.Y }, new double[] { b.X, b.Y });
                for (int p = -1; p <= 1; p += 2)                        // hai mép ống; tim không in nên chữ nằm đè được
                    net.Add(new Khung((a.X + b.X) / 2 - p * a.Rong / 2000.0 * Math.Sin(g), (a.Y + b.Y) / 2 + p * a.Rong / 2000.0 * Math.Cos(g), g, dai / 2, 0));
                goc[i] = g > Math.PI / 2 + 1e-9 ? g - Math.PI : g <= -Math.PI / 2 + 1e-9 ? g + Math.PI : g;
            }
            if (nut.Count > 1) goc[0] = goc[1];
            for (int i = 0; i < nut.Count; i++)
                foreach (int m in nut[i].Mieng)
                {
                    MiengHk x = kq.Tuyen.Mieng[m];
                    double w = (x.Rong > 0 ? x.Rong : 400) / 2000.0, c = (x.Rong > 0 ? x.Cao : 200) / 2000.0, cs = Math.Cos(goc[i]), sn = Math.Sin(goc[i]);   // không rõ cỡ: ô 400x200 chỉ để thấy chỗ
                    Net(h, Hk.LOP_MIENG, true, new double[] { x.X - w * cs + c * sn, x.Y - w * sn - c * cs }, new double[] { x.X + w * cs + c * sn, x.Y + w * sn - c * cs },
                        new double[] { x.X + w * cs - c * sn, x.Y + w * sn + c * cs }, new double[] { x.X - w * cs - c * sn, x.Y - w * sn + c * cs });
                    net.Add(new Khung(x.X, x.Y, goc[i], w, c));
                }
            Tron(h, Hk.LOP_MIENG, nut[0].X, nut[0].Y, 0.3);
            net.Add(new Khung(nut[0].X, nut[0].Y, 0, 0.3, 0.3));

            if (ve != null)
                foreach (double[] k in new double[][] { ve.Quat, ve.Van }) if (k != null) net.Add(new Khung(k[0], k[1], k[2], k[3], k[4]));
            foreach (List<double[]> k in ChuoiKt(kq, cao))              // chừa chỗ cho chuỗi kích thước và số của nó
            {
                double[] a = k[0], b = k[k.Count - 2], q = k[k.Count - 1];
                net.Add(new Khung(q[0], q[1], Math.Atan2(b[1] - a[1], b[0] - a[0]), DungTuyenHk.Cach(a[0], a[1], b[0], b[1]) / 2, 1.7 * cao));
            }

            string ei = Hk.Chu(kq.Ts, "HK_EI").Replace(" ", "");
            List<VungHk> hep = kq.Vung.Exists(v => v.HanhLang()) ? kq.Vung : null; // hành lang hẹp: nhãn nằm trong lòng hành lang, không đè phòng bên
            Func<int, ChuPhang> nhanCo = i => ChuMoi(Hk.VietCo(nut[i].Rong, nut[i].Cao) + (ei.Length > 0 ? " " + ei : ""), cao, goc[i], Hk.LOP_NHAN);
            // Khúc: các đoạn nối thẳng nhau cùng cỡ, chỉ bị miệng hút cắt ra. Mỗi khúc in một nhãn (khúc dài ghi lặp); nhãn của các đoạn còn lại ở layer không in
            int[] khuc = new int[nut.Count], dauKhuc = new int[nut.Count];
            for (int i = 1; i < nut.Count; i++)                         // cha luôn đứng trước con
            {
                int c = nut[i].Cha;
                bool noi = c > 0 && nut[c].Rong == nut[i].Rong && nut[c].Cao == nut[i].Cao && Math.Cos(Huong(nut, i) - Huong(nut, c)) > 0.9994;
                khuc[i] = noi ? khuc[c] : i;
                dauKhuc[khuc[i]] = i;
            }
            int[] cuoiKhuc = new int[nut.Count];
            for (int i = 1; i < nut.Count; i++) cuoiKhuc[i] = nut[i].Cha;
            for (int i = 1; i < nut.Count; i++)                         // hai nhánh đối đầu cùng cỡ vào một nút cũng là một ống thẳng
            {
                int k = khuc[i] != i ? 0 : Enumerable.Range(1, i - 1).FirstOrDefault(j => khuc[j] == j && cuoiKhuc[j] == nut[i].Cha && nut[j].Rong == nut[i].Rong && nut[j].Cao == nut[i].Cao && Math.Cos(Huong(nut, i) - Huong(nut, j)) < -0.9994);
                if (k == 0) continue;
                cuoiKhuc[k] = dauKhuc[i];
                for (int j = i; j < nut.Count; j++) if (khuc[j] == i) khuc[j] = k;
            }
            ChuPhang[] nhan = new ChuPhang[nut.Count];
            HinhPhang tam = new HinhPhang();                            // nhãn cỡ phải đứng đầu h.Chu theo thứ tự nút: gom riêng rồi chèn
            List<ChuPhang> them = new List<ChuPhang>();
            int[] mang = new int[nut.Count];                            // theo khúc: nút mang nhãn in
            for (int i = 1; i < nut.Count; i++)
            {
                if (khuc[i] != i) continue;
                NutHk a = nut[dauKhuc[i]], b = nut[cuoiKhuc[i]];
                ChuPhang t = nhanCo(i);
                double w = HinhPhang.RongChu(t.Chu, cao);
                Dat(tam, chu, net, t, w, 1.4 * cao, TrongOng(a, b, goc[i], w, cao, 0, 1).Concat(DocDoan(a, b, goc[i], w, cao, 1, 6, 0.3)), false, hep);
                nhan[mang[i] = GanNhat(nut, khuc, i, t)] = t;
            }
            for (int i = 1; i < nut.Count; i++)
            {
                if (khuc[i] != i) continue;
                NutHk a = nut[dauKhuc[i]], b = nut[cuoiKhuc[i]];
                int so = (int)(Dai(a, b) / LAP_NHAN);
                for (int k = 0; k <= so && so > 0; k++)                 // nhãn đầu thường ở giữa khúc: chia so + 1 phần, phần nào đã có nhãn thì thôi
                {
                    ChuPhang t = nhanCo(i);
                    double w = HinhPhang.RongChu(t.Chu, cao), f = (k + 0.5) / (so + 1);
                    if (tam.Chu.Exists(x => x.Chu == t.Chu && DungTuyenHk.Cach(x.U, x.V, a.X + f * (b.X - a.X), a.Y + f * (b.Y - a.Y)) < 0.6 * LAP_NHAN / 2 + w / 2)) continue;
                    if (Dat(tam, chu, net, t, w, 1.4 * cao, TrongOng(a, b, goc[i], w, cao, f, so + 1), true)) { them.Add(t); lap.Add(new int[] { GanNhat(nut, khuc, i, t), mang[i] }); }
                }
            }
            // Nhãn quạt xếp dòng cho hẹp, bớt đè nét nền. "Quạt" đứng đầu: VeHk nhận chữ tên vùng bằng đầu câu
            List<string> cq = new List<string> { "Quạt " + TenHe(kq), SoVn.Viet(kq.QQuat, 0) + " m³/h, " + SoVn.Viet(kq.HChon, 0) + " Pa" };
            if (kq.OngDung) cq.Add("ống đứng " + Hk.VietCo(nut[0].Cao, nut[0].Rong));
            double rq0 = Math.Max(0.3, Math.Max(nut[0].Rong, nut[0].Cao) / 2000.0);
            bool truc = ve != null && ve.Truc;
            double[] kq0 = ve != null && ve.Quat != null ? ve.Quat : new double[] { nut[0].X, nut[0].Y, 0, rq0, rq0 };
            if (truc)
                KhoiChu(h, chu, net, new List<string> { "TRỤC ĐỨNG " + Hk.VietCo(nut[0].Rong, nut[0].Cao) + " " + PhienHutKhoi.EiXa(kq.Ts).Replace(" ", ""), "HÚT KHÓI " + TenHe(kq) }, cao, kq0, Hk.LOP_NHAN, true, false);
            KhoiChu(h, chu, net, cq, cao, kq0, truc ? Hk.LOP_SOAT : Hk.LOP_NHAN, false, ve != null && !truc);
            if (ve != null && ve.Quat != null) KhoiChu(h, chu, net, new List<string> { "LOUVER + LƯỚI CÔN TRÙNG" }, cao, new double[] { nut[0].X, nut[0].Y, 0, rq0, rq0 }, Hk.LOP_NHAN, true, false);
            if (ve != null && ve.Van != null) KhoiChu(h, chu, net, new List<string> { "MFD " + Hk.VietCo((int)ve.Van[5], (int)ve.Van[6]) + " " + EiVan(kq).Replace(" ", "") }, cao, ve.Van, Hk.LOP_NHAN, true, false);
            // Đoạn ngắn trong hành lang không chứa nổi nhãn: đưa ra chỗ trống gần nhất kèm nét dẫn, ưu tiên phía ngoài nhà sau lưng quạt
            Action<ChuPhang, double, double> danRa = delegate(ChuPhang t, double x0, double y0)
            {
                if (hep == null || chu.Find(x => x.X == t.U && x.Y == t.V).Lot(hep)) return;
                double w = HinhPhang.RongChu(t.Chu, cao), ra = Huong(nut, 1), cx = Math.Cos(ra), cy = Math.Sin(ra);
                chu.RemoveAll(x => x.X == t.U && x.Y == t.V);
                List<double[]> cho = new List<double[]>();
                for (int k = 0; k < 24; k++)
                {
                    double r = (2 + 0.5 * k) * cao + 0.5;
                    for (int g = 0; g < 16; g++) cho.Add(new double[] { x0 + (r + w / 2) * Math.Cos(g * Math.PI / 8), y0 + r * Math.Sin(g * Math.PI / 8) });
                    if (ve != null && !truc && DungTuyenHk.Cach(x0, y0, nut[0].X, nut[0].Y) < GAN_QUAT)
                        for (int j = -6; j <= 6; j++) cho.Add(new double[] { nut[0].X + cx * (w / 2 + 0.5 + 0.25 * k) - cy * j * 1.6 * cao, nut[0].Y + cy * (w / 2 + 0.5 + 0.25 * k) + cx * j * 1.6 * cao, -GAN_QUAT });
                }
                t.Goc = 0;
                Dat(new HinhPhang(), chu, net, t, w, 1.8 * cao, cho.OrderBy(q => DungTuyenHk.Cach(q[0], q[1], x0, y0) + (q.Length > 2 ? q[2] : 0)), false);
                double gan = t.U + (x0 > t.U ? w : -w) / 2;
                Net(h, Hk.LOP_NHAN, false, new double[] { x0, y0 }, new double[] { gan, t.V - 0.8 * cao }, new double[] { 2 * t.U - gan, t.V - 0.8 * cao });
            };
            for (int i = 1; i < nut.Count; i++)
            {
                NutHk a = nut[dauKhuc[khuc[i]]], b = nut[cuoiKhuc[khuc[i]]];
                if (nhan[i] != null) danRa(nhan[i], (a.X + b.X) / 2, (a.Y + b.Y) / 2);
            }
            List<List<int[]>> cum = new List<List<int[]>>();            // miệng cùng cỡ thẳng hàng, sát nhau hơn bề dài nhãn: chung một nhãn kèm số lượng. {nút, miệng}
            Func<MiengHk, string> nhanMieng = x => "SEAG " + (x.Rong > 0 ? Hk.VietCo(x.Rong, x.Cao) + " " : "") + "+ OBD";
            for (int i = 0; i < nut.Count; i++)
                foreach (int m in nut[i].Mieng)
                {
                    MiengHk x = kq.Tuyen.Mieng[m]; double w = HinhPhang.RongChu("2 x " + nhanMieng(x), cao);
                    List<List<int[]>> gan = cum.FindAll(c => Math.Abs(Math.Sin(goc[c[0][0]] - goc[i])) < 0.035 && nhanMieng(kq.Tuyen.Mieng[c[0][1]]) == nhanMieng(x)
                        && c.Exists(y => { MiengHk g = kq.Tuyen.Mieng[y[1]]; return DungTuyenHk.Cach(g.X, g.Y, x.X, x.Y) < w && Math.Abs((x.X - g.X) * Math.Sin(goc[i]) - (x.Y - g.Y) * Math.Cos(goc[i])) < 0.05; }));
                    List<int[]> gop = gan.SelectMany(c => c).ToList(); gop.Add(new int[] { i, m });
                    cum.RemoveAll(gan.Contains); cum.Add(gop);
                }
            foreach (List<int[]> c in cum)
            {
                double x0 = c.Average(y => kq.Tuyen.Mieng[y[1]].X), y0 = c.Average(y => kq.Tuyen.Mieng[y[1]].Y);
                int i = c[0][0]; MiengHk x = kq.Tuyen.Mieng[c[0][1]];
                ChuPhang t = ChuMoi((c.Count > 1 ? c.Count + " x " : "") + nhanMieng(x), cao, goc[i], Hk.LOP_NHAN);
                double w = HinhPhang.RongChu(t.Chu, cao), mep = x.Cao / 2000.0, cs = Math.Cos(goc[i]), sn = Math.Sin(goc[i]);
                foreach (int[] y in c) { mep = Math.Max(mep, nut[y[0]].Rong / 2000.0); foreach (int o in kq.Tuyen.Con(y[0])) mep = Math.Max(mep, nut[o].Rong / 2000.0); }
                List<double[]> cho = new List<double[]>();
                for (int k = 0; k < 6; k++)
                    for (int p = 1; p >= -1; p -= 2)
                        foreach (int j in new int[] { 0, 1, -1, 2, -2 })
                        {
                            double doc = j * w / 4, ngang = p * (mep + (0.95 + 1.5 * k) * cao);
                            cho.Add(new double[] { x0 + doc * cs - ngang * sn, y0 + doc * sn + ngang * cs });
                        }
                if (hep != null)                                        // hai bên ống không đủ chỗ: nằm trong lòng ống, dọc hai phía miệng
                    for (int k = 0; k < 20; k++)
                        foreach (int p in new int[] { 1, -1 }) { double doc = p * (w / 2 + (0.3 + 0.5 * k) * cao + x.Rong / 2000.0); cho.Add(new double[] { x0 + doc * cs, y0 + doc * sn }); }
                Dat(h, chu, net, t, w, 1.4 * cao, cho, false, hep);
                danRa(t, x.X, x.Y);
            }
            for (int i = 0; i < nut.Count; i++)
            {
                ChuPhang t = ChuMoi(nut[i].So.ToString(), cao, 0, Hk.LOP_SOAT);
                double r = Math.Max(0.95 * cao, HinhPhang.RongChu(t.Chu, cao) / 2 + 0.25 * cao);
                double tranh = i == 0 ? Math.Max(0.3, Math.Max(nut[0].Rong, nut[0].Cao) / 2000.0) : nut[i].Rong / 2000.0;
                foreach (int c in kq.Tuyen.Con(i)) tranh = Math.Max(tranh, nut[c].Rong / 2000.0);
                Dat(h, chu, net, t, 2.1 * r, 2.1 * r, QuanhNut(nut[i], goc[i], r, tranh), false);
                Tron(h, Hk.LOP_SOAT, t.U, t.V, r);
            }
            for (int i = 1; i < nut.Count; i++)
            {
                ChuPhang t = ChuMoi(SoVn.Viet(nut[i].Q, 0) + " m³/h", cao, goc[i], Hk.LOP_SOAT);
                double w = HinhPhang.RongChu(t.Chu, cao);
                if (w <= Dai(nut[i], nut[nut[i].Cha])) Dat(h, chu, net, t, w, 1.4 * cao, DocDoan(nut[i], nut[nut[i].Cha], goc[i], w, cao, -1, 1, 0), true);
            }
            for (int i = 1; i < nut.Count; i++)                         // nhãn không in xếp sau cùng, nhường chỗ cho chữ in
            {
                if (nhan[i] != null) continue;
                ChuPhang t = nhan[i] = nhanCo(i); t.Lop = Hk.LOP_SOAT;
                double w = HinhPhang.RongChu(t.Chu, cao);
                Dat(tam, chu, net, t, w, 1.4 * cao, TrongOng(nut[i], nut[nut[i].Cha], goc[i], w, cao, 0, 1).Concat(DocDoan(nut[i], nut[nut[i].Cha], goc[i], w, cao, 1, 8, 0.3)), false);
            }
            for (int i = 1; i < nut.Count; i++) lap.Insert(i - 1, new int[] { i, mang[khuc[i]] });
            h.Chu.InsertRange(0, nhan.Skip(1).Concat(them));
        }

        static double Huong(List<NutHk> nut, int i) { NutHk a = nut[i], b = nut[a.Cha]; return Math.Atan2(b.Y - a.Y, b.X - a.X); }

        /// Đoạn của khúc k có tim gần chữ t nhất.
        static int GanNhat(List<NutHk> nut, int[] khuc, int k, ChuPhang t)
        {
            return Enumerable.Range(1, nut.Count - 1).Where(i => khuc[i] == k).OrderBy(i => { NutHk a = nut[i], b = nut[a.Cha]; return DungTuyenHk.Cach(t.U, t.V, (a.X + b.X) / 2, (a.Y + b.Y) / 2); }).First();
        }

        static double Dai(NutHk a, NutHk b) { return Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y)); }

        /// Chỗ đặt chữ dọc đoạn a, gần giữa đoạn và sát ống trước; phia = 1 trên tim, −1 dưới. Nửa ống chứa vừa chữ thì đặt trong ống, không thì ngoài mép ống. lan: phần chữ được lấn ra ngoài đầu đoạn, lấn nhiều thì đọc nhầm sang đoạn kế.
        static List<double[]> DocDoan(NutHk a, NutHk b, double goc, double w, double cao, int phia, int soHang, double lan)
        {
            double c = Math.Cos(goc), s = Math.Sin(goc), xa = Math.Max(0, (Dai(a, b) - w) / 2) + lan * w, mep = a.Rong / 2000.0;
            if (mep >= 1.65 * cao) mep = 0;
            List<double[]> d = new List<double[]>();
            for (int k = 0; k < soHang; k++)
                for (int p = 0; p < 2; p++)
                    for (int j = -8; j <= 8; j++)
                    {
                        double doc = xa * j / 8, ngang = (p == 0 ? phia : -phia) * (mep + (0.95 + 1.5 * k) * cao);
                        d.Add(new double[] { (a.X + b.X) / 2 + doc * c - ngang * s, (a.Y + b.Y) / 2 + doc * s + ngang * c, 1.2 * k + 0.4 * p + Math.Abs(doc) / w });
                    }
            return d.OrderBy(delegate(double[] x) { return x[2]; }).ToList();
        }

        /// Chỗ đặt chữ ngay trong lòng ống, quanh vị trí f của đoạn (0 = giữa đoạn) và không ra khỏi khúc thứ đó trong soKhuc khúc; lòng hẹp hơn chữ hoặc đoạn ngắn hơn chữ ⇒ rỗng.
        static IEnumerable<double[]> TrongOng(NutHk a, NutHk b, double goc, double w, double cao, double f, int soKhuc)
        {
            double dai = Dai(a, b), du = (dai / soKhuc - w) / 2;
            if (a.Rong / 1000.0 < 1.4 * cao || du < 0) yield break;
            if (f == 0) f = 0.5;
            for (int j = 0; j <= 40; j++)
            {
                double d = (j % 2 == 0 ? 1 : -1) * ((j + 1) / 2) / 20.0 * du;
                yield return new double[] { a.X + f * (b.X - a.X) + d * Math.Cos(goc), a.Y + f * (b.Y - a.Y) + d * Math.Sin(goc) };
            }
        }

        /// Khối chữ nhiều dòng cạnh một hình {x, y, góc, nửa dài, nửa rộng}. dan: nét dẫn tới tâm hình và gạch chân; khung: kẻ khung quanh các dòng.
        static void KhoiChu(HinhPhang h, List<Khung> chu, List<Khung> net, List<string> dong, double cao, double[] k, string lop, bool dan, bool khung)
        {
            double w = dong.Max(s => HinhPhang.RongChu(s, cao)) + (khung ? cao : 0), hang = 1.6 * cao, nua = (dong.Count - 1) * hang / 2;
            double c = Math.Abs(Math.Cos(k[2])), s2 = Math.Abs(Math.Sin(k[2])), hx = k[3] * c + k[4] * s2, hy = k[3] * s2 + k[4] * c;
            ChuPhang t0 = ChuMoi(dong[0], cao, 0, lop);
            List<double[]> cho = new List<double[]>();
            for (int i = 0; i < 10; i++)
            {
                double r = (1 + 1.5 * i) * cao;
                foreach (int j in new int[] { 0, 1, -1 })
                {
                    cho.Add(new double[] { k[0] + j * (hx + w / 2), k[1] + hy + r + nua });
                    cho.Add(new double[] { k[0] + j * (hx + w / 2), k[1] - hy - r - nua });
                }
                cho.Add(new double[] { k[0] + hx + r + w / 2, k[1] });
                cho.Add(new double[] { k[0] - hx - r - w / 2, k[1] });
            }
            double d = nua + 0.8 * cao;
            List<Khung> truoc = chu.ToList();
            Func<double, double, bool> vuong = delegate(double xc, double yc) // nét dẫn từ k tới đầu chữ này cắt chữ đã đặt
            {
                double dx = xc - k[0], dy = yc - k[1];
                return truoc.Exists(z => Khung.De(z, new Khung(k[0] + dx / 2, k[1] + dy / 2, Math.Atan2(dy, dx), Math.Sqrt(dx * dx + dy * dy) / 2, 0.01)));
            };
            Dat(h, chu, net, t0, w, 2 * nua + 1.4 * cao, cho, false);
            double x = t0.U, y = t0.V;
            t0.V += nua;
            for (int i = 1; i < dong.Count; i++) { ChuPhang t = ChuMoi(dong[i], cao, 0, lop); t.U = x; t.V = t0.V - i * hang; h.Chu.Add(t); }
            if (khung)
            {
                Net(h, lop, true, new double[] { x - w / 2, y - d }, new double[] { x + w / 2, y - d }, new double[] { x + w / 2, y + d }, new double[] { x - w / 2, y + d });
                for (int i = 1; i < dong.Count; i++) Net(h, lop, false, new double[] { x - w / 2, y + nua - (i - 0.5) * hang }, new double[] { x + w / 2, y + nua - (i - 0.5) * hang });
            }
            if (!dan) return;
            double gan = k[0] > x ? x + w / 2 : x - w / 2, xa = k[0] > x ? x - w / 2 : x + w / 2;
            if (vuong(gan, y - d) && !vuong(xa, y - d)) { double doi = gan; gan = xa; xa = doi; }
            Net(h, lop, false, new double[] { k[0], k[1] }, new double[] { gan, y - d }, new double[] { xa, y - d });
        }

        /// Chuỗi kích thước của các miệng thẳng hàng: từ mặt tường (ranh vùng) qua tim từng miệng tới tường bên kia. Phần tử cuối của mỗi chuỗi là điểm đường kích thước đi qua.
        internal static List<List<double[]>> ChuoiKt(KqHk kq, double cao)
        {
            List<List<double[]>> kqua = new List<List<double[]>>();
            List<NutHk> nut = kq.Tuyen.Nut;
            HashSet<int> xong = new HashSet<int>();
            for (int i = 1; i < nut.Count; i++)
                foreach (int m0 in nut[i].Mieng)
                {
                    if (!xong.Add(m0)) continue;
                    MiengHk g = kq.Tuyen.Mieng[m0]; NutHk cha = nut[nut[i].Cha];
                    double goc = Math.Atan2(cha.Y - nut[i].Y, cha.X - nut[i].X);
                    goc = goc > Math.PI / 2 + 1e-9 ? goc - Math.PI : goc <= -Math.PI / 2 + 1e-9 ? goc + Math.PI : goc;
                    double ux = Math.Cos(goc), uy = Math.Sin(goc), nua = 0;
                    List<double> t = new List<double>();
                    for (int j = 1; j < nut.Count; j++)
                        foreach (int m in nut[j].Mieng)
                        {
                            MiengHk q = kq.Tuyen.Mieng[m];
                            double dx = q.X - g.X, dy = q.Y - g.Y;
                            if (q.Vung != g.Vung || Math.Abs(dy * ux - dx * uy) > 0.05 || m != m0 && !CungPhuong(nut, j, goc)) continue;
                            xong.Add(m); t.Add(dx * ux + dy * uy); nua = Math.Max(nua, Math.Max(nut[j].Rong, q.Cao) / 2000.0);
                        }
                    foreach (int c in kq.Tuyen.Con(i)) nua = Math.Max(nua, nut[c].Rong / 2000.0);
                    t.Sort();
                    if (g.Vung >= 0 && g.Vung < kq.Vung.Count)
                    {
                        List<double> cat = new List<double>();
                        foreach (List<double[]> r in new List<List<double[]>>(kq.Vung[g.Vung].Lo) { kq.Vung[g.Vung].Bien })
                            for (int a = 0, b = r.Count - 1; a < r.Count; b = a++)
                            {
                                double na = (r[a][1] - g.Y) * ux - (r[a][0] - g.X) * uy, nb = (r[b][1] - g.Y) * ux - (r[b][0] - g.X) * uy;
                                if (na > 0 == nb > 0) continue;
                                double f = na / (na - nb);
                                cat.Add((r[a][0] + f * (r[b][0] - r[a][0]) - g.X) * ux + (r[a][1] + f * (r[b][1] - r[a][1]) - g.Y) * uy);
                            }
                        List<double> tren = cat.FindAll(x => x > t[t.Count - 1] + 0.05), duoi = cat.FindAll(x => x < t[0] - 0.05);
                        if (tren.Count > 0) t.Add(tren.Min());
                        if (duoi.Count > 0) t.Insert(0, duoi.Max());
                    }
                    if (t.Count < 2) continue;
                    int trai = 0, phai = 0;                             // ống nhánh rẽ khỏi hàng miệng về bên nào: chuỗi kích thước đặt bên kia
                    for (int j = 1; j < nut.Count; j++)
                    {
                        if (CungPhuong(nut, j, goc)) continue;
                        NutHk a = nut[j], b = nut[a.Cha];
                        double la = (a.Y - g.Y) * ux - (a.X - g.X) * uy, lb = (b.Y - g.Y) * ux - (b.X - g.X) * uy, ta = ((Math.Abs(la) < 0.05 ? a.X : b.X) - g.X) * ux + ((Math.Abs(la) < 0.05 ? a.Y : b.Y) - g.Y) * uy;
                        if (Math.Min(Math.Abs(la), Math.Abs(lb)) >= 0.05 || ta < t[0] || ta > t[t.Count - 1]) continue;
                        if (la + lb > 0) trai++; else phai++;
                    }
                    double ng = (phai > trai ? -1 : 1) * (nua + 2.2 * cao), tg = (t[0] + t[t.Count - 1]) / 2;
                    List<double[]> d = t.ConvertAll(x => new double[] { g.X + x * ux, g.Y + x * uy });
                    d.Add(new double[] { g.X + tg * ux + ng * uy, g.Y + tg * uy - ng * ux });
                    kqua.Add(d);
                }
            return kqua;
        }
        static bool CungPhuong(List<NutHk> nut, int j, double goc) { NutHk a = nut[j], b = nut[a.Cha]; return Math.Abs(Math.Sin(Math.Atan2(b.Y - a.Y, b.X - a.X) - goc)) < 0.035; }

        /// Giới hạn chịu lửa của van thường đóng theo D.9 c: gara kín EI 60, hút thẳng từ phòng EI 45, hành lang, sảnh EI 30.
        internal static string EiVan(KqHk kq)
        {
            return kq.Vung.Exists(v => PhanLoaiHk.Nhom(v.Ten()) == NhomHk.Gara) ? "EI 60" : kq.Vung.Exists(v => !v.HanhLang()) ? "EI 45" : "EI 30";
        }

        /// Câu nhắc về ống đã vẽ: căn cứ chọn EI; đầu phun dưới ống rộng (TCVN 7336:2021, 5.2.15).
        internal static List<string> CauOng(KqHk kq)
        {
            List<string> kqua = new List<string>();
            ThamSo ei = Hk.Tim(kq.Ts, "HK_EI"); bool gara = kq.Vung.Exists(v => PhanLoaiHk.Nhom(v.Ten()) == NhomHk.Gara);
            kqua.Add("Ống ghi " + ei.GiaTri + (ei.Nguon == NguonSo.Nhap ? " (người dùng chọn)" : gara ? " vì hút khói gara kín" : " vì ống nằm trong khoang cháy được phục vụ") + (kq.Ve != null && kq.Ve.Van != null ? ", van ghi " + EiVan(kq) + ": QCVN 06, D.9 b, c." : ": QCVN 06, D.9 b.") + " Ống đi ra ngoài khoang cháy thì phải EI 120: chọn lại ô Giới hạn chịu lửa của ống.");
            double rong = HangSo.So(PhienHutKhoi.DU_LIEU, "ong_rong_them_phun") * 1000;
            List<NutHk> to = kq.Tuyen.Nut.Skip(1).Where(n => n.Rong > rong).ToList();
            if (to.Count > 0) kqua.Add(to.Count + " đoạn ống rộng hơn " + SoVn.VietGon(rong, 0) + " mm (rộng nhất " + to.Max(n => n.Rong) + " mm): phòng có chữa cháy tự động mà ống cản tia phun thì phải thêm đầu phun dưới ống (TCVN 7336:2021, 5.2.15).");
            return kqua;
        }

        /// Chỗ đặt vòng số: bốn hướng lệch 45° khỏi tim, xa dần.
        static IEnumerable<double[]> QuanhNut(NutHk n, double goc, double r, double tranh)
        {
            for (int k = 0; k < 6; k++)
                for (int j = 0; j < 4; j++)
                {
                    double g = goc + Math.PI / 4 + j * Math.PI / 2, d = (tranh + r) * 1.5 + k * r;
                    yield return new double[] { n.X + d * Math.Cos(g), n.Y + d * Math.Sin(g) };
                }
        }

        /// Lưới 9 x 9 trong hộp bao, chỉ lấy điểm nằm trong vùng và ngoài lỗ, từ giữa ra.
        internal static List<double[]> ChoTrongVung(VungHk v)
        {
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (double[] p in v.Bien) { x0 = Math.Min(x0, p[0]); y0 = Math.Min(y0, p[1]); x1 = Math.Max(x1, p[0]); y1 = Math.Max(y1, p[1]); }
            List<double[]> d = new List<double[]>();
            for (int i = 0; i < 81; i++)
            {
                double[] p = { x0 + (x1 - x0) * (i % 9 + 1) / 10, y0 + (y1 - y0) * (i / 9 + 1) / 10, Math.Abs(i % 9 - 4) + Math.Abs(i / 9 - 4) };
                if (Trong(p, v.Bien) && !v.Lo.Exists(delegate(List<double[]> lo) { return Trong(p, lo); })) d.Add(p);
            }
            d.Sort(delegate(double[] a, double[] b) { int c = a[2].CompareTo(b[2]); return c != 0 ? c : a[1] != b[1] ? a[1].CompareTo(b[1]) : a[0].CompareTo(b[0]); });
            if (d.Count == 0) d.Add(v.Bien[0]);                         // vùng mảnh hơn lưới
            return d;
        }

        static bool Trong(double[] p, List<double[]> g)
        {
            bool t = false;
            for (int i = 0, j = g.Count - 1; i < g.Count; j = i++)
                if (g[i][1] > p[1] != g[j][1] > p[1] && p[0] < (g[j][0] - g[i][0]) * (p[1] - g[i][1]) / (g[j][1] - g[i][1]) + g[i][0]) t = !t;
            return t;
        }

        /// PNG mặt bằng tuyến; chưa có vùng, chưa có tuyến ⇒ null.
        public static byte[] Anh(KqHk kq)
        {
            double[] b = Hinh(kq, 1e-3).Hop();
            double canh = Math.Max(b[2] - b[0], b[3] - b[1]);
            return canh > 0 ? VeGdi.Png(Hinh(kq, canh / 70), 2400, 2400) : null;    // chữ hoa cao khoảng 1/70 cạnh dài: đọc được khi ảnh in vừa bề ngang A4
        }
    }
}
