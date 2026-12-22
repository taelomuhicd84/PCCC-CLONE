import sys, io, openpyxl
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')
wb = openpyxl.load_workbook(sys.argv[1], data_only=False)
for ws in wb.worksheets:
    for row in ws.iter_rows():
        for c in row:
            v = c.value
            if isinstance(v, str) and ('sức cản' in v.lower() or v.strip() in ('A1','A2','Kp')):
                r = c.row
                vals = []
                for cc in ws[r]:
                    if cc.value is not None: vals.append(f'{cc.coordinate}={str(cc.value)[:50]!r}')
                print(ws.title[:14], ' | '.join(vals))
