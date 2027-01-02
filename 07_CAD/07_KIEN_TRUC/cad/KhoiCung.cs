// Gian phòng = KHỐI CỨNG (người dùng chốt 12/12; kế hoạch 07_CAD/00_QUAN_LY_DU_AN/KE_HOACH_KHOI_CUNG.md, luật 07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md
// mục GIAN PHÒNG = KHỐI CỨNG). Nhận khối cứng theo HÌNH, không theo tên layer: dải hatch dày 80–350 mm (mọi pattern), tường 2 nét nối vào mạng tường,
// cột SOLID / polyline kín 150–1200 mm. Từ má cửa (cạnh nắp của dải) quét theo phương dải tới khối cứng gần nhất => cầu dày bằng dải (không giới hạn
// rộng, > 6 m ghi khep_dai). Mặt dựng từ cạnh khối + cầu (CacMat chiDung: không khép khe kiểu cũ). Bỏ qua block cửa (cung cánh), block chú thích
// (chữ, ≤ 2 m), chữ, kích thước, layer tắt / đóng băng và layer PCCC_* của plugin. Từ 23/12 mặc định tự chọn khối cứng / cách cũ (RaiTuChon, Rai.cs); ép một cách: "cach" hoặc cài đặt cach_vung = khoi | cu.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using RX = System.Text.RegularExpressions;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double KC_DAY_MIN_M = 0.08, KC_DAY_MAX_M = 0.35;   // bề dày dải tường (mặc định 12/12)
        const double KC_VACH_MIN_M = 0.05;                        // vách 2 nét mỏng (vách WC 50 mm Hoàng Yến), chỉ khi cùng phương tường dày
        const double KC_COT_MIN_M = 0.12, KC_COT_MAX_M = 1.2;    // cạnh cột (file mẫu 12/12: cột 147 x 206)
        const double KC_CAU_MAX_M = 15;                           // tầm quét từ má cửa
        const double KC_KHEP_DAI_M = 6;
        const double KC_CONG_MAX_M = 0.245;                       // tường cong dày nhất (tường đôi 220 + trát); quầy, bậc thang cong hai cung cách nhau từ 0,25 m

        /// Một khối cứng. Vong[0] viền ngoài, sau đó là lỗ; điểm trong khối = nằm trong số lẻ vòng.
        class KhoiRan
        {
            public List<List<Point2d>> Vong = new List<List<Point2d>>();
            public int Loai;          // 1 dải tường, 2 cột
            public string Nguon;      // hatch, pl, 2net
            public bool Mong;         // cặp 2 nét < 80 mm (vách WC / thạch cao, lan can): vẫn là tường; chỉ lan can ở biên khu ô X (n.LanCan) là dải 8a
            public bool Canh;         // cánh cửa vẽ hai nét: hai đầu cánh không phải đầu tường, DungCau chỉ khép khe khuôn tới 0,3 m từ đó, không bắc cầu ngang phòng, hành lang (30/12)
            public double X0, Y0, X1, Y1;
            public KhoiRan(List<List<Point2d>> v, int loai, string nguon)
            {
                Vong = v; Loai = loai; Nguon = nguon;
                X0 = Y0 = double.MaxValue; X1 = Y1 = double.MinValue;
                foreach (List<Point2d> vv in v) foreach (Point2d q in vv) { X0 = Math.Min(X0, q.X); Y0 = Math.Min(Y0, q.Y); X1 = Math.Max(X1, q.X); Y1 = Math.Max(Y1, q.Y); }
            }
            public bool Chua(Point2d p)
            {
                if (p.X < X0 || p.X > X1 || p.Y < Y0 || p.Y > Y1) return false;
                int c = 0;
                foreach (List<Point2d> v in Vong) if (TrongDaGiac(v, p)) c++;
                return (c & 1) == 1;
            }
        }

        class NenKhoi
        {
            public Database Db;
            public Transaction Tr;
            public List<CumBac> Cum;                                           // cụm vế thang có dấu (CumThang.cs): tay vịn quanh giếng, nét cắt của nó không ghép thành tường. Chỉ có khi rải cả tầng: chỗ khác không khoét thang
            public double M;                                                   // m / đơn vị bản vẽ
            public List<KhoiRan> Khoi = new List<KhoiRan>();
            public List<Point2d[]> Net = new List<Point2d[]>();                // nét lẻ liền (LINE, polyline hở): nhận tường 2 nét
            public List<List<Point2d>> Cau = new List<List<Point2d>>();       // cầu khép (4 đỉnh)
            public List<double> CauDai = new List<double>();                  // chiều dài cầu theo phương dải (đơn vị bản vẽ)
            public List<bool> CauMo = new List<bool>();                       // cầu nối 2 đầu tường thẳng hàng (ô mở); sai: bóng đầu tường nhìn sang mặt tường
            public List<KeyValuePair<List<Point2d>, bool>> HoRong = new List<KeyValuePair<List<Point2d>, bool>>(); // chỗ hở quá 1,5 m DungCau để ngỏ (4 đỉnh cầu, CauMo): DungNenKhoi khép lại chỗ thông ra ngoài nhà
            public List<List<Point2d>> Mat;                                    // mặt dựng từ khối + cầu
            public List<List<Point2d>> MatGoc;                                 // Mat trước cắt vòng hành lang / bỏ cầu 8c (bước không cục bộ): MatTrongKhungCo
            public int BoCua, BoChuThich, CatVong;
            public List<Point2d[]> DsCat = new List<Point2d[]>();
            public List<Point2d[]> Bac = new List<Point2d[]>();                // nét bậc thang (BacThang): nhận khu thang luật 8d
            public List<Point2d[]> CatThang = new List<Point2d[]>();           // đường cắt thang zigzag (DuongCatThang): luật 8(h)
            public List<Point2d[]> ThangCat = new List<Point2d[]>();           // hộp [min, max] vế thang có mặt cắt (ThangMatCat): L7 không khoét
            public List<Point2d[]> RanhThang = new List<Point2d[]>();          // mép bậc đầu xa của vế có mặt cắt (chân thang), nét bậc đầu trên vế ra khoang (8(i)): ranh mặt như mặt tường
            public List<Point2d[]> NetDut = new List<Point2d[]>();             // nét đứt (nét khuất, mép sàn tầng trên, trục): luật 8(i)
            public List<double[]> Ve = new List<double[]>();                   // vế thang (VeThang): {ux, uy, a0, a1, T0, T1}
            public List<Point2d[]> DocVe = new List<Point2d[]>();              // nét dọc vế không ghép tường 2 nét (NetDocVe; xem: ds_doc_ve)
            public List<KeyValuePair<Point2d, double>> KhoangThang = new List<KeyValuePair<Point2d, double>>(); // tâm vế + diện tích tối đa của khoang thang không vùng (8(i))
            public List<string> BoKhoang = new List<string>();                 // "m²@x,y" mặt khoang thang đã bỏ ở MatKhoiCung (log bo_khoang_thang)
            public List<List<Point2d>> MatKhoang = new List<List<Point2d>>(); // chính các mặt đó: cách kia phủ lên thì không tính là phủ thêm (boDung, RaiTuChon)
            public List<List<List<Point2d>>> HatchBo = new List<List<List<Point2d>>>(); // đảo hatch không phải dải tường, cột: HatchOmCot xét lại khi đã đọc đủ cột
            public List<List<Point2d>> CuaThat = new List<List<Point2d>>();     // cửa sổ thật mỏng dưới 0,2 m trong block có thuộc tính (dải như DaiCuaSo): là ranh kính, đầu tường không bắc cầu tới nó hay xuyên qua nó (DungCau)
            public List<KeyValuePair<KhoiRan, List<Point2d[]>>> NetThe = new List<KeyValuePair<KhoiRan, List<Point2d[]>>>(); // block có thuộc tính, dáng cửa sổ (DaiCuaSo): dải + nét; cửa sổ thật mới cho ghép tường (ThemTuong2Net), thẻ phòng thì chỉ cho RanhKinh, DungCau soi
            public List<List<Point2d>> KinhTho = new List<List<Point2d>>();   // mọi dải block dáng cửa sổ trước khi RanhKinh lọc làm ranh: khung dày 0,2 m một nét giữa vẫn là cửa sổ với bài tìm chỗ xả khói
            public List<List<Point2d>> Kinh = new List<List<Point2d>>();      // tấm kính có đố khung ThemTuong2Net không nhận là tường (4 đỉnh, tới mép ngoài của đố); sau RanhKinh: dải đang là ranh
            public List<double[]> Dai8c = new List<double[]>();               // dải đầu khối 8c [x0, y0, x1, y1, ux, uy] (u: bề rộng dải, CatVongHanhLang)
            public List<List<Point2d>> VongGoc = new List<List<Point2d>>();   // mặt vòng (MatGoc) đã sinh đường cắt / dải 8c: MatTrongKhungCo (review 3 K6)
            public double[] Khung;                                             // chỉ đọc trong khung (null: cả bản vẽ)               // đoạn cắt vòng hành lang (soát)
            public int NgoaiKhung;                                             // số đối tượng bỏ vì nằm ngoài Khung (0: khung đã trùm mọi thứ đọc được)
            public List<double[]> HopCua = new List<double[]>();              // hộp bao ký hiệu cửa [x0, y0, x1, y1]: block cửa, cung cánh rời
            public List<CungNet> Cung = new List<CungNet>();                   // cung rời: cặp đồng tâm là tường cong (KhoiCong), còn lại là cung cánh cửa (HopCua)
            public List<Point2d[]> DuongCua = new List<Point2d[]>();          // đường cửa đóng (block cửa có cung + cánh): bản lề -> đầu cánh, ở mép khung
            public List<Point2d[]> DsCua = new List<Point2d[]>();             // ranh cửa không má đã thêm vào mặt (DoanCua)
            public List<Point2d[]> RanhBac = new List<Point2d[]>();           // ranh bậc 3 nét ở nét thẳng hàng mặt tường (Bac3Net, khối cứng 9 (b))
            public Dictionary<List<Point2d>, bool> CuaSo = new Dictionary<List<Point2d>, bool>(); // cầu -> ô cửa sổ / vách kính (LaCuaSo, khối cứng 9 (a))
            public Dictionary<List<Point2d>, List<Point2d>> MatGon = new Dictionary<List<Point2d>, List<Point2d>>(); // mặt trong Mat -> bản LamGonKhoi (NhapDaiMo hỏi lại cùng một mặt sân cho từng cầu quanh nó)
            public Dictionary<List<Point2d>, bool> CuaO = new Dictionary<List<Point2d>, bool>(); // cầu -> CoCuaO (NhapDaiMo hỏi mọi cầu cho từng vùng)
            public List<Point2d[]> NetTuong;                                   // cạnh tường cho CanhAo (CanhKhoi, SanTamCap.cs): dựng một lần
            public Dictionary<KhoiRan, bool> KhungKinh = new Dictionary<KhoiRan, bool>(); // cặp nét < 80 mm -> khung cửa sổ (LaKhungCuaSo)
            public LuoiDoan LuoiNet;                                           // lưới nét lẻ (LaCuaSo, NetDen, OGocNet, DaiTrong)
            public Dictionary<int, Vector2d> HuongCua = new Dictionary<int, Vector2d>(); // chỉ số HopCua -> phương đường cửa đóng (CoCuaO)
            public Dictionary<int, List<Point2d[]>> CuaDong = new Dictionary<int, List<Point2d[]>>(); // chỉ số HopCua -> các đường cửa đóng của block đó (CoCuaO)
            public HashSet<KhoiRan> LanCan = new HashSet<KhoiRan>();          // cặp 2 nét mỏng ở biên khu ô X (GopKhuX8d): lan can, dải 8a; vách mỏng khác là tường
            public List<KeyValuePair<Point2d, string>> Chu = new List<KeyValuePair<Point2d, string>>(); // chữ ngoài block chú thích (tên phòng)
            public List<KeyValuePair<Point2d, string>> ChuThuoc = new List<KeyValuePair<Point2d, string>>(); // tên phòng ghi bằng thuộc tính block (GomChuThuoc); chỉ MiengHanhLang xét, đưa vào Chu thì mọi luật theo chữ đổi theo
            public List<Point2d> ChuChen = new List<Point2d>();                // điểm chèn của từng chữ trong Chu (ChuVeO)
            public List<List<Point2d>> GiengX = new List<List<Point2d>>();     // ô dấu X (giếng thang máy, hộp kỹ thuật): Hoc8b coi miệng mở vào đó như tường (Rai.cs)
            public List<Point2d> KhongRai = new List<Point2d>();               // điểm trong phòng đã bỏ (WC, buồng thang, ô X...) và chỗ có thiết bị WC: Hoc8b không nhập hốc chứa nó vào hành lang (Rai.cs)
            public List<List<Point2d>> LoiVao = new List<List<Point2d>>();    // mặt cạnh WC đã nhận là lối vào phòng (NhapLoiVao): cách cũ bỏ chính mặt đó là khu WC thì GhepCum không tính là chỗ bỏ đúng
            public List<List<Point2d>> MiengHL = new List<List<Point2d>>();    // miệng hành lang nối hành lang (MiengHanhLang), 4 đỉnh như Cau: cạnh q1-q2 giáp một mặt, q3-q0 giáp mặt kia; HopHanhLang hợp vùng ở bước cuối
            public List<KeyValuePair<List<Point2d>, string>> MiengThe = new List<KeyValuePair<List<Point2d>, string>>(); // miệng không hợp vì thẻ (SOAT_THE) -> dòng soát của nó: bước nhập dải hợp rồi thì bỏ dòng
            public List<Point2d[]> NetLanCan = new List<Point2d[]>();          // nét lan can cách cũ nhận ra (Rai.cs); GiapLanCan cộng thêm cặp nét < 80 mm
            public List<string> Go;                                            // xem: hatch bị loại (gỡ lỗi)
            public Dictionary<ObjectId, int> LoaiBlock = new Dictionary<ObjectId, int>();
            public Dictionary<Tuple<ObjectId, double, double>, List<Point2d>> DaiBlock = new Dictionary<Tuple<ObjectId, double, double>, List<Point2d>>(); // block, tỉ lệ x, y -> dải kính (DaiCuaSo)
            public Dictionary<string, bool> LopBo = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, bool> LopDut = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            LuoiDoan luoiKhoi;
            int soKhoi = -1;
            /// Khối có hộp chạm ô lưới của hộp [x0,x1] x [y0,y1], theo thứ tự trong Khoi: thay cho quét cả Khoi (trường học 286 x 128 m quá hạn khối cứng). Dựng lại khi Khoi thêm bớt;
            /// không gọi trước khi ThangMatCat xong (hàm đó thay khối tại chỗ, số khối không đổi).
            public IEnumerable<KhoiRan> KhoiO(double x0, double y0, double x1, double y1)
            {
                if (soKhoi != Khoi.Count) { luoiKhoi = new LuoiDoan(Khoi.Select(k => new[] { new Point2d(k.X0, k.Y0), new Point2d(k.X1, k.Y1) }).ToList(), 1 / M); soKhoi = Khoi.Count; }
                List<int> i = luoiKhoi.Tim(x0, y0, x1, y1);
                i.Sort();
                return i.Select(j => Khoi[j]);
            }
            public IEnumerable<KhoiRan> KhoiO(Point2d p) { return KhoiO(p.X, p.Y, p.X, p.Y); }
        }

        /// Đọc khối cứng cả bản vẽ, dựng cầu khép và mặt (một lần cho mọi điểm của một thao tác).
        /// khung [x0, y0, x1, y1]: chỉ đọc đối tượng cấp ngoài có hộp chạm khung (bản vẽ nhiều tờ: Hoàng Anh 2 đọc cả bản vẽ quá 75 s một lượt).
        static NenKhoi DungNenKhoi(Database db, Transaction tr, bool xem = false, double[] khung = null, List<CumBac> cum = null)
        {
            NenKhoi n = new NenKhoi { Db = db, Tr = tr, M = HeSoMet(db), Go = xem ? new List<string>() : null, Khung = khung, Cum = cum };
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
            DocKhoi(n, ms, Matrix3d.Identity, null, 0);
            if (n.CatThang.Count > 0) ThangMatCat(n);
            HatchOmCot(n);
            ThemTuong2Net(n);
            n.HopCua.AddRange(n.Cung.Where(c => c.Hop != null && !c.Tuong).Select(c => c.Hop));
            TuongTuaCot(n);
            KheCot(n);
            HopDac(n);
            DungCau(n);
            if (n.NetThe.Count > 0) { n.Net.AddRange(n.NetThe.SelectMany(t => t.Value)); n.LuoiNet = null; }
            RanhKinh(n);
            int ranhThang0 = n.RanhThang.Count;
            double tol = 0.002 / n.M;
            List<Point2d[]> doan = null;
            int buocHo = 0;
            for (bool lai = true; lai; )
            {
                lai = false;
                // khoang thang đo tới cạnh cầu: bỏ dải kính thì phải đo lại, không thì ranh thang kéo tới dải không còn nữa
                n.RanhThang.RemoveRange(ranhThang0, n.RanhThang.Count - ranhThang0);
                n.KhoangThang.Clear();
                KhoangThang(n);
                doan = new List<Point2d[]>();
                foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(doan, v);
                foreach (List<Point2d> c in n.Cau) ThemCanh(doan, c);
                n.DsCua = DoanCua(n);
                doan.AddRange(n.DsCua);
                doan.AddRange(n.RanhThang);
                doan.AddRange(n.RanhBac);
                n.Mat = doan.Count < 3 ? new List<List<Point2d>>() : CacMat(doan, tol, 0, chiDung: true).Select(v => BoThangHang(v, tol)).ToList();
                // dải kính (RanhKinh) lọt trong một mặt, hay hai bên là một mặt: đứng rời, gắn một đầu vào tường thì không ngăn gì mà che đường cửa, đường cắt hành lang vòng;
                // quây phòng thành đảo thì mặt ngoài chứa mặt trong, PhongThat bỏ cả phòng ngoài => bỏ dải, dựng lại
                foreach (List<Point2d> q in n.Kinh.ToList())
                {
                    Point2d g = q[0] + (q[2] - q[0]) * 0.5;
                    Vector2d ra = (q[1] - q[0]) * 0.5;
                    ra += ra.GetNormal() * (0.05 / n.M);
                    List<Point2d> ben = MatNhoNhat(n.Mat, g + ra);
                    if ((ben == null || ben != MatNhoNhat(n.Mat, g - ra)) && !n.Mat.Any(f => TrongDaGiac(f, g) && !MatTrongKhoi(n, f))) continue;
                    int i = n.Cau.IndexOf(q);
                    n.Cau.RemoveAt(i); n.CauDai.RemoveAt(i); n.CauMo.RemoveAt(i); n.Kinh.Remove(q);
                    lai = true;
                }
                // chỗ hở quá 1,5 m (NapTuong.Rong) thông ra ngoài nhà: khép như cũ (12/12 "khép hết đi", mọi độ rộng), không thì phòng mất vùng. Bước 2: khép rồi mà hai bên đều là mặt
                // kín thì chỗ này nằm trong nhà (chỗ thông ra ngoài là chỗ khác, đã khép): mở lại, hai phần vẫn một vùng
                for (; !lai && buocHo < 2; buocHo++)
                    foreach (KeyValuePair<List<Point2d>, bool> h in n.HoRong)
                    {
                        List<Point2d> q = h.Key;
                        Point2d g = q[0] + (q[2] - q[0]) * 0.5;
                        int i = n.Cau.IndexOf(q);
                        if (buocHo == 0)
                        {
                            if (n.Mat.Any(f => TrongDaGiac(f, g)) || n.Cau.Any(c => TrongDaGiac(c, g))) continue;
                            n.Cau.Add(q); n.CauDai.Add(Math.Max(q[0].GetDistanceTo(q[3]), q[1].GetDistanceTo(q[2]))); n.CauMo.Add(h.Value);
                        }
                        else
                        {
                            Vector2d ra = (q[1] - q[0]) * 0.5;
                            ra += ra.GetNormal() * (0.05 / n.M);
                            if (i < 0 || MatNhoNhat(n.Mat, g + ra) == null || MatNhoNhat(n.Mat, g - ra) == null) continue;
                            n.Cau.RemoveAt(i); n.CauDai.RemoveAt(i); n.CauMo.RemoveAt(i);
                        }
                        lai = true;
                    }
            }
            n.MatGoc = n.Mat; // chỉ giữ thêm; bước cắt dưới gán n.Mat danh sách mới
            for (int i = 0; i < n.Chu.Count; i++) n.Chu[i] = new KeyValuePair<Point2d, string>(ChuVeO(n.Mat, n.Chu[i].Key, n.ChuChen[i], n.M, n), n.Chu[i].Value);
            List<Point2d[]> cat = CatVongHanhLang(n);
            // Luật 8c: dải đầu khối LUÔN một vùng: cầu bóng (không phải ô mở) chạy dọc bề rộng dải, nằm trong dải thì bỏ (karaoke HA1 T1: đầu tường
            // cụt 0,8 m ở y 39992 chẻ sảnh 66,88 thành 47,52 + 19,28). Cầu dọc phương kia (nối tường hành lang, Hoàng Yến V3 / V4) giữ.
            double e8 = 0.01 / n.M;
            int boCau = 0;
            for (int i = n.Cau.Count - 1; i >= 0; i--)
            {
                List<Point2d> c = n.Cau[i];
                Vector2d dc = c[3] - c[0];
                if (n.CauMo[i] || dc.Length <= 0) continue;
                if (!n.Dai8c.Any(h => Math.Abs(dc.GetNormal().X * h[5] - dc.GetNormal().Y * h[4]) <= 0.02 && c.All(q => q.X >= h[0] - e8 && q.X <= h[2] + e8 && q.Y >= h[1] - e8 && q.Y <= h[3] + e8))) continue;
                n.Cau.RemoveAt(i); n.CauDai.RemoveAt(i); n.CauMo.RemoveAt(i);
                boCau++;
            }
            if (boCau > 0)
            {
                doan = new List<Point2d[]>();
                foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(doan, v);
                foreach (List<Point2d> c in n.Cau) ThemCanh(doan, c);
                n.DsCua = DoanCua(n); // DoanCua tính theo bộ cầu: cửa không má ở cầu vừa bỏ phải thành ranh lại
                doan.AddRange(n.DsCua);
                doan.AddRange(n.RanhThang);
                doan.AddRange(n.RanhBac);
            }
            if (cat.Count > 0 || boCau > 0)
            {
                n.CatVong = cat.Count;
                n.DsCat = cat;
                doan.AddRange(cat);
                n.Mat = CacMat(doan, tol, 0, chiDung: true).Select(v => BoThangHang(v, tol)).ToList();
            }
            return n;
        }

        /// Hành lang vòng quanh khối phòng giữa (luật VONG, `vung_diem_nut.md` mục 5; Hoàng Yến 12/12: hành lang trên + sảnh + hành lang dưới thành MỘT mặt
        /// 462,69 m² bao khối VIP 06–09, PCCC_RAI bỏ vì mặt chứa phòng). Mặt hành lang (chữ HÀNH LANG / SẢNH / CORRIDOR / LOBBY ngoài cụm, hoặc dải vòng
        /// rộng ≤ 3 m) bao một cụm khối cứng có phòng bên trong: kéo hai đường đầu (cạnh ngắn) của hộp cụm ngang qua hành lang hai bên tới tường => dải dọc
        /// từng cạnh dài dừng ở mép khối, dải đầu khối (sảnh / lối nối + hai đầu hành lang) là MỘT vùng (luật 8c, 14/12; trước đó kéo cạnh dài). Trả các đoạn cắt. shortcut: cụm coi như hộp trục toạ độ; khối giữa xiên
        /// hoặc góc khuyết thì đoạn cắt có thể lệch, khi gặp thì cắt theo đỉnh thật của cụm. Mặt lớn bao kho / phòng nhỏ không phải hành lang: không cắt.
        static List<Point2d[]> CatVongHanhLang(NenKhoi n)
        {
            double m = n.M, e = 0.05 / m, eL = 0.001 / m, eps = 0.0005 / m, xa = KC_CAU_MAX_M / m;
            List<Point2d[]> kq = new List<Point2d[]>();
            List<List<Point2d>> phong = n.Mat.Where(v => DienTichDaGiac(v) * m * m >= 1 && !MatTrongKhoi(n, v)).ToList();
            List<Point2d[]> canh = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(canh, v);
            foreach (List<Point2d> c in n.Cau) ThemCanh(canh, c);
            if (canh.Count == 0) return kq;
            LuoiDoan l = new LuoiDoan(canh, 1 / m);
            // tia ra tới tường bỏ qua cột đứng giữa hành lang (review bước 4: cắt dừng ở cột, hành lang dọc dính mảnh đầu thành chữ L)
            List<Point2d[]> canhT = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) if (k.Loai != 2) foreach (List<Point2d> v in k.Vong) ThemCanh(canhT, v);
            foreach (List<Point2d> c in n.Cau) ThemCanh(canhT, c);
            LuoiDoan lT = new LuoiDoan(canhT, 1 / m);
            List<Point2d[]> canhK = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) if (k.Loai != 2) foreach (List<Point2d> v in k.Vong) ThemCanh(canhK, v);
            if (canhK.Count == 0) canhK = canhT;
            LuoiDoan lK = new LuoiDoan(canhK, 1 / m);
            foreach (List<Point2d> f in phong)
            {
                if (DienTichDaGiac(f) * m * m < 20) continue;
                double fx0 = f.Min(q => q.X), fy0 = f.Min(q => q.Y), fx1 = f.Max(q => q.X), fy1 = f.Max(q => q.Y);
                List<Point2d> trong = phong.Where(g => g != f && g.Min(q => q.X) >= fx0 && g.Max(q => q.X) <= fx1 && g.Min(q => q.Y) >= fy0 && g.Max(q => q.Y) <= fy1)
                    .Select(g => DiemTrongVong(g, eL)).Where(p => TrongDaGiac(f, p)).ToList();
                if (trong.Count == 0) continue;
                int kq0 = kq.Count, dai0 = n.Dai8c.Count;
                // khối nằm hẳn trong mặt (có đỉnh ở trong, cách viền > 50 mm), gom cụm theo hộp chạm nhau
                List<KhoiRan> dao = n.Khoi.Where(k => k.X0 >= fx0 && k.X1 <= fx1 && k.Y0 >= fy0 && k.Y1 <= fy1 && k.Vong[0].Any(q => TrongDaGiac(f, q) && CachVong(f, q) > e)).ToList();
                List<double[]> cum = new List<double[]>();
                foreach (KhoiRan k in dao)
                {
                    double[] h = { k.X0, k.Y0, k.X1, k.Y1 };
                    for (int i = cum.Count - 1; i >= 0; i--)
                    {
                        double[] c = cum[i];
                        if (c[0] > h[2] + e || c[2] < h[0] - e || c[1] > h[3] + e || c[3] < h[1] - e) continue;
                        h = new[] { Math.Min(h[0], c[0]), Math.Min(h[1], c[1]), Math.Max(h[2], c[2]), Math.Max(h[3], c[3]) };
                        cum.RemoveAt(i);
                    }
                    cum.Add(h);
                }
                // gộp lại lần nữa: hộp lớn sau khi gộp có thể chạm hộp đã xét trước
                for (bool doi = true; doi; )
                {
                    doi = false;
                    for (int i = 0; i < cum.Count && !doi; i++)
                        for (int j = i + 1; j < cum.Count && !doi; j++)
                        {
                            double[] a = cum[i], b = cum[j];
                            if (a[0] > b[2] + e || a[2] < b[0] - e || a[1] > b[3] + e || a[3] < b[1] - e) continue;
                            cum[i] = new[] { Math.Min(a[0], b[0]), Math.Min(a[1], b[1]), Math.Max(a[2], b[2]), Math.Max(a[3], b[3]) };
                            cum.RemoveAt(j);
                            doi = true;
                        }
                }
                foreach (double[] h in cum)
                {
                    if (!trong.Any(p => p.X > h[0] && p.X < h[2] && p.Y > h[1] && p.Y < h[3])) continue; // cột giữa hành lang: không phòng bên trong
                    bool ngang = h[2] - h[0] >= h[3] - h[1];
                    Vector2d u = ngang ? new Vector2d(1, 0) : new Vector2d(0, 1), v = ngang ? new Vector2d(0, 1) : new Vector2d(-1, 0);
                    Point2d tam = new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2);
                    double nuaU = ngang ? (h[2] - h[0]) / 2 : (h[3] - h[1]) / 2, nuaV = ngang ? (h[3] - h[1]) / 2 : (h[2] - h[0]) / 2;
                    // chữ HÀNH LANG / CORRIDOR ngoài cụm thì cắt; chỉ có chữ SẢNH (sảnh lớn có kho giữa, review bước 4) phải là dải vòng ≤ 3 m
                    bool hanhLang = n.Chu.Any(c => TrongDaGiac(f, c.Key) && !(c.Key.X > h[0] && c.Key.X < h[2] && c.Key.Y > h[1] && c.Key.Y < h[3])
                        && (c.Value.Contains("HÀNH LANG") || c.Value.Contains("HANH LANG") || c.Value.Contains("CORRIDOR")));
                    if (!hanhLang)
                    {
                        // bề rộng dải vòng ở giữa hai cạnh dài
                        double? r1 = Tia(canh, l, null, tam + v * (nuaV + eL), v, xa, eps), r2 = Tia(canh, l, null, tam - v * (nuaV + eL), -v, xa, eps);
                        hanhLang = r1.HasValue && r2.HasValue && Math.Max(r1.Value, r2.Value) * m <= 3;
                    }
                    if (!hanhLang) continue;
                    // giữa hai làn hành lang (tia từ giữa cạnh dài ra tới tường): bề rộng dải đầu khối đo cả ở đó (9 (h))
                    List<double> lan = new List<double>();
                    foreach (int sv in new[] { 1, -1 })
                    {
                        double? r = Tia(canh, l, null, tam + v * (sv * (nuaV + eL)), v * sv, xa, eps);
                        if (r.HasValue) lan.Add(sv * (nuaV + eL + r.Value / 2));
                    }
                    foreach (int su in new[] { 1, -1 })
                    {
                        // dải đầu khối rộng ≥ 3 m (sảnh: karaoke HA1 4,4 m, Hoàng Yến phải 5,05 m) => luật 8c; hẹp hơn là lối nối, hành lang chạy tiếp qua
                        // (Hoàng Yến trái 1,35 m: hành lang trên liền tới x 1529231) => cắt kéo cạnh dài như cũ. Đo ở giữa dải và giữa hai làn, lấy nhỏ nhất:
                        // khoang sau hàng cột ở phía ngoài lối không làm lối thành sảnh (karaoke HA1 L1 lối 1,9 m + khoang 2,1 m, 9 (h))
                        double? wEnd = canhT.Count > 0 ? Tia(canhT, lT, null, tam + u * (su * (nuaU + eL)), u * su, xa, eps) : null;
                        bool sanhDau = wEnd.HasValue && wEnd.Value * m >= 3;
                        foreach (double ov in lan)
                        {
                            double? wl = sanhDau ? Tia(canhT, lT, null, tam + v * ov + u * (su * (nuaU + eL)), u * su, xa, eps) : null;
                            if (wl.HasValue && wl.Value * m < 3) sanhDau = false;
                        }
                        if (sanhDau)
                        {
                            // hộp dải 8c: theo u từ đầu cụm tới tường, theo v giữa hai tường (tia từ giữa dải, chỉ cạnh tường: bỏ cột, bỏ cầu bên trong dải)
                            Point2d pm = tam + u * (su * (nuaU + wEnd.Value / 2));
                            double? a1 = Tia(canhK, lK, null, pm, v, xa, eps), a2 = Tia(canhK, lK, null, pm, -v, xa, eps);
                            if (a1.HasValue && a2.HasValue)
                            {
                                Point2d[] g = { tam + u * (su * nuaU) + v * a1.Value, tam + u * (su * (nuaU + wEnd.Value)) - v * a2.Value };
                                n.Dai8c.Add(new[] { Math.Min(g[0].X, g[1].X), Math.Min(g[0].Y, g[1].Y), Math.Max(g[0].X, g[1].X), Math.Max(g[0].Y, g[1].Y), u.X, u.Y });
                            }
                        }
                        foreach (int sv in new[] { 1, -1 })
                        {
                            if (!sanhDau)
                            {
                                Point2d o0 = tam + v * (sv * (nuaV - eL)) + u * (su * (nuaU + eL));
                                double? tv0 = Tia(canh, l, null, o0, -u * su, xa, eps);
                                if (!tv0.HasValue || tv0.Value > 3 * eL + nuaU) continue;
                                Point2d P0 = o0 - u * (su * tv0.Value);
                                double? tr0 = canhT.Count > 0 ? Tia(canhT, lT, null, P0, u * su, xa, eps) : null;
                                if (!tr0.HasValue || tr0.Value <= eL) continue;
                                kq.Add(new[] { P0 + u * (su * tr0.Value), P0 });
                                continue;
                            }
                            // Luật 8c (14/12): dải đầu khối phòng (nối hành lang hai bên) LUÔN một vùng, hành lang dừng ở mép khối => cắt theo đường đầu cụm
                            // (lùi 1 mm vào trong, không chạy dọc mặt khối): từ ngoài cạnh dài tia vào gặp cụm ở P, tia ra ngang hành lang gặp tường ở Q.
                            Point2d o = tam + u * (su * (nuaU - eL)) + v * (sv * (nuaV + eL));
                            double? tv = Tia(canh, l, null, o, -v * sv, xa, eps);
                            if (!tv.HasValue || tv.Value > 3 * eL + nuaV) continue;
                            Point2d P = o - v * (sv * tv.Value);
                            double? tr = canhT.Count > 0 ? Tia(canhT, lT, null, P, v * sv, xa, eps) : null;
                            if (!tr.HasValue || tr.Value <= eL) continue;
                            kq.Add(new[] { P + v * (sv * tr.Value), P });
                        }
                    }
                }
                if (kq.Count > kq0 || n.Dai8c.Count > dai0) n.VongGoc.Add(f);
            }
            return kq;
        }

        static bool LaChuHanhLang(string t)
        {
            return t.Contains("HÀNH LANG") || t.Contains("HANH LANG") || t.Contains("CORRIDOR") || t.Contains("SẢNH") || t.Contains("SANH") || t.Contains("LOBBY");
        }

        static void ThemCanh(List<Point2d[]> doan, List<Point2d> v)
        {
            for (int i = 0; i < v.Count; i++)
            {
                Point2d a = v[i], b = v[(i + 1) % v.Count];
                if (a.GetDistanceTo(b) > 1e-9) doan.Add(new[] { a, b });
            }
        }

        /// Cờ cho MatChon (đặt quanh lời gọi trong Rai.cs, luồng chính AutoCAD): dựng mặt theo khối cứng thay CacMat của nét.
        [ThreadStatic] static bool matKhoiCung;
        /// Nền khối cứng của lượt PCCC_RAI vừa dựng (MatKhoiCung): Rai.cs nhập dải ô mở / mảnh nhỏ vào vùng sau bước làm gọn, như vung_tu_dong.
        [ThreadStatic] static NenKhoi nenKhoiRai;
        /// rai_phong nhiều khung ("hop":[[...],...], "hop_tren"): mọi khung được đọc, HopChon là hộp trùm; null = một khung. Đặt quanh RaiTheoCach ở OpRaiPhong.
        [ThreadStatic] static List<double[]> khungRai;
        /// Hộp nằm ngoài mọi khung (nới noi): thứ vẽ giữa hai mặt bằng, không đọc.
        static bool NgoaiKhungRai(double x0, double y0, double x1, double y1, double noi)
        {
            return khungRai != null && !khungRai.Any(h => x1 >= h[0] - noi && x0 <= h[2] + noi && y1 >= h[1] - noi && y0 <= h[3] + noi);
        }
        /// ms pha ThuNet (MatChon) và DungNenKhoi của lượt PCCC_RAI: Rai.cs in vào dòng thoi_gian (mốc A 18/12: biết pha nào làm treo).
        [ThreadStatic] static long msThuNet, msNenKhoi;
        /// Bộ đếm gọi KiemEsc thưa (DocKhoi, ThuNet, vòng ghép cặp): lệnh chạy trên luồng UI chỉ dừng được (Esc, hạn giờ) ở chỗ có KiemEsc.
        [ThreadStatic] static int demKiem;

        /// Mọi mặt lòng phòng theo khối cứng cho PCCC_RAI / rai_phong: mặt dựng từ khối + cầu, bỏ mặt nằm trong khối / cầu, chỉ giữ mặt có điểm trong
        /// nằm trong khung chọn (không khung: trong hộp bao các đoạn đã đọc). Dải ô mở cùng gian không nhập ở đây: Rai.cs nhập sau bước làm gọn
        /// (nenKhoiRai), vì các bước gộp / làm gọn của PCCC_RAI chạy tiếp trên các mặt này.
        static List<List<Point2d>> MatKhoiCung(Database db, Transaction tr, double[] hopChon, List<Point2d[]> doan, List<CumBac> cum = null)
        {
            double nk = KC_CAU_MAX_M / HeSoMet(db);
            double[] hop = hopChon;
            if (hop == null && doan != null && doan.Count > 0)
                hop = new[] { doan.Min(s => Math.Min(s[0].X, s[1].X)), doan.Min(s => Math.Min(s[0].Y, s[1].Y)), doan.Max(s => Math.Max(s[0].X, s[1].X)), doan.Max(s => Math.Max(s[0].Y, s[1].Y)) };
            System.Diagnostics.Stopwatch dh = System.Diagnostics.Stopwatch.StartNew();
            // Mốc A 18/12: chọn không quét khung (bấm, L) thì khung = hộp bao tập chọn; trước đây null = đọc CẢ model space (treo ở bản vẽ nhiều tờ).
            NenKhoi n = DungNenKhoi(db, tr, false, hop == null ? null : new[] { hop[0] - nk, hop[1] - nk, hop[2] + nk, hop[3] + nk }, cum);
            msNenKhoi += dh.ElapsedMilliseconds;
            nenKhoiRai = n;
            double e = 0.001 / n.M;
            List<List<Point2d>> kq = new List<List<Point2d>>();
            foreach (List<Point2d> v in n.Mat)
            {
                if (DienTichDaGiac(v) <= 0) continue;
                Point2d g = DiemTrongVong(v, e);
                if (hop != null && (g.X < hop[0] || g.X > hop[2] || g.Y < hop[1] || g.Y > hop[3]) || NgoaiKhungRai(g.X, g.Y, g.X, g.Y, 0)) continue;
                if (MatTrongKhoi(n, v)) continue;
                double a = DienTichDaGiac(v);
                if (n.KhoangThang.Any(kv => a <= kv.Value && TrongDaGiac(v, kv.Key))) // luật 8(i)
                {
                    n.MatKhoang.Add(v);
                    n.BoKhoang.Add(Math.Round(a * n.M * n.M, 2).ToString(CultureInfo.InvariantCulture) + "@" + Math.Round(g.X).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(g.Y).ToString(CultureInfo.InvariantCulture));
                    continue;
                }
                kq.Add(v);
            }
            return kq;
        }

        /// Mặt là thịt tường / cầu, không phải lòng phòng. Điểm thử lùi 5 mm: BoThangHang (2 mm) kéo thẳng cạnh qua các mép khối lệch nhau 1–2 mm, lùi 1 mm thì
        /// điểm rơi vào khối và cả phòng bị bỏ im lặng (Hoàng Văn Thụ tầng 1: hành lang 8,7 m² trước thang máy). Chỉ lùi 5 mm thì cột cách mặt tường 3 mm lại nuốt điểm: phải trong khối ở CẢ hai mức.
        static bool MatTrongKhoi(NenKhoi n, List<Point2d> v)
        {
            return new[] { 0.001, 0.005 }.Select(d => DiemTrongVong(v, d / n.M)).All(g => n.KhoiO(g).Any(k => k.Chua(g)) || n.Cau.Any(c => TrongDaGiac(c, g)));
        }

        /// Vùng tại điểm p theo khối cứng: mặt nhỏ nhất chứa p. Null + lý do khi p trong tường / cột / cầu hoặc không có mặt kín.
        static List<Point2d> VungKhoiTaiDiem(NenKhoi n, Point2d p, out string lyDo)
        {
            lyDo = null;
            if (n.Khoi.Any(k => k.Chua(p))) { lyDo = "điểm nằm trong tường / cột (khối cứng)"; return null; }
            if (n.Cau.Any(c => TrongDaGiac(c, p))) { lyDo = "điểm nằm trong ô cửa (cầu khép)"; return null; }
            List<Point2d> tot = MatNhoNhat(n.Mat, p);
            if (tot == null) lyDo = KHONG_MAT_KHOI;
            return tot;
        }

        static List<Point2d> MatNhoNhat(List<List<Point2d>> ds, Point2d p)
        {
            List<Point2d> tot = null;
            double dt = double.MaxValue;
            foreach (List<Point2d> v in ds)
            {
                double a = DienTichDaGiac(v);
                if (a > 0 && a < dt && TrongDaGiac(v, p)) { tot = v; dt = a; }
            }
            return tot;
        }

        /// Khung tự đặt (NenKhoiQuanhDiem): mặt d của điểm p VÀ mặt gốc chứa p (trước cắt vòng hành lang / bỏ cầu 8c) nằm trọn trong khung co KC_CAU_MAX_M
        /// thì đối tượng bị lọc ngoài khung không đổi được d. Chỉ xét mặt sau cắt thì sai im lặng (review 2 nợ 1: hành lang vòng 200 m, vách chặn làn ngoài
        /// khung bị lọc ⇒ máy cắt vòng ra 44,85 thay 694,44 m²). Cắt vòng / bỏ cầu 8c còn đổi được mặt KỀ mặt vòng (review 3 K6: khoang phụ sau cầu 8c là
        /// mặt gốc riêng, nhập vào dải ra 63,93 thay 16,72): mặt vòng nào ra ngoài khung co mà hộp nới KC_CAU_MAX_M chạm hộp d thì cũng nới.
        static bool MatTrongKhungCo(NenKhoi n, Point2d p, List<Point2d> d, bool ngoaiNha = false)
        {
            double co = KC_CAU_MAX_M / n.M;
            Func<List<Point2d>, bool> trong = v => v.All(q => q.X >= n.Khung[0] + co && q.X <= n.Khung[2] - co && q.Y >= n.Khung[1] + co && q.Y <= n.Khung[3] - co);
            if (!trong(d)) return false;
            double dx0 = d.Min(q => q.X), dy0 = d.Min(q => q.Y), dx1 = d.Max(q => q.X), dy1 = d.Max(q => q.Y);
            if (n.VongGoc.Any(v => !trong(v) && v.Min(q => q.X) - co <= dx1 && v.Max(q => q.X) + co >= dx0 && v.Min(q => q.Y) - co <= dy1 && v.Max(q => q.Y) + co >= dy0)) return false;
            // Láng giềng (review 4 K7C / K7A, N2 / N3): mặt gốc bên kia mọi cầu có cạnh dài trên biên d quyết vòng hành lang / 8c / NhapDaiMo; không có mặt
            // (khung lọc mất tường khép) hoặc ra ngoài khung co (vòng, phòng kề bị cắt cụt, chữ HÀNH LANG ngoài khung) thì đối tượng bị lọc đổi được d: nới.
            double e = 0.005 / n.M;
            foreach (List<Point2d> c in n.Cau)
            {
                Point2d[][] dai = { new[] { c[1], c[2] }, new[] { c[3], c[0] } };
                for (int k = 0; k < 2; k++)
                {
                    Point2d m0 = dai[k][0] + (dai[k][1] - dai[k][0]) * 0.5, m1 = dai[1 - k][0] + (dai[1 - k][1] - dai[1 - k][0]) * 0.5;
                    Vector2d ra = m1 - m0;
                    if (ra.Length <= 0 || CachVong(d, m0) > e) continue;
                    List<Point2d> kia = MatNhoNhat(n.MatGoc, m1 + ra.GetNormal() * e);
                    if (kia == null ? !ngoaiNha : !trong(kia)) return false;
                }
            }
            List<Point2d> g = MatNhoNhat(n.MatGoc, p);
            return g != null && trong(g);
        }

        /// Cách dựng vùng khi spec không ghi "cach" và ở mọi lệnh gõ tay (cài đặt cach_vung): "tu" (mặc định 23/12) = tự chọn cho từng bản vẽ, "khoi", "cu".
        static string CachVung() { string c = CaiDat.Doc("cach_vung", "tu"); return c == "cu" || c == "khoi" ? c : "tu"; }

        /// "cach" của spec, bỏ trống = cài đặt.
        static string CachOp(Dictionary<string, object> o)
        {
            string cach = LayChu(o, "cach", CachVung());
            if (cach != "tu" && cach != "cu" && cach != "khoi") throw new System.Exception("\"cach\" phải là \"tu\", \"cu\" hoặc \"khoi\"");
            return cach;
        }

        const string CHAM_MEP_KHOI = "mặt kín chạm mép khung tự đặt (tường / vách ngoài khung không được đọc)";

        /// Vùng gọn tại điểm p (vung_tu_dong, PCCC_DIENTICH). leM > 0: n dựng bằng khung tự đặt ± leM m (NenKhoiQuanhDiem).
        static List<Point2d> VungKhoiGon(NenKhoi n, double leM, Point2d p, out int khep, out int nhap, out string lyDo)
        {
            khep = nhap = 0;
            List<Point2d> d = VungKhoiTaiDiem(n, p, out lyDo);
            if (d == null) return null;
            // khung tự đặt đã tới ± 240 m mà mặt vẫn chạm dải mép, còn đối tượng ngoài khung: vùng có thể sai (sảnh 600 m ra 5878 thay 2938 m²) => báo, không vẽ
            if (leM >= 240 && n.NgoaiKhung > 0 && !MatTrongKhungCo(n, p, d, true)) { lyDo = CHAM_MEP_KHOI; return null; }
            // làm gọn mặt trước rồi mới nhập dải ô mở: dải sâu 0,1–0,35 m là phần vùng thật, LamGon không được kéo ra mặt ngoài tường
            d = LamGonKhoi(n, d);
            khep = KhepDai(n, d);
            return BoThangHang(NhapDaiMo(n, d, out nhap), 0.002 / n.M);
        }

        const string KHONG_MAT_KHOI = "không có mặt kín bao điểm theo khối cứng (điểm ở ngoài công trình, hoặc tường không có hatch / không nhận được)";

        /// vung_tu_dong "cach":"khoi" thiếu "hop" (nợ mốc A (f) 1): khung = các điểm ± 30 m; còn điểm không có mặt kín (tường cách mọi điểm > 30 m,
        /// vd phòng 80 × 80 m) hoặc mặt tìm được / mặt gốc trước cắt vòng chạm dải KC_CAU_MAX_M sát mép khung (MatTrongKhungCo) thì nới gấp đôi tới ± 240 m, dừng sớm khi khung đã trùm mọi đối tượng.
        /// Mọi lần dựng chung hạn giờ gói (KiemEsc trong DocKhoi).
        static NenKhoi NenKhoiQuanhDiem(Database db, Transaction tr, bool xem, List<Point3d> ps, out double leM)
        {
            double m = HeSoMet(db);
            for (leM = 30; ; leM *= 2)
            {
                double le = leM / m;
                NenKhoi n = DungNenKhoi(db, tr, xem, new[] { ps.Min(q => q.X) - le, ps.Min(q => q.Y) - le, ps.Max(q => q.X) + le, ps.Max(q => q.Y) + le });
                if (leM >= 240 || n.NgoaiKhung == 0) return n;
                // Review nợ 1: mặt có nhưng chạm dải KC_CAU_MAX_M sát mép khung thì tường / vách ngoài khung có thể đã bị lọc (sảnh 100 m ra 978 thay 586 m²): nới tiếp.
                // Tới ± 240 m vẫn chạm mép mà NgoaiKhung > 0: NhanVung báo lỗi điểm đó (MatTrongKhungCo), không vẽ vùng có thể sai.
                if (ps.All(q =>
                {
                    string ld;
                    Point2d p = new Point2d(q.X, q.Y);
                    List<Point2d> d = VungKhoiTaiDiem(n, p, out ld);
                    if (d == null) return ld != KHONG_MAT_KHOI;
                    return MatTrongKhungCo(n, p, d);
                })) return n;
            }
        }

        /// Làm gọn vùng khối cứng (luật 8g 15/12: "không lấp ... vì nó là tường có nét hatch", mép vùng luôn sát mặt tường): như LamGon nhưng không lấp
        /// khối dải (tường, vách, lan can) và cầu ô mở (dải ô mở do NhapDaiMo quyết), không bỏ phần sàn của mặt gốc; cột lồi vẫn kẻ thẳng (luật 6).
        static List<Point2d> LamGonKhoi(NenKhoi n, List<Point2d> d)
        {
            double tol = 0.002 / n.M;
            Func<Point2d, bool> cam = p => n.Cau.Any(c => TrongDaGiac(c, p)) || n.Khoi.Any(k => k.Loai == 1 && k.Chua(p));
            List<Point2d> g = LamGon(d, LAM_GON_M / n.M, tol, cam);
            List<List<Point2d>> h = BoolVung(g, d, BooleanOperationType.BoolUnite, tol, null);
            if (h != null && h.Count == 1) g = BoThangHang(h[0], tol);
            // khấc chỉ được kẻ thẳng khi trong khấc toàn cột, tường đặc; có lòng hộp kỹ thuật, buồng gen, phòng bên, lối cửa thụt hay khoảng trống thì trả lại khấc
            // theo mặt tường (người dùng 22/12: "chưa đi theo đường tường, có hộp kỹ thuật lòi mà")
            if (Math.Abs(DienTichDaGiac(g)) <= Math.Abs(DienTichDaGiac(d)) + 0.01 / (n.M * n.M)) return g;
            foreach (List<Point2d> q in BoolVung(g, d, BooleanOperationType.BoolSubtract, tol, null) ?? new List<List<Point2d>>())
            {
                if (!KhacRong(n, q)) continue;
                h = BoolVung(g, q, BooleanOperationType.BoolSubtract, tol, null);
                if (h != null && h.Count == 1) g = BoThangHang(h[0], tol);
            }
            return g;
        }

        /// Trong khấc q còn một ô 0,1 x 0,1 m không nằm trong cột hay tường đặc nào (hộp đặc HopDac tính là rỗng). Khe hẹp hơn 0,1 m: nét vẽ hở quanh cột, khuôn cửa.
        static bool KhacRong(NenKhoi n, List<Point2d> q)
        {
            double b = 0.05 / n.M;
            Point2d O = q[0];
            Vector2d u = q[1] - q[0];
            for (int i = 1; i < q.Count; i++) { Vector2d z = q[(i + 1) % q.Count] - q[i]; if (z.Length > u.Length) { u = z; O = q[i]; } }
            u = u.GetNormal();
            Vector2d v = new Vector2d(-u.Y, u.X);
            double u0 = q.Min(p => (p - O).DotProduct(u)), u1 = q.Max(p => (p - O).DotProduct(u)), v0 = q.Min(p => (p - O).DotProduct(v)), v1 = q.Max(p => (p - O).DotProduct(v));
            double x0 = q.Min(p => p.X), y0 = q.Min(p => p.Y), x1 = q.Max(p => p.X), y1 = q.Max(p => p.Y);
            List<KhoiRan> gan = n.Khoi.Where(k => k.Nguon != "hop" && k.X1 >= x0 && k.X0 <= x1 && k.Y1 >= y0 && k.Y0 <= y1).ToList();
            // lòng hộp nông (≤ KC_DAY_MAX_M) có hai mặt cách nhau như bề dày tường nên cũng thành khối "2net": cả bốn cạnh giáp khối khác thì là lòng hộp, không phải tường đặc
            gan.RemoveAll(k => k.Nguon == "2net" && k.Vong[0].Count == 4 && Enumerable.Range(0, 4).All(i =>
            {
                Point2d g = k.Vong[0][i] + (k.Vong[0][(i + 1) % 4] - k.Vong[0][i]) * 0.5, z = k.Vong[0][0] + (k.Vong[0][2] - k.Vong[0][0]) * 0.5;
                Point2d ngoai = g + (g - z).GetNormal() * (0.01 / n.M);
                return n.Khoi.Any(t => t != k && t.Chua(ngoai));
            }));
            // tấm mỏng uốn cong trong khấc: bồn tắm, buồng tắm kính, bàn góc, là đồ đặt trên sàn của phòng
            if (gan.Any(k => (k.Mong || k.Nguon == "2net") && k.Vong[0].Count > 4 && k.Vong[0].Count(p => TrongDaGiac(q, p)) >= 3)) return false;
            int nx = (int)((u1 - u0) / b) + 1, ny = (int)((v1 - v0) / b) + 1;
            int[,] r = new int[nx + 1, ny + 1]; // cạnh ô vuông rỗng lớn nhất kết thúc ở điểm dò này
            for (int i = 0; i < nx; i++)
            {
                if ((i & 63) == 0) KiemEsc();
                for (int j = 0; j < ny; j++)
                {
                    Point2d p = O + u * (u0 + (i + 0.5) * b) + v * (v0 + (j + 0.5) * b);
                    if (!TrongDaGiac(q, p) || gan.Any(k => k.Chua(p))) continue;
                    r[i + 1, j + 1] = 1 + Math.Min(r[i, j], Math.Min(r[i, j + 1], r[i + 1, j]));
                    if (r[i + 1, j + 1] >= 3) return true;
                }
            }
            return false;
        }

        /// Dải bề dày tường trong ô mở (luật 12/12 số 5): cầu không có ký hiệu cửa, hai bên CÙNG một gian (không bên nào là hành lang, không hai tên phòng
        /// khác nhau, bên kia không phải ngoài nhà) => nhập dải vào vùng LỚN hơn (bằng nhau: vùng có trọng tâm nhỏ hơn theo x rồi y). Một bên hành lang,
        /// bên kia phòng, hoặc có cửa: dải để ngoài (hình C, D1 / Dw file mẫu). Luật 6: bên kia là mảnh < 2,5 m² không chữ (tiền phòng trước WC, Hoàng Yến
        /// VIP 08: 30,78 + dải 0,19 + 2,28 = 33,25 như nhãn) thì nhập cả mảnh. Trả vùng d (đã nhập) và số dải / mảnh đã nhập.
        /// ds (PCCC_RAI / rai_phong: mọi vùng của lượt): bật luật 8a cho bóng đầu tường nằm giữa 2 vùng (Dai8a).
        static List<Point2d> NhapDaiMo(NenKhoi n, List<Point2d> d, out int nhap, List<List<Point2d>> ds = null)
        {
            nhap = 0;
            double m = n.M, e = 0.005 / m, ad = Math.Abs(DienTichDaGiac(d));
            List<Point2d> d0 = d;
            bool hl0 = LaHanhLangKhoi(n, d0) || HinhHanhLang(d0, m) && !n.Chu.Any(c => TrongDaGiac(d0, c.Key)); // hành lang chữ L, T không chữ: hộp bao không hẹp (26/12, nhà ở xã hội tầng 2)
            for (int i = 0; i < n.Cau.Count; i++)
            {
                if ((++demKiem & 63) == 0) KiemEsc();
                List<Point2d> q = n.Cau[i];
                if (CauCoCua(n, q)) continue;
                if (hl0 && n.CauDai[i] * m <= 3) // miệng > 3 m là lối đi sang khoảng khác (bẫy 29, Hoàng Yến V4), không phải hốc
                {
                    int r8b = Hoc8b(n, ref d, d0, q, ds);
                    if (r8b > 0) { nhap += r8b; ad = Math.Abs(DienTichDaGiac(d)); continue; }
                }
                if (ds != null && !n.CauMo[i])
                {
                    // bóng đầu tường (luật 8a): về hành lang / vùng nhỏ hơn; chưa quyết (hai phòng có tên) thì theo luật 5 bên dưới
                    int r = -1;
                    for (int k = 0; k < 2 && r < 0; k++)
                        r = Dai8a(n, ref d, d0, q, k == 0 ? new[] { q[1], q[2] } : new[] { q[3], q[0] }, k == 0 ? new[] { q[3], q[0] } : new[] { q[1], q[2] }, ds);
                    if (r == 1) { nhap++; ad = Math.Abs(DienTichDaGiac(d)); }
                    if (r >= 0) continue;
                }
                // cạnh dài của cầu: (q1, q2) và (q3, q0)
                Point2d[][] dai = { new[] { q[1], q[2] }, new[] { q[3], q[0] } };
                for (int k = 0; k < 2; k++)
                {
                    Point2d g = dai[k][0] + (dai[k][1] - dai[k][0]) * 0.5, g2 = dai[1 - k][0] + (dai[1 - k][1] - dai[1 - k][0]) * 0.5;
                    // biên GỐC d0: dải chỉ kề mảnh vừa nhập thì bên kia tự xét (ca kcrv 1: A nhập tiền phòng rồi lấy luôn dải của B => hai vùng chồng)
                    if (CachVong(d0, g) > e) continue;
                    Vector2d ra = g2 - g;
                    if (ra.Length <= 0) continue;
                    string ld;
                    List<Point2d> kia = VungKhoiTaiDiem(n, g2 + ra.GetNormal() * e, out ld);
                    if (kia == null || !CungGian(n, d, kia)) break;
                    // khe giữa hai lớp tường / khung cửa sổ (bề rộng 2A/P < 0,25 m, lối vào ngắn hơn nửa chiều dài khe) không phải sàn: không nhập dải, mảnh
                    // (Hoàng Anh 2 T2 tường ngoài khu X). Khe hở trọn một cạnh dài ra dải (bóng tường 100 mm cách mặt tường 58 mm, phòng 27,30) vẫn nhập.
                    double pk = ChuVi(kia);
                    if (2 * Math.Abs(DienTichDaGiac(kia)) / pk * m < 0.25 && dai[1 - k][0].GetDistanceTo(dai[1 - k][1]) < 0.25 * pk) break;
                    List<Point2d> kiaGoc = kia;
                    // luật 6: mảnh gốc < 2,5 m² không chữ; chỉ nhập vào MỘT phòng kề (lớn nhất), không thì hai vùng chồng nhau (review bước 4 CHẶN 1)
                    bool manh = Math.Abs(DienTichDaGiac(kiaGoc)) * m * m < 2.5 && !n.Chu.Any(c => TrongDaGiac(kiaGoc, c.Key));
                    if (manh) { List<Point2d> chu = ChuManh(n, kiaGoc); manh = chu != null && TrongDaGiac(d, DiemTrongVong(chu, 0.001 / m)); }
                    if (!n.MatGon.TryGetValue(kiaGoc, out kia)) n.MatGon[kiaGoc] = kia = LamGonKhoi(n, kiaGoc); // so diện tích cùng kiểu với d (đã làm gọn)
                    double ak = Math.Abs(DienTichDaGiac(kia));
                    if (!manh && (ak > ad + 1e-6 * ad || (Math.Abs(ak - ad) <= 1e-6 * ad && SoTam(kia, d) < 0))) break;
                    // dải lấn 1 mm vào d như Dai8a (bẫy 27: chỉ chạm cạnh, lệch phần mm => Region ra 2 mặt; Hoàng Yến hốc WC không nhập được V16)
                    Vector2d vao = -ra.GetNormal() * (0.001 / m);
                    List<List<Point2d>> h = BoolVung(d, q.Select(z => CachDoan(dai[k], z) <= e ? z + vao : z).ToList(), BooleanOperationType.BoolUnite, 0.002 / m, null);
                    // bên kia cũng là d và dải khép vòng quanh vách lửng: lấn cả hai bên thì vách thành lỗ (null), không nhập. Nhà xoay 30° chỉ chạm cạnh nên hợp vẫn ra một vòng tự chạm, bước sau không trừ được thang
                    if (h != null && h.Count == 1 && CachVong(d, g2) <= e && BoolVung(d, q.Select(z => CachDoan(dai[k], z) <= e ? z + vao : z - vao).ToList(), BooleanOperationType.BoolUnite, 0.002 / m, null) == null) break;
                    if (h != null && h.Count == 1) { d = h[0]; nhap++; }
                    if (manh && h != null && h.Count == 1)
                    {
                        h = BoolVung(d, kiaGoc, BooleanOperationType.BoolUnite, 0.002 / m, null); // mặt gốc: bản làm gọn của mảnh chữ L có thể nở lấn WC
                        if (h != null && h.Count == 1) { d = h[0]; ad = Math.Abs(DienTichDaGiac(d)); nhap++; }
                    }
                    break;
                }
            }
            // lan can (cặp 2 nét < 80 mm ở biên khu ô X, GopKhuX8d) giữa 2 vùng: dải hẹp luật 8a, về vùng nhỏ hơn (Hoàng Anh 2 T2: lan can 60 mm về
            // hành lang chữ U). Vách WC / thạch cao 50–80 mm giữa hai phòng là TƯỜNG (khối cứng 7a, luật 10): vùng dừng ở mặt phía mình (review 14/12 CHẶN 1).
            if (ds != null)
                foreach (KhoiRan k in n.LanCan)
                {
                    Point2d[][] cd = CanhDaiDai(k.Vong[0]);
                    for (int t = 0; t < 2; t++)
                    {
                        int r = Dai8a(n, ref d, d0, k.Vong[0], cd[t], cd[1 - t], ds, true);
                        if (r == 1) nhap++;
                        if (r >= 0) break;
                    }
                }
            return d;
        }

        /// Mặt hẹp mà PhongThat bỏ (24/12, nhà phố): (a) phần của phòng, hai bên dài đều giáp mặt trong nhà, mở sang phòng qua ô không cửa => nhập vào phòng đó cùng dải ô mở (P.M01 lửng 21,73 + 5,04); mảnh < 2,5 m² vẫn do NhapDaiMo.
        /// Buồng thang (LaBuongThang) không nhận dải: nhập vào thì hộp bậc tụt dưới 1/2 vùng, buồng thang thành vùng rải.
        /// (b) lối đi hẹp: ≥ 3 m², chỗ hẹp nhất ≥ 0,9 m, hai bên dài đều là phòng / hành lang, có cửa hoặc ô mở sang một bên => vùng riêng (dải 1,2 m giữa cửa lùa và vách kính); lô gia, khe ngoài nhà có một bên dài trống nên không nhận.
        /// (c) gian phụ cạnh hành lang (26/12, gian rác nhà ở xã hội): cùng hai ngưỡng của (b), có cửa CÓ CÁNH mở thẳng ra hành lang, không cần kẹp giữa hai phòng => vùng riêng; gian trong vào bằng cửa có cánh
        /// từ chính gian đó cũng vậy, dưới ngưỡng thì ghi soat. Ban công, lô gia có cửa từ phòng nên không nhận; phía ngoài nhà toàn lan can (GiapLanCan) là ban công chung, không nhận; lan can vẽ như tường (hai nét từ 80 mm, tường không hatch) thì không tách được, dấu soát nhắc.
        /// Có bậc bên trong hay ngay trên biên là khu thang (b6 karaoke: nửa sảnh thang 6,84); thông sang mặt có bậc hay chiếu nghỉ bị cắt rời (SatBac) qua cửa có cánh hoặc ô mở là buồng đệm trước thang (hành lang có thang hở thì không tính).
        /// boQua: WC, thang, giếng. ganThang: sát thang / giếng, là sảnh hay buồng đệm (luật riêng), chỉ không nhận ở (b). Trả danh sách vùng mới; hep = mặt còn lại không thành vùng, để in lý do.
        /// shortcut: cửa lùa và cửa sổ đọc như nhau (LaCuaSo), giếng trời không dấu X, không chữ kẹp giữa hai phòng cũng nhận: ghi vào soat; phân biệt được thì bỏ giếng trời ở đây.
        static List<List<Point2d>> DaiHep(NenKhoi n, List<List<Point2d>> mat, List<List<Point2d>> pt, Func<List<Point2d>, bool> boQua, Func<List<Point2d>, bool> ganThang, HashSet<List<Point2d>> coLo, HashSet<List<Point2d>> sanhThang,
            List<string> gop, List<List<Point2d>> rieng, List<string> soat, List<List<Point2d>> hep)
        {
            double m = n.M, e = 0.005 / m;
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            Func<double, string> so = x => Math.Round(x, 2).ToString(CultureInfo.InvariantCulture);
            List<List<Point2d>> kq = pt.ToList(), phu = new List<List<Point2d>>();
            HashSet<KhoiRan> oBac = OBac(n, true); // bậc vẽ bằng ô kín không nằm trong n.Bac
            Func<List<Point2d>, bool> coBac = f => n.Bac.Select(s => s[0] + (s[1] - s[0]) * 0.5).Concat(oBac.SelectMany(k => k.Vong[0])).Any(p => TrongDaGiac(f, p) || CachVong(f, p) <= e);
            Func<List<Point2d>, bool> laPhu = f => !ganThang(f) && !coBac(f) && !NetCheo(n, f, RongHepNhat(f)) && !GiapLanCan(n, f, mat)
                && !n.Chu.Any(z => TrongDaGiac(f, z.Key) && RX.Regex.IsMatch(ChuanTen(z.Value), CHU_KHONG_SAN))
                && !QuaCuaCanh(n, f, mat).Concat(mat.Where(g => g != f && OMoGiua(n, f, g).Count > 0)).Any(g => (coBac(g) || SatBac(n, g)) && !LaHanhLangNhieuCua(n, g, f, mat));
            for (int luot = 0; luot < 2; luot++) // (a) xong hết rồi mới (b): ô có cửa sang dải vừa nhập vẫn thấy vùng ở bên kia cửa
            foreach (List<Point2d> f in mat)
            {
                Point2d c = DiemTrongMat(f);
                double a = dt(f), r = RongHepNhat(f) * m;
                if (a < 1.5 || r < 0.6 || boQua(f) || kq.Any(g => TrongDaGiac(g, c))) continue;
                // bên dài kia không giáp mặt nào = dải ngoài mặt đứng sau cửa sổ một nét (trường học, dải giữa phòng học và lam chắn nắng): không nhập
                bool trongNha = a >= 2.5 && KepGiua(f, mat, m) && !NetCheo(n, f, r / m);
                List<Point2d> chu = trongNha && luot == 0 ? ChuManh(n, f) : null;
                int ic = chu == null || dt(chu) < a ? -1 : kq.FindIndex(g => TrongDaGiac(g, DiemTrongMat(chu)));
                if (ic >= 0 && !coLo.Contains(kq[ic]) && !LaBuongThang(kq[ic], n.Bac, m, false))
                {
                    List<Point2d> hop = NoiQuaCau(n, f, kq[ic]);
                    if (hop != null)
                    {
                        gop.Add(so(dt(kq[ic])) + "+" + so(a) + "->" + so(dt(hop)) + "@" + ToaDoGon(c));
                        List<Point2d> cu = kq[ic];
                        kq[ic] = hop;
                        if (sanhThang.Remove(cu)) sanhThang.Add(kq[ic]); // so theo tham chiếu: sảnh trước thang bộ nhận dải vẫn là sảnh
                        continue;
                    }
                }
                if (luot == 0) continue;
                if (trongNha && a >= 3 && r >= 0.9 && !ganThang(f) && KepGiua(f, kq, m)
                    && !n.Chu.Any(z => TrongDaGiac(f, z.Key) && RX.Regex.IsMatch(ChuanTen(z.Value), CHU_KHONG_SAN)))
                {
                    List<List<Point2d>> cua = n.Cau.Where(q => new[] { new[] { q[1], q[2], q[3], q[0] }, new[] { q[3], q[0], q[1], q[2] } }.Any(s =>
                    {
                        Point2d g1 = s[0] + (s[1] - s[0]) * 0.5, g2 = s[2] + (s[3] - s[2]) * 0.5;
                        return g1.GetDistanceTo(g2) > 0 && CachVong(f, g1) <= e && kq.Any(g => TrongDaGiac(g, g2 + (g2 - g1).GetNormal() * e));
                    })).ToList();
                    if (cua.Count > 0)
                    {
                        kq.Add(f); rieng.Add(f);
                        if (cua.All(q => LaCuaSo(n, q))) soat.Add(so(a) + "@" + ToaDoGon(c) + SOAT_DAI_HEP);
                        continue;
                    }
                }
                if (a >= 3 && r >= 0.9 && QuaCuaCanh(n, f, kq).Any(g => LaHanhLangNhieuCua(n, g, f, mat)) && laPhu(f)) // laPhu tốn giờ nhất, xét sau cùng: trường học 2600 nét từng quá hạn 30 giây
                {
                    kq.Add(f); rieng.Add(f); phu.Add(f); soat.Add(so(a) + "@" + ToaDoGon(c) + SOAT_PHU);
                    continue;
                }
                hep.Add(f);
            }
            foreach (List<Point2d> f in hep.ToList())
            {
                if (phu.Count == 0 || !QuaCuaCanh(n, f, phu).Any() || !laPhu(f)) continue;
                if (dt(f) >= 3 && RongHepNhat(f) * m >= 0.9) { kq.Add(f); rieng.Add(f); hep.Remove(f); soat.Add(so(dt(f)) + "@" + ToaDoGon(DiemTrongMat(f)) + SOAT_PHU); }
                else soat.Add(so(dt(f)) + "@" + ToaDoGon(DiemTrongMat(f)) + " gian nhỏ sau gian phụ chưa có vùng: cần rải thì bấm vùng");
            }
            return kq;
        }

        const string SOAT_PHU = " gian phụ hẹp cạnh hành lang: là ban công thì xoá vùng"; // vùng trước nay bỏ: để người dùng soát
        const string SOAT_DAI_HEP = " dải hẹp giữa hai phòng, chỉ có cửa lùa hoặc cửa sổ: giếng trời thì xoá vùng";
        const string CHU_KHONG_SAN = "THONGTANG|GIENGTROI|(HOP|TRUC)(KYTHUAT|KT)|^(HOP)?GEN";

        /// Cặp nét < 80 mm k là khung cửa sổ, không phải lan can: trong 0,25 m hai phía có từ 4 vị trí nét song song, hoặc đúng 3 vị trí cách đều nhau dày từ 90 mm (kính giữa khung; lan can hai nét cộng mép sàn thì lệch), mỗi vị trí phủ ≥ 30 % chiều dài.
        static bool LaKhungCuaSo(NenKhoi n, KhoiRan k)
        {
            bool kq;
            if (n.KhungKinh.TryGetValue(k, out kq)) return kq;
            double m = n.M, gan = 0.25 / m;
            List<Point2d> z = k.Vong[0];
            Point2d[] c = z.Select((p, i) => new[] { p, z[(i + 1) % z.Count] }).OrderByDescending(s => s[0].GetDistanceTo(s[1])).First();
            double L = c[0].GetDistanceTo(c[1]);
            if (L > 0)
            {
                Vector2d u = (c[1] - c[0]) / L, w = new Vector2d(-u.Y, u.X);
                if (n.LuoiNet == null) n.LuoiNet = new LuoiDoan(n.Net, 1 / m);
                List<double> vt = n.LuoiNet.Tim(k.X0 - gan, k.Y0 - gan, k.X1 + gan, k.Y1 + gan).Select(i => n.Net[i]).Where(s =>
                {
                    double wa = (s[0] - c[0]).DotProduct(w), wb = (s[1] - c[0]).DotProduct(w), ta = (s[0] - c[0]).DotProduct(u), tb = (s[1] - c[0]).DotProduct(u);
                    return Math.Abs(wa) <= gan && Math.Abs(wa - wb) <= 0.005 / m && Math.Min(L, Math.Max(ta, tb)) - Math.Max(0, Math.Min(ta, tb)) >= 0.3 * L;
                }).Select(s => Math.Round((s[0] - c[0]).DotProduct(w) * m / 0.01)).Distinct().OrderBy(v => v).ToList(); // đơn vị 10 mm
                kq = vt.Count >= 4 || vt.Count == 3 && vt[2] - vt[0] >= 9 && Math.Abs(vt[0] + vt[2] - 2 * vt[1]) <= 2;
            }
            n.KhungKinh[k] = kq;
            return kq;
        }

        /// Ban công: phía ngoài nhà của mặt f (từ 1 m, sau 0,35 và 0,6 m không có mặt nào) nằm trên lan can (n.NetLanCan, cặp nét < 80 mm) từ 0,9 chiều dài. Các số như LaLoGia, LaBanCong.
        /// huong: chỉ xét cạnh quay ra hướng đó (lô gia lõm vào: hai bên là tường, một phía lan can), khung cửa sổ của hốc hành lang không tính là lan can.
        static bool GiapLanCan(NenKhoi n, List<Point2d> f, List<List<Point2d>> mat, Vector2d? huong = null)
        {
            double m = n.M, ngoai = 0, lan = 0;
            List<Point2d[]> lanCan = n.NetLanCan.Concat(n.Khoi.Where(k => k.Mong && !(huong.HasValue && LaKhungCuaSo(n, k))).SelectMany(k => k.Vong[0].Select((p, i) => new[] { p, k.Vong[0][(i + 1) % k.Vong[0].Count] }))).ToList();
            if (lanCan.Count == 0) return false;
            double x0 = f.Min(p => p.X) - 0.7 / m, y0 = f.Min(p => p.Y) - 0.7 / m, x1 = f.Max(p => p.X) + 0.7 / m, y1 = f.Max(p => p.Y) + 0.7 / m;
            List<List<Point2d>> gan = mat.Where(g => g != f && g.Max(p => p.X) >= x0 && g.Min(p => p.X) <= x1 && g.Max(p => p.Y) >= y0 && g.Min(p => p.Y) <= y1).ToList(); // chỉ mặt ở tầm dò 0,6 m
            MauVien(f, 0.1, m, (q, ra, l) =>
            {
                if (huong.HasValue && ra.DotProduct(huong.Value) < 0.9) return;
                if (gan.Any(g => (TrongDaGiac(g, q + ra * (0.35 / m)) || TrongDaGiac(g, q + ra * (0.6 / m))))) return;
                ngoai += l * m;
                if (lanCan.Any(s => CachDoan(s, q) <= 0.15 / m)) lan += l * m;
            });
            return ngoai >= 1 && lan >= 0.9 * ngoai;
        }

        /// Các mặt của ds ở bên kia một cửa CÓ CÁNH (n.DuongCua: đường cửa đóng) nằm trên biên mặt f: từ giữa đường cửa dò vuông góc hai phía ≤ 0,5 m, gặp tường thì dừng.
        static IEnumerable<List<Point2d>> QuaCuaCanh(NenKhoi n, List<Point2d> f, List<List<Point2d>> ds)
        {
            foreach (Point2d[] s in n.DuongCua)
            {
                Point2d c = s[0] + (s[1] - s[0]) * 0.5;
                if (CachVong(f, c) * n.M > 0.5) continue;
                Vector2d v = (s[1] - s[0]).GetPerpendicularVector().GetNormal() / n.M;
                Func<Vector2d, IEnumerable<List<Point2d>>, List<Point2d>> gap = (w, tim) => new[] { 0.05, 0.15, 0.25, 0.35, 0.5 }.Select(d => c + w * d)
                    .TakeWhile(p => !n.KhoiO(p).Any(k => k.Chua(p))).Select(p => tim.FirstOrDefault(g => TrongDaGiac(g, p))).FirstOrDefault(g => g != null);
                foreach (Vector2d w in new[] { v, -v })
                {
                    if (gap(w, new[] { f }) == null) continue;
                    List<Point2d> g = gap(-w, ds.Where(x => x != f));
                    if (g != null) yield return g;
                }
            }
        }

        /// g là hành lang trong nhà: chữ HÀNH LANG, hoặc hình hành lang không mang tên phòng mà ngoài mặt tru còn cửa có cánh sang từ 3 mặt khác (hành lang nhiều cửa phòng; phòng dài hẹp có cửa ra ban công thì không).
        static bool LaHanhLangNhieuCua(NenKhoi n, List<Point2d> g, List<Point2d> tru, List<List<Point2d>> mat)
        {
            List<string> chu = n.Chu.Where(c => TrongDaGiac(g, c.Key)).Select(c => c.Value).ToList();
            if (chu.Any(LaChuHanhLang)) return true;
            // thẻ cửa, cốt, ghi chú (D1, +0.000) không phải tên phòng
            return !chu.Any(c => LaTenKhoang(c) || RX.Regex.IsMatch(c, @"^P\s*\.\s*[^\s.]")) && (LaHanhLangKhoi(n, g) || HinhHanhLang(g, n.M)) && QuaCuaCanh(n, g, mat.Where(f => f != tru && Math.Abs(DienTichDaGiac(f)) * n.M * n.M >= 1).ToList()).Distinct().Count() >= 3;
        }

        /// Các ô mở không cửa, không kính nối thẳng mặt f với mặt g.
        static List<List<Point2d>> OMoGiua(NenKhoi n, List<Point2d> f, List<Point2d> g)
        {
            double e = 0.005 / n.M;
            return n.Cau.Where(q =>
            {
                Point2d g1 = q[1] + (q[2] - q[1]) * 0.5, g2 = q[3] + (q[0] - q[3]) * 0.5;
                return (g2 - g1).Length > 0 && (CachVong(f, g1) <= e && CachVong(g, g2) <= e || CachVong(f, g2) <= e && CachVong(g, g1) <= e)
                    && !CoCuaO(n, q) && !LaCuaSo(n, q.ToList(), true); // bản chép: cửa lùa mà một má là mặt tường (CauMo tắt) vẫn là cửa, không đổi kết quả đã nhớ của q
            }).ToList();
        }

        /// Có nét vẽ (không phải nét đứt, nét trục: n.NetDut) nằm trong ô q.
        static bool CoNetTrongO(NenKhoi n, List<Point2d> q)
        {
            double e = 0.005 / n.M;
            return n.Net.Any(s => Enumerable.Range(1, 9).Any(i => { Point2d z = s[0] + (s[1] - s[0]) * (i / 10.0); return TrongDaGiac(q, z) && CachVong(q, z) > e; }));
        }

        /// Phần ô mở q mà cả hai mặt f, g cùng giáp: cầu của góc chữ L vẽ hở còn phủ ô góc nằm trong bề dày tường (như Hoc8b).
        static List<Point2d> MiengChung(NenKhoi n, List<Point2d> q, List<Point2d> f, List<Point2d> g)
        {
            Point2d[] a = { q[1], q[2] }, b = { q[0], q[3] };
            double[] tf = DoanChung(a, b, 0.005 / n.M, new[] { f }), tg = DoanChung(a, b, 0.005 / n.M, new[] { g });
            if (tf == null || tg == null || Math.Min(tf[1], tg[1]) <= Math.Max(tf[0], tg[0])) return q;
            double t0 = Math.Max(tf[0], tg[0]), t1 = Math.Min(tf[1], tg[1]);
            return new List<Point2d> { b[0] + (b[1] - b[0]) * t0, a[0] + (a[1] - a[0]) * t0, a[0] + (a[1] - a[0]) * t1, b[0] + (b[1] - b[0]) * t1 };
        }

        const string SOAT_THE = " hai hành lang thông nhau, chưa hợp vì thẻ ";

        /// Người dùng 22/12: hành lang nối hành lang không qua cửa, không qua tường là MỘT vùng. Ở đây chỉ NHỚ miệng vào n.MiengHL, không đổi vùng: ghép sớm thì các bước lọc sau xét sai hình (buồng thang, hốc, sảnh thang máy).
        /// Miệng = ô mở không cửa, không kính, trong ô không có nét vẽ, giữa hai mặt của vung đều là hành lang trong nhà (LaHanhLangNhieuCua, không chữ SẢNH; mặt không có hình hành lang mà mang tên phòng khác là gian mở, không phải hành lang), rộng hay hẹp, hai mép thẳng hay lệch.
        /// giu: mặt không ghép (hành lang vòng, hành lang bên, sảnh trước thang bộ). Mặt có cạnh dài nhất nhìn ra ngoài nhà toàn lan can là ban công, lô gia không chữ: không ghép (hai đầu có thể là tường nên chỉ xét phía đó).
        static void MiengHanhLang(NenKhoi n, List<List<Point2d>> vung, Func<List<Point2d>, bool> giu, List<string> soat)
        {
            Func<List<Point2d>, List<Point2d>> noi = q => { Vector2d w = (q[3] + (q[0] - q[3]) * 0.5 - (q[1] + (q[2] - q[1]) * 0.5)).GetNormal() * (0.01 / n.M); return new List<Point2d> { q[0] + w, q[1] - w, q[2] - w, q[3] + w }; }; // nét ngang miệng vẽ trùng mép tường cũng là vật trong ô
            // 27/12: mặt có tên phòng ghi bằng thuộc tính block thì không ghép: SẢNH, LOBBY chắc là gian khác; thẻ khác (KHU CHỜ, P.101, DKT, EXIT) có khi chỉ là thẻ thiết bị, ghi chú: thêm can_soat, trừ khi trong mặt có chữ HÀNH LANG thì vẫn ghép
            Func<string, bool> laSanh = c => LaChuSanh(c) || c.Contains("LOBBY");
            Func<List<Point2d>, List<string>> tenThuoc = f => n.ChuThuoc.Where(c => TrongDaGiac(f, c.Key)).Select(c => c.Value).ToList();
            Func<List<Point2d>, string> theLa = f => { List<string> ten = tenThuoc(f); return ten.Concat(n.Chu.Where(c => TrongDaGiac(f, c.Key)).Select(c => c.Value)).Any(LaChuHanhLang) ? null : ten.FirstOrDefault(); };
            List<List<Point2d>> hl = vung.Where(f => (LaHanhLangKhoi(n, f) || HinhHanhLang(f, n.M)) && !giu(f) && !tenThuoc(f).Any(laSanh) && !n.Chu.Any(c => (LaChuSanh(c.Value) || ChuanTen(c.Value).Contains("LOBBY")
                || !HinhHanhLang(f, n.M) && !LaChuHanhLang(c.Value) && LaTenKhoang(c.Value)) && TrongDaGiac(f, c.Key))).ToList();
            Func<List<Point2d>, List<Point2d>, bool> trongNha = (f, g) =>
            {
                if (!LaHanhLangNhieuCua(n, f, g, n.Mat)) return false;
                Vector2d v = f.Select((p, i) => f[(i + 1) % f.Count] - p).OrderByDescending(w => w.Length).First().GetPerpendicularVector().GetNormal();
                return !GiapLanCan(n, f, n.MatGoc, v) && !GiapLanCan(n, f, n.MatGoc, -v);
            };
            for (int i = 0; i < hl.Count; i++)
                for (int j = i + 1; j < hl.Count; j++)
                {
                    KiemEsc();
                    List<Point2d> a = hl[i], b = hl[j];
                    List<List<Point2d>> mo = OMoGiua(n, a, b).Select(q => MiengChung(n, q, a, b)).ToList();
                    if (mo.Count == 0 || mo.Any(q => CoNetTrongO(n, noi(q))) || !trongNha(a, b) || !trongNha(b, a)) continue;
                    List<Point2d> coThe = new[] { a, b }.FirstOrDefault(f => theLa(f) != null);
                    if (coThe == null) { n.MiengHL.AddRange(mo); continue; }
                    string dong = ChoSoat(coThe, n.M) + SOAT_THE + theLa(coThe);
                    n.MiengThe.AddRange(mo.Select(q => new KeyValuePair<List<Point2d>, string>(q, dong)));
                    if (!soat.Contains(dong)) soat.Add(dong);
                }
        }

        /// Hợp hai vùng ở hai bên từng miệng hành lang đã nhớ, sau mọi bước lọc và sau khi chọn cách. Bên nào không còn vùng, đã cùng một vùng, bị giu, hoặc hợp ra vòng kín (quanh khối phòng, quanh cột) thì để nguyên. Không có gì để hợp: trả đúng danh sách vung.
        static List<List<Point2d>> HopHanhLang(NenKhoi n, List<List<Point2d>> vung, Func<List<Point2d>, bool> giu, GhiDong ed)
        {
            if (n == null || n.MiengHL.Count == 0) return vung;
            List<List<Point2d>> kq = vung.ToList(), moi = new List<List<Point2d>>();
            foreach (List<Point2d> q in n.MiengHL)
            {
                List<Point2d>[] ben = HaiBenKinh(q, n.M).Select(p => kq.FirstOrDefault(f => TrongDaGiac(f, p))).ToArray();
                if (ben[0] == null || ben[1] == null || ben[0] == ben[1] || ben.Any(f => !moi.Contains(f) && giu(f))) continue;
                Vector2d lan = (q[3] + (q[0] - q[3]) * 0.5 - (q[1] + (q[2] - q[1]) * 0.5)).GetNormal() * (0.001 / n.M); // lấn 1 mm vào hai bên như NoiQuaCau; sai số nối 1e-6 m: toạ độ lệch 0,01-0,5 mm sinh cạnh vụn, nối 2 mm thì hụt vòng, hợp không ra
                List<List<Point2d>> h = BoolVung(ben[0], new List<Point2d> { q[0] + lan, q[1] - lan, q[2] - lan, q[3] + lan }, BooleanOperationType.BoolUnite, 1e-6 / n.M, null);
                if (h != null && h.Count == 1) h = BoolVung(h[0], ben[1], BooleanOperationType.BoolUnite, 1e-6 / n.M, null);
                if (h == null || h.Count != 1) continue;
                List<Point2d> hop = BoThangHang(h[0], 0.002 / n.M);
                kq[kq.IndexOf(ben[0])] = hop;
                kq.Remove(ben[1]);
                moi.RemoveAll(ben.Contains);
                moi.Add(hop);
            }
            if (moi.Count == 0) return vung;
            ed.WriteMessage("\n[TKPCCC] gop_hanh_lang=" + moi.Count + " m2=" + string.Join(",", moi.Select(f => Math.Round(Math.Abs(DienTichDaGiac(f)) * n.M * n.M, 1).ToString(CultureInfo.InvariantCulture)))
                + TaiMat(moi) + " (hành lang nối hành lang qua chỗ không cửa, không tường: một vùng, lúc rải mới cắt thành dải).");
            return kq;
        }

        const string SOAT_HL_CHUA = " khúc hẹp có nhiều cửa, chưa có vùng: là hành lang thì bấm vùng", SOAT_HL_NHO = " hành lang nhỏ nhiều cửa phòng: là buồng đệm, ban công, sân thì xoá vùng", SOAT_HL_NOI = " khúc hành lang bị đầu tường hộp kỹ thuật cắt rời, đã nối lại: xem ranh";

        /// Hành lang nhỏ trước thang, thang máy mà PhongThat bỏ vì hẹp (27/12; người dùng 21/11: chỉ bỏ buồng đệm, hành lang nhiều cửa phòng thì rải). Làm sau khi chọn cách, trên vùng đã chọn, nên đúng cho cả hai cách.
        /// Cụm mặt hẹp thông nhau qua ô mở từ 0,6 m thành vùng khi (a) có cửa sang từ hai PHÒNG khác nhau (không kể thang, thang máy, WC, hộp kỹ thuật, hành lang; đếm phòng chứ không đếm ký hiệu cửa, nên cửa phòng kề ở góc không tính),
        /// chỗ rộng nhất từ 0,9 m, từ 2 m², không mở thẳng sang phòng, hai bên dài đều có gian trong nhà hoặc hai đầu là hai phòng có cửa đó (một bên dài trống, cửa cùng một phía là ban công, sân sau, lối đi bên hông) và không mang chữ hộp kỹ thuật, gen, nếu không thì chỉ thêm dấu soát; hoặc (b) là khúc giữa hai vùng, ít nhất một là hành lang, mọi miệng sang vùng từ 0,9 m: nhập vào hành lang. Thông với mặt có bậc: khu thang, không nhận.
        static List<List<Point2d>> ThemHanhLangNho(NenKhoi n, List<List<Point2d>> vung, Func<List<Point2d>, bool> boQua, Func<List<Point2d>, bool> giu, List<List<Point2d>> moi, List<string> soat, Func<List<Point2d>, bool> khuWc = null, List<List<Point2d>> hep = null, List<List<Point2d>> vungKhoi = null, List<List<Point2d>> matCu = null)
        {
            // khuWc: mặt giáp tường WC bị bỏ như khu rửa tay dù không hẹp. Lượt hai: chỉ dùng để nối hai khúc hành lang mà nó mở thẳng ra (chung cư 27/12), không thành vùng riêng.
            // vungKhoi: vùng của khối cứng khi cách cũ thắng: mặt không hẹp mà khối cứng đã nhận cũng xét (chung cư tầng 4–6, 30/12: hành lang 7,8 m² cách cũ bỏ).
            // hep: mặt hẹp lượt một đã lọc, lượt hai dùng lại (trường học: lọc hai lần làm gói spec quá 75 giây).
            if (khuWc != null) vung = ThemHanhLangNho(n, vung, boQua, giu, moi, soat, null, hep = new List<List<Point2d>>(), vungKhoi, matCu);
            double m = n.M;
            HashSet<KhoiRan> oBac = OBac(n, true);
            Func<List<Point2d>, bool> coBac = f => n.Bac.Select(s => s[0] + (s[1] - s[0]) * 0.5).Concat(oBac.SelectMany(k => k.Vong[0])).Any(p => TrongDaGiac(f, p)),
                laHl = f => LaHanhLangKhoi(n, f) || HinhHanhLang(f, m) && n.HopCua.Select(h => new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2)).Where(p => TrongDaGiac(f, p) || CachVong(f, p) * m <= 0.6).Select(p => Tuple.Create(Math.Round(p.X * m), Math.Round(p.Y * m))).Distinct().Count() >= 4 // phòng chữ L có lối vào cũng ra hình hành lang: phải nhiều cửa
                    || n.Chu.Any(c => LaChuSanh(c.Value) && TrongDaGiac(f, c.Key));
            Func<List<Point2d>, bool> coVung = f => { Point2d d = DiemTrongMat(f); return vung.Any(v => TrongDaGiac(v, d)); }, khoiCo = f => vungKhoi != null && vungKhoi.Any(v => TrongDaGiac(v, DiemTrongMat(f)));
            List<List<Point2d>> nho = n.Mat.Where(f => Math.Abs(DienTichDaGiac(f)) * m * m >= 0.1 && RongHepNhat(f) * m >= 0.1 && (khuWc == null ? PhongThat(new List<List<Point2d>> { f }, m).Count == 0 || khoiCo(f) : !hep.Contains(f) && khuWc(f))
                && !coVung(f) && !coBac(f) && !boQua(f) && !NetCheo(n, f, Math.Max(RongHepNhat(f), 0.9 / m)) && !GiapLanCan(n, f, n.Mat)).ToList();
            int soWc = khuWc == null ? int.MaxValue : nho.Count;
            if (nho.Count == 0) return vung;
            if (khuWc != null) nho.AddRange(hep.Where(f => !coVung(f)));
            else if (hep != null) hep.AddRange(nho);
            int[] cum = Enumerable.Range(0, nho.Count).ToArray();
            List<Tuple<int, List<Point2d>, double>> mo = new List<Tuple<int, List<Point2d>, double>>(); // mặt hẹp, mặt hay vùng bên kia ô mở, bề rộng ô (m)
            List<Tuple<int, Point2d>> cua = new List<Tuple<int, Point2d>>(); // mặt hẹp, điểm bên kia cửa
            // bản lề, đầu cánh đóng; cung vẽ rời chưa biết đầu nào là đóng nên thêm đầu kia
            List<Point2d[]> dong = n.DuongCua.Concat(n.Cung.Where(u => u.Hop != null).SelectMany(u => new[] { new[] { u.C, u.Diem(0), u.Diem(u.Quet) }, new[] { u.C, u.Diem(u.Quet), u.Diem(0) } })).ToList();
            Func<List<Point2d>, Point2d, bool> nam = (q, z) => TrongDaGiac(q, z) || CachVong(q, z) * m <= 0.1;
            foreach (List<Point2d> q in n.Cau)
            {
                double rong = q[1].GetDistanceTo(q[2]) * m;
                if (rong < 0.6) continue;
                Point2d[] p = HaiBenKinh(q, m);
                int[] i = p.Select(z => nho.FindIndex(f => TrongDaGiac(f, z))).ToArray();
                if (i[0] < 0 && i[1] < 0 || i[0] == i[1] || LaCuaSo(n, q.ToList(), true)) continue;
                // bản lề ngay đầu cầu: ô cửa, dù cánh chỉ phủ một phần (chung cư 30/12: góc tường chỉ còn mẩu 150 mm trước khuôn, không thành khối, nên cầu của ô cửa 0,85 m chạy lố qua góc tới 1,8 m).
                // Đầu cung kia nằm trong một ô khác: cửa của tường bên, cánh đang mở chắn ngang miệng hành lang, không phải cửa của miệng (bẫy 2)
                bool laCua = CoCuaO(n, q) || dong.Any(s => nam(q, s[0]) && nam(q, s[1]) && Math.Min(CachDoan(new[] { q[0], q[1] }, s[0]), CachDoan(new[] { q[2], q[3] }, s[0])) * m <= 0.1 && (s.Length < 3 || !n.Cau.Any(k => nam(k, s[0]) && nam(k, s[2]))));
                for (int t = 0; t < 2; t++)
                {
                    if (i[t] < 0) continue;
                    if (laCua) { cua.Add(Tuple.Create(i[t], p[1 - t])); continue; }
                    if (i[1 - t] >= 0) { int bo = cum[i[1 - t]], ve = cum[i[t]]; for (int x = 0; x < cum.Length; x++) if (cum[x] == bo) cum[x] = ve; continue; }
                    List<Point2d> kia = MatNhoNhat(n.Mat, p[1 - t]);
                    if (kia != null && coBac(kia)) mo.Add(Tuple.Create(i[t], (List<Point2d>)null, rong));
                    else if (kia == null || !boQua(kia)) { kia = MatNhoNhat(vung, p[1 - t]); if (kia != null) mo.Add(Tuple.Create(i[t], kia, rong)); }
                }
            }
            List<List<Point2d>> kq = vung.ToList();
            foreach (IGrouping<int, int> c in Enumerable.Range(0, nho.Count).GroupBy(i => cum[i]))
            {
                KiemEsc();
                if (!c.Any(i => i < soWc)) continue; // lượt hai chỉ xét cụm có mặt khu WC
                List<Tuple<int, List<Point2d>, double>> ra = mo.Where(x => c.Contains(x.Item1)).ToList();
                if (ra.Any(x => x.Item2 == null)) continue;
                List<List<Point2d>> ke = ra.Select(x => x.Item2).Distinct().ToList();
                bool noi = ke.Count >= 2 && (khuWc == null ? ke.Any(laHl) : ke.Count(laHl) >= 2) && ra.All(x => x.Item3 >= 0.9); // khu WC: hai đầu đều phải là hành lang, không kéo hành lang vào khu rửa tay của phòng
                if (!noi)
                {
                    if (khuWc != null || ke.Count > 0 || c.Max(i => RongHepNhat(nho[i])) * m < 0.9 || c.Sum(i => Math.Abs(DienTichDaGiac(nho[i]))) * m * m < 2) continue;
                    // bên kia cửa là ô vào nhỏ của phòng (chưa thành vùng): lấy phòng mà ô đó mở sang
                    List<List<Point2d>> phong = cua.Where(x => c.Contains(x.Item1)).Select(x =>
                    {
                        List<Point2d> v = MatNhoNhat(vung, x.Item2);
                        int j = v != null ? -1 : nho.FindIndex(f => TrongDaGiac(f, x.Item2));
                        return j < 0 ? v : mo.Where(y => y.Item1 == j && y.Item2 != null).Select(y => y.Item2).FirstOrDefault();
                    }).Concat(c.SelectMany(i => QuaCuaCanh(n, nho[i], vung))).Where(v => v != null && !laHl(v)).Distinct().ToList();
                    List<Point2d> lon = c.Select(i => nho[i]).OrderByDescending(f => Math.Abs(DienTichDaGiac(f))).First();
                    bool haiPhong = phong.Count >= 2;
                    Vector2d doc = lon.Select((p, i) => lon[(i + 1) % lon.Count] - p).OrderByDescending(v => v.Length).First().GetNormal();
                    // hai phía ±h của cụm giáp một mặt trong gian trên 60 % chiều dài; dò sau 0,35 và 0,6 m như GiapLanCan: gần hơn thì gặp lòng tường hai nét
                    Func<Vector2d, List<List<Point2d>>, bool> giap = (h, gian) => new[] { h, -h }.All(w =>
                    {
                        double dai = 0, co = 0;
                        foreach (List<Point2d> f0 in c.Select(i => nho[i])) MauVien(f0, 0.1, m, (q, huong, l) =>
                        {
                            if (huong.DotProduct(w) < 0.9) return;
                            dai += l;
                            if (gian.Any(g => g != f0 && (TrongDaGiac(g, q + huong * (0.35 / m)) || TrongDaGiac(g, q + huong * (0.6 / m))))) co += l;
                        });
                        return co >= 0.6 * dai;
                    });
                    if (!haiPhong || !giap(doc.GetPerpendicularVector(), n.Mat) && !giap(doc, phong) || n.Chu.Any(z => RX.Regex.IsMatch(ChuanTen(z.Value), CHU_KHONG_SAN) && c.Any(i => TrongDaGiac(nho[i], z.Key))))
                    {
                        if (khoiCo(lon)) continue; // CanSoat đã có dấu "chỉ khối cứng có vùng" ở chỗ này
                        // không thấy đủ hai phòng (cửa lùa, phòng sau ngăn nhỏ) mà vẫn từ hai cửa không phải cửa thang, WC: chỉ thêm dấu soát
                        List<Point2d> ds = cua.Where(x => c.Contains(x.Item1)).Select(x => x.Item2).Where(p => { List<Point2d> f = MatNhoNhat(n.Mat, p); return f == null || !coBac(f) && !boQua(f); }).ToList();
                        if (haiPhong || c.Sum(i => Math.Abs(DienTichDaGiac(nho[i]))) * m * m >= 4 && ds.Any(p => ds.Any(q => q.GetDistanceTo(p) * m >= 0.6))) soat.Add(ChoSoat(lon, m) + SOAT_HL_CHUA);
                        continue;
                    }
                }
                List<int> con = c.OrderByDescending(i => Math.Abs(DienTichDaGiac(nho[i]))).ToList();
                List<Point2d> hop = nho[con[0]];
                con.RemoveAt(0);
                for (bool lai = true; lai; )
                {
                    lai = false;
                    foreach (int i in con.ToList())
                    {
                        List<Point2d> h = NoiQuaCau(n, nho[i], hop);
                        if (h != null) { hop = h; con.Remove(i); lai = true; }
                    }
                }
                List<List<Point2d>> nhap = new List<List<Point2d>>(); // hành lang đã nối vào hop
                if (noi) foreach (List<Point2d> g in ke.Select(z => kq.Contains(z) ? z : null).Where(z => z != null && laHl(z) && !giu(z)).OrderByDescending(z => Math.Abs(DienTichDaGiac(z))).ToList())
                {
                    List<Point2d> h = NoiQuaCau(n, hop, g);
                    if (h != null) { hop = h; nhap.Add(g); }
                }
                if (khuWc != null && nhap.Count < 2) continue; // khu WC chỉ để nối, không thành vùng riêng
                kq.RemoveAll(nhap.Contains); moi.RemoveAll(nhap.Contains);
                // cách cũ thắng thì ranh vùng của nó lệch mặt khối cứng: phần đã có vùng không tính hai lần
                foreach (List<Point2d> v in kq.Where(v => DtChung(hop, v) * m * m > 0.01).ToList())
                    hop = (TruVung(hop, v, 0.002 / m, new HashSet<List<Point2d>>()) ?? new List<List<Point2d>>()).OrderByDescending(f => Math.Abs(DienTichDaGiac(f))).FirstOrDefault() ?? hop;
                if (matCu != null && !noi) hop = NoiPhanThieu(n, hop, matCu, p => coBac(p) || boQua(p) || kq.Any(v => DtChung(v, p) * m * m > 0.1) || n.Chu.Any(z => TrongDaGiac(p, z.Key) && RX.Regex.IsMatch(ChuanTen(z.Value), CHU_KHONG_SAN)));
                kq.Add(hop); moi.Add(hop);
                soat.Add(ChoSoat(hop, m) + (noi ? SOAT_HL_NOI : SOAT_HL_NHO));
            }
            return moi.Count > 0 ? kq : vung;
        }

        /// Phòng hở một chỗ (ô cửa giữa hai cột, mặt đứng kính) nên không dựng được mặt, trước nay mất vùng không một lời (27/12, căn hộ chung cư): chỉ thêm dấu soát. Dấu hiệu: chữ tên phòng
        /// nằm chỗ không mặt nào, tường và cột quây từ 3/4 số hướng trong 15 m (ngoài nhà trước mặt đứng thì khoảng một nửa). Bỏ chữ SẢNH (sảnh đón ngoài trời), SÂN, MÁI CHE, HIỆN HỮU, ghi chú dài, SỐ NGƯỜI, mã có gạch hay số. PHÒNG BƠM vẫn báo: nằm trong nhà chính thì phải rải (L5).
        /// shortcut: phòng hở mà không có chữ tên thì vẫn im; dò thêm từ cửa có cánh thì 16 trong 19 dấu là sân, giếng, ngoài nhà.
        static List<string> SoatPhongHo(NenKhoi n, List<List<Point2d>> vung, Func<Point2d, bool> xet)
        {
            double m = n.M;
            Func<Point2d, bool> dac = p => n.KhoiO(p).Any(k => k.Chua(p)), trong = p => xet(p) && !dac(p) && !vung.Concat(n.Mat).Any(f => TrongDaGiac(f, p));
            Func<Point2d, Point2d, bool> thay = (a, b) => { int k = (int)Math.Ceiling(a.GetDistanceTo(b) * m / 0.1); return !Enumerable.Range(1, k).Any(i => dac(a + (b - a) * ((double)i / k))); };
            Func<Point2d, bool> quay = p => Enumerable.Range(0, 24).Count(i => !thay(p, p + new Vector2d(Math.Cos(i * Math.PI / 12), Math.Sin(i * Math.PI / 12)) * (15 / m))) >= 18;
            IEnumerable<KeyValuePair<Point2d, string>> diem = n.Chu.Where(c => LaTenKhoang(c.Value) && !LaChuSanh(c.Value) && (LoaiKhuTen(ChuanTen(c.Value)) ?? "bơm").EndsWith("bơm", StringComparison.Ordinal) && c.Value.Trim().Length <= 25 && !RX.Regex.IsMatch(ChuanTen(c.Value), "^(TUONG|SONGUOI)") && !RX.Regex.IsMatch(c.Value.Trim(), @"^\S*[-\d]\S*$"));
            List<KeyValuePair<Point2d, string>> kq = new List<KeyValuePair<Point2d, string>>();
            foreach (KeyValuePair<Point2d, string> p in diem)
            {
                KiemEsc();
                if (trong(p.Key) && !kq.Any(q => q.Key.GetDistanceTo(p.Key) * m <= 15 && thay(p.Key, q.Key)) && quay(p.Key)) kq.Add(p);
            }
            return kq.Select(p => "0@" + ToaDoGon(p.Key) + " [" + RX.Regex.Replace(p.Value, @"\s+", " ").Trim() + "] phòng hở một chỗ, không khép được thành vùng: vẽ vùng tay").ToList();
        }

        /// Thiết bị WC (tâm p) đặt trên khung kín (bàn đá, viền chậu): khung là khối cứng nên p nằm ngoài mọi mặt; khung chạm mặt f thì thiết bị là của f.
        static bool TbTrenKhoi(NenKhoi n, List<Point2d> f, Point2d p)
        {
            return n.KhoiO(p).Any(z => z.Chua(p) && z.Vong[0].Any(q => CachVong(f, q) <= 0.005 / n.M));
        }

        /// Lối vào cạnh WC (mặt nhỏ f) là phần của phòng: trả phòng phong đã nhập lối vào, phong = mặt cũ trong ds; null = không phải. Đầu tường đối diện góc WC bắc cầu ngang nên lối vào phòng khách sạn thành mặt riêng (27/12).
        /// Mọi ô mở không cửa sang đúng một phòng lớn hơn, không phải hành lang; ngoài cửa của một buồng WC còn đúng một cửa, không sang phòng có tên hay kho.
        /// Khu rửa tay (chỉ có cửa WC, hoặc cửa của hai buồng WC), khoảng đệm nhiều cửa, lối chung của hai phòng, khúc hành lang: null.
        static List<Point2d> NhapLoiVao(NenKhoi n, List<Point2d> f, List<List<Point2d>> ds, Func<List<Point2d>, bool> laWc, out List<Point2d> phong)
        {
            double e = 0.005 / n.M;
            Func<List<Point2d>, bool> laHl = g => LaHanhLangKhoi(n, g) || HinhHanhLang(g, n.M),
                coTen = g => n.Chu.Any(c => TrongDaGiac(g, c.Key) && (LaTenKhoang(c.Value) || RX.Regex.IsMatch(c.Value, @"^P\s*\.\s*[^\s.]"))); // như LaHanhLangNhieuCua: thẻ cửa, cốt không phải tên phòng
            Func<List<Point2d>, List<Point2d>, bool> giap = (g, q) => CachVong(g, q[1] + (q[2] - q[1]) * 0.5) <= e || CachVong(g, q[3] + (q[0] - q[3]) * 0.5) <= e;
            List<Point2d> buong = null;
            int cua = 0;
            phong = null;
            foreach (List<Point2d> q in n.Cau)
            {
                Point2d g1 = q[1] + (q[2] - q[1]) * 0.5, g2 = q[3] + (q[0] - q[3]) * 0.5;
                if (CachVong(f, g1) > e) { Point2d t = g1; g1 = g2; g2 = t; }
                if (CachVong(f, g1) > e || g1.GetDistanceTo(g2) <= 0) continue;
                Point2d p = g2 + (g2 - g1).GetNormal() * e;
                if (TrongDaGiac(f, p)) continue;
                List<Point2d> kia = MatNhoNhat(ds, p) ?? MatNhoNhat(n.Mat, p);
                if (CauCoCua(n, q))
                {
                    if (kia != null && laWc(kia)) { if (buong != null && buong != kia) return null; buong = kia; }
                    else if (++cua > 1 || kia != null && !laHl(kia) && (coTen(kia) || !n.Cau.Any(x => x != q && giap(kia, x)))) return null;
                    continue;
                }
                if (kia == null || phong != null && phong != kia || !ds.Contains(kia) || Math.Abs(DienTichDaGiac(kia)) <= Math.Abs(DienTichDaGiac(f)) || laWc(kia) || laHl(kia) || q[1].GetDistanceTo(q[2]) * n.M < 0.6) return null;
                phong = kia;
            }
            return cua == 1 && phong != null ? NoiQuaCau(n, f, phong) : null;
        }

        /// Mặt g nhập thêm mặt f cùng các dải ô mở giữa hai mặt. Null: giữa hai mặt chỉ có cửa, vách kính, tường, hoặc ghép không ra một vòng.
        static List<Point2d> NoiQuaCau(NenKhoi n, List<Point2d> f, List<Point2d> g)
        {
            double m = n.M;
            List<Point2d> d = g;
            foreach (List<Point2d> q in OMoGiua(n, f, g))
            {
                Vector2d lan = (q[3] + (q[0] - q[3]) * 0.5 - (q[1] + (q[2] - q[1]) * 0.5)).GetNormal() * (0.001 / m); // lấn 1 mm vào hai bên như NhapDaiMo
                List<List<Point2d>> h = BoolVung(d, new List<Point2d> { q[0] + lan, q[1] - lan, q[2] - lan, q[3] + lan }, BooleanOperationType.BoolUnite, 0.002 / m, null);
                if (h != null && h.Count == 1) d = h[0];
            }
            List<List<Point2d>> hop = d == g ? null : BoolVung(d, f, BooleanOperationType.BoolUnite, 0.002 / m, null);
            return hop != null && hop.Count == 1 ? BoThangHang(hop[0], 0.002 / m) : null;
        }

        /// Nối vào vùng v phần cùng phòng mà khối cứng gộp sang mặt bên cạnh, vì má cửa 100 mm không thành tường nên không khép ô cửa (chung cư 30/12: lối vào phòng ngủ cạnh WC 2,8 m², khúc cuối hành lang 1,4 m²).
        /// Phần thiếu p = mặt kín của cách cũ (matCu, dừng ở cửa, v chiếm từ 30 %) trừ v, 0,3–6 m². Cách cũ không thấy tường ngoài layer tường nên ranh giữa v và p phải thông từ 0,6 m: ngay sau ranh khối cứng không có tường, cửa, kính.
        /// Trong p không ô dấu X, nét chéo, lan can, tường (trừ khe giữa cánh cửa đang mở và mặt tường, khối cứng tưởng là tường). chan: chỗ không được có vùng.
        static List<Point2d> NoiPhanThieu(NenKhoi n, List<Point2d> v, List<List<Point2d>> matCu, Func<List<Point2d>, bool> chan)
        {
            double m2 = n.M * n.M, e = 0.005 / n.M;
            Func<KhoiRan, bool> laTuong = k => !k.Canh && k.Loai == 1 && !n.Khoi.Any(c => c.Canh && k.Vong[0].Concat(c.Vong[0]).Count(q => CachVong(k.Vong[0], q) <= e && CachVong(c.Vong[0], q) <= e) >= 2);
            foreach (List<Point2d> z in matCu.Where(z => DtChung(v, z) >= 0.3 * Math.Abs(DienTichDaGiac(z))).ToList())
                foreach (List<Point2d> p in TruVung(z, v, 0.002 / n.M, new HashSet<List<Point2d>>()) ?? new List<List<Point2d>>())
                {
                    double dt = Math.Abs(DienTichDaGiac(p)) * m2, thong = 0;
                    if (dt < 0.3 || dt > 6 || n.GiengX.Any(x => DtChung(p, x) * m2 > 0.02) || n.Khoi.Any(k => k.Vong.Select((w, i) => DtChung(p, w) * (i == 0 ? m2 : -m2)).Sum() > 0.02 && laTuong(k))
                        || NetCheo(n, p, Math.Max(RongHepNhat(p), 0.9 / n.M)) || GiapLanCan(n, p, n.Mat) || chan(p)) continue;
                    MauVien(v, 0.1, n.M, (q, ra, l) =>
                    {
                        Point2d s = q + ra * (0.05 / n.M);
                        if (CachVong(p, q) <= e && !n.Khoi.Any(k => !k.Canh && k.Chua(s)) && !n.Kinh.Any(k => TrongDaGiac(k, s)) && !n.Cau.Any(c => TrongDaGiac(c, s) && (CauCoCua(n, c) || LaCuaSo(n, c, true)))) thong += l * n.M;
                    });
                    List<List<Point2d>> h = thong < 0.6 ? null : BoolVung(v, p, BooleanOperationType.BoolUnite, 0.002 / n.M, null);
                    if (h != null && h.Count == 1) v = BoThangHang(h[0], 0.002 / n.M);
                }
            return v;
        }

        /// Nét xiên chạy qua mặt f một đoạn dài hơn bề rộng r: đường chéo dấu X trùm lên mặt (ô X lửng 17 m² phủ cả dải giữa hai vách), không phải sàn.
        static bool NetCheo(NenKhoi n, List<Point2d> f, double r)
        {
            Vector2d u = Enumerable.Range(0, f.Count).Select(i => f[(i + 1) % f.Count] - f[i]).OrderByDescending(z => z.Length).First().GetNormal();
            double x0 = f.Min(p => p.X), y0 = f.Min(p => p.Y), x1 = f.Max(p => p.X), y1 = f.Max(p => p.Y);
            return n.Net.Concat(n.NetDut).Any(s =>
            {
                if (Math.Max(s[0].X, s[1].X) < x0 || Math.Min(s[0].X, s[1].X) > x1 || Math.Max(s[0].Y, s[1].Y) < y0 || Math.Min(s[0].Y, s[1].Y) > y1) return false;
                Vector2d d = s[1] - s[0];
                double L = d.Length;
                if (L <= r || Math.Abs(d.X * u.Y - d.Y * u.X) < 0.17 * L || Math.Abs(d.DotProduct(u)) < 0.17 * L) return false; // song song hay vuông góc cạnh dài (≤ 10°)
                return Enumerable.Range(0, 40).Count(i => TrongDaGiac(f, s[0] + d * ((i + 0.5) / 40))) * L / 40 >= r;
            });
        }

        /// Hai bên dài của mặt f đều giáp một mặt trong pt (≤ 0,5 m, qua tường / vách / ô mở) trên ≥ 60 % chiều dài.
        static bool KepGiua(List<Point2d> f, List<List<Point2d>> pt, double m)
        {
            Point2d[] dai = Enumerable.Range(0, f.Count).Select(i => new[] { f[i], f[(i + 1) % f.Count] }).OrderByDescending(s => s[0].GetDistanceTo(s[1])).First();
            Vector2d u = (dai[1] - dai[0]).GetNormal(), v = new Vector2d(-u.Y, u.X);
            double u0 = f.Min(p => (p - dai[0]).DotProduct(u)), u1 = f.Max(p => (p - dai[0]).DotProduct(u)), v0 = f.Min(p => (p - dai[0]).DotProduct(v)), v1 = f.Max(p => (p - dai[0]).DotProduct(v));
            return new[] { v0 - 0.05 / m, v1 + 0.05 / m }.All(b => Enumerable.Range(0, 10).Count(i => Enumerable.Range(0, 10).Any(j =>
            {
                Point2d p = dai[0] + u * (u0 + (u1 - u0) * (i + 0.5) / 10) + v * (b + (b < v0 ? -1 : 1) * j * 0.05 / m);
                return pt.Any(g => TrongDaGiac(g, p));
            })) >= 6);
        }

        /// Hai cạnh dài của dải 4 đỉnh (cầu: q1q2 / q3q0; cặp 2 nét: q0q1 / q2q3).
        static Point2d[][] CanhDaiDai(List<Point2d> q)
        {
            return q[0].GetDistanceTo(q[1]) >= q[1].GetDistanceTo(q[2]) ? new[] { new[] { q[0], q[1] }, new[] { q[2], q[3] } } : new[] { new[] { q[1], q[2] }, new[] { q[3], q[0] } };
        }

        /// Luật 8d (phong_vung.md khối cứng 8d, 14/12): ô X thông tầng là vùng riêng (tầng cao nhất có X; quét một tầng thì coi là tầng trên cùng, như
        /// PhanTangX) => vùng ôm cả khu: vùng chứa tâm ô (không tên phòng, không hành lang, ≥ 1/2 trong hộp ô) + vùng kề qua cầu không cửa / vách mỏng (lan can < 80 mm), không chữ tên phòng, không hành lang, ≥ 1/2 diện
        /// tích trong hộp ô hoặc có nét bậc thang (thang, chiếu nghỉ), cùng các dải nối chúng (Hoàng Anh 2 T2: 41,45 + 22,14 + 9,07 + dải = một vùng).
        /// Chạy TRƯỚC NhapDaiMo (dải ở biên khu về vùng nhỏ hơn theo 8a). gom: ô X đã thành vùng (người gọi không khoét / thêm vùng ô nữa).
        static List<List<Point2d>> GopKhuX8d(NenKhoi n, List<List<Point2d>> vung, List<List<Point2d>> xVung, List<Point2d> tenPhong, List<List<Point2d>> gom, List<string> ghi)
        {
            double m = n.M, e = 0.005 / m, tol = 0.002 / m;
            // cầu có cửa là ranh gian (khối cứng 5 / 7c; buồng thang sau cửa không nhập khu, review 14/12 CHẶN 3)
            Dictionary<List<Point2d>, KhoiRan> mong = n.Khoi.Where(k => k.Mong).ToDictionary(k => k.Vong[0], k => k);
            List<List<Point2d>> dai = n.Cau.Where(q => !CoCuaO(n, q)).Concat(mong.Keys).ToList();
            List<List<Point2d>> kq = vung.ToList(), khuMoi = new List<List<Point2d>>();
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f));
            // vùng hai bên dải: mỗi cạnh dài thử ở 10 / 50 / 90 % (như Dai8a); ba điểm khác vùng (lan can nửa giáp chiếu nghỉ, nửa hành lang) => null
            Func<List<Point2d>, List<Point2d>[]> benDai = s =>
            {
                Point2d[][] cd = CanhDaiDai(s);
                Point2d gs = new Point2d(s.Average(z => z.X), s.Average(z => z.Y));
                return cd.Select(cc =>
                {
                    List<Point2d> f1 = null;
                    foreach (double t in new[] { 0.5, 0.1, 0.9 })
                    {
                        Point2d g = cc[0] + (cc[1] - cc[0]) * t;
                        Vector2d ra = g - (gs + (cc[1] - cc[0]) * (t - 0.5));
                        if (ra.Length <= 0) return null;
                        List<Point2d> f = kq.FirstOrDefault(z => TrongDaGiac(z, g + ra.GetNormal() * e));
                        if (f == null || (f1 != null && !ReferenceEquals(f, f1))) return null;
                        f1 = f;
                    }
                    return f1;
                }).ToArray();
            };
            foreach (List<Point2d> o in xVung)
            {
                Point2d c = TamO(o);
                List<Point2d> f0 = kq.FirstOrDefault(f => TrongDaGiac(f, c));
                if (f0 == null) continue;
                if (khuMoi.Contains(f0)) { gom.Add(o); continue; } // ô X thứ hai trong khu vừa gom: không khoét ra
                List<Point2d> hopO = new List<Point2d> { new Point2d(o.Min(z => z.X), o.Min(z => z.Y)), new Point2d(o.Max(z => z.X), o.Min(z => z.Y)),
                    new Point2d(o.Max(z => z.X), o.Max(z => z.Y)), new Point2d(o.Min(z => z.X), o.Max(z => z.Y)) };
                Func<List<Point2d>, bool> trongKhu = f => NuaTrong(f, hopO);
                // gốc khu phải chính là ô: phòng có tên / hành lang chứa ô X nét đơn giữ phòng, KhoetOX khoét ô (người dùng 28/11; review 14/12 CHẶN 2)
                if (tenPhong.Any(p => TrongDaGiac(f0, p)) || LaHanhLangKhoi(n, f0) || !trongKhu(f0)) continue;
                List<List<Point2d>> nhom = new List<List<Point2d>> { f0 }, noi = new List<List<Point2d>>(), bien = new List<List<Point2d>>();
                // hai vùng ngăn bởi ô CÓ cửa là hai gian: không gom qua đoạn vách mỏng liền bên cạnh cửa (buồng thang vách 50–80 mm có cửa, review 15/12)
                List<List<Point2d>[]> benCua = n.Cau.Where(q => CoCuaO(n, q)).Select(benDai).Where(b => b[0] != null && b[1] != null).ToList();
                for (bool them = true; them; )
                {
                    them = false;
                    foreach (List<Point2d> s in dai)
                    {
                        if (noi.Contains(s)) continue;
                        List<Point2d>[] ben = benDai(s);
                        int i0 = nhom.Contains(ben[0]) ? 0 : nhom.Contains(ben[1]) ? 1 : -1;
                        List<Point2d> r = i0 < 0 ? null : ben[1 - i0];
                        if (r == null) continue;
                        if (!nhom.Contains(r))
                        {
                            // mặt có nét bậc là khu thang (chiếu nghỉ dải hẹp giống hành lang theo hình): chỉ chữ tên phòng / hành lang mới chặn
                            bool coBac = n.Bac.Any(q => TrongDaGiac(r, q[0] + (q[1] - q[0]) * 0.5));
                            bool coTen = tenPhong.Any(p => TrongDaGiac(r, p));
                            bool quaCua = benCua.Any(b => (ReferenceEquals(b[0], r) && nhom.Contains(b[1])) || (ReferenceEquals(b[1], r) && nhom.Contains(b[0])));
                            if (coTen || quaCua || (coBac ? n.Chu.Any(t => LaChuHanhLang(t.Value) && TrongDaGiac(r, t.Key)) : LaHanhLangKhoi(n, r) || !trongKhu(r)))
                            {
                                // lan can: cặp mỏng ở biên khu, bên kia không phải phòng có tên, không ngăn bằng cửa (vách giữa khu và phòng ngủ là tường)
                                if (!coTen && !quaCua && !bien.Contains(s)) bien.Add(s);
                                continue;
                            }
                            nhom.Add(r);
                            them = true;
                        }
                        noi.Add(s);
                    }
                }
                // cặp 2 nét mỏng ở biên khu (cả khi ô X đứng riêng): lan can, NhapDaiMo đưa về vùng nhỏ hơn (8a: không để hở)
                foreach (List<Point2d> s in bien) if (!noi.Contains(s) && mong.ContainsKey(s)) n.LanCan.Add(mong[s]);
                if (nhom.Count < 2) continue;
                // hợp dần: mảnh chưa chạm vùng đang hợp thì để vòng sau; dải nở 1 mm hai phía (bẫy 27: chỉ chạm cạnh thì Region ra 2 mặt), cắt theo đoạn
                // chung với hai vùng hai bên (cặp nét chạy vào tường bao: khu không lấn tường ở hai đầu)
                List<List<Point2d>> cho = nhom.Skip(1).Concat(noi.Select(s =>
                {
                    Point2d[][] cd = CanhDaiDai(s);
                    Vector2d dv = cd[0][1] - cd[0][0];
                    double[] t = DoanChung(cd[0], cd[1], e, benDai(s).Where(f => f != null));
                    if (dv.Length <= 0 || t == null) return s;
                    Vector2d w = cd[1][0] - cd[0][0];
                    w = w - dv * (w.DotProduct(dv) / dv.LengthSqrd);
                    if (w.Length <= 0) return s;
                    Vector2d v = w.GetNormal() * (0.001 / m);
                    Point2d pa = cd[0][0] + dv * t[0], pb = cd[0][0] + dv * t[1];
                    return new List<Point2d> { pa - v, pb - v, pb + w + v, pa + w + v };
                })).ToList();
                List<Point2d> h = f0;
                for (bool tien = true; tien && cho.Count > 0; )
                {
                    tien = false;
                    foreach (List<Point2d> p in cho.ToList())
                    {
                        List<List<Point2d>> u = BoolVung(h, p, BooleanOperationType.BoolUnite, tol, null);
                        if (u == null || u.Count != 1) continue;
                        h = u[0]; cho.Remove(p); tien = true;
                    }
                }
                if (cho.Count > 0) { ghi.Add("khu_x_hop_loi@" + Math.Round(c.X) + "," + Math.Round(c.Y)); continue; }
                h = BoThangHang(h, tol);
                kq = kq.Where(f => !nhom.Contains(f)).ToList();
                kq.Add(h);
                khuMoi.Add(h);
                gom.Add(o);
                ghi.Add(Math.Round(dt(h) * m * m, 2).ToString(CultureInfo.InvariantCulture) + "=" + string.Join("+", nhom.Select(f => Math.Round(dt(f) * m * m, 2).ToString(CultureInfo.InvariantCulture))) + "+" + noi.Count + "dai");
            }
            return kq;
        }

        /// Luật 8a (14/12): dải hẹp không phải tường (bóng đầu tường khi cắt hành lang) giữa vùng d và vùng K (trong ds) không để hở: về vùng NHỎ hơn
        /// (diện tích trước khi nhập, bằng nhau: SoTam). Trả 1 đã nhập vào d, 0 thuộc bên kia, -1 không áp (cạnh canhD không nằm trên biên d, không có
        /// vùng bên kia). cat: dải là cặp lan can (n.LanCan) => chỉ lấy đoạn dọc cạnh chung với biên d0, không lấn tường vuông góc ở hai đầu cặp nét.
        static int Dai8a(NenKhoi n, ref List<Point2d> d, List<Point2d> d0, List<Point2d> q, Point2d[] canhD, Point2d[] canhK, List<List<Point2d>> ds, bool cat = false)
        {
            double m = n.M, e = 0.005 / m;
            Vector2d dv = canhD[1] - canhD[0];
            if (dv.Length <= 0 || CachVong(d0, canhD[0] + dv * 0.1) > e || CachVong(d0, canhD[0] + dv * 0.9) > e) return -1; // biên gốc, như NhapDaiMo
            Point2d g = canhD[0] + dv * 0.5, g2 = canhK[0] + (canhK[1] - canhK[0]) * 0.5;
            Vector2d ra = g2 - g;
            if (ra.Length <= 0) return -1;
            Point2d pk = g2 + ra.GetNormal() * e;
            List<Point2d> K = ds.FirstOrDefault(z => !ReferenceEquals(z, d0) && TrongDaGiac(z, pk));
            if (K == null) return -1;
            // shortcut: luôn về vùng NHỎ hơn. Người dùng: "Hoàng Yến thì nhập về bên nhỏ hơn" (V4 4,2 m không chữ là hành lang với người dùng, máy không
            // nhận được), "Hoàng Anh 2 thì về hành lang" (hành lang nhỏ hơn khu X khi áp 8d). Có máy nhận hành lang tin được thì ưu tiên hành lang trước.
            double ad = Math.Abs(DienTichDaGiac(d0)), ak = Math.Abs(DienTichDaGiac(K));
            bool nhan = ad < ak - 1e-6 * ak || (Math.Abs(ad - ak) <= 1e-6 * ak && SoTam(d0, K) < 0);
            if (!nhan) return 0;
            // dải lấn 1 mm vào d: hai mặt chỉ chạm cạnh có thể lệch vài phần mm, Region hợp ra 2 mặt (Hoàng Yến V4)
            Vector2d vao = -ra.GetNormal() * (0.001 / m);
            List<Point2d> q2 = q.Select(z => CachDoan(canhD, z) <= e ? z + vao : z).ToList();
            if (cat)
            {
                // đoạn chung với cạnh d0 (ca B review: vách dài y 0..4000, vùng y 100..3900)
                double[] t = DoanChung(canhD, canhD, e, new[] { d0 });
                if (t == null) return -1;
                Vector2d w = canhK[0] - canhD[0];
                w = w - dv * (w.DotProduct(dv) / dv.LengthSqrd); // bề dày cặp nét, vuông góc canhD
                Point2d pa = canhD[0] + dv * t[0], pb = canhD[0] + dv * t[1];
                q2 = new List<Point2d> { pa + vao, pb + vao, pb + w, pa + w };
            }
            List<List<Point2d>> h = BoolVung(d, q2, BooleanOperationType.BoolUnite, 0.002 / m, null);
            if (h == null || h.Count != 1) return 0;
            d = h[0];
            return 1;
        }

        /// Đoạn [t0, t1] (tham số theo canhD, kẹp trong [0, 1]) mà cạnh của các vùng nằm trên đường thẳng canhD hoặc canhK (cạnh dài một dải 4 đỉnh).
        /// null: không vùng nào có cạnh trên hai đường đó. shortcut: lấy min / max, hai đoạn thẳng hàng rời nhau (cột chen giữa) thì phủ cả khúc giữa.
        static double[] DoanChung(Point2d[] canhD, Point2d[] canhK, double e, IEnumerable<List<Point2d>> vung)
        {
            Vector2d dv = canhD[1] - canhD[0];
            double L2 = dv.LengthSqrd, t0 = 1, t1 = 0;
            if (L2 <= 0) return null;
            Func<Point2d, Point2d, double> lech = (o, z) => Math.Abs(dv.X * (z.Y - o.Y) - dv.Y * (z.X - o.X)) / dv.Length;
            Func<Point2d, double> tz = z => (z - canhD[0]).DotProduct(dv) / L2;
            foreach (List<Point2d> f in vung)
                for (int i = 0; i < f.Count; i++)
                {
                    Point2d a = f[i], b = f[(i + 1) % f.Count];
                    if (!new[] { canhD[0], canhK[0] }.Any(o => lech(o, a) <= e && lech(o, b) <= e)) continue;
                    t0 = Math.Min(t0, Math.Min(tz(a), tz(b))); t1 = Math.Max(t1, Math.Max(tz(a), tz(b)));
                }
            t0 = Math.Max(t0, 0); t1 = Math.Min(t1, 1);
            return t1 - t0 > 0 ? new[] { t0, t1 } : null;
        }

        /// Luật 8b (14/12): hành lang d0 nhập HỐC qua ô q không cửa, mọi độ sâu: mặt bên kia không phải hành lang, không chữ, và mọi ô không cửa của nó
        /// chỉ mở ra chính d0 (Hoàng Yến 2 hốc trước cửa WC vào V16). Hốc có bậc thang (nét hay ô kín OBac: từ 0,7 m thì mọi hướng, 0,6–0,7 m thì phải song song miệng, vì ngăn tủ sâu tới 0,6 m vuông góc miệng), chỗ đã bỏ (n.KhongRai: WC, hốc rửa tay), lô gia có một phía ngoài nhà là lan can không phải hốc của hành lang (26/12). Trả số dải + mặt đã nhập (0: không phải hốc).
        static int Hoc8b(NenKhoi n, ref List<Point2d> d, List<Point2d> d0, List<Point2d> q, List<List<Point2d>> ds)
        {
            double m = n.M, e = 0.005 / m;
            Point2d[][] dai = { new[] { q[1], q[2] }, new[] { q[3], q[0] } };
            for (int k = 0; k < 2; k++)
            {
                Point2d g = dai[k][0] + (dai[k][1] - dai[k][0]) * 0.5, g2 = dai[1 - k][0] + (dai[1 - k][1] - dai[1 - k][0]) * 0.5;
                Vector2d ra = g2 - g;
                if (ra.Length <= 0 || CachVong(d0, g) > e) continue;
                string ld;
                Vector2d dMieng = dai[k][1] - dai[k][0];
                Func<Vector2d, bool> laBac = v => v.Length * m >= 0.7 || Math.Abs(v.DotProduct(dMieng)) >= 0.9 * v.Length * dMieng.Length; // thang có vế chạy dọc hành lang: bậc vuông góc miệng
                List<Point2d> hoc = VungKhoiTaiDiem(n, g2 + ra.GetNormal() * e, out ld);
                if (hoc == null || TrongDaGiac(d0, DiemTrongVong(hoc, 0.001 / m)) || Math.Abs(DienTichDaGiac(hoc)) >= Math.Abs(DienTichDaGiac(d0))
                    || (LaHanhLangKhoi(n, hoc) && (!LaHanhLangKhoi(n, d0) || CoNetTrongO(n, q))) // hành lang nối hành lang, miệng trống hẳn: một vùng (người dùng 22/12); d0 nhận theo HinhHanhLang (chữ L), miệng > 3 m: MiengHanhLang
                    || n.Chu.Any(c => TrongDaGiac(hoc, c.Key)) || n.KhongRai.Any(p => TrongDaGiac(hoc, p)) || n.Bac.Any(s => s[0].GetDistanceTo(s[1]) * m >= 0.6 && laBac(s[1] - s[0]) && TrongDaGiac(hoc, s[0] + (s[1] - s[0]) * 0.5))) return 0;
                // hốc mở TRỌN một phía: bề ngang hốc dọc miệng ≤ miệng (+10 %, 5 cm); khoảng rộng hơn miệng (sảnh vào ngoài nhà karaoke HA1 5,2 m, miệng 0,65 m) là khoảng khác
                Vector2d dm = dai[k][1] - dai[k][0];
                double lm = dm.Length;
                dm = dm / lm;
                if (hoc.Max(z => (z - g).DotProduct(dm)) - hoc.Min(z => (z - g).DotProduct(dm)) > 1.1 * lm + 0.05 / m) return 0;
                // rai_phong: mặt chỉ là một phần vùng khác lớn hơn (vùng gộp nhiều mặt; karaoke HA1 dải trái 47,52) thì không lấy
                Point2d ph = DiemTrongVong(hoc, 0.001 / m);
                double ah = Math.Abs(DienTichDaGiac(hoc));
                if (ds != null && ds.Any(z => !ReferenceEquals(z, d0) && Math.Abs(DienTichDaGiac(z)) > 1.2 * ah && TrongDaGiac(z, ph))) return 0;
                foreach (List<Point2d> q2 in n.Cau)
                {
                    if (CoCuaO(n, q2)) continue;
                    Point2d[][] dai2 = { new[] { q2[1], q2[2] }, new[] { q2[3], q2[0] } };
                    for (int k2 = 0; k2 < 2; k2++)
                    {
                        Point2d h1 = dai2[k2][0] + (dai2[k2][1] - dai2[k2][0]) * 0.5, h2 = dai2[1 - k2][0] + (dai2[1 - k2][1] - dai2[1 - k2][0]) * 0.5;
                        if ((h2 - h1).Length > 0 && CachVong(hoc, h1) <= e && !TrongDaGiac(d0, h2 + (h2 - h1).GetNormal() * e) && !n.GiengX.Any(x => TrongDaGiac(x, h2 + (h2 - h1).GetNormal() * (0.1 / m)))) return 0; // miệng khác không ra d0; cửa tầng thang máy thì không tính (29/12)
                    }
                }
                // hai điều kiện tốn giờ, xét sau cùng
                if (OBac(n, true).Any(k0 => laBac(k0.Vong[0].Select((p, i) => k0.Vong[0][(i + 1) % k0.Vong[0].Count] - p).OrderByDescending(v => v.Length).First()) && k0.Vong[0].Any(p => TrongDaGiac(hoc, p) || CachVong(hoc, p) <= e)) || new[] { ra.GetNormal(), dm, -dm }.Any(h0 => GiapLanCan(n, hoc, n.MatGoc, h0))) return 0;
                Vector2d vao = -ra.GetNormal() * (0.001 / m);
                // dải chỉ rộng bằng lòng nhánh: cầu của góc chữ L vẽ hở còn phủ hai ô góc nằm trong bề dày tường
                double[] tq = DoanChung(dai[k], dai[1 - k], e, new[] { hoc }) ?? new[] { 0.0, 1 };
                Vector2d vq = dai[k][1] - dai[k][0];
                Point2d q0 = dai[k][0] + vq * tq[0], q1 = dai[k][0] + vq * tq[1];
                List<List<Point2d>> h = BoolVung(d, new List<Point2d> { q0 + vao, q1 + vao, q1 + ra, q0 + ra }, BooleanOperationType.BoolUnite, 0.002 / m, null);
                if (h == null || h.Count != 1) return 0;
                List<List<Point2d>> h3 = BoolVung(h[0], hoc, BooleanOperationType.BoolUnite, 0.002 / m, null);
                if (h3 == null || h3.Count != 1) { d = h[0]; return 1; }
                d = h3[0];
                return 2;
            }
            return 0;
        }

        /// Phòng nhận mảnh nhỏ (luật 6): mặt kề mảnh qua ô mở không cửa, cùng gian, diện tích lớn nhất (bằng nhau: SoTam nhỏ hơn). Null: không có.
        static List<Point2d> ChuManh(NenKhoi n, List<Point2d> manh)
        {
            double e = 0.005 / n.M, at = -1;
            List<Point2d> tot = null;
            foreach (List<Point2d> q in n.Cau)
            {
                if (CauCoCua(n, q)) continue;
                Point2d[][] dai = { new[] { q[1], q[2] }, new[] { q[3], q[0] } };
                for (int k = 0; k < 2; k++)
                {
                    Point2d g = dai[k][0] + (dai[k][1] - dai[k][0]) * 0.5, g2 = dai[1 - k][0] + (dai[1 - k][1] - dai[1 - k][0]) * 0.5;
                    if (CachVong(manh, g) > e || (g2 - g).Length <= 0) continue;
                    string ld;
                    List<Point2d> f = VungKhoiTaiDiem(n, g2 + (g2 - g).GetNormal() * e, out ld);
                    if (f == null || !CungGian(n, manh, f)) break;
                    double a = Math.Abs(DienTichDaGiac(f));
                    if (tot == null || a > at + 1e-6 * a || (Math.Abs(a - at) <= 1e-6 * a && SoTam(f, tot) < 0)) { tot = f; at = a; }
                    break;
                }
            }
            return tot;
        }

        /// CoCuaO của một cầu trong n.Cau, đo một lần.
        static bool CauCoCua(NenKhoi n, List<Point2d> q)
        {
            bool co;
            if (!n.CuaO.TryGetValue(q, out co)) n.CuaO[q] = co = CoCuaO(n, q);
            return co;
        }

        /// Trên viền mặt o có cửa có cánh (không phải cửa sổ).
        static bool CuaCanhTren(NenKhoi n, List<Point2d> o)
        {
            return n.Cau.Any(q => CauCoCua(n, q) && !LaCuaSo(n, q) && Math.Min(CachVien(o, q[1] + (q[2] - q[1]) * 0.5), CachVien(o, q[3] + (q[0] - q[3]) * 0.5)) <= 0.05 / n.M);
        }

        /// Mặt o thông ra một chỗ lớn hơn nó (hay chỗ không dựng được mặt) qua ô mở rộng trên 1,5 m không cửa, không nét nào vẽ dọc ô (tường, kính): đầu hành lang, sảnh cạnh thang, không phải phòng riêng.
        /// Phòng ngủ thông ra lối vào nhỏ của chính nó thì vẫn là phòng. Chỉ xét khúc cầu nằm trên viền o: phần còn lại của cầu có khi trùng tay vịn thang, trông như cửa sổ (28/12, trường học).
        static bool ThongRong(NenKhoi n, List<Point2d> o)
        {
            double e = 0.005 / n.M;
            return n.Cau.Where((q, i) => n.CauDai[i] * n.M > KHE_VACH_M).Any(q =>
            {
                double[] t = DoanChung(new[] { q[1], q[2] }, new[] { q[0], q[3] }, e, new[] { o });
                if (t == null || (t[1] - t[0]) * q[1].GetDistanceTo(q[2]) * n.M <= KHE_VACH_M) return false;
                List<Point2d> mieng = MiengChung(n, q, o, o);
                if (CoCuaO(n, mieng) || SoNetDoc(n, mieng) > 0) return false;
                Point2d a = mieng[1] + (mieng[2] - mieng[1]) * 0.5, b = mieng[0] + (mieng[3] - mieng[0]) * 0.5;
                bool dao = CachVong(o, a) > e;
                List<Point2d> g = n.Mat.FirstOrDefault(f => CachVong(f, dao ? a : b) <= e && CachVong(f, dao ? b : a) > e); // giáp cả hai phía là dải của chính cầu
                return g == null || Math.Abs(DienTichDaGiac(g)) > Math.Abs(DienTichDaGiac(o));
            });
        }

        /// Ô mở (cầu q) có ký hiệu cửa: hộp cửa cách cầu ≤ 0,3 m và hình chiếu lên phương ô phủ ≥ 60 % chiều dài ô (cánh cửa đi hết bề rộng ô). Cánh cửa WC
        /// ở tường vuông góc ngay cạnh ô (Hoàng Yến, ô trống VIP 08 – tiền phòng) chỉ phủ một phần: không tính. Cửa 2 cánh vẽ 2 block: hợp các đoạn chiếu.
        /// tru: chỉ số HopCua không xét.
        static bool CoCuaO(NenKhoi n, List<Point2d> q, double phu = 0.6, HashSet<int> tru = null)
        {
            double m = n.M, e = 0.3 / m;
            Vector2d ab = q[2] - q[1];
            double L = ab.Length;
            if (L <= 0) return false;
            Vector2d u = ab / L, w = new Vector2d(-u.Y, u.X);
            double v0 = q.Min(z => (z - q[1]).DotProduct(w)), v1 = q.Max(z => (z - q[1]).DotProduct(w));
            List<double[]> chieu = new List<double[]>();
            for (int j = 0; j < n.HopCua.Count; j++)
            {
                if (tru != null && tru.Contains(j)) continue;
                double[] h = n.HopCua[j];
                Vector2d hc;
                // cửa ở tường vuông góc sát ô (đường cửa đóng lệch phương ô > 20°): không phải cửa của ô (bẫy 2; Hoàng Yến cửa D1 cạnh hốc trước WC)
                if (n.HuongCua.TryGetValue(j, out hc) && Math.Abs(hc.X * u.Y - hc.Y * u.X) > 0.34) continue;
                // hộp bao block cửa có khi to gấp đôi cửa thật (2,4 x 2,6 m, chung cư 27/12) nên chạm cả ô ở tường khác: mọi cánh đóng đều nằm ngoài hẳn khoảng ô, hoặc cách ô hơn một bề dài cánh + 0,3 m, thì không phải cửa của ô (đừng so với nửa bề dài cánh: khe 0,1–0,3 m sát khung cửa sẽ thành ô không cửa, vùng lấn vào khung)
                List<Point2d[]> dong;
                if (n.CuaDong.TryGetValue(j, out dong) && dong.All(d =>
                {
                    double a = (d[0] - q[1]).DotProduct(u), b = (d[1] - q[1]).DotProduct(u), c = (d[0] - q[1]).DotProduct(w);
                    return Math.Max(a, b) <= 0 || Math.Min(a, b) >= L || Math.Max(v0 - c, c - v1) > Math.Abs(b - a) + e;
                })) continue;
                Point2d[] g = { new Point2d(h[0], h[1]), new Point2d(h[2], h[1]), new Point2d(h[2], h[3]), new Point2d(h[0], h[3]) };
                double t0 = g.Min(z => (z - q[1]).DotProduct(u)), t1 = g.Max(z => (z - q[1]).DotProduct(u));
                double s0 = g.Min(z => (z - q[1]).DotProduct(w)), s1 = g.Max(z => (z - q[1]).DotProduct(w));
                if (s0 > v1 + e || s1 < v0 - e) continue;
                if (Math.Min(L, t1) > Math.Max(0, t0)) chieu.Add(new[] { Math.Max(0, t0), Math.Min(L, t1) });
            }
            double tong = 0, den = double.MinValue;
            foreach (double[] r in chieu.OrderBy(r => r[0]))
            {
                if (r[1] <= den) continue;
                tong += r[1] - Math.Max(r[0], den);
                den = r[1];
            }
            return tong >= phu * L - 0.001 / m || LaCuaSo(n, q);
        }

        /// Ô cửa sổ / vách kính (khối cứng 9 (a); luật 2 05/12, 8a(1) 07/12): cầu nối 2 đầu tường thẳng hàng có ≥ 3 vị trí nét liền song song phương ô (≤ 2°)
        /// nằm trong bề dày ô, mỗi vị trí phủ ≥ 30 % bề rộng ô (nhà phố cửa sổ trượt *U69: x 23716 / 23756 / 23776 / 23816). Cầu > 3 m (CauMo tắt vì có thể là
        /// lối đi) cũng xét: nhà phố T2 PM.01 vách kính trượt 3,15 m. Cửa sổ sát góc tường (một má là mặt tường vuông góc) cũng xét (24/12, nhà phố P.M02 nuốt ô X sau cửa sổ). mo: q là ô mở chưa bắc cầu (TachTru).
        static bool LaCuaSo(NenKhoi n, List<Point2d> q, bool mo = false)
        {
            bool kq;
            if (!n.CuaSo.TryGetValue(q, out kq)) n.CuaSo[q] = kq = (mo || n.Cau.Contains(q)) && SoNetDoc(n, q) >= 3;
            return kq;
        }

        /// Số vị trí nét liền chạy dọc ô q (song song ≤ 2°, nằm trong bề dày ô), mỗi vị trí phủ ≥ 30 % bề rộng ô: từ 3 là cửa sổ, vách kính; 0 là ô mở trống.
        static int SoNetDoc(NenKhoi n, List<Point2d> q)
        {
            Vector2d ab = q[2] - q[1];
            double L = ab.Length, m = n.M, e = 0.005 / m;
            List<double[]> vt = new List<double[]>(); // {v, t0, t1}
            if (L > 0 && n.Net.Count > 0)
            {
                Vector2d u = ab / L, w = new Vector2d(-u.Y, u.X);
                double v0 = q.Min(z => (z - q[1]).DotProduct(w)), v1 = q.Max(z => (z - q[1]).DotProduct(w));
                if (n.LuoiNet == null) n.LuoiNet = new LuoiDoan(n.Net, 1 / m);
                foreach (int i in n.LuoiNet.Tim(q.Min(z => z.X) - e, q.Min(z => z.Y) - e, q.Max(z => z.X) + e, q.Max(z => z.Y) + e))
                {
                    Point2d[] s = n.Net[i];
                    Vector2d d = s[1] - s[0];
                    double ls = d.Length;
                    if (ls <= 0 || Math.Abs(d.X * u.Y - d.Y * u.X) / ls > 0.035) continue;
                    double va = (s[0] - q[1]).DotProduct(w), vb = (s[1] - q[1]).DotProduct(w);
                    if (Math.Min(va, vb) < v0 - e || Math.Max(va, vb) > v1 + e) continue;
                    double ta = (s[0] - q[1]).DotProduct(u), tb = (s[1] - q[1]).DotProduct(u), t0 = Math.Max(0, Math.Min(ta, tb)), t1 = Math.Min(L, Math.Max(ta, tb));
                    if (t1 > t0) vt.Add(new[] { (va + vb) / 2, t0, t1 });
                }
            }
            return SoViTri(vt, L, e);
        }

        /// Số vị trí (cách nhau quá e) của các nét song song vt {v, t0, t1} mà nét ở vị trí đó phủ từ 30 % chiều dài L.
        static int SoViTri(List<double[]> vt, double L, double e)
        {
            int viTri = 0;
            vt.Sort((x, y) => x[0].CompareTo(y[0]));
            for (int a = 0; a < vt.Count; )
            {
                int b = a;
                while (b + 1 < vt.Count && vt[b + 1][0] - vt[b][0] <= e) b++;
                double tong = 0, den = double.MinValue;
                foreach (double[] r in vt.Skip(a).Take(b - a + 1).OrderBy(r => r[1]))
                {
                    if (r[2] <= den) continue;
                    tong += r[2] - Math.Max(r[1], den);
                    den = r[2];
                }
                if (tong >= 0.3 * L) viTri++;
                a = b + 1;
            }
            return viTri;
        }

        /// So trọng tâm (x rồi y): âm khi a đứng trước b.
        static int SoTam(List<Point2d> a, List<Point2d> b)
        {
            double ax = a.Average(z => z.X), bx = b.Average(z => z.X);
            if (Math.Abs(ax - bx) > 1e-6) return ax.CompareTo(bx);
            return a.Average(z => z.Y).CompareTo(b.Average(z => z.Y));
        }

        /// Hai mặt cùng một gian: không mặt nào là hành lang, không hai tên phòng khác nhau.
        static bool CungGian(NenKhoi n, List<Point2d> a, List<Point2d> b)
        {
            if (LaHanhLangKhoi(n, a) || LaHanhLangKhoi(n, b)) return false;
            List<string> ta = n.Chu.Where(c => TrongDaGiac(a, c.Key)).Select(c => c.Value).ToList(), tb = n.Chu.Where(c => TrongDaGiac(b, c.Key)).Select(c => c.Value).ToList();
            return !(ta.Count > 0 && tb.Count > 0 && !ta.Intersect(tb).Any());
        }

        /// Hành lang: chữ HÀNH LANG / HANH LANG / CORRIDOR / SẢNH / LOBBY trong mặt, hoặc hình dải hẹp (cạnh ngắn hộp bao ≤ 3 m, dài ≥ 3 lần, ≥ 6 m²).
        /// shortcut: hộp bao trục toạ độ; hành lang xiên, chữ L chỉ nhận theo chữ.
        static bool LaHanhLangKhoi(NenKhoi n, List<Point2d> v)
        {
            foreach (KeyValuePair<Point2d, string> c in n.Chu)
            {
                if (!TrongDaGiac(v, c.Key)) continue;
                if (LaChuHanhLang(c.Value)) return true;
            }
            double m = n.M, w = (v.Max(z => z.X) - v.Min(z => z.X)) * m, h = (v.Max(z => z.Y) - v.Min(z => z.Y)) * m;
            double a = Math.Min(w, h), b = Math.Max(w, h);
            return a <= 3 && b >= 3 * a && DienTichDaGiac(v) * m * m >= 6;
        }

        /// Số cầu > 6 m có cạnh dài nằm trên biên vùng d (cảnh báo khep_dai để soát).
        static int KhepDai(NenKhoi n, List<Point2d> d)
        {
            double e = 0.01 / n.M;
            int c = 0;
            for (int i = 0; i < n.Cau.Count; i++)
            {
                if (n.CauDai[i] * n.M <= KC_KHEP_DAI_M) continue;
                List<Point2d> q = n.Cau[i];
                Point2d g1 = q[1] + (q[2] - q[1]) * 0.5, g2 = q[3] + (q[0] - q[3]) * 0.5; // giữa hai cạnh dài
                if (CachVong(d, g1) <= e || CachVong(d, g2) <= e) c++;
            }
            return c;
        }

        static double CachVong(List<Point2d> v, Point2d q)
        {
            double t = double.MaxValue;
            for (int i = 0; i < v.Count; i++) t = Math.Min(t, CachDoan(new[] { v[i], v[(i + 1) % v.Count] }, q));
            return t;
        }

        // ---------- Đọc bản vẽ ----------

        static bool LopBoKhoi(NenKhoi n, string lop)
        {
            bool bo;
            if (n.LopBo.TryGetValue(lop, out bo)) return bo;
            // nội thất / thiết bị không bao phòng (luật 2, phong_vung.md khối cứng 8e: tủ bếp, tủ lạnh, máy giặt layer "NA_07. THIET BI" nhà phố thành tường);
            // Defpoints không in (như LOP_BO cách cũ): khung máy giặt / tủ lạnh nhà phố P.101 600 x 600 thành cột, khấc vùng 7,58 / 8,30
            string up = lop.ToUpperInvariant();
            bo = CaiDat.LopPlugin(lop) || LopNoiThat(lop) || up == "DEFPOINTS" || LopTatKhoi(n, lop);
            n.LopBo[lop] = bo;
            return bo;
        }

        /// Layer tắt hoặc đóng băng.
        static bool LopTatKhoi(NenKhoi n, string lop)
        {
            LayerTable lt = (LayerTable)n.Tr.GetObject(n.Db.LayerTableId, OpenMode.ForRead);
            if (!lt.Has(lop)) return false;
            LayerTableRecord r = (LayerTableRecord)n.Tr.GetObject(lt[lop], OpenMode.ForRead);
            return r.IsOff || r.IsFrozen;
        }

        /// Block trên layer TẮT (không đóng băng): AutoCAD vẫn hiện nét con ở layer khác, người đọc bản vẽ vẫn thấy cửa sổ. Chỉ ghi vào KinhTho, nhận vùng giữ như cũ.
        /// shortcut: chỉ xét chính block đó, không đọc block lồng bên trong; gặp mặt bằng gói trong block trên layer tắt thì cho DocKhoi đi tiếp vào
        static void KinhLopTat(NenKhoi n, BlockReference br, Matrix3d xf, string lop)
        {
            LayerTable lt = (LayerTable)n.Tr.GetObject(n.Db.LayerTableId, OpenMode.ForRead);
            if (br == null || br is Table || CaiDat.LopPlugin(lop) || !lt.Has(lop) || ((LayerTableRecord)n.Tr.GetObject(lt[lop], OpenMode.ForRead)).IsFrozen) return;
            List<Point2d> d = DaiCuaSo(n, br, xf);
            if (d != null && ((BlockTableRecord)n.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)).Cast<ObjectId>().Any(id => { string l = ((Entity)n.Tr.GetObject(id, OpenMode.ForRead)).Layer; return l != "0" && !LopTatKhoi(n, l); })) n.KinhTho.Add(d);
        }

        /// Layer tường theo tên (TUONG, WALL): trong block nội thất / thiết bị vẫn đọc (vách giếng thang máy nhà phố).
        static bool LopTuong(string lop)
        {
            string up = lop.ToUpperInvariant();
            return up.Contains("TUONG") || up.Contains("TƯỜNG") || up.Contains("WALL");
        }

        /// Layer nội thất / thiết bị theo tên (THIET BI, NOI THAT, FURN): nét không bao phòng, nhưng block đặt trên layer đó vẫn đọc nét con ở layer khác (DocKhoi).
        static bool LopNoiThat(string lop)
        {
            string up = lop.ToUpperInvariant();
            return up.Contains("THIET BI") || up.Contains("THIẾT BỊ") || up.Contains("NOI THAT") || up.Contains("NỘI THẤT") || up.Contains("FURN");
        }

        /// Nét có gạch (kiểu nét không phải Continuous): trục, nét khuất — không làm tường 2 nét.
        static bool NetDutKhoi(NenKhoi n, Entity e, string lop)
        {
            string lt = e.Linetype ?? "";
            if (lt.Equals("ByBlock", StringComparison.OrdinalIgnoreCase)) return false;
            if (lt.Equals("ByLayer", StringComparison.OrdinalIgnoreCase))
            {
                bool dut;
                if (n.LopDut.TryGetValue(lop, out dut)) return dut;
                dut = false;
                LayerTable lt0 = (LayerTable)n.Tr.GetObject(n.Db.LayerTableId, OpenMode.ForRead);
                if (lt0.Has(lop))
                {
                    LayerTableRecord r = (LayerTableRecord)n.Tr.GetObject(lt0[lop], OpenMode.ForRead);
                    LinetypeTableRecord l = n.Tr.GetObject(r.LinetypeObjectId, OpenMode.ForRead) as LinetypeTableRecord;
                    dut = l != null && !l.Name.Equals("Continuous", StringComparison.OrdinalIgnoreCase);
                }
                n.LopDut[lop] = dut;
                return dut;
            }
            return !lt.Equals("Continuous", StringComparison.OrdinalIgnoreCase);
        }

        static double[] HopWcs(Extents3d x, Matrix3d xf)
        {
            Point2d a = P2K(x.MinPoint, xf), b = P2K(x.MaxPoint, xf), c = P2K(new Point3d(x.MinPoint.X, x.MaxPoint.Y, 0), xf), d = P2K(new Point3d(x.MaxPoint.X, x.MinPoint.Y, 0), xf);
            Point2d[] q = { a, b, c, d };
            return new[] { q.Min(z => z.X), q.Min(z => z.Y), q.Max(z => z.X), q.Max(z => z.Y) };
        }

        static Point2d P2K(Point3d p, Matrix3d xf)
        {
            Point3d q = p.TransformBy(xf);
            return new Point2d(q.X, q.Y);
        }

        static void DocKhoi(NenKhoi n, BlockTableRecord btr, Matrix3d xf, string lopCha, int sau, bool trongNoiThat = false)
        {
            foreach (ObjectId id in btr)
            {
                if ((++demKiem & 511) == 0) KiemEsc();
                Entity e = n.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !e.Visible) continue;
                string lop = lopCha != null && e.Layer == "0" ? lopCha : e.Layer;
                // block trên layer nội thất / thiết bị (thang máy nhà phố layer "THIET BI"): chỉ lấy HATCH (tường, cột tô) và nét layer tường (tên có TUONG / WALL)
                // bên trong (cột góc giếng + vách giếng; thiếu thì đầu tường 2 nét x 18916 bắn cầu cắt ngang hành lang phải 8,96, giếng hở nuốt hành lang);
                // nét / polyline bàn ghế layer khác không đọc (trường học: đọc cả thì mỗi lớp mất ~8 m²); nét con layer 0 nhận layer block nên bỏ; layer tắt /
                // đóng băng thì bỏ cả block (khối cứng 9 (c))
                bool noiThat = false;
                if (LopBoKhoi(n, lop))
                {
                    if (!(e is BlockReference) || !LopNoiThat(lop) || LopTatKhoi(n, lop)) { KinhLopTat(n, e as BlockReference, xf, lop); continue; }
                    noiThat = true;
                }
                if (sau == 0 && n.Khung != null)
                {
                    Extents3d? hb = HopBao(e);
                    if (!hb.HasValue && !KhongHop(e)) continue;
                    Extents3d x = hb.GetValueOrDefault();
                    if (hb.HasValue && (x.MaxPoint.X < n.Khung[0] || x.MinPoint.X > n.Khung[2] || x.MaxPoint.Y < n.Khung[1] || x.MinPoint.Y > n.Khung[3]
                        || NgoaiKhungRai(x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y, KC_CAU_MAX_M / n.M))) { n.NgoaiKhung++; continue; }
                }
                else if (n.Khung != null)
                {
                    // Mốc A 18/12: cả bộ hồ sơ là MỘT block thì lọc cấp ngoài không bỏ được gì; lọc cả trong block (hộp WCS). Không có hộp: vẫn đọc như trước.
                    double[] x = null;
                    try { x = HopWcs(e.GeometricExtents, xf); } catch (System.Exception) { }
                    if (x != null && (x[2] < n.Khung[0] || x[0] > n.Khung[2] || x[3] < n.Khung[1] || x[1] > n.Khung[3]
                        || NgoaiKhungRai(x[0], x[1], x[2], x[3], KC_CAU_MAX_M / n.M))) { n.NgoaiKhung++; continue; }
                }
                BlockReference br = e as BlockReference;
                if (br != null)
                {
                    if (br is Table || sau >= 8) continue;
                    if (trongNoiThat || noiThat)
                    {
                        BlockTableRecord c2 = n.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                        if (c2 != null) DocKhoi(n, c2, xf * br.BlockTransform, lop, sau + 1, true);
                        continue;
                    }
                    int loai = LoaiBlockKhoi(n, br);
                    if (loai == 1)
                    {
                        n.BoCua++;
                        try { n.HopCua.Add(HopWcs(br.GeometricExtents, xf)); GomDuongCua(n, br, xf, n.HopCua.Count - 1); } catch (System.Exception) { }
                        continue;
                    }
                    GomChuThuoc(n, br, xf, lop);
                    List<Point2d> daiKinh = DaiCuaSo(n, br, xf);
                    if (daiKinh != null) n.Kinh.Add(daiKinh);
                    else if (loai == 2) { n.BoChuThich++; continue; } // cửa sổ có gắn thuộc tính (mã cửa) không phải chú thích: phải đọc nét kính bên trong
                    BlockTableRecord con = n.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                    int truoc = n.Khoi.Count, truocNet = n.Net.Count, truocHatch = n.HatchBo.Count;
                    if (con != null) DocKhoi(n, con, xf * br.BlockTransform, lop, sau + 1);
                    if (loai != 2) continue;
                    // thẻ phòng, bảng ký hiệu cũng có thuộc tính và ba nét song song, hay nằm đè tường, cột: nét của nó mà ghép tường được thì thành vách giữa phòng (28/12)
                    List<Point2d[]> the = n.Net.Skip(truocNet).ToList();
                    foreach (List<Point2d> v in n.Khoi.Skip(truoc).SelectMany(k => k.Vong)) the.AddRange(v.Select((z, i) => new[] { z, v[(i + 1) % v.Count] }));
                    n.NetThe.Add(new KeyValuePair<KhoiRan, List<Point2d[]>>(new KhoiRan(new List<List<Point2d>> { daiKinh }, 1, "kinh"), the));
                    n.Net.RemoveRange(truocNet, n.Net.Count - truocNet);
                    n.Khoi.RemoveRange(truoc, n.Khoi.Count - truoc);
                    n.HatchBo.RemoveRange(truocHatch, n.HatchBo.Count - truocHatch);
                    continue;
                }
                Hatch h = e as Hatch;
                if (h != null) { GomHatchKhoi(n, h, xf); continue; }
                if (trongNoiThat && !LopTuong(lop)) continue;
                Polyline pl = e as Polyline;
                if (pl != null && MayKhoanh(pl)) continue; // mây khoanh sửa đổi (NetHinh.cs); số đã bỏ in ở net_hinh (ThuNet đọc cùng nguồn)
                if (pl != null) { GomPlKhoi(n, pl, xf, NetDutKhoi(n, e, lop), LopTuong(lop)); continue; }
                Line ln = e as Line;
                if (ln != null) { (NetDutKhoi(n, e, lop) ? n.NetDut : n.Net).Add(new[] { P2K(ln.StartPoint, xf), P2K(ln.EndPoint, xf) }); continue; }
                if (e is Mline && LaLopTuong(lop)) using (DBObjectCollection net = new DBObjectCollection()) // như ThuNet (NhanVung.cs)
                {
                    try { e.Explode(net); (NetDutKhoi(n, e, lop) ? n.NetDut : n.Net).AddRange(net.OfType<Line>().Select(x => new[] { P2K(x.StartPoint, xf), P2K(x.EndPoint, xf) })); }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { }
                    finally { foreach (DBObject x in net) x.Dispose(); }
                    continue;
                }
                Arc a = e as Arc;
                if (a != null)
                {
                    // cung cánh cửa vẽ rời (thao tác "cua", bản vẽ nổ block): bằng chứng có cửa của cầu, trừ khi là một nét của tường cong (KhoiCong)
                    double goc = (a.EndAngle - a.StartAngle + 4 * Math.PI) % (2 * Math.PI) * 180 / Math.PI, r = a.Radius * n.M;
                    double[] hop = null;
                    if (goc >= 60 && goc <= 120 && r >= 0.4 && r <= 1.6) try { hop = HopWcs(a.GeometricExtents, xf); } catch (System.Exception) { }
                    ThemCung(n, a.Center, a.StartPoint, a.GetPointAtDist(a.Length / 2), a.EndPoint, xf, hop, NetDutKhoi(n, e, lop));
                    // cung gần như thẳng (dây cung lệch ≤ 10 mm): mặt đứng cong bán kính lớn, hai mặt tường không đồng tâm nên KhoiCong bỏ (trường học, 28/12) => ghép tường như nét thẳng
                    if (goc < 60 && r * (1 - Math.Cos(goc * Math.PI / 360)) <= 0.01) (NetDutKhoi(n, e, lop) ? n.NetDut : n.Net).Add(new[] { P2K(a.StartPoint, xf), P2K(a.EndPoint, xf) });
                    continue;
                }
                if (e is DBText || e is MText)
                {
                    string t = e is DBText ? ((DBText)e).TextString : ((MText)e).Text;
                    if (string.IsNullOrWhiteSpace(t) || t.Trim().Length < 2 || !t.Any(char.IsLetter)) continue;
                    Point3d q = e is DBText ? ((DBText)e).Position : ((MText)e).Location;
                    Point3d chen = q;
                    try { List<Point2d> hc = HopChu(e); Point2d c = TamO(hc), p = DiemChen(e, hc); q = new Point3d(c.X, c.Y, 0); chen = new Point3d(p.X, p.Y, 0); } catch (System.Exception) { } // chữ không có hộp bao: điểm chèn
                    n.ChuChen.Add(P2K(chen, xf));
                    n.Chu.Add(new KeyValuePair<Point2d, string>(P2K(q, xf), t.Trim().ToUpperInvariant()));
                }
            }
        }

        /// Thuộc tính hiện hình của block br (không phải block cửa, thiết bị, nội thất) mà là tên phòng thì ghi vào n.ChuThuoc (chữ hoa bỏ dấu), ở tâm chữ. Mã liền một cụm có số, gạch (FCU-02, SPR_DAU_UP) và
        /// mã ngắn kèm số (MCB 20A, BC 01) là thẻ cửa, trục, thiết bị, không phải tên phòng.
        static void GomChuThuoc(NenKhoi n, BlockReference br, Matrix3d xf, string lop)
        {
            foreach (ObjectId id in br.AttributeCollection)
            {
                AttributeReference a = n.Tr.GetObject(id, OpenMode.ForRead) as AttributeReference;
                if (a == null || a.Invisible || !a.Visible || LopBoKhoi(n, a.Layer == "0" ? lop : a.Layer)) continue;
                string t = BoDau(BoVni(a.TextString)).Trim().ToUpperInvariant();
                if (!LaChuHanhLang(t) && !RX.Regex.IsMatch(t, @"^P\s*\.\s*[^\s.]") && (!LaTenKhoang(t) || RX.Regex.IsMatch(t, @"^\S*[\d_-]\S*$|^(?!KH[OU])\p{L}{1,4}\W*\d"))) continue;
                Point2d c = new Point2d(a.Position.X, a.Position.Y);
                try { c = TamO(HopChu(a)); } catch (System.Exception) { } // không có hộp bao: điểm chèn
                n.ChuThuoc.Add(new KeyValuePair<Point2d, string>(P2K(new Point3d(c.X, c.Y, 0), xf), t));
            }
        }

        /// Dải kính của block vẽ cửa sổ, vách kính, cửa lùa (4 đỉnh, hệ bản vẽ; null: không phải): nét thẳng của cả block nằm gọn trong một dải dày 0,02–0,35 m, dài từ 0,4 m, có từ 3 vị trí nét
        /// song song như LaCuaSo. RanhKinh lấy làm ranh khi hai bên ô không có đầu tường để DungCau bắc cầu (chung cư 28/12: ô cửa sổ nằm giữa một cột và mặt hông trụ, cả căn hộ hở).
        static List<Point2d> DaiCuaSo(NenKhoi n, BlockReference br, Matrix3d xf)
        {
            Matrix3d t = xf * br.BlockTransform;
            double sx = Vector3d.XAxis.TransformBy(t).Length, sy = Vector3d.YAxis.TransformBy(t).Length;
            if (sx <= 0 || sy <= 0) return null;
            Tuple<ObjectId, double, double> khoa = Tuple.Create(br.BlockTableRecord, Math.Round(sx, 6), Math.Round(sy, 6)); // block động: mỗi cỡ một định nghĩa; block 1 x 1 phóng hai chiều khác nhau: mỗi tỉ lệ một kết quả
            List<Point2d> dai;
            if (!n.DaiBlock.TryGetValue(khoa, out dai)) n.DaiBlock[khoa] = dai = DaiCuaSo(n, br.BlockTableRecord, sx, sy);
            return dai == null ? null : dai.Select(q => P2K(new Point3d(q.X / sx, q.Y / sy, 0), t)).ToList();
        }

        static List<Point2d> DaiCuaSo(NenKhoi n, ObjectId bid, double sx, double sy)
        {
            BlockTableRecord b = n.Tr.GetObject(bid, OpenMode.ForRead) as BlockTableRecord;
            if (b == null) return null;
            List<Point2d[]> net = new List<Point2d[]>();
            List<Point3d> chu = new List<Point3d>();
            Action<Point3d, Point3d> them = (p, q) => net.Add(new[] { new Point2d(p.X * sx, p.Y * sy), new Point2d(q.X * sx, q.Y * sy) });
            foreach (ObjectId id in b)
            {
                Entity e = n.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                AttributeDefinition ad = e as AttributeDefinition;
                if (ad != null && !ad.Invisible) chu.Add(ad.Justify == AttachmentPoint.BaseLeft ? ad.Position : ad.AlignmentPoint);
                if (e == null || !e.Visible || ad != null || e is Hatch || e is Wipeout) continue;
                Line ln = e as Line;
                Polyline pl = e as Polyline;
                if (ln != null) them(ln.StartPoint, ln.EndPoint);
                else if (pl != null && !pl.HasBulges) for (int i = 0; i < pl.NumberOfVertices - (pl.Closed ? 0 : 1); i++) them(pl.GetPoint3dAt(i), pl.GetPoint3dAt((i + 1) % pl.NumberOfVertices));
                else return null;
                if (net.Count > 500) return null; // mặt bằng gói thành block, không phải một ô cửa
            }
            if (net.Count < 3) return null;
            double m = n.M;
            Point2d[] d = net.OrderByDescending(s => Math.Round(s[0].GetDistanceTo(s[1]) * m * 1000)).First();
            if (d[0].GetDistanceTo(d[1]) * m < 0.3) return null;
            Vector2d u = (d[1] - d[0]).GetNormal(), v = new Vector2d(-u.Y, u.X);
            Func<Vector2d, double[]> bien = h => new[] { net.Min(s => s.Min(q => (q - d[0]).DotProduct(h))), net.Max(s => s.Max(q => (q - d[0]).DotProduct(h))) };
            double[] a = bien(u), c = bien(v);
            double L = a[1] - a[0];
            if (L * m < 0.4 || (c[1] - c[0]) * m < 0.02 || (c[1] - c[0]) * m > KC_DAY_MAX_M) return null;
            // chữ thuộc tính nằm trong khung là thẻ phòng, bảng ký hiệu; mã cửa thì ghi cạnh ô cửa hoặc để ẩn
            if (chu.Select(q => new Point2d(q.X * sx, q.Y * sy) - d[0]).Any(q => q.DotProduct(u) >= a[0] - 0.001 / m && q.DotProduct(u) <= a[1] + 0.001 / m && q.DotProduct(v) >= c[0] - 0.001 / m && q.DotProduct(v) <= c[1] + 0.001 / m)) return null;
            List<double[]> vt = net.Select(s => new[] { (s[0] - d[0]).DotProduct(u) - a[0], (s[1] - d[0]).DotProduct(u) - a[0], (s[0] - d[0]).DotProduct(v), (s[1] - d[0]).DotProduct(v) })
                .Where(z => Math.Abs(z[2] - z[3]) <= 0.035 * Math.Abs(z[0] - z[1])).Select(z => new[] { (z[2] + z[3]) / 2, Math.Min(z[0], z[1]), Math.Max(z[0], z[1]) }).ToList();
            return SoViTri(vt, L, 0.005 / m) < 3 ? null : new[] { new[] { a[0], c[0] }, new[] { a[1], c[0] }, new[] { a[1], c[1] }, new[] { a[0], c[1] } }.Select(z => d[0] + u * z[0] + v * z[1]).ToList();
        }

        /// 0 đọc tiếp vào trong; 1 block cửa (cỡ ≤ 3,5 m, có cung cánh 60–120° — ARC, ELLIPSE hoặc cung polyline — bán kính 0,4–1,6 m); 2 block chú thích (cỡ ≤ 2 m, có chữ / thuộc tính, không cung cánh).
        static int LoaiBlockKhoi(NenKhoi n, BlockReference br)
        {
            int loai;
            ObjectId bid = br.BlockTableRecord;
            if (n.LoaiBlock.TryGetValue(bid, out loai)) return loai;
            loai = 0;
            double co;
            try
            {
                Extents3d x = br.GeometricExtents;
                co = Math.Max(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y) * n.M;
            }
            catch (System.Exception) { co = double.MaxValue; }
            if (co <= 3.5)
            {
                bool cung = false, chu = false;
                QuetBlockKhoi(n, bid, Math.Abs(br.ScaleFactors.X), 0, ref cung, ref chu);
                if (cung) loai = 1;
                else if (chu && co <= 2) loai = 2;
            }
            n.LoaiBlock[bid] = loai;
            if (n.Go != null)
            {
                BlockTableRecord b0 = (BlockTableRecord)n.Tr.GetObject(bid, OpenMode.ForRead);
                n.Go.Add("block " + br.Name + " co=" + Math.Round(co, 2) + " loai=" + loai + " tl=" + Math.Round(br.ScaleFactors.X, 3) + " : "
                    + string.Join(",", b0.Cast<ObjectId>().Select(x => x.ObjectClass.DxfName).GroupBy(x => x).Select(gr => gr.Key + "x" + gr.Count())));
            }
            return loai;
        }

        static void QuetBlockKhoi(NenKhoi n, ObjectId bid, double tl, int sau, ref bool cung, ref bool chu)
        {
            BlockTableRecord b = n.Tr.GetObject(bid, OpenMode.ForRead) as BlockTableRecord;
            if (b == null) return;
            foreach (ObjectId id in b)
            {
                DBObject o = n.Tr.GetObject(id, OpenMode.ForRead);
                Arc a = o as Arc;
                if (a != null)
                {
                    double goc = (a.EndAngle - a.StartAngle + 4 * Math.PI) % (2 * Math.PI) * 180 / Math.PI, r = a.Radius * tl * n.M;
                    if (goc >= 60 && goc <= 120 && r >= 0.4 && r <= 1.6) cung = true;
                }
                else if (o is Ellipse)
                {
                    // cánh cửa vẽ cung ellipse (block cửa file mẫu 12/12, tỉ lệ -1)
                    Ellipse el = (Ellipse)o;
                    double goc = (el.EndAngle - el.StartAngle + 4 * Math.PI) % (2 * Math.PI) * 180 / Math.PI, r = el.MajorRadius * tl * n.M;
                    if (goc >= 60 && goc <= 120 && r >= 0.4 && r <= 1.6) cung = true;
                }
                else if (o is Polyline)
                {
                    Polyline pl = (Polyline)o;
                    for (int i = 0; i < pl.NumberOfVertices - (pl.Closed ? 0 : 1) && !cung; i++)
                    {
                        if (pl.GetSegmentType(i) != SegmentType.Arc) continue;
                        CircularArc2d c = pl.GetArcSegment2dAt(i);
                        double goc = Math.Abs(c.EndAngle - c.StartAngle) * 180 / Math.PI, r = c.Radius * tl * n.M;
                        if (goc >= 60 && goc <= 120 && r >= 0.4 && r <= 1.6) cung = true;
                    }
                }
                else if (o is DBText || o is MText || o is AttributeDefinition) chu = true;
                else if (o is BlockReference && sau < 2)
                {
                    BlockReference br = (BlockReference)o;
                    QuetBlockKhoi(n, br.BlockTableRecord, tl * Math.Abs(br.ScaleFactors.X), sau + 1, ref cung, ref chu);
                }
            }
        }

        /// Đường cửa đóng của block cửa: cung cánh (60–120°, 0,4–1,6 m) tâm H = bản lề; đầu cung có nét cánh (dài ≥ 1/2 bán kính, nằm dọc H→đầu đó) là
        /// cánh MỞ, đầu kia là chỗ cánh ĐÓNG => đường cửa H→đầu đóng qua bản lề (mặt cánh đóng phía cánh mở: nhà phố *U49 người dùng cắt ở y 10942, khung
        /// 100 mm sau bản lề thuộc phía kia), thêm đường thứ hai ở mặt khung / ngưỡng phía không mở (luật 9(d): Hoàng Yến cửa WC Dw mở vào WC, hốc dừng ở
        /// mặt ngưỡng y 263982 / 261339, không ở bản lề 264075). Không rõ cánh mở (không nét cánh, hoặc nét dọc
        /// cả hai phía, kể cả cánh ở trạng thái ẩn của block động: QuetCua bỏ) thì bỏ. shortcut: cung cánh rời ngoài block chưa xét.
        static void GomDuongCua(NenKhoi n, BlockReference br, Matrix3d xf, int iHop)
        {
            List<Point2d[]> net = new List<Point2d[]>(), cung = new List<Point2d[]>();
            QuetCua(n, br.BlockTableRecord, xf * br.BlockTransform, 0, net, cung);
            double m = n.M;
            foreach (Point2d[] c in cung)
            {
                Point2d H = c[0];
                Vector2d v1 = c[1] - H, v2 = c[2] - H;
                double r = Math.Max(v1.Length, v2.Length);
                if (r * m < 0.4 || r * m > 1.6 || Math.Abs(v1.Length - v2.Length) > 0.15 * r) continue;
                double goc = v1.GetAngleTo(v2) * 180 / Math.PI;
                if (goc < 60 || goc > 120) continue;
                Func<Point2d, Point2d[][]> canh = P => net.Where(s => s[0].GetDistanceTo(s[1]) >= 0.5 * r && CachDoan(new[] { H, P }, s[0]) <= 0.12 * r && CachDoan(new[] { H, P }, s[1]) <= 0.12 * r).ToArray();
                Point2d[][] c1 = canh(c[1]), c2 = canh(c[2]);
                // một nét ở vị trí đóng là ngưỡng cửa, cánh vẽ từ 2 nét cách nhau ≤ 60 mm (24/12); rộng hơn là hai nét ngưỡng ở hai mặt tường: không rõ, bỏ
                Func<Point2d[][], bool> laCanh = s => s.Length > 1 && s.All(z => Math.Abs((z[0] - s[0][0]).DotProduct((s[0][1] - s[0][0]).GetPerpendicularVector().GetNormal())) * m <= 0.06);
                if (c1.Length == 1 && laCanh(c2)) c1 = c2.Take(0).ToArray(); else if (c2.Length == 1 && laCanh(c1)) c2 = c1.Take(0).ToArray();
                Point2d[] la1 = c1.FirstOrDefault(), la2 = c2.FirstOrDefault(), la = la1 ?? la2;
                if ((la1 == null) == (la2 == null)) continue;
                Point2d mo = la1 != null ? c[1] : c[2], dong = la1 != null ? c[2] : c[1];
                // phương theo nét cánh (cung ellipse trong block méo / không đủ 90° làm H→đầu đóng xiên vài cm: Hoàng Yến)
                Vector2d l = (la[1] - la[0]).GetNormal();
                if (l.DotProduct(mo - H) < 0) l = -l;
                Vector2d u = new Vector2d(-l.Y, l.X);
                if (u.DotProduct(dong - H) < 0) u = -u;
                double w = (dong - H).DotProduct(u);
                n.DuongCua.Add(new[] { H, H + u * w });
                n.HuongCua[iHop] = u;
                if (!n.CuaDong.ContainsKey(iHop)) n.CuaDong[iHop] = new List<Point2d[]>();
                n.CuaDong[iHop].Add(new[] { H, H + u * w });
                // luật 9(d) 16/12: khung / ngưỡng không thuộc vùng nào: phía không mở dừng ở mặt khung xa nhất (phần block lùi sau đường bản lề
                // 20–250 mm trong bề rộng cánh; Hoàng Yến cửa WC Dw ngưỡng 90 mm: hốc dừng ở 263982 như khung Train, không lấn ngưỡng)
                double lui = 0;
                foreach (Point2d p in net.SelectMany(s => s).Concat(cung.SelectMany(a => new[] { a[1], a[2] })))
                {
                    double t = (p - H).DotProduct(u);
                    if (t >= -0.1 / m && t <= w + 0.1 / m) lui = Math.Max(lui, (H - p).DotProduct(l));
                }
                if (lui * m >= 0.02 && lui * m <= 0.25) n.DuongCua.Add(new[] { H - l * lui, H - l * lui + u * w });
            }
        }

        static void QuetCua(NenKhoi n, ObjectId bid, Matrix3d t, int sau, List<Point2d[]> net, List<Point2d[]> cung)
        {
            BlockTableRecord b = n.Tr.GetObject(bid, OpenMode.ForRead) as BlockTableRecord;
            if (b == null) return;
            foreach (ObjectId id in b)
            {
                DBObject o = n.Tr.GetObject(id, OpenMode.ForRead);
                // block động: cánh ở các góc mở khác (trạng thái ẩn) cũng nằm trong định nghĩa => cánh "dọc cả hai đầu cung", mất đường cửa (nhà phố 13/13 cửa)
                if (o is Entity && !((Entity)o).Visible) continue;
                if (o is Arc || o is Ellipse)
                {
                    Curve cv = (Curve)o;
                    cung.Add(new[] { P2K(o is Arc ? ((Arc)o).Center : ((Ellipse)o).Center, t), P2K(cv.StartPoint, t), P2K(cv.EndPoint, t) });
                }
                else if (o is Line) net.Add(new[] { P2K(((Line)o).StartPoint, t), P2K(((Line)o).EndPoint, t) });
                else if (o is Polyline)
                {
                    Polyline pl = (Polyline)o;
                    for (int i = 0; i < pl.NumberOfVertices - (pl.Closed ? 0 : 1); i++)
                    {
                        if (pl.GetSegmentType(i) == SegmentType.Arc) { CircularArc3d a = pl.GetArcSegmentAt(i); cung.Add(new[] { P2K(a.Center, t), P2K(a.StartPoint, t), P2K(a.EndPoint, t) }); }
                        else if (pl.GetSegmentType(i) == SegmentType.Line) { LineSegment3d s = pl.GetLineSegmentAt(i); net.Add(new[] { P2K(s.StartPoint, t), P2K(s.EndPoint, t) }); }
                    }
                }
                else if (o is BlockReference && sau < 2) QuetCua(n, ((BlockReference)o).BlockTableRecord, t * ((BlockReference)o).BlockTransform, sau + 1, net, cung);
            }
        }

        /// Ranh cửa không má (phong_vung.md khối cứng 8e: "cửa đi giữa 2 khoảng là ranh dù không có má tường"): đường cửa không nằm trong / sát (≤ 0,1 m)
        /// cầu hay khối (cửa trong ô tường đã có cầu khép) thì kéo hai đầu theo phương cửa tới cạnh khối / cầu trong 0,45 m => đoạn ranh. Không chạm đủ
        /// hai đầu (cửa giữa sảnh, vách kính không nhận) thì bỏ.
        static List<Point2d[]> DoanCua(NenKhoi n)
        {
            double m = n.M, eps = 0.0005 / m, xa = 0.45 / m, dl = 0.005 / m;
            List<Point2d[]> kq = new List<Point2d[]>();
            if (n.DuongCua.Count == 0) return kq;
            List<Point2d[]> canh = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(canh, v);
            foreach (List<Point2d> c in n.Cau) ThemCanh(canh, c);
            if (canh.Count == 0) return kq;
            LuoiDoan l = new LuoiDoan(canh, 1 / m);
            Func<Point2d, bool> dac = p => n.Khoi.Any(k => k.Chua(p)) || n.Cau.Any(c => TrongDaGiac(c, p));
            // cửa 2 cánh: mỗi cánh một đường nửa ô gặp nhau ở giữa => nối thành một đường (karaoke SV: hành lang – sảnh trái, mỗi nửa không chạm tường)
            List<Point2d[]> dc = n.DuongCua.Select(s => new[] { s[0], s[1] }).ToList();
            for (bool gop = true; gop; )
            {
                gop = false;
                for (int i = 0; i < dc.Count && !gop; i++)
                    for (int j = i + 1; j < dc.Count && !gop; j++)
                    {
                        // hai đầu gần nhau xét trước: loại gần hết các cặp bằng bốn phép đo
                        if (Math.Min(Math.Min(dc[i][0].GetDistanceTo(dc[j][0]), dc[i][0].GetDistanceTo(dc[j][1])), Math.Min(dc[i][1].GetDistanceTo(dc[j][0]), dc[i][1].GetDistanceTo(dc[j][1]))) > 0.02 / m) continue;
                        Vector2d ui = (dc[i][1] - dc[i][0]).GetNormal(), uj = (dc[j][1] - dc[j][0]).GetNormal(), wi = new Vector2d(-ui.Y, ui.X);
                        Point2d[] c4 = { dc[i][0], dc[i][1], dc[j][0], dc[j][1] };
                        if (Math.Abs(ui.X * uj.Y - ui.Y * uj.X) > 0.035 || c4.Any(p => Math.Abs((p - dc[i][0]).DotProduct(wi)) > 0.01 / m)) continue;
                        Point2d[] xep = c4.OrderBy(p => (p - dc[i][0]).DotProduct(ui)).ToArray();
                        dc[i] = new[] { xep[0], xep[3] };
                        dc.RemoveAt(j);
                        gop = true;
                    }
            }
            foreach (Point2d[] s0 in dc)
            {
                Point2d[] s = s0;
                Vector2d ab = s[1] - s[0];
                double L = ab.Length;
                if (L * m < 0.3) continue;
                Vector2d u = ab / L, w = new Vector2d(-u.Y, u.X);
                Point2d g = s[0] + ab * 0.5;
                if (new[] { 0, 0.03, -0.03, 0.1, -0.1 }.Any(d => dac(g + w * (d / m)))) continue;
                double? ta = null, tb = null;
                foreach (double lech in new[] { 0, dl, -dl }) // mặt cột, đầu tường lệch đường cửa 1–2 mm: tia trượt sát qua, thử lại lệch 5 mm mỗi bên
                {
                    s = new[] { s0[0] + w * lech, s0[1] + w * lech };
                    ta = Tia(canh, l, null, s[0] + u * dl, -u, xa, eps); tb = Tia(canh, l, null, s[1] - u * dl, u, xa, eps);
                    if (ta.HasValue && tb.HasValue) break;
                }
                if (!ta.HasValue || !tb.HasValue) continue;
                Point2d ma = s[0] - u * (ta.Value + dl), mb = s[1] + u * (tb.Value + dl); // trong hai má
                // cửa lắp ở mặt trước hộp cạnh cửa: từ đường cửa lùi vào ≤ HOP_SAU_M gặp cầu của ô tường, hai bên suốt là khối: ô cửa ở đó dày thêm, một ranh ở cầu là đủ (dò lệch 7 mm: không rơi đúng mép vật vẽ số chẵn)
                if (new[] { w, -w }.Any(h => Enumerable.Range(0, (int)Math.Round(HOP_SAU_M / 0.02)).Select(i => h * ((0.02 * i + 0.007) / m))
                    .TakeWhile(d => n.Khoi.Any(k => k.Chua(ma + d)) && n.Khoi.Any(k => k.Chua(mb + d))).Any(d => n.Cau.Any(c => TrongDaGiac(c, g + d))))) continue;
                kq.Add(new[] { s[0] - u * (ta.Value - dl), s[1] + u * (tb.Value - dl) });
            }
            return kq;
        }

        static void GomHatchKhoi(NenKhoi n, Hatch h, Matrix3d xf)
        {
            Matrix3d t = xf * Matrix3d.Displacement(h.Normal * h.Elevation) * Matrix3d.PlaneToWorld(h.Normal);
            List<List<Point2d>> vong = VongHatch(h).Select(v => GonVong(v.Select(q => P2K(new Point3d(q.X, q.Y, 0), t)).ToList(), 0.0005 / n.M)).Where(v => v.Count >= 3).ToList();
            bool dac = h.IsGradient || (h.PatternType == HatchPatternType.PreDefined && string.Equals(h.PatternName, "SOLID", StringComparison.OrdinalIgnoreCase));
            foreach (KeyValuePair<List<List<Point2d>>, double> nh in GopDaoCham(PhanDao(vong, n.M), n.M))
            {
                List<List<Point2d>> dao = nh.Value > 0 ? HopVongCham(nh.Key, 0.0005 / n.M) : nh.Key;
                if (dao.Count == 0) continue;
                int loai = LoaiDao(dao, n.M, dac);
                if (loai > 0) n.Khoi.Add(new KhoiRan(dao, loai, "hatch")); else n.HatchBo.Add(dao);
                if (loai == 0 && n.Go != null) n.Go.Add(h.Handle + " " + h.PatternName + " " + dao.Count + ": " + string.Join(" ", dao[0].Take(30).Select(q => Math.Round(q.X, 1) + "," + Math.Round(q.Y, 1))));
            }
            if (n.Go != null && vong.Count == 0) n.Go.Add(h.Handle + " " + h.PatternName + " khong vong, so vong " + h.NumberOfLoops);
        }

        static void GomPlKhoi(NenKhoi n, Polyline pl, Matrix3d xf, bool dut, bool tuong)
        {
            List<Point2d> d = new List<Point2d>();
            List<CircularArc3d> cung = new List<CircularArc3d>();
            int nv = pl.NumberOfVertices;
            for (int i = 0; i < nv; i++)
            {
                d.Add(P2K(pl.GetPoint3dAt(i), xf));
                if (i == nv - 1 && !pl.Closed) break;
                if (pl.GetSegmentType(i) == SegmentType.Arc)
                {
                    CircularArc3d c = pl.GetArcSegmentAt(i);
                    cung.Add(c);
                    for (int k = 1; k < 8; k++) d.Add(P2K(c.EvaluatePoint(c.GetParameterOf(c.StartPoint) + (c.GetParameterOf(c.EndPoint) - c.GetParameterOf(c.StartPoint)) * k / 8), xf));
                }
            }
            bool kin = pl.Closed || (d.Count >= 3 && d[0].GetDistanceTo(d[d.Count - 1]) <= 0.002 / n.M);
            if (kin && !pl.Closed) d.RemoveAt(d.Count - 1);
            double[] hop = !kin && !tuong && CungCanh(d, n.M) ? new[] { d.Min(q => q.X), d.Min(q => q.Y), d.Max(q => q.X), d.Max(q => q.Y) } : null;
            if (!kin) foreach (CircularArc3d c in cung) ThemCung(n, c.Center, c.StartPoint, c.EvaluatePoint((c.GetParameterOf(c.StartPoint) + c.GetParameterOf(c.EndPoint)) / 2), c.EndPoint, xf, hop, dut);
            if (hop != null) { if (cung.Count == 0) n.HopCua.Add(hop); return; } // như ARC rời: dây cung không phải nét
            if (!kin && DuongCatThang(d, n.M)) n.CatThang.Add(d.ToArray()); // ký hiệu cắt thang (luật 8(h)); vẫn vào nét, ThangMatCat bỏ khi áp
            if (kin && d.Count >= 3)
            {
                d = GonVong(d, 0.0005 / n.M);
                List<List<Point2d>> dao = new List<List<Point2d>> { d };
                int loai = LoaiDao(dao, n.M, true);
                if (loai == 2 || (loai == 1 && ChuVi(d) * n.M / 2 >= 1)) { n.Khoi.Add(new KhoiRan(dao, loai, "pl")); return; }
            }
            List<Point2d[]> ra = dut ? n.NetDut : n.Net; // nét đứt không làm tường, chỉ là dấu hiệu mép sàn tầng trên (8(i))
            for (int i = 0; i + 1 < d.Count; i++) ra.Add(new[] { d[i], d[i + 1] });
            if (kin && d.Count >= 3) ra.Add(new[] { d[d.Count - 1], d[0] });
        }

        /// Polyline HỞ d (đoạn cung đã chia 8 dây) là cung cánh cửa rời, như ARC rời ở DocKhoi: mọi đỉnh trên MỘT cung 60–120°, bán kính 0,4–1,6 m, được kèm một đoạn
        /// thẳng ở đầu hoặc cuối (cánh vẽ liền cung, dài tới 1,2 bán kính; dài hơn là vách). Cung vẽ bằng chuỗi dây (từ 4 dây) cũng nhận. Nhiều đoạn hơn là quầy (lễ tân Hoàng Gia, Karaoke SV), tường bo.
        static bool CungCanh(List<Point2d> d, double m)
        {
            foreach (List<Point2d> c in new[] { d, d.Skip(1).ToList(), d.Take(d.Count - 1).ToList() })
            {
                if (c.Count < 5) continue;
                Vector2d a = c[c.Count / 2] - c[0], b = c[c.Count - 1] - c[0];
                double t = 2 * (a.X * b.Y - a.Y * b.X);
                if (Math.Abs(t) <= 1e-6 * a.Length * b.Length) continue; // thẳng hàng
                Point2d tam = c[0] + new Vector2d(b.Y * a.LengthSqrd - a.Y * b.LengthSqrd, a.X * b.LengthSqrd - b.X * a.LengthSqrd) / t;
                double r = tam.GetDistanceTo(c[0]), goc = Enumerable.Range(1, c.Count - 1).Sum(i => c[i].GetDistanceTo(c[i - 1])) / r * 180 / Math.PI;
                if (d.Count > c.Count && Math.Max(d[0].GetDistanceTo(d[1]), d[d.Count - 1].GetDistanceTo(d[d.Count - 2])) > 1.2 * r) continue;
                if (goc >= 60 && goc <= 120 && r * m >= 0.4 && r * m <= 1.6 && c.All(q => Math.Abs(q.GetDistanceTo(tam) - r) <= 0.01 * r)) return true;
            }
            return false;
        }

        /// Cung rời: tâm C, bán kính R, từ góc A0 quét ngược chiều kim đồng hồ một góc Quet. Hop: hộp bao nếu cỡ cung cánh cửa (null: không phải).
        class CungNet
        {
            public Point2d C;
            public double R, A0, Quet;
            public double[] Hop;
            public bool Dut, Tuong;   // Dut: nét đứt; Tuong: một nét của tường cong đã nhận
            public Point2d Diem(double t) { return C + new Vector2d(Math.Cos(A0 + t), Math.Sin(A0 + t)) * R; }
        }

        static void ThemCung(NenKhoi n, Point3d tam, Point3d dau, Point3d giua, Point3d cuoi, Matrix3d xf, double[] hop, bool dut)
        {
            Point2d C = P2K(tam, xf), P0 = P2K(dau, xf), Pg = P2K(giua, xf), P1 = P2K(cuoi, xf);
            Func<Point2d, double> goc = p => Math.Atan2(p.Y - C.Y, p.X - C.X);
            Func<double, double> vong = t => (t % (2 * Math.PI) + 2 * Math.PI) % (2 * Math.PI);
            double r = C.GetDistanceTo(P0), a0 = goc(P0), quet = vong(goc(P1) - a0);
            if (vong(goc(Pg) - a0) > quet) { a0 = goc(P1); quet = 2 * Math.PI - quet; } // block lật: cung đi thuận chiều
            if (Math.Abs(C.GetDistanceTo(Pg) - r) > 0.01 * r) dut = true; // block co lệch hai phương: thành ellipse, không ghép tường
            n.Cung.Add(new CungNet { C = C, R = r, A0 = a0, Quet = quet, Hop = hop, Dut = dut });
        }

        /// Tường / vách kính cong (người dùng 22/12, Hoàng Gia T3 / T4: góc kính bo R 1,25 / 1,35 m): hai cung ĐỒNG TÂM (tâm lệch ≤ 20 mm) cách nhau 50–245 mm
        /// như tường 2 nét, chồng ≥ 0,3 m, không cung thứ ba ở giữa, HAI đầu chạm (≤ 50 mm) khối đã có, tường 2 nét (thang) hoặc tường cong khác. Cánh cửa
        /// chỉ có một cung. Không nhận: cung trong < 0,4 m (chậu rửa, ghế; cung cánh cửa cũng từ 0,4 m); ≥ 3 cung cách đều 0,2–0,35 m (bậc cong, như
        /// BacThang); một đầu hở (quầy, bàn cong kê tường). shortcut: tường cong có ô cửa (đầu cung hở) chưa nhận, gặp thì phải cho cầu đi theo cung.
        static List<KhoiRan> KhoiCong(NenKhoi n, List<KhoiRan> thang)
        {
            double m = n.M, mm = 0.001 / m, e = 0.05 / m;
            Func<CungNet, CungNet, double> lech = (a, b) => Math.IEEERemainder(b.A0 - a.A0, 2 * Math.PI); // góc đầu cung b tính từ đầu cung a
            Func<CungNet, CungNet, double> chong = (a, b) => (Math.Min(a.Quet, lech(a, b) + b.Quet) - Math.Max(0, lech(a, b))) * a.R;
            List<CungNet> ds = new List<CungNet>();
            foreach (CungNet c in n.Cung.Where(c => !c.Dut && c.R * m >= 0.4 && c.R * c.Quet * m >= 0.3).OrderBy(c => c.C.X))
            {
                int j = ds.Count - 1;
                while (j >= 0 && c.C.X - ds[j].C.X <= mm && !(c.C.GetDistanceTo(ds[j].C) <= mm && Math.Abs(c.R - ds[j].R) <= mm && Math.Abs(lech(c, ds[j])) * c.R <= mm && Math.Abs(c.Quet - ds[j].Quet) * c.R <= mm)) j--;
                if (j < 0 || c.C.X - ds[j].C.X > mm) ds.Add(c); // không thì là cung vẽ trùng
            }
            List<KhoiRan> dai = new List<KhoiRan>();
            List<CungNet[]> cap = new List<CungNet[]>();
            for (int i = 0; i < ds.Count; i++)
            {
                if ((i & 63) == 0) KiemEsc();
                CungNet a = ds[i];
                List<CungNet> dt = new List<CungNet>(); // cung đồng tâm với a
                for (int s = -1; s <= 1; s += 2)
                    for (int j = i + s; j >= 0 && j < ds.Count && Math.Abs(ds[j].C.X - a.C.X) <= 20 * mm; j += s)
                        if (ds[j].C.GetDistanceTo(a.C) <= 20 * mm && chong(a, ds[j]) * m >= 0.3) dt.Add(ds[j]);
                foreach (CungNet b in dt)
                {
                    double g = b.R - a.R;
                    if (g * m < KC_VACH_MIN_M || g * m > KC_CONG_MAX_M || dt.Any(c => c.R > a.R + mm && c.R < b.R - mm)) continue;
                    if (g * m >= 0.2 && dt.Any(c => Math.Abs(a.R - c.R - g) <= 15 * mm || Math.Abs(c.R - b.R - g) <= 15 * mm)) continue;
                    // hai đầu: đầu hai cung lệch nhau ≤ 50 mm thì giữ đúng đầu từng cung (trùng góc nét kính thẳng), lệch hơn thì cắt ở phần chồng
                    double d = lech(a, b), c0 = d + b.Quet;
                    double ta = 0, tb = d, sa = a.Quet, sb = c0;
                    if (Math.Abs(d) * a.R > e) ta = tb = Math.Max(0, d);
                    if (Math.Abs(c0 - a.Quet) * a.R > e) sa = sb = Math.Min(a.Quet, c0);
                    int k = (int)Math.Ceiling((sb - tb) / (2 * Math.Acos(1 - 0.01 / (b.R * m)))); // dây cung lệch khỏi cung ≤ 10 mm
                    List<Point2d> v = Enumerable.Range(0, k + 1).Select(q => a.Diem(ta + (sa - ta) * q / k)).ToList();
                    List<Point2d> v1 = Enumerable.Range(0, k + 1).Select(q => b.Diem(tb - d + (sb - tb) * q / k)).ToList();
                    int phu = Enumerable.Range(0, k).Count(q => { Point2d z = v[q] + (v1[q + 1] - v[q]) * 0.5; return n.Khoi.Any(x => x.Chua(z)) || thang.Any(x => x.Chua(z)); });
                    if (2 * phu > k) continue; // tường cong có hatch, hoặc dây cung polyline đã ghép tường 2 nét
                    v1.Reverse();
                    dai.Add(new KhoiRan(new List<List<Point2d>> { v.Concat(v1).ToList() }, 1, "2net") { Mong = g * m < KC_DAY_MIN_M });
                    cap.Add(new[] { a, b });
                }
            }
            List<KhoiRan> co = n.Khoi.Concat(thang).Concat(dai).ToList(), kq = new List<KhoiRan>();
            for (int i = 0; i < dai.Count; i++)
            {
                List<Point2d> v = dai[i].Vong[0];
                int c = v.Count;
                if (new[] { new[] { v[0], v[c - 1] }, new[] { v[c / 2 - 1], v[c / 2] } }.Any(z => !co.Any(k => k != dai[i] && (GanKhoi(k, z[0], e) || GanKhoi(k, z[1], e))))) continue;
                kq.Add(dai[i]);
                cap[i][0].Tuong = cap[i][1].Tuong = true;
            }
            return kq;
        }

        static double ChuVi(List<Point2d> v)
        {
            double p = 0;
            for (int i = 0; i < v.Count; i++) p += v[i].GetDistanceTo(v[(i + 1) % v.Count]);
            return p;
        }

        /// Nhóm vòng hatch thành đảo: vòng độ sâu chẵn là viền, vòng độ sâu kế tiếp nằm trong nó là lỗ.
        static List<List<List<Point2d>>> PhanDao(List<List<Point2d>> vong, double m)
        {
            int c = vong.Count;
            int[] sau = new int[c];
            Point2d[] trong = vong.Select(v => DiemTrongVong(v, 0.0005 / m)).ToArray();
            for (int i = 0; i < c; i++)
                for (int j = 0; j < c; j++)
                    if (j != i && TrongDaGiac(vong[j], trong[i])) sau[i]++;
            List<List<List<Point2d>>> kq = new List<List<List<Point2d>>>();
            for (int i = 0; i < c; i++)
            {
                if ((sau[i] & 1) != 0) continue;
                List<List<Point2d>> dao = new List<List<Point2d>> { vong[i] };
                for (int j = 0; j < c; j++)
                    if (sau[j] == sau[i] + 1 && TrongDaGiac(vong[i], trong[j])) dao.Add(vong[j]);
                kq.Add(dao);
            }
            return kq;
        }

        /// Dải: bề dày w, dài L từ diện tích A và chu vi P (m², m) coi như chữ nhật L x w (nghiệm nhỏ của L + w = P/2, L w = A; đoạn tường ngắn
        /// 262 x 100 ở má cửa thì 2A/P chỉ ra 72 mm): w trong 0,08–0,35 m, L ≥ 1,5 w.
        static bool DaiDay(double A, double P)
        {
            double nua = P / 2, dk = nua * nua - 4 * A;
            double w = dk <= 0 ? Math.Sqrt(A) : (nua - Math.Sqrt(dk)) / 2, L = nua - w;
            return w >= KC_DAY_MIN_M && w <= KC_DAY_MAX_M && L >= 1.5 * w;
        }

        /// Bỏ đỉnh trùng (≤ e) và đỉnh gần thẳng hàng (lệch ≤ e khỏi đường nối hai đỉnh kề): cung nhỏ và đỉnh lặp của biên hatch.
        static List<Point2d> GonVong(List<Point2d> v0, double e)
        {
            List<Point2d> v = new List<Point2d>();
            foreach (Point2d q in v0) if (v.Count == 0 || v[v.Count - 1].GetDistanceTo(q) > e) v.Add(q);
            while (v.Count > 1 && v[0].GetDistanceTo(v[v.Count - 1]) <= e) v.RemoveAt(v.Count - 1);
            bool doi = true;
            while (doi && v.Count > 3)
            {
                doi = false;
                for (int i = 0; i < v.Count && v.Count > 3; i++)
                {
                    Point2d a = v[(i - 1 + v.Count) % v.Count], b = v[i], c = v[(i + 1) % v.Count];
                    if (CachDoan(new[] { a, c }, b) <= e) { v.RemoveAt(i); doi = true; i--; }
                }
            }
            return v;
        }

        /// Điểm chắc chắn trong vòng: giữa cạnh dài nhất, lùi vào trong e.
        static Point2d DiemTrongVong(List<Point2d> v, double e)
        {
            int k = 0;
            double dai = -1;
            for (int i = 0; i < v.Count; i++) { double l = v[i].GetDistanceTo(v[(i + 1) % v.Count]); if (l > dai) { dai = l; k = i; } }
            Point2d a = v[k], b = v[(k + 1) % v.Count];
            if (dai <= 0) return a;
            Vector2d u = (b - a) / dai, trai = new Vector2d(-u.Y, u.X);
            Point2d g = a + (b - a) * 0.5;
            return DienTichDaGiac(v) > 0 ? g + trai * e : g - trai * e;
        }

        /// Gộp các đảo chạm nhau (chung một đoạn cạnh) của cùng một hatch: khối góc vẽ 2 vòng ghép (file mẫu 36A). Trả nhóm vòng + chiều dài cạnh chung
        /// (đơn vị bản vẽ, trừ 2 lần khỏi chu vi khi xét bề dày) qua GopDaoCham -> mỗi nhóm một danh sách vòng (chẵn lẻ vẫn đúng vì các đảo không chồng nhau).
        static List<KeyValuePair<List<List<Point2d>>, double>> GopDaoCham(List<List<List<Point2d>>> dao, double m)
        {
            int c = dao.Count;
            int[] goc = Enumerable.Range(0, c).ToArray();
            Func<int, int> tim = null;
            tim = i => goc[i] == i ? i : (goc[i] = tim(goc[i]));
            double[] chung = new double[c];
            double e = 0.0005 / m;
            for (int i = 0; i < c; i++)
                for (int j = i + 1; j < c; j++)
                {
                    double l = CanhChung(dao[i][0], dao[j][0], e);
                    if (l <= 0) continue;
                    int a = tim(i), b = tim(j);
                    if (a != b) { goc[b] = a; chung[a] += chung[b] + l; }
                    else chung[a] += l;
                }
            Dictionary<int, List<List<Point2d>>> nhom = new Dictionary<int, List<List<Point2d>>>();
            for (int i = 0; i < c; i++)
            {
                List<List<Point2d>> l;
                int r = tim(i);
                if (!nhom.TryGetValue(r, out l)) nhom[r] = l = new List<List<Point2d>>();
                if (r == i) l.InsertRange(0, dao[i]); else l.AddRange(dao[i]);
            }
            return nhom.Select(kv => new KeyValuePair<List<List<Point2d>>, double>(kv.Value, chung[kv.Key])).ToList();
        }

        /// Hợp các vòng ghép sát nhau (chung đoạn cạnh, không chồng): viền ngoài đi ngược chiều kim đồng hồ, lỗ đi thuận; cắt cạnh tại đỉnh của vòng khác
        /// nằm trên nó, bỏ từng cặp cạnh ngược chiều trùng nhau (đường ghép), nối cạnh còn lại thành vòng. Viền ngoài xếp trước. Nắp má cửa D1 file mẫu
        /// (khối góc vẽ 2 vòng, khấc khung cửa lấp bằng vòng thứ hai) chỉ lộ ra sau khi hợp.
        static List<List<Point2d>> HopVongCham(List<List<Point2d>> vong, double e)
        {
            List<Point2d[]> canh = new List<Point2d[]>();
            for (int i = 0; i < vong.Count; i++)
            {
                Point2d g = DiemTrongVong(vong[i], e);
                int sau = 0;
                for (int j = 0; j < vong.Count; j++) if (j != i && TrongDaGiac(vong[j], g)) sau++;
                List<Point2d> v = vong[i];
                if ((DienTichDaGiac(v) > 0) != ((sau & 1) == 0)) v = Enumerable.Reverse(v).ToList();
                for (int k = 0; k < v.Count; k++)
                {
                    Point2d a = v[k], b = v[(k + 1) % v.Count];
                    List<double> cat = new List<double> { 0, 1 };
                    Vector2d r = b - a;
                    double L2 = r.LengthSqrd;
                    if (L2 <= e * e) continue;
                    for (int j = 0; j < vong.Count; j++)
                        if (j != i)
                            foreach (Point2d q in vong[j])
                            {
                                double t = (q - a).DotProduct(r) / L2;
                                if (t > 0 && t < 1 && CachDoan(new[] { a, b }, q) <= e) cat.Add(t);
                            }
                    cat.Sort();
                    for (int c = 0; c + 1 < cat.Count; c++)
                    {
                        Point2d p0 = a + r * cat[c], p1 = a + r * cat[c + 1];
                        if (p0.GetDistanceTo(p1) > e) canh.Add(new[] { p0, p1 });
                    }
                }
            }
            // gộp đỉnh gần nhau (≤ 2e) về một điểm
            List<Point2d> dinh = new List<Point2d>();
            Func<Point2d, int> lay = q =>
            {
                for (int k = 0; k < dinh.Count; k++) if (dinh[k].GetDistanceTo(q) <= 2 * e) return k;
                dinh.Add(q);
                return dinh.Count - 1;
            };
            List<int[]> ds = canh.Select(c => new[] { lay(c[0]), lay(c[1]) }).Where(c => c[0] != c[1]).ToList();
            // bỏ đúng từng CẶP: đầu tường vẽ đi về nhiều lượt (3 xuôi 2 ngược) còn lại một cạnh; bỏ hết thì vòng hở, khép chéo qua phòng (24/12, nhà phố P.101 tầng lửng)
            ILookup<long, int[]> co = ds.ToLookup(c => ((long)c[0] << 32) | (uint)c[1]);
            ds = co.SelectMany(g => g.Take(Math.Max(0, g.Count() - co[((long)g.First()[1] << 32) | (uint)g.First()[0]].Count()))).ToList();
            Dictionary<int, List<int>> tu = new Dictionary<int, List<int>>();
            foreach (int[] c in ds) { List<int> l; if (!tu.TryGetValue(c[0], out l)) tu[c[0]] = l = new List<int>(); l.Add(c[1]); }
            List<List<Point2d>> kq = new List<List<Point2d>>();
            while (tu.Count > 0)
            {
                int dau = tu.Keys.First(), cur = dau;
                List<Point2d> v = new List<Point2d>();
                for (int buoc = 0; buoc <= ds.Count; buoc++)
                {
                    List<int> l;
                    if (!tu.TryGetValue(cur, out l)) break;
                    int toi = l[l.Count - 1];
                    l.RemoveAt(l.Count - 1);
                    if (l.Count == 0) tu.Remove(cur);
                    v.Add(dinh[cur]);
                    cur = toi;
                    if (cur == dau) break;
                }
                v = GonVong(v, e);
                if (v.Count >= 3) kq.Add(v);
            }
            return kq.OrderByDescending(v => DienTichDaGiac(v)).ToList();
        }

        /// Tổng chiều dài các đoạn cạnh thẳng hàng chồng nhau (cách ≤ e) của hai vòng.
        static double CanhChung(List<Point2d> p, List<Point2d> q, double e)
        {
            double s = 0;
            for (int i = 0; i < p.Count; i++)
            {
                Point2d a = p[i], b = p[(i + 1) % p.Count];
                double L = a.GetDistanceTo(b);
                if (L <= e) continue;
                Vector2d u = (b - a) / L;
                for (int j = 0; j < q.Count; j++)
                {
                    Point2d c = q[j], d = q[(j + 1) % q.Count];
                    if (CachDoan(new[] { a, b }, c) > e && CachDoan(new[] { a, b }, d) > e) continue;
                    if (Math.Abs((c - a).X * u.Y - (c - a).Y * u.X) > e || Math.Abs((d - a).X * u.Y - (d - a).Y * u.X) > e) continue;
                    double t0 = (c - a).DotProduct(u), t1 = (d - a).DotProduct(u);
                    double l = Math.Min(L, Math.Max(t0, t1)) - Math.Max(0, Math.Min(t0, t1));
                    if (l > e) s += l;
                }
            }
            return s;
        }

        /// Đầu d (0: đỉnh 0, 3; 1: đỉnh 1, 2) của dải k (4 đỉnh, 0→1 dọc dải) chạm một khối trong co, sai số e; khối chứa tâm dải (dải kính trùng chính nó) không tính.
        static bool DauToi(KhoiRan k, int d, IEnumerable<KhoiRan> co, double e)
        {
            List<Point2d> q = k.Vong[0];
            Point2d tam = q[0] + (q[2] - q[0]) * 0.5;
            Point2d[] dau = { q[d], q[3 - d], q[d] + (q[3 - d] - q[d]) * 0.5 };
            return co.Any(x => x != k && !x.Chua(tam) && dau.Any(z => GanKhoi(x, z, e)));
        }

        /// Các đầu dải (dải, 0 | 1) tựa được tới khối trong nen, thẳng hoặc qua dãy dải nối nhau: đầu d của k chạm x ở gần đầu f của x thì tựa qua đầu kia của x.
        static HashSet<Tuple<KhoiRan, int>> NeoHaiDau(List<KhoiRan> dai, List<KhoiRan> nen, double xa)
        {
            HashSet<Tuple<KhoiRan, int>> neo = new HashSet<Tuple<KhoiRan, int>>();
            List<Tuple<KhoiRan, int>[]> sat = new List<Tuple<KhoiRan, int>[]>();
            Func<KhoiRan, int, Point2d> dau = (k, d) => k.Vong[0][d] + (k.Vong[0][3 - d] - k.Vong[0][d]) * 0.5;
            foreach (KhoiRan k in dai)
                for (int d = 0; d < 2; d++)
                {
                    if (DauToi(k, d, nen, xa)) { neo.Add(Tuple.Create(k, d)); continue; }
                    Point2d z = dau(k, d);
                    foreach (KhoiRan x in dai.Where(x => DauToi(k, d, new[] { x }, xa))) sat.Add(new[] { Tuple.Create(k, d), Tuple.Create(x, dau(x, 0).GetDistanceTo(z) <= dau(x, 1).GetDistanceTo(z) ? 1 : 0) });
                }
            while (sat.RemoveAll(w => neo.Contains(w[1]) && (neo.Add(w[0]) || true)) > 0) { }
            return neo;
        }

        /// Hatch tường bọc quanh CỘT: tính cả cột thì dày quá tường nên LoaiDao bỏ, phòng hở ngay cạnh cột (chung cư tầng 4, 28/12: căn hộ mất hai vùng). Trừ phần cột nằm trong mảng rồi xét dải như thường.
        static void HatchOmCot(NenKhoi n)
        {
            double m = n.M;
            List<KhoiRan> cot = n.Khoi.Where(k => k.Loai == 2).ToList();
            foreach (List<List<Point2d>> dao in n.HatchBo)
            {
                KhoiRan h = new KhoiRan(dao, 1, "hatch");
                if (Math.Max(h.X1 - h.X0, h.Y1 - h.Y0) * m > 6) continue; // mảng lát sàn
                List<KhoiRan> om = new List<KhoiRan>(); // cột vẽ trùng (SOLID + viền) chỉ trừ một lần
                foreach (KhoiRan c in cot.Where(c => c.X0 < h.X1 && c.X1 > h.X0 && c.Y0 < h.Y1 && c.Y1 > h.Y0).OrderByDescending(c => Math.Abs(DienTichDaGiac(c.Vong[0]))))
                    if (h.Chua(DiemTrongVong(c.Vong[0], 0.0005 / m)) && !om.Any(k => k.Chua(DiemTrongVong(c.Vong[0], 0.0005 / m)))) om.Add(c);
                if (om.Count == 0 || LoaiDao(dao, m, false, 0, om.Sum(c => DtChung(dao[0], c.Vong[0])) * m * m) != 1) continue;
                // bồn hoa, dải đá 0,4 m phủ cả hai cột trừ cột xong cũng lọt 0,35 m (28/12): mảng nối vào tường thì phải có đầu tường thật (cạnh 80–350 mm giữa hai góc vuông lồi) và chạm một khối tường
                List<Point2d> v = dao[0];
                double huong = Math.Sign(DienTichDaGiac(v)), cham = 0.02 / m;
                Func<int, bool> vuong = i => { Vector2d a = (v[i] - v[(i + v.Count - 1) % v.Count]).GetNormal(), c = (v[(i + 1) % v.Count] - v[i]).GetNormal(); return huong * (a.X * c.Y - a.Y * c.X) >= 0.98; };
                if (!Enumerable.Range(0, v.Count).Any(i => { double d = v[i].GetDistanceTo(v[(i + 1) % v.Count]) * m; return d >= 0.08 && d <= KC_DAY_MAX_M && vuong(i) && vuong((i + 1) % v.Count); })) continue;
                if (n.Khoi.Any(k => k.Loai == 1 && (v.Any(z => GanKhoi(k, z, cham)) || k.Vong[0].Any(z => GanKhoi(h, z, cham))))) n.Khoi.Add(h);
            }
        }

        /// 2 cột (chỉ khi cotDuoc: SOLID / polyline kín; một vòng, cạnh 0,15–1,2 m, dài ≤ 3 lần rộng, đặc ≥ 50 % hộp);
        /// 1 dải tường (bề dày quy đổi 2A/P trong 0,08–0,35 m, dài ≥ 3 lần dày); 0 không phải khối cứng.
        static int LoaiDao(List<List<Point2d>> dao, double m, bool cotDuoc, double tru = 0, double truDt = 0)
        {
            tru *= m;
            // diện tích chẵn lẻ: vòng nằm trong số lẻ vòng khác là lỗ (nhóm gộp có thể có nhiều viền)
            double A = 0, P = 0;
            for (int i = 0; i < dao.Count; i++)
            {
                Point2d g = DiemTrongVong(dao[i], 0.0005 / m);
                int sau = 0;
                for (int j = 0; j < dao.Count; j++) if (j != i && TrongDaGiac(dao[j], g)) sau++;
                A += ((sau & 1) == 0 ? 1 : -1) * Math.Abs(DienTichDaGiac(dao[i]));
                P += ChuVi(dao[i]);
            }
            A = A * m * m - truDt; P *= m;
            if (A <= 0 || P <= 0) return 0;
            double a, b;
            List<Point2d> v = dao[0];
            if (v.Count == 4)
            {
                double c0 = v[0].GetDistanceTo(v[1]) * m, c1 = v[1].GetDistanceTo(v[2]) * m;
                a = Math.Min(c0, c1); b = Math.Max(c0, c1);
            }
            else
            {
                double w = (v.Max(q => q.X) - v.Min(q => q.X)) * m, h = (v.Max(q => q.Y) - v.Min(q => q.Y)) * m;
                a = Math.Min(w, h); b = Math.Max(w, h);
            }
            if (cotDuoc && dao.Count == 1 && a >= KC_COT_MIN_M && b <= KC_COT_MAX_M + 0.001 && b <= 3 * a && A >= 0.5 * a * b) return 2;
            return DaiDay(A, P - tru) ? 1 : 0;
        }

        /// Các khúc dọc nét i (≥ 0,3 m) mà nét song song j là nét GẦN NHẤT ở phía `phia`: { j, khoảng cách có dấu, đầu, cuối }. Nét gần hơn chỉ che khúc nó
        /// chồng lên (≥ 0,3 m), không che cả nét (Hoàng Gia T3: khung ký hiệu 0,5 m cách nét kính 40 mm làm mất cặp kính 12,5 m). Nét vẽ trùng: lấy nét dài.
        /// Khúc không qua nhan (nét quá sát, bậc) vẫn che. Hai khúc cùng khe cách nhau ≤ 50 mm (đố giữa các cánh cửa sổ) nối thành một, chỉ số int.MaxValue.
        static List<double[]> KhucGan(List<Point2d[]> ds, List<KeyValuePair<int, double>> ss, int i, int phia, double m, Func<double[], bool> nhan)
        {
            Point2d a = ds[i][0];
            double L = a.GetDistanceTo(ds[i][1]), min = 0.3 / m;
            Vector2d u = (ds[i][1] - a) / L;
            List<double[]> gan = ss.Where(kv => kv.Value * phia > 0.001 / m).Select(kv =>
            {
                double t0 = (ds[kv.Key][0] - a).DotProduct(u), t1 = (ds[kv.Key][1] - a).DotProduct(u);
                return new[] { kv.Key, kv.Value, Math.Max(0, Math.Min(t0, t1)), Math.Min(L, Math.Max(t0, t1)) };
            }).OrderBy(k => Math.Round(Math.Abs(k[1]) * m * 1000)).ThenByDescending(k => Math.Round((k[3] - k[2]) * m * 1000)).ThenBy(k => k[0]).ToList();
            List<double[]> kq = new List<double[]>();
            for (int x = 0; x < gan.Count; x++)
            {
                if (!nhan(gan[x])) continue;
                List<double[]> khuc = new List<double[]> { gan[x] };
                foreach (double[] c in gan.Take(x))
                    if (Math.Min(gan[x][3], c[3]) - Math.Max(gan[x][2], c[2]) >= min)
                        khuc = khuc.SelectMany(k => new[] { new[] { k[0], k[1], k[2], Math.Min(k[3], c[2]) }, new[] { k[0], k[1], Math.Max(k[2], c[3]), k[3] } }).Where(k => k[3] - k[2] >= min).ToList();
                kq.AddRange(khuc);
            }
            kq = kq.OrderBy(k => Math.Round(Math.Abs(k[1]) * m * 1000)).ThenBy(k => k[2]).ToList();
            for (int x = kq.Count - 1; x > 0; x--)
            {
                double[] a0 = kq[x - 1], a1 = kq[x];
                if (Math.Abs(a0[1] - a1[1]) * m > 0.001 || Math.Max(a0[2], a1[2]) - Math.Min(a0[3], a1[3]) > 0.05 / m) continue; // khe làm tròn khác nhau thì a1 có thể đứng trước a0
                kq[x - 1] = new[] { int.MaxValue, a0[1], Math.Min(a0[2], a1[2]), Math.Max(a0[3], a1[3]) };
                kq.RemoveAt(x);
            }
            return kq;
        }

        /// Tường 2 nét không hatch: cặp nét liền song song cách 80–350 mm, hoặc 50–80 mm khi cùng phương (≤ 2°) với tường dày đã có (vách WC; nét hatch nổ xiên nhà phố
        /// không nhận) (không có nét thứ ba sát hơn: kính, khung cửa sổ), chồng ≥ 0,3 m,
        /// chưa nằm trong khối đã có, và một cạnh nắp chạm (≤ 50 mm) mạng khối cứng (tường hatch, cột, tường 2 nét đã nhận; lan dần).
        /// Bản vẽ không có dải hatch nào: cặp dài ≥ 1 m nhận luôn. shortcut: nội thất 2 nét cách 50–350 mm kê sát tường (chạm ở đỉnh nắp) cũng nhận là tường.
        static void ThemTuong2Net(NenKhoi n)
        {
            // block có thuộc tính: hai đầu dải tựa khối, thẳng hay qua ô kề (khung cách tường tới 0,12 m), lòng dải cách mọi khối, góc dải trùng góc khối hay góc ô kề (nằm thẳng hàng với đầu tường) ⇒ cửa sổ thật trong ô tường, nét
            // ghép tường như block thường (chung cư tầng 4: khung dày 200 mm, không vẽ tấm kính; dãy ba ô liền). Thẻ phòng chạm tường, nằm dọc tường, đè cột, chắn ngang hành lang hẹp thì không
            double xa = 0.12 / n.M;
            List<KhoiRan> the = n.NetThe.Select(t => t.Key).ToList();
            HashSet<Tuple<KhoiRan, int>> neoThe = NeoHaiDau(the, n.Khoi, xa);
            List<Point2d[]> netCuaSo = new List<Point2d[]>();
            n.NetThe.RemoveAll(t =>
            {
                List<Point2d> q = t.Key.Vong[0];
                Vector2d u = (q[1] - q[0]).GetNormal() * (0.15 / n.M);
                Point2d dauA = q[0] + (q[3] - q[0]) * 0.5, dauB = q[1] + (q[2] - q[1]) * 0.5;
                if (!neoThe.Contains(Tuple.Create(t.Key, 0)) || !neoThe.Contains(Tuple.Create(t.Key, 1)) || n.Khoi.Any(k => GanKhoi(k, dauA + u, 0.5 * xa) || GanKhoi(k, dauB - u, 0.5 * xa))
                    || !n.Khoi.Concat(the).Any(k => k != t.Key && k.Vong.Any(v => v.Any(z => q.Any(g => g.GetDistanceTo(z) <= xa))))) return false;
                if (q[0].GetDistanceTo(q[3]) * n.M < 0.199) { n.CuaThat.Add(q); return false; } // dải mỏng: RanhKinh nhận là kính
                netCuaSo.AddRange(t.Value);
                return true;
            });
            n.Net.AddRange(netCuaSo);
            double m = n.M;
            List<Point2d[]> ds = n.Net.Where(s => s[0].GetDistanceTo(s[1]) * m >= 0.3).ToList();
            if (ds.Count < 2 && n.Cung.Count < 2) return;
            LuoiDoan l = new LuoiDoan(ds, 1 / m);
            List<List<Point2d>> ung = new List<List<Point2d>>(), mong = new List<List<Point2d>>(), ghep = new List<List<Point2d>>();
            bool[] bac = BacThang(ds, l, m);
            bool[] bac3 = Bac3Net(n, ds, l, bac); // bậc 3 nét (khối cứng 9 (b)): không ghép tường, ranh vào n.RanhBac
            n.Bac = ds.Where((s, i) => bac[i]).ToList();
            n.Ve = VeThang(ds, bac, l, m);
            bool[] doc = ds.Select(s => NetDocVe(n.Ve, s, m)).ToArray(); // đường đi / nét giữa vế không ghép tường (8(i), bẫy 56)
            n.DocVe = ds.Where((s, i) => doc[i]).ToList();
            bool[] cuaCum = ds.Select(s => n.Cum != null && n.Cum.Any(cu => NetCuaCum(cu, s, m))).ToArray();
            // khe 50–80 mm vừa là vách mỏng vừa là khe mặt tường - khung cánh cửa sổ (cánh trượt so le: mỗi khúc một khe): chỉ nhận khi suốt chiều dài CẢ HAI nét
            // không có nét nào khác ở phía đó sát hơn
            Func<List<KeyValuePair<int, double>>, int, bool> satNhat = (ss, j) =>
            {
                double d = ss.Where(kv => kv.Key == j).Select(kv => kv.Value).FirstOrDefault();
                return d != 0 && !ss.Any(kv => kv.Value * d > 0 && Math.Abs(kv.Value) > 0.001 / m && Math.Abs(kv.Value) < Math.Abs(d) - 0.001 / m);
            };
            Func<List<KeyValuePair<int, double>>, int, int, double, bool> laCap = (ss, i, j, khe) => khe >= KC_VACH_MIN_M && !(bac[i] && bac[j]) && !(cuaCum[i] && cuaCum[j]) && !doc[j] && !bac3[j]
                && (khe >= KC_DAY_MIN_M || (satNhat(ss, j) && satNhat(SongSong(ds, l, j, KC_DAY_MAX_M / m, 0.3 / m), i)));
            for (int i = 0; i < ds.Count; i++)
            {
                if ((i & 255) == 0) KiemEsc();
                if (doc[i] || bac3[i]) continue;
                List<KeyValuePair<int, double>> ss = SongSong(ds, l, i, KC_DAY_MAX_M / m, 0.3 / m);
                foreach (int phia in new[] { 1, -1 })
                {
                    foreach (double[] k in KhucGan(ds, ss, i, phia, m, k => laCap(ss, i, (int)k[0], Math.Abs(k[1]) * m)))
                    {
                        if (k[0] < i) continue; // cặp đã xét từ phía nét kia (KhucGan từ hai phía ra cùng khúc)
                        Point2d a = ds[i][0];
                        Vector2d u = (ds[i][1] - a).GetNormal(), pt = new Vector2d(-u.Y, u.X) * k[1];
                        List<Point2d> q = new List<Point2d> { a + u * k[2], a + u * k[3], a + u * k[3] + pt, a + u * k[2] + pt };
                        (Math.Abs(k[1]) * m < KC_DAY_MIN_M ? mong : ung).Add(q);
                        if (k[0] == int.MaxValue) ghep.Add(q);
                    }
                }
            }
            // khúc lẻ nằm trong khúc đã nối (xét từ phía nét kia, nét trùng): bỏ, không thì tổng dài mạng đếm hai lần (karaoke HA1 T1 tay vịn thang 2,4 m)
            Predicate<List<Point2d>> lap = q => ghep.TakeWhile(r => r != q).Concat(ghep.SkipWhile(r => r != q).Skip(1).Where(r => r[0].GetDistanceTo(r[1]) > q[0].GetDistanceTo(q[1]) + 0.001 / m))
                .Any(r => q.All(z => TrongDaGiac(r, z) || CachVong(r, z) <= 0.001 / m));
            ung.RemoveAll(lap); mong.RemoveAll(lap);
            // vách mỏng: giữ cặp cùng phương với cạnh ≥ 1 m của khối dày (hatch / polyline) hoặc cặp dày vừa nhận
            List<Vector2d> huong = n.Khoi.Where(k => k.Loai == 1).SelectMany(k => k.Vong).SelectMany(v => v.Select((q, t) => v[(t + 1) % v.Count] - q))
                .Concat(ung.Select(q => q[1] - q[0])).Where(d => d.Length * m >= 1).Select(d => d.GetNormal()).ToList();
            ung.AddRange(mong.Where(q => { Vector2d d = (q[1] - q[0]).GetNormal(); return huong.Any(h => Math.Abs(h.X * d.Y - h.Y * d.X) <= 0.035); }));

            // bỏ PHẦN cặp nằm trong khối đã có (2 nét viền của tường hatch); 2 nét chạy tiếp ra ngoài hatch là tường (Hoàng Yến vách WC y 262610..262710:
            // hatch tới x 1532983, 2 nét tới 1534031; bỏ cả cặp theo tâm thì vách 50 mm nối vào nó cũng rớt, hốc trước WC không khép)
            List<List<Point2d>> cap = ung;
            ung = ung.SelectMany(q => NgoaiKhoi(n, q)).ToList();
            // hai nét ngang ô cửa đi (đường cửa đóng nằm trong dải, dài ≥ 80 % dải) là ngưỡng cửa, không phải tường: để cầu khép như ô cửa (24/12, nhà phố P.103: một nét vẽ thêm
            // trùng mép tường ghép với nét ngưỡng thành "tường", chỉ còn hở mẩu 100 mm không có cửa nên phòng nuốt cả hộp kỹ thuật bên kia cửa)
            ung.RemoveAll(q => n.DuongCua.Any(s => s[0].GetDistanceTo(s[1]) >= 0.8 * q[0].GetDistanceTo(q[1]) && s.All(z => TrongDaGiac(q, z) || CachVong(q, z) <= 0.05 / m)));
            // Nối mạng: cặp i "chạm" khối X khi một điểm trên cạnh nắp của i sát X (≤ 50 mm), hoặc đỉnh của X nằm trong / sát i (chữ T, góc kín).
            // Nhóm cặp chạm nhau (lan) được nhận khi chạm khối đã có (tường hatch, cột, dải polyline) HOẶC tổng dài ≥ 4 m (nhà vẽ toàn tường 2 nét).
            double e = 0.05 / m;
            List<KhoiRan> kq = ung.Select(q => new KhoiRan(new List<List<Point2d>> { q }, 1, "2net") { Mong = q[0].GetDistanceTo(q[3]) * m < KC_DAY_MIN_M }).ToList();
            kq.AddRange(KhoiCong(n, kq));
            Func<KhoiRan, KhoiRan, bool> cham = (a, b) =>
            {
                if (a.X1 < b.X0 - e || a.X0 > b.X1 + e || a.Y1 < b.Y0 - e || a.Y0 > b.Y1 + e) return false;
                List<Point2d> q = a.Vong[0];
                // nắp chỉ có ở cặp 4 đỉnh; khối có sẵn 3 đỉnh (karaoke Hoàng Anh 1) chỉ xét đỉnh của b nằm trong / sát a
                if (q.Count == 4)
                {
                    Point2d[] dau = { q[0], q[3], new Point2d((q[0].X + q[3].X) / 2, (q[0].Y + q[3].Y) / 2), q[1], q[2], new Point2d((q[1].X + q[2].X) / 2, (q[1].Y + q[2].Y) / 2) };
                    if (dau.Any(z => GanKhoi(b, z, e))) return true;
                }
                return b.Vong.Any(vv => vv.Any(z => TrongDaGiac(q, z) || CachVong(q, z) <= e));
            };
            int c = kq.Count;
            int[] goc = Enumerable.Range(0, c).ToArray();
            Func<int, int> tim = null;
            tim = x => goc[x] == x ? x : (goc[x] = tim(goc[x]));
            for (int i = 0; i < c; i++)
            {
                if ((i & 63) == 0) KiemEsc(); // ghép cặp O(n²): bản vẽ lớn chạy lâu nhất ở đây
                for (int j = i + 1; j < c; j++)
                    if (cham(kq[i], kq[j]) || cham(kq[j], kq[i])) goc[tim(j)] = tim(i);
            }
            Dictionary<int, double> dai = new Dictionary<int, double>();
            HashSet<int> moi = new HashSet<int>();
            List<KhoiRan> le = new List<KhoiRan>();
            for (int i = 0; i < c; i++)
            {
                int r = tim(i);
                double l0;
                dai.TryGetValue(r, out l0);
                dai[r] = l0 + kq[i].Vong[0][0].GetDistanceTo(kq[i].Vong[0][1]) * m;
                if (n.Khoi.Any(k => cham(kq[i], k) || cham(k, kq[i]))) moi.Add(r);
            }
            // Mảnh gãy khúc ngắn mà MỌI đầu tự do đều tới cửa, ít nhất hai cửa khác nhau, là tường (chung cư tầng 3, 29/12: tường hốc hộp gen 2,5 m giữa cửa căn hộ và cửa WC; bỏ thì hành lang dính WC
            // thành một mặt, mất vùng). Cặp chạy từ tâm tới đầu một cung cửa là cánh cửa, nét ngưỡng (dài hơn bán kính tối đa hai bề khuôn 50; dài hơn nữa là tường sát cánh mở): không xét, nhưng nhóm đạt thì nhận cả nhóm như nhóm dài từ 4 m. Cung vẽ rời phải có nét cánh từ tâm tới đầu cung: cung trơn còn là lá cây, bồn hoa
            Func<CungNet, Point2d[]> dauCung = u => new[] { u.C + new Vector2d(Math.Cos(u.A0), Math.Sin(u.A0)) * u.R, u.C + new Vector2d(Math.Cos(u.A0 + u.Quet), Math.Sin(u.A0 + u.Quet)) * u.R };
            Func<List<Point2d>, Point2d, bool> sat = (q, p) => TrongDaGiac(q, p) || CachVong(q, p) * m <= 0.06;
            Func<List<Point2d>, bool> laCanh = q => n.Cung.Any(u => u.Hop != null && q[0].GetDistanceTo(q[1]) <= u.R + 0.1 / m && sat(q, u.C) && dauCung(u).Any(p => sat(q, p)));
            Func<CungNet, Point2d, bool> cungCua = (u, z) => u.Hop != null && dauCung(u).Concat(new[] { u.C }).Any(p => p.GetDistanceTo(z) * m <= 0.25)
                && n.Net.Concat(n.NetDut).Any(s => new[] { 0, 1 }.Any(d => s[d].GetDistanceTo(u.C) * m <= 0.08 && dauCung(u).Any(p => s[1 - d].GetDistanceTo(p) * m <= 0.15)));
            double toiCua = 0.15 / m;
            Func<Point2d, object> cuaTai = z => (object)n.HopCua.FirstOrDefault(h => z.X >= h[0] - toiCua && z.X <= h[2] + toiCua && z.Y >= h[1] - toiCua && z.Y <= h[3] + toiCua) ?? n.Cung.FirstOrDefault(u => cungCua(u, z));
            foreach (IGrouping<int, int> g in Enumerable.Range(0, c).Where(i => kq[i].Vong[0].Count == 4).GroupBy(tim).Where(g => !moi.Contains(g.Key) && dai[g.Key] < 4 && g.Count() > 1).ToList())
            {
                List<int> nhom = g.Where(i => !laCanh(kq[i].Vong[0])).ToList();
                Func<int, Vector2d> phuong = i => (kq[i].Vong[0][1] - kq[i].Vong[0][0]).GetNormal();
                if (!nhom.Any(i => Math.Abs(phuong(i).DotProduct(phuong(nhom[0]))) <= 0.9)) continue;
                HashSet<object> cua = new HashSet<object>();
                if (nhom.All(i => new[] { new[] { 0, 3 }, new[] { 1, 2 } }.All(d =>
                {
                    Point2d a = kq[i].Vong[0][d[0]], b = kq[i].Vong[0][d[1]], g0 = a + (b - a) * 0.5;
                    if (nhom.Any(j => j != i && new[] { a, b, g0 }.Any(p => GanKhoi(kq[j], p, e)))) return true;
                    object o = cuaTai(g0);
                    if (o != null) cua.Add(o);
                    return o != null;
                })) && cua.Count >= 2) moi.Add(g.Key);
            }
            for (int i = 0; i < c; i++)
            {
                int r = tim(i);
                if (moi.Contains(r) || dai[r] >= 4) { kq[i].Canh = kq[i].Mong && laCanh(kq[i].Vong[0]); n.Khoi.Add(kq[i]); }
                else { KhoiRan k = ToiHetDo(n, kq[i]); if (k != kq[i]) n.Kinh.Add(k.Vong[0]); else if (kq[i].Vong[0].Count == 4 && !kq[i].Mong) le.Add(kq[i]); }
            }
            // Mẩu tường đứng giữa hai ô kính (mặt đứng nhiều cửa sổ, 28/12): không chạm khối nào nên bị bỏ ở trên; hai đầu đều chạm ô kính (không phải dải chứa chính nó) hoặc khối thì là tường.
            List<KhoiRan> kinh = n.Kinh.Select(q => new KhoiRan(new List<List<Point2d>> { q }, 1, "kinh")).ToList();
            le.RemoveAll(k => !DauToi(k, 0, kinh, e) && !DauToi(k, 1, kinh, e));
            // Góc phòng ngay sau cột: giữa cột và đầu tường (hoặc mẩu trên) còn khúc dưới 0,3 m. Chỉ nhận khúc nối vào đầu tường còn HỞ; nhận mọi khúc sát cột thì gờ, hộp trang trí dính vào cột thành tường và cầu của nó chia đôi phòng.
            List<KhoiRan> ngan = cap.SelectMany(q => NgoaiKhoi(n, q, 0.1)).Where(q => q[0].GetDistanceTo(q[1]) * m < 0.3).Select(q => new KhoiRan(new List<List<Point2d>> { q }, 1, "2net")).ToList(),
                cot = n.Khoi.Where(k => k.Loai == 2).ToList();
            ngan.RemoveAll(k => !DauToi(k, 0, cot, e) && !DauToi(k, 1, cot, e));
            if (le.Count > 0)
            {
                // cả chuỗi ô kính, mẩu tường phải tới khối có thật ở HAI phía: kệ, quầy, kệ kê liền nhau giữa sảnh cũng có dáng này (28/12). Khung ô kính cách tường, cột 50–100 mm vẫn là tựa (trường học tầng 3)
                List<KhoiRan> nen = n.Khoi.Concat(ngan).ToList(), moiThu = kinh.Concat(nen).ToList();
                HashSet<Tuple<KhoiRan, int>> neo = NeoHaiDau(kinh.Concat(le).ToList(), nen, 0.1 / m);
                le.RemoveAll(k => !DauToi(k, 0, moiThu, e) || !DauToi(k, 1, moiThu, e) || !neo.Contains(Tuple.Create(k, 0)) || !neo.Contains(Tuple.Create(k, 1)));
            }
            n.Khoi.AddRange(le);
            List<KhoiRan> tua = kinh.Concat(n.Khoi).ToList();
            List<KhoiRan> hai = ngan.Count == 0 ? ngan : n.Khoi.Where(k => k.Nguon == "2net" && k.Vong[0].Count == 4).ToList();
            n.Khoi.AddRange(ngan.Where(s => hai.Any(k => new[] { 0, 1 }.Any(d => DauToi(k, d, new[] { s }, e) && !DauToi(k, d, tua, e)))).ToList());
            MauNgan(n);
        }

        /// Cặp 2 nét k kéo tới hết ĐỐ KHUNG ở hai đầu: nét kính dừng ở mép trong của đố, tấm kính chỉ hết ở mép ngoài. Không kéo thì tấm kính cách cột / tấm bên một, hai bề đố
        /// (50–100 mm) bị coi là không chạm gì, cả nhịp kính giữa hai cột mất ranh (khách sạn T2, hội trường thông ra ban công). Đố: nét bịt đầu phủ hết bề dày cặp, cách
        /// đầu cặp ≤ 0,1 m, và một nét viền của cặp vẽ liền tới nó. Dải trả về dày bằng đố. Không có đố thì trả chính k.
        static KhoiRan ToiHetDo(NenKhoi n, KhoiRan k)
        {
            if (k.Vong[0].Count != 4) return k;
            double e = 0.002 / n.M;
            Point2d[] q = k.Vong[0].ToArray();
            Vector2d u = (q[1] - q[0]).GetNormal(), v = q[3] - q[0];
            double w = v.Length;
            v = v / w;
            bool keo = false;
            double lo = 0, hi = w; // bề sâu của đố: cặp nét chỉ từ lòng kính tới một mép (nét lòng che mép kia)
            for (int dau = 0; dau < 2; dau++, u = -u)
            {
                int a = dau == 0 ? 1 : 0, b = 3 - a; // nắp: đỉnh trên nét thứ nhất, đỉnh trên nét thứ hai
                List<double[]> net = NetTheo(n, q[a], u, v, 0, 0.1 / n.M, w, e);
                double[] bit = net.Where(z => z[0] > e && z[1] <= 0.1 / n.M + e && z[1] - z[0] <= e && Math.Min(z[2], z[3]) <= e && Math.Max(z[2], z[3]) >= w - e
                    && net.Any(r => r[0] <= e && r[1] >= z[0] - e && (Math.Abs(r[2]) <= e && Math.Abs(r[3]) <= e || Math.Abs(r[2] - w) <= e && Math.Abs(r[3] - w) <= e))).OrderBy(z => Math.Round(z[1] / e)).ThenBy(z => Math.Abs(z[2] - z[3])).FirstOrDefault();
                if (bit == null) // đố dày hơn cặp ở cả hai phía (khung hai lớp kính 0, 10, 90, 100: cặp là 10–90): nét bịt là cạnh của đố vẽ kín, có đủ hai cạnh bên. Đố sâu làm dải dày từ 0,2 m thì không nới: RanhKinh loại dải dày như vậy, mất ranh của cả ô kính
                {
                    net = NetTheo(n, q[a], u, v, 0, 0.1 / n.M, w, KC_DAY_MAX_M / n.M);
                    bit = net.Where(z => z[0] > e && z[1] <= 0.1 / n.M + e && z[1] - z[0] <= e && Math.Min(z[2], z[3]) <= e && Math.Max(z[2], z[3]) >= w - e && Math.Max(hi, Math.Max(z[2], z[3])) - Math.Min(lo, Math.Min(z[2], z[3])) < 0.199 / n.M
                        && new[] { z[2], z[3] }.All(d => net.Any(r => r[0] <= e && r[1] >= z[0] - e && Math.Abs(r[2] - d) <= e && Math.Abs(r[3] - d) <= e))).OrderBy(z => z[1]).FirstOrDefault();
                }
                if (bit == null) continue;
                q[a] += u * bit[1];
                q[b] += u * bit[1];
                keo = true;
                if (Math.Abs(bit[2] - bit[3]) * n.M > KC_DAY_MAX_M) continue; // nét mặt tường ngang qua, không phải đố
                lo = Math.Min(lo, Math.Min(bit[2], bit[3]));
                hi = Math.Max(hi, Math.Max(bit[2], bit[3]));
            }
            q[0] += v * lo; q[1] += v * lo; q[2] += v * (hi - w); q[3] += v * (hi - w);
            return keo ? new KhoiRan(new List<List<Point2d>> { q.ToList() }, k.Loai, k.Nguon) : k;
        }

        /// Vách kính có đố khung là RANH: thêm vào cầu sau khi DungCau bắc xong, không thành khối (thành khối thì che mất má ô cửa và góc phòng, DungCau bắc cầu 9 m chém đôi phòng).
        /// Ô đã có cầu thì thôi; phải có nét lòng kính: lan can có trụ, kệ và tủ có nắp chỉ có hai nét.
        static void RanhKinh(NenKhoi n)
        {
            double goi = 0.06 / n.M, khung = 0.1 / n.M; // gối hai đầu vào cột, tường, tấm bên: hơn sai số chạm 50 mm của ThemTuong2Net
            // đầu ab nối thẳng vào ô cửa đi thì không gối: lấn qua bản lề thì DoanCua không thấy má để kéo đường cửa tới
            Func<Point2d, Point2d, Vector2d, Vector2d> keo = (a, b, u) => n.DuongCua.Any(s => s.Any(z => CachDoan(new[] { a, b }, z) <= khung) && s.Max(z => (z - a).DotProduct(u)) >= 0.9 * s[0].GetDistanceTo(s[1])) ? new Vector2d() : u * goi;
            List<List<Point2d>> cau = n.Cau.ToList(), kinh = n.Kinh;
            n.KinhTho.AddRange(kinh);
            n.Kinh = new List<List<Point2d>>(); // từ đây là dải đã nhận làm ranh
            foreach (List<Point2d> k in kinh)
            {
                List<Point2d> q = new List<Point2d> { k[0], k[3], k[2], k[1] }; // thứ tự đỉnh như NapTuong.O
                if (cau.Any(c => TrongDaGiac(c, q[0] + (q[2] - q[0]) * 0.5)) || !LaCuaSo(n, q, true)) continue;
                // dày từ 0,2 m thì là quầy, kệ, ghế, bậc, rãnh có một nét gờ; khung kính sâu như vậy phải thấy tấm kính: hai nét lòng cách nhau 2–40 mm
                double L = q[1].GetDistanceTo(q[2]), w = q[0].GetDistanceTo(q[1]), mm = 0.001 / n.M;
                List<double> long2 = NetTheo(n, q[0], (q[3] - q[0]) / L, (q[1] - q[0]) / w, 0, L, w, 0).Where(z => Math.Abs(z[2] - z[3]) <= 5 * mm && z[2] > 5 * mm && z[2] < w - 5 * mm && z[1] - z[0] >= 0.3 * L).Select(z => z[2]).ToList();
                if (w >= 199 * mm && (!long2.Any(x => long2.Any(y => y - x > 2 * mm && y - x <= 40.5 * mm)) || long2.Select(z => Math.Round(z / mm)).Distinct().Count() > 6)) continue; // quá sáu nét lòng (ba lớp kính) là song rãnh thu nước, mành, sàn gỗ
                Vector2d u = (q[2] - q[1]).GetNormal(), dau = keo(q[0], q[1], -u), cuoi = keo(q[2], q[3], u);
                q[0] += dau; q[1] += dau; q[2] += cuoi; q[3] += cuoi; // n.CuaSo giữ kết quả theo chính danh sách q
                n.Cau.Add(q); n.CauDai.Add(0); n.CauMo.Add(true); n.Kinh.Add(q);
            }
            // Cửa lùa giữa hai ô kính cố định thẳng hàng: không có cung cánh nên DoanCua không thấy cửa. Ranh nối qua khoảng giữa khi các cánh, mỗi cánh ngắn hơn khoảng và có hai mặt cách nhau
            // 10–60 mm trong bề dày dải, che hết khoảng đó; nét chạy suốt khoảng là ngưỡng, mép sàn; quầy, ghế, kệ kê thẳng mặt kính chỉ có một mép trong dải, hoặc có hai mép (mặt đá nhô 12–50 mm)
            // nhưng cạnh bên chạy ra ngoài dải quá 100 mm (quay): nét bịt đầu của cánh nằm trọn trong dải. shortcut: cửa lùa MỘT cánh vẽ đúng bằng khoảng giữa thì chưa nhận, gặp thật thì xét cả hai nét mặt cánh
            List<List<Point2d>> o = n.Kinh.ToList();
            double lech = 0.02 / n.M;
            foreach (List<Point2d> a in o)
            {
                KiemEsc();
                Vector2d v = a[1] - a[0];
                double w = v.Length;
                v = v / w;
                List<List<Point2d>> hang = n.Kinh.Where(c => c.Min(z => (z - a[0]).DotProduct(v)) < w && c.Max(z => (z - a[0]).DotProduct(v)) > 0).ToList(); // chạm hàng ngang của a
                foreach (List<Point2d> b in hang.ToList())
                {
                    Vector2d u = (a[2] - a[1]).GetNormal();
                    Point2d g = a[3]; // mép dải a phía dải b
                    if ((b[0] - a[0]).DotProduct(u) < 0) { u = -u; g = a[0]; }
                    Func<List<Point2d>, double[]> hop = c => new[] { c.Min(z => (z - g).DotProduct(u)), c.Max(z => (z - g).DotProduct(u)), c.Min(z => (z - g).DotProduct(v)), c.Max(z => (z - g).DotProduct(v)) };
                    double[] hb = hop(b);
                    double L = hb[0];
                    if (L <= 0 || L * n.M > KC_CAU_MAX_M || Math.Abs(hb[2]) > lech || Math.Abs(hb[3] - w) > lech) continue;
                    Point2d giua = g + u * (L / 2) + v * (w / 2);
                    if (hang.Any(c => { double[] h = hop(c); return h[0] < L - lech && h[1] > lech; }) || cau.Any(c => TrongDaGiac(c, giua)) || n.Khoi.Any(k => k.Chua(giua))) continue;
                    List<double[]> tho = NetTheo(n, g, u, v, 0, L, w, lech), net = tho.Where(z => Math.Abs(z[2] - z[3]) <= lech / 4 && Math.Min(z[2], z[3]) >= -lech && Math.Max(z[2], z[3]) <= w + lech && (z[0] > lech || z[1] < L - lech)).ToList();
                    double sat = 0.005 / n.M, ngoai = 0.1 / n.M, den = 0;
                    Func<double[], double[], bool> quay = (x, y) => tho.Any(z => z[1] - z[0] <= sat && new[] { x[0], x[1], y[0], y[1] }.Any(d => Math.Abs(z[0] - d) <= sat)
                        && new[] { 2, 3 }.Any(i => (Math.Abs(z[i] - x[2]) <= sat || Math.Abs(z[i] - y[2]) <= sat) && (z[5 - i] < -ngoai || z[5 - i] > w + ngoai)));
                    foreach (double[] z in net.SelectMany(x => net.Where(y => y[2] - x[2] >= 0.0095 / n.M && y[2] - x[2] <= 0.0605 / n.M && !quay(x, y)).Select(y => new[] { Math.Max(x[0], y[0]), Math.Min(x[1], y[1]) })).Where(z => z[1] > z[0]).OrderBy(z => z[0]))
                        if (z[0] <= den + lech) den = Math.Max(den, z[1]);
                    if (den < L - lech) continue;
                    List<Point2d> q = new List<Point2d> { g, g + v * w, g + v * w + u * L, g + u * L };
                    n.Cau.Add(q); n.CauDai.Add(0); n.CauMo.Add(true); n.Kinh.Add(q); hang.Add(q);
                    n.CuaSo[q] = true; // ranh như ô kính: NhapDaiMo không được nhập hai bên
                }
            }
        }

        /// Nét lẻ chạm dải (gốc o, dọc u từ t0 tới t1, ngang v từ 0 tới w, nới sai) trong hệ của dải: { đầu, cuối theo u (đầu ≤ cuối); đầu, cuối theo v }.
        static List<double[]> NetTheo(NenKhoi n, Point2d o, Vector2d u, Vector2d v, double t0, double t1, double w, double sai)
        {
            if (n.LuoiNet == null) n.LuoiNet = new LuoiDoan(n.Net, 1 / n.M);
            Point2d[] g = { o + u * t0, o + u * t1, o + u * t0 + v * w, o + u * t1 + v * w };
            return n.LuoiNet.Tim(g.Min(q => q.X) - sai, g.Min(q => q.Y) - sai, g.Max(q => q.X) + sai, g.Max(q => q.Y) + sai).Select(i => n.Net[i]).Select(s => (s[1] - s[0]).DotProduct(u) < 0 ? new[] { s[1] - o, s[0] - o } : new[] { s[0] - o, s[1] - o })
                .Select(s => new[] { s[0].DotProduct(u), s[1].DotProduct(u), s[0].DotProduct(v), s[1].DotProduct(v) }).ToList();
        }

        /// Mẩu tường cạnh ô cửa mà ThemTuong2Net bỏ vì chân tường khác cắt nét viền còn < 0,3 m (trường học, HỌC PHẨM: mẩu 300 và 270 mm hai bên cửa sổ). Nhận khi
        /// có nét bịt đầu vẽ sẵn s, hai nét viền liền từ hai đầu s (chỗ hở chỉ được là chân tường khác tựa vào) tới một khối, và bên kia ô (≤ 3 m) có nét bịt đầu
        /// thẳng hàng cùng bề dày: không đòi nét đối diện thì mặt trong của trụ giữa hai cửa sổ cũng thành đầu tường, bắc cầu 9,3 m ngang phòng. Mẩu không dài hơn
        /// bề dày quá 5 cm thì TimNap không cho nắp mà nó lại che mất nắp của tường sau nó (khung cửa): bỏ. Lòng mẩu phải trống: có nét trong lòng là ô kính, khung cửa
        /// (karaoke SV T1: ô kính 300 mm giữa hai khung 50 mm, nhận nhầm thì sinh cầu 4,33 m và hai vùng ngoài nhà). Nét viền dài quá 0,6 m thì không phải mẩu: còn
        /// lấp ô góc của góc chữ L cách cửa 100–200 mm.
        static void MauNgan(NenKhoi n)
        {
            double m = n.M, e = 0.002 / m, sai = 0.02 / m;
            List<KhoiRan> them = new List<KhoiRan>();
            foreach (Point2d[] s in n.Net)
            {
                double w = s[0].GetDistanceTo(s[1]);
                if (w * m < KC_DAY_MIN_M || w * m > KC_DAY_MAX_M) continue;
                if ((++demKiem & 63) == 0) KiemEsc();
                Vector2d v = (s[1] - s[0]) / w;
                foreach (Vector2d u in new[] { new Vector2d(-v.Y, v.X), new Vector2d(v.Y, -v.X) })
                {
                    List<double[]> net = NetTheo(n, s[0], u, v, -3 / m, 0.6 / m, w, sai);
                    if (!net.Any(z => z[0] * m <= -0.5 && z[1] - z[0] <= sai && Math.Abs(Math.Min(z[2], z[3])) <= sai && Math.Abs(Math.Max(z[2], z[3]) - w) <= sai)) continue;
                    double ngan = double.MaxValue, L = double.MaxValue;
                    foreach (double k in new[] { 0, w })
                    {
                        double toi = 0;
                        List<double[]> vien = net.Where(z => Math.Abs(z[2] - k) <= e && Math.Abs(z[3] - k) <= e && z[0] >= -e && z[1] * m <= 0.6).OrderBy(z => z[0]).ToList();
                        foreach (double[] z in vien)
                            if (z[0] <= toi + e || n.Khoi.Any(x => x.Chua(s[0] + u * ((toi + z[0]) / 2) + v * (k > 0 ? w + e : -e)))) toi = Math.Max(toi, z[1]); else break;
                        ngan = Math.Min(ngan, vien.Where(z => z[0] <= e).Select(z => z[1]).DefaultIfEmpty(0).Max());
                        L = Math.Min(L, toi);
                    }
                    Point2d giua = s[0] + v * (w / 2);
                    if (net.Any(z => z[0] < L - sai && z[1] > sai && Math.Min(z[2], z[3]) < w - sai && Math.Max(z[2], z[3]) > sai)) continue;
                    if (ngan <= e || ngan * m >= 0.3 || L < w + 0.055 / m || n.Khoi.Concat(them).Any(x => x.Chua(giua + u * (L / 2)) || x.Chua(giua + u * (L - e)))) continue;
                    if (n.Khoi.Any(x => new[] { s[0], giua, s[1] }.Any(p => GanKhoi(x, p + u * L, 0.05 / m))))
                        them.Add(new KhoiRan(new List<List<Point2d>> { new List<Point2d> { s[0], s[0] + u * L, s[1] + u * L, s[1] } }, 1, "2net"));
                }
            }
            n.Khoi.AddRange(them);
        }

        /// Khúc tường từ má cửa tới CỘT mà ThemTuong2Net, MauNgan bỏ sót vì lớp hoàn thiện bọc cột cắt một nét viền (trường Nguyễn Huệ T2, năm phòng học cánh trái và
        /// phòng KHXH: khúc 300, 400, 1000 mm, một nét viền chạy tới cột, nét kia dừng cách cột 100, 200 mm; cả hai má đều vậy nên không cầu nào bắc qua ô 3,3 m, phòng
        /// hở ra hành lang). Nhận khi: nét bịt đầu s dày như tường; sau s ≤ 1,2 m là một cột phủ hết bề dày; một nét viền liền tới cột, nét kia ≥ 0,15 m (như TimNap);
        /// lòng khúc trống; bên kia ô có nét bịt đầu thẳng hàng cùng bề dày; TRONG Ô CÓ VẼ CỬA SỔ hoặc CỬA. Ô để trống, sảnh mở rộng không có nét cửa vẫn là ô mở.
        /// Khúc ngắn hơn bề dày + 5 cm thì vẽ lấn vào cột cho đủ chiều sâu TimNap cần.
        static void TuongTuaCot(NenKhoi n)
        {
            double m = n.M, e = 0.002 / m, sai = 0.02 / m;
            List<KhoiRan> cot = n.Khoi.Where(k => k.Loai == 2).ToList(), them = new List<KhoiRan>();
            List<Point2d[]> canh = new List<Point2d[]>();
            foreach (KhoiRan k in cot) ThemCanh(canh, k.Vong[0]);
            if (canh.Count == 0) return;
            LuoiDoan l = new LuoiDoan(canh, 1 / m);
            foreach (Point2d[] s in n.Net)
            {
                double w = s[0].GetDistanceTo(s[1]);
                if (w * m < KC_DAY_MIN_M || w * m > KC_DAY_MAX_M) continue;
                if ((++demKiem & 63) == 0) KiemEsc();
                Vector2d v = (s[1] - s[0]) / w;
                Point2d giua = s[0] + v * (w / 2);
                foreach (Vector2d u in new[] { new Vector2d(-v.Y, v.X), new Vector2d(v.Y, -v.X) })
                {
                    double? t = Tia(canh, l, null, giua, u, KC_COT_MAX_M / m, e);
                    if (!t.HasValue || t.Value * m < 0.1) continue;
                    double L = t.Value, sau = Math.Max(L, w + 0.06 / m);
                    Point2d c0 = s[0] + v * sai + u * (L + sai), g0 = giua + u * sai, g1 = giua + u * (L / 2);
                    if (!n.KhoiO(c0).Any(k => k.Loai == 2 && k.Chua(c0) && k.Chua(s[1] - v * sai + u * (L + sai)) && (sau <= L || k.Chua(giua + u * sau)))) continue;
                    if (n.KhoiO(g0).Any(k => k.Chua(g0)) || n.KhoiO(g1).Any(k => k.Chua(g1)) || them.Any(k => k.Chua(g0) || k.Chua(g1))) continue;
                    List<double[]> net = NetTheo(n, s[0], u, v, -KC_KHEP_DAI_M / m, L, w, sai);
                    if (net.Any(z => z[0] < L - sai && z[1] > sai && Math.Min(z[2], z[3]) < w - sai && Math.Max(z[2], z[3]) > sai)) continue;
                    double[] toi = new[] { 0, w }.Select(k =>
                    {
                        double x = 0;
                        foreach (double[] z in net.Where(z => Math.Abs(z[2] - k) <= e && Math.Abs(z[3] - k) <= e && z[1] > e).OrderBy(z => z[0])) if (z[0] <= x + e) x = Math.Max(x, z[1]); else break;
                        return x;
                    }).ToArray();
                    if (toi.Max() < L - e || toi.Min() * m < 0.15) continue;
                    double o = net.Where(z => z[0] * m <= -0.5 && z[1] - z[0] <= sai && Math.Abs(Math.Min(z[2], z[3])) <= sai && Math.Abs(Math.Max(z[2], z[3]) - w) <= sai).Select(z => -z[0]).DefaultIfEmpty(0).Min();
                    if (o <= 0) continue;
                    List<Point2d> q = new List<Point2d> { s[0], s[1], s[1] - u * o, s[0] - u * o };
                    if (LaCuaSo(n, q, true) || CoCuaO(n, q)) them.Add(new KhoiRan(new List<List<Point2d>> { new List<Point2d> { s[0], s[0] + u * sau, s[1] + u * sau, s[1] } }, 1, "2net"));
                }
            }
            n.Khoi.AddRange(them);
        }

        /// Khe giữa HAI CỘT kề nhau (khe lún; trường Nguyễn Huệ T2: 20 mm) ≤ 30 mm, đối mặt ≥ 50 mm: không phải lối đi, lấp bằng khối cột. Không lấp thì phòng KHXH thông
        /// ra ngoài nhà qua khe. Bàn và ghế giáo viên cũng cỡ cột, vẽ cách nhau 50 mm: lấp thì bàn dính vào tường, vùng thụt quanh bàn và mất một đầu báo duyệt. shortcut: chỉ khe cột - cột; khe cột - tường đã có cầu của đầu tường.
        static void KheCot(NenKhoi n)
        {
            double hep = 0.03 / n.M, mm = 0.001 / n.M;
            List<KhoiRan> cot = n.Khoi.Where(k => k.Loai == 2).OrderBy(k => k.X0).ToList(), them = new List<KhoiRan>();
            for (int i = 0; i < cot.Count; i++)
            {
                if ((i & 63) == 0) KiemEsc();
                for (int j = i + 1; j < cot.Count && cot[j].X0 <= cot[i].X1 + hep; j++)
                {
                    if (cot[j].Y0 > cot[i].Y1 + hep || cot[j].Y1 < cot[i].Y0 - hep) continue;
                    List<Point2d[]> ca = new List<Point2d[]>(), cb = new List<Point2d[]>();
                    ThemCanh(ca, cot[i].Vong[0]); ThemCanh(cb, cot[j].Vong[0]);
                    foreach (Point2d[] a in ca)
                        foreach (Point2d[] b in cb)
                        {
                            Vector2d u = (a[1] - a[0]).GetNormal(), v = new Vector2d(-u.Y, u.X), d = b[1] - b[0];
                            double h = (b[0] - a[0]).DotProduct(v), t0 = (b[0] - a[0]).DotProduct(u), t1 = (b[1] - a[0]).DotProduct(u);
                            if (Math.Abs(d.DotProduct(v)) > 0.02 * d.Length || Math.Abs(h) <= mm || Math.Abs(h) > hep) continue;
                            double x0 = Math.Max(0, Math.Min(t0, t1)), x1 = Math.Min(a[0].GetDistanceTo(a[1]), Math.Max(t0, t1));
                            if (x1 - x0 < 0.05 / n.M || n.Khoi.Concat(them).Any(k => k.Chua(a[0] + u * ((x0 + x1) / 2) + v * (h / 2)))) continue;
                            them.Add(new KhoiRan(new List<List<Point2d>> { new List<Point2d> { a[0] + u * x0, a[0] + u * x1, a[0] + u * x1 + v * h, a[0] + u * x0 + v * h } }, 2, "khe"));
                        }
                }
            }
            n.Khoi.AddRange(them);
        }

        /// Nét bậc thang (bẫy 31: nhà phố cạnh P.101, Hoàng Anh 2 T2 khu thang + ô X): dãy ≥ 4 nét song song cách đều 0,2–0,35 m (hai khe kề lệch ≤ 15 mm)
        /// không phải tường 2 nét. Nét giữa dãy có khe hai bên bằng nhau; hai nét giữa kề nhau thì cả hai và láng giềng là bậc.
        static bool[] BacThang(List<Point2d[]> ds, LuoiDoan l, double m)
        {
            bool[] kq = new bool[ds.Count];
            int[][] ke = new int[ds.Count][];
            for (int i = 0; i < ds.Count; i++)
            {
                List<KeyValuePair<int, double>> ss = SongSong(ds, l, i, 0.36 / m, 0.3 / m);
                KeyValuePair<int, double>[] hai = new[] { 1, -1 }.Select(p => ss.Where(kv => kv.Value * p > 0.001 / m).OrderBy(kv => Math.Abs(kv.Value)).FirstOrDefault()).ToArray();
                double g1 = Math.Abs(hai[0].Value) * m, g2 = Math.Abs(hai[1].Value) * m;
                if (g1 >= 0.2 && g1 <= 0.35 && g2 >= 0.2 && g2 <= 0.35 && Math.Abs(g1 - g2) <= 0.015) ke[i] = new[] { hai[0].Key, hai[1].Key };
            }
            for (int i = 0; i < ds.Count; i++)
                if (ke[i] != null && ke[i].Any(j => ke[j] != null)) { kq[i] = true; foreach (int j in ke[i]) kq[j] = true; }
            return kq;
        }

        /// Bậc thang vẽ bằng ô kín (24/12, karaoke tầng 2 thang thoát ngoài nhà 11 ô 1000 x 250): từ 3 polyline chữ nhật bằng nhau, rộng 0,2–0,35 m, dài từ 0,6 m, kề nhau ở
        /// cạnh dài (lệch ≤ 5 mm). caCot: cả ô ngắn 700 x 250 mà nền đọc là cột (b6 karaoke). Hai ô đầu dãy có hình nắp dải tường như đầu tường cụt (ô giữa DauVui đã loại): DungCau bắc cầu ngang sân tới tường xa. Khối vẫn giữ.
        static HashSet<KhoiRan> OBac(NenKhoi n, bool caCot = false)
        {
            double e = 0.005 / n.M;
            HashSet<KhoiRan> kq = new HashSet<KhoiRan>();
            // { tâm, nửa cạnh dài, nửa cạnh ngắn }
            List<KeyValuePair<KhoiRan, Vector2d[]>> o = new List<KeyValuePair<KhoiRan, Vector2d[]>>();
            foreach (KhoiRan k in n.Khoi)
            {
                if (k.Nguon != "pl" || k.Loai != 1 && !caCot || k.Vong[0].Count != 4) continue;
                List<Point2d> v = k.Vong[0];
                Vector2d a = v[1] - v[0], b = v[2] - v[1], t = a.Length > b.Length ? a : b;
                if (t == b) b = a;
                if (v[0].GetDistanceTo(v[3] + (v[1] - v[2])) > e || Math.Abs(t.GetNormal().DotProduct(b)) > e || t.Length * n.M < 0.6 || b.Length * n.M < 0.2 - 0.001 || b.Length * n.M > 0.35 + 0.001) continue;
                o.Add(new KeyValuePair<KhoiRan, Vector2d[]>(k, new[] { v[0].GetAsVector() + (v[2] - v[0]) * 0.5, t * 0.5, b * 0.5 }));
            }
            foreach (KeyValuePair<KhoiRan, Vector2d[]> x in o)
            {
                Func<int, KhoiRan> ke = phia => o.Where(y => Math.Abs(y.Value[1].Length - x.Value[1].Length) <= e && Math.Abs(y.Value[2].Length - x.Value[2].Length) <= e
                    && (y.Value[0] - x.Value[0] - x.Value[2] * (2 * phia)).Length <= e && Math.Abs(y.Value[1].DotProduct(x.Value[2].GetNormal())) <= e).Select(y => y.Key).FirstOrDefault();
                KhoiRan k1 = ke(1), k2 = ke(-1);
                if (k1 != null && k2 != null) { kq.Add(x.Key); kq.Add(k1); kq.Add(k2); }
            }
            return kq;
        }

        /// Bậc 3 nét (khối cứng 9 (b), L8 (a); nhà phố P.giặt y 10442 / 10702 / 10962): ĐÚNG 3 nét song song cách đều 0,2–0,35 m (khe lệch ≤ 15 mm), dài bằng
        /// nhau (± 50 mm), đầu thẳng hàng, mọi đầu nét chạm khối cứng (≤ 50 mm) => bậc, không ghép tường 2 nét. Ranh = nét ngoài cùng THẲNG HÀNG MẶT TƯỜNG kề
        /// (cạnh khối song song lệch ≤ 20 mm, từ đầu nét chạy tiếp ra ngoài lối ≥ 0,3 m); đúng MỘT nét ngoài như vậy mới nhận (không thì giữ cũ: chưa biết mặt
        /// lớn), ranh kéo tới hai mặt tường (tia lùi 1 mm vào dải bậc) vào n.RanhBac, dải bậc về phía kia.
        static bool[] Bac3Net(NenKhoi n, List<Point2d[]> ds, LuoiDoan l, bool[] bac)
        {
            double m = n.M, e = 0.05 / m, sat = 0.02 / m, eps = 0.0005 / m;
            bool[] kq = new bool[ds.Count];
            List<Point2d[]> canh = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(canh, v);
            if (canh.Count == 0) return kq;
            LuoiDoan lk = new LuoiDoan(canh, 1 / m);
            Func<int, double, List<KeyValuePair<int, double>>> ke = (i, phia) => SongSong(ds, l, i, 0.36 / m, 0.3 / m).Where(kv => kv.Value * phia > 0.001 / m).OrderBy(kv => Math.Abs(kv.Value)).ToList();
            Func<double, bool> khe = g => g * m >= 0.2 && g * m <= 0.35;
            // nét ngoài thẳng hàng mặt tường: ở một đầu nét có cạnh khối song song (lệch ≤ 20 mm) bắt đầu sát đầu nét, chạy tiếp ra ngoài ≥ 0,3 m
            Func<Point2d[], bool> thangMat = s =>
            {
                Vector2d u0 = (s[1] - s[0]).GetNormal(), w0 = new Vector2d(-u0.Y, u0.X);
                for (int dau = 0; dau < 2; dau++)
                {
                    Point2d p = s[dau];
                    Vector2d o = dau == 0 ? -u0 : u0;
                    foreach (int j in lk.Tim(p.X - 0.4 / m, p.Y - 0.4 / m, p.X + 0.4 / m, p.Y + 0.4 / m))
                    {
                        Point2d[] c = canh[j];
                        Vector2d dc = c[1] - c[0];
                        if (dc.Length <= 0 || Math.Abs(dc.X * u0.Y - dc.Y * u0.X) / dc.Length > 0.035) continue;
                        if (Math.Abs((c[0] - p).DotProduct(w0)) > sat || Math.Abs((c[1] - p).DotProduct(w0)) > sat) continue;
                        double t0 = (c[0] - p).DotProduct(o), t1 = (c[1] - p).DotProduct(o);
                        if (Math.Min(t0, t1) <= e && Math.Max(t0, t1) >= 0.3 / m) return true;
                    }
                }
                return false;
            };
            for (int i = 0; i < ds.Count; i++)
            {
                if (bac[i] || kq[i]) continue;
                List<KeyValuePair<int, double>> k1 = ke(i, 1), k2 = ke(i, -1);
                if (k1.Count == 0 || k2.Count == 0) continue;
                int a = k1[0].Key, b = k2[0].Key;
                double g1 = Math.Abs(k1[0].Value), g2 = Math.Abs(k2[0].Value);
                if (!khe(g1) || !khe(g2) || Math.Abs(g1 - g2) * m > 0.015 || bac[a] || bac[b] || kq[a] || kq[b]) continue;
                // ĐÚNG 3: phía ngoài nét a / b không còn nét kế cách 0,2–0,35 m (≥ 4 nét là thang)
                Func<int, int, bool> conNua = (x, trong) =>
                {
                    List<KeyValuePair<int, double>> ss = SongSong(ds, l, x, 0.36 / m, 0.3 / m);
                    double sTrong = ss.Where(kv => kv.Key == trong).Select(kv => Math.Sign(kv.Value)).FirstOrDefault();
                    return sTrong == 0 || ss.Any(kv => kv.Key != trong && Math.Sign(kv.Value) == -sTrong && khe(Math.Abs(kv.Value)));
                };
                if (conNua(a, i) || conNua(b, i)) continue;
                Point2d[][] ba = { ds[a], ds[i], ds[b] };
                Vector2d u = (ds[i][1] - ds[i][0]).GetNormal();
                double i0 = Math.Min(ds[i][0].GetAsVector().DotProduct(u), ds[i][1].GetAsVector().DotProduct(u)), i1 = Math.Max(ds[i][0].GetAsVector().DotProduct(u), ds[i][1].GetAsVector().DotProduct(u));
                if (ba.Any(s => Math.Abs(Math.Min(s[0].GetAsVector().DotProduct(u), s[1].GetAsVector().DotProduct(u)) - i0) > e || Math.Abs(Math.Max(s[0].GetAsVector().DotProduct(u), s[1].GetAsVector().DotProduct(u)) - i1) > e)) continue;
                if (ba.Any(s => s.Any(p => !n.Khoi.Any(k => GanKhoi(k, p, e))))) continue;
                bool fa = thangMat(ds[a]), fb = thangMat(ds[b]);
                if (fa == fb) continue;
                Point2d[] f = fa ? ds[a] : ds[b];
                Vector2d uf = (f[1] - f[0]).GetNormal(), sd = new Vector2d(-uf.Y, uf.X);
                Point2d g = f[0] + (f[1] - f[0]) * 0.5;
                if ((ds[i][0] - g).DotProduct(sd) < 0) sd = -sd; // phía dải bậc
                double nua = f[0].GetDistanceTo(f[1]) / 2 + 0.1 / m;
                Point2d o1 = g + sd * (0.001 / m);
                double? t0 = Tia(canh, lk, null, o1, -uf, nua, eps), t1 = Tia(canh, lk, null, o1, uf, nua, eps);
                if (!t0.HasValue || !t1.HasValue) continue;
                n.RanhBac.Add(new[] { g - uf * t0.Value, g + uf * t1.Value });
                kq[i] = kq[a] = kq[b] = true;
            }
            return kq;
        }

        /// Vế thang: nhóm nét bậc (BacThang) dài 0,3–3 m song song kề nhau (≤ 0,36 m, chồng ≥ 0,3 m), ≥ 4 bậc; mỗi vế {ux, uy, a0, a1, T0, T1}: u phương
        /// bậc, t = (-uy, ux) phương vế, a0..a1 bề ngang bậc (chiếu lên u), T0..T1 từ bậc đầu tới bậc cuối (chiếu lên t). BacThang nhận cả dãy nét tường
        /// dài cách đều (Hoàng Gia T1: nét dọc hành lang 18,5 m) nên vế loại bậc > 3 m.
        static List<double[]> VeThang(List<Point2d[]> ds, bool[] bac, LuoiDoan l, double m)
        {
            List<double[]> kq = new List<double[]>();
            bool[] da = new bool[ds.Count];
            Func<int, bool> bacVe = i => bac[i] && ds[i][0].GetDistanceTo(ds[i][1]) * m <= 3;
            for (int g = 0; g < ds.Count; g++)
            {
                if (!bacVe(g) || da[g]) continue;
                List<int> ve = new List<int> { g };
                da[g] = true;
                for (int h = 0; h < ve.Count; h++)
                    foreach (KeyValuePair<int, double> kv in SongSong(ds, l, ve[h], 0.36 / m, 0.3 / m))
                        if (bacVe(kv.Key) && !da[kv.Key]) { da[kv.Key] = true; ve.Add(kv.Key); }
                if (ve.Count < 4) continue;
                Point2d[] dai = ve.Select(i => ds[i]).OrderByDescending(s => s[0].GetDistanceTo(s[1])).First();
                Vector2d u = (dai[1] - dai[0]).GetNormal();
                List<Point2d> dd = ve.SelectMany(i => ds[i]).ToList();
                kq.Add(new[] { u.X, u.Y, dd.Min(q => q.X * u.X + q.Y * u.Y), dd.Max(q => q.X * u.X + q.Y * u.Y), dd.Min(q => q.Y * u.X - q.X * u.Y), dd.Max(q => q.Y * u.X - q.X * u.Y) });
            }
            return kq;
        }

        /// Nét dọc vế (đường đi, nét giữa vế; nhà phố T1 đường đi y 12692 + mép vế cách 350 mm thành tường 2 nét giả): song song phương vế (≤ 2°),
        /// nằm hẳn trong bề ngang bậc (cách đầu bậc ≥ 0,15 m), chồng dãy bậc ≥ 0,3 m, không chạy quá hai đầu vế 1 m (nét dài xuyên qua vế: kích thước,
        /// tường, Hoàng Gia T1). Mép vế, tay vịn sát đầu bậc (karaoke HA1 L1 cách 50 mm quanh giếng thang) không tính.
        static bool NetDocVe(List<double[]> ve, Point2d[] s, double m)
        {
            Vector2d d = s[1] - s[0];
            double L = d.Length, e = 0.15 / m;
            if (L <= 0) return false;
            foreach (double[] v in ve)
            {
                if (Math.Abs(d.X * v[0] + d.Y * v[1]) / L > 0.035) continue;
                double u0 = s[0].X * v[0] + s[0].Y * v[1], u1 = s[1].X * v[0] + s[1].Y * v[1];
                if (Math.Min(u0, u1) < v[2] + e || Math.Max(u0, u1) > v[3] - e) continue;
                double t0 = s[0].Y * v[0] - s[0].X * v[1], t1 = s[1].Y * v[0] - s[1].X * v[1];
                if (Math.Min(t0, t1) < v[4] - 1 / m || Math.Max(t0, t1) > v[5] + 1 / m) continue;
                if (Math.Min(Math.Max(t0, t1), v[5]) - Math.Max(Math.Min(t0, t1), v[4]) >= 0.3 / m) return true;
            }
            return false;
        }

        /// Một phía của mặt f là dãy bậc: phủ ≥ 90 % bề ngang, cách không quá một bước (0,36 m, số của BacThang), f sâu không quá bề ngang (số của BuongHaiVe): hình của chiếu nghỉ.
        static bool SatBac(NenKhoi n, List<Point2d> f)
        {
            double m = n.M, e = 0.005 / m;
            return n.Bac.Any(s =>
            {
                Vector2d u = (s[1] - s[0]).GetNormal(), v = new Vector2d(-u.Y, u.X);
                Func<IEnumerable<Point2d>, Vector2d, double[]> tam = (ds, w) => new[] { ds.Min(p => (p - s[0]).DotProduct(w)), ds.Max(p => (p - s[0]).DotProduct(w)) };
                double[] fu = tam(f, u), fv = tam(f, v);
                double ngang = fu[1] - fu[0];
                int phia = fv[1] <= e ? 1 : fv[0] >= -e ? -1 : 0; // bậc s ở phía nào của mặt
                if (phia == 0 || (phia > 0 ? -fv[1] : fv[0]) > 0.36 / m || fv[1] - fv[0] > ngang) return false;
                double mep = phia > 0 ? fv[1] : fv[0];
                List<Point2d> b = n.Bac.Where(t => t.All(p => { double d = ((p - s[0]).DotProduct(v) - mep) * phia; return d >= -e && d <= 0.36 / m; })).SelectMany(t => t).ToList();
                if (b.Count == 0) return false;
                double[] bu = tam(b, u);
                return Math.Min(bu[1], fu[1]) - Math.Max(bu[0], fu[0]) >= 0.9 * ngang;
            });
        }

        /// Chiếu nghỉ bị nét tay vịn sát bậc đầu cắt rời khỏi buồng thang (26/12, nhà ở xã hội tầng 2: 4,89): mặt f không chữ, SatBac, và mọi miệng không cửa từ 0,6 m (số của OBac; hẹp hơn là khe tường vẽ hở) của nó đều mở ra mặt có nét bậc không thành vùng (vung: các vùng đang có). Nhiều nhất một cửa có cánh: chính cửa của buồng thang. Kho, WC gầm thang có tường kín quanh nên không có miệng; sảnh mở ra hành lang thì giữ.
        static bool LaChieuNghi(NenKhoi n, List<Point2d> f, List<List<Point2d>> vung)
        {
            double m = n.M, e = 0.005 / m;
            if (n.Chu.Any(c => TrongDaGiac(f, c.Key)) || !SatBac(n, f)) return false;
            List<Point2d> f0 = MatNhoNhat(n.Mat, DiemTrongMat(f)) ?? f; // miệng dò trên mặt gốc, f đã làm gọn
            bool mo = false;
            foreach (List<Point2d> q in n.Cau)
            {
                if (q[1].GetDistanceTo(q[2]) * m < 0.6) continue;
                Point2d g1 = q[1] + (q[2] - q[1]) * 0.5, g2 = q[3] + (q[0] - q[3]) * 0.5;
                if (CachVong(f0, g1) > e) { Point2d t = g1; g1 = g2; g2 = t; }
                if (g1 == g2 || CachVong(f0, g1) > e || CoCuaO(n, q)) continue;
                Point2d p = g2 + (g2 - g1).GetNormal() * e;
                List<Point2d> kia = MatNhoNhat(n.Mat, p);
                if (kia == null || vung.Any(z => TrongDaGiac(z, p)) || !n.Bac.Any(s => TrongDaGiac(kia, s[0] + (s[1] - s[0]) * 0.5))) return false;
                mo = true;
            }
            return mo && QuaCuaCanh(n, f0, n.Mat.Where(g => Math.Abs(DienTichDaGiac(g)) * m * m >= 1).ToList()).Distinct().Count() < 2; // cửa mở vào từ hai phòng là sảnh (cửa ra ngoài nhà không đếm được)
        }

        /// Luật 8(i) (người dùng 15/12, nhà phố T1 P.101 8,30): phòng mở thẳng ra khu thang dưới khoảng thông tầng / tầng lửng => ranh = nét bậc gần mũi
        /// tên nhất kéo tới hai tường, khu thang không vùng ở tầng này. Dấu hiệu máy (phong_vung.md khối cứng 8 (i), ĐỀ XUẤT 16/12, chờ câu (m)): mũi tên ở
        /// MỘT đầu vế (đầu trên); nét bậc đầu trên kéo hai phía chạm khối / cầu ≤ 6 m, phía ngoài là sàn trống; nét đứt (mép sàn tầng trên) song song cách
        /// ≤ 0,5 m phủ ≥ 80 % ranh, không kéo quá ranh 0,4 m (trục); khu thang là khoang (từ ranh vào chạm tường trong dài vế + 1,5 m, hai bên chạm tường)
        /// không dấu X. Ranh vào n.RanhThang; tâm vế + diện tích tối đa vào n.KhoangThang (MatKhoiCung bỏ mặt khoang).
        static void KhoangThang(NenKhoi n)
        {
            if (n.Ve.Count == 0 || n.NetDut.Count == 0) return;
            double m = n.M, eps = 0.0005 / m, e = 0.01 / m;
            List<Point2d[]> canh = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(canh, v);
            foreach (List<Point2d> c in n.Cau) ThemCanh(canh, c);
            if (canh.Count == 0) return;
            LuoiDoan l = new LuoiDoan(canh, 1 / m);
            Func<Point2d, bool> dac = p => n.Khoi.Any(k => k.Chua(p)) || n.Cau.Any(c => TrongDaGiac(c, p));
            List<Point2d[]> dut = n.NetDut.Where(s => s[0].GetDistanceTo(s[1]) * m >= 0.3).ToList();
            foreach (double[] v in n.Ve)
            {
                Vector2d u = new Vector2d(v[0], v[1]), t = new Vector2d(-v[1], v[0]);
                Func<Point2d, double> fu = q => q.X * u.X + q.Y * u.Y, ft = q => q.X * t.X + q.Y * t.Y;
                Func<double, double, Point2d> P = (a, b) => new Point2d(0, 0) + u * a + t * b;
                double a0 = v[2], a1 = v[3], T0 = v[4], T1 = v[5], chay = T1 - T0;
                // mũi tên: nét ngắn 0,05–0,4 m xiên 15–75° so phương vế, hai chiều xiên, trong bề ngang bậc, cách nét bậc đầu ≤ 0,5 m
                Func<double, bool> coTen = dau =>
                {
                    int cong = 0, tru = 0;
                    foreach (Point2d[] s in n.Net)
                    {
                        Vector2d d = s[1] - s[0];
                        double L = d.Length;
                        if (L * m < 0.05 || L * m > 0.4) continue;
                        if (new[] { s[0], s[1] }.Any(q => fu(q) < a0 - e || fu(q) > a1 + e || Math.Abs(ft(q) - dau) > 0.5 / m)) continue;
                        double c = Math.Abs(d.DotProduct(t)) / L;
                        if (c < 0.259 || c > 0.966) continue;
                        if (d.DotProduct(t) * d.DotProduct(u) > 0) cong++; else tru++;
                    }
                    return cong > 0 && tru > 0;
                };
                bool ten0 = coTen(T0), ten1 = coTen(T1);
                if (ten0 == ten1) continue;
                double Td = ten0 ? T0 : T1, sg = ten0 ? -1 : 1; // sg * t: từ đầu trên ra phía phòng
                Vector2d w = t * sg;
                double giua = (a0 + a1) / 2, nua = (a1 - a0) / 2 + 6 / m;
                double? ta = Tia(canh, l, null, P(giua, Td), -u, nua, eps), tb = Tia(canh, l, null, P(giua, Td), u, nua, eps);
                if (!ta.HasValue || !tb.HasValue) continue;
                double r0 = giua - ta.Value, r1 = giua + tb.Value, dr = r1 - r0;
                if (new[] { 0.25, 0.5, 0.75 }.Any(f => dac(P(r0 + dr * f, Td) + w * (0.5 / m)))) continue; // phía phòng phải là sàn trống
                // nét đứt mép sàn tầng trên: MỘT nét đứt duy nhất song song bậc ngang qua khoang trong 1,5 m quanh đầu trên (nhiều nét = bậc vẽ khuất
                // phía trên phòng / kho dưới thang: Hoàng Anh 2 T1 thang CT3), cách nét bậc đầu trên ≤ 0,5 m, phủ ≥ 80 % ranh; trục kéo quá ranh 0,4 m bỏ qua
                List<double> viTri = new List<double>();
                double phu = 0;
                foreach (Point2d[] s in dut)
                {
                    Vector2d d = s[1] - s[0];
                    double L = d.Length, fm = (ft(s[0]) + ft(s[1])) / 2;
                    if (Math.Abs(d.DotProduct(t)) / L > 0.035 || Math.Abs(fm - Td) > 1.5 / m) continue;
                    double s0 = Math.Min(fu(s[0]), fu(s[1])), s1 = Math.Max(fu(s[0]), fu(s[1])), chung = Math.Min(s1, r1) - Math.Max(s0, r0);
                    if (s0 < r0 - 0.4 / m || s1 > r1 + 0.4 / m || chung < 0.5 * dr) continue;
                    if (!viTri.Any(x => Math.Abs(x - fm) <= 0.02 / m)) viTri.Add(fm);
                    if (Math.Abs(fm - Td) <= 0.5 / m) phu += chung;
                }
                if (viTri.Count != 1 || phu < 0.8 * dr) continue;
                // khoang: từ ranh vào theo phương vế chạm tường trong dài vế + 1,5 m; hai bên khoang chạm tường
                double D = 0;
                bool kin = true;
                foreach (double f in new[] { 0.25, 0.5, 0.75 })
                {
                    double? h = Tia(canh, l, null, P(r0 + dr * f, Td), -w, chay + 1.5 / m, eps);
                    if (!h.HasValue) { kin = false; break; }
                    D = Math.Max(D, h.Value);
                }
                if (!kin) continue;
                foreach (double f in new[] { 0.25, 0.5, 0.75 })
                {
                    Point2d q = P(giua, Td) - w * (D * f);
                    double? h0 = Tia(canh, l, null, q, -u, ta.Value + 0.5 / m, eps), h1 = Tia(canh, l, null, q, u, tb.Value + 0.5 / m, eps);
                    if (!h0.HasValue || !h1.HasValue) { kin = false; break; }
                }
                if (!kin) continue;
                // dấu X trong khoang (ô thông tầng ở tầng này = tầng trên cùng của khoảng thông tầng: luật 8d / L5 (b) giữ vùng)
                double cheo = Math.Sqrt(dr * dr + D * D);
                int xc = 0, xt = 0;
                foreach (Point2d[] s in n.Net.Concat(n.NetDut))
                {
                    Vector2d d = s[1] - s[0];
                    double L = d.Length;
                    if (L < 0.5 * cheo) continue;
                    if (new[] { s[0], s[1] }.Any(q => fu(q) < r0 - 0.3 / m || fu(q) > r1 + 0.3 / m || (ft(q) - Td) * sg > 0.3 / m || (ft(q) - Td) * sg < -D - 0.3 / m)) continue;
                    double c = Math.Abs(d.DotProduct(t)) / L;
                    if (c < 0.342 || c > 0.94) continue;
                    if (d.DotProduct(t) * d.DotProduct(u) > 0) xc++; else xt++;
                }
                if (xc > 0 && xt > 0) continue;
                n.RanhThang.Add(new[] { P(r0, Td), P(r1, Td) });
                n.KhoangThang.Add(new KeyValuePair<Point2d, double>(P(giua, (T0 + T1) / 2), 1.3 * dr * D + 1 / (m * m)));
            }
        }

        /// Đường cắt thang (luật 8(h), bẫy 53): polyline hở ≥ 5 đỉnh, đoạn đầu và đoạn cuối (mỗi đoạn ≥ 0,2 m) nằm trên dây cung (lệch ≤ 10 mm), dây
        /// 0,6–6 m, đỉnh giữa lệch khỏi dây ≤ 0,4 m và có đỉnh lệch ≥ 30 mm (zigzag). shortcut: chỉ polyline; đường cắt vẽ bằng LINE rời chưa nhận.
        static bool DuongCatThang(List<Point2d> d, double m)
        {
            int c = d.Count;
            if (c < 5) return false;
            Point2d[] day = { d[0], d[c - 1] };
            double L = day[0].GetDistanceTo(day[1]) * m, lech = 0;
            if (L < 0.6 || L > 6 || d[0].GetDistanceTo(d[1]) * m < 0.2 || d[c - 2].GetDistanceTo(d[c - 1]) * m < 0.2) return false;
            if (CachDoan(day, d[1]) * m > 0.01 || CachDoan(day, d[c - 2]) * m > 0.01) return false;
            for (int i = 2; i < c - 2; i++) lech = Math.Max(lech, CachDoan(day, d[i]) * m);
            return lech >= 0.03 && lech <= 0.4;
        }

        /// Luật 8(h) (người dùng 15/12; karaoke HA1 T1 phòng KT nước 9,52, thang CT2, bẫy 53): thang vẽ có mặt cắt (đường cắt zigzag) nằm trong phòng
        /// => vế thang không phải khối cứng, vùng phòng phủ qua vế tới mặt tường, L7 không khoét (n.ThangCat). Vế = dãy bậc (BacThang trên nét rời
        /// ≥ 0,3 m + cạnh khối polyline mỏng 0,2–0,35 m: bậc vẽ polyline kín) có bậc cách đường cắt ≤ 0,36 m; hộp vế = bề dài bậc × từ đường cắt tới
        /// bậc xa nhất. Bỏ: khối polyline mỏng, chấm đầu thang (cột ≤ 0,3 m) và nét rời trong hộp, nét cốn dọc vế chạm đường cắt; cốn là đuôi dải tường
        /// (cạnh đầu nằm trên đường cắt) thì xén bán đảo đó về đầu xa của hộp (mặt tường). Mép bậc đầu xa (chân thang) thành ranh mặt (n.RanhThang):
        /// CT2 chân thang ở dải 1 m phía trên phòng, không tường ngăn; ranh chỉ khép khi hai đầu chạm khối, chân thang giữa phòng thì không chẻ.
        static void ThangMatCat(NenKhoi n)
        {
            double m = n.M, e = 0.01 / m, buoc = 0.36 / m, con = 0.35 / m;
            foreach (Point2d[] c in n.CatThang)
            {
                Func<Point2d, double> cachCat = q => Enumerable.Range(0, c.Length - 1).Min(i => CachDoan(new[] { c[i], c[i + 1] }, q));
                double cx0 = c.Min(q => q.X) - 6 / m, cy0 = c.Min(q => q.Y) - 6 / m, cx1 = c.Max(q => q.X) + 6 / m, cy1 = c.Max(q => q.Y) + 6 / m;
                Func<Point2d[], bool> gan = s => Math.Max(s[0].X, s[1].X) >= cx0 && Math.Min(s[0].X, s[1].X) <= cx1 && Math.Max(s[0].Y, s[1].Y) >= cy0 && Math.Min(s[0].Y, s[1].Y) <= cy1;
                List<KhoiRan> plMong = n.Khoi.Where(k => k.Nguon == "pl" && k.Loai == 1 && k.Vong.Count == 1 && k.Vong[0].Count == 4 && k.X1 >= cx0 && k.X0 <= cx1 && k.Y1 >= cy0 && k.Y0 <= cy1).Where(k =>
                {
                    double w = Math.Min(k.Vong[0][0].GetDistanceTo(k.Vong[0][1]), k.Vong[0][1].GetDistanceTo(k.Vong[0][2])) * m;
                    return w >= 0.2 && w <= 0.35;
                }).ToList();
                List<Point2d[]> ds = n.Net.Where(s => s[0].GetDistanceTo(s[1]) * m >= 0.3 && gan(s)).ToList();
                foreach (KhoiRan k in plMong)
                    for (int i = 0; i < 4; i++) { Point2d[] s = { k.Vong[0][i], k.Vong[0][(i + 1) % 4] }; if (s[0].GetDistanceTo(s[1]) * m >= 0.3) ds.Add(s); }
                if (ds.Count < 4) continue;
                LuoiDoan l = new LuoiDoan(ds, 1 / m);
                bool[] bac = BacThang(ds, l, m);
                bool[] da = new bool[ds.Count];
                for (int g = 0; g < ds.Count; g++)
                {
                    if (!bac[g] || da[g] || new[] { ds[g][0], ds[g][1], ds[g][0] + (ds[g][1] - ds[g][0]) * 0.5 }.All(q => cachCat(q) > buoc)) continue;
                    // dãy bậc: lan qua bậc song song kề (≤ 0,36 m, chồng ≥ 0,3 m)
                    List<int> ve = new List<int> { g };
                    da[g] = true;
                    for (int h = 0; h < ve.Count; h++)
                        foreach (KeyValuePair<int, double> kv in SongSong(ds, l, ve[h], buoc, 0.3 / m))
                            if (bac[kv.Key] && !da[kv.Key]) { da[kv.Key] = true; ve.Add(kv.Key); }
                    Point2d[] dai = ve.Select(i => ds[i]).OrderByDescending(s => s[0].GetDistanceTo(s[1])).First();
                    Vector2d u = (dai[1] - dai[0]).GetNormal(), t = new Vector2d(-u.Y, u.X);
                    Func<Point2d, double> fu = q => q.X * u.X + q.Y * u.Y, ft = q => q.X * t.X + q.Y * t.Y;
                    List<Point2d> dd = ve.SelectMany(i => ds[i]).ToList();
                    Point2d tamCat = c[0] + (c[c.Length - 1] - c[0]) * 0.5;
                    if (ft(tamCat) > (dd.Min(ft) + dd.Max(ft)) / 2) { t = t.Negate(); ft = q => q.X * t.X + q.Y * t.Y; } // t: từ đường cắt tới đầu xa
                    double a0 = dd.Min(fu), a1 = dd.Max(fu), T1 = dd.Max(ft), T0 = dd.Min(ft), b0 = T0;
                    for (int i = 0; i + 1 < c.Length; i++)
                    {
                        int so = Math.Max(1, (int)(c[i].GetDistanceTo(c[i + 1]) / e));
                        for (int z = 0; z <= so; z++) { Point2d q = c[i] + (c[i + 1] - c[i]) * ((double)z / so); if (fu(q) >= a0 - con && fu(q) <= a1 + con) T0 = Math.Min(T0, ft(q)); }
                    }
                    Func<Point2d, double, bool> trongVe = (q, nb) => fu(q) >= a0 - nb && fu(q) <= a1 + nb && ft(q) >= T0 - e && ft(q) <= T1 + e;
                    // Phòng ở SƯỜN thang (karaoke CT2: vế 0,9 m trong phòng rộng 2,8 m): ít nhất một bên vế còn ≥ 0,6 m sàn trống ở 1/4, 1/2, 3/4 dãy bậc
                    // (bỏ qua cốn: khối có cạnh nằm trên đường cắt, nét dọc chạm đường cắt). Hai bên đều là tường / nét dọc (buồng thang Hoàng Anh 2 T1 CT2,
                    // khu thang 2 vế nhà phố có tường giữa hai vế) => không áp 8(h), giữ như cũ (L7 / buồng thang xử lý).
                    HashSet<KhoiRan> conK = new HashSet<KhoiRan>(n.Khoi.Where(k => k.Loai == 1 && k.X1 >= cx0 && k.X0 <= cx1 && k.Y1 >= cy0 && k.Y0 <= cy1
                        && k.Vong.Any(v => v.Where((q, i) => cachCat(q) <= e && cachCat(v[(i + 1) % v.Count]) <= e && trongVe(q + (v[(i + 1) % v.Count] - q) * 0.5, con)).Any())));
                    Func<double, bool> moBen = sg => new[] { 0.25, 0.5, 0.75 }.All(f =>
                    {
                        double tt = b0 + (T1 - b0) * f, f0 = sg < 0 ? a0 : a1, f1 = f0 + sg * 0.6 / m;
                        Point2d p0 = new Point2d(0, 0) + u * f0 + t * tt;
                        Func<Point2d, bool> vaoKhoi = q => n.Khoi.Any(k => !conK.Contains(k) && q.X >= k.X0 && q.X <= k.X1 && q.Y >= k.Y0 && q.Y <= k.Y1 && k.Chua(q));
                        for (int z = 1; z <= 30; z++) if (vaoKhoi(p0 + u * (sg * 0.02 / m * z))) return false;
                        if (n.Net.Any(s => Math.Abs(fu(s[1]) - fu(s[0])) <= e && cachCat(s[0]) > e && cachCat(s[1]) > e
                            && (fu(s[0]) - f0) * sg > e && (fu(s[0]) - f1) * sg < 0 && tt >= Math.Min(ft(s[0]), ft(s[1])) && tt <= Math.Max(ft(s[0]), ft(s[1])))) return false;
                        // sàn phòng phải có tường bao (≤ 15 m); không chạm khối nào = khoảng trống ngoài nhà / mép sàn (Hoàng Anh 2 T1 CT2 bên trái)
                        for (int z = 13; z <= 300; z++) if (vaoKhoi(p0 + u * (sg * 0.05 / m * z))) return true;
                        return false;
                    });
                    if (!moBen(-1) && !moBen(1)) continue;
                    n.Net.RemoveAll(s => cachCat(s[0]) <= e && cachCat(s[1]) <= e); // nét của chính đường cắt
                    n.Khoi.RemoveAll(k => (plMong.Contains(k) && k.Vong[0].All(q => trongVe(q, e)))
                        || (k.Loai == 2 && Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * m <= 0.3 && trongVe(new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2), e)));
                    n.Net.RemoveAll(s => (trongVe(s[0], e) && trongVe(s[1], e))
                        || (Math.Abs(fu(s[1]) - fu(s[0])) <= e && (cachCat(s[0]) <= e || cachCat(s[1]) <= e) && trongVe(s[0], con) && trongVe(s[1], con)));
                    // cốn là đuôi dải tường: cạnh đầu nằm trên đường cắt => xén bán đảo về đầu xa T1 (mặt tường)
                    for (int ik = 0; ik < n.Khoi.Count; ik++)
                    {
                        KhoiRan k = n.Khoi[ik];
                        if (k.Loai != 1 || k.X1 < cx0 || k.X0 > cx1 || k.Y1 < cy0 || k.Y0 > cy1) continue;
                        List<List<Point2d>> vong = k.Vong.ToList();
                        bool doi = false;
                        for (int vi = 0, lan = 0; vi < vong.Count; vi++)
                        {
                            List<Point2d> v = vong[vi];
                            int N = v.Count;
                            for (int i = 0; i < N; i++)
                            {
                                int i1 = (i + 1) % N;
                                if (v[i].GetDistanceTo(v[i1]) <= e || cachCat(v[i]) > e || cachCat(v[i1]) > e || !trongVe(v[i] + (v[i1] - v[i]) * 0.5, con)) continue;
                                int j = i, kk = i1, di = 0;
                                while (ft(v[j]) < T1 - e && di++ < 10) j = (j - 1 + N) % N;
                                while (ft(v[kk]) < T1 - e && di++ < 20) kk = (kk + 1) % N;
                                int jn = (j + 1) % N, kp = (kk - 1 + N) % N;
                                if (ft(v[j]) < T1 - e || ft(v[kk]) < T1 - e || j == kk) continue;
                                Point2d A = v[jn] + (v[j] - v[jn]) * ((T1 - ft(v[jn])) / (ft(v[j]) - ft(v[jn])));
                                Point2d B = v[kp] + (v[kk] - v[kp]) * ((T1 - ft(v[kp])) / (ft(v[kk]) - ft(v[kp])));
                                bool hep = A.GetDistanceTo(B) <= 0.4 / m;
                                for (int z = jn; hep && z != kk; z = (z + 1) % N) hep = trongVe(v[z], con);
                                if (!hep) continue;
                                List<Point2d> moi = new List<Point2d>();
                                for (int z = kk; ; z = (z + 1) % N) { moi.Add(v[z]); if (z == j) break; }
                                moi.Add(A); moi.Add(B);
                                vong[vi] = GonVong(moi, 0.0005 / m);
                                doi = true;
                                if (++lan < 4) vi--; // vòng vừa xén: soát lại (cốn hai bên vế cùng một vòng)
                                break;
                            }
                        }
                        if (doi) n.Khoi[ik] = new KhoiRan(vong, k.Loai, k.Nguon) { Mong = k.Mong, Canh = k.Canh };
                    }
                    Point2d[] goc4 = { new Point2d(0, 0) + u * a0 + t * T0, new Point2d(0, 0) + u * a1 + t * T0, new Point2d(0, 0) + u * a1 + t * T1, new Point2d(0, 0) + u * a0 + t * T1 };
                    n.ThangCat.Add(new[] { new Point2d(goc4.Min(q => q.X), goc4.Min(q => q.Y)), new Point2d(goc4.Max(q => q.X), goc4.Max(q => q.Y)) });
                    n.RanhThang.Add(new[] { goc4[3], goc4[2] }); // chân thang (mép bậc xa đường cắt): gầm thang là phòng, phía chân là không gian khác
                }
            }
        }

        /// Phần của cặp q (4 đỉnh: q0→q1 dọc nét, q0→q3 bề dày) nằm ngoài mọi khối đã có, đoạn ≥ 0,3 m; mỗi đầu lấn 1 bước dò (20 mm) vào khối cho khỏi hở khe.
        static List<List<Point2d>> NgoaiKhoi(NenKhoi n, List<Point2d> q, double ngan = 0.3)
        {
            double m = n.M;
            Vector2d du = q[1] - q[0], dw = (q[3] - q[0]) * 0.5;
            double L = du.Length, x0 = q.Min(z => z.X), y0 = q.Min(z => z.Y), x1 = q.Max(z => z.X), y1 = q.Max(z => z.Y);
            List<KhoiRan> gan = n.Khoi.Where(k => k.X1 >= x0 && k.X0 <= x1 && k.Y1 >= y0 && k.Y0 <= y1).ToList();
            List<List<Point2d>> kq = new List<List<Point2d>>();
            if (gan.Count == 0 || L <= 0) { kq.Add(q); return kq; }
            Vector2d u = du / L;
            int c = Math.Max(2, (int)Math.Ceiling(L * m / 0.02));
            double b = L / c;
            for (int i = 0, dau = -1; i <= c + 1; i++)
            {
                bool ngoai = i <= c && !gan.Any(k => k.Chua(q[0] + u * (i * b) + dw));
                if (ngoai && dau < 0) dau = i;
                if (ngoai || dau < 0) continue;
                double ta = Math.Max(0, (dau - 1) * b), tb = Math.Min(L, i * b);
                if ((tb - ta) * m >= ngan) kq.Add(new List<Point2d> { q[0] + u * ta, q[0] + u * tb, q[3] + u * tb, q[3] + u * ta });
                dau = -1;
            }
            return kq;
        }

        /// Mặt quanh giao điểm p của dấu X khi bỏ dải 2 nét mà một nét X cắt ngang: trên lỗ sàn không có tường, dải đó là gờ, mép sàn tầng dưới nhìn thấy qua lỗ (24/12, nhà phố
        /// tầng lửng: ô X 17 m² bị gờ chữ L chia đôi, nửa ngoài thành vùng). Dải có cửa là vách thật: giữ. Không có dải nào bị cắt: null.
        static List<Point2d> MatQuaX(NenKhoi n, Point2d[][] x, Point2d p)
        {
            double e = 0.005 / n.M, le = 1 / n.M;
            Func<KhoiRan, bool> cat = k => k.Nguon == "2net" && x.Any(s =>
            {
                Vector2d d = s[1] - s[0];
                Func<Point2d, double> phia = q => d.X * (q.Y - s[0].Y) - d.Y * (q.X - s[0].X);
                List<Point2d> v = k.Vong[0];
                return Enumerable.Range(0, v.Count).Count(i =>
                {
                    Point2d a = v[i], b = v[(i + 1) % v.Count];
                    double pa = phia(a), pb = phia(b);
                    if (pa * pb >= 0) return false;
                    double t = (a + (b - a) * (pa / (pa - pb)) - s[0]).DotProduct(d) / d.LengthSqrd;
                    return t > 0.02 && t < 0.98;
                }) >= 2;
            });
            List<KhoiRan> bo = n.Khoi.Where(k => cat(k) && !n.HopCua.Any(h => h[0] <= k.X1 + e && h[2] >= k.X0 - e && h[1] <= k.Y1 + e && h[3] >= k.Y0 - e)).ToList();
            if (bo.Count == 0) return null;
            double x0 = x.Min(s => Math.Min(s[0].X, s[1].X)) - le, y0 = x.Min(s => Math.Min(s[0].Y, s[1].Y)) - le, x1 = x.Max(s => Math.Max(s[0].X, s[1].X)) + le, y1 = x.Max(s => Math.Max(s[0].Y, s[1].Y)) + le;
            List<Point2d[]> canh = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi.Where(k => !bo.Contains(k))) foreach (List<Point2d> v in k.Vong) ThemCanh(canh, v);
            foreach (List<Point2d> c in n.Cau.Where(c => !bo.Any(k => GanKhoi(k, c[0], e) && GanKhoi(k, c[1], e)))) ThemCanh(canh, c); // cầu mọc từ dải vừa bỏ
            canh.RemoveAll(s => Math.Max(s[0].X, s[1].X) < x0 || Math.Min(s[0].X, s[1].X) > x1 || Math.Max(s[0].Y, s[1].Y) < y0 || Math.Min(s[0].Y, s[1].Y) > y1);
            double tol = 0.002 / n.M;
            return canh.Count < 3 ? null : CacMat(canh, tol, 0, chiDung: true).Select(v => BoThangHang(v, tol)).Where(v => TrongDaGiac(v, p)).OrderBy(v => Math.Abs(DienTichDaGiac(v))).FirstOrDefault();
        }

        static bool GanKhoi(KhoiRan k, Point2d p, double e)
        {
            if (p.X < k.X0 - e || p.X > k.X1 + e || p.Y < k.Y0 - e || p.Y > k.Y1 + e) return false;
            return k.Chua(p) || k.Vong.Any(v => CachVong(v, p) <= e);
        }

        // ---------- Má cửa và cầu khép ----------

        /// Góc chữ L g (hướng u) là góc HỘP BỌC CỘT ở đầu một vách cụt: trong góc có cột, sau hộp theo −u là thân vách, hai bên thân vách trống. Cả cụm là đầu tường cụt
        /// (H2, luôn khép). Hộp bọc cột ở góc phòng thì hai bên không trống: vẫn là góc phòng.
        static bool HopDauVach(NenKhoi n, Point2d[] g, Vector2d u)
        {
            Vector2d v = (g[1] - g[0]).GetNormal();
            KhoiRan k = n.Khoi.FirstOrDefault(z => z.Loai == 2 && new[] { 0.095, 0.19, 0.285 }.Any(t => z.Chua(g[0] - (u + v) * (t / n.M))));
            if (k == null) return false;
            double y0 = k.Vong[0].Min(z => (z - g[0]).DotProduct(u)), x0 = k.Vong[0].Min(z => (z - g[0]).DotProduct(v)), x1 = k.Vong[0].Max(z => (z - g[0]).DotProduct(v)), o = g[0].GetDistanceTo(g[1]);
            if (x0 + x1 > 0) return false; // cột đè lên chính nhánh này (cột lồi sát góc), không nằm trong lòng hộp
            Point2d P = g[0] + v * ((x0 + x1) / 2) + u * (y0 - o - 0.2 / n.M);
            Vector2d h = v * ((x1 - x0) / 2 + o);
            return n.Khoi.Any(z => z.Loai == 1 && z.Chua(P)) && !n.Khoi.Any(z => z.Chua(P + h) || z.Chua(P - h));
        }

        /// Góc chữ L của nắp x là góc PHÒNG: cả hai nhánh tường dài từ 1 m (không kể ô góc). Hộp kỹ thuật, hộp bọc cột, hộp PCCC nhô ra thì nhánh ngắn hơn: hai hộp so le
        /// hai bên hành lang không phải hai má (người dùng 22/12: hành lang có hộp nhô ra vẫn là một vùng liền).
        static bool GocPhong(NenKhoi n, NapTuong x)
        {
            Vector2d v = (x.G[1] - x.G[0]).GetNormal(), e = (v - x.U) * (0.005 / n.M);
            Func<Point2d, Vector2d, bool> dai = (p, h) => n.Khoi.Any(k => k.Loai == 1 && k.Chua(p) && BeNgang(k, p, h) * n.M >= 0.995);
            return dai(x.G[0] + e, x.U) && dai(x.G[0] - e, v);
        }

        /// Ô mở từ nắp x, tách ở TRỤ vẽ sẵn giữa ô (H1: trụ giữa hai cửa là má): mẩu tường quá ngắn để thành khối, dài từ 0,1 m, hai nét ngang hết bề dày ô, hai mặt có
        /// nét nối (hoặc tựa khối), mỗi bên còn ô từ 0,5 m. Trả (đa giác, là ô để trống hay có cửa); trụ, cửa sổ, khe dưới 0,5 m: sai, MatChayQua coi như tường.
        static List<KeyValuePair<List<Point2d>, bool>> TachTru(NenKhoi n, NapTuong x)
        {
            double e = 0.005 / n.M, d = x.Dai, w = x.A.GetDistanceTo(x.B), nua = 0.5 / n.M;
            Vector2d v = (x.B - x.A) / w;
            List<double[]> net = NetTheo(n, x.A, x.U, v, 0, d, w, e);
            double[] ngang = net.Where(z => z[1] - z[0] <= e && Math.Min(z[2], z[3]) <= e && Math.Max(z[2], z[3]) >= w - e && z[0] >= nua && z[0] <= d - nua).Select(z => z[0]).OrderBy(t => t).ToArray();
            Func<double, bool> haiMat = t => new[] { 0, w }.All(k => net.Any(z => Math.Abs(z[2] - k) <= e && Math.Abs(z[3] - k) <= e && z[0] <= t && z[1] >= t) || n.Khoi.Any(z => z.Chua(x.A + x.U * t + v * (k > 0 ? w + e : -e))));
            List<double> moc = new List<double> { 0 }; // ô, trụ, ô, trụ, ..., ô
            for (int i = 0; i + 1 < ngang.Length; i++)
                if ((ngang[i + 1] - ngang[i]) * n.M >= 0.1 && Enumerable.Range(0, 8).All(j => haiMat(ngang[i] + (ngang[i + 1] - ngang[i]) * (j + 0.5) / 8))) moc.AddRange(new[] { ngang[i], ngang[i + 1] });
            moc.Add(d);
            return Enumerable.Range(0, moc.Count - 1).Select(i => new { i, q = new List<Point2d> { x.A + x.U * moc[i], x.B + x.U * moc[i], x.B + x.U * moc[i + 1], x.A + x.U * moc[i + 1] } })
                .Select(z => new KeyValuePair<List<Point2d>, bool>(z.q, z.i % 2 == 0 && moc[z.i + 1] - moc[z.i] >= nua && !LaCuaSo(n, z.q, true))).ToList();
        }

        /// NapTuong(A, B, U, …): một "nắp" (đầu dải tường, TimNap) của DungCau.
        class NapTuong
        {
            public Point2d A, B;    // hai góc nắp
            public Vector2d U;      // hướng ra ngoài
            public double F;        // mép ngoài cùng của chuỗi nắp, tính từ A theo U
            public int Vui;         // DauVui; > 0: nắp lõm
            public double[] D;      // tầm tới mép xa ở A, ở B; null: không bắc cầu
            public Point2d[] G;     // góc chữ L { S, T, S + U w } (OGocL); null: đầu tường cụt
            public bool Thang;      // góc chữ L có đầu tường thẳng hàng ở bên kia, chỉ bị ô sát góc bên kia che
            public bool Rong;       // góc chữ L, chỗ hở quá 1,5 m, bên kia không phải đầu tường cụt: góc tường đối nhau vẫn là một phòng (người dùng 28/12)
            public bool HoCu;       // luật cũ (22/12) cũng để ngỏ: bên kia là mặt tường chạy qua
            public double OKia;     // bề sâu ô góc hở của góc chữ L đối diện: chỗ hở và dải trống chỉ tính tới mặt góc đó
            public bool Dac { get { return Math.Max((A - G[0]).DotProduct(U), (B - G[0]).DotProduct(U)) > 0.5 * W; } } // góc đặc (OGocDac): nắp ở mặt ngoài nhánh kia
            public KhoiRan K;       // khối có nắp này
            public NapTuong Ma;     // hộp ở cuối tường (NhoNgan): má ô cửa bên hông hộp mà TimNap không thấy (hộp vẽ liền tường, má cao quá bề dày tường); null: không cần
            public NapTuong Doi;    // góc chữ L đứng chéo bên kia lối; null: không có
            public Point2d Ngoai { get { return G[1] + (G[2] - G[0]); } } // góc lồi của góc chữ L
            public double W { get { return G[0].GetDistanceTo(G[2]); } }  // bề dày nhánh kia (chiều sâu ô góc)
            public double Dai { get { return Math.Max(D[0], D[1]); } }
            public double[] Muc { get { return G == null ? D : new[] { (A - G[0]).DotProduct(U) + D[0], (B - G[0]).DotProduct(U) + D[1] }; } } // tầm tính từ S (góc đặc: S lùi trong khối)
            public Point2d Giua(double d) { return A + (B - A) * 0.5 + U * d; }
            public List<Point2d> O(double[] d) { return new List<Point2d> { A, B, B + U * d[1], A + U * d[0] }; }
        }

        /// Tia cầu của nắp x cắt ngang một cửa sổ thật (n.CuaThat): đầu vách nhìn ra cửa sổ, hay vách chia ban công nhìn vào phòng, không phải ô mở (28/12: Hoàng Gia tầng 1, chung cư tầng 4).
        static bool QuaCuaSo(NenKhoi n, NapTuong x)
        {
            Point2d a = x.Giua(0), b = x.Giua(Math.Min(x.D[0], x.D[1]));
            return n.CuaThat.Any(q => Math.Abs((q[1] - q[0]).GetNormal().DotProduct(x.U)) < 0.5 && new[] { 0, 2 }.Any(i => CatNhau(a, b, new[] { q[i], q[i + 1] })));
        }

        /// Dựng cầu từ mọi nắp dải tường: quét theo phương dải (3 tia: hai mép + giữa) tới cạnh khối cứng gần nhất trong 15 m. Cầu ngắn xét trước;
        /// cầu đã dựng chặn tia của cầu sau, nắp nằm sát cầu đã có (giữa nắp lấn vào cầu) thì bỏ: hai má thẳng hàng chỉ một cầu; đầu tường WC
        /// đâm vào ô cửa Dw (file mẫu) không bắc ngang phòng.
        static void DungCau(NenKhoi n)
        {
            double m = n.M;
            List<Point2d[]> canh = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(canh, v);
            if (canh.Count == 0) return;
            LuoiDoan l = new LuoiDoan(canh, 1 / m);
            double xa = KC_CAU_MAX_M / m, eps = 0.0005 / m;
            List<NapTuong> nap = new List<NapTuong>();
            HashSet<KhoiRan> oBac = OBac(n);
            List<KhoiRan> hopGoc = n.Khoi.Where(k => k.Nguon == "hop" || k.Nguon == "goc").ToList();
            foreach (KhoiRan k in n.Khoi)
            {
                if (k.Loai != 1 || oBac.Contains(k)) continue;
                foreach (List<Point2d> v in k.Vong)
                    foreach (KeyValuePair<int[], Vector2d> t in TimNap(k, v, m))
                    {
                        if ((++demKiem & 63) == 0) KiemEsc();
                        NapTuong x = new NapTuong { A = v[t.Key[0]], B = v[t.Key[1]], U = t.Value, K = k };
                        if (hopGoc.Any(k2 => GanKhoi(k2, x.A, 0.002 / m) && GanKhoi(k2, x.B, 0.002 / m))) continue; // thành hộp đặc (HopDac), không phải đầu tường
                        for (int q = t.Key[0]; ; q = (q + 1) % v.Count) { x.F = Math.Max(x.F, (v[q] - x.A).DotProduct(x.U)); if (q == t.Key[1]) break; }
                        // thử ngoài mép xa nhất của nắp (khấc cong khung cửa: giữa dây cung nằm trong bản sao khối của chính má cửa, như TimNap)
                        Point2d ra = x.Giua(x.F - (x.B - x.A).DotProduct(x.U) / 2 + 0.001 / m); // nắp vát: giữa nắp không ở mức A
                        if (n.KhoiO(ra).Any(k2 => k2.Chua(ra))) continue; // đầu tường tựa vào khối khác (tường WC chạm mặt tường phòng): không phải ô mở
                        if (TuaMat(n, k, x.A, x.B)) continue;
                        x.Vui = DauVui(n, k, x.A, x.B, x.U);
                        if (x.Vui != 2) x.D = TiaCau(canh, l, null, x, xa, eps);
                        if (x.D != null && (QuaCuaSo(n, x) || k.Canh && Math.Max(x.D[0], x.D[1]) * m > 0.3)) x.D = null;
                        nap.Add(x);
                        if (n.Go != null) n.Go.Add("nap " + Math.Round(x.A.X, 1) + "," + Math.Round(x.A.Y, 1) + " " + Math.Round(x.B.X, 1) + "," + Math.Round(x.B.Y, 1) + " vui=" + x.Vui
                            + " u=" + Math.Round(x.U.X, 2) + "," + Math.Round(x.U.Y, 2) + " d=" + (x.D == null ? "-" : Math.Round(x.D[0]) + "/" + Math.Round(x.D[1])));
                    }
            }
            foreach (NapTuong x in nap.Where(x => x.D != null))
            {
                if ((++demKiem & 63) == 0) KiemEsc();
                x.G = OGocL(n, nap, x);
                if (x.G != null && HopDauVach(n, x.G, x.U)) x.G = null;
                if (x.Vui == 3 && x.G != null) x.Vui = 0; // góc chữ L hai nhánh dày bằng nhau: cả hai là nắp tự do, ở mọi hướng vẽ
                if (x.Vui > 0 && x.G == null) x.D = null; // khấc của tường dày hơn, không phải góc chữ L
            }
            Func<NapTuong, NapTuong, bool> cungGoc = (x, y) => x.G != null && y.G != null && Math.Abs(x.U.DotProduct(y.U)) <= 0.02 && x.Ngoai.GetDistanceTo(y.Ngoai) <= 0.005 / m; // hai nhánh của một góc chữ L
            // góc đặc: nắp nhánh kia chìm trong khối nên TimNap không thấy: thêm vào, để hai nhánh cùng được xét như góc chữ L ô góc hở
            foreach (NapTuong x in nap.Where(x => x.D != null && x.G != null && x.Dac).ToList())
            {
                if (nap.Any(z => cungGoc(z, x))) continue;
                Vector2d v = (x.G[1] - x.G[0]).GetNormal();
                NapTuong y = new NapTuong { A = x.G[1], B = x.Ngoai, U = v, G = new[] { x.G[0], x.G[2], x.G[1] } };
                y.D = TiaCau(canh, l, null, y, xa, eps);
                if (y.D != null && !QuaCuaSo(n, y)) nap.Add(y);
            }
            List<NapTuong> xet = nap.Where(x => x.D != null).OrderBy(x => x.Vui > 0).ThenBy(x => x.Dai).ToList(), sau = new List<NapTuong>(), chu = new List<NapTuong>();
            // cầu ô mở: cạnh xa của cầu trùng (≤ 20 mm) nắp đối hướng của đầu tường khác; không thì là bóng đầu tường nhìn sang mặt tường (luật 8a)
            Func<Point2d, Point2d, Vector2d, bool> oMo = (F0, F1, u) => xet.Any(x => x.Vui == 0 && x.U.DotProduct(u) < -0.98
                && (CachDoan(new[] { x.A, x.B }, F0 + (F1 - F0) * 0.5) <= 0.02 / m || CachDoan(new[] { F0, F1 }, x.Giua(0)) <= 0.02 / m));
            List<NapTuong> ngan = xet.Where(x => x.Vui == 0 && x.Dai * m <= 3).ToList();
            // cửa đã có ô riêng ở đầu tường cụt (hộp cửa nằm gọn trong bề dài ô, sát ô, các hộp phủ gần hết ô): cánh quay vào dải của góc chữ L không phải cửa của dải
            HashSet<int> cuaKhac = new HashSet<int>();
            foreach (NapTuong x in ngan.Where(x => x.G == null && CoCuaO(n, x.O(x.D), 0.85)))
            {
                double e = 0.05 / m, w = x.A.GetDistanceTo(x.B);
                Vector2d v = (x.B - x.A) / w;
                for (int j = 0; j < n.HopCua.Count; j++)
                {
                    double[] h = n.HopCua[j];
                    Vector2d[] g = { new Point2d(h[0], h[1]) - x.A, new Point2d(h[2], h[1]) - x.A, new Point2d(h[2], h[3]) - x.A, new Point2d(h[0], h[3]) - x.A };
                    if (g.All(p => p.DotProduct(x.U) >= -e && p.DotProduct(x.U) <= x.Dai + e) && g.Min(p => p.DotProduct(v)) <= w + 6 * e && g.Max(p => p.DotProduct(v)) >= -6 * e) cuaKhac.Add(j);
                }
            }
            // ô ≤ 3 m giữa hai nắp đối nhau là TƯỜNG đối với nắp góc chữ L nhìn vào nó (tầm đo dừng ở đó, không chui sang phòng bên); MatChayQua còn nhận cả ô tới
            // cột (cửa, vách kính sát mép cột) khi cột chạm tường hoặc trong ô có vẽ cửa. Tính từ nắp, không theo cầu đã bắc (tuỳ cầu nào ngắn hơn)
            Func<NapTuong, bool> toiCot = x => n.KhoiO(x.Giua(x.Dai + 0.01 / m)).Any(k => k.Chua(x.Giua(x.Dai + 0.01 / m)) && ((k.Loai == 2 && n.Khoi.Any(z => z.Loai == 1 && (z.Vong[0].Any(p => GanKhoi(k, p, 0.02 / m)) || k.Vong[0].Any(p => GanKhoi(z, p, 0.02 / m)))))
                || !DaiTrong(n, null, x.G ?? new[] { x.A, x.B, x.A }, x.U, x.Muc.Max(), false)));
            List<List<Point2d>> oDoi = new List<List<Point2d>>();
            Dictionary<List<Point2d>, bool> oCua = new Dictionary<List<Point2d>, bool>();
            foreach (NapTuong x in ngan)
            {
                bool doi = oMo(x.A + x.U * x.D[0], x.B + x.U * x.D[1], x.U);
                if (!doi && !toiCot(x)) continue;
                foreach (KeyValuePair<List<Point2d>, bool> q in TachTru(n, x)) { oCua[q.Key] = q.Value; if (doi) oDoi.Add(q.Key); }
            }
            // nhánh kia của góc chữ L là cửa sổ, cửa đi sát góc (24/12, nhà phố P.M02 tầng lửng: tường đáy WC bắc cầu 6 m qua phòng trống): vẫn là góc, không phải đầu tường cụt
            double lan = 0.002 / m; // ô lấn vào má 2 mm: điểm dò rơi đúng đường ghép má - ô
            List<KhoiRan> khoiO = ngan.Where(x => LaCuaSo(n, x.O(x.D), true) || CoCuaO(n, x.O(x.D)))
                .Select(x => new KhoiRan(new List<List<Point2d>> { new List<Point2d> { x.A - x.U * lan, x.B - x.U * lan, x.B + x.U * (x.D[1] + lan), x.A + x.U * (x.D[0] + lan) } }, 1, "o")).ToList();
            foreach (NapTuong x in xet.Where(x => x.G == null && x.Vui == 0))
            {
                // cửa không có má bên kia thì không có nắp nào cho ô của nó: lấy theo đường cửa đóng nằm ngang ngay đầu tường (khách sạn, vách chiếu nghỉ thang cạnh cửa chống cháy)
                double w = Math.Abs((x.B - x.A).X * x.U.Y - (x.B - x.A).Y * x.U.X), e = 0.01 / m, khung = 0.1 / m;
                Func<Point2d, double> muc = z => (z - x.A).DotProduct(x.U) - x.F; // 0: mặt ngoài đầu tường (nắp vát: mức góc xa)
                List<KhoiRan> goc = n.DuongCua.Where(s => s.All(z => muc(z) <= e && muc(z) >= -w - e) && s.Any(z => z.GetDistanceTo(x.A + (x.B - x.A) * 0.5) <= w / 2 + khung)).Select(s =>
                {
                    Vector2d d = (s[1] - s[0]).GetNormal() * khung;
                    Point2d p = s[0] - x.U * muc(s[0]) - d, q = s[1] - x.U * muc(s[1]) + d;
                    return new KhoiRan(new List<List<Point2d>> { new List<Point2d> { p, q, q - x.U * w, p - x.U * w } }, 1, "o");
                }).ToList();
                x.G = OGocDac(n, x.A, x.B, x.U, khoiO.Concat(goc).ToList());
            }
            // khoảng bên cạnh SẢNH, HÀNH LANG, hai bức tường dài thẳng hàng hai bên chỗ hở: khép ở đường tường, rộng mấy cũng vậy (Hoàng Yến tầng 1, bản người dùng đã duyệt, hở 4,5 m).
            // Tường chạy tiếp (sau nắp, sau mặt bên kia) ngắn hơn 1 m chỉ là gờ của phòng
            Func<NapTuong, double, int, bool> tuongDai = (x, d, h) => Enumerable.Range(1, 10).All(i => { Point2d p = x.Giua(d + h * 0.1 * i / m); return n.KhoiO(p).Any(k => k.Chua(p)) || khoiO.Any(k => k.Chua(p)); });
            // chỗ hở bên hông HÀNH LANG (thang hở, lô gia, ban công, hốc, sảnh): lời 28/12 "Một vùng thôi" là cho phòng, hành lang giữ luật cũ: khép dọc tường hành lang rồi mới xét
            // hốc (14/12, 26/12). Hành lang: dải phía ngoài góc rộng ≤ 3 m, dài từ 3 lần bề rộng (như LaHanhLangKhoi), không mang tên phòng
            Func<NapTuong, bool> hongHanhLang = x =>
            {
                Vector2d v = (x.G[1] - x.G[0]).GetNormal();
                Point2d g = x.Ngoai + v * (0.01 / m);
                double ho = x.Muc.Min() - x.W, max = 3.01 / m, rong = Enumerable.Range(1, 5).Min(i => Tia(canh, l, null, g + x.U * (ho * i / 6), v, max, eps) ?? max);
                if (rong >= max) return false;
                Point2d q = g + x.U * (ho / 2) + v * (rong / 2);
                double den = 3 * rong + ho, t1 = Tia(canh, l, null, q, x.U, den, eps) ?? den, t2 = Tia(canh, l, null, q, -x.U, den, eps) ?? den;
                return t1 + t2 >= 3 * rong && !n.Chu.Any(c => LaTenKhoang(c.Value) && !LaChuHanhLang(c.Value) && Math.Abs((c.Key - q).DotProduct(v)) <= rong / 2 && (c.Key - q).DotProduct(x.U) <= t1 && (c.Key - q).DotProduct(x.U) >= -t2);
            };
            Func<NapTuong, List<Point2d[]>, bool> thaySanh = (x, o) =>
            {
                Point2d g = x.Giua(x.Dai / 2);
                return n.Chu.Any(c => LaChuHanhLang(c.Value) && c.Key.GetDistanceTo(g) > eps && !Tia(canh, l, o, g, (c.Key - g).GetNormal(), c.Key.GetDistanceTo(g), eps).HasValue);
            };
            foreach (NapTuong x in xet.Where(x => x.G != null))
            {
                if ((++demKiem & 63) == 0) KiemEsc();
                List<Point2d[]> o = new List<Point2d[]>();
                foreach (List<Point2d> q in oDoi) if (!TrongDaGiac(q, x.G[0] + (x.G[1] - x.G[0]) * 0.5 + x.U * (x.W / 2))) ThemCanh(o, q); // trừ ô phủ ô góc của chính góc này (ô của nắp kia)
                x.D = TiaCau(canh, l, o, x, xa, eps);
                // đầu tường đối hướng chồng mặt với nắp này (≥ 5 mm), nằm sau mép ô che không quá một bề dày tường: hai má (H1). Xa hơn là tường của phòng bên kia
                Vector2d v = (x.G[1] - x.G[0]).GetNormal(), ab = x.B - x.A;
                List<NapTuong> ma = xet.Where(y =>
                {
                    if (y.Vui > 0 || y.U.DotProduct(x.U) > -0.98) return false;
                    double[] k = new[] { y.A, y.B }.Select(q => Math.Max(0, Math.Min(1, (q - x.A).DotProduct(ab) / ab.LengthSqrd))).ToArray();
                    if (Math.Abs(k[0] - k[1]) * ab.Length < 0.005 / m) return false;
                    Point2d P = x.A + ab * ((k[0] + k[1]) / 2) + x.U * x.F;
                    double? t = Tia(canh, l, null, P, x.U, xa, eps);
                    return t.HasValue && x.F + t.Value <= x.Dai + KC_DAY_MAX_M / m && CachDoan(new[] { y.A, y.B }, P + x.U * t.Value) <= 0.02 / m;
                }).ToList();
                x.Thang = ma.Count > 0;
                // người dùng 28/12 (phòng khách thông bếp, hai góc tường cách nhau 2,39 m, giữa trống) "Một vùng thôi"; từ 1,5 m trở xuống vẫn hai vùng (30/11; ảnh n2 hở 1,2 m);
                // đầu tường cụt ở bên kia tự bắc cầu của nó, rộng mấy cũng khép (12/12 "khép hết")
                x.OKia = ma.Where(y => y.G != null && !y.Dac).Select(y => y.W).DefaultIfEmpty(0).Max();
                x.Rong = (Math.Min(x.D[0], x.D[1]) - (x.Dac ? 0 : x.W) - x.OKia) * m > KHE_VACH_M + 0.005
                    && !hongHanhLang(x) && !(tuongDai(x, x.Dac ? -x.W : 0, -1) && tuongDai(x, Math.Max(x.D[0], x.D[1]), 1) && thaySanh(x, o));
                // góc phòng ngược phía đứng chéo bên kia một lối ≤ 1,5 m, so le không quá một bề dày tường nên hai nắp có thể không thấy nhau: vẫn là hai má (ảnh n2 hở 1,2 m,
                // người dùng 22/12 "hai vùng"); so le nhiều hơn (22/12 "1 vùng hết đi") hoặc lối rộng hơn (28/12 "Một vùng thôi") thì một vùng
                Func<NapTuong, double> loi = y => (y.Ngoai - x.Ngoai).DotProduct(x.U), lech = y => (y.Ngoai - x.Ngoai).DotProduct(v);
                x.Doi = !GocPhong(n, x) ? null : xet.Where(y => y.G != null && y.U.DotProduct(x.U) < -0.98 && v.DotProduct(y.G[1] - y.G[0]) < 0 && loi(y) > eps && loi(y) * m <= KHE_VACH_M + 0.005 && lech(y) > -eps && lech(y) <= KC_DAY_MAX_M / m && GocPhong(n, y)).OrderBy(loi).FirstOrDefault();
            }
            HashSet<NapTuong> nhuong = new HashSet<NapTuong>(); // cầu dọc vách hành lang (tới cột, tường cuối sảnh) chiếm ô góc của miệng hành lang: bỏ
            List<Point2d[]> canhCau = new List<Point2d[]>();
            // cầu q dọc vách hành lang là Ô MỞ trong vách, không phải gian ngoài miệng: bên kia, hoặc sau MỘT cột (nửa ô bên kia cột cũng đã bắc cầu), là đầu tường đối
            // hướng hay tường chạy tiếp cùng phương mà sát vách bên kia (h) hành lang vẫn đi tiếp
            Func<List<Point2d>, Vector2d, Vector2d, bool> oTrongVach = (q, uq, h) =>
            {
                Vector2d nua = (q[2] - q[3]) * 0.5, e1 = uq * (0.01 / m);
                Point2d F = q[3] + nua;
                double xien = nua.DotProduct(uq);
                if (xien != 0 && !n.Khoi.Any(k => k.Chua(F + e1))) { F += uq * Math.Abs(xien); nua -= uq * xien; } // một mép dừng ở nhánh dọc, mép kia lọt vào ô góc hở: xét ở mép xa hơn
                Func<double, bool> tuong = dai => n.Khoi.Any(k => k.Loai == 1 && k.Chua(F + e1) && BeNgang(k, F + e1, uq) * m > dai);
                KhoiRan cot = n.Khoi.FirstOrDefault(k => k.Loai == 2 && k.Chua(F + e1));
                if (cot != null) F += uq * cot.Vong[0].Max(z => (z - F).DotProduct(uq));
                bool lien = cot != null && tuong(0);
                double? t = cot == null || lien ? null : Tia(canh, l, null, F + e1, uq, xa, eps);
                if (t.HasValue)
                {
                    if (!n.Cau.Any(c => TrongDaGiac(c, F + uq * (t.Value / 2)))) return false;
                    F += e1 + uq * t.Value;
                }
                return oMo(F - nua, F + nua, uq) || ((lien || tuong(KC_DAY_MAX_M)) && !n.Khoi.Any(k => k.Chua(F + e1 + h * (nua.Length + 0.097 / m))));
            };
            // vật chạy SUỐT dải cầu của nắp góc chữ L x (phần năm nào của dải cũng có: vách kính, cửa xếp, mép bậc) là ranh thật; vật lẻ (quầy, ghế) thì không
            Func<NapTuong, bool> vatSuot = x =>
            {
                Point2d[] g = x.G ?? new[] { x.A, x.B, x.A };
                double w = g[0].GetDistanceTo(g[2]), b5 = (x.Muc.Max() - w) / 5;
                return Enumerable.Range(0, 5).All(i => !DaiTrong(n, cuaKhac, g.Select(p => p + x.U * (b5 * i)).ToArray(), x.U, w + b5, x.Vui > 0));
            };
            // hai bên cầu x đều thấy chữ tên (≥ 3 chữ cái, cùng tên cũng là hai phòng), không bị tường hay ô cửa o che: gờ là chỗ duy nhất ngăn hai phòng, giữ tách (luật miệng phòng (4))
            Func<NapTuong, List<Point2d>, bool> haiTen = (x, o) =>
            {
                Point2d g = x.Giua(x.Dai / 2);
                Vector2d v = (x.B - x.A).GetNormal();
                List<Point2d[]> che = new List<Point2d[]>();
                ThemCanh(che, o);
                List<KeyValuePair<Point2d, string>> thay = n.Chu.Where(c => c.Value.Count(char.IsLetter) >= 3 && c.Key.GetDistanceTo(g) > eps && !Tia(canh, l, che, g, (c.Key - g).GetNormal(), c.Key.GetDistanceTo(g), eps).HasValue).ToList();
                return thay.Any(a => (a.Key - g).DotProduct(v) > 0 && thay.Any(b => (b.Key - g).DotProduct(v) < 0));
            };
            // hộp nhô ngắn khỏi mặt tường ở cuối tường, cạnh ô cửa, nhìn sang MẶT tường đối diện, giữa để trống: tường dày thêm ở chỗ đó, không phải đầu vách (người dùng 22/12, 30/11 (7))
            // Gờ ở giữa bức tường liền vẫn bắc cầu: đó là má của ô mở (mặt tiền, lô gia để trống, vách kính chừa cửa, cột đối diện), bỏ cầu thì mất phòng hoặc gộp hai phòng
            // shortcut: hộp vẽ bằng nét rời (khối 2 nét) cùng hình với bậc thang nên vẫn bắc cầu như cũ; nới khi phân biệt được với bậc
            Func<NapTuong, bool> goTrong = x =>
            {
                if (x.G != null || x.K.Nguon == "2net" || x.Dai * m <= KHE_VACH_M || x.A.GetDistanceTo(x.B) * m < HOP_NGANG_M) return false;
                NapTuong ma;
                double nho = NhoNgan(n, x.A, x.B, x.U, out ma);
                if (nho <= 0 || x.Dai <= 3 * nho) return false;
                Point2d F0 = x.A + x.U * x.D[0], F1 = x.B + x.U * x.D[1];
                if (oMo(F0, F1, x.U) || vatSuot(x) || !MatChayQua(n, oCua, F0, F1, x.U, false)) return false;
                NapTuong hong = nap.FirstOrDefault(z => z.D != null && z.U.DotProduct(ma.U) > 0.98 && CachDoan(new[] { z.A, z.B }, ma.Giua(0)) <= 0.05 / m);
                if (hong == null)
                {
                    ma.D = TiaCau(canh, l, null, ma, xa, eps);
                    x.Ma = hong = ma;
                }
                // tường đối diện chạy tiếp ≥ 0,5 m ở cả hai phía ô bên hông là tường lan can ban công, không phải má cửa hay tường bên của phòng
                Func<Point2d, double, int, bool> coTuong = (p, t, dau) => { Point2d q = p + hong.U * (t + 0.02 / m) + (hong.B - hong.A).GetNormal() * (dau * 0.5 / m); return n.Khoi.Any(k => k.Chua(q)); };
                bool tuongSuot = hong.D != null && coTuong(hong.A, hong.D[0], -1) && coTuong(hong.B, hong.D[1], 1);
                // bên hông không phải ô cửa (≤ 1,2 m, hoặc ≤ 3 m có vẽ cửa): giữ cầu cũ, kẻo phòng mở ra sân, ban công
                return hong.D != null && (hong.Dai * m <= 1.2 && !tuongSuot || hong.Dai * m <= 3 && CoCuaO(n, hong.O(hong.D))) && !haiTen(x, hong.O(hong.D));
            };
            // lượt 0: mọi cầu; lượt 1 (9 (g) 5): sau cùng, không chiếm ô góc của nắp nhánh kia đang bắc cầu qua ô mở. Ngắn trước: hai nắp cùng góc đều chờ lượt 1
            // thì cầu miệng hành lang (ngắn hơn, vì bên kia rộng hơn 1,2 lần) bắc xong rồi nắp kia mới lấp ô góc
            Dictionary<NapTuong, bool> laGo = new Dictionary<NapTuong, bool>(); // goTrong không theo cầu đã bắc: tính một lần
            for (int luot = 0, daNhuong = 0; luot < 2; luot++)
            {
            foreach (NapTuong c in luot == 0 ? xet : sau.OrderBy(x => x.Doi == null && !x.Thang).ThenBy(x => x.Dai).ToList())
            {
                if ((++demKiem & 63) == 0) KiemEsc();
                if (nhuong.Contains(c)) continue;
                double hep = c.Muc.Min();
                int ic = n.Cau.FindIndex(q => TrongDaGiac(q, c.Giua(0.001 / m)));
                if (ic < 0 && c.G != null && c.Dac) { Point2d kia = c.G[1] + c.U * (c.W / 2) + (c.G[1] - c.G[0]).GetNormal() * (0.001 / m); ic = n.Cau.FindIndex(q => TrongDaGiac(q, kia)); } // góc đặc: cầu tới nhánh kia không phủ ô góc như góc ô hở, dò ngay trước nắp nhánh kia
                if (ic >= 0)
                {
                    // ô góc đã có cầu: sau cùng xét lại, nếu là cầu của nắp kia cùng góc chữ L mà nắp này là miệng hành lang thì cầu đó nhường
                    if (luot == 0) sau.Add(c);
                    else if (c.G != null && Math.Abs(chu[ic].U.DotProduct(c.U)) <= 0.02 && (cungGoc(chu[ic], c) || Math.Min(c.G[0].GetDistanceTo(chu[ic].A), c.G[0].GetDistanceTo(chu[ic].B)) <= 0.005 / m)
                        && !oTrongVach(n.Cau[ic], chu[ic].U, c.U) && (chu[ic].G == null || !vatSuot(chu[ic])) && HanhLang(n, canh, l, canhCau, n.Cau[ic], c.G, c.U, hep, m, eps)) nhuong.Add(chu[ic]);
                    continue;
                }
                double[] d = TiaCau(canh, l, canhCau, c, xa, eps);
                if (d == null || Math.Max(d[0], d[1]) <= 0.002 / m) continue;
                bool go = false;
                if (Math.Max(d[0], d[1]) * m > KHE_VACH_M && !laGo.TryGetValue(c, out go)) laGo[c] = go = goTrong(c); // cầu ngắn (dừng ở cầu khác) là ô cửa
                if (go)
                {
                    // hộp không bắc cầu; ô cửa bên hông chưa có nắp nào thì khép ở đúng bề dày tường
                    d = c.Ma == null || n.Cau.Any(q => TrongDaGiac(q, c.Ma.Giua(0.001 / m))) ? null : TiaCau(canh, l, canhCau, c.Ma, xa, eps);
                    if (d == null || Math.Max(d[0], d[1]) <= 0.002 / m) continue;
                    n.Cau.Add(c.Ma.O(d)); n.CauDai.Add(Math.Max(d[0], d[1])); chu.Add(c.Ma); n.CauMo.Add(true);
                    ThemCanh(canhCau, c.Ma.O(d));
                    continue;
                }
                List<Point2d> q4 = null;
                if (c.G != null)
                {
                    // mép xa theo khối cứng, không theo cầu dựng trước: vách khác bắc ngang ô mở không đổi được má
                    Point2d F0 = c.A + c.U * c.D[0], F1 = c.B + c.U * c.D[1];
                    bool mep = c.Vui > 0 && !DaiTrong(n, cuaKhac, c.G, c.U, c.Muc.Max(), false); // nắp lõm, trong dải có nét: nếu DaiTrong vẫn coi là trống thì đó là nét mép sàn
                    if (luot == 0 && (c.Rong ? c.Thang || MatChayQua(n, oCua, F0, F1, c.U, mep, true) : !oMo(F0, F1, c.U) && MatChayQua(n, oCua, F0, F1, c.U, mep))
                        && DaiTrong(n, cuaKhac, c.G, c.U, c.Rong ? c.Muc.Min() - c.OKia : c.Muc.Max(), c.Vui > 0))
                    {
                        c.HoCu = !c.Rong || !c.Thang && !oMo(F0, F1, c.U) && MatChayQua(n, oCua, F0, F1, c.U, mep) && DaiTrong(n, cuaKhac, c.G, c.U, c.Muc.Max(), c.Vui > 0);
                        sau.Add(c);
                        continue;
                    }
                    if (luot == 1 && (!c.Thang || c.Rong && (Math.Max(d[0], d[1]) - (c.Dac ? 0 : c.W)) * m > KHE_VACH_M + 0.005) && !HanhLang(n, canh, l, canhCau, null, c.G, c.U, hep - (c.Rong ? c.OKia : 0), m, eps))
                    {
                        if (!c.HoCu) n.HoRong.Add(new KeyValuePair<List<Point2d>, bool>(c.O(d), oMo(c.A + c.U * d[0], c.B + c.U * d[1], c.U) && Math.Max(d[0], d[1]) * m <= 3));
                        if (c.Doi != null && !Tia(canh, l, canhCau, c.Ngoai, (c.Doi.Ngoai - c.Ngoai).GetNormal(), c.Ngoai.GetDistanceTo(c.Doi.Ngoai) - eps, eps).HasValue) q4 = new List<Point2d> { c.A, c.B, c.Doi.A, c.Doi.B };
                        else if (c.Vui > 0 || c.Dac) continue; // góc đặc: không có ô góc để lấp
                        else { d[0] = Math.Min(d[0], c.W); d[1] = Math.Min(d[1], c.W); } // chỉ lấp ô góc
                    }
                }
                q4 = q4 ?? c.O(d);
                double dai = Math.Max(q4[0].GetDistanceTo(q4[3]), q4[1].GetDistanceTo(q4[2]));
                n.Cau.Add(q4); n.CauDai.Add(dai); chu.Add(c);
                n.CauMo.Add(oMo(q4[3], q4[2], c.U) && dai * m <= 3); // ô > 3 m (Hoàng Yến 4,45 m dưới đầu tường V4) là lối đi: luật 8a
                ThemCanh(canhCau, q4);
            }
            if (luot == 0 || nhuong.Count == daNhuong) continue;
            daNhuong = nhuong.Count; luot = -1; // bắc lại từ đầu, không chỉ gỡ cầu: cầu khác có thể đã dừng ở nó
            n.Cau.Clear(); n.CauDai.Clear(); n.CauMo.Clear(); n.HoRong.Clear(); chu.Clear(); canhCau.Clear(); sau.Clear();
            }
        }

        /// Nắp AB nằm sát (≤ 10 mm) một cạnh DÀI hơn của khối khác: không phải đầu tường tự do mà là khấc / chỗ vẽ chồng (phong_vung.md khối cứng 8e: nhà phố
        /// P.103, polyline tường lòi 2 mm khỏi mặt hatch ở khấc đổi bề dày => khép ngang phòng; hatch là tường thật, luật 1). Hai bản vẽ của cùng một đầu
        /// tường (hatch + polyline) có nắp dài bằng nhau, hoặc nắp nằm đúng trên cạnh (không lòi): vẫn là đầu tường. Chỉ xét khối hatch / polyline (nét bậc thang không thành khối 2 nét: BacThang).
        static bool TuaMat(NenKhoi n, KhoiRan k, Point2d A, Point2d B)
        {
            double e = 0.01 / n.M, L = A.GetDistanceTo(B) + 0.05 / n.M;
            if (k.Nguon == "2net") return false;
            foreach (KhoiRan k2 in n.Khoi)
            {
                if (k2 == k || k2.Nguon == "2net" || k2.X1 < Math.Min(A.X, B.X) - e || k2.X0 > Math.Max(A.X, B.X) + e || k2.Y1 < Math.Min(A.Y, B.Y) - e || k2.Y0 > Math.Max(A.Y, B.Y) + e) continue;
                foreach (List<Point2d> v in k2.Vong)
                    for (int i = 0; i < v.Count; i++)
                    {
                        Point2d[] s = { v[i], v[(i + 1) % v.Count] };
                        // nắp LÒI (0,5–10 mm) khỏi mặt khối kia: lệch nét vẽ; nắp nằm đúng trên cạnh (Hoàng Yến đầu tường V4, tai má cửa cùng mép) vẫn là đầu tường
                        if (s[0].GetDistanceTo(s[1]) > L && CachDoan(s, A) <= e && CachDoan(s, B) <= e && CachDoan(s, A + (B - A) * 0.5) > 0.0005 / n.M) return true;
                    }
            }
            return false;
        }

        /// Nắp AB (hướng ra u) không phải đầu tường tự do (phong_vung.md khối cứng 9 (g)): một góc LÕM (sát cạnh bên, ngay ngoài nắp có tường khác chạy tiếp
        /// mặt bên dải: khấc của tường dày hơn, karaoke HA1 L1 mẩu tường 100 × 200 giữa cột và cửa) hoặc hai góc PHẲNG (hai cạnh bên ngay sau nắp đều trong
        /// tường khác: tường vẽ xuyên qua tường kia, karaoke HA1 L1 tường VIP 14 / 15 qua tường hành lang). Góc phẳng + góc lồi (Hoàng Yến V4) vẫn là đầu tường.
        /// Trả 0: đầu tường tự do; 1: góc lõm; 2: hai góc phẳng; 3: lõm mà tường kia dài ĐÚNG bằng ngưỡng (lùi thêm 1 mm thì hết): lõm hay không tuỳ làm tròn theo
        /// hướng vẽ; DungCau coi là nắp tự do khi ở góc chữ L (hai nhánh dày bằng nhau), chỗ khác vẫn là lõm (nới cho mọi nắp thì trường học Lý 1 chẻ lại 66,05).
        static int DauVui(NenKhoi n, KhoiRan k, Point2d A, Point2d B, Vector2d u)
        {
            double d = 0.005 / n.M;
            Vector2d ab = B - A, ngang = ab - u * ab.DotProduct(u);
            if (ngang.Length <= d) return 0;
            ngang = ngang.GetNormal();
            double sau = Math.Max(ngang.DotProduct(ab), 0.15 / n.M);
            Func<Point2d, bool> tuong = p => n.KhoiO(p).Any(k2 => k2 != k && k2.Loai == 1 && k2.Chua(p));
            int phang = 0;
            bool bang = false;
            foreach (Point2d P in new[] { A - ngang * d, B + ngang * d })
            {
                if (tuong(P + u * d) && tuong(P + u * sau))
                {
                    if (tuong(P + u * (sau + 0.001 / n.M))) return 1;
                    bang = true;
                }
                if (tuong(P - u * d)) phang++;
            }
            return bang ? 3 : phang == 2 ? 2 : 0;
        }

        /// Nắp AB (hướng u) là mặt trước của hộp / gờ nhô khỏi một mặt tường: đi lùi sát ngoài một mép nắp thì gặp mặt tường vuông góc ở mức h ≤ HOP_SAU_M, mặt đó
        /// chạy ngang từ 0,3 m; phía mép kia khối hết ngay sau một bề dày tường (hộp ở đúng cuối tường, cạnh ô cửa). Trả h (đơn vị bản vẽ);
        /// 0: không phải (đầu vách, gờ giữa bức tường liền, thân tường dài chạy tiếp phía sau, tay ghế). ma: đầu bức tường sau hộp, ở phía mép hết khối.
        static double NhoNgan(NenKhoi n, Point2d A, Point2d B, Vector2d u, out NapTuong ma)
        {
            ma = null;
            double b = 0.01 / n.M; // bước dò 10 mm
            Vector2d ab = B - A, v = (ab - u * ab.DotProduct(u)).GetNormal();
            double xa = (HOP_SAU_M + KC_DAY_MAX_M + 0.5) / n.M;
            List<KhoiRan> gan = n.Khoi.Where(k => k.Loai == 1 && k.X1 >= A.X - xa && k.X0 <= A.X + xa && k.Y1 >= A.Y - xa && k.Y0 <= A.Y + xa).ToList();
            // số bước lùi từ mức nắp tới khi gặp khối (gap) / ra khỏi khối; c: không gặp
            Func<Point2d, bool, int, int> lui = (p, gap, c) => Enumerable.Range(0, c).TakeWhile(i => gan.Any(k => k.Chua(p - u * (b * (i + 0.5)))) != gap).Count();
            int cn = (int)Math.Round(HOP_SAU_M / 0.01), cd = (int)Math.Round(KC_DAY_MAX_M / 0.01) + 1;
            int[] mat = new[] { A - v * (2 * b), B + v * (2 * b) }.Select((p, i) =>
            {
                int s = lui(p, true, cn);
                return s > 0 && s < cn && Math.Abs(lui(p + v * ((i == 0 ? -28 : 28) * b), true, cn) - s) <= 2 ? s : 0;
            }).ToArray();
            int nho = mat.Max();
            if (nho == 0 || mat.Min() > 0) return 0;
            Point2d P = mat[0] == 0 ? A : B;
            Vector2d ra = mat[0] == 0 ? -v : v;
            int day = lui(P - ra * (2 * b), false, nho + cd + 1) - nho;
            if (day < KC_DAY_MIN_M / 0.01 - 1 || day > cd) return 0;
            ma = new NapTuong { A = P - u * (b * (nho + 0.5)), B = P - u * (b * (nho + day - 0.5)), U = ra };
            return nho * b;
        }

        /// Góc chữ L 2 nét ô góc hở (phong_vung.md khối cứng 9 (g) 1): nắp AB (hướng u) chung đỉnh S với một nắp [A1, B1, u1] vuông góc, nắp kia nằm dọc u
        /// từ S, AB nằm dọc u1 từ S; ô góc S, T, T + u w, S + u w (w = bề ngang nắp kia) có mép xa và cạnh phía T trên hai nét lẻ cùng dừng quanh góc T + u w
        /// (góc vát, bo, vẽ vượt tới 0,12 m; nét chạy tiếp qua góc là ngã ba, không phải chữ L), ngoài cạnh T không có khối (góc lồi thật) => { S, T, S + u w }. Không có nắp như vậy thì
        /// hỏi tiếp OGocNet; không phải góc chữ L thì null.
        static Point2d[] OGocL(NenKhoi n, List<NapTuong> nap, NapTuong c)
        {
            double e = 0.005 / n.M, sai = 0.12 / n.M;
            foreach (NapTuong x in nap)
            {
                if (Math.Abs(x.U.DotProduct(c.U)) > 0.02) continue;
                foreach (Point2d[] xs in new[] { new[] { x.A, x.B }, new[] { x.B, x.A } })
                    foreach (Point2d[] cs in new[] { new[] { c.A, c.B }, new[] { c.B, c.A } })
                    {
                        Point2d S = cs[0], T = cs[1];
                        if (xs[0].GetDistanceTo(S) > e) continue;
                        Vector2d a = xs[1] - S, b = T - S, w = c.U * a.Length;
                        if (a.DotProduct(c.U) < a.Length * 0.98 || b.DotProduct(x.U) < b.Length * 0.98) continue;
                        if (NetDen(n, S + w, T + w, e, sai) && NetDen(n, T, T + w, e, sai) && !n.Khoi.Any(k2 => k2.Chua(T + b.GetNormal() * e + w * 0.5))) return new[] { S, T, S + w };
                    }
            }
            return OGocNet(n, c.A, c.B, c.U) ?? OGocDac(n, c.A, c.B, c.U);
        }

        /// Góc chữ L ĐẶC (phong_vung.md khối cứng 9 (g)): nhánh này vẽ chạy tới mặt ngoài nhánh kia, ô góc nằm trong khối; nắp phẳng với mặt ngoài đó (mặt chạy
        /// tiếp ≥ 0,15 m quá góc, dò từ mép cột nếu cột nhô sát góc; o: ô cửa coi như tường), phía T trống. Nắp vát (đường ghép hai nhánh): đưa hai đỉnh ra mức mặt ngoài.
        /// Trả { S, T, S + u w } như góc ô hở, S lùi vào trong khối đúng bề dày w của nhánh kia. Không thì null.
        static Point2d[] OGocDac(NenKhoi n, Point2d A, Point2d B, Vector2d u, List<KhoiRan> o = null)
        {
            double e = 0.005 / n.M;
            Func<Point2d, IEnumerable<KhoiRan>> quanh = p => o == null ? n.KhoiO(p) : n.KhoiO(p).Concat(o);
            Func<Point2d, bool> dac = p => quanh(p).Any(k => k.Chua(p));
            for (int j = 0; j < 2; j++)
            {
                Point2d S = j == 0 ? A : B, T = j == 0 ? B : A;
                double nho = (T - S).DotProduct(u);
                S += u * Math.Max(0, nho);
                T -= u * Math.Min(0, nho);
                Vector2d v = (T - S).GetNormal();
                if (dac(T + (v - u) * e) || dac(T + (v + u) * e)) continue;
                KhoiRan cot = n.KhoiO(S + (u - v) * e).FirstOrDefault(k => k.Loai == 2 && k.Chua(S + (u - v) * e));
                Point2d mep = cot == null ? S : S - v * cot.Vong[0].Max(z => (S - z).DotProduct(v));
                if (!new[] { 0.005, 0.05, 0.1, 0.15 }.All(t => dac(mep - v * (t / n.M) - u * e) && !dac(mep - v * (t / n.M) + u * e))) continue;
                double w = quanh(mep - (v + u) * e).Where(k => k.Loai == 1).Select(k => BeNgang(k, mep - (v + u) * e, u)).DefaultIfEmpty(double.MaxValue).Min(); // khối không chứa điểm đo: BeNgang vô cùng
                if (w * n.M > KC_DAY_MAX_M + 0.001 || quanh(mep - v * e - u * (w + e)).Any(k => k.Loai == 1 && k.Chua(mep - v * e - u * (w + e)))) continue; // khối khác áp sau lưng (bậc tam cấp xếp liền): không phải một nhánh tường
                return new[] { S - u * w, T - u * w, S };
            }
            return null;
        }

        /// Như OGocL nhưng nhánh kia chỉ có nét, quá ngắn để thành khối (phong_vung.md khối cứng 9 (g) 1): nét ngoài dừng ở T + u w, nét trong
        /// dừng ở S, đầu kia của cả hai dừng ở mặt một tường khác => { S, T, S + u w } (w: bề dày nhánh kia). Không thì null.
        static Point2d[] OGocNet(NenKhoi n, Point2d A, Point2d B, Vector2d u)
        {
            double e = 0.005 / n.M, gan = KC_DAY_MAX_M / n.M + A.GetDistanceTo(B);
            if (n.LuoiNet == null) n.LuoiNet = new LuoiDoan(n.Net, 1 / n.M);
            List<Point2d[]> net = n.LuoiNet.Tim(A.X - gan, A.Y - gan, A.X + gan, A.Y + gan).Select(z => n.Net[z]).ToList(); // nét quanh nắp (S, T, T + u w đều trong hộp)
            for (int j = 0; j < 2; j++)
            {
                Point2d S = j == 0 ? A : B, T = j == 0 ? B : A;
                Vector2d b = (T - S).GetNormal();
                if (Math.Abs(b.DotProduct(u)) > 0.02) continue;
                // nét s chạy từ đầu i ra xa T quá S, song song nắp, đầu kia dừng ở mặt tường; ph: phía ngoài nhánh (nhánh là chữ T vào tường, giữa hai nét có thể hở)
                Func<Point2d[], int, Vector2d, bool> toiTuong = (s, i, ph) => (S - s[1 - i]).DotProduct(b) > e && Math.Abs((s[1 - i] - s[i]).DotProduct(u)) <= e
                    && n.Khoi.Any(k => k.Loai == 1 && k.Chua(s[1 - i] - b * e + ph * e));
                foreach (Point2d[] s in net)
                    for (int i = 0; i < 2; i++)
                    {
                        double w = (s[i] - T).DotProduct(u);
                        if (w * n.M < KC_VACH_MIN_M || w * n.M > KC_DAY_MAX_M || s[i].GetDistanceTo(T + u * w) > e || !toiTuong(s, i, u) || !NetDen(n, T, T + u * w, e)) continue;
                        if (!net.Any(r => (r[0].GetDistanceTo(S) <= e && toiTuong(r, 0, -u)) || (r[1].GetDistanceTo(S) <= e && toiTuong(r, 1, -u)))) continue;
                        if (!n.Khoi.Any(k => k.Chua(T + b * e + u * (w * 0.5)) || k.Chua(S - b * e + u * (w * 0.5)))) return new[] { S, T, S + u * w };
                    }
            }
            return null;
        }

        /// P0 nằm trên một nét lẻ (≤ e) dừng cách P1 không quá sai (0: e).
        static bool NetDen(NenKhoi n, Point2d P0, Point2d P1, double e, double sai = 0)
        {
            if (n.LuoiNet == null) n.LuoiNet = new LuoiDoan(n.Net, 1 / n.M);
            double r = Math.Max(e, sai);
            return n.LuoiNet.Tim(P1.X - r, P1.Y - r, P1.X + r, P1.Y + r).Select(z => n.Net[z]).Any(s => CachDoan(s, P0) <= e && (s[0].GetDistanceTo(P1) <= r || s[1].GetDistanceTo(P1) <= r));
        }

        /// Mép xa F0F1 của cầu (hướng u) nằm trên một MẶT TƯỜNG chạy qua cả hai bên dải cầu (phong_vung.md khối cứng 9 (g) 2): đi dọc mặt đó ra mỗi bên 0,6 m,
        /// sau mặt lúc nào cũng còn tường (hoặc ô cửa oCua nối tiếp tường); gặp TƯỜNG ngang chắn trước mặt (hoặc trước cột nhô che mặt) là góc phòng, coi như còn
        /// chạy tiếp; chỉ gặp cột nhô thì dò tiếp (trừ khi dải là mép sàn, mep, và đã qua một cột phẳng mặt: trường học y 105722). Hụt ở một bên
        /// => má ô mở (đầu tường, cột, trụ giữa hai cửa, mẩu tường, tường bo). Mép xa trên cột: đi tiếp từ mép cột, tường hai bên được lùi trong bề sâu cột.
        /// shortcut: trụ / mẩu tường má dài hơn dải cầu quá 0,6 m về CẢ hai bên thì đọc thành mặt tường; nới khi có bản vẽ thật như vậy.
        /// motGoc (chỗ hở quá 1,5 m, người dùng 28/12): mặt tường được dừng ở MỘT bên, vì đó là góc phòng đối diện, không phải đầu tường, cột, trụ (hụt cả hai bên).
        /// Mép xa có BẬC ngay trong bề ngang dải (chung cư 28/12, bậc 0,29 m): mỗi bên đi theo mặt của chính nó, không đi theo đường xiên F0F1.
        static bool MatChayQua(NenKhoi n, Dictionary<List<Point2d>, bool> oCua, Point2d F0, Point2d F1, Vector2d u, bool mep, bool motGoc = false)
        {
            double b = 0.047 / n.M, e = 0.01 / n.M; // 13 bước = 0,611 m; bước lẻ: điểm dò không rơi đúng mép vật vẽ số chẵn (làm tròn theo hướng vẽ)
            Vector2d x = (F1 - F0).GetNormal(), y = new Vector2d(-x.Y, x.X);
            if (y.DotProduct(u) < 0) y = -y;
            Point2d giua = F0 + (F1 - F0) * 0.5 + y * e;
            if (motGoc && Math.Abs(x.DotProduct(u)) > 0.02 && n.Khoi.Any(k => k.Chua(giua)) == n.Khoi.Any(k => k.Chua(giua - y * (2 * e)))) // F0F1 không phải mặt tường xiên: có bậc
            {
                x = (x - u * x.DotProduct(u)).GetNormal(); y = u;
                giua = F0 + (F1 - F0) * 0.5 + y * (Math.Abs((F1 - F0).DotProduct(u)) / 2 + e);
            }
            KhoiRan cot = n.Khoi.FirstOrDefault(k => k.Loai == 2 && k.Chua(giua));
            List<Point2d> vat = cot != null ? cot.Vong[0] : oCua.Keys.FirstOrDefault(q => TrongDaGiac(q, giua)); // cột, ô ngay trước mặt: tường hai bên được lùi trong bề sâu của nó
            Func<Point2d, int, bool> dac = (p, loai) => n.Khoi.Any(k => k.Loai <= loai && k.Chua(p)) || oCua.Keys.Any(q => TrongDaGiac(q, p)); // loai 1: chỉ tường, 2: cả cột
            Func<Point2d, bool> ho = p => !n.Khoi.Any(k => k.Chua(p)) && oCua.Any(q => q.Value && TrongDaGiac(q.Key, p)); // trong ô để trống hay có cửa
            int soHo = ho(giua) ? -1 : 0, hut = 0; // dải nhìn vào chính một ô: tường có cửa, không phải trụ
            foreach (Vector2d h in new[] { -x, x })
            {
                Point2d P = h == x ? F1 : F0;
                List<double> sau = new List<double> { e };
                if (cot != null) P += h * Math.Max(0, vat.Max(z => (z - P).DotProduct(h)));
                if (vat != null) for (int i = 1; i < 8; i++) sau.Add(vat.Max(z => (z - P).DotProduct(y)) * i / 8);
                bool phang = false, toiO = false; // dải mép sàn, đã qua cột phẳng mặt tường: vật nhô sau đó là góc phòng, không phải cuối tường
                for (int i = 1; i <= 13; i++)
                {
                    Point2d q = P + h * (b * i), tr = q - y * e;
                    KhoiRan nho = n.Khoi.FirstOrDefault(k => k.Loai == 2 && k.Chua(tr));
                    if (dac(tr, 1) || (nho != null && (phang || dac(tr - y * (nho.Vong[0].Max(z => (tr - z).DotProduct(y)) + e), 1)))) break;
                    if (!sau.Any(t => dac(q + y * t, 2))) { hut++; break; }
                    phang |= mep && nho == null && !dac(q + y * e, 1);
                    toiO |= sau.Any(t => ho(q + y * t));
                }
                if (hut > (motGoc ? 1 : 0)) return false;
                if (toiO) soHo++;
            }
            return soHo < 2; // hai bên đều gặp ô: trụ, cột giữa hai ô là má (H1)
        }

        /// Dải cầu của góc chữ L g = { S, T, S + u w } từ sau ô góc tới mức d (theo u) TRỐNG HẲN (phong_vung.md khối cứng 9 (g) 2): không có nét nào nằm trọn trong
        /// bề dày dải mà dài từ 50 mm theo dải, thẳng hay xiên (vách kính, cửa sổ, lan can, nét bậc, cạnh mẩu tường, cửa xếp zic zắc; trừ nét ngoài của chính góc
        /// chữ L vẽ vượt tới 0,12 m), không có nét NGANG NGẮN đậy kín dải (đầu mẩu tường, thò ra mỗi bên ≤ 0,35 m), không có cửa
        /// (CoCuaO; cánh cửa của ô khác, cuaKhac, quay vào dải thì chỉ tính khi đậy gần hết dải). Nét ngang chạy suốt (mép sàn hành lang trường học) không tính. lom (nắp lõm): MỘT nét dọc nối thẳng mặt ngoài nhánh (phía T) là mép sàn, không tính.
        static bool DaiTrong(NenKhoi n, HashSet<int> cuaKhac, Point2d[] g, Vector2d u, double d, bool lom)
        {
            double e = 0.005 / n.M, it = 0.05 / n.M, w = g[0].GetDistanceTo(g[2]), be = g[0].GetDistanceTo(g[1]), ngoai = KC_DAY_MAX_M / n.M + e;
            if (d - w <= it) return lom; // cầu chỉ dài bằng ô góc: nắp tự do lấp ngay, kẻo nắp nhánh kia bắc trước (nhà phố 4,55 m); nắp lõm bỏ
            Point2d S = g[0];
            Vector2d v = (g[1] - S).GetNormal();
            Point2d[] hop = { S, g[1], S + u * d, g[1] + u * d };
            List<double> viTri = new List<double>();
            if (n.LuoiNet == null) n.LuoiNet = new LuoiDoan(n.Net, 1 / n.M);
            foreach (int i in n.LuoiNet.Tim(hop.Min(q => q.X) - e, hop.Min(q => q.Y) - e, hop.Max(q => q.X) + e, hop.Max(q => q.Y) + e))
            {
                Point2d[] s = n.Net[i];
                double ta = (s[0] - S).DotProduct(u), tb = (s[1] - S).DotProduct(u), na = (s[0] - S).DotProduct(v), nb = (s[1] - S).DotProduct(v);
                double t0 = Math.Min(ta, tb), t1 = Math.Max(ta, tb), n0 = Math.Min(na, nb), n1 = Math.Max(na, nb);
                bool doc = n0 >= -e && n1 <= be + e && Math.Min(t1, d) - Math.Max(t0, w) >= it && (t0 > w + e || t1 > w + 0.12 / n.M + e);
                bool ngang = t1 - t0 <= 0.02 * (n1 - n0) && n0 <= e && n1 >= be - e && n0 >= -ngoai && n1 <= be + ngoai && ta >= w + it && ta <= d - it;
                if (!doc && !ngang) continue;
                if (ngang || !lom || n0 < be - e || viTri.Any(t => Math.Abs(t - n0) > e)) return false;
                viTri.Add(n0);
            }
            List<Point2d> dai = new List<Point2d> { g[2], g[1] + u * w, g[1] + u * d, S + u * d };
            return !CoCuaO(n, dai, 0.5, cuaKhac) && !CoCuaO(n, dai, 0.85);
        }

        /// Miệng dải cầu của góc chữ L g = { S, T, S + u w } là miệng HÀNH LANG mở ra gian rộng hơn (phong_vung.md khối cứng 9 (g) 3): miệng ≤ 3 m (như
        /// LaHanhLang), dọc nhánh kia dài từ 3 lần bề rộng miệng và hẹp suốt (≤ 1,5 lần, trừ một hốc sâu), bên kia góc rộng hơn 1,2 lần cả miệng lẫn lòng hành lang.
        /// d: mức mép xa theo khối cứng; bo: cầu đang chiếm ô góc này, không tính là tường (null: chưa có).
        /// shortcut: bên kia rộng 1–1,2 lần thì coi là hành lang bẻ góc (trường học 2,52 / 2,40 m), không tách; sửa số khi người dùng chỉ ca khác.
        static bool HanhLang(NenKhoi n, List<Point2d[]> canh, LuoiDoan l, List<Point2d[]> canhCau, List<Point2d> bo, Point2d[] g, Vector2d u, double d, double m, double eps)
        {
            double w = g[0].GetDistanceTo(g[2]), rong = d - w, mm = 0.001 / m; // sai số 5 mm ở mọi mức: rộng đúng 3 m, dài đúng 3 lần không tuỳ làm tròn
            if (rong <= eps) return false;
            Vector2d v = (g[1] - g[0]).GetNormal();
            Func<Point2d, Vector2d, double, double> tia = (p, h, den) => Tia(canh, l, canhCau, p, h, den, eps) ?? den;
            Point2d mieng = g[0] + u * (w + rong / 2);
            KhoiRan nho = n.Khoi.FirstOrDefault(k => k.Loai == 2 && k.Chua(mieng + u * (rong / 2 + 10 * mm)));
            if (nho != null) // miệng ngay chỗ cột nhô: bề rộng hành lang đo sát sau cột
            {
                Point2d p = mieng - v * (nho.Vong[0].Max(z => (mieng - z).DotProduct(v)) + 10 * mm);
                rong = tia(p, u, KC_CAU_MAX_M / m) + tia(p, -u, KC_CAU_MAX_M / m);
            }
            if (rong > 3.005 / m) return false;
            if (tia(mieng, -v, 3 * rong + eps) < 3 * rong - 5 * mm) return false;
            // 6 chỗ đo cách nhau nửa bề rộng: có chỗ rộng quá 1,5 lần mà còn chỗ nữa quá 1,3 lần là phòng (bán đảo giữa phòng); một hốc sâu hay các hốc nông thì vẫn là hành
            // lang. Mặt nhánh kia lùi quá 0,3 bề rộng ở mức 3 lần là nhánh đã hết (khe dài 2,8 lần)
            // (một hốc dài, trước và sau nó đều hẹp, phủ 2–3 chỗ đo liền nhau: vẫn là hành lang)
            double[] sau = Enumerable.Range(1, 6).Select(i => 10 * mm - i * rong / 2).ToArray(), bs = sau.Select(t => tia(mieng + v * t, u, 2 * rong) + tia(mieng + v * t, -u, 2 * rong) - 5 * mm).ToArray(), bn = bs.OrderBy(z => z).ToArray();
            int[] to = Enumerable.Range(0, 6).Where(i => bs[i] > 1.3 * rong).ToArray();
            bool motHoc = to.Length > 1 && to.Length <= 3 && to[0] > 0 && to.Last() < 5 && to.Last() - to[0] == to.Length - 1;
            if ((bn[5] > 1.5 * rong && bn[4] > 1.3 * rong && !motHoc) || tia(mieng + v * sau[5], -u, 2 * rong) > 0.8 * rong) return false;
            // bề ngang ở mức t dọc hành lang: tới tường hoặc cầu khác (cửa phòng), xuyên qua cột và qua cầu bịt hốc nông (≤ 1 m) giữa hai hộp cùng bên; điểm đo cách nhau
            // 50 mm, lệch 13 mm để không rơi đúng mặt tường
            Func<Point2d, bool> tuong = p => n.Khoi.Any(k => k.Loai == 1 && k.Chua(p));
            Func<double, double> ngang = t => new[] { u, -u }.Sum(h => Enumerable.Range(0, 200).Select(i => mieng + v * t + h * ((i * 50 + 13) * mm))
                .TakeWhile(p => !tuong(p) && (!n.Cau.Any(q => q != bo && TrongDaGiac(q, p)) || Enumerable.Range(1, 20).Any(i => tuong(p + h * (i * 50 * mm))))).Count()) * 50 * mm;
            // sát ngoài miệng không rộng hơn trong lòng: hành lang chạy tiếp qua chỗ thắt cạnh hộp kỹ thuật, hộp PCCC nhô ra (người dùng 22/12: vẫn một vùng liền). Đo ở
            // 0,1 m (hộp sát chỗ rẽ chữ L) và nửa bề rộng miệng, lấy số nhỏ
            // so với trung vị dọc hành lang, đo tới 6 lần bề rộng nếu hành lang còn dài (hốc dài 2,4 m gần miệng không làm trung vị thành bề ngang hốc)
            double L = g[0].GetDistanceTo(g[1]), xa = tia(mieng, -v, 6 * rong);
            double[] doc = sau.Concat(Enumerable.Range(7, 6).Select(i => 10 * mm - i * rong / 2).Where(t => -t < xa - 10 * mm)).Select(ngang).OrderBy(z => z).ToArray();
            if (Math.Min(ngang(L + 100 * mm), ngang(L + rong / 2)) <= 1.2 * doc[doc.Length / 2]) return false;
            Point2d o = g[1] + u * (w / 2) + v * mm;
            double r = tia(o, v, KC_CAU_MAX_M / m);
            KhoiRan cot = n.Khoi.FirstOrDefault(k => k.Loai == 2 && k.Chua(o + v * (r + mm))); // cột không làm gian bên kia hẹp lại: đo lại sát hai cạnh cột, lấy số lớn (cột đứng riêng: tia đi qua; cột trong tường: gặp mặt tường)
            if (cot != null) r = new[] { u, -u }.Max(h => tia(o + h * (Math.Max(w / 2, cot.Vong[0].Max(z => (z - o).DotProduct(h))) + 10 * mm), v, KC_CAU_MAX_M / m));
            return r > 1.2 * rong;
        }

        /// Chiều dài cầu từ nắp AB theo u: [ở A, ở B] (tia hai mép lùi 5 mm vào trong + tia giữa); lệch nhau quá 2 bề dày thì lấy ngắn hơn. Không chạm: null.
        /// f: mép ngoài cùng của chuỗi nắp tính từ A theo u (nắp xiên, khấc khung cửa): tia xuất phát từ mép đó để không chạm chính khấc của nắp.
        static double[] TiaCau(List<Point2d[]> canh, LuoiDoan l, List<Point2d[]> them, NapTuong c, double xa, double eps)
        {
            Point2d A = c.A, B = c.B;
            Vector2d u = c.U, ab = B - A, dv = ab.GetNormal();
            double f = c.F, w = Math.Abs(ab.X * u.Y - ab.Y * u.X), lui = Math.Min(0.005 * xa / KC_CAU_MAX_M, ab.Length * 0.1);
            // mức chạm tính từ A theo u (tuyệt đối), góc cầu = mức chạm - mức của góc nắp
            Func<Point2d, double?> tia = P =>
            {
                double lech = f - (P - A).DotProduct(u) + eps;
                double? t = Tia(canh, l, them, P + u * lech, u, xa, eps);
                return t.HasValue ? f + eps + t.Value : (double?)null;
            };
            double? hA = tia(A + dv * lui), hB = tia(B - dv * lui), hM = tia(A + ab * 0.5);
            double? ga = hA ?? hM ?? hB, gb = hB ?? hM ?? hA;
            if (!ga.HasValue || !gb.HasValue) return null;
            double la = ga.Value, lb = gb.Value;
            if (Math.Abs(la - lb) > 2 * w) la = lb = Math.Min(la, lb);
            return new[] { la, lb - ab.DotProduct(u) };
        }

        /// Nắp của dải (má cửa / đầu tường): chuỗi 1–4 cạnh ngắn (dây cung ≤ 0,45 m, bề ngang vuông góc phương dải 0,04–0,4 m; gồm khấc khung cửa)
        /// giữa hai cạnh dài ≥ 0,15 m song song ngược chiều (lệch ≤ 10°); lùi vào trong (bề ngang + 5 cm) dải vẫn hẹp (≤ 1,5 bề ngang + 2 cm):
        /// cột lồi khỏi mặt tường cũng có hình nắp nhưng sau nó là thân tường dài, không phải đầu dải. Trả (đỉnh đầu, đỉnh cuối) + hướng ra ngoài.
        static List<KeyValuePair<int[], Vector2d>> TimNap(KhoiRan k, List<Point2d> v, double m)
        {
            int c = v.Count;
            List<KeyValuePair<int[], Vector2d>> kq = new List<KeyValuePair<int[], Vector2d>>();
            for (int s = 0; s < c; s++)
            {
                for (int so = 1; so <= 4 && so < c - 2; so++)
                {
                    int e = (s + so) % c;
                    Point2d p0 = v[(s - 1 + c) % c], A = v[s], B = v[e], p1 = v[(e + 1) % c];
                    Vector2d vt = A - p0, vs = p1 - B;
                    if (vt.Length * m < 0.15 || vs.Length * m < 0.15) continue;
                    Vector2d u = vt.GetNormal();
                    if (u.DotProduct(vs.GetNormal()) > -0.985) continue;
                    Vector2d ab = B - A;
                    double ch = ab.Length * m, w = Math.Abs(ab.X * u.Y - ab.Y * u.X) * m;
                    if (w < 0.04 || w > 0.4 || ch > 0.45) continue;
                    bool ngan = true;
                    for (int q = s; q != e; q = (q + 1) % c)
                        if (v[q].GetDistanceTo(v[(q + 1) % c]) * m > ch + 0.05) { ngan = false; break; }
                    if (!ngan) continue;
                    // nắp ở đường ghép hai vòng: ngoài nắp vẫn là khối. Thử ngoài mép xa nhất của chuỗi nắp: khấc lõm / cong của khung cửa (karaoke HA1 T1
                    // má cửa FD1 phòng kỹ thuật nước) có giữa dây cung nằm trong khối, thử ở đó thì mất nắp, cửa không khép
                    double fx = 0;
                    for (int q = s; q != e; q = (q + 1) % c) fx = Math.Max(fx, (v[q] - A).DotProduct(u));
                    fx = Math.Max(fx, (B - A).DotProduct(u));
                    if (k.Chua(A + ab * 0.5 + u * (fx + 0.001 / m))) continue;
                    Point2d g = A + ab * 0.5 - u * ((w + 0.05) / m);
                    if (BeNgang(k, g, new Vector2d(-u.Y, u.X)) * m > 1.5 * w + 0.02) continue;
                    kq.Add(new KeyValuePair<int[], Vector2d>(new[] { s, e }, u));
                    break;
                }
            }
            return kq;
        }

        /// Bề ngang khối k đo qua điểm g theo phương dir (g phải trong khối; không thì vô cùng).
        static double BeNgang(KhoiRan k, Point2d g, Vector2d dir)
        {
            if (!k.Chua(g)) return double.MaxValue;
            double duong = double.MaxValue, am = double.MaxValue;
            foreach (List<Point2d> v in k.Vong)
                for (int i = 0; i < v.Count; i++)
                {
                    Point2d c = v[i];
                    Vector2d s = v[(i + 1) % v.Count] - c;
                    double mau = dir.X * s.Y - dir.Y * s.X;
                    if (Math.Abs(mau) < 1e-12 * Math.Max(1, s.Length)) continue;
                    Vector2d w = c - g;
                    double t = (w.X * s.Y - w.Y * s.X) / mau, q = (w.X * dir.Y - w.Y * dir.X) / mau;
                    if (q < 0 || q > 1) continue;
                    if (t >= 0) duong = Math.Min(duong, t); else am = Math.Min(am, -t);
                }
            return duong == double.MaxValue || am == double.MaxValue ? double.MaxValue : duong + am;
        }

        /// Tia o + u t (t trong (eps, xa]) chạm cạnh gần nhất: t, hoặc null.
        static double? Tia(List<Point2d[]> canh, LuoiDoan l, List<Point2d[]> them, Point2d o, Vector2d u, double xa, double eps)
        {
            Point2d f = o + u * xa;
            double tot = double.MaxValue, x0 = Math.Min(o.X, f.X), y0 = Math.Min(o.Y, f.Y), x1 = Math.Max(o.X, f.X), y1 = Math.Max(o.Y, f.Y);
            IEnumerable<Point2d[]> ds = l.Tim(x0, y0, x1, y1).Select(j => canh[j]);
            if (them != null) ds = ds.Concat(them.Where(q => Math.Max(q[0].X, q[1].X) >= x0 && Math.Min(q[0].X, q[1].X) <= x1 && Math.Max(q[0].Y, q[1].Y) >= y0 && Math.Min(q[0].Y, q[1].Y) <= y1));
            foreach (Point2d[] sg in ds)
            {
                Point2d c = sg[0];
                Vector2d s = sg[1] - c;
                double mau = u.X * s.Y - u.Y * s.X;
                if (Math.Abs(mau) < 1e-9 * s.Length) continue;
                Vector2d w = c - o;
                double t = (w.X * s.Y - w.Y * s.X) / mau, q = (w.X * u.Y - w.Y * u.X) / mau;
                if (q < -1e-9 || q > 1 + 1e-9 || t <= eps || t > xa) continue;
                if (t < tot) tot = t;
            }
            return tot == double.MaxValue ? (double?)null : tot;
        }

        /// Thống kê cho kết quả spec (soát): số khối theo loại / nguồn, số cầu, số cửa và chú thích bỏ qua.
        static Dictionary<string, object> TomTatKhoi(NenKhoi n, GoiSpec g, bool xem)
        {
            Dictionary<string, object> t = new Dictionary<string, object> {
                { "dai_hatch", n.Khoi.Count(k => k.Loai == 1 && k.Nguon == "hatch") }, { "dai_pl", n.Khoi.Count(k => k.Loai == 1 && k.Nguon == "pl") },
                { "dai_2net", n.Khoi.Count(k => k.Nguon == "2net") }, { "cot", n.Khoi.Count(k => k.Loai == 2) }, { "cau", n.Cau.Count },
                { "cau_dai", n.CauDai.Count(x => x * n.M > KC_KHEP_DAI_M) }, { "cat_vong", n.CatVong }, { "thang_cat", n.ThangCat.Count }, { "khoang_thang", n.KhoangThang.Count }, { "ranh_cua", n.DsCua.Count }, { "bo_cua", n.BoCua }, { "ky_hieu_cua", n.HopCua.Count }, { "bo_chu_thich", n.BoChuThich }, { "mat", n.Mat.Count } };
            if (xem)
                t["ds_khoi"] = n.Khoi.Where(k => n.Khung == null || (k.X1 >= n.Khung[0] && k.X0 <= n.Khung[2] && k.Y1 >= n.Khung[1] && k.Y0 <= n.Khung[3])).Take(80).Select(k => k.Loai + " " + k.Nguon + " " + k.Vong.Count + ": " + string.Join(" | ", k.Vong.Select(vv => string.Join(" ", vv.Select(q => Lt(q.X - g.Gx).ToString(CultureInfo.InvariantCulture) + "," + Lt(q.Y - g.Gy).ToString(CultureInfo.InvariantCulture)))))).ToList();
            if (xem) t["hatch_bo"] = n.Go;
            if (xem) t["ds_ve"] = n.Ve.Select(v => v.Select(x => Math.Round(x, 1)).ToArray()).ToList();
            if (xem) t["ds_ranh_thang"] = n.RanhThang.Select(c => c.Select(q => new double[] { Lt(q.X - g.Gx), Lt(q.Y - g.Gy) }).ToArray()).ToList();
            if (xem) t["ds_doc_ve"] = n.DocVe.Select(c => c.Select(q => new double[] { Lt(q.X - g.Gx), Lt(q.Y - g.Gy) }).ToArray()).ToList();
            if (xem) t["ds_cat"] = n.DsCat.Select(c => c.Select(q => new double[] { Lt(q.X - g.Gx), Lt(q.Y - g.Gy) }).ToArray()).ToList();
            if (xem) t["ds_cua"] = n.DsCua.Select(c => c.Select(q => new double[] { Lt(q.X - g.Gx), Lt(q.Y - g.Gy) }).ToArray()).ToList();
            if (xem) t["ds_duong_cua"] = n.DuongCua.Select(c => c.Select(q => new double[] { Lt(q.X - g.Gx), Lt(q.Y - g.Gy) }).ToArray()).ToList();
            if (xem) t["ds_hop_cua"] = n.HopCua.Select(h => new[] { Lt(h[0] - g.Gx), Lt(h[1] - g.Gy), Lt(h[2] - g.Gx), Lt(h[3] - g.Gy) }).ToList();
            if (xem)
                t["ds_cau"] = n.Cau.Select(c => c.Select(q => new double[] { Lt(q.X - g.Gx), Lt(q.Y - g.Gy) }).ToArray()).ToList();
            return t;
        }
    }
}
