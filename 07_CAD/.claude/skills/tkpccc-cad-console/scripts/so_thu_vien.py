"""So thư viện block trước và sau khi vẽ lại; dung_thu_vien.ps1 gọi: chon <thư mục> (mã được phép vẽ lại), so <thư mục> (kiểm kết quả)."""
import json, sys
from pathlib import Path

LENH, D = sys.argv[1], Path(sys.argv[2])


def doc(ten):
    """{tên block: [dòng đối tượng]}, {tên block: [chỗ bày]} của tệp tv-ghi."""
    khoi, bay = {}, {}
    for l in (D / ten).read_text('utf-8', errors='replace').splitlines():
        a, _, b = l.partition('|')
        if a == 'MS':
            n, _, p = b.partition('|'); bay.setdefault(n, []).append(p)
        else:
            khoi.setdefault(a, []).append(b)
    return {k: sorted(v) for k, v in khoi.items()}, bay  # vẽ lại trong block có sẵn thì thứ tự đối tượng khác, hình vẫn y nguyên


def dl(thu_muc):
    vt = {v['ma']: v for v in json.loads((D / thu_muc / 'vat_tu.json').read_text('utf-8-sig'))['vat_tu'] if v['loai'] == 'block'}
    h = json.loads((D / thu_muc / 'hinh_bc.json').read_text('utf-8-sig'))['hinh']
    vt.update({m: vt[m[:-3]] for m in h if m[-3:] == '_SD' and m[:-3] in vt})  # hình vẽ trên sơ đồ cũng là một block
    return vt, h


cu, goc = doc('cu.txt')[0], doc('goc.txt')
vt_cu, h_cu = dl('cu')
vt, h = dl('moi')
doi = [m for m in vt if m in goc[0] and h.get(m) != h_cu.get(m)]  # mã đã có trong thư viện mà hình đổi
sua_tay = [m for m in doi if goc[0][m] != cu.get(m)]
if LENH == 'chon':
    assert cu and goc[0], 'không đọc được block nào'
    bo = [m for m in doi if m not in sua_tay]
    (D / 'bo.txt').write_text(' '.join(f'"{m}"' for m in bo), 'ascii')
    o = [f'{1000 * (i % 8):.3f},{-1000 * (i // 8):.3f}' for i in range(sum(map(len, goc[1].values())))]
    if sorted(p for v in goc[1].values() for p in v) != sorted(x.replace('-0.000', '0.000') for x in o):
        print('CHÚ Ý: mẫu trong model space không nằm đúng lưới 8 cột, bản mới sẽ bày lại theo lưới')
    print(f'vẽ lại {len(bo)} mã; người dùng đã sửa, giữ nguyên: {", ".join(sua_tay) or "không có"}')
    sys.exit(0)
moi, bay = doc('moi.txt')
them = [m for m in vt if m not in goc[0]]
loi = [f'{m}: thiếu trong thư viện mới' for m in vt if m not in moi]
loi += [f'{m}: bị đổi ngoài ý muốn' for m in goc[0] if m not in doi and moi.get(m) != goc[0][m]]
loi += [f'{m}: người dùng đã sửa mà bị vẽ lại' for m in sua_tay if moi.get(m) != goc[0][m]]
loi += [f'{m}: chưa được vẽ lại' for m in doi if m not in sua_tay and moi.get(m) == goc[0][m]]
loi += [f'{m}: còn là vòng tròn mặc định (chưa có hình)' for m in them if m not in h]
loi += [f'{m}: bày {len(bay.get(m, []))} lần trong model space' for m in vt if len(bay.get(m, [])) != 1]
print(f'{len(goc[0])} block cũ, {len(moi)} block mới: vẽ lại {len(doi) - len(sua_tay)}, thêm {len(them)}, giữ nguyên {len(goc[0]) - len(doi) + len(sua_tay)}')
print('\n'.join(loi) if loi else 'DAT')
sys.exit(1 if loi else 0)
