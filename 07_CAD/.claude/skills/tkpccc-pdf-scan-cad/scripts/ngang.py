# Quét ngang tại các Y (mm): in tâm/bề rộng đoạn tối theo X (mm) trong khoảng X. ngang.py pdf trang Xmin Xmax Y...
import sys, pymupdf
f, pg = sys.argv[1], int(sys.argv[2]); Xmin, Xmax = float(sys.argv[3]), float(sys.argv[4])
Z = 1650 / (891.84 - 19.8); ZT = 4 * Z
CAL = {1: (433.0, 334.5), 2: (425.0, 287.5)}; K = 1344 / 54000
x0, y0 = CAL[pg]
p = pymupdf.open(f)[pg - 1]
pix = p.get_pixmap(matrix=pymupdf.Matrix(ZT, ZT).prerotate(90), clip=pymupdf.Rect(200, 265, 475, 1225), colorspace=pymupdf.csGRAY)
s, st, W = pix.samples, pix.stride, pix.width
for a in sys.argv[5:]:
    Y = float(a); y = round((y0 - Y * K) * 4)
    row = [s[y * st + x] < 150 for x in range(W)]
    out, i = [], 0
    while i < W:
        if row[i]:
            j = i
            while j + 1 < W and row[j + 1]: j += 1
            X = ((i + j) / 8 - x0) / K
            if Xmin <= X <= Xmax: out.append(f"{X:.0f}/{(j - i + 1) * 10:.0f}")
            i = j + 1
        else: i += 1
    print(int(Y), " ".join(out))
