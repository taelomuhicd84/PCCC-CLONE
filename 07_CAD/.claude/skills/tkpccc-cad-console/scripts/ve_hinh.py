# Sinh hình block mẫu mọi hệ vào 07_CAD/15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json; khoá khác trong file (lấy từ PDF bằng hinh_tu_pdf.py) giữ nguyên.
# BC_NUTAN, BC_COI_DEN, BC_DTCD, BC_DIEN_THOAI đã vẽ lại ở đây: chạy hinh_tu_pdf.py thì phải chạy lại tệp này sau đó.
# Chạy: python ve_hinh.py <anh_nhap.png> [ghi]   (không có ghi = chỉ soát và vẽ ảnh nháp)
import json, math, os, re, sys, warnings
warnings.filterwarnings('ignore')
import fitz
sys.stdout.reconfigure(encoding='utf-8')
W = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), *['..'] * 5)).replace('\\', '/') + '/'  # gốc repo
F = W + '07_CAD/15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json'
SD = json.load(open(W + '07_CAD/19_TINH_TOAN_PCCC/03_DU_LIEU_TINH/ky_hieu_sodo.json', encoding='utf-8-sig'))['khoi']
r1 = lambda v: round(v + 0.0, 1) + 0.0
def P(*ps, kin=False): return [{'pl': [[r1(x), r1(y)] for x, y in ps], 'kin': kin}]
def L(x1, y1, x2, y2): return P((x1, y1), (x2, y2))
def R(x1, y1, x2, y2): return P((x1, y1), (x2, y1), (x2, y2), (x1, y2), kin=True)
def C(x, y, r): return [{'c': [r1(x), r1(y), r1(r)]}]
def TO(*ps): return [{'to': [[r1(x), r1(y)] for x, y in ps]}]
def T(s, x, y, h): return [{'t': s, 'p': [r1(x), r1(y)], 'h': r1(h)}]
def cung(x, y, r, a1, a2, ry=None, n=None):
    n = n or max(4, int(abs(a2 - a1) / 12)); ry = ry or r
    return [(x + r * math.cos(math.radians(a1 + (a2 - a1) * i / n)), y + ry * math.sin(math.radians(a1 + (a2 - a1) * i / n))) for i in range(n + 1)]
def A(*a, **k): return P(*cung(*a, **k))
def MT(x1, y1, x2, y2, d=70, w=28):  # mũi tên đầu đặc
    k = math.hypot(x2 - x1, y2 - y1); ux, uy = (x2 - x1) / k, (y2 - y1) / k; bx, by = x2 - ux * d, y2 - uy * d
    return (L(x1, y1, bx, by) if k > d + 1 else []) + TO((x2, y2), (bx - uy * w, by + ux * w), (bx + uy * w, by - ux * w))
def NO(x, y, a=200, b=120): return P((x - a, y - b), (x - a, y + b), (x + a, y - b), (x + a, y + b), kin=True)  # nơ van
def doi(h, dx=0, dy=0, k=1.0):
    o = []
    for e in h:
        e = json.loads(json.dumps(e))
        for q in ('pl', 'to'):
            if q in e: e[q] = [[r1(x * k + dx), r1(y * k + dy)] for x, y in e[q]]
        if 'c' in e: x, y, r = e['c']; e['c'] = [r1(x * k + dx), r1(y * k + dy), r1(r * k)]
        if 't' in e: e['p'] = [r1(e['p'][0] * k + dx), r1(e['p'][1] * k + dy)]; e['h'] = r1(e['h'] * k)
        o.append(e)
    return o
def SDO(ten, k, giua=True, chu=True):  # ky_hieu_sodo.json x k; giua = dời tâm hình về gốc
    o = []
    for n in SD[ten]['net']:
        p = n['p']; q = [(p[i], p[i + 1], p[i + 2]) for i in range(0, len(p), 3)]; ds = [q[0][:2]]
        for i in range(len(q) if n.get('k') else len(q) - 1):
            (x1, y1, b), (x2, y2, _) = q[i], q[(i + 1) % len(q)]
            if abs(b) > 1e-6:
                g = 4 * math.atan(b); d = math.hypot(x2 - x1, y2 - y1); h = d / 2 / math.tan(g / 2)
                cx, cy = (x1 + x2) / 2 - (y2 - y1) / d * h, (y1 + y2) / 2 + (x2 - x1) / d * h
                a = math.degrees(math.atan2(y1 - cy, x1 - cx)); ds += cung(cx, cy, math.hypot(x1 - cx, y1 - cy), a, a + math.degrees(g))[1:]
            else: ds.append((x2, y2))
        if n.get('k') and math.dist(ds[0], ds[-1]) < 1e-6: ds.pop()
        o += TO(*ds) if n.get('t') else P(*ds, kin=bool(n.get('k')))
    if chu:
        for c in SD[ten].get('chu', []): o += T(c['c'], c['x'], c['y'], c['h'])
    if giua:
        a = [q for e in o for q in e.get('pl', e.get('to', []))]
        o = [dict(e) for e in o]; mx = (min(q[0] for q in a) + max(q[0] for q in a)) / 2; my = (min(q[1] for q in a) + max(q[1] for q in a)) / 2
    else: mx = my = 0
    # tròn số sau khi nhân, không trước
    for e in o:
        for key in ('pl', 'to'):
            if key in e: e[key] = [[(x - mx) * k, (y - my) * k] for x, y in e[key]]
        if 't' in e: e['p'] = [(e['p'][0] - mx) * k, (e['p'][1] - my) * k]; e['h'] *= k
    return doi(o)
def SDO_(ten, k, **kw):
    global r1
    giu = r1; r1 = lambda v: v  # toạ độ gốc cỡ mm giấy: chưa tròn
    try: o = SDO(ten, k, **kw)
    finally: r1 = giu
    return doi(o)

# ---- cụm dùng lại ----
def TU(ten, hinh):  # tủ: khung 500 x 400, hình nhỏ ở nửa trên, chữ ở nửa dưới
    return R(-250, -200, 250, 200) + L(-250, -30, 250, -30) + doi(hinh, 0, 85) + T(ten, 0, -115, 100)
def NUT(ten, hinh):  # nút ấn: khung vuông 400, nút tròn ở trên
    return R(-200, -200, 200, 200) + C(0, 55, 110) + doi(hinh, 0, 55) + T(ten, 0, -128, 85)
def CANH(r, n=3):  # cánh quạt
    o = C(0, 0, r * .16)
    for i in range(n):
        g = 90 + 360 * i / n; pt = lambda a, k: (r * k * math.cos(math.radians(g + a)), r * k * math.sin(math.radians(g + a)))
        o += TO(pt(0, .16), pt(-6, .5), pt(4, .86), pt(26, .86), pt(38, .6))
    return o
def SET_(k=1.0): return [e for q in [TO((20 * k, 75 * k), (-45 * k, -10 * k), (0, -10 * k)), TO((-20 * k, -75 * k), (45 * k, 10 * k), (0, 10 * k))] for e in q]  # tia sét
def DEN(r): return C(0, 0, r) + L(-r * .707, -r * .707, r * .707, r * .707) + L(-r * .707, r * .707, r * .707, -r * .707)
def DAT(): return L(0, 0, 0, 70) + L(-80, 0, 80, 0) + L(-52, -28, 52, -28) + L(-24, -56, 24, -56)  # tiếp địa
def RIU(): return L(-110, -110, 78, 78) + TO((50, 105), (20, 45), (70, 0), (130, 35)) + L(110, -110, -85, 85) + P((-85, 85), (-120, 95), (-130, 60))  # rìu + xà beng bắt chéo
def BINH(x, w, y0, y1):  # thân bình: đáy phẳng, vai tròn
    return P((x - w, y0), (x + w, y0), *cung(x, y1 - w * .7, w, 0, 180, ry=w * .7), kin=True)
def SONG(x1, x2, y, b, n): return P(*[(x1 + (x2 - x1) * i / (n * 8), y + b * math.sin(2 * math.pi * i / 8)) for i in range(n * 8 + 1)])
def ONG_GIO(): return L(-270, 150, 270, 150) + L(-270, -150, 270, -150)  # hai thành ống, gió theo +X
def VG(ten, hinh, w=80): return ONG_GIO() + R(-w, -150, w, 150) + MT(-260, 0, -w - 20, 0) + MT(w + 20, 0, 260, 0) + hinh + T(ten, 0, -215, 85)
def VAN(hinh, ten): return hinh + T(ten, 0, -205, 90)

# ---- cụm của bộ vẽ lại theo bản vẽ mẫu (01/2027) ----
def DC(hinh, r=220): return R(-r, -r, r, r) + T('A', r - 76, 80 - r, 110) + hinh  # dấu chung của mọi thiết bị địa chỉ: khung vuông (bản vẽ mẫu hay dùng nhất) + chữ A ở góc dưới phải; đầu báo thì khung thay cho vòng tròn
def MD(ten): return R(-210, -120, 210, 120) + T(ten, 0, 0, 140)  # module: hộp nằm 1,75 : 1
def TIA(x, y, r1, r2, *gs): return [e for a in gs for e in L(*cung(x, y, r1, a, a, n=1)[0], *cung(x, y, r2, a, a, n=1)[0])]  # tia sáng ở các góc gs
def CHAM(x, y, r): return TO(*cung(x, y, r, 0, 345, n=23))  # chấm đặc
def LUA():  # ngọn lửa lõi đặc
    loi = [(8, 15), (15, -4), (26, -22), (37, -39), (46, -58), (50, -80), (46, -99), (34, -110), (18, -116), (0, -118), (-20, -116), (-34, -108), (-42, -96), (-45, -80), (-41, -61), (-30, -44), (-16, -28), (-3, -9)]
    return P((15, 150), (25, 124), (41, 99), (61, 73), (80, 44), (94, 11), (100, -30), (96, -60), (86, -86), (71, -107), (50, -122), (27, -132), (0, -135), (-28, -131), (-53, -121), (-72, -106),
             (-87, -85), (-97, -62), (-100, -35), (-96, -5), (-86, 21), (-73, 45), (-62, 70), (-52, 49), (-42, 36), (-30, 25), (-26, 56), (-19, 83), (-10, 107), (1, 129), kin=True) + TO((0, -75), *loi, loi[0])
def AN(y): return [e for k in (1, -1) for e in TO((-140 * k, y - 14), (-140 * k, y + 14), (-95 * k, y + 14), (-95 * k, y - 14)) + TO((-44 * k, y), (-95 * k, y - 36), (-95 * k, y + 36))] + CHAM(0, y, 20)  # ấn vào đây: hai mũi tên chụm vào chấm
def CHUONG(): return P(*cung(0, -40, 230, 0, 180, n=30), kin=True) + [e for k in (1, -1) for e in P((115 * k, -40), (115 * k, -165), (250 * k, -165))]
def DEN_CHAY(r1=200, r2=270): return R(-230, -175, 230, -75) + A(0, -75, 165, 0, 180, n=30) + TIA(0, -75, r1, r2, 45, 90, 135)
def COI_DEN(): return doi(CHUONG(), 0, -65, .76) + TIA(0, -95.4, 212, 287, 18, 54, 90, 126, 162)  # chuông có tia như bảng ký hiệu của 4 công trình mẫu: chân = tiếng, tia = sáng
def NUT_VUONG(): return R(-85, -85, 85, 85) + CHAM(0, 0, 34)
def CHAN(h, x, y, k): return doi(h, x, y - k * min(q[1] for e in h for q in e.get('pl', e.get('to', []))), k)  # thu k lần, chân hình đứng trên hàng y
def TRU(): return C(0, 0, 150) + C(0, 0, 75) + [e for k in (1, -1) for e in L(106 * k, 106, 205 * k, 205) + L(152 * k, 258, 258 * k, 152)]
def BINH_TG(): return P((-240, -115), (240, -115), (0, 300), kin=True)

# ---- cụm chữa cháy bằng nước ----
def BANH(r, ri, n):  # vành răng vuông khép kín
    return P(*[q for i in range(n) for a, b in ((r, -.27), (r, .27), (ri, .27), (ri, .73)) for q in cung(0, 0, a, 90 + 360 / n * (i + b), 90 + 360 / n * (i + b), n=1)[:1]], kin=True)
def CANH_TAN(r1, r2, n, w): return [e for i in range(n) for e in P(*cung(0, 0, r2, 90 + 360 * i / n - w, 90 + 360 * i / n + w, n=4), *cung(0, 0, r1, 90 + 360 * i / n + w, 90 + 360 * i / n - w, n=4), kin=True)]  # cánh tán rời
def DAU_SD(k): return L(0, 0, 0, 170 * k) + P((-85, 170 * k), (85, 170 * k), (0, 400 * k), kin=True) + L(-110, 400 * k, 110, 400 * k)  # đầu phun trên sơ đồ: gốc ở đầu ống, k = 1 lên, -1 xuống
def HONG(): return C(0, 250, 130) + L(0, 0, 0, 120)  # thân họng nhìn đứng, gốc ở chân chạm ống

def xoay(h):  # quay 90 độ trái, chỉ nét
    return [dict(e, **{q: [[-y, x] for x, y in e[q]] for q in ('pl', 'to') if q in e}) for e in h]

H = {}
# ---- mã cũ còn vòng tròn + chữ, có hình trong ky_hieu_sodo.json ----
H['SPR_DAU_UP'] = BANH(200, 168, 16) + C(0, 0, 55)  # mặt bằng: tán nhìn từ trên
H['SPR_DAU_UP_SD'] = DAU_SD(1)  # _SD = hình trên sơ đồ (KhoiSoDo trong SoDo.cs)
H['SPR_DAU_DOWN'] = C(0, 0, 125) + CANH_TAN(125, 200, 8, 12) + CHAM(0, 0, 45)
H['SPR_DAU_DOWN_SD'] = DAU_SD(-1)
H['SPR_DAU_SIDE'] = C(0, 0, 200) + SDO_('DAU_NGANG', 52)
H['SPR_VAN_XK'] = L(0, 0, 0, 70) + P((-50, 70), (50, 70), (-50, 210), (50, 210), kin=True) + L(0, 210, 0, 270) + P((-65, 270), (65, 270), (0, 430), kin=True) + L(-75, 345, 75, 345) + T('AAV', 180, 220, 80)  # gốc ở chân, chạm đỉnh ống đứng
H['HVT_TU'] = SDO_('MB_TU_1', 75)
H['HVT_VAN_CHAN'] = NO(0, 0)
H['HVT_VAN_1C'] = SDO_('VAN_1_CHIEU', 95, giua=False)
H['NUOC_TIEP'] = doi(SDO_('HONG_TIEP_BOM', 62), 0, 60) + T('TN', 0, -190, 90)
H['NUOC_BOM_DIEN'] = doi(SDO_('BOM', 65), 0, 50) + T('BE', 0, -215, 90)
H['NUOC_BOM_DIESEL'] = doi(SDO_('BOM', 65), 0, 50) + T('BD', 0, -215, 90)
H['NUOC_BOM_BU'] = doi(SDO_('BOM_BU', 80), 0, 50) + T('BB', 0, -190, 90)
bom = C(0, 0, 72) + TO((72, 0), (-34, 60), (-34, -60))
H['NUOC_TU_DK'] = TU('TDK', bom)
H['NUOC_BINH_AP'] = SDO_('BINH_TICH_AP', 85)
# ---- báo cháy, loa ----
H['BC_TU_HT'] = TU('HTP', R(-150, -65, 150, 65) + L(-110, 25, 110, 25) + L(-110, -20, 40, -20))
H['BC_TRUYEN_TIN'] = TU('TTB', L(0, -75, 0, 10) + C(0, 22, 12) + A(0, 22, 45, -45, 45) + A(0, 22, 80, -45, 45) + A(0, 22, 45, 135, 225) + A(0, 22, 80, 135, 225))
H['BC_NGUON_PHU'] = TU('PSU', L(-170, 0, -45, 0) + L(-45, -65, -45, 65) + L(-15, -32, -15, 32) + L(15, -65, 15, 65) + L(45, -32, 45, 32) + L(45, 0, 170, 0))
H['BC_HON_HOP'] = C(0, 0, 200) + L(-141.4, -141.4, 141.4, 141.4) + T('S', -70, 65, 110) + T('H', 70, -65, 110)
H['BC_DOC_LAP'] = C(0, 0, 200) + C(0, 0, 165) + T('SL', 0, 0, 130)
H['LOA_TU'] = TU('LTU', R(-75, -30, -35, 30) + P((-35, -30), (25, -70), (25, 70), (-35, 30)) + A(25, 0, 40, -45, 45) + A(25, 0, 70, -45, 45))
H['LOA_MICRO'] = P(*cung(0, 150, 60, 0, 180), *cung(0, 30, 60, 180, 360), kin=True) + L(-60, 90, 60, 90) + A(0, 40, 105, 180, 360) + L(0, -65, 0, -130) + L(-100, -130, 100, -130) + T('MIC', 0, -200, 85)
H['HOP_DAU_NOI'] = R(-180, -180, 180, 180) + L(-270, 80, -92, 80) + L(92, 80, 270, 80) + L(-68, 80, 68, 80) + C(-80, 80, 12) + C(80, 80, 12) + L(0, 270, 0, 80) + T('JB', 0, -60, 130)
# ---- báo cháy vẽ lại theo bản vẽ mẫu: loại thường là vòng tròn hoặc hình để trần, loại địa chỉ là DC(...): đầu báo giữ chữ hoặc hình bên trong, thiết bị khác đặt nguyên hình (riêng nút ấn đổi nhà thành chữ M như bản vẽ mẫu, tổ hợp xếp 3 ô thành 2 hàng cho còn đọc được); "không có mẫu" = tự vẽ theo lối của bộ ----
H['BC_KHOI_DC'] = DC(T('S', -35, 45, 240))
H['BC_NHIET_DC'] = DC(T('H', -35, 45, 230))
H['BC_HON_HOP_DC'] = DC(T('S/H', 0, 55, 155))
H['BC_LUA'] = C(0, 0, 200) + LUA()
H['BC_LUA_DC'] = DC(doi(LUA(), -35, 45))  # không có mẫu
H['BC_BEAM'] = C(-155, 0, 125) + T('B', -155, 0, 130) + P((270, 115), (-30, 0), (270, -115)) + MT(20, 0, 270, 0, 80, 32)  # tia theo +X: Tia.cs xoay block về phía đầu thu
H['BC_BEAM_DC'] = DC(T('B', -140, 0, 160) + P((215, 95), (-45, 0), (215, -95)) + MT(0, 0, 215, 0, 75, 30), 250)
H['BC_KHI_GAS'] = C(0, 0, 200) + T('GAS', 0, 0, 115)
H['BC_HUT'] = R(-210, -190, 210, 20) + T('ASD', 0, -85, 120) + L(0, 20, 0, 130) + L(-290, 130, 290, 130) + [e for x in (-220, -80, 80, 220) for e in C(x, 130, 24)]
H['BC_CAP_NHIET'] = C(0, 40, 130) + T('H', 0, 40, 140) + [e for x in (-270, 150) for e in P(*[q for i in range(4) for q in cung(x + 40 * i, 40, 20, 180, 0 if i % 2 else 360, ry=34)])] + T('LHD', 0, -170, 110)  # không có mẫu
for m, t in (('BC_MODULE', 'MM'), ('BC_ZM', 'ZM'), ('BC_CM', 'CM'), ('BC_R2ML', 'RM'), ('BC_IO', 'I/O'), ('BC_ISO', 'ISO')): H[m] = MD(t)
H['BC_HOP_MODULE'] = R(-300, -170, 300, 170) + [e for x in (-170, 0, 170) for e in R(x - 65, 10, x + 65, 110)] + T('MODULE', 0, -80, 90)  # không có mẫu
H['BC_TT'] = R(-280, -210, 280, 50) + TO((-280, -210), (-280, 50), (0, -80)) + TO((280, -210), (280, 50), (0, -80)) + T('FACP', 0, 140, 120)
H['BC_DTCD'] = TO((-150, -70), (150, -70), (150, 70), (-150, 70)) + [e for k in (1, -1) for e in P((150 * k, 0), (250 * k, 0), (250 * k, -145), (140 * k, -145))]  # gốc giữa thân đặc: đầu dây zone dừng ở gốc, tới từ phía nào cũng khuất trong thân
H['BC_NUTAN'] = P(*cung(150, 150, 50, 0, 90), *cung(-150, 150, 50, 90, 180), *cung(-150, -150, 50, 180, 270), *cung(150, -150, 50, 270, 360), kin=True) + P((-85, 90), (0, 165), (85, 90)) + P((-60, 112), (-60, 30), (60, 30), (60, 112)) + P((-20, 30), (-20, 75), (20, 75), (20, 30)) + R(-168, -130, 168, 0) + AN(-65)
H['BC_NUTAN_DC'] = DC(T('M', 0, 112, 155) + AN(-28))
H['BC_CHUONG'] = CHUONG()
H['BC_CHUONG_DC'] = DC(CHAN(CHUONG(), 0, -36, .63))  # không có mẫu
H['BC_DEN'] = DEN_CHAY()
H['BC_COI_DEN'] = COI_DEN()
H['BC_COI_DEN_DC'] = DC(CHAN(COI_DEN(), 0, -73, .76), 250)  # không có mẫu
H['BC_TOHOP'] = R(-300, -120, 300, 120) + L(-100, -120, -100, 120) + L(100, -120, 100, 120) + CHAN(NUT_VUONG(), -200, -62, .8) + CHAN(CHUONG(), 0, -62, .27) + CHAN(DEN_CHAY(235, 315), 200, -62, .29)
H['BC_TOHOP_DC'] = DC(L(0, -250, 0, 250) + L(-250, 0, 250, 0) + CHAN(NUT_VUONG(), -125, 45, .95) + CHAN(CHUONG(), 125, 45, .36) + CHAN(DEN_CHAY(235, 315), -125, -205, .38), 250)
tay = [cung(0, -250, r, 122, 58, n=12) for r in (330, 268)]  # mép ngoài, mép trong của tay cầm
H['BC_DIEN_THOAI'] = R(-260, -150, 260, 150) + [e for i in range(12) for e in TO(tay[0][i], tay[0][i + 1], tay[1][i + 1], tay[1][i])] + [e for k in (1, -1) for e in TO((-205 * k, -60), (-95 * k, -60), (-95 * k, 0), (-175 * k, 30), (-205 * k, 0))]
loe = [(-155 + 405 * i / 8, 60 + 125 * (i / 8) ** 2) for i in range(9)]
H['BC_LOA_NEN'] = R(-290, -65, -215, 65) + R(-215, -85, -155, 85) + P(*loe) + P(*[(x, -y) for x, y in loe]) + R(250, -200, 280, 200)
# ---- chữa cháy bằng nước ----
H['SPR_DRENCHER'] = C(0, 0, 200) + L(-60, 125, 60, 125) + L(0, 125, 0, 60) + P((-60, 60), (60, 60), (0, -30), kin=True) + L(0, -45, 0, -165) + L(-35, -45, -95, -145) + L(35, -45, 95, -145)
H['SPR_VAN_BUOM_TH'] = L(-200, -120, -200, 120) + L(200, -120, 200, 120) + L(-200, -120, 200, 120) + C(0, 0, 30) + L(0, 30, 0, 130) + R(-75, 130, 75, 230) + T('TS', 0, 180, 62) + T('BFS', 0, -205, 90)
H['SPR_VAN_XA'] = VAN(SDO_('VAN_KHOA', 110, giua=False), 'VX')
H['SPR_VAN_TRAN'] = doi(SDO_('VAN_BAO_DONG', 42), 0, 10) + T('DV', 95, -190, 80)
H['SPR_NUT_XA'] = NUT('NX', TO((0, 75), (-42, -15), (-30, -48), (0, -62), (30, -48), (42, -15)))
H['HVT_GIAM_AP'] = xoay(SDO_('VAN_GIAM_AP', 72, giua=False)) + T('PRA', 0, -210, 90)  # cùng hình VAN_GIAM_AP, khác chữ
H['HVT_NUT_BOM'] = NUT('NB', TO((75, 0), (-42, 65), (-42, -65)))
H['VAN_CONG'] = VAN(SDO_('VAN_CONG', 95, giua=False), 'VC')
H['VAN_BUOM'] = L(-200, -120, -200, 120) + L(200, -120, 200, 120) + L(-200, -120, 200, 120) + C(0, 0, 30) + L(0, 30, 0, 190) + L(0, 190, 130, 190) + T('VB', 0, -205, 90)
H['VAN_BI'] = P((-200, -120), (-200, 120), (-52.2, 31.3), (-52.2, -31.3), kin=True) + P((200, -120), (200, 120), (52.2, 31.3), (52.2, -31.3), kin=True) + C(0, 0, 60.9) + L(0, 60.9, 0, 190) + L(0, 190, 130, 190) + T('BV', 0, -205, 90)
H['VAN_GIAM_AP'] = xoay(SDO_('VAN_GIAM_AP', 72, giua=False)) + T('PRV', 0, -210, 90)
H['VAN_AN_TOAN'] = L(0, 0, 0, 80) + P((-75, 80), (75, 80), (0, 220), kin=True) + P((-140, 145), (-140, 295), (0, 220), kin=True) + L(-140, 220, -215, 220) + P((0, 220), (0, 250), (-45, 268), (45, 303), (-45, 338), (45, 373), (0, 391), (0, 425)) + L(-55, 425, 55, 425) + T('SV', 150, 330, 90)  # van góc có lò xo, gốc ở chân vào
H['VAN_PHAO'] = doi(SDO_('VAN_PHAO', 80), 0, 50) + T('VP', 0, -100, 90)
H['Y_LOC'] = VAN(SDO_('Y_LOC', 95, giua=False), '')[:-1] + T('YL', -90, -210, 90)
H['KHOP_MEM'] = [e for k in (1, -1) for e in L(200 * k, -150, 200 * k, 150) + P(*[(x, k * (80 + 60 * math.sin(math.pi * x / 200) ** 2)) for x in range(-200, 201, 10)])]  # hai mặt bích, thân cao su hai múi
H['RO_HUT'] = doi(SDO_('RO_HUT', 130), -75, 0) + T('RH', 165, 0, 90)
H['DH_AP'] = doi(SDO_('DONG_HO', 75), -110, 0) + T('DHA', 85, -60, 85)
H['DH_LUU_LUONG'] = C(0, 0, 160) + L(-280, 0, -160, 0) + MT(160, 0, 280, 0) + T('FM', 0, 0, 120)
H['CT_AP'] = SDO_('CONG_TAC_AP', 105)
for e in H['CT_AP']:
    if 't' in e: e['t'] = 'PS'
H['NUOC_BAO_MUC'] = R(-130, 60, 130, 210) + T('LS', 0, 135, 100) + L(0, 210, 0, 250) + L(-80, 60, -80, -50) + L(0, 60, 0, -130) + L(80, 60, 80, -210)
H['NUOC_LAY'] = HONG() + [e for k in (1, -1) for e in L(130 * k, 250, 215 * k, 250) + L(215 * k, 180, 215 * k, 320)] + T('LN2', 0, 250, 80)
H['NUOC_HOP_VOI'] = R(-260, -180, 260, 180) + C(-110, 0, 110) + C(-110, 0, 75) + C(-110, 0, 40) + P((0, 0), (0, -140), (60, -140)) + TO((60, -120), (60, -160), (150, -150), (150, -130)) + T('HV', 130, 50, 100)
H['NUOC_HO_VAN'] = R(-240, -240, 240, 240) + R(-200, -200, 200, 200) + doi(NO(0, 0, 130, 75) + L(0, 0, 0, 90) + L(-45, 90, 45, 90), 0, 55) + T('HVN', 0, -110, 90)
H['NUOC_TRU'] = TRU() + T('TR', 0, -235, 110)  # có chữ vì bản vẽ mẫu dùng cùng hình này cho cả họng tiếp nước (NUOC_TIEP, chữ TN)
H['SPR_CTDC'] = L(0, 0, 0, 150) + C(0, 285, 135) + T('FS', 0, 285, 120)  # gốc ở chân cần, chạm ống
H['HVT_HONG_KHO'] = HONG() + L(0, 380, 0, 450) + L(-65, 450, 65, 450) + L(130, 250, 200, 250) + L(200, 185, 200, 315) + T('HK', 0, 250, 110)
H['NUOC_TRUC_DUNG'] = C(0, 0, 200) + C(0, 0, 130)
H['NUOC_BON_MOI'] = P((-170, 90), (-170, -190), (170, -190), (170, 90), *cung(0, 90, 170, 0, 180, ry=70)[1:-1], kin=True) + SONG(-170, 170, 0, 12, 4) + TO((-32, 75), (32, 75), (0, 22)) + T('BNM', 0, -100, 90) + L(0, 160, 0, 210) + L(0, -190, 0, -240)  # không có mẫu hình, chữ BNM theo hồ sơ thật; dấu mực nước để khỏi đọc ra bình màng
H['NUOC_TU_HT'] = TU('HTB', R(-150, -65, 150, 65) + doi(bom, -75, 0, .6) + L(0, 25, 115, 25) + L(0, -20, 80, -20))
H['NUOC_MUI_TEN'] = P((-125, -36), (110, -36), (110, -75), (275, 0), (110, 75), (110, 36), (-125, 36), kin=True) + P((-270, 130), (-230, 148), (-170, 215), (-170, -215))  # số 1 là nét mảnh, cao gần 3 lần đầu mũi tên như bản vẽ mẫu
H['VAN_THUONG_DONG'] = TO((-200, -120), (-200, 120), (0, 0)) + TO((200, -120), (200, 120), (0, 0)) + L(0, 0, 0, 190) + L(-90, 190, 90, 190) + T('NC', 0, -205, 90)
H['VAN_DIEN_TU'] = NO(0, 0) + L(0, 0, 0, 130) + R(-75, 130, 75, 280) + T('S', 0, 205, 110)
H['VAN_DONG_CO'] = NO(0, 0) + L(0, 0, 0, 120) + C(0, 205, 85) + T('M', 0, 205, 85)
H['KINH_QUAN_SAT'] = L(-250, 0, -130, 0) + C(0, 0, 130) + A(-65, 0, 65, 180, 0) + A(65, 0, 65, 180, 360) + L(130, 0, 250, 0) + T('KQS', 0, -178, 75)
H['PK_RAC_CO'] = L(0, -150, 0, 150) + [e for k in (1, -1) for e in L(65 * k, -95, 65 * k, 95) + L(65 * k, 0, 200 * k, 0)]
H['PK_CON_THU'] = P((-120, -140), (-120, 140), (120, 60), (120, -60), kin=True) + L(-200, 0, -120, 0) + L(120, 0, 200, 0)
H['SPR_VAN_KT'] = L(-290, 60, -230, 60) + TO((-230, -5), (-230, 125), (-130, 60)) + TO((-30, -5), (-30, 125), (-130, 60)) + L(-130, 60, -130, 160) + L(-180, 160, -80, 160) + L(-30, 60, 20, 60) + C(100, 60, 80) + A(60, 60, 40, 0, 180) + A(140, 60, 40, 180, 360) + P((180, 60), (250, 60), (250, 0)) + MT(250, 0, 250, -150, 80, 32) + T('KT', 0, -125, 120)  # van, mắt kính, miệng xả
H['FOAM_DAU'] = C(0, 0, 150) + L(-230, -230, 230, 230) + L(-230, 230, 230, -230) + T('FOAM', 0, -257, 85)
# ---- chữa cháy khí ----
H['KHI_BINH'] = BINH(0, 110, -260, 150) + R(-25, 150, 25, 195) + MT(25, 172, 150, 172, 55, 24) + L(-70, 215, 70, 215) + L(0, 195, 0, 215) + T('KB', 0, -60, 95)
H['KHI_DAU'] = C(0, 0, 90) + T('KP', 0, 0, 70) + [e for g in range(0, 360, 45) for e in MT(110 * math.cos(math.radians(g)), 110 * math.sin(math.radians(g)), 220 * math.cos(math.radians(g)), 220 * math.sin(math.radians(g)), 50, 20)]
H['KHI_TU'] = TU('TXK', C(0, 0, 28) + [e for g in range(0, 360, 45) for e in L(40 * math.cos(math.radians(g)), 40 * math.sin(math.radians(g)), 78 * math.cos(math.radians(g)), 78 * math.sin(math.radians(g)))])
H['KHI_NUT_XA'] = NUT('NXK', C(0, 0, 80) + TO(*cung(0, 0, 50, 0, 345, n=23)))
H['KHI_NUT_HOAN'] = NUT('NTD', TO((-45, -55), (-12, -55), (-12, 55), (-45, 55)) + TO((12, -55), (45, -55), (45, 55), (12, 55)))
H['KHI_DEN'] = R(-260, -170, 260, 170) + doi(TO(*cung(0, 0, 60, 0, 180)) + L(-90, 0, 90, 0) + [e for g in (20, 55, 90, 125, 160) for e in L(75 * math.cos(math.radians(g)), 75 * math.sin(math.radians(g)), 110 * math.cos(math.radians(g)), 110 * math.sin(math.radians(g)))], 0, 30) + T('DXK', 0, -80, 95)
H['KHI_TREO'] = L(-130, 270, 130, 270) + L(0, 270, 0, 190) + C(0, 70, 120) + T('BTT', 0, 70, 75) + L(-30, 190, 30, 190) + R(-30, -80, 30, -50) + MT(0, -95, 0, -240) + MT(-40, -95, -130, -225) + MT(40, -95, 130, -225)
# ---- hút khói, tăng áp: gió đi theo +X như HK_VAN, HK_QUAT ----
def QUAT(ten, vo): return doi(C(0, 0, 150) + CANH(150) + vo + MT(-290, 0, -165, 0) + MT(165, 0, 290, 0), 0, 50) + T(ten, 0, -185, 95)
H['QUAT_HUT_KHOI'] = QUAT('QHK', R(-160, -160, 160, 160))
H['QUAT_MAI'] = R(-160, -160, 160, 160) + C(0, 0, 145) + C(0, 0, 45) + [e for g in range(0, 360, 30) for e in L(45 * math.cos(math.radians(g)), 45 * math.sin(math.radians(g)), 145 * math.cos(math.radians(g)), 145 * math.sin(math.radians(g)))]  # quạt gắn mái nhìn từ trên
H['QUAT_BU_KHI'] = QUAT('QBK', [])
H['QUAT_TANG_AP'] = doi(CANH(120) + P(*cung(0, 0, 160, 90, 360), (160, 30), kin=False) + P((0, 160), (190, 160), (190, 30), (160, 30)) + MT(200, 95, 300, 95) + MT(-290, 0, -175, 0), 0, 30) + T('QTA', 0, -205, 95)
H['TU_QUAT'] = TU('TQ', C(0, 0, 78) + CANH(78))
def KHUNG_MG(): return R(-230, -230, 230, 230) + R(-195, -195, 195, 195)
H['MIENG_HUT'] = KHUNG_MG() + [e for a, b in ((1, 1), (1, -1), (-1, 1), (-1, -1)) for e in MT(195 * a, 195 * b, 85 * a, 85 * b, 65, 26)] + T('MH', 0, 0, 90)
H['MIENG_CAP'] = KHUNG_MG() + [e for a, b in ((1, 1), (1, -1), (-1, 1), (-1, -1)) for e in MT(85 * a, 85 * b, 190 * a, 190 * b, 65, 26)] + T('MC', 0, 0, 90)
H['MIENG_BU'] = R(-260, 60, 260, 200) + [e for x in range(-200, 201, 50) for e in L(x, 60, x, 200)] + [e for x in (-180, 0, 180) for e in MT(x, 45, x, -90)] + T('MBK', 0, -170, 95)
H['LOUVER'] = R(-70, -200, 70, 200) + [e for y in range(-150, 151, 60) for e in L(-55, y - 25, 55, y + 25)] + MT(-90, 0, -260, 0) + MT(90, 0, 260, 0) + T('LV', 170, -130, 95)
H['VAN_MFD'] = VG('MFD', [e for y in (-112, -37, 38, 113) for e in L(-42, y - 28, 42, y + 28) + C(0, y, 9)] + L(0, 150, 0, 175) + R(-60, 175, 60, 285) + T('M', 0, 230, 75), 55)
H['VAN_FD'] = VG('FD', TO((-80, -150), (80, 150), (80, -150)))
H['VAN_OBD'] = VG('OBD', [e for i, y in enumerate((-112, -37, 38, 113)) for e in L(-50, y - (30 if i % 2 else -30), 50, y + (30 if i % 2 else -30))])
H['VAN_VCD'] = VG('VCD', L(-50, -110, 50, 110) + C(0, 0, 18) + L(0, 150, 0, 200) + L(0, 200, 90, 235) + A(0, 200, 100, 0, 60))
H['VAN_GIO_1C'] = VG('NRD', C(-60, 125, 14) + L(-52, 113, 60, -140) + L(-80, -150, -80, 150))
H['VAN_XA_AP'] = VG('PRD', L(-80, 0, 80, 0) + C(-60, 130, 12) + L(-52, 121, 30, 20) + C(-60, -20, 12) + L(-52, -29, 30, -130) + TO((18, 10), (42, 10), (42, 40), (18, 40)) + TO((18, -140), (42, -140), (42, -110), (18, -110)))
H['CB_CHENH_AP'] = C(0, 40, 140) + T('ΔP', 0, 40, 95) + L(-140, 40, -250, 40) + L(140, 40, 250, 40) + T('+', -210, 90, 70) + L(195, 90, 235, 90) + T('CBA', 0, -165, 90)
H['TIEU_AM'] = R(-270, -170, 270, 170) + SONG(-270, 270, 120, 28, 6) + SONG(-270, 270, -120, 28, 6) + MT(-250, 0, -150, 0) + MT(150, 0, 250, 0) + T('TAM', 0, 0, 85)
H['CUA_TROI'] = R(-240, -200, 240, 120) + P((-240, 120), (-190, 230), (190, 230), (240, 120)) + [e for x in (-130, 0, 130) for e in MT(x, -70, x, 100)] + T('CTR', 0, -135, 85)
H['NUT_KHOI'] = NUT('NK', [e for y in (-35, 0, 35) for e in SONG(-70, 70, y, 13, 2)])
# ---- đèn, bình, dụng cụ ----
H['DEN_SUCO'] = R(-250, -195, 250, 45) + C(-150, 135, 90) + C(150, 135, 90) + T('EM', 0, -75, 160)
H['DEN_EXIT'] = R(-280, -150, 280, 150) + T('EXIT', 0, 0, 160)
H['BC_CHI_THI_NGOAI'] = R(-230, -200, 230, 200) + CHAM(0, 72, 42) + TIA(0, 72, 62, 100, *range(0, 360, 45)) + T('FIRE', 0, -115, 120)  # chỉ thị ngoài nhà (TCVN 7568-14, 5.11.3.2): đèn đặc có tia trên chữ FIRE
H['DEN_FIRE'] = R(-230, -5, 230, 165) + T('FIRE', 0, 80, 110) + A(0, 165, 72, 0, 180, n=30) + TIA(0, 165, 100, 138, 45, 90, 135) + L(0, -5, 0, -110) + doi(TRU(), 0, -200, .6)  # không có mẫu. Đèn FIRE gắn trên trụ nước; không bỏ trụ: hộp FIRE kèm đèn ở 3 công trình mẫu là thiết bị chỉ thị báo cháy ngoài nhà (TCVN 7568-14, 5.11.3.2)
H['BINH_BOT'] = BINH_TG() + T('ABC', 0, -200, 110)
H['BINH_CO2'] = BINH_TG() + TO((-115, -60), (115, -60), (0, 140)) + T('CO2', 0, -200, 110)
H['BINH_KE'] = R(-300, -130, 300, 170) + L(0, -130, 0, 170) + [e for x in (-150, 150) for e in P((x - 115, -95), (x + 115, -95), (x, 105), kin=True)] + TO((-300, -160), (300, -160), (300, -130), (-300, -130))
H['DEN_EXIT_HUONG'] = R(-290, -120, 290, 120) + T('EXIT', -90, 0, 110) + MT(110, 0, 265, 0, 90, 55)
H['DEN_EXIT_THAP'] = R(-250, -60, 250, 160) + T('EXIT', 0, 50, 120) + MT(0, -75, 0, -190, 80, 40) + L(-280, -200, 280, -200) + [e for x in range(-240, 281, 80) for e in L(x, -200, x - 40, -240)]
H['DEN_TRAM_BOM'] = R(-270, -140, 270, 140) + doi(DEN(85), -160, 0) + T('DTB', 95, 0, 100)
H['DEN_SO_DO'] = R(-250, -200, 250, 200) + P((-210, 160), (210, 160), (210, -60), (-210, -60), kin=True) + L(-70, 160, -70, 80) + L(70, 160, 70, 80) + L(-210, 80, -110, 80) + L(110, 80, 210, 80) + MT(-170, 10, 180, 10) + T('SDTN', 0, -130, 85)
H['BINH_XE'] = BINH(0, 110, -170, 170) + R(-25, 170, 25, 210) + P((25, 195), (170, 195), (170, 20)) + TO((158, 20), (182, 20), (195, -50), (145, -50)) + C(-105, -215, 45) + C(105, -215, 45) + T('BX', 0, 0, 95)
H['BINH_NUOC'] = BINH(-30, 110, -250, 150) + R(-55, 150, -5, 185) + L(-90, 215, 40, 235) + L(-30, 185, -30, 224) + P((-5, 170), (130, 170), (130, 20)) + TO((118, 20), (142, 20), (155, -50), (105, -50)) + T('BN', -30, -60, 95)
H['BINH_NQ'] = P((-180, -240), (180, -240), (180, 180), (120, 240), (-180, 240), kin=True) + P((120, 240), (120, 180), (180, 180)) + L(-130, 60, 130, 60) + L(-130, 10, 130, 10) + L(-130, -40, 130, -40) + T('NQ', -40, 145, 100) + L(-130, -90, 130, -90) + L(-130, -140, 40, -140)
H['DC_PHA_DO'] = doi(RIU(), 0, 60, 1.3) + T('PD', 0, -185, 95)
H['DC_TU'] = TU('TPD', doi(RIU(), 0, 0, .55))
# ---- điện, ngăn cháy, chống sét ----
H['DIEN_TU_UT'] = TU('TUT', SET_())
H['DIEN_ATS'] = R(-250, -200, 250, 200) + L(-120, 200, -120, 140) + C(-120, 126, 14) + L(120, 200, 120, 140) + C(120, 126, 14) + L(-112, 112, -6, 22) + C(0, 10, 14) + L(0, -4, 0, -40) + T('ATS', 0, -115, 100)
H['DIEN_MAY_PHAT'] = C(0, 50, 190) + T('G', 0, 95, 130) + SONG(-60, 60, -45, 22, 1) + T('MPD', 0, -210, 95)
H['DIEN_TU_DEN'] = TU('TDS', DEN(72))
H['DIEN_CB'] = L(0, 260, 0, 110) + L(-25, 85, 25, 135) + L(-25, 135, 25, 85) + L(0, -110, -110, 90) + L(0, -110, 0, -260) + C(0, -110, 12) + T('CB', 95, 0, 85)
H['DIEN_CAT'] = R(-250, -200, 250, 200) + doi(SET_(1.2), 0, 80) + L(-110, 0, 110, 165) + T('CDC', 0, -115, 100)
H['CUA_CC'] = TO((-250, -200), (-200, -200), (-200, -140), (-250, -140)) + TO((200, -200), (250, -200), (250, -140), (200, -140)) + R(-200, -170, -170, 200) + A(-200, -170, 370, 0, 90) + T('CCC', -20, -60, 95)
H['MAN_CC'] = TO((-280, 40), (-230, 40), (-230, 120), (-280, 120)) + TO((230, 40), (280, 40), (280, 120), (230, 120)) + C(-180, 80, 50) + C(-180, 80, 22) + [e for x in range(-110, 200, 80) for e in L(x, 80, x + 50, 80)] + MT(-100, 20, 120, 20) + T('MNC', 0, -80, 100)
H['SET_KIM'] = L(0, -110, 0, 120) + TO((0, 230), (-28, 120), (28, 120)) + L(-90, -110, 90, -110) + [e for g in (20, 55, 125, 160) for e in L(70 * math.cos(math.radians(g)), 150 + 70 * math.sin(math.radians(g)), 150 * math.cos(math.radians(g)), 150 + 150 * math.sin(math.radians(g)))] + T('KTS', 0, -180, 90)
H['SET_COC'] = C(0, 60, 150) + doi(DAT(), 0, 60, 1.2) + T('COC', 0, -165, 90)
H['SET_HOP'] = R(-200, -200, 200, 200) + doi(DAT(), 0, 90) + T('HTD', 0, -110, 100)

# ---- kiểm: đủ mã, cỡ, tâm, chữ đè nét ----
font = fitz.Font(fontfile='C:/Windows/Fonts/arial.ttf')
VT = {x['ma']: x for x in json.load(open(W + '03_DU_LIEU/vat_tu.json', encoding='utf-8-sig'))['vat_tu']}
def hopchu(e):  # chữ hoa Arial: cao chữ = 0,716 cỡ chữ
    w = font.text_length(e['t'], e['h'] / .716); x, y = e['p']; return x - w / 2, y - e['h'] / 2, x + w / 2, y + e['h'] / 2
def doan(e):
    p = e.get('pl') or e.get('to')
    if p: return [(p[i], p[(i + 1) % len(p)]) for i in range(len(p) if e.get('kin') or 'to' in e else len(p) - 1)]
    if 'c' in e: q = cung(*e['c'], 0, 360, n=48); return list(zip(q, q[1:]))
    return []
def cat(a, b, h, le=6):
    x1, y1, x2, y2 = h[0] - le, h[1] - le, h[2] + le, h[3] + le; t0, t1 = 0, 1; dx, dy = b[0] - a[0], b[1] - a[1]
    for p, q in ((-dx, a[0] - x1), (dx, x2 - a[0]), (-dy, a[1] - y1), (dy, y2 - a[1])):
        if abs(p) < 1e-9:
            if q < 0: return False
        elif p < 0: t0 = max(t0, q / p)
        else: t1 = min(t1, q / p)
    return t0 <= t1
def quat(p): return [(a[0] - p[0][0]) * (b[1] - p[0][1]) - (b[0] - p[0][0]) * (a[1] - p[0][1]) for a, b in zip(p[1:], p[2:])]  # diện tích có dấu từng tam giác mà ThuVien.cs tô
NEO = ('SPR_DAU_UP_SD', 'SPR_DAU_DOWN_SD', 'SPR_CTDC', 'SPR_VAN_XK', 'VAN_AN_TOAN', 'NUOC_LAY', 'HVT_HONG_KHO')  # gốc ở chân chạm ống, không ở giữa hình
def kiem():
    n = 0
    for m, h in H.items():
        ds = [q for e in h for d in doan(e) for q in d]; hc = [hopchu(e) for e in h if 't' in e]
        x = [q[0] for q in ds] + [v for c in hc for v in (c[0], c[2])]; y = [q[1] for q in ds] + [v for c in hc for v in (c[1], c[3])]
        w, c = max(x) - min(x), max(y) - min(y); mx, my = (max(x) + min(x)) / 2, (max(y) + min(y)) / 2; loi = []
        g = m[:-3] if m[-3:] == '_SD' else m
        if g not in VT or VT[g]['loai'] != 'block': loi.append('ma la')
        if not 390 <= max(w, c) <= 610: loi.append('co %d x %d' % (w, c))
        if m not in NEO and (abs(mx) > 45 or abs(my) > (90 if m[:4] == 'VAN_' or m in ('Y_LOC', 'HVT_GIAM_AP') else 45)):  # van: gốc nằm trên trục ống, chữ ở dưới
            loi.append('lech %d,%d' % (mx, my))
        for k in hc:
            if any(cat(a, b, k) for e in h for a, b in doan(e)): loi.append('chu dinh net')
        if any(min(q) < -1 and max(q) > 1 for e in h if 'to' in e for q in [quat(e['to'])]): loi.append('mien to lom, CAD to sai')  # ảnh nháp tô đa giác nên không thấy
        if loi: n += 1; print(m, '; '.join(loi))
    print(len(H), 'hinh,', n, 'can xem')
kiem()
v = VT.values(); cu = json.loads(open(F, encoding='utf-8').read())['hinh']
print('ma block chua co hinh:', [x['ma'] for x in v if x['loai'] == 'block' and x['ma'] not in H and x['ma'] not in cu and not x['ma'].startswith('SPR_VAN_OSY_')])
if 'ghi' in sys.argv:
    d = json.load(open(F, encoding='utf-8')); d['hinh'].update(H)
    open(F, 'w', encoding='utf-8', newline='').write(json.dumps(d, ensure_ascii=False, separators=(',', ':'))); print('da ghi', len(d['hinh']), 'khoa')
# ảnh xem nháp
O, K, Q = 170, 10, 190; ds = list(H); doc = fitz.open(); p = doc.new_page(width=O * K, height=Q * ((len(ds) + K - 1) // K)); p.draw_rect(p.rect, fill=(.16, .17, .2), color=None)
for i, m in enumerate(ds):
    cx, cy, k = i % K * O + O / 2, i // K * Q + 82 + (0 if m not in NEO else -52 if m == 'SPR_DAU_DOWN_SD' else 54), .25; X = lambda q: fitz.Point(cx + q[0] * k, cy - q[1] * k)
    for e in H[m]:
        if 'pl' in e: p.draw_polyline([X(q) for q in e['pl']] + ([X(e['pl'][0])] if e.get('kin') else []), color=(0, 1, 1), width=.8)
        if 'c' in e: p.draw_circle(X(e['c']), e['c'][2] * k, color=(0, 1, 1), width=.8)
        if 'to' in e: p.draw_polyline([X(q) for q in e['to']], color=(0, 1, 1), fill=(0, 1, 1), width=.1, closePath=True)
        if 't' in e: x1, y1, x2, y2 = hopchu(e); p.insert_text(X((x1, y1)), e['t'], fontsize=e['h'] / .716 * k, fontname='ar', fontfile='C:/Windows/Fonts/arial.ttf', color=(1, 1, 0))
    p.draw_circle(fitz.Point(cx, cy), 1.3, color=(1, 0, 0), fill=(1, 0, 0)); p.insert_text((i % K * O + 4, i // K * Q + 180), m, fontsize=11, color=(1, 1, 1))
p.get_pixmap(dpi=72).save(sys.argv[1])
if 'soi' in sys.argv:  # tìm chỗ trống cho chữ DV
    h = [e for e in H['SPR_VAN_TRAN'] if 't' not in e]
    for x in range(60, 200, 10):
        for y in range(-260, -120, 10):
            k = hopchu({'t': 'DV', 'p': [x, y], 'h': 80})
            if not any(cat(a, b, k) for e in h for a, b in doan(e)): print((x, y), end=' ')
