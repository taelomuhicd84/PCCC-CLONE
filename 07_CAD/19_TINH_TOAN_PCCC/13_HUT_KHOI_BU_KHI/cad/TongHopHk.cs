// Phép tính 13 hút khói — bảng tổng hợp các hệ của lượt tự động và JSON ngắn cho lệnh, thao tác spec. File THUẦN. C# 5.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class TongHopHk
    {
        /// chung: lưu ý của cả lượt, một dòng cuối, trải hết bề ngang bảng.
        public static BangKq Bang(List<TomTatHe> he, List<string> chung)
        {
            BangKq b = new BangKq();
            b.Ten = "TỔNG HỢP HÚT KHÓI";
            b.Cot = new string[] { "Hệ", "Số vùng", "Q (m³/h)", "H cần (Pa)", "Cỡ ống chính (mm)", "Công suất (kW)", "Số miệng", "Kết luận", "Cảnh báo" };
            foreach (TomTatHe t in he)
                b.Them(Muc(t), t.Ten, t.SoVung.ToString(), SoVn.Viet(t.Q, 0), SoVn.Viet(Tren(t.H), 1), t.Co.Length > 0 ? t.Co : "—", SoVn.Viet(t.Kw, 2), t.SoMieng > 0 ? t.SoMieng.ToString() : "—", t.KetLuan, string.Join(" ", t.CanhBao.ToArray()));
            if (chung.Count > 0) b.Them(MucDat.ThongTin, "Chung", string.Join(" ", chung.ToArray()));
            return b;
        }

        /// H cần làm tròn lên 0,1 Pa như trang và phần kiểm tra: gõ đúng số in ra là đạt.
        static double Tren(double h) { return Math.Ceiling(h * 10 - 1e-6) / 10; }

        static MucDat Muc(TomTatHe t)
        {
            if (double.IsNaN(t.H) || t.KetLuan.StartsWith(SoTinh.ChuMuc(MucDat.KhongDat), StringComparison.Ordinal)) return MucDat.KhongDat;
            return t.CanhBao.Count > 0 || t.KetLuan.StartsWith(SoTinh.ChuMuc(MucDat.CanhBao), StringComparison.Ordinal) ? MucDat.CanhBao : MucDat.Dat;
        }

        /// {"he": [...], "vung": vùng phải hút, cần xem lại hoặc đang bật, "khong_hut": tên các vùng còn lại}. Trị chưa có là null.
        public static string Json(List<TomTatHe> he, List<VungTd> vung)
        {
            List<object> h = new List<object>(), v = new List<object>(); List<string> khong = new List<string>();
            foreach (TomTatHe t in he)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["ten"] = t.Ten; o["q"] = So(t.Q, 0); o["h"] = So(Tren(t.H), 1); o["kw"] = So(t.Kw, 2); o["so_vung"] = t.SoVung; o["so_mieng"] = t.SoMieng;
                o["co"] = t.Co; o["ket_luan"] = t.KetLuan; o["html"] = t.Html; o["xlsx"] = t.Xlsx; o["canh_bao"] = t.CanhBao;
                if (t.SoQuat > 0) { o["kieu"] = "mai"; o["so_quat"] = t.SoQuat; o["q_quat"] = t.QQuat; }
                h.Add(o);
            }
            foreach (VungTd t in vung)
            {
                if (t.Hut == VungTd.KHONG && !t.Bat && t.XemLai.Length == 0) { khong.Add(t.Ten); continue; }
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["ten"] = t.Ten; o["tang"] = t.Tang; o["a"] = So(t.V.A, 2); o["hut"] = t.Hut; o["bat"] = t.Bat; o["dieu"] = t.Dieu; o["ly_do"] = t.LyDo; o["xem_lai"] = t.XemLai;
                v.Add(o);
            }
            Dictionary<string, object> kq = new Dictionary<string, object>();
            kq["he"] = h; kq["vung"] = v; kq["khong_hut"] = khong;
            return DocJson.Viet(kq);
        }

        /// Góc trái dưới của chỗ trống cho khối bảng rong x cao quanh cửa sổ quét: thử dưới, phải, trên, trái, mỗi phía đẩy xa dần tới khi không đè vật nào; lấy phía phải đẩy ít nhất. vat, cua: {x0, y0, x1, y1}.
        public static double[] ChoTrong(List<double[]> vat, double[] cua, double rong, double cao, double cach)
        {
            double[] kq = null; double it = double.MaxValue;
            for (int phia = 0; phia < 4; phia++)
            {
                double x = phia == 1 ? cua[2] + cach : phia == 3 ? cua[0] - cach - rong : cua[0], y = phia == 0 ? cua[1] - cach - cao : phia == 2 ? cua[3] + cach : cua[3] - cao, x0 = x, y0 = y;
                while (true)
                {
                    List<double[]> de = vat.FindAll(delegate(double[] v) { return v[0] < x + rong && v[2] > x && v[1] < y + cao && v[3] > y; });
                    if (de.Count == 0) break;
                    foreach (double[] v in de)
                        if (phia == 0) y = Math.Min(y, v[1] - cach - cao); else if (phia == 1) x = Math.Max(x, v[2] + cach); else if (phia == 2) y = Math.Max(y, v[3] + cach); else x = Math.Min(x, v[0] - cach - rong);
                }
                double xa = Math.Abs(x - x0) + Math.Abs(y - y0);
                if (xa < it - 1e-9) { it = xa; kq = new double[] { x, y }; }
            }
            return kq;
        }

        static object So(double x, int soLe) { return double.IsNaN(x) ? null : (object)Math.Round(x, soLe, MidpointRounding.AwayFromZero); }
    }
}
