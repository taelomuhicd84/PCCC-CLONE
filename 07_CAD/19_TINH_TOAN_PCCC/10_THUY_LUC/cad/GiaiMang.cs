using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.3–4.9 (+ 4.3b): tỉa mạng, khối vòng, phân dạng (cây / B.2.12 mở rộng / giải mạng), vùng tính, đầu chủ đạo, họng, đường về bơm, bơm, bể, đánh số.
    // KHÔNG ném lỗi (mọi ngoại lệ ⇒ kq.Loi). KHÔNG thêm / xoá / sửa Nut, Doan của m; chạm m DUY NHẤT ở nhãn (bước đầu xoá, cuối ghi cho phương án chọn).
    public static class GiaiMang
    {
        public static KetQuaMang Giai(MangOng m, DauVaoMang dv)
        {
            KetQuaMang kq = new KetQuaMang();
            try
            {
                if (m == null) { kq.Loi.Add("Chưa có mạng ống: quét bản vẽ trước."); return kq; }
                foreach (NutMang n in m.Nut) n.Nhan = "";
                foreach (DoanMang d in m.Doan) d.Nhan = "";
                if (dv == null) { kq.Loi.Add("Thiếu số liệu vào (DauVaoMang)."); return kq; }
                Bo b = new Bo(m, dv);
                return b.Chay();
            }
            catch (Exception ex)
            {
                kq = new KetQuaMang();
                kq.Loi.Add("lỗi nội bộ: " + ex.GetBaseException().Message);
                return kq;
            }
        }

        internal static int VungMax = 120;     // số vùng (c) giải đủ; thử thuần đặt 0 để xét riêng vùng (a), (b)
        internal static int VungMs = 10000;    // chốt an toàn, xa hơn vài lần thời gian thật của số vùng giới hạn: chạm tới thì kết quả theo tốc độ máy
        internal static int TuThu = 2;         // số tủ chung mạch thử cho MỌI vùng ở lượt đầu; thử thuần nới ra để so với thử đủ mọi tủ

        const string CC_B22 = "TCVN 7336:2021 B.2.2, B.2.9";
        const string CC_TU = "QCVN 10:2025 Bảng H.7; TCVN 4513 6.19 (tủ họng)";
        const string CC_B25 = "TCVN 7336:2021 B.2.5, B.3.11; Z = H/100 (B.3.9)";
        const string CC_B212 = "TCVN 7336:2021 B.2.12 (½ Q mỗi nửa vòng; quy ước nút n [KBT:22])";
        const string CC_MAX = "TCVN 7336:2021 B.2.11.3 (lấy áp lớn hơn); họng: max SP–VT, không cộng [KBT:41]";
        const string CC_GGA = "giải mạng (cân bằng lưu lượng tại nút, áp nút duy nhất) — cùng công thức Phụ lục B TCVN 7336:2021";

        class Chuoi { public double Ngang, Dung; public Chuoi Sao() { Chuoi c = new Chuoi(); c.Ngang = Ngang; c.Dung = Dung; return c; } }
        // áp nút = lớn hơn trong hai đường kiểm soát {đầu phun; họng}; đường họng NaN khi chưa có
        static double Lon(double[] p) { return p[1] > p[0] ? p[1] : p[0]; }

        // ống đã tra (một đoạn)
        class Ong { public double a, d, Kt = double.NaN, A = double.NaN; public int Dn; public string Loi = "", Cb = ""; }

        class Bo
        {
            MangOng m; DauVaoMang dv;
            int N, src;
            Ong[] ongDoan;
            bool bangDaNap; string bangLoi = "";
            List<string> canhBao = new List<string>(); HashSet<string> daBao = new HashSet<string>();
            bool[] noiSp;               // nút cùng thành phần nguồn sprinkler
            double[] distSrc, canSrc; int[] chaSrc; List<int> xaDan = new List<int>();
            List<int> dsXa;             // vùng tự động: các đầu xa nhất (để gọi đúng tên đầu lấy vùng)
            List<int> ungVien = new List<int>();
            int chuaThu, vungLoi;       // vùng ứng viên chưa có kết quả để so, trong đó vùng giải lỗi (KetQuaMang.VungChuaThu, VungLoi)
            // số lượt giải (vùng × tủ) cho một lần dò, và giới hạn số vùng khi phải giải mạng (mỗi lượt nặng hơn cách ½ Q nhiều lần): theo cỡ mạng, không theo đồng hồ, để cùng bản vẽ luôn thử cùng số vùng
            int luotThu = LUOT_THU, vungMang = int.MaxValue;
            bool hetGio;                // (c) dừng vì VungMs: không dò thêm vùng gọn
            Dictionary<int, List<string>> cbVung = new Dictionary<int, List<string>>(); // cảnh báo của từng vùng (c)
            List<KeyValuePair<int, KetQuaMang>> daGiaiVung = new List<KeyValuePair<int, KetQuaMang>>();   // mọi vùng C07 đã giải: {đầu lấy vùng; kết quả}, để chọn đầu gốc của vùng gọn
            // họng
            HongTl hg; bool chung; double qvt = 0, pvt = double.NaN;
            int cStar = -1; bool tuAo; double rCStar = double.NaN; int nguonCStar = -1; string thayRc = "";
            HashSet<int> tuNoi = new HashSet<int>();                     // tủ nối nguồn của mạch họng (chung mạch: nguồn sprinkler)
            bool rcNua; double rcMang = double.NaN;                      // họng riêng, đường tủ c* qua vòng tính theo ½ QVT; R_c* theo giải mạng để đối chiếu K19
            List<KeyValuePair<double, List<int>>> dsTu = new List<KeyValuePair<double, List<int>>>();   // mọi tủ nối nguồn SPRINKLER: {cột áp chỉ có QVT; đường tủ → nguồn}, giảm dần
            List<KeyValuePair<double, List<int>>> tuThu;                 // khác null: lượt thử nhanh, mỗi vùng chỉ thử các tủ này và tủ đi chung đường nước với vùng nhiều nhất (MoiTu)
            double aNhanhAo = 0;
            bool chiHong;                                                // mạng không có đầu phun: tủ bất lợi c* giải như MỘT đầu phun K = QVT/√PVT, q1 = QVT (cùng bộ giải cây, vòng, giải mạng, đường về bơm)
            bool tuLaDau;                                                // chiHong, sau khi đã chọn c*
            // nhớ lại giữa các lượt giải (mỗi tủ, mỗi bước nới vùng dựng lại cùng khối vòng): khối vòng đã quy theo {đỉnh, điểm rẽ}
            Dictionary<string, KeyValuePair<List<int>, Mang.KhoiQuy>> daQuy = new Dictionary<string, KeyValuePair<List<int>, Mang.KhoiQuy>>();

            public Bo(MangOng m, DauVaoMang dv)
            {
                this.m = m; this.dv = dv; N = m.Nut.Count; src = m.NutNguon;
                ongDoan = new Ong[m.Doan.Count];
            }

            void Bao(string s) { if (daBao.Add(s)) canhBao.Add(s); }

            public KetQuaMang Chay()
            {
                KetQuaMang loi = new KetQuaMang();
                loi.Nhom = dv.Nhom;
                bool coDau = m.Nut.Exists(delegate(NutMang n) { return n.Loai == LoaiNut.DauPhun; });
                if (!coDau && m.Nut.Exists(delegate(NutMang n) { return n.Loai == LoaiNut.Hong; }))
                {
                    if (dv.Hong == null) { loi.Loi.Add("Bản vẽ chỉ có tủ họng nước, không có đầu phun nối ống: chọn Có họng nước (TL_HONG_CO) để tính họng."); return loi; }
                    chiHong = true;
                    return ChiHong();
                }
                if (!(dv.I > 0)) loi.Loi.Add("Cường độ phun i không hợp lệ (TL_I).");
                if (!(dv.Qmin > 0)) loi.Loi.Add("Lưu lượng tối thiểu Q_H không hợp lệ (TL_QMIN).");
                if (!(dv.Smin > 0)) loi.Loi.Add("Diện tích tính toán S không hợp lệ (TL_SMIN).");
                if (!(dv.TPhut > 0)) loi.Loi.Add("Thời gian chữa cháy t không hợp lệ (TL_T).");
                if (src < 0 || src >= N) loi.Loi.Add("Không có nguồn sprinkler: chọn nguồn (nút Nguồn… / PCCC_TT_NGUON).");
                for (int i = 0; i < N; i++) if (m.Nut[i].Id != i) { loi.Loi.Add("lỗi nội bộ: Id nút không liên tục."); break; }
                for (int i = 0; i < m.Doan.Count; i++) if (m.Doan[i].Id != i) { loi.Loi.Add("lỗi nội bộ: Id đoạn không liên tục."); break; }
                if (loi.Loi.Count > 0) return loi;

                LanNguon();
                VungTinh.Dijkstra(m, src, out distSrc, out chaSrc, out canSrc, xaDan);
                foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && noiSp[n.Id]) ungVien.Add(n.Id);
                if (ungVien.Count == 0) { loi.Loi.Add("Không có đầu phun nối nguồn sprinkler."); return loi; }
                bool kMacDinh = false;
                foreach (int h in ungVien) if (!(m.Nut[h].K > 0)) kMacDinh = true;
                if (kMacDinh && !(dv.KMacDinh > 0)) { loi.Loi.Add("Thiếu K đầu phun mặc định (TL_K)."); return loi; }

                string lh = ChuanBiHong();
                if (lh != "") { loi.Loi.Add(lh); return loi; }

                KetQuaMang chon;
                List<KetQuaMang> pa = new List<KetQuaMang>();
                if (dv.CachVung == "DaGiac" || dv.CachVung == "Chon")
                {
                    List<int> H = new List<int>();
                    foreach (int h in VungTinh.TrongDaGiac(m, dv.DaGiac, dv.TangVung)) if (noiSp[h]) H.Add(h);
                    if (H.Count == 0) { loi.Loi.Add("Vùng tính (đa giác) không có đầu phun nối nguồn."); return loi; }
                    int h0 = H[0];
                    foreach (int h in H) if (distSrc[h] > distSrc[h0] + TriSoTl.HOA) h0 = h;
                    double[] buoc = VungTinh.BuocDau(m, H);
                    double qNho; chon = MoiTu(h0, delegate { return GiaiMotTu(H, h0, VungTinh.DienTich(dv.DaGiac), buoc, out qNho); });
                    if (chon.Loi.Count == 0)
                    {
                        double z = m.Nut[chon.DauChuDao].ZDau;
                        foreach (double[] p in dv.DaGiac) chon.DaGiacVung.Add(new double[] { p[0], p[1], z });
                    }
                }
                else
                {
                    List<int> dsA = new List<int>(), dsB = new List<int>();       // (a) các đầu xa nhất, (b) các đầu cao nhất (rồi xa nhất)
                    foreach (int h in ungVien)
                    {
                        int s = dsA.Count == 0 ? 1 : VungTinh.SoXa(distSrc, canSrc, h, dsA[0]);
                        if (s > 0) dsA.Clear(); if (s >= 0) dsA.Add(h);
                        double dz = dsB.Count == 0 ? 1 : m.Nut[h].ZDau - m.Nut[dsB[0]].ZDau;
                        s = Math.Abs(dz) > TriSoTl.HOA ? Math.Sign(dz) : VungTinh.SoXa(distSrc, canSrc, h, dsB[0]);
                        if (s > 0) dsB.Clear(); if (s >= 0) dsB.Add(h);
                    }
                    dsXa = dsA;
                    List<string> cb, cbB; int ha, hb;
                    KetQuaMang ka = TuDongHoa(dsA, out ha, out cb);
                    chon = ka; string dongB = "(b) đầu cao nhất: cũng là đầu xa nhất";
                    if (!dsA.Contains(dsB[0]) && ka.Loi.Count == 0)
                    {
                        KetQuaMang kb = TuDongHoa(dsB, out hb, out cbB);
                        if (kb.Loi.Count > 0) { kb.Loi[0] += " (phương án (b), đầu cao nhất " + Ten(hb) + ")"; return kb; }     // không biết PB của (b) thì không lặng lẽ lấy (a)
                        KetQuaMang thua = kb;
                        if (NangHon(kb, ka)) { chon = kb; thua = ka; cb = cbB; }
                        dongB = "(b) đầu cao nhất " + Ten(hb) + PbQ(kb);
                        LayQLonHon(chon, thua);
                    }
                    if (ka.Loi.Count == 0)
                    {
                        List<string> cbC, dong = new List<string> { "(a) đầu xa nhất " + Ten(ha) + PbQ(ka), dongB }; string dongC; KetQuaMang kc = BatLoiNhat(dsA.Take(DAU_NGANG).Concat(dsB.Take(DAU_NGANG)), chon.TuHong, out dongC, out cbC);
                        if (kc != null)
                        {
                            KetQuaMang thua = kc;
                            bool lay = NangHon(kc, chon);
                            if (lay && kc.CachGiai == "b212" && chon.CachGiai == "b212") // PB của (c) hơn chỉ vì quy ước ½Q mỗi nửa vòng thì không lấy (TCVN 7336:2021 3.11): lấy vùng nặng nhất mà giải mạng cũng hơn, không có vùng nào thì giữ đầu xa nhất
                            {
                                DoiChieuMang(kc); DoiChieuMang(chon);
                                if (!MangHon(kc, chon))
                                {
                                    dongC += "; giải mạng thật thì " + SoVn.Viet(kc.PBMang, 4) + " MPa, không hơn " + SoVn.Viet(chon.PBMang, 4) + " MPa của đầu đã chọn"; NapBang();
                                    List<KeyValuePair<int, KetQuaMang>> hon = XepNang(daGiaiVung.FindAll(delegate(KeyValuePair<int, KetQuaMang> v) { return v.Value != kc && cbVung.ContainsKey(v.Key) && NangHon(v.Value, chon); })).ToList();
                                    Parallel.ForEach(hon, BanSao, delegate(KeyValuePair<int, KetQuaMang> v, ParallelLoopState st, Bo b) { if (v.Value.CachGiai == "b212") b.DoiChieuMang(v.Value); return b; }, delegate(Bo b) { });
                                    KeyValuePair<int, KetQuaMang> that = hon.Find(delegate(KeyValuePair<int, KetQuaMang> v) { return MangHon(v.Value, chon); });
                                    if (that.Value == null) { lay = false; dongC += (hon.Count > 0 ? ", " + hon.Count + " vùng khác cũng vậy" : "") + ": giữ đầu đã chọn"; }
                                    else { LayQLonHon(that.Value, kc); thua = kc = that.Value; cbC = cbVung[that.Key]; dongC += "; vùng nặng nhất mà giải mạng cũng hơn: " + Ten(that.Key) + PbQ(kc) + ", giải mạng " + SoVn.Viet(kc.PBMang, 4) + " MPa"; }
                                }
                            }
                            if (lay) { thua = chon; chon = kc; cb = cbC; }
                            LayQLonHon(chon, thua); dong.Add(dongC);
                        }
                        dong.Add("Chọn phương án PB lớn nhất; bơm lấy Qbom lớn nhất, PB lớn nhất [KBT:58].");
                        if (dong.Count > 3 || dsB[0] != ha) chon.PhuongAnDauChuDao.AddRange(dong);
                    }
                    foreach (string s in cb) Bao(s);
                    if (chon.Loi.Count == 0)
                    {
                        chon.VungChuaThu = chuaThu; chon.VungLoi = vungLoi;
                        if (hetGio) Bao("Chưa đối chiếu vùng gọn (các đầu gần nhau nhất): mạng lớn, tìm đầu bất lợi nhất đã hết giới hạn thời gian."); else chon.VungGon = TimVungGon(chon);
                    }
                }
                return Xong(chon);
            }

            // phần chung sau khi đã chọn phương án: đối chiếu giải mạng, DN chỗ tủ rẽ, áp lớn nhất, cảnh báo, nhãn lên mạng
            KetQuaMang Xong(KetQuaMang chon)
            {
                if (chon.Loi.Count > 0) return chon;
                chon.Nhom = dv.Nhom;
                if (chon.CachGiai == "b212" || rcNua) DoiChieuMang(chon);
                GhiDnTu(chon); ApLonNhat(chon); BaoNghen(chon);
                foreach (string s in dv.CanhBaoVao) chon.CanhBao.Add(s);
                foreach (string s in canhBao) if (!chon.CanhBao.Contains(s)) chon.CanhBao.Add(s);
                // nhãn lên m cho phương án được chọn
                foreach (KqNut kn in chon.Nut) if (kn.Nut >= 0 && kn.Nut < N) m.Nut[kn.Nut].Nhan = kn.Nhan;
                foreach (KqDoan kd in chon.Doan) if (kd.Doan >= 0 && m.Doan[kd.Doan].Nhan == "") m.Doan[kd.Doan].Nhan = kd.Nhan;
                return chon;
            }

            // Không có đầu phun: tủ bất lợi c* → nguồn của nó → bơm; bể theo thời gian của họng (H.2.9)
            KetQuaMang ChiHong()
            {
                KetQuaMang kq = new KetQuaMang(); double qNho;
                string l = ChuanBiHong(); if (l != "") { kq.Loi.Add(l); return kq; }
                if (!(pvt > 0)) { kq.Loi.Add("Họng nước: áp tại họng phải lớn hơn 0 (TL_HONG_P_LANG, TL_HONG_KP)."); return kq; }
                if (cStar < 0) { kq.Loi.Add("Tủ họng nước không nối nguồn nào: chọn nguồn (nút Nguồn… / PCCC_TT_NGUON)."); return kq; }
                src = nguonCStar; tuLaDau = true;
                LanNguon(); VungTinh.Dijkstra(m, src, out distSrc, out chaSrc, out canSrc);
                kq.Q1 = qvt; kq.DauHoatDong.Add(cStar);
                kq = GiaiVung(kq, kq.DauHoatDong, cStar, out qNho);
                if (kq.Loi.Count > 0) return kq;
                kq.NutNguon = src; Xong(kq);
                if (m.DauLe.Count > 0) kq.CanhBao.Add(m.DauLe.Count + " đầu phun trên bản vẽ không nối ống nào: CHỈ tính họng nước, chưa tính hệ thống tự động.");
                kq.ChiHong = true; kq.DauChuDao = -1; kq.DauHoatDong.Clear(); kq.Q1 = kq.P1 = kq.K1 = 0; kq.Itb = double.NaN;
                return kq;
            }

            static string PbQ(KetQuaMang k) { return ": PB = " + SoVn.Viet(k.PB, 4) + " MPa, Qbom = " + SoVn.Viet(k.Qbom, 3) + " l/s"; }

            // (c) đầu bất lợi nhất về thủy lực: đầu xa nhất, đầu cao nhất có thể rơi vào cụm nhánh dày (Ω nhỏ) hoặc nhánh ống to, thấp hơn vùng khác tới một nửa. Xếp mọi đầu cuối nhánh và mọi đầu nằm trên vòng (mạng nhỏ: mọi đầu) theo
            // áp ước lượng ở nguồn, giải đủ lần lượt từ nặng nhất. null = không còn đầu nào ngoài (a), (b) hoặc không vùng nào giải được
            // shortcut: dừng ở giới hạn của ChonThu hoặc VungMs, có cảnh báo; tăng VungMax, MANG_DOAN, VONG_DOAN khi cần thử hết
            const int DAU_NGANG = 8;
            // shortcut: số vùng × số tủ chung mạch quá LUOT_THU thì lượt đầu mỗi vùng chỉ thử TuThu tủ (tủ đang bất lợi, tủ nặng nhất) và tủ đi chung đường nước với vùng nhiều nhất, rồi tính lại đủ mọi tủ
            // cho VUNG_LAI vùng PB lớn nhất và vùng Qbom lớn nhất; vùng có tủ bất lợi là tủ khác nữa thì có thể bị xếp thấp, nghi thì nâng LUOT_THU
            const int VUNG_LAI = 5, LUOT_THU = 360, MANG_DOAN = 30000, VONG_DOAN = 640000;
            KetQuaMang BatLoiNhat(IEnumerable<int> daThu, int tuChon, out string dong, out List<string> cb)
            {
                dong = ""; cb = null;
                HashSet<int> bo = new HashSet<int>(daThu), cuoi; double[] uoc = UocLuong(out cuoi);
                Mang ca = new Mang(this, chung ? ungVien.Concat(dsTu.Select(delegate(KeyValuePair<double, List<int>> t) { return t.Value[0]; })).ToList() : ungVien); ca.TiaVaKhoi();
                // nhánh trên vòng được cấp từ hai phía nên đầu bất lợi có thể ở giữa nhánh, không phải đầu mút của cây đường ngắn nhất
                List<int> ds = ungVien.FindAll(delegate(int h) { return !bo.Contains(h) && (ungVien.Count <= 60 || cuoi.Contains(h) || ca.TrenVong(h)); });
                if (ds.Count == 0) ds = ungVien.FindAll(delegate(int h) { return !bo.Contains(h); });
                ds = ds.OrderByDescending(delegate(int h) { return uoc[h]; }).ToList();
                int soLoi = 0; string loi = ""; Stopwatch dongHo = Stopwatch.StartNew();
                Dictionary<int, KetQuaMang> ra = new Dictionary<int, KetQuaMang>(); Dictionary<int, List<string>> raCb = new Dictionary<int, List<string>>();
                NapBang();
                // các vùng không phụ thuộc nhau ⇒ giải song song, phát từng vùng theo đúng thứ tự xếp; trả số vùng đầu dãy đã giải
                Func<IEnumerable<int>, long, int> giai = delegate(IEnumerable<int> day, long han)
                {
                    int[] v = day.ToArray(); KetQuaMang[] r = new KetQuaMang[v.Length]; List<string>[] c = new List<string>[v.Length];
                    ParallelLoopResult lap = Parallel.ForEach(Partitioner.Create(Enumerable.Range(0, v.Length), EnumerablePartitionerOptions.NoBuffering), BanSao, delegate(int i, ParallelLoopState st, Bo b)
                    {
                        if (dongHo.ElapsedMilliseconds > han) st.Break(); else r[i] = b.Rieng(delegate { return b.TuDong(v[i]); }, out c[i]);
                        return b;
                    }, delegate(Bo b) { });
                    int so = (int)(lap.LowestBreakIteration ?? v.Length);
                    for (int i = 0; i < so; i++)
                        if (r[i].Loi.Count > 0) { if (soLoi++ == 0) loi = r[i].Loi[0]; ra.Remove(v[i]); } else { ra[v[i]] = r[i]; raCb[v[i]] = c[i]; }
                    return so;
                };
                Dictionary<int, int> doan = new Dictionary<int, int>(); foreach (int h in ds) doan[h] = DoanVong(ca, h);
                int nang = doan.Values.DefaultIfEmpty(0).Max(); bool mang = dv.LuonGiaiMang && nang > 0;
                if (mang) luotThu = MANG_DOAN / nang;
                bool gon = ThuNhanh(tuChon, Math.Min(ds.Count, VungMax)); int moiVung = gon ? TuThu + 1 : chung ? Math.Max(1, dsTu.Count) : 1;
                if (mang) vungMang = Math.Max(1, luotThu / moiVung);
                HashSet<int> lay = ChonThu(ds, ca, doan, (mang ? MANG_DOAN : VONG_DOAN) / moiVung);
                int gioiHan = lay.Count, thu = giai(ds.Where(lay.Contains), VungMs);
                foreach (bool gan in new bool[] { false, true })
                {
                    if (thu < gioiHan) break;
                    List<int> them = DoGiuaNhanh(ds, ca, lay, ra, gan); thu += giai(them, VungMs); lay.UnionWith(them); gioiHan = lay.Count;
                }
                tuThu = null;
                List<int> xep = XepNang(ra).Select(delegate(KeyValuePair<int, KetQuaMang> x) { return x.Key; }).ToList();
                if (gon && xep.Count > 0)
                {
                    int q = xep.OrderByDescending(delegate(int h) { return ra[h].Qbom; }).First();
                    xep = xep.Take(VUNG_LAI).Union(new int[] { q }).ToList(); giai(xep, long.MaxValue);
                    xep = xep.FindAll(ra.ContainsKey);
                }
                chuaThu = ds.Count - thu + soLoi; vungLoi = soLoi; hetGio = thu < gioiHan;
                if (soLoi > 0) Bao("Tìm đầu bất lợi nhất: " + soLoi + " vùng không giải được, KHÔNG so được với vùng đã chọn — " + loi);
                if (thu < ds.Count) Bao("Tìm đầu bất lợi nhất: chỉ giải đủ " + thu + " vùng nặng nhất theo ước lượng trong " + ds.Count + " đầu cuối nhánh, đầu trên vòng (giới hạn " + gioiHan + " vùng, " + VungMs / 1000 + " giây) — nghi vùng khác bất lợi hơn thì khoanh vùng tính bằng đa giác.");
                daGiaiVung.AddRange(ra); cbVung = raCb;
                if (xep.Count == 0) return null;
                int hc = xep[0]; foreach (int h in xep) if (NangHon(ra[h], ra[hc])) hc = h;
                foreach (KetQuaMang r in ra.Values) LayQLonHon(ra[hc], r);
                cb = raCb[hc]; dong = "(c) đầu bất lợi nhất về thủy lực " + Ten(hc) + " (giải đủ " + thu + " vùng)" + PbQ(ra[hc]);
                return ra[hc];
            }

            // Số vùng thử của mỗi cụm đầu có cùng khối vòng gần nhất trên đường về nguồn (mạng cụt: một cụm), theo số đoạn vòng phải giải cho một vùng: cụm nhẹ nhận trước, phần dư chuyển cho cụm nặng.
            // UocLuong dồn cả lưu lượng về một phía nên ước lượng lưới cao hơn thật nhiều: cắt chung một dãy thì lưới chiếm hết lượt, vùng ở mạng cụt hoặc vòng nhỏ nặng hơn thật lại không được thử
            HashSet<int> ChonThu(List<int> ds, Mang ca, Dictionary<int, int> doan, long soDoan)
            {
                HashSet<int> lay = new HashSet<int>();
                List<List<int>> cum = ds.GroupBy(ca.VongGan).Select(delegate(IGrouping<int, int> g) { return g.Take(VungMax).ToList(); }).OrderBy(delegate(List<int> g) { return (long)g.Count * g.Select(delegate(int h) { return doan[h]; }).FirstOrDefault(); }).ToList();
                for (int i = 0; i < cum.Count; i++)
                    if (cum[i].Count > 0)
                    {
                        int moi = doan[cum[i][0]], so = moi == 0 ? cum[i].Count : (int)Math.Min(cum[i].Count, Math.Max(1, soDoan / (cum.Count - i) / moi));
                        lay.UnionWith(cum[i].Take(so)); soDoan -= (long)so * moi;
                    }
                return lay;
            }

            // Cụm trên vòng bị cắt: ước lượng tìm đúng nhánh nặng nhưng xếp đầu mút trước, còn đầu bất lợi nằm giữa nhánh (đầu mút thấp hơn tới một nửa) ⇒ thử thêm trên nhánh của đầu nặng nhất đã giải:
            // lượt đầu rải đều cả nhánh, lượt sau (gan) các đầu sát đầu nặng nhất vừa tìm được; mỗi lượt một phần tư số vùng của cụm
            List<int> DoGiuaNhanh(List<int> ds, Mang ca, HashSet<int> lay, Dictionary<int, KetQuaMang> ra, bool gan)
            {
                List<int> kq = new List<int>();
                foreach (IGrouping<int, int> g in ds.GroupBy(ca.VongGan))
                {
                    List<int> da = g.Where(ra.ContainsKey).ToList(); if (g.Key < 0 || da.Count == 0) continue;
                    int nang = da.OrderByDescending(delegate(int h) { return ra[h].PB; }).First(); List<int> nhanh = ca.NhanhVong(nang, g.Key);
                    Func<int, int> viTri = delegate(int h) { return nhanh.IndexOf(ca.NutVong(h, g.Key)); };
                    List<int> d = g.Where(delegate(int h) { return !lay.Contains(h) && viTri(h) >= 0; }).OrderBy(delegate(int h) { return gan ? Math.Abs(viTri(h) - viTri(nang)) : viTri(h); }).ToList();
                    int so = Math.Min(d.Count, Math.Max(1, da.Count / 4));
                    for (int i = 0; i < so; i++) kq.Add(d[gan ? i : (2 * i + 1) * d.Count / (2 * so)]);
                }
                return kq;
            }

            // các nút trên đường ngắn nhất từ h về nguồn, kể cả hai mút
            HashSet<int> DuongVe(int h) { HashSet<int> kq = new HashSet<int> { src }; for (int v = h; v != src; v = m.Doan[chaSrc[v]].Khac(v)) kq.Add(v); return kq; }

            // số đoạn vòng phải giải khi vùng tính lấy từ đầu h; chung mạch thì kể cả vòng trên đường tới tủ (tủ nặng nhất)
            int DoanVong(Mang ca, int h)
            {
                return chung && dsTu.Count > 0 ? dsTu.Max(delegate(KeyValuePair<double, List<int>> t) { return ca.DoanVong(h, t.Value[0]); }) : ca.DoanVong(h);
            }

            // Vùng gọn quanh các đầu nặng nhất: đầu lấy vùng và đầu q nhỏ nhất của GON_VUNG vùng C07 có PB lớn nhất (vùng bằng PB nhau thì lấy hết, chọn một vùng là theo cách vẽ).
            // Chỉ để đối chiếu nên không đụng PB, Qbom của chon. null = không vùng gọn nào đòi hơn
            // shortcut: tối đa GON_GOC đầu gốc; nhiều tủ chung mạch thì lượt đầu có thể chỉ thử vài tủ như BatLoiNhat, rồi tính đủ mọi tủ cho vùng nặng nhất; nâng các số này khi cần dò kỹ hơn
            const int GON_VUNG = 3, GON_GOC = 12;
            KetQuaMang TimVungGon(KetQuaMang chon)
            {
                List<int> goc = new List<int>(); int dem = 0; double pb = 0;
                foreach (KeyValuePair<int, KetQuaMang> v in XepNang(daGiaiVung))
                {
                    if (dem++ >= GON_VUNG && v.Value.PB < pb - HOA_KQ) break;
                    pb = v.Value.PB; goc.Add(v.Key);
                    List<KqNut> dau = v.Value.Nut.FindAll(delegate(KqNut n) { return v.Value.DauHoatDong.Contains(n.Nut); }); double qMin = dau.Min(delegate(KqNut n) { return n.QDau; });
                    foreach (KqNut n in dau) if (n.QDau <= qMin * (1 + 1e-6)) goc.Add(n.Nut);
                }
                int soLoi = 0; string loi = ""; NapBang();
                Func<IEnumerable<int>, List<KeyValuePair<int, KetQuaMang>>> giai = delegate(IEnumerable<int> day)
                {
                    int[] h = day.ToArray(); KetQuaMang[] r = new KetQuaMang[h.Length];
                    Parallel.For(0, h.Length, BanSao, delegate(int i, ParallelLoopState st, Bo b) { List<string> bo; r[i] = b.Rieng(delegate { return b.TuDong(h[i], true); }, out bo); return b; }, delegate(Bo b) { });
                    foreach (KetQuaMang x in r) if (x.Loi.Count > 0 && soLoi++ == 0) loi = x.Loi[0];
                    return Enumerable.Range(0, h.Length).Where(delegate(int i) { return r[i].Loi.Count == 0; }).Select(delegate(int i) { return new KeyValuePair<int, KetQuaMang>(h[i], r[i]); }).ToList();
                };
                // vùng đòi PB lớn nhất; không vùng nào đòi PB hơn chon thì vùng đòi Qbom lớn nhất
                Func<List<KeyValuePair<int, KetQuaMang>>, KeyValuePair<int, KetQuaMang>> nang = delegate(List<KeyValuePair<int, KetQuaMang>> ds)
                {
                    KeyValuePair<int, KetQuaMang> p = ds[0], q = ds[0];
                    foreach (KeyValuePair<int, KetQuaMang> x in ds) { if (Hon(x.Value.PB, p.Value.PB, x.Value.Qbom, p.Value.Qbom)) p = x; if (Hon(x.Value.Qbom, q.Value.Qbom, x.Value.PB, q.Value.PB)) q = x; }
                    return p.Value.PB > chon.PB + HOA_KQ ? p : q;
                };
                bool gon = ThuNhanh(chon.TuHong, GON_GOC);
                List<KeyValuePair<int, KetQuaMang>> ra = giai(goc.Distinct().Take(Math.Min(GON_GOC, vungMang)));
                tuThu = null;
                if (gon && ra.Count > 0) { int h = nang(ra).Key; ra.RemoveAll(delegate(KeyValuePair<int, KetQuaMang> x) { return x.Key == h; }); ra.AddRange(giai(new int[] { h })); }
                if (soLoi > 0) Bao("Đối chiếu vùng gọn: " + soLoi + " vùng không giải được, bỏ qua — " + loi);
                if (ra.Count == 0) return null;
                KetQuaMang tot = nang(ra).Value;
                foreach (KeyValuePair<int, KetQuaMang> x in ra) LayQLonHon(tot, x.Value);
                return tot.PB > chon.PB + HOA_KQ || tot.Qbom > chon.Qbom + HOA_KQ ? tot : null;
            }

            // cho một luồng: phần trạng thái đổi trong lúc giải là của riêng, mạng và số liệu vào dùng chung chỉ đọc
            Bo BanSao()
            {
                Bo b = (Bo)MemberwiseClone(); b.canhBao = new List<string>(canhBao); b.daBao = new HashSet<string>(daBao);
                b.daQuy = new Dictionary<string, KeyValuePair<List<int>, Mang.KhoiQuy>>();
                return b;
            }

            // áp ước lượng ở nguồn khi vùng tính lấy từ mỗi đầu, chỉ để XẾP: đi cây đường ngắn nhất, mỗi đoạn mang min(số đầu cùng tầng phía sau; số đầu của vùng) × q1
            // cuoi: các đầu không còn đầu nào phía sau trên cây đó. Đếm ống nối vào đầu thì bỏ sót nhánh vẽ dư qua đầu cuối và nhánh nối hai ống chính
            double[] UocLuong(out HashSet<int> cuoi)
            {
                double[] uoc = new double[N]; cuoi = new HashSet<int>();
                foreach (IGrouping<int, int> tang in ungVien.GroupBy(delegate(int h) { return m.Nut[h].Tang; }))
                {
                    double[] buoc = VungTinh.BuocDau(m, tang.ToList()), p = new double[N]; int[] dem = new int[N];
                    double q1 = !double.IsNaN(dv.Q1) ? dv.Q1 : buoc[0] * buoc[1] * dv.I, soDau = Math.Ceiling(Math.Max(SCan / (buoc[0] * buoc[1]), dv.Qmin * (SCan / dv.Smin) / q1));
                    foreach (int h in tang) dem[h] = 1;
                    for (int i = xaDan.Count - 1; i > 0; i--) dem[m.Doan[chaSrc[xaDan[i]]].Khac(xaDan[i])] += dem[xaDan[i]];
                    for (int i = 1; i < xaDan.Count; i++)
                    {
                        int v = xaDan[i], s = chaSrc[v]; double q = Math.Min(dem[v], soDau) * q1;
                        p[v] = p[m.Doan[s].Khac(v)] + XemOng(s).a * q * q;
                    }
                    foreach (int h in tang) { if (dem[h] == 1) cuoi.Add(h); uoc[h] = p[h] + q1 * q1 / (KDau(h) * KDau(h)) + m.Nut[h].ZDau / TriSoTl.M_MPA; }
                }
                return uoc;
            }

            void BaoKhac(int hSao, int h0)
            {
                if (hSao != h0) Bao("Thông tin: đầu bất lợi về thủy lực " + Ten(hSao) + " khác đầu " + (dsXa == null || dsXa.Contains(h0) ? "xa nhất " : "lấy vùng ") + Ten(h0) + " (B.3.4).");
            }

            // bằng PB (họng riêng quyết định) thì theo PB_sp: người dùng tách bơm sẽ lấy số đó
            // Bằng cả hai thì lấy vùng có nhiều khoảng cách đầu sai hơn (K13): lấy theo thứ tự nút thì cắt ống khác đi là K13 đổi giữa ĐẠT và KHÔNG ĐẠT
            bool NangHon(KetQuaMang a, KetQuaMang b)
            {
                if (Hon(a.PB, b.PB, a.PBSp, b.PBSp + HOA_KQ)) return true;
                return !Hon(b.PB, a.PB, b.PBSp, a.PBSp + HOA_KQ) && VungTinh.KiemKhoangCach(m, a.DauHoatDong, dv.LMax).Count > VungTinh.KiemKhoangCach(m, b.DauHoatDong, dv.LMax).Count;
            }

            // giải mạng cũng nặng hơn; không giải được mạng thì coi là hơn
            static bool MangHon(KetQuaMang a, KetQuaMang b) { return double.IsNaN(a.PBMang) || double.IsNaN(b.PBMang) || Hon(a.PBMang, b.PBMang, a.PBSpMang, b.PBSpMang + HOA_KQ); }

            // nặng nhất trước, làm tròn để nhiễu số thực không xếp thay cho PB_sp
            static IEnumerable<KeyValuePair<int, KetQuaMang>> XepNang(IEnumerable<KeyValuePair<int, KetQuaMang>> v)
            {
                return v.OrderByDescending(delegate(KeyValuePair<int, KetQuaMang> x) { return Math.Round(x.Value.PB, 8); }).ThenByDescending(delegate(KeyValuePair<int, KetQuaMang> x) { return Math.Round(x.Value.PBSp, 8); });
            }

            // K19: ½ Q mỗi nửa vòng là QUY ƯỚC (#14), lệch phân lưu thật về cả hai phía ⇒ giải mạng thêm, cùng vùng. Tủ bất lợi theo giải mạng có khi là tủ khác ⇒ giải với từng tủ chung mạch, lấy PB lớn nhất;
            // Q_CT so ở tủ đã chọn
            void DoiChieuMang(KetQuaMang chon)
            {
                if (rcNua && double.IsNaN(rcMang)) { chon.LoiMang = "mạch họng riêng: giải mạng không ra"; return; }
                double rc = rCStar; if (rcNua) rCStar = rcMang;
                List<int> cacTu = new List<int>();
                if (chung && !tuAo) foreach (KeyValuePair<double, List<int>> t in dsTu) cacTu.Add(t.Value[0]); else cacTu.Add(cStar);
                foreach (int tu in cacTu)
                {
                    cStar = tu;
                    List<string> bo;
                    KetQuaMang r = Rieng(delegate
                    {
                        KetQuaMang k = Sao(chon); k.CachGiai = "giai_mang";
                        Mang am = new Mang(this, chon.DauHoatDong); string l = am.TiaVaKhoi();
                        if (l != "") { k.Loi.Add(l); return k; }
                        return am.GiaiToanMang(k, chon.DauChuDao);
                    }, out bo);
                    if (r.Loi.Count > 0) { chon.LoiMang = r.Loi[0]; chon.PBMang = chon.QctMang = double.NaN; break; }
                    if (cacTu.Count == 1 || tu == chon.TuHong) chon.QctMang = r.Qct;
                    if (!(r.PB <= chon.PBMang)) { chon.PBMang = r.PB; chon.PBSpMang = r.PBSp; chon.TuMang = cacTu.Count == 1 || tu == chon.TuHong ? "" : Ten(tu); }      // PBMang ban đầu NaN
                }
                rCStar = rc; if (chung && !tuAo) cStar = chon.TuHong;
            }

            const double HOA_KQ = 1e-9;      // MPa, l/s: hai kết quả lệch nhau không quá mức này là bằng nhau (nhiễu số thực)
            // a lớn hơn b; bằng nhau thì xét a2, b2
            static bool Hon(double a, double b, double a2, double b2) { return a > b + HOA_KQ || (a > b - HOA_KQ && a2 > b2); }

            // bơm lấy Q lớn nhất, H lớn nhất của các phương án [KBT:58]. VungQ luôn trỏ thẳng tới vùng cho Q đó (vùng ấy không có VungQ nữa); cùng tập đầu với chon thì null
            static void LayQLonHon(KetQuaMang chon, KetQuaMang kia)
            {
                KetQuaMang q = kia.VungQ ?? kia; bool cung = new HashSet<int>(q.DauHoatDong).SetEquals(chon.DauHoatDong);
                // Q bằng nhau: chính vùng đã chọn, rồi vùng PB lớn hơn — không theo thứ tự thử
                if (Hon(q.Qbom, chon.Qbom, cung ? 1 : chon.VungQ == null ? 0 : q.PB - chon.VungQ.PB, 0)) chon.VungQ = cung ? null : q;
                if (kia.Qbom <= chon.Qbom) return;
                chon.Qbom = kia.Qbom; chon.WBe = Math.Max(chon.WBe, kia.WBe); chon.NhanhQbom = kia.NhanhQbom;
            }

            string Ten(int v) { NutMang n = m.Nut[v]; return n.Handle != "" ? "(handle " + n.Handle + ")" : "(nút tại " + SoVn.VietGon(n.X, 2) + "; " + SoVn.VietGon(n.Y, 2) + " m)"; }

            void LanNguon()
            {
                noiSp = new bool[N];
                Queue<int> q = new Queue<int>();
                noiSp[src] = true; q.Enqueue(src);
                while (q.Count > 0)
                {
                    int u = q.Dequeue();
                    foreach (int s in m.Nut[u].Ke) { int v = m.Doan[s].Khac(u); if (!noiSp[v]) { noiSp[v] = true; q.Enqueue(v); } }
                }
            }

            // ---------- ống ----------
            bool NapBang()
            {
                if (bangDaNap) return bangLoi == "";
                bangDaNap = true;
                try { Bang7336.Nap(null); }
                catch (Exception ex) { bangLoi = ex.Message; }
                return bangLoi == "";
            }

            Ong TraOng(int dn, double ktGhiDe, double L, string ten)
            {
                Ong o = new Ong(); o.Dn = dn;
                if (dn <= 0) { o.Loi = "Đoạn thiếu DN: " + ten + " — nhập ở thẻ Đoạn ống hoặc PCCC_TT_GAN Dn."; return o; }
                if (dv.DungA)
                {
                    if (!NapBang()) { o.Loi = "Không đọc được Bảng B.1: " + bangLoi; return o; }
                    HangB1 h = Bang7336.B1(dn);
                    if (h == null) { o.Loi = "DN" + dn + " không có trong Bảng B.1 (TCVN 7336:2021): " + ten; return o; }
                    int cot = Math.Max(0, Math.Min(2, dv.CotNham));
                    if (h.A == null || cot >= h.A.Length || double.IsNaN(h.A[cot])) { o.Loi = "Ô \"-\" của Bảng B.1 (DN" + dn + ", cột độ nhám " + (cot == 0 ? "lớn nhất" : cot == 1 ? "vừa" : "nhỏ nhất") + "): chọn độ nhám khác hoặc dùng K_T Bảng B.2 — " + ten; return o; }
                    o.A = h.A[cot]; o.d = h.DTinh; o.a = o.A * L / 100.0;     // B.2.5: P = A·Q²·L/100
                    return o;
                }
                HangB2 hb;
                if (!dv.HangOng.TryGetValue(dn, out hb) || hb == null)
                {
                    if (!NapBang()) { if (double.IsNaN(ktGhiDe)) { o.Loi = "Không đọc được Bảng B.2: " + bangLoi; return o; } hb = null; }
                    else
                    {
                        string cb;
                        hb = Bang7336.OngTheoDn(dv.LoaiOng, dn, out cb);
                        if (!string.IsNullOrEmpty(cb)) o.Cb = cb;      // nơi DÙNG ống mới báo
                    }
                }
                if (!double.IsNaN(ktGhiDe)) { o.Kt = ktGhiDe; o.d = hb != null ? hb.DTrong() : dn; }
                else
                {
                    if (hb == null) { o.Loi = "DN" + dn + " không có ở cả hai loại ống của Bảng B.2 (TCVN 7336:2021): " + ten; return o; }
                    o.Kt = hb.Kt; o.d = hb.DTrong();
                }
                if (!(o.Kt > 0)) { o.Loi = "K_T không hợp lệ cho DN" + dn + ": " + ten; return o; }
                o.a = L / (100.0 * o.Kt);                                      // B.2.5: P = Q²·L/(100·K_T)
                return o;
            }

            Ong OngCua(int s)
            {
                Ong o = XemOng(s);
                if (o.Cb != "") Bao(o.Cb);     // tra lần đầu trong phương án đã bỏ (Rieng) thì cảnh báo của ống vẫn phải còn ở phương án sau
                return o;
            }

            bool LaAo(int s) { return m.Doan[s].Khoa == MangOng.KHOA_NGUON_AO; }

            // như OngCua nhưng không báo: dò đường qua cả những ống cuối cùng không dùng
            Ong XemOng(int s)
            {
                if (ongDoan[s] == null)
                {
                    DoanMang d = m.Doan[s];
                    if (LaAo(s)) { Ong ao = new Ong(); ao.Dn = d.Dn; ao.d = d.Dn; ao.a = 1e-12; return ongDoan[s] = ao; }      // ống góp giữa hai nguồn: tổn thất coi như 0
                    ongDoan[s] = TraOng(d.Dn, d.KtGhiDe, d.L, "đoạn " + (d.Khoa != "" ? d.Khoa : d.Id.ToString()) + " tầng " + TenTang(m.Nut[d.Tu].Tang));
                }
                return ongDoan[s];
            }

            string TenTang(int chi)
            {
                foreach (TangQuet t in m.Tang) if (t.Chi == chi) return t.Ten;
                return (chi + 1).ToString();
            }

            bool LaDung(int s)
            {
                DoanMang d = m.Doan[s];
                return d.OngDung || Math.Abs(m.Nut[d.Tu].Z - m.Nut[d.Toi].Z) >= TriSoTl.TI_LE_DUNG * d.L;
            }

            double KDau(int v) { if (tuLaDau) return qvt / Math.Sqrt(pvt); double k = m.Nut[v].K; return k > 0 ? k : dv.KMacDinh; }
            string CcDau { get { return tuLaDau ? CC_TU : CC_B22; } }
            double P0(int v) { NutMang n = m.Nut[v]; return (n.ZDau - n.Z) / TriSoTl.M_MPA; }

            // ---------- họng ----------
            string ChuanBiHong()
            {
                hg = dv.Hong;
                if (hg == null) return "";
                chung = !hg.Rieng && !chiHong;
                qvt = hg.SoTia * hg.QTia;
                pvt = HongBom.PvtTaiTu(hg);
                if (!(qvt > 0)) return "Họng nước: số tia / lưu lượng lăng chưa có (TL_HONG_SO_TIA, TL_HONG_Q_TIA).";
                if (double.IsNaN(pvt)) return "Họng nước: áp tại họng chưa tính được (TL_HONG_P_LANG, TL_HONG_KP).";
                // R_c = PVT + Σ(a·QVT² + dz) trên đường c → nguồn của nó (qua vòng: Mang.MaHong). Họng riêng: tủ bất lợi c* = argmax PB_VT (HoanTat) — các mạch khác cao độ nguồn, khác tổn
                // thất cục bộ nên R_c không đủ; chung mạch: MoiTu chọn theo PB
                List<int> nguon = new List<int>(); double vtStar = double.NegativeInfinity, vtNua = double.NegativeInfinity, vtNuaStar = 0, rNua = 0; int tuNua = -1;
                if (src >= 0) nguon.Add(src); if (!chung) nguon.AddRange(m.NutNguonHong);
                foreach (int ng in nguon)
                {
                    double[] dist; int[] cha;
                    VungTinh.Dijkstra(m, ng, out dist, out cha);
                    bool[] noi = dist.Select(delegate(double x) { return !double.IsInfinity(x); }).ToArray();
                    foreach (NutMang n in m.Nut)
                    {
                        if (n.Loai != LoaiNut.Hong || double.IsInfinity(dist[n.Id])) continue;
                        tuNoi.Add(n.Id);
                        List<int> duong = new List<int>();
                        for (int v = n.Id; v >= 0; v = cha[v] < 0 ? -1 : m.Doan[cha[v]].Khac(v)) { duong.Add(v); if (v == ng) break; }
                        double r = pvt, ma = 0;
                        for (int i = 0; i + 1 < duong.Count; i++)
                        {
                            int s = DoanGiua(duong[i], duong[i + 1]);
                            Ong o = OngCua(s);
                            // tủ nối nguồn mà không tính được R_c ⇒ argmax c* không xác định (4.7.2) ⇒ lỗi chặn (4.9), không bỏ tủ im lặng
                            if (o.Loi != "") return o.Loi + " (đường tủ " + Ten(n.Id) + ")";
                            ma += o.a * qvt * qvt;
                            r += o.a * qvt * qvt + (m.Nut[duong[i]].Z - m.Nut[duong[i + 1]].Z) / TriSoTl.M_MPA;
                        }
                        double rTh = r, maNua = ma; string thay = SoVn.Viet(ma, 5), chonTheo = ""; bool nua = false;
                        if (!chung)
                        {
                            Mang am = new Mang(this, new List<int> { n.Id }, ng, noi); am.TiaVaKhoi();
                            if (am.SoKhoiVong > 0)
                            {
                                double maDung, maThat, dz = (n.Z - m.Nut[ng].Z) / TriSoTl.M_MPA; string l = am.MaHong(out maDung, out maThat, out thay);
                                if (l != "") return l + " (đường tủ " + Ten(n.Id) + ")";
                                nua = !dv.LuonGiaiMang; maNua = maDung; ma = double.IsNaN(maThat) ? maDung : maThat; r = pvt + maDung + dz; rTh = pvt + ma + dz;
                                if (nua && !double.IsNaN(maThat)) chonTheo = "; tủ bất lợi chọn theo giải mạng, cả đường mất " + SoVn.Viet(maThat, 5);
                            }
                        }
                        double vt = rTh + HongBom.CucBo(dv, ma) + m.Nut[ng].Z / TriSoTl.M_MPA;      // PB_VT bỏ phần như nhau ở mọi tủ (về bơm, Z_B, P_H)
                        double vtN = r + HongBom.CucBo(dv, maNua) + m.Nut[ng].Z / TriSoTl.M_MPA;      // cùng số đó theo ½ QVT
                        if (vtN > vtNua) { vtNua = vtN; tuNua = n.Id; rNua = r; }
                        if (vt > vtStar)
                        {
                            vtNuaStar = vtN;
                            cStar = n.Id; rCStar = r; nguonCStar = ng; vtStar = vt; rcNua = nua; rcMang = nua && chonTheo == "" ? double.NaN : rTh;
                            thayRc = SoVn.Viet(pvt, 5) + " + " + thay + " + (" + SoVn.VietGon(n.Z, 3) + " − " + SoVn.VietGon(m.Nut[ng].Z, 3) + ")/100" + chonTheo;
                        }
                        if (ng == src && !chiHong) dsTu.Add(new KeyValuePair<double, List<int>>(vt, duong));
                    }
                }
                if (rcNua && vtNua > vtNuaStar + TriSoTl.HOA) thayRc += "; theo ½ QVT thì tủ " + Ten(tuNua) + " cần " + SoVn.Viet(rNua, 5) + ", nhưng theo giải mạng không hơn tủ này";
                dsTu.Sort(delegate(KeyValuePair<double, List<int>> a, KeyValuePair<double, List<int>> b) { int s = b.Key.CompareTo(a.Key); return s != 0 ? s : a.Value[0].CompareTo(b.Value[0]); });
                bool coTuTrenBanVe = false; List<string> roi = new List<string>();
                foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.Hong) { coTuTrenBanVe = true; if (!tuNoi.Contains(n.Id)) roi.Add(Ten(n.Id)); }
                if (cStar >= 0 && roi.Count > 0) Bao(roi.Count + " tủ họng không nối " + (chung ? "nguồn sprinkler" : "nguồn nào") + ", KHÔNG được tính: " + KeTen(roi) + " (nối ống hoặc chọn lại nguồn).");
                if (cStar < 0)
                {
                    tuAo = true;
                    if (coTuTrenBanVe) Bao("Tủ họng trên bản vẽ không nối nguồn nào: tính tủ ảo tại nguồn.");
                    if (hg.LNhanh > 0)
                    {
                        Ong o = TraOng(hg.Dn, double.NaN, hg.LNhanh, "ống nhánh họng (TL_HONG_L_NHANH)");
                        if (o.Loi != "") return o.Loi;
                        if (o.Cb != "") Bao(o.Cb);
                        aNhanhAo = o.a;
                    }
                    rCStar = pvt + aNhanhAo * qvt * qvt + hg.DzNguon / TriSoTl.M_MPA;
                    thayRc = SoVn.Viet(pvt, 5) + " + " + SoVn.Viet(aNhanhAo * qvt * qvt, 5) + " + (" + SoVn.VietGon(hg.DzNguon, 3) + ")/100";
                }
                return "";
            }

            int DoanGiua(int u, int v)
            {
                foreach (int s in m.Nut[u].Ke) if (m.Doan[s].Khac(u) == v) return s;
                return -1;
            }

            // diện tích vùng tính phải đủ: S, hoặc diện tích thực người dùng khai khi nhỏ hơn S (TL_STT_THUC, Bảng 1 CHÚ THÍCH 5)
            double SCan { get { return dv.SttThuc > 0 && dv.SttThuc < dv.Smin ? dv.SttThuc : dv.Smin; } }

            // ---------- vùng tự động (C07) ----------
            List<int> CungTang(int h0) { return ungVien.FindAll(delegate(int h) { return m.Nut[h].Tang == m.Nut[h0].Tang; }); }

            // ds: các đầu chủ đạo ngang nhau (cùng xa, cùng cỡ ống: nhà đối xứng). Vùng hai phía khác nhau (thiếu nhánh, khác K…) thì tính từng đầu, lấy PB lớn nhất: chọn theo toạ độ thì nhà lật gương cho kết quả khác
            KetQuaMang TuDongHoa(List<int> ds, out int h0, out List<string> cb)
            {
                KetQuaMang tot = null; cb = null; h0 = ds[0]; List<string> dong = new List<string>();
                foreach (int h in ds.Take(DAU_NGANG))      // shortcut: quá 8 đầu ngang nhau (lưới đều) thì chỉ thử 8 đầu đầu tiên, đủ cho nhà đối xứng hai trục
                {
                    List<string> c; KetQuaMang r = Rieng(delegate { return TuDong(h); }, out c);
                    if (r.Loi.Count > 0) { h0 = h; cb = c; return r; }
                    daGiaiVung.Add(new KeyValuePair<int, KetQuaMang>(h, r));
                    dong.Add(Ten(h) + ": PB = " + SoVn.Viet(r.PB, 4) + " MPa, Qbom = " + SoVn.Viet(r.Qbom, 3) + " l/s");
                    KetQuaMang thua = r;
                    if (tot == null || NangHon(r, tot)) { thua = tot; tot = r; h0 = h; cb = c; }
                    if (thua != null) LayQLonHon(tot, thua);
                }
                if (dong.Count > 1) tot.PhuongAnDauChuDao.Add(dong.Count + " đầu xa như nhau — " + string.Join("; ", dong.ToArray()) + ". Chọn " + Ten(h0) + " (PB lớn nhất).");
                return tot;
            }

            // Vùng = lấy dần từng đầu theo C07 tới khi đủ S và đủ Q_yc. Đầu hoà nhau (hai phía chữ T, hai nửa vòng): lấy đầu nào trước cũng đúng C07 ⇒ thử MỌI cách lấy, giữ PB lớn nhất.
            // Chọn theo thứ tự vẽ thì nhà xoay, lật gương ra PB khác (tới 74 %)
            // gon: lấy đầu theo thứ tự gần dần của vùng gọn thay cho C07, mọi bước sau như nhau
            KetQuaMang TuDong(int h0, bool gon = false)
            {
                Dictionary<string, double> daDo = new Dictionary<string, double>();
                List<int> nhom = new List<int>(), O = gon ? VungTinh.ThuTuGan(m, h0, CungTang(h0), distSrc, canSrc, nhom) : VungTinh.ThuTuC07(m, h0, CungTang(h0), src, nhom);
                string cbBuoc; double[] buoc = VungTinh.BuocDau(m, O, out cbBuoc);
                if (cbBuoc != "") Bao(cbBuoc);   // Stt, Ω, q1 dùng 3 m tạm ⇒ phải vào kq.CanhBao (thuyết minh, dòng KQ)
                int lo = 1, hi = O.Count; double sMin = SCan - TriSoTl.HOA;
                if (VungTinh.DienTichO(m, O, buoc[0], buoc[1], buoc[2]) < sMin) lo = O.Count;
                else
                    while (lo < hi)
                    {
                        int mid = (lo + hi) / 2;
                        if (VungTinh.DienTichO(m, O.GetRange(0, mid), buoc[0], buoc[1], buoc[2]) >= sMin) hi = mid; else lo = mid + 1;
                    }
                return MoiTu(h0, delegate
                {
                    List<KetQuaMang> ds = new List<KetQuaMang>(); List<List<string>> dsCb = new List<List<string>>();
                    // cho: các cách lấy còn thiếu S hoặc thiếu Q (vị trí trong O, tăng dần). Nhóm có đầu thứ lo là nhóm đầu tiên có thể chỉ lấy một phần
                    List<List<int>> cho = new List<List<int>> { Enumerable.Range(0, nhom[lo - 1]).ToList() };
                    for (int n = nhom[lo - 1]; cho.Count > 0; n++)
                    {
                        List<List<int>> moi = new List<List<int>>(); HashSet<string> da = new HashSet<string>();
                        foreach (List<int> c in cho)
                            for (int i = nhom[n]; i < O.Count && nhom[i] == nhom[n] && da.Count < CACH_MAX; i++)
                            {
                                List<int> t = new List<int>(c); t.Add(i); t.Sort();
                                if (c.Contains(i) || !da.Add(string.Join(" ", t.Skip(nhom[n])))) continue;
                                List<int> H = t.ConvertAll(delegate(int x) { return O[x]; });
                                double stt, qNho = 0; List<string> cb; string kh = string.Join(" ", t); bool noi = n + 1 < O.Count;
                                if (!daDo.TryGetValue(kh, out stt)) daDo[kh] = stt = VungTinh.DienTichO(m, H, buoc[0], buoc[1], buoc[2]);
                                if (stt < sMin && noi) { moi.Add(t); continue; }
                                KetQuaMang r = Rieng(delegate { return GiaiMotTu(H, h0, stt, buoc, out qNho, noi); }, out cb);
                                if (r.Loi.Count > 0) return r;
                                if (qNho < r.Qyc - 1e-12 && noi) { moi.Add(t); continue; }
                                ds.Add(r); dsCb.Add(cb);
                            }
                        cho = moi;
                    }
                    KetQuaMang tot = ds[0], q = tot;
                    foreach (KetQuaMang r in ds) { if (NangHon(r, tot)) tot = r; if (r.Qbom > q.Qbom) q = r; }
                    foreach (string s in dsCb[ds.IndexOf(tot)]) Bao(s);      // cách lấy đã bỏ thì bỏ luôn cảnh báo của nó
                    if (ds.Exists(delegate(KetQuaMang r) { return Math.Abs(r.PB - tot.PB) > 1e-9 || Math.Abs(r.Qbom - tot.Qbom) > 1e-9; }))
                        tot.PhuongAnDauChuDao.Add("Hàng cuối của vùng chỉ lấy một phần các đầu ngang nhau (cùng khoảng cách, cùng cỡ ống): " + ds.Count + " cách lấy — " + Ke(ds, q, "cách", delegate { return ""; }) + ". Chọn PB lớn nhất.");
                    LayQLonHon(tot, q);
                    foreach (KetQuaMang r in new KetQuaMang[] { tot, q }.Distinct())      // q có thể là VungQ: cũng cần khoanh
                        foreach (double[] p in VungTinh.BaoLoiO(m, r.DauHoatDong, buoc[0], buoc[1], buoc[2])) r.DaGiacVung.Add(new double[] { p[0], p[1], m.Nut[r.DauChuDao].ZDau });
                    return tot;
                });
            }
            // shortcut: mỗi bước xét tối đa 70 cách lấy, đủ MỌI cách ở nhóm tới 8 đầu ngang nhau; lưới đều nhiều vòng có nhóm lớn hơn thì nâng số này (thời gian tăng theo)
            const int CACH_MAX = 70;

            // PB giảm dần: 6 phương án đầu và phương án có Qbom lớn nhất (q)
            static string Ke(List<KetQuaMang> ds, KetQuaMang q, string loai, Func<KetQuaMang, string> ten)
            {
                List<string> dong = new List<string>();
                foreach (KetQuaMang r in ds.OrderByDescending(delegate(KetQuaMang x) { return x.PB; }))
                    if (dong.Count < 6 || ReferenceEquals(r, q)) dong.Add(ten(r) + "PB = " + SoVn.Viet(r.PB, 4) + " MPa, Qbom = " + SoVn.Viet(r.Qbom, 3) + " l/s");
                if (ds.Count > dong.Count) dong.Add("… " + (ds.Count - dong.Count) + " " + loai + " còn lại PB, Qbom không lớn hơn");
                return string.Join("; ", dong);
            }

            // ==================== từng tủ họng ====================
            // Họng chung mạch: mỗi tủ là MỘT trường hợp tính đủ (vùng tự động: số đầu riêng của nó). Ống từ nút rẽ về nguồn mang Q_sprinkler + QVT nên cột áp chỉ có QVT không đủ để chọn
            // ⇒ tủ bất lợi c* = tủ cho PB LỚN NHẤT; bơm lấy Qbom lớn nhất của mọi trường hợp [KBT:58]
            // shortcut: mỗi tủ giải lại trọn vùng (320 tủ, vùng nới 11 → 26 đầu ≈ 5 s); cần nhanh hơn thì chỉ giải tủ có nhánh nặng nhất trong các tủ cùng nút rẽ j
            KetQuaMang MoiTu(int h0, Func<KetQuaMang> giai)
            {
                if (!chung || dsTu.Count <= 1) return giai();
                List<KetQuaMang> ds = new List<KetQuaMang>(); List<List<string>> dsCb = new List<List<string>>();
                foreach (KeyValuePair<double, List<int>> t in tuThu == null ? dsTu : tuThu.Union(new KeyValuePair<double, List<int>>[] { TuCungDuong(h0) }))
                {
                    cStar = t.Value[0];
                    List<string> cb; KetQuaMang r = Rieng(giai, out cb);
                    if (r.Loi.Count > 0) { r.Loi[0] += " (khi lấy nước ở tủ " + Ten(cStar) + ")"; return r; }
                    ds.Add(r); dsCb.Add(cb);
                }
                KetQuaMang tot = ds[0], q; bool khacN = false;
                foreach (KetQuaMang r in ds) if (r.PB > tot.PB) tot = r;
                q = tot; foreach (KetQuaMang r in ds) { if (r.Qbom > q.Qbom) q = r; if (r.N != tot.N) khacN = true; }
                foreach (string s in dsCb[ds.IndexOf(tot)]) Bao(s);
                string dong = Ke(ds, q, "tủ", delegate(KetQuaMang r) { return Ten(r.TuHong) + (khacN ? ", vùng " + r.N + " đầu: " : " "); });
                LayQLonHon(tot, q);
                cStar = tot.TuHong;
                tot.PhuongAnDauChuDao.Add("Tủ họng bất lợi: thử lấy nước ở từng tủ — " + dong + ". Chọn tủ " + Ten(tot.TuHong) + " (PB lớn nhất); bơm lấy Qbom lớn nhất, PB lớn nhất [KBT:58].");
                return tot;
            }

            // bật lượt thử nhanh (tuThu) khi thử đủ mọi tủ cho soVung vùng thì quá luotThu lượt giải; người gọi đặt lại tuThu = null
            bool ThuNhanh(int tuChon, int soVung)
            {
                if (!chung || dsTu.Count <= TuThu || dsTu.Count * soVung <= luotThu) return false;
                tuThu = dsTu.OrderByDescending(delegate(KeyValuePair<double, List<int>> t) { return t.Value[0] == tuChon; }).Take(TuThu).ToList();
                return true;
            }

            // tủ có đoạn đi chung với đường nước của đầu h0 mất áp nhiều nhất: ống chung mang cả hai lưu lượng nên tủ này dễ bất lợi nhất cho vùng quanh h0; bằng nhau thì tủ nặng hơn (đứng trước trong dsTu)
            KeyValuePair<double, List<int>> TuCungDuong(int h0)
            {
                HashSet<int> duong = DuongVe(h0);
                KeyValuePair<double, List<int>> tot = dsTu[0]; double aTot = 0;
                foreach (KeyValuePair<double, List<int>> t in dsTu)
                {
                    double a = 0;
                    for (int i = t.Value.Count - 2; i >= 0 && duong.Contains(t.Value[i]); i--) a += XemOng(chaSrc[t.Value[i]]).a;
                    if (a > aTot) { aTot = a; tot = t; }
                }
                return tot;
            }

            static string Ngoac(double x) { return x < 0 ? "(" + SoVn.Viet(x, 5) + ")" : SoVn.Viet(x, 5); }
            static string KeTen(List<string> ds) { return string.Join(", ", ds.Take(6).ToArray()) + (ds.Count > 6 ? ", …" : ""); }

            // K14 (H.2.15), từng tủ chung mạch: DN ống sprinkler nó rẽ vào = ống kế (về phía nguồn) sau nút đầu tiên trên đường tủ → nguồn có nước tới đầu phun BẤT KỲ, kể cả đầu ngoài vùng tính;
            // hai đường về nguồn dài bằng nhau (rẽ đúng giữa vòng) ⇒ DN nhỏ hơn
            void GhiDnTu(KetQuaMang kq)
            {
                if (dsTu.Count == 0) return;
                int c0 = cStar; cStar = -1;
                Mang am = new Mang(this, ungVien); am.TiaVaKhoi();
                cStar = c0;
                foreach (KeyValuePair<double, List<int>> t in dsTu)
                {
                    int re = t.Value.Find(delegate(int v) { return v == src || am.ConSong(v); }), dn = int.MaxValue;
                    if (re == src || m.Nut[re].Ke.Exists(delegate(int s) { return LaAo(s) && m.Doan[s].Khac(re) == src; })) continue;      // tủ nối thẳng nguồn (kể cả nguồn thứ hai): không có ống sprinkler để kiểm
                    foreach (int s in m.Nut[re].Ke)
                    {
                        int w = m.Doan[s].Khac(re);
                        if (!LaAo(s) && (w == src || am.ConSong(w)) && distSrc[w] + m.Doan[s].L <= distSrc[re] + 2 * TriSoTl.HOA) dn = Math.Min(dn, m.Doan[s].Dn);     // nhánh khô (nhánh tủ dài 0) không phải ống sprinkler
                    }
                    if (dn < int.MaxValue) kq.DnTu.Add(new int[] { t.Value[0], dn });
                }
                if (!chung && kq.DnTu.Count > 0)
                    Bao("Khai mạch họng RIÊNG nhưng " + kq.DnTu.Count + " tủ rẽ từ ống đang cấp đầu phun: " + KeTen(kq.DnTu.Select(delegate(int[] t) { return Ten(t[0]); }).ToList())
                        + ". Ống chung thật ra mang cả hai lưu lượng nên cột áp tính ra THẤP hơn thật ⇒ chọn Mạch họng = Chung, hoặc vẽ ống họng tách từ nguồn.");
            }

            // qNho: Q_CT nhỏ nhất của các vị trí nút n đã thử. Vùng tự động xét đủ Q_yc theo số này: theo vị trí có PB lớn hơn thì số đầu của vùng đổi theo P lăng
            // noi: vùng còn nới được ⇒ gặp vị trí n đầu tiên thiếu Q_yc thì trả ngay (kết quả chỉ có Qct, Qyc)
            KetQuaMang GiaiMotTu(List<int> H, int h0, double stt, double[] buoc, out double qNho, bool noi = false)
            {
                KetQuaMang kq = new KetQuaMang(); qNho = 0;
                kq.Nhom = dv.Nhom; kq.N = H.Count; kq.Stt = stt; kq.I = dv.I; kq.Qmin = dv.Qmin; kq.Smin = dv.Smin;
                kq.BuocN = buoc[0]; kq.BuocD = buoc[1];
                kq.DauHoatDong = new List<int>(H);
                kq.Omega = stt / H.Count;
                kq.Q1 = !double.IsNaN(dv.Q1) ? dv.Q1 : kq.Omega * dv.I;
                int soUvTang = 0;
                foreach (int h in ungVien) if (m.Nut[h].Tang == m.Nut[h0].Tang) soUvTang++;
                kq.HeSoCt5 = SCan < dv.Smin ? SCan / dv.Smin : (dv.ApDungCt5 && H.Count >= soUvTang && stt < dv.Smin - TriSoTl.HOA) ? stt / dv.Smin : 1;
                kq.Qyc = dv.Qmin * kq.HeSoCt5;
                if (SCan < dv.Smin)
                    Bao("Diện tích thực được bảo vệ khai " + SoVn.VietGon(SCan, 2) + " m² nhỏ hơn S = " + SoVn.VietGon(dv.Smin, 2) + " m²: Q yêu cầu = " + SoVn.VietGon(dv.Qmin, 2) + " × " + SoVn.Viet(kq.HeSoCt5, 3) + " = " + SoVn.Viet(kq.Qyc, 3)
                        + " l/s (TCVN 7336:2021 Bảng 1 CHÚ THÍCH 5; nhóm theo Bảng 3: CHÚ THÍCH 4)." + (stt < SCan - TriSoTl.HOA ? " Vùng tính chỉ có " + SoVn.VietGon(stt, 2) + " m², chưa đủ diện tích đã khai." : ""));
                if (!(kq.Q1 > 0)) { kq.Loi.Add("Lưu lượng đầu chủ đạo q1 không hợp lệ (TL_Q1 hoặc Ω·i)."); return kq; }

                return GiaiVung(kq, H, h0, out qNho, noi);
            }

            KetQuaMang GiaiVung(KetQuaMang kq, List<int> H, int h0, out double qNho, bool noi = false)
            {
                qNho = 0;
                Mang am = new Mang(this, H);
                string l = am.TiaVaKhoi();
                if (l != "") { kq.Loi.Add(l); return kq; }
                kq.SoKhoiVong = am.SoKhoiVong;
                kq.KhoiBo.AddRange(am.KhoiBo);
                if (am.KhoiBo.Count > 0) Bao("Bỏ " + am.KhoiBo.Count + " khối vòng không mang nước (Q = 0).");
                string dang = am.PhanDang();
                kq.CachGiai = dang;
                if (dang == "giai_mang") { kq = am.GiaiToanMang(kq, h0); qNho = kq.Qct; return kq; }
                if (dang == "b212") { string lq = am.QuyKhoi(); if (lq != "") { kq.Loi.Add(lq); return kq; } }
                int[] soUv = am.SoUngVien(), chon = new int[soUv.Length];
                List<int> hai = new List<int>(); double soToHop = 1;
                for (int i = 0; i < soUv.Length; i++) if (soUv[i] > 1) { hai.Add(i); soToHop *= soUv[i]; }
                if (noi)
                {
                    am.ChiQct = true;
                    for (int t = 0; t < (soToHop <= 16 ? soToHop : 1); t++)
                    {
                        int du = t; foreach (int i in hai) { chon[i] = du % soUv[i]; du /= soUv[i]; }
                        List<string> boCb; KetQuaMang r = Rieng(delegate { return am.GiaiCay(Sao(kq), h0, chon); }, out boCb);
                        if (r.Loi.Count == 0 && r.Qct < kq.Qyc - 1e-12) { qNho = r.Qct; return r; }
                    }
                    am.ChiQct = false; Array.Clear(chon, 0, chon.Length);
                }
                if (hai.Count == 0) { kq = am.GiaiCay(kq, h0, chon); qNho = kq.Qct; return kq; }
                // mục 4.3b bước 5: ≤ 16 tổ hợp ứng viên (cung, n) ⇒ giải hết, lấy PB lớn nhất; nhiều hơn ⇒ đổi lần lượt từng khối tới khi áp không tăng nữa.
                // Cảnh báo b.Bao của từng tổ hợp giữ riêng; chỉ cảnh báo của phương án được chọn vào kq.CanhBao.
                KetQuaMang tot = null; List<string> cbTot = null;
                List<KetQuaMang> dsR = new List<KetQuaMang>(); List<List<int[]>> dsN = new List<List<int[]>>();
                Dictionary<string, KetQuaMang> daGiai = new Dictionary<string, KetQuaMang>();
                Func<KetQuaMang> thu = delegate
                {
                    KetQuaMang r; string khoa = string.Concat(chon);
                    if (daGiai.TryGetValue(khoa, out r)) return r;
                    List<string> cb; r = Rieng(delegate { return am.GiaiCay(Sao(kq), h0, chon); }, out cb);
                    daGiai[khoa] = r; dsR.Add(r); dsN.Add(hai.Select(delegate(int i) { return am.TenUngVien(i, chon[i]); }).ToList());
                    if (r.Loi.Count == 0 && (tot == null || NangHon(r, tot))) { tot = r; cbTot = cb; }
                    return r;
                };
                if (soToHop <= 16)
                    for (int t = 0; t < soToHop; t++)
                    {
                        int du = t; foreach (int i in hai) { chon[i] = du % soUv[i]; du /= soUv[i]; }
                        KetQuaMang r = thu(); if (r.Loi.Count > 0) return r;
                    }
                else
                    // PB = max(đường đầu phun, đường họng) ⇒ leo RIÊNG theo từng đường: leo theo PB chung thì dãy tổ hợp đã thử (qNho, số đầu của vùng) đổi theo P lăng. Lượt 2: tìm Q_CT nhỏ nhất cho qNho
                    for (int d = 0; d < 3; d++)
                    {
                        foreach (int i in hai) chon[i] = 0;
                        KetQuaMang moc = thu(); if (moc.Loi.Count > 0) return moc;
                        if (d == 1 && double.IsNaN(moc.PBHong)) continue;
                        for (bool doi = true; doi; )
                        {
                            doi = false;
                            foreach (int i in hai)
                            {
                                int cu = chon[i];
                                for (int c = 0; c < soUv[i]; c++)
                                {
                                    if (c == cu) continue;
                                    chon[i] = c; KetQuaMang r = thu(); if (r.Loi.Count > 0) return r;
                                    if (d == 0 ? r.PBSp > moc.PBSp : d == 1 ? r.PBHong > moc.PBHong : r.Qct < moc.Qct) { moc = r; doi = true; cu = c; }
                                }
                                chon[i] = cu;
                            }
                        }
                    }
                foreach (string s in cbTot) Bao(s);
                // tên n theo NHÃN của phương án được chọn (như bảng NÚT / thuyết minh); đuôi "lấy PB lớn hơn" chỉ ở dòng được chọn
                Dictionary<int, string> nhan = new Dictionary<int, string>();
                foreach (KqNut kn in tot.Nut) nhan[kn.Nut] = kn.Nhan;
                Func<int, string> tenNut = delegate(int v) { string nh; return nhan.TryGetValue(v, out nh) && nh != "" ? "nút " + nh : Ten(v); };
                for (int r = 0; r < dsR.Count; r++)
                {
                    List<string> ten = new List<string>();
                    foreach (int[] v in dsN[r]) ten.Add(tenNut(v[0]) + (v.Length == 3 ? " (bỏ khe " + tenNut(v[1]) + " – " + tenNut(v[2]) + ")" : v.Length == 2 ? " (cung phía đối xứng)" : ""));
                    tot.PhuongAnDauChuDao.Add("Nút n = " + string.Join(", ", ten.ToArray()) + ": PB = " + SoVn.Viet(dsR[r].PB, 4) + " MPa, Qbom = " + SoVn.Viet(dsR[r].Qbom, 3) + " l/s"
                        + (ReferenceEquals(dsR[r], tot) ? " — lấy PB lớn hơn (B.2.12, quy ước [KBT:22])." : ""));
                }
                qNho = tot.Qct;
                foreach (KetQuaMang r in dsR) { LayQLonHon(tot, r); qNho = Math.Min(qNho, r.Qct); }
                return tot;
            }

            // giải một phương án, tách riêng cảnh báo của nó
            KetQuaMang Rieng(Func<KetQuaMang> giai, out List<string> cb)
            {
                int n0 = canhBao.Count;
                KetQuaMang r = giai();
                cb = canhBao.GetRange(n0, canhBao.Count - n0);
                foreach (string s in cb) daBao.Remove(s);
                canhBao.RemoveRange(n0, canhBao.Count - n0);
                return r;
            }

            static KetQuaMang Sao(KetQuaMang k)
            {
                KetQuaMang c = new KetQuaMang();
                c.Nhom = k.Nhom; c.N = k.N; c.Stt = k.Stt; c.I = k.I; c.Qmin = k.Qmin; c.Smin = k.Smin; c.BuocN = k.BuocN; c.BuocD = k.BuocD;
                c.DauHoatDong = new List<int>(k.DauHoatDong); c.Omega = k.Omega; c.Q1 = k.Q1; c.HeSoCt5 = k.HeSoCt5; c.Qyc = k.Qyc;
                c.SoKhoiVong = k.SoKhoiVong; c.KhoiBo = new List<string>(k.KhoiBo); c.CachGiai = k.CachGiai;
                return c;
            }

            // ==================== mạng hoạt động của một cấu hình ====================
            class Mang
            {
                Bo b; MangOng m; DauVaoMang dv; List<int> H; HashSet<int> tapH;
                bool[] song;                 // đoạn còn hoạt động
                int[] bac;
                List<List<int>> khoiDoan = new List<List<int>>(); List<List<int>> khoiNut = new List<List<int>>();
                List<int>[] khoiCuaNut;
                int[] chaKhoi, khoiCha, sauKhoi, sauNut;    // BC: khối → đỉnh cha; đỉnh → khối cha
                public bool ChiQct;                          // GiaiCay dừng ngay khi có Q_CT
                public int SoKhoiVong; public List<string> KhoiBo = new List<string>();
                List<KhoiQuy> quy = new List<KhoiQuy>();     // khối vòng đã quy (mục 4.3b) — xếp từ sâu tới nông
                bool cStarTrongMang;
                int goc; bool[] noi;                         // nguồn và các nút nối với nó

                public Mang(Bo b, List<int> H) : this(b, H, b.src, b.noiSp) { }
                public Mang(Bo b, List<int> H, int goc, bool[] noi)
                {
                    this.b = b; m = b.m; dv = b.dv; this.H = H; tapH = new HashSet<int>(H); this.goc = goc; this.noi = noi;
                }

                public bool ConSong(int v) { return bac[v] > 0; }
                // khối vòng gần v nhất trên đường về nguồn (v nằm trên vòng thì là chính vòng đó); −1 = không qua vòng nào
                public int VongGan(int v) { List<int> k = KhoiTrenDuong(v).FindAll(LaVong); return k.Count > 0 ? k[0] : -1; }
                public bool TrenVong(int v) { return khoiCha[v] >= 0 && LaVong(khoiCha[v]); }
                public int DoanVong(params int[] nut) { return nut.SelectMany(delegate(int v) { return KhoiTrenDuong(v); }).Distinct().Where(LaVong).Sum(delegate(int k) { return khoiDoan[k].Count; }); }
                bool LaVong(int k) { return khoiDoan[k].Count >= 2; }
                // nút của khối vòng k mà đường từ v về nguồn đi vào (v nằm trên vòng thì là chính v)
                public int NutVong(int v, int k) { while (khoiCha[v] != k) v = chaKhoi[khoiCha[v]]; return v; }
                // dãy nút nối tiếp của khối vòng k qua chỗ đầu v nối vào, tới nút rẽ (của vòng) ở hai phía
                public List<int> NhanhVong(int v, int k)
                {
                    HashSet<int> trong = new HashSet<int>(khoiDoan[k]); int giua = NutVong(v, k); List<int> kq = new List<int> { giua }; bool truoc = false;
                    foreach (int s0 in m.Nut[giua].Ke.Where(trong.Contains))
                    {
                        int s = s0, w = m.Doan[s0].Khac(giua);
                        while (!kq.Contains(w))
                        {
                            if (truoc) kq.Insert(0, w); else kq.Add(w);
                            List<int> tiep = m.Nut[w].Ke.FindAll(delegate(int x) { return x != s && trong.Contains(x); }); if (tiep.Count != 1) break;
                            s = tiep[0]; w = m.Doan[s].Khac(w);
                        }
                        truoc = true;
                    }
                    return kq;
                }

                bool Giu(int v) { return tapH.Contains(v) || v == goc || (v == b.cStar && cStarTrongMang); }

                public string TiaVaKhoi()
                {
                    int N = m.Nut.Count;
                    song = new bool[m.Doan.Count]; bac = new int[N];
                    cStarTrongMang = b.hg != null && b.chung && !b.tuAo && b.cStar >= 0 && b.noiSp[b.cStar];
                    for (int s = 0; s < m.Doan.Count; s++)
                    {
                        DoanMang d = m.Doan[s];
                        if (noi[d.Tu] && d.Tu != d.Toi) { song[s] = true; bac[d.Tu]++; bac[d.Toi]++; }
                    }
                    for (int vong = 0; vong < 1000; vong++)
                    {
                        TiaLa();
                        TimKhoi();
                        if (!BoKhoiChet()) break;
                    }
                    foreach (int h in H) if (bac[h] == 0 && h != goc) return "Đầu phun " + b.Ten(h) + " không nối nguồn.";
                    SoKhoiVong = 0;
                    for (int k = 0; k < khoiDoan.Count; k++) if (khoiDoan[k].Count >= 2) SoKhoiVong++;
                    return "";
                }

                void TiaLa()
                {
                    Stack<int> st = new Stack<int>();
                    for (int v = 0; v < m.Nut.Count; v++) if (bac[v] == 1 && !Giu(v)) st.Push(v);
                    while (st.Count > 0)
                    {
                        int v = st.Pop();
                        if (bac[v] != 1 || Giu(v)) continue;
                        foreach (int s in m.Nut[v].Ke)
                        {
                            if (!song[s]) continue;
                            song[s] = false; bac[v]--;
                            int u = m.Doan[s].Khac(v); bac[u]--;
                            if (bac[u] == 1 && !Giu(u)) st.Push(u);
                        }
                    }
                }

                // Tarjan khối song liên (lặp, không đệ quy) + cây khối–khớp BFS từ nguồn
                void TimKhoi()
                {
                    int N = m.Nut.Count;
                    khoiDoan.Clear(); khoiNut.Clear();
                    int[] disc = new int[N], low = new int[N];
                    int t = 0;
                    Stack<int> doanSt = new Stack<int>();
                    Stack<int[]> khung = new Stack<int[]>();   // {nút, đoạn cha, chỉ số ke}
                    disc[goc] = low[goc] = ++t;
                    khung.Push(new int[] { goc, -1, 0 });
                    while (khung.Count > 0)
                    {
                        int[] f = khung.Peek(); int u = f[0];
                        List<int> ke = m.Nut[u].Ke;
                        if (f[2] < ke.Count)
                        {
                            int s = ke[f[2]++];
                            if (!song[s] || s == f[1]) continue;
                            int v = m.Doan[s].Khac(u);
                            if (disc[v] == 0) { doanSt.Push(s); disc[v] = low[v] = ++t; khung.Push(new int[] { v, s, 0 }); }
                            else if (disc[v] < disc[u]) { doanSt.Push(s); low[u] = Math.Min(low[u], disc[v]); }
                        }
                        else
                        {
                            khung.Pop();
                            if (khung.Count == 0) break;
                            int p = khung.Peek()[0];
                            low[p] = Math.Min(low[p], low[u]);
                            if (low[u] >= disc[p])
                            {
                                if (doanSt.Peek() == f[1])       // cầu (phần lớn các khối): một đoạn, hai nút
                                {
                                    int c = doanSt.Pop(); khoiDoan.Add(new List<int> { c }); khoiNut.Add(new List<int> { m.Doan[c].Tu, m.Doan[c].Toi });
                                    continue;
                                }
                                List<int> kd = new List<int>(); HashSet<int> kn = new HashSet<int>();
                                while (doanSt.Count > 0)
                                {
                                    int s = doanSt.Pop(); kd.Add(s); kn.Add(m.Doan[s].Tu); kn.Add(m.Doan[s].Toi);
                                    if (s == f[1]) break;
                                }
                                khoiDoan.Add(kd); khoiNut.Add(new List<int>(kn));
                            }
                        }
                    }
                    int B = khoiDoan.Count;
                    khoiCuaNut = new List<int>[N];
                    for (int k = 0; k < B; k++) foreach (int v in khoiNut[k]) { if (khoiCuaNut[v] == null) khoiCuaNut[v] = new List<int>(); khoiCuaNut[v].Add(k); }
                    chaKhoi = new int[B]; sauKhoi = new int[B]; khoiCha = new int[N]; sauNut = new int[N];
                    for (int k = 0; k < B; k++) chaKhoi[k] = -1;
                    for (int v = 0; v < N; v++) { khoiCha[v] = -1; sauNut[v] = -1; }
                    bool[] daKhoi = new bool[B];
                    Queue<int> q = new Queue<int>();
                    sauNut[goc] = 0; q.Enqueue(goc);
                    while (q.Count > 0)
                    {
                        int v = q.Dequeue();
                        if (khoiCuaNut[v] == null) continue;
                        foreach (int k in khoiCuaNut[v])
                        {
                            if (daKhoi[k]) continue;
                            daKhoi[k] = true; chaKhoi[k] = v; sauKhoi[k] = sauNut[v] + 1;
                            foreach (int w in khoiNut[k]) if (sauNut[w] < 0) { khoiCha[w] = k; sauNut[w] = sauKhoi[k] + 1; q.Enqueue(w); }
                        }
                    }
                }

                List<int> KhoiTrenDuong(int t)
                {
                    List<int> ds = new List<int>();
                    int k = khoiCha[t];
                    while (k >= 0) { ds.Add(k); int v = chaKhoi[k]; k = v >= 0 ? khoiCha[v] : -1; }
                    return ds;
                }

                // bỏ khối vòng không nằm trên đường nguồn → H ∪ {c*}; trả true nếu đã bỏ
                bool BoKhoiChet()
                {
                    bool[] giuK = new bool[khoiDoan.Count];
                    foreach (int h in H) foreach (int k in KhoiTrenDuong(h)) giuK[k] = true;
                    if (cStarTrongMang) foreach (int k in KhoiTrenDuong(b.cStar)) giuK[k] = true;
                    bool bo = false;
                    for (int k = 0; k < khoiDoan.Count; k++)
                    {
                        if (giuK[k] || khoiDoan[k].Count < 2) continue;
                        foreach (int s in khoiDoan[k]) { song[s] = false; bac[m.Doan[s].Tu]--; bac[m.Doan[s].Toi]--; }
                        KhoiBo.Add("khối vòng " + khoiDoan[k].Count + " đoạn quanh " + b.Ten(chaKhoi[k] >= 0 ? chaKhoi[k] : khoiNut[k][0]) + " không mang đầu hoạt động");
                        bo = true;
                    }
                    return bo;
                }

                public string PhanDang()
                {
                    quy.Clear();
                    bool coVong = false;
                    for (int k = 0; k < khoiDoan.Count; k++) if (khoiDoan[k].Count >= 2) coVong = true;
                    if (!coVong) return "cay";
                    if (dv.LuonGiaiMang) return "giai_mang";
                    return "b212";       // mục 4.3b: MỌI cấu hình vòng quy về cung S + đoạn tương đương (½ Q mỗi nửa)
                }

                List<int> ThuTuVong(int k, int batDau)
                {
                    Dictionary<int, List<int>> ke = new Dictionary<int, List<int>>();
                    foreach (int s in khoiDoan[k])
                    {
                        int u = m.Doan[s].Tu, v = m.Doan[s].Toi;
                        if (!ke.ContainsKey(u)) ke[u] = new List<int>(); if (!ke.ContainsKey(v)) ke[v] = new List<int>();
                        ke[u].Add(v); ke[v].Add(u);
                    }
                    List<int> ds = new List<int>(); ds.Add(batDau);
                    int truoc = -1, cur = batDau;
                    while (true)
                    {
                        int tiep = ke[cur][0] != truoc ? ke[cur][0] : ke[cur][1];
                        if (tiep == batDau) break;
                        ds.Add(tiep); truoc = cur; cur = tiep;
                        if (ds.Count > khoiNut[k].Count) break;
                    }
                    return ds;
                }

                // ---------- 4.3b: khối vòng ⇒ cung S + ứng viên n + hai nửa n → x ----------
                internal class KhoiQuy
                {
                    public KhoiQuy Sao(int k) { KhoiQuy c = (KhoiQuy)MemberwiseClone(); c.K = k; return c; }
                    public int K, X, Loai;                                      // Loai: 0 vòng đơn, 1 khối nhiều vòng, 2 x ∈ S (n = x, không hai nửa)
                    public HashSet<int> SDoan = new HashSet<int>(), SNut = new HashSet<int>();     // cung đang dựng
                    public bool CanDoi, Lat;                                    // khối nhiều vòng đối xứng hẳn quanh trục 1 (TrucHoa); Lat: đang dựng cách phía kia
                    // ứng viên = một cung + một nút n. Vòng đơn, khối nhiều vòng: 1–2 nút n trên một cung; đối xứng hẳn thì thêm cung phía kia (chọn theo thứ tự nút là chọn theo chiều vẽ)
                    public List<int> UngVien = new List<int>();                 // n
                    public List<List<int>[]> Nua = new List<List<int>[]>();     // {nửa 1, nửa 2} dãy nút n → x; null khi n = x
                    public List<HashSet<int>> Cung = new List<HashSet<int>>();
                    public List<int[]> Ten = new List<int[]>();                 // {n} · {n, a, b} đã bỏ khe a–b · {n, 0} cung phía đối xứng
                    public void Them(int n, List<int>[] nua, params int[] khe)
                    {
                        for (int i = 0; i < UngVien.Count; i++)
                            if (UngVien[i] == n && Cung[i].SetEquals(SDoan) && (nua == null || (Nua[i][0].SequenceEqual(nua[0]) && Nua[i][1].SequenceEqual(nua[1])) || (Nua[i][0].SequenceEqual(nua[1]) && Nua[i][1].SequenceEqual(nua[0])))) return;
                        UngVien.Add(n); Nua.Add(nua); Cung.Add(SDoan);
                        List<int> t = new List<int> { n }; if (Lat) t.Add(0); t.AddRange(khe); Ten.Add(t.ToArray());
                    }
                }

                public int[] SoUngVien() { return quy.Select(delegate(KhoiQuy k) { return k.UngVien.Count; }).ToArray(); }
                public int[] TenUngVien(int i, int c) { return quy[i].Ten[c]; }

                public string QuyKhoi()
                {
                    quy.Clear();
                    // R_B: nút của khối dẫn tới vùng (đầu thuộc H, hoặc khớp có cây khối–khớp phía dưới chứa đầu thuộc H)
                    Dictionary<int, List<int>> R = new Dictionary<int, List<int>>();
                    foreach (int h in H)
                        for (int v = h, k = khoiCha[h]; k >= 0; v = chaKhoi[k], k = khoiCha[v])
                        {
                            List<int> r;
                            if (!R.TryGetValue(k, out r)) { r = new List<int>(); R[k] = r; }
                            if (!r.Contains(v)) r.Add(v);
                        }
                    for (int k = 0; k < khoiDoan.Count; k++)
                    {
                        List<int> r;
                        if (khoiDoan[k].Count < 2 || !R.TryGetValue(k, out r)) continue;   // R_B rỗng (khối chỉ sống vì c*) ⇒ không quy, nhánh họng đi qua
                        KhoiQuy kv = new KhoiQuy(); kv.K = k; kv.X = chaKhoi[k];
                        if (tapH.Contains(kv.X) && !r.Contains(kv.X)) r.Add(kv.X);
                        r.Sort();
                        string khoa = goc + " " + kv.X + " " + string.Join(" ", r); KeyValuePair<List<int>, KhoiQuy> cu;
                        if (b.daQuy.TryGetValue(khoa, out cu) && cu.Key.SequenceEqual(khoiDoan[k]))
                        {
                            quy.Add(cu.Value.Sao(k));
                            if (cu.Value.Loai == 1) foreach (int s in khoiDoan[k]) b.OngCua(s);      // cảnh báo của ống như lúc quy lần đầu (HaiDuongRoi)
                            continue;
                        }
                        string l = khoiDoan[k].Count == khoiNut[k].Count ? QuyVongDon(kv, r) : QuyKhoiNhieu(kv, r);
                        if (l == "" && kv.CanDoi) { kv.Lat = true; kv.SDoan = new HashSet<int>(); kv.SNut = new HashSet<int>(); l = QuyKhoiNhieu(kv, r); }
                        if (l != "") return l;
                        quy.Add(kv); b.daQuy[khoa] = new KeyValuePair<List<int>, KhoiQuy>(khoiDoan[k], kv);
                    }
                    quy.Sort(delegate(KhoiQuy a, KhoiQuy c) { int s = sauKhoi[c.K].CompareTo(sauKhoi[a.K]); return s != 0 ? s : a.K.CompareTo(c.K); });
                    return "";
                }

                // vòng đơn: S = vòng bỏ khe lớn nhất giữa hai R liên tiếp (x tính là nút thường; hoà ⇒ bỏ khe qua x, giữ đúng bản B.2.12 cũ)
                string QuyVongDon(KhoiQuy kv, List<int> r)
                {
                    kv.Loai = 0;
                    List<int> ct = ThuTuVong(kv.K, kv.X);
                    int c = ct.Count;
                    double[] cum = new double[c + 1], cumA = new double[c + 1];
                    for (int i = 1; i <= c; i++) { int s = DoanGiua(ct[i - 1], ct[i % c]); cum[i] = cum[i - 1] + m.Doan[s].L; cumA[i] = cumA[i - 1] + b.XemOng(s).a; }
                    List<int> pos = new List<int>();
                    foreach (int v in r) pos.Add(ct.IndexOf(v));
                    pos.Sort();
                    int p0 = pos[0], pk = pos[pos.Count - 1];
                    double khe = cum[c] - cum[pk] + cum[p0]; int bi = -1, bi2 = -1;
                    // hai khe dài bằng nhau: bỏ khe ít tổn thất hơn (như LCung), vẫn bằng ⇒ bỏ khe để lại nhánh cụt dài hơn (bất lợi); có dung sai ⇒ ống cắt khúc không đổi cung.
                    // Vẫn bằng (hai khe đối xứng qua x, tải hai bên có thể khác) ⇒ bi2: tính cả hai cách. Không thể có khe thứ ba: nhánh cụt dài nhất bằng nhau chỉ ở hai chỗ đối xứng
                    Func<int, int, double> hon = delegate(int i, int j)
                    {
                        double s = cumA[pos[j + 1]] - cumA[pos[j]] - cumA[pos[i + 1]] + cumA[pos[i]];
                        if (Math.Abs(s) > 1e-9 * cumA[c]) return s;
                        s = Math.Max(cum[pos[i]], cum[c] - cum[pos[i + 1]]) - Math.Max(cum[pos[j]], cum[c] - cum[pos[j + 1]]);
                        return Math.Abs(s) > TriSoTl.HOA ? s : 0;
                    };
                    for (int i = 0; i + 1 < pos.Count; i++)
                    {
                        double g = cum[pos[i + 1]] - cum[pos[i]], s = bi >= 0 && Math.Abs(g - khe) <= TriSoTl.HOA ? hon(i, bi) : g > khe + TriSoTl.HOA ? 1 : -1;
                        if (s > 0) { khe = g; bi = i; bi2 = -1; } else if (s == 0) bi2 = i;
                    }
                    if (bi < 0 && p0 > 0)
                    {   // x ∉ S: cung ct[p0..pk]; n = a (p0) hoặc b (pk); nửa 1 không qua cung, nửa 2 ngược qua cung
                        for (int i = p0; i < pk; i++) kv.SDoan.Add(DoanGiua(ct[i], ct[i + 1]));
                        foreach (int pn in p0 == pk ? new int[] { p0 } : new int[] { p0, pk })
                        {
                            List<int> veDau = new List<int>(), veCuoi = new List<int>();
                            for (int i = pn; i >= 1; i--) veDau.Add(ct[i]); veDau.Add(ct[0]);
                            for (int i = pn; i < c; i++) veCuoi.Add(ct[i]); veCuoi.Add(ct[0]);
                            kv.Them(ct[pn], pn == pk && p0 < pk ? new List<int>[] { veCuoi, veDau } : new List<int>[] { veDau, veCuoi });
                        }
                        return "";
                    }
                    // x ∈ S (điểm cấp giữa vùng / x thuộc vùng): S = vòng bỏ khe lớn nhất, cây cụt gốc x
                    kv.Loai = 2;
                    foreach (int bo in bi2 < 0 ? new int[] { bi } : new int[] { bi, bi2 })
                    {
                        int bo0 = bo < 0 ? pk : pos[bo], bo1 = bo < 0 ? c : pos[bo + 1];
                        kv.SDoan = new HashSet<int>();
                        for (int i = 0; i < c; i++) if (i < bo0 || i >= bo1) kv.SDoan.Add(DoanGiua(ct[i], ct[(i + 1) % c]));
                        if (bi2 < 0) kv.Them(kv.X, null); else kv.Them(kv.X, null, ct[bo0], ct[bo1]);
                    }
                    return "";
                }

                // khối nhiều vòng: S = cây Steiner KMB của R_B (trọng số L); điểm vào = hai đường rời nút x → S, Σa nhỏ nhất
                string QuyKhoiNhieu(KhoiQuy kv, List<int> r)
                {
                    kv.Loai = 1;
                    int k = kv.K;
                    List<int> nut = khoiNut[k];
                    Dictionary<int, int> id = new Dictionary<int, int>();
                    for (int i = 0; i < nut.Count; i++) id[nut[i]] = i;
                    List<int>[] ke = new List<int>[nut.Count];
                    for (int i = 0; i < nut.Count; i++) ke[i] = new List<int>();
                    foreach (int s in khoiDoan[k]) { ke[id[m.Doan[s].Tu]].Add(s); ke[id[m.Doan[s].Toi]].Add(s); }
                    Func<int, double> lech = TrucHoa(kv, r);
                    if (r.Count == 1) kv.SNut.Add(r[0]);
                    else
                    {
                        int nr = r.Count;
                        r.Sort(delegate(int a, int c) { int s = Math.Round(lech(a), 6).CompareTo(Math.Round(lech(c), 6)); return s != 0 ? s : a.CompareTo(c); });
                        double[][] d = new double[nr][]; int[][] tr = new int[nr][];
                        for (int a = 0; a < nr; a++) DijkstraKhoi(id[r[a]], nut, ke, lech, out d[a], out tr[a]);
                        // cây khung nhỏ nhất trên khoảng cách (Prim; hoà ⇒ điểm đứng trước theo TrucHoa), nở thành đường
                        bool[] trong = new bool[nr]; double[] tot = new double[nr]; int[] tu = new int[nr];
                        for (int a = 0; a < nr; a++) { tot[a] = double.PositiveInfinity; tu[a] = -1; }
                        tot[0] = 0;
                        HashSet<int> hop = new HashSet<int>();
                        for (int lan = 0; lan < nr; lan++)
                        {
                            int c = -1;
                            for (int a = 0; a < nr; a++) if (!trong[a] && (c < 0 || tot[a] < tot[c] - HOA_CUNG)) c = a;
                            trong[c] = true;
                            if (tu[c] >= 0)
                                for (int v = id[r[c]]; tr[tu[c]][v] >= 0; v = id[m.Doan[tr[tu[c]][v]].Khac(nut[v])]) hop.Add(tr[tu[c]][v]);
                            for (int a = 0; a < nr; a++) if (!trong[a] && d[c][id[r[a]]] < tot[a] - HOA_CUNG) { tot[a] = d[c][id[r[a]]]; tu[a] = c; }
                        }
                        // cây khung nhỏ nhất của hợp (Kruskal), tỉa lá ∉ R_B
                        List<int> ds = new List<int>(hop);
                        Func<int, double> lechDoan = delegate(int s) { return Math.Round(lech(m.Doan[s].Tu) + lech(m.Doan[s].Toi), 6); };
                        ds.Sort(delegate(int a, int c) { int s = LCung(a).CompareTo(LCung(c)); if (s == 0) s = lechDoan(a).CompareTo(lechDoan(c)); return s != 0 ? s : a.CompareTo(c); });
                        int[] goc = new int[nut.Count];
                        for (int i = 0; i < goc.Length; i++) goc[i] = i;
                        List<int> giu = new List<int>();
                        foreach (int s in ds)
                        {
                            int a = Re(goc, id[m.Doan[s].Tu]), c = Re(goc, id[m.Doan[s].Toi]);
                            if (a == c) continue;
                            goc[a] = c; giu.Add(s);
                        }
                        HashSet<int> tapR = new HashSet<int>(r);
                        int[] bs = new int[nut.Count];
                        foreach (int s in giu) { bs[id[m.Doan[s].Tu]]++; bs[id[m.Doan[s].Toi]]++; }
                        for (bool doi = true; doi; )
                        {
                            doi = false;
                            for (int t = giu.Count - 1; t >= 0; t--)
                            {
                                int s = giu[t], u = m.Doan[s].Tu, v = m.Doan[s].Toi;
                                if ((bs[id[u]] == 1 && !tapR.Contains(u)) || (bs[id[v]] == 1 && !tapR.Contains(v)))
                                { bs[id[u]]--; bs[id[v]]--; giu.RemoveAt(t); doi = true; }
                            }
                        }
                        foreach (int s in giu) { kv.SDoan.Add(s); kv.SNut.Add(m.Doan[s].Tu); kv.SNut.Add(m.Doan[s].Toi); }
                    }
                    if (kv.SNut.Contains(kv.X)) { kv.Loai = 2; kv.Them(kv.X, null); return ""; }
                    string loi;
                    List<int>[] p = HaiDuongRoi(kv, nut, id, lech, true, out loi);       // lần 1: cấm vào S tại nút là đầu phun
                    if (loi == "" && p == null) p = HaiDuongRoi(kv, nut, id, lech, false, out loi);
                    if (loi != "") return loi;
                    if (p == null) return "lỗi nội bộ: khối vòng tại " + b.Ten(kv.X) + " không có hai đường rời nút tới cung.";
                    List<int> r1 = new List<int>(p[0]), r2 = new List<int>(p[1]);
                    r1.Reverse(); r2.Reverse();                                    // n_k → x
                    int n1 = r1[0], n2 = r2[0];
                    if (n1 == n2) { kv.Them(n1, new List<int>[] { r1, r2 }); return ""; }
                    List<int> s12 = DuongTrongS(kv, n1, n2);
                    List<int> h2 = new List<int>(s12); h2.AddRange(r2.GetRange(1, r2.Count - 1));
                    List<int> s21 = new List<int>(s12); s21.Reverse();
                    List<int> h1 = new List<int>(s21); h1.AddRange(r1.GetRange(1, r1.Count - 1));
                    kv.Them(n1, new List<int>[] { r1, h2 });
                    kv.Them(n2, new List<int>[] { r2, h1 });
                    return "";
                }

                // chiều dài khi chọn cung S; hai cây dài bằng nhau ⇒ cây xa nguồn hơn (tránh x như vòng đơn), rồi cây ống nhỏ hơn: phía an toàn và không đổi khi xoay, dời bản vẽ;
                // còn hoà ⇒ TrucHoa
                // lệch cỡ nhiễu số thực là hoà (nhỏ hơn phần phân xử theo DN ở trên): ống vẽ liền hay cắt khúc cho cùng cung
                const double HOA_CUNG = 5e-9;           // m
                double LCung(int s) { return m.Doan[s].L * (1 - 1e-6 * (b.distSrc[m.Doan[s].Tu] + b.distSrc[m.Doan[s].Toi]) + 1e-9 * m.Doan[s].Dn); }

                // số đo phân xử khi hoà nhau: toạ độ theo trục của CHÍNH mạng (trục 1 từ x tới trọng tâm các điểm rẽ, trục 2 về phía khối nặng hơn) ⇒ xoay, lật gương nhà cho cùng kết quả;
                // tuyến tính ⇒ cộng dồn dọc ống cắt khúc không đổi. Cân đối thì theo nguồn; vẫn cân đối ⇒ CanDoi: dựng cả hai phía (tải hai bên có thể khác)
                Func<int, double> TrucHoa(KhoiQuy kv, List<int> r)
                {
                    NutMang x = m.Nut[kv.X], ng = m.Nut[goc];
                    double ux = 0, uy = 0, ben = 0, l;
                    foreach (int v in r) { ux += m.Nut[v].X - x.X; uy += m.Nut[v].Y - x.Y; }
                    if (Math.Abs(ux) + Math.Abs(uy) < 1e-3) { ux = ng.X - x.X; uy = ng.Y - x.Y; }
                    if (Math.Abs(ux) + Math.Abs(uy) < 1e-3) { ux = 1; uy = 0; }
                    l = Math.Sqrt(ux * ux + uy * uy); ux /= l; uy /= l;
                    foreach (int s in khoiDoan[kv.K])
                    {
                        NutMang p = m.Nut[m.Doan[s].Tu], q = m.Nut[m.Doan[s].Toi];
                        ben += m.Doan[s].L * ((p.Y + q.Y - 2 * x.Y) * ux - (p.X + q.X - 2 * x.X) * uy);
                    }
                    if (Math.Abs(ben) < 1e-3) ben = (ng.Y - x.Y) * ux - (ng.X - x.X) * uy;
                    kv.CanDoi = Math.Abs(ben) < 1e-3;
                    double c = kv.CanDoi ? (kv.Lat ? -0.618 : 0.618) : ben < 0 ? -0.618 : 0.618;
                    return delegate(int v) { NutMang q = m.Nut[v]; double dx = q.X - x.X, dy = q.Y - x.Y; return dx * ux + dy * uy + c * (dy * ux - dx * uy); };
                }

                static int Re(int[] g, int v) { while (g[v] != v) { g[v] = g[g[v]]; v = g[v]; } return v; }

                void DijkstraKhoi(int tu, List<int> nut, List<int>[] ke, Func<int, double> lech, out double[] d, out int[] tr)
                {
                    int n = nut.Count;
                    d = new double[n]; tr = new int[n]; double[] dl = new double[n];     // dl: Σ lech dọc đường, phân xử hoà nhau
                    for (int i = 0; i < n; i++) { d[i] = double.PositiveInfinity; tr[i] = -1; }
                    Dictionary<int, int> id = new Dictionary<int, int>();
                    for (int i = 0; i < n; i++) id[nut[i]] = i;
                    bool[] xong = new bool[n];
                    VungTinh.DongUuTien h = new VungTinh.DongUuTien();
                    d[tu] = 0; h.Them(0, tu);
                    while (h.Dem > 0)
                    {
                        double du; int u = h.Lay(out du);
                        if (xong[u]) continue;
                        xong[u] = true;
                        foreach (int s in ke[u])
                        {
                            int v = id[m.Doan[s].Khac(nut[u])];
                            if (xong[v]) continue;
                            double nd = du + LCung(s), nl = dl[u] + m.Doan[s].L * (lech(nut[u]) + lech(nut[v]));
                            if (nd < d[v] - HOA_CUNG || (nd <= d[v] + HOA_CUNG && nl < dl[v] - 1e-6)) { d[v] = Math.Min(d[v], nd); dl[v] = nl; tr[v] = s; h.Them(d[v], v); }
                        }
                    }
                }

                // luồng chi phí nhỏ nhất 2 đơn vị trên đồ thị tách nút (Dijkstra có thế vị): 2 đường rời nút x → S (S gộp một đích), chi phí a
                List<int>[] HaiDuongRoi(KhoiQuy kv, List<int> nut, Dictionary<int, int> id, Func<int, double> lech, bool camDau, out string loi)
                {
                    loi = "";
                    int n = nut.Count, dich = 2 * n, V = 2 * n + 1;
                    List<int> to = new List<int>(), cap = new List<int>(), cap0 = new List<int>(); List<double> cost = new List<double>();
                    List<int>[] g = new List<int>[V];
                    for (int i = 0; i < V; i++) g[i] = new List<int>();
                    Action<int, int, int, double> them = delegate(int u, int v, int c, double w)
                    {
                        g[u].Add(to.Count); to.Add(v); cap.Add(c); cap0.Add(c); cost.Add(w);
                        g[v].Add(to.Count); to.Add(u); cap.Add(0); cap0.Add(0); cost.Add(-w);
                    };
                    for (int i = 0; i < n; i++)
                    {
                        int v = nut[i];
                        if (v == kv.X) continue;
                        if (kv.SNut.Contains(v)) { if (!(camDau && m.Nut[v].Loai == LoaiNut.DauPhun)) them(2 * i, dich, 2, 0); }
                        else them(2 * i, 2 * i + 1, 1, 0);
                    }
                    // ô lưới đều: nhiều cách đi cùng Σa ⇒ phân xử bằng phần thêm rất nhỏ (TrucHoa); để nhiễu số thực quyết thì cắt khúc một ống làm PB đổi tới 15 %
                    foreach (int s in khoiDoan[kv.K])
                    {
                        Ong o = b.OngCua(s);
                        if (o.Loi != "") { loi = o.Loi; return null; }
                        int u = id[m.Doan[s].Tu], v = id[m.Doan[s].Toi];
                        double a = o.a * (1 + 5e-8 * (lech(m.Doan[s].Tu) + lech(m.Doan[s].Toi)));
                        them(2 * u + 1, 2 * v, 1, a); them(2 * v + 1, 2 * u, 1, a);
                    }
                    int nguon = 2 * id[kv.X] + 1;
                    double[] the = new double[V];
                    for (int lan = 0; lan < 2; lan++)
                    {
                        double[] d = new double[V]; int[] tr = new int[V];
                        for (int i = 0; i < V; i++) { d[i] = double.PositiveInfinity; tr[i] = -1; }
                        bool[] xong = new bool[V];
                        VungTinh.DongUuTien h = new VungTinh.DongUuTien();
                        d[nguon] = 0; h.Them(0, nguon);
                        while (h.Dem > 0)
                        {
                            double du; int u = h.Lay(out du);
                            if (xong[u]) continue;
                            xong[u] = true;
                            foreach (int e in g[u])
                            {
                                if (cap[e] <= 0) continue;
                                int v = to[e];
                                double nd = du + Math.Max(0, cost[e] + the[u] - the[v]);
                                if (nd < d[v]) { d[v] = nd; tr[v] = e; h.Them(nd, v); }
                            }
                        }
                        if (double.IsInfinity(d[dich])) return null;
                        for (int i = 0; i < V; i++) if (!double.IsInfinity(d[i])) the[i] += d[i];
                        for (int v = dich; v != nguon; v = to[tr[v] ^ 1]) { cap[tr[v]]--; cap[tr[v] ^ 1]++; }
                    }
                    // tách hai đường theo cung có luồng
                    bool[] dung = new bool[to.Count];
                    List<int>[] p = new List<int>[2]; double[] gia = new double[2];
                    for (int t = 0; t < 2; t++)
                    {
                        p[t] = new List<int>(); p[t].Add(kv.X);
                        int cur = nguon;
                        while (true)
                        {
                            int ee = -1;
                            foreach (int e in g[cur]) if (e % 2 == 0 && !dung[e] && cap[e] < cap0[e] && to[e] != dich) { ee = e; break; }
                            if (ee < 0) return null;
                            dung[ee] = true; gia[t] += cost[ee];
                            int vi = to[ee] / 2;
                            p[t].Add(nut[vi]);
                            if (kv.SNut.Contains(nut[vi])) break;
                            cur = 2 * vi + 1;
                        }
                    }
                    if (gia[1] < gia[0]) { List<int> tg = p[0]; p[0] = p[1]; p[1] = tg; }
                    return p;
                }

                List<int> DuongTrongS(KhoiQuy kv, int tu, int toi)
                {
                    Dictionary<int, int> tr = new Dictionary<int, int>();
                    Queue<int> q = new Queue<int>(); q.Enqueue(tu); tr[tu] = -1;
                    while (q.Count > 0)
                    {
                        int u = q.Dequeue();
                        if (u == toi) break;
                        foreach (int s in m.Nut[u].Ke)
                        {
                            if (!kv.SDoan.Contains(s)) continue;
                            int v = m.Doan[s].Khac(u);
                            if (tr.ContainsKey(v)) continue;
                            tr[v] = u; q.Enqueue(v);
                        }
                    }
                    List<int> d = new List<int>();
                    for (int v = toi; v >= 0; v = tr[v]) d.Insert(0, v);
                    return d;
                }

                // ---------- CAY / B212: mạng hoạt động thành cây T gốc nguồn ----------
                public KetQuaMang GiaiCay(KetQuaMang kq, int h0, int[] chon)
                {
                    int N = m.Nut.Count;
                    // T = đoạn thật ngoài khối vòng + cung S + đoạn tương đương n → x (a_tđ = max(A_1, A_2)/4; mục 4.3b). doanCha ≤ −2 ⇒ đoạn tương đương thứ (−2 − doanCha)
                    bool[] ngoai = new bool[m.Doan.Count];
                    for (int k = 0; k < khoiDoan.Count; k++) if (khoiDoan[k].Count >= 2) foreach (int s in khoiDoan[k]) ngoai[s] = true;
                    int nq = quy.Count;
                    double[] aTd = new double[nq], lTd = new double[nq]; double[][] aNua = new double[nq][]; int[] tdN = new int[nq], tdX = new int[nq];
                    List<int>[][] nuaTd = new List<int>[nq][];
                    Dictionary<int, List<int>> keTd = new Dictionary<int, List<int>>();
                    for (int i = 0; i < nq; i++)
                    {
                        KhoiQuy kv = quy[i];
                        foreach (int s in kv.Cung[chon[i]]) ngoai[s] = false;
                        tdN[i] = kv.UngVien[chon[i]]; tdX[i] = kv.X; nuaTd[i] = kv.Nua[chon[i]];
                        kq.NutKhoi.Add(new int[] { tdN[i], tdX[i], khoiDoan[kv.K].Count, kv.Loai });
                        kq.PxKhoi.Add(new double[] { double.NaN, double.NaN });
                        if (nuaTd[i] == null) continue;
                        double[] A = new double[2], L = new double[2];
                        for (int t = 0; t < 2; t++)
                            for (int j2 = 0; j2 + 1 < nuaTd[i][t].Count; j2++)
                            {
                                int s = DoanGiua(nuaTd[i][t][j2], nuaTd[i][t][j2 + 1]);
                                Ong o = b.OngCua(s);
                                if (o.Loi != "") { kq.Loi.Add(o.Loi); return kq; }
                                A[t] += o.a; L[t] += m.Doan[s].L;
                            }
                        aNua[i] = A;
                        aTd[i] = Math.Max(A[0], A[1]) / 4;      // P_x = P_n + max_k Σa·(Q/2)² + Δz
                        lTd[i] = L[A[1] > A[0] ? 1 : 0];
                        foreach (int v in new int[] { tdN[i], tdX[i] }) { if (!keTd.ContainsKey(v)) keTd[v] = new List<int>(); keTd[v].Add(i); }
                    }
                    if (nq > 0) { kq.NutM = tdN[0]; kq.NutS = tdX[0]; }

                    int[] cha = new int[N], doanCha = new int[N];
                    for (int i = 0; i < N; i++) { cha[i] = -2; doanCha[i] = -1; }
                    List<int> thuTu = new List<int>();
                    Queue<int> q = new Queue<int>();
                    cha[b.src] = -1; q.Enqueue(b.src);
                    while (q.Count > 0)
                    {
                        int u = q.Dequeue(); thuTu.Add(u);
                        foreach (int s in m.Nut[u].Ke)
                        {
                            if (!song[s] || ngoai[s]) continue;
                            int v = m.Doan[s].Khac(u);
                            if (cha[v] != -2) continue;
                            cha[v] = u; doanCha[v] = s; q.Enqueue(v);
                        }
                        List<int> lt;
                        if (keTd.TryGetValue(u, out lt))
                            foreach (int i in lt)
                            {
                                int v = u == tdN[i] ? tdX[i] : tdN[i];
                                if (cha[v] != -2) continue;
                                cha[v] = u; doanCha[v] = -2 - i; q.Enqueue(v);
                            }
                    }
                    foreach (int h in H) if (cha[h] == -2) { kq.Loi.Add("lỗi nội bộ: đầu " + b.Ten(h) + " ngoài cây sprinkler."); return kq; }
                    // E = điểm hợp dòng của H
                    int[] demH = new int[N];
                    for (int t = thuTu.Count - 1; t >= 0; t--) { int v = thuTu[t]; if (tapH.Contains(v)) demH[v]++; if (cha[v] >= 0) demH[cha[v]] += demH[v]; }
                    List<int>[] con = new List<int>[N];
                    foreach (int v in thuTu) { con[v] = new List<int>(); }
                    foreach (int v in thuTu) if (cha[v] >= 0) con[cha[v]].Add(v);
                    int E = b.src;
                    while (!tapH.Contains(E))
                    {
                        int tiep = -1;
                        foreach (int c in con[E]) if (demH[c] == H.Count) tiep = c;
                        if (tiep < 0) break;
                        E = tiep;
                    }
                    if (tapH.Contains(E) && cha[E] >= 0) E = cha[E];
                    if (tapH.Contains(E)) { kq.Loi.Add("Đầu phun nằm ngay tại nguồn: dời nguồn hoặc đầu."); return kq; }
                    kq.NutE = E;

                    // mạng con S = phần có nước sprinkler của cây con E (đoạn tương đương là một ống a_tđ; DoanGoc âm — không phải DoanMang.Id);
                    // nhánh chỉ dẫn tới tủ c* (demH = 0) không vào S
                    List<int> nutS = new List<int>();
                    Dictionary<int, int> cuc = new Dictionary<int, int>();
                    Stack<int> st = new Stack<int>(); st.Push(E);
                    while (st.Count > 0) { int v = st.Pop(); cuc[v] = nutS.Count; nutS.Add(v); foreach (int c in con[v]) if (demH[c] > 0) st.Push(c); }
                    int soS = nutS.Count;
                    List<int> truc = new List<int>();     // đường trục: E → nguồn trong T
                    for (int v = E; v >= 0; v = cha[v]) truc.Add(v);
                    Ghi g = new Ghi(b, kq);

                    // họng chung mạch: nút rẽ j = nút có nước sprinkler ĐẦU TIÊN gặp khi đi từ tủ c* (S, trục, nút hai nửa của mọi khối). Nhánh c* → j mang QVT;
                    // từ j về nguồn ống mang Q_sp + QVT, qua vòng chia đôi [KBT:25]; hai đường (đầu phun, họng) cùng đi tiếp tới bơm, so ở HoanTat [KBT:41]
                    int j = -1; List<int> nhanhHong = null; double pHong = double.NaN;
                    Chuoi chHong = new Chuoi();                          // tổn thất dọc đường họng: c* → j (họng rẽ trong vùng: → E)
                    if (b.hg != null && b.chung && !b.tuAo && cStarTrongMang)
                    {
                        HashSet<int> coNuoc = new HashSet<int>(nutS); coNuoc.UnionWith(truc);
                        foreach (List<int>[] hai in nuaTd) if (hai != null) { coNuoc.UnionWith(hai[0]); coNuoc.UnionWith(hai[1]); }
                        // tổn thất ước lượng (mỗi đầu q1, thêm QVT) từ mỗi nút về nguồn: hai chỗ rẽ ngang nhau thì chọn chỗ bất lợi hơn, không theo thứ tự nút (chiều vẽ)
                        double[] ve = new double[N];
                        foreach (int v in thuTu) if (cha[v] >= 0) { double q1 = demH[v] * kq.Q1 + b.qvt; ve[v] = ve[cha[v]] + (doanCha[v] >= 0 ? b.XemOng(doanCha[v]).a : aTd[-2 - doanCha[v]]) * q1 * q1; }
                        foreach (List<int>[] hai in nuaTd) if (hai != null) foreach (List<int> nu in hai)
                            for (int i = nu.Count - 2; i > 0; i--) if (cha[nu[i]] == -2) { double q1 = demH[nu[0]] * kq.Q1 / 2 + b.qvt; ve[nu[i]] = ve[nu[i + 1]] + b.XemOng(DoanGiua(nu[i], nu[i + 1])).a * q1 * q1; }
                        nhanhHong = DuongToi(b.cStar, coNuoc, ve);
                        if (nhanhHong == null) { kq.Loi.Add("lỗi nội bộ: tủ họng không nối trục."); return kq; }
                        j = nhanhHong[nhanhHong.Count - 1];
                        pHong = b.pvt;
                        for (int i = 0; i + 1 < nhanhHong.Count; i++)
                        {
                            int s = DoanGiua(nhanhHong[i], nhanhHong[i + 1]);
                            Ong o = b.OngCua(s);
                            if (o.Loi != "") { kq.Loi.Add(o.Loi); return kq; }
                            pHong += o.a * b.qvt * b.qvt + (m.Nut[nhanhHong[i]].Z - m.Nut[nhanhHong[i + 1]].Z) / TriSoTl.M_MPA;
                            g.CongChuoiQ(chHong, s, b.qvt);
                        }
                        kq.TuHong = b.cStar; kq.NutRe = j;
                    }
                    // j dưới E: tại nút của S, hoặc trên nửa kH (vị trí vH trong dãy n → x) của khối itH; ngoài ra (E, trục, nửa vòng trên trục) ⇒ Di so tại j như 4.7.1
                    bool trongS = j >= 0 && j != E && cuc.ContainsKey(j);
                    int itH = -1, kH = 0, vH = 0;
                    if (j >= 0 && !cuc.ContainsKey(j))
                        for (int i = 0; i < nq; i++)
                        {
                            if (nuaTd[i] == null || tdN[i] == E || !cuc.ContainsKey(tdN[i])) continue;      // chỉ khối dưới E
                            for (int t = 0; t < 2; t++) { int vt = nuaTd[i][t].IndexOf(j); if (vt >= 0) { itH = i; kH = t; vH = vt; } }
                        }
                    bool duoiE = trongS || itH >= 0;

                    LuoiCon lc = new LuoiCon();
                    lc.SoNut = soS + (itH >= 0 ? 1 : 0); lc.NutGoc = new int[lc.SoNut]; lc.Z = new double[lc.SoNut];
                    lc.K = new double[lc.SoNut]; lc.ZDau = new double[lc.SoNut]; lc.QCoDinh = new double[lc.SoNut]; lc.Nguon = 0;
                    for (int i = 0; i < lc.SoNut; i++)
                    {
                        int v = i < soS ? nutS[i] : j;
                        lc.NutGoc[i] = v; lc.Z[i] = m.Nut[v].Z;
                        if (tapH.Contains(v)) { lc.K[i] = b.KDau(v); lc.ZDau[i] = m.Nut[v].ZDau; }
                        else { lc.K[i] = 0; lc.ZDau[i] = double.NaN; }
                    }
                    double[] aCha = new double[N];
                    for (int i = 1; i < soS; i++)
                    {
                        int v = nutS[i], s = doanCha[v];
                        if (s >= 0)
                        {
                            Ong o = b.OngCua(s);
                            if (o.Loi != "") { kq.Loi.Add(o.Loi); return kq; }
                            aCha[v] = o.a;
                        }
                        else aCha[v] = aTd[-2 - s];
                        lc.Doan.Add(new int[] { cuc[cha[v]], i }); lc.A.Add(aCha[v]); lc.DoanGoc.Add(s);   // đoạn t = cuc[v] − 1
                    }
                    if (trongS) lc.QCoDinh[cuc[j]] = b.qvt;
                    int tH = -1; double aTruoc = 0, aSau = 0;
                    if (itH >= 0)
                    {
                        // nửa kH mang Q/2 từ n tới j, Q/2 + QVT từ j tới x (4.7.1) ⇒ P_x − P_n = [aTruoc·Q² + aSau·(Q + 2·QVT)²]/4 + dz:
                        // hai ống nối tiếp qua nút phụ j lấy ra 2·QVT, x trả lại QVT (ống phía trên x mang đúng Q_sp + QVT)
                        List<int> nu = nuaTd[itH][kH];
                        for (int i = 0; i + 1 < nu.Count; i++) { double a = b.OngCua(DoanGiua(nu[i], nu[i + 1])).a; if (i < vH) aTruoc += a; else aSau += a; }
                        tH = cuc[tdN[itH]] - 1;
                        lc.Doan[tH] = new int[] { soS, tH + 1 }; lc.A[tH] = aTruoc / 4;
                        lc.Doan.Add(new int[] { cuc[tdX[itH]], soS }); lc.A.Add(aSau / 4); lc.DoanGoc.Add(-2 - itH);
                        lc.QCoDinh[soS] = 2 * b.qvt; lc.QCoDinh[cuc[tdX[itH]]] = -b.qvt;
                    }
                    // đặc tính đóng của từng nút (cùng P0; QVT chảy trong vùng ⇒ không gộp được)
                    DacTinh[] dt = new DacTinh[soS]; bool duoc = !duoiE;
                    for (int i = soS - 1; i >= 0 && duoc; i--)
                    {
                        int v = nutS[i];
                        List<DacTinh> ds = new List<DacTinh>();
                        if (tapH.Contains(v)) ds.Add(DacTinh.Dau(lc.K[i], b.P0(v)));
                        foreach (int c in con[v]) if (cuc.ContainsKey(c)) ds.Add(DacTinh.QuaDoan(dt[cuc[c]], aCha[c], (m.Nut[c].Z - m.Nut[v].Z) / TriSoTl.M_MPA));
                        dt[i] = DacTinh.Gop(ds);
                        if (dt[i] == null) duoc = false;
                    }
                    if (ChiQct && duoc)
                    {
                        // cùng P0 thì mọi q ∝ √(P − P0) ⇒ Q_CT = q1·Q_E/q_min, khỏi lặp GGA; sát Q_yc thì vẫn giải đủ
                        double[] p = new double[soS]; p[0] = 1; double qNhoNhat = double.PositiveInfinity;
                        for (int i = 0; i < soS; i++)
                        {
                            if (lc.K[i] > 0) qNhoNhat = Math.Min(qNhoNhat, lc.K[i] * Math.Sqrt(p[i]));
                            foreach (int c in con[nutS[i]]) if (cuc.ContainsKey(c)) p[cuc[c]] = p[i] / (1 + aCha[c] * dt[cuc[c]].B());
                        }
                        kq.Qct = kq.Q1 * Math.Sqrt(dt[0].B()) / qNhoNhat;
                        if (Math.Abs(kq.Qct - kq.Qyc) > 1e-6 * kq.Qyc) return kq;
                    }
                    double pE; KqLuoi kl;
                    for (int lan = 0; ; lan++)
                    {
                        kl = GiaiLuoi.GiaiTheoQ1(lc, kq.Q1, out pE);
                        if (kl.Loi != "") { kq.Loi.Add(kl.Loi); return kq; }
                        if (kl.SaiSo > GiaiLuoi.SAI_SO_MAX) { kq.Loi.Add("lỗi nội bộ: cân bằng khối lượng lệch " + kl.SaiSo.ToString("E2", CultureInfo.InvariantCulture)); return kq; }
                        if (itH < 0 || lan > 0) break;
                        double q0 = kl.Q[tH], q2 = q0 + 2 * b.qvt, aKia = aNua[itH][1 - kH];
                        if (aKia * q0 * q0 <= aTruoc * q0 * q0 + aSau * q2 * q2) break;
                        lc.Doan[tH] = new int[] { cuc[tdX[itH]], tH + 1 }; lc.A[tH] = aKia / 4;      // nửa kia nặng hơn ⇒ nửa kia quyết định P_x, giải lại
                    }
                    double qct = 0; int hSao = -1; double tiMin = double.MaxValue;
                    for (int i = 0; i < lc.SoNut; i++)
                    {
                        if (!(lc.K[i] > 0)) continue;
                        qct += kl.QDau[i];
                        double ti = kl.QDau[i] / kq.Q1;
                        if (ti < tiMin - 1e-15 || (Math.Abs(ti - tiMin) <= 1e-15 && nutS[i] == h0)) { tiMin = ti; hSao = nutS[i]; }
                    }
                    kq.Qct = qct; if (ChiQct) return kq;
                    kq.DauChuDao = hSao; kq.K1 = b.KDau(hSao); kq.P1 = (kq.Q1 / kq.K1) * (kq.Q1 / kq.K1);
                    b.BaoKhac(hSao, h0);
                    kq.Itb = kq.Stt > 0 ? qct / kq.Stt : double.NaN;

                    // kiểm chéo GGA ≡ đặc tính đóng
                    if (duoc)
                    {
                        kq.SaiSoKiemCheo = Math.Abs(dt[0].Q(pE) - qct) / qct;
                        if (kq.SaiSoKiemCheo > 1e-9) { kq.Loi.Add("lỗi nội bộ: hai cách lệch (GGA và đặc tính đóng B.2.10/B.2.11) " + kq.SaiSoKiemCheo.ToString("E2", CultureInfo.InvariantCulture)); return kq; }
                    }

                    // họng rẽ trong vùng: chênh áp đường họng − đường đầu phun tại nút so (j; trên nửa vòng: x), như nhau tới E; > 0 ⇒ dời ĐỀU mọi áp nút của S, giữ q_i (như 4.7.1b)
                    double chenh = double.NaN, qNuaJ = 0;
                    if (trongS)
                    {
                        kq.PSpNutRe = kl.P[cuc[j]]; kq.PHongNutRe = pHong;
                        chenh = pHong - kl.P[cuc[j]];
                    }
                    if (itH >= 0)
                    {
                        List<int> nu = nuaTd[itH][kH]; double px = pHong;
                        qNuaJ = kl.Q[tH] / 2 + b.qvt;
                        for (int i = vH; i + 1 < nu.Count; i++)
                        {
                            int s = DoanGiua(nu[i], nu[i + 1]);
                            px += b.OngCua(s).a * qNuaJ * qNuaJ + (m.Nut[nu[i]].Z - m.Nut[nu[i + 1]].Z) / TriSoTl.M_MPA;
                            g.CongChuoiQ(chHong, s, qNuaJ);
                        }
                        chenh = px - kl.P[cuc[tdX[itH]]];
                    }
                    double thieu = chenh > 0 ? chenh : 0;
                    if (duoiE)
                    {
                        kq.DoiAp = thieu;
                        b.Bao("Thông tin: tủ họng bất lợi rẽ trong vùng sprinkler — ống từ nút rẽ về nguồn tính với Q_sprinkler + QVT [KBT:25].");
                    }
                    double[] P = new double[soS];
                    for (int i = 0; i < soS; i++) P[i] = kl.P[i] + thieu;

                    // nút + đoạn của S
                    for (int i = 0; i < soS; i++)
                    {
                        int v = nutS[i]; bool laJ = trongS && v == j;
                        g.Nut(v, P[i], kl.QDau[i], laJ ? b.qvt : 0, tapH.Contains(v) ? b.CcDau : laJ ? CC_MAX : "TCVN 7336:2021 B.2.8, B.2.10");
                    }
                    Chuoi[] chKhoi = new Chuoi[nq];       // tổn thất nửa thắng n → x (đường đầu phun) của khối dưới E
                    for (int i = 1; i < soS; i++)
                    {
                        int v = nutS[i], s = doanCha[v]; double qd = Math.Abs(kl.Q[i - 1]);
                        // áp ghi thẳng: P nút E có thể bị DatP lên max(Psp, Phong) sau này (DanhNhan không được lấy áp đó)
                        if (s >= 0) { g.DoanP(s, v, cha[v], qd, P[i], P[cuc[cha[v]]], 0, ""); continue; }
                        // đoạn tương đương dưới E: mỗi nửa Q_tđ/2 (sau j thêm QVT), P nút trên nửa = P_n + Σ; max(P_x,1; P_x,2) = P_x của GGA (mục 4.3b bước 6)
                        int it = -2 - s;
                        Di dk = new Di(this, g, kq);
                        dk.Pd = new double[] { P[cuc[tdN[it]]], double.NaN }; dk.Cd = new Chuoi[] { new Chuoi(), null }; dk.Q = qd;
                        if (it == itH) { dk.J = j; dk.PHong = pHong; dk.CHong = chHong; dk.NhanhHong = nhanhHong; }
                        g.Khoi = it + 1;
                        bool okN = dk.HaiNua(nuaTd[it][0], nuaTd[it][1], quy[it].Cung[chon[it]]);
                        g.Khoi = 0;
                        if (!okN) return kq;
                        double lech = dk.P - P[cuc[tdX[it]]];
                        if (Math.Abs(lech) > 1e-9 + kl.LechAp) { kq.Loi.Add("lỗi nội bộ: hai nửa khối vòng lệch áp giải mạng " + lech.ToString("E2", CultureInfo.InvariantCulture)); return kq; }
                        chKhoi[it] = dk.Cd[0];
                        if (it == itH) kq.PSpNutRe -= thieu;      // P_sprinkler(j) trước khi dời
                    }
                    // tổn thất dọc hai đường tới E theo lưu lượng GGA (qua khối: các đoạn nửa thắng): đầu phun từ h*, họng rẽ trong vùng từ j (trên nửa vòng: x)
                    Chuoi[] cd = new Chuoi[] { new Chuoi(), duoiE ? chHong : null };
                    for (int t = 0; t < 2; t++)
                    {
                        if (cd[t] == null) continue;
                        for (int v = t == 0 ? hSao : trongS ? j : tdX[itH]; v != E; v = cha[v])
                        {
                            int s = doanCha[v];
                            if (s >= 0) { g.CongChuoiQ(cd[t], s, Math.Abs(kl.Q[cuc[v] - 1])); continue; }
                            cd[t].Ngang += chKhoi[-2 - s].Ngang; cd[t].Dung += chKhoi[-2 - s].Dung;
                        }
                    }
                    Di di = new Di(this, g, kq);
                    di.Pd = new double[] { kl.P[0], kl.P[0] + chenh }; di.Cd = cd; di.Q = qct + (duoiE ? b.qvt : 0);
                    di.J = duoiE ? -1 : j; di.PHong = pHong; di.CHong = chHong; di.NhanhHong = nhanhHong;
                    if (trongS) di.GhiNhanh(P[cuc[j]]);
                    di.TaiNut(E);
                    for (int i = 0; i + 1 < truc.Count; i++)
                    {
                        int s = doanCha[truc[i]];
                        if (s >= 0) { if (!di.QuaDoan(s, truc[i], truc[i + 1])) return kq; di.TaiNut(truc[i + 1]); continue; }
                        int it = -2 - s;
                        g.Khoi = it + 1;
                        bool ok = di.HaiNua(nuaTd[it][0], nuaTd[it][1], quy[it].Cung[chon[it]]);
                        g.Khoi = 0;
                        if (!ok) return kq;
                    }
                    di.TaiNguon();
                    // đánh số: nhãn 1 = h*, rồi theo đường chủ đạo (dừng ở n của đoạn tương đương trên trục — nút hai nửa đánh theo Di)
                    double[] lCha = new double[N];
                    for (int v = 0; v < N; v++) lCha[v] = doanCha[v] >= 0 ? m.Doan[doanCha[v]].L : doanCha[v] <= -2 ? lTd[-2 - doanCha[v]] : 0;
                    DanhSo ds2 = new DanhSo(m, con, lCha);
                    ds2.NhanNut(hSao);
                    List<int> chinh = new List<int>();
                    for (int v = hSao; v >= 0; v = cha[v]) { chinh.Add(v); if (doanCha[v] <= -2 && truc.Contains(v)) break; }
                    HashSet<int> tapChinh = new HashSet<int>(chinh);
                    foreach (int v in chinh) { ds2.NhanhBen(v, tapChinh); ds2.NhanNut(v); }
                    foreach (int v in di.ThuTu) { if (nhanhHong != null && v == j) ds2.Chuoi(nhanhHong); ds2.NhanNut(v); }
                    if (nhanhHong != null) ds2.Chuoi(nhanhHong);
                    foreach (int v in new List<int>(g.nut.Keys)) ds2.NhanNut(v);   // nút hai nửa của đoạn tương đương dưới E: sau đường chính, không dòng nào thiếu nhãn
                    g.DanhNhan(ds2.Nhan);
                    b.HoanTat(kq, g, di.Pd, di.Q, di.Cd, kl.LechAp);
                    return kq;
                }

                // đường ÍT SỨC CẢN NHẤT (Σa) từ c tới một nút của tập đích, không đi xuyên tập đích; trả đường c → đích (c thuộc đích ⇒ chỉ [c]). Cả QVT đi một đường nên không thấp hơn
                // phân lưu thật; theo Σa chứ không theo số đoạn: ống vẽ liền hay cắt khúc cho cùng kết quả. Đoạn thiếu DN chỉ đi khi không còn đường khác (rồi báo lỗi)
                List<int> DuongToi(int c, HashSet<int> dich, double[] ve)
                {
                    Dictionary<int, int> tr = new Dictionary<int, int>(); Dictionary<int, double> ma = new Dictionary<int, double>(); HashSet<int> xong = new HashSet<int>();
                    VungTinh.DongUuTien q = new VungTinh.DongUuTien(); q.Them(0, c); tr[c] = -1; ma[c] = 0;
                    int j = -1; double dj = 0;
                    while (q.Dem > 0)
                    {
                        double d0; int u = q.Lay(out d0);
                        if (j >= 0 && d0 > dj * (1 + 1e-6)) break;
                        if (!xong.Add(u)) continue;
                        if (dich.Contains(u))
                        {   // tủ đúng giữa khe: hai đầu khe ngang nhau ⇒ rẽ vào nút xa nguồn hơn, vẫn bằng ⇒ nút có đường về nguồn tổn thất hơn, rồi nút chỉ số nhỏ
                            int xa = j < 0 ? 1 : VungTinh.SoXa(b.distSrc, b.canSrc, u, j); if (xa == 0 && Math.Abs(ve[u] - ve[j]) > 1e-9 * ve[u]) xa = ve[u] > ve[j] ? 1 : -1;
                            if (j < 0) dj = d0;
                            if (xa > 0 || (xa == 0 && u < j)) j = u;
                            continue;
                        }
                        foreach (int s in m.Nut[u].Ke)
                        {
                            if (!song[s]) continue;
                            int v = m.Doan[s].Khac(u); double cu, d = d0 + (b.XemOng(s).Loi != "" ? 1e6 : b.XemOng(s).a);
                            if (xong.Contains(v) || (ma.TryGetValue(v, out cu) && d >= cu)) continue;
                            ma[v] = d; tr[v] = u; q.Them(d, v);
                        }
                    }
                    if (j < 0) return null;
                    List<int> kq = new List<int>();
                    for (int v = j; v >= 0; v = tr[v]) kq.Insert(0, v);
                    return kq;
                }

                int DoanGiua(int u, int v)
                {
                    foreach (int s in m.Nut[u].Ke) if (song[s] && m.Doan[s].Khac(u) == v) return s;
                    return b.DoanGiua(u, v);
                }

                // đi trục: cộng áp theo đoạn, chia ½ Q ở vòng. Hai đường kiểm soát 0 = từ đầu chủ đạo h*, 1 = từ tủ c* (NaN / null khi chưa tới nút rẽ j) cùng đi tới bơm:
                // 20 % cục bộ (B.3.13) của hai đường khác nhau nên so ở nút rồi bỏ đường nhỏ hơn thì PB có thể thấp. Áp nút = lớn hơn trong hai đường
                class Di
                {
                    Mang mg; Ghi g; KetQuaMang kq;
                    public double[] Pd; public Chuoi[] Cd; public double Q, PHong; public Chuoi CHong; public int J = -1; public List<int> NhanhHong; public bool HongDaGop;
                    public double P { get { return Lon(Pd); } }
                    public List<int> ThuTu = new List<int>();     // thứ tự đánh số các nút sau E (đường thắng trước)
                    bool daGhiNhanh;
                    public Di(Mang mg, Ghi g, KetQuaMang kq) { this.mg = mg; this.g = g; this.kq = kq; }

                    public void TaiNut(int v)
                    {
                        if (J >= 0 && v == J && !HongDaGop) { HongDaGop = true; ReHong(Pd, Cd); Q += mg.b.qvt; }
                        g.Nut(v, P, 0, v == J ? mg.b.qvt : 0, v == J ? CC_MAX : CC_B25);
                        if (v == J) { g.DatP(v, P); GhiNhanh(P); }
                        ThuTu.Add(v);
                    }

                    // tại nút rẽ j: đường họng nhập vào
                    void ReHong(double[] p, Chuoi[] c) { kq.PSpNutRe = p[0]; kq.PHongNutRe = PHong; p[1] = PHong; c[1] = CHong.Sao(); }

                    // nút + đoạn nhánh c* → j (Q = QVT); áp thực = P(j) − Σ(a·QVT² + dz) phía j
                    public void GhiNhanh(double pj)
                    {
                        if (daGhiNhanh || NhanhHong == null) return;
                        daGhiNhanh = true;
                        int n = NhanhHong.Count;
                        double[] p = new double[n];
                        p[n - 1] = pj;
                        for (int i = n - 2; i >= 0; i--)
                        {
                            int s = mg.DoanGiua(NhanhHong[i], NhanhHong[i + 1]);
                            p[i] = p[i + 1] - mg.b.OngCua(s).a * mg.b.qvt * mg.b.qvt - (mg.m.Nut[NhanhHong[i]].Z - mg.m.Nut[NhanhHong[i + 1]].Z) / TriSoTl.M_MPA;
                        }
                        for (int i = 0; i + 1 < n; i++)
                        {
                            int s = mg.DoanGiua(NhanhHong[i], NhanhHong[i + 1]);
                            g.Nut(NhanhHong[i], p[i], 0, 0, i == 0 ? CC_TU : CC_B25);
                            g.DoanP(s, NhanhHong[i], NhanhHong[i + 1], mg.b.qvt, p[i], p[i + 1], 0, "");
                        }
                        kq.ApHong = p[0];
                    }

                    public bool QuaDoan(int s, int xa, int gan)
                    {
                        Ong o = mg.b.OngCua(s);
                        if (o.Loi != "") { kq.Loi.Add(o.Loi); return false; }
                        double p0 = P, dp = o.a * Q * Q + (mg.m.Nut[xa].Z - mg.m.Nut[gan].Z) / TriSoTl.M_MPA;
                        Pd[0] += dp; Pd[1] += dp;
                        g.DoanP(s, xa, gan, Q, p0, P, 0, "");
                        foreach (Chuoi c in Cd) if (c != null) g.CongChuoiQ(c, s, Q);
                        return true;
                    }

                    // hai nửa vòng e → x, mỗi nửa ½ Q (B.2.12); nửa chứa j: đường họng nhập tại j, sau j nửa đó mang thêm QVT. Mỗi đường lấy nửa bất lợi của nó
                    public bool HaiNua(List<int> n1, List<int> n2, HashSet<int> cung)
                    {
                        List<int>[] nua = new List<int>[] { n1, n2 };
                        double[][] pk = new double[2][]; Chuoi[][] ck = new Chuoi[2][]; bool coHong = false;
                        List<int>[] thu = new List<int>[2];
                        for (int k = 0; k < 2; k++)
                        {
                            double[] p = (double[])Pd.Clone(); double q = Q / 2; Chuoi[] ch = new Chuoi[] { Cd[0].Sao(), Cd[1] == null ? null : Cd[1].Sao() };
                            thu[k] = new List<int>();
                            for (int i = 0; i + 1 < nua[k].Count; i++)
                            {
                                int xa = nua[k][i], gan = nua[k][i + 1];
                                int s = mg.DoanGiua(xa, gan);
                                Ong o = mg.b.OngCua(s);
                                if (o.Loi != "") { kq.Loi.Add(o.Loi); return false; }
                                double p0 = Lon(p), dp = o.a * q * q + (mg.m.Nut[xa].Z - mg.m.Nut[gan].Z) / TriSoTl.M_MPA;
                                p[0] += dp; p[1] += dp;
                                g.DoanP(s, xa, gan, q, p0, Lon(p), k + 1, cung != null && cung.Contains(s) ? "/2" : "", q > Q / 2);
                                foreach (Chuoi c in ch) if (c != null) g.CongChuoiQ(c, s, q);
                                if (i + 2 >= nua[k].Count) continue;
                                bool laJ = J >= 0 && gan == J && !HongDaGop;
                                if (laJ) { coHong = true; ReHong(p, ch); q += mg.b.qvt; }
                                g.Nut(gan, Lon(p), 0, laJ ? mg.b.qvt : 0, laJ ? CC_MAX : CC_B212);
                                if (laJ) { g.DatP(gan, Lon(p)); GhiNhanh(Lon(p)); }
                                thu[k].Add(gan);
                            }
                            pk[k] = p; ck[k] = ch;
                        }
                        double px1 = Lon(pk[0]), px2 = Lon(pk[1]); int w = px2 > px1 ? 1 : 0;
                        for (int t = 0; t < 2; t++) { int nx = pk[1][t] > pk[0][t] || double.IsNaN(pk[0][t]) ? 1 : 0; Pd[t] = pk[nx][t]; Cd[t] = ck[nx][t]; }
                        if (g.Khoi > 0) { kq.PxKhoi[g.Khoi - 1][0] = px1; kq.PxKhoi[g.Khoi - 1][1] = px2; }
                        if (coHong) { HongDaGop = true; Q += mg.b.qvt; }
                        ThuTu.AddRange(thu[w]); ThuTu.AddRange(thu[1 - w]);
                        int x = n1[n1.Count - 1];
                        if (J >= 0 && x == J && !HongDaGop) { HongDaGop = true; ReHong(Pd, Cd); Q += mg.b.qvt; }
                        g.Nut(x, P, 0, x == J ? mg.b.qvt : 0, "TCVN 7336:2021 B.2.12 — lấy nửa bất lợi (áp lớn hơn) [KBT:22, 57]");
                        if (x == J) { g.DatP(x, P); GhiNhanh(P); }
                        ThuTu.Add(x);
                        return true;
                    }

                    // tủ ẢO (không có tủ trên bản vẽ, họng chung) tại nguồn: đường họng = nhánh giả định; Q nguồn = Q_CT + QVT
                    public void TaiNguon()
                    {
                        if (mg.b.hg == null || !mg.b.chung || !mg.b.tuAo) return;
                        PHong = mg.b.rCStar; CHong = new Chuoi(); CHong.Ngang = mg.b.aNhanhAo * mg.b.qvt * mg.b.qvt;
                        ReHong(Pd, Cd);
                        Q += mg.b.qvt;
                        g.Nut(mg.b.src, P, 0, mg.b.qvt, CC_MAX + " (tủ ảo tại nguồn)");
                        g.DatP(mg.b.src, P);
                    }
                }

                // ---------- GIẢI MẠNG toàn cục ----------
                // mạng con còn sống: nút 0 = gốc; đầu vùng tính mở, tủ (c* chung mạch, hoặc tủ đang xét của mạch riêng) lấy ra QVT cố định
                LuoiCon DungLuoi(out List<int> nutS, out Dictionary<int, int> cuc, out string loi)
                {
                    loi = ""; nutS = new List<int>(); cuc = new Dictionary<int, int>();
                    nutS.Add(goc); cuc[goc] = 0;
                    for (int s = 0; s < m.Doan.Count; s++)
                    {
                        if (!song[s]) continue;
                        foreach (int v in new int[] { m.Doan[s].Tu, m.Doan[s].Toi }) if (!cuc.ContainsKey(v)) { cuc[v] = nutS.Count; nutS.Add(v); }
                    }
                    LuoiCon lc = new LuoiCon();
                    lc.SoNut = nutS.Count; lc.NutGoc = nutS.ToArray(); lc.Z = new double[lc.SoNut]; lc.K = new double[lc.SoNut];
                    lc.ZDau = new double[lc.SoNut]; lc.QCoDinh = new double[lc.SoNut]; lc.Nguon = 0;
                    for (int i = 0; i < lc.SoNut; i++)
                    {
                        int v = nutS[i]; lc.Z[i] = m.Nut[v].Z; lc.ZDau[i] = double.NaN;
                        bool tu = m.Nut[v].Loai == LoaiNut.Hong && !b.tuLaDau;
                        if (tapH.Contains(v) && !tu) { lc.K[i] = b.KDau(v); lc.ZDau[i] = m.Nut[v].ZDau; }
                        if (tu && (tapH.Contains(v) || (cStarTrongMang && v == b.cStar))) lc.QCoDinh[i] = b.qvt;
                    }
                    for (int s = 0; s < m.Doan.Count; s++)
                    {
                        if (!song[s]) continue;
                        Ong o = b.OngCua(s);
                        if (o.Loi != "") { loi = o.Loi; return null; }
                        lc.Doan.Add(new int[] { cuc[m.Doan[s].Tu], cuc[m.Doan[s].Toi] }); lc.A.Add(o.a); lc.DoanGoc.Add(s);
                    }
                    return lc;
                }

                // Mạch họng riêng có vòng (H = {tủ}, gốc = nguồn họng): Σa·Q² từ tủ về nguồn. dung = số vào PB_VT: mỗi nửa vòng ½ QVT, lấy nửa lớn hơn (B.2.12, #14), hoặc giải mạng khi chọn cách đó;
                // that = giải mạng (NaN: không ra), để CHỌN tủ (theo số ½ Q thì vòng nào cũng ra tủ sát chỗ cấp: một nửa dài gần trọn vòng). dung ≥ that ở mọi tủ ⇒ PB_VT của tủ chọn theo that đủ cho mọi tủ
                public string MaHong(out double dung, out double that, out string thay)
                {
                    dung = that = double.NaN; thay = "";
                    string l = QuyKhoi(); if (l != "") return l;
                    double cau = 0, vong = 0, q2 = b.qvt * b.qvt;
                    foreach (List<int> k in khoiDoan) if (k.Count == 1) { Ong o = b.OngCua(k[0]); if (o.Loi != "") return o.Loi; cau += o.a * q2; }
                    foreach (KhoiQuy kv in quy)
                    {
                        double lon = 0;
                        foreach (List<int> nua in kv.Nua[0])
                        {
                            double t = 0;
                            for (int i = 0; i + 1 < nua.Count; i++) { Ong o = b.OngCua(DoanGiua(nua[i], nua[i + 1])); if (o.Loi != "") return o.Loi; t += o.a * q2 / 4; }
                            lon = Math.Max(lon, t);
                        }
                        vong += lon;
                    }
                    List<int> nutS; Dictionary<int, int> cuc; LuoiCon lc = DungLuoi(out nutS, out cuc, out l); if (l != "") return l;
                    KqLuoi kl = GiaiLuoi.Giai(lc, 0, null);
                    bool hong = kl.Loi != "" || kl.SaiSo > GiaiLuoi.SAI_SO_MAX;
                    if (hong && dv.LuonGiaiMang) return "mạch họng riêng: giải mạng không ra (" + kl.Loi + ")";
                    that = hong ? double.NaN : -kl.P[cuc[H[0]]] - (m.Nut[H[0]].Z - m.Nut[goc].Z) / TriSoTl.M_MPA;
                    dung = dv.LuonGiaiMang ? that : cau + vong;
                    thay = dv.LuonGiaiMang ? SoVn.Viet(that, 5) + " (giải mạng)"
                        : SoVn.Viet(cau, 5) + " (ống một đường, QVT) + " + SoVn.Viet(vong, 5) + " (qua vòng: nửa bất lợi, ½ QVT)";
                    return "";
                }

                public KetQuaMang GiaiToanMang(KetQuaMang kq, int h0)
                {
                    int N = m.Nut.Count;
                    List<int> nutS; Dictionary<int, int> cuc; string loi;
                    LuoiCon lc = DungLuoi(out nutS, out cuc, out loi);
                    if (loi != "") { kq.Loi.Add(loi); return kq; }
                    double pNg;
                    KqLuoi kl = GiaiLuoi.GiaiTheoQ1(lc, kq.Q1, out pNg);
                    if (kl.Loi != "") { kq.Loi.Add(kl.Loi); return kq; }
                    if (kl.SaiSo > GiaiLuoi.SAI_SO_MAX) { kq.Loi.Add("lỗi nội bộ: cân bằng khối lượng lệch " + kl.SaiSo.ToString("E2", CultureInfo.InvariantCulture)); return kq; }
                    double qct = 0; int hSao = -1; double tiMin = double.MaxValue;
                    for (int i = 0; i < lc.SoNut; i++)
                    {
                        if (!(lc.K[i] > 0)) continue;
                        qct += kl.QDau[i];
                        double ti = kl.QDau[i] / kq.Q1;
                        if (ti < tiMin - 1e-15 || (Math.Abs(ti - tiMin) <= 1e-15 && nutS[i] == h0)) { tiMin = ti; hSao = nutS[i]; }
                    }
                    kq.Qct = qct; kq.DauChuDao = hSao; kq.K1 = b.KDau(hSao); kq.P1 = (kq.Q1 / kq.K1) * (kq.Q1 / kq.K1);
                    kq.Itb = kq.Stt > 0 ? qct / kq.Stt : double.NaN;
                    b.BaoKhac(hSao, h0);
                    // họng: đông cứng q_i, dời đều mọi áp nút
                    double[] P = (double[])kl.P.Clone();
                    double qNg = qct, chenh = double.NaN;      // chênh áp đường họng − đường đầu phun, như nhau tới nguồn
                    if (b.hg != null && b.chung)
                    {
                        // so tại j = c* (tủ trong mạng, nhánh rỗng ⇒ P_họng(j) = PVT) hoặc tại nguồn (tủ ảo): P(j) = P_sp + max(0; chênh) = max(P_sp; P_họng)
                        if (cStarTrongMang) { chenh = b.pvt - P[cuc[b.cStar]]; kq.TuHong = b.cStar; kq.NutRe = b.cStar; qNg = qct + b.qvt; kq.PSpNutRe = P[cuc[b.cStar]]; kq.PHongNutRe = b.pvt; }
                        else if (b.tuAo) { chenh = b.rCStar - pNg; qNg = qct + b.qvt; kq.PSpNutRe = pNg; kq.PHongNutRe = b.rCStar; }
                        kq.DoiAp = chenh > 0 ? chenh : 0;
                        for (int i = 0; i < P.Length; i++) P[i] += kq.DoiAp;
                    }
                    kq.NutE = -1; kq.NutM = -1; kq.NutS = -1;
                    Ghi g = new Ghi(b, kq);
                    // cây cha theo lưu lượng VÀO lớn nhất (dòng thế: không chu trình)
                    int[] cha = new int[N], doanCha = new int[N]; double[] qVao = new double[N];
                    for (int i = 0; i < N; i++) { cha[i] = -2; doanCha[i] = -1; qVao[i] = -1; }
                    for (int t = 0; t < lc.Doan.Count; t++)
                    {
                        int s = lc.DoanGoc[t], u = nutS[lc.Doan[t][0]], v = nutS[lc.Doan[t][1]];
                        double qd = kl.Q[t];
                        int xa = qd >= 0 ? v : u, gan = qd >= 0 ? u : v;
                        g.Doan(s, xa, gan, Math.Abs(qd), 0, "", P[cuc[xa]], P[cuc[gan]]);
                        if (xa != b.src && Math.Abs(qd) > qVao[xa]) { qVao[xa] = Math.Abs(qd); cha[xa] = gan; doanCha[xa] = s; }
                    }
                    cha[b.src] = -1;
                    for (int i = 0; i < lc.SoNut; i++) g.Nut(nutS[i], P[i], kl.QDau[i], 0, tapH.Contains(nutS[i]) ? b.CcDau : CC_GGA);
                    // tổn thất dọc hai đường về nguồn theo cây dòng
                    Chuoi[] cd = new Chuoi[] { new Chuoi(), double.IsNaN(chenh) ? null : new Chuoi() };
                    if (b.tuAo && cd[1] != null) cd[1].Ngang = b.aNhanhAo * b.qvt * b.qvt;
                    for (int t = 0; t < 2; t++)
                    {
                        if (cd[t] == null || (t == 1 && b.tuAo)) continue;
                        int dem = 0;
                        for (int v = t == 0 ? hSao : b.cStar; v != b.src && cha[v] >= 0 && dem++ < N; v = cha[v])
                            g.CongChuoiQ(cd[t], doanCha[v], Math.Abs(kl.Q[lc.DoanGoc.IndexOf(doanCha[v])]));
                    }
                    // đánh số theo cây dòng
                    List<int>[] con = new List<int>[N];
                    foreach (int v in nutS) con[v] = new List<int>();
                    foreach (int v in nutS) if (cha[v] >= 0) con[cha[v]].Add(v);
                    double[] lCha = new double[N];
                    for (int v = 0; v < N; v++) lCha[v] = doanCha[v] >= 0 ? m.Doan[doanCha[v]].L : 0;
                    DanhSo ds = new DanhSo(m, con, lCha);
                    ds.NhanNut(hSao);
                    List<int> chinh = new List<int>();
                    for (int v = hSao; v >= 0 && chinh.Count <= N; v = cha[v]) chinh.Add(v);
                    HashSet<int> tapChinh = new HashSet<int>(chinh);
                    foreach (int v in chinh) { ds.NhanhBen(v, tapChinh); ds.NhanNut(v); }
                    foreach (int v in nutS) ds.NhanNut(v);
                    g.DanhNhan(ds.Nhan);
                    b.HoanTat(kq, g, new double[] { pNg, pNg + chenh }, qNg, cd, kl.LechAp);
                    return kq;
                }
            }

            // ---------- ghi bảng NÚT / ĐOẠN ----------
            class Ghi
            {
                Bo b; KetQuaMang kq;
                public Dictionary<int, KqNut> nut = new Dictionary<int, KqNut>();
                public List<KqDoan> doan = new List<KqDoan>();
                List<int[]> doanNut = new List<int[]>();     // {xa, gần}
                List<string> hauTo = new List<string>();
                public int Khoi;                              // số khối vòng của dòng nửa vòng đang ghi (KqDoan.KhoiVong)
                public Ghi(Bo b, KetQuaMang kq) { this.b = b; this.kq = kq; }

                public void Nut(int v, double p, double qDau, double qBen, string canCu)
                {
                    if (nut.ContainsKey(v)) { if (qBen > 0) nut[v].QBen += qBen; return; }
                    KqNut k = new KqNut();
                    k.Nut = v; k.Loai = b.m.Nut[v].Loai; k.Z = b.m.Nut[v].Z; k.P = p; k.QDau = qDau; k.QBen = qBen; k.CanCu = canCu;
                    nut[v] = k;
                }

                public void DatP(int v, double p) { KqNut k; if (nut.TryGetValue(v, out k)) k.P = p; }

                public void Doan(int s, int xa, int gan, double q, int duongVong, string hau)
                {
                    DoanP(s, xa, gan, q, double.NaN, double.NaN, duongVong, hau);
                }
                public void Doan(int s, int xa, int gan, double q, int duongVong, string hau, double pXa, double pGan)
                {
                    DoanP(s, xa, gan, q, pXa, pGan, duongVong, hau);
                }

                public void DoanP(int s, int xa, int gan, double q, double pXa, double pGan, int duongVong, string hau, bool themQvt = false)
                {
                    if (b.LaAo(s)) return;
                    DoanMang dm = b.m.Doan[s];
                    Ong o = b.OngCua(s);
                    KqDoan k = new KqDoan();
                    k.Doan = s; k.Dn = dm.Dn; k.D = o.d; k.L = dm.L; k.Kt = o.Kt; k.A = o.A; k.Q = q;
                    k.V = VanToc(q, o.d); k.DeltaP = o.a * q * q; k.DeltaZ = (b.m.Nut[xa].Z - b.m.Nut[gan].Z) / TriSoTl.M_MPA;
                    k.PDau = pXa; k.PCuoi = pGan; k.Dung = dm.OngDung; k.DuongVong = duongVong; k.NuaVong = duongVong > 0; k.KhoiVong = duongVong > 0 ? Khoi : 0;
                    k.CanCu = duongVong > 0 ? CC_B212 : CC_B25;
                    if (dm.NhanhHong) k.GhiChu = "nhánh họng";
                    if (duongVong > 0) k.GhiChu = "½ Q" + (themQvt ? " + QVT" : "") + ", nửa vòng " + duongVong;
                    if (dm.OngDung) k.GhiChu = (k.GhiChu == "" ? "" : k.GhiChu + "; ") + "ống đứng";
                    doan.Add(k); doanNut.Add(new int[] { xa, gan }); hauTo.Add(hau == "nhánh họng QVT" ? "" : hau);
                }

                public void CongChuoi(Chuoi ch, int s, double q) { CongChuoiQ(ch, s, q); }
                public void CongChuoiQ(Chuoi ch, int s, double q)
                {
                    double dp = b.OngCua(s).a * q * q;
                    if (b.LaDung(s)) ch.Dung += dp; else ch.Ngang += dp;
                }

                // điền PDau/PCuoi chưa có theo P nút, gán nhãn, sắp NÚT theo nhãn
                public void DanhNhan(Dictionary<int, int> nhan)
                {
                    for (int i = 0; i < doan.Count; i++)
                    {
                        KqDoan k = doan[i]; int xa = doanNut[i][0], gan = doanNut[i][1];
                        if (double.IsNaN(k.PDau) && nut.ContainsKey(xa)) k.PDau = nut[xa].P;
                        if (double.IsNaN(k.PCuoi) && nut.ContainsKey(gan)) k.PCuoi = nut[gan].P;
                        int a, c;
                        if (nhan.TryGetValue(xa, out a) && nhan.TryGetValue(gan, out c)) k.Nhan = a + "-" + c + hauTo[i];
                    }
                    List<KqNut> ds = new List<KqNut>();
                    foreach (KeyValuePair<int, KqNut> kv in nut)
                    {
                        int so;
                        if (nhan.TryGetValue(kv.Key, out so)) { kv.Value.Nhan = so.ToString(); ds.Add(kv.Value); }
                    }
                    // OrderBy: khoá đọc từ chữ nhãn chỉ tính một lần mỗi dòng; List.Sort tính lại ở mỗi lần so, chiếm quá nửa thời gian giải khi nhiều tủ
                    kq.Nut = ds.OrderBy(delegate(KqNut a) { return int.Parse(a.Nhan); }).ToList();
                    kq.Doan = doan.OrderBy(ThuTuDoan).ToList();
                }

                static double ThuTuDoan(KqDoan k)
                {
                    if (string.IsNullOrEmpty(k.Nhan)) return 1e9;
                    string s = k.Nhan; int g = s.IndexOf('-');
                    int a; if (!int.TryParse(s.Substring(0, g), out a)) return 1e9;
                    return a + (s.EndsWith("/2") ? 0.5 : 0);
                }
            }

            internal static double VanToc(double q, double dmm)
            {
                if (!(dmm > 0)) return double.NaN;
                return 4 * (q / 1000) / (Math.PI * (dmm / 1000) * (dmm / 1000));
            }

            // ---------- đánh số nút (mục 4.9) ----------
            class DanhSo
            {
                MangOng m; List<int>[] con; double[] lCha;     // lCha[v]: chiều dài đoạn v → cha (đoạn tương đương: L nửa thắng)
                public Dictionary<int, int> Nhan = new Dictionary<int, int>();
                int k = 1;
                Dictionary<int, double> dai = new Dictionary<int, double>();
                public DanhSo(MangOng m, List<int>[] con, double[] lCha) { this.m = m; this.con = con; this.lCha = lCha; }

                public void NhanNut(int v) { if (v >= 0 && !Nhan.ContainsKey(v)) Nhan[v] = k++; }

                double Dai(int v)
                {
                    double d;
                    if (dai.TryGetValue(v, out d)) return d;
                    // hậu tự lặp
                    Stack<int[]> st = new Stack<int[]>(); st.Push(new int[] { v, 0 });
                    while (st.Count > 0)
                    {
                        int[] f = st.Peek(); int u = f[0];
                        List<int> cs = con[u] ?? new List<int>();
                        if (f[1] < cs.Count) { int c = cs[f[1]++]; if (!dai.ContainsKey(c)) st.Push(new int[] { c, 0 }); continue; }
                        st.Pop();
                        double mx = 0;
                        foreach (int c in cs) mx = Math.Max(mx, dai[c] + lCha[c]);
                        dai[u] = mx;
                    }
                    return dai[v];
                }

                List<int> ConXep(int v, HashSet<int> tru)
                {
                    List<int> ds = new List<int>();
                    if (con[v] == null) return ds;
                    foreach (int c in con[v]) if (tru == null || !tru.Contains(c)) ds.Add(c);
                    ds.Sort(delegate(int a, int b) { double da = Dai(a) + lCha[a], db = Dai(b) + lCha[b]; int s = db.CompareTo(da); return s != 0 ? s : a.CompareTo(b); });
                    return ds;
                }

                public void NhanhBen(int v, HashSet<int> chinh) { foreach (int c in ConXep(v, chinh)) DanhNhanh(c); }

                void DanhNhanh(int goc)
                {
                    Stack<object[]> st = new Stack<object[]>();
                    st.Push(new object[] { goc, ConXep(goc, null), 0 });
                    while (st.Count > 0)
                    {
                        object[] f = st.Peek(); int u = (int)f[0]; List<int> cs = (List<int>)f[1]; int i = (int)f[2];
                        if (i < cs.Count) { f[2] = i + 1; st.Push(new object[] { cs[i], ConXep(cs[i], null), 0 }); continue; }
                        st.Pop(); NhanNut(u);
                    }
                }

                // chuỗi c* → j: đầu xa trước
                public void Chuoi(List<int> ds) { for (int i = 0; i + 1 < ds.Count; i++) NhanNut(ds[i]); }
            }

            // ---------- về bơm, bơm, bể, áp lớn nhất (mục 4.7.3, 4.8) ----------
            // pd, cd: áp tại nguồn và tổn thất dọc đường của hai đường kiểm soát — 0 từ đầu chủ đạo h*, 1 từ tủ c* chung mạch (NaN / null: không có).
            // PB = max(hai đường), mỗi đường cộng cục bộ 20 % của CHÍNH NÓ ([KBT:41]; B.3.13)
            // lechAp: mức lệch cho phép giữa hiệu áp nút và tổng tổn thất do bộ giải tính tuyến tính đoạn gần như không tổn thất (KqLuoi.LechAp)
            void HoanTat(KetQuaMang kq, Ghi g, double[] pd, double qNguon, Chuoi[] cd, double lechAp)
            {
                kq.PNguon = Lon(pd); kq.QNguon = qNguon;
                if (hg != null) { kq.QVT = qvt; kq.PVT = pvt; }
                double sumVb = 0, sumVbVt = 0; List<KqDoan> veBom = new List<KqDoan>(); bool rieng = false, machRieng = hg != null && hg.Rieng && !chiHong;
                for (int i = 0; i < dv.VeBom.Count; i++)
                {
                    DoanVeBom vb = dv.VeBom[i];
                    Ong o = TraOng(vb.Dn, vb.KtGhiDe, vb.L, "đoạn về bơm B" + (i + 1));
                    if (o.Loi != "") { kq.Loi.Add(o.Loi); return; }
                    if (o.Cb != "") Bao(o.Cb);
                    bool gop = vb.CaQ || vb.Hut, haiMach = gop && machRieng;      // ống góp sát bơm, ống hút mang nước của MỌI mạch cùng bơm: sprinkler, họng riêng, ngoài nhà [KBT:24], [KBT:41]
                    double qd = gop ? qNguon + (haiMach ? qvt : 0) + dv.QNgoai : dv.SoTruc == 1 ? qNguon : qNguon / 2;
                    sumVb += o.a * qd * qd;
                    if (machRieng) { double qh = gop ? qd : dv.SoTruc == 1 ? qvt : qvt / 2; sumVbVt += o.a * qh * qh; rieng |= !gop; }
                    KqDoan k = new KqDoan();
                    k.Doan = -1; k.Nhan = "B" + (i + 1); k.Dn = vb.Dn; k.D = o.d; k.L = vb.L; k.Kt = o.Kt; k.A = o.A; k.Q = qd; k.V = VanToc(qd, o.d);
                    k.DeltaP = o.a * qd * qd; k.DeltaZ = 0; k.VeBom = true; k.Hut = vb.Hut;
                    k.CanCu = "TCVN 7336:2021 B.2.5; số trục cấp [KBT:24]";
                    k.GhiChu = (haiMach ? "cả hai mạch: Q_CT + QVT" : gop || dv.SoTruc == 1 ? "cả Q" : "½ Q (2 trục)") + (gop && dv.QNgoai > 0 ? " + Q ngoài nhà" : "") + (vb.Hut ? "; ống hút" : "");
                    kq.Doan.Add(k); veBom.Add(k);
                }
                if (dv.SoTruc == 2 && (kq.CachGiai == "b212" || (kq.CachGiai == "giai_mang" && kq.SoKhoiVong > 0)))
                    kq.CanhBao.Add("Đã xét vòng trên bản vẽ; 2 trục cấp lại chia thêm ½ Q ở đường về bơm — kiểm lại số trục (TL_VE_BOM_SO_TRUC).");
                kq.PH = HongBom.PH(dv);
                double[] pDp = new double[] { kq.P1, pvt }, zDp = new double[] { m.Nut[kq.DauChuDao].ZDau, tuAo ? m.Nut[src].Z + hg.DzNguon : cStar >= 0 ? m.Nut[cStar].Z : double.NaN };
                double[] pb = new double[] { double.NaN, double.NaN }; List<string> thay = new List<string>();
                for (int t = 0; t < 2; t++)
                {
                    if (cd[t] == null) continue;
                    cd[t].Ngang += sumVb;
                    double ma = cd[t].Ngang + cd[t].Dung, cb = HongBom.CucBo(dv, ma), z = (zDp[t] - dv.ZBom) / TriSoTl.M_MPA;
                    pb[t] = pDp[t] + ma + cb + z - kq.PH;
                    double kiem = pd[t] + sumVb + cb + (m.Nut[src].Z - dv.ZBom) / TriSoTl.M_MPA - kq.PH;
                    if (Math.Abs(pb[t] - kiem) > 1e-9 + lechAp) { kq.Loi.Add("lỗi nội bộ: đồng nhất thức PB lệch " + (pb[t] - kiem).ToString("E2", CultureInfo.InvariantCulture)); return; }
                    thay.Add((t == 0 ? "đường đầu phun: " : "đường họng: ") + SoVn.Viet(pDp[t], 5) + " + " + SoVn.Viet(ma, 5) + " + " + SoVn.Viet(cb, 5) + " + " + Ngoac(z) + " − " + Ngoac(kq.PH) + " = " + SoVn.Viet(pb[t], 4));
                }
                kq.PBSp = pb[0]; kq.PBHong = pb[1]; kq.ThayPBHai = string.Join("; ", thay.ToArray());
                int w = pb[1] > pb[0] ? 1 : 0;
                kq.HongThang = w == 1; kq.PB = pb[w];
                kq.PDD1 = cd[w].Ngang; kq.PDD2 = cd[w].Dung; kq.PCB = HongBom.CucBo(dv, kq.PDD1 + kq.PDD2); kq.Z = (zDp[w] - dv.ZBom) / TriSoTl.M_MPA;
                double p = pd[w];
                foreach (KqDoan k in veBom) { k.PDau = p; p += k.DeltaP; k.PCuoi = p; }
                kq.PJ = p;
                if (chiHong)
                {
                    double zNg = m.Nut[src].Z; kq.HongThang = true; kq.Qct = 0; kq.TuHong = cStar; kq.ApHong = pvt;
                    kq.PBVt = kq.PB; kq.PBSp = double.NaN; kq.ThayPBHai = ""; kq.Rc = rCStar; kq.ThayRc = thayRc; kq.ThayPBVt = ThayVt(sumVb, kq.PCB, zNg, kq.PH);
                }
                // mạch họng riêng
                if (machRieng)
                {
                    double zNg = tuAo ? m.Nut[src].Z : m.Nut[nguonCStar].Z;
                    double frNhanh = rCStar - pvt - (tuAo ? hg.DzNguon / TriSoTl.M_MPA : (m.Nut[cStar].Z - zNg) / TriSoTl.M_MPA);
                    double pbVt = rCStar + sumVbVt + HongBom.CucBo(dv, frNhanh + sumVbVt) + (zNg - dv.ZBom) / TriSoTl.M_MPA - kq.PH;
                    kq.CanhBao.Add("Mạch họng riêng: PB_VT = " + SoVn.Viet(pbVt, 4) + " MPa" + (tuAo ? "" : ", nguồn họng " + Ten(nguonCStar)) + "; nếu bơm riêng thì xét riêng cột áp." + (rieng ? " Cùng bơm: ống về bơm không đánh dấu 'cả Q' / 'hút' đang tính cho từng mạch riêng; ống chung hai mạch phải đánh dấu." : ""));
                    kq.PBVt = pbVt; kq.Rc = rCStar; kq.ThayRc = thayRc;
                    kq.ThayPBVt = ThayVt(sumVbVt, HongBom.CucBo(dv, frNhanh + sumVbVt), zNg, kq.PH);
                    kq.TuHong = tuAo ? -1 : cStar;
                    kq.ApHong = pvt + Math.Max(0, Math.Max(kq.PB, pbVt) - pbVt);
                    if (pbVt > kq.PB) kq.PB = pbVt;
                }
                kq.PB_m = TriSoTl.M_MPA * kq.PB;
                string nh;
                double qbt = HongBom.QBomTrong(dv, kq.Qct, kq.Qyc, hg != null ? qvt : 0, out nh);
                kq.NhanhQbom = nh;
                kq.Qbom = qbt + dv.QNgoai;
                kq.WBe = HongBom.TheTichBe(dv, qbt, chiHong ? 60 * TriSoTl.T_HONG_H : dv.TPhut);
                if (dv.QNgoai > 0 && dv.VeBom.Exists(delegate(DoanVeBom v) { return !v.CaQ && !v.Hut; }))
                    kq.CanhBao.Add("Nước ngoài nhà chung bơm: ống về bơm không đánh dấu 'cả Q' / 'hút' không mang Q ngoài; đoạn chung với tuyến ngoài nhà phải đánh dấu.");
                // áp họng tại van c* (chung mạch)
                if (hg != null && !hg.Rieng && !chiHong)
                {
                    if (tuAo) kq.ApHong = kq.PNguon - aNhanhAo * qvt * qvt - hg.DzNguon / TriSoTl.M_MPA;
                    else if (g.nut.ContainsKey(cStar)) kq.ApHong = ApTaiVan(g, kq);
                }
                double vmax = 0;
                foreach (KqDoan k in kq.Doan) if (!double.IsNaN(k.V) && k.V > vmax) vmax = k.V;
                kq.VMax = vmax;
            }

            string ThayVt(double veBom, double cucBo, double zNg, double ph)
            {
                return SoVn.Viet(rCStar, 5) + " + " + SoVn.Viet(veBom, 5) + " + " + SoVn.Viet(cucBo, 5) + " + (" + SoVn.VietGon(zNg, 3) + " − " + SoVn.VietGon(dv.ZBom, 3) + ")/100 − " + Ngoac(ph);
            }

            // Ống có v > 10 m/s, hoặc ống trên đường cấp nhỏ hơn từ 2 cấp DN so với ống lớn nhất phía sau nó mà tổn thất đáng kể: thường do chỗ giao bị nối nhầm, chữ DN gán nhầm ống
            // shortcut: chiều "phía sau" lấy theo khoảng cách tới nguồn; ống nằm quá điểm xa nhất của vòng có thể bị xét ngược chiều nước
            void BaoNghen(KetQuaMang kq)
            {
                List<KqDoan> ds = kq.Doan.Where(delegate(KqDoan d) { return d.Doan >= 0 && !double.IsNaN(d.V); }).GroupBy(delegate(KqDoan d) { return d.Doan; })
                    .Select(delegate(IGrouping<int, KqDoan> g) { return g.OrderByDescending(delegate(KqDoan d) { return d.V; }).First(); }).ToList();
                if (ds.Count == 0) return;
                Func<int, int> xa = delegate(int s) { return distSrc[m.Doan[s].Tu] > distSrc[m.Doan[s].Toi] ? m.Doan[s].Tu : m.Doan[s].Toi; };
                // đường cấp: mang từ nửa lưu lượng lớn nhất trở lên (qua vòng chia đôi mỗi phía ½ Q)
                double qCap = ds.Max(delegate(KqDoan d) { return d.Q; }) / 2 * (1 - 1e-6);
                List<int> cap = Bang7336.DsDnKhiNuoc(); Dictionary<int, int> sau = new Dictionary<int, int>(); Dictionary<int, int> nho = new Dictionary<int, int>();
                foreach (KqDoan d in ds.OrderByDescending(delegate(KqDoan x) { return distSrc[xa(x.Doan)]; }))
                {
                    int v = xa(d.Doan), u = m.Doan[d.Doan].Khac(v), lon, cu; sau.TryGetValue(v, out lon); sau.TryGetValue(u, out cu);
                    if (d.Q >= qCap && cap.Count(delegate(int c) { return c > d.Dn && c <= lon; }) >= 2) nho[d.Doan] = lon;
                    sau[u] = Math.Max(cu, Math.Max(lon, d.Dn));
                }
                foreach (IGrouping<int, KqDoan> g in ds.Where(delegate(KqDoan d) { return nho.ContainsKey(d.Doan); }).GroupBy(delegate(KqDoan d) { return d.Dn; }))
                    if (g.Sum(delegate(KqDoan d) { return d.DeltaP; }) < NGHEN_MAT_AP * kq.PB) foreach (KqDoan d in g) nho.Remove(d.Doan);
                List<KqDoan> bao = ds.Where(delegate(KqDoan d) { return d.V > TriSoTl.V_MAX + 1e-12 || nho.ContainsKey(d.Doan); }).OrderByDescending(delegate(KqDoan d) { return d.V; }).ToList();
                if (bao.Count == 0) return;
                Bao("Ống nghẽn trên đường nước: " + string.Join("; ", bao.Take(4).Select(delegate(KqDoan d)
                {
                    NutMang a = m.Nut[m.Doan[d.Doan].Tu], b = m.Nut[m.Doan[d.Doan].Toi]; int lon; string tang = TenTang(a.Tang);
                    return "DN" + d.Dn + " tại (" + SoVn.VietGon((a.X + b.X) / 2, 2) + "; " + SoVn.VietGon((a.Y + b.Y) / 2, 2) + ")" + (tang.StartsWith("Tầng", StringComparison.OrdinalIgnoreCase) ? " " : " tầng ") + tang + ", v = " + SoVn.VietGon(d.V, 2) + " m/s" + (nho.TryGetValue(d.Doan, out lon) ? ", phía sau có ống DN" + lon : "");
                })) + (bao.Count > 4 ? "; và " + (bao.Count - 4) + " đoạn nữa" : "") + ". Vận tốc cho phép " + SoVn.VietGon(TriSoTl.V_MAX, 1) + " m/s (TCVN 7336:2021 B.1.9): xem chỗ giao có nối thật không, chữ DN có đúng của ống này không.");
            }
            const double NGHEN_MAT_AP = 0.1;     // quy ước plugin: các ống nhỏ cùng cỡ mất chưa tới 10 % PB thì không báo

            // áp lớn nhất ở điểm làm việc (cận trên): P_max(e) = HTinhMax + PH − (z_e − ZBom)/100; duyệt cả mạng nên chỉ làm cho phương án được chọn
            // Bơm mua theo H chọn (thường làm tròn lên) nên áp thật cao hơn PB ⇒ lấy số lớn hơn. Dung sai 1e-12: H chẵn 5 m hay rơi đúng ngưỡng 0,40 / 0,45 / 1,00 MPa
            void ApLonNhat(KetQuaMang kq)
            {
                kq.HTinhMax = Math.Max(kq.PB, TrinhBayTl.ChonBom(kq, dv).H / TriSoTl.M_MPA);
                // tại nguồn: áp cao thêm đúng phần H bơm vượt cột áp mà đường sprinkler cần (họng riêng quyết định PB thì PB lớn hơn PB_sp)
                kq.ApBoDieuKhien = dv.ViTriBdk == "nguon" ? kq.PNguon + kq.HTinhMax - (hg != null && hg.Rieng && !chiHong ? kq.PBSp : kq.PB) : kq.HTinhMax + kq.PH;
                double goc = kq.HTinhMax + kq.PH + dv.ZBom / TriSoTl.M_MPA;
                foreach (NutMang n in m.Nut)
                {
                    if (n.Loai == LoaiNut.Hong && (hg == null ? noiSp[n.Id] : tuNoi.Contains(n.Id)))
                    {
                        double pm = goc - n.Z / TriSoTl.M_MPA;
                        if (double.IsNaN(kq.ApTuMax) || pm > kq.ApTuMax) kq.ApTuMax = pm;
                        double nguong = chiHong || (hg != null && hg.Rieng) ? TriSoTl.P_HONG_H26 : TriSoTl.P_HONG_MAX;
                        if (pm > nguong + 1e-12) kq.DsTuVuot.Add((n.Handle != "" ? n.Handle : "nút " + n.Id) + ": " + SoVn.Viet(pm, 4) + " MPa");
                    }
                    else if (n.Loai == LoaiNut.DauPhun && noiSp[n.Id])
                    {
                        double pm = goc - n.ZDau / TriSoTl.M_MPA;
                        if (double.IsNaN(kq.ApDauMax) || pm > kq.ApDauMax) kq.ApDauMax = pm;
                        if (pm > TriSoTl.P_DAU_MAX + 1e-12) kq.DsDauVuot.Add((n.Handle != "" ? n.Handle : "nút " + n.Id) + ": " + SoVn.Viet(pm, 4) + " MPa");
                    }
                }
            }

            double ApTaiVan(Ghi g, KetQuaMang kq)
            {
                return g.nut[cStar].P;
            }
        }
    }
}
