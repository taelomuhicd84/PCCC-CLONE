// PCCC_TT_MAI: đường nóc mái nhà xưởng (Line trên layer không in PCCC_TT_NOC, số liệu trong XData) để cao độ ống theo kèo / giật cấp mà không nhập từng ống;
// bật tắt chữ cao độ (layer không in PCCC_TT_CAODO). Thao tác spec "mai" vẽ cùng loại đường. Mặt mái tính ở MaiNha.cs.
// XData đường nóc: noc=1, kieu=keo|cap, z_noc, z_hien (m so với sàn, tim ống), buoc (m). Chữ cao độ: caodo=1.
using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_LAYER_NOC = "PCCC_TT_NOC", TT_LAYER_CAODO = "PCCC_TT_CAODO";

        [CommandMethod("PCCC_TT_MAI")]
        public void TT_LenhMai() { TT_ChayTl("PCCC_TT_MAI", TT_Mai); }

        static void TT_Mai()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument; Editor ed = doc.Editor; Database db = doc.Database;
            string viec = TT_HoiTu(ed, "Mái [Tudong/Chon/Hien/An/Xoa] <Tudong>: ", new string[] { "Tudong", "Chon", "Hien", "An", "Xoa" }, "Tudong");
            if ((viec == "Tudong" || viec == "Hien") && !TT_KiemPhien(doc)) return;
            if (viec == "Hien") { int n = TT_HienCaoDo(db); TT_In(ed, "MAI", "hien=" + n); PhienThuyLuc.XongLenh("Đã hiện cao độ tim ống ở " + n + " chỗ (m so với sàn, layer không in " + TT_LAYER_CAODO + ")."); return; }
            if (viec == "An" || viec == "Xoa")
            {
                int n;
                using (Transaction tr = db.TransactionManager.StartTransaction()) { n = TT_XoaTheoDau(db, tr, viec == "An" ? "caodo" : "noc", "1"); tr.Commit(); }
                if (viec == "Xoa") TT_CapNhatMai(doc);
                TT_In(ed, "MAI", (viec == "An" ? "an=" : "xoa=") + n);
                PhienThuyLuc.XongLenh(viec == "An" ? "Đã ẩn chữ cao độ." : "Đã xoá " + n + " đường nóc: ống trở về cao tim ống của tầng.");
                return;
            }

            KiemDonVi(doc); // trước mọi phép đổi m -> đơn vị bản vẽ (Lenh.cs)
            bool cung = TT_CungBanVe(doc); double hien = 6, noc = 7.5, buoc = MaiNha.BUOC; string kieu = "Keo"; // quy ước plugin, chỉ dùng khi chưa quét
            List<Point3d[]> moi = new List<Point3d[]>(); List<ObjectId> sua = new List<ObjectId>(); int tang = -1; DuLieuQuet dq = PhienThuyLuc.DuLieu;
            if (viec == "Tudong")
            {
                tang = TT_TangMai(ed, dq);
                Point3d[] t = TT_NocTuNhan(dq, tang);
                if (t == null) { TT_BaoTl(ed, "Không nhận được nóc: " + dq.Tang[tang].Ten + " không có ống nhánh. Chạy lại, nhánh Chon để chỉ đường nóc."); return; }
                moi.Add(t);
            }
            else TT_ChonNoc(ed, db, moi, sua);
            if (moi.Count + sua.Count == 0) { TT_BaoTl(ed, "Chưa có đường nóc nào."); return; }

            // mặc định: đường nóc đang sửa; không có thì cao tim ống của tầng và độ dốc quy ước
            if (cung && moi.Count > 0)
            {
                if (tang < 0) tang = TT_TimTang(dq, TT_Giua(moi[0]));
                if (tang >= 0 && !double.IsNaN(dq.Tang[tang].CaoOng)) { hien = dq.Tang[tang].CaoOng; noc = TT_CaoNocMd(dq, tang, moi, hien); }
            }
            if (sua.Count > 0)
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    NocMai n = TT_NocTu(TT_DocXData((Entity)tr.GetObject(sua[0], OpenMode.ForRead)));
                    if (n != null) { noc = n.ZNoc; hien = n.ZHien; buoc = n.Buoc; kieu = n.Kieu == MaiNha.CAP ? "Giatcap" : "Keo"; }
                    tr.Commit();
                }
            kieu = TT_HoiTu(ed, "Kiểu mái [Keo/Giatcap] <" + kieu + ">: ", new string[] { "Keo", "Giatcap" }, kieu);
            noc = TT_HoiSo(ed, "Cao tim ống ở nóc so với sàn (m) <" + SoVn.VietGon(noc, 3) + ">: ", "m", noc, true, TT_CAO_MIN, TT_CAO_MAX);
            hien = TT_HoiSo(ed, "Cao tim ống ở mái hiên so với sàn (m) <" + SoVn.VietGon(hien, 3) + ">: ", "m", hien, true, TT_CAO_MIN, TT_CAO_MAX);
            if (kieu == "Giatcap") buoc = TT_HoiSo(ed, "Chiều dài mỗi cấp (m) <" + SoVn.VietGon(buoc, 3) + ">: ", "m", buoc, true, 0.5, 1000);

            Dictionary<string, string> kv = TT_KvNoc(kieu == "Giatcap" ? MaiNha.CAP : MaiNha.KEO, noc, hien, buoc);
            int xoa = TT_DatNoc(doc, moi, sua, kv, viec == "Tudong" ? tang : -1);
            TT_In(ed, "MAI", "noc=" + (moi.Count + sua.Count) + " kieu=" + kv["kieu"] + " z_noc=" + kv["z_noc"] + " z_hien=" + kv["z_hien"] + " buoc=" + kv["buoc"] + " xoa=" + xoa);
            PhienThuyLuc.XongLenh("Đã đặt " + (moi.Count + sua.Count) + " đường nóc" + (cung ? ": cao độ ống theo mái, bấm Tính để có kết quả mới." : ", áp dụng khi quét bản vẽ."));
        }

        /// Đường nóc máy tự nhận của một tầng, WCS; null = tầng không có ống nhánh.
        static Point3d[] TT_NocTuNhan(DuLieuQuet dq, int tang)
        {
            double[] t = MaiNha.TuNhan(PhienThuyLuc.Mang, tang); if (t == null) return null;
            TangQuet g = dq.Tang[tang];
            return new Point3d[] { new Point3d(t[0] / dq.HeSoMet + g.GocX, t[1] / dq.HeSoMet + g.GocY, 0), new Point3d(t[2] / dq.HeSoMet + g.GocX, t[3] / dq.HeSoMet + g.GocY, 0) };
        }

        /// Cao tim ống ở nóc theo độ dốc quy ước, từ cao tim ống ở mái hiên. noc: mọi nóc của tầng, bề rộng mái đo tới nóc gần nhất như lúc áp mái.
        static double TT_CaoNocMd(DuLieuQuet dq, int tang, List<Point3d[]> noc, double hien)
        {
            List<NocMai> ds = noc.ConvertAll(p => { NocMai n = new NocMai(); TT_HeChung(dq, tang, p[0], out n.X1, out n.Y1); TT_HeChung(dq, tang, p[1], out n.X2, out n.Y2); return n; });
            return Math.Round(hien + MaiNha.DOC * MaiNha.BeRong(PhienThuyLuc.Mang, tang, ds), 1);
        }

        /// Hai chỉ số là một tầng: trùng nhau, hoặc hai tờ cùng cao độ mà một tờ đã gộp sang tờ kia (không còn nút nào).
        static bool TT_MotTang(DuLieuQuet dq, int a, int b)
        {
            if (a < 0 || a == b) return a == b;
            TangQuet p = dq.Tang[a], q = dq.Tang[b]; List<NutMang> nut = PhienThuyLuc.Mang.Nut;
            return Math.Abs(p.CaoSan - q.CaoSan) <= 0.05 && Math.Abs(p.CaoOng - q.CaoOng) <= 0.05 && !(nut.Exists(n => n.Tang == a) && nut.Exists(n => n.Tang == b));
        }

        /// Ghi đường nóc lên bản vẽ và áp vào phiên. tangThay ≥ 0: xoá nóc cũ của tầng đó trước. Trả số nóc đã xoá.
        static int TT_DatNoc(Document doc, List<Point3d[]> moi, List<ObjectId> sua, Dictionary<string, string> kv, int tangThay)
        {
            Database db = doc.Database; DuLieuQuet dq = PhienThuyLuc.DuLieu; int xoa = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_LayerAn(db, tr, TT_LAYER_NOC, 6);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
                if (tangThay >= 0)
                    foreach (Line l in TT_CacNoc(db, tr)) if (TT_MotTang(dq, TT_TimTang(dq, TT_Giua(l)), tangThay)) { l.UpgradeOpen(); l.Erase(); xoa++; }
                foreach (Point3d[] p in moi) { Line l = TT_LineNoc(p[0], p[1]); ms.AppendEntity(l); tr.AddNewlyCreatedDBObject(l, true); TT_GhiXData(db, tr, l, kv); }
                foreach (ObjectId id in sua) TT_GhiXData(db, tr, (Entity)tr.GetObject(id, OpenMode.ForWrite), kv);
                tr.Commit();
            }
            TT_CapNhatMai(doc);
            return xoa;
        }

        /// Tầng đặt mái: tầng cao nhất có đầu phun (cả mạng không có thì có ống); nhiều tầng thì hỏi.
        static int TT_TangMai(Editor ed, DuLieuQuet dq)
        {
            int md = TT_TangMaiMd(dq);
            return dq.Tang.Count < 2 ? md : (int)Math.Round(TT_HoiSo(ed, "Mái của tầng thứ mấy trong bảng tầng (1 đến " + dq.Tang.Count + ") <" + (md + 1) + ">: ", "", md + 1, true, 1, dq.Tang.Count)) - 1;
        }

        static int TT_TangMaiMd(DuLieuQuet dq)
        {
            MangOng m = PhienThuyLuc.Mang; bool coDau = m.Nut.Exists(n => n.Loai == LoaiNut.DauPhun); int md = -1;
            foreach (NutMang n in m.Nut)
                if ((!coDau || n.Loai == LoaiNut.DauPhun) && (md < 0 || dq.Tang[n.Tang].CaoSan > dq.Tang[md].CaoSan)) md = n.Tang;
            return Math.Max(0, md); // mạng trống: TuNhan trả null, lệnh báo
        }

        /// Chọn Line / Polyline có sẵn (mỗi cạnh một nóc; đường nóc đã có ⇒ sửa số liệu), Enter ⇒ bấm từng cặp điểm.
        static void TT_ChonNoc(Editor ed, Database db, List<Point3d[]> moi, List<ObjectId> sua)
        {
            PromptSelectionOptions so = new PromptSelectionOptions(); so.MessageForAdding = "\nChọn Line / Polyline làm đường nóc <Enter = bấm 2 điểm>: ";
            PromptSelectionResult r = ed.GetSelection(so, new SelectionFilter(new TypedValue[] { new TypedValue((int)DxfCode.Start, "LINE,LWPOLYLINE") }));
            if (r.Status == PromptStatus.Cancel) throw new System.Exception("đã huỷ, bản vẽ không đổi");
            if (r.Status == PromptStatus.OK)
            {
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    foreach (ObjectId id in r.Value.GetObjectIds())
                    {
                        Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); Line l = e as Line; Polyline p = e as Polyline;
                        if (l != null && string.Equals(l.Layer, TT_LAYER_NOC, StringComparison.OrdinalIgnoreCase)) sua.Add(id);
                        else if (l != null) TT_ThemCap(ed, moi, l.StartPoint, l.EndPoint);
                        else if (p != null) for (int i = 0; i < (p.Closed ? p.NumberOfVertices : p.NumberOfVertices - 1); i++) TT_ThemCap(ed, moi, p.GetPoint3dAt(i), p.GetPoint3dAt((i + 1) % p.NumberOfVertices));
                    }
                    tr.Commit();
                }
                return;
            }
            for (int i = 1; i <= 100; i++)
            {
                bool enter; Point3d a = TT_HoiDiem(ed, "Điểm đầu đường nóc thứ " + i + " <Enter = hết>: ", true, out enter);
                if (enter) return;
                TT_ThemCap(ed, moi, a, TT_HoiDiem(ed, "Điểm cuối đường nóc thứ " + i + ": ", false, out enter));
            }
        }

        static void TT_ThemCap(Editor ed, List<Point3d[]> ds, Point3d a, Point3d b)
        {
            if (Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y) < 1e-6) { TT_BaoTl(ed, "Bỏ một đường nóc hai điểm trùng nhau."); return; }
            ds.Add(new Point3d[] { a, b });
        }

        static Line TT_LineNoc(Point3d a, Point3d b) { Line l = new Line(new Point3d(a.X, a.Y, 0), new Point3d(b.X, b.Y, 0)); TT_ByLayer(l, TT_LAYER_NOC); return l; }

        static Point3d TT_Giua(Line l) { return l.StartPoint + (l.EndPoint - l.StartPoint) / 2; }
        static Point3d TT_Giua(Point3d[] p) { return p[0] + (p[1] - p[0]) / 2; }

        static Dictionary<string, string> TT_KvNoc(string kieu, double zNoc, double zHien, double buoc)
        {
            Dictionary<string, string> kv = new Dictionary<string, string>();
            kv["noc"] = "1"; kv["kieu"] = kieu; kv["z_noc"] = SoVn.Inv(zNoc, 4); kv["z_hien"] = SoVn.Inv(zHien, 4); kv["buoc"] = SoVn.Inv(buoc, 4);
            return kv;
        }

        /// XData ⇒ NocMai (chưa có toạ độ); null = thiếu cao độ.
        static NocMai TT_NocTu(Dictionary<string, string> xd)
        {
            NocMai n = new NocMai(); n.ZNoc = TT_SoXd(xd, "z_noc"); n.ZHien = TT_SoXd(xd, "z_hien"); double b = TT_SoXd(xd, "buoc"); string k;
            if (double.IsNaN(n.ZNoc) || double.IsNaN(n.ZHien)) return null;
            if (xd.TryGetValue("kieu", out k) && k == MaiNha.CAP) n.Kieu = MaiNha.CAP;
            if (b > 0) n.Buoc = b;
            return n;
        }

        /// Đường nóc nằm trong khung tầng nào thì vào DuLieuQuet.Noc của tầng đó.
        static void TT_ThemNoc(DuLieuQuet dq, Entity e)
        {
            Line l = e as Line; NocMai n = l == null ? null : TT_NocTu(TT_DocXData(l)); const string THIEU = "Có nét trên layer " + TT_LAYER_NOC + " không phải đường nóc có cao độ: bỏ qua — chạy PCCC_TT_MAI, nhánh Chon, chọn nét đó.";
            if (n == null) { if (!dq.CanhBao.Contains(THIEU)) dq.CanhBao.Add(THIEU); return; }
            n.Tang = TT_TimTang(dq, TT_Giua(l)); if (n.Tang < 0) return;
            TT_HeChung(dq, n.Tang, l.StartPoint, out n.X1, out n.Y1); TT_HeChung(dq, n.Tang, l.EndPoint, out n.X2, out n.Y2); dq.Noc.Add(n);
        }

        static List<Line> TT_CacNoc(Database db, Transaction tr)
        {
            List<Line> ds = new List<Line>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                Line l = tr.GetObject(id, OpenMode.ForRead, false) as Line;
                if (l != null && string.Equals(l.Layer, TT_LAYER_NOC, StringComparison.OrdinalIgnoreCase)) ds.Add(l);
            }
            return ds;
        }

        /// Đường nóc vừa đổi: phiên đang mở của bản vẽ này dựng lại mạng ngay, khỏi quét lại; chữ cao độ đang hiện thì vẽ lại.
        static void TT_CapNhatMai(Document doc)
        {
            if (!TT_CungBanVe(doc)) return;
            DuLieuQuet dq = PhienThuyLuc.DuLieu; dq.Noc.Clear(); bool hien;
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (Line l in TT_CacNoc(doc.Database, tr)) TT_ThemNoc(dq, l);
                hien = TT_XoaTheoDau(doc.Database, tr, "caodo", "1") > 0;
                tr.Commit();
            }
            PhienThuyLuc.DoiMai();
            if (hien) TT_HienCaoDo(doc.Database);
        }

        /// Chữ cao độ tim ống (m so với sàn) ở mọi nút của mạng; một chỗ nhiều cao độ thì ghi cả. Trả số chữ.
        static int TT_HienCaoDo(Database db)
        {
            DuLieuQuet dq = PhienThuyLuc.DuLieu; MangOng m = PhienThuyLuc.Mang; Dictionary<string, List<double>> cho = new Dictionary<string, List<double>>(); Dictionary<string, NutMang> nut = new Dictionary<string, NutMang>();
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai == LoaiNut.Hong) continue;
                string k = n.Tang + "|" + Math.Round(n.X, 2) + "|" + Math.Round(n.Y, 2); double z = Math.Round(n.Z - dq.Tang[n.Tang].CaoSan, 2);
                if (!cho.ContainsKey(k)) { cho[k] = new List<double>(); nut[k] = n; }
                if (!cho[k].Contains(z)) cho[k].Add(z);
            }
            double cao = PhienThuyLuc.CaoChuSoDo() / dq.HeSoMet;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_XoaTheoDau(db, tr, "caodo", "1"); TT_LayerAn(db, tr, TT_LAYER_CAODO, 4);
                ObjectId kieu = DamBaoKieuChu(db, tr); BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
                Dictionary<string, string> dau = new Dictionary<string, string>(); dau["caodo"] = "1";
                foreach (KeyValuePair<string, List<double>> c in cho)
                {
                    NutMang n = nut[c.Key]; TangQuet t = dq.Tang[n.Tang]; c.Value.Sort();
                    DBText chu = TT_Chu(n.X / dq.HeSoMet + t.GocX + 0.3 * cao, n.Y / dq.HeSoMet + t.GocY + 0.3 * cao, string.Join(" / ", c.Value.ConvertAll<string>(z => (z >= 0 ? "+" : "") + SoVn.Viet(z, 2)).ToArray()),
                        cao, 0, TT_LAYER_CAODO, kieu, TextHorizontalMode.TextLeft, TextVerticalMode.TextBase);
                    ms.AppendEntity(chu); tr.AddNewlyCreatedDBObject(chu, true); TT_GhiXData(db, tr, chu, dau);
                }
                tr.Commit();
            }
            return cho.Count;
        }

        static void TT_LayerAn(Database db, Transaction tr, string ten, short mau)
        {
            ((LayerTableRecord)tr.GetObject(TT_DamBaoLayerSoDo(db, tr, ten, mau, LineWeight.ByLineWeightDefault, "Continuous"), OpenMode.ForWrite)).IsPlottable = false;
        }

        /// Cao độ ống (m so với sàn) của spec, bắt buộc có và đúng miền.
        static double TT_CaoOp(Dictionary<string, object> o, string khoa)
        {
            return TT_KiemCao(LaySo(o, khoa, double.NaN), khoa, "cao tim ống so với sàn");
        }

        static double TT_KiemCao(double z, string khoa, string la)
        {
            if (!(z >= TT_CAO_MIN && z <= TT_CAO_MAX)) throw new System.Exception("\"" + khoa + "\" là " + la + ", MÉT, trong khoảng " + TT_CAO_MIN + " đến " + TT_CAO_MAX);
            return z;
        }

        static bool TT_Trung(Point3d a, Point3d b, double hoa) { return Math.Abs(a.X - b.X) < hoa && Math.Abs(a.Y - b.Y) < hoa; }

        /// Thao tác spec "mai": noc [[x1,y1],[x2,y2],...] mỗi hai điểm một đường nóc; z_noc, z_hien (m so với sàn); kieu "keo" | "cap"; buoc (m).
        static void OpMai(GoiSpec g, Dictionary<string, object> o)
        {
            List<Point3d> p = DsP(g, Lay(o, "noc"), "noc"); string kieu = LayChu(o, "kieu", MaiNha.KEO); double buoc = LaySo(o, "buoc", MaiNha.BUOC);
            if (p.Count < 2 || p.Count % 2 != 0) throw new System.Exception("\"noc\" cần số điểm chẵn: mỗi hai điểm một đường nóc");
            if (kieu != MaiNha.KEO && kieu != MaiNha.CAP) throw new System.Exception("\"kieu\" là \"" + MaiNha.KEO + "\" (theo kèo) hoặc \"" + MaiNha.CAP + "\" (giật cấp)");
            if (!(buoc >= 0.5)) throw new System.Exception("\"buoc\" là chiều dài mỗi cấp, mét, từ 0,5");
            for (int i = 0; i < p.Count; i += 2) if (p[i].DistanceTo(p[i + 1]) < 1e-6) throw new System.Exception("đường nóc thứ " + (i / 2 + 1) + " có hai điểm trùng nhau");
            Dictionary<string, string> kv = TT_KvNoc(kieu, TT_CaoOp(o, "z_noc"), TT_CaoOp(o, "z_hien"), buoc);
            TT_LayerAn(g.Db, g.Tr, TT_LAYER_NOC, 6);
            double hoa = 0.001 / HeSoMet(g.Db); // 1 mm: đúng hai điểm của nóc cũ thì thay, chồng nhau thì cao độ lấy nóc cao hơn
            for (int i = 0; i < p.Count; i += 2)
                foreach (Line c in TT_CacNoc(g.Db, g.Tr))
                    if ((TT_Trung(c.StartPoint, p[i], hoa) && TT_Trung(c.EndPoint, p[i + 1], hoa)) || (TT_Trung(c.StartPoint, p[i + 1], hoa) && TT_Trung(c.EndPoint, p[i], hoa))) { c.UpgradeOpen(); c.Erase(); g.Xoa++; }
            for (int i = 0; i < p.Count; i += 2) { Line l = TT_LineNoc(p[i], p[i + 1]); Them(g, l); TT_GhiXData(g.Db, g.Tr, l, kv); }
        }
    }
}
