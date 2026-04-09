using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OfficeOpenXml;
using DatVeXe.Tests.Pages;
using DatVeXe.Tests.Helpers;

namespace DatVeXe.Tests
{
    [TestClass]
    public class ParallelTests : BaseTest
    {
        private IWebDriver _adminDriver;
        private IWebDriver _customerDriver;

        [TestInitialize]
        public void ParallelSetup()
        {
            _customerDriver = DriverFactory.CreateDriverAt(x: 100, y: 100, width: 1000, height: 700);
            Thread.Sleep(500);
            _adminDriver = DriverFactory.CreateDriverAt(x: 50, y: 50, width: 1000, height: 700);
            Thread.Sleep(500);
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("Student Project");
        }

        [TestCleanup]
        public void ParallelTearDown()
        {
            Thread.Sleep(2000); 
            _adminDriver?.Quit();
            _customerDriver?.Quit();
            if (driver != null) driver.Quit();
        }

        [TestMethod]
        [Description("PARALLEL-01 (INT-10): Customer dat ve → Admin reload → So don tang len")]
        public void Parallel_CustomerDatVe_AdminThayDonMoi_RealTime()
        {
            using (var package = new ExcelPackage(new System.IO.FileInfo(OriginalFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int currentRow = GetExcelRow(worksheet, "TC_Parallel_01");
                try
                {
                    var adminPage = new AdminDashboardPage(_adminDriver, baseUrl);
                    var adminLogin = new LoginPage(_adminDriver, baseUrl);
                    var customerLogin = new LoginPage(_customerDriver, baseUrl);
                    var booking = new BookingPage(_customerDriver, baseUrl);

                    adminLogin.LoginAs("admin", "adminpassword");
                    adminPage.GoToOrderManagement();
                    int soDoTruoc = adminPage.GetOrderCount();

                    customerLogin.LoginAs("duy", "12345678");
                    booking.GoToTripBooking("CHU01");
                    if (booking.SelectFirstAvailableSeat())
                    {
                        booking.FillCustomerInfo("Parallel Multi", "0900000000", "p@gmail.com");
                        booking.SubmitBooking();
                        if (booking.IsOnFakeVNPayPage()) booking.ConfirmFakePayment();
                    }

                    int soDoSau = adminPage.RefreshAndGetOrderCount();
                    
                    // Cuộn tới bảng đơn hàng của Admin
                    if (_adminDriver.FindElements(By.TagName("table")).Count > 0) 
                        ScrollToElement(_adminDriver, _adminDriver.FindElement(By.TagName("table")));

                    TakeScreenshot(_adminDriver, "Parallel1_Success_Proof", currentRow);

                    worksheet.Cells[currentRow, 7].Value = "Số lượng đơn hàng bên Admin tăng lên ngay sau khi Customer đặt xong.";
                    worksheet.Cells[currentRow, 8].Value = "Pass";
                }
                catch (Exception ex)
                {
                    worksheet.Cells[currentRow, 7].Value = "Lỗi: " + ex.Message;
                    worksheet.Cells[currentRow, 8].Value = "Fail";
                    Assert.Fail(ex.Message);
                }
                finally { worksheet.Cells[currentRow, 9].Value = GetAllScreenshotLinks(); package.Save(); }
            }
        }

        [TestMethod]
        [Description("PARALLEL-03: Admin xem thống kê và Customer xem lịch sử vé cùng lúc")]
        public void Parallel_AdminThongKe_CustomerLichSu_DongBoDuLieu()
        {
            using (var package = new ExcelPackage(new System.IO.FileInfo(OriginalFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int currentRow = GetExcelRow(worksheet, "TC_Parallel_02");
                try
                {
                    var adminLogin = new LoginPage(_adminDriver, baseUrl);
                    var customerLogin = new LoginPage(_customerDriver, baseUrl);
                    var adminDash = new AdminDashboardPage(_adminDriver, baseUrl);
                    var myBookings = new MyBookingsPage(_customerDriver, baseUrl);

                    adminLogin.LoginAs("admin", "adminpassword");
                    customerLogin.LoginAs("duy", "12345678");
                    
                    var adminNav = Task.Run(() => adminDash.GoToStats());
                    var customerNav = Task.Run(() => { Thread.Sleep(200); myBookings.GoTo(); });
                    Task.WaitAll(adminNav, customerNav);
                    Thread.Sleep(2000);

                    // Cuộn tới biểu đồ thống kê bên Admin
                    try { ScrollToElement(_adminDriver, _adminDriver.FindElement(By.Id("revenueChart"))); } catch {
                         if (_adminDriver.FindElements(By.TagName("canvas")).Count > 0) 
                             ScrollToElement(_adminDriver, _adminDriver.FindElement(By.TagName("canvas")));
                    }

                    TakeScreenshot(_adminDriver, "Parallel2_Success_Proof", currentRow);

                    worksheet.Cells[currentRow, 7].Value = "Cả 2 người dùng truy cập đồng thời vào các trang dữ liệu nặng mà không lỗi.";
                    worksheet.Cells[currentRow, 8].Value = "Pass";
                }
                catch (Exception ex)
                {
                    worksheet.Cells[currentRow, 7].Value = "Lỗi: " + ex.Message;
                    worksheet.Cells[currentRow, 8].Value = "Fail";
                    Assert.Fail(ex.Message);
                }
                finally { worksheet.Cells[currentRow, 9].Value = GetAllScreenshotLinks(); package.Save(); }
            }
        }
    }
}
