// Cong hoi quy da giac "nhan dien gian phong": chay rai_phong chi_vung cach "tu" (mac dinh nguoi dung nhan; --cach khoi | cu de ep) tung tang (nhu moc_A/ban.js), doc vung du_dinh,
// so voi dap an cong_vung/dap_an.json bang IoU. Moi vung dich lay vung may IoU lon nhat, KHOP khi IoU >= dap_an.nguong.
// Nhom "duyet" (nguoi dung duyet): k < dich => LOI. Moi vung dich co "iou" luu (do voi plugin luc ghi): tut > NG_TUT => dong TUT + LOI, tang > NG_TUT
// => dong TANG (cap nhat dap an bang --ghi_iou, khong loi); "thua" luu = so vung may khong ghep dich nao VA IoU < 0,01 voi moi dich, nay nhieu hon => LOI;
// "n_may" luu = so vung may, nay nhieu hon => SO VUNG MAY + LOI (vung them cham dich), it hon ma khong TUT => nhac; thieu iou / thua / n_may => LOI "chua luu iou";
// khop ma IoU < NG_YEU => KHOP YEU.
// Nhom "chup" (chup trang thai may, chua duyet): GIU khi so vung bang nhau va ghep mot-mot moi vung IoU >= NG_CHUP, khong thi DOI (can nguoi xem).
// Ma thoat 1: co ca duyet LOI, ca khong ket qua / kq.loi / kq bi cat (con), hoac ca chup DOI (tru khi --ghi_chup). Nguong dung chung moi ca, khong chinh rieng.
// Chay (tu goc repo, PowerShell): node 07_CAD\04_KIEM_THU\cong_vung.cjs [--tu_thu] [--cach khoi] [--dll <TKPCCC.Cad.dll co san>] [--ghi_chup] [--ghi_iou]
//   --tu_thu: chi chay phep tu thu.  --ghi_chup: ghi lai da giac nhom chup = ket qua may hien tai (chi khi nguoi dung xem DOI va chap nhan).
//   --ghi_iou: ghi lai "iou", "thua", "n_may" nhom duyet = do hien tai (chi khi TANG / sua plugin co chu y; KHONG doi dich).
//   Co ca khong ket qua / loi / bi cat => khong ghi gi ca; co TUT / DOI van ghi (nguoi chu dong nhan so moi), in ten ca doi.
// Thieu DWG => BO QUA. Thu muc chay: %TKPCCC_THU%\tkpccc_cong_vung (thu muc tin cay, accoreconsole chi NETLOAD duoc tu do; khong dat bien thi C:\TKPCCC_THU).
const fs = require('fs'), cp = require('child_process'), path = require('path');
const GOC = path.resolve(__dirname, '..', '..'), FDA = path.join(__dirname, 'cong_vung', 'dap_an.json');
const ACAD = process.env.ACAD_DIR || 'C:\\Program Files\\Autodesk\\AutoCAD 2021', FW = process.env.WINDIR + '\\Microsoft.NET\\Framework64\\v4.0.30319';
const T = path.join(process.env.TKPCCC_THU || 'C:\\TKPCCC_THU', 'tkpccc_cong_vung'), BUOC = 1; // mm: buoc hang quet tinh dien tich giao
const NG_CHUP = 0.995, NG_TUT = 0.005, NG_YEU = 0.99;

// shortcut: dien tich lay mau theo hang ngang cach BUOC mm (doan x chinh xac): moi canh ngang sai toi BUOC / H (H = chieu cao phong theo Y, mm),
//   <= 0,001 khi H >= 1 m (nho hon NG_TUT); phong hep hon 1 m theo Y thi tich phan dung theo dai giua cac tung do dinh.
// shortcut: polyline so nhu day cung (doc gi vung khong tra bulge; 19/12 dich va 260 vung may deu khong cung, m2 may = dien tich day cung <= 0,005),
//   khi co dong "CUNG?" (m2 may lech dien tich day cung > 0,02) thi them bulge vao doc gi vung (Spec.cs) roi chia cung thanh doan o day.
function doan(p, y) {
  const xs = [];
  for (let i = 0; i < p.length; i++) {
    const [xa, ya] = p[i ? i - 1 : p.length - 1], [xb, yb] = p[i];
    if ((ya > y) !== (yb > y)) xs.push(xa + (y - ya) * (xb - xa) / (yb - ya));
  }
  xs.sort((a, b) => a - b);
  const r = [];
  for (let i = 0; i + 1 < xs.length; i += 2) r.push([xs[i], xs[i + 1]]);
  return r;
}
const dai = r => r.reduce((s, [a, b]) => s + b - a, 0);
function giao(r1, r2) {
  let s = 0, i = 0, j = 0;
  while (i < r1.length && j < r2.length) {
    s += Math.max(0, Math.min(r1[i][1], r2[j][1]) - Math.max(r1[i][0], r2[j][0]));
    if (r1[i][1] < r2[j][1]) i++; else j++;
  }
  return s;
}
const hop = p => [Math.min(...p.map(q => q[0])), Math.min(...p.map(q => q[1])), Math.max(...p.map(q => q[0])), Math.max(...p.map(q => q[1]))];
function iou(a, b) {
  const ha = hop(a), hb = hop(b);
  if (ha[0] >= hb[2] || hb[0] >= ha[2] || ha[1] >= hb[3] || hb[1] >= ha[3]) return 0;
  let sa = 0, sb = 0, sg = 0;
  for (let y = (Math.floor(Math.min(ha[1], hb[1]) / BUOC) + 0.5) * BUOC; y < Math.max(ha[3], hb[3]); y += BUOC) {
    const ra = doan(a, y), rb = doan(b, y);
    sa += dai(ra); sb += dai(rb); sg += giao(ra, rb);
  }
  const u = sa + sb - sg;
  return u > 0 ? sg / u : 0; // da giac det (khong hang quet nao) => 0, khong NaN
}
const dt = p => Math.abs(p.reduce((s, q, i) => { const r = p[i ? i - 1 : p.length - 1]; return s + q[0] * r[1] - r[0] * q[1]; }, 0)) / 2e6;
const tam = p => hop(p).reduce((s, v, i) => (s[i % 2] += v / 2, s), [0, 0]).map(Math.round).join(',');
// Moi vung dich: vung may IoU lon nhat (2 dich duoc chung 1 vung may: bep + P.102). thua = vung may khong khop dich nao va gan nhu khong cham dich nao.
function soDich(vung, may, nguong) {
  const tot = vung.map(p => { const s = may.map(q => iou(p, q)), v = Math.max(...s, 0); return { j: v > 0 ? s.indexOf(v) : -1, v }; });
  const dung = new Set(tot.filter(t => t.v >= nguong).map(t => t.j));
  return { tot, thua: may.map((q, j) => j).filter(j => !dung.has(j) && vung.every(p => iou(p, may[j]) < 0.01)) };
}
// Ghep mot-mot tham lam theo IoU giam dan: IoU cua vung A[i] voi vung B duoc ghep (0 = khong ghep duoc).
function ghep(A, B) {
  const cap = [], ra = A.map(() => 0), daB = new Set();
  A.forEach((p, i) => B.forEach((q, j) => { const v = iou(p, q); if (v > 0) cap.push([v, i, j]); }));
  for (const [v, i, j] of cap.sort((a, b) => b[0] - a[0])) if (!ra[i] && !daB.has(j)) { ra[i] = v; daB.add(j); }
  return ra;
}
const giu = (A, B) => A.length === B.length && ghep(A, B).every(v => v >= NG_CHUP);
const nhanVung = (v, luu, nguong) => [v < luu - NG_TUT ? 'TUT' : v > luu + NG_TUT ? 'TANG' : '', v >= nguong && v < NG_YEU ? 'KHOP YEU' : ''].filter(Boolean);
// Ket qua ca thu i cua mot goi (ops 2i = rai_phong, 2i+1 = doc): { may } hoac { loi } (khong ket qua, thao tac loi, doc bi cat o tran 40 dong).
function ketQua(kq, i) {
  const d = kq && kq.doc && kq.doc[i], l = ((kq && kq.loi) || []).filter(x => x.i < 0 || Math.floor(x.i / 2) === i);
  if (!d || !d.ds) return { loi: 'khong co ket qua' };
  if (l.length) return { loi: 'loi ' + l.map(x => x.op + ': ' + x.ly_do).join('; ') };
  if (d.con) return { loi: 'ket qua bi cat (con ' + d.con + ')' };
  return { may: d.ds };
}
// Cham mot ca duyet: c = ca dap an (vung, dich, iou, thua, n_may), zs = vung may ({p, m2, hop}). ghiIou: dang ghi lai thi thieu so luu khong loi.
function xetDuyet(c, zs, nguong, ghiIou) {
  const may = zs.map(z => z.p), s = soDich(c.vung, may, nguong), dong = [], cuKhop = [], cuLech = [], n = { yeu: 0, lech: 0, tut: 0, tang: 0 };
  const chuaLuu = !c.iou || c.iou.length !== c.vung.length || c.thua === undefined || c.n_may === undefined;
  s.tot.forEach(({ j, v }, i) => {
    const p = c.vung[i], luu = chuaLuu ? undefined : c.iou[i], mo = `dich ${dt(p).toFixed(2)} tam ${tam(p)} | may ${j < 0 ? '-' : zs[j].m2.toFixed(2)} IoU ${v.toFixed(3)}`;
    if (v < nguong) { n.lech++; dong.push('  LECH ' + mo); }
    for (const t of nhanVung(v, luu, nguong)) { if (t === 'TUT') n.tut++; else if (t === 'TANG') n.tang++; else n.yeu++; dong.push(`  ${t} ${mo}` + (t === 'KHOP YEU' ? '' : ` (luu ${luu.toFixed(3)})`)); }
    // tieu chi cu train/dich.py: |m2| <= 0,05 va hop lech <= 60 mm
    const hp = hop(p), cu = zs.some(z => Math.abs(z.m2 - dt(p)) <= 0.05 && z.hop.every((u, i) => Math.abs(u - hp[i]) <= 60));
    (cu ? cuKhop : cuLech).push(v);
  });
  s.thua.forEach(j => dong.push(`  THUA may ${zs[j].m2.toFixed(2)} tam ${tam(may[j])}`));
  const k = c.vung.length - n.lech, thuaNhieu = s.thua.length > c.thua, nhieuVung = may.length > c.n_may, loiLuu = chuaLuu && !ghiIou;
  if (thuaNhieu) dong.push(`  THUA NHIEU HON: ${s.thua.length} > luu ${c.thua}`);
  if (nhieuVung) dong.push(`  SO VUNG MAY ${may.length} (luu ${c.n_may})`);
  if (may.length < c.n_may && !n.tut) dong.push(`  so vung may ${may.length} < luu ${c.n_may} (khong TUT): nguoi xem xong thi chay --ghi_iou`);
  const ok = k >= c.dich && !n.tut && !thuaNhieu && !nhieuVung && !loiLuu;
  dong.push(`  do nguong: tieu chi cu ${cuKhop.length}/${c.vung.length}; IoU min vung khop cu ${cuKhop.length ? Math.min(...cuKhop).toFixed(3) : '-'}, max vung lech cu ${cuLech.length ? Math.max(...cuLech).toFixed(3) : '-'}`);
  return { ok, dong, tut: n.tut, nhac: n.tang > 0 || s.thua.length < c.thua || (may.length < c.n_may && !n.tut),
    tom: `KHOP ${k}/${c.vung.length} (dich ${c.dich}/${c.vung.length}) KHOP YEU ${n.yeu} LECH ${n.lech} THUA ${s.thua.length} (luu ${c.thua === undefined ? '-' : c.thua}) ` +
      `MAY ${may.length} (luu ${c.n_may === undefined ? '-' : c.n_may}) ` + (loiLuu ? 'chua luu iou ' : '') + (ok ? 'DAT' : 'LOI'),
    luu: { iou: s.tot.map(t => +t.v.toFixed(3)), thua: s.thua.length, n_may: may.length } };
}

function tuThu() {
  const vuong = (x, y, c) => [[x, y], [x + c, y], [x + c, y + c], [x, y + c]];
  const L = [[0, 0], [2000, 0], [2000, 1000], [1000, 1000], [1000, 2000], [0, 2000]]; // L 3 m2 trong vuong 4 m2
  const cn = (x, y, w, h) => [[x, y], [x + w, y], [x + w, y + h], [x, y + h]], z = p => ({ p, m2: dt(p), hop: hop(p) }), duyet = (c, zs) => xetDuyet(c, zs, 0.9, false);
  const c1 = { vung: [vuong(0, 0, 1000)], dich: 1, iou: [1], thua: 0, n_may: 1 };
  const A = [vuong(0, 0, 1000), vuong(500, 0, 1000)], tron = g => g.map(v => +v.toFixed(3)).join(' '), sd = soDich([A[0]], [A[0], vuong(3000, 0, 1000)], 0.9);
  const ca = [[iou(vuong(0, 0, 1000), vuong(500, 0, 1000)), 1 / 3, 'vuong lech nua'], [iou(L, vuong(0, 0, 2000)), 0.75, 'da giac lom trong hop'],
    [iou(L, vuong(1000, 1000, 1000)), 0, 'khac lom cua L'], [iou(L, L.slice().reverse()), 1, 'nguoc chieu'], [iou(vuong(0, 0, 1000), vuong(3000, 0, 1000)), 0, 'xa nhau'],
    [nhanVung(0.92, 0.933, 0.9).join(), 'TUT,KHOP YEU', 'tut + khop yeu'], [nhanVung(0.95, 0.933, 0.9).join(), 'TANG,KHOP YEU', 'tang'],
    [nhanVung(0.264, 0.264, 0.9).join(), '', 'lech giu nguyen'], [nhanVung(0.996, 1, 0.9).join(), '', 'tut trong dung sai'], [nhanVung(0.98, undefined, 0.9).join(), 'KHOP YEU', 'chua luu iou'],
    [tron(ghep([A[0], A[0]], A)), '1 0.333', 'ghep mot-mot: 2 vung trung khong cung 1 vung may'], [giu(A, A.slice().reverse()), true, 'chup giu khi doi thu tu'],
    [giu(A, [A[0], vuong(510, 0, 1000)]), false, 'chup doi khi 1 vung lech 10 mm'], [giu(A, [A[0]]), false, 'chup doi khi khac so vung'],
    [sd.thua.join() + '|' + sd.tot[0].j, '1|0', 'thua = vung may xa moi dich'], [soDich([A[0]], A, 0.9).thua.join(), '', 'vung may cham dich khong tinh thua'],
    // BUOC: phong 1500 x 1750 (day y 0,25), canh tren doi 19 mm (y 1750,25 => 1769,25) / 1 mm (=> 1751,25); BUOC 20 ra 1,000 / 0,989
    [iou(cn(0, 0.25, 1500, 1750), cn(0, 0.25, 1500, 1769)), 1750 / 1769, 'canh doi 19 mm'], [iou(cn(0, 0.25, 1500, 1750), cn(0, 0.25, 1500, 1751)), 1750 / 1751, 'canh doi 1 mm'],
    [iou(cn(0, 0, 1000, 0.4), cn(0, 0, 1000, 0.4)), 0, 'det => 0 khong NaN'], [soDich([A[0]], [vuong(3000, 0, 1000)], 0.9).tot[0].j, -1, 'khong vung may nao cham => j -1'],
    [duyet(c1, [z(A[0])]).ok, true, 'duyet dat'], [duyet(c1, [z(A[0]), z(A[0])]).dong.join().includes('SO VUNG MAY 2 (luu 1)'), true, 'vung may trung them => SO VUNG MAY'],
    [duyet(c1, [z(A[0]), z(A[0])]).ok, false, 'vung trung => LOI'], [duyet(c1, [z(A[0]), z(vuong(-1000, -1000, 5000))]).ok, false, 'vung bao ca tang => LOI'],
    [duyet(c1, [z(A[0]), z(vuong(100, 100, 200))]).ok, false, 'vung nho trong dich => LOI'],
    [[duyet(Object.assign({}, c1, { n_may: 2 }), [z(A[0])])].map(r => r.ok + ' ' + r.nhac).join(), 'true true', 'it vung may khong TUT => nhac'],
    [duyet(Object.assign({}, c1, { iou: undefined }), [z(A[0])]).tom.slice(-16), 'chua luu iou LOI', 'thieu iou => LOI'],
    [duyet(Object.assign({}, c1, { iou: [1, 1] }), [z(A[0])]).ok, false, 'iou khac do dai vung => LOI'], [duyet(Object.assign({}, c1, { n_may: undefined }), [z(A[0])]).ok, false, 'thieu n_may => LOI'],
    [xetDuyet(Object.assign({}, c1, { iou: undefined }), [z(A[0])], 0.9, true).ok, true, '--ghi_iou: thieu iou khong loi'],
    [ketQua(null, 0).loi, 'khong co ket qua', 'khong kq.json'], [ketQua({ doc: [{ ds: [] }] }, 1).loi, 'khong co ket qua', 'thieu doc ca 1'],
    [ketQua({ doc: [{ ds: [], con: 3 }] }, 0).loi, 'ket qua bi cat (con 3)', 'doc bi cat'], [ketQua({ doc: [{ ds: [] }], loi: [{ i: 0, op: 'rai_phong', ly_do: 'x' }] }, 0).loi, 'loi rai_phong: x', 'kq.loi ca nay'],
    [ketQua({ doc: [{ ds: [] }, { ds: [] }], loi: [{ i: 1, op: 'doc', ly_do: 'x' }] }, 1).may.length, 0, 'kq.loi ca khac khong tinh'], [!!ketQua({ doc: [{ ds: [] }], loi: [{ i: -1, op: 'spec', ly_do: 'x' }] }, 0).loi, true, 'kq.loi ca goi']];
  const sai = ca.filter(([v, k]) => typeof k === 'number' ? Math.abs(v - k) > 1e-3 : v !== k);
  console.log('tu thu IoU + phan loai: ' + (sai.length ? 'LOI ' + sai.map(c => c[2] + ' ' + c[0]).join('; ') : 'DAT ' + ca.length + ' phep'));
  if (sai.length) process.exit(3);
}
tuThu();
if (process.argv.includes('--tu_thu')) process.exit(0);

const da = JSON.parse(fs.readFileSync(FDA, 'utf8'));
const ca = da.duyet.map(c => Object.assign({ nhom: 'duyet' }, c)).concat(da.chup.map(c => Object.assign({ nhom: 'chup' }, c)));
fs.mkdirSync(T, { recursive: true });
const t0 = Date.now(), iDll = process.argv.indexOf('--dll'), iCach = process.argv.indexOf('--cach'), CACH = iCach > 0 ? process.argv[iCach + 1] : 'tu';
if (iDll > 0) fs.copyFileSync(process.argv[iDll + 1], T + '\\TKPCCC.Cad.dll');
else { // build nhu chay_thu.ps1: moi 07_CAD\NN_*\cad\*.cs va 07_CAD\NN_*\NN_*\cad\*.cs + HangDoi.cs, tru 20_Tinh_PCCC (khong vao plugin)
  try { fs.unlinkSync(T + '\\TKPCCC.Cad.dll'); } catch (e) { } // build hong thi khong chay nham DLL cu; chi xoa o nhanh build (--dll co the tro dung file nay)
  const C = path.join(GOC, '07_CAD'), cs = [], cad = d => fs.existsSync(path.join(d, 'cad')) && fs.readdirSync(path.join(d, 'cad')).filter(f => f.endsWith('.cs')).forEach(f => cs.push(path.join(d, 'cad', f)));
  for (const a of fs.readdirSync(C).filter(f => /^\d\d_/.test(f) && f !== '20_Tinh_PCCC' && fs.statSync(path.join(C, f)).isDirectory())) {
    cad(path.join(C, a));
    for (const b of fs.readdirSync(path.join(C, a)).filter(f => /^\d\d_/.test(f) && fs.statSync(path.join(C, a, f)).isDirectory())) cad(path.join(C, a, b));
  }
  const r = cp.spawnSync(FW + '\\csc.exe', ['/nologo', '/target:library', '/platform:x64', '/codepage:65001', '/out:' + T + '\\TKPCCC.Cad.dll',
    '/r:' + ACAD + '\\acdbmgd.dll', '/r:' + ACAD + '\\accoremgd.dll', '/r:' + FW + '\\System.Web.Extensions.dll', '/r:System.Core.dll', '/r:System.IO.Compression.dll', '/r:System.Management.dll',
    '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', ...cs, path.join(C, '05_NEN_TANG', 'chung', 'HangDoi.cs')], { encoding: 'utf8' });
  if (r.status !== 0) { console.log('BIEN DICH LOI ' + (r.error ? r.error.message : 'ma ' + r.status) + '\n' + (r.stdout || '').split('\n').filter(l => / error /.test(l)).slice(0, 5).join('\n')); process.exit(1); }
}
for (const [f, d] of [['vat_tu.json', '03_DU_LIEU'], ['khoang_cach_rai.json', '03_DU_LIEU'], ['PCCC_Blocks.dwg', '07_CAD/15_THU_VIEN_BLOCK/01_PCCC']])
  fs.copyFileSync(path.join(GOC, d, f), path.join(T, f));

// VoAcad.cs: kich ban ket o cho hoi diem thi nam cho toi qua gio, khong doc EOF roi keu bip vo tan (da lam sap may 23/12, 24/12).
const VO = T + '\\accoreconsole.exe';
if (cp.spawnSync(FW + '\\csc.exe', ['/nologo', '/platform:x64', '/out:' + VO, path.join(__dirname, 'VoAcad.cs')]).status !== 0) { console.log('BIEN DICH VoAcad LOI'); process.exit(1); }

// Mot accoreconsole cho moi DWG, cac tang theo thu tu ban.js (khung tang tang dan theo x).
const env = Object.assign({}, process.env, { TKPCCC_CAI_DAT: T + '\\cai_dat.json', TKPCCC_RAI_MOT_BUOC: '1', ACAD_GOC: ACAD });
const dwgs = [...new Set(ca.map(c => c.dwg))];
// canh_may.ps1: tat accoreconsole ket o cho hoi diem truoc khi no lam sap may (nhu chay_thu.ps1); tu thoat khi node thoat.
cp.spawnSync('powershell', ['-NoProfile', '-Command', `Start-Process powershell -WindowStyle Hidden -ArgumentList '-NoProfile -ExecutionPolicy Bypass -File "${path.join(__dirname, 'canh_may.ps1').replace(/'/g, "''")}" -Cha ${process.pid} -ThuMuc "${T}"'`], { stdio: 'ignore' });
dwgs.forEach((dwg, k) => {
  const ds = ca.filter(c => c.dwg === dwg).sort((a, b) => a.hop[0] - b.hop[0]), goc = path.join(GOC, dwg);
  if (!fs.existsSync(goc)) { ds.forEach(c => c.bo = 'thieu ' + dwg); return; }
  const ten = 'b' + k, ops = [];
  ds.forEach((c, i) => { c.i = i; ops.push({ op: 'rai_phong', ma: 'BC_KHOI', hop: c.hop, chi_vung: true, cach: CACH }, { op: 'doc', gi: 'vung', hop: c.hop, l: 'PCCC_VUNG', du_dinh: true }); });
  fs.writeFileSync(`${T}\\${ten}.json`, JSON.stringify({ ops }));
  fs.copyFileSync(goc, `${T}\\${ten}.dwg`);
  try { fs.unlinkSync(`${T}\\${ten}.kq.json`); } catch (e) { }
  fs.writeFileSync(`${T}\\${ten}.scr`, ['INSUNITS', '4', 'NETLOAD', `"${T}\\TKPCCC.Cad.dll"`, 'PCCC_SPEC', `${T}\\${ten}.json`, '_.QSAVE', '_.QUIT', '_Y', ''].join('\r\n'));
  const out = fs.openSync(`${T}\\${ten}.out.txt`, 'w');
  cp.spawnSync(VO, ['/i', `${T}\\${ten}.dwg`, '/s', `${T}\\${ten}.scr`, '/l', 'en-US'], { cwd: T, env, stdio: ['ignore', out, 'ignore'], timeout: 400000 });
  fs.closeSync(out);
  let kq = null;
  try { kq = JSON.parse(fs.readFileSync(`${T}\\${ten}.kq.json`, 'utf8').replace(/^\uFEFF/, '')); } catch (e) { }
  ds.forEach(c => { const r = ketQua(kq, c.i); c.may = r.may; c.cach = ((kq && kq.rai && kq.rai[c.i]) || {}).cach; if (r.loi) c.loi = `${r.loi} (${T}\\${ten}.out.txt)`; });
});

const ghiChup = process.argv.includes('--ghi_chup'), ghiIou = process.argv.includes('--ghi_iou');
const ra = [], dem = { duyet: [0, 0, 0], chup: [0, 0, 0] }, hong = [], doi = [];
let khoi = '', nhac = false;
for (const c of ca) {
  if (khoi !== c.nhom) { khoi = c.nhom; ra.push(khoi === 'duyet' ? `== DUYET (nguoi dung duyet), nguong IoU ${da.nguong} ==` : '== CHUP (trang thai may, CHUA duyet) =='); }
  const nhan = `${c.ten} ${c.tang}${c.cach ? ' [' + c.cach + ']' : ''}: `, d = dem[c.nhom];
  if (c.bo) { ra.push(nhan + 'BO QUA (' + c.bo + ')'); d[2]++; continue; }
  if (c.loi) { ra.push(nhan + 'LOI (' + c.loi + ')'); d[1]++; hong.push(nhan.slice(0, -2)); continue; }
  const may = c.may.map(z => z.p), dong = [];
  c.may.filter(z => Math.abs(z.m2 - dt(z.p)) > 0.02).forEach(z => dong.push(`  CUNG? may ${z.m2.toFixed(2)} day cung ${dt(z.p).toFixed(2)} tam ${tam(z.p)} (IoU so day cung)`));
  if (c.nhom === 'chup') {
    const g = ghep(c.vung, may), ok = giu(c.vung, may);
    ra.push(nhan + `${ok ? 'GIU' : 'DOI (can nguoi xem)'} may ${may.length} / chup ${c.vung.length} vung, IoU ghep min ${Math.min(1, ...g).toFixed(3)}`, ...dong);
    g.forEach((v, i) => { if (v < NG_CHUP) ra.push(`  DOI chup ${dt(c.vung[i]).toFixed(2)} tam ${tam(c.vung[i])} IoU ghep ${v.toFixed(3)}`); });
    d[ok ? 0 : 1]++;
    if (!ok) doi.push(nhan.slice(0, -2));
    if (ghiChup) da.chup.find(x => x.dwg === c.dwg && x.tang === c.tang).vung = may;
    continue;
  }
  const r = xetDuyet(c, c.may, da.nguong, ghiIou), x = da.duyet.find(x => x.dwg === c.dwg && x.tang === c.tang);
  ra.push(nhan + r.tom, ...dong, ...r.dong);
  d[r.ok ? 0 : 1]++;
  nhac = nhac || r.nhac;
  if (JSON.stringify([x.iou, x.thua, x.n_may]) !== JSON.stringify([r.luu.iou, r.luu.thua, r.luu.n_may])) doi.push(nhan.slice(0, -2) + (r.tut ? ' (TUT)' : ''));
  if (ghiIou) Object.assign(x, r.luu);
}
ra.push(`TONG duyet: DAT ${dem.duyet[0]} LOI ${dem.duyet[1]} BO QUA ${dem.duyet[2]} | chup: GIU ${dem.chup[0]} DOI ${dem.chup[1]} BO QUA ${dem.chup[2]} | ${Math.round((Date.now() - t0) / 1000)} giay`);
if (hong.length) ra.push(`KHONG KET QUA / LOI / BI CAT ${hong.length} ca: ${hong.join(', ')}`);
if (nhac && !ghiIou) ra.push('NHAC: co TANG / thua giam / so vung may giam: nguoi xem xong thi chay --ghi_iou');
console.log(ra.join('\n'));
if ((ghiChup || ghiIou) && hong.length) console.log('KHONG GHI dap an: co ca khong ket qua / loi / bi cat');
else if (ghiChup || ghiIou) { // moi ca mot khoi, moi vung mot dong: diff de doc
  console.log('ca doi so (duyet: iou / thua / n_may khac so luu; chup: DOI): ' + (doi.length ? doi.join(', ') : '-'));
  const mot = c => '  {' + Object.keys(c).map(f => JSON.stringify(f) + ': ' + (f === 'vung' ? '[\n' + c[f].map(p => '   ' + JSON.stringify(p)).join(',\n') + ']' : JSON.stringify(c[f]))).join(', ') + '}';
  fs.writeFileSync(FDA, '{\n' + Object.keys(da).map(k => JSON.stringify(k) + ': ' + (Array.isArray(da[k]) ? '[\n' + da[k].map(mot).join(',\n') + '\n]' : JSON.stringify(da[k]))).join(',\n') + '\n}\n');
  console.log('da ghi lai ' + (ghiChup ? 'nhom chup ' : '') + (ghiIou ? 'iou + thua + n_may nhom duyet ' : '') + FDA);
}
process.exit(dem.duyet[1] || hong.length || (dem.chup[1] && !ghiChup) ? 1 : 0);
