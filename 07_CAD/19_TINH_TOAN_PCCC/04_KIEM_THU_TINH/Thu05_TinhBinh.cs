// Thu05_TinhBinh.cs — lõi thuần của thao tác binh, duong_thoat (05_NEN_TANG_TINH/cad/TinhBinh.cs). Trị số trong ca là số thử, định mức thật đọc ở 03_DU_LIEU/bo_tri_chuong_exit.json.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Binh;

public class Thu05_TinhBinh
{
    static KhuBinh K(double m2, double dm, int cum) { return new KhuBinh { M2 = m2, DinhMuc = dm, Cum = cum }; }
    static List<CumBinh> Dem(double duTru, int moiKe, params KhuBinh[] k) { return TinhBinh.Dem(k.ToList(), duTru, moiKe, 2, 1, 100); }
    static List<double[]> P(params double[] v) { return Enumerable.Range(0, v.Length / 2).Select(i => new double[] { v[2 * i], v[2 * i + 1] }).ToList(); }
    static string In(List<double[]> p) { return string.Join(" ", p.Select(q => ThuKiem.In(Math.Round(q[0], 2)) + "," + ThuKiem.In(Math.Round(q[1], 2)))); }

    public static void Chay(ThuKiem k)
    {
        // ---- số bình ----
        List<CumBinh> c = Dem(0, 2, K(607, 100, 0)); k.Dung("BINH 607 m2 mức cao: 6,07 làm tròn lên 7 bình, 4 kệ", c[0].So == 7 && c[0].Ke == 4 && c[0].DuTru == 0, c[0].So + " " + c[0].Ke);
        c = Dem(0, 2, K(600, 150, 0)); k.Dung("BINH chia chẵn 600/150 là 4, không thành 5", c[0].So == 4 && c[0].Ke == 2, c[0].So + "");
        c = Dem(0, 2, K(120, 150, 0)); k.Dung("BINH tầng nhỏ vẫn ít nhất 2 bình", c[0].So == 2 && c[0].Ke == 1, c[0].So + "");
        c = Dem(0, 2, K(80, 150, 0)); k.Dung("BINH tầng dưới 100 m2 thì 1 bình", c[0].So == 1 && c[0].Ke == 1, c[0].So + "");
        c = Dem(0, 2, K(100, 100, 0), K(300, 300, 0)); k.Dung("BINH hai mức trong một khu cộng phần lẻ: 1 + 1 = 2", c.Count == 1 && c[0].So == 2, c[0].So + "");
        c = Dem(0, 2, K(160, 150, 0), K(160, 150, 1)); k.Dung("BINH hai khu ngăn nhau tính riêng: 2 + 2, không phải 3", c.Count == 2 && c[0].So == 2 && c[1].So == 2, string.Join(" ", c.Select(x => x.So)));
        c = Dem(0, 2, K(50, 150, 0), K(60, 150, 1)); k.Dung("BINH mỗi khu ngăn riêng ít nhất 1, cả tầng đủ 2 thì không thêm", c.Sum(x => x.So) == 2 && c.All(x => x.So == 1), string.Join(" ", c.Select(x => x.So)));
        c = Dem(10, 2, K(800, 100, 0)); k.Dung("BINH dự trữ 10 %: 8 + 1 = 9 bình, 5 kệ", c[0].So == 8 && c[0].DuTru == 1 && c[0].Ke == 5, c[0].So + " " + c[0].DuTru + " " + c[0].Ke);
        c = Dem(0, 1, K(800, 100, 0)); k.Dung("BINH mỗi chỗ một bình: 8 chỗ", c[0].Ke == 8, c[0].Ke + "");
        k.Nem("BINH chưa khai mức thì không tính", () => Dem(0, 2, K(800, 0, 0)));

        // ---- nắn tuyến ----
        Func<double[], double[], bool> duoc = (a, b) => true;
        List<double[]> p = TinhBinh.Nan(P(0, 0, 0, 5, 1, 6, 10, 6), duoc); k.Chu("TUYEN đoạn chéo ngắn giữa hai đoạn dài thành một góc", In(p), "0,0 0,6 10,6");
        p = TinhBinh.Nan(P(0, 0, 1, 1, 10, 1), duoc); k.Chu("TUYEN từ cửa đi vuông góc vào tim hành lang", In(p), "0,0 0,1 10,1");
        p = TinhBinh.Nan(P(0, 0, 0, 1, 10, 1.2, 10, 8), duoc); k.Chu("TUYEN đoạn lệch ngang dưới 5 độ đặt cho thẳng", In(p), "0,0 0,1 10,1 10,8");
        p = TinhBinh.Nan(P(0, 0, 1, 1, 10, 1), (a, b) => false); k.Chu("TUYEN nắn mà vướng tường thì để nguyên", In(p), "0,0 1,1 10,1");
        p = TinhBinh.Nan(P(0, 0, 3, 4, 20, 4), duoc); k.Chu("TUYEN chéo dài qua phòng rộng không bị bẻ vuông", In(p), "0,0 3,4 20,4");

        // Hành lang rộng 2 m, tim y = 1, vẽ xiên 1/20; tuyến dò được lệch 0,2 m
        Func<double, double, double, double, double> ho = (x, y, dx, dy) => { double e = 1 + x / 20 - y; return dy > 0 ? e + 1 : 1 - e; };
        p = TinhBinh.CanGiua(P(0, -1, 0, 1.2, 10, 1.2, 10, 5), 4, ho, duoc); k.Chu("TUYEN vào đúng giữa hành lang xiên, hai đầu không đổi", In(p), "0,-1 0,1 10,1.5 10,5");
        p = TinhBinh.CanGiua(P(0, -1, 0, 1.2, 10, 1.2, 10, 5), 1.5, ho, duoc); k.Chu("TUYEN chỗ rộng thì không dời", In(p), "0,-1 0,1.2 10,1.2 10,5");
        p = TinhBinh.CanGiua(P(0, -1, 0, 1.2, 10, 1.2, 10, 5), 4, ho, (a, b) => false); k.Chu("TUYEN dời mà vướng thì giữ tuyến cũ", In(p), "0,-1 0,1.2 10,1.2 10,5");
        k.So("TUYEN nhánh nhập vào chỗ gần nhất của tuyến", TinhBinh.GanNhat(P(0, 0, 10, 0, 10, 5), new double[] { 9.7, 2 })[2], 0.3, 1e-9);

        // ---- mũi tên ----
        List<double[]> m = TinhBinh.MuiTen(P(0, 0, 9, 0, 9, 3), 0.7, 3); k.Dung("MUI TEN 9 m + 3 m, cách 3 m: 4 mũi tên", m.Count == 4, m.Count + "");
        k.Dung("MUI TEN theo hướng đi", m[0][2] == 1 && m[3][3] == 1);
        k.Dung("MUI TEN không vắt qua chỗ gãy", TinhBinh.MuiTen(P(0, 0, 9, 0, 9, 0.75), 0.7, 3).All(q => q[3] == 0));
        k.Dung("MUI TEN tuyến ngắn vẫn có một", TinhBinh.MuiTen(P(0, 0, 0.8, 0), 0.7, 3).Count == 1);
    }
}
