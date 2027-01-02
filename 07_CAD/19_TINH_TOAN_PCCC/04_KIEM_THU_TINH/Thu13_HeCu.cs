// Thu13_HeCu.cs — phép tính 13, lượt tự động: nhận hệ cũ theo chỗ (copy mặt bằng, quét một phần), quạt gắn tường ngoài, trả phiên về trước lượt.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_HeCu
{
    const int NG = HeCuHk.NGOAI;

    public static void Chay(ThuKiem k)
    {
        Gan(k);
        // Khúc ranh giáp ngoài từ (21;10) tới (29;10); ống ngoặt ở (27;10)
        VungTd v = Vung(0, 0, 30, 10); v.ChoNgoai.Add(new double[] { 25, 10, 8 });
        HeTd t = new HeTd { Vung = { v } };
        Func<double, double, bool> o = delegate(double x, double y) { return ChonQuatHk.OMatNgoai(t, new double[] { x, y }); };
        k.Dung("HK-HC quạt ở giữa khúc ranh giáp ngoài, dời tới chỗ ống ngoặt: vẫn là quạt gắn tường", o(25, 10) && o(27, 10) && o(29, 10) && o(27, 10.009));
        k.Dung("  ngoài khúc đó, ở cạnh khác, ở trục cách tường: trục đứng", !o(30, 10) && !o(27, 0) && !o(27, 10.5) && !o(27, 9));
        try { Phien(k); } finally { PhienHutKhoi.BanVe = "truoc.dwg"; PhienHutKhoi.DatVung("a.dwg", new List<VungHk>(), null); PhienHutKhoi.LuuY.Clear(); PhienHutKhoi.BanVe = ""; PhienHutKhoi.DauBanVe = ""; }
    }

    static VungTd Vung(double x, double y, double rong, double cao)
    {
        VungHk v = new VungHk { Bien = new List<double[]> { new double[] { x, y }, new double[] { x + rong, y }, new double[] { x + rong, y + cao }, new double[] { x, y + cao } }, A = rong * cao };
        v.Ts = ThamSoHk.TaoVung("KARAOKE", v.A);
        return new VungTd { V = v, Ten = "KARAOKE" };
    }
    /// Hệ của lượt này ở mặt bằng tang, vùng 10 x 10 m tại x = 100 x tang + dx.
    static HeTd He(string ten, int tang, double dx = 0) { return new HeTd { Ten = ten, Tang = tang, Vung = { Vung(100 * tang + dx, 0, 10, 10) } }; }
    /// Hệ cũ ở mặt bằng cho: quạt (nếu có), một miệng, một đoạn ống trong vùng của mặt bằng đó.
    static IEnumerable<DauHk> Cu(string ten, int cho, bool quat = true, bool net = true, double xa = 40, double dx = 0)
    {
        double[] p = { cho == NG ? -500 : 100 * cho + 5 + dx, 5 };
        if (cho != NG) xa = 0;
        if (quat) yield return new DauHk { Ten = ten, Cho = cho, Quat = true, P = p, Xa = xa };
        for (int i = 0; net && i < 2; i++) yield return new DauHk { Ten = ten, Cho = cho, P = p, Xa = xa, Mieng = i == 0 };
    }
    /// "tên từng hệ | cũ@mặt bằng>mới | hệ thừa"
    static string Ra(HeTd[] ds, params IEnumerable<DauHk>[] cu)
    {
        List<string> thua;
        List<HeTd> l = ds.ToList();
        List<DoiTenHk> doi = HeCuHk.Gan(l, cu.SelectMany(c => c).ToList(), out thua);
        return string.Join(" ", l.Select(h => h.Ten)) + " | " + string.Join(" ", doi.Select(d => d.Cu + "@" + d.Cho + ">" + d.Moi)) + " | " + string.Join(" ", thua);
    }

    static void Gan(ThuKiem k)
    {
        const string P1 = "HK-T1-P", P2 = "HK-T2-P";
        k.Chu("HK-HC bản vẽ chưa có hệ nào", Ra(new[] { He(P1, 1) }), P1 + " |  | ");
        k.Chu("  chạy lại: giữ tên", Ra(new[] { He(P1, 1), He(P2, 2) }, Cu(P1, 1), Cu(P2, 2)), P1 + " " + P2 + " |  | ");
        HeTd[] khoi = { He("HK-T1-K-K1", 1), He("HK-T1-K-K2", 1, 20) };
        k.Chu("  phòng chia vùng khói, chạy lại: mỗi vùng khói giữ đúng hệ của nó", Ra(khoi, Cu("HK-T1-K-K2", 1, true, true, 0, 20), Cu("HK-T1-K-K1", 1)) + HeCuHk.LaMay("HK-T1-P-K2-2"), "HK-T1-K-K1 HK-T1-K-K2 |  | True");
        HeTd sau = He("HK-T1-K-K1", 1, 20), sau2 = He("HK-T1-K-K2", 1, 40); sau.Vung[0].Khoi = 1; sau.Vung[0].Ten = "KHO K1"; sau2.Vung[0].Khoi = 2; sau2.Vung[0].Ten = "KHO K2";
        k.Chu("HK11 tắt phòng đầu, phòng sau đánh số lại từ K1: hệ cũ giữ số nào thì vùng khói mang số đó", Ra(new[] { sau, sau2 }, Cu("HK-T1-K-K3", 1, true, true, 0, 20), Cu("HK-T1-K-K4", 1, true, true, 0, 40)) + " " + sau.Vung[0].Khoi + sau2.Vung[0].Khoi + " " + sau.Vung[0].Ten + " " + sau2.Vung[0].Ten + " " + Hk.Chu(sau.Vung[0].V.Ts, "HK_VTEN"), "HK-T1-K-K3 HK-T1-K-K4 |  |  34 KHO K3 KHO K4 KHO K3");
        HeTd moi = He("HK-T1-K-K1", 1), cu1 = He("HK-T1-K-K2", 1, 20); moi.Vung[0].Khoi = 1; cu1.Vung[0].Khoi = 2; moi.Vung[0].Ten = cu1.Vung[0].Ten = "KHO";
        k.Chu("  số K mới trùng số hệ cũ đang giữ: lấy số kế", Ra(new[] { moi, cu1 }, Cu("HK-T1-K-K1", 1, true, true, 0, 20)) + " " + moi.Vung[0].Khoi + cu1.Vung[0].Khoi, "HK-T1-K-K2 HK-T1-K-K1 |  |  21");
        k.Chu("  copy mặt bằng, quét một bản: bản trong cửa sổ đổi tên, bản kia không đụng", Ra(new[] { He(P1, 1) }, Cu(P1, 1), Cu(P1, NG)), P1 + "-2 | " + P1 + "@1>" + P1 + "-2 | ");
        k.Chu("  quét lại bản đã đổi tên: dùng đúng tên đó", Ra(new[] { He(P1, 1) }, Cu(P1 + "-2", 1), Cu(P1, NG)), P1 + "-2 |  | ");
        k.Chu("  quét trùm cả gốc lẫn bản sao: hai hệ", Ra(new[] { He(P1, 1), He("HK-T1.2-P", 2) }, Cu(P1, 1), Cu(P1, 2)), P1 + " HK-T1.2-P | " + P1 + "@2>HK-T1.2-P | ");
        k.Chu("  trùm hai bản, còn bản thứ ba ở ngoài: cả hai đổi tên", Ra(new[] { He(P1, 1), He("HK-T1.2-P", 2) }, Cu(P1, 1), Cu(P1, 2), Cu(P1, NG)), P1 + "-2 HK-T1.2-P | " + P1 + "@1>" + P1 + "-2 " + P1 + "@2>HK-T1.2-P | ");
        k.Chu("  chỉ quét mặt bằng phải, máy đánh số lại từ T1: dùng lại tên cũ của mặt bằng đó", Ra(new[] { He(P1, 1) }, Cu(P2, 1), Cu(P1, NG)), P2 + " |  | ");
        k.Chu("  mặt bằng chưa có hệ, tên đã dùng ở nhà khác: thêm số", Ra(new[] { He(P1, 1) }, Cu(P1, NG)), P1 + "-2 |  | ");
        k.Chu("  hai hệ cũ ở một mặt bằng: hành lang nhận hành lang, phòng nhận phòng", Ra(new[] { He("HK-T1-HL", 1), He(P1, 1) }, Cu(P2, 1), Cu("HK-T2-HL", 1)), "HK-T2-HL " + P2 + " |  | ");
        k.Chu("  quạt ngay ngoài mép cửa sổ vẫn là của hệ đó", Ra(new[] { He(P1, 1) }, Cu(P1, 1, false), Cu(P1, NG, true, false, 0.5)), P1 + " |  | ");
        k.Chu("  người dùng xoá quạt ở bản sao: vẫn đổi tên, không lấy quạt của bản kia", Ra(new[] { He(P1, 1) }, Cu(P1, 1, false), Cu(P1, NG)), P1 + "-2 | " + P1 + "@1>" + P1 + "-2 | ");
        k.Chu("  quạt của nhà bên thò vào mặt bằng này: không nhận nhầm", Ra(new[] { He(P1, 1) }, Cu(P2, 1, true, false), Cu(P2, NG, false)), P1 + " |  | ");
        IEnumerable<DauHk> lem = Cu(P2, 1).Select(d => new DauHk { Ten = d.Ten, Cho = 1, Quat = d.Quat, Mieng = d.Mieng, P = new double[] { 130, 5 } });
        k.Chu("  cửa sổ lẹm vào nhà bên: hệ của nhà đó không bị nhận, không bị coi là thừa", Ra(new[] { He(P1, 1) }, lem, Cu(P2, NG, false)) + " // " + Ra(new HeTd[0], lem, Cu(P2, NG, false)), P1 + " |  |  //  |  | ");
        k.Chu("  cửa sổ cắt ngang chính mặt bằng đang làm: vẫn là hệ đó", Ra(new[] { He(P1, 1) }, Cu(P2, 1), Cu(P2, NG, false)), P2 + " |  | ");
        HeTd lemHe = He(P1, 1), duHe = He(P1, 1);
        Ra(new[] { lemHe }, Cu(P2, 1), Cu(P2, NG, false)); Ra(new[] { duHe }, Cu(P2, 1));
        k.Dung("  cửa sổ cắt ngang mặt bằng thì đánh dấu để báo, trùm đủ thì không", lemHe.Lem && !duHe.Lem);
        // Phòng đổi loại giữa hai lượt: hệ cũ (quạt đã kéo, số đã gõ) phải theo phòng, không bị coi là thừa
        const string KG = "HK-T1-KG", AN = "HK-T1-AN";
        k.Chu("  thêm phòng khác công năng, -P tách đôi: phòng cũ giữ hệ cũ", Ra(new[] { He(AN, 1, 20), He(KG, 1) }, Cu(P1, 1)), AN + " " + P1 + " |  | ");
        HeTd hai = He(P1, 1); hai.Vung.Add(Vung(120, 0, 10, 10));
        k.Chu("  hết khác công năng, nhập về -P: giữ một hệ cũ, hệ kia là thừa", Ra(new[] { hai }, Cu(KG, 1), Cu(AN, 1, true, true, 0, 20)), AN + " |  | " + KG);
        k.Chu("  đổi tên phòng, phòng thành gara: vẫn hệ cũ", Ra(new[] { He(P1, 1) }, Cu(KG, 1)) + " // " + Ra(new[] { He("HK-T1-G", 1) }, Cu(P1, 1)), KG + " |  |  // " + P1 + " |  | ");
        k.Chu("  phòng mới cùng loại đứng chỗ khác không giành hệ cũ của phòng vừa đổi loại", Ra(new[] { He(P1, 1, 20), He(KG, 1) }, Cu(P1, 1)), P1 + "-2 " + P1 + " |  | ");
        k.Chu("  hành lang thành kho: hệ hành lang cũ không thành hệ phòng", Ra(new[] { He("HK-T1-K", 1) }, Cu("HK-T1-HL", 1)), "HK-T1-K |  | HK-T1-HL");
        Func<int, double, DauHk[]> keo = delegate(int cho, double xa) { double[] p = { cho == NG ? 105 : 100 * cho + 5, cho == NG ? -60 : 5 }; return new[] { new DauHk { Ten = P1, Cho = cho, Quat = true, P = p, Xa = xa }, new DauHk { Ten = P1, Cho = cho, P = p, Xa = xa / 2 } }; };
        k.Chu("  quạt kéo ra ngoài cửa sổ 40 m kèm ống ra quạt: không phải bản copy", Ra(new[] { He(P1, 1) }, Cu(P1, 1, false), keo(NG, 40)), P1 + " |  | ");
        k.Chu("  quạt kéo sang mặt bằng bên: cũng vậy", Ra(new[] { He(P1, 1), He("HK-T2-HL", 2) }, Cu(P1, 1, false), keo(2, 0)), P1 + " HK-T2-HL |  | ");
        k.Chu("  hệ người dùng bấm tay: không đụng, không tính là thừa", Ra(new[] { He(P1, 1) }, Cu("HK-01", 1), Cu("HK-01", NG)), P1 + " |  | ");
        k.Chu("  mặt bằng không còn vùng phải hút: hệ cũ là thừa", Ra(new HeTd[0], Cu(P1, 1), Cu(P2, NG)), " |  | " + P1);
        k.Chu("  thừa mà là bản sao: đổi tên trước để không xoá nhầm bản kia", Ra(new HeTd[0], Cu(P1, 1), Cu(P1, NG)), " | " + P1 + "@1>" + P1 + "-2 | " + P1 + "-2");
    }

    static void Phien(ThuKiem k)
    {
        PhienHutKhoi.BanVe = "truoc.dwg"; PhienHutKhoi.DatVung("a.dwg", new List<VungHk>(), null); PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh();
        k.Dung("HK-HC phiên trống: không có số gõ", !PhienHutKhoi.CoSoGo());
        ThamSo ten = Hk.Tim(PhienHutKhoi.Ts, "HK_TEN"); ten.GiaTri = "HK-T1-P"; ten.Nguon = NguonSo.Nhap;
        PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { Vung(0, 0, 10, 10).V }, new double[] { 7, 8 }); PhienHutKhoi.DauBanVe = "A"; PhienHutKhoi.LuuHe();
        k.Dung("  tên hệ máy đặt không phải số người dùng gõ", !PhienHutKhoi.CoSoGo());
        Action ve = PhienHutKhoi.Chup(); PhienHutKhoi.DatVung("b.dwg", new List<VungHk>(), null);
        k.Chu("  chưa gõ số nào mà sang bản vẽ khác: không báo bỏ số gõ tay", string.Join(" ", PhienHutKhoi.LuuY.ToArray()), ""); ve();
        ThamSo lx = Hk.Tim(PhienHutKhoi.Ts, "HK_LX"); lx.GiaTri = "33"; lx.Nguon = NguonSo.Nhap; PhienHutKhoi.LuuHe(); PhienHutKhoi.LuuY.Add("cũ");
        List<ThamSo> ts = PhienHutKhoi.Ts; VungHk v = PhienHutKhoi.Vung[0];
        Action traLai = PhienHutKhoi.Chup();
        PhienHutKhoi.DatVung("b.dwg", new List<VungHk>(), null); PhienHutKhoi.DauBanVe = "B"; PhienHutKhoi.DamBaoThamSo(); PhienHutKhoi.LuuHe(); PhienHutKhoi.Tho = new ThoHk();
        traLai();
        k.Dung("  dừng giữa lượt: phiên, hệ đã lưu, bản vẽ về đúng lúc chụp, lưới trang vẫn buộc đúng ô", PhienHutKhoi.Ts == ts && PhienHutKhoi.Vung.Count == 1 && PhienHutKhoi.Vung[0] == v && PhienHutKhoi.BanVe == "a.dwg" && PhienHutKhoi.DauBanVe == "A" && PhienHutKhoi.Goc[0] == 7
            && PhienHutKhoi.Tho == null && PhienHutKhoi.HeVung == "HK-T1-P" && string.Join(" ", PhienHutKhoi.DsHe().ToArray()) == "HK-T1-P" && string.Join(" ", PhienHutKhoi.LuuY.ToArray()) == "cũ");
        PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); PhienHutKhoi.Vung.Clear();
        k.Dung("  số gõ nằm ở hệ đã lưu cũng tính", PhienHutKhoi.CoSoGo());
    }
}
