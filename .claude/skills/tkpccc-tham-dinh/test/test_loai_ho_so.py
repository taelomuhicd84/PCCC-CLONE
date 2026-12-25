import sys
from pathlib import Path

import pymupdf
import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "scripts"))
import loai_ho_so as lh  # noqa: E402

GCN = "Nhà xưởng đã được thẩm duyệt theo giấy chứng nhận thẩm duyệt"


def to(ky, *chu, file="hs.pdf", trang=1):
    """Một trang: chữ ở giữa, ký hiệu tờ ở góc dưới phải khung tên."""
    return {"file": file, "trang": trang, "dong": [(c, 0.4, 0.5) for c in ("BẢN VẼ THIẾT KẾ THI CÔNG CÔNG TRÌNH THỬ",) + chu] + [(ky, 0.95, 0.96)]}


@pytest.mark.parametrize("chu, ten", [
    ([], "THẨM ĐỊNH"),
    ([GCN, "số 12/TD - PCCC ngày", "05/02/2024"], "THẨM DUYỆT ĐIỀU CHỈNH"),                  # câu bị ngắt dòng, dấu cách quanh gạch nối
    ([GCN, "số 12/TD-PCCC ngày 05/02/2024 và nghiệm thu số 34/PC07-Đ2 ngày 06 tháng 3 năm 2025"], "THẨM ĐỊNH CẢI TẠO"),
    ([GCN, "số 12/TD-PCCC ngày 05/02/2024, nghiệm thu số 3/NT-PCCC ngày 01/3/2025. Thẩm duyệt cải tạo số 9/TD-PCCC ngày 02/4/2025"], "CẦN XÁC NHẬN"),
    (["Công trình có văn bản thẩm định số 77/PC07-Đ2 ngày 09/10/2025"], "THẨM ĐỊNH ĐIỀU CHỈNH"),
    (["Hạng mục nhà kho đã được thẩm duyệt và nghiệm thu"], "CẦN XÁC NHẬN"),                  # nhắc mà không có số, ngày
    ([GCN, "số 12/TD-PCCC"], "CẦN XÁC NHẬN"),
])
def test_ten_loai_ho_so(chu, ten):
    kq = lh.phan_tich([to("BC-01", *chu)])
    assert kq["loai_ho_so"]["ten"] == ten and kq["loai_ho_so"]["can_cu"] == lh.CAN_CU[ten]
    assert any("kiến nghị số 1" in c for c in kq["canh_bao"]) == (ten != "THẨM ĐỊNH")


def test_bay_khung_ten_va_so_quy_chuan():
    """Ô in sẵn "ĐIỀU CHỈNH / FOR RESUBMISSION", nghị định, tên trục không làm hồ sơ mới thành hồ sơ điều chỉnh."""
    kq = lh.phan_tich([to("CC-04", "THẨM DUYỆT", "ĐIỀU CHỈNH / FOR RESUBMISSION", "Nghị định 105/2025/NĐ-CP ngày 15/5/2025", "TT-1", "KT-7")])
    assert kq["loai_ho_so"]["ten"] == "THẨM ĐỊNH" and kq["to"] == {"he_thong": ["CC-04"]} and kq["ho_so_cu"] == []


def test_thanh_phan_va_canh_bao():
    kt_ht = lh.phan_tich([to("KT-01"), to("CC 01", trang=2), to("TT-01", trang=3), {"file": "a.pdf", "trang": 4, "dong": []}])
    assert kt_ht["loai_ho_so"]["thanh_phan"] == ["kien_truc", "he_thong"] and kt_ht["to"]["chung"] == ["TT-01"]
    assert any("khả năng là thẩm duyệt điều chỉnh" in c for c in kt_ht["canh_bao"]) and kt_ht["trang_anh"] == ["a.pdf tr. 4"]
    lech = lh.phan_tich([to("KT-01", GCN, "số 12/TD-PCCC ngày 05/02/2024"), to("CC-01", GCN, "số 13/TD-PCCC ngày 05/02/2024", trang=2)])
    assert any("2 số khác nhau" in c and "12/TD-PCCC, 13/TD-PCCC" in c for c in lech["canh_bao"])


def test_doc_pdf_trang_xoay(tmp_path):
    doc = pymupdf.open()
    p = doc.new_page(width=600, height=400)
    p.insert_text((520, 385), "BC-02")
    q = doc.new_page(width=400, height=600)             # xoay 90: góc dưới phải nhìn thấy = góc trên phải trang gốc
    q.set_rotation(90)
    q.insert_text(pymupdf.Point(530, 390) * q.derotation_matrix, "KT-03", rotate=90)
    doc.save(tmp_path / "x.pdf")
    trang = lh.doc_pdf(tmp_path / "x.pdf")
    assert [lh._ky_hieu(t["dong"]) for t in trang] == ["BC-02", "KT-03"]
