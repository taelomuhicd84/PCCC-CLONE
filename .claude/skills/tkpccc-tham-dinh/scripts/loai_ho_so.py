"""Nhận loại hồ sơ PCCC từ MỌI file PDF của hồ sơ: có tờ kiến trúc hay chỉ hệ thống, văn bản duyệt cũ nào được nhắc, tên loại hồ sơ đề xuất.

  python -X utf8 loai_ho_so.py <kien_truc.pdf> <he_thong.pdf> …

In JSON: khoá `loai_ho_so` chép vào doi_chieu.json (Claude điền `dien`, `thay_doi`), các khoá còn lại để Claude soát. Máy chỉ đề xuất:
trang ảnh, trang không thấy ký hiệu tờ phải xem bằng mắt. Quy tắc đặt tên: SKILL.md, mục "Bước 0".
"""
from __future__ import annotations

import json
import re
import sys
import unicodedata
from datetime import date
from pathlib import Path

import pymupdf

sys.path.insert(0, str(Path(__file__).resolve().parents[4] / "06_THAM_DINH_PDF"))
from pccc_checker.pdf.vn_encoding import fix_identity_fonts, fix_span  # noqa: E402

NHOM = {"kien_truc": ("KT", "KTKC", "KC", "AR"), "chung": ("TM", "TT"),
        "he_thong": ("BC", "BCC", "CC", "EX", "EXEM", "TB", "AT", "CĐ", "TG", "FA", "FP", "FF", "SP")}
_DAU = sorted(sum(NHOM.values(), ()), key=len, reverse=True)
KY_HIEU = re.compile(rf"({'|'.join(_DAU)})\s*[-.]?\s*(\d{{1,3}}[A-Z]?)|([A-ZĐ]{{2,5}})-(\d{{1,3}}[A-Z]?)")     # vế sau: đầu ký hiệu lạ, xếp nhóm "khac"
_SO = r"(\d{1,5})\s*/\s*((?:TD|TĐ|NT|PC|CV|GCN|CNTD|BB|CAT|CAH|CATP)"
VAN_BAN = (re.compile(_SO + r"[A-ZĐ0-9&\s/.-]{0,25}?)\s*,?\s*ngày\s*(\d{1,2})\s*(?:[/.-]|tháng)\s*(\d{1,2})\s*(?:[/.-]|năm)\s*(\d{4})", re.I),
           re.compile(_SO + r"[A-ZĐ0-9&/.-]{0,20})()()()", re.I))       # thử có ngày trước, rồi mới tới số không kèm ngày
LOAI = (("nghiem_thu", r"nghiệm\s*thu"), ("gop_y", r"góp\s*ý"), ("tham_dinh", r"thẩm\s*định"), ("tham_duyet", r"thẩm\s*duyệt|chứng\s*nhận|GCN"))
NHAC = re.compile(r"đã\s+(?:được\s+)?(?:thẩm\s*duyệt|thẩm\s*định|nghiệm\s*thu)|(?:chứng\s*nhận|GCN)\s+(?:TD\b|thẩm\s*duyệt)"
                  r"|thẩm\s*(?:duyệt|định)\s+(?:thiết\s*kế\s+)?(?:điều\s*chỉnh|cải\s*tạo)", re.I)
SUA_CHUA = re.compile(r"cải\s*tạo|hiện\s*hữu|hiện\s*trạng|mở\s*rộng|giữ\s*nguyên|không\s*thay\s*đổi", re.I)
IN_SAN = re.compile(r"điều\s*chỉnh\s*/\s*for\s*resubmission", re.I)      # ô in sẵn ở khung tên, có trên cả hồ sơ mới
_ND = "Nghị định 105/2025/NĐ-CP, sửa đổi, bổ sung bởi "
CAN_CU = {"THẨM ĐỊNH": f"Điều 9 {_ND}Nghị định 347/2026/NĐ-CP",
          "THẨM DUYỆT ĐIỀU CHỈNH": f"khoản 3 Điều 46 {_ND}khoản 1 Điều 29 Nghị định 347/2026/NĐ-CP",
          "THẨM ĐỊNH CẢI TẠO": f"khoản 3 Điều 9 {_ND}Nghị định 347/2026/NĐ-CP",
          "THẨM ĐỊNH ĐIỀU CHỈNH": f"khoản 3 Điều 9 {_ND}Nghị định 347/2026/NĐ-CP",
          "CẦN XÁC NHẬN": ""}


def doc_pdf(f: Path) -> list:
    """[{file, trang, dong: [(chữ, x, y)]}], x, y = góc dưới phải của dòng, theo tỉ lệ khổ giấy NHÌN THẤY."""
    ra = []
    with pymupdf.open(f) as doc:
        for p in doc:
            fix_identity_fonts(doc, p)
            dong = []
            for b in p.get_text("dict", flags=0)["blocks"]:
                for d in b.get("lines", []):
                    chu = "".join(fix_span(s["text"], s.get("font", "")) for s in d["spans"])
                    chu = " ".join(unicodedata.normalize("NFC", chu).split())
                    if chu:
                        r = pymupdf.Rect(d["bbox"]) * p.rotation_matrix
                        dong.append((chu, r.x1 / p.rect.width, r.y1 / p.rect.height))
            ra.append({"file": f.name, "trang": p.number + 1, "dong": dong})
    return ra


def _ky_hieu(dong: list) -> str | None:
    """Ký hiệu tờ = dòng đúng dạng "KT-01" sát góc dưới phải nhất (nhãn trục, bảng danh mục ở giữa trang không tính)."""
    ds = [(x + y, m) for chu, x, y in dong if x > 0.75 and y > 0.75 and (m := KY_HIEU.fullmatch(chu))]
    return "-".join(g for g in max(ds, key=lambda d: d[0])[1].groups() if g) if ds else None


def _van_ban(chu: str) -> list:
    """Văn bản duyệt, nghiệm thu cũ nêu trong một trang (dòng đã nối liền): loại theo từ khoá gần nhất đứng trước số."""
    co_ngay = list(VAN_BAN[0].finditer(chu))
    ra = []
    for m in co_ngay + [m for m in VAN_BAN[1].finditer(chu) if not any(k.start() <= m.start() < k.end() for k in co_ngay)]:
        truoc = chu[max(0, m.start() - 70):m.start()]
        vi_tri = [(k.end(), loai) for loai, mau in LOAI for k in re.finditer(mau, truoc, re.I)]
        so = m[1] + "/" + re.sub(r"\s*([-/])\s*", r"\1", m[2]).strip(" .-/").upper()
        loai = "nghiem_thu" if m[2].upper().startswith("NT") else max(vi_tri)[1] if vi_tri else None
        try:
            ngay = date(int(m[5]), int(m[4]), int(m[3])).isoformat() if m[3] else ""
        except ValueError:
            ngay = ""
        if loai:
            ra.append({"so": so, "ngay": ngay, "loai": loai, "trich": chu[max(0, m.start() - 70):m.end()].strip()})
    return ra


def dat_ten(cu: list, nhac: bool) -> tuple[str, str]:
    """(tên loại hồ sơ, vì sao). Tình trạng nghiệm thu của lần duyệt GẦN NHẤT quyết định."""
    duyet = [h for h in cu if h["loai"] in ("tham_duyet", "tham_dinh")]
    nt = max((h["ngay"] for h in cu if h["loai"] == "nghiem_thu" and h["ngay"]), default="")
    if not duyet and not nt:
        if nhac:
            return "CẦN XÁC NHẬN", "bản vẽ nhắc hồ sơ đã duyệt nhưng không đọc được số, ngày văn bản"
        return "THẨM ĐỊNH", "bản vẽ không nhắc hồ sơ đã thẩm duyệt, thẩm định hay nghiệm thu"
    if any(not h["ngay"] for h in duyet):
        return "CẦN XÁC NHẬN", "có văn bản duyệt không đọc được ngày: " + ", ".join(h["so"] for h in duyet if not h["ngay"])
    cuoi = max(duyet, key=lambda h: h["ngay"], default=None)
    if cuoi is None or nt >= cuoi["ngay"]:
        return "THẨM ĐỊNH CẢI TẠO", f"lần duyệt gần nhất đã nghiệm thu ngày {nt}"
    if nt:
        return "CẦN XÁC NHẬN", (f"đã nghiệm thu ngày {nt}, sau đó có {cuoi['so']} ngày {cuoi['ngay']} chưa thấy nghiệm thu: hồ sơ này sửa chính nội dung "
                                f"{cuoi['so']} thì là THẨM DUYỆT ĐIỀU CHỈNH; sửa khu vực khác đã nghiệm thu thì là THẨM ĐỊNH CẢI TẠO")
    ten = "THẨM DUYỆT ĐIỀU CHỈNH" if cuoi["loai"] == "tham_duyet" else "THẨM ĐỊNH ĐIỀU CHỈNH"
    return ten, f"{cuoi['so']} ngày {cuoi['ngay']} là lần duyệt gần nhất, bản vẽ không nhắc văn bản nghiệm thu"


def phan_tich(trang: list) -> dict:
    to, cu, nhac, sua_chua, trang_anh, khong_ky_hieu = {}, {}, [], [], [], []
    for t in trang:
        cho, chu = f"{t['file']} tr. {t['trang']}", " ".join(d[0] for d in t["dong"])
        if len(chu) < 30:
            trang_anh.append(cho)
            continue
        ky = _ky_hieu(t["dong"])
        if ky:
            to.setdefault(next((n for n, ds in NHOM.items() if ky.split("-")[0] in ds), "khac"), []).append(ky)
        else:
            khong_ky_hieu.append(cho)
        chu = IN_SAN.sub(" ", chu)
        for h in _van_ban(chu):
            cu.setdefault((h["loai"], h["so"], h["ngay"]), {**h, "cho": []})["cho"].append(cho)
        nhac += [f"{cho}: …{chu[max(0, m.start() - 50):m.end() + 70]}…" for m in list(NHAC.finditer(chu))[:1]]
        sua_chua += [f"{cho} “{chu[max(0, m.start() - 30):m.end() + 30].strip()}”" for m in list(SUA_CHUA.finditer(chu))[:1]]
    # cùng một số: bản nhắc không kèm ngày gộp vào bản có ngày
    co_ngay = {(loai, so) for loai, so, ngay in cu if ngay}
    cu = [{**h, "cho": sorted(set(h["cho"]))} for (loai, so, ngay), h in cu.items() if ngay or (loai, so) not in co_ngay]
    cu.sort(key=lambda h: h["ngay"])
    ten, vi_sao = dat_ten(cu, bool(nhac))
    phan = [n for n in ("kien_truc", "he_thong") if n in to]
    cb = []
    for khoa, noi in (("so", "ngày"), ("ngay", "số")):
        nhom: dict = {}
        for h in cu:
            if h["ngay"]:
                nhom.setdefault((h["loai"], h[khoa]), set()).add(h["ngay" if khoa == "so" else "so"])
        cb += [f"văn bản {k[1]} ghi {len(v)} {noi} khác nhau trên bản vẽ: {', '.join(sorted(v))}" for k, v in nhom.items() if len(v) > 1]
    if cu or nhac:
        cb.append("bản vẽ nhắc hồ sơ cũ: kiến nghị số 1 phải yêu cầu nộp văn bản duyệt cũ, bộ bản vẽ cũ đóng dấu, văn bản nghiệm thu (nếu có)")
        if phan == ["he_thong"]:
            cb.append("hồ sơ điều chỉnh, cải tạo mà chỉ có tờ hệ thống: hỏi phần kiến trúc có thay đổi không")
    elif phan == ["kien_truc", "he_thong"]:
        cb.append("có cả tờ kiến trúc và hệ thống mà không nhắc hồ sơ cũ: khả năng là thẩm duyệt điều chỉnh, đề nghị cung cấp Giấy chứng nhận thẩm duyệt nếu có")
    if sua_chua and not (cu or nhac):
        cb.append("có chữ cải tạo, hiện hữu, giữ nguyên…, xem công trình đã có văn bản duyệt chưa: " + "; ".join(sua_chua[:5]))
    if "khac" in to or not phan:
        cb.append("ký hiệu tờ lạ hoặc không đọc được: Claude xem khung tên rồi tự ghi `thanh_phan`")
    if trang_anh:
        cb.append(f"{len(trang_anh)} trang không có lớp chữ, phải xem ảnh")
    return {"loai_ho_so": {"ten": ten, "can_cu": CAN_CU[ten], "dien": "", "thanh_phan": phan,
                           "ho_so_cu": [{k: h[k] for k in ("loai", "so", "ngay")} for h in cu], "thay_doi": []},
            "vi_sao": vi_sao, "canh_bao": cb, "to": to, "ho_so_cu": cu, "cau_nhac": nhac[:12],
            "trang_anh": trang_anh, "trang_khong_ky_hieu": khong_ky_hieu}


def main() -> None:
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) < 2 or sys.argv[1] in ("-h", "--help"):
        raise SystemExit(__doc__)
    print(json.dumps(phan_tich([t for f in sys.argv[1:] for t in doc_pdf(Path(f))]), ensure_ascii=False, indent=1))


if __name__ == "__main__":
    main()
