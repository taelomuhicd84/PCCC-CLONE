import sys, openpyxl
cu, moi = sys.argv[1], sys.argv[2]
def load(p, d):
    return openpyxl.load_workbook(p, data_only=d)
wc, wm = load(cu, False), load(moi, False)
vc, vm = load(cu, True), load(moi, True)
print("sheets cu", wc.sheetnames); print("sheets moi", wm.sheetnames)
for sn in wm.sheetnames:
    if sn not in wc.sheetnames: print("NEW sheet", sn); continue
    a, b = wc[sn], wm[sn]
    mr = max(a.max_row, b.max_row); mc = max(a.max_column, b.max_column)
    nd = 0
    for r in range(1, mr+1):
        for c in range(1, mc+1):
            x = a.cell(r, c).value; y = b.cell(r, c).value
            if x != y:
                nd += 1
                if nd <= 60: print(sn, b.cell(r, c).coordinate, repr(x), '=>', repr(y))
    print(sn, "so o khac (cong thuc/gia tri):", nd)
# search remnants
for label, wb in (("formula", wm), ("cached", vm)):
    for ws in wb.worksheets:
        for row in ws.iter_rows():
            for c in row:
                v = c.value
                if v is None: continue
                s = str(v)
                if '001108' in s or '0,001108' in s or (isinstance(v, float) and abs(v-0.001108) < 1e-12):
                    print("CON SOT", label, ws.title, c.coordinate, repr(v))
# cached values count
for ws in vm.worksheets:
    n_f = 0; n_none = 0
    wsf = wm[ws.title]
    for row in wsf.iter_rows():
        for c in row:
            if isinstance(c.value, str) and c.value.startswith('='):
                n_f += 1
                if ws[c.coordinate].value is None: n_none += 1
    print("sheet", ws.title, "o cong thuc", n_f, "khong co gia tri cache", n_none)
for ws in vc.worksheets:
    n_f = 0; n_none = 0
    wsf = wc[ws.title]
    for row in wsf.iter_rows():
        for c in row:
            if isinstance(c.value, str) and c.value.startswith('='):
                n_f += 1
                if ws[c.coordinate].value is None: n_none += 1
    print("CU sheet", ws.title, "o cong thuc", n_f, "khong co gia tri cache", n_none)
