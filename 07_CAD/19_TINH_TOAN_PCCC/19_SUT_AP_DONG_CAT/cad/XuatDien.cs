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
                    else if (c == C_ICU) o.Muc = MucCat(l) == MucDat.KhongDat ? MucDat.KhongDat : MucDat.ThongTin;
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
            double kc = So(l, "KC"), p = So(l, "P"), hieu = k.IcpK - So(l, "AT");
            if (double.IsNaN(kc)) kc = 100;
            if (double.IsNaN(p)) p = k.Ptt * 100 / kc;
            string ten = l["TEN"], den = Ngat(l["DEN"]);
            if (ten.Length > 0 && ten != l["DEN"]) den += "\n" + Ngat(ten);
            string cuc = V(So(l, "CUC"));
            return new string[]
            {
                stt.ToString(), Ngat(l.Dung("TU")), den, BaPha(l) ? (So(l, "N") > 0 ? "3Φ4W" : "3Φ3W") : "1Φ2W", V(k.U), SoVn.Viet(p, 3), V(kc),
                SoVn.Viet(k.Ptt, 3), V(k.Cos), SoVn.VietGon(k.Sin, 2), V2(k.Idm), V2(k.Itt / k.Idm), V2(k.Itt),
                Chu(l, "TB"), cuc == "—" ? cuc : cuc + "P", V(So(l, "AF")), V(So(l, "AT")), V(So(l, "ICU")),
                Chu(l, "CAP"), V(So(l, "SOI")), Chu(l, "LOI"), V(So(l, "S")), Day(l, "N"), Day(l, "PE"), SoVn.Viet(k.Icp, 0),
                Chu(l, "CACH"), V2(k.Ki[1]), V2(k.Ki[2]), V2(k.Ki[3]), V2(k.Ki[4]), V2(k.Ki[5]), V2(k.Ki[6]), SoVn.Viet(k.K, 3), SoVn.Viet(k.IcpK, 0), VietSat(hieu, 0, 0), ChuKl(MucDong(l)),
                V(So(l, "L")), V2(k.DuV), V2(k.DuPt), VietSat(k.CongDon, duMax, 2), ChuKl(MucAp(l, duMax))
            };
        }

        static void GhiChuBang(BangDn b, KqDien kq)
        {
            b.GhiChu.Add("Idm = Ptt·1000/(U·cosφ·η), 3 pha chia thêm √3; Itt = K·Idm; điều kiện chọn: Itt ≤ AT ≤ Icp·K.");
            b.GhiChu.Add("ΔU = 2·Idm·L/1000·(r·cosφ + x·sinφ) (1 pha), √3 thay cho 2 (3 pha); ΔU % = ΔU/U·100; cộng dồn = ΔU % của lộ + của các lộ phía trên.");
            b.GhiChu.Add("K = K1·K2·K3·K4·K5·K6. Cáp chôn (cách lắp D): K1 nhiệt độ đất, K2 độ chôn sâu, K3 nhiệt trở đất, K4 nhóm mạch trong đất. Cáp trong không khí: K5 nhóm mạch, K6 nhiệt độ không khí.");
            b.GhiChu.Add("Chữ khác màu ở các cột chọn: trị số máy chọn vì ô nhập để trống.");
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
            foreach (string c in cau) ra.Add(dau + c + " (lộ " + string.Join(", ", lo[c].ToArray()) + ").");
        }

        // ----- thuyết minh -----
        /// Thêm vào so: bước tính của lộ có sụt áp cộng dồn lớn nhất cùng các lộ phía trên, và hai bảng kết quả. so.DsThamSo phải có sẵn các ô DN_*.
        public static void Buoc(SoTinh so, KqDien kq)
        {
            LoDien xau = null;
            foreach (LoDien l in kq.Lo) if (!double.IsNaN(l.Kq.CongDon) && (xau == null || l.Kq.CongDon > xau.Kq.CongDon)) xau = l;
            if (xau != null)
            {
                List<LoDien> chuoi = new List<LoDien>(); // nguồn trước, lộ bất lợi nhất sau cùng
                for (LoDien l = xau; l != null && !chuoi.Contains(l); l = LoCap(kq, l)) chuoi.Insert(0, l);
                if (!double.IsNaN(kq.SBa)) BuocNguon(so, kq);
                for (int i = 0; i < chuoi.Count; i++) BuocLo(so, kq, chuoi, i);
                so.GhiChu.Add("Bước tính ghi cho lộ bất lợi nhất về sụt áp (" + TenLo(xau) + ")" + (chuoi.Count > 1 ? " và các lộ cấp điện cho nó" : "") + "; các lộ khác cùng công thức, số ở bảng kết quả.");
            }
            BangTm(so, kq);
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
            bool ba = BaPha(l), ngam = l.Dung("CACH") == "D";
            string nh = "Lộ " + TenLo(l), can = ba ? "√3" : "2", cd = ABB + (ngam ? "bảng 15" : "bảng 8");
            double kc = So(l, "KC"), at = So(l, "AT"), n = So(l, "SOI"), s = So(l, "S"), len = So(l, "L"), duMax = Ts(so, "DN_DU_MAX"), truoc = k.CongDon - k.DuPt;
            bool coEta = k.Eta != 1;

            List<string> con = new List<string>(); // P trống: tổng các lộ con
            if (l["P"].Length == 0)
                foreach (LoDien x in kq.Lo) if (LoCap(kq, x) == l) con.Add(N(x.Kq.Ptt) + (x.Kq.Eta != 1 ? "/" + V(x.Kq.Eta) : ""));
            so.ThemBuoc(nh, "Công suất tính toán", "Ptt = P·Kc/100", con.Count > 0 ? "P: tổng công suất các lộ nhận điện từ tủ này, kW; Kc: hệ số nhu cầu, %" : "P: công suất đặt, kW; Kc: hệ số nhu cầu, %",
                (con.Count > 0 ? "(" + string.Join(" + ", con.ToArray()) + ")" : V(So(l, "P"))) + "·" + V(kc) + "/100", SoVn.Viet(k.Ptt, 3), "kW", "số liệu phụ tải");
            so.ThemBuoc(nh, "Dòng điện định mức", "Idm = Ptt·1000/(" + (ba ? "√3·" : "") + "U·cosφ" + (coEta ? "·η" : "") + ")", "U: điện áp " + (ba ? "dây" : "pha") + ", V; cosφ: hệ số công suất" + (coEta ? "; η: hiệu suất động cơ" : ""),
                N(k.Ptt) + "·1000/(" + (ba ? "√3·" : "") + V(k.U) + "·" + V(k.Cos) + (coEta ? "·" + V(k.Eta) : "") + ")", V2(k.Idm), "A", "công thức công suất mạch xoay chiều " + (ba ? "3" : "1") + " pha");
            so.ThemBuoc(nh, "Dòng điện tính toán", "Itt = K·Idm", "K: hệ số an toàn", V(k.Itt / k.Idm) + "·" + N(k.Idm), V2(k.Itt), "A", "quy ước (theo hồ sơ mẫu)");
            BuocTinh b = so.ThemBuoc(nh, "Chọn thiết bị đóng cắt", "Idm ≤ Itt ≤ AT ≤ AF", "AT: dòng định mức của thiết bị (In), A; AF: cỡ khung, A", V2(k.Idm) + "; " + V2(k.Itt) + "; " + V(at) + "; " + V(So(l, "AF")),
                ThietBi(l) + ", " + ChuKl(MucTb(l)), "", QC + "2.6.3.1");
            b.Muc = MucTb(l);

            so.ThemBuoc(nh, "Hệ số hiệu chỉnh dòng cho phép", ngam ? "K = K1·K2·K3·K4" : "K = K5·K6",
                ngam ? "K1: nhiệt độ đất; K2: độ chôn sâu; K3: nhiệt trở đất; K4: nhóm mạch trong đất" : "K5: nhóm mạch đi chung; K6: nhiệt độ không khí",
                ngam ? V(k.Ki[1]) + "·" + V(k.Ki[2]) + "·" + V(k.Ki[3]) + "·" + V(k.Ki[4]) : V(k.Ki[5]) + "·" + V(k.Ki[6]), SoVn.Viet(k.K, 3), "", ABB + (ngam ? "bảng 10 đến 14 (số nhập)" : "bảng 5 (K5), bảng 4 (K6)"));
            b = so.ThemBuoc(nh, "Dòng cho phép của cáp " + CapGon(l), (n > 1 ? "Icp·n·K" : "Icp·K") + " ≥ AT", "Icp: dòng cho phép của một cáp, cách lắp " + l.Dung("CACH") + ", A" + (n > 1 ? "; n: số cáp song song" : "") + "; AT = " + V(at) + " A",
                V(k.Icp) + (n > 1 ? "·" + V(n) : "") + "·" + N(k.K), V2(k.IcpK), "A", QC + "2.6.3.1; Icp: " + cd);
            b.Muc = at <= k.IcpK + 1e-9 ? MucDat.Dat : MucDat.KhongDat;

            double r20 = BangDien.R20(s), al = BangDien.H("alpha"), theta = Math.Round(20 + (k.R * n / r20 - 1) / al); // nhiệt độ ruột dẫn mà phần tính đã dùng
            so.ThemBuoc(nh, "Điện trở dây ở nhiệt độ làm việc", "r = r20·[1 + α·(θ − 20)]" + (n > 1 ? "/n" : ""), "r20: điện trở ở 20 °C, Ω/km; α = " + V(al) + " /°C; θ: nhiệt độ ruột dẫn, °C",
                V4(r20) + "·(1 + " + V(al) + "·(" + V(theta) + " − 20))" + (n > 1 ? "/" + V(n) : ""), N(k.R), "Ω/km", "r20: IEC 60228 lớp 2; α: Schneider Cahier technique 158, tham khảo");
            so.ThemBuoc(nh, "Sụt áp trên lộ", "ΔU = " + can + "·Idm·L/1000·(r·cosφ + x·sinφ)", "L: chiều dài một chiều, m; r, x: điện trở, điện kháng của lộ, Ω/km; " + (ba ? "√3: sụt áp dây của mạch 3 pha" : "2: dây đi và dây về"),
                can + "·" + N(k.Idm) + "·" + V(len) + "/1000·(" + N(k.R) + "·" + V(k.Cos) + " + " + N(k.X) + "·" + N(k.Sin) + ")", V2(k.DuV), "V", ABB + "tr. 57; x: xem ô Điện kháng cáp");
            so.ThemBuoc(nh, "Sụt áp theo phần trăm", "ΔU % = ΔU/U·100", "", N(k.DuV) + "/" + V(k.U) + "·100", V2(k.DuPt), "%", QC + "2.1.7");
            b = so.ThemBuoc(nh, "Sụt áp cộng dồn", "ΣΔU % = ΔU % phía trên + ΔU % của lộ ≤ " + V(duMax) + " %",
                i > 0 ? "phía trên: lộ " + TenLo(chuoi[i - 1]) : k.DuPhiaTren ? "phía trên: sụt áp có sẵn tới tủ nguồn (DN_DU0)" : "CHƯA kể đoạn từ nguồn tới tủ " + l.Dung("TU"),
                N(truoc) + " + " + N(k.DuPt), VietSat(k.CongDon, duMax, 2), "%", QC + "2.1.7");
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
                    N(u20) + "/(√3·√(" + N(r) + "² + " + N(xba + x) + "²))", V2(k.IkCuoi), "A", "Schneider Cahier technique 158, tham khảo");
            }
            if (!double.IsNaN(IkDat(l)))
            {
                bool cuoi = l["VT"] == "CUOI";
                b = so.ThemBuoc(nh, "Khả năng cắt của thiết bị", "Icu ≥ Ik tại chỗ đặt", "Ik: dòng ngắn mạch lớn nhất ở " + (cuoi ? "cuối lộ, tủ " + l["DEN"] : "đầu lộ, tủ " + l.Dung("TU")) + ", kA",
                    V(So(l, "ICU")) + "; " + SoVn.Viet(IkDat(l) / 1000, 2), ChuKl(MucCat(l)), "", QC + "2.3.4.2, 2.6.5.4 a");
                b.Muc = MucCat(l);
            }
            if (!double.IsNaN(k.IkMin))
            {
                bool coTt = !ba || So(l, "N") > 0;
                double tong = 0; List<string> t = new List<string>();
                for (int j = 0; j <= i; j++)
                {
                    LoDien d = chuoi[j]; double dn = So(d, "SOI"), sP = So(d, "S"), sT = STt(d), m = j == i ? TinhDien.KPar(dn) : dn;
                    LS(So(d, "L"), sP, m, t, ref tong);
                    if (coTt) LS(So(d, "L"), sT, m, t, ref tong);
                }
                string tu = V(BangDien.H("ikmin_u")), mau = V(BangDien.H("ikmin_r")) + "·" + V(BangDien.H("rho")), hai = coTt ? "" : "2·";
                double u = Ts(so, coTt ? "DN_U1" : "DN_U3");
                so.ThemBuoc(nh, "Tổng chiều dài trên tiết diện", coTt ? "Σ(L/S + L/N)" : "Σ L/S", "S, N: dây pha, dây trung tính, mm²; cáp từ 120 mm² nhân hệ số điện kháng, cáp song song nhân hệ số số cáp", string.Join(" + ", t.ToArray()), N(tong), "m/mm²", ABB + "tr. 73");
                b = so.ThemBuoc(nh, "Dòng ngắn mạch nhỏ nhất ở cuối lộ", "Ikmin = " + tu + "·U/(" + mau + "·" + hai + "Σ) ≥ ngưỡng cắt tức thời", "U: điện áp " + (coTt ? "pha" : "dây") + ", V; " + V(BangDien.H("rho")) + ": điện trở suất đồng, Ω·mm²/m; ngưỡng cắt tức thời "
                    + V2(k.NguongTu) + " A", tu + "·" + V(u) + "/(" + mau + "·" + hai + N(tong) + ")", V2(k.IkMin), "A", QC + "2.6.5.4 b; " + ABB + "tr. 73");
                b.Muc = k.IkMin >= k.NguongTu - 1e-9 ? MucDat.Dat : MucDat.CanhBao;
            }
        }

        static void LS(double len, double s, double m, List<string> t, ref double tong)
        {
            double h = m * BangDien.KSec(s);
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
            a.Cot = new string[] { "Lộ", "Ptt (kW)", "Idm (A)", "Itt (A)", "Thiết bị (AF/AT)", "Icu (kA)", "Cáp (mm²)", "Trung tính (mm²)", "PE (mm²)", "Icp (A)", "K", "Icp·K (A)", "Icp·K − AT (A)", "Kết luận dòng điện" };
            b.Ten = "SỤT ÁP, NGẮN MẠCH";
            b.Cot = new string[] { "Lộ", "L (m)", "r (Ω/km)", "x (Ω/km)", "ΔU (V)", "ΔU (%)", "Cộng dồn (%)", "Khi khởi động (%)", "Ik chỗ đặt (kA)", "Ik nhỏ nhất (A)", "Ngưỡng cắt tức thời (A)", "Kết luận sụt áp", "Kết luận chung của lộ" };
            foreach (LoDien l in kq.Lo)
            {
                KqLo k = l.Kq;
                a.Them(MucDong(l), TenLo(l), SoVn.Viet(k.Ptt, 3), V2(k.Idm), V2(k.Itt), ThietBi(l), V(So(l, "ICU")), CapGon(l), Day(l, "N"), Day(l, "PE"), V(k.Icp), SoVn.Viet(k.K, 3), SoVn.Viet(k.IcpK, 0),
                    VietSat(k.IcpK - So(l, "AT"), 0, 0), ChuKl(MucDong(l)));
                b.Them(MucLo(l), TenLo(l), V(So(l, "L")), V4(k.R), V4(k.X), V2(k.DuV), V2(k.DuPt), VietSat(k.CongDon, duMax, 2), V2(k.DuKd), SoVn.Viet(IkDat(l) / 1000, 2), V2(k.IkMin), V(k.NguongTu),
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
            return So(l, "AT") > l.Kq.IcpK + 1e-9 ? MucDat.KhongDat : MucTb(l);
        }
        static MucDat MucAp(LoDien l, double duMax)
        {
            if (double.IsNaN(l.Kq.CongDon)) return MucDat.ThongTin;
            return l.Kq.CongDon > duMax + 1e-9 ? MucDat.KhongDat : l.Kq.DuPhiaTren ? MucDat.Dat : MucDat.CanhBao;
        }
        static MucDat MucCat(LoDien l) { return double.IsNaN(IkDat(l)) ? MucDat.ThongTin : So(l, "ICU") * 1000 >= IkDat(l) - 1e-6 ? MucDat.Dat : MucDat.KhongDat; }
        static MucDat MucLo(LoDien l) { return l.Kq.KhongDat.Count > 0 ? MucDat.KhongDat : l.Kq.CanhBao.Count > 0 ? MucDat.CanhBao : l.Kq.Thieu.Count > 0 ? MucDat.ThongTin : MucDat.Dat; }

        // ----- đọc ô -----
        static double Ts(SoTinh so, string ma)
        {
            foreach (ThamSo t in so.DsThamSo) if (t.Ma == ma) return t.So();
            throw new InvalidDataException("Thiếu tham số " + ma + ".");
        }
        static double So(LoDien l, string ma) { string loi; return SoVn.DocO(l.Dung(ma), CotLo.Tim(ma).DonVi, out loi); }
        static bool BaPha(LoDien l) { return l.Dung("PHA") == "3"; }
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
        // năm chữ số có nghĩa: số thay vào công thức phải ra đúng kết quả đã in
        static string N(double x) { return SoVn.VietGon(x, x == 0 || double.IsNaN(x) ? 0 : Math.Min(9, Math.Max(0, 4 - (int)Math.Floor(Math.Log10(Math.Abs(x)))))); }
        // số đem so với giới hạn: thêm số lẻ khi làm tròn che mất kết luận (5,003 so với 5 không in "5,00")
        static string VietSat(double x, double gioiHan, int le)
        {
            while (le < 6 && Math.Abs(x - gioiHan) > 1e-6 && Math.Round(x, le) == gioiHan) le++;
            return SoVn.Viet(x, le);
        }
        static string Chu(LoDien l, string ma) { string s = l.Dung(ma); return s.Length == 0 ? "—" : Ngat(s); }
        static string Day(LoDien l, string ma) { double x = So(l, ma); return x > 0 ? V(x) : "—"; }
        static string ChuKl(MucDat m) { return m == MucDat.ThongTin ? "—" : SoTinh.ChuMuc(m); }
        static string TenLo(LoDien l) { return l.Dung("TU") + " → " + l["DEN"]; }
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
