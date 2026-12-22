import sys, io, openpyxl
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')
moi = sys.argv[1]
wf = openpyxl.load_workbook(moi, data_only=False); wv = openpyxl.load_workbook(moi, data_only=True)
for sn in wf.sheetnames:
    ws = wf[sn]; vs = wv[sn]
    rows = list(range(157, 182)) + list(range(195, 235)) if sn == 'SP chung voi HR' else list(range(1, 140))
    print('=====', sn)
    for r in rows:
        vals = []
        for col in 'ABCDEFGHIJKLMNOPQRSTU':
            v = ws[f'{col}{r}'].value
            if v is not None:
                cv = vs[f'{col}{r}'].value
                s = f'{col}{r}={str(v)[:60]!r}'
                if isinstance(v, str) and v.startswith('='): s += f'[{cv!r}]'
                vals.append(s)
        if vals: print(' | '.join(vals))
