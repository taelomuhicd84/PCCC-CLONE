using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using RX = System.Text.RegularExpressions;

namespace TKPCCC
{
    // Người dùng 24/12 (Karaoke Hoàng Anh 2, đối chiếu bản duyệt): tên mặt bằng nằm ngoài khung quét vẫn đọc được số tầng, và quét một tầng thì máy tự tìm mặt bằng
    // tầng ngay trên để biết chỗ nào dưới lỗ thông tầng, ô dấu X nào phía trên có sàn. Tầng trên chỉ để đọc, không vẽ vùng (như spec "hop_tren").
    public partial class Lenh
    {
        const double TEN_XA_M = 15; // tên mặt bằng cách khung quét xa nhất, như TangCum
        const int HAN_TREN_S = 25;  // lượt có tầng trên quá thế này thì bỏ, còn đủ giờ quét lại như không có tầng trên trong HAN_SPEC_S

        /// Một tên mặt bằng có số tầng. Chu: dòng chữ có số tầng; Loai: Chu bỏ số tầng ("MẶT BẰNG BÁO CHÁY"); Kieu: TEXT, MTEXT hay INSERT.
        class TenMatBang { public Point2d P; public double So; public string Chu, Loai, Kieu; }

        /// Tầng trên máy tự tìm không ghép được với tầng đang quét: RaiCoTangTren bắt, làm lại như không có tầng trên.
        class KhongGhepTren : System.Exception { public KhongGhepTren(string s) : base(s) { } }

        /// Mọi tên mặt bằng có số tầng: chữ, MText, thuộc tính block khung tên đặt thẳng trong không gian đang vẽ. Lọc lớp đối tượng trước khi mở cho nhanh.
        /// shortcut: tên nằm trong block lồng hay xref thì không thấy; gặp bản vẽ như vậy thì duyệt thêm định nghĩa block.
        /// doi: đổi chữ trước khi đọc (phép tính 13 đọc cả tên gõ font VNI, TCVN3).
        static List<TenMatBang> DocTenMatBang(Database db, Func<string, string> doi = null)
        {
            List<TenMatBang> kq = new List<TenMatBang>();
            RXClass lopChu = RXObject.GetClass(typeof(DBText)), lopM = RXObject.GetClass(typeof(MText)), lopBr = RXObject.GetClass(typeof(BlockReference));
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    if (id.ObjectClass != lopChu && id.ObjectClass != lopM && id.ObjectClass != lopBr) continue;
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    DBText dt = e as DBText;
                    MText mt = e as MText;
                    BlockReference br = e as BlockReference;
                    List<string> chu = new List<string>();
                    if (dt != null) chu.Add(dt.TextString);
                    else if (mt != null) chu.Add(mt.Text);
                    else if (br != null)
                        foreach (ObjectId ia in br.AttributeCollection)
                        {
                            AttributeReference ar = tr.GetObject(ia, OpenMode.ForRead) as AttributeReference;
                            if (ar != null) chu.Add(ar.TextString);
                        }
                    if (doi != null) chu = chu.ConvertAll(s => doi(s));
                    string ca = string.Join(" ", chu);
                    double so = SoTang(ca);
                    if (double.IsNaN(so)) continue;
                    // dòng (hoặc thuộc tính) tự nó đọc được số tầng: bỏ số bản vẽ, tỉ lệ ghi cùng khung tên
                    string dong = chu.SelectMany(c => c.Split('\r', '\n')).FirstOrDefault(c => !double.IsNaN(SoTang(c)));
                    if (dong != null) { ca = dong; so = SoTang(dong); }
                    Extents3d? hb = HopBao(e);
                    if (!hb.HasValue) continue; // không có hộp bao: bỏ như GomTenTang
                    Extents3d x = hb.Value;
                    kq.Add(new TenMatBang { P = new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2), So = so,
                        Chu = RX.Regex.Replace(ca, @"\s+", " ").Trim(), Loai = LoaiMatBang(ca), Kieu = id.ObjectClass.DxfName });
                }
                tr.Commit();
            }
            return kq;
        }

        /// Tên mặt bằng bỏ số tầng (cùng cách đọc với SoTang): "MẶT BẰNG BÁO CHÁY TẦNG 2-5" => "MAT BANG BAO CHAY".
        static string LoaiMatBang(string s)
        {
            string t = " " + RX.Regex.Replace(BoDau(s).ToUpperInvariant(), "[^A-Z0-9]+", " ").Trim() + " ";
            return RX.Regex.Replace(t, @" (?:(?:TANG )?HAM ?\d*|(?:TANG )?TRET|TANG LUNG|(?:TANG|LAU) \d+(?: (?:DEN |VA )?\d+)*|(?:TANG )?(?:MAI|TUM)(?! CHE))(?= )", "").Trim();
        }

        static double CachKhung(double[] h, Point2d p) { return Math.Max(0, Math.Max(h[0] - p.X, p.X - h[2])) + Math.Max(0, Math.Max(h[1] - p.Y, p.Y - h[3])); }

        /// Tên của mặt bằng trong khung h: tên nằm trong khung; không có thì tên ngoài khung gần nhất cùng cột hoặc cùng hàng với khung, cách ≤ 15 m, không gần khung khác hơn
        /// (khung chứa nhiều mặt bằng: mọi tên cùng hàng / cùng cột với tên gần nhất).
        static List<TenMatBang> TenCuaKhung(double[] h, List<double[]> khung, List<TenMatBang> ds, double m)
        {
            List<TenMatBang> trong = ds.Where(x => CachKhung(h, x.P) == 0).ToList();
            if (trong.Count > 0) return trong;
            Func<TenMatBang, bool> cot = x => x.P.X >= h[0] && x.P.X <= h[2], hang = x => x.P.Y >= h[1] && x.P.Y <= h[3];
            List<TenMatBang> ngoai = ds.Where(x => (cot(x) || hang(x)) && CachKhung(h, x.P) <= TEN_XA_M / m && !khung.Any(k => k != h && CachKhung(k, x.P) < CachKhung(h, x.P)))
                .OrderBy(x => CachKhung(h, x.P)).ToList();
            if (ngoai.Count == 0) return ngoai;
            TenMatBang g = ngoai[0];
            return ngoai.Where(x => cot(g) ? cot(x) && Math.Abs(x.P.Y - g.P.Y) <= 1 / m : hang(x) && Math.Abs(x.P.X - g.P.X) <= 1 / m).ToList();
        }

        /// Khung quét chưa đọc được tên tầng nào: thêm tên ngoài khung (TenCuaKhung), đặt ở mép khung gần tên để TangCum gán đúng mặt bằng. Trả dòng để in, "" = không thêm.
        static string TenNgoaiKhung(NhanThem them, TuyChonRai tuy, double m)
        {
            List<double[]> khung = tuy.Khung ?? new List<double[]> { tuy.HopChon }, moi = tuy.HopTren == null ? khung : khung.Concat(new[] { tuy.HopTren }).ToList();
            List<string> ghi = new List<string>();
            List<KeyValuePair<Point2d, double>> coSan = them.TenTang.ToList();
            foreach (double[] h in khung)
            {
                if (coSan.Any(t => CachKhung(h, t.Key) <= TEN_XA_M / m && !moi.Any(k => CachKhung(k, t.Key) < CachKhung(h, t.Key)))) continue;
                foreach (TenMatBang x in TenCuaKhung(h, moi, tuy.TenMb, m))
                {
                    them.TenTang.Add(new KeyValuePair<Point2d, double>(new Point2d(Math.Min(h[2], Math.Max(h[0], x.P.X)), Math.Min(h[3], Math.Max(h[1], x.P.Y))), x.So));
                    ghi.Add("\"" + x.Chu + "\" @" + ToaDoGon(x.P));
                }
            }
            return string.Join("; ", ghi);
        }

        /// Bộ tham số như t, đọc thêm mặt bằng của tầng NGAY TRÊN tầng cao nhất đang quét: tên cùng loại, hoặc cả bản vẽ chỉ có một mặt bằng của tầng đó.
        /// Khung tầng trên = khung đang quét dời theo hiệu vị trí hai tên. null: không có; tim: tên đã chọn; ly: vì sao bỏ (null = không có gì để nói).
        static TuyChonRai TimTangTren(TuyChonRai t, out string tim, out string ly)
        {
            tim = ly = null;
            List<double[]> khung = t.Khung ?? new List<double[]> { t.HopChon };
            List<List<TenMatBang>> cua = khung.Select(h => TenCuaKhung(h, khung, t.TenMb, t.M)).ToList();
            if (cua.Any(l => l.Count == 0)) return null; // không biết khung đó là tầng mấy
            double so = cua.Max(l => l.Max(x => x.So));
            List<TenMatBang> tren = t.TenMb.Where(x => x.So > so).ToList();
            if (tren.Count == 0) return null;
            int i = cua.FindIndex(l => l.Any(x => x.So == so));
            List<TenMatBang> duoi = cua[i].Where(x => x.So == so).ToList();
            // Nhiều nhà / nhiều bản chép trùng tên mặt bằng: d -> x chỉ tin khi MỌI tên khác của tầng này (z, cùng loại, cùng kiểu) cũng có tên tầng trên của riêng nó (y) dời gần
            // bằng d -> x; hàng A1 B1 A2 B2 thì B1 -> A2 trượt vì A1 dời như vậy không gặp tầng 2. Tờ ghi tên hai lần, dưới hình và ở khung tên, cũng theo quy luật này. Hình đặt trong
            // hai tờ lệch nhau 0,5–10 m, bước tờ 77–150 m (HA2, TTK 24/12): sai ≤ 15 %. Bản vẽ không theo quy luật thì không dùng tầng trên.
            // shortcut: hai nhà trùng tên xếp đối xứng A1 B1 B2 A2 vẫn lấy nhầm (tên không phân biệt được), chỉ còn KiemGhepTren chặn; gặp thật thì so thêm bố trí phòng.
            Func<TenMatBang, TenMatBang, double> lech = (d, x) =>
            {
                Vector2d v = x.P - d.P;
                return t.TenMb.Where(z => z.So == so && z.Loai == d.Loai && z.Kieu == d.Kieu && z.P.GetDistanceTo(d.P) > 1 / t.M)
                    .Select(z => t.TenMb.Where(y => y != x && y.So == x.So && y.Loai == x.Loai && y.Kieu == x.Kieu).Select(y => (y.P - z.P - v).Length / v.Length).DefaultIfEmpty(1).Min())
                    .DefaultIfEmpty(0).Max();
            };
            var dsCap = duoi.SelectMany(d => tren.Where(x => x.Loai == d.Loai).Select(x => new { D = d, X = x, Lech = lech(d, x) })).Where(c => c.Lech <= 0.15)
                .OrderBy(c => c.X.So).ThenBy(c => c.D.Kieu == c.X.Kieu ? 0 : 1).ThenBy(c => Math.Round(c.Lech, 2)).ThenBy(c => c.D.P.GetDistanceTo(c.X.P)).ToList();
            var cap = dsCap.FirstOrDefault();
            if (cap == null)
            {
                List<TenMatBang> ke = tren.Where(x => x.So == tren.Min(y => y.So)).ToList();
                tim = "\"" + ke[0].Chu + "\" @" + ToaDoGon(ke[0].P);
                TenMatBang d0 = duoi.OrderBy(d => d.P.GetDistanceTo(ke[0].P)).First();
                // khác loại tên chỉ nhận khi cả bản vẽ có một mặt bằng của tầng đó, một của tầng này; hai tên đều có chữ riêng ("NHÀ A" / "NHÀ B") có thể là hai nhà
                string[] a1 = d0.Loai.Split(' '), a2 = ke[0].Loai.Split(' ');
                if (ke.Count > 1 || t.TenMb.Any(z => z.So == so && (!duoi.Contains(z) || z.Loai == ke[0].Loai)) || a1.Except(a2).Any() && a2.Except(a1).Any())
                { ly = "không phải tên cùng loại, cùng bộ với \"" + d0.Chu + "\""; return null; }
                cap = new { D = d0, X = ke[0], Lech = 0.0 };
            }
            tim = "\"" + cap.X.Chu + "\" @" + ToaDoGon(cap.X.P);
            double soTren = cap.X.So;
            Vector2d doi = cap.X.P - cap.D.P;
            if (dsCap.Any(c => c.D == cap.D && c.X.So == soTren && c.X.Kieu == cap.X.Kieu && (c.X.P - c.D.P - doi).Length > 0.15 * doi.Length))
            { ly = "có hơn một mặt bằng cùng tên, không rõ cái nào ở trên \"" + cap.D.Chu + "\""; return null; }
            // tầng kế cách tối đa 1,1 (trệt 0,9 -> tầng 2; lầu 1 = 1,9 -> tầng 3). Hầm và mái không xét: số của chúng không phải cao độ.
            if (so >= 0 && soTren < 1000 && soTren - so > 1.11) { ly = "không phải tầng ngay trên \"" + cap.D.Chu + "\""; return null; }
            // "TẦNG 2-5": tầng trên chỉ nằm trên tầng 5, bỏ vùng theo nó thì tầng 2, 3, 4 mất phòng
            RX.Match nhom = RX.Regex.Match(RX.Regex.Replace(BoDau(cap.D.Chu).ToUpperInvariant(), "[^A-Z0-9]+", " ") + " ", @"(?:TANG|LAU) (\d+) (?:DEN |VA )?(?:TANG |LAU )?(\d{1,2}) ");
            if (nhom.Success && int.Parse(nhom.Groups[2].Value) > int.Parse(nhom.Groups[1].Value)) { ly = "\"" + cap.D.Chu + "\" gồm nhiều tầng, tầng này chỉ ở trên tầng cao nhất"; return null; }
            // tầng xen giữa (lửng) có tên loại khác nằm gần hơn: tầng cùng loại chưa phải tầng ngay trên. File gộp nhiều công trình thì tầng của công trình khác ở xa, không tính.
            TenMatBang xen = tren.FirstOrDefault(x => x.So < soTren && x.P.GetDistanceTo(cap.D.P) <= cap.X.P.GetDistanceTo(cap.D.P));
            if (xen != null) { ly = "ở giữa còn \"" + xen.Chu + "\""; return null; }
            double[] h0 = (double[])khung[i].Clone();
            // khung quét nhiều tầng: chỉ lấy nửa của tầng cao nhất, ranh giữa hai tên
            foreach (TenMatBang x in cua[i].Where(x => x.So != so))
            {
                Vector2d v = x.P - cap.D.P;
                double gx = (x.P.X + cap.D.P.X) / 2, gy = (x.P.Y + cap.D.P.Y) / 2;
                if (Math.Abs(v.X) >= Math.Abs(v.Y)) { if (v.X > 0) h0[2] = Math.Min(h0[2], gx); else h0[0] = Math.Max(h0[0], gx); }
                else if (v.Y > 0) h0[3] = Math.Min(h0[3], gy); else h0[1] = Math.Max(h0[1], gy);
            }
            double[] ht = { h0[0] + doi.X, h0[1] + doi.Y, h0[2] + doi.X, h0[3] + doi.Y };
            double w = ht[2] - ht[0], c0 = ht[3] - ht[1];
            // khung quét rộng hơn bước giữa hai mặt bằng: cắt phần chồng lên khung đang quét
            foreach (double[] h in khung)
            {
                double ox = Math.Min(h[2], ht[2]) - Math.Max(h[0], ht[0]), oy = Math.Min(h[3], ht[3]) - Math.Max(h[1], ht[1]);
                if (ox <= 0 || oy <= 0) continue;
                if (ox <= oy) { if (ht[0] + ht[2] > h[0] + h[2]) ht[0] = h[2]; else ht[2] = h[0]; }
                else if (ht[1] + ht[3] > h[1] + h[3]) ht[1] = h[3]; else ht[3] = h[1];
            }
            if (ht[2] - ht[0] < 0.5 * w || ht[3] - ht[1] < 0.5 * c0) { ly = "khung tầng trên chồng lên khung đang quét"; return null; }
            List<ObjectId> ids = new List<ObjectId>();
            using (Transaction tr = t.Db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(t.Db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e != null && GiaoHop(e, ht)) ids.Add(id);
                }
                tr.Commit();
            }
            TuyChonRai a = t.Ban();
            a.Khung = khung; a.HopTren = ht; a.SoTren = soTren;
            List<double[]> moi = khung.Concat(new[] { ht }).ToList();
            a.HopChon = new[] { moi.Min(h => h[0]), moi.Min(h => h[1]), moi.Max(h => h[2]), moi.Max(h => h[3]) };
            a.Ids = t.Ids.Concat(ids.Except(VungTrongChon(t.Db, ids.ToArray()))).Distinct().ToArray(); // vùng đã vẽ ở tầng trên không phải vùng của lượt này
            return a;
        }

        /// Tầng trên máy tự tìm chỉ tin khi ghép được phòng với tầng ngay dưới (DoiTang: ≥ 3 phòng, ≥ 25 %), hoặc khớp bóng trục có tên / tâm cột cả hai phương (hai tầng khác bố trí).
        static void KiemGhepTren(TuyChonRai tuy, Dictionary<string, int> soGhep)
        {
            if (double.IsNaN(tuy.SoTren)) return;
            if (!soGhep.Any(k => k.Value > 0 && k.Key.EndsWith("/" + tuy.SoTren.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)))
                throw new KhongGhepTren("hai tầng không khớp đủ 3 phòng và 25 % số phòng, cũng không khớp tên trục / tâm cột hai phương");
        }

        /// Dựng vùng "mọi phòng" có đọc thêm tầng trên tự tìm. null: không có tầng trên, bấm điểm từng phòng, hoặc ghép không đạt: người gọi làm như không có tầng trên
        /// (bản vẽ chưa đổi: KiemGhepTren chạy trước khi vẽ, quá giờ thì giao dịch bỏ).
        static TuyChonRai RaiCoTangTren(TuyChonRai t)
        {
            if (t.LoaiTran == 2 || t.HopChon == null || VungTrongChon(t.Db, t.Ids).Count > 0) return null;
            t.TenMb = DocTenMatBang(t.Db);
            if (!t.TimTren || t.HopTren != null) return null;
            string tim, ly;
            TuyChonRai a = TimTangTren(t, out tim, out ly);
            Action<string> bo = vi => t.Ed.WriteMessage("\n[TKPCCC] tang_tren=khong dung " + tim + ": " + vi + " (làm như chỉ quét các tầng đã chọn).");
            if (a == null) { if (ly != null) bo(ly); return null; }
            // Hỏi trước khi dựng: chỉ "mọi phòng" mới cần tầng trên. Câu trả lời giữ lại cho lượt làm lại.
            HoiDiemRai goc = t.HoiDiem;
            string cach = t.Cach;
            Point2d diem0;
            int r = goc(true, out diem0);
            if (r == HUY && t.Cach != cach) r = goc(true, out diem0); // Doicach: câu trả lời nằm ở lần hỏi sau
            if (r == HUY) return t;
            bool daTra = false;
            t.HoiDiem = (bool dau, out Point2d diem) => { if (daTra) return goc(dau, out diem); daTra = true; diem = diem0; return r; };
            if (r != TAT_CA) return null;
            a.Cach = t.Cach;
            a.HoiDiem = (bool dau, out Point2d diem) => { diem = Point2d.Origin; return TAT_CA; };
            List<string> ghi = new List<string> { "\n[TKPCCC] tang_tren=tu tim " + tim + " (chỉ đọc dấu X và sàn tầng trên, không vẽ vùng ở đó; spec \"hop_tren\": false thì không tự tìm)." };
            a.Ed = new GhiDong(x => { if (ghi != null) ghi.Add(x); else t.Ed.WriteMessage(x); });
            Action inRa = () => { List<string> g = ghi; ghi = null; if (g != null) foreach (string x in g) t.Ed.WriteMessage(x); };
            int hanGoi = hanChot, batDau = Environment.TickCount, han = (batDau + HAN_TREN_S * 1000) | 1;
            bool hanRieng = hanGoi == 0 || han - hanGoi < 0;
            if (hanRieng) hanChot = han;
            a.HoiMatBao = cau => { inRa(); hanChot = hanGoi; hanRieng = false; return t.HoiMatBao(cau); };
            List<double[]> khungCu = khungRai;
            khungRai = a.Khung.Concat(new[] { a.HopTren }).ToList();
            try
            {
                TuyChonRai kq = a;
                if (a.Cach == "tu") kq = RaiTuChon(a);
                else { a.KhoiCung = a.Cach != "cu"; RaiLoi(a); }
                inRa();
                return kq;
            }
            catch (KhongGhepTren ex) { ly = ex.Message; }
            catch (System.Exception ex)
            {
                if (!hanRieng || Environment.TickCount - han <= 0 || !ex.Message.StartsWith("gói spec chạy quá", StringComparison.Ordinal)) throw;
                ly = "chạy quá " + HAN_TREN_S + " giây";
            }
            finally { khungRai = khungCu; hanChot = hanGoi; }
            // làm lại một tầng phải kịp giờ, không mất vùng: trả lại giờ lượt trên đã dùng, tối đa 10 s vì MCP chỉ chờ 90 s
            if (hanGoi != 0) hanChot = (hanGoi + Math.Min(10000, Environment.TickCount - batDau)) | 1;
            bo(ly);
            return null;
        }
    }
}
