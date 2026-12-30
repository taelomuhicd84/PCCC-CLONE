# -*- coding: utf-8 -*-
# Bản vẽ + dữ liệu thử của việc nhận vùng báo cháy. Bản làm việc ở C:\TKPCCC_THU (kịch bản ghi đường dẫn tuyệt đối tới đó), bản mang theo ở thư mục này.
#   python chep.py vao         C:\TKPCCC_THU -> đây (làm sau mỗi mốc; thêm mốc mới vào NEN)
#   python chep.py ra [đích]   đây -> C:\TKPCCC_THU (máy mới); tệp ở đích đã có mà khác thì giữ nguyên, báo tên
#   python chep.py kiem        đối chiếu mã băm với DANH_SACH.tsv (biết Google Drive đã tải đủ chưa)
import fnmatch, glob, hashlib, os, shutil, subprocess, sys, time, zipfile, zlib
from concurrent.futures import ThreadPoolExecutor

DAY = os.path.dirname(os.path.abspath(__file__)); GOC = 'C:/TKPCCC_THU'; SO = DAY + '/DANH_SACH.tsv'
ACAD = 'C:/Program Files/Autodesk/AutoCAD 2021'; DLL = ('AdWindows.dll', 'accoremgd.dll', 'acdbmgd.dll', 'acmgd.dll')  # của Autodesk: không chép vào đây, 'ra' lấy ở bản cài
# (thư mục, có lấy cả thư mục con không): chép nguyên tệp, mở xem được
TEP = [('canh', 0), ('moc_T3', 0), ('moc_T3/khung', 0), ('moc_T3/khung/spec', 0), ('moc_T3/dieu_phoi/chon', 0), ('moc_T3/tuchon/moi', 1), ('moc_T3/gop9/v2thu', 0), ('moc_T3/gop16', 0), ('moc_T3/gop24', 0), ('moc_T3/gop24/ho_so', 0)]
# <mốc>.zip: các thư mục con của mốc ('.' = các tệp nằm ngay trong mốc). Nén vì nhiều tệp nhỏ và vì mã chép có .claude/skills riêng
NEN = {'gop14': '. src dll_a dll_b soat3/bac kl_do kl_a kl_b kl_g to log', 'gop24': 'log', 'gop26': '. lib log',
       'gop27': '. src src_dll10 dll1 dll15 soat/spec soat/py soat2/spec soat2/py soat2/dll_v7 soat2/dll_v9 soat3/spec soat3/py soat3/dll_v7 soat3/dll_v9 log', 'gop28': '. soat/spec soat/py log',
       'gop29': '. src2 dll21 dll22 ra_q2 duyet_q2 khung_q2 log hinh', 'gop30': '. src dll0 dll14 ra_r7 duyet_r7 khung_r7 ca log t soat', 'gop31': '. src dll0 dll22 ra_r6 duyet_r6 khung_r6 ca ghe b_f log t soat'}
BO = {'do', '__pycache__', 'bo_thu', 'bo_tmp', 'cay'}; BO_TEP = ('*.bak', '*.dwl*', '*.pem', 'khoa_rieng*')
# ghi_chep.zip: đề bài, báo cáo soát, hình thử của các mốc cũ (sổ TIEN_DO trỏ tới để dựng lại nợ)
CHU = {'.md', '.py', '.sh', '.ps1', '.lsp', '.json', '.diff'}; BO_CHU = ('src*', 'dll*', 'goc*', 'ra*', 'duyet*', 'khung*', 'ghep_d*', 'tam*', 'dbg*', 'ho_so', 'log', 'nen*', 'v?_*')


def duyet(g, sau=1, bo=()):
    for d, ds, fs in os.walk(g):
        ds[:] = [x for x in ds if sau and x not in BO and not any(fnmatch.fnmatch(x, k) for k in bo)]
        for f in fs:
            if not any(fnmatch.fnmatch(f, k) for k in BO_TEP): yield os.path.join(d, f).replace('\\', '/')


def bam(p):
    h = hashlib.md5()
    with open(p, 'rb') as f:
        for k in iter(lambda: f.read(1 << 20), b''): h.update(k)
    return h.hexdigest()


def nen(ten, ds):
    p = '%s/moc_T3/%s.zip' % (DAY, ten); q = p + '.moi'
    if os.path.exists(p):  # không đổi gì thì khỏi nén lại (zip ghi giờ theo bước 2 giây)
        with zipfile.ZipFile(p) as z: co = {i.filename: (i.file_size, i.date_time) for i in z.infolist()}
        if co == {f[len(GOC) + 1:]: (os.path.getsize(f), (lambda g: g[:5] + (g[5] // 2 * 2,))(tuple(time.localtime(os.path.getmtime(f))[:6]))) for f in ds}: return ten, len(co), os.path.getsize(p)
    with zipfile.ZipFile(q, 'w', zipfile.ZIP_DEFLATED, compresslevel=5, strict_timestamps=False) as z:
        for f in sorted(set(ds)): z.write(f, f[len(GOC) + 1:])
    os.replace(q, p); return ten, len(set(ds)), os.path.getsize(p)


def vao():
    thieu = [t for t, _ in TEP if not os.path.isdir(GOC + '/' + t)] + ['moc_T3/%s/%s' % (m, c) for m in NEN for c in NEN[m].split() if not os.path.isdir('%s/moc_T3/%s/%s' % (GOC, m, c))]
    if thieu: sys.exit('DUNG, chua chep gi. Thieu o %s: %s' % (GOC, ', '.join(thieu)))  # máy chưa chép ra mà chép vào thì đè mất bản tốt
    n = 0
    for t, sau in TEP:
        for f in list(duyet(GOC + '/' + t, sau)) + ([GOC + '/canh/acad/accoreconsole.exe'] if t == 'canh' else []):
            d = DAY + f[len(GOC):]; a = os.stat(f)
            if os.path.exists(d) and os.path.getsize(d) == a.st_size and abs(os.path.getmtime(d) - a.st_mtime) < 2: continue
            os.makedirs(os.path.dirname(d), exist_ok=True); shutil.copy2(f, d); n += 1
    viec = [(m, [f for c in NEN[m].split() for f in duyet('%s/moc_T3/%s/%s' % (GOC, m, c) if c != '.' else '%s/moc_T3/%s' % (GOC, m), c != '.')]) for m in NEN]
    chu = [f for i in range(11, 30) if os.path.isdir('%s/moc_T3/gop%d' % (GOC, i)) for f in duyet('%s/moc_T3/gop%d' % (GOC, i), 1, BO_CHU) if os.path.splitext(f)[1].lower() in CHU and not f.endswith('.kq.json') and os.path.getsize(f) < 2e6] + [f.replace('\\', '/') for f in glob.glob(GOC + '/moc_T3/gop[12]*/log/*.md')]
    with ThreadPoolExecutor(3) as x:
        for r in x.map(lambda a: nen(*a), viec + [('ghi_chep', chu)]): print('%s.zip: %d tep, %.1f MB' % (r[0], r[1], r[2] / 1e6))
    ds = sorted(f[len(DAY) + 1:] for f in duyet(DAY) if os.path.basename(f) not in ('DANH_SACH.tsv', 'chep.py', 'README.md') and not f.endswith('.moi'))
    with ThreadPoolExecutor(4) as x: ma = list(x.map(lambda f: bam(DAY + '/' + f), ds))
    open(SO, 'w', encoding='utf-8', newline='\n').write(''.join('%s\t%d\t%s\n' % (h, os.path.getsize(DAY + '/' + f), f) for h, f in zip(ma, ds)))
    print('chep %d tep; dulieuthu co %d tep, %.0f MB' % (n, len(ds), sum(os.path.getsize(DAY + '/' + f) for f in ds) / 1e6))


def doc(): return [x.rstrip('\n').split('\t') for x in open(SO, encoding='utf-8')]


def kiem():
    def mot(x): p = DAY + '/' + x[2]; return None if os.path.exists(p) and bam(p) == x[0] else x[2]
    with ThreadPoolExecutor(4) as x: hong = [f for f in x.map(mot, doc()) if f]
    print('DU, dung ma bam: %d tep' % len(doc()) if not hong else 'THIEU hoac KHAC %d tep: %s' % (len(hong), ', '.join(hong[:20]))); return not hong


def ra(dich):
    if not kiem(): sys.exit('DUNG: cho Google Drive tai du roi chay lai')
    n = 0; giu = []
    def ghi(d, cung, chep):
        nonlocal n
        if os.path.exists(d):
            if not cung(d): giu.append(d)
            return
        os.makedirs(os.path.dirname(d), exist_ok=True); chep(d); n += 1
    for h, _, f in doc():
        if not f.endswith('.zip'): ghi(dich + '/' + f, lambda d: bam(d) == h, lambda d: shutil.copy2(DAY + '/' + f, d)); continue
        with zipfile.ZipFile(DAY + '/' + f) as z:
            for i in z.infolist():
                def bung(d):
                    with z.open(i) as a, open(d, 'wb') as b: shutil.copyfileobj(a, b)
                ghi(dich + '/' + i.filename, lambda d: os.path.getsize(d) == i.file_size and zlib.crc32(open(d, 'rb').read()) == i.CRC, bung)
    print('chep ra %s: %d tep; giu nguyen %d tep da co ma khac%s' % (dich, n, len(giu), ''.join('\n  ' + x for x in giu[:30])))
    v = dich + '/canh/acad'
    if not os.path.isdir(ACAD): print('MAY NAY CHUA CO AutoCAD 2021 o %s: chi doc duoc du lieu, chua chay duoc bo thu' % ACAD); return
    for f in DLL:
        if not os.path.exists(v + '/' + f): shutil.copy2(ACAD + '/' + f, v)
    if not os.path.exists(v + '/Sample'): subprocess.run(['cmd', '/c', 'mklink', '/J', (v + '/Sample').replace('/', '\\'), (ACAD + '/Sample').replace('/', '\\')], check=True, capture_output=True)


if __name__ == '__main__':
    sys.stdout.reconfigure(encoding='utf-8'); a = sys.argv[1:]
    if a[:1] == ['vao']: vao()
    elif a[:1] == ['ra']: ra((a[1] if len(a) > 1 else GOC).replace('\\', '/').rstrip('/'))
    elif a[:1] == ['kiem']: sys.exit(0 if kiem() else 1)
    else: print(__doc__ or open(__file__, encoding='utf-8').read().split('import')[0])
