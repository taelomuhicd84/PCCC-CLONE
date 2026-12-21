# Cắt ô vùng trang (pt) rồi xoay 90° để chữ đọc ngang. Dùng: tile.py pdf trang x0 y0 x1 y1 zoom ra.png
import sys, pymupdf
f, pg, x0, y0, x1, y1, z, out = sys.argv[1], int(sys.argv[2]), *map(float, sys.argv[3:8]), sys.argv[8]
p = pymupdf.open(f)[pg - 1]
p.get_pixmap(matrix=pymupdf.Matrix(z, z).prerotate(90), clip=pymupdf.Rect(x0, y0, x1, y1)).save(out)
