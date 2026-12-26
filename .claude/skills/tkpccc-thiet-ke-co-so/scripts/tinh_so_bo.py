"""Thiết kế cơ sở: tính sơ bộ bơm, bể nước, chất tạo bọt so với hiện hữu; danh mục hệ thống phát sinh; khối lượng sơ bộ cho báo giá.

  python -X utf8 tinh_so_bo.py <yeu_cau.json> <phat_sinh.json> [-o thư_mục_ra] [--ghi-de]

yeu_cau.json   {"phuong_an": [{"ten", "vung": [{"ten", "loai": "tu_dong|hong|ngoai_nha", "chat": "nuoc|bot", "q_ls", "t_phut",
                "nong_do_pct" (chỉ vùng bọt), "nguon"}], "h_can_m", "nguon_h"}],
                "hien_huu": {"bom_q_ls", "bom_h_m", "be_m3", "nguon"},
                "he_thong" (tuỳ chọn): [{"ten", "hien_co", "can", "ket_luan": "GIỮ NGUYÊN|SỬA|THAY|THÊM MỚI|CHƯA ĐỦ SỐ LIỆU", "ghi_chu"}]}
               Mỗi phương án chỉ liệt kê các vùng chữa cháy ĐỒNG THỜI (máy cộng hết). Chưa có số thì ghi null, không bỏ khoá.
phat_sinh.json [{"ma" ("" khi chưa có trong danh mục), "ten", "dvt", "sl", "tinh_trang", "cach_uoc", "can_cu"}]
Ra (mặc định cạnh yeu_cau.json): tinh_so_bo.json, tinh_so_bo.xlsx, khoi_luong_so_bo.json (tên dự án = tên thư mục ra, web tìm theo tên đó).
"""
from __future__ import annotations

import argparse
import json
import math
import sys
import unicodedata
from datetime import datetime, timezone
from pathlib import Path

VAT_TU = Path(__file__).resolve().parents[4] / "03_DU_LIEU" / "vat_tu.json"
LOAI = {"tu_dong": "Chữa cháy tự động", "hong": "Họng nước trong nhà", "ngoai_nha": "Chữa cháy ngoài nhà"}
CHAT = {"nuoc": "Nước", "bot": "Bọt"}
THIEU_SO = "CHƯA ĐỦ SỐ LIỆU"
KET_LUAN = {"GIỮ NGUYÊN": "xanh", "SỬA": "vang", "THAY": "do", "THÊM MỚI": "do", THIEU_SO: "vang"}      # kết luận -> màu ô
GHI_CHU = ("Mỗi phương án cộng mọi vùng liệt kê: chỉ liệt kê vùng chữa cháy đồng thời.",
           "Lưu lượng vùng bọt lấy theo dung dịch (nước + chất tạo bọt); chỉ phần nước tính vào bể.",
           "Cột áp hiện có là trị số danh định của bơm; lưu lượng cần khác danh định thì phải tra đường đặc tính bơm.",
           "Bể so theo dung tích đã nhập, chưa trừ phần không hút được, chưa cộng nước bổ sung trong lúc chữa cháy.",
           "Chất tạo bọt là lượng tính toán, chưa gồm dự trữ 100 % (TCVN 7336:2021, 5.7.19) và lượng tồn trong đường ống (5.7.20).")


def doc_json(p: Path):
    try:
        return json.loads(p.read_text(encoding="utf-8-sig"))
    except (OSError, ValueError) as e:
        raise SystemExit(f"Không đọc được {p}: {e}")


def ghi_json(p: Path, obj) -> None:
    p.write_text(json.dumps(obj, ensure_ascii=False, indent=1), encoding="utf-8")


def _so(o: dict, khoa: str, noi: str, loi: list, duoi: float = math.inf):
    """Số dương hoặc None (chưa có số). Sai kiểu, thiếu khoá thì ghi vào loi."""
    if khoa not in o:
        loi.append(f"{noi}: thiếu khoá {khoa} (chưa có số thì ghi null)")
        return None
    v = o[khoa]
    if v is not None and (isinstance(v, bool) or not isinstance(v, (int, float)) or not 0 < v < duoi or v == math.inf):
        loi.append(f"{noi}: {khoa} = {v!r} không phải số dương" + (f" nhỏ hơn {duoi}" if duoi < math.inf else ""))
        return None
    return v


def _bao_loi(ten: str, loi: list) -> None:
    if loi:
        raise SystemExit(f"{ten} sai {len(loi)} mục:\n  " + "\n  ".join(loi))


def _tong(ds: list):
    return None if None in ds else round(sum(ds), 3)


def tinh(yc: dict) -> dict:
    """Nhu cầu từng phương án, so với hiện hữu. Đầu vào sai: SystemExit liệt kê đủ các mục sai."""
    loi: list = []
    if not isinstance(yc, dict) or not isinstance(yc.get("hien_huu"), dict) or not isinstance(yc.get("phuong_an"), list) or not yc["phuong_an"]:
        raise SystemExit("yeu_cau.json phải có phuong_an (danh sách không rỗng) và hien_huu")
    hh = {k: _so(yc["hien_huu"], k, "hien_huu", loi) for k in ("bom_q_ls", "bom_h_m", "be_m3")}
    hh["nguon"] = yc["hien_huu"].get("nguon") or ""
    ra = []
    for i, pa in enumerate(yc["phuong_an"], 1):
        noi = f"phuong_an[{i}]"
        if not isinstance(pa, dict) or not isinstance(pa.get("vung"), list) or not pa["vung"]:
            loi.append(f"{noi}: phải có vung là danh sách không rỗng")
            continue
        vung = []
        for j, v in enumerate(pa["vung"], 1):
            if not isinstance(v, dict):
                loi.append(f"{noi}.vung[{j}]: không phải object")
                continue
            ten = v.get("ten") or f"vùng {j}"
            o = f"{noi}.vung[{j}] ({ten})"
            for khoa, cho in (("loai", LOAI), ("chat", CHAT)):
                if v.get(khoa) not in cho:
                    loi.append(f"{o}: {khoa} = {v.get(khoa)!r}, chỉ nhận {', '.join(cho)}")
            bot = v.get("chat") == "bot"
            q, t = _so(v, "q_ls", o, loi), _so(v, "t_phut", o, loi)
            c = _so(v, "nong_do_pct", o, loi, 100) if bot else 0
            dd = None if None in (q, t) else q * t * 60 / 1000
            du = None not in (dd, c)
            vung.append({"ten": ten, "loai": v.get("loai"), "chat": v.get("chat"), "q_ls": q, "t_phut": t, "nong_do_pct": c if bot else None,
                         "v_dung_dich_m3": None if dd is None else round(dd, 3), "nuoc_m3": round(dd * (1 - c / 100), 3) if du else None,
                         "chat_tao_bot_l": round(dd * c * 10, 3) if du else None, "nguon": v.get("nguon") or ""})
        h = _so(pa, "h_can_m", noi, loi)
        q, be = _tong([v["q_ls"] for v in vung]), _tong([v["nuoc_m3"] for v in vung])
        thieu_q = [f"{v['ten']}: q_ls" for v in vung if v["q_ls"] is None]
        thieu_be = [f"{v['ten']}: {k}" for v in vung for k in ("q_ls", "t_phut", "nong_do_pct")
                    if v[k] is None and (k != "nong_do_pct" or v["chat"] == "bot")]
        ss = []
        for muc, dv, can, khoa, thieu in (("Lưu lượng bơm", "l/s", q, "bom_q_ls", thieu_q),
                                          ("Cột áp bơm", "m", h, "bom_h_m", ["h_can_m"] if h is None else []),
                                          ("Bể nước", "m³", be, "be_m3", thieu_be)):
            co = hh[khoa]
            thieu = thieu + ([f"hien_huu: {khoa}"] if co is None else [])
            chenh = None if thieu else round(co - can, 2)
            ss.append({"muc": muc, "don_vi": dv, "can": can, "co": co, "chenh": chenh,
                       "ket_luan": THIEU_SO if thieu else "ĐỦ" if chenh >= 0 else "THIẾU", "thieu_so": thieu})
        ra.append({"ten": pa.get("ten") or f"Phương án {i}", "vung": vung, "tong_q_ls": q, "tong_nuoc_m3": be,
                   "tong_chat_tao_bot_l": _tong([v["chat_tao_bot_l"] for v in vung]), "h_can_m": h, "nguon_h": pa.get("nguon_h") or "", "so_sanh": ss})
    ht = yc.get("he_thong") or []
    for i, h in enumerate(ht, 1):
        thieu = [k for k in ("ten", "hien_co", "can") if not h.get(k)] if isinstance(h, dict) else ["ten"]
        if thieu or h.get("ket_luan") not in KET_LUAN:
            loi.append(f"he_thong[{i}]: " + (f"thiếu {', '.join(thieu)}" if thieu else f"ket_luan = {h.get('ket_luan')!r}, chỉ nhận {', '.join(KET_LUAN)}"))
    _bao_loi("yeu_cau.json", loi)
    return {"hien_huu": hh, "phuong_an": ra, "he_thong": ht, "ghi_chu": list(GHI_CHU)}


def khoi_luong(ps: list, du_an: str) -> tuple[dict, list]:
    """(khối lượng đúng kiểu KhoiLuong của web, [(dòng, lý do không ghi)])."""
    if not isinstance(ps, list):
        raise SystemExit("phat_sinh.json phải là danh sách")
    dvt = {v["ma"]: v["dvt"] for v in doc_json(VAT_TU)["vat_tu"]}
    gon = lambda s: unicodedata.normalize("NFKC", str(s or "")).strip().casefold()      # "m²" = "m2", "Bộ" = "bộ"
    loi, ngoai, sl, ghi = [], [], {}, {}
    for i, d in enumerate(ps, 1):
        if not isinstance(d, dict) or not d.get("ten"):
            loi.append(f"phat_sinh[{i}]: thiếu ten")
            continue
        q, ma = _so(d, "sl", f"phat_sinh[{i}] ({d['ten']})", loi), str(d.get("ma") or "").strip()
        ly_do = ("giữ nguyên, không phát sinh" if gon(d.get("tinh_trang")) == "giữ nguyên" else
                 "có điều kiện, báo giá tách riêng" if gon(d.get("tinh_trang")).startswith("có điều kiện") else
                 "chưa có mã trong danh mục" + (f": {ma}" if ma else "") if ma not in dvt else
                 "chưa có số lượng" if q is None else
                 f"đơn vị lệch danh mục: {d.get('dvt')!r}, mã {ma} tính theo {dvt[ma]}" if gon(d.get("dvt")) != gon(dvt[ma]) else "")
        if ly_do:
            ngoai.append((d, ly_do))
            continue
        sl[ma] = round(sl.get(ma, 0) + q, 3)
        ghi.setdefault(ma, []).append(f"{d.get('tinh_trang') or 'chưa ghi tình trạng'}; ước: {d.get('cach_uoc') or 'chưa ghi cách ước'}")
    _bao_loi("phat_sinh.json", loi)
    return {"du_an": du_an, "ban_ve": "ước theo thiết kế cơ sở", "luc": datetime.now(timezone.utc).isoformat(timespec="milliseconds").replace("+00:00", "Z"),
            "dong": [{"ma": m, "sl": q} for m, q in sl.items()], "ghi_chu": {m: " | ".join(g) for m, g in ghi.items()}}, ngoai


def xlsx(kq: dict, ps: list, ngoai: list, ra: Path) -> None:
    from openpyxl import Workbook
    from openpyxl.formatting.rule import FormulaRule
    from openpyxl.styles import Alignment, Border, Font, PatternFill, Side

    vien = Border(*(Side(style="thin", color="999999"),) * 4)
    boc = Alignment(wrap_text=True, vertical="top")
    dam, nhap = Font(bold=True), Font(color="0000FF")                    # chữ xanh: ô nhập
    to = {k: PatternFill("solid", fgColor=m, bgColor=m) for k, m in (("dau", "D9E1F2"), ("do", "F8CBAD"), ("vang", "FFE699"), ("xanh", "C6EFCE"))}

    def dong(ws, gia_tri, dau=False, ct=()):
        """Thêm một dòng có viền; ct = số cột chứa công thức, cột khác là chữ hoặc số thường."""
        r = ws.max_row + 1
        for i, v in enumerate(gia_tri, 1):
            c = ws.cell(r, i, v)
            if isinstance(v, str) and i not in ct:
                c.data_type = "s"                                       # chữ trong hồ sơ bắt đầu bằng "=" không thành công thức
            c.border, c.alignment = vien, boc
            if dau:
                c.font, c.fill = dam, to["dau"]
        return r

    def o_nhap(ws, r, cot):
        for c in cot:
            ws[f"{c}{r}"].font = nhap
            if ws[f"{c}{r}"].value is None:
                ws[f"{c}{r}"].fill = to["vang"]

    def tieu_de(ws, chu, r=None):
        c = ws.cell(r or ws.max_row + 2, 1, chu)
        c.data_type, c.font = "s", Font(bold=True, size=12)

    wb = Workbook()
    s1 = wb.active
    s1.title = "Tính bơm và bể"
    s2, s3 = wb.create_sheet("Hệ thống phát sinh"), wb.create_sheet("Nguồn số liệu")
    tieu_de(s3, "NGUỒN SỐ LIỆU ĐẦU VÀO", 1)
    dong(s3, ["Mục", "Trị số", "Đơn vị", "Nguồn"], dau=True)

    def nguon(muc, o, dv, tu):
        dong(s3, [muc, f"=IF('{s1.title}'!{o}=\"\",\"THIẾU\",'{s1.title}'!{o})", dv, tu or "CHƯA GHI NGUỒN"], ct=(2,))

    tieu_de(s1, "TÍNH SƠ BỘ BƠM VÀ BỂ NƯỚC CHỮA CHÁY (chữ xanh: ô nhập; ô vàng: thiếu số, điền vào là tự tính lại)", 1)
    dong(s1, ["Hiện hữu", "Trị số", "Đơn vị"], dau=True)
    hh, o_hh = kq["hien_huu"], {}
    for khoa, ten, dv in (("bom_q_ls", "Lưu lượng bơm", "l/s"), ("bom_h_m", "Cột áp bơm", "m"), ("be_m3", "Bể nước", "m³")):
        r = dong(s1, [ten, hh[khoa], dv])
        o_nhap(s1, r, "B")
        o_hh[khoa] = f"B{r}"
        nguon(f"Hiện hữu: {ten}", f"B{r}", dv, hh["nguon"])
    for pa in kq["phuong_an"]:
        tieu_de(s1, pa["ten"])
        dong(s1, ["Vùng", "Loại", "Chất", "q (l/s)", "t (phút)", "Nồng độ (%)", "V dung dịch (m³)", "Nước vào bể (m³)", "Chất tạo bọt (lít)"], dau=True)
        dau = s1.max_row + 1
        for v in pa["vung"]:
            r, bot = s1.max_row + 1, v["chat"] == "bot"
            du = f"COUNT(F{r}:G{r})=2"
            dong(s1, [v["ten"], LOAI[v["loai"]], CHAT[v["chat"]], v["q_ls"], v["t_phut"], v["nong_do_pct"], f'=IF(COUNT(D{r}:E{r})=2,D{r}*E{r}*60/1000,"")',
                      f'=IF({du},G{r}*(1-F{r}/100),"")' if bot else f"=G{r}", f'=IF({du},G{r}*F{r}*10,"")' if bot else 0], ct=(7, 8, 9))
            o_nhap(s1, r, "DEF" if bot else "DE")
            for cot, khoa, dv in (("D", "q", "l/s"), ("E", "t", "phút")) + ((("F", "nồng độ", "%"),) if bot else ()):
                nguon(f"{pa['ten']} – {v['ten']}: {khoa}", f"{cot}{r}", dv, v["nguon"])
        cuoi = s1.max_row
        cong = {c: f'=IF(COUNT({c}{dau}:{c}{cuoi})={len(pa["vung"])},SUM({c}{dau}:{c}{cuoi}),"")' for c in "DHI"}
        tong = dong(s1, ["Tổng", None, None, cong["D"], None, None, None, cong["H"], cong["I"]], ct=(4, 8, 9))
        for c in s1[tong]:
            c.font = dam
        dong(s1, ["So với hiện hữu", "Cần", "Hiện có", "Chênh", "Kết luận", "Đơn vị"], dau=True)
        for muc, can, khoa, dv in (("Lưu lượng bơm", f"=D{tong}", "bom_q_ls", "l/s"), ("Cột áp bơm", pa["h_can_m"], "bom_h_m", "m"),
                                   ("Bể nước", f"=H{tong}", "be_m3", "m³")):
            r = s1.max_row + 1
            dong(s1, [muc, can, f'=IF({o_hh[khoa]}="","",{o_hh[khoa]})', f'=IF(COUNT(B{r}:C{r})=2,ROUND(C{r}-B{r},2),"")',
                      f'=IF(D{r}="","{THIEU_SO}",IF(D{r}>=0,"ĐỦ","THIẾU "&-D{r}&" {dv}"))', dv], ct=(2, 3, 4, 5))
            if khoa == "bom_h_m":
                o_nhap(s1, r, "B")
                nguon(f"{pa['ten']}: cột áp cần", f"B{r}", "m", pa["nguon_h"])
            for dk, mau in ((f'$D{r}=""', "vang"), (f"$D{r}<0", "do"), (f"$D{r}>=0", "xanh")):
                s1.conditional_formatting.add(f"E{r}", FormulaRule(formula=[dk], fill=to[mau], stopIfTrue=True))
    tieu_de(s1, "Ghi chú")
    for g in GHI_CHU:
        s1.cell(s1.max_row + 1, 1, g)

    ly_do = {id(d): ly for d, ly in ngoai}
    tieu_de(s2, "HỆ THỐNG PHÁT SINH (khối lượng sơ bộ)", 1)
    dong(s2, ["TT", "Mã", "Tên", "ĐVT", "Số lượng", "Tình trạng", "Cách ước", "Căn cứ", "Vào khối lượng sơ bộ"], dau=True)
    for i, d in enumerate(ps, 1):
        r = dong(s2, [i] + [d.get(k) for k in ("ma", "ten", "dvt", "sl", "tinh_trang", "cach_uoc", "can_cu")] + [ly_do.get(id(d), "có")])
        if id(d) in ly_do:
            s2.cell(r, 9).fill = to["vang"]
    cot = [(s1, (30, 22, 12, 12, 24, 12, 16, 16, 18)), (s2, (5, 18, 40, 8, 10, 18, 45, 45, 40)), (s3, (60, 12, 10, 70))]
    if kq["he_thong"]:
        s0 = wb.create_sheet("Hệ thống hiện hữu", 0)
        tieu_de(s0, "HỆ THỐNG HIỆN HỮU SO VỚI YÊU CẦU CỦA CÔNG NĂNG MỚI", 1)
        dong(s0, ["TT", "Hệ thống", "Hiện có", "Cần", "Kết luận", "Điều kiện, việc phải làm"], dau=True)
        for i, h in enumerate(kq["he_thong"], 1):
            s0.cell(dong(s0, [i] + [h.get(k) for k in ("ten", "hien_co", "can", "ket_luan", "ghi_chu")]), 5).fill = to[KET_LUAN[h["ket_luan"]]]
        cot.append((s0, (5, 30, 42, 42, 20, 60)))
        wb.active = 0
    for ws, rong in cot:
        for i, w in enumerate(rong):
            ws.column_dimensions["ABCDEFGHI"[i]].width = w
        ws.page_setup.paperSize, ws.page_setup.orientation, ws.page_setup.fitToHeight = 9, "landscape", 0
        ws.sheet_properties.pageSetUpPr.fitToPage = True
    try:
        wb.save(ra)
    except PermissionError:
        raise SystemExit(f"Không ghi được {ra}: đóng file trong Excel rồi chạy lại")


def main(argv=None):
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser(prog="tinh_so_bo", description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("yeu_cau")
    ap.add_argument("phat_sinh")
    ap.add_argument("-o", "--ra", help="thư mục ra, mặc định thư mục của yeu_cau.json")
    ap.add_argument("--ghi-de", action="store_true", help="cho phép thay khoi_luong_so_bo.json đã có")
    a = ap.parse_args(argv)
    ra = Path(a.ra or Path(a.yeu_cau).parent).resolve()
    ps = doc_json(Path(a.phat_sinh))
    kq = tinh(doc_json(Path(a.yeu_cau)))
    kl, ngoai = khoi_luong(ps, ra.name)
    ra.mkdir(parents=True, exist_ok=True)
    xlsx(kq, ps, ngoai, ra / "tinh_so_bo.xlsx")
    ghi_json(ra / "tinh_so_bo.json", kq)

    if not kq["hien_huu"]["nguon"]:
        print("Hiện hữu: chưa ghi nguồn")
    for pa in kq["phuong_an"]:
        print(f"{pa['ten']}: q = {pa['tong_q_ls']} l/s, nước = {pa['tong_nuoc_m3']} m³, chất tạo bọt = {pa['tong_chat_tao_bot_l']} lít (None = thiếu số)")
        for s in pa["so_sanh"]:
            them = f" {-s['chenh']:g} {s['don_vi']}" if s["ket_luan"] == "THIẾU" else f" ({'; '.join(s['thieu_so'])})" if s["thieu_so"] else ""
            print(f"  {s['muc']}: cần {s['can']}, hiện có {s['co']} {s['don_vi']}: {s['ket_luan']}{them}")
        for ten, tu in [(v["ten"], v["nguon"]) for v in pa["vung"]] + [("Cột áp cần", pa["nguon_h"])]:
            if not tu:
                print(f"  {ten}: chưa ghi nguồn")
    if ngoai:
        print(f"{len(ngoai)} dòng phát sinh KHÔNG vào khoi_luong_so_bo.json:")
        for d, ly in ngoai:
            print(f"  {d['ten']}: {ly}")
    f = ra / "khoi_luong_so_bo.json"
    if f.exists() and not a.ghi_de:
        print(f"GIỮ NGUYÊN {f} đã có, CHƯA cập nhật {len(kl['dong'])} mã; muốn thay thì thêm --ghi-de")
    else:
        ghi_json(f, kl)
        print(f"Đã ghi {f}: {len(kl['dong'])} mã")
    print(f"Đã ghi {ra / 'tinh_so_bo.xlsx'} và tinh_so_bo.json")


if __name__ == "__main__":
    main()
