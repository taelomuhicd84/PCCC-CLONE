"""Bảng đối chiếu PCCC: chọn bảng, đọc dòng tiết kiệm token, lập file kết quả, gộp phần của agent, kiểm, xuất.

  python -X utf8 bang_doi_chieu.py danhmuc
  python -X utf8 bang_doi_chieu.py chon --cong-nang "khách sạn" [--cao 18,4 | 15-21] [--co bao_chay=1,sprinkler=0]
  python -X utf8 bang_doi_chieu.py khung KT7.1 [--tu 40] [--den 80]
  python -X utf8 bang_doi_chieu.py dong KT7.1 "#85"        (hoặc theo TT: "6.4")
  python -X utf8 bang_doi_chieu.py tim KT7.1 "hành lang"
  python -X utf8 bang_doi_chieu.py lamviec KS -o 12_KET_QUA/<dự án>/doi_chieu.json [--loai khao_sat|tham_dinh]
  python -X utf8 bang_doi_chieu.py job 12_KET_QUA/<dự án>/doi_chieu.json KT7.1 [--tu 0 --den 70]   (-> jobs/, phan/)
  python -X utf8 bang_doi_chieu.py gop 12_KET_QUA/<dự án>/doi_chieu.json phan1.json [phan2.json …] [--giu-so]
  python -X utf8 bang_doi_chieu.py kiem 12_KET_QUA/<dự án>/doi_chieu.json
  python -X utf8 bang_doi_chieu.py luat 12_KET_QUA/<dự án>/doi_chieu.json [-o soat_nguoc.md]   (kiến nghị cạnh nguyên văn điều)
  python -X utf8 bang_doi_chieu.py xlsx 12_KET_QUA/<dự án>/doi_chieu.json [-o ra.xlsx]
  python -X utf8 bang_doi_chieu.py md 12_KET_QUA/<dự án>/doi_chieu.json [--ma KS] [--chi-loi] [--cat 300]
  python -X utf8 bang_doi_chieu.py bcks 12_KET_QUA/<dự án>/doi_chieu.json [-o BCKS_<tên>.xlsx] [--mau mẫu_khác.xlsx]

Bảng A1–A26 (hệ thống theo công năng), B1–B14 (theo hệ thống), KT (kiến trúc theo công năng + chiều cao) chép từ
SKILL-PCCC-NEW 24743f9 (03_DU_LIEU/bang); KS là khung khảo sát – tư vấn của TKPCCC. Cách dùng: SKILL.md thư mục cha.
"""
from __future__ import annotations

import argparse
import fnmatch
import json
import re
import sys
from pathlib import Path

DATA = Path(__file__).resolve().parents[1] / "data"
KET_LUAN = {"DAT": "ĐẠT", "CHUA_DAT": "CHƯA ĐẠT", "CAN_XAC_NHAN": "CẦN XÁC NHẬN", "KHONG_AP_DUNG": "KHÔNG ÁP DỤNG"}
LOI_KL = ("CHUA_DAT", "CAN_XAC_NHAN")
SUA = ("thiet_ke", "ket_luan", "ly_do", "phuong_an", "khung", "nguon")   # trường agent được điền

# Bảng hệ thống theo công năng (A) — thứ tự quan trọng: mẫu cụ thể trước mẫu chung (chép chon_bang.ts).
LUAT_A = [(r"karaoke|vũ trường|F2\.1", "A12"), (r"hỗn hợp", "A3"), (r"chung cư|nhà ở tập thể|F1\.3", "A2"),
          (r"khách sạn|nhà nghỉ|F1\.2", "A5"), (r"văn phòng|F4\.3", "A4"), (r"nhà trẻ|mẫu giáo|mầm non", "A6"),
          (r"trường|tiểu học|THCS|THPT|phổ thông", "A7"), (r"bệnh viện|phòng khám|y tế", "A8"),
          (r"trung tâm thương mại|TTTM|siêu thị|chợ", "A9"), (r"sân vận động|nhà thi đấu|thể thao", "A10"),
          (r"rạp chiếu|rạp hát|cinema", "A11"), (r"gara|bãi đỗ xe|nhà để xe", "A13"), (r"cửa hàng xăng|cây xăng", "A16"),
          (r"kho xăng", "A18"), (r"LPG", "A19"), (r"LNG", "A20"), (r"trạm chiết|san chiết|khí đốt", "A17"),
          (r"vật liệu nổ", "A21"), (r"trạm biến áp", "A22"), (r"hầm đường bộ", "A23"), (r"tàu biển", "A24"),
          (r"thủy nội địa.*hàng", "A25"), (r"thủy nội địa|tàu khách", "A26"), (r"sản xuất|nhà xưởng|xưởng|F5\.1", "A14"),
          (r"kho|F5\.2", "A15"), (r"hạ tầng", "A1")]
# Bảng kiến trúc (thẩm định xây dựng): theo công năng, có bảng chia theo mốc chiều cao PCCC.
LUAT_KT = [(r"karaoke|vũ trường|F2\.1", "KT15"), (r"hỗn hợp", ([28, 50], ["KT5.1", "KT5.2", "KT5.3"])),
           (r"chung cư|nhà ở tập thể|F1\.3", ([28, 75], ["KT4.1", "KT4.2", "KT4.3"])),
           (r"khách sạn|nhà nghỉ|F1\.2", ([28, 50], ["KT7.1", "KT7.2", "KT7.3"])),
           (r"văn phòng|F4\.3", ([28, 50], ["KT6.1", "KT6.2", "KT6.3"])), (r"nhà trẻ|mẫu giáo|mầm non", "KT8"),
           (r"trường|tiểu học|THCS|THPT|phổ thông", "KT9"), (r"bệnh viện|phòng khám|y tế", "KT10"),
           (r"trung tâm thương mại|TTTM|siêu thị", "KT12"), (r"chợ", "KT11"), (r"sân vận động|nhà thi đấu|thể thao", "KT13"),
           (r"rạp chiếu|rạp hát|cinema", "KT14"), (r"gara|bãi đỗ xe|nhà để xe", "KT16"), (r"cửa hàng xăng|cây xăng", "KT19"),
           (r"kho xăng", "KT20"), (r"LPG", "KT24"), (r"LNG", "KT25"), (r"vật liệu nổ", "KT26"), (r"điện mặt trời", "KT28"),
           (r"trạm biến áp", "KT29"), (r"hầm đường bộ", "KT30"), (r"sản xuất|nhà xưởng|xưởng|F5\.1", "KT17"),
           (r"kho|F5\.2", "KT18")]
HE_THONG_BANG = {"tram_bom": "B3", "ngoai_nha": "B4", "hong_nuoc": "B5", "sprinkler": "B6", "bot_co_dinh": "B7",
                 "khi_hoa_long": "B8", "khi_nen": "B9", "khi": "B10", "sol_khi": "B11"}
# Khoá `kien_nghi` (thẩm định): tên hệ thống dùng đúng danh sách này, đúng thứ tự này trong hai file giao
HE_THONG = ("Hồ sơ pháp lý, thuyết minh", "Kiến trúc", "Báo cháy tự động", "Chữa cháy bằng nước", "Chữa cháy bằng khí, bột",
            "Đèn sự cố, chỉ dẫn thoát nạn, loa", "Bình chữa cháy, dụng cụ", "Điện PCCC", "Chống khói")
LOAI_KN = {"KN": "Kiến nghị", "KC": "Khuyến cáo", "TB": "Trình bày", "NP": "Ngoài phạm vi"}
LOAI_HO_SO = ("THẨM ĐỊNH", "THẨM DUYỆT ĐIỀU CHỈNH", "THẨM ĐỊNH CẢI TẠO", "THẨM ĐỊNH ĐIỀU CHỈNH", "CẦN XÁC NHẬN")
CAM = re.compile(r"có vẻ|dường như|có lẽ|hình như|hay không|kiểm tra tại hiện trường|\bPA\s*\d|\?", re.I)
KY_HIEU_TO = re.compile(r"\b[A-ZĐ]{2,5}-\d{1,3}[A-Z]?\b")
BANG_LUON_XET = ["B12", "B13", "B14"]   # bình + dụng cụ, đèn sự cố + loa, điện PCCC: mọi công trình


def doc_json(p: Path):
    return json.loads(p.read_text(encoding="utf-8"))


def ghi_json(p: Path, obj) -> None:
    p.parent.mkdir(parents=True, exist_ok=True)
    p.write_text(json.dumps(obj, ensure_ascii=False, indent=1), encoding="utf-8")


def doc_bang(ma: str) -> dict:
    f = {p.stem.lower(): p for p in DATA.glob("*.json") if p.stem != "index"}.get(ma.lower())
    if not f:
        raise SystemExit(f"Không có bảng {ma}; xem lệnh danhmuc")
    return doc_json(f)


def phan_cua(ma: str) -> str:
    return "khao_sat" if ma == "KS" else "xay_dung" if ma.startswith("KT") else "he_thong"


def la_so_cot(r: dict) -> bool:
    """Dòng đánh số cột (1, 2, 3, 5, 6) ở đầu một số bảng gốc."""
    return str(r.get("noi_dung", "")).strip().isdigit() and str(r.get("quy_dinh", "")).strip().isdigit()


def can_xet(ma: str, r: dict) -> bool:
    if r.get("nhom") or la_so_cot(r):
        return False
    return ma == "KS" or bool(str(r.get("quy_dinh", "")).strip() or str(r.get("khoan_dieu", "")).strip())


def _cao(s: str | None) -> float | tuple | None:
    """--cao: "18,4" -> 18.4; khoảng "15-21" / "15,5 – 21" -> (15.5, 21.0) (chiều cao ước lượng)."""
    if s is None or not str(s).strip():
        return None
    so = [float(x.replace(",", ".")) for x in re.findall(r"\d+(?:[.,]\d+)?", str(s))]
    if len(so) == 1:
        return so[0]
    if len(so) == 2 and re.search(r"\d\s*[-–—]\s*\d", str(s)):
        return (min(so), max(so))
    raise SystemExit(f"--cao {s!r}: ghi một số (18,4) hoặc khoảng (15-21)")


def chon(cong_nang: str, cao: float | tuple | None, co: dict) -> dict:
    tim = lambda luat: next((ma for re_, ma in luat if re.search(re_, cong_nang, re.I)), None)  # noqa: E731
    kt = tim(LUAT_KT)
    kt_ly_do, can_chon, thieu = None, None, []
    if isinstance(kt, tuple):          # bảng kiến trúc chia theo mốc chiều cao PCCC ("đến 28m", "từ trên 28m đến 50m"…)
        moc, ds = kt
        muc = lambda h: next((m for gh, m in zip(moc, ds) if h <= gh), ds[-1])  # noqa: E731
        lo, hi = (cao, cao) if isinstance(cao, (int, float)) else (cao or (None, None))
        if lo is None:
            kt, can_chon, thieu = None, list(ds), ["chieu_cao_pccc_m"]
            kt_ly_do = (f"thiếu chiều cao PCCC: bảng kiến trúc chia theo mốc {', '.join(f'{h} m' for h in moc)} "
                        f"({', '.join(ds)}); nhập --cao <m> hoặc khoảng ước lượng --cao a-b rồi chạy lại")
        elif muc(lo) != muc(hi):
            can_chon = [m for m in ds if ds.index(muc(lo)) <= ds.index(m) <= ds.index(muc(hi))]
            kt, thieu = None, ["chieu_cao_pccc_m"]
            kt_ly_do = (f"chiều cao PCCC {lo}–{hi} m vắt mốc ({', '.join(can_chon)}): xác định chiều cao trước khi chọn bảng")
        else:
            kt = muc(lo)
    ht = [{"ma": m, "ly_do": "xét cho mọi công trình"} for m in BANG_LUON_XET]
    if co.get("bao_chay_dia_chi") is True:
        ht.append({"ma": "B2", "ly_do": "thiết kế có báo cháy địa chỉ"})
    elif co.get("bao_chay") is not False:
        ht.append({"ma": "B1", "ly_do": "thiết kế có báo cháy" if co.get("bao_chay") else "chưa rõ có hay không: xét để kết luận đối tượng trang bị"})
    for k, m in HE_THONG_BANG.items():
        if co.get(k) is True:
            ht.append({"ma": m, "ly_do": "thiết kế có hệ thống"})
        elif co.get(k) is None and k in ("sprinkler", "hong_nuoc"):
            ht.append({"ma": m, "ly_do": "chưa rõ có hay không: xét để kết luận đối tượng trang bị"})
    ht.sort(key=lambda x: int(x["ma"][1:]))
    a = tim(LUAT_A)
    xd = {"ma": kt, "ly_do": kt_ly_do or (f"công năng {cong_nang!r}" + (f", cao PCCC {cao}" if cao is not None else "")
                                          if kt else "chưa có bảng kiến trúc: chọn tay")}
    if can_chon:
        xd["can_chon"] = can_chon
    ra = {"xay_dung": xd,
          "cong_nang": {"ma": a, "ly_do": f"công năng {cong_nang!r}" if a else "chưa nhận ra công năng: chọn tay"},
          "he_thong": ht, "thieu": thieu}
    ra["lenh_lamviec"] = ",".join(m for m in [kt, a] + [x["ma"] for x in ht] if m)
    return ra


def _co(s: str | None) -> dict:
    ra = {}
    for kv in filter(None, (s or "").split(",")):
        k, _, v = kv.partition("=")
        ra[k.strip()] = {"1": True, "0": False}.get(v.strip())
    return ra


def _ngan(s, n: int) -> str:
    s = " ".join(str(s or "").split())
    return s if len(s) <= n else s[: n - 1] + "…"


def lamviec(mas: list[str], ra: Path, loai: str) -> dict:
    dc = doc_json(ra) if ra.exists() else {
        "loai": loai, "ban_ve": "ban_ve.pdf", "zoom": 1.6,
        "cong_trinh": {"ten": "", "dia_diem": "", "chu_dau_tu": "", "cong_nang": "", "nhom_f": "", "so_tang_noi": None,
                       "so_tang_ham": None, "chieu_cao_pccc_m": None, "dien_tich_san_m2": None, "khoi_tich_m3": None,
                       "bac_chiu_lua": "", "cap_s": "", "he_thong": {}, "nguon": {}, "thieu": []},
        "bang": [], "ghi_chu": []}
    co = {b["ma"] for b in dc["bang"]}
    for ma in mas:
        b = doc_bang(ma)
        if b["ma"] in co:
            continue
        dong = [{"idx": r["idx"], "tt": r.get("tt", ""), "noi_dung": r.get("noi_dung", ""), "quy_dinh": r.get("quy_dinh", ""),
                 "khoan_dieu": r.get("khoan_dieu", ""), "goi_y": r.get("goi_y", ""), "tra_o": r.get("tra_o", ""),
                 "nhom": bool(r.get("nhom")), "thong_tin": bool(r.get("thong_tin")), "xet": can_xet(b["ma"], r), "thiet_ke": "", "ket_luan": "", "ly_do": "",
                 "phuong_an": [], "khung": [], "nguon": ""}
                for r in b["dong"] if not la_so_cot(r)]
        dc["bang"].append({"ma": b["ma"], "ten": b["ten"], "phan": phan_cua(b["ma"]), "dau_bang": b.get("dau_bang", []),
                           "dong": dong})
    ghi_json(ra, dc)
    return {"ok": True, "file": str(ra), "bang": [(b["ma"], sum(r["xet"] for r in b["dong"])) for b in dc["bang"]]}


def _ds(k) -> list:
    """Số khung của một mục ghi chú: một số hoặc danh sách (một ghi chú chung cho nhiều dòng)."""
    return list(k) if isinstance(k, list) else ([] if k is None else [k])


LUOC_DO = DATA.parent / "thong_so_cong_trinh.schema.json"


def _trong(v) -> bool:
    return v in (None, "", [], {})


def _loi_nguon(n) -> str | None:
    """Nguồn một thông số: {trang, trich, loai, do_tin_cay, xac_nhan}. Trả lỗi (chuỗi) hoặc None."""
    ld = doc_json(LUOC_DO)["nguon"]
    if not isinstance(n, dict):
        return "thiếu nguồn {trang, trich, loai, do_tin_cay, xac_nhan}" if _trong(n) else None   # chuỗi cũ: kiem cảnh báo
    if not str(n.get("trich") or "").strip():
        return "nguồn thiếu 'trich' (chữ nguyên văn hoặc phép tính)"
    if n.get("loai") not in ld["loai"]:
        return f"nguồn 'loai' phải là một trong {ld['loai']}"
    if not isinstance(n.get("trang"), int) and n.get("loai") != "nguoi_dung":
        return "nguồn thiếu 'trang' (số trang PDF)"
    for k in ("do_tin_cay", "xac_nhan"):
        if n.get(k) not in ld[k]:
            return f"nguồn '{k}' phải là một trong {ld[k]}"
    return None


def _de_xuat(p: dict, ten: str, sai: list) -> list:
    """`de_xuat_thong_so` của file phần (cũ: `cong_trinh` + `cong_trinh.nguon`) -> [{truong, gia_tri, nguon}] đã kiểm."""
    truong = doc_json(LUOC_DO)["truong"]
    ds = list(p.get("de_xuat_thong_so") or [])
    cu = dict(p.get("cong_trinh") or {})
    nguon_cu = cu.pop("nguon", {}) or {}
    ds += [{"truong": k, "gia_tri": v, "nguon": nguon_cu.get(k)} for k, v in cu.items() if k not in ("thieu", "he_thong")]
    for x in ds:
        k = x.get("truong")
        if k not in truong:
            sai.append(f"{ten}: trường '{k}' không có trong lược đồ ({', '.join(truong)})")
        elif _trong(x.get("gia_tri")):
            sai.append(f"{ten}: '{k}' không có giá trị (thiếu thì không đề xuất)")
        elif (e := _loi_nguon(x.get("nguon")) or (None if isinstance(x.get("nguon"), dict) else "nguồn phải là đối tượng")):
            sai.append(f"{ten}: '{k}' = {x.get('gia_tri')!r}: {e}")
    return ds


def kiem_cong_trinh(ct: dict) -> tuple[list, list]:
    """-> (lỗi, cảnh báo) của khối cong_trinh theo lược đồ: trường bắt buộc có giá trị hoặc nằm trong `thieu`;
    trường có giá trị phải có nguồn; còn xung đột -> lỗi."""
    ld = doc_json(LUOC_DO)
    loi, cb = [], []
    nguon, thieu = ct.get("nguon") or {}, set(ct.get("thieu") or [])
    for k in ld["bat_buoc"]:
        if _trong(ct.get(k)) and k not in thieu:
            loi.append(f"cong_trinh.{k}: thiếu giá trị (bản vẽ không có thì ghi '{k}' vào cong_trinh.thieu)")
    for k in ld["truong"]:
        if _trong(ct.get(k)):
            continue
        e = _loi_nguon(nguon.get(k))
        if e:
            loi.append(f"cong_trinh.{k} = {ct.get(k)!r}: {e}")
        elif not isinstance(nguon.get(k), dict):
            cb.append(f"cong_trinh.{k}: nguồn dạng chuỗi {nguon.get(k)!r}, nên ghi {{trang, trich, loai, do_tin_cay, xac_nhan}}")
    for x in ct.get("xung_dot") or []:
        loi.append(f"cong_trinh.{x.get('truong')}: xung đột {x.get('gia_tri')} (nguồn {x.get('nguon')}) — chốt một giá trị rồi xoá mục xung_dot")
    return loi, cb


def gop(ra: Path, phan: list[Path], giu_so: bool) -> dict:
    """Gộp file phần (agent điền) vào doi_chieu.json theo idx; số khung đánh lại nối tiếp (trừ --giu-so)."""
    dc = doc_json(ra)
    bang = {b["ma"]: b for b in dc["bang"]}
    de_xuat, sai = {}, []                       # kiểm thông số công trình của MỌI file phần trước khi ghi gì
    for f in phan:
        de_xuat[f] = _de_xuat(doc_json(f), f.name, sai)
    if sai:
        raise SystemExit("Thông số công trình trong file phần không hợp lệ (lược đồ thong_so_cong_trinh.schema.json của skill):\n"
                         + "\n".join(sai))
    so = [k for b in dc["bang"] for r in b["dong"] for k in r["khung"]] + [k for g in dc["ghi_chu"] for k in _ds(g.get("khung"))] \
        + [k for m in dc.get("kien_nghi", []) for k in m.get("khung", [])]
    tiep = max([k for k in so if isinstance(k, int)] + [0]) + 1
    dem = 0
    for f in phan:
        p = doc_json(f)
        if p.get("ma") not in bang:
            raise SystemExit(f"{f}: bảng {p.get('ma')!r} chưa có trong {ra.name} (chạy lamviec trước)")
        doi = {}
        if not giu_so:
            for k in sorted({k for r in p.get("dong", []) for k in r.get("khung", [])} | {k for g in p.get("ghi_chu", []) for k in _ds(g.get("khung"))}
                            | {k for m in p.get("kien_nghi", []) for k in m.get("khung", [])}, key=str):
                doi[k], tiep = tiep, tiep + 1
        theo_idx = {r["idx"]: r for r in bang[p["ma"]]["dong"]}
        for r in p.get("dong", []):
            if r.get("idx") not in theo_idx:
                raise SystemExit(f"{f}: bảng {p['ma']} không có dòng idx {r.get('idx')}")
            for k in SUA:
                if k in r:
                    theo_idx[r["idx"]][k] = [doi.get(x, x) for x in r[k]] if k == "khung" else r[k]
            dem += 1
        for g in p.get("ghi_chu", []):
            k = g.get("khung")
            dc["ghi_chu"].append({**g, "khung": [doi.get(x, x) for x in k] if isinstance(k, list) else doi.get(k, k)})
        for m in p.get("kien_nghi", []):
            dc.setdefault("kien_nghi", []).append({**m, "khung": [doi.get(x, x) for x in m.get("khung", [])]})
        ct = dc["cong_trinh"]
        for x in de_xuat[f]:                     # agent đề xuất thông số: điền trường trống, khác giá trị đã có -> xung đột
            k, v = x["truong"], x["gia_tri"]
            if _trong(ct.get(k)):
                ct[k] = v
                ct.setdefault("nguon", {})[k] = x["nguon"]
            elif ct.get(k) != v:
                ct.setdefault("xung_dot", []).append({"truong": k, "gia_tri": [ct.get(k), v], "nguon": [ct.get("nguon", {}).get(k), x["nguon"]],
                                                      "file": f.name})
    # xếp theo loại, hệ thống, trang; tên lạ để cuối cho `kiem` báo
    vi_tri = lambda ds, x: ds.index(x) if x in ds else len(ds)  # noqa: E731
    dc.get("kien_nghi", []).sort(key=lambda m: (vi_tri(list(LOAI_KN), m.get("loai")), vi_tri(HE_THONG, m.get("he_thong")), min(m.get("trang") or [0])))
    ghi_json(ra, dc)
    return {"ok": True, "dong_da_gop": dem, "ghi_chu": len(dc["ghi_chu"]), "kien_nghi": len(dc.get("kien_nghi", []))}


GOC = Path(__file__).resolve().parents[4]          # thư mục dự án TKPCCC
# Văn bản nêu ở cột Khoản Điều → file tri thức chép nguyên văn (tìm điều trong các file này)
VAN_BAN = {"QCVN 06": (r"QCVN\s*0?6\b", ["02_DIEU_KHOAN/**/*.md", "01_TRI_THUC/**/qcvn06-*.md", "01_TRI_THUC/**/dinh-nghia.md"]),
           "QCVN 10": (r"QCVN\s*10\b", ["01_TRI_THUC/**/qcvn10-2025-*.md"]),
           "TCVN 7568-14": (r"7568", ["01_TRI_THUC/07_BAO_CHAY/tcvn7568-14-2025.md"]),
           "TCVN 7336": (r"7336", ["01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-7336-2021-*.md"]),
           "TCVN 13456": (r"13456", ["01_TRI_THUC/09_DEN_LOA_SU_CO/tcvn13456-2022-nguyen-van.md"]),
           "TCVN 7435-1": (r"7435", ["01_TRI_THUC/10_BINH_DUNG_CU/tcvn7435-1-2004.md"]),
           "TCVN 4513": (r"4513", ["01_TRI_THUC/08_CHUA_CHAY_NUOC/tcvn-4513-1988-*.md"]),
           "QCVN 12:2014": (r"QCVN\s*12\b", ["01_TRI_THUC/09_DEN_LOA_SU_CO/qcvn12-2014-*.md"]),
           "TT 103/2025": (r"103/2025", ["01_TRI_THUC/01_CHUNG_THUAT_NGU/qcvn10-2025-chung.md"]),
           "NĐ 105/2025": (r"105/2025|347/2026", ["01_TRI_THUC/02_PHAP_LY_THAM_DINH/nghi-dinh-tham-dinh-dieu-chinh.md"])}
SO = r"((?:[A-Z]\.\d{1,2}|\d{1,2}\.\d{1,2})(?:\.\d{1,2})*[a-z]?)(?![\w.])"    # 3.2.6.1, G.1.2, G.2a; không bắt 1.500, 10.2023
SO_DIEU = re.compile(r"(?<![0-9A-Za-z_.])" + SO)          # nhận cả "Đ3.2.6.2" (số dính liền chữ Đ)
# Văn bản KHÔNG có trong VAN_BAN (không có file nguyên văn): số điều của nó không được gán sang văn bản bên cạnh
VB_KHAC = re.compile(r"\b(QCVN|TCVN|TCXDVN|NFPA|ISO|EN|BS)\s*(\d+(?:-\d+)*)|\b(N[ĐD]|TT)\s*(\d+/\d{4})"
                     r"|\b(Nghị\s*định|Thông\s*tư)\s*(\d+/\d{4})|\b(Luật)\s+([^/,;]+)")
DAU = r"^\s*(?:#+\s*|[-*]\s*)?(?:\*\*)?"
DAU_DIEU = re.compile(DAU + r"(?:Điều\s+|Mục\s+)?" + SO)   # "Bảng …" không cắt điều
# Mục của các SKILL.md mà agent cần (trích nguyên vào quy_tac_agent.md, agent khỏi đọc cả 3 file)
QUY_TAC = [("tkpccc-tham-dinh", ["Luật viết một kiến nghị", "Soát ngoài bảng", "Nguyên tắc", "Ba loại đầu vào", "Không trùng lắp", "File phần"]),
           ("tkpccc-bang-doi-chieu", ['Cột "Tra ở"']), ("tkpccc-ghi-chu-ban-ve", ["Đặc tả mục ghi chú", "Quy tắc ghi"])]
_dong_file: dict = {}


def _doc_dong(p: Path) -> list:
    if p not in _dong_file:
        _dong_file[p] = p.read_text(encoding="utf-8").splitlines()
    return _dong_file[p]


def _van_ban(phan: str) -> str | None:
    """Tên văn bản nêu trong một phần của cột Khoản Điều: khoá của VAN_BAN, hoặc tên văn bản khác (vd "TCVN 13456")."""
    vb = next((ten for ten, (m, _) in VAN_BAN.items() if re.search(m, phan, re.I)), None)
    if vb:
        return vb
    m = VB_KHAC.search(phan)
    if not m:
        return None
    a, b = [g for g in m.groups() if g][:2]
    return f"{a} {' '.join(b.split())}"


def _dieu_trong(khoan_dieu: str) -> list:
    """[(số điều, văn bản)] từ cột Khoản Điều; văn bản gán theo phần "/" chứa nó hoặc phần kế sau (vd "Đ 3.2.6 / QCVN 06:2022").
    Văn bản không có trong VAN_BAN vẫn được gán (tên của nó) để số điều không bị trích nhầm sang QCVN 06 / QCVN 10."""
    ra, cho, vb_cuoi = [], [], None
    kd = re.sub(r"\b(QCVN|TCVN)\s*/\s*(\d)", r"\1 \2", str(khoan_dieu or ""))   # "Đ 7.1 TCVN / 6396-72:2010"
    for phan in kd.split("/"):
        vb = _van_ban(phan)
        if re.search(r"Bảng\s+\S+", phan, re.I):         # "Bảng B.1 mục 1.2": số sau "mục" là dòng của bảng, không phải điều
            phan = re.sub(r"mục\s+[\d.]+", "", phan, flags=re.I)
        cho += SO_DIEU.findall(phan)
        if vb:
            ra += [(s, vb) for s in cho]
            cho, vb_cuoi = [], vb
    return ra + [(s, vb_cuoi) for s in cho]


def _file_tim(tra_o: str, vb: str | None) -> list:
    """File tìm điều: theo cột Tra ở trước (tiền tố tên file), rồi theo văn bản. Chỉ giữ file thuộc ĐÚNG văn bản của điều
    (cột Tra ở có khi trỏ skill QCVN 06 cho dòng căn cứ TCVN 7568-14, QCVN 10…); văn bản không có trong VAN_BAN -> rỗng."""
    if vb not in VAN_BAN:
        return []
    mau = VAN_BAN[vb][1]
    ds = []
    for t in re.split(r"[,;+]\s*|\s+\+\s+", str(tra_o or "")):
        t = t.strip().split(" ")[0].removesuffix(".md")
        if re.fullmatch(r"[\w-]{4,}", t):
            ds += sorted(GOC.glob(f"02_DIEU_KHOAN/**/{t}*.md")) + sorted(GOC.glob(f"01_TRI_THUC/**/{t}*.md"))  # thư mục hạng mục 01_…12_
    ds = [p for p in ds if any(fnmatch.fnmatch(p.relative_to(GOC).as_posix(), g) for g in mau)]
    for g in mau:
        ds += sorted(GOC.glob(g))
    return list(dict.fromkeys(ds))


def _trich_dieu(so: str, files: list, toi_da: int = 2500) -> tuple[str, str] | None:
    """Đoạn nguyên văn của điều `so`: từ dòng mở đầu điều tới điều kế không phải điều con (hoặc tiêu đề cùng cấp).
    Tìm dòng mở đầu là tiêu đề, chữ đậm hoặc đầu dòng trước; dòng gạch đầu dòng (thường là tóm tắt) chỉ dùng khi không có."""
    duoi = r"(?:Bảng\s+|Điều\s+|Mục\s+)?" + re.escape(so) + r"(?![\w.])"
    tim = [(p, i) for mo in (re.compile(r"^\s*(?:#+\s*(?:\d+\.\s+)?)?(?:\*\*)?" + duoi), re.compile(DAU + duoi)) for p in files
           for i, d in enumerate(_doc_dong(p)) if mo.match(d)]
    for p, i in tim[:1]:
        ds = _doc_dong(p)
        cap = len(re.match(r"#*", ds[i].strip()).group())
        j = i + 1
        while j < len(ds):
            d = ds[j]
            m = DAU_DIEU.match(d)
            if (m and m.group(1) != so and not m.group(1).startswith(so + ".")) or \
                    (cap and re.match(r"#{1,%d}\s" % cap, d.strip())):
                break
            j += 1
        doan = "\n".join(ds[i:j]).strip()
        if len(doan) > toi_da:
            doan = doan[:toi_da].rsplit("\n", 1)[0] + f"\n… (đọc tiếp: {p.relative_to(GOC).as_posix()} từ dòng {i + 1})"
        return f"{p.relative_to(GOC).as_posix()}:{i + 1}", doan
    return None


def _muc_skill(ten: str, dau: str) -> str:
    ds = (GOC / ".claude" / "skills" / ten / "SKILL.md").read_text(encoding="utf-8").splitlines()
    i = next((i for i, d in enumerate(ds) if d.startswith("## " + dau)), None)
    if i is None:
        raise SystemExit(f"skill {ten} không còn mục '## {dau}': sửa QUY_TAC trong bang_doi_chieu.py")
    j = next((j for j in range(i + 1, len(ds)) if ds[j].startswith("## ")), len(ds))
    return "\n".join(ds[i:j]).strip()


def job(f: Path, ma: str, tu: int, den: int, ra: Path, phan: Path) -> dict:
    """File giao việc cho agent: toàn văn các dòng chưa kết luận của một bảng (khoảng idx) + điều khoản nguyên văn trích sẵn.
    Ghi kèm cong_trinh.md, quy_tac_agent.md dùng chung mọi job (agent đọc một lần, không mở các SKILL.md)."""
    dc = doc_json(f)
    b = next((b for b in dc["bang"] if b["ma"].lower() == ma.lower()), None)
    if not b:
        raise SystemExit(f"{f.name} chưa có bảng {ma} (chạy lamviec trước)")
    dong = [r for r in b["dong"] if r["xet"] and not r["ket_luan"] and tu <= r["idx"] <= den]
    phan_ten = {"xay_dung": "XÂY DỰNG", "he_thong": "HỆ THỐNG PCCC", "khao_sat": "KHẢO SÁT"}[b["phan"]]
    # thông tin công trình một file chung cho mọi job (sửa một chỗ, agent nhiều job đọc một lần); nguồn vẫn là doi_chieu.json
    ct = f.parent / "cong_trinh.md"
    ct.write_text("# Thông tin công trình đã biết\n```json\n" + json.dumps(dc["cong_trinh"], ensure_ascii=False, indent=1) + "\n```\n",
                  encoding="utf-8")
    qt = f.parent / "quy_tac_agent.md"
    qt.write_text("# Quy tắc cho agent (trích nguyên từ SKILL.md lúc chạy job)\n\n"
                  + "\n\n".join(_muc_skill(ten, d) for ten, ds in QUY_TAC for d in ds) + "\n", encoding="utf-8")
    t = [f"# Job {b['ma']} – {b['ten']} – phần {phan_ten} (idx {tu}–{min(den, b['dong'][-1]['idx'])})", "",
         f"Đọc cùng một lượt: `{ct}` (thông tin công trình) và `{qt}` (quy tắc); không mở các SKILL.md, không chép thông tin công trình vào ly_do.",
         f"Bản vẽ: `{f.parent / dc.get('ban_ve', 'ban_ve.pdf')}`. Ảnh trang có lưới: `{f.parent / 'anh'}/luoi_<trang>.png` "
         f"(zoom {dc.get('zoom', 1.6)}). Xem chi tiết: lệnh `cat` của skill tkpccc-ghi-chu-ban-ve (vùng quanh đối tượng, phóng 2).", "",
         f"## Dòng cần xét ({len(dong)}), toàn văn", ""]
    dieu = {}                                       # (số, văn bản) → các idx dùng; mỗi điều trích một lần
    for r in dong:
        t.append(f"### #{r['idx']} · TT {r['tt'] or '-'} · {' '.join(str(r['noi_dung']).split())}")
        for k, ten in (("quy_dinh", "Quy định"), ("khoan_dieu", "Khoản Điều"), ("goi_y", "Gợi ý"), ("tra_o", "Tra ở")):
            if str(r.get(k) or "").strip():
                t.append(f"- {ten}: {' '.join(str(r[k]).split())}")
        for so, vb in _dieu_trong(r.get("khoan_dieu")):
            dieu.setdefault((so, vb), {"idx": [], "tra_o": r.get("tra_o")})["idx"].append(r["idx"])
    t += ["", "## Điều khoản nguyên văn (trích tự động, mỗi điều một lần; cần thêm thì mở đúng file:dòng)", ""]
    khong = []
    for (so, vb), v in dieu.items():
        kq = _trich_dieu(so, _file_tim(v["tra_o"], vb)) if vb in VAN_BAN else None   # không rõ / không có file nguyên văn
        if kq:
            t += [f"### {so} — {kq[0]} (dòng #{', #'.join(map(str, v['idx']))})", *("> " + d for d in kq[1].splitlines()), ""]
        else:
            khong.append(f"{so} ({vb})" if vb else so)
    if khong:
        t += [f"Không tìm thấy nguyên văn: {', '.join(khong)}. Chỉ dùng cột Quy định của dòng; cần trị số khác thì ghi \"cần tra <văn bản>\".", ""]
    t += ["## Trả lời", f"Ghi ĐÚNG MỘT JSON vào `{phan}` theo mục \"File phần\" trong `{qt.name}` "
          f"(\"ma\": \"{b['ma']}\"; số khung đánh từ 1 trong file này, lệnh gop tự đánh lại)."]
    ra.parent.mkdir(parents=True, exist_ok=True)
    phan.parent.mkdir(parents=True, exist_ok=True)
    ra.write_text("\n".join(t) + "\n", encoding="utf-8")
    return {"ok": True, "job": str(ra), "phan": str(phan), "so_dong": len(dong), "dieu_trich": len(dieu) - len(khong),
            "dieu_khong_thay": len(khong)}


def _dong_luat(loai: str, so: str, phan: str, files: list) -> tuple | None:
    """Dòng nguyên văn của "Bảng 1" (TCVN), "Điều 9" (nghị định), "chú thích 3 Phụ lục A": ưu tiên dòng có đúng khoản, điểm và dòng tiêu đề."""
    mau = re.compile(rf"Điều\s+{so}\b" if loai == "Điều" else rf"^\W*{loai}\s+{so}\b", re.I)
    con = [re.compile(re.sub(r"\s+", r"\\s+", t) + r"\b", re.I) for t in re.findall(r"(?:khoản|điểm|chú thích)\s+\w+", phan, re.I)]
    ds = [(p, i, d) for p in files for i, d in enumerate(_doc_dong(p)) if mau.search(d)]
    ds.sort(key=lambda t: not re.match(r"\s*(\*\*|#)", t[2]))      # dòng tiêu đề trước
    if loai == "Phụ lục":                       # chỉ dẫn tới chú thích của phụ lục, không nhận căn cứ là cả phụ lục
        ds = [(p, j, d) for p, i, _ in ds for j, d in enumerate(_doc_dong(p)) if j > i and any(m.match(d) for m in con)][:1]
    if not ds:
        return None
    p, i, _ = min(ds, key=lambda t: -sum(bool(m.search(t[2])) for m in con))
    return f"{p.relative_to(GOC).as_posix()}:{i + 1}", "\n".join(_doc_dong(p)[i:i + (15 if loai == "Bảng" else 3)])


LECH_HO_SO = re.compile(r"không thống nhất", re.I)


def _can_cu(chu: str) -> list:
    """[(tên điều, (file:dòng, nguyên văn) hoặc None)] của ô căn cứ một kiến nghị; hai văn bản cách nhau bằng dấu ";".
    Phần "Không thống nhất hồ sơ" không phải điều luật nên bỏ qua; "Phụ lục X" đi kèm số điều chỉ là chỗ đứng của điều đó."""
    ra = []
    for phan in str(chu).split(";"):
        if LECH_HO_SO.search(phan):
            continue
        vb = _van_ban(phan)
        files = _file_tim("", vb)
        thay = [(f"{s} {vb}", _trich_dieu(s, files)) for s, _ in _dieu_trong(phan)]
        if thay:
            phan = re.sub(r"Phụ lục\s+[A-Z](?![\w.])", "", phan)
        thay += [(f"{loai} {s} {vb}", _dong_luat(loai, s, phan, files))
                 for loai, s in re.findall(r"(Bảng|Điều|Phụ lục)\s+(\d+|[A-Z])(?![\w.])", phan)]
        ra += thay or [(phan.strip() or "(trống)", None)]
    return ra


def _danh_so(ds: list) -> list:
    """[(mã, mục)]: KN đánh 1, 2, 3…; KC1, TB1, NP1… (ghi_chu_pdf.py và xuat_word.mjs đánh cùng cách)."""
    dem: dict = {}
    ra = []
    for m in ds:
        dem[m.get("loai")] = dem.get(m.get("loai"), 0) + 1
        ra.append((f"{'' if m.get('loai') == 'KN' else m.get('loai')}{dem[m.get('loai')]}", m))
    return ra


def kiem_kien_nghi(dc: dict) -> tuple[list, list]:
    """Luật viết kiến nghị (SKILL tkpccc-tham-dinh, mục "Luật viết một kiến nghị"), phần máy kiểm được."""
    loi, canh_bao, hs, ds = [], [], dc.get("loai_ho_so") or {}, dc["kien_nghi"]
    if hs.get("ten") not in LOAI_HO_SO or not hs.get("dien") or not hs.get("thanh_phan"):
        loi.append(f"loai_ho_so: cần `ten` ({', '.join(LOAI_HO_SO)}), `dien`, `thanh_phan`")
    ve = {(str(k), g.get("trang")) for g in dc.get("ghi_chu", []) for k in _ds(g.get("khung"))}
    da_gap, nhom, truoc = {}, set(), None
    for ma, m in _danh_so(ds):
        ten, loai, chu = f"kien_nghi {ma}", m.get("loai"), f"{m.get('noi_dung', '')} {m.get('sua', '')}"
        thieu = [k for k in ("he_thong", "to", "trang", "noi_dung") + (("sua",) if loai != "NP" else ()) if not m.get(k)]
        if loai not in LOAI_KN or thieu:
            loi.append(f"{ten}: loai {loai!r} không hợp lệ" if loai not in LOAI_KN else f"{ten}: thiếu {', '.join(thieu)}")
            continue
        if m["he_thong"] not in HE_THONG:
            loi.append(f"{ten}: he_thong {m['he_thong']!r} không có; dùng một trong: {'; '.join(HE_THONG)}")
        if (loai, m["he_thong"]) != truoc and (loai, m["he_thong"]) in nhom:
            loi.append(f"{ten}: hệ thống {m['he_thong']} bị tách nhiều nhóm, xếp liền nhau")
        truoc = (loai, m["he_thong"])
        nhom.add(truoc)
        if c := CAM.search(chu):
            loi.append(f"{ten}: cụm {c.group()!r} không dùng trong kiến nghị (nêu hiện trạng, trị số, việc phải sửa)")
        if loai not in ("KN", "KC"):
            continue
        if m["he_thong"] == "Kiến trúc" and "kien_truc" not in hs.get("thanh_phan", []):
            loi.append(f"{ten}: hồ sơ chỉ có hệ thống, lỗi kiến trúc để loại NP (một dòng ở cuối file Word)")
        if "Đề nghị" not in m["noi_dung"]:
            loi.append(f"{ten}: noi_dung phải theo mẫu \"<hiện trạng, tờ, trị số>. Đề nghị <việc> (<tờ>).\"")
        if not any(t in m["sua"] for t in m["to"]):
            canh_bao.append(f"{ten}: `sua` chưa nêu sửa tờ nào trong {', '.join(m['to'])}")
        can_cu = str(m.get("can_cu", ""))
        if LECH_HO_SO.search(can_cu):
            if len(set(m["to"]) | set(KY_HIEU_TO.findall(m["noi_dung"]))) < 2 and len(re.findall(r"[“\"']([^”\"']+)[”\"']", m["noi_dung"])) < 2:
                loi.append(f"{ten}: không thống nhất thì nêu đủ hai chỗ (hai tờ, hoặc trích hai chỗ trong một tờ)")
        if dieu := _can_cu(can_cu):
            loi += [f"{ten}: căn cứ {t!r} không có nguyên văn trong 01_TRI_THUC, 02_DIEU_KHOAN (văn bản hết hiệu lực, chưa nạp, "
                    "hoặc chưa ghi tới điều, điểm)" for t, thay in dieu if not thay]
            khoa = (can_cu, tuple(sorted(m["to"])), tuple(sorted(map(str, m.get("khung") or []))))
            if khoa in da_gap:
                loi.append(f"{ten}: trùng căn cứ và vị trí với kien_nghi {da_gap[khoa]}, gộp lại")
            da_gap.setdefault(khoa, ma)
        if thieu := [t for t in m["trang"] if not any((str(k), t) in ve for k in m.get("khung") or [])]:
            canh_bao.append(f"{ten}: chưa có khung trên trang {thieu}; bảng tóm tắt PDF sẽ trỏ tới trang không có chỗ khoanh")
    if hs.get("ten") in LOAI_HO_SO[1:] and not (ds and ds[0].get("loai") == "KN" and ds[0].get("he_thong") == HE_THONG[0]):
        loi.append(f"{hs['ten']}: kiến nghị số 1 phải là nộp hồ sơ đã duyệt cũ (he_thong {HE_THONG[0]!r})")
    co = {str(k) for m in ds for k in m.get("khung") or []}
    loi += [f"{b['ma']} #{r['idx']}: CHƯA ĐẠT chưa có kiến nghị nào cùng số khung" for b in dc["bang"] for r in b["dong"]
            if r.get("ket_luan") == "CHUA_DAT" and not co & {str(k) for k in r.get("khung") or []}]
    return loi, canh_bao


def luat(dc: dict) -> str:
    """Bản soát ngược: từng KN, KC cạnh nguyên văn điều dẫn (mỗi điều trích một lần)."""
    ra, da = ["# Soát ngược kiến nghị", ""], {}
    for ma, m in _danh_so(dc.get("kien_nghi", [])):
        if m.get("loai") not in ("KN", "KC"):
            continue
        ra += [f"## {ma} · {', '.join(m['to'])} · trang {', '.join(map(str, m['trang']))} · khung {', '.join(map(str, m.get('khung') or ['-']))}",
               f"- Nội dung: {m['noi_dung']}", f"- Hướng dẫn: {m['sua']}", f"- Căn cứ: {m.get('can_cu', '')}"]
        for t, thay in _can_cu(m.get("can_cu", "")):
            if t in da:
                ra.append(f"- {t}: nguyên văn ở mục {da[t]}")
            else:
                da[t] = ma
                ra += [f"- {t}: {thay[0]}", *("> " + d for d in thay[1].splitlines())] if thay else [f"- {t}: KHÔNG CÓ NGUYÊN VĂN"]
        ra.append("")
    return "\n".join(ra)


def kiem(dc: dict) -> dict:
    loi, canh_bao = kiem_cong_trinh(dc.get("cong_trinh") or {})
    if "kien_nghi" in dc:
        a, b = kiem_kien_nghi(dc)
        loi, canh_bao = loi + a, canh_bao + b
    dem = {}
    khung_ve = {k for g in dc.get("ghi_chu", []) for k in _ds(g.get("khung"))}
    khung_dong = set()
    for b in dc["bang"]:
        d = dem.setdefault(b["ma"], {k: 0 for k in list(KET_LUAN) + ["xac_dinh", "chua_xet"]})
        for r in b["dong"]:
            ten = f"{b['ma']} #{r['idx']} (TT {r['tt'] or '-'})"
            kl = r.get("ket_luan", "")
            if kl and kl not in KET_LUAN:
                loi.append(f"{ten}: ket_luan {kl!r} không hợp lệ ({', '.join(KET_LUAN)})")
                continue
            khung_dong |= set(r.get("khung", []))
            if not r.get("xet") and not kl:
                continue
            if not kl:                       # dòng thông tin (số tầng, chiều cao…): ghi giá trị ở ly_do là đã xác định
                d["xac_dinh" if r.get("thong_tin") and str(r.get("ly_do", "")).strip() else "chua_xet"] += 1
                continue
            d[kl] += 1
            if kl != "DAT" and not str(r.get("ly_do", "")).strip():
                loi.append(f"{ten}: {KET_LUAN[kl]} nhưng thiếu lý do")
            if kl in LOI_KL and not r.get("khung"):
                canh_bao.append(f"{ten}: {KET_LUAN[kl]} chưa có khung trên bản vẽ")
            if kl == "CHUA_DAT" and not r.get("phuong_an") and "kien_nghi" not in dc:
                canh_bao.append(f"{ten}: CHƯA ĐẠT chưa có phương án điều chỉnh")
    for k in sorted(khung_dong - khung_ve, key=str):
        canh_bao.append(f"khung {k}: dòng có ghi nhưng chưa vẽ trên PDF (ghi_chu)")
    khung_kn = {k for m in dc.get("kien_nghi", []) for k in m.get("khung") or []}
    for k in sorted(khung_ve - khung_dong - khung_kn, key=str):
        canh_bao.append(f"khung {k}: có trên PDF nhưng không dòng nào ghi")
    return {"ok": not loi, "dem": dem, "loi": loi, "canh_bao": canh_bao}


def o_ket_luan(r: dict) -> str:
    if not r.get("ket_luan"):
        if r.get("thong_tin") and r.get("ly_do"):
            return str(r["ly_do"])
        return "" if not r.get("xet") else "(chưa xét)"
    t = KET_LUAN[r["ket_luan"]] + (f": {r['ly_do']}" if r.get("ly_do") else "")
    return "\n".join([t] + [str(x) for x in r.get("phuong_an", [])])


def md(dc: dict, ma: str | None, chi_loi: bool, cat: int) -> str:
    ra = []
    for b in dc["bang"]:
        if ma and b["ma"].lower() != ma.lower():
            continue
        ra += [f"### {b['ma']} – {b['ten']}", "",
               "| TT | Nội dung đối chiếu | Nội dung thiết kế | Quy định | Khoản Điều | Kết luận | Khung |", "|---|---|---|---|---|---|---|"]
        o = lambda s: _ngan(s, cat).replace("|", "/") if cat else " ".join(str(s or "").split()).replace("|", "/")  # noqa: E731
        for r in b["dong"]:
            if chi_loi and r.get("ket_luan") not in LOI_KL:
                continue
            if r.get("nhom"):
                ra.append(f"| **{r['tt']}** | **{r['noi_dung']}** | | | | | |")
                continue
            if not r.get("xet") and not r.get("ket_luan") and not chi_loi:
                ra.append(f"| {r['tt']} | {o(r['noi_dung'])} | | | | | |")
                continue
            kl = o_ket_luan(r).replace("\n", " · ")
            ra.append(f"| {r['tt']} | {o(r['noi_dung'])} | {o(r.get('thiet_ke'))} | {o(r.get('quy_dinh'))} | {o(r.get('khoan_dieu'))} | "
                      f"{kl.replace('|', '/')} | {', '.join(map(str, r.get('khung', [])))} |")
        ra.append("")
    return "\n".join(ra)


def xlsx(dc: dict, ra: Path) -> dict:
    from openpyxl import Workbook
    from openpyxl.styles import Alignment, Border, Font, PatternFill, Side

    nen = {"CHUA_DAT": "F8CBAD", "CAN_XAC_NHAN": "FFE699", "DAT": "C6EFCE", "KHONG_AP_DUNG": "EDEDED"}
    vien = Border(*(Side(style="thin", color="999999"),) * 4)
    boc = Alignment(wrap_text=True, vertical="top")
    wb = Workbook()
    ws = wb.active
    ws.title = "Tóm tắt"
    ws.append(["BẢNG ĐỐI CHIẾU PCCC – " + ("KHẢO SÁT, TƯ VẤN" if dc.get("loai") == "khao_sat" else "THẨM ĐỊNH (sơ bộ)")])
    ws["A1"].font = Font(bold=True, size=13)
    for k, v in dc.get("cong_trinh", {}).items():
        if v not in (None, "", [], {}):
            ws.append([k, json.dumps(v, ensure_ascii=False) if isinstance(v, (dict, list)) else v])
    ws.append([])
    ws.append(["Bảng", "Tên"] + list(KET_LUAN.values()) + ["Xác định", "Chưa xét"])
    dem = kiem(dc)["dem"]
    for b in dc["bang"]:
        ws.append([b["ma"], b["ten"]] + [dem[b["ma"]][k] for k in list(KET_LUAN) + ["xac_dinh", "chua_xet"]])
    ws.column_dimensions["A"].width, ws.column_dimensions["B"].width = 22, 60
    for b in dc["bang"]:
        s = wb.create_sheet(b["ma"][:31])
        s.append([f"{b['ma']} – {b['ten']}"])
        s["A1"].font = Font(bold=True, size=12)
        s.append(["TT", "Nội dung đối chiếu", "Nội dung thiết kế", "Quy định", "Khoản Điều", "Kết luận", "Khung"])
        for c in s[2]:
            c.font, c.fill, c.border, c.alignment = Font(bold=True), PatternFill("solid", fgColor="D9E1F2"), vien, boc
        for r in b["dong"]:
            s.append([r["tt"], r["noi_dung"], r.get("thiet_ke", ""), r.get("quy_dinh", ""), r.get("khoan_dieu", ""),
                      o_ket_luan(r), ", ".join(map(str, r.get("khung", [])))])
            for c in s[s.max_row]:
                c.border, c.alignment = vien, boc
                if r.get("nhom"):
                    c.font, c.fill = Font(bold=True), PatternFill("solid", fgColor="EDEDED")
            if r.get("ket_luan") in nen:
                s.cell(s.max_row, 6).fill = PatternFill("solid", fgColor=nen[r["ket_luan"]])
        for col, w in zip("ABCDEFG", (7, 34, 40, 60, 22, 55, 8)):
            s.column_dimensions[col].width = w
        s.freeze_panes = "A3"
    ra.parent.mkdir(parents=True, exist_ok=True)
    wb.save(ra)
    return {"ok": True, "xlsx": str(ra), "sheet": len(wb.sheetnames)}


# Mẫu báo cáo khảo sát mặc định của người dùng (chốt 2026-11-02): sheet NOTE, cột F:H nội dung, cột I ghi chú + ảnh.
MAU_BCKS = Path(__file__).resolve().parents[4] / "03_DU_LIEU" / "mau_bao_cao" / "BCKS_mau.xlsx"
BCKS_NHAN = {"THÔNG TIN": "thong_tin", "PHÁP L": "phap_ly", "KHOẢNG CÁCH": "khoang_cach", "GIAO THÔNG": "giao_thong",
             "THOÁT NẠN": "thoat_nan", "NGĂN CHÁY": "ngan_chay", "HỆ THỐNG": "he_thong", "TƯ VẤN": "tu_van"}


def _hang_bcks(ws) -> dict:
    """Hạng mục → các hàng của nó, đọc theo nhãn cột A của mẫu (mẫu 4 mục hay 7 mục đều được)."""
    gop = {m.min_row: m.max_row for m in ws.merged_cells.ranges if m.min_col == 1 and m.min_row >= 10}
    ra = {}
    for r in range(10, 40):
        nhan = str(ws.cell(r, 1).value or "").upper()
        k = next((v for n, v in BCKS_NHAN.items() if n in nhan), None)
        if k:
            ra[k] = tuple(range(r, gop.get(r, r) + 1))
    return ra


# Cột I của mẫu ≈ 650 px. Excel in hàng thấp hơn ≈ 7 % còn ảnh giữ cỡ, nên 1 px ảnh chiếm ≈ 0,81 pt chiều cao hàng
# (đo trên bản PDF xuất từ Excel, 2026-11-02).
COT_I_PX, PT_ANH = 430, 0.81   # cột I rộng 61 ký tự ≈ 430 px (sửa 2026-11-09: 640 làm ảnh thứ hai tràn khỏi cột)


def _rich(chu, font=None):
    """Dòng bắt đầu bằng '!' ⇒ chữ đỏ đậm (vd bể nước PCCC trong mục Hệ thống); không có thì giữ chuỗi thường."""
    if not chu or "!" not in chu:
        return chu
    from openpyxl.cell.rich_text import CellRichText, TextBlock
    from openpyxl.cell.text import InlineFont
    ten, co = (font.name, font.sz) if font is not None and font.name else ("Times New Roman", 12)   # CÙNG font, cỡ với ô mẫu (người dùng dặn 2026-11-06)
    do = InlineFont(rFont=ten, sz=co, b=True, color="FFFF0000")
    thuong = InlineFont(rFont=ten, sz=co)
    ds = chu.split("\n")
    nl = lambda i: "\n" if i < len(ds) - 1 else ""
    return CellRichText(*[TextBlock(do, x[1:].lstrip() + nl(i)) if x.startswith("!") else TextBlock(thuong, x + nl(i)) for i, x in enumerate(ds)])


def _so_dong(s, ky_tu_dong: int) -> int:
    return sum(max(1, -(-len(x) // ky_tu_dong)) for x in str(s).split("\n")) if s else 0


def _xep_anh(kt: list, tren: float) -> tuple[list, float]:
    """Xếp ảnh (rộng, cao px) trái sang phải, hết cột I thì xuống hàng: vị trí (x px, y pt từ đỉnh ô), chiều cao cần (pt)."""
    vt, cx, cy, hmax = [], 0, tren, 0
    for w, h in kt:
        if cx and cx + w > COT_I_PX:
            cx, cy, hmax = 0, cy + hmax * PT_ANH + 4, 0
        vt.append((cx, cy))
        cx, hmax = cx + w + 6, max(hmax, h)
    return vt, cy + hmax * PT_ANH + 4


def _cat_anh(pdf: Path, a: dict, zoom: float, ra: Path) -> Path:
    """Cắt vùng `hop` (px ảnh lưới ở `zoom`, chiều nhìn thấy) của trang `trang`, kèm annotation."""
    import pymupdf
    from PIL import Image

    z = 2.0
    with pymupdf.open(pdf) as doc:
        pix = doc[a["trang"] - 1].get_pixmap(matrix=pymupdf.Matrix(z, z))
        im = Image.frombytes("RGB", (pix.width, pix.height), pix.samples)
    k = z / a.get("zoom", zoom)
    im = im.crop(tuple(round(v * k) for v in a["hop"]))
    if a.get("quay"):  # trang xoay: quay = số độ xoay cùng chiều kim đồng hồ để chữ thẳng đứng
        im = im.rotate(-int(a["quay"]), expand=True)
    im.save(ra)
    return ra


def bcks(dc: dict, f: Path, ra: Path, mau: Path = MAU_BCKS) -> dict:
    """Điền mẫu BCKS từ khoá `bcks` của doi_chieu.json; ảnh ghi chú cắt từ ban_ve_ghi_chu.pdf (chưa có thì ban_ve.pdf)."""
    from openpyxl import load_workbook
    from openpyxl.drawing.image import Image as XLImage
    from openpyxl.styles import Alignment
    from openpyxl.drawing.spreadsheet_drawing import AnchorMarker, OneCellAnchor
    from openpyxl.drawing.xdr import XDRPositiveSize2D
    from openpyxl.utils.units import pixels_to_EMU

    b = dc.get("bcks")
    if not b:
        sys.exit("doi_chieu.json chưa có khoá 'bcks' (xem SKILL.md)")
    pdf = f.parent / "ban_ve_ghi_chu.pdf"
    pdf = pdf if pdf.exists() else f.parent / dc.get("ban_ve", "ban_ve.pdf")
    wb = load_workbook(mau)
    ws = wb.worksheets[0]
    td = b.get("tieu_de", {})
    ws["A8"] = (f"Tên công trình:  {td.get('ten_cong_trinh', '')}\nTên khách hàng:  {td.get('khach_hang', '')}\n"
                f"Địa điểm : {td.get('dia_diem', '')}")
    anh_ra = ra.parent / "anh_bcks"
    so_anh = 0
    hang_mau = _hang_bcks(ws)
    bo_qua = [k for k, v in b.get("muc", {}).items() if v and k not in hang_mau]   # mẫu không có mục này: báo để đưa vào Tư vấn
    for khoa, hang in hang_mau.items():
        chu, gc = b.get("muc", {}).get(khoa, ""), b.get("ghi_chu", {}).get(khoa, {})
        if not chu and not gc:                                    # không có yêu cầu: ẩn hẳn dòng (người dùng dặn 2026-11-09), không để dòng trống
            for h in hang:
                ws.row_dimensions[h].hidden = True
            continue
        ws.cell(hang[0], 6).value = _rich(chu, ws.cell(hang[0], 6).font) or None
        ws.cell(hang[0], 9).value = gc.get("chu") or None
        if gc.get("chu"):
            ws.cell(hang[0], 9).alignment = Alignment(horizontal="left", vertical="top", wrap_text=True)   # chữ trên, ảnh dưới
        # Excel không tự giãn ô gộp: ước số dòng chữ (TNR 12 ≈ 64 ký tự trong F:H, TNR 11 ≈ 85 trong I), 1 dòng ≈ 16 pt.
        tren_anh = _so_dong(gc.get("chu"), 85) * 15 + 6
        anh = []
        for i, a in enumerate(gc.get("anh", [])):
            anh_ra.mkdir(parents=True, exist_ok=True)
            nguon = f.parent / a["pdf"] if a.get("pdf") else pdf  # `pdf`: bản ghi chú riêng cho ảnh BCKS (chỉ khoanh + mũi tên)
            x = XLImage(str(_cat_anh(nguon, a, dc.get("zoom", 1), anh_ra / f"{khoa}_{i + 1}.png")))
            rong = a.get("rong", 620 if len(gc["anh"]) == 1 else 305)
            x.width, x.height = rong, round(x.height * rong / x.width)
            anh.append(x)
        vt, cao_anh = _xep_anh([(x.width, x.height) for x in anh], tren_anh)
        toi_da = 409 * len(hang)                                  # Excel giới hạn 409 pt mỗi hàng: thu nhỏ đều cho vừa
        if cao_anh > toi_da:
            s = (toi_da - tren_anh - 8) / (cao_anh - tren_anh)
            for x in anh:
                x.width, x.height = round(x.width * s), round(x.height * s)
            vt, cao_anh = _xep_anh([(x.width, x.height) for x in anh], tren_anh)
        cao = max(_so_dong(chu.replace("!", ""), 64) * 16 + 10, cao_anh if anh else tren_anh, 30)
        for h in hang:
            ws.row_dimensions[h].height = min(409, cao / len(hang))
        for x, (cx, y) in zip(anh, vt):                          # y: pt tính từ đỉnh ô; đổi sang hàng chứa điểm neo
            h, du = hang[0], y
            while h < hang[-1] and du >= ws.row_dimensions[h].height:
                du -= ws.row_dimensions[h].height
                h += 1
            m = AnchorMarker(col=8, colOff=pixels_to_EMU(4 + cx), row=h - 1, rowOff=pixels_to_EMU(round(du / 0.75)))
            x.anchor = OneCellAnchor(_from=m, ext=XDRPositiveSize2D(pixels_to_EMU(x.width), pixels_to_EMU(x.height)))
            ws.add_image(x)
            so_anh += 1
    ra.parent.mkdir(parents=True, exist_ok=True)
    wb.save(ra)
    return {"ok": True, "xlsx": str(ra), "mau": str(mau), "anh": so_anh, "pdf_anh": str(pdf), "muc_mau_khong_co": bo_qua}


def main(argv=None):
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser(prog="bang_doi_chieu", description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="lenh", required=True)
    sub.add_parser("danhmuc")
    c = sub.add_parser("chon")
    c.add_argument("--cong-nang", required=True)
    c.add_argument("--cao", help="chiều cao PCCC m: 18,4 hoặc khoảng ước lượng 15-21")
    c.add_argument("--co")
    for ten in ("khung", "dong", "tim"):
        x = sub.add_parser(ten)
        x.add_argument("ma")
        if ten != "khung":
            x.add_argument("khoa")
        else:
            x.add_argument("--tu", type=int, default=0)
            x.add_argument("--den", type=int, default=10**6)
    lv = sub.add_parser("lamviec")
    lv.add_argument("ma")
    lv.add_argument("-o", "--ra", required=True)
    lv.add_argument("--loai", choices=("khao_sat", "tham_dinh"))
    g = sub.add_parser("gop")
    g.add_argument("file")
    g.add_argument("phan", nargs="+")
    g.add_argument("--giu-so", action="store_true")
    j = sub.add_parser("job")
    j.add_argument("file")
    j.add_argument("ma")
    j.add_argument("--tu", type=int, default=0)
    j.add_argument("--den", type=int, default=10**6)
    k = sub.add_parser("kiem")
    k.add_argument("file")
    lu = sub.add_parser("luat")
    lu.add_argument("file")
    lu.add_argument("-o", "--ra")
    x = sub.add_parser("xlsx")
    x.add_argument("file")
    x.add_argument("-o", "--ra")
    bk = sub.add_parser("bcks")
    bk.add_argument("file")
    bk.add_argument("-o", "--ra")
    bk.add_argument("--mau", default=str(MAU_BCKS))
    m = sub.add_parser("md")
    m.add_argument("file")
    m.add_argument("--ma")
    m.add_argument("--chi-loi", action="store_true")
    m.add_argument("--cat", type=int, default=0)
    a = ap.parse_args(argv)

    if a.lenh == "danhmuc":
        for b in doc_json(DATA / "index.json"):
            print(f"{b['ma']:6} {b['so_dong']:4} dòng  {b['ten']}")
        return
    if a.lenh == "chon":
        print(json.dumps(chon(a.cong_nang, _cao(a.cao), _co(a.co)), ensure_ascii=False, indent=1))
        return
    if a.lenh in ("khung", "dong", "tim"):
        b = doc_bang(a.ma)
        for r in b["dong"]:
            if a.lenh == "khung":
                if a.tu <= r["idx"] <= a.den and not la_so_cot(r):
                    print(f"#{r['idx']:<4} {r.get('tt', ''):6} {_ngan(r['noi_dung'], 80):80} | {_ngan(r.get('khoan_dieu'), 40):40} | {_ngan(r.get('tra_o'), 40)}")
            elif (a.lenh == "dong" and (a.khoa == f"#{r['idx']}" or a.khoa == r.get("tt"))) or \
                    (a.lenh == "tim" and a.khoa.lower() in json.dumps(r, ensure_ascii=False).lower()):
                print(json.dumps(r, ensure_ascii=False, indent=1) if a.lenh == "dong" else
                      f"#{r['idx']:<4} {r.get('tt', ''):6} {_ngan(r['noi_dung'], 90)} | {_ngan(r.get('khoan_dieu'), 40)}")
        return
    if a.lenh == "lamviec":
        mas = [s.strip() for s in a.ma.split(",") if s.strip()]
        loai = a.loai or ("khao_sat" if mas == ["KS"] else "tham_dinh")
        print(json.dumps(lamviec(mas, Path(a.ra), loai), ensure_ascii=False))
        return
    f = Path(a.file)
    if a.lenh == "gop":
        print(json.dumps(gop(f, [Path(p) for p in a.phan], a.giu_so), ensure_ascii=False))
    elif a.lenh == "job":
        ten = a.ma + (f"_{a.tu}-{a.den}" if a.tu or a.den < 10**6 else "")
        print(json.dumps(job(f, a.ma, a.tu, a.den, f.parent / "jobs" / f"{ten}.md", f.parent / "phan" / f"{ten}.json"),
                         ensure_ascii=False))
    elif a.lenh == "kiem":
        kq = kiem(doc_json(f))
        print(json.dumps(kq, ensure_ascii=False, indent=1))
        if not kq["ok"]:
            sys.exit(1)
    elif a.lenh == "luat":
        if a.ra:
            Path(a.ra).write_text(luat(doc_json(f)), encoding="utf-8")
        print(json.dumps({"ok": True, "file": a.ra}) if a.ra else luat(doc_json(f)))
    elif a.lenh == "xlsx":
        print(json.dumps(xlsx(doc_json(f), Path(a.ra) if a.ra else f.with_suffix(".xlsx")), ensure_ascii=False))
    elif a.lenh == "bcks":
        print(json.dumps(bcks(doc_json(f), f, Path(a.ra) if a.ra else f.parent / "BCKS.xlsx", Path(a.mau)), ensure_ascii=False))
    else:
        print(md(doc_json(f), a.ma, a.chi_loi, a.cat))


if __name__ == "__main__":
    main()
