#!/bin/bash
# Ca bo quet cuoi dot D (dan lai / xoay / lat / cat khuc ong, nha doi xung, dau ngang nhau o hang cuoi, mach hong rieng, GGA, K19, bat bien), 10 tien trinh, khoang 4 phut.
# quet_het.sh [thu muc 19_TINH_TOAN_PCCC can quet]. Ket qua: %TEMP%/tt_quet/<gio>/tong.txt, doc cac so "doi", "sai", "loi" phai bang 0. Bien cua ma khac ma main thi phai chay lai.
D="$(cd "$(dirname "$0")" && pwd)"; G="$(cd "${1:-$D/../../..}" && pwd)"; N="q$(date +%m%d_%H%M%S)"; X="$(cygpath "$TEMP")/tt_quet"; K="$X/$N"; mkdir -p "$K"
powershell -NoProfile -ExecutionPolicy Bypass -File "$(cygpath -w "$D/bd.ps1")" -G19 "$(cygpath -w "$G")" -Exe $N > "$K/bd.txt" 2>&1 || { cat "$K/bd.txt"; exit 1; }
export TKPCCC_TT_DIR="$(cygpath -w "$G")" TKPCCC_DU_LIEU="$(cygpath -w "$G/../..")" K E="$X/$N.exe"
xargs -P 10 -L 1 bash -c 't=$0; "$E" "$@" > "$K/$t.txt" 2>&1; echo "$t: $(grep -vE "loi: " "$K/$t.txt" | tail -4 | tr "\n" " " | cut -c1-500)" >> "$K/tong.txt"' <<'DS'
ck1 cat 0 300 9
ck2 cat 300 600 9
ck3 cat 600 900 9
ck4 cat 900 1200 9
ck5 cat 1200 1500 9
14b 14 120 400
14c 14 400 680
ntb nt 200 1500
vn1 vnho 4 1 1
1b 1 1000 5000 2
lat0 lat 0 400 0
lat1 lat 400 700 0
lat2 lat 700 1000 0
lat3 lat 1000 1300 0
cat1 ve 0 2000 3
cat2 ve 2000 4000 3
2b 2 0 1400
nho1 nho 3 3 1
nho3 nho 5 2 3
xoayb xoay 0 1500
s2 RvS2
td0 TdLat 0 250
td1 TdLat 250 500
td2 TdLat 500 750
td3 TdLat 750 1000
vn3 vnho 5 1 17
vn4 vnho 4 2 17
gl2 nho 4 2 1 lat
15b 15 0 1500
veb ve 0 1500 2
gl1 nho 3 3 3 lat
gl4 nho 5 2 7 lat
gl5 vnho 4 1 5 lat
gl6 vnho 3 2 5 lat
vn2 vnho 3 2 3
gl7 vnho 3 1 1 lat
d0 RvD 0 1500 0
d1 RvD 0 1500 1
16b 16 0 800
l0 RvL 0 1500 250
l1 RvL 1500 3000 300
l3a RvL3 0 1500
l3b RvL3 1500 3000
nho2 nho 4 3 37
gl3 nho 4 3 61 lat
nho4 nho 4 2 1
rvr RvR
12b 12 0 400
c RvC
b3 RvB3
3b 3 0 2500
b2 RvB2
gl8 nho 3 2 1 lat
k0 RvK2 0 1500
k1 RvK2 1500 3000
s1 RvS 0 400
s3 RvS 400 800
s4 RvS 800 1200
s5 RvS 1200 1600
e RvE
20b 20 0 1
g RvG
h RvH
DS
sort "$K/tong.txt" -o "$K/tong.txt"; echo "$K/tong.txt: $(wc -l < "$K/tong.txt") bo"
