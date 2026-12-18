export const meta = {
  name: 'tt-thuy-luc-thiet-ke',
  description: 'Thiet ke chi tiet hang muc 10_THUY_LUC + khung 05_NEN_TANG_TINH (19_TINH_TOAN_PCCC): kien truc su -> 2 phan bien doc lap -> chinh sua',
  phases: [
    { title: 'Thiet ke', detail: 'kien truc su viet KE_HOACH_THUY_LUC.md' },
    { title: 'Phan bien', detail: '2 goc: tieu chuan/thuy luc va CAD/C#/kiem thu' },
    { title: 'Chinh sua', detail: 'sua thiet ke theo phan bien' },
  ],
}

const ROOT = 'C:\\Users\\HP\\OneDrive\\1_Claude\\1_TKPCCC'
const WT = ROOT + '\\07_CAD\\.claude\\worktrees\\tinh-toan-pccc'
const SUB = ROOT + '\\07_CAD\\19_TINH_TOAN_PCCC'
const KS = SUB + '\\00_QUAN_LY_DU_AN\\khao_sat'
const DOC = SUB + '\\00_QUAN_LY_DU_AN\\KE_HOACH_THUY_LUC.md'

const BOI_CANH = `
BOI CANH (doc ky, khong doc lai CLAUDE.md da nap):
- Repo ${ROOT} (TKPCCC). Du an con: ${SUB} (luat rieng CLAUDE.md, README.md cay 00-18, KE_HOACH.md cu).
- Nguoi dung giao 07/12: lam TRUOC hang muc TINH THUY LUC (sprinkler TCVN 7336:2021 + hong nuoc vach tuong QCVN 10:2025 PL H) va SO DO KHONG GIAN TINH
  TOAN 3D (VE LUON len AutoCAD), la MOT hang muc nho trong tinh toan PCCC => thu muc 10_THUY_LUC/ (theo bang README) tren khung chung 05_NEN_TANG_TINH/.
  Cau truc nhu thu muc me 07_CAD (00 quan ly, 01 tri thuc, 02 luat, 03 du lieu, 04 kiem thu, 05 nen tang, 06+ moi so mot hang muc; trong hang muc: cad/, ui/).
  build.bat chi gom 2 cap: 07_CAD\\??_*\\cad va 07_CAD\\??_*\\??_*\\cad (va ui) => 19_TINH_TOAN_PCCC\\10_THUY_LUC\\cad duoc gom; KHONG tao cap 3.
- MA viet trong WORKTREE nhanh tinh-toan-pccc: ${WT} (nhanh d3af07d, da rebase len main b340f84). Duong dan ma: ${WT}\\07_CAD\\19_TINH_TOAN_PCCC\\...
  Cay chinh (${ROOT}) co ma do cua phien khac (S1 bao chay: 07_KIEN_TRUC, 09_PCCC, chay_thu.ps1) va 07_CAD\\20_Tinh_PCCC chua commit: KHONG dung.
  So sach (KE_HOACH, TIEN_DO, khao_sat) o cay chinh ${SUB}\\00_QUAN_LY_DU_AN\\. Tri thuc nguyen van o cay chinh ${ROOT}\\01_TRI_THUC\\.
- Bao cao khao sat (doc ky, day la nguon chinh): ${KS}\\F_loi_thuy_luc_port.md (dac ta chuyen loi TS + 15 ca vang + de xuat bo giai cay),
  ${KS}\\G_api_cad_thuy_luc.md (API plugin hien tai, file:dong), ${KS}\\E_tham_khao_20.md (danh gia 20_: hoc gi, tranh gi),
  ${KS}\\D_kho_fp.md (kho FP), ${KS}\\H_tcvn7336_nguon.md; cu hon: ${KS}\\A_kien_truc_plugin.md, B_api_quet_vung.md, C1_nuoc_bom.md.
  Nguyen van TCVN 7336:2021 (moi chep 07/12): ${ROOT}\\01_TRI_THUC\\08_CHUA_CHAY_NUOC\\tcvn-7336-2021-thuy-luc.md; QCVN 10 PL H: qcvn10-2025-phu-luc-h.md;
  tong hop luat repo: kiem-bang-tinh-thuy-luc-7336.md (cung thu muc). Khuon file tri thuc nut ?: ${WT}\\07_CAD\\19_TINH_TOAN_PCCC\\01_TRI_THUC_TINH\\00_MAU_TRI_THUC.md.
  Loi TS: ${ROOT}\\04_BACKEND\\shared\\src\\thuy_luc.ts (+ test). Skill: ${ROOT}\\.claude\\skills\\tkpccc-thuy-luc\\SKILL.md (quy tac nguoi dung da chot).
- QUYET DINH CUA PHIEN CHINH cho cac diem cho chot (lam theo mac dinh, co tuy chon trong bang nhap, ghi ro de hoi gop nguoi dung sau):
  1. Ton that doc duong: TCVN 7336 Phu luc B (dP = Q^2 L/(100 K_T) Bang B.2, hoac A Q^2 L/100 Bang B.1) — KHONG dua Hazen-Williams vao dot nay.
     Bang B.2 nhieu hang mot DN: mac dinh mot hang "ong thep han dien" hop ly cho moi DN (ghi ro hang nao), nguoi dung doi duoc (duong kinh ngoai x day).
  2. Cuc bo: mac dinh 20 % ton that doc duong theo B.3.13 (da gom bo dieu khien, khong cong P_van); tuy chon chi tiet B.3.12 (xi tu catalogue).
  3. Ton that cuon voi hong nuoc: mac dinh GIU quy tac cu cua nguoi dung (cong L_voi q^2 Kp nhu loi TS); tuy chon "chi cong phan vuot chieu dai trong H.7" (H.2.7 chu thich 1).
  4. Ca vang loi TS giu nguyen dau vao (ke ca A_1 = 0,001108 nghi go thieu so 0) — plugin tra bang thi dung so Bang B.1; ghi chu de hoi nguoi dung.
  5. Doi MPa <-> m: trong tinh mang ong va thuyet minh dung Z = H/100 (B.3.9). Phan chuyen loi TS (che do mau Excel) giu dung dau ra TS de khop ca vang; ghi chu lech 2 %.
  6. chonSoDau / vung tinh: theo quy tac nguoi dung 05/11 (Omega = Stt/n la KET QUA, khong co dinh 12/9) va quy tac vung tinh C07 cua repo; sua cac loi nho R4 tim thay
     trong ban C#; KHONG sua loi TS dot nay (ghi de bao nguoi dung dong bo SKILL-PCCC-NEW).
  7. Cao do: mat phang theo tang + cote/XData; KHONG doc mai doc/mat cat nhu 20_ (de sau). Nguon cao do theo thu tu: XData app moi cua 19_ tren doi tuong
     (nguoi dung gan qua plugin) > toa do Z that (Line/Polyline3d/3D) > chu cote gan ong (BOP/+x.xxx) neu de > cao do mac dinh nguoi dung nhap theo tang
     (cao do ong nhanh, ong chinh, chenh dau phun). Cao do truc bom + muc nuoc thap nhat: nhap tay (mac dinh hop ly, nguon "Mac dinh").
  8. So do khong gian (NGUOI DUNG CHOT 07/12 11:10): xuat ra CAD CHI la TRUC DO 2D ve phang trong kieu 3D (xien can 45 do, he so chon duoc, ghi ro la quy uoc
     chon duoc vi kho FP/TCVN khong co nguyen van) — KHONG ve 3D that vao CAD; dat tai DIEM NGUOI DUNG CHON (khong chong len mat bang o goc toa do),
     layer rieng theo loai (ong theo DN, dau phun, nut, nhan, vung tinh), danh so nut/doan TRUNG nhan voi bang thuyet minh, chu cao theo ti le, ve lai thi xoa ban cu
     (nhom/XData danh dau). BAT BUOC co khung XEM 3D RIENG trong plugin (nguoi dung yeu cau): xoay/zoom/pan bang chuot, mau theo DN, so nut/doan,
     ve bang GDI+ trong WinForms (System.Drawing, khong them tham chieu WPF vao build.bat), dung chung mo hinh 3D thuan voi so do 2D.
  9. Ten: namespace TKPCCC.TinhToan (+ .ThuyLuc), lenh PCCC_TINHTOAN (mo cua so/palette rieng cua 19_), PCCC_TT_THUYLUC (quet + tinh), PCCC_TT_SODOKG (ve so do);
     KHONG trung ten lop/lenh/helper voi 20_ (hau to 20) va plugin chinh (kiem bang grep). DOT NAY KHONG sua file chung (Lenh.cs DS_LENH, PackageContents.xml,
     build.bat, KhoiDongUi.cs, BangChinh.cs, chay_thu.ps1): DLL nap luc khoi dong nen CommandMethod trong partial class Lenh tu dang ky; Cad.dll goi UI.dll bang
     phan chieu hoac delegate do UI tu gan (khong sua KhoiDongUi); tim du lieu: bien moi truong -> canh DLL -> repo qua nguon_vat_tu.txt. Ghi danh sach viec tich hop
     file chung de lam sau (mot commit rieng khi phien bao chay ranh). Kiem kiem_lien_ket.py co bao loi gi khi them lenh ma khong khai PackageContents khong.
 11. NGUOI DUNG CHOT 07/12 11:10 (THANG moi muc tren khi mau thuan): (a) mang ong co DU tuy chon: NHANH CUT, MANG VONG (B.2.12) va NHIEU TANG TU NOI
     (tu noi ong dung giua cac mat bang tang: thiet ke QUY UOC don gian, vd moi tang = vung chon + diem goc chung (giao truc) + cao do san; ong dung = block/ky hieu
     tren layer rieng co ten/so trung nhau giua cac tang hoac trung vi tri tuong doi so voi diem goc; neu ro quy uoc ve cho nguoi dung); (b) CO che do TINH NHANH KHONG
     CAN BAN VE (chuyen loi thuy_luc.ts sang C#, ca vang khop web); (c) nhap lieu bang HOP THOAI, MOI DONG co nut "?" (mo noi dung 10_THUY_LUC.md muc tuong ung),
     hien ca so quet duoc de xem lai truoc khi tinh.
 10. Khong lam dot nay: mai doc/2 kieu treo ong, OCR catalogue, thao tac MCP, foam/pre-action/drencher chi tiet, Hazen-Williams.
- Luat chung: C# 5 (khong $"", ?., nameof, out var, =>-member, tuple); cad/ chi acdbmgd+accoremgd (+System.*), ui/ moi duoc acmgd; ui/ KHONG dung
  System.Web.Script.Serialization; file .cs UTF-8; .bat/.ps1 chi ASCII; tri so quy chuan chi lay NGUYEN VAN (file tri thuc tren), chua co thi "CHUA CO NGUYEN VAN";
  moi buoc tinh: cong thuc -> ky hieu + don vi -> so thay vao -> ket qua -> can cu (van ban, dieu/bang); so nguoi dung nhap kieu VN ("1.200" = 1200, "3,5" = 3,5).
`

const SCHEMA_TK = {
  type: 'object',
  properties: {
    file: { type: 'string' },
    tom_tat: { type: 'string' },
    chia_viec: { type: 'array', items: { type: 'object', properties: {
      ma: { type: 'string' }, ten: { type: 'string' }, files: { type: 'array', items: { type: 'string' } },
      phu_thuoc: { type: 'array', items: { type: 'string' } }, kiem: { type: 'string' } },
      required: ['ma', 'ten', 'files', 'phu_thuoc', 'kiem'] } },
    cho_hoi_nguoi_dung: { type: 'array', items: { type: 'string' } },
  },
  required: ['file', 'tom_tat', 'chia_viec', 'cho_hoi_nguoi_dung'],
}

const SCHEMA_PB = {
  type: 'object',
  properties: {
    chan: { type: 'array', items: { type: 'string' } },
    nen_sua: { type: 'array', items: { type: 'string' } },
    ghi_chu: { type: 'array', items: { type: 'string' } },
  },
  required: ['chan', 'nen_sua', 'ghi_chu'],
}

phase('Thiet ke')
log('B1/3 Kien truc su: muc 1 da co tu lan truoc; doc bao cao F/G/E/D/H + TCVN 7336, viet tiep muc 2-9 vao KE_HOACH_THUY_LUC.md (mo file de xem)')
const tk = await agent(`${BOI_CANH}
LAN CHAY TRUOC BI NGAT (429 het han muc) sau khi da ghi muc luc + MUC 1 vao ${DOC}: DOC file do TRUOC, GIU muc 1 (chi sua neu sai), VIET TIEP muc 2-9 (ghi tung muc ngay khi xong, xoa chu 'dang viet' o muc luc).
VIEC: Ban la KIEN TRUC SU. Viet thiet ke CHI TIET, DU DE 5-6 lap trinh vien viet ma SONG SONG khong hoi lai, vao file: ${DOC} (tieng Viet co dau).
Doc truoc cac bao cao F, G, E (bat buoc), roi D, H, file nguyen van TCVN 7336, khuon tri thuc, loi TS (luot), vai file ma plugin G tro toi (xac nhan chu ky ham).
Noi dung bat buoc cua KE_HOACH_THUY_LUC.md:
 1. Pham vi dot 1 (lam / khong lam), luong nguoi dung trong AutoCAD tu dau den cuoi (lenh, quet chon gi, hop thoai, bang, nut ?, ve so do, ghi bang, thuyet minh HTML).
 2. Cay thu muc + DANH SACH FILE (duong dan trong worktree), moi file: muc dich, thuan (khong Autodesk) hay CAD/UI, chu so huu (ma viec W1..W6).
    Toi thieu: 05_NEN_TANG_TINH/cad (mo hinh ket qua tinh: tham so co Nguon/Can cu, buoc tinh, phep kiem DAT/KHONG DAT/CANH BAO, so VN 2 ham (so nhap tay va so cote
    tren ban ve — E chi ra loi DocSoVn cua 20_), md->HTML, thuyet minh HTML 1 file in PDF duoc, tim file du lieu, doc JSON, ve Table, helper quet chon),
    05_NEN_TANG_TINH/ui (cua so/palette 'Tinh toan PCCC' liet ke hang muc, cua so nut ? WebBrowser, luoi tham so, luoi ket qua to mau, khung xem 3D chung),
    10_THUY_LUC/cad (bang tra doc JSON; chuyen loi TS 'che do mau'; mo hinh mang ong + dung do thi tu doan ong (gop nut dung sai, tach chu T, gan dau phun vao ong);
    bo giai cay + dac tinh nut theo B.2.8-B.2.12 (+ vong B.2.12); chon dau chu dao bat loi nhat (lap: dau nao khong du thi doi); vung tinh (C07 chonSoDau + da giac chon);
    hong nuoc vach tuong; bom (B.3.9); mo hinh 3D thuan + hinh chieu truc do; quet ban ve; ve so do 3D/2D + bang; lenh), 10_THUY_LUC/ui (trang thuy luc),
    01_TRI_THUC_TINH/10_THUY_LUC.md (noi dung nut ?, theo khuon), 02_LUAT_TINH/LUAT.md, 03_DU_LIEU_TINH/thuy_luc_7336.json (Bang 1, 2?, B.1, B.2, B.3, K dau phun,
    H.5-H.7 — MOI DONG co nguon + nguyen van tu file tri thuc), 04_KIEM_THU_TINH (thu_tinh_toan.ps1 [-PhepTinh NN] bien dich exe tu file thuan (loc file khong chua
    'Autodesk'), chay ca vang; bien_dich_thu.ps1 bien dich ca plugin vao DLL thu rieng; thu_cad_tinh.ps1 accoreconsole: ban ve thu dung bang ma (mang cay + vong nho),
    quet -> tinh -> ve so do -> in ket qua; DLL thu de ngoai thu muc cad/ui).
 3. HOP DONG GIAO DIEN (quan trong nhat): chu ky C# 5 day du cua moi lop/ham cong khai giua cac file (namespace, ten lop, truong, kieu, don vi), de cac viec song song
    bien dich ghep duoc. Kem quy uoc dat ten tranh trung 20_ va plugin chinh (da grep).
 4. Thuat toan chi tiet (gia ma ngan): dung do thi (dung sai, tach T, gan dau phun, nhan DN tu layer PCCC_ONG_DNxx / chu gan / XData, chieu dai thuc 3D), chon nguon
    (diem nguoi dung chon hoac dau ong DN lon nhat), bo giai (cong thuc tung buoc + can cu dieu/bang TCVN 7336 trich so hieu), xu ly vong, chon dau bat loi, vung tinh,
    hong nuoc, bom + ton that tu nut n/m ve bom, kiem van toc/ap (dieu khoan), danh so nut/doan, trinh bay bang NUT/DOAN/TONG nhu F de xuat.
 5. So do khong gian: mo hinh 3D chung, phep chieu truc do, layer/mau/ky hieu dau phun (hoc ky hieu 5 net cua 20_), nhan, xoa ve lai, bang ket qua tren ban ve.
 6. Du lieu + tri thuc: cau truc JSON, cach doc; noi dung file 10_THUY_LUC.md theo khuon (muc can co, vi du tinh tay = ca thu).
 7. Kiem thu: danh sach ca (15 ca vang TS tu F; ca 'dung lai MAU thanh do thi phai ra dung Qsp, PJ cua TS' sai so <= 0,1 %; mach cut, mach vong, bat doi xung,
    hang cuoi thieu dau, chenh cao; so VN; md->HTML; hinh chieu), tieu chi TAT CA DAT, lenh chay (dat TKPCCC_DU_LIEU = ${ROOT} khi chay trong worktree).
 8. CHIA VIEC W1..W6 (song song duoc): W1 khung 05 (cad+ui), W2 loi bang tra + chuyen loi TS + test, W3 mang ong thuan (do thi, giai, vung tinh, hong, bom, mo hinh 3D,
    hinh chieu) + test, W4 CAD (quet, ve so do + bang, lenh, test accoreconsole), W5 UI trang thuy luc + khung xem 3D, W6 tri thuc md + LUAT + JSON du lieu
    (+ ban do README). Moi viec: file so huu (CHI duoc sua file cua minh), phu thuoc (hop dong nao), cach tu kiem. Song 1: W1 W2 W3 W6; song 2: W4 W5; roi tich hop.
 9. Rui ro + cach tranh; danh sach viec tich hop file chung de sau; cac diem can hoi nguoi dung (gom quyet dinh mac dinh o tren).
Viet ro, khong dai dong thua; uu tien bang + chu ky ham. NGUOI DUNG XEM TIEN TRINH: tao file ${DOC} NGAY sau khi doc xong F/G/E (khung muc luc 1-9 ghi
'dang viet'), roi GHI TUNG MUC vao file ngay khi xong muc do (khong don het vao cuoi). Xong thi tra ve StructuredOutput (chia_viec dung cho workflow sau).`,
  { label: 'kien-truc-su', phase: 'Thiet ke', schema: SCHEMA_TK, effort: 'xhigh' })

if (!tk) return { loi: 'kien truc su khong tra ket qua' }
log('Thiet ke xong: ' + tk.chia_viec.length + ' viec')

phase('Phan bien')
log('B2/3 Ba phan bien doc lap: tieu chuan/thuy luc, CAD/C#5/kiem thu, day du/nguoi dung/chia viec')
const GOC = [
  { key: 'pb-tieu-chuan', goc: `GOC TIEU CHUAN + THUY LUC: doi chieu tung cong thuc, tri so, don vi, dieu kien trong thiet ke voi NGUYEN VAN ${ROOT}\\01_TRI_THUC\\08_CHUA_CHAY_NUOC\\tcvn-7336-2021-thuy-luc.md
 (Phu luc B, Bang 1-4, 5.2.x), qcvn10-2025-phu-luc-h.md, quy tac nguoi dung trong skill tkpccc-thuy-luc va F_loi_thuy_luc_port.md. Tim: cong thuc sai/thieu dieu kien, don vi lech,
 bo giai cay/vong/dac tinh nut khong nhat quan B.2.8-B.2.12, chon dau bat loi sai, vung tinh trai C07/05-11, hong nuoc + bom (B.3.8, B.3.9) sai, ca vang thieu hoac
 khong kiem duoc dung dieu can kiem, tri so dua vao ma ma khong co nguyen van, cho nao thuyet minh khong doi chung duoc.` },
  { key: 'pb-cad-csharp', goc: `GOC CAD + C# 5 + KIEM THU + SONG SONG: doi chieu thiet ke voi ma that (G_api_cad_thuy_luc.md + doc file ma trong worktree ${WT}\\07_CAD\\...): ham/chu ky
 goi lai co dung khong, API AutoCAD dung dung khong (Transaction, Polyline3d/Line Z, Table, layer, XData RegApp, chon doi tuong, block long/Xref), C# 5 vi pham,
 cad/ lo dung acmgd hoac ui/ dung JavaScriptSerializer, hop dong giao dien thieu/mo ho de 2 viec song song khong ghep duoc, file trung chu so huu, trung ten voi 20_
 hoac plugin chinh, build.bat glob/2 cap, script test (exe loc file thuan, DLL thu ngoai cad/ui, accoreconsole, TKPCCC_DU_LIEU), kiem_lien_ket.py, lenh moi khong
 khai PackageContents co bi loi khong, UI goi Cad qua phan chieu/delegate co chay khong, hieu nang (mang vai nghin dau phun).` },
  { key: 'pb-day-du', goc: `GOC DAY DU + NGUOI DUNG + CHIA VIEC: doi chieu thiet ke voi 4 diem nguoi dung chot 07/12 11:10 (muc 11 boi canh) va yeu cau goc (tinh thuy luc +
 so do khong gian; cau truc thu muc nhu thu muc me 07_CAD; nut ? MOI DONG; quet ban ve thay nhap tay; bang tren ban ve + thuyet minh HTML DAT/KHONG DAT).
 Tim: chuc nang nguoi dung chot bi thieu / lam nua voi (nhieu tang tu noi, mang vong, che do tinh nhanh khop web, khung xem 3D: xoay/zoom/pan/chon nut),
 luong nguoi dung kho dung (qua nhieu dau nhac, khong xem lai / sua duoc so quet truoc khi tinh), chia viec co file 2 chu hoac thieu chu, phu thuoc vong W2<->W3 va
 'buoc 0' co du de 4 viec song 1 chay song song THAT khong (moi viec bien dich tu kiem duoc khi viec khac chua xong?), ca thu thieu cho tinh nang da chot,
 diem nao o muc 9.3 sai mac dinh hoac nen chot khac.` },
]
const pbs = await parallel(GOC.map(g => () => agent(`${BOI_CANH}
VIEC: PHAN BIEN DOC LAP thiet ke ${DOC} (vua viet). Doc file thiet ke ky, roi kiem theo goc duoi. Muc tieu: tim loi THAT (co dan chung file:dong / dieu khoan), khong khen.
${g.goc}
Phan loai: chan (phai sua truoc khi viet ma, sai ket qua/khong bien dich/khong ghep duoc), nen_sua (nen sua), ghi_chu. Moi muc: van de + dan chung + cach sua cu the.
KHONG sua file nao.`, { label: g.key, phase: 'Phan bien', schema: SCHEMA_PB, effort: 'high' })))

const pbText = pbs.map((p, i) => p ? `### ${GOC[i].key}\nCHAN:\n- ${p.chan.join('\n- ')}\nNEN SUA:\n- ${p.nen_sua.join('\n- ')}\nGHI CHU:\n- ${p.ghi_chu.join('\n- ')}` : `### ${GOC[i].key}: (khong co ket qua)`).join('\n\n')

log('Phan bien xong: ' + pbs.map((p, i) => GOC[i].key + ' chan=' + (p ? p.chan.length : '?') + ' nen_sua=' + (p ? p.nen_sua.length : '?')).join('; '))
phase('Chinh sua')
log('B3/3 Sua thiet ke theo phan bien')
const tk2 = await agent(`${BOI_CANH}
VIEC: Sua thiet ke ${DOC} theo ${GOC.length} phan bien duoi (lan truoc 2 phan bien loi 503, phien sua da tu soat S1-S7 o muc 10: GIU S1-S7). Moi muc CHAN phai xu ly (sua thiet ke, hoac neu sai thi ghi ly do bac bo co dan chung); NEN SUA xu ly het neu hop ly.
Cap nhat muc 10 "Nhat ky phan bien 07/12" (giu S1-S7, them tung muc phan bien -> da sua / bac bo + ly do). Giu thiet ke gon, hop dong giao dien day du, chia viec ro.
Kiem lai: moi file co dung 1 chu so huu; hop dong du de W4/W5 viet song song voi W1-W3; ca vang du.
TRUOC KHI SUA, tu kiem chung tung muc CHAN bang ma / van ban that (phan bien cung co the sai; 2 phan bien cung bao = gan chac dung). Huong goi y cua phien dieu phoi:
- CommandClass: neu UI.dll DA co [assembly: CommandClass] (vd 15_THU_VIEN_BLOCK/ui/BangBlock.cs) thi AutoCAD chi quet kieu da khai => lop lenh UI cua 19_ PHAI khai
  [assembly: CommandClass(typeof(...))]; S1 sai thi sua lai va ghi ro trong nhat ky. Kiem tuong tu cho Cad.dll (partial class Lenh).
- Bo giai: nguoi dung chot mang vong + nhieu tang tu noi la TUY CHON THAT (khong chi 1 vong treo tai 1 nut). Can nhac BO GIAI TOAN CUC (Newton tren ap nut kieu
  Todini-Pilati / EPANET; cung cong thuc ton that PL B dP = Q^2 L/(100 K_T) hoac A Q^2 L/100, dau phun q = K*sqrt(P), cao do Z = H/100; bien: ap yeu cau tai dau
  bat loi => tim ap nguon bang giai 1 chieu don dieu) cho moi cau hinh (cay, nhieu vong, nhieu tang, nhieu cao do) — da thuc, khong mu; giu phuong phap dac tinh
  B.2.10 / B.2.12 cho cay cung cao do (trinh bay thuyet minh theo dung dieu khoan) va KIEM CHEO hai cach khop nhau tren ca vang. Ghi ro dieu khoan nao ap dung cho
  phan nao trong thuyet minh (B.2.12 50 % moi nua khi dung dang mot vong; ngoai dang do: giai toan cuc, ghi 'phuong phap giai mang, cung cong thuc PL B').
- Kiem ap max (<= 1 MPa dau phun 5.1.4, <= 0,4 MPa hong 5.2.23 ...) phai xet vi tri ap CAO NHAT; kiem ap min xet vi tri ap thap nhat.
- Nhap tang / khung / goc / cao do / nguon / vung phai co trong HOP THOAI (bang tang, moi dong co ?, nut chon khung / diem tren ban ve), dong lenh chi giu cho .scr / accoreconsole.
- chonSoDau C#: theo quy tac nguoi dung 05/11 (Omega = Stt / n la ket qua) khi SuaR4 = true; giu ban TS (12/9) chi cho ca vang SuaR4 = false.
- Buoc 0 phai du de 4 viec song 1 bien dich + tu kiem doc lap: dua MOI kieu dung chung (ke ca Ts* cua LoiTs neu W3 test can) vao buoc 0 cua chu so huu, hoac doi ca thu.

PHAN BIEN:
${pbText}

Tra ve StructuredOutput (chia_viec cap nhat).`, { label: 'chinh-sua', phase: 'Chinh sua', schema: SCHEMA_TK, effort: 'xhigh' })

return { thiet_ke: tk2 || tk, phan_bien: pbs }
