// Đọc dữ liệu bóc khối lượng: vat_tu.json (danh mục), khoi_luong.json (mục, quy ước, quy tắc, layer mẫu, nhận dạng), mau_cua_toi.json (phần người dùng
// sửa: gán block, gán layer, block thay, quy ước). File thuần .NET, thử bằng 04_KIEM_THU/thu_kl_thuan.ps1.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace TKPCCC.KhoiLuong
{
    public class BoDuLieu
    {
        public const string BO_QUA = "-"; // giá trị trong GanLop, GanBlock: người dùng bảo đừng đếm
        public const string BO_BANG = "bang", BO_DINH_MUC = "dinh_muc", BO_SUA = "sua"; // bộ hao hụt
        public Dictionary<string, VatTuKl> VatTu = new Dictionary<string, VatTuKl>(StringComparer.OrdinalIgnoreCase);
        public List<MucKl> Muc = new List<MucKl>();
        public List<QuyUocKl> QuyUoc = new List<QuyUocKl>();
        public List<QuyTacKl> QuyTac = new List<QuyTacKl>();
        public List<GopTachKl> GopTach = new List<GopTachKl>();
        public List<LopMauKl> LopMau = new List<LopMauKl>();
        public List<BlockGioKl> BlockGio = new List<BlockGioKl>();
        /// Khoá: LopLa.Khoa ("tên|màu|kiểu nét") hoặc riêng tên layer → mã.
        public Dictionary<string, string> GanLop = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// Khoá: BlockLa.Khoa + "|" + VanTay, hoặc riêng BlockLa.Khoa ("tên|trạng thái") → mã.
        public Dictionary<string, string> GanBlock = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// Mã → tên block của người dùng trong PCCC_CUA_TOI.dwg, thay cho block mẫu.
        public Dictionary<string, string> BlockThay = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// Khoá "nhan_dang" của khoi_luong.json (NhanDangKl đọc) và từ điển tên block riêng của máy này (tu_dien_block.json, không commit; có thể rỗng).
        public Dictionary<string, object> NhanDang = new Dictionary<string, object>();
        public Dictionary<string, object> TuDienBlock = new Dictionary<string, object>();
        /// Khác "" = file riêng có mà không đọc được: vẫn bóc bằng dữ liệu gốc nhưng KHÔNG ghi đè file đó.
        public string LoiRieng = "";
        string fRieng = "";
        readonly HashSet<string> gioRieng = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static BoDuLieu Doc(string fVatTu, string fKhoiLuong, string fileRieng)
        {
            BoDuLieu d = new BoDuLieu();
            foreach (Dictionary<string, object> o in Ds(DocJson(fVatTu), "vat_tu"))
            {
                VatTuKl v = new VatTuKl { Ma = S(o, "ma"), Ten = S(o, "ten"), Dvt = S(o, "dvt"), He = S(o, "he"), Loai = S(o, "loai"), KyHieu = S(o, "ky_hieu") };
                v.DoBang = v.Loai == "tuyen" ? "met_tuyen" : v.Loai == "block" ? "dem_block" : "nhap_tay";
                d.VatTu[v.Ma] = v;
            }
            Dictionary<string, object> k = DocJson(fKhoiLuong);
            foreach (KeyValuePair<string, object> p in Tu(k, "vat_tu"))
            {
                VatTuKl v; Dictionary<string, object> o = p.Value as Dictionary<string, object>;
                if (o == null || !d.VatTu.TryGetValue(p.Key, out v)) continue;
                v.Muc = S(o, "muc", v.Muc); v.MucIn = S(o, "muc_in"); v.DoBang = S(o, "do_bang", v.DoBang); v.DvtPhu = S(o, "dvt_phu"); v.Nhom = S(o, "nhom");
                if (o.ContainsKey("chong_chay")) v.ChongChay = B(o, "chong_chay", false);
            }
            foreach (Dictionary<string, object> o in Ds(k, "muc")) d.Muc.Add(new MucKl { Ma = S(o, "ma"), Ten = S(o, "ten"), Hsnt = S(o, "hsnt") });
            foreach (Dictionary<string, object> o in Ds(k, "quy_uoc"))
            {
                double tri = N(o, "tri", 0);
                d.QuyUoc.Add(new QuyUocKl { Ma = S(o, "ma"), Ten = S(o, "ten"), Dvt = S(o, "dvt"), Nguon = S(o, "nguon"), Goc = tri, Tri = tri, CoNguon = B(o, "co_nguon", false), DinhMuc = N(o, "dinh_muc", double.NaN), NguonDm = S(o, "nguon_dm") });
            }
            foreach (Dictionary<string, object> o in Ds(k, "quy_tac"))
            {
                QuyTacKl q = new QuyTacKl { Ma = S(o, "ma"), Ra = S(o, "ra"), DienGiai = S(o, "dien_giai"), CanCu = S(o, "can_cu"), TuMuc = S(o, "tu_muc"), MucRa = S(o, "muc_ra"),
                    CoThi = N(o, "co_thi", 0), Nhan = S(o, "nhan"), Chia = S(o, "chia"), Thay = S(o, "thay"), CanCo = S(o, "can_co"), Soat = B(o, "soat", false), Bat = B(o, "bat", true) };
                foreach (KeyValuePair<string, object> t in Tu(o, "tu")) q.Tu[t.Key] = Convert.ToDouble(t.Value, CultureInfo.InvariantCulture);
                d.QuyTac.Add(q);
            }
            foreach (Dictionary<string, object> o in Ds(k, "gop_tach"))
                d.GopTach.Add(new GopTachKl { MaGop = S(o, "ma_gop"), LyDo = S(o, "ly_do"), MacDinhTach = B(o, "mac_dinh_tach", false), BoGop = B(o, "bo_gop", false), MaTach = ((IEnumerable)o["ma_tach"]).Cast<object>().Select(x => x.ToString()).ToList() });
            foreach (Dictionary<string, object> o in Ds(k, "lop_mau"))
            {
                LopMauKl l = new LopMauKl { Ma = S(o, "ma"), Ten = S(o, "ten"), Mau = S(o, "mau", "7"), KieuNet = S(o, "kieu_net", "Continuous"), Nhom = S(o, "nhom"), GhiChu = S(o, "ghi_chu") };
                foreach (KeyValuePair<string, object> t in Tu(o, "bo_ten")) l.BoTen[t.Key] = t.Value.ToString();
                d.LopMau.Add(l);
            }
            foreach (Dictionary<string, object> o in Ds(k, "block_gio")) d.BlockGio.Add(DocGio(o));
            d.NhanDang = Tu(k, "nhan_dang");
            d.DocRieng(fileRieng);
            return d;
        }

        void DocRieng(string f)
        {
            fRieng = f ?? "";
            if (fRieng == "") return;
            try
            {
                string td = Path.Combine(Path.GetDirectoryName(fRieng), "tu_dien_block.json");
                if (File.Exists(td)) TuDienBlock = DocJson(td);
            }
            catch (Exception) { } // từ điển chỉ để gợi ý: hỏng thì thôi
            if (!File.Exists(fRieng)) return;
            Dictionary<string, object> r;
            try { r = DocJson(fRieng); }
            catch (Exception ex) { LoiRieng = "Không đọc được " + fRieng + " (" + ex.Message + "): đang dùng dữ liệu mẫu, phần gán của bạn chưa được áp và sẽ không bị ghi đè."; return; }
            foreach (KeyValuePair<string, object> p in Tu(r, "gan_lop")) GanLop[p.Key] = p.Value.ToString();
            foreach (KeyValuePair<string, object> p in Tu(r, "gan_block")) GanBlock[p.Key] = p.Value.ToString();
            foreach (KeyValuePair<string, object> p in Tu(r, "block_thay")) BlockThay[p.Key] = p.Value.ToString();
            foreach (KeyValuePair<string, object> p in Tu(r, "quy_uoc")) { QuyUocKl q = QuyUoc.FirstOrDefault(x => x.Ma == p.Key); if (q != null) q.Tri = Convert.ToDouble(p.Value, CultureInfo.InvariantCulture); }
            foreach (KeyValuePair<string, object> p in Tu(r, "quy_tac")) foreach (QuyTacKl q in QuyTac.Where(x => x.Ma == p.Key)) q.Bat = p.Value is bool && (bool)p.Value;
            foreach (Dictionary<string, object> o in Ds(r, "block_gio"))
            {
                BlockGioKl g = DocGio(o);
                BlockGio.RemoveAll(x => string.Equals(x.Ten, g.Ten, StringComparison.OrdinalIgnoreCase));
                BlockGio.Add(g); gioRieng.Add(g.Ten);
            }
        }

        /// Khai block ống gió của người dùng (tham số dài, rộng, chỗ đọc cao). LuuRieng ghi lại.
        public void ThemBlockGio(BlockGioKl g)
        {
            BlockGio.RemoveAll(x => string.Equals(x.Ten, g.Ten, StringComparison.OrdinalIgnoreCase));
            BlockGio.Add(g); gioRieng.Add(g.Ten);
        }

        /// Ghi phần người dùng sửa. Ném lỗi khi không ghi được hoặc file riêng đang hỏng: nơi gọi báo người dùng.
        public void LuuRieng()
        {
            if (LoiRieng != "") throw new IOException(LoiRieng);
            if (fRieng == "") throw new IOException("Chưa có đường dẫn mau_cua_toi.json.");
            Dictionary<string, object> r = File.Exists(fRieng) ? DocJson(fRieng) : new Dictionary<string, object>(); // giữ khoá lạ của bản mới hơn
            r["gan_lop"] = GanLop; r["gan_block"] = GanBlock; r["block_thay"] = BlockThay;
            r["quy_uoc"] = QuyUoc.Where(q => q.Tri != q.Goc).ToDictionary(q => q.Ma, q => (object)q.Tri);
            r["quy_tac"] = QuyTac.GroupBy(q => q.Ma).ToDictionary(g => g.Key, g => (object)g.First().Bat);
            r["block_gio"] = BlockGio.Where(g => gioRieng.Contains(g.Ten)).Select(g => new Dictionary<string, object> {
                { "ten", g.Ten }, { "ma", g.Ma }, { "kieu", g.Kieu }, { "dai", g.Dai }, { "rong", g.Rong }, { "cao", g.Cao }, { "dai_co_dinh", g.DaiCoDinh } }).ToList();
            TKPCCC.HangDoi.GhiAnToan(fRieng, new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(r));
        }

        public VatTuKl Tim(string ma) { VatTuKl v; return ma != null && VatTu.TryGetValue(ma, out v) ? v : null; }

        public double Tri(string maQuyUoc)
        {
            QuyUocKl q = QuyUoc.FirstOrDefault(x => x.Ma == maQuyUoc);
            if (q == null) throw new KeyNotFoundException("khoi_luong.json thiếu quy ước " + maQuyUoc);
            return q.Tri;
        }

        /// Bộ hao hụt đang dùng: mọi quy ước có định mức phải khớp trọn một bộ, lệch một số là "số bạn sửa".
        public string BoHaoHut
        {
            get
            {
                List<QuyUocKl> hh = QuyUoc.Where(q => !double.IsNaN(q.DinhMuc)).ToList();
                return hh.All(q => q.Tri == q.Goc) ? BO_BANG : hh.All(q => q.Tri == q.DinhMuc) ? BO_DINH_MUC : BO_SUA;
            }
        }

        /// Chỉ đổi số đang dùng, chưa ghi file: người gọi gọi LuuRieng.
        public void DatBoHaoHut(string bo)
        {
            if (bo != BO_BANG && bo != BO_DINH_MUC) return;
            foreach (QuyUocKl q in QuyUoc.Where(x => !double.IsNaN(x.DinhMuc))) q.Tri = bo == BO_BANG ? q.Goc : q.DinhMuc;
        }

        public static string TenBoHaoHut(string bo) { return bo == BO_BANG ? "Theo bảng của bạn" : bo == BO_DINH_MUC ? "Theo định mức TT 38/2026" : "Số bạn sửa"; }

        public string TenMuc(string ma) { MucKl m = Muc.FirstOrDefault(x => x.Ma == ma); return m != null ? m.Ten : ma; }

        /// khoa = mã vật tư, hoặc "nhom:<nhóm>" = mọi mã của nhóm.
        public bool ThuocNhom(string ma, string khoa)
        {
            if (!khoa.StartsWith("nhom:", StringComparison.Ordinal)) return string.Equals(ma, khoa, StringComparison.OrdinalIgnoreCase);
            VatTuKl v = Tim(ma);
            return v != null && v.Nhom == khoa.Substring(5);
        }

        static BlockGioKl DocGio(Dictionary<string, object> o)
        {
            return new BlockGioKl { Ten = S(o, "ten"), Ma = S(o, "ma"), Kieu = S(o, "kieu", "ONG"), Dai = S(o, "dai"), Rong = S(o, "rong"), Cao = S(o, "cao", "chu"), DaiCoDinh = N(o, "dai_co_dinh", 0) };
        }

        // ---------- đọc JSON ----------
        static Dictionary<string, object> DocJson(string f)
        {
            Dictionary<string, object> d = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>;
            if (d == null) throw new InvalidDataException(Path.GetFileName(f) + " không phải một đối tượng JSON");
            return d;
        }
        static Dictionary<string, object> Tu(Dictionary<string, object> o, string k) { object x; return o.TryGetValue(k, out x) && x is Dictionary<string, object> ? (Dictionary<string, object>)x : new Dictionary<string, object>(); }
        static IEnumerable<Dictionary<string, object>> Ds(Dictionary<string, object> o, string k) { object x; return o.TryGetValue(k, out x) && x is IEnumerable ? ((IEnumerable)x).OfType<Dictionary<string, object>>() : Enumerable.Empty<Dictionary<string, object>>(); }
        static string S(Dictionary<string, object> o, string k) { return S(o, k, ""); }
        static string S(Dictionary<string, object> o, string k, string md) { object x; return o.TryGetValue(k, out x) && x != null ? Convert.ToString(x, CultureInfo.InvariantCulture) : md; }
        static double N(Dictionary<string, object> o, string k, double md) { object x; return o.TryGetValue(k, out x) && x != null ? Convert.ToDouble(x, CultureInfo.InvariantCulture) : md; }
        static bool B(Dictionary<string, object> o, string k, bool md) { object x; return o.TryGetValue(k, out x) && x is bool ? (bool)x : md; }
    }
}
