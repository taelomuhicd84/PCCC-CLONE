"""Soát hình đã nạp vào kho sưu tầm; nap.ps1 gọi cả hai bước.
python -X utf8 doi_chieu.py spec <danh sách.json> <gói ra.json>    gói spec chèn lại mọi hình bằng thao tác chen, in ảnh 8 cột x 5 hàng
python -X utf8 doi_chieu.py so <danh sách.json> <ảnh 1.png>...     đặt từng hình cạnh ảnh bóc từ bản gốc, hình lệch nhất đứng trước: <danh sách>_doi_chieu.png
"""
import json
import os
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont

W = Path(os.environ.get('HM_THU_MUC', 'C:/TKPCCC_THU/hocmau'))
COT, HANG = 8, 5


def muc(im):
    """Nét trong khung bao co về 48 x 48, nở 1 điểm; kèm tỉ lệ rộng/cao."""
    m = im.convert('L').point(lambda v: 255 if v < 245 else 0)
    b = m.getbbox()
    if not b:
        return None, 1
    c = m.crop(b)
    return c.resize((48, 48), Image.BOX).point(lambda v: 255 if v > 20 else 0).filter(ImageFilter.MaxFilter(3)).tobytes(), c.size[0] / c.size[1]


if __name__ == '__main__':
    ds = Path(sys.argv[2])
    hinh = json.loads(ds.read_text(encoding='utf-8'))['muc']
    o = 1.9 * max([x.get('rong') or x.get('cao') or 0 for x in hinh] + [520])
    so_hang = -(-len(hinh) // COT)
    khung = [[-o / 2, -(min(so_hang, k + HANG) - 1) * o - o / 2, (COT - .5) * o, -k * o + o / 2] for k in range(0, so_hang, HANG)]
    if sys.argv[1] == 'spec':
        ops = [{'op': 'chen', 'ten': x['ten'], 'p': [i % COT * o, -(i // COT) * o]} for i, x in enumerate(hinh)] + [{'op': 'anh', 'hop': h, 'rong': 1600} for h in khung]
        Path(sys.argv[3]).write_text(json.dumps({'ops': ops}), encoding='utf-8')
        sys.exit()
    kq = []
    for k, x in enumerate(hinh):
        im, kh = Image.open(sys.argv[3 + k // COT // HANG]).convert('RGB'), khung[k // COT // HANG]
        tl = min(im.size[0] / (kh[2] - kh[0]), im.size[1] / (kh[3] - kh[1]))
        cx = im.size[0] / 2 + (k % COT * o - (kh[0] + kh[2]) / 2) * tl
        cy = im.size[1] / 2 + ((kh[1] + kh[3]) / 2 + k // COT * o) * tl
        nap = im.crop([round(v) for v in (cx - .48 * o * tl, cy - .48 * o * tl, cx + .48 * o * tl, cy + .48 * o * tl)])
        goc = Image.open(W / f"anh/{x['van']}.png").convert('RGB')
        (a, ta), (b, tb) = muc(goc), muc(nap)
        giong = 0 if a is None or b is None else sum(p and q and 1 for p, q in zip(a, b)) / sum(1 for p, q in zip(a, b) if p or q) * min(ta, tb) / max(ta, tb)
        kq.append((giong, x['ten'], goc, nap))
    kq.sort(key=lambda r: r[0])
    chu = ImageFont.truetype('arial.ttf', 13)
    bang = Image.new('RGB', (10 * 250, -(-len(kq) // 10) * 150), 'white')
    ve = ImageDraw.Draw(bang)
    for i, (giong, ten, goc, nap) in enumerate(kq):
        x, y = i % 10 * 250, i // 10 * 150
        nap.thumbnail((118, 118))
        bang.paste(goc.resize((118, 118)), (x + 3, y + 3))
        bang.paste(nap, (x + 126, y + 3))
        ve.rectangle((x, y, x + 249, y + 149), outline='#bbb')
        ve.text((x + 4, y + 126), f'{ten}  {giong:.2f}', fill='#c00' if giong < .6 else '#000', font=chu)
    ra = ds.with_name(ds.stem + '_doi_chieu.png')
    bang.save(ra)
    print(len(kq), 'hình, ghi', ra)
