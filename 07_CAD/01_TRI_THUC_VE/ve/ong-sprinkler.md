# Ống sprinkler trên mặt bằng: luật máy tự đi (`tuyen` kiểu `"spr"`)
Rút từ các mặt bằng đã thẩm duyệt (`../mau/hoc-chua-chay-nuoc.md` mục 2, 5) và lời dạy ở `tu-duy-di-day-di-ong.md` mục 3. Trị số ở khoá `mang` của `03_DU_LIEU/ong_nhanh_dn.json`; cái nào là đề xuất từ mẫu thì tệp đó ghi rõ. Cài ở `07_CAD/09_PCCC/03_CHUA_CHAY/cad/OngSpr.cs`.

## Chọn lối
| Lối | Khi nào | Ống chính |
|---|---|---|
| `khai` | spec có `truc` | đúng đường người dùng, AI chỉ |
| `hanh_lang` | có hành lang và ít nhất 90 % đầu phun với tới bằng nhánh không quá 6 đầu | một vòng kín trong hành lang, cách tường 0,35 m; hốc cửa và ngách rộng dưới 1,7 m không đi vào |
| `gian` | còn lại | song song nóc mái; không có nóc thì theo phương dài của lưới đầu phun |

Hành lang: vùng tên hành lang, hoặc vùng máy đoán theo hình mà có từ hai cửa. Không theo được hành lang thì kết quả nói rõ vì sao.

## Gian rộng
1. Mỗi bên nóc là một mái, có ống chính riêng; nhánh không bắc qua nóc.
2. Mỗi ống chính gánh tối đa 6 hàng đầu (mái phẳng) hoặc 10 hàng (mái có nóc). Ống nằm giữa hai hàng đầu; nhóm lẻ thì phía ít đầu quay ra tường.
3. Trong khe giữa hai hàng, ống dời khỏi tường, cột; khe phải chui qua buồng thang, giếng thì thử lùi hoặc tiến một hàng.
4. Hai ống chính trở lên: nối hai đầu bằng ống biên thành vòng. Ống biên cách cột đầu ngoài 0,5 m; sát tường quá thì 0,3 m; vẫn chạm tường thì vào giữa hai cột đầu ngoài cùng.
5. Một ống chính cụt: chỉ khi một nguồn và không quá 20 đầu. Quá 20 đầu mà có từ 3 hàng thì chia hai ống chính khép vòng; chỉ 1–2 hàng, hoặc `truc` khai một đường, thì vẫn vẽ ống cụt và cảnh báo số đầu trên ống đó.

## Nhánh
- Thẳng, vuông góc ống chính, hai bên một ống chính là hai nhánh. Trong gian rộng đầu nào về ống gần nhất cùng mái; với hành lang thì cả phòng về một cạnh vòng.
- Đầu lệch cột tới 0,6 m rẽ ngang vào nhánh của cột dài hơn, không thành nhánh riêng sát bên.
- Không đi qua buồng thang, giếng, hộp kỹ thuật, thông tầng. Đầu sót nối vào nút nhánh gần nhất cùng phòng (dưới 6 m, thẳng hoặc chữ L); không được thì vào `chua_noi`, không vẽ bừa.

## Nguồn, cỡ ống, chữ
- Một hoặc hai điểm `nguon`; ống nguồn đi đường ngắn nhất không cắt nhánh, không đè đầu phun, hai chân cách nhau từ 0,5 m. Một nguồn thì nhắc 02 đường cấp (TCVN 7336:2021 5.2.24).
- Nhánh: cỡ theo số đầu phía sau, Bảng B.3 TCVN 7336:2021. Ống chính khép vòng: cả mạng một cỡ theo tổng số đầu. Tất cả là sơ bộ, chờ tính thủy lực.
- Chữ DN nằm dọc ống, xuôi theo khung nhìn đang xem; có `cao_ong` thì ống chính thêm dòng `BOP` (đáy ống). Mũi tên kèm số 1 trên nguồn và mỗi ống chính. Chật thì ống chính chỉ ghi cỡ, rồi mới tới đè tường; hết chỗ thì bỏ chữ. Chỗ nào thiếu đều đếm vào cảnh báo.
