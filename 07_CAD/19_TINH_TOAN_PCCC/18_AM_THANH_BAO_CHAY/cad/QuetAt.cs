// Phép tính 18 — quét: mặt bằng của nền chung (QuetPhongTinh.cs) ⇒ MatBangAm của lõi: điểm đo, chỗ gắn tường, thiết bị âm thanh, hàm suy giảm qua vách. Nhắc block nghi là chuông, còi, loa mà chưa có mã. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_AT_DEN = "BC_DEN";                                  // đèn báo cháy: không phát âm, chỉ để biết phòng đã có đèn chớp
        const double TT_AT_TUONG = 0.2, TT_AT_BUOC = 0.5, TT_AT_VAT = 1.2;                   // m, quy ước: tâm ký hiệu đề xuất cách mặt tường (bằng bán kính ký hiệu thư viện); bước dò chỗ gắn tường; vật rời nhỏ hơn thế không chắn âm

        /// Đọc các mặt bằng trong cửa sổ h (WCS, đơn vị bản vẽ), nạp vào phiên và bản đồ. Trả số thiết bị phát âm.
        static int TT_AtQuet(Document doc, double[] h)
        {
            Database db = doc.Database; List<string> luuY = new List<string>(); List<MatBangMp> ds; HashSet<string> ma = new HashSet<string>(PhienAmThanh.MaQuet(), StringComparer.OrdinalIgnoreCase);
            Func<string, bool> la = s => ma.Contains(s) || string.Equals(s, TT_AT_DEN, StringComparison.OrdinalIgnoreCase);
            List<string> nghi; Dictionary<string, string> khoa;
            using (Transaction tr = db.TransactionManager.StartTransaction())   // bấm Esc giữa chừng: vùng vừa vẽ cũng bỏ, bản vẽ không đổi
            {
                Action traChu = TT_AtSuaChu(db, tr, h);
                ds = TT_MpQuet(doc, h, luuY);
                traChu();
                TT_MpThietBi(doc, ds, la, luuY);
                khoa = TT_AtKhoa(db, tr, la);
                nghi = TT_AtNghi(db, tr, h);
                tr.Commit();
            }
            List<MatBangAm> am = ds.ConvertAll(mb => TT_AtMatBang(mb, khoa, luuY));
            int so = am.Sum(m => m.Nguon.Count);
            TT_AtCungBanVe(doc);                                            // bản vẽ đã lưu tên khác: đổi tên phiên trước, không thì DatQuet bỏ hết số gõ tay
            PhienAmThanh.DatQuet(doc.Name, am);
            BanDoAt.Nap(ds);
            if (nghi.Count > 0) luuY.Insert(0, "Block nghi là chuông, còi, loa, tổ hợp nút ấn mà chưa có mã, đang KHÔNG tính: " + string.Join("; ", nghi) + ". Đúng là thiết bị thì gán mã bằng PCCC_GAN rồi quét lại.");
            if (so == 0) luuY.Insert(0, "Không thấy chuông, còi, loa nào có mã trong cửa sổ quét. Gán mã cho block có sẵn bằng PCCC_GAN rồi quét lại; bản vẽ chưa có thiết bị thì dùng phần đề xuất.");
            PhienAmThanh.LuuY.InsertRange(0, luuY);
            return so;
        }

        /// TT_HkTenPhong (13) chỉ đọc chữ nằm thẳng trên model space và nhận cả "ZONE 2", "1x2Cx2.5mm2" làm tên phòng. Mặt bằng kiến trúc là một block thì phòng mất tên, phòng nhỏ không tên lại bị gộp vào hành lang.
        /// Trong lúc quét: chép tên phòng đọc được trong block ra model space, tắt chữ ghi dây, zone. Gọi hàm trả về là bản vẽ như cũ.
        static Action TT_AtSuaChu(Database db, Transaction tr, double[] h)
        {
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
            List<DBText> tam = new List<DBText>(); List<Entity> tat = new List<Entity>(); double m = HeSoMet(db);
            foreach (ObjectId id in ms)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; DBText t = e as DBText; MText mt = e as MText;
                if (t == null && mt == null || !e.Visible || !TT_AT_CHU_DAY.IsMatch(t != null ? t.TextString : mt.Text)) continue;
                tr.GetObject(id, OpenMode.ForWrite, false, true); e.Visible = false; tat.Add(e);
            }
            foreach (KeyValuePair<Point2d, string> c in DungNenKhoi(db, tr, false, h).Chu)
            {
                string s = c.Value.Split('\r', '\n')[0].Trim();
                if (PhanLoaiHk.Nhom(s) == NhomHk.ChuaRo && PhienAmThanh.LoaiTheoTen(s).Ma == "KHAC" || TT_HK_CHU_THICH.IsMatch(ChuVn.BoDau(s).ToUpperInvariant()) || TT_AT_CHU_DAY.IsMatch(s)) continue;
                DBText t = new DBText { TextString = s, Height = 0.5 / m, Justify = AttachmentPoint.MiddleCenter, AlignmentPoint = new Point3d(c.Key.X, c.Key.Y, 0) };
                t.SetDatabaseDefaults(db); t.Layer = "0"; ms.AppendEntity(t); tr.AddNewlyCreatedDBObject(t, true); t.AdjustAlignment(db); tam.Add(t);
            }
            return delegate { foreach (DBText t in tam) t.Erase(); foreach (Entity e in tat) e.Visible = true; };
        }
        static readonly Regex TT_AT_GIENG = new Regex(@"^(GIENG )?THANG MAY\b|^GIENG\b|^HOP (KY THUAT|KT)\b|^HOP GEN\b|^TRUC KY THUAT\b");
        static readonly Regex TT_AT_CHU_DAY = new Regex(@"\b(ZONE|LOOP)\b|\b(ZONE|LOOP) ?\d|\dC? ?[xX] ?\d|MM2|mm2|mm²|^\s*L ?\d");

        /// Vật nhỏ không phải một khúc của tường: cột đứng riêng, ký hiệu thiết bị bị đọc thành khối đặc. Âm vòng qua, không chắn.
        /// Đi một vòng sát quanh vật: gặp tường, cửa không quá một đoạn liền thì bỏ vật đi không hở tường; gặp hai đoạn trở lên thì vật đang bịt tường (cột trong tường, mẩu tường giữa hai cửa).
        static bool TT_AtVatNho(Vach v, CoVach co)
        {
            if (v.Loai != LoaiVach.Tuong || !v.Kin || v.Vong.Count == 0) return false;
            const double SAT = 0.05, BUOC = 0.03;                           // m
            double x0 = v.Vong[0].Min(q => q[0]) - SAT, x1 = v.Vong[0].Max(q => q[0]) + SAT, y0 = v.Vong[0].Min(q => q[1]) - SAT, y1 = v.Vong[0].Max(q => q[1]) + SAT, r = x1 - x0, c = y1 - y0;
            if (r > TT_AT_VAT + 2 * SAT || c > TT_AT_VAT + 2 * SAT) return false;
            List<Vach> gan = co.Ds.FindAll(k => k != v && k.Kin && k.Vong.Count > 0 && k.Vong[0].Exists(q => q[0] >= x0) && k.Vong[0].Exists(q => q[0] <= x1) && k.Vong[0].Exists(q => q[1] >= y0) && k.Vong[0].Exists(q => q[1] <= y1));
            int n = (int)Math.Ceiling(2 * (r + c) / BUOC), doan = 0;
            Func<int, double[]> diem = delegate(int k)
            {
                double t = 2 * (r + c) * k / n;
                return t < r ? new double[] { x0 + t, y0 } : t < r + c ? new double[] { x1, y0 + t - r } : t < 2 * r + c ? new double[] { x1 - (t - r - c), y1 } : new double[] { x0, y1 - (t - 2 * r - c) };
            };
            bool[] vuong = new bool[n];
            for (int k = 0; k < n; k++)
            {
                double[] a = diem(k), b = diem((k + 1) % n);
                vuong[k] = co.BiChan(a[0], a[1], b[0], b[1]) || gan.Exists(g => PhongMp.TrongDaGiac(g.Vong[0], a[0], a[1]) && !g.Vong.Skip(1).Any(l => PhongMp.TrongDaGiac(l, a[0], a[1])));
            }
            for (int k = 0; k < n; k++) if (vuong[k] && !vuong[(k + n - 1) % n]) doan++;
            return doan <= 1 && vuong.Contains(false);
        }

        static MatBangAm TT_AtMatBang(MatBangMp mb, Dictionary<string, string> khoa, List<string> luuY)
        {
            CoVach vach = mb.Vach;
            while (true)                                                    // lặp: vật nằm lọt trong vật khác (chữ trong ô ký hiệu) chỉ lộ ra sau khi bỏ vật ngoài
            {
                KiemEsc();
                List<Vach> chan = vach.Ds.FindAll(v => !TT_AtVatNho(v, vach));
                if (chan.Count == vach.Ds.Count) break;
                vach = new CoVach(chan);
            }
            int bo = mb.Vach.Ds.Count - vach.Ds.Count;
            if (bo > 0) luuY.Add((mb.Ten == "" ? "" : mb.Ten + ": ") + bo + " vật rời nhỏ hơn " + SoVn.VietGon(TT_AT_VAT, 1) + " m (cột đứng riêng, ký hiệu) coi như không chắn âm (quy ước).");
            MatBangAm m = new MatBangAm { Ten = mb.Ten, GocX = mb.GocX, GocY = mb.GocY };
            CoVach tuong = new CoVach(mb.Vach.Ds.FindAll(v => v.Loai == LoaiVach.Tuong)), o = new CoVach(mb.Vach.Ds.FindAll(v => v.Loai != LoaiVach.Tuong));
            for (int i = 0; i < mb.Phong.Count; i++)
            {
                KiemEsc();
                PhongMp p = mb.Phong[i]; LuoiDiem l = BanDoAt.Luoi(p, mb.Vach);
                PhongAm a = new PhongAm { Ten = p.Ten, LyDoBo = p.LyDoBo == "" && TT_AT_GIENG.IsMatch(ChuVn.BoDau(p.Ten).ToUpperInvariant()) ? "Giếng thang, hộp kỹ thuật: không có người" : p.LyDoBo, Dt = p.A(), X = (p.Bien.Min(q => q[0]) + p.Bien.Max(q => q[0])) / 2, Y = (p.Bien.Min(q => q[1]) + p.Bien.Max(q => q[1])) / 2,
                    CoDen = mb.Tb.Exists(t => t.Phong == i && string.Equals(t.Ma, TT_AT_DEN, StringComparison.OrdinalIgnoreCase)) };
                for (int k = 0; k < l.Trong.Length; k++) if (l.Trong[k]) a.Diem.Add(new double[] { l.X(k), l.Y(k) });
                a.Tuong = TT_AtChoGan(p, tuong, o);
                m.Phong.Add(a);
            }
            foreach (TbMp t in mb.Tb)
            {
                if (string.Equals(t.Ma, TT_AT_DEN, StringComparison.OrdinalIgnoreCase)) continue;
                string kh; khoa.TryGetValue(TT_AtCho(t.Ma, t.X + mb.GocX, t.Y + mb.GocY), out kh);
                m.Nguon.Add(new NguonAm { Ma = t.Ma, Khoa = kh ?? "", X = t.Xt, Y = t.Yt, Phong = t.Phong });
            }
            m.Vach = ds =>
            {
                Dictionary<int, double> nho = new Dictionary<int, double>();    // PhienAmThanh.DeltaL mỗi lần đọc lại ba ô: nhớ theo bộ ba số vách, bỏ khi tính lượt mới
                return (i, x, y) =>
                {
                    double ax = ds[i].X, ay = ds[i].Y;
                    if (!vach.BiChan(ax, ay, x, y)) return 0;
                    List<CatVach> c = vach.Cat(ax, ay, x, y); double dai = Math.Sqrt((x - ax) * (x - ax) + (y - ay) * (y - ay));
                    c.RemoveAll(v => v.Loai == LoaiVach.Cua && v.Ra >= dai - 1e-6); // điểm đứng ngay trong ô cửa: chưa qua cánh cửa
                    if (c.Count == 0) return 0;
                    int t = c.Count(v => v.Loai == LoaiVach.Tuong), cu = c.Count(v => v.Loai == LoaiVach.Cua), k = c.Count(v => v.Loai == LoaiVach.Kinh), so = t * 1000000 + cu * 1000 + k; double dl;
                    if (!nho.TryGetValue(so, out dl)) nho[so] = dl = PhienAmThanh.DeltaL(t, cu, k);
                    return dl;
                };
            };
            return m;
        }

        /// Chỗ gắn tường được dọc ranh phòng: ranh tựa vào tường thật, không trùng cửa, cửa sổ.
        static List<double[]> TT_AtChoGan(PhongMp p, CoVach tuong, CoVach o)
        {
            List<double[]> kq = new List<double[]>();
            foreach (List<double[]> v in new List<List<double[]>>(p.Lo) { p.Bien })
                for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
                {
                    double dx = v[i][0] - v[j][0], dy = v[i][1] - v[j][1], dai = Math.Sqrt(dx * dx + dy * dy); int n = (int)Math.Ceiling(dai / TT_AT_BUOC);
                    for (int k = 0; k < n; k++)
                    {
                        double x = v[j][0] + dx * (k + 0.5) / n, y = v[j][1] + dy * (k + 0.5) / n;
                        if (!tuong.Gan(x, y, TT_MP_TUA) || o.Gan(x, y, TT_AT_TUONG)) continue;
                        foreach (int s in new int[] { 1, -1 })
                        {
                            double[] q = { x - s * dy / dai * TT_AT_TUONG, y + s * dx / dai * TT_AT_TUONG };
                            if (p.Trong(q[0], q[1]) && p.ToiRanh(q[0], q[1]) >= TT_AT_TUONG - 1e-6 && !tuong.TrongTuong(q[0], q[1])) { kq.Add(q); break; }
                        }
                    }
                }
            return kq;
        }

        static string TT_AtCho(string ma, double x, double y) { return ma.ToUpperInvariant() + "|" + Math.Round(x, 3) + "|" + Math.Round(y, 3); }

        /// Mã + chỗ (m, WCS) ⇒ handle block trên model space (block lồng, MINSERT: thêm số thứ tự), để nhận lại số gõ riêng của từng thiết bị ở lần quét sau.
        static Dictionary<string, string> TT_AtKhoa(Database db, Transaction tr, Func<string, bool> laMa)
        {
            Dictionary<string, string> kq = new Dictionary<string, string>(); double m = HeSoMet(db);
            BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), Khu = new List<Khu>(), HeSo = m, Kq = new KetQua() };
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; int n = 0;
                if (br != null) TT_MpGomTb(br, Matrix3d.Identity, 0, bc, delegate(string ma, Point2d p)
                {
                    string c = TT_AtCho(ma, p.X * m, p.Y * m), k = br.Handle.ToString() + (n++ == 0 ? "" : "/" + n);
                    if (laMa(ma) && !kq.ContainsKey(c)) kq[c] = k;
                });
            }
            return kq;
        }

        // ---------- block nghi là thiết bị âm thanh ----------

        static readonly Regex TT_AT_NGHI = new Regex(@"(?<![A-Z])(CHUONG|COI|LOA|NUT (NHAN|AN)|BELL|HORN|SPEAKER|SIREN|SOUNDER|STROBE)(?![A-Z])"), TT_AT_WATT = new Regex(@"^\s*\d+([.,]\d+)?\s*W\s*$");

        /// "TÊN BLOCK (số lượng)" của các block chưa có mã mà tên, layer, hoặc chữ công suất bên trong ("6W") gợi ý là chuông, còi, loa.
        static List<string> TT_AtNghi(Database db, Transaction tr, double[] h)
        {
            BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), Khu = new List<Khu>(), HeSo = 1, Kq = new KetQua() };
            Dictionary<ObjectId, Dictionary<string, int>> nho = new Dictionary<ObjectId, Dictionary<string, int>>(); Dictionary<string, int> kq = new Dictionary<string, int>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (br == null) continue;
                bool trong;
                try { double[] b = HopWcs(br.GeometricExtents, Matrix3d.Identity); trong = b[0] <= h[2] && b[2] >= h[0] && b[1] <= h[3] && b[3] >= h[1]; }
                catch (System.Exception) { trong = TT_HkTrong(h, new Point2d(br.Position.X, br.Position.Y)); }
                if (trong) TT_AtNghi1(br, bc, nho, kq, 0);
            }
            return kq.OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Take(12).Select(p => p.Key + " (" + p.Value + ")").ToList();
        }

        static void TT_AtNghi1(BlockReference br, BoiCanh bc, Dictionary<ObjectId, Dictionary<string, int>> nho, Dictionary<string, int> kq, int sau)
        {
            if (!br.Visible || br is Table || br.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase)) return;
            BlockTableRecord btr = (BlockTableRecord)bc.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
            if (btr.IsFromExternalReference || btr.IsDependent || MaThietBi(br, bc) != null) return;
            string ten = TenBlock(br, bc.Tr);
            if (ten.StartsWith("TT_MP_", StringComparison.Ordinal) || ten.StartsWith(KyHieuSd.TIEN_TO_BLOCK, StringComparison.OrdinalIgnoreCase)) return; // bản đồ, sơ đồ do plugin vẽ
            Dictionary<string, int> con;
            if (!nho.TryGetValue(btr.ObjectId, out con))
            {
                nho[btr.ObjectId] = con = new Dictionary<string, int>(); bool watt = false;
                foreach (ObjectId id in btr)
                {
                    DBObject e = bc.Tr.GetObject(id, OpenMode.ForRead); BlockReference b = e as BlockReference; MText mt = e as MText; DBText t = e as DBText;
                    watt |= TT_AT_WATT.IsMatch(mt != null ? mt.Text : t != null ? t.TextString : "");
                    if (b != null && sau < SAU_TOI_DA) TT_AtNghi1(b, bc, nho, con, sau + 1);
                }
                if (watt) { con.Clear(); con[""] = 1; }                     // "" = chính block này
            }
            if (con.ContainsKey("") || TT_AT_NGHI.IsMatch(ChuVn.BoDau(ten + " | " + br.Layer).ToUpperInvariant())) { int n; kq.TryGetValue(ten, out n); kq[ten] = n + 1; return; }
            foreach (KeyValuePair<string, int> p in con)
            {
                string t = p.Key.Contains(" trong block ") ? p.Key : p.Key + " trong block " + ten; int n;
                kq.TryGetValue(t, out n); kq[t] = n + p.Value;
            }
        }
    }
}
