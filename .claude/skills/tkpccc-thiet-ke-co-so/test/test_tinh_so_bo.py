"""Kiểm tinh_so_bo.py: bơm, bể, chất tạo bọt so với hiện hữu; đầu vào sai; Excel công thức sống; khối lượng sơ bộ cho web.
Chạy: python -m pytest .claude/skills/tkpccc-thiet-ke-co-so/test -q"""
import copy
import importlib.util
import json
from pathlib import Path

import pytest
from openpyxl import load_workbook

_spec = importlib.util.spec_from_file_location("tsb", Path(__file__).parents[1] / "scripts" / "tinh_so_bo.py")
tsb = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(tsb)

YC = {"phuong_an": [{"ten": "PA giả", "h_can_m": 90, "nguon_h": "giả định",
                     "vung": [{"ten": "Kho", "loai": "tu_dong", "chat": "bot", "q_ls": 60, "t_phut": 15, "nong_do_pct": 3, "nguon": "bảng X"},
                              {"ten": "Họng", "loai": "hong", "chat": "nuoc", "q_ls": 10, "t_phut": 60, "nguon": ""}]}],
      "hien_huu": {"bom_q_ls": 70, "bom_h_m": 85, "be_m3": 90, "nguon": "biên bản giả"}}
PS = [{"ma": "BC_TT", "ten": "Tủ", "dvt": "Bộ", "sl": 1, "tinh_trang": "THAY", "cach_uoc": "1 tủ / xưởng", "can_cu": "điều Y"},
      {"ma": "BC_TT", "ten": "Tủ", "dvt": "bộ", "sl": 2, "tinh_trang": "THÊM MỚI", "cach_uoc": "=2 tủ", "can_cu": ""},
      {"ma": "", "ten": "Bồn bọt", "dvt": "bộ", "sl": 1, "tinh_trang": "THÊM MỚI", "cach_uoc": "", "can_cu": ""},
      {"ma": "BE_NUOC", "ten": "Bể", "dvt": "bộ", "sl": 1, "tinh_trang": "THÊM MỚI", "cach_uoc": "", "can_cu": ""},
      {"ma": "NUOC_BOM_DIEN", "ten": "Bơm", "dvt": "bộ", "sl": None, "tinh_trang": "THAY", "cach_uoc": "", "can_cu": ""},
      {"ma": "NUOC_BOM_BU", "ten": "Bù áp", "dvt": "bộ", "sl": 1, "tinh_trang": "Giữ nguyên", "cach_uoc": "", "can_cu": ""}]


def sua(**k):
    """Bản sao YC, sửa vùng đầu."""
    yc = copy.deepcopy(YC)
    yc["phuong_an"][0]["vung"][0].update(k)
    return yc


def test_tinh_du_thieu():
    p = tsb.tinh(YC)["phuong_an"][0]
    kho, hong = p["vung"]
    assert (kho["v_dung_dich_m3"], kho["nuoc_m3"], kho["chat_tao_bot_l"]) == (54, 52.38, 1620)      # 60 × 15 × 60 / 1000; 97 %; 3 %
    assert (hong["nuoc_m3"], hong["chat_tao_bot_l"]) == (36, 0)
    assert (p["tong_q_ls"], p["tong_nuoc_m3"], p["tong_chat_tao_bot_l"]) == (70, 88.38, 1620)
    assert [(s["ket_luan"], s["chenh"]) for s in p["so_sanh"]] == [("ĐỦ", 0), ("THIẾU", -5), ("ĐỦ", 1.62)]


def test_thieu_so_khong_doan():
    p = tsb.tinh(sua(t_phut=None))["phuong_an"][0]
    q, h, be = p["so_sanh"]
    assert q["ket_luan"] == "ĐỦ" and p["tong_nuoc_m3"] is None                       # chỉ mục cần số đó mới bị chặn
    assert be["ket_luan"] == "CHƯA ĐỦ SỐ LIỆU" and be["thieu_so"] == ["Kho: t_phut"] and be["chenh"] is None
    assert tsb.tinh(sua(nong_do_pct=None))["phuong_an"][0]["so_sanh"][2]["thieu_so"] == ["Kho: nong_do_pct"]
    yc = copy.deepcopy(YC)
    yc["hien_huu"]["bom_h_m"] = None
    assert tsb.tinh(yc)["phuong_an"][0]["so_sanh"][1]["thieu_so"] == ["hien_huu: bom_h_m"]


@pytest.mark.parametrize("sai", [{"q_ls": "3,5"}, {"q_ls": 0}, {"t_phut": -1}, {"t_phut": True}, {"q_ls": float("nan")}, {"nong_do_pct": 100},
                                 {"loai": "khác"}, {"chat": "bọt"}])
def test_dau_vao_sai_bao_ro_muc(sai):
    with pytest.raises(SystemExit) as e:
        tsb.tinh(sua(**sai))
    assert "phuong_an[1].vung[1]" in str(e.value) and next(iter(sai)) in str(e.value)


def test_thieu_khoa_bao_ro_muc():
    yc = copy.deepcopy(YC)
    del yc["phuong_an"][0]["vung"][1]["q_ls"], yc["hien_huu"]["be_m3"]
    with pytest.raises(SystemExit) as e:
        tsb.tinh(yc)
    assert "vung[2] (Họng): thiếu khoá q_ls" in str(e.value) and "hien_huu: thiếu khoá be_m3" in str(e.value)
    for hong in ({}, [], {"phuong_an": [], "hien_huu": {}}, {"phuong_an": ["x"], "hien_huu": YC["hien_huu"]}):
        with pytest.raises(SystemExit):
            tsb.tinh(hong)


def test_khoi_luong_so_bo():
    kl, ngoai = tsb.khoi_luong(PS, "DU_AN")
    assert kl["du_an"] == "DU_AN" and kl["dong"] == [{"ma": "BC_TT", "sl": 3}]        # hai dòng cùng mã cộng lại
    assert kl["ghi_chu"]["BC_TT"] == "THAY; ước: 1 tủ / xưởng | THÊM MỚI; ước: =2 tủ"
    assert [(d["ten"], ly.split(":")[0]) for d, ly in ngoai] == [
        ("Bồn bọt", "chưa có mã trong danh mục"), ("Bể", "đơn vị lệch danh mục"), ("Bơm", "chưa có số lượng"), ("Bù áp", "giữ nguyên, không phát sinh")]
    kl, ngoai = tsb.khoi_luong([{**PS[0], "tinh_trang": "CÓ ĐIỀU KIỆN: hạng A, B"}], "X")      # không lẫn vào khối lượng báo giá chính
    assert kl["dong"] == [] and ngoai[0][1] == "có điều kiện, báo giá tách riêng"
    with pytest.raises(SystemExit, match=r"phat_sinh\[1\].*sl"):
        tsb.khoi_luong([{**PS[0], "sl": "2 bộ"}], "X")


def test_xuat_file_va_khong_ghi_de(tmp_path, capsys):
    f, g, ra = tmp_path / "yeu_cau.json", tmp_path / "phat_sinh.json", tmp_path / "DU_AN"
    f.write_text(json.dumps(YC), encoding="utf-8")
    g.write_text(json.dumps(PS), encoding="utf-8")
    tsb.main([str(f), str(g), "-o", str(ra)])
    out = capsys.readouterr().out
    assert "THIẾU 5 m" in out and "Bồn bọt: chưa có mã" in out and "Họng: chưa ghi nguồn" in out
    assert json.loads((ra / "tinh_so_bo.json").read_text(encoding="utf-8"))["phuong_an"][0]["tong_q_ls"] == 70
    kl = ra / "khoi_luong_so_bo.json"
    assert json.loads(kl.read_text(encoding="utf-8"))["du_an"] == "DU_AN"

    wb = load_workbook(ra / "tinh_so_bo.xlsx")
    assert wb.sheetnames == ["Tính bơm và bể", "Hệ thống phát sinh", "Nguồn số liệu"]
    tinh, ps, nguon = wb
    ct = [c.value for r in tinh for c in r if c.data_type == "f"]
    assert any("SUM(" in c for c in ct) and any("CHƯA ĐỦ SỐ LIỆU" in c for c in ct)
    assert not {70, 88.38, 1620} & {c.value for r in tinh.iter_rows(min_row=9) for c in r}      # kết quả là công thức, không chép số
    assert next(c for r in ps for c in r if c.value == "=2 tủ").data_type == "s"                 # chữ bắt đầu bằng "=" không thành công thức
    assert not any("giá" in str(c.value).lower() for r in ps for c in r)
    assert any(c.value == "CHƯA GHI NGUỒN" for r in nguon for c in r)

    kl.write_text("cũ", encoding="utf-8")
    tsb.main([str(f), str(g), "-o", str(ra)])
    assert kl.read_text(encoding="utf-8") == "cũ" and "--ghi-de" in capsys.readouterr().out
    tsb.main([str(f), str(g), "-o", str(ra), "--ghi-de"])
    assert kl.read_text(encoding="utf-8") != "cũ"


def test_trang_he_thong_hien_huu(tmp_path):
    ht = {"ten": "Bơm", "hien_co": "75 l/s", "can": "71,6 l/s", "ket_luan": "GIỮ NGUYÊN", "ghi_chu": "có đường đặc tính"}
    tsb.xlsx(tsb.tinh({**YC, "he_thong": [ht]}), PS, [], tmp_path / "a.xlsx")
    ws = load_workbook(tmp_path / "a.xlsx").worksheets[0]
    assert ws.title == "Hệ thống hiện hữu" and [c.value for c in ws[3]] == [1, "Bơm", "75 l/s", "71,6 l/s", "GIỮ NGUYÊN", "có đường đặc tính"]
    with pytest.raises(SystemExit, match=r"he_thong\[1\].*ket_luan"):
        tsb.tinh({**YC, "he_thong": [{**ht, "ket_luan": "CÒN DÙNG"}]})
