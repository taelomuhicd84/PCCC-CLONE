// Thao tác spec "bang" loai "dau_phun": bảng KÝ HIỆU | LOẠI ĐẦU PHUN | THIẾT KẾ | DỰ PHÒNG. Số dự phòng theo TCVN 7336:2021 5.1.12 (trị số ở
// 03_DU_LIEU/bo_tri_chuong_exit.json, khoá cc_dp_*). Tiêu chuẩn chỉ cho số dự phòng của cả hệ; chia theo loại đầu phun là đề xuất rút từ hồ sơ mẫu.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Số dự phòng theo bậc của cả hệ: tri = [[dưới bao nhiêu đầu, số dự phòng], …], 0 = còn lại.
        static double DuPhongTheoBac(string khoa, double tong)
        {
            foreach (IList b in (IList)BtTri(khoa)) if (D(b[0]) == 0 || tong < D(b[0])) return D(b[1]);
            throw new System.Exception("bo_tri_chuong_exit.json: \"" + khoa + "\" thiếu bậc cuối [0, số]");
        }

        /// {"op":"bang","loai":"dau_phun","p":[x,y],"cao":…,"hop":[x1,y1,x2,y2],"n_tinh":24}. Bỏ hop = tổng các so_do spr đứng trước trong gói, không có thì cả bản vẽ.
        static void BangDauPhun(GoiSpec g, Dictionary<string, object> o)
        {
            BtNapDuLieu();
            double h = LaySo(o, "cao", 0.25 / HeSoMet(g.Db)); Point3d p = P(g, Lay(o, "p"), "p"); double[] hop = HopOp(g, o);
            List<string> bao = new List<string>(); Dictionary<string, double> dem;
            if (hop == null && g.DauSpr != null) dem = g.DauSpr;
            else
            {
                List<Khu> khu = new List<Khu>();
                if (hop != null) khu.Add(new Khu { Ten = "0", Dinh = new List<Point2d> { new Point2d(hop[0], hop[1]), new Point2d(hop[2], hop[1]), new Point2d(hop[2], hop[3]), new Point2d(hop[0], hop[3]) } });
                KetQua kq = DemTrongVung(g.Db, g.Tr, g.Ms.Cast<ObjectId>(), g.Dm, khu);
                if (hop == null) bao.Add("Đếm cả bản vẽ, mỗi mặt bằng một lần: có tầng điển hình thì ghi bang cùng gói, sau so_do.");
                dem = hop == null ? kq.Tong : kq.TheoKhu.ContainsKey("0") ? kq.TheoKhu["0"] : new Dictionary<string, double>();
            }
            List<string> ma = CC_DAU.Concat(new string[] { CC_DRENCHER }).Where(m => dem.ContainsKey(m)).ToList();
            if (ma.Count == 0) throw new System.Exception("bang dau_phun: " + (hop == null ? "bản vẽ" : "\"hop\"") + " không có đầu phun nào (SPR_DAU_*, SPR_DRENCHER)");

            double tongSpr = CC_DAU.Where(m => dem.ContainsKey(m)).Sum(m => dem[m]), canSpr = 0;
            if (tongSpr > 0)
            {
                double nTinh = LaySo(o, "n_tinh", 0);
                if (nTinh < 0) throw new System.Exception("\"n_tinh\" là số đầu phun trên diện tích tính toán, phải > 0");
                if (nTinh == 0 && TT_CungBanVe(g.Doc) && PhienThuyLuc.KetQua != null && PhienThuyLuc.KetQua.Loi.Count == 0 && !PhienThuyLuc.KetQua.ChiHong) {
                    nTinh = PhienThuyLuc.KetQua.N;
                    if (hop != null && !CcTrongPhien(new double[][] { hop })) bao.Add("Số đầu phun tính toán " + So(nTinh) + " lấy của so_do_chua_chay tính ở khung khác: không phải của mặt bằng này thì ghi \"n_tinh\".");
                }
                if (nTinh == 0) bao.Add("Chưa biết số đầu phun trên diện tích tính toán: dự phòng mới theo bậc số lượng, chưa xét vế không ít hơn " + BtSo("cc_dp_lan") + " lần (" + BtCanCu("cc_dp_lan") + "). Ghi \"n_tinh\".");
                canSpr = Math.Max(DuPhongTheoBac("cc_dp_spr", tongSpr), BtSo("cc_dp_lan") * nTinh);
                if (tongSpr > BtSo("cc_cum")) bao.Add(So(tongSpr) + " đầu phun sprinkler: nếu chung một cụm van báo động thì quá " + BtSo("cc_cum") + " (" + BtSo("cc_cum_ctdc") + " khi có công tắc dòng chảy từng vùng), " + BtCanCu("cc_cum") + ".");
            }
            Dictionary<string, object> tk = new Dictionary<string, object>(), dp = new Dictionary<string, object>();
            foreach (string m in ma)
            {
                tk[m] = (int)Math.Round(dem[m]);
                dp[m] = m == CC_DRENCHER ? (int)DuPhongTheoBac("cc_dp_drencher", dem[m]) : (int)Math.Ceiling(dem[m] * canSpr / tongSpr - 1e-9);
            }
            double mm = HeSoMet(g.Db) * 1000; string khoa = Math.Round(p.X * mm).ToString("0", CultureInfo.InvariantCulture) + ";" + Math.Round(p.Y * mm).ToString("0", CultureInfo.InvariantCulture);
            g.Xoa += TT_XoaTheoDau(g.Db, g.Tr, "bang_dp", khoa); // gọi lại cùng p thì thay, như so_do
            Table bang = CcDungBang(g, ma, tk, dp, p, h); Them(g, bang);
            foreach (Entity e in new Entity[] { bang, BangTranh(g, bang, h, "BẢNG THỐNG KÊ ĐẦU PHUN") }) TT_GhiXData(g.Db, g.Tr, e, TT_KemHandle(e, new Dictionary<string, string> { { "bang_dp", khoa } }));
            Dictionary<string, object> ra = new Dictionary<string, object> { { "op", "bang" }, { "loai", "dau_phun" }, { "thiet_ke", tk }, { "du_phong", dp } };
            if (bao.Count > 0) ra["canh_bao"] = bao;
            g.KqDoc.Add(ra);
        }

        static Table CcDungBang(GoiSpec g, List<string> ma, Dictionary<string, object> tk, Dictionary<string, object> dp, Point3d p, double h)
        {
            CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
            Table t = new Table(); int cuoi = ma.Count + 1;
            t.TableStyle = g.Db.Tablestyle; t.Position = p; t.LayerId = DamBaoLayer(g.Db, g.Tr, LAYER_BANG, 3); t.Color = Color.FromColorIndex(ColorMethod.ByAci, 3);
            t.SetSize(cuoi + 1, 4);
            try { t.UnmergeCells(CellRange.Create(t, 0, 0, 0, 3)); } catch (Autodesk.AutoCAD.Runtime.Exception) { } // kiểu bảng gộp sẵn dòng tiêu đề
            string[] dau = { "KÝ HIỆU", "LOẠI ĐẦU PHUN", "THIẾT KẾ", "DỰ PHÒNG" };
            for (int c = 0; c < 4; c++) t.Cells[0, c].TextString = dau[c];
            for (int i = 0; i < ma.Count; i++)
            {
                double tl; ObjectId kh = KL_Khoi(g.Db, g.Tr, ma[i], out tl); // bản vẽ đếm theo block của người dùng thì chưa có block của mã: lấy thư viện
                if (kh.IsNull) t.Cells[i + 1, 0].TextString = TimMa(g.Dm, ma[i]).ky_hieu;
                else { t.Cells[i + 1, 0].BlockTableRecordId = kh; t.Cells[i + 1, 0].Contents[0].IsAutoScale = true; }
                t.Cells[i + 1, 1].TextString = " " + TimMa(g.Dm, ma[i]).ten.ToUpper(vi);
                t.Cells[i + 1, 2].TextString = Convert.ToString(tk[ma[i]]); t.Cells[i + 1, 3].TextString = Convert.ToString(dp[ma[i]]);
            }
            t.MergeCells(CellRange.Create(t, cuoi, 0, cuoi, 1));
            t.Cells[cuoi, 0].TextString = "TỔNG"; t.Cells[cuoi, 2].TextString = tk.Values.Sum(x => (int)x).ToString(); t.Cells[cuoi, 3].TextString = dp.Values.Sum(x => (int)x).ToString();
            DinhDangBang(t, DamBaoKieuChu(g.Db, g.Tr), h, new double[] { 7, 32, 10, 10 }, r => r == 0 || r == cuoi ? 2.2 : 2.6, (r, c) => c == 1 && r > 0 && r < cuoi);
            return t;
        }
    }
}
