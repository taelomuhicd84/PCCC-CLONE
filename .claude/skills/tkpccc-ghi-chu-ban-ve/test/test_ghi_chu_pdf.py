"""Kiểm ghi_chu_pdf.py: đủ kiểu annotation, đúng vị trí trên trang xoay, neo theo chữ, báo lỗi theo từng mục.
Chạy: python -m pytest .claude/skills/tkpccc-ghi-chu-ban-ve/test -q"""
import importlib.util
import json
from pathlib import Path

import pymupdf
import pytest

_spec = importlib.util.spec_from_file_location("ghi_chu_pdf", Path(__file__).parents[1] / "scripts" / "ghi_chu_pdf.py")
gc = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(gc)


@pytest.fixture
def ban_ve(tmp_path):
    doc = pymupdf.open()
    p1 = doc.new_page(width=600, height=400)
    p1.insert_text((100, 100), "CT1 thang", fontsize=12)
    p2 = doc.new_page(width=600, height=400)
    p2.insert_text((300, 200), "FD1", fontsize=12)
    p2.set_rotation(270)                        # bản vẽ khổ ngang hay bị xoay như vậy
    f = tmp_path / "ban_ve.pdf"
    doc.save(f)
    return f


MUC = [
    {"khung": 11, "trang": 1, "kieu": "khung", "neo": {"chu": "CT1", "le": 5}, "mau": "do", "noi_dung": "Thang rẽ quạt"},
    {"khung": 11, "trang": 1, "kieu": "callout", "hop": [300, 40, 560, 90], "den": [120, 95], "mau": "do",
     "noi_dung": "THANG GIỮA: rẽ quạt, chưa đóng kín → KHÔNG ĐẠT (3.4.4)."},
    {"khung": 12, "trang": 1, "kieu": "leader", "tu": [400, 300], "den": [130, 110], "mau": "cam",
     "noi_dung": "Thiếu bề rộng vế: phải ≥ 0,9 m (3.4.1)"},
    {"trang": 1, "kieu": "net", "diem": [[50, 200], [200, 200], [200, 300]], "mau": "xanh", "mui_ten": True,
     "noi_dung": "Đường thoát nạn"},
    {"trang": 1, "kieu": "tuong", "diem": [[80, 120], [80, 180]], "mau": "tim", "phuong_an": "PA1",
     "nhan": "PA1 tường REI 150", "noi_dung": "Tường gạch đặc 220"},
    {"trang": 1, "kieu": "cua", "tam": [80, 180], "den": [80, 210], "chieu": 1, "loai": "EI 60", "mau": "tim",
     "phuong_an": "PA1", "noi_dung": "Cửa ngăn cháy tự đóng"},
    {"trang": 1, "kieu": "cung", "tam": [150, 250], "den": [118, 250], "chieu": 1, "mau": "den", "khung": 11, "nhan": "R = vế",
     "noi_dung": "Cung vế thang: chiếu nghỉ phải chứa trọn cung"},
    {"trang": 2, "kieu": "khung", "khung": 3, "hop": [40, 50, 140, 120], "mau": "cam", "may": True,
     "noi_dung": "Nghi vấn trên trang xoay"},
    {"trang": 2, "kieu": "chu", "hop": [20, 400, 380, 440], "mau": "xanh", "khung": [19, 20], "noi_dung": "TƯ VẤN SƠ BỘ PCCC"},
    {"trang": 2, "kieu": "khung", "khung": 3, "hop": [200, 50, 300, 120], "mau": "xanh_la", "phuong_an": "PA2", "noi_dung": "Buồng thang mở rộng"},
]


def test_ve_du_kieu(ban_ve, tmp_path):
    spec = tmp_path / "doi_chieu.json"
    spec.write_text(json.dumps({"ghi_chu": MUC}, ensure_ascii=False), encoding="utf-8")
    ra = tmp_path / "ra.pdf"
    gc.main(["ve", str(ban_ve), str(spec), "-o", str(ra), "--anh", str(tmp_path / "anh")])
    doc = pymupdf.open(ra)
    p1 = doc[0]                                 # giữ page sống khi đọc annot
    a1 = list(p1.annots())
    kieu = [a.type[1] for a in a1]
    # khung = Square + số; callout = FreeText; leader = Line + nhãn; net 3 điểm = PolyLine; tường 2 điểm = Line + nhãn;
    # cửa = Line (cánh) + PolyLine (cung) + nhãn
    assert kieu.count("Square") == 1 and kieu.count("Line") == 4 and kieu.count("PolyLine") == 2
    assert kieu.count("FreeText") == 6 and kieu.count("Polygon") == 1          # cung vế: vùng 1/4 tròn + bán kính + nhãn
    tieu_de = [a.info["title"] for a in a1]
    assert tieu_de.count("PCCC [11]") == 6 and "PCCC [12]" in tieu_de
    cung = next(a for a in a1 if a.type[1] == "Polygon")
    assert abs(cung.rect.width - 32) < 3 and abs(cung.rect.height - 32) < 3 and cung.opacity < 0.5
    nd = " ".join(a.info["content"] for a in a1)
    assert "PA1: Tường gạch đặc 220" in nd and "KHÔNG ĐẠT (3.4.4)" in nd
    # neo theo chữ: khung bao chữ CT1
    vuong = next(a for a in a1 if a.type[1] == "Square")
    assert vuong.rect.contains(p1.search_for("CT1")[0])
    # trang xoay: khung nằm đúng chỗ NHÌN THẤY [40, 50, 140, 120]
    p2 = doc[1]
    v = [a for a in p2.annots() if a.type[1] == "Square"][0].rect * p2.rotation_matrix
    tam = (v.tl + v.br) / 2                     # viền mây làm khung to ra vài pt: so tâm
    assert abs(tam.x - 90) < 2 and abs(tam.y - 85) < 2 and v.width < 100 + 16
    assert sum(a.type[1] == "FreeText" for a in p2.annots()) == 2      # khung phương án không có thẻ số
    chu = [a for a in p2.annots() if a.info["title"] == "PCCC [19,20]"]
    assert chu and chu[0].info["content"].startswith("[19,20] TƯ VẤN")
    assert (tmp_path / "anh" / "trang_1.png").exists() and (tmp_path / "anh" / "trang_2.png").exists()


def test_loi_chi_trang_co_loi(tmp_path):
    """`ve --loi`: trang tóm tắt + chỉ trang có lỗi; ô không đè chữ, khung tên, ô khác; trang xoay đúng chỗ; trang kín thì nới dưới."""
    doc = pymupdf.open()
    for i in range(5):
        p = doc.new_page(width=600, height=400) if i != 2 else doc.new_page(width=400, height=600)
        p.insert_text((60, 80), f"BOM {i + 1}", fontsize=12)
        p.draw_rect(pymupdf.Rect(300, 200, 360, 260))
    doc[2].set_rotation(270)                                        # nhìn thấy 600 x 400
    for y in range(12, 400, 9):                                     # trang 4 kín chữ
        doc[3].insert_text((4, y), "GHI CHU " * 20, fontsize=7)
    vao = tmp_path / "ban_ve.pdf"
    doc.save(vao)
    kn = lambda trang, khung, sua, loai="KN": {"loai": loai, "he_thong": "Chữa cháy", "to": [f"CC-0{trang}"], "trang": [trang], "khung": khung,  # noqa: E731
                                               "noi_dung": "Bể 20 m³ (CC-02).", "can_cu": "Điều 5.1 TCVN 7336:2021", "sua": sua}
    dai = "CC-02: sửa bảng thống kê đầu phun thử nghiệm thành ≥ 24, ghi rõ số đầu phun đang dùng"
    dc = {"zoom": 2, "ban_ve_goc": "HỒ SƠ.pdf", "loai_ho_so": {"ten": "THẨM ĐỊNH", "dien": "Thuộc diện."},
          "ghi_chu": [{"khung": 1, "trang": 2, "kieu": "khung", "hop": [600, 400, 720, 520]}, {"khung": 2, "trang": 2, "kieu": "leader", "tu": [0, 0], "den": [200, 600]},
                      {"khung": 3, "trang": 3, "kieu": "khung", "hop": [80, 100, 280, 240]}, {"khung": 4, "trang": 4, "kieu": "khung", "hop": [200, 200, 300, 260]}],
          "kien_nghi": [kn(2, [1], dai), {**kn(2, [2], dai + " (2)"), "mau": "Ghi chú mẫu"}, kn(3, [3], dai), kn(4, [4], dai), kn(2, [9], "Bổ sung sơ đồ", "KC"),
                        kn(5, [], "Đổi cỡ chữ", "TB"), kn(1, [], "Tường EI 60", "NP")]}
    spec = tmp_path / "doi_chieu.json"
    spec.write_text(json.dumps(dc, ensure_ascii=False), encoding="utf-8")
    gc.main(["ve", str(vao), str(spec), "--loi", "--anh", str(tmp_path / "anh")])
    ra = pymupdf.open(tmp_path / "ban_ve_CHI_LOI.pdf")
    assert ra.page_count == 4                                       # tóm tắt + trang 2, 3, 4; trang 1, 5 (NP, TB) không vẽ
    tt = " ".join(ra[0].get_text().replace("\xa0", " ").split())
    assert "TÓM TẮT LỖI TRÊN BẢN VẼ" in tt and "HỒ SƠ.pdf — 3 trang có lỗi / 5 trang; 5 mục" in tt and "Loại hồ sơ: THẨM ĐỊNH. Thuộc diện." in tt
    assert "Mẫu: “Ghi chú mẫu”" in tt and "KC1" in tt and "Tường EI 60" not in tt and "Đổi cỡ chữ" not in tt
    assert [x["page"] for x in ra[0].get_links() if x["from"].width > 600] == [1, 1, 1, 2, 3]      # liên kết cả dòng
    for so, ma in ((1, ["1", "2", "KC1"]), (2, ["3"]), (3, ["4"])):
        p = ra[so]
        o = {a.info["title"]: a.rect for a in p.annots() if a.type[1] == "FreeText"}
        assert set(o) == {f"PCCC [{x}]" for x in ma} | {"PCCC"}      # "PCCC" = nhãn "Trang gốc"
        ds, chu = list(o.values()), [pymupdf.Rect(w[:4]) * doc[so].rotation_matrix for w in doc[so].get_text("words")]   # chữ của bản vẽ gốc
        assert not any(a.intersects(b) for i, a in enumerate(ds) for b in ds[i + 1:])
        cua_toi = [r for t, r in o.items() if t != "PCCC"]
        assert not any(r.intersects(c) for r in cua_toi for c in chu) and all(r.x1 <= 600 * 0.86 + 2 or r.y0 >= 400 for r in cua_toi)
        assert all(ra.xref_get_key(a.xref, "AP/N")[0] == "xref" for a in p.annots() if a.type[1] == "FreeText")
    assert ra[3].rect.height > 400 and ra[1].rect.height == 400      # chỉ trang kín mới nới
    xoay = ra[2]
    assert xoay.rotation == 0 and (xoay.rect.width, xoay.rect.height) == (600, 400)
    may = next(a.rect for a in xoay.annots() if a.type[1] == "Square")
    assert abs((may.x0 + may.x1) / 2 - 90) < 2 and abs((may.y0 + may.y1) / 2 - 85) < 2      # [80,100,280,240] ở zoom 2, tọa độ nhìn thấy
    nd = [a.info["content"] for a in ra[1].annots() if a.type[1] == "FreeText"]
    assert any(x.startswith("1. CC-02: sửa bảng") for x in nd) and any("chưa xác định vị trí" in x and x.startswith("KC1.") for x in nd)
    assert (tmp_path / "anh" / "loi_4.png").exists()
    dc["kien_nghi"][0]["trang"] = [9]
    with pytest.raises(SystemExit, match="kien_nghi 1: trang"):
        gc.ve_loi(vao, dc, tmp_path / "x.pdf")


def _loi_nho(tmp_path, khung: list, kien_nghi: list):
    """Bản vẽ 5 trang trống; `khung` [(số khung, trang)], `kien_nghi` [(to, trang, số khung, sua)]. Trả PDF giao, trang 0 là tóm tắt."""
    doc = pymupdf.open()
    for _ in range(5):
        doc.new_page(width=600, height=400)
    doc.save(tmp_path / "ban_ve.pdf")
    gc.ve_loi(tmp_path / "ban_ve.pdf", {
        "ghi_chu": [{"khung": s, "trang": t, "kieu": "khung", "hop": [300, 200, 360, 260]} for s, t in khung],
        "kien_nghi": [{"loai": "KN", "he_thong": "Chữa cháy", "to": a, "trang": t, "khung": [s], "noi_dung": "x", "sua": c} for a, t, s, c in kien_nghi]}, tmp_path / "ra.pdf")
    return pymupdf.open(tmp_path / "ra.pdf")


def _dich(p) -> dict:
    """{mã mục: [trang mà các ký hiệu tờ trong ô ghi chú dẫn tới]}"""
    return {a.info["title"]: [x["page"] for x in p.get_links() if a.rect.contains(x["from"])] for a in p.annots() if a.type[1] == "FreeText" and a.info["title"] != "PCCC"}


def test_loi_bam_ky_hieu_to_sang_trang(tmp_path):
    """Bấm "CC-03" trong ô ghi chú hay bảng tóm tắt thì sang trang tờ đó; tờ không có trong file (CC-05), ký hiệu dài hơn (CC-030, CC-03.1) thì không có liên kết."""
    ra = _loi_nho(tmp_path, [(1, 2), (1, 3), (2, 3)], [(["CC-02", "CC-03"], [2, 3], 1, "CC-02: sửa theo CC-03, CC-030, CC-03.1, CC-05"), (["CC-03"], [3], 2, "CC-03: sửa")])
    chu = [(ra[0].get_textbox(x["from"] + (1, 1, -1, -1)).strip(), x["page"]) for x in ra[0].get_links() if x["from"].width < 39]
    assert chu == [("2", 1), ("3", 2), ("CC-02", 1), ("CC-03", 2), ("CC-02", 1), ("CC-03", 2), ("3", 2), ("CC-03", 2), ("CC-03", 2)]
    assert [_dich(ra[1]), _dich(ra[2])] == [{"PCCC [1]": [1, 2]}, {"PCCC [1]": [1, 2], "PCCC [2]": [2]}]
    for so in (1, 2):
        p = ra[so]
        assert all((x["to"].x, x["to"].y) == ((265, 165) if x["page"] == so else (0, 0)) for x in p.get_links())      # đang ở chính tờ đó: tới chỗ khoanh
        loai = [ra.xref_get_key(x, "Subtype")[1] for x, *_ in p.annot_xrefs()]
        assert "/FreeText" not in loai[loai.index("/Link"):]         # liên kết nằm trên ô chữ thì mới bấm được


def test_loi_ky_hieu_to_ca_hiem(tmp_path):
    """Ký hiệu rỗng, toàn số, trùng ở hai trang, một tờ nhiều trang; tờ không có trong file thì bấm không nhảy nhầm; ký hiệu không bị ngắt đôi."""
    ra = _loi_nho(tmp_path, [(1, 2), (1, 3), (2, 4), (3, 2)], [(["", "KT-01"], [2, 3], 1, "KT-01: sửa"), (["KT-01"], [5, 4], 2, "KT-01: đổi"), (["02", "CC-09"], [2, 5], 3, "Lắp 02 bình")])
    assert [_dich(ra[i]) for i in (1, 2, 3)] == [{"PCCC [1]": [2], "PCCC [3]": []}, {"PCCC [1]": [2]}, {"PCCC [2]": [3]}]
    o = ra[0].search_for("CC-09")
    assert len(o) == 1 and not any(x["from"].intersects(o[0]) for x in ra[0].get_links())
    for n in range(24):
        p = pymupdf.open().new_page(width=150, height=300)
        p.insert_htmlbox(p.rect, gc._p("sửa " * n + "TM-KT-01 và BC 05 đổi", 10), css=gc.CSS, archive=gc.ARCHIVE)
        assert [t for _, t in gc._o_ky_hieu(p, {"TM-KT-01": 1, "BC 05": 2})] == [1, 2], n


def test_o_chu_ne_bang_dan_dang_anh(monkeypatch):
    """Bảng tính dán dạng ảnh không có lớp chữ: ô chữ vẫn không được đè lên chữ trong ảnh."""
    bang, dong = pymupdf.open().new_page(width=300, height=200), "Luu luong tinh toan 12,5 l/s; cot ap 60 m; ong DN100"
    for y in range(12, 200, 14):
        bang.insert_text((6, y), dong, fontsize=7)
    p = pymupdf.open().new_page(width=600, height=400)
    hop = pymupdf.Rect(0, 200, 300, 400)
    p.insert_image(hop, pixmap=bang.get_pixmap(dpi=200))
    o = lambda: gc.ChoTrong(p, []).tim(150, 40, pymupdf.Point(20, 380))[1]  # noqa: E731
    chu = pymupdf.Rect(6, 206, 6 + pymupdf.get_text_length(dong, fontsize=7), 394)
    assert not o().intersects(chu)
    monkeypatch.setattr(pymupdf.Page, "get_image_info", lambda self: [])
    monkeypatch.setattr(gc.ChoTrong, "_tong", lambda self, gia: [[0] * (self.w + 1) for _ in range(self.h + 1)])
    assert o().intersects(chu)                                       # không né nét, không né ảnh thì đè thật


def test_zoom_doi_px_sang_point(ban_ve, tmp_path):
    ra = tmp_path / "ra.pdf"
    gc.ve(ban_ve, [{"trang": 1, "kieu": "khung", "hop": [160, 160, 320, 320], "noi_dung": "x"}], ra, zoom=1.6)
    doc = pymupdf.open(ra)                      # giữ doc, page sống: annot của page đã thu hồi thì pymupdf sập
    page = doc[0]
    r = next(page.annots()).rect
    assert abs(r.x0 - 100) < 2 and abs(r.x1 - 200) < 2


def test_bao_loi_tung_muc(ban_ve, tmp_path):
    with pytest.raises(SystemExit) as e:
        gc.ve(ban_ve, [{"trang": 1, "kieu": "hinh_tron"}, {"trang": 9, "kieu": "khung", "hop": [0, 0, 1, 1]},
                       {"trang": 1, "kieu": "khung", "neo": {"chu": "KHONG_CO"}}], tmp_path / "ra.pdf")
    msg = str(e.value)
    assert "ghi_chu[0]" in msg and "ghi_chu[1]" in msg and "ghi_chu[2]" in msg
    assert not (tmp_path / "ra.pdf").exists()


def test_tim_va_luoi(ban_ve, tmp_path):
    kq = gc.tim(ban_ve, "FD1", None, 2.0)
    assert kq and kq[0]["trang"] == 2
    p2 = pymupdf.open(ban_ve)[1]
    v = p2.search_for("FD1")[0] * p2.rotation_matrix
    assert abs(kq[0]["hop"][0] - v.x0 * 2) <= 1
    info = gc.luoi(ban_ve, 2, 1.0, 100, tmp_path / "luoi.png")
    assert (tmp_path / "luoi.png").exists() and info["rong_px"] == 400 and info["xoay"] == 270
    cat = gc.luoi(ban_ve, 2, 1.0, 50, tmp_path / "cat.png", [100, 300, 250, 420], 2.0)   # vùng trên trang xoay, phóng 2
    assert (cat["rong_px"], cat["cao_px"]) == (300, 240)
