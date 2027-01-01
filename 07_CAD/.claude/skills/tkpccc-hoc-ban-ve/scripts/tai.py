"""Tải bản vẽ mẫu từ link OneDrive chia sẻ về 07_CAD/03_DU_LIEU_VE/mau/file_cad_mau/ (bị chặn khỏi git). Chạy lại được.
Link để ở dòng đầu file_cad_mau/nguon.txt; PDF muốn lấy thêm thì ghi đường dẫn (cột `duong` của cay.json) vào file_cad_mau/pdf_can.txt.
Hai tệp đó có tên công trình của khách: không ghi vào tệp nào được commit.

python -I -X utf8 tai.py liet_ke      đọc cây OneDrive, ghi cay.json (mọi tệp) và muc_luc.json (tệp cần lấy)
python -I -X utf8 tai.py tai [n]      tải phần còn thiếu, 6 luồng; n: chỉ n tệp đầu để thử
python -I -X utf8 tai.py kiem         đủ số tệp, đúng dung lượng, đúng đầu tệp DWG; đếm tệp trùng
"""
import concurrent.futures as cf
import hashlib
import json
import os
import re
import sys
import threading
import time
import urllib.parse as u
from pathlib import Path

import requests

GOC = Path(__file__).resolve().parents[4] / '03_DU_LIEU_VE/mau/file_cad_mau'
CAY, MUC_LUC = GOC / 'cay.json', GOC / 'muc_luc.json'
NEN = ('.rar', '.zip', '.7z')


class Nguon:
    """Phiên HTTP giữ cookie của link chia sẻ; hết hạn thì mở lại link."""

    def __init__(self):
        self.khoa = threading.Lock()
        self.luot = 0
        self.mo(0)

    def mo(self, luot):
        with self.khoa:
            if luot != self.luot:  # luồng khác vừa mở lại rồi
                return
            s = requests.Session()
            s.headers['User-Agent'] = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)'
            s.mount('https://', requests.adapters.HTTPAdapter(pool_maxsize=16))
            r = s.get((GOC / 'nguon.txt').read_text(encoding='utf-8').split()[0], timeout=60)
            r.raise_for_status()
            self.goc = u.parse_qs(u.urlsplit(r.url).query)['spopath'][0]
            self.site = f"https://{u.urlsplit(r.url).netloc}{'/'.join(self.goc.split('/')[:3])}"
            self.s, self.luot = s, self.luot + 1

    def lay(self, duong, **kw):
        for lan in range(6):
            luot = self.luot
            try:
                r = self.s.get(self.site + duong, timeout=120, **kw)
                if r.ok:
                    return r
                loi = f'HTTP {r.status_code}'
                cho = int(r.headers.get('Retry-After') or 0)
                if r.status_code == 404:
                    break
                if r.status_code in (401, 403):
                    self.mo(luot)
            except requests.RequestException as e:
                loi, cho = str(e)[:200], 0
            time.sleep(max(cho, 2 ** lan))
        raise RuntimeError(loi)

    def thu_muc(self, duong):
        p = u.quote(duong.replace("'", "''"))
        r = self.lay(f"/_api/web/GetFolderByServerRelativePath(decodedurl=@p)?@p='{p}'&$expand=Folders,Files",
                     headers={'Accept': 'application/json;odata=nometadata'})
        j = r.json()
        return [f['ServerRelativeUrl'] for f in j['Folders']], [(f['ServerRelativeUrl'], int(f['Length']), f['UniqueId']) for f in j['Files']]


def trong_pham_vi(duong):
    """Người dùng chốt 01/01/2027: chỉ 5 nhóm 02 Karaoke, 04 Phòng khám, 07 Nhà xưởng (thư mục con từ số 50), 08 Cơ sở lưu trú, 10 Trường học."""
    p = duong.split('/')
    if p[0][:3] not in ('02.', '04.', '07.', '08.', '10.'):
        return False
    if p[0].startswith('07.'):
        m = re.match(r'\s*(\d+)', p[1])
        return bool(m) and int(m[1]) >= 50
    return True


def ma_cong_trinh(ten, da_dung):
    """'52. Nhà máy ABC' -> '052'; trùng số hoặc không có số thì thêm chữ cái cho khác nhau."""
    m = re.match(r'\s*(\d+)', ten)
    goc = f'{int(m[1]):03d}' if m else '000'
    for duoi in [''] + [chr(c) for c in range(98, 123)]:
        if goc + duoi not in da_dung:
            return goc + duoi
    raise ValueError(ten)


def chon(tep):
    """Tệp cần lấy: mọi DWG trong phạm vi; gói nén chỉ ở công trình không có DWG rời; PDF có tên trong pdf_can.txt."""
    f = GOC / 'pdf_can.txt'
    them = set(f.read_text(encoding='utf-8').splitlines()) if f.exists() else set()
    trong = [t for t in tep if trong_pham_vi(t['duong'])]
    ct = lambda t: tuple(t['duong'].split('/')[:2])
    co_dwg = {ct(t) for t in trong if t['duong'].lower().endswith('.dwg')}
    return [t for t in trong if t['duong'].lower().endswith('.dwg') or (t['duong'].lower().endswith(NEN) and ct(t) not in co_dwg) or t['duong'] in them]


def liet_ke():
    ng = Nguon()
    tep, cho, so_tm = [], [ng.goc], 0
    with cf.ThreadPoolExecutor(8) as ex:
        while cho:
            lop, cho = cho, []
            for con, files in ex.map(ng.thu_muc, lop):
                so_tm += 1
                cho += con
                tep += [{'duong': d[len(ng.goc) + 1:], 'co': co, 'id': i} for d, co, i in files]
    tep.sort(key=lambda t: t['duong'])
    CAY.write_text(json.dumps(tep, ensure_ascii=False, indent=0), encoding='utf-8')
    cu = {m['id']: m for m in doc_muc_luc()} if MUC_LUC.exists() else {}
    ma, dem, ds = {}, {}, []
    for m in cu.values():  # giữ số đã cấp để tệp đã tải không đổi chỗ
        p = m['duong'].split('/')
        n, c, s = m['tep'].split('/')
        ma[(p[0], p[1])] = (n, c)
        dem[(n, c)] = max(dem.get((n, c), 0), int(s.split('.')[0]))
    for t in chon(tep):
        if t['id'] in cu and cu[t['id']]['co'] == t['co']:
            ds.append({**cu[t['id']], 'duong': t['duong']})
            continue
        p = t['duong'].split('/')
        khoa = (p[0], p[1] if len(p) > 2 else '')
        if khoa not in ma:
            n = re.match(r'\d+', p[0])[0]
            ma[khoa] = (n, ma_cong_trinh(khoa[1], {c for a, c in ma.values() if a == n}))
        nc = ma[khoa]
        dem[nc] = dem.get(nc, 0) + 1
        ds.append({**t, 'tep': f'{nc[0]}/{nc[1]}/{dem[nc]:03d}{os.path.splitext(t["duong"])[1].lower()}'})
    ghi_muc_luc(ds)
    dwg = [m for m in ds if m['tep'].endswith('.dwg')]
    print(f'{so_tm} thư mục, {len(tep)} tệp; cần lấy {len(dwg)} DWG {sum(m["co"] for m in dwg) / 1e9:.2f} GB, '
          f'{len(ds) - len(dwg)} gói nén, PDF {sum(m["co"] for m in ds if m not in dwg) / 1e9:.2f} GB')


def doc_muc_luc():
    return json.loads(MUC_LUC.read_text(encoding='utf-8'))


def ghi_muc_luc(ds):
    tam = MUC_LUC.with_suffix('.tam')
    tam.write_text(json.dumps(ds, ensure_ascii=False, indent=0), encoding='utf-8')
    os.replace(tam, MUC_LUC)


def xong(m):
    f = GOC / m['tep']
    return 'bam' in m and f.exists() and f.stat().st_size == m['co']


def tai(n=None):
    ds = doc_muc_luc()
    can = [m for m in ds if not xong(m)][:n]
    ng, t0, khoa, dong = Nguon(), time.time(), threading.Lock(), [0, 0]

    def mot(m):
        f = GOC / m['tep']
        f.parent.mkdir(parents=True, exist_ok=True)
        if f.exists() and f.stat().st_size == m['co']:  # đã tải rồi, mục lục mất mã băm vì đổi phạm vi: băm lại, khỏi tải
            d = f.read_bytes()
            m['bam'], m['dau'] = hashlib.sha1(d).hexdigest(), d[:6].decode('latin-1')
            return
        tam, bam, co = f.with_suffix('.part'), hashlib.sha1(), 0
        for lan in range(4):  # đứt giữa chừng thì tải lại từ đầu tệp đó
            try:
                with ng.lay(f"/_api/web/GetFileById('{m['id']}')/$value", stream=True) as r, open(tam, 'wb') as o:
                    bam, co = hashlib.sha1(), 0
                    for k in r.iter_content(1 << 20):
                        o.write(k)
                        bam.update(k)
                        co += len(k)
                if co == m['co']:
                    break
            except (requests.RequestException, OSError) as e:
                print('thử lại', m['tep'], str(e)[:120], flush=True)
            time.sleep(2 ** lan)
        if co != m['co']:
            tam.unlink(missing_ok=True)
            return f"{m['tep']}: được {co}, cần {m['co']}"
        os.replace(tam, f)
        m['bam'] = bam.hexdigest()
        m['dau'] = open(f, 'rb').read(6).decode('latin-1')
        with khoa:
            dong[0] += 1
            dong[1] += co
            if dong[0] % 50 == 0:
                ghi_muc_luc(ds)
                print(f'{dong[0]}/{len(can)} tệp, {dong[1] / 1e9:.2f} GB, {dong[1] / 1e6 / (time.time() - t0):.1f} MB/s', flush=True)

    hong = []
    with cf.ThreadPoolExecutor(6) as ex:
        for v in cf.as_completed([ex.submit(mot, m) for m in can]):
            try:
                if v.result():
                    hong.append(v.result())
            except Exception as e:
                hong.append(str(e)[:200])
    ghi_muc_luc(ds)
    print(f'Tải {dong[0]} tệp, {dong[1] / 1e9:.2f} GB trong {time.time() - t0:.0f} giây; hỏng {len(hong)}')
    print('\n'.join(hong[:30]))


def kiem():
    ds = doc_muc_luc()
    dwg = [m for m in ds if m['tep'].endswith('.dwg')]
    thieu = [m['tep'] for m in ds if not xong(m)]
    la = [f'{m["tep"]} {m["dau"]!r}' for m in dwg if 'dau' in m and not re.fullmatch(r'AC10\d\d', m['dau'])]
    bam = {}
    for m in dwg:
        bam.setdefault(m.get('bam'), []).append(m['tep'])
    tren_dia = {str(f.relative_to(GOC)).replace('\\', '/') for f in GOC.rglob('*') if f.is_file() and len(f.relative_to(GOC).parts) == 3}
    print(f'Mục lục {len(ds)} tệp ({len(dwg)} DWG, {sum(m["co"] for m in dwg) / 1e9:.2f} GB) · thiếu {len(thieu)} · đầu tệp lạ {len(la)} · '
          f'DWG khác nhau {len(bam)} · tệp thừa trên đĩa {len(tren_dia - {m["tep"] for m in ds})}')
    doi = {}
    for m in dwg:
        doi[m.get('dau')] = doi.get(m.get('dau'), 0) + 1
    print('Đời DWG:', dict(sorted(doi.items(), key=lambda x: str(x[0]))))
    print('\n'.join(thieu[:10] + la[:20]))
    return not thieu


if __name__ == '__main__':
    lenh = sys.argv[1] if len(sys.argv) > 1 else ''
    if lenh == 'liet_ke':
        liet_ke()
    elif lenh == 'tai':
        tai(int(sys.argv[2]) if len(sys.argv) > 2 else None)
    elif lenh == 'kiem':
        sys.exit(0 if kiem() else 1)
    else:
        sys.exit(__doc__)
