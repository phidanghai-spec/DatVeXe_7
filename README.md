# DatVeXe — Automated Test Suite

> End-to-end UI automation test suite for a Vietnamese bus ticket booking system, built with C# · Selenium WebDriver · MSTest · .NET 8.

---

[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat-square&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Selenium](https://img.shields.io/badge/Selenium-4.41-43B02A?style=flat-square&logo=selenium&logoColor=white)](https://www.selenium.dev/)
[![MSTest](https://img.shields.io/badge/MSTest-3.1.1-blue?style=flat-square&logo=microsoftvisualstudio&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-mstest)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server/)
[![ASP.NET MVC](https://img.shields.io/badge/ASP.NET%20MVC-5.2.9-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/en-us/apps/aspnet/mvc)

---

<!-- SCREENSHOT SECTION -->
<!-- ══════════════════════════════════════════════════════════════════
     ACTION REQUIRED — Add screenshots to: docs/screenshots/
     Recommended screenshots to capture:
       1. demo.png        — Test Explorer showing all tests passing (green)
       2. parallel.png    — Two Chrome windows open side-by-side (Parallel test)
       3. excel_report.png — NhomD01_TCs.xlsx with Pass/Fail columns filled in
       4. booking_flow.png — Selenium automating the seat selection screen
     ══════════════════════════════════════════════════════════════════ -->

![Test Run Demo](./docs/screenshots/demo.png)
> *Screenshot: Visual Studio Test Explorer — all test classes passing. Replace with your own capture.*

---

## ✨ What This Project Covers

All test scenarios are derived from actual code in `DatVeXe/DatVeXe.Tests/`. No invented features.

- **Full End-to-End Booking Flow** — login → search route → select seat → fill customer info → fake-VNPay payment → confirm ticket → view booking history → cancel ticket
- **Admin Management Flows** — CRUD operations for routes (`TuyenXe`), trips (`ChuyenXe`), and user accounts (`KhachHang`/`NhanVien`) via the admin panel
- **Role-Based Access Control Verification** — asserts that Customer accounts cannot access `/Admin`, and Employee accounts access only the Employee Dashboard
- **Integration Test: Admin creates trip → Customer books it** — verifies real-time data propagation between admin and customer sessions
- **Dual-Session / Parallel Tests** — opens two separate Chrome windows simultaneously (admin + customer), verifies that a booking made by the customer is immediately reflected in the admin's order list
- **Excel-Driven Test Data** — test inputs are read from `NhomD01_TCs.xlsx`; test results (Pass/Fail, actual result, screenshot filename) are written back to the same file automatically
- **Automatic Screenshot on Every Test** — screenshots are saved to `DatVeXe.Tests/TestResults/Screenshots/` and the filename is recorded in the Excel report
- **Page Object Model (POM)** — dedicated page classes (`LoginPage`, `BookingPage`, `MyBookingsPage`, `AdminDashboardPage`) decouple test logic from DOM selectors

---

## 🛠️ Technology Stack

### System Under Test (SUT)

| Layer | Technology |
|---|---|
| Web Framework | ASP.NET MVC 5.2.9 (.NET Framework 4.7.2) |
| ORM | Entity Framework 6.5.1 (Code-First) |
| Database | Microsoft SQL Server Express (`CNPM` database) |
| UI Libraries | Bootstrap 5.2.3, jQuery 3.7.0 |
| Payment Stub | Custom Fake VNPay controller (no real gateway) |

### Test Project (`DatVeXe.Tests`)

| Tool | Version | Purpose |
|---|---|---|
| C# / .NET SDK | 8.0 | Test project runtime |
| MSTest Framework | 3.1.1 | Test runner & assertions |
| Selenium WebDriver | 4.41.0 | Browser automation |
| Selenium.Support | 4.41.0 | `WebDriverWait`, explicit waits |
| ChromeDriver | 146.0.7680.16500 | Chrome browser driver |
| DotNetSeleniumExtras | 3.11.0 | `ExpectedConditions` helpers |
| EPPlus | 8.5.1 | Read/write Excel test data & results |
| Moq | 4.20.70 | Mocking library |
| coverlet.collector | 6.0.0 | Code coverage collection |

---

## 🏗️ Architecture

```mermaid
graph TD
    subgraph Test["DatVeXe.Tests (.NET 8)"]
        TC["Test Classes\n(MSTest [TestClass])"]
        POM["Page Object Model\n(LoginPage, BookingPage\nMyBookingsPage, AdminDashboardPage)"]
        BT["BaseTest\n(Setup · Teardown · Helpers)"]
        DF["DriverFactory\n(ChromeDriver factory)"]
        EXCEL["Excel I/O\n(EPPlus – NhomD01_TCs.xlsx)"]
        TC --> POM
        TC --> BT
        BT --> DF
        TC --> EXCEL
    end

    subgraph Browser["Google Chrome (Incognito)"]
        SE["Selenium WebDriver 4.41"]
    end

    subgraph SUT["System Under Test (localhost:5000)"]
        MVC["ASP.NET MVC 5\nControllers"]
        DB["SQL Server Express\nDatabase: CNPM"]
        MVC --> DB
    end

    DF -- "new ChromeDriver()" --> SE
    SE -- "HTTP requests via CDP" --> MVC
    EXCEL -- "reads test data" --> TC
    TC -- "writes Pass/Fail + screenshots" --> EXCEL
```

### Database Schema (CNPM)

| Table | Key Columns | Description |
|---|---|---|
| `NhanVien` | `MaNV`, `TenDangNhap`, `ChucVu` | Staff & admin accounts |
| `KhachHang` | `MaKH`, `TenDangNhap` | Customer accounts |
| `TuyenXe` | `MaTuyen`, `DiemDi`, `DiemDen` | Bus routes |
| `ChuyenXe` | `MaChuyen`, `MaTuyen`, `GioKhoiHanh`, `Gia` | Scheduled trips |
| `ThanhToan` | `MaTT`, `PhuongThuc`, `TrangThai` | Payment records |
| `Ve` | `MaVe`, `MaChuyen`, `MaKH`, `SoGhe` | Booked tickets |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [.NET Framework 4.7.2](https://dotnet.microsoft.com/download/dotnet-framework/net472) (for the SUT project)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) with instance `.\SQLEXPRESS`
- [Google Chrome](https://www.google.com/chrome/) (any recent version — ChromeDriver 146.x matches Chrome 146)
- Visual Studio 2022 **or** VS Code + C# Dev Kit

---

### Step 1 — Clone and Set Up the Database

```bash
git clone https://github.com/phidanghai-spec/DatVeXe_7.git
cd DatVeXe_7/DatVeXe
```

Open **SQL Server Management Studio** (SSMS) and run the following scripts in order:

```sql
-- 1. Create schema and sample data
-- File: DatVeXe/SQLQuery1.sql
-- 2. Seed test accounts and additional data
-- File: DatVeXe/DatVeXe.Tests/TestDataSeed.sql
```

> **Note:** `SQLQuery1.sql` drops and recreates the `CNPM` database. Run it only on a development instance.

---

### Step 2 — Configure the Database Connection

Open `DatVeXe/DatVeXe/Web.config` and update the connection string to match your SQL Server instance:

```xml
<connectionStrings>
  <add name="CNPMEntities3"
       connectionString="metadata=res://*/Models.Model1.csdl|...;
         provider connection string=&quot;
         data source=YOUR_SERVER\SQLEXPRESS;
         initial catalog=CNPM;
         integrated security=True;
         MultipleActiveResultSets=True;
         App=EntityFramework&quot;"
       providerName="System.Data.EntityClient" />
</connectionStrings>
```

Replace `YOUR_SERVER` with your machine name (e.g., `DESKTOP-XXXXXX`).

---

### Step 3 — Restore Dependencies

```bash
# Restore the SUT project
cd DatVeXe/DatVeXe
dotnet restore DatVeXe.csproj

# Restore the test project
cd ../DatVeXe.Tests
dotnet restore DatVeXe.Tests.csproj
```

---

### Step 4 — Start the Web Application

In Visual Studio: press **F5** or **Ctrl+F5** to launch the SUT on IIS Express.
The app must be reachable at `http://localhost:5000` before running tests.

To verify:
```
curl http://localhost:5000/Home/Index
```

> **Tip:** If IIS Express uses a different port, update `baseUrl` in `DatVeXe/DatVeXe.Tests/BaseTest.cs`:
> ```csharp
> protected string baseUrl = "http://localhost:YOUR_PORT";
> ```

---

### Step 5 — Run the Tests

**PowerShell (recommended):**
```powershell
cd DatVeXe_7/DatVeXe
.\run-tests.ps1
```

**Bash / macOS / Linux:**
```bash
chmod +x run-tests.sh
./run-tests.sh
```

**Windows Batch:**
```batch
run-tests.bat
```

**Direct CLI (run all tests):**
```bash
cd DatVeXe/DatVeXe.Tests
dotnet test DatVeXe.Tests.csproj -c Release --logger "console;verbosity=detailed"
```

**Run a specific test class:**
```bash
dotnet test DatVeXe.Tests.csproj --filter "ClassName=DatVeXe.Tests.IntegrationTests"
```

**Run a single test method:**
```bash
dotnet test DatVeXe.Tests.csproj --filter "FullyQualifiedName=DatVeXe.Tests.IntegrationTests.FLOW01_Customer_HoanChinh_DatVe_Va_HuyVe"
```

---

## 📋 Required Environment Variables & Configuration

> Configured by `TestDataSeed.sql` and `App.config`/`Web.config`. Do **not** commit real credentials.

| Configuration / Variable | Default / Value | Description |
|---|---|---|
| Admin Username | `admin` | Admin login credential |
| Admin Password | `adminpassword` | Admin login password |
| Customer Username | `duy` | Customer login credential |
| Customer Password | `12345678` | Customer login password |
| Employee Username | `employee_test` | Employee login credential |
| Employee Password | `123456` | Employee login password |
| Target Base URL | `http://localhost:5000` | SUT Web App Base URL (`BaseTest.cs`) |
| DB Connection String | `data source=.\SQLEXPRESS;initial catalog=CNPM;...` | Entity Framework DB String (`Web.config`) |
| Excel Data File | `NhomD01_TCs.xlsx` | Data-driven test case repository |

---

## 🧪 Test Suite Overview & Execution

> Test method count is based on actual `[TestMethod]` / `[DataTestMethod]` declarations in the source files.

### Test Classes

| Class | Test Methods | Business Area |
|---|---|---|
| `UserManagementTests` | 1 flow (Add → Edit → Delete user) | User CRUD via admin panel |
| `TripManagementTests` | 1 flow (Add → Edit → Delete trip) | Trip CRUD via admin panel |
| `RouteManagementTests` | 1 flow (Add → Edit → Delete route) | Route CRUD via admin panel |
| `IntegrationBookingTests` | 1 integration (Admin creates trip → User books it) | Cross-role booking flow |
| `IntegrationTests` | 4 flows (FLOW01–FLOW04) | Full E2E & role-access tests |
| `ParallelTests` | 2 parallel tests | Dual-session concurrency |

**Total automated test methods: 10**

### Test Scenarios in Detail

| Test ID | Scenario | Expected Outcome |
|---|---|---|
| `TC_User_01` | Register → edit profile → admin deletes account | Full user lifecycle passes |
| `TC_Trip_01` | Admin adds trip → edits price → deletes trip | Trip CRUD completes without error |
| `TC_Route_01` | Admin creates route → updates destination → deletes | Route CRUD completes |
| `TC_Integration_01` | Admin creates trip, new user registers and books it | Booking appears in customer's history |
| `TC_Flow_01` | Customer full booking: login → seat selection → fake VNPay → cancel | Booking & cancellation successful |
| `TC_Flow_02` | Admin views order list and revenue charts | Dashboard data loads correctly |
| `TC_Flow_03` | Homepage search → route card click → seat diagram | Navigation flow works end-to-end |
| `TC_Flow_04` | Employee login → Employee Dashboard access | Role-based routing enforced |
| `TC_Parallel_01` | Customer books ticket while Admin watches order list | Admin order count increases in real time |
| `TC_Parallel_02` | Admin views stats + Customer views booking history simultaneously | Both sessions stable under concurrent load |

### Known Defects Discovered (from `Test-Data-DatVeXe.txt`)

| Test ID | Defect |
|---|---|
| `TC_Cus_02_F2` | Email format validation not enforced server-side; invalid email causes HTTP 500 instead of a friendly error |
| `TC_Adm_02_F` | Date-range filter accepts `FromDate > ToDate` without warning; returns an empty list silently |
| `TC_Dual_02_F` | Admin can create duplicate trips (same route, same departure time) — no uniqueness constraint on the server |

---

## 📂 Folder Structure

```
DatVeXe_7/
├── docs/
│   └── screenshots/                 # Demo screenshots & execution evidence
├── DatVeXe/
│   ├── DatVeXe.sln                  # Solution file
│   ├── run-tests.bat                # Windows batch runner
│   ├── run-tests.ps1                # PowerShell runner
│   ├── run-tests.sh                 # Bash runner
│   ├── SQLQuery1.sql                # DB schema + sample data
│   │
│   ├── DatVeXe/                     # System Under Test (ASP.NET MVC 4.7.2)
│   │   ├── Controllers/
│   │   │   ├── AccountController.cs      # Login, Register, Logout
│   │   │   ├── AdminController.cs        # Trip management (admin)
│   │   │   ├── AdminUserController.cs    # User management (admin)
│   │   │   ├── CustomerController.cs     # Customer profile & booking history
│   │   │   ├── DatVeController.cs        # Seat selection & booking
│   │   │   ├── TicketController.cs       # Ticket details & payment
│   │   │   ├── ThongKeController.cs      # Revenue statistics (admin)
│   │   │   ├── TuyenXeController.cs      # Route CRUD
│   │   │   └── HomeController.cs         # Homepage & search
│   │   ├── Models/                       # Entity Framework models (CNPM DB)
│   │   ├── Views/                        # Razor .cshtml templates
│   │   ├── Web.config                    # App settings & DB connection string
│   │   └── SQLQuery1.sql                 # Schema creation script
│   │
│   └── DatVeXe.Tests/               # Test project (.NET 8)
│       ├── BaseTest.cs                   # Setup, Teardown, Selenium helpers, Excel I/O
│       ├── UserManagementTests.cs        # TC_User_01
│       ├── TripManagementTests.cs        # TC_Trip_01
│       ├── RouteManagementTests.cs       # TC_Route_01
│       ├── IntegrationBookingTests.cs    # TC_Integration_01
│       ├── IntegrationTests.cs           # TC_Flow_01 – TC_Flow_04
│       ├── ParallelTests.cs              # TC_Parallel_01 – TC_Parallel_02
│       ├── Pages/
│       │   ├── LoginPage.cs              # POM – Login page
│       │   ├── BookingPage.cs            # POM – Seat selection & payment
│       │   ├── MyBookingsPage.cs         # POM – Booking history & cancel
│       │   └── AdminDashboardPage.cs     # POM – Admin order list & stats
│       ├── Helpers/
│       │   └── DriverFactory.cs          # ChromeDriver factory (normal & positioned)
│       ├── NhomD01_TCs.xlsx              # Excel test data source + result sink
│       ├── TestDataSeed.sql              # DB seed script for test environment
│       ├── Test-Data-DatVeXe.txt         # Manual test run results (reference)
│       ├── Testcase.md                   # Integration test case specifications (INT-01 to INT-18)
│       ├── AssemblyInfo.cs               # [assembly: DoNotParallelize]
│       └── TestResults/
│           └── Screenshots/              # Auto-saved screenshots per test
└── README.md                        # Project documentation
```

---

## 👤 Author

**Đặng Hải Phi** — 23DH112608  
**Role**: Full-Stack Developer & QA Automation Engineer  
**Project**: Course Assignment for *Bảo đảm Chất lượng Phần mềm* (Software Quality Assurance)  
**GitHub Profile**: [phidanghai-spec](https://github.com/phidanghai-spec)

---

## 📄 License

This project is created for academic and demonstration purposes as part of the *Bảo đảm Chất lượng Phần mềm* course. All rights reserved.
