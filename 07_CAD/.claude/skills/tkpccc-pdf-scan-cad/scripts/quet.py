# Quét dọc tại các X (mm): in tâm các đoạn tối theo Y (mm), lọc khoảng Y. quet.py pdf trang Ymin Ymax X...
import sys, pymupdf
f, pg = sys.argv[1], int(sys.argv[2]); Ymin, Ymax = float(sys.argv[3]), float(sys.argv[4])
Z = 1650 / (891.84 - 19.8); ZT = 4 * Z
CAL = {1: (433.0, 334.5), 2: (425.0, 287.5)}; K = 1344 / 54000
x0, y0 = CAL[pg]
p = pymupdf.open(f)[pg - 1]
pix = p.get_pixmap(matrix=pymupdf.Matrix(ZT, ZT).prerotate(90), clip=pymupdf.Rect(200, 265, 475, 1225), colorspace=pymupdf.csGRAY)
s, st, H = pix.samples, pix.stride, pix.height
for a in sys.argv[5:]:
    X = float(a); x = round((x0 + X * K) * 4)
    col = [s[y * st + x] < 150 for y in range(H)]
    out, i = [], 0
    while i < H:
        if col[i]:
            j = i
            while j + 1 < H and col[j + 1]: j += 1
            Y = (y0 - (i + j) / 8) / K
            if Ymin <= Y <= Ymax: out.append(f"{Y:.0f}/{(j - i + 1) * 10:.0f}")
            i = j + 1
        else: i += 1
    print(int(X), " ".join(out))
