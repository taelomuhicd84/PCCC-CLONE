// Phép tính 13 hút khói — phiên làm việc: vùng, ô nhập, tuyến của lần đọc bản vẽ gần nhất; tính, ghi thuyết minh và Excel. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class PhienHutKhoi
    {
        public const string DU_LIEU = "hut_khoi.json", HE_SO = "hut_khoi_he_so.json", TRI_THUC = "13_HUT_KHOI.md";
        const string LUU_Y = "Lưu ý: ";
        const double LECH = 0.05;                                       // quy ước: tâm và diện tích lệch dưới 5 % là vẫn vùng cũ
        const int EI_30 = 0, EI_45 = 1, EI_60 = 2;                                 // mục của ô Giới hạn chịu lửa
        public static List<ThamSo> Ts = new List<ThamSo>();             // ô chung của hệ
        public static readonly List<VungHk> Vung = new List<VungHk>();
        public static ThoHk Tho;                                        // lần đọc bản vẽ gần nhất; null = chưa có tuyến
        public static double[] Goc;                                     // gốc cục bộ, m WCS; null = chưa đặt
        public static string BanVe = "", DauBanVe = "", ThuMucKq;
        public static string HeVung = "";                               // tên hệ lúc quét vùng: phiên chỉ giữ vùng, số gõ của một hệ
        public static readonly List<string> LuuY = new List<string>();  // việc plugin tự làm ở lần quét, lần đề xuất gần nhất

        /// Ảnh chụp trọn một hệ của lượt tự động; phiên vẫn chỉ mở một hệ.
        class HeLuu { public string Ten, HeVung; public List<ThamSo> Ts; public List<VungHk> Vung; public ThoHk Tho; public double[] Goc; }
        static readonly List<HeLuu> dsHe = new List<HeLuu>();

        public static List<ThamSo> DamBaoThamSo() { if (Ts.Count == 0) Ts = ThamSoHk.TaoMacDinh(); return Ts; }

        /// Ô từng vùng rồi ô chung, bỏ ô không dùng.
        public static List<ThamSo> DsHien()
        {
            DamBaoThamSo();
            List<ThamSo> d = new List<ThamSo>();
            bool gara = false;
            for (int i = 0; i < Vung.Count; i++)
            {
                VungHk v = Vung[i];
                string so = "Vùng " + (i + 1), ten = v.Ten();
                gara |= PhanLoaiHk.Nhom(ten) == NhomHk.Gara;
                foreach (ThamSo t in v.Ts)
                {
                    t.Nhom = ten == so ? so : so + " · " + ten;
                    bool cuaPhong = t.Ma == "HK_VY" || t.Ma == "HK_VSPK" || t.Ma == "HK_VAM", cuaHanhLang = t.Ma == "HK_VB" || t.Ma == "HK_VH" || t.Ma == "HK_VKD";
                    if (t.Ma == "HK_VHUT" || (v.HanhLang() ? cuaPhong : cuaHanhLang)) continue;    // HK_VHUT: chỉ lệnh tự động đọc
                    if (t.Ma == "HK_VKD" && Hk.Chon(v.Ts, "HK_VLOAI") != Hk.LOAI_CONG_CONG) continue;
                    d.Add(t);
                }
            }
            ThamSo ei = Hk.Tim(Ts, "HK_EI");
            ei.GiaTriMacDinh = ei.LuaChon[gara ? EI_60 : EI_30];
            if (ei.Nguon != NguonSo.Nhap) ei.GiaTri = ei.GiaTriMacDinh;
            d.AddRange(Ts.FindAll(delegate(ThamSo t) { return t.Ma != "HK_GOP" || Vung.Count > 1; }));
            return d;
        }

        public const string CAU_EI_XA = "Ống xả đứng trong khoang cháy: EI 45, gara EI 60 (D.9 b). Nằm trong giếng ngăn cháy có giới hạn chịu lửa tương đương thì không yêu cầu (chú thích 1).";
        /// Giới hạn chịu lửa của ống xả đứng. Máy không biết ống có nằm trong giếng ngăn cháy không ⇒ lấy mức cao; người dùng đã chọn thì theo họ.
        public static string EiXa(List<ThamSo> ts)
        {
            ThamSo ei = Hk.Tim(ts, "HK_EI");
            return ei != null && ei.Nguon != NguonSo.Nhap && Hk.Chon(ts, "HK_EI") < EI_45 ? ei.LuaChon[EI_45] : Hk.Chu(ts, "HK_EI");
        }

        /// Ô Tên hệ; trống ⇒ "HK-01".
        public static string TenHe() { string t = Hk.Chu(DamBaoThamSo(), "HK_TEN"); return t.Length > 0 ? t : "HK-01"; }

        /// Số liệu đang giữ quét từ bản vẽ khác (số gõ tay chưa quét lần nào thì dùng được cho mọi bản vẽ).
        public static bool KhacBanVe(string banVe) { return BanVe.Length > 0 && !string.Equals(BanVe, banVe ?? "", StringComparison.OrdinalIgnoreCase); }

        /// moi có Bien, Lo, A, Ts; vùng trùng chỗ vùng cũ giữ số đã gõ. goc null = giữ gốc cũ. Bản vẽ khác ⇒ bỏ hết số liệu cũ, có báo.
        public static void DatVung(string banVe, List<VungHk> moi, double[] goc)
        {
            moi = new List<VungHk>(moi);                                // người gọi có thể đưa chính danh sách Vung
            LuuY.Clear();
            if (KhacBanVe(banVe))
            {
                if (CoSoGo()) LuuY.Add("Đã bỏ số liệu gõ tay của " + Path.GetFileName(BanVe) + ": bản vẽ này là hệ khác.");
                Vung.Clear(); Ts = new List<ThamSo>(); Tho = null; Goc = null; HeVung = ""; dsHe.Clear();
            }
            double dx = 0, dy = 0;
            if (goc != null)
            {
                if (Goc != null) { dx = Goc[0] - goc[0]; dy = Goc[1] - goc[1]; }
                if (dx != 0 || dy != 0) Tho = null;                     // tuyến đang giữ tính theo gốc cũ
                Goc = goc;
            }
            List<VungHk> cu = new List<VungHk>(Vung);
            foreach (VungHk v in moi)
            {
                VungHk c = cu.Find(delegate(VungHk x) { return TrungCho(x, v, dx, dy); });
                if (c == null) continue;
                cu.Remove(c);
                foreach (ThamSo t in c.Ts)
                    if (t.Nguon == NguonSo.Nhap) { ThamSo n = Hk.Tim(v.Ts, t.Ma); n.GiaTri = t.GiaTri; n.Nguon = NguonSo.Nhap; }
            }
            foreach (VungHk c in cu) if (CoNhap(c.Ts)) LuuY.Add("Bỏ số đã gõ của vùng " + c.Ten() + ": lần quét này không có vùng đó.");
            Vung.Clear(); Vung.AddRange(moi);
            BanVe = banVe ?? "";
            string he = TenHe();
            List<ThamSo> go = Ts.FindAll(delegate(ThamSo t) { return t.Nguon == NguonSo.Nhap && t.Ma != "HK_TEN"; });
            if (HeVung.Length > 0 && HeVung != he && go.Count > 0)
                LuuY.Add("Số đã gõ khi làm hệ " + HeVung + " vẫn dùng cho " + he + ", xem lại: " + string.Join(", ", go.ConvertAll(delegate(ThamSo t) { return t.Ten; }).ToArray()) + ".");
            HeVung = Vung.Count > 0 ? he : "";
        }

        /// Đổi tên hệ mà chưa quét lại: vùng đang giữ là của hệ kia, tính ra số sai. "" = đúng hệ.
        public static string HeKhac()
        {
            string he = TenHe();
            return Vung.Count == 0 || HeVung.Length == 0 || HeVung == he ? "" : "vùng và số liệu đang giữ là của hệ " + HeVung + ", bấm Quét mặt bằng để lấy vùng của hệ " + he;
        }

        /// Tuyến đọc dưới tên khác với hệ của vùng (gõ Tên hệ khác, bấm nút 2, 3, 4, rồi quay lại): ghép hai thứ là ra cột áp sai.
        static bool TuyenHeKhac() { return Vung.Count > 0 && Tho != null && Tho.He != "" && Tho.He != HeVung; }

        // ---- nhiều hệ của lượt tự động ----

        /// Chụp hệ đang mở theo Tên hệ; lưu lại hệ cũ thì thay tại chỗ.
        public static void LuuHe()
        {
            HeLuu h = new HeLuu { Ten = TenHe(), HeVung = HeVung, Ts = ChepO(Ts, ThamSoHk.TaoMacDinh()), Vung = Vung.ConvertAll<VungHk>(Chep), Tho = Chep(Tho), Goc = Goc };
            int i = dsHe.FindIndex(delegate(HeLuu x) { return x.Ten == h.Ten; });
            if (i < 0) dsHe.Add(h); else dsHe[i] = h;
        }

        /// Mở hệ đã lưu: số gõ, vùng, tuyến về đúng lúc lưu. Số của hệ đang mở mà chưa LuuHe thì mất. Không có hệ đó ⇒ false, phiên giữ nguyên.
        public static bool MoHe(string ten)
        {
            HeLuu h = dsHe.Find(delegate(HeLuu x) { return x.Ten == ten; });
            if (h == null) return false;
            Ts = ChepO(h.Ts, ThamSoHk.TaoMacDinh());
            Vung.Clear(); Vung.AddRange(h.Vung.ConvertAll<VungHk>(Chep));
            HeVung = h.HeVung; Tho = Chep(h.Tho); Goc = h.Goc;
            LuuY.Clear();
            return true;
        }

        /// Tên các hệ đã lưu, theo thứ tự lưu.
        public static List<string> DsHe() { return dsHe.ConvertAll(delegate(HeLuu h) { return h.Ten; }); }

        /// Chụp cả phiên trước lượt tự động; gọi hàm trả về là phiên về đúng lúc chụp. Lượt tự động chỉ thay danh sách, không sửa ô, vùng, tuyến cũ nên giữ tham chiếu là đủ.
        public static Action Chup()
        {
            List<ThamSo> ts = Ts; List<VungHk> vung = new List<VungHk>(Vung); ThoHk tho = Tho; double[] goc = Goc;
            string banVe = BanVe, dau = DauBanVe, thuMuc = ThuMucKq, heVung = HeVung;
            List<string> luuY = new List<string>(LuuY); List<HeLuu> he = new List<HeLuu>(dsHe);
            return delegate
            {
                Ts = ts; Vung.Clear(); Vung.AddRange(vung); Tho = tho; Goc = goc;
                BanVe = banVe; DauBanVe = dau; ThuMucKq = thuMuc; HeVung = heVung;
                LuuY.Clear(); LuuY.AddRange(luuY); dsHe.Clear(); dsHe.AddRange(he);
            };
        }

        /// Phiên, kể cả các hệ đã lưu, có số người dùng gõ. Tên hệ không kể: lượt tự động tự đặt.
        public static bool CoSoGo()
        {
            Func<List<ThamSo>, List<VungHk>, bool> co = delegate(List<ThamSo> ts, List<VungHk> vung) { return CoNhap(ts) || vung.Exists(delegate(VungHk v) { return CoNhap(v.Ts); }); };
            return co(Ts, Vung) || dsHe.Exists(delegate(HeLuu h) { return co(h.Ts, h.Vung); });
        }

        /// Chép trị số sang bộ ô mới dựng: phép kiểm riêng của ô (Kiem) gắn với chính ô đó nên không chép ô nguyên khối được.
        internal static List<ThamSo> ChepO(List<ThamSo> tu, List<ThamSo> moi)
        {
            foreach (ThamSo t in tu)
            {
                ThamSo n = Hk.Tim(moi, t.Ma);
                n.GiaTri = t.GiaTri; n.GiaTriMacDinh = t.GiaTriMacDinh; n.Nguon = t.Nguon; n.NguonTrong = t.NguonTrong; n.Nhom = t.Nhom; n.CanCu = t.CanCu; n.GhiChu = t.GhiChu;
            }
            return moi;
        }
        static VungHk Chep(VungHk v)
        {
            return new VungHk { Bien = new List<double[]>(v.Bien), Lo = v.Lo.ConvertAll(delegate(List<double[]> l) { return new List<double[]>(l); }), A = v.A, Ts = ChepO(v.Ts, ThamSoHk.TaoVung(v.Ten(), v.A)), Q = v.Q, SoBe = v.SoBe, SoMieng = v.SoMieng };
        }
        static ThoHk Chep(ThoHk t)
        {
            if (t == null) return null;
            return new ThoHk
            {
                Quat = t.Quat == null ? null : (double[])t.Quat.Clone(), Truc = t.Truc, He = t.He, OngDung = t.OngDung, Ve = t.Ve, CoVe = t.CoVe,
                Ong = t.Ong.ConvertAll(delegate(List<double[]> o) { return o.ConvertAll(delegate(double[] p) { return (double[])p.Clone(); }); }),
                Mieng = t.Mieng.ConvertAll(delegate(MiengHk m) { return new MiengHk { X = m.X, Y = m.Y, Rong = m.Rong, Cao = m.Cao, Vung = m.Vung }; }),
                Nhan = t.Nhan.ConvertAll(delegate(NhanHk m) { return new NhanHk { X = m.X, Y = m.Y, Goc = m.Goc, Rong = m.Rong, Cao = m.Cao }; })
            };
        }

        /// Lưu ý của máy và của tuyến, mỗi câu một lần: bảng tổng hợp, thuyết minh, Excel cùng một danh sách.
        static List<string> GomLuuY(KqHk kq) { return LuuY.Concat(kq.Tuyen == null ? new List<string>() : kq.Tuyen.LuuY).Select(s => Cau(s)).Distinct().ToList(); }

        /// Dòng của hệ đang mở trong bảng tổng hợp; Html, Xlsx do nơi ghi file điền. H là cột áp CẦN; Co là cỡ ống ở quạt.
        public static TomTatHe TomTat(KqHk kq)
        {
            TomTatHe t = new TomTatHe { Ten = TrinhBayHk.TenHe(kq), SoVung = kq.Vung.Count, Q = kq.QQuat, H = kq.HCan, Kw = kq.Kw };
            if (kq.Dong != null) { t.SoMieng = kq.Tuyen.Mieng.Count; t.Co = Hk.VietCo(kq.Tuyen.Nut[0].Rong, kq.Tuyen.Nut[0].Cao); }
            t.KetLuan = double.IsNaN(kq.HCan) ? "CHƯA TÍNH ĐƯỢC CỘT ÁP" : TrinhBayHk.KetLuan(kq);
            List<string> cau = new List<string>(kq.Loi);
            if (kq.Tuyen != null) foreach (LoiHk l in kq.Tuyen.Loi) cau.Add(l.Chu);
            foreach (PhepKiem k in kq.So.Kiem) if (k.Muc == MucDat.CanhBao || k.Muc == MucDat.KhongDat) cau.Add(k.Ten + ": " + k.GiaTri + ", yêu cầu " + k.DieuKien + (k.GhiChu.Length > 0 ? ". " + k.GhiChu : ""));
            cau.AddRange(GomLuuY(kq));
            foreach (string s in cau) { string c = Cau(s); if (!t.CanhBao.Contains(c)) t.CanhBao.Add(c); }
            return t;
        }

        static bool CoNhap(List<ThamSo> ds) { return ds.Exists(delegate(ThamSo t) { return t.Nguon == NguonSo.Nhap && t.Ma != "HK_TEN"; }); }

        /// So đường bao, không kể lỗ: thêm lõi thang vào vùng cũ vẫn là vùng đó.
        static bool TrungCho(VungHk a, VungHk b, double dx, double dy)
        {
            double xa, ya, xb, yb, sa = TamVung(a.Bien, out xa, out ya), sb = TamVung(b.Bien, out xb, out yb);
            double hx = xa + dx - xb, hy = ya + dy - yb;
            return Math.Abs(sa - sb) <= LECH * sa && Math.Sqrt(hx * hx + hy * hy) <= LECH * Math.Sqrt(sa);
        }

        static double TamVung(List<double[]> p, out double x, out double y)
        {
            double s = 0; x = y = 0;
            for (int i = 0; i < p.Count; i++)
            {
                double[] a = p[i], b = p[(i + 1) % p.Count];
                double ax = a[0] - p[0][0], ay = a[1] - p[0][1], bx = b[0] - p[0][0], by = b[1] - p[0][1], c = ax * by - bx * ay;
                s += c; x += (ax + bx) * c; y += (ay + by) * c;
            }
            x = p[0][0] + x / (3 * s); y = p[0][1] + y / (3 * s);
            return Math.Abs(s) / 2;
        }

        /// Kiểm mọi ô đang hiện rồi tính lưu lượng.
        static KqHk TinhQ()
        {
            KqHk kq = new KqHk();
            kq.Vung.AddRange(Vung);
            kq.So.DsThamSo = DsHien();
            kq.Ts = Ts;
            kq.So.BanVe = BanVe; kq.So.CheDo = BanVe.Length > 0 ? "Theo bản vẽ" : "Nhập tay";
            foreach (ThamSo t in kq.So.DsThamSo)
            {
                string loi = t.NgoaiMien(), dau = !Ts.Contains(t) ? t.Nhom + ": " : "";
                if (loi.Length > 0) kq.Loi.Add(dau + loi + ".");
                else if (t.Nguon == NguonSo.Thieu) kq.Loi.Add(dau + "thiếu " + t.Ten + (t.DonVi.Length > 0 ? " (" + t.DonVi + ")" : "") + ": gõ vào ô này ở thẻ Số liệu. " + t.GhiChu + ".");
            }
            if (kq.Loi.Count == 0) LuuLuongHk.Tinh(kq);
            return kq;
        }

        /// Tính Q, gọi DeXuatHk.Tao, đặt cỡ miệng, ghi vào Tho; null khi có loi (LuuY cũng nêu, để trang hiện lại sau lệnh).
        public static ThoHk DeXuat(List<string> loi)
        {
            KqHk kq = TinhQ();
            List<string> l = new List<string>(kq.Loi), y = new List<string>();
            if (l.Count == 0 && Vung.Count == 0) l.Add("chưa có vùng hút khói: bấm Quét mặt bằng, chọn vùng rồi mới đề xuất tuyến");
            if (l.Count == 0 && (Tho == null || Tho.Quat == null)) l.Add("chưa có quạt: bấm Quét mặt bằng, chọn xong vùng thì bấm điểm đặt quạt");
            ThoHk t = null;
            int rong, cao;
            if (l.Count == 0)
            {
                CotApHk.ChonDet(kq.QQuat, Hk.So(Ts, "HK_V"), CotApHk.CaoDet(kq.QQuat, Hk.So(Ts, "HK_V"), CotApHk.CaoMax(Ts, kq.QQuat, Vung)), 0, 0, out rong, out cao);
                t = DeXuatHk.Tao(Vung, Tho.Quat, rong / 1000.0, l, y);
                if (t != null) t.Truc = Tho.Truc;
            }
            LuuY.Clear();
            if (t == null)
            {
                loi.AddRange(l.ConvertAll<string>(Cau));
                foreach (string s in l) LuuY.Add("Chưa đề xuất được tuyến: " + s.TrimEnd('.') + ".");
                return null;
            }
            LuuY.AddRange(y.ConvertAll<string>(Cau));
            foreach (MiengHk m in t.Mieng)
            {
                if (!Hk.DocCo(Hk.Chu(Ts, "HK_MIENG"), out rong, out cao))
                {
                    int so = t.Mieng.FindAll(delegate(MiengHk x) { return x.Vung == m.Vung; }).Count;
                    CotApHk.ChonCo(Vung[m.Vung].Q * kq.QQuat / kq.QKhoi() / so, Hk.So(Ts, "HK_VM"), (int)Hk.So(Ts, "HK_CAO"), 0, 0, out rong, out cao);
                }
                m.Rong = rong; m.Cao = cao;
            }
            return Tho = t;
        }

        /// Câu của lõi hình học viết thường, không chấm: thành câu đủ.
        public static string Cau(string s) { return s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1).TrimEnd('.') + "."; }

        internal const string CUA_RA = "ra thang hoặc ra ngoài";

        /// Giữa câu báo "Đã chuyển N đối tượng từ hệ này sang hệ kia"; LocLuuY nhận lại câu theo đoạn này.
        internal static string CauChuyen(string tu) { return " đối tượng từ hệ " + tu + " sang "; }

        /// Ô người dùng đã gõ: câu "máy ước", "máy đo", "miệng đã gõ" của ô đó thành câu sai, không để vào hồ sơ.
        public static void LocLuuY()
        {
            if (TuyenHeKhac() && HeKhac() == "") LuuY.RemoveAll(s => !s.Contains(CauChuyen(HeVung))); // câu của lệnh chạy dưới tên hệ kia; trừ câu báo hệ này vừa mất nét, miệng
            LuuY.RemoveAll(s => s.Contains(" miệng đã gõ") && !Vung.Exists(v => s.Contains(" hơn " + (int)Hk.So(v.Ts, "HK_VN") + " miệng đã gõ")));
            LuuY.RemoveAll(s => s.StartsWith(ThamSoHk.CAU_UOC, StringComparison.Ordinal) && Hk.Tim(Ts, "HK_LX").Nguon == NguonSo.Nhap || s == ThamSoHk.CAU_LOUVER && Hk.Tim(Ts, "HK_DPL").Nguon == NguonSo.Nhap
                || s.Contains(CUA_RA) && Vung.Exists(v => Hk.Tim(v.Ts, "HK_VB").Nguon == NguonSo.Nhap && (s.StartsWith(v.Ten() + ": ", StringComparison.Ordinal)
                    || s.StartsWith(Hk.Tim(v.Ts, "HK_VTEN").GiaTriMacDinh + ": ", StringComparison.Ordinal)))); // tên lúc máy viết câu: người dùng có thể đã sửa ô Tên vùng
        }

        public static KqHk Tinh()
        {
            KqHk kq = TinhQ();
            LocLuuY();
            if (kq.Loi.Count == 0 && TuyenHeKhac())
                kq.Loi.Add(Cau(HeKhac() != "" ? HeKhac() : Tho.Ong.Count > 0 ? "tuyến đang giữ là của hệ " + Tho.He + ", bấm Quét lại tuyến rồi Enter để đọc tuyến của " + HeVung
                    : "chưa đọc lại tuyến của " + HeVung + ", bấm Quét lại tuyến rồi Enter; chưa vẽ tuyến thì bấm Đề xuất tuyến"));
            if (kq.Loi.Count == 0 && HeKhac().Length > 0)
                kq.So.ThemKiem("Vùng của hệ đang mở", "vùng quét cho hệ " + TenHe(), "đang giữ vùng của hệ " + HeVung, false, true, "quy ước plugin").GhiChu = "Bấm Quét mặt bằng để lấy vùng của hệ " + TenHe() + ".";
            if (kq.Loi.Count == 0 && Tho != null && Tho.Ong.Count > 0)
            {
                kq.Tuyen = DungTuyenHk.Dung(Tho, Vung);
                if (kq.Tuyen.Loi.Count == 0) CotApHk.Tinh(kq);
                string co = kq.Dong == null || Tho.CoVe == "" ? Tho.CoVe : Hk.VietCo(kq.Tuyen.Nut[0].Rong, kq.Tuyen.Nut[0].Cao);
                kq.OngDung = Tho.OngDung && co == Tho.CoVe;             // cỡ khác lần vẽ thì ống lọt mảng tường hay phải quay đứng: chưa biết
                if (co == Tho.CoVe) kq.Ve = Tho.Ve;
                if (co != Tho.CoVe) kq.Tuyen.LuuY.Add("cỡ ống ở quạt đã đổi từ " + Tho.CoVe + " thành " + co + ", hình và câu về chỗ ống xuyên tường còn theo cỡ cũ: bấm Vẽ kết quả rồi mới ghi Thuyết minh, Excel");
            }
            if (!double.IsNaN(kq.QQuat)) TrinhBayHk.Dien(kq);
            return kq;
        }

        /// Một dòng JSON cho bộ thử và cho AI đọc dòng lệnh; trị chưa có là null.
        public static string KqJson(KqHk kq)
        {
            List<string> loi = new List<string>(kq.Loi), co = new List<string>();
            if (kq.Tuyen != null) foreach (LoiHk l in kq.Tuyen.Loi) loi.Add(l.Chu);
            if (kq.Dong != null)
            {
                List<NutHk> n = kq.Tuyen.Nut.GetRange(1, kq.Tuyen.Nut.Count - 1);   // bỏ ống xả
                n.Sort(delegate(NutHk a, NutHk b) { return a.So.CompareTo(b.So); });
                co = n.ConvertAll(delegate(NutHk x) { return Hk.VietCo(x.Rong, x.Cao); });
            }
            Dictionary<string, object> o = new Dictionary<string, object>();
            o["q_tinh"] = So(kq.QTinh, 3); o["q_quat"] = So(kq.QQuat, 3); o["h_can"] = So(kq.HCan, 5); o["h_chon"] = So(kq.HChon, 3); o["xa_max"] = So(kq.XaMax, 3); o["kw"] = So(kq.Kw, 6);
            o["so_doan"] = kq.Dong == null ? null : (object)co.Count;
            o["so_mieng"] = kq.Dong == null ? null : (object)kq.Tuyen.Mieng.Count;
            o["co"] = co; o["tam"] = kq.SoTam();
            o["ket_luan"] = loi.Count > 0 ? null : kq.So.KetLuan().ToString();
            o["loi"] = loi;
            return DocJson.Viet(o);
        }
        static object So(double x, int soLe) { return double.IsNaN(x) ? null : (object)Math.Round(x, soLe); }

        /// Trả đường dẫn file đã ghi.
        public static string GhiThuyetMinh(KqHk kq)
        {
            string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(TRI_THUC));
            kq.So.AnhPng = TrinhBayHk.Anh(kq);
            kq.So.GhiChu.RemoveAll(delegate(string s) { return s.StartsWith(LUU_Y, StringComparison.Ordinal); });   // ghi lần hai trên cùng kết quả
            kq.So.GhiChu.InsertRange(0, GomLuuY(kq).ConvertAll(delegate(string s) { return LUU_Y + s; }));
            return ThuyetMinhHtml.Ghi(kq.So, md == null ? null : MdHtml.LayMuc(md, 9), ThuMucKq, "HUT_KHOI_" + ChuVn.Slug(TenHe()));
        }
        public static string GhiExcel(KqHk kq) { kq.LuuY = GomLuuY(kq); return ExcelHk.Ghi(kq, TrinhBayHk.Anh(kq), ThuMucKq); }
    }
}
