---
name: tkpccc-hoc-ban-ve
description: Học cách vẽ và lấy block đẹp từ bộ bản vẽ mẫu (hồ sơ thẩm duyệt thật) cho plugin AutoCAD của TKPCCC — tải hàng loạt từ link OneDrive chia sẻ, bóc hàng nghìn DWG bằng một accoreconsole (layer, block, chữ, khung tờ, ảnh block), ghép ký hiệu với dòng chữ trong bảng ký hiệu, gom hình giống nhau thành bảng hình theo hệ, chọn rồi đưa vào thư viện. Dùng khi người dùng nói "chạy tiếp học bản vẽ", "học bản vẽ mẫu", "lấy block từ bản vẽ", "tải bản vẽ mẫu", "bóc hàng loạt DWG", "bảng hình block".
---

# Học bản vẽ mẫu

Việc đang tới đâu: mục "CHẠY TIẾP: học bản vẽ mẫu" ở đầu `07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md`. Kế hoạch đã duyệt: `12_KET_QUA/HOC_BAN_VE_MAU/KE_HOACH_DA_DUYET.md` (không commit). Khảo sát mã có hàm, dòng: `hien_trang_{block,ve,trithuc,congcu,phien}.json` cùng chỗ, chỉ đọc mục cần.

Chỗ chứa: bản gốc `07_CAD/03_DU_LIEU_VE/mau/file_cad_mau/<nhóm>/<công trình>/<số>.dwg` (bị chặn khỏi git; tên gốc, mã băm ở muc_luc.json cùng chỗ). Chạy ở `C:\TKPCCC_THU\hocmau` (biến `HM_THU_MUC`), lưu vào `dulieuthu/hocmau` bằng `python dulieuthu/chep.py vao`: mã bản vẽ là `<nhóm>_<công trình>_<số>`.

## Chạy (Git Bash, đứng ở `07_CAD`, `K=.claude/skills/tkpccc-hoc-ban-ve/scripts`)
1. **Tải:** `python -I -X utf8 $K/tai.py liet_ke` ⇒ `tai` ⇒ `kiem`. Chạy lại được, chỉ tải phần thiếu; 5,8 GB mất 8 phút. **Phạm vi chỉ 5 nhóm 02, 04, 07 (từ thư mục 50), 08, 10**, người dùng dặn ghi nhớ 01/01/2027, nằm ở hàm `trong_pham_vi`. Xong: `git status --short --untracked-files=all | grep file_cad_mau` phải rỗng.
2. **Lập danh sách:** `python -I -X utf8 $K/gom.py ds` (bỏ bản trùng mã băm, ghi ds.txt: mã, tệp gốc).
3. **Bóc, chạy nền:** `export ACAD_DIR='F:\Autodesk\AutoCAD 2021'; powershell -NoProfile -ExecutionPolicy Bypass -File $K/boc.ps1`. Một accoreconsole đọc lần lượt mọi tệp bằng `Database.ReadDwgFile` (`BocMau.cs`), khoảng 3 MB mỗi giây; không qua DXF. Ra `boc/<mã>.json.gz`, `anh/<vân tay>.png`; tệp hỏng vào hong.txt (kèm dòng mã lỗi), sập thì tự chạy tiếp tệp sau; muốn đọc lại tệp hỏng thì xoá dòng của nó.
4. **Phân tích:** `python -X utf8 $K/gom.py phan_tich` ⇒ tep.json (hệ, tên tờ từng bản vẽ), hinh.json (mỗi hình block: tên, chú thích đọc ở bảng ký hiệu, số công trình), nhom.json (gộp hình gần giống; chạy lại thì số nhóm đổi, nên chạy khi không ai đang dùng số cũ). KHÔNG dùng `-I` ở lệnh này (chạy nhiều tiến trình).
5. **Bảng hình:** `python -X utf8 $K/gom.py bang BC` (hệ: BC, CC, KHI, HK, DEN, LOA, BINH, SET, DIEN, XD) ⇒ `to/bang_BC_<i>.png`, 60 ô mỗi ảnh, số đỏ là `so` trong nhom.json. Tìm theo chữ: `gom.py tim "MODULE.*GIAM SAT" BC`; phóng to vài nhóm: `gom.py xem 12 57`; cắt đúng bảng ký hiệu gốc để đối chiếu hình với chữ: `gom.py goc 12 57` rồi `boc.ps1 -Lenh HM_ANH`.
6. **Tìm và xem tờ bản vẽ:** `gom.py to "SO DO NGUYEN LY.*BAO CHAY"` ra to_tim.json. Ghi to.txt, mỗi dòng `mã|x0|y0|x1|y1|rộng px|tệp png|trang` (trang 0 là Model), rồi `boc.ps1 -Lenh HM_ANH`. Chữ VNI, TCVN3 đã đổi sang Unicode. Hai lượt in cùng lúc phải đặt `HM_THU_MUC` khác nhau: chung một to.txt thì lượt sau đè lượt trước, ảnh thiếu mà không báo lỗi.
7. **Đo thói quen đặt thiết bị:** `gom.py kc <tệp json>` ({loại: regex chú thích}) ra khoảng cách tới thiết bị gần nhất, toạ độ mét ở bo_tri.json.
8. **Chọn hình cho một hệ** (đợt báo cháy 02/01/2027: workflow 13 agent, 57 phút): mỗi nhóm mã một agent chọn hình; agent khác không biết lựa chọn đó soát lại với bảng ký hiệu gốc (`gom.py goc`); một agent vẽ lại cả bộ cho cùng một lối; một agent nhìn bảng che mã rồi đoán tên, hình nào đoán sai thì sửa; cuối cùng mới sửa theo soát. Kết quả ở `to/chon.json`. Gửi người dùng MỘT bảng: `bang_chon.py <chọn> <ảnh ra>`, mỗi mã một ô gồm hình đang có, hình mẫu, hình vẽ lại; ô không có mẫu phải ghi rõ là đề xuất.
9. **Đưa vào thư viện:** ký hiệu vẽ lại sạch thì sửa `07_CAD/.claude/skills/tkpccc-cad-console/scripts/ve_hinh.py`, `python ve_hinh.py <ảnh nháp> ghi` để sinh hinh_bc.json, rồi `dung_thu_vien.ps1` cùng thư mục dựng lại `PCCC_Blocks.dwg` (giữ nguyên block người dùng đã sửa), `in_thu_vien.py` in lại mọi block từ AutoCAD để nhìn bằng mắt; thêm trạng thái block động thì sinh lại `PCCC_DONG.dwg` bằng skill `tkpccc-block-dong`; hình chép nguyên (mỗi mã vài kiểu) thì `python -X utf8 $K/gom.py nap <chọn.json> <ra.json>` lập danh sách từ vân tay hình, dựng plugin (`build.bat`), rồi `nap.ps1 -Ds <ra.json>`: lệnh `PCCC_NAPBLOCK` chép vào PCCC_SUU_TAM.dwg cạnh `PCCC_Blocks.dwg`, tên `<mã>_M1`, `_M2` (block động giữ nguyên cỡ, `"tl":1`), rồi chèn lại từng hình bằng thao tác spec `chen` và đặt cạnh ảnh bóc từ bản gốc ở `<ra>_doi_chieu.png`. PHẢI nhìn ảnh đó, hình lệch nhất đứng đầu: hình mất chữ hay mất nét không hiện ở log.

## Cấu trúc `boc/<mã>.json.gz`
`dv` (INSUNITS) · `trang` (tên layout) · `lop`: [tên, màu, kiểu nét, độ dày, cờ T tắt / D đóng băng / K không in, {loại: số, dai: tổng dài}] · `khoi`: [tên, cờ (1 động, 2 vô danh, 4 quá nhiều nét), số nét, số lần chèn, rộng, cao, gốc x, gốc y, vân tay, thuộc tính, chữ, tham số động, xref] ·
`chen`: [khối, x, y, tỉ lệ x, tỉ lệ y (âm = lật), góc, lớp, trang, cấp lồng, khối vô danh đang hiện hoặc -1, thuộc tính] · `chu`: [x mép trái, y giữa dòng, cao, góc, lớp, trang, chữ] · `khung`: hình chữ nhật kín [x0, y0, x1, y1, trang].

## Luật
- Không mở tệp gốc: `BocMau.cs` tự chép từng tệp một ra chỗ tạm, đọc xong xoá. Không chép cả bộ vào dự án, vì Google Drive phải chứa hai lần. Mỗi lúc một accoreconsole trên cả máy (`boc.ps1` giữ khoá `Global\TKPCCC_ACAD`; lệnh khác dùng accoreconsole thì cũng phải lấy khoá này). Từ gói nén chỉ bung `*.dwg`.
- Repo công khai: link chia sẻ, tên công trình, tên chủ đầu tư, logo không vào tệp được commit. Ký hiệu thông dụng vẽ lại sạch ⇒ `PCCC_Blocks.dwg`; hình chép nguyên của đơn vị khác ⇒ PCCC_SUU_TAM.dwg cạnh `PCCC_Blocks.dwg` (bị chặn khỏi git, chỉ có trên máy).
- Nhận mã theo chữ trong bảng ký hiệu của chính bản vẽ đó và nhìn hình, không đoán theo tên block. Trị số quy chuẩn không lấy theo bản mẫu.

## Bẫy
- Python đọc tệp tải về chạy với `-I -X utf8` (`-I` bỏ qua biến `PYTHONUTF8`).
- Git Bash: csc nhận đường dẫn tương đối có `/` là sai, phải đưa đường dẫn Windows đầy đủ (`boc.ps1` đã làm).
- Chữ trong CAD canh theo chân và đỉnh chữ hoa, GDI canh theo cả ô dòng: `VeAnh` đã bù.
- Block cả cụm, cả tờ thì đi vào trong tối đa 5 cấp, dừng ở 400.000 đối tượng; block chèn quá 50 lần không đi vào trong. Bản vẽ chạm trần có `dem` trên 400000.
