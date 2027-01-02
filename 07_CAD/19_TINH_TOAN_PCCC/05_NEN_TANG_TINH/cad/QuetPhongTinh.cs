// Nền chung của phép tính 14, 17, 18 — đọc mặt bằng: cửa sổ quét ⇒ từng tầng (MatBangMp): phòng, tường, cửa, kính; thiết bị theo mã vật tư. C# 5.
// Nhận vùng, tách tầng, tên phòng, ô cửa đều gọi hàm có sẵn (NhanVung.cs, KhoiCung.cs, TuDongHk.cs, QuetHk.cs).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double TT_MP_TUA = 0.15, TT_MP_HO_NHAC = 1, TT_MP_CUA_MIN = 0.3; // m, quy ước: ô hẹp hơn CUA_MIN không phải cửa; ranh cách nét tường trong thế là tựa vào tường; phòng hở nhiều hơn thế thì nhắc
        const double TT_MP_VO = 0.5, TT_MP_ROI = 0.05; // m, quy ước: hai ranh cách nhau trong thế là của cùng một phòng (vẽ lại theo tim hay mép ngoài tường); hình cách ranh phòng từ thế trở lên là đứng rời

        /// h: cửa sổ {x0, y0, x1, y1}, WCS, đơn vị bản vẽ. Mỗi mặt bằng có tên tầng một phần tử; tầng nào hỏng thì ghi luuY và bỏ qua, hỏng hết thì ném lỗi.
        /// Tầng chưa có vùng trên layer PCCC_VUNG thì máy tự nhận và VẼ vùng ở đó như PCCC_TT_HK_TUDONG.
        static List<MatBangMp> TT_MpQuet(Document doc, double[] h, List<string> luuY)
        {
            TT_CanModel(doc.Editor);
            KiemDonVi(doc);
            double m = HeSoMet(doc.Database);
            if ((h[2] - h[0]) * m < 1 || (h[3] - h[1]) * m < 1) throw new System.Exception("cửa sổ quét nhỏ hơn 1 m: bấm hai góc quanh cả mặt bằng");
            List<MatBangMp> kq = new List<MatBangMp>(); List<string> hong = new List<string>();
            int han = hanChot;                                          // spec có hạn chung; lệnh gõ tay đặt hạn từng tầng, như TT_HkCaLuot
            foreach (TT_TangHk t in TT_HkTachTang(doc.Database, h, m))
            {
                try
                {
                    if (han == 0) hanChot = (Environment.TickCount + HAN_SPEC_S * 1000) | 1;
                    kq.Add(TT_MpTang(doc, t, m, luuY));
                }
                catch (System.Exception ex)
                {
                    if (TT_HkPhaiDung(ex, han)) throw;
                    hong.Add((t.Ten == "" ? "Cửa sổ quét" : t.Ten) + ": " + ex.Message);
                }
                finally { hanChot = han; }
            }
            if (kq.Count == 0) throw new System.Exception(string.Join("; ", hong));
            luuY.AddRange(hong.Select(s => s + ". Tầng này chưa tính."));
            return kq;
        }

        static MatBangMp TT_MpMatBang(Document doc, TT_TangHk t, double m, List<string> luuY)
        {
            Database db = doc.Database;
            string o = t.Ten == "" ? "" : t.Ten + ": ";
            double[] g = { t.H[0] * m, t.H[1] * m };
            MatBangMp mb = new MatBangMp { Ten = t.Ten, Chu = t.Chu, SoTang = t.SoTang, GocX = g[0], GocY = g[1], M = m, H = t.H };
            Func<List<List<Point2d>>> docVung = () => TT_MpDocVung(db, t.H);
            List<List<Point2d>> co = docVung();
            bool san = co.Count > 0; string ho = "";
            if (!san)
            {
                ho = TT_HkNhanVung(doc.Editor, db, t.H, m);
                TT_MpTheoMat(db, t.H, m, o, mb.LuuY);                       // LocNetMp.cs
                co = docVung();
                if (co.Count == 0) throw new System.Exception("bộ nhận vùng không ra gian phòng nào: vẽ polyline kín quanh từng phòng trên layer " + LAYER_VUNG + " rồi chạy lại");
                mb.LuuY.Add(o + "máy tự nhận " + co.Count + " vùng, vẽ trên layer " + LAYER_VUNG + ": soát ranh vùng trước khi dùng kết quả.");
            }
            else mb.LuuY.Add(o + "dùng " + co.Count + " vùng có sẵn trên layer " + LAYER_VUNG + ", máy không tự nhận thêm vùng.");

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = DungNenKhoi(db, tr, false, t.H); TT_MpVachMotNet(nk, t.H);
                List<KeyValuePair<List<Point2d>, string>> bo = TT_HkVungBo(db, tr, t.H, m); // buồng thang, thang máy, WC, hộp kỹ thuật
                List<List<Point2d>> moiVung = co.Concat(bo.Select(b => b.Key)).ToList(); List<string> ngoaiVung = TT_MpTenNgoai(nk, t.H, moiVung);
                ngoaiVung.AddRange(ho.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries).Where(x => !ngoaiVung.Exists(y => y.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0) && !nk.Chu.Exists(c => c.Value.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0 && moiVung.Exists(v => TrongDaGiac(v, c.Key)))).ToList()); // bộ nhận vùng rút gọn tên
                TT_MpThangNgoai(nk, moiVung, o, mb);
                if (ngoaiVung.Count > 0) mb.LuuY.Add(o + "phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: " + string.Join(", ", ngoaiVung) + ". Cần tính thì vẽ polyline kín trên layer " + LAYER_VUNG + (san ? ", hoặc xoá hết vùng của tầng để máy nhận lại," : "") + " rồi chạy lại.");
                List<Point2d[]> cat = new List<Point2d[]>(nk.DsCat);    // TT_HkGopHanhLang ghi thêm vào DsCat
                List<TT_VungHk> ds = new List<TT_VungHk>();
                foreach (List<Point2d> d in co)
                {
                    TT_VungHk v = TT_HkVungMoi(d, m);
                    if (v.A >= 0.01 && !ds.Exists(c => TT_HkTrung(v, c))) ds.Add(v);
                }
                List<string> ngo, qua = new List<string>();
                TT_HkGopHanhLang(db, tr, ds, nk, ThamSoHk.TaoCongTrinh(), m, qua, out ngo);
                int chinh = ds.Count; List<string> lyDo = new List<string>();
                foreach (KeyValuePair<List<Point2d>, string> b in bo)
                {
                    TT_VungHk v = TT_HkVungMoi(b.Key, m); Point2d p = DiemTrongMat(v.D);
                    if (ds.Exists(c => TT_HkTrung(v, c) || TrongDaGiac(c.D, p) && c.D.TrueForAll(q => CachVien(v.D, q) * m <= TT_MP_VO))) continue; // người dùng vẽ vùng cho chính phòng này; còn nằm lọt giữa phòng lớn hơn thì thành lỗ
                    ds.Add(v); lyDo.Add(b.Value == "" ? "bộ nhận vùng bỏ" : b.Value);
                }
                int[] tt = Enumerable.Range(0, ds.Count).OrderByDescending(i => ds[i].A).ToArray(); // lớn trước: lỗ của lỗ không bị trừ hai lần
                int chong = 0;
                for (int a = 0; a < tt.Length; a++)
                    for (int b = a + 1; b < tt.Length; b++)
                    {
                        TT_VungHk lon = ds[tt[a]], nho = ds[tt[b]];
                        int qh = TT_HkQuanHe(nho, lon, 0.005 / m);
                        Point2d p = DiemTrongMat(nho.D);
                        if (qh == 3) chong++;
                        else if (qh == 1 && !lon.Lo.Exists(l => TrongDaGiac(l.D, p))) lon.Lo.Add(nho);
                    }
                if (chong > 0) mb.LuuY.Add(o + chong + " cặp vùng chồng một phần lên nhau: thiết bị ở chỗ chồng chỉ tính cho một phòng, sửa ranh trên layer " + LAYER_VUNG + ".");
                string[] ten = TT_HkTenPhong(db, tr, ds, m);            // sau khi có lỗ: chữ trong lõi không thành tên phòng bao ngoài
                HashSet<KhoiRan> oBac = TT_MpBac(nk); List<string> ngoThang = new List<string>();
                List<Point2d[]> netBac = TT_MpNetBac(nk, oBac);         // vùng người dùng vẽ quanh thang mà không ghi tên: không gọi là buồng thang thì ba phép tính bỏ qua, không báo
                for (int i = 0; i < ds.Count; i++)
                {
                    PhongMp p = new PhongMp { Ten = ten[i], LyDoBo = i < chinh ? "" : lyDo[i - chinh], Bien = TT_HkCucBo(ds[i].D, g, m) };
                    if (p.LyDoBo != "" && TT_HK_KHONG_TEN.IsMatch(p.Ten)) p.Ten = char.ToUpper(p.LyDoBo[0]) + p.LyDoBo.Substring(1);
                    foreach (TT_VungHk l in ds[i].Lo) p.Lo.Add(TT_HkCucBo(l.D, g, m));
                    TT_VgMp vg = TT_MpVg(ds[i].D, m, null);
                    if (i < chinh && TT_HK_KHONG_TEN.IsMatch(ten[i]) && ds[i].A <= TT_MP_THANG_MAX && TT_MpThang(nk, vg, netBac, m))
                        if (TT_MpChacThang(nk, vg, oBac, netBac, p, m)) { ten[i] = p.Ten = "Buồng thang"; p.TenMay = true; } else ngoThang.Add(SoVn.VietGon(p.A(), 1) + " m² ở " + ToaDoGon(DiemTrongMat(ds[i].D)));
                    NhomHk n = PhanLoaiHk.Nhom(p.Ten);
                    p.HanhLang = p.LyDoBo == "" && (n == NhomHk.HanhLang || ds[i].Manh.Count > 0 || n == NhomHk.ChuaRo && (LaHanhLangKhoi(nk, ds[i].D) || TT_MpDangHanhLang(p)));
                    if (p.HanhLang && TT_HK_KHONG_TEN.IsMatch(p.Ten)) p.Ten = "Hành lang " + p.Ten.Substring(5);
                    mb.Phong.Add(p);
                }
                if (ngoThang.Count > 0) mb.LuuY.Add(o + "vùng có bậc thang mà không ghi tên, máy chưa chắc là buồng thang: " + string.Join("; ", ngoThang.Take(6)) + (ngoThang.Count > 6 ? "..." : "") + ". Ghi chữ BUỒNG THANG hay HÀNH LANG vào trong vùng rồi quét lại.");
                TT_MpVach(nk, cat, mb, g, o);
                for (int i = 0; i < chinh; i++)                         // TT_HkGopHanhLang ghép mảnh theo hình: phòng chữ L rộng hơn 3 m, chỉ một lối vào là phòng cụt, không phải hành lang
                {
                    PhongMp p = mb.Phong[i];
                    if (!p.HanhLang || PhanLoaiHk.Nhom(ten[i]) != NhomHk.ChuaRo || mb.Cua.Count(c => c.Loai != LoaiVach.Kinh && (c.A == i || c.B == i)) > 1 || p.RanhHo > TT_MP_CUA_MIN || TT_MpRong(p) <= 3) continue;
                    p.HanhLang = false; if (p.Ten.StartsWith("Hành lang ") && TT_HK_KHONG_TEN.IsMatch(ten[i])) p.Ten = ten[i];
                }
                tr.Commit();
            }
            if (t.SoTang > 1) mb.LuuY.Add(o + "mặt bằng \"" + t.Chu + "\" dùng cho " + t.SoTang + " tầng: kết quả là của MỘT tầng.");
            luuY.AddRange(mb.LuuY);
            return mb;
        }

        /// Vùng PCCC_VUNG trong cửa sổ như VungCoSan, nhưng cạnh cung được chia nhỏ, không thành dây cung. model: đọc Model, không theo không gian đang mở.
        static List<List<Point2d>> TT_MpDocVung(Database db, double[] h, bool model = false)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(model ? SymbolUtilityServices.GetBlockModelSpaceId(db) : db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e == null || !string.Equals(e.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) continue;
                    List<Point2d> d = TT_HkDaGiac(e);
                    if (d != null && d.Count > 2 && TT_HkTrong(h, DiemTrongMat(d))) kq.Add(d);
                }
                tr.Commit();
            }
            return kq;
        }

        static readonly Regex TT_MP_TEN = new Regex(@"\b(CAN HO|BEP|LAM VIEC)\b"), TT_MP_THANG = new Regex(@"\b(THANG|DEM)\b");

        /// Chữ giống tên phòng trong khung h mà không nằm trong vùng nào. Không dùng TT_HkTenNgoai: hàm đó bỏ phòng ngủ, văn phòng, phòng kỹ thuật... vì D.2 không bắt hút khói. Chữ WC, trục kỹ thuật thì bỏ, ba phép tính đều không tính.
        static List<string> TT_MpTenNgoai(NenKhoi nk, double[] h, List<List<Point2d>> vung)
        {
            List<string> kq = new List<string>();
            foreach (KeyValuePair<Point2d, string> c in nk.Chu)
            {
                string s = TT_MpGiai((TT_MpTen(c.Value) ?? c.Value).Split('\r', '\n')[0].Trim()), du = Regex.Replace(s, @"^P\s*\.\s*(?=\p{L}{2})", "PHÒNG ", RegexOptions.IgnoreCase), kd = ChuVn.BoDau(du).ToUpperInvariant();
                if (!TT_HkTrong(h, c.Key) || s.Length > 40 || kq.Contains(s) || kd.StartsWith("TANG", StringComparison.Ordinal) || TT_HK_CHU_THICH.IsMatch(kd) || vung.Exists(v => TrongDaGiac(v, c.Key))) continue;
                NhomHk n = PhanLoaiHk.Nhom(du);
                if (n == NhomHk.Khong ? TT_MP_THANG.IsMatch(kd) : n != NhomHk.ChuaRo && n != NhomHk.NgoaiD2 || TT_HK_TEN_UU_TIEN.IsMatch(kd) || TT_MP_TEN.IsMatch(kd)) kq.Add(s);
            }
            return kq;
        }

        /// Tường, cột từ khối cứng; ô giữa hai đầu tường xếp thành cửa, kính hay ô trống; đo chỗ ranh phòng không tựa vào đâu.
        static void TT_MpVach(NenKhoi nk, List<Point2d[]> cat, MatBangMp mb, double[] g, string o)
        {
            double m = nk.M; List<Vach> ds = new List<Vach>(), mo = new List<Vach>();
            Func<LoaiVach, KhoiRan, Vach> khoiVach = (l, k) => new Vach { Loai = l, Kin = true, To = k.Nguon == "hatch", Vong = k.Vong.ConvertAll(v => TT_HkCucBo(v, g, m)) }; Func<KhoiRan, Vach> vach = k => khoiVach(LoaiVach.Tuong, k);
            // Hình nhỏ không tô (polyline kín cỡ cột, cặp hai nét ngắn), đứng rời giữa phòng: trên bản vẽ thật là bàn ghế. Cột có tô thì khối hatch trùng chỗ vẫn chắn tia
            List<KhoiRan> ngo = new List<KhoiRan>(); HashSet<KhoiRan> bac = TT_MpBac(nk, ngo); bac.RemoveWhere(k => k.Nguon == "hatch" || TT_MpDocVe(nk, k) || TT_MpNganPhong(nk, k, mb, g, ngo.Contains(k))); // bậc thang là sàn; vách giữa hai vế, khối ngăn hai phòng vẫn là tường
            ngo = ngo.FindAll(bac.Contains); mb.Bac = new CoVach(TT_MpNetBac(nk, TT_MpBac(nk)).ConvertAll(s => new Vach(LoaiVach.LoMo, false, TT_HkCucBo(s.ToList(), g, m).ToArray())));
            if (ngo.Count > 0) mb.LuuY.Add(o + ngo.Count + " khối kề bậc thang, dày bằng bậc, máy đang coi là bậc nên ánh sáng và âm đi qua, ở " + string.Join("; ", ngo.Take(6).Select(k => ToaDoGon(new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2)))) + (ngo.Count > 6 ? "..." : "") + ". Khối nào là tường thì tô hatch rồi quét lại.");
            mo.AddRange(bac.Select(k => khoiVach(LoaiVach.LoMo, k))); // ranh phòng nằm trên mép bậc: lối đi mở, không phải ranh hở
            List<KhoiRan> khoi = nk.Khoi.FindAll(k => !bac.Contains(k)), roi = khoi.FindAll(k => k.Loai == 2 && k.Nguon == "pl" || k.Nguon == "2net" && Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * m <= KC_COT_MAX_M);
            ds.AddRange(khoi.Except(roi).Select(vach));
            while (true)                                                // khối chạm vào thứ đã là tường thì cũng là tường, lan dần tới khi hết
            {
                CoVach chac = new CoVach(ds.ToList());
                List<KhoiRan> dinh = roi.FindAll(k =>
                {
                    double x = (k.X0 + k.X1) / 2 * m - g[0], y = (k.Y0 + k.Y1) / 2 * m - g[1]; int i = mb.PhongTai(x, y);
                    if (i < 0 || chac.TrongTuong(x, y)) return true;
                    List<double[]> v = TT_HkCucBo(k.Vong[0], g, m); PhongMp p = mb.Phong[i];
                    for (int a = 0, b = v.Count - 1; a < v.Count; b = a++)
                    {
                        double dx = v[a][0] - v[b][0], dy = v[a][1] - v[b][1]; int n = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy) / 0.05));
                        for (int s = 0; s < n; s++) { double qx = v[b][0] + dx * s / n, qy = v[b][1] + dy * s / n; if (!p.Trong(qx, qy) || p.ToiRanh(qx, qy) < TT_MP_ROI || chac.Gan(qx, qy, 0.03)) return true; }
                    }
                    return false;
                });
                if (dinh.Count == 0) break;
                ds.AddRange(dinh.Select(vach)); roi.RemoveAll(dinh.Contains);
            }
            mb.Roi = roi.ConvertAll(k => vach(k));
            if (roi.Count > 0)
                mb.LuuY.Add(o + roi.Count + " hình nhỏ không tô đứng rời giữa phòng (" + string.Join("; ", roi.GroupBy(k => SoVn.VietGon(Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * m, 2) + " × " + SoVn.VietGon(Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * m, 2) + " m").OrderByDescending(x => x.Count()).Take(6).Select(x => x.Count() + " hình " + x.Key + " ở " + string.Join("; ", x.Take(3).Select(k => ToaDoGon(new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2)))) + (x.Count() > 3 ? "..." : "")))
                    + "): máy coi là bàn ghế, không chắn ánh sáng và âm. Hình nào là cột thì tô hatch rồi chạy lại.");
            foreach (List<Point2d> q in TT_MpCauThat(nk, bac))
            {
                KiemEsc();
                if (q.Count != 4) continue;
                int c = TT_HkCuaO(nk, q);
                LoaiVach loai = c == 0 ? LoaiVach.LoMo : q[1].GetDistanceTo(q[2]) * m < TT_MP_CUA_MIN ? LoaiVach.Tuong : LaCuaSo(nk, q) ? LoaiVach.Kinh : LoaiVach.Cua; // ô ngắn có nét ngang: góc tường, không phải cửa
                (c == 0 ? mo : ds).Add(new Vach { Loai = loai, Kin = true, Vong = new List<List<double[]>> { TT_HkCucBo(q, g, m) } });
                TT_MpCua(nk, mb, loai, q[1] + (q[0] - q[1]) * 0.5, q[2] + (q[3] - q[2]) * 0.5, q[1].GetDistanceTo(q[2]) * m, c != 2, g);
            }
            foreach (Point2d[] s in nk.DsCua)
            {
                ds.Add(new Vach { Loai = LoaiVach.Cua, Vong = new List<List<double[]>> { TT_HkCucBo(s.ToList(), g, m) } });
                TT_MpCua(nk, mb, LoaiVach.Cua, s[0], s[1], s[0].GetDistanceTo(s[1]) * m, true, g);
            }
            // Nét tường vẽ suốt qua ô cửa: bộ nhận vùng thấy tường đặc, chỉ còn ký hiệu cánh. Ghi vào danh sách cửa (phép tính 14 cần), còn tia vẫn tính như qua tường
            int truoc = mb.Cua.Count; CoVach dac = new CoVach(ds);
            foreach (Point2d[] s in TT_MpGhepCanh(nk, TT_MpCanhRoi(nk, mb, g))) TT_MpCua(nk, mb, LoaiVach.Cua, s[0], s[1], s[0].GetDistanceTo(s[1]) * m, true, g);
            int suot = mb.Cua.Skip(truoc).Count(c => dac.Gan(c.X, c.Y, TT_MP_TUA)); // cửa trên vách kính một nét, không đọc ra tường: tia vẫn đi qua
            if (suot > 0) mb.LuuY.Add(o + suot + " cửa có nét tường vẽ suốt qua ô: đã đếm là cửa, nhưng ánh sáng và âm qua đó đang tính như qua tường.");
            mb.Vach = new CoVach(ds);
            TT_MpBuongKin(nk, mb, g, o);
            int chuaChac = mb.Cua.Count(c => !c.Chac);
            if (chuaChac > 0) mb.LuuY.Add(o + chuaChac + " ô có nét chắn ngang mà không chắc là cửa, đang coi là cửa đóng.");

            mo.AddRange(cat.Select(s => new Vach { Loai = LoaiVach.LoMo, Vong = new List<List<double[]>> { TT_HkCucBo(s.ToList(), g, m) } }));
            CoVach tua = new CoVach(ds.Concat(mo).ToList());
            foreach (PhongMp p in mb.Phong.Where(x => x.LyDoBo == ""))
            {
                foreach (List<double[]> v in new List<List<double[]>>(p.Lo) { p.Bien })
                    for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
                    {
                        double dx = v[i][0] - v[j][0], dy = v[i][1] - v[j][1], dai = Math.Sqrt(dx * dx + dy * dy); int n = (int)Math.Ceiling(dai / 0.25);
                        for (int k = 0; k < n; k++) if (!tua.Gan(v[j][0] + dx * (k + 0.5) / n, v[j][1] + dy * (k + 0.5) / n, TT_MP_TUA)) p.RanhHo += dai / n;
                    }
            }
            List<PhongMp> hoTen = mb.Phong.FindAll(p => p.RanhHo > TT_MP_HO_NHAC);
            if (hoTen.Count > 0) mb.LuuY.Add(o + "ranh phòng không tựa vào tường nào đọc được, ánh sáng và âm đi xuyên qua chỗ đó: " + string.Join("; ", hoTen.Take(6).Select(p => p.Ten + " " + SoVn.VietGon(p.RanhHo, 1) + " m")) + (hoTen.Count > 6 ? "..." : "") + ".");
        }

        /// Khối nằm trên ranh hai phòng: tâm không ở trong phòng nào, hoặc hai phía cạnh dài là hai phòng khác nhau. Khối chắc là bậc (ngo = false) thì ranh phải đi xuyên qua thân khối: ranh hành lang hay nằm ngay mép bậc ngoài cùng.
        static bool TT_MpNganPhong(NenKhoi nk, KhoiRan k, MatBangMp mb, double[] g, bool ngo)
        {
            double m = nk.M; List<Point2d> v = k.Vong[0]; Vector2d u = Enumerable.Range(0, v.Count).Select(i => v[(i + 1) % v.Count] - v[i]).OrderByDescending(d => d.Length).First().GetNormal(), w = new Vector2d(-u.Y, u.X);
            Func<double, int> phong = s => mb.PhongTai(((k.X0 + k.X1) / 2 + w.X * s) * m - g[0], ((k.Y0 + k.Y1) / 2 + w.Y * s) * m - g[1]);
            double nua = TT_MpKeo(k, w.X, w.Y) / 2; int a = phong(nua + 0.1 / m), b = phong(-nua - 0.1 / m), c = phong(0);
            return c < 0 || a >= 0 && b >= 0 && a != b && (ngo || mb.Phong[c].ToiRanh((k.X0 + k.X1) / 2 * m - g[0], (k.Y0 + k.Y1) / 2 * m - g[1]) < nua * m - 0.02);
        }

        /// Khối trong thân vế, dài theo phương vế hơn phương bậc: vách giữa hai vế, không phải bậc. Tay vịn vẽ hai nét cũng vào đây: chưa chắc thì cho chắn.
        static bool TT_MpDocVe(NenKhoi nk, KhoiRan k)
        {
            double x = (k.X0 + k.X1) / 2, y = (k.Y0 + k.Y1) / 2;
            return nk.Ve.Exists(v =>
            {
                double a = x * v[0] + y * v[1], t = y * v[0] - x * v[1];
                return a >= v[2] && a <= v[3] && t >= v[4] && t <= v[5] && TT_MpKeo(k, -v[1], v[0]) > TT_MpKeo(k, v[0], v[1]);
            });
        }

        /// Buồng nằm lọt trong một phòng mà không có vùng riêng: bốn bề là tường thì trừ ra (tia không vào được, để lại thì điểm nhỏ nhất luôn bằng 0); có cửa, hoặc mang chính tên phòng bao ngoài thì chỉ nhắc.
        static void TT_MpBuongKin(NenKhoi nk, MatBangMp mb, double[] g, string o)
        {
            double m = nk.M; CoVach tuong = new CoVach(mb.Vach.Ds.FindAll(v => v.Loai == LoaiVach.Tuong)); List<string> tru = new List<string>(), nhac = new List<string>();
            foreach (List<Point2d> f in nk.Mat.OrderByDescending(x => Math.Abs(DienTichDaGiac(x))))
            {
                KiemEsc();
                Point2d t = DiemTrongMat(f); int i = mb.PhongTai(t.X * m - g[0], t.Y * m - g[1]);
                if (i < 0 || mb.Phong[i].LyDoBo != "") continue;
                PhongMp p = mb.Phong[i], b = new PhongMp { Bien = TT_HkCucBo(f, g, m) };
                if (b.A() < 0.01 || !b.Bien.TrueForAll(q => p.Trong(q[0], q[1]) || p.ToiRanh(q[0], q[1]) <= 0.005) || b.A() >= p.A() / 2 || MatTrongKhoi(nk, f)) continue; // quá nửa phòng: lòng của chính phòng này
                bool kin = true, dac = true;
                for (int k = 0, j = b.Bien.Count - 1; k < b.Bien.Count && kin; j = k++)
                {
                    double dx = b.Bien[k][0] - b.Bien[j][0], dy = b.Bien[k][1] - b.Bien[j][1]; int n = (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy) / 0.1);
                    for (int s = 0; s < n && kin; s++)
                    {
                        double x = b.Bien[j][0] + dx * (s + 0.5) / n, y = b.Bien[j][1] + dy * (s + 0.5) / n;
                        if (tuong.Gan(x, y, 0.01)) continue;
                        dac = false; kin = mb.Vach.Gan(x, y, 0.01);
                    }
                }
                if (!kin) continue;
                KeyValuePair<Point2d, string> chu = nk.Chu.Find(c => TrongDaGiac(f, c.Key));
                string ten = chu.Value == null ? "" : chu.Value.Split('\r', '\n')[0].Trim() + " ";
                dac = dac && !ten.StartsWith(p.Ten + " ", StringComparison.OrdinalIgnoreCase);
                (dac ? tru : nhac).Add(ten + SoVn.VietGon(b.A(), 1) + " m² ở " + ToaDoGon(t) + " trong " + p.Ten);
                if (dac) p.Lo.Add(b.Bien);
            }
            Func<List<string>, string> ke = s => string.Join("; ", s.Take(6)) + (s.Count > 6 ? "..." : "");
            if (tru.Count > 0) mb.LuuY.Add(o + "đã trừ " + tru.Count + " buồng kín, không thấy cửa, nằm lọt trong phòng: " + ke(tru) + ". Cần tính buồng nào thì vẽ polyline kín quanh buồng đó trên layer " + LAYER_VUNG + ".");
            if (nhac.Count > 0) mb.LuuY.Add(o + nhac.Count + " buồng ngăn riêng bằng tường, cửa mà đang tính chung với phòng bao ngoài, ánh sáng và âm từ ngoài không vào được: " + ke(nhac) + ". Sửa ranh trên layer " + LAYER_VUNG + ", mỗi buồng một polyline kín, rồi chạy lại.");
        }

        /// Đường cửa đóng của cánh vẽ rời (cung + nét cánh không nằm trong block, nk.DuongCua không có) ở chỗ bộ nhận vùng không thấy ô, vd vách kính: từ tâm cung tới đầu cung nằm trên ranh hai phòng.
        /// Cánh mở áp sát tường bên thì cả hai đầu đều nằm trên ranh: đầu không có nét cánh là đầu đóng.
        static List<Point2d[]> TT_MpCanhRoi(NenKhoi nk, MatBangMp mb, double[] g)
        {
            double m = nk.M; List<Point2d[]> kq = new List<Point2d[]>();
            foreach (CungNet q in nk.Cung.Where(q => q.Hop != null && !q.Tuong))
            {
                KiemEsc();
                List<Point2d[]> dau = new double[] { 0, q.Quet }.Select(t => new Point2d[] { q.C, q.Diem(t) }).ToList();
                Func<Point2d[], bool> daGhi = s => { Point2d c = s[0] + (s[1] - s[0]) * 0.5; Vector2d u = (s[1] - s[0]).GetNormal(); double x = c.X * m - g[0], y = c.Y * m - g[1]; return mb.Cua.Exists(k => Math.Abs(u.X * k.Uy - u.Y * k.Ux) < 0.34 && Math.Abs((x - k.X) * k.Ux + (y - k.Y) * k.Uy) < k.Rong / 2 && Math.Abs((x - k.X) * k.Uy - (y - k.Y) * k.Ux) < 0.35); };
                Func<Point2d[], bool> ranh = s =>
                {
                    Point2d c = s[0] + (s[1] - s[0]) * 0.5; Vector2d w = (s[1] - s[0]).GetNormal().GetPerpendicularVector() * (TT_MP_TUA / m);
                    return mb.PhongTai((c.X + w.X) * m - g[0], (c.Y + w.Y) * m - g[1]) != mb.PhongTai((c.X - w.X) * m - g[0], (c.Y - w.Y) * m - g[1]);
                };
                List<Point2d[]> dong = dau.FindAll(s => ranh(s));
                if (dong.Count == 0 || dau.Exists(s => daGhi(s)) || !dau.Exists(s => TT_MpNetCanh(nk, s))) continue; // dò nét cánh sau cùng vì phải duyệt mọi nét của tầng; không có nét cánh: góc bàn, quầy bo tròn
                kq.Add(dong.Find(s => !TT_MpNetCanh(nk, s)) ?? dong[0]);
            }
            return kq;
        }

        /// Dọc đoạn s (bản lề, đầu cung) có nét cánh cửa, như GomDuongCua.
        static bool TT_MpNetCanh(NenKhoi nk, Point2d[] s) { double r = s[0].GetDistanceTo(s[1]); return nk.Net.Exists(l => l[0].GetDistanceTo(l[1]) >= 0.5 * r && CachDoan(s, l[0]) <= 0.12 * r && CachDoan(s, l[1]) <= 0.12 * r); }

        /// Đường cửa đóng của từng cánh ⇒ từng cửa: hai cánh thẳng hàng chạm nhau là một cửa, đường ngưỡng song song cách không quá 0,3 m là của cùng cánh.
        static List<Point2d[]> TT_MpGhepCanh(NenKhoi nk, List<Point2d[]> roi)
        {
            List<Point2d[]> kq = nk.DuongCua.Concat(roi).Where(s => s[0].GetDistanceTo(s[1]) > 0).Select(s => new Point2d[] { s[0], s[1] }).ToList();
            for (int i = 0; i < kq.Count; i++)
                for (int j = i + 1; j < kq.Count; j++)
                {
                    Point2d o = kq[i][0]; Vector2d u = (kq[i][1] - o).GetNormal(), v = (kq[j][1] - kq[j][0]).GetNormal(), a = kq[j][0] - o, b = kq[j][1] - o;
                    double dai = kq[i][0].GetDistanceTo(kq[i][1]), t0 = Math.Min(a.DotProduct(u), b.DotProduct(u)), t1 = Math.Max(a.DotProduct(u), b.DotProduct(u));
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.035 || Math.Abs(a.X * u.Y - a.Y * u.X) * nk.M > 0.3 || t0 > dai + 0.05 / nk.M || t1 < -0.05 / nk.M) continue;
                    kq[i] = new Point2d[] { o + u * Math.Min(0, t0), o + u * Math.Max(dai, t1) };
                    kq.RemoveAt(j); j = i;
                }
            return kq;
        }

        /// Ghi một ô a–b (hai đầu, giữa bề dày tường) vào mb.Cua: phòng hai bên, cánh, chiều mở. false: hai bên là cùng một phòng, hoặc ô đã ghi.
        static bool TT_MpCua(NenKhoi nk, MatBangMp mb, LoaiVach loai, Point2d a, Point2d b, double rong, bool chac, double[] g)
        {
            double m = nk.M, dai = a.GetDistanceTo(b);
            if (dai * m < TT_MP_CUA_MIN) return false;
            Vector2d u = (b - a) / dai, w = new Vector2d(-u.Y, u.X); Point2d c = a + (b - a) * 0.5;
            Func<double, int> ben = s =>
            {
                foreach (double xa in new double[] { 0.15, 0.3, 0.6 }) { Point2d p = c + w * (s * xa / m); int i = mb.PhongTai(p.X * m - g[0], p.Y * m - g[1]); if (i >= 0) return i; }
                return -1;
            };
            CuaMp k = new CuaMp { Loai = loai, X = c.X * m - g[0], Y = c.Y * m - g[1], Rong = rong, Ux = u.X, Uy = u.Y, A = ben(1), B = ben(-1), Chac = chac };
            if (k.A == k.B || mb.Cua.Exists(x => x.A + x.B == k.A + k.B && Math.Abs((k.X - x.X) * x.Ux + (k.Y - x.Y) * x.Uy) < Math.Max(x.Rong, k.Rong) / 2 && Math.Abs((k.X - x.X) * x.Uy - (k.Y - x.Y) * x.Ux) < 0.35)) return false; // cánh nằm trong ô đã ghi
            if (loai == LoaiVach.Cua)
            {
                // Cung quét của cánh nằm về phía mở: tâm hộp ký hiệu cửa lệch khỏi đường ô về phía nào
                HashSet<int> phia = new HashSet<int>(); double canh = double.NaN;
                for (int j = 0; j < nk.HopCua.Count; j++)
                {
                    double[] h = nk.HopCua[j]; Vector2d hc, v = new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2) - c;
                    if (nk.HuongCua.TryGetValue(j, out hc) && Math.Abs(hc.X * u.Y - hc.Y * u.X) > 0.34) continue; // cửa của tường vuông góc
                    double d = v.DotProduct(w) * m;
                    if (Math.Abs(v.DotProduct(u)) > dai / 2 || Math.Abs(d) > 1.2) continue;
                    phia.Add(Math.Abs(d) < 0.15 ? 0 : Math.Sign(d));
                    double r = Math.Min(h[2] - h[0], h[3] - h[1]) * m; if (!(canh >= r)) canh = r;
                }
                if (phia.Count == 1 && !phia.Contains(0)) k.MoVe = phia.Contains(1) ? k.A : k.B;
                foreach (Point2d[] s in nk.DuongCua)
                {
                    Vector2d d = s[1] - s[0], v = s[0] + d * 0.5 - c;
                    if (Math.Abs(d.X * u.Y - d.Y * u.X) > 0.34 * d.Length || Math.Abs(v.DotProduct(u)) > dai / 2 || Math.Abs(v.DotProduct(w)) * m > 0.4) continue;
                    if (!(k.Canh >= d.Length * m)) k.Canh = d.Length * m;
                    k.La.Add(s.Select(p => (p - c).DotProduct(u) * m).ToArray());
                }
                // Cung cánh vẽ rời: tâm cung là bản lề, đầu cung nằm dọc ô là đầu cánh khi đóng. Chỉ đầu đó có nét cánh thì cánh đang mở áp dọc ô: cửa của tường vuông góc
                // Ô đã có cánh thì cung không có nét cánh chỉ là bồn cây, quầy bo góc
                List<CungNet> cung = nk.Cung.FindAll(q => q.Hop != null && !q.Tuong && Math.Abs((q.C - c).DotProduct(w)) * m <= 0.4 && Math.Abs((q.C - c).DotProduct(u)) <= dai / 2 + 0.1 / m), coNet = cung.FindAll(q => TT_MpNetCanh(nk, new Point2d[] { q.C, q.Diem(0) }) || TT_MpNetCanh(nk, new Point2d[] { q.C, q.Diem(q.Quet) }));
                foreach (CungNet q in coNet.Count > 0 || k.La.Count > 0 ? coNet : cung)
                    foreach (double t in new double[] { 0, q.Quet })
                    {
                        Point2d[] s = { q.C, q.Diem(t) }; Vector2d d = s[1] - s[0];
                        if (Math.Abs(d.X * u.Y - d.Y * u.X) > 0.34 * q.R || Math.Abs((s[0] + d * 0.5 - c).DotProduct(u)) > dai / 2 || TT_MpNetCanh(nk, s) && !TT_MpNetCanh(nk, new Point2d[] { q.C, q.Diem(q.Quet - t) })) continue;
                        k.La.Add(s.Select(p => (p - c).DotProduct(u) * m).ToArray());
                    }
                bool le1 = k.La.Exists(s => s[0] > 0), le2 = k.La.Exists(s => s[0] < 0); k.BanLe = le1 == le2 ? 0 : le1 ? 1 : -1;
                if (double.IsNaN(k.Canh)) k.Canh = Math.Min(canh, k.Rong); // cung cánh vẽ rời: cạnh ngắn của hộp cung là bán kính quét
            }
            mb.Cua.Add(k);
            return true;
        }

        // ---------- thiết bị ----------

        /// Thiết bị có mã thoả laMa trong cửa sổ của từng mặt bằng, thêm vào mb.Tb (xoá danh sách cũ), đã gán phòng. Cách nhận mã như PCCC_BOC: thuộc tính MA_VT, tên block, block đã gán bằng PCCC_GAN, kể cả block lồng.
        static void TT_MpThietBi(Document doc, List<MatBangMp> ds, Func<string, bool> laMa, List<string> luuY)
        {
            Database db = doc.Database; double m = HeSoMet(db);
            foreach (MatBangMp mb in ds) mb.Tb.Clear();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), Khu = new List<Khu>(), HeSo = m, Kq = new KetQua() };
                HashSet<string> daCo = new HashSet<string>();
                Action<string, Point2d> them = delegate(string ma, Point2d p)
                {
                    MatBangMp mb = laMa(ma) ? ds.Find(x => TT_HkTrong(x.H, p)) : null;
                    if (mb == null || !daCo.Add(ma + "|" + Math.Round(p.X * m, 3) + "|" + Math.Round(p.Y * m, 3))) return; // bản copy đè
                    VatTu v = TimMa(bc.Dm, ma);
                    TbMp t = new TbMp { Ma = ma, Ten = v == null ? "" : v.ten, X = p.X * m - mb.GocX, Y = p.Y * m - mb.GocY };
                    mb.GanPhong(t); mb.Tb.Add(t);
                };
                Dictionary<MatBangMp, List<string>> tat = new Dictionary<MatBangMp, List<string>>(); // tên layer giấu từng thiết bị
                Action<string, Point2d, string> an = delegate(string ma, Point2d p, string lop)
                {
                    MatBangMp mb = laMa(ma) ? ds.Find(x => TT_HkTrong(x.H, p)) : null;
                    if (mb == null || !daCo.Add("AN|" + ma + "|" + Math.Round(p.X * m, 3) + "|" + Math.Round(p.Y * m, 3))) return;
                    if (!tat.ContainsKey(mb)) tat[mb] = new List<string>();
                    tat[mb].Add(lop);
                };
                int dem = 0;
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    if (++dem % 500 == 0) KiemEsc();
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (br != null) TT_MpGomTb(br, Matrix3d.Identity, 0, bc, them, an);
                }
                foreach (MatBangMp mb in ds)
                    if (tat.ContainsKey(mb)) luuY.Add((mb.Ten == "" ? "" : mb.Ten + ": ") + tat[mb].Count + " thiết bị nằm trên layer đang tắt hoặc đóng băng (" + string.Join(", ", tat[mb].Distinct().OrderBy(l => l)) + "): KHÔNG TÍNH. Thiết bị có thật thì bật layer rồi quét lại.");
                tr.Commit();
            }
            foreach (MatBangMp mb in ds)
            {
                string o = mb.Ten == "" ? "" : mb.Ten + ": ";
                mb.Tb = mb.Tb.OrderBy(t => t.Phong < 0 ? int.MaxValue : t.Phong).ThenByDescending(t => Math.Round(t.Y, 1)).ThenBy(t => t.X).ToList();
                int ngoai = mb.Tb.Count(t => t.Phong < 0), ngo = mb.Tb.Count(t => t.Ngo), ket = mb.Tb.Count(t => t.Phong >= 0 && mb.Vach.TrongTuong(t.Xt, t.Yt, LoaiVach.TatCa));
                if (ngoai > 0) luuY.Add(o + ngoai + " thiết bị nằm ngoài mọi phòng.");
                if (ngo > 0) luuY.Add(o + ngo + " thiết bị nằm giữa tường hai phòng, máy đang tính cho phòng gần hơn: dời hẳn sang mặt tường của phòng cần đặt.");
                if (ket > 0) luuY.Add(o + ket + " thiết bị nằm trong ruột tường, cột mà quanh đó không có chỗ trống: đang tính như bị che kín, dời thiết bị ra ngoài rồi chạy lại.");
            }
        }

        /// an: nhận mã, chỗ, tên layer của thiết bị không hiện trên bản vẽ. Layer đóng băng giấu cả ruột block; layer tắt chỉ giấu phần theo layer đó (block con trên layer 0 theo layer của block chứa nó).
        static void TT_MpGomTb(BlockReference br, Matrix3d tf, int sau, BoiCanh bc, Action<string, Point2d> them, Action<string, Point2d, string> an = null, LayerTableRecord cha = null, string lopAn = null)
        {
            if (!br.Visible || br is Table || br.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase)) return; // như Duyet (BocKhoiLuong.cs)
            BlockTableRecord btr = (BlockTableRecord)bc.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
            if (btr.IsFromExternalReference || btr.IsDependent || btr.Name.StartsWith(KyHieuSd.TIEN_TO_BLOCK, StringComparison.OrdinalIgnoreCase)) return;
            MInsertBlock mi = br as MInsertBlock; List<Vector3d> doi = new List<Vector3d>(); // độ dời của từng ô MINSERT, hệ toạ độ của block chứa br
            for (int r = 0; r < (mi == null ? 1 : mi.Rows); r++)
                for (int c = 0; c < (mi == null ? 1 : mi.Columns); c++) doi.Add(mi == null ? new Vector3d() : new Vector3d(c * mi.ColumnSpacing, r * mi.RowSpacing, 0).RotateBy(br.Rotation, Vector3d.ZAxis));
            LayerTableRecord lop = cha != null && br.Layer == "0" ? cha : (LayerTableRecord)bc.Tr.GetObject(br.LayerId, OpenMode.ForRead);
            if (lopAn == null && lop.IsFrozen) lopAn = lop.Name;
            string ma = MaThietBi(br, bc);
            if (ma == null)
            {
                if (sau >= SAU_TOI_DA || !CoThietBi(br.BlockTableRecord, bc)) return;
                foreach (ObjectId id in btr) { BlockReference con = bc.Tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (con != null) foreach (Vector3d d in doi) TT_MpGomTb(con, tf * Matrix3d.Displacement(d) * br.BlockTransform, sau + 1, bc, them, an, lop, lopAn); }
                return;
            }
            if (lopAn == null && lop.IsOff) lopAn = lop.Name;
            Point2d p = P2K(br.Position, tf);
            try
            {
                double[] h = HopWcs(br.GeometricExtents, tf);           // block của người khác: điểm chèn có khi nằm xa hình vẽ
                if (!TT_HkTrong(h, p)) p = new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2);
            }
            catch (System.Exception) { } // block rỗng: không có hộp bao
            foreach (Vector3d d0 in doi)
            {
                Vector3d d = d0.TransformBy(tf); Point2d q = new Point2d(p.X + d.X, p.Y + d.Y);
                if (lopAn == null) them(ma, q); else if (an != null) an(ma, q, lopAn);
            }
        }
    }
}
