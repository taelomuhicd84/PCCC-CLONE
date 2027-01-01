"""Gói spec in mọi block của danh mục ra ảnh, để nhìn lại thư viện sau khi đổi hình (8 cột, 7 hàng mỗi ảnh, mã ghi dưới hình).
python -X utf8 in_thu_vien.py <ra.json> [he...]   rồi chay_spec.ps1 -Spec <ra.json> (skill tkpccc-ve-cad); ảnh ở anh/ cạnh <ra.json>
"""
import json
import sys
from pathlib import Path

N, B, H, MOI = 8, 1500, 1300, 7
vt = json.loads((Path(__file__).resolve().parents[5] / '03_DU_LIEU/vat_tu.json').read_text(encoding='utf-8'))['vat_tu']
ma = [v['ma'] for v in vt if v.get('loai') == 'block' and (len(sys.argv) < 3 or v['he'] in sys.argv[2:])]
ops = []
for i, m in enumerate(ma):
    x, y = i % N * B, -(i // N) * H
    ops += [{'op': 'dat', 'ma': m, 'p': [[x, y]]}, {'op': 'chu', 'l': 'PCCC_GHICHU', 'p': [x, y - 620], 't': m, 'cao': 95, 'can': 'giua'}]
hang = -(-len(ma) // N)
for k in range(0, hang, MOI):
    ops.append({'op': 'anh', 'hop': [-B * .55, -(min(hang, k + MOI) - 1) * H - 800, (N - 1) * B + B * .55, -k * H + 560], 'rong': 1600})
Path(sys.argv[1]).write_text(json.dumps({'ops': ops}, ensure_ascii=False), encoding='utf-8')
print(len(ma), 'mã,', len(range(0, hang, MOI)), 'ảnh')
