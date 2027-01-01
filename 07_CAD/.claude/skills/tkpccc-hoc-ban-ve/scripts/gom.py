"""Gom kết quả bóc của bộ bản vẽ mẫu. Thư mục làm việc: C:/TKPCCC_THU/hocmau (biến HM_THU_MUC).
python -I -X utf8 gom.py chep [mã...]   chép DWG khác nhau (bỏ bản trùng mã băm) sang ổ C, ghi ds.txt từ nhỏ tới lớn
python -I -X utf8 gom.py phan_tich      đọc boc/*.json.gz (4 tiến trình): tep.json (mỗi bản vẽ: hệ, tên tờ), hinh.json (mỗi hình block: tên, chú thích
                                        đọc ở bảng ký hiệu, số công trình), nhom.json (gộp hình gần giống nhau)
python -I -X utf8 gom.py bang <hệ> [n]  in bảng hình to/bang_<hệ>_<i>.png, mỗi ô: số nhóm, chú thích hay gặp nhất, số công trình
"""
import collections
import concurrent.futures as cf
import gzip
import json
import math
import os
import re
import shutil
import sys
import unicodedata
from pathlib import Path

GOC = Path(__file__).resolve().parents[4] / '03_DU_LIEU_VE/mau/file_cad_mau'
W = Path(os.environ.get('HM_THU_MUC', 'C:/TKPCCC_THU/hocmau'))


def ma(m):
    return m['tep'][:-4].replace('/', '_')


def khac_nhau():
    """DWG khác nhau theo mã băm; mỗi bản kèm danh sách bản trùng."""
    ds = {}
    for m in json.loads((GOC / 'muc_luc.json').read_text(encoding='utf-8')):
        if m['tep'].endswith('.dwg') and 'bam' in m:
            ds.setdefault(m['bam'], []).append(m)
    return [(v[0], v[1:]) for v in ds.values()]


def chep(chon):
    (W / 'dwg').mkdir(parents=True, exist_ok=True)
    ds = sorted((a for a, _ in khac_nhau() if not chon or ma(a) in chon), key=lambda m: m['co'])

    def mot(m):
        d = W / 'dwg' / f'{ma(m)}.dwg'
        if not d.exists() or d.stat().st_size != m['co']:
            shutil.copyfile(GOC / m['tep'], d)

    with cf.ThreadPoolExecutor(6) as ex:
        list(ex.map(mot, ds))
    (W / 'ds.txt').write_text('\n'.join(map(ma, ds)) + '\n', encoding='ascii')
    print(len(ds), 'tệp,', round(sum(m['co'] for m in ds) / 1e9, 2), 'GB')


def khong_dau(s):
    s = unicodedata.normalize('NFD', s.upper()).replace('Đ', 'D')
    return re.sub(r'\s+', ' ', ''.join(c for c in s if unicodedata.category(c) != 'Mn')).strip()


# Thứ tự là thứ tự ưu tiên: chú thích "VAN CHẶN LỬA" thuộc hút khói chứ không thuộc nước.
HE = [(k, re.compile(v)) for k, v in (
    ('BC', r'BAO CHAY|DAU (BAO|DO)|NUT (AN|NHAN)|CHUONG|\bCOI\b|DEN (BAO|CHOP)|MODUL|DIA CHI|ISOLAT|CACH LY|DETECTOR|\bBELL\b|STROBE|HORN|CALL POINT|FIRE ALARM|DIEN TRO CUOI|TRUNG TAM|HIEN THI PHU|DIEN THOAI|CAP TIN HIEU|DAY TIN HIEU'),
    ('KHI', r'FM ?-?200|NITO|\bN2\b|\bCO2\b(?!.*BINH CHUA)|AEROSOL|NOVEC|STAT-?X|KHI CHUA CHAY|CHUA CHAY (BANG )?KHI|DAU PHUN KHI|XA KHI|SOL KHI'),
    ('HK', r'QUAT|CUA GIO|MIENG (GIO|HUT|CAP|THOI)|HUT KHOI|TANG AP|ONG GIO|VAN (CHAN|NGAN) (LUA|CHAY|KHOI)|DAMPER|LOUVER|TIEU AM|\bFAN\b|GRILLE|DUCT|BU KHI|CHONG KHOI|\b(MFD|FSD|VCD|SMD|OBD|NRD)\b'),
    ('DEN', r'EXIT|SU CO|CHI DAN|THOAT NAN|EMERGENCY|CHIEU SANG'),
    ('LOA', r'\bLOA\b|AM THANH|AMPLI|MICRO|SPEAKER|PUBLIC ADDRESS'),
    ('BINH', r'BINH (BOT|CHUA CHAY|KHI|CO2|XE|TU DONG)|TIEU LENH|NOI QUY|PHA DO|EXTINGUISHER|DUNG CU|MAT NA|\bBINH\b.*KG'),
    ('CC', r'SPRINKLER|DAU PHUN|HONG|TRU (NUOC|CHUA|CAP)|\bVAN\b|BOM|CUON VOI|LANG PHUN|TIEP NUOC|VALVE|PUMP|HYDRANT|ONG (CHUA CHAY|CAP NUOC|THEP|NUOC|DUNG)|DRENCHER|MAN NUOC|DONG HO|LUU LUONG|CONG TAC (AP|DONG)|FOAM|BE NUOC|KHOP (NOI|MEM)|TU CHUA CHAY|HOP CHUA CHAY|Y LOC|RO HUT|BICH'),
    ('SET', r'CHONG SET|THU SET|KIM THU|TIEP DIA|NOI DAT|COC (DONG|DAT)'),
    ('DIEN', r'TU DIEN|MAY PHAT|APTOMAT|\bATS\b|\bMCCB?\b|CONTACTOR|DAY DIEN|CAP (DIEN|NGUON|CHONG CHAY)|O CAM|CONG TAC'),
    ('XD', r'CUA (CHONG|NGAN|CUON|THEP)|VACH|TUONG|CUA SO|MAN NGAN'))]
R_LOP = [('BC', r'BAO ?CHAY|ALARM|\bBC\b|[-_]FA\b|\bFA[-_]|DETECT|SMOKE ?DET|DAU ?BAO|CHUONG'), ('HK', r'GIO|DUCT|HVAC|HUT ?KHOI|TANG ?AP|FAN|QUAT|MVAC|EXH'), ('DEN', r'EXIT|SU ?CO|EMER'),
         ('KHI', r'FM ?200|NITO|[-_]CO2'), ('LOA', r'LOA\b|AM ?THANH|SPEAKER'), ('BINH', r'BINH ?(CHUA|BOT|CC)'), ('CC', r'CHUA ?CHAY|PCCC|SPRINK|FIRE|HYDRANT|CUU ?HOA|CHCH|[-_]SP\b|\bCC\b|BOM|PUMP|VAN\b|VALVE|FHC'),
         ('SET', r'CHONG ?SET|SET\b')]
R_LOP = [(k, re.compile(v)) for k, v in R_LOP]
R_TO = re.compile(r'^\W*(MAT BANG|SO DO|CHI TIET|MAT CAT|MAT DUNG|THUYET MINH|GHI CHU|BANG|KY HIEU|DANH MUC|MAT BANG|LAP DAT|NGUYEN LY)\b')


def he_cua(t, bo=HE):
    return next((k for k, r in bo if r.search(t)), '')


def doc(f):
    with gzip.open(f, 'rt', encoding='utf-8') as g:
        return json.load(g)


def phan_mot(f):
    """Một bản vẽ: (tóm tắt tệp, {vân tay: số liệu hình})."""
    j, ten = doc(f), Path(f).name[:-8]
    khoi, lop = j['khoi'], [l[0] for l in j['lop']]
    chu = collections.defaultdict(list)  # theo trang, xếp theo y
    to = collections.Counter()
    dem_he = collections.Counter()
    for x, y, h, goc, lo, sp, t in j['chu']:
        k = khong_dau(t)
        if len(k) >= 4:
            chu[sp].append((y, x, h, k, t))
            dem_he[he_cua(k)] += 1
            if len(k) < 100 and R_TO.search(k):
                to[re.sub(r'\s+', ' ', t).strip()] += 1
    for v in chu.values():
        v.sort()
    import bisect
    hinh = {}
    for c in j['chen']:
        b, x, y, sx, sy, goc, lo, sp, sau, ve = c[:10]
        k = khoi[ve if ve >= 0 else b]
        if not k[8]:
            continue
        g = math.radians(goc)
        dx, dy = (k[4] / 2 - k[6]) * sx, (k[5] / 2 - k[7]) * sy
        cx, cy = x + dx * math.cos(g) - dy * math.sin(g), y + dx * math.sin(g) + dy * math.cos(g)
        w, h = k[4] * abs(sx), k[5] * abs(sy)
        if round(abs(goc)) % 180 == 90:
            w, h = h, w
        e = hinh.setdefault(k[8], {'n': 0, 'ten': {}, 'lop': {}, 'chu_thich': {}, 'w': {}, 'dong': {}, 'att': {}, 'so': k[2], 'chu': k[10]})
        e['n'] += 1
        for o, v in (('ten', khoi[b][0]), ('lop', lop[lo]), ('w', f'{w:.4g}x{h:.4g}')):
            e[o][v] = e[o].get(v, 0) + 1
        if khoi[b][1] & 1:
            e['dong'][khoi[b][0]] = khoi[b][11]
        for t in k[9]:
            e['att'][t.split('=')[0]] = t
        # chú thích: chữ gần nhất bên phải, cùng hàng với tâm ký hiệu
        ds, tot = chu.get(sp, []), None
        i = bisect.bisect_left(ds, (cy - max(h, 1e-9),))
        while i < len(ds) and ds[i][0] <= cy + h:
            ty, tx, th, tk, t = ds[i]
            i += 1
            cach = tx - (cx + w / 2)
            if abs(ty - cy) <= max(0.55 * h, 1.2 * th) and -0.1 * w <= cach <= 25 * th and h <= 14 * th and w <= 30 * th and len(tk) >= 6 and (tot is None or cach < tot[0]):
                tot = (cach, tk, t)
        if tot and he_cua(tot[1]) and len(tot[1]) < 140:
            e['chu_thich'][tot[2]] = e['chu_thich'].get(tot[2], 0) + 1
    lp = collections.Counter(he_cua(khong_dau(l)) or he_cua(khong_dau(l), R_LOP) for l in lop)
    return {'ma': ten, 'dv': j['dv'], 'dem': j['dem'], 'trang': j['trang'], 'to': [t for t, _ in to.most_common(60)], 'he_chu': {k: v for k, v in dem_he.items() if k}, 'he_lop': {k: v for k, v in lp.items() if k},
            'xref': [k[12] for k in khoi if k[12]][:20], 'khoi': len(khoi), 'chen': len(j['chen']), 'chu': len(j['chu'])}, hinh


def ghi(ten, d):
    (W / ten).write_text(json.dumps(d, ensure_ascii=False, separators=(',', ':')), encoding='utf-8')


def cong(a, b):
    for k, v in b.items():
        a[k] = a.get(k, 0) + v


def phan_tich():
    tep, hinh = [], {}
    with cf.ProcessPoolExecutor(4) as ex:
        for t, h in ex.map(phan_mot, sorted(map(str, (W / 'boc').glob('*.json.gz'))), chunksize=8):
            tep.append(t)
            ct = t['ma'].rsplit('_', 1)[0]
            for v, e in h.items():
                g = hinh.setdefault(v, {'n': 0, 'ct': {}, 'tep': {}, 'ten': {}, 'lop': {}, 'chu_thich': {}, 'w': {}, 'dong': {}, 'att': {}, 'so': e['so'], 'chu': e['chu']})
                g['n'] += e['n']
                cong(g['ct'], {ct: e['n']})
                cong(g['tep'], {t['ma']: e['n']})
                for o in ('ten', 'lop', 'chu_thich', 'w'):
                    cong(g[o], e[o])
                g['dong'].update(e['dong'])
                g['att'].update(e['att'])
    for g in hinh.values():
        for o in ('ten', 'lop', 'chu_thich', 'w', 'tep'):
            g[o] = dict(sorted(g[o].items(), key=lambda x: -x[1])[:12])
        d = collections.Counter()
        for t, n in g['chu_thich'].items():
            d[he_cua(khong_dau(t))] += 5 * n
        for t, n in list(g['ten'].items())[:3]:
            d[he_cua(khong_dau(t)) or he_cua(khong_dau(t), R_LOP)] += min(n, 5)
        for t, n in list(g['lop'].items())[:3]:
            d[he_cua(khong_dau(t)) or he_cua(khong_dau(t), R_LOP)] += min(n, 3)
        d.pop('', None)
        g['he'] = d.most_common(1)[0][0] if d else ''
    ghi('tep.json', tep)
    ghi('hinh.json', hinh)
    nhom = gop(hinh)
    ghi('nhom.json', nhom)
    print(len(tep), 'bản vẽ,', len(hinh), 'hình có chèn,', sum(1 for g in hinh.values() if g['chu_thich']), 'hình có chú thích,', len(nhom), 'nhóm hình theo hệ')
    print(collections.Counter(n['he'] for n in nhom).most_common())


def gop(hinh):
    """Gộp hình gần giống nhau trong cùng một hệ: mực 20x20 đã làm mờ, cos >= 0,94, chữ trong hình như nhau."""
    import numpy as np
    from PIL import Image, ImageFilter
    ds = [v for v, g in hinh.items() if g['he'] and (g['chu_thich'] or g['n'] >= 2 or len(g['ct']) > 1)]
    ds.sort(key=lambda v: (-len(hinh[v]['ct']), -len(hinh[v]['chu_thich']), -hinh[v]['n']))

    def muc(v):
        im = Image.open(W / 'anh' / f'{v}.png').convert('L').filter(ImageFilter.GaussianBlur(3)).resize((20, 20), Image.BOX)
        a = 255 - np.asarray(im, dtype=np.float32).ravel()
        return a / (np.linalg.norm(a) + 1e-6)

    with cf.ThreadPoolExecutor(4) as ex:
        A = np.stack(list(ex.map(muc, ds)))
    khoa = [(hinh[v]['he'], ' '.join(sorted(khong_dau(t) for t in hinh[v]['chu'] if len(t) < 6))) for v in ds]
    theo = collections.defaultdict(list)
    for i, k in enumerate(khoa):
        theo[k].append(i)
    nhom = []
    for (he, _), ii in theo.items():
        dai, tv = [], []
        for i in ii:  # đại diện trước là hình gặp ở nhiều công trình nhất
            if dai:
                c = A[dai] @ A[i]
                m = int(c.argmax())
                if c[m] >= 0.94:
                    tv[m].append(i)
                    continue
            dai.append(i)
            tv.append([i])
        for t in tv:
            g = [hinh[ds[i]] for i in t]
            n = {'he': he, 'van': ds[t[0]], 'giong': [ds[i] for i in t[1:]], 'n': sum(x['n'] for x in g), 'ct': sorted({c for x in g for c in x['ct']})}
            for o in ('ten', 'chu_thich', 'lop'):
                c = {}
                for x in g:
                    cong(c, x[o])
                n[o] = dict(sorted(c.items(), key=lambda x: -x[1])[:10])
            n['dong'] = {k: v for x in g for k, v in x['dong'].items()}
            nhom.append(n)
    nhom.sort(key=lambda n: (n['he'], -(len(n['ct']) + 2 * min(5, sum(n['chu_thich'].values()))), -n['n']))
    for i, n in enumerate(nhom):
        n['so'] = i
    return nhom


def bang(he, toi_da=480, moi=60):
    from PIL import Image, ImageDraw, ImageFont
    nhom = [n for n in json.loads((W / 'nhom.json').read_text(encoding='utf-8')) if n['he'] == he][:toi_da]
    f, f2 = ImageFont.truetype('arialbd.ttf', 12), ImageFont.truetype('arial.ttf', 11)
    (W / 'to').mkdir(exist_ok=True)
    for t in range(0, len(nhom), moi):
        ds = nhom[t:t + moi]
        im = Image.new('RGB', (10 * 160, (len(ds) + 9) // 10 * 190), 'white')
        d = ImageDraw.Draw(im)
        for i, n in enumerate(ds):
            x, y = i % 10 * 160, i // 10 * 190
            im.paste(Image.open(W / 'anh' / f"{n['van']}.png").convert('RGB').resize((132, 132)), (x + 14, y + 16))
            d.rectangle((x, y, x + 159, y + 189), outline='#ccc')
            d.text((x + 3, y + 2), f"{n['so']}", fill='#c00', font=f)
            d.text((x + 50, y + 2), f"{len(n['ct'])} CT, {n['n']} lần" + (' ĐỘNG' if n['dong'] else ''), fill='#555', font=f2)
            ct = next(iter(n['chu_thich']), '')
            d.text((x + 3, y + 149), ct[:26], fill='#004', font=f2)
            d.text((x + 3, y + 161), ct[26:52], fill='#004', font=f2)
            d.text((x + 3, y + 175), next(iter(n['ten']))[:26], fill='#777', font=f2)
        im.save(W / 'to' / f'bang_{he}_{t // moi}.png')
    print(he, len(nhom), 'nhóm,', (len(nhom) + moi - 1) // moi, 'bảng hình ở', W / 'to')


if __name__ == '__main__':
    lenh = sys.argv[1] if len(sys.argv) > 1 else ''
    if lenh == 'chep':
        chep(set(sys.argv[2:]))
    elif lenh == 'phan_tich':
        phan_tich()
    elif lenh == 'bang':
        bang(sys.argv[2], *map(int, sys.argv[3:4]))
    else:
        sys.exit(__doc__)
