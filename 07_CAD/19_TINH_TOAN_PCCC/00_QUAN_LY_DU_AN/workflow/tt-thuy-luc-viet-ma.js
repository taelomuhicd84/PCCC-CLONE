export const meta = {
  name: 'tt-thuy-luc-viet-ma',
  description: 'Viet ma 10_THUY_LUC (19_TINH_TOAN_PCCC) theo KE_HOACH_THUY_LUC.md: W1..Wn theo phu thuoc -> tich hop + test -> review 5 goc + kiem chung -> sua (lap toi khi het loi) -> commit nhanh worktree',
  phases: [
    { title: 'Viet ma', detail: 'song 1: W1 W2 W3 W6 (buoc 0 truoc); song 2: W4 W5; commit moc sau moi song' },
    { title: 'Tich hop', detail: 'xu ly yeu cau doi hop dong, bien dich ca plugin, chay moi bo test' },
    { title: 'Review', detail: '5 goc doc lap' },
    { title: 'Kiem chung', detail: 'phan bien tung loi CHAN / NEN_SUA' },
    { title: 'Sua', detail: 'sua loi da xac nhan, chay lai test' },
    { title: 'Chot', detail: 'test cuoi + commit nhanh tinh-toan-pccc' },
  ],
}

const ROOT = 'C:\\Users\\HP\\OneDrive\\1_Claude\\1_TKPCCC'
const WT = ROOT + '\\07_CAD\\.claude\\worktrees\\tinh-toan-pccc'
const SUBWT = WT + '\\07_CAD\\19_TINH_TOAN_PCCC'
const PLAN = ROOT + '\\07_CAD\\19_TINH_TOAN_PCCC\\00_QUAN_LY_DU_AN\\KE_HOACH_THUY_LUC.md'
const KS = ROOT + '\\07_CAD\\19_TINH_TOAN_PCCC\\00_QUAN_LY_DU_AN\\khao_sat'
const SKILL_CAD = ROOT + '\\07_CAD\\.claude\\skills\\tkpccc-cad-console\\SKILL.md'

if (!args || !args.chia_viec || !args.chia_viec.length) return { loi: 'thieu args.chia_viec (lay tu ket qua thiet ke)' }
const ITEMS = args.chia_viec

const LUAT = `
LUAT CUNG (vi pham = loi CHAN):
- Thiet ke DA CHOT: ${PLAN}. Hop dong giao dien (muc 3) la luat; muc 1 la luong nguoi dung; muc 8 la chia viec. Nguoi dung chot 07/12 11:10 (thang moi mac dinh):
  xuat ra CAD CHI la TRUC DO 2D (khong ve 3D that vao CAD) + khung XEM 3D rieng trong plugin; mang ong: nhanh cut + mang vong + nhieu tang tu noi;
  CO che do tinh nhanh khong ban ve (chep loi thuy_luc.ts); nhap lieu bang HOP THOAI, MOI DONG co nut "?".
- Ma CHI viet trong WORKTREE ${WT} (nhanh tinh-toan-pccc), duong dan hang muc ${SUBWT}\\... ('19/' trong danh sach file = ${SUBWT}\\). KHONG sua cay chinh ${ROOT};
  KHONG sua file chung cua 07_CAD (05_NEN_TANG\\*, Lenh.cs, PackageContents.xml, build.bat, KhoiDongUi.cs, BangChinh.cs, 04_KIEM_THU\\*);
  KHONG git commit / stash / reset / checkout / clean (buoc Chot moi commit). Khong sua 00_QUAN_LY_DU_AN cua 19_ trong worktree.
- C# 5 THUAN: khong $"", ?., ?[], nameof, out var, => tren thanh vien, tuple, using static, khoi tao auto-property, catch when, await trong catch/finally, index initializer.
  File .cs UTF-8. NN_*/cad/*.cs -> TKPCCC.Cad.dll: CHI acdbmgd + accoremgd + System.* (.NET 4.x), KHONG acmgd. NN_*/ui/*.cs -> TKPCCC.UI.dll: duoc acmgd,
  KHONG System.Web.Script.Serialization. File 'thuan' (khong chu 'Autodesk') phai bien dich rieng duoc thanh exe test.
- Tri so quy chuan CHI lay NGUYEN VAN tu ${ROOT}\\01_TRI_THUC\\08_CHUA_CHAY_NUOC\\tcvn-7336-2021-thuy-luc.md, qcvn10-2025-phu-luc-h.md (qua JSON du lieu cua
  hang muc theo thiet ke); KHONG viet cung tri so quy chuan trong ma; khong co nguyen van thi ghi "CHUA CO NGUYEN VAN". Moi buoc tinh trong thuyet minh:
  cong thuc -> ky hieu + don vi -> so thay vao -> ket qua -> can cu (van ban, dieu / bang).
- So nguoi dung nhap kieu VN ("1.200" = 1200, "3,5" = 3,5). File .bat/.ps1 CHI chu ASCII (.ps1 buoc co chu Viet thi UTF-8 BOM).
- Ten lop / lenh / helper KHONG trung 07_CAD\\20_Tinh_PCCC (cay chinh) va plugin chinh (grep truoc khi dat ten).
- Tu kiem trong thu muc tam RIENG %TEMP%\\tt_<ma viec>: khong chay build.bat, khong cai bundle, KHONG dong / tat AutoCAD nguoi dung dang mo, KHONG chay thu_gui.ps1.
  Cach bien dich csc C# 5 + duong dan DLL AutoCAD 2021 + accoreconsole: doc ${SKILL_CAD}.
- Ngu canh cua ban toi ~40 % cua so: dung o viec gan nhat, ghi %TEMP%\\tt_<ma viec>\\bao_cao.md (lam toi dau, buoc tiep), tra ve xong=false.
`

const SCHEMA_CODE = {
  type: 'object',
  properties: {
    ma: { type: 'string' },
    xong: { type: 'boolean' },
    files: { type: 'array', items: { type: 'string' } },
    tu_kiem: { type: 'string' },
    loi_con: { type: 'array', items: { type: 'string' } },
    can_doi_hop_dong: { type: 'array', items: { type: 'string' } },
    loi_thiet_ke: { type: 'array', items: { type: 'string' } },
    ghi_chu: { type: 'array', items: { type: 'string' } },
  },
  required: ['ma', 'xong', 'files', 'tu_kiem', 'loi_con', 'can_doi_hop_dong', 'loi_thiet_ke', 'ghi_chu'],
}

const SCHEMA_TEST = {
  type: 'object',
  properties: {
    tat_ca_dat: { type: 'boolean' },
    lenh_test: { type: 'array', items: { type: 'object', properties: { lenh: { type: 'string' }, ket_qua: { type: 'string' } }, required: ['lenh', 'ket_qua'] } },
    da_sua: { type: 'array', items: { type: 'string' } },
    con_loi: { type: 'array', items: { type: 'string' } },
    ghi_chu: { type: 'array', items: { type: 'string' } },
  },
  required: ['tat_ca_dat', 'lenh_test', 'da_sua', 'con_loi', 'ghi_chu'],
}

const SCHEMA_RV = {
  type: 'object',
  properties: {
    loi: { type: 'array', items: { type: 'object', properties: {
      muc: { type: 'string', enum: ['CHAN', 'NEN_SUA', 'GHI_CHU'] },
      file: { type: 'string' }, dong: { type: 'number' },
      loi: { type: 'string' }, dau_vao: { type: 'string' }, cach_sua: { type: 'string' } },
      required: ['muc', 'file', 'dong', 'loi', 'dau_vao', 'cach_sua'] } },
  },
  required: ['loi'],
}

const SCHEMA_VD = {
  type: 'object',
  properties: { that: { type: 'boolean' }, ly_do: { type: 'string' } },
  required: ['that', 'ly_do'],
}

// ---------- 1. Viet ma theo phu thuoc ----------
phase('Viet ma')
function promptCode(w, tiep) {
  return `${LUAT}
VIEC CUA BAN: ${w.ma} — ${w.ten}
FILE BAN SO HUU (chi tao / sua cac file nay):
- ${w.files.join('\n- ')}
PHU THUOC: ${(w.phu_thuoc || []).join('; ') || '(khong)'}
CACH TU KIEM (theo thiet ke): ${w.kiem}
${tiep ? 'LAN TRUOC CHUA XONG — doc ' + '%TEMP%\\tt_' + w.ma + '\\bao_cao.md va ma da viet, LAM TIEP phan con lai (khong viet lai tu dau). Bao cao lan truoc: ' + JSON.stringify(tiep) : ''}
LAM:
0. BUOC 0 TRUOC TIEN (muc 8 thiet ke): viet ngay phan 'buoc 0' cua ban (kieu du lieu / file ma viec khac can de bien dich) roi moi lam phan con lai.
   Viec cung song dang viet song song trong CUNG worktree: file cua ho co the chua co / dang do — tu kiem bang thu_tinh_toan.ps1 -Chi <file thuan can> -Thu <file thu>
   (W1 viet o buoc 0); chua co thi tam bien dich bang csc trong %TEMP%	t_${w.ma} voi ban nhap chu ky muc 3 (ban nhap de NGOAI worktree), het viec thi kiem lai voi ma that.
1. Doc ${PLAN}: muc 1, muc 3 (hop dong: lam DUNG chu ky, khong tu doi), cac muc noi dung cua viec ban (4 / 5 / 6 / 7), dong ${w.ma} o muc 8.
   Doc bao cao khao sat thiet ke tro toi (${KS}). Viec phu thuoc da xong: doc ma cua ho trong worktree de goi dung (KHONG sua file cua ho).
2. Viet DAY DU, khong de TODO / stub / NotImplementedException / "lam sau"; loi o bien du lieu (ban ve thieu DN, so sai, file du lieu thieu, mang khong noi nguon)
   phai thanh thong bao ro cho nguoi dung, khong nem ngoai le tran.
3. Tu kiem theo 'cach tu kiem' + test cua ban (test kiem so that tinh tay / ca vang, khong kiem chinh no). Chay toi khi DAT; ghi lenh + ket qua THAT vao tu_kiem.
4. Can doi hop dong hoac can sua file cua viec khac: KHONG sua; ghi vao can_doi_hop_dong (file, chu ky cu -> moi, ly do). Thay loi thiet ke: ghi loi_thiet_ke.
Tra ve StructuredOutput.`
}

const reports = {}
function songOf(w) { return w.song || (['W4', 'W5'].indexOf(w.ma) >= 0 ? 2 : 1) }
async function runItem(w) {
  log('Bat dau ' + w.ma + ' — ' + w.ten + ' (song ' + songOf(w) + ')')
  const effort = w.ma === 'W3' ? 'xhigh' : 'high'
  let r = await agent(promptCode(w, null), { label: 'code-' + w.ma, phase: 'Viet ma', schema: SCHEMA_CODE, effort: effort })
  let lan = 0
  while (r && !r.xong && lan < 2) {
    lan++
    log(w.ma + ' chua xong, chay tiep lan ' + lan)
    r = await agent(promptCode(w, r), { label: 'code-' + w.ma + '-tiep' + lan, phase: 'Viet ma', schema: SCHEMA_CODE, effort: effort })
  }
  reports[w.ma] = r
  log(w.ma + (r ? (r.xong ? ' XONG' : ' CHUA XONG') + ', loi_con=' + r.loi_con.length + ', doi_hop_dong=' + r.can_doi_hop_dong.length : ' KHONG CO KET QUA (429/503?)'))
  return r
}
async function moc(nhan, msg) {
  const r = await agent(`Commit MOC trong worktree "${WT}" (nhanh tinh-toan-pccc). KHONG sua file nao.
1. git -C "${WT}" status --short. 2. git add DUNG tung duong dan nam trong 07_CAD/19_TINH_TOAN_PCCC/ (khong 'git add -A' / '.'; KHONG add DLL, exe, pdb, thu muc bundle, file tam).
3. Co thay doi thi commit message ASCII: "${msg}" + dong trong + "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>". KHONG push, KHONG merge, KHONG reset.
Tra ve hash commit (hoac 'khong co thay doi') + danh sach file da add.`, { label: 'moc-' + nhan, phase: 'Viet ma', effort: 'low' })
  log('Moc ' + nhan + ': ' + String(r || 'KHONG CO KET QUA').slice(0, 200))
  return r
}
const SONG = []
ITEMS.forEach(w => { const k = songOf(w); if (SONG.indexOf(k) < 0) SONG.push(k) })
SONG.sort()
for (const k of SONG) {
  const ds = ITEMS.filter(w => songOf(w) === k)
  log('Song ' + k + ': ' + ds.map(w => w.ma).join(' ∥ '))
  await parallel(ds.map(w => () => runItem(w)))
  const thieuSong = ds.filter(w => !reports[w.ma]).map(w => w.ma)
  if (thieuSong.length) return { dung: 'song ' + k + ' thieu ket qua (429/503?) — resume sau', thieu: thieuSong, reports: reports }
  await moc('song' + k, 'Tinh toan PCCC 10_THUY_LUC: moc song ' + k + ' (' + ds.map(w => w.ma).join(', ') + ') chua review')
}

const thieu = ITEMS.filter(w => !reports[w.ma]).map(w => w.ma)
if (thieu.length) return { dung: 'viet ma thieu ket qua (co the het han muc 429) — resume sau reset', thieu: thieu, reports: reports }

// ---------- 2. Tich hop ----------
phase('Tich hop')
log('Tich hop: xu ly yeu cau doi hop dong, bien dich ca plugin, chay moi bo test')
const TEST_RULE = `
CHAY TEST (muc tieu TAT CA DAT):
- Bo test cua hang muc trong ${SUBWT}\\04_KIEM_THU_TINH (theo muc 7 thiet ke: thu_tinh_toan.ps1 ca vang + don vi, thu_cad_tinh.ps1 accoreconsole quet -> tinh -> ve so do + bang).
- Bien dich CA plugin trong worktree: doc ${WT}\\07_CAD\\build.bat TRUOC — chi chay neu no CHI ghi vao ${WT}\\07_CAD\\TKPCCC.bundle (khong cai vao
  %APPDATA% / ProgramData ApplicationPlugins, khong dung bundle cay chinh); neu khong chac thi tu bien dich bang csc nhu build.bat vao thu muc tam.
- Bo test chung trong worktree voi $env:TKPCCC_DU_LIEU='${ROOT}': 07_CAD\\04_KIEM_THU\\chay_thu.ps1, thu_mcp.ps1, va kiem_lien_ket.py (cach chay: ${SKILL_CAD}).
  Loi KHONG do 19_ gay ra (co tu truoc tren main b340f84): chung minh bang file:dong + ly do, ghi con_loi kem chu "CO SAN", khong sua file chung.
  kiem_lien_ket.py: CHAP NHAN dung cac CANH BAO thiet ke da luong truoc (lenh moi chua khai PackageContents / DS_LENH — muc 7.7, 9.1, 9.2 ke hoach), KHONG chap nhan LOI.
- KHONG chay thu_gui.ps1, KHONG dung AutoCAD nguoi dung dang mo.`

const integ = await agent(`${LUAT}
VIEC: TICH HOP toan bo hang muc (buoc nay DUOC sua moi file trong ${SUBWT}; van KHONG sua file chung 07_CAD, KHONG commit).
Bao cao cac viec viet ma (JSON): ${JSON.stringify(reports)}
1. Xu ly HET can_doi_hop_dong + loi_con + loi_thiet_ke: sua ma (doi hop dong thi sua MOI noi goi), dung voi thiet ke ${PLAN}; ghi quyet dinh vao da_sua.
2. Kiem cheo: moi lop / ham trong hop dong muc 3 deu co that va dung chu ky; khong con TODO / stub; lenh trong muc 1 deu co [CommandMethod]; ten khong trung 20_ / plugin chinh.
${TEST_RULE}
3. Sua toi khi TAT CA DAT. Tra ve StructuredOutput.`, { label: 'tich-hop', phase: 'Tich hop', schema: SCHEMA_TEST, effort: 'high' })
if (!integ) return { dung: 'tich hop khong co ket qua (429?) — resume sau reset', reports: reports }
log('Tich hop: tat_ca_dat=' + integ.tat_ca_dat + ', con_loi=' + integ.con_loi.length)
await moc('tich-hop', 'Tinh toan PCCC 10_THUY_LUC: tich hop W1-W6, test ' + (integ.tat_ca_dat ? 'TAT CA DAT' : 'con loi') + ' (truoc review)')

// ---------- 3-5. Review -> kiem chung -> sua, lap toi khi het loi ----------
const LENSES = [
  { key: 'tieu-chuan', goc: `TIEU CHUAN + CONG THUC: moi cong thuc, tri so, don vi, dieu kien DAT / KHONG DAT trong ma, JSON du lieu va file tri thuc 10_THUY_LUC.md doi chieu NGUYEN VAN
 ${ROOT}\\01_TRI_THUC\\08_CHUA_CHAY_NUOC\\tcvn-7336-2021-thuy-luc.md (Phu luc B, Bang 1-4, B.1-B.3, 5.2.x) + qcvn10-2025-phu-luc-h.md + quy tac nguoi dung (skill tkpccc-thuy-luc,
 ${KS}\\F_loi_thuy_luc_port.md). Tri so viet cung trong ma, trich dan sai dieu / bang, don vi lech (MPa / m / bar, l/s / l/min), ca vang sai hoac thieu, thuyet minh thieu buoc.` },
  { key: 'thuat-toan', goc: `THUAT TOAN MANG ONG: dung do thi (dung sai gop nut, tach chu T, gan dau phun, DN tu layer / chu / XData, chieu dai 3D), nhieu tang tu noi ong dung (diem goc,
 cao do san, marker), chon nguon, bo giai nhanh cut + dac tinh nut B.2.8-B.2.11, mang vong B.2.12, chon dau chu dao (lap), vung tinh C07, hong nuoc, bom B.3.8 / B.3.9,
 danh so nut / doan. Tim ca bien lam sai ket qua hoac treo: mang khong noi nguon, doan dai 0, nut trung, vong > 1, DN thieu, vai nghin dau (hieu nang), lap khong hoi tu.
 Tu viet ca thu nho (tinh tay hoac script) de chung minh khi nghi ngo.` },
  { key: 'autocad-csharp', goc: `AUTOCAD API + C# 5 + BUILD: Transaction / DocumentLock (cua so modeless sua ban ve phai khoa tai lieu), Table, layer, RegApp XData, xoa ve lai so do,
 chay duoc trong accoreconsole, cad/ khong dung acmgd, UI goi Cad (phan chieu / delegate) co chay that khong, dang ky lenh khong can sua PackageContents (kiem_lien_ket.py),
 vi pham C# 5, trung ten voi 20_ / plugin chinh, build.bat gom 2 cap, script test .ps1 ASCII, ro ri doi tuong / ngoai le tran lam sap AutoCAD.` },
  { key: 'giao-dien', goc: `GIAO DIEN + THUYET MINH + 3D: hop thoai du dong theo muc 1.2 thiet ke, MOI DONG co nut "?" mo dung muc trong 10_THUY_LUC.md, cot Nguon (Ban ve / Nhap / Mac dinh / Thieu),
 xem lai so quet truoc khi tinh, che do tinh nhanh du luoi nhu web; thuyet minh HTML (moi buoc: cong thuc -> ky hieu + don vi -> so thay -> ket qua -> can cu; in A4; chu Viet
 khong loi ma); khung xem 3D (xoay / zoom / pan, mau theo DN, so nut / doan trung bang); so do truc do 2D tren CAD (layer, nhan, bang Table, xoa ve lai). So VN nhap / hien.` },
  { key: 'day-du-test', goc: `DAY DU + KIEM THU: doi chieu TUNG muc cua thiet ke ${PLAN} (muc 1-8) va 4 diem nguoi dung chot voi ma that: con thieu gi, stub / TODO, chuc nang hua ma khong lam.
 Test co kiem dung dieu can kiem khong (khong tu kiem chinh no, co so tinh tay / ca vang), ca thu nhanh cut / vong / nhieu tang / bat doi xung / hang cuoi thieu dau / chenh cao / so VN
 co du khong. Chay lai bo test 04_KIEM_THU_TINH va bao ket qua that.` },
]

function promptReview(l, vong, phamVi) {
  return `${LUAT}
VIEC: REVIEW DOC LAP (vong ${vong}) hang muc 10_THUY_LUC trong ${SUBWT} theo thiet ke ${PLAN}. KHONG sua file nao (duoc tao file tam trong %TEMP%\\tt_review_${l.key} de thu).
${phamVi ? 'PHAM VI VONG NAY: cac file vua sua o vong truoc: ' + phamVi : 'PHAM VI: toan bo ma, du lieu, tri thuc, test cua hang muc (git -C ' + WT + ' status / diff so voi b340f84 de thay file moi).'}
GOC CUA BAN: ${l.goc}
Chi bao loi THAT co dan chung (file:dong, dieu khoan, ca thu cu the). Muc: CHAN = sai ket qua / khong bien dich / sap / trai luat cung / thieu chuc nang nguoi dung chot;
NEN_SUA = nen sua; GHI_CHU = nho. Moi loi: file, dong, loi, dau_vao (dau vao lam sai), cach_sua cu the. Khong khen. Tra ve StructuredOutput.`
}

const seen = {}
const confirmedAll = []
let vong = 0
let phamVi = ''
let lastTest = integ
while (vong < 3) {
  vong++
  phase('Review')
  log('Review vong ' + vong + ': ' + LENSES.length + ' goc doc lap')
  const rvs = await parallel(LENSES.map(l => () => agent(promptReview(l, vong, phamVi), { label: 'review-' + l.key + '-v' + vong, phase: 'Review', schema: SCHEMA_RV, effort: 'max' })))
  if (rvs.some(r => !r)) return { dung: 'review thieu ket qua (429?) — resume sau reset', vong: vong, confirmed: confirmedAll }
  const fresh = []
  rvs.forEach((r, i) => r.loi.forEach(f => {
    if (f.muc === 'GHI_CHU') return
    const k = String(f.file).toLowerCase().replace(/.*[\\\/]/, '') + ':' + Math.round(Number(f.dong || 0) / 5) + ':' + String(f.loi).slice(0, 40).toLowerCase()
    if (seen[k]) return
    seen[k] = true
    fresh.push(Object.assign({ goc: LENSES[i].key }, f))
  }))
  log('Vong ' + vong + ': ' + fresh.length + ' loi moi (CHAN + NEN_SUA) can kiem chung')
  if (!fresh.length) break

  phase('Kiem chung')
  const judged = await parallel(fresh.map(f => () => {
    const n = f.muc === 'CHAN' ? 2 : 1
    return parallel(Array.from({ length: n }, (_, j) => () => agent(`${LUAT}
VIEC: KIEM CHUNG DOI KHANG mot loi review bao (KHONG sua file). Co gang BAC BO: doc ma that, tinh tay / chay thu neu can. Mac dinh that=false neu khong chung minh duoc loi.
${j === 1 ? 'Goc thu 2: kiem xem cach_sua de xuat co dung va khong lam hong cho khac khong; loi co tai hien voi dau_vao khong.' : ''}
LOI (goc ${f.goc}, muc ${f.muc}): ${JSON.stringify(f)}
Thiet ke: ${PLAN}. Ma: ${SUBWT}. Tra ve StructuredOutput {that, ly_do}.`, { label: 'kiem-' + f.goc + '-' + j, phase: 'Kiem chung', schema: SCHEMA_VD, effort: 'high' })))
      .then(vs => {
        const ok = vs.filter(Boolean)
        const yes = ok.filter(v => v.that).length
        // CHAN: 1/2 phieu xac nhan la du (loi nang, nguoi sua con kiem lai); NEN_SUA: phieu duy nhat phai xac nhan
        return { f: f, that: ok.length > 0 && yes * 2 >= ok.length && yes > 0, ly_do: ok.map(v => v.ly_do) }
      })
  }))
  const confirmed = judged.filter(j => j.that).map(j => Object.assign({}, j.f, { kiem_chung: j.ly_do }))
  log('Vong ' + vong + ': xac nhan ' + confirmed.length + '/' + fresh.length + ' loi')
  if (!confirmed.length) break
  confirmed.forEach(c => confirmedAll.push(c))

  phase('Sua')
  const groups = {}
  confirmed.forEach(c => {
    const key = String(c.file).toLowerCase().replace(/.*[\\\/]/, '')
    ;(groups[key] = groups[key] || []).push(c)
  })
  const keys = Object.keys(groups)
  const NB = Math.min(4, keys.length)
  const buckets = Array.from({ length: NB }, () => [])
  keys.forEach((k, i) => { buckets[i % NB].push(k) })
  const fixes = await parallel(buckets.map((b, bi) => () => agent(`${LUAT}
VIEC: SUA LOI da xac nhan (vong ${vong}). Chi sua cac file: ${b.join(', ')} (va file test lien quan cua chinh cac file do neu can them ca thu). Loi nao can sua file khac: ghi vao con_loi, khong sua.
LOI (da kiem chung): ${JSON.stringify(b.map(k => groups[k]).reduce((a, x) => a.concat(x), []))}
Sua dung goc re, them / sua ca thu chung minh loi da het. Bien dich + chay test lien quan trong %TEMP%\\tt_sua_${vong}_${bi}. Tra ve StructuredOutput.`,
    { label: 'sua-v' + vong + '-' + bi, phase: 'Sua', schema: SCHEMA_TEST, effort: 'high' })))
  if (fixes.some(r => !r)) return { dung: 'sua thieu ket qua (429?) — resume sau reset', vong: vong, confirmed: confirmedAll }
  lastTest = await agent(`${LUAT}
VIEC: SAU KHI SUA vong ${vong}: ghep lai, xu ly con_loi cua cac nhom sua (duoc sua moi file trong ${SUBWT}), chay TOAN BO test.
Bao cao nhom sua: ${JSON.stringify(fixes)}
${TEST_RULE}
Sua toi khi TAT CA DAT. Tra ve StructuredOutput.`, { label: 'test-sau-sua-v' + vong, phase: 'Sua', schema: SCHEMA_TEST, effort: 'high' })
  if (!lastTest) return { dung: 'test sau sua khong co ket qua (429?) — resume sau reset', vong: vong, confirmed: confirmedAll }
  log('Sau sua vong ' + vong + ': tat_ca_dat=' + lastTest.tat_ca_dat)
  phamVi = keys.join(', ')
}

// ---------- 6. Chot ----------
phase('Chot')
log('Chot: test cuoi + commit nhanh tinh-toan-pccc')
const chot = await agent(`${LUAT}
VIEC: CHOT (buoc DUY NHAT duoc git commit, CHI trong worktree ${WT}, nhanh tinh-toan-pccc).
1. Chay lai TOAN BO test (nhu duoi) — phai TAT CA DAT (loi "CO SAN" khong do 19_ thi ghi ro).
${TEST_RULE}
2. git -C "${WT}" status: chi duoc co file trong 07_CAD/19_TINH_TOAN_PCCC/ (file khac sinh ra do test / build: KHONG add; DLL, exe, bundle, 12_KET_QUA: KHONG add).
   git add DUNG tung duong dan trong 07_CAD/19_TINH_TOAN_PCCC (khong 'git add -A' / '.'), commit message ASCII:
   "Tinh toan PCCC 10_THUY_LUC: tinh thuy luc sprinkler + hong nuoc, so do khong gian truc do 2D + xem 3D, che do tinh nhanh, hop thoai nut ?"
   them dong cuoi: "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>". KHONG push, KHONG merge.
Tra ve StructuredOutput (ghi hash commit vao ghi_chu).`, { label: 'chot', phase: 'Chot', schema: SCHEMA_TEST, effort: 'high' })

return { reports: reports, tich_hop: integ, review_vong: vong, loi_da_sua: confirmedAll.length, loi_da_sua_ds: confirmedAll.map(c => c.muc + ' ' + c.file + ':' + c.dong + ' ' + c.loi), test_cuoi: lastTest, chot: chot }
