import sys, openpyxl
cu, moi = sys.argv[1], sys.argv[2]
vc = openpyxl.load_workbook(cu, data_only=True); vm = openpyxl.load_workbook(moi, data_only=True)
wm = openpyxl.load_workbook(moi, data_only=False)
for sn in vm.sheetnames:
    a, b = vc[sn], vm[sn]; f = wm[sn]
    nd = 0
    for row in f.iter_rows():
        for c in row:
            x = a[c.coordinate].value; y = b[c.coordinate].value
            if x != y:
                nd += 1
                if nd <= 80: print(repr(sn[:10]), c.coordinate, repr(x), '=>', repr(y), '| f:', str(c.value)[:90])
    print(sn[:12], 'so o cache khac:', nd)
ws = wm['SP chung voi HR']
# find formulas referencing I172 / S228
for row in ws.iter_rows():
    for c in row:
        v = c.value
        if isinstance(v, str) and v.startswith('=') and ('I172' in v or 'S228' in v or 'I$172' in v):
            print('REF', c.coordinate, v[:160], '| cache cu', vc['SP chung voi HR'][c.coordinate].value, 'moi', vm['SP chung voi HR'][c.coordinate].value)
# Show context around rows 155-180 and 220-232 col B..T
for r in list(range(157, 181)) + list(range(218, 234)):
    vals = []
    for col in 'BCDEFGHIJKLMNOPQRST':
        v = ws[f'{col}{r}'].value
        if v is not None: vals.append(f'{col}{r}={str(v)[:50]!r}')
    if vals: print(' | '.join(vals))
