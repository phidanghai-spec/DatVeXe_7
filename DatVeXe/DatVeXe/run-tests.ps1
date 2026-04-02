# ====================================
# Test automation script for DatVeXe
# PowerShell version
# ====================================

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "      DAT VE XE - TEST AUTOMATION" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if dotnet is installed
try {
    $version = dotnet --version
    Write-Host "✓ Found dotnet version: $version" -ForegroundColor Green
} catch {
    Write-Host "✗ Error: dotnet CLI is not installed" -ForegroundColor Red
    Write-Host "Please install .NET SDK from https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}

Write-Host "[1/4] Restoring packages..." -ForegroundColor Yellow
Push-Location DatVeXe
& dotnet restore DatVeXe.csproj
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Error: Failed to restore packages" -ForegroundColor Red
    Pop-Location
    exit 1
}

Pop-Location
Push-Location DatVeXe.Tests
& dotnet restore DatVeXe.Tests.csproj
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Error: Failed to restore test packages" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "[2/4] Building main project..." -ForegroundColor Yellow
Push-Location ../DatVeXe
& dotnet build DatVeXe.csproj -c Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Error: Build main project failed" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "[3/4] Building test project..." -ForegroundColor Yellow
Pop-Location
Push-Location ../DatVeXe.Tests
& dotnet build DatVeXe.Tests.csproj -c Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Error: Build test project failed" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "[4/4] Running tests..." -ForegroundColor Yellow
Write-Host ""
Write-Host "===== UNIT TESTS (VeControllerTests) =====" -ForegroundColor Magenta
& dotnet test DatVeXe.Tests.csproj -c Release --no-build --logger "console;verbosity=detailed" --testmethod VeControllerTests
Write-Host ""
Write-Host "Note: Unit tests may require database connection." -ForegroundColor Yellow
Write-Host "To run Selenium integration tests, ensure IIS Express is running the web application." -ForegroundColor Yellow

Pop-Location

Write-Host ""
Write-Host "[Complete] Test automation finished!" -ForegroundColor Green
Write-Host ""
Write-Host "To run Selenium tests (VeBookingIntegrationTests):" -ForegroundColor Cyan
Write-Host "  - Ensure IIS Express is running the project" -ForegroundColor Gray
Write-Host "  - Run: dotnet test DatVeXe.Tests.csproj --testmethod VeBookingIntegrationTests" -ForegroundColor Gray
Write-Host ""
