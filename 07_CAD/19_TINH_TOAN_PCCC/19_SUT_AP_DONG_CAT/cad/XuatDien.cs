// XuatDien.cs — phép tính 19: đổi kết quả thành bảng nhiều tầng tiêu đề vẽ lên bản vẽ (BangDn) và bảng, bước tính của thuyết minh. Không tính lại trị số nào của KqLo.
// Công thức, căn cứ: 01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;

namespace TKPCCC.TinhToan.Dien
{
    public static class XuatDien
    {
        const string QC = "QCVN 12:2014/BXD ", ABB = "ABB Electrical installation handbook Vol. 2 (2006), tham khảo, ";
        const int HANG_DAU = 4, RONG_TEN = 22; // số hàng tiêu đề; tên dài hơn RONG_TEN chữ thì xuống dòng

        // Tiêu đề cột cuối cùng, mã cột của CotLo ("" = số tính ra). Thứ tự cột = thứ tự ô trong HangLo.
        static readonly string[,] COT =
        {
            { "NO.", "" }, { "Từ", "TU" }, { "Đến", "DEN" }, { "Dây\npha", "PHA" }, { "Điện\náp\n(V)", "" }, { "Công\nsuất\n(kW)", "P" }, { "Hệ số\nnhu cầu\n(%)", "KC" },
            { "Công suất\ntính toán\n(kW)", "" }, { "cosφ", "COS" }, { "sinφ", "" }, { "Dòng điện\nđịnh mức\nIdm (A)", "" }, { "Hệ số\nan toàn\nK", "" }, { "Dòng điện\ntính toán\nItt (A)", "" },
            { "Loại", "TB" }, { "Pole", "CUC" }, { "AF\n(A)", "AF" }, { "AT\n(A)", "AT" }, { "Icu\n(kA)", "ICU" },
            { "Loại", "CAP" }, { "Số\ncáp", "SOI" }, { "Lõi", "LOI" }, { "Pha", "S" }, { "Trung\ntính", "N" }, { "PE", "PE" }, { "Icp\n(A)", "" },
            { "Cách\nlắp", "CACH" }, { "K1", "" }, { "K2", "" }, { "K3", "" }, { "K4", "" }, { "K5", "" }, { "K6", "" }, { "K", "" }, { "Icp·K\n(A)", "" }, { "Icp·K\n− AT\n(A)", "" }, { "Kết luận", "" },
            { "L\n(m)", "L" }, { "ΔU\n(V)", "" }, { "ΔU\n(%)", "" }, { "Cộng dồn\n(%)", "" }, { "Kết luận", "" }
        };
        const int C_TB = 13, C_CAP = 18, C_SIZE = 21, C_ICP = 24, C_DONG = 25, C_AP = 36, C_ICU = 17, C_PE = 23, C_KL_DONG = 35, C_KL_AP = 40, C_DEN = 2;

        // ----- bảng trên bản vẽ -----
        public static BangDn Bang(KqDien kq)
        {
            double duMax = Ts(kq.So, "DN_DU_MAX");
            int n = COT.GetLength(0);
            BangDn b = new BangDn();
            b.Ten = "TÍNH TOÁN CÁP CHÍNH, SỤT ÁP VÀ THIẾT BỊ BẢO VỆ";
            b.SoHangDau = HANG_DAU; b.SoHang = HANG_DAU + kq.Lo.Count;
            for (int c = 0; c < n; c++)
            {
                int tu = c < C_TB ? 0 : c >= C_SIZE && c < C_ICP ? 2 : 1;
                Dau(b, tu, c, HANG_DAU - tu, 1, COT[c, 0]);
            }
            Dau(b, 0, C_TB, 1, C_CAP - C_TB, "THIẾT BỊ ĐÓNG CẮT");
            Dau(b, 0, C_CAP, 1, C_DONG - C_CAP, "THÔNG SỐ CÁP");
            Dau(b, 1, C_SIZE, 1, C_ICP - C_SIZE, "SIZE (mm²)");
            Dau(b, 0, C_DONG, 1, C_AP - C_DONG, "KIỂM TRA (DÒNG ĐỊNH MỨC)");
            Dau(b, 0, C_AP, 1, n - C_AP, "KIỂM TRA SỤT ÁP (ΔU ≤ " + V(duMax) + " %)");

            for (int i = 0; i < kq.Lo.Count; i++)
            {
                LoDien l = kq.Lo[i];
                string[] s = HangLo(l, i + 1, duMax);
                for (int c = 0; c < n; c++)
                {
                    ODn o = new ODn();
                    o.Hang = HANG_DAU + i; o.Cot = c; o.Chu = s[c]; o.CanTrai = c == 1 || c == C_DEN;
                    string ma = COT[c, 1];
                    o.DeXuat = ma.Length > 0 && l[ma].Length == 0 && s[c] != "—";
                    if (c == C_DEN) o.Muc = MucLo(l);
                    else if (c == C_ICU) o.Muc = MucCat(l) == MucDat.Dat ? MucDat.ThongTin : MucCat(l);
                    else if (c == C_PE) o.Muc = So(l, "PE") == 0 ? MucDat.CanhBao : MucDat.ThongTin;
                    else if (c == C_KL_DONG) o.Muc = MucDong(l);
                    else if (c == C_KL_AP) o.Muc = MucAp(l, duMax);
                    b.O.Add(o);
                }
            }
            b.Rong = new double[n];
            foreach (ODn o in b.O) if (o.SoCot == 1) foreach (string d in o.Chu.Split('\n')) b.Rong[o.Cot] = Math.Max(b.Rong[o.Cot], BeRong(d) + 1.3); // 1,3: hai lề 0,5 + vạch
            GhiChuBang(b, kq);
            return b;
        }

        static void Dau(BangDn b, int hang, int cot, int soHang, int soCot, string chu)
        {
            ODn o = new ODn();
            o.Hang = hang; o.Cot = cot; o.SoHang = soHang; o.SoCot = soCot; o.Chu = chu; o.TieuDe = true;
            b.O.Add(o);
        }

        static string[] HangLo(LoDien l, int stt, double duMax)
        {
            KqLo k = l.Kq;
            double kc = So(l, "KC"), p = So(l, "P"), at = So(l, "AT");
            if (double.IsNaN(kc)) kc = 100;
            if (double.IsNaN(p)) p = k.Ptt * 100 / kc;
            string ten = l["TEN"], den = Ngat(l["DEN"]);
            if (ten.Length > 0 && ten != l["DEN"]) den += "\n" + Ngat(ten);
            string cuc = V(So(l, "CUC"));
            return new string[]
            {
                stt.ToString(), Chu(l, "TU"), den, BaPha(l) ? (So(l, "N") > 0 ? "3Φ4W" : "3Φ3W") : "1Φ2W", V(k.U), SoVn.Viet(p, 3), V(kc),
                SoVn.Viet(k.Ptt, 3), V(k.Cos), SoVn.VietGon(k.Sin, 2), VietSat(k.Idm, at, 2), V2(k.Itt / k.Idm), VietSat(k.Itt, at, 2),
                Chu(l, "TB"), cuc == "—" ? cuc : cuc + "P", V(So(l, "AF")), V(at), V(So(l, "ICU")),
                Chu(l, "CAP"), V(So(l, "SOI")), Chu(l, "LOI"), V(So(l, "S")), Day(l, "N"), Day(l, "PE"), SoVn.VietGon(k.Icp, 1),
                CachLap(l), V2(k.Ki[1]), V2(k.Ki[2]), V2(k.Ki[3]), V2(k.Ki[4]), V2(k.Ki[5]), V2(k.Ki[6]), SoVn.Viet(k.K, 3), VietSat(k.IcpK, at, 0), VietSat(k.IcpK - at, 0, 0), ChuKl(MucDong(l)),
                V(So(l, "L")), V2(k.DuV), V2(k.DuPt), VietSat(k.CongDon, duMax, 2), ChuKl(MucAp(l, duMax))
            };
        }

        static void GhiChuBang(BangDn b, KqDien kq)
        {
            b.GhiChu.Add("Idm = Ptt·1000/(U·cosφ·η), 3 pha chia thêm √3; Itt = K·Idm; điều kiện chọn: Itt ≤ AT ≤ Icp·K.");
            b.GhiChu.Add("ΔU = 2·Idm·L/1000·(r·cosφ + x·sinφ) (1 pha), √3 thay cho 2 (3 pha); ΔU % = ΔU/U·100; cộng dồn = ΔU % của lộ + của các lộ phía trên.");
            b.GhiChu.Add("K = K1·K2·K3·K4·K5·K6. Cáp chôn (cách lắp D): K1 nhiệt độ đất, K2 độ chôn sâu, K3 nhiệt trở đất, K4 nhóm mạch trong đất. Cáp trong không khí: K5 nhóm mạch, K6 nhiệt độ không khí.");
            List<string> xep = new List<string>();
            foreach (LoDien l in kq.Lo) if (l.Kq.Nhom.Length > 0 && !xep.Contains(ChuXep(l.Kq.Nhom))) xep.Add(ChuXep(l.Kq.Nhom));
            if (xep.Count > 0) b.GhiChu.Add("Cách lắp ghi kèm cách xếp cáp dùng để tra K5: " + string.Join("; ", xep.ToArray()) + ".");
            b.GhiChu.Add("Chữ khác màu ở các cột chọn: trị số máy chọn vì ô nhập để trống.");
            b.GhiChu.AddRange(kq.So.GhiChu.FindAll(delegate(string g) { return g.IndexOf("năng lượng nhiệt", StringComparison.OrdinalIgnoreCase) >= 0; })); // câu do PhienDien viết
            b.GhiChu.AddRange(kq.GhiChuBang);
            GomCau(b.GhiChu, kq, "KHÔNG ĐẠT: ", delegate(KqLo k) { return k.KhongDat; });
            GomCau(b.GhiChu, kq, "CẢNH BÁO: ", delegate(KqLo k) { return k.CanhBao; });
        }

        // câu giống nhau của nhiều lộ gom thành một dòng
        static void GomCau(List<string> ra, KqDien kq, string dau, Func<KqLo, List<string>> lay)
        {
            List<string> cau = new List<string>(); Dictionary<string, List<string>> lo = new Dictionary<string, List<string>>();
            foreach (LoDien l in kq.Lo)
                foreach (string c in lay(l.Kq))
                {
                    if (!lo.ContainsKey(c)) { lo[c] = new List<string>(); cau.Add(c); }
                    lo[c].Add(l["DEN"]);
                }
            foreach (string c in cau) ra.Add(dau + c + (lo[c].Count > 1 && lo[c].Count == kq.Lo.Count ? " (mọi lộ)." : " (lộ " + string.Join(", ", lo[c].ToArray()) + ")."));
        }

        // ----- thuyết minh -----
        /// Thêm vào so: bước tính của (a) lộ có sụt áp cộng dồn lớn nhất trong các lộ nối tới nguồn, (b) lộ chưa nối tới nguồn nếu cộng dồn còn lớn hơn (a),
        /// (c) động cơ có sụt áp khởi động lớn nhất, kèm các lộ phía trên của chúng; và hai bảng kết quả. so.DsThamSo phải có sẵn các ô DN_*.
        public static void Buoc(SoTinh so, KqDien kq)
        {
            LoDien a = LonNhat(kq, delegate(LoDien l) { return l.Kq.DuPhiaTren ? l.Kq.CongDon : double.NaN; });
            LoDien b = LonNhat(kq, delegate(LoDien l) { return l.Kq.DuPhiaTren || (a != null && l.Kq.CongDon <= a.Kq.CongDon) ? double.NaN : l.Kq.CongDon; });
            LoDien c = LonNhat(kq, delegate(LoDien l) { return l.Kq.DuKd; });
            if (!double.IsNaN(kq.SBa) && a != null) BuocNguon(so, kq);
            List<LoDien> daGhi = new List<LoDien>(); List<string> ghi = new List<string>();
            BuocChuoi(so, kq, a, "sụt áp cộng dồn lớn nhất", daGhi, ghi);
            BuocChuoi(so, kq, b, "sụt áp lớn nhất trong các lộ chưa nối tới nguồn", daGhi, ghi);
            BuocChuoi(so, kq, c, "sụt áp lúc khởi động lớn nhất", daGhi, ghi);
            if (ghi.Count > 0) so.GhiChu.Add("Bước tính ghi cho " + string.Join("; ", ghi.ToArray()) + (daGhi.Count > ghi.Count ? "; kèm các lộ cấp điện cho chúng" : "") + ". Các lộ khác cùng công thức, số ở bảng kết quả.");
            BangTm(so, kq);
        }

        static LoDien LonNhat(KqDien kq, Func<LoDien, double> so)
        {
            LoDien xau = null;
            foreach (LoDien l in kq.Lo) if (!double.IsNaN(so(l)) && (xau == null || so(l) > so(xau))) xau = l;
            return xau;
        }

        // bước tính của lộ cuoi và các lộ cấp điện cho nó; lộ nào ghi rồi thì thôi
        static void BuocChuoi(SoTinh so, KqDien kq, LoDien cuoi, string lyDo, List<LoDien> daGhi, List<string> ghi)
        {
            if (cuoi == null || daGhi.Contains(cuoi)) return;
            List<LoDien> chuoi = new List<LoDien>(); // nguồn trước, lộ cuoi sau cùng
            for (LoDien l = cuoi; l != null && !chuoi.Contains(l); l = LoCap(kq, l)) chuoi.Insert(0, l);
            for (int i = 0; i < chuoi.Count; i++) if (!daGhi.Contains(chuoi[i])) { BuocLo(so, kq, chuoi, i); daGhi.Add(chuoi[i]); }
            ghi.Add("lộ " + TenLo(cuoi) + " (" + lyDo + ")");
        }

        static void BuocNguon(SoTinh so, KqDien kq)
        {
            const string NH = "Nguồn điện";
            double c = BangDien.H("he_so_u20"), u3 = Ts(so, "DN_U3"), u20 = c * u3, xba = TinhDien.XBienAp(kq.SBa, kq.Uk, u20);
            so.ThemBuoc(NH, "Điện áp không tải của máy biến áp", "U20 = " + V(c) + "·U3", "U3: điện áp dây, V", V(c) + "·" + V(u3), N(u20), "V", "Schneider Cahier technique 158, tham khảo");
            so.ThemBuoc(NH, "Điện kháng máy biến áp quy về hạ áp", "Xba = uk/100·U20²/(S·1000)", "uk: điện áp ngắn mạch, %; S: công suất, kVA; bỏ qua điện trở máy biến áp (an toàn khi chọn khả năng cắt)",
                V(kq.Uk) + "/100·" + N(u20) + "²/(" + V(kq.SBa) + "·1000)", N(xba), "Ω", "uk: IEC 60076-5 bảng 1, tham khảo");
            so.ThemBuoc(NH, "Dòng ngắn mạch ba pha tại tủ nguồn", "Ik = U20/(√3·Xba)", "coi thanh cái tủ nguồn ở ngay đầu ra máy biến áp", N(u20) + "/(√3·" + N(xba) + ")", SoVn.Viet(kq.IkNguon, 0), "A", "Schneider Cahier technique 158, tham khảo");
        }

        // các bước của lộ chuoi[i]; chuoi[0..i-1] là các lộ cấp điện cho nó
        static void BuocLo(SoTinh so, KqDien kq, List<LoDien> chuoi, int i)
        {
            LoDien l = chuoi[i]; KqLo k = l.Kq;
            bool ba = Tinh3(l), ngam = l.Dung("CACH") == "D";
            string nh = "Lộ " + TenLo(l), can = ba ? "√3" : "2", cd = ABB + (ngam ? "bảng 15" : "bảng 8");
            double kc = So(l, "KC"), at = So(l, "AT"), n = So(l, "SOI"), s = So(l, "S"), len = So(l, "L"), duMax = Ts(so, "DN_DU_MAX"), truoc = k.CongDon - k.DuPt;
            bool coEta = k.Eta != 1;

            List<string> con = new List<string>(), khang = new List<string>(); // P, cosφ trống: gộp từ các lộ con
            double tongP = 0, tongQ = 0; bool coDuPhong = false, theoDuPhong = false;
            foreach (LoDien x in kq.Lo)
            {
                if (LoCap(kq, x) != l) continue;
                if (x.Kq.KhongCong) { if (x.Kq.DuPhong) coDuPhong = true; else theoDuPhong = true; continue; }
                double pc = x.Kq.Ptt / x.Kq.Eta; string t = N(x.Kq.Ptt) + (x.Kq.Eta != 1 ? "/" + N(x.Kq.Eta) : "");
                tongP += pc; tongQ += pc * x.Kq.Sin / x.Kq.Cos;
                con.Add(t); khang.Add(t + "·" + N(x.Kq.Sin / x.Kq.Cos));
            }
            bool gopP = con.Count > 0 && l["P"].Length == 0;
            so.ThemBuoc(nh, "Công suất tính toán", "Ptt = P·Kc/100", gopP && theoDuPhong ? "P: Ptt/η của động cơ dự phòng lớn nhất, vì lớn hơn tổng các tải khác (TCVN 9206:2012 5.9), kW; Kc: hệ số nhu cầu, %" : gopP ? "P: tổng Ptt/η các lộ nhận điện từ tủ này" + (coDuPhong ? ", không kể động cơ dự phòng (TCVN 9206:2012 5.9)" : "") + ", kW; Kc: hệ số nhu cầu, %" : "P: công suất đặt, kW; Kc: hệ số nhu cầu, %",
                (gopP ? "(" + string.Join(" + ", con.ToArray()) + ")" : N(So(l, "P"))) + "·" + V(kc) + "/100", V(k.Ptt), "kW", "số liệu phụ tải");
            if (con.Count > 0 && l["COS"].Length == 0)
            {
                so.ThemBuoc(nh, "Công suất phản kháng của các lộ nhận điện", "Q = Σ Pi·tanφi", "Pi = Ptt/η của từng lộ nhận điện, kW", string.Join(" + ", khang.ToArray()), SoVn.Viet(tongQ, 3), "kvar", "công thức công suất mạch xoay chiều");
                so.ThemBuoc(nh, "Hệ số công suất của lộ", "cosφ = ΣPi/√((ΣPi)² + Q²)", "gộp từ các lộ nhận điện", N(tongP) + "/√(" + N(tongP) + "² + " + N(tongQ) + "²)", V4(k.Cos), "", "công thức công suất mạch xoay chiều");
            }
            so.ThemBuoc(nh, "Dòng điện định mức", "Idm = Ptt·1000/(" + (ba ? "√3·" : "") + "U·cosφ" + (coEta ? "·η" : "") + ")", "U: điện áp " + (ba ? "dây" : "pha") + ", V; cosφ: hệ số công suất" + (k.MotPha ? "; tủ 3 pha chỉ cấp một tải 1 pha nên tính theo 1 pha" : "") + (coEta ? "; η: hiệu suất động cơ" : ""),
                N(k.Ptt) + "·1000/(" + (ba ? "√3·" : "") + V(k.U) + "·" + N(k.Cos) + (coEta ? "·" + N(k.Eta) : "") + ")", V2(k.Idm), "A", "công thức công suất mạch xoay chiều " + (ba ? "3" : "1") + " pha");
            so.ThemBuoc(nh, "Dòng điện tính toán", "Itt = K·Idm", "K: hệ số an toàn", V(k.Itt / k.Idm) + "·" + N(k.Idm), V2(k.Itt), "A", "quy ước (theo hồ sơ mẫu)");
            BuocTinh b = so.ThemBuoc(nh, "Chọn thiết bị đóng cắt", "Idm ≤ Itt ≤ AT ≤ AF", "AT: dòng định mức của thiết bị (In), A; AF: cỡ khung, A", "Idm = " + VietSat(k.Idm, at, 2) + "; Itt = " + VietSat(k.Itt, at, 2) + "; AT = " + V(at) + "; AF = " + V(So(l, "AF")),
                ThietBi(l) + ", " + ChuKl(MucTb(l)), "", QC + "2.6.3.1");
            b.Muc = MucTb(l);

            so.ThemBuoc(nh, "Hệ số hiệu chỉnh dòng cho phép", ngam ? "K = K1·K2·K3·K4" : "K = K5·K6",
                ngam ? "K1: nhiệt độ đất; K2: độ chôn sâu; K3: nhiệt trở đất; K4: nhóm " + V(k.SoMach) + " mạch trong đất" : "K5: nhóm " + V(k.SoMach) + " mạch đi chung, cáp xếp " + ChuXep(k.Nhom) + "; K6: nhiệt độ không khí",
                ngam ? V(k.Ki[1]) + "·" + V(k.Ki[2]) + "·" + V(k.Ki[3]) + "·" + V(k.Ki[4]) : V(k.Ki[5]) + "·" + V(k.Ki[6]), V4(k.K), "", ABB + (ngam ? "bảng 10 (K1), bảng 14 (K3), bảng 11 (K4)" : "bảng 5 (K5), bảng 4 (K6)"));
            b = so.ThemBuoc(nh, "Dòng cho phép của cáp " + CapGon(l), (n > 1 ? "Icp·n·K" : "Icp·K") + " ≥ AT", "Icp: dòng cho phép của một cáp ở cách lắp " + CachLap(l) + ", A" + (n > 1 ? "; n: số cáp song song" : "") + "; AT = " + V(at) + " A",
                V(k.Icp) + (n > 1 ? "·" + V(n) : "") + "·" + N(k.K), VietSat(k.IcpK, at, 2), "A", QC + "2.6.3.1; Icp: " + cd);
            b.Muc = at <= k.IcpK + 1e-9 ? MucCau(l, "dòng cho phép") : MucDat.KhongDat;
            BuocNPe(so, nh, l);

            double r20 = BangDien.R20(s), al = BangDien.H("alpha"), theta = Math.Round(20 + (k.R * n / r20 - 1) / al); // nhiệt độ ruột dẫn mà phần tính đã dùng
            so.ThemBuoc(nh, "Điện trở dây ở nhiệt độ làm việc", "r = r20·[1 + α·(θ − 20)]" + (n > 1 ? "/n" : ""), "r20: điện trở ở 20 °C, Ω/km; α = " + V(al) + " /°C; θ: nhiệt độ ruột dẫn, °C" + (n > 1 ? "; n: số cáp song song" : ""),
                V4(r20) + "·(1 + " + V(al) + "·(" + V(theta) + " − 20))" + (n > 1 ? "/" + V(n) : ""), N(k.R), "Ω/km", "r20: IEC 60228 lớp 2; α: Schneider Cahier technique 158, tham khảo");
            so.ThemBuoc(nh, "Sụt áp trên lộ", "ΔU = " + can + "·Idm·L/1000·(r·cosφ + x·sinφ)", "L: chiều dài một chiều, m; r, x: điện trở, điện kháng của lộ, Ω/km; " + (ba ? "√3: sụt áp dây của mạch 3 pha" : "2: dây đi và dây về"),
                can + "·" + N(k.Idm) + "·" + V(len) + "/1000·(" + N(k.R) + "·" + N(k.Cos) + " + " + N(k.X) + "·" + N(k.Sin) + ")", V2(k.DuV), "V", ABB + "tr. 57; x: xem ô Điện kháng cáp");
            so.ThemBuoc(nh, "Sụt áp theo phần trăm", "ΔU % = ΔU/U·100", "", N(k.DuV) + "/" + V(k.U) + "·100", V2(k.DuPt), "%", ABB + "tr. 57");
            b = so.ThemBuoc(nh, "Sụt áp cộng dồn", "ΣΔU % = ΔU % phía trên + ΔU % của lộ ≤ " + V(duMax) + " %",
                i > 0 ? "phía trên: lộ " + TenLo(chuoi[i - 1]) : k.DuPhiaTren ? "phía trên: " + PhienDien.TenO("DN_DU0") : "CHƯA kể đoạn từ nguồn tới tủ " + (l.Dung("TU").Length > 0 ? l.Dung("TU") : "cấp: sơ đồ không ghi tủ cấp, gõ ô Từ"),
                N(truoc) + " + " + N(k.DuPt), VietSat(k.CongDon, duMax, 2), "%", PhienDien.CanCuDu(duMax));
            b.Muc = MucAp(l, duMax);

            double ist = So(l, "IST");
            if (!double.IsNaN(ist))
            {
                double cosKd = Ts(so, "DN_COS_KD"), sinKd = TinhDien.Sin(cosKd), duKd = Ts(so, "DN_DU_KD");
                string t = N(truoc) + " + " + SutKd(l, l, ist, ba, cosKd, sinKd);
                for (int j = i - 1; j >= 0; j--) t += " + " + SutKd(chuoi[j], l, ist - 1, ba, cosKd, sinKd);
                b = so.ThemBuoc(nh, "Sụt áp cộng dồn lúc khởi động", "ΣΔUkđ % = ΔU % phía trên + " + can + "·Ikđ·L/1000·(r·cosφkđ + x·sinφkđ)/U·100 ≤ " + V(duKd) + " %",
                    "Ikđ = " + V(ist) + "·Idm; cosφkđ = " + V(cosKd) + (i > 0 ? "; các lộ phía trên chịu thêm phần dòng Ikđ − Idm" : ""), t, VietSat(k.DuKd, duKd, 2), "%", "TCVN 9206:2012 4.5");
                b.Muc = k.DuKd <= duKd + 1e-9 ? MucDat.Dat : MucDat.KhongDat;
            }

            ba = BaPha(l); // ngắn mạch: tủ 3 pha cấp một tải 1 pha vẫn là mạch 3 pha
            if (!double.IsNaN(k.IkCuoi))
            {
                double c = BangDien.H("he_so_u20"), u20 = c * Ts(so, "DN_U3"), xba = TinhDien.XBienAp(kq.SBa, kq.Uk, u20), r = 0, x = 0;
                List<string> tr = new List<string>(), tx = new List<string>();
                for (int j = 0; j <= i; j++)
                {
                    LoDien d = chuoi[j]; double dl = So(d, "L"), dn = So(d, "SOI"), sP = So(d, "S"), sT = STt(d), rP = BangDien.R20(sP), rT = BangDien.R20(sT), xP = XKm(so, sP), xT = XKm(so, sT);
                    r += (rP + (ba ? 0 : rT)) * dl / 1000 / dn; x += (xP + (ba ? 0 : xT)) * dl / 1000 / dn;
                    string duoi = "·" + V(dl) + "/1000" + (dn > 1 ? "/" + V(dn) : "");
                    tr.Add((ba ? V4(rP) : "(" + V4(rP) + " + " + V4(rT) + ")") + duoi); tx.Add((ba ? V4(xP) : "(" + V4(xP) + " + " + V4(xT) + ")") + duoi);
                }
                string kh = "cộng mọi lộ từ nguồn tới cuối lộ này, " + (ba ? "dây pha" : "dây pha và dây trung tính");
                so.ThemBuoc(nh, "Điện trở vòng ngắn mạch", "RΣ = Σ r20·L/1000", kh + "; ruột ở 20 °C", string.Join(" + ", tr.ToArray()), N(r), "Ω", "Schneider Cahier technique 158, tham khảo");
                so.ThemBuoc(nh, "Điện kháng vòng ngắn mạch", "XΣ = Xba + Σ x·L/1000", kh, N(xba) + " + " + string.Join(" + ", tx.ToArray()), N(xba + x), "Ω", "Schneider Cahier technique 158, tham khảo");
                so.ThemBuoc(nh, "Dòng ngắn mạch lớn nhất ở cuối lộ", "Ik = U20/(√3·√(RΣ² + XΣ²))", ba ? "ngắn mạch ba pha" : "ngắn mạch pha với trung tính",
                    N(u20) + "/(√3·√(" + N(r) + "² + " + N(xba + x) + "²))", A(k.IkCuoi), "A", "Schneider Cahier technique 158, tham khảo");
            }
            if (!double.IsNaN(IkDat(l)))
            {
                bool cuoi = l["VT"] == "CUOI";
                b = so.ThemBuoc(nh, "Khả năng cắt của thiết bị", "Icu ≥ Ik tại chỗ đặt", "Ik: dòng ngắn mạch lớn nhất ở " + (cuoi ? "cuối lộ (" + l["DEN"] : "đầu lộ (" + l.Dung("TU")) + "), kA",
                    "Icu = " + V(So(l, "ICU")) + "; Ik = " + VietSat(IkDat(l) / 1000, So(l, "ICU"), 2), ChuKl(MucCat(l)), "", QC + "2.3.4.2, 2.6.5.4 a");
                b.Muc = MucCat(l);
            }
            if (!double.IsNaN(k.IkMin))
            {
                bool coTt = !ba || So(l, "N") > 0;
                double tong = 0; List<string> t = new List<string>();
                for (int j = 0; j <= i; j++)
                {
                    LoDien d = chuoi[j]; double dn = So(d, "SOI"), sP = So(d, "S"), sT = STt(d), m = j == i ? TinhDien.KPar(dn) : dn;
                    double h = m * BangDien.KSec(sP); // hệ số theo dây pha, áp cho cả vòng (ABB tr. 73)
                    LS(So(d, "L"), sP, h, t, ref tong);
                    if (coTt) LS(So(d, "L"), sT, h, t, ref tong);
                }
                string tu = V(BangDien.H("ikmin_u")), mau = V(BangDien.H("ikmin_r")) + "·" + V(BangDien.H("rho")), hai = coTt ? "" : "2·";
                double u = Ts(so, coTt ? "DN_U1" : "DN_U3");
                bool chan = k.IkMin == TinhDien.IkTran(k.IkCuoi, coTt); // PhienDien đã lấy chặn trên thay cho số của công thức
                so.ThemBuoc(nh, "Tổng chiều dài trên tiết diện", coTt ? "Σ(L/S + L/N)" : "Σ L/S", (coTt ? "S: dây pha, N: dây trung tính, mm²" : "S: dây pha, mm²") + (t.Exists(delegate(string x) { return x.Contains("("); }) ? "; tiết diện nhân thêm hệ số điện kháng của cáp lớn và hệ số số cáp song song" : ""), string.Join(" + ", t.ToArray()), N(tong), "m/mm²", ABB + "tr. 73");
                b = so.ThemBuoc(nh, "Dòng ngắn mạch nhỏ nhất ở cuối lộ", "Ikmin = " + tu + "·U/(" + mau + "·" + hai + "Σ) ≥ ngưỡng cắt tức thời", "U: điện áp " + (coTt ? "pha" : "dây") + ", V; " + V(BangDien.H("rho")) + ": điện trở suất đồng, Ω·mm²/m; ngưỡng cắt tức thời "
                    + V(k.NguongTu) + " A" + (chan ? "; công thức bỏ trở kháng máy biến áp nên lấy không quá " + (coTt ? "Ik lớn nhất ở cuối lộ" : "ngắn mạch hai pha = √3/2·Ik lớn nhất ở cuối lộ") : ""),
                    tu + "·" + V(u) + "/(" + mau + "·" + hai + N(tong) + ")" + (chan ? " = " + A(TinhDien.IkMin(u, coTt ? tong : 2 * tong)) + "; lấy " + (coTt ? "" : "√3/2·") + A(k.IkCuoi) : ""), VietSat(k.IkMin, k.NguongTu, k.IkMin >= 1000 ? 0 : 2), "A", QC + "2.6.5.4 b; " + ABB + "tr. 73");
                b.Muc = k.IkMin >= k.NguongTu - 1e-9 ? MucDat.Dat : MucDat.CanhBao;
            }
        }

        // chọn dây trung tính, dây PE; mức lấy từ câu PhienDien đã ghi cho lộ
        static void BuocNPe(SoTinh so, string nh, LoDien l)
        {
            double s = So(l, "S"), n = So(l, "N"), pe = So(l, "PE"), min;
            bool ba = BaPha(l), giam = ba && n > 0 && n < s && s > BangDien.H("n_bang_pha");
            MucDat m = MucCau(l, "trung tính");
            string ts = "N = " + V(n) + "; S = " + V(s);
            BuocTinh b;
            if (n == 0) b = so.ThemBuoc(nh, "Chọn dây trung tính", "N = 0", m == MucDat.KhongDat ? "tải 1 pha phải có dây trung tính" : "tải 3 pha, không lộ 1 pha nào nhận điện từ lộ này", ts, "không có, " + ChuKl(m), "", QC + "2.1.5.2");
            else if (giam) b = so.ThemBuoc(nh, "Chọn dây trung tính", "N ≥ " + V(BangDien.H("n_ty_le")) + "·S và N ≥ " + V(BangDien.H("n_min")), "N nhỏ hơn dây pha chỉ được khi tải cân bằng giữa các pha, sóng hài bậc 3 nằm trong mức cho phép và dây trung tính có bảo vệ quá dòng",
                "N = " + V(n) + "; " + V(BangDien.H("n_ty_le")) + "·S = " + V(BangDien.H("n_ty_le") * s), V(n) + " mm², " + ChuKl(m), "", QC + "2.1.5.2 c");
            else b = so.ThemBuoc(nh, "Chọn dây trung tính", "N ≥ S", "N: dây trung tính, S: dây pha, mm²", ts, V(n) + " mm², " + ChuKl(m), "", QC + "2.1.5.2" + (ba && s > BangDien.H("n_bang_pha") ? "" : " a"));
            b.Muc = m;

            m = MucCau(l, "dây PE"); min = BangDien.PeMin(s);
            bool lon = s > BangDien.H("pe_toi");
            b = so.ThemBuoc(nh, "Chọn dây PE", "PE ≥ " + (s <= BangDien.H("pe_bang_pha") ? "S" : lon ? V(BangDien.H("pe_ty_le")) + "·S" : V(min)),
                "PE: dây bảo vệ bằng đồng, mm²" + (l["PE"].Length == 0 ? "; máy chọn cỡ chuẩn kế trên" + (pe > BangDien.ToiThieu(BangDien.CoDay(), min) ? ", đủ cả khi dây PE đi riêng (2.2.5.3)" : "") : ""),
                "PE = " + (pe == 0 ? "không ghi" : V(pe)) + "; " + (lon ? V(BangDien.H("pe_ty_le")) + "·S = " + V(min) : "S = " + V(s)), (pe == 0 ? "chưa có dây PE" : V(pe) + " mm²") + ", " + ChuKl(m), "", QC + "2.2.5.1 e, Bảng 2");
            b.Muc = m;
        }

        static void LS(double len, double s, double h, List<string> t, ref double tong)
        {
            tong += len / (s * h);
            t.Add(V(len) + "/" + (h == 1 ? V(s) : "(" + V(s) + "·" + N(h) + ")"));
        }

        // sụt áp (%) của dòng boi·Idm của động cơ dc chạy qua lộ l
        static string SutKd(LoDien l, LoDien dc, double boi, bool ba, double cosKd, double sinKd)
        {
            return (ba ? "√3" : "2") + "·" + V(boi) + "·" + N(dc.Kq.Idm) + "·" + V(So(l, "L")) + "/1000·(" + N(l.Kq.R) + "·" + V(cosKd) + " + " + N(l.Kq.X) + "·" + N(sinKd) + ")/" + V(dc.Kq.U) + "·100";
        }

        static void BangTm(SoTinh so, KqDien kq)
        {
            double duMax = Ts(so, "DN_DU_MAX");
            BangKq a = new BangKq(), b = new BangKq();
            a.Ten = "DÒNG ĐIỆN, THIẾT BỊ ĐÓNG CẮT, CÁP";
            a.Cot = new string[] { "Lộ", "Ptt (kW)", "Idm (A)", "Itt (A)", "Thiết bị (AF/AT)", "Icu (kA)", "Cáp (mm²)", "Trung tính / PE (mm²)", "Cách lắp", "Icp (A)", "K", "Icp·K (A)", "Icp·K − AT (A)", "Kết luận dòng điện" };
            b.Ten = "SỤT ÁP, NGẮN MẠCH";
            b.Cot = new string[] { "Lộ", "L (m)", "r (Ω/km)", "x (Ω/km)", "ΔU (V)", "ΔU (%)", "Cộng dồn (%)", "Khi khởi động (%)", "Ik chỗ đặt (kA)", "Ik nhỏ nhất (A)", "Ngưỡng cắt tức thời (A)", "Kết luận sụt áp", "Kết luận chung của lộ" };
            foreach (LoDien l in kq.Lo)
            {
                KqLo k = l.Kq; double at = So(l, "AT");
                a.Them(MucDong(l), TenLo(l), SoVn.Viet(k.Ptt, 3), VietSat(k.Idm, at, 2), VietSat(k.Itt, at, 2), ThietBi(l), V(So(l, "ICU")), CapGon(l), Day(l, "N") + " / " + Day(l, "PE"), CachLap(l), V(k.Icp), SoVn.Viet(k.K, 3), VietSat(k.IcpK, at, 0),
                    VietSat(k.IcpK - at, 0, 0), ChuKl(MucDong(l)));
                b.Them(MucLo(l), TenLo(l), V(So(l, "L")), V4(k.R), V4(k.X), V2(k.DuV), V2(k.DuPt), VietSat(k.CongDon, duMax, 2), VietSat(k.DuKd, Ts(so, "DN_DU_KD"), 2), VietSat(IkDat(l) / 1000, So(l, "ICU"), 2), VietSat(k.IkMin, k.NguongTu, k.IkMin >= 1000 ? 0 : 2), V(k.NguongTu),
                    ChuKl(MucAp(l, duMax)), ChuKl(MucLo(l)));
            }
            so.Bang.Add(a); so.Bang.Add(b);
        }

        // ----- mức của một lộ -----
        static MucDat MucTb(LoDien l)
        {
            double at = So(l, "AT");
            if (double.IsNaN(l.Kq.Idm + at)) return MucDat.ThongTin;
            return l.Kq.Idm > at + 1e-9 || So(l, "AF") < at ? MucDat.KhongDat : l.Kq.Itt > at + 1e-9 ? MucDat.CanhBao : MucDat.Dat;
        }
        static MucDat MucDong(LoDien l)
        {
            if (double.IsNaN(l.Kq.IcpK)) return MucDat.ThongTin;
            return So(l, "AT") > l.Kq.IcpK + 1e-9 ? MucDat.KhongDat : MucTb(l) == MucDat.Dat ? MucCau(l, "dòng cho phép") : MucTb(l); // câu cảnh báo có "dòng cho phép": Icp·K chưa chắc đúng
        }
        static MucDat MucAp(LoDien l, double duMax)
        {
            if (double.IsNaN(l.Kq.CongDon)) return MucDat.ThongTin;
            return l.Kq.CongDon > duMax + 1e-9 ? MucDat.KhongDat : l.Kq.DuPhiaTren && l.Kq.CongDon <= BangDien.H("du_max") + 1e-9 ? MucDat.Dat : MucDat.CanhBao;
        }
        static MucDat MucCat(LoDien l)
        {
            if (double.IsNaN(IkDat(l))) return MucDat.ThongTin;
            if (!(So(l, "ICU") * 1000 >= IkDat(l) - 1e-6)) return MucDat.KhongDat;
            return l.Dung("TB") == "MCB" && IkDat(l) > BangDien.H("icn_mcb") * 1000 + 1e-6 ? MucDat.CanhBao : MucDat.Dat; // không có MCB nào cắt nổi mức đó
        }
        static MucDat MucCau(LoDien l, string chu)
        {
            Predicate<string> co = delegate(string c) { return c.Contains(chu); };
            return l.Kq.KhongDat.Exists(co) ? MucDat.KhongDat : l.Kq.CanhBao.Exists(co) ? MucDat.CanhBao : MucDat.Dat;
        }
        static MucDat MucLo(LoDien l) { return l.Kq.KhongDat.Count > 0 ? MucDat.KhongDat : l.Kq.CanhBao.Count > 0 ? MucDat.CanhBao : l.Kq.Thieu.Count > 0 ? MucDat.ThongTin : MucDat.Dat; }

        // ----- đọc ô -----
        static double Ts(SoTinh so, string ma)
        {
            foreach (ThamSo t in so.DsThamSo) if (t.Ma == ma) return t.So();
            throw new InvalidDataException("Thiếu tham số " + ma + ".");
        }
        static double So(LoDien l, string ma) { string loi; return SoVn.DocO(l.Dung(ma), CotLo.Tim(ma).DonVi, out loi); }
        static bool BaPha(LoDien l) { return l.Dung("PHA") == "3"; }
        static bool Tinh3(LoDien l) { return BaPha(l) && !l.Kq.MotPha; } // dòng điện, sụt áp theo công thức 3 pha
        static double IkDat(LoDien l) { return l["VT"] == "CUOI" ? l.Kq.IkCuoi : l.Kq.IkDau; }
        static double STt(LoDien l) { double n = So(l, "N"); return n > 0 ? n : So(l, "S"); } // không có dây trung tính: tính như bằng dây pha, như PhienDien
        static double XKm(SoTinh so, double s) { double x = Ts(so, "DN_X"); return double.IsNaN(x) ? TinhDien.XCap(s) : x; }
        static LoDien LoCap(KqDien kq, LoDien l)
        {
            string tu = BangDien.KhoaTen(l.Dung("TU"));
            return tu.Length == 0 ? null : kq.Lo.Find(delegate(LoDien x) { return BangDien.KhoaTen(x["DEN"]) == tu; });
        }

        // ----- viết chữ -----
        static string V(double x) { return SoVn.VietGon(x, 3); }
        static string V2(double x) { return SoVn.Viet(x, 2); }
        static string V4(double x) { return SoVn.VietGon(x, 4); }
        static string A(double x) { return SoVn.Viet(x, x >= 1000 ? 0 : 2); } // dòng ngắn mạch
        // sáu chữ số có nghĩa: số thay vào công thức phải ra đúng kết quả đã in
        static string N(double x) { return SoVn.VietGon(x, x == 0 || double.IsNaN(x) ? 0 : Math.Min(9, Math.Max(0, 5 - (int)Math.Floor(Math.Log10(Math.Abs(x)))))); }
        // số đem so với giới hạn: thêm số lẻ khi làm tròn che mất kết luận (5,003 so với 5 không in "5,00")
        internal static string VietSat(double x, double gioiHan, int le)
        {
            while (le < 6 && Math.Abs(x - gioiHan) > 1e-6 && Math.Round(x, le) == Math.Round(gioiHan, le)) le++;
            return SoVn.Viet(x, le);
        }
        static string Chu(LoDien l, string ma) { string s = l.Dung(ma); return s.Length == 0 ? "—" : Ngat(s); }
        static string Day(LoDien l, string ma) { double x = So(l, ma); return x > 0 ? V(x) : "—"; }
        static string ChuKl(MucDat m) { return m == MucDat.ThongTin ? "—" : SoTinh.ChuMuc(m); }
        static string TenLo(LoDien l) { return (l.Dung("TU").Length > 0 ? l.Dung("TU") : "(không rõ tủ cấp)") + " → " + l["DEN"]; }
        static string CachLap(LoDien l) { return Chu(l, "CACH") + (l.Kq.Nhom.Length > 0 ? " / " + l.Kq.Nhom : ""); }
        static string ChuXep(string nhom)
        {
            switch (nhom)
            {
                case "THANG": return "THANG (một lớp trên thang cáp)";
                case "MANG": return "MANG (một lớp trên máng đục lỗ)";
                case "TUONG": return "TUONG (một lớp sát tường, sàn, máng kín)";
                case "BO": return "BO (bó chung, trong ống, trong hộp)";
                case "RIENG": return "RIENG (đi riêng, không giảm)";
                default: return nhom;
            }
        }
        static string ThietBi(LoDien l) { return Chu(l, "TB") + " " + V(So(l, "CUC")) + "P " + V(So(l, "AF")) + "/" + V(So(l, "AT")) + " A"; }
        static string CapGon(LoDien l) { double n = So(l, "SOI"); return (n > 1 ? V(n) + " × " : "") + l.Dung("CAP") + " " + l.Dung("LOI") + "×" + V(So(l, "S")); }

        static string Ngat(string s)
        {
            string ra = ""; int dai = 0;
            foreach (string t in s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                bool xuong = dai > 0 && dai + 1 + t.Length > RONG_TEN;
                ra += (dai == 0 ? "" : xuong ? "\n" : " ") + t;
                dai = xuong || dai == 0 ? t.Length : dai + 1 + t.Length;
            }
            return ra;
        }

        /// Bề rộng một dòng chữ Arial, bội số của cao chữ hoa (ước theo nhóm chữ, thiên rộng).
        static double BeRong(string s)
        {
            double r = 0;
            foreach (char c in ChuVn.BoDau(s))
                r += "MW%Φ".IndexOf(c) >= 0 ? 1.33 : "mw→".IndexOf(c) >= 0 ? 1.2 : char.IsUpper(c) ? 1.03 : "iljtfrI.,:;|()/·- ²".IndexOf(c) >= 0 ? 0.48 : 0.82;
            return r;
        }
    }
}
