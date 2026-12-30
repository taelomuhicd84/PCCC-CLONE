// Tự nhận diện vùng phòng trên mặt bằng kiến trúc chưa có polyline kín (người dùng test 13/11, việc 2).
// Bỏ trục và nét không phải tường: kiểu nét có gạch (CENTER, DASHDOT, nét khuất), layer trục / kích thước / cửa / nội thất,
// chữ, kích thước. Lấy nét liền của tường, cột (kể cả nét trong block và biên hatch cột), nối khe THẲNG HÀNG ≤ "ho"
// (ô cửa giữa hai má tường, cột chỉ có hatch), rồi lấy mặt kín NHỎ NHẤT chứa điểm bấm.
// Dùng cho thao tác spec "vung_tu_dong" và PCCC_RAI quét chọn mặt bằng (Rai.cs). Chỉ đọc bản vẽ qua DatabaseServices:
// chạy được trong accoreconsole, không phụ thuộc vùng đang zoom như Editor.TraceBoundary.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using RX = System.Text.RegularExpressions;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string LAYER_VUNG = "PCCC_VUNG";
        // Người dùng 26/11: nét vùng báo cháy màu HỒNG cho dễ nhìn (ACI 230 = 255,0,191; trước là 6 tím sẫm / 7 trắng). Chỉ áp khi tạo layer; layer có sẵn giữ màu.
        const short MAU_VUNG = 230;

        /// Người dùng 26/11: nét vùng PCCC_VUNG mặc định nằm LỚP TRÊN CÙNG (thứ tự vẽ, DrawOrderTable.MoveToTop) và layer màu hồng (kể cả layer có sẵn màu trắng).
        /// Gọi sau mỗi lần thêm polyline vùng vào không gian mô hình. shortcut: nét vẽ SAU đó (đầu báo, dây) vẫn nằm trên vùng; muốn vùng trên hết thì chạy lại sau cùng.
        static void VungLenTren(Transaction tr, BlockTableRecord ms, Entity e)
        {
            try
            {
                DrawOrderTable dot = (DrawOrderTable)tr.GetObject(ms.DrawOrderTableId, OpenMode.ForWrite);
                using (ObjectIdCollection ids = new ObjectIdCollection(new ObjectId[] { e.ObjectId })) dot.MoveToTop(ids);
                LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                using (Color cu = l.Color, moi = Color.FromColorIndex(ColorMethod.ByAci, MAU_VUNG)) if (cu.ColorIndex != MAU_VUNG) { l.UpgradeOpen(); l.Color = moi; }
            }
            catch (System.Exception) { } // không đổi được thứ tự / màu: nét vẫn vẽ, không chặn
        }
        // shortcut: khe thẳng hàng ≤ 3 m coi là ô cửa và nối kín; cửa cuốn, cửa lớn rộng hơn thì truyền "ho" (spec)
        const double HO_CUA_M = 3.0;
        // Người dùng chốt 14/11 "cứ có cửa mình khép lại 1 vùng": khe 3–12 m vẫn khép khi có ký hiệu cửa hoặc là ô cửa trên tường hai nét (CacMat).
        // shortcut: trần 12 m cho cửa cuốn xưởng; cửa rộng hơn thì vẽ polyline PCCC_VUNG.
        const double HO_CUA_MAX_M = 12.0;
        // Người dùng 30/11 (vách lửng hở 1 m không cánh: vùng báo cháy tách 2 vùng): khe từ đầu vách tới tường đối diện ≤ 1,5 m = ô cửa đi (cánh đơn
        // 0,9–1,2 m + khuôn). shortcut: ngưỡng mới chờ người dùng chốt; 3 m (HO_CUA_M) thì E41 (thân tường 3 m cách tường 3 m, người dùng 28/11: một phòng) bị chẻ.
        const double KHE_VACH_M = 1.5;
        // Tên layer so sau khi bỏ dấu và bỏ ký tự không phải chữ, số (A-WALL -> AWALL, "Trục" -> TRUC). Xét LOP_BO trước LOP_TUONG.
        static readonly string[] LOP_BO = { "TRUC", "AXIS", "GRID", "CENTER", "DIM", "CUA", "DOOR", "WINDOW", "NOITHAT", "FURN", "DEFPOINTS" };
        static readonly string[] LOP_TUONG = { "TUONG", "WALL", "COT", "COLUMN", "VACH" };

        /// Băm khoá long (cặp đỉnh a<<32|b): băm mặc định của long là hi ^ lo, cặp đỉnh liền chỉ số trùng mã băm hàng loạt (HashSet thành bậc hai).
        class KhoaLong : IEqualityComparer<long>
        {
            public bool Equals(long a, long b) { return a == b; }
            public int GetHashCode(long x) { unchecked { return (int)(((ulong)x * 0x9E3779B97F4A7C15UL) >> 32); } }
        }
        static readonly KhoaLong KHOA_LONG = new KhoaLong();

        /// Lưới ô vuông chia không gian cho đoạn: tìm đoạn có hộp bao chạm một hộp mà không quét cả danh sách.
        class LuoiDoan
        {
            readonly double c;
            readonly Dictionary<long, List<int>> o = new Dictionary<long, List<int>>(KHOA_LONG);
            readonly int[] dau;
            int lan;
            public LuoiDoan(List<Point2d[]> ds, double canhO)
            {
                c = canhO;
                dau = new int[ds.Count];
                for (int i = 0; i < ds.Count; i++)
                {
                    Point2d a = ds[i][0], b = ds[i][1];
                    long x0 = (long)Math.Floor(Math.Min(a.X, b.X) / c), x1 = (long)Math.Floor(Math.Max(a.X, b.X) / c);
                    long y0 = (long)Math.Floor(Math.Min(a.Y, b.Y) / c), y1 = (long)Math.Floor(Math.Max(a.Y, b.Y) / c);
                    for (long x = x0; x <= x1; x++)
                        for (long y = y0; y <= y1; y++)
                        {
                            List<int> l;
                            long k = (x << 32) ^ (y & 0xffffffffL);
                            if (!o.TryGetValue(k, out l)) { l = new List<int>(); o[k] = l; }
                            l.Add(i);
                        }
                }
            }
            /// Đoạn có ô chạm hộp [x0,x1] x [y0,y1] (mỗi đoạn một lần).
            public List<int> Tim(double x0, double y0, double x1, double y1)
            {
                List<int> kq = new List<int>();
                lan++;
                for (long x = (long)Math.Floor(x0 / c); x <= (long)Math.Floor(x1 / c); x++)
                    for (long y = (long)Math.Floor(y0 / c); y <= (long)Math.Floor(y1 / c); y++)
                    {
                        List<int> l;
                        if (!o.TryGetValue((x << 32) ^ (y & 0xffffffffL), out l)) continue;
                        foreach (int i in l) if (dau[i] != lan) { dau[i] = lan; kq.Add(i); }
                    }
                return kq;
            }
        }

        class NenVung
        {
            public Database Db;
            public Transaction Tr;
            public double Tol;                                                            // sai số nối điểm (2 mm)
            public bool ChiTuong;                                                         // chỉ lấy layer tường, cột (+ PCCC_VUNG)
            public List<Point2d[]> BacKin = new List<Point2d[]>();                        // lượt chỉ-tường: cạnh dài polyline kín cỡ bậc thang trên layer thường (chỉ OXCoThang dùng)
            public List<Point2d[]> NetPhu;                                                // lượt chỉ-tường: LINE layer thường gom riêng, nhận lan can 2 nét (LanCan)
            public HashSet<Point2d[]> NetKin;                                             // cạnh polyline kín mỏng trong NetPhu (LanCanKin): ngưỡng dài 1,2 m thay 2 m
            public List<Point2d[]> NetBo;                                                 // LINE xiên trên layer bỏ (trục...): chỉ để nhận dấu X (TachOX), không làm tường
            public List<Point2d[]> NetVKhuat;                                             // nét xiên của polyline nét đứt nhiều đỉnh: chỉ nhận chữ V của ram dốc (RamDoc)
            public List<Point2d[]> NetKhuat;                                              // nét xiên kiểu nét đứt (dấu X nét khuất, OXKhuat): không làm tường
            public List<Point2d[]> TamGiac;                                               // cạnh polyline kín 3 đỉnh cỡ đầu mũi tên (CoMuiTen, CumThang.cs): lượt chỉ-tường bỏ polyline kín
            public List<Point2d[]> BacKhuat;                                              // nét đứt mọi phương: bậc thang trên mặt cắt vẽ nét khuất (ThangRoi), không làm tường
            public List<Point2d> RamChu = new List<Point2d>();                            // chữ RAM / DỐC: ram dốc không vùng (người dùng 28/11)
            public List<Point2d> ChuBep = new List<Point2d>();                            // chữ BẾP / PANTRY / KITCHEN: chậu trong phòng đó là chậu bếp, không phải lavabo WC (review 01/12)
            public List<KeyValuePair<ObjectId, Extents3d>> Ds = new List<KeyValuePair<ObjectId, Extents3d>>();
            public Extents3d? ToanBo;
            public Dictionary<ObjectId, int> Lop = new Dictionary<ObjectId, int>();      // 0 bỏ, 1 thường, 2 tường
            public Dictionary<ObjectId, bool> Lien = new Dictionary<ObjectId, bool>();   // kiểu nét không có gạch
            public Dictionary<ObjectId, bool> Truc = new Dictionary<ObjectId, bool>();   // kiểu nét gạch chấm (trục CENTER, DASHDOT, PHANTOM)
            public Dictionary<ObjectId, List<Point2d[]>> NetCua = new Dictionary<ObjectId, List<Point2d[]>>(); // đoạn của từng đối tượng, theo chế độ
            public HashSet<string> Mau;                                                   // nét phân vùng mẫu "LAYER|màu" (null = tự nhận từ tường)
            public List<Point2d[]> Cua = new List<Point2d[]>();                           // hộp bao [min, max] ký hiệu cửa (cung cánh, block cửa)
            public List<KeyValuePair<double[], List<Point2d>>> HatchSong = new List<KeyValuePair<double[], List<Point2d>>>(); // hatch một họ nét song song thưa: {góc, bước} -> biên (RamHatch)
            public List<List<Point2d>> GachCheo = new List<List<Point2d>>();             // biên hatch gạch chéo = công trình hiện hữu (người dùng 14/11)
            public bool ChiCua;                                                           // đang đi trong block layer bị bỏ: chỉ gom ký hiệu cửa
            public bool TrongCua;                                                         // đang đi trong block cửa (≤ 3,5 m, có cung cánh): chỉ gom ký hiệu cửa, kể cả layer tường
            public HashSet<string> LopKhoiDam;                                            // layer dầm khi đang đọc block mặt bằng dầm chép đè: khớp mọi màu
            public bool DocDam;                                                           // lượt đọc nét dầm (Mau = nét dầm mẫu)
            public HashSet<string> BoMau;                                                 // khoá "LAYER|màu" bỏ ra (nét dầm khi dựng tường)
            public List<Point2d> KhuKhong = new List<Point2d>();                          // dấu hiệu lõi thang, buồng thang, WC (GomKhu)
            public List<Point2d> KhuChu = new List<Point2d>();                            // riêng chữ phòng WC / VỆ SINH / TOILET (người dùng 23/11)
            public List<Point2d> KhuWc = new List<Point2d>();                             // mọi dấu hiệu WC (block thiết bị vệ sinh + chữ): mặt con khối WC bỏ theo
            public List<Point2d> KhuWcMoi = new List<Point2d>();                          // phần của KhuWc là chữ có tiền tố (P.WC, F.WC, NAM WC; nhận từ 27/12): chính phòng đó là WC, phòng cạnh nó không bị coi là khu rửa tay
            public List<Point2d> SoPhong = new List<Point2d>();                           // tâm chữ số phòng (201, P.201, PN1; không gồm P1): là phòng, không phải khu rửa tay (27/12)
            public List<Point2d> VatDung = new List<Point2d>();                           // tâm hình kín 0,25–0,9 m ngoài tường / cửa (bồn cầu, lavabo nổ rời): GomVatDung
            public List<NetNho> NetNho;                                                   // nét nhỏ ≤ 0,9 m để nhận thiết bị WC theo hình (ThietBiWc.cs); null = không gom
            public List<Point2d[]> NetCabin;                                              // nét thẳng ≤ 2,6 m để nhận cabin thang máy theo hình (DauCabin); null = không gom
            public Dictionary<ObjectId, bool> LopKhongTb = new Dictionary<ObjectId, bool>(); // layer cửa / cột / trục / kích thước: không chứa thiết bị WC (GomNetNho)
            public List<Point2d> Sanh = new List<Point2d>();                              // chữ SẢNH (không THANG), TIẾP TÂN, LỄ TÂN: sảnh chung, vẫn rải (GomKhu)
            public List<List<Point2d>> GiengThang = new List<List<Point2d>>();           // hộp bao block thang máy (GomKhu): như ô X, phòng sát nó ≤ 30 m² = sảnh thang
            public double[] Hop;                                                          // [x0, y0, x1, y1] chỉ đọc đối tượng chạm hộp này (khung chọn nới 5 m); null = đọc hết
            public List<Point2d> MocTruc = new List<Point2d>();                          // tâm ký hiệu trục (GomTruc)
            public List<KeyValuePair<Point2d, double>> Tron = new List<KeyValuePair<Point2d, double>>(); // vòng 0,2–1 m (tâm, bán kính)
            public List<Point2d> ChuNgan = new List<Point2d>();                          // tâm chữ ≤ 5 ký tự
            public List<KeyValuePair<Point2d, string>> NhanTruc = new List<KeyValuePair<Point2d, string>>(); // chữ / ATTRIBUTE ≤ 3 ký tự (tên trục): DoiTangKhung
            public Dictionary<ObjectId, List<KeyValuePair<Point3d, string>>> TrucLong = new Dictionary<ObjectId, List<KeyValuePair<Point3d, string>>>(); // định nghĩa block -> tên trục trong ATTRIBUTE của block con (NhanTrucLong)
            public bool GomCot;                                                           // lượt dựng tường của MatChon: ghi ứng viên cột (L1)
            public List<CotUng> CotUng = new List<CotUng>();                             // polyline kín nhỏ (GhiCotUng), TachCot chọn cột thật
            public List<KeyValuePair<Point2d, string>> KhuTen = new List<KeyValuePair<Point2d, string>>(); // L5: tâm chữ khu không rải -> loại
            public List<Point2d> TenPhong = new List<Point2d>();                         // L8: tâm chữ có "PHÒNG" (tên phòng)
            public List<Point2d> TenChu = new List<Point2d>();                           // L5b: tâm chữ tên bất kỳ (≥ 3 chữ cái: KHO, BẢO VỆ...), không phải chữ khu
            public bool TrongBlockCua;                                                    // đang đi trong block cửa (không tính thẻ ký hiệu): chữ trong đó là nhãn cửa
            public HashSet<Point2d> NhanCua = new HashSet<Point2d>();                    // điểm TenChu lấy từ trong block cửa: không phải tên phòng (L6)
            public HashSet<Point2d> ChuLaKhu = new HashSet<Point2d>();                   // điểm TenChu / TenPhong sinh từ chính chữ khu (WC, VỆ SINH...): không là tên khác (30/11)
            public List<KeyValuePair<List<Point2d>, string>> TenHop = new List<KeyValuePair<List<Point2d>, string>>(); // hộp chữ nhìn thấy (HopChu) + chữ nguyên văn của tên phòng, KHO, trừ tên khu WC / thang (22/12)
            public List<KeyValuePair<Point2d, string>> ChuTho = new List<KeyValuePair<Point2d, string>>(); // mọi chữ ≥ 3 chữ cái, nguyên văn (chỉ để in kèm bo_o_x_lon, 23/12)
            public List<Point2d> TenKhoang = new List<Point2d>();                         // điểm chữ là tên phòng khi nằm trong khoang thang (LaTenKhoang)
            public List<Point2d> TenCan = new List<Point2d>();                           // tâm chữ tên căn "CĂN TM-20", "CĂN HỘ 12" (30/11)
            public List<Point2d> ChuHanhLang = new List<Point2d>();                      // chữ HÀNH LANG: mặt đó giữ tách ở GopMatNho (e) (30/11)
            public List<Point2d[]> ThangBo = new List<Point2d[]>();                      // L7: hộp bao [min, max] ký hiệu thang bộ (GomKhu)
            public Dictionary<Point2d[], Point2d[]> ThangXoay = new Dictionary<Point2d[], Point2d[]>(); // vế thang nét rời xiên: hộp ThangBo -> 4 góc thật (ThangRoi, 30/11)
            public List<Point2d[]> ThangKhuat = new List<Point2d[]>();                    // hộp vế thang có bậc vẽ nét khuất, để riêng ngoài ThangBo
            public Dictionary<Point2d[], Vector2d> ThangHuong = new Dictionary<Point2d[], Vector2d>(); // hộp vế đọc từ nét bậc -> phương nét bậc (ThangRoi); hộp bao của block không có
            public List<KeyValuePair<Point2d, string>> ChuThang = new List<KeyValuePair<Point2d, string>>(); // số bậc, chữ LÊN / XUỐNG / UP / DN: dấu hiệu thang xoay (ThangXoay.cs)
            public List<KeyValuePair<Point2d, double>> TenTang = new List<KeyValuePair<Point2d, double>>(); // tên mặt bằng "MẶT BẰNG ... TẦNG n": tâm, số tầng (GomTenTang)
            public Dictionary<string, bool> Bac = new Dictionary<string, bool>();         // L7: định nghĩa block + tỉ lệ + góc -> có hình bậc (HinhBac)
            public Dictionary<Point2d, Point2d> ChuChen = new Dictionary<Point2d, Point2d>(); // tâm chữ nhìn thấy (WC, KHO, tên phòng) -> điểm chèn: chữ tràn khỏi ô hẹp (ChuVeO)
            public List<Point2d> TenTam = new List<Point2d>();                           // tâm NHÌN THẤY của chữ tên (MText theo khung + căn đoạn): phòng gầm thang (ThangHo, 30/11)
            public List<Point2d> Cham;                                                    // chấm tròn đặc nhỏ: đầu đường đi bậc (GomCham, tam cấp 30/11); null = không gom
            // Luật 05/12 S1 (NetHinh.cs): nét layer bỏ (kính trên layer cửa), hộp WIPEOUT, vòng hatch đã dựng (lan can không hatch), bộ đếm cho dòng net_hinh.
            public List<Point2d[]> NetLopBo;
            public List<Extents3d> Che = new List<Extents3d>();
            public List<List<Point2d>> HatchVong = new List<List<Point2d>>();
            public int DemTextbox, DemChuThich, DemTuongHatch, DemMay;
            public Dictionary<string, int> LopTatIn = new Dictionary<string, int>();     // layer tắt in -> số nét không đọc vì nằm trên layer đó
            public List<List<Point2d>> DaiHatch = new List<List<Point2d>>();              // dải tường hatch layer thường của lượt chỉ-tường (NetHinh.cs DaiMoi)
        }

        /// Ứng viên cột (L1): tâm, hai cạnh hộp bao (m), các đoạn của nó trong danh sách đoạn (cùng mảng, so theo tham chiếu).
        class CotUng
        {
            public Point2d Tam;
            public double R, C;
            public List<Point2d[]> Doan;
        }

        /// Thêm từ lượt dựng phòng (người dùng 20/11: dạy plugin phân vùng như AI, xưởng Quyết Thắng): tâm cột (L1, L2), chữ khu không rải (L5), chữ tên phòng (L8).
        class NhanThem
        {
            public List<Point2d> Cot = new List<Point2d>();
            public List<KeyValuePair<Point2d, string>> KhuTen = new List<KeyValuePair<Point2d, string>>();
            public List<Point2d> TenPhong = new List<Point2d>();
            public List<KeyValuePair<List<Point2d>, string>> TenHop = new List<KeyValuePair<List<Point2d>, string>>(); // xem NenVung (22/12)
            public List<KeyValuePair<Point2d, string>> ChuTho = new List<KeyValuePair<Point2d, string>>(); // xem NenVung (23/12)
            public List<Point2d> TenKhoang = new List<Point2d>();   // xem NenVung
            public List<Point2d> TenChu = new List<Point2d>();      // L5b (review 21/11): phòng có chữ tên bất kỳ không bỏ theo mái che
            public HashSet<Point2d> NhanCua = new HashSet<Point2d>(); // xem NenVung
            public HashSet<Point2d> ChuLaKhu = new HashSet<Point2d>(); public List<Point2d> TenCan = new List<Point2d>(); // xem NenVung (30/11)
            public Dictionary<Point2d, Point2d> ChuDoi = new Dictionary<Point2d, Point2d>(); // tâm chữ tràn sang ô bên -> điểm chèn trong ô của nó (ChuVeO)
            public Point2d ChuO(List<Point2d> hop) { Point2d t = TamO(hop), c; return ChuDoi.TryGetValue(t, out c) ? c : t; }
            /// Chữ tên (hộp chữ hop) thuộc mặt f: tâm chữ nằm trong f, hoặc chữ chưa dời mà f chứa >= CHU_DE hộp chữ (chữ tràn ô nhỏ, tâm rơi vào vách).
            public bool TenThuoc(List<Point2d> hop, List<Point2d> f) { return TrongDaGiac(f, ChuO(hop)) || (!ChuDoi.ContainsKey(TamO(hop)) && PhanTrong(hop, f) >= CHU_DE); }
            public List<Point2d[]> BacKin = new List<Point2d[]>();  // xem NenVung
            public List<Point2d[]> NetPhu = new List<Point2d[]>();  // nét layer thường lượt chỉ-tường: vách hai nét trong mặt nuốt WC (VachHaiNet, 30/11)
            public List<Point2d[]> NetLopBo = new List<Point2d[]>(); // nét liền trên layer bỏ (DIM, CỬA, NỘI THẤT...): chỉ để tìm vách WC trong mặt > 150 m² (Rai.cs)
            public List<Point2d> ChuHanhLang = new List<Point2d>(); // chữ HÀNH LANG (GopMatNho (e), 30/11)
            public List<Point2d[]> ThangBo = new List<Point2d[]>(); // L7: hộp bao ký hiệu thang bộ, khoét khỏi vùng
            public Dictionary<Point2d[], Point2d[]> ThangXoay = new Dictionary<Point2d[], Point2d[]>(); // vế thang xiên: hộp -> 4 góc thật (khoét theo góc xoay, 30/11)
            public List<Point2d[]> ThangKhuat = new List<Point2d[]>(); // hộp vế thang có bậc vẽ nét khuất (phần trên mặt cắt), để riêng ngoài ThangBo: chỉ khoét / bỏ chính chỗ nó nằm (Rai.cs), không dùng để gộp mặt, tìm sảnh thang, xét ô X (chung cư 27/12: dải vế thang hết gộp với phần trước thang, buồng thang kín thành vùng)
            public List<CumBac> CumThang = new List<CumBac>(); // cụm vế thang có dấu, có vế rộng trên 2,5 m hoặc giếng trên 0,3 m (CumThang.cs, 29/12): khoét trọn cụm, tay vịn và nét cắt không làm vách
            public List<VeBac> RongNghi = new List<VeBac>(); // dãy nét như vế thang rộng mà không có dấu thang: giữ vùng, ghi dấu soát
            public Dictionary<Point2d[], Vector2d> ThangHuong = new Dictionary<Point2d[], Vector2d>(); // hộp vế đọc từ nét bậc -> phương nét bậc; hộp bao của block không có (TachBoiThang)
            public List<ThangTron> ThangTron = new List<ThangTron>(); // thang xoay có số bậc hoặc chữ LÊN / XUỐNG (ThangXoay.cs, 24/12)
            public List<Point2d[]> Cua = new List<Point2d[]>();     // hộp ký hiệu cửa: sảnh thang máy ≤ 2 cửa = buồng đệm (người dùng 21/11)
            public List<Point2d> Sanh = new List<Point2d>();        // chữ sảnh chung / tiếp tân: không bỏ như sảnh thang máy (người dùng 21/11)
            public List<Point2d> VatDung = new List<Point2d>();     // bồn cầu, lavabo vẽ nét rời: buồng xí không gộp như sảnh WC (người dùng 21/11)
            public List<KeyValuePair<Point2d, string>> HinhWc = new List<KeyValuePair<Point2d, string>>(); // lavabo / tiểu nam / bồn cầu nhận theo HÌNH (người dùng 30/11, ThietBiWc)
            public List<Point2d[]> NetCabin = new List<Point2d[]>(); // xem NenVung (27/12)
            public List<Point2d[]> Doan = new List<Point2d[]>();    // L6 (review 20/11): nét đã dựng mặt, xét mép hiên có tường (nét đôi) hay không
            public List<List<Point2d>> DuoiLo = new List<List<Point2d>>();    // ô X tầng trên dời xuống chỗ đã trừ khỏi phòng tầng dưới (ChieuThongTang)
            public List<List<Point2d>> DuoiO = new List<List<Point2d>>();     // ô X tầng trên của từng DuoiLo, cùng thứ tự
            public List<List<Point2d>> ThongTang = new List<List<Point2d>>(); // ô X lớn = sảnh / lỗ thông tầng: vùng rải riêng (người dùng 23/11)
            public List<Point2d[]> LanCan = new List<Point2d[]>();  // nét lan can nhận ở lượt chỉ-tường: dải mặt cột – lan can gộp vào phòng (GopMatNho c)
            public List<Point2d> KhuChu = new List<Point2d>();      // chữ phòng WC / VỆ SINH / TOILET: bỏ phòng không xét ngưỡng 60 m² (người dùng 23/11)
            public List<Point2d> KhuWc = new List<Point2d>();       // mọi dấu hiệu WC (block + chữ)
            public List<Point2d> KhuWcMoi = new List<Point2d>(), SoPhong = new List<Point2d>(); // xem NenVung (27/12)
            public List<KeyValuePair<Point2d, double>> TenTang = new List<KeyValuePair<Point2d, double>>(); // tên mặt bằng có số tầng: quét nhiều tầng một lần (người dùng 25/11)
            public List<List<Point2d>> GiengX = new List<List<Point2d>>();    // giếng có dấu X riêng nằm trong ô X lớn: ô lớn không vùng thì thôi, ô lớn coi là có mái thì Rai.cs đưa vào OXNho (27/12)
            public List<List<Point2d>> OXNho = new List<List<Point2d>>();     // ô X nét khuất cỡ giếng (hộp kỹ thuật, lỗ nhỏ): không rải, không làm sảnh thang máy (28/11)
            public List<List<Point2d>> SoatX = new List<List<Point2d>>();     // mặt có dấu X lớn mà có cửa có cánh: giữ vùng, Rai.cs ghi dấu soát
            public List<List<Point2d>> XLon = new List<List<Point2d>>();      // ô X nhận theo mặt (OXMat lon) đã đưa vào ThongTang: bỏ vùng hay gộp với thang đều ghi dấu soát
            public List<Point2d> TenTam = new List<Point2d>();      // tâm nhìn thấy của chữ tên (TamMText): phòng gầm thang (ThangHo, 30/11)
            public List<BacTam> Bac = new List<BacTam>();           // đường đi bậc chấm + mũi tên ngoài vế thang bộ (tam cấp, 30/11)
            public List<List<Point2d>> RamDoc = new List<List<Point2d>>();  // hình ram dốc (chữ V lặp đều: hộp bao dải nét, hoặc biên hai hatch soi gương; RamDoc, RamHatch): không vùng (người dùng 28/11)
            public List<List<Point2d>> RamHatch = new List<List<Point2d>>(); // phần của RamDoc nhận theo hatch: sàn lát chữ V vẽ y như vậy nên luôn có dấu soát
            public List<Point2d> RamChu = new List<Point2d>();      // chữ RAM / DỐC
            public List<Point2d> ChuBep = new List<Point2d>();      // chữ BẾP / PANTRY / KITCHEN (review 01/12): Rai.cs không bỏ phòng bếp chỉ có chậu giống lavabo
            public List<KeyValuePair<Point2d, string>> TrucNhan = new List<KeyValuePair<Point2d, string>>(); // tâm bóng trục + tên trục (ghép tầng DoiTangKhung, 30/11)
            public List<Point2d[]> LanCanHinh = new List<Point2d[]>(); // lan can nhận theo hình (NetHinh.cs LanCanHinh): bước S3 (ban công) dùng
            public List<List<Point2d>> HatchVong = new List<List<Point2d>>(); // vòng mọi hatch: tường tô hatch khác lan can, tường thấp để trống (LaLoGia, 24/12)
            public string NetHinh = "";                               // dòng đếm phân loại nét theo hình (Rai.cs in "net_hinh")
            public string LopTatIn = "";                              // dòng nêu layer tắt in và số nét đã bỏ: Rai.cs in khi không ra vùng nào
        }

        /// Màu thật của nét: ByLayer theo layer thật, ByBlock theo màu block chứa nó (chaMau; ngoài block coi như 7). "A3" = ACI 3, "R0,255,0" = màu thật.
        static string MauKhoa(NenVung n, Entity e, ObjectId lop, string chaMau)
        {
            Color c = e.Color;
            if (c.IsByBlock) return chaMau ?? "A7";
            if (c.IsByLayer)
            {
                LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                if (l != null) c = l.Color;
            }
            return c.ColorMethod == ColorMethod.ByAci || c.IsByLayer ? "A" + c.ColorIndex : "R" + c.Red + "," + c.Green + "," + c.Blue;
        }

        static string KhoaNet(NenVung n, ObjectId lop, string mau)
        {
            LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
            return (l == null ? "" : l.Name.ToUpperInvariant()) + "|" + mau;
        }

        /// Khoá "LAYER|màu" của nét người dùng bấm làm mẫu (có thể nằm sâu trong block, như bản vẽ cả tờ là một block).
        static string KhoaNetMau(Database db, PromptNestedEntityResult r)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenVung n = new NenVung();
                n.Db = db; n.Tr = tr;
                ObjectId[] cha = r.GetContainers(); // block chứa trực tiếp đứng đầu: đi từ ngoài vào trong
                ObjectId lop = ObjectId.Null;
                string mau = null;
                for (int i = cha.Length - 1; i >= -1; i--)
                {
                    Entity e = (Entity)tr.GetObject(i >= 0 ? cha[i] : r.ObjectId, OpenMode.ForRead);
                    lop = !lop.IsNull && e.LayerId == db.LayerZero ? lop : e.LayerId;
                    mau = MauKhoa(n, e, lop, mau);
                }
                string k = KhoaNet(n, lop, mau);
                tr.Commit();
                return k;
            }
        }

        /// Chữ có từ SẢNH đứng riêng ("SẢNH T1", "S Ả N H", mã VNI). Giữ khoảng trắng: "SÀN HÀNH LANG", "KHÁCH SẠN HOÀNG GIA", "SÂN HIÊN" bỏ khoảng trắng cũng có chuỗi SANH. %%U, %%O = mã gạch chân của DTEXT.
        static bool LaChuSanh(string s)
        {
            return RX.Regex.IsMatch(BoDau(BoVni(s)), @"(?<!\p{L})(%%[uo])*(sanh|s\s+a\s+n\s+h)(?!\p{L})");
        }

        /// 24/12 (người dùng "ê, phòng giặt không lấy vùng nha"): chữ BẮT ĐẦU bằng "P.GIẶT", "PHÒNG GIẶT", "GIẶT", "LAUNDRY" là tên phòng giặt. "MÁY GIẶT" là nhãn máy, "K.GIẶT" / "KHU GIẶT" / "KHO GIẶT" có đầu báo
        /// trong bản đã duyệt: không khớp. Giữ khoảng trắng: "GIÁ TRỊ", "GIÁ TREO" bỏ khoảng trắng cũng bắt đầu bằng GIAT.
        /// GIẬT (giật cấp, giật cốt; VNI "GIAÄT") khác GIẶT (VNI "GIAËT"): phân biệt trước khi bỏ dấu. Chữ không dấu: "giat" đi liền CAP, COT, XUONG, LEN, TRAN, BAC là giật.
        static bool LaPhongGiat(string s)
        {
            s = RX.Regex.Replace((s ?? "").Normalize(NormalizationForm.FormC), "gi(ặ|aë)t", "laundry", RX.RegexOptions.IgnoreCase);
            s = RX.Regex.Replace(s, "gi(ậ|aä)t", "-", RX.RegexOptions.IgnoreCase);
            return RX.Regex.IsMatch(BoDau(BoVni(s)), @"^\s*(%%[uo]\s*)*(p\s*\.?\s*|phong\s*)?(giat(?!\W*(cap|cot|xuong|len|tran|bac)(?!\p{L}))|laundry)(?!\p{L})");
        }

        /// 24/12 (05/12 "trừ lỗ thang, lỗ thông tầng, ban công"): chữ BẮT ĐẦU bằng BAN CÔNG, LÔ GIA, LOGIA, LOGGIA là tên ô ngoài nhà ("CỬA BAN CÔNG", "LAN CAN BAN CÔNG" không phải). ô mã VNI = "oâ", TCVN3 = "«" / "¤": so trước khi bỏ dấu,
        /// LÒ GIA NHIỆT cũng không lẫn với LÔ GIA. BAN CÔNG AN, CÔNG ĐOÀN, CÔNG TÁC, CÔNG NGHỆ, CÔNG TRÌNH là phòng làm việc.
        static bool LaTenBanCong(string s)
        {
            return RX.Regex.IsMatch((s ?? "").Normalize(NormalizationForm.FormC), @"^\s*(%%[uo]\s*)*(ban[\s-]*c(ô|oâ|«|¤|o)ng(?!\W*(an(?!\p{L})|[đdñ§®]o|t(á|aù|¸|a)c|ngh|tr(ì|i|×)nh))|l(ô|oâ|«|¤|o)[\s-]*g?gia)(?!\p{L})", RX.RegexOptions.IgnoreCase);
        }

        /// 27/12: chữ BẮT ĐẦU bằng BỂ NƯỚC, BỒN NƯỚC (29/12, hầm khách sạn; BỒN NƯỚC NÓNG thì không), BỂ PCCC, BỂ CHỮA CHÁY, BỂ DỰ TRỮ, BỂ XỬ LÝ, BỂ TÁCH MỠ, BỂ NGẦM, BỂ TỰ HOẠI, BỂ PHỐT, HẦM PHÂN, HỐ GA, HỐ THU là ngăn kín chứa nước, chứa phân, không có người; cũng hay ghi cho bể DƯỚI sàn gara, kho, sân nên không phải tên phòng (không vào TenPhong, TenHop), Rai.cs đọc ở ChuTho. Chữ ghi chung với phòng bơm, phòng kỹ thuật thì không phải; BỂ BƠI, BỂ DẦU cũng không.
        static bool LaTenBe(string s)
        {
            return RX.Regex.IsMatch(BoDau(BoVni(s)), @"^\s*(%%[uo]\s*)*(be\s+(chua\s+)?(nuoc|pccc|chua\s+chay|du\s+tru|xu\s+ly|tach\s+mo|ngam|tu\s+hoai|phot)|bon\s+(chua\s+)?(nuoc(?!\s*nong)|pccc|chua\s+chay)|ham\s+phan|ho\s+(ga|thu))(?!\p{L})(?!.*(bom|ky\s*thuat|(?<!du\s+)phong(?!\s+chay)))", RX.RegexOptions.Singleline);
        }

        /// Tên của ô không vùng, không đầu báo, đầu phun: Rai.cs bỏ sau mọi bước gộp (bo_phong_giat, bo_ban_cong).
        static bool LaTenKhongVung(string s) { return LaPhongGiat(s) || LaTenBanCong(s); }

        /// Ghi chú không phải tên phòng (trên chữ BoDau): cao độ, vật liệu, diện tích, mã cửa.
        const string CHU_GHI_CHU = @"^\W*(\d|(cos|cote?|lat|op|gach|tran|chong\s*tham|dt|dien\s*tich|ffl)(?!\p{L})|cao(?=\W*(do|tran|\d))|san(?=\W*([-+\d]|go(?!\p{L})|lat|gach|be\s*tong|hoan\s*thien))|cua(?!\p{L})(?!\s*hang)|(lan\s*can|vach)(?!\p{L})|[a-oq-z]{1,3}\d)";

        /// Chữ trong khoang thang dưới thông tầng (luật 8(i)) có phải tên phòng không (boDung ở Rai.cs): bỏ số thứ tự đầu có dấu ngăn hoặc xuống dòng ("2. BẾP", "02 - BẾP"; "21 CỔ BẬC", "2 BẾP" là ghi chú) rồi xét; dưới 3 chữ cái chỉ nhận tên tắt phòng ở
        /// (ĂN, PA, PB, PK, PN, PN1). Không phải tên: ghi chú, chữ chỉ hướng thang (LÊN, XUỐNG, UP, DN), số bậc, chữ THANG, THÔNG TẦNG, HÀNH LANG, DỐC 1%.
        static bool LaTenKhoang(string s)
        {
            s = RX.Regex.Replace((s ?? "").Normalize(NormalizationForm.FormC), "x(ư|ö)", "sx", RX.RegexOptions.IgnoreCase); // XƯỞNG bỏ dấu trùng XUỐNG
            string t = RX.Regex.Replace(BoDau(BoVni(s)), @"^(\W*%%[uo])*\W*(\d{1,3}(\s*[.,:)/–-]\W*|[ \t]*[\r\n]\W*)(?=\p{L}))?", "");
            if (t.Count(char.IsLetter) < 3) return RX.Regex.IsMatch(t, @"^(an|p\W*[abkn])\W*(0?\d)?\W*$");
            return !LaTenKhongVung(t) && !LaTenBe(t) && !RX.Regex.IsMatch(t, CHU_GHI_CHU) && !RX.Regex.IsMatch(ChuanTen(t), "GIAT|MAYSAY|HANHLANG")
                && !RX.Regex.IsMatch(t, @"^(((loi|huong)\s*)?(len|xuong|up|down|dn)|((cau|buong|o|long|ve)\s*)?thang|((o|lo|khoang)\s*)?thong\s*tang)(?!\p{L})|(^|\d\W*)(bac|cap)(?!\p{L})|^doc(?=\W*(\d|i\s*=|$))");
        }

        static string ChuanTen(string s)
        {
            StringBuilder b = new StringBuilder();
            s = BoVni(s);
            foreach (char c in s.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                char d = c == 'đ' || c == 'Đ' ? 'D' : char.ToUpperInvariant(c);
                if (char.IsLetterOrDigit(d)) b.Append(d);
            }
            return b.ToString();
        }

        /// 30/11 (hoc_bao_chay khung 6: "PHOØNG DUÏNG CUÏ", "VS-TÑ" font VNI-Times): chữ mã VNI = chữ cái ASCII + ký tự dấu Latin-1 đứng sau
        /// (ø huyền, ù sắc, û hỏi, õ ngã, ï nặng, â / ê mũ, trăng), riêng ñ = đ, ö = ư, ô = ơ, í ì æ ó ò = i có dấu, î = ỵ. Chỉ đổi khi chuỗi KHÔNG có
        /// ký tự ngoài Latin-1 (Unicode tiếng Việt có ạ ơ ư đ...) và có ký tự Latin-1 mà tiếng Việt Unicode không bao giờ dùng: Ñ Ö Ä Å Ë Ü Æ Ï Ø Û
        /// (cả chữ thường). Chữ TCVN3 cũng có các ký tự này: trước đã không khớp từ khoá nào, nay vẫn không. Trả chuỗi bỏ dấu (ChuanTen bỏ tiếp).
        static string BoVni(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Any(c => c > '\u00FF') || !s.Any(c => "\u00D1\u00F1\u00D6\u00F6\u00C4\u00E4\u00C5\u00E5\u00CB\u00EB\u00DC\u00FC\u00C6\u00E6\u00CF\u00EF\u00D8\u00F8\u00DB\u00FB".IndexOf(c) >= 0)) return s;
            StringBuilder b = new StringBuilder();
            foreach (char c in s)
            {
                if (c < '\u00C0') { b.Append(c); continue; }
                char d = char.ToUpperInvariant(c);
                if (d == '\u00D1') b.Append('D');
                else if (d == '\u00D6') b.Append('U');
                else if (d == '\u00D4') b.Append('O');
                else if ("\u00CD\u00CC\u00C6\u00D3\u00D2".IndexOf(d) >= 0) b.Append('I');
                else if (d == '\u00CE') b.Append('Y');
                // còn lại là ký tự dấu đứng sau chữ cái gốc: bỏ
            }
            return b.ToString();
        }

        /// Tên layer (đã qua ChuanTen) bỏ chữ KIẾN TRÚC trước khi dò chữ TRỤC: layer "KIEN TRUC" chứa tường, không phải lưới trục. CẤU TRÚC thì không bỏ: "DẦM CẦU TRỤC", "KẾT CẤU - TRỤC" cũng ra CAUTRUC.
        static string BoKienTruc(string t) { return t.Replace("KIENTRUC", ""); }
        static bool LopBo(string t) { t = BoKienTruc(t); return LOP_BO.Any(x => t.Contains(x)); }

        static int LoaiLop(NenVung n, ObjectId id)
        {
            int k;
            if (n.Lop.TryGetValue(id, out k)) return k;
            LayerTableRecord l = n.Tr.GetObject(id, OpenMode.ForRead) as LayerTableRecord;
            string t = l == null ? "" : ChuanTen(l.Name);
            if (l == null || l.IsFrozen || l.IsOff) k = 0;
            // Vùng đã dựng là nét thường (không bật chế độ chỉ-tường): vùng lớn cả tầng không được nuốt phòng bấm bên trong.
            else if (string.Equals(l.Name, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) k = 1;
            else if (string.Equals(l.Name, LAYER_VUNG_BO, StringComparison.OrdinalIgnoreCase)) k = -1; // chữ lý do ("WC", "buồng thang") không phải chữ phòng
            else if (l.Name.StartsWith("PCCC_VUNG_", StringComparison.OrdinalIgnoreCase)) k = -2; // chữ tên vùng do người dùng ghi (PCCC_VUNG_CHU, PCCC_KHUVUC): chỉ đọc chữ
            else if (CaiDat.LopPlugin(l.Name)) k = -1;       // thiết bị, ống, kích thước của plugin (không xem cả ký hiệu cửa)
            else if (LopBo(t)) k = 0;
            else if (LOP_TUONG.Any(x => t.Contains(x))) k = 2;
            else if (!l.IsPlottable) k = 0; // layer không in (như Defpoints): nét phụ, vd đường chéo khung in Hoàng Gia cắt góc sảnh
            else k = 1;
            n.Lop[id] = k;
            return k;
        }

        /// Layer bị bỏ CHỈ vì tắt in (LoaiLop trả 0), không phải layer nội thất, cửa hay layer tắt / đóng băng.
        static bool LopTatIn(NenVung n, ObjectId id)
        {
            LayerTableRecord l = n.Tr.GetObject(id, OpenMode.ForRead) as LayerTableRecord;
            return l != null && !l.IsPlottable && !l.IsFrozen && !l.IsOff && !LopBo(ChuanTen(l.Name));
        }

        /// Layer tắt hoặc đóng băng: nét người dùng không nhìn thấy.
        static bool LopAn(NenVung n, ObjectId id)
        {
            LayerTableRecord l = n.Tr.GetObject(id, OpenMode.ForRead) as LayerTableRecord;
            return l != null && (l.IsOff || l.IsFrozen);
        }

        static bool NetLien(NenVung n, ObjectId id)
        {
            bool k;
            if (n.Lien.TryGetValue(id, out k)) return k;
            LinetypeTableRecord r = id.IsNull ? null : n.Tr.GetObject(id, OpenMode.ForRead) as LinetypeTableRecord;
            k = r == null || r.NumDashes == 0;
            n.Lien[id] = k;
            return k;
        }

        /// Review 28/11: nét trục (CENTER, DASHDOT, PHANTOM, ISO gạch chấm) có chấm hoặc gạch dài ngắn xen nhau; nét khuất (HIDDEN, DASHED) gạch đều.
        static bool NetTruc(NenVung n, ObjectId id)
        {
            bool k;
            if (n.Truc.TryGetValue(id, out k)) return k;
            LinetypeTableRecord r = id.IsNull ? null : n.Tr.GetObject(id, OpenMode.ForRead) as LinetypeTableRecord;
            k = false;
            if (r != null && r.NumDashes > 0)
            {
                List<double> gach = Enumerable.Range(0, r.NumDashes).Select(i => r.DashLengthAt(i)).Where(d => d >= 0).ToList();
                k = gach.Count > 0 && (gach.Min() <= 1e-9 || gach.Max() > 1.5 * gach.Min());
            }
            n.Truc[id] = k;
            return k;
        }

        /// Kiểu nét thật: ByLayer theo layer thật (lop, đã tính layer 0 trong block kế thừa block), ByBlock theo block chứa nó.
        static ObjectId KieuNet(NenVung n, Entity e, ObjectId lop, ObjectId cha)
        {
            ObjectId lt = e.LinetypeId;
            if (lt == n.Db.ByLayerLinetype)
            {
                LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                return l == null ? ObjectId.Null : l.LinetypeObjectId;
            }
            return lt == n.Db.ByBlockLinetype ? cha : lt;
        }

        static void ThemDoan(NenVung n, List<Point2d[]> ra, Point2d a, Point2d b)
        {
            if (a.GetDistanceTo(b) > n.Tol) ra.Add(new[] { a, b });
        }

        static void ThemDay(NenVung n, List<Point2d[]> ra, IList<Point2d> ps)
        {
            for (int i = 0; i + 1 < ps.Count; i++) ThemDoan(n, ra, ps[i], ps[i + 1]);
        }

        static void ThemCurve2d(NenVung n, List<Point2d[]> ra, Curve2d c)
        {
            LineSegment2d s = c as LineSegment2d;
            if (s != null) ThemDoan(n, ra, s.StartPoint, s.EndPoint);
            else ThemDay(n, ra, c.GetSamplePoints(13));
        }

        /// Đoạn thẳng của một đối tượng (cung chia nhỏ). chaLop, chaNet, chaMau: layer, kiểu nét, màu thật của block chứa nó (Null ở model space).
        static void ThuNet(NenVung n, Entity e, ObjectId chaLop, ObjectId chaNet, string chaMau, int sau, List<Point2d[]> ra)
        {
            if ((++demKiem & 255) == 0) KiemEsc(); // Explode block đệ quy, lặp 2–4 lượt: không có chỗ dừng thì Esc / hạn giờ không ăn
            if (!e.Visible) return;
            // Người dùng 17/11: cả bộ hồ sơ là một block, chọn một tầng thì plugin vẫn đọc mọi tờ (vùng rơi ra ngoài khung, vùng lặp, 9,5 s): bỏ đối tượng ngoài khung.
            if (n.Hop != null)
                try
                {
                    Extents3d x = e.GeometricExtents;
                    if (x.MaxPoint.X < n.Hop[0] || x.MinPoint.X > n.Hop[2] || x.MaxPoint.Y < n.Hop[1] || x.MinPoint.Y > n.Hop[3]
                        || NgoaiKhungRai(x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y, 2500 * n.Tol)) return; // nới 5 m như MatChon (Tol = 2 mm)
                }
                catch (System.Exception) { } // không có hộp bao: vẫn đọc
            ObjectId lop = !chaLop.IsNull && e.LayerId == n.Db.LayerZero ? chaLop : e.LayerId;
            int loai = LoaiLop(n, lop);
            if (loai == -2 && (e is DBText || e is MText)) { GomKhu(n, e, lop); return; }
            if (loai < 0 && n.Mau == null) return;
            if (e is Polyline && MayKhoanh((Polyline)e)) { n.DemMay++; return; } // mây khoanh sửa đổi (NetHinh.cs): không phải nét công trình, dù nằm layer tường
            // Layer bỏ (cửa, nội thất...) không có nét mẫu: không lấy nét tường nhưng vẫn gom ký hiệu cửa. Có nét mẫu thì chỉ lọc theo mẫu (nét vùng có thể nằm trên layer bất kỳ).
            // Nét trong block layer bỏ mà layer RIÊNG là tường vẫn lấy (KOCHAM 16/11: block lõi thang "CORE" đặt trên layer "HANA FURNITURE",
            // tường AAP-TUONG bên trong bị bỏ nên PCCC_RAI gộp lõi thang + sảnh vào văn phòng).
            bool chiCua = (n.ChiCua && loai != 2) || (loai == 0 && n.Mau == null);
            bool tatIn = loai == 0 && LopTatIn(n, lop);
            if (tatIn && n.Mau == null && (e is Curve || e is Hatch)) { string tl = ((LayerTableRecord)n.Tr.GetObject(lop, OpenMode.ForRead)).Name; int dl; n.LopTatIn.TryGetValue(tl, out dl); n.LopTatIn[tl] = dl + 1; }
            GomCua(n, e, lop);
            GomKhu(n, e, lop);
            GomTenTang(n, e);
            GomVatDung(n, e, lop, loai);
            GomNetNho(n, e, lop, loai);
            GomTruc(n, e, lop);
            GomCham(n, e);
            ObjectId net = KieuNet(n, e, lop, chaNet);
            GomNetCabin(n, e, lop, net);
            string mau = n.Mau == null && n.BoMau == null ? null : MauKhoa(n, e, lop, chaMau);
            BlockReference br = e as BlockReference;
            if (br != null && (br is Table || sau > 6)) return;
            // Tường vẽ bằng MLINE (29/12, trường học: vách 100 dài 5,8 m ngăn hai phòng): lấy các nét của nó, chỉ trên layer tường; ở layer khác thường là ống nước, ống gió.
            if (e is Mline && loai == 2) using (DBObjectCollection con = new DBObjectCollection())
            {
                try
                {
                    e.Explode(con);
                    foreach (DBObject x in con) if (x is Curve) { ((Entity)x).SetPropertiesFrom(e); ThuNet(n, (Entity)x, lop, net, mau, sau + 1, ra); } // MLINE trong block nổ ra nét không có layer
                }
                catch (Autodesk.AutoCAD.Runtime.Exception) { } // không nổ được: bỏ như trước
                finally { foreach (DBObject x in con) x.Dispose(); }
                return;
            }
            if (br != null) using (DBObjectCollection con = new DBObjectCollection())
            {
                try { br.Explode(con); } catch (System.Exception) { }
                NhanTrucLong(n, br);
                bool cu = n.ChiCua, cuCua = n.TrongCua, cuBlock = n.TrongBlockCua;
                // Karaoke ABC 21/11: block cửa (≤ 3,5 m, có cung cánh cửa) đặt trên layer tường: khuôn, cánh cửa không phải tường. Trước đây khuôn cửa bên này lối
                // thẳng hàng cánh cửa phòng bên kia thành khe ≤ 3 m bị khép ngang lối đi (lối 1,5 m trục 3 mất dải 1 m cuối). Chỉ gom ký hiệu cửa.
                bool blockCua = false;
                try
                {
                    Extents3d xb = br.GeometricExtents;
                    double kb = 0.002 / n.Tol; // n.Tol = 2 mm theo đơn vị bản vẽ
                    blockCua = Math.Max(xb.MaxPoint.X - xb.MinPoint.X, xb.MaxPoint.Y - xb.MinPoint.Y) * kb <= 3.5
                        && con.Cast<DBObject>().Any(x => x is Entity && CungCua(n, (Entity)x) != null);
                }
                catch (System.Exception) { } // không có hộp bao: xử lý như block thường
                // Luật 05/12 S1: bóng trục / thẻ ký hiệu / cao độ nhận theo HÌNH (loivungBC: bóng trục layer "tuong", thẻ cửa A-Win-Tags) không làm tường;
                // vẫn gom chữ, vòng trục, WIPEOUT như block cửa (TrongCua).
                try
                {
                    bool chuThich = !blockCua && KhoiChuThich(n, br, con) > 0;
                    if (chuThich) n.DemChuThich++;
                    n.ChiCua = tatIn ? n.ChiCua : chiCua; // block chèn trên layer tắt in: AutoCAD vẫn in nét con đặt layer khác; con layer 0 tự mang layer này (chaLop)
                    n.TrongCua = cuCua || blockCua || chuThich;
                    n.TrongBlockCua = cuBlock || blockCua;
                    foreach (DBObject x in con)
                    {
                        Entity c = x as Entity;
                        if (c != null) ThuNet(n, c, lop, net, mau, sau + 1, ra);
                        x.Dispose();
                    }
                }
                finally
                {
                    // KiemEsc ném giữa đệ quy: phần Explode chưa duyệt không Dispose thì finalizer dọn ngoài luồng chính, AutoCAD có thể sập.
                    foreach (DBObject x in con) if (!x.IsDisposed) x.Dispose();
                    n.ChiCua = cu;
                    n.TrongCua = cuCua;
                    n.TrongBlockCua = cuBlock;
                }
                return;
            }
            // Karaoke 123 tầng 2 (23/11): dấu X lỗ thông tầng vẽ trên layer trục -> gom nét xiên để nhận ô X, không làm tường.
            Line lx = e as Line;
            Polyline pn = e as Polyline, px2 = pn; // px2: chỉ polyline 2 đỉnh
            if (px2 != null && (px2.NumberOfVertices != 2 || px2.Closed || Math.Abs(px2.GetBulgeAt(0)) >= 1e-9)) px2 = null;
            if (loai == 0 && n.NetBo != null && !n.TrongCua && (lx != null || px2 != null)) // dấu X vẽ polyline 2 đỉnh cũng nhận (căn hộ 27/12; cách cũ từ 29/12)
            {
                Point3d a3 = lx != null ? lx.StartPoint : px2.GetPoint3dAt(0), b3 = lx != null ? lx.EndPoint : px2.GetPoint3dAt(1);
                Vector3d vx = b3 - a3;
                if (Math.Abs(vx.X) > 0.2 * vx.Length && Math.Abs(vx.Y) > 0.2 * vx.Length)
                    ThemDoan(n, n.NetBo, new Point2d(a3.X, a3.Y), new Point2d(b3.X, b3.Y));
            }
            // Người dùng 28/11 (TESTVUNGBCHAY: ô thông tầng, ram dốc, hộp kỹ thuật đánh dấu X bằng NÉT KHUẤT, layer "NA_04. NET KHUAT"): nét xiên kiểu nét đứt
            // (line hoặc polyline 2 đỉnh) gom riêng để nhận dấu X (OXKhuat), không làm tường. Nét trục gạch chấm (NetTruc) không gom (review 28/11: nhà xoay
            // 45° có 2 trục CENTER chéo thành "dấu X" > 300 m², bỏ hết phòng).
            if (loai >= 0 && n.NetKhuat != null && !n.TrongCua && (lx != null || px2 != null)
                && !NetLien(n, KieuNet(n, e, lop, chaNet)) && !NetTruc(n, KieuNet(n, e, lop, chaNet)))
            {
                Point3d a3 = lx != null ? lx.StartPoint : px2.GetPoint3dAt(0), b3 = lx != null ? lx.EndPoint : px2.GetPoint3dAt(1);
                Vector3d vx = b3 - a3;
                if (Math.Abs(vx.X) > 0.2 * vx.Length && Math.Abs(vx.Y) > 0.2 * vx.Length) ThemDoan(n, n.NetKhuat, new Point2d(a3.X, a3.Y), new Point2d(b3.X, b3.Y));
                ThemDoan(n, n.BacKhuat, new Point2d(a3.X, a3.Y), new Point2d(b3.X, b3.Y));
            }
            if (loai >= 0 && n.TamGiac != null && !n.TrongCua && pn != null && !pn.HasBulges && (pn.NumberOfVertices == 3 && pn.Closed || pn.NumberOfVertices == 4 && pn.GetPoint3dAt(0).DistanceTo(pn.GetPoint3dAt(3)) <= n.Tol))
                for (int i = 0; i < 3; i++) { Point3d a3 = pn.GetPoint3dAt(i), b3 = pn.GetPoint3dAt((i + 1) % 3); if (a3.DistanceTo(b3) <= 400 * n.Tol) ThemDoan(n, n.TamGiac, new Point2d(a3.X, a3.Y), new Point2d(b3.X, b3.Y)); }
            // Chữ V ram dốc vẽ polyline nét khuất 3 đỉnh (nhà cho thuê 27/12): gom riêng, vào NetKhuat thì thành dấu X giả.
            if (loai >= 0 && n.NetVKhuat != null && !n.TrongCua && pn != null && pn.NumberOfVertices >= 3 && pn.NumberOfVertices <= 5 && !pn.HasBulges
                && !NetLien(n, KieuNet(n, e, lop, chaNet)) && !NetTruc(n, KieuNet(n, e, lop, chaNet)))
                for (int i = 0; i < pn.NumberOfVertices - 1; i++) { Point3d a3 = pn.GetPoint3dAt(i), b3 = pn.GetPoint3dAt(i + 1); ThemDoan(n, n.NetVKhuat, new Point2d(a3.X, a3.Y), new Point2d(b3.X, b3.Y)); }
            // Luật 05/12 S1: WIPEOUT che nét bên dưới (không thấy khi in); nét liền layer bỏ (cửa, cửa sổ) gom riêng để nhận kính theo hình (Kinh, NetHinh.cs).
            // Chỉ WIPEOUT trong block thẻ / cửa (vẽ sau nét nền, che thật); WIPEOUT rời có thể nằm dưới nét (DRAWORDER), khung 6 hoc_bao_chay: bỏ 22613 nét sai.
            if (e is Wipeout) { if (n.TrongCua) try { n.Che.Add(e.GeometricExtents); } catch (System.Exception) { } return; }
            if (chiCua && !n.TrongCua && n.NetLopBo != null && n.Mau == null && NetLien(n, net))
            {
                Line lb = e as Line;
                Polyline pb = e as Polyline;
                if (lb != null) ThemDoan(n, n.NetLopBo, new Point2d(lb.StartPoint.X, lb.StartPoint.Y), new Point2d(lb.EndPoint.X, lb.EndPoint.Y));
                else if (pb != null)
                    for (int i = 0; i < (pb.Closed ? pb.NumberOfVertices : pb.NumberOfVertices - 1); i++)
                        if (pb.GetSegmentType(i) == SegmentType.Line)
                        {
                            Point3d p0 = pb.GetPoint3dAt(i), p1 = pb.GetPoint3dAt((i + 1) % pb.NumberOfVertices); // WCS: block lật (tỉ lệ âm) pháp tuyến -Z
                            ThemDoan(n, n.NetLopBo, new Point2d(p0.X, p0.Y), new Point2d(p1.X, p1.Y));
                        }
            }
            if (chiCua || n.TrongCua) return;
            if (e is Leader) return; // đường dẫn chú thích (thẻ cửa TH loivungBC): không phải tường
            Hatch hg = e as Hatch;
            if (hg != null && loai >= 0) GomHatchSong(n, hg);
            if (hg != null && loai >= 0 && LaGachCheo(hg)) n.GachCheo.AddRange(VongHatch(hg)); // hatch của plugin (PCCC_THOAT_NAN...) không phải công trình hiện hữu
            string kh = n.BoMau != null || n.Mau != null ? KhoaNet(n, lop, mau) : null;
            bool lopDam = kh != null && n.LopKhoiDam != null && n.LopKhoiDam.Contains(kh.Substring(0, kh.IndexOf('|')));
            if (n.BoMau != null && !(e is Hatch) && (n.BoMau.Contains(kh) || lopDam)) return;
            if (n.Mau != null && (e is Hatch || !(n.Mau.Contains(kh) || (n.DocDam && lopDam)))) return;
            // Luật 05/12 S1 (tên layer chỉ là gợi ý phụ): lượt chỉ-tường ĐẾM vòng hatch dải tường trên layer thường (không dựng); có thì lượt bị bỏ (MatChon).
            bool hinhTuong = n.ChiTuong && loai == 1 && hg != null;
            if (n.ChiTuong && loai != 2 && !hinhTuong)
            {
                // trường học 21/11: lan can vẽ polyline hở; Karaoke 123 T2 23/11: polyline KÍN mỏng 60 x 1800 giữa 2 cột (LanCanKin)
                if (loai == 1 && n.NetPhu != null && NetLien(n, net)) GomBacKin(n, e as Polyline);
                if (loai != 1 || n.NetPhu == null || !(e is Line || (e is Polyline && (!((Polyline)e).Closed || LanCanKin((Polyline)e, n.Tol))))) return;
                ra = n.NetPhu;
            }
            if (!NetLien(n, net)) return; // trục (CENTER, DASHDOT), nét khuất
            try
            {
                Line ln = e as Line;
                Polyline pl = e as Polyline;
                Hatch h = e as Hatch;
                if (ln != null) ThemDoan(n, ra, new Point2d(ln.StartPoint.X, ln.StartPoint.Y), new Point2d(ln.EndPoint.X, ln.EndPoint.Y));
                else if (pl != null)
                {
                    int dau = ra.Count;
                    int so = pl.Closed ? pl.NumberOfVertices : pl.NumberOfVertices - 1;
                    for (int i = 0; i < so; i++)
                    {
                        SegmentType st = pl.GetSegmentType(i);
                        if (st == SegmentType.Line) { LineSegment2d s = pl.GetLineSegment2dAt(i); ThemDoan(n, ra, s.StartPoint, s.EndPoint); }
                        else if (st == SegmentType.Arc) ThemCurve2d(n, ra, pl.GetArcSegment2dAt(i));
                    }
                    if (n.GomCot && ra != n.NetPhu) GhiCotUng(n, pl, ra, dau);
                    if (ra == n.NetPhu && pl.Closed && n.NetKin != null) for (int i = dau; i < ra.Count; i++) n.NetKin.Add(ra[i]);
                }
                else if (h != null)
                {
                    // Biên hatch (cột tô đặc không có nét viền). shortcut: coi hatch nằm trên mặt XY (pháp tuyến Z), hatch nghiêng thì bỏ qua sai.
                    for (int i = 0; i < h.NumberOfLoops; i++)
                    {
                        HatchLoop lp = h.GetLoopAt(i);
                        if (VongChu(lp)) { n.DemTextbox++; continue; } // luật 05/12 S1: khung quanh chữ (E11)
                        int dau = ra.Count;
                        if (lp.IsPolyline)
                        {
                            BulgeVertexCollection bv = lp.Polyline;
                            for (int j = 0; j < bv.Count; j++)
                            {
                                Point2d a = bv[j].Vertex, b = bv[(j + 1) % bv.Count].Vertex;
                                if (Math.Abs(bv[j].Bulge) < 1e-9) ThemDoan(n, ra, a, b);
                                else if (a.GetDistanceTo(b) > n.Tol) ThemCurve2d(n, ra, new CircularArc2d(a, b, bv[j].Bulge, false));
                            }
                        }
                        else foreach (Curve2d c in lp.Curves) ThemCurve2d(n, ra, c);
                        if (ra.Count - dau < 3) continue;
                        List<Point2d> v = ra.Skip(dau).Select(s => s[0]).ToList();
                        n.HatchVong.Add(v);
                        if (!hinhTuong) continue;
                        if (VongDaiTuong(v, 0.002 / n.Tol)) n.DaiHatch.Add(v);
                        ra.RemoveRange(dau, ra.Count - dau);
                    }
                }
                else
                {
                    Curve cv = e as Curve;
                    if (cv == null) return;
                    // Polyline2d/3d cũ: đỉnh ứng với tham số nguyên. Cung, tròn, elip, spline: chia 24 khúc.
                    bool theoDinh = cv is Polyline2d || cv is Polyline3d;
                    double t0 = cv.StartParam, t1 = cv.EndParam, buoc = theoDinh ? 1 : (t1 - t0) / 24;
                    List<Point2d> ps = new List<Point2d>();
                    for (double t = t0; t <= t1 + 1e-9 && buoc > 0; t += buoc)
                    {
                        Point3d q = cv.GetPointAtParameter(Math.Min(t, t1));
                        ps.Add(new Point2d(q.X, q.Y));
                    }
                    ThemDay(n, ra, ps);
                }
            }
            catch (System.Exception) { } // đối tượng hỏng hình học: bỏ, không làm hỏng cả lần dò
        }

        /// Ký hiệu cửa (người dùng chốt 14/11 "cứ có cửa mình khép lại 1 vùng"): cung cánh cửa (ARC hoặc elip tròn) 60–120°, bán kính 0,4–3 m (hộp bao tâm + 2 đầu cung);
        /// block có tên (kể cả tên block động) hoặc layer chứa CUA / DOOR (hộp bao block). Khe tường 3–12 m cắt hộp này thì khép (CacMat).
        /// Cung cánh cửa: ARC hoặc cung elip gần tròn 60–120°, bán kính 0,4–3 m. Trả tâm + 2 đầu cung, không phải thì null.
        static Point3d[] CungCua(NenVung n, Entity e)
        {
            Arc a = e as Arc;
            Ellipse el = e as Ellipse; // Karaoke ABC 21/11: cánh cửa vẽ bằng cung elip gần tròn (block A$Cf159a6b7, layer "net mo": tỉ lệ 0,9, 95°)
            // TESTBCHAY_20_11 (26/11): cánh cửa phòng nhỏ vẽ LWPOLYLINE hở 1–2 đoạn có MỘT đoạn cung (bulge). Polyline nhiều đoạn (tường bo góc) không tính.
            Polyline pl = e as Polyline;
            if (pl != null && !pl.Closed && pl.NumberOfVertices >= 2 && pl.NumberOfVertices <= 3)
            {
                int soCung = 0, iCung = -1;
                for (int i = 0; i < pl.NumberOfVertices - 1; i++) if (Math.Abs(pl.GetBulgeAt(i)) > 1e-6) { soCung++; iCung = i; }
                if (soCung != 1) return null;
                double gocP = 4 * Math.Atan(Math.Abs(pl.GetBulgeAt(iCung))) * 180 / Math.PI;
                CircularArc3d ca = pl.GetArcSegmentAt(iCung);
                double rP = ca.Radius * 0.002 / n.Tol;
                if (gocP < 60 || gocP > 120 || rP < 0.4 || rP > 3) return null;
                return new[] { ca.Center, ca.StartPoint, ca.EndPoint };
            }
            if (a == null && (el == null || el.RadiusRatio < 0.8)) return null;
            double goc = a != null ? a.TotalAngle * 180 / Math.PI : (el.EndAngle - el.StartAngle) * 180 / Math.PI;
            if (goc < 0) goc += 360;
            double r = (a != null ? a.Radius : el.MajorRadius) * 0.002 / n.Tol; // n.Tol = 2 mm theo đơn vị bản vẽ
            if (goc < 60 || goc > 120 || r < 0.4 || r > 3) return null;
            return a != null ? new[] { a.Center, a.StartPoint, a.EndPoint } : new[] { el.Center, el.StartPoint, el.EndPoint };
        }

        /// Cánh cửa trượt: polyline kín 4 cạnh thẳng vuông góc, cạnh ngắn 0,02–0,1 m, cạnh dài 0,4–3 m (k: đơn vị bản vẽ -> m).
        static bool CanhTruot(Polyline pl, double k)
        {
            int so = pl.NumberOfVertices;
            if (so == 5 && pl.GetPoint2dAt(0).GetDistanceTo(pl.GetPoint2dAt(4)) * k < 0.001) so = 4;
            if (so != 4 || !(pl.Closed || so < pl.NumberOfVertices)) return false;
            for (int i = 0; i < 4; i++) if (Math.Abs(pl.GetBulgeAt(i)) > 1e-9) return false;
            Vector2d a = pl.GetPoint2dAt(1) - pl.GetPoint2dAt(0), b = pl.GetPoint2dAt(2) - pl.GetPoint2dAt(1);
            Vector2d c = pl.GetPoint2dAt(3) - pl.GetPoint2dAt(2), d = pl.GetPoint2dAt(0) - pl.GetPoint2dAt(3);
            if (Math.Abs(a.DotProduct(b)) > 0.02 * a.Length * b.Length || Math.Abs(a.Length - c.Length) > 0.01 * a.Length || Math.Abs(b.Length - d.Length) > 0.01 * b.Length) return false;
            double ngan = Math.Min(a.Length, b.Length) * k, dai = Math.Max(a.Length, b.Length) * k;
            return ngan >= 0.02 && ngan <= 0.1 && dai >= 0.4 && dai <= 3;
        }

        static void GomCua(NenVung n, Entity e, ObjectId lop)
        {
            try
            {
                Point3d[] q = CungCua(n, e);
                if (q != null)
                {
                    n.Cua.Add(new[] { new Point2d(q.Min(p => p.X), q.Min(p => p.Y)), new Point2d(q.Max(p => p.X), q.Max(p => p.Y)) });
                    return;
                }
                if (e is Arc || e is Ellipse) return;
                // Người dùng 30/11 ("cửa trượt hoặc cửa tại hành lang thì mới phân vùng"): CỬA TRƯỢT không có cung cánh. Cánh trượt = polyline kín chữ nhật
                // mỏng (cạnh ngắn 20–100 mm, cạnh dài 0,4–3 m) trên layer CỬA / DOOR (không phải cửa sổ), nằm song song tường trong ô cửa.
                // shortcut: cánh vẽ bằng 2 line rời hoặc trên layer không có chữ CỬA thì chưa nhận; block tên / layer CỬA vẫn nhận theo hộp bao như dưới.
                Polyline ct = e as Polyline;
                if (ct != null)
                {
                    if (!CanhTruot(ct, 0.002 / n.Tol)) return; // hình trước, tên layer sau (đọc layer từng polyline làm chậm bản vẽ thật)
                    LayerTableRecord lc = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                    string tl = lc == null ? "" : ChuanTen(lc.Name);
                    if ((tl.Contains("CUA") || tl.Contains("DOOR")) && !tl.Contains("CUASO") && !tl.Contains("WINDOW"))
                    {
                        Extents3d xc = ct.GeometricExtents;
                        n.Cua.Add(new[] { new Point2d(xc.MinPoint.X, xc.MinPoint.Y), new Point2d(xc.MaxPoint.X, xc.MaxPoint.Y) });
                    }
                    return;
                }
                BlockReference br = e as BlockReference;
                if (br == null || br is Table) return;
                string ten = br.Name;
                if (br.IsDynamicBlock) ten += " " + ((BlockTableRecord)n.Tr.GetObject(br.DynamicBlockTableRecord, OpenMode.ForRead)).Name;
                LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                string t = ChuanTen(ten + " " + (l == null ? "" : l.Name));
                if (!t.Contains("CUA") && !t.Contains("DOOR")) return;
                Extents3d x = br.GeometricExtents;
                // Căn hộ 441 (21/11): block xref gom MỌI cửa của tầng (layer ...CUA) có hộp bao cả mặt bằng -> mọi khe 3–12 m thành "có cửa trong khe",
                // khép giả cắt đôi phòng. Một cửa (kể cả cửa cuốn) luôn hẹp một chiều: hộp rộng cả hai chiều > 3,5 m không phải một cửa; cung cánh bên trong vẫn gom khi đọc lồng.
                if (Math.Min(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y) * 0.002 / n.Tol > 3.5) return;
                n.Cua.Add(new[] { new Point2d(x.MinPoint.X, x.MinPoint.Y), new Point2d(x.MaxPoint.X, x.MaxPoint.Y) });
            }
            catch (System.Exception) { } // block hỏng, không có hộp bao: bỏ
        }

        /// Karaoke 123 tầng 2 (người dùng 21/11): bồn cầu, lavabo là block nổ rời (polyline kín layer 0 / "VAT DUNG"), không có tên WC. Hình kín (polyline kín,
        /// elip, đường tròn) cạnh ngắn ≥ 0,25 m, cạnh dài ≤ 0,9 m, không thuộc tường, cửa: ghi tâm, mặt nhỏ chứa nó là buồng xí / khu vệ sinh, không gộp như sảnh.
        static void GomVatDung(NenVung n, Entity e, ObjectId lop, int loai)
        {
            if (loai == 2 || n.TrongCua || e is BlockReference) return;
            Polyline pl = e as Polyline;
            Ellipse el = e as Ellipse;
            if (!(e is Circle) && !(pl != null && pl.Closed) && !(el != null && Math.Abs(el.EndAngle - el.StartAngle) >= 2 * Math.PI - 1e-6)) return;
            try
            {
                LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                string t = l == null ? "" : ChuanTen(l.Name);
                if (t.Contains("CUA") || t.Contains("DOOR") || t.Contains("COT")) return;
                Extents3d x = e.GeometricExtents;
                double k = 0.002 / n.Tol, w = (x.MaxPoint.X - x.MinPoint.X) * k, h = (x.MaxPoint.Y - x.MinPoint.Y) * k;
                if (Math.Min(w, h) >= 0.25 && Math.Max(w, h) <= 0.9)
                    n.VatDung.Add(new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2));
            }
            catch (System.Exception) { } // không có hộp bao: bỏ
        }

        static readonly string[] KHU_KHONG_BAO = { "THANGMAY", "LIFT", "ELEVATOR", "THANGBO", "STAIR", "TOILET", "VESINH", "LAVABO", "BONCAU", "XIBET", "URINAL", "TIEUNAM" };

        /// Người dùng dặn 16/11: lõi thang máy, buồng thang, WC không đặt đầu báo. Dấu hiệu: block (tên, layer) thang máy, thang bộ, thiết bị vệ sinh
        /// (tâm hộp bao); chữ tên phòng WC, VỆ SINH, THANG MÁY, THANG BỘ (tâm chữ nhìn thấy). Sảnh thang máy cũng không đặt đầu báo (người dùng dặn tối 16/11).
        static void GomKhu(NenVung n, Entity e, ObjectId lop)
        {
            try
            {
                BlockReference br = e as BlockReference;
                DBText dt = e as DBText;
                MText mt = e as MText;
                if (br != null && !(br is Table))
                {
                    string ten = br.Name;
                    if (br.IsDynamicBlock) ten += " " + ((BlockTableRecord)n.Tr.GetObject(br.DynamicBlockTableRecord, OpenMode.ForRead)).Name;
                    LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                    string t = ChuanTen(ten + " " + (l == null ? "" : l.Name));
                    bool khu = KHU_KHONG_BAO.Any(k => t.Contains(k)), thang;
                    // L7: thang bộ (tên THANG BỘ / STAIR, hoặc hình bậc khi tên vô nghĩa như "fsdff" ở Quyết Thắng) -> hộp bao khoét khỏi vùng (Rai.cs).
                    // Hình bậc nhớ theo định nghĩa block + tỉ lệ + góc: bản vẽ nhà máy 506 cột cùng một block không nổ lại từng cái.
                    if (khu) thang = t.Contains("THANGBO") || t.Contains("STAIR");
                    else
                    {
                        Scale3d sc = br.ScaleFactors;
                        string kb = br.BlockTableRecord.Handle + "|" + Math.Round(sc.X, 3) + "|" + Math.Round(sc.Y, 3) + "|" + Math.Round(br.Rotation, 2);
                        if (!n.Bac.TryGetValue(kb, out thang)) n.Bac[kb] = thang = HinhBac(n, br, br.GeometricExtents);
                    }
                    if (!khu && !thang) return;
                    Extents3d x = br.GeometricExtents;
                    if (thang)
                    {
                        Point2d a = new Point2d(x.MinPoint.X, x.MinPoint.Y), b = new Point2d(x.MaxPoint.X, x.MaxPoint.Y);
                        if (!n.ThangBo.Any(h => h[0].GetDistanceTo(a) <= n.Tol * 50 && h[1].GetDistanceTo(b) <= n.Tol * 50)) n.ThangBo.Add(new[] { a, b });
                    }
                    if (!khu) return;
                    n.KhuKhong.Add(new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2));
                    if (new[] { "TOILET", "VESINH", "LAVABO", "BONCAU", "XIBET", "URINAL", "TIEUNAM" }.Any(k => t.Contains(k)))
                        n.KhuWc.Add(new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2));
                    // KOCHAM 17/11: giếng thang là block "BUONG THANG MAY" trong block lõi, không có nét X trên layer tường. Hộp ≤ 20 m² (một giếng, không phải cả lõi).
                    double rong = x.MaxPoint.X - x.MinPoint.X, cao = x.MaxPoint.Y - x.MinPoint.Y, m2 = rong * cao * Math.Pow(0.002 / n.Tol, 2);
                    if ((t.Contains("THANGMAY") || t.Contains("LIFT") || t.Contains("ELEVATOR")) && m2 > 0 && m2 <= 20)
                        n.GiengThang.Add(new List<Point2d> { new Point2d(x.MinPoint.X, x.MinPoint.Y), new Point2d(x.MaxPoint.X, x.MinPoint.Y),
                            new Point2d(x.MaxPoint.X, x.MaxPoint.Y), new Point2d(x.MinPoint.X, x.MaxPoint.Y) });
                }
                else if (dt != null || mt != null)
                {
                    string t = ChuanTen(dt != null ? dt.TextString : mt.Text);
                    int c0 = n.TenChu.Count, h0 = n.TenHop.Count;
                    GomChuKhu(n, e, t);
                    if (n.TrongBlockCua) n.NhanCua.UnionWith(n.TenChu.Skip(c0));
                    // Người dùng 21/11: sảnh thang máy không rải; sảnh, sảnh tiếp tân thì rải ("SẢNH THANG MÁY" chứa THANG MAY: bỏ theo KhuKhong bên dưới).
                    if (t.Length <= 24 && ((LaChuSanh(dt != null ? dt.TextString : mt.Text) && !t.Contains("THANG")) || t.Contains("TIEPTAN") || t.Contains("LETAN"))) n.Sanh.Add(TamO(HopChu(e)));
                    // Người dùng 28/11: chữ RAM / DỐC (nhãn ngắn: "RAM DỐC", "DỐC 1:8", "RAMP") = ram dốc, không vùng.
                    // Review 28/11 + lần 2 (30/11): "DỐC 1%", "DỐC i=2%", "DỐC VỀ PHỄU" là nhãn dốc thoát nước sàn, không phải ram; "DỐC LÊN", "DỐC 1:8",
                    // "DỐC 15%" vẫn là ram (luật người dùng: chữ RAM / DỐC). Người dùng chốt 30/11: độ dốc < 5 % = thoát nước. Review lần 3: số sau "i=" xét cùng
                    // ngưỡng ("DỐC i=15%", "DỐC LÊN i=12%" là ram); "i=" không kèm số là thoát nước; "i=0,02" (không %, ≤ 1) là tỉ số = 2 %.
                    string tho = dt != null ? dt.TextString : mt.Text;
                    if (LaChuThang(t)) n.ChuThang.Add(new KeyValuePair<Point2d, string>(TamO(HopChu(e)), t));
                    // số trần đọc từ chữ thô: cao độ +3.45 bỏ dấu chấm cũng ra 345; 110, 200, 1225 là kích thước nổ rời (bội số của 5 từ 10); P1, P2 là mã hoàn thiện
                    if (RX.Regex.IsMatch(t, "^P((N|H|HONG)[1-9][0-9]{0,3}|[1-9][0-9]{2,3})[A-D]?$") || RX.Regex.IsMatch(tho.Trim(), "^[1-9][0-9]?(0[1-9]|[1-4][1-46-9])[A-Da-d]?$")) n.SoPhong.Add(TamO(HopChu(e)));
                    bool tenKhoang = LaTenKhoang(tho);
                    if (tenKhoang || t.Count(char.IsLetter) >= 3)
                    {
                        Point3d q = dt == null ? mt.Location : dt.Justify == AttachmentPoint.BaseLeft ? dt.Position : dt.AlignmentPoint;
                        Point2d g = dt == null ? TamMText(mt) : new Point2d(q.X, q.Y);
                        if (t.Count(char.IsLetter) >= 3) n.ChuTho.Add(new KeyValuePair<Point2d, string>(g, tho));
                        if (tenKhoang) n.TenKhoang.Add(g);
                    }
                    RX.Match mi = RX.Regex.Match(tho, "[iI]\\s*=\\s*(\\d+(?:[.,]\\d+)?)\\s*(%?)"), pc = RX.Regex.Match(tho, "(\\d+(?:[.,]\\d+)?)\\s*%");
                    double so, phanTram = double.NaN;
                    if (mi.Success && double.TryParse(mi.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out so))
                        phanTram = mi.Groups[2].Value == "%" || so > 1 ? so : so * 100;
                    else if (pc.Success && double.TryParse(pc.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out so))
                        phanTram = so;
                    bool thoatNuoc = t.Contains("PHEU") || (RX.Regex.IsMatch(tho, "[iI]\\s*=") && double.IsNaN(phanTram)) || phanTram < 5;
                    // Ordinal: Windows tiếng Việt coi CH là một chữ cái, "WCHS" không bắt đầu bằng "WC"
                    bool doc = t.StartsWith("DOC", StringComparison.Ordinal) && !thoatNuoc;
                    if (t.Length <= 12 && (t.StartsWith("RAM", StringComparison.Ordinal) || doc)) n.RamChu.Add(TamO(HopChu(e)));
                    if (t.Length <= 24 && (t.Contains("BEP") || t.Contains("PANTRY") || t.Contains("KITCHEN"))) n.ChuBep.Add(TamO(HopChu(e)));
                    // Người dùng 23/11 (trường học khung 6): "VS-TĐ HS NỮ", "VS GV NAM" = vệ sinh viết tắt (VS đứng đầu nhãn ngắn).
                    bool vietTat = t.Length <= 16 && t.StartsWith("VS", StringComparison.Ordinal);
                    if (t.Contains("DUNGCUVESINH")) return; // kho chứa dụng cụ vệ sinh, không phải WC: bản duyệt trường Nguyễn Huệ có đầu báo
                    bool wc = RX.Regex.IsMatch(t, "^([FMPT]|NAM|NU)?WC") // F.WC, M.WC: WC nữ, nam; P.WC, T.WC, NAM WC
                        || RX.Regex.IsMatch(tho.Normalize(NormalizationForm.FormC), @"^\s*((p|phòng|nhà|khu)\b[\s.]*)?tắm(?!\p{L})([\W\d_]|(m2?|nam|nữ|chung|wc|vs|vệ\s+sinh|giặt)(?!\p{L}))*$", RX.RegexOptions.IgnoreCase); // QCVN 10:2025 1.5.11: phòng tắm cùng nhóm phòng vệ sinh. Xét chữ còn dấu: TẠM, TẤM, TÂM bỏ dấu cũng ra TAM. Kèm chữ khác (THAY ĐỒ, HƠI, NẮNG) thì là phòng khác
                    if (t.Length > 24 || !(wc || vietTat || KHU_KHONG_BAO.Any(k => t.Contains(k)))) return;
                    // 22/12 (Hoàng Gia T3 phòng 22,6): MText "WC" khung 1,05 m căn giữa, điểm chèn lọt qua vách 25 mm sang phòng ngủ => cả phòng bị bỏ như WC: xét tâm chữ.
                    Point2d tam = TamO(HopChu(e));
                    n.ChuChen[tam] = DiemChen(e, HopChu(e));
                    n.KhuKhong.Add(tam);
                    n.TenHop.RemoveRange(h0, n.TenHop.Count - h0);
                    for (int i = c0; i < n.TenChu.Count; i++) n.ChuLaKhu.Add(n.TenChu[i]);
                    if (wc || vietTat || t.Contains("VESINH") || t.Contains("TOILET")) { n.KhuChu.Add(tam); n.KhuWc.Add(tam); if (wc && !t.StartsWith("WC", StringComparison.Ordinal)) n.KhuWcMoi.Add(tam); }
                }
            }
            catch (System.Exception) { } // block hỏng, không có hộp bao: bỏ
        }

        /// L7: block hình bậc thang = ≥ 6 đoạn song song dài bằng nhau 0,6–2,5 m, giữa thẳng hàng, cách đều 0,2–0,4 m (bậc), hộp 0,8–8 m, ≤ 50 m².
        /// shortcut: chỉ xét nét con trực tiếp của block (line, polyline); bậc nằm sâu trong block lồng nữa thì không nhận, gặp thì đệ quy một tầng.
        static bool HinhBac(NenVung n, BlockReference br, Extents3d x)
        {
            double k = 0.002 / n.Tol, r = (x.MaxPoint.X - x.MinPoint.X) * k, c = (x.MaxPoint.Y - x.MinPoint.Y) * k;
            if (r < 0.8 || c < 0.8 || r > 8 || c > 8 || r * c > 50) return false;
            List<Point2d[]> s = new List<Point2d[]>();
            using (DBObjectCollection con = new DBObjectCollection()) { try { br.Explode(con); } catch (System.Exception) { }
            foreach (DBObject o in con)
            {
                Line ln = o as Line;
                Polyline pl = o as Polyline;
                if (ln != null) s.Add(new[] { new Point2d(ln.StartPoint.X, ln.StartPoint.Y), new Point2d(ln.EndPoint.X, ln.EndPoint.Y) });
                else if (pl != null)
                    for (int i = 0; i < (pl.Closed ? pl.NumberOfVertices : pl.NumberOfVertices - 1); i++)
                        if (pl.GetSegmentType(i) == SegmentType.Line) { LineSegment2d g = pl.GetLineSegment2dAt(i); s.Add(new[] { g.StartPoint, g.EndPoint }); }
                o.Dispose();
            } }
            s = s.Where(q => { double L = q[0].GetDistanceTo(q[1]) * k; return L >= 0.6 && L <= 2.5; }).ToList();
            if (s.Count < 6 || s.Count > 2000) return false;
            foreach (Point2d[] a in s)
            {
                double La = a[0].GetDistanceTo(a[1]);
                Vector2d u = (a[1] - a[0]) / La;
                Point2d ma = a[0] + (a[1] - a[0]) * 0.5;
                List<double> lech = new List<double>(); // khoảng cách vuông góc (m) từ bậc a tới các bậc cùng hàng
                foreach (Point2d[] b in s)
                {
                    Vector2d v = b[1] - b[0];
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.02 * v.Length || Math.Abs(v.Length - La) * k > 0.05) continue;
                    Vector2d w = b[0] + v * 0.5 - ma;
                    if (Math.Abs(u.DotProduct(w)) * k > 0.1) continue;
                    lech.Add((u.X * w.Y - u.Y * w.X) * k);
                }
                if (lech.Count < 6) continue;
                lech.Sort();
                int chuoi = 1;
                double buoc = 0;
                for (int i = 1; i < lech.Count; i++)
                {
                    double g = lech[i] - lech[i - 1];
                    if (g < 0.01) continue; // nét trùng
                    bool deu = g >= 0.2 && g <= 0.4;
                    if (deu && chuoi > 1 && Math.Abs(g - buoc) <= 0.03) chuoi++;
                    else { chuoi = deu ? 2 : 1; buoc = g; }
                    if (chuoi >= 6) return true;
                }
            }
            return false;
        }

        /// Người dùng 23/11 (trường học khung 6): thang bộ vẽ NÉT RỜI (không block) -> hộp bao từng vế thang: ≥ 6 nét song song dài bằng nhau
        /// 0,6–2,5 m, trung điểm thẳng hàng (lệch dọc ≤ 0,1 m), cách đều 0,2–0,4 m (như HinhBac). k = mét / đơn vị bản vẽ.
        /// shortcut: gom theo góc 1° + chiều dài 5 cm rồi theo vị trí dọc; lam che nắng, sọc gạch lát cách đều 0,2–0,4 m dài 0,6–2,5 m cũng ra "vế thang"
        /// nhưng chỉ khoét / bỏ phòng chứa tâm hộp (lam nằm ngoài phòng).
        /// huong: hộp -> phương nét bậc.
        /// khuat (27/12): các nét của s vẽ nét khuất (bậc trên mặt cắt). Có nó thì chỉ trả vế có nét khuất, tối đa 18 bậc và phải có dấu thang tìm trong net (CoDauThang; lam trần, dầm cũng vẽ khuất cách đều), nhận cả mũi bậc vẽ hai nét cách 10–40 mm.
        static List<Point2d[]> ThangRoi(List<Point2d[]> s, double k, Dictionary<Point2d[], Point2d[]> xoay = null, int soBac = 6, List<Point2d[]> net = null, Dictionary<Point2d[], Vector2d> huong = null, HashSet<Point2d[]> khuat = null, double lMax = VE_RONG_M, List<VeBac> chiTiet = null)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            Dictionary<string, List<Point2d[]>> nhom = new Dictionary<string, List<Point2d[]>>();
            foreach (Point2d[] q in s)
            {
                double L = q[0].GetDistanceTo(q[1]) * k;
                if (L < 0.6 || L > lMax) continue;
                double g = Math.Atan2(q[1].Y - q[0].Y, q[1].X - q[0].X) * 180 / Math.PI;
                if (g < 0) g += 180;
                if (g >= 179.5) g -= 180;
                string key = Math.Round(g) + "|" + Math.Round(L / 0.05);
                List<Point2d[]> ds;
                if (!nhom.TryGetValue(key, out ds)) nhom[key] = ds = new List<Point2d[]>();
                ds.Add(q);
            }
            foreach (List<Point2d[]> ds in nhom.Values)
            {
                if (ds.Count < soBac) continue;
                Vector2d u = (ds[0][1] - ds[0][0]).GetNormal(), n = u.GetPerpendicularVector();
                // (vị trí dọc trung điểm, vị trí ngang, nét)
                List<Tuple<double, double, Point2d[]>> v = ds.Select(q => { Vector2d mq = (q[0] + (q[1] - q[0]) * 0.5).GetAsVector(); return Tuple.Create(u.DotProduct(mq) * k, n.DotProduct(mq) * k, q); })
                    .OrderBy(t => t.Item1).ToList();
                int i0 = 0;
                while (i0 < v.Count)
                {
                    int i1 = i0;
                    while (i1 + 1 < v.Count && v[i1 + 1].Item1 - v[i1].Item1 <= 0.05 && v[i1 + 1].Item1 - v[i0].Item1 <= 0.1) i1++;
                    List<Tuple<double, double, Point2d[]>> cot = v.GetRange(i0, i1 - i0 + 1).OrderBy(t => t.Item2).ToList();
                    i0 = i1 + 1;
                    List<double> gop = new List<double>(); // nét thứ hai của mũi bậc (chung cư 27/12), 50 mm trở lên là lam, kệ
                    if (khuat != null) for (int j = cot.Count - 1; j > 0; j--) { double gm = cot[j].Item2 - cot[j - 1].Item2; if (gm >= 0.01 && gm <= 0.04) gop.Add(cot[j].Item2); }
                    bool lai = false;
                xet:
                    if (cot.Count < soBac) continue;
                    int dau = 0; double buoc = 0;
                    for (int j = 1; j <= cot.Count; j++)
                    {
                        double gp = j < cot.Count ? cot[j].Item2 - cot[j - 1].Item2 : double.MaxValue;
                        if (j < cot.Count && gp < 0.01) continue;
                        bool deu = gp >= 0.2 && gp <= 0.4 && (j - dau == 1 || Math.Abs(gp - buoc) <= 0.03);
                        if (deu) { if (j - dau == 1) buoc = gp; continue; }
                        if (j - dau >= soBac)
                        {
                            List<Point2d> d = cot.GetRange(dau, j - dau).SelectMany(t => t.Item3).ToList();
                            List<double> vt = cot.GetRange(dau, j - dau).Select(t => t.Item2).ToList();
                            bool coGop = gop.Any(a => a > vt[0] && a < vt[vt.Count - 1] + 0.05);
                            if (khuat != null && (!cot.GetRange(dau, j - dau).Any(t => khuat.Contains(t.Item3)) || vt.Where((a, i) => i == 0 || a - vt[i - 1] >= 0.01).Count() > 18 || lai && !coGop || !CoDauThang(net, d, vt, u, n, k))) { dau = j; buoc = 0; continue; }
                            Point2d[] hop = { new Point2d(d.Min(p => p.X), d.Min(p => p.Y)), new Point2d(d.Max(p => p.X), d.Max(p => p.Y)) };
                            if (lai) kq.RemoveAll(h => h[0].X >= hop[0].X && h[0].Y >= hop[0].Y && h[1].X <= hop[1].X && h[1].Y <= hop[1].Y); // khúc bậc một nét của chính vế này
                            kq.Add(hop);
                            if (huong != null) huong[hop] = u;
                            if (chiTiet != null)
                            {
                                VeBac vb = new VeBac { Hop = hop, U = u, N = n, U0 = d.Min(p => TrenTruc(p, u)), U1 = d.Max(p => TrenTruc(p, u)), N0 = d.Min(p => TrenTruc(p, n)), N1 = d.Max(p => TrenTruc(p, n)), Vt = vt };
                                vb.Rong = (vb.U1 - vb.U0) * k > VE_RONG_M;
                                chiTiet.Add(vb);
                            }
                            // 30/11 (nhà xoay 30°): vế xiên giữ thêm 4 góc thật theo phương bậc u, n (hộp trục toạ độ rộng hơn vế: khoét 6,9 m² thay 3,96)
                            if (xoay != null && Math.Abs(u.X) > 0.01 && Math.Abs(u.Y) > 0.01)
                            {
                                double u0 = d.Min(p => u.DotProduct(p.GetAsVector())), u1 = d.Max(p => u.DotProduct(p.GetAsVector()));
                                double n0 = d.Min(p => n.DotProduct(p.GetAsVector())), n1 = d.Max(p => n.DotProduct(p.GetAsVector()));
                                Func<double, double, Point2d> goc = (a, b) => Point2d.Origin + u * a + n * b;
                                xoay[hop] = new[] { goc(u0, n0), goc(u1, n0), goc(u1, n1), goc(u0, n1) };
                            }
                        }
                        dau = j; buoc = 0;
                    }
                    if (!lai && gop.Count > 0) { lai = true; cot.RemoveAll(t => gop.Contains(t.Item2)); goto xet; }
                }
            }
            return kq;
        }

        /// Dấu chỉ có ở thang, trên dãy nét d (phương u, bậc ở vt mét theo n): đường đi (mũi tên) dọc hướng lên nằm trong bề ngang vế, phủ ≥ 70 % vế, lố mỗi đầu không quá bề rộng vế (chiếu nghỉ; dài hơn là trục, kích thước); hoặc ký hiệu cắt: nét chéo 15–75° nằm gọn trong vế, cắt từ 3 bậc.
        static bool CoDauThang(List<Point2d[]> net, List<Point2d> d, List<double> vt, Vector2d u, Vector2d n, double k)
        {
            Func<Point2d, Vector2d, double> tren = (p, v) => v.DotProduct(p.GetAsVector());
            double u0 = d.Min(p => tren(p, u)), u1 = d.Max(p => tren(p, u)), n0 = d.Min(p => tren(p, n)), n1 = d.Max(p => tren(p, n));
            return net.Any(q =>
            {
                double a = Math.Min(tren(q[0], n), tren(q[1], n)), b = Math.Max(tren(q[0], n), tren(q[1], n));
                double sn = (b - a) / q[0].GetDistanceTo(q[1]), lo = Math.Max(1 / k, u1 - u0);
                if (sn > 0.999 && q.All(p => tren(p, u) >= u0 + 0.15 / k && tren(p, u) <= u1 - 0.15 / k) && a >= n0 - lo && b <= n1 + lo) return Math.Min(b, n1) - Math.Max(a, n0) >= 0.7 * (n1 - n0);
                return sn > 0.26 && sn < 0.966 && q.All(p => tren(p, u) >= u0 - 0.1 / k && tren(p, u) <= u1 + 0.1 / k) && a >= n0 - 0.3 / k && b <= n1 + 0.3 / k && vt.Count(t => t > a * k && t < b * k) >= 3;
            });
        }

        /// L5 (b): ô X có thang = tâm một hộp thang bộ nằm trong ô, hoặc ≥ 4 nét bậc (ThangRoi) có đầu nằm trong ô hay cách mép ô ≤ 80 mm:
        /// thang chạy dọc mép ô, chỉ ngăn bằng lan can 60 mm, là một khu với ô (Karaoke 123 tầng 2). Đầu hẹp hộp thang chạm mép ô (Hoàng Gia tầng 5) thì không.
        static bool OXCoThang(List<Point2d> o, NhanThem them, double m)
        {
            Func<Point2d, bool> trong = p => TrongDaGiac(o, p) || CachVien(o, p) <= 0.08 / m;
            return them.ThangBo.Any(h => TrongDaGiac(o, h[0] + (h[1] - h[0]) * 0.5))
                || ThangRoi(BoTrungBac(them.NetPhu.Concat(them.Doan).Concat(them.BacKin).Where(q => trong(q[0]) || trong(q[1])), m), m, null, 4).Count > 0;
        }

        /// 24/12 (L5 (b), nhà phố tầng lửng ô X 3,6 x 2,7 m, vế 0,7 m sát một cạnh): thang nằm TRONG ô X = ≥ 4 nét bậc (ThangRoi) có trung điểm trong ô. Các vế phủ ≥ 90 % bề ngang ô (đo dọc nét bậc)
        /// thì là buồng thang, hoặc dấu X của khe giữa hai vế có nét bậc vẽ suốt: không tính. Các vế chiếm ≥ 1/2 diện tích ô cũng là buồng thang (luật 05/12): không tính. Nét sát mép ô (≤ 0,05 m) là tường, lan can của ô, không phải bậc. Trả các nét bậc của những vế đó, rỗng = không có thang.
        static List<Point2d[]> ThangTrongOX(List<Point2d> o, NhanThem them, double m)
        {
            List<Point2d[]> s = BoTrungBac(them.NetPhu.Concat(them.Doan).Concat(them.BacKin).Where(q => { Point2d g = q[0] + (q[1] - q[0]) * 0.5; return TrongDaGiac(o, g) && CachVien(o, g) > 0.05 / m; }), m);
            List<Point2d[]> kq = new List<Point2d[]>();
            double dtVe = 0;
            foreach (Point2d[] h in ThangRoi(s, m, null, 4))
            {
                List<Point2d[]> bac = s.Where(q => q.All(p => p.X >= h[0].X - 0.01 / m && p.X <= h[1].X + 0.01 / m && p.Y >= h[0].Y - 0.01 / m && p.Y <= h[1].Y + 0.01 / m)).ToList();
                Vector2d u = bac.Select(q => (q[1] - q[0]).GetNormal()).OrderByDescending(v => bac.Count(q => Math.Abs((q[1] - q[0]).GetNormal().DotProduct(v)) > 0.99)).First();
                Func<IEnumerable<Point2d>, Vector2d, double> be = (ds, v) => ds.Max(p => v.DotProduct(p.GetAsVector())) - ds.Min(p => v.DotProduct(p.GetAsVector()));
                dtVe += be(bac.SelectMany(q => q), u) * be(bac.SelectMany(q => q), u.GetPerpendicularVector());
                if (be(s.Where(q => Math.Abs((q[1] - q[0]).GetNormal().DotProduct(u)) > 0.99).SelectMany(q => q), u) < 0.9 * be(o, u)) kq.AddRange(bac);
            }
            return dtVe >= 0.5 * Math.Abs(DienTichDaGiac(o)) ? new List<Point2d[]>() : kq;
        }

        /// Người dùng 24/12 ("Sảnh thông tầng … đáng ra bao hết vùng chứ. Tại vì trên nó là 1 cái trần rồi"): khoang thông tầng = hộp ô X nới ra các vế thang chạy dọc sát mép ngoài ô (chỉ ngăn bằng lan can) kèm chiếu nghỉ
        /// giữa, cạnh các vế. Vế sát mép = từ 4 nét bậc vuông góc cạnh ô, đầu bậc cách cạnh ≤ 80 mm (như OXCoThang); đầu hẹp hộp thang chạm mép ô (Hoàng Gia tầng 5) thì nét bậc song song cạnh, không tính. Làm trong hệ trục của ô, mỗi cạnh nới một lần,
        /// sâu bằng bề rộng vế. null = không có vế sát mép, hoặc không chắc: tường hoặc cửa giữa ô và vế, tường cắt ngang phần nới, chỗ trống giữa / cạnh vế dài quá 2 lần bề rộng vế (lối đi, không phải chiếu nghỉ), phần nới có tên phòng,
        /// lớn hơn ô (buồng thang quanh giếng) hoặc trùm ≥ 1/2 một vùng có tên khác.
        static List<Point2d> KhoangOX(List<Point2d> o, List<List<Point2d>> vung, NhanThem them, double m, Func<List<Point2d>, bool> coTen)
        {
            if (o.Count != 4 || OXKhongRai(o, m)) return null;
            Vector2d u = (o[1] - o[0]).GetNormal(), v = new Vector2d(-u.Y, u.X);
            Func<Point2d, double[]> vao = p => new[] { (p - o[0]).DotProduct(u), (p - o[0]).DotProduct(v) };
            Func<double, double, double, double, List<Point2d>> hop = (x0, y0, x1, y1) => new[] { new[] { x0, y0 }, new[] { x1, y0 }, new[] { x1, y1 }, new[] { x0, y1 } }.Select(z => o[0] + u * z[0] + v * z[1]).ToList();
            List<double[]> g = o.Select(vao).ToList();
            double[] h = { g.Min(q => q[0]), g.Min(q => q[1]), g.Max(q => q[0]), g.Max(q => q[1]) }; // trái, dưới, phải, trên
            double aO = Math.Abs(DienTichDaGiac(o)), mep = 0.08 / m;
            if ((h[2] - h[0]) * (h[3] - h[1]) > 1.02 * aO) return null; // không phải hình chữ nhật
            List<Point2d[]> bac = them.NetPhu.Concat(them.Doan).Concat(them.BacKin).ToList();
            bool[] daNoi = new bool[4];
            for (int c = 0; c < 4; c++)
            {
                if (daNoi[c]) continue;
                int a = c % 2; // 0: cạnh trái, phải; 1: cạnh dưới, trên
                double dau = c < 2 ? -1 : 1, t = h[c], d0 = h[1 - a], d1 = h[3 - a];
                // hệ của cạnh: X dọc cạnh, Y hướng ra ngoài ô
                Func<Point2d[], Point2d[]> canh = q => q.Select(p => { double[] z = vao(p); return new Point2d(z[1 - a], dau * (z[a] - t)); }).ToArray();
                List<Point2d[]> ve = ThangRoi(BoTrungBac(bac.Select(canh).Where(q => q.Min(p => Math.Abs(p.Y)) <= mep && q.Min(p => p.Y) >= -mep && q.All(p => p.X >= d0 - mep && p.X <= d1 + mep)
                    && Math.Abs(q[0].X - q[1].X) <= 0.02 * Math.Abs(q[0].Y - q[1].Y)), m), m, null, 4).OrderBy(q => q[0].X).ToList();
                if (ve.Count == 0) continue;
                double sau = ve.Max(q => q[1].Y), het = d0, trong = 0;
                foreach (Point2d[] q in ve) { trong = Math.Max(trong, q[0].X - het); het = Math.Max(het, q[1].X); }
                if (Math.Max(trong, d1 - het) > 2 * sau || sau - ve.Min(q => q[1].Y) > 0.3 / m) continue;
                // tường: nét dọc cạnh nằm sâu trong ô 0,08–0,3 m (dấu X vẽ lố vào tường), hoặc nét ngang hết bề sâu phần nới mà ngoài các vế
                if (them.Doan.Select(canh).Any(q => { double x0 = Math.Min(q[0].X, q[1].X), x1 = Math.Max(q[0].X, q[1].X), y0 = Math.Min(q[0].Y, q[1].Y), y1 = Math.Max(q[0].Y, q[1].Y);
                    return y1 - y0 <= 0.02 * (x1 - x0) && y1 < -mep && y0 > -0.3 / m && Math.Min(x1, d1) - Math.Max(x0, d0) >= 0.5 * (d1 - d0)
                        || x1 - x0 <= 0.02 * (y1 - y0) && Math.Min(y1, sau) - Math.Max(y0, 0) >= 0.8 * sau && x0 > d0 + 0.15 / m && x1 < d1 - 0.15 / m && !ve.Any(z => x0 >= z[0].X - mep && x1 <= z[1].X + mep); })) continue;
                // cửa mở qua cạnh này: giữa ô và vế là vách (vách mỏng ≤ 80 mm lọt điều kiện trên), buồng thang riêng
                if (them.Cua.Select(canh).Any(q => Math.Min(Math.Max(q[0].X, q[1].X), d1) - Math.Max(Math.Min(q[0].X, q[1].X), d0) >= 0.5 / m && Math.Min(Math.Abs(q[0].Y), Math.Abs(q[1].Y)) <= 0.15 / m)) continue;
                double[] moi = { h[0], h[1], h[2], h[3] };
                moi[c] = t + dau * sau;
                if (coTen(a == 0 ? hop(Math.Min(t, moi[c]), d0, Math.Max(t, moi[c]), d1) : hop(d0, Math.Min(t, moi[c]), d1, Math.Max(t, moi[c])))) continue;
                h = moi; daNoi[c] = true; c = -1; // cạnh vừa dài ra: xét lại các cạnh kia (thang chữ L)
            }
            List<Point2d> kh = hop(h[0], h[1], h[2], h[3]);
            if (!daNoi.Any(x => x) || Math.Abs(DienTichDaGiac(kh)) > 2 * aO || vung.Any(f => !TrongDaGiac(f, TamO(o)) && NuaTrong(f, kh) && coTen(f))) return null;
            return kh;
        }

        /// Nét cỡ bậc (0,6–2,5 m) vẽ trùng, cạnh chung hai bậc chữ nhật, mũi bậc hai nét: trung điểm cách nhau ≤ 60 mm và cùng phương chỉ giữ một (ThangRoi đứt chuỗi ở cặp nét trùng).
        static List<Point2d[]> BoTrungBac(IEnumerable<Point2d[]> s, double m)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            foreach (Point2d[] q in s)
            {
                double L = q[0].GetDistanceTo(q[1]);
                if (L * m < 0.6 || L * m > 2.5) continue;
                Point2d g = q[0] + (q[1] - q[0]) * 0.5; Vector2d u = (q[1] - q[0]) / L;
                if (!kq.Any(r => Math.Abs(r[0].GetDistanceTo(r[1]) - L) <= 0.05 / m && (r[0] + (r[1] - r[0]) * 0.5).GetDistanceTo(g) <= 0.06 / m
                    && Math.Abs((r[1] - r[0]).DotProduct(u)) >= 0.99 * r[0].GetDistanceTo(r[1]))) kq.Add(q);
            }
            return kq;
        }

        /// Bậc thang vẽ hình chữ nhật kín (0,2–0,4 x 0,6–2,5 m): hai cạnh dài.
        static void GomBacKin(NenVung n, Polyline pl)
        {
            if (pl == null || !pl.Closed || pl.NumberOfVertices != 4) return;
            double k = 0.002 / n.Tol;
            for (int i = 0; i < 4; i++) if (pl.GetSegmentType(i) != SegmentType.Line) return;
            double a = pl.GetLineSegment2dAt(0).Length * k, b = pl.GetLineSegment2dAt(1).Length * k;
            if (Math.Min(a, b) < 0.2 || Math.Min(a, b) > 0.4 || Math.Max(a, b) < 0.6 || Math.Max(a, b) > 2.5) return;
            for (int i = a > b ? 0 : 1; i < 4; i += 2) { LineSegment2d s = pl.GetLineSegment2dAt(i); ThemDoan(n, n.BacKin, s.StartPoint, s.EndPoint); }
        }

        /// Diện tích phần chung của f và o, cắt f theo từng tam giác của o (CatNua). Không qua Region: hai mép gần trùng (lệch 0,01–2 mm) vẫn đúng.
        static double DtChung(List<Point2d> f, List<Point2d> o)
        {
            double s = 0;
            for (int i = 1; i + 1 < o.Count; i++)
            {
                List<Point2d> t = new List<Point2d> { o[0], o[i], o[i + 1] }, g = f;
                double dau = Math.Sign(DienTichDaGiac(t));
                if (dau == 0) continue;
                if (dau < 0) t.Reverse();
                for (int k = 0; k < 3 && g.Count > 0; k++) g = CatNua(g, t[k], t[(k + 1) % 3]);
                if (g.Count >= 3) s += dau * Math.Abs(DienTichDaGiac(g));
            }
            return Math.Abs(s);
        }

        /// ≥ 1/2 diện tích vùng f nằm trong o.
        static bool NuaTrong(List<Point2d> f, List<Point2d> o)
        {
            return DtChung(f, o) >= 0.5 * Math.Abs(DienTichDaGiac(f));
        }

        /// Kéo đỉnh ô X lệch ≤ 2 mm về đỉnh / cạnh vùng f: Region trừ hai mép gần trùng (lệch 0,01–2 mm) hay mất mảnh.
        static List<Point2d> BamMep(List<Point2d> o, List<Point2d> f, double tol)
        {
            return o.Select(p =>
            {
                Point2d q = f.OrderBy(z => z.GetDistanceTo(p)).First();
                if (q.GetDistanceTo(p) <= 2 * tol) return q;
                for (int i = 0; i < f.Count; i++)
                {
                    Vector2d d = f[(i + 1) % f.Count] - f[i];
                    double L2 = d.LengthSqrd, t = L2 < 1e-12 ? -1 : (p - f[i]).DotProduct(d) / L2;
                    if (t > 0 && t < 1 && (f[i] + d * t).GetDistanceTo(p) <= tol) return f[i] + d * t;
                }
                return p;
            }).ToList();
        }

        /// f trừ o. Tổng mảnh còn lại lệch |f| - DtChung quá 0,2 m² + 0,2 % |f| = Region hỏng (mép lệch 0,01–2 mm): trừ lại bằng ô đã kéo mép (BamMep);
        /// vẫn hỏng: null, người gọi giữ nguyên f. Không kéo mép khi phép trừ đầu đã đúng (nhà xoay 30 độ kéo vào thì sai).
        static List<List<Point2d>> TruVung(List<Point2d> f, List<Point2d> o, double tol, HashSet<List<Point2d>> lo)
        {
            double aF = Math.Abs(DienTichDaGiac(f)), con = aF - DtChung(f, o), cho = 0.2 * (tol / 0.002) * (tol / 0.002) + 0.002 * aF; // tol = 2 mm
            Func<List<List<Point2d>>, bool> dung = l => l != null && Math.Abs(l.Sum(g => Math.Abs(DienTichDaGiac(g))) - con) <= cho;
            List<List<Point2d>> kq = BoolVung(f, o, BooleanOperationType.BoolSubtract, tol, lo);
            if (!dung(kq)) kq = BoolVung(f, BamMep(o, f, tol), BooleanOperationType.BoolSubtract, tol, lo);
            if (!dung(kq)) kq = BoolVung(BamMep(f, o, tol), o, BooleanOperationType.BoolSubtract, tol, lo); // đỉnh của f nằm lệch trên cạnh o: kéo o không ăn
            return dung(kq) ? kq : con <= cho ? new List<List<Point2d>>() : null;
        }

        // L5 (người dùng duyệt 19/11, xưởng Quyết Thắng): khu có chữ này không rải đầu báo (mái che không công năng, công trình hiện hữu không gạch chéo,
        // phòng bơm PCCC đứng riêng). Chữ đã bỏ dấu, bỏ ký tự không phải chữ số (ChuanTen).
        static readonly string[][] KHU_TEN = { new[] { "MAICHE", "mái che" }, new[] { "KHONGCOCONGNANG", "không có công năng" }, new[] { "HIENHUU", "hiện hữu" },
            new[] { "PHONGBOM", "phòng bơm" }, new[] { "TRAMBOM", "trạm bơm" }, new[] { "NHABOM", "nhà bơm" } };

        /// Loại khu không rải theo chữ (KHU_TEN), null = không phải. SÂN chỉ khớp nguyên chữ: SÀN, SẢNH bỏ dấu cũng ra SAN...
        static string LoaiKhuTen(string t)
        {
            if (t == "SAN" || RX.Regex.IsMatch(t, @"^SAN(TRONG|GIUA|VUON|MAI|(SAU|TRUOC)(NHA)?)((S|DT|DIENTICH)?\d+M2?)?$")) return "sân"; // kèm số m² cũng nhận: SÂN SAU (S=12m2); SÂN MÁI, SÀN MÁI: mặt trên của mái; SÂN THƯỢNG có khi có mái che, không xét bằng chữ (22/12)
            // Trường học khung 6 (21/11): "PHÒNG BỘ MÔN" bỏ dấu, bỏ cách = PHONGBOMON chứa PHONGBOM, 3 phòng học bị bỏ như phòng bơm.
            foreach (string[] k in KHU_TEN) if (t.Contains(k[0]) && !(k[0].EndsWith("BOM") && t.Contains(k[0] + "ON"))) return k[1];
            return null;
        }

        /// Hộp chữ NHÌN THẤY (4 góc, theo góc xoay). MText có khung rộng / cao cố định thì điểm chèn và hộp bao là của KHUNG, chữ thật nằm chỗ khác
        /// (Hoàng Gia "KHO (S = 3m²)": khung 4,27 m chèn ngoài hành lang, chữ 1,58 m căn giữa nằm gọn trong kho): lấy bề rộng, cao chữ thật, đặt theo điểm bám,
        /// căn đoạn (\pxqc, \pxqr), thụt đầu dòng (\pi). Dàn chữ chậm: chỉ gọi cho chữ đã khớp từ khoá.
        static List<Point2d> HopChu(Entity e)
        {
            MText mt = e as MText;
            if (mt == null || mt.ActualWidth <= 0 || mt.ActualHeight <= 0)
            {
                Extents3d x = e.GeometricExtents;
                return new List<Point2d> { new Point2d(x.MinPoint.X, x.MinPoint.Y), new Point2d(x.MaxPoint.X, x.MinPoint.Y), new Point2d(x.MaxPoint.X, x.MaxPoint.Y), new Point2d(x.MinPoint.X, x.MaxPoint.Y) };
            }
            double w = mt.ActualWidth, h = mt.ActualHeight, khung = Math.Max(mt.Width, w);
            int cot = ((int)mt.Attachment - 1) % 3, hang = ((int)mt.Attachment - 1) / 3; // 1..9: hàng Top / Middle / Bottom, cột Left / Center / Right
            RX.Match can = RX.Regex.Match(mt.Contents, @"\\p[^;]*?q([lcrjd])");
            string c = can.Success ? can.Groups[1].Value : cot == 1 ? "c" : cot == 2 ? "r" : "l";
            double thut = RX.Regex.Matches(mt.Contents, @"\\pi([\d.]+)").Cast<RX.Match>().Select(z => double.Parse(z.Groups[1].Value, CultureInfo.InvariantCulture)).DefaultIfEmpty(0).Min();
            double x0 = -cot * khung / 2 + (c == "c" ? (khung - w) / 2 : c == "r" ? khung - w : Math.Min(thut, khung - w)), y1 = hang * h / 2;
            Vector2d u = new Vector2d(Math.Cos(mt.Rotation), Math.Sin(mt.Rotation)), v = new Vector2d(-u.Y, u.X);
            Point2d g = new Point2d(mt.Location.X, mt.Location.Y) + u * x0 + v * (y1 - h);
            return new List<Point2d> { g, g + u * w, g + u * w + v * h, g + v * h };
        }

        /// Điểm chèn của chữ có hộp nhìn thấy hop. MText khung rộng căn giữa chèn xa chữ (Hoàng Gia T1 "KHO (S = 3m²)": chèn ở ô bên trái, chữ nằm gọn trong kho):
        /// điểm chèn cách chữ quá nửa chiều cao chữ không nói lên ô của chữ, trả tâm chữ.
        static Point2d DiemChen(Entity e, List<Point2d> hop)
        {
            DBText d = e as DBText;
            Point3d q = d == null ? ((MText)e).Location : d.Justify == AttachmentPoint.BaseLeft ? d.Position : d.AlignmentPoint;
            Point2d p = new Point2d(q.X, q.Y);
            double cao = d == null ? ((MText)e).TextHeight : d.Height;
            return TrongDaGiac(hop, p) || CachVong(hop, p) <= cao / 2 ? p : TamO(hop);
        }

        /// Tâm chữ và điểm chèn rơi vào hai ô khác nhau: chữ tràn khỏi ô quá hẹp (chữ WC, KHO dài hơn bề ngang ô), nó thuộc ô NHỎ hơn. Trả điểm đại diện của chữ.
        /// Lòng tường hai nét, hộp gen (hẹp hơn HOP_SAU_M, < 1 m²) không phải ô của chữ.
        /// Có nền khối cứng: giữa hai ô phải có tường hay cửa; chỉ cách nhau dải khép tưởng tượng thì chữ nằm trọn trong một phòng (karaoke SV T3), giữ tâm chữ.
        static Point2d ChuVeO(List<List<Point2d>> mat, Point2d tam, Point2d chen, double m, NenKhoi nk = null)
        {
            List<Point2d> a = MatNhoNhat(mat, tam), b = a == null ? null : MatNhoNhat(mat, chen);
            if (b == null || ReferenceEquals(a, b) || DienTichDaGiac(b) >= DienTichDaGiac(a)) return tam;
            int buoc = (int)Math.Ceiling(tam.GetDistanceTo(chen) * m / 0.02);
            if (nk != null && !Enumerable.Range(1, buoc).Select(i => tam + (chen - tam) * (i / (double)buoc))
                .Any(p => nk.Khoi.Any(k => k.Chua(p)) || nk.Cau.Any(q => TrongDaGiac(q, p) && CoCuaO(nk, q)))) return tam;
            return DienTichDaGiac(b) * m * m >= 1 && RongHepNhat(b) * m >= HOP_SAU_M ? chen : tam;
        }

        /// Chữ khu không rải (L5), chữ tên phòng có "PHÒNG" (L8: phòng có tên thì không bỏ vì nằm ngoài trục / cụm nhỏ) và chữ tên bất kỳ ≥ 3 chữ cái
        /// (L5b: KHO 1, BẢO VỆ không bỏ theo mái che; mã cửa D1, cốt +0.000 không tính). Lưu tâm hộp bao chữ.
        static void GomChuKhu(NenVung n, Entity e, string t)
        {
            try
            {
                string loai = LoaiKhuTen(t);
                if (t.Length > 30 && loai == null)
                {
                    // 16/12 (Hoàng Gia T3/T4 nhãn MText 4 dòng "PHÒNG NGỦ (S = 16.4m²)" / "Diện tích vật dụng…" / "Số lượng…" / "Mật độ…": phòng ngủ bị bỏ
                    // như mặt con khối WC vì chữ dài không thành tên): chữ nhiều dòng xét dòng đầu; ghi chú dài một dòng vẫn bỏ.
                    string d1 = (e is MText ? ((MText)e).Text : "").Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).FirstOrDefault(s => s.Length > 0);
                    if (d1 == null) return;
                    t = ChuanTen(d1);
                    if (t.Length > 30) return;
                    loai = LoaiKhuTen(t);
                }
                bool phong = loai == null && t.Contains("PHONG") && !t.Contains("PHONGCHAY"); // review 21/11: "PHÒNG CHÁY CHỮA CHÁY" của khung tên không phải tên phòng
                // Người dùng 28/11 (TESTVUNGBCHAY tầng 1: "P.104", "P.giặt"): tên phòng viết tắt "P." + mã / chữ cũng là tên phòng.
                string tho = e is DBText ? ((DBText)e).TextString : e is MText ? ((MText)e).Text : "";
                if (loai == null && !phong && t.Length <= 12 && RX.Regex.IsMatch(tho.Trim(), "^[Pp]\\s*\\.\\s*[^\\s.]")) phong = true;
                if (loai == null && LaTenKhongVung(tho)) phong = true; // 24/12: "GIẶT", "LAUNDRY", "BAN CÔNG" không kèm chữ PHÒNG cũng là tên phòng: mặt nhỏ giữ riêng, không gộp sang phòng kề, rồi Rai.cs bỏ (bo_phong_giat, bo_ban_cong)
                // 30/11 (khung 7 nhà ở XH: "CĂN TM-20", "CĂN HỘ 12"): tên căn hộ, tâm hộp chữ (Rai.cs giữ mặt nuốt WC có tên căn).
                if (loai == null && !phong && RX.Regex.IsMatch(t, "^CAN(HO)?[A-Z]{0,3}\\d"))
                { Extents3d xc = e.GeometricExtents; n.TenCan.Add(new Point2d((xc.MinPoint.X + xc.MaxPoint.X) / 2, (xc.MinPoint.Y + xc.MaxPoint.Y) / 2)); }
                if (loai == null && !phong)
                {
                    // shortcut: L5b lấy điểm chèn chữ, không tính hộp bao (bản vẽ thật nghìn chữ: GeometricExtents đẩy dựng phòng quá 10 s); chữ căn trái dài vượt tường thì vẫn đúng phòng.
                    if (t.Count(char.IsLetter) < 3) return;
                    DBText d = e as DBText;
                    Point3d q = d == null ? ((MText)e).Location : (d.Justify == AttachmentPoint.BaseLeft ? d.Position : d.AlignmentPoint);
                    // 22/12 (Hoàng Gia T3 "KHO (S = 3m²)"): KHO là tên phòng, ô kho nhỏ vẫn là phòng (Rai.cs phong_ten). Không vào TenPhong: nhà kho lớn vẫn chia theo vì kèo.
                    bool kho = RX.Regex.IsMatch(tho, @"^\s*KHO(?!\p{L})", RX.RegexOptions.IgnoreCase);
                    if (kho || t.Contains("HANHLANG"))
                    {
                        List<Point2d> hk = HopChu(e);
                        n.ChuChen[TamO(hk)] = DiemChen(e, hk);
                        n.TenChu.Add(TamO(hk)); n.TenTam.Add(TamO(hk));
                        if (kho) n.TenHop.Add(new KeyValuePair<List<Point2d>, string>(hk, tho)); else n.ChuHanhLang.Add(TamO(hk));
                        return;
                    }
                    n.TenChu.Add(new Point2d(q.X, q.Y));
                    n.TenTam.Add(d == null ? TamMText((MText)e) : new Point2d(q.X, q.Y));
                    return;
                }
                List<Point2d> hop = HopChu(e);
                Point2d c = TamO(hop);
                n.ChuChen[c] = DiemChen(e, hop);
                if (loai != null) { n.KhuTen.Add(new KeyValuePair<Point2d, string>(c, loai)); return; }
                n.TenChu.Add(c);
                n.TenPhong.Add(c);
                n.TenHop.Add(new KeyValuePair<List<Point2d>, string>(hop, tho));
                n.TenTam.Add(c);
            }
            catch (System.Exception) { } // chữ không có hộp bao: bỏ
        }

        /// Người dùng 25/11 (Karaoke 123: quét tầng 1 + tầng 2 một lần): tên mặt bằng ghi số tầng, là chữ, MText hoặc thuộc tính block khung tên
        /// (NAMECHITIET: DONG2 = "MẶT BẰNG BÁO CHÁY DƯỚI TRẦN TẦNG 1"; các thuộc tính ghép lại rồi đọc). Ghi tâm hộp bao + số tầng (SoTang).
        static void GomTenTang(NenVung n, Entity e)
        {
            if (e is AttributeDefinition) return; // giá trị mặc định trong định nghĩa block, không phải tên thật
            DBText dt = e as DBText;
            MText mt = e as MText;
            BlockReference br = e as BlockReference;
            if (dt == null && mt == null && (br == null || br is Table || br.ObjectId.IsNull)) return;
            try
            {
                List<string> ds = new List<string>();
                if (dt != null) ds.Add(dt.TextString);
                else if (mt != null) ds.Add(mt.Text);
                else
                    foreach (ObjectId id in br.AttributeCollection)
                    {
                        AttributeReference ar = n.Tr.GetObject(id, OpenMode.ForRead) as AttributeReference;
                        if (ar != null) ds.Add(ar.TextString);
                    }
                double so = ds.Count == 0 ? double.NaN : SoTang(string.Join(" ", ds));
                if (double.IsNaN(so)) return;
                Extents3d x = e.GeometricExtents;
                n.TenTang.Add(new KeyValuePair<Point2d, double>(new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2), so));
            }
            catch (System.Exception) { } // không có hộp bao: bỏ
        }

        /// Số tầng trong tên mặt bằng (phải có "MẶT BẰNG" hoặc "MB"): TẦNG 2 = 2, TẦNG 2-5 = 2 (tầng thấp nhất), TẦNG HẦM 1 / HẦM 1 = -1, TẦNG TRỆT = 0,9,
        /// TẦNG LỬNG = 1,5, LẦU 1 = 1,9, MÁI / TUM = 1000 (MÁI CHE không tính). Không đọc được: NaN.
        static double SoTang(string s)
        {
            string t = " " + RX.Regex.Replace(BoDau(s).ToUpperInvariant(), "[^A-Z0-9]+", " ").Trim() + " ";
            if (!t.Contains(" MAT BANG ") && !t.Contains(" MB ")) return double.NaN;
            RX.Match k = RX.Regex.Match(t, " (?:TANG )?HAM ?(\\d*) ");
            if (k.Success) return -(k.Groups[1].Value.Length > 0 ? int.Parse(k.Groups[1].Value) : 1);
            if (RX.Regex.IsMatch(t, " (?:TANG )?TRET ")) return 0.9;
            if (t.Contains(" TANG LUNG ")) return 1.5;
            k = RX.Regex.Match(t, " TANG (\\d+) ");
            if (k.Success) return int.Parse(k.Groups[1].Value);
            k = RX.Regex.Match(t, " LAU (\\d+) ");
            if (k.Success) return int.Parse(k.Groups[1].Value) + 0.9;
            if (RX.Regex.IsMatch(t, " (?:TANG )?(?:MAI|TUM) (?!CHE )")) return 1000;
            return double.NaN;
        }

        // L1 (người dùng duyệt 20/11, xưởng Quyết Thắng): cột chữ I đặt trên layer tên ống ($.2.9DN25). Bản cánh, bụng chữ I là hai nét song song cách 96–131 mm,
        // CacMat coi là tường hai nét có lỗ mở rồi khép khe tới cột kế bên (SongDoi, ≤ 12 m) thành tường ảo, ra ô giả 4,7 x 5,2 m giữa hai hàng cột.
        // Cột nhận theo HÌNH: polyline kín nhỏ (hai cạnh hộp bao 0,1–1,2 m) cùng cỡ, lặp thẳng hàng ≥ 3 cái. Nét cột vẫn dựng mặt nhưng không khép khe (CacMat khongNoi).
        // shortcut: chỉ polyline kín (cả polyline trong block); cột vẽ bằng 4 line rời hoặc chỉ có hatch chưa nhận, gặp thì thêm.
        const double COT_MIN_M = 0.1, COT_MAX_M = 1.2;

        /// Ghi polyline kín nhỏ vừa thêm vào ra (từ chỉ số dau) làm ứng viên cột.
        static void GhiCotUng(NenVung n, Polyline pl, List<Point2d[]> ra, int dau)
        {
            int so = pl.NumberOfVertices;
            if (ra.Count - dau < 4 || so < 4) return;
            if (!pl.Closed && pl.GetPoint2dAt(0).GetDistanceTo(pl.GetPoint2dAt(so - 1)) > n.Tol) return;
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            for (int i = dau; i < ra.Count; i++)
                foreach (Point2d p in ra[i]) { x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y); }
            double k = 0.002 / n.Tol, r = (x1 - x0) * k, c = (y1 - y0) * k; // n.Tol = 2 mm theo đơn vị bản vẽ
            if (Math.Max(r, c) > COT_MAX_M || Math.Min(r, c) < COT_MIN_M) return;
            if (Math.Max(r, c) > 2.5 * Math.Min(r, c)) return; // review 20/11: trụ tường 1000 x 220 vẽ polyline kín để hatch không phải cột
            n.CotUng.Add(new CotUng { Tam = new Point2d((x0 + x1) / 2, (y0 + y1) / 2), R = r, C = c, Doan = ra.GetRange(dau, ra.Count - dau) });
        }

        /// Cột thật trong các ứng viên: cùng cỡ (lệch ≤ 50 mm, kể cả xoay 90°) và ≥ 3 cái cùng hàng hoặc cùng cột (tâm lệch ≤ 0,15 m).
        /// Thêm tâm cột vào tam; trả các đoạn của cột (CacMat không khép khe từ các đoạn này).
        static HashSet<Point2d[]> TachCot(NenVung n, List<Point2d> tam)
        {
            HashSet<Point2d[]> kq = new HashSet<Point2d[]>();
            double sai = 0.15 * n.Tol / 0.002;
            foreach (CotUng a in n.CotUng)
            {
                int hang = 0, cot = 0;
                foreach (CotUng b in n.CotUng)
                {
                    bool coCo = (Math.Abs(a.R - b.R) <= 0.05 && Math.Abs(a.C - b.C) <= 0.05) || (Math.Abs(a.R - b.C) <= 0.05 && Math.Abs(a.C - b.R) <= 0.05);
                    if (!coCo) continue;
                    if (Math.Abs(a.Tam.Y - b.Tam.Y) <= sai) hang++; // tính cả chính nó
                    if (Math.Abs(a.Tam.X - b.Tam.X) <= sai) cot++;
                }
                if (hang < 3 && cot < 3) continue;
                tam.Add(a.Tam);
                foreach (Point2d[] s in a.Doan) kq.Add(s);
            }
            return kq;
        }

        // L2 (người dùng duyệt 20/11, xưởng mái kèo, PCCC_RAI LoaiTran MaiKeo): khoang = giữa hai hàng vì kèo (tim hàng cột), chạy hết bề rộng xưởng tới tường;
        // không chia theo xà gồ. shortcut: chỉ chia phòng ≥ 200 m², hai cạnh hộp bao ≥ 10 m (văn phòng, phòng nhỏ giữ nguyên, L3); xưởng không vẽ cột
        // mượn hàng cột cách hộp bao ≤ 6 m (xưởng kề bên); phương chia là phương có nhiều hàng cắt lòng phòng hơn.
        const double VI_KEO_M2_MIN = 200, VI_KEO_CANH_MIN_M = 10, VI_KEO_GAN_M = 6;

        /// Đường tim hàng vì kèo cắt phòng z (đoạn phủ hết hộp bao, nới 1 m mỗi đầu), dùng làm "dầm" cho ChiaKhoang. Hàng = toạ độ có ≥ 2 cột (cot: mọi cột của
        /// mặt bằng); chỉ lấy hàng của cột gần phòng, cách biên hộp bao > 1 m (hàng cột nằm ở tường biên không chia gì).
        static List<Point2d[]> DuongViKeo(List<Point2d> z, List<Point2d> cot, double m)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            double x0 = z.Min(p => p.X), y0 = z.Min(p => p.Y), x1 = z.Max(p => p.X), y1 = z.Max(p => p.Y);
            if (cot.Count < 2 || Math.Abs(DienTichDaGiac(z)) * m * m < VI_KEO_M2_MIN || (x1 - x0) * m < VI_KEO_CANH_MIN_M || (y1 - y0) * m < VI_KEO_CANH_MIN_M) return kq;
            double gan = VI_KEO_GAN_M / m, sai = 0.15 / m, le = 1 / m, vao = 0.6 / m;
            List<Point2d> c = cot.Where(p => p.X >= x0 - gan && p.X <= x1 + gan && p.Y >= y0 - gan && p.Y <= y1 + gan).ToList();
            // Thử 20/11 (Quyết Thắng): cột hiên nhà văn phòng cách xưởng < 6 m thành 2 hàng thừa (3 khoang mỏng). Hàng phải có ≥ 2 cột nằm trong bề ngang
            // của chính phòng (± 0,6 m); chỉ khi phòng không có hàng nào như vậy mới mượn hàng của cột gần (xưởng kề bên không vẽ cột).
            Func<Func<Point2d, double>, Func<Point2d, double>, double, double, double, double, double, List<double>> hang = (toaDo, khac, a, b, ka, kb, nam) =>
            {
                List<double> h = new List<double>();
                foreach (double v in c.Select(toaDo).OrderBy(t => t))
                    if ((h.Count == 0 || v - h[h.Count - 1] > sai) && v > a + le && v < b - le
                        && cot.Count(q => Math.Abs(toaDo(q) - v) <= sai && khac(q) >= ka - nam && khac(q) <= kb + nam) >= 2) h.Add(v);
                // Dải sát biên hẹp hơn nửa bước vì kèo (phần lồi tường đầu hồi, 2 m) không thành khoang riêng: bỏ hàng đó, dải gộp vào khoang kề.
                if (h.Count >= 2)
                {
                    List<double> buoc = h.Zip(h.Skip(1), (p, q) => q - p).OrderBy(t => t).ToList();
                    double nua = buoc[buoc.Count / 2] / 2;
                    h = h.Where(v => v - a >= nua && b - v >= nua).ToList();
                }
                return h;
            };
            List<double> ys = hang(p => p.Y, p => p.X, y0, y1, x0, x1, vao), xs = hang(p => p.X, p => p.Y, x0, x1, y0, y1, vao);
            // Review 21/11: lượt mượn chỉ đếm cột trong bề ngang phòng nới thêm một bề ngang (xưởng kề bên cùng cỡ), không đếm cột cùng toạ độ ở bất kỳ đâu trên bản vẽ.
            if (ys.Count == 0 && xs.Count == 0) { ys = hang(p => p.Y, p => p.X, y0, y1, x0, x1, x1 - x0); xs = hang(p => p.X, p => p.Y, x0, x1, y0, y1, y1 - y0); }
            if (ys.Count == 0 && xs.Count == 0) return kq;
            if (ys.Count >= xs.Count) foreach (double y in ys) kq.Add(new[] { new Point2d(x0 - le, y), new Point2d(x1 + le, y) });
            else foreach (double x in xs) kq.Add(new[] { new Point2d(x, y0 - le), new Point2d(x, y1 + le) });
            return kq;
        }

        /// ATTRIBUTE hiện, 1–3 ký tự của một block nằm trong database: tâm hộp bao + chữ (tên trục).
        static IEnumerable<KeyValuePair<Point3d, string>> ChuTrucThuocTinh(NenVung n, BlockReference br)
        {
            foreach (ObjectId ia in br.AttributeCollection)
            {
                AttributeReference ar = n.Tr.GetObject(ia, OpenMode.ForRead) as AttributeReference;
                if (ar == null || ar.Invisible) continue;
                string ta = ar.TextString.Trim();
                if (ta.Length == 0 || ta.Length > 3) continue;
                Extents3d xa = ar.GeometricExtents;
                yield return new KeyValuePair<Point3d, string>(xa.MinPoint + (xa.MaxPoint - xa.MinPoint) * 0.5, ta);
            }
        }

        /// 27/12 (chung cư: cả lưới trục là một block, bóng trục là block con có ATTRIBUTE): Explode không đem theo ATTRIBUTE của block con,
        /// nên đọc trong định nghĩa của block ngoài rồi đặt theo phép biến của nó. Mỗi định nghĩa chỉ duyệt một lần.
        static void NhanTrucLong(NenVung n, BlockReference br)
        {
            List<KeyValuePair<Point3d, string>> ds;
            if (!n.TrucLong.TryGetValue(br.BlockTableRecord, out ds))
            {
                n.TrucLong[br.BlockTableRecord] = ds = new List<KeyValuePair<Point3d, string>>();
                BlockTableRecord b = n.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                if (b == null) return;
                foreach (ObjectId id in b)
                    if (id.ObjectClass.DxfName == "INSERT")
                        try { ds.AddRange(ChuTrucThuocTinh(n, (BlockReference)n.Tr.GetObject(id, OpenMode.ForRead))); }
                        catch (System.Exception) { } // attribute lỗi / không hộp bao: bỏ block con đó
            }
            foreach (KeyValuePair<Point3d, string> k in ds)
            {
                Point3d p = k.Key.TransformBy(br.BlockTransform);
                n.NhanTruc.Add(new KeyValuePair<Point2d, string>(new Point2d(p.X, p.Y), k.Value));
            }
        }

        /// Ký hiệu trục (người dùng 17/11: "ngoài đường trục thì không phân vùng khi không được cho phép"; file KOCHAM vẽ trục bằng polyline nét liền layer 0
        /// trong block, cắt văn phòng): block có tên / layer chứa TRUC, AXIS, GRID cỡ 0,3–4 m, hoặc vòng tròn 0,2–1 m có chữ ngắn bên trong. Lưu tâm hộp bao.
        static void GomTruc(NenVung n, Entity e, ObjectId lop)
        {
            try
            {
                BlockReference br = e as BlockReference;
                Circle ci = e as Circle;
                DBText dt = e as DBText;
                MText mt = e as MText;
                if (br != null && !(br is Table))
                {
                    // 30/11 nhà phố: bóng trục là block tên bất kỳ (MODUL-X, layer A_NOTE), tên trục nằm trong ATTRIBUTE (nổ block chỉ ra định nghĩa rỗng).
                    // Block nổ ra từ block khác (không nằm trong database) không có AttributeCollection: lỗi ở đây không được bỏ phần xét tên block bên dưới
                    // (soát 30/11: hoc_bao_chay khung 7 mất khung trục -> 79 còn 78 vùng).
                    if (br.Database != null)
                        try
                        {
                            foreach (KeyValuePair<Point3d, string> k in ChuTrucThuocTinh(n, br)) n.NhanTruc.Add(new KeyValuePair<Point2d, string>(new Point2d(k.Key.X, k.Key.Y), k.Value));
                        }
                        catch (System.Exception) { } // attribute lỗi / không hộp bao: bỏ, vẫn xét tên block như cũ
                    LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                    string t = ChuanTen(br.Name + " " + (l == null ? "" : l.Name)); // không BoKienTruc: bóng trục hay nằm trên layer "KIEN TRUC", mất mốc thì phòng ngoài trục áp chót bị bỏ
                    if (!t.Contains("TRUC") && !t.Contains("AXIS") && !t.Contains("GRID")) return;
                    Extents3d x = br.GeometricExtents;
                    double co = Math.Max(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y) * 0.002 / n.Tol;
                    if (co >= 0.3 && co <= 4) n.MocTruc.Add(new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2));
                }
                else if (ci != null)
                {
                    double r = ci.Radius * 0.002 / n.Tol;
                    if (r >= 0.2 && r <= 1) n.Tron.Add(new KeyValuePair<Point2d, double>(new Point2d(ci.Center.X, ci.Center.Y), ci.Radius));
                }
                else if (dt != null || mt != null)
                {
                    string t = (dt != null ? dt.TextString : mt.Text).Trim();
                    if (t.Length == 0 || t.Length > 5) return;
                    Extents3d x = e.GeometricExtents;
                    Point2d c = new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2);
                    n.ChuNgan.Add(c);
                    if (t.Length <= 3 && !(e is AttributeDefinition)) n.NhanTruc.Add(new KeyValuePair<Point2d, string>(c, t));
                }
            }
            catch (System.Exception) { } // không có hộp bao: bỏ
        }

        /// Toạ độ trục từ tâm ký hiệu trục: các ký hiệu cùng cột (x lệch ≤ 0,5 m, ≥ 2 cái) là đầu trục ngang -> y; cùng hàng -> x (trục đứng).
        /// truc = {xs, ys}; khung = [x0, y0, x1, y1] trục ngoài cùng (NaN = không biết phương đó). Không đủ ký hiệu: null.
        /// hop (khung chọn): chỉ giữ trục đi qua khung (trục ngang có y trong khung, trục đứng có x trong khung), bỏ trục của tờ bên cạnh.
        static double[] KhungTruc(List<Point2d> moc, double m, double[] hop, out List<double>[] truc)
        {
            truc = new[] { new List<double>(), new List<double>() };
            double gan = 0.5 / m;
            foreach (Point2d p in moc)
            {
                // ≥ 3 ký hiệu: cặp ký hiệu hai đầu một trục (trái + phải) không thành "hàng".
                if (moc.Count(q => Math.Abs(q.Y - p.Y) <= gan) >= 3 && (hop == null || (p.X >= hop[0] && p.X <= hop[2]))) truc[0].Add(p.X); // cùng hàng: trục đứng
                if (moc.Count(q => Math.Abs(q.X - p.X) <= gan) >= 3 && (hop == null || (p.Y >= hop[1] && p.Y <= hop[3]))) truc[1].Add(p.Y); // cùng cột: trục ngang
            }
            if (truc[0].Count < 2 && truc[1].Count < 2) return null;
            return new[] { truc[0].Count >= 2 ? truc[0].Min() : double.NaN, truc[1].Count >= 2 ? truc[1].Min() : double.NaN,
                           truc[0].Count >= 2 ? truc[0].Max() : double.NaN, truc[1].Count >= 2 ? truc[1].Max() : double.NaN };
        }

        /// Hatch gạch chéo (ANSI31–36, hoặc kiểu User nét nghiêng 45°): người dùng 14/11 "gạch chéo = công trình hiện hữu, không rải".
        static bool LaGachCheo(Hatch h)
        {
            if (h.PatternType == HatchPatternType.UserDefined) return Math.Abs(Math.Abs(h.PatternAngle * 180 / Math.PI) % 90 - 45) <= 10;
            return new[] { "ANSI31", "ANSI32", "ANSI33", "ANSI34", "ANSI35", "ANSI36" }.Contains((h.PatternName ?? "").ToUpperInvariant());
        }

        /// Các vòng biên của hatch (WCS, cung lấy 9 điểm). shortcut: vòng lỗ trong hatch cũng tính là vùng gạch chéo.
        static List<List<Point2d>> VongHatch(Hatch h)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            try
            {
                for (int i = 0; i < h.NumberOfLoops; i++)
                {
                    HatchLoop lp = h.GetLoopAt(i);
                    if (VongChu(lp)) continue; // luật 05/12 S1: khung quanh chữ không phải mảng gạch chéo (TH loivungBC: tâm phòng rơi vào textbox)
                    List<Point2d> d = new List<Point2d>();
                    if (lp.IsPolyline) foreach (BulgeVertex v in lp.Polyline) d.Add(v.Vertex);
                    else foreach (Curve2d c in lp.Curves) d.AddRange(c.GetSamplePoints(c is LineSegment2d ? 2 : 9));
                    if (d.Count >= 3) kq.Add(d);
                }
            }
            catch (System.Exception) { }
            return kq;
        }

        static Point2d DiemGan(Point2d[] s, Point2d q)
        {
            Vector2d r = s[1] - s[0];
            double t = r.LengthSqrd < 1e-18 ? 0 : Math.Max(0, Math.Min(1, (q - s[0]).DotProduct(r) / r.LengthSqrd));
            return s[0] + r * t;
        }

        static double CachDoan(Point2d[] s, Point2d q)
        {
            return DiemGan(s, q).GetDistanceTo(q);
        }

        /// Lan can / mép sàn quanh ô cầu thang, lỗ thông tầng vẽ 2 nét mảnh trên layer không phải tường, nối từ cột / tường này sang cột / tường kia
        /// (Karaoke 123 tầng 2, 21/11: hành lang trên buồng thang hở thông xuống thang + ô thông tầng ra ngoài nhà, không thành phòng; mẫu có đầu báo
        /// ở đoạn hành lang đó). Lượt chỉ-tường lấy thêm LINE ≥ 2 m (cạnh polyline kín mỏng ≥ 1,2 m) có nét song song cách 20–300 mm phủ ≥ 80 %, HAI đầu chạm (≤ 50 mm) nét tường / cột.
        /// Lan can vẽ polyline kín 4 cạnh thẳng mỏng (Karaoke 123 T2, handle 25EC1: 60 x 1800 giữa 2 cột): cạnh ngắn 40–90 mm, cạnh dài ≥ 1 m.
        /// Trường học khung 6 có vách 100 mm (layer THAY3) và kính 20 mm (THAY 1) vẽ polyline kín: nhận cả hai thì 112 vùng còn 98 / 111.
        static bool LanCanKin(Polyline pl, double tol)
        {
            if (pl.NumberOfVertices != 4) return false;
            double[] c = new double[4];
            for (int i = 0; i < 4; i++)
            {
                if (pl.GetSegmentType(i) != SegmentType.Line) return false;
                c[i] = pl.GetLineSegment2dAt(i).Length;
            }
            double ngan = Math.Min(c[0], c[1]), dai = Math.Max(c[0], c[1]);
            return Math.Abs(c[0] - c[2]) <= tol && Math.Abs(c[1] - c[3]) <= tol && ngan >= tol * 20 && ngan <= tol * 45 && dai >= tol * 500;
        }

        static List<Point2d[]> LanCan(List<Point2d[]> phu, List<Point2d[]> tuong, double tol, HashSet<Point2d[]> kin = null)
        {
            List<Point2d[]> ra = new List<Point2d[]>();
            double cham = tol * 25;
            // ≥ 2 m; cạnh polyline kín mỏng (LanCanKin) ≥ 1,2 m: lan can 1,8 m giữa 2 cột đầu hành lang (Karaoke 123 T2 23/11). Hạ chung 1,2 m thì trường
            // học khung 6 bắt nhầm nét mảnh: 112 vùng còn 98.
            List<Point2d[]> dn = phu.Where(s => s[0].GetDistanceTo(s[1]) >= (kin != null && kin.Contains(s) ? tol * 600 : tol * 1000)).ToList();
            if (dn.Count < 2 || tuong.Count == 0) return ra;
            LuoiDoan lt = new LuoiDoan(tuong, tol * 250);
            Func<Point2d, bool> chamTuong = p => lt.Tim(p.X - cham, p.Y - cham, p.X + cham, p.Y + cham).Any(j => CachDoan(tuong[j], p) <= cham);
            List<Point2d[]> hai = dn.Where(s => chamTuong(s[0]) && chamTuong(s[1])).ToList();
            foreach (Point2d[] s in hai)
            {
                double L = s[0].GetDistanceTo(s[1]);
                Vector2d u = (s[1] - s[0]) / L;
                if (hai.Any(t =>
                {
                    if (t == s) return false;
                    double Lt = t[0].GetDistanceTo(t[1]);
                    Vector2d v = (t[1] - t[0]) / Lt;
                    double cach = Math.Abs(u.X * (t[0].Y - s[0].Y) - u.Y * (t[0].X - s[0].X));
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.02 || cach < tol * 10 || cach > tol * 150) return false;
                    double a0 = (t[0] - s[0]).DotProduct(u), a1 = (t[1] - s[0]).DotProduct(u);
                    return Math.Min(L, Math.Max(a0, a1)) - Math.Max(0, Math.Min(a0, a1)) >= 0.8 * Math.Min(L, Lt);
                })) ra.Add(s);
            }
            return ra;
        }

        /// Ô có dấu X (người dùng chốt 14/11: lỗ thông tầng, không bố trí): hai đoạn dài ≥ 1 m, dài gần bằng nhau, cắt nhau tại trung điểm của cả hai,
        /// 4 đầu mút nằm trên nét khác (4 góc ô). Bỏ 2 đường chéo khỏi doan (ô thành một mặt), trả 4 góc từng ô (ngược chiều kim đồng hồ).
        static List<List<Point2d>> TachOX(List<Point2d[]> doan, double tol)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            int[] ds = Enumerable.Range(0, doan.Count).Where(i => doan[i][0].GetDistanceTo(doan[i][1]) >= tol * 500)
                .OrderBy(i => doan[i][0].X + doan[i][1].X).ToArray();
            HashSet<int> bo = new HashSet<int>();
            for (int ii = 0; ii < ds.Length; ii++)
            {
                int i = ds[ii];
                if (bo.Contains(i)) continue;
                Point2d a = doan[i][0], b = doan[i][1];
                double Li = a.GetDistanceTo(b), mx = (a.X + b.X) / 2, my = (a.Y + b.Y) / 2;
                for (int jj = ii + 1; jj < ds.Length; jj++)
                {
                    int j = ds[jj];
                    Point2d c = doan[j][0], d = doan[j][1];
                    if ((c.X + d.X) / 2 - mx > 0.03 * Li) break;
                    double Lj = c.GetDistanceTo(d);
                    if (bo.Contains(j) || Math.Abs(Li - Lj) > 0.05 * Li || Math.Abs((c.X + d.X) / 2 - mx) > 0.02 * Li || Math.Abs((c.Y + d.Y) / 2 - my) > 0.02 * Li) continue;
                    Vector2d u = (b - a) / Li, v = (d - c) / Lj;
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) < 0.2) continue; // gần song song: không phải dấu X
                    if (!new[] { a, b, c, d }.All(q => Enumerable.Range(0, doan.Count).Any(k => k != i && k != j && CachDoan(doan[k], q) <= tol * 5))) continue;
                    bo.Add(i); bo.Add(j);
                    List<Point2d> o = new List<Point2d> { a, c, b, d };
                    if (DienTichDaGiac(o) < 0) o.Reverse();
                    kq.Add(o);
                    break;
                }
            }
            foreach (int i in bo.OrderByDescending(x => x)) doan.RemoveAt(i);
            return kq;
        }

        /// Người dùng 28/11 (TESTVUNGBCHAY: dấu X vẽ NÉT KHUẤT, layer "NA_04. NET KHUAT"; ô thông tầng trục 6–7 vẽ lệch: một đường chéo dời 100 mm,
        /// đầu nằm trong dải tường): cặp nét xiên nét đứt dài ≥ 0,5 m, dài lệch ≤ 10 %, cắt nhau gần trung điểm cả hai (≤ 5 % chiều dài), bốn đầu nằm
        /// ở bốn góc hộp bao (≤ 5 % đường chéo hộp) = dấu X; ô = hộp bao bốn đầu (ngược chiều kim đồng hồ). Không đòi đầu chạm tường như TachOX.
        static List<List<Point2d>> OXKhuat(List<Point2d[]> s, double tol)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            if (s == null) return kq;
            List<Point2d[]> ds = s.Where(q => q[0].GetDistanceTo(q[1]) >= tol * 250).OrderBy(q => q[0].X + q[1].X).ToList();
            bool[] dung = new bool[ds.Count];
            for (int i = 0; i < ds.Count; i++)
            {
                if (dung[i]) continue;
                Point2d a = ds[i][0], b = ds[i][1];
                double Li = a.GetDistanceTo(b), mx = (a.X + b.X) / 2;
                for (int j = i + 1; j < ds.Count; j++)
                {
                    Point2d c = ds[j][0], d = ds[j][1];
                    if ((c.X + d.X) / 2 - mx > 0.1 * Li) break;
                    double Lj = c.GetDistanceTo(d);
                    if (dung[j] || Math.Abs(Li - Lj) > 0.1 * Math.Max(Li, Lj)) continue;
                    Vector2d u = (b - a) / Li, v = (d - c) / Lj, w = c - a;
                    double cr = u.X * v.Y - u.Y * v.X;
                    if (Math.Abs(cr) < 0.2) continue;
                    double t = (w.X * v.Y - w.Y * v.X) / cr, r = (w.X * u.Y - w.Y * u.X) / cr;
                    if (Math.Abs(t - Li / 2) > 0.05 * Li || Math.Abs(r - Lj / 2) > 0.05 * Lj) continue;
                    Point2d[] g = { a, b, c, d };
                    double x0 = g.Min(p => p.X), y0 = g.Min(p => p.Y), x1 = g.Max(p => p.X), y1 = g.Max(p => p.Y), e = 0.05 * Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                    Point2d[] goc = { new Point2d(x0, y0), new Point2d(x1, y0), new Point2d(x1, y1), new Point2d(x0, y1) };
                    if (goc.Any(q => !g.Any(p => p.GetDistanceTo(q) <= e))) continue;
                    dung[i] = dung[j] = true;
                    kq.Add(goc.ToList());
                    break;
                }
            }
            return kq;
        }

        /// Tâm ô X: hộp 4 góc lấy trung bình góc; mặt nhiều đỉnh (OXMat) lấy điểm trong mặt.
        static Point2d TamO(List<Point2d> o)
        {
            return o.Count == 4 ? new Point2d(o.Average(q => q.X), o.Average(q => q.Y)) : DiemTrongMat(o);
        }

        /// Dấu X nét khuất vẽ lệch (OXKhuat không nhận): cặp nét xiên nét đứt dài ≥ 1 m cắt nhau (mỗi nét trong 10–90 % chiều dài, góc ≥ 11°), mặt kín nhỏ
        /// nhất ≥ 1 m² chứa giao điểm mà bốn đầu nét cách viền mặt ≤ 0,3 m, mỗi nét ≥ 1/2 đường chéo hộp mặt và hai nét dài lệch ≤ 2 lần = ô X là chính mặt đó.
        /// nk (khối cứng): không có mặt như vậy thì tìm lại sau khi bỏ dải 2 nét nằm vắt ngang dấu X (MatQuaX).
        /// lon (27/12, dấu X trên layer trục hoặc vẽ lệch; nhận thêm tứ giác X của từng mặt trả về): bốn đầu X và mặt phủ nhau ≥ 0,8 (giằng mái, nét chéo của một phần phòng thì không phải; đầu X vượt cột ở góc vẫn nhận);
        /// dải dài hẹp, mặt > 300 m² không xét.
        static List<List<Point2d>> OXMat(List<Point2d[]> s, List<List<Point2d>> mat, double tol, double m, NenKhoi nk = null, List<List<Point2d>> lon = null)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            if (s == null) return kq;
            List<Point2d[]> ds = s.Where(q => q[0].GetDistanceTo(q[1]) >= tol * 500).ToList();
            double e = 0.3 / m;
            for (int i = 0; i < ds.Count; i++)
                for (int j = i + 1; j < ds.Count; j++)
                {
                    Point2d a = ds[i][0], b = ds[i][1], c = ds[j][0], d = ds[j][1];
                    if (Math.Max(a.X, b.X) < Math.Min(c.X, d.X) || Math.Max(c.X, d.X) < Math.Min(a.X, b.X) || Math.Max(a.Y, b.Y) < Math.Min(c.Y, d.Y) || Math.Max(c.Y, d.Y) < Math.Min(a.Y, b.Y)) continue;
                    double Li = a.GetDistanceTo(b), Lj = c.GetDistanceTo(d);
                    if (Math.Max(Li, Lj) > 2 * Math.Min(Li, Lj)) continue;
                    Vector2d u = (b - a) / Li, v = (d - c) / Lj, w = c - a;
                    double cr = u.X * v.Y - u.Y * v.X;
                    if (Math.Abs(cr) < 0.2) continue;
                    double t = (w.X * v.Y - w.Y * v.X) / cr, r = (w.X * u.Y - w.Y * u.X) / cr;
                    if (t < 0.1 * Li || t > 0.9 * Li || r < 0.1 * Lj || r > 0.9 * Lj) continue;
                    List<Point2d> x4 = new List<Point2d> { a, c, b, d };
                    if (lon != null && OXKhongRai(x4, m) && !OXCoGieng(x4, m)) continue;
                    Func<List<Point2d>, bool> khit = g => !x4.Any(q => CachVien(g, q) > e) || lon != null && DtChung(g, x4) >= 0.8 * Math.Max(Math.Abs(DienTichDaGiac(g)), Math.Abs(DienTichDaGiac(x4)));
                    Point2d p = a + u * t;
                    List<Point2d> f = mat.Where(g => Math.Abs(DienTichDaGiac(g)) * m * m >= 1 && TrongDaGiac(g, p)).OrderBy(g => Math.Abs(DienTichDaGiac(g))).FirstOrDefault();
                    if (nk != null && (f == null || !khit(f))) f = MatQuaX(nk, new[] { ds[i], ds[j] }, p);
                    if (f == null || kq.Contains(f) || !khit(f)) continue;
                    double cheo = Math.Sqrt(Math.Pow(f.Max(q => q.X) - f.Min(q => q.X), 2) + Math.Pow(f.Max(q => q.Y) - f.Min(q => q.Y), 2));
                    if (Math.Min(Li, Lj) < 0.5 * cheo || lon != null && Math.Abs(DienTichDaGiac(x4)) < 0.8 * Math.Abs(DienTichDaGiac(f))) continue;
                    kq.Add(f);
                    if (lon != null) lon.Add(x4);
                }
            return kq;
        }

        /// Gom hatch chỉ có một họ nét liền song song (nét đôi như JIS_LC_20 là hai định nghĩa cùng góc, cùng bước), một vòng biên: {góc nét, bước vuông góc} (hệ tọa độ của hatch) -> biên WCS.
        static void GomHatchSong(NenVung n, Hatch h)
        {
            try
            {
                PatternDefinition[] ds = Enumerable.Range(0, h.NumberOfPatternDefinitions).Select(i => h.GetPatternDefinitionAt(i)).ToArray();
                Func<PatternDefinition, double> buoc = d => Math.Abs(d.OffsetX * Math.Sin(d.Angle) - d.OffsetY * Math.Cos(d.Angle));
                if (ds.Length == 0 || ds.Any(d => d.GetDashes().Count > 0 || Math.Abs(Math.Sin(d.Angle - ds[0].Angle)) > 0.001 || Math.Abs(buoc(d) - buoc(ds[0])) > 0.01 * buoc(ds[0]))) return;
                List<List<Point2d>> v = VongHatch(h);
                if (v.Count == 1) n.HatchSong.Add(new KeyValuePair<double[], List<Point2d>>(new[] { ds[0].Angle, buoc(ds[0]) }, v[0]));
            }
            catch (System.Exception) { } // hatch hỏng: bỏ
        }

        /// Hai vòng hatch là một: mọi đỉnh vòng này có ở vòng kia và ngược lại (VongHatch có khi lặp đỉnh đầu ở cuối nên không so số đỉnh).
        static bool TrungBien(List<Point2d> a, List<Point2d> b) { Tolerance e = new Tolerance(1e-6, 1e-3); return a.All(p => b.Any(q => q.IsEqualTo(p, e))) && b.All(p => a.Any(q => q.IsEqualTo(p, e))); }

        /// Ram dốc vẽ bằng HAI hatch nét song song, soi gương qua cạnh chung (27/12, luật ram dốc 28/11): cùng bước, đỉnh V cách 0,1–0,6 m dọc cạnh chung ≥ 6 bước, hai nửa nằm hai bên cạnh đó.
        /// Mỗi nửa còn cạnh khác từ 1 m song song cạnh chung (hai mép ram): mái dốc nhiều phía cũng soi gương qua sống xiên nhưng không có. Hai mép đó phải nằm trên nét tường, lan can (net) hoặc biên của hatch khác (tường tô hatch): vạch sơn chữ V giữa bãi xe thì không. Có tên phòng bất kỳ trên đó là sàn lát chữ V. Trả biên cả ram.
        static List<List<Point2d>> RamHatch(NenVung n, List<Point2d[]> net, double m)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            List<Point2d> ten = n.TenPhong.Concat(n.Sanh).Concat(n.ChuTho.Where(c => LaTenKhoang(c.Value) && !RX.Regex.IsMatch(BoDau(BoVni(c.Value)), @"(?<!\p{L})(ramp?|doc|loi)(?!\p{L})")).Select(c => c.Key)).ToList();
            var ds = n.HatchSong.Where(h => h.Key[1] * m >= 0.03 && h.Key[1] * m <= 0.6 && !ten.Any(p => TrongDaGiac(h.Value, p))).ToList();
            // cạnh a-b có nét trùng (cách ≤ 0,05 m) trên ≥ 80 % chiều dài
            List<KeyValuePair<List<Point2d>, Point2d[]>> bien = n.HatchVong.SelectMany(z => z.Select((p, i) => new KeyValuePair<List<Point2d>, Point2d[]>(z, new[] { p, z[(i + 1) % z.Count] }))).ToList();
            Func<Point2d, Point2d, List<Point2d>, List<Point2d>, bool> trenNet = (a, b, f, g) =>
            {
                List<Point2d[]> gan = DoanQuanh(new List<Point2d> { a, b }, net.Concat(bien.Where(z => !TrungBien(z.Key, f) && !TrungBien(z.Key, g)).Select(z => z.Value)).ToList(), 0.05 / m);
                return Enumerable.Range(0, 20).Count(i => { Point2d p = a + (b - a) * ((i + 0.5) / 20); return gan.Any(s => CachDoan(s, p) <= 0.05 / m); }) >= 16;
            };
            double e = 0.02 / m;
            for (int i = 0; i < ds.Count; i++)
                for (int j = i + 1; j < ds.Count; j++)
                {
                    List<Point2d> f = ds[i].Value, g = ds[j].Value;
                    if (Math.Abs(ds[i].Key[1] - ds[j].Key[1]) > 0.05 * ds[i].Key[1] || f.Min(p => p.X) > g.Max(p => p.X) + e || g.Min(p => p.X) > f.Max(p => p.X) + e || f.Min(p => p.Y) > g.Max(p => p.Y) + e || g.Min(p => p.Y) > f.Max(p => p.Y) + e) continue;
                    for (int k = 0; k < f.Count; k++)
                    {
                        Point2d a = f[k], b = f[(k + 1) % f.Count];
                        double L = a.GetDistanceTo(b), ga = ds[i].Key[0] - (b - a).Angle, gb = ds[j].Key[0] - (b - a).Angle, buoc = ds[i].Key[1] / Math.Abs(Math.Sin(ga)) * m;
                        if (L * m < 0.6 || Math.Abs(Math.Sin(ga + gb)) > 0.02 || Math.Abs(Math.Sin(2 * ga)) < 0.17 || buoc < 0.099 || buoc > 0.601) continue;
                        Vector2d u = (b - a) / L, v = u.GetPerpendicularVector();
                        Func<List<Point2d>, double, double, double> doc = (z, lo, hi) => Enumerable.Range(0, z.Count).Sum(q => // chiều dài cạnh của z song song u, cách đường a-b trong khoảng lo..hi, phần đối diện a-b
                        {
                            Vector2d x = z[q] - a, y = z[(q + 1) % z.Count] - a;
                            double hx = Math.Abs(v.DotProduct(x)), hy = Math.Abs(v.DotProduct(y));
                            return Math.Abs(hx - hy) > e || hx < lo || hx > hi || lo > 0 && !trenNet(z[q], z[(q + 1) % z.Count], f, g) ? 0 : Math.Max(0, Math.Min(L, Math.Max(u.DotProduct(x), u.DotProduct(y))) - Math.Max(0, Math.Min(u.DotProduct(x), u.DotProduct(y))));
                        });
                        double vf = v.DotProduct(DiemTrongMat(f) - a), vg = v.DotProduct(DiemTrongMat(g) - a);
                        if (vf * vg >= 0 || doc(g, 0, e) * m < 5 * buoc || doc(f, 0.3 / m, double.MaxValue) * m < 1 || doc(g, 0.3 / m, double.MaxValue) * m < 1) continue;
                        // một hình cho cả ram: để hai nửa thì nửa đầu đúng 1/2 phòng chỉ bị khoét, nửa sau còn lại thành vùng
                        List<List<Point2d>> hop = BoolVung(f, g, BooleanOperationType.BoolUnite, 0.002 / m, new HashSet<List<Point2d>>());
                        kq.AddRange(hop != null && hop.Count == 1 ? hop : new List<List<Point2d>> { f, g });
                        break;
                    }
                }
            return kq;
        }

        /// Người dùng 28/11 ("ghi nhớ luôn"): RAM DỐC nhận theo HÌNH: ≥ 6 chữ V (hai nét xiên cùng dài 0,3–3 m chung một đỉnh, hai đầu kia tự do)
        /// cùng hướng mũi, đỉnh thẳng hàng theo hướng mũi, cách đều 0,1–0,6 m (">>>>": TESTVUNGBCHAY lửng: block ẩn danh *U126 layer HATCH, 24 chevron
        /// bước 0,2 m). Trả hộp bao [min, max] mỗi dải chevron. k = mét / đơn vị bản vẽ.
        /// shortcut: chỉ đọc chevron vẽ bằng nét (line, polyline, nét liền hay nét khuất, kể cả trong block) và hai hatch soi gương (RamHatch); một hatch mẫu chevron (không nổ) chưa nhận: ghi chữ RAM / DỐC trong vùng.
        static List<Point2d[]> RamDoc(List<Point2d[]> s, double k)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            double tol = 0.005 / k;
            List<Point2d[]> xien = s.Where(q =>
            {
                double L = q[0].GetDistanceTo(q[1]) * k, dx = Math.Abs(q[1].X - q[0].X) * k, dy = Math.Abs(q[1].Y - q[0].Y) * k;
                return L >= 0.3 && L <= 3 && dx >= 0.1 * L && dy >= 0.1 * L;
            }).ToList();
            if (xien.Count < 12) return kq;
            LuoiDoan lu = new LuoiDoan(xien, 0.5 / k);
            // đầu tự do chạm nét xiên CÙNG cỡ = răng cưa (nét xiên khác chạm đầu: tường xiên, TESTVUNGBCHAY nét 67B0 chạm đầu chevron x 78746, vẫn là chevron)
            Func<Point2d, int, int> soCham = (p, i) => lu.Tim(p.X - tol, p.Y - tol, p.X + tol, p.Y + tol).Count(j => j != i && (xien[j][0].GetDistanceTo(p) <= tol || xien[j][1].GetDistanceTo(p) <= tol)
                && Math.Abs(xien[j][0].GetDistanceTo(xien[j][1]) - xien[i][0].GetDistanceTo(xien[i][1])) <= 0.05 * xien[i][0].GetDistanceTo(xien[i][1]));
            // chữ V: (đỉnh, hướng mũi = từ trung điểm hai đầu tự do tới đỉnh, nét 1, nét 2)
            List<Tuple<Point2d, Vector2d, Point2d[], Point2d[]>> v = new List<Tuple<Point2d, Vector2d, Point2d[], Point2d[]>>();
            for (int i = 0; i < xien.Count; i++)
                for (int e = 0; e < 2; e++)
                {
                    Point2d p = xien[i][e], a = xien[i][1 - e];
                    foreach (int j in lu.Tim(p.X - tol, p.Y - tol, p.X + tol, p.Y + tol))
                    {
                        if (j <= i) continue;
                        int f = xien[j][0].GetDistanceTo(p) <= tol ? 0 : xien[j][1].GetDistanceTo(p) <= tol ? 1 : -1;
                        if (f < 0) continue;
                        Point2d b = xien[j][1 - f];
                        double La = p.GetDistanceTo(a), Lb = p.GetDistanceTo(b);
                        if (Math.Abs(La - Lb) > 0.05 * La) continue;
                        Vector2d ua = (a - p) / La, ub = (b - p) / Lb;
                        double goc = Math.Acos(Math.Max(-1, Math.Min(1, ua.DotProduct(ub)))) * 180 / Math.PI;
                        if (goc < 10 || goc > 170 || soCham(a, i) > 0 || soCham(b, j) > 0) continue; // hai đầu kia tự do: không phải đường răng cưa
                        Point2d g = new Point2d((a.X + b.X) / 2, (a.Y + b.Y) / 2);
                        v.Add(Tuple.Create(p, (p - g).GetNormal(), xien[i], xien[j]));
                    }
                }
            bool[] dung = new bool[v.Count];
            for (int i = 0; i < v.Count; i++)
            {
                if (dung[i]) continue;
                // chữ V cùng hướng mũi, cùng cỡ, đỉnh nằm trên đường qua đỉnh này theo hướng mũi (">>>>>" dọc chiều dốc)
                Vector2d h = v[i].Item2, n = h.GetPerpendicularVector();
                double L = v[i].Item3[0].GetDistanceTo(v[i].Item3[1]);
                List<int> cum = Enumerable.Range(0, v.Count).Where(j => !dung[j] && v[j].Item2.DotProduct(h) > 0.999
                    && Math.Abs(v[j].Item3[0].GetDistanceTo(v[j].Item3[1]) - L) <= 0.05 * L && Math.Abs(n.DotProduct(v[j].Item1 - v[i].Item1)) <= 0.05 / k)
                    .OrderBy(j => h.DotProduct(v[j].Item1 - v[i].Item1)).ToList();
                if (cum.Count < 6) continue;
                // đỉnh cách đều 0,1–0,6 m: chuỗi dài nhất có bước lệch ≤ 20 % bước đầu chuỗi
                List<double> td = new List<double>();
                List<int> cum2 = new List<int>();
                foreach (int j in cum) { double t = h.DotProduct(v[j].Item1 - v[i].Item1) * k; if (td.Count == 0 || t - td[td.Count - 1] >= 0.01) { td.Add(t); cum2.Add(j); } } // V trùng
                cum = cum2;
                int tot0 = 0, tot1 = 0, d0 = 0;
                for (int j = 1; j <= td.Count; j++)
                {
                    double b0 = j - d0 >= 2 ? td[d0 + 1] - td[d0] : 0, g = j < td.Count ? td[j] - td[j - 1] : 0;
                    bool deu = j < td.Count && g >= 0.1 && g <= 0.605 && // bước 600 vẽ lệch vài phần mười mm (nhà cho thuê 27/12)
                        (j - d0 == 1 || Math.Abs(g - b0) <= 0.2 * b0);
                    if (deu) continue;
                    if (j - 1 - d0 > tot1 - tot0) { tot0 = d0; tot1 = j - 1; }
                    d0 = j;
                }
                if (tot1 - tot0 + 1 < 6) continue;
                List<int> dai = cum.GetRange(tot0, tot1 - tot0 + 1);
                IEnumerable<Point2d> d = dai.SelectMany(j => v[j].Item3.Concat(v[j].Item4));
                foreach (int j in dai) dung[j] = true; // chỉ dải này: ram của mặt bằng tầng khác xếp cùng hàng thì thẳng hàng với nó (chung cư 27/12)
                // bốn góc theo hướng dải chữ V: nhà vẽ xoay mà lấy hộp thẳng trục thì hộp phình ra, khoét mất một phần phòng cạnh ram
                Point2d g0 = v[i].Item1;
                double u0 = d.Min(p => h.DotProduct(p - g0)), u1 = d.Max(p => h.DotProduct(p - g0)), w0 = d.Min(p => n.DotProduct(p - g0)), w1 = d.Max(p => n.DotProduct(p - g0));
                kq.Add(new[] { g0 + h * u0 + n * w0, g0 + h * u1 + n * w0, g0 + h * u1 + n * w1, g0 + h * u0 + n * w1 });
                if (!dung[i]) i--; // dải vừa lấy không chứa chữ V này: xét lại nó với phần còn lại
            }
            return kq;
        }

        /// Ô X không rải: cỡ giếng thang máy (mọi cạnh ≤ 4 m, ≤ 12 m²) hoặc dải dài hẹp (cạnh dài ≥ 4 lần cạnh ngắn: khe giữa hai khối, Quyết Thắng
        /// khe 41,4 x 5 m giữa 2 xưởng, đáp án bỏ). Còn lại là sảnh / lỗ thông tầng: vùng rải riêng (người dùng 23/11, Karaoke 123 ô 6,3 x 10,2 m).
        /// Ô X > 300 m² (trường học khung 6: ô 19 x 32 m, mẫu không có thiết bị) coi là sân / khoảng trống: không rải.
        /// shortcut: lỗ thông tầng nhỏ cỡ giếng, dài hẹp hay > 300 m² vẫn bị bỏ; cần rải thì bấm điểm trong ô hoặc vẽ polyline PCCC_VUNG.
        static bool OXKhongRai(List<Point2d> o, double m)
        {
            List<double> c = Enumerable.Range(0, o.Count).Select(i => o[i].GetDistanceTo(o[(i + 1) % o.Count]) * m).ToList();
            double dt = Math.Abs(DienTichDaGiac(o)) * m * m;
            return OXCoGieng(o, m) || c.Max() >= 4 * c.Min() || dt > 300;
        }

        static bool OXCoGieng(List<Point2d> o, double m) { return Enumerable.Range(0, o.Count).All(i => o[i].GetDistanceTo(o[(i + 1) % o.Count]) * m <= 4) && Math.Abs(DienTichDaGiac(o)) * m * m <= 12; }

        /// Mặt của ô thông tầng o từ cạnh ô + nét nằm trong ô (mép thang, lan can, tường): mặt lớn nhất (thang hở chiếm góc ô thì khấc theo mép thang).
        /// Không ra mặt nào ≥ 1/2 ô thì trả chính ô.
        static List<Point2d> MatThongTang(List<Point2d> o, IEnumerable<Point2d[]> net, double tol, double ho)
        {
            double e = tol * 5;
            Func<Point2d, bool> trong = p => TrongDaGiac(o, p) || CachVien(o, p) <= e;
            List<Point2d[]> s = new List<Point2d[]>();
            for (int i = 0; i < o.Count; i++) s.Add(new[] { o[i], o[(i + 1) % o.Count] });
            s.AddRange(net.Where(q => trong(q[0]) && trong(q[1])));
            List<Point2d> tot = CacMat(s, tol, ho).Select(v => BoThangHang(v, tol)).OrderByDescending(v => Math.Abs(DienTichDaGiac(v))).FirstOrDefault();
            return tot != null && Math.Abs(DienTichDaGiac(tot)) >= 0.5 * Math.Abs(DienTichDaGiac(o)) ? tot : o;
        }

        /// Cụm phòng: hộp bao cách nhau ≤ cach thì cùng cụm (union-find). Trả chỉ số cụm 0..k-1 của từng phòng.
        static int[] CumPhong(List<List<Point2d>> ds, double cach)
        {
            int n = ds.Count;
            double[][] hb = ds.Select(d => new[] { d.Min(p => p.X), d.Min(p => p.Y), d.Max(p => p.X), d.Max(p => p.Y) }).ToArray();
            int[] cha = Enumerable.Range(0, n).ToArray();
            Func<int, int> goc = null;
            goc = i => cha[i] == i ? i : (cha[i] = goc(cha[i]));
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                    if (hb[i][0] <= hb[j][2] + cach && hb[j][0] <= hb[i][2] + cach && hb[i][1] <= hb[j][3] + cach && hb[j][1] <= hb[i][3] + cach) cha[goc(i)] = goc(j);
            Dictionary<int, int> so = new Dictionary<int, int>();
            int[] kq = new int[n];
            for (int i = 0; i < n; i++)
            {
                int g = goc(i), k;
                if (!so.TryGetValue(g, out k)) { k = so.Count; so[g] = k; }
                kq[i] = k;
            }
            return kq;
        }

        /// Người dùng 25/11: nhiều mặt bằng tầng trong một lần quét. Mỗi tên mặt bằng (TenTang) gán cho cụm phòng có hộp bao gần nó nhất (≤ 15 m);
        /// cụm không có tên hoặc nhận hai tên khác số tầng: NaN.
        static double[] TangCum(List<List<Point2d>> ds, int[] cum, List<KeyValuePair<Point2d, double>> ten, double m)
        {
            int k = cum.Length == 0 ? 0 : cum.Max() + 1;
            double[] kq = Enumerable.Repeat(double.NaN, k).ToArray();
            bool[] loan = new bool[k];
            double[][] hb = Enumerable.Range(0, k).Select(c => new[] { double.MaxValue, double.MaxValue, double.MinValue, double.MinValue }).ToArray();
            for (int i = 0; i < ds.Count; i++)
                foreach (Point2d p in ds[i])
                {
                    double[] h = hb[cum[i]];
                    h[0] = Math.Min(h[0], p.X); h[1] = Math.Min(h[1], p.Y); h[2] = Math.Max(h[2], p.X); h[3] = Math.Max(h[3], p.Y);
                }
            foreach (KeyValuePair<Point2d, double> t in ten)
            {
                int tot = -1;
                double gan = 15 / m;
                for (int c = 0; c < k; c++)
                {
                    double dx = Math.Max(0, Math.Max(hb[c][0] - t.Key.X, t.Key.X - hb[c][2])), dy = Math.Max(0, Math.Max(hb[c][1] - t.Key.Y, t.Key.Y - hb[c][3]));
                    double d = Math.Sqrt(dx * dx + dy * dy);
                    if (d <= gan) { gan = d; tot = c; }
                }
                if (tot < 0) continue;
                if (double.IsNaN(kq[tot])) kq[tot] = t.Value;
                else if (kq[tot] != t.Value) loan[tot] = true;
            }
            for (int c = 0; c < k; c++) if (loan[c]) kq[c] = double.NaN;
            return kq;
        }

        /// Dời t (tầng b = tầng a + t) khớp hai mặt bằng: cặp phòng cùng diện tích (lệch ≤ 1 %, trong 0,05–0,3 m²) và cùng cỡ hộp bao (lệch ≤ 50 mm) cho một
        /// ứng viên dời góc hộp; ứng viên được nhiều phòng nhất là dời của tầng, cần ≥ 3 phòng và ≥ 25 % số phòng của tầng ít phòng hơn.
        /// shortcut: chỉ mặt bằng đặt cùng hướng (chép dời, không xoay, không lật); mặt bằng xoay thì không khớp, không chiếu.
        static bool DoiTang(List<List<Point2d>> ds, List<int> a, List<int> b, double m, out Vector2d t) { int so; return DoiTang(ds, a, b, m, out t, out so); }

        /// soPhong: số phòng khớp khi đạt ngưỡng trên; 0 = chỉ ghép được theo hộp bao (dự phòng 28/11), chưa đủ tin để tự lấy tầng trên (TangTren.cs).
        static bool DoiTang(List<List<Point2d>> ds, List<int> a, List<int> b, double m, out Vector2d t, out int soPhong)
        {
            t = new Vector2d();
            soPhong = 0;
            double sai = 0.05 / m;
            Func<List<Point2d>, double[]> hop = f => new[] { f.Min(p => p.X), f.Min(p => p.Y), f.Max(p => p.X), f.Max(p => p.Y), Math.Abs(DienTichDaGiac(f)) * m * m };
            List<double[]> ha = a.Select(i => hop(ds[i])).ToList(), hb = b.Select(i => hop(ds[i])).ToList();
            List<Tuple<Vector2d, int>> ung = new List<Tuple<Vector2d, int>>();
            for (int i = 0; i < ha.Count; i++)
                for (int j = 0; j < hb.Count; j++)
                {
                    double[] p = ha[i], q = hb[j];
                    if (Math.Abs(p[4] - q[4]) > Math.Min(0.3, Math.Max(0.05, 0.01 * p[4]))) continue;
                    if (Math.Abs((p[2] - p[0]) - (q[2] - q[0])) > sai || Math.Abs((p[3] - p[1]) - (q[3] - q[1])) > sai) continue;
                    ung.Add(Tuple.Create(new Vector2d(q[0] - p[0], q[1] - p[1]), i));
                }
            int tot = 0;
            foreach (Tuple<Vector2d, int> u in ung)
            {
                List<Tuple<Vector2d, int>> cung = ung.Where(v => (v.Item1 - u.Item1).Length <= 2 * sai).ToList();
                int so = cung.Select(v => v.Item2).Distinct().Count();
                if (so <= tot) continue;
                tot = so;
                // trung vị, không lấy trung bình: một cặp phòng lệch 50 mm kéo dời cả tầng 5 mm (Karaoke 123 28/11: hành lang tầng 1 hở dải 5 mm, rải 3 mảnh)
                t = new Vector2d(cung.Select(v => v.Item1.X).OrderBy(x => x).ElementAt(cung.Count / 2), cung.Select(v => v.Item1.Y).OrderBy(y => y).ElementAt(cung.Count / 2));
            }
            if (tot >= 3 && tot >= 0.25 * Math.Min(a.Count, b.Count)) { soPhong = tot; return true; }
            // Người dùng 28/11 (TESTVUNGBCHAY tầng 1 + lửng: hai mặt bằng khác bố trí, chỉ P.M02 trùng cỡ): dời theo cặp phòng khớp (dù chỉ 1–2 cặp) mà đưa
            // hộp bao tầng này phủ ≥ 80 % hộp bao tầng kia mỗi chiều (cùng khung nhà); không cặp nào thì hai hộp cùng cỡ (lệch ≤ 0,5 m): dời theo tâm hộp.
            if (a.Count == 0 || b.Count == 0) return false;
            double[] A = { ha.Min(p => p[0]), ha.Min(p => p[1]), ha.Max(p => p[2]), ha.Max(p => p[3]) }, B = { hb.Min(p => p[0]), hb.Min(p => p[1]), hb.Max(p => p[2]), hb.Max(p => p[3]) };
            Func<Vector2d, bool> phu = d =>
                Math.Min(A[2] + d.X, B[2]) - Math.Max(A[0] + d.X, B[0]) >= 0.8 * Math.Min(A[2] - A[0], B[2] - B[0])
                && Math.Min(A[3] + d.Y, B[3]) - Math.Max(A[1] + d.Y, B[1]) >= 0.8 * Math.Min(A[3] - A[1], B[3] - B[1]);
            int tot1 = 0;
            foreach (Tuple<Vector2d, int> u in ung)
            {
                if (!phu(u.Item1)) continue;
                List<Tuple<Vector2d, int>> cung = ung.Where(v => (v.Item1 - u.Item1).Length <= 2 * sai).ToList();
                int so = cung.Select(v => v.Item2).Distinct().Count();
                if (so <= tot1) continue;
                tot1 = so;
                t = new Vector2d(cung.Select(v => v.Item1.X).OrderBy(x => x).ElementAt(cung.Count / 2), cung.Select(v => v.Item1.Y).OrderBy(y => y).ElementAt(cung.Count / 2)); // trung vị như nhánh chính (review 28/11)
            }
            if (tot1 > 0) return true;
            if (Math.Abs((A[2] - A[0]) - (B[2] - B[0])) > 10 * sai || Math.Abs((A[3] - A[1]) - (B[3] - B[1])) > 10 * sai) return false;
            t = new Vector2d((B[0] + B[2] - A[0] - A[2]) / 2, (B[1] + B[3] - A[1] - A[3]) / 2);
            return true;
        }

        /// 30/11 (nhà phố: hai tầng khác bố trí, không cặp phòng trùng m²): ghép tầng theo KHUNG nhà, DỰ PHÒNG khi DoiTang không ghép được (và để kiểm chéo).
        /// Mỗi phương (x, y) lấy theo thứ tự: bóng trục có tên (them.TrucNhan, gán cho tầng có hộp phòng gần nhất ≤ 15 m: bóng trục đứng ngoài ranh đất, xa phòng tới 9 m) cùng tên ở hai tầng (≥ 2 trục,
        /// ≥ 80 % lệch trung vị ≤ 50 mm) -> dãy nhịp trục (≥ 2 nhịp liền khớp ≤ 20 mm) -> tâm cột (≥ 4 cột, ≥ 60 % cột tầng ít hơn trùng ≤ 50 mm)
        /// -> đoạn tường ≥ 2 m (cặp cùng dài ±5 %, đỉnh phiếu theo chiều dài ≥ 30 %). Sau dời hộp tầng phải phủ ≥ 80 % hộp tầng kia mỗi chiều.
        /// khac: phòng các tầng khác cùng lượt quét. Vòng có chữ trong hộp phòng hay cách hộp chưa tới 1 m (số phòng, thẻ cửa) chỉ dùng khi bóng ở xa hơn không đủ 2 tên.
        /// Như DoiTang: t = dời tầng a sang tầng b, chỉ tịnh tiến. cach: nguồn mỗi phương để in (vd "truc(8x3)").
        static bool DoiTangKhung(List<List<Point2d>> ds, List<int> a, List<int> b, NhanThem them, double m, out Vector2d t, out string cach, IEnumerable<List<int>> khac = null)
        {
            t = new Vector2d();
            cach = "khong_truc_cot";
            if (a.Count == 0 || b.Count == 0) return false;
            Func<List<int>, double[]> hopT = l => new[] { l.Min(i => ds[i].Min(p => p.X)), l.Min(i => ds[i].Min(p => p.Y)), l.Max(i => ds[i].Max(p => p.X)), l.Max(i => ds[i].Max(p => p.Y)) };
            double[] A = hopT(a), B = hopT(b);
            Func<double[], Point2d, double, bool> trongHop = (h, p, n) => p.X >= h[0] - n && p.X <= h[2] + n && p.Y >= h[1] - n && p.Y <= h[3] + n;
            Func<double[], Point2d, double> cachHop = (h, p) => new Vector2d(Math.Max(0, Math.Max(h[0] - p.X, p.X - h[2])), Math.Max(0, Math.Max(h[1] - p.Y, p.Y - h[3]))).Length;
            double sai = 0.05 / m, gan = 0.5 / m;
            Func<List<double>, double> trungVi = v => v.OrderBy(x => x).ElementAt(v.Count / 2);
            // 1. bóng trục có tên của từng tầng; f = 0: trục đứng (bóng cùng hàng) -> x, f = 1: trục ngang (bóng cùng cột) -> y
            List<KeyValuePair<Point2d, string>> ta = new List<KeyValuePair<Point2d, string>>(), tb = new List<KeyValuePair<Point2d, string>>();
            double[][] hopKhac = (khac ?? new List<int>[0]).Where(l => l.Count > 0).Select(hopT).ToArray(); // bóng gần tầng khác hơn là trục của tầng đó
            foreach (KeyValuePair<Point2d, string> k in them.TrucNhan.OrderBy(q => Math.Min(cachHop(A, q.Key), cachHop(B, q.Key)))) // trùng tên: bóng gần mặt bằng nhất, không lấy của mặt bằng bên cạnh
            {
                double da = cachHop(A, k.Key), db = cachHop(B, k.Key);
                if (Math.Min(da, db) <= TEN_XA_M / m && !hopKhac.Any(h => cachHop(h, k.Key) < Math.Min(da, db))) (da <= db ? ta : tb).Add(k);
            }
            Func<List<KeyValuePair<Point2d, string>>, int, Dictionary<string, double>> trucCua = (l, f) =>
            {
                Dictionary<string, double> kq = new Dictionary<string, double>();
                foreach (KeyValuePair<Point2d, string> k in l)
                {
                    int hang = l.Count(q => Math.Abs(q.Key.Y - k.Key.Y) <= gan), cot = l.Count(q => Math.Abs(q.Key.X - k.Key.X) <= gan);
                    if ((f == 0 ? hang : cot) < 2 || (f == 0 ? hang <= cot : cot <= hang)) continue; // bóng ở góc (cả hàng lẫn cột): lấy nhóm đông hơn
                    if (!kq.ContainsKey(k.Value)) kq[k.Value] = f == 0 ? k.Key.X : k.Key.Y;
                }
                return kq;
            };
            Func<List<KeyValuePair<Point2d, string>>, double[], int, Dictionary<string, double>> trucTang = (l, h, f) =>
            {
                ILookup<bool, KeyValuePair<Point2d, string>> ngoai = l.ToLookup(k => cachHop(h, k.Key) > 1 / m);
                Dictionary<string, double> kq = trucCua(ngoai[true].ToList(), f);
                return kq.Count >= 2 ? kq : trucCua(ngoai[true].Concat(ngoai[false]).ToList(), f);
            };
            double?[] d = new double?[2];
            string[] nguon = new string[2];
            for (int f = 0; f < 2; f++)
            {
                Dictionary<string, double> xa = trucTang(ta, A, f), xb = trucTang(tb, B, f);
                List<double> lech = xa.Keys.Where(xb.ContainsKey).Select(k => xb[k] - xa[k]).ToList();
                if (lech.Count >= 2)
                {
                    double tv = trungVi(lech);
                    if (lech.Count(v => Math.Abs(v - tv) <= sai) >= 0.8 * lech.Count) { d[f] = tv; nguon[f] = "truc" + lech.Count; continue; }
                }
                // khớp dãy nhịp (trục đánh tên khác nhau ở hai tầng)
                List<double> sa = xa.Values.Distinct().OrderBy(v => v).ToList(), sb = xb.Values.Distinct().OrderBy(v => v).ToList();
                int dai = 0; double? dn = null; bool hai = false;
                for (int i = 0; i + 1 < sa.Count; i++)
                    for (int j = 0; j + 1 < sb.Count; j++)
                    {
                        int k = 0;
                        while (i + k + 1 < sa.Count && j + k + 1 < sb.Count && Math.Abs((sa[i + k + 1] - sa[i + k]) - (sb[j + k + 1] - sb[j + k])) <= 0.02 / m) k++;
                        if (k < 2 || k < dai) continue;
                        double v = trungVi(Enumerable.Range(0, k + 1).Select(q => sb[j + q] - sa[i + q]).ToList());
                        if (k == dai && dn.HasValue && Math.Abs(v - dn.Value) > sai) hai = true; // hai cách khớp cùng dài: không chắc
                        else if (k > dai) { hai = false; dai = k; dn = v; }
                    }
                if (dn.HasValue && !hai) { d[f] = dn; nguon[f] = "nhip" + dai; }
            }
            // 2. phương còn thiếu: tâm cột (bỏ phiếu ô 25 mm, phương đã biết phải khớp ≤ 50 mm)
            if (!d[0].HasValue || !d[1].HasValue)
            {
                List<Point2d> ca = them.Cot.Where(p => trongHop(A, p, gan)).ToList(), cb = them.Cot.Where(p => trongHop(B, p, gan)).ToList();
                int it = Math.Min(ca.Count, cb.Count);
                if (it >= 4)
                {
                    double o = 0.025 / m;
                    Dictionary<long, List<Tuple<int, Vector2d>>> phieu = new Dictionary<long, List<Tuple<int, Vector2d>>>();
                    for (int i = 0; i < ca.Count; i++)
                        foreach (Point2d q in cb)
                        {
                            Vector2d v = q - ca[i];
                            if ((d[0].HasValue && Math.Abs(v.X - d[0].Value) > sai) || (d[1].HasValue && Math.Abs(v.Y - d[1].Value) > sai)) continue;
                            long key = (long)Math.Round(v.X / o) * 1000003L + (long)Math.Round(v.Y / o);
                            List<Tuple<int, Vector2d>> l;
                            if (!phieu.TryGetValue(key, out l)) phieu[key] = l = new List<Tuple<int, Vector2d>>();
                            l.Add(Tuple.Create(i, v));
                        }
                    int tot = 0; List<Vector2d> vt = null;
                    foreach (List<Tuple<int, Vector2d>> l in phieu.Values)
                    {
                        if (l.Select(x => x.Item1).Distinct().Count() * 2 <= tot) continue; // không thể hơn (ô kề cộng lại cũng chỉ thêm phần lân cận)
                        Vector2d u = l[0].Item2;
                        long ix = (long)Math.Round(u.X / o), iy = (long)Math.Round(u.Y / o);
                        List<Tuple<int, Vector2d>> cung = new List<Tuple<int, Vector2d>>();
                        for (long kx = ix - 2; kx <= ix + 2; kx++)
                            for (long ky = iy - 2; ky <= iy + 2; ky++)
                            {
                                List<Tuple<int, Vector2d>> lk;
                                if (phieu.TryGetValue(kx * 1000003L + ky, out lk)) cung.AddRange(lk.Where(x => Math.Abs(x.Item2.X - u.X) <= sai && Math.Abs(x.Item2.Y - u.Y) <= sai));
                            }
                        int so = cung.Select(x => x.Item1).Distinct().Count();
                        if (so > tot) { tot = so; vt = cung.Select(x => x.Item2).ToList(); }
                    }
                    if (vt != null && tot >= 4 && tot >= 0.6 * it)
                        for (int f = 0; f < 2; f++)
                            if (!d[f].HasValue) { d[f] = trungVi(vt.Select(v => f == 0 ? v.X : v.Y).ToList()); nguon[f] = "cot" + tot + "/" + it; }
                }
            }
            // 3. còn thiếu: đoạn tường ≥ 2 m, cặp nét cùng phương cùng dài (±5 %), phiếu ô 25 mm theo chiều dài
            for (int f = 0; f < 2; f++)
            {
                if (d[f].HasValue) continue;
                // f = 0 (x): nét đứng; f = 1 (y): nét ngang
                Func<Point2d[], bool> dung = s => f == 0 ? Math.Abs(s[0].X - s[1].X) <= sai * 0.2 : Math.Abs(s[0].Y - s[1].Y) <= sai * 0.2;
                Func<double[], List<Point2d[]>> loc = h => them.Doan.Where(s => s[0].GetDistanceTo(s[1]) >= 2 / m && dung(s) && trongHop(h, s[0], gan) && trongHop(h, s[1], gan)).ToList();
                List<Point2d[]> na = loc(A), nb = loc(B);
                double tong = Math.Min(na.Sum(s => s[0].GetDistanceTo(s[1])), nb.Sum(s => s[0].GetDistanceTo(s[1])));
                if (tong <= 0) continue;
                double o = 0.025 / m;
                Dictionary<long, double> phieu = new Dictionary<long, double>();
                Dictionary<long, List<double>> giaTri = new Dictionary<long, List<double>>();
                foreach (Point2d[] s in na)
                    foreach (Point2d[] q in nb)
                    {
                        double ls = s[0].GetDistanceTo(s[1]), lq = q[0].GetDistanceTo(q[1]);
                        if (Math.Abs(ls - lq) > 0.05 * Math.Max(ls, lq)) continue;
                        double v = f == 0 ? q[0].X - s[0].X : q[0].Y - s[0].Y;
                        if (d[1 - f].HasValue) // phương kia đã biết: đoạn phải chồng lên nhau sau dời
                        {
                            double a0 = f == 0 ? Math.Min(s[0].Y, s[1].Y) : Math.Min(s[0].X, s[1].X), b0 = f == 0 ? Math.Min(q[0].Y, q[1].Y) : Math.Min(q[0].X, q[1].X);
                            if (Math.Abs(b0 - a0 - d[1 - f].Value) > 0.05 * ls) continue;
                        }
                        long key = (long)Math.Round(v / o);
                        double w;
                        phieu.TryGetValue(key, out w);
                        phieu[key] = w + Math.Min(ls, lq);
                        List<double> gv;
                        if (!giaTri.TryGetValue(key, out gv)) giaTri[key] = gv = new List<double>();
                        gv.Add(v);
                    }
                if (phieu.Count == 0) continue;
                long kt = phieu.Keys.OrderByDescending(k => phieu[k] + (phieu.ContainsKey(k - 1) ? phieu[k - 1] : 0) + (phieu.ContainsKey(k + 1) ? phieu[k + 1] : 0)).First();
                double dinh = phieu[kt] + (phieu.ContainsKey(kt - 1) ? phieu[kt - 1] : 0) + (phieu.ContainsKey(kt + 1) ? phieu[kt + 1] : 0);
                if (dinh < 0.3 * tong) continue;
                d[f] = trungVi(new[] { kt - 1, kt, kt + 1 }.Where(giaTri.ContainsKey).SelectMany(k => giaTri[k]).ToList());
                nguon[f] = "tuong";
            }
            if (!d[0].HasValue || !d[1].HasValue) return false;
            Vector2d dd = new Vector2d(d[0].Value, d[1].Value);
            bool phu = Math.Min(A[2] + dd.X, B[2]) - Math.Max(A[0] + dd.X, B[0]) >= 0.8 * Math.Min(A[2] - A[0], B[2] - B[0])
                && Math.Min(A[3] + dd.Y, B[3]) - Math.Max(A[1] + dd.Y, B[1]) >= 0.8 * Math.Min(A[3] - A[1], B[3] - B[1]);
            if (!phu) { cach = "khong_phu"; return false; }
            t = dd;
            Func<string, string, string> ten = (s, l) => s.StartsWith(l) ? s.Substring(l.Length) : null;
            cach = nguon[0].StartsWith("truc") && nguon[1].StartsWith("truc") ? "truc(" + ten(nguon[0], "truc") + "x" + ten(nguon[1], "truc") + ")" : "x=" + nguon[0] + ",y=" + nguon[1];
            return true;
        }

        /// Phép Boolean hai đa giác bằng Region của AutoCAD: các mặt kết quả, ngược chiều kim đồng hồ. Mặt có lỗ: nối lỗ ra viền bằng khe (thêm vào lo:
        /// không làm gọn được, LamGon bỏ khe). Không còn gì: rỗng; modeler lỗi: null.
        static List<List<Point2d>> BoolVung(List<Point2d> a, List<Point2d> b, BooleanOperationType op, double tol, HashSet<List<Point2d>> lo)
        {
            DBObjectCollection ca = null, cb = null;
            try
            {
                using (Polyline pa = new Polyline())
                using (Polyline pb = new Polyline())
                {
                    for (int i = 0; i < a.Count; i++) pa.AddVertexAt(i, a[i], 0, 0, 0);
                    pa.Closed = true;
                    for (int i = 0; i < b.Count; i++) pb.AddVertexAt(i, b[i], 0, 0, 0);
                    pb.Closed = true;
                    using (DBObjectCollection da = new DBObjectCollection { pa }) ca = Region.CreateFromCurves(da);
                    using (DBObjectCollection db = new DBObjectCollection { pb }) cb = Region.CreateFromCurves(db);
                }
                Region ra = (Region)ca[0];
                ra.BooleanOperation(op, (Region)cb[0]);
                List<List<Point2d>> kq = new List<List<Point2d>>();
                if (!ra.IsNull && ra.Area > 0) MatRegion(ra, tol, kq, lo);
                return kq;
            }
            catch (System.Exception) { return null; }
            finally
            {
                foreach (DBObjectCollection dc in new[] { ca, cb })
                    if (dc != null) { foreach (DBObject o in dc) o.Dispose(); dc.Dispose(); }
            }
        }

        /// Các mặt của Region (nổ ra Region con khi nhiều mặt, ra cạnh khi một mặt): nối cạnh thành vòng, vòng lớn nhất là viền, vòng khác là lỗ.
        static void MatRegion(Region r, double tol, List<List<Point2d>> kq, HashSet<List<Point2d>> lo)
        {
            using (DBObjectCollection con = new DBObjectCollection()) try
            {
                r.Explode(con);
                List<Point2d[]> s = new List<Point2d[]>();
                foreach (DBObject o in con)
                {
                    if (o is Region) { MatRegion((Region)o, tol, kq, lo); continue; }
                    Curve c = o as Curve;
                    if (c == null) continue;
                    Point2d tr = new Point2d(c.StartPoint.X, c.StartPoint.Y);
                    int so = c is Line ? 1 : 8; // cạnh cong chia 8 đoạn
                    for (int k = 1; k <= so; k++)
                    {
                        Point3d q3 = k == so ? c.EndPoint : c.GetPointAtParameter(c.StartParam + (c.EndParam - c.StartParam) * k / so);
                        Point2d q = new Point2d(q3.X, q3.Y);
                        s.Add(new[] { tr, q });
                        tr = q;
                    }
                }
                List<List<Point2d>> vong = new List<List<Point2d>>();
                while (s.Count > 0)
                {
                    List<Point2d> v = new List<Point2d> { s[0][0], s[0][1] };
                    s.RemoveAt(0);
                    while (v.Count < 3 || v[0].GetDistanceTo(v[v.Count - 1]) > tol)
                    {
                        Point2d cuoi = v[v.Count - 1];
                        int j = s.FindIndex(q => q[0].GetDistanceTo(cuoi) <= tol || q[1].GetDistanceTo(cuoi) <= tol);
                        if (j < 0) return; // vòng không khép: bỏ mặt này
                        v.Add(s[j][0].GetDistanceTo(cuoi) <= tol ? s[j][1] : s[j][0]);
                        s.RemoveAt(j);
                    }
                    v.RemoveAt(v.Count - 1);
                    if (v.Count >= 3) vong.Add(v);
                }
                if (vong.Count == 0) return;
                vong = vong.OrderByDescending(v => Math.Abs(DienTichDaGiac(v))).ToList();
                List<Point2d> ngoai = vong[0];
                if (DienTichDaGiac(ngoai) < 0) ngoai.Reverse();
                ngoai = BoThangHang(ngoai, tol);
                for (int k = 1; k < vong.Count; k++)
                {
                    List<Point2d> h = BoThangHang(vong[k], tol);
                    if (DienTichDaGiac(h) > 0) h.Reverse();
                    int bi = 0, bj = 0;
                    double d = double.MaxValue;
                    for (int i = 0; i < ngoai.Count; i++)
                        for (int j = 0; j < h.Count; j++)
                            if (ngoai[i].GetDistanceTo(h[j]) < d) { d = ngoai[i].GetDistanceTo(h[j]); bi = i; bj = j; }
                    List<Point2d> moi = new List<Point2d>();
                    for (int i = 0; i <= bi; i++) moi.Add(ngoai[i]);
                    for (int j = 0; j <= h.Count; j++) moi.Add(h[(bj + j) % h.Count]);
                    for (int i = bi; i < ngoai.Count; i++) moi.Add(ngoai[i]);
                    ngoai = moi;
                }
                kq.Add(ngoai);
                if (vong.Count > 1) lo.Add(ngoai);
            }
            finally { foreach (DBObject o in con) o.Dispose(); }
        }

        /// Người dùng 25/11 (Karaoke 123, quét tầng 1 + tầng 2 một lần): tầng trên có ô X thông tầng, tầng NGAY DƯỚI (tầng trên gần nhất khớp được) không có
        /// dấu X ở đó = sàn đáy sảnh thông tầng. Phần phòng tầng dưới nằm dưới vùng ô X tầng trên được TÁCH khỏi phòng; phần còn lại là vùng riêng (trần tầng
        /// đó). Người dùng 28/11: đầu báo của cột lỗ chỉ lắp ở tầng cao nhất có X; NGƯỜI DÙNG CHỐT 30/11 (`cua_thang_khu.md`;
        /// THAY 25/11): vì vậy phần dưới ô X KHÔNG thành vùng (25/11 vẽ thành vùng
        /// riêng "lắp ở đỉnh sảnh"). Mảnh còn lại chứa tâm hộp thang bộ mà thang chiếm ≥ 1/3 mảnh = vế thang cạnh sảnh (tầng trên là lỗ thang): bỏ.
        /// Tầng nhận theo tên mặt bằng (TangCum), dời giữa hai tầng theo phòng khớp (DoiTang). xVung: ô X là vùng riêng (PhanTangX) và ô X vừa bỏ ở tầng cao nhất; xMoi: mọi ô X.
        /// Phòng có tên nằm trọn dưới dấu X mà dấu X trùm thêm mặt khác (sân, sảnh): phòng có mái riêng, giữ vùng (P.KT Hoàng Gia tầng 4, 23/12). mat: mọi mặt kín.
        /// shortcut: cần tên mặt bằng có số tầng và mặt bằng chép dời cùng hướng; không có thì vẽ polyline PCCC_VUNG theo ô X tầng trên rồi chọn lại.
        /// doiTang: dời giữa hai tầng PhanTangX đã tính trên phòng chưa khoét (khoá "tầng dưới/tầng trên"); không có thì tính lại bằng DoiTang.
        static List<List<Point2d>> ChieuThongTang(List<List<Point2d>> vung, List<List<Point2d>> mat, NhanThem them, List<List<Point2d>> xVung, List<List<Point2d>> xMoi, double m, HashSet<List<Point2d>> lo, List<string> ghi,
            Dictionary<string, Vector2d> doiTang = null)
        {
            if (xVung.Count == 0 || vung.Count == 0 || them.TenTang.Select(t => t.Value).Distinct().Count() < 2) return vung;
            // Review lần 2 (30/11): cụm tính cả ô X. Bỏ ô X (mai_ram) làm mảnh sàn sát ô tách cụm, không có tên tầng (NaN), không được chiếu: báo cháy
            // giữ dải 6,66 m² TESTVUNGBCHAY tầng 1 trục 7–8 dưới ô X lửng, sprinkler (ô X là vùng, nối dải vào cụm) thì bỏ.
            List<List<Point2d>> vx = vung.Concat(xMoi).ToList();
            int[] cumX = CumPhong(vx, 2 / m);
            double[] tang = TangCum(vx, cumX, them.TenTang, m);
            int[] cum = cumX.Take(vung.Count).ToArray();
            double tol = 0.002 / m;
            List<List<Point2d>> kq = new List<List<Point2d>>(vung);
            for (int b = 0; b < tang.Length; b++)
            {
                if (double.IsNaN(tang[b])) continue;
                List<int> ib = Enumerable.Range(0, vung.Count).Where(i => cum[i] == b).ToList();
                foreach (int a in Enumerable.Range(0, tang.Length).Where(c => !double.IsNaN(tang[c]) && tang[c] > tang[b]).OrderBy(c => tang[c]).ToList())
                {
                    List<int> ia = Enumerable.Range(0, vung.Count).Where(i => cum[i] == a).ToList();
                    Vector2d t;
                    // review lần 2: dời tính lại trên vùng đã khoét lệch theo hệ (báo cháy +617, sprinkler +667 mm): dùng dời của PhanTangX khi có
                    if (doiTang == null || !doiTang.TryGetValue(tang[b].ToString(CultureInfo.InvariantCulture) + "/" + tang[a].ToString(CultureInfo.InvariantCulture), out t))
                        if (ia.Count == 0 || ib.Count == 0 || !DoiTang(vung, ia, ib, m, out t)) continue;
                    if (ib.Count == 0 || ia.Count == 0 && !xVung.Any(o => cumX[vung.Count + xMoi.IndexOf(o)] == a)) continue;
                    // tầng trên chỉ còn ô X đã bỏ (tum, 23/12): vẫn chiếu xuống, hộp rỗng thì nhận ô theo cụm
                    double[] hopA = ia.Count == 0 ? new[] { 1.0, 1.0, -1.0, -1.0 } : new[] { ia.Min(i => vung[i].Min(p => p.X)), ia.Min(i => vung[i].Min(p => p.Y)), ia.Max(i => vung[i].Max(p => p.X)), ia.Max(i => vung[i].Max(p => p.Y)) };
                    HashSet<List<Point2d>> cuaB = new HashSet<List<Point2d>>(ib.Select(i => vung[i]));
                    foreach (List<Point2d> o in xVung)
                    {
                        Point2d tam = TamO(o);
                        // ô không còn vùng có thể nằm ngoài hộp các vùng còn lại của tầng a: nhận theo cụm
                        if ((tam.X < hopA[0] || tam.X > hopA[2] || tam.Y < hopA[1] || tam.Y > hopA[3]) && cumX[vung.Count + xMoi.IndexOf(o)] != a) continue;
                        // Vùng ô X ở tầng trên (mặt dựng bám mép thang của MatThongTang); không còn trong danh sách thì lấy khung dấu X.
                        List<Point2d> u = ia.Select(i => vung[i]).Where(f => TrongDaGiac(f, tam)).OrderBy(f => Math.Abs(DienTichDaGiac(f))).FirstOrDefault() ?? o;
                        List<Point2d> p = u.Select(q => q + t).ToList();
                        if (DienTichDaGiac(p) < 0) p.Reverse();
                        Point2d cp = DiemTrongMat(p);
                        if (xMoi.Any(q => TrongDaGiac(q, cp))) continue; // tầng dưới cũng có dấu X (giữa sảnh nhiều tầng) hoặc giếng
                        foreach (List<Point2d> r in kq.Where(f => cuaB.Contains(f)).ToList())
                        {
                            List<List<Point2d>> con = TruVung(r, p, tol, lo); // 28/12: Region trừ hai mép gần trùng trả rỗng, mất cả sảnh thang máy tầng trệt chung cư
                            if (con == null) continue;
                            // Người dùng 28/11 (TESTVUNGBCHAY: tường tầng 1 lệch tường lửng 0,1 m): mảnh còn lại kéo theo dải 0,1 x 3,5 m dưới mép ô, PhongThat bỏ cả
                            // mảnh. Khi đó (mảnh ≥ 1 m² bị bỏ) trừ thêm dải ≤ 0,2 m giữa mép vùng ô tầng trên và mép phòng tầng dưới song song phía ngoài (DaiKhe).
                            // mảnh có gai mỏng (hộp lệch mặt tường) mới bỏ gai (BoGai), mảnh sạch giữ nguyên đỉnh
                            Func<List<List<Point2d>>, List<List<Point2d>>> sach = l => l.SelectMany(g => { List<List<Point2d>> k = PhongThat(new List<List<Point2d>> { g }, m);
                                if (k.Count > 0) return k; List<Point2d> bg = BoGai(g, tol); return bg.Count >= 3 ? PhongThat(new List<List<Point2d>> { bg }, m) : k; }).ToList();
                            if (sach(con).Count < con.Count(g => Math.Abs(DienTichDaGiac(g)) * m * m >= 1)) con = TruDai(con, DaiKhe(p, r, 0.2 / m, tol), tol, lo);
                            // Không làm gọn lại mảnh (người dùng 25/11 "hành lang phải bao kẹp sát tường"): r, p đã gọn; LamGon mảnh gộp bậc 0,2 m mặt tường
                            // thang vào cạnh cắt sảnh (cạnh ngoài dài hơn), hành lang lấn 0,2 m vào tường thang suốt 1,7 m.
                            // phần dưới lỗ = phòng trừ phần còn lại (Region giao hai đa giác trùng mép đúng khít hay ra rỗng: Karaoke 123 khi dời tầng lấy trung vị)
                            double aG = (Math.Abs(DienTichDaGiac(r)) - con.Sum(f => Math.Abs(DienTichDaGiac(f)))) * m * m;
                            double aTruoc = con.Sum(f => Math.Abs(DienTichDaGiac(f)));
                            // mảnh chữ L nhỏ ngoài lỗ (sảnh thang máy 2,3 x 1,6 m + khúc 0,8 m, chung cư 27/12): diện tích / cạnh dài hộp bao < 1,5 mà vẫn đứng được
                            // (lọt ô vuông 1,5 m) thì là phòng, không phải vòng thừa quanh ô
                            con = sach(con).Concat(con.Where(g => Math.Abs(DienTichDaGiac(g)) * m * m >= 3 && PhongThat(new List<List<Point2d>> { g }, m).Count == 0
                                && PhongThat(new List<List<Point2d>> { BoGai(g, tol) }.Where(f => f.Count >= 3).ToList(), m).Count == 0 && LotOVuong(g, new List<List<Point2d>>(), 1.5 / m))).ToList();
                            double aVun = (aTruoc - con.Sum(f => Math.Abs(DienTichDaGiac(f)))) * m * m; // mảnh vụn PhongThat bỏ (review lần 2: dòng báo thiếu phần này)
                            if (aG < 1) continue; // phòng nằm ngoài vùng sảnh; nằm hẳn trong (28/11): con rỗng, bỏ cả phòng
                            if (con.Count == 0 && CoTenPhong(r, them) && mat.Any(f => TrumThem(p, f, r, m)))
                            {
                                ghi.Add("tang " + tang[b].ToString(CultureInfo.InvariantCulture) + " duoi " + tang[a].ToString(CultureInfo.InvariantCulture)
                                    + " mai_rieng=" + Math.Round(Math.Abs(DienTichDaGiac(r)) * m * m, 2).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(r)));
                                continue;
                            }
                            them.DuoiLo.Add(p); them.DuoiO.Add(o);
                            // Mảnh còn lại là vế thang cạnh sảnh: chứa hộp thang bộ chiếm ≥ 1/3 mảnh, hoặc mảnh ≤ 15 m² mà < 1/2 diện tích có phòng tầng trên phủ
                            // (nằm dưới lỗ thang tầng trên; Karaoke 123 tầng 1: thang nét rời không nhận được, mảnh 10,57 m² dưới lỗ thang tầng 2).
                            Func<List<Point2d>, bool> duoiLo = f =>
                            {
                                double af = Math.Abs(DienTichDaGiac(f)), phu = 0;
                                if (ia.Count == 0 || af * m * m > 15) return false; // tầng trên không có phòng nào để so: giữ
                                double x0 = f.Min(q => q.X), y0 = f.Min(q => q.Y), x1 = f.Max(q => q.X), y1 = f.Max(q => q.Y);
                                foreach (int i in ia)
                                {
                                    List<Point2d> uk = vung[i].Select(q => q + t).ToList();
                                    if (uk.Max(q => q.X) < x0 || uk.Min(q => q.X) > x1 || uk.Max(q => q.Y) < y0 || uk.Min(q => q.Y) > y1) continue;
                                    phu += DtChung(f, uk);
                                }
                                return phu < 0.5 * af;
                            };
                            List<List<Point2d>> veThang = con.Where(f => them.ThangBo.Any(h =>
                                TrongDaGiac(f, new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2))
                                && (h[1].X - h[0].X) * (h[1].Y - h[0].Y) >= Math.Abs(DienTichDaGiac(f)) / 3) || duoiLo(f)).ToList();
                            con = con.Where(f => !veThang.Contains(f)).ToList();
                            int vt = kq.IndexOf(r);
                            kq.RemoveAt(vt);
                            kq.InsertRange(vt, con);
                            cuaB.Remove(r);
                            foreach (List<Point2d> f in con) cuaB.Add(f);
                            ghi.Add("tang " + tang[b].ToString(CultureInfo.InvariantCulture) + " duoi " + tang[a].ToString(CultureInfo.InvariantCulture)
                                + " m2=" + Math.Round(Math.Abs(DienTichDaGiac(r)) * m * m, 2).ToString(CultureInfo.InvariantCulture) + "->"
                                + string.Join("+", con.Select(f => Math.Round(Math.Abs(DienTichDaGiac(f)) * m * m, 2).ToString(CultureInfo.InvariantCulture)))
                                + " bo_duoi_lo=" + Math.Round(aG, 2).ToString(CultureInfo.InvariantCulture)
                                + (aVun >= 0.05 ? " bo_vun=" + Math.Round(aVun, 2).ToString(CultureInfo.InvariantCulture) : "")
                                + (veThang.Count > 0 ? " bo_ve_thang=" + string.Join("+", veThang.Select(f => Math.Round(Math.Abs(DienTichDaGiac(f)) * m * m, 1).ToString(CultureInfo.InvariantCulture))) : ""));
                        }
                    }
                    break; // chỉ tầng trên gần nhất khớp được
                }
            }
            return kq;
        }

        /// Chữ tên phòng (PHÒNG, P., KHO) nằm trong r. "P." nhiều dòng kèm m² ("P.KỸ THUẬT (S = 21m2)", Hoàng Gia tầng 4) không vào TenHop: đọc dòng đầu của chữ thô.
        static bool CoTenPhong(List<Point2d> r, NhanThem them)
        {
            return them.TenHop.Any(h => TrongDaGiac(r, them.ChuO(h.Key)) && !LaTenBanCong(h.Value) && !RX.Regex.IsMatch(ChuanTen(h.Value), "^SAN|THONGTANG|GIENGTROI"))
                || them.ChuTho.Any(c => RX.Regex.IsMatch(c.Value.Trim(), @"^[Pp]\s*\.\s*[^\s.][^\r\n]{0,28}(?=[\r\n]|$)") && TrongDaGiac(r, c.Key));
        }

        /// Bóng dấu X p trùm thêm mặt f ngoài phòng r: phần chung ≥ 1 m² và rộng TB ≥ 1 m (tường hai tầng lệch nhau 0,1–0,2 m chỉ ra dải mỏng); f không phải
        /// chính r, mảnh của r hay mặt bao r.
        static bool TrumThem(List<Point2d> p, List<Point2d> f, List<Point2d> r, double m)
        {
            double x0 = Math.Max(p.Min(q => q.X), f.Min(q => q.X)), x1 = Math.Min(p.Max(q => q.X), f.Max(q => q.X)), y0 = Math.Max(p.Min(q => q.Y), f.Min(q => q.Y)), y1 = Math.Min(p.Max(q => q.Y), f.Max(q => q.Y));
            if (x1 <= x0 || y1 <= y0) return false;
            double c = DtChung(f, p) * m * m, fr = DtChung(f, r);
            return c >= 1 && c >= Math.Max(x1 - x0, y1 - y0) * m && fr < 0.5 * Math.Min(Math.Abs(DienTichDaGiac(f)), Math.Abs(DienTichDaGiac(r)));
        }

        /// Người dùng 28/11 (TESTVUNGBCHAY tầng 1 + lửng, `cua_thang_khu.md` gạch 28/11): quét nhiều tầng thì plugin tự ghép tầng (tên mặt bằng TangCum, dời
        /// DoiTang) và xét ô X theo CỘT LỖ (ô X cùng vị trí ở các tầng liền nhau), k = tầng cao nhất có X của cột:
        /// tầng dưới k: không vùng; k là MÁI / TUM: không vùng ở mọi tầng; ô thông tầng lớn ở k: vùng riêng; ô cỡ giếng ở k: X ở MỌI tầng quét được
        /// = giếng / hộp kỹ thuật (không vùng), còn tầng ngay dưới đáy cột là phòng có cửa không X = lỗ thông tầng nhỏ (vùng riêng, moThem).
        /// Cột lỗ lên tới ram dốc: không vùng. Không ghép được tầng (quét một tầng): giếng / X nét khuất nhỏ không vùng, ô thông tầng lớn vào vungX, RaiLoi bỏ ô không có thang (23/12).
        /// khong: ô X không rải (MatKhongRai, khoét khỏi phòng kề); vungX: ô X là vùng riêng; moThem: ô nhỏ vừa thành lỗ thông tầng (cần dựng vùng).
        /// dinh: ô X (lớn, hoặc lỗ nhỏ không có thang) ở tầng cao nhất đã quét, hoặc tầng ngay trên không có mặt kín nào ở chỗ ô, kể cả cách mép ≤ 0,3 m: tường (tầng trên nhỏ hơn, không phủ tới): không biết phía trên có sàn hay không: RaiLoi xét như quét một tầng (luật 07/12, người dùng 23/12 "Không rải").
        /// Cả ô không vùng mà không phải vì tầng trên còn dấu X, vì ram hay mái: ô lớn thì RaiLoi ghi dấu soát (27/12). tangO: ô -> số tầng.
        /// tren: ô X là vùng riêng -> dời từ tầng của ô lên từng tầng đã quét phía trên (tầng ngay trên trước), để xem tầng trên có vẽ thang ở chỗ khoang không.
        /// ram: hộp ram dốc (chỉ truyền khi rải báo cháy; review 28/11: sprinkler vẫn có vùng ở ram và sảnh dưới ram).
        static void PhanTangX(List<List<Point2d>> pt, List<List<Point2d>> mat, NhanThem them, List<List<Point2d>> oX, double m,
            List<List<Point2d>> khong, List<List<Point2d>> vungX, List<List<Point2d>> moThem, List<string> ghi, List<List<Point2d>> ram, Dictionary<string, Vector2d> doiRa = null, HashSet<List<Point2d>> dinh = null, Dictionary<string, int> soGhep = null, Dictionary<List<Point2d>, List<Vector2d>> tren = null, Dictionary<List<Point2d>, double> tangO = null)
        {
            List<Tuple<List<Point2d>, int>> xs = oX.Select(o => Tuple.Create(o, 0)).Concat(them.OXNho.Select(o => Tuple.Create(o, 1)))
                .Concat(them.ThongTang.Select(o => Tuple.Create(o, 2))).ToList();
            Func<List<Point2d>, Point2d> tam = TamO;
            List<double> ds = null;
            int[] cum = null;
            double[] tang = null;
            if (them.TenTang.Select(t => t.Value).Distinct().Count() >= 2 && pt.Count >= 2)
            {
                cum = CumPhong(pt, 2 / m);
                tang = TangCum(pt, cum, them.TenTang, m);
                ds = tang.Where(t => !double.IsNaN(t)).Distinct().OrderBy(t => t).ToList();
            }
            if (ds == null || ds.Count < 2)
            {
                foreach (Tuple<List<Point2d>, int> x in xs)
                {
                    bool coThang = x.Item2 != 2 && ThangTrongOX(x.Item1, them, m).Count > 0; // 24/12 L5 (b): ô cỡ giếng có thang bên trong là lỗ thông tầng, có vùng cả khi chỉ quét một tầng
                    if (coThang) moThem.Add(x.Item1);
                    (x.Item2 == 2 || coThang ? vungX : khong).Add(x.Item1);
                }
                return;
            }
            int nt = ds.Count;
            List<int>[] idx = ds.Select(v => Enumerable.Range(0, pt.Count).Where(i => tang[cum[i]] == v).ToList()).ToArray();
            double noi = 0.5 / m;
            double[][] hop = idx.Select(l => new[] { l.Min(i => pt[i].Min(p => p.X)) - noi, l.Min(i => pt[i].Min(p => p.Y)) - noi,
                l.Max(i => pt[i].Max(p => p.X)) + noi, l.Max(i => pt[i].Max(p => p.Y)) + noi }).ToArray();
            Vector2d?[] doi = new Vector2d?[nt - 1]; // điểm tầng i+1 + doi[i] = điểm tầng i
            string[] cachGhep = new string[nt - 1];
            for (int i = 0; i + 1 < nt; i++)
            {
                Vector2d t, tk;
                string ck;
                // 30/11: DoiTang (cặp phòng) giữ kết quả đã duyệt; khung nhà (trục > cột > tường) là dự phòng khi DoiTang không ghép được, và để kiểm chéo
                int soP;
                bool coP = DoiTang(pt, idx[i + 1], idx[i], m, out t, out soP), coK = DoiTangKhung(pt, idx[i + 1], idx[i], them, m, out tk, out ck, idx.Where((l, j) => j != i && j != i + 1));
                string ti = ds[i].ToString(CultureInfo.InvariantCulture) + "/" + ds[i + 1].ToString(CultureInfo.InvariantCulture);
                if (soGhep != null) soGhep[ti] = soP > 0 ? soP : coK && !ck.Contains("nhip") && !ck.Contains("tuong") && (!coP || (tk - t).Length <= 0.1 / m) ? 1 : 0; // cả hai phương khớp trục có tên hoặc ≥ 60 % tâm cột (HA2: 52/53 cột): tính là đạt
                if (coP && coK && (tk - t).Length > 0.1 / m)
                    ghi.Add("ghep_tang_lech=" + ti + " phong=" + Math.Round(t.X).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(t.Y).ToString(CultureInfo.InvariantCulture)
                        + " " + ck + "=" + Math.Round(tk.X).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(tk.Y).ToString(CultureInfo.InvariantCulture) + " (lấy theo phòng)");
                cachGhep[i] = coP ? ":phong" + (coK && (tk - t).Length <= 0.1 / m ? "+" + ck : "") : coK ? ":" + ck + " doi=" + Math.Round(tk.X).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(tk.Y).ToString(CultureInfo.InvariantCulture) : " " + ck;
                if (!coP && !coK) continue;
                if (!coP) t = tk;
                doi[i] = t;
                if (doiRa != null) doiRa[ds[i].ToString(CultureInfo.InvariantCulture) + "/" + ds[i + 1].ToString(CultureInfo.InvariantCulture)] = t; // cho ChieuThongTang
            }
            Func<Point2d, int> tangCua = c => { for (int i = 0; i < nt; i++) if (c.X >= hop[i][0] && c.X <= hop[i][2] && c.Y >= hop[i][1] && c.Y <= hop[i][3]) return i; return -1; };
            int[] tangX = xs.Select(x => tangCua(tam(x.Item1))).ToArray();
            Func<int, Point2d, bool> coX = (i, q) => Enumerable.Range(0, xs.Count).Any(j => tangX[j] == i && TrongDaGiac(xs[j].Item1, q)) || ram.Any(h => TrongDaGiac(h, q));
            int[] dem = new int[5]; // vùng lớn, lỗ nhỏ, dưới lỗ, mái / ram, giếng
            for (int j = 0; j < xs.Count; j++)
            {
                List<Point2d> o = xs[j].Item1;
                int F = tangX[j], loai = xs[j].Item2;
                if (F < 0) { (loai == 2 ? vungX : khong).Add(o); if (loai != 2 && dinh != null) dinh.Add(o); continue; }
                if (tangO != null) tangO[o] = ds[F];
                Point2d c = tam(o), qk = c, qd = c;
                int k = F, d = F;
                while (k + 1 < nt && doi[k].HasValue) { Point2d q2 = qk - doi[k].Value; if (!coX(k + 1, q2)) break; k++; qk = q2; }
                while (d > 0 && doi[d - 1].HasValue) { Point2d q2 = qd + doi[d - 1].Value; if (!coX(d - 1, q2)) break; d--; qd = q2; }
                bool laVung = false;
                // tầng cao nhất đã quét, hoặc tầng ngay trên không có mặt kín nào ở chỗ ô
                Func<bool> laDinh = () => k == nt - 1 || doi[k].HasValue && !mat.Any(f => TrongDaGiac(f, qk - doi[k].Value) || CachVien(f, qk - doi[k].Value) <= 0.3 / m);
                if (ram.Any(h => TrongDaGiac(h, qk)) || ds[k] >= 1000) dem[3]++;
                else if (k > F) dem[2]++;
                else if (loai == 2) { laVung = true; dem[0]++; if (dinh != null && laDinh()) dinh.Add(o); }
                else if (ThangTrongOX(o, them, m).Count > 0) { laVung = true; dem[1]++; moThem.Add(o); } // 24/12 L5 (b)
                // trong ô ghi "THÔNG TẦNG" (chung cư 27/12: ô 3,0 x 3,6 m): lỗ thông tầng dù cỡ giếng, xét như ô lớn; "GEN KT THÔNG TẦNG" (kể cả ghi hai chữ rời), "GIẾNG TRỜI" không tính
                else if (them.ChuTho.Any(z => TrongDaGiac(o, z.Key) && RX.Regex.IsMatch(ChuanTen(z.Value), "^(O|LO|KHOANG|KHONGGIAN|SANH|KHU|KHUVUC)?THONGTANG"))
                    && !them.ChuTho.Any(z => TrongDaGiac(o, z.Key) && RX.Regex.IsMatch(ChuanTen(z.Value), @"GEN|KYTHUAT|HOP|GIENG|^KT\D*$|[A-Z]KT$"))) { laVung = true; dem[1]++; moThem.Add(o); if (dinh != null && laDinh()) dinh.Add(o); }
                else if (d == 0 && k == nt - 1) dem[4]++;
                else if (d > 0 && doi[d - 1].HasValue)
                {
                    // ô cỡ giếng: tầng ngay dưới đáy cột là phòng có cửa (không X) = lỗ thông tầng, không phải giếng / hộp kỹ thuật
                    Point2d qb = qd + doi[d - 1].Value;
                    List<Point2d> r = mat.Where(f => Math.Abs(DienTichDaGiac(f)) * m * m >= 1 && TrongDaGiac(f, qb)).OrderBy(f => Math.Abs(DienTichDaGiac(f))).FirstOrDefault();
                    laVung = r != null && them.Cua.Any(h => { Point2d hc = new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2); return TrongDaGiac(r, hc) || CachVien(r, hc) <= noi; });
                    if (laVung) { dem[1]++; moThem.Add(o); if (dinh != null && laDinh()) dinh.Add(o); } else dem[4]++; // 24/12 L5 (a): ô nhỏ không thang ở tầng cao nhất cũng không vùng (RaiLoi bỏ)
                }
                else dem[4]++;
                (laVung ? vungX : khong).Add(o);
                if (!laVung && dinh != null && k == F && ds[k] < 1000 && !ram.Any(h => TrongDaGiac(h, qk))) dinh.Add(o);
                if (!laVung || tren == null) continue;
                tren[o] = new List<Vector2d>();
                for (int i = F; i + 1 < nt && doi[i].HasValue; i++) tren[o].Add((i > F ? tren[o][i - F - 1] : new Vector2d()) - doi[i].Value);
            }
            ghi.Add("o_x_nhieu_tang=" + xs.Count(x => true) + " vung=" + dem[0] + " lo_nho=" + dem[1] + " duoi_lo=" + dem[2] + " mai_ram=" + dem[3] + " gieng=" + dem[4]
                + " ghep_tang=" + string.Join(",", Enumerable.Range(0, nt - 1).Select(i => ds[i].ToString(CultureInfo.InvariantCulture) + "/" + ds[i + 1].ToString(CultureInfo.InvariantCulture) + (doi[i].HasValue ? "" : "?") + cachGhep[i])));
        }

        /// Người dùng 28/11 ("ô X không bao giờ gộp với phòng kề": lửng P.101 dính ô thông tầng trục 6–7 qua vách 1 nét; hộp kỹ thuật lọt vào phòng sau
        /// LamGon): khoét hộp ô X (và hộp ram dốc) khỏi vùng kề khi phần chung ≥ 0,2 m² và ≥ 1/4 ô. Ô X là vùng riêng (vungX) mà chưa có vùng nào
        /// mang tâm ô thì phần khoét ra thành vùng; ô nhỏ vừa thành lỗ thông tầng (moThem) không dính phòng nào thì lấy mặt kín nhỏ nhất quanh tâm ô.
        /// Ram: vùng chung ≥ 1/2 với hộp ram thì bỏ cả vùng.
        /// Vùng có điểm trong nằm trong ô X mà rộng hơn 1,3 lần ô là phòng dính ô (không phải chính ô): người gọi giữ lại (MatKhongRai bỏ qua) để khoét ở đây.
        /// boO (23/12 "Không rải"): ô X lớn không thang, trừ khỏi cả vùng là chính ô; phần ngoài ô giữ khi rộng TB ≥ 0,6 m (hành lang 1,0 m; vòng thừa 0,5 m
        /// quanh dấu X vẽ thụt thì bỏ). Không trừ được thì giữ nguyên vùng, ghi vào ghiHong.
        static List<List<Point2d>> KhoetOX(List<List<Point2d>> vung, List<List<Point2d>> xs, List<List<Point2d>> vungX, List<List<Point2d>> moThem, List<List<Point2d>> ram,
            List<List<Point2d>> mat, double m, HashSet<List<Point2d>> lo, List<string> ghiX, List<string> ghiRam, List<List<Point2d>> boO, List<string> ghiHong)
        {
            double tol = 0.002 / m;
            List<List<Point2d>> kq = new List<List<Point2d>>(vung);
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            List<Tuple<List<Point2d>, bool>> ds = xs.Select(o => Tuple.Create(o, false)).Concat(ram.Select(h => Tuple.Create(h, true))).ToList();
            foreach (Tuple<List<Point2d>, bool> x in ds)
            {
                List<Point2d> o = x.Item1;
                bool laRam = x.Item2, laBo = boO.Contains(o);
                double aO = Math.Abs(DienTichDaGiac(o)) * m * m;
                Point2d c = TamO(o);
                List<List<Point2d>> giaoO = new List<List<Point2d>>();
                bool khoet = false; // đã khoét ô khỏi phòng kề (giao Region có thể rỗng khi trùng mép: lấy mặt kín quanh tâm ô)
                foreach (List<Point2d> f in kq.ToList())
                {
                    if (f.Max(q => q.X) < o.Min(q => q.X) || f.Min(q => q.X) > o.Max(q => q.X) || f.Max(q => q.Y) < o.Min(q => q.Y) || f.Min(q => q.Y) > o.Max(q => q.Y)) continue;
                    if (!laRam && !laBo && TrongDaGiac(o, DiemTrongMat(f)) && Math.Abs(DienTichDaGiac(f)) <= 1.3 * Math.Abs(DienTichDaGiac(o))) continue; // chính ô X (MatKhongRai / vùng thông tầng đã xét)
                    // phần chung: nhỏ hơn giữa giao và (vùng trừ phần còn lại). Giao Region trùng mép khít có thể rỗng; phép trừ trùng mép có thể mất mảnh
                    // (ô X vẽ hai lần trên hai xref: lần khoét thứ hai trừ ra rỗng, mất cả phòng 10,17 m2, khung 3 hoc_bao_chay 28/11).
                    double aF = dt(f), aC = DtChung(f, o) * m * m;
                    if (aC < 0.2) continue;
                    List<List<Point2d>> con = TruVung(f, o, tol, lo);
                    if (con == null)
                    {
                        if (aC >= 0.25 * aO || aC >= 0.5 * aF)
                            (laBo ? ghiHong : laRam ? ghiRam : ghiX).Add(Math.Round(aF, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f)) + (laBo ? "" : "->chưa trừ được"));
                        continue;
                    }
                    List<List<Point2d>> giao = BoolVung(f, o, BooleanOperationType.BoolIntersect, tol, new HashSet<List<Point2d>>());
                    double aG = laBo || laRam ? aC : aF - con.Sum(g => dt(g)); // ram trùng khít cả phòng xoay chéo: giao Region rỗng
                    if (giao != null && !laBo && !laRam) aG = Math.Min(aG, giao.Sum(g => dt(g)));
                    if (laRam && aG >= 0.5 * aF)
                    {
                        kq.Remove(f);
                        ghiRam.Add(Math.Round(aF, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f)));
                        continue;
                    }
                    if (aG < 0.2 || (!laRam && aG < 0.25 * aO && !(laBo && aG >= 0.5 * aF))) continue;
                    // hộp ô X lệch mặt tường 0,1 mm: Region trừ ra gai mỏng dọc cạnh (P.101 lửng: gai 3,6 m, 2A/P tụt dưới 1 m, PhongThat bỏ cả phòng)
                    // ô vừa bỏ: thêm 2A/P ≥ 0,6 m, vòng thừa 0,5 m quanh dấu X vẽ thụt không phải hành lang
                    Func<List<List<Point2d>>, double, List<List<Point2d>>> sach = (l, rong) => PhongThat(l.Select(g => BoGai(g, tol)).Where(g => g.Count >= 3).ToList(), m, 1, rong)
                        .Where(g => !laBo || 2 * dt(g) >= 0.6 * ChuVi(g) * m).ToList();
                    List<List<Point2d>> con1 = sach(con, 1);
                    // Review 28/11 (CHẶN 1, TESTVUNGBCHAY tầng 1 trục 7–8: ô X 4,5 x 3,2 m cách tường phải 0,39 m): mảnh còn lại kéo đuôi hẹp 0,39 m dọc mép
                    // ô, 2A/P < 1 m, PhongThat bỏ cả dải 1,5 x 4,4 m trước cửa. Mảnh ≥ 1 m² bị bỏ thì trừ dải khe ≤ 1 m (= rongMin của PhongThat; review lần 2:
                    // 0,5 m còn mất mảnh khi đuôi 0,55 m) giữa mép ô và cạnh phòng song song
                    // (DaiKhe, như ChieuThongTang) rồi xét lại; lấy kết quả giữ được nhiều diện tích hơn.
                    if (con1.Count < con.Count(g => dt(g) >= 1))
                    {
                        List<Point2d> oc = new List<Point2d>(o), fc = new List<Point2d>(f);
                        if (DienTichDaGiac(oc) < 0) oc.Reverse();
                        if (DienTichDaGiac(fc) < 0) fc.Reverse();
                        List<List<Point2d>> con2 = sach(TruDai(con, DaiKhe(oc, fc, 1 / m, tol), tol, lo), 1);
                        if (con2.Sum(g => dt(g)) > con1.Sum(g => dt(g))) con1 = con2;
                        if (laBo && con1.Sum(g => dt(g)) <= con.Sum(g => dt(g)) - 1)
                        {
                            // hành lang 1,0–1,2 m sát ô vừa bỏ: xét lại với rộng TB 0,6 m, khe ≤ 0,6 m; trừ khe khỏi f trước rồi mới trừ ô (phần bọc quanh ô có khe nối lỗ, Region không dựng được).
                            // So diện tích, không so số mảnh: đoạn hẹp dính mảnh rộng bị cắt thì số mảnh không giảm. Mảnh chưa trừ khe chỉ xét khi mất hẳn mảnh (đuôi hẹp 0,4 m không kéo theo).
                            foreach (List<List<Point2d>> l in new[] { con1.Count < con.Count(g => dt(g) >= 1) ? con : new List<List<Point2d>>(), TruDai(new List<List<Point2d>> { f }, DaiKhe(oc, fc, 0.6 / m, tol), tol, lo).SelectMany(g => TruVung(g, o, tol, lo) ?? new List<List<Point2d>>()).ToList() })
                            {
                                con2 = sach(l, 0.6);
                                if (con2.Sum(g => dt(g)) > con1.Sum(g => dt(g))) con1 = con2;
                            }
                        }
                    }
                    string boPhan = "";
                    if (laBo)
                    {
                        // phần ngoài ô bị cắt, kể cả đoạn dính mảnh giữ lại: f trừ các mảnh giữ rồi mới trừ ô (con bọc quanh ô có khe nối lỗ, Region hay hỏng)
                        List<List<Point2d>> phan = new List<List<Point2d>> { f };
                        bool hong = false;
                        foreach (List<Point2d> h in con1.Concat(new[] { o }))
                            phan = phan.SelectMany(g => { List<List<Point2d>> k = TruVung(g, h, tol, new HashSet<List<Point2d>>()); if (k == null) hong = true; return k ?? new List<List<Point2d>>(); }).ToList();
                        double aMat = con.Sum(g => dt(g)) - con1.Sum(g => dt(g));
                        boPhan = hong ? (aMat >= 1 ? " bo " + Math.Round(aMat, 1).ToString(CultureInfo.InvariantCulture) : "") : string.Join("", phan.Where(g => dt(g) >= 1)
                            .Select(g => " bo " + Math.Round(dt(g), 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(g))));
                    }
                    con = con1;
                    int vt = kq.IndexOf(f);
                    kq.RemoveAt(vt);
                    kq.InsertRange(vt, con);
                    khoet = true;
                    if (giao != null) giaoO.AddRange(giao);
                    if (!laBo || con.Count > 0 || boPhan != "") // vùng chỉ gồm ô vừa bỏ: bo_o_x_lon đã nêu
                        (laRam ? ghiRam : ghiX).Add(Math.Round(aF, 2).ToString(CultureInfo.InvariantCulture) + "->" + string.Join("+", con.Select(g => Math.Round(dt(g), 2).ToString(CultureInfo.InvariantCulture))) + boPhan);
                }
                // ô X là vùng riêng mà chưa có vùng: phần khoét ra (lớn nhất) hoặc mặt kín nhỏ nhất quanh tâm ô
                if (laRam || !vungX.Contains(o) || (giaoO.Count == 0 && !moThem.Contains(o) && !khoet) || kq.Any(f => TrongDaGiac(f, c) && TrongDaGiac(o, DiemTrongMat(f)))) continue;
                List<Point2d> moi = giaoO.Where(g => dt(g) >= 1).OrderByDescending(g => dt(g)).FirstOrDefault()
                    ?? mat.Where(f => TrongDaGiac(f, c) && Math.Abs(DienTichDaGiac(f)) <= 1.5 * Math.Abs(DienTichDaGiac(o)) && Math.Abs(DienTichDaGiac(f)) >= 0.5 * Math.Abs(DienTichDaGiac(o)))
                        .OrderBy(f => Math.Abs(DienTichDaGiac(f))).FirstOrDefault();
                if (moi == null) continue;
                if (DienTichDaGiac(moi) < 0) { moi = new List<Point2d>(moi); moi.Reverse(); }
                kq.Add(moi);
                ghiX.Add("o=" + Math.Round(dt(moi), 2).ToString(CultureInfo.InvariantCulture));
            }
            return kq;
        }

        /// Người dùng 28/11: sảnh trước thang bộ và hành lang là hai vùng CHUNG CẠNH. LamGon bỏ khấc 0,2 m ở đầu hành lang (bề dày tường buồng thang
        /// TESTVUNGBCHAY lửng x 63060–63260) nên hai vùng hở một dải: nối vùng sảnh (chỉ số iSanh) tới mép vùng kề gần nhất theo phương trục (khe ≤ 0,3 m).
        static List<List<Point2d>> NoiSanhThang(List<List<Point2d>> vung, List<int> iSanh, double m)
        {
            double tol = 0.002 / m, khe = 0.3 / m;
            List<List<Point2d>> kq = new List<List<Point2d>>(vung);
            foreach (int i in iSanh)
            {
                List<Point2d> sh = kq[i];
                double sx0 = sh.Min(q => q.X), sy0 = sh.Min(q => q.Y), sx1 = sh.Max(q => q.X), sy1 = sh.Max(q => q.Y);
                Point2d[] tot = null;
                double gan = khe;
                for (int j = 0; j < kq.Count; j++)
                {
                    if (j == i) continue;
                    List<Point2d> c = kq[j];
                    double cx0 = c.Min(q => q.X), cy0 = c.Min(q => q.Y), cx1 = c.Max(q => q.X), cy1 = c.Max(q => q.Y);
                    double chungY = Math.Min(sy1, cy1) - Math.Max(sy0, cy0), chungX = Math.Min(sx1, cx1) - Math.Max(sx0, cx0);
                    // khe theo x (hành lang ngang) hoặc theo y (hành lang dọc), chung ≥ 1/2 bề sảnh
                    foreach (double[] k in new[] { new[] { sx0 - cx1, cx1, sx0, 0 }, new[] { cx0 - sx1, sx1, cx0, 0 }, new[] { sy0 - cy1, cy1, sy0, 1 }, new[] { cy0 - sy1, sy1, cy0, 1 } })
                    {
                        bool ngang = k[3] == 0;
                        if (k[0] <= tol || k[0] >= gan || (ngang ? chungY : chungX) < 0.5 * (ngang ? sy1 - sy0 : sx1 - sx0)) continue;
                        gan = k[0];
                        double a0 = Math.Min(k[1], k[2]), a1 = Math.Max(k[1], k[2]);
                        tot = ngang ? new[] { new Point2d(a0, Math.Max(sy0, cy0)), new Point2d(a1, Math.Min(sy1, cy1)) }
                                    : new[] { new Point2d(Math.Max(sx0, cx0), a0), new Point2d(Math.Min(sx1, cx1), a1) };
                    }
                }
                if (tot == null) continue;
                // dải nối (hộp, ngược chiều kim đồng hồ) chung mép với sảnh: gộp bằng GopHai (Region gộp hai hộp chạm mép hay hỏng)
                List<Point2d> r = new List<Point2d> { tot[0], new Point2d(tot[1].X, tot[0].Y), tot[1], new Point2d(tot[0].X, tot[1].Y) };
                List<Point2d> u = GopHai(sh, r, new List<Point2d[]>(), tol * 2);
                if (u != null && Math.Abs(DienTichDaGiac(u)) > Math.Abs(DienTichDaGiac(sh))) kq[i] = BoGai(u, tol);
            }
            return kq;
        }

        /// Trừ lần lượt các dải khe (DaiKhe) khỏi mọi mảnh; Region lỗi thì giữ mảnh.
        static List<List<Point2d>> TruDai(List<List<Point2d>> con, List<List<Point2d>> dai, double tol, HashSet<List<Point2d>> lo)
        {
            foreach (List<Point2d> d in dai)
                con = con.SelectMany(g => BoolVung(g, d, BooleanOperationType.BoolSubtract, tol, lo) ?? new List<List<Point2d>> { g }).ToList();
            return con;
        }

        /// Dải khe giữa cạnh của p và cạnh song song của r nằm ngoài p, cách ≤ w, chồng ≥ 1/2 cạnh p: tứ giác nối hai cạnh (phần chồng). p, r ngược chiều kim đồng hồ.
        static List<List<Point2d>> DaiKhe(List<Point2d> p, List<Point2d> r, double w, double tol)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            for (int i = 0; i < p.Count; i++)
            {
                Point2d a = p[i], b = p[(i + 1) % p.Count];
                double L = a.GetDistanceTo(b);
                if (L <= tol) continue;
                Vector2d u = (b - a) / L, ngoai = new Vector2d(u.Y, -u.X); // lòng p bên trái cạnh: phía ngoài bên phải
                for (int j = 0; j < r.Count; j++)
                {
                    Point2d c = r[j], d = r[(j + 1) % r.Count];
                    Vector2d v = d - c;
                    if (v.Length <= tol || Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) continue;
                    double k = ngoai.DotProduct(c - a);
                    if (k <= tol || k > w || Math.Abs(ngoai.DotProduct(d - a) - k) > tol) continue;
                    double t0 = Math.Max(0, Math.Min(u.DotProduct(c - a), u.DotProduct(d - a))), t1 = Math.Min(L, Math.Max(u.DotProduct(c - a), u.DotProduct(d - a)));
                    if (t1 - t0 < 0.5 * L) continue;
                    Point2d q0 = a + u * t0, q1 = a + u * t1;
                    kq.Add(new List<Point2d> { q0 + ngoai * k, q1 + ngoai * k, q1, q0 });
                }
            }
            return kq;
        }

        /// Bỏ gai (đỉnh mà hai cạnh kề quay ngược nhau, góc ≈ 0) và đỉnh trùng của đa giác kết quả phép Boolean, rồi bỏ đỉnh thẳng hàng.
        static List<Point2d> BoGai(List<Point2d> v0, double tol)
        {
            List<Point2d> v = new List<Point2d>(v0);
            bool doi = true;
            while (doi && v.Count > 3)
            {
                doi = false;
                for (int i = 0; i < v.Count && v.Count > 3; i++)
                {
                    Point2d a = v[(i - 1 + v.Count) % v.Count], b = v[i], c = v[(i + 1) % v.Count];
                    Vector2d u = a - b, w = c - b;
                    double lu = u.Length, lw = w.Length;
                    if (lu <= tol || lw <= tol || (u.DotProduct(w) > 0 && Math.Abs(u.X * w.Y - u.Y * w.X) <= tol * Math.Max(lu, lw))) { v.RemoveAt(i); doi = true; i--; }
                }
            }
            return BoThangHang(v, tol);
        }

        /// Đoạn p–q cắt hộp h [min, max] nới thêm e (Liang–Barsky).
        static bool CatHop(Point2d p, Point2d q, Point2d[] h, double e)
        {
            double t0 = 0, t1 = 1;
            double[] pp = { p.X - q.X, q.X - p.X, p.Y - q.Y, q.Y - p.Y };
            double[] qq = { p.X - h[0].X + e, h[1].X + e - p.X, p.Y - h[0].Y + e, h[1].Y + e - p.Y };
            for (int i = 0; i < 4; i++)
            {
                if (Math.Abs(pp[i]) < 1e-12) { if (qq[i] < 0) return false; continue; }
                double t = qq[i] / pp[i];
                if (pp[i] < 0) t0 = Math.Max(t0, t); else t1 = Math.Min(t1, t);
                if (t0 > t1) return false;
            }
            return true;
        }

        /// Khe k và khe o là hai nét của cùng một ô cửa trên tường dày: song song, cách nhau 5 tol–0,6 m, hai đầu lệch nhau ≤ 0,6 m.
        static bool SongDoi(Point2d[] k, Point2d[] o, double tol)
        {
            double L = k[0].GetDistanceTo(k[1]), e = tol * 300;
            Vector2d u = (k[1] - k[0]) / L, v = o[1] - o[0];
            if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) return false;
            double lech = Math.Abs(u.X * (o[0].Y - k[0].Y) - u.Y * (o[0].X - k[0].X));
            if (lech < tol * 5 || lech > e) return false;
            double p0 = u.DotProduct(o[0] - k[0]), p1 = u.DotProduct(o[1] - k[0]);
            return (Math.Abs(p0) <= e && Math.Abs(p1 - L) <= e) || (Math.Abs(p1) <= e && Math.Abs(p0 - L) <= e);
        }

        /// Điểm chắc nằm trong mặt: trọng tâm nếu ở trong, không thì sát giữa cạnh đầu (mặt ngược chiều kim đồng hồ: lòng mặt bên trái cạnh).
        static Point2d DiemTrongMat(List<Point2d> f)
        {
            double a = 0, cx = 0, cy = 0;
            for (int i = 0, j = f.Count - 1; i < f.Count; j = i++)
            {
                double w = f[j].X * f[i].Y - f[i].X * f[j].Y;
                a += w; cx += (f[j].X + f[i].X) * w; cy += (f[j].Y + f[i].Y) * w;
            }
            if (Math.Abs(a) > 1e-12)
            {
                Point2d g = new Point2d(cx / (3 * a), cy / (3 * a));
                if (TrongDaGiac(f, g)) return g;
            }
            Vector2d c = f[1] - f[0];
            return f[0] + c * 0.5 + new Vector2d(-c.Y, c.X) * 0.01;
        }

        /// Mặt không rải: tâm nằm trong ô X (lỗ thông tầng), hoặc hatch gạch chéo (công trình hiện hữu) phủ gần kín mặt (≥ 0,9).
        /// Không xét gạch chéo bằng một điểm tâm: dải hatch đường thoát nạn đi qua giữa xưởng (Tân Tường Khang tầng 1, 24/12) làm mất cả xưởng. Phủ dở (ô xếp hàng trong kho) thì giữ vùng; từ 1/2 thì Rai.cs ghi can_soat.
        static bool MatKhongRai(List<Point2d> f, List<List<Point2d>> oX, List<List<Point2d>> gach)
        {
            Point2d c = DiemTrongMat(f);
            return oX.Any(q => TrongDaGiac(q, c)) || PhuGach(f, gach) >= 0.9;
        }

        /// Phần mặt f nằm trong hatch gạch chéo (0..1), đo bằng lưới 30 x 30 điểm trên hộp bao.
        static double PhuGach(List<Point2d> f, List<List<Point2d>> gach)
        {
            if (gach.Count == 0) return 0;
            double x0 = f.Min(p => p.X), y0 = f.Min(p => p.Y), dx = f.Max(p => p.X) - x0, dy = f.Max(p => p.Y) - y0;
            gach = gach.Where(q => q.Max(p => p.X) >= x0 && q.Min(p => p.X) <= x0 + dx && q.Max(p => p.Y) >= y0 && q.Min(p => p.Y) <= y0 + dy).ToList(); // hatch xa mặt: khỏi thử 900 điểm
            if (gach.Count == 0) return 0;
            List<Point2d> luoi = Enumerable.Range(0, 900).Select(i => new Point2d(x0 + dx * (i % 30 + 0.5) / 30, y0 + dy * (i / 30 + 0.5) / 30)).Where(p => TrongDaGiac(f, p)).ToList();
            if (luoi.Count == 0) luoi.Add(DiemTrongMat(f));
            return (double)luoi.Count(p => gach.Any(q => TrongDaGiac(q, p))) / luoi.Count;
        }

        /// L7: cạnh hộp thang h [min, max] cách cạnh dọc / ngang của vùng z ≤ d (cạnh đó chồng bề ngang hộp) thì nắn ra đúng cạnh vùng,
        /// không để dải mỏng giữa thang và tường. e: sai số coi cạnh vùng là dọc / ngang.
        static Point2d[] NanHop(List<Point2d> z, Point2d[] h, double d, double e)
        {
            double x0 = h[0].X, y0 = h[0].Y, x1 = h[1].X, y1 = h[1].Y;
            double[] goc = { x0, y0, x1, y1 }, moi = { x0, y0, x1, y1 }, tot = { d, d, d, d };
            for (int i = 0; i < z.Count; i++)
            {
                Point2d a = z[i], b = z[(i + 1) % z.Count];
                bool doc = Math.Abs(a.X - b.X) <= e && Math.Min(a.Y, b.Y) < y1 && Math.Max(a.Y, b.Y) > y0;
                bool ngang = Math.Abs(a.Y - b.Y) <= e && Math.Min(a.X, b.X) < x1 && Math.Max(a.X, b.X) > x0;
                if (!doc && !ngang) continue;
                double c = doc ? (a.X + b.X) / 2 : (a.Y + b.Y) / 2;
                for (int k = doc ? 0 : 1; k < 4; k += 2)
                    if (Math.Abs(c - goc[k]) < tot[k]) { tot[k] = Math.Abs(c - goc[k]); moi[k] = c; }
            }
            return new[] { new Point2d(moi[0], moi[1]), new Point2d(moi[2], moi[3]) };
        }

        /// L7: vùng z trừ hộp h (Region của AutoCAD), ngược chiều kim đồng hồ. null = sau khi trừ không còn đúng một vòng kín.
        /// shortcut: thang giữa phòng (thành lỗ) hoặc cắt đôi phòng thì không khoét; gặp thật thì nối lỗ ra tường gần nhất.
        static List<Point2d> KhoetHop(List<Point2d> z, Point2d[] h, double tol)
        {
            DBObjectCollection ca = null, cb = null;
            using (DBObjectCollection con = new DBObjectCollection()) try
            {
                using (Polyline pa = new Polyline())
                using (Polyline pb = new Polyline())
                {
                    for (int i = 0; i < z.Count; i++) pa.AddVertexAt(i, z[i], 0, 0, 0);
                    pa.Closed = true;
                    Point2d[] g = { h[0], new Point2d(h[1].X, h[0].Y), h[1], new Point2d(h[0].X, h[1].Y) };
                    for (int i = 0; i < 4; i++) pb.AddVertexAt(i, g[i], 0, 0, 0);
                    pb.Closed = true;
                    using (DBObjectCollection da = new DBObjectCollection { pa }) ca = Region.CreateFromCurves(da);
                    using (DBObjectCollection db = new DBObjectCollection { pb }) cb = Region.CreateFromCurves(db);
                }
                Region ra = (Region)ca[0];
                ra.BooleanOperation(BooleanOperationType.BoolSubtract, (Region)cb[0]);
                ra.Explode(con);
                List<Point2d[]> s = new List<Point2d[]>();
                foreach (DBObject o in con)
                {
                    Line ln = o as Line;
                    if (ln == null) return null; // nhiều mảnh (Region con) hoặc cạnh cong
                    s.Add(new[] { new Point2d(ln.StartPoint.X, ln.StartPoint.Y), new Point2d(ln.EndPoint.X, ln.EndPoint.Y) });
                }
                if (s.Count < 3) return null;
                List<Point2d> kq = new List<Point2d> { s[0][0], s[0][1] };
                s.RemoveAt(0);
                while (s.Count > 0)
                {
                    Point2d cuoi = kq[kq.Count - 1];
                    int j = s.FindIndex(q => q[0].GetDistanceTo(cuoi) <= tol || q[1].GetDistanceTo(cuoi) <= tol);
                    if (j < 0) return null; // còn vòng thứ hai (lỗ)
                    kq.Add(s[j][0].GetDistanceTo(cuoi) <= tol ? s[j][1] : s[j][0]);
                    s.RemoveAt(j);
                }
                if (kq[0].GetDistanceTo(kq[kq.Count - 1]) > tol) return null;
                kq.RemoveAt(kq.Count - 1);
                if (DienTichDaGiac(kq) < 0) kq.Reverse();
                return BoThangHang(kq, tol);
            }
            catch (System.Exception) { return null; } // modeler không trừ được: giữ vùng cũ
            finally
            {
                foreach (DBObjectCollection dc in new[] { ca, cb })
                    if (dc != null) { foreach (DBObject o in dc) o.Dispose(); dc.Dispose(); }
                foreach (DBObject o in con) o.Dispose();
            }
        }

        /// 30/11 (hoc_bao_chay khung 7 tầng 1: vách WC, vách phòng ngủ vẽ 2 nét cách 100 mm trên layer "...TDM NET THAY", không phải layer tường):
        /// nét layer thường đi CẶP song song cách 0,05–0,25 m, chồng nhau ≥ 0,3 m = vách hai nét; nét ngắn nối đầu mút nét vách (bịt đầu, ≤ 3 vòng) đi kèm.
        /// Chỉ nhận cụm (nối đầu mút) chạm tường thật ở ≥ 2 điểm: đồ đạc đứng giữa phòng không thành vách. Chỉ gọi trong hộp mặt nuốt WC (TachVachHai).
        static List<Point2d[]> VachHaiNet(List<Point2d[]> phu, List<Point2d[]> tuong, double tol, double m)
        {
            double dMin = 0.05 / m, dMax = 0.25 / m, chong = 0.3 / m, cham = 5 * tol;
            List<Point2d[]> s = phu.Where(q => q[0].GetDistanceTo(q[1]) >= chong).ToList();
            HashSet<Point2d[]> cap = new HashSet<Point2d[]>();
            // 01/12 (E2, khung 7 tầng 1 chỗ 1–4): hai nét của một cặp là MỘT bức vách (trước chỉ nối qua nét bịt đầu: vách WC hở hai đầu, một đầu
            // tựa tường, mỗi nét chỉ chạm tường 1 điểm nên bị bỏ). Nét có cặp ở CẢ HAI phía là nét hatch / sọc đều (lô gia), không phải vách.
            List<Point2d[]> banA = new List<Point2d[]>(), banB = new List<Point2d[]>();
            Dictionary<Point2d[], int> phiaCap = new Dictionary<Point2d[], int>(); // bit 1 = có cặp bên trái, bit 2 = bên phải
            for (int i = 0; i < s.Count; i++)
            {
                Point2d a0 = s[i][0], a1 = s[i][1];
                double La = a0.GetDistanceTo(a1);
                Vector2d u = (a1 - a0) / La;
                for (int j = i + 1; j < s.Count; j++)
                {
                    Point2d b0 = s[j][0], b1 = s[j][1];
                    Vector2d v = b1 - b0;
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.02 * v.Length) continue;
                    double d = Math.Abs(u.X * (b0.Y - a0.Y) - u.Y * (b0.X - a0.X));
                    if (d < dMin || d > dMax) continue;
                    double t0 = u.DotProduct(b0 - a0), t1 = u.DotProduct(b1 - a0);
                    double ch = Math.Min(La, Math.Max(t0, t1)) - Math.Max(0, Math.Min(t0, t1));
                    if (ch < chong) continue;
                    cap.Add(s[i]); cap.Add(s[j]);
                    if (ch >= 0.5 / m) { banA.Add(s[i]); banB.Add(s[j]); } // cặp chồng ≥ 0,5 m mới tính là một vách (hộp vật liệu 0,2 x 0,35 m thì không)
                    double sa = u.X * (b0.Y - a0.Y) - u.Y * (b0.X - a0.X); // > 0: j nằm bên trái i
                    int pi, pj;
                    phiaCap.TryGetValue(s[i], out pi); phiaCap.TryGetValue(s[j], out pj);
                    Vector2d w = (b1 - b0) / v.Length;
                    double sb = w.X * (a0.Y - b0.Y) - w.Y * (a0.X - b0.X);
                    phiaCap[s[i]] = pi | (sa > 0 ? 1 : 2); phiaCap[s[j]] = pj | (sb > 0 ? 1 : 2);
                }
            }
            HashSet<Point2d[]> soc = new HashSet<Point2d[]>(phiaCap.Where(kv => kv.Value == 3).Select(kv => kv.Key));
            foreach (Point2d[] q in soc) cap.Remove(q);
            List<Point2d[]> vach = cap.ToList();
            // nét bịt đầu: tới 0,4 m (vách WC bậc thụt 0,35 m nối đoạn vách hai nét với má cửa, chỗ 4)
            double bit = Math.Max(dMax + cham, 0.4 / m);
            for (int vong = 0; vong < 3; vong++)
            {
                List<Point2d> dau = vach.SelectMany(q => q).ToList();
                List<Point2d[]> moi = phu.Where(q => !cap.Contains(q) && !soc.Contains(q) && q[0].GetDistanceTo(q[1]) <= bit
                    && (dau.Any(p => p.GetDistanceTo(q[0]) <= cham) || dau.Any(p => p.GetDistanceTo(q[1]) <= cham))).ToList();
                if (moi.Count == 0) break;
                foreach (Point2d[] q in moi) { cap.Add(q); vach.Add(q); }
            }
            int n = vach.Count;
            int[] cha = Enumerable.Range(0, n).ToArray();
            Func<int, int> goc = null;
            goc = x => cha[x] == x ? x : (cha[x] = goc(cha[x]));
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                    if (vach[i].Any(p => vach[j].Any(q => p.GetDistanceTo(q) <= cham))) cha[goc(i)] = goc(j);
            Dictionary<Point2d[], int> chiSo = new Dictionary<Point2d[], int>();
            for (int i = 0; i < n; i++) chiSo[vach[i]] = i;
            for (int k = 0; k < banA.Count; k++)
            {
                int ia, ib;
                if (chiSo.TryGetValue(banA[k], out ia) && chiSo.TryGetValue(banB[k], out ib)) cha[goc(ia)] = goc(ib);
            }
            Func<Point2d, bool> chamTuong = p => tuong.Any(t => { Vector2d r = t[1] - t[0]; double L2 = r.DotProduct(r); if (L2 <= 0) return false;
                double k = Math.Max(0, Math.Min(1, r.DotProduct(p - t[0]) / L2)); return (t[0] + r * k).GetDistanceTo(p) <= cham; });
            Dictionary<int, int> soCham = new Dictionary<int, int>();
            for (int i = 0; i < n; i++)
            {
                int c = goc(i), k = vach[i].Count(chamTuong);
                soCham[c] = (soCham.ContainsKey(c) ? soCham[c] : 0) + k;
            }
            return Enumerable.Range(0, n).Where(i => soCham[goc(i)] >= 2).Select(i => vach[i]).ToList();
        }

        /// 30/11: mặt nuốt WC (Rai.cs giữ vì còn tên phòng / căn) dựng lại trong hộp của nó bằng tường + vách hai nét layer thường (VachHaiNet).
        /// CHỈ áp ở đây: bật toàn cục làm TESTVUNGBCHAY lệch (hành lang 13,39 -> 14,56 m², nuốt chiếu nghỉ). Trả các phòng thật có tâm trong mặt
        /// (≥ 2 phòng), không tách được thì rỗng (giữ mặt cũ).
        static List<List<Point2d>> TachVachHai(List<Point2d> f, NhanThem them, double m)
        {
            int soGop;
            return TachVachHai(f, them, m, out soGop);
        }

        /// 01/12 (E2): tường lấy rộng hơn hộp mặt 1 m (đầu vách WC tựa đúng mặt tường nằm ngay mép hộp 0,3 m: số lẻ 0,4 mm làm rơi tường, cụm vách
        /// không chạm tường nào, chỗ 1 / chỗ 3). Phòng con nhận khi ≥ 1/2 diện tích nằm trong mặt (phòng trái TM-03 chỉ 64 % nằm trong mặt cũ, tâm
        /// rơi ra ngoài: mất vùng, chỗ 6). Rồi gộp theo NGUYÊN TẮC GIAN PHÒNG (GopGianPhong): soGop = số lần gộp.
        static List<List<Point2d>> TachVachHai(List<Point2d> f, NhanThem them, double m, out int soGop, bool caLopBo = false)
        {
            soGop = 0;
            double tol = 0.002 / m, nh = 0.3 / m, nhT = 1.0 / m;
            double x0 = f.Min(p => p.X) - nh, y0 = f.Min(p => p.Y) - nh, x1 = f.Max(p => p.X) + nh, y1 = f.Max(p => p.Y) + nh;
            Func<Point2d[], double, bool> trongN = (q, k) => Math.Max(q[0].X, q[1].X) >= x0 - k && Math.Min(q[0].X, q[1].X) <= x1 + k && Math.Max(q[0].Y, q[1].Y) >= y0 - k && Math.Min(q[0].Y, q[1].Y) <= y1 + k;
            // tường trong hộp 0,3 m, cộng nét tường tới 1,3 m mà nối đầu mút với nét đã lấy (tường trái phòng TM-03 cách mép mặt 1 m)
            List<Point2d[]> tuong = them.Doan.Where(q => trongN(q, tol)).ToList();
            {
                List<Point2d> dauT = tuong.SelectMany(q => q).ToList();
                double chamT = 5 * tol;
                tuong.AddRange(them.Doan.Where(q => !trongN(q, tol) && trongN(q, nhT)
                    && dauT.Any(p => (p.X >= Math.Min(q[0].X, q[1].X) - chamT && p.X <= Math.Max(q[0].X, q[1].X) + chamT && p.Y >= Math.Min(q[0].Y, q[1].Y) - chamT && p.Y <= Math.Max(q[0].Y, q[1].Y) + chamT
                        && CachDoan(q, p) <= chamT))).ToList());
            }
            List<Point2d[]> vach = VachHaiNet((caLopBo ? them.NetPhu.Concat(them.NetLopBo) : them.NetPhu).Where(q => trongN(q, tol)).ToList(), tuong, tol, m);
            if (vach.Count == 0) return new List<List<Point2d>>();
            List<Point2d[]> doan = tuong.Concat(vach).ToList();
            List<List<Point2d>> mat = CacMat(doan, tol, HO_CUA_M / m, them.Cua, HO_CUA_MAX_M / m).Select(v => BoThangHang(v, tol)).ToList();
            List<List<Point2d>> matF = mat.Where(g => PhanTrong(g, f) >= 0.5).ToList();
            List<List<Point2d>> con = PhongThat(matF, m, 1, 0.6); // rộng TB 0,6: WC 2,5 x 1,07 m (2A/P 0,75) vẫn là phòng con
            if (con.Count < 2) return new List<List<Point2d>>();
            List<Point2d> dauWc = them.KhuWc.Concat(them.KhuChu).Concat(them.HinhWc.Select(p => p.Key)).ToList();
            con = GopGianPhong(con, matF, doan, them.Cua, dauWc, m, out soGop);
            return con.Count >= 2 ? con : new List<List<Point2d>>();
        }

        /// Phần diện tích của g nằm trong f (lấy mẫu lưới 12 x 12 điểm trong g).
        static double PhanTrong(List<Point2d> g, List<Point2d> f)
        {
            double gx0 = g.Min(p => p.X), gy0 = g.Min(p => p.Y), gx1 = g.Max(p => p.X), gy1 = g.Max(p => p.Y);
            int tong = 0, trong = 0;
            for (int i = 0; i < 12; i++)
                for (int j = 0; j < 12; j++)
                {
                    Point2d p = new Point2d(gx0 + (gx1 - gx0) * (i + 0.5) / 12, gy0 + (gy1 - gy0) * (j + 0.5) / 12);
                    if (!TrongDaGiac(g, p)) continue;
                    tong++;
                    if (TrongDaGiac(f, p)) trong++;
                }
            return tong == 0 ? (TrongDaGiac(f, DiemTrongMat(g)) ? 1 : 0) : (double)trong / tong;
        }

        /// NGUYÊN TẮC GIAN PHÒNG (người dùng 01/12): một gian phòng phải được bao bởi tường, vách hoặc cửa đi; chỗ không có gì thì không phải ranh phòng.
        /// Mặt (không phải WC) có một cạnh ẢO (không nét tường / vách nào, không ký hiệu cửa phủ ≥ 1/2) dài ≥ 0,9 lần bề ngang của mặt theo phương cạnh đó
        /// (cả một phía mặt để trống) không phải gian riêng: gộp với mặt bên kia cạnh (qua dải bề dày tường hai nét nếu có). Dải nhỏ ≤ 6 m² bên kia mà
        /// không thông tiếp phòng nào (dải 0,7 x 2,8 m cạnh phòng 2 TM-21, khép khe 2,8 m giữa nắp vách và má cửa sổ) thì gộp dải vào mặt.
        /// Vách lửng có vách thật (luật 2/ 30/11), ô cửa giữa hai má tường chỉ chiếm một phần cạnh: cạnh ảo ngắn hơn bề ngang, không gộp.
        static List<List<Point2d>> GopGianPhong(List<List<Point2d>> con, List<List<Point2d>> mat, List<Point2d[]> doan, List<Point2d[]> cua, List<Point2d> dauWc, double m, out int soGop)
        {
            soGop = 0;
            double tol = 0.002 / m;
            Func<List<Point2d>, List<Point2d>> ccw = g => { List<Point2d> h = new List<Point2d>(g); if (DienTichDaGiac(h) < 0) h.Reverse(); return h; };
            Func<List<Point2d>, bool> laWc = g => dauWc.Any(p => TrongDaGiac(g, p));
            List<List<Point2d>> kq = con.Select(ccw).ToList();
            List<List<Point2d>> dai = mat.Where(g => !con.Contains(g) && Math.Abs(DienTichDaGiac(g)) * m * m <= 6 && !laWc(g)).Select(ccw).ToList();
            // phần cạnh [p, q] có nét thật chồng lên / có hộp ký hiệu cửa chiếu lên
            Func<Point2d, Point2d, double> phuNet = (p, q) =>
            {
                Vector2d d = q - p; double L = d.Length; d = d / L;
                List<double[]> ds = new List<double[]>();
                foreach (Point2d[] s in doan)
                {
                    if (CachDoanVoHan(p, d, s[0]) > tol * 5 || CachDoanVoHan(p, d, s[1]) > tol * 5) continue;
                    double a = (s[0] - p).DotProduct(d), b = (s[1] - p).DotProduct(d);
                    double a0 = Math.Max(0, Math.Min(a, b)), a1 = Math.Min(L, Math.Max(a, b));
                    if (a1 > a0) ds.Add(new[] { a0, a1 });
                }
                return HopKhoang(ds);
            };
            Func<Point2d, Point2d, double> phuCua = (p, q) =>
            {
                if (cua == null) return 0;
                Vector2d d = q - p; double L = d.Length; d = d / L;
                List<double[]> ds = new List<double[]>();
                foreach (Point2d[] h in cua)
                {
                    if (!CatHop(p, q, h, tol * 25)) continue;
                    double[] tg = { (h[0] - p).DotProduct(d), (new Point2d(h[1].X, h[0].Y) - p).DotProduct(d), (new Point2d(h[0].X, h[1].Y) - p).DotProduct(d), (h[1] - p).DotProduct(d) };
                    double a0 = Math.Max(0, tg.Min()), a1 = Math.Min(L, tg.Max());
                    if (a1 > a0) ds.Add(new[] { a0, a1 });
                }
                return HopKhoang(ds);
            };
            for (int vong = 0; vong < 30; vong++)
            {
                bool doi = false;
                for (int i = 0; i < kq.Count && !doi; i++)
                {
                    List<Point2d> c = kq[i];
                    if (laWc(c)) continue;
                    for (int e = 0; e < c.Count && !doi; e++)
                    {
                        Point2d p = c[e], q = c[(e + 1) % c.Count];
                        double L = p.GetDistanceTo(q);
                        if (L * m < 0.5) continue;
                        Vector2d d = (q - p) / L;
                        double e0 = c.Min(z => (z - p).DotProduct(d)), e1 = c.Max(z => (z - p).DotProduct(d));
                        if (L < 0.9 * (e1 - e0)) continue;
                        if (phuNet(p, q) > 0.1 * L || phuCua(p, q) >= 0.5 * L) continue;
                        // mặt bên kia: phòng con kề thẳng TRÊN CẠNH NÀY (≥ 1/2 cạnh), hoặc qua một dải nằm trên cạnh này (≤ 0,35 m bề dày tường hai nét)
                        int chon = -1; List<Point2d> moi = null;
                        for (int j = 0; j < kq.Count; j++)
                        {
                            if (j == i || laWc(kq[j]) || KeCanh(kq[j], p, q, 0, tol * 5) < 0.5 * L) continue;
                            List<Point2d> g = GopHai(kq[j], c, doan, tol);
                            if (g != null && (chon < 0 || Math.Abs(DienTichDaGiac(kq[j])) > Math.Abs(DienTichDaGiac(kq[chon])))) { chon = j; moi = g; }
                        }
                        int dChon = -1;
                        if (chon < 0)
                            for (int k = 0; k < dai.Count && chon < 0; k++)
                            {
                                if (KeCanh(dai[k], p, q, 0, tol * 5) < 0.5 * L) continue;
                                List<Point2d> c1 = GopHai(dai[k], c, doan, tol);
                                if (c1 == null) continue;
                                dChon = k;
                                for (int j = 0; j < kq.Count; j++)
                                {
                                    if (j == i || laWc(kq[j]) || KeCanh(kq[j], p, q, tol * 5, 0.35 / m) < 0.5 * L) continue;
                                    List<Point2d> g = GopHai(kq[j], c1, doan, tol);
                                    if (g != null && (chon < 0 || Math.Abs(DienTichDaGiac(kq[j])) > Math.Abs(DienTichDaGiac(kq[chon])))) { chon = j; moi = g; }
                                }
                                // dải cụt (không thông tiếp phòng nào) rộng TB ≥ 0,3 m: phần còn lại của phòng, gộp vào mặt; dải mỏng hơn là khe lớp trát / mép nét, bỏ qua
                                if (chon < 0)
                                {
                                    dChon = -1;
                                    double ad = Math.Abs(DienTichDaGiac(dai[k])), pd = 0;
                                    for (int z = 0; z < dai[k].Count; z++) pd += dai[k][z].GetDistanceTo(dai[k][(z + 1) % dai[k].Count]);
                                    if (pd <= 0 || 2 * ad / pd * m < 0.3) continue;
                                    kq[i] = c1; dai.RemoveAt(k); soGop++; doi = true; break;
                                }
                            }
                        if (doi) break;
                        if (chon < 0) continue;
                        if (dChon >= 0) dai.RemoveAt(dChon);
                        kq[chon] = moi; kq.RemoveAt(i); soGop++; doi = true;
                    }
                }
                if (!doi) break;
            }
            return kq;
        }

        static double CachDoanVoHan(Point2d p, Vector2d d, Point2d x) { Vector2d r = x - p; return Math.Abs(d.X * r.Y - d.Y * r.X); }

        /// Phần cạnh [p, q] (chiếu lên) mà đa giác g có cạnh song song nằm cách đường pq từ dMin tới dMax.
        static double KeCanh(List<Point2d> g, Point2d p, Point2d q, double dMin, double dMax)
        {
            Vector2d d = q - p; double L = d.Length; d = d / L;
            List<double[]> ds = new List<double[]>();
            for (int i = 0; i < g.Count; i++)
            {
                Point2d a = g[i], b = g[(i + 1) % g.Count];
                Vector2d v = b - a;
                if (v.Length < 1e-9 || Math.Abs(d.X * v.Y - d.Y * v.X) > 0.01 * v.Length) continue;
                double k = CachDoanVoHan(p, d, a);
                if (k < dMin || k > dMax) continue;
                double t0 = (a - p).DotProduct(d), t1 = (b - p).DotProduct(d);
                double a0 = Math.Max(0, Math.Min(t0, t1)), a1 = Math.Min(L, Math.Max(t0, t1));
                if (a1 > a0) ds.Add(new[] { a0, a1 });
            }
            return HopKhoang(ds);
        }

        static double HopKhoang(List<double[]> ds)
        {
            double tong = 0, den = double.MinValue;
            foreach (double[] k in ds.OrderBy(k => k[0])) { double s0 = Math.Max(k[0], den); if (k[1] > s0) { tong += k[1] - s0; den = k[1]; } }
            return tong;
        }

        /// Đọc một lần mọi đối tượng có thể là tường trong không gian hiện hành, kèm hộp bao.
        static void DocDs(NenVung n)
        {
            BlockTableRecord ms = (BlockTableRecord)n.Tr.GetObject(n.Db.CurrentSpaceId, OpenMode.ForRead);
            foreach (ObjectId id in ms)
            {
                Entity e = n.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !e.Visible) continue;
                int lo = LoaiLop(n, e.LayerId);
                if (lo < 0 || (lo == 0 && !(e is BlockReference))) continue; // block trên layer bỏ vẫn đọc: nét tường bên trong (ThuNet)
                if (!(e is Curve || e is Hatch || e is BlockReference || (e is Mline && lo == 2)) || e is Table || e is Xline || e is Ray) continue;
                Extents3d? hb = HopBao(e);
                if (!hb.HasValue && !KhongHop(e)) continue;
                Extents3d x = hb ?? new Extents3d(new Point3d(-1e12, -1e12, 0), new Point3d(1e12, 1e12, 0)); // không có hộp: luôn đọc
                n.Ds.Add(new KeyValuePair<ObjectId, Extents3d>(id, x));
                if (n.ToanBo.HasValue) { Extents3d t = n.ToanBo.Value; t.AddExtents(x); n.ToanBo = t; } else n.ToanBo = x;
            }
        }

        static double DienTichDaGiac(List<Point2d> d)
        {
            double s = 0;
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++) s += (d[j].X - d[i].X) * (d[j].Y + d[i].Y);
            return s / 2; // dương khi đi ngược chiều kim đồng hồ
        }

        static int[] SapX(List<Point2d[]> ds)
        {
            return Enumerable.Range(0, ds.Count).OrderBy(i => Math.Min(ds[i][0].X, ds[i][1].X)).ToArray();
        }

        static void TrenDoan(Point2d a, Point2d b, Point2d q, double tol, List<double> tham)
        {
            Vector2d r = b - a;
            double t = r.DotProduct(q - a) / r.DotProduct(r);
            if (t > 0 && t < 1 && (a + r * t).GetDistanceTo(q) <= tol) tham.Add(t);
        }

        /// Mặt kín nhỏ nhất (ngược chiều kim đồng hồ) chứa p dựng từ các đoạn. null nếu p ở ngoài mọi mặt kín.
        static List<Point2d> MatChua(List<Point2d[]> doan0, Point2d p, double tol, double ho)
        {
            List<Point2d> tot = null;
            double dtTot = double.MaxValue;
            foreach (List<Point2d> v in CacMat(doan0, tol, ho))
            {
                double dt = DienTichDaGiac(v);
                if (dt < dtTot && TrongDaGiac(v, p)) { tot = v; dtTot = dt; }
            }
            return tot == null ? null : BoThangHang(tot, tol);
        }

        /// Hatch gạch chéo tường ĐÃ NỔ thành nét (Karaoke 123 khung 4, 21/11: 3409 nét 45° dài ≈ 0,28 m cách 90 mm trong dải tường): mẩu của cùng một
        /// đường gạch ở hai bức tường thẳng hàng nhau, bước khép khe nối ngang góc phòng (≤ 3 m luôn khép; tới 6 m nhờ mẩu kề hở cùng chỗ như tường 2 nét)
        /// -> vùng có cạnh chéo 4–6 m cắt phòng. Bỏ khỏi lưới nét: mẩu ≤ 0,8 m lệch trục tường chính ≥ 10°, có mẩu song song kề CẢ HAI bên (cách ≤ 0,25 m,
        /// tâm cách ≤ 0,8 m), cùng hướng ≥ 20 mẩu như thế. Nắp đầu tường (theo trục chính) và cặp góc vát tường 2 nét (kề một bên) giữ lại.
        static List<Point2d[]> BoHatchNo(List<Point2d[]> doan, double tol)
        {
            double ngan = tol * 400, ke = tol * 125; // 0,8 m; 0,25 m (tol = 2 mm)
            double[] truc = new double[90];
            foreach (Point2d[] s in doan)
            {
                double L = s[0].GetDistanceTo(s[1]);
                if (L >= tol * 500) truc[((int)Math.Floor(Math.Atan2(s[1].Y - s[0].Y, s[1].X - s[0].X) * 180 / Math.PI) % 90 + 90) % 90] += L;
            }
            int tc = Array.IndexOf(truc, truc.Max());
            Dictionary<int, List<int>> ho = new Dictionary<int, List<int>>(); // hướng (độ, mod 180) -> chỉ số mẩu ngắn lệch trục
            for (int i = 0; i < doan.Count; i++)
            {
                double L = doan[i][0].GetDistanceTo(doan[i][1]);
                if (L > ngan || L < tol) continue;
                double g = (Math.Atan2(doan[i][1].Y - doan[i][0].Y, doan[i][1].X - doan[i][0].X) * 180 / Math.PI + 360) % 180;
                double lech = ((g - tc) % 90 + 90) % 90;
                if (Math.Min(lech, 90 - lech) < 10) continue;
                int k = (int)Math.Round(g) % 180;
                List<int> ds;
                if (!ho.TryGetValue(k, out ds)) ho[k] = ds = new List<int>();
                ds.Add(i);
            }
            HashSet<int> bo = new HashSet<int>();
            foreach (List<int> ds in ho.Values)
            {
                if (ds.Count < 20) continue;
                Dictionary<long, List<int>> luoi = new Dictionary<long, List<int>>();
                Func<Point2d, long> o = p => ((long)Math.Floor(p.X / ngan) << 32) ^ (long)(uint)Math.Floor(p.Y / ngan);
                Func<int, Point2d> tam = i => new Point2d((doan[i][0].X + doan[i][1].X) / 2, (doan[i][0].Y + doan[i][1].Y) / 2);
                foreach (int i in ds)
                {
                    List<int> c;
                    long ko = o(tam(i));
                    if (!luoi.TryGetValue(ko, out c)) luoi[ko] = c = new List<int>();
                    c.Add(i);
                }
                List<int> hai = new List<int>();
                foreach (int i in ds)
                {
                    Point2d m = tam(i);
                    Vector2d n = (doan[i][1] - doan[i][0]).GetNormal().GetPerpendicularVector();
                    bool trai = false, phai = false;
                    for (int dx = -1; dx <= 1 && !(trai && phai); dx++)
                        for (int dy = -1; dy <= 1 && !(trai && phai); dy++)
                        {
                            List<int> c;
                            if (!luoi.TryGetValue(o(new Point2d(m.X + dx * ngan, m.Y + dy * ngan)), out c)) continue;
                            foreach (int j in c)
                            {
                                if (j == i || tam(j).GetDistanceTo(m) > ngan) continue;
                                double d = (tam(j) - doan[i][0]).DotProduct(n);
                                if (d > tol && d <= ke) trai = true;
                                else if (d < -tol && d >= -ke) phai = true;
                            }
                        }
                    if (trai && phai) hai.Add(i);
                }
                if (hai.Count >= 20) bo.UnionWith(hai);
            }
            if (bo.Count == 0) return doan;
            return doan.Where((s, i) => !bo.Contains(i)).ToList();
        }

        /// Mọi mặt kín (ngược chiều kim đồng hồ, diện tích dương, chưa bỏ đỉnh thẳng hàng) dựng từ các đoạn.
        /// khongNoi: đoạn không dùng để khép khe ở bước 1, 1b (nét cột, TachCot); vẫn dựng mặt như nét thường.
        /// khepVach > 0 (chỉ PCCC_RAI quét chọn, người dùng 30/11 "khi rải vùng báo cháy thì tách 2 vùng"): đầu tự do có nắp của vách / tường 2 nét, khe theo
        /// phương vách tới mặt tường đối diện ≤ khepVach (cỡ ô cửa đi KHE_VACH_M), không cần ký hiệu cửa: khép như ô cửa (bước 1b). Diện tích phòng thì không khép.
        /// thang: hộp ký hiệu thang bộ [min, max]; đầu vách trong / sát hộp (≤ 0,6 m) là tường giữa hai vế thang, khe là chiếu nghỉ: không khép.
        static List<List<Point2d>> CacMat(List<Point2d[]> doan0, double tol, double ho, List<Point2d[]> cua = null, double hoCua = 0, HashSet<Point2d[]> khongNoi = null, double khepVach = 0,
            List<Point2d[]> thang = null, List<Point2d[]> netCua = null, bool chiDung = false)
        {
            // chiDung (KhoiCung.cs, luật 12/12): cạnh khối cứng + cầu khép đã đủ, chỉ cắt đoạn và đi mặt; bỏ lọc hatch nổ và mọi bước khép khe 1–1d.
            List<Point2d[]> doan = chiDung ? new List<Point2d[]>(doan0) : new List<Point2d[]>(BoHatchNo(doan0, tol));
            double tolTh = tol * 5; // lệch khỏi đường thẳng vẫn coi là thẳng hàng (10 mm)
            if (chiDung) goto dungMat;
            // Review 20/11 (CHẶN 1): nét cột thẳng hàng với nét tường thường (cột đứng trong tường; cửa cuốn để trống giữa hai cột) vẫn khép khe như
            // trước L1: nét tường thẳng hàng phải chạm nét cột (cách ≤ 50 mm). Nét cột không chạm tường thẳng hàng nào (cột giữa lòng xưởng, ô giả
            // Quyết Thắng; tường thẳng hàng ở xa không tính) mới không khép. shortcut: chỉ xét nét ngang / dọc; nét cột xiên vẫn không khép khe.
            if (khongNoi != null && khongNoi.Count > 0)
            {
                // toạ độ y (x) / tolTh của nét tường ngang (dọc) -> các khoảng [đầu, cuối] theo phương nét
                Dictionary<long, List<double[]>> ngang = new Dictionary<long, List<double[]>>(), doc = new Dictionary<long, List<double[]>>();
                Action<Dictionary<long, List<double[]>>, double, double, double> them = (h, v, a0, a1) =>
                {
                    long k = (long)Math.Round(v / tolTh);
                    List<double[]> ds;
                    if (!h.TryGetValue(k, out ds)) h[k] = ds = new List<double[]>();
                    ds.Add(new[] { Math.Min(a0, a1), Math.Max(a0, a1) });
                };
                Func<Dictionary<long, List<double[]>>, double, double, double, bool> cham = (h, v, a0, a1) =>
                {
                    long k = (long)Math.Round(v / tolTh);
                    double x0 = Math.Min(a0, a1) - tolTh * 5, x1 = Math.Max(a0, a1) + tolTh * 5;
                    for (long q = k - 1; q <= k + 1; q++)
                    {
                        List<double[]> ds;
                        if (h.TryGetValue(q, out ds) && ds.Any(r => r[0] <= x1 && r[1] >= x0)) return true;
                    }
                    return false;
                };
                foreach (Point2d[] s in doan)
                {
                    if (khongNoi.Contains(s)) continue;
                    if (Math.Abs(s[0].Y - s[1].Y) <= tol) them(ngang, (s[0].Y + s[1].Y) / 2, s[0].X, s[1].X);
                    else if (Math.Abs(s[0].X - s[1].X) <= tol) them(doc, (s[0].X + s[1].X) / 2, s[0].Y, s[1].Y);
                }
                khongNoi = new HashSet<Point2d[]>(khongNoi.Where(s => !(Math.Abs(s[0].Y - s[1].Y) <= tol && cham(ngang, (s[0].Y + s[1].Y) / 2, s[0].X, s[1].X))
                    && !(Math.Abs(s[0].X - s[1].X) <= tol && cham(doc, (s[0].X + s[1].X) / 2, s[0].Y, s[1].Y))));
            }

            // 1. Nối khe giữa hai đoạn thẳng hàng (ô cửa giữa hai má tường, cột chỉ có hatch): cầu nối là cạnh như tường. Khe ≤ ho: luôn nối.
            //    Khe ho..hoCua (người dùng chốt 14/11 "cứ có cửa mình khép lại 1 vùng"): chỉ khe GẦN NHẤT ở cả hai đầu đoạn, và khe có ký hiệu cửa (cua)
            //    hoặc là ô cửa trên tường hai nét (nét song song cũng hở đúng chỗ đó, như cửa cuốn xưởng vẽ để trống).
            double hoMax = Math.Max(ho, hoCua);
            int[] tt = SapX(doan);
            List<Point2d[]> cau = new List<Point2d[]>();
            Dictionary<int, double> ganNhat = new Dictionary<int, double>(); // đầu đoạn (2 x chỉ số, +1 = đầu cuối) -> khe thẳng hàng ngắn nhất từ đầu đó
            List<KeyValuePair<int[], Point2d[]>> xa = new List<KeyValuePair<int[], Point2d[]>>();
            Action<int, double> ghi = (k, g) => { double c0; if (!ganNhat.TryGetValue(k, out c0) || g < c0) ganNhat[k] = g; };
            // Review 20/11 (CHẶN 1): khe có đầu là nét cột (khongNoi) không khép, chỉ làm "khe song đôi" cho khe tường thường (cửa cuốn để trống:
            // khe mặt ngoài thẳng hàng tường + khe mặt trong cột).
            List<Point2d[]> capCot = new List<Point2d[]>();
            // Người dùng 28/11 (TESTVUNGBCHAY lửng trục 4/A–B, phòng trống chẻ đôi): NẮP ĐẦU của thân tường vuông góc với khe (hai đầu nắp nối nét vuông góc
            // đi CÙNG phía, nét dài nhất ≥ 1,5 lần nắp và > 1,2 m; không có nét nối thẳng tiếp) không làm "tường thẳng hàng" để khép khe: nắp tường ngoài trục A và cạnh
            // 0,66 m đầu tường ngang trục 4 thẳng hàng cách 2,9 m bị khép như ô cửa. Cửa thật khép theo phương thân tường (mặt tường hai má thẳng hàng).
            // Chỉ bỏ khe ≥ 0,6 m mà CẢ HAI đầu là nắp: một đầu là mặt tường / cột thì vẫn khép (lửng trục 6: nắp tường ngang – mặt trụ 2,4 m là ranh phòng thật;
            // khe 0,1 m dưới đầu tường cụt là nét vẽ hụt).
            HashSet<int> napDau = new HashSet<int>();
            {
                LuoiDoan ln = new LuoiDoan(doan, tol * 250);
                double rn = tol * 1.5;
                for (int i = 0; i < doan.Count; i++)
                {
                    Point2d a = doan[i][0], b = doan[i][1];
                    Vector2d u = b - a;
                    double L = u.Length;
                    if (L < tol * 25 || L > tol * 500) continue;
                    u = u / L;
                    int phia = 0;
                    double dai = 0;
                    bool hong = false;
                    foreach (Point2d p in new[] { a, b })
                    {
                        int so = 0;
                        foreach (int j in ln.Tim(p.X - rn, p.Y - rn, p.X + rn, p.Y + rn))
                        {
                            if (j == i) continue;
                            Point2d[] s = doan[j];
                            Point2d xt = s[0].GetDistanceTo(p) <= rn ? s[1] : s[1].GetDistanceTo(p) <= rn ? s[0] : p;
                            if (xt == p) { if (CachDoan(s, p) <= rn) hong = true; continue; } // chạm giữa nét
                            Vector2d v = xt - p;
                            double Lv = v.Length, cheo = (u.X * v.Y - u.Y * v.X) / Lv;
                            if (Math.Abs(cheo) < 0.01 && v.DotProduct((p == a ? b : a) - p) > 0) continue; // nét trùng (biên hatch tường) chồng lên nắp
                            if (Math.Abs(cheo) < 0.99) { hong = true; continue; } // nét nối thẳng tiếp hoặc xiên: không phải nắp
                            int ph = Math.Sign(cheo);
                            if (phia != 0 && ph != phia) hong = true;
                            phia = ph; so++;
                            dai = Math.Max(dai, Lv);
                        }
                        if (so == 0) hong = true;
                    }
                    // thân dài hơn cỡ cột (> 1,2 m): mặt cột 200 x 500 (trường học khung 6, cầu mặt trong hai cột qua dải cửa sổ) không phải nắp.
                    // shortcut: má cửa đi ngắn (đầu tường 0,2–0,6 m) không tính nắp: hai cửa đối nhau qua sảnh (TESTVUNGBCHAY tầng 1 trục 4–5) vẫn bị khép ngang
                    // sảnh; thử nhận má theo hộp cung cánh thì sảnh thang bộ lửng nuốt chiếu nghỉ (28/11) -> bỏ, chỉ báo sanh_thang_bo_vun (Rai.cs).
                    if (!hong && dai >= 1.5 * L && dai > tol * 600) napDau.Add(i);
                }
            }
            for (int ii = 0; ii < tt.Length; ii++)
            {
                if ((ii & 1023) == 0) KiemEsc();
                int i = tt[ii];
                bool cotI = khongNoi != null && khongNoi.Contains(doan[i]);
                Point2d a = doan[i][0], b = doan[i][1];
                double xMax = Math.Max(a.X, b.X), yMin = Math.Min(a.Y, b.Y), yMax = Math.Max(a.Y, b.Y);
                Vector2d u = b - a;
                double L = u.Length;
                u = u / L;
                for (int jj = ii + 1; jj < tt.Length; jj++)
                {
                    int j = tt[jj];
                    Point2d c = doan[j][0], d = doan[j][1];
                    if (Math.Min(c.X, d.X) > xMax + hoMax) break;
                    if (Math.Min(c.Y, d.Y) > yMax + hoMax || Math.Max(c.Y, d.Y) < yMin - hoMax) continue;
                    bool laCot = cotI || (khongNoi != null && khongNoi.Contains(doan[j]));
                    Vector2d v = d - c;
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) continue;
                    if (Math.Abs(u.X * (c.Y - a.Y) - u.Y * (c.X - a.X)) > tolTh || Math.Abs(u.X * (d.Y - a.Y) - u.Y * (d.X - a.X)) > tolTh) continue;
                    double sc = u.DotProduct(c - a), sd = u.DotProduct(d - a);
                    double sMin = Math.Min(sc, sd), sMax = Math.Max(sc, sd);
                    int jMin = 2 * j + (sc < sd ? 0 : 1), jMax = 2 * j + (sc < sd ? 1 : 0); // đầu của j ở phía tham số nhỏ / lớn (theo hướng của i)
                    Point2d qMin = sc < sd ? c : d, qMax = sc < sd ? d : c;
                    if (laCot)
                    {
                        if (sMin - L > tol) capCot.Add(new[] { b, qMin });
                        else if (-sMax > tol) capCot.Add(new[] { qMax, a });
                        continue;
                    }
                    if (sMin > L - tol) // j nằm sau b
                    {
                        double g = sMin - L;
                        ghi(2 * i + 1, g); ghi(jMin, g);
                        if (g > tol) xa.Add(new KeyValuePair<int[], Point2d[]>(new[] { 2 * i + 1, jMin }, new[] { b, qMin }));
                    }
                    else if (sMax < tol) // j nằm trước a
                    {
                        double g = -sMax;
                        ghi(2 * i, g); ghi(jMax, g);
                        if (g > tol) xa.Add(new KeyValuePair<int[], Point2d[]>(new[] { 2 * i, jMax }, new[] { qMax, a }));
                    }
                    else
                    {
                        // Chồng nhau: đầu nằm trong đoạn kia không phải đầu hở.
                        if (sMax > L) ghi(2 * i + 1, 0);
                        if (sMin < 0) ghi(2 * i, 0);
                        if (sMax < L) ghi(jMax, 0);
                        if (sMin > 0) ghi(jMin, 0);
                    }
                }
            }
            // Người dùng 17/11 (file KOCHAM): khe 11 m từ góc lõi ra mặt dựng chạm cung nắp bồn cầu / cửa ở đầu khe bị khép, cắt văn phòng.
            // Hộp cửa phải phủ ≥ 25 % chiều dài khe (cửa nằm TRONG khe), không chỉ chạm một đầu.
            Func<Point2d, Point2d, Point2d[], double, bool> cuaTrong = (a, b, h, noi) =>
            {
                double L = a.GetDistanceTo(b);
                if (L < tol || !CatHop(a, b, h, noi)) return false;
                Vector2d u = (b - a) / L;
                double[] s = { u.DotProduct(h[0] - a), u.DotProduct(new Point2d(h[1].X, h[0].Y) - a), u.DotProduct(h[1] - a), u.DotProduct(new Point2d(h[0].X, h[1].Y) - a) };
                return Math.Min(s.Max(), L) - Math.Max(s.Min(), 0) >= 0.25 * L;
            };
            // Sửa vòng 1 (soát 01/12 S5, khung 7 T2 căn 17,41): hộp ký hiệu cửa gồm cả cung cánh với vào phòng 0,9 m nên cắt cả khe 4 m song song giữa hai
            // hộp gen, 0,4 m trong phòng (hộp phủ 27 % khe): khe đó bị khép như ô cửa, vùng căn hụt dải 3,7 x 0,4 m. Một cửa thuộc khe nó phủ gần trọn: hộp
            // phủ < 80 % khe mà có khe khác song song hộp phủ ≥ 80 % (ô cửa thật 1,1 m trên mặt tường căn) thì cửa không thuộc khe này. Ngưỡng 80 % (không
            // phải 50 %): tiền phòng căn [858398,-218665] khung 7 T2 khe 1,6 m chỉ rộng hơn hộp cửa chút ít (hộp phủ 71 %) vẫn hụt dải 1,6 x 0,4 m.
            Func<Point2d, Point2d, Point2d[], double> phuCua = (a, b, h) =>
            {
                double L = a.GetDistanceTo(b);
                if (L < tol) return 0;
                Vector2d u = (b - a) / L;
                double[] s = { u.DotProduct(h[0] - a), u.DotProduct(new Point2d(h[1].X, h[0].Y) - a), u.DotProduct(h[1] - a), u.DotProduct(new Point2d(h[0].X, h[1].Y) - a) };
                return Math.Max(0, Math.Min(s.Max(), L) - Math.Max(s.Min(), 0)) / L;
            };
            Func<Point2d, Point2d, Point2d[], double, bool> cuaCuaKhe = (a, b, h, noi) =>
            {
                if (!cuaTrong(a, b, h, noi)) return false;
                if (phuCua(a, b, h) >= 0.8) return true;
                Vector2d u = (b - a).GetNormal(), n = u.GetPerpendicularVector();
                // chỉ khi khe chạy qua LÒNG hộp (cách cả hai mép hộp song song khe ≥ 0,3 m: vùng cung cánh, không phải ô cửa trên mặt tường). Hộp cửa đi
                // đôi / cửa trượt mỏng 0,2 m nằm trên mặt tường (khung 6 lớp học: 2 cửa mỗi phủ 28-48 % khe 7,7 m dọc hành lang) vẫn khép khe như cũ.
                double[] sn = { n.DotProduct(h[0] - a), n.DotProduct(new Point2d(h[1].X, h[0].Y) - a), n.DotProduct(h[1] - a), n.DotProduct(new Point2d(h[0].X, h[1].Y) - a) };
                if (Math.Min(sn.Max(), -sn.Min()) < tol * 150) return true;
                return !xa.Any(kv =>
                {
                    Point2d p = kv.Value[0], q = kv.Value[1];
                    if ((p.GetDistanceTo(a) <= tol && q.GetDistanceTo(b) <= tol) || (p.GetDistanceTo(b) <= tol && q.GetDistanceTo(a) <= tol)) return false;
                    Vector2d w = q - p;
                    // khe kia cách > 0,3 m (ngoài bề dày tường): hai mặt của cùng một ô cửa trên tường 2 nét (khung 7 cửa sổ trượt tường ngoài, khe mặt
                    // trong dài hơn ô vì nét khung cửa không là tường) vẫn chung cửa như cũ
                    return w.Length > tol && Math.Abs(u.X * w.Y - u.Y * w.X) <= 0.01 * w.Length && CachDoanVoHan(a, u, p) > tol * 150 && CatHop(p, q, h, noi) && phuCua(p, q, h) >= 0.8;
                });
            };
            Func<Point2d, Point2d, Point2d[], bool> cuaTrongKhe = (a, b, h) => cuaCuaKhe(a, b, h, tol * 150);
            // P3 02/12 (truonghoc.dxf, DXF nổ block: cửa đôi 1,0 m + cửa sổ 3,1 m trên N_THAY3 thẳng hàng mặt tường; ngưỡng 1,4 m hai mặt cửa ra ngoài):
            // nét ô cửa = nét layer thường (netCua) dài ≥ 0,3 m, song song khe, nằm trên đường khe (≤ 10 mm), không thuộc nhóm bậc (≥ 2 nét song song
            // khác cách 0,18–0,72 m chồng ≥ 80 %: bậc / thang, việc của L8). Hợp (hộp cửa ∪ nét ô cửa) phủ ≥ 80 % khe = bằng chứng ô cửa. Chỉ tính khi có
            // ít nhất một nét ô cửa (khe chỉ có hộp cửa giữ luật cũ). Nét không vào tập dựng mặt (không coi cửa sổ là tường: nét lam xiên S11 / N1 giữ nguyên).
            List<Point2d[]> oCua = netCua == null ? new List<Point2d[]>() : netCua.Where(s => s[0].GetDistanceTo(s[1]) >= tol * 150).ToList();
            LuoiDoan luoiOC = oCua.Count > 0 ? new LuoiDoan(oCua, tol * 250) : null;
            Dictionary<int, bool> bacOC = new Dictionary<int, bool>();
            Func<int, bool> laBac = i =>
            {
                bool kq;
                if (bacOC.TryGetValue(i, out kq)) return kq;
                Point2d[] s = oCua[i];
                double L = s[0].GetDistanceTo(s[1]), r = tol * 360;
                Vector2d u = (s[1] - s[0]) / L, w = u.GetPerpendicularVector();
                // bậc = bước đều: có nét ở d (0,18–0,37 m) và nét ở 2d hoặc −d (± 40 mm). Khung cửa sổ (nét cách 170 / 185 / 200 mm cùng một phía)
                // không phải bậc (truonghoc phòng học: cửa sổ 3,1 m y 51172 + khung kính y 51342 / 51357 / 51372).
                List<double> ds = new List<double>();
                foreach (int j in luoiOC.Tim(Math.Min(s[0].X, s[1].X) - 2 * r, Math.Min(s[0].Y, s[1].Y) - 2 * r, Math.Max(s[0].X, s[1].X) + 2 * r, Math.Max(s[0].Y, s[1].Y) + 2 * r))
                {
                    if (j == i) continue;
                    Point2d[] t = oCua[j];
                    Vector2d v = t[1] - t[0];
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) continue;
                    double d0 = w.DotProduct(t[0] - s[0]), d1 = w.DotProduct(t[1] - s[0]);
                    if (Math.Abs(d0 - d1) > tolTh || Math.Abs(d0) < tol * 90 || Math.Abs(d0) > 2 * r + tol * 20) continue;
                    double a0 = u.DotProduct(t[0] - s[0]), a1 = u.DotProduct(t[1] - s[0]);
                    double chong = Math.Min(Math.Max(a0, a1), L) - Math.Max(Math.Min(a0, a1), 0);
                    if (chong >= 0.8 * Math.Min(L, v.Length)) ds.Add(d0);
                }
                double dB = tol * 20;
                return bacOC[i] = ds.Any(d => Math.Abs(d) <= r + dB && ds.Any(e => Math.Abs(e - 2 * d) <= dB || Math.Abs(e + d) <= dB));
            };
            Func<Point2d, Point2d, double> phuO = (a, b) =>
            {
                double L = a.GetDistanceTo(b);
                if (luoiOC == null || L < tol * 150) return 0;
                Vector2d u = (b - a) / L, w = u.GetPerpendicularVector();
                List<double[]> kh = new List<double[]>();
                foreach (int j in luoiOC.Tim(Math.Min(a.X, b.X) - tolTh, Math.Min(a.Y, b.Y) - tolTh, Math.Max(a.X, b.X) + tolTh, Math.Max(a.Y, b.Y) + tolTh))
                {
                    Point2d[] t = oCua[j];
                    Vector2d v = t[1] - t[0];
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) continue;
                    if (Math.Abs(w.DotProduct(t[0] - a)) > tolTh || Math.Abs(w.DotProduct(t[1] - a)) > tolTh) continue;
                    double s0 = Math.Max(Math.Min(u.DotProduct(t[0] - a), u.DotProduct(t[1] - a)), 0), s1 = Math.Min(Math.Max(u.DotProduct(t[0] - a), u.DotProduct(t[1] - a)), L);
                    if (s1 - s0 > tol && !laBac(j)) kh.Add(new[] { s0, s1 });
                }
                if (kh.Count == 0) return 0;
                // Không có cửa đi: ô cửa sổ / cửa kính trong lòng tường (truonghoc 78,31: nét ngưỡng 1,4 m trên CẢ hai mặt tường + khung kính giữa) =
                // nét phủ ≥ 80 % khe VÀ ≥ 80 % một đường song song cách 50–350 mm (mặt kia của tường). Dải lam / lô gia một mặt (S11, N1) không đủ.
                Func<List<double[]>, double> hop = ds0 =>
                {
                    double tong0 = 0, den0 = double.MinValue;
                    foreach (double[] k in ds0.OrderBy(k => k[0])) { double c0 = Math.Max(k[0], den0); if (k[1] > c0) tong0 += k[1] - c0; den0 = Math.Max(den0, k[1]); }
                    return tong0 / L;
                };
                if (hop(kh) >= 0.8)
                {
                    double dMax = tol * 175, dMin = tol * 25;
                    Dictionary<long, List<double[]>> mat2 = new Dictionary<long, List<double[]>>();
                    foreach (int j in luoiOC.Tim(Math.Min(a.X, b.X) - dMax, Math.Min(a.Y, b.Y) - dMax, Math.Max(a.X, b.X) + dMax, Math.Max(a.Y, b.Y) + dMax))
                    {
                        Point2d[] t = oCua[j];
                        Vector2d v = t[1] - t[0];
                        if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) continue;
                        double d0 = w.DotProduct(t[0] - a), d1 = w.DotProduct(t[1] - a);
                        if (Math.Abs(d0 - d1) > tolTh || Math.Abs(d0) < dMin || Math.Abs(d0) > dMax) continue;
                        double s0 = Math.Max(Math.Min(u.DotProduct(t[0] - a), u.DotProduct(t[1] - a)), 0), s1 = Math.Min(Math.Max(u.DotProduct(t[0] - a), u.DotProduct(t[1] - a)), L);
                        if (s1 - s0 <= tol || laBac(j)) continue;
                        long key = (long)Math.Round(d0 / tolTh);
                        List<double[]> ds1;
                        if (!mat2.TryGetValue(key, out ds1)) mat2[key] = ds1 = new List<double[]>();
                        ds1.Add(new[] { s0, s1 });
                    }
                    if (mat2.Any(kv2 => hop(kv2.Value.Concat(mat2.Where(m2 => Math.Abs(m2.Key - kv2.Key) == 1).SelectMany(m2 => m2.Value)).ToList()) >= 0.8)) return 1;
                }
                if (cua == null) return 0;
                int nLine = kh.Count;
                foreach (Point2d[] h in cua)
                {
                    // không đòi ≥ 25 % như cuaTrong (cửa đôi 1,0 m / khe 4,1 m = 24 %, phần còn lại là nét ô cửa); hộp cung cánh cách khe tới 0,35 m
                    // (bề dày tường: cánh mở ra hành lang, hộp nằm ở mặt tường bên kia)
                    if (!CatHop(a, b, h, tol * 175)) continue;
                    double[] s = { u.DotProduct(h[0] - a), u.DotProduct(new Point2d(h[1].X, h[0].Y) - a), u.DotProduct(h[1] - a), u.DotProduct(new Point2d(h[0].X, h[1].Y) - a) };
                    kh.Add(new[] { Math.Max(s.Min(), 0), Math.Min(s.Max(), L) });
                }
                // Phải có cửa đi trong khe (GIAN PHÒNG: ranh là tường, vách hoặc cửa đi): khe chỉ có nét cửa sổ / lam (khung 6 dải lam xiên tây S11,
                // lô gia ngoài kính N1: mốc sau) giữ luật cũ.
                if (kh.Count == nLine) return 0;
                double tong = 0, den = double.MinValue;
                foreach (double[] k in kh.OrderBy(k => k[0]))
                {
                    double c0 = Math.Max(k[0], den);
                    if (k[1] > c0) tong += k[1] - c0;
                    den = Math.Max(den, k[1]);
                }
                return tong / L;
            };
            // Karaoke ABC 21/11: tường ngăn hai bên hành lang thẳng hàng -> mặt tường hai bên cùng toạ độ, khe ngang hành lang 1,7 m bị khép như ô cửa,
            // hành lang vỡ 5 vùng. Ở CẢ HAI đầu khe có nét vuông góc chạy liền hai phía (mặt hành lang chạy tiếp qua đầu tường, chữ T) ngay tại đầu khe
            // hoặc cắt ngang khe trong 0,6 m (bề dày tường: khe đi từ mặt hành lang bên này qua tường tới góc phòng bên kia) = khe xuyên không gian liền,
            // không phải ô cửa: không khép, trừ khi có ký hiệu cửa trong khe. Miệng lối đi, sảnh (góc chữ L), má cửa (nắp đầu tường một phía) vẫn khép.
            // Lưới ô 0,5 m dựng khi cần lần đầu (bản vẽ thật: dựng phòng phải < 10 s; ô 3 m trả quá nhiều nét, chậm thêm 0,5 s).
            LuoiDoan luoiT = null;
            Func<LuoiDoan> luoiTT = () => luoiT ?? (luoiT = new LuoiDoan(doan, tol * 250));
            Func<Point2d, Vector2d, bool> coNet = (q, w) => luoiTT().Tim(q.X - tolTh, q.Y - tolTh, q.X + tolTh, q.Y + tolTh).Any(j =>
            {
                Vector2d v = doan[j][1] - doan[j][0];
                return Math.Abs(w.X * v.Y - w.Y * v.X) <= 0.01 * v.Length && CachDoan(doan[j], q) <= tolTh;
            });
            // Karaoke ABC: đầu khe là má cửa phòng (mặt hành lang dừng một phía, phía kia là ô cửa) vẫn tính chạy tiếp: điểm trong hộp ký hiệu cửa nới 0,3 m.
            double nCua = tol * 150;
            Func<Point2d, bool> trongCua = q => cua != null && cua.Any(h => q.X >= h[0].X - nCua && q.X <= h[1].X + nCua && q.Y >= h[0].Y - nCua && q.Y <= h[1].Y + nCua);
            Func<Point2d, Point2d, bool> dauXuyen = (p, q) =>
            {
                // Xét cả 0,6 m SAU đầu khe: đầu khe ở mặt cột lồi (Karaoke: trụ 200 x 100 nhô ra hành lang), mặt hành lang chạy liền ngay sau đó.
                double g = p.GetDistanceTo(q), tm = Math.Min(tol * 300, g - tolTh), ts = tol * 300, dT = tol * 75;
                Vector2d u = (q - p) / g, w = u.GetPerpendicularVector();
                Point2d e = p + u * tm, s0 = p - u * ts;
                foreach (int j in luoiTT().Tim(Math.Min(s0.X, e.X) - tolTh, Math.Min(s0.Y, e.Y) - tolTh, Math.Max(s0.X, e.X) + tolTh, Math.Max(s0.Y, e.Y) + tolTh))
                {
                    Vector2d v = doan[j][1] - doan[j][0];
                    if (Math.Abs(u.DotProduct(v)) > 0.01 * v.Length) continue; // chỉ nét vuông góc với khe
                    double t = u.DotProduct(doan[j][0] - p);
                    if (t < -ts || t > tm) continue;
                    Point2d c = p + u * t;
                    // Chỉ nét CHẠM đường khe (30/11 nhà phố: Tim trả siêu tập theo ô lưới 0,5 m, nét cách khe 100 mm lọt vào khi cùng ô -> kết quả phụ thuộc toạ độ).
                    if (CachDoan(doan[j], c) > tolTh) continue;
                    // Nét chữ T phải chạy ≥ 0,15 m MỖI phía (Quyết Thắng 23/11: mẩu nét 0,2 m hai đầu ô cửa 5,6 m tường xưởng 2 là chữ T giả -> khe không
                    // khép, xưởng 2 không thành mặt: 25 vùng / 57 ĐB còn 12 / 20). Mặt tường hành lang thì dài.
                    if ((coNet(c + w * dT, w) || trongCua(c + w * dT)) && (coNet(c - w * dT, w) || trongCua(c - w * dT))) return true;
                }
                return false;
            };
            // q nằm giữa một nét vuông góc khe q–p (cách hai đầu nét ≥ 50 mm)
            Func<Point2d, Point2d, bool> giuaMat = (q, p) =>
            {
                Vector2d uq = (p - q).GetNormal();
                return luoiTT().Tim(q.X - tolTh, q.Y - tolTh, q.X + tolTh, q.Y + tolTh).Any(j =>
                {
                    Point2d[] t = doan[j];
                    Vector2d v = t[1] - t[0];
                    return Math.Abs(uq.DotProduct(v)) <= 0.01 * v.Length && CachDoan(t, q) <= tolTh && t[0].GetDistanceTo(q) >= tol * 25 && t[1].GetDistanceTo(q) >= tol * 25;
                });
            };
            // Chỉ nối khe GẦN NHẤT ở cả hai đầu (người dùng 16/11: nối mọi đoạn cùng hàng trong 3 m sinh cầu chồng nhau, 23 triệu điểm cắt, dựng phòng 78 s).
            List<Point2d[]> giu = new List<Point2d[]>();
            foreach (KeyValuePair<int[], Point2d[]> kv in xa)
            {
                double g = kv.Value[0].GetDistanceTo(kv.Value[1]);
                if (ganNhat[kv.Key[0]] < g - tol || ganNhat[kv.Key[1]] < g - tol) continue;
                // khe < 0,7 m không phải hành lang; khe > max(ho, 6 m) không cửa vốn không khép: khỏi xét (bản vẽ thật dựng phòng phải < 10 s)
                bool oCuaKhe = g >= tol * 300 && phuO(kv.Value[0], kv.Value[1]) >= 0.8; // P3 02/12: nét ô cửa phủ khe = như ký hiệu cửa
                if (g >= tol * 350 && g <= Math.Max(ho, tol * 3000) && !oCuaKhe && dauXuyen(kv.Value[0], kv.Value[1]) && dauXuyen(kv.Value[1], kv.Value[0]) && !(cua != null && cua.Any(h => cuaCuaKhe(kv.Value[0], kv.Value[1], h, tol * 25)))) continue; // hộp cửa nới 50 mm: cửa vách ngang cách khe 0,2 m (Karaoke x 434170) không tính
                // review 28/11: có ký hiệu cửa trong khe thì vẫn là ô cửa (luật 14/11 "có cửa thì khép"), kể cả khe giữa hai nắp / nắp tới giữa mặt tường
                bool coCua = oCuaKhe || (cua != null && g >= tol * 300 && cua.Any(h => cuaCuaKhe(kv.Value[0], kv.Value[1], h, tol * 25)));
                if (g >= tol * 300 && !coCua && napDau.Contains(kv.Key[0] / 2) && napDau.Contains(kv.Key[1] / 2)) continue; // khe giữa hai nắp đầu tường: không phải ô cửa
                // Người dùng 28/11 (TESTVUNGBCHAY tầng 1 P.104: cột trục 3 trên layer trục nên tường hở đúng chỗ cột; khe 2,8 m từ nắp tường ngoài tới mép một hộp
                // tường nằm chồng trong tường hành lang, phòng chẻ đôi): một đầu là nắp, đầu kia nằm GIỮA một mặt tường vuông góc khe (mặt chạy tiếp ≥ 50 mm cả
                // hai phía) = khe xuyên lòng phòng vuông góc tường, không phải ô cửa.
                if (g >= tol * 300 && !coCua)
                {
                    // đầu khe thuộc đoạn nào (Value không cùng thứ tự Key)
                    int s0 = kv.Key[0] / 2, s1 = kv.Key[1] / 2;
                    bool v0LaS0 = doan[s0][0].GetDistanceTo(kv.Value[0]) <= tol || doan[s0][1].GetDistanceTo(kv.Value[0]) <= tol;
                    Point2d p0 = v0LaS0 ? kv.Value[0] : kv.Value[1], p1 = v0LaS0 ? kv.Value[1] : kv.Value[0];
                    if ((napDau.Contains(s0) && giuaMat(p1, p0)) || (napDau.Contains(s1) && giuaMat(p0, p1))) continue;
                }
                if (g <= ho) cau.Add(kv.Value); else giu.Add(kv.Value);
            }
            // Hai khe song song (tường 2 nét có lỗ mở) chỉ khép khi khe ≤ 6 m: KOCHAM mặt cột mặt dựng thẳng hàng mặt vách lõi, khe 11 m giữa văn phòng bị khép.
            double soDoiMax = tol * 3000;
            foreach (Point2d[] k in giu)
                if ((cua != null && cua.Any(h => cuaTrongKhe(k[0], k[1], h))) || phuO(k[0], k[1]) >= 0.8
                    || (k[0].GetDistanceTo(k[1]) <= soDoiMax && (giu.Any(k2 => k2 != k && SongDoi(k, k2, tol)) || capCot.Any(k2 => SongDoi(k, k2, tol))))) cau.Add(k);
            // Người dùng 27/11 (TESTBCHAY T1 trục 2–3, "chưa kẹp sát mép tường"): đầu tường trên (dừng 50 mm trước mặt tường phải) và má cửa WC
            // thẳng hàng cách 1,5 m bị khép như ô cửa, trong khi mặt tường thật chạy song song ngay cạnh (50 mm) phủ kín khe: vùng hụt một dải 50 mm.
            // Cầu có nét thật song song cách 10–150 mm phủ ≥ 90 % khe, phía bên kia nét đó trong 0,4 m không có cầu song song (ô cửa tường dày:
            // cầu hai mặt tường, cánh cửa vẽ giữa) = khe giả: bỏ cầu, dải hẹp liền vào phòng. Không xét ký hiệu cửa: cung cửa WC mở vào sảnh nằm sát
            // khe giả y như cung ở ô cửa thật (E37); ô cửa thật không có mặt tường liền phủ kín ngay cạnh.
            if (cau.Count > 0)
            {
                double dGia = tol * 75, dDoi = tol * 200;
                Func<Point2d[], Point2d[], Vector2d, Vector2d, double, double[]> chieu = (s, k, u, w, g) =>
                {
                    double s0 = u.DotProduct(s[0] - k[0]), s1 = u.DotProduct(s[1] - k[0]);
                    return new[] { w.DotProduct(s[0] - k[0]), w.DotProduct(s[1] - k[0]), Math.Min(Math.Max(s0, s1), g) - Math.Max(Math.Min(s0, s1), 0) };
                };
                Func<Point2d[], bool> khGia = k =>
                {
                    double g = k[0].GetDistanceTo(k[1]);
                    if (g < tol * 100) return false;
                    Vector2d u = (k[1] - k[0]) / g, w = u.GetPerpendicularVector();
                    double x0 = Math.Min(k[0].X, k[1].X) - dGia, y0 = Math.Min(k[0].Y, k[1].Y) - dGia, x1 = Math.Max(k[0].X, k[1].X) + dGia, y1 = Math.Max(k[0].Y, k[1].Y) + dGia;
                    foreach (int j in luoiTT().Tim(x0, y0, x1, y1))
                    {
                        Point2d[] s = doan[j];
                        Vector2d v = s[1] - s[0];
                        if (v.Length < tol || Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) continue;
                        double[] c = chieu(s, k, u, w, g);
                        if (Math.Abs(c[0] - c[1]) > tolTh || c[2] < 0.9 * g) continue;
                        double d = (c[0] + c[1]) / 2, dau = Math.Sign(d);
                        if (Math.Abs(d) <= tolTh || Math.Abs(d) > dGia) continue;
                        bool doi = cau.Any(k2 =>
                        {
                            if (k2 == k) return false;
                            Vector2d v2 = k2[1] - k2[0];
                            if (Math.Abs(u.X * v2.Y - u.Y * v2.X) > 0.01 * v2.Length) return false;
                            double[] c2 = chieu(k2, k, u, w, g);
                            double d2 = (c2[0] + c2[1]) / 2 * dau;
                            return d2 > Math.Abs(d) && d2 <= Math.Abs(d) + dDoi && c2[2] >= 0.5 * g;
                        });
                        if (!doi) return true;
                    }
                    return false;
                };
                List<Point2d[]> gia = cau.Where(k => khGia(k)).ToList();
                foreach (Point2d[] k in gia) cau.Remove(k);
            }
            // 1b. Khe chữ T có cửa (cửa giữa đầu tường và tường vuông góc / xiên): đầu tường hở, cách hộp cửa ≤ 0,5 m, chiếu thẳng tới nét gần nhất
            //     trong hoCua; tia cắt hộp cửa thì khép.
            if ((cua != null && cua.Count > 0 && hoCua > 0) || khepVach > 0)
            {
                if (cua == null) cua = new List<Point2d[]>();
                HashSet<Point2d> daNoi = new HashSet<Point2d>(cau.SelectMany(k => k));
                LuoiDoan luoi = new LuoiDoan(doan, hoCua / 4);
                double r0 = tol * 1.5;
                // Người dùng 28/11 (TESTVUNGBCHAY lửng, WC sau khu rửa P.M03): đầu tường 2 nét có NẮP (polyline kín) cũng là đầu tường hở: chỉ chạm một nét
                // nắp vuông góc 50–600 mm, đầu kia của nắp chạm mặt tường song song đi cùng phía. Trước đây đầu đó "đã chạm nét khác", ô cửa chữ T 750 mm
                // không khép, phòng nuốt WC.
                // Trả 0: đầu đã chạm nét khác; 1: đầu hở; 2: đầu có nắp (cầu chỉ tới ho = 3 m: trường học khung 6 nắp bậc tường cho cầu 5,5–8,5 m dọc lớp học).
                Func<int, Point2d, Vector2d, int> chiNap = (i, p, u0) =>
                {
                    List<int> ch = luoi.Tim(p.X - r0, p.Y - r0, p.X + r0, p.Y + r0).Where(j => j != i && CachDoan(doan[j], p) <= r0).ToList();
                    if (ch.Count != 1) return ch.Count == 0 ? 1 : 0;
                    Point2d[] s = doan[ch[0]];
                    double Ls = s[0].GetDistanceTo(s[1]);
                    Vector2d w = s[1] - s[0];
                    if (Ls < tol * 25 || Ls > tol * 300 || Math.Abs(u0.DotProduct(w)) > 0.01 * Ls || doan[i][0].GetDistanceTo(doan[i][1]) < Ls) return 0;
                    if (s[0].GetDistanceTo(p) > r0 && s[1].GetDistanceTo(p) > r0) return 0; // chạm giữa nét: chữ T thật
                    Point2d q = s[0].GetDistanceTo(p) <= r0 ? s[1] : s[0];
                    bool lui = false, tien = false; // mặt bên kia đi lùi vào thân tường / đi tiếp qua nắp (bậc đổi bề dày tường, trường học khung 6: không phải đầu tường)
                    foreach (int j in luoi.Tim(q.X - r0, q.Y - r0, q.X + r0, q.Y + r0))
                    {
                        if (j == i || j == ch[0]) continue;
                        Point2d[] t = doan[j];
                        Point2d xt = t[0].GetDistanceTo(q) <= r0 ? t[1] : t[1].GetDistanceTo(q) <= r0 ? t[0] : q;
                        Vector2d v = xt - q;
                        if (v.Length <= tol || Math.Abs(u0.X * v.Y - u0.Y * v.X) > 0.01 * v.Length) { if (CachDoan(t, q) <= r0 && xt == q) tien = true; continue; }
                        if (u0.DotProduct(v) < 0) lui |= v.Length > Ls; else tien = true;
                    }
                    return lui && !tien ? 2 : 0;
                };
                for (int i = 0; i < doan.Count; i++)
                    for (int k = 0; k < 2; k++)
                    {
                        if (k == 0 && (i & 1023) == 0) KiemEsc();
                        if (khongNoi != null && khongNoi.Contains(doan[i])) continue;
                        Point2d p = doan[i][k], q0 = doan[i][1 - k];
                        bool ganCua = hoCua > 0 && cua.Any(h => CatHop(p, p, h, tol * 250));
                        if (daNoi.Contains(p) || (!ganCua && khepVach <= 0)) continue;
                        // không cửa: chỉ đầu vách có nắp, thân dài hơn cỡ cột (> 1,2 m; trụ 0,2 x 0,8 m dưới tường thang E46, gờ ngưỡng cửa 0,9 m Ca 15 không phải vách).
                        // Đầu tường sát ký hiệu thang bộ (nhà phố: tường giữa hai vế thang hở 1 m tới tường ngoài = chiếu nghỉ) không phải vách lửng trong phòng:
                        // khép ở đó tách vế thang thứ hai + lối trước thang khỏi buồng thang (nguyên tắc gian phòng 01/12: chỗ không có tường / cửa thì không chia).
                        // Xét thân + thang TRƯỚC chiNap (bản vẽ thật: chiNap mọi đầu nét làm dựng phòng chậm 1,4 s).
                        if (!ganCua && (doan[i][0].GetDistanceTo(doan[i][1]) <= tol * 600
                            || (thang != null && thang.Any(h => p.X >= h[0].X - tol * 300 && p.X <= h[1].X + tol * 300 && p.Y >= h[0].Y - tol * 300 && p.Y <= h[1].Y + tol * 300)))) continue;
                        int dau = chiNap(i, p, (p - q0).GetNormal());
                        if (dau == 0 || (!ganCua && dau != 2)) continue; // đầu đã chạm nét khác (không phải nắp đầu tường)
                        double hoT = !ganCua ? khepVach : dau == 2 ? Math.Min(ho, hoCua) : hoCua;
                        Vector2d u = (p - q0).GetNormal();
                        Point2d xa0 = p + u * hoT;
                        double tot = double.MaxValue;
                        int jTot = -1;
                        foreach (int js in luoi.Tim(Math.Min(p.X, xa0.X), Math.Min(p.Y, xa0.Y), Math.Max(p.X, xa0.X), Math.Max(p.Y, xa0.Y)))
                        {
                            Point2d[] s = doan[js];
                            Vector2d w = s[1] - s[0];
                            double mau0 = u.X * w.Y - u.Y * w.X;
                            if (Math.Abs(mau0) < 1e-9 * w.Length) continue;
                            Vector2d c0 = s[0] - p;
                            double t = (c0.X * w.Y - c0.Y * w.X) / mau0, r = (c0.X * u.Y - c0.Y * u.X) / mau0;
                            if (t > tol && t <= hoT && r >= -1e-9 && r <= 1 + 1e-9 && t < tot) { tot = t; jTot = js; }
                        }
                        if (tot > hoT) continue;
                        Point2d hit = p + u * tot;
                        if (ganCua ? cua.Any(h => cuaTrongKhe(p, hit, h)) : Math.Abs(u.DotProduct((doan[jTot][1] - doan[jTot][0]).GetNormal())) <= 0.1) cau.Add(new[] { p, hit });
                    }
            }
            doan.AddRange(cau);

            // 1c. Chữ T, góc L hụt tol..5 tol (2–10 mm, nét vẽ không chạm hẳn, hay gặp ở bản vẽ khách): nối đầu hở tới điểm gần nhất của đoạn kia.
            {
                int nd0 = doan.Count;
                int[] t2 = SapX(doan);
                // P3 02/12 (truonghoc lỗ X: khe 20 mm giữa đáy khối cột y 44772 và đỉnh hộp 600 x 800 y 44752, đầu nét là GÓC khối, không phải đầu hở):
                // khoảng 10–30 mm nối khi tia kéo dài của nét từ đầu P (hở hoặc góc) cắt nét kia (PQ cùng phương S, cos ≥ 0,98), nét kia không song song
                // (|sin| ≥ 0,5) và không chạm P. Hai nét song song cách 20–60 mm (vách 2 nét, kính, khung cửa) có PQ vuông góc S, S ∥ T: không nối.
                double tolT = tol * 15;
                double[] dMin = Enumerable.Repeat(double.MaxValue, 2 * nd0).ToArray();
                Point2d[] toi = new Point2d[2 * nd0];
                double[] dTia = Enumerable.Repeat(double.MaxValue, 2 * nd0).ToArray();
                Point2d[] toiTia = new Point2d[2 * nd0];
                Action<int, int> xet = (e, j) =>
                {
                    Point2d p = doan[e / 2][e % 2];
                    Point2d g0 = DiemGan(doan[j], p);
                    double dd = g0.GetDistanceTo(p);
                    if (dd < dMin[e]) { dMin[e] = dd; toi[e] = g0; }
                    if (dd <= tol || dd > tolT || dd >= dTia[e]) return;
                    Vector2d sv = p - doan[e / 2][1 - e % 2], tv = doan[j][1] - doan[j][0];
                    if (sv.Length < tol || tv.Length < tol) return;
                    sv = sv.GetNormal(); tv = tv.GetNormal();
                    if ((g0 - p).GetNormal().DotProduct(sv) >= 0.98 && Math.Abs(sv.X * tv.Y - sv.Y * tv.X) >= 0.5) { dTia[e] = dd; toiTia[e] = g0; }
                };
                for (int ii = 0; ii < nd0; ii++)
                {
                    int i = t2[ii];
                    double xMax = Math.Max(doan[i][0].X, doan[i][1].X) + tolT;
                    double yMin = Math.Min(doan[i][0].Y, doan[i][1].Y) - tolT, yMax = Math.Max(doan[i][0].Y, doan[i][1].Y) + tolT;
                    for (int jj = ii + 1; jj < nd0; jj++)
                    {
                        int j = t2[jj];
                        if (Math.Min(doan[j][0].X, doan[j][1].X) > xMax) break;
                        if (Math.Min(doan[j][0].Y, doan[j][1].Y) > yMax || Math.Max(doan[j][0].Y, doan[j][1].Y) < yMin) continue;
                        xet(2 * i, j); xet(2 * i + 1, j); xet(2 * j, i); xet(2 * j + 1, i);
                    }
                }
                for (int e = 0; e < dMin.Length; e++)
                {
                    if (dMin[e] > tol && dMin[e] <= tolTh) doan.Add(new[] { doan[e / 2][e % 2], toi[e] });
                    else if (dTia[e] <= tolT && dTia[e] > tolTh) doan.Add(new[] { doan[e / 2][e % 2], toiTia[e] });
                }
            }

            // 1d. Bịt đầu vách 2 nét (test E26, người dùng 23/11): một nét hở đầu, nét song song cách 0,05–0,35 m dừng cùng chỗ và đã nối nét khác (chạm góc tường).
            //     Không bịt thì nét hở bị bỏ như nhánh cụt (bước 4), thân vách nhập vào phòng kề, vùng trùm lên vách.
            {
                LuoiDoan lv = new LuoiDoan(doan, tol * 250);
                double r0 = tol * 1.5;
                Func<Point2d, int, bool> cham = (p, i) => lv.Tim(p.X - r0, p.Y - r0, p.X + r0, p.Y + r0).Any(j => j != i && CachDoan(doan[j], p) <= r0);
                List<Point2d[]> bit = new List<Point2d[]>();
                for (int i = 0; i < doan.Count; i++)
                {
                    if (khongNoi != null && khongNoi.Contains(doan[i])) continue;
                    Vector2d u = doan[i][1] - doan[i][0];
                    double L = u.Length;
                    if (L < tol * 250) continue;
                    u = u / L;
                    for (int k = 0; k < 2; k++)
                    {
                        Point2d p = doan[i][k];
                        if (cham(p, i)) continue;
                        double rv = tol * 175;
                        foreach (int j in lv.Tim(p.X - rv, p.Y - rv, p.X + rv, p.Y + rv))
                        {
                            if (j == i || (khongNoi != null && khongNoi.Contains(doan[j]))) continue;
                            Vector2d v = doan[j][1] - doan[j][0];
                            if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.01 * v.Length) continue;
                            Point2d q = doan[j][0].GetDistanceTo(p) < doan[j][1].GetDistanceTo(p) ? doan[j][0] : doan[j][1];
                            double doc = Math.Abs(u.DotProduct(q - p)), ngang = Math.Abs(u.X * (q.Y - p.Y) - u.Y * (q.X - p.X));
                            if (doc > tolTh || ngang < tol * 25 || ngang > rv || !cham(q, j)) continue;
                            bit.Add(new[] { p, q });
                            break;
                        }
                    }
                }
                doan.AddRange(bit);
            }

        dungMat:
            // 2. Cắt mọi đoạn tại giao điểm, chỗ chạm (chữ T hụt ≤ tol) và chỗ chồng nhau thẳng hàng.
            int m = doan.Count;
            List<double>[] tham = new List<double>[m];
            for (int i = 0; i < m; i++) tham[i] = new List<double> { 0, 1 };
            tt = SapX(doan);
            for (int ii = 0; ii < m; ii++)
            {
                if ((ii & 1023) == 0) KiemEsc();
                int i = tt[ii];
                Point2d a = doan[i][0], b = doan[i][1];
                Vector2d r = b - a;
                double Li = r.Length, xMax = Math.Max(a.X, b.X), yMin = Math.Min(a.Y, b.Y), yMax = Math.Max(a.Y, b.Y);
                for (int jj = ii + 1; jj < m; jj++)
                {
                    int j = tt[jj];
                    Point2d c = doan[j][0], d = doan[j][1];
                    if (Math.Min(c.X, d.X) > xMax + tol) break;
                    if (Math.Min(c.Y, d.Y) > yMax + tol || Math.Max(c.Y, d.Y) < yMin - tol) continue;
                    Vector2d s = d - c;
                    double Lj = s.Length, mau = r.X * s.Y - r.Y * s.X;
                    if (Math.Abs(mau) > 1e-6 * Li * Lj)
                    {
                        Vector2d w = c - a;
                        double t = (w.X * s.Y - w.Y * s.X) / mau, q = (w.X * r.Y - w.Y * r.X) / mau;
                        double ei = tol / Li, ej = tol / Lj;
                        if (t >= -ei && t <= 1 + ei && q >= -ej && q <= 1 + ej)
                        {
                            tham[i].Add(Math.Max(0, Math.Min(1, t)));
                            tham[j].Add(Math.Max(0, Math.Min(1, q)));
                        }
                    }
                    TrenDoan(a, b, c, tol, tham[i]); TrenDoan(a, b, d, tol, tham[i]);
                    TrenDoan(c, d, a, tol, tham[j]); TrenDoan(c, d, b, tol, tham[j]);
                }
            }

            // 3. Đỉnh (gộp điểm cách nhau ≤ 1,5 tol) và cạnh không trùng.
            List<Point2d> dinh = new List<Point2d>();
            Dictionary<long, List<int>> o = new Dictionary<long, List<int>>(KHOA_LONG);
            double co = tol * 1.5;
            Func<Point2d, int> layDinh = delegate (Point2d q)
            {
                long ix = (long)Math.Floor(q.X / co), iy = (long)Math.Floor(q.Y / co);
                for (long x = ix - 1; x <= ix + 1; x++)
                    for (long y = iy - 1; y <= iy + 1; y++)
                    {
                        List<int> l;
                        if (o.TryGetValue(x * 73856093L ^ y * 19349663L, out l))
                            foreach (int k in l) if (dinh[k].GetDistanceTo(q) <= co) return k;
                    }
                long khoa = ix * 73856093L ^ iy * 19349663L;
                List<int> moi;
                if (!o.TryGetValue(khoa, out moi)) { moi = new List<int>(); o[khoa] = moi; }
                moi.Add(dinh.Count);
                dinh.Add(q);
                return dinh.Count - 1;
            };
            HashSet<long> canh = new HashSet<long>(KHOA_LONG);
            for (int i = 0; i < m; i++)
            {
                Point2d a = doan[i][0];
                Vector2d r = doan[i][1] - a;
                int truoc = -1;
                foreach (double t in tham[i].Distinct().OrderBy(x => x))
                {
                    int k = layDinh(a + r * t);
                    if (truoc >= 0 && k != truoc) canh.Add(((long)Math.Min(k, truoc) << 32) | (uint)Math.Max(k, truoc));
                    truoc = k;
                }
            }
            int nd = dinh.Count;
            List<int>[] ke = new List<int>[nd];
            for (int i = 0; i < nd; i++) ke[i] = new List<int>();
            foreach (long c in canh) { int a = (int)(c >> 32), b = (int)(c & 0xffffffffL); ke[a].Add(b); ke[b].Add(a); }

            // 4. Bỏ nhánh cụt (đầu tường thừa, nét lẻ) rồi xếp cạnh quanh mỗi đỉnh theo góc.
            Queue<int> cut = new Queue<int>(Enumerable.Range(0, nd).Where(i => ke[i].Count == 1));
            while (cut.Count > 0)
            {
                int v = cut.Dequeue();
                if (ke[v].Count != 1) continue;
                int w = ke[v][0];
                ke[v].Clear();
                ke[w].Remove(v);
                if (ke[w].Count == 1) cut.Enqueue(w);
            }
            for (int i = 0; i < nd; i++)
            {
                Point2d g0 = dinh[i];
                ke[i].Sort((x, y) => Math.Atan2(dinh[x].Y - g0.Y, dinh[x].X - g0.X).CompareTo(Math.Atan2(dinh[y].Y - g0.Y, dinh[y].X - g0.X)));
            }

            // 5. Đi từng mặt (mặt bên trái nửa cạnh); mặt kín đi ngược chiều kim đồng hồ, diện tích dương.
            HashSet<long> daDi = new HashSet<long>(KHOA_LONG);
            List<List<Point2d>> mat = new List<List<Point2d>>();
            int tran = canh.Count * 2 + 2;
            for (int u0 = 0; u0 < nd; u0++)
                foreach (int v0 in ke[u0])
                {
                    if (daDi.Contains(((long)u0 << 32) | (uint)v0)) continue;
                    List<Point2d> vong = new List<Point2d>();
                    int a = u0, b = v0, dem = 0;
                    while (true)
                    {
                        daDi.Add(((long)a << 32) | (uint)b);
                        vong.Add(dinh[a]);
                        List<int> kb = ke[b];
                        int w = kb[(kb.IndexOf(a) - 1 + kb.Count) % kb.Count];
                        a = b; b = w;
                        if ((a == u0 && b == v0) || ++dem > tran) break;
                    }
                    if (dem > tran) continue;
                    if (DienTichDaGiac(vong) > tol * tol) mat.Add(vong);
                }
            return mat;
        }

        /// Bỏ đỉnh thẳng hàng (chỗ cắt, chỗ cầu nối).
        static List<Point2d> BoThangHang(List<Point2d> tot, double tol)
        {
            bool doi = true;
            while (doi && tot.Count > 3)
            {
                doi = false;
                for (int i = 0; i < tot.Count && tot.Count > 3; i++)
                {
                    Point2d a = tot[(i - 1 + tot.Count) % tot.Count], b = tot[i], c = tot[(i + 1) % tot.Count];
                    Vector2d ac = c - a;
                    double L = ac.Length;
                    if (L < tol || Math.Abs(ac.X * (b.Y - a.Y) - ac.Y * (b.X - a.X)) / L <= tol) { tot.RemoveAt(i); doi = true; i--; }
                }
            }
            return tot;
        }

        // Người dùng 16/11 (test báo cháy.dwg): vùng tự dựng bám từng khấc cột, cung cửa, gờ tường (44–53 đỉnh); vùng người dùng sửa tay là đa giác
        // vuông góc 8–9 đỉnh: bỏ khấc nông, lấp hốc cột, giữ khấc lớn (lõi thang 2,6 x 7,2 m).
        // shortcut: ngưỡng cố định 1 m (khấc cột, hốc tường, gờ cửa nhỏ hơn); cần giữ chi tiết nhỏ hơn thì vẽ polyline PCCC_VUNG tay.
        const double LAM_GON_M = 1.0;

        class CanhChinh
        {
            public Point2d P, Q;                                  // đầu, cuối cạnh (đa giác ngược chiều kim đồng hồ)
            public List<Point2d> Sau = new List<Point2d>();       // đỉnh của chuỗi cạnh ngắn sau Q, trước cạnh chính kế
            public bool Giu;                                      // chuỗi ngắn dài quá (cung tường cong): giữ nguyên, không nối qua
            public bool BacCam;                                   // khối cứng: bậc với cạnh kế giữ vì lấp sẽ phủ tường / cầu (nối ở đầu cạnh ngoài)
            public Vector2d Huong { get { return (Q - P).GetNormal(); } }
        }

        static Point2d ChieuLen(Point2d p, Point2d goc, Vector2d d) { return goc + d * (p - goc).DotProduct(d); }

        /// Kẻ thẳng gờ nông trên đường bao v khi LamGon không dùng được (lấn phòng kề): mép rời đường thẳng không quá sau rồi về đúng đường đó, cùng chiều, trong đoạn không quá
        /// dai (ô cửa sổ, khuôn cửa, trụ nông). Hốc, bậc sâu hơn giữ nguyên (người dùng 28/12: vùng phải ôm hết hốc của phòng).
        static List<Point2d> BoGo(List<Point2d> v, double sau, double dai, double tol)
        {
            for (bool doi = true; doi; )
            {
                doi = false;
                int n = v.Count;
                for (int i = 0; i < n && !doi; i++)
                {
                    Point2d b = v[(i + 1) % n];
                    Vector2d u = (b - v[i]).GetNormal();
                    for (int k = 2; k <= 9 && k < n - 3; k++)
                    {
                        Point2d c = v[(i + k) % n];
                        double t = (c - b).DotProduct(u), h = Math.Abs(u.X * (c.Y - b.Y) - u.Y * (c.X - b.X));
                        if (h > sau || t < -tol || t > dai) break;
                        if (h > tol || (v[(i + k + 1) % n] - c).GetNormal().DotProduct(u) < 0.999) continue;
                        HashSet<int> bo = new HashSet<int>(Enumerable.Range(i + 1, k).Select(j => j % n));
                        v = v.Where((p, j) => !bo.Contains(j)).ToList();
                        doi = true;
                        break;
                    }
                }
            }
            return v;
        }

        /// Làm gọn đa giác vùng (người dùng 16/11): cạnh dài ≥ t là cạnh chính, chuỗi cạnh ngắn giữa hai cạnh chính (khấc cột, cung cửa, gờ)
        /// thay bằng giao điểm hai cạnh đó; hai cạnh chính song song cùng chiều lệch nhau < t (khấc nông) gộp về đường NGOÀI.
        /// Không làm gọn được (ít hơn 3 cạnh chính, ra đa giác tự cắt, diện tích lệch quá 25 %) thì trả đa giác cũ.
        /// cam (khối cứng, luật 8g 15/12): điểm nằm trong tường / cầu ô mở thì làm gọn không được lấp chỗ đó (null: như cũ).
        static List<Point2d> LamGon(List<Point2d> v0, double t, double tol, Func<Point2d, bool> cam = null)
        {
            List<Point2d> g = LamGonGoc(v0, t, tol, cam);
            // Người dùng 28/11: cột lồi cỡ tới 1,2 m cũng không khấc (BoCotLoi). Làm SAU khi làm gọn: đa giác chưa gọn có ngón hẹp tự chạm (Karaoke 123
            // tầng 1, khe cửa 100 mm kho gầm thang), bỏ khấc trên đó ra đa giác chồng mép, Region không dựng. Kết quả tự cắt / nở quá 25 %: giữ bản cũ.
            if (g.Count < 5) return cam == null ? TraHoc(v0, g, t, tol) : g;
            List<Point2d> h = BoCotLoi(DienTichDaGiac(g) < 0 ? Enumerable.Reverse(g).ToList() : g, COT_MAX_M * t / LAM_GON_M, tol, cam); // t = LAM_GON_M theo đơn vị bản vẽ
            double a0 = Math.Abs(DienTichDaGiac(g)), a1 = DienTichDaGiac(h);
            if (h.Count >= 3 && a1 >= a0 - tol * tol && a1 <= 1.25 * a0 && !TuCat(h, tol)) g = h;
            return cam == null ? TraHoc(v0, g, t, tol) : g; // khối cứng (cam) tự trả lại sàn ở LamGonKhoi
        }

        /// Làm gọn không được bỏ mảng sàn của phòng: hốc cạnh dưới 1 m (người dùng 28/12, hốc 0,95 x 0,7 m trước cửa WC phòng ngủ: "khúc vùng màu trắng trước WC ... chưa bao hết
        /// vùng"). Mảng của d ngoài g từ 0,3 m², rộng trung bình (2A/P) từ 0,25 m thì trả lại; khấc nhỏ hơn (ngưỡng cửa, bệ cửa sổ, góc vát) vẫn kẻ thẳng. t = 1 m.
        static List<Point2d> TraHoc(List<Point2d> d, List<Point2d> g, double t, double tol)
        {
            foreach (List<Point2d> q in BoolVung(d, g, BooleanOperationType.BoolSubtract, tol, null) ?? new List<List<Point2d>>())
            {
                double a = Math.Abs(DienTichDaGiac(q));
                if (a < 0.3 * t * t || 2 * a / ChuVi(q) < 0.25 * t) continue;
                List<List<Point2d>> h = BoolVung(g, q, BooleanOperationType.BoolUnite, tol, null);
                if (h != null && h.Count == 1) g = BoThangHang(h[0], tol);
            }
            return g;
        }

        static List<Point2d> LamGonGoc(List<Point2d> v0, double t, double tol, Func<Point2d, bool> cam = null)
        {
            List<Point2d> v = BoThangHang(new List<Point2d>(v0), tol);
            if (v.Count < 5) return v;
            double a0 = DienTichDaGiac(v);
            if (a0 < 0) { v.Reverse(); a0 = -a0; }
            int n = v.Count, dau = -1;
            for (int i = 0; i < n && dau < 0; i++) if (v[i].GetDistanceTo(v[(i + 1) % n]) >= t) dau = i;
            if (dau < 0) return v;
            List<CanhChinh> c = new List<CanhChinh>();
            for (int k = 0; k < n; k++)
            {
                int i = (dau + k) % n;
                Point2d p = v[i], q = v[(i + 1) % n];
                if (p.GetDistanceTo(q) >= t) c.Add(new CanhChinh { P = p, Q = q });
                else c[c.Count - 1].Sau.Add(q);
            }
            if (c.Count < 3) return v;
            // Đỉnh cuối của chuỗi là đầu cạnh chính kế: bỏ khỏi Sau. Chuỗi dài hơn 3t (tường cong) thì giữ.
            for (int i = 0; i < c.Count; i++)
            {
                CanhChinh a = c[i];
                if (a.Sau.Count > 0) a.Sau.RemoveAt(a.Sau.Count - 1);
                double dai = 0;
                Point2d tr = a.Q;
                foreach (Point2d s in a.Sau.Concat(new[] { c[(i + 1) % c.Count].P })) { dai += tr.GetDistanceTo(s); tr = s; }
                a.Giu = dai > 3 * t;
                // 30/11 (hình phòng: vát góc 0,5–0,7 m, bo R1, ngũ giác cạnh 0,8 m): chuỗi cạnh ngắn rẽ CÙNG chiều (không có bậc trái – phải) mà dây cung
                // xiên ≥ 15° so với cạnh chính A = tường vát / tường cong: giữ nguyên, không thay bằng giao điểm hai cạnh chính (vùng lấn ra ngoài mặt tường).
                CanhChinh B0 = c[(i + 1) % c.Count];
                List<Point2d> ch = new List<Point2d> { a.P, a.Q }; ch.AddRange(a.Sau); ch.Add(B0.P); ch.Add(B0.Q);
                int dau0 = 0; bool deu = true;
                for (int k = 1; k + 1 < ch.Count && deu; k++)
                {
                    Vector2d e0 = ch[k] - ch[k - 1], e1 = ch[k + 1] - ch[k];
                    if (e0.Length <= tol || e1.Length <= tol) continue;
                    double x = e0.X * e1.Y - e0.Y * e1.X;
                    if (Math.Abs(x) <= 1e-9 * e0.Length * e1.Length) continue;
                    int sg = Math.Sign(x); if (dau0 == 0) dau0 = sg; else if (sg != dau0) deu = false;
                }
                Vector2d day = B0.P - a.Q;
                if (deu && day.Length > tol)
                {
                    double sn = Math.Abs(a.Huong.X * day.Y - a.Huong.Y * day.X) / day.Length;
                    if (sn >= 0.26) a.Giu = true; // sin 15°; bậc (rẽ trái rồi rẽ phải) không lọt vào đây
                }
            }
            const double SIN_SS = 0.035; // 2°
            for (int vong = 0; vong < 1000 && c.Count >= 3; vong++)
            {
                bool gop = false;
                for (int i = 0; i < c.Count && !gop; i++)
                {
                    int j = (i + 1) % c.Count;
                    CanhChinh A = c[i], B = c[j];
                    if (A.Giu) continue;
                    Vector2d da = A.Huong, db = B.Huong;
                    if (Math.Abs(da.X * db.Y - da.Y * db.X) > SIN_SS || da.DotProduct(db) <= 0) continue;
                    Vector2d ngoai = new Vector2d(da.Y, -da.X); // lòng đa giác ở bên trái cạnh
                    double lech = (B.P - A.P).DotProduct(ngoai);
                    if (Math.Abs(lech) >= t) continue;
                    // Karaoke 123 tầng 2 (người dùng 23/11): mép lan can thang hở 6,3 m lệch 140 mm khỏi mặt tường hành lang 26 m, gộp về đường ngoài làm cả
                    // cạnh hành lang lấn vào tường. Hai cạnh đều dài ≥ 3 t, lệch ≥ 0,1 t mà cạnh NGOÀI ngắn hơn cạnh trong: bậc thật (mặt tường – mép lan can),
                    // giữ bậc. Cạnh ngoài dài hơn (bước tường 150, hốc trần: người dùng 16/11) vẫn gộp ra đường ngoài.
                    double la = A.P.GetDistanceTo(A.Q), lb = B.P.GetDistanceTo(B.Q);
                    if (Math.Min(la, lb) >= 3 * t && Math.Abs(lech) >= 0.1 * t && (lech > 0 ? lb < la : la < lb)) continue;
                    // 30/11 (hốc tường 3,5 x 0,8 m): bậc sâu ≥ 0,6 t mà cạnh TRONG dài hơn cỡ cột (> COT_MAX_M) = hốc tường / tường lùi, không phải cột:
                    // giữ bậc (gộp ra đường ngoài thì vùng vượt ra ngoài nhà). Ngưỡng 0,3 t làm đổi 2 vùng đã duyệt TESTVUNGBCHAY nên lấy 0,6 t.
                    if (Math.Abs(lech) >= 0.6 * t - tol && (lech > 0 ? la : lb) > COT_MAX_M * t / LAM_GON_M) continue;
                    // khối cứng (8g, 15/12): gộp về đường ngoài sẽ phủ tường / cầu ô mở => giữ bậc (karaoke HA1 T1 dải phải lấp dải tường 0,2 m: 17,98 / 17,33)
                    if (cam != null && LapCam(A, B, lech, ngoai, t, tol, cam)) { A.BacCam = true; continue; }
                    Point2d goc = lech > 0 ? B.P : A.P;
                    A.P = ChieuLen(A.P, goc, da);
                    A.Q = ChieuLen(B.Q, goc, da);
                    A.Sau = B.Sau; A.Giu = B.Giu; A.BacCam = B.BacCam;
                    c.RemoveAt(j);
                    gop = true;
                }
                if (!gop) break;
            }
            if (c.Count < 3) return v;
            Point2d[] S = c.Select(x => x.P).ToArray(), E = c.Select(x => x.Q).ToArray();
            List<Point2d>[] noi = new List<Point2d>[c.Count];
            for (int i = 0; i < c.Count; i++)
            {
                int j = (i + 1) % c.Count;
                CanhChinh A = c[i], B = c[j];
                noi[i] = new List<Point2d>();
                if (A.Giu) { noi[i].AddRange(A.Sau); continue; }
                Vector2d da = A.Huong, db = B.Huong;
                double cheo = da.X * db.Y - da.Y * db.X;
                if (Math.Abs(cheo) > SIN_SS)
                {
                    Vector2d w = B.P - A.P;
                    Point2d x = A.P + da * ((w.X * db.Y - w.Y * db.X) / cheo);
                    // khối cứng (8g): góc là tường (giao hai cạnh rơi vào khối dải) thì giữ chuỗi theo mặt tường; cột góc phòng vẫn kẻ thẳng
                    bool gocCam = cam != null && (x.GetDistanceTo(A.Q) > tol || x.GetDistanceTo(B.P) > tol)
                        && cam(new Point2d((A.Q.X + x.X + B.P.X) / 3, (A.Q.Y + x.Y + B.P.Y) / 3));
                    if (!gocCam && x.GetDistanceTo(A.Q) <= 3 * t && x.GetDistanceTo(B.P) <= 3 * t) { E[i] = x; S[j] = x; }
                    else if (cam != null) noi[i].AddRange(A.Sau);
                }
                else if (da.DotProduct(db) > 0)
                {
                    // khối cứng (8g): bậc giữ vì vùng cấm => nối vuông góc ở đầu cạnh NGOÀI, cạnh trong kéo thẳng qua khấc cột (mẫu tay karaoke HA1 T1)
                    if (A.BacCam && (B.P - A.P).DotProduct(new Vector2d(da.Y, -da.X)) > 0) E[i] = ChieuLen(B.P, A.P, da);
                    else S[j] = ChieuLen(A.Q, B.P, db); // bậc lớn ≥ t: cạnh nối vuông góc tại cuối A
                }
                // Sửa vòng 1 (khung 7 T1 WC căn TM-10 1,4 x 2,5 m, hộp gen 0,85 x 0,4 ở góc): hai cạnh chính NGƯỢC chiều (đầu dải hẹp) không có giao điểm;
                // bỏ chuỗi cạnh ngắn giữa chúng thì nối chéo cắt góc phòng: dây nối lệch ≥ 15° khỏi phương vuông góc cạnh chính thì giữ chuỗi
                // (đầu dải có khấc cột / cung cửa nhỏ, dây gần vuông góc: bỏ chuỗi như cũ). Hai cạnh cách nhau < t là khe mỏng quanh đầu tường / cột
                // (Quyết Thắng: khe 0,2 m, chuỗi túi cột): bỏ chuỗi như cũ (mốc 25 vùng / 57 đầu báo).
                else if (B.P.GetDistanceTo(A.Q) > tol && Math.Abs(da.DotProduct(B.P - A.Q)) >= 0.26 * B.P.GetDistanceTo(A.Q)
                    && Math.Abs((B.P - A.Q).DotProduct(new Vector2d(da.Y, -da.X))) >= t - tol) noi[i].AddRange(A.Sau);
            }
            List<Point2d> kq = new List<Point2d>();
            for (int i = 0; i < c.Count; i++) { kq.Add(S[i]); kq.Add(E[i]); kq.AddRange(noi[i]); }
            List<Point2d> gon = new List<Point2d>();
            foreach (Point2d p in kq) if (gon.Count == 0 || gon[gon.Count - 1].GetDistanceTo(p) > tol) gon.Add(p);
            if (gon.Count > 1 && gon[0].GetDistanceTo(gon[gon.Count - 1]) <= tol) gon.RemoveAt(gon.Count - 1);
            gon = BoThangHang(gon, tol);
            double a1 = DienTichDaGiac(gon);
            if (gon.Count < 3 || a1 < 0.8 * a0 || a1 > 1.25 * a0 || TuCat(gon, tol)) return v;
            return gon;
        }

        /// Khối cứng (8g): gộp hai cạnh chính song song A, B về đường ngoài có phủ điểm cấm không: trọng tâm chuỗi cạnh ngắn giữa hai cạnh (đuôi tường
        /// thì cấm, cột thì không), và mẫu dọc cạnh TRONG (mỗi ≤ t/2) dời ra ngoài nửa độ lệch.
        static bool LapCam(CanhChinh A, CanhChinh B, double lech, Vector2d ngoai, double t, double tol, Func<Point2d, bool> cam)
        {
            List<Point2d> ch = new List<Point2d> { A.Q };
            ch.AddRange(A.Sau);
            ch.Add(B.P);
            if (ch.Count > 2 && cam(new Point2d(ch.Average(p => p.X), ch.Average(p => p.Y)))) return true;
            if (Math.Abs(lech) <= 2 * tol) return false;
            CanhChinh tr = lech > 0 ? A : B;
            int k = Math.Max(2, (int)Math.Ceiling(tr.P.GetDistanceTo(tr.Q) / (0.5 * t)));
            for (int s = 1; s < k; s++) if (cam(tr.P + (tr.Q - tr.P) * ((double)s / k) + ngoai * (Math.Abs(lech) / 2))) return true;
            return false;
        }

        /// Người dùng 28/11 (tuong_cot.md, THAY ngưỡng "cột lồi ≤ 150 mm" của luật 9f): cột lồi ra bao nhiêu cũng KHÔNG khấc, vùng kẻ thẳng theo mặt tường.
        /// LamGon chỉ bỏ khấc có mọi cạnh < 1 m: cột (hoặc trụ) cỡ tới 1,2 m (COT_MAX_M) lồi vào phòng ≥ 1 m vẫn còn khấc. Ở đây bỏ khấc cỡ cột đó:
        /// (1) giữa tường: cạnh vào vuông góc (rẽ vào lòng vùng) ≤ rongMax, mặt cột song song tường ≤ rongMax, cạnh ra ngược lại, hai chân trên cùng đường tường
        /// (đuôi tường ngăn dài hơn cỡ cột không phải cột: vung_tu_dong "ho 500" hai phòng thông nhau vẫn khấc quanh tường ngăn 3,8 m);
        /// (2) góc phòng: cạnh vào, mặt cột (≤ rongMax) rồi tường kế đi tiếp phương cạnh vào, cạnh vào ≤ rongMax: thay bằng giao điểm hai đường tường.
        /// v ngược chiều kim đồng hồ. shortcut: hộp kỹ thuật, ống gen sát tường ≤ 1,2 m không vẽ dấu X cũng bị lấp vào vùng (ô có X được KhoetOX khoét lại).
        static List<Point2d> BoCotLoi(List<Point2d> v, double rongMax, double tol, Func<Point2d, bool> cam = null)
        {
            v = new List<Point2d>(v);
            bool doi = true;
            while (doi && v.Count >= 5)
            {
                doi = false;
                int n = v.Count;
                for (int i = 0; i < n && !doi; i++)
                {
                    Point2d p0 = v[i], p1 = v[(i + 1) % n], p2 = v[(i + 2) % n], p3 = v[(i + 3) % n], p4 = v[(i + 4) % n];
                    Vector2d a = p1 - p0, s1 = p2 - p1, c = p3 - p2, s2 = p4 - p3;
                    if (a.Length <= tol || s1.Length <= tol || c.Length <= tol || s2.Length <= tol) continue;
                    Vector2d ua = a.GetNormal(), u1 = s1.GetNormal(), u2 = s2.GetNormal();
                    if (Math.Abs(ua.DotProduct(u1)) > 0.02 || ua.X * u1.Y - ua.Y * u1.X <= 0) continue; // vào lòng vùng, vuông góc tường
                    if (Math.Abs(ua.X * c.Y - ua.Y * c.X) > 0.02 * c.Length || ua.DotProduct(c) <= 0 || c.Length > rongMax) continue; // mặt cột
                    if (cam != null && cam(new Point2d((p1.X + p3.X) / 2, (p1.Y + p3.Y) / 2))) continue; // khối cứng (8g): khấc là tường, không phải cột
                    int[] bo;
                    Point2d? thay = null;
                    if (u2.DotProduct(u1) < -0.98 && s1.Length <= rongMax && Math.Abs(ua.X * (p4.Y - p0.Y) - ua.Y * (p4.X - p0.X)) <= tol * 5) bo = new[] { (i + 2) % n, (i + 3) % n };
                    else if (u2.DotProduct(u1) > 0.98 && s1.Length <= rongMax) { bo = new[] { (i + 1) % n, (i + 2) % n, (i + 3) % n }; thay = p0 + ua * ua.DotProduct(p3 - p0); }
                    else continue;
                    int dau = bo.Min();
                    foreach (int k in bo.OrderByDescending(k => k)) v.RemoveAt(k);
                    if (thay.HasValue) v.Insert(Math.Min(dau, v.Count), thay.Value);
                    doi = true;
                }
            }
            return BoThangHang(v, tol);
        }

        /// Đa giác tự cắt: hai cạnh không kề nhau cắt nhau.
        static bool TuCat(List<Point2d> d, double tol)
        {
            int n = d.Count;
            for (int i = 0; i < n; i++)
                for (int j = i + 2; j < n; j++)
                {
                    if (i == 0 && j == n - 1) continue;
                    Point2d a = d[i], b = d[(i + 1) % n], p = d[j], q = d[(j + 1) % n];
                    Vector2d r = b - a, s = q - p;
                    double cr = r.X * s.Y - r.Y * s.X;
                    if (Math.Abs(cr) < 1e-12) continue;
                    Vector2d w = p - a;
                    double u = (w.X * s.Y - w.Y * s.X) / cr, z = (w.X * r.Y - w.Y * r.X) / cr;
                    double eu = tol / r.Length, ez = tol / s.Length;
                    if (u > eu && u < 1 - eu && z > ez && z < 1 - ez) return true;
                }
            return false;
        }

        /// Đa giác phòng chứa điểm p (WCS). ho: khe thẳng hàng tối đa được nối (đơn vị bản vẽ). null + lyDo khi không dò được.
        /// Dò trong ô vuông quanh p, nới gấp đôi tới khi mặt tìm được nằm trọn trong ô (nét ngoài ô không thể cắt mặt đó) hoặc ô phủ cả bản vẽ.
        /// Có layer tường / cột thì dò bằng các layer đó trước, không ra mới dò mọi nét liền.
        static List<Point2d> VungTaiDiem(Database db, Transaction tr, Point2d p, double ho, out string lyDo)
        {
            double mm = 0.001 / HeSoMet(db);
            NenVung n = new NenVung();
            n.Db = db; n.Tr = tr; n.Tol = 2 * mm;
            DocDs(n);
            lyDo = null;
            if (!n.ToanBo.HasValue)
            {
                lyDo = "bản vẽ không có nét nào dùng làm tường được (mọi nét là trục, chữ, kích thước hoặc layer đang tắt)";
                return null;
            }
            Extents3d tb = n.ToanBo.Value;
            // Người dùng 26/11 (Bot chat thử vùng làm đứng AutoCAD): điểm ngoài công trình hoặc phòng hở mà nới tới cả bản vẽ lớn (1,9 km) thì một điểm mất 30-60 s.
            // Chỉ nới tới 100 m quanh điểm (phòng 200 m vẫn lọt), không vượt khổ bản vẽ; số nét không đổi thì dùng lại kết quả vòng trước.
            double rMax = Math.Min(100 / HeSoMet(db), new[] { p.X - tb.MinPoint.X, tb.MaxPoint.X - p.X, p.Y - tb.MinPoint.Y, tb.MaxPoint.Y - p.Y }.Max());
            bool coTuong = n.Lop.Values.Any(k => k == 2);
            foreach (bool chiTuong in new[] { true, false })
            {
                if (chiTuong && !coTuong) continue;
                n.ChiTuong = chiTuong;
                n.NetCua.Clear();
                int soTruoc = -1;
                List<Point2d> dTruoc = null;
                for (double R = Math.Min(10000 * mm, rMax); ; R = Math.Min(R * 2, rMax))
                {
                    KiemEsc();
                    bool het = R >= rMax;
                    List<Point2d[]> doan = new List<Point2d[]>();
                    foreach (KeyValuePair<ObjectId, Extents3d> kv in n.Ds)
                    {
                        Extents3d x = kv.Value;
                        if (x.MaxPoint.X < p.X - R || x.MinPoint.X > p.X + R || x.MaxPoint.Y < p.Y - R || x.MinPoint.Y > p.Y + R) continue;
                        List<Point2d[]> net;
                        if (!n.NetCua.TryGetValue(kv.Key, out net))
                        {
                            net = new List<Point2d[]>();
                            ThuNet(n, (Entity)tr.GetObject(kv.Key, OpenMode.ForRead), ObjectId.Null, ObjectId.Null, null, 0, net);
                            n.NetCua[kv.Key] = net;
                        }
                        doan.AddRange(net);
                    }
                    List<Point2d> d = doan.Count == soTruoc ? dTruoc : doan.Count < 3 ? null : MatChua(doan, p, n.Tol, ho);
                    soTruoc = doan.Count; dTruoc = d;
                    if (d != null && (het || d.All(q => Math.Abs(q.X - p.X) < R && Math.Abs(q.Y - p.Y) < R))) return d;
                    if (het) break;
                }
            }
            lyDo = "không có đường bao kín trong 100 m quanh điểm (phòng hở khe rộng hơn " + Math.Round(ho / mm / 1000, 2).ToString(CultureInfo.InvariantCulture)
                + " m, hoặc điểm ở ngoài công trình)";
            return null;
        }

        static Polyline PlVung(List<Point2d> d, ObjectId lop)
        {
            return TaoPline(d.Select(q => new Point3d(q.X, q.Y, 0)).ToList(), true, lop);
        }

        /// PCCC_RAI quét chọn mặt bằng (người dùng dặn 14/11: bấm điểm dò cả bản vẽ rồi TraceBoundary làm treo AutoCAD):
        /// chỉ dựng đoạn từ các đối tượng đã chọn, một lần. co: polyline kín layer PCCC_VUNG trong vùng chọn (dùng thẳng, khi đó không dựng mặt).
        /// mat: mọi mặt kín dựng từ nét tường (WCS, đã bỏ đỉnh thẳng hàng). mau: khoá nét phân vùng mẫu (KhoaNetMau), có thì chỉ dựng mặt từ các nét
        /// cùng layer + màu thật với mẫu, kể cả nét trong block (người dùng 14/11: cả tờ là một block, vùng kẻ bằng nét xanh lá, đỏ).
        /// oX: ô có dấu X (lỗ thông tầng, TachOX); gach: biên hatch gạch chéo (công trình hiện hữu). Mặt trùng hai loại này không rải (MatKhongRai).
        /// Dầm (người dùng bổ sung 15/11: xét cả độ sâu dầm, 5.9.1.1.6): damMau = khoá nét dầm (không dựng làm tường), giuDam(đoạn) = dầm sâu > 0,3 m
        /// thì giữ làm biên khoang, dầm nông bỏ (trần phẳng, khoản a); damThem = đoạn dầm người dùng chọn tay (TungDam, đã lọc sâu). demDam = [giữ, bỏ].
        static void MatChon(Database db, ObjectId[] ids, HashSet<string> mau, out List<List<Point2d>> co, out List<List<Point2d>> mat,
            out List<List<Point2d>> oX, out List<List<Point2d>> gach)
        {
            int[] dem;
            Dictionary<List<Point2d>, List<Point2d>> khoang;
            List<Point2d> khu;
            List<Point2d[]> damSau;
            double[] khungTruc;
            int boTruc;
            NhanThem them;
            MatChon(db, ids, mau, null, null, null, null, ObjectId.Null, out co, out mat, out oX, out gach, out dem, out khoang, out khu, out damSau, out khungTruc, out boTruc, out them);
        }

        /// khoang: khoang dầm chia ra từ vùng PCCC_VUNG vẽ sẵn -> vùng cha (KOCHAM 16/11: có vùng vẽ sẵn thì trước đây không chia theo dầm), đã thay vào co.
        /// damSau: đoạn dầm sâu khi tự dựng phòng. Người dùng 17/11 (vẽ lại vùng tầng 8): vùng là PHÒNG dựng từ tường; dầm không dựng phòng
        /// (trước đây dầm cắt văn phòng thành 2 vùng, cắt WC ra mảnh không có dấu hiệu WC) — người gọi chia khoang trong phòng đã chọn (ChiaKhoang).
        /// hopChon: [x0, y0, x1, y1] khung quét chọn (null = chọn từng đối tượng, đọc hết): chỉ đọc nét trong khung nới 5 m, chỉ giữ phòng có điểm trong nằm trong khung.
        static void MatChon(Database db, ObjectId[] ids, HashSet<string> mau, HashSet<string> damMau, Func<Point2d[], bool> giuDam, List<Point2d[]> damThem, double[] hopChon, ObjectId khoiDam,
            out List<List<Point2d>> co, out List<List<Point2d>> mat, out List<List<Point2d>> oX, out List<List<Point2d>> gach, out int[] demDam,
            out Dictionary<List<Point2d>, List<Point2d>> khoang, out List<Point2d> khuKhong, out List<Point2d[]> damSau, out double[] khungTruc, out int boTruc,
            out NhanThem them)
        {
            them = new NhanThem();
            khungTruc = null;
            boTruc = 0;
            damSau = new List<Point2d[]>();
            khoang = new Dictionary<List<Point2d>, List<Point2d>>();
            khuKhong = new List<Point2d>();
            co = new List<List<Point2d>>();
            mat = new List<List<Point2d>>();
            oX = new List<List<Point2d>>();
            gach = new List<List<Point2d>>();
            demDam = new int[2];
            bool coDam = damMau != null && damMau.Count > 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenVung n = new NenVung();
                n.Db = db; n.Tr = tr; n.Tol = 2 * 0.001 / HeSoMet(db); n.Mau = mau;
                double noi = 5 / HeSoMet(db);
                if (hopChon != null) n.Hop = new[] { hopChon[0] - noi, hopChon[1] - noi, hopChon[2] + noi, hopChon[3] + noi };
                List<Entity> ds = new List<Entity>();
                foreach (ObjectId id in ids)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    Polyline pl = e as Polyline;
                    Circle ci = e as Circle;
                    if (KinPl(pl) && string.Equals(pl.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) co.Add(DinhPl(pl));
                    else if (ci != null && string.Equals(ci.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) co.Add(DaGiacTron(ci, 72)); // vùng tròn (Bố trí nhanh "Tròn")
                    else if (e != null && !(e is Table)) ds.Add(e);
                }
                // Luật 05/12 S1: block chú thích (bóng trục loivungBC đặt layer "tuong") không bật lượt chỉ-tường.
                Func<Entity, bool> chuThich = e =>
                {
                    BlockReference b = e as BlockReference;
                    if (b == null) return false;
                    using (DBObjectCollection c = new DBObjectCollection())
                    try { b.Explode(c); return KhoiChuThich(n, b, c) > 0; }
                    catch (System.Exception) { return false; }
                    finally { foreach (DBObject x in c) x.Dispose(); }
                };
                bool coTuong = mau == null && ds.Any(e => LoaiLop(n, e.LayerId) == 2 && !chuThich(e));
                // Người dùng 17/11: mặt bằng dầm block lại, chép đè lên mặt bằng tầng. Dầm trong block đó (layer nét dầm mẫu, MỌI màu) là dầm, không dựng tường.
                // Chỉ khi còn khối / tường khác được chọn (cả tờ là một block thì vẫn lọc theo layer + màu như trước).
                HashSet<string> lopDam = coDam && !khoiDam.IsNull && ds.Any(e => e.ObjectId == khoiDam)
                    && ds.Any(e => e.ObjectId != khoiDam && (e is BlockReference || LoaiLop(n, e.LayerId) == 2))
                    ? new HashSet<string>(damMau.Select(k => k.Substring(0, k.IndexOf('|')))) : null;
                // Có layer tường / cột thì dựng bằng các layer đó trước, không ra phòng nào mới dùng mọi nét liền (như VungTaiDiem).
                int htLuot = 0; // số dải tường hatch layer thường của lượt chỉ-tường đã bỏ (in net_hinh)
                foreach (bool chiTuong in new[] { true, false })
                {
                    if (co.Count > 0 || mat.Count > 0 || (chiTuong && !coTuong)) continue;
                    n.ChiTuong = chiTuong;
                    n.Cua.Clear(); n.GachCheo.Clear(); n.HatchSong.Clear(); n.KhuKhong.Clear(); n.KhuChu.Clear(); n.KhuWc.Clear(); n.KhuWcMoi.Clear(); n.SoPhong.Clear(); n.VatDung.Clear(); n.Sanh.Clear(); n.GiengThang.Clear(); n.MocTruc.Clear(); n.Tron.Clear(); n.ChuNgan.Clear(); n.NhanTruc.Clear();
                    n.CotUng.Clear(); n.KhuTen.Clear(); n.TenPhong.Clear(); n.TenHop.Clear(); n.ChuTho.Clear(); n.TenKhoang.Clear(); n.TenChu.Clear(); n.ChuChen.Clear(); n.TenTam.Clear(); n.ChuLaKhu.Clear(); n.NhanCua.Clear(); n.TenCan.Clear(); n.ChuHanhLang.Clear(); n.ThangBo.Clear(); n.BacKin.Clear(); n.ThangXoay.Clear(); n.ThangHuong.Clear(); n.ThangKhuat.Clear(); n.ChuThang.Clear(); n.TenTang.Clear(); n.RamChu.Clear(); n.ChuBep.Clear();
                    List<Point2d[]> doan = new List<Point2d[]>();
                    n.BoMau = coDam ? damMau : null;
                    n.GomCot = true;
                    n.NetPhu = chiTuong ? new List<Point2d[]>() : null;
                    n.NetKin = chiTuong ? new HashSet<Point2d[]>() : null;
                    n.NetBo = new List<Point2d[]>();
                    n.NetKhuat = new List<Point2d[]>(); n.NetVKhuat = new List<Point2d[]>(); n.BacKhuat = new List<Point2d[]>(); n.TamGiac = new List<Point2d[]>();
                    n.NetNho = new List<NetNho>(); n.NetCabin = new List<Point2d[]>();
                    n.Cham = new List<Point2d>();
                    n.NetLopBo = new List<Point2d[]>(); n.Che.Clear(); n.HatchVong.Clear(); n.DemTextbox = 0; n.DemChuThich = 0; n.DemMay = 0; n.LopTatIn.Clear(); n.DaiHatch.Clear();
                    System.Diagnostics.Stopwatch dh = System.Diagnostics.Stopwatch.StartNew();
                    foreach (Entity e in ds)
                    {
                        if (doan.Count % 64 == 0) KiemEsc();
                        n.LopKhoiDam = lopDam != null && e.ObjectId == khoiDam ? lopDam : null;
                        ThuNet(n, e, ObjectId.Null, ObjectId.Null, null, 0, doan);
                    }
                    msThuNet += dh.ElapsedMilliseconds;
                    them.LopTatIn = n.LopTatIn.Count == 0 ? "" : "\n[TKPCCC] lop_tat_in=" + string.Join(", ", n.LopTatIn.OrderByDescending(k => k.Value).Take(5).Select(k => k.Key + " (" + k.Value + " nét)"))
                        + " (nét trên layer tắt in không được đọc làm tường; tường nằm trên layer này thì bật in layer rồi chọn lại).";
                    // Luật 05/12 S1 (NetHinh.cs): bỏ nét dưới WIPEOUT, thêm kính trên layer cửa làm ranh, nhận lan can theo hình (cho S3).
                    int boChe = BoDuoiChe(doan, n.Che);
                    List<Point2d[]> kinh = Kinh(n.NetLopBo, doan, HeSoMet(db), n.Tol);
                    n.DemTuongHatch = n.ChiTuong ? DaiMoi(n.DaiHatch, doan, HeSoMet(db)) : 0;
                    doan.AddRange(kinh);
                    List<Point2d[]> netLopBo = n.NetLopBo; // thang xoay hay vẽ trên layer nội thất
                    them.NetLopBo = n.NetLopBo;
                    n.NetLopBo = null;
                    them.HatchVong = new List<List<Point2d>>(n.HatchVong);
                    them.LanCanHinh = LanCanHinh(doan, n.HatchVong, HeSoMet(db));
                    them.NetHinh = "chu_thich=" + n.DemChuThich + " textbox=" + n.DemTextbox + " che=" + boChe + " may=" + n.DemMay + " kinh=" + kinh.Count + " lan_can=" + them.LanCanHinh.Count
                        + (n.ChiTuong ? " tuong_hatch=" + n.DemTuongHatch + "/" + n.DaiHatch.Count : htLuot > 0 ? " tuong_hatch=" + htLuot + "(bo_chi_tuong)" : "");
                    // Luật 05/12 S1 (kiểm S1 vòng 1, khung 5 hoc_bao_chay): dải tường hatch MỚI (không nét tường bao, DaiMoi) ≥ 1/4 số dải hatch layer thường
                    // ⇒ tên layer không đủ tin, bỏ lượt chỉ-tường (cả khi ra ≥ 1 phòng: nhận thì mất vách không hatch, khuôn cửa layer khác), dựng bằng mọi nét.
                    // Ít dải mới (khung 6, 7: hatch tô tường layer riêng lệch đầu cột) giữ lượt chỉ-tường như cũ. shortcut: ngưỡng 1/4 thử trên E89A, khung 5/6/7; sai ở bản vẽ mới thì đổi sang so số phòng hai lượt.

                    if (n.ChiTuong && n.DemTuongHatch > 0 && 4 * n.DemTuongHatch >= n.DaiHatch.Count) { htLuot = n.DemTuongHatch; continue; } // bỏ sớm lượt chỉ-tường (xem cuối vòng): khỏi dựng mặt hai lần
                    if (n.NetPhu != null) { List<Point2d[]> lc = LanCan(n.NetPhu, doan, n.Tol, n.NetKin); doan.AddRange(lc); them.LanCan.AddRange(lc); }
                    // Người dùng 23/11: thang vẽ nét rời (bậc trên layer thường) cũng là thang bộ (L7 khoét / bỏ buồng thang).
                    Dictionary<Point2d[], Point2d[]> vXoay = new Dictionary<Point2d[], Point2d[]>();
                    List<Point2d[]> veLien = ThangRoi(n.NetPhu ?? doan, HeSoMet(db), vXoay, 6, null, n.ThangHuong);
                    List<Point2d[]> veKhuat = n.BacKhuat.Count == 0 ? new List<Point2d[]>() : ThangRoi((n.NetPhu ?? doan).Concat(n.BacKhuat).ToList(), HeSoMet(db), vXoay, 6,
                        (n.NetPhu ?? new List<Point2d[]>()).Concat(doan).Concat(n.BacKhuat).Concat(n.NetVKhuat).Concat(netLopBo).ToList(), n.ThangHuong, new HashSet<Point2d[]>(n.BacKhuat));
                    foreach (Point2d[] h in veLien.Concat(veKhuat))
                        if (!n.ThangBo.Concat(n.ThangKhuat).Any(t => t[0].GetDistanceTo(h[0]) <= n.Tol * 50 && t[1].GetDistanceTo(h[1]) <= n.Tol * 50))
                        {
                            (veKhuat.Contains(h) ? n.ThangKhuat : n.ThangBo).Add(h);
                            if (vXoay.ContainsKey(h)) n.ThangXoay[h] = vXoay[h];
                        }
                    them.RongNghi = new List<VeBac>();
                    them.CumThang = CumCoDau(n.NetPhu ?? doan, (n.NetPhu ?? new List<Point2d[]>()).Concat(doan).Concat(netLopBo).Concat(n.BacKhuat).Concat(n.NetVKhuat).Concat(n.TamGiac).ToList(), HeSoMet(db), them.RongNghi);
                    n.TamGiac = null;
                    them.ThangTron = ThangXoayTron(netLopBo.Concat(n.NetPhu ?? new List<Point2d[]>()).Concat(doan), n.ChuThang, HeSoMet(db));
                    List<Point2d[]> phu = n.NetPhu ?? new List<Point2d[]>(), netBo = n.NetBo, netKhuat = n.NetKhuat, netVKhuat = n.NetVKhuat;
                    // Người dùng 30/11 22:05: chấm tròn + mũi tên = đường đi bậc; ngoài vế thang bộ là tam cấp (SanTamCap.cs DuongBac).
                    them.Bac = n.Cham.Count == 0 ? new List<BacTam>() : DuongBac(phu.Concat(doan).ToList(), n.Cham, n.ThangBo.Concat(them.CumThang.SelectMany(c => c.Ve).Where(v => v.Rong).Select(v => v.Hop)).ToList(), HeSoMet(db));
                    n.Cham = null;
                    them.NetPhu = phu; them.BacKin = new List<Point2d[]>(n.BacKin);
                    n.NetPhu = null; n.NetBo = null; n.NetKhuat = null; n.NetVKhuat = null; n.BacKhuat = null;
                    n.GomCot = false;
                    n.LopKhoiDam = null;
                    n.BoMau = null;
                    them.Cot = new List<Point2d>();
                    HashSet<Point2d[]> netCot = TachCot(n, them.Cot);
                    foreach (KeyValuePair<Point2d, double> c in n.Tron)
                        if (n.ChuNgan.Any(p => p.GetDistanceTo(c.Key) <= c.Value)) n.MocTruc.Add(c.Key);
                    // Bóng trục có tên (ghép tầng theo trục, 30/11): vòng 0,2–1 m chứa chữ / attribute ≤ 3 ký tự; vòng đồng tâm (bóng 2 vòng) chỉ lấy một.
                    them.TrucNhan = new List<KeyValuePair<Point2d, string>>();
                    foreach (KeyValuePair<Point2d, double> c in n.Tron.OrderByDescending(c => c.Value))
                    {
                        if (them.TrucNhan.Any(b => b.Key.GetDistanceTo(c.Key) <= n.Tol * 50)) continue;
                        string[] chu = n.NhanTruc.Where(p => p.Key.GetDistanceTo(c.Key) <= c.Value).Select(p => p.Value.ToUpperInvariant()).Distinct().ToArray(); // hai bóng cùng tên chồng nhau (một trong block nền, một chèn thẳng) là một
                        if (chu.Length == 1) them.TrucNhan.Add(new KeyValuePair<Point2d, string>(c.Key, chu[0]));
                    }
                    List<double>[] truc;
                    khungTruc = KhungTruc(n.MocTruc, HeSoMet(db), hopChon, out truc);
                    // Dựng bằng mọi nét liền (không có layer tường): nét thẳng ≥ 3 m trùng đường trục (lệch ≤ 5 mm) là trục, không phải tường.
                    if (khungTruc != null && !n.ChiTuong)
                    {
                        double sai = 0.005 / HeSoMet(db), dai = 3 / HeSoMet(db);
                        int truoc = doan.Count;
                        doan.RemoveAll(s => s[0].GetDistanceTo(s[1]) >= dai
                            && ((Math.Abs(s[0].Y - s[1].Y) <= sai && truc[1].Any(y => Math.Abs(s[0].Y - y) <= sai))
                             || (Math.Abs(s[0].X - s[1].X) <= sai && truc[0].Any(x => Math.Abs(s[0].X - x) <= sai))));
                        boTruc = truoc - doan.Count;
                    }
                    if (coDam || damThem != null)
                    {
                        List<Point2d[]> dd = new List<Point2d[]>();
                        if (coDam)
                        {
                            HashSet<string> cu = n.Mau;
                            bool ct = n.ChiTuong;
                            n.Mau = damMau; n.ChiTuong = false; n.DocDam = true;
                            foreach (Entity e in ds) { n.LopKhoiDam = lopDam != null && e.ObjectId == khoiDam ? lopDam : null; ThuNet(n, e, ObjectId.Null, ObjectId.Null, null, 0, dd); }
                            n.Mau = cu; n.ChiTuong = ct; n.DocDam = false; n.LopKhoiDam = null;
                        }
                        demDam = new int[2];
                        damSau = new List<Point2d[]>();
                        foreach (Point2d[] s in dd)
                            if (giuDam == null || giuDam(s)) { damSau.Add(s); demDam[0]++; }
                            else demDam[1]++;
                        if (damThem != null) { damSau.AddRange(damThem); demDam[0] += damThem.Count; } // nét chọn tay: người gọi đã bỏ dầm nông
                    }
                    oX = TachOX(doan, n.Tol);
                    // Karaoke 123 tầng 2 (23/11): dấu X vẽ trên layer trục hoặc layer thường (lượt chỉ-tường) cũng là ô X.
                    List<Point2d[]> tamX = new List<Point2d[]>(netBo);
                    tamX.AddRange(phu);
                    tamX.AddRange(doan);
                    // Chỉ nhận ô thông tầng từ nguồn này (trường học khung 6: 40 block "ống thoát nước" có dấu X ~1 m thành giếng giả, bỏ nhầm 5 phòng).
                    List<List<Point2d>> xTam = TachOX(tamX, n.Tol);
                    List<List<Point2d>> xMoi = xTam.Where(o => !OXKhongRai(o, HeSoMet(db))).ToList();
                    List<List<Point2d>> xThuong = xTam.Where(o => OXKhongRai(o, HeSoMet(db))).ToList(); // X cỡ giếng layer thường: xét theo mặt kín bên dưới
                    // Người dùng 23/11: sảnh / lỗ thông tầng (ô X lớn) là VÙNG RẢI RIÊNG (đầu báo lắp ở đỉnh sảnh); chỉ giếng thang máy không rải.
                    them.ThongTang = oX.Where(o => !OXKhongRai(o, HeSoMet(db))).Concat(xMoi).ToList();
                    oX = oX.Where(o => OXKhongRai(o, HeSoMet(db))).ToList();
                    // Người dùng 28/11 (TESTVUNGBCHAY): ram dốc nhận theo HÌNH (chevron nét xiên lặp đều); dấu X nét khuất (ô thông tầng, hộp kỹ thuật, ram).
                    // Dấu X nằm trong ram là của ram (ram không vùng). X nét khuất cỡ giếng để riêng (OXNho): không rải nhưng không làm "giếng thang máy"
                    // cho luật sảnh thang (phòng sát hộp kỹ thuật không bị bỏ như sảnh thang máy).
                    List<List<Point2d>> ram = new[] { phu.Concat(doan), netVKhuat.Concat(netKhuat) } // nét liền, nét khuất đo riêng: ram vẽ hai lần trùng chỗ thì trộn chung mất bước đều
                        .SelectMany(s => RamDoc(s.ToList(), HeSoMet(db))).Select(h => h.ToList()).ToList();
                    them.RamHatch = RamHatch(n, phu.Concat(doan).ToList(), HeSoMet(db)).Where(h => !ram.Any(r => TrongDaGiac(r, TamO(h)))).ToList();
                    ram.AddRange(them.RamHatch);
                    them.RamDoc = ram;
                    Func<List<Point2d>, bool> trongRam = o => ram.Any(h => TrongDaGiac(h, TamO(o)));
                    oX.RemoveAll(o => trongRam(o));
                    them.ThongTang.RemoveAll(o => trongRam(o));
                    double xTrung = 0.3 / HeSoMet(db);
                    List<List<Point2d>> xCu = oX.Concat(them.ThongTang).ToList();
                    foreach (List<Point2d> o in OXKhuat(netKhuat, n.Tol))
                    {
                        Point2d c = new Point2d(o.Average(q => q.X), o.Average(q => q.Y));
                        if (trongRam(o) || xCu.Any(x => new Point2d(x.Average(q => q.X), x.Average(q => q.Y)).GetDistanceTo(c) <= xTrung)) continue;
                        xCu.Add(o); // X vẽ trùng trên hai xref (TUONG + TL): nhận một lần
                        if (OXKhongRai(o, HeSoMet(db))) them.OXNho.Add(o); else them.ThongTang.Add(o);
                    }
                    oX.AddRange(n.GiengThang); // giếng thang máy: không rải trong giếng, như ô X
                    them.ThangBo = new List<Point2d[]>(n.ThangBo);
                    them.ThangXoay = new Dictionary<Point2d[], Point2d[]>(n.ThangXoay); them.ThangHuong = new Dictionary<Point2d[], Vector2d>(n.ThangHuong); them.ThangKhuat = new List<Point2d[]>(n.ThangKhuat);
                    them.Cua = new List<Point2d[]>(n.Cua);
                    them.Sanh = new List<Point2d>(n.Sanh);
                    // vòng, ô có chữ ngắn ngay giữa là nhãn cửa, nhãn thiết bị ("EI60"), không phải bồn cầu, lavabo (29/12, phòng máy phát điện nhà phố mất vùng)
                    them.VatDung = n.VatDung.Where(p => !n.ChuNgan.Any(c => c.GetDistanceTo(p) * HeSoMet(db) <= 0.1)).ToList();
                    them.HinhWc = ThietBiWc(n.NetNho, 0.002 / n.Tol, n.Tol);
                    n.NetNho = null;
                    them.NetCabin = n.NetCabin; n.NetCabin = null;
                    them.Doan = doan;
                    gach = new List<List<Point2d>>(n.GachCheo);
                    if (doan.Count >= 3)
                        mat = matKhoiCung ? MatKhoiCung(db, tr, hopChon, doan, them.CumThang)
                            : CacMat(doan, n.Tol, HO_CUA_M / HeSoMet(db), n.Cua, HO_CUA_MAX_M / HeSoMet(db), netCot, KHE_VACH_M / HeSoMet(db), n.ThangBo, phu).Select(v => BoThangHang(v, n.Tol)).ToList();
                    // Ô thông tầng không thành mặt kín (Karaoke 123: cạnh trên là thang hở, góc cửa kính hở): dựng mặt từ khung dấu X + nét bên trong
                    // (mép thang, lan can), lấy mặt lớn nhất = đường bao bám mép thang (người dùng 23/11, đường đỏ).
                    foreach (List<Point2d> o in them.ThongTang)
                    {
                        Point2d tam = TamO(o);
                        if (mat.Any(f => DienTichDaGiac(f) * Math.Pow(HeSoMet(db), 2) >= 1 && TrongDaGiac(f, tam))) continue;
                        mat.Add(MatThongTang(o, phu.Concat(doan), n.Tol, HO_CUA_M / HeSoMet(db)));
                    }
                    // Người dùng 28/11 (TESTVUNGBCHAY lửng trục 6–7/A–B): dấu X nét khuất vẽ LỆCH (hai nét dài 6 và 4,8 m, cắt nhau ở 40 % / 58 %, một đầu giữa cạnh)
                    // không qua được OXKhuat: nhận theo MẶT kín chứa giao điểm, bốn đầu nằm trên viền mặt (≤ 0,3 m), mỗi nét ≥ 1/2 đường chéo hộp mặt.
                    foreach (List<Point2d> o in OXMat(netKhuat, mat, n.Tol, HeSoMet(db), matKhoiCung ? nenKhoiRai : null))
                    {
                        if (trongRam(o) || oX.Concat(them.ThongTang).Concat(them.OXNho).Any(x => TrongDaGiac(o, TamO(x)))) continue;
                        List<Point2d> hb = new List<Point2d> { new Point2d(o.Min(q => q.X), o.Min(q => q.Y)), new Point2d(o.Max(q => q.X), o.Min(q => q.Y)),
                            new Point2d(o.Max(q => q.X), o.Max(q => q.Y)), new Point2d(o.Min(q => q.X), o.Max(q => q.Y)) };
                        if (OXKhongRai(hb, HeSoMet(db))) them.OXNho.Add(o); else them.ThongTang.Add(o);
                    }
                    // Căn hộ 27/12 (ô X 7–26 m² thành vùng): TachOX đòi đầu X chạm nét tường, hai nét cắt giữa nhau. Tường nằm trên layer bị bỏ (LOP_BO) thì
                    // doan không có nét tường, ô méo thì X vẽ lệch: xét lại theo mặt khối cứng. Có bậc thang bên trong thì không đụng tới; có cửa có cánh thì là phòng: giữ vùng, ghi dấu soát.
                    // Mặt trừ dấu X còn mảnh rộng TB từ 0,6 m (hành lang sau lan can một nét) thì ô là tứ giác X, KhoetOX giữ mảnh đó; không còn thì ô là cả mặt. Từ 3 nét chéo song song: gạch lát, hatch nổ.
                    // Cách cũ cũng xét (29/12: văn phòng tầng lửng ô X hình thang 23,8 m² còn vùng, không dấu soát, vì khối cứng không dựng được mặt nào ở đó).
                    {
                        double mX = HeSoMet(db);
                        NenKhoi nX = matKhoiCung ? nenKhoiRai : null;
                        List<List<Point2d>> hinhX = new List<List<Point2d>>(), khong = new List<List<Point2d>>();
                        List<List<Point2d>> matX = OXMat(tamX.Where(q => { Vector2d z = q[1] - q[0]; return z.Length * mX >= 2 && Math.Abs(z.X) > 0.2 * z.Length && Math.Abs(z.Y) > 0.2 * z.Length; }).ToList(), mat.Where(f => Math.Abs(DienTichDaGiac(f)) * mX * mX >= 1).ToList(), n.Tol, mX, nX, hinhX);
                        for (int i = 0; i < matX.Count; i++)
                        {
                            List<Point2d> o = matX[i], x4 = hinhX[i];
                            if (trongRam(o) || oX.Concat(them.ThongTang).Concat(them.OXNho).Any(x => TrongDaGiac(o, TamO(x)))
                                || (nX != null ? nX.Bac.Count(b => TrongDaGiac(o, b[0] + (b[1] - b[0]) * 0.5)) >= 4 : OXCoThang(o, them, mX))) continue;
                            if (new[] { 0, 1 }.Any(k =>
                            {
                                Vector2d d = (x4[k + 2] - x4[k]).GetNormal();
                                List<double> xa = tamX.Where(q => q[0].GetDistanceTo(q[1]) * mX >= 0.5 && Math.Abs((q[1] - q[0]).GetNormal().DotProduct(d)) > 0.999 && TrongDaGiac(o, q[0] + (q[1] - q[0]) * 0.5)).Select(q => d.X * (q[0].Y - x4[k].Y) - d.Y * (q[0].X - x4[k].X)).OrderBy(z => z).ToList();
                                return xa.Where((z, j) => j == 0 || z - xa[j - 1] > 0.1 / mX).Count() >= 3; // nét vẽ trùng trên hai xref chỉ tính một
                            })) continue;
                            if (nX != null ? CuaCanhTren(nX, o) : n.Cua.Any(h => CuaCham(o, h, 0.3 / mX))) { them.SoatX.Add(o); continue; }
                            // dấu X hay vẽ thụt vài cm: kéo góc về đầu nét, góc mặt gần nhất (≤ 0,3 m như OXMat) để mép hành lang nằm đúng lan can
                            Vector2d c0 = (x4[2] - x4[0]).GetNormal(), c1 = (x4[3] - x4[1]).GetNormal();
                            List<Point2d> dau = (nX != null ? nX.Net : doan).Where(q => q[0].GetDistanceTo(q[1]) > 0 && new[] { c0, c1 }.All(d => Math.Abs((q[1] - q[0]).GetNormal().DotProduct(d)) <= 0.999)).SelectMany(q => q).Concat(o).ToList();
                            List<Point2d> bam = x4.Select(p => dau.Where(q => q.GetDistanceTo(p) <= 0.3 / mX).OrderBy(q => q.GetDistanceTo(p)).DefaultIfEmpty(p).First()).ToList();
                            if (DtChung(bam, x4) >= 0.8 * Math.Abs(DienTichDaGiac(x4))) x4 = bam;
                            // hộp bao bốn góc theo cạnh dài nhất của mặt (như OXKhuat): X vẽ lệch thì phần tam giác thừa vẫn thuộc ô, không phải hành lang
                            Point2d[] dai = Enumerable.Range(0, o.Count).Select(j => new[] { o[j], o[(j + 1) % o.Count] }).OrderByDescending(q => q[0].GetDistanceTo(q[1])).First();
                            Vector2d u = (dai[1] - dai[0]).GetNormal(), v = u.GetPerpendicularVector();
                            double u0 = x4.Min(q => (q - dai[0]).DotProduct(u)), u1 = x4.Max(q => (q - dai[0]).DotProduct(u)), v0 = x4.Min(q => (q - dai[0]).DotProduct(v)), v1 = x4.Max(q => (q - dai[0]).DotProduct(v));
                            x4 = new List<Point2d> { dai[0] + u * u0 + v * v0, dai[0] + u * u1 + v * v0, dai[0] + u * u1 + v * v1, dai[0] + u * u0 + v * v1 };
                            if (KhoetOX(new List<List<Point2d>> { o }, new List<List<Point2d>> { x4 }, khong, khong, khong, khong, mX, new HashSet<List<Point2d>>(), new List<string>(), new List<string>(), new List<List<Point2d>> { x4 }, new List<string>()).Count > 0) o = x4;
                            them.ThongTang.Add(o); // cả ô cỡ giếng: OXNho bỏ vùng không in, không xét tên phòng
                            them.XLon.Add(o);
                        }
                    }
                    // 30/11 (hình phòng gieng_X: giếng 1,85 x 1,85 m vách 100, dấu X trên layer thường): X cỡ giếng ngoài layer tường chỉ là ô X khi BỐN đầu X là bốn
                    // góc một mặt kín (đỉnh mặt cách đầu X ≤ 50 mm, diện tích mặt lệch hộp X ≤ 5 %, ≥ 1,5 m²): không rải, khoét khỏi phòng kề (như OXNho).
                    // Block ống thoát nước có X ~1 m (trường học khung 6) không nằm gọn trong một mặt kín riêng cỡ đó: không nhận.
                    foreach (List<Point2d> o in xThuong)
                    {
                        double ao = Math.Abs(DienTichDaGiac(o)), mm = HeSoMet(db), e = 0.05 / mm;
                        if (ao * mm * mm < 1.5 || trongRam(o)) continue;
                        List<Point2d> cha = oX.Concat(them.ThongTang).Concat(them.OXNho).FirstOrDefault(x => TrongDaGiac(x, TamO(o)));
                        if (cha != null && (!OXCoGieng(o, mm) || OXCoGieng(cha, mm))) continue;
                        List<List<Point2d>> vao = cha == null ? them.OXNho : them.GiengX;
                        if (mat.Any(f => Math.Abs(Math.Abs(DienTichDaGiac(f)) - ao) <= 0.05 * ao && o.All(q => f.Any(v => v.GetDistanceTo(q) <= e)))) { vao.Add(o); continue; }
                        // Sửa vòng 1 (review 01/12 mục 8, soát S3; khung 7 hoc_bao_chay): X vẽ trong CABIN thang máy (layer trục / thường, 1,6 x 2,2 m) nằm trong giếng
                        // 2,2 x 3,1 m dựng từ tường: mặt kín nhỏ nhất chứa X cỡ giếng (hộp ≤ 4 x 4 m, ≤ 12 m²), X phủ ≥ 40 % mặt (cabin chiếm phần lớn giếng; bàn,
                        // hatch vẽ chéo trong phòng nhỏ thì phòng có cửa), KHÔNG có ký hiệu cửa (cung cánh, block cửa) chồng mặt ⇒ cả MẶT là ô X (không rải).
                        List<Point2d> fx = mat.Where(f => Math.Abs(DienTichDaGiac(f)) >= 0.95 * ao && TrongDaGiac(f, TamO(o))).OrderBy(f => Math.Abs(DienTichDaGiac(f))).FirstOrDefault();
                        if (fx == null) continue;
                        double fx0 = fx.Min(q => q.X), fy0 = fx.Min(q => q.Y), fx1 = fx.Max(q => q.X), fy1 = fx.Max(q => q.Y), af = Math.Abs(DienTichDaGiac(fx));
                        if ((fx1 - fx0) * mm > 4 || (fy1 - fy0) * mm > 4 || af * mm * mm > 12 || ao < 0.4 * af) continue;
                        if (n.Cua.Any(h => Math.Max(0, Math.Min(h[1].X, fx1) - Math.Max(h[0].X, fx0)) * Math.Max(0, Math.Min(h[1].Y, fy1) - Math.Max(h[0].Y, fy0))
                            >= 0.2 * (h[1].X - h[0].X) * (h[1].Y - h[0].Y))) continue;
                        vao.Add(fx);
                    }
                    if (hopChon != null)
                        mat = mat.Where(v => { Point2d c = DiemTrongMat(v); return c.X >= hopChon[0] && c.X <= hopChon[2] && c.Y >= hopChon[1] && c.Y <= hopChon[3] && !NgoaiKhungRai(c.X, c.Y, c.X, c.Y, 0); }).ToList();
                    // Layer tên tường chỉ chứa block cửa (Karaoke ABC, file_cad_test 20/11): lượt chỉ-tường ra toàn mặt vụn, không phòng thật nào
                    // -> bỏ, lượt sau dựng bằng mọi nét liền (như VungTaiDiem). Trước đây "mọi phòng" ra 0 vùng.
                    if (n.ChiTuong && PhongThat(mat, HeSoMet(db)).Count == 0) mat = new List<List<Point2d>>();
                }
                // Vùng vẽ sẵn + dầm: chia từng vùng theo dầm sâu (5.9.1.1.6 d) thành khoang.
                if (co.Count > 0 && (coDam || damThem != null))
                {
                    List<Point2d[]> dd = new List<Point2d[]>();
                    if (coDam)
                    {
                        n.Mau = damMau; n.ChiTuong = false; n.DocDam = true;
                        foreach (Entity e in ds) { n.LopKhoiDam = lopDam != null && e.ObjectId == khoiDam ? lopDam : null; ThuNet(n, e, ObjectId.Null, ObjectId.Null, null, 0, dd); }
                        n.Mau = mau; n.DocDam = false; n.LopKhoiDam = null;
                    }
                    List<Point2d[]> sau = new List<Point2d[]>();
                    foreach (Point2d[] s in dd)
                        if (giuDam == null || giuDam(s)) { sau.Add(s); demDam[0]++; }
                        else demDam[1]++;
                    if (damThem != null) { sau.AddRange(damThem); demDam[0] += damThem.Count; }
                    damSau = sau; // người gọi ghép tim dầm (đầu báo trên dầm) và mốc dim mép dầm
                    List<List<Point2d>> moi = new List<List<Point2d>>();
                    foreach (List<Point2d> z in co)
                    {
                        List<List<Point2d>> k = ChiaKhoang(z, sau, n.Tol, HeSoMet(db));
                        moi.AddRange(k);
                        if (k.Count > 1) foreach (List<Point2d> kc in k) khoang[kc] = z;
                    }
                    co = moi;
                }
                // Vùng vẽ sẵn: lượt dựng tường không chạy, đọc riêng cột (L2 MaiKeo chia khoang theo hàng cột) và chữ khu, tên phòng.
                if (co.Count > 0)
                {
                    n.Mau = null; n.BoMau = null; n.ChiTuong = false; n.DocDam = false; n.LopKhoiDam = null;
                    n.CotUng.Clear(); n.KhuTen.Clear(); n.TenPhong.Clear(); n.TenHop.Clear(); n.ChuTho.Clear(); n.TenKhoang.Clear(); n.TenChu.Clear(); n.ChuChen.Clear(); n.TenTam.Clear(); n.ChuLaKhu.Clear(); n.NhanCua.Clear(); n.TenCan.Clear(); n.ChuHanhLang.Clear(); n.TenTang.Clear(); n.RamChu.Clear(); n.ChuBep.Clear();
                    n.GomCot = true;
                    List<Point2d[]> bo = new List<Point2d[]>();
                    foreach (Entity e in ds) ThuNet(n, e, ObjectId.Null, ObjectId.Null, null, 0, bo);
                    n.GomCot = false;
                    them.Cot = new List<Point2d>();
                    TachCot(n, them.Cot);
                }
                them.KhuTen = new List<KeyValuePair<Point2d, string>>(n.KhuTen);
                them.TenPhong = new List<Point2d>(n.TenPhong); them.TenHop = new List<KeyValuePair<List<Point2d>, string>>(n.TenHop); them.ChuTho = new List<KeyValuePair<Point2d, string>>(n.ChuTho); them.TenKhoang = new List<Point2d>(n.TenKhoang);
                them.TenChu = new List<Point2d>(n.TenChu); them.TenTam = new List<Point2d>(n.TenTam); them.ChuLaKhu = new HashSet<Point2d>(n.ChuLaKhu); them.NhanCua = new HashSet<Point2d>(n.NhanCua); them.TenCan = new List<Point2d>(n.TenCan);
                them.ChuHanhLang = new List<Point2d>(n.ChuHanhLang);
                them.TenTang = new List<KeyValuePair<Point2d, double>>(n.TenTang);
                them.RamChu = new List<Point2d>(n.RamChu);
                them.ChuBep = new List<Point2d>(n.ChuBep);
                khuKhong = new List<Point2d>(n.KhuKhong);
                them.KhuChu = new List<Point2d>(n.KhuChu);
                them.KhuWc = new List<Point2d>(n.KhuWc); them.KhuWcMoi = new List<Point2d>(n.KhuWcMoi); them.SoPhong = new List<Point2d>(n.SoPhong);
                double mc = HeSoMet(db);
                foreach (KeyValuePair<Point2d, Point2d> kv in n.ChuChen)
                {
                    Point2d q = ChuVeO(mat, kv.Key, kv.Value, mc, matKhoiCung ? nenKhoiRai : null);
                    if (q != kv.Key) them.ChuDoi[kv.Key] = q;
                }
                if (them.ChuDoi.Count > 0)
                {
                    foreach (List<Point2d> l in new[] { khuKhong, them.KhuChu, them.KhuWc, them.KhuWcMoi, them.SoPhong, them.TenPhong, them.TenChu, them.TenTam, them.ChuHanhLang })
                        for (int i = 0; i < l.Count; i++) { Point2d q; if (them.ChuDoi.TryGetValue(l[i], out q)) l[i] = q; }
                    foreach (Point2d t in them.ChuLaKhu.Where(them.ChuDoi.ContainsKey).ToList()) them.ChuLaKhu.Add(them.ChuDoi[t]);
                    foreach (Point2d t in them.NhanCua.Where(them.ChuDoi.ContainsKey).ToList()) them.NhanCua.Add(them.ChuDoi[t]);
                }
                tr.Commit();
            }
        }

        /// Vùng z cắt bởi các đoạn dầm: khoang là mặt nằm trong z, bỏ lòng dầm và dải hẹp (PhongThat: rộng TB < 1 m). Không chia được thì trả z.
        static List<List<Point2d>> ChiaKhoang(List<Point2d> z, List<Point2d[]> dam, double tol, double m)
        {
            double x0 = z.Min(p => p.X), y0 = z.Min(p => p.Y), x1 = z.Max(p => p.X), y1 = z.Max(p => p.Y);
            List<Point2d[]> s = new List<Point2d[]>();
            for (int i = 0; i < z.Count; i++) s.Add(new[] { z[i], z[(i + 1) % z.Count] });
            // KOCHAM 16/11: nét dầm sơ đồ dừng ở mặt cột, cách dầm biên 200 mm, khoang không khép: kéo dài mỗi đầu 0,4 m (đoạn thò ra không chia khoang).
            double e = 0.4 / m;
            s.AddRange(dam.Where(d => Math.Max(d[0].X, d[1].X) >= x0 - e && Math.Min(d[0].X, d[1].X) <= x1 + e && Math.Max(d[0].Y, d[1].Y) >= y0 - e && Math.Min(d[0].Y, d[1].Y) <= y1 + e)
                .Select(d => { Vector2d u = (d[1] - d[0]).GetNormal() * e; return new[] { d[0] - u, d[1] + u }; }));
            if (s.Count == z.Count) return new List<List<Point2d>> { z };
            // Ô 1,8 x 1,8 m (rộng TB 0,9 m, 5.9.1.1.6 c) vẫn là khoang: ngưỡng 0,5 m² / rộng 0,4 m; lòng dầm (cả dầm bẹt 1400) bỏ theo tim dầm.
            List<double> nua = new List<double>();
            List<Point2d[]> tim = TimDam(s.Skip(z.Count).ToList(), m, nua);
            List<List<Point2d>> f = PhongThat(CacMat(s, tol, HO_CUA_M / m).Select(v => BoThangHang(v, tol)).ToList(), m, 0.5, 0.4)
                .Where(v => { Point2d c = DiemTrongMat(v); return TrongDaGiac(z, c) && !Enumerable.Range(0, tim.Count).Any(i => CachDoan(tim[i], c) < nua[i] - tol); }).ToList();
            return f.Count > 1 ? f : new List<List<Point2d>> { z };
        }

        /// Vùng PCCC_VUNG vẽ sẵn (polyline kín, tròn) trong không gian hiện hành.
        static List<List<Point2d>> VungCoSan(Database db)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e == null || !string.Equals(e.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) continue;
                    Polyline pl = e as Polyline;
                    Circle ci = e as Circle;
                    if (KinPl(pl)) kq.Add(DinhPl(pl));
                    else if (ci != null) kq.Add(DaGiacTron(ci, 72));
                }
                tr.Commit();
            }
            return kq;
        }

        /// Người dùng 16/11 (chép nét PCCC_VUNG vào mặt bằng làm hướng dẫn, lượt sau plugin vẫn tự dựng phòng rồi vẽ chồng): vùng vẽ sẵn có điểm trong nằm trong
        /// một phòng tự dựng và không rộng quá 1,3 lần phòng đó (vẽ lại hoặc chia phòng, không phải khung bao cả tầng) thì thay phòng đó; daCo = vùng không vẽ lại.
        static List<List<Point2d>> TheoVungCoSan(List<List<Point2d>> phong, List<List<Point2d>> coSan, HashSet<List<Point2d>> daCo)
        {
            Dictionary<List<Point2d>, List<List<Point2d>>> thay = new Dictionary<List<Point2d>, List<List<Point2d>>>();
            foreach (List<Point2d> z in coSan)
            {
                Point2d c = DiemTrongMat(DienTichDaGiac(z) < 0 ? Enumerable.Reverse(z).ToList() : z);
                List<Point2d> r = phong.Where(f => TrongDaGiac(f, c)).OrderBy(f => Math.Abs(DienTichDaGiac(f))).FirstOrDefault();
                if (r == null || Math.Abs(DienTichDaGiac(z)) > 1.3 * Math.Abs(DienTichDaGiac(r))) continue;
                List<List<Point2d>> l;
                if (!thay.TryGetValue(r, out l)) { l = new List<List<Point2d>>(); thay[r] = l; }
                l.Add(z);
                daCo.Add(z);
            }
            return phong.SelectMany(f => thay.ContainsKey(f) ? thay[f] : new List<List<Point2d>> { f }).ToList();
        }

        // shortcut: ngưỡng cụm cố định (hộp bao cách ≤ cach, cụm < 20 % cụm lớn nhất); nhà nhỏ tách rời (nhà bảo vệ) bị bỏ thì bấm điểm trong phòng đó.
        /// Người dùng 16/11: quét cả block tờ rồi Enter mọi phòng thì nhận cả phòng trong hình chi tiết, mặt cắt ngoài mặt bằng. Gom phòng thành cụm
        /// (hộp bao cách nhau ≤ cach), giữ cụm có tổng diện tích ≥ 20 % cụm lớn nhất.
        /// giu (L8, người dùng duyệt 20/11): phòng giữ dù cụm nhỏ (phòng có tên "PHÒNG", vd văn phòng ở góc ngoài khối xưởng) khi hộp bao cách cụm lớn ≤ ganTen.
        /// Review 21/11: không giới hạn thì phòng có tên trong hình chi tiết cách mặt bằng 20 m cũng được rải (lỗi 16/11 quay lại).
        /// noi (27/12): sân vừa bỏ theo chữ (không gồm mái che, phòng bơm: chúng nối hiên, hình rời vào xưởng Quyết Thắng): chỉ nối các phòng hai bên thành một cụm, không tính diện tích; thiếu nó thì nhà sau sân giữa của nhà ống bị bỏ như hình chi tiết.
        // shortcut: TEN_PHONG_GAN_M cố định 10 m (ca 14: nhà văn phòng cách xưởng 4 m); hình chi tiết đặt gần hơn thì bấm điểm / xoá đầu báo ở đó.
        const double TEN_PHONG_GAN_M = 10;
        static List<List<Point2d>> CumChinh(List<List<Point2d>> ds, double cach, out int boPhong, out int boCum, Func<List<Point2d>, bool> giu = null, double ganTen = 0, List<List<Point2d>> noi = null)
        {
            int n = ds.Count, n1 = n + (noi == null ? 0 : noi.Count);
            double[][] hb = ds.Concat(noi ?? new List<List<Point2d>>()).Select(d => new[] { d.Min(p => p.X), d.Min(p => p.Y), d.Max(p => p.X), d.Max(p => p.Y) }).ToArray();
            Func<int, int, double, bool> gan = (i, j, d) => hb[i][0] <= hb[j][2] + d && hb[j][0] <= hb[i][2] + d && hb[i][1] <= hb[j][3] + d && hb[j][1] <= hb[i][3] + d;
            int[] cha = Enumerable.Range(0, n1).ToArray();
            Func<int, int> goc = null;
            goc = i => cha[i] == i ? i : (cha[i] = goc(cha[i]));
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                    if (gan(i, j, cach)) cha[goc(i)] = goc(j);
            // mốc 20 % lấy trước khi nối qua sân: hai khối 60 + 60 m² hai bên sân mà cộng làm một thì nhà nhỏ 20 m² đứng riêng rơi xuống dưới mốc
            double lon = n == 0 ? 0 : Enumerable.Range(0, n).GroupBy(i => goc(i)).Max(g => g.Sum(i => Math.Abs(DienTichDaGiac(ds[i]))));
            for (int i = 0; i < n1; i++)
                for (int j = Math.Max(i + 1, n); j < n1; j++)
                    if (gan(i, j, cach)) cha[goc(i)] = goc(j);
            Dictionary<int, double> dt = new Dictionary<int, double>();
            for (int i = 0; i < n; i++) { int g = goc(i); double a; dt.TryGetValue(g, out a); dt[g] = a + Math.Abs(DienTichDaGiac(ds[i])); }
            bool[] cumLon = Enumerable.Range(0, n).Select(i => dt[goc(i)] >= 0.2 * lon).ToArray();
            bool[] con = Enumerable.Range(0, n).Select(i => cumLon[i] || (giu != null && giu(ds[i]) && Enumerable.Range(0, n).Any(j => cumLon[j] && gan(i, j, ganTen)))).ToArray();
            List<List<Point2d>> kq = Enumerable.Range(0, n).Where(i => con[i]).Select(i => ds[i]).ToList();
            boPhong = n - kq.Count;
            boCum = Enumerable.Range(0, n).Where(i => !con[i]).Select(i => goc(i)).Distinct().Count();
            return kq;
        }

        // shortcut: ngưỡng phòng cố định (rộng trung bình 2A/P ≥ 1 m, ≥ 1 m²); WC, hộp kỹ thuật hẹp hơn thì bấm điểm hoặc vẽ polyline PCCC_VUNG.
        /// Mặt là phòng thật: bỏ lòng tường, cột; bỏ mặt CHỨA phòng khác (khung giấy, vòng tường ngoài tách rời; sảnh có lõi thang ở giữa thì bấm điểm).
        static List<List<Point2d>> PhongThat(List<List<Point2d>> mat, double m, double aMin = 1, double rongMin = 1)
        {
            List<List<Point2d>> ung = mat.Where(v =>
            {
                double a = DienTichDaGiac(v) * m * m, p = 0;
                for (int i = 0; i < v.Count; i++) p += v[i].GetDistanceTo(v[(i + 1) % v.Count]) * m;
                // 2a/p ≈ bề rộng dải dài nhưng chỉ bằng nửa cạnh ô vuông: ô giao hành lang 2,0 x 1,8 m ra 0,95 < 1 bị bỏ như dải tường (Karaoke 123, 21/11,
                // mẫu có đầu báo; ô 1,8 x 1,8 m viền khấc cột còn thấp hơn). Ô ≥ 3 m² có diện tích / cạnh dài hộp bao ≥ 1,5 x ngưỡng thì giữ;
                // dải tường (dài, kể cả xiên, chữ L), hộp gen nhỏ vẫn bỏ.
                double dx = (v.Max(z => z.X) - v.Min(z => z.X)) * m, dy = (v.Max(z => z.Y) - v.Min(z => z.Y)) * m;
                return a >= aMin && (2 * a / p >= rongMin || (a >= 3 && a / Math.Max(dx, dy) >= 1.5 * rongMin));
            }).ToList();
            Func<List<Point2d>, Point2d> diemTrong = g =>
            {
                Vector2d c = g[1] - g[0]; // mặt ngược chiều kim đồng hồ: lòng mặt ở bên trái cạnh
                return g[0] + c * 0.5 + new Vector2d(-c.Y, c.X) * Math.Min(0.01, 0.01 / m / c.Length); // lùi tối đa 10 mm: 1 % cạnh 20 m là 200 mm, vượt bề dày tường bao nên phòng sát tường bị coi là chứa vòng tường ngoài
            };
            return ung.Where(f => !ung.Any(g => g != f && TrongDaGiac(f, diemTrong(g)))).ToList();
        }

        /// Bề rộng hẹp nhất của đa giác: nhỏ nhất theo phương pháp tuyến của từng cạnh (đơn vị bản vẽ). Dải 0,8 x 5 m ra 0,8; xoay 45° vẫn 0,8.
        static double RongHepNhat(List<Point2d> f)
        {
            double tot = double.MaxValue;
            for (int i = 0; i < f.Count; i++)
            {
                Vector2d d = f[(i + 1) % f.Count] - f[i];
                if (d.Length < 1e-9) continue;
                Vector2d u = new Vector2d(-d.Y, d.X) / d.Length;
                double a = f.Min(q => (q - f[i]).DotProduct(u)), b = f.Max(q => (q - f[i]).DotProduct(u));
                tot = Math.Min(tot, b - a);
            }
            return tot == double.MaxValue ? 0 : tot;
        }

        /// Người dùng 21/11 tối (tự sửa vùng tầng 2 Karaoke 123): mặt chỉ ngăn với phòng bằng CẦU khép khe (chỗ chung không có nét thật) là cùng không gian.
        /// (a) Mặt PhongThat bỏ, 0,8–6 m², rộng TB 2A/P ≥ 0,5 m (sảnh nhỏ trước cửa WC), không chứa dấu hiệu WC: gộp vào phòng gốc kề lớn nhất. Một lượt, chỉ
        /// xét phòng gốc: buồng xí sau sảnh (chỉ kề sảnh) không bị kéo theo. (b) Phòng ≤ 4 m² (ô giao hành lang) gộp vào phòng kề lớn nhất; hai dải hẹp
        /// (rộng TB ≤ 2,5 m, hành lang) kề nhau qua cầu gộp làm một.
        /// Buồng xí nhận theo dấu hiệu WC (GomKhu) hoặc hình kín cỡ bồn cầu / lavabo bên trong (GomVatDung).
        /// shortcut: sảnh có lavabo đặt trong cũng không gộp (người dùng vẽ tay); buồng xí trống không vật dụng kề thẳng phòng qua cầu thì bị gộp: xoá tay.
        static List<List<Point2d>> GopMatNho(List<List<Point2d>> mat, List<List<Point2d>> pt, List<Point2d[]> doan, List<Point2d> khuKhong, List<Point2d> vatDung, double m, out int gopSanh, out int gopNho, out int oCua, List<Point2d[]> cua = null, List<Point2d[]> lanCan = null, List<List<Point2d>> thongTang = null,
            List<Point2d[]> thang = null, HashSet<List<Point2d>> sanhThang = null, List<Point2d> hinhWc = null, NhanMieng mieng = null)
        {
            gopSanh = 0; gopNho = 0; oCua = 0;
            // Người dùng 30/11: mặt chứa thiết bị WC nhận theo hình (ThietBiWc) là WC: không gộp vào phòng kề ở (a), (b) (bỏ riêng ở Rai.cs bo_wc_hinh).
            if (hinhWc == null) hinhWc = new List<Point2d>();
            vatDung = vatDung.Concat(hinhWc).ToList();
            if (doan == null || doan.Count == 0) return pt; // không biết nét thật: không phân được cầu với tường 1 nét
            double tol = 0.002 / m;
            Func<List<Point2d>, List<Point2d>> ccw = f => { List<Point2d> g = new List<Point2d>(f); if (DienTichDaGiac(g) < 0) g.Reverse(); return g; };
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            Func<List<Point2d>, double> chu = f =>
            {
                double p = 0;
                for (int i = 0; i < f.Count; i++) p += f[i].GetDistanceTo(f[(i + 1) % f.Count]) * m;
                return p;
            };
            Func<List<Point2d>, double> rong = f => { double p = chu(f); return p > 0 ? 2 * dt(f) / p : 0; };
            // dải hành lang: rộng TB ≤ 2,5 m VÀ cạnh dài hộp bao ≥ 2,5 lần bề rộng (phòng 5,2 x 4,5 m: 2A/P 2,4 m, 5,2 < 6,0 không phải dải; đoạn 3,5 x 1,8 m giữa 2 cột là dải)
            Func<List<Point2d>, bool> dai = f => { double r = rong(f); return r <= 2.5 && Math.Max(f.Max(q => q.X) - f.Min(q => q.X), f.Max(q => q.Y) - f.Min(q => q.Y)) * m >= 2.5 * r; };
            Func<List<Point2d>, bool> ngang = f => f.Max(q => q.X) - f.Min(q => q.X) >= f.Max(q => q.Y) - f.Min(q => q.Y);
            Func<List<Point2d>, List<Point2d>, bool> hopCham = (a, b) => a.Max(q => q.X) >= b.Min(q => q.X) - tol && b.Max(q => q.X) >= a.Min(q => q.X) - tol
                && a.Max(q => q.Y) >= b.Min(q => q.Y) - tol && b.Max(q => q.Y) >= a.Min(q => q.Y) - tol;
            // Người dùng 26/11 (TESTBCHAY_20_11, ô 1,4 x 1,85 m trước buồng xí, vào từ phòng qua ô cửa có cánh: "không, phải tách riêng biệt"):
            // hai mặt mà cầu chung nằm ở Ô CỬA CÓ KÝ HIỆU CỬA (hộp cung cánh chạm cầu, phủ ≥ 80 % chiều dài cầu) là hai không gian: không gộp.
            // Sảnh WC mở (không cánh E22, hoặc cánh chỉ phủ một phần chỗ thông như Karaoke 123) vẫn gộp như cũ.
            Func<List<Point2d>, List<Point2d>, bool> cauCua = (a, b) =>
            {
                if (cua == null || cua.Count == 0) return false;
                for (int i = 0; i < a.Count; i++)
                {
                    Point2d p = a[i], q = a[(i + 1) % a.Count];
                    Vector2d d = q - p;
                    double L = d.Length;
                    if (L <= tol) continue;
                    d = d / L;
                    for (int j = 0; j < b.Count; j++)
                    {
                        Vector2d r = b[j] - p, s = b[(j + 1) % b.Count] - p;
                        if (Math.Abs(d.X * r.Y - d.Y * r.X) > tol || Math.Abs(d.X * s.Y - d.Y * s.X) > tol) continue;
                        double t0 = Math.Max(0, Math.Min(r.DotProduct(d), s.DotProduct(d))), t1 = Math.Min(L, Math.Max(r.DotProduct(d), s.DotProduct(d)));
                        if (t1 - t0 <= tol * 50) continue; // cầu < 0,1 m
                        Point2d c0 = p + d * t0, c1 = p + d * t1;
                        // phần hộp cửa chiếu lên phương cầu; cửa 2 cánh = hai hộp cung: cộng phần phủ của mọi cánh chạm cầu (review 28/11 mục 2, E50:
                        // hai cánh 1,3 m trên khe 2,6 m, mỗi cánh 50 % nhưng cùng phủ kín; trước 30/11 xét từng hộp nên bước (e) gộp 7,8 + 15 thành 22,8)
                        List<double[]> phu = new List<double[]>();
                        foreach (Point2d[] h in cua)
                        {
                            if (!CatHop(c0, c1, h, tol * 25)) continue;
                            double[] tg = { (h[0] - p).DotProduct(d), (new Point2d(h[1].X, h[0].Y) - p).DotProduct(d), (new Point2d(h[0].X, h[1].Y) - p).DotProduct(d), (h[1] - p).DotProduct(d) };
                            double a0 = Math.Max(t0, tg.Min()), a1 = Math.Min(t1, tg.Max());
                            if (a1 > a0) phu.Add(new[] { a0, a1 });
                        }
                        double tong = 0, den = double.MinValue;
                        foreach (double[] k in phu.OrderBy(k => k[0])) { double s0 = Math.Max(k[0], den); if (k[1] > s0) { tong += k[1] - s0; den = k[1]; } }
                        // ≥ 80 %: cánh phủ kín chỗ thông. Karaoke 123 T2 (sảnh WC người dùng bắt gộp): cánh 0,89 m đứng tự do, phía trên hở 0,6 m: 59 %, vẫn gộp.
                        if (tong >= 0.8 * (t1 - t0)) return true;
                    }
                }
                return false;
            };
            List<List<Point2d>> kq = pt.Select(ccw).ToList();
            // (a) sảnh nhỏ bị bỏ -> phòng gốc kề lớn nhất
            List<List<Point2d>> goc = new List<List<Point2d>>(kq);
            HashSet<List<Point2d>> giu = new HashSet<List<Point2d>>(pt);
            // sảnh trước cửa thang máy thông với giếng qua ô cửa: không gộp vào giếng rồi bị bỏ theo ô X (Hoàng Văn Thụ tầng lửng; SanhThangMay xét riêng)
            Func<List<Point2d>, bool> laGieng = g => mieng != null && MatKhongRai(g, mieng.OX.Where(o => Math.Abs(DienTichDaGiac(g)) <= 1.3 * Math.Abs(DienTichDaGiac(o))).ToList(), new List<List<Point2d>>());
            List<List<Point2d>> rieng = new List<List<Point2d>>(); // ô nhỏ chỉ kề phòng qua ô cửa có cánh: vùng riêng
            foreach (List<Point2d> f0 in mat)
            {
                if (giu.Contains(f0)) continue;
                double a0 = dt(f0);
                // Người dùng 25/11 (Karaoke 123 tầng 1, phòng trục (A-B)/3'-4 "chưa bao quanh tường WC"): cánh cửa WC vẽ polyline 40 x 690 mm trên layer tường
                // khoét vào sảnh 1,1 x 1,5 m một khấc, chu vi tăng 1,4 m, 2A/P còn 0,49 < 0,5: sảnh không gộp. Bề rộng lấy thêm theo chu vi hộp bao (bỏ khấc, gai).
                double rHop = 2 * a0 / (2 * (f0.Max(q => q.X) - f0.Min(q => q.X) + f0.Max(q => q.Y) - f0.Min(q => q.Y)) * m);
                if (a0 < 0.8 || a0 > 6 || Math.Max(rong(f0), rHop) < 0.5 || khuKhong.Any(p => TrongDaGiac(f0, p)) || vatDung.Any(p => TrongDaGiac(f0, p))) continue;
                List<Point2d> f = ccw(f0);
                int chon = -1, keCuaI = -1;
                bool keCua = false;
                for (int i = 0; i < goc.Count; i++) // xét phòng GỐC (chưa gộp): buồng xí chỉ kề sảnh không kéo theo
                    if (hopCham(f, goc[i]) && !laGieng(goc[i]) && GopHai(goc[i], f, doan, tol) != null)
                    {
                        if (cauCua(f, goc[i])) { keCua = true; if (keCuaI < 0 || dt(goc[i]) > dt(goc[keCuaI])) keCuaI = i; continue; }
                        if (chon < 0 || dt(goc[i]) > dt(goc[chon])) chon = i;
                    }
                // Người dùng 28/11 (TESTVUNGBCHAY lửng, phong_vung.md 28/11 (4)): sảnh trước thang bộ nối tiếp ĐẦU hành lang (dọc trục hành lang, cầu chung
                // vuông góc trục; qua ô cửa thang hoặc khe hở) và sát hộp thang bộ (≤ 0,6 m) là vùng riêng, chung cạnh với hành lang tại mép buồng thang.
                // Sảnh nằm cạnh sườn hành lang hay không sát thang: như cũ.
                if (thang != null && sanhThang != null)
                {
                    int ke = chon >= 0 ? chon : keCuaI;
                    List<Point2d> g = ke >= 0 ? goc[ke] : null;
                    if (g != null && dai(g))
                    {
                        bool ng = ngang(g);
                        double f0a = ng ? f.Min(q => q.X) : f.Min(q => q.Y), f1a = ng ? f.Max(q => q.X) : f.Max(q => q.Y), g0a = ng ? g.Min(q => q.X) : g.Min(q => q.Y), g1a = ng ? g.Max(q => q.X) : g.Max(q => q.Y);
                        double f0b = ng ? f.Min(q => q.Y) : f.Min(q => q.X), f1b = ng ? f.Max(q => q.Y) : f.Max(q => q.X), g0b = ng ? g.Min(q => q.Y) : g.Min(q => q.X), g1b = ng ? g.Max(q => q.Y) : g.Max(q => q.X);
                        bool dauHl = (f0a >= g1a - tol * 25 || f1a <= g0a + tol * 25) && Math.Min(f1b, g1b) - Math.Max(f0b, g0b) >= 0.5 * Math.Min(f1b - f0b, g1b - g0b);
                        double gan = 0.6 / m;
                        bool satThang = thang.Any(h => h[0].X <= f.Max(q => q.X) + gan && h[1].X >= f.Min(q => q.X) - gan && h[0].Y <= f.Max(q => q.Y) + gan && h[1].Y >= f.Min(q => q.Y) - gan);
                        // L6 (người dùng chốt 02/12, phong_vung.md): hành lang chỉ vào sảnh qua ô cửa CÓ CÁNH, sảnh không chữ tên: buồng đệm, không vùng, không gộp
                        // (cánh phủ ≥ 0,6 m cạnh chung; không dùng cauCua: cạnh chung có cả hai má tường nên cửa 0,9 m trên hành lang 1,2 m chỉ phủ 75 %)
                        // Chữ lấy từ trong block cửa là nhãn cửa, không phải tên sảnh; chữ rời nằm trên cung cánh vẫn là tên (Hoàng Văn Thụ tầng lửng; bản duyệt không có đầu ở sảnh này).
                        double aC = f0a >= g1a - tol * 25 ? g1a : g0a, bC0 = Math.Max(f0b, g0b), bC1 = Math.Min(f1b, g1b), e15 = 0.15 / m;
                        bool cuaCanh = cua != null && cua.Any(h => (ng ? h[0].X : h[0].Y) <= aC + e15 && (ng ? h[1].X : h[1].Y) >= aC - e15
                            && Math.Min(bC1, ng ? h[1].Y : h[1].X) - Math.Max(bC0, ng ? h[0].Y : h[0].X) >= 0.6 / m);
                        if (dauHl && satThang && cuaCanh && mieng != null && !mieng.Ten.Any(p => TrongDaGiac(f, p) && !mieng.NhanCua.Contains(p))) { mieng.BoSanhBo.Add(f); giu.Add(f0); continue; }
                        if (dauHl && satThang) { rieng.Add(f); sanhThang.Add(f); continue; }
                    }
                }
                // Người dùng 30/11 (hoc_bao_chay khung 6): dải 0,7–0,8 m trong bề dày tường ngoài có block cửa sổ ("Cua so 2800") không phải phòng:
                // ô qua cửa chỉ là vùng riêng khi bề rộng hẹp nhất (hình chữ nhật bao nhỏ nhất theo phương các cạnh) ≥ 0,9 m.
                if (chon < 0) { if (keCua && RongHepNhat(f) * m >= 0.9) rieng.Add(f); continue; }
                List<Point2d> moi = GopHai(kq[chon], f, doan, tol);
                if (moi == null) continue;
                kq[chon] = moi; gopSanh++;
            }
            kq.AddRange(rieng);
            oCua = rieng.Count - (sanhThang == null ? 0 : sanhThang.Count);
            // (b) ô nhỏ -> phòng kề lớn nhất; hành lang + hành lang -> một
            while (true)
            {
                int bi = -1, bj = -1;
                double tot = -1;
                List<Point2d> gChon = null;
                for (int i = 0; i < kq.Count; i++)
                    for (int j = 0; j < kq.Count; j++)
                    {
                        if (i == j || !hopCham(kq[i], kq[j]) || (sanhThang != null && (sanhThang.Contains(kq[i]) || sanhThang.Contains(kq[j])))) continue; // sảnh thang bộ: vùng riêng
                        double ai = dt(kq[i]), aj = dt(kq[j]);
                        // hành lang nối tiếp CÙNG PHƯƠNG (người dùng 21/11: lối dọc trái vẫn là vùng riêng với hành lang ngang)
                        bool nho = ai <= 4 && aj >= ai, hl = j > i && dai(kq[i]) && dai(kq[j]) && ngang(kq[i]) == ngang(kq[j]);
                        if ((!nho && !hl) || aj <= tot) continue;
                        // ô nhỏ vào qua ô cửa có cánh: vùng riêng (người dùng 26/11); hai dải cũng vậy (30/11 "cửa tại hành lang thì mới phân vùng";
                        // 16/12 Hoàng Gia T4: phòng chữ L 26,38 m² 2A/P 2,26 bị coi là dải, gộp hành lang qua ranh cửa block động thành 43,34)
                        if (cauCua(kq[i], kq[j])) continue;
                        if (nho && !hl && hinhWc.Any(p => TrongDaGiac(kq[i], p))) continue; // ô nhỏ có lavabo / bồn cầu / tiểu = WC, không gộp (30/11)
                        List<Point2d> g = GopHai(kq[j], kq[i], doan, tol);
                        if (g == null) continue;
                        // cầu phải cắt ngang trọn bề rộng hành lang (cầu giữa 2 mặt cột, Karaoke 123); cầu ô cửa 0,9 m giữa phòng và hành lang thì không
                        // (Karaoke 123: phòng đã nhận sảnh WC thành dải 6,9 x 4,5 m, dính hành lang qua cửa vào sảnh)
                        if (!nho && (chu(kq[i]) + chu(kq[j]) - chu(g)) / 2 < 0.8 * Math.Min(rong(kq[i]), rong(kq[j]))) continue;
                        tot = aj; bi = i; bj = j; gChon = g; // ưu tiên phòng kề lớn nhất
                    }
                if (bi < 0) break;
                kq[bj] = gChon;
                kq.RemoveAt(bi);
                gopNho++;
            }
            // (c) Karaoke 123 tầng 2 (người dùng 23/11 "rectang còn hở 1 khúc"): dải 0,2 m giữa ô 12,5 m² và hành lang chỉ có 2 cầu khép khe (đầu tường – cột,
            // không tường) bị bỏ như dải tường -> hở. Dải rộng ≤ 0,35 m chung với phòng chỉ bằng cầu: gộp vào phòng kề NHỎ nhất (vùng tay người dùng 21/11:
            // ô phủ tới mặt hành lang). Sau (b): dải đã gộp không mở đường gộp phòng (trường học khung 6: làm trước (b) ra 98 vùng thay 112). Cửa trên tường 2 nét cũng ra dải này: phòng nhận khấc nông, LamGon bỏ.
            foreach (List<Point2d> f0 in mat)
            {
                if (giu.Contains(f0)) continue;
                double a0 = dt(f0);
                if (a0 < 0.2 || a0 > 6 || rong(f0) > 0.35) continue;
                // ngưỡng cửa đi (dải trên tường 2 nét, dài ≤ 1,5 m hoặc có ký hiệu cửa) không gộp: trường học khung 6 gộp hàng trăm ngưỡng, kéo hành lang
                // với phòng thành 98 vùng thay vì 112
                if (Math.Max(f0.Max(q => q.X) - f0.Min(q => q.X), f0.Max(q => q.Y) - f0.Min(q => q.Y)) * m < 1.5
                    || (cua != null && cua.Any(h => CatHop(h[0], h[1], new[] { new Point2d(f0.Min(q => q.X), f0.Min(q => q.Y)), new Point2d(f0.Max(q => q.X), f0.Max(q => q.Y)) }, tol * 50)))) continue;
                List<Point2d> f = ccw(f0);
                int chon = -1, soKe = 0;
                List<Point2d> moi = null;
                for (int i = 0; i < kq.Count; i++)
                {
                    if (!hopCham(f, kq[i])) continue;
                    List<Point2d> g = GopHai(kq[i], f, doan, tol);
                    if (g == null) continue;
                    soKe++;
                    if (chon < 0 || dt(kq[i]) < dt(kq[chon])) { chon = i; moi = g; }
                }
                // chỉ dải hở NỐI HAI phòng (ô giáp hành lang); ô cửa sổ tường ngoài chỉ kề một phòng: bỏ qua. Dải giữa mặt cột và lan can (người dùng 23/11
                // "vùng dừng ở nét đầu tiên của lan can", Karaoke 123 T2 hành lang dưới; test E27) kề một phòng cũng gộp: một cạnh dải nằm trên nét lan can.
                bool keLanCan = soKe == 1 && lanCan != null && f.Select((q, i) => new[] { q, f[(i + 1) % f.Count] })
                    .Any(c => c[0].GetDistanceTo(c[1]) * m >= 1 && lanCan.Any(l => CachDoan(l, c[0]) <= tol * 5 && CachDoan(l, c[1]) <= tol * 5));
                if (soKe >= 2 || keLanCan) { if (sanhThang != null && sanhThang.Remove(kq[chon])) sanhThang.Add(moi); kq[chon] = moi; gopSanh++; }
            }
            // (d) Người dùng 27/11 (TESTBCHAY_20_11 T2, hành lang C–B đầu lỗ thông tầng): "khi nào đó là vách thì mới chạm tới mép vách, còn lan can thì
            // chạm tới sảnh luôn" (thay luật 23/11 "dừng ở nét đầu tiên của lan can"). Dải lòng lan can (rộng TB 0,03–0,09 m như LanCanKin, ≥ 2 cạnh
            // dài ≥ 0,5 m nằm trên nét LanCan) gộp vào mặt kề KHÔNG phải ô thông tầng, hẹp nhất (hành lang). Vách 100 mm, kính 20 mm
            // không phải lan can: vùng vẫn dừng ở mặt vách. Dải 140 mm giữa nét tường người dùng vẽ thêm và lan can (rộng > 0,09 m) không gộp.
            if (lanCan != null && lanCan.Count > 0)
            {
                HashSet<Point2d[]> lc = new HashSet<Point2d[]>(lanCan);
                List<Point2d[]> doanBoLc = doan.Where(s => !lc.Contains(s)).ToList();
                Func<List<Point2d>, bool> laThong = f => thongTang != null && thongTang.Any(o => TrongDaGiac(o, DiemTrongMat(f)));
                foreach (List<Point2d> f0 in mat)
                {
                    if (giu.Contains(f0)) continue;
                    double r0 = rong(f0);
                    if (r0 < 0.03 || r0 > 0.09) continue;
                    List<Point2d> f = ccw(f0);
                    int trenLc = 0;
                    for (int i = 0; i < f.Count; i++)
                    {
                        Point2d a = f[i], b = f[(i + 1) % f.Count];
                        if (a.GetDistanceTo(b) * m >= 0.5 && lanCan.Any(l => CachDoan(l, a) <= tol * 5 && CachDoan(l, b) <= tol * 5)) trenLc++;
                    }
                    if (trenLc < 2) continue;
                    int chon = -1;
                    List<Point2d> moi = null;
                    for (int i = 0; i < kq.Count; i++)
                    {
                        if (!hopCham(f, kq[i]) || laThong(kq[i])) continue;
                        List<Point2d> g = GopHai(kq[i], f, doanBoLc, tol);
                        if (g == null) continue;
                        // mặt hẹp nhất (rộng TB nhỏ nhất) = hành lang đi dọc lan can; E27: hành lang 1,52 m thắng sảnh 6 x 2,2 m (1,61 m, cũng là "dải")
                        bool tot = chon < 0 || rong(kq[i]) < rong(kq[chon]);
                        if (tot) { chon = i; moi = g; }
                    }
                    if (chon >= 0) { if (sanhThang != null && sanhThang.Remove(kq[chon])) sanhThang.Add(moi); kq[chon] = moi; gopSanh++; }
                }
            }
            if (mieng != null) GopMieng(mat, giu, kq, doan, khuKhong, vatDung, hinhWc, cua, thongTang, thang, sanhThang, mieng, m, tol, cauCua);
            return kq;
        }

        /// Sảnh nhỏ trước cửa thang máy có cửa có cánh sang một PHÒNG (phong_vung.md 07/12 (7), Hoàng Văn Thụ tầng lửng 2,86 m²): là vùng dù PhongThat bỏ vì hẹp.
        /// Mặt 1–6 m², hẹp nhất ≥ 0,9 m, ngoài mọi phòng; thông thẳng vào giếng (≤ 0,6 m, không nét tường) một đoạn liền ≥ 0,7 m = cửa thang máy; bên kia một cửa
        /// có cánh là phòng (không phải dải hành lang, buồng thang, WC, giếng). Chỉ có cửa từ hành lang / buồng thang: buồng đệm, giữ L6 không vùng.
        static List<List<Point2d>> SanhThangMay(List<List<Point2d>> mat, List<List<Point2d>> pt, List<List<Point2d>> gieng, List<Point2d[]> doan, List<Point2d[]> cua,
            List<Point2d[]> thang, List<Point2d> dauWc, double m)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            if (gieng.Count == 0 || cua.Count == 0 || doan == null || doan.Count == 0) return kq;
            double e = 0.005 / m, xa = 0.6 / m, b = 0.1 / m;
            LuoiDoan l = new LuoiDoan(doan, 1 / m);
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f));
            Func<List<Point2d>, bool> laPhong = g => !gieng.Any(o => TrongDaGiac(o, DiemTrongMat(g))) && !dauWc.Any(p => TrongDaGiac(g, p))
                && !(2 * dt(g) / ChuVi(g) * m <= 2.5 && TiLeDai(g) >= 2.5)
                && !thang.Any(h => TrongDaGiac(g, h[0] + (h[1] - h[0]) * 0.5) && (h[1].X - h[0].X) * (h[1].Y - h[0].Y) >= 0.5 * dt(g));
            foreach (List<Point2d> f in mat)
            {
                double a = dt(f) * m * m;
                if (a < 1 || a > 6 || RongHepNhat(f) * m < 0.9 || dauWc.Any(p => TrongDaGiac(f, p))) continue;
                Point2d c = DiemTrongMat(f);
                if (gieng.Any(o => TrongDaGiac(o, c)) || pt.Concat(kq).Any(g => TrongDaGiac(g, c))) continue;
                bool moGieng = false, coCua = false;
                double dau = DienTichDaGiac(f) > 0 ? 1 : -1;
                for (int i = 0; i < f.Count; i++)
                {
                    Point2d p = f[i], q = f[(i + 1) % f.Count];
                    double L = p.GetDistanceTo(q);
                    if (L < e) continue;
                    Vector2d u = (q - p) / L, ra = new Vector2d(u.Y, -u.X) * dau;
                    int lien = 0;
                    for (double t = b / 2; t < L && !moGieng; t += b)
                    {
                        Point2d s = p + u * t - ra * e;
                        lien = gieng.Any(o => TrongDaGiac(o, s + ra * xa)) && !Tia(doan, l, null, s, ra, xa, 0).HasValue ? lien + 1 : 0;
                        moGieng = lien >= 7;
                    }
                    foreach (Point2d[] h in cua)
                    {
                        if (coCua || !CatHop(p, q, h, 0.15 / m)) continue;
                        double[] k = { (h[0] - p).DotProduct(u), (new Point2d(h[1].X, h[0].Y) - p).DotProduct(u), (new Point2d(h[0].X, h[1].Y) - p).DotProduct(u), (h[1] - p).DotProduct(u) };
                        double t0 = Math.Max(0, k.Min()), t1 = Math.Min(L, k.Max());
                        if ((t1 - t0) * m < 0.6) continue;
                        Point2d s = p + u * ((t0 + t1) / 2) + ra * (0.4 / m);
                        coCua = pt.Any(g => TrongDaGiac(g, s) && laPhong(g));
                    }
                }
                if (!moGieng || !coCua) continue;
                List<Point2d> z = f; // phần nằm trong ô X (khoang cửa giếng) không thuộc sảnh
                foreach (List<Point2d> o in gieng)
                {
                    List<List<Point2d>> con = TruVung(z, o, 0.002 / m, new HashSet<List<Point2d>>());
                    if (con != null && con.Count > 0) z = con.OrderByDescending(dt).First();
                }
                kq.Add(z);
            }
            return kq;
        }

        /// Nét thẳng liền 0,04–2,6 m (LINE, cạnh polyline, cả trong block, layer bất kỳ trừ cửa, cột, trục, kích thước như GomNetNho) để nhận cabin thang máy theo hình (DauCabin). Gọi sau GomNetNho.
        static void GomNetCabin(NenVung n, Entity e, ObjectId lop, ObjectId net)
        {
            Line l = e as Line;
            Polyline pl = e as Polyline;
            bool bo;
            if (n.NetCabin == null || n.TrongCua || (l == null && pl == null) || (n.LopKhongTb.TryGetValue(lop, out bo) && bo) || !NetLien(n, net) || (LoaiLop(n, lop) == 0 && LopAn(n, lop))) return;
            Action<Point3d, Point3d> them = (a, b) =>
            {
                Point2d p = new Point2d(a.X, a.Y), q = new Point2d(b.X, b.Y);
                double d = p.GetDistanceTo(q) * 0.002 / n.Tol;
                if (d >= 0.04 && d <= 2.6) n.NetCabin.Add(new[] { p, q });
            };
            if (l != null) { them(l.StartPoint, l.EndPoint); return; }
            for (int i = 0; i < (pl.Closed ? pl.NumberOfVertices : pl.NumberOfVertices - 1); i++)
                if (pl.GetSegmentType(i) == SegmentType.Line) them(pl.GetPoint3dAt(i), pl.GetPoint3dAt((i + 1) % pl.NumberOfVertices));
        }

        /// Giếng thang máy vẽ cabin bằng nét, không dấu X, không chữ (chung cư 27/12; người dùng 16/11: giếng thang máy không vùng). Trả số dấu hiệu 1–3; 0 = không phải giếng.
        /// Phòng ≤ 8 m² mỗi cabin; cabin = hình chữ nhật 1,0–2,4 m rời mọi tường (≥ 0,03 m), quanh nó mọi phía chỉ còn khe ≤ 0,45 m (phía có đối trọng: ≤ 0,45 m sau đối trọng): phần phòng ngoài tầm đó ≤ 0,3 m²,
        /// không đủ chỗ cho một người đứng, nên không phải phòng có bàn, giường, máy, tủ. Dấu hiệu: (1) hai vòng lồng nhau cách 0,01–0,15 m ở ít nhất ba cạnh (vách cabin; cạnh cửa hay vẽ trùng);
        /// (2) hình chữ nhật dẹt rời tường nằm dọc một cạnh cabin (đối trọng, cánh cửa cabin; tủ, kệ thì tựa tường); (3) hai hình nhỏ bằng nhau, sát tường, đối xứng ở hai khe đối diện (ray).
        /// Khối cứng có khi coi đối trọng, ray là khối nên mặt bị cắt ngay ở đó: dấu (2), (3) tìm cả ngoài mặt, trừ nét tường (doan: nét đã dựng mặt).
        /// Hướng lấy theo cạnh dài nhất của phòng nên giếng xoay, lật cũng nhận. shortcut: cabin vẽ hở một cạnh, hoặc chỉ một vòng không kèm dấu nào thì chưa nhận.
        static int DauCabin(List<Point2d> f, List<Point2d[]> net, List<Point2d[]> doan, double m)
        {
            double s = Math.Abs(DienTichDaGiac(f)) * m * m, nh = 0.5 / m, x0 = f.Min(p => p.X) - nh, y0 = f.Min(p => p.Y) - nh, x1 = f.Max(p => p.X) + nh, y1 = f.Max(p => p.Y) + nh;
            if (s < 1 || s > 24) return 0;
            int k = Enumerable.Range(0, f.Count).OrderByDescending(i => f[i].GetDistanceTo(f[(i + 1) % f.Count])).First();
            Point2d goc = f[k];
            Vector2d u = (f[(k + 1) % f.Count] - goc).GetNormal(), v = new Vector2d(-u.Y, u.X);
            Func<Point2d, Point2d> doi = p => new Point2d((p - goc).DotProduct(u) * m, (p - goc).DotProduct(v) * m); // mét, trục theo tường
            List<Point2d> g = f.Select(doi).ToList();
            // doc[0]: nét dọc { x, y0, y1, cách biên phòng (m), âm = nằm ngoài phòng }; doc[1]: nét ngang { y, x0, x1, ... }
            List<double[]>[] doc = { new List<double[]>(), new List<double[]>() };
            foreach (Point2d[] q in net)
            {
                Point2d t = q[0] + (q[1] - q[0]) * 0.5;
                if (t.X < x0 || t.X > x1 || t.Y < y0 || t.Y > y1) continue;
                Point2d a = doi(q[0]), b = doi(q[1]);
                double dx = Math.Abs(a.X - b.X), dy = Math.Abs(a.Y - b.Y), cach = CachVien(f, t) * m * (TrongDaGiac(f, t) ? 1 : -1);
                if (dx <= 0.03 * dy) doc[0].Add(new[] { (a.X + b.X) / 2, Math.Min(a.Y, b.Y), Math.Max(a.Y, b.Y), cach });
                else if (dy <= 0.03 * dx) doc[1].Add(new[] { (a.Y + b.Y) / 2, Math.Min(a.X, b.X), Math.Max(a.X, b.X), cach });
            }
            // Hình chữ nhật { x0, y0, x1, y1 }: hai cạnh dài bằng nhau, một cạnh nối đúng hai đầu, cạnh kia đúng hai đầu hoặc nằm trên nét dài hơn (ngưỡng cửa). Đòi đúng góc để lưới gạch lát không thành hình.
            List<double[]> hop = new List<double[]>(), det = new List<double[]>();
            for (int c = 0; c < 2; c++)
            {
                List<double[]> d = doc[c].OrderBy(q => q[0]).ToList(), n = doc[1 - c];
                for (int i = 0; i < d.Count; i++)
                    for (int j = i + 1; j < d.Count && d[j][0] - d[i][0] <= 2.4; j++)
                    {
                        double a = d[i][0], b = d[j][0], w = b - a, h = d[i][2] - d[i][1];
                        bool nho = w >= 0.04 && w <= 0.4 && h >= 0.4;
                        if (!nho && (w < 0.8 || h < 0.8 || h > 2.4 || d[i][3] < 0 || d[j][3] < 0) || Math.Abs(d[i][1] - d[j][1]) > 0.05 || Math.Abs(d[i][2] - d[j][2]) > 0.05) continue;
                        Func<double, bool> kin = y => n.Any(q => Math.Abs(q[0] - y) <= 0.03 && Math.Abs(q[1] - a) <= 0.05 && Math.Abs(q[2] - b) <= 0.05);
                        Func<double, bool> phu = y => n.Any(q => Math.Abs(q[0] - y) <= 0.03 && q[1] <= a + 0.05 && q[2] >= b - 0.05);
                        double y2 = (d[i][1] + d[j][1]) / 2, y3 = (d[i][2] + d[j][2]) / 2;
                        if (nho ? !(kin(y2) && kin(y3)) : !(kin(y2) && phu(y3) || phu(y2) && kin(y3))) continue;
                        double[] r = c == 0 ? new[] { a, y2, b, y3 } : new[] { y2, a, y3, b };
                        List<double[]> vao = nho ? det : hop;
                        if (!vao.Any(z => Enumerable.Range(0, 4).All(t => Math.Abs(z[t] - r[t]) <= 0.005))) vao.Add(r);
                    }
            }
            Func<double[], Point2d[]> goc4 = r => new[] { new Point2d(r[0], r[1]), new Point2d(r[2], r[1]), new Point2d(r[2], r[3]), new Point2d(r[0], r[3]) };
            Func<double[], double, bool> roi = (r, e) => goc4(r).All(p => TrongDaGiac(g, p) && CachVien(g, p) >= e);
            hop = hop.Where(r => roi(r, 0)).ToList();
            if (hop.Count == 0) return 0;
            List<Point2d[]> tuong = DoanQuanh(f, doan, nh).Select(q => new[] { doi(q[0]), doi(q[1]) }).ToList();
            // hình dẹt nằm ngoài mặt mà góc chạm biên mặt (bị cắt ra): không nét nào khác cách nó ≤ 0,05 m; mảng tường thì nối tường khác, tủ thì tựa tường
            Func<double[], bool> catRa = r =>
            {
                Point2d t = new Point2d((r[0] + r[2]) / 2, (r[1] + r[3]) / 2);
                Point2d[] canh = { new Point2d(r[0], t.Y), new Point2d(r[2], t.Y), new Point2d(t.X, r[1]), new Point2d(t.X, r[3]) };
                if (TrongDaGiac(g, t) || !goc4(r).Any(p => CachVien(g, p) <= 0.02)) return false;
                Func<Point2d, bool> trenHop = p => p.X >= r[0] - 0.01 && p.X <= r[2] + 0.01 && p.Y >= r[1] - 0.01 && p.Y <= r[3] + 0.01;
                return !tuong.Any(q => !(trenHop(q[0]) && trenHop(q[1])) && canh.Any(p => CachDoan(q, p) <= 0.05));
            };
            det = det.Where(r => roi(r, 0.02) || catRa(r)).ToList();
            Func<double[], int, bool> laTuong = (q, c) => { Point2d t = c == 0 ? new Point2d(q[0], (q[1] + q[2]) / 2) : new Point2d((q[1] + q[2]) / 2, q[0]); return tuong.Any(z => CachDoan(z, t) <= 0.01); };
            List<KeyValuePair<double[], int>> cabin = new List<KeyValuePair<double[], int>>(); // hộp đã nới thêm khe, số dấu hiệu
            foreach (double[] r in hop.Where(r => r[2] - r[0] >= 1 && r[3] - r[1] >= 1 && roi(r, 0.03)))
            {
                bool vong = hop.Any(z => { double[] l = { z[0] - r[0], z[1] - r[1], r[2] - z[2], r[3] - z[3] }; return l.All(t => t >= -0.005 && t <= 0.15) && l.Count(t => t >= 0.01) >= 3; }), dep = false, ray = false;
                double[] noi = { r[0], r[1], r[2], r[3] };
                for (int c = 0; c < 2; c++) // c = 0: hai khe trái phải; 1: hai khe dưới trên
                {
                    int o = 1 - c;
                    foreach (double[] z in det.Where(z => z[2 + o] - z[o] > z[2 + c] - z[c] && z[o] >= r[o] - 0.3 && z[2 + o] <= r[2 + o] + 0.3))
                    {
                        if (z[2 + c] <= r[c] + 0.02 && r[c] - z[2 + c] <= 0.45) { dep = true; noi[c] = Math.Min(noi[c], z[c]); }
                        if (z[c] >= r[2 + c] - 0.02 && z[c] - r[2 + c] <= 0.45) { dep = true; noi[2 + c] = Math.Max(noi[2 + c], z[2 + c]); }
                    }
                    List<double[]> nho = doc[c].Where(q => q[2] - q[1] <= 0.35 && q[1] >= r[o] && q[2] <= r[2 + o] && (q[3] > 0.005 && q[3] <= 0.1 || q[3] <= 0.005 && q[3] >= -0.08 && !laTuong(q, c))).ToList(); // ray bắt vào tường: cạnh ngoài cách tường ≤ 0,1 m (đo ở giếng thật: 23–81 mm); đèn âm trần, tủ đầu giường đứng xa hơn
                    ray |= nho.Any(p => p[0] <= r[c] && nho.Any(q => q[0] >= r[2 + c] && Math.Abs(p[1] - q[1]) <= 0.05 && Math.Abs(p[2] - q[2]) <= 0.05));
                }
                int dau = (vong ? 1 : 0) + (dep ? 1 : 0) + (ray ? 1 : 0);
                if (dau > 0) cabin.Add(new KeyValuePair<double[], int>(new[] { noi[0] - 0.45, noi[1] - 0.45, noi[2] + 0.45, noi[3] + 0.45 }, dau));
            }
            // Giếng đôi, giếng ba: mỗi cabin một hộp; hộp mà tâm nằm trong hộp đã nhận là vòng khác của cùng cabin
            List<KeyValuePair<double[], int>> nhan = new List<KeyValuePair<double[], int>>();
            Func<double[], double, double, bool> chua = (r, x, y) => x >= r[0] && x <= r[2] && y >= r[1] && y <= r[3];
            foreach (KeyValuePair<double[], int> c in cabin.OrderByDescending(c => c.Value).ThenByDescending(c => (c.Key[2] - c.Key[0]) * (c.Key[3] - c.Key[1])))
                if (!nhan.Any(z => chua(z.Key, (c.Key[0] + c.Key[2]) / 2, (c.Key[1] + c.Key[3]) / 2))) nhan.Add(c);
            if (nhan.Count == 0 || s > 8 * nhan.Count) return 0;
            const double b0 = 0.05; // ô lấy mẫu
            int ho = 0;
            for (double x = g.Min(p => p.X) + b0 / 2; x < g.Max(p => p.X); x += b0)
                for (double y = g.Min(p => p.Y) + b0 / 2; y < g.Max(p => p.Y); y += b0)
                    if (!nhan.Any(z => chua(z.Key, x, y)) && TrongDaGiac(g, new Point2d(x, y))) ho++;
            return ho * b0 * b0 <= 0.3 ? nhan.Min(c => c.Value) : 0;
        }

        /// Gộp 2 mặt ngược chiều kim đồng hồ chung cạnh: chèn đỉnh lên cạnh của nhau, bỏ cặp cạnh ngược chiều trùng nhau, nối lại.
        /// null: không chung cạnh, chỗ chung có nét thật (tường 1 nét, vách), hoặc ra nhiều vòng / chạm điểm.
        static List<Point2d> GopHai(List<Point2d> a, List<Point2d> b, List<Point2d[]> doan, double tol)
        {
            List<List<Point2d>> v = GopHaiVong(a, b, doan, tol);
            return v != null && v.Count == 1 ? v[0] : null;
        }

        /// Như GopHai nhưng trả MỌI vòng của phần gộp (mỗi vòng đã BoThangHang, giữ chiều cạnh: vòng ngoài ngược kim đồng hồ, vòng lỗ thuận):
        /// hai mặt chung HAI cầu rời (hành lang vòng chữ O quanh khối phòng) ra 2 vòng. null như GopHai (không chung cạnh, nét thật, chạm điểm).
        static List<List<Point2d>> GopHaiVong(List<Point2d> a, List<Point2d> b, List<Point2d[]> doan, double tol)
        {
            KiemEsc(); // bản vẽ dày nét: các vòng gộp mặt chạy gần 1 phút mà không có chỗ dừng nào khác
            Func<List<Point2d>, List<Point2d>, List<Point2d>> chen = (f, g) =>
            {
                List<Point2d> r = new List<Point2d>();
                for (int i = 0; i < f.Count; i++)
                {
                    Point2d p = f[i], q = f[(i + 1) % f.Count];
                    r.Add(p);
                    Point2d[] s = { p, q };
                    r.AddRange(g.Where(v => v.GetDistanceTo(p) > tol && v.GetDistanceTo(q) > tol && CachDoan(s, v) <= tol).OrderBy(v => v.GetDistanceTo(p)));
                }
                return r;
            };
            List<Point2d> A = chen(a, b), B = chen(b, a);
            List<Point2d[]> canh = new List<Point2d[]>();
            for (int i = 0; i < A.Count; i++) canh.Add(new[] { A[i], A[(i + 1) % A.Count] });
            int nA = canh.Count;
            for (int i = 0; i < B.Count; i++) canh.Add(new[] { B[i], B[(i + 1) % B.Count] });
            bool[] bo = new bool[canh.Count];
            double tolThat = tol * 5;
            for (int i = 0; i < nA; i++)
                for (int j = nA; j < canh.Count; j++)
                {
                    if (bo[j] || canh[i][0].GetDistanceTo(canh[j][1]) > tol || canh[i][1].GetDistanceTo(canh[j][0]) > tol) continue;
                    Vector2d d = canh[i][1] - canh[i][0];
                    double L = d.Length;
                    if (L <= tol) { bo[i] = bo[j] = true; break; }
                    // chỗ chung trùng nét thật (song song, cách ≤ 10 mm) ở 1/4, 1/2, 3/4 cạnh: tường / vách thật, không gộp
                    foreach (double t in new[] { 0.25, 0.5, 0.75 })
                    {
                        Point2d c = canh[i][0] + d * t;
                        if (doan.Any(s => { Vector2d e = s[1] - s[0]; double le = e.Length;
                                return le > tol && Math.Abs(e.X * d.Y - e.Y * d.X) / (le * L) < 0.02 && CachDoan(s, c) <= tolThat; })) return null;
                    }
                    bo[i] = bo[j] = true;
                    break;
                }
            if (!bo.Any(x => x)) return null;
            List<Point2d[]> con = canh.Where((c, i) => !bo[i]).ToList();
            if (con.Count < 3) return null;
            List<List<Point2d>> vong = new List<List<Point2d>>();
            bool[] dung = new bool[con.Count];
            for (int dau = 0; dau < con.Count; dau++)
            {
                if (dung[dau]) continue;
                List<Point2d> kq = new List<Point2d>();
                int k = dau;
                while (true)
                {
                    dung[k] = true;
                    kq.Add(con[k][0]);
                    Point2d cuoi = con[k][1];
                    int[] tiep = Enumerable.Range(0, con.Count).Where(x => !dung[x] && con[x][0].GetDistanceTo(cuoi) <= tol).ToArray();
                    if (tiep.Length > 1) return null; // chạm điểm: không chắc đi vòng nào
                    if (tiep.Length == 0) { if (cuoi.GetDistanceTo(con[dau][0]) > tol) return null; break; }
                    k = tiep[0];
                }
                if (kq.Count < 3) return null;
                vong.Add(BoThangHang(kq, tol));
            }
            return vong;
        }

        /// Thao tác spec "vung_tu_dong": p [[x,y],...] điểm trong từng phòng -> polyline kín trên layer "l" (mặc định PCCC_VUNG).
        /// Một điểm không dò được thì báo lỗi, không vẽ vùng nào (gửi lại không bị trùng).
        static void OpVungTuDong(GoiSpec g, Dictionary<string, object> o)
        {
            List<Point3d> ps = DsP(g, Lay(o, "p"), "p");
            double m = HeSoMet(g.Db), ho = LaySo(o, "ho", HO_CUA_M / m);
            if (ho < 0) throw new System.Exception("\"ho\" phải ≥ 0");
            // "cach":"khoi" (luật 12/12, KhoiCung.cs): gian phòng = khối cứng + cầu khép từ má cửa; "cu" = cách dựng từ mọi nét như trước ("ho" chỉ dùng ở "cu");
            // "tu" (mặc định 23/12): khối cứng trước, điểm nào khối cứng không ra vùng thì lấy cách cũ (kết quả "cach":"cu" + "cach_vi").
            string cach = CachOp(o);
            // "hop" (khối cứng): chỉ đọc khối trong hộp — bản vẽ nhiều tờ đọc cả bản vẽ quá 75 s (bẫy 9 file train)
            // Mốc A 18/12: thiếu "hop" thì khung = hộp các điểm ± 30 m, nới tới ± 240 m nếu còn điểm không có mặt hoặc mặt (cả mặt gốc trước cắt vòng) chạm dải
            // 15 m sát mép khung (trước đây đọc cả model space: treo ở bản vẽ nhiều tờ); tới ± 240 m vẫn chạm mép mà còn đối tượng ngoài khung thì báo lỗi điểm đó.
            double[] khung = HopOp(g, o);
            double leM = 0; // > 0: khung tự đặt các điểm ± leM m
            NenKhoi nk = cach == "cu" ? null : khung == null && ps.Count > 0 ? NenKhoiQuanhDiem(g.Db, g.Tr, LayCo(o, "xem", false), ps, out leM)
                : DungNenKhoi(g.Db, g.Tr, LayCo(o, "xem", false), khung);
            List<List<Point2d>> ds = new List<List<Point2d>>();
            List<List<Point2d>> goc = new List<List<Point2d>>(); // mặt trước khi nhập dải, hốc
            List<int> khepDai = new List<int>(), nhapDai = new List<int>();
            Dictionary<int, string> layCu = new Dictionary<int, string>(); // "tu": điểm lấy cách cũ -> vì sao khối cứng không ra
            for (int i = 0; i < ps.Count; i++)
            {
                KiemEsc();
                string lyDo;
                int khep = 0, nhap = 0;
                List<Point2d> d = nk != null ? VungKhoiGon(nk, leM, new Point2d(ps[i].X, ps[i].Y), out khep, out nhap, out lyDo)
                    : VungTaiDiem(g.Db, g.Tr, new Point2d(ps[i].X, ps[i].Y), ho, out lyDo);
                if (d == null && nk != null && LayCo(o, "xem", false)) g.KqVung.Add(new Dictionary<string, object> { { "khoi", TomTatKhoi(nk, g, true) } });
                if (d == null && leM > 0 && nk.NgoaiKhung > 0 && (lyDo == KHONG_MAT_KHOI || lyDo == CHAM_MEP_KHOI))
                    lyDo += "; thiếu \"hop\": chỉ đọc ± " + leM.ToString(CultureInfo.InvariantCulture) + " m quanh các điểm, thêm \"hop\" bao cả tầng";
                if (d == null && cach == "tu")
                {
                    string lyDoCu;
                    d = VungTaiDiem(g.Db, g.Tr, new Point2d(ps[i].X, ps[i].Y), ho, out lyDoCu);
                    if (d != null) { d = LamGon(d, LAM_GON_M / m, 0.002 / m); layCu[i] = "khối cứng: " + lyDo; }
                }
                if (d == null)
                    throw new System.Exception("điểm " + i + " [" + Lt(ps[i].X - g.Gx).ToString(CultureInfo.InvariantCulture) + ","
                        + Lt(ps[i].Y - g.Gy).ToString(CultureInfo.InvariantCulture) + "]: " + lyDo);
                if (nk != null)
                {
                    khepDai.Add(khep);
                    nhapDai.Add(nhap);
                    ds.Add(d);
                    goc.Add(layCu.ContainsKey(i) ? d : VungKhoiTaiDiem(nk, new Point2d(ps[i].X, ps[i].Y), out lyDo));
                    continue;
                }
                ds.Add(LamGon(d, LAM_GON_M / m, 0.002 / m));
            }
            // điểm bấm trong hốc, mảnh đã được vùng của điểm khác nhập trọn (luật 8b, 6): không vẽ hai vùng chồng nhau (như Rai.cs, bước nhập dải); vùng kia ghi "gom_diem".
            // Xét vùng lớn trước; điểm đã gom điểm khác thì không bị gom, điểm đã bị gom thì không gom ai: hai mảnh nhập chéo nhau vẫn còn đúng một vùng.
            int[] gom = Enumerable.Repeat(-1, ds.Count).ToArray();
            int[] lonTruoc = Enumerable.Range(0, ds.Count).OrderByDescending(i => Math.Abs(DienTichDaGiac(ds[i]))).ToArray();
            if (nk != null) foreach (int i in lonTruoc)
            {
                if (gom.Contains(i)) continue;
                Point2d p = DiemTrongVong(goc[i], 0.001 / m);
                double a = Math.Abs(DienTichDaGiac(goc[i]));
                gom[i] = lonTruoc.Where(j => j != i && gom[j] < 0 && !TrongDaGiac(goc[j], p) && Math.Abs(DienTichDaGiac(ds[j])) - Math.Abs(DienTichDaGiac(goc[j])) >= 0.9 * a && TrongDaGiac(ds[j], p)).DefaultIfEmpty(-1).First();
            }
            // Nợ mốc A (f) 1, người dùng chọn 21/12 cách (1): thiếu "hop" mà khung tự đặt (lần dựng cuối) còn lọc đối tượng thì m² có thể lệch im lặng
            // (truonghoc 93,78 thay 92,12) => kèm cảnh báo ở vùng đầu của op; vùng, m², ok không đổi.
            string canhBao = leM > 0 && nk.NgoaiKhung > 0 ? "thiếu \"hop\": khung tự đặt ± " + leM.ToString(CultureInfo.InvariantCulture) + " m quanh các điểm, "
                + nk.NgoaiKhung + " đối tượng ngoài khung không được đọc, m² có thể lệch; truyền \"hop\" = khung tờ / tầng để chắc chắn" : null;
            ObjectId lop = DamBaoLayer(g.Db, g.Tr, LayChu(o, "l", LAYER_VUNG), (short)LaySo(o, "mau", MAU_VUNG));
            bool dau = true;
            for (int i = 0; i < ds.Count; i++)
            {
                List<Point2d> d = ds[i];
                if (gom[i] >= 0) continue;
                Polyline plV = PlVung(d, lop);
                Them(g, plV);
                VungLenTren(g.Tr, g.Ms, plV);
                // hop theo gốc của gói, làm tròn RA NGOÀI: dán thẳng vào "hop" của "rai" là lấy đúng polyline này.
                Dictionary<string, object> kq = new Dictionary<string, object> {
                    { "m2", Math.Round(DienTichDaGiac(d) * m * m, 2) }, { "dinh", d.Count },
                    { "hop", new double[] { Math.Floor(d.Min(q => q.X) - g.Gx), Math.Floor(d.Min(q => q.Y) - g.Gy), Math.Ceiling(d.Max(q => q.X) - g.Gx), Math.Ceiling(d.Max(q => q.Y) - g.Gy) } } };
                if (nk != null)
                {
                    kq["cach"] = layCu.ContainsKey(i) ? "cu" : "khoi";
                    if (layCu.ContainsKey(i)) kq["cach_vi"] = layCu[i];
                    if (khepDai[i] > 0) kq["khep_dai"] = khepDai[i];
                    if (nhapDai[i] > 0) kq["nhap_dai"] = nhapDai[i];
                    if (dau) kq["khoi"] = TomTatKhoi(nk, g, LayCo(o, "xem", false));
                    if (dau && canhBao != null) kq["canh_bao"] = canhBao;
                    if (gom.Contains(i)) kq["gom_diem"] = Enumerable.Range(0, gom.Length).Where(j => gom[j] == i).ToArray();
                }
                dau = false;
                g.KqVung.Add(kq);
            }
        }
    }
}
