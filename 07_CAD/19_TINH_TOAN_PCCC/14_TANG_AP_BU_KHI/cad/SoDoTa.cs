// Phép tính 14 tăng áp – bù khí — sơ đồ nguyên lý dạng hình phẳng: trục đứng, quạt, miệng từng tầng, van, van xả áp, mức tầng, nhãn. File THUẦN. C# 5.
// Đơn vị: mm in với chữ cao 2,5; x sang phải, y lên. Phần CAD nhân (cao chữ thật / CHU) rồi gọi TT_VeHinhPhang như SoDoBom; ảnh PNG vẽ cùng hình. Cách vẽ theo hồ sơ mẫu:
// ống cấp nét đậm xanh dương, mũi tên đỏ đặc trên trục mỗi tầng, cỡ ống chữ dọc bên trái, miệng SAG + OBD bên phải, bảng quạt ba dòng, tên vùng ở dưới.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC.TinhToan.TangAp
{
    public static class SoDoTa
    {
        public const double CHU = 2.5;
        public const string LOP_ONG = "PCCC_TT_TA_ONG", LOP_MIENG = "PCCC_TT_TA_MIENG", LOP_CHU = "PCCC_TT_TA_CHU", LOP_TANG = "PCCC_TT_TA_TANG", LOP_QUAT = "PCCC_TT_TA_QUAT", LOP_VAN = "PCCC_TT_TA_VAN", LOP_VUNG = "PCCC_TT_TA_VUNG";
        const double CAO_TANG = 26, RONG_HE = 98, X_TRUC = 22, X_VUNG = 36, X_VUNG2 = 84, NHO = 2; // mm in; trục, hai mép vùng tăng áp tính từ mép trái cột của hệ

        class But
        {
            public readonly HinhPhang H = new HinhPhang();
            public void Lop(string ten, short mau, int net, bool dut) { H.Lop[ten] = new LopPhang { Mau = mau, Net = net, Dut = dut }; }
            public void Net(string lop, bool kin, bool to, params double[] p)
            {
                NetPhang n = new NetPhang { Lop = lop, Kin = kin, To = to };
                for (int i = 0; i + 1 < p.Length; i += 2) n.Dinh.Add(new double[] { p[i], p[i + 1], 0 });
                H.Net.Add(n);
            }
            public void Hop(string lop, double x0, double y0, double x1, double y1) { Net(lop, true, false, x0, y0, x1, y0, x1, y1, x0, y1); }
            public void Chu(string lop, double x, double y, double cao, int can, double goc, string chu) { H.Chu.Add(new ChuPhang { Lop = lop, U = x, V = y, Cao = cao, Can = can, Goc = goc, Chu = chu }); }
            /// Mũi tên đặc, đầu nhọn tại (x, y), hướng (dx, dy) đơn vị.
            public void Ten(string lop, double x, double y, double dx, double dy, double dai)
            {
                double bx = x - dx * dai, by = y - dy * dai, w = dai * 0.32;
                Net(lop, true, true, x, y, bx - dy * w, by + dx * w, bx + dy * w, by - dx * w);
            }
        }

        /// Mọi hệ cạnh nhau, chung mức tầng. Hệ có Loi bị bỏ qua.
        public static HinhPhang Tao(List<KqTa> he)
        {
            But b = new But();
            b.Lop(LOP_ONG, 5, 50, false); b.Lop(LOP_MIENG, 1, 18, false); b.Lop(LOP_CHU, 7, 18, false); b.Lop(LOP_TANG, 8, 13, true); b.Lop(LOP_QUAT, 3, 25, false); b.Lop(LOP_VAN, 4, 25, false); b.Lop(LOP_VUNG, 1, 13, true);
            he = he.FindAll(delegate(KqTa k) { return k.Loi.Count == 0; });
            List<string> tang = TangNha(he);
            if (he.Count == 0) return b.H;
            double rong = he.Count * RONG_HE, nhan = 0, dinh = tang.Count * CAO_TANG;
            foreach (string t in tang) nhan = Math.Max(nhan, HinhPhang.RongChu(TangTa.Ten(t), 3.5) + 6);
            for (int i = 0; i <= tang.Count; i++)
            {
                b.Net(LOP_TANG, false, false, -nhan, i * CAO_TANG, rong, i * CAO_TANG);
                b.Chu(LOP_CHU, -nhan + 1, i * CAO_TANG + 4, 3.5, -1, 0, i == tang.Count ? "MÁI" : TangTa.Ten(tang[i]));
            }
            for (int i = 0; i < he.Count; i++) Mot(b, he[i], tang, i * RONG_HE, dinh);
            // chữ tắt trên sơ đồ, một dòng dưới tên các hệ
            if (he.Exists(delegate(KqTa k) { return k.CoQuat; }))
                b.Chu(LOP_CHU, 1 - nhan, he.Exists(delegate(KqTa k) { return k.CoQuat && Hk.Chon(k.He.Ts, "TA_QUAT") == 1; }) ? -59 : -20, NHO, -1, 0, "SAG: miệng cấp gió. OBD: van chỉnh lưu lượng. M: van ngăn cháy có động cơ.");
            return b.H;
        }

        /// Tầng của mọi hệ, dưới lên: mức tầng trên sơ đồ, cũng là các tầng trục đứng đi qua khi tính cột áp.
        public static List<string> TangNha(List<KqTa> he)
        {
            List<string> tang = new List<string>();
            foreach (KqTa k in he) foreach (string t in k.Tang) if (!tang.Contains(t)) tang.Add(t);
            TangTa.Xep(tang);
            return tang;
        }

        static double Y(List<string> tang, string t) { return tang.IndexOf(t) * CAO_TANG; }

        static void Mot(But b, KqTa k, List<string> tang, double x0, double dinh)
        {
            double xv = x0 + X_VUNG, xv2 = x0 + X_VUNG2, duoi = Y(tang, k.Tang[0]), tren = Y(tang, k.Tang[k.Tang.Count - 1]) + CAO_TANG;
            bool trucThang = k.He.Loai == LoaiHe.BuongThang || k.He.Loai == LoaiHe.GiengThang, bu = k.He.Loai == LoaiHe.BuKhi;
            // vùng tăng áp: thang là một khoang suốt, khoang đệm mỗi tầng một khoang (nét ngang là mức tầng)
            b.Net(LOP_VUNG, false, false, xv, duoi, xv, tren); b.Net(LOP_VUNG, false, false, xv2, duoi, xv2, tren);
            bool quatDuoi = Hk.Chon(k.He.Ts, "TA_QUAT") == 1;
            double yTen = k.CoQuat && quatDuoi ? -46 : -7;
            b.Chu(LOP_CHU, (xv + xv2) / 2, yTen, 3.5, 0, 0, k.Ten().ToUpper());
            b.Chu(LOP_CHU, (xv + xv2) / 2, yTen - 6, CHU, 0, 0, ThamSoTa.TEN_LOAI[(int)k.He.Loai] + (trucThang || bu ? "" : ", D.10 " + TinhTa.Kieu(k).Diem));
            if (!k.CoQuat)
            {
                foreach (string t in k.Tang)
                {
                    double y = Y(tang, t) + 7;
                    b.Hop(LOP_MIENG, xv - 1, y - 3, xv + 1, y + 3); b.Net(LOP_ONG, false, false, xv - 12, y, xv - 1, y); b.Ten(LOP_MIENG, xv + 8, y, 1, 0, 4); b.Net(LOP_MIENG, false, false, xv + 1, y, xv + 4, y);
                    b.Chu(LOP_CHU, xv + 10, y + 5, CHU, -1, 0, "LỖ BÙ TỰ NHIÊN");
                    b.Chu(LOP_CHU, xv + 10, y, CHU, -1, 0, "A ≥ " + SoVn.VietGon(k.ALo, 3) + " m²");
                }
                return;
            }

            double xt = x0 + X_TRUC, yq = quatDuoi ? -14 : dinh + 14, chieu = quatDuoi ? 1 : -1;  // chieu: hướng khí trong trục
            Quat(b, k, x0, xt, yq, chieu);
            // trục tới miệng xa nhất
            double yCuoi = YNhanh(tang, k.TangMieng[k.TangMieng.Count - 1]);
            b.Net(LOP_ONG, false, false, xt, yq + chieu * 5, xt, yCuoi);
            for (int i = 0; i < k.TangMieng.Count; i++)
            {
                double y = YNhanh(tang, k.TangMieng[i]), yTruoc = i == 0 ? yq + chieu * 5 : YNhanh(tang, k.TangMieng[i - 1]), ym = (y + yTruoc) / 2;
                b.Ten(LOP_MIENG, xt, ym + chieu * 2.5, 0, chieu, 5);
                b.Chu(LOP_CHU, xt - 4, ym, CHU, 0, Math.PI / 2, Hk.VietCo(k.Rong, k.Cao));
                Nhanh(b, k, xt, xv, y);
            }
            double go = Hk.So(k.He.Ts, "TA_AVAN");
            if (bu || double.IsNaN(k.AVan)) return;
            // van xả áp ở vách phía phải: thang một chỗ ở tầng trên cùng, khoang đệm mỗi tầng một van
            foreach (string t in trucThang ? new List<string> { k.Tang[k.Tang.Count - 1] } : k.TangMieng)
            {
                TangDem d = k.Dem.Find(delegate(TangDem x) { return x.Khoa == t; });
                double y = Y(tang, t) + 7, van = !double.IsNaN(go) ? go : d == null ? k.AVan : d.AVan;
                if (!(van > 0)) continue;                               // tầng rò đủ, không lắp van
                b.Hop(LOP_VAN, xv2 - 1.5, y - 3, xv2 + 1.5, y + 3); b.Net(LOP_VAN, false, false, xv2 - 1.5, y - 3, xv2 + 1.5, y + 3);
                b.Net(LOP_VAN, false, false, xv2 + 1.5, y, xv2 + 5, y); b.Ten(LOP_VAN, xv2 + 9, y, 1, 0, 4);
                b.Chu(LOP_CHU, xv2 - 2.5, y - 1.7, NHO, 1, 0, "VAN XẢ ÁP"); b.Chu(LOP_CHU, xv2 - 2.5, y - 4.9, NHO, 1, 0, SoVn.VietGon(van, 3) + " m²");
            }
        }
        static double YNhanh(List<string> tang, string t) { return Y(tang, t) + 16; }

        static void Nhanh(But b, KqTa k, double xt, double xv, double y)
        {
            bool dem = k.He.Loai == LoaiHe.KhoangDem || k.He.Loai == LoaiHe.BuKhi;
            b.Net(LOP_ONG, false, false, xt, y, xv, y);
            b.Chu(LOP_CHU, xt + 1, y - 3, NHO, -1, 0, Hk.VietCo(k.RongNhanh, k.CaoNhanh)); b.Chu(LOP_CHU, xt + 1, y - 6, NHO, -1, 0, TinhTa.EiOng(k));
            if (dem) { b.Hop(LOP_VAN, xt + 5, y - 1.2, xt + 9, y + 1.2); b.Net(LOP_VAN, false, false, xt + 5, y - 1.2, xt + 9, y + 1.2); b.Net(LOP_VAN, false, false, xt + 7, y + 1.2, xt + 7, y + 3); b.Hop(LOP_VAN, xt + 5, y + 3, xt + 9, y + 6.6); b.Chu(LOP_VAN, xt + 7, y + 4.8, NHO, 0, 0, "M"); }
            // miệng: hộp + ba mũi tên thổi vào vùng
            b.Hop(LOP_MIENG, xv, y - 4, xv + 2.5, y + 4); b.Net(LOP_MIENG, false, false, xv + 3.2, y - 4.6, xv + 3.2, y + 4.6);
            foreach (double d in new double[] { -2.6, 0, 2.6 }) b.Ten(LOP_MIENG, xv + 6.4, y + d, 1, 0, 2.4);
            string so = k.MiengTang > 1 ? k.MiengTang + " x " : "";
            b.Chu(LOP_CHU, xv + 8.5, y + 3.4, NHO, -1, 0, so + "SAG " + Hk.VietCo(k.RongMieng, k.CaoMieng) + " + OBD");
            b.Chu(LOP_CHU, xv + 8.5, y, NHO, -1, 0, (k.MiengTang > 1 ? "mỗi miệng " : "") + SoVn.Viet(k.QMieng, 0) + " m³/h");
            if (dem && k.TangMieng.Count > 1) b.Chu(LOP_CHU, xv + 8.5, y - 3.4, NHO, -1, 0, "mở khi cháy tầng này");
        }

        // Quạt trục, louver lấy gió có lưới, bảng ba dòng như hồ sơ mẫu.
        static void Quat(But b, KqTa k, double x0, double xt, double y, double chieu)
        {
            double yn = y - chieu * 5;                                  // phía hút
            b.Hop(LOP_QUAT, xt - 5, y - 5, xt + 5, y + 5);
            b.Net(LOP_QUAT, true, true, xt, y, xt - 4, y + 1.6, xt - 4, y - 1.6); b.Net(LOP_QUAT, true, true, xt, y, xt + 4, y + 1.6, xt + 4, y - 1.6);
            b.Net(LOP_ONG, false, false, xt, yn, xt, yn - chieu * 4);
            b.Net(LOP_ONG, true, false, xt - 4, yn - chieu * 9, xt + 4, yn - chieu * 9, xt, yn - chieu * 4);
            b.Net(LOP_ONG, false, false, xt, yn - chieu * 9, xt, yn - chieu * 16); b.Ten(LOP_MIENG, xt, yn - chieu * 10, 0, chieu, 5);
            b.Chu(LOP_CHU, xt - 3, yn - chieu * 14, NHO, 1, 0, "LẤY GIÓ");
            double x = xt + 10, w = x0 + RONG_HE - 4 - x, h = 5.5, yb = y + 1.5 * h;
            string[] o = { "QUẠT " + (k.He.Loai == LoaiHe.BuKhi ? "BÙ KHÍ " : "TĂNG ÁP ") + k.Ten().ToUpper(), "LL: " + SoVn.Viet(k.QQuat, 0) + " M³/H", "P: " + SoVn.VietGon(k.HChon, 1) + " PA" };
            for (int i = 0; i < 3; i++)
            {
                b.Hop(LOP_MIENG, x, yb - (i + 1) * h, x + w, yb - i * h);
                double cao = Math.Min(CHU, CHU * (w - 2) / HinhPhang.RongChu(o[i], CHU));
                b.Chu(LOP_CHU, x + w / 2, yb - (i + 0.5) * h, cao, 0, 0, o[i]);
            }
            b.Net(LOP_MIENG, false, false, xt + 5, y, x, y); b.Ten(LOP_MIENG, xt + 5, y, -1, 0, 3);
        }
    }
}
