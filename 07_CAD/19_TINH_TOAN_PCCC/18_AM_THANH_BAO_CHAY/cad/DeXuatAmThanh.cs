// Phép tính 18 — đề xuất: nâng nấc công suất loa có sẵn, rồi thêm thiết bị vào chỗ thiếu tới khi đạt, không vượt trần dBA, bỏ cái thừa.
// Mỗi phòng giải riêng, chỉ dựa vào thiết bị đã có trên bản vẽ; điểm và chỗ đặt xếp theo toạ độ ⇒ kết quả không theo thứ tự phòng, thứ tự điểm.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.AmThanh
{
    public class DoiNacAm { public NguonAm G; public double Cu, Moi; }          // W

    public class KqDeXuatAm
    {
        public HeAm He;
        public List<string> Loi = new List<string>();                           // khác rỗng ⇒ số liệu còn thiếu, không đề xuất gì
        public List<NguonAm> Them = new List<NguonAm>();                        // Mb, Phong, X, Y, Ma, CongSuat; chưa ghi vào phiên
        public List<DoiNacAm> DoiNac = new List<DoiNacAm>();                    // loa có sẵn cần đổi nấc
        public List<string> KhongDat = new List<string>();                      // "tên phòng: lý do"
        public List<string> BoKiem = new List<string>();                        // mặt bằng không xét hệ này vì vẽ ở mặt bằng khác cùng tên tầng
        public List<string> TomTat = new List<string>();                        // mỗi phòng một dòng việc đã đề xuất
    }

    public static partial class PhienAmThanh
    {
        const int MAX_THEM = 60, CHO_MAX = 200, MAU_MAX = 400;                  // mỗi phòng: số thiết bị thêm, số chỗ đặt thử, số điểm mẫu để chọn chỗ

        /// Tính đề xuất cho một hệ, không sửa phiên. Thiết bị đề xuất lần trước (chưa vẽ) của hệ đó coi như không có.
        public static KqDeXuatAm DeXuat(HeAm he)
        {
            KqDeXuatAm kq = new KqDeXuatAm { He = he, BoKiem = BoKiem(he) }; Nen c = DocNen();
            SoLoai moi = DocLoai(Tim(DamBaoThamSo(), he == HeAm.Coi ? "AT_DX_COI" : "AT_DX_LOA").GiaTri, c);
            List<NguonAm> bo = new List<NguonAm>();
            foreach (MatBangAm m in Mb) { bo.AddRange(m.Nguon.FindAll(g => g.DeXuat && g.He == he)); m.Nguon.RemoveAll(g => g.DeXuat && g.He == he); }
            try
            {
                foreach (MatBangAm m in Mb.Where(x => CanKiem(x, he)))
                {
                    DocHe(m, he, c);
                    for (int i = 0; i < m.Phong.Count; i++) if (m.Phong[i].DuocKiem) { SoPhong s = DocPhong(m, i, c); DocNguon(new NguonAm { Ma = moi.T.Ma, Mb = Mb.IndexOf(m), Phong = i }, moi, s.Tran, c); }
                }
                if (!Mb.Exists(m => m.Phong.Exists(p => p.DuocKiem))) c.Loi.Add(CauKhongPhong());
                if (he == HeAm.Loa && moi.Nac.Count == 0 && !double.IsNaN(moi.P)) moi.Nac.Add(moi.P);
                kq.Loi = c.Loi.Distinct().ToList();
                if (kq.Loi.Count > 0) return kq;
                for (int mb = 0; mb < Mb.Count; mb++)
                {
                    if (!CanKiem(Mb[mb], he)) continue;
                    MatBangAm m = Mb[mb]; List<NgTinh> ng = DocHe(m, he, c).OrderBy(n => n.X).ThenBy(n => n.Y).ThenBy(n => n.G.Khoa, StringComparer.Ordinal).ToList();
                    foreach (int i in Enumerable.Range(0, m.Phong.Count).Where(j => m.Phong[j].DuocKiem).OrderBy(j => m.Phong[j].Nhan, StringComparer.Ordinal)) MotPhong(kq, m, mb, i, he, ng, moi, c);
                }
                KiemLai(kq, he);
            }
            finally { foreach (NguonAm g in bo) Mb[g.Mb].Nguon.Add(g); }
            return kq;
        }

        /// Ghi đề xuất vào phiên (thay đề xuất trước của hệ đó): Tinh() sau đó tính cả thiết bị đề xuất. Trả số thiết bị thêm.
        /// Số người dùng đã gõ cho thiết bị đề xuất trước thì chép sang cái mới cùng mã, cùng chỗ; không có chỗ chép thì nêu ở LuuY.
        public static int NhanDeXuat(KqDeXuatAm kq)
        {
            string dau = TenHe(kq.He) + ": số gõ riêng của thiết bị đề xuất"; List<string> mat = new List<string>();
            foreach (NguonAm g in Mb.SelectMany(m => m.Nguon).Where(x => x.DeXuat && x.He == kq.He && (x.Cao.Trim().Length > 0 || x.CongSuat != x.CsDx)))
            {
                NguonAm n = kq.Them.Find(x => x.Mb == g.Mb && x.Ma == g.Ma && TinhAmThanh.KhoangCach(x.X - g.X, x.Y - g.Y, 0) <= GAN_LAI);
                if (n == null) { mat.Add(g.Nhan + " (" + Mb[g.Mb].Phong[g.Phong].Nhan + ")" + KeSoRieng(g)); continue; }
                n.Cao = g.Cao; if (g.CongSuat != g.CsDx) n.CongSuat = g.CongSuat;
            }
            foreach (MatBangAm m in Mb) m.Nguon.RemoveAll(g => g.DeXuat && g.He == kq.He);
            foreach (NguonAm g in kq.Them) Mb[g.Mb].Nguon.Add(g);
            foreach (DoiNacAm d in kq.DoiNac) d.G.CongSuat = V(d.Moi);
            LuuY.RemoveAll(s => s.StartsWith(dau, StringComparison.Ordinal)); if (mat.Count > 0) LuuY.Add(dau + " trước không giữ được: " + Ke(mat) + ". Cần thì gõ lại ở thẻ Từng cái.");
            DatNhan(); LuuY.RemoveAll(s => s.Contains("thiết bị đề xuất chưa vẽ"));    // câu của lần quét, nói về đề xuất trước
            return kq.Them.Count;
        }

        // Cộng chung mọi đề xuất rồi kiểm bằng đúng hàm kiểm chính: âm lọt qua cửa từ phòng bên có thể đẩy một phòng quá trần
        static void KiemLai(KqDeXuatAm kq, HeAm he)
        {
            List<string> cu = kq.DoiNac.Select(d => d.G.CongSuat).ToList();
            foreach (NguonAm g in kq.Them) Mb[g.Mb].Nguon.Add(g);
            foreach (DoiNacAm d in kq.DoiNac) d.G.CongSuat = V(d.Moi);
            try
            {
                Nen c = DocNen();
                for (int mb = 0; mb < Mb.Count; mb++)
                {
                    if (!CanKiem(Mb[mb], he)) continue;
                    MatBangAm m = Mb[mb]; List<NgTinh> ng = DocHe(m, he, c);
                    for (int i = 0; i < m.Phong.Count; i++)
                    {
                        if (!m.Phong[i].DuocKiem || kq.KhongDat.Exists(t => t.StartsWith(m.Phong[i].Nhan + ":", StringComparison.Ordinal))) continue;
                        KqPhongAm k = Kiem1(m, mb, i, he, DocPhong(m, i, c), ng, c);
                        if (k.Muc != MucDat.Dat) kq.KhongDat.Add(k.Ten + ": " + k.LyDo);
                    }
                }
            }
            finally
            {
                foreach (MatBangAm m in Mb) m.Nguon.RemoveAll(g => kq.Them.Contains(g));
                for (int j = 0; j < cu.Count; j++) kq.DoiNac[j].G.CongSuat = cu[j];
            }
        }

        // ----- một phòng -----
        class BaiPhong
        {
            public PhongAm P; public MatBangAm M; public int Mb, I; public SoPhong S; public double Hdo, CanE, TranE;                                 // CanE, TranE: ngưỡng tính theo năng lượng
            public List<double[]> D; public List<NgTinh> Ng; public Func<int, double, double, double> V; public int[] Loa; public double[] Pw;       // Loa: chỉ số trong Ng của loa thuộc phòng; Pw: công suất của mọi Ng
            public SoLoai Moi;
        }

        static double Nl(NgTinh n, double p, double dl, double x, double y, double h)       // năng lượng một nguồn ở công suất p
        {
            if (double.IsPositiveInfinity(dl)) return 0;
            NgTinh t = new NgTinh { S = n.S, X = n.X, Y = n.Y, Z = n.Z, L = n.S.Muc(p) };
            return TinhAmThanh.NangLuong(MucTu(t, dl, x, y, h));
        }
        static double TongE(BaiPhong b, double[] pw, double x, double y, double h) { double e = 0; for (int i = 0; i < b.Ng.Count; i++) e += Nl(b.Ng[i], pw[i], b.V(i, x, y), x, y, h); return e; }
        static bool DuMoiDiem(BaiPhong b, double[] pw) { return b.D.TrueForAll(d => TongE(b, pw, d[0], d[1], b.S.H) >= b.CanE); }
        static bool QuaTran(BaiPhong b, double[] pw)
        {
            return b.D.Exists(d => TongE(b, pw, d[0], d[1], b.Hdo) > b.TranE) || b.Ng.Exists(n => n.G.Phong == b.I && TongE(b, pw, n.X, n.Y, b.Hdo) > b.TranE);
        }
        /// Loa ở nấc p có đủ mức tổng ở cách 3 m không.
        static bool Du3mNac(SoLoai s, double p, double on)
        {
            return TinhAmThanh.Xuong(TinhAmThanh.Cong(TinhAmThanh.MucTai(s.Muc(p), s.R, H("loa_r"), 0), on)) >= H("loa_tong") - 1e-9;
        }

        static void MotPhong(KqDeXuatAm kq, MatBangAm m, int mb, int i, HeAm he, List<NgTinh> ng, SoLoai moi, Nen c)
        {
            PhongAm p = m.Phong[i]; SoPhong s = DocPhong(m, i, c); LuatAm l = TinhAmThanh.Luat(he, s.Ngu); Action<string> hong = t => kq.KhongDat.Add(p.Nhan + ": " + t);
            if (p.Diem.Count == 0) { hong("chưa có điểm đo, giảm bước lưới"); return; }
            // ngưỡng 0,1 dBA như hàm kiểm: cần làm tròn lên, trần làm tròn xuống
            double can = TinhAmThanh.Len(TinhAmThanh.Can(l, s.On)), tran = TinhAmThanh.Xuong(TinhAmThanh.TranTinHieu(l, s.On));
            if (can > tran) { hong("ồn nền " + V(s.On) + " dBA thì tín hiệu cần " + V1(can) + " dBA mà trần " + V(l.Tran) + " dBA" + (l.Tong ? " kể cả ồn nền" : "") + ": không mức âm nào đạt, dùng đèn chớp"); return; }
            BaiPhong b = new BaiPhong { P = p, M = m, Mb = mb, I = i, S = s, Hdo = c.Hdo, Moi = moi, Ng = ng, CanE = TinhAmThanh.NangLuong(can - TinhAmThanh.SAI), TranE = TinhAmThanh.NangLuong(tran + TinhAmThanh.SAI) };
            b.D = Xep(p.Diem); b.V = VachCho(m, ng.Select(n => n.G).ToList(), i); b.Pw = ng.Select(n => n.P).ToArray(); b.Loa = he == HeAm.Loa ? Enumerable.Range(0, ng.Count).Where(j => ng[j].G.Phong == i).ToArray() : new int[0];

            // loa có sẵn chưa đủ mức tổng ở 3 m: nâng tới nấc nhỏ nhất đủ
            double[] pw = (double[])b.Pw.Clone();
            foreach (int j in b.Loa)
                if (!Du3mNac(ng[j].S, pw[j], s.On))
                {
                    List<double> d = ng[j].S.Nac.FindAll(x => x > pw[j] && Du3mNac(ng[j].S, x, s.On));
                    if (d.Count == 0) { hong(ng[j].G.Nhan + " không nấc công suất nào đủ " + V(H("loa_tong")) + " dBA ở cách " + V(H("loa_r")) + " m, thay loa khác"); return; }
                    pw[j] = d[0];
                }
            bool qua = QuaTran(b, pw), du = DuMoiDiem(b, pw);
            if (!qua && du) { GhiNac(kq, b, pw); return; }
            // đổi nấc cả phòng từng bậc, đạt rồi trả từng loa về nấc cũ nếu vẫn đạt
            for (int buoc = 1; b.Loa.Length > 0 && buoc <= b.Loa.Max(j => ng[j].S.Nac.Count); buoc++)
            {
                double[] t = (double[])pw.Clone();
                foreach (int j in b.Loa)
                {
                    List<double> d = qua ? ng[j].S.Nac.Where(x => x < pw[j] - 1e-9 && Du3mNac(ng[j].S, x, s.On)).Reverse().ToList() : ng[j].S.Nac.FindAll(x => x > pw[j] + 1e-9);
                    if (d.Count > 0) t[j] = d[Math.Min(buoc, d.Count) - 1];
                }
                if (QuaTran(b, t) || !DuMoiDiem(b, t)) continue;
                foreach (int j in b.Loa) { double giu = t[j]; t[j] = pw[j]; if (QuaTran(b, t) || !DuMoiDiem(b, t)) t[j] = giu; }
                GhiNac(kq, b, t); return;
            }
            if (qua) { hong("thiết bị có sẵn đã vượt trần " + V(l.Tran) + " dBA: giảm mức âm, dời chỗ hoặc bớt thiết bị"); return; }

            // thêm thiết bị: thử từng nấc, lấy nấc cần ít thiết bị nhất, bằng nhau thì nấc nhỏ
            List<double> nac = he == HeAm.Loa ? moi.Nac.FindAll(x => Du3mNac(moi, x, s.On)) : new List<double> { double.NaN };
            if (nac.Count == 0) { hong(moi.T.Ten + " không nấc nào đủ " + V(H("loa_tong")) + " dBA ở cách " + V(H("loa_r")) + " m"); return; }
            List<double[]> tot = null; double pTot = double.NaN; string lyDo = "";
            NguonAm mau = new NguonAm { Ma = moi.T.Ma, He = he, Mb = mb, Phong = i }; double z = DocNguon(mau, moi, s.Tran, c).Z;
            if (he == HeAm.Loa && !moi.T.GanTran && (z < H("loa_cao") - 1e-9 || s.Tran - z < H("loa_cach_tran") - 1e-9))
            { hong("loa gắn tường cao " + V(z) + " m không hợp H.4 (đỉnh ≥ " + V(H("loa_cao")) + " m, cách trần " + V(s.Tran) + " m ít nhất " + V(H("loa_cach_tran")) + " m): sửa cao lắp hoặc dùng loa trần"); return; }
            ChoDat cho = new ChoDat(b, moi, z, pw, he);
            foreach (double w in nac)
            {
                string ld; List<double[]> k = cho.Chon(double.IsNaN(w) ? 1 : w, out ld);
                if (k == null) { lyDo = ld; continue; }
                if (tot == null || k.Count < tot.Count) { tot = k; pTot = w; }
            }
            if (tot == null) { hong(lyDo); return; }
            GhiNac(kq, b, pw);
            foreach (double[] d in tot) kq.Them.Add(new NguonAm { Ma = moi.T.Ma, He = he, Mb = mb, Phong = i, X = d[0], Y = d[1], DeXuat = true, CongSuat = double.IsNaN(pTot) ? "" : V(pTot), CsDx = double.IsNaN(pTot) ? "" : V(pTot) });
            kq.TomTat.Add(p.Nhan + ": thêm " + tot.Count + " " + moi.T.Ma + (double.IsNaN(pTot) ? "" : ", nấc " + V(pTot) + " W") + (!moi.T.GanTran && p.Tuong.Count == 0 ? "; không đọc được tường của phòng này nên chỗ đặt giữa phòng chỉ để tính, vẽ xong dời vào tường rồi quét lại" : ""));
        }

        static void GhiNac(KqDeXuatAm kq, BaiPhong b, double[] pw)
        {
            List<string> t = new List<string>();
            foreach (int j in b.Loa) if (Math.Abs(pw[j] - b.Pw[j]) > 1e-9) { kq.DoiNac.Add(new DoiNacAm { G = b.Ng[j].G, Cu = b.Pw[j], Moi = pw[j] }); t.Add(b.Ng[j].G.Nhan + " " + V(b.Pw[j]) + " thành " + V(pw[j]) + " W"); }
            if (t.Count > 0) kq.TomTat.Add(b.P.Nhan + ": đổi nấc " + Ke(t));
        }

        static List<double[]> Xep(List<double[]> d) { return d.OrderBy(p => Math.Round(p[0], 6)).ThenBy(p => Math.Round(p[1], 6)).ToList(); }

        /// Bớt còn khoảng max điểm, rải đều: mỗi ô vuông giữ điểm gần tâm ô nhất.
        static List<double[]> Thua(List<double[]> d, int max)
        {
            if (d.Count <= max) return Xep(d);
            double x0 = d.Min(p => p[0]), y0 = d.Min(p => p[1]), rong = d.Max(p => p[0]) - x0, cao = d.Max(p => p[1]) - y0, o = Math.Max(Math.Sqrt(rong * cao / max), Math.Max(rong, cao) / max);
            return Xep(Xep(d).GroupBy(p => new { I = (int)((p[0] - x0) / o + 1e-6), J = (int)((p[1] - y0) / o + 1e-6) })
                .Select(g => g.OrderBy(p => Math.Round(TinhAmThanh.KhoangCach(p[0] - x0 - (g.Key.I + 0.5) * o, p[1] - y0 - (g.Key.J + 0.5) * o, 0), 6)).First()).ToList());
        }

        /// Chọn chỗ thêm thiết bị trong một phòng: mỗi lượt lấy chỗ kéo được nhiều điểm thiếu lên nhất, rồi bỏ cái thừa.
        class ChoDat
        {
            readonly BaiPhong b; readonly List<double[]> cho; readonly List<NgTinh> uv; readonly Func<int, double, double, double> vach; readonly double[] e0; readonly double[] pwCu;
            readonly List<int> mau; readonly Dictionary<int, double[]> cot = new Dictionary<int, double[]>(); readonly List<double[]> bang = new List<double[]>();      // cot: chỗ đặt -> năng lượng 1 W ở mọi điểm; bang[điểm mẫu][chỗ đặt]
            readonly double tx, ty;

            public ChoDat(BaiPhong bai, SoLoai moi, double z, double[] pw, HeAm he)
            {
                b = bai; pwCu = pw; cho = Thua(!moi.T.GanTran && b.P.Tuong.Count > 0 ? b.P.Tuong : b.P.Diem, CHO_MAX);
                uv = cho.Select(d => new NgTinh { S = moi, X = d[0], Y = d[1], Z = z, G = new NguonAm { Ma = moi.T.Ma, He = he, Mb = b.Mb, Phong = b.I, X = d[0], Y = d[1] } }).ToList();
                vach = VachCho(b.M, uv.Select(n => n.G).ToList(), b.I);
                e0 = b.D.Select(d => TongE(b, pw, d[0], d[1], b.S.H)).ToArray();
                Dictionary<double[], int> so = new Dictionary<double[], int>(); for (int k = 0; k < b.D.Count; k++) so[b.D[k]] = k;
                mau = Thua(b.D, MAU_MAX).Select(d => so[d]).ToList(); foreach (int k in mau) ThemMau(k);
                tx = (b.D.Min(d => d[0]) + b.D.Max(d => d[0])) / 2; ty = (b.D.Min(d => d[1]) + b.D.Max(d => d[1])) / 2;
            }
            double E(int u, double x, double y, double h) { return Nl(uv[u], 1, vach(u, x, y), x, y, h); }
            void ThemMau(int k) { double[] h = new double[uv.Count]; for (int u = 0; u < h.Length; u++) h[u] = E(u, b.D[k][0], b.D[k][1], b.S.H); bang.Add(h); }
            double[] Cot(int u) { double[] r; if (!cot.TryGetValue(u, out r)) cot[u] = r = b.D.Select(d => E(u, d[0], d[1], b.S.H)).ToArray(); return r; }

            /// Quá trần ở chỗ ngay dưới một thiết bị nào (mức lớn nhất luôn ở đó), hoặc ở điểm đo nào khi kiem = true.
            bool Qua(List<int> ds, double w, bool diem)
            {
                Func<double, double, bool> q = (x, y) => TongE(b, pwCu, x, y, b.Hdo) + ds.Sum(u => w * E(u, x, y, b.Hdo)) > b.TranE;
                return ds.Exists(u => q(uv[u].X, uv[u].Y)) || b.Ng.Exists(n => n.G.Phong == b.I && q(n.X, n.Y)) || diem && b.D.Exists(d => q(d[0], d[1]));
            }

            public List<double[]> Chon(double w, out string lyDo)
            {
                List<int> chon = new List<int>(); HashSet<int> cam = new HashSet<int>(); double[] e = (double[])e0.Clone(); lyDo = "";
                while (true)
                {
                    int xau = 0, thieu = 0;
                    for (int k = 0; k < e.Length; k++) { if (e[k] < b.CanE) thieu++; if (e[k] < e[xau] * (1 - 1e-9)) xau = k; }
                    if (thieu == 0) break;
                    string con = ", còn " + V1(100.0 * thieu / e.Length) + " % điểm chưa đủ " + V1(TinhAmThanh.MucCua(b.CanE)) + " dBA; chọn thiết bị mạnh hơn hoặc hạ ồn nền";
                    if (chon.Count >= MAX_THEM) { lyDo = "đã thử thêm tới " + MAX_THEM + " " + b.Moi.T.Ma + con; return null; }
                    if (!mau.Contains(xau)) { mau.Add(xau); ThemMau(xau); }
                    List<int> can = Enumerable.Range(0, mau.Count).Where(j => e[mau[j]] < b.CanE).ToList();
                    int tot = -1; double dTot = 0, xaTot = 0;
                    for (int u = 0; u < uv.Count; u++)
                    {
                        if (cam.Contains(u)) continue;
                        double d = 0, xa = TinhAmThanh.KhoangCach(uv[u].X - tx, uv[u].Y - ty, 0);
                        foreach (int j in can) d += Math.Min(b.CanE - e[mau[j]], w * bang[j][u]);
                        if (d <= 1e-9 * b.CanE) continue;
                        if (tot < 0 || d > dTot * (1 + 1e-9) || d >= dTot * (1 - 1e-9) && xa < xaTot - 1e-6) { tot = u; dTot = d; xaTot = xa; }
                    }
                    if (tot < 0) { lyDo = (cam.Count > 0 ? "chỗ đặt nào còn lại cũng vượt trần hoặc không truyền tới được" : "không chỗ đặt nào truyền âm tới được") + con; return null; }
                    chon.Add(tot);
                    if (Qua(chon, w, false)) { chon.RemoveAt(chon.Count - 1); cam.Add(tot); continue; }
                    cam.Add(tot); double[] r = Cot(tot); for (int k = 0; k < e.Length; k++) e[k] += w * r[k];
                }
                chon = BotVaGian(chon.OrderBy(u => u).ToList(), w);
                if (Qua(chon, w, true)) { lyDo = "thêm thiết bị thì vượt trần"; return null; }
                return chon.Select(u => new double[] { uv[u].X, uv[u].Y }).ToList();
            }

            /// Bỏ cái thừa; bỏ thẳng không được thì bỏ cái ít tác dụng nhất rồi dời các cái còn lại. Hết bỏ được thì giãn cho đều.
            List<int> BotVaGian(List<int> ds, double w)
            {
                bool daGian = false;
                while (true)
                {
                    List<int> it = null; double gIt = 0;
                    foreach (int u in ds)
                    {
                        List<int> con = ds.FindAll(x => x != u); if (con.Count == 0) break;
                        double g = Gia(NenMau(con, w));
                        if (it == null || g < gIt * (1 - 1e-9)) { it = con; gIt = g; }
                        if (Du(con, w)) { it = con; break; }
                    }
                    if (it != null && (Du(it, w) || (it = Gian(it, w)) != null)) { ds = it; daGian = false; continue; }
                    if (daGian) return ds;
                    daGian = true; ds = Gian(ds, w) ?? ds;
                }
            }

            bool Du(List<int> ds, double w)
            {
                List<double[]> c = ds.Select(u => Cot(u)).ToList();
                for (int k = 0; k < e0.Length; k++) { double e = e0[k]; foreach (double[] r in c) e += w * r[k]; if (e < b.CanE) return false; }
                return !Qua(ds, w, false);
            }
            double[] NenMau(List<int> ds, double w) { return mau.Select((k, j) => e0[k] + ds.Sum(u => w * bang[j][u])).ToArray(); }
            /// Giá của một cách đặt: điểm càng thiếu càng nặng, điểm đã dư gần như không tính.
            double Gia(double[] e) { double s = 0; foreach (double x in e) { double t = b.CanE / Math.Max(x, 1e-6 * b.CanE); t *= t; s += t * t; } return s; }

            /// Dời lần lượt từng cái tới chỗ có giá thấp nhất. Không ra cách đặt nào đạt ⇒ null.
            List<int> Gian(List<int> dau, double w)
            {
                List<int> ds = dau.ToList();
                for (int vong = 0; vong < 4; vong++)
                {
                    bool doi = false; double[] e = NenMau(ds, w);
                    for (int i = 0; i < ds.Count; i++)
                    {
                        int cu = ds[i], tot = cu; double g = Gia(e);
                        for (int j = 0; j < e.Length; j++) e[j] -= w * bang[j][cu];
                        for (int u = 0; u < uv.Count; u++)
                        {
                            if (u == cu || ds.Contains(u)) continue;
                            double s = 0; for (int j = 0; j < e.Length; j++) { double t = b.CanE / Math.Max(e[j] + w * bang[j][u], 1e-6 * b.CanE); t *= t; s += t * t; }
                            if (s < g * (1 - 1e-6)) { g = s; tot = u; }
                        }
                        ds[i] = tot; doi |= tot != cu; e = NenMau(ds, w);
                    }
                    if (!doi) break;
                }
                ds.Sort();
                return Du(ds, w) ? ds : null;
            }
        }
    }
}
