// Phép tính 13 hút khói — từ tim ống đã có cỡ ra các khối phải vẽ: ống thẳng, co, tê, chữ thập, chạc ba, côn đổi cỡ, van, quạt. File THUẦN. C# 5.
// Hướng khí = từ nút con về nút cha. Chân = khoảng từ nút tới mép nối của phụ kiện, để cắt ống thẳng. Quy ước hình block: 15_THU_VIEN_BLOCK/02_ONG_GIO/nguon/tao_ong_gio.lsp.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class PhuKienHk
    {
        const double THANG = 5, LECH = 2;                               // độ: dưới 5° là đi thẳng (y CotApHk); co, tê mẫu nhận lệch 2°
        const double QUA_MIENG = 100, CON_NGAN = 300, CON_DOC = 1.5, CON_BOI = 50, CON_PHAN = 0.6, VAN_CACH = 300, VAN_NUA = 100, SAI = 1; // mm, quy ước
        const double NOI_MEM = 150, LOUVER = 100, KHUNG_DU = 150;        // mm, quy ước: nối mềm hai đầu quạt, bề dày louver, khung bao chừa quanh quạt
        const double VAT = 100, VAT_NHANH = 0.25, CO_NHANH = 50;        // mm: vát, cổ thẳng của block mẫu; nhánh rộng thì vát 0,25 × rộng nhánh (đề xuất, đề bài 02/01)
        const double MAU_TUONG = 50;                                    // mm: máy dò tường theo mẫu cách nhau 50, bề rộng thật có thể kém chừng đó

        /// Cần cỡ mọi đoạn (CotApHk.Tinh đã chạy). doKhoi null hoặc trả null ⇒ chân của block mẫu. Lưu ý thêm vào luuY. tuong: bề rộng mảng tường tính đều hai bên quạt, mm; 0 = không rõ.
        /// quatTuong: quạt ở tường ngoài, không phải trục đứng ⇒ vẽ quạt nằm dọc ống, louver ở tường. Không đoạn nào đủ dài thì chỉ còn ký hiệu cũ ở chỗ quạt.
        public static List<KhoiHk> Dung(TuyenHk t, List<ThamSo> ts, DoKhoiHk doKhoi, List<string> luuY, double tuong = 0, bool quatTuong = false)
        {
            if (quatTuong)
            {
                List<string> y = new List<string>();
                List<KhoiHk> co = Dung(t, ts, doKhoi, y, tuong, true, true);
                if (co != null) { luuY.AddRange(y); return co; }
            }
            return Dung(t, ts, doKhoi, luuY, tuong, quatTuong, false);
        }

        static List<KhoiHk> Dung(TuyenHk t, List<ThamSo> ts, DoKhoiHk doKhoi, List<string> luuY, double tuong, bool quatTuong, bool docOng)
        {
            if (docOng && t.Con(0).Count != 1) return null;
            List<KhoiHk> kq = new List<KhoiHk>();
            List<NutHk> nut = t.Nut;
            int n = nut.Count;
            if (n < 2) return kq;
            // theo đoạn i (từ nút i về nút cha), mm: chân ở đầu, ở cuối; côn ở đầu, ở cuối; phần cuối đoạn mang cỡ đoạn sau; phần đoạn này lùi quá nút đầu
            double[] dai = new double[n], goc = new double[n], dau = new double[n], cuoi = new double[n], conDau = new double[n], conCuoi = new double[n], ho = new double[n], lui = new double[n], nuaMieng = new double[n];
            for (int i = 1; i < n; i++)
            {
                NutHk b = nut[nut[i].Cha];
                dai[i] = 1000 * DungTuyenHk.Cach(nut[i].X, nut[i].Y, b.X, b.Y);
                goc[i] = Math.Atan2(b.Y - nut[i].Y, b.X - nut[i].X);
            }

            int chinh = -1;                                             // ống lớn nhất vào quạt
            foreach (int c in t.Con(0)) if (chinh < 0 || nut[c].Q > nut[chinh].Q + 1e-6) chinh = c;
            KhoiHk quat = Khoi("HK_QUAT", nut[0], goc[chinh], 0);
            quat.So["Rong"] = nut[0].Rong; quat.So["Cao"] = nut[0].Cao; quat.Chon["Kieu"] = "Truc dung";
            bool quay = QuayQuat(quat.So, tuong, luuY);
            kq.Add(quat);
            double[] khungQuat = docOng ? new double[4] : Khung(quat, doKhoi); // quạt dọc ống: ống chạy tới mặt tường
            foreach (int c in t.Con(0))
            {
                double cs = Math.Abs(Math.Cos(goc[c] - quat.Goc)), sn = Math.Abs(Math.Sin(goc[c] - quat.Goc));
                cuoi[c] = Math.Min(cs < 1e-6 ? double.MaxValue : -khungQuat[0] / cs, sn < 1e-6 ? double.MaxValue : khungQuat[3] / sn); // từ tâm tới mép chữ nhật
            }

            KhoiHk[] pk = new KhoiHk[n];
            double r = Hk.So(ts, "HK_R");
            Action<int> doChan = delegate(int k)
            {
                double[] h = Khung(pk[k], doKhoi);
                bool co = pk[k].VaiTro == "HK_CO";
                dau[k] = Math.Max(0, !co ? h[2] : pk[k].Chon["Kieu"].EndsWith("45", StringComparison.Ordinal) ? -h[0] : h[3]);
                foreach (int c in t.Con(k))
                {
                    double ngang = co ? 0 : Math.Sin(goc[c] - goc[k]);  // âm: nhánh từ phía +Y đổ vào
                    cuoi[c] = Math.Max(0, Math.Abs(ngang) < 0.5 ? -h[0] : ngang < 0 || pk[k].Lat ? h[3] : -h[1]);
                }
            };
            for (int k = 1; k < n; k++)
            {
                List<int> con = t.Con(k);
                pk[k] = con.Count == 0 ? null : ChonLoai(t, k, con, goc, r > 0);
                if (pk[k] == null || pk[k].VaiTro == "") continue;
                double rn;                                              // block người dùng thay có chân riêng thì giữ nguyên block đó
                if (pk[k].So.TryGetValue("RongN", out rn) && VAT_NHANH * rn > VAT && (doKhoi == null || doKhoi(pk[k].VaiTro, pk[k].So, pk[k].Chon) == null)) pk[k].Vat = VAT_NHANH * rn;
                doChan(k);
            }
            // Đoạn ngắn hơn hai chân: phụ kiện có chân dài hơn mà vát lớn thì về vát mẫu, là co cong 90 thì đổi sang co vuông (chân ngắn một nửa), không thì bỏ. Mỗi lượt xét hết rồi mới sửa để kết quả không theo thứ tự nút.
            double conQuat = quat.So["Rong"] >= nut[chinh].Rong ? 0 : quay ? DaiCon(nut[chinh].Rong, quat.So["Rong"])
                : t.Truc ? Math.Ceiling(Math.Max(CON_NGAN, (nut[chinh].Rong - quat.So["Rong"]) / 2) / CON_BOI) * CON_BOI : 0; // ống dẹt vào trục gần vuông: côn 45° để van còn sát trục
            // Dãy đoạn từ đoạn i ngược về tới phụ kiện trước, qua các nút chỉ có miệng: chân dài hơn một đoạn thì ăn sang đoạn kế
            Func<int, List<int>> day = delegate(int i)
            {
                List<int> d = new List<int> { i };
                for (List<int> c = t.Con(i); pk[i] == null && c.Count == 1; c = t.Con(i)) d.Add(i = c[0]);
                return d;
            };
            Func<int, bool> dauDay = i => nut[i].Cha == 0 || pk[nut[i].Cha] != null;
            Func<List<int>, double> du = d => { double l = -cuoi[d[0]] - dau[d[d.Count - 1]]; foreach (int i in d) l += dai[i]; return l; };
            List<int> vuong = new List<int>();
            while (true)
            {
                HashSet<int> bo = new HashSet<int>();
                for (int i = 1; i < n; i++)
                {
                    if (!dauDay(i)) continue;
                    List<int> d = day(i);
                    int j = nut[i].Cha, k = d[d.Count - 1];
                    double con = i == chinh && dau[k] > 0 && pk[k].VaiTro == "HK_CO" && pk[k].Chon["Kieu"] == "Cong 90" ? conQuat : 0; // co cong nhường chỗ cho côn trước quạt
                    if (con <= du(d) + SAI) continue;
                    if (j > 0 && cuoi[i] >= dau[k] - 1e-6) bo.Add(j); else if (dau[k] > 0) bo.Add(k);
                }
                if (bo.Count == 0) break;
                foreach (int k in bo)
                    if (pk[k].Vat > 0) { pk[k].Vat = 0; doChan(k); }
                    else if (pk[k].VaiTro == "HK_CO" && pk[k].Chon["Kieu"] == "Cong 90") { pk[k].Chon["Kieu"] = "Vat 90"; doChan(k); vuong.Add(nut[k].So); }
                    else { pk[k] = Khoi("", nut[k], 0, k); dau[k] = 0; foreach (int c in t.Con(k)) cuoi[c] = 0; }
            }

            // Không có khối mẫu vừa chỗ: góc vuông thì vẽ hộp nối bằng nét, các ống dừng ở mép nhau, mép hở đúng bề rộng ống đổ vào
            for (int k = 1; k < n; k++)
                if (pk[k] != null && pk[k].VaiTro == "") HopNoi(t, k, pk[k], goc, dau, cuoi, delegate
                {
                    List<int> dinh = new List<int>(t.Con(k)); int i = k;
                    while (!dauDay(i)) i = nut[i].Cha;
                    dinh.Add(i);
                    return dinh.TrueForAll(x => du(day(x)) >= -SAI);
                });
            // Chia chân dài cho các đoạn của dãy
            double[] dich = new double[n];                              // bề rộng phải đổi về ở cuối đoạn khi đoạn sau đã nằm trọn trong phụ kiện; 0 = theo đoạn sau
            for (int i = 1; i < n; i++)
            {
                if (nut[i].Cha == 0 || !dauDay(i)) continue;
                List<int> d = day(i);
                double c = cuoi[i], e = dau[d[d.Count - 1]];
                foreach (int x in d) { cuoi[x] = Math.Min(c, dai[x]); c -= cuoi[x]; }
                for (int z = d.Count - 1; z >= 0; z--) { dau[d[z]] = Math.Min(e, dai[d[z]] - cuoi[d[z]]); e -= dau[d[z]]; }
            }

            for (int k = 1; k < n; k++)
            {
                List<int> con = t.Con(k);
                double mieng = 0;
                foreach (int z in nut[k].Mieng) mieng = Math.Max(mieng, t.Mieng[z].Rong / 2.0 + QUA_MIENG);
                nuaMieng[k] = Math.Max(0, mieng - QUA_MIENG);
                if (con.Count == 0) { lui[k] = mieng; continue; }
                bool doi = nut[con[0]].Rong != nut[k].Rong || nut[con[0]].Cao != nut[k].Cao;
                if (pk[k] == null)
                {
                    bool trum = cuoi[con[0]] > 0;                       // phụ kiện phía sau đã nuốt cả đoạn k: côn nối thẳng vào miệng phụ kiện
                    if (trum && dich[k] > 0) { conCuoi[k] = 0; dich[con[0]] = dich[k]; doi = nut[con[0]].Rong != dich[k]; }
                    if (doi) { conCuoi[con[0]] = DaiCon(nut[con[0]].Rong, trum && dich[k] > 0 ? dich[k] : nut[k].Rong); ho[con[0]] = trum ? 0 : mieng; }
                }
                else if (pk[k].VaiTro == "HK_CO") { if (doi) conDau[k] = DaiCon(nut[con[0]].Rong, nut[k].Rong); }
                else if (pk[k].VaiTro != "")
                    foreach (int c in con)
                        if (Math.Abs(Math.Sin(goc[c] - goc[k])) > 0.5 && nut[c].Rong < pk[k].So["RongN"]) { conCuoi[c] = DaiCon(nut[c].Rong, pk[k].So["RongN"]); dich[c] = pk[k].So["RongN"]; }
            }
            if (conQuat > 0) conCuoi[chinh] = conQuat;
            int ngan = 0, matCon = 0, conNgan = 0;
            for (int i = 1; i < n; i++)
            {
                double con = dai[i] - dau[i] - cuoi[i];
                if (con < -SAI) ngan++;
                con = Math.Max(0, con);
                ho[i] = Math.Min(ho[i], (1 - CON_PHAN) * con);
                double toiDa = CON_PHAN * (con - ho[i]) / (conDau[i] > 0 && conCuoi[i] > 0 ? 2 : 1);
                bool canDau = conDau[i] > 0, canCuoi = conCuoi[i] > 0;
                conDau[i] = Vua(conDau[i], toiDa); conCuoi[i] = Vua(conCuoi[i], toiDa);
                if (canDau && conDau[i] == 0) matCon++;
                if (canCuoi && conCuoi[i] == 0) matCon++;
                foreach (double x in new double[] { conDau[i], conCuoi[i] }) if (x > 0 && x < CON_NGAN) conNgan++;
                if (ho[i] > 0) lui[nut[i].Cha] = ho[i];
            }

            int hong = 0;
            for (int k = 1; k < n; k++)
            {
                if (pk[k] == null) continue;
                kq.Add(pk[k]);
                if (pk[k].Vat > 0) HinhVat(pk[k]);
                else if (pk[k].Net.Count > 0) pk[k].VaiTro = t.Con(k).Count == 1 ? "HK_CO" : t.Con(k).Count == 3 ? "HK_THAP" : pk[k].So.ContainsKey("Rong1") ? "HK_TE" : "HK_CHAC"; // hộp nối đếm như phụ kiện cùng số ngả
                if (pk[k].VaiTro != "") continue;
                hong++; pk[k].Lop = Hk.LOP_SOAT;
                double d = nut[k].Rong;
                foreach (int c in t.Con(k)) d = Math.Max(d, nut[c].Rong);
                d /= 2000;                                              // vòng tròn che chỗ các ống gặp nhau
                pk[k].Net.Add(new List<double[]> { new double[] { nut[k].X - d, nut[k].Y, 1 }, new double[] { nut[k].X + d, nut[k].Y, 1 }, new double[] { nut[k].X - d, nut[k].Y, 0 } });
            }
            // Van ở đoạn vào quạt, sau phụ kiện, côn, miệng ở đầu đoạn; đoạn đó không đủ chỗ thì lùi về đoạn trước, miễn chưa qua miệng hay chỗ gộp nhánh
            Func<int, double> dauVan = i => Math.Max(dau[i] + conDau[i], nuaMieng[i]), trong = i => dai[i] - cuoi[i] - ho[i] - conCuoi[i] - dauVan(i);
            int van = chinh;
            while (trong(van) < 2 * VAN_NUA && nut[van].Mieng.Count == 0 && t.Con(van).Count == 1) van = t.Con(van)[0];
            bool chat = trong(van) < 2 * VAN_NUA;
            if (chat) van = chinh;
            // Không qua giếng thu khói thì D.9 c không nêu chỗ đặt van; người dùng đã gõ số van thì theo họ
            bool coVan = Hk.So(ts, "HK_NVAN") > 0 && !(quatTuong && Hk.Tam(ts, "HK_NVAN"));
            if (quatTuong && !coVan && Hk.So(ts, "HK_NVAN") > 0) luuY.Add("Quạt ở tường ngoài, ống không qua giếng thu khói: máy không vẽ van MFD vì D.9 c không nêu chỗ đặt; bảng cột áp vẫn tính " + SoVn.VietGon(Hk.So(ts, "HK_NVAN"), 0) + " van cho chắc. Cần van thì gõ ô Số van chặn lửa.");

            // Quạt nằm dọc ống: đoạn thẳng đầu tiên kể từ tường mà đủ chỗ, miễn chưa qua miệng hay chỗ gộp nhánh
            int qDoan = -1; double qTu = 0, qDen = 0;
            if (docOng)
            {
                double d = Hk.So(ts, "HK_D"), con = 0, than = 0, mem = 0;
                for (int gon = 0; gon < 2 && qDoan < 0; gon++)
                    for (int i = chinh; ; i = t.Con(i)[0])
                    {
                        double dk = d > 0 ? d : Math.Ceiling(Math.Sqrt(4.0 * nut[i].Rong * nut[i].Cao / Math.PI) / CON_BOI) * CON_BOI; // ô cổ quạt trống: cùng tiết diện ống
                        con = gon == 0 ? DaiCon(nut[i].Rong, dk) : 150; mem = gon == 0 ? NOI_MEM : 100; than = gon == 0 ? Math.Max(500, Math.Min(1000, 0.8 * dk)) : 400;
                        double l = 2 * con + 2 * mem + than, cho = trong(i) - (i == van && coVan ? 2 * VAN_NUA + VAN_CACH : 0);
                        if (cho >= l)
                        {
                            qDoan = i;
                            qDen = dai[i] - cuoi[i] - ho[i] - conCuoi[i] - Math.Min(VAN_CACH, (cho - l) / 2); qTu = qDen - l;
                            VeQuat(kq, i, nut[i], goc[i], qTu, con, mem, than, nut[i].Rong, dk);
                            break;
                        }
                        if (nut[i].Mieng.Count > 0 || t.Con(i).Count != 1) break;
                    }
                if (qDoan < 0) return null;
                kq.Add(Louver(nut[0].X, nut[0].Y, goc[chinh], (int)quat.So["Rong"], (int)quat.So["Cao"], LOUVER));
            }
            for (int i = 1; i < n; i++)
            {
                double tu = dau[i] + conDau[i] - lui[i], den = dai[i] - cuoi[i] - ho[i] - conCuoi[i];
                foreach (double[] k2 in i == qDoan ? new double[][] { new double[] { tu, qTu }, new double[] { qDen, den } } : new double[][] { new double[] { tu, den } })
                {
                    if (k2[1] - k2[0] <= SAI) continue;
                    KhoiHk o = Tai(Khoi("HK_ONG", nut[i], goc[i], i), k2[0]);
                    o.So["Rong"] = nut[i].Rong; o.So["Dai"] = k2[1] - k2[0]; o.Giua = (dai[i] / 2 - k2[0]) / 1000;
                    kq.Add(o);
                }
                int k = nut[i].Cha;
                if (conCuoi[i] > 0) kq.Add(Con(Tai(Khoi("HK_CON", nut[i], goc[i], k), den), nut[i].Rong, k == 0 ? quat.So["Rong"] : dich[i] > 0 ? dich[i] : nut[k].Rong, conCuoi[i]));
                if (conDau[i] > 0) kq.Add(Con(Tai(Khoi("HK_CON", nut[i], goc[i], i), dau[i]), nut[t.Con(i)[0]].Rong, nut[i].Rong, conDau[i]));
                if (i != van || !coVan) continue;
                if (i == qDoan) den = qTu;
                if (chat) luuY.Add("Đoạn ống vào quạt quá ngắn cho van chặn lửa: " + (den - tu <= SAI ? "chưa vẽ van." : "van vẽ đè miệng hoặc phụ kiện, tự dời lại."));
                if (den - tu <= SAI) continue;
                double cho = den - VAN_CACH - VAN_NUA;
                KhoiHk v = Tai(Khoi("HK_VAN", nut[i], goc[i], i), cho - VAN_NUA < dauVan(i) ? (Math.Min(dauVan(i), den) + den) / 2 : cho);
                if (v.Goc > Math.PI / 2 + 1e-9) v.Goc -= Math.PI; else if (v.Goc <= -Math.PI / 2 + 1e-9) v.Goc += Math.PI; // chữ trong block đọc xuôi; hình van đối xứng
                v.So["Rong"] = nut[i].Rong; v.Chon["Loai"] = "MFD";
                kq.Add(v);
            }

            if (vuong.Count > 0) luuY.Add(vuong.Count + " chỗ hẹp (nút " + string.Join(", ", vuong.ConvertAll(x => x.ToString()).ToArray()) + ") không đủ chỗ cho co cong: vẽ co vuông, khi lắp phải có cánh hướng dòng. Số tính vẫn theo r/W = " + SoVn.VietGon(r, 2) + "; muốn tính theo co vuông thì đặt ô bán kính co = 0.");
            if (hong > 0) luuY.Add(hong + " chỗ nối ống góc lẻ hoặc quá sát nhau, không có phụ kiện mẫu khớp: vẽ vòng tròn ở chỗ nối (layer không in), kỹ sư tự sửa hình.");
            if (matCon > 0) luuY.Add(matCon + " chỗ đổi cỡ không còn đoạn thẳng để vẽ côn: hai cỡ ống nối sát nhau trên hình.");
            if (conNgan > 0) luuY.Add(conNgan + " côn chuyển phải vẽ ngắn hơn " + CON_NGAN + " mm vì đoạn ống không đủ dài: dời quạt hoặc nút ống ra xa hơn.");
            if (ngan > 0) luuY.Add(ngan + " đoạn ống nằm lọt trong khung quạt: dời quạt hoặc nút ống ra xa hơn.");
            if (r > 0 && r != 1 && Array.Exists(pk, delegate(KhoiHk x) { return x != null && x.VaiTro == "HK_CO"; }))
                luuY.Add("Co cong vẽ theo bán kính tim = 1 lần bề rộng; số tính vẫn theo r/W = " + SoVn.VietGon(r, 2) + ".");
            if (Hk.So(ts, "HK_NVAN") > 1) luuY.Add("Bản vẽ chỉ đặt một van chặn lửa ở gần quạt: các van còn lại kỹ sư tự đặt.");
            return kq;
        }

        /// Ống rộng hơn mảng tường đặc thì quay cho cạnh thấp nằm dọc tường. Trả true = đã quay.
        static bool QuayQuat(Dictionary<string, double> so, double tuong, List<string> luuY)
        {
            double r = so["Rong"], c = so["Cao"];
            if (!(tuong > 0) || r <= tuong - MAU_TUONG) return false;
            string cau = "Từ tâm quạt tới cột, ô cửa hoặc bậc thang gần nhất chỉ khoảng " + SoVn.Viet(tuong / 2000, 2) + " m, ống " + Hk.VietCo((int)r, (int)c) + " nằm ngang không lọt: ";
            if (c < r)
            {
                so["Rong"] = c; so["Cao"] = r;
                cau += "vẽ quay ống đứng, cạnh " + SoVn.Viet(c, 0) + " mm nằm dọc tường, cao " + SoVn.Viet(r, 0) + " mm. Khung vẽ là cỡ ống xuyên tường, không phải cỡ thân quạt; bảng chưa cộng tổn thất thêm của côn chuyển và của co khi ống quay đứng. " + (c <= tuong - MAU_TUONG ? "Không quay được thì dời quạt." : "Vẫn chưa lọt, phải dời quạt.");
            }
            else cau += "phải dời quạt.";
            luuY.Add(cau);
            return c < r;
        }

        /// Phụ kiện tại nút k; VaiTro rỗng = không có block mẫu khớp; null = ống đi thẳng, không có phụ kiện.
        static KhoiHk ChonLoai(TuyenHk t, int k, List<int> con, double[] goc, bool cong)
        {
            NutHk x = t.Nut[k];
            KhoiHk kq = Khoi("", x, goc[k], k);
            if (con.Count == 1)
            {
                double g = t.GocRe(con[0]);
                if (g < THANG) return null;
                bool vuong = Math.Abs(g - 90) <= LECH;
                if (!vuong && Math.Abs(g - 45) > LECH) return kq;
                kq.VaiTro = "HK_CO"; kq.Goc = goc[con[0]]; kq.Lat = Math.Sin(goc[k] - goc[con[0]]) < 0;
                kq.So["Rong"] = t.Nut[con[0]].Rong; kq.Chon["Kieu"] = (cong ? "Cong " : "Vat ") + (vuong ? "90" : "45");
                return kq;
            }
            int thang = -1, trai = -1, phai = -1; double rongN = 0;
            foreach (int c in con)
            {
                double g = t.GocRe(c);
                if (g < THANG && thang < 0) { thang = c; continue; }
                bool benTrai = Math.Sin(goc[c] - goc[k]) < 0;
                if (Math.Abs(g - 90) > LECH || (benTrai ? trai : phai) >= 0) return kq;
                if (benTrai) trai = c; else phai = c;
                rongN = Math.Max(rongN, t.Nut[c].Rong);
            }
            kq.VaiTro = thang < 0 ? "HK_CHAC" : trai >= 0 && phai >= 0 ? "HK_THAP" : "HK_TE";
            kq.Lat = trai < 0;
            if (thang < 0) kq.So["Rong"] = x.Rong; else { kq.So["Rong1"] = t.Nut[thang].Rong; kq.So["Rong2"] = x.Rong; }
            kq.So["RongN"] = rongN;
            return kq;
        }

        /// Hộp nối góc vuông dựng từ nét quanh nút k: nửa dài theo ống vuông góc lớn nhất, nửa rộng theo ống chính lớn nhất. vua: các đoạn còn đủ dài; không đủ hoặc góc lẻ thì không đổi gì.
        static void HopNoi(TuyenHk t, int k, KhoiHk hop, double[] goc, double[] dau, double[] cuoi, Func<bool> vua)
        {
            double[] rong = new double[4];                              // ống ở phía +X (đoạn k), +Y, −X, −Y của hộp
            rong[0] = t.Nut[k].Rong;
            List<int> con = t.Con(k);
            foreach (int c in con)
            {
                double x = -Math.Cos(goc[c] - goc[k]), y = -Math.Sin(goc[c] - goc[k]), lech = Math.Sin(LECH * Math.PI / 180);
                int p = Math.Abs(y) <= lech && x < 0 ? 2 : Math.Abs(x) <= lech ? (y > 0 ? 1 : 3) : 0;
                if (rong[p] > 0) return;                                // góc lẻ, hoặc hai ống cùng phía
                rong[p] = t.Nut[c].Rong;
            }
            double dx = Math.Max(rong[1], rong[3]) / 2, dy = Math.Max(rong[0], rong[2]) / 2;
            dau[k] = dx;
            foreach (int c in con) cuoi[c] = Math.Abs(Math.Sin(goc[c] - goc[k])) > 0.5 ? dy : dx;
            if (!vua()) { dau[k] = 0; foreach (int c in con) cuoi[c] = 0; return; }
            hop.Ten = "HK_HOP_" + string.Join("x", Array.ConvertAll(rong, x => SoVn.Inv(x, 0)));
            double nhanh = Math.Max(rong[1], rong[3]);
            if (con.Count == 1) hop.So["Rong"] = nhanh; else if (rong[2] > 0) { hop.So["Rong1"] = rong[2]; hop.So["Rong2"] = rong[0]; } else hop.So["Rong"] = rong[0];
            if (con.Count > 1) hop.So["RongN"] = nhanh;
            hop.So["MatBang"] = 4 * dx * dy; hop.So["Vach"] = 4 * (dx + dy) - rong[0] - rong[1] - rong[2] - rong[3];
            for (int p = 0; p < 4; p++)
            {
                double xa = p % 2 == 0 ? dx : dy, nua = p % 2 == 0 ? dy : dx, c = Math.Cos(p * Math.PI / 2), s = Math.Sin(p * Math.PI / 2);
                foreach (int b in new int[] { -1, 1 })
                    if (nua - rong[p] / 2 > SAI) Net(hop, t.Nut[k], goc[k], xa * c - b * nua * s, xa * s + b * nua * c, xa * c - b * rong[p] / 2 * s, xa * s + b * rong[p] / 2 * c);
            }
            if (hop.Net.Count == 0) Net(hop, t.Nut[k], goc[k], dx, -dy, dx, dy, -dx, dy, -dx, -dy, dx, -dy); // bốn ống bằng nhau: không mép nào kín, vẽ khung hộp
        }

        /// Tê, chữ thập, chạc ba có vát k.Vat: cùng hình block mẫu, chỉ cạnh vát ở phía khí ra dài hơn. Block mẫu không có tham số vát.
        static void HinhVat(KhoiHk k)
        {
            double a = k.So["RongN"] / 2, v = k.Vat;
            if (k.VaiTro == "HK_CHAC")
            {
                double r = k.So["Rong"] / 2, h = r + v + CO_NHANH;
                Hinh(k, new int[] { 0, 4, 8 }, -a, -h, a, -h, a, -r - v, a + v, -r, a + v + CO_NHANH, -r, a + v + CO_NHANH, r, a + v, r, a, r + v, a, h, -a, h);
            }
            else
            {
                double r1 = k.So["Rong1"] / 2, r2 = k.So["Rong2"] / 2, h = r2 + v + CO_NHANH, d = -a - VAT;
                if (k.VaiTro == "HK_TE") Hinh(k, new int[] { 1, 4, 7 }, d, -r1, a + v, -r2, a + v, r2, a, r2 + v, a, h, -a, h, -a, r1, d, r1);
                else Hinh(k, new int[] { 2, 6, 10, 13 }, d, -r1, -a, -r1, -a, -h, a, -h, a, -r2 - v, a + v, -r2, a + v, r2, a, r2 + v, a, h, -a, h, -a, r1, d, r1);
            }
            k.Ten = k.VaiTro + "_VAT_" + string.Join("x", new List<double>(k.So.Values).GetRange(0, k.VaiTro == "HK_CHAC" ? 2 : 3).ConvertAll(x => SoVn.Inv(x, 0)).ToArray());
        }

        /// Đường bao kín dn {dọc, ngang} mm quanh gốc khối; ho: số thứ tự các cạnh là miệng nối (cạnh i từ đỉnh i tới đỉnh i + 1).
        static void Hinh(KhoiHk k, int[] ho, params double[] dn)
        {
            int n = dn.Length / 2; double mat = 0, vach = 0; double[] q = new double[dn.Length + 2];
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n; double dx = dn[2 * j] - dn[2 * i], dy = dn[2 * j + 1] - dn[2 * i + 1];
                mat += (dn[2 * i] * dn[2 * j + 1] - dn[2 * j] * dn[2 * i + 1]) / 2;
                if (Array.IndexOf(ho, i) < 0) vach += Math.Sqrt(dx * dx + dy * dy);
            }
            for (int i = 0; i <= n; i++) { q[2 * i] = dn[2 * (i % n)]; q[2 * i + 1] = dn[2 * (i % n) + 1] * (k.Lat ? -1 : 1); }
            Net(k, new NutHk { X = k.X, Y = k.Y }, k.Goc, q);
            k.So["MatBang"] = Math.Abs(mat); k.So["Vach"] = vach;
        }

        /// Cửa gió ngoài trời, lam: mép trong ở (x, y) m, dày day về phía goc; rong, cao, day mm.
        public static KhoiHk Louver(double x, double y, double goc, int rong, int cao, double day)
        {
            NutHk o = new NutHk { X = x, Y = y }; double nua = rong / 2.0;
            KhoiHk k = Khoi("LOUVER", o, goc, 0); k.Lop = Hk.LOP_MIENG;
            k.Ten = "HK_LOUVER_" + Hk.VietCo(rong, cao) + "_" + SoVn.Inv(day, 0); k.So["Rong"] = rong; k.So["Cao"] = cao;
            Net(k, o, goc, 0, -nua, day, -nua, day, nua, 0, nua, 0, -nua);
            for (double v = -nua; v < nua - 1; v += 100) Net(k, o, goc, 0, v, day, Math.Min(nua, v + 60));
            return k;
        }

        /// Khung {x0, y0, x1, y1} quanh gốc block, mm.
        static double[] Khung(KhoiHk k, DoKhoiHk doKhoi)
        {
            double[] h = doKhoi == null ? null : doKhoi(k.VaiTro, k.So, k.Chon);
            if (h != null) return h;
            double x, y, vat = Math.Max(VAT, k.Vat);
            switch (k.VaiTro)
            {
                case "HK_CO": x = k.So["Rong"] * (k.Chon["Kieu"].EndsWith("45", StringComparison.Ordinal) ? Math.Sqrt(2) - 1 : k.Chon["Kieu"] == "Vat 90" ? 0.5 : 1); return new double[] { -x, -x, x, x };
                case "HK_CHAC": x = k.So["RongN"] / 2; y = k.So["Rong"] / 2 + CO_NHANH + vat; return new double[] { -x, -y, x + CO_NHANH + vat, y };
                case "HK_QUAT": y = k.So["Rong"] / 2; x = k.Chon["Kieu"] == "Quat" ? y : k.So["Cao"] / 2; return new double[] { -x, -y, x, y };
                default: x = k.So["RongN"] / 2; y = k.So["Rong2"] / 2 + CO_NHANH + vat; return new double[] { -x - VAT, -y, x + vat, y };   // tê, chữ thập
            }
        }

        /// Quạt nằm dọc đoạn ống bắt đầu ở x, từ vị trí tu (mm): côn, nối mềm, thân, nối mềm, côn; khung bao là khối có tham số DaiKhung, RongKhung.
        static void VeQuat(List<KhoiHk> kq, int doan, NutHk x, double goc, double tu, double con, double mem, double than, double rong, double d)
        {
            double a = tu + con, b = a + mem, c = b + than, e = c + mem, het = e + con, r = d / 2, nua = Math.Max(rong, d) / 2 + KHUNG_DU, g = (b + c) / 2;
            kq.Add(Con(Tai(Khoi("HK_CON", x, goc, doan), tu), rong, d, con));
            kq.Add(Con(Tai(Khoi("HK_CON", x, goc, doan), e), d, rong, con));
            KhoiHk q = Khoi("", x, goc, 0); q.Lop = Hk.LOP_MIENG;
            Net(q, x, goc, b, -r, c, -r, c, r, b, r, b, -r);
            foreach (double m in new double[] { a, c })                 // nối mềm: hai mép và nét gấp
            {
                Net(q, x, goc, m, -r, m + mem, -r); Net(q, x, goc, m, r, m + mem, r);
                List<double> gap = new List<double>();
                for (int i = 0; i <= 8; i++) { gap.Add(m + (i % 2 == 0 ? 0 : mem)); gap.Add(-r + d * i / 8); }
                Net(q, x, goc, gap.ToArray());
            }
            double h = 0.12 * d, w = Math.Min(0.3 * than, 150);
            Net(q, x, goc, g - w, -h, g + w, -h, g + w, h, g - w, h, g - w, -h);    // động cơ
            foreach (int s in new int[] { -1, 1 })                                  // cánh
            {
                Net(q, x, goc, g, s * h, g, s * 0.45 * d);
                q.Net[q.Net.Count - 1].Add((double[])q.Net[q.Net.Count - 1][0].Clone());
                foreach (double[] p in q.Net[q.Net.Count - 1]) p[2] = 0.35;
            }
            kq.Add(q);
            KhoiHk k = Khoi("", x, goc, 0); k.Lop = Hk.LOP_NHAN;
            Net(k, x, goc, tu - 50, -nua, het + 50, -nua, het + 50, nua, tu - 50, nua, tu - 50, -nua);
            k = Tai(k, (tu + het) / 2);
            k.So["DaiKhung"] = het - tu + 100; k.So["RongKhung"] = 2 * nua;
            kq.Add(k);
        }

        /// Thêm một nét gãy vào k; dn: cặp {dọc, ngang} mm kể từ nút x, theo hướng goc.
        static void Net(KhoiHk k, NutHk x, double goc, params double[] dn)
        {
            List<double[]> n = new List<double[]>(); double c = Math.Cos(goc) / 1000, s = Math.Sin(goc) / 1000;
            for (int i = 0; i < dn.Length; i += 2) n.Add(new double[] { x.X + dn[i] * c - dn[i + 1] * s, x.Y + dn[i] * s + dn[i + 1] * c, 0 });
            k.Net.Add(n);
        }

        static double DaiCon(double r1, double r2) { return Math.Ceiling(Math.Max(CON_NGAN, CON_DOC * Math.Abs(r1 - r2)) / CON_BOI - 1e-9) * CON_BOI; }
        static double Vua(double dai, double toiDa) { return dai <= toiDa ? dai : toiDa >= CON_BOI ? Math.Floor(toiDa / CON_BOI) * CON_BOI : toiDa > SAI ? toiDa : 0; }

        static KhoiHk Khoi(string vaiTro, NutHk x, double goc, int nut) { KhoiHk k = new KhoiHk(); k.VaiTro = vaiTro; k.X = x.X; k.Y = x.Y; k.Goc = goc; k.Nut = nut; return k; }
        /// Dời khối dọc theo chiều khí của đoạn, mm.
        static KhoiHk Tai(KhoiHk k, double doc) { k.X += doc / 1000 * Math.Cos(k.Goc); k.Y += doc / 1000 * Math.Sin(k.Goc); return k; }
        static KhoiHk Con(KhoiHk k, double r1, double r2, double dai) { k.So["Rong1"] = r1; k.So["Rong2"] = r2; k.So["Dai"] = dai; return k; }
    }
}
