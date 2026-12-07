# D — Quét kho tri thức FP cho plugin thuỷ lực + sơ đồ không gian 3D

Ngày quét: 07/12/2026. Nguồn: MCP `fp` (knowledge_search / knowledge_get / laws_search / commands_list). Chỉ ghi điều kho trả về, không bịa.
Độ tin theo nhãn kho: `verified` (đã kiểm bản chính), `secondary` (thứ cấp), `uncertain`, `assumption` (giả định làm việc), `experience` (kinh nghiệm).

## 0. Trạng thái công cụ FP
- Nhóm bật: prices (2), laws (3), files (6), sessions (2), jobs (4), pipeline (4), commands (2), knowledge (3).
- `commands_list`: chỉ có 2 máy tính tất định, đều về ỐNG GIÓ: `ong_gio` (chọn cỡ ống gió theo lưu lượng + vận tốc/tổn thất), `ton_ong_gio` (tôn ống gió).
  KHÔNG có lệnh máy nào cho thuỷ lực nước / sprinkler / họng nước.
- `knowledge_company_standard`: khoá này KHÔNG gắn tiêu chuẩn công ty (dùng kho chung) ⇒ không có danh sách layer/kiểu chữ/block bắt buộc từ FP.
- `laws_databases`: nha_pho 314, nha_dep 168, nha_xuong 361, y_te 181, **pccc 1209** (1118 verified, 91 uncertain).

## (a) Danh mục mục tri thức theo nhóm

### a1. Lập trình AutoCAD .NET (bộ kỹ năng acad-dotnet của Autodesk, MIT) — đều `secondary`
| id | Tiêu đề | Ý chính |
|---|---|---|
| m32e1215ac | Điểm vào ExtensionApplication, CommandClass | `[assembly: ExtensionApplication(typeof(App))]`, `[assembly: CommandClass(typeof(Commands))]`; App cài `IExtensionApplication` (Initialize/Terminate). |
| m02c9a1311 | csproj tiện ích AutoCAD | Gói NuGet: bản headless (DA, accoreconsole) dùng AutoCAD.NET.Core + AutoCAD.NET.Model; bản có giao diện dùng AutoCAD.NET; `ExcludeAssets="runtime"`. Nhắm net10 / AutoCAD 2027 — KHÁC với TKPCCC (AutoCAD 2021, .NET Framework 4.x, csc C# 5). |
| md5dbccb22 | Sửa target framework sau khi dựng mẫu | `GenerateTargetFrameworkAttribute=false` tránh xung đột với AutoCAD chủ. |
| m8e77de97d | Chạy thử: launchSettings, NETLOAD lần đầu | NETLOAD chọn DLL đầu ra rồi gõ lệnh. |
| me627b4ca5 | Gói .bundle: PackageContents.xml | ApplicationPackage (ProductCode GUID), RuntimeRequirements SeriesMin/SeriesMax, ComponentEntry ModuleName, `LoadOnAutoCADStartup True`. |
| m8c3ef92ce | accoreconsole trên Design Automation | `/i` tệp vào, `/al` nạp .bundle từ thư mục cha, `/s` script. |
| d972fcf5125d | Scaffold Skill — DA Bundle Packaging | Dòng lệnh mẫu `accoreconsole.exe /i ... /al ... /s ...`. |
| m7cb0d0c9b | Nén .bundle cho DA | Thư mục `.bundle` phải nằm ở gốc zip, nén sai thì không nạp và không báo lỗi. |
| m181756592, ma94f51103, mecd23cf22 | Civil 3D .NET | Lấy document từ `db` (chạy được trong accoreconsole) thay vì ActiveDocument — nguyên tắc dùng chung: làm việc trên `Database` đã biết, không dựa ActiveDocument. |

### a2. AutoLISP (diễn giải tài liệu Autodesk) — `secondary` trừ khi ghi khác
| id | Tiêu đề | Ý chính |
|---|---|---|
| d304bbaed273 | Thực hành viết lệnh AutoLISP — khung lệnh, *error*, UNDO, DCL (tài liệu mẹ) | Biến cục bộ, *error*, nhóm hoàn tác, khôi phục biến hệ thống, DCL. |
| d8e75204180a | CMDECHO 0, OSMODE 0, khôi phục (thông lệ) | Lưu giá trị cũ, trả lại cuối hàm và trong *error*; entmake/vla- không cần tắt OSMODE. |
| m02d1a084f | ssget + bộ lọc DXF | `"_X" "_W" "_C" "_P" "_L"`; lọc mã 0/8/62/2/6; `-4 <OR OR>`; tên lớp ở biến thì `(list (cons 8 ten))`. |
| m4fafe4646 | entget/entmod/entmake/entlast | Mã DXF 10/11/40/50/62/1/2; entmod không đổi được mã 0, 5. |
| m43edec23f | vla-/vlax- | `vlax-3D-point`, đổi ename ⇄ vla-object. |
| m86e888b01 | vl-load-com, ModelSpace | Gọi `(vl-load-com)` trước. |
| ma5cfe72ee | tblsearch / tạo lớp | Kiểm lớp/block có chưa trước khi dùng; entmake LAYER. |
| md4a535a84 | command, command-s, `_.`, pause | command-s an toàn trong *error*; tiền tố `_` chạy mọi ngôn ngữ. |
| m7969b4053 | getpoint/getdist/getkword/initget | Kiểm nil sau mỗi get. |
| m8cc19bdc1 | Kiểu dữ liệu | `(/ 7 2)` = 3 — chia nguyên; dùng `float`. |
| da8511520daf, d891bf9a4d2d | Tài liệu mẹ: AutoLISP giao tiếp AutoCAD; ngôn ngữ AutoLISP | Mục lục chung. |

### a3. Sinh bản vẽ tự động, script, bẫy hay gặp
| id | Tiêu đề | Độ tin | Ý chính |
|---|---|---|---|
| d2ed654eeb1e | Sinh bản vẽ cầu tự động (tài liệu mẹ) | — | AutoLISP vs DXF, cỡ chữ theo tỉ lệ, layout khoá tỉ lệ, script, kiểm. |
| d2513d7df30f | OSNAPCOORD, `_non` | secondary | Script truyền toạ độ vẫn bị bắt điểm (OSNAPCOORD mặc định 2) ⇒ OSMODE 0 / `_non` / UCS World. |
| m2acaa2ba8 | Vẽ trong phiên hay sinh DXF ngoài | assumption | Ít đối tượng, người dùng chỉnh tiếp ⇒ vẽ trong phiên. |
| m292b415c7 | Kiểm bản vẽ sinh tự động | experience | Đếm, đo ngược; chữ kích thước sinh từ toạ độ thật, không gõ cứng. |
| m9f953dd9d | Cỡ chữ theo tỉ lệ in | assumption | Model 1:1 mm; cao chữ Model = cao chữ giấy × mẫu số tỉ lệ (2,5 mm ở 1/100 = 250). |
| me250bda56 | FILEDIA, EXPERT | secondary | Dùng lệnh gạch đầu (-LAYER, -INSERT); EXPERT đổi số câu hỏi. |
| m0cdd5a638 | Chữ tiếng Việt sinh bằng LISP | secondary | LISPSYS 1/2 (từ 2021) mới Unicode; `%%c` = Ø; dùng phông TrueType. |
| m12ccdd49e | Script .scr lưu DWG, in PDF | secondary | BACKGROUNDPLOT 0; mỗi dấu cách = Enter. |

### a4. Thao tác AutoCAD người dùng (block, attribute, UCS, nét) — `secondary`
| id | Tiêu đề | Ý chính |
|---|---|---|
| m332a23b27 | ATTDEF: tag, mode | Tag duy nhất; Invisible vẫn trích xuất được; 1 dòng ≤ 255 ký tự. |
| m6f156b240 | BATTMAN, ATTSYNC, EATTEDIT | EXPLODE block mất giá trị attribute. |
| mba3a1c066 | Dynamic block | Chỉ thao tác 2D. |
| m1d711f7be | Tạo block: điểm gốc, layer 0, ByBlock | Vẽ nội dung block trên layer 0 để đổi màu theo layer đặt. |
| mcff6f0400 | Data Extraction đếm block | Gộp dòng giống nhau, cộng số lượng. |
| m31261167c | INSUNITS | Block không đơn vị chèn vào bản vẽ mm có thể phóng 25,4 lần. |
| m1427e4d55 | UCS xoay hệ trục | PLAN, UCSFOLLOW. |
| m16e2d9fdf | JOIN/PEDIT | Đối tượng không cùng mặt phẳng nối ra 3D polyline. |
| m9763d1ae3, m49f590b32, m26f37916f | LTSCALE/CELTSCALE, acadiso.lin, PSLTSCALE | Nét đứt hiện liền do hệ số. |
| m18b1e92fb | Lệnh đọc FP không thấy tập chọn người dùng | experience — "quét vùng" phải truyền toạ độ hai góc / tên lớp. |

### a5. Phần mềm MEP / thuỷ lực
| id | Tiêu đề | Độ tin | Ý chính |
|---|---|---|---|
| ma184ed0dd | Phần mềm thuỷ lực sprinkler: các bước và hệ số C | secondary | Chọn tiêu chuẩn → nhóm nguy cơ → cường độ + diện tích tính toán → khu bất lợi nhất → K (Q = K√P) + áp tối thiểu → tính ngược từ đầu phun xa nhất, H-W + phụ kiện theo chiều dài tương đương + chênh cao → mạng vòng lặp cân bằng nút → so đường đặc tính bơm. |
| d6bbd38ddfa4 | Tài liệu mẹ: phần mềm thuỷ lực sprinkler (NFPA), Ecodial, ETAP | — | Phần mềm nước ngoài không có TCVN: cường độ, diện tích phải nhập theo TCVN rồi tự kiểm. |
| m27f5e9f25 | MagiCAD Sprinkler Designer | secondary | Quy trình: vẽ mạng ống, đặt đầu phun, khai vùng được bảo vệ + vùng tính toán, chạy tính; 3 cách tính áp: đầu phun bất lợi nhất / áp bơm / áp cho trước tại một điểm. |
| mfe1d630ca | MagiCAD: nền chạy, dữ liệu sản phẩm | secondary | Revit 2025–2027, AutoCAD 2024–2027. |
| m2e61d9c1d | MagiCAD tính ống gió | secondary | Báo cáo in kèm số nút để khớp bản vẽ. |
| m2d00c9bd5 | AutoCAD MEP gửi bên AutoCAD thường | secondary | Đối tượng AEC; -EXPORTTOAUTOCAD phá thành nét. |
| mf0fc27a77 | Giả định ống PP-R S5, C = 140 | assumption | Ống nhựa cấp nước sinh hoạt. |

### a6. Hồ sơ bản vẽ cấp nước / PCCC
| id | Tiêu đề | Độ tin | Ý chính |
|---|---|---|---|
| m6c0d94389 | Tỷ lệ bản vẽ cấp thoát nước TCVN 5673 | secondary | Sơ đồ không gian toàn hệ 1:50; 1:100; 1:200; sơ đồ cấp và thoát vẽ riêng (TCVN 5673:2012 Bảng 1, 2). |
| m73c8aaa51 | Hồ sơ thi công cấp thoát nước TCVN 5673 | secondary | Thành phần: MB + mặt cắt + sơ đồ; bảng thống kê Mẫu số 4. |
| m4521183ad | Hồ sơ PCCC đủ để thi công | experience | Cần MB bố trí trên nền kiến trúc thật + **isometric** + sơ đồ phân vùng van; thuyết minh/bảng tính/khối lượng ra MỘT con số mỗi đại lượng. |
| m136d5d259 | Tiêu chuẩn cơ điện nhà ở | secondary | Ký hiệu đường ống và sơ đồ không gian theo TCVN 5673:2012; TCVN 4513:1988 còn hiệu lực. |
| d9e8b2de54a6 | Chạc Y xuôi chiều nước | secondary | Trên sơ đồ tuyến ống đánh mũi tên chiều nước chảy. |

### a7. VĂN BẢN NGUYÊN VĂN TCVN 7336:2021 trong kho (kind `official`, id `vb:tcvn-7336-2021#...`, verified)
Mục `vb:` KHÔNG mở được bằng knowledge_get (báo "official-text items are already complete in the search result") ⇒ chép từ kết quả knowledge_search.
Tìm bằng truy vấn có tiền tố `tcvn-7336-2021 <số mục> <từ khoá>`.
| id | Nội dung có trong kho | Ghi chú |
|---|---|---|
| vb:tcvn-7336-2021#Bảng 1 | Bảng 1 thông số theo nhóm 1–7 + CHÚ THÍCH 4–7 (K = S_tt/S) | đủ hàng nhóm 1–7 (kết quả rút gọn "…") |
| vb:tcvn-7336-2021#Bảng 3 | Bảng 3 phòng cao 10–20 m: cường độ, lưu lượng, diện tích | có đủ 3 khối |
| vb:tcvn-7336-2021#3.19 | Định nghĩa cường độ phun | |
| vb:tcvn-7336-2021#Phụ lục B | Tiêu đề PL B "(Tham khảo) Phương pháp tính toán … nước hoặc bọt bội số nở thấp" | |
| vb:tcvn-7336-2021#B.1.9 | Yêu cầu tính: lưu lượng từng đầu tăng theo khoảng cách tới đầu chủ đạo; lặp với ống lớn hơn nếu < Bảng 1,2,3; Drencher tính mọi đầu; xác định áp ống chính | NGUYÊN VĂN |
| vb:tcvn-7336-2021#B.2.1 | 4 sơ đồ mạng Hình B.1: A đối xứng, B bất đối xứng, C vòng đối xứng, D vòng bất đối xứng; I, II, III hàng; a, b…n, m nút | Hình không chép (bản gốc tr. 35) |
| vb:tcvn-7336-2021#B.2.2 | `q1 = K√P` (q1 l/s; K l/(s·MPa^0,5); P MPa) | NGUYÊN VĂN |
| vb:tcvn-7336-2021#B.2.11 | Tiêu đề "Tính toán mạng cụt không đối xứng" | chỉ tiêu đề |
| vb:tcvn-7336-2021#B.2.12 | Mạng vòng tính như mạng cụt, 50 % lưu lượng mỗi nửa vòng | NGUYÊN VĂN |
| vb:tcvn-7336-2021#B.3.4 | Đầu chủ đạo áp thấp nhất, xét lưu lượng từng đầu trong n đầu | NGUYÊN VĂN |
| vb:tcvn-7336-2021#B.3.10 | Từ điểm n (A, B) hoặc m (C, D) tới bơm: tổn thất theo chiều dài + cục bộ (van tín hiệu, van) | NGUYÊN VĂN |
| vb:tcvn-7336-2021#B.3.11 | `ΔP_i = Q²·L_i/(100·K_T)` hoặc `ΔP_i = A·Q²·L_i/100` (MPa; l/s; K_T l⁶/s²; A s²/l⁶) | NGUYÊN VĂN |
| vb:tcvn-7336-2021#Bảng B.1 | Sức cản đơn vị A theo DN 20–150, 3 mức nhám (lớn nhất / vừa / nhỏ nhất), đường kính tính toán | ĐỦ 10 hàng |
| vb:tcvn-7336-2021#Bảng B.2 | K_T (×10⁻⁶ l⁶/s²) ống thép hàn điện DN15–350 + ống thép dẫn khí và nước DN15–150 (đường kính ngoài, dày) | đủ; dấu * = mạng ngoài |
| vb:tcvn-7336-2021#Bảng B.3 | Số đầu phun gần đúng theo DN (≥ 0,5 MPa / ≤ 0,5 MPa) | |
| (laws) sprinkler.bang1.*.s_dau_max_dan_xuat | Trích B.3.2: `n ≥ S/Ω; Ω = L²` | laws db ghi `uncertain` (dẫn xuất) |
KHÔNG thấy trong kết quả: B.1.1–B.1.8, B.2.3–B.2.10 (công thức áp nút theo hàng, hệ số đặc tính hàng ống), B.3.1–B.3.3, B.3.5–B.3.9, Bảng 2 (kho). Có thể có nhưng chưa trúng truy vấn — phiên chép nguyên văn nên thử thêm `tcvn-7336-2021 B.2.3` … từng số.

### a8. Ghi chú PCCC (note) liên quan thuỷ lực
| id | Tiêu đề | Độ tin | Ý chính |
|---|---|---|---|
| mffd0450b5 | Cường độ / diện tích / thời gian theo nhóm (Bảng 1) | verified | nhóm 1: 0,08; ≥10 l/s; 60 m²; 30 ph; ≤4 m … |
| m0b48fd9c3 | Nhóm nguy cơ theo công năng (PL A) | verified | VP, chung cư, trường, BV, KS, nhà hàng = 1; TTTM, gara = 2 … |
| m277cc20a4 / d6044dd07701 | Số đầu theo DN (Bảng B.3) | verified | gần đúng, tính thuỷ lực quyết định |
| m2d7933513 | Vận tốc ≤ 10 m/s; ống hút ≤ 2,8 m/s; dốc; đai; thử áp 1,25·Plv | verified | TCVN 7336 mục 5.5 |
| m59775676a / d430b308036e | Đầu dự phòng; ≤ 800 đầu/van (1200 khi có công tắc dòng chảy); P đầu ≤ 1 MPa; P họng ≤ 0,4 MPa khi kết hợp; 57 °C | verified | mục 5.1, 5.2.3, 5.2.23 |
| m99e7176e1 / de59d1a8e6fd | Khoảng cách đầu–tường, đầu–trần 0,08–0,3 m | verified | mục 5.2.12, 5.2.22 |
| ma77bdc6c3 | ≤ 800 đầu/van, bảng phân vùng; kho theo Bảng 2 | experience | |
| m92182d087 / d9ad876dd8c0 | Họng nước PL H: cao 1,2 ± 0,15 m; >0,45 MPa giảm áp; ≤0,6 MPa thuỷ tĩnh; ≤5 họng/đoạn khoá; vòi 10/15/20 m; DN50 ≤ 4 l/s; tia đặc ≥ 6 m; 1 h | verified | QCVN 10:2025 H.2.4, 2.6, 2.7, 2.9, 2.12, 2.13, 2.17 |
| m56c92d497 | Số tia × l/s (H.5) chung cư, hành chính | verified | |
| m20a9dfe46 | Khi nào bắt buộc họng nước (QCVN 10 Bảng B.1) | verified | |
| maeb234b40 | Phòng bơm; cột áp = chênh cao + áp đầu lăng + ma sát + cục bộ + dự phòng; ngưỡng 6,5/5,5/4,5 bar ví dụ | secondary | |
| m492704d6b | Kiểm bơm mọi kịch bản; vòng cô lập 1 hướng tổn thất ≈ ×4 | experience | |
| m4fd84f390 | Hút dương so với MNTN; NPSHa | experience | |
| m9a528ce50 | Ống hút 1,5–2,4 m/s (thông lệ), NFPA 20 4,57 m/s; bể chia 2 ngăn | experience | |
| m7ec475f50 | Dự trữ trong bể chung giữ bằng cao độ miệng hút | experience | |
| m4af38836b | Ngưỡng mẫu F3.4 (≤5 họng/van, áp lăng ≤ 0,40 MPa) | secondary | KHÔNG dùng lại số bể/bơm |
| mabd208e77 / dbfb607ffbd7 | TCVN 4513 mục 6.16: cục bộ 30 % (sinh hoạt) / 20 % (SH–CC kết hợp) | secondary | có trích nguyên văn a) |
| mc6c3da4ab | Bể sinh hoạt W = 1,5·Q_ngày/n (TCVN 4513 8.11–8.12) | secondary | |
| td57a6e3a0 | Tiêu chuẩn hồ sơ PCCC hay dẫn | experience | TCVN 7336:2003 đã bị thay |

### a9. CSDL luật `pccc` (laws_search) — khoá có cấu trúc, dùng trực tiếp cho bảng tra plugin
- `sprinkler.bang1.nhomN.{i_nuoc,i_bot,q_min_nuoc,q_min_bot,s_tinh_toan,t_phut,l_max}` (verified), `sprinkler.bang1.ct1…ct9` (chú thích Bảng 1, verified),
  `sprinkler.am_tran.nhom1` (5.1.13), `sprinkler.bang1.nhomN.s_dau_max_dan_xuat` (uncertain, B.3.2 Ω = L²).
- `hong.bang_h7.dn{50,65}.tia{6..18}.d{13,16,19}` = QCVN 10:2025 Bảng H.7 (= QCVN 06:2022 Bảng 13): lưu lượng l/s + áp suất MPa cho vòi 10/15/20 m. verified.
- `hong.so_tia.*` = Bảng H.5 (chung cư theo tầng + hành lang; công cộng theo tầng + khối tích; gara kín theo thể tích khoang). verified.
- `hong.ap.du_max_tai_hong` (0,45 MPa), `hong.ap.tinh_max_he_rieng` (0,6 MPa); `gp.qc10.duong_ong_kho.h_gt` (2.4.4), `gp.qc10.nuoc_ngoai.mien_r` (2.3.2).
- Truy vấn "tổn thất áp lực sprinkler", "hong_nuoc", "Phụ lục B" không ra khoá thuỷ lực (Phụ lục B chưa số hoá trong laws db, chỉ có dạng `vb:` ở knowledge).

### a10. Bảng, chữ, field, in ấn — `secondary` trừ khi ghi khác
| id | Tiêu đề | Ý chính |
|---|---|---|
| m9edc98c8a | TABLE: công thức ô, Data Link Excel | Ô công thức `=A1`; Sum/Average/Count bỏ ô trống. |
| ma63641ffd | Annotative | TABLE KHÔNG annotative được; chữ/dim/block/attdef thì được. |
| m17a0a156d | STYLE: chiều cao 0, width factor | Kiểu chữ height 0 để chương trình tự truyền cao chữ. |
| m35da66188 | FIELD (---- / ####) | Field diện tích gắn polyline tự cập nhật; FIELDEVAL 0 để chốt số. |
| m328ee5a05 | getvar/setvar, khôi phục biến | Lưu và trả lại OSMODE, CMDECHO, CLAYER. |
| d9bf0355fcca | Nạp LISP: APPLOAD, load | Tệp nạp chỉ sống trong bản vẽ đang mở. |
| m755f252b1 | WBLOCK, thư viện block | Kiểm đơn vị block trước khi chèn. |
| m51da18f69, m309f4a49f, m0ecad3696 | Xuất PDF từng khung (lệnh plot tự động của FP) | experience/assumption — giới hạn lệnh plot của FP, không phải API AutoCAD. |
| de6208b08d62 | TCVN 5673 PL A: mục lục + bảng vật tư Mẫu số 4 | Cột: Số TT, Tên vật liệu, Đơn vị, Số lượng, Ghi chú. |
| m478f41eca | Ký hiệu đường ống TCVN 5673 mục 3.2 | 1C1, 2T1, OđC/OđT; **đường kính ghi ở chỗ ngắt ống hoặc dưới đường dóng**. |

### a11. Phần mềm MEP khác (tham khảo cách làm)
| id | Tiêu đề | Ý chính |
|---|---|---|
| m28497cc23 | AutoCAD MEP: kiểm kết nối, Solution Tip | Hai ống lệch Z một chút / khác mặt phẳng là KHÔNG nối — plugin cần dung sai khi dò nút. |
| mdb06b0f1a | AutoCAD MEP: system definition, layer key | Tab Rise and Drop: ký hiệu ống lên / xuống. |
| mecf82a622, m3091297a5, mf3cedbf0b | AutoCAD MEP ống gió | Không liên quan trực tiếp. |
| md778156d1, mb0e72c731, m2b9bd3240, m13711f578 | Revit MEP: Calculations, classification (Fire Protection Wet/Dry/Pre-Action), Pipe Sizing, lỗi flow = 0 | Pipe sizing chỉ Velocity/Friction, không theo TCVN; "flow 0" do ống chưa nối thật. |
| d5e171e5e8a9, db08ef693d5c | Tài liệu mẹ AutoCAD MEP + MagiCAD | MagiCAD chưa có TCVN 7336 ⇒ nhập lại cường độ, diện tích theo TCVN hoặc kiểm bằng bảng tính riêng; báo cáo đánh số nút khớp bản vẽ. |

## (b) Áp dụng cho plugin (rút từ kho, kèm id)
1. **Công thức lõi lấy nguyên văn TCVN 7336:2021 PL B từ kho** (kind official): `q1 = K√P` (B.2.2); `ΔP_i = Q²·L_i/(100·K_T)` hoặc `A·Q²·L_i/100` (B.3.11);
   bảng K_T (Bảng B.2) và A (Bảng B.1) đủ hàng ⇒ nạp thành bảng tra trong code, ghi nguồn `vb:tcvn-7336-2021#Bảng B.x`. Mạng vòng: 50 % mỗi nửa (B.2.12).
   Từ nút n/m về bơm cộng tổn thất cục bộ van (B.3.10). Lặp với DN lớn hơn nếu Q, cường độ < Bảng 1/2/3 (B.1.9). Kiểm v ≤ 10 m/s, ống hút ≤ 2,8 m/s (B.1.9, d5c77db23113).
   Hazen–Williams chỉ là cách của phần mềm nước ngoài (ma184ed0dd, secondary) — PL B dùng K_T / A, nên plugin lấy PL B làm phương pháp chính, H-W chỉ là tuỳ chọn.
2. **Hệ số K = S_tt/S** khi diện tích thực nhỏ hơn diện tích tính toán (Bảng 1 CT5 — laws `sprinkler.bang1.ct5.he_so_giam_q`; Bảng 3 CT4).
3. **Họng nước**: bảng tra Bảng H.7 lấy từ laws `hong.bang_h7.dn{50,65}.tia{..}.d{13,16,19}` (lưu lượng + áp cho vòi 10/15/20 m); số tia từ `hong.so_tia.*`;
   kiểm 0,45 MPa (giảm áp) và 0,6 MPa thuỷ tĩnh (`hong.ap.*`); họng kết hợp sprinkler ≤ 0,4 MPa (TCVN 7336 5.2.23 — d430b308036e).
4. **Cột áp bơm** = chênh cao hình học + áp đầu bất lợi + ma sát + cục bộ (+ dự phòng) (maeb234b40); kiểm mọi kịch bản + vòng cô lập 1 hướng (m492704d6b);
   hút dương so với MNTN (m4fd84f390); một hệ mốc cao độ cho mọi bản vẽ / bảng tính (m7ec475f50).
5. **Sơ đồ không gian**: tỉ lệ 1:50/1:100/1:200 (m6c0d94389, TCVN 5673 Bảng 1–2); ghi DN ở chỗ ngắt ống / dưới đường dóng (m478f41eca); mũi tên chiều nước (d9e8b2de54a6);
   hồ sơ PCCC phải có isometric + sơ đồ phân vùng van + bảng phân vùng ≤ 800 đầu/van (m4521183ad, ma77bdc6c3). Đánh số nút trên hình khớp báo cáo (cách MagiCAD — db08ef693d5c).
6. **Chữ, cỡ**: vẽ Model 1:1 mm, cao chữ = cao in × mẫu số tỉ lệ (m9f953dd9d); kiểu chữ height 0, phông TrueType có dấu (m17a0a156d, m0cdd5a638); `%%c` cho Ø.
   Chữ số liệu sinh từ chính toạ độ / kết quả, không gõ cứng; sau khi vẽ đếm và đo ngược (m292b415c7).
7. **Vẽ bằng toạ độ**: không đi qua `command` (OSNAPCOORD làm bắt điểm kéo lệch — d2513d7df30f); plugin C# tạo entity trực tiếp trong Transaction nên tránh được; nếu buộc gọi lệnh thì OSMODE 0 rồi trả lại.
8. **Chạy không giao diện**: làm việc trên `Database` đã biết thay vì ActiveDocument (m181756592 — nguyên tắc chạy được trong accoreconsole);
   `.bundle` + PackageContents.xml (me627b4ca5); accoreconsole `/i /al /s` (m8c3ef92ce). Lưu ý: acad-dotnet nhắm net10/AutoCAD 2027 — KHÔNG áp csproj/NuGet cho TKPCCC (C# 5, AutoCAD 2021).
9. **Quét chọn vùng**: kho chỉ có mẫu LISP `ssget` + bộ lọc DXF (m02d1a084f) — tương đương C# `SelectionFilter(TypedValue[])` với cùng mã DXF 0/8/2/-4.
   m18b1e92fb: lệnh FP đọc bản vẽ không thấy tập chọn người dùng ⇒ plugin phải tự hỏi chọn trong AutoCAD (đúng hướng của 19_TINH_TOAN_PCCC).
10. **Block thiết bị**: nội dung trên layer 0/ByBlock (m1d711f7be); tag attribute duy nhất, Invisible vẫn đọc được (m332a23b27); EXPLODE mất giá trị (m6f156b240);
    INSUNITS mm để không phóng 25,4 lần (m31261167c); JOIN nét không đồng phẳng ra 3D polyline (m16e2d9fdf).
11. **Bảng kết quả**: TABLE không annotative (ma63641ffd) ⇒ đặt bảng ở layout hoặc tính cỡ chữ theo tỉ lệ; cột vật tư theo TCVN 5673 Mẫu số 4 (de6208b08d62).

## (c) LISP / plugin / phần mềm tham khảo có trong kho
- KHÔNG có mã LISP hay plugin CỤ THỂ nào (không có tiện ích vẽ sơ đồ không gian, đánh số nút, ghi DN, tính dài ống, thống kê đầu phun). Kho chỉ có:
  - Mẫu thực hành AutoLISP tổng quát (d304bbaed273, d8e75204180a, m02d1a084f, m4fafe4646, m43edec23f, m86e888b01, ma5cfe72ee, md4a535a84, m7969b4053, m328ee5a05, d9bf0355fcca) — cú pháp mẫu, không có chương trình hoàn chỉnh.
  - Bộ kỹ năng acad-dotnet của Autodesk (MIT) — khung dự án, điểm vào, bundle, Design Automation (a1).
  - Sinh bản vẽ cầu tự động (d2ed654eeb1e) — bài học tổ chức chương trình sinh bản vẽ (LISP vs DXF/ezdxf), chữ theo tỉ lệ, kiểm ngược.
- Phần mềm: MagiCAD Sprinkler Designer (khai vùng được bảo vệ + vùng tính toán, 3 cách tính áp, đánh số nút); AutoCAD MEP (kết nối, Rise/Drop); Revit MEP (classification Fire Protection, pipe sizing);
  phần mềm thuỷ lực sprinkler theo NFPA 13 (H-W, lặp mạng vòng, so đường đặc tính bơm).
- Lệnh máy FP (`commands_list`): chỉ ống gió — không dùng cho thuỷ lực nước.

## (d) Kho KHÔNG có (đã tìm mà không ra)
- AutoCAD .NET API chi tiết: Transaction/OpenMode, Editor.GetSelection/SelectionFilter, Polyline3d, Jig, PaletteSet, XData/XRecord, View/VPOINT, xuất ảnh — truy vấn tiếng Anh và tiếng Việt đều rỗng hoặc chỉ ra ghi chú thao tác người dùng.
- Hình chiếu trục đo / isometric / axonometric (góc 30°, 45°, hệ số co) — kho báo "không có ghi chú".
- Bất kỳ LISP/plugin cụ thể nào vẽ sơ đồ không gian, đánh số nút, ghi DN, thống kê ống / đầu phun.
- TCVN 7336:2021 PL B các mục B.1.1–B.1.8, B.2.3–B.2.10, B.3.1–B.3.3, B.3.5–B.3.9, Bảng 2 (kho) — chưa trúng truy vấn (có thể có, cần thử từng số).
- QCVN 10:2025 Phụ lục H dạng `vb:` nguyên văn — chỉ có note/excerpt (trích H.2.6, H.2.12) và laws keys (Bảng H.5, H.7). Không thấy công thức tổn thất cuộn vòi (H.2.7 CT1) nguyên văn.
- QCVN 06:2022 phần cấp nước chữa cháy riêng — chỉ có qua đối chiếu "= QCVN 06:2022 Bảng 11/13, 5.2.x" trong khoá laws.
- Hệ số C Hazen–Williams cho ống thép chữa cháy (chỉ có giả định C = 140 ống nhựa — mf0fc27a77); TCVN 4513 Bảng 14 chỉ cho ống thép, ghi chú nghi chép sai dòng 50 mm (mabd208e77).
- `knowledge_company_standard`: không gắn ⇒ không có chuẩn layer/kiểu chữ/block của FP.
