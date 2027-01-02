# 07_CAD/01_TRI_THUC_VE/ve — VẼ lại / vẽ mới trong AutoCAD

Cú pháp thao tác spec: `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`. Nhận dạng bản gốc trước khi vẽ: `07_CAD/01_TRI_THUC_VE/nhan_dang/`. Quy trình từng bước (PDF -> bản vẽ, rải, đi dây): skill `07_CAD/.claude/skills/tkpccc-ve-cad/SKILL.md`, riêng báo cháy skill `07_CAD/.claude/skills/tkpccc-bao-chay/SKILL.md`.

| File | Nội dung |
|---|---|
| `quy_uoc.md` | đơn vị, layer (thiết bị, ống, dây, kiến trúc), chữ, kích thước, `MA_VT`; hình thức bản vẽ giống 100 % mẫu |
| `truc_tuong_cua.md` | vẽ trục, tường, vách, cột, cửa, tên phòng: thao tác + tiêu chí đạt |
| `bao_chay/` | rải đầu báo, chuông / nút / đèn, dây zone (mục lục ở `bao_chay/README.md`) |
| `den-exit-su-co.md` | EXIT trên cửa, EXIT chỉ hướng, đèn sự cố, sơ đồ chỉ dẫn thoát nạn (thao tác `den_exit`) |
| `tu-duy-di-day-di-ong.md` | tư duy chung: phân khu, chia zone, đi dây, đi ống sprinkler (người dùng dạy 11/11) |
| `so-do-nguyen-ly.md` | sơ đồ nguyên lý sprinkler, báo cháy, hút khói + tăng áp (thao tác `so_do`) |
| `so-do-chua-chay.md` | sơ đồ chữa cháy: sơ đồ không gian + sơ đồ nguyên lý bơm theo bản mẫu đã duyệt, mái kèo / giật cấp, block và layer mẫu (thao tác `so_do_chua_chay`, `mai`) |
| `chi-tiet-lap-dat.md` | tờ chi tiết lắp đặt (thao tác `chi_tiet`) và tờ ghi chú (`thuyet_minh` có `to`): hình nào, trị số ở đâu, chỗ nào là đề xuất |
| `mau-thuyet-minh-pccc.md` | văn thuyết minh mẫu chép nguyên văn theo hệ (`PCCC_THUYETMINH`; `build.bat` chép cạnh DLL) |

Chữa cháy (sprinkler, họng): đi ống ở `tu-duy-di-day-di-ong.md`, luật máy tự đi cả mạng sprinkler ở `ong-sprinkler.md`, sơ đồ không gian và cụm bơm ở `so-do-chua-chay.md`, sơ đồ trục đứng theo tầng ở `so-do-nguyen-ly.md`; có thêm luật thì lập `chua_chay/`.
