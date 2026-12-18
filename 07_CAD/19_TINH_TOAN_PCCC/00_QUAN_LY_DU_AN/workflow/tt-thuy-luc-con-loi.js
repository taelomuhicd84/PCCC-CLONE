export const meta = {
  name: 'tt-thuy-luc-con-loi',
  description: 'Sua 4 con_loi that cua review vong 1 (10_THUY_LUC, nhanh tinh-toan-pccc): A LuuYDau + Net3.Ma, B DauTho.NguonZ + P_sprinkler/P_hong song song -> tich hop + test tong',
  phases: [
    { title: 'Sua', detail: 'A (khung + tinh nhanh + xem 3D) va B (mang ong) song song, tap file rieng, TDD' },
    { title: 'Tich hop', detail: 'ap yeu cau tai lieu, soat diff, chay 6 buoc test tuan tu, sua toi khi chi con loi co san' },
  ],
}

const ROOT = 'C:\\Users\\HP\\OneDrive\\1_Claude\\1_TKPCCC'
const WT = ROOT + '\\07_CAD\\.claude\\worktrees\\tinh-toan-pccc'
const SUBWT = WT + '\\07_CAD\\19_TINH_TOAN_PCCC'
const PLAN = ROOT + '\\07_CAD\\19_TINH_TOAN_PCCC\\00_QUAN_LY_DU_AN\\KE_HOACH_THUY_LUC.md'
const REVIEW = ROOT + '\\07_CAD\\19_TINH_TOAN_PCCC\\00_QUAN_LY_DU_AN\\REVIEW_THUY_LUC.md'
const SKILL_CAD = ROOT + '\\07_CAD\\.claude\\skills\\tkpccc-cad-console\\SKILL.md'

const LUAT = `
LUAT CUNG (vi pham = loi CHAN):
- Ma CHI sua trong WORKTREE ${WT} (nhanh tinh-toan-pccc), thu muc ${SUBWT} ('19/' duoi day = ${SUBWT}\\). KHONG sua cay chinh ${ROOT} (KE_HOACH, REVIEW o cay chinh: CHI DOC).
  KHONG sua file chung 07_CAD (07_CAD\\05_NEN_TANG\\*, Lenh.cs, PackageContents.xml, build.bat, 07_CAD\\04_KIEM_THU\\*); KHONG sua 19/00_QUAN_LY_DU_AN (ban cu trong worktree).
  KHONG git commit / add / stash / reset / checkout / clean (phien chinh se commit). git diff / status / log thi duoc.
- Thiet ke da chot: ${PLAN} (muc 3 = hop dong giao dien; muc 4.2 quy tac cao do; muc 5 so do + xem 3D). Loi goc + cach sua review de xuat: ${REVIEW}
  muc 1 (so dong co the lech sau sua vong 1: tim theo ten ham) va muc 2a (soat 15/12: viec con that).
- C# 5 THUAN: khong $"", ?., ?[], nameof, out var, => tren thanh vien, tuple, using static, khoi tao auto-property, catch when, index initializer. File .cs UTF-8.
  NN_*/cad/*.cs -> TKPCCC.Cad.dll: CHI acdbmgd + accoremgd + System.*, KHONG acmgd. NN_*/ui/*.cs -> TKPCCC.UI.dll (duoc acmgd). File thuan (khong chu 'Autodesk') phai bien dich rieng thanh exe test.
- Tri so quy chuan CHI lay tu JSON 19/03_DU_LIEU_TINH/thuy_luc_7336.json (khoa nguong, co nguyen van) — khong viet cung. Thuyet minh moi buoc: cong thuc -> ky hieu + don vi -> so thay vao -> ket qua -> can cu.
- TDD: viet ca thu TRUOC, chung minh ca moi LOI tren ma cu (ghi bang chung vao do_truoc_sua), roi sua dung goc re toi khi DAT. Khong va trieu chung, khong them tuy chon thua.
- Tu kiem (KHONG doi bien TEMP): powershell -ExecutionPolicy Bypass -File ${SUBWT}\\04_KIEM_THU_TINH\\thu_tinh_toan.ps1 -PhepTinh 10 (lop thuan 05 + 10, ca vang);
  ${SUBWT}\\04_KIEM_THU_TINH\\bien_dich_thu.ps1 (Cad.dll + UI.dll); ${SUBWT}\\04_KIEM_THU_TINH\\thu_cad_tinh.ps1 (accoreconsole: khi sua ma cad doc ban ve). Cach csc / accoreconsole: ${SKILL_CAD}.
  KHONG chay build.bat, KHONG cai bundle, KHONG dong / tat AutoCAD dang mo, KHONG chay thu_gui.ps1. File tam rieng o %TEMP%\\tt_<ma viec>.
- Ngu canh cua ban toi ~40 % cua so: dung o viec gan nhat, ghi %TEMP%\\tt_<ma viec>\\bao_cao.md (lam toi dau, buoc tiep), tra ve xong=false.
`

const SONG_SONG = `
SONG SONG: mot agent khac dang sua TAP FILE KHAC trong cung worktree. Chi tao / sua file trong danh sach cua ban. Bien dich bao loi o file NGOAI danh sach
=> agent kia dang sua do: cho vai phut roi chay lai (toi da ~15 phut), KHONG sua file do; van loi thi ghi loi_con. Can doi file ngoai danh sach
(vd tai lieu, file cua agent kia) => ghi yeu cau vao tai_lieu / loi_con, KHONG sua.`

const VIEC = [
  {
    ma: 'A_khung',
    files: [
      '19/05_NEN_TANG_TINH/cad/SoTinh.cs', '19/05_NEN_TANG_TINH/cad/ThuyetMinhHtml.cs', '19/05_NEN_TANG_TINH/cad/MdHtml.cs',
      '19/05_NEN_TANG_TINH/cad/MoHinh3D.cs', '19/05_NEN_TANG_TINH/cad/VeGdi.cs (chi khi tach ham chon net gan nhat thanh ham thuan)',
      '19/05_NEN_TANG_TINH/ui/KhungXem3D.cs', '19/05_NEN_TANG_TINH/ui/LuoiKetQua.cs',
      '19/10_THUY_LUC/cad/TrinhBayTs.cs', '19/10_THUY_LUC/cad/MoHinhThuyLuc.cs', '19/10_THUY_LUC/ui/TrangThuyLuc.cs',
      '19/04_KIEM_THU_TINH/Thu05_Khung.cs', '19/04_KIEM_THU_TINH/Thu10_LoiTs.cs', '19/04_KIEM_THU_TINH/Thu10_Phien.cs',
      '19/01_TRI_THUC_TINH/10_THUY_LUC.md',
    ],
    viec: `VIEC A — "khung": hai loi NEN_SUA + mot sua tai lieu.
A1. LuuYDau (REVIEW muc 1 dong "TrinhBayTs.cs:22"; muc 2a viec 1). Thiet ke muc 1.3: ghi chu khac biet che do tinh nhanh phai o MUC DAU thuyet minh;
    hien bi dua vao so.GhiChu nen ThuyetMinhHtml in o CUOI (sau Ket luan).
  - 19/05_NEN_TANG_TINH/cad/SoTinh.cs: them truong public string LuuYDau = ""; (khoi luu y in o dau; rong = khong in). KHONG nhet vao CheDo
    (hop dong: CheDo chi nhan "Theo bản vẽ" | "Tính nhanh").
  - ThuyetMinhHtml.Tao: in LuuYDau thanh khoi noi bat (escape HTML nhu chu khac) NGAY SAU dong che do, TRUOC "1. Số liệu vào".
    MdHtml / LuoiKetQua (ui): neu dang hien GhiChu thi hien LuuYDau o dau cho nhat quan — lam neu chi vai dong, khong thi ghi ghi_chu.
  - 19/10_THUY_LUC/cad/TrinhBayTs.cs (~dong 22): gan so.LuuYDau = <cau hien tai, giu nguyen noi dung> thay cho so.GhiChu.Add(...).
    grep 'GhiChu[0]' / 'GhiChu.Count' trong 19/ de khong lam vo cho khac.
  - Test: Thu10_LoiTs.cs ca P-TB "GhiChu[0] chứa 101,972" (~dong 772) doi sang LuuYDau (va GhiChu khong con cau do);
    Thu05_Khung.cs: ThuyetMinhHtml in LuuYDau sau dong che do + truoc "1. Số liệu vào"; LuuYDau rong => khong co khoi.
A2. Net3.Ma (REVIEW muc 1 dong "MoHinhThuyLuc.cs:199"; muc 2a viec 2). Net3.Nhan cua doan ong la "DN25"/"DN50" (de ve chu tren so do CAD,
    thiet ke muc 5.2 — GIU NGUYEN), khong phai nhan doan cua bang ĐOẠN ("1-2", "2-5"...), nen KhungXem3D.TimGan / ToSang / VeSang khong noi duoc
    doan tren 3D voi dong bang (luong 1.2 buoc 3, muc 5.5: nhap nut / doan => hien P, Q, z, DN, v va to dong bang; hien chi nut chay).
  - 19/05_NEN_TANG_TINH/cad/MoHinh3D.cs: Net3 them public string Ma = ""; (khoa noi voi dong bang; rong = khong noi).
  - 19/10_THUY_LUC/cad/MoHinhThuyLuc.cs: doan thuoc phan tinh gan n.Ma = nhan KqDoan tuong ung (ca doan ve bom B1.. neu co dong bang).
  - 19/05_NEN_TANG_TINH/ui/KhungXem3D.cs: TimGan (phan net) so / tra ve Ma (bo qua Ma rong); ToSang + VeSang to sang net co Ma == nhan dang sang. Nut giu cach cu.
  - 19/10_THUY_LUC/ui/TrangThuyLuc.cs: kiem duong noi hai chieu (nhap tren 3D => chon dong ĐOẠN; chon dong ĐOẠN => ToSang(nhan doan)); chi sua neu can.
  - Test: Thu10_Phien.cs (phien co mang that): sau Tinh, mo hinh 3D tu MoHinhThuyLuc — moi Net3 cua doan phan tinh co Ma thuoc tap nhan KqDoan,
    Nhan van bat dau "DN", tap Ma phu het KqDoan cua phan tinh. Neu tach duoc phep chon net gan nhat thanh ham thuan (05_NEN_TANG_TINH/cad) thi tach + test
    o Thu05_Khung.cs; khong thi bien_dich_thu.ps1 OK la du cho phan ui.
A3. Tai lieu 19/01_TRI_THUC_TINH/10_THUY_LUC.md buoc 13 (dong ~300-305, doan "**Sửa R4**"): them Qbơm khi Sửa R4 DUNG THEO MA (LoiTs.cs nhanh SuaR4;
    review ghi la max(Q_sp + QVT; Q_min + n_t·q_H6) + Q_ng — doc ma de xac nhan) va doi chieu cong thuc be voi ma (t_ng = JSON nguong t_ngoai_nha_h;
    doc dang ghi '3,6·3·Q_ng': kiem gia tri JSON, ghi bang ky hieu t_ng + gia tri + nguon). Sua cho khac trong file neu noi ve vi tri ghi chu tinh nhanh
    hoac lien ket 3D – bang ĐOẠN. Agent B se gui yeu cau tai lieu cho buoc tich hop; ban KHONG cho B.`,
  },
  {
    ma: 'B_mang',
    files: [
      '19/10_THUY_LUC/cad/MangOng.cs', '19/10_THUY_LUC/cad/QuetMangOng.cs', '19/10_THUY_LUC/cad/DungDoThi.cs', '19/10_THUY_LUC/cad/GiaiMang.cs',
      '19/10_THUY_LUC/cad/HongBom.cs', '19/10_THUY_LUC/cad/TrinhBayTl.cs', '19/10_THUY_LUC/cad/PhienThuyLuc.cs (chi khi chep / so DauTho)',
      '19/04_KIEM_THU_TINH/Thu10_MangOng.cs', '19/04_KIEM_THU_TINH/Thu10_CaMau.cs',
      '19/04_KIEM_THU_TINH/ThuCadTinh.cs', '19/04_KIEM_THU_TINH/thu_cad_tinh.ps1', '19/04_KIEM_THU_TINH/ca/*.json',
    ],
    viec: `VIEC B — "mang": hai loi NEN_SUA (B2 la y (5) cua loi CHAN TrinhBayTl, cac y (1)-(4) da sua o vong 1).
B1. DauTho.NguonZ (REVIEW muc 1 dong "DungDoThi.cs:393"; muc 2a viec 3). DauTho (MangOng.cs) khong co NguonZ; QuetMangOng.cs (~dong 194-197) tron
    XData z va Position.Z vao mot so; DungDoThi.cs (~dong 428) n.ZDau ap dv.ZThatTuyetDoi cho MOI d.Z => bat TL_Z_THAT thi dau co XData z (so voi SAN)
    bi hieu la cao do tuyet doi. Hop dong 3.4: "ZThatTuyetDoi ... chi ap cho NguonZ "z"" — DoanTho da dung, DauTho chua.
  - MangOng.cs DauTho: them public string NguonZ = ""; /* "xdata" | "z" | "" */ (nhu DoanTho).
  - QuetMangOng.cs: XData z => d.Z = z, NguonZ "xdata"; Position.Z != 0 => Z·HeSoMet, NguonZ "z"; con lai NaN, "" (giong cach lam cho ong o ~dong 157-158).
  - DungDoThi.cs ZDau: dung quy tac cua ong (thiet ke muc 4.2 buoc 1, ${PLAN} dong ~933): Z NaN => nhu cu; NguonZ "z" va dv.ZThatTuyetDoi => d.Z;
    con lai CaoSan + d.Z. Canh bao "Z thật có thể là cao độ TUYỆT ĐỐI" cua ong (~dong 934 thiet ke): ap cho dau neu thiet ke noi, khong thi ghi ghi_chu.
  - grep moi cho tao / chep / so sanh DauTho (new DauTho, PhienThuyLuc quet lai, dong [TKPCCC_TT], JSON) => giu NguonZ.
  - Test Thu10_MangOng.cs: tang 2 CaoSan 3,6: dau XData z 0,3 (NguonZ "xdata") + ZThatTuyetDoi bat => ZDau 3,9 (ma cu ra 0,3 => LOI);
    dau NguonZ "z" Z 3,9 + ZThatTuyetDoi => 3,9; ZThatTuyetDoi tat => CaoSan + Z ca hai. Neu re thi them ca accoreconsole (ThuCadTinh.cs + thu_cad_tinh.ps1)
    block dau phun co XData z o tang tren.
B2. P_sprinkler(j), P_họng(j) (REVIEW muc 1 loi CHAN "TrinhBayTl.cs:157" y (5); muc 2a viec 4). Buoc thuyet minh "So áp tại nút rẽ" (TrinhBayTl.cs ~dong 151)
    chi in P_VT tai tu + P(j) = max, khong in hai ve dem so sanh vi KetQuaMang khong luu hai so do.
  - KetQuaMang (MangOng.cs): them hai truong (MPa; NaN = khong co so ap: hong rieng / khong hong / dang giai khong so ap tuong minh); ten khong trung truong san co.
  - GiaiMang.cs: gan dung hai so THAT dung de so tai nut re j (~dong 745 "họng chung mạch: nút rẽ j", ~dong 855 "so áp tại nút rẽ: P_hong > P ⇒ lấy P_hong")
    cho phuong an duoc chon (co 2 phuong an dau chu dao, ~dong 127-136: dam bao hai truong sang kq cuoi). Dang GIAI_MANG (GGA) / mang vong: neu khong co
    phep so tuong minh thi de NaN (hoac so co nghia theo thiet ke) + ghi_chu ly do.
  - TrinhBayTl.cs: ThaySo in "P_sprinkler(j) = …; P_họng(j) = P_VT + Σ ΔP(c*→j) ± Δz = …" bang so that (dung ham V()/G() san co), KetQua "P(j) = max(…; …) = …";
    NaN => giu cach in hien tai.
  - Test Thu10_MangOng.cs: ca hong chung mach (ca san co co tu hong): hai truong huu han, max(hai so) == P tai nut re dung trong giai (sai so 1e-9),
    buoc thuyet minh chua ca hai so; ca hong quyet dinh (HongThang) => P_họng(j) >= P_sprinkler(j); hong rieng / khong hong => NaN.
Yeu cau sua tai lieu 19/01_TRI_THUC_TINH/10_THUY_LUC.md hoac 19/02_LUAT_TINH/LUAT.md (agent A so huu): ghi vao tai_lieu (file, dong ~, noi dung moi), KHONG sua.`,
  },
]

const SCHEMA_SUA = {
  type: 'object',
  properties: {
    ma: { type: 'string' },
    xong: { type: 'boolean' },
    files: { type: 'array', items: { type: 'string' } },
    do_truoc_sua: { type: 'string' },
    tu_kiem: { type: 'string' },
    loi_con: { type: 'array', items: { type: 'string' } },
    tai_lieu: { type: 'array', items: { type: 'string' } },
    hop_dong: { type: 'array', items: { type: 'string' } },
    ghi_chu: { type: 'array', items: { type: 'string' } },
  },
  required: ['ma', 'xong', 'files', 'do_truoc_sua', 'tu_kiem', 'loi_con', 'tai_lieu', 'hop_dong', 'ghi_chu'],
}

const SCHEMA_TH = {
  type: 'object',
  properties: {
    tat_ca_dat: { type: 'boolean' },
    lenh_test: { type: 'array', items: { type: 'object', properties: { lenh: { type: 'string' }, ket_qua: { type: 'string' } }, required: ['lenh', 'ket_qua'] } },
    da_sua: { type: 'array', items: { type: 'string' } },
    con_loi: { type: 'array', items: { type: 'string' } },
    hop_dong: { type: 'array', items: { type: 'string' } },
    ghi_chu: { type: 'array', items: { type: 'string' } },
  },
  required: ['tat_ca_dat', 'lenh_test', 'da_sua', 'con_loi', 'hop_dong', 'ghi_chu'],
}

function promptViec(v, tiep) {
  return `${LUAT}
${SONG_SONG}
MA VIEC: ${v.ma}
FILE BAN SO HUU (chi tao / sua cac file nay):
- ${v.files.join('\n- ')}
${v.viec}
${tiep ? 'LAN TRUOC CHUA XONG — doc %TEMP%\\tt_' + v.ma + '\\bao_cao.md va ma da sua (git -C "' + WT + '" diff), LAM TIEP phan con lai, khong lam lai tu dau. Bao cao lan truoc: ' + JSON.stringify(tiep) : ''}
TRA VE StructuredOutput: files = file da sua; do_truoc_sua = ca moi nao LOI tren ma cu (bang chung); tu_kiem = lenh + dong ket qua;
tai_lieu = yeu cau sua tai lieu ngoai tap file cua ban; hop_dong = thay doi hop dong de phien chinh ghi vao thiet ke (muc, ten truong / ham, kieu, nghia, quy tac).`
}

async function chayViec(v) {
  let r = await agent(promptViec(v, null), { label: 'sua-' + v.ma, phase: 'Sua', schema: SCHEMA_SUA, effort: 'high' })
  for (let lan = 1; r && !r.xong && lan <= 2; lan++) {
    r = await agent(promptViec(v, r), { label: 'sua-' + v.ma + '-tiep' + lan, phase: 'Sua', schema: SCHEMA_SUA, effort: 'high' })
  }
  return r
}

phase('Sua')
log('Sua song song: A (LuuYDau, Net3.Ma, tai lieu buoc 13) va B (DauTho.NguonZ, P_sprinkler / P_hong)')
const kq = await parallel(VIEC.map(v => () => chayViec(v)))
if (kq.some(r => !r)) return { dung: 'agent sua khong co ket qua (429/503?) — resume cung phien bang resumeFromRunId', kq: kq }
log('A xong=' + kq[0].xong + ', B xong=' + kq[1].xong)

const TEST_RULE = `
CHAY TOAN BO TEST, TUAN TU (khong chay 2 script cung luc), muc tieu chi con loi CO SAN:
1. powershell -ExecutionPolicy Bypass -File ${SUBWT}\\04_KIEM_THU_TINH\\thu_tinh_toan.ps1 (KHONG tham so) => TAT CA DAT (15/12 truoc sua: 1452 ca; nay phai >= 1452 + ca moi).
2. ${SUBWT}\\04_KIEM_THU_TINH\\bien_dich_thu.ps1 => OK.   3. ${SUBWT}\\04_KIEM_THU_TINH\\thu_cad_tinh.ps1 => TAT CA DAT.
4-6. Trong ${WT} voi $env:TKPCCC_DU_LIEU='${ROOT}': 07_CAD\\04_KIEM_THU\\chay_thu.ps1 (CO SAN: dung 2 LOI ca "nha pho"); 07_CAD\\04_KIEM_THU\\thu_mcp.ps1 (TAT CA DAT);
   python -I 09_SCRIPTS/kiem_lien_ket.py (CO SAN: dung "1 lỗi, 37 cảnh báo": LOI duong dan chet TKPCCC.Mcp.exe + 8 canh bao lenh PCCC_TT* / PCCC_TINHTOAN / THU_TT_DUNG
   chua khai + 29 canh bao ngoai 19_). Loi / canh bao khac = MOI => sua. Ghi tung lenh + dong ket qua vao lenh_test.`

phase('Tich hop')
const th = await agent(`${LUAT}
VIEC: TICH HOP sau hai agent sua A, B (buoc nay DUOC sua moi file trong ${SUBWT} tru 00_QUAN_LY_DU_AN; van KHONG sua file chung 07_CAD, KHONG git commit / add).
Bao cao A, B (JSON): ${JSON.stringify(kq)}
1. Ap HET tai_lieu va loi_con cua A, B. Soat diff (git -C "${WT}" diff -- 07_CAD/19_TINH_TOAN_PCCC): C# 5, khong file ngoai 19_, khong TODO / stub,
   ca moi that su kiem dieu can kiem (khong lap lai cong thuc cua ma), A va B khong de nhau.
2. ${TEST_RULE}
3. Sua toi khi chi con loi CO SAN. Tra ve StructuredOutput; hop_dong = danh sach gop (cua A, B + cua ban) thay doi hop dong de phien chinh ghi vao ${PLAN}:
   muc (3, 3.1, 3.4, 4.2, 5.x ...), ten truong / ham, kieu, nghia, quy tac.`, { label: 'tich-hop', phase: 'Tich hop', schema: SCHEMA_TH, effort: 'high' })

return { sua: kq, tich_hop: th }
