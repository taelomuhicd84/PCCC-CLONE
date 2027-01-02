// Lệnh hút khói tự động từ vùng: PCCC_TT_HK_TUDONG (hai điểm cửa sổ ⇒ nhận vùng, chọn vùng phải hút, tách hệ, đặt quạt, đi ống, tính, vẽ, ghi file), PCCC_TT_HK_THAYBLOCK. C# 5.
// Nút trên trang, lệnh gõ tay, thao tác spec "hut_khoi" đều gọi TT_HkTuDong. Luật chọn vùng ở PhanLoaiHk.cs, tách hệ ở TachHeHk.cs, chỗ đặt quạt ở ChonQuatHk.cs, block ở BlockHk.cs.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using Gdi = System.Drawing;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double TT_HK_CACH_CUM = 5;                                // m, quy ước: không đọc được tên mặt bằng thì hai cụm vùng cách nhau hơn thế là hai tầng
        const double TT_HK_CUA = 0.9;                                   // m, quy ước: cánh cửa khi không đọc được
        const double TT_HK_CACH_BANG = 2;                               // m, quy ước: bảng cách cửa sổ quét, cách nhau
        const double TT_HK_NHIN_XA = 15, TT_HK_KHUC = 8;                // m, quy ước: từ ranh nhìn ra xa thế mà thoáng là mặt ngoài nhà; khúc ranh dài hơn thì thử nhiều chỗ đặt quạt
        const double TT_HK_TUONG = 1, TT_HK_TUONG_HEP = 0.5, TT_HK_MAU = 0.05; // m, quy ước: mảng tường đặc từ thế thì ống đi thẳng ra; hẹp hơn thì phải xoay ống đứng; hẹp hơn nữa (cao ống lớn nhất) thì bỏ; bước lấy mẫu
        const double TT_HK_KHE_TRUC = 0.2;                              // m, quy ước: khe giữa hai ống đứng của hai hệ đặt cạnh nhau
        const double TT_HK_O_TRUC = 0.5;                                // m: quạt cách tâm trục đứng có chữ trong thế là đặt ở trục
        const double TT_HK_THANG = 1.5, TT_HK_BAC = 0.4, TT_HK_KINH = 0.04;              // m, quy ước: bậc thang ngoài nhà cách tường trong thế là vướng; hai bậc liền nhau cách không quá thế; nét sâu trong tường hơn thế là nét kính, nông hơn là lớp trát
        const double TT_HK_GAN_TRUC = 15, TT_HK_HOP_MIN = 0.5;          // m, quy ước: trục có chữ xa vùng hơn thế thì xét hộp không chữ; cạnh hộp kể cả thành
        const string TT_HK_MIEN = "HK-MIEN", TT_HK_TONG = "HK-TONG-HOP", TT_HK_CHUA_LAM = "CHƯA LÀM ĐƯỢC"; // dấu hkphu của bảng tổng hợp; kết luận của hệ lỗi
        static readonly string[] TT_HK_BO_XET = { "sảnh thang máy", "sảnh trước thang bộ", "ram dốc" }; // lý do bỏ (GhiBo, Rai.cs) mà hút khói vẫn phải xét
        static readonly Regex TT_HK_TRUC = new Regex(@"\b(TRUC (KY THUAT|KT|HUT|GIO|KHOI)|HOP (KY THUAT|KT|GEN)|GEN|SHAFT|GIENG(?! TROI))\b");
        static readonly Regex TT_HK_DAU_PHUN = new Regex(@"^SPR_DAU_|SPRINKLER|DAU[ _-]?PHUN"), TT_HK_BAO_KHOI = new Regex(@"^BC_KHOI|SMOKE|DAU[ _-]?BAO[ _-]?(CHAY[ _-]?)?KHOI");

        /// Vùng, hệ của lượt tự động gần nhất; trang hiện và bật tắt ở đây.
        public static List<VungTd> TT_HkVungTd = new List<VungTd>();
        public static List<TomTatHe> TT_HkHeTd = new List<TomTatHe>();
        static List<ThamSo> ttHkCt;
        static double[] ttHkCua; static string ttHkDauTd = "";          // cửa sổ (WCS), dấu bản vẽ của lượt gần nhất
        static readonly Dictionary<string, string> ttHkTenHo = new Dictionary<string, string>(); // tên phòng không ra vùng ở lần máy nhận vùng, theo khung tầng: lượt sau vẫn phải nhắc
        static readonly Dictionary<string, List<string>> ttHkLuuY = new Dictionary<string, List<string>>(); // lưu ý của từng hệ: MoHe xoá LuuY
        class TT_GiuHk { public List<string> Cau; public string ChonQuat; public double[] Quat; public bool Tuong; public string Xa = ""; } // Quat: chỗ quạt lúc đó, m WCS; Tuong: quạt có ghi mảng tường, kéo khỏi mảng thì TT_HkDocTuong nhắc
        static readonly Dictionary<string, TT_GiuHk> ttHkGiu = new Dictionary<string, TT_GiuHk>(); // câu của lượt tự động còn đúng khi chỉ sửa tuyến, theo hệ: nút 2, 3, 4 xoá LuuY
        static readonly Dictionary<string, KeyValuePair<string, List<string>>> ttHkCauTuyen = new Dictionary<string, KeyValuePair<string, List<string>>>(); // dấu tuyến, câu của lần máy đi ống gần nhất, theo hệ: tuyến còn nguyên thì câu còn đúng
        static readonly HashSet<string> ttHkBoHe = new HashSet<string>(); // hệ lượt trước, lượt này không còn
        static readonly Dictionary<string, double[]> ttHkQuatMay = new Dictionary<string, double[]>(); // chỗ máy đặt quạt, m WCS: khác đi là người dùng đã kéo
        static TT_GoHk ttHkGo = new TT_GoHk();                          // số người dùng đã gõ của bản vẽ ttHkDauTd, mọi cửa sổ
        static Dictionary<string, string> ttHkCtCu = new Dictionary<string, string>(); // ô công trình đang là số gõ lúc xong lượt trước: sang bản vẽ khác, ô không đổi từ đó là của bản vẽ cũ
        static HashSet<string> ttHkDat = new HashSet<string>();         // ô "dat" của lượt spec vừa rồi
        static string ttHkThuDung = "";                                 // chỉ cho kiểm thử: tên hệ mà tới lượt nó thì dừng như bấm Esc

        /// Ô công trình của lượt tự động, sửa được trước khi chạy.
        public static List<ThamSo> TT_HkCongTrinh() { return ttHkCt ?? (ttHkCt = ThamSoHk.TaoCongTrinh()); }
        /// Tên các hệ mở lại được.
        public static List<string> TT_HkDsHe() { return PhienHutKhoi.DsHe().FindAll(s => !ttHkBoHe.Contains(PhienHutKhoi.DauBanVe + "|" + s)); }

        /// Trang đổi hệ: cất hệ đang mở (số vừa gõ còn), mở hệ kia kèm lưu ý của nó.
        public static bool TT_HkMoHe(string ten)
        {
            if (PhienHutKhoi.Vung.Count > 0) { TT_HkCat(); ttHkLuuY[PhienHutKhoi.DauBanVe + "|" + PhienHutKhoi.TenHe()] = new List<string>(PhienHutKhoi.LuuY); }
            if (!PhienHutKhoi.MoHe(ten)) return false;
            List<string> y;
            if (ttHkLuuY.TryGetValue(PhienHutKhoi.DauBanVe + "|" + ten, out y)) PhienHutKhoi.LuuY.AddRange(y);
            return true;
        }

        /// Cất hệ đang mở. Đổi ô Tên hệ mà chưa quét lại thì vùng, số gõ vẫn là của hệ cũ: cất dưới tên đó.
        static void TT_HkCat()
        {
            if (PhienHutKhoi.HeKhac() != "")
            {
                PhienHutKhoi.Ts = PhienHutKhoi.ChepO(PhienHutKhoi.Ts, ThamSoHk.TaoMacDinh()); // PhienHutKhoi.Chup giữ tham chiếu: không sửa ô cũ
                TT_HkDatO(Hk.Tim(PhienHutKhoi.Ts, "HK_TEN"), PhienHutKhoi.HeVung, NguonSo.Nhap);
            }
            PhienHutKhoi.LuuHe();
        }

        /// Thêm lại câu còn đúng, sau câu của lệnh vừa chạy: câu của lần đi ống khi tuyến còn nguyên; câu của lượt tự động, trừ câu chọn chỗ quạt khi quạt đã dời. Câu hết đúng thì bỏ.
        static void TT_HkTraLuuY()
        {
            string khoa = TT_HkKhoaBang(PhienHutKhoi.TenHe());
            double[] q = PhienHutKhoi.Tho == null ? null : PhienHutKhoi.Tho.Quat, g = PhienHutKhoi.Goc;
            KeyValuePair<string, List<string>> ong; TT_GiuHk c;
            if (PhienHutKhoi.Tho != null && g != null && ttHkCauTuyen.TryGetValue(khoa, out ong))
            {
                bool con = ong.Key == TT_HkDauTuyen(PhienHutKhoi.Tho);
                foreach (string s in ong.Value) if (con) TT_HkNhac(s); else PhienHutKhoi.LuuY.Remove(s);
            }
            if (!ttHkGiu.TryGetValue(khoa, out c)) return;
            bool yen = q != null && g != null && c.Quat != null && Math.Max(Math.Abs(q[0] + g[0] - c.Quat[0]), Math.Abs(q[1] + g[1] - c.Quat[1])) <= 0.005;
            if (!yen && q != null && c.Quat != null && !c.Tuong) TT_HkNhac("Quạt đã dời khỏi chỗ của lượt tự động, chỗ mới chưa kiểm cột, ô cửa, cửa sổ, bề rộng tường: chạy lại Tự động từ vùng để máy kiểm.");
            foreach (string s in c.Cau) if (yen || s != c.ChonQuat && s != c.Xa) TT_HkNhac(s); else PhienHutKhoi.LuuY.Remove(s);
            PhienHutKhoi.LocLuuY();
        }

        [CommandMethod("PCCC_TT_HK_TUDONG")]
        public void TT_LenhHkTuDong() { Chay(TT_HkBoc(TT_HkTuDongTay)); }
        [CommandMethod("PCCC_TT_HK_THAYBLOCK")]
        public void TT_LenhHkThayBlock() { Chay(TT_HkBoc(TT_HkThayBlockTay)); }

        static void TT_HkTuDongTay()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            bool coCu = ttHkCua != null && TT_HkCungBanVe(doc) && ttHkDauTd == PhienHutKhoi.DauBanVe;
            Point3d a, b;
            double[] h;
            if (TT_HoiKhung(ed, "Góc cửa sổ quanh các mặt bằng" + (coCu ? " <Enter = cửa sổ lần trước>" : "") + ": ", out a, out b)) h = new double[] { a.X, a.Y, b.X, b.Y };
            else if (coCu) h = ttHkCua;
            else throw new System.Exception("chưa có cửa sổ: chạy lại lệnh, bấm hai góc quanh các mặt bằng cần hút khói");
            string kq = TT_HkTuDong(doc, new Extents2d(h[0], h[1], h[2], h[3]), null);
            if (!TT_MoUi(Hk.MA)) TT_In(ed, "HK_TUDONG", kq);
        }

        /// Cả lượt tự động, không hỏi gì. cua: WCS, đơn vị bản vẽ. ghiDe: mã ô ⇒ trị (chữ như gõ vào ô; hộp chọn nhận cả số thứ tự từ 0), thắng số máy đọc, máy ước. Trả JSON của TongHopHk cộng "luu_y".
        static string TT_HkTuDong(Document doc, Extents2d cua, Dictionary<string, string> ghiDe)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_HkTin = "";                                              // gói spec không qua TT_HkBoc
            TT_CanModel(ed);
            KiemDonVi(doc);
            double m = HeSoMet(db);
            double[] h = { cua.MinPoint.X, cua.MinPoint.Y, cua.MaxPoint.X, cua.MaxPoint.Y }, g = { h[0] * m, h[1] * m }; // g: gốc cục bộ chung của mọi hệ
            if ((h[2] - h[0]) * m < 1 || (h[3] - h[1]) * m < 1) throw new System.Exception("cửa sổ quét nhỏ hơn 1 m: bấm hai góc quanh cả mặt bằng");
            ghiDe = ghiDe ?? new Dictionary<string, string>();
            TT_HkSoatGhiDe(ghiDe);
            ghiDe = ghiDe.Where(p => p.Value.Trim() != "").ToDictionary(p => p.Key, p => p.Value); // trị rỗng: để mặc định

            // Cả lượt một giao dịch: Esc, hết giờ, lỗi không lường trước thì bản vẽ và phiên cùng về như trước lượt
            Action traLai = TT_HkChup(doc);
            try
            {
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    string kq = TT_HkCaLuot(doc, h, g, ghiDe, m);
                    tr.Commit();
                    return kq;
                }
            }
            catch (System.Exception ex)
            {
                traLai(); TT_HkTin = "";                                // số của bản vẽ kia cũng được trả lại
                if (ex.Message.Contains("bản vẽ không đổi")) throw;
                throw new System.Exception(ex.Message.TrimEnd('.') + ": đã bỏ cả lượt, bản vẽ không đổi", ex);
            }
        }

        /// Ảnh chụp phiên và mọi biến nhớ của lượt tự động; gọi hàm trả về là về như lúc chụp.
        static Action TT_HkChup(Document doc)
        {
            Action phien = PhienHutKhoi.Chup();
            List<ThamSo> ct = TT_HkCongTrinh(), giu = PhienHutKhoi.ChepO(ct, ThamSoHk.TaoCongTrinh());
            List<VungTd> vung = TT_HkVungTd; List<TomTatHe> he = TT_HkHeTd; double[] cua = ttHkCua; string dau = ttHkDauTd;
            TT_GoHk go = ttHkGo; Dictionary<string, string> ctCu = ttHkCtCu; HashSet<string> dat = ttHkDat, boHe = new HashSet<string>(ttHkBoHe); object ud = doc.UserData[TT_DAU_HK];
            Action a = TT_HkChup(ttHkTenHo), b = TT_HkChup(ttHkLuuY), c = TT_HkChup(ttHkQuatMay), d = TT_HkChup(ttHkChoBang), e = TT_HkChup(ttHkGiu), f = TT_HkChup(ttHkCauTuyen);
            return delegate
            {
                phien(); a(); b(); c(); d(); e(); f();
                PhienHutKhoi.ChepO(giu, ct);
                TT_HkVungTd = vung; TT_HkHeTd = he; ttHkCua = cua; ttHkDauTd = dau; ttHkGo = go; ttHkCtCu = ctCu; ttHkDat = dat;
                ttHkBoHe.Clear(); ttHkBoHe.UnionWith(boHe); doc.UserData[TT_DAU_HK] = ud;
            };
        }
        static Action TT_HkChup<T>(Dictionary<string, T> d)
        {
            Dictionary<string, T> cu = new Dictionary<string, T>(d);
            return delegate { d.Clear(); foreach (KeyValuePair<string, T> p in cu) d[p.Key] = p.Value; };
        }

        static string TT_HkCaLuot(Document doc, double[] h, double[] g, Dictionary<string, string> ghiDe, double m)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            PhienHutKhoi.LuuY.Clear();
            bool cung = ttHkDauTd != "" && TT_HkCungBanVe(doc) && ttHkDauTd == PhienHutKhoi.DauBanVe;
            bool trum = cung && h[0] <= ttHkCua[0] + 1 / m && h[1] <= ttHkCua[1] + 1 / m && h[2] >= ttHkCua[2] - 1 / m && h[3] >= ttHkCua[3] - 1 / m; // quét lại đủ chỗ của lượt trước
            TT_HkNhanBanVe(doc);
            List<string> chung = new List<string>();
            if (!cung && ttHkDauTd != "") TT_HkBoCongTrinhCu(chung);    // bản vẽ khác là công trình khác
            if (PhienHutKhoi.Vung.Count > 0) TT_HkCat();                // hệ đang mở, số vừa gõ
            TT_GoHk go = ttHkGo = cung ? TT_HkNhoSo(m) : new TT_GoHk();
            List<string> heCu = trum ? TT_HkHeTd.ConvertAll(x => x.Ten) : new List<string>();
            List<ThamSo> ct = PhienHutKhoi.ChepO(TT_HkCongTrinh(), ThamSoHk.TaoCongTrinh()); // "dat" chỉ có hiệu lực trong lượt này
            TT_HkApGhiDe(ct, ghiDe);
            TT_HkThietBiCo(db, h, ct, chung);

            // 1. vùng của từng tầng
            List<VungTd> vung = new List<VungTd>();
            List<TomTatHe> he = new List<TomTatHe>();
            Dictionary<int, string> tenTang = new Dictionary<int, string>();
            TT_NenHk nen = new TT_NenHk();
            int han = hanChot;                                          // spec có hạn chung của cả gói; lệnh gõ tay đặt hạn cho từng tầng
            List<TT_TangHk> khung = TT_HkTachTang(db, h, m); HashSet<int> hong = new HashSet<int>();
            foreach (TT_TangHk t in khung)
            {
                try
                {
                    if (han == 0) hanChot = (Environment.TickCount + HAN_SPEC_S * 1000) | 1;
                    List<VungTd> v = TT_HkVungTang(doc, t, g, ct, m, nen, chung);
                    foreach (VungTd x in v) x.Tang = t.So;
                    vung.AddRange(v);
                    if (t.Ten != "") tenTang[t.So] = t.Ten;
                }
                catch (System.Exception ex)
                {
                    if (TT_HkPhaiDung(ex, han)) throw;
                    hong.Add(t.So);                                     // hệ cũ của tầng này để nguyên
                    he.Add(TT_HkHong(t.Ten == "" ? "Cửa sổ quét" : "Tầng " + t.Ten, 0, "KHÔNG RA VÙNG", ex.Message.StartsWith("gói spec chạy quá", StringComparison.Ordinal)
                        ? "Nhận vùng quá " + HAN_SPEC_S + " giây nên bỏ qua mặt bằng này: quét riêng nó, hoặc vẽ ranh phòng bằng polyline kín trên layer " + LAYER_VUNG + " rồi chạy lại." : ex.Message));
                }
                finally { hanChot = han; }
            }
            if (vung.Count > 0 && tenTang.Count == 0)
            {
                TT_HkChiaCum(vung, chung);
                khung = vung.GroupBy(v => v.Tang).Select(k => new TT_TangHk { So = k.Key, H = new double[] { (k.Min(v => v.V.Bien.Min(p => p[0])) + g[0]) / m, (k.Min(v => v.V.Bien.Min(p => p[1])) + g[1]) / m, (k.Max(v => v.V.Bien.Max(p => p[0])) + g[0]) / m, (k.Max(v => v.V.Bien.Max(p => p[1])) + g[1]) / m } }).ToList();
            }

            // 2. số đã gõ, luật, tách hệ
            foreach (VungTd v in vung)
            {
                go.TraVung(v.V, g); TT_HkApGhiDe(v.V.Ts, ghiDe);
                if (Hk.Tim(v.V.Ts, "HK_VTEN").Nguon == NguonSo.Nhap && Hk.Chu(v.V.Ts, "HK_VTEN") != "") v.Ten = Hk.Chu(v.V.Ts, "HK_VTEN"); // tên người dùng gõ thắng chữ trên bản vẽ, xếp loại theo nó
            }
            List<HeTd> ds = new List<HeTd>(); List<VungTd> chia = new List<VungTd>(); int soTang = 1;
            if (vung.Count > 0)
            {
                PhanLoaiHk.Xet(vung, ct);
                foreach (VungTd v in vung.Where(x => x.Loai >= Hk.LOAI_HANH_LANG && TT_HK_KHONG_TEN.IsMatch(x.Ten))) // sau Xet: câu "hình giống hành lang" vẫn còn
                {
                    v.Ten = "Hành lang " + v.Ten.Substring(5);
                    ThamSo o = Hk.Tim(v.V.Ts, "HK_VTEN");
                    o.GiaTriMacDinh = v.Ten;
                    if (o.Nguon != NguonSo.Nhap) o.GiaTri = v.Ten;
                }
                int soKhoi = 0, tangKhoi = int.MinValue; Dictionary<string, List<MiengHk>> tay = null;
                foreach (VungTd v in vung.OrderBy(x => x.Tang))
                {
                    if (v.Tang != tangKhoi) { soKhoi = 0; tangKhoi = v.Tang; }
                    bool theoCot = false;
                    List<VungTd> phan = v.Bat ? VungKhoiHk.Chia(v, nen.Cot, ref soKhoi, out theoCot) : new List<VungTd> { v };
                    chia.AddRange(phan);
                    string heTay = phan.Count < 2 ? "" : TT_HkTayNhieuVung(db, phan, ref tay, g, m);
                    if (heTay != "")
                    {
                        chia.RemoveRange(chia.Count - phan.Count, phan.Count); chia.Add(v); soKhoi -= phan.Count;
                        chung.Add(v.Ten + " " + SoVn.Viet(v.V.A, 0) + " m², quá 3.000 m² phải chia vùng khói (QCVN 06, D.7), nhưng hệ " + heTay + " trên bản vẽ đã sửa tay và có miệng ở nhiều vùng khói: lượt này không chia, giữ hệ đó tính cho cả phòng. Muốn máy chia thì xoá hệ đó rồi chạy lại.");
                        continue;
                    }
                    if (phan.Count < 2) continue;
                    foreach (VungTd p in phan) { go.TraVung(p.V, g); TT_HkApGhiDe(p.V.Ts, ghiDe.Where(x => x.Key != "HK_VN").ToDictionary(x => x.Key, x => x.Value)); } // số miệng gõ cho cả phòng đã chia cho các vùng khói
                    chung.Add(v.Ten + " " + SoVn.Viet(v.V.A, 0) + " m², quá 3.000 m²: chia " + phan.Count + " vùng khói " + (theoCot ? "theo lưới cột" : "đều nhau, vì không có lưới cột hợp chỗ") + ", mỗi vùng khói một hệ (QCVN 06, D.7, D.4 b). Đây là giải pháp giả định: phải có cơ sở tính toán và mọi hệ của phòng này phải chạy đồng thời; muốn chỉ chạy hệ ở vùng có cháy thì phải làm màn ngăn khói ở ranh.");
                    List<VungTd> roi = phan.FindAll(p => VungKhoiHk.Roi(p.V.Bien));
                    if (roi.Count > 0) chung.Add(string.Join(", ", roi.Select(p => p.Ten)) + " gồm hai mảng rời nhau vì phòng lõm bị cắt ngang hai cánh: kỹ sư tự chia lại, vẽ ranh từng vùng trên layer " + LAYER_VUNG + " rồi chạy lại.");
                }
                ds = TachHeHk.Tach(chia, tenTang);
                soTang = PhanLoaiHk.SoTang(vung, ct);
                if (Hk.Tam(ct, "HK_TANG")) chung.Add("Số tầng nhà máy lấy " + soTang + ": khác thì gõ lại ở ô Số tầng.");
            }
            if (hong.Count == 0) chung.AddRange(go.Roi(h, m));
            foreach (VungTd v in vung) if (v.Hut == VungTd.CO && !v.Bat && Hk.Chon(v.V.Ts, "HK_VHUT") != 2) chung.Add(v.Ten + ": " + v.LyDo + " " + v.XemLai);

            // 3. nhận hệ cũ theo chỗ, rồi từng hệ một giao dịch con
            List<string> thua = TT_HkNhanHeCu(db, ds, khung, hong, h, g, go, chung, m);
            List<ObjectId> bang = new List<ObjectId>();                 // bảng lần đầu vẽ: xếp một hàng dưới cửa sổ, cuối lượt dời ra chỗ trống
            foreach (HeTd t in ds)
            {
                try { if (t.Ten == ttHkThuDung) throw new System.Exception("đã dừng bằng Esc, bản vẽ không đổi"); he.Add(TT_HkMotHe(doc, t, h, g, ct, soTang, nen, ghiDe, go, bang, chung, m)); }
                catch (System.Exception ex)
                {
                    if (TT_HkPhaiDung(ex, han)) throw;
                    if (PhienHutKhoi.HeVung == t.Ten) { PhienHutKhoi.Tho = null; ttHkLuuY.Remove(PhienHutKhoi.DauBanVe + "|" + t.Ten); PhienHutKhoi.LuuHe(); } // mở lại được để tự đặt quạt, tự vẽ tuyến
                    he.Add(TT_HkHong(t.Ten, t.Vung.Count, TT_HK_CHUA_LAM, ex.Message));
                }
            }
            foreach (string s in thua)
                if (he.Exists(x => x.KetLuan == TT_HK_CHUA_LAM)) chung.Add("Hệ cũ " + s + " lượt này không dùng nữa nhưng máy để nguyên, vì có hệ chưa làm được: xử lý hệ đó rồi chạy lại.");
                else if (!ttHkQuatMay.ContainsKey(PhienHutKhoi.DauBanVe + "|" + s) && !(cung && TT_HkHeTd.Exists(x => x.Ten == s)))
                    chung.Add("Hệ " + s + " có sẵn trên bản vẽ mà lượt này không dùng (phòng của nó không phải hút, hoặc nay thuộc hệ khác): không phải hệ máy vẽ từ lúc mở AutoCAD nên để nguyên, không cần thì tự xoá.");
                else TT_HkBoHe(db, s, go, chung, m);
            foreach (string s in heCu) if (!he.Exists(x => x.Ten == s) && TT_HkTim(db, s).Count == 0) ttHkBoHe.Add(PhienHutKhoi.DauBanVe + "|" + s); // hệ chưa làm được lần nào, hoặc người dùng đã xoá hết hình
            foreach (TomTatHe t in he) ttHkBoHe.Remove(PhienHutKhoi.DauBanVe + "|" + t.Ten);
            if (ds.Count > 0) chung.Add("Chưa có bù khí: đã hút khói thì phải thiết kế cấp không khí vào (QCVN 06, D.14.5), mặt bằng này chưa vẽ.");
            PhienHutKhoi.Goc = g;                                       // không hệ nào thì phiên còn gốc của cửa sổ trước, hoặc chưa có gốc
            TT_HkVeMien(db, vung, chia, hong.Count > 0, h, chung, m);
            TT_HkVeTong(db, he, h, bang, chung, m);
            TT_HkDoiBang(db, bang, h, m);

            List<string> dsGo = TT_HkXongDat(he, vung, ct, ghiDe);
            TT_HkVungTd = vung; TT_HkHeTd = he; ttHkCua = h; ttHkDauTd = PhienHutKhoi.DauBanVe;
            PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.HeVung = ""; PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh();
            PhienHutKhoi.LuuY.Clear();
            TomTatHe dau = he.Find(x => !double.IsNaN(x.Q)) ?? he.Find(x => TT_HkDsHe().Contains(x.Ten));
            if (dau != null) TT_HkMoHe(dau.Ten);
            PhienHutKhoi.LuuY.InsertRange(0, chung.Concat(he.Where(x => double.IsNaN(x.Q)).Select(x => x.Ten + ": " + x.KetLuan + ". " + x.CanhBao[0])).Except(PhienHutKhoi.LuuY).ToList());
            foreach (string s in chung) ed.WriteMessage("\n[TKPCCC] " + s);
            foreach (TomTatHe t in he) ed.WriteMessage("\n[TKPCCC] " + t.Ten + ": " + t.KetLuan + (double.IsNaN(t.Q) && t.CanhBao.Count > 0 ? ": " + t.CanhBao[0] : ""));
            JavaScriptSerializer js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;
            Dictionary<string, object> kq = (Dictionary<string, object>)js.DeserializeObject(TongHopHk.Json(he, vung));
            kq["luu_y"] = chung; kq["go"] = dsGo;
            return js.Serialize(kq);
        }

        /// Thao tác "hut_khoi": như lệnh PCCC_TT_HK_TUDONG. "cua_so" [x1,y1,x2,y2]; "dat" {mã ô: trị}.
        static void OpHutKhoi(GoiSpec g, Dictionary<string, object> o)
        {
            IList c = DS(Lay(o, "cua_so"), "cua_so");
            if (c.Count < 4) throw new System.Exception("\"cua_so\" phải là [x1,y1,x2,y2]");
            double x1 = D(c[0]) + g.Gx, y1 = D(c[1]) + g.Gy, x2 = D(c[2]) + g.Gx, y2 = D(c[3]) + g.Gy;
            Dictionary<string, object> dat = Lay(o, "dat") as Dictionary<string, object> ?? new Dictionary<string, object>();
            if (!TT_HkCungBanVe(g.Doc) && (PhienHutKhoi.CoSoGo() || TT_HkVungTd.Exists(v => TT_GoHk.Go(v.V.Ts).Count > 0) || TT_GoHk.Go(TT_HkCongTrinh()).Count > 0))
                throw new System.Exception("trang Hút khói đang giữ số người dùng gõ của bản vẽ khác (" + Path.GetFileName(PhienHutKhoi.BanVe) + "), chạy ở đây là mất: báo người dùng tự chạy PCCC_TT_HK_TUDONG ở bản vẽ này, hoặc làm tiếp trên bản vẽ kia");
            string kq = TT_HkTuDong(g.Doc, new Extents2d(Math.Min(x1, x2), Math.Min(y1, y2), Math.Max(x1, x2), Math.Max(y1, y2)),
                dat.ToDictionary(p => p.Key, p => Convert.ToString(p.Value, new CultureInfo("vi-VN")))); // ô đọc số kiểu Việt Nam: 3.6 trong JSON ⇒ "3,6"
            g.KqDoc.Add(new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(kq));
        }

        /// Esc, hoặc gói spec hết giờ: dừng cả lượt. Lỗi khác chỉ bỏ tầng đó, hệ đó.
        static bool TT_HkPhaiDung(System.Exception ex, int han) { return ex.Message.StartsWith("đã dừng bằng Esc", StringComparison.Ordinal) || (han != 0 && Environment.TickCount - han > 0); }

        static TomTatHe TT_HkHong(string ten, int soVung, string ketLuan, string lyDo)
        {
            TomTatHe t = new TomTatHe { Ten = ten, SoVung = soVung, KetLuan = ketLuan };
            t.CanhBao.Add(PhienHutKhoi.Cau(lyDo));
            return t;
        }

        // ---------- ô gõ đè, số đã gõ ----------

        /// false = hộp chọn không có mục đó.
        static bool TT_HkDatO(ThamSo t, string gt, NguonSo nguon)
        {
            if (t.LuaChon != null)
            {
                int i = Array.FindIndex(t.LuaChon, s => string.Equals(s, gt.Trim(), StringComparison.OrdinalIgnoreCase)), k;
                if (i < 0 && int.TryParse(gt, out k) && k >= 0 && k < t.LuaChon.Length) i = k;
                if (i < 0) return false;
                gt = t.LuaChon[i];
            }
            t.GiaTri = gt; t.Nguon = nguon;
            return true;
        }

        /// Sai mã, sai trị thì dừng trước khi đụng bản vẽ. Trị rỗng: chỉ kiểm mã.
        static void TT_HkSoatGhiDe(Dictionary<string, string> ghiDe)
        {
            List<ThamSo> o = ThamSoHk.TaoCongTrinh();
            o.AddRange(ThamSoHk.TaoMacDinh()); o.AddRange(ThamSoHk.TaoVung("", 1));
            foreach (KeyValuePair<string, string> p in ghiDe)
            {
                ThamSo t = Hk.Tim(o, p.Key);
                if (t == null || t.ChiDoc || t.Ma == "HK_TEN" || t.Ma == "HK_VTEN") throw new System.Exception("không có ô \"" + p.Key + "\" để gõ đè");
                if (p.Value.Trim() == "") continue;
                if (!TT_HkDatO(t, p.Value, NguonSo.Nhap)) throw new System.Exception(p.Key + " không có mục \"" + p.Value + "\", chọn một trong: " + string.Join("; ", t.LuaChon));
                if (t.NgoaiMien().Length > 0) throw new System.Exception(p.Key + ": " + t.NgoaiMien());
            }
        }

        static void TT_HkApGhiDe(List<ThamSo> ts, Dictionary<string, string> ghiDe)
        {
            string s;
            foreach (ThamSo t in ts) if (ghiDe.TryGetValue(t.Ma, out s)) TT_HkDatO(t, s, NguonSo.Nhap);
        }

        /// Sang bản vẽ khác: ô công trình không đổi từ lượt trước là số của bản vẽ kia, bỏ; ô vừa gõ thì giữ.
        static void TT_HkBoCongTrinhCu(List<string> luuY)
        {
            List<string> bo = new List<string>(); string cu;
            foreach (ThamSo t in TT_HkCongTrinh())
                if (t.Nguon == NguonSo.Nhap && ttHkCtCu.TryGetValue(t.Ma, out cu) && cu == t.GiaTri)
                {
                    bo.Add(t.Ten + " = " + t.GiaTri);
                    t.GiaTri = t.GiaTriMacDinh; t.Nguon = t.NguonTrong;
                }
            if (bo.Count > 0) luuY.Add("Bản vẽ khác, đã bỏ số công trình gõ cho bản vẽ trước: " + string.Join("; ", bo) + ". Vẫn đúng thì gõ lại.");
        }

        /// Cuối lượt: trả câu "ô = trị" của mọi ô đang khác mặc định vì người dùng gõ hoặc "dat"; ô "dat" thôi là số người dùng gõ; số máy đọc về lại lưới Công trình.
        static List<string> TT_HkXongDat(List<TomTatHe> he, List<VungTd> vung, List<ThamSo> ct, Dictionary<string, string> ghiDe)
        {
            List<string> kq = ghiDe.Select(p => p.Key + " = " + p.Value + " (dat)").ToList();
            Action<string, List<ThamSo>> xet = delegate(string cho, List<ThamSo> ts)
            {
                foreach (ThamSo t in TT_GoHk.Go(ts))
                    if (ghiDe.ContainsKey(t.Ma)) t.Nguon = NguonSo.MacDinh;
                    else if (t.GiaTri != t.GiaTriMacDinh) kq.Add(cho + t.Ma + " = " + t.GiaTri);
            };
            foreach (ThamSo t in TT_HkCongTrinh())
                if (!ghiDe.ContainsKey(t.Ma)) { ThamSo c = Hk.Tim(ct, t.Ma); t.GiaTri = c.GiaTri; t.Nguon = c.Nguon; }
            xet("", ct);
            foreach (VungTd v in vung) xet(v.Ten + ": ", v.V.Ts);
            foreach (TomTatHe t in he)
            {
                if (!PhienHutKhoi.MoHe(t.Ten)) continue;
                xet(t.Ten + ": ", PhienHutKhoi.Ts);
                foreach (VungHk v in PhienHutKhoi.Vung) foreach (ThamSo o in TT_GoHk.Go(v.Ts)) if (ghiDe.ContainsKey(o.Ma)) o.Nguon = NguonSo.MacDinh;
                PhienHutKhoi.LuuHe();
            }
            ttHkDat = new HashSet<string>(ghiDe.Keys);
            ttHkCtCu = TT_GoHk.Go(TT_HkCongTrinh()).ToDictionary(t => t.Ma, t => t.GiaTri);
            return kq;
        }

        /// Số người dùng đã gõ trên bản vẽ này, để lượt sau không mất: của hệ theo tên hệ, của vùng theo chỗ.
        class TT_GoHk
        {
            public Dictionary<string, List<ThamSo>> He = new Dictionary<string, List<ThamSo>>();
            public List<KeyValuePair<double[], List<ThamSo>>> Vung = new List<KeyValuePair<double[], List<ThamSo>>>(); // {x, y, A}, m WCS

            /// vhut: chỉ ô Hút khói vùng này (lưới vùng của trang), không thì mọi ô còn lại.
            public void NhoVung(VungHk v, double[] g, bool vhut, bool bamTay = false)
            {
                double[] khoa = Tam(v, g).Concat(new double[] { vhut ? 1 : 0 }).ToArray();
                Vung.Add(new KeyValuePair<double[], List<ThamSo>>(khoa, Go(v.Ts).FindAll(t => (t.Ma == "HK_VHUT") == vhut)));
                if (bamTay) nhan.Add(khoa);
            }
            /// Thêm số nhớ từ các lượt trước: hệ, vùng mà phiên đang giữ thì phiên thắng, chỉ lấy lại ô bị "dat" của lượt trước đè.
            public void Gop(TT_GoHk cu)
            {
                List<ThamSo> nay;
                foreach (KeyValuePair<string, List<ThamSo>> p in cu.He)
                    if (!He.TryGetValue(p.Key, out nay)) He[p.Key] = p.Value; else nay.AddRange(p.Value.FindAll(t => ttHkDat.Contains(t.Ma) && Hk.Tim(nay, t.Ma) == null));
                Vung = cu.Vung.Select(p => new KeyValuePair<double[], List<ThamSo>>(p.Key, p.Value.FindAll(t => ttHkDat.Contains(t.Ma) || !Vung.Exists(q => q.Key[3] == p.Key[3] && Trung(q.Key, p.Key)))))
                    .Where(p => p.Value.Count > 0).Concat(Vung).ToList(); // TraVung: mục sau thắng
            }
            /// Cùng chỗ, diện tích lệch dưới 5 % (như PhienHutKhoi.DatVung) là vẫn vùng đó.
            static bool Trung(double[] p, double[] a) { return Math.Abs(p[2] - a[2]) <= 0.05 * a[2] && Math.Max(Math.Abs(p[0] - a[0]), Math.Abs(p[1] - a[1])) <= 0.05 * Math.Sqrt(a[2]); }
            public void TraVung(VungHk v, double[] g)
            {
                double[] a = Tam(v, g);
                foreach (KeyValuePair<double[], List<ThamSo>> p in Vung) if (Trung(p.Key, a)) { Tra(v.Ts, p.Value); nhan.Add(p.Key); }
            }
            readonly HashSet<double[]> nhan = new HashSet<double[]>();  // mục của Vung không cần báo nữa: đã có vùng nhận, hoặc là vùng của hệ bấm tay
            /// Số gõ cho vùng trong cửa sổ h mà không vùng nào nhận (ranh kéo lệch trên 5 %, vùng bị chia, bị gộp): kể ra một lần rồi quên.
            public List<string> Roi(double[] h, double m)
            {
                List<KeyValuePair<double[], List<ThamSo>>> mat = Vung.FindAll(p => p.Value.Count > 0 && !nhan.Contains(p.Key) && TT_HkTrong(h, new Point2d(p.Key[0] / m, p.Key[1] / m)));
                Vung.RemoveAll(p => mat.Exists(q => q.Key == p.Key));
                return mat.ConvertAll(p => "Vùng " + SoVn.VietGon(p.Key[2], 2) + " m² ở " + ToaDoGon(new Point2d(p.Key[0] / m, p.Key[1] / m)) + " đã đổi ranh, số gõ cho nó không còn dùng: " + TT_HkKeGo(p.Value) + ". Vẫn đúng thì gõ lại.");
            }
            static double[] Tam(VungHk v, double[] g) { return new double[] { g[0] + (v.Bien.Min(p => p[0]) + v.Bien.Max(p => p[0])) / 2, g[1] + (v.Bien.Min(p => p[1]) + v.Bien.Max(p => p[1])) / 2, v.A }; }
            public static List<ThamSo> Go(List<ThamSo> ts) { return ts.FindAll(t => t.Nguon == NguonSo.Nhap && t.Ma != "HK_TEN"); }
            public static void Tra(List<ThamSo> ts, List<ThamSo> go) { foreach (ThamSo t in go) { ThamSo n = Hk.Tim(ts, t.Ma); n.GiaTri = t.GiaTri; n.Nguon = NguonSo.Nhap; } }
        }

        static string TT_HkKeGo(List<ThamSo> go) { return string.Join("; ", go.Select(t => t.Ten + " = " + t.GiaTri)); }

        /// Số nhớ từ các lượt trước cộng số vừa gõ ở trang.
        static TT_GoHk TT_HkNhoSo(double m)
        {
            TT_GoHk go = new TT_GoHk();
            foreach (string ten in TT_HkDsHe())
            {
                PhienHutKhoi.MoHe(ten);
                go.He[ten] = TT_GoHk.Go(PhienHutKhoi.Ts);
                foreach (VungHk v in PhienHutKhoi.Vung) go.NhoVung(v, PhienHutKhoi.Goc, false, !HeCuHk.LaMay(ten));
            }
            foreach (VungTd v in TT_HkVungTd) go.NhoVung(v.V, new double[] { ttHkCua[0] * m, ttHkCua[1] * m }, true); // ô Hút khói vùng này chỉ sửa ở lưới vùng của trang
            go.Gop(ttHkGo);
            return go;
        }

        static readonly List<Point2d> ttHkPhun = new List<Point2d>(), ttHkKhoi = new List<Point2d>(); // đầu phun, đầu báo khói trong cửa sổ của lượt đang chạy

        /// Đọc chỗ đặt đầu phun, đầu báo khói trên bản vẽ: TT_HkVungTang gán cho từng vùng. Nhắc luôn ô Loại nhà chưa chọn.
        static void TT_HkThietBiCo(Database db, double[] h, List<ThamSo> ct, List<string> luuY)
        {
            ttHkPhun.Clear(); ttHkKhoi.Clear();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (br == null || br is Table || !TT_HkTrong(h, new Point2d(br.Position.X, br.Position.Y))) continue;
                    List<string> ten = new List<string> { TenBlock(br, tr) };
                    foreach (ObjectId a in br.AttributeCollection)
                    {
                        AttributeReference t = tr.GetObject(a, OpenMode.ForRead) as AttributeReference;
                        if (t != null && t.Tag.ToUpperInvariant() == TAG_MA) ten.Add(t.TextString.Trim());
                    }
                    List<string> k = ten.ConvertAll(s => ChuVn.BoDau(s).ToUpperInvariant());
                    if (k.Exists(TT_HK_DAU_PHUN.IsMatch)) ttHkPhun.Add(new Point2d(br.Position.X, br.Position.Y));
                    if (k.Exists(TT_HK_BAO_KHOI.IsMatch)) ttHkKhoi.Add(new Point2d(br.Position.X, br.Position.Y));
                }
                tr.Commit();
            }
            if (ttHkPhun.Count > 0 && Hk.Chon(ct, "HK_CCTD") == 0) luuY.Add("Bản vẽ có đầu phun: máy chỉ tính là có chữa cháy tự động ở vùng có đầu phun nằm trong. Cả nhà đều có thì chọn Nước, bọt ở ô Chữa cháy tự động.");
            if (ttHkKhoi.Count > 0 && Hk.Chon(ct, "HK_BCK") == 0) luuY.Add("Bản vẽ có đầu báo khói: máy chỉ tính cho tầng có đầu báo nằm trong vùng. Tầng khác cũng có thì chọn Có ở ô Tầng có đầu báo cháy khói.");
            if (Hk.Tam(ct, "HK_NHA")) luuY.Add("Loại nhà máy lấy mặc định là " + Hk.Chu(ct, "HK_NHA") + ": nhà ở, trường học, văn phòng, nhà sản xuất, kho thì chọn lại ở ô Loại nhà rồi chạy lại.");
        }

        static bool TT_HkTrong(double[] h, Point2d p) { return p.X >= h[0] && p.X <= h[2] && p.Y >= h[1] && p.Y <= h[3]; }

        // ---------- tầng ----------

        /// Cuoi, SoTang: mặt bằng dùng cho nhiều tầng ("TẦNG 3-15": So 3, Cuoi 15, SoTang 13). KhongSo: tên mặt bằng không có số tầng.
        class TT_TangHk { public string Ten = "", Chu = ""; public int So = 1, Cuoi, SoTang = 1; public bool KhongSo; public double[] H; }

        static readonly Regex TT_HK_TANG_KHONG_SO = new Regex(@"^(?:[0-9]+ )?(?:MAT BANG|MB) (.*?)\b(TANG (?!DUOI|NAY|CUONG|AP(?! MAI)|TREN(?! CUNG))[A-Z].*|(?:SAN THUONG|LUNG|DIEN HINH)\b.*)$");

        static readonly Regex TT_HK_MAT_BANG = new Regex(@"\b(MAT BANG|MB)\b");
        /// Chữ gõ font VNI, TCVN3 mà đổi sang Unicode thì ra "MẶT BẰNG" ⇒ trả chữ đã đổi; còn lại giữ nguyên.
        static string TT_HkChuTen(string s)
        {
            return new string[] { s, ChuVn.VeUnicode(s, "VNI-Times"), ChuVn.VeUnicode(s, ".VnTime") }.FirstOrDefault(x => TT_HK_MAT_BANG.IsMatch(ChuVn.BoDau(x).ToUpperInvariant())) ?? s;
        }

        /// Tên mặt bằng của một tầng mà không đọc ra số ("TẦNG ĐIỂN HÌNH", "TẦNG KỸ THUẬT", "SÂN THƯỢNG"): So = NaN, Chu = phần nói tầng nào; ghi "ĐIỂN HÌNH 3-15" thì đọc được số.
        static List<TenMatBang> TT_HkTenKhongSo(Database db)
        {
            List<TenMatBang> kq = new List<TenMatBang>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    DBText dt = e as DBText; MText mt = e as MText; BlockReference br = e as BlockReference;
                    List<string> chu = new List<string>();
                    if (dt != null) chu.Add(dt.TextString);
                    else if (mt != null) { chu.Add(Regex.Replace(mt.Text, @"\s+", " ")); chu.AddRange(mt.Text.Split('\r', '\n')); }
                    else if (br != null && !(br is Table)) foreach (ObjectId a in br.AttributeCollection) { AttributeReference r = tr.GetObject(a, OpenMode.ForRead) as AttributeReference; if (r != null) chu.Add(r.TextString); }
                    chu = chu.ConvertAll(s => TT_HkChuTen(s));
                    if (chu.Count == 0 || chu.Exists(s => !double.IsNaN(SoTang(s)))) continue;
                    foreach (string s in chu)
                    {
                        Match k = TT_HK_TANG_KHONG_SO.Match(Regex.Replace(BoDau(Regex.Replace(s, "%%[uUoO]", "")).ToUpperInvariant(), "[^A-Z0-9]+", " ").Trim());
                        if (s.Length > 80 || !k.Success) continue;
                        Extents3d x;
                        try { x = e.GeometricExtents; } catch (System.Exception) { break; }
                        int dau, cuoi;
                        kq.Add(new TenMatBang { P = new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2), So = TachHeHk.DayTang(s, out dau, out cuoi) > 0 ? dau : double.NaN,
                            Chu = s.Trim(), Loai = ("MAT BANG " + k.Groups[1].Value).Trim(), Kieu = id.ObjectClass.DxfName });
                        break;
                    }
                }
                tr.Commit();
            }
            return kq;
        }

        /// Cắt cửa sổ thành từng mặt bằng theo tên mặt bằng có số tầng. Không có tên ⇒ một mảnh, tách sau khi có vùng (TT_HkChiaCum).
        static List<TT_TangHk> TT_HkTachTang(Database db, double[] h, double m)
        {
            List<List<TenMatBang>> bo = new List<List<TenMatBang>>();
            // Tờ ghi tên hai lần (dưới hình, ở khung tên), hoặc cửa sổ có cả mặt bằng khác loại: lấy bộ tên nhiều tầng nhất
            foreach (IGrouping<string, TenMatBang> k in TenCuaKhung(h, new List<double[]> { h }, DocTenMatBang(db, TT_HkChuTen), m).GroupBy(x => x.Kieu))
                if (k.GroupBy(x => x.So).Any(s => s.Count() > 1)) bo.AddRange(k.GroupBy(x => x.Loai).Select(l => l.ToList())); else bo.Add(k.ToList());
            if (bo.Count == 0) return new List<TT_TangHk> { new TT_TangHk { H = h } };
            List<TenMatBang> ds = bo.OrderByDescending(l => l.Select(x => x.So).Distinct().Count()).ThenBy(l => l[0].Kieu + l[0].Loai, StringComparer.Ordinal).First()
                .ToList();
            // Mặt bằng không có số tầng: tầng riêng, không nhập vào tầng có số. Cùng tên ghi nhiều chỗ thì lấy chỗ cùng kiểu, cùng loại với tên có số
            foreach (IGrouping<string, TenMatBang> k in TenCuaKhung(h, new List<double[]> { h }, TT_HkTenKhongSo(db), m).GroupBy(x => ChuVn.Slug(x.Chu.Substring(Math.Max(0, ChuVn.BoDau(x.Chu).ToUpperInvariant().IndexOf("TANG", StringComparison.Ordinal))))).ToList())
            {
                List<TenMatBang> l = k.ToList();
                if (l.Exists(x => x.Kieu == ds[0].Kieu)) l.RemoveAll(x => x.Kieu != ds[0].Kieu);
                if (l.Exists(x => x.Loai == ds[0].Loai)) l.RemoveAll(x => x.Loai != ds[0].Loai);
                ds.AddRange(l);
            }
            ds = ds.OrderBy(x => double.IsNaN(x.So)).ThenBy(x => x.So).ThenBy(x => x.P.X).ThenBy(x => x.P.Y).ToList();
            // Mặt bằng xếp chồng: ranh nằm sát tên chứ không ở giữa hai tên. Tên ở dưới hay trên hình: xem mép nào của cửa sổ gần tên hơn
            bool duoi = ds.Min(x => x.P.Y) - h[1] <= h[3] - ds.Max(x => x.P.Y);
            List<TT_TangHk> kq = new List<TT_TangHk>();
            HashSet<int> daDung = new HashSet<int>();
            foreach (TenMatBang a in ds)
            {
                double[] c = (double[])h.Clone();
                foreach (TenMatBang b in ds)
                {
                    Vector2d v = b.P - a.P;
                    if (b == a || v.Length * m < 1) continue;
                    if (Math.Abs(v.X) >= Math.Abs(v.Y))
                    {
                        double x = (a.P.X + b.P.X) / 2;
                        if (v.X > 0) c[2] = Math.Min(c[2], x); else c[0] = Math.Max(c[0], x);
                        continue;
                    }
                    double tren = Math.Max(a.P.Y, b.P.Y), thap = Math.Min(a.P.Y, b.P.Y), y = a.Kieu == "INSERT" ? (tren + thap) / 2 : duoi ? tren - 2 / m : thap + 2 / m;
                    if (v.Y > 0) c[3] = Math.Min(c[3], y); else c[1] = Math.Max(c[1], y);
                }
                // Số của SoTang: hầm âm, trệt 0.9, lửng 1.5, lầu n = n.9, mái từ 1000; không có số: số thấp nhất còn trống, ống đứng ước dài hơn thật chứ không hụt
                bool mai = a.So >= 1000, khong = double.IsNaN(a.So);
                int so = khong ? 1 : a.So < 0 ? (int)a.So : mai ? kq.Select(x => Math.Max(x.So, x.Cuoi)).DefaultIfEmpty(0).Max(x => Math.Max(x, 0)) + 1 : (int)Math.Ceiling(a.So);
                while (!daDung.Add(so)) so += so < 0 ? -1 : 1;          // lửng, hai nhà cùng tầng: số kế tiếp
                if (khong)
                {
                    string tk = Regex.Replace(ChuVn.Slug(a.Chu).ToUpperInvariant(), "^.*?(TANG-|(?=SAN-THUONG|LUNG|DIEN-HINH))|-(TL|TI-LE|TY-LE)-.*$", "");
                    kq.Add(new TT_TangHk { Ten = tk.Length > 20 ? tk.Substring(0, 20).TrimEnd('-') : tk, So = so, KhongSo = true, Chu = a.Chu, H = c });
                    continue;
                }
                int dau = 0, cuoi = 0, soTang = a.So < 0 || mai || a.So == 0.9 || a.So == 1.5 ? 1 : TachHeHk.DayTang(a.Chu, out dau, out cuoi);
                string ten = a.So < 0 ? "HAM" + -a.So : mai ? "MAI" : a.So == 0.9 ? "TRET" : a.So == 1.5 ? "LUNG" : (a.So == Math.Floor(a.So) ? "T" : "L") + (int)a.So;
                kq.Add(new TT_TangHk { Ten = ten, So = so, Chu = a.Chu, Cuoi = soTang > 1 ? so + cuoi - dau : 0, SoTang = Math.Max(1, soTang), H = c });
            }
            return kq;
        }

        /// Không có tên mặt bằng: mỗi cụm vùng một tầng, đánh số trái sang phải rồi dưới lên.
        static void TT_HkChiaCum(List<VungTd> vung, List<string> luuY)
        {
            int[] cum = CumPhong(vung.ConvertAll(v => v.V.Bien.ConvertAll(p => new Point2d(p[0], p[1]))), TT_HK_CACH_CUM);
            Func<int, int, double> mep = (c, k) => Math.Round(Enumerable.Range(0, cum.Length).Where(i => cum[i] == c).Min(i => vung[i].V.Bien.Min(p => p[k])), 1);
            List<int> tt = cum.Distinct().OrderBy(c => mep(c, 0)).ThenBy(c => mep(c, 1)).ToList();
            for (int i = 0; i < cum.Length; i++) vung[i].Tang = tt.IndexOf(cum[i]) + 1;
            luuY.Add("Không đọc được tên mặt bằng: " + tt.Count + " cụm vùng, máy đánh số trái sang phải từ T1, đang coi là tầng nổi.");
        }

        // ---------- vùng của một tầng ----------

        /// Bộ nhận vùng của PCCC_RAI, chỉ vẽ vùng PCCC_VUNG trong h (WCS), mọi phòng, không hỏi. Trả tên phòng có trên bản vẽ mà không ra vùng.
        static string TT_HkNhanVung(Editor ed, Database db, double[] h, double m)
        {
            List<ObjectId> ds = new List<ObjectId>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e != null && GiaoHop(e, h)) ds.Add(id);
                }
                tr.Commit();
            }
            ObjectId[] ids = BoDauSoat(db, ds.ToArray());
            ids = ids.Except(VungTrongChon(db, ids)).ToArray();         // vùng của tầng bên thò sang: còn trong Ids thì bộ nhận vùng thôi không dựng
            TuyChonRai t = new TuyChonRai { Db = db, Ed = new GhiDong(s => ed.WriteMessage(s)), V = TimMa(DocDanhMuc(), "BC_KHOI"), M = m, K = 0.001 / m,
                CachMin = CachMinRai(null, m), Ids = ids, HopChon = h, ChiVung = true, Cach = CachVung() };
            t.HoiDiem = delegate(bool dau, out Point2d p) { p = Point2d.Origin; return dau ? TAT_CA : XONG; };
            t.HoiMatBao = cau => XONG;
            int[] demSo;
            DamThongSo(db, ids, 0, t.TimTay, t.IdDam, out demSo, null); // dầm có cỡ không phải tường
            t = RaiTheoCach(t);                                         // tự chọn cách thì kết quả nằm ở bản sao trả về
            return string.Join(", ", (t.TenKhongVung ?? new List<string>()).Select(x => x.Substring(0, x.LastIndexOf('@')))
                .Where(x => PhanLoaiHk.Nhom(x) != NhomHk.Khong && PhanLoaiHk.Nhom(x) != NhomHk.NgoaiD2).Distinct());
        }

        /// Chữ giống tên phòng cần xét D.2, trong khung h mà không nằm trong vùng nào.
        static List<string> TT_HkTenNgoai(NenKhoi nk, double[] h, List<List<Point2d>> vung)
        {
            List<string> kq = new List<string>();
            foreach (KeyValuePair<Point2d, string> c in nk.Chu)
            {
                string s = c.Value.Split('\r', '\n')[0].Trim(), kd = ChuVn.BoDau(s).ToUpperInvariant();
                NhomHk n = PhanLoaiHk.Nhom(s);
                if (!TT_HkTrong(h, c.Key) || s.Length > 40 || kd.StartsWith("TANG", StringComparison.Ordinal) || TT_HK_CHU_THICH.IsMatch(kd) || vung.Exists(v => TrongDaGiac(v, c.Key))) continue;
                if (n != NhomHk.Khong && n != NhomHk.NgoaiD2 && (n != NhomHk.ChuaRo || TT_HK_TEN_UU_TIEN.IsMatch(kd)) && !kq.Contains(s)) kq.Add(s);
            }
            return kq;
        }

        static readonly Regex TT_HK_KHONG_TEN = new Regex(@"^Vùng (\S+-)?\d+$"); // TT_HkTenPhong đặt khi vùng không có chữ, TT_HkVungTang thêm tên tầng
        /// Gợi ý chỗ đặt quạt của mọi tầng, m cục bộ: trục có chữ, hộp không chữ.
        class TT_NenHk { public List<double[]> Truc = new List<double[]>(), Hop = new List<double[]>(), Cot = new List<double[]>();
            public List<KeyValuePair<double[], string>> Dung = new List<KeyValuePair<double[], string>>(); // {x, y, rộng ống m} trục đứng đã có hệ của lượt này đặt ống, tên hệ
            public List<KeyValuePair<double[], List<double[]>>> OCua = new List<KeyValuePair<double[], List<double[]>>>(); // {x0, y0, x1, y1} cửa sổ của mặt bằng; {xa, ya, xb, yb, nx, ny} ô cửa, cửa sổ ở mặt ngoài nhà
            /// Tra theo chỗ nằm, không theo số tầng: hệ cũ giữ số tầng của nó, khác số máy vừa đánh.
            public List<double[]> OCuaCua(HeTd t)
            {
                double[] p = t.Vung[0].V.Bien[0];
                return OCua.OrderBy(o => Math.Max(0, Math.Max(o.Key[0] - p[0], p[0] - o.Key[2])) + Math.Max(0, Math.Max(o.Key[1] - p[1], p[1] - o.Key[3]))).Select(o => o.Value).FirstOrDefault() ?? new List<double[]>();
            } }

        static List<VungTd> TT_HkVungTang(Document doc, TT_TangHk t, double[] g, List<ThamSo> ct, double m, TT_NenHk nen, List<string> luuY)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            string o = t.Ten == "" ? "" : t.Ten + ": ", khoa = PhienHutKhoi.DauBanVe + "|" + string.Join(";", t.H.Select(x => SoVn.Inv(x * m, 1))), ho;
            Func<List<List<Point2d>>> docVung = () => VungCoSan(db).Where(d => d.Count > 2 && TT_HkTrong(t.H, DiemTrongMat(d))).ToList();
            List<List<Point2d>> co = docVung();
            bool san = co.Count > 0;
            if (!san)
            {
                ttHkTenHo[khoa] = TT_HkNhanVung(ed, db, t.H, m);
                co = docVung();
                if (co.Count == 0) throw new System.Exception("bộ nhận vùng không ra gian phòng nào: vẽ polyline kín quanh từng phòng trên layer " + LAYER_VUNG + " rồi chạy lại");
                luuY.Add(o + "máy tự nhận " + co.Count + " vùng, vẽ trên layer " + LAYER_VUNG + ": soát ranh vùng trước khi dùng kết quả, nhất là chỗ có vòng đánh số kèm lý do bên dưới (layer " + LAYER_SOAT + ", không in).");
            }
            else luuY.Add(o + "dùng " + co.Count + " vùng có sẵn trên layer " + LAYER_VUNG + ", máy không tự nhận thêm vùng.");
            if (ttHkTenHo.TryGetValue(khoa, out ho) && ho != "") luuY.Add(o + "có tên trên bản vẽ mà không nhận ra vùng: " + ho + ". Xem D.2 có đòi hút ở đó không; có thì vẽ polyline kín trên layer " + LAYER_VUNG + " rồi chạy lại.");
            List<VungTd> kq = new List<VungTd>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = DungNenKhoi(db, tr, false, t.H);
                List<string> ngoaiVung = san ? TT_HkTenNgoai(nk, t.H, co).Except((ho ?? "").Split(new string[] { ", " }, StringSplitOptions.None)).ToList() : new List<string>();
                if (ngoaiVung.Count > 0) luuY.Add(o + "phòng có tên mà nằm ngoài mọi vùng, máy chưa xét: " + string.Join(", ", ngoaiVung) + ". Cần xét thì vẽ polyline kín trên layer " + LAYER_VUNG + ", hoặc xoá hết vùng của tầng để máy nhận lại, rồi chạy lại.");
                List<TT_VungHk> ds = new List<TT_VungHk>();
                foreach (List<Point2d> d in co)
                {
                    KiemEsc();
                    TT_VungHk v = TT_HkVungMoi(d, m);
                    if (v.A < 0.01 || ds.Exists(c => TT_HkTrung(v, c))) continue;
                    ds.Add(v);
                }
                List<string> ngo, qua = new List<string>();
                int hl = TT_HkGopHanhLang(db, tr, ds, nk, ct, m, qua, out ngo);
                if (hl > 0) luuY.Add(o + "gộp các mảnh hành lang giáp nhau hoặc thông nhau qua ô mở không có cửa, bớt " + hl + " vùng" + (qua.Count == 0 ? "" : " (" + string.Join("; ", qua.Take(6)) + (qua.Count > 6 ? "..." : "") + ")") + ". Ở giữa có cửa hay màn ngăn khói thì kéo ranh một vùng lùi khỏi chỗ giáp, khỏi ô mở trên 10 mm rồi chạy lại.");
                if (ngo.Count > 0) luuY.Add(o + "hành lang cách hành lang khác hoặc khúc không tên một khe hẹp ở " + string.Join("; ", ngo.Take(5)) + ": máy không chắc khe để trống hay có cửa, đang tính hai vùng riêng. Khe để trống thì kéo ranh hai vùng chạm nhau rồi chạy lại.");
                ds = ds.OrderByDescending(v => v.A).ToList();           // vùng lớn trước: lỗ của lỗ không bị trừ hai lần
                List<string> chong = new List<string>();
                for (int i = 0; i < ds.Count; i++)
                    for (int j = i + 1; j < ds.Count; j++)
                    {
                        int qh = TT_HkQuanHe(ds[j], ds[i], 0.005 / m);
                        Point2d p = DiemTrongMat(ds[j].D);
                        if (qh == 3) chong.Add(ToaDoGon(p));
                        else if (qh == 1 && !ds[i].Lo.Exists(l => TrongDaGiac(l.D, p))) ds[i].Lo.Add(ds[j]); // phòng nằm trong phòng: trừ ra, vẫn là vùng riêng
                    }
                if (chong.Count > 0) luuY.Add(o + chong.Count + " vùng chồng một phần lên vùng khác (" + string.Join("; ", chong.Take(5)) + "): diện tích bị tính hai lần, sửa ranh trên layer " + LAYER_VUNG + ".");
                if (t.SoTang > 1) luuY.Add(o + "mặt bằng \"" + t.Chu + "\" dùng cho " + t.SoTang + " tầng: mỗi hệ " + t.Ten + " máy vẽ, tính cho MỘT tầng, ống đứng theo tầng thấp nhất (tầng " + t.So + "), đại diện cho " + t.SoTang + " tầng. Bóc khối lượng nhân " + t.SoTang + "; các tầng dùng chung trục đứng thì tự tính trục chung.");
                if (t.KhongSo) luuY.Add(o + "mặt bằng \"" + t.Chu + "\" không ghi số tầng: máy tách riêng, tạm coi là tầng " + t.So + " khi ước ống đứng. Khác thì sửa tên mặt bằng có số tầng rồi chạy lại.");
                if (t.Ten != "" && ds.Count > 0 && CumPhong(ds.ConvertAll(v => v.D), TT_HK_CACH_CUM / m).Distinct().Count() > 1) luuY.Add(o + "vùng nằm thành nhiều cụm cách nhau trên " + TT_HK_CACH_CUM + " m mà chỉ đọc được một tên mặt bằng: là hai tầng thì quét riêng từng mặt bằng.");
                List<string>[] khac = ds.Select(v => new List<string>()).ToArray();
                List<string> ten = TT_HkTenPhong(db, tr, ds, m, khac).ToList();
                List<string> cuFont = ten.Where(s => TT_HK_TCVN3.IsMatch(s)).Distinct().ToList();
                if (cuFont.Count > 0) luuY.Add(o + "tên vùng gõ bằng font cũ (TCVN3), máy không đọc được: " + string.Join(", ", cuFont.Take(5)) + (cuFont.Count > 5 ? "..." : "") + ". Đổi chữ sang Unicode rồi chạy lại, hoặc tự xem các vùng đó.");
                for (int i = 0; i < ten.Count; i++) if (TT_HK_KHONG_TEN.IsMatch(ten[i])) ten[i] = "Vùng " + (t.Ten == "" ? "" : t.Ten + "-") + (i + 1);

                List<KeyValuePair<List<Point2d>, string>> bo = TT_HkVungBo(db, tr, t.H, m);
                foreach (KeyValuePair<List<Point2d>, string> b in bo)
                {
                    Point2d p = DiemTrongMat(b.Key);
                    if (!TT_HK_BO_XET.Contains(b.Value) || ds.Exists(v => TrongDaGiac(v.D, p))) continue;
                    ds.Add(TT_HkVungMoi(b.Key, m));
                    ten.Add(char.ToUpper(b.Value[0]) + b.Value.Substring(1));
                }
                List<Point2d[]> can = nk.Khoi.SelectMany(k => k.Vong).Concat(nk.Cau).Concat(ds.Select(v => v.D)).SelectMany(d => d.Select((p, i) => new Point2d[] { p, d[(i + 1) % d.Count] })).Concat(nk.DsCua).ToList();
                List<double[]> oCua = TT_HkCuaNgoai(nk, can, ds, m);
                for (int i = 0; i < ds.Count; i++)
                {
                    KiemEsc();
                    VungHk v = new VungHk { A = ds[i].Con(), Bien = TT_HkCucBo(ds[i].D, g, m) };
                    foreach (TT_VungHk l in ds[i].Lo) v.Lo.Add(TT_HkCucBo(l.D, g, m));
                    v.Ts = ThamSoHk.TaoVung(ten[i], v.A, ct);
                    List<double[]> tuong, ngoai = TT_HkRanhNgoai(nk, can, ds, ds[i].D, m, out tuong, oCua);
                    Converter<double[], double[]> cb = c => new double[] { c[0] * m - g[0], c[1] * m - g[1], c[2], c[3] * m - g[0], c[4] * m - g[1], c[5] * m - g[0], c[6] * m - g[1] };
                    TT_VungHk vi = ds[i];
                    Predicate<Point2d> trong = p => TrongDaGiac(vi.D, p) && !vi.Lo.Exists(l => TrongDaGiac(l.D, p));
                    kq.Add(new VungTd { V = v, Ten = ten[i], TenKhac = i < khac.Length ? khac[i] : new List<string>(), TangCuoi = t.Cuoi, Phun = ttHkPhun.Exists(trong), BaoKhoi = ttHkKhoi.Exists(trong), GiapNgoai = ngoai.Count > 0, ChoNgoai = ngoai.ConvertAll(cb), TuongNgoai = tuong.ConvertAll(cb) });
                }
                TT_HkCua(nk, ds, kq, bo, m);
                nen.OCua.Add(new KeyValuePair<double[], List<double[]>>(new double[] { t.H[0] * m - g[0], t.H[1] * m - g[1], t.H[2] * m - g[0], t.H[3] * m - g[1] },
                    oCua.ConvertAll(c => new double[] { c[0] * m - g[0], c[1] * m - g[1], c[2] * m - g[0], c[3] * m - g[1], c[4], c[5] })));
                nen.Truc.AddRange(TT_HkCucBo(nk.Chu.Where(c => TT_HK_TRUC.IsMatch(ChuVn.BoDau(c.Value).ToUpperInvariant())).Select(c => c.Key).ToList(), g, m));
                nen.Cot.AddRange(TT_HkCucBo(nk.Khoi.Where(k => k.Loai == 2).Select(k => new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2)).ToList(), g, m));
                nen.Hop.AddRange(TT_HkCucBo(nk.Khoi.Where(k => k.Nguon == "hop" && Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * m >= TT_HK_HOP_MIN).Select(k => new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2)).ToList(), g, m));
                tr.Commit();
            }
            return kq;
        }

        /// Bộ nhận vùng cắt hành lang vòng thành mảnh để rải đầu báo; để riêng thì mỗi mảnh ra một Q. Hành lang (theo tên, hoặc không tên mà hình giống) chung cạnh, hoặc thông nhau qua ô mở
        /// không có cửa (bộ nhận vùng bắc cầu qua ô, chừa đúng bề dày tường) ⇒ một vùng, kể cả diện tích ô. Trả số vùng bớt đi; qua = các ô mở và khúc không tên đã nhập, để người dùng soát; ngo = toạ độ khe không chắc có cửa hay không, để riêng.
        static int TT_HkGopHanhLang(Database db, Transaction tr, List<TT_VungHk> ds, NenKhoi nk, List<ThamSo> ct, double m, List<string> qua, out List<string> ngo)
        {
            double phong = HangSo.So(PhienHutKhoi.DU_LIEU, "d2_phong_min") - 1e-6; // m²: từ cỡ này, là phòng thì D.2 g bắt hút riêng ⇒ không nhập vào hành lang
            List<string>[] khac = ds.Select(v => new List<string>()).ToArray();
            string[] ten = TT_HkTenPhong(db, tr, ds, m, khac);
            List<VungTd> thu = ds.Select((v, i) => new VungTd { Ten = ten[i], TenKhac = khac[i], Tang = 1, V = new VungHk { A = v.A, Bien = TT_HkCucBo(v.D, new double[] { v.D[0].X * m, v.D[0].Y * m }, m), Ts = ThamSoHk.TaoVung(ten[i], v.A, ct) } }).ToList();
            if (thu.Count > 0) PhanLoaiHk.Xet(thu, ct);                 // chỉ mượn cách nhận hành lang theo tên, theo hình; kết quả bỏ
            List<TT_VungHk> hl = ds.Where((v, i) => thu[i].Loai >= Hk.LOAI_HANH_LANG && PhanLoaiHk.Nhom(thu[i].Ten) != NhomHk.Sanh).ToList(), gop = new List<TT_VungHk>();
            List<TT_VungHk> oMo = new List<TT_VungHk>(); List<List<Point2d>> oNgo = new List<List<Point2d>>();
            foreach (List<Point2d> c in nk.Cau)
            {
                int cua = TT_HkCuaO(nk, c);
                if (cua == 2) oNgo.Add(c);
                if (cua != 0) continue;
                TT_VungHk v = TT_HkVungMoi(c, m);
                oMo.Add(v); ThemCanh(nk.DsCat, v.D);
            }
            for (int k = 0; k < hl.Count; k++)
            {
                List<Point2d> d = hl[k].D;                              // cách nhận vùng cũ không ghi đường cắt vào DsCat; hai bên tường không bao giờ chung cạnh
                for (int i = 0; i < d.Count; i++) nk.DsCat.Add(new Point2d[] { d[i], d[(i + 1) % d.Count] });
                // khúc ngắn không tên, rộng tới 4 m, thông với hành lang: cũng là hành lang (hai đầu hành lang vòng)
                // qua ô mở thì ô phải rộng gần bằng khúc đó: ô hẹp hơn là phòng không tên mở cửa ra hành lang
                List<TT_VungHk> oKe = oMo.FindAll(c => TT_HkChoThong(nk, d, c.D).Count > 0);
                for (int i = 0; i < ds.Count; i++)
                    if (TT_HK_KHONG_TEN.IsMatch(ten[i]) && thu[i].Rong <= 4 && ds[i].A < phong && !hl.Contains(ds[i]) && (TT_HkChoThong(nk, d, ds[i].D).Count > 0
                        || oKe.Exists(c => TT_HkChoThong(nk, c.D, ds[i].D).Exists(q => q[1].GetDistanceTo(q[2]) * m >= 0.8 * thu[i].Rong))))
                    {
                        hl.Add(ds[i]);
                        qua.Add("nhập khúc không tên " + SoVn.VietGon(ds[i].A, 1) + " m² ở " + ToaDoGon(DiemTrongMat(ds[i].D)));
                    }
            }
            List<TT_VungHk> noi = oMo.FindAll(c => hl.FindAll(v => TT_HkChoThong(nk, c.D, v.D).Count > 0).Count > 1);
            foreach (TT_VungHk v in hl.Concat(noi)) { gop.Add(v); TT_HkGop(null, gop, nk); }
            qua.AddRange(noi.Select(c => "ô mở ở " + ToaDoGon(DiemTrongMat(c.D))));
            gop.RemoveAll(noi.Contains);                                // phép hợp hỏng: ô còn đứng một mình
            ngo = TT_HkKheNgo(nk, gop, ds.Where((v, i) => TT_HK_KHONG_TEN.IsMatch(ten[i]) && thu[i].Rong <= 4 && v.A < phong && !hl.Contains(v)).ToList(), oNgo);
            ds.RemoveAll(hl.Contains);
            ds.AddRange(gop);
            return hl.Count - gop.Count;
        }

        /// Nét liền nằm trong ô q, song song ô, phủ từ 60 % bề rộng: cửa cuốn, cửa trượt, cánh đóng chỉ vẽ một, hai nét; cũng có thể là ngưỡng, vạch đổi nền.
        static bool TT_HkNetChan(NenKhoi n, List<Point2d> q)
        {
            double e = 0.005 / n.M, dai = q[1].GetDistanceTo(q[2]), den = 0, tong = 0;
            if (dai <= 0 || n.Net.Count == 0) return false;
            Vector2d u = (q[2] - q[1]) / dai, w = new Vector2d(-u.Y, u.X);
            double v0 = q.Min(z => (z - q[1]).DotProduct(w)), v1 = q.Max(z => (z - q[1]).DotProduct(w));
            if (n.LuoiNet == null) n.LuoiNet = new LuoiDoan(n.Net, 1 / n.M);
            List<double[]> phu = new List<double[]>();
            foreach (int i in n.LuoiNet.Tim(q.Min(z => z.X) - e, q.Min(z => z.Y) - e, q.Max(z => z.X) + e, q.Max(z => z.Y) + e))
            {
                Vector2d a = n.Net[i][0] - q[1], b = n.Net[i][1] - q[1];
                double ta = a.DotProduct(u), tb = b.DotProduct(u), va = a.DotProduct(w), vb = b.DotProduct(w);
                if (Math.Abs(va - vb) <= 0.035 * Math.Abs(ta - tb) && Math.Min(va, vb) >= v0 - e && Math.Max(va, vb) <= v1 + e) phu.Add(new double[] { Math.Max(0, Math.Min(ta, tb)), Math.Min(dai, Math.Max(ta, tb)) });
            }
            foreach (double[] p in phu.OrderBy(x => x[0]))
                if (p[1] > Math.Max(p[0], den)) { tong += p[1] - Math.Max(p[0], den); den = p[1]; }
            return tong >= 0.6 * dai;
        }

        /// Ô bộ nhận vùng bắc cầu giữa hai đầu tường: 0 = để trống, khói qua được; 1 = có cánh cửa, cửa sổ, vách kính; 2 = có ký hiệu cửa gần đó hoặc nét chắn ngang mà không chắc là cửa của ô này.
        static int TT_HkCuaO(NenKhoi n, List<Point2d> c)
        {
            if (CoCuaO(n, c)) return 1;
            Vector2d u = c[2] - c[1];
            foreach (Point2d[] s in n.DuongCua.Concat(n.DsCua))         // cửa một cánh trong ô rộng: hộp cửa không phủ đủ 60 % ô nên CoCuaO bỏ qua
            {
                Vector2d d = s[1] - s[0]; Point2d g = s[0] + d * 0.5;
                if (Math.Abs(d.X * u.Y - d.Y * u.X) <= 0.34 * d.Length * u.Length && (TrongDaGiac(c, g) || CachVien(c, g) <= 0.3 / n.M)) return 1;
            }
            return CoCuaO(n, c, 0.3) || TT_HkNetChan(n, c) ? 2 : 0;
        }

        /// Hai vùng hành lang còn đứng riêng mà quay mặt vào nhau qua khe hẹp như bề dày tường, trong khe không đọc được tường hay ô cửa (nền thiếu), hoặc là ô ngờ có cửa: toạ độ từng khe. khuc: khúc không tên sẽ nhập vào hành lang nếu ô ngờ là ô trống, chỉ xét ô rộng gần bằng chỗ quay mặt.
        static List<string> TT_HkKheNgo(NenKhoi n, List<TT_VungHk> hl, List<TT_VungHk> khuc, List<List<Point2d>> oNgo)
        {
            List<string> kq = new List<string>();
            double gan = 0.04 / n.M, xa = (KC_DAY_MAX_M + 0.05) / n.M, lien = TT_HK_LIEN_M / n.M;
            List<List<Point2d[]>> canh = hl.Concat(khuc).Select(v =>
            {
                List<Point2d[]> c = new List<Point2d[]>();
                ThemCanh(c, v.D);
                foreach (TT_VungHk l in v.Lo) { List<Point2d> d = new List<Point2d>(l.D); d.Reverse(); ThemCanh(c, d); }
                return c;
            }).ToList();
            for (int i = 0; i < hl.Count; i++)
                for (int j = i + 1; j < canh.Count; j++)
                    foreach (Point2d[] a in canh[i])
                        foreach (Point2d[] b in canh[j])
                        {
                            Vector2d u = a[1] - a[0], p = b[0] - a[0], q = b[1] - a[0];
                            double dai = u.Length;
                            if (dai < lien) continue;
                            u = u / dai;
                            Vector2d ra = new Vector2d(u.Y, -u.X);
                            double t1 = Math.Max(0, q.DotProduct(u)), t2 = Math.Min(dai, p.DotProduct(u)), s = p.DotProduct(ra);
                            if (t2 - t1 < lien || s < gan || s > xa || Math.Abs(q.DotProduct(ra) - s) > gan) continue;
                            Point2d g = a[0] + u * ((t1 + t2) / 2) + ra * (s / 2);
                            if (j < hl.Count && !n.Khoi.Any(k => k.Chua(g)) && !n.Cau.Exists(c => TrongDaGiac(c, g))) kq.Add(ToaDoGon(g));
                            foreach (List<Point2d> c in oNgo)
                            {
                                if (j >= hl.Count && c[1].GetDistanceTo(c[2]) < 0.8 * (t2 - t1)) continue;
                                Point2d o = c[0] + (c[2] - c[0]) * 0.5; Vector2d w = o - a[0];
                                if (w.DotProduct(u) >= t1 && w.DotProduct(u) <= t2 && w.DotProduct(ra) > 0 && w.DotProduct(ra) < s) kq.Add(ToaDoGon(o));
                            }
                        }
            return kq.Distinct().ToList();
        }

        static TT_VungHk TT_HkVungMoi(List<Point2d> d0, double m)
        {
            List<Point2d> d = new List<Point2d>(d0);
            if (DienTichDaGiac(d) < 0) d.Reverse();
            return new TT_VungHk { D = d, A = DienTichDaGiac(d) * m * m };
        }

        /// Phòng bộ nhận vùng đã bỏ, đọc lại từ layer PCCC_VUNG_BO: ranh + lý do (VeVungBo, LoaiTru.cs đặt chữ ngay trên điểm trong của ranh).
        static List<KeyValuePair<List<Point2d>, string>> TT_HkVungBo(Database db, Transaction tr, double[] h, double m)
        {
            List<List<Point2d>> ranh = new List<List<Point2d>>();
            List<KeyValuePair<Point2d, string>> chu = new List<KeyValuePair<Point2d, string>>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !string.Equals(e.Layer, LAYER_VUNG_BO, StringComparison.OrdinalIgnoreCase)) continue;
                Polyline pl = e as Polyline; MText mt = e as MText;
                if (pl != null && KinPl(pl) && pl.NumberOfVertices > 2) { List<Point2d> d = DinhPl(pl); if (TT_HkTrong(h, DiemTrongMat(d))) ranh.Add(d); }
                else if (mt != null) chu.Add(new KeyValuePair<Point2d, string>(new Point2d(mt.Location.X, mt.Location.Y - mt.TextHeight), mt.Text.Trim()));
            }
            return ranh.ConvertAll(delegate(List<Point2d> d)
            {
                Point2d p = DiemTrongMat(d);
                KeyValuePair<Point2d, string> c = chu.OrderBy(x => x.Key.GetDistanceTo(p)).FirstOrDefault();
                return new KeyValuePair<List<Point2d>, string>(d, c.Value != null && c.Key.GetDistanceTo(p) * m <= 0.1 ? c.Value : "");
            });
        }

        /// {x, y, dài m, xa, ya, xb, yb: hai đầu khúc chưa chia} giữa từng khúc ranh giáp mặt ngoài nhà, máy đoán: khúc dài từ 1 m, dài quá TT_HK_KHUC thì chia. can: cạnh tường, cầu khép cửa, ranh vùng của cả tầng.
        /// tuong: {x, y, khoảng dời được m, âm là mảng hẹp dưới TT_HK_TUONG, hai đầu mảng} giữa từng mảng tường đặc trong các khúc đó; dời trong khoảng đó thì tâm quạt vẫn cách ô cửa, cột nửa TT_HK_TUONG. oCua: thêm các ô cửa, cửa sổ nhận ra trên các khúc đó.
        static List<double[]> TT_HkRanhNgoai(NenKhoi nk, List<Point2d[]> can, List<TT_VungHk> ds, List<Point2d> d, double m, out List<double[]> tuong, List<double[]> oCua = null)
        {
            List<double[]> kq = new List<double[]>(), dac = tuong = new List<double[]>();
            double chieu = DienTichDaGiac(d) < 0 ? -1 : 1;
            for (int i = 0; i < d.Count; i++)
            {
                Vector2d u = d[(i + 1) % d.Count] - d[i];
                double dai = u.Length;
                if (dai * m < 1) continue;
                u = u / dai;
                Vector2d ra = new Vector2d(u.Y, -u.X) * chieu;
                int n = (int)Math.Ceiling(dai * m), tu = 0;             // mẫu cách nhau không quá 1 m
                for (int k = 0; k <= n; k++)
                {
                    if (k < n && TT_HkRaNgoai(nk, can, ds, d[i] + u * (dai * (k + 0.5) / n), ra, m)) continue;
                    Action<List<double[]>, double, double, double, double> them = (vao, a, b, min, bot) =>
                    {
                        double khuc = (b - a) * m;
                        Point2d x = d[i] + u * a, y = d[i] + u * b;
                        int chia = Math.Round(khuc, 3) < min ? 0 : (int)Math.Ceiling(khuc / TT_HK_KHUC); // làm tròn: số mẫu × bước vừa đúng ngưỡng thì không theo chiều vẽ
                        for (int j = 0; j < chia; j++)
                        {
                            Point2d p = d[i] + u * (a + (b - a) * (j + 0.5) / chia);
                            vao.Add(new double[] { p.X, p.Y, Math.Round(khuc / chia - bot, 3), x.X, x.Y, y.X, y.Y });
                        }
                    };
                    them(kq, dai * tu / n, dai * k / n, 1, 0);
                    List<double[]> cua = new List<double[]>();
                    foreach (double[] t in TT_HkTuongDac(nk, d[i], u, ra, dai * tu / n, dai * k / n, m, cua)) them(dac, t[0], t[1], TT_HK_TUONG_HEP - TT_HK_MAU, TT_HK_TUONG - TT_HK_MAU);
                    if (oCua != null) foreach (double[] t in cua) { Point2d x = d[i] + u * t[0], y = d[i] + u * t[1]; oCua.Add(new double[] { x.X, x.Y, y.X, y.Y, ra.X, ra.Y }); }
                    tu = k + 1;
                }
            }
            return kq;
        }

        /// Các mảng tường đặc {đầu, cuối} (đơn vị bản vẽ, đo từ g dọc u) trong khúc t1..t2 của một cạnh ranh: sau ranh là dải tường, không phải ô cửa, lối mở, vách mỏng, cột (ống không xuyên cột);
        /// không có ký hiệu cửa (nét tường có khi chạy suốt qua ô cửa), không có nét kính sâu trong tường (cửa sổ vẽ khung kín hay vẽ nhiều nét đều bị bộ nhận vùng coi là dải tường), không có bậc thang ngay ngoài. cua: thêm {đầu, cuối} từng ô cửa, cửa sổ, lối mở gặp trong khúc.
        static List<double[]> TT_HkTuongDac(NenKhoi nk, Point2d g, Vector2d u, Vector2d ra, double t1, double t2, double m, List<double[]> cua)
        {
            List<double[]> che = new List<double[]>(), kinh = new List<double[]>(), kq = new List<double[]>();
            if (t2 <= t1) return kq;
            Func<Point2d, double> doc = p => (p - g).DotProduct(u), sau = p => (p - g).DotProduct(ra) * m;
            for (int j = 0; j < nk.HopCua.Count; j++)
            {
                double[] h = nk.HopCua[j]; Vector2d hc;
                if (nk.HuongCua.TryGetValue(j, out hc) && Math.Abs(hc.X * u.Y - hc.Y * u.X) > 0.34) continue; // cửa của tường vuông góc, như CoCuaO
                Point2d[] o4 = { new Point2d(h[0], h[1]), new Point2d(h[2], h[1]), new Point2d(h[2], h[3]), new Point2d(h[0], h[3]) };
                if (o4.Min(sau) <= KC_DAY_MAX_M && o4.Max(sau) >= -0.1) che.Add(new double[] { o4.Min(doc), o4.Max(doc) });
            }
            foreach (List<Point2d> q in TT_HkDaiCua(nk))                // block cửa sổ nằm đè tường
            {
                Vector2d d = (q[2] - q[1]).GetNormal();
                if (Math.Abs(d.X * u.Y - d.Y * u.X) <= 0.1 && q.Min(sau) <= KC_DAY_MAX_M && q.Max(sau) >= -0.1) che.Add(new double[] { q.Min(doc), q.Max(doc) });
            }
            int soCua = che.Count;
            // Bậc thang thường vuông góc tường, chỉ là các vạch: khe giữa hai bậc liền nhau cũng là thang
            List<double[]> bac = nk.Bac.Where(b => b.Min(sau) <= TT_HK_THANG && b.Max(sau) >= -0.1).Select(b => new double[] { b.Min(doc), b.Max(doc) }).OrderBy(b => b[0]).ToList();
            for (int i = 0; i < bac.Count; i++) che.Add(new double[] { bac[i][0], i + 1 < bac.Count && (bac[i + 1][0] - bac[i][1]) * m <= TT_HK_BAC ? Math.Max(bac[i][1], bac[i + 1][0]) : bac[i][1] });
            foreach (Point2d[] c in nk.Net)
            {
                double a = sau(c[0]), b = sau(c[1]), dai = c[0].GetDistanceTo(c[1]) * m;
                if (dai >= 0.3 && Math.Abs(a - b) <= 0.035 * dai && Math.Min(a, b) >= TT_HK_KINH && Math.Max(a, b) <= KC_DAY_MAX_M) kinh.Add(new double[] { c.Min(doc), c.Max(doc), (a + b) / 2 });
            }
            Point2d[] o = { g + u * t1, g + u * t2, g + u * t1 + ra * (KC_DAY_MAX_M / m), g + u * t2 + ra * (KC_DAY_MAX_M / m) };
            double x0 = o.Min(p => p.X), x1 = o.Max(p => p.X), y0 = o.Min(p => p.Y), y1 = o.Max(p => p.Y);
            List<KhoiRan> khoi = nk.Khoi.FindAll(k => !k.Mong && k.X0 <= x1 && k.X1 >= x0 && k.Y0 <= y1 && k.Y1 >= y0);
            // LoaiDao xếp cột dẹt vào dải tường ⇒ khối ngắn cỡ cột thì coi là cột. shortcut: mẩu tường tô hatch đứng lẻ dài tới 1,2 m cũng bị bỏ; muốn phân biệt thì NenKhoi phải giữ mẫu hatch.
            Predicate<KhoiRan> cot = k => k.Loai == 2 || (k.Nguon != "2net" && Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * m <= KC_COT_MAX_M);
            // Tường có tô hatch: đoạn không tô là cửa sổ, cửa cuốn, lối mở vẽ hai nét
            if (khoi.Exists(k => k.Nguon == "hatch" && !cot(k))) khoi.RemoveAll(k => k.Nguon != "hatch" && !cot(k));
            Func<double, int> loai = t =>                               // 0 tường đặc, 1 ô cửa hoặc cửa sổ, 2 không có tường, 3 cột
            {
                if (che.FindIndex(0, soCua, c => t > c[0] && t < c[1]) >= 0) return 1;
                double day = 0;                                         // mặt xa của dải tường
                for (double s = 0.03; s <= KC_DAY_MAX_M && (day > 0 ? s - day <= 0.1 : s <= 0.15); s += 0.02)
                {
                    Point2d p = g + u * t + ra * (s / m);
                    List<KhoiRan> k = khoi.FindAll(x => x.Chua(p));
                    if (k.Exists(cot)) return 3;
                    if (k.Count > 0) day = s;
                }
                return day == 0 ? 2 : kinh.Exists(c => t > c[0] && t < c[1] && c[2] <= day - TT_HK_KINH) ? 1 : 0;
            };
            int n = (int)Math.Ceiling((t2 - t1) * m / TT_HK_MAU), tu = 0;
            int[] mau = Enumerable.Range(0, n).Select(k => loai(t1 + (t2 - t1) * (k + 0.5) / n)).ToArray();
            for (int k = 0, j; k < n; k = j)
            {
                for (j = k + 1; j < n && mau[j] == mau[k]; j++) { }
                if (mau[k] == 1 || mau[k] == 2 && k > 0 && j < n && (t2 - t1) * m * (j - k) / n >= TT_HK_TUONG_HEP) cua.Add(new double[] { t1 + (t2 - t1) * k / n, t1 + (t2 - t1) * j / n }); // hở giữa hai mảng tường: lối mở
            }
            for (int k = 0; k <= n; k++)
            {
                double t = t1 + (t2 - t1) * (k + 0.5) / n;
                if (k < n && mau[k] == 0 && !che.Exists(c => t > c[0] && t < c[1])) continue;
                if (k > tu) kq.Add(new double[] { t1 + (t2 - t1) * tu / n, t1 + (t2 - t1) * k / n });
                tu = k + 1;
            }
            return kq;
        }

        static IEnumerable<List<Point2d>> TT_HkDaiCua(NenKhoi nk) // thứ tự đỉnh như nk.Cau: cạnh 1-2 chạy dọc tường
        {
            return nk.KinhTho.Where(k => k.Count == 4).Select(k => k[0].GetDistanceTo(k[1]) < k[1].GetDistanceTo(k[2]) ? k : new List<Point2d> { k[3], k[0], k[1], k[2] });
        }

        /// {xa, ya, xb, yb, nx, ny}, đơn vị bản vẽ: ô cửa, cửa sổ, lối mở mà bộ nhận vùng bắc cầu, block cửa sổ, nằm ở mặt ngoài nhà, kể cả của phòng không có vùng; (nx; ny) hướng ra ngoài.
        static List<double[]> TT_HkCuaNgoai(NenKhoi nk, List<Point2d[]> can, List<TT_VungHk> ds, double m)
        {
            List<double[]> kq = new List<double[]>();
            foreach (List<Point2d> q in nk.Cau.Concat(TT_HkDaiCua(nk).Where(k => !ds.Exists(v => TrongDaGiac(v.D, k[0] + (k[2] - k[0]) * 0.5)))).Where(c => c.Count == 4 && c[1].GetDistanceTo(c[2]) * m >= TT_HK_TUONG_HEP))
            {
                Point2d a = q[1] + (q[2] - q[1]) * 0.5, b = q[3] + (q[0] - q[3]) * 0.5;
                if (a.GetDistanceTo(b) * m < 1e-3) continue;
                Vector2d ra = (a - b).GetNormal();
                foreach (Vector2d v in new Vector2d[] { ra, -ra })
                    if (TT_HkRaNgoai(nk, can, ds, b + (a - b) * 0.5, v, m)) kq.Add(new double[] { q[1].X, q[1].Y, q[2].X, q[2].Y, v.X, v.Y });
            }
            return kq;
        }

        /// Ngay ngoài tường không phải vùng hay mặt kín, và quá nửa số tia xoè ra 15 m không gặp gì: sảnh dưới lỗ thông tầng không có vùng nên phải nhìn xa mới biết còn trong nhà.
        static bool TT_HkRaNgoai(NenKhoi nk, List<Point2d[]> can, List<TT_VungHk> ds, Point2d q, Vector2d ra, double m)
        {
            foreach (double xa in new double[] { 0.6, 1.5, 3 })
            {
                Point2d p = q + ra * (xa / m);
                if (ds.Exists(v => TrongDaGiac(v.D, p)) || MatNhoNhat(nk.Mat, p) != null) return false;
            }
            int thoat = 0;
            for (int k = -2; k <= 2; k++)
            {
                double g = k * Math.PI / 6;
                Vector2d t = ra.RotateBy(g);
                Point2d x = q + t * (0.6 / m / Math.Cos(g)), y = q + t * (TT_HK_NHIN_XA / m);
                double x0 = Math.Min(x.X, y.X), x1 = Math.Max(x.X, y.X), y0 = Math.Min(x.Y, y.Y), y1 = Math.Max(x.Y, y.Y);
                if (!can.Exists(c => Math.Max(c[0].X, c[1].X) >= x0 && Math.Min(c[0].X, c[1].X) <= x1 && Math.Max(c[0].Y, c[1].Y) >= y0 && Math.Min(c[0].Y, c[1].Y) <= y1 && CatNhau(x, y, c))) thoat++;
            }
            return thoat >= 3;
        }

        /// VungTd.Cua = cánh lớn nhất của cửa mở từ vùng ra buồng thang hoặc ra ngoài (TCVN 5687 H.1). Không thấy cánh ⇒ để NaN.
        static void TT_HkCua(NenKhoi nk, List<TT_VungHk> ds, List<VungTd> kq, List<KeyValuePair<List<Point2d>, string>> bo, double m)
        {
            foreach (List<Point2d> q in nk.Cau)
            {
                if (q.Count != 4 || !CoCuaO(nk, q) || LaCuaSo(nk, q)) continue;
                Point2d a = q[1] + (q[2] - q[1]) * 0.5, b = q[3] + (q[0] - q[3]) * 0.5;
                if (a.GetDistanceTo(b) * m < 1e-3) continue;
                Vector2d u = (a - b).GetNormal() * (0.3 / m);
                a += u; b -= u;
                int ia = ds.FindIndex(v => TrongDaGiac(v.D, a)), ib = ds.FindIndex(v => TrongDaGiac(v.D, b));
                if ((ia < 0) == (ib < 0)) continue;                     // giữa hai vùng, hoặc không giáp vùng nào
                Point2d kia = ia < 0 ? a : b;
                KeyValuePair<List<Point2d>, string> x = bo.Find(z => TrongDaGiac(z.Key, kia));
                List<Point2d> mat = x.Key == null ? MatNhoNhat(nk.Mat, kia) : null;
                bool raThang = x.Key != null ? x.Value.Contains("thang") && !x.Value.Contains("không có thang") : mat != null && nk.Bac.Count(z => TrongDaGiac(mat, z[0] + (z[1] - z[0]) * 0.5)) >= 3;
                if (!raThang && (x.Key != null || mat != null)) continue; // WC, hộp, phòng khác; không có mặt kín nào là ra ngoài
                double canh = nk.DuongCua.Where(z => CachVien(q, z[0]) * m <= 0.3).Select(z => z[0].GetDistanceTo(z[1]) * m).Where(z => z >= 0.4 && z <= 1.6).DefaultIfEmpty(0).Max();
                VungTd v0 = kq[Math.Max(ia, ib)];
                if (canh > 0 && !(v0.Cua >= canh)) v0.Cua = Math.Round(canh, 2);
            }
        }

        // ---------- một hệ ----------

        /// Ghi hệ vào phiên, chọn chỗ đặt quạt, đi ống, tính, vẽ (một giao dịch), ghi thuyết minh + Excel, lưu hệ. bang: các bảng mới của lượt này; hệ đã có bảng thì bảng giữ chỗ cũ.
        static TomTatHe TT_HkMotHe(Document doc, HeTd t, double[] h, double[] g, List<ThamSo> ct, int soTang, TT_NenHk nen, Dictionary<string, string> ghiDe, TT_GoHk go, List<ObjectId> bang, List<string> chung, double m)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            KiemEsc();
            List<string> y = new List<string>();
            PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.HeVung = "";
            List<ThamSo> ts = PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(), daGo;
            TT_HkDatO(Hk.Tim(ts, "HK_TEN"), t.Ten, NguonSo.Nhap);
            if (go.He.TryGetValue(t.Ten, out daGo)) TT_GoHk.Tra(ts, daGo);
            TT_HkApGhiDe(ts, ghiDe);
            if (t.LuuY != "") y.Add(t.LuuY);
            foreach (VungTd v in t.Vung)
            {
                ThamSo b = Hk.Tim(v.V.Ts, "HK_VB");
                if (!v.V.HanhLang() || b.Nguon == NguonSo.Nhap) continue;
                bool doDuoc = !double.IsNaN(v.Cua);
                TT_HkDatO(b, SoVn.VietGon(doDuoc ? v.Cua : TT_HK_CUA, 2), doDuoc ? NguonSo.BanVe : NguonSo.MacDinh);
                y.Add(v.Ten + ": " + (doDuoc ? "máy đo cánh cửa lớn " + PhienHutKhoi.CUA_RA + " rộng " + b.GiaTri + " m; chưa xét cửa của sảnh, chỗ mở thông với hành lang: có cửa rộng hơn thì gõ lại ô Rộng cánh cửa lớn nhất." : "không đọc được cửa " + PhienHutKhoi.CUA_RA + ", lấy cánh rộng " + b.GiaTri + " m (quy ước): đo lại rồi gõ vào ô."));
            }
            PhienHutKhoi.DatVung(PhienHutKhoi.BanVe, t.Vung.ConvertAll(v => v.V), g);
            string khoa = PhienHutKhoi.DauBanVe + "|" + t.Ten;
            TT_GiuHk nho = ttHkGiu[khoa] = new TT_GiuHk { Cau = chung.Concat(y).ToList() };

            // Quạt người dùng đã kéo, tuyến người dùng tự vẽ hoặc đã sửa: giữ
            bool tay = false; double[] q, cho; string kieuCu;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                ThoHk cu = TT_HkDoc(db, tr);
                q = cu.Quat;
                tay = TT_HkSuaTay(db, tr, t.Ten, cu, m);
                kieuCu = TT_HkKieuQuat(tr, TT_HkTim(db, tr, t.Ten, (e, xd) => TT_HkXd(xd, "hk") == "quat"));
                tr.Commit();
            }
            bool giu = q != null && (tay || !ttHkQuatMay.TryGetValue(khoa, out cho) || Math.Max(Math.Abs(cho[0] - q[0] - g[0]), Math.Abs(cho[1] - q[1] - g[1])) > 0.005);
            bool oTruc = giu && nen.Truc.Exists(p => DungTuyenHk.Cach(p[0], p[1], q[0], q[1]) <= TT_HK_O_TRUC);
            if (giu) t.CachChonQuat = "Giữ quạt ở chỗ đang có trên bản vẽ, máy không chọn lại."
                + (oTruc ? ChonQuatHk.NHAC_TRUC : ChonQuatHk.Mang(t, q) != null ? ChonQuatHk.NHAC_TUONG : " Ở đó máy không thấy mảng tường ngoài đặc nào (có thể là ô cửa, cửa sổ, cột, trục đứng) nên chưa kiểm được chỗ gắn quạt: tự soát, hoặc xoá quạt rồi chạy lại thì máy chọn chỗ khác (tuyến đã kéo, cỡ ống đã sửa cũng vẽ lại từ đầu; có nét ống tự vẽ thì xoá cả nét đó).");
            else if (tay) throw new System.Exception("tuyến tự vẽ của hệ này chưa có quạt: chọn hệ này ở đầu trang, bấm Quét lại tuyến rồi chỉ điểm đặt quạt, hoặc xoá nét tự vẽ rồi chạy lại để máy chọn quạt");
            else q = TT_HkChonQuat(t, nen, tuong0 => ThamSoHk.UocNgoai(ts, ct, t.Tang, soTang, tuong0));
            bool tuong = giu ? kieuCu == "Quat" : ChonQuatHk.OMatNgoai(t, q); // như ký hiệu sẽ vẽ: có louver thì cột áp không kể ống đứng
            string uoc = ThamSoHk.UocNgoai(ts, ct, t.Tang, soTang, tuong);
            if (uoc != "") y.Insert(0, uoc);
            if (tuong && Hk.Tim(ts, "HK_DPL").Nguon != NguonSo.Nhap) y.Add(ThamSoHk.CAU_LOUVER);
            nho.Cau = chung.Concat(y).ToList();
            t.Quat = q;
            y.Add(t.CachChonQuat);
            nho.Cau.Add(t.CachChonQuat); nho.ChonQuat = t.CachChonQuat; nho.Quat = new double[] { q[0] + g[0], q[1] + g[1] };

            KqHk kq;
            PhienHutKhoi.LuuY.Clear();
            Point3d? goc = TT_HkBang(db, t.Ten).Count > 0 ? (Point3d?)null : TT_HkGocBang(db, bang, h, m);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                if (!giu) TT_HkVeQuat(db, tr, TT_HkRa(q[0], q[1], m), m, ChonQuatHk.OMatNgoai(t, q) ? "Quat" : "Truc dung");
                double[] mang = ChonQuatHk.OMatNgoai(t, q) || giu && !oTruc ? ChonQuatHk.Mang(t, q) : null; // ở trục thì không có bề rộng tường để so
                TT_HkGhiTuong(db, tr, mang); nho.Tuong = mang != null;
                if (tay)
                {
                    kq = TT_HkVeLai(ed, db, tr, goc, 0, false);
                    y.Add("Tuyến của hệ này đã sửa tay (nét tự vẽ, nét máy bị kéo hay xoá, cỡ ống đổi): giữ nguyên, chỉ tính lại. Muốn máy đi ống lại từ đầu thì bấm Đề xuất tuyến.");
                }
                else
                {
                    PhienHutKhoi.Tho = TT_HkDoc(db, tr);
                    List<string> loi = new List<string>();
                    kq = TT_HkThayTuyen(ed, db, loi, goc, m);
                    if (kq == null) throw new System.Exception(string.Join("; ", loi)); // giao dịch bỏ: hình cũ của hệ còn nguyên
                }
                tr.Commit();
            }
            NutHk n0 = kq.Tuyen == null ? null : kq.Tuyen.Nut[0];
            if (tuong && n0 != null)
            {
                nho.Xa = ChonQuatHk.CauXa(t, q, n0.Rong, kq.QQuat / 3600 / (n0.Rong * 1e-3 * n0.Cao * 1e-3), nen.OCuaCua(t));
                if (nho.Xa != "") { y.Add(nho.Xa); nho.Cau.Add(nho.Xa); }
            }
            else if (n0 != null)
            {
                foreach (KeyValuePair<double[], string> d in nen.Dung.Where(d => giu && DungTuyenHk.Cach(d.Key[0], d.Key[1], q[0], q[1]) < (d.Key[2] + n0.Rong * 1e-3) / 2))
                    y.Add(TT_HkCauTrucChung(d.Value));
                nen.Dung.Add(new KeyValuePair<double[], string>(new double[] { q[0], q[1], n0.Rong * 1e-3 }, t.Ten));
            }
            if (goc != null) bang.AddRange(TT_HkBang(db, t.Ten));
            if (!giu) ttHkQuatMay[khoa] = new double[] { q[0] + g[0], q[1] + g[1] };
            PhienHutKhoi.LuuY.InsertRange(0, y);
            TomTatHe th = PhienHutKhoi.TomTat(kq);
            PhienHutKhoi.LuuY.InsertRange(0, chung);                    // sau TomTat: bảng tổng hợp kê câu chung một lần ở dòng cuối; hồ sơ, trang của hệ nào cũng phải có
            ttHkLuuY[khoa] = new List<string>(PhienHutKhoi.LuuY);
            if (kq.Dong != null) { th.Html = PhienHutKhoi.GhiThuyetMinh(kq); th.Xlsx = PhienHutKhoi.GhiExcel(kq); }
            PhienHutKhoi.LuuHe();
            return th;
        }

        /// Tuyến của hệ ten (đọc ra cu) có nét người dùng tự vẽ, hoặc khác dấu máy ghi ở quạt lúc vẽ. Xoá hết tim ống là muốn máy đi lại.
        static bool TT_HkSuaTay(Database db, Transaction tr, string ten, ThoHk cu, double m)
        {
            bool tay = false;
            if (cu.Ong.Count > 0)
                TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd)
                {
                    string dau = TT_HkXd(xd, "tuyen");                  // ở quạt, TT_HkThayTuyen ghi
                    if (TT_HkLaTuyen(e, xd) && TT_HkXd(xd, "may") != "1" || dau != "" && cu.Nhan.Count > 0) tay = true;
                    if (dau == "" || dau == TT_HkDauTuyen(cu)) return false;
                    double[] q = TT_HkTamKhoi(tr, e, xd, m); double x, y;
                    string[] c = TT_HkXd(xd, "cho").Split(';');
                    // Quạt và cả tuyến cùng dời hơn 5 m: mặt bằng được copy hoặc dời, không phải sửa tuyến
                    if (q == null || c.Length != 2 || !double.TryParse(c[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x) || !double.TryParse(c[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y)
                        || DungTuyenHk.Cach(q[0], q[1], x, y) < TT_HK_CACH_CUM || dau != TT_HkDauTuyen(cu, x - q[0], y - q[1])) tay = true;
                    return false;
                });
            return tay;
        }

        /// Dấu hình của tim ống, miệng (WCS, tới mm), không theo thứ tự vẽ: lượt sau khác đi là người dùng đã kéo nét, dời miệng, xoá bớt. dx, dy: dời thử, m.
        static string TT_HkDauTuyen(ThoHk t, double dx = 0, double dy = 0)
        {
            Func<double, int, string> so = (x, i) => Math.Round((x + PhienHutKhoi.Goc[i] + (i == 0 ? dx : dy)) * 1000 + 0.27).ToString("F0", CultureInfo.InvariantCulture); // 0,27: toạ độ chẵn nửa mm không rơi vào mép làm tròn
            IEnumerable<string> nd = t.Ong.Select(o => string.Join(" ", o.Select(p => so(p[0], 0) + "," + so(p[1], 1)))).Concat(t.Mieng.Select(g => so(g.X, 0) + "," + so(g.Y, 1) + "," + Hk.VietCo(g.Rong, g.Cao)));
            uint h = 2166136261;                                        // FNV-1a
            foreach (char c in string.Join(";", nd.OrderBy(s => s, StringComparer.Ordinal))) h = unchecked((h ^ c) * 16777619);
            return h.ToString("x8");
        }

        static bool TT_HkSat(double[] a, double[] b) { return DungTuyenHk.Cach(a[0], a[1], b[0], b[1]) <= 1e-3; }

        /// Chỗ đặt quạt của hệ đang ở trong phiên. Trục có chữ trước, không có mới xét hộp không chữ; đặt ở ranh thì chỉ đoạn giáp mặt ngoài, hết cách mới lấy ranh trong.
        static double[] TT_HkChonQuat(HeTd t, TT_NenHk nen, Action<bool> uoc)
        {
            List<double[]> mau = nen.Truc.Exists(p => t.Vung.Exists(v => DungTuyenHk.TrongVung(v.V, p[0], p[1]) || PhanLoaiHk.ToiRanh(v.V, p) <= TT_HK_GAN_TRUC)) ? nen.Truc : nen.Hop, canh = new List<double[]>();
            List<double[]> truc = mau.FindAll(p => !nen.Dung.Exists(d => DungTuyenHk.Cach(d.Key[0], d.Key[1], p[0], p[1]) < Math.Max(TT_HK_O_TRUC, d.Key[2])));
            string lyDo = ""; double[] ong = null;
            Func<double[], double> gia = delegate(double[] p)
            {
                KiemEsc();
                uoc(ChonQuatHk.OMatNgoai(t, p));
                List<string> l = new List<string>();
                PhienHutKhoi.Tho = new ThoHk { Quat = p };
                if (PhienHutKhoi.DeXuat(l) == null) { if (lyDo == "") lyDo = string.Join("; ", l); return double.NaN; }
                KqHk kq = PhienHutKhoi.Tinh();
                if (kq.Tuyen != null) ong = new double[] { kq.Tuyen.Nut[0].Rong, kq.Tuyen.Nut.Skip(1).Sum(n => n.L) };
                return kq.HCan;
            };
            Func<double[], double[]> coCuoi = delegate(double[] p)
            {
                PhienHutKhoi.Tho = new ThoHk { Quat = p };
                ThoHk th = PhienHutKhoi.DeXuat(new List<string>());
                List<double[]> o = th == null ? null : th.Ong.Find(x => x.Count > 2 && (TT_HkSat(x[0], p) || TT_HkSat(x[x.Count - 1], p)));
                if (o == null) return null;
                double[] n = TT_HkSat(o[0], p) ? o[1] : o[o.Count - 2];
                return new double[] { n[0], n[1], PhienHutKhoi.Tinh().Tuyen.Nut[0].Rong };
            };
            double[] q = ChonQuatHk.Chon(t, truc, gia, out t.CachChonQuat, coCuoi, nen.OCuaCua(t), () => ong);
            if (truc.Count < mau.Count && !truc.Contains(q))            // không còn trục trống dùng được: đặt cạnh ống của hệ đã chiếm trục, dọc theo ranh vùng
            {
                foreach (KeyValuePair<double[], string> d in nen.Dung)
                {
                    double[] v = ChonQuatHk.DocRanh(t, d.Key); double s = (d.Key[2] + (ong == null ? d.Key[2] : ong[0] / 1000)) / 2 + TT_HK_KHE_TRUC;
                    foreach (int dau in new int[] { 1, -1 }) canh.Add(new double[] { d.Key[0] + dau * s * v[0], d.Key[1] + dau * s * v[1] });
                }
                canh.RemoveAll(p => nen.Dung.Exists(d => DungTuyenHk.Cach(d.Key[0], d.Key[1], p[0], p[1]) < d.Key[2]));
                string cach; double[] q2 = ChonQuatHk.Chon(t, canh, gia, out cach, coCuoi);
                if (q2 != null && canh.Contains(q2))
                {
                    q = q2;
                    t.CachChonQuat = cach + " " + TT_HkCauTrucChung(nen.Dung.OrderBy(d => DungTuyenHk.Cach(d.Key[0], d.Key[1], q2[0], q2[1])).First().Value);
                }
            }
            if (q == null) throw new System.Exception(t.CachChonQuat + (lyDo == "" ? "" : " Lý do ở chỗ thử đầu tiên: " + lyDo));
            if (mau == nen.Hop && (truc.Contains(q) || canh.Contains(q))) t.CachChonQuat += " Hộp này không có chữ, có thể là hộp kỹ thuật hoặc tủ chữa cháy âm tường.";
            return q;
        }

        static string TT_HkCauTrucChung(string he) { return "Trục này hệ " + he + " đã dùng: hai hệ phải đi hai ống riêng, soát hộp kỹ thuật có đủ chỗ cho cả hai ống không."; }

        /// Tên hệ cũ người dùng đã sửa tay mà có miệng nằm ở từ hai vùng khói của phan; "" = không có. tay: các hệ đã sửa tay của bản vẽ, đọc một lần.
        static string TT_HkTayNhieuVung(Database db, List<VungTd> phan, ref Dictionary<string, List<MiengHk>> tay, double[] g, double m)
        {
            if (tay == null)
            {
                tay = new Dictionary<string, List<MiengHk>>();
                List<ThamSo> ts = PhienHutKhoi.Ts; double[] goc = PhienHutKhoi.Goc;
                try
                {
                    using (Transaction tr = db.TransactionManager.StartTransaction())
                    {
                        PhienHutKhoi.Goc = g;
                        HashSet<string> dsTen = new HashSet<string>();
                        foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead)) dsTen.Add(TT_HkXd(TT_DocXData(tr.GetObject(id, OpenMode.ForRead) as Entity), "hkten"));
                        foreach (string ten in dsTen.Where(HeCuHk.LaMay).OrderBy(x => x, StringComparer.Ordinal))
                        {
                            PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); TT_HkDatO(Hk.Tim(PhienHutKhoi.Ts, "HK_TEN"), ten, NguonSo.Nhap);
                            ThoHk cu = TT_HkDoc(db, tr);
                            if (TT_HkSuaTay(db, tr, ten, cu, m)) tay[ten] = cu.Mieng;
                        }
                        tr.Commit();
                    }
                }
                finally { PhienHutKhoi.Ts = ts; PhienHutKhoi.Goc = goc; }
            }
            return tay.Where(p => phan.Count(v => p.Value.Exists(c => DungTuyenHk.TrongVung(v.V, c.X, c.Y))) > 1).Select(p => p.Key).FirstOrDefault() ?? "";
        }

        class TT_NetHk { public ObjectId Id; public string Ten, Hk; public double[] P; public int Cho; public Type Kieu; }

        /// Tên hệ của lượt này lấy theo hệ đang nằm trên chính mặt bằng đó (HeCuHk.Gan); hệ được copy sang chỗ khác thì phần trong cửa sổ đổi tên, bản kia không đụng. Trả các hệ cũ của mặt bằng đã quét mà lượt này không còn.
        static List<string> TT_HkNhanHeCu(Database db, List<HeTd> ds, List<TT_TangHk> khung, HashSet<int> hong, double[] h, double[] g, TT_GoHk go, List<string> luuY, double m)
        {
            Func<double[], double[], double> xa = (b, p) => Math.Sqrt(Math.Pow(Math.Max(0, Math.Max(b[0] - p[0], p[0] - b[2])), 2) + Math.Pow(Math.Max(0, Math.Max(b[1] - p[1], p[1] - b[3])), 2)) * m; // p: WCS, đơn vị bản vẽ
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<TT_NetHk> net = new List<TT_NetHk>();
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    Dictionary<string, string> xd = TT_DocXData(e);
                    string ten = TT_HkXd(xd, "hkten") != "" ? TT_HkXd(xd, "hkten") : TT_HkXd(xd, "hkphu");
                    if (ten == "" || ten == TT_HK_TONG || ten == TT_HK_MIEN) continue;
                    double[] p = xd.ContainsKey("hk") ? TT_HkTamKhoi(tr, e, xd, m) : e is Table ? new double[] { ((Table)e).Position.X * m, ((Table)e).Position.Y * m } : TT_HkTam(e, m);
                    if (p == null) continue;
                    p[0] /= m; p[1] /= m;
                    // Cửa sổ không có tên mặt bằng: khung là hộp bao từng cụm vùng, trục đặt quạt ở ngoài hộp
                    TT_TangHk t = e is Table || !TT_HkTrong(h, new Point2d(p[0], p[1])) ? null : khung.OrderBy(k => xa(k.H, p)).FirstOrDefault(k => k.Ten != "" || xa(k.H, p) <= TT_HK_GAN_TRUC);
                    net.Add(new TT_NetHk { Id = id, Ten = ten, Hk = TT_HkXd(xd, "hk"), P = p, Kieu = e.GetType(), Cho = t == null ? HeCuHk.NGOAI : t.So });
                }
                List<string> thua;
                List<DoiTenHk> doi = HeCuHk.Gan(ds, net.Where(n => n.Hk != "").Select(n => new DauHk { Ten = n.Ten, Quat = n.Hk == "quat", Mieng = n.Hk == "mieng", P = new double[] { n.P[0] * m - g[0], n.P[1] * m - g[1] },
                    Cho = hong.Contains(n.Cho) ? HeCuHk.NGOAI : n.Cho, Xa = hong.Contains(n.Cho) ? double.MaxValue : xa(h, n.P) }).ToList(), out thua);
                foreach (DoiTenHk d in doi)
                {
                    List<TT_NetHk> trong = net.FindAll(n => n.Ten == d.Cu && n.Cho == d.Cho), ngoai = net.FindAll(n => n.Ten == d.Cu && n.Cho != d.Cho);
                    TT_NetHk quat = trong.Find(n => n.Hk == "quat"); List<TT_NetHk> quatKia = ngoai.FindAll(n => n.Hk == "quat");
                    // Bảng nằm đâu cũng được, không theo mặt bằng: chỉ lấy khi bản kia cũng có một cái y chỗ đó so với quạt của nó (đã copy theo), không thì để lại cho bản kia
                    if (quat != null && quatKia.Count > 0)
                        trong.AddRange(ngoai.FindAll(n => n.Cho == HeCuHk.NGOAI && quatKia.TrueForAll(k => ngoai.Exists(b => b != n && b.Kieu == n.Kieu && Math.Max(Math.Abs(b.P[0] - k.P[0] - n.P[0] + quat.P[0]), Math.Abs(b.P[1] - k.P[1] - n.P[1] + quat.P[1])) * m <= 0.01))));
                    foreach (TT_NetHk n in trong)
                    {
                        Entity e = (Entity)tr.GetObject(n.Id, OpenMode.ForWrite, false, true);
                        Dictionary<string, string> xd = TT_DocXData(e);
                        foreach (string k in new string[] { "hkten", "hkphu" }) if (TT_HkXd(xd, k) == d.Cu) xd[k] = d.Moi;
                        TT_GhiXData(db, tr, e, xd);
                    }
                    foreach (TT_NetHk n in trong) n.Ten = d.Moi;
                    List<ThamSo> daGo; double[] cho; string khoaCu = PhienHutKhoi.DauBanVe + "|" + d.Cu, khoa = PhienHutKhoi.DauBanVe + "|" + d.Moi;
                    if (go.He.TryGetValue(d.Cu, out daGo)) go.He[d.Moi] = daGo;
                    if (ttHkQuatMay.TryGetValue(khoaCu, out cho)) ttHkQuatMay[khoa] = cho;
                    // Số đang nhớ theo tên cũ là của chính mặt bằng này: tên đó giờ thuộc bản kia, chưa tính
                    if (PhienHutKhoi.MoHe(d.Cu) && PhienHutKhoi.Vung.Count > 0 && TT_HkTrong(h, new Point2d((PhienHutKhoi.Vung[0].Bien[0][0] + PhienHutKhoi.Goc[0]) / m, (PhienHutKhoi.Vung[0].Bien[0][1] + PhienHutKhoi.Goc[1]) / m))) ttHkBoHe.Add(khoaCu);
                    if (!thua.Contains(d.Moi)) luuY.Add("Hệ " + d.Cu + " có hai bản trên bản vẽ (mặt bằng được copy): bản ở " + ToaDoGon(new Point2d(trong[0].P[0], trong[0].P[1])) + " trong cửa sổ này đổi tên thành " + d.Moi + "." + (daGo != null && daGo.Count > 0 ? " Số đã gõ của hệ theo sang (" + TT_HkKeGo(daGo) + "): sang tầng khác thì xem lại chiều dài ống ngoài mặt bằng." : ""));
                }
                foreach (HeTd t in ds)
                {
                    if (t.Lem) luuY.Add("Cửa sổ chỉ trùm một phần hệ " + t.Ten + ": máy tính, vẽ lại theo các vùng trong cửa sổ, phần ở ngoài không còn. Cần đủ thì quét lại trùm cả mặt bằng.");
                    if (go.He.ContainsKey(t.Ten)) continue;
                    foreach (string cu in net.Where(n => n.Hk == "mieng" && n.Ten != t.Ten && t.Vung.Exists(v => DungTuyenHk.TrongVung(v.V, n.P[0] * m - g[0], n.P[1] * m - g[1]))).Select(n => n.Ten).Distinct())
                        if (go.He.ContainsKey(cu) && go.He[cu].Count > 0) luuY.Add("Hệ " + t.Ten + " là hệ mới, phòng của nó trước ở hệ " + cu + ": số đã gõ ở đó không theo sang (" + TT_HkKeGo(go.He[cu]) + "), vẫn đúng thì gõ lại.");
                }
                tr.Commit();
                return thua;
            }
        }

        static List<ObjectId> TT_HkBang(Database db, string ten) { return TT_HkTim(db, ten).FindAll(id => id.ObjectClass.IsDerivedFrom(RXObject.GetClass(typeof(Table)))); }

        /// Mọi hình mang dấu của hệ ten.
        static List<ObjectId> TT_HkTim(Database db, string ten)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<ObjectId> kq = TT_HkTim(db, tr, ten, (e, xd) => true);
                tr.Commit();
                return kq;
            }
        }

        /// Hộp bao {x0, y0, x1, y1} của các hình đang hiện; hình không có hộp bao (nét vô hạn, block rỗng) thì bỏ.
        static List<double[]> TT_HkHopBao(Transaction tr, IEnumerable ids)
        {
            List<double[]> kq = new List<double[]>();
            foreach (ObjectId id in ids)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null) continue;
                LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                if (l.IsOff || l.IsFrozen) continue;
                try { Extents3d x = e.GeometricExtents; kq.Add(new double[] { x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y }); }
                catch (System.Exception) { }
            }
            return kq;
        }

        /// Góc trên trái của bảng kế tiếp trong hàng tạm dưới cửa sổ.
        static Point3d TT_HkGocBang(Database db, List<ObjectId> bang, double[] h, double m)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                double x = TT_HkHopBao(tr, bang).Select(b => b[2] + TT_HK_CACH_BANG / m).DefaultIfEmpty(h[0]).Max();
                tr.Commit();
                return new Point3d(x, h[1] - TT_HK_CACH_BANG / m, 0);
            }
        }

        /// Dời cả hàng bảng mới tới chỗ trống gần cửa sổ: không đè khung tên, bảng có sẵn, mặt bằng khác.
        static void TT_HkDoiBang(Database db, List<ObjectId> bang, double[] h, double m)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<double[]> b = TT_HkHopBao(tr, bang);
                if (b.Count == 0) return;
                double x0 = b.Min(p => p[0]), y0 = b.Min(p => p[1]);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
                double[] q = TongHopHk.ChoTrong(TT_HkHopBao(tr, ms.Cast<ObjectId>().Except(bang)), h, b.Max(p => p[2]) - x0, b.Max(p => p[3]) - y0, TT_HK_CACH_BANG / m);
                foreach (ObjectId id in bang) ((Entity)tr.GetObject(id, OpenMode.ForWrite)).TransformBy(Matrix3d.Displacement(new Vector3d(q[0] - x0, q[1] - y0, 0)));
                tr.Commit();
            }
        }

        /// Hệ máy vẽ mà lượt này không dùng nữa: xoá nét máy vẽ. Có nét người dùng tự vẽ hoặc đã sửa thì để nguyên cả hệ.
        static void TT_HkBoHe(Database db, string ten, TT_GoHk go, List<string> luuY, double m)
        {
            const string VI = "phòng của nó không phải hút, hoặc nay thuộc hệ khác"; List<ThamSo> daGo;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<ThamSo> ts = PhienHutKhoi.Ts;
                PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); TT_HkDatO(Hk.Tim(PhienHutKhoi.Ts, "HK_TEN"), ten, NguonSo.Nhap); // TT_HkDoc đọc hệ mang tên ở phiên
                bool tay = TT_HkSuaTay(db, tr, ten, TT_HkDoc(db, tr), m);
                PhienHutKhoi.Ts = ts;
                if (tay)
                {
                    luuY.Add("Hệ " + ten + " lượt này không dùng (" + VI + ") nhưng có nét người dùng tự vẽ hoặc đã sửa: máy để nguyên trên bản vẽ, không cần thì tự xoá.");
                    return;
                }
                if (TT_HkXoa(tr, TT_HkTim(db, tr, ten, (e, xd) => true)) > 0) luuY.Add("Đã xoá hệ " + ten + " của lượt trước: " + VI + "." + (go.He.TryGetValue(ten, out daGo) && daGo.Count > 0 ? " Số đã gõ cho hệ đó không còn dùng: " + TT_HkKeGo(daGo) + "." : ""));
                tr.Commit();
            }
            ttHkBoHe.Add(PhienHutKhoi.DauBanVe + "|" + ten);
        }

        /// Bảng tổng hợp trên bản vẽ có dòng của hệ ten.
        static bool TT_HkCoTrongTong(Database db, string ten)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                bool co = TT_HkTim(db, tr, TT_HK_TONG, delegate(Entity e, Dictionary<string, string> xd) { Table t = e as Table; return t != null && Enumerable.Range(0, t.Rows.Count).Any(i => t.Cells[i, 0].TextString == ten); }).Count > 0;
                tr.Commit();
                return co;
            }
        }

        /// "cua" (x0;y0;x1;y1, m) của bảng tổng hợp cũ và cửa sổ h chung nhau từ một nửa cửa sổ nhỏ hơn: hai bảng cùng nói về một chỗ. Hai mặt bằng cạnh nhau quét chờm mép thì mỗi bên một bảng.
        static bool TT_HkGiaoCua(string cua, double[] h, double m)
        {
            string[] s = cua.Split(';'); double[] c = new double[4];
            for (int i = 0; i < 4; i++) if (s.Length != 4 || !double.TryParse(s[i], NumberStyles.Float, CultureInfo.InvariantCulture, out c[i])) return false;
            double x = Math.Min(c[2], h[2] * m) - Math.Max(c[0], h[0] * m), y = Math.Min(c[3], h[3] * m) - Math.Max(c[1], h[1] * m);
            return x > 0 && y > 0 && x * y >= 0.5 * Math.Min((c[2] - c[0]) * (c[3] - c[1]), (h[2] - h[0]) * (h[3] - h[1]) * m * m);
        }

        /// Ghi trong từng phòng máy đã xét là không phải hút: lý do gọn. Còn số liệu phải xem lại thì ghi ở layer không in. Lượt sau quét cùng chỗ thì thay; conTangHong: có mặt bằng chưa xét được thì giữ chữ cũ nằm ngoài các vùng vừa xét.
        static void TT_HkVeMien(Database db, List<VungTd> vung, List<VungTd> chia, bool conTangHong, double[] h, List<string> luuY, double m)
        {
            List<VungTd> ds = vung.FindAll(v => !v.Bat && v.Hut == VungTd.KHONG && v.Ngan != ""), khoi = chia.FindAll(v => v.Khoi > 0);
            List<string> chat = new List<string>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_HkLop(db, tr);
                Func<Point3d, double[]> cucBo = p => new double[] { p.X * m - PhienHutKhoi.Goc[0], p.Y * m - PhienHutKhoi.Goc[1] };
                TT_HkXoa(tr, TT_HkTim(db, tr, TT_HK_MIEN, delegate(Entity e, Dictionary<string, string> xd)
                {
                    DBText t = e as DBText; Line l = e as Line;
                    if (t == null && l == null) return false;
                    Point3d cho = t != null ? t.AlignmentPoint : l.StartPoint + (l.EndPoint - l.StartPoint) / 2;
                    if (!TT_HkTrong(h, new Point2d(cho.X, cho.Y))) return false;
                    double[] p = conTangHong ? cucBo(cho) : null;
                    return p == null || vung.Exists(v => DungTuyenHk.TrongDaGiac(v.V.Bien, p[0], p[1]));
                }));
                if (ds.Count + khoi.Count > 0)
                {
                    List<double[]> chu = new List<double[]>();          // khung chữ có sẵn, m cục bộ
                    foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                    {
                        Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                        if (e == null || !(e is DBText || e is MText || khoi.Count > 0 && (e is Dimension || e.Layer == Hk.LOP_ONG || e.Layer == Hk.LOP_MIENG))) continue; // chữ vùng khói né cả ống, kích thước
                        Extents3d x; try { x = e.GeometricExtents; } catch (System.Exception) { continue; }
                        double[] a = cucBo(x.MinPoint), b = cucBo(x.MaxPoint);
                        if (TT_HkTrong(h, new Point2d(x.MinPoint.X, x.MinPoint.Y))) chu.Add(new double[] { a[0], a[1], b[0], b[1] });
                    }
                    ObjectId kieu = DamBaoKieuChu(db, tr);
                    double cao = TT_HkCaoChu();
                    if (khoi.Count > 0) TT_DamBaoLayerSoDo(db, tr, Hk.LOP_RANH, 3, LineWeight.LineWeight035, "DASHED");
                    foreach (double[] d in khoi.SelectMany(v => v.DuongCat))
                    {
                        Line l = new Line(TT_HkRa(d[0], d[1], m), TT_HkRa(d[2], d[3], m));
                        TT_HkThem(db, tr, l, Hk.LOP_RANH, TT_HkDau("hkphu", TT_HK_MIEN));
                        double mau = ((LinetypeTableRecord)tr.GetObject(((LayerTableRecord)tr.GetObject(l.LayerId, OpenMode.ForRead)).LinetypeObjectId, OpenMode.ForRead)).PatternLength * db.Ltscale;
                        if (mau > 0) l.LinetypeScale = (db.MsLtScale ? 0.015 : 6 * cao) / m / mau; // một nhịp nét đứt 15 mm trên giấy; MSLTSCALE = 1 thì AutoCAD tự nhân tỉ lệ in
                    }
                    foreach (VungTd v in ds.Concat(khoi))
                    {
                        KiemEsc();
                        string[] dong = v.Khoi > 0 ? new string[] { "VÙNG KHÓI K" + v.Khoi + " " + SoVn.Viet(v.V.A, 0) + " m²" } : new string[] { "KHÔNG HÚT KHÓI", v.Ngan, "(" + v.Dieu + ")" };
                        double w = dong.Max(s => HinhPhang.RongChu(s, cao)) / 2, c = (v.Khoi > 0 ? 2 : 0.8 + 0.5 * (dong.Length - 1) * 1.5) * cao; // tên vùng khói: chừa thêm một dòng trống trên, dưới
                        double[] p = TrinhBayHk.ChoTrongVung(v.V).Find(q => new double[] { -1, 0, 1 }.All(i => DungTuyenHk.TrongVung(v.V, q[0] + i * w, q[1] - c) && DungTuyenHk.TrongVung(v.V, q[0] + i * w, q[1] + c))
                            && !chu.Exists(k => q[0] - w < k[2] && q[0] + w > k[0] && q[1] - c < k[3] && q[1] + c > k[1]));
                        if (p == null && v.Khoi > 0) p = TrinhBayHk.ChoTrongVung(v.V)[0];
                        if (p == null) { chat.Add(v.Ten + " " + v.Ngan); continue; }
                        chu.Add(new double[] { p[0] - w, p[1] - c, p[0] + w, p[1] + c });
                        for (int i = 0; i < dong.Length; i++)
                        {
                            Point3d q = TT_HkRa(p[0], p[1] + ((dong.Length - 1) / 2.0 - i) * 1.5 * cao, m);
                            string lop = v.Khoi > 0 ? Hk.LOP_RANH : v.XemLai == "" ? Hk.LOP_NHAN : Hk.LOP_SOAT;
                            TT_HkThem(db, tr, TT_Chu(q.X, q.Y, dong[i], cao / m, 0, lop, kieu, TextHorizontalMode.TextCenter, TextVerticalMode.TextVerticalMid), lop, TT_HkDau("hkphu", TT_HK_MIEN));
                        }
                    }
                }
                tr.Commit();
            }
            if (chat.Count > 0) luuY.Add(chat.Count + " phòng không phải hút nhưng hẹp, không ghi được lý do trong phòng: " + string.Join("; ", chat.Take(8)) + (chat.Count > 8 ? "..." : "") + ".");
        }

        /// Bảng tổng hợp ở bên phải bảng của hệ cuối; lượt sau quét cùng chỗ thì thay bảng cũ, tại chỗ.
        static void TT_HkVeTong(Database db, List<TomTatHe> he, double[] h, List<ObjectId> bang, List<string> luuY, double m)
        {
            string cua = string.Join(";", h.Select(x => SoVn.Inv(x * m, 2)));
            Point3d moi = TT_HkGocBang(db, bang, h, m);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Func<List<ObjectId>> tim = () => TT_HkTim(db, tr, TT_HK_TONG, (e, xd) => TT_HkGiaoCua(TT_HkXd(xd, "cua"), h, m));
                List<Table> cu = tim().Select(id => (Table)tr.GetObject(id, OpenMode.ForRead)).ToList();
                Point3d goc = cu.Count > 0 ? cu[0].Position : moi;
                List<string> mat = cu.SelectMany(t => Enumerable.Range(0, t.Rows.Count).Select(i => t.Cells[i, 0].TextString)).Distinct().Where(s => HeCuHk.LaMay(s) && !he.Exists(x => x.Ten == s) && TT_HkTim(db, tr, s, (e, xd) => true).Count > 0).ToList();
                if (he.Count == 0 && mat.Count > 0) return;             // không có hệ nào để kê, hệ cũ còn trên bản vẽ: bảng cũ vẫn đúng
                if (mat.Count > 0) luuY.Add("Bảng tổng hợp mới chỉ kê các hệ trong cửa sổ vừa quét, không còn " + string.Join(", ", mat) + " như bảng cũ: cần một bảng chung thì quét trùm mọi mặt bằng.");
                TT_HkXoa(tr, tim());
                if (he.Count > 0)
                {
                    Dictionary<string, string> dau = TT_HkDau("hkphu", TT_HK_TONG);
                    dau["cua"] = cua;
                    TT_VeCacBang(db, tr, new List<BangKq> { TongHopHk.Bang(he, luuY) }, goc, TT_HkCaoChu() / m, "PCCC_TT_BANG", dau);
                    if (cu.Count == 0) bang.AddRange(tim());
                }
                tr.Commit();
            }
        }

        // ---------- thay block ----------

        static void TT_HkThayBlockTay()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            KiemDonVi(doc);
            PromptResult r = ed.GetString(new PromptStringOptions("\nVai trò của block (" + string.Join(", ", TT_HK_VAI_TRO) + "): "));
            if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, không đổi gì");
            string vt = r.StringResult.Trim().ToUpperInvariant(), bao;
            if (Array.IndexOf(TT_HK_VAI_TRO, vt) < 0) throw new System.Exception("không có vai trò \"" + vt + "\"");
            if (TT_HoiTu(ed, "Chọn block trên bản vẽ để thay, hay trả về block mẫu?", new string[] { "Chon", "Mau" }, "Chon") == "Mau") { TT_HkTraMau(vt); bao = "Đã trả " + vt + " về block mẫu."; }
            else
            {
                PromptSelectionOptions o = new PromptSelectionOptions();
                o.MessageForAdding = "\nChọn một block làm " + vt + ": ";
                o.SingleOnly = true;
                PromptSelectionResult s = ed.GetSelection(o, new SelectionFilter(new TypedValue[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
                if (s.Status != PromptStatus.OK) throw new System.Exception("chưa chọn block nào, không đổi gì");
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    bao = TT_HkThayBlock(db, tr, s.Value.GetObjectIds()[0], vt);
                    tr.Commit();
                }
            }
            int n;
            try { n = TT_HkVeLaiMoiHe(doc); }
            catch (System.Exception ex) { throw new System.Exception(bao + " Nhưng chưa vẽ lại đủ các hệ (" + ex.Message.Replace(", bản vẽ không đổi", "").TrimEnd('.') + "): mở từng hệ rồi bấm Vẽ kết quả", ex); }
            TT_HkTin = bao + (n > 0 ? "" : " Hình trên bản vẽ chưa đổi: hệ máy vẽ tự động thì bấm Tự động từ vùng, hệ quét tay thì bấm Quét mặt bằng rồi Vẽ kết quả.");
            ed.WriteMessage("\n[TKPCCC] " + TT_HkTin);
            TT_In(ed, "HK_BLOCK", "vai=" + vt + " ve_lai=" + n);
            TT_MoUi(Hk.MA);
        }

        /// Vẽ lại phần phụ của mọi hệ đang giữ (block mới hiện ra), xong mở lại hệ đang làm. Trả số hệ.
        static int TT_HkVeLaiMoiHe(Document doc)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienHutKhoi.Vung.Count == 0 || PhienHutKhoi.HeKhac() != "" || !TT_HkCungBanVe(doc)) return 0;
            string dang = PhienHutKhoi.TenHe();
            List<string> luuY = new List<string>(PhienHutKhoi.LuuY);
            PhienHutKhoi.LuuHe();
            List<string> ds = TT_HkDsHe();
            try
            {
                foreach (string ten in ds)
                {
                    KiemEsc();
                    PhienHutKhoi.MoHe(ten);
                    using (Transaction tr = db.TransactionManager.StartTransaction())
                    {
                        TT_HkVeLai(ed, db, tr, null, 0, false);
                        tr.Commit();
                    }
                    PhienHutKhoi.LuuHe();
                }
            }
            finally                                                     // Esc giữa chừng: vẫn về hệ đang mở, đủ lưu ý
            {
                PhienHutKhoi.MoHe(dang);
                foreach (string s in luuY) TT_HkNhac(s);
            }
            return ds.Count;
        }

        /// Ảnh PNG của block đang dùng cho một vai trò, cho bảng Thay block. ten = tên block; không có block ⇒ null.
        public static string TT_HkAnhBlock(Document doc, string vaiTro, out string ten)
        {
            ten = "";
            string d = Path.Combine(Path.GetTempPath(), "TKPCCC_HK_ANH"), f = Path.Combine(d, vaiTro + ".png");
            Directory.CreateDirectory(d);
            using (doc.LockDocument())
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction()) // không Commit: chỉ để xem, không chép block vào bản vẽ
            {
                ObjectId id = TT_HkBlock(doc.Database, tr, vaiTro);
                if (id.IsNull) return null;
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
                ten = b.Name;
                VeAnhBlock(tr, b, f, NenSang ? Gdi.Color.Black : Gdi.Color.White, MauLopBanVe());
            }
            return f;
        }
    }
}
