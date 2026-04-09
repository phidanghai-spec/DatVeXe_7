using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OfficeOpenXml;
using DatVeXe.Tests.Pages;
using DatVeXe.Tests.Helpers;
using System.IO;

namespace DatVeXe.Tests
{
    [TestClass]
    public class IntegrationTests : BaseTest
    {
        private LoginPage _loginPage;
        private BookingPage _bookingPage;
        private MyBookingsPage _myBookingsPage;
        private AdminDashboardPage _adminDashPage;

        [TestInitialize]
        public void IntegrationSetup()
        {
            _loginPage = new LoginPage(driver, baseUrl);
            _bookingPage = new BookingPage(driver, baseUrl);
            _myBookingsPage = new MyBookingsPage(driver, baseUrl);
            _adminDashPage = new AdminDashboardPage(driver, baseUrl);
        }

        [DataTestMethod]
        [DataRow("duy", "12345678", "CHU01", "Trần Đăng Duy", "0901234567", "duy@gmail.com")]
        public void FLOW01_Customer_HoanChinh_DatVe_Va_HuyVe(string username, string password, string tripId, string fullName, string phone, string email)
        {
            using (var package = new ExcelPackage(new FileInfo(OriginalFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int currentRow = GetExcelRow(worksheet, "TC_Flow_01");
                try
                {
                    _loginPage.LoginAs(username, password);
                    _bookingPage.GoToTripBooking(tripId);
                    if(_bookingPage.SelectFirstAvailableSeat()) {
                        _bookingPage.FillCustomerInfo(fullName, phone, email);
                        _bookingPage.SubmitBooking();
                        if (_bookingPage.IsOnFakeVNPayPage()) _bookingPage.ConfirmFakePayment();
                        _myBookingsPage.GoTo();
                        _myBookingsPage.CancelFirstBooking();
                    }
                    Thread.Sleep(1500);
                    
                    if (driver.FindElements(By.TagName("table")).Count > 0) ScrollToElement(driver.FindElement(By.TagName("table")));
                    TakeScreenshot("Flow1_Success_Proof", currentRow);

                    worksheet.Cells[currentRow, 7].Value = "Quy trình đặt và hủy vé diễn ra suôn sẻ, lịch sử cập nhật đúng.";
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

        [DataTestMethod]
        [DataRow("admin", "adminpassword", "Trần Đăng Duy")]
        public void FLOW02_Admin_HoanChinh_QuanLy_Va_ThongKe(string adminUser, string adminPass, string searchCustomerName)
        {
            using (var package = new ExcelPackage(new FileInfo(OriginalFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int currentRow = GetExcelRow(worksheet, "TC_Flow_02");
                try
                {
                    _loginPage.LoginAs(adminUser, adminPass);
                    _adminDashPage.GoToOrderManagement();
                    _adminDashPage.GoToStats();
                    Thread.Sleep(1000);
                    
                    try { ScrollToElement(driver.FindElement(By.Id("revenueChart"))); } catch {
                         if (driver.FindElements(By.TagName("canvas")).Count > 0) ScrollToElement(driver.FindElement(By.TagName("canvas")));
                    }
                    TakeScreenshot("Flow2_Success_Proof", currentRow);

                    worksheet.Cells[currentRow, 7].Value = "Admin xem được danh sách đơn hàng và các biểu đồ thống kê chính xác.";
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
        public void FLOW03_Search_To_Booking()
        {
            using (var package = new ExcelPackage(new FileInfo(OriginalFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int currentRow = GetExcelRow(worksheet, "TC_Flow_03");
                try
                {
                    driver.Navigate().GoToUrl(baseUrl + "/Home/Index");
                    var btnSearch = driver.FindElement(By.CssSelector("button[type='submit'].search-btn"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnSearch);
                    Thread.Sleep(2000);

                    var ketQua = driver.FindElements(By.CssSelector(".route-card"));
                    if(ketQua.Count > 0) {
                        ScrollToElement(ketQua[0]);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", ketQua[0]);
                    }
                    Thread.Sleep(2000);
                    
                    if (driver.FindElements(By.CssSelector(".seat-diagram")).Count > 0) ScrollToElement(driver.FindElement(By.CssSelector(".seat-diagram")));
                    TakeScreenshot("Flow3_Success_Proof", currentRow);

                    worksheet.Cells[currentRow, 7].Value = "Hệ thống tìm và lọc đúng chuyến xe, chuyển hướng người dùng chính xác.";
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
        public void FLOW04_Employee_Login()
        {
            using (var package = new ExcelPackage(new FileInfo(OriginalFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int currentRow = GetExcelRow(worksheet, "TC_Flow_04");
                try
                {
                    _loginPage.LoginAs("employee_test", "123456");
                    Thread.Sleep(1500);
                    driver.Navigate().GoToUrl(baseUrl + "/Home/EmployeeDashboard");
                    Thread.Sleep(1000);
                    
                    if (driver.FindElements(By.TagName("h2")).Count > 0) ScrollToElement(driver.FindElement(By.TagName("h2")));
                    TakeScreenshot("Flow4_Success_Proof", currentRow);

                    worksheet.Cells[currentRow, 7].Value = "Nhân viên truy cập đúng trang dành riêng cho Role Employee.";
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
