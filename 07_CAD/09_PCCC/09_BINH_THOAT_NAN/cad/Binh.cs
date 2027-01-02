// Thao tác spec "binh": bình chữa cháy xách tay trên mặt bằng một tầng (kệ, tiêu lệnh, tủ phá dỡ, tủ mặt nạ) và bảng thống kê. Hai bước như hong_nuoc, nền chung BoTriTuong.cs; số bình tính ở TinhBinh.cs.
// Trị số: 03_DU_LIEU/bo_tri_chuong_exit.json (binh_*). Bài: 07_CAD/01_TRI_THUC_VE/ve/binh-thoat-nan.md. C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Binh;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string BI_BOT = "BINH_BOT", BI_CO2 = "BINH_CO2", BI_NQ = "BINH_NQ", BI_TU = "DC_TU", BI_DAU = "binh"; // BI_DAU: khoá XData của hình do máy vẽ
        static readonly string[] BI_MA = { BI_BOT, BI_CO2, BI_NQ, BI_TU }, BI_MUC = { "thap", "trung_binh", "cao" }, BI_MUC_TEN = { "THẤP", "TRUNG BÌNH", "CAO" };

        static int BiMuc(object o, string noi)
        {
            int i = Array.IndexOf(BI_MUC, Convert.ToString(o)); if (i >= 0) return i;
            throw new System.Exception(noi + " phải là \"thap\", \"trung_binh\" hoặc \"cao\". " + BtCanCu("binh_nghia") + ": mức " + BtTri("binh_nghia"));
        }
        static IList BiDinhMuc(int muc) { return (IList)((Dictionary<string, object>)BtTri("binh_muc"))[BI_MUC[muc]]; } // {m² một bình, m quãng đường, công suất}

        /// hop, loi_ra, la_phong, rồi muc (cả tầng), khu:[{p, muc}], dt (m² cả tầng), du_tru (%), loai "ABC"|"ABC_CO2", moi_ke, tieu_lenh, pha_do (true | [x,y]), mat_na (số chiếc), p + cao (bảng). Không có loi_ra: chỉ trả lối ra, phòng.
        static void OpBinh(GoiSpec g, Dictionary<string, object> o)
        {
            HnPhaiModel(g); BtNapDuLieu(); string loai = LayChu(o, "loai", "ABC"); double moiKe = LaySo(o, "moi_ke", 2), duTru = LaySo(o, "du_tru", 0), dt = LaySo(o, "dt", 0), h = LaySo(o, "cao", 0.25 / HeSoMet(g.Db)); int matNa = (int)LaySo(o, "mat_na", 0);
            if (loai != "ABC" && loai != "ABC_CO2") throw new System.Exception("\"loai\" là \"ABC\" (bình bột) hoặc \"ABC_CO2\" (mỗi kệ một bình bột, một bình CO2)");
            if (moiKe != 1 && moiKe != 2 && moiKe != 3 || loai == "ABC_CO2" && moiKe != 2) throw new System.Exception("\"moi_ke\" là số bình một chỗ: 1, 2 hoặc 3; \"loai\":\"ABC_CO2\" thì là 2");
            if (duTru < 0 || duTru > 100 || dt < 0 || matNa < 0) throw new System.Exception("\"du_tru\" là phần trăm từ 0 tới 100; \"dt\", \"mat_na\" không âm");
            bool buoc1 = Lay(o, "loi_ra") == null; int chung = Lay(o, "muc") == null ? -1 : BiMuc(Lay(o, "muc"), "\"muc\"");
            List<double[]> cu = BiCu(g); List<BtNen> ds = BtQuet(g, o); foreach (BtNen n in ds) BiBoCu(n, cu);
            Dictionary<PhongMp, int> muc = new Dictionary<PhongMp, int>();
            foreach (object x in (Lay(o, "khu") as IList) ?? new object[0])
            {
                Dictionary<string, object> d = x as Dictionary<string, object>; if (d == null) throw new System.Exception("\"khu\" là [{\"p\":[x,y],\"muc\":\"cao\"},...]");
                Point3d p = P(g, Lay(d, "p"), "khu.p"); BtNen n = ds.Find(y => TT_HkTrong(y.Mb.H, new Point2d(p.X, p.Y))); int i = n == null ? -1 : n.Mb.PhongTai(p.X * n.Mb.M - n.Mb.GocX, p.Y * n.Mb.M - n.Mb.GocY);
                if (i < 0) throw new System.Exception("khu.p [" + Math.Round(p.X - g.Gx) + "," + Math.Round(p.Y - g.Gy) + "] không nằm trong vùng nào"); muc[n.Mb.Phong[i]] = BiMuc(Lay(d, "muc"), "\"khu\".muc");
            }
            Dictionary<string, object> kq;
            if (buoc1)
            {
                kq = BtBuoc1(ds); kq["op"] = "binh"; List<string> cb = (List<string>)kq["canh_bao"];
                cb.Add("gọi lại thì kèm \"muc\": mức nguy hiểm của cả tầng, khu nào khác thì \"khu\":[{\"p\":[x,y],\"muc\":...}]. " + BtCanCu("binh_nghia") + ": mức " + BtTri("binh_nghia")); BiNhacCao(ds, muc, -1, cb); g.KqDoc.Add(kq); return;
            }
            List<PhongMp> thieu = chung >= 0 ? new List<PhongMp>() : ds.SelectMany(n => n.Mb.Phong).Where(p => BtDiDuoc(p) && !muc.ContainsKey(p)).ToList();
            if (thieu.Count > 0) throw new System.Exception("chưa khai mức nguy hiểm: " + BtGon(thieu.Select(p => p.Ten).Distinct().ToList()) + ". Thêm \"muc\" cho cả tầng, khu nào khác thì \"khu\":[{\"p\":[x,y],\"muc\":\"thap\"|\"trung_binh\"|\"cao\"}]. " + BtCanCu("binh_nghia") + ": mức " + BtTri("binh_nghia"));
            foreach (PhongMp p in ds.SelectMany(n => n.Mb.Phong)) if (!muc.ContainsKey(p)) muc[p] = Math.Max(0, chung);
            BtNhanLoiRa(g, ds, Lay(o, "loi_ra"));
            List<BtNen> ve = ds.FindAll(n => n.Ra.Count > 0); if (dt > 0 && ve.Count > 1) throw new System.Exception("\"dt\" là diện tích của một tầng: \"hop\" chỉ quanh một tầng");

            List<BtCo> bo = Enumerable.Range(0, (int)moiKe).Select(i => BtLayCo(g, loai == "ABC_CO2" && i == 1 ? BI_CO2 : BI_BOT)).ToList(); int soBinh = bo.Count; if (LayCo(o, "tieu_lenh", true)) bo.Add(BtLayCo(g, BI_NQ));
            BtCo ke = BiGop(bo); List<object> tang = new List<object>(), chua = new List<object>(); List<List<string[]>> bang = new List<List<string[]>>(); Dictionary<BtNen, List<BtKhoi>> khung = new Dictionary<BtNen, List<BtKhoi>>();
            foreach (BtNen n in ve)
            {
                BiNhacCao(new List<BtNen> { n }, muc, chung, n.Bao);
                bang.Add(BiChon(n, muc, ke, soBinh, (int)moiKe, duTru, dt, loai, tang, chua));
                if (Lay(o, "pha_do") != null && !(Lay(o, "pha_do") is bool && !(bool)Lay(o, "pha_do")) || matNa > 0) BiTu(g, n, o, matNa);
                khung[n] = BiTach(n, ke, bo, soBinh);
            }
            if (ve.TrueForAll(n => !n.Dat.Exists(d => d.Ma == BI_BOT || d.Ma == BI_CO2))) throw new System.Exception("không đặt được kệ bình nào, bản vẽ giữ nguyên: " + string.Join("; ", ve.SelectMany(n => n.Bao)));
            double[] hop = HopOp(g, o); string khoa = string.Join(";", hop.Select(x => Math.Round(x).ToString("0", CultureInfo.InvariantCulture)));
            Table bangCu = g.Ms.Cast<ObjectId>().Select(id => g.Tr.GetObject(id, OpenMode.ForRead) as Table).FirstOrDefault(t => { string v; return t != null && TT_DocXData(t).TryGetValue("bang_binh", out v) && v == khoa; }); Point3d? cho = Lay(o, "p") != null ? P(g, Lay(o, "p"), "p") : bangCu != null ? bangCu.Position : (Point3d?)null; if (Lay(o, "cao") == null && bangCu != null && bangCu.Rows.Count > 1) h = bangCu.Cells[1, 0].TextHeight ?? h; // gọi lại thì giữ cỡ chữ cũ
            g.Xoa += TT_XoaTheoDau(g.Db, g.Tr, "bang_binh", khoa); HnXoa(g, hop, BI_DAU); // tính xong hết mới xoá hình cũ: lỗi giữa chừng thì bản vẽ còn nguyên
            kq = BtVe(g, ds, BI_DAU); kq["dat"] = ((List<object>)kq["dat"]).FindAll(x => ((Dictionary<string, object>)x).ContainsKey("ly_do")); ObjectId lop = DamBaoLopDay(g.Db, g.Tr, CaiDat.TenLop(TimMa(g.Dm, BI_BOT).he));
            foreach (BtNen n in ve)
            {
                HnMb k = HnGom(g, ds.Count == 1 ? hop : n.Mb.H, n.Mb.GocX, n.Mb.GocY, "");
                foreach (BtKhoi q in khung[n]) HnThem(k, TaoPline(new double[][] { new double[] { -1, -1 }, new double[] { 1, -1 }, new double[] { 1, 1 }, new double[] { -1, 1 } }.Select(s => k.W(q.X + q.Ux * q.A * s[0] - q.Uy * q.B * s[1], q.Y + q.Uy * q.A * s[0] + q.Ux * q.B * s[1])).ToList(), true, lop), BI_DAU, "1");
                foreach (BtDo d in n.Dat.Where(x => x.Ma == BI_TU && x.Nhac != "")) HnChuXa(k, d.K, d.Nhac, DamBaoLayer(g.Db, g.Tr, LAYER_NHAN, 7), 0, BI_DAU, "1");
            }
            List<string> bao = (List<string>)kq["canh_bao"];
            if (cho.HasValue) BiBang(g, bang, ve, cho.Value, h, khoa); else bao.Add("chưa vẽ bảng thống kê: thêm \"p\":[x,y] (góc trên trái của bảng)");
            if (loai == "ABC_CO2") bao.Add("bảng định mức tính theo công suất loại A của từng bình (" + BtCanCu("binh_muc") + "): soát nhãn bình CO2 có công suất đó không, không có thì chỉ bình bột được tính vào số phải có");
            if (duTru == 0) bao.Add("chưa cộng bình dự trữ: nhiều hồ sơ cộng 10 %, muốn thì thêm \"du_tru\":10");
            if (Lay(o, "pha_do") == null) bao.Add("dụng cụ phá dỡ (QCVN 10:2025/BCA 2.7.1, Phụ lục E), mặt nạ (2.7.2, Phụ lục F): nhà phải có thì thêm \"pha_do\":true hoặc [x,y], \"mat_na\": số chiếc của tầng");
            kq["op"] = "binh"; kq["tang"] = tang; if (chua.Count > 0) kq["chua_phu"] = chua; g.KqDoc.Add(kq);
        }

        /// Chỗ các block, chữ máy vẽ lần trước (WCS).
        static List<double[]> BiCu(GoiSpec g)
        {
            List<double[]> kq = new List<double[]>();
            foreach (ObjectId id in g.Ms)
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; if (!(e is BlockReference || e is MText) || !TT_DocXData(e).ContainsKey(BI_DAU)) continue;
                Extents3d? x = HopBao(e); Point3d p = e is BlockReference ? ((BlockReference)e).Position : new Point3d((x.Value.MinPoint.X + x.Value.MaxPoint.X) / 2, (x.Value.MinPoint.Y + x.Value.MaxPoint.Y) / 2, 0); kq.Add(new double[] { p.X, p.Y });
            }
            return kq;
        }
        /// Hình lần trước sắp bị thay: không phải thiết bị có sẵn, không phải vật cản.
        static void BiBoCu(BtNen n, List<double[]> cu)
        {
            List<double[]> c = cu.Select(q => new double[] { q[0] * n.Mb.M - n.Mb.GocX, q[1] * n.Mb.M - n.Mb.GocY }).ToList(); Func<double, double, bool> la = (x, y) => c.Exists(q => Math.Abs(q[0] - x) + Math.Abs(q[1] - y) < 0.02);
            n.Mb.Tb.RemoveAll(t => la(t.X, t.Y)); n.Chan.RemoveAll(k => la(k.X, k.Y)); n.Chu.RemoveAll(k => la(k.X, k.Y));
        }

        static void BiNhacCao(List<BtNen> ds, Dictionary<PhongMp, int> muc, int chung, List<string> bao)
        {
            List<string> ten = ds.SelectMany(n => n.Mb.Phong).Where(p => { int m; return BtDiDuoc(p) && BtKhopTen(p.Ten, "binh_cao_ten") && (!muc.TryGetValue(p, out m) || m < 2); }).Select(p => p.Ten).Distinct().ToList();
            if (ten.Count > 0) bao.Add("tên có chữ kho, xưởng, sản xuất" + (chung < 0 ? "" : " mà mức khai dưới cao") + ": " + BtGon(ten) + ". Soát lại theo " + BtCanCu("binh_nghia"));
        }

        /// Cả dãy ký hiệu của một chỗ đặt (các bình, tiêu lệnh) gộp thành một ký hiệu để tìm chỗ.
        static BtCo BiGop(List<BtCo> bo) { double b = bo.Max(c => c.B); return new BtCo { Ma = BI_BOT, Chu = true, X0 = 0, X1 = bo.Sum(c => 2 * c.A) + BT_HO * (bo.Count - 1), Y0 = -b, Y1 = b }; }

        /// Thay mỗi chỗ đặt đã chọn bằng từng ký hiệu; trả khung kệ quanh các bình.
        static List<BtKhoi> BiTach(BtNen n, BtCo ke, List<BtCo> bo, int soBinh)
        {
            List<BtKhoi> khung = new List<BtKhoi>(); List<BtDo> moi = new List<BtDo>();
            foreach (BtDo d in n.Dat)
            {
                if (d.Co != ke) { moi.Add(d); continue; }
                double u = Math.Cos(d.Goc), v = Math.Sin(d.Goc), x = 0;
                for (int i = 0; i < bo.Count; i++)
                {
                    BtCo c = bo[i]; double cx = x + c.A, lx = cx - (c.X0 + c.X1) / 2, ly = -(c.Y0 + c.Y1) / 2;
                    moi.Add(new BtDo { Ma = c.Ma, Co = c, Phong = d.Phong, Goc = d.Goc, X = d.X + u * lx - v * ly, Y = d.Y + v * lx + u * ly, LyDo = i == 0 ? d.LyDo : "", CanCu = i == 0 ? d.CanCu : "", K = new BtKhoi { X = d.X + u * cx, Y = d.Y + v * cx, Ux = u, Uy = v, A = c.A, B = c.B } });
                    x += 2 * c.A + BT_HO; if (i == soBinh - 1) { double a = (x - BT_HO) / 2; khung.Add(new BtKhoi { X = d.X + u * a, Y = d.Y + v * a, Ux = u, Uy = v, A = a + BT_HO / 2, B = ke.B + 0.02 }); }
                }
            }
            n.Dat = moi; return khung;
        }

        /// Diện tích để tính số bình, m²: lỗ nào là một phòng khác có vùng riêng thì trừ, lỗ do nét khép kín trong phòng thì vẫn là sàn.
        static double BiM2(MatBangMp mb, PhongMp p) { return p.A() + p.Lo.Select(l => Math.Abs(PhongMp.DienTich(l))).Where(s => !mb.Phong.Exists(q => q != p && Math.Abs(Math.Abs(PhongMp.DienTich(q.Bien)) - s) < 0.01)).Sum(); }

        /// Chọn chỗ đặt của một tầng, ghi vào n.Dat; trả các dòng bảng {nội dung, trị, căn cứ}.
        static List<string[]> BiChon(BtNen n, Dictionary<PhongMp, int> muc, BtCo ke, int soBinh, int moiKe, double duTru, double dt, string loai, List<object> tang, List<object> chua)
        {
            MatBangMp mb = n.Mb; double gan = BtSo("binh_gan_nhat"), trong = BtSo("nut_trong_truoc"), tim = BtSo("tim_cho_trong"); Func<double, int, string> so = (x, le) => SoVn.VietGon(x, le);
            List<int> di = Enumerable.Range(0, mb.Phong.Count).Where(i => BtDiDuoc(mb.Phong[i])).ToList(); Dictionary<int, List<double[]>> mau = di.ToDictionary(i => i, i => BtMau(n, i));
            // Khu thông nhau = các phòng cùng tới được một lối ra
            List<Func<double[], double>> tuRa = n.Ra.Select(r => n.Duong.Tu(r.P)).ToList(); int[] cum = Enumerable.Range(0, n.Ra.Count).ToArray();
            for (int i = 0; i < cum.Length; i++) for (int j = 0; j < i; j++) if (cum[i] != cum[j] && tuRa[j](n.Ra[i].P) < double.MaxValue) { int bo = cum[i], giu = cum[j]; for (int k = 0; k < cum.Length; k++) if (cum[k] == bo) cum[k] = giu; }
            Dictionary<int, int> cua = new Dictionary<int, int>(); List<string> kin = new List<string>();
            foreach (int i in di)
            {
                int r = Enumerable.Range(0, cum.Length).Where(j => mau[i].Count(p => tuRa[j](p) < double.MaxValue) * 2 >= mau[i].Count && mau[i].Count > 0).DefaultIfEmpty(-1).First();
                if (r < 0 && mb.Phong[i].A() > 1) { double[] c = BtGiua(mb.Phong[i]); kin.Add(mb.Phong[i].Ten + " " + n.O(c[0], c[1])); } cua[i] = r < 0 ? cum[0] : cum[r]; mau[i].RemoveAll(p => r < 0 || tuRa[r](p) == double.MaxValue); // góc kín sau vách trong phòng: không có đường đi để đo
            }
            if (kin.Count > 0) n.Bao.Add("không đọc được đường đi từ lối ra nào tới: " + BtGon(kin) + ". Diện tích vẫn tính, quãng đường tới đó chưa xét: soát cửa trên bản vẽ; thật là khu ngăn riêng thì phải có bình riêng (" + BtCanCu("binh_rieng") + ")");
            Dictionary<int, double> s0 = di.ToDictionary(i => i, i => BiM2(mb, mb.Phong[i])); double tong = s0.Values.Sum(), k0 = dt > 0 ? dt / tong : 1; IList it = (IList)BtTri("binh_it");
            List<KhuBinh> khu = di.Select(i => new KhuBinh { Ten = mb.Phong[i].Ten, M2 = s0[i] * k0, DinhMuc = D(BiDinhMuc(muc[mb.Phong[i]])[0]), Cum = cua[i] }).ToList();
            List<CumBinh> can = TinhBinh.Dem(khu, duTru, moiKe, (int)D(it[0]), (int)D(it[1]), D(it[2]));

            // Bình kỹ sư đã vẽ thì giữ, tính vào số
            List<BtDo> coSan = mb.Tb.Where(t => t.Phong >= 0 && (t.Ma == BI_BOT || t.Ma == BI_CO2)).Select(BtTuTb).ToList(); foreach (BtDo d in coSan) n.Them(BtGhi(d, "có sẵn", ""));
            List<double[]> tu = coSan.Select(BtDiem).ToList(); double lon = BtSo("phong_lon_m2");
            Func<double[], BtDo> dat = p =>
            {
                int i = (int)p[2]; BtDo d; if (p.Length > 3) d = BtThu(n, i, p[0], p[1], p[3], p[4], ke, 0.9, trong, true, true);
                else { double[] q; mb.Phong[i].ToiRanh(p[0], p[1], out q); List<BtDo> l = BtCanh(n, i, q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, tim, trong, ke); d = l == null || l[0].Nhac.Contains("sau cánh cửa") ? null : l[0]; }
                return d == null ? null : BtGhi(d, p.Length > 3 ? "ở cột" : BtLoiDi(mb.Phong[i]) ? "trên lối đi" : "trong phòng", BtCanCu("binh_cho"));
            };
            foreach (CumBinh c in can)
            {
                List<int> ph = di.FindAll(i => cua[i] == c.Cum); List<double[]> moi = ph.SelectMany(i => mau[i]).ToList(); if (moi.Count == 0) continue;
                HashSet<int> phong = new HashSet<int>(ph.Where(i => BtLoiDi(mb.Phong[i]) || mb.Phong[i].LyDoBo == "" && (mb.Phong[i].A() >= lon || n.Ra.Exists(r => r.Trong == i)))); if (phong.Count == 0) phong.UnionWith(ph);
                List<double[]> cho = moi.Where(p => phong.Contains((int)p[2])).Select(p => BtDiemTuong(n, (int)p[2], p[0], p[1])).GroupBy(p => new { X = Math.Round(p[0]), Y = Math.Round(p[1]), I = p[2] }).Select(x => x.First()).Concat(HnMatCot(n, phong.Where(j => mb.Phong[j].A() >= lon))).ToList();
                int daCo = coSan.Count(d => cua.ContainsKey(d.Phong) && cua[d.Phong] == c.Cum), them = Math.Max(0, (c.So + c.DuTru - daCo + moiKe - 1) / moiKe), dau = n.Dat.Count; List<Func<double[], double>> f = tu.Select(n.Duong.Tu).ToList();
                Func<double[], double> toi = p => f.Select(x => x(p)).DefaultIfEmpty(double.MaxValue).Min();
                Func<BtDo, bool> nhan = d => { if (d == null || tu.Exists(q => q[2] == d.Phong && TinhDoRoi.Cach(q, BtDiem(d)) < gan)) return false; n.Them(d); double[] v = BtDiem(d); tu.Add(v); f.Add(n.Duong.Tu(v)); return true; };
                // Cạnh lối ra trước, mỗi lần lấy lối ra xa các chỗ đã có nhất
                List<BtLoiRa> ra = Enumerable.Range(0, n.Ra.Count).Where(i => cum[i] == c.Cum && BtDiDuoc(mb.Phong[n.Ra[i].Trong])).Select(i => n.Ra[i]).ToList();
                while (ra.Count > 0 && n.Dat.Count - dau < them)
                {
                    BtLoiRa r = ra.OrderByDescending(x => tu.Count == 0 ? 0 : toi(x.P)).First(); ra.Remove(r); if (toi(r.P) < gan) continue;
                    List<BtDo> l = BtCanhCua(n, r.Trong, BtCuaRa(r), BtSo("nut_cach_cua") + ke.A, trong, ke); nhan(l == null || l[0].Nhac.Contains("sau cánh cửa") ? null : BtGhi(l[0], r.Noi, BtCanCu("binh_cho")));
                }
                // Đủ quãng đường: mức cao trước vì gần hơn; trên lối đi trước, còn thiếu mới vào phòng. vet = lượt cuối, sót một điểm cũng thêm kệ
                Action<bool> phu = vet =>
                {
                    foreach (int cao in new int[] { 2, 0 })
                    {
                        List<double[]> xet = moi.FindAll(p => (muc[mb.Phong[(int)p[2]]] == 2) == (cao == 2)); if (xet.Count == 0) continue; double max = D(BiDinhMuc(cao)[1]); Func<double, double> nguong = null; if (vet) nguong = x => 0;
                        BtPhu(n, tu, xet, max, gan, dat, 1, null, cho.FindAll(p => BtLoiDi(mb.Phong[(int)p[2]])), nguong, false); List<double[]> con = BtPhu(n, tu, xet, max, gan, dat, 1, null, cho, nguong, false); if (!vet) continue;
                        foreach (var x in con.GroupBy(p => (int)p[2]))
                        {
                            List<Func<double[], double>> f2 = tu.Select(n.Duong.Tu).ToList(); double[] xa = x.OrderByDescending(p => f2.Select(y => y(p)).DefaultIfEmpty(0).Min()).First();
                            chua.Add(new Dictionary<string, object> { { "ten", mb.Phong[x.Key].Ten }, { "p", n.Ra2(xa[0], xa[1]) }, { "gioi_han_m", max }, { "cach", Math.Round(f2.Select(y => y(xa)).DefaultIfEmpty(0).Min(), 1) } });
                        }
                    }
                };
                phu(false); f = tu.Select(n.Duong.Tu).ToList();
                // Đủ số: lần lượt thêm ở chỗ xa các kệ đã có nhất
                foreach (bool loiDi in new bool[] { true, false })
                {
                    List<double[]> thu = cho.FindAll(p => !loiDi || BtLoiDi(mb.Phong[(int)p[2]]));
                    while (n.Dat.Count - dau < them && thu.Count > 0) { double[] p = thu.OrderByDescending(toi).First(); if (toi(p) < gan || !nhan(dat(p))) thu.RemoveAll(q => q[2] == p[2] && TinhDoRoi.Cach(p, q) < 1.5); }
                }
                phu(true);
                int duoc = n.Dat.Count - dau; if (duoc < them) n.Bao.Add("chỉ tìm được chỗ cho " + duoc + "/" + them + " kệ cách nhau từ " + so(gan, 1) + " m trở lên: đặt tay thêm, hoặc tăng \"moi_ke\"");
            }
            if (chua.Count > 0) n.Bao.Add("còn chỗ xa bình quá quãng đường cho phép (xem chua_phu): giữa gian rộng không có tường, cột để treo thì đặt tay thêm kệ rồi gọi lại, bình có sẵn được tính");

            // ---- kết quả, bảng ----
            int datKe = n.Dat.Count(d => d.Co == ke), ve = datKe * soBinh + coSan.Count; List<string[]> b = new List<string[]>(); List<object> cacMuc = new List<object>(); List<Func<double[], double>> moc = tu.Select(n.Duong.Tu).ToList();
            foreach (int m in di.Select(i => muc[mb.Phong[i]]).Distinct().OrderByDescending(x => x))
            {
                IList q = BiDinhMuc(m); double s = khu.Where((x, j) => muc[mb.Phong[di[j]]] == m).Sum(x => x.M2), xa = di.Where(i => muc[mb.Phong[i]] == m).SelectMany(i => mau[i]).Select(p => moc.Select(x => x(p)).DefaultIfEmpty(0).Min()).Where(x => x < double.MaxValue).DefaultIfEmpty(0).Max();
                b.Add(new string[] { "MỨC NGUY HIỂM CHÁY", BI_MUC_TEN[m], BtCanCu("binh_nghia") }); b.Add(new string[] { "DIỆN TÍCH", so(s, 1) + " m²", dt > 0 ? "Diện tích tầng do thiết kế khai" : "Đo trên mặt bằng" });
                b.Add(new string[] { "ĐỊNH MỨC", "1 bình " + q[2] + " / " + so(D(q[0]), 0) + " m²", BtCanCu("binh_muc") }); b.Add(new string[] { "KHOẢNG CÁCH DI CHUYỂN LỚN NHẤT", so(D(q[1]), 0) + " m", BtCanCu("binh_muc") }); b.Add(new string[] { "KHOẢNG CÁCH XA NHẤT TRÊN MẶT BẰNG", so(xa, 1) + " m", "Đo theo đường đi" });
                cacMuc.Add(new Dictionary<string, object> { { "muc", BI_MUC[m] }, { "m2", Math.Round(s, 1) }, { "dinh_muc", D(q[0]) }, { "gioi_han_m", D(q[1]) }, { "xa_nhat_m", Math.Round(xa, 1) } });
            }
            int tinh = can.Sum(c => c.So), dTru = can.Sum(c => c.DuTru); b.Add(new string[] { "SỐ BÌNH TÍNH TOÁN", string.Join(" + ", can.Select(c => so(c.Tinh, 2))) + " → " + tinh + " bình", BtCanCu("binh_muc") + ", 7.2.2" + (can.Count > 1 ? "; " + BtCanCu("binh_rieng") : "") });
            if (dTru > 0) b.Add(new string[] { "SỐ BÌNH DỰ TRỮ", so(duTru, 1) + " % → " + dTru + " bình", "Thiết kế khai" });
            string chia = loai == "ABC_CO2" && coSan.Count == 0 ? ": " + datKe + " bột ABC, " + datKe + " CO2" : ""; b.Add(new string[] { "SỐ BÌNH BỐ TRÍ", ve + " bình" + (datKe > 0 ? " (" + datKe + " kệ" + (coSan.Count > 0 ? ", " + coSan.Count + " bình có sẵn" : "") + ")" : "") + chia, BtCanCu("binh_cho") });
            if (ve < tinh + dTru) n.Bao.Insert(0, "MỚI bố trí được " + ve + "/" + (tinh + dTru) + " bình phải có" + (kin.Count > 0 ? ": phần lớn do không đọc được đường đi, soát cửa và nét thừa (dầm, kệ hàng) trên bản vẽ" : "")); double them0 = di.Sum(i => s0[i] - mb.Phong[i].A()); if (them0 > 1) n.Bao.Add("diện tích gồm cả " + so(them0, 1) + " m² các ô kín không có vùng riêng nằm trong phòng (ô dầm, kệ hàng, hộp kỹ thuật): không phải sàn thì khai \"dt\"");
            if (ve > tinh + dTru + moiKe - 1) n.Bao.Add("bố trí " + ve + " bình, nhiều hơn số tính " + (tinh + dTru) + ": thêm cho đủ quãng đường");
            tang.Add(new Dictionary<string, object> { { "ten", mb.Ten }, { "muc", cacMuc }, { "tinh", tinh }, { "du_tru", dTru }, { "bo_tri", ve }, { "ke", datKe } }); return b;
        }

        /// Tủ dụng cụ phá dỡ ("pha_do": điểm người dùng chỉ, hoặc true = cạnh lối ra đầu tiên), tủ mặt nạ (trên lối đi, cạnh kệ bình đầu tiên).
        static void BiTu(GoiSpec g, BtNen n, Dictionary<string, object> o, int matNa)
        {
            BtCo co = BtLayCo(g, BI_TU); MatBangMp mb = n.Mb; double tim = BtSo("tim_cho_trong"), trong = BtSo("nut_trong_truoc"); object pd = Lay(o, "pha_do");
            Func<int, double, double, double, BtDo> tuong = (i, x, y, xa) => { double[] q; mb.Phong[i].ToiRanh(x, y, out q); List<BtDo> l = BtCanh(n, i, q[0], q[1], q[2], q[3], 0, 0, 0, xa, tim + xa, tim + xa, trong, co); return l == null ? null : l[0]; };
            Action<BtDo, string, string> nhan = (d, chu, ten) => { if (d == null) { n.Bao.Add("không còn chỗ tường trống cho " + ten + ": đặt tay bằng thao tác dat, mã " + BI_TU); return; } n.Them(BtGhi(d, ten, "")); d.Nhac = chu; };
            if (pd is IList)
            {
                Point3d p = P(g, pd, "pha_do"); double x = p.X * mb.M - mb.GocX, y = p.Y * mb.M - mb.GocY; int i = mb.PhongTai(x, y); if (i < 0) { if (TT_HkTrong(mb.H, new Point2d(p.X, p.Y))) throw new System.Exception("\"pha_do\" " + n.O(x, y) + " không nằm trong vùng nào"); }
                else nhan(tuong(i, x, y, 0), "TỦ DỤNG CỤ PHÁ DỠ", "tủ dụng cụ phá dỡ");
            }
            else if (pd is bool && (bool)pd) { BtLoiRa r = n.Ra[0]; List<BtDo> l = BtCanhCua(n, r.Trong, BtCuaRa(r), BtSo("nut_cach_cua") + co.A, trong, co); nhan(l == null ? null : l[0], "TỦ DỤNG CỤ PHÁ DỠ", "tủ dụng cụ phá dỡ"); }
            if (matNa > 0) { BtDo k = n.Dat.Where(d => !d.CoSan && d.Ma == BI_BOT).OrderByDescending(d => BtLoiDi(mb.Phong[d.Phong])).FirstOrDefault(); nhan(k == null ? null : tuong(k.Phong, k.Fx, k.Fy, k.K.A + co.A + 2 * BT_HO), "TỦ " + matNa + " MẶT NẠ", "tủ mặt nạ"); }
        }

        /// Bảng thống kê: NỘI DUNG | TRỊ SỐ | CĂN CỨ; nhiều tầng thì mỗi tầng thêm một dòng tên.
        static void BiBang(GoiSpec g, List<List<string[]>> ds, List<BtNen> ve, Point3d p, double h, string khoa)
        {
            List<string[]> dong = new List<string[]> { new string[] { "NỘI DUNG", "TRỊ SỐ", "CĂN CỨ" } }; HashSet<int> dau = new HashSet<int> { 0 };
            for (int i = 0; i < ds.Count; i++) { if (ds.Count > 1) { dau.Add(dong.Count); dong.Add(new string[] { ve[i].Mb.Ten == "" ? "TẦNG " + (i + 1) + " TRONG KHUNG" : "TẦNG " + ve[i].Mb.Ten.TrimStart('T'), "", "" }); } dong.AddRange(ds[i]); }
            Table t = new Table { TableStyle = g.Db.Tablestyle, Position = p, LayerId = DamBaoLayer(g.Db, g.Tr, LAYER_BANG, 3), Color = Color.FromColorIndex(ColorMethod.ByAci, 3) }; t.SetSize(dong.Count, 3);
            try { t.UnmergeCells(CellRange.Create(t, 0, 0, 0, 2)); } catch (Autodesk.AutoCAD.Runtime.Exception) { } // kiểu bảng gộp sẵn dòng tiêu đề
            for (int r = 0; r < dong.Count; r++) for (int c = 0; c < 3; c++) t.Cells[r, c].TextString = (c != 1 && !dau.Contains(r) ? " " : "") + dong[r][c];
            double[] rong = Enumerable.Range(0, 3).Select(c => 2 + 0.85 * dong.Max(d => d[c].Length)).ToArray(); DinhDangBang(t, DamBaoKieuChu(g.Db, g.Tr), h, rong, r => 2.2, (r, c) => c != 1 && !dau.Contains(r));
            Them(g, t); foreach (Entity e in new Entity[] { t, BangTranh(g, t, h, "THỐNG KÊ PHÂN BỐ BÌNH CHỮA CHÁY XÁCH TAY") }) TT_GhiXData(g.Db, g.Tr, e, new Dictionary<string, string> { { "bang_binh", khoa } });
        }
    }
}
