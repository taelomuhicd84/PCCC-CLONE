// LoiTs.cs — chép lõi web 04_BACKEND/shared/src/thuy_luc.ts (F1–F19, khảo sát F mục 1.4) sang C# 5: chế độ TÍNH NHANH (mẫu Excel).
// SuaR4 = false: ĐÚNG như TS (15 ca vàng khớp 1e-6), trừ số mét PB_m / H bơm: 1 MPa = 100 m (người dùng chốt 18/12, web 101,972), và Q ngoài nhà chỉ tới đây khi TS_NGOAI_DIEN = Có (ThamSoTs.DocVao; web luôn cộng). SuaR4 = true: sửa L2–L6 + chọn số đầu Ω theo bố trí + bể theo Bảng 1 + không cộng P_van (mục 4.11).
// Bảng số (Bảng 1, 3, B.2 khí–nước, B.3, Kp vòi, đổi K) đọc qua Bang7336 (JSON nguyên văn). Chuỗi cảnh báo giữ NGUYÊN chữ TS, số InvariantCulture.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class LoiTs
    {
        // Ngưỡng quy chuẩn đọc từ JSON "nguong" (W6, mỗi khoá có nguon + nguyen_van), không viết cứng:
        //   v_max B.1.9 (7336:543) · p_bdk_max B.3.14 (:874) · p_dau_max 5.1.4 (:244) · cuc_bo_ti_le B.3.13 (:872) · kc_dau_min 5.2.22 (:358) · t_ngoai_nha_h H.1.3.3 (PL H:101)
        static double V_MAX { get { return Bang7336.Nguong("v_max"); } }
        static double PB_MAX { get { return Bang7336.Nguong("p_bdk_max"); } }
        static double P1_MAX { get { return Bang7336.Nguong("p_dau_max"); } }
        static double CUC_BO { get { return Bang7336.Nguong("cuc_bo_ti_le"); } }
        static double KHOANG_MIN { get { return Bang7336.Nguong("kc_dau_min"); } }
        internal static double T_NGOAI_H { get { return Bang7336.Nguong("t_ngoai_nha_h"); } } // chỉ khi SuaR4
        // Hằng KHÔNG phải trị số quy chuẩn (giữ như lõi TS):
        const double P1_MIN = 0.05;     // Hmin 5 m.c.n theo catalogue hãng — CHƯA CÓ NGUYÊN VĂN văn bản (như TS)
        const double M_MPA = TriSoTl.M_MPA;   // 1 MPa = 100 m (người dùng chốt 18/12, 9.3 #5, như chế độ bản vẽ); lõi web 101,972 ⇒ PB_m, H bơm lệch web ≈ 2 %
        internal const double Q_TIA_H6_MD = 2.5; // q tối thiểu 1 tia Bảng H.5/H.6 mặc định — quy tắc người dùng 01/11 (như TS)
        const double L_VOI_MD = 20;     // cuộn vòi mặc định — quy tắc người dùng 29/10 (như TS)
        internal const double T_NGOAI_H_TS = 2;  // lõi TS (Excel mẫu): ngoài nhà 2 h — chỉ khi SuaR4 = false
        internal const double T_PHUT_MD = 60;    // bể khi không tra được nhóm (như TS: 60 phút)
        // Điểm kiểm đường đặc tính bơm (tập huấn C07 tr.37) — CHƯA CÓ NGUYÊN VĂN văn bản; chỉ hiện ở chế độ tính nhanh như web
        const double BOM_Q150 = 1.5, BOM_H65 = 0.65, BOM_H140 = 1.4;

        static readonly CultureInfo IV = CultureInfo.InvariantCulture;
        static string F(double x, int le) { return x.ToString("F" + le, IV); }      // = toFixed(le)
        static string Js(double x) { return x.ToString("R", IV); }                   // = `${x}` của JS (số thường gặp)
        static double Z0(double x) { return double.IsNaN(x) ? 0 : x; }               // = (x ?? 0)
        static bool Rong(List<TsDoan> ds) { return ds == null || ds.Count == 0; }

        // ===== F1 =====
        public static ThongSoBang ThongSoNhom(string nhom, double caoPhong)
        {
            string ma = nhom == null ? "" : nhom.Trim();
            ThongSoBang b1 = ma == "" ? null : Bang7336.TraNhom(ma, double.NaN, double.NaN);
            bool coNuoc = b1 != null && b1.Loi == "" && !double.IsNaN(b1.I) && Bang7336.MaNhom(ma) == ma;
            if (!coNuoc) throw new Exception("Nhóm " + nhom + " chưa có trong bảng (chỉ 1, 2, 3, 4.1)");
            ThongSoBang ts = Bang7336.TraNhom(ma, caoPhong, double.NaN);
            if (ts.Loi != "") throw new Exception("Phòng cao trên 20 m: ngoài phạm vi Bảng 3");
            ts.CanCu = ts.CanCu.StartsWith("TCVN 7336:2021 Bảng 3") ? "TCVN 7336 Bảng 3" : "TCVN 7336 Bảng 1";
            return ts;
        }

        // Ω_max 12/9 không có trong Bảng 1 TCVN 7336 (chuỗi TS giữ nguyên khi SuaR4 = false để khớp ca vàng)
        public const string CC_OMEGA = "quy tắc người dùng 05/11, tập huấn C07 — CHƯA CÓ NGUYÊN VĂN TCVN";

        // ===== F2 ===== (JS parseFloat(nhom) < 4 ? 12 : 9 — tập huấn C07 tr.21, CHƯA CÓ NGUYÊN VĂN TCVN)
        public static double OmegaMax(string nhom)
        {
            Match m = Regex.Match(nhom ?? "", @"^\s*[+-]?(\d+(\.\d*)?|\.\d+)");
            if (!m.Success) return 9;
            double x = double.Parse(m.Value.Trim(), IV);
            return x < 4 ? 12 : 9;
        }
        static double OmegaMaxRegex(string nhom) // như TS tinhThuyLuc / chonSoDau: /nhóm\s*[123](?!\d)/i
        {
            return Regex.IsMatch(nhom ?? "", @"nhóm\s*[123](?!\d)", RegexOptions.IgnoreCase) ? 12 : 9;
        }
        static double OmegaMaxMa(string nhom) // SuaR4: nhận cả "3", "Nhóm 3", "4.1"
        {
            string ma = Bang7336.MaNhom(nhom);
            double x;
            if (!double.TryParse(ma, NumberStyles.Float, IV, out x)) return 9;
            return x < 4 ? 12 : 9;
        }

        // ===== F3 =====
        public static List<string> KiemBoTri(string nhom, double an, double ad, double amax)
        {
            if (double.IsNaN(amax))
            {
                ThongSoBang t = Bang7336.TraNhom(nhom, double.NaN, double.NaN);
                amax = double.IsNaN(t.LMax) ? 3 : t.LMax;
            }
            List<string> loi = new List<string>();
            double lon = Math.Max(an, ad), nho = Math.Min(an, ad);
            if (lon > amax) loi.Add("Khoảng cách đầu phun " + Js(lon) + " m > amax " + Js(amax) + " m (Bảng 1)");
            if (nho < KHOANG_MIN) loi.Add("Khoảng cách đầu phun " + Js(nho) + " m < 1,5 m (5.2.22)");
            if (an * ad > OmegaMax(nhom) + 1e-9) loi.Add("Ω = " + F(an * ad, 2) + " m2 > " + Js(OmegaMax(nhom)) + " m2 cho nhóm " + nhom);
            return loi;
        }

        // ===== F4–F7 =====
        public static double KTuGpm(double kGpm) { return Bang7336.DoiK(kGpm, "gpm"); }

        public static double Kt(TsDoan d)
        {
            double v = d.Kt;
            if (double.IsNaN(v))
            {
                HangB2 h = Bang7336.OngMacDinh("khi_nuoc", d.Dn);
                v = h == null ? double.NaN : h.Kt;
            }
            if (double.IsNaN(v) || v == 0) throw new Exception("Không có KT cho DN" + d.Dn + ": ghi kt vào đoạn ống");
            return v;
        }
        public static double TonThat(double q, TsDoan d) { return q * q * d.L / (100 * Kt(d)); } // B.2.5
        static double DTrongKhiNuoc(int dn)
        {
            HangB2 h = Bang7336.OngMacDinh("khi_nuoc", dn);
            return h == null ? dn : h.DTrong();
        }
        static double VanTocD(double q, double dMm) { return 4 * q / 1000 / (Math.PI * Math.Pow(dMm / 1000, 2)); }
        public static double VanToc(double q, int dn) { return VanTocD(q, DTrongKhiNuoc(dn)); }
        public static double VanToc(double q, TsDoan d, bool suaR4)
        {
            if (suaR4 && !double.IsNaN(d.D) && d.D > 0) return VanTocD(q, d.D);
            return VanToc(q, d.Dn);
        }

        // ===== F8 =====
        public static double[] Nhanh(double k, double p1, List<TsDoan> doan, out double[] q)
        {
            double P = p1, Q = 0;
            q = new double[doan == null ? 0 : doan.Count];
            for (int i = 0; i < q.Length; i++)
            {
                double qi = k * Math.Sqrt(P); q[i] = qi; Q += qi; P += TonThat(Q, doan[i]);
            }
            return new double[] { P, Q };
        }

        // ===== F9, F10 =====
        static bool GiongNhau(List<TsDoan> a, List<TsDoan> b)
        {
            int na = a == null ? 0 : a.Count, nb = b == null ? 0 : b.Count;
            if (na != nb) return false;
            for (int i = 0; i < na; i++)
            {
                if (a[i].Dn != b[i].Dn || !(Math.Abs(a[i].L - b[i].L) < 0.05)) return false;
                bool nanA = double.IsNaN(a[i].Kt), nanB = double.IsNaN(b[i].Kt);
                if (nanA != nanB || (!nanA && a[i].Kt != b[i].Kt)) return false;
            }
            return true;
        }
        static string LyDoMang(TsSoLieu sl)
        {
            return !string.IsNullOrEmpty(sl.Mang) ? "mạng: theo số liệu (" + (sl.Mang == "cut" ? "mạch cụt" : "mạch vòng") + ")"
                                                  : "mạng: không ghi, mặc định mạch vòng như Excel mẫu";
        }
        public static TsNhanDien NhanDienMang(TsSoLieu sl)
        {
            TsNhanDien nd = new TsNhanDien();
            nd.Mang = string.IsNullOrEmpty(sl.Mang) ? "vong" : sl.Mang;
            if (sl.MotPhia)
            {
                nd.DoiXung = false; nd.MotPhia = true;
                nd.LyDo.Add("nhánh một phía: đầu phun chỉ ở một bên ống phân phối, Q hàng = Q nhánh");
                nd.LyDo.Add(LyDoMang(sl));
                return nd;
            }
            if (sl.DoiXung.HasValue) { nd.DoiXung = sl.DoiXung.Value; nd.LyDo.Add("đối xứng: theo số liệu ghi"); }
            else if (sl.DoiXungChu != null)
            {
                nd.DoiXung = Regex.IsMatch(sl.DoiXungChu.Trim(), "^đối xứng", RegexOptions.IgnoreCase);
                nd.LyDo.Add("đối xứng: theo ô \"" + sl.DoiXungChu + "\"");
            }
            else if (Rong(sl.NhanhPhai)) { nd.DoiXung = true; nd.LyDo.Add("đối xứng: chỉ có nhánh trái, coi nhánh phải giống hệt"); }
            else
            {
                nd.DoiXung = GiongNhau(sl.NhanhTrai, sl.NhanhPhai);
                nd.LyDo.Add(nd.DoiXung ? "đối xứng: hai nhánh cùng số đầu, cùng DN và chiều dài" : "không đối xứng: hai nhánh khác số đầu, DN hoặc chiều dài");
            }
            nd.LyDo.Add(LyDoMang(sl));
            return nd;
        }

        // ===== F11: một hàng =====
        class KqHang
        {
            public double PA, QI, Bp;
            public double[] qT, qP; public double PT, QT, PP = double.NaN, QP; // nhánh trái / phải chưa điều chỉnh
            public bool Mot, Dx; public List<TsDoan> Trai, Phai;
        }
        static KqHang HangNhanh(double k, double p1, List<TsDoan> trai, List<TsDoan> phai, bool motPhia, bool doiXung)
        {
            KqHang h = new KqHang(); h.Mot = motPhia; h.Dx = doiXung; h.Trai = trai; h.Phai = phai;
            double[] t = Nhanh(k, p1, trai, out h.qT);
            h.PT = t[0]; h.QT = t[1];
            h.PA = t[0]; h.QI = motPhia ? t[1] : 2 * t[1];
            if (!doiXung && !motPhia)
            {
                if (Rong(phai)) throw new Exception("Số liệu ghi không đối xứng nhưng thiếu nhánh phải: nhập nhánh phải, hoặc chọn đối xứng / một phía");
                double[] ph = Nhanh(k, p1, phai, out h.qP);
                h.PP = ph[0]; h.QP = ph[1];
                h.PA = Math.Max(t[0], ph[0]);
                h.QI = t[1] * Math.Sqrt(h.PA / t[0]) + ph[1] * Math.Sqrt(h.PA / ph[0]);
            }
            h.Bp = h.QI * h.QI / h.PA;
            return h;
        }
        static KqHang HangTu(double k, double p1, TsHang c, bool mot)
        {
            return HangNhanh(k, p1, c.Trai, c.Phai, mot, !mot && GiongNhau(c.Trai, c.Phai));
        }

        // ===== F12 =====
        public static TsKetQua TinhThuyLuc(TsSoLieu sl)
        {
            if (sl == null) throw new Exception("Chưa có số liệu thủy lực");
            bool sua = sl.SuaR4;
            double K = !double.IsNaN(sl.K) ? sl.K : KTuGpm(sl.KGpm);
            if (!(K > 0)) throw new Exception("Thiếu K hoặc K_gpm");
            if (!(sl.Q1 > 0)) throw new Exception("Thiếu q1 (lưu lượng đầu chủ đạo, l/s)");
            if (Rong(sl.NhanhTrai)) throw new Exception("Thiếu nhánh trái (các đoạn từ đầu chủ đạo tới nút ống chính)");
            List<TsDoan> oc = sl.OngChinh ?? new List<TsDoan>();
            double P1 = Math.Pow(sl.Q1 / K, 2);
            TsNhanDien nd = NhanDienMang(sl);

            // hàng I (L2/L5 khi SuaR4: ống chính rỗng + có hàng cuối ⇒ hàng I là hàng cuối thiếu đầu)
            KqHang h0;
            if (sua && oc.Count == 0 && sl.HangCuoi != null)
                h0 = HangTu(K, P1, sl.HangCuoi, nd.MotPhia || Rong(sl.HangCuoi.Phai));
            else
                h0 = HangNhanh(K, P1, sl.NhanhTrai, sl.NhanhPhai, nd.MotPhia, nd.DoiXung);
            double PA = h0.PA, QI = h0.QI, Bp = h0.Bp;

            Dictionary<int, KqHang> rieng = new Dictionary<int, KqHang>();
            if (sl.HangRieng != null)
                foreach (TsHang c in sl.HangRieng) if (c != null) rieng[c.ChiSo] = HangTu(K, P1, c, Rong(c.Phai));
            int cuoi = oc.Count - 1;
            if (sl.HangCuoi != null) rieng[cuoi] = HangTu(K, P1, sl.HangCuoi, nd.MotPhia || Rong(sl.HangCuoi.Phai));
            double Bc = rieng.ContainsKey(cuoi) ? rieng[cuoi].Bp : Bp;

            TsKetQua kq = new TsKetQua();
            double Q = QI, P = PA;
            kq.Hang.Add(new double[] { QI, PA });
            double[] dpOc = new double[oc.Count];
            for (int i = 0; i < oc.Count; i++)
            {
                dpOc[i] = TonThat(Q, oc[i]); P += dpOc[i];
                Q += Math.Sqrt((rieng.ContainsKey(i) ? rieng[i].Bp : Bp) * P);     // B.2.10.10–13
                kq.Hang.Add(new double[] { Q, P });
            }
            double Qsp = Q, Pvung = P;

            TsHong h = sl.Hong != null ? HongMacDinh(sl.Hong, double.NaN) : null;
            double QVT = h != null ? h.SoTia * h.QTia : 0;
            double PVT = h != null ? h.PLang + (h.LVoi * h.QTia * h.QTia * h.Kp + (Z0(h.A1) * Z0(h.L1) + Z0(h.A2) * Z0(h.L2)) * h.QTia * h.QTia) / 100 : 0;
            double Qcap = Qsp + (sl.VtRieng ? 0 : QVT);
            P = Pvung;
            List<TsDoan> vong = sl.Vong ?? new List<TsDoan>();
            double[] qVong = new double[vong.Count], dpVong = new double[vong.Count], pVong = new double[vong.Count];
            for (int i = 0; i < vong.Count; i++)
            {
                qVong[i] = (sl.Mang == "cut" || vong[i].Ca) ? Qcap : Qcap / 2;   // B.2.12: mỗi nửa vòng 50 %
                dpVong[i] = TonThat(qVong[i], vong[i]); P += dpVong[i];
                if (i == 0 && !sl.VtRieng) P = Math.Max(P, PVT);                // họng song song: lấy max, không cộng
                pVong[i] = P;
            }
            if (vong.Count == 0 && !sl.VtRieng) P = Math.Max(P, PVT);
            double PJ = P;
            double pVan = sua ? (sl.CongPVan ? Z0(sl.PVan) : 0) : Z0(sl.PVan);
            double PB = PJ + CUC_BO * (PJ - P1) + pVan + sl.Z - Z0(sl.PH);      // B.3.9 + B.3.13
            double qMin1 = h != null ? (double.IsNaN(h.QTiaH6) ? Q_TIA_H6_MD : h.QTiaH6) : 0;
            double QHR6 = h != null ? h.SoTia * qMin1 : 0;
            double Qn = Z0(sl.QNgoai);
            double Qbom = Math.Max(Qsp + QVT, sl.QMin + QHR6 + Qn);   // TS (SuaR4 = false): Qn chỉ ở nhánh sau

            string cbBe = null;
            double be;
            if (!sua) be = Qbom * 3.6 + Qn * T_NGOAI_H_TS * 3.6;
            else
            {
                // SuaR4: bơm chung = tổng từng hệ (B.3.8, QCVN 10 H.1.5.3) như HongBom; bể trong nhà theo QbomTrong, KHÔNG trừ Qn
                double QbomTrong = Math.Max(Qsp + QVT, sl.QMin + QHR6);
                Qbom = QbomTrong + Qn;
                double t = TPhutNhom(sl.Nhom);
                if (double.IsNaN(t))
                {
                    t = T_PHUT_MD;
                    cbBe = "Không tra được thời gian phun theo nhóm \"" + sl.Nhom + "\" (Bảng 1, B.3.15): tạm t = 60 phút cho thể tích bể";
                }
                be = 3.6 * (t / 60) * QbomTrong + 3.6 * T_NGOAI_H * Qn;          // B.3.15 + QCVN 10 H.1.3.3
            }

            // ----- vận tốc + dòng đoạn -----
            double vMax = 0;
            List<TsDoan> tr = h0.Trai;
            double fT = (!h0.Dx && !h0.Mot) ? Math.Sqrt(h0.PA / h0.PT) : 1;   // hệ số điều chỉnh nhánh trái (B.2.11.3)
            double cong = 0, pT = P1;
            for (int i = 0; i < tr.Count; i++)
            {
                cong += h0.qT[i];
                double dp = TonThat(cong, tr[i]); pT += dp;
                double f = sua ? fT : 1;
                TsDongDoan dd = Dong("trái " + (i + 1), tr[i], cong * f, dp * f * f, pT * f * f, sua);
                kq.Doan.Add(dd);
                vMax = Math.Max(vMax, dd.V);
            }
            if (!h0.Dx && !h0.Mot && !Rong(h0.Phai))
            {
                double fP = Math.Sqrt(h0.PA / h0.PP);
                cong = 0; double pP = P1;
                for (int i = 0; i < h0.Phai.Count; i++)
                {
                    cong += h0.qP[i];
                    double dp = TonThat(cong, h0.Phai[i]); pP += dp;
                    double f = sua ? fP : 1;
                    TsDongDoan dd = Dong("phải " + (i + 1), h0.Phai[i], cong * f, dp * f * f, pP * f * f, sua);
                    kq.Doan.Add(dd);
                    if (sua) vMax = Math.Max(vMax, dd.V);   // TS bỏ nhánh phải (L3)
                }
            }
            for (int i = 0; i < oc.Count; i++)
            {
                TsDongDoan dd = Dong("ống chính " + (i + 1), oc[i], kq.Hang[i][0], dpOc[i], kq.Hang[i + 1][1], sua);
                kq.Doan.Add(dd); vMax = Math.Max(vMax, dd.V);
            }
            for (int i = 0; i < vong.Count; i++)
            {
                TsDongDoan dd = Dong("vòng " + (i + 1), vong[i], qVong[i], dpVong[i], pVong[i], sua);
                kq.Doan.Add(dd); vMax = Math.Max(vMax, dd.V);
            }
            if (sua)
            {
                // L3: mọi đoạn nhánh của MỌI hàng có lưu lượng (hàng II… cấp ở áp nút lớn hơn ⇒ Q đoạn × √(P_nút/PA_hàng))
                for (int r = 0; r <= oc.Count; r++)
                {
                    KqHang hr = r == 0 ? h0 : (rieng.ContainsKey(r - 1) ? rieng[r - 1] : h0);
                    double s = Math.Sqrt(kq.Hang[r][1] / hr.PA);
                    vMax = Math.Max(vMax, VMaxHang(hr, s));
                }
            }

            kq.K = K; kq.P1 = P1; kq.QI = QI; kq.PA = PA; kq.Bp = Bp; kq.Bc = Bc; kq.Qsp = Qsp; kq.Pvung = Pvung; kq.QVT = QVT; kq.PVT = PVT;
            kq.PJ = PJ; kq.PB = PB; kq.PB_m = PB * M_MPA; kq.Qbom = Qbom;
            kq.Q150M3h = Qbom * 3.6 * BOM_Q150; kq.HMin150M = PB * M_MPA * BOM_H65; kq.HMax0M = PB * M_MPA * BOM_H140;
            kq.BeM3 = be; kq.VMax = vMax;
            kq.QTrai = h0.qT; kq.QPhai = h0.qP; kq.PNutTrai = h0.PT; kq.PNutPhai = h0.PP; kq.QNhanhTrai = h0.QT; kq.QNhanhPhai = h0.QP;
            kq.Dat = Qsp >= sl.QMin && vMax <= V_MAX;

            List<string> cb = kq.CanhBao;
            if (sl.CanhBaoVao != null) cb.AddRange(sl.CanhBaoVao);
            if (Qsp < sl.QMin) cb.Add("KHÔNG ĐẠT: Q sprinkler " + F(Qsp, 2) + " < Qmin " + Js(sl.QMin) + " (B.3.1)");
            double omMax = OmegaMaxRegex(sl.Nhom), Stt = double.IsNaN(sl.STt) ? sl.S : sl.STt;
            if (Co(Stt) && Co(sl.N) && Stt / sl.N > omMax + 1e-9)
                cb.Add("Ω = Stt/n = " + F(Stt / sl.N, 2) + " m2 > " + Js(omMax) + " m2 (" + (sua ? CC_OMEGA : "TCVN 7336 Bảng 1") + "): tăng số đầu");
            if (sl.VtRieng && QVT != 0) cb.Add("Mạch họng vách tường riêng: kiểm riêng cột áp bơm cho mạch họng (PVT + tổn thất mạch họng + Z)");
            if (h != null && h.QTia + 1e-9 < qMin1)
                cb.Add("Lăng phun " + Js(h.QTia) + " l/s (Bảng H.7) < tối thiểu " + Js(qMin1) + " l/s/tia (Bảng H.5/H.6): chọn đường kính lăng hoặc chiều cao tia đặc lớn hơn");
            if (!sua && double.IsNaN(sl.PVan)) cb.Add("Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van");
            if (vMax > V_MAX) cb.Add("Vận tốc " + F(vMax, 2) + " m/s > 10 m/s (B.1.9)");
            if (PB > PB_MAX) cb.Add("PB " + F(PB, 3) + " MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)");
            if (P1 < P1_MIN) cb.Add("P1 " + F(P1, 3) + " MPa < 0,05 MPa (Hmin 5 m.c.n theo catalogue): kiểm áp tối thiểu của hãng");
            if (P1 > P1_MAX) cb.Add("P1 " + F(P1, 3) + " MPa > 1 MPa (Hmax 100 m.c.n, 5.1.4)");
            if (cbBe != null) cb.Add(cbBe);
            kq.NhanDien = NhanDienMang(sl);
            return kq;
        }
        static bool Co(double x) { return !double.IsNaN(x) && x != 0; } // = truthy của JS
        static TsDongDoan Dong(string ten, TsDoan d, double q, double dp, double pSau, bool sua)
        {
            TsDongDoan dd = new TsDongDoan();
            dd.Ten = ten; dd.Dn = d.Dn; dd.L = d.L; dd.Kt = Kt(d); dd.Q = q; dd.DeltaP = dp; dd.PSau = pSau; dd.V = VanToc(q, d, sua);
            return dd;
        }
        static double VMaxHang(KqHang h, double s)
        {
            double v = 0, cong = 0;
            double fT = (!h.Dx && !h.Mot) ? Math.Sqrt(h.PA / h.PT) : 1;
            for (int i = 0; i < h.Trai.Count; i++) { cong += h.qT[i]; v = Math.Max(v, VanToc(cong * fT * s, h.Trai[i], true)); }
            if (!h.Dx && !h.Mot && h.qP != null)
            {
                double fP = Math.Sqrt(h.PA / h.PP); cong = 0;
                for (int i = 0; i < h.Phai.Count; i++) { cong += h.qP[i]; v = Math.Max(v, VanToc(cong * fP * s, h.Phai[i], true)); }
            }
            return v;
        }
        internal static double TPhutNhom(string nhom)
        {
            string ma = Bang7336.MaNhom(nhom);
            if (ma == "") return double.NaN;
            ThongSoBang t = Bang7336.TraNhom(ma, double.NaN, double.NaN);
            return t.TPhut;
        }

        // ===== F13 =====
        static double FQ(TsSoLieu sl, double q1)
        {
            TsSoLieu x = sl.SaoChep(); x.Q1 = q1;
            return TinhThuyLuc(x).Qsp - sl.QMin;
        }
        public static double Q1DatQmin(TsSoLieu sl)
        {
            if (!(sl.Q1 > 0)) throw new Exception("Thiếu q1 (lưu lượng đầu chủ đạo, l/s)");
            if (FQ(sl, sl.Q1) >= 0) return sl.Q1;
            double a = sl.Q1, b = sl.Q1 * 2;
            int lan = 0;
            while (FQ(sl, b) < 0)
            {
                b *= 2;
                if (++lan > 60) throw new Exception("Không tìm được q1 để Q sprinkler đạt Qmin: kiểm lại số liệu nhánh / ống chính");
            }
            for (int i = 0; i < 50; i++) { double m = (a + b) / 2; if (FQ(sl, m) >= 0) b = m; else a = m; }
            return Math.Ceiling(b * 100) / 100;
        }

        // ===== F14–F16 =====
        public static int LenDn(int dn)
        {
            foreach (int x in Bang7336.DsDnKhiNuoc()) if (x > dn) return x;
            return dn;
        }
        public static int DnTheoSoDau(int n) { return Bang7336.DnTheoB3(n, false); }
        public static TsHong HongMacDinh(TsHong h, double banKinhTu)
        {
            TsHong x = h.SaoChep();
            x.LVoi = h.LVoi > 0 ? h.LVoi : (double.IsNaN(banKinhTu) ? L_VOI_MD : banKinhTu);
            x.Kp = h.Kp > 0 ? h.Kp : Bang7336.KpVoi(50); // TCVN 4513 6.19 vòi DN50
            return x;
        }

        // ===== F17 =====
        public static TsSoBo SoBoThuyLuc(TsMatBang mb)
        {
            ThongSoBang ts = ThongSoNhom(mb.Nhom, mb.CaoPhong);
            double a = !double.IsNaN(mb.KhoangCach) ? mb.KhoangCach : Math.Min(ts.LMax, Math.Floor(Math.Sqrt(OmegaMax(mb.Nhom)) * 10) / 10);
            List<string> loiBoTri = KiemBoTri(mb.Nhom, a, a, ts.LMax);
            double om = a * a;
            double qe = 1.15 * ts.I * om; // GIẢ ĐỊNH lõi web: đầu sau áp cao hơn đầu chủ đạo
            int n = Math.Max((int)Math.Ceiling(ts.S / om - 1e-9), (int)Math.Ceiling(ts.Q / qe));
            int m = mb.DauMoiNhanh > 0 ? mb.DauMoiNhanh : 3;
            int soHang = (int)Math.Ceiling(n / (2.0 * m));
            List<TsDoan> nhanh = new List<TsDoan>();
            for (int i = 0; i < m; i++) nhanh.Add(DoanMoi(Math.Max(DnTheoSoDau(i + 1), DnV((i + 1) * qe, 6)), i == m - 1 ? a / 2 : a, false));
            List<TsDoan> ong = new List<TsDoan>();
            for (int r = 0; r < soHang - 1; r++)
                ong.Add(DoanMoi(Math.Max(65, Math.Max(DnTheoSoDau(2 * m * (r + 1)), DnV(2 * m * (r + 1) * qe, 4))), a, false));
            double Qc = ts.Q + (mb.Hong != null ? mb.Hong.SoTia * mb.Hong.QTia : 0);
            int dnChinh = Math.Max(100, Math.Max(DnTheoSoDau(2 * m * soHang), DnV(mb.Vong ? Qc / 2 : Qc, 4)));
            TsSoLieu sl = new TsSoLieu();
            sl.KGpm = double.IsNaN(mb.KGpm) ? 8 : mb.KGpm;          // mặc định web 8 gpm
            sl.Q1 = Math.Round(ts.I * om, 3, MidpointRounding.AwayFromZero);
            sl.QMin = ts.Q; sl.Z = mb.ZM / 100; sl.PH = mb.PH;
            sl.DoiXungChu = "Đối xứng với nhánh phải";
            sl.NhanhTrai = nhanh; sl.OngChinh = ong;
            sl.Vong = new List<TsDoan> { DoanMoi(dnChinh, mb.LOngChinhDenBom, !mb.Vong) };
            sl.Hong = mb.Hong != null ? HongMacDinh(mb.Hong, double.NaN) : null;
            sl.S = ts.S; sl.IMin = ts.I; sl.N = 2 * m * soHang; sl.Nhom = "Nhóm " + mb.Nhom;
            sl.MoTa = "Sơ bộ: nhóm nguy cơ phát sinh cháy " + mb.Nhom + " (TCVN 7336 Phụ lục A), phòng cao " + Js(mb.CaoPhong) + " m; số liệu ước lượng, chờ bản vẽ";
            sl.Q1 = Q1DatQmin(sl);
            TsSoBo sb = new TsSoBo();
            sb.SoLieu = sl; sb.KetQua = TinhThuyLuc(sl); sb.LoiBoTri = loiBoTri;
            sb.GiaDinh.Add(ts.CanCu + ": i = " + Js(ts.I) + " l/s.m2, Qmin = " + Js(ts.Q) + " l/s, S = " + Js(ts.S) + " m2, thời gian " + Js(ts.TPhut) + " phút");
            sb.GiaDinh.Add("Lưới đầu phun " + Js(a) + " x " + Js(a) + " m (Ω = " + F(om, 2) + " m2, tối đa " + Js(ts.LMax) + " m), n = max(S/Ω, Qmin/q tb) = " + n +
                ", bố trí " + soHang + " hàng x " + (2 * m) + " đầu (đối xứng " + m + " đầu mỗi nhánh)");
            sb.GiaDinh.Add("DN không nhỏ hơn Bảng B.3 TCVN 7336 và giữ vận tốc ước lượng <= 6 m/s (nhánh), <= 4 m/s (ống chính); ống thép dẫn khí và nước (Bảng B.2)");
            sb.GiaDinh.Add("Ống chính từ vùng tính toán về bơm ước " + Js(mb.LOngChinhDenBom) + " m" + (mb.Vong ? " (mạng vòng, chia đôi)" : "") + ", Z = " + Js(mb.ZM) + " m");
            sb.GiaDinh.Add("Sơ bộ: vị trí, chiều dài thật lấy theo bản vẽ khi có");
            return sb;
        }
        static TsDoan DoanMoi(int dn, double l, bool ca) { TsDoan d = new TsDoan(); d.Dn = dn; d.L = l; d.Ca = ca; return d; }
        static int DnV(double q, double vmax)
        {
            List<int> ds = Bang7336.DsDnKhiNuoc();
            foreach (int d in ds) if (VanToc(q, d) <= vmax) return d;
            return ds.Count > 0 ? ds[ds.Count - 1] : 150;
        }

        // ===== F18 =====
        static List<TsDoan> Len(List<TsDoan> ds)
        {
            if (ds == null) return null;
            List<TsDoan> kq = new List<TsDoan>();
            foreach (TsDoan d in ds) { TsDoan x = d.SaoChep(); if (!Co(d.Kt)) x.Dn = LenDn(d.Dn); kq.Add(x); }
            return kq;
        }
        public static List<TsPhuongAn> ToiUuThuyLuc(TsSoLieu sl)
        {
            string[] moTa = { "Giữ nguyên ống", "Nâng ống chính và vòng 1 cấp DN", "Nâng ống nhánh 1 cấp DN", "Nâng cả nhánh, ống chính, vòng 1 cấp DN" };
            List<TsPhuongAn> ds = new List<TsPhuongAn>();
            for (int p = 0; p < 4; p++)
            {
                TsSoLieu x = sl.SaoChep();
                if (p == 1 || p == 3) { x.OngChinh = Len(sl.OngChinh) ?? new List<TsDoan>(); x.Vong = Len(sl.Vong); }
                if (p == 2 || p == 3) { x.NhanhTrai = Len(sl.NhanhTrai); x.NhanhPhai = Len(sl.NhanhPhai); }
                double q1 = Q1DatQmin(x);
                x.Q1 = q1;
                TsKetQua kq = TinhThuyLuc(x);
                TsPhuongAn pa = new TsPhuongAn();
                pa.MoTa = moTa[p]; pa.Q1 = q1; pa.P1 = kq.P1; pa.Qsp = kq.Qsp; pa.PB = kq.PB; pa.Qbom = kq.Qbom; pa.BeM3 = kq.BeM3; pa.VMax = kq.VMax;
                pa.CanhBao = kq.CanhBao; pa.SoLieu = x;
                ds.Add(pa);
            }
            // sắp ổn định theo PB (như Array.sort của JS)
            List<TsPhuongAn> kqs = new List<TsPhuongAn>();
            bool[] da = new bool[ds.Count];
            for (int k = 0; k < ds.Count; k++)
            {
                int chon = -1;
                for (int i = 0; i < ds.Count; i++) if (!da[i] && (chon < 0 || ds[i].PB < ds[chon].PB)) chon = i;
                da[chon] = true; kqs.Add(ds[chon]);
            }
            return kqs;
        }

        // ===== F19 =====
        public static TsChonSoDau ChonSoDau(TsSoLieu sl, int soHangToiDa)
        {
            bool sua = sl.SuaR4;
            TsChonSoDau kq = new TsChonSoDau();
            double om; List<string> canhBao = new List<string>();
            if (!sua) { om = OmegaMaxRegex(sl.Nhom); kq.NguonOmega = "Ω_max (cách cũ)"; }
            else
            {
                double omMax = OmegaMaxMa(sl.Nhom);
                if (Co(sl.STt) && sl.STt > 0 && Co(sl.N) && sl.N > 0) { om = sl.STt / sl.N; kq.NguonOmega = "Stt/n"; }
                else if (sl.NhanhTrai != null && sl.NhanhTrai.Count >= 2 && sl.OngChinh != null && sl.OngChinh.Count >= 1)
                { om = sl.NhanhTrai[0].L * sl.OngChinh[0].L; kq.NguonOmega = "a_n·a_d"; }
                else
                {
                    om = omMax; kq.NguonOmega = "Ω_max (cách cũ)";
                    canhBao.Add("chưa có số liệu bố trí: tạm Ω = Ω_max (cách cũ)");
                }
                if (om > omMax + 1e-9)
                    canhBao.Add("Ω = " + F(om, 2) + " m2 > Ω_max " + Js(omMax) + " m2 (tập huấn C07): tăng số đầu hoặc giảm khoảng cách đầu");
            }
            if (!(om > 0)) throw new Exception("Diện tích một đầu Ω không hợp lệ: kiểm khoảng cách đầu phun / Stt, n");
            double q1 = sl.Q1 > 0 ? sl.Q1 : om * sl.IMin;
            if (!(q1 > 0)) throw new Exception("Thiếu q1 hoặc i_min (cường độ phun) để chọn số đầu");
            if (double.IsNaN(sl.S) || !(sl.S > 0)) throw new Exception("Thiếu S (diện tích tính toán tối thiểu) để chọn số đầu");
            if (Rong(sl.NhanhTrai)) throw new Exception("Thiếu nhánh trái để chọn số đầu");
            int nMin = (int)Math.Ceiling(sl.S / om - 1e-9);
            kq.Omega = om; kq.Q1 = q1; kq.NMin = nMin; kq.CanhBao.AddRange(canhBao);

            List<TsDoan> A = sl.NhanhTrai;
            List<TsDoan> B = sl.MotPhia ? new List<TsDoan>() : (!Rong(sl.NhanhPhai) ? sl.NhanhPhai : A);
            List<double[]> dau = new List<double[]>(); // {bên (0 = A, 1 = B), khoảng cách tới nút, thứ tự}
            for (int j = 0; j < A.Count; j++) dau.Add(new double[] { 0, Khoang(A, j), dau.Count });
            for (int j = 0; j < B.Count; j++) dau.Add(new double[] { 1, Khoang(B, j), dau.Count });
            dau.Sort(delegate(double[] x, double[] y) { int c = x[1].CompareTo(y[1]); return c != 0 ? c : x[2].CompareTo(y[2]); });
            int moiHang = A.Count + B.Count;
            string ghiCb = canhBao.Count > 0 ? "CẢNH BÁO chọn số đầu: " + string.Join("; ", canhBao.ToArray()) : "";
            for (int n = nMin; n <= soHangToiDa * moiHang; n++)
            {
                int day = n / moiHang, r = n % moiHang, hang = day + (r > 0 ? 1 : 0);
                if (hang < 1) continue;
                int nA = 0;
                for (int i = 0; i < r; i++) if (dau[i][0] == 0) nA++;
                int nB = r - nA;
                TsHang hc = null;
                if (r > 0)
                {
                    hc = new TsHang();
                    if (nA > 0) { hc.Trai = Cuoi(A, nA); hc.Phai = nB > 0 ? Cuoi(B, nB) : null; }
                    else hc.Trai = Cuoi(B, nB);
                }
                TsSoLieu x = sl.SaoChep();
                x.Q1 = q1; x.N = n; x.HangCuoi = hc;
                if (hang - 1 > 0 && Rong(sl.OngChinh))
                    throw new Exception("Chọn số đầu cần đoạn ống chính giữa hai hàng (ống chính đoạn 1)");
                x.OngChinh = new List<TsDoan>();
                for (int i = 0; i < hang - 1; i++) x.OngChinh.Add(sl.OngChinh[0].SaoChep());
                if (ghiCb != "") x.MoTa = (string.IsNullOrEmpty(x.MoTa) ? "" : x.MoTa + " | ") + ghiCb;
                TsKetQua k = TinhThuyLuc(x);
                TsDongChon dc = new TsDongChon();
                dc.N = n; dc.HangDayDu = day; dc.DauHangCuoi = r; dc.Qsp = k.Qsp; dc.Qbom = k.Qbom; dc.PB_m = k.PB_m; dc.VMax = k.VMax; dc.Dat = k.Dat; dc.SoLieu = x;
                kq.PhuongAn.Add(dc);
                if (kq.Chon == null && dc.Dat) kq.Chon = dc;
            }
            return kq;
        }
        static double Khoang(List<TsDoan> L, int j) { double t = 0; for (int i = j; i < L.Count; i++) t += L[i].L; return t; }
        static List<TsDoan> Cuoi(List<TsDoan> L, int n)
        {
            List<TsDoan> kq = new List<TsDoan>();
            for (int i = L.Count - n; i < L.Count; i++) kq.Add(L[i].SaoChep());
            return kq;
        }
    }
}
