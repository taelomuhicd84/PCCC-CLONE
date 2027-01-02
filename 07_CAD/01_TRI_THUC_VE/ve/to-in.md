# Bộ tờ nộp (thao tác `to_in`)

Cú pháp: dòng `to_in` ở `07_CAD/01_TRI_THUC_VE/TU_VUNG.md`. Mã: `07_CAD/09_PCCC/08_TO_IN/cad/` (`ToInLoi.cs` tính, `ToInKhung.cs` khung, bìa, danh mục, `ToIn.cs` luồng chính). Ca thử: `04_KIEM_THU/ca_to_in.ps1`, `09_PCCC/08_TO_IN/04_KIEM_THU/ThuToIn.cs`.
Số đo lấy trên 64 công trình đã thẩm duyệt và mẫu 02_004 người dùng gửi: là cách trình bày, không phải quy chuẩn. Dòng ghi **(đề xuất)** là chưa hỏi người dùng, đổi được bằng ô nêu trong ngoặc.

## Máy làm gì
1. Tìm mặt bằng có thiết bị (nét nối nhau trong 1 m quanh thiết bị), đọc tên tầng từ chữ `MẶT BẰNG ... TẦNG ...` (cả font VNI, TCVN3). Không có tên: báo, để nguyên.
2. Xếp từng nét vào hệ: thiết bị, ống, dây theo đúng cách đếm của `PCCC_BOC`; chữ, nhãn theo layer; kích thước `PCCC_KT` theo thiết bị ở đầu đường gióng. Còn lại là nền kiến trúc.
3. Nền mỗi tầng chép thành một khối `TKPCCC_NEN_<n>`, mỗi hệ chèn một lần, nằm dưới thiết bị. Thiết bị CHUYỂN sang tờ (giữ handle, dữ liệu kèm), nên đếm không lặp. Kiến trúc gốc không đổi.
4. Khung, tên hình, bảng ký hiệu kèm số lượng; mỗi hệ một hàng; bìa và danh mục ở hàng đầu.
5. Tự soát: số thiết bị, mét ống trước và sau bằng nhau từng mã, không mất nét của người dùng; sai thì bỏ cả lượt, bản vẽ giữ nguyên.

## Cách bày
| Mục | Trị | Ô đổi |
|---|---|---|
| Khổ | A3, khung vẽ trong Model theo mm giấy nhân mẫu số tỉ lệ | `kho` |
| Khung tên (đề xuất: theo 02_004) | cột phải 43,6 mm; lề trái 13,7; từ trên xuống: mục đích phát hành 20, chủ đầu tư 53, đơn vị thiết kế và giám đốc 81, chủ trì và thể hiện 45, dự án 35, tên bản vẽ 25, hạng mục 11, kí hiệu và ngày 9. Chỗ logo để trống | `khung`, `o_ve` |
| Mục đích phát hành (đề xuất) | đánh dấu CHẤP THUẬN | `cong_trinh.muc_dich` |
| Tỉ lệ | mẫu số tròn nhỏ nhất cho hình lọt trên dải dưới 25 %, một tỉ lệ cho mọi hệ của tầng; hết góc trống cho bảng thì lên tối đa hai nấc | |
| Tên hình | `MẶT BẰNG <HỆ> <TẦNG>`, 4 mm, gạch chân, trùng ô tên bản vẽ | `ten` |
| Bảng ký hiệu | góc trống, chữ 2,0 rồi 1,8 mm, có cột SỐ LƯỢNG | |
| Số tờ | `BC-01`, hai chữ số, mỗi hệ đếm lại; bìa và danh mục không số | `dau_so` |
| Thứ tự trong hệ (đề xuất: theo mẫu người dùng) | mặt bằng rồi sơ đồ, chi tiết | `so_do_truoc` |
| Thứ tự hệ | báo cháy, chữa cháy, chữa cháy khí, đèn, bình, âm thanh, chống sét, hút khói, ngăn cháy, cấp điện | `he` |
| Bìa từng hệ (đề xuất) | một dòng giữa tờ | `bia_he` |

Layer: khung, bìa, danh mục `PCCC_TO`; tên `PCCC_TO_TEN`; bảng như thao tác `bang`.

## Sửa bản vẽ sau khi đã lập tờ
- Sửa thiết bị NGAY TRÊN TỜ: cứ sửa; gọi lại `to_in` thì giữ.
- Sửa kiến trúc ở bản gốc: gọi lại `to_in`, nền trên mọi tờ đổi theo. Đừng sửa trong khối `TKPCCC_NEN_*`, gọi lại là mất.
- Rải lại, đi lại ống bằng thao tác khác: gọi `{"op":"to_in","tra_ve":true}` trước, vì bản gốc lúc này không còn thiết bị.
- Chữ, nét vẽ thêm trên tờ: gọi lại vẫn còn, đi theo tờ đó.
- Gọi lại không tham số thì nhớ các ô đã khai (`hop`, `ten`, `hinh`, `he`, `khung`, `kho`, `dau_so`, khung tên); khai lại ô nào thì ô đó đổi.
- Dời, xoay cả tờ: thiết bị vẫn về đúng chỗ, vì mốc là khối nền.

## Giới hạn
- Nền nằm trong một khối hoặc xref lớn hơn mặt bằng: chưa chép được, máy báo; bung khối hoặc khai `hop` trùm cả khối.
- Khối chứa thiết bị của nhiều hệ: để lại bản gốc, máy báo.
- Chữa cháy chưa tách tờ sprinkler và tờ họng nước vách tường.
- Mặt bằng hai hệ vẽ sẵn ở hai chỗ: mỗi chỗ là một mặt bằng riêng; trùng tên thì khai `ten`.
