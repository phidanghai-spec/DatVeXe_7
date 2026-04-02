#!/bin/bash

# ========================================
# Test automation script for DatVeXe
# ========================================

echo ""
echo "========================================"
echo "      DAT VE XE - TEST AUTOMATION"
echo "========================================"
echo ""

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null; then
    echo "Error: dotnet CLI is not installed"
    echo "Please install .NET SDK"
    exit 1
fi

echo "[1/4] Restoring packages..."
cd DatVeXe
dotnet restore DatVeXe.csproj
if [ $? -ne 0 ]; then
    echo "Error: Failed to restore packages"
    exit 1
fi

cd ..
cd DatVeXe.Tests
dotnet restore DatVeXe.Tests.csproj
if [ $? -ne 0 ]; then
    echo "Error: Failed to restore test packages"
    exit 1
fi

echo "[2/4] Building main project..."
cd ../DatVeXe
dotnet build DatVeXe.csproj -c Release
if [ $? -ne 0 ]; then
    echo "Error: Build main project failed"
    exit 1
fi

echo "[3/4] Building test project..."
cd ../DatVeXe.Tests
dotnet build DatVeXe.Tests.csproj -c Release
if [ $? -ne 0 ]; then
    echo "Error: Build test project failed"
    exit 1
fi

echo "[4/4] Running tests..."
echo ""
echo "===== UNIT TESTS (VeControllerTests) ====="
dotnet test DatVeXe.Tests.csproj -c Release --no-build --logger "console;verbosity=detailed" --testmethod VeControllerTests
echo ""
echo "Note: Unit tests may require database connection."
echo "To run Selenium integration tests, ensure IIS Express is running the web application."

echo ""
echo "[Complete] Test automation finished!"
echo ""
echo "To run Selenium tests (VeBookingIntegrationTests):"
echo "  - Ensure IIS Express is running the project"
echo "  - Run: dotnet test DatVeXe.Tests.csproj --testmethod VeBookingIntegrationTests"
echo ""
