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
                    d.L = i == 0 ? Hk.Tron2(Hk.So(kq.Ts, "HK_LX")) : n.L; d.Tam = i == 0 && Hk.Tam(kq.Ts, "HK_LX");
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
                + (Hk.Chu(kq.Ts, "HK_Q").Length > 0 || kq.QRo > 0 ? "\n" + CauLuuLuong(kq) + "." : "") + (kq.Dong != null ? "\n" + PhienHutKhoi.CAU_EI_XA : "");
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
            double Ban(double[] n) { return W * Math.Abs(C * n[0] + S * n[1]) + H * Math.Abs(-S * n[0] + C * n[1]); }
        }

        /// Đặt chữ ở chỗ đầu tiên không đè gì; không có thì chỗ đè ít nhất (đè chữ nặng hơn đè nét). boDuoc: hết chỗ thì thôi, trả false.
        static bool Dat(HinhPhang h, List<Khung> chu, List<Khung> net, ChuPhang t, double w, double cao, IEnumerable<double[]> cho, bool boDuoc)
        {
            int it = int.MaxValue;
            Khung tot = null;
            foreach (double[] p in cho)
            {
                Khung k = new Khung(p[0], p[1], t.Goc, w / 2, cao / 2);
                int n = 0;
                foreach (Khung x in chu) if (Khung.De(k, x)) n += 10;
                foreach (Khung x in net) if (Khung.De(k, x)) n++;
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

        /// Mét, hệ cục bộ; dùng cho PNG và cho bản vẽ. Chu[i − 1] là nhãn cỡ của Nut[i]. Chưa có bảng cột áp ⇒ chỉ ranh và tên vùng.
        public static HinhPhang Hinh(KqHk kq, double caoChu)
        {
            HinhPhang h = new HinhPhang();
            Lop(h, Hk.LOP_VUNG, 2, 0); Lop(h, Hk.LOP_TUYEN, 30, 0); Lop(h, Hk.LOP_MIENG, 4, 0); Lop(h, Hk.LOP_NHAN, 7, 0); Lop(h, LOP_BAT_LOI, 1, 50);
            List<Khung> chu = new List<Khung>(), net = new List<Khung>();
            foreach (VungHk v in kq.Vung)
            {
                Net(h, Hk.LOP_VUNG, true, v.Bien.ToArray());
                foreach (List<double[]> lo in v.Lo) Net(h, Hk.LOP_VUNG, true, lo.ToArray());
            }
            if (kq.Tuyen != null && kq.Dong != null) VeTuyen(h, kq, caoChu, chu, net);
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
                ChuPhang t = ChuMoi(v.Ten(), 1.2 * caoChu, 0, Hk.LOP_NHAN);
                Dat(h, chu, net, t, HinhPhang.RongChu(t.Chu, t.Cao), 1.5 * t.Cao, ChoTrongVung(v), false);
            }
            return h;
        }

        static void VeTuyen(HinhPhang h, KqHk kq, double cao, List<Khung> chu, List<Khung> net)
        {
            List<NutHk> nut = kq.Tuyen.Nut;
            double[] goc = new double[nut.Count];                       // góc đọc xuôi của đoạn i, trong (−90°; 90°]
            for (int i = 1; i < nut.Count; i++)
            {
                NutHk a = nut[i], b = nut[a.Cha];
                double g = Math.Atan2(b.Y - a.Y, b.X - a.X), dai = Dai(a, b);
                Net(h, Hk.LOP_TUYEN, false, new double[] { a.X, a.Y }, new double[] { b.X, b.Y });
                if (a.BatLoi) Net(h, LOP_BAT_LOI, false, new double[] { a.X, a.Y }, new double[] { b.X, b.Y });
                for (int p = -1; p <= 1; p++)                           // tim và hai mép ống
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

            string ei = Hk.Chu(kq.Ts, "HK_EI").Replace(" ", "");
            for (int i = 1; i < nut.Count; i++)
            {
                ChuPhang t = ChuMoi(Hk.VietCo(nut[i].Rong, nut[i].Cao) + (ei.Length > 0 ? " " + ei : ""), cao, goc[i], Hk.LOP_NHAN);
                double w = HinhPhang.RongChu(t.Chu, cao);
                Dat(h, chu, net, t, w, 1.4 * cao, DocDoan(nut[i], nut[nut[i].Cha], goc[i], w, cao, 1, 4, 0.3), false);
            }
            // Nhãn quạt xếp dòng cho hẹp, bớt đè nét nền. "Quạt" đứng đầu: VeHk nhận chữ tên vùng bằng đầu câu
            List<string> cq = new List<string> { "Quạt " + TenHe(kq), SoVn.Viet(kq.QQuat, 0) + " m³/h, " + SoVn.Viet(kq.HChon, 0) + " Pa" };
            if (kq.OngDung) cq.Add("ống đứng " + Hk.VietCo(nut[0].Cao, nut[0].Rong));
            double rq = cq.Max(s => HinhPhang.RongChu(s, cao)), hang = 1.6 * cao, nua = (cq.Count - 1) * hang / 2;
            ChuPhang tq = ChuMoi(cq[0], cao, 0, Hk.LOP_NHAN);
            Dat(h, chu, net, tq, rq, 2 * nua + 1.4 * cao, QuanhQuat(nut[0], rq, nua, cao), false);
            tq.V += nua;
            for (int i = 1; i < cq.Count; i++) { ChuPhang t = ChuMoi(cq[i], cao, 0, Hk.LOP_NHAN); t.U = tq.U; t.V = tq.V - i * hang; h.Chu.Add(t); }
            for (int i = 0; i < nut.Count; i++)
            {
                ChuPhang t = ChuMoi(nut[i].So.ToString(), cao, 0, Hk.LOP_NHAN);
                double r = Math.Max(0.95 * cao, HinhPhang.RongChu(t.Chu, cao) / 2 + 0.25 * cao);
                double tranh = i == 0 ? Math.Max(0.3, Math.Max(nut[0].Rong, nut[0].Cao) / 2000.0) : nut[i].Rong / 2000.0;
                foreach (int c in kq.Tuyen.Con(i)) tranh = Math.Max(tranh, nut[c].Rong / 2000.0);
                Dat(h, chu, net, t, 2.1 * r, 2.1 * r, QuanhNut(nut[i], goc[i], r, tranh), false);
                Tron(h, Hk.LOP_NHAN, t.U, t.V, r);
            }
            for (int i = 1; i < nut.Count; i++)
            {
                ChuPhang t = ChuMoi(SoVn.Viet(nut[i].Q, 0) + " m³/h", cao, goc[i], Hk.LOP_NHAN);
                double w = HinhPhang.RongChu(t.Chu, cao);
                if (w <= Dai(nut[i], nut[nut[i].Cha])) Dat(h, chu, net, t, w, 1.4 * cao, DocDoan(nut[i], nut[nut[i].Cha], goc[i], w, cao, -1, 1, 0), true);
            }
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

        /// Chỗ đặt nhãn quạt: trên, dưới, phải, trái quạt, xa dần. w: bề rộng khối chữ; nua: nửa bề cao khối chữ, chưa kể một dòng.
        static IEnumerable<double[]> QuanhQuat(NutHk n, double w, double nua, double cao)
        {
            double r = Math.Max(0.3, Math.Max(n.Rong, n.Cao) / 2000.0) + cao;
            for (int k = 0; k < 8; k++, r += 1.5 * cao)
            {
                yield return new double[] { n.X, n.Y + r + nua };
                yield return new double[] { n.X, n.Y - r - nua };
                yield return new double[] { n.X + r + w / 2, n.Y };
                yield return new double[] { n.X - r - w / 2, n.Y };
            }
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
        static List<double[]> ChoTrongVung(VungHk v)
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
