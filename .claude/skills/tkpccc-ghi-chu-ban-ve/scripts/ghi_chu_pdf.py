"""Ghi comment + vẽ phương án lên PDF bản vẽ bằng annotation thật (sửa, xoá được trong Foxit/Acrobat).

  python -X utf8 ghi_chu_pdf.py ve   <ban_ve.pdf> <spec.json> [-o ra.pdf] [--anh <thư mục png>] [--loi]
  python -X utf8 ghi_chu_pdf.py luoi <ban_ve.pdf> --trang 3 [--zoom 1.6] [--buoc 100] [-o luoi.png]
  python -X utf8 ghi_chu_pdf.py tim  <ban_ve.pdf> "CT1" [--trang 3] [--zoom 1.6]

spec.json: danh sách mục ghi chú, hoặc đối tượng có khoá "ghi_chu" (vd doi_chieu.json) và "zoom" (tuỳ chọn).
Tọa độ là tọa độ NHÌN THẤY trên ảnh render (đã xoay theo /Rotate), đơn vị px của ảnh render ở `zoom`
(mặc định zoom 1 = point PDF). `--loi` (thẩm định): đọc khoá "kien_nghi" của doi_chieu.json, xuất trang tóm tắt + chỉ các trang có lỗi.
Cách dùng, các kiểu, màu: xem SKILL.md cùng thư mục cha.
"""
from __future__ import annotations

import argparse
import html
import json
import math
import os
import re
import sys
from pathlib import Path

import pymupdf

MAU = {"do": (0.85, 0.1, 0.1), "cam": (0.95, 0.5, 0.0), "xanh": (0.1, 0.3, 0.85),
       "tim": (0.5, 0.15, 0.7), "xanh_la": (0.05, 0.6, 0.2), "den": (0.0, 0.0, 0.0)}
KIEU = ("khung", "callout", "leader", "net", "tuong", "cua", "cung", "chu")
MUI_TEN = pymupdf.PDF_ANNOT_LE_OPEN_ARROW

_FONT = Path(os.environ.get("WINDIR", "C:/Windows")) / "Fonts"
if (_FONT / "arial.ttf").exists() and (_FONT / "arialbd.ttf").exists():
    ARCHIVE = pymupdf.Archive(str(_FONT))
    CSS = ("@font-face {font-family: vn; src: url(arial.ttf);} "
           "@font-face {font-family: vn; src: url(arialbd.ttf); font-weight: bold;} ")
else:   # shortcut: máy không có Arial thì dùng font sẵn của MuPDF, dấu tiếng Việt có thể lệch; cần thì đóng font vào skill
    ARCHIVE, CSS = None, ""
CSS += "* {font-family: vn, sans-serif;} p {margin: 0; line-height: 1.22;}"


class Loi(Exception):
    pass


def _so_khung(muc: dict) -> str | None:
    """Số khung hiện trên bản vẽ; danh sách = một ghi chú chung cho nhiều dòng bảng."""
    k = muc.get("khung")
    return None if k is None else ",".join(map(str, k)) if isinstance(k, list) else str(k)


def _diem(v, k: float) -> pymupdf.Point:
    if not (isinstance(v, (list, tuple)) and len(v) == 2):
        raise Loi(f"điểm phải là [x, y], nhận {v!r}")
    return pymupdf.Point(float(v[0]) * k, float(v[1]) * k)


def _hop(v, k: float) -> pymupdf.Rect:
    if not (isinstance(v, (list, tuple)) and len(v) == 4):
        raise Loi(f"hop phải là [x0, y0, x1, y1], nhận {v!r}")
    return pymupdf.Rect(*(float(x) * k for x in v)).normalize()


def _neo(page: pymupdf.Page, neo: dict) -> pymupdf.Rect:
    """Khung quanh chữ tìm thấy trên trang (tọa độ nhìn thấy, point)."""
    thay = page.search_for(str(neo["chu"]))
    thu = int(neo.get("thu", 1))
    if len(thay) < thu:
        raise Loi(f"không thấy chữ {neo['chu']!r} lần thứ {thu} trên trang {page.number + 1}")
    le = float(neo.get("le", 6))
    return (thay[thu - 1] * page.rotation_matrix) + (-le, -le, le, le)


def _co_chu(text: str, rect: pymupdf.Rect, co: float) -> tuple[float, pymupdf.Rect]:
    """Thu cỡ chữ tới khi ước lượng vừa khung; nhỏ nhất 5 pt thì kéo dài khung xuống."""
    def cao_can(s: float) -> float:
        rong = max(rect.width - 4, 10)
        dong = 0
        for doan in text.split("\n"):
            dong += max(1, math.ceil(pymupdf.get_text_length(doan, fontname="helv", fontsize=s) * 1.12 / rong))
        return dong * s * 1.25 + 4
    while co > 5 and cao_can(co) > rect.height:
        co -= 0.5
    if cao_can(co) > rect.height:
        rect = pymupdf.Rect(rect.x0, rect.y0, rect.x1, rect.y0 + cao_can(co))
    return co, rect


class But:
    """Vẽ trên một trang theo tọa độ nhìn thấy (point); tự đổi sang tọa độ trang gốc khi trang có /Rotate."""

    def __init__(self, page: pymupdf.Page):
        self.p = page
        self.m = page.derotation_matrix

    def _info(self, a, muc: dict, kieu: str):
        so = _so_khung(muc)
        tieu_de = "PCCC" + (f" [{so}]" if so is not None else "")
        nd = str(muc.get("noi_dung", ""))
        if muc.get("phuong_an"):
            nd = f"{muc['phuong_an']}: {nd}"
        if a.type[1] == "FreeText":         # content của FreeText chính là chữ hiện trên trang: giữ nguyên
            a.set_info(title=tieu_de, subject=kieu)
        else:
            a.set_info(title=tieu_de, subject=kieu, content=nd)

    def chu(self, rect, text, mau, co=7.5, vien=True, tro=None, quay=0, nen=(1, 1, 1)):
        """FreeText; `tro` = [đích, khuỷu, mép hộp] (nhìn thấy) để thành callout.
        `quay` = 90: chữ chạy dọc từ dưới lên (bản vẽ vẽ nghiêng 90° trong trang, hộp cao hẹp; chiều dài chữ = cao hộp)."""
        if quay:
            co, r2 = _co_chu(text, pymupdf.Rect(0, 0, rect.height, rect.width), co)
            rect = pymupdf.Rect(rect.x0, rect.y0, rect.x0 + r2.height, rect.y0 + rect.height)
        else:
            co, rect = _co_chu(text, rect, co)
        kw = {}
        if tro:
            kw = {"callout": [p * self.m for p in tro], "line_end": MUI_TEN}
        a = self.p.add_freetext_annot(rect * self.m, text, fontsize=co, text_color=mau, fill_color=nen,
                                      border_width=1 if vien else 0, rotate=(self.p.rotation + quay) % 360, **kw)
        return a

    def khung(self, rect, mau, net_dut=True, may=False, day=1.5):
        a = self.p.add_rect_annot(rect * self.m)
        a.set_colors(stroke=mau)
        a.set_border(width=day, dashes=[4, 3] if net_dut and not may else None, clouds=1 if may else -1)
        return a

    def net(self, diem, mau, day=1.5, net_dut=False, mui_ten=False):
        if len(diem) == 2:
            a = self.p.add_line_annot(diem[0] * self.m, diem[1] * self.m)
        else:
            a = self.p.add_polyline_annot([d * self.m for d in diem])
        if mui_ten:
            a.set_line_ends(pymupdf.PDF_ANNOT_LE_NONE, MUI_TEN)
        a.set_colors(stroke=mau)
        a.set_border(width=day, dashes=[5, 3] if net_dut else None)
        return a


def _nhan(but: But, muc: dict, goc: pymupdf.Point, mau, k: float) -> list:
    """Nhãn ngắn nhìn thấy trên bản vẽ (vd "PA1 tường REI 150", "FD EI 60")."""
    if not muc.get("nhan"):
        return []
    dx, dy = (float(v) * k for v in muc.get("nhan_lech", [4 / k, -14 / k]))
    t = str(muc["nhan"])
    r = pymupdf.Rect(goc.x + dx, goc.y + dy, goc.x + dx + 6 + 4.2 * len(t), goc.y + dy + 11)
    return [but.chu(r, t, mau, co=7, vien=False)]


def ve_muc(page: pymupdf.Page, muc: dict, k: float) -> list:
    kieu = muc.get("kieu")
    if kieu not in KIEU:
        raise Loi(f"kieu {kieu!r} không có; dùng một trong {', '.join(KIEU)}")
    mau = MAU.get(muc.get("mau", "do"))
    if mau is None:
        raise Loi(f"mau {muc.get('mau')!r} không có; dùng một trong {', '.join(MAU)}")
    but = But(page)
    rect = _neo(page, muc["neo"]) if muc.get("neo") else (_hop(muc["hop"], k) if "hop" in muc else None)
    nd = str(muc.get("noi_dung", ""))
    so = _so_khung(muc)
    tao = []
    if kieu == "khung":
        if rect is None:
            raise Loi("khung cần 'hop' hoặc 'neo'")
        tao.append(but.khung(rect, mau, muc.get("net_dut", True), muc.get("may", False)))
        if so is not None and not muc.get("phuong_an"):     # khung phương án: chỉ hiện nhãn PA, không hiện số
            t = so
            tao.append(but.chu(pymupdf.Rect(rect.x0, rect.y0 - 12, rect.x0 + 8 + 5 * len(t), rect.y0), t, mau, co=8))
        tao += _nhan(but, muc, rect.tl, mau, k)
    elif kieu in ("callout", "chu"):
        if rect is None:
            raise Loi(f"{kieu} cần 'hop' (khung chữ)")
        text = (f"[{so}] " if so is not None else "") + (f"{muc['phuong_an']}: " if muc.get("phuong_an") else "") + nd
        tro = None
        if kieu == "callout":
            if "den" not in muc:
                raise Loi("callout cần 'den' (điểm được chỉ tới)")
            dich = _diem(muc["den"], k)
            canh = pymupdf.Point(rect.x1 if dich.x > rect.x1 else rect.x0 if dich.x < rect.x0 else (rect.x0 + rect.x1) / 2,
                                 (rect.y0 + rect.y1) / 2)
            khuyu = _diem(muc["khuyu"], k) if "khuyu" in muc else pymupdf.Point((canh.x + dich.x) / 2, canh.y)
            tro = [dich, khuyu, canh]
        tao.append(but.chu(rect, text, mau, co=float(muc.get("co", 7.5)), vien=muc.get("vien", True), tro=tro, quay=int(muc.get("quay", 0))))
    elif kieu == "leader":
        if "tu" not in muc or "den" not in muc:
            raise Loi("leader cần 'tu' (đuôi, chỗ ghi chữ) và 'den' (mũi tên)")
        tu, den = _diem(muc["tu"], k), _diem(muc["den"], k)
        tao.append(but.net([tu, den], mau, day=1.2, mui_ten=True))
        muc = {**muc, "nhan": muc.get("nhan") or (f"[{so}]" if so is not None else None)}
        tao += _nhan(but, muc, tu, mau, k)
    elif kieu in ("net", "tuong"):
        if len(muc.get("diem", [])) < 2:
            raise Loi(f"{kieu} cần 'diem' có ít nhất 2 điểm")
        diem = [_diem(d, k) for d in muc["diem"]]
        if kieu == "tuong":
            tao.append(but.net(diem, mau, day=float(muc.get("day", 3.5))))
        else:
            tao.append(but.net(diem, mau, day=float(muc.get("day", 1.5)), net_dut=muc.get("net_dut", False),
                               mui_ten=muc.get("mui_ten", False)))
        tao += _nhan(but, muc, diem[0], mau, k)
    elif kieu == "cung":
        # cung vế thang (người dùng train 2026-11-02): tâm = đầu mép bậc sát giếng thang, bán kính = bề rộng vế;
        # vùng 1/4 tròn này là chiếu nghỉ phải trống, cánh cửa không được quét vào
        if "tam" not in muc or "den" not in muc:
            raise Loi("cung cần 'tam' (đầu mép bậc sát giếng thang) và 'den' (đầu mép bậc phía tường)")
        tam, den = _diem(muc["tam"], k), _diem(muc["den"], k)
        v = den - tam
        r, g0 = math.hypot(v.x, v.y), math.atan2(v.y, v.x)
        goc = math.radians(float(muc.get("goc", 90))) * (1 if muc.get("chieu", 1) >= 0 else -1)
        cung = [tam + (r * math.cos(g0 + goc * i / 12), r * math.sin(g0 + goc * i / 12)) for i in range(13)]
        a = but.p.add_polygon_annot([p * but.m for p in [tam] + cung])
        a.set_colors(stroke=mau, fill=mau)
        a.set_border(width=0.8)
        a.set_opacity(0.3)
        tao.append(a)
        tao.append(but.net([tam, den], mau, day=0.8, net_dut=True))     # bán kính = bề rộng vế
        tao += _nhan(but, muc, cung[6], mau, k)
    elif kieu == "cua":
        if "tam" not in muc or "den" not in muc:
            raise Loi("cua cần 'tam' (bản lề) và 'den' (mép cánh khi đóng)")
        tam, den = _diem(muc["tam"], k), _diem(muc["den"], k)
        v = den - tam
        r, g0 = math.hypot(v.x, v.y), math.atan2(v.y, v.x)
        chieu = 1 if muc.get("chieu", 1) >= 0 else -1
        cung = [tam + (r * math.cos(g0 + chieu * i * math.pi / 24), r * math.sin(g0 + chieu * i * math.pi / 24))
                for i in range(13)]
        tao.append(but.net([tam, cung[-1]], mau, day=1.5))          # cánh mở 90°
        tao.append(but.net(cung, mau, day=0.8))       # cung quét (nét liền, người dùng dặn 2026-11-09: cửa vẽ cho đẹp)
        if muc.get("nhan") is not False:      # "nhan": false = không hiện nhãn (ô nhãn nền trắng che nét khi vẽ chật)
            muc = {**muc, "nhan": muc.get("nhan") or muc.get("loai")}
            tao += _nhan(but, muc, cung[6], mau, k)
    for a in tao:
        but._info(a, muc, kieu)
        a.update()
    return tao


def _cao(noi_dung: str, rong: float) -> float:
    """Chiều cao chữ đúng như insert_htmlbox sẽ vẽ (Story.place đo cao hơn ≈ 18 %)."""
    p = pymupdf.open().new_page(width=rong + 10, height=10000)
    return 10000 - p.insert_htmlbox(pymupdf.Rect(0, 0, rong, 10000), noi_dung, css=CSS, archive=ARCHIVE)[0]


def _keo_dai(page: pymupdf.Page, h: float) -> pymupdf.Page:
    """Kéo dài trang thêm h point ở mép dưới NHÌN THẤY rồi bỏ /Rotate; tọa độ nhìn thấy của nội dung và annotation cũ giữ nguyên
    (đã thử trang xoay 0/90/180/270, có và không có CropBox)."""
    doc, mb, cb = page.parent, page.mediabox, page.cropbox
    x0, y0, x1, y1 = cb.x0, mb.y1 - cb.y1, cb.x1, mb.y1 - cb.y0       # CropBox theo tọa độ PDF (trục y hướng lên)
    x0, y0, x1, y1 = {0: (x0, y0 - h, x1, y1), 90: (x0, y0, x1 + h, y1),
                      180: (x0, y0, x1, y1 + h), 270: (x0 - h, y0, x1, y1)}[page.rotation]
    doc.xref_set_key(page.xref, "MediaBox", f"[{x0:g} {y0:g} {x1:g} {y1:g}]")
    doc.xref_set_key(page.xref, "CropBox", "null")
    page = doc.reload_page(page)
    page.remove_rotation()                          # từ đây vẽ thẳng theo tọa độ nhìn thấy
    page = doc.reload_page(page)
    doc.xref_set_key(page.xref, "CropBox", doc.xref_get_key(page.xref, "MediaBox")[1])   # chặn CropBox kế thừa từ /Pages
    return doc.reload_page(page)


def _sua_unicode(doc: pymupdf.Document, trang) -> None:
    """MuPDF dựng ToUnicode bằng cmap ngược: Arial dùng chung glyph cho '-' / gạch mềm, ' ' / nbsp, ';' / dấu hỏi Hy Lạp nên chữ trang tóm tắt trích ra
    U+00AD, U+00A0, U+037E (tìm "KT-02" không thấy, dán sang Word mất gạch). Font nào không có glyph nào trỏ về '-' (' ') thì đổi lại;
    chỉ sửa vế đích của dòng bfchar "<gid> <mã>"."""
    xong = set()
    for t in trang:
        for f in doc[t - 1].get_fonts():
            k = doc.xref_get_key(f[0], "ToUnicode")
            if k[0] != "xref" or k[1] in xong:
                continue
            xong.add(k[1])
            x, s = int(k[1].split()[0]), doc.xref_stream(int(k[1].split()[0]))
            s2 = s
            for sai, dung in ((b"00ad", b"002d"), (b"00a0", b"0020"), (b"037e", b"003b")):
                if not re.search(rb"(?mi)^<[0-9a-f]+> <" + dung + rb">$", s2):
                    s2 = re.sub(rb"(?mi)^(<[0-9a-f]+> )<" + sai + rb">$", rb"\1<" + dung + rb">", s2)
            if s2 != s:
                doc.update_stream(x, s2)


def doc_spec(path: Path) -> tuple[list, float]:
    data = json.loads(path.read_text(encoding="utf-8"))
    return (data, 1.0) if isinstance(data, list) else (data.get("ghi_chu", []), float(data.get("zoom", 1.0)))


def _ghi(doc: pymupdf.Document, ra: Path) -> None:
    ra.parent.mkdir(parents=True, exist_ok=True)
    try:
        doc.save(ra, garbage=3, deflate=True)
    except Exception as e:              # hay gặp: file đích đang mở trong trình xem PDF
        raise SystemExit(f"không ghi được {ra}: {e}. File đang mở thì đóng lại hoặc dùng -o tên khác")


def _anh(pdf: Path, trang, zoom: float, thu_muc: Path, dau: str) -> None:
    thu_muc.mkdir(parents=True, exist_ok=True)
    doc = pymupdf.open(pdf)
    for t in trang:
        doc[t - 1].get_pixmap(matrix=pymupdf.Matrix(zoom, zoom), annots=True).save(thu_muc / f"{dau}_{t}.png")


def ve(pdf_vao: Path, muc_list: list, pdf_ra: Path, zoom: float = 1.0, anh: Path | None = None) -> dict:
    doc = pymupdf.open(pdf_vao)
    loi, dem, trang = [], 0, set()
    for i, muc in enumerate(muc_list):
        try:
            if not isinstance(muc, dict):
                raise Loi("mỗi mục phải là đối tượng JSON")
            t = int(muc.get("trang", 0))
            if not 1 <= t <= doc.page_count:
                raise Loi(f"trang {t} ngoài 1..{doc.page_count}")
            dem += len(ve_muc(doc[t - 1], muc, 1 / float(muc.get("zoom", zoom))))
            trang.add(t)
        except (Loi, KeyError, TypeError, ValueError) as e:
            loi.append(f"ghi_chu[{i}]: {e}")
    if loi:
        raise SystemExit("\n".join(loi))
    _ghi(doc, pdf_ra)
    if anh:
        _anh(pdf_ra, sorted(trang), zoom, anh, "trang")
    return {"ok": True, "pdf": str(pdf_ra), "annotation": dem, "trang": sorted(trang)}


# ---- `ve --loi`: kết quả thẩm định theo mẫu CHI LOI (người dùng giao 2026-12-25): trang tóm tắt + CHỈ các trang có lỗi ----
CO_CHU = ((0.0105, 0), (0.009, 0.1), (0.0078, 0.25))      # cỡ chữ theo bề rộng trang, giá phạt khi phải thu nhỏ
RONG_O = (0.24, 0.17, 0.32)                               # bề rộng ô theo bề rộng trang


def danh_so(kien_nghi: list) -> list:
    """[(mã, mục)]: KN đánh 1, 2, 3…; KC1, TB1, NP1… theo thứ tự danh sách (xuat_word.mjs đánh cùng cách)."""
    dem, ra = {}, []
    for m in kien_nghi:
        dem[m["loai"]] = dem.get(m["loai"], 0) + 1
        ra.append((("" if m["loai"] == "KN" else m["loai"]) + str(dem[m["loai"]]), m))
    return ra


def _p(chu: str, co: float, mau: str = "#d91a1a", dam: bool = True, them: str = "") -> str:
    noi = re.sub(r"[A-ZĐ]+(?:-[A-ZĐ]+)*[-. ]\d+", r'<span style="white-space:nowrap">\g<0></span>', html.escape(chu))   # ngắt đôi ký hiệu tờ thì _o_ky_hieu không thấy
    return f'<p style="font-size:{co:.2f}pt;color:{mau};font-weight:{"bold" if dam else "normal"};{them}">{noi}</p>'


def _cho_khoanh(page: pymupdf.Page, muc: dict, k: float) -> pymupdf.Rect | None:
    """Chỗ khoanh lấy từ một mục ghi_chu: khung là chính nó; callout, leader là quanh đầu mũi tên; hình phương án thì không."""
    if muc.get("phuong_an"):
        return None
    if muc.get("kieu") == "khung":
        return _neo(page, muc["neo"]) if muc.get("neo") else _hop(muc["hop"], k)
    if muc.get("kieu") in ("callout", "leader"):
        d, r = _diem(muc["den"], k), page.rect.width * 0.008
        return pymupdf.Rect(d.x - r, d.y - r, d.x + r, d.y + r)
    return None


class ChoTrong:
    """Tìm chỗ đặt ô chữ trên một trang (tọa độ nhìn thấy): không đè chữ, ảnh dán, khung tên, mây, ô khác; ít đè nét vẽ; gần đối tượng.
    Dò trên lưới rộng 300 ô bằng bảng tổng cộng dồn."""

    def __init__(self, page: pymupdf.Page, cam: list):
        self.z = 300 / page.rect.width
        pix = page.get_pixmap(matrix=pymupdf.Matrix(4 * self.z, 4 * self.z), colorspace=pymupdf.csGRAY, alpha=False)
        self.w, self.h, anh, st = pix.width // 4, pix.height // 4, pix.samples, pix.stride
        # mỗi ô lấy điểm đậm nhất trong 4 × 4 điểm ảnh: nét mảnh, chữ vẽ bằng nét không bị nhạt mất như khi thu nhỏ ảnh
        dam = [[min(o) for o in zip(*(anh[y * st + j:y * st + 4 * self.w:4] for y in range(4 * i, 4 * i + 4) for j in range(4)))]
               for i in range(self.h)]
        chu = [bytearray(self.w) for _ in range(self.h)]
        for a in page.get_image_info():                   # bảng tính, chi tiết dán dạng ảnh: nét trong ảnh coi như chữ
            r = pymupdf.Rect(a["bbox"]) * page.rotation_matrix * self.z
            for y in range(max(0, int(r.y0)), min(self.h, int(r.y1) + 1)):
                for x in range(max(0, int(r.x0)), min(self.w, int(r.x1) + 1)):
                    chu[y][x] = dam[y][x] < 200
        for w in page.get_text("words"):
            r = pymupdf.Rect(w[:4]) * page.rotation_matrix * self.z
            for y in range(max(0, int(r.y0)), min(self.h, int(r.y1) + 1)):
                for x in range(max(0, int(r.x0)), min(self.w, int(r.x1) + 1)):
                    chu[y][x] = 1
        self.chu = self._tong(lambda x, y: chu[y][x])
        self.net = self._tong(lambda x, y: dam[y][x] < 200)
        self.cam, self.mui_ten = [], []
        for r in cam:
            self.them(r)

    def _tong(self, gia) -> list:
        s = [[0] * (self.w + 1)]
        for y in range(self.h):
            a, dong, tren = 0, [0], s[-1]
            for x in range(self.w):
                a += gia(x, y)
                dong.append(tren[x + 1] + a)
            s.append(dong)
        return s

    def them(self, r: pymupdf.Rect) -> None:
        self.cam.append((r.x0 * self.z - 1, r.y0 * self.z - 1, r.x1 * self.z + 1, r.y1 * self.z + 1))

    def tim(self, rong: float, cao: float, moc: pymupdf.Point, tot: float = math.inf) -> tuple[float, pymupdf.Rect] | None:
        """(giá, ô) rẻ hơn `tot`; giá = khoảng cách tới `moc` (theo bề rộng trang) + phần đè nét + đè mũi tên; None nếu không có chỗ."""
        z, w, h, mx, my = self.z, math.ceil(rong * self.z), math.ceil(cao * self.z), moc.x * self.z, moc.y * self.z
        q = lambda s, x, y: s[y + h][x + w] - s[y][x + w] - s[y + h][x] + s[y][x]  # noqa: E731
        ra = None
        for y in range(2, self.h - h - 1, 2):
            dy = max(my - y - h, y - my, 0)
            for x in range(2, self.w - w - 1, 2):
                gia = math.hypot(max(mx - x - w, x - mx, 0), dy) / self.w
                if gia >= tot or q(self.chu, x, y):
                    continue
                net = q(self.net, x, y) / (w * h)
                gia += 3 * net
                if net > 0.35 or gia >= tot or any(x < c[2] and x + w > c[0] and y < c[3] and y + h > c[1] for c in self.cam):
                    continue
                gia += 0.02 * sum(x <= a <= x + w and y <= b <= y + h for a, b in self.mui_ten)
                if gia < tot:
                    tot, ra = gia, (gia, pymupdf.Rect(x / z, y / z, x / z + rong, y / z + cao))
        return ra


def _kep(p: pymupdf.Point, r: pymupdf.Rect) -> pymupdf.Point:
    """Điểm của hình chữ nhật gần p nhất."""
    return pymupdf.Point(min(max(p.x, r.x0), r.x1), min(max(p.y, r.y0), r.y1))


def _o_ky_hieu(page: pymupdf.Page, trang_cua: dict, vung: pymupdf.Rect | None = None) -> list:
    """[(ô, trang gốc)] của từng ký hiệu tờ ("CC-05") in trên trang, theo `trang_cua` {ký hiệu: trang gốc}. Đo từng chữ nên ô không dính dấu câu."""
    mau, ra = re.compile(r"(?<!\w)(?:" + "|".join(map(re.escape, sorted(trang_cua, key=len, reverse=True))) + r")(?!\w|[-.]\d)"), []
    for b in page.get_text("rawdict", clip=vung)["blocks"] if trang_cua else []:
        for d in b.get("lines", []):
            chu = [c for s in d["spans"] for c in s["chars"]]
            for m in mau.finditer("".join(c["c"] for c in chu).translate({0xAD: "-", 0xA0: " "})):     # xem _sua_unicode
                o = pymupdf.Rect(chu[m.start()]["bbox"])
                for c in chu[m.start() + 1:m.end()]:
                    o |= c["bbox"]
                ra.append((o, trang_cua[m.group()]))
    return ra


def _tom_tat(dc: dict, ds: list, ten: str, n: int, so_trang: int) -> tuple[pymupdf.Document, list]:
    """Trang A4 ngang "TÓM TẮT LỖI TRÊN BẢN VẼ"; trả (tài liệu, [(trang tóm tắt, các ô của dòng, mã)])."""
    cot = (("TT", 40), ("Trang gốc", 62), ("Ký hiệu", 78), ("Hệ thống", 122), ("Nội dung cần sửa", 480))
    doc, o_dong, y, page = pymupdf.open(), [], 0.0, None
    lhs = dc.get("loai_ho_so") or {}
    dau = [_p("TÓM TẮT LỖI TRÊN BẢN VẼ", 15, "#000"),
           _p(f"{ten} — {so_trang} trang có lỗi / {n} trang; {len(ds)} mục. Căn cứ và hướng dẫn chi tiết: xem file Word kèm theo.", 9, "#666", False)]
    if lhs.get("ten"):
        dau.append(_p(f"Loại hồ sơ: {lhs['ten']}. {lhs.get('dien', '')}", 9.5, "#000"))

    def dong(o: list, nen=None) -> list:
        nonlocal y
        cao = max(_cao(h, w - 8) for h, (_, w) in zip(o, cot)) + 7
        x, ra = 30.0, []
        for h, (_, w) in zip(o, cot):
            r = pymupdf.Rect(x, y, x + w, y + cao)
            ra.append(r)
            page.draw_rect(r, color=(0, 0, 0), fill=nen, width=0.6)
            page.insert_htmlbox(r + (4, 3, -4, 0), h, css=CSS, archive=ARCHIVE)
            x += w
        y += cao
        return ra

    def trang_moi():
        nonlocal page, y
        page = doc.new_page(width=842, height=595)
        y = 30.0
        for h in (dau if doc.page_count == 1 else []):
            cao = _cao(h, 782) + 4
            page.insert_htmlbox(pymupdf.Rect(30, y, 812, y + cao), h, css=CSS, archive=ARCHIVE)
            y += cao
        dong([_p(t, 9.5, "#000") for t, _ in cot], (0.9, 0.9, 0.9))

    trang_moi()
    for ma, m in sorted(ds, key=lambda x: min(x[1]["trang"])):
        o = [_p(t, 9.5, "#000", False) for t in (ma, ", ".join(map(str, m["trang"])), ", ".join(m["to"]), m["he_thong"], m["sua"])]
        if m.get("mau"):
            o[4] += _p(f"Mẫu: “{m['mau']}”", 9.5, "#000", False, "font-style:italic;")
        if y + max(_cao(h, w - 8) for h, (_, w) in zip(o, cot)) + 7 > 565:
            trang_moi()
        o_dong.append((page.number, dong(o), ma))
    if doc.page_count:
        doc.subset_fonts()          # mỗi ô chữ nhúng lại cả Arial: không cắt thì file phình hàng chục MB
    return doc, o_dong


def ve_loi(pdf_vao: Path, dc: dict, pdf_ra: Path, anh: Path | None = None) -> dict:
    """PDF giao khi thẩm định: trang tóm tắt, rồi CHỈ các trang có lỗi (mục KN, KC của `kien_nghi`): mây đỏ ở chỗ khoanh lấy từ `ghi_chu`
    cùng số khung, ô "số. hướng dẫn sửa", mũi tên, nhãn trang gốc. `khung_ten` [x0,y0,x1,y1] px ở zoom: vùng khung tên (mặc định 14 % bên phải)."""
    doc = pymupdf.open(pdf_vao)
    n, k, loi = doc.page_count, 1 / float(dc.get("zoom", 1.0)), []
    ds = [(ma, m) for ma, m in danh_so(dc.get("kien_nghi") or []) if m["loai"] in ("KN", "KC")]
    cho: dict = {}                                        # (số khung, trang) → mục ghi_chu
    for g in dc.get("ghi_chu", []):
        so = g.get("khung")
        for s in so if isinstance(so, list) else [so]:
            cho.setdefault((str(s), g.get("trang")), []).append(g)
    theo_trang: dict = {}                                 # trang → [(mã, mục, chỗ khoanh)]
    for ma, m in ds:
        try:
            if not m.get("trang") or not all(1 <= int(t) <= n for t in m["trang"]):
                raise Loi(f"trang {m.get('trang')} ngoài 1..{n}")
            co = False
            for t in m["trang"]:
                o = [r for s in m.get("khung") or [] for g in cho.get((str(s), t), [])
                     if (r := _cho_khoanh(doc[t - 1], g, 1 / float(g["zoom"]) if "zoom" in g else k)) is not None]
                if o:
                    theo_trang.setdefault(t, []).append((ma, m, o))
                    co = True
            if not co:
                theo_trang.setdefault(m["trang"][0], []).append((ma, m, []))
        except (Loi, KeyError, TypeError, ValueError) as e:
            loi.append(f"kien_nghi {ma}: {e}")
    if loi:
        raise SystemExit("\n".join(loi))
    if not ds:
        raise SystemExit("kien_nghi không có mục KN, KC nào: không có trang lỗi để xuất")
    ten = str(dc.get("ban_ve_goc") or Path(pdf_vao).name)
    to = {t: m["to"][m["trang"].index(t)] if len(m["to"]) == len(m["trang"]) else m["to"][0]
          for t, muc in theo_trang.items() for _, m, _ in muc[:1]}
    o_chu, noi_dai = [], []                               # (trang, ô, html, chữ, nền, mã)
    ve_trang: dict = {}                                   # trang → (mây, mũi tên)
    for t in sorted(theo_trang):
        page = doc[t - 1]
        w, h = page.rect.width, page.rect.height
        kt = _hop(dc["khung_ten"], k) if dc.get("khung_ten") else pymupdf.Rect(w * 0.86, 0, w, h)
        le = w * 0.009                                    # viền mây phồng ra ngoài khung vài point
        ct = ChoTrong(page, [kt] + [r + (-le, -le, le, le) for _, _, o in theo_trang[t] for r in o])
        may, mt, du, them = [], [], [], 0.0
        nhan = f"Trang gốc {t}/{n} – {to[t]} – {ten}"
        co = w * 0.0085
        rong = min(len(nhan) * co * 0.62 + 14, w * 0.5)
        cao = _cao(_p(nhan, co), rong - 14) + 10
        x = ct.tim(rong, cao, pymupdf.Point(0, h))
        o = x[1] if x else pymupdf.Rect(4, h - cao - 4, 4 + rong, h - 4)
        ct.them(o)
        o_chu.append((t, o, _p(nhan, co, "#000"), nhan, (1, 0.98, 0.8), None))
        for ma, m, khoanh in theo_trang[t]:
            chu = f"{ma}. {m['sua']}" + ("" if khoanh else " (chưa xác định vị trí — xem toàn trang)")
            tam = [pymupdf.Point((r.x0 + r.x1) / 2, (r.y0 + r.y1) / 2) for r in khoanh]
            moc = tam[0] if tam else pymupdf.Point(w * 0.43, h * 0.5)
            tot = None
            for ty, phat in CO_CHU:
                for tr in RONG_O:
                    cao = _cao(_p(chu, w * ty), w * tr - 14) + 10
                    x = ct.tim(w * tr, cao, moc, tot[0] - phat if tot else math.inf)
                    if x:
                        tot = (x[0] + phat, x[1], w * ty)
            if tot:
                r, co = tot[1], tot[2]
                ct.them(r)
            else:                                         # trang kín: xếp vào dải trắng nới dưới bản vẽ, 3 ô một hàng
                co, i = w * CO_CHU[0][0], len(du)
                cao = _cao(_p(chu, co), w * 0.31 - 14) + 10
                if i % 3 == 0:
                    y0, them = h + them + 6, them + 6
                r = pymupdf.Rect(w * (0.01 + 0.33 * (i % 3)), y0, w * (0.32 + 0.33 * (i % 3)), y0 + cao)
                them = max(them, r.y1 - h)
                du.append(r)
            o_chu.append((t, r, _p(chu, co), chu, (1, 1, 1), ma))
            may += [(ma, x, m) for x in khoanh]
            for x in khoanh:
                a = _kep(pymupdf.Point((x.x0 + x.x1) / 2, (x.y0 + x.y1) / 2), r)
                b = _kep(a, x)
                mt.append((ma, a, b))
                ct.mui_ten += [((a.x + (b.x - a.x) * i / 20) * ct.z, (a.y + (b.y - a.y) * i / 20) * ct.z) for i in range(21)]
        if du:
            them += 8
            noi_dai.append(t)
        ve_trang[t] = (may, mt, them)
    # hình chữ của mọi ô nằm chung một tài liệu tạm: font chỉ nhúng và cắt gọn một lần
    chu_tam = pymupdf.open()
    for _, r, noi, _, nen, ma in o_chu:
        p = chu_tam.new_page(width=r.width, height=r.height)
        p.draw_rect(p.rect + (0.75, 0.75, -0.75, -0.75), color=(0.85, 0.1, 0.1) if ma else (0.5, 0.45, 0.2), fill=nen, width=1.5 if ma else 0.6)
        p.insert_htmlbox(p.rect + (7, 5, -7, 0), noi, css=CSS, archive=ARCHIVE)
    chu_tam.subset_fonts()
    for t, (may, mt, them) in ve_trang.items():
        page = doc[t - 1]
        if them or page.rotation:
            page = _keo_dai(page, them)                   # bỏ /Rotate: từ đây tọa độ trang = tọa độ nhìn thấy
        but = But(page)
        for ma, r, m in may:
            a = but.khung(r, MAU["do"], may=True, day=1.6)
            a.set_info(title=f"PCCC [{ma}]", subject="khung", content=f"{m['noi_dung']} Căn cứ: {m.get('can_cu') or '-'}.")
            a.update()
        for ma, a0, b0 in mt:
            if abs(b0 - a0) > 1:
                a = but.net([a0, b0], MAU["do"], day=1.4, mui_ten=True)
                a.set_info(title=f"PCCC [{ma}]", subject="leader")
                a.update()
        for i, (tr, r, _, chu, nen, ma) in enumerate(o_chu):
            if tr != t:
                continue
            a = page.add_freetext_annot(r, chu, fontsize=10, text_color=MAU["do"] if ma else (0, 0, 0), fill_color=nen, border_width=1)
            a.set_info(title=f"PCCC [{ma}]" if ma else "PCCC", subject="chu")
            a.update()
            # FreeText của PDF chỉ có font Latin: gắn hình chữ Arial (đủ dấu tiếng Việt) làm hình hiển thị, annotation vẫn sửa, xoá được
            tam = doc.new_page(width=r.width, height=r.height)
            tam.show_pdf_page(tam.rect, chu_tam, i)
            doc.xref_set_key(a.xref, "AP", f"<</N {tam.get_xobjects()[0][0]} 0 R>>")
            doc.delete_page(tam.number)
            page = doc[t - 1]
    trang = sorted(theo_trang)
    doc.select([t - 1 for t in trang])
    tt, o_dong = _tom_tat(dc, ds, ten, n, len(trang))
    doc.insert_pdf(tt, start_at=0)
    dau_tien = {ma: next(t for t in trang if any(x[0] == ma for x in theo_trang[t])) for ma, _ in ds}
    def cap(m: dict) -> dict:
        """{ký hiệu tờ: trang gốc} của một mục, chỉ tờ có trong file giao. Ký hiệu toàn số thì bỏ: trùng với số lượng trong câu."""
        doi, ra = m["to"] * len(m["trang"]) if len(m["to"]) == 1 else m["to"], {}
        for a, t in zip(doi, m["trang"]) if len(doi) == len(m["trang"]) else []:
            if a.strip() and not a.strip().isdigit() and t in theo_trang:
                ra.setdefault(a.strip(), t)
        return ra

    chung: dict = {}
    for _, m in reversed(ds):
        chung.update(cap(m))
    trang_cua = {ma: {**chung, **cap(m)} for ma, m in ds}  # hai tờ trùng ký hiệu: ưu tiên tờ của chính mục đó

    def noi(so: int, o: pymupdf.Rect, t: int, diem=(0, 0)) -> None:
        doc[so].insert_link({"kind": pymupdf.LINK_GOTO, "from": o, "page": tt.page_count + trang.index(t), "to": pymupdf.Point(diem)})

    for so, o, ma in o_dong:                              # bấm dòng tóm tắt sang trang có lỗi đầu tiên; bấm số trang, ký hiệu tờ thì sang đúng tờ đó
        for x in (o[0], o[3] | o[4]):                     # chừa cột Trang gốc, Ký hiệu: tờ không có trong file thì đừng nhảy nhầm sang tờ khác
            noi(so, x, dau_tien[ma])
        for x, t in _o_ky_hieu(doc[so], {str(t): t for t in trang}, o[1]) + _o_ky_hieu(doc[so], trang_cua[ma], o[2] | o[4]):
            noi(so, x, t)
    for i, (t, r, _, _, _, ma) in enumerate(o_chu):       # bấm "CC-05" trong ô ghi chú sang tờ đó; chèn sau cùng để liên kết nằm trên FreeText
        khoanh = next((o for x, _, o in theo_trang[t] if x == ma and o), None)
        for o, t2 in _o_ky_hieu(chu_tam[i], trang_cua[ma]) if ma else []:
            tai_cho = khoanh and t2 == t                  # đang ở chính tờ đó: cuộn tới chỗ khoanh
            noi(tt.page_count + trang.index(t), o + (r.x0, r.y0, r.x0, r.y0), t2,
                (max(0, khoanh[0].x0 - 35), max(0, khoanh[0].y0 - 35)) if tai_cho else (0, 0))
    _sua_unicode(doc, range(1, tt.page_count + 1))
    _ghi(doc, pdf_ra)
    if anh:
        _anh(pdf_ra, range(1, doc.page_count + 1), 1.0, anh, "loi")
    return {"ok": True, "pdf": str(pdf_ra), "muc": len(ds), "trang_tom_tat": tt.page_count, "trang_loi": trang, "noi_dai": noi_dai}


def luoi(pdf: Path, trang: int, zoom: float, buoc: int, ra: Path, vung: list | None = None, phong: float = 1.0) -> dict:
    """Ảnh trang kèm lưới tọa độ px (ở zoom) để đọc vị trí đặt ghi chú. `vung` [x0,y0,x1,y1] (px ở zoom): chỉ cắt vùng đó,
    phóng `phong` lần cho rõ; nhãn lưới vẫn là tọa độ ở zoom nên dùng thẳng cho ghi chú."""
    page = pymupdf.open(pdf)[trang - 1]
    pix = page.get_pixmap(matrix=pymupdf.Matrix(zoom * phong, zoom * phong))
    w, h = pix.width, pix.height
    tam = pymupdf.open()
    p = tam.new_page(width=w, height=h)     # trang tạm đúng chiều nhìn: cắt theo px, khỏi lo /Rotate
    p.insert_image(p.rect, pixmap=pix)
    x0, y0, x1, y1 = vung or (0, 0, w / phong, h / phong)
    for x in range(-(-int(x0) // buoc) * buoc, int(x1) + 1, buoc):
        p.draw_line((x * phong, y0 * phong), (x * phong, y1 * phong), color=(1, 0, 0), width=0.4, stroke_opacity=0.5)
        p.insert_text((x * phong + 2, y0 * phong + 10), str(x), fontsize=9, color=(1, 0, 0))
    for y in range(-(-int(y0) // buoc) * buoc, int(y1) + 1, buoc):
        p.draw_line((x0 * phong, y * phong), (x1 * phong, y * phong), color=(0, 0, 1), width=0.4, stroke_opacity=0.5)
        p.insert_text((x0 * phong + 2, max(y * phong - 2, y0 * phong + 20)), str(y), fontsize=9, color=(0, 0, 1))
    ra.parent.mkdir(parents=True, exist_ok=True)
    anh = p.get_pixmap(clip=pymupdf.Rect(x0 * phong, y0 * phong, x1 * phong, y1 * phong) if vung else None)
    anh.save(ra)
    return {"png": str(ra), "rong_px": anh.width, "cao_px": anh.height, "zoom": zoom, "phong": phong, "xoay": page.rotation}


def tim(pdf: Path, chu: str, trang: int | None, zoom: float) -> list:
    doc = pymupdf.open(pdf)
    ra = []
    for page in ([doc[trang - 1]] if trang else doc):
        for r in page.search_for(chu):
            v = (r * page.rotation_matrix) * zoom
            ra.append({"trang": page.number + 1, "hop": [round(v.x0), round(v.y0), round(v.x1), round(v.y1)]})
    return ra


def main(argv=None):
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    pymupdf.set_messages(fd=2)      # cảnh báo của pymupdf ra stderr, stdout chỉ còn 1 dòng JSON kết quả
    ap = argparse.ArgumentParser(prog="ghi_chu_pdf", description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="lenh", required=True)
    a = sub.add_parser("ve")
    a.add_argument("pdf")
    a.add_argument("spec")
    a.add_argument("-o", "--ra")
    a.add_argument("--anh")
    a.add_argument("--loi", action="store_true", help="kết quả thẩm định: trang tóm tắt + chỉ các trang có lỗi, theo khoá kien_nghi")
    b = sub.add_parser("luoi")
    b.add_argument("pdf")
    b.add_argument("--trang", type=int, required=True)
    b.add_argument("--zoom", type=float, default=1.6)
    b.add_argument("--buoc", type=int, default=100)
    b.add_argument("-o", "--ra")
    d = sub.add_parser("cat")       # ảnh một vùng, phóng to, lưới theo tọa độ zoom: xem chi tiết rẻ hơn ảnh cả trang
    d.add_argument("pdf")
    d.add_argument("--trang", type=int, required=True)
    d.add_argument("--vung", required=True, help="x0,y0,x1,y1 px ở zoom")
    d.add_argument("--zoom", type=float, default=1.6)
    d.add_argument("--phong", type=float, default=2.0)
    d.add_argument("--buoc", type=int, default=50)
    d.add_argument("-o", "--ra")
    c = sub.add_parser("tim")
    c.add_argument("pdf")
    c.add_argument("chu")
    c.add_argument("--trang", type=int)
    c.add_argument("--zoom", type=float, default=1.0)
    x = ap.parse_args(argv)
    pdf = Path(x.pdf)
    if x.lenh == "ve":
        spec = Path(x.spec)
        ra = Path(x.ra) if x.ra else spec.parent / f"{pdf.stem}_{'CHI_LOI' if x.loi else 'ghi_chu'}.pdf"
        anh = Path(x.anh) if x.anh else None
        kq = ve_loi(pdf, json.loads(spec.read_text(encoding="utf-8")), ra, anh) if x.loi else ve(pdf, doc_spec(spec)[0], ra, doc_spec(spec)[1], anh)
    elif x.lenh == "luoi":
        kq = luoi(pdf, x.trang, x.zoom, x.buoc, Path(x.ra) if x.ra else pdf.parent / f"luoi_trang_{x.trang}.png")
    elif x.lenh == "cat":
        v = [float(s) for s in x.vung.split(",")]
        if len(v) != 4 or v[0] >= v[2] or v[1] >= v[3]:
            raise SystemExit("--vung phải là x0,y0,x1,y1 với x0 < x1, y0 < y1")
        ra = Path(x.ra) if x.ra else pdf.parent / "anh" / f"cat_{x.trang}_{int(v[0])}_{int(v[1])}.png"
        kq = luoi(pdf, x.trang, x.zoom, x.buoc, ra, v, x.phong)
    else:
        kq = tim(pdf, x.chu, x.trang, x.zoom)
    print(json.dumps(kq, ensure_ascii=False))


if __name__ == "__main__":
    main()
