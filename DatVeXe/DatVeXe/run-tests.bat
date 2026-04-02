@echo off
REM ========================================
REM Script chạy Test cho DatVeXe Project
REM ========================================
REM Thay đổi thư mục làm việc
cd /d "%~dp0"

echo.
echo ========================================
echo      DAT VE XE - TEST AUTOMATION
echo ========================================
echo.

REM Kiểm tra xem Visual Studio hay dotnet CLI có cài đặt không
dotnet --version >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo Lỗi: dotnet CLI chưa được cài đặt hoặc không trong PATH
    echo Vui lòng cài đặt .NET SDK
    pause
    exit /b 1
)

echo [1/4] Khôi phục các package...
cd DatVeXe
dotnet restore DatVeXe.csproj
if %ERRORLEVEL% NEQ 0 (
    echo Lỗi: Khôi phục package thất bại
    pause
    exit /b 1
)

cd ..
cd DatVeXe.Tests
dotnet restore DatVeXe.Tests.csproj
if %ERRORLEVEL% NEQ 0 (
    echo Lỗi: Khôi phục package test thất bại
    pause
    exit /b 1
)

echo [2/4] Xây dựng project chính...
cd ..\DatVeXe
dotnet build DatVeXe.csproj -c Release
if %ERRORLEVEL% NEQ 0 (
    echo Lỗi: Build project chính thất bại
    pause
    exit /b 1
)

echo [3/4] Xây dựng project test...
cd ..\DatVeXe.Tests
dotnet build DatVeXe.Tests.csproj -c Release
if %ERRORLEVEL% NEQ 0 (
    echo Lỗi: Build project test thất bại
    pause
    exit /b 1
)

echo [4/4] Chạy các test...
echo.
echo ===== UNIT TESTS (VeControllerTests) =====
dotnet test DatVeXe.Tests.csproj -c Release --no-build --logger "console;verbosity=detailed" --testmethod VeControllerTests
echo.
echo Ghi chú: Unit tests có thể cần database connection.
echo Nếu muốn chạy integration tests Selenium, hãy đảm bảo IIS Express đang cạm web

echo.
echo [Xong] Test automation hoàn tất!
echo.
echo Để chạy Selenium tests (VeBookingIntegrationTests):
echo   - Đảm bảo IIS Express đang chạy project
echo   - Chạy: dotnet test DatVeXe.Tests.csproj --testmethod VeBookingIntegrationTests
echo.
pause
