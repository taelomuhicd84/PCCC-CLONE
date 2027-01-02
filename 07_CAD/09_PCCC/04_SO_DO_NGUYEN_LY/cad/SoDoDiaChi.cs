// Thao tác spec "so_do" he:"bc_dc": sơ đồ nguyên lý báo cháy ĐỊA CHỈ theo tầng. Đầu vào: 07_CAD/01_TRI_THUC_VE/TU_VUNG.md.
// Luật đấu dây (người dùng dạy): 07_CAD/01_TRI_THUC_VE/ve/tu-duy-di-day-di-ong.md mục 2, ve/bao_chay/day_zone.md. Chữ viết tắt, trị số: 03_DU_LIEU/so_do_dia_chi.json.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Thiết bị ngoài sau module giám sát / điều khiển: ký hiệu của danh mục (V) hoặc hình bầu dục có chữ. CoBang = chữ là viết tắt, phải giải nghĩa ở bảng ký hiệu.
        class NgoaiDc { public VatTu V; public string Chu, Ten; public bool CoBang; }

        /// Một vòng chữ nhật: phần của một loop nằm trên một tầng.
        class VongDc
        {
            public int Loop, Iso, Cm;
            public Dictionary<VatTu, int> Tb = new Dictionary<VatTu, int>(), Coi = new Dictionary<VatTu, int>(), CoiDc = new Dictionary<VatTu, int>(); // trên vòng; chuông đèn thường sau CM; chuông, còi đèn địa chỉ trên đường 24 V
            public List<List<KeyValuePair<VatTu, int>>> Zm = new List<List<KeyValuePair<VatTu, int>>>();
            public Dictionary<NgoaiDc, int> Gs = new Dictionary<NgoaiDc, int>(), Dk = new Dictionary<NgoaiDc, int>();
            public bool Co24 { get { return Cm > 0 || CoiDc.Count > 0 || Dk.Count > 0 || Tb.Keys.Any(v => DUNG_24V.Contains(v.ma)); } }
            /// Mỗi thiết bị địa chỉ, mỗi module một địa chỉ; bộ cách ly không tính.
            public int DiaChi { get { return Tb.Values.Sum() + Cm + CoiDc.Values.Sum() + Zm.Count + Gs.Values.Sum() + Dk.Values.Sum(); } }
            public bool Trong { get { return DiaChi == 0; } }
        }

        class TangDc { public string Ten; public double? Cot; public List<VongDc> Vong = new List<VongDc>(); }

        /// Một cột ký hiệu, thẳng hàng qua các tầng. Trai, Phai = bề rộng chiếm hai bên tim cột.
        class CotDc { public string Loai; public VatTu V; public NgoaiDc N; public int Zm; public double Trai = 500, Phai = 500, X; }

        static readonly string[] COI_THUONG = { "BC_COI_DEN", "BC_CHUONG", "BC_DEN", "BC_CHI_THI_NGOAI" };
        // Thiết bị có trong kết quả "dem" của mặt bằng nhưng không nằm trên vòng loop của tầng: bỏ qua, báo lại.
        static readonly string[] BO_QUA_DC = { "BC_TT", "BC_TU_HT", "BC_TRUYEN_TIN", "BC_DIEN_THOAI", "BC_NGUON_PHU", "BC_DTCD", "BC_CHI_THI", "BC_CHI_THI_HL", "BC_DOC_LAP", "BC_HOP_MODULE" };
        static readonly string[] THU_TU_VONG_DC = { "BC_KHOI_DC", "BC_NHIET_DC" }; // đứng trước các mã khác trên vòng, như bản mẫu
        static readonly string[] COI_DC = { "BC_CHUONG_DC", "BC_COI_DEN_DC" }, NUT_DC = { "BC_NUTAN_DC", "BC_TOHOP_DC" }; // phân loại như DayBc.cs (PhanLoaiBc)
        static readonly string[] DUNG_24V = { "BC_R2ML", "BC_TOHOP_DC" }; // nằm trên vòng loop, đấu thêm T vào 24 V
        static readonly string[] RA_RO_LE = { "BC_CAP_NHIET", "BC_KHI_GAS", "BC_HUT" }; // bộ có đầu ra rơ le: qua module giám sát

        /// Thiết bị thường mà nhánh ZM nhận: đầu báo, nút ấn.
        static bool QuaZm(VatTu m) { return !m.ma.EndsWith("_DC", StringComparison.Ordinal) && (m.ten.StartsWith("Đầu báo", StringComparison.Ordinal) || m.ma == "BC_NUTAN"); }

        static List<string> MaSoDoDiaChi(Dictionary<string, object> o)
        {
            List<string> ma = new List<string> { "BC_ISO", "BC_CM", "BC_ZM", "BC_MODULE", "BC_DTCD", "BC_TRUYEN_TIN", "BC_NGUON_PHU" };
            foreach (Dictionary<string, object> t in (Lay(o, "tang") as IList ?? new object[0]).OfType<Dictionary<string, object>>())
                foreach (object x in new[] { Lay(t, "dem"), Lay(t, "gs"), Lay(t, "dk") }.Concat((Lay(t, "zm") as IList ?? new object[0]).Cast<object>()))
                    if (x is Dictionary<string, object>) ma.AddRange(((Dictionary<string, object>)x).Keys.Select(m => m.ToUpperInvariant()));
            return ma;
        }

        /// Số nguyên >= 0 của spec; không có thì 0.
        static int SoDem(object x, string ten)
        {
            double d;
            if (x == null) return 0;
            if (x is bool || !double.TryParse(Convert.ToString(x, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out d) || d < 0 || d > 9999 || d != Math.Floor(d))
                throw new System.Exception(ten + " phải là số nguyên từ 0 đến 9999, đang là \"" + Convert.ToString(x, CultureInfo.InvariantCulture) + "\"");
            return (int)d;
        }

        /// Số của spec (không nhận chữ: "+3.600" trên bản vẽ là mét, khoá cần mm); không có thì macDinh.
        static double SoDc(object x, double macDinh, string ten)
        {
            if (x == null) return macDinh;
            if (!(x is int || x is long || x is decimal || x is double)) throw new System.Exception(ten + " phải là số, không đặt trong ngoặc kép, không kèm đơn vị; đang là " + new JavaScriptSerializer().Serialize(x));
            return D(x);
        }

        /// Chữ (hoặc số) của spec; không có thì macDinh.
        static string ChuDc(object x, string macDinh, string ten)
        {
            if (x == null) return macDinh;
            if (!(x is string || x is int || x is long || x is decimal || x is double)) throw new System.Exception(ten + " phải là chữ hoặc số; đang là " + new JavaScriptSerializer().Serialize(x));
            return Convert.ToString(x, CultureInfo.InvariantCulture);
        }

        static Dictionary<string, object> DoiTuongDc(object x, string ten)
        {
            if (x == null) return new Dictionary<string, object>();
            Dictionary<string, object> d = x as Dictionary<string, object>;
            if (d == null) throw new System.Exception(ten + " phải là {tên: số lượng}");
            return d;
        }

        static void Cong<T>(Dictionary<T, int> d, T k, int n) { int c; d.TryGetValue(k, out c); d[k] = c + n; }

        /// Đọc một phần tử "tang" thành một vòng; dem chép từ kết quả "dem" của mặt bằng dùng được: dây, ống, mã hệ khác vào boQua.
        static VongDc DocVongDc(GoiSpec g, Dictionary<string, object> t, string ten, double toiDaZm, Func<string, string, NgoaiDc> Ngoai, SortedSet<string> boQua, List<string> nhac)
        {
            VongDc v = new VongDc();
            if (Lay(t, "loop") is IList) throw new System.Exception(ten + ": \"loop\" là một số; tầng có nhiều loop thì ghi nhiều phần tử \"tang\" cùng \"ten\", mỗi phần tử một loop");
            v.Loop = Lay(t, "loop") == null ? 1 : SoDem(Lay(t, "loop"), ten + ": \"loop\"");
            if (v.Loop < 1) throw new System.Exception(ten + ": \"loop\" đánh số từ 1");
            v.Iso = SoDem(Lay(t, "iso"), ten + ": \"iso\"");
            int cm = 0, zmDem = 0, mdDem = 0, isoDem = 0;
            foreach (KeyValuePair<string, object> kv in DoiTuongDc(Lay(t, "dem"), ten + ": \"dem\""))
            {
                VatTu m = TimMa(g.Dm, kv.Key);
                if (m == null) throw new System.Exception(ten + ": mã không có trong danh mục: " + kv.Key + " (mã địa chỉ: BC_KHOI_DC, BC_NHIET_DC, BC_NUTAN_DC, BC_CHUONG_DC, BC_COI_DEN_DC, BC_TOHOP_DC; chuông đèn thường: " + string.Join(", ", COI_THUONG) + ")");
                int n = m.loai == "block" ? SoDem(kv.Value, ten + ": " + m.ma) : 0;
                if (m.loai != "block" || m.he != "BC" || BO_QUA_DC.Contains(m.ma) || m.ma.StartsWith("BC_LOA_", StringComparison.Ordinal)) { boQua.Add(m.ma); continue; }
                if (n == 0) continue;
                if (m.ma == "BC_ISO") isoDem = n;
                else if (m.ma == "BC_CM") cm = n;
                else if (m.ma == "BC_ZM") zmDem = n;
                else if (m.ma == "BC_MODULE") mdDem = n;
                else if (COI_DC.Contains(m.ma)) Cong(v.CoiDc, m, n);
                else if (COI_THUONG.Contains(m.ma)) Cong(v.Coi, m, n);
                else if (m.ma.EndsWith("_DC", StringComparison.Ordinal) || m.ma == "BC_R2ML" || m.ma == "BC_IO") Cong(v.Tb, m, n);
                else if (m.ma == "BC_TOHOP") throw new System.Exception(ten + ": BC_TOHOP là tổ hợp thường: tách thành BC_NUTAN trong \"zm\" và BC_COI_DEN (hoặc BC_CHUONG, BC_DEN) trong \"dem\", hoặc dùng mã địa chỉ BC_TOHOP_DC");
                else if (!QuaZm(m) || RA_RO_LE.Contains(m.ma)) throw new System.Exception(ten + ": " + m.ma + " không nằm trên vòng loop; bộ có đầu ra rơ le nối qua module giám sát: khai \"gs\":{\"" + m.ma + "\":" + n + "} và bỏ khỏi \"dem\"");
                else
                {
                    VatTu dc = TimMa(g.Dm, m.ma == "BC_KHOI_TRAN" ? "BC_KHOI_DC" : m.ma + "_DC");
                    throw new System.Exception(ten + ": " + m.ma + " là thiết bị thường, phải qua module ZM: khai \"zm\":[{\"" + m.ma + "\":" + n + "}] và bỏ khỏi \"dem\"" + (dc == null ? "" : ", hoặc dùng mã địa chỉ " + dc.ma));
                }
            }
            if (isoDem > 0 && Lay(t, "iso") == null) v.Iso = isoDem;
            else if (isoDem > 0 && isoDem != v.Iso) nhac.Add(ten + ": mặt bằng có " + isoDem + " BC_ISO, sơ đồ vẽ " + v.Iso + " theo \"iso\"");
            v.Cm = v.Coi.Count > 0 ? Math.Max(cm, 1) : 0; // chuông thường phải qua CM; nhiều CM thì ghi BC_CM trong "dem"
            if (cm > 0 && v.Coi.Count == 0) throw new System.Exception(ten + ": có BC_CM nhưng không có chuông, đèn thường (" + string.Join(", ", COI_THUONG) + ")");

            object oz = Lay(t, "zm");
            if (oz != null)
                foreach (object x in DS(oz, "zm"))
                {
                    string tz = ten + ": zm thứ " + (v.Zm.Count + 1);
                    List<KeyValuePair<VatTu, int>> ds = new List<KeyValuePair<VatTu, int>>();
                    foreach (KeyValuePair<string, object> kv in DoiTuongDc(x, tz))
                    {
                        VatTu m = TimMa(g.Dm, kv.Key);
                        if (m == null) throw new System.Exception(tz + ": mã không có trong danh mục: " + kv.Key);
                        if (!QuaZm(m))
                            throw new System.Exception(tz + ": " + m.ma + " không nối qua ZM; \"zm\" chỉ nhận đầu báo thường (BC_KHOI, BC_KHOI_TRAN, BC_NHIET...) và BC_NUTAN" + (RA_RO_LE.Contains(m.ma) ? "; bộ có đầu ra rơ le khai ở \"gs\"" : ""));
                        int n = SoDem(kv.Value, tz + ": " + m.ma);
                        if (n > 0) ds.Add(new KeyValuePair<VatTu, int>(m, n));
                    }
                    if (ds.Count == 0) throw new System.Exception(tz + " rỗng: cần {mã đầu báo thường hoặc BC_NUTAN: số}");
                    int nDau = ds.Where(q => q.Key.ma != "BC_NUTAN").Sum(q => q.Value);
                    if (nDau > toiDaZm) throw new System.Exception(tz + ": " + nDau + " đầu báo, quá " + So(toiDaZm) + " đầu báo một nhánh: chia thêm ZM (giới hạn ở 03_DU_LIEU/so_do_dia_chi.json hoặc \"toi_da\")");
                    v.Zm.Add(ds.OrderBy(q => q.Key.ma == "BC_NUTAN" ? 1 : 0).ThenBy(q => g.Dm.vat_tu.IndexOf(q.Key)).ToList()); // nút ấn cuối nhánh như bản mẫu
                }
            foreach (string kh in new[] { "gs", "dk" })
                foreach (KeyValuePair<string, object> kv in DoiTuongDc(Lay(t, kh), ten + ": \"" + kh + "\""))
                {
                    int n = SoDem(kv.Value, ten + ": " + kh + " \"" + kv.Key + "\"");
                    if (n > 0) Cong(kh == "gs" ? v.Gs : v.Dk, Ngoai(kv.Key, ten + ": " + kh), n);
                }
            if (zmDem > 0 && zmDem != v.Zm.Count) nhac.Add(ten + ": mặt bằng có " + zmDem + " BC_ZM, sơ đồ có " + v.Zm.Count + " nhánh \"zm\"");
            int md = v.Gs.Values.Sum() + v.Dk.Values.Sum();
            if (mdDem > 0 && mdDem != md) nhac.Add(ten + ": mặt bằng có " + mdDem + " BC_MODULE, sơ đồ có " + md + " theo \"gs\", \"dk\"");
            if (v.CoiDc.Count > 0 && v.DiaChi == v.CoiDc.Values.Sum()) nhac.Add(ten + ": loop " + v.Loop + " chỉ có chuông, còi đèn địa chỉ nên vòng loop vẽ trống; chuông nằm trên đường 24 V và vẫn tính vào số địa chỉ của loop " + v.Loop);
            if (v.Trong && v.Iso > 0) throw new System.Exception(ten + ": có \"iso\" nhưng không có thiết bị nào trên loop");
            return v;
        }

        /// p = đầu trái vạch sàn thấp nhất. Mọi kích thước dưới đây theo U: cỡ chữ "cao" = 250 U (1 U = 1 mm khi cỡ chữ mặc định).
        /// Trình tự dây đứng (loop lớn ngoài cùng bên trái, 24 V bên phải) và lối ra đáy hộp kỹ thuật chọn sao cho không dây nào cắt nhau, nên không cần nét cầu.
        static void SoDoDiaChi(GoiSpec g, Dictionary<string, object> o)
        {
            // --- Đọc và kiểm hết đầu vào trước khi vẽ ---
            string tep = Path.Combine(ThuMuc, "so_do_dia_chi.json");
            if (!File.Exists(tep)) throw new System.Exception("thiếu so_do_dia_chi.json cạnh DLL (chạy 07_CAD\\build.bat)");
            Dictionary<string, object> dl;
            try { dl = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(File.ReadAllText(tep, Encoding.UTF8)); }
            catch (System.Exception ex) { throw new System.Exception("so_do_dia_chi.json sai cú pháp: " + ex.Message); }
            List<Dictionary<string, object>> bangNgoai = DS(Lay(dl, "thiet_bi_ngoai"), "thiet_bi_ngoai").Cast<Dictionary<string, object>>().ToList();
            double toiDaZm = SoDc(Lay(o, "toi_da"), D(((Dictionary<string, object>)dl["toi_da_zm"])["gia_tri"]), "\"toi_da\" (đầu báo một ZM)");
            string phongTruc = ChuDc(Lay(o, "phong_truc"), "PHÒNG TRỰC", "\"phong_truc\""), tieuDe = ChuDc(Lay(o, "tieu_de"), "SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG BÁO CHÁY ĐỊA CHỈ", "\"tieu_de\"");
            object gc = Lay(o, "ghi_chu"); // một chuỗi (xuống dòng bằng \n) hoặc mảng chuỗi
            string[] ghi = (gc as IList ?? new[] { gc }).Cast<object>().SelectMany(s => ChuDc(s, "", "\"ghi_chu\" (chuỗi hoặc mảng chuỗi)").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)).ToArray();

            Dictionary<string, NgoaiDc> ngoai = new Dictionary<string, NgoaiDc>();
            Func<string, string, NgoaiDc> Ngoai = (ten, cho) =>
            {
                string khoa = BoDau(ten).Trim();
                if (khoa == "") throw new System.Exception(cho + ": tên thiết bị rỗng");
                VatTu v = TimMa(g.Dm, ten.Trim());
                if (v != null && v.loai != "block") throw new System.Exception(cho + ": " + v.ma + " không phải mã thiết bị");
                if (v == null && ten.Contains("_")) throw new System.Exception(cho + ": mã không có trong danh mục: " + ten + " (ghi mã thiết bị đúng, hoặc tên thường như \"Van giám sát\")");
                Dictionary<string, object> d = v != null ? null : bangNgoai.FirstOrDefault(b => new[] { LayChu(b, "ten", ""), LayChu(b, "chu", "") }
                    .Concat((Lay(b, "khac") as IList ?? new object[0]).Cast<object>().Select(x => Convert.ToString(x, CultureInfo.InvariantCulture))).Any(x => BoDau(x) == khoa));
                if (d != null) khoa = BoDau(LayChu(d, "ten", ""));
                NgoaiDc n;
                if (!ngoai.TryGetValue(khoa, out n))
                    ngoai[khoa] = n = new NgoaiDc { V = v, CoBang = d != null, Chu = (d != null ? LayChu(d, "chu", "") : ten.Trim()).ToUpperInvariant(), Ten = (d != null ? LayChu(d, "ten", "") : ten.Trim()).ToUpperInvariant() };
                return n;
            };

            SortedSet<string> boQua = new SortedSet<string>(StringComparer.Ordinal);
            List<string> nhac = new List<string>();
            List<TangDc> tang = new List<TangDc>();
            int stt = 0;
            foreach (object x in DS(Lay(o, "tang"), "tang"))
            {
                Dictionary<string, object> t = x as Dictionary<string, object>;
                if (t == null) throw new System.Exception("mỗi phần tử \"tang\" phải là {\"ten\",\"loop\",\"dem\",\"zm\",\"gs\",\"dk\",\"iso\"}");
                string ten = ChuDc(Lay(t, "ten"), "TẦNG " + (tang.Count + 1), "phần tử thứ " + ++stt + " của \"tang\": \"ten\"").Trim();
                TangDc td = tang.FirstOrDefault(q => string.Equals(q.Ten, ten, StringComparison.OrdinalIgnoreCase));
                if (td == null) tang.Add(td = new TangDc { Ten = ten });
                if (Lay(t, "cot") != null) td.Cot = SoDc(Lay(t, "cot"), 0, ten + ": \"cot\" (cao độ, mm)");
                VongDc v = DocVongDc(g, t, ten, toiDaZm, Ngoai, boQua, nhac);
                if (!v.Trong) td.Vong.Add(v);
            }
            List<VongDc> vong = tang.SelectMany(t => t.Vong).ToList();
            if (vong.Count == 0) throw new System.Exception("không tầng nào có thiết bị: khai \"dem\", \"zm\", \"gs\" hoặc \"dk\"");
            if (tang.All(t => t.Cot.HasValue)) tang = tang.OrderBy(t => t.Cot.Value).ToList(); // không đủ cao độ thì giữ thứ tự khai: dưới lên
            int nLoop = vong.Max(v => v.Loop), duPhong = SoDem(Lay(o, "du_phong"), "\"du_phong\" (số loop dự phòng)");
            for (int i = 1; i <= nLoop; i++)
                if (!vong.Any(v => v.Loop == i)) throw new System.Exception("loop đánh số liên tục từ 1: có loop " + nLoop + " nhưng không tầng nào dùng loop " + i);
            if (!vong.Any(v => v.Iso > 0)) nhac.Add("không khai \"iso\" nên sơ đồ không vẽ bộ cách ly ngắn mạch; số lượng, vị trí theo hãng tủ");
            bool co24 = vong.Any(v => v.Co24), coZone = vong.Any(v => v.Zm.Count > 0 || v.Gs.Count > 0), coDk = vong.Any(v => v.Dk.Count > 0);
            int nguonPhu = SoDem(Lay(o, "nguon_phu"), "\"nguon_phu\" (số bộ nguồn phụ)");
            if (nguonPhu > 0 && !co24) { nguonPhu = 0; nhac.Add("không có thiết bị nào dùng 24 V nên không vẽ nguồn phụ"); }

            VatTu dLoop = DaySoDo(g, o, "day", "DAY_LOOP"), dZone = DaySoDo(g, o, "day_zone", "DAY_BC_10"), dDk = DaySoDo(g, o, "day_dk", "CAP_DK_FR"), d24 = DaySoDo(g, o, "day_coi", "DAY_NGUON_15_FR");
            double k = 0.001 / HeSoMet(g.Db), cao = SoDc(Lay(o, "cao"), k * LaySo(NhomKyHieu("chu"), "cao", 250), "\"cao\" (cỡ chữ)");
            if (cao <= 0) throw new System.Exception("\"cao\" phải > 0");
            double U = cao / 250, h = SoDc(Lay(o, "h"), 3000 * U, "\"h\" (chiều cao tầng trên sơ đồ)") / U;
            if (h < 2700) throw new System.Exception("\"h\" quá thấp cho cỡ chữ: cần từ " + SoVN(Math.Ceiling(2700 * U * 100) / 100, "0.##") + " (hoặc giảm \"cao\")");
            Point3d p0 = Lay(o, "p") == null ? new Point3d(g.Gx, g.Gy, 0) : P(g, Lay(o, "p"), "p");

            Func<string, VatTu> Ma = m => { VatTu v = TimMa(g.Dm, m); if (v == null) throw new System.Exception("danh mục thiếu " + m); return v; };
            VatTu iso = Ma("BC_ISO"), cmV = Ma("BC_CM"), zmV = Ma("BC_ZM"), md = Ma("BC_MODULE"), dtcd = Ma("BC_DTCD"), ttin = Ma("BC_TRUYEN_TIN"), psu = Ma("BC_NGUON_PHU");

            // --- Cột: thứ tự trên vòng như bản mẫu ---
            List<VatTu> tb = vong.SelectMany(v => v.Tb.Keys).Distinct().OrderBy(v => { int i = Array.IndexOf(THU_TU_VONG_DC, v.ma); return i < 0 ? 100 + g.Dm.vat_tu.IndexOf(v) : i; }).ToList();
            List<VatTu> coi = vong.SelectMany(v => v.Coi.Keys).Distinct().OrderBy(v => g.Dm.vat_tu.IndexOf(v)).ToList();
            Func<VatTu, CotDc> CotTb = v => new CotDc { Loai = "tb", V = v };
            Func<NgoaiDc, double> Rong = n => n.V != null ? 620 : n.Chu.Length <= 2 ? 460 : Math.Max(700, 170 * n.Chu.Length + 480);
            List<CotDc> cot = new List<CotDc>();
            if (vong.Any(v => v.Iso > 0)) cot.Add(new CotDc { Loai = "iso", V = iso });
            if (coi.Count > 0) cot.Add(new CotDc { Loai = "cm", V = cmV, Phai = 950 + 900 * (coi.Count - 1) + 450 });
            cot.AddRange(tb.Where(v => v.ma == "BC_R2ML").Select(CotTb));
            cot.AddRange(vong.SelectMany(v => v.CoiDc.Keys).Distinct().OrderBy(v => g.Dm.vat_tu.IndexOf(v)).Select(v => new CotDc { Loai = "coi_dc", V = v })); // ngay bên phải R2ML: nhánh R2ML không đi qua cột khác
            cot.AddRange(tb.Where(v => NUT_DC.Contains(v.ma)).Select(CotTb));
            cot.AddRange(vong.SelectMany(v => v.Gs.Keys).Distinct().Select(n => new CotDc { Loai = "gs", V = md, N = n, Phai = 650 + Rong(n) + 100 }));
            for (int i = 0; i < vong.Max(v => v.Zm.Count); i++)
                cot.Add(new CotDc { Loai = "zm", V = zmV, Zm = i, Phai = 950 + 900 * vong.Where(v => v.Zm.Count > i).Max(v => v.Zm[i].Count) + 350 });
            cot.AddRange(tb.Where(v => v.ma != "BC_R2ML" && !NUT_DC.Contains(v.ma)).Select(CotTb));
            cot.AddRange(vong.SelectMany(v => v.Dk.Keys).Distinct().Select(n => new CotDc { Loai = "dk", V = md, N = n, Phai = 650 + Rong(n) + 100 }));
            foreach (VatTu v in cot.Select(c => c.V).Concat(coi).Concat(vong.SelectMany(q => q.Zm).SelectMany(z => z.Select(q => q.Key))).Concat(ngoai.Values.Select(n => n.V)).Concat(new[] { dtcd, ttin, psu }).Where(v => v != null).Distinct())
            {
                double tl;
                if (KL_Khoi(g.Db, g.Tr, v.ma, out tl).IsNull) throw new System.Exception("Thư viện không có block " + v.ma + " (chạy PCCC_LIB)");
            }

            // --- Bố trí ngang: tên tầng | phòng trực | trục đứng + hộp kỹ thuật | các cột | nhãn LOOP | bảng ký hiệu ---
            Func<TangDc, string> TenTang = t => t.Ten + (t.Cot.HasValue ? "  " + ChuCaoDo(t.Cot.Value) : "");
            double xP = tang.Max(t => TenTang(t).Length) * 195 + 500, wP = 8000, xTu = xP + 3100, wTu = 2400, yTu = 800;
            int nDong = nLoop + (duPhong > 0 ? 1 : 0), toiDaVong = tang.Max(t => t.Vong.Count);
            double hTu = Math.Max(3100, 1450 + 450 * nDong), hP = yTu + hTu + 550;
            Func<int, int, double> XLoop = (l, ve) => xP + wP + 500 + (nLoop - l) * 2 * 130 + ve * 130; // ve: 0 = đường đi, 1 = đường về
            double x24 = xP + wP + 500 + nLoop * 2 * 130 + 120, xH1 = xP + wP + 350;
            double xH2 = (co24 ? x24 : XLoop(1, 1)) + 220 + 170 * (2 + 3 * (toiDaVong - 1));
            double tong = cot.Sum(c => c.Trai + c.Phai), khe = Math.Max(250, (12000 - tong) / (cot.Count + 1)), xc = xH2 + 200;
            foreach (CotDc c in cot) { xc += khe + c.Trai; c.X = xc; xc += c.Phai; }
            double xE = xc + khe, xF = xE + 2300;

            // --- Bố trí đứng: tầng dưới cùng đủ chỗ cho phòng trực và ghi chú dây dưới các vòng ---
            List<VatTu> day = new List<VatTu> { dLoop };
            if (coZone) day.Add(dZone);
            if (coDk) day.Add(dDk);
            if (co24) day.Add(d24);
            day = day.Distinct().ToList();
            double hGhi = 700 + 380 * (day.Count + ghi.Length);
            double[] y = new double[tang.Count + 1];
            for (int i = 0; i < tang.Count; i++)
                y[i + 1] = y[i] + (i == 0 ? Math.Max(tang[0].Vong.Count * h + hGhi, hP + 300) : i == tang.Count - 1 && tang[i].Vong.Count == 0 ? 0 : Math.Max(1, tang[i].Vong.Count) * h);
            Func<int, int, double> YVong = (i, j) => y[i + 1] - (j + 1) * h; // đáy vòng thứ j của tầng i (vòng khai trước nằm trên)

            ObjectId lChu = DamBaoLayer(g.Db, g.Tr, LAYER_SO_DO_BC, MauHe("BC")), lTang = DamBaoLayer(g.Db, g.Tr, LAYER_SO_DO_TANG, 8);
            ObjectId lLoop = LayerDay(g, dLoop), lZone = coZone ? LayerDay(g, dZone) : lChu, lDk = coDk ? LayerDay(g, dDk) : lChu, l24 = co24 ? LayerDay(g, d24) : lChu;
            double lt0 = U / (g.Db.Ltscale > 0 ? g.Db.Ltscale : 1);
            Func<double, double, Point3d> M = (a, b) => new Point3d(p0.X + a * U, p0.Y + b * U, 0);
            Func<ObjectId, double[], Polyline> Net = (l, q) =>
            {
                List<Point3d> ps = new List<Point3d>();
                for (int i = 0; i < q.Length; i += 2) ps.Add(M(q[i], q[i + 1]));
                Polyline pl = TaoPline(ps, false, l);
                if (l == l24 && co24) pl.ConstantWidth = 35 * U; // nguồn 24 V: nét đậm hơn loop
                pl.LinetypeScale = lt0 * (l == lLoop && dLoop.net == "PCCC_FR" || l == lZone && dZone.net == "PCCC_FR" || l == lDk && dDk.net == "PCCC_FR" ? 30 : 10);
                Them(g, pl);
                return pl;
            };
            Action<double, double, double, double> Khung = (a, b, c, d) => Net(lChu, new[] { a, b, c, b, c, d, a, d }).Closed = true;
            Func<double, double, string, double, AttachmentPoint, ObjectId, MText> Chu = (a, b, t, c, att, l) =>
            {
                MText m = TaoChu(g, M(a, b), t, c * U, 0, false, l);
                m.Attachment = att; m.Location = M(a, b);
                Them(g, m);
                return m;
            };
            // Ký hiệu đặt giữa (a, b), co vừa khung w x ht theo nét của block (không gộp điểm gốc): không phụ thuộc hình block to nhỏ, gốc xa hình. Trả hộp nét theo U tính từ p0.
            Func<VatTu, double, double, double, double, double[]> Dat = (v, a, b, w, ht) =>
            {
                Extents3d e = HopBlock(g, v, 1.0, false);
                double f = Math.Min(w / Math.Max(1e-6, e.MaxPoint.X - e.MinPoint.X), ht / Math.Max(1e-6, e.MaxPoint.Y - e.MinPoint.Y)) * U;
                Point3d q = M(a, b);
                Extents3d x = DatSoDo(g, v, new Point3d(q.X - f * (e.MinPoint.X + e.MaxPoint.X) / 2, q.Y - f * (e.MinPoint.Y + e.MaxPoint.Y) / 2, 0), f, lChu, false);
                return new[] { (x.MinPoint.X - p0.X) / U, (x.MinPoint.Y - p0.Y) / U, (x.MaxPoint.X - p0.X) / U, (x.MaxPoint.Y - p0.Y) / U };
            };
            Func<VatTu, int, double, double, double[]> TbSo = (v, n, a, b) => { double[] e = Dat(v, a, b, 620, 480); Chu(a, e[3] + 60, SoLg(n), 230, AttachmentPoint.BottomCenter, lChu); return e; };
            // Nhánh từ đáy module xuống rồi rẽ phải, góc lượn như bản mẫu.
            Func<ObjectId, double, double, double, double, Polyline> Nhanh = (l, a, b1, b2, a2) =>
            {
                Polyline pl = Net(l, new[] { a, b1, a, b2 + 90, a + 90, b2, a2, b2 });
                pl.SetBulgeAt(1, Math.Tan(Math.PI / 8));
                return pl;
            };
            // Ký hiệu, hình bầu dục của thiết bị ngoài, tim (a, b): trả mép trái.
            Func<NgoaiDc, double, double, double> HinhNgoai = (n, a, b) =>
            {
                if (n.V != null) return Dat(n.V, a, b, 620, 440)[0];
                double w = Rong(n), ht = n.Chu.Length <= 2 ? 460 : 400;
                Them(g, new Ellipse(M(a, b), Vector3d.ZAxis, new Vector3d(w / 2 * U, 0, 0), ht / w, 0, 2 * Math.PI) { LayerId = lChu });
                Chu(a, b, n.Chu, n.Chu.Length <= 2 ? 190 : 180, AttachmentPoint.MiddleCenter, lChu);
                return a - w / 2;
            };

            // --- Vạch sàn + tên tầng trên vạch, đầu trái (như bản mẫu) ---
            for (int i = 0; i <= tang.Count; i++)
            {
                if (i == tang.Count && y[i] == y[i - 1]) break; // tầng trên cùng không có thiết bị (mái): vạch của nó đã khép sơ đồ
                Net(lTang, new[] { 0, y[i], xF, y[i] });
                if (i < tang.Count) Chu(0, y[i] + 80, TenTang(tang[i]), 250, AttachmentPoint.BottomLeft, lTang);
            }

            // --- Từng vòng ---
            for (int i = 0; i < tang.Count; i++)
                for (int j = 0; j < tang[i].Vong.Count; j++)
                {
                    VongDc v = tang[i].Vong[j];
                    double b0 = YVong(i, j), yT = b0 + h - 250, yD = b0 + 1600, yN = b0 + 850, y24 = b0 + 300, yH = y[i + 1] - 725; // yH = đáy hộp kỹ thuật của tầng
                    double xa = xH2 - 170 * (j == 0 ? 1 : 3 * j + 1), xe = xH2 - 170 * (j == 0 ? 2 : 3 * j + 2), xt = xH2 - 170 * 3 * j;
                    List<double[]> che = new List<double[]>();
                    List<double> t24 = new List<double>();
                    Action<double, double> T24 = (a, b) => { t24.Add(a); Net(l24, new[] { a, b, a, y24 }); }; // đấu T vào đường nguồn về tủ
                    foreach (CotDc c in cot)
                    {
                        if (c.Loai == "iso" && v.Iso > 0) che.Add(TbSo(iso, v.Iso, c.X, yD));
                        else if (c.Loai == "tb" && v.Tb.ContainsKey(c.V))
                        {
                            double[] e = TbSo(c.V, v.Tb[c.V], c.X, yD);
                            che.Add(e);
                            if (!DUNG_24V.Contains(c.V.ma)) continue;
                            T24(c.X - 100, e[1]);
                            List<double[]> cheD = c.V.ma != "BC_R2ML" ? new List<double[]>() : cot.Where(q => q.Loai == "coi_dc" && v.CoiDc.ContainsKey(q.V)).Select(q => TbSo(q.V, v.CoiDc[q.V], q.X, yN)).ToList();
                            if (cheD.Count == 0) continue;
                            Nhanh(l24, c.X + 100, e[1], yN, cheD[0][0]); // chuông địa chỉ lấy 24 V từ R2ML, R2ML về tủ (day_zone.md)
                            foreach (double[] d in DoanTrong(cheD[0][0], cheD[cheD.Count - 1][0], cheD.Select(q => new[] { q[0], q[2] }), 1)) Net(l24, new[] { d[0], yN, d[1], yN });
                        }
                        else if (c.Loai == "coi_dc" && v.CoiDc.ContainsKey(c.V) && !v.Tb.Keys.Any(q => q.ma == "BC_R2ML")) T24(c.X, TbSo(c.V, v.CoiDc[c.V], c.X, yN)[1]);
                        else if (c.Loai == "cm" && v.Cm > 0)
                        {
                            double[] e = TbSo(cmV, v.Cm, c.X, yD);
                            che.Add(e);
                            T24(c.X - 100, e[1]);
                            List<double[]> cheC = coi.Where(q => v.Coi.ContainsKey(q)).Select((q, n) => TbSo(q, v.Coi[q], c.X + 950 + 900 * n, yN)).ToList();
                            Nhanh(l24, c.X + 100, e[1], yN, cheC[0][0]);
                            foreach (double[] d in DoanTrong(cheC[0][0], cheC[cheC.Count - 1][0], cheC.Select(q => new[] { q[0], q[2] }), 1)) Net(l24, new[] { d[0], yN, d[1], yN });
                        }
                        else if (c.Loai == "zm" && v.Zm.Count > c.Zm)
                        {
                            double[] e = TbSo(zmV, 1, c.X, yD);
                            che.Add(e);
                            List<double[]> cheZ = v.Zm[c.Zm].Select((q, n) => TbSo(q.Key, q.Value, c.X + 950 + 900 * n, yN)).ToList();
                            double xr = Dat(dtcd, c.X + 950 + 900 * cheZ.Count - 50, yN, 420, 300)[0];
                            Nhanh(lZone, c.X, e[1], yN, cheZ[0][0]);
                            foreach (double[] d in DoanTrong(cheZ[0][0], xr, cheZ.Select(q => new[] { q[0], q[2] }), 1)) Net(lZone, new[] { d[0], yN, d[1], yN });
                        }
                        else if (c.Loai == "gs" && v.Gs.ContainsKey(c.N) || c.Loai == "dk" && v.Dk.ContainsKey(c.N))
                        {
                            bool dk = c.Loai == "dk";
                            int n = dk ? v.Dk[c.N] : v.Gs[c.N];
                            double[] e = TbSo(md, n, c.X, yD);
                            che.Add(e);
                            Chu(e[2] + 40, yD + 40, dk ? "ĐK" : "GS", 160, AttachmentPoint.BottomLeft, lChu);
                            double xo = c.X + 650 + Rong(c.N) / 2;
                            Nhanh(dk ? lDk : lZone, c.X + 100, e[1], yN, HinhNgoai(c.N, xo, yN));
                            Chu(xo, yN + 290, SoLg(n), 230, AttachmentPoint.BottomCenter, lChu);
                            if (dk) T24(c.X - 100, e[1]);
                        }
                    }
                    // Vòng chữ nhật: đi ở trên (ra từ cạnh hộp), về ở dưới (vào đáy hộp), ngắt qua ký hiệu.
                    List<double[]> doan = DoanTrong(xa, xE, che.Select(q => new[] { q[0], q[2] }), 1);
                    for (int n = 0; n < doan.Count; n++)
                    {
                        List<double> q = new List<double>();
                        if (n == 0) q.AddRange(new[] { xa, yH });
                        q.AddRange(new[] { doan[n][0], yD, doan[n][1], yD });
                        if (n == doan.Count - 1) q.AddRange(j == 0 ? new[] { xE, yT, xH2, yT } : new[] { xE, yT, xt, yT, xt, yH });
                        Net(lLoop, q.ToArray());
                    }
                    if (t24.Count > 0) Net(l24, new[] { xe, yH, xe, y24, t24.Max(), y24 });
                    Chu(xE + 300, (yT + yD) / 2, "LOOP " + v.Loop, 330, AttachmentPoint.MiddleLeft, lChu);
                }

            // --- Phòng trực: tủ trung tâm, nguồn, ắc quy, tiếp địa, truyền tin; dây từ cạnh phải tủ ra trục đứng ---
            Khung(xP, 0, xP + wP, hP);
            Chu(xP + wP / 2, hP - 150, phongTruc, 230, AttachmentPoint.TopCenter, lChu);
            double xTu2 = xTu + wTu, yTu2 = yTu + hTu;
            Khung(xTu, yTu, xTu2, yTu2);
            Chu(xTu + wTu / 2, yTu2 - 150, "TỦ TRUNG TÂM\nBÁO CHÁY ĐỊA CHỈ\n" + (nLoop + duPhong) + " LOOP" + (duPhong > 0 ? "\n(DỰ PHÒNG " + duPhong + " LOOP)" : ""), 160, AttachmentPoint.TopCenter, lChu);
            double yL = yTu2 - 1900;
            Khung(xTu + 250, yL, xTu + 1250, yL + 500); Chu(xTu + 750, yL + 250, "LCD", 150, AttachmentPoint.MiddleCenter, lChu);
            for (int i = 0; i < 12; i++) { double a = xTu + 1450 + i % 4 * 180, b = yL + i / 4 * 180; Khung(a, b, a + 130, b + 130); }
            Khung(xTu + 150, yTu + 120, xTu + 1150, yTu + 820); Khung(xTu + 1250, yTu + 120, xTu2 - 150, yTu + 820);
            Chu(xTu + 650, yTu + 470, "BỘ SẠC", 130, AttachmentPoint.MiddleCenter, lChu); Chu(xTu + 1750, yTu + 470, "ẮC QUY\n24 VDC", 130, AttachmentPoint.MiddleCenter, lChu);
            Net(lChu, new[] { xP + 250, yTu + 350, xTu - 200, yTu + 350 });
            Polyline mui = Net(lChu, new[] { xTu - 200, yTu + 350, xTu, yTu + 350 });
            mui.SetStartWidthAt(0, 120 * U); mui.SetEndWidthAt(0, 0);
            Chu(xP + 250, yTu + 420, "NGUỒN 220 VAC - 50 Hz", 150, AttachmentPoint.BottomLeft, lChu);
            double xg = xTu + 500;
            Net(lChu, new[] { xg, yTu, xg, 420 });
            for (int i = 0; i < 3; i++) Net(lChu, new[] { xg - 200 + 65 * i, 420 - 70 * i, xg + 200 - 65 * i, 420 - 70 * i });
            Chu(xg + 300, 350, "TIẾP ĐỊA", 150, AttachmentPoint.MiddleLeft, lChu);
            double yTt = yTu2 - 500;
            double[] et = Dat(ttin, xP + 1450, yTt, 800, 550);
            Net(lChu, new[] { et[2], yTt, xTu, yTt });
            Chu(xP + 1450, et[1] - 100, "TRUYỀN TIN BÁO CHÁY\nTỚI CƠ QUAN CẢNH SÁT\nPCCC VÀ CNCH", 150, AttachmentPoint.TopCenter, lChu);

            for (int l = 1; l <= nLoop; l++)
            {
                double yl = yTu + 900 + (l - 1) * 450;
                int tren = Enumerable.Range(0, tang.Count).Last(i => tang[i].Vong.Any(v => v.Loop == l)); // trục lên tới hộp kỹ thuật tầng cao nhất của loop
                for (int ve = 0; ve < 2; ve++) Net(lLoop, new[] { xTu2, yl + 60 - 120 * ve, XLoop(l, ve), yl + 60 - 120 * ve, XLoop(l, ve), y[tren + 1] - 460 });
                Chu(xTu2 + 150, yl + 90, "LOOP " + l, 140, AttachmentPoint.BottomLeft, lChu);
            }
            if (duPhong > 0)
            {
                double yl = yTu + 900 + nLoop * 450;
                Net(lLoop, new[] { xTu2, yl, xTu2 + 2000, yl });
                Chu(xTu2 + 150, yl + 40, "LOOP " + (nLoop + 1) + (duPhong > 1 ? "-" + (nLoop + duPhong) : "") + " DỰ PHÒNG", 140, AttachmentPoint.BottomLeft, lChu);
            }
            if (co24)
            {
                double yl = yTu + 350, xs = xTu2;
                if (nguonPhu > 0)
                {
                    double[] e = Dat(psu, xTu2 + 1150, yl, 600, 380);
                    Net(l24, new[] { xTu2, yl, e[0], yl });
                    Chu(e[2] + 60, yl + 60, SoLg(nguonPhu), 150, AttachmentPoint.BottomLeft, lChu);
                    Chu(xTu2 + 1150, e[1] - 60, "NGUỒN PHỤ 24 VDC\n(CẤP 220 VAC)", 130, AttachmentPoint.TopCenter, lChu);
                    xs = e[2];
                }
                else Chu(xTu2 + 150, yl + 60, "24 VDC", 140, AttachmentPoint.BottomLeft, lChu);
                int tren = Enumerable.Range(0, tang.Count).Last(i => tang[i].Vong.Any(v => v.Co24));
                Net(l24, new[] { xs, yl, x24, yl, x24, y[tren + 1] - 460 });
            }

            // --- Hộp kỹ thuật mỗi tầng: vẽ sau cùng để nơ tô đặc nằm trên dây trục ---
            for (int i = 0; i < tang.Count; i++)
            {
                if (tang[i].Vong.Count == 0) continue;
                HopKyThuat(g, M(xH1, y[i + 1] - 725), M(xH2, y[i + 1] - 200), lChu);
            }

            // --- Ghi chú dây (dưới vòng của tầng thấp nhất), tiêu đề, bảng ký hiệu ---
            double xg0 = xH2 + 600, yg = y[1] - tang[0].Vong.Count * h - 150;
            Chu(xg0, yg, "GHI CHÚ:", 220, AttachmentPoint.TopLeft, lChu);
            yg -= 480;
            foreach (VatTu v in day)
            {
                Net(LayerDay(g, v), new[] { xg0, yg, xg0 + 1600, yg });
                Chu(xg0 + 1800, yg, v.ten.ToUpperInvariant(), 180, AttachmentPoint.MiddleLeft, lChu);
                yg -= 380;
            }
            double xGhi = xg0; // mép phải dòng ghi chú dài nhất
            foreach (string s in ghi) { xGhi = Math.Max(xGhi, xg0 + Chu(xg0, yg, s.Trim(), 180, AttachmentPoint.MiddleLeft, lChu).ActualWidth / U); yg -= 380; }
            Chu(xF / 2, -700, tieuDe, 500, AttachmentPoint.TopCenter, lChu);

            List<KeyValuePair<object, string>> muc = new List<KeyValuePair<object, string>>(); // ký hiệu: VatTu, NgoaiDc, "hop"; mô tả
            Action<VatTu> Muc = v => { if (!muc.Any(q => q.Key == v)) muc.Add(new KeyValuePair<object, string>(v, v.ten.ToUpperInvariant())); };
            foreach (CotDc c in cot)
            {
                if (c.Loai == "gs" || c.Loai == "dk")
                {
                    string mt = c.Loai == "gs" ? "MODULE GIÁM SÁT (GHI CHỮ GS)" : "MODULE ĐIỀU KHIỂN (GHI CHỮ ĐK)";
                    if (!muc.Any(q => q.Value == mt)) muc.Add(new KeyValuePair<object, string>(md, mt));
                }
                else Muc(c.V);
                if (c.Loai == "cm") coi.ForEach(Muc);
            }
            foreach (VatTu v in vong.SelectMany(q => q.Zm).SelectMany(z => z.Select(q => q.Key)).Distinct().OrderBy(v => g.Dm.vat_tu.IndexOf(v))) Muc(v);
            if (vong.Any(v => v.Zm.Count > 0)) Muc(dtcd);
            foreach (NgoaiDc n in ngoai.Values.Where(n => cot.Any(c => c.N == n))) if (n.V != null) Muc(n.V); else if (n.CoBang) muc.Add(new KeyValuePair<object, string>(n, n.Ten));
            muc.Add(new KeyValuePair<object, string>("hop", "HỘP KỸ THUẬT"));
            Muc(ttin);
            if (nguonPhu > 0) Muc(psu);

            double xb = Math.Max(xF + 900, xGhi + 600), rh = 620, x1 = xb + 700, x2 = x1 + 1500, x3 = x2 + 5400, yb = Math.Max(y[tang.Count], rh * (muc.Count + 2)), yc = yb - rh * (muc.Count + 2);
            for (int i = 0; i <= muc.Count + 2; i++) Net(lChu, new[] { xb, yb - rh * i, x3, yb - rh * i });
            Net(lChu, new[] { xb, yb, xb, yc }); Net(lChu, new[] { x3, yb, x3, yc });
            Net(lChu, new[] { x1, yb - rh, x1, yc }); Net(lChu, new[] { x2, yb - rh, x2, yc });
            Chu((xb + x3) / 2, yb - rh / 2, "BẢNG KÝ HIỆU", 250, AttachmentPoint.MiddleCenter, lChu);
            Chu((xb + x1) / 2, yb - 1.5 * rh, "STT", 170, AttachmentPoint.MiddleCenter, lChu);
            Chu((x1 + x2) / 2, yb - 1.5 * rh, "KÝ HIỆU", 170, AttachmentPoint.MiddleCenter, lChu);
            Chu((x2 + x3) / 2, yb - 1.5 * rh, "MÔ TẢ", 170, AttachmentPoint.MiddleCenter, lChu);
            for (int i = 0; i < muc.Count; i++)
            {
                double ym = yb - rh * (i + 2.5), xm = (x1 + x2) / 2;
                Chu((xb + x1) / 2, ym, (i + 1).ToString(CultureInfo.InvariantCulture), 170, AttachmentPoint.MiddleCenter, lChu);
                if (muc[i].Key is VatTu) Dat((VatTu)muc[i].Key, xm, ym, 900, 460);
                else if (muc[i].Key is NgoaiDc) HinhNgoai((NgoaiDc)muc[i].Key, xm, ym);
                else HopKyThuat(g, M(xm - 400, ym - 190), M(xm + 400, ym + 190), lChu);
                MText mm = Chu(x2 + 120, ym, muc[i].Value, 165, AttachmentPoint.MiddleLeft, lChu);
                mm.Width = (x3 - x2 - 200) * U;
            }

            // --- Kết quả: để người thiết kế đối chiếu sức chứa loop của hãng tủ ---
            SortedDictionary<string, int> dem = new SortedDictionary<string, int>(StringComparer.Ordinal);
            Action<string, int> CongMa = (m, n) => { if (n > 0) { int c; dem.TryGetValue(m, out c); dem[m] = c + n; } };
            foreach (VongDc v in vong)
            {
                foreach (KeyValuePair<VatTu, int> kv in v.Tb.Concat(v.Coi).Concat(v.CoiDc).Concat(v.Zm.SelectMany(z => z))) CongMa(kv.Key.ma, kv.Value);
                foreach (KeyValuePair<NgoaiDc, int> kv in v.Gs.Concat(v.Dk)) if (kv.Key.V != null) CongMa(kv.Key.V.ma, kv.Value);
                CongMa("BC_ISO", v.Iso); CongMa("BC_DTCD", v.Zm.Count);
            }
            Dictionary<string, object> kq = new Dictionary<string, object> { { "op", "so_do" }, { "he", "bc_dc" }, { "so_loop", nLoop + duPhong }, { "loop_du_phong", duPhong }, { "thiet_bi", dem },
                { "module", new Dictionary<string, object> { { "cm", vong.Sum(v => v.Cm) }, { "zm", vong.Sum(v => v.Zm.Count) }, { "giam_sat", vong.Sum(v => v.Gs.Values.Sum()) }, { "dieu_khien", vong.Sum(v => v.Dk.Values.Sum()) } } },
                { "dia_chi", Enumerable.Range(1, nLoop).ToDictionary(l => "LOOP " + l, l => (object)vong.Where(v => v.Loop == l).Sum(v => v.DiaChi)) } };
            if (boQua.Count > 0) kq["bo_qua"] = boQua.ToList();
            if (nhac.Count > 0) kq["nhac"] = nhac;
            g.KqDoc.Add(kq);
        }

        /// Hộp kỹ thuật ở trục đứng: khung + nơ tô đặc xanh lá (như bản mẫu).
        static void HopKyThuat(GoiSpec g, Point3d a, Point3d b, ObjectId layer)
        {
            Point3d tam = new Point3d((a.X + b.X) / 2, (a.Y + b.Y) / 2, 0), c = new Point3d(b.X, a.Y, 0), d = new Point3d(a.X, b.Y, 0);
            Them(g, new Solid(a, c, tam) { LayerId = layer, ColorIndex = 3 });
            Them(g, new Solid(d, b, tam) { LayerId = layer, ColorIndex = 3 });
            Them(g, TaoPline(new List<Point3d> { a, c, b, d }, true, layer));
        }
    }
}
