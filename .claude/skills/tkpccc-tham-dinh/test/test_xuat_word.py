import json
import subprocess
import xml.etree.ElementTree as ET
import zipfile
from pathlib import Path

W = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"
SCRIPT = Path(__file__).resolve().parents[1] / "scripts" / "xuat_word.mjs"


def _mo(tmp_path, dc):
    f = tmp_path / "doi_chieu.json"
    f.write_text(json.dumps(dc, ensure_ascii=False), encoding="utf-8")
    subprocess.run(["node", str(SCRIPT), str(f)], check=True, capture_output=True, timeout=60)
    goc = ET.fromstring(zipfile.ZipFile(tmp_path / "Kien_nghi_va_huong_dan_chinh_sua.docx").read("word/document.xml"))
    chu = lambda e: "".join(t.text or "" for t in e.iter(W + "t"))  # noqa: E731
    bang = [[[chu(o) for o in d.iter(W + "tc")] for d in b.iter(W + "tr")] for b in goc.iter(W + "tbl")]
    return goc, "\n".join(chu(d) for d in goc.iter(W + "p")), bang


def _m(loai, **k):
    return {"loai": loai, "he_thong": "Báo cháy tự động", "to": ["BC-01"], "trang": [7], "noi_dung": f"Nội dung {loai}", "can_cu": "Điều 1.1", "sua": "BC-01: sửa", "mau": "", **k}


def test_word_tham_dinh_chi_he_thong(tmp_path):
    goc, chu, bang = _mo(tmp_path, {"ban_ve_goc": "HỒ SƠ.pdf", "kien_nghi": [_m("KN"), _m("KN", to=["BC-02", "BC-11"], trang=[8, 17], mau="Ghi chú"), _m("KC"), _m("TB"), _m("NP", he_thong="Kiến trúc")],
                                    "loai_ho_so": {"ten": "THẨM ĐỊNH", "can_cu": "Điều 9", "dien": "Thuộc diện.", "thanh_phan": ["he_thong"], "ho_so_cu": [], "thay_doi": []}})
    kho = next(goc.iter(W + "pgSz"))
    assert (kho.get(W + "w"), kho.get(W + "h"), kho.get(W + "orient")) == ("16838", "11906", "landscape")
    assert "Tổng số: 2 kiến nghị, 1 khuyến cáo" in chu and "Loại hồ sơ: THẨM ĐỊNH (Điều 9)" in chu and "không xét kiến trúc" in chu
    assert [t for t in ("I. KIẾN NGHỊ", "II. KHUYẾN CÁO", "III. GÓP Ý", "IV. NGOÀI PHẠM VI") if t in chu] == ["I. KIẾN NGHỊ", "II. KHUYẾN CÁO", "III. GÓP Ý", "IV. NGOÀI PHẠM VI"]
    assert [len(b[0]) for b in bang] == [7, 7, 7, 4] and [b[1][0] for b in bang] == ["1", "KC1", "TB1", "NP1"]
    assert bang[0][2][:3] == ["2", "Tr. 8 – BC-02Tr. 17 – BC-11", "Báo cháy tự động"] and bang[0][2][6] == "Ghi chú"


def test_word_dieu_chinh_co_bang_thay_doi(tmp_path):
    _, chu, bang = _mo(tmp_path, {"kien_nghi": [_m("KN")], "loai_ho_so": {
        "ten": "THẨM DUYỆT ĐIỀU CHỈNH", "can_cu": "khoản 3 Điều 46", "dien": "Thuộc diện.", "thanh_phan": ["kien_truc", "he_thong"],
        "ho_so_cu": [{"loai": "tham_duyet", "so": "12/TD-PCCC", "ngay": "2024-02-05"}],
        "thay_doi": [{"noi_dung": "Đổi công năng", "cu": "Văn phòng", "moi": "Kho", "to": "KT-02", "tham_dinh_lai": "khoản 3 Điều 9, Công an"}]}})
    assert "thẩm duyệt số 12/TD-PCCC ngày 05/02/2024." in chu and "giữ nguyên theo hồ sơ đã duyệt" in chu
    assert bang[0][1] == ["1", "Đổi công năng", "Văn phòng", "Kho", "KT-02", "khoản 3 Điều 9, Công an"] and len(bang) == 2
    assert "KHUYẾN CÁO –" not in chu and "NGOÀI PHẠM VI" not in chu
