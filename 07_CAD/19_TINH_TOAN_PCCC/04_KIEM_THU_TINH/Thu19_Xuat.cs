// Thử XuatDien: bảng khuôn EL-01 (ô gộp, bề rộng, số lẻ, màu), bước tính (thay số bấm lại phải ra kết quả đã in), hai bảng thuyết minh.
// KqDien dựng tay theo chín dòng của hồ sơ mẫu người dùng gửi, không qua PhienDien. Cần: BangDien, TinhDien, XuatDien, KieuDien.
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan.Dien;

namespace TKPCCC.TinhToan
{
    public static class Thu19_Xuat
    {
        static ThamSo Ts(string ma, string gt) { ThamSo t = new ThamSo(); t.Ma = ma; t.Ten = ma; t.GiaTri = gt; return t; }
        static SoTinh So()
        {
            SoTinh so = new SoTinh();
            foreach (string s in "DN_DU_MAX=5|DN_DU_KD=15|DN_COS_KD=0,35|DN_U1=220|DN_U3=380|DN_X=".Split('|')) so.DsThamSo.Add(Ts(s.Split('=')[0], s.Split('=')[1]));
            return so;
        }

        // o: ô người gõ; may: ô máy chọn ("AT=16;AF=32"). Số kết quả tính bằng công thức mục 3 của kế hoạch, độc lập với PhienDien.
        static LoDien Lo(string o, string may, double u, double ptt, double cos, double eta, double r, double x, double icp, double truoc, bool phiaTren)
        {
            LoDien l = new LoDien(); KqLo k = l.Kq = new KqLo();
            foreach (string s in o.Split(';')) l[s.Split('=')[0]] = s.Split('=')[1];
            foreach (string s in may.Split(';')) k.DeXuat[s.Split('=')[0]] = s.Split('=')[1];
            bool ba = u > 300; string loi;
            double len = SoVn.DocO(l["L"], "m", out loi), n = Math.Max(1, SoVn.DocSoNhap(l.Dung("SOI")));
            k.U = u; k.Ptt = ptt; k.Cos = cos; k.Sin = Math.Sqrt(1 - cos * cos); k.Eta = eta;
            k.Idm = ptt * 1000 / (u * cos * eta * (ba ? Math.Sqrt(3) : 1)); k.Itt = 1.2 * k.Idm;
            k.Nhom = "THANG"; k.Ki[5] = 0.78; k.Ki[6] = 0.91; k.K = 0.78 * 0.91; k.Icp = icp; k.IcpK = n * icp * k.K;
            k.R = 1.28 * r / n; k.X = x / n;
            k.DuV = (ba ? Math.Sqrt(3) : 2) * k.Idm * len / 1000 * (k.R * cos + k.X * k.Sin); k.DuPt = k.DuV / u * 100; k.CongDon = truoc + k.DuPt; k.DuPhiaTren = phiaTren;
            return l;
        }

        internal static KqDien Mau()
        {
            const string M1 = "PHA=1;KC=100;COS=0,8;ETA=1;TB=MCB;CUC=2;AF=32;VT=DAU;SOI=1;LOI=2C;CAP=CXV-FR;CACH=B2;";
            KqDien kq = new KqDien(); kq.So = So();
            LoDien ut = Lo("TU=Tủ điện tổng;DEN=TĐ-UT;TEN=Tủ cấp nguồn ưu tiên;L=200;S=4;AT=16", M1 + "P=0,507;N=4;PE=4;ICU=6", 220, 0.507, 0.8, 1, 4.61, 0.1, 40, 0, true);
            kq.Lo.Add(ut);
            string[] ten = { "TTBC", "TTDKXF 1", "TTDKXF 2", "TTDKXF 3", "TTDKXF 4", "TGDKV" }; double[] p = { 0.093, 0.062, 0.066, 0.063, 0.062, 0.11 };
            for (int i = 0; i < 6; i++)
                kq.Lo.Add(Lo("TU=TD UT;DEN=" + ten[i] + ";L=50;P=" + SoVn.VietGon(p[i], 3), M1 + "AT=10;S=2,5;N=2,5;PE=2,5;ICU=6", 220, p[i], 0.8, 1, 7.41, 0.1, 30, ut.Kq.CongDon, true));
            kq.Lo.Add(Lo("TU=TĐ-UT;DEN=EX;L=250;P=0,051;PE=0", M1 + "AT=10;S=1,5;N=1,5;ICU=6", 220, 0.051, 0.8, 1, 12.1, 0.1, 22, ut.Kq.CongDon, true));
            kq.Lo.Add(Lo("TU=TĐ-KUT;DEN=EM;L=250;P=0,24", M1 + "AT=10;S=1,5;N=1,5;PE=1,5;ICU=6", 220, 0.24, 0.8, 1, 12.1, 0.1, 22, 0, false));
            kq.Lo[7].Kq.CanhBao.Add("bản vẽ không ghi dây PE"); kq.Lo[8].Kq.CanhBao.Add("cộng dồn chưa kể đoạn phía trên");
            return kq;
        }

        internal static LoDien Bom()
        {
            LoDien l = Lo("TU=MSB;DEN=BƠM;P=37;ETA=0,9;COS=0,85;IST=6;L=60;S=25", "LOAI=DONG_CO;PHA=3;KC=100;TB=MCCB;CUC=3;AF=100;AT=100;ICU=65;SOI=1;LOI=3C;N=0;PE=16;CAP=CXV-FR;CACH=B2;VT=DAU", 380, 37, 0.85, 0.9, 1.15 / 1.28 * (1 + 0.004 * 70), 0.08, 105, 0, true);
            l.Kq.R = TinhDien.RNong(BangDien.R20(25), 90);
            l.Kq.DuV = TinhDien.SutAp(l.Kq.Idm, 60, l.Kq.R, 0.08, 0.85, true); l.Kq.CongDon = l.Kq.DuPt = l.Kq.DuV / 3.8; l.Kq.DuKd = 4.831;
            return l;
        }

        static string Hang(BangDn b, int hang)
        {
            string[] s = new string[b.Rong.Length];
            foreach (ODn o in b.O) if (o.Hang == hang) s[o.Cot] = o.Chu;
            return string.Join("|", s);
        }
        static ODn O(BangDn b, int hang, int cot) { return b.O.Find(delegate(ODn o) { return o.Hang == hang && o.Cot == cot; }); }

        public static void Chay(ThuKiem k)
        {
            BangMau(k); MauSac(k); BeRong(k); BuocMau(k); BuocNganMach(k); BuocDongCo(k); BuocNPe(k); CachXep(k); BangThuyetMinh(k);
        }

        static void BangMau(ThuKiem k)
        {
            BangDn b = XuatDien.Bang(Mau());
            k.Dung("XD 41 cột, 4 hàng tiêu đề, 13 hàng", b.Rong.Length == 41 && b.SoHangDau == 4 && b.SoHang == 13, b.Rong.Length + "/" + b.SoHangDau + "/" + b.SoHang);
            int[,] phu = new int[b.SoHang, b.Rong.Length];
            bool lan = false;
            foreach (ODn o in b.O)
            {
                if (o.TieuDe != (o.Hang < b.SoHangDau) || (o.TieuDe && o.Hang + o.SoHang > b.SoHangDau)) lan = true;
                for (int h = 0; h < o.SoHang; h++) for (int c = 0; c < o.SoCot; c++) phu[o.Hang + h, o.Cot + c]++;
            }
            int sai = 0; foreach (int x in phu) if (x != 1) sai++;
            k.Dung("XD mọi ô lưới được phủ đúng một lần, tiêu đề không lấn hàng số", sai == 0 && !lan, sai + " ô sai");
            k.Chua("XD tiêu đề sụt áp lấy giới hạn từ tham số", string.Join("|", b.O.ConvertAll(delegate(ODn o) { return o.Chu; }).ToArray()), "KIỂM TRA SỤT ÁP (ΔU ≤ 5 %)");
            // Idm = 0,507·1000/(220·0,8) = 2,88; Itt = 1,2·2,88 = 3,46; Icp·K = 40·0,7098 = 28; 28,39 − 16 = 12; ΔU = 2·2,8807·0,2·(5,9008·0,8 + 0,1·0,6) = 5,51
            k.Chu("XD hàng TĐ-UT", Hang(b, 4), "1|Tủ điện tổng|TĐ-UT\nTủ cấp nguồn ưu tiên|1Φ2W|220|0,507|100|0,507|0,8|0,6|2,88|1,20|3,46|MCB|2P|32|16|6|CXV-FR|1|2C|4|4|4|40|B2 / THANG|1,00|1,00|1,00|1,00|0,78|0,91|0,710|28|12|ĐẠT|200|5,51|2,50|2,50|ĐẠT");
            k.Chu("XD hàng TTBC", Hang(b, 5), "2|TD UT|TTBC|1Φ2W|220|0,093|100|0,093|0,8|0,6|0,53|1,20|0,63|MCB|2P|32|10|6|CXV-FR|1|2C|2,5|2,5|2,5|30|B2 / THANG|1,00|1,00|1,00|1,00|0,78|0,91|0,710|21|11|ĐẠT|50|0,40|0,18|2,69|ĐẠT");
            k.Chu("XD hàng EX, không có PE", Hang(b, 11), "8|TĐ-UT|EX|1Φ2W|220|0,051|100|0,051|0,8|0,6|0,29|1,20|0,35|MCB|2P|32|10|6|CXV-FR|1|2C|1,5|1,5|—|22|B2 / THANG|1,00|1,00|1,00|1,00|0,78|0,91|0,710|16|6|ĐẠT|250|1,80|0,82|3,32|ĐẠT");
            k.Chu("XD hàng EM, chưa có phía trên", Hang(b, 12), "9|TĐ-KUT|EM|1Φ2W|220|0,240|100|0,240|0,8|0,6|1,36|1,20|1,64|MCB|2P|32|10|6|CXV-FR|1|2C|1,5|1,5|1,5|22|B2 / THANG|1,00|1,00|1,00|1,00|0,78|0,91|0,710|16|6|ĐẠT|250|8,49|3,86|3,86|CẢNH BÁO");
        }

        static void MauSac(ThuKiem k)
        {
            KqDien kq = Mau();
            LoDien t = kq.Lo[1], e = kq.Lo[8];
            t["AT"] = "25"; t.Kq.KhongDat.Add("AT lớn hơn dòng cho phép của cáp");               // 25 > 21,29
            kq.Lo[2]["AT"] = "0,4"; kq.Lo[2].Kq.CanhBao.Add("Itt lớn hơn AT");                     // Idm 0,352 ≤ 0,4 < Itt 0,423
            t.Kq.IkDau = 7000; e.Kq.CongDon = 5.003; e.Kq.KhongDat.Add("sụt áp cộng dồn quá 5 %"); // Icu 6 kA < 7 kA
            kq.Lo[3].Kq.KhongDat.Add("AT lớn hơn dòng cho phép của cáp");
            BangDn b = XuatDien.Bang(kq);
            k.Dung("XD ô máy chọn: S của TTBC", O(b, 5, 21).DeXuat && !O(b, 4, 21).DeXuat && O(b, 4, 5).DeXuat && !O(b, 5, 5).DeXuat);
            k.Dung("XD số tính ra, PE người gõ 0 không phải máy chọn", !O(b, 5, 10).DeXuat && !O(b, 11, 23).DeXuat);
            k.Dung("XD AT quá Icp·K: đỏ ở kết luận dòng và tên lộ", O(b, 5, 35).Muc == MucDat.KhongDat && O(b, 5, 35).Chu == "KHÔNG ĐẠT" && O(b, 5, 2).Muc == MucDat.KhongDat && O(b, 5, 34).Chu == "-4", O(b, 5, 34).Chu);
            k.Dung("XD Idm ≤ AT < Itt: cảnh báo", O(b, 6, 35).Muc == MucDat.CanhBao && O(b, 6, 35).Chu == "CẢNH BÁO");
            k.Dung("XD khả năng cắt thiếu: ô Icu đỏ", O(b, 5, 17).Muc == MucDat.KhongDat && O(b, 6, 17).Muc == MucDat.ThongTin);
            k.Dung("XD 5,003 % không đạt, không in 5,00", O(b, 12, 40).Muc == MucDat.KhongDat && O(b, 12, 39).Chu == "5,003", O(b, 12, 39).Chu);
            k.Dung("XD lộ bình thường ĐẠT, không ghi PE vàng", O(b, 4, 35).Muc == MucDat.Dat && O(b, 4, 40).Muc == MucDat.Dat && O(b, 11, 23).Muc == MucDat.CanhBao);
            string g = string.Join("\n", b.GhiChu.ToArray());
            k.Chua("XD ghi chú gom lộ cùng một câu", g, "KHÔNG ĐẠT: AT lớn hơn dòng cho phép của cáp (lộ TTBC, TTDKXF 2).");
            k.Chua("XD ghi chú lộ cảnh báo", g, "CẢNH BÁO: cộng dồn chưa kể đoạn phía trên (lộ EM).");
            foreach (string sba in new string[] { "", "400" })
            {
                List<LoDien> hai = new List<LoDien>(); List<ThamSo> ts = PhienDien.TaoMacDinh(); PhienDien.Tim(ts, "DN_SBA").GiaTri = sba;
                foreach (string den in new string[] { "A", "B" }) { LoDien l = new LoDien(); l["DEN"] = den; l["P"] = "1"; l["L"] = "10"; hai.Add(l); }
                KqDien qh = PhienDien.Tinh(hai, ts, "");
                k.Dung("XD máy biến áp " + (sba == "" ? "chưa biết: từng lộ CẢNH BÁO, dưới bảng một dòng" : "đã biết: không có câu đó"), hai.TrueForAll(delegate(LoDien l) { return l.Kq.CanhBao.Exists(delegate(string s) { return s.Contains("chưa biết công suất máy biến áp"); }) == (sba == ""); })
                    && XuatDien.Bang(qh).GhiChu.Contains("CẢNH BÁO: chưa kiểm khả năng cắt: chưa biết công suất máy biến áp (mọi lộ).") == (sba == ""), string.Join("\n", XuatDien.Bang(qh).GhiChu.ToArray()));
            }
            kq.Lo[2].Kq.IkDau = 60290; kq.Lo[2]["ICU"] = "65"; // MCB chỉ tới 25 kA: Icu 65 đủ số mà không có thiết bị như vậy
            k.Dung("XD MCB ở chỗ 60,29 kA, Icu 65: ô Icu cảnh báo", O(XuatDien.Bang(kq), 6, 17).Muc == MucDat.CanhBao);
            kq.Lo[2]["TB"] = "MCCB"; k.Dung("XD MCCB 65 kA thì thường", O(XuatDien.Bang(kq), 6, 17).Muc == MucDat.ThongTin);
            t.Kq.IkCuoi = 100; t["VT"] = "CUOI";
            k.Dung("XD thiết bị ở cuối dây so với Ik cuối", O(XuatDien.Bang(kq), 5, 17).Muc == MucDat.ThongTin);
        }

        // đo bằng chữ Arial thật: cao chữ hoa Arial = 0,716 em
        static void BeRong(ThuKiem k)
        {
            KqDien kq = Mau();
            kq.Lo[1]["TEN"] = "TRUNG TÂM BÁO CHÁY TỰ ĐỘNG VÀ ĐIỀU KHIỂN XẢ KHÍ TẦNG HẦM"; kq.Lo[1]["CAP"] = "Cu/MICA/XLPE/PVC-FR"; kq.Lo[8].Kq.CongDon = 9;
            BangDn b = XuatDien.Bang(kq);
            List<string> tran = new List<string>(); double tong = 0;
            foreach (double r in b.Rong) tong += r;
            using (Bitmap bm = new Bitmap(4, 4)) using (Graphics g = Graphics.FromImage(bm)) using (Font f = new Font("Arial", 100, GraphicsUnit.Pixel)) using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAlias; sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
                foreach (ODn o in b.O)
                {
                    double cho = -1; for (int c = o.Cot; c < o.Cot + o.SoCot; c++) cho += b.Rong[c]; // hai lề 0,5
                    string[] dong = o.Chu.Split('\n');
                    foreach (string d in dong) if (g.MeasureString(d, f, 100000, sf).Width / 71.6 > cho) tran.Add(d);
                    if (o.TieuDe && dong.Length > o.SoHang) tran.Add("cao: " + o.Chu);
                }
            }
            k.Dung("XD không chữ nào tràn ô (Arial)", tran.Count == 0, string.Join("; ", tran.ToArray()));
            k.Dung("XD tổng bề rộng vừa A1 ở chữ 2,5 mm (≤ 320 cao chữ)", tong <= 320 && tong > 150, tong.ToString("0"));
            Console.WriteLine("      tong be rong = " + tong.ToString("0.0", CultureInfo.InvariantCulture) + " cao chu");
        }

        // bấm lại biểu thức thay số rồi so với kết quả đã in (lệch không quá một đơn vị ở chữ số cuối); trả số bước đã bấm
        internal static int BamLai(ThuKiem k, string ca, SoTinh so)
        {
            int n = 0; List<string> sai = new List<string>();
            foreach (BuocTinh b in so.Buoc)
            {
                k.Dung(ca + " đủ công thức, căn cứ: " + b.Ten, b.CongThuc.Length > 0 && b.CanCu.Length > 0 && b.ThaySo.Length > 0 && b.KetQua.Length > 0);
                double kq = SoVn.DocSoNhap(b.KetQua);
                if (b.ThaySo.IndexOf(';') >= 0) continue;
                string t = b.ThaySo.Replace(" ", "").Replace(".", "").Replace(',', '.').Replace("√3", "1.7320508").Replace('·', '*').Replace('−', '-');
                t = Regex.Replace(t, @"([\d.]+)²", "($1*$1)");
                double can = 1; Match m = Regex.Match(t, @"\*√\((.*)\)\)$|/√\((.*)\)$"); // U20/(√3·√(R² + X²)); P/√(P² + Q²)
                if (m.Success) { can = Math.Sqrt(Tinh(m.Groups[1].Value + m.Groups[2].Value)); t = t.Substring(0, m.Index) + (m.Groups[1].Success ? ")" : ""); }
                double x = Tinh(Regex.Replace(t, @"(?<![\d.])(\d+)(?![\d.])", "$1.0")) / can;
                n++;
                int le = b.KetQua.IndexOf(',') < 0 ? 0 : b.KetQua.Length - b.KetQua.IndexOf(',') - 1;
                if (!(Math.Abs(x - kq) <= Math.Pow(10, -le) * 1.0001)) sai.Add(b.Ten + ": " + b.ThaySo + " = " + x.ToString("R") + ", in " + b.KetQua);
            }
            k.Dung(ca + " bấm lại " + n + " phép thay số ra đúng kết quả", sai.Count == 0, string.Join(" || ", sai.ToArray()));
            return n;
        }
        static double Tinh(string t) { return Convert.ToDouble(new DataTable().Compute(t, ""), CultureInfo.InvariantCulture); }
        static BuocTinh B(SoTinh so, string nhom, string ten) { return so.Buoc.Find(delegate(BuocTinh b) { return b.Nhom.EndsWith(nhom) && b.Ten.StartsWith(ten); }); }

        static void BuocMau(ThuKiem k)
        {
            KqDien kq = Mau(); kq.Lo.RemoveAt(8); // bỏ EM: lộ xấu nhất là EX, qua TĐ-UT
            XuatDien.Buoc(kq.So, kq);
            k.Dung("XD bước: hai nhóm, lộ cấp trước", kq.So.Buoc.Count == 26 && kq.So.Buoc[0].Nhom == "Lộ Tủ điện tổng → TĐ-UT" && kq.So.Buoc[14].Nhom == "Lộ TĐ-UT → EX", kq.So.Buoc.Count.ToString());
            k.Dung("XD bước mẫu có 20 phép bấm lại", BamLai(k, "XD mẫu", kq.So) == 20);
            k.Chu("XD P để trống = tổng các lộ con", B(kq.So, "TĐ-UT", "Công suất").ThaySo, "(0,093 + 0,062 + 0,066 + 0,063 + 0,062 + 0,11 + 0,051)·100/100");
            k.Chu("XD thay số sụt áp", B(kq.So, "TĐ-UT", "Sụt áp trên lộ").ThaySo, "2·2,88068·200/1000·(5,9008·0,8 + 0,1·0,6)");
            k.Chu("XD cộng dồn EX", B(kq.So, "EX", "Sụt áp cộng dồn").KetQua, "3,32");
            k.Chua("XD ghi chú nói lộ nào", string.Join("\n", kq.So.GhiChu.ToArray()), "Bước tính ghi cho lộ TĐ-UT → EX (sụt áp cộng dồn lớn nhất); kèm các lộ cấp điện cho chúng.");
            KqDien q = Mau(); XuatDien.Buoc(q.So, q);
            BuocTinh em = B(q.So, "EM", "Sụt áp cộng dồn");
            k.Dung("XD (a) EX nối tới nguồn, (b) EM chưa nối nhưng cộng dồn 3,86 > 3,32: ghi cả hai", q.So.Buoc.Count == 38 && q.So.Buoc[26].Nhom == "Lộ TĐ-KUT → EM" && em.KyHieu.StartsWith("CHƯA kể") && em.Muc == MucDat.CanhBao, q.So.Buoc.Count.ToString());
            q = Mau(); q.Lo[8].Kq.CongDon = 3; XuatDien.Buoc(q.So, q);
            k.Dung("XD (b) cộng dồn nhỏ hơn (a) thì không ghi", q.So.Buoc.Count == 26);
            q = Mau(); q.Lo.RemoveRange(0, 8); XuatDien.Buoc(q.So, q);
            k.Dung("XD chỉ có lộ chưa nối tới nguồn: vẫn ghi", q.So.Buoc.Count == 12);
            // (c): hai bơm có dòng khởi động, chỉ ghi bơm sụt áp khởi động lớn hơn
            q = Mau(); q.Lo.Add(Bom()); q.Lo.Add(Bom()); q.Lo[10]["DEN"] = "BƠM 2"; q.Lo[10].Kq.DuKd = 4; XuatDien.Buoc(q.So, q);
            k.Dung("XD (c) thêm bơm khởi động nặng nhất", B(q.So, "BƠM", "Sụt áp cộng dồn lúc khởi động") != null && B(q.So, "BƠM 2", "Dòng") == null && q.So.Buoc.Count == 51, q.So.Buoc.Count.ToString());
            k.Chua("XD (c) ghi chú", string.Join("\n", q.So.GhiChu.ToArray()), "; lộ MSB → BƠM (sụt áp lúc khởi động lớn nhất)");
            q = new KqDien(); q.So = So(); q.Lo.Add(Bom()); XuatDien.Buoc(q.So, q);
            k.Dung("XD (c) trùng (a): ghi một lần", q.So.Buoc.Count == 13, q.So.Buoc.Count.ToString());
            KqDien r = new KqDien(); r.So = So(); XuatDien.Buoc(r.So, r);
            k.Dung("XD bảng trống: không bước, không lỗi", r.So.Buoc.Count == 0 && XuatDien.Bang(r).SoHang == 4);
        }

        static void BuocNganMach(ThuKiem k)
        {
            // 2500 kVA, uk 6 %: U20 = 399 V; Xba = 0,06·399²/2,5e6 = 0,0038208 Ω; Ik = 60 291 A. TĐ-UT: R = 2·4,61·0,2 = 1,844; X = 0,04382 ⇒ 230,36/1,84452 = 124,89 A
            // EX: R = 1,844 + 24,2·0,25 = 7,894; X = 0,09382 ⇒ 29,18 A. IkMin: 176/(0,027·100) = 65,19; 176/(0,027·433,33) = 15,04 A
            KqDien kq = Mau(); kq.Lo.RemoveAt(8); kq.SBa = 2500; kq.Uk = 6; kq.IkNguon = 60291.3;
            KqLo a = kq.Lo[0].Kq, e = kq.Lo[7].Kq;
            a.IkDau = kq.IkNguon; a.IkCuoi = e.IkDau = 124.89; e.IkCuoi = 29.18; a.IkMin = 65.185; e.IkMin = 15.043; a.NguongTu = 160; e.NguongTu = 100;
            kq.Lo[0]["VT"] = "CUOI";
            XuatDien.Buoc(kq.So, kq);
            k.Dung("XD ngắn mạch: 3 bước nguồn, thêm 6 bước mỗi lộ", kq.So.Buoc.Count == 41, kq.So.Buoc.Count.ToString());
            BamLai(k, "XD ngắn mạch", kq.So);
            k.Chu("XD Ik nguồn", kq.So.Buoc[2].KetQua, "60.291");
            k.Chua("XD thiết bị ở cuối dây xét Ik trong tủ nhận", B(kq.So, "TĐ-UT", "Khả năng cắt").KyHieu, "cuối lộ (TĐ-UT), kA");
            k.Chu("XD 6 kA với 0,12 kA", B(kq.So, "TĐ-UT", "Khả năng cắt").ThaySo + " " + B(kq.So, "TĐ-UT", "Khả năng cắt").KetQua, "Icu = 6; Ik = 0,12 ĐẠT");
            k.Chu("XD Σ L/S của EX", B(kq.So, "EX", "Tổng chiều dài").ThaySo, "200/4 + 200/4 + 250/1,5 + 250/1,5");
            k.Dung("XD Ik nhỏ nhất dưới ngưỡng: cảnh báo", B(kq.So, "EX", "Dòng ngắn mạch nhỏ nhất").Muc == MucDat.CanhBao);
        }

        static void BuocDongCo(ThuKiem k)
        {
            // Bơm 3 pha 37 kW, cosφ 0,85, η 0,9, 60 m, 25 mm²: Idm 73,48 A; ΔU = √3·73,48·0,06·(1,4720·0,85 + 0,08·0,5268) = 6,36 V... cộng dồn 1,674 %; Ikđ = 6·Idm ⇒ 4,831 %
            KqDien kq = new KqDien(); kq.So = So();
            LoDien l = Bom();
            kq.Lo.Add(l); kq.SBa = 1000; kq.Uk = 5; kq.IkNguon = 28940; l.Kq.IkDau = kq.IkNguon;
            double r25 = BangDien.R20(25);
            // S = 1000 kVA, uk 5 %: Xba = 0,05·399²/1e6 = 0,0079601; R = r25·0,06; X = Xba + 0,0048
            l.Kq.IkCuoi = 399 / Math.Sqrt(3) / Math.Sqrt(Math.Pow(r25 * 0.06, 2) + Math.Pow(0.05 * 399 * 399 / 1e6 + 0.0048, 2));
            l.Kq.IkMin = 0.8 * 380 / (1.5 * 0.018 * 2 * 60 / 25); l.Kq.NguongTu = 1200;
            XuatDien.Buoc(kq.So, kq);
            BamLai(k, "XD bơm", kq.So);
            k.Chu("XD bơm khởi động", B(kq.So, "BƠM", "Sụt áp cộng dồn lúc khởi động").KetQua, "4,83");
            k.Chua("XD bơm: công thức 3 pha có η", B(kq.So, "BƠM", "Dòng điện định mức").CongThuc, "√3·U·cosφ·η");
            k.Chu("XD bơm không trung tính: 3Φ3W", O(XuatDien.Bang(kq), 4, 3).Chu + " " + O(XuatDien.Bang(kq), 4, 22).Chu, "3Φ3W —");
            // Ba cáp song song dưới một tủ, lộ con cáp đơn: r, x chia n; Σ L/S của chính lộ chia kpar = 4·2/3, của lộ sau chia 3
            KqDien q = new KqDien(); q.So = So();
            LoDien c = Lo("TU=MSB;DEN=TĐ-B;P=160;ETA=0,93;COS=0,85;L=100;S=70;SOI=3;N=70", "PHA=3;KC=100;TB=MCCB;CUC=3;AF=400;AT=400;ICU=65;LOI=4C;PE=35;CAP=CXV-FR;CACH=B2;VT=DAU", 380, 160, 0.85, 0.93, BangDien.R20(70), 0.08, 194, 0, true);
            c.Kq.IkMin = 0.8 * 220 / (0.027 * (200.0 / 70 / (8.0 / 3))); c.Kq.NguongTu = 4800;
            q.Lo.Add(c); XuatDien.Buoc(q.So, q);
            BamLai(k, "XD ba cáp", q.So);
            k.Chu("XD ba cáp: Icp·n·K", B(q.So, "TĐ-B", "Dòng cho phép").ThaySo + " = " + B(q.So, "TĐ-B", "Dòng cho phép").KetQua, "194·3·0,7098 = 413,10");
            k.Chua("XD ba cáp: tên cáp", B(q.So, "TĐ-B", "Dòng cho phép").Ten, "3 × CXV-FR 4C×70");
        }

        static void BuocNPe(ThuKiem k)
        {
            KqDien kq = Mau(); XuatDien.Buoc(kq.So, kq);
            BuocTinh b = B(kq.So, "TĐ-UT", "Chọn dây trung tính");
            k.Chu("XD N 1 pha", b.CongThuc + "|" + b.ThaySo + "|" + b.KetQua + "|" + b.CanCu, "N ≥ S|N = 4; S = 4|4 mm², ĐẠT|QCVN 12:2014/BXD 2.1.5.2 a");
            b = B(kq.So, "EX", "Chọn dây PE");
            k.Dung("XD bản vẽ không ghi PE: cảnh báo", b.KetQua == "chưa có dây PE, CẢNH BÁO" && b.Muc == MucDat.CanhBao, b.KetQua);
            // tủ 3 pha S 70: người gõ N 35, PE 35; con: bơm 37 kW (0,85; η 0,9), quạt 5 kW (0,95), bơm dự phòng không cộng
            // P = 37/0,9 + 5 = 46,111; Q = 41,111·0,61974 + 5·0,32868 = 27,122; cosφ = 46,111/√(46,111² + 27,122²) = 0,8620
            const string M3 = "PHA=3;KC=100;TB=MCCB;CUC=3;AF=100;AT=100;ICU=65;SOI=1;CAP=CXV-FR;CACH=E;VT=DAU;";
            KqDien q = new KqDien(); q.So = So();
            double p = 37 / 0.9 + 5;
            LoDien t = Lo("TU=MSB;DEN=TĐ-B;L=30;S=70;N=35;PE=35", M3 + "LOAI=TU;LOI=4C;P=" + SoVn.VietGon(p, 3), 380, p, 0.861959, 1, 0.268, 0.08, 246, 0, true);
            LoDien c = Bom(), d = Bom(), e = Lo("TU=TĐ-B;DEN=QUẠT;P=5;COS=0,95;L=20", M3 + "LOAI=DONG_CO;LOI=3C;S=2,5;N=0;PE=2,5", 380, 5, 0.95, 1, 7.41, 0.1, 32, t.Kq.CongDon, true);
            c["TU"] = d["TU"] = "TĐ-B"; d["DEN"] = "BƠM DỰ PHÒNG"; d.Kq.DuPhong = d.Kq.KhongCong = true;
            d.Kq.DuKd = d.Kq.CongDon = double.NaN;
            // khởi động: bơm chịu 6·Idm, tủ chịu thêm 5·Idm ngoài sụt áp thường
            c.Kq.CongDon = t.Kq.CongDon + c.Kq.DuPt;
            c.Kq.DuKd = t.Kq.CongDon + (TinhDien.SutAp(6 * c.Kq.Idm, 60, c.Kq.R, 0.08, 0.35, true) + TinhDien.SutAp(5 * c.Kq.Idm, 30, t.Kq.R, 0.08, 0.35, true)) / 3.8;
            t.Kq.CanhBao.Add("trung tính nhỏ hơn dây pha: chỉ được khi tải cân bằng"); t.Kq.KhongDat.Add("dây PE nhỏ hơn quy định");
            foreach (LoDien x in new LoDien[] { t, c, d, e }) q.Lo.Add(x);
            XuatDien.Buoc(q.So, q);
            BamLai(k, "XD tủ gộp", q.So);
            k.Chu("XD P tủ không cộng bơm dự phòng", B(q.So, "TĐ-B", "Công suất tính toán").ThaySo, "(37/0,9 + 5)·100/100");
            k.Chu("XD cosφ gộp", B(q.So, "TĐ-B", "Hệ số công suất").KetQua, "0,862");
            b = B(q.So, "TĐ-B", "Chọn dây trung tính");
            k.Chu("XD N nhỏ hơn dây pha", b.CongThuc + "|" + b.ThaySo + "|" + b.KetQua + "|" + b.CanCu, "N ≥ 0,5·S và N ≥ 16|N = 35; 0,5·S = 35|35 mm², CẢNH BÁO|QCVN 12:2014/BXD 2.1.5.2 c");
            b = B(q.So, "TĐ-B", "Chọn dây PE");
            k.Dung("XD PE theo Bảng 2", b.CongThuc == "PE ≥ 0,5·S" && b.ThaySo == "PE = 35; 0,5·S = 35" && b.Muc == MucDat.KhongDat, b.CongThuc + "|" + b.ThaySo);
            b = B(q.So, "BƠM", "Chọn dây trung tính");
            k.Dung("XD khởi động kể cả lộ phía trên", B(q.So, "BƠM", "Sụt áp cộng dồn lúc khởi động").ThaySo.Split('√').Length == 3);
            k.Dung("XD động cơ không có dây trung tính", b.CongThuc == "N = 0" && b.KetQua == "không có, ĐẠT", b.KetQua);
        }

        static void CachXep(ThuKiem k)
        {
            KqDien kq = Mau();
            kq.So.GhiChu.Add("Chưa kiểm năng lượng nhiệt cho qua (2.6.5.4 b, c), cần số I²t của nhà chế tạo.");
            kq.Lo[1]["CACH"] = "D"; kq.Lo[1].Kq.Nhom = "";
            BangDn b = XuatDien.Bang(kq); XuatDien.Buoc(kq.So, kq);
            k.Chu("XD cách lắp kèm cách xếp; chôn đất chỉ có D", O(b, 4, 25).Chu + "|" + O(b, 5, 25).Chu, "B2 / THANG|D");
            k.Chua("XD bước K5 nói cách xếp", B(kq.So, "TĐ-UT", "Hệ số hiệu chỉnh").KyHieu, "cáp xếp THANG (một lớp trên thang cáp)");
            k.Chua("XD ghi chú bảng giải nghĩa cách xếp", string.Join("\n", b.GhiChu.ToArray()), "tra K5: THANG (một lớp trên thang cáp).");
            k.Dung("XD câu năng lượng nhiệt lấy từ So.GhiChu, có một lần ở mỗi nơi", b.GhiChu.FindAll(CoNhiet).Count == 1 && kq.So.GhiChu.FindAll(CoNhiet).Count == 1);
        }
        static bool CoNhiet(string g) { return g.Contains("năng lượng nhiệt"); }

        static void BangThuyetMinh(ThuKiem k)
        {
            KqDien kq = Mau(); XuatDien.Buoc(kq.So, kq);
            List<BangKq> b = kq.So.Bang;
            k.Dung("XD hai bảng, mỗi bảng ≤ 14 cột", b.Count == 2 && b[0].Cot.Length <= 14 && b[1].Cot.Length <= 14);
            foreach (BangKq x in b) k.Dung("XD bảng " + x.Ten + ": 9 hàng đủ ô", x.Hang.Count == 9 && x.Hang.TrueForAll(delegate(string[] h) { return h.Length == x.Cot.Length; }));
            k.Chu("XD bảng 1 TĐ-UT", string.Join("|", b[0].Hang[0]), "Tủ điện tổng → TĐ-UT|0,507|2,88|3,46|MCB 2P 32/16 A|6|CXV-FR 2C×4|4 / 4|B2 / THANG|40|0,710|28|12|ĐẠT");
            k.Chu("XD bảng 2 EM", string.Join("|", b[1].Hang[8]), "TĐ-KUT → EM|250|15,488|0,1|8,49|3,86|3,86|—|—|—|—|CẢNH BÁO|CẢNH BÁO");
            k.Dung("XD bảng 2 màu theo cả lộ", b[1].MucHang[7] == MucDat.CanhBao && b[1].MucHang[0] == MucDat.Dat);
        }
    }
}
