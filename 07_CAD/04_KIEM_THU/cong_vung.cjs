// Cong hoi quy da giac "nhan dien gian phong": chay rai_phong chi_vung cach khoi tung tang (nhu moc_A/ban.js), doc vung du_dinh,
// so voi dap an cong_vung/dap_an.json bang IoU. Moi vung dich lay vung may IoU lon nhat, KHOP khi IoU >= dap_an.nguong.
// Nhom "duyet" (nguoi dung duyet): k < dich => LOI, ma thoat 1. Nhom "chup" (chup trang thai may, chua duyet): doi => "DOI (can nguoi xem)", chi bao o dong tong.
// Chay (tu goc repo, PowerShell): node 07_CAD\04_KIEM_THU\cong_vung.cjs [--tu_thu] [--dll <TKPCCC.Cad.dll co san>] [--ghi_chup]
//   --tu_thu: chi chay phep tu thu IoU.  --ghi_chup: ghi lai da giac nhom chup = ket qua may hien tai (chi khi nguoi dung xem DOI va chap nhan).
// Thiet DWG => BO QUA. Thu muc chay: C:\TKPCCC_THU\tkpccc_cong_vung (thu muc tin cay, accoreconsole chi NETLOAD duoc tu C:\TKPCCC_THU).
const fs = require('fs'), cp = require('child_process'), path = require('path');
const GOC = path.resolve(__dirname, '..', '..'), FDA = path.join(__dirname, 'cong_vung', 'dap_an.json');
const ACAD = process.env.ACAD_DIR || 'C:\\Program Files\\Autodesk\\AutoCAD 2021', FW = process.env.WINDIR + '\\Microsoft.NET\\Framework64\\v4.0.30319';
const T = 'C:\\TKPCCC_THU\\tkpccc_cong_vung', BUOC = 20; // mm: buoc hang quet tinh dien tich giao

// shortcut: dien tich lay mau theo hang ngang cach BUOC mm (doan x chinh xac), du cho IoU 2 chu so; bo cung (bulge) cua polyline.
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
  return sg / (sa + sb - sg);
}
const dt = p => Math.abs(p.reduce((s, q, i) => { const r = p[i ? i - 1 : p.length - 1]; return s + q[0] * r[1] - r[0] * q[1]; }, 0)) / 2e6;
const tam = p => hop(p).reduce((s, v, i) => (s[i % 2] += v / 2, s), [0, 0]).map(Math.round).join(',');

function tuThu() {
  const vuong = (x, y, c) => [[x, y], [x + c, y], [x + c, y + c], [x, y + c]];
  const L = [[0, 0], [2000, 0], [2000, 1000], [1000, 1000], [1000, 2000], [0, 2000]]; // L 3 m2 trong vuong 4 m2
  const ca = [[iou(vuong(0, 0, 1000), vuong(500, 0, 1000)), 1 / 3, 'vuong lech nua'], [iou(L, vuong(0, 0, 2000)), 0.75, 'da giac lom trong hop'],
    [iou(L, vuong(1000, 1000, 1000)), 0, 'khac lom cua L'], [iou(L, L.slice().reverse()), 1, 'nguoc chieu'], [iou(vuong(0, 0, 1000), vuong(3000, 0, 1000)), 0, 'xa nhau']];
  const sai = ca.filter(([v, k]) => Math.abs(v - k) > 1e-3);
  console.log('tu thu IoU: ' + (sai.length ? 'LOI ' + sai.map(c => c[2] + ' ' + c[0]).join('; ') : 'DAT ' + ca.length + ' phep'));
  if (sai.length) process.exit(3);
}
tuThu();
if (process.argv.includes('--tu_thu')) process.exit(0);

const da = JSON.parse(fs.readFileSync(FDA, 'utf8'));
const ca = da.duyet.map(c => Object.assign({ nhom: 'duyet' }, c)).concat(da.chup.map(c => Object.assign({ nhom: 'chup' }, c)));
fs.mkdirSync(T, { recursive: true });
const t0 = Date.now(), iDll = process.argv.indexOf('--dll');
if (iDll > 0) fs.copyFileSync(process.argv[iDll + 1], T + '\\TKPCCC.Cad.dll');
else { // build nhu chay_thu.ps1: moi 07_CAD\NN_*\cad\*.cs va 07_CAD\NN_*\NN_*\cad\*.cs + HangDoi.cs
  const C = path.join(GOC, '07_CAD'), cs = [], cad = d => fs.existsSync(path.join(d, 'cad')) && fs.readdirSync(path.join(d, 'cad')).filter(f => f.endsWith('.cs')).forEach(f => cs.push(path.join(d, 'cad', f)));
  for (const a of fs.readdirSync(C).filter(f => /^\d\d_/.test(f) && fs.statSync(path.join(C, f)).isDirectory())) {
    cad(path.join(C, a));
    for (const b of fs.readdirSync(path.join(C, a)).filter(f => /^\d\d_/.test(f) && fs.statSync(path.join(C, a, f)).isDirectory())) cad(path.join(C, a, b));
  }
  const r = cp.spawnSync(FW + '\\csc.exe', ['/nologo', '/target:library', '/platform:x64', '/codepage:65001', '/out:' + T + '\\TKPCCC.Cad.dll',
    '/r:' + ACAD + '\\acdbmgd.dll', '/r:' + ACAD + '\\accoremgd.dll', '/r:' + FW + '\\System.Web.Extensions.dll', '/r:System.Core.dll', '/r:System.Management.dll',
    '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', ...cs, path.join(C, '05_NEN_TANG', 'chung', 'HangDoi.cs')], { encoding: 'utf8' });
  if (r.status) { console.log('BIEN DICH LOI\n' + (r.stdout || '').split('\n').filter(l => / error /.test(l)).slice(0, 5).join('\n')); process.exit(1); }
}
for (const [f, d] of [['vat_tu.json', '03_DU_LIEU'], ['khoang_cach_rai.json', '03_DU_LIEU'], ['PCCC_Blocks.dwg', '07_CAD/15_THU_VIEN_BLOCK/01_PCCC']])
  fs.copyFileSync(path.join(GOC, d, f), path.join(T, f));

// Mot accoreconsole cho moi DWG, cac tang theo thu tu ban.js (khung tang tang dan theo x).
const env = Object.assign({}, process.env, { TKPCCC_CAI_DAT: T + '\\cai_dat.json', TKPCCC_RAI_MOT_BUOC: '1' });
const dwgs = [...new Set(ca.map(c => c.dwg))];
dwgs.forEach((dwg, k) => {
  const ds = ca.filter(c => c.dwg === dwg).sort((a, b) => a.hop[0] - b.hop[0]), goc = path.join(GOC, dwg);
  if (!fs.existsSync(goc)) { ds.forEach(c => c.bo = 'thieu ' + dwg); return; }
  const ten = 'b' + k, ops = [];
  ds.forEach((c, i) => { c.i = i; ops.push({ op: 'rai_phong', ma: 'BC_KHOI', hop: c.hop, chi_vung: true, cach: 'khoi' }, { op: 'doc', gi: 'vung', hop: c.hop, l: 'PCCC_VUNG', du_dinh: true }); });
  fs.writeFileSync(`${T}\\${ten}.json`, JSON.stringify({ ops }));
  fs.copyFileSync(goc, `${T}\\${ten}.dwg`);
  try { fs.unlinkSync(`${T}\\${ten}.kq.json`); } catch (e) { }
  fs.writeFileSync(`${T}\\${ten}.scr`, ['INSUNITS', '4', 'NETLOAD', `"${T}\\TKPCCC.Cad.dll"`, 'PCCC_SPEC', `${T}\\${ten}.json`, '_.QSAVE', '_.QUIT', '_Y', ''].join('\r\n'));
  const out = fs.openSync(`${T}\\${ten}.out.txt`, 'w');
  cp.spawnSync(ACAD + '\\accoreconsole.exe', ['/i', `${T}\\${ten}.dwg`, '/s', `${T}\\${ten}.scr`, '/l', 'en-US'], { cwd: T, env, stdio: ['ignore', out, 'ignore'], timeout: 400000 });
  fs.closeSync(out);
  const kq = fs.existsSync(`${T}\\${ten}.kq.json`) ? JSON.parse(fs.readFileSync(`${T}\\${ten}.kq.json`, 'utf8').replace(/^\uFEFF/, '')) : null;
  ds.forEach(c => { c.may = kq && kq.doc && kq.doc[c.i] ? kq.doc[c.i].ds : null; if (!c.may) c.bo = `khong co ket qua (${T}\\${ten}.out.txt)`; });
});

const ra = [], dem = { duyet: [0, 0, 0], chup: [0, 0, 0] };
let khoi = '';
for (const c of ca) {
  if (khoi !== c.nhom) { khoi = c.nhom; ra.push(khoi === 'duyet' ? `== DUYET (nguoi dung duyet), nguong IoU ${da.nguong} ==` : '== CHUP (trang thai may, CHUA duyet) =='); }
  const nhan = `${c.ten} ${c.tang}: `, d = dem[c.nhom];
  if (c.bo) { ra.push(nhan + 'BO QUA (' + c.bo + ')'); d[2]++; continue; }
  const may = c.may.map(z => z.p), lech = [], cuKhop = [], cuLech = [];
  let k = 0;
  const dung = new Set();
  for (const p of c.vung) {
    const s = may.map(q => iou(p, q)), j = s.indexOf(Math.max(...s, 0)), v = j < 0 ? 0 : s[j];
    if (v >= da.nguong) { k++; dung.add(j); } else lech.push(`  LECH dich ${dt(p).toFixed(2)} tam ${tam(p)} | may ${j < 0 ? '-' : c.may[j].m2.toFixed(2)} IoU ${v.toFixed(3)}`);
    if (c.nhom === 'duyet') { // tieu chi cu train/dich.py: |m2| <= 0,05 va hop lech <= 60 mm
      const hp = hop(p), cu = c.may.some(z => Math.abs(z.m2 - dt(p)) <= 0.05 && z.hop.every((u, i) => Math.abs(u - hp[i]) <= 60));
      (cu ? cuKhop : cuLech).push(v);
    }
  }
  const thua = c.may.filter((z, j) => !dung.has(j) && c.vung.every(p => iou(p, z.p) < 0.01)).map(z => `  THUA may ${z.m2.toFixed(2)} tam ${tam(z.p)}`);
  const ky = c.nhom === 'duyet' ? c.dich : c.vung.length, ok = k >= ky && (c.nhom === 'duyet' || (thua.length === 0 && c.may.length === c.vung.length));
  ra.push(nhan + `KHOP ${k}/${c.vung.length} (${c.nhom === 'duyet' ? 'dich' : 'chup'} ${ky}/${c.vung.length}) ` + (ok ? 'DAT' : c.nhom === 'duyet' ? 'LOI' : `DOI (can nguoi xem) may ${c.may.length} vung`));
  ra.push(...lech, ...thua);
  if (c.nhom === 'duyet') ra.push(`  do nguong: tieu chi cu ${cuKhop.length}/${c.vung.length}; IoU min vung khop cu ${cuKhop.length ? Math.min(...cuKhop).toFixed(3) : '-'}, max vung lech cu ${cuLech.length ? Math.max(...cuLech).toFixed(3) : '-'}`);
  d[ok ? 0 : 1]++;
  if (c.nhom === 'chup' && process.argv.includes('--ghi_chup')) da.chup.find(x => x.dwg === c.dwg && x.tang === c.tang).vung = may;
}
ra.push(`TONG duyet: DAT ${dem.duyet[0]} LOI ${dem.duyet[1]} BO QUA ${dem.duyet[2]} | chup: GIU ${dem.chup[0]} DOI ${dem.chup[1]} BO QUA ${dem.chup[2]} | ${Math.round((Date.now() - t0) / 1000)} giay`);
console.log(ra.join('\n'));
if (process.argv.includes('--ghi_chup')) { // moi ca mot khoi, moi vung mot dong: diff de doc
  const mot = c => '  {' + Object.keys(c).map(f => JSON.stringify(f) + ': ' + (f === 'vung' ? '[\n' + c[f].map(p => '   ' + JSON.stringify(p)).join(',\n') + ']' : JSON.stringify(c[f]))).join(', ') + '}';
  fs.writeFileSync(FDA, '{\n' + Object.keys(da).map(k => JSON.stringify(k) + ': ' + (Array.isArray(da[k]) ? '[\n' + da[k].map(mot).join(',\n') + '\n]' : JSON.stringify(da[k]))).join(',\n') + '\n}\n');
  console.log('da ghi lai nhom chup: ' + FDA);
}
process.exit(dem.duyet[1] ? 1 : 0);
