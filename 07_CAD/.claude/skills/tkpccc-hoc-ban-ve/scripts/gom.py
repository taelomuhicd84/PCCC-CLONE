"""Gom kết quả bóc của bộ bản vẽ mẫu. Thư mục làm việc: C:/TKPCCC_THU/hocmau (biến HM_THU_MUC).
python -I -X utf8 gom.py ds [mã...]     ghi ds.txt (mã|tệp gốc): các DWG khác nhau (bỏ bản trùng mã băm), từ nhỏ tới lớn
python -I -X utf8 gom.py phan_tich      đọc boc/*.json.gz (4 tiến trình): tep.json (mỗi bản vẽ: hệ, tên tờ), hinh.json (mỗi hình block: tên, chú thích
                                        đọc ở bảng ký hiệu, số công trình), nhom.json (gộp hình gần giống nhau)
python -I -X utf8 gom.py bang <hệ> [n]  in bảng hình to/bang_<hệ>_<i>.png, mỗi ô: số nhóm, chú thích hay gặp nhất, số công trình
python -I -X utf8 gom.py tim <regex> [hệ]  nhóm có chú thích, tên block khớp (chữ hoa không dấu), nhiều công trình đứng trước
python -I -X utf8 gom.py xem <số>... [-o tệp.png]  in đủ số liệu từng nhóm và một ảnh phóng to các nhóm đó (mặc định to/xem.png)
python -X utf8 gom.py to <regex tên tờ> [regex đếm]  tìm tờ bản vẽ theo tên (chữ hoa không dấu), xếp theo số dòng chữ khớp regex đếm: to_tim.json
python -X utf8 gom.py kc <loai.json>     đo trên các tờ mặt bằng: khoảng cách tới thiết bị gần nhất của từng loại {loại: regex chú thích}; toạ độ (m) ở bo_tri.json
python -I -X utf8 gom.py goc <số>...    ghi to.txt: vùng bảng ký hiệu gốc có hình đó (tối đa 3 bản vẽ mỗi nhóm); rồi boc.ps1 -Lenh HM_ANH ra to/goc_<số>_<i>.png
python -X utf8 gom.py nap <chọn.json> <ra.json>  [{ma, van: [vân tay...]}] ⇒ danh sách cho lệnh PCCC_NAPBLOCK: tệp gốc, tên block, cỡ bằng hình của mã trong hinh_bc.json; tên <mã>_M1, _M2...
"""
import bisect
import collections
import concurrent.futures as cf
import gzip
import json
import math
import os
import re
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


def lap_ds(chon):
    W.mkdir(parents=True, exist_ok=True)
    ds = sorted((a for a, _ in khac_nhau() if not chon or ma(a) in chon), key=lambda m: m['co'])
    (W / 'ds.txt').write_text(''.join(f"{ma(m)}|{GOC / m['tep']}\n" for m in ds), encoding='utf-8')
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


R_KHUNG_TEN = re.compile(r'^\W*(DIA CHI|DIA DIEM|CONG TRINH|HANG MUC|CHU DAU TU|DU AN|TEN BAN VE)\b.{0,12}:|\b(PHUONG|QUAN|HUYEN|TP\.?) .*\b(TP|TINH|PHUONG|QUAN)\b')  # dòng khung tên, không phải chú thích ký hiệu


def he_cua(t, bo=HE):
    return next((k for k, r in bo if r.search(t)), '')


def doc(f):
    with gzip.open(f, 'rt', encoding='utf-8') as g:
        return json.load(g)


def canh(c, k, chu):
    """Một lần chèn c của khối k: tâm, rộng, cao thật; và dòng chú thích PCCC gần nhất bên phải cùng hàng (có thì đó là ký hiệu nằm trong bảng ký hiệu)."""
    x, y, sx, sy, goc, sp = c[1], c[2], c[3], c[4], c[5], c[7]
    g = math.radians(goc)
    dx, dy = (k[4] / 2 - k[6]) * sx, (k[5] / 2 - k[7]) * sy
    cx, cy = x + dx * math.cos(g) - dy * math.sin(g), y + dx * math.sin(g) + dy * math.cos(g)
    w, h = k[4] * abs(sx), k[5] * abs(sy)
    if round(abs(goc)) % 180 == 90:
        w, h = h, w
    ds, tot = chu.get(sp, []), None
    i = bisect.bisect_left(ds, (cy - max(h, 1e-9),))
    while i < len(ds) and ds[i][0] <= cy + h:
        ty, tx, th, tk, t = ds[i]
        i += 1
        cach = tx - (cx + w / 2)
        if abs(ty - cy) <= max(0.55 * h, 1.2 * th) and -0.1 * w <= cach <= 25 * th and h <= 14 * th and w <= 30 * th and len(tk) >= 6 and (tot is None or cach < tot[0]):
            tot = (cach, tk, t, tx, th)
    if tot and not (he_cua(tot[1]) and len(tot[1]) < 140 and not R_KHUNG_TEN.search(tot[1])):
        tot = None
    return cx, cy, w, h, tot


def chu_theo_trang(j):
    chu = collections.defaultdict(list)
    for x, y, h, goc, lo, sp, t in j['chu']:
        k = khong_dau(t)
        if len(k) >= 4:
            chu[sp].append((y, x, h, k, t))
    for v in chu.values():
        v.sort()
    return chu


def phan_mot(f):
    """Một bản vẽ: (tóm tắt tệp, {vân tay: số liệu hình})."""
    j, ten = doc(f), Path(f).name[:-8]
    khoi, lop = j['khoi'], [l[0] for l in j['lop']]
    chu = chu_theo_trang(j)
    to = collections.Counter()
    dem_he = collections.Counter()
    for v in chu.values():
        for _, _, _, k, t in v:
            dem_he[he_cua(k)] += 1
            if len(k) < 100 and R_TO.search(k):
                to[re.sub(r'\s+', ' ', t).strip()] += 1
    hinh = {}
    for c in j['chen']:
        b, lo, sp, ve = c[0], c[6], c[7], c[9]
        k = khoi[ve if ve >= 0 else b]
        if not k[8]:
            continue
        cx, cy, w, h, tot = canh(c, k, chu)
        e = hinh.setdefault(k[8], {'n': 0, 'ten': {}, 'lop': {}, 'chu_thich': {}, 'w': {}, 'dong': {}, 'att': {}, 'cho': {}, 'so': k[2], 'chu': k[10]})
        e['n'] += 1
        for o, v in (('ten', khoi[b][0]), ('lop', lop[lo]), ('w', f'{w:.4g}x{h:.4g}')):
            e[o][v] = e[o].get(v, 0) + 1
        if khoi[b][1] & 1:
            e['dong'][khoi[b][0]] = khoi[b][11]
        for t in k[9]:
            e['att'][t.split('=')[0]] = t
        if tot:
            e['chu_thich'][tot[2]] = e['chu_thich'].get(tot[2], 0) + 1
            cu = 4 * max(h, 2 * tot[4])  # vùng quanh dòng đó của bảng ký hiệu: 4 hàng trên, 4 hàng dưới
            e['cho'].setdefault(tot[2], [cx - 1.5 * w, cy - cu, tot[3] + 0.9 * min(70, len(tot[2])) * tot[4], cy + cu, sp])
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
    with cf.ProcessPoolExecutor(int(os.environ.get("HM_LUONG", 4))) as ex:
        for t, h in ex.map(phan_mot, sorted(map(str, (W / 'boc').glob('*.json.gz'))), chunksize=8):
            tep.append(t)
            ct = t['ma'].rsplit('_', 1)[0]
            for v, e in h.items():
                g = hinh.setdefault(v, {'n': 0, 'ct': {}, 'tep': {}, 'ten': {}, 'lop': {}, 'chu_thich': {}, 'w': {}, 'dong': {}, 'att': {}, 'cho': {}, 'so': e['so'], 'chu': e['chu']})
                g['n'] += e['n']
                cong(g['ct'], {ct: e['n']})
                cong(g['tep'], {t['ma']: e['n']})
                for o in ('ten', 'lop', 'chu_thich', 'w'):
                    cong(g[o], e[o])
                g['dong'].update(e['dong'])
                g['att'].update(e['att'])
                for ct_, o_ in e['cho'].items():
                    g['cho'].setdefault(ct_, [t['ma']] + o_)
    for g in hinh.values():
        for o in ('ten', 'lop', 'chu_thich', 'w', 'tep'):
            g[o] = dict(sorted(g[o].items(), key=lambda x: -x[1])[:12])
        g['cho'] = {k: v for k, v in g['cho'].items() if k in g['chu_thich']}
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


def doc_nhom():
    return json.loads((W / 'nhom.json').read_text(encoding='utf-8'))


def tim(mau, he=''):
    r = re.compile(mau)
    for n in sorted(doc_nhom(), key=lambda n: -len(n['ct'])):
        ct = [(t, k) for t, k in n['chu_thich'].items() if r.search(khong_dau(t))]
        ten = [t for t in n['ten'] if r.search(khong_dau(t))]
        if (ct or ten) and he in ('', n['he']):
            print(f"{n['so']} {n['he']} {len(n['ct'])}CT {n['n']}lần{' ĐỘNG' if n['dong'] else ''} | {'; '.join(f'{t[:70]} x{k}' for t, k in ct[:4])} | {', '.join(ten[:3])[:60]}")


def xem(so, ra):
    from PIL import Image, ImageDraw, ImageFont
    nhom = {n['so']: n for n in doc_nhom()}
    hinh = json.loads((W / 'hinh.json').read_text(encoding='utf-8'))
    f, o = ImageFont.truetype('arialbd.ttf', 20), 300
    im = Image.new('RGB', (min(4, len(so)) * o, (len(so) + 3) // 4 * (o + 24)), 'white')
    d = ImageDraw.Draw(im)
    for i, s in enumerate(so):
        n, h = nhom[s], hinh[nhom[s]['van']]
        x, y = i % 4 * o, i // 4 * (o + 24)
        im.paste(Image.open(W / 'anh' / f"{n['van']}.png").convert('RGB').resize((o - 8, o - 8)), (x + 4, y + 24))
        d.rectangle((x, y, x + o - 1, y + o + 23), outline='#ccc')
        d.text((x + 6, y + 1), str(s), fill='#c00', font=f)
        print(json.dumps({'so': s, 'he': n['he'], 'van': n['van'], 'ct': len(n['ct']), 'lan': n['n'], 'chu_thich': n['chu_thich'], 'ten': list(n['ten'])[:5], 'lop': list(n['lop'])[:4],
                          'chu_trong_hinh': h['chu'], 'co_chen': list(h['w'])[:3], 'net': h['so'], 'dong': n['dong'], 'att': h['att'], 'tep': list(h['tep'])[:3]}, ensure_ascii=False))
    im.save(ra)
    print('ảnh:', ra)


def goc(so):
    nhom = {n['so']: n for n in doc_nhom()}
    hinh = json.loads((W / 'hinh.json').read_text(encoding='utf-8'))
    dong = []
    for s in so:
        cho, thay = [], set()
        for v in [nhom[s]['van']] + nhom[s]['giong']:
            for t, c in sorted(hinh[v]['cho'].items(), key=lambda x: -hinh[v]['chu_thich'].get(x[0], 0)):
                ct = c[0].rsplit('_', 1)[0]
                if ct not in thay:  # mỗi công trình một bản
                    thay.add(ct)
                    cho.append((t, c))
        for i, (t, c) in enumerate(cho[:3]):
            ra = W / 'to' / f'goc_{s}_{i}.png'
            dong.append('|'.join([c[0]] + [f'{x:.3f}' for x in c[1:5]] + ['1000', str(ra).replace('/', '\\'), str(c[5])]))
            print(s, ra.name, c[0], t[:80])
    (W / 'to.txt').write_text(chr(10).join(dong) + chr(10), encoding='utf-8')


def to_mot(v):
    """Các tờ của một bản vẽ có tên khớp: khung tỉ lệ khổ A nhỏ nhất chứa dòng tên."""
    f, mau, dem = v
    j, r, rd, ra = doc(f), re.compile(mau), re.compile(dem), {}
    chu = [(c[0], c[1], c[2], c[5], khong_dau(c[6]), c[6]) for c in j['chu']]
    kh = [k for k in j['khung'] if k[3] > k[1] and 1.3 < (k[2] - k[0]) / (k[3] - k[1]) < 1.52]
    for x, y, h, sp, k, t in chu:
        if len(k) < 100 and r.search(k):
            o = min((k_ for k_ in kh if k_[4] == sp and k_[0] < x < k_[2] and k_[1] < y < k_[3] and k_[2] - k_[0] > 60 * h), key=lambda k_: k_[2] - k_[0], default=None)
            if o:
                ra.setdefault(tuple(o), []).append(re.sub(r'\s+', ' ', t).strip()[:80])
    ds = []
    for o, ten in ra.items():
        trong = [c for c in chu if c[3] == o[4] and o[0] < c[0] < o[2] and o[1] < c[1] < o[3]]
        ds.append({'ma': Path(f).name[:-8], 'o': list(o), 'ten': list(dict.fromkeys(ten))[:4], 'chu': len(trong), 'khop': sum(1 for c in trong if rd.search(c[4])),
                   'chen': sum(1 for c in j['chen'] if c[7] == o[4] and o[0] < c[1] < o[2] and o[1] < c[2] < o[3])})
    return ds


def to(mau, dem='.'):
    with cf.ProcessPoolExecutor(int(os.environ.get('HM_LUONG', 4))) as ex:
        ds = [d for r in ex.map(to_mot, [(str(f), mau, dem) for f in sorted((W / 'boc').glob('*.json.gz'))], chunksize=8) for d in r]
    ds.sort(key=lambda d: (-d['khop'], -d['chu']))
    ghi('to_tim.json', ds)
    print(len(ds), 'tờ ở', len({d['ma'].rsplit('_', 1)[0] for d in ds}), 'công trình, ghi to_tim.json')
    for i, d in enumerate(ds[:60]):
        print(i, d['ma'], f"khớp {d['khop']}, chữ {d['chu']}, block {d['chen']}", '|', '; '.join(d['ten'])[:110])


R_MB = re.compile(r'MAT BANG')


def loai_cua(hinh, mau):
    """{vân tay: tên loại}: loại khớp nhiều nhất trong chú thích của hình đó; không có chú thích thì theo tên block."""
    bo = [(k, re.compile(v)) for k, v in mau.items()]
    ra = {}
    for v, h in hinh.items():
        d = collections.Counter()
        for t, n in (h['chu_thich'] or h['ten']).items():
            k = khong_dau(t)
            d[next((ten for ten, r in bo if r.search(k)), '')] += n
        if d and d.most_common(1)[0][0]:
            ra[v] = d.most_common(1)[0][0]
    return ra


def kc_mot(v):
    f, lo = v
    j = doc(f)
    chu, kh = chu_theo_trang(j), [k for k in j['khung'] if k[3] > k[1] and 1.3 < (k[2] - k[0]) / (k[3] - k[1]) < 1.52]
    ten = [(c[0], c[1], c[5], khong_dau(c[6])) for c in j['chu'] if R_MB.search(khong_dau(c[6])) and len(c[6]) < 100]
    to = []
    for o in kh:
        t = [k for x, y, sp, k in ten if sp == o[4] and o[0] < x < o[2] and o[1] < y < o[3]]
        # INSUNITS hay khai sai (inch mà vẽ mm): lấy đơn vị nào cho bề rộng tờ hợp lẽ, 15 tới 500 m
        dv = next((d for d in (0.001, 1.0, 0.01, 0.0254) if 15 <= (o[2] - o[0]) * d <= 500), None)
        if t and dv:
            to.append((o, t[0], dv))
    to.sort(key=lambda x: x[0][2] - x[0][0])
    theo = collections.defaultdict(lambda: collections.defaultdict(set))
    for c in j['chen']:
        k = j['khoi'][c[9] if c[9] >= 0 else c[0]]
        l = lo.get(k[8])
        if l:
            o = next((i for i, (o, _, _) in enumerate(to) if o[4] == c[7] and o[0] < c[1] < o[2] and o[1] < c[2] < o[3]), None)
            if o is not None:
                cx, cy, _, _, tot = canh(c, k, chu)
                if not tot:
                    theo[o][l].add((round(cx * to[o][2], 2), round(cy * to[o][2], 2)))
    return Path(f).name[:-8], [{'to': to[o][1][:90], 'o': list(to[o][0]), 'rong': round((to[o][0][2] - to[o][0][0]) * to[o][2], 1), 'tb': {l: sorted(p) for l, p in d.items()}} for o, d in theo.items()]


def kc(tep):
    """tep: JSON {loại: regex chữ hoa không dấu}. Mỗi tờ mặt bằng: từ từng thiết bị tới cái gần nhất của mỗi loại, mét."""
    mau = json.loads(Path(tep).read_text(encoding='utf-8'))
    lo = loai_cua(json.loads((W / 'hinh.json').read_text(encoding='utf-8')), mau)
    with cf.ProcessPoolExecutor(int(os.environ.get('HM_LUONG', 4))) as ex:
        ds = {m: t for m, t in ex.map(kc_mot, [(str(f), lo) for f in sorted((W / 'boc').glob('*.json.gz'))], chunksize=8) if t}
    ghi('bo_tri.json', ds)
    so = collections.defaultdict(lambda: collections.defaultdict(list))
    for m, t in ds.items():
        for o in t:
            for a, pa in o['tb'].items():
                if len(pa) > 400:  # hình dùng chung cho nền
                    continue
                for b, pb in o['tb'].items():
                    for p in pa:
                        g = min((math.dist(p, q) for q in pb if q != p or a != b), default=None)
                        if g is not None:
                            so[a, b][m.rsplit('_', 1)[0]].append(g)
    for (a, b), ct in sorted(so.items()):
        v = sorted(x[len(x) // 2] for x in map(sorted, ct.values()))  # mỗi công trình một trung vị, khỏi bị công trình lớn lấn át
        if len(v) >= 2:
            print(f"{a} -> {b} gần nhất: {len(v)} CT, {sum(map(len, ct.values()))} cặp; trung vị từng CT (m): {', '.join(f'{x:.1f}' for x in v[:24])}")


def canh_dai(hinh):
    """Cạnh dài (mm) của hình trong hinh_bc.json."""
    p = [q for e in hinh for q in e.get('pl') or e.get('to') or ([[e['c'][0] + k * e['c'][2], e['c'][1] + k * e['c'][2]] for k in (1, -1)] if 'c' in e else [])]
    return round(max(max(v) - min(v) for v in zip(*p)))


def nap(chon, ra):
    """Mỗi vân tay lấy ở bản vẽ nhỏ nhất có block đó (bỏ block vô danh, Xref)."""
    hinh = json.loads((W / 'hinh.json').read_text(encoding='utf-8'))
    goc = dict(d.split('|', 1) for d in (W / 'ds.txt').read_text(encoding='utf-8').splitlines() if d)
    mau = json.loads((GOC.parents[2] / '15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json').read_text(encoding='utf-8-sig'))['hinh']
    muc, dem = [], collections.Counter()
    for m in json.loads(Path(chon).read_text(encoding='utf-8')):
        for v in m['van']:
            for t in sorted(hinh.get(v, {}).get('tep', ()), key=lambda t: os.path.getsize(goc[t])):
                k = next((k for k in doc(W / f'boc/{t}.json.gz')['khoi'] if k[8] == v and not k[1] & 2 and k[4] and k[5]), None)
                if k:
                    break
            else:
                print(m['ma'], v, 'không có block có tên')
                continue
            dem[m['ma']] += 1
            co = {'tl': 1} if k[1] & 1 else {'rong' if k[4] >= k[5] else 'cao': canh_dai(mau[m['ma']])}  # block động: lệnh nạp chỉ nhận tỉ lệ 1
            muc.append({'tep': goc[t], 'khoi': k[0], 'ten': f"{m['ma']}_M{dem[m['ma']]}", 'ma': m['ma'], 'van': v, **co, 'goc': 'giua'})
    Path(ra).write_text(json.dumps({'muc': muc}, ensure_ascii=False, indent=1), encoding='utf-8')
    print(len(muc), 'block của', len(dem), 'mã, ghi', ra)


if __name__ == '__main__':
    lenh = sys.argv[1] if len(sys.argv) > 1 else ''
    if lenh == 'ds':
        lap_ds(set(sys.argv[2:]))
    elif lenh == 'phan_tich':
        phan_tich()
    elif lenh == 'bang':
        bang(sys.argv[2], *map(int, sys.argv[3:4]))
    elif lenh == 'tim':
        tim(*sys.argv[2:4])
    elif lenh == 'to':
        to(*sys.argv[2:4])
    elif lenh == 'kc':
        kc(sys.argv[2])
    elif lenh == 'nap':
        nap(*sys.argv[2:4])
    elif lenh == 'goc':
        goc([int(a) for a in sys.argv[2:]])
    elif lenh == 'xem':
        i = sys.argv.index('-o') if '-o' in sys.argv else len(sys.argv)
        xem([int(a) for a in sys.argv[2:i]], sys.argv[i + 1] if i < len(sys.argv) else str(W / 'to/xem.png'))
    else:
        sys.exit(__doc__)
