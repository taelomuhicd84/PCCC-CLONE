// Mẫu block, layer của sơ đồ chữa cháy (người dùng 24/12/2026: "có nút thay block với layer mẫu để sau này tôi sửa"): bảng loại nét + layer gốc, khớp tên gõ
// không dấu, co block người dùng về cỡ hình gốc, ánh xạ loại nét ⇒ layer người dùng (MAU_SO_DO.json). File THUẦN; phần đọc, ghi MAU_SO_DO.dwg ở MauSoDo.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public class LoaiNet { public string Khoa = "", Ten = ""; public Dictionary<string, LopPhang> Lop = new Dictionary<string, LopPhang>(); /* tên layer đủ ⇒ thuộc tính gốc */ }
    public class LopMau { public int Argb; public string Mau = "", KieuNet = ""; } // layer đọc từ file mẫu, để cửa sổ mẫu hiện

    public static class MauSd
    {
        public const string TIEN_TO_LOP = "PCCC_TT_SD_", THAY_BANG = "Thay bằng block ";
        const int DN_CHINH = 65; // như SoDoKg: từ DN65 là ống chính
        static readonly int[] DN = { 15, 20, 25, 32, 40, 50, 65, 80, 90, 100, 125, 150, 200, 250, 300 };

        // khoá, tên hiện, "hậu tố layer:màu:bề dày 1/100 mm (0 = mặc định)[:dut]"; màu, nét như SoDoKg + HinhBom đặt (Thu10_MauSoDo soát lệch). Layer ONG_DN* thêm ở Loai.
        static readonly string[][] BANG = {
            new string[] { "ONG_CHINH", "Ống chính (từ DN65)", "ONG_VE_BOM:1:13 BOM_ONG:1:0" },
            new string[] { "ONG_NHANH", "Ống nhánh (dưới DN65)", "" },
            new string[] { "ONG_THIEU_DN", "Ống chưa có đường kính", "ONG_THIEU_DN:30:13" },
            new string[] { "NOI_TANG", "Ống đứng nối tầng (kéo dài)", "NOI_TANG:1:13:dut" },
            new string[] { "CHU_DN", "Chữ DN", "CHU_DN:3:0" },
            new string[] { "DAU", "Đầu phun", "DAU:7:35" },
            new string[] { "TU", "Tủ chữa cháy", "TU:5:35" },
            new string[] { "VAN", "Van, công tắc", "VAN:7:35 BOM_VAN:2:0 BOM_KHOA:4:0" },
            new string[] { "HONG_TIEP", "Họng tiếp nước, họng lấy nước", "HONG_TIEP:7:35" },
            new string[] { "CHU_DAN", "Chữ dẫn, ghi chú", "GHI_CHU:7:0 BOM_CHU:7:0" },
            new string[] { "TEN_NUT", "Tên nút, tên ống đứng", "NUT:7:0 KHAC:4:0" },
            new string[] { "NHAN", "Tên tầng", "NHAN:7:0" },
            new string[] { "VUNG", "Khu vực tính toán", "VUNG:1:25" },
            new string[] { "KY_HIEU", "Bảng ký hiệu", "KY_HIEU:7:0 BOM_KYHIEU:7:0" },
            new string[] { "TIEU_DE", "Tiêu đề", "TIEU_DE:4:0" },
            new string[] { "PHONG_BOM", "Phòng bơm, máy bơm", "PHONG_BOM:7:0 BOM_MAY:3:0" },
            new string[] { "BE_NUOC", "Bể nước", "BE_NUOC:7:0:dut BOM_BE:8:0" },
            new string[] { "DAY_DIEN", "Dây điện, tín hiệu", "BOM_DIEN:42:0" },
            new string[] { "THONG_SO_BOM", "Khung thông số bơm", "THONG_SO_BOM:7:30" },
            new string[] { "CHI_TIET", "Chi tiết tủ", "CHI_TIET:7:0" },
            new string[] { "BANG", "Bảng kết quả tính", "BANG:7:0" } };

        /// Loại nét ⇒ tên layer người dùng chọn thay cho mọi layer gốc của loại đó. Không có ở đây = dùng layer gốc.
        public static Dictionary<string, string> AnhXa = new Dictionary<string, string>();
        /// Đọc từ file mẫu lần gần nhất: thuộc tính layer; ký hiệu đã thay ⇒ thay bằng gì.
        public static readonly Dictionary<string, LopMau> LopDoc = new Dictionary<string, LopMau>(StringComparer.OrdinalIgnoreCase);
        public static readonly Dictionary<string, string> Nguon = new Dictionary<string, string>();

        static List<LoaiNet> loai; static readonly Dictionary<string, LoaiNet> theoLop = new Dictionary<string, LoaiNet>();
        public static List<LoaiNet> Loai
        {
            get
            {
                if (loai != null) return loai;
                List<LoaiNet> ds = new List<LoaiNet>();
                foreach (string[] b in BANG)
                {
                    LoaiNet l = new LoaiNet(); l.Khoa = b[0]; l.Ten = b[1]; ds.Add(l);
                    foreach (int dn in DN) if (b[0] == (dn >= DN_CHINH ? "ONG_CHINH" : "ONG_NHANH")) l.Lop[TIEN_TO_LOP + "ONG_DN" + dn] = Lop(1, dn >= DN_CHINH ? 30 : 13, false);
                    foreach (string s in b[2].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { string[] p = s.Split(':'); l.Lop[TIEN_TO_LOP + p[0]] = Lop(short.Parse(p[1]), int.Parse(p[2]), p.Length > 3); }
                    foreach (string t in l.Lop.Keys) theoLop[t] = l;
                }
                return loai = ds;
            }
        }
        static LopPhang Lop(short mau, int net, bool dut) { LopPhang l = new LopPhang(); l.Mau = mau; l.Net = net; l.Dut = dut; return l; }

        /// Tên layer sẽ vẽ của một layer gốc PCCC_TT_SD_*: theo ánh xạ của người dùng, không có thì chính nó.
        public static string TenLop(string lop)
        {
            LoaiNet l; string t;
            return AnhXa.Count > 0 && Loai.Count > 0 && theoLop.TryGetValue(lop, out l) && AnhXa.TryGetValue(l.Khoa, out t) ? t : lop;
        }

        /// Layer người dùng này có làm tên thay được không: layer 0, layer xref và layer riêng của plugin (đường nóc, cao độ…) chỉ lấy màu, nét.
        public static bool DungTen(string lop) { return lop != "0" && lop.IndexOf('|') < 0 && !lop.StartsWith("PCCC_TT_", StringComparison.OrdinalIgnoreCase); }

        /// Layer mẫu (tên gốc) mà ký hiệu nằm trên đó, như SoDoKg.Kh và HinhBom.LOP.
        public static string LopKhoi(string ten)
        {
            string t = ten == "BOM" || ten == "BOM_BU" ? "BOM_MAY" : Array.IndexOf(new string[] { "KHOP_MEM", "Y_LOC", "DONG_HO", "BINH_TICH_AP", "TU_BOM_2", "VAN_PHAO" }, ten) >= 0 ? "BOM_KYHIEU"
                : ten == "RO_HUT" || ten == "CONG_TAC_AP" || ten == "VAN_AN_TOAN" ? "BOM_ONG" : ten.Contains("DAU") ? "DAU" : ten.Contains("TU_") ? "TU" : ten.StartsWith("HONG_") ? "HONG_TIEP" : "VAN";
            return TIEN_TO_LOP + t;
        }

        /// Tên hiện của ký hiệu; ký hiệu mặt bằng MB_* không có tên riêng trong bảng ký hiệu.
        public static string TenKhoi(string khoa)
        {
            KhoiSd k = KyHieuSd.Goc[khoa];
            return k.Nghia != "" ? k.Nghia : KyHieuSd.Goc[khoa == "MB_DAU" ? "DAU_XUONG" : khoa.Substring(3)].Nghia + " (MẶT BẰNG)";
        }

        public static List<KeyValuePair<string, string>> DsKhoi() { return new List<string>(KyHieuSd.Goc.Keys).ConvertAll(k => new KeyValuePair<string, string>(k, TenKhoi(k))); }
        public static List<KeyValuePair<string, string>> DsLoai() { return Loai.ConvertAll(l => new KeyValuePair<string, string>(l.Khoa, l.Ten)); }

        /// Chữ gõ (khoá hoặc tên, không cần dấu, không cần đủ) ⇒ các khoá khớp: đúng khoá / đúng tên thì một, không thì mọi tên có đủ các từ đã gõ.
        public static List<string> Tim(string chu, List<KeyValuePair<string, string>> ds)
        {
            List<string> r = new List<string>(); string s = ChuVn.Slug(chu);
            if (s == "") return r;
            foreach (KeyValuePair<string, string> p in ds) if (ChuVn.Slug(p.Key) == s || ChuVn.Slug(p.Value) == s) { r.Add(p.Key); return r; }
            foreach (KeyValuePair<string, string> p in ds)
            {
                string noi = "-" + ChuVn.Slug(p.Key) + "-" + ChuVn.Slug(p.Value); bool du = true;
                foreach (string t in s.Split('-')) du &= noi.Contains("-" + t);
                if (du) r.Add(p.Key);
            }
            return r;
        }

        /// Hộp bao nét của hình sau khi quay rad quanh gốc.
        public static double[] HopQuay(KhoiSd k, double rad)
        {
            KhoiPhang q = new KhoiPhang(); q.Goc = rad; KhoiSd r = new KhoiSd();
            foreach (NetPhang n in k.Net) { NetPhang m = new NetPhang(); m.Dinh = KyHieuSd.Duong(n).ConvertAll<double[]>(p => KyHieuSd.Dat(q, p[0], p[1])); r.Net.Add(m); }
            KyHieuSd.TinhHop(r); return r.Hop;
        }

        /// Hệ số co hình có hộp bao hop về cỡ hình gốc: theo chiều dài trên ống nếu ống ngắt ở hai mép (Nua > 0), không thì theo chiều cao. 0 = hình không có bề nào để đo.
        public static double TiLeCo(KhoiSd goc, double[] hop)
        {
            double w = hop[2] - hop[0], h = hop[3] - hop[1], gh = goc.Hop[3] - goc.Hop[1];
            if (goc.Nua > 0 && w > 1e-9) return 2 * goc.Nua / w;
            if (h > 1e-9 && gh > 1e-9) return gh / h;
            return w > 1e-9 ? (goc.Hop[2] - goc.Hop[0]) / w : 0;
        }

        /// Dấu ghi kèm ký hiệu, layer do plugin tự dựng trong file mẫu. Đọc lại còn khớp dấu = người dùng chưa sửa ⇒ bản plugin sau đổi hình gốc thì được thay theo; lệch dấu = của người dùng, giữ.
        public static string DauGoc(KhoiSd k)
        {
            StringBuilder s = new StringBuilder(); Action<double> so = x => s.Append(Math.Round(x, 4).ToString("0.####", CultureInfo.InvariantCulture)).Append(' ');
            foreach (NetPhang n in k.Net) { s.Append(n.Kin ? 'k' : '-').Append(n.To ? 't' : '-'); so(n.Day); foreach (double[] d in n.Dinh) { so(d[0]); so(d[1]); so(d[2]); } }
            foreach (ChuPhang c in k.Chu) { s.Append(c.Chu).Append('|'); so(c.U); so(c.V); so(c.Cao); }
            uint h = 2166136261; foreach (char c in s.ToString()) h = unchecked((h ^ c) * 16777619); // FNV-1a
            return " [mẫu gốc " + h.ToString("x8") + "]";
        }
        public static string DauGoc(string mau, int net, string kieuNet) { return "Mẫu gốc " + mau + "/" + net + "/" + kieuNet; }

        /// Hai hình cùng nét, cùng chữ (sai số 1e-6 mm).
        public static bool Giong(KhoiSd a, KhoiSd b)
        {
            if (a.Net.Count != b.Net.Count || a.Chu.Count != b.Chu.Count) return false;
            Func<double, double, bool> gan = (x, y) => Math.Abs(x - y) < 1e-6;
            for (int i = 0; i < a.Net.Count; i++)
            {
                NetPhang m = a.Net[i], n = b.Net[i];
                if (m.Kin != n.Kin || m.To != n.To || !gan(m.Day, n.Day) || m.Dinh.Count != n.Dinh.Count) return false;
                for (int j = 0; j < m.Dinh.Count; j++) for (int t = 0; t < 3; t++) if (!gan(m.Dinh[j][t], n.Dinh[j][t])) return false;
            }
            for (int i = 0; i < a.Chu.Count; i++) { ChuPhang m = a.Chu[i], n = b.Chu[i]; if (m.Chu != n.Chu || !gan(m.U, n.U) || !gan(m.V, n.V) || !gan(m.Cao, n.Cao)) return false; }
            return true;
        }

        /// MAU_SO_DO.json: {"lop": {"<loại nét>": "<layer người dùng>"}}. Chưa có file ⇒ rỗng; loại lạ, tên trống bỏ qua; JSON hỏng ⇒ ném lỗi có tên file.
        public static Dictionary<string, string> DocAnhXa(string file)
        {
            Dictionary<string, string> r = new Dictionary<string, string>(); Dictionary<string, object> d = File.Exists(file) ? DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(file)), "lop")) : null;
            if (d != null) foreach (LoaiNet l in Loai) { string t = DocJson.Chu(DocJson.Lay(d, l.Khoa)).Trim(); if (t != "") r[l.Khoa] = t; }
            return r;
        }

        public static void GhiAnhXa(string file, Dictionary<string, string> anhXa)
        {
            Dictionary<string, object> d = new Dictionary<string, object>(); d["lop"] = anhXa;
            File.WriteAllText(file, DocJson.Viet(d), new UTF8Encoding(false));
        }
    }
}
