# Tao 2 file Excel mau dau vao (so lieu GIA) vao 13_HSNT\02_DU_LIEU_VAO. Chay lai khi doi cot / khoa.
param([string]$Ra = (Join-Path $PSScriptRoot '..\02_DU_LIEU_VAO'))
$ErrorActionPreference = 'Stop'
$Ra = [IO.Path]::GetFullPath($Ra)
New-Item -ItemType Directory -Force $Ra | Out-Null

$congTrinh = @(
  @('KHOA', 'GIA_TRI', 'GHI_CHU'),
  @('TEN_CT', 'Nhà xưởng sản xuất ABC', 'Tên công trình'),
  @('DIA_DIEM', 'Lô A1, đường số 5, KCN XYZ, phường An Phú, Thành phố Hồ Chí Minh', 'Địa điểm xây dựng'),
  @('TINH_TP', 'TP. Hồ Chí Minh', 'Nơi ký, đầu biên bản'),
  @('NGAY_NT', '15/01/2027', 'Ngày nghiệm thu (dd/mm/yyyy)'),
  @('GIO_BD', '8h00', 'Giờ bắt đầu'),
  @('GIO_KT', '11h30', 'Giờ kết thúc'),
  @('SO_PC18', '01/NT', 'Số văn bản mẫu PC18'),
  @('QUY_MO', "Công trình Nhà xưởng sản xuất ABC được xây dựng trên khu đất có diện tích 1.500 m2, gồm các khối nhà sau:`n- Nhà xưởng: 02 tầng, diện tích xây dựng khoảng 1.000 m2, tổng diện tích sàn 2.000 m2, chiều cao công trình khoảng 12 m;`n- Nhà bảo vệ: 01 tầng, diện tích 10 m2;`n- Phòng bơm PCCC: 01 tầng, diện tích 25 m2.", 'Mỗi dòng (Alt+Enter) thành 1 đoạn'),
  @('TU_BAO_CHAY', 'Trung tâm báo cháy 10 zone', 'Câu trong BB 2.1'),
  @('MO_TA_BAO_CHAY', 'Hệ thống báo cháy của công trình là hệ thống báo cháy loại thường, gồm 01 tủ báo cháy 10 zone.', 'Câu mở đầu mục báo cháy'),
  @('MO_TA_TRAM_BOM', 'nằm ngoài công trình gồm 01 bơm điện Q=108 m3/h, H=60 m.c.n (bơm chính); 01 bơm diesel dự phòng Q=108 m3/h, H=60 m.c.n; 01 bơm bù áp Q=2 L/s, H=70 m.c.n và tủ điều khiển bơm.', 'Sau "- Trạm bơm:"'),
  @('MO_TA_BE_NUOC', 'đặt bên ngoài công trình với khối tích chứa nước chữa cháy 108 m3 dùng để cấp nước cho hệ thống chữa cháy.', 'Sau "- Bể nước chữa cháy:"'),
  @('MO_TA_CC_TRONG_NHA', 'Lắp đặt mạch vòng cấp nước chữa cháy vách tường kết hợp sprinkler, đường ống chính DN100 cấp cho 10 tủ chữa cháy vách tường DN50, 200 đầu phun sprinkler K=8.0, 68 độ C.', 'Mô tả chữa cháy trong nhà'),
  @('ONG_CHINH', 'ống STK DN100', 'Loại ống chính (BB 2.3)')
)
$donVi = @(
  @('VAI_TRO', 'TEN_DON_VI', 'DIA_CHI', 'DANH_XUNG', 'NGUOI_DAI_DIEN', 'CHUC_VU'),
  @('CDT', 'Công ty TNHH ABC', 'Số 1 đường A, phường B, Thành phố Hồ Chí Minh', 'Ông', 'Nguyễn Văn A', 'Giám đốc'),
  @('TC', 'Công ty TNHH PCCC Thi Công Mẫu', 'Số 2 đường C, phường D, Thành phố Hồ Chí Minh', 'Ông', 'Trần Văn B', 'Giám đốc'),
  @('GS', 'Công ty TNHH Tư Vấn Giám Sát Mẫu', 'Số 3 đường E, phường F, Thành phố Hồ Chí Minh', 'Bà', 'Lê Thị C', 'Kỹ thuật'),
  @('TK', 'Công ty TNHH PCCC Thi Công Mẫu', '', '', '', '')
)
$khoiLuong = @(
  @('HE_THONG', 'VI_TRI', 'TEN_THIET_BI', 'DVT', 'SO_LUONG', 'ZONE', 'GHI_CHU'),
  @('BAO_CHAY', 'Nhà xưởng', 'Tủ trung tâm báo cháy 10 kênh', 'tủ', 1, '', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Đầu báo cháy khói', 'cái', 9, '1', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Chuông báo cháy', 'cái', 1, '1', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Đèn chỉ thị ngoài nhà', 'cái', 3, '1', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Đầu báo cháy khói', 'cái', 20, '2', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Đầu báo cháy nhiệt', 'cái', 3, '2', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Chuông báo cháy', 'cái', 2, '2', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Nút nhấn báo cháy', 'cái', 4, '3', ''),
  @('BAO_CHAY', 'Nhà xưởng', 'Kết nối van báo động, công tắc dòng chảy', '', '', '4', 'SL trống: chỉ ghi câu zone, không vào bảng'),
  @('DEN', 'Nhà xưởng', 'Đèn Exit chỉ lối thoát nạn', 'cái', 8, '', ''),
  @('DEN', 'Nhà xưởng', 'Đèn chiếu sáng sự cố', 'cái', 12, '', ''),
  @('BINH', 'Nhà xưởng', 'Bình chữa cháy bột ABC 8kg', 'bình', 16, '', ''),
  @('BINH', 'Nhà xưởng', 'Tủ dụng cụ phá dỡ thô sơ', 'tủ', 1, '', ''),
  @('BINH', 'Nhà xưởng', 'Tiêu lệnh, nội quy PCCC', 'bộ', 8, '', ''),
  @('VACH_TUONG', 'Nhà xưởng', 'Cuộn vòi DN50x20m', 'cuộn', 10, '', ''),
  @('VACH_TUONG', 'Nhà xưởng', 'Van góc DN50', 'cái', 10, '', ''),
  @('VACH_TUONG', 'Nhà xưởng', 'Lăng phun DN50', 'cái', 10, '', ''),
  @('VACH_TUONG', 'Nhà xưởng', 'Họng tiếp nước 2 cửa DN65', 'cái', 1, '', ''),
  @('SPRINKLER', 'Nhà xưởng', 'Đầu phun sprinkler hướng lên, DN20, K=8.0, 68 độ C', 'cái', 180, '', ''),
  @('SPRINKLER', 'Nhà xưởng', 'Đầu phun sprinkler hướng xuống, DN20, K=8.0, 68 độ C', 'cái', 20, '', ''),
  @('BOM', 'Phòng bơm', 'Máy bơm động cơ điện chính', 'bộ', 1, '', ''),
  @('BOM', 'Phòng bơm', 'Máy bơm động cơ diesel dự phòng', 'bộ', 1, '', ''),
  @('BOM', 'Phòng bơm', 'Máy bơm bù áp', 'bộ', 1, '', '')
)

function Ghi-Sheet($ws, $rows, [string]$ten) {
  $ws.Name = $ten
  $nc = $rows[0].Count
  $a = New-Object 'object[,]' $rows.Count, $nc
  for ($i = 0; $i -lt $rows.Count; $i++) { for ($j = 0; $j -lt $nc; $j++) { $a[$i, $j] = $rows[$i][$j] } }
  $ws.Range('A1').Resize($rows.Count, $nc).Value2 = $a
  $ws.Rows.Item(1).Font.Bold = $true
  $ws.UsedRange.Columns.AutoFit() | Out-Null
  $ws.UsedRange.WrapText = $false
}

$x = New-Object -ComObject Excel.Application
$x.Visible = $false; $x.DisplayAlerts = $false
try {
  $wb = $x.Workbooks.Add()
  while ($wb.Worksheets.Count -lt 2) { $wb.Worksheets.Add() | Out-Null }
  Ghi-Sheet $wb.Worksheets.Item(1) $congTrinh 'CONG_TRINH'
  Ghi-Sheet $wb.Worksheets.Item(2) $donVi 'DON_VI'
  $wb.Worksheets.Item(1).Columns.Item(2).ColumnWidth = 90
  $wb.Worksheets.Item(1).Columns.Item(2).WrapText = $true
  $wb.SaveAs([string](Join-Path $Ra 'THONG_TIN_CONG_TRINH_MAU.xlsx'), 51); $wb.Close($false)
  $wb = $x.Workbooks.Add()
  Ghi-Sheet $wb.Worksheets.Item(1) $khoiLuong 'KHOI_LUONG'
  $wb.SaveAs([string](Join-Path $Ra 'KHOI_LUONG_MAU.xlsx'), 51); $wb.Close($false)
} finally { $x.Quit() }
Write-Host "OK $Ra"
