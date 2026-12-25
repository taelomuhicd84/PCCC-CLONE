// Vẽ bảng tính sụt áp, thiết bị đóng cắt (BangDn: tiêu đề nhiều tầng, ô gộp) thành MỘT Table: dòng tên, tiêu đề, các lộ, ghi chú. Màu, lề theo TT_VeBang (KhungCad.cs). C# 5.
using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Dien;

namespace TKPCCC
{
    public partial class Lenh
    {
        static ObjectId TT_VeBangDien(Database db, Transaction tr, BangDn b, Point3d gocTrenTrai, double cao, Dictionary<string, string> dau)
        {
            Table t = new Table();
            // Color bọc đối tượng của AutoCAD: để .NET tự dọn ở luồng khác thì AutoCAD sập lúc có lúc không
            using (Color den = Color.FromRgb(0, 0, 0), xanh = Color.FromRgb(0, 70, 170), nenDau = Color.FromRgb(217, 217, 217), nenMay = Color.FromRgb(221, 235, 247),
                vang = Color.FromRgb(255, 235, 156), doNhat = Color.FromRgb(255, 199, 206))
                try { return TT_DungBangDien(t, db, tr, b, gocTrenTrai, cao, dau, den, xanh, nenDau, nenMay, vang, doNhat); }
                catch (System.Exception) { if (t.ObjectId.IsNull) t.Dispose(); throw; } // chưa vào bản vẽ thì không ai trả hộ
        }

        static ObjectId TT_DungBangDien(Table t, Database db, Transaction tr, BangDn b, Point3d gocTrenTrai, double cao, Dictionary<string, string> dau, Color den, Color xanh, Color nenDau, Color nenMay, Color vang, Color doNhat)
        {
            int nCot = b.Rong.Length, nHang = b.SoHang + 2; // thêm dòng tên ở trên, dòng ghi chú ở dưới
            ObjectId kieu = DamBaoKieuChu(db, tr);
            t.TableStyle = db.Tablestyle;
            t.Position = gocTrenTrai;
            t.LayerId = TT_DamBaoLayerSoDo(db, tr, "PCCC_TT_BANG", 7, LineWeight.ByLineWeightDefault, "Continuous");
            t.SetSize(nHang, nCot);
#pragma warning disable 618 // API thay thế đặt theo từng cạnh của từng ô
            t.HorizontalCellMargin = 0.5 * cao;
            t.VerticalCellMargin = 0.3 * cao;
#pragma warning restore 618
            for (int c = 0; c < nCot; c++) t.Columns[c].Width = b.Rong[c] * cao;
            int[] dong = new int[nHang]; // số dòng chữ của mỗi hàng: AutoCAD tự giãn hàng nhưng sát chữ, dấu tiếng Việt chạm vạch
            foreach (ODn o in b.O) if (o.SoHang == 1) dong[o.Hang + 1] = Math.Max(dong[o.Hang + 1], o.Chu.Split('\n').Length);
            dong[nHang - 1] = b.GhiChu.Count;
            for (int r = 0; r < nHang; r++) t.Rows[r].Height = (r == 0 ? 3.4 : 2.6 + 1.95 * Math.Max(0, dong[r] - 1)) * cao;
            TT_OBangDien(t, 0, 0, 1, nCot, b.Ten, kieu, 1.4 * cao, CellAlignment.MiddleCenter, nenDau, den);
            foreach (ODn o in b.O)
                TT_OBangDien(t, o.Hang + 1, o.Cot, o.SoHang, o.SoCot, o.Chu, kieu, cao, o.CanTrai ? CellAlignment.MiddleLeft : CellAlignment.MiddleCenter,
                    o.TieuDe ? nenDau : o.Muc == MucDat.KhongDat ? doNhat : o.Muc == MucDat.CanhBao ? vang : o.DeXuat ? nenMay : null, o.TieuDe || o.Muc == MucDat.KhongDat || o.Muc == MucDat.CanhBao ? den : o.DeXuat ? xanh : null);
            TT_OBangDien(t, nHang - 1, 0, 1, nCot, string.Join("\n", b.GhiChu.ToArray()), kieu, cao, CellAlignment.MiddleLeft, null, null);
            t.GenerateLayout();
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
            ObjectId id = ms.AppendEntity(t);
            tr.AddNewlyCreatedDBObject(t, true);
            TT_GhiXData(db, tr, t, dau);
            return id;
        }

        static void TT_OBangDien(Table t, int hang, int cot, int soHang, int soCot, string chu, ObjectId kieu, double cao, CellAlignment can, Color nen, Color mauChu)
        {
            if (soHang > 1 || soCot > 1)
                try { t.MergeCells(CellRange.Create(t, hang, cot, hang + soHang - 1, cot + soCot - 1)); } catch (Autodesk.AutoCAD.Runtime.Exception) { } // kiểu bảng gộp sẵn dòng tên
            Cell o = t.Cells[hang, cot];
            o.TextStyleId = kieu; o.TextHeight = cao; o.Alignment = can;
            o.TextString = (chu ?? "").Replace("\\", "\\\\").Replace("{", "\\{").Replace("}", "\\}").Replace("\n", "\\P");
            if (nen != null) o.BackgroundColor = nen;
            if (mauChu != null) o.ContentColor = mauChu;
        }
    }
}
