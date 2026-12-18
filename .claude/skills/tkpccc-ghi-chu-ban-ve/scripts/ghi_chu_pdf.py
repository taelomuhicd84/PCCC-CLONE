"""Ghi comment + vẽ phương án lên PDF bản vẽ bằng annotation thật (sửa, xoá được trong Foxit/Acrobat).

  python -X utf8 ghi_chu_pdf.py ve   <ban_ve.pdf> <spec.json> [-o ra.pdf] [--anh <thư mục png>] [--the]
  python -X utf8 ghi_chu_pdf.py luoi <ban_ve.pdf> --trang 3 [--zoom 1.6] [--buoc 100] [-o luoi.png]
  python -X utf8 ghi_chu_pdf.py tim  <ban_ve.pdf> "CT1" [--trang 3] [--zoom 1.6]

spec.json: danh sách mục ghi chú, hoặc đối tượng có khoá "ghi_chu" (vd doi_chieu.json) và "zoom" (tuỳ chọn).
Tọa độ là tọa độ NHÌN THẤY trên ảnh render (đã xoay theo /Rotate), đơn vị px của ảnh render ở `zoom`
(mặc định zoom 1 = point PDF). Cách dùng, các kiểu, màu: xem SKILL.md cùng thư mục cha.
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

# Mẫu "Ghi chú đối chiếu PCCC" (03_DU_LIEU/mau_note_thamdinh, người dùng giao 2026-12-17), lệnh `ve --the`
DO_T, XANH_T = (0.741, 0.110, 0.078), (0.110, 0.251, 0.412)       # #bd1c14 thẻ KN, #1c4069 thẻ ĐC
NEN_PANEL, NEN_THE = (1, 0.996, 0.898), (1, 0.988, 0.780)         # #fffee5, #fffcc7
_FONT = Path(os.environ.get("WINDIR", "C:/Windows")) / "Fonts"
if (_FONT / "arial.ttf").exists() and (_FONT / "arialbd.ttf").exists():
    ARCHIVE = pymupdf.Archive(str(_FONT))
    CSS = ("@font-face {font-family: vn; src: url(arial.ttf);} "
           "@font-face {font-family: vn; src: url(arialbd.ttf); font-weight: bold;} ")
else:   # shortcut: máy không có Arial thì dùng font sẵn của MuPDF, dấu tiếng Việt có thể lệch; cần thì đóng font vào skill
    ARCHIVE, CSS = None, ""
CSS += ("* {font-family: vn, sans-serif;} p {font-size: 8.9pt; line-height: 1.36; margin: 3.5pt 0 0 0;} "   # p mặc định cách 1em
        "p.t {font-size: 9.4pt; line-height: 1.2; font-weight: bold; margin: 0;}")
KET_LUAN_THE = {"CHUA_DAT": "CHƯA ĐẠT", "CAN_XAC_NHAN": "BỔ SUNG"}      # thứ tự = ưu tiên khi một khung có nhiều dòng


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


def _ngan(s, n: int = 70) -> str:
    s = " ".join(str(s or "").split())
    return s if len(s) <= n else s[: n - 1].rstrip() + "…"


def _dieu(s) -> str:
    """Cột Khoản Điều của bảng: các ô xuống dòng thành " / " → nối bằng dấu phẩy (giữ "105/2025/NĐ-CP")."""
    return ", ".join(p for p in (x.strip(" ,;") for x in re.split(r"\s+/\s*|\s*/\s+|\s*/$|\n", str(s or ""))) if p)


def gom_the(muc_list: list, dong: dict | None = None) -> dict:
    """Thẻ dưới bản vẽ (`ve --the`): mỗi số khung trên một trang một thẻ; trả {trang: [thẻ]}.
    Kết luận lấy từ dòng bảng đối chiếu cùng số khung (`dong`: số khung → các dòng), không có dòng thì theo màu mục
    (do = CHƯA ĐẠT, cam = BỔ SUNG: thẻ KN; còn lại: thẻ ĐC). Trường `ma`, `nhom`, `ten`, `vi_tri`, `can_cu` của mục ghi đè."""
    dong = dong or {}
    nhom: dict = {}
    for muc in muc_list:
        try:
            if isinstance(muc, dict) and _so_khung(muc) is not None:
                nhom.setdefault((int(muc.get("trang", 0)), _so_khung(muc)), []).append(muc)
        except (TypeError, ValueError):
            pass                                    # trang sai: vòng vẽ báo lỗi theo từng mục
    ra: dict = {}
    for (trang, so), ds in nhom.items():
        rows = [r for s in so.split(",") for r in dong.get(s, [])]
        chinh = [m for m in ds if not m.get("phuong_an")]

        def lay(khoa):
            return next((str(m[khoa]) for m in ds if m.get(khoa)), "")
        if rows:
            kl = {r.get("ket_luan") for r in rows}
            nhom_kl = next((v for k, v in KET_LUAN_THE.items() if k in kl), None)
        else:
            mau = {m.get("mau", "do") for m in chinh}
            nhom_kl = "CHƯA ĐẠT" if "do" in mau else "BỔ SUNG" if "cam" in mau else None
        ma = lay("ma") or f"{'KN' if nhom_kl else 'ĐC'} {so}"
        ten = lay("ten") or _ngan(rows[0].get("noi_dung") if rows else "")
        ra_soat = (" ".join(dict.fromkeys(str(m["noi_dung"]).strip() for m in chinh if m.get("noi_dung")))
                   or (str(rows[0].get("ly_do") or "") if rows else ""))
        can_cu = lay("can_cu") or "; ".join(dict.fromkeys(_dieu(r.get("khoan_dieu")) for r in rows if r.get("khoan_dieu")))
        doan = [("Vị trí " + lay("vi_tri")) if lay("vi_tri") else "",
                ("Rà soát " + ra_soat) if ra_soat else "",
                *dict.fromkeys(f"{m['phuong_an']}: {m['noi_dung']}" for m in ds if m.get("phuong_an") and m.get("noi_dung")),
                ("Căn cứ " + can_cu) if can_cu else ""]
        ra.setdefault(trang, []).append({
            "trang": trang, "so": so, "ma": ma, "kn": ma.startswith("KN"),
            "tieu_de": " • ".join(x for x in (ma, lay("nhom") or nhom_kl or "ĐỐI CHIẾU", ten) if x),
            "doan": [d for d in doan if d.strip()]})
    return ra


def _html(t: dict) -> str:
    mau, than = ("#bd1c14", "#bd1c14") if t["kn"] else ("#1c4069", "#1a1813")
    return (f'<p class="t" style="color:{mau}">{html.escape(t["tieu_de"])}</p>'
            + "".join(f'<p style="color:{than}">{html.escape(d)}</p>' for d in t["doan"]))


def _cao(noi_dung: str, rong: float) -> float:
    """Chiều cao chữ đúng như insert_htmlbox sẽ vẽ (Story.place đo cao hơn ≈ 18 %)."""
    p = pymupdf.open().new_page(width=rong + 10, height=10000)
    return 10000 - p.insert_htmlbox(pymupdf.Rect(0, 0, rong, 10000), noi_dung, css=CSS, archive=ARCHIVE)[0]


def _bo_cuc(the: list, rong: float, y0: float) -> tuple[list, float]:
    """Xếp thẻ thành lưới dưới mép bản vẽ y0 (khổ A3 ngang 3 cột như mẫu); trả [(thẻ, ô)] và mép dưới panel."""
    cot = max(1, min(3, int(rong // 380)))
    w = (rong - 26 - 10 * (cot - 1)) / cot
    o, y, cao_hang = [], y0 + 36, 0.0
    for i, t in enumerate(the):
        if i and i % cot == 0:
            y, cao_hang = y + cao_hang + 10, 0.0
        h = _cao(_html(t), w - 16) + 8
        x = 13 + (i % cot) * (w + 10)
        o.append((t, pymupdf.Rect(x, y, x + w, y + h)))
        cao_hang = max(cao_hang, h)
    return o, y + cao_hang + 9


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
    page.remove_rotation()                          # panel và nhãn vẽ thẳng theo tọa độ nhìn thấy
    page = doc.reload_page(page)
    doc.xref_set_key(page.xref, "CropBox", doc.xref_get_key(page.xref, "MediaBox")[1])   # chặn CropBox kế thừa từ /Pages
    return doc.reload_page(page)


def _ve_panel(page: pymupdf.Page, o: list, y0: float, day: float, tieu_de: str):
    """Panel "GHI CHÚ ĐỐI CHIẾU PCCC" vẽ vào nội dung trang: annotation FreeText không hiện đủ dấu tiếng Việt (thử 17/12)."""
    w = page.rect.width
    page.draw_rect(pymupdf.Rect(4, y0 + 5, w - 4, day), color=DO_T, fill=NEN_PANEL, width=1)
    page.insert_htmlbox(pymupdf.Rect(13, y0 + 12, w * 0.7, y0 + 30), css=CSS, archive=ARCHIVE,
                        text=f'<p class="t" style="font-size:10.2pt;color:#bd1c14">{html.escape(tieu_de)}</p>')
    page.insert_htmlbox(pymupdf.Rect(w * 0.5, y0 + 14, w - 13, y0 + 30), css=CSS, archive=ARCHIVE,
                        text='<p class="t" style="font-size:8.1pt;color:#1c4069;text-align:right">'
                             'KN&nbsp; KIẾN NGHỊ / BỔ SUNG&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ĐC&nbsp; ĐỐI CHIẾU / CÓ ĐIỀU KIỆN</p>')
    for t, r in o:
        page.draw_rect(r, color=DO_T if t["kn"] else XANH_T, fill=NEN_THE, width=0.8)
        page.insert_htmlbox(r + (8, 7, -8, 0), _html(t), css=CSS, archive=ARCHIVE)


def _sua_unicode(doc: pymupdf.Document, trang) -> None:
    """MuPDF dựng ToUnicode bằng cmap ngược: Arial dùng chung glyph cho '-' / gạch mềm, ' ' / nbsp nên chữ panel trích ra
    U+00AD, U+00A0 (tìm "KT-02" không thấy, dán sang Word mất gạch). Font nào không có glyph nào trỏ về '-' (' ') thì đổi lại;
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
            for sai, dung in ((b"00ad", b"002d"), (b"00a0", b"0020")):
                if not re.search(rb"(?mi)^<[0-9a-f]+> <" + dung + rb">$", s2):
                    s2 = re.sub(rb"(?mi)^(<[0-9a-f]+> )<" + sai + rb">$", rb"\1<" + dung + rb">", s2)
            if s2 != s:
                doc.update_stream(x, s2)


def ve_muc_the(page: pymupdf.Page, muc: dict, k: float, t: dict) -> tuple[list, object, object]:
    """Mục có số khung theo mẫu: khung nét liền + nhãn mã (KN 5) nền vàng; callout, leader thành mũi tên + nhãn mã;
    `chu` chỉ vào thẻ. Kiểu vẽ phương án (tuong, cua, net, cung, khung có phuong_an) vẽ như thường. Trả (annot, chỗ khoanh, ô nhãn)."""
    kieu = muc.get("kieu")
    if kieu not in ("khung", "callout", "leader", "chu") or (kieu == "khung" and muc.get("phuong_an")):
        return ve_muc(page, muc, k), None, None
    if kieu == "chu":
        return [], None, None
    mau, but, tao = (DO_T if t["kn"] else XANH_T), But(page), []
    rong = pymupdf.get_text_length(t["ma"].replace("Đ", "D"), fontname="helv", fontsize=8) + 9
    if kieu == "khung":
        if not (muc.get("neo") or "hop" in muc):
            raise Loi("khung cần 'hop' hoặc 'neo'")
        moc = _neo(page, muc["neo"]) if muc.get("neo") else _hop(muc["hop"], k)
        tao.append(but.khung(moc, mau, muc.get("net_dut", False), muc.get("may", False), day=1.15))
        y = moc.y0 - 14 if moc.y0 >= 16 else moc.y1 + 1
        nhan = pymupdf.Rect(moc.x0, y, moc.x0 + rong, y + 13)
    else:
        if kieu == "callout" and ("hop" not in muc or "den" not in muc):
            raise Loi("callout cần 'hop' (chỗ đặt nhãn) và 'den' (điểm được chỉ tới)")
        if kieu == "leader" and ("tu" not in muc or "den" not in muc):
            raise Loi("leader cần 'tu' (đuôi, chỗ ghi chữ) và 'den' (mũi tên)")
        goc = _hop(muc["hop"], k).tl if kieu == "callout" else _diem(muc["tu"], k)
        den = _diem(muc["den"], k)
        nhan = pymupdf.Rect(goc.x, goc.y, goc.x + rong, goc.y + 13)
        canh = pymupdf.Point(nhan.x1 if den.x > nhan.x1 else nhan.x0 if den.x < nhan.x0 else (nhan.x0 + nhan.x1) / 2,
                             nhan.y1 if den.y > nhan.y1 else nhan.y0 if den.y < nhan.y0 else (nhan.y0 + nhan.y1) / 2)
        tao.append(but.net([canh, den], mau, day=1.0, mui_ten=True))
        moc = pymupdf.Rect(den, den) + (-10, -10, 10, 10)
    tao.append(but.chu(nhan, t["ma"], mau, co=8, nen=NEN_THE))
    for a in tao:
        but._info(a, muc, kieu)
        a.update()
    return tao, moc, nhan


def doc_spec(path: Path) -> tuple[list, float, dict]:
    """Trả (mục ghi chú, zoom, khoá phụ cho `--the`: dong = số khung → dòng bảng đối chiếu, bia, ma_to)."""
    data = json.loads(path.read_text(encoding="utf-8"))
    if isinstance(data, list):
        return data, 1.0, {}
    dong: dict = {}
    for b in data.get("bang", []):
        for r in b.get("dong", []):
            for s in r.get("khung") or []:
                dong.setdefault(str(s), []).append(r)
    return data.get("ghi_chu", []), float(data.get("zoom", 1.0)), {"dong": dong, "bia": data.get("bia"), "ma_to": data.get("ma_to")}


def ve(pdf_vao: Path, muc_list: list, pdf_ra: Path, zoom: float = 1.0, anh: Path | None = None, the: bool = False,
       dong: dict | None = None, bia: list | None = None, ma_to: dict | None = None) -> dict:
    """`the`: theo mẫu Ghi chú đối chiếu PCCC: trang có ghi chú kéo dài xuống, thêm panel thẻ KN/ĐC dưới bản vẽ, nhãn mã trên
    bản vẽ bấm sang thẻ và ngược lại; `bia` (danh sách {ten, noi_dung, trang}) = thẻ tóm tắt ở trang 1; `ma_to` {trang: mã tờ}."""
    doc = pymupdf.open(pdf_vao)
    n = doc.page_count
    loi, dem, trang = [], 0, set()
    panel: dict = {}
    if the:
        the_trang = {t: ds for t, ds in gom_the(muc_list, dong).items() if 1 <= t <= n}
        if bia:
            for i, b in enumerate(bia):
                if b.get("trang") is not None and not 1 <= int(b["trang"]) <= n:
                    loi.append(f"bia[{i}]: trang {b['trang']} ngoài 1..{n}")
            the_trang[1] = [{"trang": 1, "so": None, "ma": "", "kn": True, "den_trang": b.get("trang"),
                             "tieu_de": str(b.get("ten", "")), "doan": [str(b.get("noi_dung", ""))]} for b in bia] + the_trang.get(1, [])
        for t, ds in the_trang.items():
            p = doc[t - 1]
            w, h = (p.rect.width, p.rect.height)
            o, day = _bo_cuc(ds, w, h)
            _keo_dai(p, day + 4 - h)
            ten_to = "BÌA HỒ SƠ" if t == 1 and bia else (ma_to or {}).get(str(t))
            panel[t] = (o, h, day, "  •  ".join(x for x in ("GHI CHÚ ĐỐI CHIẾU PCCC", ten_to, f"TRANG {t:02d}/{n:02d}") if x))
            trang.add(t)
    moc, nhan = {}, {}
    for i, muc in enumerate(muc_list):
        try:
            if not isinstance(muc, dict):
                raise Loi("mỗi mục phải là đối tượng JSON")
            t = int(muc.get("trang", 0))
            if not 1 <= t <= n:
                raise Loi(f"trang {t} ngoài 1..{n}")
            k = 1 / float(muc.get("zoom", zoom))
            so = _so_khung(muc)
            if the and so is not None:
                the_muc = next(x for x, _ in panel[t][0] if x["so"] == so)
                tao, m, r = ve_muc_the(doc[t - 1], muc, k, the_muc)
                if m is not None:
                    moc.setdefault((t, so), m)
                    nhan.setdefault((t, so), []).append(r)
            else:
                tao = ve_muc(doc[t - 1], muc, k)
            dem += len(tao)
            trang.add(t)
        except (Loi, KeyError, TypeError, ValueError) as e:
            loi.append(f"ghi_chu[{i}]: {e}")
    if loi:
        raise SystemExit("\n".join(loi))
    for t, (o, h, day, tieu_de) in panel.items():
        p = doc[t - 1]
        _ve_panel(p, o, h, day, tieu_de)
        for x, r in o:
            if x.get("den_trang"):                                  # thẻ bìa → trang có ghi chú
                p.insert_link({"kind": pymupdf.LINK_GOTO, "from": r, "page": int(x["den_trang"]) - 1, "to": pymupdf.Point(0, 0)})
            if (t, x["so"]) in moc:                                 # thẻ → chỗ khoanh; nhãn mã → thẻ
                p.insert_link({"kind": pymupdf.LINK_GOTO, "from": r, "page": t - 1,
                               "to": pymupdf.Point(0, max(0, moc[(t, x["so"])].y0 - 35))})
                for q in nhan[(t, x["so"])]:
                    p.insert_link({"kind": pymupdf.LINK_GOTO, "from": q, "page": t - 1, "to": pymupdf.Point(0, max(0, r.y0 - 20))})
    if panel:
        doc.subset_fonts()          # mỗi ô chữ nhúng lại cả Arial: không cắt thì hồ sơ 2 MB thành 40 MB
        _sua_unicode(doc, panel)
    pdf_ra.parent.mkdir(parents=True, exist_ok=True)
    try:
        doc.save(pdf_ra, garbage=3, deflate=True)
    except Exception as e:              # hay gặp: file đích đang mở trong trình xem PDF
        raise SystemExit(f"không ghi được {pdf_ra}: {e}. File đang mở thì đóng lại hoặc dùng -o tên khác")
    if anh:
        anh.mkdir(parents=True, exist_ok=True)
        ra = pymupdf.open(pdf_ra)
        for t in sorted(trang):
            ra[t - 1].get_pixmap(matrix=pymupdf.Matrix(zoom, zoom), annots=True).save(anh / f"trang_{t}.png")
    kq = {"ok": True, "pdf": str(pdf_ra), "annotation": dem, "trang": sorted(trang)}
    if the:
        kq["the"] = sum(len(o) for o, *_ in panel.values())
    return kq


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
    a.add_argument("--the", action="store_true", help="mẫu Ghi chú đối chiếu PCCC: panel thẻ KN/ĐC dưới bản vẽ (thẩm định)")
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
        muc, zoom, them = doc_spec(spec)
        ra = Path(x.ra) if x.ra else spec.parent / f"{pdf.stem}_ghi_chu.pdf"
        kq = ve(pdf, muc, ra, zoom, Path(x.anh) if x.anh else None, x.the, **them)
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
