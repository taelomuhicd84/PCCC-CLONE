// DLL CHỈ CHO THỬ (thu_cad_tinh.ps1, accoreconsole): lệnh THU_TT_DUNG <ca> dựng bản vẽ thủy lực bằng mã (mm, INSUNITS 4) cho các ca 7.4 KE_HOACH_THUY_LUC,
// đặt file ghi đè tham số TKPCCC_TT_THAMSO = <TKPCCC_TT_DIR>\04_KIEM_THU_TINH\ca\<ca>.json và xoá phiên (mỗi ca bắt đầu sạch).
// Ca phụ: HOPTHOAI (thay nút Quét của hộp thoại), TRANGTHAI (in cờ phiên), KIEMSODO (đếm entity sơ đồ + x nhỏ nhất),
// SUAK (thay ô K thẻ Đầu phun (K): sửa K đầu ĐẦU TIÊN của phiên = 4 dạng lõi), KDAU (in vị trí, nguồn K, K của mọi đầu trong phiên),
// DAUMAT (bản vẽ đóng rồi mở lại: Document mới, UserData trống), DAUKHAC (DAUMAT + phiên của bản vẽ tên khác).
// Biên dịch: acdbmgd + accoremgd + TKPCCC.Cad.dll (PhienThuyLuc). Không nằm trong glob build.bat (04_KIEM_THU_TINH không có thư mục cad/).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(TKPCCC.ThuTinh.ThuCadTinh))]
namespace TKPCCC.ThuTinh
{
    public class ThuCadTinh
    {
        const string APP = "TKPCCC_TT";
        Database db; Transaction tr; BlockTableRecord ms;
        string zDau;   // ca C2: XData "z=<zDau>" trên mọi đầu phun; null = không gắn

        [CommandMethod("THU_TT_DUNG")]
        public void Dung()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            PromptResult r = ed.GetString("\nCa: ");
            if (r.Status != PromptStatus.OK) return;
            string ca = r.StringResult.Trim().ToUpperInvariant();
            try
            {
                if (ca == "HOPTHOAI") { HopThoai(ed); return; }
                if (ca == "SUAK")
                {
                    if (PhienThuyLuc.DuLieu == null || PhienThuyLuc.DuLieu.Dau.Count == 0) { ed.WriteMessage("\n[THU] LOI SUAK: chua co dau phun trong phien"); return; }
                    string h0 = PhienThuyLuc.DuLieu.Dau[0].Handle, ng = PhienThuyLuc.DuLieu.Dau[0].NguonK;
                    PhienThuyLuc.SuaK(new List<string> { h0 }, 4.0);
                    ed.WriteMessage("\n[THU] SUAK h=" + h0 + " nguon_cu=" + ng + " knhap=" + PhienThuyLuc.KNhap.Count);
                    return;
                }
                if (ca == "KDAU")
                {
                    if (PhienThuyLuc.DuLieu != null)
                        foreach (DauTho d in PhienThuyLuc.DuLieu.Dau)
                            ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] KDAU o={0:0.0},{1:0.0} nguon={2} k={3:F6}", d.X, d.Y, d.NguonK == "" ? "mac_dinh" : d.NguonK, d.K));
                    return;
                }
                if (ca == "TRANGTHAI")
                {
                    ed.WriteMessage("\n[THU] TRANGTHAI TuHopThoai=" + PhienThuyLuc.TuHopThoai + " tang_nhap=" + PhienThuyLuc.TangNhap.Count + " dang_chon=" + PhienThuyLuc.TangDangChon
                        + " knhap=" + PhienThuyLuc.KNhap.Count + " k_sai=" + (PhienThuyLuc.DuLieu == null ? 0 : PhienThuyLuc.DuLieu.SoKSai) + " ban_ve=" + Path.GetFileName(PhienThuyLuc.BanVe));
                    return;
                }
                if (ca == "DAUMAT" || ca == "DAUKHAC")
                {
                    doc.UserData.Remove("TKPCCC_TT_PHIEN");
                    if (ca == "DAUKHAC") PhienThuyLuc.BanVe = "khac.dwg";
                    ed.WriteMessage("\n[THU] " + ca + " ok");
                    return;
                }
                db = doc.Database;
                if (ca == "KIEMSODO") { KiemSoDo(ed); return; }
                string fileCa = ca == "A" ? "A" : ca.StartsWith("B") ? "B" : ca == "C2" ? "C2" : "C";
                zDau = null;
                string goc = Environment.GetEnvironmentVariable("TKPCCC_TT_DIR") ?? "";
                Environment.SetEnvironmentVariable(PhienThuyLuc.BIEN_THAM_SO, Path.Combine(goc, "04_KIEM_THU_TINH", "ca", fileCa + ".json"));
                XoaPhien();
                db.Insunits = UnitsValue.Millimeters;
                using (tr = db.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                    ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                    foreach (ObjectId id in ms) { Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite); e.Erase(); }
                    DamBaoApp();
                    switch (ca)
                    {
                        case "A": CaA(); break;
                        case "B": CaB(false, false); break;
                        case "B2": CaB(true, false); break;
                        case "B3": CaB(false, true); break;
                        case "C1": Tt1(0, true); break;
                        case "C": CaC(); break;
                        case "C2": zDau = "0"; CaC(); break;
                        case "D": CaD(); break;
                        case "K": CaK(); break;
                        case "KM": CaK(); CaKm(); break;
                        default: ed.WriteMessage("\n[THU] khong co ca " + ca); return;
                    }
                    tr.Commit();
                }
                ed.WriteMessage("\n[THU] DUNG " + ca + " thamso=" + fileCa + ".json");
            }
            catch (System.Exception ex) { ed.WriteMessage("\n[THU] LOI " + ca + ": " + ex.Message); }
        }

        static void XoaPhien()
        {
            PhienThuyLuc.DuLieu = null; PhienThuyLuc.Mang = null; PhienThuyLuc.KetQua = null; PhienThuyLuc.DauVao = null; PhienThuyLuc.MoHinh = null;
            PhienThuyLuc.DsThamSo = null; PhienThuyLuc.BanVe = ""; PhienThuyLuc.TangNhap.Clear(); PhienThuyLuc.PhuongAn.Clear();
            PhienThuyLuc.VeBom = new List<DoanVeBom>(); PhienThuyLuc.HangOng = new Dictionary<int, HangB2>();
            PhienThuyLuc.KNhap.Clear(); PhienThuyLuc.DnNhap.Clear(); PhienThuyLuc.DauBanVe = "";
            PhienThuyLuc.TuHopThoai = false; PhienThuyLuc.TangDangChon = -1;
        }

        // Thay nút "Quét bản vẽ" của hộp thoại: điền cao độ 2 dòng bảng tầng (đã chọn khung bằng PCCC_TT_TANG) + bật TuHopThoai.
        static void HopThoai(Editor ed)
        {
            if (PhienThuyLuc.TangNhap.Count != 2) { ed.WriteMessage("\n[THU] LOI HOPTHOAI: can 2 dong bang tang, co " + PhienThuyLuc.TangNhap.Count); return; }
            PhienThuyLuc.TangNhap[0].CaoSan = 0; PhienThuyLuc.TangNhap[0].CaoOng = 0;
            PhienThuyLuc.TangNhap[1].CaoSan = 3.6; PhienThuyLuc.TangNhap[1].CaoOng = 0;
            PhienThuyLuc.TuHopThoai = true;
            ed.WriteMessage("\n[THU] HOPTHOAI ok");
        }

        void KiemSoDo(Editor ed)
        {
            int n = 0; double xmin = double.MaxValue;
            string vung = ""; // polyline vùng tính: tỉ lệ nét + Plinegen (gạch DASHED in đúng cỡ)
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    ResultBuffer rb = e.GetXDataForApplication(APP);
                    if (rb == null) continue;
                    bool laSoDo = false;
                    foreach (TypedValue t in rb.AsArray()) if (Convert.ToString(t.Value) == "sodo=thuyluc") laSoDo = true;
                    rb.Dispose();
                    if (!laSoDo) continue;
                    n++;
                    Polyline pl = e as Polyline;
                    if (pl != null && pl.Layer == "PCCC_TT_SD_VUNG" && vung == "")
                        vung = " vung_lts=" + pl.LinetypeScale.ToString("R", CultureInfo.InvariantCulture) + " vung_plinegen=" + pl.Plinegen;
                    try { xmin = Math.Min(xmin, e.GeometricExtents.MinPoint.X); } catch (System.Exception) { }
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[THU] SODO n=" + n + " xmin=" + xmin.ToString("R", CultureInfo.InvariantCulture) + vung);
        }

        // ---------------- dựng hình ----------------

        void DamBaoApp()
        {
            RegAppTable rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead);
            if (rat.Has(APP)) return;
            rat.UpgradeOpen();
            RegAppTableRecord a = new RegAppTableRecord(); a.Name = APP;
            rat.Add(a); tr.AddNewlyCreatedDBObject(a, true);
        }

        void Layer(string ten)
        {
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            if (lt.Has(ten)) return;
            lt.UpgradeOpen();
            LayerTableRecord l = new LayerTableRecord(); l.Name = ten;
            lt.Add(l); tr.AddNewlyCreatedDBObject(l, true);
        }

        ObjectId Khoi(string ten)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            if (bt.Has(ten)) return bt[ten];
            bt.UpgradeOpen();
            BlockTableRecord b = new BlockTableRecord(); b.Name = ten;
            ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            Circle c = new Circle(Point3d.Origin, Vector3d.ZAxis, 50);
            c.Layer = "0";
            b.AppendEntity(c); tr.AddNewlyCreatedDBObject(c, true);
            return id;
        }

        void Them(Entity e) { ms.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }

        void Ong(double x1, double y1, double x2, double y2, int dn)
        {
            string l = dn > 0 ? "PCCC_ONG_DN" + dn : "PCCC_ONG";
            Layer(l);
            Polyline p = new Polyline();
            p.AddVertexAt(0, new Point2d(x1, y1), 0, 0, 0); p.AddVertexAt(1, new Point2d(x2, y2), 0, 0, 0);
            p.Layer = l;
            Them(p);
        }

        BlockReference ChenKhoi(string ten, double x, double y)
        {
            BlockReference br = new BlockReference(new Point3d(x, y, 0), Khoi(ten));
            br.Layer = "0";
            Them(br);
            return br;
        }

        void Dau(double x, double y)
        {
            BlockReference br = ChenKhoi("SPR_DAU_DOWN", x, y);
            if (zDau != null)
                br.XData = new ResultBuffer(new TypedValue((int)DxfCode.ExtendedDataRegAppName, APP),
                                            new TypedValue((int)DxfCode.ExtendedDataAsciiString, "z=" + zDau));
        }
        void Van(double x, double y) { ChenKhoi("SPR_VAN_BD", x, y); }

        void OngDung(double x, double y, string ten, int dn)
        {
            Layer("PCCC_TT_ONGDUNG");
            Circle c = new Circle(new Point3d(x, y, 0), Vector3d.ZAxis, 100);
            c.Layer = "PCCC_TT_ONGDUNG";
            Them(c);
            c.XData = new ResultBuffer(new TypedValue((int)DxfCode.ExtendedDataRegAppName, APP),
                                       new TypedValue((int)DxfCode.ExtendedDataAsciiString, "dn=" + dn));
            DBText t = new DBText();
            t.Position = new Point3d(x + 150, y + 150, 0); t.Height = 200; t.TextString = ten; t.Layer = "PCCC_TT_ONGDUNG";
            Them(t);
        }

        // chuỗi đầu từ (x0,y0) theo (ux,uy): đoạn i dài L[i] (mm) DN dn[i], đầu ở mút xa mỗi đoạn
        void Chuoi(double x0, double y0, double ux, double uy, double[] L, int[] dn)
        {
            double x = x0, y = y0;
            for (int i = 0; i < L.Length; i++)
            {
                double x2 = x + ux * L[i], y2 = y + uy * L[i];
                Ong(x, y, x2, y2, dn[i]); Dau(x2, y2);
                x = x2; y = y2;
            }
        }

        // A = MAU (CaMau.Mau, Thu10_MangOng.TuTs): 8 hàng, ống chính dọc x, nhánh trái −y, phải +y, nguồn (cụm van) tại T hàng cuối
        void CaA()
        {
            double[] lc = { 3550, 4000, 3000, 3000, 3000, 2500, 750 };
            int[] dc = { 125, 125, 125, 125, 100, 100, 100 };
            double x = 0;
            for (int h = 0; h < 8; h++)
            {
                if (h > 0) { Ong(x, 0, x + lc[h - 1], 0, dc[h - 1]); x += lc[h - 1]; }
                Chuoi(x, 0, 0, -1, new double[] { 1200, 2500, 3000 }, new int[] { 40, 40, 32 });
                Chuoi(x, 0, 0, 1, new double[] { 1000, 2000, 2400 }, new int[] { 40, 40, 32 });
            }
            Van(x, 0);
            // ống luồn dây báo cháy (lệnh PCCC_ONG mã ONG_LUON ⇒ layer PCCC_ONG_LUON) cắt 3 nhánh trái: KHÔNG được quét thành ống nước
            Layer("PCCC_ONG_LUON");
            Polyline lu = new Polyline();
            lu.AddVertexAt(0, new Point2d(-500, -500), 0, 0, 0); lu.AddVertexAt(1, new Point2d(10000, -500), 0, 0, 0);
            lu.Layer = "PCCC_ONG_LUON";
            Them(lu);
            // nét trên PCCC_ONG_SPK (layer cũ, không phải PCCC_ONG_DN..): không là ống nước nhưng phải đếm cảnh báo (QUET ong_khac=1); LUON thì không đếm
            Layer("PCCC_ONG_SPK");
            Line spk = new Line(new Point3d(-500, 500, 0), new Point3d(10000, 500, 0));
            spk.Layer = "PCCC_ONG_SPK";
            Them(spk);
        }

        // B: vòng DN100 20 × 10 m, nguồn (cụm van) ở góc (0,0), một hàng 4 đầu DN32 rẽ ở giữa cạnh x = 20 m.
        // B2: + tầng 2 (gốc 100 m, 0) một vòng DN100 nối bằng MỘT ống đứng OD2 ở góc (0, 10 m) — vòng chết. B3: + hàng 3 đầu nối HAI cạnh vòng tại x = 10 m.
        void CaB(bool tang2, bool hangNoi)
        {
            Vong(0);
            Chuoi(20000, 5000, 1, 0, new double[] { 3000, 3000, 3000, 3000 }, new int[] { 32, 32, 32, 32 });
            Van(0, 0);
            if (hangNoi)
            {
                Ong(10000, 0, 10000, 2500, 32); Dau(10000, 2500);
                Ong(10000, 2500, 10000, 5000, 32); Dau(10000, 5000);
                Ong(10000, 5000, 10000, 7500, 32); Dau(10000, 7500);
                Ong(10000, 7500, 10000, 10000, 32);
            }
            if (tang2)
            {
                Vong(100000);
                OngDung(0, 10000, "OD2", 100);
                OngDung(100000, 10000, "OD2", 100);
            }
        }

        void Vong(double x0)
        {
            Ong(x0, 0, x0 + 20000, 0, 100); Ong(x0 + 20000, 0, x0 + 20000, 10000, 100);
            Ong(x0 + 20000, 10000, x0, 10000, 100); Ong(x0, 10000, x0, 0, 100);
        }

        // TT1 (10_THUY_LUC.md mục 7): T tại (x0,0), mỗi nhánh DN25 1,5 m + 3 m (2 đầu), ống chính DN50 10 m tới (x0 + 10 m, 0)
        void Tt1(double x0, bool coVan)
        {
            Chuoi(x0, 0, 0, -1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Chuoi(x0, 0, 0, 1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Ong(x0, 0, x0 + 10000, 0, 50);
            if (coVan) Van(x0 + 10000, 0);
        }

        // C: TT1 ở tầng 2 (gốc 100 m, 0; sàn +3,6 m), ống đứng OD1 DN50 tại chân ống chính; tầng 1 chỉ có chân ống đứng + cụm van (nguồn)
        // C2: như C, mọi đầu có XData z=0 (so với SÀN) + ca\C2.json TL_Z_THAT "Tuyệt đối" ⇒ cao độ tấm phun vẫn = sàn 3,6 m như C (DauTho.NguonZ "xdata")
        void CaC()
        {
            Tt1(100000, false);
            OngDung(110000, 0, "OD1", 50);
            OngDung(10000, 0, "OD1", 50);
            Van(10000, 0);
        }

        void Chu(double x, double y, string t)
        {
            DBText c = new DBText();
            c.Position = new Point3d(x, y, 0); c.Height = 200; c.TextString = t; c.Layer = "0";
            Them(c);
        }

        // chữ canh phải, đuôi tại (x, y): Position do AutoCAD tính = đầu trái chữ
        void ChuPhai(double x, double y, string t)
        {
            DBText c = new DBText();
            c.Height = 200; c.TextString = t; c.Layer = "0"; c.HorizontalMode = TextHorizontalMode.TextRight; c.AlignmentPoint = new Point3d(x, y, 0);
            Them(c); c.AdjustAlignment(db);
        }

        void DauTt(string ten, double x, double y, string tag, string gt)
        {
            BlockReference br = ChenKhoi(ten, x, y);
            AttributeReference a = new AttributeReference(new Point3d(x + 60, y, 0), gt, tag, db.Textstyle);
            a.Height = 100;
            br.AttributeCollection.AppendAttribute(a); tr.AddNewlyCreatedDBObject(a, true);
        }

        // K (9.3 #9): TT1 bốn đầu — (0,-1500) có nhãn DText "K80" cách 283 mm (nhãn, vẽ ĐẦU TIÊN ⇒ Dau[0]); (0,-4500) block tên "SPRINKLER K115" (tên block);
        // (0,1500), (0,4500) không ghi ⇒ ghi chú chung MText xa "GHI CHÚ: ĐẦU PHUN SPRINKLER K=5,6" + chữ "K2" (tên phòng, không là K) sát đầu (0,4500).
        // Nhánh x = 5000 (C3-4, C3-5): (5000,-1500) thuộc tính K = 80; (5000,-4500) thuộc tính TYPE = K115; (5000,1500) nhãn "K115 68°C" canh phải viết bên trái,
        // điểm chèn chữ gần đầu (2600,1500) hơn — đầu này không ghi K ⇒ ghi chú chung
        void CaK()
        {
            Dau(0, -1500); Chu(200, -1300, "K80");
            ChenKhoi("SPRINKLER K115", 0, -4500);
            Dau(0, 1500); Dau(0, 4500); Chu(150, 4650, "K2");
            Ong(0, 0, 0, -1500, 25); Ong(0, -1500, 0, -4500, 25); Ong(0, 0, 0, 1500, 25); Ong(0, 1500, 0, 4500, 25);
            DauTt("SPRINKLER A1", 5000, -1500, "K", "80"); DauTt("SPRINKLER A2", 5000, -4500, "TYPE", "K115");
            Dau(5000, 1500); Dau(2600, 1500); ChuPhai(4800, 1600, "K115 68%%dC");
            Ong(5000, 0, 5000, -1500, 25); Ong(5000, -1500, 5000, -4500, 25); Ong(5000, 0, 5000, 1500, 25); Ong(5000, 1500, 2600, 1500, 25);
            Ong(0, 0, 10000, 0, 50);
            Van(10000, 0);
            MText m = new MText();
            m.Location = new Point3d(30000, 20000, 0); m.TextHeight = 250; m.Contents = "GHI CHÚ:\\P1. ĐẦU PHUN SPRINKLER K=5,6 68°C"; m.Layer = "0";
            Them(m);
        }

        // KM = K + MText có khung kéo rộng hơn chữ: "K80" chèn (3000,1800), khung 2500 phủ qua đầu (5000,1500) mà chữ thật sát đầu (2600,1500); "K115" khung 6400
        // có mép phải sát đầu (0,4500) mà chữ thật cách 5,7 m. Đầu (2600,4500) thuộc tính K = "5.600" (kiểu Mỹ, đọc ra 5600). Tủ HVT_TU đã mang XData k (bản trước 23/12 ghi K cho mọi block được chọn): vẫn là tủ. Block lạ GHE_NGOI vẽ
        // CUỐI CÙNG ("Select objects: L"), cách ống 0,7 m
        void CaKm()
        {
            NhanM(3000, 1800, 2500, "K80"); NhanM(-6500, 4600, 6400, "K115");
            Ong(2600, 1500, 2600, 4500, 25); DauTt("SPRINKLER A3", 2600, 4500, "K", "5.600");
            ChenKhoi("HVT_TU", 7000, 500).XData = new ResultBuffer(new TypedValue((int)DxfCode.ExtendedDataRegAppName, APP), new TypedValue((int)DxfCode.ExtendedDataAsciiString, "k=4"));
            ChenKhoi("GHE_NGOI", 8000, 700);
        }

        void NhanM(double x, double y, double khung, string t)
        {
            MText m = new MText();
            m.Location = new Point3d(x, y, 0); m.TextHeight = 250; m.Width = khung; m.Contents = t; m.Layer = "0";
            Them(m);
        }

        // D: TT1, ống chính DN50 vẽ CUỐI CÙNG trên layer không DN ("Select objects: L" chọn được) — cụm van vẽ trước
        void CaD()
        {
            Chuoi(0, 0, 0, -1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Chuoi(0, 0, 0, 1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Van(10000, 0);
            Ong(0, 0, 10000, 0, 0);
        }
    }
}
