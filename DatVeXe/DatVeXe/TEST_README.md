# DatVeXe - Test Automation Guide

## Tổng Quan

Các file test được thiết kế để kiểm tra toàn diện hệ thống đặt vé xe:
- **Unit Tests**: Kiểm tra các action methods của VeController
- **Integration Tests**: Kiểm tra toàn bộ quy trình đặt vé qua UI

## Cấu Trúc Test Files

### 1. VeControllerTests.cs - Unit Tests
Kiểm tra các action method của VeController:
- **ChonGhe (GET)**: Hiển thị trang chọn ghế
  - ✓ Kiểm tra xác thực đăng nhập
  - ✓ Kiểm tra mã chuyến hợp lệ
  - ✓ Hiển thị thông tin chuyến xe

- **ChonGhe (POST)**: Xử lý đặt ghế
  - ✓ Lưu ghế vào session
  - ✓ Tạo vé mới trong database
  - ✓ Redirect tới trang thanh toán

- **ThanhToan (GET)**: Trang thanh toán
  - ✓ Kiểm tra đăng nhập
  - ✓ Hiển thị thông tin vé

- **ThanhToan (POST)**: Xử lý thanh toán
  - ✓ Xác nhận thanh toán
  - ✓ Redirect tới trang thành công

- **ThanhCong**: Trang hoàn tất
  - ✓ Hiển thị thông báo thành công

### 2. VeBookingIntegrationTests.cs - Selenium Integration Tests
Kiểm tra toàn bộ quy trình người dùng:
- Đăng nhập → Tìm chuyến → Chọn ghế → Thanh toán → Xác nhận

## Cài Đặt & Yêu Cầu

### Phần Cứng / Phần Mềm Tối Thiểu
- Windows 10 / Linux / macOS
- .NET SDK 8.0+
- Visual Studio 2022 hoặc Visual Studio Code
- Chrome Browser (cho Selenium tests)
- IIS Express hoặc tương đương

### Cài Đặt Dependencies

#### Windows:
```batch
cd "D:\Bảo đảm chất lượng phần mềm\DatVeXe_7\DatVeXe\DatVeXe"
dotnet restore DatVeXe\DatVeXe.csproj
dotnet restore DatVeXe.Tests\DatVeXe.Tests.csproj
```

#### Linux/macOS:
```bash
cd ~/DatVeXe_7/DatVeXe/DatVeXe
dotnet restore DatVeXe/DatVeXe.csproj
dotnet restore DatVeXe.Tests/DatVeXe.Tests.csproj
```

## Chạy Tests

### Phương Pháp 1: Sử Dụng Script Tự Động

#### Windows (Batch):
```batch
run-tests.bat
```

#### Windows (PowerShell):
```powershell
.\run-tests.ps1
```

#### Linux/macOS:
```bash
chmod +x run-tests.sh
./run-tests.sh
```

### Phương Pháp 2: Chạy Trực Tiếp Qua CLI

#### Chạy tất cả Unit Tests:
```bash
cd DatVeXe.Tests
dotnet test DatVeXe.Tests.csproj -c Release --logger "console;verbosity=detailed"
```

#### Chạy một test class cụ thể:
```bash
dotnet test DatVeXe.Tests.csproj -c Release --testclass DatVeXe.Tests.VeControllerTests
```

#### Chạy một test method cụ thể:
```bash
dotnet test DatVeXe.Tests.csproj -c Release --testmethod "VeControllerTests.ChonGhe_Get_UserNotLoggedIn_ShouldRedirectToLogin"
```

### Phương Pháp 3: Sử Dụng Visual Studio
1. Mở Solution trong Visual Studio
2. Vào menu **Test → Run All Tests**
3. Hoặc nhấn **Ctrl + R, A**

### Chạy Selenium Integration Tests

1. Đảm bảo IIS Express đang chạy project:
   ```bash
   # Trong Visual Studio: Nhấn F5 hoặc Ctrl + F5
   ```

2. Chạy Selenium tests:
   ```bash
   cd DatVeXe.Tests
   dotnet test DatVeXe.Tests.csproj -c Release --testclass DatVeXe.Tests.VeBookingIntegrationTests
   ```

## Các Test Cases

### Unit Tests - VeControllerTests

| Test | Mô Tả | Kỳ Vọng |
|------|-------|--------|
| `ChonGhe_Get_UserNotLoggedIn_ShouldRedirectToLogin` | Người dùng chưa đăng nhập | Redirect tới Login |
| `ChonGhe_Get_EmptyMaChuyen_ShouldRedirectToHome` | Mã chuyến rỗng/null | Redirect tới Home |
| `ChonGhe_Get_ChuyenXeNotFound_ShouldRedirectToHome` | Chuyến xe không tồn tại | Redirect tới Home |
| `ChonGhe_Get_ValidMaChuyen_ShouldReturnView` | Dữ liệu hợp lệ | Hiển thị trang |
| `ChonGhe_Post_UserNotLoggedIn_ShouldRedirectToLogin` | POST không đăng nhập | Redirect tới Login |
| `ChonGhe_Post_ValidData_ShouldSaveDataToSession` | Dữ liệu hợp lệ | Lưu session, redirect ThanhToan |
| `ChonGhe_Post_ShouldCreateNewTicket` | Tạo vé mới | Vé lưu trong DB |
| `ThanhToan_Get_UserNotLoggedIn_ShouldRedirectToLogin` | GET thanh toán không đăng nhập | Redirect tới Login |
| `ThanhToan_Post_ConfirmedPayment_ShouldRedirectToSuccess` | Xác nhận thanh toán | Redirect tới ThanhCong |
| `ThanhCong_UserLoggedIn_ShouldReturnView` | Hiển thị trang thành công | View render |
| `FullBookingProcess_ShouldCompleteSuccessfully` | Toàn bộ quy trình | All steps pass |

### Integration Tests - VeBookingIntegrationTests

| Test | Mô Tả | Kiểm Tra |
|------|-------|---------|
| `BookingProcess_Complete_Should_SuccessfullyCompleteBooking` | Quy trình đặt vé hoàn chỉnh | Tất cả steps chạy thành công |
| `SeatSelection_Should_UpdateSeatStatus` | Chọn ghế | Ghế được đánh dấu as selected |
| `BookingWithoutLogin_Should_RedirectToLogin` | Đặt vé không đăng nhập | Redirect hoặc lỗi |
| `SeatAvailability_Should_DisplayCorrectly` | Hiển thị ghế có sẵn | Danh sách ghế chính xác |
| `Payment_Process_Should_CompleteSuccessfully` | Thanh toán | Redirect tới ThanhCong |
| `RouteInfo_Should_DisplayCorrectly` | Thông tin chuyến | Dữ liệu hiển thị |
| `InvalidRouteCode_Should_ShowError` | Mã chuyến sai | Lỗi hoặc redirect |
| `FullUserFlow_Should_CompleteAllSteps` | Toàn bộ luồng người dùng | Login → Search → Select → Seats → Complete |

## Troubleshooting

### Lỗi: "dotnet: command not found"
**Giải pháp:** Cài đặt .NET SDK từ https://dotnet.microsoft.com/download

### Lỗi: "Could not find project file"
**Giải pháp:** Kiểm tra đường dẫn thư mục và đảm bảo đang trong thư mục đúng

### Lỗi: "Database connection failed" (Unit Tests)
**Giải pháp:**
- Kiểm tra connection string trong Web.config
- Đảm bảo database server đang chạy
- Chạy script SQL để tạo database

### Lỗi: "ChromeDriver not found" (Selenium Tests)
**Giải pháp:**
- Cài đặt package `Selenium.WebDriver.ChromeDriver`
- Hoặc tải ChromeDriver theo version Chrome: https://chromedriver.chromium.org

### Lỗi: "Port already in use" (Selenium Tests)
**Giải pháp:**
- Kill process đang dùng port: `netstat -ano | findstr :5000` (Windows)
- Hoặc thay đổi port trong BaseTest.cs

### Test chạy chậm
**Giải pháp:**
- Giảm Thread.Sleep() time
- Chạy với `-c Release` configuration
- Đóng các ứng dụng không cần thiết

## Báo Cáo Test Results

Test results sẽ được tạo trong folder:
```
DatVeXe.Tests/TestResults/
```

Xem chi tiết results:
```bash
# Tạo report HTML
dotnet test DatVeXe.Tests.csproj -c Release --logger "html" --resultsDirectory ./TestResults
```

## Best Practices

1. **Chạy tests trước khi commit:**
   ```bash
   dotnet test DatVeXe.Tests.csproj -c Release
   ```

2. **Tách Unit Tests và Integration Tests:**
   - Unit tests không phụ thuộc Database
   - Integration tests cần application running

3. **Mock Database cho Unit Tests:**
   - Sử dụng Moq để mock CNPMEntities2
   - Tránh affect thực data

4. **Selenium Tests cần UI running:**
   - Bắt buộc phải có IIS Express chạy
   - Chạy tests tại lúc off-peak

5. **Maintain Test Data:**
   - Sử dụng test accounts: `duy/12345678`
   - Admin accounts: `admin/adminpassword`

## CI/CD Integration

### GitHub Actions Example:
```yaml
name: Run Tests
on: [push, pull_request]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-dotnet@v1
        with:
          dotnet-version: '8.0'
      - run: dotnet test DatVeXe.Tests/DatVeXe.Tests.csproj -c Release
```

## Liên Hệ & Support

- **Issues:** Báo cáo issues tại repository
- **Test Failures:** Kiểm tra logs trong `TestResults/`
- **Database Issues:** Contact DBA hoặc DevOps team

---

**Version:** 1.0
**Last Updated:** 2026-03-26
**Author:** QA Team
