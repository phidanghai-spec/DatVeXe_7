# ============================================================
# Script: CreateTestData.ps1
# Mục đích: Tạo file Excel TestData_DatVeXe.xlsx với dữ liệu test
# Chạy 1 lần trước khi run test suite
# ============================================================

# Đường dẫn output
$TestResultsDir = Join-Path $PSScriptRoot "DatVeXe\DatVeXe\DatVeXe.Tests\TestResults"
$FilePath = Join-Path $TestResultsDir "TestData_DatVeXe.xlsx"

# Tạo thư mục nếu chưa có
if (-not (Test-Path $TestResultsDir)) {
    New-Item -ItemType Directory -Path $TestResultsDir | Out-Null
    Write-Host "Created: $TestResultsDir"
}

# Tìm EPPlus DLL từ NuGet cache hoặc packages
$EPPlusPath = Get-ChildItem -Path "$env:USERPROFILE\.nuget\packages\epplus" -Filter "EPPlus.dll" -Recurse |
    Where-Object { $_.FullName -match "net8.0" } |
    Select-Object -First 1 -ExpandProperty FullName

if (-not $EPPlusPath) {
    # Thử tìm trong thư mục bin của project
    $EPPlusPath = Get-ChildItem -Path $PSScriptRoot -Filter "EPPlus.dll" -Recurse |
        Select-Object -First 1 -ExpandProperty FullName
}

if (-not $EPPlusPath) {
    Write-Error "Không tìm thấy EPPlus.dll. Hãy build project trước để restore NuGet packages."
    Write-Host "Hoặc chạy: dotnet build `"$PSScriptRoot\DatVeXe\DatVeXe\DatVeXe.Tests\DatVeXe.Tests.csproj`""
    exit 1
}

Write-Host "Found EPPlus: $EPPlusPath"
Add-Type -Path $EPPlusPath

# Xóa file cũ nếu có
if (Test-Path $FilePath) {
    Remove-Item $FilePath -Force
    Write-Host "Deleted old file."
}

# Set License
[OfficeOpenXml.ExcelPackage]::License.SetNonCommercialPersonal("Phi")

# Tạo workbook mới
$package = New-Object OfficeOpenXml.ExcelPackage
$ws = $package.Workbook.Worksheets.Add("DatVeXe_TestCases")

# ========== HEADERS ==========
$ws.Cells["A1"].Value = "ID Test"
$ws.Cells["B1"].Value = "Tên Kịch Bản / Mục Tiêu Test"
$ws.Cells["C1"].Value = "Các Bước Thực Hiện (Steps)"
$ws.Cells["D1"].Value = "Dữ liệu (Data Test)"
$ws.Cells["E1"].Value = "Kết Quả Mong Đợi (Expected Result)"
$ws.Cells["F1"].Value = "Kết Quả Thực Tế (Actual Result)"
$ws.Cells["G1"].Value = "Trạng Thái"
$ws.Cells["H1"].Value = "Screenshot"

$headerRange = $ws.Cells["A1:H1"]
$headerRange.Style.Font.Bold = $true
$headerRange.Style.Fill.PatternType = [OfficeOpenXml.Style.ExcelFillStyle]::Solid
$headerRange.Style.Fill.BackgroundColor.SetColor([System.Drawing.Color]::LightBlue)
$headerRange.Style.HorizontalAlignment = [OfficeOpenXml.Style.ExcelHorizontalAlignment]::Center

# Helper function thêm row + border
function Add-Row {
    param($ws, $row, $id, $name, $steps, $data, $expected, $actual, $status, $screenshot)
    $vals = @($id, $name, $steps, $data, $expected, $actual, $status, $screenshot)
    for ($i = 0; $i -lt $vals.Count; $i++) {
        $cell = $ws.Cells[$row, $i + 1]
        $cell.Value = $vals[$i]
        $cell.Style.Border.BorderAround([OfficeOpenXml.Style.ExcelBorderStyle]::Thin)
    }
}

# ========== PHẦN 1: CUSTOMER ==========
$ws.Cells["A2"].Value = "[PHẦN 1: INTEGRATION TESTS - CUSTOMER]"
$ws.Cells["A2:H2"].Style.Font.Bold = $true

Add-Row $ws 3  "TC_Cus_01_P"  "Đăng nhập Customer (Đúng)" `
    "1. Truy cập /Account/Login`n2. Nhập thông tin & Submit" `
    "Username: ""duy""`nPassword: ""12345678""" `
    "Hệ thống chuyển hướng vào trang chủ, hiển thị tên tài khoản." `
    "" "Pass" ""

Add-Row $ws 4  "TC_Cus_01_F1" "Đăng nhập Customer (Sai Tên)" `
    "1. Truy cập /Account/Login`n2. Nhập thông tin & Submit" `
    "Username: ""duy_fake""`nPassword: ""12345678""" `
    "Hệ thống báo lỗi, vẫn ở lại trang đăng nhập." `
    "" "Fail" ""

Add-Row $ws 5  "TC_Cus_01_F2" "Đăng nhập Customer (Sai Mật Khẩu)" `
    "1. Truy cập /Account/Login`n2. Nhập thông tin & Submit" `
    "Username: ""duy""`nPassword: ""wrong_pass""" `
    "Hệ thống báo lỗi mật khẩu không đúng." `
    "" "Fail" ""

Add-Row $ws 6  "TC_Cus_01_F3" "Đăng nhập Customer (Bỏ Trống)" `
    "1. Truy cập /Account/Login`n2. Không nhập gì, bấm Submit" `
    "Username: ""`nPassword: """"" `
    "Validation HTML5 chặn lại, không gửi form." `
    "" "Fail" ""

Add-Row $ws 7  "TC_Cus_02_P"  "Đặt vé & Thanh toán VNPay (Đúng)" `
    "1. Chọn chuyến xe`n2. Chọn ghế trống`n3. Điền thông tin`n4. Xác nhận VNPay" `
    "Tên: ""Trần Đăng Duy""`nSĐT: ""0901234567""`nEmail: ""duy@gmail.com""" `
    "Hệ thống đặt vé thành công, chuyển sang trang lịch sử vé." `
    "" "Pass" ""

Add-Row $ws 8  "TC_Cus_02_F1" "Đặt vé (Bỏ trống form thông tin)" `
    "1. Chọn chuyến xe`n2. Chọn ghế trống`n3. Bỏ trống form`n4. Submit" `
    "Tên: ""`nSĐT: ""`nEmail: """"" `
    "Form báo lỗi đỏ, không tạo session VNPay." `
    "" "Fail" ""

Add-Row $ws 9  "TC_Cus_02_F2" "Đặt vé (Email sai định dạng)" `
    "1. Chọn ghế`n2. Điền email sai định dạng`n3. Submit" `
    "Tên: ""Trần Đăng Duy""`nSĐT: ""0901234567""`nEmail: ""khong_co_a_cong""" `
    "Thông báo lỗi định dạng Email, ngăn qua bước VNPay." `
    "" "Fail" ""

Add-Row $ws 10 "TC_Cus_02_F3" "Đặt vé (SĐT chứa chữ)" `
    "1. Điền thông tin cơ bản`n2. SĐT chứa ký tự chữ" `
    "Tên: ""Test User""`nSĐT: ""abc_xyz""`nEmail: ""test@mail.com""" `
    "Validation báo lỗi định dạng SĐT không hợp lệ." `
    "" "Fail" ""

Add-Row $ws 11 "TC_Cus_03_P"  "Hủy vé hợp lệ (> 2 ngày)" `
    "1. Vào trang MyBookings`n2. Bấm nút Hủy vé" `
    "Mã vé: vé đặt cho chuyến còn hơn 2 ngày nữa." `
    "Vé bị hủy thành công, hiển thị thông báo xanh." `
    "" "Pass" ""

Add-Row $ws 12 "TC_Cus_03_F1" "Hủy vé (Sát ngày chạy < 2 ngày)" `
    "1. Đặt vé chuyến ngày mai`n2. Bấm nút Hủy" `
    "Mã vé: chuyến đi vào ngày mai." `
    "Lỗi nghiệp vụ: 'Vé chỉ được hủy trước 2 ngày'." `
    "" "Fail" ""

Add-Row $ws 13 "TC_Cus_03_F2" "Hủy vé (Hủy lần 2 sau khi đã hủy)" `
    "1. Chọn vé đã ở trạng thái Đã Hủy`n2. Gọi API hủy lần 2" `
    "Mã vé: vé đang ở trạng thái Đã Hủy." `
    "Hệ thống chặn, báo lỗi 'Vé đã hủy trước đó'." `
    "" "Fail" ""

Add-Row $ws 14 "TC_Cus_03_F3" "Xem lịch sử vé khi chưa đăng nhập" `
    "1. Copy URL trang MyBookings`n2. Mở chế độ ẩn danh dán URL" `
    "Cookie: null (chưa đăng nhập)." `
    "Hệ thống tự động redirect về /Account/Login." `
    "" "Fail" ""

# ========== PHẦN 2: ADMIN ==========
$ws.Cells["A15"].Value = "[PHẦN 2: INTEGRATION TESTS - ADMIN]"
$ws.Cells["A15:H15"].Style.Font.Bold = $true

Add-Row $ws 16 "TC_Adm_01_P"  "Đăng nhập Admin (Đúng)" `
    "1. Truy cập /Account/Login`n2. Nhập thông tin Admin & Submit" `
    "Username: ""admin""`nPassword: ""adminpassword""" `
    "Hệ thống mở trình quản lý Admin." `
    "" "Pass" ""

Add-Row $ws 17 "TC_Adm_01_F1" "Đăng nhập Admin bằng tài khoản khách" `
    "1. Truy cập /Admin`n2. Dùng tài khoản Customer" `
    "Username: ""duy""`nPassword: ""12345678""" `
    "Hệ thống chặn quyền, redirect về trang Home." `
    "" "Fail" ""

Add-Row $ws 18 "TC_Adm_01_F2" "Đăng nhập Admin (Sai mật khẩu)" `
    "1. Truy cập /Account/Login`n2. Nhập mật khẩu sai" `
    "Username: ""admin""`nPassword: ""sai_mat_khau""" `
    "Hệ thống báo lỗi đăng nhập, không vào được Admin." `
    "" "Fail" ""

Add-Row $ws 19 "TC_Adm_02_P"  "Quản lý Đơn hàng & Thống kê" `
    "1. Vào trang Quản lý Đơn`n2. Tìm kiếm khách hàng" `
    "Search: ""Trần Đăng Duy""" `
    "Tìm đúng đơn của Customer. Bảng doanh thu hiển thị đúng." `
    "" "Pass" ""

Add-Row $ws 20 "TC_Adm_02_F1" "Quản lý Đơn hàng (Tìm khách không tồn tại)" `
    "1. Vào trang Quản lý Đơn`n2. Tìm tên không có trong hệ thống" `
    "Search: ""Nguyen_Khong_Ton_Tai""" `
    "Bảng hiển thị trống (0 kết quả), không báo lỗi." `
    "" "Fail" ""

Add-Row $ws 21 "TC_Adm_03_P"  "Thêm chuyến xe hợp lệ" `
    "1. Vào /Admin/AddTrip`n2. Điền đầy đủ thông tin`n3. Submit" `
    "Giá: ""150000""`nSố ghế: ""45""`nGiờ: ""10:00""`nNgày: ""2026-12-25""" `
    "Tạo chuyến xe thành công, xuất hiện trong danh sách." `
    "" "Pass" ""

Add-Row $ws 22 "TC_Adm_03_F1" "Thêm chuyến xe (Bỏ trống form)" `
    "1. Vào /Admin/AddTrip`n2. Không điền gì`n3. Submit" `
    "Giá: ""`nSố ghế: ""`nGiờ: """"" `
    "Hệ thống chặn, báo lỗi validation các trường bắt buộc." `
    "" "Fail" ""

# ========== PHẦN 3: DUAL SESSION ==========
$ws.Cells["A23"].Value = "[PHẦN 3: DUAL SESSION - KIỂM THỬ ĐỒNG THỜI]"
$ws.Cells["A23:H23"].Style.Font.Bold = $true

Add-Row $ws 24 "TC_Dual_01_P"  "Admin tạo chuyến – User thấy ngay (Realtime)" `
    "1. Admin tạo chuyến ngày 25/12/2026`n2. User reload tìm chuyến đó`n3. User đặt vé" `
    "Giờ: ""23:59""`nNgày: ""2026-12-25""`nGiá: ""150000""`nSố ghế: ""45""`nTên KH: ""Trần Đăng Duy""`nSĐT: ""0900230212""`nEmail: ""duy@gmail.com""" `
    "User tìm thấy chuyến Admin vừa tạo và đặt vé thành công." `
    "" "Pass" ""

Add-Row $ws 25 "TC_Dual_01_F1" "User nhập sai dữ liệu khi đặt vé Realtime" `
    "1. User chọn ghế chuyến Admin vừa tạo`n2. Nhập sai dữ liệu`n3. Submit" `
    "SĐT: ""chuoi_khong_hop_le""`nEmail: ""sai_dinh_dang""" `
    "Giao dịch không lưu, Admin không nhận được đơn." `
    "" "Fail" ""

Add-Row $ws 26 "TC_Dual_01_F2" "Racing Condition (Hai user tranh cùng 1 ghế)" `
    "1. User A và User B cùng bấm đặt ghế số 1`n2. Cả hai Submit cùng lúc" `
    "Ghế: Ghế số 1 của chuyến xe." `
    "Người sau bị báo lỗi: 'Ghế đã có người đặt trước'." `
    "" "Fail" ""

Add-Row $ws 27 "TC_Dual_01_F3" "Admin xóa chuyến xe khi User đang xem" `
    "1. User đang xem trang chi tiết chuyến`n2. Admin bấm xóa chuyến đó" `
    "ID chuyến: chuyến đang được User xem." `
    "User bấm Đặt Vé → Lỗi 'Chuyến xe không còn tồn tại'." `
    "" "Fail" ""

# ========== COLUMN WIDTHS ==========
$ws.Column(1).Width = 16
$ws.Column(2).Width = 42
$ws.Column(3).Width = 42
$ws.Column(4).Width = 38
$ws.Column(5).Width = 48
$ws.Column(6).Width = 48
$ws.Column(7).Width = 12
$ws.Column(8).Width = 30
$ws.Cells.Style.WrapText = $true
$ws.Cells.Style.VerticalAlignment = [OfficeOpenXml.Style.ExcelVerticalAlignment]::Top

# Lưu file
$package.SaveAs([System.IO.FileInfo]::new($FilePath))
$package.Dispose()

Write-Host ""
Write-Host "SUCCESS! File Excel da duoc tao tai:" -ForegroundColor Green
Write-Host $FilePath -ForegroundColor Cyan
Write-Host ""
Write-Host "Cac Test ID da tao:"
@("TC_Cus_01_P","TC_Cus_01_F1","TC_Cus_01_F2","TC_Cus_01_F3",
  "TC_Cus_02_P","TC_Cus_02_F1","TC_Cus_02_F2","TC_Cus_02_F3",
  "TC_Cus_03_P","TC_Cus_03_F1","TC_Cus_03_F2","TC_Cus_03_F3",
  "TC_Adm_01_P","TC_Adm_01_F1","TC_Adm_01_F2",
  "TC_Adm_02_P","TC_Adm_02_F1",
  "TC_Adm_03_P","TC_Adm_03_F1",
  "TC_Dual_01_P","TC_Dual_01_F1","TC_Dual_01_F2","TC_Dual_01_F3") | ForEach-Object { Write-Host "  - $_" }
