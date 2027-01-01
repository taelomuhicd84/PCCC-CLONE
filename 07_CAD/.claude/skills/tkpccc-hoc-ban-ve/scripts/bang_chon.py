"""In bảng hình gửi người dùng duyệt: mỗi mã một ô gồm hình đang có, hình lấy từ bản vẽ mẫu, hình vẽ lại.
python -X utf8 bang_chon.py <chon.json> <ra.png>   chạy ở thư mục dự án; thư mục bóc ở biến HM_THU_MUC
chon.json: [{"ma", "ten", "van" (vân tay hình mẫu, có thể trống), "ct" (số công trình), "hinh" (nét mới, dạng hinh_bc.json), "nhom" (tên phần)}]
"""
import json
import os
import subprocess
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

CAD = Path(__file__).resolve().parents[4]
W = Path(os.environ.get('HM_THU_MUC', 'C:/TKPCCC_THU/hocmau'))
O, X = 150, 4  # cạnh một hình (px), độ phóng khi vẽ cho nét mịn


def ve(hinh, canh=O, rong=620, mau='black'):
    """Ảnh vuông của một hình mm (tâm 0,0; khung nhìn rộng `rong` mm)."""
    n, k = canh * X, canh * X / rong
    im = Image.new('RGB', (n, n), 'white')
    d = ImageDraw.Draw(im)

    def p(q):
        return n / 2 + q[0] * k, n / 2 - q[1] * k
    day = max(2, round(7 * k))
    for e in hinh:
        if 'pl' in e:
            q = [p(a) for a in e['pl']]
            d.line(q + (q[:2] if e.get('kin') else []), fill=mau, width=day, joint='curve')  # kín: lấn sang đoạn đầu cho góc khép khỏi khuyết
        elif 'c' in e:
            (x, y), r = p(e['c']), e['c'][2] * k
            d.ellipse((x - r, y - r, x + r, y + r), outline=mau, width=day)
        elif 'to' in e:
            d.polygon([p(a) for a in e['to']], fill=mau)
        elif 't' in e:
            f = ImageFont.truetype('arial.ttf', max(6, round(e['h'] / 0.716 * k)))
            a = d.textbbox((0, 0), e['t'], font=f)
            x, y = p(e['p'])
            d.text((x - (a[0] + a[2]) / 2, y - (a[1] + a[3]) / 2), e['t'], fill=mau, font=f)
    return im.resize((canh, canh), Image.LANCZOS)


def tron(vt):
    """Hình mặc định của mã chưa có nét riêng: vòng tròn kèm chữ (ThuVien.cs, TaoBlockMacDinh)."""
    s = vt.get('ky_hieu') or vt['ma']
    return [{'c': [0, 0, 200]}, {'t': s, 'p': [0, 0], 'h': 90 if len(s) > 2 else 140}]


def main(tep, ra):
    chon = json.loads(Path(tep).read_text(encoding='utf-8'))
    # bản đã commit: tệp trên đĩa có thể đã ghi hình mới, cột "đang có" sẽ trùng cột "vẽ lại"
    cu = json.loads(subprocess.run(['git', '-C', str(CAD), 'show', 'HEAD:./15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json'],
                                   capture_output=True, check=True).stdout)['hinh']
    vt = {v['ma']: v for v in json.loads((CAD.parent / '03_DU_LIEU/vat_tu.json').read_text(encoding='utf-8-sig'))['vat_tu'] if v['loai'] == 'block'}
    f, f2, f3 = ImageFont.truetype('arialbd.ttf', 15), ImageFont.truetype('arial.ttf', 13), ImageFont.truetype('arialbd.ttf', 20)
    cot, rong, cao = 3, 3 * O + 24, O + 64
    phan = []
    for c in chon:
        if not phan or phan[-1][0] != c.get('nhom', ''):
            phan.append((c.get('nhom', ''), []))
        phan[-1][1].append(c)
    H = 44 + sum(36 + (len(d) + cot - 1) // cot * cao for _, d in phan)
    im = Image.new('RGB', (cot * rong + 8, H), 'white')
    d = ImageDraw.Draw(im)
    d.text((8, 10), 'Mỗi ô, từ trái sang:  đang có  |  trong bản vẽ mẫu  |  vẽ lại, sẽ vào thư viện', fill='#333', font=f)
    y = 44
    for ten, ds in phan:
        d.rectangle((0, y, im.width, y + 30), fill='#e8eef7')
        d.text((8, y + 3), ten, fill='#123', font=f3)
        y += 36
        for i, c in enumerate(ds):
            x0, y0 = i % cot * rong + 4, y + i // cot * cao
            d.rectangle((x0, y0, x0 + rong - 6, y0 + cao - 6), outline='#bbb')
            d.text((x0 + 6, y0 + 4), c['ma'], fill='#b00', font=f)
            d.text((x0 + 6, y0 + 23), c['ten'][:62], fill='#123', font=f2)
            hinh_cu = cu.get(c['ma']) or (tron(vt[c['ma']]) if c['ma'] in vt else None)
            for j, h in enumerate((hinh_cu, c.get('van'), c.get('hinh'))):
                o = (x0 + 6 + j * (O + 4), y0 + 42)
                if j == 1 and h:
                    im.paste(Image.open(W / 'anh' / f'{h}.png').convert('RGB').resize((O - 4, O - 4), Image.LANCZOS), o)
                    d.text((o[0] + 2, o[1] + O - 4), f"{c.get('ct', 0)} công trình", fill='#777', font=f2)
                elif h:
                    im.paste(ve(h, O - 4), o)
                else:
                    d.text((o[0] + 30, o[1] + 60), 'không có mẫu' if j == 1 else 'chưa có', fill='#999', font=f2)
        y += (len(ds) + cot - 1) // cot * cao
    im.save(ra)
    print(len(chon), 'mã, ảnh', im.size, ra)


if __name__ == '__main__':
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    main(*sys.argv[1:])
