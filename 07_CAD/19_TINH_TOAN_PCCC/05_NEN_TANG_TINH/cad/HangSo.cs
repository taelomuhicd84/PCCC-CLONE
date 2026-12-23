// Khung tính toán PCCC — trị số quy chuẩn của một phép tính: 03_DU_LIEU_TINH/<file>.json, mục "hang_so": khoá -> {gia_tri, don_vi, nguon, nguyen_van}.
// Thiếu file / khoá / nguyên văn ⇒ ném lỗi có tên (luật 19_TINH_TOAN_PCCC/CLAUDE.md: chưa có nguyên văn thì không dùng trị số đó). File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;

namespace TKPCCC.TinhToan
{
    public static class HangSo
    {
        static readonly Dictionary<string, Dictionary<string, object>> nho = new Dictionary<string, Dictionary<string, object>>(StringComparer.OrdinalIgnoreCase);

        public static double So(string tenFile, string khoa)
        {
            Dictionary<string, object> f;
            if (!nho.TryGetValue(tenFile, out f))
            {
                f = DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(tenFile) ?? tenFile)), "hang_so"));
                if (f == null) throw new InvalidDataException("File " + tenFile + " thiếu mục \"hang_so\".");
                nho[tenFile] = f;
            }
            Dictionary<string, object> h = DocJson.Obj(DocJson.Lay(f, khoa));
            double x = h == null ? double.NaN : DocJson.So(DocJson.Lay(h, "gia_tri"));
            if (double.IsNaN(x) || DocJson.Chu(DocJson.Lay(h, "nguon")).Length == 0 || DocJson.Chu(DocJson.Lay(h, "nguyen_van")).Length == 0)
                throw new InvalidDataException("File " + tenFile + ", khoá \"" + khoa + "\": thiếu gia_tri, nguon hoặc nguyen_van.");
            return x;
        }
    }
}
