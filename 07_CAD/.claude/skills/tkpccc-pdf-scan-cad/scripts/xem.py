# Ảnh kiểm: cắt vùng scan theo toạ độ mm của khung, vẽ lưới mm (xanh) + hình đã dựng (đỏ).
# xem.py pdf trang X1 X2 Y1 Y2 buoc_luoi ra.png [hinh.json]
import sys, json, pymupdf
f, pg = sys.argv[1], int(sys.argv[2])
X1, X2, Y1, Y2, B = map(float, sys.argv[3:8]); out = sys.argv[8]
hinh = json.load(open(sys.argv[9], encoding="utf-8")) if len(sys.argv) > 9 else []
Z = 1650 / (891.84 - 19.8)
CAL = {1: (433.0, 334.5), 2: (425.0, 287.5)}; K = 1344 / 54000  # px gốc / mm
x0, y0 = CAL[pg]
nx = lambda X: x0 + X * K; ny = lambda Y: y0 - Y * K       # mm -> px gốc (ảnh đã xoay)
ZT = float(sys.argv[10]) if len(sys.argv) > 10 else 10.0                                                  # px/pt ảnh kiểm
xa, xb, ya, yb = nx(X1), nx(X2), ny(Y2), ny(Y1)
clip = pymupdf.Rect(200 + ya / Z, 1225 - xb / Z, 200 + yb / Z, 1225 - xa / Z)
p = pymupdf.open(f)[pg - 1]
pix = p.get_pixmap(matrix=pymupdf.Matrix(ZT, ZT).prerotate(90), clip=clip)
s = ZT / Z
tx = lambda X: (nx(X) - xa) * s; ty = lambda Y: (ny(Y) - ya) * s
d = pymupdf.open(); pg2 = d.new_page(width=pix.width, height=pix.height)
pg2.insert_image(pg2.rect, pixmap=pix)
import math
X = math.ceil(X1 / B) * B
while X <= X2:
    pg2.draw_line((tx(X), 0), (tx(X), pix.height), color=(0, .6, 1), width=.4)
    pg2.insert_text((tx(X) + 2, 10), f"{X:.0f}", fontsize=8, color=(0, .4, 1)); X += B
Y = math.ceil(Y1 / B) * B
while Y <= Y2:
    pg2.draw_line((0, ty(Y)), (pix.width, ty(Y)), color=(0, .6, 1), width=.4)
    pg2.insert_text((2, ty(Y) - 2), f"{Y:.0f}", fontsize=8, color=(0, .4, 1)); Y += B
for e in hinh:
    pts = [(tx(a), ty(b)) for a, b in e["p"]]
    if e.get("kin"): pts.append(pts[0])
    for a, b in zip(pts, pts[1:]): pg2.draw_line(a, b, color=(1, 0, 0), width=.8)
pg2.get_pixmap().save(out)
print(pix.width, pix.height)
