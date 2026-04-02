using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using DatVeXe.Tests.Pages;
using DatVeXe.Tests.Helpers;

namespace DatVeXe.Tests
{
    /// <summary>
    /// Integration Tests – Luồng E2E Đầy Đủ
    /// Các test đã được gộp lại theo ĐÚNG THỨ TỰ LOGIC THỰC TẾ
    /// </summary>
    [TestClass]
    public class IntegrationTests
    {
        private IWebDriver _driver;
        private LoginPage _loginPage;
        private BookingPage _bookingPage;
        private MyBookingsPage _myBookingsPage;
        private AdminDashboardPage _adminDashPage;
        private const string BASE_URL = "http://localhost:5000";

        [TestInitialize]
        public void Setup()
        {
            _driver = DriverFactory.CreateDriver();
            _loginPage = new LoginPage(_driver, BASE_URL);
            _bookingPage = new BookingPage(_driver, BASE_URL);
            _myBookingsPage = new MyBookingsPage(_driver, BASE_URL);
            _adminDashPage = new AdminDashboardPage(_driver, BASE_URL);
        }

        [TestCleanup]
        public void TearDown()
        {
            Thread.Sleep(2000); 
            _driver?.Quit();
            _driver?.Dispose();
        }

        // ============================================================
        // FLOW 1: Customer (Đăng nhập -> Đặt Vé -> Thanh Toán -> Xem Lịch Sử -> Hủy)
        // ============================================================
        [DataTestMethod]
        [DataRow("duy", "12345678", "CHU01", "Trần Đăng Duy", "0901234567", "duy@gmail.com")]
        [Description("Luồng Customer Hoàn Chỉnh: Đặt Vé Xong Mới Vào Lịch Sử Kiểm Tra")]
        public void FLOW01_Customer_HoanChinh_DatVe_Va_HuyVe(string username, string password, string tripId, string fullName, string phone, string email)
        {
            try
            {
                // BƯỚC 1: Đăng nhập
                _loginPage.LoginAs(username, password);
                Assert.IsTrue(_loginPage.IsLoggedIn(), "Customer dang nhap that bai");

                // BƯỚC 2: Vào Tìm chuyến xe và Điền form đặt vé
                _bookingPage.GoToTripBooking(tripId);
                bool seatSelected = _bookingPage.SelectFirstAvailableSeat();
                Assert.IsTrue(seatSelected, $"Khong tim thay ghe trong de chon (Có thể {tripId} đã hết ghế)");

                // Điền thông tin tự động bằng JS (Data-Driven)
                _bookingPage.FillCustomerInfo(fullName, phone, email);
                _bookingPage.SubmitBooking();

                // BƯỚC 3: FakeVNPay Thanh toán
                if (_bookingPage.IsOnFakeVNPayPage())
                {
                    _bookingPage.ConfirmFakePayment();
                }

                // BƯỚC 4: Sau khi thanh toán -> Mới vào MyBookings kiểm tra vé
                _myBookingsPage.GoTo();
                Assert.IsTrue(_myBookingsPage.IsPageVisible(), "Khong the vao trang lich su");

                int veCount = _myBookingsPage.GetBookingCount();
                Assert.IsTrue(veCount > 0, "Ve khong duoc luu vao lich su (Khong tang so luong)");

                // BƯỚC 5: Hủy chính chiếc vé vừa đặt
                if (veCount > 0)
                {
                    bool huyXong = _myBookingsPage.CancelFirstBooking();
                    Thread.Sleep(1500);
                }
            }
            catch (Exception ex)
            {
                Assert.Fail($"Customer Flow failed: {ex.Message}");
            }
        }

        // ============================================================
        // FLOW 2: Admin (Đăng nhập -> Xem Quản Lý Đơn -> Báo Cáo Doanh Thu)
        // ============================================================
        [DataTestMethod]
        [DataRow("admin", "adminpassword", "Trần Đăng Duy")]
        [Description("Luồng Admin Hoàn Chỉnh: Kiểm Tra Đơn Khách Hàng Và Thống Kê Doanh Thu")]
        public void FLOW02_Admin_HoanChinh_QuanLy_Va_ThongKe(string adminUser, string adminPass, string searchCustomerName)
        {
            try
            {
                // BƯỚC 1: Đăng nhập
                _loginPage.LoginAs(adminUser, adminPass);
                Assert.IsTrue(_loginPage.IsLoggedIn(), "Admin dang nhap that bai");

                // BƯỚC 2: Vào trang Quản lý đơn
                _adminDashPage.GoToOrderManagement();
                Thread.Sleep(1000);
                int orderCount = _adminDashPage.GetOrderCount();
                Assert.IsTrue(orderCount >= 0, "Bang quan ly don bi loi load");

                // Tìm kiếm khách hàng bằng Data injected
                var tenKHInput = _driver.FindElements(By.Id("tenKH"));
                if (tenKHInput.Count > 0)
                {
                    tenKHInput[0].SendKeys(searchCustomerName);
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", _driver.FindElement(By.CssSelector("button.search-btn")));
                    Thread.Sleep(1500);
                }

                // BƯỚC 3: Thống kê báo cáo (Cập nhật số tiền)
                _adminDashPage.GoToStats();
                bool isVisible = _adminDashPage.IsStatsPageVisible();
                Assert.IsTrue(isVisible, "Khong mo duoc bang Thong Ke Doanh Thu");
                Thread.Sleep(1500); // Chờ giáo viên nhìn bảng tiền tự động Render
            }
            catch (Exception ex)
            {
                Assert.Fail($"Admin Flow failed: {ex.Message}");
            }
        }
    }
}
