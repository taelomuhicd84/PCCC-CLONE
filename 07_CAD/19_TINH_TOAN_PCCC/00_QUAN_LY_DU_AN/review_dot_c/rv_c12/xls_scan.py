import sys, io, openpyxl, os
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')
root = sys.argv[1]
for line in open(sys.argv[2], encoding='utf-8'):
    p = line.strip()
    if not p: continue
    fp = os.path.join(root, p)
    try:
        wb = openpyxl.load_workbook(fp, data_only=False, read_only=True)
    except Exception as e:
        print('KHONG MO', p, e); continue
    for ws in wb.worksheets:
        for row in ws.iter_rows():
            for c in row:
                v = c.value
                if v is None: continue
                if (isinstance(v, (int, float)) and abs(v - 0.001108) < 1e-12) or ('001108' in str(v)) or (isinstance(v,(int,float)) and abs(v-101.972)<0.01):
                    print(p, ws.title, getattr(c, 'coordinate', '?'), repr(v))
print('xong')
