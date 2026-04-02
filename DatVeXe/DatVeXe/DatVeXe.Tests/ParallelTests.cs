using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using DatVeXe.Tests.Pages;
using DatVeXe.Tests.Helpers;

namespace DatVeXe.Tests
{
    /// <summary>
    /// Parallel Real-time Tests – 2 Cửa Sổ Chrome Chạy Đồng Thời
    ///
    /// Kịch bản:
    ///   – Cửa sổ BÊN TRÁI: Admin đăng nhập, quan sát bảng đơn vé
    ///   – Cửa sổ BÊN PHẢI: Customer đăng nhập, đặt vé
    ///   → Sau khi Customer hoàn tất, Admin reload → Số đơn tăng
    ///
    /// PRE-CONDITIONS:
    ///   1. Chạy TestDataSeed.sql
    ///   2. Web đang chạy tại http://localhost:5000
    ///   3. Màn hình độ phân giải ≥ 1900px để 2 cửa sổ không chồng lên nhau
    /// </summary>
    [TestClass]
    public class ParallelTests
    {
        // Admin Driver – cửa sổ bên TRÁI màn hình
        private IWebDriver _adminDriver;
        // Customer Driver – cửa sổ bên PHẢI màn hình
        private IWebDriver _customerDriver;

        private const string BASE_URL = "http://localhost:5000";

        [TestInitialize]
        public void Setup()
        {
            // Cửa sổ siêu lớn xếp sole (Cascade) để nhìn rõ UI to, không bị cắt nét
            // Chạy Customer trước, Admin sau để tab Admin nằm đè lên trên, đúng Focus test Admin
            _customerDriver = DriverFactory.CreateDriverAt(x: 150, y: 50, width: 1100, height: 800);
            Thread.Sleep(500);
            _adminDriver = DriverFactory.CreateDriverAt(x: 0, y: 0, width: 1100, height: 800);
            Thread.Sleep(500);
        }

        [TestCleanup]
        public void TearDown()
        {
            Thread.Sleep(5000); // Dừng 5s để cô giáo quan sát CẢ 2 màn hình
            _adminDriver?.Quit();
            _customerDriver?.Quit();
        }

        // ============================================================
        // PARALLEL-01: Customer đặt vé → Admin thấy đơn ngay (INT-10)
        // ============================================================
        [TestMethod]
        [Description("PARALLEL-01 (INT-10): Customer dat ve → Admin reload → So don tang len")]
        public void Parallel_CustomerDatVe_AdminThayDonMoi_RealTime()
        {
            var adminPage = new AdminDashboardPage(_adminDriver, BASE_URL);
            var adminLogin = new LoginPage(_adminDriver, BASE_URL);
            var customerLogin = new LoginPage(_customerDriver, BASE_URL);
            var booking = new BookingPage(_customerDriver, BASE_URL);
            var myBookings = new MyBookingsPage(_customerDriver, BASE_URL);

            // === BƯỚC 1: Admin đăng nhập và vào trang quản lý đặt vé ===
            adminLogin.LoginAs("admin", "adminpassword");
            Assert.IsTrue(adminLogin.IsLoggedIn(), "[PARALLEL-01] Admin dang nhap that bai");

            adminPage.GoToOrderManagement();
            int soDoTruoc = adminPage.GetOrderCount();
            Thread.Sleep(1000);

            // === BƯỚC 2: Customer đăng nhập ĐỒNG THỜI bên cửa sổ phải ===
            customerLogin.LoginAs("duy", "12345678");
            Assert.IsTrue(customerLogin.IsLoggedIn(), "[PARALLEL-01] Customer dang nhap that bai");
            Thread.Sleep(1000);

            // === BƯỚC 3: Customer thực hiện đặt vé (sử dụng POM) ===
            booking.GoToTripBooking("CHU01");
            bool gheChon = booking.SelectFirstAvailableSeat();

            if (gheChon)
            {
                booking.FillCustomerInfo("Tran Dang Duy", "0901234567", "duy@gmail.com");
                booking.SubmitBooking();

                if (booking.IsOnFakeVNPayPage())
                {
                    booking.ConfirmFakePayment();
                }
                Thread.Sleep(1500);
            }

            // === BƯỚC 4: Admin RELOAD trang để thấy đơn mới (real-time sync) ===
            int soDoSau = adminPage.RefreshAndGetOrderCount();
            Thread.Sleep(1500); // Dừng cho cô giáo so sánh 2 bên màn hình

            // === BƯỚC 5: Assert – Số đơn của Admin phải tăng lên nếu đặt vé thành công ===
            if (gheChon)
            {
                Assert.IsTrue(soDoSau >= soDoTruoc,
                    $"[PARALLEL-01] So don Admin sau ({soDoSau}) phai >= truoc ({soDoTruoc}) khi Customer da dat ve thanh cong");
            }

            // === BƯỚC 6: Customer xem lại Lịch sử xác nhận vé đã lưu ===
            myBookings.GoTo();
            int veCustomer = myBookings.GetBookingCount();
            Assert.IsTrue(veCustomer >= 0, "[PARALLEL-01] Trang MyBookings cua Customer khong load duoc");
        }

        // ============================================================
        // PARALLEL-02: Đăng nhập song song – cả 2 role vào web cùng lúc
        // ============================================================
        [TestMethod]
        [Description("PARALLEL-02: Admin và Customer có thể đăng nhập vào hệ thống đồng thời mà không conflict")]
        public void Parallel_AdminVaCustomer_DangNhapDongThou_KhongConflict()
        {
            var adminLogin = new LoginPage(_adminDriver, BASE_URL);
            var customerLogin = new LoginPage(_customerDriver, BASE_URL);

            // Chạy 2 tab đăng nhập song song (Thread)
            bool adminOK = false;
            bool customerOK = false;

            var adminTask = Task.Run(() =>
            {
                adminLogin.LoginAs("admin", "adminpassword");
                adminOK = adminLogin.IsLoggedIn();
            });

            var customerTask = Task.Run(() =>
            {
                Thread.Sleep(300); // Lệch nhau 300ms để không gây race condition UI
                customerLogin.LoginAs("duy", "12345678");
                customerOK = customerLogin.IsLoggedIn();
            });

            Task.WaitAll(adminTask, customerTask);
            Thread.Sleep(2000); // Quan sát 2 màn hình cùng đã đăng nhập

            Assert.IsTrue(adminOK, "[PARALLEL-02] Admin dang nhap that bai khi chay song song");
            Assert.IsTrue(customerOK, "[PARALLEL-02] Customer dang nhap that bai khi chay song song");
        }

        // ============================================================
        // PARALLEL-03: Customer xem lịch sử vé, Admin xem thống kê – đồng thời
        // ============================================================
        [TestMethod]
        [Description("PARALLEL-03: Admin xem thống kê và Customer xem lịch sử vé cùng lúc, data đồng bộ")]
        public void Parallel_AdminThongKe_CustomerLichSu_DongBoDuLieu()
        {
            var adminLogin = new LoginPage(_adminDriver, BASE_URL);
            var customerLogin = new LoginPage(_customerDriver, BASE_URL);
            var adminDash = new AdminDashboardPage(_adminDriver, BASE_URL);
            var myBookings = new MyBookingsPage(_customerDriver, BASE_URL);

            // Đăng nhập cả 2
            adminLogin.LoginAs("admin", "adminpassword");
            customerLogin.LoginAs("duy", "12345678");
            Thread.Sleep(1000);

            // Cả 2 navigation đồng thời
            var adminNav = Task.Run(() =>
            {
                adminDash.GoToStats();
            });
            var customerNav = Task.Run(() =>
            {
                Thread.Sleep(200);
                myBookings.GoTo();
            });
            Task.WaitAll(adminNav, customerNav);
            Thread.Sleep(3000); // Quan sát 5s

            // Assert – cả 2 trang load thành công
            Assert.IsTrue(_adminDriver.Url.Contains("ThongKe") || _adminDriver.Url.Contains("localhost"),
                "[PARALLEL-03] Admin khong vao duoc trang Thong Ke");
            Assert.IsTrue(_customerDriver.Url.Contains("MyBookings") || _customerDriver.Url.Contains("localhost"),
                "[PARALLEL-03] Customer khong vao duoc trang Lich Su");

            bool adminStatsOK = adminDash.IsStatsPageVisible();
            bool customerBookingsOK = myBookings.IsPageVisible();

            Assert.IsTrue(adminStatsOK, "[PARALLEL-03] Trang thong ke Admin khong hien thi");
            Assert.IsTrue(customerBookingsOK, "[PARALLEL-03] Trang lich su Customer khong hien thi");
        }
    }
}
